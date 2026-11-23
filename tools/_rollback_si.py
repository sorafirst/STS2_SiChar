# -*- coding: utf-8 -*-
import json, os, shutil, glob
ROOT = r"E:/ai/杀戮尖塔2mod"
KEEP_CLS = ["SiStrike","SiDefend","SiRest","SiVigor","SiRend","SiAuthority"]
KEEP_SHORT = ["strike","defend","rest","vigor","rend","authority"]

# 1) 卡类
cdir = os.path.join(ROOT, "mods_src/ModSiChar/Cards")
removed_cards = []
for f in os.listdir(cdir):
    if f.endswith(".cs") and f[:-3] not in KEEP_CLS:
        os.remove(os.path.join(cdir, f)); removed_cards.append(f[:-3])

# 2) Powers 整个目录
pdir = os.path.join(ROOT, "mods_src/ModSiChar/Powers")
shutil.rmtree(pdir, ignore_errors=True)

# 3) 池子回退到 6 张
pool = os.path.join(ROOT, "mods_src/ModSiChar/Pools/SiCardPool.cs")
src = open(pool, encoding="utf-8").read()
start = src.index("protected override CardModel[] GenerateAllCards()")
src = src[:start] + """protected override CardModel[] GenerateAllCards() => new CardModel[]
    {
        ModelDb.Card<SiStrike>(),
        ModelDb.Card<SiDefend>(),
        ModelDb.Card<SiRest>(),
        ModelDb.Card<SiVigor>(),
        ModelDb.Card<SiRend>(),
        ModelDb.Card<SiAuthority>()
    };
}
"""
open(pool, "w", encoding="utf-8", newline="\n").write(src)

# 4) 本地化只留 6 张
for lang in ("zhs","eng"):
    p = os.path.join(ROOT, "mods_src/GodotSiChar/SiChar/localization", lang, "cards.json")
    d = json.load(open(p, encoding="utf-8"))
    d = {k:v for k,v in d.items() if any(k.startswith("SICHAR-SI_"+s.upper()+".") for s in KEEP_SHORT)}
    json.dump(d, open(p,"w",encoding="utf-8"), ensure_ascii=False, indent=2)
    pp = os.path.join(ROOT, "mods_src/GodotSiChar/SiChar/localization", lang, "powers.json")
    if os.path.exists(pp): os.remove(pp)

# 5) 立绘：只留 6 张
adir = os.path.join(ROOT, "mods_src/GodotSiChar/images/packed/card_portraits/si")
removed_art = []
for f in os.listdir(adir):
    if f.endswith(".png") and not any(f == "sichar-si_%s.png" % s for s in KEEP_SHORT):
        os.remove(os.path.join(adir, f)); removed_art.append(f)
    elif f.endswith(".import") and not any(f == "sichar-si_%s.png.import" % s for s in KEEP_SHORT):
        os.remove(os.path.join(adir, f))

# 6) 能量文字图标（修 bug）：24x24 sprite_fonts
from PIL import Image
sf = os.path.join(ROOT, "mods_src/GodotSiChar/images/packed/sprite_fonts")
os.makedirs(sf, exist_ok=True)
src_icon = os.path.join(ROOT, "mods_src/GodotSiChar/SiChar/art/si_energy_icon.png")
im = Image.open(src_icon).convert("RGBA")
im.resize((24,24), Image.LANCZOS).save(os.path.join(sf, "si_energy_icon.png"))
print("sprite_fonts icon:", Image.open(os.path.join(sf,"si_energy_icon.png")).size)

# 7) 编辑器卡库回收
libp = os.path.join(ROOT, "webui/data/cardlib-si.json")
lib = json.load(open(libp, encoding="utf-8"))
lib = [r for r in lib if r.get("cls") in KEEP_CLS]
json.dump(lib, open(libp,"w",encoding="utf-8"), ensure_ascii=False, indent=1)
wadir = os.path.join(ROOT, "webui/data/art")
for f in glob.glob(os.path.join(wadir, "si_*.png")):
    name = os.path.basename(f)[3:-4]
    if name not in KEEP_SHORT: os.remove(f)

# 8) 素材库：删 34 个目录
mat = os.path.join(ROOT, "素材库/祀/卡面设计")
kept_zh = {"打击","防御","小憩","岁痕","裂岁","岁之权能"}
removed_dirs = []
for rar in ("初始牌","普通","罕见","稀有"):
    d = os.path.join(mat, rar)
    if not os.path.isdir(d): continue
    for name in os.listdir(d):
        if name in kept_zh: continue
        p = os.path.join(d, name)
        if os.path.isdir(p): shutil.rmtree(p); removed_dirs.append(rar + "/" + name)

# 9) 索引里删掉新增章节
idxp = os.path.join(mat, "索引.md")
idx = open(idxp, encoding="utf-8").read()
cut = idx.find("\n## 39 张体系卡")
if cut > 0: idx = idx[:cut] + "\n"
open(idxp,"w",encoding="utf-8").write(idx)

# 10) 删除设计/实现文档与生成器
for f in ["docs/祀-卡牌实现-39张.md", "docs/祀-卡牌设计-体系方案.md",
          "tools/gen_si_cards.py", "tools/gen_si_loc.py", "tools/gen_si_material.py",
          "tools/_si_cards_meta.json"]:
    p = os.path.join(ROOT, f)
    if os.path.exists(p): os.remove(p)

print("removed cards:", len(removed_cards))
print("removed portraits:", len(removed_art))
print("lib now:", len(lib))
print("removed material dirs:", len(removed_dirs))
