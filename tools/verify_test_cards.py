
import subprocess, urllib.parse, os, re, html, glob
EDGE = r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"
DOTNET = r"C:\Users\hkc\.dotnet\dotnet.exe"
ROOT = r"E:\ai\杀戮尖塔2mod"
WORK = os.path.join(ROOT, ".tools", "cscheck")
BASE = "http://127.0.0.1:8777/index.html?scale=3"

cards = [
  ("t1-bash",   dict(char="ironclad",   type="attack", rarity="common",   cost="2", name="重击",     cls="NonoBashCard",        target="AnyEnemy",  add="dmg_single:8/11,vulnerable:2/3")),
  ("t2-poison", dict(char="silent",     type="attack", rarity="common",   cost="1", name="淬毒刃",   cls="NonoPoisonBladeCard", target="AnyEnemy",  add="dmg_single:4/6,poison:3/5")),
  ("t3-focus",  dict(char="defect",     type="power",  rarity="uncommon", cost="2", name="重构核心", cls="NonoRefactorCoreCard",target="Self",      add="focus:2/3,draw:1/2")),
  ("t4-summon", dict(char="necrobinder",type="skill",  rarity="rare",     cost="1", name="亡者召还", cls="NonoRaiseDeadCard",   target="Self",      add="summon:6/8,block:8/11")),
  ("t5-star",   dict(char="regent",     type="skill",  rarity="uncommon", cost="1", name="星辉祷言", cls="NonoStarPrayerCard",  target="Self",      add="stars:3/4,block:6/8")),
  ("t6-doom",   dict(char="necrobinder",type="attack", rarity="rare",     cost="3", name="末日降临", cls="NonoDoomsdayCard",    target="AllEnemies",add="dmg_all:9/12,doom:6/8")),
]

fails = []
for tag, c in cards:
    url = BASE + "&" + urllib.parse.urlencode(c, safe="")
    dom = subprocess.run([EDGE, "--headless=new", "--disable-gpu", "--virtual-time-budget=6000",
                          "--dump-dom", url], capture_output=True, timeout=120).stdout.decode("utf-8", "replace")
    m = re.search(r'<pre class="code" id="cs">(.*?)</pre>', dom, re.S)
    if not m:
        fails.append((tag, "no <pre id=cs> in DOM")); print("NOCODE", tag); continue
    code = html.unescape(m.group(1))
    open(os.path.join(WORK, "Card.cs"), "w", encoding="utf-8").write(code)
    r = subprocess.run([DOTNET, "build", os.path.join(WORK, "GenProbe.csproj"), "-c", "Debug", "-v", "q", "-nologo"],
                       capture_output=True, text=True, encoding="utf-8", errors="replace", timeout=300)
    ok = r.returncode == 0
    errs = [l.strip() for l in (r.stdout + r.stderr).splitlines() if "error " in l]
    print(("OK   " if ok else "FAIL "), tag, len(code), "chars", ("" if ok else errs[:3]))
    if not ok: fails.append((tag, errs[:3]))

print("RESULT", "ALL_OK" if not fails else "FAILED " + str(fails))
