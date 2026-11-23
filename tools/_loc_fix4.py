import json
root=r'E:/ai/杀戮尖塔2mod'
def load(p): return json.load(open(p,encoding='utf-8'))
def save(p,j): json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
for lang in ('zhs','eng'):
    p=root+'/mods_src/GodotSiChar/SiChar/localization/%s/cards.json'%lang
    j=load(p)
    if lang=='zhs':
        j['SICHAR-SI_BRUSH_TIP.description']='使最新打出的[gold]化物[/gold]获得{Stacks}层化物层数。'
        j['SICHAR-SI_INK_DOWNPOUR.description']='使场上所有[gold]化物[/gold]各获得{Stacks}层化物层数。\n[gold]消耗[/gold]。'
        j['SICHAR-SI_FORTUNE.description']='回合开始时获得格挡，层数越高越硬。'
        j['SICHAR-SI_QUENCH.description']='回合开始时，你可以选择消耗手牌中1张[gold]状态[/gold]或[gold]诅咒[/gold]牌；也可以不消耗。'
    else:
        j['SICHAR-SI_BRUSH_TIP.description']='The most recently played [gold]Creation[/gold] gains {Stacks} Creation stacks.'
        j['SICHAR-SI_INK_DOWNPOUR.description']='Every [gold]Creation[/gold] in play gains {Stacks} Creation stacks.\n[gold]Exhaust[/gold].'
        j['SICHAR-SI_FORTUNE.description']='At the start of your turn, gain Block. More stacks, more Block.'
        j['SICHAR-SI_QUENCH.description']='At the start of your turn, you may Exhaust 1 [gold]Status[/gold] or [gold]Curse[/gold] in your hand, or skip it.'
    save(p,j)
    pj=root+'/mods_src/GodotSiChar/SiChar/localization/%s/powers.json'%lang
    pjp=load(pj)
    for k,v in list(pjp.items()):
        if 'FORTUNE_POWER' not in k: continue
        if lang=='zhs':
            v=v.replace('回合结束时获得 {Vv}','回合开始时获得 {Vv}')
            v=v.replace('回合结束时，获得 2 + 层数','回合开始时，获得 2 + 层数')
        else:
            v=v.replace('At the end of your turn, gain {Vv}','At the start of your turn, gain {Vv}')
            v=v.replace('At end of turn, gain 2 + stacks','At the start of your turn, gain 2 + stacks')
        pjp[k]=v
    save(pj,pjp)
# cardlib desc
p=root+'/webui/data/cardlib-si.json'
d=load(p)
new={'SiBrushTip':'使最新打出的[gold]化物[/gold]获得1点化物层数。','SiInkDownpour':'使场上所有[gold]化物[/gold]各获得3点化物层数。\n[gold]消耗[/gold]。','SiFortune':'回合开始时获得格挡，层数越高越硬。','SiQuench':'回合开始时，你可以选择消耗手牌中1张状态或诅咒牌；也可以不消耗。'}
for c in d:
    if c.get('cls') in new: c['desc']=new[c['cls']]
save(p,d)
print('done')