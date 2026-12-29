using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Heart Week (the owner's word and pictures of 2026-12-15), the first trail event
    /// (<see cref="TrailEvent"/>): the Valentine series on the owner's map, its clouds drifting and its balloons rising and bobbing behind the
    /// chests, a chest on each landing (the next one glowing and hopping, the reached ones with the check, a tap shows its prizes in a soft
    /// bubble), the pink bar and the red Level button with the next level's number in a heart. What moves is the kit's
    /// <see cref="HeartWeekLook"/>.
    /// </summary>
    public class HeartWeekEvent : TrailEvent
    {
        private static readonly string s_chest = Decor(HeartWeekMap.Chest), s_grandChest = Decor(HeartWeekMap.GrandChest), s_logo = Decor(HeartWeekMap.Logo),
            s_balloon = Decor(HeartWeekMap.Balloon), s_hearts = Decor(HeartWeekMap.Hearts);

        private static readonly string[] s_clouds = Clouds();

        private static readonly string[] s_pictures = AllPictures();

        private static string[] Clouds()
        {
            var names = new string[HeartWeekMap.CloudSizes.Count];
            for (int i = 0; i < names.Length; i++)
            {
                names[i] = Decor(HeartWeekMap.Cloud(i));
            }

            return names;
        }

        private static string[] AllPictures()
        {
            var names = new List<string> { s_chest, s_grandChest, s_logo, s_balloon, s_hearts };
            names.AddRange(s_clouds);
            return names.ToArray();
        }

        public override TrailPlan Plan => TrailPlans.HeartWeek;

        public override string FileName => "heart-week.txt";

        public override TrailMap Map => HeartWeekMap.Map;

        public override string TextPrefix => "heartweek";

        public override TrailSlots Slots { get; } = new TrailSlots("ui.heartweek");

        public override string BubbleKey => "heartweek";

        /// <summary>The owner's winged chest ("the winged chest is the bubble icon").</summary>
        public override string BubblePicture => HeartWeekMap.Bubble;

        public override ProgressTint Tint => ProgressTints.Pink;

        public override ColorSet LevelSet => GardenLook.Red;

        public override string StatsSet => "heartweek";

        public override IReadOnlyList<string> Pictures => s_pictures;

        /// <summary>The tooltip's icons, in its own size.</summary>
        public override void WarmPictures(IPainter p, TrailRegions r, TrailSession s)
        {
            Box icon = HeartWeekLook.Tip(r, r.Level, 1).Icons[0];
            Kit.Petal(p, icon);
            foreach (string booster in new[] { "return", "shuffle", "extra_slot", "bloom_burst" })
            {
                Kit.BoosterIcon(p, booster, icon);
            }
        }

        /// <summary>The clouds drifting across, the hot-air balloons rising and the heart balloons bobbing, all slowly, behind the chests.</summary>
        public override void DrawBehind(IPainter p, TrailRegions r, TrailSession s, float clock)
        {
            foreach (HeartWeekLook.Cloud c in HeartWeekLook.Clouds)
            {
                TrailScreen.Pose(p, r, s.View, HeartWeekLook.CloudAt(c, clock), s_clouds[c.Picture], "ui.heartweek.cloud");
            }

            for (int i = 0; i < HeartWeekLook.Balloons.Count; i++)
            {
                TrailScreen.Pose(p, r, s.View, HeartWeekLook.BalloonAt(HeartWeekLook.Balloons[i], i, clock), s_balloon, "ui.heartweek.balloon");
            }

            for (int i = 0; i < HeartWeekLook.Hearts.Count; i++)
            {
                TrailScreen.Pose(p, r, s.View, HeartWeekLook.HeartsAt(i, clock), s_hearts, "ui.heartweek.hearts");
            }
        }

        /// <summary>A chest: a reached one with the check (popping as this win reaches it), the next one glowing, breathing and hopping, the others still.</summary>
        public override void DrawStop(IPainter p, TrailRegions r, TrailSession s, in TrailStop stop)
        {
            Box box = stop.Box;
            string sprite = stop.Grand ? s_grandChest : s_chest;
            p.Mark(stop.Grand ? "ui.heartweek.grand_chest" : "ui.heartweek.chest");
            bool reached = stop.State == TrailStopState.Reached;
            float scale = 1f, hop = 0f, glow = 0f;
            if (stop.State == TrailStopState.Next)
            {
                (scale, hop, glow) = HeartWeekLook.NextChest(stop.Clock);
            }
            else if (reached)
            {
                scale = HeartWeekLook.ReachedPop(stop.Since);
            }

            Box drawn = Box.FromCenter(box.CenterX, box.CenterY + (hop * box.Height), box.Width * scale, box.Height * scale);
            if (glow > 0.01f && p.HasSprite(sprite))
            {
                float spread = drawn.Width * 0.035f;
                for (int i = 0; i < 8; i++)
                {
                    double a = i * Math.PI / 4d;
                    p.SpriteTint(sprite, drawn.Offset((float)Math.Cos(a) * spread, (float)Math.Sin(a) * spread), C.CreamFace.WithAlpha(0.55f * glow));
                }
            }

            bool flip = r.Map.Stops[stop.Index].Flip;
            if (flip)
            {
                p.PushSquash(-1f, 1f, drawn.CenterX, drawn.CenterY);
            }

            if (p.HasSprite(sprite))
            {
                p.Sprite(sprite, drawn);
            }
            else
            {
                p.FillRound(drawn.Inset(drawn.Width * 0.12f), drawn.Height * 0.12f, C.ProgressPink);
            }

            if (flip)
            {
                p.PopTransform();
            }

            if (reached)
            {
                float check = box.Height * 0.42f;
                Kit.CheckBadge(p, box.Right - (check * 0.55f), box.Bottom - (check * 0.5f), check);
            }
        }

        /// <summary>The owner's "Heart Week" logo fitted in <paramref name="box"/> (the wooden sign with the title while it is missing).</summary>
        public override void DrawLogo(IPainter p, Box box)
        {
            if (p.HasSprite(s_logo))
            {
                p.Mark("ui.heartweek.logo");
                p.Sprite(s_logo, box);
            }
            else
            {
                Kit.WoodSign(p, Box.FromCenter(box.CenterX, box.CenterY, box.Width, box.Height * 0.62f), T("title"), DesignTokens.Type.Title, SignDecor.Ivy);
            }
        }

        protected override (int Tile, Box Piece) Way => (1, new Box(90f, 220f, 1010f, 1140f));

        /// <summary>A chest's picture as a checkpoint (the grand chest at the bar's end).</summary>
        public override void DrawStopIcon(IPainter p, int stop, Box box, bool grand)
        {
            string sprite = grand ? s_grandChest : s_chest;
            if (p.HasSprite(sprite))
            {
                p.Sprite(sprite, grand ? box.Inset(-box.Width * 0.08f) : box);
            }
            else
            {
                p.FillRound(box.Inset(box.Width * 0.12f), box.Height * 0.12f, C.ProgressPink);
            }
        }

        public override void DrawNumber(IPainter p, Box box, string number) => HeartWeekScreen.Heart(p, box, number);

        /// <summary>
        /// A chest's tooltip: a tap anywhere closes it; a soft cream bubble in a thin rose line (the owner's word of 2026-12-15: "softer, none or thinner and another colour") over the chest (under it near the bar) with
        /// its tail on the chest, the prizes as big icons with their amounts (stand-ins until the owner decides), the check
        /// once the chest is reached.
        /// </summary>
        public override void DrawTip(IPainter p, TrailRegions r, TrailSession s, float now)
        {
            int tip = s.Tip.Shown;
            if (tip < 0)
            {
                return;
            }

            int chest = s.StopOf(tip);

            p.Mark("ui.heartweek.tip");
            p.Hit(r.Screen, s.CloseTip);
            (HeartWeekPrize Prize, string Amount)[] prizes = Prizes(chest);
            HeartWeekTipRegions t = HeartWeekLook.Tip(r, TrailScreen.TipAnchor(r, s, tip, now), prizes.Length);
            Box b = t.Bubble;
            float tailY = t.Below ? b.Top : b.Bottom;
            p.PushTransform(0f, 0f, HeartWeekLook.TipPop(now - s.Tip.At), t.TailX, tailY + (t.Below ? -t.Tail / 2f : t.Tail / 2f));
            // A soft bubble (no wooden frame): its faint shadow, the tail with its thin line, the face over the tail's inner half
            // with its thin line, then the tail's face again inside its line so no line crosses where they meet.
            float radius = p.U(HeartWeekLook.TipRadius), line = p.U(HeartWeekLook.TipLine), drop = p.U(HeartWeekLook.TipShadowDrop);
            Rgba shadow = C.HeartWeekTipShadow.WithAlpha(HeartWeekLook.TipShadowAlpha);
            Rgba tailFace = t.Below ? C.HeartWeekTipTop : C.HeartWeekTipBottom;
            Box diamond = Box.FromCenter(t.TailX, tailY, t.Tail * 1.1f, t.Tail * 1.1f);
            p.FillRound(new Box(b.Left, b.Top + drop, b.Right, b.Bottom + drop), radius, shadow);
            p.PushRotate(45f, t.TailX, tailY);
            p.FillRound(diamond, p.U(5f), tailFace);
            p.StrokeRound(diamond, p.U(5f), line, C.HeartWeekTipLine);
            p.PopTransform();
            p.FillRoundGradient(b, radius, C.HeartWeekTipTop, C.HeartWeekTipBottom);
            p.StrokeRound(b, radius, line, C.HeartWeekTipLine);
            p.PushRotate(45f, t.TailX, tailY);
            Box inner = Box.FromCenter(t.TailX, tailY, (t.Tail * 1.1f) - (2f * line), (t.Tail * 1.1f) - (2f * line));
            p.FillRound(inner, p.U(4f), tailFace);
            p.PopTransform();
            p.Hit(b, s.CloseTip);
            for (int i = 0; i < prizes.Length; i++)
            {
                (HeartWeekPrize prize, string amount) = prizes[i];
                if (prize.Coins)
                {
                    Kit.Petal(p, t.Icons[i]);
                    ProfileGamePainter.Label(p, t.Texts[i], amount, ProfileGameDesign.Name, heightShare: .95f);
                }
                else
                {
                    Kit.BoosterIcon(p, prize.Booster!, t.Icons[i]);
                    ProfileGamePainter.Label(p, t.Texts[i], amount, ProfileGameDesign.Name, heightShare: .95f);
                }
            }

            if (chest < s.Game.Reached)
            {
                float check = t.Icons[0].Height * 0.45f;
                Kit.CheckBadge(p, b.Right - (check * 0.3f), b.Top + (check * 0.3f), check);
            }

            p.PopTransform();
        }

        private readonly (HeartWeekPrize Prize, string Amount)[]?[] _prizes = new (HeartWeekPrize, string)[]?[TrailPlans.HeartWeek.Stops];

        /// <summary>A chest's prizes with their amounts as the tooltip writes them, made once.</summary>
        private (HeartWeekPrize Prize, string Amount)[] Prizes(int chest)
        {
            if (_prizes[chest] == null)
            {
                var made = new List<(HeartWeekPrize, string)>();
                foreach (HeartWeekPrize prize in TrailLook.Prizes(Plan.Chests[chest]))
                {
                    made.Add((prize, prize.Coins ? NumberText.Group(prize.Amount) : PlaytestText.F("album.chest.count", prize.Amount)));
                }

                _prizes[chest] = made.ToArray();
            }

            return _prizes[chest]!;
        }
    }

    /// <summary>Heart Week's heart: the Level button's number in it, and its outline for Rooftop Romance's.</summary>
    public static class HeartWeekScreen
    {
        /// <summary>A white heart in a deep red outline with <paramref name="number"/> in red in its middle.</summary>
        public static void Heart(IPainter p, Box box, string number)
        {
            p.Mark("ui.heartweek.heart");
            float[] outline = HeartPoints(box, 1f);
            float[] face = HeartPoints(box, 0.84f);
            p.FillPolygon(outline, outline.Length / 2, C.ProgressRedDeep);
            p.FillPolygon(face, face.Length / 2, C.CreamFace);
            float[] shine = HeartPoints(Box.FromCenter(box.CenterX - (box.Width * 0.18f), box.CenterY - (box.Height * 0.2f), box.Width * 0.3f, box.Height * 0.24f), 1f);
            p.FillPolygon(shine, shine.Length / 2, Rgba.White.WithAlpha(0.65f));
            var look = TextLook.Plain(C.ProgressRedDeep);
            float scale = box.Height * (number.Length > 1 ? 0.4f : 0.48f) / p.U(T.Button.Size);
            p.Text(number, box.CenterX, box.CenterY - (box.Height * 0.04f), T.Button, C.ProgressRedDeep, box.Width * 0.62f, scale, look);
        }

        /// <summary>The heart's outline in <paramref name="box"/> (the classic curve), <paramref name="share"/> of its size about its middle.</summary>
        internal static float[] HeartPoints(Box box, float share)
        {
            const int n = 48;
            var points = new float[2 * n];
            float s = Math.Min(box.Width / 34f, box.Height / 31f) * share;
            for (int i = 0; i < n; i++)
            {
                double a = 2d * Math.PI * i / n;
                double sin = Math.Sin(a);
                double x = 16d * sin * sin * sin;
                double y = -((13d * Math.Cos(a)) - (5d * Math.Cos(2d * a)) - (2d * Math.Cos(3d * a)) - Math.Cos(4d * a));
                points[2 * i] = box.CenterX + ((float)x * s);
                points[(2 * i) + 1] = box.CenterY + ((float)(y - 2.5d) * s);
            }

            return points;
        }
    }
}
