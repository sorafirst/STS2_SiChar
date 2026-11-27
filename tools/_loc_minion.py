import json
root=r'E:/ai/杀戮尖塔2mod'
zh={'SICHAR-EVOLUTION.minionTitle':'化物',
    'SICHAR-EVOLUTION.minionBody':'受祀点化而成的存在，以能力牌的形式附着在你身上。\n化物带「成长」：每次打出它都会累积层数，层数越高效果越强；同一张化物重复打出会按更高一阶结算。'}
en={'SICHAR-EVOLUTION.minionTitle':'Minion',
    'SICHAR-EVOLUTION.minionBody':'A being awakened by Si. It attaches to you as a Power.\nMinions grow: each play adds stacks, and higher stacks unlock stronger effects. Replaying the same Minion resolves at a higher tier.'}
keys=['SICHAR-SI_INK_SURGE.description','SICHAR-SI_INK_ARRAY.description','SICHAR-SI_BRUSH_TIP.description','SICHAR-SI_INK_DOWNPOUR.description','SICHAR-SI_CONTEST.description']
for lang,add in (('zhs',zh),('eng',en)):
    p=root+'/mods_src/GodotSiChar/SiChar/localization/%s/cards.json'%lang
    j=json.load(open(p,encoding='utf-8'))
    j.update(add)
    for k in keys:
        if k in j and '[gold]化物[/gold]' not in j[k]: j[k]=j[k].replace('化物','[gold]化物[/gold]')
    json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
    print(lang, j.get('SICHAR-SI_INK_SURGE.description'))