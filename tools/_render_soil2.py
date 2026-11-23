import json,os,subprocess,urllib.parse
root=r'E:/ai/杀戮尖塔2mod'
j=json.load(open(root+'/mods_src/GodotSiChar/SiChar/localization/zhs/cards.json',encoding='utf-8'))
edge=r'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe'
desc=j['SICHAR-SI_SOIL_POUR.description']
d=root+'/素材库/祀/卡面设计/普通/灌壤'
q=dict(bare='1',scale='3',char='si',type='attack',rarity='common',cost='1',name='灌壤',cls='SiSoilPour',target='AnyEnemy',pic='data/art/si_soil_pour.png',desc=desc,vars='Damage:11/15')
url='http://127.0.0.1:8777/index.html?'+urllib.parse.urlencode(q)
subprocess.run([edge,'--headless=new','--disable-gpu','--user-data-dir='+root+'/.tools/edgeprofD', '--window-size=1008,1374','--virtual-time-budget=9000','--screenshot='+d+'/完整卡面.png',url],check=False)
print(os.path.getsize(d+'/完整卡面.png'))