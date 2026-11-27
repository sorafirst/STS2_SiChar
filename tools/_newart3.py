import os,shutil,json,subprocess,urllib.parse
from PIL import Image
root=r'E:/ai/杀戮尖塔2mod'
A=r'C:/Users/hkc/.dsh/attachments/v1/objects'
srcs={'灌壤':A+r'/eb/ebc1f26707343b9f600ac7e65bf3d8094f30ed4852abe3ddf9248d079f93d411',
      '墨涌':A+r'/55/5544462bc35ae34f195bd3a6339ae892b203bda327436c4085e02bcae4d1e16b',
      '墨阵':A+r'/97/97baba24325b4da63d3a110b70167d38ead07a35993b97f113a2e38ed8b7f8ff'}
rar={'灌壤':'普通','墨涌':'普通','墨阵':'普通'}
art={'灌壤':'si_soil_pour','墨涌':'si_ink_surge','墨阵':'si_inkling_array'}
for name,p in srcs.items():
    d=root+'/素材库/祀/卡面设计/'+rar[name]+'/'+name
    os.makedirs(d,exist_ok=True)
    im=Image.open(p).convert('RGB'); w,h=im.size
    im=im.crop((0,0,w,int(round(h*0.925))))  # 去掉底部 ENDFIELD 来源条
    w,h=im.size
    cropw=int(round(h*250/190))
    if cropw>w: croph=int(round(w*190/250)); y0=(h-croph)//2; im=im.crop((0,y0,w,y0+croph))
    else: x0=(w-cropw)//2; im=im.crop((x0,0,x0+cropw,h))
    im=im.resize((250,190),Image.LANCZOS)
    im.save(d+'/立绘-250x190.png'); im.save(root+'/webui/data/art/%s.png'%art[name])
    shutil.copyfile(p if p.lower().endswith('.jpg') else p, d+'/背景图.png') if False else Image.open(p).save(d+'/背景图.png')
    im.resize((750,570),Image.NEAREST).save(d+'/立绘-250x190-放大预览.png')
    print(name, 'crop', im.size)