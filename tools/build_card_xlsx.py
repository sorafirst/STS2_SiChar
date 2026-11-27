
from openpyxl import Workbook
from openpyxl.styles import Font, PatternFill, Alignment, Border, Side
from openpyxl.utils import get_column_letter

rows = [
# 稀有度, 费用, 费用(升), 卡名, 类名, 类型, 目标, 数值(基础→升级), 效果
("初始","1","1","打击","SiStrike","攻击","单体","6 → 9","造成伤害"),
("初始","1","1","防御","SiDefend","技能","自身","5 → 8","获得格挡"),
("初始","0","0","封印","SiSeal","技能","单体","3→4 / 易伤1→2 / 虚弱1→2","造成伤害；消耗 1 张息壤；给予易伤 + 虚弱"),
("初始","1","0","天有洪炉","SiFurnace","技能","自身","格挡 3（不随升级）","获得 3 格挡；将 1 张息壤加入手牌"),
("普通","1","1","小憩","SiRest","技能","自身","8 → 11","获得格挡；抽 1 张牌"),
("普通","1","1","当烫则烫","SiDust","攻击","单体","8 → 11；易伤 1 → 2","造成伤害；给予易伤"),
("普通","1","1","息壤爆发","SiBurst","攻击","单体","18 → 24","消耗 1 张息壤；造成伤害"),
("普通","1","1","壤崩","SiCollapse","攻击","全体","6 → 8","群伤；本场每消耗过 2 张息壤，额外攻击 1 次（最多 +2）"),
("普通","0","0","枢转","SiPivot","技能","自身","能量 2 → 3","消耗 1 张息壤；获得能量"),
("普通","1","0","存禄","SiFortune","能力","自身","2 + 层数","化物/成长：回合开始时获得格挡"),
("普通","1","1","墨涌","SiInkSurge","攻击","全体","8 → 10；每化物 4 → 5","群伤，场上每有 1 个化物追加伤害"),
("普通","1","1","墨阵","SiInkArray","技能","自身","6 → 9；每化物 3","获得格挡，场上每有 1 个化物追加格挡"),
("普通","1","1","灌壤","SiSoilPour","攻击","单体","11 → 15","造成伤害；将 1 张息壤加入手牌"),
("罕见","1","1","向渊行","SiAbyssWalk","攻击","单体","7 → 10","造成伤害；本回合每消耗 1 张息壤额外攻击 1 次"),
("罕见","1","1","禁区","SiForbiddenZone","能力","自身","6 → 9","每当消耗 1 张息壤，对随机敌人造成伤害"),
("罕见","1","1","宏桥","SiGrandBridge","技能","自身","8 → 11","获得格挡；本回合消耗过息壤则再获得等量格挡"),
("罕见","2","1","喷涌","SiXirangForge","能力","自身","每回合 1 张","每回合开始时将 1 张息壤加入手牌"),
("罕见","1","0","净水节点","SiCleanseNode","技能","自身","2 张","将抽牌堆的 2 张牌变为息壤"),
("罕见","1","1","巨兽心脏","SiBeastHeart","能力","自身","2 → 3","回合结束时，手牌每有 1 张息壤获得格挡"),
("罕见","1","0","用奇","SiStratagem","能力","自身","1 + 层数","化物/成长：每打出 1 张攻击牌，对随机敌人造成伤害"),
("罕见","1","0","解燥","SiQuench","能力","自身","3","化物/成长：回合开始可消耗 1 张状态/诅咒，每次消耗获得 3 格挡"),
("罕见","1","1","点睛之笔","SiBrushTip","技能","自身","1 → 2 层","使最新打出的化物获得层数"),
("罕见","0","0","画中争锋","SiContest","技能","自身","3 → 4 层","消耗 1 张息壤；随机 1 个化物获得层数"),
("稀有","0","0","丹青不渝","SiUnfading","能力","自身","3 息壤 / 能量 2 / 抽 3 → 4","将 3 张息壤加入手牌；获得 2 能量；抽牌"),
("稀有","1","1","壤镜","SiMirror","技能","自身","—","复制手牌所有息壤；复制品带消耗（未升级还带虚无）"),
("稀有","1","1","伏龙","SiDragon","技能","单体","20 → 28","把 1 张息壤置于敌人身上，2 回合后破体造成伤害，其它敌人受一半；宿主先死立即破体"),
("稀有","2","2","镇渊","SiQuell","攻击","全体","8 → 11","消耗手牌所有息壤，每张对所有敌人造成伤害"),
("稀有","2","2","泼墨成雨","SiInkDownpour","技能","自身","3 层","场上所有化物各获得 3 层；消耗"),
("稀有","2","1","行度","SiCadence","能力","自身","1 + 层数","化物/成长：回合结束时对所有敌人造成伤害"),
("衍生","0","0","息壤","SiXirang","技能","自身","—","抽 2 张牌，然后弃 1 张牌（保留 + 消耗，不占牌组）"),
]

wb = Workbook()
ws = wb.active
ws.title = "祀-卡牌总表"
headers = ["稀有度","费用","费用(升级)","卡名","类名","类型","目标","数值(基础 → 升级)","效果"]
ws.append(headers)

thin = Side(style="thin", color="404040")
border = Border(left=thin, right=thin, top=thin, bottom=thin)
head_fill = PatternFill("solid", fgColor="2E8B74")
rar_fill = {
    "初始": PatternFill("solid", fgColor="BFBFBF"),
    "普通": PatternFill("solid", fgColor="D9EAD3"),
    "罕见": PatternFill("solid", fgColor="D0E0F0"),
    "稀有": PatternFill("solid", fgColor="F3E2B6"),
    "衍生": PatternFill("solid", fgColor="EADCF3"),
}
for c in ws[1]:
    c.font = Font(bold=True, color="FFFFFF", size=11)
    c.fill = head_fill
    c.alignment = Alignment(horizontal="center", vertical="center")
    c.border = border

for r in rows:
    ws.append(list(r))

for row in ws.iter_rows(min_row=2, max_row=ws.max_row):
    rarity = row[0].value
    for c in row:
        c.border = border
        c.alignment = Alignment(vertical="center", wrap_text=True)
    row[0].fill = rar_fill.get(rarity, PatternFill())
    for i in (1,2,5):
        row[i].alignment = Alignment(horizontal="center", vertical="center", wrap_text=True)

widths = {"A":9,"B":7,"C":11,"D":12,"E":17,"F":8,"G":8,"H":24,"I":62}
for k,v in widths.items():
    ws.column_dimensions[k].width = v
ws.row_dimensions[1].height = 24
ws.freeze_panes = "A2"
ws.auto_filter.ref = "A1:I%d" % ws.max_row

# 汇总行
ws.append([])
sum_row = ws.max_row + 1
ws.cell(row=sum_row, column=1, value="总计").font = Font(bold=True)
ws.cell(row=sum_row, column=2, value=len(rows)).font = Font(bold=True)
ws.cell(row=sum_row, column=4, value="初始 4 / 普通 9 / 罕见 10 / 稀有 6 / 衍生 1").font = Font(bold=True)

# 第二个 sheet：按稀有度汇总
ws2 = wb.create_sheet("分布")
ws2.append(["稀有度","张数","攻击","技能","能力"])
from collections import Counter
cnt = Counter(r[0] for r in rows)
type_cnt = {}
for r in rows:
    type_cnt.setdefault(r[0], Counter())[r[5]] += 1
for rar in ["初始","普通","罕见","稀有","衍生"]:
    t = type_cnt.get(rar, Counter())
    ws2.append([rar, cnt.get(rar,0), t.get("攻击",0), t.get("技能",0), t.get("能力",0)])
ws2.append(["总计", len(rows), sum(v["攻击"] for v in type_cnt.values()), sum(v["技能"] for v in type_cnt.values()), sum(v["能力"] for v in type_cnt.values())])
for c in ws2[1]:
    c.font = Font(bold=True, color="FFFFFF")
    c.fill = head_fill
    c.alignment = Alignment(horizontal="center")
for row in ws2.iter_rows(min_row=2, max_row=ws2.max_row):
    for c in row:
        c.border = border
        c.alignment = Alignment(horizontal="center")
for k,v in {"A":10,"B":8,"C":8,"D":8,"E":8}.items():
    ws2.column_dimensions[k].width = v

out = r"E:/ai/杀戮尖塔2mod/docs/祀-卡牌总表.xlsx"
wb.save(out)
print("saved", out)
