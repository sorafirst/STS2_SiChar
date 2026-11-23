
from openpyxl import Workbook
from openpyxl.styles import Font, PatternFill, Alignment, Border, Side
from collections import Counter

HEAD = "2E8B74"
thin = Side(style="thin", color="808080")
BORDER = Border(left=thin, right=thin, top=thin, bottom=thin)
RAR_FILL = {
    "初始": "BFBFBF", "普通": "D9EAD3", "罕见": "D0E0F0", "稀有": "F3E2B6", "衍生": "EADCF3",
}

# 稀有度, 费用, 升级费用, 卡名, 类名, 类型, 目标, 关键词, 基础数值, 升级变化, 效果, 卡面目录名
C = [
("初始",1,1,"打击","SiStrike","攻击","单体","—","6 伤害","伤害 +3（6→9）","造成 6 点伤害。","初始牌"),
("初始",1,1,"防御","SiDefend","技能","自身","—","5 格挡","格挡 +3（5→8）","获得 5 点格挡。","初始牌"),
("初始",0,0,"封印","SiSeal","技能","单体","—","4 伤害（消耗息壤时附带减益）","伤害 +2（4→6）","造成 4 点伤害；若消耗了 1 张息壤，额外给予 1 层易伤与 1 层虚弱。","初始牌"),
("初始",1,0,"天有洪炉","SiFurnace","技能","自身","—","4 格挡 + 1 张息壤","费用 1→0（格挡与产出不变）","获得 4 点格挡；将 1 张息壤加入手牌。","初始牌"),
("普通",1,1,"小憩","SiRest","技能","自身","—","8 格挡 + 抽 1","格挡 +3（8→11）","获得 8 点格挡；抽 1 张牌。","普通"),
("普通",1,1,"当烫则烫","SiDust","攻击","单体","—","8 伤害 / 易伤 1","伤害 +3（8→11）、易伤 +1","造成 8 点伤害；给予 1 层易伤。","普通"),
("普通",1,1,"息壤爆发","SiBurst","攻击","单体","—","18 伤害 / 消耗 1 息壤","伤害 +6（18→24）","消耗 1 张息壤；造成 18 点伤害。","普通"),
("普通",1,1,"壤崩","SiCollapse","攻击","全体","—","6 群伤 / 最多 3 段","伤害 +2（6→8）","对所有敌人造成 6 点伤害；本场每消耗过 2 张息壤额外攻击 1 次（最多 +2 次）。","普通"),
("普通",0,0,"枢转","SiPivot","技能","自身","消耗","能量 2","能量 +1（2→3）","消耗 1 张息壤；获得 2 点能量。","普通"),
("普通",1,0,"存禄","SiFortune","能力","自身","—","化物 · 2 + 层数 格挡","费用 1→0（数值不变）","化物/成长：回合开始时获得 2 + 层数 点格挡。","普通"),
("普通",1,1,"墨涌","SiInkSurge","攻击","全体","—","8 群伤 + 4×化物","基础 +2、每化物 +1（8/4 → 10/5）","对所有敌人造成 8 点伤害；场上每有 1 个化物，额外造成 4 点伤害。","普通"),
("普通",1,1,"墨阵","SiInkArray","技能","自身","—","6 格挡 + 3×化物","格挡 +3（6→9）","获得 6 点格挡；场上每有 1 个化物，额外获得 3 点格挡。","普通"),
("普通",1,1,"灌壤","SiSoilPour","攻击","单体","—","11 伤害 + 1 张息壤","伤害 +4（11→15）","造成 11 点伤害；将 1 张息壤加入手牌。","普通"),
("罕见",1,1,"向渊行","SiAbyssWalk","攻击","单体","—","7 伤害 ×（1 + 本回合消耗数）","伤害 +3（7→10）","造成 7 点伤害；本回合每消耗 1 张息壤，额外攻击 1 次。","罕见"),
("罕见",1,1,"禁区","SiForbiddenZone","能力","自身","—","每次消耗 6 伤害","伤害 +3（6→9）","每当消耗 1 张息壤，对随机一名敌人造成 6 点伤害。","罕见"),
("罕见",1,1,"宏桥","SiGrandBridge","技能","自身","—","8 + 8 格挡","每档 +3（8→11）","获得 8 点格挡；若本回合消耗过息壤，额外获得 8 点格挡。","罕见"),
("罕见",2,1,"喷涌","SiXirangForge","能力","自身","—","每回合 1 张息壤","费用 2→1","每回合开始时，将 1 张息壤加入手牌。","罕见"),
("罕见",1,0,"净水节点","SiCleanseNode","技能","自身","消耗","抽牌堆 2 张变息壤","费用 1→0","将抽牌堆的 2 张牌变为息壤。","罕见"),
("罕见",1,1,"巨兽心脏","SiBeastHeart","能力","自身","—","每息壤 2 格挡","每息壤 +1（2→3）","回合结束时，手牌每有 1 张息壤，获得 2 点格挡。","罕见"),
("罕见",1,0,"用奇","SiStratagem","能力","自身","—","化物 · 1 + 层数 伤害","费用 1→0（数值不变）","化物/成长：每打出 1 张攻击牌，对随机敌人造成 1 + 层数 点伤害。","罕见"),
("罕见",1,0,"解燥","SiQuench","能力","自身","消耗","化物 · 每次消耗 3 格挡","费用 1→0（数值不变）","化物/成长：回合开始时，可消耗手牌中 1 张状态或诅咒牌；每次消耗获得 3 点格挡。","罕见"),
("罕见",1,1,"点睛之笔","SiBrushTip","技能","自身","—","1 层化物层数","层数 +1（1→2）","使最新打出的化物获得 1 层化物层数。","罕见"),
("罕见",0,0,"画中争锋","SiContest","技能","自身","消耗","3 层化物层数","层数 +1（3→4）","消耗 1 张息壤；使随机 1 个化物获得 3 层化物层数。","罕见"),
("稀有",0,0,"丹青不渝","SiUnfading","能力","自身","—","3 息壤 / 2 能量 / 抽 3","抽牌 +1（3→4）","将 3 张息壤加入手牌；获得 2 点能量；抽 3 张牌。","稀有"),
("稀有",1,1,"壤镜","SiMirror","技能","自身","—","复制手牌全部息壤","复制品去掉虚无","复制手牌中所有息壤；复制品具有消耗（未升级还带虚无）。","稀有"),
("稀有",1,1,"伏龙","SiDragon","技能","单体","—","20 引爆伤害 + 半伤溅射","伤害 +8（20→28）","将手牌中 1 张息壤置于目标身上，2 回合后破体造成 20 点伤害，其它敌人受一半；宿主先死立即破体。","稀有"),
("稀有",2,2,"镇渊","SiQuell","攻击","全体","—","8 × 消耗的息壤数","每段 +3（8→11）","消耗手牌中所有息壤；每消耗 1 张，对所有敌人造成 8 点伤害。","稀有"),
("稀有",2,2,"泼墨成雨","SiInkDownpour","技能","自身","消耗","3 层（全体化物）","层数不变","使场上所有化物各获得 3 层化物层数；消耗。","稀有"),
("稀有",2,1,"行度","SiCadence","能力","自身","—","化物 · 1 + 层数 群体伤害","费用 2→1（数值不变）","化物/成长：回合结束时，对所有敌人造成 1 + 层数 点伤害。","稀有"),
("衍生",0,0,"息壤","SiXirang","技能","自身","保留 + 消耗","—","不可升级","抽 2 张牌，然后弃 1 张牌；不占牌组。","衍生"),
]

MINION = [
("存禄","SiFortune","普通","1→0","2 + 层数 格挡","3 层：获得格挡时抽 1 张牌（每回合 1 次）","6 层：回合结束的格挡改为 2 + 层数×2","10 层：回合结束时保留格挡到下回合"),
("用奇","SiStratagem","罕见","1→0","每攻击牌 1 + 层数 伤害","3 层：触发时获得 1 点格挡","6 层：触发时给予 1 层易伤","10 层：改为 1 + 层数×2，且每次触发打 2 次"),
("解燥","SiQuench","罕见","1→0","每次消耗 3 格挡","3 层：可消耗任意手牌","6 层：消耗时抽 1 张牌","10 层：每回合首次消耗获得 1 点能量"),
("行度","SiCadence","稀有","2→1","群体 1 + 层数 伤害","3 层：仅 1 名敌人时伤害翻倍","6 层：改为 2 + 层数×2，并给 1 层易伤","10 层：每第 3 回合结束额外触发一次"),
]

MECH = [
("息壤","0 费衍生技能，抽 2 弃 1；带保留 + 消耗，不占牌组；多个来源：天有洪炉/灌壤/喷涌/丹青不渝/净水节点/起始遗物枢壤仪。"),
("消耗息壤","多数输出牌以「消耗 1 张息壤」为代价（封印/息壤爆发/枢转/画中争锋/伏龙/镇渊）；消耗会进入消耗牌堆，本场累计，供壤崩、禁区、向渊行、宏桥读取。"),
("化物","以能力牌形式附着在身上的存在，带「成长」；四张：存禄、用奇、解燥、行度。层数写在 Power 上，状态栏显示层数。"),
("成长 / 层数","每次打出同名化物都会推进成长并叠层；3 / 6 / 10 层各解锁一档效果（见「化物成长」页）。"),
("重打结算","场上已有同名化物时再打一张，按「本卡当前阶位 + 1」结算（阶位：<3 层=1 阶、3–5=2 阶、≥6=3 阶），阶位取本次打出前的值，最高 3 阶；单卡连打 7 次层数序列 1→2→4→6→8→10。"),
("升级方式（化物）","四张化物的升级都是费用 -1，不改变层数与效果数值；因此它们的卡面不带括弧升级数值。"),
("关键词","消耗＝打出后移出本场战斗；虚无＝回合结束仍在手牌则消耗；保留＝回合结束不弃置。"),
]

wb = Workbook()
ws = wb.active
ws.title = "卡牌明细"
headers = ["稀有度","费用","升级费用","卡名","类名","内部 ID","类型","目标","关键词","基础数值","升级变化","效果（游戏内文案）","卡面文件"]
ws.append(headers)

def style_header(sheet, ncol):
    for c in sheet[1][:ncol]:
        c.font = Font(bold=True, color="FFFFFF", size=11)
        c.fill = PatternFill("solid", fgColor=HEAD)
        c.alignment = Alignment(horizontal="center", vertical="center", wrap_text=True)
        c.border = BORDER
    sheet.row_dimensions[1].height = 26

style_header(ws, len(headers))

for r in C:
    rar, cost, costup, name, cls, typ, target, kw, stats, up, effect, folder = r
    entry = "SICHAR-" + "".join("_" + ch if ch.isupper() else ch.upper() for ch in "").strip()
    # 内部 ID 按类名转 SNAKE
    import re
    snake = re.sub(r"(?<!^)(?=[A-Z])", "_", cls).upper()
    entry = "SICHAR-" + snake
    face = "素材库/祀/卡面设计/%s/%s/完整卡面.png" % (folder, name)
    ws.append([rar, cost, costup, name, cls, entry, typ, target, kw, stats, up, effect, face])

for row in ws.iter_rows(min_row=2, max_row=ws.max_row):
    for c in row:
        c.border = BORDER
        c.alignment = Alignment(vertical="center", wrap_text=True)
    row[0].fill = PatternFill("solid", fgColor=RAR_FILL[row[0].value])
    for i in (0,1,2,6,7):
        row[i].alignment = Alignment(horizontal="center", vertical="center", wrap_text=True)
    row[5].font = Font(name="Consolas", size=9)
    row[12].font = Font(size=8, color="666666")

for col, w in {"A":7,"B":6,"C":8,"D":11,"E":15,"F":24,"G":7,"H":7,"I":11,"J":22,"K":24,"L":58,"M":34}.items():
    ws.column_dimensions[col].width = w
ws.freeze_panes = "D2"
ws.auto_filter.ref = "A1:M%d" % ws.max_row

# ── 页 2：化物成长
ws2 = wb.create_sheet("化物成长")
ws2.append(["卡名","类名","稀有度","升级","基础效果","3 层","6 层","10 层"])
for r in MINION:
    ws2.append(list(r))
style_header(ws2, 8)
for row in ws2.iter_rows(min_row=2, max_row=ws2.max_row):
    for c in row:
        c.border = BORDER
        c.alignment = Alignment(vertical="top", wrap_text=True)
    row[2].fill = PatternFill("solid", fgColor=RAR_FILL[row[2].value])
for col, w in {"A":9,"B":15,"C":8,"D":8,"E":22,"F":34,"G":34,"H":34}.items():
    ws2.column_dimensions[col].width = w
ws2.freeze_panes = "A2"

# ── 页 3：分布
ws3 = wb.create_sheet("分布统计")
ws3.append(["稀有度","张数","攻击","技能","能力","平均费用"])
order = ["初始","普通","罕见","稀有","衍生"]
for rar in order:
    sub = [r for r in C if r[0] == rar]
    cnt = Counter(r[5] for r in sub)
    avg = round(sum(r[1] for r in sub) / len(sub), 2) if sub else 0
    ws3.append([rar, len(sub), cnt.get("攻击",0), cnt.get("技能",0), cnt.get("能力",0), avg])
tot_cnt = Counter(r[5] for r in C)
ws3.append(["合计", len(C), tot_cnt.get("攻击",0), tot_cnt.get("技能",0), tot_cnt.get("能力",0), round(sum(r[1] for r in C)/len(C), 2)])
style_header(ws3, 6)
for row in ws3.iter_rows(min_row=2, max_row=ws3.max_row):
    for c in row:
        c.border = BORDER
        c.alignment = Alignment(horizontal="center")
    row[0].fill = PatternFill("solid", fgColor=RAR_FILL.get(row[0].value, "EDEDED"))
ws3.cell(row=ws3.max_row, column=1).font = Font(bold=True)
for col, w in {"A":10,"B":8,"C":8,"D":8,"E":8,"F":11}.items():
    ws3.column_dimensions[col].width = w
note_row = ws3.max_row + 2
ws3.cell(row=note_row, column=1, value="卡池硬下限：商店 5 个卡位全程去重且只抽非基础（Attack ≥2 / Skill ≥2 / Power ≥1）；奖励按稀有度 roll，每个可抽稀有度必须有候选；「满屋芝士」需 8 张互不重复 Common。").font = Font(size=9, color="666666")

# ── 页 4：机制速查
ws4 = wb.create_sheet("机制速查")
ws4.append(["词条","说明"])
for r in MECH:
    ws4.append(list(r))
style_header(ws4, 2)
for row in ws4.iter_rows(min_row=2, max_row=ws4.max_row):
    for c in row:
        c.border = BORDER
        c.alignment = Alignment(vertical="top", wrap_text=True)
ws4.column_dimensions["A"].width = 18
ws4.column_dimensions["B"].width = 96

out = r"E:/ai/杀戮尖塔2mod/docs/祀-卡牌总表-详版-v2.xlsx"
wb.save(out)
print("saved", out, "rows", len(C))
