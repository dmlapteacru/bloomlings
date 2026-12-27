"""Contact sheet of Drop's well simple looks of 2026-12-27 (playtest/preview/WellMock.cs).

Usage: python3 contact.py <mock dir>   (writes <mock dir>/contact-sheet.png and adds a Russian caption bar to every *-x2.png)
"""
import os
import sys

from PIL import Image, ImageDraw, ImageFont

FONT = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"
FONT_R = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"
BG, INK, SUB = (40, 34, 30), (255, 244, 220), (225, 205, 175)
STEPS = {
    "1-start": "1 · Старт: колодец ждёт 40 синих, дороги к нему ещё нет",
    "2-counting": "2 · Дорога открыта: каждый житель бросает каплю",
    "3-drop": "3 · Ноль: из воды выныривает Drop",
    "4-sinking": "4 · Камни отскакивают по кругу, вода уходит",
    "5-free": "5 · На его месте свободный проход",
}
TITLES = {"well-B1": "B1 · Круглый", "well-B2": "B2 · Во всё своё место"}


def font(size, bold=True):
    return ImageFont.truetype(FONT if bold else FONT_R, size)


def main(root):
    width, gap, head = 560, 10, 110
    lines = []
    for group, title in TITLES.items():
        tiles = []
        for key, step in STEPS.items():
            path = os.path.join(root, f"{group}-{key}-x2.png")
            img = Image.open(path).convert("RGB")
            small = img.resize((width, img.height * width // img.width), Image.LANCZOS)
            tiles.append((small, step))
            out = Image.new("RGB", (img.width, img.height + 120), BG)
            out.paste(img, (0, 120))
            d = ImageDraw.Draw(out)
            d.text((24, 14), title, font=font(40), fill=INK)
            d.text((24, 66), step, font=font(32, False), fill=SUB)
            out.save(path, optimize=True)
        h = tiles[0][0].height
        line = Image.new("RGB", (len(tiles) * (width + gap) + gap, h + 100), BG)
        d = ImageDraw.Draw(line)
        d.text((gap, 10), title, font=font(30), fill=INK)
        for i, (t, step) in enumerate(tiles):
            x = gap + i * (width + gap)
            d.text((x, 56), step, font=font(17, False), fill=SUB)
            line.paste(t, (x, 86))
        lines.append(line)
    sheet = Image.new("RGB", (lines[0].width, head + sum(l.height + gap for l in lines)), (28, 24, 21))
    d = ImageDraw.Draw(sheet)
    d.text((gap, 14), "Bloomlings · колодец Drop (L351/L353) · вариант B проще · 27.12.2026", font=font(32), fill=INK)
    d.text((gap, 62), "Пример: копия L162 как «Уровень 351», колодец 10 × 10 клеток, 40 доставок синего. В движке ещё ничего нет.", font=font(20, False), fill=SUB)
    y = head
    for l in lines:
        sheet.paste(l, (0, y))
        y += l.height + gap
    sheet.save(os.path.join(root, "contact-sheet.png"), optimize=True)


if __name__ == "__main__":
    main(sys.argv[1])
