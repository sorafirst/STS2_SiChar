import json
root=r'E:/ai/杀戮尖塔2mod'
zh={'SICHAR-SI_SEAL.description':'造成{Damage:diff()}点伤害。\n若消耗了1张[gold]息壤[/gold]，额外给予1层[gold]易伤[/gold]和1层[gold]虚弱[/gold]。',
    'SICHAR-SI_FURNACE.description':'获得 4 点格挡。\n将 1 张[gold]息壤[/gold]加入手牌。'}
en={'SICHAR-SI_SEAL.description':'Deal {Damage:diff()} damage.\nIf you Exhaust a [gold]Xirang[/gold], also apply 1 [gold]Vulnerable[/gold] and 1 [gold]Weak[/gold].',
    'SICHAR-SI_FURNACE.description':'Gain 4 Block.\nAdd 1 [gold]Xirang[/gold] to your hand.'}
for lang,add in (('zhs',zh),('eng',en)):
    p=root+'/mods_src/GodotSiChar/SiChar/localization/%s/cards.json'%lang
    j=json.load(open(p,encoding='utf-8')); j.update(add)
    json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
p=root+'/webui/data/cardlib-si.json'
j=json.load(open(p,encoding='utf-8'))
for e in j:
    if e.get('cls')=='SiSeal': e['desc']='造成 4 点伤害。若消耗了 1 张息壤，额外给予 1 层易伤和 1 层虚弱。'; e['vars']='Damage:4/6'
    if e.get('cls')=='SiFurnace': e['desc']='获得 4 点格挡。将 1 张息壤加入手牌。'
json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
print('loc ok')