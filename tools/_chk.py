d=open(r'E:/ai/杀戮尖塔2mod/dist/SiChar.pck','rb').read()
for s in ['获得 3 点格挡。','{Block:diff()}','灌壤','SICHAR-SI_SOIL_POUR']:
    print(repr(s), d.count(s.encode()))