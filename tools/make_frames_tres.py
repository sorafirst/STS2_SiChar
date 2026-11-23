# -*- coding: utf-8 -*-
"""Rebuild SiChar SpriteFrames resource from art/<anim>/ frame folders.

Usage:
    python tools/make_frames_tres.py            # regenerate art/si_frames.tres
    python tools/make_frames_tres.py --dry      # just report

Each folder mods_src/GodotSiChar/SiChar/art/<anim>/ holds *.webp frames
(sorted by file name). Animations are emitted in ANIM_ORDER; folders that
do not exist or are empty are skipped (except idle, which must exist).
"""
import os, sys, glob

ROOT = r"E:/ai/杀戮尖塔2mod/mods_src/GodotSiChar"
ART = os.path.join(ROOT, "SiChar", "art")
OUT = os.path.join(ART, "si_frames.tres")
LEGACY = os.path.join(ART, "si_idle_frames.tres")

# (folder = animation name, fps, loop)
ANIM_ORDER = [
    ("idle",   24.0, True),
    ("hurt",   24.0, False),
    ("attack", 24.0, False),
    ("cast",   24.0, False),
    ("die",    18.0, False),
]

EXT = (".webp", ".png", ".jpg", ".jpeg")

def frames_of(name):
    d = os.path.join(ART, name)
    if not os.path.isdir(d):
        return []
    fs = [f for f in glob.glob(os.path.join(d, "*")) if f.lower().endswith(EXT)]
    return sorted(fs)

def main():
    dry = "--dry" in sys.argv
    lines = []
    ids = []
    anims = []
    counter = 0
    work = []
    for name, fps, loop in ANIM_ORDER:
        fs = frames_of(name)
        work.append((name, fps, loop, fs))

    idle_fs = work[0][3]
    if not idle_fs:
        print("ERROR: art/idle has no frames")
        return 1
    for name, fps, loop, fs in work:
        if not fs:
            print("skip %-6s (no frames)" % name)
            continue
        print("%-6s %3d frames  fps=%.1f loop=%s" % (name, len(fs), fps, loop))
        anims.append((name, fps, loop, fs, counter))
        counter += len(fs)

    total = counter
    head = ['[gd_resource type="SpriteFrames" load_steps=%d format=3]' % (total + 1), ""]

    index = {}
    for name, fps, loop, fs, base in anims:
        index[name] = (base, fs)
        for i, f in enumerate(fs):
            res = "res://SiChar/art/%s/%s" % (name, os.path.basename(f))
            eid = "%d_%s" % (base + i + 1, name)
            head.append('[ext_resource type="Texture2D" path="%s" id="%s"]' % (res, eid))

    body = ["", "[resource]", "animations = [{"]
    first_anim = True
    for name, fps, loop, fs, base in anims:
        if not first_anim:
            body.append("}, {")
        first_anim = False
        body.append('"frames": [ {')
        for i in range(len(fs)):
            if i:
                body.append("}, {")
            body.append('"duration": 1.0,')
            body.append('"texture": ExtResource("%d_%s")' % (base + i + 1, name))
        body.append("}],")
        body.append('"loop": %s,' % ("true" if loop else "false"))
        body.append('"name": &"%s",' % name)
        body.append('"speed": %.1f' % fps)
    body.append("}]")

    text = "\n".join(head + body) + "\n"
    print("-> %s  (%d animations, %d textures, %d lines)" % (OUT, len(anims), total, len(head + body)))
    if dry:
        return 0
    with open(OUT, "w", encoding="utf-8", newline="\n") as f:
        f.write(text)

    # the scene now points at si_frames.tres; drop the old duplicate if it is still around
    if os.path.isfile(LEGACY):
        os.remove(LEGACY)
        print("removed legacy %s" % LEGACY)
    return 0

if __name__ == "__main__":
    sys.exit(main())
