import json
root=r'E:/ai/杀戮尖塔2mod'
face={
 'zhs':{
  'SICHAR-SI_CADENCE.face':'回合结束时，对所有敌人造成 1 + 层数 点伤害。',
  'SICHAR-SI_STRATAGEM.face':'每打出 1 张攻击牌，对随机敌人造成 1 + 层数 点伤害。',
  'SICHAR-SI_FORTUNE.face':'回合开始时获得格挡，层数越高越硬。',
  'SICHAR-SI_QUENCH.face':'回合开始时，你可以选择消耗手牌中 1 张[gold]状态[/gold]或[gold]诅咒[/gold]牌；也可以不消耗。',
 },
 'eng':{
  'SICHAR-SI_CADENCE.face':'At the end of your turn, deal 1 + stacks damage to ALL enemies.',
  'SICHAR-SI_STRATAGEM.face':'Whenever you play an Attack, deal 1 + stacks damage to a random enemy.',
  'SICHAR-SI_FORTUNE.face':'At the start of your turn, gain Block. More stacks, more Block.',
  'SICHAR-SI_QUENCH.face':'At the start of your turn, you may Exhaust 1 [gold]Status[/gold] or [gold]Curse[/gold] in your hand, or skip it.',
 },
}
for lang,add in face.items():
    p=root+'/mods_src/GodotSiChar/SiChar/localization/%s/cards.json'%lang
    j=json.load(open(p,encoding='utf-8'))
    j.update(add)
    json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
print('faces added')