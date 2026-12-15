import glob, sys
from PIL import Image, ImageDraw, ImageFont
out_dir = sys.argv[1]; dst = sys.argv[2]; font_path = sys.argv[3]
F = lambda s: ImageFont.truetype(font_path, s)
BG = (46, 30, 20)

def frame(n):
    return Image.open(glob.glob(f"{out_dir}/{n}-*-19.5x9.png")[0]).convert("RGB")

# 1. Progress bars: the frame itself.
frame(410).save(f"{dst}/lab2-1-progress-bars.png")

# 2. Shop cards: five frames side by side, numbered.
cards = [frame(411 + i) for i in range(5)]
w, h = 720, int(2340 * 720 / 1080)
top = 110
sheet = Image.new("RGB", (w * 5 + 40 * 6, h + top + 40), BG)
d = ImageDraw.Draw(sheet)
for i, im in enumerate(cards):
    x = 40 + i * (w + 40)
    sheet.paste(im.resize((w, h), Image.LANCZOS), (x, top))
    names = ["garden offer", "wooden crate", "jewel box", "candy shop", "sunny sky"]
    d.text((x + w / 2, 58), f"{i + 1} · {names[i]}", font=F(54), fill=(255, 244, 215), anchor="mm")
sheet.save(f"{dst}/lab2-2-shop-cards.png")

# 3. Popups: rows are the five styles, columns the four contents; the popup's part of each frame.
styles = ["garden festival", "golden lotus vault", "flower market", "sky breakout", "fairy night"]
contents = ["offer", "skin", "avatar", "pack of two"]
cw, crop = 600, (0, 300, 1080, 2100)
ch = int((crop[3] - crop[1]) * cw / 1080)
left, top = 120, 110
sheet = Image.new("RGB", (left + 4 * (cw + 30) + 10, top + 5 * (ch + 30) + 10), BG)
d = ImageDraw.Draw(sheet)
for c, name in enumerate(contents):
    d.text((left + c * (cw + 30) + cw / 2, 58), name, font=F(54), fill=(255, 244, 215), anchor="mm")
for s in range(5):
    y = top + s * (ch + 30)
    d.text((60, y + ch / 2), str(s + 1), font=F(90), fill=(255, 244, 215), anchor="mm")
    for c in range(4):
        im = frame(416 + s * 4 + c).crop(crop).resize((cw, ch), Image.LANCZOS)
        sheet.paste(im, (left + c * (cw + 30), y))
sheet.save(f"{dst}/lab2-3-popups.png")
# And one sheet per style, bigger, for the phone.
for s in range(5):
    cw2 = 760
    ch2 = int((crop[3] - crop[1]) * cw2 / 1080)
    one = Image.new("RGB", (4 * (cw2 + 24) + 24, ch2 + 130), BG)
    d = ImageDraw.Draw(one)
    d.text((one.width / 2, 60), f"Popup style {s + 1} · {styles[s]}", font=F(60), fill=(255, 244, 215), anchor="mm")
    for c in range(4):
        im = frame(416 + s * 4 + c).crop(crop).resize((cw2, ch2), Image.LANCZOS)
        one.paste(im, (24 + c * (cw2 + 24), 110))
    one.save(f"{dst}/lab2-3-popups-style-{s + 1}.png")
print("ok")
