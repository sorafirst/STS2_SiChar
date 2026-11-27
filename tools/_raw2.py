import re,os,json
root=r'E:/ai/杀戮尖塔2mod'
D=root+'/mods_src/ModSiChar/Cards/'
zh=json.load(open(root+'/mods_src/GodotSiChar/SiChar/localization/zhs/cards.json',encoding='utf-8'))
order=['SiStrike','SiDefend','SiSeal','SiFurnace','SiRest','SiDust','SiAbyssWalk','SiBurst','SiForbiddenZone','SiGrandBridge','SiXirangForge','SiUnfading','SiMirror','SiDragon','SiQuell','SiCleanseNode','SiBeastHeart','SiCollapse','SiPivot','SiFortune','SiStratagem','SiQuench','SiCadence','SiBrushTip','SiInkDownpour','SiContest','SiInkSurge','SiInkArray','SiSoilPour','SiXirang']
out=[]
for c in order:
    txt=open(D+c+'.cs',encoding='utf-8').read()
    kw=sorted(set(re.findall(r'CardKeyword\.(\w+)',txt)))
    base=re.search(r'base\((\d+), CardType\.(\w+), CardRarity\.(\w+), TargetType\.(\w+)\)',txt)
    entry='SICHAR-'+re.sub(r'(?<!^)(?=[A-Z])','_',c).upper()
    tips=[zh.get(entry+'.tip.%d'%i,'') for i in (1,2,3)]
    out.append(json.dumps({'cls':c,'entry':entry,'title':zh.get(entry+'.title',''),'base':base.groups() if base else None,'kw':kw,'tip':tips,'desc':zh.get(entry+'.description',''),'growth':[zh.get(entry+'.stackTier.%d'%i,'') for i in (1,2,3)]},ensure_ascii=False))
open(root+'/docs/_raw2.jsonl','w',encoding='utf-8').write('\n'.join(out))
print('ok')