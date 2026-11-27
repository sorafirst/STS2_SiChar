import json
root=r'E:/ai/杀戮尖塔2mod'
zh={'SICHAR-SI_FURNACE.description':'获得 3 点格挡。\n将 1 张[gold]息壤[/gold]加入手牌。',
    'SICHAR-SI_SOIL_POUR.title':'灌壤',
    'SICHAR-SI_SOIL_POUR.description':'造成{Damage:diff()}点伤害。\n将 1 张[gold]息壤[/gold]加入手牌。'}
en={'SICHAR-SI_FURNACE.description':'Gain 3 Block.\nAdd 1 [gold]Xirang[/gold] to your hand.',
    'SICHAR-SI_SOIL_POUR.title':'Soil Pour',
    'SICHAR-SI_SOIL_POUR.description':'Deal {Damage:diff()} damage.\nAdd 1 [gold]Xirang[/gold] to your hand.'}
for lang,add in (('zhs',zh),('eng',en)):
    p=root+'/mods_src/GodotSiChar/SiChar/localization/%s/cards.json'%lang
    j=json.load(open(p,encoding='utf-8')); j.update(add)
    json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
p=root+'/webui/data/cardlib-si.json'
j=json.load(open(p,encoding='utf-8'))
j=[e for e in j if e.get('cls')!='SiSoilPour']
j.append({'char':'si','type':'attack','rarity':'common','cost':1,'name':'灌壤','cls':'SiSoilPour','desc':'造成 11 点伤害。将 1 张息壤加入手牌。','vars':'Damage:11/15','target':'AnyEnemy','pic':'data/art/si_soil_pour.png','entry':'SICHAR-SI_SOIL_POUR','src':'new'})
json.dump(j,open(p,'w',encoding='utf-8'),ensure_ascii=False,indent=1)
print('loc ok', len(j))