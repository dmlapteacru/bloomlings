"""Contact sheet of the fifth-place repair look mock of 2026-12-13 (RepairMock.cs).

Usage: python3 contact.py <mock dir>   (writes <mock dir>/contact-sheet.png and adds a Russian caption bar to every *-x2.png)
"""
import os
import sys

from PIL import Image, ImageDraw, ImageFont

FONT = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"
FONT_R = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"
BG = (40, 34, 30)
INK = (255, 244, 220)
SUB = (225, 205, 175)

STEPS = {
    "1-start": "1 · Старт: 4 места, пятое сломано, счётчик 30 Янтаря",
    "2-counting": "2 · Все 4 места заняты, Янтарь убирается, счёт идёт к 0",
    "3-repair": "3 · Счётчик 0: Твиг чинит пятое место",
    "4-after": "4 · Пятое место работает: в него встал следующий под",
}
TITLES = {
    "repair-A": "A · Треснувшее место, Твиг держит счётчик (как герой с замком)",
    "repair-B": "B · Место заколочено досками, бирка-кубик на гвозде",
    "repair-C": "C · Призрак места, кольцо прогресса цвета материала",
}
ORDER = ["1-start", "2-counting", "3-repair", "4-after"]


def font(size, bold=True):
    return ImageFont.truetype(FONT if bold else FONT_R, size)


def split(name):
    group, key = name[:8], name[9:]
    return TITLES.get(group, group), STEPS.get(key, key)


def add_caption(path):
    img = Image.open(path).convert("RGB")
    title, sub = split(os.path.basename(path)[:-len("-x2.png")])
    bar = 120
    out = Image.new("RGB", (img.width, img.height + bar), BG)
    out.paste(img, (0, bar))
    d = ImageDraw.Draw(out)
    d.text((24, 14), title, font=font(40), fill=INK)
    d.text((24, 66), sub + "   (×2)", font=font(32, False), fill=SUB)
    out.save(path, optimize=True)


def tile(path, width):
    img = Image.open(path).convert("RGB")
    h = int(img.height * width / img.width)
    img = img.resize((width, h), Image.LANCZOS)
    _, sub = split(os.path.basename(path)[:-len("-x2.png")])
    out = Image.new("RGB", (width, h + 40), BG)
    out.paste(img, (0, 40))
    ImageDraw.Draw(out).text((8, 8), sub, font=font(17, False), fill=SUB)
    return out


def main(root):
    width, gap = 560, 10
    built = []
    for group in ("repair-A", "repair-B", "repair-C"):
        files = [os.path.join(root, f"{group}-{k}-x2.png") for k in ORDER]
        tiles = [tile(f, width) for f in files if os.path.exists(f)]
        if not tiles:
            continue
        h = max(t.height for t in tiles)
        line = Image.new("RGB", (len(tiles) * (width + gap) + gap, h + 56), BG)
        ImageDraw.Draw(line).text((gap, 12), TITLES[group], font=font(28), fill=INK)
        for i, t in enumerate(tiles):
            line.paste(t, (gap + i * (width + gap), 52))
        built.append(line)
    head = 110
    W = max(b.width for b in built)
    H = head + sum(b.height + gap for b in built)
    sheet = Image.new("RGB", (W, H), (28, 24, 21))
    d = ImageDraw.Draw(sheet)
    d.text((gap, 14), "Bloomlings · ремонт пятого места Twig (L201/L203) · 3 вида · 13.12.2026", font=font(32), fill=INK)
    d.text((gap, 60), "Пример: копия L7 «Сова в дупле» как «Уровень 201», условие — 30 кубиков Янтаря где угодно на доске, со старта. В движке ещё ничего нет.", font=font(20, False), fill=SUB)
    y = head
    for b in built:
        sheet.paste(b, (0, y))
        y += b.height + gap
    sheet.save(os.path.join(root, "contact-sheet.png"), optimize=True)
    for f in sorted(os.listdir(root)):
        if f.endswith("-x2.png"):
            add_caption(os.path.join(root, f))


if __name__ == "__main__":
    main(sys.argv[1])
