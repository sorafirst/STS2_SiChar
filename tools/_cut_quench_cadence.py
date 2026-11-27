# -*- coding: utf-8 -*-
import os
from PIL import Image

JOBS = [
    (r"C:/Users/hkc/.dsh/attachments/v1/objects/27/27d71c27885558c66087e4a2d4e353a13c16d10dc2e8a4d3ed93b8e800df6a5b",
     r"E:/ai/杀戮尖塔2mod/素材库/祀/卡面设计/罕见/解燥/背景图.png",
     r"si_quench", 120),
    (r"C:/Users/hkc/.dsh/attachments/v1/objects/8f/8fd0286ff18887e50db237fdd1316958a49e4a54a2bad0deebd0853799893cbd",
     r"E:/ai/杀戮尖塔2mod/素材库/祀/卡面设计/稀有/行度/背景图.png",
     r"si_cadence", 120),
]
ART = r"E:/ai/杀戮尖塔2mod/mods_src/GodotSiChar/SiChar/art"

for src, dst, stem, cutTop in JOBS:
    os.makedirs(os.path.dirname(dst), exist_ok=True)
    im = Image.open(src).convert("RGBA")
    w, h = im.size
    im = im.crop((0, min(cutTop, h // 8), w, h))
    w, h = im.size
    ratio = 250 / 190
    if w / h > ratio:
        cw = round(h * ratio); ch = h
    else:
        cw = w; ch = round(w / ratio)
    x0 = (w - cw) // 2; y0 = (h - ch) // 2
    card = im.crop((x0, y0, x0 + cw, y0 + ch))
    # 立绘：250x190
    big = card.resize((750, 570), Image.LANCZOS)
    big.save(dst)
    card.resize((250, 190), Image.LANCZOS).save(dst.replace("背景图.png", "立绘-250x190.png"))
    # 图标：从卡片中心取正方形（保留主体）
    side = min(card.size)
    cx, cy = card.width // 2, card.height // 2
    sq = card.crop((cx - side // 2, cy - side // 2, cx + side // 2, cy + side // 2))
    sq.resize((64, 64), Image.LANCZOS).save(os.path.join(ART, stem + "_icon.png"))
    sq.resize((256, 256), Image.LANCZOS).save(os.path.join(ART, stem + "_big.png"))
    print(stem, "crop", (x0, y0, cw, ch), "->", dst)
