
data = open(r"E:/ai/杀戮尖塔2mod/dist/SiChar.pck","rb").read()
for k in [b"SICHAR-SI_BRUSH_TIP", b"SICHAR-SI_INK_DOWNPOUR", b"SICHAR-SI_CONTEST",
          b"SICHAR-EVOLUTION.runLine", b"stackTier.3",
          b"sichar-si_brush_tip.png", b"sichar-si_ink_downpour.png", b"sichar-si_contest.png"]:
    print(k.decode(), data.count(k))
