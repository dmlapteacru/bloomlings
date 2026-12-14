using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The drawn items of Twig's Slingshot+ (the owner's twenty objects of 2026-12-14, plan §4.6), in a cosy garden look with
    /// the families' accents (Bloom pink flowers, Drop blue water, Sprig green leaves, Twig acorn-brown wood): each item fills
    /// its box with the silhouette of its collider (<see cref="PhysicsItems"/>, the game's <c>Shapes</c>) and flashes white on a
    /// hit. No hit counters (the owner's decision): the damage is the look. What pops has no damaged state; what cracks shows
    /// its first hit (a zig-zag crack in clay, a missing slat in the crate, a crack across the plank, the birdhouse's bird gone
    /// and its roof cracked, the keg's rope hoop sprung with acorns spilling); what never breaks never cracks: tin dents more
    /// the more often it was struck, rubber and wool show nothing. The one wooden table; a break's debris and a landing in the
    /// material's colours (<see cref="SlingshotPhysicsDebris"/>); a hard landing's dust puff.
    /// </summary>
    public static class SlingshotPhysicsArt
    {
        /// <summary>
        /// One item filling <paramref name="box"/>, the unturned box of its body (its middle the body's origin; the caller turns
        /// it by <paramref name="turn"/> degrees clockwise, which round items take back for their light so it stays at the upper
        /// left as they roll): <see cref="PhysicsItemSpec.Width"/> × <see cref="PhysicsItemSpec.Height"/> cells, a plank as wide
        /// as its row makes it. <paramref name="hp"/> is its hits left (a cracking item shows its damage below
        /// <see cref="PhysicsItemSpec.Hits"/>), <paramref name="flash"/> (0–1) whitens it after a hit, <paramref name="struck"/>
        /// is how often the acorn struck it (tin's dents).
        /// </summary>
        public static void Item(IPainter p, PhysicsItemKind kind, int hp, Box box, float flash, float turn = 0f, int struck = 0)
        {
            PhysicsItemSpec spec = PhysicsItems.Of(kind);
            float cell = box.Height / spec.Height;
            float line = Math.Max(1.5f, cell * 0.03f);
            bool cracked = spec.Class == PhysicsClass.Cracks && hp < spec.Hits;
            p.Mark(Slot(kind));
            if (spec.Shape != PhysicsShape.Circle)
            {
                Shadow(p, spec, box, cell);
            }

            switch (kind)
            {
                case PhysicsItemKind.Jar:
                    Jar(p, box, cell, line);
                    break;
                case PhysicsItemKind.Bottle:
                    Bottle(p, spec, box, cell, line);
                    break;
                case PhysicsItemKind.Cup:
                    Cup(p, box, cell, line);
                    break;
                case PhysicsItemKind.Plate:
                    Plate(p, box, line);
                    break;
                case PhysicsItemKind.Vase:
                    Vase(p, box, cell, line);
                    break;
                case PhysicsItemKind.Apple:
                    Apple(p, box, line, turn);
                    break;
                case PhysicsItemKind.Pot:
                    Pot(p, box, cell, line, cracked);
                    break;
                case PhysicsItemKind.HoneyPot:
                    HoneyPot(p, box, line, turn, cracked);
                    break;
                case PhysicsItemKind.Crate:
                    Crate(p, box, cell, line, cracked);
                    break;
                case PhysicsItemKind.Plank:
                    Plank(p, box, cell, line, cracked);
                    break;
                case PhysicsItemKind.Birdhouse:
                    Birdhouse(p, spec, box, cell, line, cracked);
                    break;
                case PhysicsItemKind.Keg:
                    Keg(p, box, line, turn, cracked);
                    break;
                case PhysicsItemKind.Can:
                    Can(p, box, cell, line, struck);
                    break;
                case PhysicsItemKind.WateringCan:
                    WateringCan(p, spec, box, cell, line, struck);
                    break;
                case PhysicsItemKind.Ball:
                    Ball(p, box, line, turn);
                    break;
                case PhysicsItemKind.Yarn:
                    Yarn(p, box, line, turn);
                    break;
                case PhysicsItemKind.Boot:
                    Boot(p, spec, box, cell, line);
                    break;
                case PhysicsItemKind.Boulder:
                    Boulder(p, box, cell, line);
                    break;
                default:
                    Masonry(p, spec, box, cell, line);
                    break;
            }

            if (flash > 0f)
            {
                Silhouette(p, spec, box, cell, Rgba.White.WithAlpha(0.6f * Math.Min(1f, flash)));
            }
        }

        /// <summary>The asset slot an item's drawing stands in for.</summary>
        public static string Slot(PhysicsItemKind kind) => kind switch
        {
            PhysicsItemKind.Jar => "ui.minigame.glass",
            PhysicsItemKind.Bottle => "ui.minigame.bottle",
            PhysicsItemKind.Cup => "ui.minigame.cup",
            PhysicsItemKind.Plate => "ui.minigame.plate",
            PhysicsItemKind.Vase => "ui.minigame.vase",
            PhysicsItemKind.Apple => "ui.minigame.apple",
            PhysicsItemKind.Pot => "ui.minigame.clay",
            PhysicsItemKind.HoneyPot => "ui.minigame.honey_pot",
            PhysicsItemKind.Crate => "ui.minigame.crate",
            PhysicsItemKind.Plank => "ui.minigame.plank",
            PhysicsItemKind.Birdhouse => "ui.minigame.birdhouse",
            PhysicsItemKind.Keg => "ui.minigame.keg",
            PhysicsItemKind.Can => "ui.minigame.can",
            PhysicsItemKind.WateringCan => "ui.minigame.watering_can",
            PhysicsItemKind.Ball => "ui.minigame.ball",
            PhysicsItemKind.Yarn => "ui.minigame.yarn",
            PhysicsItemKind.Boot => "ui.minigame.boot",
            PhysicsItemKind.Slab => "ui.minigame.slab",
            PhysicsItemKind.Post => "ui.minigame.post",
            _ => "ui.minigame.boulder",
        };

        /// <summary>
        /// The one wooden table: its top board <paramref name="top"/> (its top edge the world's y = 0, where the items stand),
        /// an apron under it, two sturdy legs at its ends (the slingshot stands under its middle) down to <paramref name="floorY"/> and a soft shadow on the
        /// floor; lit from above as the shelves' planks are.
        /// </summary>
        public static void Table(IPainter p, Box top, float floorY, float cell)
        {
            p.Mark("ui.minigame.table");
            float h = top.Height;
            float legW = cell * 0.3f;
            float inset = Math.Min(cell * 0.45f, top.Width * 0.12f);

            // The floor: a soft shadow strip under the whole table, darker under each foot.
            p.FillRound(new Box(top.Left - (cell * 0.15f), floorY - (cell * 0.06f), top.Right + (cell * 0.15f), floorY + (cell * 0.12f)), cell * 0.09f, C.GardenShadow.WithAlpha(0.14f));
            // Two legs at its ends: the slingshot stands under the middle, in front of nothing.
            var legs = new[] { top.Left + inset + (legW / 2f), top.Right - inset - (legW / 2f) };
            foreach (float x in legs)
            {
                p.FillRound(new Box(x - (legW * 0.95f), floorY - (legW * 0.14f), x + (legW * 0.95f), floorY + (legW * 0.16f)), legW * 0.15f, C.GardenShadow.WithAlpha(0.22f));
                Box leg = new Box(x - (legW / 2f), top.Bottom - 1f, x + (legW / 2f), floorY);
                p.FillRoundGradient(leg, legW * 0.18f, C.WoodDarkTop, C.WoodDark);
                p.Line(leg.Left + (legW * 0.24f), leg.Top + (h * 0.8f), leg.Left + (legW * 0.24f), leg.Bottom - (legW * 0.35f), Math.Max(1.5f, legW * 0.12f), C.WoodDarkTop.Lighten(0.18f));
                p.Line(leg.Right - (legW * 0.12f), leg.Top + (h * 0.5f), leg.Right - (legW * 0.12f), leg.Bottom - (legW * 0.2f), Math.Max(1f, legW * 0.08f), C.WoodDarkLine.WithAlpha(0.5f));
                p.FillRound(new Box(leg.Left - (legW * 0.06f), floorY - (legW * 0.22f), leg.Right + (legW * 0.06f), floorY), legW * 0.08f, C.WoodDarkLine.Mix(C.WoodDark, 0.4f));
            }

            // The apron under the top between the outer legs, in its shadow.
            Box apron = new Box(top.Left + inset - (legW * 0.1f), top.Bottom - 1f, top.Right - inset + (legW * 0.1f), top.Bottom + (cell * 0.2f));
            p.FillRoundGradient(apron, cell * 0.04f, C.WoodDark, C.WoodDarkTop.Mix(C.WoodDark, 0.5f));
            p.Line(apron.Left + (cell * 0.04f), apron.Bottom - 1f, apron.Right - (cell * 0.04f), apron.Bottom - 1f, Math.Max(1.5f, cell * 0.025f), C.WoodDarkLine.WithAlpha(0.7f));

            // The top board lit from above, its front edge and a little grain.
            p.FillRound(top.Offset(0f, h * 0.35f), h * 0.3f, C.GardenShadow.WithAlpha(0.25f));
            p.FillRoundGradient(top, h * 0.3f, C.WoodLight, C.WoodMid);
            p.Line(top.Left + (h * 0.3f), top.Bottom - 1.5f, top.Right - (h * 0.3f), top.Bottom - 1.5f, Math.Max(1.5f, h * 0.14f), C.WoodEdge);
            p.Line(top.Left + (h * 0.3f), top.Top + 1f, top.Right - (h * 0.3f), top.Top + 1f, Math.Max(1f, h * 0.08f), Rgba.White.WithAlpha(0.45f));
            for (float x = top.Left + (cell * 0.35f); x < top.Right - (cell * 0.9f); x += cell * 1.3f)
            {
                p.Line(x, top.Top + (h * 0.55f), x + (cell * 0.55f), top.Top + (h * 0.55f), Math.Max(1f, h * 0.06f), C.WoodGrain.WithAlpha(0.55f));
            }
        }

        /// <summary>
        /// A <paramref name="kind"/>'s end at the screen point (<paramref name="x"/>, <paramref name="y"/>), its box's middle,
        /// <paramref name="since"/> seconds after it: the pieces of <see cref="SlingshotPhysicsDebris.Pieces"/> (its velocity
        /// then, cells a second with y down, is <paramref name="vx"/>, <paramref name="vy"/>) in the material's colours, fading
        /// out. What breaks pops in place; what never breaks lands with its material's landing on the ground under its middle (a
        /// tin can's clank rings round its middle, so a struck can rings where it stands too).
        /// </summary>
        public static void Debris(IPainter p, PhysicsItemKind kind, float x, float y, float vx, float vy, float since, float cell, int seed)
        {
            if (since < 0f || since > SlingshotPhysicsDebris.DebrisSeconds)
            {
                return;
            }

            p.Mark("ui.minigame.debris");
            PhysicsItemSpec spec = PhysicsItems.Of(kind);
            if (SlingshotPhysicsDebris.IsLanding(spec.Break))
            {
                y += spec.Height * cell / 2f;
            }

            (Rgba body, Rgba accent, Rgba light) = DebrisColors(kind);
            float line = Math.Max(1.5f, cell * 0.03f);
            foreach (DebrisPiece piece in SlingshotPhysicsDebris.Pieces(spec.Break, seed, since, vx, vy, spec.Width, spec.Height))
            {
                if (piece.Alpha <= 0.01f)
                {
                    continue;
                }

                Rgba color = piece.Tone == 0 ? body : piece.Tone == 1 ? accent : light;
                float px = x + (piece.X * cell), py = y + (piece.Y * cell);
                float pw = Math.Max(2f, piece.Width * cell), ph = Math.Max(1.5f, piece.Height * cell);
                switch (piece.Shape)
                {
                    case DebrisShape.Shard:
                        p.PushAlpha(piece.Alpha);
                        p.PushRotate(piece.Turn, px, py);
                        Box shard = Box.FromCenter(px, py, pw, ph).Scale(ShapeRaster.Margin, ShapeRaster.Margin);
                        p.ShapeOf("ui.minigame.debris/shard", ShardSdf, shard, Outline(kind, color));
                        p.ShapeOf("ui.minigame.debris/shard_face", ShardFaceSdf, shard, color);
                        if (piece.Glint > 0.05f)
                        {
                            p.ShapeOf("ui.minigame.debris/shard_face", ShardFaceSdf, shard, Rgba.White.WithAlpha(0.9f * piece.Glint));
                        }

                        p.PopTransform();
                        p.PopAlpha();
                        break;
                    case DebrisShape.Chunk:
                        p.PushAlpha(piece.Alpha);
                        p.PushRotate(piece.Turn, px, py);
                        if (kind == PhysicsItemKind.Keg && piece.Tone == 1)
                        {
                            // The keg's acorns tumble out with its staves.
                            float acorn = Math.Max(pw, ph) * 1.6f;
                            SlingshotScreen.Acorn(p, Box.FromCenter(px, py, acorn, acorn));
                        }
                        else
                        {
                            Box chunk = Box.FromCenter(px, py, pw, ph).Scale(ShapeRaster.Margin, ShapeRaster.Margin);
                            p.ShapeOf("ui.minigame.debris/chunk", ChunkSdf, chunk, Outline(kind, color));
                            p.ShapeOf("ui.minigame.debris/chunk_face", ChunkFaceSdf, chunk, color);
                        }

                        p.PopTransform();
                        p.PopAlpha();
                        break;
                    case DebrisShape.Splinter:
                        p.PushAlpha(piece.Alpha);
                        p.PushRotate(piece.Turn, px, py);
                        Box stick = Box.FromCenter(px, py, pw, Math.Max(3f, ph)).Scale(ShapeRaster.Margin, ShapeRaster.Margin);
                        p.ShapeOf("ui.minigame.debris/splinter", SplinterSdf, stick, C.WoodDark);
                        p.ShapeOf("ui.minigame.debris/splinter_face", SplinterFaceSdf, stick, color);
                        p.PopTransform();
                        p.PopAlpha();
                        break;
                    case DebrisShape.Droplet:
                        p.PushRotate(piece.Turn, px, py);
                        p.FillRound(Box.FromCenter(px, py, pw, ph), ph / 2f, Outline(kind, color).WithAlpha(piece.Alpha));
                        p.FillRound(Box.FromCenter(px, py, pw - (line * 0.8f), Math.Max(1f, ph - (line * 0.8f))), ph / 2f, color.WithAlpha(piece.Alpha));
                        p.FillCircle(px + (pw * 0.12f), py - (ph * 0.18f), ph * 0.18f, Rgba.White.WithAlpha(0.7f * piece.Alpha));
                        p.PopTransform();
                        break;
                    case DebrisShape.Ring:
                        float ring = Math.Max(1.5f, piece.Height * cell);
                        p.StrokeCircle(px, py, pw / 2f, ring + line, Outline(kind, color).WithAlpha(0.55f * piece.Alpha));
                        p.StrokeCircle(px, py, pw / 2f, ring, color.WithAlpha(piece.Alpha));
                        break;
                    case DebrisShape.Spark:
                        Spark(p, px, py, piece.Width * cell, piece.Height * cell, piece.Turn, line, color.WithAlpha(piece.Alpha), Outline(kind, color).WithAlpha(0.35f * piece.Alpha));
                        break;
                    case DebrisShape.Curl:
                        Curl(p, px, py, pw, Math.Max(1.5f, ph), piece.Turn, color.WithAlpha(piece.Alpha), Outline(kind, color).WithAlpha(0.6f * piece.Alpha));
                        break;
                    default:
                        // A puff: a soft cloud, flattened along the ground when it is lower than it is wide.
                        p.FillRound(Box.FromCenter(px, py + (ph * 0.05f), pw, ph), ph / 2f, Outline(kind, color).WithAlpha(0.45f * piece.Alpha));
                        p.FillRound(Box.FromCenter(px, py, pw * 0.88f, ph * 0.86f), ph * 0.43f, color.WithAlpha(piece.Alpha));
                        p.FillRound(Box.FromCenter(px - (pw * 0.1f), py - (ph * 0.14f), pw * 0.5f, ph * 0.45f), ph * 0.22f, Rgba.White.WithAlpha(0.35f * piece.Alpha));
                        break;
                }
            }
        }

        /// <summary>
        /// A hard landing's dust puff at the screen point (<paramref name="x"/>, <paramref name="y"/>) where the item touched down:
        /// three soft cream clouds spreading along the ground and fading over <see cref="SlingshotPhysicsDebris.PuffSeconds"/>,
        /// bigger for a harder landing (<paramref name="strength"/> 0–1).
        /// </summary>
        public static void Puff(IPainter p, float x, float y, float strength, float since, float cell)
        {
            if (since < 0f || since > SlingshotPhysicsDebris.PuffSeconds || strength <= 0f)
            {
                return;
            }

            p.Mark("ui.minigame.puff");
            float s = Math.Min(1f, strength);
            float u = since / SlingshotPhysicsDebris.PuffSeconds;
            float ease = 1f - ((1f - u) * (1f - u));
            float r0 = cell * (0.07f + (0.08f * s));
            float spread = cell * (0.2f + (0.3f * s));
            float alpha = 0.75f * (0.45f + (0.55f * s)) * (1f - (u * u));
            for (int side = -1; side <= 1; side++)
            {
                float cx = x + (side * spread * ease);
                float cy = y - (cell * 0.03f) - (side == 0 ? cell * 0.1f * ease : cell * 0.03f * ease);
                float r = r0 * (1f + (1.5f * ease)) * (side == 0 ? 0.85f : 1f);
                p.FillCircle(cx, cy, r, C.CreamLip.WithAlpha(alpha * 0.55f));
                p.FillCircle(cx - (r * 0.08f), cy - (r * 0.12f), r * 0.82f, C.CreamTop.WithAlpha(alpha));
            }
        }

        // ---- The colours ----

        private static Rgba Porcelain => Rgba.White.Mix(C.CreamTop, 0.25f);

        private static Rgba PorcelainShade => C.CreamTop.Mix(C.MedalSilver, 0.45f);

        private static Rgba PorcelainEdge => C.MedalSilver.Darken(0.3f);

        private static Rgba GlassEdge => C.FxGlass.Mix(C.WaterDeep, 0.45f);

        private static Rgba Jam => C.LotusFill.Mix(C.BadgeHard, 0.3f);

        private static Rgba Gingham => C.BadgeHard.Mix(C.LotusFill, 0.35f);

        private static Rgba DewGlass => C.FxGlass.Mix(C.StateLink2, 0.4f);

        private static Rgba DewEdge => C.ButtonBlue.Darken(0.32f);

        private static Rgba VaseGlaze => C.LotusTip.Mix(Rgba.White, 0.25f);

        private static Rgba VaseEdge => C.LotusLine.Mix(C.MedalSilver.Darken(0.3f), 0.45f);

        private static Rgba Clay => C.ButtonOrange.Mix(C.BadgeHard, 0.45f).Mix(C.WoodMid, 0.2f);

        private static Rgba Amber => C.ButtonOrange.Mix(C.WoodDarkTop, 0.35f);

        private static Rgba Honey => C.MedalGold.Lighten(0.3f);

        private static Rgba HoneyEdge => C.ButtonOrange.Darken(0.3f);

        private static Rgba Rope => C.WoodLight.Mix(C.ButtonOrange, 0.2f);

        private static Rgba RoofWood => C.WoodDark.Mix(C.BadgeHard, 0.22f);

        private static Rgba Tin => C.MedalSilver;

        private static Rgba TinDark => C.TileStoneEdge;

        private static Rgba CanBlue => C.ButtonBlue;

        private static Rgba YarnPink => C.LotusFill.Lighten(0.12f);

        private static Rgba BootYellow => C.MedalGold;

        private static Rgba BootEdge => C.ButtonOrange.Darken(0.38f);

        private static Rgba BoulderStone => C.TileStone.Mix(C.StoneMoss, 0.2f);

        private static Rgba BoulderEdge => C.TileStoneEdge.Darken(0.32f);

        /// <summary>A soft shadow under the item's foot (none under a round one: it would roll round with it).</summary>
        private static void Shadow(IPainter p, PhysicsItemSpec spec, Box box, float cell)
        {
            float foot = spec.Shape == PhysicsShape.Trapezoid || spec.Shape == PhysicsShape.House || spec.Shape == PhysicsShape.Spout ? spec.Detail / spec.Width : 0.92f;
            float half = box.Width * foot / 2f;
            float middle = spec.Shape == PhysicsShape.Spout ? box.Left + half : box.CenterX;
            float t = Math.Min(box.Height, cell) * 0.09f;
            p.FillRound(new Box(middle - half, box.Bottom - (t * 0.6f), middle + half, box.Bottom + (t * 0.45f)), t * 0.5f, C.GardenShadow.WithAlpha(0.25f));
        }

        // ---- What pops: glass, porcelain, fruit ----

        /// <summary>A jam jar (Bloom): pink jam behind the glass, a cream label with a pink flower, a gingham cover tied over its lid.</summary>
        private static void Jar(IPainter p, Box box, float cell, float line)
        {
            float w = box.Width, h = box.Height;
            float r = cell * 0.13f;
            Box body = new Box(box.Left, box.Top + (h * 0.14f), box.Right, box.Bottom);
            p.FillRound(body, r, GlassEdge);
            p.FillRoundGradient(body.Inset(line), Math.Max(1f, r - line), C.FxGlass, C.FxGlass.Mix(C.WaterTop, 0.22f));

            // The jam up to the jar's shoulder, its surface catching the light.
            float gap = line * 1.6f;
            Box jam = new Box(body.Left + gap, box.Top + (h * 0.33f), body.Right - gap, body.Bottom - gap);
            float jr = Math.Max(1f, r - gap);
            p.FillRoundGradient(jam, jr, Jam.Lighten(0.12f), Jam.Darken(0.14f));
            p.FillRound(new Box(jam.Left, jam.Top, jam.Right, jam.Top + (h * 0.06f)), h * 0.03f, Jam.Lighten(0.32f));

            Box label = Box.FromCenter(box.CenterX, box.Top + (h * 0.66f), w * 0.6f, h * 0.27f);
            p.FillRound(label, label.Height * 0.32f, C.CreamTop);
            p.StrokeRound(label, label.Height * 0.32f, line * 0.6f, Jam.Darken(0.3f).WithAlpha(0.7f));
            Flower(p, label.CenterX, label.CenterY, label.Height * 0.36f, C.LotusFill, line * 0.5f);
            p.FillRound(new Box(body.Left + (w * 0.08f), body.Top + (h * 0.1f), body.Left + (w * 0.16f), body.Bottom - (h * 0.1f)), w * 0.04f, Rgba.White.WithAlpha(0.6f));

            // The gingham cover: its frill with a scalloped hem, the cap over the lid, the cord tied round the neck.
            Box frill = new Box(box.Left + (w * 0.02f), box.Top + (h * 0.09f), box.Right - (w * 0.02f), box.Top + (h * 0.24f));
            const int Scallops = 5;
            for (int i = 0; i < Scallops; i++)
            {
                float sx = frill.Left + (frill.Width * (i + 0.5f) / Scallops);
                p.FillCircle(sx, frill.Bottom - (line * 0.3f), (frill.Width / Scallops * 0.5f) + (line * 0.4f), Gingham.Darken(0.3f));
                p.FillCircle(sx, frill.Bottom - (line * 0.3f), frill.Width / Scallops * 0.5f, Gingham);
            }

            GinghamCloth(p, frill, frill.Height * 0.35f, line);
            GinghamCloth(p, new Box(box.Left + (w * 0.12f), box.Top, box.Right - (w * 0.12f), box.Top + (h * 0.15f)), h * 0.06f, line);
            p.Line(box.Left + (w * 0.07f), box.Top + (h * 0.14f), box.Right - (w * 0.07f), box.Top + (h * 0.14f), line * 1.2f, C.WoodDark);
        }

        /// <summary>A dew bottle (Drop): light blue glass on its collider's body and neck, dew at its bottom, a cork and a label with a blue drop.</summary>
        private static void Bottle(IPainter p, PhysicsItemSpec spec, Box box, float cell, float line)
        {
            Cut cut = CutOf(PhysicsItemKind.Bottle);
            float w = box.Width, h = box.Height;
            float neckW = Math.Min(w, spec.Detail * cell);
            Body(p, cut, box, DewEdge, DewGlass);
            Fill(p, cut.Key + "/water", BottleWater, box, C.StateLink2.Mix(C.ButtonBlue, 0.4f).WithAlpha(0.85f));
            Fill(p, cut.Key + "/shade", cut.Shade, box, C.ButtonBlue.WithAlpha(0.22f));

            float bodyTop = box.Top + (h * 0.48f);
            Box label = new Box(box.Left + line, box.Top + (h * 0.55f), box.Right - line, box.Top + (h * 0.77f));
            p.FillRect(label, C.CreamTop);
            p.Line(label.Left, label.Top, label.Right, label.Top, Math.Max(1f, line * 0.6f), DewEdge.WithAlpha(0.6f));
            p.Line(label.Left, label.Bottom, label.Right, label.Bottom, Math.Max(1f, line * 0.6f), DewEdge.WithAlpha(0.6f));
            Drop(p, label.CenterX, label.CenterY, label.Height * 0.72f, C.ButtonBlue, line * 0.5f);

            // The glass's shine down its left, on the neck and on the body above and below the label.
            p.FillRound(new Box(box.Left + (w * 0.16f), bodyTop + (h * 0.01f), box.Left + (w * 0.32f), label.Top - (h * 0.015f)), w * 0.08f, Rgba.White.WithAlpha(0.65f));
            p.FillRound(new Box(box.Left + (w * 0.16f), label.Bottom + (h * 0.015f), box.Left + (w * 0.3f), box.Bottom - (h * 0.05f)), w * 0.07f, Rgba.White.WithAlpha(0.45f));
            p.Line(box.CenterX - (neckW * 0.18f), box.Top + (h * 0.15f), box.CenterX - (neckW * 0.18f), box.Top + (h * 0.36f), Math.Max(1.5f, neckW * 0.18f), Rgba.White.WithAlpha(0.6f));

            // The cork in the neck, its lip ring under it.
            Box cork = new Box(box.CenterX - (neckW * 0.5f) - (line * 0.2f), box.Top, box.CenterX + (neckW * 0.5f) + (line * 0.2f), box.Top + (h * 0.1f));
            p.FillRoundGradient(cork, neckW * 0.2f, C.WoodMid, C.WoodGrain);
            p.StrokeRound(cork, neckW * 0.2f, line * 0.8f, C.WoodLine);
            p.Line(cork.Left + line, cork.Top + (cork.Height * 0.3f), cork.Right - line, cork.Top + (cork.Height * 0.3f), Math.Max(1f, line * 0.5f), C.WoodLight);
            p.Line(box.CenterX - (neckW * 0.55f), cork.Bottom + (line * 0.6f), box.CenterX + (neckW * 0.55f), cork.Bottom + (line * 0.6f), line * 1.1f, DewEdge);
        }

        /// <summary>A white porcelain cup (Bloom) on its narrow foot: a pink rim, a small pink flower, its handle at the side.</summary>
        private static void Cup(IPainter p, Box box, float cell, float line)
        {
            Cut cut = CutOf(PhysicsItemKind.Cup);
            float w = box.Width, h = box.Height;
            float hx = box.Right - (w * 0.1f), hy = box.Top + (h * 0.42f), hr = cell * 0.08f;
            p.StrokeCircle(hx, hy, hr, Math.Max(2f, cell * 0.05f), PorcelainEdge);
            p.StrokeCircle(hx, hy, hr, Math.Max(1f, cell * 0.026f), Porcelain);
            Body(p, cut, box, PorcelainEdge, Porcelain);
            Fill(p, cut.Key + "/shade", cut.Shade, box, PorcelainShade.WithAlpha(0.85f));

            p.Line(box.Left + (w * 0.07f), box.Top + (h * 0.12f), box.Right - (w * 0.07f), box.Top + (h * 0.12f), Math.Max(1.5f, h * 0.08f), C.LotusFill);
            p.Line(box.Left + (w * 0.08f), box.Top + (h * 0.04f), box.Right - (w * 0.08f), box.Top + (h * 0.04f), Math.Max(1f, h * 0.035f), Rgba.White);
            float fx = box.CenterX - (w * 0.04f), fy = box.Top + (h * 0.5f);
            Leaf(p, fx + (cell * 0.1f), fy + (cell * 0.025f), cell * 0.11f, cell * 0.05f, -20f);
            Flower(p, fx, fy, cell * 0.075f, C.LotusFill, line * 0.5f);
            p.FillRound(new Box(box.Left + (w * 0.14f), box.Top + (h * 0.25f), box.Left + (w * 0.22f), box.Bottom - (h * 0.25f)), w * 0.04f, Rgba.White.WithAlpha(0.8f));
            p.Line(box.CenterX - (w * 0.25f), box.Bottom - (h * 0.08f), box.CenterX + (w * 0.25f), box.Bottom - (h * 0.08f), Math.Max(1f, h * 0.05f), PorcelainShade.Darken(0.12f));
        }

        /// <summary>A white plate (Sprig) seen a little from above: its oval top with a green leaf rim round its white well, its shaded underside.</summary>
        private static void Plate(IPainter p, Box box, float line)
        {
            float w = box.Width, h = box.Height;
            p.FillRound(box, h / 2f, PorcelainEdge);
            p.FillRound(new Box(box.Left + (line * 0.8f), box.Top + (h * 0.4f), box.Right - (line * 0.8f), box.Bottom - (line * 0.8f)), h * 0.3f, PorcelainShade.Darken(0.06f));
            Box top = new Box(box.Left + (line * 0.8f), box.Top + (line * 0.8f), box.Right - (line * 0.8f), box.Bottom - (h * 0.3f));
            p.FillRound(top, top.Height / 2f, Porcelain);
            Box ring = new Box(top.Left + (w * 0.05f), top.Top + (top.Height * 0.2f), top.Right - (w * 0.05f), top.Bottom - (top.Height * 0.2f));
            p.StrokeRound(ring, ring.Height / 2f, Math.Max(1.2f, h * 0.12f), C.GardenLeaf3);
            p.FillRound(ring.Inset(w * 0.1f, ring.Height * 0.22f), ring.Height * 0.3f, Rgba.White);
            foreach ((float x, float turn) in new[] { (0.2f, -20f), (0.5f, 15f), (0.8f, -20f) })
            {
                Leaf(p, box.Left + (w * x), ring.Top, w * 0.09f, Math.Max(2.5f, h * 0.34f), turn);
            }
        }

        /// <summary>
        /// A small porcelain bud vase (Bloom) in a pale pink glaze, narrow at its foot and wide at its mouth, a pink lip, a white
        /// flower on it, and a white daisy rising from it (its head a little over the box).
        /// </summary>
        private static void Vase(IPainter p, Box box, float cell, float line)
        {
            Cut cut = CutOf(PhysicsItemKind.Vase);
            float w = box.Width, h = box.Height;
            float stemX = box.CenterX, headX = box.CenterX + (w * 0.06f), headY = box.Top - (cell * 0.05f);
            p.Line(stemX, box.Top + (h * 0.2f), headX, headY, Math.Max(2f, cell * 0.04f), C.GardenLeafLine);
            p.Line(stemX, box.Top + (h * 0.2f), headX, headY, Math.Max(1f, cell * 0.022f), C.GardenLeaf1);
            Leaf(p, stemX - (cell * 0.07f), box.Top, cell * 0.15f, cell * 0.065f, 32f);

            Body(p, cut, box, VaseEdge, VaseGlaze);
            Fill(p, cut.Key + "/shade", cut.Shade, box, VaseGlaze.Mix(C.LotusFill, 0.28f));
            p.FillRound(new Box(box.Left + (w * 0.1f), box.Top + (line * 0.3f), box.Right - (w * 0.1f), box.Top + (h * 0.07f)), h * 0.03f, C.LotusLine.Darken(0.2f));
            p.Line(box.Left + (w * 0.06f), box.Top + (h * 0.1f), box.Right - (w * 0.06f), box.Top + (h * 0.1f), Math.Max(2f, h * 0.06f), C.LotusFill);
            p.Line(box.CenterX - (w * 0.26f), box.Bottom - (h * 0.1f), box.CenterX + (w * 0.26f), box.Bottom - (h * 0.1f), Math.Max(1.5f, h * 0.04f), C.LotusFill);
            Flower(p, box.CenterX + (w * 0.02f), box.Top + (h * 0.5f), cell * 0.08f, Rgba.White, line * 0.5f);
            p.FillRound(new Box(box.Left + (w * 0.2f), box.Top + (h * 0.2f), box.Left + (w * 0.3f), box.Bottom - (h * 0.22f)), w * 0.05f, Rgba.White.WithAlpha(0.75f));
            Daisy(p, headX, headY, cell * 0.12f, line);
        }

        /// <summary>A red apple (Sprig): lit from the upper left whichever way it rolls, a dimple on top, its stalk and a green leaf.</summary>
        private static void Apple(IPainter p, Box box, float line, float turn)
        {
            float cx = box.CenterX, r = box.Width / 2f;
            float cy = box.CenterY + (r * 0.05f), body = r * 0.95f;
            Rgba red = C.BadgeHard;
            p.FillCircle(cx, cy, body, red.Darken(0.3f));
            p.FillCircle(cx, cy, body - line, red);
            p.PushClipRound(Box.FromCenter(cx, cy, (body - line) * 2f, (body - line) * 2f), body - line);
            p.PushRotate(-turn, cx, cy);
            p.FillCircle(cx + (body * 0.25f), cy + (body * 0.3f), body, red.Darken(0.12f));
            p.PopTransform();
            p.PopClip();
            p.FillRound(Box.FromCenter(cx, box.Top + (r * 0.2f), r * 0.44f, r * 0.16f), r * 0.08f, red.Darken(0.3f));
            p.Line(cx, box.Top + (r * 0.24f), cx + (r * 0.1f), box.Top - (r * 0.02f), Math.Max(1.5f, r * 0.11f), C.WoodDark);
            Leaf(p, cx + (r * 0.32f), box.Top + (r * 0.08f), r * 0.52f, r * 0.24f, -28f);
            Gloss(p, cx, cy, body, turn);
        }

        // ---- What cracks: clay, wood ----

        /// <summary>A terracotta flower pot (Sprig) with a green sprout in its soil: a zig-zag crack once it is cracked.</summary>
        private static void Pot(IPainter p, Box box, float cell, float line, bool cracked)
        {
            Cut cut = CutOf(PhysicsItemKind.Pot);
            float w = box.Width, h = box.Height;
            Rgba clay = Clay;
            Body(p, cut, box, clay.Darken(0.32f), clay);
            Fill(p, cut.Key + "/shade", cut.Shade, box, clay.Darken(0.1f));
            Box rim = new Box(box.Left + line, box.Top + line, box.Right - line, box.Top + (h * PotRim) - (line * 0.2f));
            p.FillRoundGradient(rim, h * 0.04f, clay.Lighten(0.16f), clay.Lighten(0.02f));
            p.Line(rim.Left + line, rim.Bottom, rim.Right - line, rim.Bottom, Math.Max(1.5f, h * 0.03f), clay.Darken(0.32f));
            p.FillRound(new Box(box.Left + (w * 0.1f), box.Top + (line * 0.6f), box.Right - (w * 0.1f), box.Top + (h * 0.07f)), h * 0.03f, C.WoodDark.Darken(0.3f));
            p.FillRound(new Box(box.Left + (w * 0.18f), rim.Bottom + (h * 0.06f), box.Left + (w * 0.27f), box.Bottom - (h * 0.14f)), w * 0.045f, Rgba.White.WithAlpha(0.22f));

            // The sprout: a stalk out of the soil and two leaves over the rim.
            float sx = box.CenterX, top = box.Top - (cell * 0.1f);
            p.Line(sx, box.Top + (h * 0.05f), sx, top, Math.Max(2f, cell * 0.04f), C.GardenLeafLine);
            p.Line(sx, box.Top + (h * 0.05f), sx, top, Math.Max(1f, cell * 0.022f), C.GardenLeaf2);
            Leaf(p, sx - (cell * 0.09f), top + (cell * 0.0f), cell * 0.18f, cell * 0.085f, 28f);
            Leaf(p, sx + (cell * 0.09f), top - (cell * 0.02f), cell * 0.18f, cell * 0.085f, -28f);

            if (cracked)
            {
                Crack(p, new Box(box.Left + (w * 0.18f), rim.Bottom - (h * 0.06f), box.Right - (w * 0.22f), box.Bottom - (h * 0.04f)), clay.Darken(0.5f), clay.Lighten(0.25f), false);
            }
        }

        /// <summary>A round honey pot (Bloom) of amber clay: honey dripping from its mouth, a wooden dipper in it, a zig-zag crack once cracked.</summary>
        private static void HoneyPot(IPainter p, Box box, float line, float turn, bool cracked)
        {
            float cx = box.CenterX, cy = box.CenterY, r = box.Width / 2f;
            Rgba amber = Amber;

            // The dipper's handle out of the mouth, behind the pot.
            float dx0 = cx + (r * 0.05f), dy0 = cy - (r * 0.7f), dx1 = cx + (r * 0.6f), dy1 = cy - (r * 1.12f);
            p.Line(dx0, dy0, dx1, dy1, Math.Max(2.5f, r * 0.16f), C.WoodLine);
            p.Line(dx0, dy0, dx1, dy1, Math.Max(1.5f, r * 0.1f), C.WoodMid);
            p.FillCircle(dx1, dy1, Math.Max(1.5f, r * 0.1f), C.WoodLine);
            p.FillCircle(dx1, dy1, Math.Max(1f, r * 0.065f), C.WoodMid);

            p.FillCircle(cx, cy, r, amber.Darken(0.36f));
            float inner = r - (line * 1.2f);
            p.FillCircle(cx, cy, inner, amber);
            Box ball = Box.FromCenter(cx, cy, inner * 2f, inner * 2f);
            p.PushClipRound(ball, inner);
            p.PushRotate(-turn, cx, cy);
            p.FillCircle(cx + (r * 0.28f), cy + (r * 0.32f), r, amber.Darken(0.1f));
            p.PopTransform();
            p.PopClip();

            // Honey over its shoulders, running down in drips of different lengths, each ending in a round drop.
            float hy = cy - (r * 0.42f), dw = r * 0.09f;
            var drips = new[] { (-0.5f, 0.12f), (-0.2f, 0.42f), (0.14f, 0.24f), (0.44f, 0.1f) };
            for (int pass = 0; pass < 2; pass++)
            {
                float grow = pass == 0 ? line * 0.8f : 0f;
                Rgba color = pass == 0 ? HoneyEdge : Honey;
                p.PushClipRound(ball, inner);
                p.FillRect(new Box(cx - r, cy - r, cx + r, hy + grow), color);
                p.PopClip();
                foreach ((float x, float length) in drips)
                {
                    float dx = cx + (x * r);
                    p.FillRound(new Box(dx - dw - grow, hy - (r * 0.1f), dx + dw + grow, hy + (length * r)), dw + grow, color);
                    p.FillCircle(dx, hy + (length * r), (dw * 1.3f) + grow, color);
                }
            }

            p.FillCircle(cx - (r * 0.2f) - (dw * 0.4f), hy + (r * 0.36f), dw * 0.45f, Rgba.White.WithAlpha(0.8f));
            p.Line(cx - (r * 0.5f), cy - (r * 0.62f), cx + (r * 0.1f), cy - (r * 0.7f), Math.Max(1f, line * 0.7f), Rgba.White.WithAlpha(0.55f));

            // The mouth's rim on top, honey in it.
            Box neck = Box.FromCenter(cx, cy - (r * 0.8f), r * 0.92f, r * 0.26f);
            p.FillRoundGradient(neck, r * 0.12f, amber.Lighten(0.15f), amber.Darken(0.05f));
            p.StrokeRound(neck, r * 0.12f, line * 0.8f, amber.Darken(0.36f));
            p.FillRound(new Box(neck.Left + (r * 0.12f), neck.Top + (r * 0.04f), neck.Right - (r * 0.12f), neck.Top + (r * 0.12f)), r * 0.04f, HoneyEdge);

            if (cracked)
            {
                Crack(p, new Box(cx - (r * 0.75f), cy - (r * 0.05f), cx + (r * 0.05f), cy + (r * 0.85f)), amber.Darken(0.5f), amber.Lighten(0.25f), true);
            }

            Gloss(p, cx, cy, inner, turn);
        }

        /// <summary>
        /// An apple crate (Twig): two posts, three slats with dark gaps, two apples' tops showing over its back; once cracked
        /// its middle slat is gone (broken stubs at the posts, the apples inside showing).
        /// </summary>
        private static void Crate(IPainter p, Box box, float cell, float line, bool cracked)
        {
            float w = box.Width, h = box.Height;
            float post = w * 0.13f;
            Box inside = new Box(box.Left + (post * 0.5f), box.Top + (h * 0.03f), box.Right - (post * 0.5f), box.Bottom - (h * 0.04f));
            p.FillRound(inside, w * 0.03f, C.WoodDark.Darken(0.2f));

            // The apples inside: two tops over the back, two more behind the middle slat.
            AppleTop(p, box.Left + (w * 0.66f), box.Top + (h * 0.1f), cell * 0.15f, line);
            AppleTop(p, box.Left + (w * 0.36f), box.Top + (h * 0.08f), cell * 0.16f, line);
            AppleTop(p, box.Left + (w * 0.34f), box.Top + (h * 0.56f), cell * 0.16f, line);
            AppleTop(p, box.Left + (w * 0.64f), box.Top + (h * 0.58f), cell * 0.15f, line);

            float slatH = h * 0.24f;
            float[] tops = { 0.18f, 0.45f, 0.72f };
            for (int i = 0; i < tops.Length; i++)
            {
                Box slat = new Box(box.Left, box.Top + (h * tops[i]), box.Right, box.Top + (h * tops[i]) + slatH);
                if (cracked && i == 1)
                {
                    // Knocked out: only splintered stubs stay on the posts.
                    foreach (float side in new[] { -1f, 1f })
                    {
                        float edge = side < 0f ? box.Left + post : box.Right - post;
                        float reach = w * (side < 0f ? 0.12f : 0.08f);
                        Box stub = side < 0f ? new Box(edge - line, slat.Top, edge + reach, slat.Bottom) : new Box(edge - reach, slat.Top, edge + line, slat.Bottom);
                        p.FillRect(stub, C.WoodMid.Mix(C.WoodEdge, 0.2f));
                        float tip = side < 0f ? stub.Right : stub.Left;
                        Split(p, tip, slat.Top, tip - (side * w * 0.03f), slat.Bottom, w * 0.025f, Math.Max(1.5f, line * 0.9f));
                    }

                    continue;
                }

                p.FillRoundGradient(slat, slatH * 0.12f, C.WoodMid.Lighten(0.1f), C.WoodMid.Mix(C.WoodEdge, 0.35f));
                p.Line(slat.Left, slat.Bottom - (line * 0.4f), slat.Right, slat.Bottom - (line * 0.4f), Math.Max(1.5f, line * 0.9f), C.WoodEdge.Darken(0.1f));
                p.Line(slat.Left + (w * 0.2f), slat.CenterY, slat.Left + (w * 0.42f), slat.CenterY, Math.Max(1f, line * 0.5f), C.WoodGrain);
                p.Line(slat.Left + (w * 0.55f), slat.CenterY + (slatH * 0.15f), slat.Left + (w * 0.8f), slat.CenterY + (slatH * 0.15f), Math.Max(1f, line * 0.5f), C.WoodGrain);
            }

            foreach (float x in new[] { box.Left, box.Right - post })
            {
                Box side = new Box(x, box.Top, x + post, box.Bottom);
                p.FillRoundGradient(side, post * 0.25f, C.WoodMid.Mix(C.WoodEdge, 0.2f), C.WoodEdge);
                p.Line(side.Left + (post * 0.3f), side.Top + (h * 0.05f), side.Left + (post * 0.3f), side.Bottom - (h * 0.05f), Math.Max(1f, post * 0.12f), C.WoodLight.WithAlpha(0.6f));
                for (int i = 0; i < tops.Length; i++)
                {
                    if (!(cracked && i == 1))
                    {
                        p.FillCircle(side.CenterX, box.Top + (h * tops[i]) + (slatH / 2f), Math.Max(1.2f, w * 0.02f), C.WoodDarkLine);
                    }
                }
            }

            p.StrokeRound(box, w * 0.04f, line, C.WoodDark);
        }

        /// <summary>A long wooden board (Twig): lit from above, grain along it, a nail near each end; a crack across its middle once cracked.</summary>
        private static void Plank(IPainter p, Box box, float cell, float line, bool cracked)
        {
            float h = box.Height;
            float r = h * 0.3f;
            p.FillRoundGradient(box, r, C.WoodLight, C.WoodMid);
            p.Line(box.Left + r, box.Bottom - (h * 0.12f), box.Right - r, box.Bottom - (h * 0.12f), Math.Max(1.2f, h * 0.16f), C.WoodEdge);
            p.StrokeRound(box, r, line * 0.7f, C.WoodDark.WithAlpha(0.75f));
            float grain = Math.Max(1f, h * 0.07f);
            int k = 0;
            for (float x = box.Left + (cell * 0.22f); x < box.Right - (cell * 0.35f); x += cell * 0.62f, k++)
            {
                float y = box.Top + (h * (k % 2 == 0 ? 0.38f : 0.58f));
                p.Line(x, y, Math.Min(box.Right - (cell * 0.2f), x + (cell * 0.36f)), y, grain, C.WoodGrain.WithAlpha(0.8f));
            }

            float nail = Math.Max(1.5f, h * 0.14f);
            foreach (float x in new[] { box.Left + Math.Min(cell * 0.11f, box.Width * 0.1f), box.Right - Math.Min(cell * 0.11f, box.Width * 0.1f) })
            {
                p.FillCircle(x, box.CenterY - (h * 0.04f), nail, C.WoodDarkLine);
                p.FillCircle(x - (nail * 0.3f), box.CenterY - (h * 0.04f) - (nail * 0.3f), nail * 0.35f, C.MedalSilver);
            }

            if (cracked)
            {
                Split(p, box.CenterX - (cell * 0.03f), box.Top + (line * 0.3f), box.CenterX + (cell * 0.04f), box.Bottom - (line * 0.3f), cell * 0.04f, Math.Max(1.5f, h * 0.13f));
            }
        }

        /// <summary>
        /// A wooden birdhouse (Twig): its body under the wider pitched roof of its collider, a round hole with a perch and,
        /// while it is whole, a little blue bird peeking out; once cracked the bird is gone and its roof is cracked.
        /// </summary>
        private static void Birdhouse(IPainter p, PhysicsItemSpec spec, Box box, float cell, float line, bool cracked)
        {
            Cut cut = CutOf(PhysicsItemKind.Birdhouse);
            float w = box.Width, h = box.Height;
            float bodyW = spec.Detail * cell, roofH = h * PhysicsItems.RoofShare;
            Box body = new Box(box.CenterX - (bodyW / 2f), box.Top + roofH - line, box.CenterX + (bodyW / 2f), box.Bottom);
            p.FillRound(body, cell * 0.03f, C.WoodDark);
            Box face = body.Inset(line);
            p.FillRoundGradient(face, cell * 0.02f, C.WoodMid.Lighten(0.06f), C.WoodMid.Mix(C.WoodEdge, 0.4f));
            p.FillRect(new Box(face.Right - (face.Width * 0.22f), face.Top, face.Right, face.Bottom), C.WoodEdge.WithAlpha(0.35f));
            for (int i = 1; i < 3; i++)
            {
                float x = face.Left + (face.Width * i / 3f);
                p.Line(x, face.Top + (h * 0.04f), x, face.Bottom - (line * 0.5f), Math.Max(1f, line * 0.6f), C.WoodLine.WithAlpha(0.45f));
            }

            float holeX = box.CenterX, holeY = box.Top + (h * 0.63f), holeR = cell * 0.115f;
            p.FillCircle(holeX, holeY, holeR + (line * 0.9f), C.WoodEdge.Darken(0.1f));
            p.FillCircle(holeX, holeY, holeR, C.InkBrown);
            if (!cracked)
            {
                Bird(p, holeX, holeY, holeR, cell, line);
            }

            float perchY = holeY + holeR + (cell * 0.075f);
            p.Line(holeX - (cell * 0.02f), perchY, holeX + (cell * 0.13f), perchY, Math.Max(2f, cell * 0.035f), C.WoodDark);

            // The roof over its eaves, its shingles and the ridge catching the light.
            Fill(p, cut.Key + "/roof", cut.Parts[1], box, C.WoodDarkLine);
            Fill(p, cut.Key + "/roof_face", RoofFace, box, RoofWood);
            for (int i = 1; i <= 2; i++)
            {
                float y = box.Top + (roofH * (0.33f + (0.3f * i)));
                float half = (w / 2f) * ((y - box.Top) / roofH) * 0.8f;
                p.Line(box.CenterX - half, y, box.CenterX + half, y, Math.Max(1f, line * 0.6f), RoofWood.Darken(0.25f));
            }

            p.Line(box.CenterX - (line * 0.5f), box.Top + (line * 2f), box.Left + (w * 0.12f), box.Top + roofH - (line * 1.5f), Math.Max(1.5f, line * 0.9f), RoofWood.Lighten(0.3f));
            if (cracked)
            {
                Crack(p, new Box(box.CenterX - (w * 0.05f), box.Top + (roofH * 0.05f), box.CenterX + (w * 0.32f), box.Top + (roofH * 1.15f)), C.WoodDarkLine.Darken(0.3f), RoofWood.Lighten(0.35f), true);
            }
        }

        /// <summary>
        /// A small keg of acorns (Twig) seen end on: its staves in a rope hoop (rope, never metal: metal never breaks), the lid's
        /// boards and an acorn burnt into it; once cracked the hoop has sprung, its ends curling loose, and acorns spill out.
        /// </summary>
        private static void Keg(IPainter p, Box box, float line, float turn, bool cracked)
        {
            float cx = box.CenterX, cy = box.CenterY, r = box.Width / 2f;
            const float GapFrom = 15f, GapTo = 70f;
            Rgba stave = C.WoodEdge.Mix(C.WoodDarkTop, 0.55f);
            p.FillCircle(cx, cy, r, C.WoodDarkLine);
            p.FillCircle(cx, cy, r - line, stave);
            for (int i = 0; i < 14; i++)
            {
                double a = (i * Math.PI * 2.0 / 14.0) + 0.1;
                p.Line(cx + (float)(Math.Cos(a) * r * 0.72f), cy + (float)(Math.Sin(a) * r * 0.72f), cx + (float)(Math.Cos(a) * (r - line)), cy + (float)(Math.Sin(a) * (r - line)), Math.Max(1f, r * 0.03f), C.WoodLine.WithAlpha(0.7f));
            }

            float lid = r * 0.7f;
            p.FillCircle(cx, cy, lid + (line * 0.7f), C.WoodDark);
            p.FillCircle(cx, cy, lid, C.WoodMid.Mix(C.WoodEdge, 0.3f));
            for (int i = -2; i <= 2; i++)
            {
                float x = cx + (i * lid * 0.4f);
                float half = (float)Math.Sqrt(Math.Max(0f, (lid * lid) - ((x - cx) * (x - cx))));
                if (half > line && i != 0)
                {
                    p.Line(x, cy - half + line, x, cy + half - line, Math.Max(1f, r * 0.03f), C.WoodLine.WithAlpha(0.6f));
                }
            }

            AcornMark(p, cx, cy, lid * 1.05f, C.WoodDark);

            // The rope hoop round the staves: twists all the way round, or sprung open over the gap with its ends loose.
            float ropeR = r * 0.86f, thick = Math.Max(2f, r * 0.13f);
            const int Twists = 24;
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < Twists; i++)
                {
                    float deg = (i + 0.5f) * 360f / Twists;
                    if (cracked && deg > GapFrom && deg < GapTo)
                    {
                        continue;
                    }

                    double a = deg * Math.PI / 180.0;
                    double twist = a + (Math.PI / 2.0) + 0.7;
                    float len = (float)(Math.PI * 2.0 * ropeR / Twists) * 0.62f;
                    float mx = cx + (float)(Math.Cos(a) * ropeR), my = cy + (float)(Math.Sin(a) * ropeR);
                    float ux = (float)Math.Cos(twist) * len, uy = (float)Math.Sin(twist) * len;
                    if (pass == 0)
                    {
                        p.Line(mx - ux, my - uy, mx + ux, my + uy, thick + line, C.WoodEdge.Darken(0.25f));
                    }
                    else
                    {
                        p.Line(mx - ux, my - uy, mx + ux, my + uy, thick, i % 2 == 0 ? Rope : Rope.Darken(0.08f));
                    }
                }
            }

            if (cracked)
            {
                // A split stave over the gap, the rope's two loose ends curling out, acorns spilling through.
                double mid = (GapFrom + GapTo) / 2.0 * Math.PI / 180.0;
                p.Line(cx + (float)(Math.Cos(mid) * lid), cy + (float)(Math.Sin(mid) * lid), cx + (float)(Math.Cos(mid) * r), cy + (float)(Math.Sin(mid) * r), Math.Max(2f, r * 0.08f), C.InkBrown);
                foreach ((float deg, float bend) in new[] { (GapFrom + 2f, 1f), (GapTo - 2f, -1f) })
                {
                    double a = deg * Math.PI / 180.0;
                    float x0 = cx + (float)(Math.Cos(a) * ropeR), y0 = cy + (float)(Math.Sin(a) * ropeR);
                    double out1 = a + (bend * 0.35);
                    float x1 = cx + (float)(Math.Cos(out1) * r * 1.12f), y1 = cy + (float)(Math.Sin(out1) * r * 1.12f);
                    double out2 = a + (bend * 0.62);
                    float x2 = cx + (float)(Math.Cos(out2) * r * 1.2f), y2 = cy + (float)(Math.Sin(out2) * r * 1.2f);
                    foreach ((Rgba color, float width) in new[] { (C.WoodEdge.Darken(0.25f), thick + line), (Rope, thick) })
                    {
                        p.Line(x0, y0, x1, y1, width, color);
                        p.Line(x1, y1, x2, y2, width * 0.85f, color);
                    }
                }

                float acorn = r * 0.3f;
                foreach ((float deg, float reach) in new[] { (34f, 1.0f), (52f, 1.18f), (44f, 0.82f) })
                {
                    double a = deg * Math.PI / 180.0;
                    float ax = cx + (float)(Math.Cos(a) * r * reach), ay = cy + (float)(Math.Sin(a) * r * reach);
                    p.PushRotate(deg * 2f, ax, ay);
                    SlingshotScreen.Acorn(p, Box.FromCenter(ax, ay, acorn, acorn));
                    p.PopTransform();
                }
            }

            Gloss(p, cx, cy, r - line, turn);
        }

        // ---- What never breaks: tin, rubber, wool ----

        /// <summary>A tin can of peas: grey metal with ribs and rims, a green label with peas on a cream oval; dents for each time the acorn struck it.</summary>
        private static void Can(IPainter p, Box box, float cell, float line, int struck)
        {
            float w = box.Width, h = box.Height;
            float r = cell * 0.07f;
            p.FillRound(box, r, TinDark.Darken(0.18f));
            Box metal = box.Inset(line * 0.9f);
            p.FillRoundGradient(metal, Math.Max(1f, r - line), Tin.Lighten(0.2f), Tin.Darken(0.04f));
            float rib = Math.Max(1f, h * 0.022f);
            foreach (float f in new[] { 0.15f, 0.22f, 0.84f, 0.9f })
            {
                p.Line(metal.Left + (w * 0.04f), box.Top + (h * f), metal.Right - (w * 0.04f), box.Top + (h * f), rib, TinDark.WithAlpha(0.65f));
            }

            Box label = new Box(metal.Left, box.Top + (h * 0.29f), metal.Right, box.Bottom - (h * 0.23f));
            p.FillRect(label, C.GardenLeaf3);
            p.Line(label.Left, label.Top, label.Right, label.Top, Math.Max(1f, line * 0.6f), C.GardenLeafLine);
            p.Line(label.Left, label.Bottom, label.Right, label.Bottom, Math.Max(1f, line * 0.6f), C.GardenLeafLine);
            Box oval = Box.FromCenter(label.CenterX, label.CenterY, w * 0.66f, label.Height * 0.64f);
            p.FillRound(oval, oval.Height / 2f, C.CreamTop);
            float pea = oval.Height * 0.21f;
            for (int i = -1; i <= 1; i++)
            {
                float px = oval.CenterX + (i * pea * 2.05f), py = oval.CenterY + (i == 0 ? -pea * 0.1f : pea * 0.12f);
                p.FillCircle(px, py, pea + (line * 0.4f), C.GardenLeafLine);
                p.FillCircle(px, py, pea, C.GardenLeaf2);
                p.FillCircle(px - (pea * 0.3f), py - (pea * 0.32f), pea * 0.32f, Rgba.White.WithAlpha(0.7f));
            }

            p.FillRect(new Box(metal.Left + (w * 0.1f), box.Top + (h * 0.05f), metal.Left + (w * 0.2f), box.Bottom - (h * 0.05f)), Rgba.White.WithAlpha(0.3f));
            p.FillRect(new Box(metal.Right - (w * 0.16f), box.Top + (h * 0.05f), metal.Right - (w * 0.03f), box.Bottom - (h * 0.05f)), TinDark.WithAlpha(0.22f));
            Box rim = new Box(box.Left, box.Top, box.Right, box.Top + (h * 0.09f));
            p.FillRound(rim, rim.Height / 2f, Tin.Lighten(0.35f));
            p.StrokeRound(rim, rim.Height / 2f, line * 0.7f, TinDark);
            Box bottom = new Box(box.Left, box.Bottom - (h * 0.07f), box.Right, box.Bottom);
            p.FillRound(bottom, bottom.Height / 2f, Tin.Darken(0.1f));
            p.StrokeRound(bottom, bottom.Height / 2f, line * 0.6f, TinDark);
            Dents(p, box, cell, struck, false);
        }

        /// <summary>
        /// A blue tin watering can (Drop): its body at the left with a handle arcing over it (drawn, not felt), the spout of its
        /// collider rising to the top right with its rose, a white drop on its side; dents for each time the acorn struck it.
        /// </summary>
        private static void WateringCan(IPainter p, PhysicsItemSpec spec, Box box, float cell, float line, int struck)
        {
            Cut cut = CutOf(PhysicsItemKind.WateringCan);
            float h = box.Height;
            float bodyW = spec.Detail * cell, bodyH = h * PhysicsItems.SpoutBodyShare;
            Box body = new Box(box.Left, box.Bottom - bodyH, box.Left + bodyW, box.Bottom);
            Rgba edge = CanBlue.Darken(0.38f);

            // The handle, an arc over the body's top.
            Box handle = new Box(body.Left + (bodyW * 0.05f), body.Top - (cell * 0.145f), body.Left + (bodyW * 0.66f), body.Top + (cell * 0.16f));
            p.PushClip(new Box(box.Left - cell, box.Top - cell, box.Right, body.Top + (line * 1.5f)));
            p.StrokeRound(handle, handle.Height / 2f, Math.Max(3f, cell * 0.07f), edge);
            p.StrokeRound(handle, handle.Height / 2f, Math.Max(1.5f, cell * 0.036f), CanBlue.Lighten(0.12f));
            p.PopClip();

            Body(p, cut, box, edge, CanBlue);
            Fill(p, cut.Key + "/shade", cut.Shade, box, CanBlue.Darken(0.14f));
            Box band = new Box(body.Left + line, body.Top + (line * 0.6f), body.Right - line, body.Top + (bodyH * 0.14f));
            p.FillRound(band, band.Height * 0.4f, CanBlue.Lighten(0.28f));
            p.Line(body.Left + line, body.Bottom - (bodyH * 0.1f), body.Right - line, body.Bottom - (bodyH * 0.1f), Math.Max(1.5f, bodyH * 0.05f), edge.WithAlpha(0.6f));
            Drop(p, body.CenterX - (bodyW * 0.02f), body.CenterY + (bodyH * 0.08f), bodyH * 0.36f, Rgba.White.WithAlpha(0.92f), line * 0.4f);
            Box filler = new Box(body.Right - (bodyW * 0.36f), body.Top - (cell * 0.025f), body.Right - (bodyW * 0.06f), body.Top + (cell * 0.05f));
            p.FillRound(filler, filler.Height / 2f, edge);
            p.FillRound(filler.Inset(line * 0.7f), filler.Height * 0.4f, CanBlue.Darken(0.55f));
            p.FillRound(new Box(body.Left + (bodyW * 0.1f), body.Top + (bodyH * 0.22f), body.Left + (bodyW * 0.2f), body.Bottom - (bodyH * 0.2f)), bodyW * 0.05f, Rgba.White.WithAlpha(0.45f));

            // The rose at the spout's tip, across the spout.
            float tx = box.CenterX + (cell * 0.445f), ty = box.CenterY - (cell * 0.28f);
            p.PushRotate(-47f, tx, ty);
            Box rose = Box.FromCenter(tx, ty, cell * 0.075f, cell * 0.21f);
            p.FillRound(rose, cell * 0.03f, edge);
            p.FillRound(rose.Inset(line * 0.8f), cell * 0.02f, CanBlue.Lighten(0.2f));
            p.PopTransform();
            Dents(p, body, cell, struck, true);
        }

        /// <summary>A bright rubber ball (Drop), blue and yellow with a white seam, lit from the upper left as it rolls; nothing ever shows on it.</summary>
        private static void Ball(IPainter p, Box box, float line, float turn)
        {
            float cx = box.CenterX, cy = box.CenterY, r = box.Width / 2f;
            Rgba blue = C.ButtonBlue;
            p.FillCircle(cx, cy, r, blue.Darken(0.38f));
            float inner = r - line;
            p.FillCircle(cx, cy, inner, blue);
            p.PushClipRound(Box.FromCenter(cx, cy, inner * 2f, inner * 2f), inner);
            p.PushRotate(-30f, cx, cy);
            p.FillRect(new Box(cx - r, cy + (r * 0.06f), cx + r, cy + r), C.MedalGold);
            p.Line(cx - r, cy + (r * 0.06f), cx + r, cy + (r * 0.06f), Math.Max(2f, r * 0.17f), Rgba.White);
            p.PopTransform();
            p.PushRotate(-turn, cx, cy);
            p.StrokeCircle(cx + (r * 0.1f), cy + (r * 0.12f), r * 0.98f, Math.Max(2f, r * 0.22f), blue.Darken(0.4f).WithAlpha(0.22f));
            p.PopTransform();
            p.PopClip();
            Gloss(p, cx, cy, inner, turn);
        }

        /// <summary>A pink ball of yarn (Bloom): strands wound three ways round it and a loose end curling out.</summary>
        private static void Yarn(IPainter p, Box box, float line, float turn)
        {
            float cx = box.CenterX, cy = box.CenterY, r = box.Width / 2f;
            Rgba yarn = YarnPink, strand = C.LotusLine;

            // The loose end, under the ball where it leaves it.
            var tail = new[] { (0.5f, 0.66f), (0.86f, 0.9f), (1.12f, 0.86f), (1.22f, 0.64f), (1.1f, 0.48f), (0.96f, 0.56f), (1.0f, 0.7f) };
            float thread = Math.Max(1.5f, r * 0.09f);
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 1; i < tail.Length; i++)
                {
                    p.Line(cx + (tail[i - 1].Item1 * r), cy + (tail[i - 1].Item2 * r), cx + (tail[i].Item1 * r), cy + (tail[i].Item2 * r), pass == 0 ? thread + line : thread, pass == 0 ? strand : yarn);
                }
            }

            p.FillCircle(cx, cy, r, strand);
            float inner = r - line;
            p.FillCircle(cx, cy, inner, yarn);
            p.PushClipRound(Box.FromCenter(cx, cy, inner * 2f, inner * 2f), inner);
            float width = Math.Max(1f, r * 0.07f);
            for (int k = 0; k < 5; k++)
            {
                p.StrokeCircle(cx + (r * 1.3f), cy - (r * 1.2f), r * (0.95f + (k * 0.24f)), width, strand.WithAlpha(0.6f));
            }

            for (int k = 0; k < 4; k++)
            {
                p.StrokeCircle(cx - (r * 1.5f), cy - (r * 0.25f), r * (1.05f + (k * 0.26f)), width, strand.WithAlpha(0.5f));
                p.StrokeCircle(cx - (r * 1.5f) + width, cy - (r * 0.25f), r * (1.05f + (k * 0.26f)), width * 0.6f, Rgba.White.WithAlpha(0.35f));
            }

            for (int k = 0; k < 3; k++)
            {
                p.StrokeCircle(cx + (r * 0.3f), cy + (r * 1.7f), r * (1.05f + (k * 0.22f)), width, strand.WithAlpha(0.45f));
            }

            p.PushRotate(-turn, cx, cy);
            p.StrokeCircle(cx + (r * 0.1f), cy + (r * 0.12f), r * 0.98f, Math.Max(2f, r * 0.22f), strand.WithAlpha(0.2f));
            p.PopTransform();
            p.PopClip();
            Gloss(p, cx, cy, inner * 0.9f, turn);
        }

        /// <summary>
        /// A yellow rubber boot (Drop): its shaft at the back (left) over the sole running forward to its round toe, its opening
        /// and cuff at the top, a blue drop on its side, a dark sole; nothing ever shows on it.
        /// </summary>
        private static void Boot(IPainter p, PhysicsItemSpec spec, Box box, float cell, float line)
        {
            Cut cut = CutOf(PhysicsItemKind.Boot);
            float w = box.Width, h = box.Height;
            float shaftW = spec.Detail * cell, soleH = h * PhysicsItems.SoleShare;
            Body(p, cut, box, BootEdge, BootYellow);
            Fill(p, cut.Key + "/shade", cut.Shade, box, BootYellow.Darken(0.1f));
            Fill(p, cut.Key + "/sole", BootSole, box, C.WoodDark);
            Box cuff = new Box(box.Left + line, box.Top + line, box.Left + shaftW - line, box.Top + (h * 0.17f));
            p.FillRound(cuff, h * 0.04f, BootYellow.Darken(0.12f));
            p.FillRound(new Box(cuff.Left + (shaftW * 0.1f), cuff.Top + (line * 0.3f), cuff.Right - (shaftW * 0.1f), cuff.Top + (h * 0.06f)), h * 0.03f, BootEdge.Darken(0.25f));
            p.Line(cuff.Left + line, cuff.Bottom, cuff.Right - line, cuff.Bottom, Math.Max(1f, line * 0.8f), BootEdge.WithAlpha(0.55f));
            p.FillRound(new Box(box.Left + (shaftW * 0.14f), cuff.Bottom + (h * 0.05f), box.Left + (shaftW * 0.28f), box.Bottom - (soleH * 1.1f)), shaftW * 0.07f, Rgba.White.WithAlpha(0.5f));
            Drop(p, box.Left + (shaftW * 0.6f), box.Top + (h * 0.46f), cell * 0.15f, C.ButtonBlue, line * 0.5f);
            p.FillRound(new Box(box.Right - (w * 0.3f), box.Bottom - (soleH * 0.86f), box.Right - (w * 0.12f), box.Bottom - (soleH * 0.64f)), soleH * 0.11f, Rgba.White.WithAlpha(0.55f));
        }

        // ---- Mossy stone ----

        /// <summary>
        /// The scaffolding: a block of the garden wall's warm sandstone (the pedestal's stone), lit from above, its joints every
        /// cell along a slab and across a post, moss over its top; nothing breaks it.
        /// </summary>
        private static void Masonry(IPainter p, PhysicsItemSpec spec, Box box, float cell, float line)
        {
            float w = box.Width, h = box.Height;
            float r = Math.Min(spec.Detail * cell * 1.6f, Math.Min(w, h) * 0.3f);
            p.FillRoundGradient(box, r, C.StoneTop, C.StoneFace);
            p.FillRound(new Box(box.Left, box.Bottom - Math.Min(h * 0.24f, cell * 0.12f), box.Right, box.Bottom), r * 0.8f, C.StoneLip);
            float joint = Math.Max(1f, line * 0.8f);
            if (w > h)
            {
                for (float x = box.Left + cell; x < box.Right - (cell * 0.4f); x += cell)
                {
                    p.Line(x, box.Top + (h * 0.18f), x, box.Bottom - (h * 0.12f), joint, C.StoneLine.WithAlpha(0.45f));
                }
            }
            else
            {
                for (float y = box.Top + (w * 1.1f); y < box.Bottom - (w * 0.5f); y += w * 1.1f)
                {
                    p.Line(box.Left + (w * 0.12f), y, box.Right - (w * 0.12f), y, joint, C.StoneLine.WithAlpha(0.45f));
                }
            }

            p.StrokeRound(box, r, line * 1.2f, C.StoneLine);
            p.Line(box.Left + r, box.Top + Math.Max(1.5f, line), box.Right - r, box.Top + Math.Max(1.5f, line), Math.Max(1.5f, line), Rgba.White.WithAlpha(0.55f));

            // Moss along the top: a few soft tufts, the same on every block of a size.
            float tuft = Math.Min(cell * 0.16f, Math.Min(w, h) * 0.3f);
            int tufts = Math.Max(1, (int)(w / (cell * 0.45f)));
            for (int i = 0; i < tufts; i++)
            {
                if ((i * 7) % 3 == 2)
                {
                    continue;
                }

                float x = box.Left + (w * (i + 0.5f) / tufts);
                p.FillRound(Box.FromCenter(x, box.Top + (tuft * 0.25f), tuft * 2.2f, tuft * 0.9f), tuft * 0.45f, C.StoneMoss);
                p.FillCircle(x - (tuft * 0.4f), box.Top + (tuft * 0.05f), tuft * 0.32f, C.StoneMoss.Lighten(0.15f));
            }
        }

        /// <summary>A big mossy boulder: rounded grey-green stone on its collider's cut corners, a lit facet, a fissure and speckles, moss over its top.</summary>
        private static void Boulder(IPainter p, Box box, float cell, float line)
        {
            Cut cut = CutOf(PhysicsItemKind.Boulder);
            float w = box.Width, h = box.Height;
            Body(p, cut, box, BoulderEdge, BoulderStone);
            Fill(p, cut.Key + "/shade", cut.Shade, box, BoulderStone.Darken(0.14f));
            Fill(p, cut.Key + "/light", BoulderLight, box, BoulderStone.Lighten(0.16f));
            foreach ((float sx, float sy, float sr) in new[] { (0.3f, 0.68f, 0.022f), (0.52f, 0.78f, 0.018f), (0.7f, 0.6f, 0.024f), (0.4f, 0.55f, 0.016f), (0.8f, 0.76f, 0.016f) })
            {
                p.FillCircle(box.Left + (w * sx), box.Top + (h * sy), Math.Max(1f, cell * sr), BoulderEdge.WithAlpha(0.55f));
            }

            float fx = box.Left + (w * 0.62f), fy = box.Top + (h * 0.5f);
            p.Line(fx, fy, fx + (w * 0.06f), fy + (h * 0.16f), Math.Max(1.2f, line * 0.8f), BoulderEdge.WithAlpha(0.75f));
            p.Line(fx + (w * 0.06f), fy + (h * 0.16f), fx + (w * 0.02f), fy + (h * 0.3f), Math.Max(1.2f, line * 0.8f), BoulderEdge.WithAlpha(0.75f));
            Fill(p, cut.Key + "/moss_rim", BoulderMossRim, box, C.StoneMoss.Darken(0.3f));
            Fill(p, cut.Key + "/moss", BoulderMoss, box, C.StoneMoss);
            Fill(p, cut.Key + "/moss_light", BoulderMossLight, box, C.StoneMoss.Lighten(0.2f));
        }

        // ---- Small pictures the items share ----

        /// <summary>A small green leaf with its midrib, <paramref name="length"/> along x before <paramref name="turn"/> degrees clockwise.</summary>
        private static void Leaf(IPainter p, float x, float y, float length, float width, float turn)
        {
            p.PushRotate(turn, x, y);
            Box leaf = Box.FromCenter(x, y, length, width);
            p.FillRound(leaf.Inset(-0.6f), (width / 2f) + 0.6f, C.GardenLeafLine);
            p.FillRound(leaf, width / 2f, C.GardenLeaf1);
            p.Line(leaf.Left + (length * 0.15f), y, leaf.Right - (length * 0.15f), y, Math.Max(1f, width * 0.14f), C.GardenLeafLine);
            p.PopTransform();
        }

        /// <summary>A small five-petal flower of <paramref name="r"/> in <paramref name="petal"/> with a yellow heart.</summary>
        private static void Flower(IPainter p, float cx, float cy, float r, Rgba petal, float line)
        {
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < 5; i++)
                {
                    double a = (i * Math.PI * 2.0 / 5.0) - (Math.PI / 2.0);
                    float px = cx + (float)(Math.Cos(a) * r * 0.55f), py = cy + (float)(Math.Sin(a) * r * 0.55f);
                    p.FillCircle(px, py, (r * 0.45f) + (pass == 0 ? line : 0f), pass == 0 ? petal.Darken(0.3f) : petal);
                }
            }

            p.FillCircle(cx, cy, r * 0.3f, C.GardenFlowerCenter);
        }

        /// <summary>A white daisy head: outlined petals round a yellow heart.</summary>
        private static void Daisy(IPainter p, float cx, float cy, float r, float line)
        {
            const int Petals = 11;
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < Petals; i++)
                {
                    p.PushRotate(i * 360f / Petals, cx, cy);
                    Box petal = new Box(cx - (r * 0.19f), cy - r, cx + (r * 0.19f), cy - (r * 0.22f));
                    if (pass == 0)
                    {
                        p.FillRound(petal.Inset(-line * 0.55f), (r * 0.19f) + (line * 0.55f), C.GardenFlowerLine);
                    }
                    else
                    {
                        p.FillRound(petal, r * 0.19f, C.GardenFlower);
                    }

                    p.PopTransform();
                }
            }

            p.FillCircle(cx, cy, (r * 0.33f) + (line * 0.5f), C.ButtonOrange);
            p.FillCircle(cx, cy, r * 0.33f, C.GardenFlowerCenter);
            p.FillCircle(cx - (r * 0.1f), cy - (r * 0.1f), r * 0.1f, Rgba.White.WithAlpha(0.6f));
        }

        /// <summary>A water drop of <paramref name="size"/> (its height), its point up, with a little shine.</summary>
        private static void Drop(IPainter p, float cx, float cy, float size, Rgba color, float line)
        {
            Box box = Box.FromCenter(cx, cy, size, size).Scale(ShapeRaster.Margin, ShapeRaster.Margin);
            p.ShapeOf("ui.minigame.drop", DropSdf, box, color.Darken(0.25f));
            p.ShapeOf("ui.minigame.drop/face", DropFaceSdf, box, color);
            p.FillCircle(cx - (size * 0.1f), cy + (size * 0.1f), Math.Max(1f, size * 0.09f), Rgba.White.WithAlpha(0.8f));
        }

        /// <summary>A gingham cloth: pink checks over cream in <paramref name="box"/>, its edge darker.</summary>
        private static void GinghamCloth(IPainter p, Box box, float radius, float line)
        {
            p.FillRound(box, radius, C.CreamTop);
            p.PushClipRound(box, radius);
            float s = Math.Max(2f, box.Height / 2.6f);
            Rgba tint = Gingham.WithAlpha(0.55f);
            for (float x = box.Left + (s * 0.3f); x < box.Right; x += 2f * s)
            {
                p.FillRect(new Box(x, box.Top, x + s, box.Bottom), tint);
            }

            for (float y = box.Top + (s * 0.2f); y < box.Bottom; y += 2f * s)
            {
                p.FillRect(new Box(box.Left, y, box.Right, y + s), tint);
            }

            p.PopClip();
            p.StrokeRound(box, radius, line * 0.7f, Gingham.Darken(0.32f));
        }

        /// <summary>An apple's top showing in the crate: a red cap with its stalk and leaf.</summary>
        private static void AppleTop(IPainter p, float cx, float cy, float r, float line)
        {
            Rgba red = C.BadgeHard;
            p.FillCircle(cx, cy, r, red.Darken(0.32f));
            p.FillCircle(cx, cy, r - (line * 0.8f), red);
            p.FillCircle(cx - (r * 0.35f), cy - (r * 0.35f), r * 0.25f, Rgba.White.WithAlpha(0.5f));
            p.Line(cx, cy - (r * 0.7f), cx + (r * 0.15f), cy - (r * 1.15f), Math.Max(1.2f, r * 0.15f), C.WoodDark);
            Leaf(p, cx + (r * 0.45f), cy - (r * 0.95f), r * 0.7f, r * 0.32f, -25f);
        }

        /// <summary>A little blue bird peeking out of the hole at (x, y): its head, a white cheek, an eye and an orange beak.</summary>
        private static void Bird(IPainter p, float x, float y, float hole, float cell, float line)
        {
            float r = hole * 0.82f, bx = x - (hole * 0.08f), by = y + (hole * 0.08f);
            Rgba blue = C.ButtonBlue;
            p.PushRotate(-12f, bx + (r * 1.1f), by);
            Box beak = Box.FromCenter(bx + (r * 1.1f), by + (r * 0.05f), r * 0.75f, r * 0.42f);
            p.FillRound(beak, beak.Height * 0.45f, C.ButtonOrange.Darken(0.3f));
            p.FillRound(beak.Inset(line * 0.4f), beak.Height * 0.4f, C.ButtonOrange);
            p.PopTransform();
            p.FillCircle(bx, by, r + (line * 0.6f), blue.Darken(0.4f));
            p.FillCircle(bx, by, r, blue);
            p.FillCircle(bx + (r * 0.12f), by + (r * 0.38f), r * 0.5f, C.CreamTop);
            p.FillCircle(bx + (r * 0.35f), by - (r * 0.15f), Math.Max(1.2f, r * 0.17f), C.InkBrown);
            p.FillCircle(bx + (r * 0.3f), by - (r * 0.21f), Math.Max(0.6f, r * 0.06f), Rgba.White);
            p.FillRound(Box.FromCenter(bx - (r * 0.15f), by - (r * 0.85f), r * 0.5f, r * 0.3f), r * 0.15f, blue.Darken(0.2f));
        }

        /// <summary>An acorn burnt into wood: its nut, its cap and stalk in <paramref name="color"/>, <paramref name="s"/> tall.</summary>
        private static void AcornMark(IPainter p, float cx, float cy, float s, Rgba color)
        {
            p.FillRound(Box.FromCenter(cx, cy + (s * 0.12f), s * 0.46f, s * 0.54f), s * 0.23f, color);
            p.FillCircle(cx, cy + (s * 0.37f), s * 0.06f, color);
            p.FillRound(Box.FromCenter(cx, cy - (s * 0.15f), s * 0.62f, s * 0.27f), s * 0.135f, color.Darken(0.3f));
            p.Line(cx, cy - (s * 0.27f), cx + (s * 0.06f), cy - (s * 0.4f), Math.Max(1.2f, s * 0.07f), color.Darken(0.3f));
            p.FillCircle(cx - (s * 0.1f), cy + (s * 0.05f), s * 0.07f, C.WoodMid.WithAlpha(0.45f));
        }

        /// <summary>A round item's shine: kept at the upper left of the screen however the item is turned.</summary>
        private static void Gloss(IPainter p, float cx, float cy, float r, float turn)
        {
            p.PushRotate(-turn, cx, cy);
            p.PushRotate(-35f, cx - (r * 0.42f), cy - (r * 0.42f));
            p.FillRound(Box.FromCenter(cx - (r * 0.42f), cy - (r * 0.42f), r * 0.42f, r * 0.24f), r * 0.12f, Rgba.White.WithAlpha(0.6f));
            p.PopTransform();
            p.FillCircle(cx - (r * 0.12f), cy - (r * 0.62f), Math.Max(1f, r * 0.06f), Rgba.White.WithAlpha(0.6f));
            p.PopTransform();
        }

        /// <summary>
        /// Tin's dents, one for each time the acorn struck it (up to three, each a little deeper): a shaded hollow with creases
        /// running out and its lower rim catching the light. <paramref name="body"/>: the tin part to dent (a can, a watering
        /// can's body).
        /// </summary>
        private static void Dents(IPainter p, Box body, float cell, int struck, bool watering)
        {
            int count = Math.Min(3, Math.Max(0, struck));
            var spots = watering
                ? new[] { (0.36f, 0.58f), (0.7f, 0.3f), (0.58f, 0.82f) }
                : new[] { (0.36f, 0.5f), (0.68f, 0.24f), (0.52f, 0.86f) };
            float w = body.Width, h = body.Height;
            for (int i = 0; i < count; i++)
            {
                float grow = 1f + (0.15f * (count - 1 - i));
                float dx = body.Left + (w * spots[i].Item1), dy = body.Top + (h * spots[i].Item2);
                float rx = cell * 0.085f * grow, ry = cell * 0.055f * grow;
                float crease = Math.Max(1.2f, cell * 0.018f);
                Rgba deep = watering ? CanBlue.Darken(0.5f) : TinDark.Darken(0.4f);
                foreach (double degrees in new[] { -165.0, 15.0 })
                {
                    double a = degrees * Math.PI / 180.0;
                    float ex = dx + (float)(Math.Cos(a) * rx * 0.95), ey = dy + (float)(Math.Sin(a) * ry * 0.95);
                    p.Line(ex, ey, ex + (float)(Math.Cos(a) * rx * 0.5), ey + (float)(Math.Sin(a) * ry * 0.5), crease, deep.WithAlpha(0.6f));
                }

                p.FillRound(Box.FromCenter(dx, dy, rx * 2f, ry * 2f), ry, deep.WithAlpha(0.3f));
                p.FillRound(Box.FromCenter(dx - (rx * 0.15f), dy - (ry * 0.22f), rx * 1.5f, ry * 1.2f), ry * 0.6f, deep.WithAlpha(0.4f));
                float lx0 = 0f, ly0 = 0f;
                for (int k = 0; k <= 4; k++)
                {
                    double a = (10.0 + (k * 30.0)) * Math.PI / 180.0;
                    float lx = dx + (float)(Math.Cos(a) * rx * 0.85), ly = dy + (float)(Math.Sin(a) * ry * 0.85);
                    if (k > 0)
                    {
                        p.Line(lx0, ly0, lx, ly, crease, Rgba.White.WithAlpha(0.85f));
                    }

                    lx0 = lx;
                    ly0 = ly;
                }
            }
        }

        /// <summary>A zig-zag crack down <paramref name="box"/> with a branch, dark with a light lip; mirrored for the other way.</summary>
        private static void Crack(IPainter p, Box box, Rgba dark, Rgba lip, bool mirror)
        {
            float w = box.Width, h = box.Height, t = Math.Max(1.5f, Math.Min(w, h) * 0.06f);
            float s = mirror ? -1f : 1f;
            float x0 = box.CenterX + (s * w * 0.08f);
            var points = new[]
            {
                (x0, box.Top),
                (x0 - (s * w * 0.22f), box.Top + (h * 0.24f)),
                (x0 + (s * w * 0.1f), box.Top + (h * 0.46f)),
                (x0 - (s * w * 0.16f), box.Top + (h * 0.7f)),
                (x0 + (s * w * 0.02f), box.Top + (h * 0.92f)),
            };
            for (int pass = 0; pass < 2; pass++)
            {
                float off = pass == 0 ? t * 0.55f : 0f;
                for (int i = 1; i < points.Length; i++)
                {
                    p.Line(points[i - 1].Item1 + off, points[i - 1].Item2 + off, points[i].Item1 + off, points[i].Item2 + off, pass == 0 ? t * 0.8f : t, pass == 0 ? lip : dark);
                }

                p.Line(points[2].Item1 + off, points[2].Item2 + off, points[2].Item1 + (s * w * 0.3f) + off, points[2].Item2 + (h * 0.1f) + off, (pass == 0 ? t * 0.8f : t) * 0.75f, pass == 0 ? lip : dark);
            }
        }

        /// <summary>A split along the grain from (x0, y0) to (x1, y1): a jagged dark gap with the light wood showing under it.</summary>
        private static void Split(IPainter p, float x0, float y0, float x1, float y1, float jag, float width)
        {
            float dx = x1 - x0, dy = y1 - y0;
            float length = (float)Math.Sqrt((dx * dx) + (dy * dy));
            if (length < 1f)
            {
                return;
            }

            float nx = -dy / length, ny = dx / length;
            const int Steps = 5;
            float px = x0, py = y0;
            for (int i = 1; i <= Steps; i++)
            {
                float f = i / (float)Steps;
                float off = i == Steps ? 0f : (i % 2 == 0 ? -jag : jag);
                float qx = x0 + (dx * f) + (nx * off), qy = y0 + (dy * f) + (ny * off);
                p.Line(px + (width * 0.6f), py + (width * 0.6f), qx + (width * 0.6f), qy + (width * 0.6f), width * 0.9f, C.WoodLight);
                p.Line(px, py, qx, qy, width, C.WoodDarkLine);
                px = qx;
                py = qy;
            }
        }

        /// <summary>The item's silhouette (its collider's outline) in one colour: the hit's flash.</summary>
        private static void Silhouette(IPainter p, PhysicsItemSpec spec, Box box, float cell, Rgba color)
        {
            if (Cuts[(int)spec.Kind] is Cut cut)
            {
                Fill(p, cut.Key, cut.Outline, box, color);
                return;
            }

            switch (spec.Kind)
            {
                case PhysicsItemKind.Jar:
                    p.FillRound(box, cell * 0.13f, color);
                    return;
                case PhysicsItemKind.Can:
                    p.FillRound(box, cell * 0.07f, color);
                    return;
                case PhysicsItemKind.Slab:
                case PhysicsItemKind.Post:
                    p.FillRound(box, Math.Min(spec.Detail * cell * 1.6f, Math.Min(box.Width, box.Height) * 0.3f), color);
                    return;
            }

            if (spec.Shape == PhysicsShape.Circle)
            {
                p.FillCircle(box.CenterX, box.CenterY, box.Width / 2f, color);
                return;
            }

            p.FillRound(box, spec.Kind == PhysicsItemKind.Plate ? box.Height / 2f : Math.Min(box.Width, box.Height) * 0.08f, color);
        }

        // ---- Debris ----

        /// <summary>A material's debris colours: its body, its accent and its light (dust, a clank's ring, a puff).</summary>
        private static (Rgba Body, Rgba Accent, Rgba Light) DebrisColors(PhysicsItemKind kind) => kind switch
        {
            PhysicsItemKind.Jar => (C.FxGlass.Mix(C.WaterTop, 0.3f), Jam, Rgba.White),
            PhysicsItemKind.Bottle => (DewGlass, C.ButtonBlue, Rgba.White),
            PhysicsItemKind.Cup or PhysicsItemKind.Vase => (Porcelain, C.LotusFill, Rgba.White),
            PhysicsItemKind.Plate => (Porcelain, C.GardenLeaf1, Rgba.White),
            PhysicsItemKind.Apple => (C.BadgeHard, C.CreamTop, Rgba.White),
            PhysicsItemKind.Pot => (Clay, C.WoodDark.Darken(0.2f), C.CreamFace.Mix(Clay, 0.3f)),
            PhysicsItemKind.HoneyPot => (Amber, Honey, C.CreamFace.Mix(Amber, 0.3f)),
            PhysicsItemKind.Keg => (C.WoodMid, C.WoodDarkTop, C.WoodLight),
            PhysicsItemKind.Crate or PhysicsItemKind.Plank or PhysicsItemKind.Birdhouse => (C.WoodMid, C.WoodDarkTop, C.WoodLight),
            PhysicsItemKind.Can => (Tin, C.MedalGold.Mix(C.CreamTop, 0.2f), Rgba.White),
            PhysicsItemKind.WateringCan => (CanBlue, C.MedalGold.Mix(C.CreamTop, 0.2f), Rgba.White),
            PhysicsItemKind.Ball => (C.ButtonBlue, C.MedalGold, C.CreamTop),
            PhysicsItemKind.Yarn => (YarnPink, C.LotusLine, C.LotusTip),
            PhysicsItemKind.Boot => (BootYellow, C.WoodDark, C.CreamTop),
            PhysicsItemKind.Boulder => (BoulderStone, BoulderEdge, C.CreamFace.Mix(C.TileStone, 0.35f)),
            _ => (C.StoneFace, C.StoneLip, C.CreamFace),
        };

        /// <summary>A piece's rim: darker than its colour, so light pieces read on the page's cream.</summary>
        private static Rgba Outline(PhysicsItemKind kind, Rgba color) => kind switch
        {
            PhysicsItemKind.Jar when !color.Equals(Jam) => GlassEdge,
            PhysicsItemKind.Bottle => DewEdge,
            PhysicsItemKind.Cup or PhysicsItemKind.Plate or PhysicsItemKind.Vase => PorcelainEdge,
            PhysicsItemKind.Can => TinDark.Darken(0.2f),
            PhysicsItemKind.WateringCan when color.Equals(Rgba.White) => TinDark.Darken(0.2f),
            PhysicsItemKind.Apple when color.Equals(C.CreamTop) => C.BadgeHard,
            PhysicsItemKind.Ball or PhysicsItemKind.Boot when color.Equals(C.CreamTop) => C.CreamLip,
            PhysicsItemKind.Yarn when color.Equals(C.LotusTip) => C.LotusFill,
            _ => color.Darken(0.35f),
        };

        /// <summary>A twinkle (two crossed lines) or, with no height, one ray along <paramref name="turn"/>.</summary>
        private static void Spark(IPainter p, float x, float y, float length, float across, float turn, float line, Rgba color, Rgba rim)
        {
            if (length < 1f)
            {
                return;
            }

            double a = turn * Math.PI / 180.0;
            float ux = (float)Math.Cos(a), uy = (float)Math.Sin(a);
            float half = length / 2f;
            float t = Math.Max(1.5f, line * 1.2f);
            p.Line(x - (ux * half), y - (uy * half), x + (ux * half), y + (uy * half), t + line, rim);
            p.Line(x - (ux * half), y - (uy * half), x + (ux * half), y + (uy * half), t, color);
            if (across >= 1f)
            {
                float side = across / 2f;
                p.Line(x + (uy * side), y - (ux * side), x - (uy * side), y + (ux * side), t + line, rim);
                p.Line(x + (uy * side), y - (ux * side), x - (uy * side), y + (ux * side), t, color);
                p.FillCircle(x, y, t * 1.1f, color);
            }
        }

        /// <summary>A loose thread <paramref name="size"/> long lying on the ground: a soft wave ending in a small loop.</summary>
        private static void Curl(IPainter p, float x, float y, float size, float thick, float turn, Rgba color, Rgba rim)
        {
            const int Wave = 10, Loop = 12;
            var points = new (float X, float Y)[Wave + Loop + 1];
            for (int i = 0; i <= Wave; i++)
            {
                float f = i / (float)Wave;
                points[i] = (x - (size * 0.5f) + (size * 0.72f * f), y - (float)(Math.Sin(f * Math.PI * 2.0) * size * 0.08f));
            }

            float lr = size * 0.13f, lx = points[Wave].X + (lr * 0.2f), ly = points[Wave].Y - lr;
            for (int i = 1; i <= Loop; i++)
            {
                double a = (Math.PI / 2.0) - (i / (double)Loop * Math.PI * 2.2);
                points[Wave + i] = (lx + (float)(Math.Cos(a) * lr), ly + (float)(Math.Sin(a) * lr));
            }

            p.PushRotate(turn, x, y);
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 1; i < points.Length; i++)
                {
                    p.Line(points[i - 1].X, points[i - 1].Y, points[i].X, points[i].Y, pass == 0 ? thick * 1.9f : thick, pass == 0 ? rim : color);
                }
            }

            p.PopTransform();
        }

        // ---- Silhouettes: the colliders' outlines for IPainter.ShapeOf ----

        /// <summary>The pot's rim, a share of its height at its top: the box's full width.</summary>
        private const float PotRim = 0.22f;

        /// <summary>The outline's rim, cells: its face is inset by this much.</summary>
        private const float RimCells = 0.035f;

        /// <summary>
        /// An item's collider outline as a distance (negative inside) over the square round its box's middle, its side the box's
        /// longer one, x and y in −1…1 of it, y up: so its rim is as thick on every side. Its face is the outline's inside less
        /// the rim, its shade the face's part away from the light (right and down); <see cref="Parts"/> are its polygons' own.
        /// </summary>
        private sealed class Cut
        {
            public Cut(PhysicsItemKind kind, Func<float, float, float>[] parts, float rim, float shadeFrom, float smooth = 0f, Func<float, float, float>? shadeArea = null)
            {
                Key = "ui.minigame.physics/" + kind.ToString().ToLowerInvariant();
                Parts = parts;
                Outline = smooth > 0f ? (x, y) => SmoothMin(parts[0](x, y), parts[1](x, y), smooth) : (x, y) => Union(parts, x, y);
                Face = (x, y) => Outline(x, y) + rim;
                Shade = shadeArea != null
                    ? (x, y) => Math.Max(Outline(x, y) + rim, shadeArea(x, y))
                    : (x, y) => Math.Max(Outline(x, y) + rim, shadeFrom - (x - (0.35f * y)));
                Rim = rim;
            }

            public string Key { get; }

            public Func<float, float, float>[] Parts { get; }

            public Func<float, float, float> Outline { get; }

            public Func<float, float, float> Face { get; }

            public Func<float, float, float> Shade { get; }

            public float Rim { get; }

            private static float Union(Func<float, float, float>[] parts, float x, float y)
            {
                float d = float.MaxValue;
                foreach (Func<float, float, float> part in parts)
                {
                    d = Math.Min(d, part(x, y));
                }

                return d;
            }
        }

        private static readonly Cut?[] Cuts = BuildCuts();

        private static Cut CutOf(PhysicsItemKind kind) => Cuts[(int)kind] ?? throw new InvalidOperationException(kind + " has no outline");

        private static Cut?[] BuildCuts()
        {
            var cuts = new Cut?[PhysicsItems.All.Count];
            foreach (PhysicsItemSpec spec in PhysicsItems.All)
            {
                cuts[(int)spec.Kind] = BuildCut(spec);
            }

            return cuts;
        }

        /// <summary>The outline of <paramref name="spec"/>'s collider, the same polygons as the game's, their corners a little rounded (null: drawn without one).</summary>
        private static Cut? BuildCut(PhysicsItemSpec spec)
        {
            float w = spec.Width / 2f, h = spec.Height / 2f, s = Math.Max(w, h);
            float rim = RimCells / s;
            switch (spec.Shape)
            {
                case PhysicsShape.Trapezoid:
                {
                    float foot = spec.Detail / 2f;
                    var parts = new List<Func<float, float, float>> { Rounded(s, 0.03f, -foot, -h, foot, -h, w, h, -w, h) };
                    if (spec.Kind == PhysicsItemKind.Pot)
                    {
                        float rimY = h - (spec.Height * PotRim);
                        parts.Add(Rounded(s, 0.03f, -w, rimY, w, rimY, w, h, -w, h));
                    }

                    return new Cut(spec.Kind, parts.ToArray(), rim, 0.3f * w / s);
                }

                case PhysicsShape.House:
                {
                    float roof = spec.Height * PhysicsItems.RoofShare, eaves = h - roof, body = spec.Detail / 2f;
                    return new Cut(spec.Kind, new[]
                    {
                        Rounded(s, 0.025f, -body, -h, body, -h, body, eaves + 0.01f, -body, eaves + 0.01f),
                        Rounded(s, 0.025f, -w, eaves, w, eaves, 0f, h),
                    }, rim, 0.3f * w / s);
                }

                case PhysicsShape.Spout:
                {
                    float bodyW = spec.Detail, bodyH = spec.Height * PhysicsItems.SpoutBodyShare, right = -w + bodyW;
                    return new Cut(spec.Kind, new[]
                    {
                        Rounded(s, 0.07f, -w, -h, right, -h, right, -h + bodyH, -w, -h + bodyH),
                        Rounded(s, 0.02f, right - 0.02f, -h + (bodyH * 0.25f), w, h - 0.14f, w, h, right - 0.02f, -h + (bodyH * 0.55f)),
                    }, rim, (right - (0.3f * bodyW)) / s);
                }

                case PhysicsShape.Boot:
                {
                    float shaft = -w + spec.Detail, sole = -h + (spec.Height * PhysicsItems.SoleShare);
                    return new Cut(spec.Kind, new[]
                    {
                        Rounded(s, 0.05f, -w, -h, shaft, -h, shaft, h, -w, h),
                        Rounded(s, 0.125f, shaft - 0.02f, -h, w, -h, w, sole, shaft - 0.02f, sole),
                    }, rim, 0f, 0.16f / s, (x, y) => Math.Max(((shaft - (0.13f * spec.Detail)) / s) - x, ((sole + 0.04f) / s) - y));
                }

                case PhysicsShape.Bottle:
                {
                    float neckH = spec.Height * PhysicsItems.NeckShare, top = h - neckH, neck = spec.Detail / 2f;
                    float shoulder = Math.Min(w - neck, (top + h) * 0.3f);
                    return new Cut(spec.Kind, new[]
                    {
                        Rounded(s, 0.05f, -w, -h, w, -h, w, top - shoulder, w - shoulder, top, -w + shoulder, top, -w, top - shoulder),
                        Rounded(s, 0.015f, -neck, top - 0.01f, neck, top - 0.01f, neck, h, -neck, h),
                    }, rim, 0.3f * w / s);
                }

                case PhysicsShape.Chamfer when spec.Kind == PhysicsItemKind.Boulder:
                {
                    float k = Math.Min(spec.Detail, Math.Min(w, h) * 0.9f);
                    return new Cut(spec.Kind, new[]
                    {
                        Rounded(s, 0.07f, -w + k, -h, w - k, -h, w, -h + k, w, h - k, w - k, h, -w + k, h, -w, h - k, -w, -h + k),
                    }, rim, 0.35f * w / s);
                }

                default:
                    return null;
            }
        }

        // The extra fills some items lay over their face, clipped to it.
        private static readonly Func<float, float, float> BottleWater = (x, y) =>
            Math.Max(CutOf(PhysicsItemKind.Bottle).Face(x, y), y + 0.62f);

        private static readonly Func<float, float, float> RoofFace = (x, y) =>
            CutOf(PhysicsItemKind.Birdhouse).Parts[1](x, y) + CutOf(PhysicsItemKind.Birdhouse).Rim;

        private static readonly Func<float, float, float> BootSole = (x, y) =>
            Math.Max(CutOf(PhysicsItemKind.Boot).Face(x, y), y + 0.79f);

        private static readonly Func<float, float, float> BoulderLight = (x, y) =>
            Math.Max(CutOf(PhysicsItemKind.Boulder).Face(x, y) + 0.06f, (x * 0.8f) - (y * 0.5f) + 0.25f);

        private static readonly Func<float, float, float> BoulderMossRim = (x, y) =>
            Math.Max(CutOf(PhysicsItemKind.Boulder).Outline(x, y), MossLine(x) - 0.035f - y);

        private static readonly Func<float, float, float> BoulderMoss = (x, y) =>
            Math.Max(CutOf(PhysicsItemKind.Boulder).Outline(x, y) + 0.01f, MossLine(x) - y);

        private static readonly Func<float, float, float> BoulderMossLight = (x, y) =>
            Math.Max(CutOf(PhysicsItemKind.Boulder).Outline(x, y) + 0.07f, MossLine(x) + 0.14f - y);

        /// <summary>Where the boulder's moss starts, by x: a soft wavy edge with drips over its upper part.</summary>
        private static float MossLine(float x) =>
            0.3f + (0.06f * (float)Math.Sin((x * 7.5f) + 0.4f)) + (0.05f * (float)Math.Sin((x * 15f) + 1.3f)) - (0.12f * (float)Math.Max(0.0, Math.Cos((x * 9f) - 0.5f) - 0.6f) * 2.5f);

        private static readonly Func<float, float, float> DropSdf = (x, y) =>
            Math.Min(Circle(x, y + 0.28f, 0.62f), Convex(x, y, DropPoints));

        private static readonly Func<float, float, float> DropFaceSdf = (x, y) => DropSdf(x, y) + 0.14f;

        private static readonly float[] DropPoints = { -0.54f, -0.02f, 0.54f, -0.02f, 0f, 1f };

        /// <summary>Draws a <see cref="Cut"/>'s distance over the square round <paramref name="box"/>'s middle.</summary>
        private static void Fill(IPainter p, string key, Func<float, float, float> sdf, Box box, Rgba color)
        {
            float side = Math.Max(box.Width, box.Height) * ShapeRaster.Margin;
            p.ShapeOf(key, sdf, Box.FromCenter(box.CenterX, box.CenterY, side, side), color);
        }

        /// <summary>An item's body: the outline in <paramref name="edge"/>, its face in <paramref name="face"/>.</summary>
        private static void Body(IPainter p, Cut cut, Box box, Rgba edge, Rgba face)
        {
            Fill(p, cut.Key, cut.Outline, box, edge);
            Fill(p, cut.Key + "/face", cut.Face, box, face);
        }

        /// <summary>
        /// A convex polygon (x, y pairs in cells round the box's middle, counter-clockwise) with its corners rounded by
        /// <paramref name="round"/> cells inside its outline, as a distance over the square of half side <paramref name="half"/>.
        /// </summary>
        private static Func<float, float, float> Rounded(float half, float round, params float[] cells)
        {
            var points = new float[cells.Length];
            for (int i = 0; i < cells.Length; i++)
            {
                points[i] = cells[i] / half;
            }

            float r = round / half;
            float[] inner = Shrink(points, r);
            return (x, y) => Polygon(x, y, inner) - r;
        }

        /// <summary>A convex counter-clockwise polygon moved in by <paramref name="by"/> on every side (each corner along its bisector).</summary>
        private static float[] Shrink(float[] points, float by)
        {
            int n = points.Length / 2;
            var inner = new float[points.Length];
            for (int i = 0; i < n; i++)
            {
                int a = (i + n - 1) % n, b = (i + 1) % n;
                (float n1x, float n1y) = Normal(points, a, i);
                (float n2x, float n2y) = Normal(points, i, b);
                float k = by / (1f + (n1x * n2x) + (n1y * n2y));
                inner[2 * i] = points[2 * i] - ((n1x + n2x) * k);
                inner[(2 * i) + 1] = points[(2 * i) + 1] - ((n1y + n2y) * k);
            }

            return inner;
        }

        /// <summary>The outward normal of the edge from point <paramref name="i"/> to point <paramref name="j"/> of a counter-clockwise polygon.</summary>
        private static (float X, float Y) Normal(float[] points, int i, int j)
        {
            float ex = points[2 * j] - points[2 * i], ey = points[(2 * j) + 1] - points[(2 * i) + 1];
            float length = (float)Math.Sqrt((ex * ex) + (ey * ey));
            return (ey / length, -ex / length);
        }

        /// <summary>The signed distance to a convex counter-clockwise polygon: its edges' farthest half-plane inside, the nearest edge outside.</summary>
        private static float Polygon(float x, float y, float[] points)
        {
            int n = points.Length;
            float inside = float.MinValue, nearest = float.MaxValue;
            for (int i = 0; i < n; i += 2)
            {
                float ax = points[i], ay = points[i + 1];
                float ex = points[(i + 2) % n] - ax, ey = points[(i + 3) % n] - ay;
                float length2 = (ex * ex) + (ey * ey);
                float length = (float)Math.Sqrt(length2);
                inside = Math.Max(inside, (((x - ax) * ey) - ((y - ay) * ex)) / length);
                float t = Math.Max(0f, Math.Min(1f, (((x - ax) * ex) + ((y - ay) * ey)) / length2));
                float dx = x - (ax + (ex * t)), dy = y - (ay + (ey * t));
                nearest = Math.Min(nearest, (dx * dx) + (dy * dy));
            }

            return inside > 0f ? (float)Math.Sqrt(nearest) : inside;
        }

        /// <summary>Two outlines joined with a fillet of <paramref name="k"/> in their inner corner (the boot's instep).</summary>
        private static float SmoothMin(float a, float b, float k)
        {
            float t = Math.Max(0f, Math.Min(1f, 0.5f + (0.5f * (b - a) / k)));
            return (b * (1f - t)) + (a * t) - (k * t * (1f - t));
        }

        private static float Circle(float x, float y, float r) => (float)Math.Sqrt((x * x) + (y * y)) - r;

        // ---- Debris outlines for IPainter.ShapeOf: x and y in −1…1 of the box, y up, negative inside ----

        private static readonly float[] ShardPoints = { -1f, -0.75f, 1f, -0.25f, -0.25f, 1f };
        private static readonly float[] ChunkPoints = { -0.8f, -1f, 0.7f, -0.9f, 1f, 0.2f, 0.1f, 1f, -1f, 0.3f };
        private static readonly float[] SplinterPoints = { -1f, 0f, -0.6f, -0.9f, 0.7f, -1f, 1f, 0.1f, 0.6f, 0.9f, -0.5f, 1f };

        private static readonly Func<float, float, float> ShardSdf = (x, y) => Convex(x, y, ShardPoints);
        private static readonly Func<float, float, float> ShardFaceSdf = (x, y) => Convex(x, y, ShardPoints) + 0.22f;
        private static readonly Func<float, float, float> ChunkSdf = (x, y) => Convex(x, y, ChunkPoints);
        private static readonly Func<float, float, float> ChunkFaceSdf = (x, y) => Convex(x, y, ChunkPoints) + 0.22f;
        private static readonly Func<float, float, float> SplinterSdf = (x, y) => Convex(x, y, SplinterPoints);
        private static readonly Func<float, float, float> SplinterFaceSdf = (x, y) => Convex(x, y, SplinterPoints) + 0.3f;

        /// <summary>The distance outside a convex polygon (counter-clockwise points x0, y0, x1, y1, ...): the farthest of its edges' half-planes.</summary>
        private static float Convex(float x, float y, float[] points)
        {
            float d = float.MinValue;
            int n = points.Length;
            for (int i = 0; i < n; i += 2)
            {
                float ax = points[i], ay = points[i + 1];
                float ex = points[(i + 2) % n] - ax, ey = points[(i + 3) % n] - ay;
                float length = (float)Math.Sqrt((ex * ex) + (ey * ey));
                d = Math.Max(d, (((x - ax) * ey) - ((y - ay) * ex)) / length);
            }

            return d;
        }
    }
}
