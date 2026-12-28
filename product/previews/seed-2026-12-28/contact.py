"""The comparison sheet of Bloom's seed's two looks of 2026-12-28 (playtest/preview/SeedMock.cs).

Usage: python3 contact.py <mock dir> <out dir>   (reads <mock dir>/seed-*-x2.png and seed-*-3-choice.png)
"""
import os
import sys

from PIL import Image, ImageDraw, ImageFont

FONT = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"
FONT_R = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"
BG, INK, SUB = (40, 34, 30), (255, 244, 220), (225, 205, 175)
TITLES = {"A": "A · Росток и грядки", "B": "B · Семечко и гнёзда"}
STEPS = {
    "1-start": ("1 · Старт: видно новый под и две колонки, куда его можно посадить",) * 2,
    "2-working": ("2 · Под с семечком работает на месте",) * 2,
    "3-choice": ("3 · Созрел: игра ждёт, под примерен на обе колонки", "3 · Созрел: игра ждёт, два гнезда светятся"),
    "4-planting": ("4 · Игрок выбрал левую колонку, под летит туда", "4 · Игрок выбрал левую колонку, семечко летит туда"),
    "5-planted": ("5 · Новый под сверху, жёлтый 32 сдвинулся вниз",) * 2,
}


def font(size, bold=True):
    return ImageFont.truetype(FONT if bold else FONT_R, size)


def main(src, out):
    width, gap, head, cap = 860, 16, 130, 44
    rows = []
    for key, texts in STEPS.items():
        pair = []
        for v in TITLES:
            img = Image.open(os.path.join(src, f"seed-{v}-{key}-x2.png")).convert("RGB")
            pair.append(img.resize((width, img.height * width // img.width), Image.LANCZOS))
        rows.append((pair, texts))
    h = rows[0][0][0].height
    sheet = Image.new("RGB", (width * 2 + gap * 3, head + len(rows) * (h + cap + gap)), BG)
    d = ImageDraw.Draw(sheet)
    d.text((gap, 14), "Семечко Bloom · черновик вида · 28.12.2026", font=font(34), fill=INK)
    for i, title in enumerate(TITLES.values()):
        d.text((gap + i * (width + gap), 72), title, font=font(36), fill=(255, 214, 110))
    y = head
    for pair, texts in rows:
        for i, (img, text) in enumerate(zip(pair, texts)):
            x = gap + i * (width + gap)
            d.text((x, y + 6), text, font=font(23, False), fill=SUB)
            sheet.paste(img, (x, y + cap))
        y += h + cap + gap
    sheet.save(os.path.join(out, "contact-sheet.png"), optimize=True)
    for v in TITLES:
        Image.open(os.path.join(src, f"seed-{v}-3-choice.png")).convert("RGB").save(os.path.join(out, f"phone-{v}.png"), optimize=True)


if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2])
