import json
root=r'E:/ai/杀戮尖塔2mod'
zh={'SICHAR-SI_INK_SURGE.title':'墨涌','SICHAR-SI_INK_SURGE.description':'对所有敌人造成 4 点伤害；场上每有 1 个化物，额外造成 1 点伤害。',
    'SICHAR-SI_INK_ARRAY.title':'墨阵','SICHAR-SI_INK_ARRAY.description':'获得 5 点格挡；场上每有 1 个化物，额外获得 2 点格挡。'}
en={'SICHAR-SI_INK_SURGE.title':'Ink Surge','SICHAR-SI_INK_SURGE.description':'Deal 4 damage to ALL enemies. Deals 1 more damage for each Minion you have.',
    'SICHAR-SI_INK_ARRAY.title':'Ink Array','SICHAR-SI_INK_ARRAY.description':'Gain 5 Block. Gain 2 more Block for each Minion you have.'}
for lang,add in (('zhs',zh),('eng',en)):
    p=root+'/mods_src/GodotSiChar/SiChar/localization/%s/cards.json'%lang
    j=json.load(open(p,encoding='utf-8')); j.update(add)
    json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
p=root+'/webui/data/cardlib-si.json'
j=json.load(open(p,encoding='utf-8'))
j=[e for e in j if e.get('cls') not in ('SiInkSurge','SiInkArray')]
j.append({'char':'si','type':'attack','rarity':'common','cost':1,'name':'墨涌','cls':'SiInkSurge','desc':zh['SICHAR-SI_INK_SURGE.description'],'vars':'Damage:4/6','target':'AllEnemies','pic':'data/art/si_ink_surge.png','entry':'SICHAR-SI_INK_SURGE','src':'new'})
j.append({'char':'si','type':'skill','rarity':'common','cost':1,'name':'墨阵','cls':'SiInkArray','desc':zh['SICHAR-SI_INK_ARRAY.description'],'vars':'Block:5/8','target':'Self','pic':'data/art/si_inkling_array.png','entry':'SICHAR-SI_INK_ARRAY','src':'new'})
json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
print('ok', len(j))