from PIL import Image, ImageDraw, ImageFont
import os

OUT = "E:/ai/杀戮尖塔2mod/docs"
os.makedirs(OUT, exist_ok=True)

GW, GH = 1344, 1024
img = Image.new("RGB", (GW, GH), (26, 24, 30))
d = ImageDraw.Draw(img, "RGBA")

crop_h = round(GW * 19 / 25)
top_off = (GH - crop_h) // 2

sw, sh = int(GW * 0.84), int(crop_h * 0.84)
sx, sy = (GW - sw) // 2, top_off + (crop_h - sh) // 2
d.rectangle([sx, sy, sx + sw, sy + sh], outline=(120, 220, 160, 255), width=4)

k = GW / 250.0
pw, ph = int(61 * k), int(37 * k)
px = GW // 2 - pw // 2
py = top_off + crop_h - ph
d.rectangle([px, py, px + pw, py + ph], outline=(240, 110, 110, 255), width=4)

d.rectangle([0, top_off, GW - 1, top_off + crop_h], outline=(255, 210, 90, 255), width=3)

font = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 30)
small = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 24)
d.text((24, 20), f"AI 出图参考：{GW}x{GH}  (25:19)", font=font, fill=(255, 255, 255))
d.text((24, 62), f"黄框 = 保留的 25:19 区域 {GW}x{crop_h}，上下多余 3px 自动裁掉", font=small, fill=(255, 210, 90))
d.text((24, 96), "绿框 = 安全区（四周留 8%，别把脸放在框外）", font=small, fill=(120, 220, 160))
d.text((24, 130), f"红框 = 类型牌遮挡区 {pw}x{ph}，这里别放关键内容", font=small, fill=(240, 110, 110))
d.text((24, GH - 40), "最终缩到 250x190 入包", font=small, fill=(200, 200, 205))

tmpl = os.path.join(OUT, "卡面立绘-构图模板-1344x1024.png")
img.save(tmpl)
print("template", img.size)

demo = Image.linear_gradient("L").resize((GW, GH)).convert("RGB")
tw = min(GW, round(GH * 25 / 19)); th = round(tw * 19 / 25)
left = (GW - tw) // 2; top = (GH - th) // 2
out = demo.crop((left, top, left + tw, top + th)).resize((250, 190), Image.LANCZOS)
p = os.path.join(OUT, "portrait-250x190-demo.png")
out.save(p)
print("demo crop box", (left, top, tw, th), "->", out.size)

for g in (1280, 1536, 1024):
    h = round(g * 19 / 25)
    print(f"{g}x{round(g*19/25)} exact-25:19, aspect={g/h:.4f}")

