d = open(r'E:/ai/杀戮尖塔2mod/dist/SiChar.pck','rb').read()
for s in ['扩容Ⅱ型','将3张','si_relic_mk2','si_shu_rang_mk2']:
    print(s, d.count(s.encode('utf-8')))
