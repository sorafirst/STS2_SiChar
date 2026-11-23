import json,os,subprocess,urllib.parse
root=r'E:/ai/杀戮尖塔2mod'
j=json.load(open(root+'/mods_src/GodotSiChar/SiChar/localization/zhs/cards.json',encoding='utf-8'))
specs=[('SiFortune','SICHAR-SI_FORTUNE','存禄','si_fortune','common','普通',1),('SiStratagem','SICHAR-SI_STRATAGEM','用奇','si_stratagem','uncommon','罕见',1),('SiCadence','SICHAR-SI_CADENCE','行度','si_cadence','rare','稀有',2),('SiQuench','SICHAR-SI_QUENCH','解燥','si_quench','uncommon','罕见',1)]
edge=r'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe'
for cls,entry,name,art,rar,rdir,cost in specs:
    desc=j[entry+'.description']
    d=root+'/素材库/祀/卡面设计/'+rdir+'/'+name
    q=dict(bare='1',scale='3',char='si',type='power',rarity=rar,cost=str(cost),name=name,cls=cls,target='Self',pic='data/art/%s.png'%art,desc=desc)
    url='http://127.0.0.1:8777/index.html?'+urllib.parse.urlencode(q)
    subprocess.run([edge,'--headless=new','--disable-gpu','--user-data-dir='+root+'/.tools/edgeprof9_'+cls,'--window-size=1008,1374','--virtual-time-budget=9000','--screenshot='+d+'/完整卡面.png',url],check=False)
    json.dump({entry+'.title':j.get(entry+'.title'), entry+'.description':desc}, open(d+'/代码/cards.%s.json'%entry,'w',encoding='utf-8'), ensure_ascii=False, indent=1)
    print(name, os.path.getsize(d+'/完整卡面.png'))