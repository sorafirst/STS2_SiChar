import json,os,subprocess,urllib.parse
root=r'E:/ai/杀戮尖塔2mod'
j=json.load(open(root+'/mods_src/GodotSiChar/SiChar/localization/zhs/cards.json',encoding='utf-8'))
edge=r'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe'
specs=[('SiSoilPour','SICHAR-SI_SOIL_POUR','灌壤','si_soil_pour','attack','AnyEnemy','普通','common','1','Damage:11/15'),
       ('SiInkSurge','SICHAR-SI_INK_SURGE','墨涌','si_ink_surge','attack','AllEnemies','普通','common','1','Damage:8/10'),
       ('SiInkArray','SICHAR-SI_INK_ARRAY','墨阵','si_inkling_array','skill','Self','普通','common','1','Block:6/9')]
for cls,entry,name,art,typ,target,rar,rarid,cost,vars in specs:
    d=root+'/素材库/祀/卡面设计/'+rar+'/'+name
    desc=j[entry+'.description']
    q=dict(bare='1',scale='3',char='si',type=typ,rarity=rarid,cost=cost,name=name,cls=cls,target=target,pic='data/art/%s.png'%art,desc=desc,vars=vars)
    url='http://127.0.0.1:8777/index.html?'+urllib.parse.urlencode(q)
    subprocess.run([edge,'--headless=new','--disable-gpu','--user-data-dir='+root+'/.tools/edgeprofG_'+cls,'--window-size=1008,1374','--virtual-time-budget=9000','--screenshot='+d+'/完整卡面.png',url],check=False)
    print(name, os.path.getsize(d+'/完整卡面.png'))