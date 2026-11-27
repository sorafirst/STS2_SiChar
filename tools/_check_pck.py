
import hashlib, os
for p in ["dist/SiChar.pck", "mods_src/ModSiChar/bin/Debug/SiChar.dll"]:
    b = open(p, "rb").read()
    print(p, len(b), hashlib.md5(b).hexdigest())
d = open("dist/SiChar.pck", "rb").read()
for k in [b"smartDescription.t10", b"SI_FORTUNE_POWER.smartDescription", b"{Sn}", b"{Vv}"]:
    print(k, d.count(k))
