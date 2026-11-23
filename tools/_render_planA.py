import json,os,shutil,subprocess,urllib.parse
root=r'E:/ai/杀戮尖塔2mod'
j=json.load(open(root+'/mods_src/GodotSiChar/SiChar/localization/zhs/cards.json',encoding='utf-8'))
edge=r'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe'
specs=[('SiSeal','SICHAR-SI_SEAL','封印','si_seal','skill','AnyEnemy','初始牌','basic','0','Damage:4/6'),
       ('SiFurnace','SICHAR-SI_FURNACE','天有洪炉','si_furnace','skill','Self','初始牌','basic','1','Block:4')]
for cls,entry,name,art,typ,target,rar,rarid,cost,vars in specs:
    d=root+'/素材库/祀/卡面设计/'+rar+'/'+name
    desc=j[entry+'.description']
    q=dict(bare='1',scale='3',char='si',type=typ,rarity=rarid,cost=cost,name=name,cls=cls,target=target,pic='data/art/%s.png'%art,desc=desc,vars=vars)
    url='http://127.0.0.1:8777/index.html?'+urllib.parse.urlencode(q)
    subprocess.run([edge,'--headless=new','--disable-gpu','--user-data-dir='+root+'/.tools/edgeprofH_'+cls,'--window-size=1008,1374','--virtual-time-budget=9000','--screenshot='+d+'/完整卡面.png',url],check=False)
    shutil.copyfile(root+'/mods_src/ModSiChar/Cards/'+cls+'.cs', d+'/代码/'+cls+'.cs')
    json.dump({entry+'.title':j.get(entry+'.title'), entry+'.description':desc}, open(d+'/代码/cards.%s.json'%entry,'w',encoding='utf-8'), ensure_ascii=False, indent=1)
    print(name, os.path.getsize(d+'/完整卡面.png'))