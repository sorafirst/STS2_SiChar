
from PIL import Image, ImageDraw, ImageFont
import os
S = r"E:\ai\杀戮尖塔2mod\screenshots"
FB = r"C:\Windows\Fonts\msyhbd.ttc"
FR = r"C:\Windows\Fonts\msyh.ttc"
items = [
  ("card-t1-bash.png",   "重击",     "铁甲战士 · 攻击 · 普通 · 2费", "造成8点伤害。给予2层易伤。"),
  ("card-t2-poison.png", "淬毒刃",   "静默猎手 · 攻击 · 普通 · 1费", "造成4点伤害。给予3层中毒。"),
  ("card-t3-focus.png",  "重构核心", "故障机器人 · 能力 · 罕见 · 2费", "获得2点集中。抽1张牌。"),
  ("card-t4-summon.png", "亡者召还", "亡灵法师 · 技能 · 稀有 · 1费", "召唤6。获得8点格挡。"),
  ("card-t5-star.png",   "星辉祷言", "王 · 技能 · 罕见 · 1费",        "获得3点星辉。获得6点格挡。"),
  ("card-t6-doom.png",   "末日降临", "亡灵法师 · 攻击 · 稀有 · 3费", "对全体造成9点伤害。给予全体6层灾厄。"),
]
CW, CH, GAP, PAD = 330, 450, 20, 26
LAB = 78
cols, rows = 3, 2
Wt = PAD*2 + CW*cols + GAP*(cols-1)
Ht = PAD*2 + (CH+LAB)*rows + GAP*(rows-1)
sheet = Image.new("RGBA", (Wt, Ht), (18,16,14,255))
d = ImageDraw.Draw(sheet)
f1 = ImageFont.truetype(FB, 22)
f2 = ImageFont.truetype(FR, 15)
f3 = ImageFont.truetype(FR, 14)
for i, (fn, name, meta, desc) in enumerate(items):
    im = Image.open(os.path.join(S, fn)).convert("RGBA").resize((CW, int(im_h := 0) or CH), Image.LANCZOS) if False else Image.open(os.path.join(S, fn)).convert("RGBA")
    im = im.resize((CW, CH), Image.LANCZOS)
    r, c = divmod(i, cols)
    x = PAD + c*(CW+GAP); y = PAD + r*(CH+LAB+GAP)
    sheet.alpha_composite(im, (x, y))
    ty = y + CH + 6
    d.text((x, ty), name, font=f1, fill=(242,193,78,255))
    d.text((x, ty+30), meta, font=f2, fill=(190,180,160,255))
    d.text((x, ty+52), desc, font=f3, fill=(140,132,118,255))
out = os.path.join(S, "cards-test-sheet.png")
sheet.convert("RGB").save(out, quality=95)
print(out, sheet.size, os.path.getsize(out))
