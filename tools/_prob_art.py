from PIL import Image
base=r'E:/ai/杀戮尖塔2mod/mods_src/GodotSiChar/'
for p in [base+'SiChar/art/si_relic.png', base+'SiChar/art/si_relic_outline.png', base+'images/relics/sichar-si_shu_rang.png']:
    im=Image.open(p); print(p.split('GodotSiChar/')[1], im.size, im.mode)
