import re,os,json
root=r'E:/ai/杀戮尖塔2mod'
D=root+'/mods_src/ModSiChar/Cards/'
zh=json.load(open(root+'/mods_src/GodotSiChar/SiChar/localization/zhs/cards.json',encoding='utf-8'))
order=['SiStrike','SiDefend','SiSeal','SiFurnace','SiRest','SiDust','SiAbyssWalk','SiBurst','SiForbiddenZone','SiGrandBridge','SiXirangForge','SiUnfading','SiMirror','SiDragon','SiQuell','SiCleanseNode','SiBeastHeart','SiCollapse','SiPivot','SiFortune','SiStratagem','SiQuench','SiCadence','SiBrushTip','SiInkDownpour','SiContest','SiInkSurge','SiInkArray','SiSoilPour','SiXirang']
def snake(n):
    s=re.sub(r'(?<!^)(?=[A-Z])','_',n).lower()
    return s
out=[]
for c in order:
    p=D+c+'.cs'
    txt=open(p,encoding='utf-8').read() if os.path.exists(p) else ''
    vars=re.findall(r'new (\w+Var)\(([^)]*)\)', txt)
    ups=re.findall(r'(\w+)\.UpgradeValueBy\(([^)]*)\)', txt)
    base=re.search(r'base\((\d+), CardType\.(\w+), CardRarity\.(\w+), TargetType\.(\w+)\)', txt)
    entry='SICHAR-'+snake(c).upper()
    desc=zh.get(entry+'.description','')
    title=zh.get(entry+'.title','')
    out.append('%s|%s|%s|%s|%s|%s|%s'%(title,c,base.groups() if base else '?',vars,ups,desc.replace(chr(10),' / '),'EXISTS' if entry+'.description' in zh else 'NO_LOC:'+entry))
open(root+'/docs/_raw.txt','w',encoding='utf-8').write('\n'.join(out))
print('ok')