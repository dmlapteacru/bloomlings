"""Contact sheet of Bloom's closed bud look mock of 2026-12-24 (BudMock.cs).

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
    "1-start": "1 · Старт: бутон закрыт, на счётчике 52 — работа любого цвета",
    "2-counting": "2 · Счёт идёт от любых кубиков; под 40 взят рано и ждёт",
    "3-opening": "3 · Счётчик 0: Bloom раскрывает бутон",
    "4-open": "4 · Бутон раскрыт: под ним обычные кубики, игра идёт дальше",
}
TITLES = {
    "bud-A": "A · Один большой бутон на листьях, счётчик на бутоне",
    "bud-B": "B · Участок покрыт черепицей лепестков, бирка на стебле",
    "bud-C": "C · Маленький бутон на листьях, кольцо прогресса",
}
ORDER = ["1-start", "2-counting", "3-opening", "4-open"]


def font(size, bold=True):
    return ImageFont.truetype(FONT if bold else FONT_R, size)


def split(name):
    group, key = name[:5], name[6:]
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
    for group in ("bud-A", "bud-B", "bud-C"):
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
    d.text((gap, 14), "Bloomlings · закрытый бутон Bloom (L251/L253) · 3 вида · 24.12.2026", font=font(32), fill=INK)
    d.text((gap, 60), "Пример: копия L91 как «Уровень 251», бутон 10 × 12 клеток в середине, счёт 52 единицы работы любого цвета со старта. В движке ещё ничего нет.", font=font(20, False), fill=SUB)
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
