
from openpyxl import load_workbook
p = r"E:/ai/杀戮尖塔2mod/docs/祀-卡牌总表.xlsx"
wb = load_workbook(p)
print("sheets", wb.sheetnames)
ws = wb["祀-卡牌总表"]
print("dims", ws.max_row, ws.max_column)
for r in range(1, 6):
    print([ws.cell(row=r, column=c).value for c in range(1, 10)])
print("last", [ws.cell(row=ws.max_row, column=c).value for c in range(1, 5)])
ws2 = wb["分布"]
print("dist", [[ws2.cell(row=r, column=c).value for c in range(1,6)] for r in range(1, ws2.max_row+1)])
