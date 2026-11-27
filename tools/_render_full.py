import json,os,subprocess,urllib.parse
root=r'E:/ai/杀戮尖塔2mod'
j=json.load(open(root+'/mods_src/GodotSiChar/SiChar/localization/zhs/cards.json',encoding='utf-8'))
def full(entry):
    parts=[j.get(entry+'.description','')]
    for t in (1,2,3):
        v=j.get(entry+'.stackTier.%d'%t)
        if v: parts.append(v)
    return '\n'.join([p for p in parts if p])
specs=[('SiCadence','SICHAR-SI_CADENCE','行度','si_cadence','稀有'),('SiStratagem','SICHAR-SI_STRATAGEM','用奇','si_stratagem','罕见'),('SiFortune','SICHAR-SI_FORTUNE','存禄','si_fortune','普通'),('SiQuench','SICHAR-SI_QUENCH','解燥','si_quench','罕见')]
edge=r'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe'
for cls,entry,name,art,rdir in specs:
    desc=full(entry)
    d=root+'/素材库/祀/卡面设计/'+rdir+'/'+name
    q=dict(bare='1',scale='3',char='si',type='power',rarity={'稀有':'rare','罕见':'uncommon','普通':'common'}[rdir],cost='2',name=name,cls=cls,target='Self',pic='data/art/%s.png'%art,desc=desc)
    url='http://127.0.0.1:8777/index.html?'+urllib.parse.urlencode(q)
    subprocess.run([edge,'--headless=new','--disable-gpu','--user-data-dir='+root+'/.tools/edgeprof5_'+cls,'--window-size=1008,1374','--virtual-time-budget=9000','--screenshot='+d+'/完整卡面.png',url],check=False)
    print(name, os.path.getsize(d+'/完整卡面.png'))