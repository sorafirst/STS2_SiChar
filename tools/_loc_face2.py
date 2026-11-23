import json
root=r'E:/ai/杀戮尖塔2mod'
upd={'zhs':{
 'SICHAR-SI_CADENCE.description':'回合结束时，对所有敌人造成 1 + 层数 点伤害。',
 'SICHAR-SI_STRATAGEM.description':'每打出一张攻击牌，对随机敌人造成 1 + 层数 点伤害。',
},'eng':{
 'SICHAR-SI_CADENCE.description':'At the end of your turn, deal 1 + stacks damage to ALL enemies.',
 'SICHAR-SI_STRATAGEM.description':'Whenever you play an Attack, deal 1 + stacks damage to a random enemy.',
}}
drop=['SICHAR-SI_CADENCE.face','SICHAR-SI_STRATAGEM.face','SICHAR-SI_FORTUNE.face','SICHAR-SI_QUENCH.face']
for lang,add in upd.items():
    p=root+'/mods_src/GodotSiChar/SiChar/localization/%s/cards.json'%lang
    j=json.load(open(p,encoding='utf-8'))
    j.update(add)
    for k in drop: j.pop(k,None)
    json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
print('loc ok')