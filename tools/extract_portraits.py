import re, os
from PIL import Image
ROOT = "E:/ai/杀戮尖塔2mod/game_decomp/images/atlases"
OUT  = "E:/ai/杀戮尖塔2mod/webui/data/art"
os.makedirs(OUT, exist_ok=True)
picks = [
  ("ironclad","bash"),("ironclad","bludgeon"),("silent","deadly_poison"),
  ("defect","defragment"),("defect","zap"),("necrobinder","afterlife"),
  ("necrobinder","countdown"),("regent","gather_light"),("colorless","apotheosis"),
  ("necrobinder","deathbringer"),("silent","backflip"),("regent","celestial_might"),
]
cache = {}
done = []
for pool, name in picks:
    p = f"{ROOT}/card_atlas.sprites/{pool}/{name}.tres"
    if not os.path.exists(p):
        print("MISS", pool, name); continue
    t = open(p, encoding="utf-8").read()
    m = re.search(r"region = Rect2\(([\d.]+), ([\d.]+), ([\d.]+), ([\d.]+)\)", t)
    a = re.search(r"path=\"res://images/atlases/([^\"]+)\"", t)
    if not (m and a):
        print("NOFMT", pool, name); continue
    x, y, w, h = [float(v) for v in m.groups()]
    src = f"{ROOT}/{a.group(1)}"
    if src not in cache:
        cache[src] = Image.open(src).convert("RGBA")
    im = cache[src].crop((int(x), int(y), int(x+w), int(y+h)))
    out = f"{OUT}/{pool}_{name}.png"
    im.save(out)
    done.append((pool, name, im.size[0], im.size[1], os.path.getsize(out)))
for d in done: print("OK", d)