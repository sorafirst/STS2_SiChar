d = open(r'E:/ai/杀戮尖塔2mod/dist/SiChar.pck','rb').read()
print('si_idle occurrences', d.count('si_idle_'.encode()))
print('idle scene refs', d.count(b'si_idle_frames'))
print('si_battle refs', d.count(b'si_battle'))
