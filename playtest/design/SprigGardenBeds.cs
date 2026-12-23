using System;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using Sheet = Bloomlings.Client.UI.Design.SprigGardenDigSheet;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Sprig's Garden's beds and their digging (the owner's word of 2026-12-22: "a small animation of digging the bed with the
    /// trowel"; the motion is the kit's <see cref="SprigGardenDig"/>, the pictures the cells of its sheet).
    /// </summary>
    public static partial class SprigGardenScreen
    {
        /// <summary>The digging sheet (pits, the clod, cracks, crumbs), by the painter's name.</summary>
        public static readonly string DigSheet = PainterBase.DecorPrefix + OwnerPictures.GardenDig;

        /// <summary>A tile's height for its width (256 × 253), and a crumb's own width in its cell.</summary>
        private const float TileAspect = 253f / 256f, CrumbShare = 0.74f;

        /// <summary>
        /// The beds in the owner's frame, from the ground up: the beds not dug (their soil tiles) and the pits of the dug ones, the
        /// clods fallen on the ground, the gems in their pits, and over them all the trowels, clods and crumbs of the beds being dug.
        /// </summary>
        private static void Board(IPainter p, SprigGardenRegions r, SprigGardenSession s, float now)
        {
            SprigGardenGame game = s.Game;
            DrawFrame(p, r);
            p.Mark("ui.minigame.garden.bed");

            // Asked for in every frame, so the first dig on a phone never waits for it.
            bool sheet = p.SpriteSize(DigSheet) != null, tile = p.HasSprite(Tile);
            float bed = r.Cell * (1f - (2f * SprigGardenLook.TileInset));
            var digOf = new int[game.Width, game.Height];
            foreach (GardenDig dig in game.Digs)
            {
                digOf[dig.X, dig.Y] = dig.Order + 1;
            }

            // The digs still moving are the last few: each began no later than the ones after it.
            int live = game.Digs.Count;
            while (live > 0 && now - s.DigAt(live - 1) < SprigGardenDig.Seconds)
            {
                live--;
            }

            for (int y = 0; y < game.Height; y++)
            {
                for (int x = 0; x < game.Width; x++)
                {
                    Box box = SprigGardenLook.Cell(r, x, y);
                    float t = digOf[x, y] == 0 ? -1f : now - s.DigAt(digOf[x, y] - 1);
                    if (t < 0f)
                    {
                        (float px, float py) = Pushed(s, live, now, x, y);
                        DrawTile(p, box.Inset(r.Cell * SprigGardenLook.TileInset).Offset(px * bed, py * bed), tile);
                    }
                    else
                    {
                        Ground(p, box, bed, x, y, t, sheet, tile);
                    }
                }
            }

            for (int i = live; i < game.Digs.Count; i++)
            {
                Landed(p, r, s, i, now, bed, sheet);
            }

            foreach (GardenDig dig in game.Digs)
            {
                Unearthed(p, r, s, dig, now, bed, sheet);
            }

            for (int i = live; i < game.Digs.Count; i++)
            {
                Digging(p, r, s, i, now, bed, sheet);
            }
        }

        /// <summary>How far the beds beside bed (<paramref name="x"/>, <paramref name="y"/>) push it as their blades go in (beds).</summary>
        private static (float X, float Y) Pushed(SprigGardenSession s, int live, float now, int x, int y)
        {
            float px = 0f, py = 0f;
            for (int i = live; i < s.Game.Digs.Count; i++)
            {
                GardenDig dig = s.Game.Digs[i];
                if (Math.Abs(x - dig.X) + Math.Abs(y - dig.Y) == 1)
                {
                    float push = SprigGardenDig.Push(now - s.DigAt(i));
                    px += (x - dig.X) * push;
                    py += (y - dig.Y) * push;
                }
            }

            return (px, py);
        }

        /// <summary>A dug bed's ground: its tile giving as the blade goes in, then its pit with the corners left behind the slit slumping in.</summary>
        private static void Ground(IPainter p, Box box, float bed, int x, int y, float t, bool sheet, bool picture)
        {
            (float gx, float gy, float drop) = SprigGardenDig.Give(t);
            bool gives = gx != 1f || gy != 1f;
            float cx = box.CenterX, cy = box.CenterY + (drop * bed);
            if (gives)
            {
                p.PushSquash(gx, gy, cx, cy);
            }

            float tile = SprigGardenDig.Tile(t);
            if (tile < 1f)
            {
                p.Mark("ui.minigame.garden.pit");
                if (sheet)
                {
                    Cell(p, Sheet.Pits[(int)(SprigGardenDig.Vary(x, y, 3) * 2.999f)], cx, cy, bed, new DigPose(0f, 0f, 0f, 1f));
                    Cell(p, Sheet.CornerA, cx, cy, bed, SprigGardenDig.Corner(0, t), SprigGardenDig.CornerX(0), SprigGardenDig.CornerY(0));
                    Cell(p, Sheet.CornerB, cx, cy, bed, SprigGardenDig.Corner(1, t), SprigGardenDig.CornerX(1), SprigGardenDig.CornerY(1));
                }
                else
                {
                    p.FillRound(Box.FromCenter(cx, cy, bed * 0.9f, bed * 0.9f), bed * 0.16f, C.InkBrown.WithAlpha(0.3f));
                }
            }

            if (tile > 0f)
            {
                p.PushAlpha(tile);
                DrawTile(p, Box.FromCenter(cx, cy, bed, bed), picture);
                p.PopAlpha();
            }

            if (gives)
            {
                p.PopTransform();
            }
        }

        /// <summary>
        /// Whether a gem lies open in bed (<paramref name="x"/>, <paramref name="y"/>) as dig <paramref name="order"/>'s clod comes
        /// down: one dug before the clod left the blade (a later one opens only once the clod is down, so the answer holds from
        /// then on) and not flown to the "Find:" panel yet.
        /// </summary>
        private static bool GemLies(SprigGardenSession s, int x, int y, int order)
        {
            SprigGardenGame game = s.Game;
            int shape = game.ShapeAt(x, y);
            if (shape < 0)
            {
                return false;
            }

            for (int i = 0; i < game.Digs.Count; i++)
            {
                if (game.Digs[i].X == x && game.Digs[i].Y == y)
                {
                    int n = s.DigAt(i) < s.DigAt(order) + SprigGardenDig.FreeAt ? IndexOf(game.FoundOrder, shape) : -2;
                    return n == -1 || (n >= 0 && s.FoundAt(n) + SprigGardenLook.FlightStart(BlockOf(game.Shapes[shape], x, y)) > s.DigAt(order) + SprigGardenDig.LandAt);
                }
            }

            return false;
        }

        /// <summary>Where dig <paramref name="order"/>'s clod comes down, from its bed's middle (beds).</summary>
        internal static (float X, float Y) LandingOf(SprigGardenSession s, int order)
        {
            GardenDig dig = s.Game.Digs[order];
            return SprigGardenDig.Landing((dx, dy) => !s.Game.InRange(dig.X + dx, dig.Y + dy), (dx, dy) => GemLies(s, dig.X + dx, dig.Y + dy, order));
        }

        /// <summary>What a dig leaves on the ground round it: the clod's shadow, then its puff and bits as it comes down (under the gems).</summary>
        private static void Landed(IPainter p, SprigGardenRegions r, SprigGardenSession s, int order, float now, float bed, bool sheet)
        {
            GardenDig dig = s.Game.Digs[order];
            float t = now - s.DigAt(order);
            if (!sheet || t < SprigGardenDig.FreeAt - 0.03f)
            {
                return;
            }

            p.Mark("ui.minigame.garden.dig");
            Box box = SprigGardenLook.Cell(r, dig.X, dig.Y);
            (float X, float Y) landing = LandingOf(s, order);
            (float sx, float sy, float width, float alpha) = SprigGardenDig.Shadow(t, landing);
            Blob(p, Sheet.Shade, box, bed, sx, sy, width, width * 0.6f, alpha);
            (float dx, float dy, float dust, float puff) = SprigGardenDig.Dust(1, t, landing);
            Blob(p, Sheet.Dust, box, bed, dx, dy, dust, dust * 0.7f, puff);
            DigPose splat = SprigGardenDig.Splat(t, landing);
            if (splat.Alpha > 0f)
            {
                // Flattened on the ground, whichever way it came down, its thickness going with it.
                float x = box.CenterX + (splat.X * bed), y = box.CenterY + (splat.Y * bed), thick = SprigGardenDig.Thick(t) * splat.Scale * bed;
                var lying = new DigPose(splat.X, splat.Y, splat.Turn, splat.Scale, 1f, 1f, splat.Alpha);
                p.PushSquash(splat.SquashX, splat.SquashY, x, y);
                Cell(p, Sheet.Under, box.CenterX, box.CenterY + thick, bed, lying, SprigGardenDig.PieceX, SprigGardenDig.PieceY);
                Cell(p, Sheet.Clod, box.CenterX, box.CenterY, bed, lying, SprigGardenDig.PieceX, SprigGardenDig.PieceY);
                p.PopTransform();
            }

            for (int i = 0; i < SprigGardenDig.Burst; i++)
            {
                Crumb(p, box, bed, SprigGardenDig.BurstCrumb(i, t, dig.X, dig.Y, landing));
            }
        }

        /// <summary>The gem in a dug bed's pit, half in the earth, then hopping out of it with glints, the earth sliding off it; in an empty pit the loose earth settles.</summary>
        private static void Unearthed(IPainter p, SprigGardenRegions r, SprigGardenSession s, GardenDig dig, float now, float bed, bool sheet)
        {
            SprigGardenGame game = s.Game;
            float t = now - s.DigAt(dig.Order);
            Box box = SprigGardenLook.Cell(r, dig.X, dig.Y);
            int found = dig.Shape >= 0 ? IndexOf(game.FoundOrder, dig.Shape) : -1;
            bool flown = found >= 0 && now - s.FoundAt(found) >= SprigGardenLook.FlightStart(BlockOf(game.Shapes[dig.Shape], dig.X, dig.Y));
            DigPose gem = SprigGardenDig.Gem(t);
            if (dig.Shape >= 0 && !flown && gem.Scale > 0f)
            {
                float size = r.Cell * (1f - (2f * SprigGardenLook.GemInset)), glow = found >= 0 ? SprigGardenLook.FoundGlow(now - s.FoundAt(found)) : 0f;
                float cx = box.CenterX + (gem.X * bed), cy = box.CenterY + (gem.Y * bed);
                Box block = Box.FromCenter(cx, cy, size * gem.Scale, size * gem.Scale);
                float shade = SprigGardenDig.GemShade(t), gap = SprigGardenDig.GemGap(t);
                if (gap > 0f)
                {
                    // The dark gap between the gem and its pit: one even edge, whatever the pit's ragged one does under it.
                    Box dark = Box.FromCenter(box.CenterX, box.CenterY, size * 1.05f, size * 1.05f);
                    p.FillRound(dark, dark.Width * 0.21f, C.InkBrown.WithAlpha(0.7f * gap));
                }

                bool moves = t < SprigGardenDig.Seconds;
                if (moves)
                {
                    p.PushRotate(gem.Turn, cx, cy);
                    p.PushSquash(gem.SquashX, gem.SquashY, cx, cy);
                }

                Gem(p, block, game.Shapes[dig.Shape].Kind, glow);
                if (shade > 0f)
                {
                    p.FillRound(block, block.Width * 0.2f, C.InkBrown.WithAlpha(0.34f * shade));
                }

                if (moves)
                {
                    p.PopTransform();
                    p.PopTransform();
                }
            }

            if (sheet && t < SprigGardenDig.Seconds)
            {
                for (int i = 0; i < SprigGardenDig.Cover; i++)
                {
                    Crumb(p, box, bed, SprigGardenDig.CoverCrumb(i, t, dig.X, dig.Y, dig.Shape >= 0));
                }

                for (int i = 0; i < SprigGardenDig.Glints && dig.Shape >= 0; i++)
                {
                    (float gx, float gy, float size) = SprigGardenDig.Glint(i, t);
                    if (size > 0.005f)
                    {
                        p.SpritePart(DigSheet, Sheet.Glint, Box.FromCenter(box.CenterX + (gx * bed), box.CenterY + (gy * bed), size * bed * 2.1f, size * bed * 2.1f));
                    }
                }
            }
        }

        /// <summary>The trowel over a bed being dug with the piece it lifts, the cracks, the clod in the air and the crumbs.</summary>
        private static void Digging(IPainter p, SprigGardenRegions r, SprigGardenSession s, int order, float now, float bed, bool sheet)
        {
            GardenDig dig = s.Game.Digs[order];
            float t = now - s.DigAt(order);
            p.Mark("ui.minigame.garden.dig");
            Box box = SprigGardenLook.Cell(r, dig.X, dig.Y);
            (float X, float Y) landing = LandingOf(s, order);
            if (sheet)
            {
                (float dx, float dy, float dust, float puff) = SprigGardenDig.Dust(0, t, landing);
                Blob(p, Sheet.Dust, box, bed, dx, dy, dust, dust * 0.7f, puff);
            }

            float next = order + 1 < s.Game.Digs.Count ? now - s.DigAt(order + 1) : -1f;
            Trowel(p, box, bed, SprigGardenDig.TrowelTime(t, next), sheet);
            if (!sheet)
            {
                return;
            }

            // The piece in front of the slit lies over the blade: what is past the slit is in the earth.
            DigPose clod = SprigGardenDig.Clod(t, landing);
            if (clod.Alpha > 0f)
            {
                (float gx, float gy, float drop) = SprigGardenDig.Give(t);
                float cx = box.CenterX, cy = box.CenterY + (drop * bed), round = SprigGardenDig.Round(t), thick = SprigGardenDig.Thick(t) * clod.Scale;
                p.PushSquash(gx, gy, cx, cy);
                if (thick > 0f)
                {
                    Cell(p, Sheet.Under, cx, cy + (thick * bed), bed, clod, SprigGardenDig.PieceX, SprigGardenDig.PieceY);
                    Cell(p, Sheet.Under, cx, cy + (thick * bed * 0.5f), bed, clod, SprigGardenDig.PieceX, SprigGardenDig.PieceY);
                }

                if (round < 1f)
                {
                    Cell(p, Sheet.Flat, cx, cy, bed, Fade(clod, Math.Min(1f, 2f - (2f * round))), SprigGardenDig.PieceX, SprigGardenDig.PieceY);
                }

                if (round > 0f)
                {
                    Cell(p, Sheet.Clod, cx, cy, bed, Fade(clod, Math.Min(1f, 2f * round)), SprigGardenDig.PieceX, SprigGardenDig.PieceY);
                    Blob(p, Sheet.Light, box, bed, clod.X - (0.07f * clod.Scale), clod.Y - (0.13f * clod.Scale), 0.62f * clod.Scale, 0.40f * clod.Scale, round);
                }

                (float run, float cracks) = SprigGardenDig.Cracks(t);
                if (cracks > 0f)
                {
                    float sx = cx + ((clod.X - SprigGardenDig.PieceX + SprigGardenDig.SlitX) * bed), sy = cy + ((clod.Y - SprigGardenDig.PieceY + SprigGardenDig.SlitY) * bed);
                    p.PushTransform(0f, 0f, run, sx, sy);
                    Cell(p, Sheet.Cracks, cx, cy, bed, Fade(clod, cracks), SprigGardenDig.PieceX, SprigGardenDig.PieceY);
                    p.PopTransform();
                }

                p.PopTransform();
            }

            for (int i = 0; i < SprigGardenDig.Mound; i++)
            {
                Crumb(p, box, bed, SprigGardenDig.MoundCrumb(i, t, dig.X, dig.Y));
            }

            for (int i = 0; i < SprigGardenDig.Spray; i++)
            {
                Crumb(p, box, bed, SprigGardenDig.SprayCrumb(i, t, dig.X, dig.Y));
            }

            for (int i = 0; i < SprigGardenDig.Trail; i++)
            {
                Crumb(p, box, bed, SprigGardenDig.TrailCrumb(i, t, dig.X, dig.Y, landing));
            }
        }

        /// <summary>The owner's trowel (the shovel's icon) at work, its tip where the kit says, its shadow on the beds.</summary>
        private static void Trowel(IPainter p, Box box, float bed, float t, bool sheet)
        {
            DigPose pose = SprigGardenDig.Trowel(t);
            if (pose.Alpha <= 0f)
            {
                return;
            }

            float size = SprigGardenDig.TrowelBeds * bed * pose.Scale, k = size / SprigGardenDig.TrowelPixels;
            float tx = box.CenterX + (pose.X * bed), ty = box.CenterY + (pose.Y * bed), high = SprigGardenDig.TrowelHeight(t);
            Box picture = new Box(tx - (SprigGardenDig.TipX * k), ty - (SprigGardenDig.TipY * k), tx - (SprigGardenDig.TipX * k) + size, ty - (SprigGardenDig.TipY * k) + (size * 385f / 384f));
            p.PushAlpha(pose.Alpha);
            if (high > 0.02f && sheet)
            {
                p.PushTransform(bed * 0.05f * high, bed * 0.13f * high, 1f, tx, ty);
                p.PushRotate(pose.Turn, tx, ty);
                p.PushAlpha(0.3f * high);
                p.SpritePart(DigSheet, Sheet.TrowelShade, picture);
                p.PopAlpha();
                p.PopTransform();
                p.PopTransform();
            }

            p.PushRotate(pose.Turn, tx, ty);
            ShovelIcon(p, picture);
            p.PopTransform();
            p.PopAlpha();
        }

        private static DigPose Fade(DigPose pose, float alpha) => new DigPose(pose.X, pose.Y, pose.Turn, pose.Scale, pose.SquashX, pose.SquashY, pose.Alpha * alpha);

        /// <summary>
        /// A bed-sized cell of the sheet on a bed whose middle is (<paramref name="cx"/>, <paramref name="cy"/>): turned and
        /// scaled about the point of it that rests at (<paramref name="px"/>, <paramref name="py"/>) and laid with that point at the pose's.
        /// </summary>
        private static void Cell(IPainter p, Box cell, float cx, float cy, float bed, DigPose pose, float px = 0f, float py = 0f)
        {
            if (pose.Alpha <= 0f || pose.Scale <= 0f)
            {
                return;
            }

            float x = cx + (pose.X * bed), y = cy + (pose.Y * bed);
            float w = bed * pose.Scale * pose.SquashX, h = bed * TileAspect * pose.Scale * pose.SquashY;
            Box box = new Box(x - ((0.5f + px) * w), y - (h / 2f) - (py * bed * pose.Scale * pose.SquashY), x + ((0.5f - px) * w), y + (h / 2f) - (py * bed * pose.Scale * pose.SquashY));
            Begin(p, pose, x, y);
            p.SpritePart(DigSheet, cell, box);
            End(p, pose);
        }

        /// <summary>A crumb of the sheet, its size its own width in beds.</summary>
        private static void Crumb(IPainter p, Box bedBox, float bed, (DigPose Pose, int Crumb) crumb)
        {
            DigPose pose = crumb.Pose;
            if (pose.Alpha <= 0f || pose.Scale <= 0.004f)
            {
                return;
            }

            float x = bedBox.CenterX + (pose.X * bed), y = bedBox.CenterY + (pose.Y * bed), size = pose.Scale * bed / CrumbShare;
            Begin(p, pose, x, y);
            p.SpritePart(DigSheet, Sheet.Crumbs[crumb.Crumb], Box.FromCenter(x, y, size, size));
            End(p, pose);
        }

        /// <summary>One of the sheet's soft blobs (a shadow, a light, a puff), its middle and size in beds.</summary>
        private static void Blob(IPainter p, Box cell, Box bedBox, float bed, float x, float y, float width, float height, float alpha)
        {
            if (alpha > 0.004f && width > 0f)
            {
                p.PushAlpha(alpha);
                p.SpritePart(DigSheet, cell, Box.FromCenter(bedBox.CenterX + (x * bed), bedBox.CenterY + (y * bed), width * bed, height * bed));
                p.PopAlpha();
            }
        }

        /// <summary>A pose's turn and alpha on the painter, until <see cref="End"/>.</summary>
        private static void Begin(IPainter p, DigPose pose, float x, float y)
        {
            if (pose.Turn != 0f)
            {
                p.PushRotate(pose.Turn, x, y);
            }

            if (pose.Alpha < 1f)
            {
                p.PushAlpha(pose.Alpha);
            }
        }

        private static void End(IPainter p, DigPose pose)
        {
            if (pose.Alpha < 1f)
            {
                p.PopAlpha();
            }

            if (pose.Turn != 0f)
            {
                p.PopTransform();
            }
        }
    }
}
