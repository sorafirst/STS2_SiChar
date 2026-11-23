import json,os,subprocess,urllib.parse,shutil
root=r'E:/ai/杀戮尖塔2mod'
loc=json.load(open(root+'/mods_src/GodotSiChar/SiChar/localization/zhs/cards.json',encoding='utf-8'))
specs=[
 ('SiBrushTip','SICHAR-SI_BRUSH_TIP','点睛之笔','skill','uncommon',1,'Self'),
 ('SiInkDownpour','SICHAR-SI_INK_DOWNPOUR','泼墨成雨','skill','rare',2,'Self'),
 ('SiContest','SICHAR-SI_CONTEST','画中争锋','skill','uncommon',0,'Self'),
]
rar_dir={'common':'普通','uncommon':'罕见','rare':'稀有','basic':'初始牌'}
edge=r'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe'
if not os.path.exists(edge): edge=r'C:/Program Files/Microsoft/Edge/Application/msedge.exe'
out=[]
for cls,entry,name,typ,rar,cost,target in specs:
    desc=loc.get(entry+'.description','').replace('{Stacks}','3')
    art={'SiBrushTip':'si_brush_tip','SiContest':'si_contest','SiInkDownpour':'si_ink_downpour'}[cls]
    d=root+'/素材库/祀/卡面设计/'+rar_dir[rar]+'/'+name
    os.makedirs(d+'/代码',exist_ok=True)
    src=root+'/webui/data/art/%s.png'%art
    shutil.copy(src,d+'/背景图.png')
    shutil.copy(src,d+'/立绘-250x190.png')
    q=dict(bare='1',scale='3',char='si',type=typ,rarity=rar,cost=str(cost),name=name,cls=cls,target=target,pic='data/art/%s.png'%art,desc=desc)
    url='http://127.0.0.1:8777/index.html?'+urllib.parse.urlencode(q)
    shot=d+'/完整卡面.png'
    profile=root+'/.tools/edgeprof_'+cls
    subprocess.run([edge,'--headless=new','--disable-gpu','--user-data-dir='+profile,'--window-size=1008,1374','--virtual-time-budget=9000','--screenshot='+shot,url],check=False)
    out.append((cls,os.path.getsize(shot) if os.path.exists(shot) else -1))
print(out)