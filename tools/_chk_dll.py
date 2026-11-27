d=open(r'E:/ai/杀戮尖塔2mod/mods_src/ModSiChar/bin/Debug/SiChar.dll','rb').read()
print('dll bytes', len(d), 'mk2 marker', d.count(b'probe relic mk2'), 'Mk2 type', d.count(b'SiShuRangMk2'))
import os, time
print('mtime', time.ctime(os.path.getmtime(r'E:/ai/杀戮尖塔2mod/mods_src/ModSiChar/bin/Debug/SiChar.dll')))
