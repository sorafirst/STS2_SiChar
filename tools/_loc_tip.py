import json
root=r'E:/ai/杀戮尖塔2mod'
zh={
 'SICHAR-EVOLUTION.runLine':'本局打出：{Growth} 次',
 'SICHAR-EVOLUTION.tierLine':'局外阶位：{Tier} 阶',
 'SICHAR-EVOLUTION.initLine':'预置层数：{Stacks}',
 'SICHAR-EVOLUTION.accelLine':'3 阶红利：加速 +{Bonus} 层',
 'SICHAR-EVOLUTION.repeatLine':'重打按 +1 阶结算：+{Gain} 层',
 'SICHAR-EVOLUTION.allStages':'层数阈值：',
 'SICHAR-EVOLUTION.thresholdLine':'{Stacks} 层：',
 'SICHAR-EVOLUTION.effectLine':'{Effect}',
 'SICHAR-SI_CADENCE.tip.1':'仅 1 名敌人时伤害翻倍',
 'SICHAR-SI_CADENCE.tip.2':'改 2 + 层数×2，附 1 易伤',
 'SICHAR-SI_CADENCE.tip.3':'每第 3 回合额外触发',
 'SICHAR-SI_STRATAGEM.tip.1':'触发时获得 1 点格挡',
 'SICHAR-SI_STRATAGEM.tip.2':'触发时给予 1 层易伤',
 'SICHAR-SI_STRATAGEM.tip.3':'改 1 + 层数×2，打 2 次',
 'SICHAR-SI_FORTUNE.tip.1':'格挡时抽 1 牌（每回合 1 次）',
 'SICHAR-SI_FORTUNE.tip.2':'回合结束格挡改 2 + 层数×2',
 'SICHAR-SI_FORTUNE.tip.3':'格挡保留到下回合',
 'SICHAR-SI_QUENCH.tip.1':'可消耗任意手牌',
 'SICHAR-SI_QUENCH.tip.2':'消耗时抽 1 张牌',
 'SICHAR-SI_QUENCH.tip.3':'首次消耗获 1 点能量',
}
en={
 'SICHAR-EVOLUTION.runLine':'Played this run: {Growth}',
 'SICHAR-EVOLUTION.tierLine':'Out-of-run tier: {Tier}',
 'SICHAR-EVOLUTION.initLine':'Starting stacks: {Stacks}',
 'SICHAR-EVOLUTION.accelLine':'Tier 3 bonus: accel +{Bonus} stacks',
 'SICHAR-EVOLUTION.repeatLine':'Replay counts as +1 tier: +{Gain} stacks',
 'SICHAR-EVOLUTION.allStages':'Stack thresholds:',
 'SICHAR-EVOLUTION.thresholdLine':'{Stacks} stacks:',
 'SICHAR-EVOLUTION.effectLine':'{Effect}',
 'SICHAR-SI_CADENCE.tip.1':'damage doubled vs a lone enemy',
 'SICHAR-SI_CADENCE.tip.2':'2 + stacks x2 damage, 1 Vulnerable',
 'SICHAR-SI_CADENCE.tip.3':'extra trigger every 3rd turn',
 'SICHAR-SI_STRATAGEM.tip.1':'gain 1 Block on trigger',
 'SICHAR-SI_STRATAGEM.tip.2':'apply 1 Vulnerable on trigger',
 'SICHAR-SI_STRATAGEM.tip.3':'1 + stacks x2 damage, triggers twice',
 'SICHAR-SI_FORTUNE.tip.1':'draw 1 when gaining Block (once a turn)',
 'SICHAR-SI_FORTUNE.tip.2':'turn Block becomes 2 + stacks x2',
 'SICHAR-SI_FORTUNE.tip.3':'keep Block into next turn',
 'SICHAR-SI_QUENCH.tip.1':'may Exhaust any card in hand',
 'SICHAR-SI_QUENCH.tip.2':'draw 1 when Exhausting',
 'SICHAR-SI_QUENCH.tip.3':'gain 1 Energy on first Exhaust each turn',
}
for lang,add in (('zhs',zh),('eng',en)):
    p=root+'/mods_src/GodotSiChar/SiChar/localization/%s/cards.json'%lang
    j=json.load(open(p,encoding='utf-8'))
    j.update(add)
    json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
print('loc ok')