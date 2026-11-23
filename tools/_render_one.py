import json,os,subprocess,urllib.parse
root=r'E:/ai/杀戮尖塔2mod'
loc=json.load(open(root+'/mods_src/GodotSiChar/SiChar/localization/zhs/cards.json',encoding='utf-8'))
entry='SICHAR-SI_INK_DOWNPOUR'
desc=loc[entry+'.description'].replace('{Stacks}','3')
d=root+'/素材库/祀/卡面设计/稀有/泼墨成雨'
q=dict(bare='1',scale='3',char='si',type='skill',rarity='rare',cost='2',name='泼墨成雨',cls='SiInkDownpour',target='Self',pic='data/art/si_ink_downpour.png',desc=desc)
url='http://127.0.0.1:8777/index.html?'+urllib.parse.urlencode(q)
edge=r'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe'
subprocess.run([edge,'--headless=new','--disable-gpu','--user-data-dir='+root+'/.tools/edgeprof3','--window-size=1008,1374','--virtual-time-budget=9000','--screenshot='+d+'/完整卡面.png',url],check=False)
print(os.path.getsize(d+'/完整卡面.png'))
json.dump({entry+'.title':loc.get(entry+'.title'), entry+'.description':loc.get(entry+'.description')}, open(d+'/代码/cards.%s.json'%entry,'w',encoding='utf-8'), ensure_ascii=False, indent=1)
print('ok')