# -*- coding: utf-8 -*-
"""Generate temporary stand-in frame sequences for hurt/attack/cast/die.

These are derived from art/idle/si_idle_0000.webp so the wiring can be seen
in game before real AI frames arrive. Real frames dropped into the same
folders (then running tools/make_frames_tres.py) replace them.

Usage:
    python tools/anim_standin.py          # fills only empty folders
    python tools/anim_standin.py --force  # overwrite existing frames
"""
import os, sys, math
from PIL import Image, ImageEnhance

ART = r"E:/ai/杀戮尖塔2mod/mods_src/GodotSiChar/SiChar/art"
BASE = os.path.join(ART, "idle", "si_idle_0000.webp")
W, H = 283, 400


def load_base():
    im = Image.open(BASE).convert("RGBA")
    if im.size != (W, H):
        im = im.resize((W, H), Image.LANCZOS)
    return im


def tint(im, r, g, b, a=1.0):
    px = im.load()
    out = im.copy()
    po = out.load()
    for y in range(out.size[1]):
        for x in range(out.size[0]):
            R, G, B, A = px[x, y]
            if A == 0:
                continue
            po[x, y] = (min(255, int(R * r)), min(255, int(G * g)), min(255, int(B * b)), int(A * a))
    return out


def pivot_rotate(im, deg):
    # rotate around bottom center so the character keeps standing on the ground
    return im.rotate(deg, resample=Image.BICUBIC, center=(W // 2, H - 1), fillcolor=(0, 0, 0, 0))


def place(im, dx, dy):
    canvas = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    canvas.paste(im, (int(dx), int(dy)), im)
    return canvas


def save(seq, name):
    d = os.path.join(ART, name)
    os.makedirs(d, exist_ok=True)
    for old in os.listdir(d):
        if old.lower().endswith((".webp", ".png", ".import")):
            os.remove(os.path.join(d, old))
    for i, im in enumerate(seq):
        p = os.path.join(d, "si_%s_%04d.webp" % (name, i))
        im.save(p, "WEBP", quality=92, method=6)
    print("%-6s %2d frames -> %s" % (name, len(seq), d))


def main():
    force = "--force" in sys.argv
    base = load_base()

    plans = {}
    # hurt: recoil back + red flash
    plans["hurt"] = [
        (tint(place(base, 10, -4), 1.25, 0.72, 0.72), -3),
        (tint(place(base, 7, -3), 1.18, 0.82, 0.82), -2),
        (place(base, 4, -2), -1),
        (place(base, 2, -1), 0),
        (place(base, 0, 0), 0),
    ]
    # attack: wind up then lunge forward
    plans["attack"] = [
        (place(base, 8, 0), 6),
        (place(base, 10, -2), 8),
        (place(base, -6, 0), -4),
        (place(base, -12, -1), -7),
        (place(base, -4, 0), -3),
        (place(base, 0, 0), 0),
    ]
    # cast: float up with a cool glow
    plans["cast"] = [
        (place(base, 0, 2), 0),
        (tint(place(base, 0, -1), 0.92, 0.98, 1.15), 0),
        (tint(place(base, 0, -4), 0.86, 0.95, 1.28), 0),
        (tint(place(base, 0, -6), 0.86, 0.95, 1.28), 0),
        (tint(place(base, 0, -3), 0.92, 0.98, 1.15), 0),
        (place(base, 0, 0), 0),
    ]
    # die: desaturate, keel over, fade
    die = []
    n = 10
    for i in range(n):
        p = i / (n - 1.0)
        deg = -78.0 * (p ** 1.35)
        im = pivot_rotate(base, deg)
        gray = ImageEnhance.Color(im).enhance(max(0.0, 1.0 - p))
        dark = ImageEnhance.Brightness(gray).enhance(1.0 - 0.35 * p)
        alpha = 1.0 - 0.55 * p
        if alpha < 0.999:
            r, g, b, a = dark.split()
            a = a.point(lambda v: int(v * alpha))
            dark = Image.merge("RGBA", (r, g, b, a))
        die.append((dark, 0))
    plans["die"] = die

    for name, seq in plans.items():
        d = os.path.join(ART, name)
        existing = [f for f in os.listdir(d) if f.lower().endswith((".webp", ".png"))] if os.path.isdir(d) else []
        if existing and not force:
            print("skip %-6s (%d existing frames)" % (name, len(existing)))
            continue
        save([s[0] for s in seq], name)
    return 0


if __name__ == "__main__":
    sys.exit(main())
