
from openpyxl import load_workbook
p = r"E:/ai/杀戮尖塔2mod/docs/祀-卡牌总表-详版.xlsx"
wb = load_workbook(p)
print("sheets", wb.sheetnames)
ws = wb["卡牌明细"]
print("dim", ws.max_row, ws.max_column)
print([ws.cell(row=1,column=c).value for c in range(1,14)])
for r in (2,10,15,30,31):
    print([ws.cell(row=r,column=c).value for c in range(1,14)])
for name in wb.sheetnames[1:]:
    s = wb[name]; print(name, s.max_row, s.max_column)
    print([s.cell(row=1,column=c).value for c in range(1,s.max_column+1)])
    print([s.cell(row=2,column=c).value for c in range(1,s.max_column+1)])
