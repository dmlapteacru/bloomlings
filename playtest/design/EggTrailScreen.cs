using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Egg Trail, Easter's map page (<see cref="EggTrailLook"/>; the owner's word of 2026-12-25): the shared trail page over a spring meadow. A hare's
    /// prints run up the trail after each win, the egg they reach cracks open and gives its rewards, the golden egg waits at the trail's end.
    /// </summary>
    public sealed class EggTrailEvent : TrailEvent
    {
        private static readonly string Eggs = Decor("eggtrail-egg-"), Small = Decor(EggTrailSheet.EggtrailSmall), GoldSheet = Decor(EggTrailSheet.EggtrailGold), Sails = Decor(EggTrailSheet.EggtrailSails),
            Logo = Decor("eggtrail-logo"), Balloon = Decor("eggtrail-balloon");

        private static readonly string[] AllPictures = { Small, Sails, Logo, Balloon };

        private static readonly string[] GoldPictures = { GoldSheet };

        private static readonly string[][] EggPictures = MakeEggs();

        private static readonly (int Width, int Height) BalloonSize = (264, 420);

        /// <summary>The balloons over the map, one rising through each third beside the trail.</summary>
        private static readonly HeartWeekLook.Rise[] Balloons =
        {
            new HeartWeekLook.Rise(250f, 3300f, 930f, 170f, 24f, 0.15f), new HeartWeekLook.Rise(3350f, 6400f, 130f, 160f, 21f, 0.55f), new HeartWeekLook.Rise(6500f, 9300f, 950f, 170f, 23f, 0.35f),
        };

        public override TrailPlan Plan => TrailPlans.EggTrail;

        public override string FileName => "egg-trail.txt";

        public override TrailMap Map => EggTrailLook.Map;

        public override string TextPrefix => "eggtrail";

        public override TrailSlots Slots { get; } = new TrailSlots("ui.eggtrail");

        public override string BubbleKey => "event:easter";

        public override string BubblePicture => "bubble-easter";

        public override ProgressTint Tint => ProgressTints.Gold;

        public override ColorSet LevelSet => GardenLook.Orange;

        public override Rgba Sky => C.EggTrailSky;

        public override string StatsSet => "eggtrail";

        public override float FillDelay => EggTrailLook.WalkDelay;

        public override float FillSeconds => EggTrailLook.WalkSeconds;

        public override float GlideDelay(int stop) => EggTrailLook.Arrive + EggTrailLook.GoOn;

        public override float GlideSeconds => 1.5f;

        public override float GrandDelay => 0.45f;

        public override float GrandEnterSeconds => EggTrailLook.GoldForward + 0.35f;

        public override float GrandOpenSeconds => EggTrailLook.GoldBreaks + EggTrailLook.GoldButton + 0.45f;

        public override float StopReach => 0.8f;

        public override IReadOnlyList<string> Pictures => AllPictures;

        public override IReadOnlyList<string> StopPictures(int stop) => stop < EggPictures.Length ? EggPictures[stop] : Array.Empty<string>();

        public override IReadOnlyList<string> GrandPictures => GoldPictures;

        /// <summary>Whether the page draws picture <paramref name="name"/> well below its size (everything but the map): the phone keeps smaller copies of it.</summary>
        public static bool Shrinks(string name) => name.StartsWith(PainterBase.DecorPrefix + "eggtrail-", StringComparison.Ordinal) && !name.StartsWith(PainterBase.DecorPrefix + "eggtrail-map-", StringComparison.Ordinal);

        private static string[][] MakeEggs()
        {
            var eggs = new string[EggTrailSheet.Whole.Length][];
            for (int i = 0; i < eggs.Length; i++)
            {
                eggs[i] = new[] { Decor(EggTrailSheet.Whole[i].Sheet) };
            }

            return eggs;
        }

        // ------------------------------------------------------------------ cells

        private static string Sheet(in SheetCell cell) =>
            cell.Sheet == EggTrailSheet.EggtrailSmall ? Small : cell.Sheet == EggTrailSheet.EggtrailGold ? GoldSheet : cell.Sheet == EggTrailSheet.EggtrailSails ? Sails : EggPictures[cell.Sheet[^1] - '1'][0];

        /// <summary>A cell with its anchor at (x, y), <paramref name="unit"/> screen pixels a map pixel, turned about the anchor.</summary>
        private static void Cell(IPainter p, in SheetCell cell, float x, float y, float unit, float turn = 0f)
        {
            string sheet = Sheet(cell);
            if (!p.HasSprite(sheet))
            {
                return;
            }

            if (turn == 0f)
            {
                p.SpritePart(sheet, cell.Source, cell.At(x, y, unit));
                return;
            }

            p.PushRotate(turn, x, y);
            p.SpritePart(sheet, cell.Source, cell.At(x, y, unit));
            p.PopTransform();
        }

        /// <summary>A stop's egg on the screen: its middle, and the screen pixels a map pixel and an egg unit.</summary>
        private static (float X, float Y, float Unit, float EggUnit) Place(TrailRegions r, float view, int stop)
        {
            (float x, float up, float unit) = EggTrailLook.Egg(stop);
            return (TrailLook.ScreenX(r, x), TrailLook.ScreenY(r, view, up), r.Scale, r.Scale * unit);
        }

        // ------------------------------------------------------------------ the map

        public override TrailCamera Camera(TrailRegions r, TrailSession s, float now)
        {
            int stop = s.Cut.Reached(s.Wins) - 1;
            float since = s.SinceReached(now);
            if (!s.ReachedNew || stop < 0 || stop >= Map.Last || since > EggTrailLook.GoOn + 2f)
            {
                return TrailCamera.Still;
            }

            // The point that stays is the egg's own height and a little toward the screen's middle, so the page never shows past the map's side.
            since = now - (s.WonAt + FillDelay + FillSeconds);
            (float x, float y, _, _) = Place(r, s.View, stop);
            return TrailCamera.On(r.Screen, x + ((r.Screen.CenterX - x) * 0.2f), y - (60f * r.Scale), EggTrailLook.Zoom(since));
        }

        public override void DrawTrail(IPainter p, TrailRegions r, TrailSession s, float now)
        {
            p.Mark("ui.eggtrail.prints");
            float at = now - s.WonAt;
            for (int k = 0; k < EggTrailData.Prints.Length; k++)
            {
                float[] prints = EggTrailData.Prints[k];
                int count = prints.Length / 4, first = k == 0 ? 0 : s.Cut.Bound(k - 1), need = s.Cut.Bound(k) - first;
                int old = EggTrailLook.Trodden(count, s.WinsBefore - first, need), all = EggTrailLook.Trodden(count, s.Wins - first, need);
                for (int i = 0; i < all; i++)
                {
                    float x = TrailLook.ScreenX(r, prints[4 * i]), y = TrailLook.ScreenY(r, s.View, prints[(4 * i) + 1]);
                    if (y < -60f * r.Scale || y > r.Screen.Bottom + (60f * r.Scale))
                    {
                        continue;
                    }

                    float age = i < old ? 100f : at - EggTrailLook.Lands(i, old, all);
                    (float size, float alpha) = EggTrailLook.Print(age);
                    if (alpha <= 0f)
                    {
                        continue;
                    }

                    p.PushAlpha(alpha);
                    p.PushSquash(size, 0.86f * size, x, y);
                    Cell(p, EggTrailSheet.Paws[prints[(4 * i) + 3] < 0f ? 0 : 1], x, y, r.Scale, prints[(4 * i) + 2]);
                    p.PopTransform();
                    p.PopAlpha();
                    float puff = EggTrailLook.Puff(age);
                    if (puff < 1f)
                    {
                        for (int j = 0; j < 5; j++)
                        {
                            double a = Math.PI * (0.05d + (0.225d * j));
                            p.FillCircle(x + ((float)Math.Cos(a) * (14f + (30f * puff)) * r.Scale), y + ((7f - ((float)Math.Sin(a) * (5f + (22f * puff)))) * r.Scale), (4.5f + (6f * puff)) * r.Scale, C.EggTrailSand.WithAlpha(0.75f * (1f - puff)));
                        }
                    }
                }
            }
        }

        public override void DrawBehind(IPainter p, TrailRegions r, TrailSession s, float clock)
        {
            float mx = TrailLook.ScreenX(r, EggTrailData.MillX), my = TrailLook.ScreenY(r, s.View, EggTrailData.MillUp);
            if (my > -400f * r.Scale && my < r.Screen.Bottom + (400f * r.Scale))
            {
                p.Mark("ui.eggtrail.mill");
                Cell(p, EggTrailSheet.Sails, mx, my, r.Scale, (clock * EggTrailLook.SailsTurn) % 360f);
            }

            for (int i = 0; i < Balloons.Length; i++)
            {
                TrailPose b = HeartWeekLook.BalloonAt(Balloons[i], i, clock);
                TrailScreen.Pose(p, r, s.View, new TrailPose(b.X, b.Y, b.Width, b.Width * BalloonSize.Height / BalloonSize.Width, b.Degrees, b.Alpha), Balloon, "ui.eggtrail.balloon");
            }

            p.Mark("ui.eggtrail.butterfly");
            for (int i = 0; i < EggTrailLook.Butterflies; i++)
            {
                (float bx, float up, float turn, float open) = EggTrailLook.Butterfly(i, clock);
                float x = TrailLook.ScreenX(r, bx), y = TrailLook.ScreenY(r, s.View, up);
                if (y < -80f * r.Scale || y > r.Screen.Bottom + (80f * r.Scale))
                {
                    continue;
                }

                int kind = 3 * (i % 2);
                p.PushRotate(turn, x, y);
                p.PushSquash(open, 1f, x, y);
                Cell(p, EggTrailSheet.Butterflies[kind], x, y, r.Scale);
                Cell(p, EggTrailSheet.Butterflies[kind + 1], x, y, r.Scale);
                p.PopTransform();
                Cell(p, EggTrailSheet.Butterflies[kind + 2], x, y, r.Scale);
                p.PopTransform();
            }
        }

        // ------------------------------------------------------------------ the eggs

        public override void DrawStop(IPainter p, TrailRegions r, TrailSession s, in TrailStop stop)
        {
            (float x, float y, float unit, float egg) = Place(r, s.View, stop.Index);
            if (stop.Press != 1f)
            {
                p.PushTransform(0f, 0f, stop.Press, x, y + egg);
            }

            if (stop.Grand)
            {
                p.Mark("ui.eggtrail.golden");
                bool taken = stop.State == TrailStopState.Reached;
                if (!s.FinaleOn(s.Clock))
                {
                    if (taken)
                    {
                        // Back from its show: its check comes once it stands.
                        Golden(p, x, y, unit, egg, EggTrailLook.Opened, 0f, lit: false);
                        Check(p, stop.Box, s.CollectedAt == TrailSession.Never ? 1f : Motion.Back((s.Clock - s.CollectedAt - GrandBackSeconds) / 0.4f));
                    }
                    else
                    {
                        Cell(p, EggTrailSheet.GoldStanding, x, y, unit, stop.State == TrailStopState.Next ? EggTrailLook.Idle(stop.Clock).Turn * 0.35f : 0f);
                    }
                }
            }
            else
            {
                p.Mark("ui.eggtrail.egg");
                float open = stop.Since - EggTrailLook.Breaks;
                EggPose pose = stop.State == TrailStopState.Reached ? (stop.Since >= TrailStop.Settled ? EggTrailLook.Opened : EggTrailLook.Opening(stop.Since))
                    : stop.State == TrailStopState.Next ? EggTrailLook.Idle(stop.Clock) : default;
                if (open >= 0f && stop.Since < TrailStop.Settled)
                {
                    (float alpha, float size) = EggTrailLook.Light(open);
                    Light(p, x, y - (0.35f * egg), 5.6f * egg * size, alpha, open * 24f);
                }

                p.Mark("ui.eggtrail.egg");
                Egg(p, stop.Index, x, y, unit, egg, pose);
                if (stop.State == TrailStopState.Reached)
                {
                    Check(p, stop.Box, stop.Since >= TrailStop.Settled ? 1f : EggTrailLook.Check(open));
                }
            }

            if (stop.Press != 1f)
            {
                p.PopTransform();
            }
        }

        private static void Check(IPainter p, Box box, float size)
        {
            if (size > 0.02f)
            {
                float check = box.Height * 0.36f;
                Kit.CheckBadge(p, box.Right - (check * 0.62f), box.Bottom - (check * 0.5f), check * size);
            }
        }

        /// <summary>A stop's egg in its nest as <paramref name="pose"/> has it: whole with its crack, or open with its top flying or lying beside.</summary>
        private static void Egg(IPainter p, int k, float x, float y, float unit, float egg, EggPose pose)
        {
            Shade(p, x + (0.12f * egg), y + (0.93f * egg), 2.5f * egg);
            Cell(p, EggTrailSheet.NestBack, x, y, unit);
            float foot = y + (0.9f * egg);
            p.PushRotate(pose.Turn, x, foot);
            if (!pose.IsOpen)
            {
                Cell(p, EggTrailSheet.Whole[k], x, y, unit);
                Crack(p, x, y, egg, pose.Crack);
            }
            else
            {
                Cell(p, EggTrailSheet.Low[k], x, y, unit);
                Inside(p, x, y, egg, pose.Open, 1.55f);
                Cell(p, EggTrailSheet.Front[k], x, y, unit);
            }

            p.PopTransform();
            Cell(p, EggTrailSheet.NestFront, x, y, unit);
            if (pose.IsOpen)
            {
                EggPiece top = EggTrailLook.Top(pose.Open);
                float tx = x + (top.X * egg), ty = y - (top.Y * egg);
                if (pose.Open >= EggTrailLook.TopSeconds)
                {
                    Cell(p, EggTrailSheet.Rest[k], tx, ty, unit, top.Turn);
                }
                else
                {
                    Cell(p, EggTrailSheet.Fly[(k * EggTrailLook.Moments) + top.Moment], tx, ty, unit, top.Turn);
                }
            }
        }

        private static void Shade(IPainter p, float x, float y, float wide)
        {
            p.PushAlpha(0.5f);
            Cell(p, EggTrailSheet.Shade, x, y, wide / EggTrailSheet.Shade.Source.Width);
            p.PopAlpha();
        }

        /// <summary>The light standing in an open shell, between its far wall and its near one.</summary>
        private static void Inside(IPainter p, float x, float y, float egg, float open, float until)
        {
            (float alpha, float size) = EggTrailLook.Light(open, until);
            if (alpha > 0.01f)
            {
                p.PushAlpha(alpha);
                float w = 1.9f * size * egg;
                Cell(p, EggTrailSheet.Glow, x, y - (0.3f * egg), w / EggTrailSheet.Glow.Source.Width);
                p.PopAlpha();
            }
        }

        /// <summary>The crack running round the shell's near side, from the left.</summary>
        private static void Crack(IPainter p, float x, float y, float egg, float share)
        {
            float[] line = EggTrailData.Crack;
            int n = (line.Length / 2) - 1;
            for (int i = 0; i < n; i++)
            {
                float k = Math.Min(1f, (share * n) - i);
                if (k <= 0f)
                {
                    return;
                }

                float x0 = x + (line[2 * i] * egg), y0 = y - (line[(2 * i) + 1] * egg);
                float x1 = Motion.Mix(x0, x + (line[(2 * i) + 2] * egg), k), y1 = Motion.Mix(y0, y - (line[(2 * i) + 3] * egg), k);
                p.Line(x0, y0 + (0.020f * egg), x1, y1 + (0.020f * egg), 0.030f * egg, C.CreamFace);
                p.Line(x0, y0, x1, y1, 0.030f * egg, C.EggTrailCrack);
            }
        }

        public override void DrawAbove(IPainter p, TrailRegions r, TrailSession s, float now)
        {
            int k = s.Cut.Reached(s.Wins) - 1;
            float open = s.SinceReached(now) - EggTrailLook.Breaks;
            if (!s.ReachedNew || k < 0 || k >= Map.Last || open < 0f || open > EggTrailLook.Leave + 1.2f)
            {
                return;
            }

            (float x, float y, float unit, float egg) = Place(r, s.View, k);
            Burst(p, k, x, y, unit, egg, open, 40 + k, 1f);
            IReadOnlyList<RewardCards.Item> held = Held(p, s, k);
            TrailCamera camera = Camera(r, s, now);
            float side = EggTrailLook.RewardSize * egg;
            float lean = EggTrailLook.RowLean(held.Count, camera.X + ((x - camera.X) * camera.Zoom), r.Screen.Left + (16f * r.Scale), r.Screen.Right - (16f * r.Scale), egg * camera.Zoom);
            for (int i = 0; i < held.Count; i++)
            {
                EggPiece piece = EggTrailLook.Reward(i, held.Count, open, lean);
                Reward(p, held[i], x + (piece.X * egg), y - (piece.Y * egg), side, piece.Scale, piece.Alpha);
            }
        }

        /// <summary>Rays turning slowly behind a glow.</summary>
        private static void Light(IPainter p, float x, float y, float wide, float alpha, float turn)
        {
            if (alpha <= 0.01f)
            {
                return;
            }

            p.Mark("ui.eggtrail.light");
            p.PushAlpha(alpha);
            Cell(p, EggTrailSheet.Rays, x, y, wide / EggTrailSheet.Rays.Source.Width, turn);
            Cell(p, EggTrailSheet.Glow, x, y, 0.6f * wide / EggTrailSheet.Glow.Source.Width);
            p.PopAlpha();
        }

        /// <summary>The blossoms and the bits of the shell thrown out of egg <paramref name="k"/>.</summary>
        private static void Burst(IPainter p, int k, float x, float y, float unit, float egg, float open, int seed, float strength)
        {
            if (open > EggTrailLook.BurstSeconds + 0.2f)
            {
                return;
            }

            int blossoms = (int)(EggTrailLook.Blossoms * (strength > 1f ? 2.4f : 1f)), all = blossoms + EggTrailLook.Chips;
            for (int i = 0; i < all; i++)
            {
                EggPiece piece = EggTrailLook.Burst(seed, i, open, strength);
                if (piece.Alpha <= 0.01f)
                {
                    continue;
                }

                float px = x + (piece.X * egg), py = y - (piece.Y * egg);
                p.PushAlpha(piece.Alpha);
                Cell(p, i < blossoms ? EggTrailSheet.Blossoms[i % EggTrailSheet.Blossoms.Length] : EggTrailSheet.Chips[(k * 3) + (i % 3)], px, py, unit * piece.Scale, piece.Turn);
                p.PopAlpha();
            }
        }

        /// <summary>A reward out of an egg: its picture in a soft light, its count over its foot.</summary>
        private static void Reward(IPainter p, RewardCards.Item item, float x, float y, float side, float scale, float alpha)
        {
            if (alpha <= 0.01f)
            {
                return;
            }

            p.PushAlpha(alpha);
            p.PushTransform(0f, 0f, scale, x, y);
            Cell(p, EggTrailSheet.Glow, x, y, 1.7f * side / EggTrailSheet.Glow.Source.Width);
            Box icon = Box.FromCenter(x, y, side, side);
            item.Draw(p, icon);
            if (item.Count.Length > 0)
            {
                RewardCards.Count(p, item.Count, new Box(icon.Left - (0.15f * side), icon.Top + (0.68f * side), icon.Right + (0.15f * side), icon.Top + (1.08f * side)));
            }

            p.PopTransform();
            p.PopAlpha();
        }

        // ------------------------------------------------------------------ the bar, the button, the logo

        public override void DrawLogo(IPainter p, Box box)
        {
            if (p.HasSprite(Logo))
            {
                p.Mark("ui.eggtrail.logo");
                p.Sprite(Logo, box);
            }
        }

        public override void DrawStopIcon(IPainter p, int stop, Box box, bool grand)
        {
            SheetCell icon = EggTrailSheet.Icons[grand ? EggTrailSheet.Icons.Length - 1 : stop];
            float wide = box.Width * (grand ? 1.16f : 1.10f);
            Cell(p, icon, box.CenterX, box.CenterY, wide / icon.Source.Width);
        }

        public override float NumberAspect => 0.82f;

        /// <summary>The next level's number in an egg.</summary>
        public override void DrawNumber(IPainter p, Box box, string number)
        {
            p.Mark("ui.eggtrail.number");
            Oval(p, box, 1f, C.EggTrailInk);
            Oval(p, box, 0.86f, C.CreamFace);
            p.FillCircle(box.CenterX - (box.Width * 0.17f), box.CenterY - (box.Height * 0.20f), box.Width * 0.085f, Rgba.White.WithAlpha(0.9f));
            TypeStyle style = DesignTokens.Type.Button;
            p.Text(number, box.CenterX, box.CenterY + (box.Height * 0.05f), style, C.EggTrailInk, box.Width * 0.66f, box.Height * 0.42f / p.U(style.Size), TextLook.Plain(C.EggTrailInk));
        }

        private static readonly float[] OvalPoints = new float[96];

        /// <summary>An egg's outline in <paramref name="box"/>, <paramref name="share"/> of its size.</summary>
        private static void Oval(IPainter p, Box box, float share, Rgba color)
        {
            int n = OvalPoints.Length / 2;
            for (int i = 0; i < n; i++)
            {
                double a = 2d * Math.PI * i / n;
                float y = -(float)Math.Cos(a), x = (float)Math.Sin(a) * (1f + (0.18f * y)) * 0.95f;
                OvalPoints[2 * i] = box.CenterX + (x * box.Width / 2f * share);
                OvalPoints[(2 * i) + 1] = box.CenterY + (y * box.Height / 2f * share);
            }

            p.FillPolygon(OvalPoints, 0, n, color);
        }

        // ------------------------------------------------------------------ the golden egg

        /// <summary>The golden egg in its nest with its wings.</summary>
        private static void Golden(IPainter p, float x, float y, float unit, float egg, EggPose pose, float wing, bool lit)
        {
            Cell(p, EggTrailSheet.GoldNestBack, x, y, unit);
            float foot = y + (0.9f * egg), hub = y + (0.05f * egg);
            p.PushRotate(pose.Turn, x, foot);
            Cell(p, EggTrailSheet.Wings[0], x - (0.67f * egg), hub, unit, wing);
            Cell(p, EggTrailSheet.Wings[1], x + (0.67f * egg), hub, unit, -wing);
            if (!pose.IsOpen)
            {
                Cell(p, EggTrailSheet.Gold, x, y, unit);
                Crack(p, x, y, egg, pose.Crack);
            }
            else
            {
                Cell(p, EggTrailSheet.GoldLow, x, y, unit);
                if (lit)
                {
                    Inside(p, x, y, egg, pose.Open, 60f);
                }

                Cell(p, EggTrailSheet.GoldFront, x, y, unit);
            }

            p.PopTransform();
            Cell(p, EggTrailSheet.GoldNestFront, x, y, unit);
        }

        public override float Away(TrailSession s, float now) =>
            s.GrandAt == TrailSession.Never ? 0f : Motion.Glide(now, s.GrandAt, 0.45f) * (1f - Back(s, now));

        /// <summary>How far the golden egg has gone back to its stage after Collect (0–1).</summary>
        private float Back(TrailSession s, float now) => s.CollectedAt == TrailSession.Never ? 0f : Motion.Glide(now, s.CollectedAt, GrandBackSeconds);

        public override float GrandBackSeconds => 0.8f;

        public override void DrawFinale(IPainter p, DesignApp app, TrailRegions r, TrailSession s, float now, bool live)
        {
            p.Mark("ui.eggtrail.finale");
            Box screen = r.Screen, safe = r.Safe;
            float g = now - s.GrandAt, back = Back(s, now), near = EggTrailLook.Forward(g) * (1f - back), there = 1f - back;
            float tapped = s.GrandOpenAt == TrailSession.Never ? -1f : now - s.GrandOpenAt, open = tapped < 0f ? -1f : tapped - EggTrailLook.GoldBreaks;
            p.FillRect(screen, C.EggTrailDusk.WithAlpha(0.82f * near));
            (float x0, float y0, _, float egg0) = Place(r, s.View, Map.Last);
            (float gx, float gy, float large) = EggTrailLook.GoldPlace(safe);
            float w = safe.Width, h = safe.Height, x = Motion.Mix(x0, gx, near), y = Motion.Mix(y0, gy, near), egg = Motion.Mix(egg0, large, near), unit = egg / EggTrailData.GoldUnit;
            float mouth = y - (0.35f * egg);
            Light(p, x, mouth, 7.2f * egg, 0.62f * near, now * 9f);
            if (open >= 0f)
            {
                (float alpha, float size) = EggTrailLook.Light(open, 60f);
                Light(p, x, mouth, 6.4f * egg * size, alpha * near, -now * 7f);
            }

            EggPose pose = tapped < 0f ? EggTrailLook.GoldWaits(g) : EggTrailLook.GoldOpening(tapped);
            Golden(p, x, y, unit, egg, pose, EggTrailLook.Wing(g, open) * near, lit: near > 0.5f);
            if (open >= 0f)
            {
                EggPiece top = EggTrailLook.GoldTop(open);
                if (top.Alpha > 0f)
                {
                    Cell(p, EggTrailSheet.GoldFly[top.Moment], x + (top.X * egg), y - (top.Y * egg), unit, top.Turn);
                }

                Burst(p, 2, x, y, unit * 1.05f, egg, open, 7, 1.25f);
            }

            if (tapped < 0f)
            {
                float words = Motion.Back((g - EggTrailLook.GoldForward) / 0.4f) * (g > EggTrailLook.GoldForward ? 1f : 0f);
                Words(p, T("tap_open"), safe.CenterX, safe.Bottom - (0.085f * h), 0.036f * h, words, w);
                if (live && s.CanOpenGrand(now))
                {
                    p.Hit(screen, () => app.Sound.Play(s.OpenGrand(app.Now) ? SoundCue.Special : SoundCue.Refused));
                }

                Failed(p, s, now, safe.CenterX, safe.Bottom - (0.035f * h), w, h);
                return;
            }

            Opened(p, app, s, now, live, safe, x, mouth, open, there);
        }

        /// <summary>What the golden egg held: the coins and the boosters in a row over it, the avatars in the event's frame to pick one of, the words and Collect.</summary>
        private void Opened(IPainter p, DesignApp app, TrailSession s, float now, bool live, Box safe, float x0, float y0, float open, float there)
        {
            float w = safe.Width, h = safe.Height;
            MakeoverChest chest = ChestOf(s, Map.Last);
            IReadOnlyList<RewardCards.Item> held = Held(p, s, Map.Last);
            int plain = held.Count - (chest.Frame == null ? 0 : 1);
            for (int i = 0; i < plain; i++)
            {
                Box at = EggTrailLook.GoldReward(safe, i, plain);
                float a = open - 0.08f - (EggTrailLook.RewardEvery * i), k = Motion.Smooth(a / EggTrailLook.RewardRises);
                Reward(p, held[i], Motion.Mix(x0, at.CenterX, k), Motion.Mix(y0, at.CenterY, k) - (0.03f * h * (float)Math.Sin(Math.PI * k)) + (0.0028f * h * k * (float)Math.Sin((a * 2.6f) + i)), at.Width,
                    a <= 0f ? 0f : 0.16f + (0.84f * Motion.Back(a / 0.62f, 1.5f)), Motion.Clamp01(a / 0.1f) * there);
            }

            for (int i = 0; i < chest.Avatars.Count; i++)
            {
                float a = open - EggTrailLook.GoldAvatars - (0.22f * i);
                if (a <= 0f || AvatarCatalog.Get(chest.Avatars[i]) is not { } avatar)
                {
                    continue;
                }

                Box place = EggTrailLook.GoldAvatar(safe, i, chest.Avatars.Count);
                float k = Motion.Smooth(a / 0.62f), size = place.Width, x = Motion.Mix(x0, place.CenterX, k), y = Motion.Mix(y0, place.CenterY, k) - (0.04f * h * (float)Math.Sin(Math.PI * k));
                Box tile = Box.FromCenter(x, y, size, size);
                bool picked = s.Picked == i;
                p.PushAlpha(Motion.Clamp01(a / 0.1f) * there);
                p.PushTransform(0f, 0f, 0.15f + (0.85f * Motion.Back(a / 0.66f, 1.4f)), x, y);
                Cell(p, EggTrailSheet.Glow, x, y, 1.75f * size / EggTrailSheet.Glow.Source.Width);
                if (picked)
                {
                    p.FillRound(tile.Inset(-0.035f * size), 0.2f * size, C.ButtonPrimary);
                }

                p.Mark("ui.eggtrail.avatar");
                Kit.Avatar(p, tile, avatar, Frame(chest.Frame), null, null);
                p.PopTransform();
                if (picked)
                {
                    Kit.CheckBadge(p, tile.Right - (0.06f * size), tile.Bottom - (0.06f * size), 0.34f * size);
                }

                p.PopAlpha();
                if (live && there >= 1f && k >= 1f)
                {
                    int index = i;
                    p.Hit(tile, () => app.Sound.Play(s.Pick(index) ? SoundCue.Click : SoundCue.Refused));
                }
            }

            Words(p, T("complete"), safe.CenterX, safe.Top + (0.062f * h), 0.044f * h, Up(open, 0.5f) * there, w);
            if (chest.Avatars.Count > 0)
            {
                Words(p, T("pick"), safe.CenterX, safe.Top + (0.128f * h), 0.025f * h, Up(open, 1.7f) * there, w);
            }

            float button = Up(open, EggTrailLook.GoldButton) * there;
            if (button <= 0f)
            {
                return;
            }

            Box collect = EggTrailLook.GoldCollect(safe);
            Action? take = !live || !s.CanCollect(now) ? null : () =>
            {
                EventCredit? credit = s.Collect(app.Now);
                app.Sound.Play(credit == EventCredit.Credited || credit == EventCredit.Already ? SoundCue.Win : SoundCue.Refused);
            };
            p.PushTransform(0f, 0f, button, collect.CenterX, collect.CenterY);
            Kit.PrimaryButton(p, collect, T("collect"), take);
            p.PopTransform();
            Failed(p, s, now, safe.CenterX, collect.Bottom + (0.018f * h), w, h);
        }

        private static float Up(float open, float at) => open < at ? 0f : Motion.Back((open - at) / 0.42f);

        private Bloomlings.Client.Meta.Wardrobe.CosmeticItem? _frame;

        /// <summary>The event's frame as the avatar draws it.</summary>
        private Bloomlings.Client.Meta.Wardrobe.CosmeticItem? Frame(string? id) =>
            id == null ? null : _frame ??= new Bloomlings.Client.Meta.Wardrobe.CosmeticItem(id, Bloomlings.Client.Meta.Wardrobe.CosmeticKind.Frame, id, id.Substring(id.IndexOf('.') + 1), "#FFFFFF");

        private void Failed(IPainter p, TrailSession s, float now, float x, float y, float w, float h)
        {
            if (s.FailedAt != TrailSession.Never && now - s.FailedAt < 3f)
            {
                // A tap on the egg or on an avatar that could not be kept is simply made again; Collect has its own words.
                Words(p, T(s.CanCollect(now) ? "retry" : "retry_tap"), x, y, 0.018f * h, 1f, w);
            }
        }

        private static void Words(IPainter p, string text, float x, float y, float size, float scale, float room)
        {
            if (scale <= 0.01f)
            {
                return;
            }

            p.Mark("font.shop");
            p.PushTransform(0f, 0f, scale, x, y);
            TextLook look = NavigationSkin.TitleLetters;
            p.Text(text, x, y, NavigationSkin.Balance, look.FillTop, room * 0.94f, size / p.U(NavigationSkin.Balance.Size), look);
            p.PopTransform();
        }

        // ------------------------------------------------------------------ what happens once

        private float _heard = TrailSession.Never, _heardGold = TrailSession.Never;

        /// <summary>The sounds of a show, each once: an egg breaking, its rewards; the golden one breaking.</summary>
        public override void Tick(DesignApp app, TrailSession s, float now)
        {
            float broke = s.WonAt + FillDelay + FillSeconds + EggTrailLook.Breaks;
            if (s.ReachedNew && now >= broke && now < broke + 0.5f && _heard != s.WonAt)
            {
                _heard = s.WonAt;
                app.Sound.Play(SoundCue.Special);
            }

            if (s.GrandOpenAt != TrailSession.Never && now >= s.GrandOpenAt + EggTrailLook.GoldBreaks && now < s.GrandOpenAt + EggTrailLook.GoldBreaks + 0.5f && _heardGold != s.GrandOpenAt)
            {
                _heardGold = s.GrandOpenAt;
                app.Sound.Play(SoundCue.Win);
            }
        }

        public override void WarmPictures(IPainter p, TrailRegions r, TrailSession s)
        {
            float side = EggTrailLook.RewardSize * EggTrailData.Unit * r.Scale;
            var box = new Box(0f, 0f, side, side);
            foreach (RewardCards.Item item in Held(p, s, s.NextStop))
            {
                item.Draw(p, box);
            }
        }
    }
}
