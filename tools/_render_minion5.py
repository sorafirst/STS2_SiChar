import json,os,subprocess,urllib.parse
root=r'E:/ai/杀戮尖塔2mod'
j=json.load(open(root+'/mods_src/GodotSiChar/SiChar/localization/zhs/cards.json',encoding='utf-8'))
edge=r'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe'
specs=[('SiInkSurge','SICHAR-SI_INK_SURGE','墨涌','si_ink_surge','attack','AllEnemies','普通','common','1'),
       ('SiInkArray','SICHAR-SI_INK_ARRAY','墨阵','si_inkling_array','skill','Self','普通','common','1'),
       ('SiBrushTip','SICHAR-SI_BRUSH_TIP','点睛之笔','si_brush_tip','skill','Self','罕见','uncommon','1'),
       ('SiInkDownpour','SICHAR-SI_INK_DOWNPOUR','泼墨成雨','si_ink_downpour','skill','Self','稀有','rare','2'),
       ('SiContest','SICHAR-SI_CONTEST','画中争锋','si_contest','skill','Self','罕见','uncommon','0')]
for cls,entry,name,art,typ,target,rar,rarid,cost in specs:
    d=root+'/素材库/祀/卡面设计/'+rar+'/'+name
    desc=j[entry+'.description']
    q=dict(bare='1',scale='3',char='si',type=typ,rarity=rarid,cost=cost,name=name,cls=cls,target=target,pic='data/art/%s.png'%art,desc=desc)
    url='http://127.0.0.1:8777/index.html?'+urllib.parse.urlencode(q)
    subprocess.run([edge,'--headless=new','--disable-gpu','--user-data-dir='+root+'/.tools/edgeprofE_'+cls,'--window-size=1008,1374','--virtual-time-budget=9000','--screenshot='+d+'/完整卡面.png',url],check=False)
    json.dump({entry+'.title':j.get(entry+'.title'), entry+'.description':desc}, open(d+'/代码/cards.%s.json'%entry,'w',encoding='utf-8'), ensure_ascii=False, indent=1)
    print(name, os.path.getsize(d+'/完整卡面.png'))