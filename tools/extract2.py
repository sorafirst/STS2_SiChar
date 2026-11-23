
import re, html, io, sys
src = io.open(r"E:/ai/杀戮尖塔2mod/.tools/dom2.html", encoding="utf-8").read()
m = re.search(r'<pre class="code" id="cs">(.*?)</pre>', src, re.S)
if not m:
    print("NO MATCH"); sys.exit(1)
code = html.unescape(m.group(1))
io.open(r"E:/ai/杀戮尖塔2mod/.tools/cscheck/Card.cs", "w", encoding="utf-8", newline="\n").write(code)
print(code)
