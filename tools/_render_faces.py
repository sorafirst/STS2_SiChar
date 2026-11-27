import json,os,subprocess,urllib.parse
root=r'E:/ai/杀戮尖塔2mod'
loc=json.load(open(root+'/mods_src/GodotSiChar/SiChar/localization/zhs/cards.json',encoding='utf-8'))
specs=[('SiCadence','SICHAR-SI_CADENCE','行度','power','rare',2,'Self','si_cadence','稀有'),
       ('SiStratagem','SICHAR-SI_STRATAGEM','用奇','power','uncommon',1,'Self','si_stratagem','罕见'),
       ('SiFortune','SICHAR-SI_FORTUNE','存禄','power','common',1,'Self','si_fortune','普通'),
       ('SiQuench','SICHAR-SI_QUENCH','解燥','power','uncommon',1,'Self','si_quench','罕见')]
edge=r'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe'
for cls,entry,name,typ,rar,cost,target,art,rdir in specs:
    desc=loc.get(entry+'.face') or loc.get(entry+'.description','')
    d=root+'/素材库/祀/卡面设计/'+rdir+'/'+name
    q=dict(bare='1',scale='3',char='si',type=typ,rarity=rar,cost=str(cost),name=name,cls=cls,target=target,pic='data/art/%s.png'%art,desc=desc)
    url='http://127.0.0.1:8777/index.html?'+urllib.parse.urlencode(q)
    subprocess.run([edge,'--headless=new','--disable-gpu','--user-data-dir='+root+'/.tools/edgeprof4_'+cls,'--window-size=1008,1374','--virtual-time-budget=9000','--screenshot='+d+'/完整卡面.png',url],check=False)
    json.dump({entry+'.title':loc.get(entry+'.title'), entry+'.description':loc.get(entry+'.description'), entry+'.face':loc.get(entry+'.face')}, open(d+'/代码/cards.%s.json'%entry,'w',encoding='utf-8'), ensure_ascii=False, indent=1)
    print(name, os.path.getsize(d+'/完整卡面.png'))