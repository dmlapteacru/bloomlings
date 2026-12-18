using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The playtest's Heart Week (the owner's word of 2026-12-15): the season's levels (<see cref="Pack"/>, the Valentine
    /// series), the trail that splits them between the map's chests, the wins counted so far and what the page shows of them
    /// (the bar filling after a win, a chest reached popping, the map gliding to the next chest, a chest's tooltip). In memory
    /// only: a prototype, nothing is saved or paid.
    /// </summary>
    public sealed class HeartWeekSession
    {
        public HeartWeekSession(EventPack pack)
        {
            Pack = pack;
            Trail = new HeartWeekTrail(pack.Rounds.LevelCount, HeartWeekMap.ChestCount);
            Track = new CheckpointTrack(Trail.Chests, CheckpointTrack.DefaultWindow, keepReached: true);
        }

        public EventPack Pack { get; }

        public HeartWeekTrail Trail { get; }

        /// <summary>The bar's checkpoints: a chest each, the grand chest the final prize.</summary>
        public CheckpointTrack Track { get; }

        /// <summary>The levels won, in order.</summary>
        public int Wins { get; private set; }

        /// <summary>The wins before the last one counted (the bar fills from there when the page comes back).</summary>
        public int WinsBefore { get; private set; }

        /// <summary>When the page came back after a counted win (its fill, pop and glide run from there); far back when none.</summary>
        public float WonAt { get; private set; } = -100f;

        /// <summary>Whether a win was counted in a level and the page has not shown it yet.</summary>
        private bool _pending;

        /// <summary>The map's height (its pixels from the bottom) at the screen's bottom; NaN until the page first draws.</summary>
        public float View { get; set; } = float.NaN;

        /// <summary>The chest the page puts in view when it draws first (<see cref="HeartWeekLook.Focus"/>).</summary>
        public int FocusChest { get; private set; }

        /// <summary>The chest the view glides to (−1: none), from when, and from where (NaN until the glide starts).</summary>
        public int GlideChest { get; private set; } = -1;

        public float GlideAt { get; private set; }

        public float GlideFrom { get; set; } = float.NaN;

        /// <summary>The chest whose tooltip is open (null: none) and when it opened.</summary>
        public int? Tip { get; private set; }

        public float TipAt { get; private set; }

        /// <summary>When the page last opened (its motion's clock).</summary>
        public float OpenedAt { get; private set; }

        /// <summary>The next chest on the road (the grand chest once every chest is reached).</summary>
        public int NextChest => Math.Min(Trail.Chests - 1, Trail.Reached(Wins));

        /// <summary>Whether this win's animation reached a chest.</summary>
        public bool ReachedNew => Trail.Reached(Wins) > Trail.Reached(WinsBefore);

        /// <summary>Opened from Home: the next chest in view, nothing moving.</summary>
        public void Opened(float now)
        {
            OpenedAt = now;
            View = float.NaN;
            FocusChest = NextChest;
            GlideChest = -1;
            Tip = null;
            if (!_pending)
            {
                WinsBefore = Wins;
                WonAt = -100f;
            }
            else
            {
                Returned(now);
            }
        }

        /// <summary>Back from a level: a win counted there fills the bar, and a chest it reached pops and the map glides on.</summary>
        public void Returned(float now)
        {
            OpenedAt = now;
            View = float.NaN;
            Tip = null;
            GlideChest = -1;
            if (!_pending)
            {
                FocusChest = NextChest;
                return;
            }

            _pending = false;
            ShowWin(now);
            FocusChest = Math.Min(Trail.Chests - 1, Trail.Reached(WinsBefore));
        }

        /// <summary>Level <paramref name="index"/> won (1-based): counted when it is the next one.</summary>
        public void Won(int index)
        {
            if (index == Wins + 1 && Wins < Trail.Levels)
            {
                WinsBefore = Wins;
                Wins++;
                _pending = true;
            }
        }

        /// <summary>The test button: one more win at once, shown on the page as a level's would be.</summary>
        public void AddWin(float now)
        {
            if (Wins >= Trail.Levels)
            {
                return;
            }

            WinsBefore = Wins;
            Wins++;
            Tip = null;
            ShowWin(now);
        }

        /// <summary>The test button once every level is won: the trail from its start.</summary>
        public void Reset(float now)
        {
            Wins = 0;
            WinsBefore = 0;
            WonAt = -100f;
            _pending = false;
            Tip = null;
            GlideFrom = float.NaN;
            GlideAt = now;
            GlideChest = 0;
        }

        /// <summary>Starts this win's fill on the page, and when it reached a chest the glide to the next one after its pop.</summary>
        private void ShowWin(float now)
        {
            WonAt = now;
            if (ReachedNew)
            {
                GlideChest = NextChest;
                GlideAt = now + HeartWeekLook.GlideDelay;
                GlideFrom = float.NaN;
            }
        }

        /// <summary>A tap on chest <paramref name="chest"/>: its tooltip opens, or closes when it is open.</summary>
        public void ToggleTip(int chest, float now)
        {
            Tip = Tip == chest ? (int?)null : chest;
            TipAt = now;
        }

        public void CloseTip() => Tip = null;

        /// <summary>A drag: the map follows the finger (positive <paramref name="dy"/> down shows what is above), any glide stops.</summary>
        public void Scroll(HeartWeekRegions r, float dy)
        {
            GlideChest = -1;
            View = HeartWeekLook.Clamp(r, (float.IsNaN(View) ? 0f : View) + (dy / r.Scale));
        }

        /// <summary>The bar's progress now: the wins before, growing to the wins after over the fill after a win.</summary>
        public float ShownProgress(float now)
        {
            float t = HeartWeekLook.Ease(now - WonAt, HeartWeekLook.FillDelay, HeartWeekLook.FillSeconds);
            float from = Trail.Progress(WinsBefore), to = Trail.Progress(Wins);
            return from + ((to - from) * t);
        }

        /// <summary>The seconds since this win's chest was reached (at the fill's end), negative before or when it reached none.</summary>
        public float SinceReached(float now) => ReachedNew ? now - (WonAt + HeartWeekLook.FillDelay + HeartWeekLook.FillSeconds) : -1f;
    }

    /// <summary>
    /// Heart Week's map page (<see cref="HeartWeekLook"/>; the owner's word and pictures of 2026-12-15, after Squeeze Pop's Rail
    /// Rush map): the owner's map across the screen's width, scrolled with a finger, its clouds drifting and its balloons
    /// rising and bobbing behind the chests, a chest on each landing (the next one glowing and hopping, the reached ones with
    /// the check, a tap shows its prizes); over it the header (the info button opening its explainer, the owner's logo, the
    /// time left, the close), the pink checkpoint bar (the wins toward the next chest on its plaque, the grand chest at its
    /// end) and the test button; on the page's bottom the red Level button with the next level's number in a heart.
    /// </summary>
    public static class HeartWeekScreen
    {
        /// <summary>The top tile's rows (its own pixels) stretched up as the sky above the map's top.</summary>
        private const float SkyRows = 3f;

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            HeartWeekSession? s = app.HeartWeek;
            if (s == null)
            {
                return;
            }

            p.Mark("ui.heartweek");
            float now = app.Now;
            Box screen = new Box(0f, 0f, p.Width, p.Height);
            p.Hit(screen, () => { });
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            HeartWeekRegions r = HeartWeekLook.Page(screen, safe, p.U(1f));
            if (float.IsNaN(s.View))
            {
                s.View = HeartWeekLook.Focus(r, s.FocusChest);
            }

            Glide(s, r, now);
            float t = now - s.OpenedAt;
            Map(p, r, s.View);
            Motion(p, r, s.View, t);
            Chests(p, app, r, s, now, t);
            if (!app.DrawingCovered)
            {
                p.VerticalScroll(screen, dy => s.Scroll(r, dy));
            }

            Header(p, app, r, s, now);
            LevelButton(p, app, r, s);
            bool done = s.Trail.Done(s.Wins);
            Kit.SecondaryButton(p, r.Test, PlaytestText.T(done ? "heartweek.reset" : "heartweek.test"), app.DrawingCovered ? (Action?)null : () =>
            {
                if (s.Trail.Done(s.Wins))
                {
                    s.Reset(app.Now);
                }
                else
                {
                    s.AddWin(app.Now);
                }
            });
            if (s.Tip is int tip && !app.DrawingCovered)
            {
                Tip(p, r, s, tip, now);
            }
        }

        /// <summary>The view gliding to the next chest after a win reached one (eased; a drag stops it).</summary>
        private static void Glide(HeartWeekSession s, HeartWeekRegions r, float now)
        {
            if (s.GlideChest < 0 || now < s.GlideAt)
            {
                return;
            }

            if (float.IsNaN(s.GlideFrom))
            {
                s.GlideFrom = s.View;
            }

            float k = HeartWeekLook.Ease(now - s.GlideAt, 0f, HeartWeekLook.GlideSeconds);
            float to = HeartWeekLook.Focus(r, s.GlideChest);
            s.View = s.GlideFrom + ((to - s.GlideFrom) * k);
            if (k >= 1f)
            {
                s.Scroll(r, 0f);
            }
        }

        /// <summary>
        /// The owner's map: the tiles in view, one under the other (a pixel's overlap, so no seam shows); above the map's top (the
        /// view risen past it for the grand chest) the top tile's first rows stretched up, so its sky goes on; a plain sky while
        /// they are missing.
        /// </summary>
        private static void Map(IPainter p, HeartWeekRegions r, float view)
        {
            p.Mark("ui.heartweek.map");
            p.FillRect(r.Screen, C.ProgressBlueTop);
            Box first = HeartWeekLook.TileBox(r, view, 0);
            string top = PainterBase.DecorPrefix + HeartWeekMap.Tile(0);
            if (first.Top > r.Screen.Top && p.HasSprite(top))
            {
                p.SpritePart(top, new Box(0f, 0f, HeartWeekMap.Width, SkyRows), new Box(first.Left, r.Screen.Top, first.Right, first.Top + 1f));
            }

            for (int i = 0; i < HeartWeekMap.Tiles; i++)
            {
                Box tile = HeartWeekLook.TileBox(r, view, i);
                if (tile.Bottom < r.Screen.Top || tile.Top > r.Screen.Bottom)
                {
                    continue;
                }

                string name = PainterBase.DecorPrefix + HeartWeekMap.Tile(i);
                if (p.HasSprite(name))
                {
                    p.Sprite(name, new Box(tile.Left, tile.Top, tile.Right, tile.Bottom + 1f));
                }
            }
        }

        /// <summary>The clouds drifting across, the hot-air balloons rising and the heart balloons bobbing, all slowly, behind the chests.</summary>
        private static void Motion(IPainter p, HeartWeekRegions r, float view, float t)
        {
            foreach (HeartWeekLook.Cloud c in HeartWeekLook.Clouds)
            {
                Pose(p, r, view, HeartWeekLook.CloudAt(c, t), PainterBase.DecorPrefix + HeartWeekMap.Cloud(c.Picture), "ui.heartweek.cloud");
            }

            for (int i = 0; i < HeartWeekLook.Balloons.Count; i++)
            {
                Pose(p, r, view, HeartWeekLook.BalloonAt(HeartWeekLook.Balloons[i], i, t), PainterBase.DecorPrefix + HeartWeekMap.Balloon, "ui.heartweek.balloon");
            }

            for (int i = 0; i < HeartWeekLook.Hearts.Count; i++)
            {
                Pose(p, r, view, HeartWeekLook.HeartsAt(i, t), PainterBase.DecorPrefix + HeartWeekMap.Hearts, "ui.heartweek.hearts");
            }
        }

        /// <summary>A moving picture at its pose, when it is on the screen and its picture is in the build.</summary>
        private static void Pose(IPainter p, HeartWeekRegions r, float view, HeartWeekPose pose, string sprite, string slot)
        {
            if (pose.Alpha <= 0.01f || !p.HasSprite(sprite))
            {
                return;
            }

            float cx = HeartWeekLook.ScreenX(r, pose.X), cy = HeartWeekLook.ScreenY(r, view, pose.Y);
            float w = pose.Width * r.Scale, h = pose.Height * r.Scale;
            if (cy + h < r.Screen.Top || cy - h > r.Screen.Bottom)
            {
                return;
            }

            p.Mark(slot);
            p.PushAlpha(pose.Alpha);
            p.PushRotate(pose.Degrees, cx, cy);
            p.Sprite(sprite, Box.FromCenter(cx, cy, w, h));
            p.PopTransform();
            p.PopAlpha();
        }

        /// <summary>
        /// The chests on their landings: the reached ones with the check (one reached by this win only once the bar's fill gets
        /// there, popping), the next one glowing, breathing and hopping, the others still; a tap opens a chest's tooltip.
        /// </summary>
        private static void Chests(IPainter p, DesignApp app, HeartWeekRegions r, HeartWeekSession s, float now, float t)
        {
            int last = HeartWeekMap.ChestCount - 1;
            float sinceReached = s.SinceReached(now);
            int reached = s.Trail.Reached(s.ReachedNew && sinceReached < 0f ? s.WinsBefore : s.Wins);
            int next = Math.Min(last, reached);
            for (int k = 0; k <= last; k++)
            {
                Box box = HeartWeekLook.ChestBox(r, s.View, k);
                if (box.Bottom < r.Screen.Top || box.Top > r.Screen.Bottom)
                {
                    continue;
                }

                bool grand = k == last;
                string sprite = PainterBase.DecorPrefix + (grand ? HeartWeekMap.GrandChest : HeartWeekMap.Chest);
                p.Mark(grand ? "ui.heartweek.grand_chest" : "ui.heartweek.chest");
                float scale = 1f, hop = 0f, glow = 0f;
                if (k == next && k >= reached)
                {
                    (scale, hop, glow) = HeartWeekLook.NextChest(t);
                }
                else if (k == reached - 1 && s.ReachedNew)
                {
                    scale = HeartWeekLook.ReachedPop(sinceReached);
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

                if (HeartWeekMap.Chests[k].Flip)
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

                if (HeartWeekMap.Chests[k].Flip)
                {
                    p.PopTransform();
                }

                if (k < reached)
                {
                    float check = box.Height * 0.42f;
                    Kit.CheckBadge(p, box.Right - (check * 0.55f), box.Bottom - (check * 0.5f), check);
                }

                Box touch = Kit.Touch(p, box);
                if (!app.DrawingCovered && touch.Within(HeartWeekLook.MapArea(r)))
                {
                    int chest = k;
                    p.Hit(touch, () => s.ToggleTip(chest, app.Now));
                }
            }
        }

        /// <summary>
        /// The header: the owner's blue info button at the top left (the page's explainer), the round close at the top right,
        /// the owner's logo between them, the time left on a pill at its foot, and the pink bar under them.
        /// </summary>
        private static void Header(IPainter p, DesignApp app, HeartWeekRegions r, HeartWeekSession s, float now)
        {
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, app.DrawingCovered ? (Action?)null : () => app.OpenExplainer(pp => Guide(pp, app)));
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", app.CardClose);
            DrawLogo(p, r.Logo);
            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(HeartWeekLook.EndsAt(app.LocalNow) - app.LocalNow), prefix: false);
            Bar(p, r, s, now);
        }

        /// <summary>The owner's "Heart Week" logo fitted in <paramref name="box"/> (the wooden sign with the title while it is missing).</summary>
        private static void DrawLogo(IPainter p, Box box)
        {
            string logo = PainterBase.DecorPrefix + HeartWeekMap.Logo;
            if (p.HasSprite(logo))
            {
                p.Mark("ui.heartweek.logo");
                p.Sprite(logo, box);
            }
            else
            {
                Kit.WoodSign(p, Box.FromCenter(box.CenterX, box.CenterY, box.Width, box.Height * 0.62f), PlaytestText.T("heartweek.title"), T.Title, SignDecor.Ivy);
            }
        }

        /// <summary>
        /// The bar (the owner's word: "the wins to the next chest, and at the bar's end the main chest"): the game's checkpoint
        /// bar in pink, the chests as its checkpoints (three at a time, the last reached one first with its check, scrolling left
        /// as the next one is reached), the grand chest fixed at its end, the wins toward the next chest on its plaque ("2/5").
        /// After a win the fill grows; a chest it reaches pops, then the window scrolls.
        /// </summary>
        private static void Bar(IPainter p, HeartWeekRegions r, HeartWeekSession s, float now)
        {
            float progress = s.ShownProgress(now);
            float since = s.SinceReached(now);
            bool filled = HeartWeekLook.Ease(now - s.WonAt, HeartWeekLook.FillDelay, HeartWeekLook.FillSeconds) >= 1f;
            (int done, int need) = s.Trail.Toward(filled ? s.Wins : s.WinsBefore);
            var state = new ProgressBarState
            {
                Tint = ProgressTints.Pink,
                Label = ProgressLabel.Plaque,
                Text = PlaytestText.F("heartweek.count", done, need),
                Track = s.Track,
                Progress = progress,
                SinceReached = since,
            };
            state.Offset = s.Track.Offset(state.Reached, since >= 0f ? since : 1000f);
            ProgressBars.Draw(p, r.Bar, state, "heartweek.bar", (pp, k, box) => ChestIcon(pp, k, box, k == s.Track.Final));
        }

        /// <summary>A chest's picture as a checkpoint (the grand chest at the bar's end).</summary>
        private static void ChestIcon(IPainter p, int chest, Box box, bool grand)
        {
            string sprite = PainterBase.DecorPrefix + (grand ? HeartWeekMap.GrandChest : HeartWeekMap.Chest);
            if (p.HasSprite(sprite))
            {
                p.Sprite(sprite, grand ? box.Inset(-box.Width * 0.08f) : box);
            }
            else
            {
                p.FillRound(box.Inset(box.Width * 0.12f), box.Height * 0.12f, C.ProgressPink);
            }
        }

        /// <summary>
        /// The red Level button (the owner's word: "the Level 1 button and so on, the 1 in a heart; the button is red"): "Level"
        /// and the next level's number in a white heart, raised on the plate as every button; "Completed!" greyed once all are
        /// won.
        /// </summary>
        private static void LevelButton(IPainter p, DesignApp app, HeartWeekRegions r, HeartWeekSession s)
        {
            p.Mark("ui.heartweek.level");
            if (s.Trail.Done(s.Wins))
            {
                Kit.PrimaryButton(p, r.Level, PlaytestText.T("heartweek.done"), null, set: GardenLook.Red);
                return;
            }

            bool enabled = !app.DrawingCovered;
            Box box = r.Level;
            float depth = Kit.Press(p, box, enabled);
            bool breathing = depth == 0f && enabled;
            if (breathing)
            {
                p.PushTransform(0f, 0f, GardenLook.Breathe(p.Now), box.CenterX, box.CenterY);
            }

            Kit.Squash(p, box, depth);
            ColorSet red = GardenLook.Red;
            Box f = Kit.RaisedButton(p, box, red, 0.5f, depth, gloss: true);
            TextLook look = TextLook.OnGloss(red);
            string label = PlaytestText.T("heartweek.level");
            string number = NumberText.Group(s.Trail.NextLevel(s.Wins));
            float heart = f.Height * 0.98f;
            float textW = p.MeasureText(label, T.Button);
            float gap = f.Height * 0.16f;
            float k = Math.Min(1f, (f.Width - (f.Height * 0.9f) - heart - gap) / Math.Max(1f, textW));
            float start = f.CenterX - (((textW * k) + gap + heart) / 2f);
            p.Text(label, start + (textW * k / 2f), f.CenterY, T.Button, C.TextOnColor, sizeScale: k, look: look);
            Box heartBox = Box.FromCenter(start + (textW * k) + gap + (heart / 2f), f.CenterY + (f.Height * 0.02f), heart, heart);
            Heart(p, heartBox, number);
            p.PopTransform();
            if (breathing)
            {
                p.PopTransform();
            }

            if (enabled)
            {
                p.Hit(Kit.Touch(p, box), app.PlayHeartWeek);
            }
        }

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

        /// <summary>
        /// A chest's tooltip: a tap anywhere closes it; a soft cream bubble in a thin rose line (the owner's word of 2026-12-15: "softer, none or thinner and another colour") over the chest (under it near the bar) with
        /// its tail on the chest, the prizes as big icons with their amounts (stand-ins until the owner decides), the check
        /// once the chest is reached.
        /// </summary>
        private static void Tip(IPainter p, HeartWeekRegions r, HeartWeekSession s, int chest, float now)
        {
            p.Mark("ui.heartweek.tip");
            p.Hit(r.Screen, s.CloseTip);
            Box chestBox = HeartWeekLook.ChestBox(r, s.View, chest);
            IReadOnlyList<HeartWeekPrize> prizes = HeartWeekLook.Prizes(chest, s.Trail.Chests);
            HeartWeekTipRegions t = HeartWeekLook.Tip(r, chestBox, prizes.Count);
            Box b = t.Bubble;
            float tailY = t.Below ? b.Top : b.Bottom;
            p.PushTransform(0f, 0f, HeartWeekLook.TipPop(now - s.TipAt), t.TailX, tailY + (t.Below ? -t.Tail / 2f : t.Tail / 2f));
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
            for (int i = 0; i < prizes.Count; i++)
            {
                HeartWeekPrize prize = prizes[i];
                if (prize.Coins)
                {
                    Kit.Petal(p, t.Icons[i]);
                    ProfileGamePainter.Label(p, t.Texts[i], NumberText.Group(prize.Amount), ProfileGameDesign.Name, heightShare: .95f);
                }
                else
                {
                    Kit.BoosterIcon(p, prize.Booster!, t.Icons[i]);
                    ProfileGamePainter.Label(p, t.Texts[i], PlaytestText.F("album.chest.count", prize.Amount), ProfileGameDesign.Name, heightShare: .95f);
                }
            }

            if (chest < s.Trail.Reached(s.Wins))
            {
                float check = t.Icons[0].Height * 0.45f;
                Kit.CheckBadge(p, b.Right - (check * 0.3f), b.Top + (check * 0.3f), check);
            }

            p.PopTransform();
        }

        /// <summary>
        /// Heart Week's explainer (the owner's word of 2026-12-15: the (i) that shows how a screen works): the logo bright; the
        /// bar lit, its caption under it (win levels to fill it); the next chest lit, its caption beside it (a chest's prizes, tap
        /// to see them); the red button lit, its caption over it (play the next level); "Tap to continue" between.
        /// </summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            HeartWeekSession s = app.HeartWeek!;
            float u = p.U(1f);
            Box screen = new Box(0f, 0f, p.Width, p.Height);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            HeartWeekRegions r = HeartWeekLook.Page(screen, safe, u);
            var ex = new Explainer { Logo = DrawLogo, LogoBox = r.Logo };
            float margin = p.U(ExplainerLook.MarginUnits);

            var bar = new ExplainItem(PlaytestText.T("heartweek.explain.bar")) { CaptionUnits = 46f };
            (_, float barLine, Box barBlock) = Explainers.Caption(p, bar);
            float barY = r.Test.Bottom + p.U(34f) + barLine;
            bar.At(safe.Left + margin + (barBlock.Width / 2f), barY)
                .Spot(r.Bar, 8f, (r.Bar.Height / 2f / u) + 8f)
                .ArrowTo(r.Bar, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.35f, 0.3f);
            ex.Items.Add(bar);

            Box chest = HeartWeekLook.ChestBox(r, s.View, s.NextChest);
            var tip = new ExplainItem(PlaytestText.T("heartweek.explain.chest")) { CaptionUnits = 44f };
            (_, float tipLine, Box tipBlock) = Explainers.Caption(p, tip);
            bool chestLeft = chest.CenterX < safe.CenterX;
            float tipX = chestLeft ? safe.Right - margin - (tipBlock.Width / 2f) : safe.Left + margin + (tipBlock.Width / 2f);
            float tipY = Math.Max(barY + (2.6f * barLine) + tipLine, chest.CenterY - (chest.Height * 0.9f));
            tip.At(tipX, tipY)
                .Spot(chest, 10f, 40f)
                .ArrowTo(chest, chestLeft ? ExplainerEdge.Right : ExplainerEdge.Left, ExplainerEdge.Bottom, 0.45f, 0.25f);
            ex.Items.Add(tip);

            // The Level button's caption over the button; when the next chest stands there (the first one, low on the map), beside
            // it under the chest's caption, on the same side.
            var level = new ExplainItem(PlaytestText.T("heartweek.explain.level")) { CaptionUnits = 46f };
            (_, float levelLine, Box levelBlock) = Explainers.Caption(p, level);
            float levelX = safe.CenterX, levelY = r.Level.Top - p.U(80f) - levelLine, along = 0.3f;
            if (chest.Bottom > levelY - levelLine - p.U(12f))
            {
                levelX = chestLeft ? safe.Right - margin - (levelBlock.Width / 2f) : safe.Left + margin + (levelBlock.Width / 2f);
                levelY = Math.Max(tipY + tipLine + p.U(110f), chest.CenterY) + levelLine;
                along = chestLeft ? 0.85f : 0.15f;
            }

            level.At(levelX, levelY)
                .Spot(r.Level, 10f, (r.Level.Height / 2f / u) + 10f)
                .ArrowTo(r.Level, ExplainerEdge.Top, ExplainerEdge.Bottom, along, 0.2f);
            ex.Items.Add(level);

            // "Tap to continue" in the middle of the widest free band between the bar and the button.
            var taken = new List<(float Top, float Bottom)>
            {
                (barY - barLine, barY + barLine),
                (tipY - tipLine, tipY + tipLine),
                (chest.Top, chest.Bottom),
                (levelY - levelLine, levelY + levelLine),
            };
            taken.Sort((a, b) => a.Top.CompareTo(b.Top));
            float from = r.Test.Bottom, best = -1f;
            ex.TapY = (r.Test.Bottom + r.Level.Top) / 2f;
            foreach ((float top, float bottom) in taken)
            {
                if (top - from > best)
                {
                    best = top - from;
                    ex.TapY = (from + top) / 2f;
                }

                from = Math.Max(from, bottom);
            }

            if (r.Level.Top - from > best)
            {
                ex.TapY = (from + r.Level.Top) / 2f;
            }

            return ex;
        }
    }
}
