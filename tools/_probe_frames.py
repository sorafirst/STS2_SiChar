from PIL import Image
import glob, os
fs = sorted(glob.glob(r'E:/ai/杀戮尖塔2mod/素材库/祀/frames/*.png'))
print('count', len(fs))
ims = [Image.open(f) for f in fs[:3]]
for f, im in zip(fs[:3], ims):
    print(os.path.basename(f), im.size, im.mode, os.path.getsize(f))
alphas = [im.getchannel('A').getbbox() if im.mode == 'RGBA' else None for im in ims]
print('bbox', alphas)
print('total MB', round(sum(os.path.getsize(f) for f in fs)/1048576, 1))
