import json,os,shutil,subprocess,urllib.parse
from PIL import Image
root=r'E:/ai/杀戮尖塔2mod'
j=json.load(open(root+'/mods_src/GodotSiChar/SiChar/localization/zhs/cards.json',encoding='utf-8'))
edge=r'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe'
specs=[('SiSoilPour','SICHAR-SI_SOIL_POUR','灌壤','si_soil_pour','attack','AnyEnemy','普通','common'),
       ('SiFurnace','SICHAR-SI_FURNACE','天有洪炉','si_furnace','skill','Self','初始牌','basic')]
for cls,entry,name,art,typ,target,rar,rarid in specs:
    d=root+'/素材库/祀/卡面设计/'+rar+'/'+name
    os.makedirs(d+'/代码',exist_ok=True)
    src=root+'/webui/data/art/%s.png'%art
    if not os.path.exists(d+'/背景图.png'): shutil.copyfile(src,d+'/背景图.png')
    im=Image.open(src).convert('RGBA')
    if not os.path.exists(d+'/立绘-250x190.png'):
        im.resize((250,190),Image.LANCZOS).save(d+'/立绘-250x190.png')
        Image.open(d+'/立绘-250x190.png').resize((750,570),Image.NEAREST).save(d+'/立绘-250x190-放大预览.png')
    desc=j[entry+'.description']
    q=dict(bare='1',scale='3',char='si',type=typ,rarity=rarid,cost='1',name=name,cls=cls,target=target,pic='data/art/%s.png'%art,desc=desc)
    url='http://127.0.0.1:8777/index.html?'+urllib.parse.urlencode(q)
    subprocess.run([edge,'--headless=new','--disable-gpu','--user-data-dir='+root+'/.tools/edgeprofC_'+cls,'--window-size=1008,1374','--virtual-time-budget=9000','--screenshot='+d+'/完整卡面.png',url],check=False)
    shutil.copyfile(root+'/mods_src/ModSiChar/Cards/'+cls+'.cs', d+'/代码/'+cls+'.cs')
    json.dump({entry+'.title':j.get(entry+'.title'), entry+'.description':desc}, open(d+'/代码/cards.%s.json'%entry,'w',encoding='utf-8'), ensure_ascii=False, indent=1)
    print(name, os.path.getsize(d+'/完整卡面.png'))