from PIL import Image
# 立绘窗 = Portrait 节点自身（logical 250x190，左上 -125/-168）
# 3x 渲染里：原点 (18+150, 18+211)*3 = (504,687)，故窗口 = (129,183)-(879,753)
# 边缘那圈橙色外框像素在游戏里正好被 PortraitBorder 覆盖，不需要额外内缩。
im = Image.open(r"D:/gal/NonoFlameSlashCard.png").convert("RGB")
crop = im.crop((129, 183, 879, 753)).resize((250,190), Image.LANCZOS)
crop.save(r"E:/ai/杀戮尖塔2mod/GodotMod/images/packed/card_portraits/necrobinder/nono_rest_card.png")
print("portrait", crop.size)
