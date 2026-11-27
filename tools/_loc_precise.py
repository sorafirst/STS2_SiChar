import json
root=r'E:/ai/杀戮尖塔2mod'
zh={
 'SICHAR-SI_FORTUNE.description':'回合开始时，获得 2(3) + 层数 点格挡。',
 'SICHAR-SI_STRATAGEM.description':'每打出 1 张攻击牌，对随机敌人造成 1(2) + 层数 点伤害。',
 'SICHAR-SI_CADENCE.description':'回合结束时，对所有敌人造成 1(2) + 层数 点伤害。',
 'SICHAR-SI_QUENCH.description':'回合开始时，可消耗手牌中 1 张[gold]状态[/gold]或[gold]诅咒[/gold]牌；升级后，每次消耗获得 3 点格挡。',
}
en={
 'SICHAR-SI_FORTUNE.description':'At the start of your turn, gain 2(3) + stacks Block.',
 'SICHAR-SI_STRATAGEM.description':'Whenever you play an Attack, deal 1(2) + stacks damage to a random enemy.',
 'SICHAR-SI_CADENCE.description':'At the end of your turn, deal 1(2) + stacks damage to ALL enemies.',
 'SICHAR-SI_QUENCH.description':'At the start of your turn, you may Exhaust 1 Status or Curse from your hand. Upgraded: gain 3 Block each time.',
}
for lang,add in (('zhs',zh),('eng',en)):
    p=root+'/mods_src/GodotSiChar/SiChar/localization/%s/cards.json'%lang
    j=json.load(open(p,encoding='utf-8')); j.update(add)
    json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
m={'SiFortune':'SICHAR-SI_FORTUNE','SiStratagem':'SICHAR-SI_STRATAGEM','SiCadence':'SICHAR-SI_CADENCE','SiQuench':'SICHAR-SI_QUENCH'}
p=root+'/webui/data/cardlib-si.json'
j=json.load(open(p,encoding='utf-8'))
for e in j:
    k=m.get(e.get('cls'))
    if k: e['desc']=zh[k+'.description']
json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
print('ok')