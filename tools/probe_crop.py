from PIL import Image
import numpy as np
im = np.array(Image.open(r"D:/gal/NonoFlameSlashCard.png").convert("RGB")).astype(int)
row = 450
print("=== row y=450, x=100..190 ===")
for x in range(100, 191, 5):
    print(x, tuple(im[row, x]))
col = 500
print("=== col x=500, y=150..230 ===")
for y in range(150, 231, 5):
    print(y, tuple(im[y, col]))
