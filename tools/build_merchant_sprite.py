
import os
from PIL import Image

src = r"C:\Users\hkc\.dsh\attachments\v1\objects\95\95ff1536e93349e6f6f543ac159aa05c8a978b9844200ec7cd4c5f9c1fb2ce3f"
outdir = r"E:\ai\杀戮尖塔2mod\mods_src\GodotSiChar\SiChar\art\merchant"
os.makedirs(outdir, exist_ok=True)

im = Image.open(src).convert("RGBA")
bbox = im.getchannel("A").getbbox()
print("src", im.size, "bbox", bbox)
crop = im.crop(bbox)
TARGET_H = 960
w = round(crop.width * TARGET_H / crop.height)
small = crop.resize((w, TARGET_H), Image.LANCZOS)
dst = os.path.join(outdir, "si_merchant.png")
small.save(dst, optimize=True)
print("out", small.size, os.path.getsize(dst), "bytes")
