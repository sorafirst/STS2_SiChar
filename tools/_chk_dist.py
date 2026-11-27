
from openpyxl import load_workbook
wb = load_workbook(r"E:/ai/杀戮尖塔2mod/docs/祀-卡牌总表-详版.xlsx")
s = wb["分布统计"]
for r in range(1, s.max_row + 1):
    print([s.cell(row=r, column=c).value for c in range(1, 7)])
