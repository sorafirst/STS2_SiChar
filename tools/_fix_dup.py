import json
root=r'E:/ai/杀戮尖塔2mod'
for lang in ('zhs','eng'):
    p=root+'/mods_src/GodotSiChar/SiChar/localization/%s/cards.json'%lang
    j=json.load(open(p,encoding='utf-8'))
    k='SICHAR-SI_INK_DOWNPOUR.description'
    j[k]=j[k].replace('\n[gold]消耗[/gold]。','').replace('\n[gold]Exhaust[/gold].','')
    json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
    print(lang, repr(j[k]))
p=root+'/webui/data/cardlib-si.json'
d=json.load(open(p,encoding='utf-8'))
for c in d:
    if c.get('cls')=='SiInkDownpour': c['desc']='使场上所有[gold]化物[/gold]各获得3点化物层数。'
json.dump(d,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
print('ok')