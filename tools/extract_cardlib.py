
# -*- coding: utf-8 -*-
import io, json, os, re, sys
from PIL import Image

GD = r"E:\ai\杀戮尖塔2mod\game_decomp"
OUT_JSON = r"E:\ai\杀戮尖塔2mod\webui\data\cardlib-orig.json"
OUT_ART  = r"E:\ai\杀戮尖塔2mod\webui\data\orig"

POOLS = {
  "IroncladCardPool": "ironclad", "SilentCardPool": "silent", "DefectCardPool": "defect",
  "RegentCardPool": "regent", "NecrobinderCardPool": "necrobinder",
}

def slug(name):
    s = re.sub(r'([a-z0-9])([A-Z])', r'\1_\2', name)
    s = re.sub(r'([A-Z]+)([A-Z][a-z])', r'\1_\2', s)
    return s.upper()

loc = json.load(io.open(os.path.join(GD, "localization", "zhs", "cards.json"), encoding="utf-8"))

# 1. 池 -> 类名
pool_of = {}
for f in os.listdir(os.path.join(GD, "src", "Core", "Models", "CardPools")):
    stem = f[:-3]
    if stem not in POOLS: continue
    src = io.open(os.path.join(GD, "src", "Core", "Models", "CardPools", f), encoding="utf-8").read()
    for cls in re.findall(r'ModelDb\.Card<(\w+)>\(\)', src):
        pool_of[cls] = POOLS[stem]

# 2. 每张卡的构造参数
base_re = re.compile(r'base\(\s*(-?\d+)\s*,\s*CardType\.(\w+)\s*,\s*CardRarity\.(\w+)\s*,\s*TargetType\.(\w+)')
# CanonicalVars 里的数值：new DamageVar(8m) / new PowerVar<VulnerablePower>(2m) / new RepeatVar(2)
var_re = re.compile(r'new (\w+?)Var(?:<(\w+)>)?\(\s*(-?[\d.]+)\s*m?')
dyn_re = re.compile(r'new DynamicVar\(\s*"(\w+)"\s*,\s*(-?[\d.]+)\s*m?')
token_re = re.compile(r'\{(\w+):[^}]*\}')

def card_vars(src):
    head = src.split('OnPlay', 1)[0]
    out = {}
    for m in var_re.finditer(head):
        kind, generic, num = m.group(1), m.group(2), m.group(3)
        name = generic if generic else kind
        try: out[name] = float(num) if '.' in num else int(num)
        except ValueError: pass
    for m in dyn_re.finditer(head):
        try: out[m.group(1)] = float(m.group(2)) if '.' in m.group(2) else int(m.group(2))
        except ValueError: pass
    return out
records, missing_loc, missing_art, missing_vars = [], [], [], []
ATLAS = {}
def atlas_img(name):
    if name not in ATLAS:
        ATLAS[name] = Image.open(os.path.join(GD, "images", "atlases", name)).convert("RGBA")
    return ATLAS[name]
for cls, pool in sorted(pool_of.items()):
    p = os.path.join(GD, "src", "Core", "Models", "Cards", cls + ".cs")
    if not os.path.exists(p):
        continue
    src = io.open(p, encoding="utf-8").read()
    m = base_re.search(src)
    if not m:
        continue
    cost, ctype, rarity, target = int(m.group(1)), m.group(2).lower(), m.group(3).lower(), m.group(4)
    entry = slug(cls)
    title = loc.get(entry + ".title")
    desc  = loc.get(entry + ".description")
    if title is None:
        missing_loc.append(entry); title = cls
    if desc is None: desc = ""
    # 3. 立绘
    tres = os.path.join(GD, "images", "atlases", "card_atlas.sprites", pool, entry.lower() + ".tres")
    relpic = None
    if os.path.exists(tres):
        t = io.open(tres, encoding="utf-8").read()
        mr = re.search(r'region = Rect2\((\d+),\s*(\d+),\s*(\d+),\s*(\d+)\)', t)
        ma = re.search(r'path="res://images/atlases/([^"]+\.png)"', t)
        if mr and ma:
            atlas = atlas_img(ma.group(1))
            box = tuple(int(mr.group(i)) for i in (1,2,3,4))
            box = (box[0], box[1], box[0]+box[2], box[1]+box[3])
            img = atlas.crop(box).resize((250,190), Image.LANCZOS)
            d = os.path.join(OUT_ART, pool)
            os.makedirs(d, exist_ok=True)
            fn = entry.lower() + ".png"
            img.save(os.path.join(d, fn))
            relpic = "data/orig/%s/%s" % (pool, fn)
    if relpic is None:
        missing_art.append(pool + "/" + entry)

    cardvars = card_vars(src)
    unresolved = [t for t in token_re.findall(desc) if t not in cardvars]
    if unresolved: missing_vars.append((entry, unresolved))

    records.append({
        "char": pool, "type": ctype, "rarity": rarity, "cost": cost,
        "name": title, "desc": desc, "cls": cls, "entry": entry, "target": target,
        "showup": False, "pic": relpic, "blocks": [], "vars": cardvars, "src": "原版",
        "savedAt": "2026-10-27 00:00:00"
    })

# 4. 只保留编辑器能画的类型
records = [r for r in records if r["type"] in ("attack","skill","power")]
records.sort(key=lambda r: (r["char"], r["rarity"], r["type"], r["entry"]))
io.open(OUT_JSON, "w", encoding="utf-8", newline="").write(json.dumps(records, ensure_ascii=False, indent=1))

from collections import Counter
print("cards:", len(records))
print("per char:", dict(Counter(r["char"] for r in records)))
print("per rarity:", dict(Counter(r["rarity"] for r in records)))
print("missing loc:", len(missing_loc), missing_loc[:5])
print("missing art:", len(missing_art), missing_art[:5])
print("cards with unresolved tokens:", len(missing_vars), "of", len(records))
print("top unresolved:", missing_vars[:8])
print("sample vars:", records[0]["entry"], records[0]["vars"])
