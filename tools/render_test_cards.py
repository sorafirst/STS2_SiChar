
import subprocess, urllib.parse, os
EDGE = r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"
OUT  = r"E:\ai\杀戮尖塔2mod\screenshots"
BASE = "http://127.0.0.1:8777/index.html?bare=1&scale=3"

cards = [
  dict(file="t1-bash",   char="ironclad",   type="attack", rarity="common",   cost="2", name="重击",
       cls="NonoBashCard", target="AnyEnemy", pic="data/art/ironclad_bash.png",
       add="dmg_single:8/11,vulnerable:2/3"),
  dict(file="t2-poison", char="silent",     type="attack", rarity="common",   cost="1", name="淬毒刃",
       cls="NonoPoisonBladeCard", target="AnyEnemy", pic="data/art/silent_deadly_poison.png",
       add="dmg_single:4/6,poison:3/5"),
  dict(file="t3-focus",  char="defect",     type="power",  rarity="uncommon", cost="2", name="重构核心",
       cls="NonoRefactorCoreCard", target="Self", pic="data/art/defect_defragment.png",
       add="focus:2/3,draw:1/2"),
  dict(file="t4-summon", char="necrobinder",type="skill",  rarity="rare",     cost="1", name="亡者召还",
       cls="NonoRaiseDeadCard", target="Self", pic="data/art/necrobinder_afterlife.png",
       add="summon:6/8,block:8/11"),
  dict(file="t5-star",   char="regent",     type="skill",  rarity="uncommon", cost="1", name="星辉祷言",
       cls="NonoStarPrayerCard", target="Self", pic="data/art/regent_gather_light.png",
       add="stars:3/4,block:6/8"),
  dict(file="t6-doom",   char="necrobinder",type="attack", rarity="rare",     cost="3", name="末日降临",
       cls="NonoDoomsdayCard", target="AllEnemies", pic="data/art/necrobinder_deathbringer.png",
       add="dmg_all:9/12,doom:6/8"),
]

W, H = 1008, 1374
for c in cards:
    q = {k:v for k,v in c.items() if k != "file"}
    url = BASE + "&" + urllib.parse.urlencode(q, safe="")
    png = os.path.join(OUT, "card-" + c["file"] + ".png")
    if os.path.exists(png): os.remove(png)
    subprocess.run([EDGE, "--headless=new", "--disable-gpu", "--hide-scrollbars",
                    f"--window-size={W},{H}", "--virtual-time-budget=6000",
                    f"--screenshot={png}", url],
                   stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=120)
    print(("OK  " if os.path.exists(png) else "FAIL"), c["file"], os.path.getsize(png) if os.path.exists(png) else 0)
