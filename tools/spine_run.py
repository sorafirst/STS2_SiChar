# -*- coding: utf-8 -*-
"""给已绑骨的 Spine JSON 生成一条跑步循环（run）。

用法:
  python tools/spine_run.py rig.json out.json
  python tools/spine_run.py rig.json out.json --duration 0.6 --keys 16

只写 animations.run，其它动画原样保留。关键帧值 = 相对 setup 的增量，
与 Spine 编辑器导出的格式一致（旋转为角度、位移为像素、缩放为倍数）。
"""
import argparse
import json
import math
import sys

TAU = math.pi * 2


def key(t, name, value, curve="linear"):
    return {"time": round(t, 4), name: round(value, 3), "curve": curve}


class RunPose:
    """把「相位 → 骨骼增量」写成一组函数，方便调参。"""

    # ---- 可调参数（单位：度 / 像素）
    THIGH_SWING = 32.0      # 大腿前后摆幅
    THIGH_BIAS = -6.0       # 大腿整体前收
    SHIN_BEND = 58.0        # 小腿最大弯曲
    SHIN_BASE = -4.0
    FOOT_ANKLE = 12.0
    ARM_SWING = 30.0
    ARM_BIAS = -6.0
    BRACER_BEND = 14.0
    TORSO_LEAN = -10.0
    TORSO_SWAY = 3.0
    HIP_BOB = 13.0
    HIP_BIAS = -3.0
    HIP_ROT = 4.0
    HEAD_COUNTER = 7.0
    NECK_COUNTER = 5.0

    def pose(self, p):
        """p ∈ [0,1)，返回 {bone: {"rotation": deg}} 增量字典。"""
        L = TAU * p
        s, c = math.sin(L), math.cos(L)
        s2, c2 = math.sin(2 * L), math.cos(2 * L)
        out = {}

        def rot(bone, v):
            out.setdefault(bone, {})["rotation"] = v

        def tr(bone, x, y):
            out.setdefault(bone, {})["translate"] = (x, y)

        # 躯干：前倾 + 两步一次的起伏
        rot("torso", self.TORSO_LEAN + self.TORSO_SWAY * s2)
        rot("neck", self.NECK_COUNTER - 2.0 * s2)
        rot("head", self.HEAD_COUNTER - 3.0 * s2)
        rot("hip", self.HIP_ROT * s)
        tr("hip", 0.0, self.HIP_BIAS + self.HIP_BOB * c2)

        # 腿：前后腿反相
        rot("front-thigh", self.THIGH_BIAS + self.THIGH_SWING * s)
        rot("rear-thigh", self.THIGH_BIAS - self.THIGH_SWING * s)
        # 小腿：摆动腿收得最紧（后摆到位时弯曲最大）
        # 膝盖在"腿向前摆"的阶段弯得最狠，落地时蹬直
        rot("front-shin", self.SHIN_BASE - self.SHIN_BEND * max(0.0, s))
        rot("rear-shin", self.SHIN_BASE - self.SHIN_BEND * max(0.0, -s))
        rot("front-foot", self.FOOT_ANKLE * math.sin(L - 0.9))
        rot("rear-foot", self.FOOT_ANKLE * math.sin(L - 0.9 + math.pi))

        # 手臂：与同侧腿反相
        rot("front-upper-arm", self.ARM_BIAS - self.ARM_SWING * s)
        rot("rear-upper-arm", self.ARM_BIAS + self.ARM_SWING * s)
        rot("front-bracer", self.BRACER_BEND + 10.0 * s)
        rot("rear-bracer", self.BRACER_BEND - 10.0 * s)
        rot("front-fist", 6.0 * s)
        rot("gun", 4.0 * c2)
        return out


def build_animation(rig, duration, keys, pose_fn):
    bones = rig.get("bones", [])
    names = {b["name"] for b in bones}
    samples = [pose_fn(i / keys) for i in range(keys)]
    samples.append(pose_fn(1.0))  # 首尾闭合

    anim = {"bones": {}}
    for idx in range(keys + 1):
        t = duration * idx / keys
        frame = samples[idx]
        for bone, tracks in frame.items():
            if bone not in names:
                continue
            entry = anim["bones"].setdefault(bone, {})
            if "rotation" in tracks:
                entry.setdefault("rotate", []).append(key(t, "angle", tracks["rotation"]))
            if "translate" in tracks:
                x, y = tracks["translate"]
                entry.setdefault("translate", []).append(
                    {"time": round(t, 4), "x": round(x, 3), "y": round(y, 3), "curve": "linear"})
            if "scale" in tracks:
                sx, sy = tracks["scale"]
                entry.setdefault("scale", []).append(
                    {"time": round(t, 4), "x": round(sx, 3), "y": round(sy, 3), "curve": "linear"})
    return anim


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("rig")
    ap.add_argument("out")
    ap.add_argument("--duration", type=float, default=0.6)
    ap.add_argument("--keys", type=int, default=16)
    ap.add_argument("--name", default="run")
    args = ap.parse_args()

    with open(args.rig, "r", encoding="utf-8") as f:
        rig = json.load(f)

    anim = build_animation(rig, args.duration, args.keys, RunPose().pose)
    rig.setdefault("animations", {})[args.name] = anim
    with open(args.out, "w", encoding="utf-8") as f:
        json.dump(rig, f, ensure_ascii=False, indent=1)
        f.write("\n")

    print("bones animated:", ", ".join(sorted(anim["bones"])))
    print("keys per track:", args.keys + 1, "| duration:", args.duration, "s")
    print("written:", args.out)


if __name__ == "__main__":
    main()
