import json
root=r'E:/ai/杀戮尖塔2mod'
out={}
for lang in ('zhs','eng'):
    p=root+'/mods_src/GodotSiChar/SiChar/localization/%s/cards.json'%lang
    j=json.load(open(p,encoding='utf-8'))
    for k in ('SICHAR-SI_BRUSH_TIP','SICHAR-SI_INK_DOWNPOUR','SICHAR-SI_FORTUNE','SICHAR-SI_QUENCH'):
        for suf in ('.title','.description'):
            out[lang+' '+k+suf]=j.get(k+suf)
    pj=json.load(open(root+'/mods_src/GodotSiChar/SiChar/localization/%s/powers.json'%lang,encoding='utf-8'))
    for k,v in pj.items():
        if 'FORTUNE' in k: out[lang+' '+k]=v
json.dump(out,open(root+'/.tools/_loc_dump.json','w',encoding='utf-8'),ensure_ascii=False,indent=1)
print(len(out))