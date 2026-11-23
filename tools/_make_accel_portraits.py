
import os
from PIL import Image
src = r"E:/ai/杀戮尖塔2mod/mods_src/GodotSiChar/SiChar/art/si_ink_big.png"
outdir = r"E:/ai/杀戮尖塔2mod/mods_src/GodotSiChar/images/packed/card_portraits/si"
os.makedirs(outdir, exist_ok=True)
base = Image.open(src).convert("RGBA")
names = ["sichar-si_brush_tip.png", "sichar-si_ink_downpour.png", "sichar-si_contest.png"]
for n in names:
    # 250x190 居中裁切：按高度缩到 190，再取中间 250 宽
    im = base.copy()
    h = 190
    w = int(im.width * h / im.height)
    im = im.resize((max(w, 250), h), Image.LANCZOS)
    left = (im.width - 250) // 2
    im = im.crop((left, 0, left + 250, 190))
    im.save(os.path.join(outdir, n))
    print(n, im.size)
