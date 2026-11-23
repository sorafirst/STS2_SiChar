
import json, re, html, io, subprocess, sys, urllib.parse
EDGE = r"C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe"
ROOT = r"E:/ai/杀戮尖塔2mod"
def gen(params):
    q = urllib.parse.urlencode(params)
    url = "http://127.0.0.1:8777/index.html?" + q
    dom = subprocess.run([EDGE, "--headless=new", "--disable-gpu", "--virtual-time-budget=8000", "--dump-dom", url],
                         capture_output=True, text=True, encoding="utf-8", errors="replace")
    m = re.search(r'<pre class="code" id="cs">(.*?)</pre>', dom.stdout, re.S)
    if not m: return None, "NO <pre> (page not rendered?)"
    return html.unescape(m.group(1)), None

cases = [
  ("bash2",   dict(char="ironclad", type="attack", rarity="common", cost=2, cls="T1Card", target="AnyEnemy", add="dmg_single,vulnerable")),
  ("multi",   dict(char="ironclad", type="attack", rarity="common", cost=1, cls="T2Card", target="AnyEnemy", add="dmg_multi")),
  ("aoe",     dict(char="ironclad", type="attack", rarity="common", cost=2, cls="T3Card", target="AllEnemies", add="dmg_all_repeat")),
  ("defense", dict(char="ironclad", type="skill",  rarity="common", cost=1, cls="T4Card", target="Self", add="block_draw")),
  ("necro",   dict(char="necrobinder", type="skill", rarity="uncommon", cost=1, cls="T5Card", target="Self", add="summon,heal")),
  ("osty",    dict(char="necrobinder", type="attack", rarity="common", cost=1, cls="T6Card", target="AnyEnemy", add="dmg_osty")),
  ("forge",   dict(char="regent", type="skill", rarity="uncommon", cost=2, cls="T7Card", target="Self", add="block_forge,forge")),
  ("star",    dict(char="regent", type="skill", rarity="common", cost=0, cls="T8Card", target="Self", add="energy,stars,draw")),
  ("debuffA", dict(char="necrobinder", type="skill", rarity="common", cost=1, cls="T9Card", target="AnyEnemy", add="weak_all")),
  ("buffall", dict(char="ironclad", type="power", rarity="uncommon", cost=1, cls="TA Card".replace(" ",""), target="Self", add="strength,dexterity,focus,thorns,vigor,plating,intangible")),
  ("hpcost",  dict(char="ironclad", type="attack", rarity="common", cost=2, cls="TBCard", target="AllEnemies", add="dmg_hp")),
  ("exhaust", dict(char="ironclad", type="skill", rarity="rare", cost=1, cls="TCCard", target="Self", add="block,exhaust")),
]
ok = True
for name, params in cases:
    code, err = gen(params)
    if err:
        print(name, "GEN-FAIL", err); ok = False; continue
    io.open(ROOT + "/.tools/cscheck/Card.cs", "w", encoding="utf-8", newline="\n").write(code)
    b = subprocess.run([r"C:/Users/hkc/.dotnet/dotnet.exe", "build", ROOT + "/.tools/cscheck/GenProbe.csproj", "-c", "Debug", "-v", "q"],
                       capture_output=True, text=True, encoding="utf-8", errors="replace")
    errs = [l for l in b.stdout.splitlines() if ": error " in l]
    if errs:
        ok = False
        print(name, "COMPILE-FAIL", len(errs))
        for l in errs[:3]: print("   ", l.strip()[:180])
    else:
        print(name, "OK")
print("ALL_OK" if ok else "HAS_FAILURES")
