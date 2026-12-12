#!/usr/bin/env python3
"""Imports the owner's event scene packs (2026-12-10) as Scene Album scenes of an event series.

Usage: python3 -I tools/album/import_event_scenes.py <pack dir> <event>

<pack dir> is an unpacked event pack (Sweet_Hearts/, Egg_Trail/, Summer_Fest/): one folder per scene with background.png,
layout.json (canvas, layers by z: a `contact` layer of shadows and joins, then four `collectible` objects, each placed by its
top-left corner on the canvas) and one PNG per layer (preview.png and locked.png are references, not shipped). <event> is the
folder under content/events/ (valentine, easter, summer-fest).

It writes content/events/<event>/scenes/:
  - <event>-<scene>-background.jpg  the opaque background (quality 90, no chroma subsampling);
  - <event>-<scene>-contact.png     the contact layer, cropped to its alpha bounds plus 2 px, always in colour (the pack's
                                     README: shown with the objects, hidden only in an empty scene);
  - <event>-<scene>-<object>.png    each object cropped the same way (the crop's place on the canvas is kept in `rect`);
  - album-<event>.json              a bloomlings-album-catalog.v1 catalog of the event's scenes, each object bound to the
                                     picture code of the event level drawn after it (OBJECTS below, by the owner's titles)
                                     with that level's number as its level hint.
The event scenes are not in the game yet: the preview embeds them (frames 320+) and the event page will take them.
"""
import json
import os
import sys

from PIL import Image

# Scene folder → (scene id, English title, {object id: (English name, picture code)}). The picture is the event level's
# picture of the same subject (the owner drew the scene objects after them): series.json gives its level.
OBJECTS = {
    "valentine": [
        ("01_Cupid_Post", "cupid_post", "Cupid Post", {
            "balloon": ("Hot-Air Balloon", "P9228"), "mailbox": ("Mailbox", "P9227"),
            "letter": ("Valentine", "P9205"), "rose": ("Rose", "P9206")}),
        ("02_Romantic_Celebration", "romantic_celebration", "Romantic Celebration", {
            "tree": ("Love Tree", "P9224"), "swans": ("Swans", "P9219"),
            "glasses": ("Two Glasses", "P9223"), "cake": ("Party Cake", "P9230")}),
    ],
    "easter": [
        ("01_Easter_Bunny_Garden", "easter_bunny_garden", "Easter Bunny Garden", {
            "wreath": ("Easter Wreath", "P9309"), "bunny": ("Chocolate Bunny", "P9302"),
            "watering_can": ("Watering Can", "P9315"), "cookies": ("Easter Cookies", "P9316")}),
        ("02_Egg_Trail_Parade", "egg_trail_parade", "Egg Trail Parade", {
            "sign": ("Egg Trail Sign", "P9328"), "chick": ("Chick in a Basket", "P9318"),
            "wheelbarrow": ("Egg Wheelbarrow", "P9310"), "hen": ("Hen", "P9312")}),
    ],
    "summer-fest": [
        ("01_Sunny_Beach_Day", "sunny_beach_day", "Sunny Beach Day", {
            "umbrella": ("Beach Umbrella", "P9104"), "ring": ("Swim Ring", "P9107"),
            "bucket": ("Bucket and Spade", "P9110"), "cap": ("Summer Cap", "P9115")}),
        ("02_Festival_Meadow", "festival_meadow", "Festival Meadow", {
            "tent": ("Festival Tent", "P9120"), "cotton": ("Cotton Candy", "P9117"),
            "drum": ("Festival Drum", "P9118"), "popcorn": ("Popcorn", "P9116")}),
    ],
}


def crop(path, x, y, w, h):
    """The layer cropped to its alpha bounds plus 2 px, and its rect on the canvas."""
    layer = Image.open(path).convert("RGBA")
    assert layer.size == (w, h), (path, layer.size, (w, h))
    left, top, right, bottom = layer.getchannel("A").getbbox()
    box = (max(0, left - 2), max(0, top - 2), min(w, right + 2), min(h, bottom + 2))
    return layer.crop(box), [x + box[0], y + box[1], box[2] - box[0], box[3] - box[1]]


def main(pack, event):
    repo = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
    out = os.path.join(repo, "content", "events", event, "scenes")
    os.makedirs(out, exist_ok=True)
    series = json.load(open(os.path.join(repo, "content", "events", event, "series.json"), encoding="utf-8"))
    level_of = {x["picture"]: x["level"] for x in (series["levels"] if isinstance(series, dict) else series)}
    scenes, names = [], []
    for folder, sid, title, objects in OBJECTS[event]:
        src = os.path.join(pack, folder)
        layout = json.load(open(os.path.join(src, "layout.json"), encoding="utf-8"))
        w, h = layout["width"], layout["height"]
        prefix = event + "-" + sid
        background = Image.open(os.path.join(src, layout["background"])).convert("RGB")
        assert background.size == (w, h), folder
        background.save(os.path.join(out, prefix + "-background.jpg"), quality=90, optimize=True, subsampling=0)
        contact, entries = None, []
        for layer in sorted(layout["layers"], key=lambda l: l["z"]):
            picture, rect = crop(os.path.join(src, layer["file"]), layer["x"], layer["y"], layer["width"], layer["height"])
            assert rect[0] + rect[2] <= w and rect[1] + rect[3] <= h, (folder, layer["id"])
            name = prefix + "-" + layer["id"]
            picture.save(os.path.join(out, name + ".png"), optimize=True)
            if layer["kind"] == "contact":
                contact = {"layer": name, "rect": rect}
                continue
            english, code = objects[layer["id"]]
            assert code in level_of, (event, layer["id"], code)
            entries.append({"id": layer["id"], "title": "album.object." + sid + "." + layer["id"], "picture": code,
                            "levelHint": level_of[code], "layer": name, "rect": rect})
            names.append(("album.object." + sid + "." + layer["id"], english))
        assert contact and len(entries) == len(objects), folder
        scenes.append({"id": sid, "title": "album.scene." + sid, "canvas": [w, h], "background": prefix + "-background",
                       "contact": contact, "objects": entries})
        names.insert(len(names) - len(entries), ("album.scene." + sid, title))
    catalog = {
        "format": "bloomlings-album-catalog.v1",
        "source": "the owner's event scene pack of 2026-12-10 (tools/album/import_event_scenes.py)",
        "locked": {"saturation": 0, "brightness": 0.85},
        "scenes": scenes,
    }
    with open(os.path.join(out, "album-" + event + ".json"), "w", encoding="utf-8", newline="\n") as f:
        json.dump(catalog, f, indent=2)
        f.write("\n")
    for key, english in names:
        print(key + "," + english)


if __name__ == "__main__":
    if len(sys.argv) != 3 or sys.argv[2] not in OBJECTS:
        sys.exit(__doc__)
    main(sys.argv[1], sys.argv[2])
