# -*- coding: utf-8 -*-
"""Ingest a folder of frames as one SiChar animation.

    python tools/anim_ingest.py hurt  "E:/path/to/frames"  [--force]
    python tools/anim_ingest.py --batch "E:/path/to/root"

Frames may be png/jpg/webp of any size. Each one is normalised to the
283x400 canvas used by the idle sequence: scaled so the alpha bounding box
is 400 px tall (or the whole image if it has no alpha), bottom-aligned,
horizontally centred, then written as art/<anim>/si_<anim>_NNNN.webp.

--batch expects a root folder containing sub folders named after the
animations (idle / hurt / attack / cast / die) and ingests every non-empty one.

After ingesting, the SpriteFrames resource is rebuilt automatically, so the
next pack export picks the new frames up.
"""
import os, sys, glob, subprocess
from PIL import Image

ART = r"E:/ai/杀戮尖塔2mod/mods_src/GodotSiChar/SiChar/art"
W, H = 283, 400
ANIMS = ["idle", "hurt", "attack", "cast", "die"]
EXT = (".png", ".jpg", ".jpeg", ".webp")


def load_frame(path):
    im = Image.open(path).convert("RGBA")
    return im


def normalise(im):
    bbox = im.getchannel("A").getbbox()
    if bbox:
        im = im.crop(bbox)
    w, h = im.size
    if h == 0 or w == 0:
        return None
    scale = float(H - 1) / float(h)
    nw = max(1, int(round(w * scale)))
    im = im.resize((nw, H - 1), Image.LANCZOS)
    canvas = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    x = (W - nw) // 2
    canvas.paste(im, (x, H - 1 - (H - 1)), im)
    return canvas


def ingest(anim, src, force=False):
    if anim not in ANIMS:
        print("ERROR: unknown animation %s (allowed: %s)" % (anim, ", ".join(ANIMS)))
        return 1
    files = [f for f in glob.glob(os.path.join(src, "*")) if f.lower().endswith(EXT)]
    files.sort()
    if not files:
        print("ERROR: no frames in %s" % src)
        return 1
    dst = os.path.join(ART, anim)
    existing = [f for f in os.listdir(dst) if f.lower().endswith(EXT)] if os.path.isdir(dst) else []
    if existing and not force:
        print("REFUSE: %s already has %d frames (use --force to replace)" % (anim, len(existing)))
        return 1
    # read every source frame into memory first: src and dst may be the same folder
    prepared = []
    for f in files:
        im = normalise(load_frame(f))
        if im is None:
            print("  skip empty frame %s" % os.path.basename(f))
            continue
        prepared.append(im)
    if not prepared:
        print("ERROR: every frame in %s was empty" % src)
        return 1
    os.makedirs(dst, exist_ok=True)
    for old in os.listdir(dst):
        if old.lower().endswith(EXT + (".import",)):
            os.remove(os.path.join(dst, old))
    n = 0
    for im in prepared:
        out = os.path.join(dst, "si_%s_%04d.webp" % (anim, n))
        im.save(out, "WEBP", quality=92, method=6)
        n += 1
    print("%-6s <- %d frames -> %s (%d written)" % (anim, len(files), dst, n))
    return 0


def main():
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    force = "--force" in sys.argv
    if "--batch" in sys.argv:
        root = args[0]
        rc = 0
        for a in ANIMS:
            d = os.path.join(root, a)
            if os.path.isdir(d) and [f for f in glob.glob(os.path.join(d, "*")) if f.lower().endswith(EXT)]:
                rc |= ingest(a, d, force)
        return rc
    if len(args) != 2:
        print(__doc__)
        return 2
    rc = ingest(args[0], args[1], force)
    if rc == 0:
        subprocess.call([sys.executable, os.path.join(os.path.dirname(os.path.abspath(__file__)), "make_frames_tres.py")])
    return rc


if __name__ == "__main__":
    sys.exit(main())
