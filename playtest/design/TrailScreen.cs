using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// A trail event's map page (<see cref="TrailLook"/>, <see cref="TrailEvent"/>; the owner's word and pictures of 2026-12-15 on Heart
    /// Week): the event's map across the screen's width, scrolled with a finger, what moves over it, a
    /// stop on each landing (a tap shows what it holds); over it the header (the info button opening its explainer, the logo, the time
    /// left, the close), the checkpoint bar (the wins toward the next stop on its plaque, the grand one at its end) and the test button; on
    /// the page's bottom the Level button with the next level's number. A grand stop that waits comes forward over it all.
    /// It never makes the phone wait: a page of new pictures is held back once, when it opens (and coming back from a won level not even then,
    /// its pictures are asked for while the board clears); from its first whole frame on everything is drawn in passing, and what it may show next
    /// is asked for ahead: the neighbouring tiles, the stops a screen away, the event's own pictures (<see cref="TrailEvent.Pictures"/>).
    /// </summary>
    public static class TrailScreen
    {
        /// <summary>The top tile's rows (its own pixels) stretched up as the sky above the map's top.</summary>
        private const float SkyRows = 3f;

        /// <summary>The page's regions on this screen.</summary>
        public static TrailRegions Regions(IPainter p, TrailEvent e) =>
            TrailLook.Page(e.Map, new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));

        /// <summary>The open event's page (<see cref="DesignApp.Trail"/>).</summary>
        public static void Draw(IPainter p, DesignApp app)
        {
            TrailSession? s = app.Trail;
            if (s == null)
            {
                return;
            }

            TrailRegions r = Regions(p, s.Event);
            float now = app.Now;
            bool uncovered = !app.DrawingCovered;
            s.Tick(r, now);
            s.Event.Tick(app, s, now);
            if (s.Whole)
            {
                Transient(p, () => Paint(p, app, r, s, now, uncovered));
            }
            else
            {
                Paint(p, app, r, s, now, uncovered);
            }

            Ask(p, r, s);
            if (s.Whole && s.Warmed <= Rehearsals && (s.Warmed == 0 || GrandNear(s)) && p is IPictureWarmer { WarmsPictures: true } warmer)
            {
                // Once the page stands: what a tap or the next win brings is made meanwhile, a part of it a frame.
                Warm(p, app, r, s, now, warmer, s.Warmed++);
            }
        }

        /// <summary>Part <paramref name="step"/> of what is made ahead: first what the page may show, then the grand stop's show, a moment of it each.</summary>
        private static void Warm(IPainter p, DesignApp app, TrailRegions r, TrailSession s, float now, IPictureWarmer warmer, int step) => warmer.Warm(() =>
        {
            if (step > 0)
            {
                Rehearse(p, app, r, s, now, step - 1);
                return;
            }

            s.Event.WarmPictures(p, r, s);
            if (s.Wins >= s.Cut.Levels - 1)
            {
                Kit.PrimaryButton(p, r.Level, s.Event.T("done"), null, set: s.Event.LevelSet);
            }
        });

        /// <summary>Whether a grand stop that waits is the next one or waits already.</summary>
        private static bool GrandNear(TrailSession s) => s.Game.GrandWaiting || (s.Plan.GrandWaits && !s.Game.Done && s.Game.Reached >= s.Plan.GrandStop);

        /// <summary>The moments of the grand stop's show drawn unseen: closed, then its opening in quarters to everything out (what is thrown out of it is there only on the way).</summary>
        private const int Rehearsals = 5;

        /// <summary>
        /// A moment of the grand stop's show drawn unseen at the sizes and places it will have (<paramref name="moment"/> 0 to
        /// <see cref="Rehearsals"/> − 1): whatever it draws is made ahead without the event naming it (<see cref="TrailEvent.DrawFinale"/>; its taps
        /// are forgotten with the drawing).
        /// </summary>
        private static void Rehearse(IPainter p, DesignApp app, TrailRegions r, TrailSession s, float now, int moment)
        {
            Kit.EveryMoment = true;
            try
            {
                s.Event.DrawFinale(p, app, r, s.Rehearsal(now, moment / (Rehearsals - 1f)), now, true);
            }
            finally
            {
                Kit.EveryMoment = false;
            }
        }

        /// <summary>
        /// The page as the player will come back to it, asked for on every frame of a won level (its tiles there, the event's pictures, the
        /// stop the win reached), and once drawn unseen, so that a worker makes the rest (<paramref name="warmer"/>).
        /// </summary>
        public static void Ahead(IPainter p, DesignApp app, TrailSession s, IPictureWarmer? warmer = null)
        {
            TrailRegions r = Regions(p, s.Event);
            s.Prepare(r);
            Ask(p, r, s);
            warmer?.Warm(() => Paint(p, app, r, s, app.Now, true));
        }

        private static readonly string s_check = PainterBase.DecorPrefix + OwnerPictures.CheckRound;

        /// <summary>Asks for the pictures the page may show next, without waiting for one.</summary>
        private static void Ask(IPainter p, TrailRegions r, TrailSession s) => Transient(p, () =>
        {
            TrailEvent e = s.Event;
            for (int i = 0; i < r.Map.Tiles.Count; i++)
            {
                if (Near(r, TrailLook.TileBox(r, s.View, i), r.Map.TileHeight * r.Scale))
                {
                    p.HasSprite(e.TileNames[i]);
                }
            }

            p.HasSprite(s_check);
            Ask(p, e.Pictures);
            bool grand = GrandNear(s);
            for (int k = 0; k < r.Map.Stops.Count; k++)
            {
                // A fling brings a stop a screen away on in half a second, a big sheet takes about as long to come: asked for from a screen and a half away.
                Box stop = TrailLook.StopBox(r, s.View, k);
                if (Near(r, stop, (1.5f * r.Screen.Height) + (e.StopReach * stop.Height)))
                {
                    Ask(p, e.StopPictures(k));
                    grand |= k == r.Map.Last;
                }
            }

            if (grand)
            {
                Ask(p, e.GrandPictures);
            }
        });

        private static void Ask(IPainter p, IReadOnlyList<string> pictures)
        {
            for (int i = 0; i < pictures.Count; i++)
            {
                p.HasSprite(pictures[i]);
            }
        }

        /// <summary>Whether <paramref name="box"/> is on the screen or within <paramref name="reach"/> of it.</summary>
        private static bool Near(TrailRegions r, Box box, float reach) => box.Bottom >= r.Screen.Top - reach && box.Top <= r.Screen.Bottom + reach;

        private static void Transient(IPainter p, Action draw)
        {
            if (p is ITransientPictures passing)
            {
                passing.Transient(draw);
            }
            else
            {
                draw();
            }
        }

        /// <summary>How far the header goes up and the buttons go down as the grand stop comes forward (<see cref="TrailEvent.Away"/>), reference units.</summary>
        private const float AwayUp = 260f, AwayDown = 300f;

        private static void Paint(IPainter p, DesignApp app, TrailRegions r, TrailSession s, float now, bool uncovered)
        {
            TrailEvent e = s.Event;
            bool finale = s.FinaleOn(now), live = uncovered && !finale;
            p.Mark(e.Slots.Page);
            p.Hit(r.Screen, s.CloseTip);
            float clock = now - s.OpenedAt;
            TrailCamera camera = e.Camera(r, s, now);
            bool closer = camera.Zoom != 1f;
            if (closer)
            {
                p.PushTransform(0f, 0f, camera.Zoom, camera.X, camera.Y);
            }

            Map(p, r, s, now);
            e.DrawTrail(p, r, s, now);
            e.DrawBehind(p, r, s, clock);
            Stops(p, r, s, camera, now, clock, live);
            e.DrawAbove(p, r, s, now);
            if (closer)
            {
                p.PopTransform();
            }

            if (live)
            {
                p.VerticalScroll(r.Screen, dy => s.Scroll(r, dy));
            }

            float away = e.Away(s, now);
            if (away <= 0f)
            {
                Header(p, app, r, s, now, live);
                Buttons(p, app, r, s, live);
            }
            else if (away < 1f)
            {
                // The header up and out, the buttons down and out, fading.
                p.PushAlpha(1f - away);
                p.PushTransform(0f, -p.U(AwayUp) * away, 1f, 0f, 0f);
                Header(p, app, r, s, now, false);
                p.PopTransform();
                p.PushTransform(0f, p.U(AwayDown) * away, 1f, 0f, 0f);
                Buttons(p, app, r, s, false);
                p.PopTransform();
                p.PopAlpha();
            }

            if (live)
            {
                e.DrawTip(p, r, s, now);
            }

            if (finale)
            {
                e.DrawFinale(p, app, r, s, now, uncovered);
            }
        }

        private static void Buttons(IPainter p, DesignApp app, TrailRegions r, TrailSession s, bool live)
        {
            s.Event.DrawLevel(p, app, r, s, live);
            // A win added while a stop opens would cut its show off (no player can: a level's win opens the page afresh).
            bool opening = s.ReachedNew && app.Now < s.WonAt + s.Event.GlideDelay(s.Cut.Reached(s.Wins) - 1);
            Kit.SecondaryButton(p, r.Test, s.Event.T(s.Game.Done ? "reset" : "test"), live && !opening && !(s.Tip.Shown >= 0 && s.OnBar(s.Tip.Shown)) ? () => Test(app, s) : (Action?)null);
        }

        /// <summary>The prototype's test button: one more win, or the trail from its start once every level is won.</summary>
        private static void Test(DesignApp app, TrailSession s)
        {
            if (s.Game.Done)
            {
                s.Restart(app.Now);
            }
            else
            {
                s.AddWin(app.Now);
            }
        }

        /// <summary>
        /// The event's map: the tiles in view, one under the other (a pixel's overlap, so no seam shows); above the map's top (the
        /// view risen past it for the grand stop) the top tile's first rows stretched up, so its sky goes on; a plain sky while
        /// they are missing.
        /// </summary>
        private static void Map(IPainter p, TrailRegions r, TrailSession s, float now)
        {
            TrailEvent e = s.Event;
            p.Mark(e.Slots.Map);
            p.FillRect(r.Screen, e.Sky);
            Box first = TrailLook.TileBox(r, s.View, 0);
            string top = e.TileNames[0];
            if (first.Top > r.Screen.Top && p.HasSprite(top))
            {
                p.SpritePart(top, new Box(0f, 0f, r.Map.Width, SkyRows), new Box(first.Left, r.Screen.Top, first.Right, first.Top + 1f));
            }

            for (int i = 0; i < r.Map.Tiles.Count; i++)
            {
                Box tile = TrailLook.TileBox(r, s.View, i);
                if (tile.Bottom < r.Screen.Top || tile.Top > r.Screen.Bottom)
                {
                    continue;
                }

                string name = e.TileNames[i];
                if (p.HasSprite(name))
                {
                    // Stretched into its box, never fitted: a fitted one leaves a hairline of the sky between two tiles.
                    p.SpritePart(name, new Box(0f, 0f, r.Map.Width, r.Map.TileHeight), new Box(tile.Left, tile.Top, tile.Right, tile.Bottom + 1f));
                }
            }
        }

        /// <summary>A picture moving over the map at its pose, when it is on the screen and its picture is in the build.</summary>
        public static void Pose(IPainter p, TrailRegions r, float view, TrailPose pose, string sprite, string slot)
        {
            if (pose.Alpha <= 0.01f || !p.HasSprite(sprite))
            {
                return;
            }

            float cx = TrailLook.ScreenX(r, pose.X), cy = TrailLook.ScreenY(r, view, pose.Y);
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
        /// The stops on their landings: those reached (one reached by this win only once the bar's fill gets there), the next one, those
        /// ahead; a tap opens a stop's tooltip.
        /// </summary>
        private static void Stops(IPainter p, TrailRegions r, TrailSession s, TrailCamera camera, float now, float clock, bool live)
        {
            TrailEvent e = s.Event;
            int last = r.Map.Last, before = s.Cut.Reached(s.WinsBefore), reached = s.ShownReached(now), next = Math.Min(last, reached);
            float since = s.SinceReached(now);
            Box area = TrailLook.MapArea(r), button = Kit.Touch(p, r.Test);
            for (int k = 0; k <= last; k++)
            {
                Box box = TrailLook.StopBox(r, s.View, k);
                float reach = e.StopReach * box.Height;
                if (box.Bottom + reach < r.Screen.Top || box.Top - reach > r.Screen.Bottom)
                {
                    continue;
                }

                bool there = k < reached;
                TrailStopState state = there ? (k == last && s.Game.GrandWaiting ? TrailStopState.Waiting : TrailStopState.Reached)
                    : k == next ? TrailStopState.Next : TrailStopState.Ahead;
                // Where the finger meets it, as the camera shows it: one it brings under the buttons takes no tap meanwhile.
                Box touch = Kit.Touch(p, box);
                bool taps = live && camera.Seen(touch).Within(area);
                if (touch.Top < button.Bottom && touch.Right > button.Left)
                {
                    // The grand stop at the map's top comes up to the test button: a finger there means the button.
                    touch = new Box(touch.Left, button.Bottom, touch.Right, touch.Bottom);
                }

                float press = taps ? RewardTips.Press(p, touch, clock, s.Tip, now) : 1f;
                e.DrawStop(p, r, s, new TrailStop(k, k == last, box, state, !there ? -1f : k >= before ? since : TrailStop.Settled, clock, press));
                if (taps)
                {
                    p.Hit(touch, s.TapStops[k]);
                }
            }
        }

        /// <summary>
        /// The header: the owner's blue info button at the top left (the page's explainer), the round close at the top right,
        /// the logo between them, the time left on a pill at its foot, and the bar under them.
        /// </summary>
        private static void Header(IPainter p, DesignApp app, TrailRegions r, TrailSession s, float now, bool live)
        {
            TrailEvent e = s.Event;
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, live ? () => app.OpenExplainer(pp => e.Guide(pp, s)) : (Action?)null);
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", live ? app.CardClose : null);
            e.DrawLogo(p, r.Logo);
            OfferCards.Timer(p, r.Timer, s.TimerText(app.LocalNow), prefix: false);
            Bar(p, r, s, now, live);
        }

        /// <summary>
        /// The bar (the owner's word: "the wins to the next chest, and at the bar's end the main chest"): the game's checkpoint
        /// bar in the event's tint, the stops as its checkpoints (the last reached one first with its check, scrolling left as the next one
        /// is reached), the grand one fixed at its end, the wins toward the next stop on its plaque ("2/5"). After a win the fill grows; a
        /// stop it reaches pops, then the window scrolls. A tap on a stop's picture opens its tooltip, as on the map (the owner's word of
        /// 2026-12-27: "in the events I cannot tap the chests on the bar").
        /// </summary>
        private static void Bar(IPainter p, TrailRegions r, TrailSession s, float now, bool live)
        {
            float since = s.SinceReached(now);
            (int done, int need) = s.Cut.Toward(s.Fill(now) >= 1f ? s.Wins : s.WinsBefore);
            var state = new ProgressBarState
            {
                Tint = s.Event.Tint,
                Label = ProgressLabel.Plaque,
                Text = s.CountText(done, need),
                Track = s.Track,
                Progress = s.ShownProgress(now),
                SinceReached = since,
            };
            state.Offset = s.Track.Offset(state.Reached, since >= 0f ? since : 1000f);
            Array.Clear(s.BarBoxes, 0, s.BarBoxes.Length);
            ProgressBars.Draw(p, r.Bar, state, s.Event.BarKey, s.StopIcon);
            if (!live)
            {
                return;
            }

            var room = new Box(r.Screen.Left, r.Bar.Top - (ProgressBarLook.PlaqueRise * r.Bar.Height), r.Screen.Right, Kit.Touch(p, r.Test).Top);
            for (int k = 0; k < s.BarBoxes.Length; k++)
            {
                if (s.BarBoxes[k] is Box box)
                {
                    // As far as a finger needs, but never over the test button or what stands over the bar.
                    p.Hit(RewardTipLook.Inside(Kit.Touch(p, box), room), s.TapStops[s.Plan.Stops + k]);
                }
            }
        }

        /// <summary>
        /// The Level button (the owner's word on Heart Week: "the Level 1 button and so on, the 1 in a heart; the button is red"): "Level"
        /// and the next level's number in the event's shape, raised on the plate as every button; "Completed!" greyed once all are
        /// won.
        /// </summary>
        public static void LevelButton(IPainter p, DesignApp app, TrailRegions r, TrailSession s, bool live)
        {
            TrailEvent e = s.Event;
            p.Mark(e.Slots.Level);
            if (s.Game.Done)
            {
                Kit.PrimaryButton(p, r.Level, e.T("done"), null, set: e.LevelSet);
                return;
            }

            Box box = r.Level;
            float depth = Kit.Press(p, box, live);
            bool breathing = depth == 0f && live;
            if (breathing)
            {
                p.PushTransform(0f, 0f, GardenLook.Breathe(p.Now), box.CenterX, box.CenterY);
            }

            Kit.Squash(p, box, depth);
            ColorSet set = e.LevelSet;
            Box f = Kit.RaisedButton(p, box, set, 0.5f, depth, gloss: true);
            TextLook look = TextLook.OnGloss(set);
            string label = e.T("level");
            float tall = f.Height * 0.98f, wide = tall * e.NumberAspect;
            float textW = p.MeasureText(label, T.Button);
            float gap = f.Height * 0.16f;
            float k = Math.Min(1f, (f.Width - (f.Height * 0.9f) - wide - gap) / Math.Max(1f, textW));
            float start = f.CenterX - (((textW * k) + gap + wide) / 2f);
            p.Text(label, start + (textW * k / 2f), f.CenterY, T.Button, C.TextOnColor, sizeScale: k, look: look);
            e.DrawNumber(p, Box.FromCenter(start + (textW * k) + gap + (wide / 2f), f.CenterY + (f.Height * 0.02f), wide, tall), s.NumberOf(s.Cut.NextLevel(s.Wins)));
            p.PopTransform();
            if (breathing)
            {
                p.PopTransform();
            }

            if (live)
            {
                p.Hit(Kit.Touch(p, box), app.PlayTrail);
            }
        }

        /// <summary>The tapped stop's tooltip in the game's own look (<see cref="RewardTips"/>): what it holds, over the stop or under it.</summary>
        public static void Tip(IPainter p, TrailRegions r, TrailSession s, float now)
        {
            if (s.Tip.Shown < 0 && s.Tip.Gone < 0)
            {
                return;
            }

            // As far from the screen's sides as the bar is.
            Box map = TrailLook.MapArea(r), room = new Box(r.Bar.Left, map.Top, r.Bar.Right, map.Bottom), under = new Box(r.Bar.Left, r.Safe.Top, r.Bar.Right, r.Safe.Bottom);
            RewardTips.Draw(p, s.Tip, now,
                k => RewardTipLook.Rewards(TipAnchor(r, s, k, now), s.OnBar(k) ? under : room, p.U(1f), s.Event.Told(p, s, s.StopOf(k)).Count),
                (k, t) => RewardTips.RewardsOn(p, s.Event.Told(p, s, s.StopOf(k)), t));
        }

        /// <summary>
        /// What the tooltip <paramref name="tip"/> hangs on: the stop's picture on the bar, or the stop on the map as the camera shows it (one opened while
        /// it is near hangs on the nearer stop and draws back with it).
        /// </summary>
        public static Box TipAnchor(TrailRegions r, TrailSession s, int tip, float now) =>
            s.OnBar(tip) ? s.BarBoxes[s.StopOf(tip)] ?? r.Bar : s.Event.Camera(r, s, now).Seen(TrailLook.StopBox(r, s.View, s.StopOf(tip)));

        /// <summary>The default tooltips' pictures, drawn to be made ahead (<see cref="TrailEvent.WarmPictures"/>).</summary>
        public static void WarmTips(IPainter p, TrailSession s)
        {
            float side = p.U(RewardTipLook.Icon);
            for (int k = 0; k < s.Plan.Stops; k++)
            {
                foreach (RewardCards.Item item in s.Event.Told(p, s, k))
                {
                    item.Draw(p, new Box(0f, 0f, side, side));
                }
            }
        }

        /// <summary>
        /// A trail page's explainer (the owner's word of 2026-12-15: the (i) that shows how a screen works): the logo bright; the
        /// bar lit, its caption under it (win levels to fill it); the next stop lit, its caption beside it (what it holds, tap
        /// to see it); the Level button lit, its caption over it (play the next level); "Tap to continue" between.
        /// </summary>
        public static Explainer Guide(IPainter p, TrailSession s)
        {
            TrailEvent e = s.Event;
            float u = p.U(1f);
            TrailRegions r = Regions(p, e);
            Box safe = r.Safe;
            var ex = new Explainer { Logo = e.DrawLogo, LogoBox = r.Logo };
            float margin = p.U(ExplainerLook.MarginUnits);

            Box chest = TrailLook.StopBox(r, s.View, s.NextStop);
            var bar = new ExplainItem(e.T("explain.bar")) { CaptionUnits = 46f };
            (_, float barLine, Box barBlock) = Explainers.Caption(p, bar);
            float barY = r.Test.Bottom + p.U(34f) + barLine, beside = chest.Left - p.U(26f) - (safe.Left + margin);
            if (barY + barLine > chest.Top - p.U(20f) && beside < barBlock.Width)
            {
                // The grand stop high under the bar: the caption as small as fits beside it.
                bar.CaptionUnits *= Math.Max(0.6f, beside / barBlock.Width);
                (_, barLine, barBlock) = Explainers.Caption(p, bar);
            }

            bar.At(safe.Left + margin + (barBlock.Width / 2f), barY)
                .Spot(r.Bar, 8f, (r.Bar.Height / 2f / u) + 8f)
                .ArrowTo(r.Bar, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.35f, 0.3f);
            ex.Items.Add(bar);

            var tip = new ExplainItem(e.T("explain.chest")) { CaptionUnits = 44f };
            (_, float tipLine, Box tipBlock) = Explainers.Caption(p, tip);
            bool chestLeft = chest.CenterX < safe.CenterX;
            float tipX = chestLeft ? safe.Right - margin - (tipBlock.Width / 2f) : safe.Left + margin + (tipBlock.Width / 2f);
            float tipY = Math.Max(barY + (2.6f * barLine) + tipLine, chest.CenterY - (chest.Height * 0.9f));
            float side = chestLeft ? tipX - (tipBlock.Width / 2f) - chest.Right : chest.Left - tipX - (tipBlock.Width / 2f);
            if (side < p.U(30f) && tipY + tipLine > chest.Top)
            {
                // Neither beside it nor over its corner (a wide one high in the page's middle): under it, the arrow straight up.
                tipX = chest.CenterX;
                tipY = chest.Bottom + p.U(130f) + tipLine;
                tip.At(tipX, tipY).Spot(chest, 10f, 40f).ArrowTo(chest, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f, 0.12f);
            }
            else
            {
                tip.At(tipX, tipY)
                    .Spot(chest, 10f, 40f)
                    .ArrowTo(chest, chestLeft ? ExplainerEdge.Right : ExplainerEdge.Left, ExplainerEdge.Bottom, 0.45f, 0.25f);
            }

            ex.Items.Add(tip);

            // The Level button's caption over the button; when the next chest stands there (the first one, low on the map), beside
            // it under the chest's caption, on the same side.
            var level = new ExplainItem(e.T("explain.level")) { CaptionUnits = 46f };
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
