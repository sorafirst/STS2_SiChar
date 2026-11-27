import os
from PIL import Image
root=r'E:/ai/杀戮尖塔2mod'
att=r'C:/Users/hkc/.dsh/attachments/v1/objects'
srcs=[
 ('46/46f6c155e1d15618f86dad83e8ca1d9b717f32ad57d26b5e9080fae8cdf7b796','画中争锋','罕见','si_contest'),
 ('cd/cd85bcbe08a6a24d4d7f71ac9cc87bb1e1b888a34f96f084fd864a64e6c39d4a','点睛之笔','罕见','si_brush_tip'),
 ('2b/2bf9e6c2daaa8e0d4ba1091d785e71281da8d847409dc69f4998a54fec894ee7','泼墨成雨','稀有','si_ink_downpour'),
]
for rel,name,rar,art in srcs:
    im=Image.open(os.path.join(att,rel)).convert('RGB')
    w,h=im.size
    # 去掉底部 ENDFIELD 来源条（预览 1083 高里占 78px ≈ 7.2%）
    ch=int(h*0.925)
    im=im.crop((0,0,w,ch))
    w,h=im.size; target=250/190
    if w/h>target:
        cw=round(h*target); x0=(w-cw)//2; box=(x0,0,x0+cw,h)
    else:
        chh=round(w/target); y0=(h-chh)//2; box=(0,y0,w,y0+chh)
    crop=im.crop(box).resize((250,190),Image.LANCZOS)
    d=root+'/素材库/祀/卡面设计/'+rar+'/'+name
    im.save(d+'/背景图.png'); crop.save(d+'/立绘-250x190.png')
    crop.resize((750,570),Image.NEAREST).save(d+'/立绘-250x190-放大预览.png')
    crop.save(root+'/webui/data/art/%s.png'%art)
    crop.save(root+'/mods_src/GodotSiChar/images/packed/card_portraits/si/sichar-%s.png'%art)
    print(name, im.size, box)