
import json, hashlib
p = "mods_src/GodotSiChar/SiChar/localization/zhs/powers.json"
j = json.load(open(p, encoding="utf-8"))
for k in sorted(x for x in j if "SI_FORTUNE_POWER" in x):
    print(k, "=>", j[k].replace("\n", " / "))
pck = open("dist/SiChar.pck","rb").read()
probe = "第 10 层起：[gold]格挡[/gold]不再于回合开始时清空".encode("utf-8")
print("pack contains t10 text:", probe in pck, "| pck md5", hashlib.md5(pck).hexdigest())
