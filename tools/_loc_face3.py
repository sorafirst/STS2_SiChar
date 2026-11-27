import json
root=r'E:/ai/杀戮尖塔2mod'
upd={'zhs':{
 'SICHAR-SI_CADENCE.description':'回合结束时，对所有敌人造成 1 + 层数 点伤害。\n层数≥10：每第 3 回合额外触发一次。\n层数≥6：改为 2 + 层数×2，附 1 层易伤。\n层数≥3：仅 1 名敌人时伤害翻倍。',
 'SICHAR-SI_STRATAGEM.description':'每打出 1 张攻击牌，对随机敌人造成 1 + 层数 点伤害。\n层数≥10：改为 1 + 层数×2，且触发 2 次。\n层数≥6：附 1 层易伤。\n层数≥3：触发时获得 1 点格挡。',
},'eng':{
 'SICHAR-SI_CADENCE.description':'At the end of your turn, deal 1 + stacks damage to ALL enemies.\n10+ stacks: triggers again every 3rd turn.\n6+ stacks: 2 + stacks x2 damage, apply 1 Vulnerable.\n3+ stacks: damage is doubled when only 1 enemy remains.',
 'SICHAR-SI_STRATAGEM.description':'Whenever you play an Attack, deal 1 + stacks damage to a random enemy.\n10+ stacks: 1 + stacks x2 damage, triggers twice.\n6+ stacks: apply 1 Vulnerable.\n3+ stacks: gain 1 Block on trigger.',
}}
for lang,add in upd.items():
    p=root+'/mods_src/GodotSiChar/SiChar/localization/%s/cards.json'%lang
    j=json.load(open(p,encoding='utf-8'))
    j.update(add)
    json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
print('ok')