import json
root=r'E:/ai/杀戮尖塔2mod'
zh={
 'SICHAR-SI_CADENCE.description':'回合结束时，对所有敌人造成 1 + 层数 点伤害。',
 'SICHAR-SI_STRATAGEM.description':'每打出 1 张攻击牌，对随机敌人造成 1 + 层数 点伤害。',
}
en={
 'SICHAR-SI_CADENCE.description':'At the end of your turn, deal 1 + stacks damage to ALL enemies.',
 'SICHAR-SI_STRATAGEM.description':'Whenever you play an Attack, deal 1 + stacks damage to a random enemy.',
}
for lang,add in (('zhs',zh),('eng',en)):
    p=root+'/mods_src/GodotSiChar/SiChar/localization/%s/cards.json'%lang
    j=json.load(open(p,encoding='utf-8')); j.update(add)
    json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
j=json.load(open(root+'/webui/data/cardlib-si.json',encoding='utf-8'))
for e in j:
    if e.get('cls')=='SiCadence': e['desc']=zh['SICHAR-SI_CADENCE.description']
    if e.get('cls')=='SiStratagem': e['desc']=zh['SICHAR-SI_STRATAGEM.description']
json.dump(j,open(root+'/webui/data/cardlib-si.json','w',encoding='utf-8'),ensure_ascii=False,indent=1)
print('loc+cardlib ok')