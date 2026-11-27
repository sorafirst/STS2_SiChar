# -*- coding: utf-8 -*-
"""Spine JSON 动画生成器 / 校验器。

用途：你负责在 Spine 里绑骨、导出 JSON；这个脚本负责把关键帧数据写进去，
再交回引擎或编辑器。它不画图、不绑骨，只做「按规则算出每个时间点该转多少度」。

用法：
  python spine_anim.py rig.json --check
  python spine_anim.py rig.json out.json --preset idle
  python spine_anim.py rig.json out.json --preset all

引擎契约（STS2）：
  idle_loop / low_health_loop 为循环动画
  hurt、die 为一次性
  触发名另有 Idle / Hit / Cast（CreatureCmd.TriggerAnim）
"""
import argparse
import json
import math
import sys

REQUIRED_LOOPS = ("idle_loop", "low_health_loop")
REQUIRED_ONCE = ("hurt", "die")


def load(path):
    with open(path, "r", encoding="utf-8") as f:
        return json.load(f)


def save(path, data):
    with open(path, "w", encoding="utf-8") as f:
        json.dump(data, f, ensure_ascii=False, indent=1)
        f.write("\n")


def bone_names(skel):
    return [b.get("name", "") for b in skel.get("bones", [])]


def pick(bones, *needles):
    """按名字关键词挑一根骨，先精确匹配再子串匹配。"""
    for needle in needles:
        for name in bones:
            if name.lower() == needle.lower():
                return name
    for needle in needles:
        for name in bones:
            if needle.lower() in name.lower():
                return name
    return None


def rot_track(frames, period, amp, phase=0.0, offset=0.0):
    """正弦呼吸：返回 Spine 的 rotate 关键帧数组。"""
    keys = []
    for i in range(frames + 1):
        t = period * i / frames
        angle = offset + amp * math.sin(2 * math.pi * t / period + phase)
        key = {"time": round(t, 3), "angle": round(angle, 3)}
        if i < frames:
            key["curve"] = "linear"
        keys.append(key)
    return keys


def ramp(keys_spec):
    """[(time, value, is_last)] -> 关键帧。keys_spec 里 value 是角度或位移。"""
    out = []
    for i, item in enumerate(keys_spec):
        t, v = item[0], item[1]
        key = {"time": round(t, 3), "angle": round(v, 3)}
        if i < len(keys_spec) - 1:
            key["curve"] = item[2] if len(item) > 2 else "linear"
        out.append(key)
    return out


def make_idle(bones):
    anim = {"bones": {}}
    body = pick(bones, "body", "torso", "chest")
    head = pick(bones, "head")
    arm = pick(bones, "front-upper-arm", "upper-arm", "arm")
    if body:
        anim["bones"][body] = {"scale": [
            {"time": 0, "x": 1.0, "y": 1.0, "curve": [0.4, 0.0, 0.6, 1.0]},
            {"time": 0.9, "x": 1.012, "y": 0.988, "curve": [0.4, 0.0, 0.6, 1.0]},
            {"time": 1.8, "x": 1.0, "y": 1.0},
        ]}
    if head:
        anim["bones"][head] = {"rotate": rot_track(12, 2.4, 1.6, math.pi)}
    if arm:
        anim["bones"][arm] = {"rotate": rot_track(12, 2.4, 2.2, 0.0, 1.5)}
    if not anim["bones"]:
        raise SystemExit("没找到可用的躯干/头部骨骼，检查 rig 的骨骼命名")
    return anim


def make_hurt(bones):
    anim = {"bones": {}}
    body = pick(bones, "body", "torso", "chest")
    head = pick(bones, "head")
    if body:
        anim["bones"][body] = {"rotate": ramp([(0, 0), (0.06, -7, "linear"), (0.18, 2), (0.32, 0)])}
    if head:
        anim["bones"][head] = {"rotate": ramp([(0, 0), (0.06, 5, "linear"), (0.2, -1), (0.35, 0)])}
    return anim


def make_cast(bones):
    anim = {"bones": {}}
    arm = pick(bones, "front-upper-arm", "upper-arm", "arm")
    lower = pick(bones, "front-lower-arm", "lower-arm", "forearm")
    body = pick(bones, "body", "torso", "chest")
    if arm:
        anim["bones"][arm] = {"rotate": ramp([(0, 0), (0.22, -28), (0.5, -34), (0.72, 0)])}
    if lower:
        anim["bones"][lower] = {"rotate": ramp([(0, 0), (0.22, 14), (0.5, 20), (0.72, 0)])}
    if body:
        anim["bones"][body] = {"rotate": ramp([(0, 0), (0.25, 3), (0.6, 1), (0.8, 0)])}
    return anim


def make_die(bones):
    anim = {"bones": {}}
    root = pick(bones, "root", "hip")
    body = pick(bones, "body", "torso", "chest")
    head = pick(bones, "head")
    if root:
        anim["bones"][root] = {"rotate": ramp([(0, 0), (0.5, -22), (1.1, -74), (1.3, -80)])}
    if body:
        anim["bones"][body] = {"rotate": ramp([(0, 0), (0.4, 6), (1.1, 12), (1.3, 10)])}
    if head:
        anim["bones"][head] = {"rotate": ramp([(0, 0), (0.3, -8), (1.0, 16), (1.3, 20)])}
    return anim


PRESETS = {
    "idle_loop": make_idle,
    "hurt": make_hurt,
    "cast": make_cast,
    "die": make_die,
}


def check(skel):
    names = set((skel.get("animations") or {}).keys())
    bones = bone_names(skel)
    print("skeleton spine version:", skel.get("skeleton", {}).get("spine"))
    print("bones:", len(bones), "| animations:", ", ".join(sorted(names)) or "(none)")
    ok = True
    for name in REQUIRED_LOOPS + REQUIRED_ONCE:
        mark = "OK " if name in names else "MISS"
        if name not in names:
            ok = False
        print("  [{}] {}".format(mark, name))
    for name in ("root", "body", "head"):
        if not pick(bones, name):
            print("  [WARN] 缺少骨骼:", name)
    for name in REQUIRED_LOOPS:
        if name in names:
            track = next(iter((skel["animations"][name].get("bones") or {}).values()), None)
            if track:
                key = next(iter(track.values()))[0]
                if "curve" not in key and name == "idle_loop":
                    pass
    return ok


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("rig")
    ap.add_argument("out", nargs="?")
    ap.add_argument("--check", action="store_true")
    ap.add_argument("--preset", default="idle", choices=sorted(PRESETS) + ["all"])
    args = ap.parse_args()

    skel = load(args.rig)
    if args.check:
        ok = check(skel)
        sys.exit(0 if ok else 2)

    if not args.out:
        raise SystemExit("需要输出路径，例如: python spine_anim.py rig.json out.json --preset all")

    names = bone_names(skel)
    targets = list(PRESETS) if args.preset == "all" else [args.preset]
    skel.setdefault("animations", {})
    for name in targets:
        skel["animations"][name] = PRESETS[name](names)
        print("added animation:", name)
    save(args.out, skel)
    print("written:", args.out)


if __name__ == "__main__":
    main()
