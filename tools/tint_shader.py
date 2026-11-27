
import json, math, os
import numpy as np
from PIL import Image

ROOT = r"E:/ai/杀戮尖塔2mod"
A = ROOT + "/webui/assets"

RGB2YIQ = np.array([[0.2989,0.5870,0.1140],
                    [0.5959,-0.2774,-0.3216],
                    [0.2115,-0.5229,0.3114]])
YIQ2RGB = np.linalg.inv(RGB2YIQ)

def tint(img, h, s, v):
    a = np.asarray(img.convert("RGBA"), dtype=np.float64) / 255.0
    rgb = a[..., :3]; alpha = a[..., 3:]
    yiq = rgb @ RGB2YIQ.T
    th = (1.0 - h) * 2.0 * math.pi
    c, sn = math.cos(th), math.sin(th)
    Y, I, Q = yiq[..., 0], yiq[..., 1], yiq[..., 2]
    I2 = I * c - Q * sn
    Q2 = I * sn + Q * c
    yiq2 = np.stack([Y, I2 * s, Q2 * s], axis=-1)
    rgb2 = (yiq2 @ YIQ2RGB.T) * v
    out = np.concatenate([np.clip(rgb2, 0.0, 1.0), alpha], axis=-1)
    return Image.fromarray((out * 255.0 + 0.5).astype(np.uint8), "RGBA")

FRAMES = {"red": (0.025,0.85,1.0), "blue": (0.55,0.9,1.0), "green": (0.32,0.45,1.2),
          "pink": (0.965,0.55,1.2), "orange": (0.12,1.5,1.2), "colorless": (1.0,0.0,1.2),
          "curse": (0.85,0.05,0.55), "quest": (1.0,1.0,1.0)}
BANNERS = {"common": (1.0,0.0,0.85), "uncommon": (1.0,1.0,1.0), "rare": (0.563,1.198,1.14),
           "curse": (0.27,1.1,0.9), "status": (0.634,0.35,0.8), "event": (0.875,0.85,0.9),
           "ancient": (0.0,0.2,0.9), "quest": (0.515,1.727,0.9)}
CHAR_POOL = {"ironclad":"red","silent":"green","defect":"blue","regent":"orange",
             "necrobinder":"pink","colorless":"colorless","curse":"curse","quest":"quest"}
TYPES = ["attack","skill","power"]

def ensure(p):
    os.makedirs(p, exist_ok=True)

ensure(A + "/frames_t"); ensure(A + "/banners_t"); ensure(A + "/borders_t")

made = []
for ch, pool in CHAR_POOL.items():
    h, s, v = FRAMES[pool]
    for t in TYPES:
        src = f"{A}/frames/card_frame_{t}_s.png"
        if not os.path.exists(src): continue
        img = tint(Image.open(src), h, s, v)
        out = f"{A}/frames_t/{ch}_{t}.png"
        img.save(out); made.append(out)
    # portrait border follows rarity, but keep per-char variant for legacy
for t in TYPES:
    src = f"{A}/borders/card_portrait_border_{t}_s.png"
    if not os.path.exists(src): continue
    for rar, (h, s, v) in BANNERS.items():
        img = tint(Image.open(src), h, s, v)
        img.save(f"{A}/borders_t/{rar}_{t}.png"); made.append(f"borders_t/{rar}_{t}.png")

srcb = A + "/banners/card_banner.png"
for rar, (h, s, v) in BANNERS.items():
    img = tint(Image.open(srcb), h, s, v)
    img.save(f"{A}/banners_t/{rar}.png"); made.append(f"banners_t/{rar}.png")

# also frame for ancient/quest direct tint
for extra, key in [("ancient", None), ("quest", "quest")]:
    src = f"{A}/frames/card_frame_{extra}_s.png"
    if os.path.exists(src):
        base = tint(Image.open(src), 1.0, 0.0, 1.0) if key is None else tint(Image.open(src), 1.0, 1.0, 1.0)
        base.save(f"{A}/frames_t/{extra}.png"); made.append(f"frames_t/{extra}.png")

print("written", len(made))

# sample colors for eyeball check
for name in ["frames_t/ironclad_attack.png", "frames_t/necrobinder_attack.png", "banners_t/rare.png", "banners_t/common.png"]:
    im = Image.open(A + "/" + name).convert("RGBA")
    print(name, im.size, im.getpixel((8, 30)), im.getpixel((im.size[0]//2, 10)))
