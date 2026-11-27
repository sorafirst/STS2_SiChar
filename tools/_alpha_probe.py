from PIL import Image
p = r"C:\Users\hkc\.dsh\attachments\v1\objects\95\95ff1536e93349e6f6f543ac159aa05c8a978b9844200ec7cd4c5f9c1fb2ce3f"
im = Image.open(p).convert("RGBA")
print(im.mode, im.size)
a = im.getchannel("A")
print("alpha bbox", a.getbbox(), "min/max", a.getextrema())
for xy in [(2,2),(im.width-3,2),(2,im.height-3),(im.width-3,im.height-3),(im.width//2,5)]:
    print(xy, im.getpixel(xy))
