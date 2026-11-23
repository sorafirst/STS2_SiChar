import json,os
root=r'E:/ai/杀戮尖塔2mod'
loc=json.load(open(root+'/mods_src/GodotSiChar/SiChar/localization/zhs/cards.json',encoding='utf-8'))
specs=[('SiBrushTip','SICHAR-SI_BRUSH_TIP','点睛之笔','罕见'),('SiInkDownpour','SICHAR-SI_INK_DOWNPOUR','泼墨成雨','稀有'),('SiFortune','SICHAR-SI_FORTUNE','存禄','普通'),('SiQuench','SICHAR-SI_QUENCH','解燥','罕见')]
for cls,entry,name,rdir in specs:
    d=root+'/素材库/祀/卡面设计/'+rdir+'/'+name
    snip={entry+'.title':loc.get(entry+'.title'), entry+'.description':loc.get(entry+'.description')}
    json.dump(snip,open(d+'/代码/cards.%s.json'%entry,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
    src=root+'/mods_src/ModSiChar/Cards/%s.cs'%cls
    if os.path.exists(src):
        import shutil; shutil.copy(src, d+'/代码/%s.cs'%cls)
    pw=root+'/mods_src/ModSiChar/Powers/%sPower.cs'%cls
    if os.path.exists(pw):
        import shutil; shutil.copy(pw, d+'/代码/%sPower.cs'%cls)
    print(name, sorted(os.listdir(d+'/代码')))