import json
root=r'E:/ai/杀戮尖塔2mod'
zh={'SICHAR-SI_INK_SURGE.description':'对所有敌人造成 8 点伤害；场上每有 1 个化物，额外造成 4 点伤害。',
    'SICHAR-SI_INK_ARRAY.description':'获得 6 点格挡；场上每有 1 个化物，额外获得 3 点格挡。'}
en={'SICHAR-SI_INK_SURGE.description':'Deal 8 damage to ALL enemies. Deals 4 more damage for each Minion you have.',
    'SICHAR-SI_INK_ARRAY.description':'Gain 6 Block. Gain 3 more Block for each Minion you have.'}
for lang,add in (('zhs',zh),('eng',en)):
    p=root+'/mods_src/GodotSiChar/SiChar/localization/%s/cards.json'%lang
    j=json.load(open(p,encoding='utf-8')); j.update(add)
    json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
p=root+'/webui/data/cardlib-si.json'
j=json.load(open(p,encoding='utf-8'))
for e in j:
    if e.get('cls')=='SiInkSurge': e['desc']=zh['SICHAR-SI_INK_SURGE.description']; e['vars']='Damage:8/10,PerMinion:4/5'
    if e.get('cls')=='SiInkArray': e['desc']=zh['SICHAR-SI_INK_ARRAY.description']; e['vars']='Block:6/9,PerMinion:3'
json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
print('loc ok')