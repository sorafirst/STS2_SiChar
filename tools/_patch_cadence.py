# -*- coding: utf-8 -*-
from PIL import Image, ImageDraw
p = r"E:/ai/杀戮尖塔2mod/素材库/祀/卡面设计/稀有/行度/立绘-250x190.png"
im = Image.open(p).convert("RGB")
# 左下角 UI 角标：用附近背景色填掉 18x18
patch = im.crop((22, 168, 40, 186)).resize((1, 1), Image.LANCZOS).getpixel((0, 0))
d = ImageDraw.Draw(im)
d.rectangle([0, 170, 19, 189], fill=patch)
im.save(p)
im.resize((750, 570), Image.LANCZOS).save(p.replace("立绘-250x190.png", "背景图.png"))
print("patched", patch)
