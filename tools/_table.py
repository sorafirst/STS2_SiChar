import json,re
root=r'E:/ai/杀戮尖塔2mod'
lib=json.load(open(root+'/webui/data/cardlib-si.json',encoding='utf-8'))
src=open(root+'/mods_src/ModSiChar/Pools/SiCardPool.cs',encoding='utf-8').read()
pool=re.findall(r'ModelDb\.Card<(\w+)>\(\)', src)
by={e['cls']:e for e in lib}
order=['SiStrike','SiDefend','SiSeal','SiFurnace','SiRest','SiDust','SiAbyssWalk','SiBurst','SiForbiddenZone','SiGrandBridge','SiXirangForge','SiUnfading','SiMirror','SiDragon','SiQuell','SiCleanseNode','SiBeastHeart','SiCollapse','SiPivot','SiFortune','SiStratagem','SiQuench','SiCadence','SiBrushTip','SiInkDownpour','SiContest','SiInkSurge','SiInkArray','SiSoilPour','SiXirang']
out=[]
for c in order:
    e=by.get(c)
    if not e: out.append('MISSING|'+c); continue
    out.append('%s|%s|%s|%s|%s|%s|%s'%(e.get('name',''),c,e.get('type',''),e.get('rarity',''),e.get('cost',''),e.get('target',''),e.get('desc','').replace(chr(10),'<br>')))
open(root+'/docs/_cardtable.txt','w',encoding='utf-8').write('\n'.join(out))
print('rows',len(out))