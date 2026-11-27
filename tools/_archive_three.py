import json,os,shutil
from PIL import Image
root=r'E:/ai/杀戮尖塔2mod'
loc=json.load(open(root+'/mods_src/GodotSiChar/SiChar/localization/zhs/cards.json',encoding='utf-8'))
specs=[('SiBrushTip','SICHAR-SI_BRUSH_TIP','点睛之笔','罕见'),('SiInkDownpour','SICHAR-SI_INK_DOWNPOUR','泼墨成雨','稀有'),('SiContest','SICHAR-SI_CONTEST','画中争锋','罕见')]
for cls,entry,name,rar in specs:
    d=root+'/素材库/祀/卡面设计/'+rar+'/'+name
    im=Image.open(d+'/立绘-250x190.png').convert('RGBA')
    im.resize((im.width*3,im.height*3),Image.NEAREST).save(d+'/立绘-250x190-放大预览.png')
    shutil.copy(root+'/mods_src/ModSiChar/Cards/%s.cs'%cls, d+'/代码/%s.cs'%cls)
    snip={entry+'.title':loc.get(entry+'.title'), entry+'.description':loc.get(entry+'.description')}
    json.dump(snip,open(d+'/代码/cards.%s.json'%entry,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
    print(name, os.listdir(d))