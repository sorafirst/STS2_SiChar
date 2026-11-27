from PIL import Image
import glob, os

src_dir = r'E:/ai/杀戮尖塔2mod/素材库/祀/frames'
out_dir = r'E:/ai/杀戮尖塔2mod/mods_src/GodotSiChar/SiChar/art/idle'
os.makedirs(out_dir, exist_ok=True)
for f in glob.glob(out_dir + '/*'):
    os.remove(f)

files = sorted(glob.glob(src_dir + '/*.png'))
box = None
for f in files:
    b = Image.open(f).getchannel('A').getbbox()
    box = b if box is None else (min(box[0], b[0]), min(box[1], b[1]), max(box[2], b[2]), max(box[3], b[3]))
pad = 10
w, h = Image.open(files[0]).size
x0, y0 = max(0, box[0] - pad), max(0, box[1] - pad)
x1, y1 = min(w, box[2] + pad), min(h, box[3] + pad)
cw, ch = x1 - x0, y1 - y0
TARGET_H = 400
tw = round(cw * TARGET_H / ch)
total = 0
for i, f in enumerate(files):
    im = Image.open(f).convert('RGBA').crop((x0, y0, x1, y1)).resize((tw, TARGET_H), Image.LANCZOS)
    out = os.path.join(out_dir, 'si_idle_%04d.webp' % i)
    im.save(out, 'WEBP', quality=88, method=4)   # method 6 每帧十几秒，会撞执行超时
    total += os.path.getsize(out)
print('crop', cw, ch, '->', tw, TARGET_H, 'frames', len(files), 'MB', round(total / 1048576, 2))

lines = ['[gd_resource type="SpriteFrames" load_steps=%d format=3]' % (len(files) + 1), '']
for i in range(len(files)):
    lines.append('[ext_resource type="Texture2D" path="res://SiChar/art/idle/si_idle_%04d.webp" id="1_%04d"]' % (i, i))
lines += ['', '[resource]', 'animations = [{', '"frames": [{']
lines.append(', '.join('{\n"duration": 1.0,\n"texture": ExtResource("1_%04d")\n}' % i for i in range(len(files))))
lines += ['}],', '"loop": true,', '"name": &"idle",', '"speed": 24.0', '}]']
open(r'E:/ai/杀戮尖塔2mod/mods_src/GodotSiChar/SiChar/art/si_idle_frames.tres', 'w', encoding='utf-8').write('\n'.join(lines))
print('tres ok')
