import json
root=r'E:/ai/杀戮尖塔2mod'
out={}
for lang in ('zhs',):
    j=json.load(open(root+'/mods_src/GodotSiChar/SiChar/localization/%s/cards.json'%lang,encoding='utf-8'))
    for k,v in j.items():
        if any(k.startswith('SICHAR-SI_'+e) for e in ('CADENCE','STRATAGEM','FORTUNE','QUENCH')):
            out[k]=v
json.dump(out,open(root+'/.tools/_loc4.json','w',encoding='utf-8'),ensure_ascii=False,indent=1)
print(len(out))