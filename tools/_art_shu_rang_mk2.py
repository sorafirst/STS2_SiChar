from PIL import Image, ImageDraw, ImageFont
import os
root = r'E:/ai/杀戮尖塔2mod/mods_src/GodotSiChar/'
base_big = Image.open(root + 'images/relics/sichar-si_shu_rang.png').convert('RGBA')
base_small = Image.open(root + 'SiChar/art/si_relic.png').convert('RGBA')

fonts = [r'C:/Windows/Fonts/georgiab.ttf', r'C:/Windows/Fonts/timesbd.ttf', r'C:/Windows/Fonts/arialbd.ttf']
font_path = next((f for f in fonts if os.path.exists(f)), None)
print('font', font_path)

def mark(canvas, size, ratio=0.34):
    d = ImageDraw.Draw(canvas)
    px = max(8, round(size[0] * ratio))
    font = ImageFont.truetype(font_path, px)
    text = 'II'
    box = d.textbbox((0, 0), text, font=font, stroke_width=max(1, px // 14))
    tw, th = box[2] - box[0], box[3] - box[1]
    x = size[0] - tw - round(size[0] * 0.03) - box[0]
    y = size[1] - th - round(size[1] * 0.03) - box[1]
    d.text((x, y), text, font=font, fill=(226, 250, 230, 255),
           stroke_width=max(1, px // 14), stroke_fill=(12, 40, 24, 255))
    return canvas

mark(base_big.copy(), (162, 138)).save(root + 'images/relics/sichar-si_shu_rang_mk2.png')
small = mark(base_small.copy(), (81, 69), 0.38); small.save(root + 'SiChar/art/si_relic_mk2.png')
alpha = small.getchannel('A').point(lambda a: 255 if a > 40 else 0)
outline = Image.new('RGBA', small.size, (0, 0, 0, 0))
outline.paste(Image.new('RGBA', small.size, (255, 255, 255, 255)), (0, 0), alpha)
outline.save(root + 'SiChar/art/si_relic_mk2_outline.png')
print('ok')
