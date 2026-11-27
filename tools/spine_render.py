# -*- coding: utf-8 -*-
"""Spine JSON 离线渲染器（Pillow 实现，够看动作，不追求 100% 还原）。

用法:
  python tools/spine_render.py rig.json --anim run --out preview/run.gif --sheet preview/run_sheet.png
  python tools/spine_render.py rig.json --anim run --frames 8 --sheet out.png   # 只出接触印相

支持: 骨骼 rotate/translate/scale 时间轴（linear / stepped / bezier 曲线）、
      region 附件、slot 颜色、atlas 单页。不支持 mesh / ik / transform 约束 / slot 附件时间轴。
"""
import argparse
import json
import math
import os
import sys

from PIL import Image

DEG = math.pi / 180.0


# ---------------------------------------------------------------- atlas
class Atlas:
    def __init__(self, path):
        self.dir = os.path.dirname(os.path.abspath(path))
        self.regions = {}
        pages = {}
        cur_page = None
        cur_region = None
        with open(path, "r", encoding="utf-8") as f:
            for raw in f:
                line = raw.rstrip("\n")
                if not line.strip():
                    continue
                if not line.startswith(" ") and not line.startswith("\t"):
                    if line.endswith(".png") or line.endswith(".jpg"):
                        cur_page = {"file": line, "size": None}
                        pages[line] = cur_page
                        cur_region = None
                    else:
                        cur_region = {"name": line, "page": cur_page, "rotate": False}
                        self.regions[line] = cur_region
                    continue
                key, _, val = line.strip().partition(":")
                val = val.strip()
                if cur_region is None and cur_page is not None:
                    if key == "size":
                        cur_page["size"] = tuple(int(v) for v in val.split(","))
                    continue
                if cur_region is None:
                    continue
                if key == "rotate":
                    cur_region["rotate"] = val == "true"
                elif key == "xy":
                    cur_region["xy"] = tuple(int(v) for v in val.split(","))
                elif key == "size":
                    cur_region["size"] = tuple(int(v) for v in val.split(","))
                elif key == "orig":
                    cur_region["orig"] = tuple(int(v) for v in val.split(","))
                elif key == "offset":
                    cur_region["offset"] = tuple(int(v) for v in val.split(","))
        self.pages = {}
        for name, page in pages.items():
            img = Image.open(os.path.join(self.dir, page["file"])).convert("RGBA")
            self.pages[name] = img

    def image(self, name):
        reg = self.regions.get(name)
        if reg is None:
            return None
        page = reg["page"]
        src = self.pages[page["file"]]
        x, y = reg["xy"]
        w, h = reg["size"]
        tile = src.crop((x, y, x + w, y + h))
        if reg["rotate"]:
            tile = tile.transpose(Image.ROTATE_90)
        return tile


# ---------------------------------------------------------------- math
def mat_mul(pa, pb, pc, pd, px, py, la, lb, lc, ld, lx, ly):
    return (pa * la + pb * lc,
            pa * lb + pb * ld,
            pc * la + pd * lc,
            pc * lb + pd * ld,
            pa * lx + pb * ly + px,
            pc * lx + pd * ly + py)


def bezier_y_for_x(c1x, c1y, c2x, c2y, x):
    lo, hi = 0.0, 1.0
    for _ in range(24):
        mid = (lo + hi) * 0.5
        t = mid
        bx = 3 * (1 - t) ** 2 * t * c1x + 3 * (1 - t) * t * t * c2x + t ** 3
        if bx < x:
            lo = mid
        else:
            hi = mid
    t = (lo + hi) * 0.5
    return 3 * (1 - t) ** 2 * t * c1y + 3 * (1 - t) * t * t * c2y + t ** 3


def sample_keys(keys, time, default):
    if not keys:
        return default
    if time <= keys[0].get("time", 0):
        return keys[0]
    last = keys[-1]
    if time >= last.get("time", 0):
        return last
    for i in range(len(keys) - 1):
        a, b = keys[i], keys[i + 1]
        ta, tb = a.get("time", 0), b.get("time", 0)
        if ta <= time <= tb:
            if tb <= ta:
                return b
            p = (time - ta) / (tb - ta)
            curve = a.get("curve")
            if curve == "stepped":
                return a
            if isinstance(curve, list) and len(curve) == 4:
                p = bezier_y_for_x(curve[0], curve[1], curve[2], curve[3], p)
            return {"a": a, "b": b, "p": p}
    return last


def lerp_key(res, field, extra):
    if "a" not in res:
        return res.get(field, 0)
    a, b, p = res["a"], res["b"], res["p"]
    va = a.get(field, extra(a))
    vb = b.get(field, extra(b))
    return va + (vb - va) * p


# ---------------------------------------------------------------- skeleton
class Skeleton:
    def __init__(self, path, atlas=None):
        with open(path, "r", encoding="utf-8") as f:
            self.data = json.load(f)
        self.bones = self.data["bones"]
        self.order = [b["name"] for b in self.bones]
        self.by_name = {b["name"]: b for b in self.bones}
        self.slots = self.data.get("slots", [])
        skins = self.data.get("skins") or []
        if isinstance(skins, dict):
            skins = [dict(name=k, attachments=v) for k, v in skins.items()]
        skin = skins[0] if skins else {"attachments": {}}
        self.attachments = skin.get("attachments", {})
        atlas_path = atlas or os.path.join(os.path.dirname(os.path.abspath(path)),
                                           self.data.get("skeleton", {}).get("_atlas", "atlas"))
        self.atlas = Atlas(atlas_path)

    # --- pose evaluation
    def setup_pose(self):
        pose = {}
        for b in self.bones:
            pose[b["name"]] = {
                "x": b.get("x", 0.0),
                "y": b.get("y", 0.0),
                "rotation": b.get("rotation", 0.0),
                "scaleX": b.get("scaleX", 1.0),
                "scaleY": b.get("scaleY", 1.0),
            }
        return pose

    def animate(self, pose, anim_name, time):
        """Spine JSON 里骨骼时间轴存的是相对 setup 的增量，这里采样增量再加回 setup。"""
        anim = self.data.get("animations", {}).get(anim_name)
        if not anim:
            return pose
        setup = self.setup_pose()
        for bone_name, tracks in (anim.get("bones") or {}).items():
            if bone_name not in pose:
                continue
            slot = pose[bone_name]
            base = setup[bone_name]
            if "rotate" in tracks:
                k = sample_keys(tracks["rotate"], time, None)
                if k is not None:
                    if "a" in k:
                        da = k["a"].get("angle", 0.0)
                        db = k["b"].get("angle", 0.0)
                        slot["rotation"] = base["rotation"] + da + (db - da) * k["p"]
                    else:
                        slot["rotation"] = base["rotation"] + k.get("angle", 0.0)
            if "translate" in tracks:
                keys = tracks["translate"]
                k = sample_keys(keys, time, None)
                if k is not None:
                    if "a" in k:
                        ax = k["a"].get("x", 0.0)
                        bx = k["b"].get("x", 0.0)
                        ay = k["a"].get("y", 0.0)
                        by = k["b"].get("y", 0.0)
                        slot["x"] = base["x"] + ax + (bx - ax) * k["p"]
                        slot["y"] = base["y"] + ay + (by - ay) * k["p"]
                    else:
                        slot["x"] = base["x"] + k.get("x", 0.0)
                        slot["y"] = base["y"] + k.get("y", 0.0)
            if "scale" in tracks:
                keys = tracks["scale"]
                k = sample_keys(keys, time, None)
                if k is not None:
                    if "a" in k:
                        ax = k["a"].get("x", 1.0)
                        bx = k["b"].get("x", 1.0)
                        ay = k["a"].get("y", 1.0)
                        by = k["b"].get("y", 1.0)
                        slot["scaleX"] = base["scaleX"] * (ax + (bx - ax) * k["p"])
                        slot["scaleY"] = base["scaleY"] * (ay + (by - ay) * k["p"])
                    else:
                        slot["scaleX"] = base["scaleX"] * k.get("x", 1.0)
                        slot["scaleY"] = base["scaleY"] * k.get("y", 1.0)
        return pose

    def world(self, pose):
        out = {}
        for b in self.bones:
            name = b["name"]
            local = pose[name]
            rot = local["rotation"]
            sx, sy = local["scaleX"], local["scaleY"]
            la = math.cos(rot * DEG) * sx
            lb = math.cos((rot + 90) * DEG) * sy
            lc = math.sin(rot * DEG) * sx
            ld = math.sin((rot + 90) * DEG) * sy
            parent = b.get("parent")
            if parent and parent in out:
                p = out[parent]
                out[name] = mat_mul(p[0], p[1], p[2], p[3], p[4], p[5],
                                    la, lb, lc, ld, local["x"], local["y"])
            else:
                out[name] = (la, lb, lc, ld, local["x"], local["y"])
        return out

    def quads(self, world, pose):
        """返回 [(z, quad4, image, color_mul)]，quad 为 4 个世界坐标点。"""
        items = []
        for i, s in enumerate(self.slots):
            att_name = s.get("attachment")
            att_bone = s.get("bone", s.get("name"))
            if not att_name or att_bone not in world:
                continue
            atts = (self.attachments.get(s.get("name")) or {})
            att = atts.get(att_name)
            if not att or att.get("type", "region") != "region":
                continue
            img = self.atlas.image(att_name)
            if img is None:
                continue
            w = att.get("width", img.width)
            h = att.get("height", img.height)
            sx = att.get("scaleX", 1.0)
            sy = att.get("scaleY", 1.0)
            ox = att.get("x", 0.0)
            oy = att.get("y", 0.0)
            rot = att.get("rotation", 0.0)
            lx = -w / 2.0 * sx + ox
            ly = -h / 2.0 * sy + oy
            lx2 = lx + w * sx
            ly2 = ly + h * sy
            c, sn = math.cos(rot * DEG), math.sin(rot * DEG)
            corners = []
            for (px, py) in ((lx, ly), (lx2, ly), (lx2, ly2), (lx, ly2)):
                rx = px * c - py * sn
                ry = px * sn + py * c
                m = world[att_bone]
                corners.append((m[0] * rx + m[1] * ry + m[4], m[2] * rx + m[3] * ry + m[5]))
            color = s.get("color")
            mul = (1.0, 1.0, 1.0, 1.0)
            if color:
                mul = (color[0], color[1], color[2], color[3] if len(color) > 3 else 1.0)
            items.append((i, corners, img, mul))
        return items


def draw_frame(skel, anim, time, mapper, size):
    pose = skel.setup_pose()
    skel.animate(pose, anim, time)
    world = skel.world(pose)
    canvas = Image.new("RGBA", size, (0, 0, 0, 0))
    for z, corners, img, mul in skel.quads(world, pose):
        pts = [mapper(p) for p in corners]
        xs = [p[0] for p in pts]
        ys = [p[1] for p in pts]
        x0, y0 = math.floor(min(xs)), math.floor(min(ys))
        x1, y1 = math.ceil(max(xs)), math.ceil(max(ys))
        bw, bh = max(1, x1 - x0), max(1, y1 - y0)
        sw, sh = img.size
        # 源图四角 -> 目标四角，解 dest-local -> src 的仿射
        # Spine 的 region 顶点 0/1 在骨骼空间下方，对应图集里的下边缘
        dst = [(pts[0][0] - x0, pts[0][1] - y0), (pts[1][0] - x0, pts[1][1] - y0), (pts[3][0] - x0, pts[3][1] - y0)]
        src = [(0.0, float(sh)), (float(sw), float(sh)), (0.0, 0.0)]
        m = solve_affine(dst, src)
        if m is None:
            continue
        layer = img.transform((bw, bh), Image.AFFINE, m, resample=Image.BILINEAR)
        if mul != (1.0, 1.0, 1.0, 1.0):
            r, g, b, a = layer.split()
            r = r.point(lambda v, k=mul[0]: int(v * k))
            g = g.point(lambda v, k=mul[1]: int(v * k))
            b = b.point(lambda v, k=mul[2]: int(v * k))
            a = a.point(lambda v, k=mul[3]: int(v * k))
            layer = Image.merge("RGBA", (r, g, b, a))
        full = Image.new("RGBA", size, (0, 0, 0, 0))
        full.paste(layer, (x0, y0), layer)
        canvas = Image.alpha_composite(canvas, full)
    return canvas


def solve_affine(dst, src):
    (x0, y0), (x1, y1), (x2, y2) = dst
    det = (x1 - x0) * (y2 - y0) - (x2 - x0) * (y1 - y0)
    if abs(det) < 1e-9:
        return None
    (u0, v0), (u1, v1), (u2, v2) = src
    # u = a*x + b*y + c
    a = ((u1 - u0) * (y2 - y0) - (u2 - u0) * (y1 - y0)) / det
    b = ((u2 - u0) * (x1 - x0) - (u1 - u0) * (x2 - x0)) / det
    c = u0 - a * x0 - b * y0
    d = ((v1 - v0) * (y2 - y0) - (v2 - v0) * (y1 - y0)) / det
    e = ((v2 - v0) * (x1 - x0) - (v1 - v0) * (x2 - x0)) / det
    f = v0 - d * x0 - e * y0
    return (a, b, c, d, e, f)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("rig")
    ap.add_argument("--atlas", default=None)
    ap.add_argument("--anim", default="run")
    ap.add_argument("--frames", type=int, default=12)
    ap.add_argument("--fps", type=int, default=30)
    ap.add_argument("--duration", type=float, default=None)
    ap.add_argument("--scale", type=float, default=1.0)
    ap.add_argument("--sheet", default=None)
    ap.add_argument("--gif", default=None)
    ap.add_argument("--bg", default=None, help="背景色，如 30,32,38")
    ap.add_argument("--ground", action="store_true", help="画一条地面线")
    ap.add_argument("--labels", action="store_true", help="每格左上角标帧号")
    args = ap.parse_args()

    skel = Skeleton(args.rig, args.atlas)

    anims = skel.data.get("animations", {})
    if args.anim != "setup" and args.anim not in anims:
        print("no such animation:", args.anim, "| have:", ", ".join(anims.keys()))
        sys.exit(2)
    dur = args.duration
    if dur is None:
        dur = 0.0
        for tracks in ((anims.get(args.anim) or {}).get("bones") or {}).values():
            for keys in tracks.values():
                if keys:
                    dur = max(dur, keys[-1].get("time", 0))
    times = [dur * i / max(1, args.frames - 1) for i in range(args.frames)] if args.frames > 1 else [0.0]

    # 全局包围盒
    allpts = []
    poses = []
    for t in times:
        pose = skel.setup_pose()
        if args.anim != "setup":
            skel.animate(pose, args.anim, t)
        world = skel.world(pose)
        poses.append(world)
        for z, corners, img, mul in skel.quads(world, pose):
            allpts.extend(corners)
    if not allpts:
        print("nothing to draw")
        sys.exit(3)
    xs = [p[0] for p in allpts]
    ys = [p[1] for p in allpts]
    mw, mh = max(xs) - min(xs), max(ys) - min(ys)
    margin = 8
    scale = args.scale
    W = int(mw * scale) + margin * 2
    H = int(mh * scale) + margin * 2

    def mapper(p):
        return ((p[0] - min(xs)) * scale + margin, (max(ys) - p[1]) * scale + margin)

    bg = None
    if args.bg:
        bg = tuple(int(v) for v in args.bg.split(","))

    frames = []
    from PIL import ImageDraw
    ink = (40, 42, 48, 200)
    if bg is not None and (bg[0] * 0.3 + bg[1] * 0.6 + bg[2] * 0.1) < 110:
        ink = (250, 250, 252, 210)
    for fi, t in enumerate(times):
        fr = draw_frame(skel, args.anim, t, mapper, (W, H))
        if bg:
            base = Image.new("RGBA", (W, H), bg + (255,))
            base.alpha_composite(fr)
            fr = base
        if args.ground:
            ImageDraw.Draw(fr).line([(0, H - 4), (W, H - 4)], fill=ink, width=2)
        if args.labels:
            ImageDraw.Draw(fr).text((6, 4), "{}".format(fi), fill=ink)
        frames.append(fr)
    print("canvas {}x{}, frames {}, duration {:.2f}s".format(W, H, len(frames), dur))

    if args.sheet:
        cols = min(len(frames), 6)
        rows = (len(frames) + cols - 1) // cols
        sheet = Image.new("RGBA", (W * cols, H * rows), (28, 30, 36, 255) if not bg else bg + (255,))
        for i, fr in enumerate(frames):
            sheet.alpha_composite(fr, ((i % cols) * W, (i // cols) * H))
        os.makedirs(os.path.dirname(os.path.abspath(args.sheet)) or ".", exist_ok=True)
        sheet.save(args.sheet)
        print("sheet:", args.sheet)
    if args.gif:
        os.makedirs(os.path.dirname(os.path.abspath(args.gif)) or ".", exist_ok=True)
        fps = max(1, args.fps)
        if len(frames) > 1:
            step = int(round(1000 / fps))
            frames[0].save(args.gif, save_all=True, append_images=frames[1:],
                           duration=step, loop=0, disposal=2)
        else:
            frames[0].save(args.gif)
        print("gif:", args.gif)


if __name__ == "__main__":
    main()
