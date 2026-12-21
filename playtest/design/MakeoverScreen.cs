using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// A makeover's page (the plan's Bloom Makeover, catalogue game 23; first Rooftop Romance's terrace, the owner's
    /// Rooftop_Romance_Full.zip of 2026-12-18, <see cref="RooftopRomanceScreen"/>), for any event (<see cref="MakeoverEvent"/>): the
    /// event's scene scaled as a whole across the screen (the kit's <see cref="MakeoverLook"/>), drawn by the event; over its top
    /// the header (info, the event's logo and extra buttons, close), the chests' bar and the currency's plaque, the time left;
    /// where pieces can be built the pointing hands with their prices (the cleanup step's on one of its items). A purchase brings
    /// its objects in the event's way and the hands wait until they have. Each chapter's last step opens its chest on the bar.
    /// The last step plays the finale (the owner's Makeover_Finale.md, the kit's <see cref="MakeoverFinaleLook"/>): the bar filling
    /// with a gold glint and the grand chest's pulse, the interface fading as the scene zooms in, the black, the event's video
    /// with its sound and Skip, then the grand chest over the blurred last frame, opened by a tap, its rewards (the avatars to
    /// pick last, if any) and Collect, which credits them once; the done scene then keeps back and Watch Again. The event's own
    /// overlay, if it shows one, is drawn over the live page with its own taps.
    /// </summary>
    public static class MakeoverScreen
    {
        /// <summary>The page's regions.</summary>
        public static MakeoverRegions Regions(IPainter p, MakeoverEvent e) =>
            e.Layout(new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));

        /// <summary>The finale's chest screen on this page for <paramref name="chest"/>.</summary>
        public static MakeoverFinaleRegions FinaleRegions(IPainter p, MakeoverChest chest) =>
            MakeoverFinaleLook.Layout(new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f),
                MakeoverFinaleLook.Rewards(chest).Count, chest.Avatars.Count);

        /// <summary>Whether this build carries the finale's video (else the still with the heroes stands in).</summary>
        public static bool VideoReady(IPainter p, MakeoverSession s) => !s.VideoMissing && p.HasSprite(s.Event.FramePicture(0));

        /// <summary>The page of <paramref name="s"/>'s event at <paramref name="app"/>'s now.</summary>
        public static void Draw(IPainter p, DesignApp app, MakeoverSession s, float since)
        {
            MakeoverEvent e = s.Event;
            float now = app.Now;
            s.Tick(now, VideoReady(p, s), app.Sound, app.Meta.Events, app.Meta.Save.LocalPlayerId);
            p.Mark(e.Slots.Page);
            MakeoverRegions r = Regions(p, e);
            p.Hit(r.Screen, () => { });
            MakeoverStage stage = s.Stage(now);
            switch (stage)
            {
                case MakeoverStage.Video:
                    Video(p, r, s, s.VideoTime(now, app.Sound), now);
                    Skip(p, app, s, s.VideoTime(now, app.Sound));
                    return;
                case MakeoverStage.Chest:
                    ChestScreen(p, app, r, s, now);
                    return;
                case MakeoverStage.Watch:
                    WatchScreen(p, app, r, s, now);
                    return;
            }

            // The scene, the finale's first five seconds over it, or the chest screen fading off it after Collect.
            float t = stage == MakeoverStage.Sequence ? s.FinaleTime(now) : -1f;
            bool live = t < 0f;
            float ui = live ? 1f : MakeoverFinaleLook.UiAlpha(t);
            float zoom = live ? 1f : MakeoverFinaleLook.ZoomAt(t);
            if (zoom != 1f)
            {
                p.PushTransform(0f, 0f, zoom, r.Scene.CenterX, r.Scene.CenterY);
            }

            e.DrawScene(p, r, s, now);
            if (zoom != 1f)
            {
                p.PopTransform();
            }

            if (ui > 0.001f)
            {
                p.PushAlpha(ui);
                Bands(p, r, e);
                p.PopAlpha();
            }

            // The scene's own taps (the cleanup's items), under the header's and the hands'.
            if (live && !app.DrawingCovered)
            {
                e.SceneTaps(p, app, r, s, now);
            }

            if (ui > 0.001f)
            {
                if (ui < 1f)
                {
                    p.PushAlpha(ui);
                }

                Header(p, app, r, s, live);
                Progress(p, app, r, s, now, t);
                OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(e.TimeLeft(app)), prefix: false);
                Plaque(p, app, r, s, now, live);
                if (live)
                {
                    Marker(p, app, r, s, now);
                    Caption(p, r, s, now);
                    Again(p, app, r, s, now);
                }

                if (ui < 1f)
                {
                    p.PopAlpha();
                }
            }

            if (!live)
            {
                Black(p, r, s, t, now);
            }

            if (stage == MakeoverStage.Back)
            {
                // The chest screen fading off the done scene.
                p.PushAlpha(1f - Math.Max(0f, Math.Min(1f, (now - s.CollectedAt) / MakeoverFinaleLook.BackSeconds)));
                ChestScreen(p, app, r, s, now, fading: true);
                p.PopAlpha();
                return;
            }

            // The event's own overlay over the live page (its own taps), else a chest's tooltip.
            if (live && !SketchCard(p, app, r, s, now) && !e.DrawOverlay(p, app, r, s, now) && s.TipChest >= 0)
            {
                Tip(p, r, s, now);
            }

            _ = since;
        }

        // ---- The finale ----------------------------------------------------------------------------------------------------

        /// <summary>
        /// The finale's black (the owner's: "fade the screen out in 0.4 s, hold 0.2 s, show the first frame in 0.4 s"): over the
        /// faded page, then over the video's first frame (the still with the heroes when the video is missing).
        /// </summary>
        private static void Black(IPainter p, MakeoverRegions r, MakeoverSession s, float t, float now)
        {
            MakeoverEvent e = s.Event;
            float black = MakeoverFinaleLook.Black(t);
            if (t >= MakeoverFinaleLook.FillEnd)
            {
                // The first frames and the still asked for ahead, so the video starts without waiting.
                Ahead(p, e, -1);
            }

            if (MakeoverFinaleLook.VideoUp(t))
            {
                Video(p, r, s, 0f, now);
            }

            if (black > 0f)
            {
                p.Mark(e.Slots.Finale);
                p.FillRect(r.Screen, e.Colors.FinaleBlack.WithAlpha(black));
            }
        }

        /// <summary>
        /// The video's frame due <paramref name="videoTime"/> seconds in, at the screen's width round its blurred backdrop (<see cref="Fitted"/>): the last
        /// one drawn while it decodes (the still with the heroes until the first one is ready), the next ones asked for ahead
        /// without holding the page; the still when the video is missing.
        /// </summary>
        private static void Video(IPainter p, MakeoverRegions r, MakeoverSession s, float videoTime, float now)
        {
            MakeoverEvent e = s.Event;
            p.Mark(e.Slots.Finale);
            p.FillRect(r.Screen, e.Colors.FinaleBlack);
            if (!VideoReady(p, s))
            {
                Fitted(p, r, e, e.Still, e.Blurred);
                return;
            }

            int frame = e.Video.Frame(videoTime);
            if (frame != s.ShownFrame && !Ready(p, e.FramePicture(frame)))
            {
                if (s.ShownFrame < 0)
                {
                    s.Waiting(now);
                    Fitted(p, r, e, e.Still, e.Blurred);
                    Ahead(p, e, frame - 1);
                    return;
                }

                frame = s.ShownFrame;
            }

            s.Shown(frame, now);
            Fitted(p, r, e, e.FramePicture(frame), Backdrop(p, e, frame));
            Ahead(p, e, frame);
        }

        /// <summary>
        /// The frame <paramref name="sharp"/> at the screen's width, never enlarged past it nor cut (the owner's word of 2026-12-21,
        /// <see cref="MakeoverFinaleLook.Fit"/>): round it <paramref name="backdrop"/> (the same frame blurred) covering the screen and
        /// darkened, the video's edges facing it fading into it, so its bands do not read as cut off.
        /// </summary>
        private static void Fitted(IPainter p, MakeoverRegions r, MakeoverEvent e, string sharp, string backdrop)
        {
            if (!(p.SpriteSize(sharp) is (int Width, int Height) size) || size.Width <= 0)
            {
                return;
            }

            Box box = MakeoverFinaleLook.Fit(r.Screen, size.Width, size.Height);
            float fy = box.Top > r.Screen.Top + 0.5f ? box.Height * MakeoverFinaleLook.FeatherShare : 0f;
            float fx = box.Left > r.Screen.Left + 0.5f ? box.Width * MakeoverFinaleLook.FeatherShare : 0f;
            if (fx <= 0f && fy <= 0f)
            {
                p.Sprite(sharp, box);
                return;
            }

            p.Mark(e.Slots.Finale);
            if (p.SpriteSize(backdrop) is (int, int) back && back.Width > 0)
            {
                p.Sprite(backdrop, MakeoverFinaleLook.Cover(r.Screen, back.Width, back.Height));
            }
            else
            {
                p.Sprite(sharp, MakeoverFinaleLook.Cover(r.Screen, size.Width, size.Height));
            }

            Rgba black = e.Colors.FinaleBlack;
            p.FillRect(r.Screen, black.WithAlpha(MakeoverFinaleLook.BackdropDarken));
            // Darker still toward the screen's edges (the owner: "darken the top"), in whole-pixel rows so no seam shows.
            if (fy > 0f)
            {
                EdgeShade(p, black, r.Screen.Left, r.Screen.Right, r.Screen.Top, box.Top + fy, true);
                EdgeShade(p, black, r.Screen.Left, r.Screen.Right, box.Bottom - fy, r.Screen.Bottom, false);
            }

            // The video, its edges facing a band fading into the backdrop in whole-pixel steps (strips at fractions of a pixel
            // would each leave a faint line where they meet).
            int top = (int)Math.Round(box.Top), bottom = (int)Math.Round(box.Bottom), left = (int)Math.Round(box.Left), right = (int)Math.Round(box.Right);
            int featherY = (int)Math.Round(fy), featherX = (int)Math.Round(fx);
            var inner = new Box(left + featherX, top + featherY, right - featherX, bottom - featherY);
            p.PushClip(inner);
            p.Sprite(sharp, box);
            p.PopClip();
            int steps = Math.Max(1, Math.Max(featherY, featherX) / MakeoverFinaleLook.FeatherRow);
            for (int k = 0; k < steps; k++)
            {
                p.PushAlpha(MakeoverFinaleLook.Feather((k + 0.5f) / steps));
                if (featherY > 0)
                {
                    int y0 = top + (featherY * k / steps), y1 = top + (featherY * (k + 1) / steps);
                    FeatherStrip(p, sharp, box, new Box(inner.Left, y0, inner.Right, y1));
                    int b0 = bottom - (featherY * (k + 1) / steps), b1 = bottom - (featherY * k / steps);
                    FeatherStrip(p, sharp, box, new Box(inner.Left, b0, inner.Right, b1));
                }

                if (featherX > 0)
                {
                    int x0 = left + (featherX * k / steps), x1 = left + (featherX * (k + 1) / steps);
                    FeatherStrip(p, sharp, box, new Box(x0, inner.Top, x1, inner.Bottom));
                    int r0 = right - (featherX * (k + 1) / steps), r1 = right - (featherX * k / steps);
                    FeatherStrip(p, sharp, box, new Box(r0, inner.Top, r1, inner.Bottom));
                }

                p.PopAlpha();
            }
        }

        /// <summary>
        /// A band's shade growing toward the screen's edge (at <paramref name="from"/> when <paramref name="towardTop"/>, else at
        /// <paramref name="to"/>), up to <see cref="MakeoverFinaleLook.EdgeDarken"/>, in rows of whole pixels.
        /// </summary>
        private static void EdgeShade(IPainter p, Rgba black, float left, float right, float from, float to, bool towardTop)
        {
            int y0 = (int)Math.Round(from), y1 = (int)Math.Round(to);
            int span = Math.Max(1, y1 - y0);
            const int row = MakeoverFinaleLook.FeatherRow;
            for (int y = y0; y < y1; y += row)
            {
                float t = (y + (row / 2f) - y0) / span;
                float edge = towardTop ? 1f - t : t;
                float a = MakeoverFinaleLook.EdgeDarken * edge * edge;
                if (a > 0.004f)
                {
                    p.FillRect(new Box(left, y, right, Math.Min(y1, y + row)), black.WithAlpha(a));
                }
            }
        }

        private static void FeatherStrip(IPainter p, string sharp, Box box, Box strip)
        {
            p.PushClip(strip);
            p.Sprite(sharp, box);
            p.PopClip();
        }

        /// <summary>The backdrop of <paramref name="frame"/>, or of the nearest frame before it already decoded (the still's blur at first).</summary>
        private static string Backdrop(IPainter p, MakeoverEvent e, int frame)
        {
            for (int k = 0; k <= FramesAhead && frame - k >= 0; k++)
            {
                string name = e.BackdropPicture(frame - k);
                if (Ready(p, name))
                {
                    return name;
                }
            }

            return e.Blurred;
        }

        /// <summary>Whether a picture is decoded, asked for without holding the page when it is not.</summary>
        private static bool Ready(IPainter p, string picture)
        {
            bool ready = true;
            Transient(p, () => ready = p.SpriteSize(picture) != null);
            return ready;
        }

        /// <summary>The video's frames after <paramref name="frame"/> and the chest's pictures asked for ahead, without holding the page.</summary>
        private static void Ahead(IPainter p, MakeoverEvent e, int frame)
        {
            Transient(p, () =>
            {
                for (int ahead = 1; ahead <= FramesAhead && frame + ahead < e.Video.Frames; ahead++)
                {
                    p.SpriteSize(e.FramePicture(frame + ahead));
                    p.SpriteSize(e.BackdropPicture(frame + ahead));
                }

                p.SpriteSize(e.Still);
                p.SpriteSize(e.Blurred);
            });
        }

        /// <summary>The video frames asked for ahead of the one shown.</summary>
        private const int FramesAhead = 8;

        private static void Transient(IPainter p, Action draw)
        {
            if (p is ITransientPictures transient)
            {
                transient.Transient(draw);
            }
            else
            {
                draw();
            }
        }

        /// <summary>A picture covering the screen about its middle (the video's frames, the still and its blur).</summary>
        private static void Cover(IPainter p, MakeoverRegions r, string picture)
        {
            if (p.SpriteSize(picture) is (int Width, int Height) size && size.Width > 0)
            {
                p.Sprite(picture, MakeoverFinaleLook.Cover(r.Screen, size.Width, size.Height));
            }
        }

        /// <summary>The video's Skip, at the top right after its first 2 s (the owner's): a dark pill with "Skip".</summary>
        private static void Skip(IPainter p, DesignApp app, MakeoverSession s, float videoTime)
        {
            MakeoverEvent e = s.Event;
            if (videoTime < MakeoverFinaleLook.SkipAfter)
            {
                return;
            }

            float pop = Kit.Pop(videoTime - MakeoverFinaleLook.SkipAfter);
            Box box = SkipBox(p, s);
            p.Mark(e.Slots.Skip);
            p.PushTransform(0f, 0f, pop, box.CenterX, box.CenterY);
            p.Picture(e.Slots.Skip, box, (w, h) => UiRaster.HeaderPill(w, h, C.HeaderPill.WithAlpha(0.78f)));
            p.Mark("font.shop");
            var letters = new TextLook(C.TextOnColor, C.CreamFace, C.HeaderPill.Darken(0.55f), 0.06f, 0.02f, 0.12f);
            p.Text(e.T("skip"), box.CenterX, box.CenterY, NavigationSkin.Balance, letters.FillTop, box.Width * 0.8f,
                box.Height * 0.5f / p.U(NavigationSkin.Balance.Size), letters);
            p.PopTransform();
            p.Hit(Kit.Touch(p, box), () =>
            {
                s.Skip(app.Now, app.Sound);
                app.Sound.Play(SoundCue.Click);
            });
        }

        /// <summary>Skip's box on this page (the preview's taps).</summary>
        internal static Box SkipBox(IPainter p, MakeoverSession s) => FinaleRegions(p, s.Game.Chest ?? s.Plan.Grand).Skip;

        /// <summary>
        /// The grand chest's screen (the owner's: "hold the last frame 0.5 s; on a skip or a video error the still with the heroes;
        /// blur the background and darken it by 60 %; in 1 s the closed chest in the middle, gold rays and Event Complete!; Tap to
        /// Open, waiting for a tap anywhere; on the tap shake and open the chest in 1.5–2 s; the rewards 0.2 s apart, the most
        /// valuable last; then Collect"). The avatars are the last reward: a tap picks one (the other on a second tap), and Collect
        /// takes the chest once one is picked.
        /// </summary>
        private static void ChestScreen(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, float now, bool fading = false)
        {
            MakeoverEvent e = s.Event;
            MakeoverChest chest = s.Game.Chest ?? s.Plan.Grand;
            MakeoverFinaleRegions f = FinaleRegions(p, chest);
            float c = now - s.ChestAt;
            p.Mark(e.Slots.Finale);

            // The background: the video's last frame held (or the still), then its blurred copy and the dark coming in.
            p.FillRect(r.Screen, e.Colors.FinaleBlack);
            if (s.Ended && VideoReady(p, s) && Ready(p, e.FramePicture(e.Video.Frames - 1)))
            {
                Fitted(p, r, e, e.FramePicture(e.Video.Frames - 1), Backdrop(p, e, e.Video.Frames - 1));
            }
            else
            {
                Fitted(p, r, e, e.Still, e.Blurred);
            }

            float blur = MakeoverFinaleLook.Blur(c);
            if (blur > 0f)
            {
                p.PushAlpha(blur);
                Cover(p, r, e.Blurred);
                p.PopAlpha();
                p.FillRect(r.Screen, e.Colors.FinaleBlack.WithAlpha(MakeoverFinaleLook.Darken * blur));
            }

            (float enter, float shown) = MakeoverFinaleLook.Enter(c);
            if (shown <= 0f)
            {
                return;
            }

            bool opened = s.Game.Finale != MakeoverFinale.Closed && s.OpenAt > MakeoverSession.Never;
            float o = opened ? now - s.OpenAt : -1f;

            // The rays and the chest (shaking, then bursting into light), the title over them.
            p.PushAlpha(shown);
            float raysAlpha = opened ? Math.Max(0.35f, 1f - (o / 2f)) : 1f;
            p.PushAlpha(raysAlpha);
            GoldRays(p, e, f.Chest.CenterX, f.Chest.CenterY, f.RaysRadius * enter, now);
            p.PopAlpha();
            (float burstScale, float burstAlpha, float flash) = opened ? MakeoverFinaleLook.Burst(o) : (1f, 1f, 0f);
            if (burstAlpha > 0.01f)
            {
                float tilt = opened ? MakeoverFinaleLook.Shake(o) : 0f;
                float breath = opened || c < MakeoverFinaleLook.ReadyAt ? 1f : 1f + (0.03f * (float)Math.Sin((c - MakeoverFinaleLook.ReadyAt) * Math.PI * 2 / 1.4));
                p.PushAlpha(burstAlpha);
                p.PushTransform(0f, 0f, enter * burstScale * breath, f.Chest.CenterX, f.Chest.CenterY);
                p.PushRotate(tilt, f.Chest.CenterX, f.Chest.Bottom);
                e.DrawChest(p, f.Chest, s.Plan.Chapters.Count - 1, true, false);
                p.PopTransform();
                p.PopTransform();
                p.PopAlpha();
            }

            if (flash > 0f)
            {
                p.FillCircle(f.Chest.CenterX, f.Chest.CenterY, f.Chest.Width * (0.35f + (0.6f * flash)), C.RayLight.WithAlpha(0.85f * flash));
                p.FillCircle(f.Chest.CenterX, f.Chest.CenterY, f.Chest.Width * (0.18f + (0.3f * flash)), Rgba.White.WithAlpha(0.9f * flash));
            }

            Title(p, e, f.Title, enter);
            p.PopAlpha();

            if (!opened)
            {
                if (c >= MakeoverFinaleLook.ReadyAt)
                {
                    float pulse = 1f + (0.05f * (float)Math.Sin((c - MakeoverFinaleLook.ReadyAt) * Math.PI * 2 / 1.2));
                    p.Mark("font.shop");
                    p.PushTransform(0f, 0f, Kit.Pop(c - MakeoverFinaleLook.ReadyAt) * pulse, f.Hint.CenterX, f.Hint.CenterY);
                    p.Text(e.T("tap_open"), f.Hint.CenterX, f.Hint.CenterY, NavigationSkin.Balance, C.TextOnColor,
                        f.Hint.Width, f.Hint.Height * 0.62f / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
                    p.PopTransform();
                    if (!fading)
                    {
                        p.Hit(r.Screen, () =>
                        {
                            if (s.OpenChest(app.Now))
                            {
                                app.Sound.Play(SoundCue.Win);
                            }
                        });
                    }
                }

                return;
            }

            Rewards(p, app, f, s, chest, o, fading);
        }

        /// <summary>
        /// The gold rays behind the chest (the owner's "gold rays"): a warm gold glow and twelve slowly turning wedges of gold, every
        /// other one shorter, fading toward their ends.
        /// </summary>
        private static void GoldRays(IPainter p, MakeoverEvent e, float cx, float cy, float radius, float seconds)
        {
            p.Mark(e.Slots.Finale);
            for (int k = 6; k >= 0; k--)
            {
                p.FillCircle(cx, cy, radius * (0.12f + (0.09f * k)), C.OfferLogoGold.WithAlpha(0.06f));
            }

            double turn = seconds * 0.06 * 2.0 * Math.PI;
            var wedge = new float[6];
            for (int i = 0; i < 12; i++)
            {
                double a = turn + (i * Math.PI / 6.0);
                float reach = radius * (i % 2 == 0 ? 1f : 0.74f), half = i % 2 == 0 ? 0.11f : 0.08f;
                for (int band = 0; band < 3; band++)
                {
                    // Each wedge in three nested bands, brighter toward the middle, so it fades toward its end.
                    float r = reach * (1f - (band * 0.28f)), w = half * (1f - (band * 0.3f));
                    wedge[0] = cx;
                    wedge[1] = cy;
                    wedge[2] = cx + (r * (float)Math.Cos(a - w));
                    wedge[3] = cy + (r * (float)Math.Sin(a - w));
                    wedge[4] = cx + (r * (float)Math.Cos(a + w));
                    wedge[5] = cy + (r * (float)Math.Sin(a + w));
                    p.FillPolygon(wedge, 3, (band == 2 ? C.OfferLogoGoldTop : C.OfferLogoGold).WithAlpha(0.16f + (band * 0.08f)));
                }
            }
        }

        /// <summary>"Event Complete!" over the chest: the logo's letters, gold, popping in with it.</summary>
        private static void Title(IPainter p, MakeoverEvent e, Box box, float scale)
        {
            p.Mark("font.shop");
            var gold = new TextLook(C.OfferLogoGoldTop, C.OfferLogoGold, e.Colors.TitleOutline, 0.11f, 0.07f, 0.3f);
            TypeStyle style = NavigationSkin.Title;
            p.PushTransform(0f, 0f, Math.Max(0f, scale), box.CenterX, box.CenterY);
            p.Text(e.T("complete"), box.CenterX, box.CenterY, style, gold.FillTop, box.Width, box.Height * 0.62f / p.U(style.Size), gold);
            p.PopTransform();
        }

        /// <summary>
        /// The open chest's rewards coming out 0.2 s apart from where it burst, the most valuable last: each booster's charges and
        /// the coins (big icons, their counts over their feet), then the line asking for an avatar over the two avatars with their
        /// names (a tap picks one in a green ring with the check), then Collect (faded until an avatar is picked).
        /// </summary>
        private static void Rewards(IPainter p, DesignApp app, MakeoverFinaleRegions f, MakeoverSession s, MakeoverChest chest, float o, bool fading)
        {
            MakeoverEvent e = s.Event;
            IReadOnlyList<HeartWeekPrize> rewards = MakeoverFinaleLook.Rewards(chest);
            TextLook count = NavigationSkin.TitleLetters;
            p.Mark(e.Slots.Reward);
            for (int i = 0; i < rewards.Count; i++)
            {
                float k = MakeoverFinaleLook.RewardIn(i, o);
                if (k <= 0f)
                {
                    continue;
                }

                Box home = f.Rewards[i];
                float x = f.Chest.CenterX + ((home.CenterX - f.Chest.CenterX) * MakeoverLook.EaseOut(k));
                float y = f.Chest.CenterY + ((home.CenterY - f.Chest.CenterY) * MakeoverLook.EaseOut(k));
                float scale = MakeoverFinaleLook.RewardScale(k);
                p.PushTransform(x - home.CenterX, y - home.CenterY, scale, home.CenterX, home.CenterY);
                p.FillCircle(home.CenterX, home.CenterY, home.Width * 0.56f, C.RayLight.WithAlpha(0.22f));
                HeartWeekPrize prize = rewards[i];
                if (prize.Coins)
                {
                    Kit.Petal(p, home.Inset(home.Width * 0.1f));
                }
                else
                {
                    Kit.BoosterIcon(p, prize.Booster!, home);
                }

                Box c = f.Counts[i];
                string amount = prize.Coins ? NumberText.Group(prize.Amount) : PlaytestText.F("offer.times", prize.Amount);
                p.Text(amount, c.CenterX, c.CenterY, OfferLook.CountType, count.FillTop, c.Width, c.Height * 0.86f / p.U(OfferLook.CountType.Size), count);
                p.PopTransform();
            }

            if (chest.Avatars.Count > 0)
            {
                float k = MakeoverFinaleLook.RewardIn(rewards.Count, o);
                if (k > 0f)
                {
                    p.Mark(e.Slots.Choice);
                    p.PushAlpha(Math.Min(1f, k * 2f));
                    p.Mark("font.shop");
                    p.Text(e.T("pick"), f.Pick.CenterX, f.Pick.CenterY, NavigationSkin.Balance, C.TextOnColor, f.Pick.Width,
                        f.Pick.Height * 0.66f / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
                    p.PopAlpha();
                    for (int i = 0; i < f.Avatars.Length && i < chest.Avatars.Count; i++)
                    {
                        int index = i;
                        Bloomlings.Client.Meta.Profile.AvatarItem? avatar = Bloomlings.Client.Meta.Profile.AvatarCatalog.Get(chest.Avatars[i]);
                        if (avatar == null)
                        {
                            continue;
                        }

                        Box tile = f.Avatars[i];
                        bool picked = s.Game.Avatar == chest.Avatars[i];
                        float radius = tile.Width * 0.16f;
                        p.PushTransform(0f, 0f, MakeoverFinaleLook.RewardScale(k), tile.CenterX, tile.CenterY);
                        if (picked)
                        {
                            p.FillRound(tile.Inset(-p.U(12f)), radius + p.U(12f), C.ButtonPrimary);
                        }

                        Kit.AvatarPicture(p, tile, avatar, ring: true, radius: radius);
                        if (picked)
                        {
                            float check = tile.Width * 0.26f;
                            Kit.CheckBadge(p, tile.Right - (check * 0.25f), tile.Top + (check * 0.25f), check);
                        }

                        p.Text(e.T("avatar." + avatar.Picture), f.Names[i].CenterX, f.Names[i].CenterY, NavigationSkin.Balance,
                            C.TextOnColor, f.Names[i].Width, f.Names[i].Height * 0.7f / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
                        p.PopTransform();
                        if (!fading && s.Game.Finale == MakeoverFinale.Opened)
                        {
                            p.Hit(Kit.Touch(p, tile), () =>
                            {
                                if (s.Pick(index))
                                {
                                    app.Sound.Play(SoundCue.Click);
                                }
                            });
                        }
                    }
                }
            }

            if (!s.CollectShown(app.Now) && !fading)
            {
                return;
            }

            float since = o - MakeoverFinaleLook.CollectAt(MakeoverFinaleLook.Count(chest));
            p.PushTransform(0f, 0f, fading ? 1f : Kit.Pop(since), f.Collect.CenterX, f.Collect.CenterY);
            bool ready = s.Game.CanCollect && !fading;
            Kit.PrimaryButton(p, f.Collect, e.T("collect"), ready ? () =>
            {
                EventCredit? credit = s.Collect(app.Now, app.Meta.Events, app.Meta.Save.LocalPlayerId);
                app.Sound.Play(credit == EventCredit.Credited || credit == EventCredit.Already ? SoundCue.Win : SoundCue.Refused);
            } : (Action?)null);
            p.PopTransform();
            if (s.FailedAt > MakeoverSession.Never && !fading && app.Now - s.FailedAt < 3f)
            {
                p.Mark("font.shop");
                Box note = f.Collect.Offset(0f, f.Collect.Height * 0.9f);
                p.Text(e.T("retry"), note.CenterX, note.CenterY, NavigationSkin.Balance, C.TextOnColor, note.Width * 1.6f,
                    note.Height * 0.36f / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
            }
        }

        /// <summary>
        /// Watch Again (the owner's: "watching again comes back to the terrace without the chest"): the black over the terrace, the
        /// video with its sound and Skip, then the video fading back to the done terrace.
        /// </summary>
        private static void WatchScreen(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, float now)
        {
            MakeoverEvent e = s.Event;
            float w = now - s.WatchAt;
            if (s.WatchEndAt > MakeoverSession.Never)
            {
                // Back: the done terrace with its interface (still) under the video's last frame shown, fading.
                Terrace(p, app, r, s, now);
                p.PushAlpha(1f - Math.Max(0f, Math.Min(1f, (now - s.WatchEndAt) / MakeoverFinaleLook.BackSeconds)));
                Video(p, r, s, (Math.Max(0, s.ShownFrame) + 0.5f) / e.Video.Fps, now);
                p.PopAlpha();
                return;
            }

            if (w < MakeoverFinaleLook.BlackIn + MakeoverFinaleLook.BlackHold)
            {
                Terrace(p, app, r, s, now);
                Ahead(p, e, -1);
            }
            else
            {
                Video(p, r, s, Math.Max(0f, s.VideoTime(now, app.Sound)), now);
            }

            float black = MakeoverFinaleLook.WatchBlack(w);
            if (black > 0f)
            {
                p.FillRect(r.Screen, e.Colors.FinaleBlack.WithAlpha(black));
            }

            Skip(p, app, s, s.VideoTime(now, app.Sound));
        }

        /// <summary>The done terrace with its interface, nothing tapping (under Watch Again's black and its fade back).</summary>
        private static void Terrace(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, float now)
        {
            MakeoverEvent e = s.Event;
            e.DrawScene(p, r, s, now);
            Bands(p, r, e);
            Header(p, app, r, s, interactive: false);
            Progress(p, app, r, s, now, interactive: false);
            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(e.TimeLeft(app)), prefix: false);
            Plaque(p, app, r, s, now, interactive: false);
            Caption(p, r, s, now);
            Again(p, app, r, s, now, interactive: false);
        }

        // ---- The header and the bar --------------------------------------------------------------------------------------------

        /// <summary>The header: the blue info button (the explainer), the logo, the red round close (still while the finale plays).</summary>
        private static void Header(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, bool interactive = true)
        {
            MakeoverEvent e = s.Event;
            bool taps = interactive && !app.DrawingCovered;
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, taps ? () => app.OpenExplainer(pp => e.Guide(pp, app, s)) : (Action?)null);
            e.DrawClose(p, r.Close, taps ? app.CardClose : null);
            if (e.ShowsLogo)
            {
                e.DrawLogo(p, r.Logo);
            }

            e.HeaderExtras(p, app, r, s, taps);
            if (e.SketchPicture != null)
            {
                Magnifier(p, app, r, s, taps);
            }
        }

        // ---- The footer, the back, the magnifier and the sketch (the owner's word of 2026-12-21) ------------------------------

        /// <summary>The owner's red round back with a curved arrow (2026-12-21).</summary>
        public static readonly string BackPicture = PainterBase.DecorPrefix + OwnerPictures.BackRed;

        /// <summary>The owner's magnifier (Earth Day's pack).</summary>
        public static readonly string ZoomPicture = PainterBase.DecorPrefix + OwnerPictures.EarthDayZoom;

        /// <summary>
        /// The solid bands of an event with a footer (<see cref="MakeoverEvent.HasFooter"/>): the footer's, and the header's when it
        /// has one, each with a line in the edge colour along its edge over the scene and a soft shade on the scene.
        /// </summary>
        private static void Bands(IPainter p, MakeoverRegions r, MakeoverEvent e)
        {
            if (!e.HasFooter)
            {
                return;
            }

            p.Mark(e.Slots.Band);
            float line = p.U(4f), shade = p.U(26f);
            const int strips = 6;
            float h = shade / strips;
            p.FillRect(r.Footer, e.BandColor);
            if (e.HeaderBand)
            {
                p.FillRect(r.Header, e.BandColor);
            }

            for (int k = 0; k < strips; k++)
            {
                Rgba dark = e.Colors.FinaleBlack.WithAlpha(0.22f * (1f - (k / (float)strips)));
                p.FillRect(new Box(r.Footer.Left, r.Footer.Top - ((k + 1) * h), r.Footer.Right, r.Footer.Top - (k * h)), dark);
                if (e.HeaderBand)
                {
                    p.FillRect(new Box(r.Header.Left, r.Header.Bottom + (k * h), r.Header.Right, r.Header.Bottom + ((k + 1) * h)), dark);
                }
            }

            p.FillRect(new Box(r.Footer.Left, r.Footer.Top, r.Footer.Right, r.Footer.Top + line), e.BandEdgeColor);
            if (e.HeaderBand)
            {
                p.FillRect(new Box(r.Header.Left, r.Header.Bottom - line, r.Header.Right, r.Header.Bottom), e.BandEdgeColor);
            }
        }

        /// <summary>The red back in <paramref name="box"/> (the red close while its picture is missing), a tap on it <paramref name="onTap"/>.</summary>
        internal static void BackButton(IPainter p, MakeoverEvent e, Box box, Action? onTap)
        {
            p.Mark(e.Slots.Back);
            p.Mark("ui.back.red");
            float press = onTap != null && p.Pressed(box) ? 0.92f : 1f;
            p.PushTransform(0f, 0f, press, box.CenterX, box.CenterY);
            bool drawn = Kit.OwnerPicture(p, BackPicture, box);
            p.PopTransform();
            if (!drawn)
            {
                Kit.RoundButton(p, box.CenterX, box.CenterY, box.Width, "ui.close", onTap);
                return;
            }

            if (onTap != null)
            {
                p.Hit(Kit.Touch(p, box), onTap);
            }
        }

        /// <summary>The magnifier beside (i) (the owner's picture): a tap opens the sketch.</summary>
        private static void Magnifier(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, bool taps)
        {
            Box box = MakeoverLook.Magnifier(r);
            p.Mark(s.Event.Slots.Magnifier);
            float press = p.Pressed(box) ? 0.92f : 1f;
            p.PushTransform(0f, 0f, press, box.CenterX, box.CenterY);
            if (!Kit.OwnerPicture(p, ZoomPicture, box))
            {
                // A drawn magnifier while the owner's picture is missing: a cream lens in a dark ring with its handle.
                p.FillCircle(box.CenterX - (box.Width * 0.08f), box.CenterY - (box.Height * 0.08f), box.Width * 0.3f, C.HeaderPill);
                p.FillCircle(box.CenterX - (box.Width * 0.08f), box.CenterY - (box.Height * 0.08f), box.Width * 0.22f, C.CreamFace);
                p.FillRect(Box.FromCenter(box.CenterX + (box.Width * 0.26f), box.CenterY + (box.Height * 0.26f), box.Width * 0.16f, box.Height * 0.16f), C.HeaderPill);
            }

            p.PopTransform();
            if (taps)
            {
                p.Hit(Kit.Touch(p, box), () =>
                {
                    s.OpenSketch(app.Now);
                    app.Sound.Play(SoundCue.Click);
                });
            }
        }

        /// <summary>
        /// The sketch (the owner's example of 2026-12-21): the page darkened, the owner's sketch of the finished scene in a light
        /// wooden frame with a cream mat and a red pin over its top, the event's note in big outlined letters under it; fading in and
        /// out in 0.3 s; a tap anywhere (or back) closes it. True while it shows.
        /// </summary>
        private static bool SketchCard(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, float now)
        {
            MakeoverEvent e = s.Event;
            if (e.SketchPicture == null || s.SketchAt < 0f)
            {
                return false;
            }

            float alpha = MakeoverLook.SketchAlpha(now - s.SketchAt, s.SketchClosedAt >= 0f ? now - s.SketchClosedAt : -1f);
            if (s.SketchClosedAt >= 0f && alpha <= 0f)
            {
                return false;
            }

            p.Mark(e.Slots.Preview);
            (int Width, int Height) size = p.SpriteSize(e.SketchPicture) ?? (1, 2);
            MakeoverSketchRegions k = MakeoverLook.SketchCard(r, size.Width, size.Height);
            float u = p.U(1f), corner = MakeoverLook.SketchCorner * u;
            p.PushAlpha(alpha);
            p.FillRect(r.Screen, C.SketchVeil.WithAlpha(0.74f));
            p.FillRound(k.Card.Offset(0f, 10f * u), corner, C.SketchVeil.WithAlpha(0.45f));
            p.FillRound(k.Card, corner, C.SketchFrameEdge);
            p.FillRoundGradient(k.Card.Inset(4f * u), corner - (4f * u), C.SketchFrameTop, C.SketchFrame);
            p.FillRound(k.Mat, corner * 0.6f, C.SketchMat);
            if (p.SpriteSize(e.SketchPicture) is (int Width, int Height) pic && pic.Width > 0)
            {
                p.SpritePart(e.SketchPicture, new Box(0f, 0f, pic.Width, pic.Height), k.Picture);
            }

            // The red pin over the frame's top.
            p.FillCircle(k.PinX, k.PinY + (k.PinRadius * 0.3f), k.PinRadius * 1.05f, C.SketchVeil.WithAlpha(0.35f));
            p.FillCircle(k.PinX, k.PinY, k.PinRadius, C.SketchPinDeep);
            p.FillCircle(k.PinX, k.PinY - (k.PinRadius * 0.12f), k.PinRadius * 0.82f, C.SketchPin);
            p.FillCircle(k.PinX - (k.PinRadius * 0.28f), k.PinY - (k.PinRadius * 0.4f), k.PinRadius * 0.24f, C.SketchPinLight);

            // The note, a line at a time, white over cream in a deep brown outline.
            p.Mark("font.shop");
            var look = new TextLook(C.TextOnColor, C.CreamFace, C.SketchInk, 0.16f, 0.02f, 0.12f);
            string[] lines = e.T("sketch_note").Split('|');
            float lineH = MakeoverLook.SketchCaptionLine * u, y = k.Caption.Top + (lineH / 2f);
            foreach (string line in lines)
            {
                p.Text(line, k.Caption.CenterX, y, NavigationSkin.Balance, look.FillTop, k.Caption.Width, lineH * 0.8f / p.U(NavigationSkin.Balance.Size), look);
                y += lineH;
            }

            p.PopAlpha();
            if (s.SketchOpen && !app.DrawingCovered)
            {
                p.Hit(r.Screen, () =>
                {
                    s.CloseSketch(app.Now);
                    app.Sound.Play(SoundCue.Click);
                });
            }

            return true;
        }

        /// <summary>
        /// The checkpoints' bar (the game's, <see cref="ProgressBars"/>, pink for the Valentine's terrace): only chests on it (the
        /// base plan's "a bar with intermediate chests"), a chapter's chest a checkpoint, the grand chest at the end, no plaque
        /// over it (the owner's word of 2026-12-18); the fill runs along the chapter's steps once the step's objects are in; a tap
        /// on a chest opens its tooltip (the owner's screenshot of that day).
        /// </summary>
        private static void Progress(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, float now, float finale = -1f, bool interactive = true)
        {
            MakeoverEvent e = s.Event;
            MakeoverGame game = s.Game;
            CheckpointTrack track = s.Track;
            int progress = game.Progress;
            // The fill waits for the objects to land.
            if (s.Busy(now))
            {
                progress = Math.Max(0, progress - 1);
            }

            float target = s.Plan.Along(progress);
            int reached = s.Plan.ChaptersDone(progress);
            int stage = Math.Min(track.Count - 1, reached);
            float shown = s.Fill.Shown(target, now);
            if (finale >= 0f)
            {
                // The finale (the owner's 1–2.5 s): the fill runs on to the end, the grand chest still closed (no check yet).
                float from = s.Plan.Along(s.Plan.LastStep - 1), end = track.Count - 0.001f;
                shown = from + ((end - from) * MakeoverFinaleLook.Fill(finale));
                stage = Math.Min(track.Count - 1, s.Plan.ChaptersDone(s.Plan.LastStep - 1));
            }

            var state = new ProgressBarState
            {
                Tint = e.Colors.Tint,
                Track = track,
                Label = ProgressLabel.None,
                Progress = shown,
                Offset = track.Offset(stage, now - s.StageFor(now), SlingshotPhysicsCheckpoints.ScrollDelay),
                SinceReached = finale < 0f && reached > 0 && s.ChapterAt >= 0f ? s.Fill.SinceReached(reached, now) : -1f,
            };
            p.Mark(e.Slots.Progress);
            float pulse = finale >= 0f ? MakeoverFinaleLook.Pulse(finale) : 1f;
            ProgressBarParts parts = ProgressBars.Draw(p, r.Bar, state, e.Slots.Progress, (pp, k, box) =>
            {
                bool grand = k == track.Final;
                if (grand && pulse != 1f)
                {
                    pp.PushTransform(0f, 0f, pulse, box.CenterX, box.CenterY);
                    e.DrawChest(pp, box, k, true, false);
                    pp.PopTransform();
                }
                else
                {
                    e.DrawChest(pp, box, k, grand, k < reached);
                }
            });
            if (finale >= 0f)
            {
                Glint(p, e, parts, track, state, MakeoverFinaleLook.Glint(finale));
                return;
            }

            if (app.DrawingCovered || s.TipChest >= 0 || !interactive)
            {
                return;
            }

            foreach ((int chapter, Box box) in MakeoverLook.Chests(parts, track, state.Offset))
            {
                p.Hit(Kit.Touch(p, box), () =>
                {
                    s.OpenTip(chapter, app.Now);
                    app.Sound.Play(SoundCue.Click);
                });
            }
        }

        /// <summary>
        /// The finale's gold glint along the full bar (the owner's "run a gold glint"): a bright slanted band sweeping from the bar's
        /// start to its end over the fill, clipped to the channel.
        /// </summary>
        private static void Glint(IPainter p, MakeoverEvent e, ProgressBarParts parts, CheckpointTrack track, ProgressBarState state, float at)
        {
            if (at < 0f)
            {
                return;
            }

            p.Mark(e.Slots.Glint);
            Box channel = parts.Channel;
            float end = parts.X(track.Fill(state.Progress, state.Offset));
            var fill = new Box(channel.Left, channel.Top, Math.Max(channel.Left, end), channel.Bottom);
            float x = fill.Left + ((fill.Width + channel.Height * 2f) * at) - channel.Height;
            float alpha = (float)Math.Sin(Math.PI * Math.Max(0f, Math.Min(1f, at)));
            p.PushClipRound(fill, channel.Height / 2f);
            p.PushRotate(20f, x, channel.CenterY);
            p.FillRect(Box.FromCenter(x, channel.CenterY, channel.Height * 0.9f, channel.Height * 3f), C.OfferLogoGoldTop.WithAlpha(0.55f * alpha));
            p.FillRect(Box.FromCenter(x, channel.CenterY, channel.Height * 0.32f, channel.Height * 3f), Rgba.White.WithAlpha(0.8f * alpha));
            p.PopTransform();
            p.PopClip();
        }

        /// <summary>The chests on the bar now (the preview's taps).</summary>
        internal static List<(int Chapter, Box Box)> ChestsOf(IPainter p, MakeoverSession s, float now)
        {
            MakeoverRegions r = Regions(p, s.Event);
            int reached = s.Plan.ChaptersDone(s.Busy(now) ? Math.Max(0, s.Game.Progress - 1) : s.Game.Progress);
            float offset = s.Track.Offset(Math.Min(s.Track.Count - 1, reached), now - s.StageFor(now), SlingshotPhysicsCheckpoints.ScrollDelay);
            return MakeoverLook.Chests(ProgressBarLook.Parts(r.Bar), s.Track, offset);
        }

        /// <summary>
        /// A chest's tooltip (the owner's screenshot of 2026-12-18): a cream bubble in a blue line under the chest, its tail on it,
        /// "N more pieces to earn:" (the grand chest's "to finish the terrace and to earn:", "You earned:" once open) in blue over
        /// the prizes in a row joined by "+", each its big icon with its count over its foot; a tap anywhere closes it. The prizes
        /// are stand-ins, shown, not credited.
        /// </summary>
        private static void Tip(IPainter p, MakeoverRegions r, MakeoverSession s, float now)
        {
            MakeoverEvent e = s.Event;
            p.Mark(e.Slots.Tip);
            p.Hit(r.Screen, s.CloseTip);
            int chapter = s.TipChest;
            List<(int Chapter, Box Box)> chests = ChestsOf(p, s, now);
            Box chest = r.Bar;
            foreach ((int k, Box box) in chests)
            {
                if (k == chapter)
                {
                    chest = box;
                }
            }

            IReadOnlyList<HeartWeekPrize> prizes = e.Prizes(chapter);
            int left = s.Plan.Left(chapter, s.Game.Progress);
            bool grand = chapter == s.Plan.Chapters.Count - 1;
            string title = left <= 0 ? e.T("tip_done")
                : grand ? e.F(left == 1 ? "tip_final_one" : "tip_final", left)
                : e.F(left == 1 ? "tip_one" : "tip", left);
            string[] lines = title.Split('|');
            TypeStyle type = NavigationSkin.Balance;
            float u = p.U(1f), lineH = MakeoverLook.TipLine * u, letters = lineH * 0.78f / p.U(type.Size);
            float titleW = 0f;
            foreach (string line in lines)
            {
                titleW = Math.Max(titleW, p.MeasureText(line, type, letters));
            }

            // The grand chest's avatars: the saved chest's once closed, else the plan's; a chest without any shows no avatar cell.
            IReadOnlyList<string> choices = (s.Game.Chest ?? s.Plan.Grand).Avatars;
            bool avatars = grand && (choices.Count > 0 || s.Game.Avatar != null);
            MakeoverTipRegions t = MakeoverLook.Tip(r, chest, prizes.Count + (avatars ? 1 : 0), lines.Length, titleW);
            Box b = t.Bubble;
            p.PushTransform(0f, 0f, HeartWeekLook.TipPop(now - s.TipAt), t.TailX, b.Top - t.Tail);
            float radius = MakeoverLook.TipRadius * u, stroke = MakeoverLook.TipStroke * u;
            // The tail (a turned square in the line), the bubble's line and its face, then the tail's face again over the seam.
            Box diamond = Box.FromCenter(t.TailX, b.Top, t.Tail * 1.2f, t.Tail * 1.2f);
            p.FillRound(new Box(b.Left, b.Top + (8f * u), b.Right, b.Bottom + (8f * u)), radius, e.Colors.MarkerEdge.WithAlpha(0.18f));
            p.PushRotate(45f, t.TailX, b.Top);
            p.FillRound(diamond, 5f * u, e.Colors.MarkerRing);
            p.PopTransform();
            p.FillRound(b, radius, e.Colors.MarkerRing);
            p.FillRound(b.Inset(stroke), Math.Max(1f, radius - stroke), e.Colors.TipFace);
            p.PushRotate(45f, t.TailX, b.Top);
            p.FillRound(diamond.Inset(stroke), 4f * u, e.Colors.TipFace);
            p.PopTransform();

            p.Mark("font.shop");
            var ink = TextLook.Plain(e.Colors.TipInk);
            for (int i = 0; i < lines.Length; i++)
            {
                p.Text(lines[i], t.Title.CenterX, t.Title.Top + ((i + 0.5f) * lineH), type, e.Colors.TipInk, t.Title.Width, letters, ink);
            }

            TextLook count = NavigationSkin.TitleLetters;
            for (int i = 0; i < prizes.Count; i++)
            {
                HeartWeekPrize prize = prizes[i];
                Box icon = t.Icons[i];
                if (prize.Coins)
                {
                    Kit.Petal(p, icon.Inset(icon.Width * 0.08f));
                }
                else
                {
                    Kit.BoosterIcon(p, prize.Booster!, icon);
                }

                string amount = prize.Coins ? "+" + NumberText.Group(prize.Amount) : PlaytestText.F("offer.times", prize.Amount);
                Box c = t.Counts[i];
                p.Text(amount, c.CenterX, c.CenterY, OfferLook.CountType, count.FillTop, c.Width, c.Height * 0.86f / p.U(OfferLook.CountType.Size), count);
            }

            if (avatars)
            {
                Box cell = t.Icons[prizes.Count];
                p.Mark(e.Slots.Choice);
                if (s.Game.Avatar is string chosen && Bloomlings.Client.Meta.Profile.AvatarCatalog.Get(chosen) is { } item)
                {
                    Kit.AvatarPicture(p, cell.Inset(cell.Width * 0.06f), item);
                }
                else if (choices.Count >= 2)
                {
                    (Box back, Box front) = MakeoverLook.AvatarPair(cell);
                    Kit.AvatarPicture(p, back, Bloomlings.Client.Meta.Profile.AvatarCatalog.Get(choices[0])!);
                    Kit.AvatarPicture(p, front, Bloomlings.Client.Meta.Profile.AvatarCatalog.Get(choices[1])!);
                    Box c = t.Counts[prizes.Count];
                    p.Text(e.T("one_of_two"), c.CenterX, c.CenterY, OfferLook.CountType, count.FillTop, c.Width, c.Height * 0.8f / p.U(OfferLook.CountType.Size), count);
                }
                else if (choices.Count == 1 && Bloomlings.Client.Meta.Profile.AvatarCatalog.Get(choices[0]) is { } only)
                {
                    Kit.AvatarPicture(p, cell.Inset(cell.Width * 0.06f), only);
                }
            }

            foreach (Box plus in t.Pluses)
            {
                p.Text("+", plus.CenterX, plus.CenterY, OfferLook.CountType, count.FillTop, plus.Width * 1.4f, plus.Height / p.U(OfferLook.CountType.Size), count);
            }

            if (left <= 0)
            {
                float check = t.Icons[0].Height * 0.4f;
                Kit.CheckBadge(p, b.Right - (check * 0.3f), b.Top + (check * 0.3f), check);
            }

            p.PopTransform();
        }

        // ---- The bottom row ----------------------------------------------------------------------------------------------------

        /// <summary>
        /// The line at the page's foot (the event's texts; Rooftop's in brackets): <c>ready</c> once done ("The terrace is ready!"),
        /// <c>chapter</c> for a while after a chest, <c>empty</c> while the currency is short ("Win levels to earn hearts!"), nothing
        /// else (the scene speaks for itself).
        /// </summary>
        private static void Caption(IPainter p, MakeoverRegions r, MakeoverSession s, float now)
        {
            MakeoverEvent e = s.Event;
            MakeoverGame game = s.Game;
            string? text = null;
            float pop = 1f;
            if (game.Finished && !s.Busy(now))
            {
                text = e.T("ready");
            }
            else if (s.ChapterAt >= 0f && now >= s.ChapterAt && now - s.ChapterAt < MakeoverLook.ChapterSeconds)
            {
                text = e.F("chapter", s.Plan.ChaptersDone(game.Progress));
                pop = Kit.Pop(now - s.ChapterAt);
            }
            else if (!game.Finished && !game.CanBuy && !s.Busy(now))
            {
                text = e.T("empty");
            }

            if (text == null)
            {
                return;
            }

            // Over the start over once the event is completed.
            Box box = game.Finale == MakeoverFinale.Completed ? r.Caption.Offset(0f, RestartBox(r).Top - r.Caption.Bottom - (r.Unit * MakeoverLook.Gap)) : r.Caption;
            p.Mark("font.shop");
            p.PushTransform(0f, 0f, pop, box.CenterX, box.CenterY);
            p.Text(text, box.CenterX, box.CenterY, NavigationSkin.Balance, C.TextOnColor, box.Width * 0.94f,
                box.Height * 0.62f / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
            p.PopTransform();
        }

        /// <summary>
        /// The event's currency at the bar's right (Rooftop's hearts): a small cream plaque with its icon over its left end and the count (the owner's word of
        /// 2026-12-18: "the number of hearts minimal, a plaque beside the progress bar"); shaking when a tap found too few, a green
        /// "+" at its end while they are short, a tap then giving ten (the prototype's test); a purchase's price drops from it, "−N".
        /// </summary>
        private static void Plaque(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, float now, bool interactive = true)
        {
            MakeoverEvent e = s.Event;
            MakeoverGame game = s.Game;
            p.Mark(e.Slots.Plaque);
            Box plaque = r.Plaque;
            if (s.ShortAt >= 0f && now - s.ShortAt < MakeoverLook.ShakeSeconds)
            {
                float k = (now - s.ShortAt) / MakeoverLook.ShakeSeconds;
                plaque = plaque.Offset((float)Math.Sin(k * Math.PI * 6) * (1f - k) * plaque.Height * 0.18f, 0f);
            }

            p.Picture(e.Slots.Plaque, plaque, (w, h) => UiRaster.HeaderPill(w, h, C.CreamFace));
            (Box icon, Box count, Box plus) = MakeoverLook.PlaqueParts(plaque);
            e.DrawCurrency(p, icon);
            p.Mark("font.shop");
            var look = TextLook.Plain(C.InkBrown);
            p.Text(game.Currency.ToString(System.Globalization.CultureInfo.InvariantCulture), count.CenterX, count.CenterY, NavigationSkin.Balance, C.InkBrown, count.Width, plaque.Height * 0.56f / p.U(NavigationSkin.Balance.Size), look);
            bool short_ = !game.CanBuy && !game.Finished;
            if (short_)
            {
                if (p.HasSprite(GameNavigationDesign.Plus))
                {
                    p.Sprite(GameNavigationDesign.Plus, plus);
                }
                else
                {
                    p.FillCircle(plus.CenterX, plus.CenterY, plus.Width / 2f, C.ButtonPrimary);
                }
            }

            // The price spent drops from the plaque and fades.
            if (s.SpentAt >= 0f && now - s.SpentAt < 0.9f && s.Spent > 0)
            {
                float k = (now - s.SpentAt) / 0.9f;
                p.PushAlpha(1f - (k * k));
                p.Text("−" + s.Spent, plaque.CenterX, plaque.Bottom + (plaque.Height * (0.4f + (0.5f * k))), OfferLook.CountType, e.Colors.CurrencyTop, plaque.Width,
                    plaque.Height * 0.5f / p.U(OfferLook.CountType.Size), new TextLook(e.Colors.CurrencyTop, e.Colors.Currency, e.Colors.CurrencyDeep, 0.1f, 0.03f, 0.1f));
                p.PopAlpha();
            }

            if (!app.DrawingCovered && interactive)
            {
                p.Hit(Kit.Touch(p, plaque), () =>
                {
                    if (!s.Game.CanBuy && !s.Game.Finished)
                    {
                        s.AddCurrency(s.Plan.TestCurrency);
                    }

                    app.Sound.Play(SoundCue.Click);
                });
            }
        }

        /// <summary>
        /// Where a piece can be built (the owner's example of 2026-12-18: "where I can build something, a hand pointing its finger in
        /// a circle"; no green button; and his word of 2026-12-19: "several hands at once, the player chooses what to build"): one
        /// marker for each piece that can be built now (<see cref="MakeoverLook.Markers"/>, at the event's anchors), a white circle in a blue ring with
        /// the pointing hand, breathing and tapping each in its own turn, and a dark pill beside it with the heart and that piece's
        /// price; a tap builds that piece (its price dimmed while the hearts are short of it, a tap then shaking it and the plaque).
        /// Hidden while a piece appears; they pop in once it is in.
        /// </summary>
        private static void Marker(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, float now)
        {
            MakeoverEvent e = s.Event;
            MakeoverGame game = s.Game;
            if (game.Finished || s.Busy(now) || e.CleanupBusy(s, now))
            {
                return;
            }

            float due = s.BoughtStep >= 0 && s.BoughtAt >= 0f ? s.BoughtAt + e.Seconds(s.BoughtStep) : -10f;
            float pop = MakeoverLook.MarkerPop(now - due);
            if (pop <= 0f)
            {
                return;
            }

            p.Mark(e.Slots.Marker);
            var markers = Markers(r, s);
            for (int i = 0; i < markers.Count; i++)
            {
                (int step, Box circle, Box pill, bool left, Box touch) = markers[i];
                bool shaking = s.ShortAt >= 0f && s.ShortStep == step && now - s.ShortAt < MakeoverLook.ShakeSeconds;
                float shake = shaking
                    ? (float)Math.Sin((now - s.ShortAt) / MakeoverLook.ShakeSeconds * Math.PI * 6) * (1f - ((now - s.ShortAt) / MakeoverLook.ShakeSeconds)) * circle.Width * 0.06f
                    : 0f;
                float phase = i * 0.37f;
                float scale = pop * MakeoverLook.MarkerBreath(now + phase);
                p.PushTransform(shake, 0f, scale, circle.CenterX, circle.CenterY);
                Hand(p, e, game, step, circle, pill, left, now + phase);
                p.PopTransform();
                if (!app.DrawingCovered)
                {
                    int piece = step;
                    if (piece == s.Plan.CleanupStep)
                    {
                        // The cleanup's hand stands on one of its items: a tap clears that one (the first pays the step's price), or
                        // the item under the tap where the hand covers another.
                        p.Hit(Kit.Touch(p, game.CleanupPaid ? circle : touch), () =>
                        {
                            (float tx, float ty) = p.TapPoint;
                            string? item = e.CleanupAt(r, s, tx, ty) ?? e.CleanupTarget(s);
                            MakeoverClear cleared = item == null ? MakeoverClear.Locked : s.ClearGroup(app.Now, e.CleanupGroup(s, item));
                            app.Sound.Play(cleared == MakeoverClear.Built || cleared == MakeoverClear.Cleared
                                ? (s.Game.Finished ? SoundCue.Win : SoundCue.PodDone) : SoundCue.Refused);
                        });
                        continue;
                    }

                    p.Hit(Kit.Touch(p, touch), () =>
                    {
                        MakeoverBuy result = s.Buy(app.Now, piece);
                        app.Sound.Play(result == MakeoverBuy.Bought ? (s.Game.Finished ? SoundCue.Win : SoundCue.PodDone) : SoundCue.Refused);
                    });
                }
            }
        }

        /// <summary>One marker: the pill with the heart and the piece's price (faded while the hearts are short of it), the circle and the hand tapping.</summary>
        private static void Hand(IPainter p, MakeoverEvent e, MakeoverGame game, int step, Box circle, Box pill, bool left, float now)
        {
            // The price only while there is one to pay: the cleanup's hand loses its pill once its first item paid the step.
            if (!(step == game.Plan.CleanupStep && game.CleanupPaid))
            {
                p.Picture(e.Slots.Pill, pill, (w, h) => UiRaster.HeaderPill(w, h, C.HeaderPill.WithAlpha(0.82f)));
                (Box heart, Box count) = MakeoverLook.PillParts(circle, pill, left);
                bool short_ = !game.CanAfford(step);
                if (short_)
                {
                    p.PushAlpha(0.55f);
                }

                e.DrawCurrency(p, heart);
                p.Mark("font.shop");
                var letters = new TextLook(C.TextOnColor, C.CreamFace, C.HeaderPill.Darken(0.55f), 0.06f, 0.02f, 0.12f);
                p.Text(game.PriceOf(step).ToString(System.Globalization.CultureInfo.InvariantCulture), count.CenterX, count.CenterY, NavigationSkin.Balance, letters.FillTop, count.Width * 1.3f, pill.Height * 0.56f / p.U(NavigationSkin.Balance.Size), letters);
                if (short_)
                {
                    p.PopAlpha();
                }
            }

            // The circle: a dark edge, the blue ring, the white face with a soft shade at its foot, and the hand.
            float rad = circle.Width / 2f;
            p.FillCircle(circle.CenterX, circle.CenterY + (rad * 0.06f), rad, e.Colors.MarkerEdge.WithAlpha(0.35f));
            p.FillCircle(circle.CenterX, circle.CenterY, rad, e.Colors.MarkerEdge);
            p.FillCircle(circle.CenterX, circle.CenterY, rad * 0.93f, e.Colors.MarkerRing);
            p.FillCircle(circle.CenterX, circle.CenterY, rad * 0.78f, e.Colors.MarkerEdge);
            p.FillCircle(circle.CenterX, circle.CenterY, rad * 0.74f, Rgba.White);
            p.FillCircle(circle.CenterX, circle.CenterY + (rad * 0.12f), rad * 0.62f, e.Colors.MarkerShade);
            p.FillCircle(circle.CenterX, circle.CenterY - (rad * 0.04f), rad * 0.62f, Rgba.White);
            float tap = MakeoverLook.FingerTap(now) * circle.Width;
            if (p.SpriteSize(e.HandPicture) is (int Width, int Height) size && size.Width > 0)
            {
                // The owner's glove, its finger up and to the left, tapping toward its point.
                Box fit = Box.FromCenter(circle.CenterX + (rad * 0.04f) - (tap * 0.45f), circle.CenterY + (rad * 0.02f) - tap, rad * 1.3f, rad * 1.3f);
                float k = Math.Min(fit.Width / size.Width, fit.Height / size.Height);
                p.Sprite(e.HandPicture, Box.FromCenter(fit.CenterX, fit.CenterY, size.Width * k, size.Height * k));
            }
            else
            {
                Box hand = Box.FromCenter(circle.CenterX + (rad * 0.02f) - (tap * 0.35f), circle.CenterY + (rad * 0.06f) - tap, rad * 1.5f, rad * 1.5f);
                p.PushRotate(-20f, hand.CenterX, hand.CenterY);
                Hand(p, e, hand);
                p.PopTransform();
            }
        }

        /// <summary>
        /// The drawn stand-in for the owner's glove: a white cartoon glove pointing its finger up, in a navy line: the palm and the cuff,
        /// the index finger, the thumb at its left and the three curled fingers' knuckles over the palm's right, each in a thin
        /// line with a soft shade, a band across the cuff.
        /// </summary>
        internal static void Hand(IPainter p, MakeoverEvent e, Box box)
        {
            Rgba line = e.Colors.MarkerEdge, shade = e.Colors.MarkerShade;
            p.ShapeOf("makeover.hand/line", (x, y) => HandShape(x, y) - 0.075f, box, line);
            p.ShapeOf("makeover.hand", HandShape, box, Rgba.White);
            p.ShapeOf("makeover.hand/shade", (x, y) => Math.Max(HandShape(x, y) + 0.05f, -(x - 0.12f)), box, shade);
            p.ShapeOf("makeover.hand/cuff-line", (x, y) => Cuff(x, y) - 0.05f, box, line);
            p.ShapeOf("makeover.hand/cuff", Cuff, box, Rgba.White);
            p.ShapeOf("makeover.hand/band", (x, y) => Math.Max(Cuff(x, y), Math.Abs(y + 0.6f) - 0.035f), box, shade);
            for (int k = 0; k < Knuckles.Length; k++)
            {
                (float cx, float cy, float r) = Knuckles[k];
                p.ShapeOf("makeover.hand/knuckle-line-" + k, (x, y) => Circle(x, y, cx, cy, r) - 0.04f, box, line);
                p.ShapeOf("makeover.hand/knuckle-" + k, (x, y) => Circle(x, y, cx, cy, r), box, Rgba.White);
                p.ShapeOf("makeover.hand/knuckle-shade-" + k, (x, y) => Math.Max(Circle(x, y, cx, cy, r), -(y - cy + (r * 0.35f))), box, shade);
            }
        }

        /// <summary>The three curled fingers' knuckles over the palm's right (centre and radius in the hand's box, y up).</summary>
        private static readonly (float X, float Y, float R)[] Knuckles = { (0.06f, 0.0f, 0.16f), (0.3f, -0.06f, 0.15f), (0.47f, -0.2f, 0.13f) };

        /// <summary>The glove's silhouette: the palm, the index finger up, the thumb, the knuckles (a signed distance, the box being −1…1, y up).</summary>
        private static float HandShape(float x, float y)
        {
            float palm = RoundBox(x, y, 0.1f, -0.32f, 0.38f, 0.3f, 0.22f);
            float finger = Capsule(x, y, -0.13f, -0.15f, -0.13f, 0.74f, 0.15f);
            float thumb = Capsule(x, y, -0.22f, -0.36f, -0.5f, -0.1f, 0.13f);
            float knuckles = Math.Min(Circle(x, y, Knuckles[0].X, Knuckles[0].Y, Knuckles[0].R), Math.Min(Circle(x, y, Knuckles[1].X, Knuckles[1].Y, Knuckles[1].R), Circle(x, y, Knuckles[2].X, Knuckles[2].Y, Knuckles[2].R)));
            return Math.Min(Math.Min(palm, finger), Math.Min(thumb, knuckles));
        }

        /// <summary>The glove's cuff under the palm.</summary>
        private static float Cuff(float x, float y) => RoundBox(x, y, 0.08f, -0.7f, 0.34f, 0.14f, 0.09f);

        private static float Circle(float x, float y, float cx, float cy, float r) => (float)Math.Sqrt(((x - cx) * (x - cx)) + ((y - cy) * (y - cy))) - r;

        private static float RoundBox(float x, float y, float cx, float cy, float hx, float hy, float r)
        {
            float qx = Math.Abs(x - cx) - hx + r, qy = Math.Abs(y - cy) - hy + r;
            float ox = Math.Max(qx, 0f), oy = Math.Max(qy, 0f);
            return (float)Math.Sqrt((ox * ox) + (oy * oy)) + Math.Min(Math.Max(qx, qy), 0f) - r;
        }

        private static float Capsule(float x, float y, float ax, float ay, float bx, float by, float r)
        {
            float px = x - ax, py = y - ay, dx = bx - ax, dy = by - ay;
            float h = Math.Max(0f, Math.Min(1f, ((px * dx) + (py * dy)) / ((dx * dx) + (dy * dy))));
            float ex = px - (dx * h), ey = py - (dy * h);
            return (float)Math.Sqrt((ex * ex) + (ey * ey)) - r;
        }

        /// <summary>The hands on this page: one for each piece that can be built now, at the event's anchor for it.</summary>
        internal static List<(int Step, Box Circle, Box Pill, bool PillLeft, Box Touch)> Markers(MakeoverRegions r, MakeoverSession s) =>
            MakeoverLook.Markers(r, First(s.Game.Available, s.Event.MaxHands), s.Anchors);

        /// <summary>The first <paramref name="count"/> of <paramref name="steps"/> (all of them when there are no more).</summary>
        private static IReadOnlyList<int> First(IReadOnlyList<int> steps, int count)
        {
            if (steps.Count <= count)
            {
                return steps;
            }

            var first = new List<int>(count);
            for (int i = 0; i < count; i++)
            {
                first.Add(steps[i]);
            }

            return first;
        }

        /// <summary>The marker's touch box for step <paramref name="step"/> on this page (the preview's taps).</summary>
        internal static Box MarkerTouch(IPainter p, MakeoverSession s, int step)
        {
            foreach (var m in Markers(Regions(p, s.Event), s))
            {
                if (m.Step == step)
                {
                    return m.Touch;
                }
            }

            return new Box(0f, 0f, 0f, 0f);
        }

        /// <summary>
        /// Once the event is completed (the owner's: "keep back and Watch Again"): Watch Again, the cream button at the page's foot,
        /// and the prototype's start over as plain text over it (the event's next run, for testing).
        /// </summary>
        private static void Again(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, float now, bool interactive = true)
        {
            MakeoverEvent e = s.Event;
            if (s.Game.Finale != MakeoverFinale.Completed || s.Busy(now))
            {
                return;
            }

            // Not while the chest screen still fades off it (a quick second tap on Collect must not land on them).
            bool taps = !app.DrawingCovered && interactive && s.Stage(now) == MakeoverStage.Terrace;
            Kit.SecondaryButton(p, r.Again, e.T("watch"), taps ? () =>
            {
                s.Watch(app.Now);
                app.Sound.Play(SoundCue.Click);
            } : (Action?)null, style: PopupDesign.Label);
            // The start over: plain text in the caption's white letters (the floor under it is dark wood at night).
            Box test = RestartBox(r);
            p.Mark("ui.button.text");
            p.Mark("font.shop");
            p.Text(e.T("again"), test.CenterX, test.CenterY, NavigationSkin.Balance, C.TextOnColor, test.Width,
                test.Height * 0.36f / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
            if (taps)
            {
                p.Hit(Kit.Touch(p, test), () =>
                {
                    s.Restart(app.Now);
                    app.Sound.Play(SoundCue.Click);
                });
            }
        }

        /// <summary>The prototype's start over over Watch Again (the preview's taps).</summary>
        internal static Box RestartBox(MakeoverRegions r) =>
            new Box(r.Again.Left + (r.Again.Width * 0.1f), r.Again.Top - (r.Unit * MakeoverLook.Gap) - r.Again.Height, r.Again.Right - (r.Again.Width * 0.1f),
                r.Again.Top - (r.Unit * MakeoverLook.Gap));

        // ---- The explainer -----------------------------------------------------------------------------------------------------

        /// <summary>
        /// The (i)'s explainer over the page (the game's, <see cref="Explainer"/>): side by side under the timer, the chests on the
        /// bar (at the left, its arrow up to the bar) and the currency's plaque (at the right, its arrow up to it; <c>explain.currency</c>); then the pointing
        /// hand where the next piece goes, its caption on the side of the hand with room, clear of the two (left out once the
        /// terrace is done or while a piece appears: no hand shows then); "Tap to continue" under all of them.
        /// </summary>
        public static Explainer Guide(IPainter p, DesignApp app, MakeoverSession s)
        {
            Explainer ex = Guide(p, app, s, null, new Box(0f, 0f, 0f, 0f));
            MakeoverEvent e = s.Event;
            if (e.SketchPicture == null)
            {
                return ex;
            }

            // The magnifier in the footer (since 2026-12-21): its caption over it, its arrow down onto it, first.
            MakeoverRegions r = Regions(p, e);
            var magnifier = new ExplainItem(e.T("explain.magnifier")) { CaptionUnits = 44f };
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            (_, _, Box block) = Explainers.Caption(p, magnifier.At(safe.CenterX, safe.CenterY));
            Box part = MakeoverLook.Magnifier(r);
            float margin = p.U(ExplainerLook.MarginUnits), arrow = p.U(120f);
            // Over the magnifier, else at the left (its arrow slanting onto it) when a lit hand or a caption stands there.
            float cy = part.Top - arrow - (block.Height / 2f);
            float over = Math.Max(safe.Left + margin + (block.Width / 2f), Math.Min(safe.Right - margin - (block.Width / 2f), part.CenterX));
            float left = safe.Left + margin + (block.Width / 2f);
            foreach (float x in new[] { over, left })
            {
                magnifier.At(x, cy);
                if (Clear(Explainers.Caption(p, magnifier).Block, p, ex))
                {
                    break;
                }
            }

            magnifier
                .SpotCircle(part.CenterX, part.CenterY, part.Width / 2f, 8f)
                .ArrowTo(part, ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
            ex.Items.Insert(0, magnifier);
            ex.TapY = Math.Min(ex.TapY, part.Top - arrow - block.Height - p.U(70f));
            return ex;
        }

        static bool Clear(Box box, IPainter p, Explainer ex)
        {
            foreach (ExplainItem item in ex.Items)
            {
                if (box.Overlaps(Explainers.Caption(p, item).Block))
                {
                    return false;
                }

                foreach ((Box spot, _, _, _) in item.Spots)
                {
                    if (box.Overlaps(spot))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// The explainer with <paramref name="first"/> of the event's own first (Earth Day's magnifier): at the left under the
        /// timer, lit and pointed at <paramref name="part"/>, the currency at the right beside it and the chests in the middle under
        /// the two.
        /// </summary>
        public static Explainer Guide(IPainter p, DesignApp app, MakeoverSession s, ExplainItem? first, Box part)
        {
            MakeoverEvent e = s.Event;
            MakeoverGame game = s.Game;
            float u = p.U(1f);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            MakeoverRegions r = Regions(p, e);
            var ex = new Explainer { Logo = e.ShowsLogo ? e.DrawLogo : (Action<IPainter, Box>?)null, LogoBox = r.Logo };
            float margin = p.U(ExplainerLook.MarginUnits), arrow = p.U(120f), gap = p.U(36f);

            var chests = new ExplainItem(e.T("explain.chests")) { CaptionUnits = 44f };
            var currency = new ExplainItem(e.T("explain.currency")) { CaptionUnits = 44f };
            (_, _, Box chestsBlock) = Explainers.Caption(p, chests);
            (_, _, Box currencyBlock) = Explainers.Caption(p, currency);
            float bandH = Math.Max(chestsBlock.Height, currencyBlock.Height);
            bool hand = !game.Finished && !s.Busy(app.Now);
            // The first of the hands (each piece that can be built has one).
            var markers = hand ? Markers(r, s) : null;
            Box marker = markers != null && markers.Count > 0 ? markers[0].Touch : new Box(0f, 0f, 0f, 0f);
            hand = hand && markers != null && markers.Count > 0;

            // The two side by side under the timer, or under the hand when the hand stands there (it is lit: no caption on it).
            float bandTop = r.Header.Bottom + arrow;
            if (hand && marker.Top < bandTop + bandH + gap)
            {
                bandTop = Math.Max(bandTop, marker.Bottom + gap);
            }

            float bandBottom;
            if (first != null)
            {
                // Two rows: the event's own first at the left and the currency at the right, each under its part; the chests in the
                // middle under them, its arrow rising between the two onto the bar.
                (_, _, Box firstBlock) = Explainers.Caption(p, first);
                float rowH = Math.Max(firstBlock.Height, currencyBlock.Height);
                first.At(safe.Left + margin + (firstBlock.Width / 2f), bandTop + (firstBlock.Height / 2f))
                    .SpotCircle(part.CenterX, part.CenterY, part.Width / 2f, 8f)
                    .ArrowTo(part, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f);
                ex.Items.Add(first);
                currency.At(safe.Right - margin - (currencyBlock.Width / 2f), bandTop + (currencyBlock.Height / 2f))
                    .Spot(r.Plaque, 8f, (r.Plaque.Height / 2f / u) + 8f)
                    .ArrowTo(r.Plaque, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f);
                float second = bandTop + rowH + gap;
                if (hand && marker.Top < second + chestsBlock.Height + gap && marker.Bottom > second - gap)
                {
                    second = Math.Max(second, marker.Bottom + gap);
                }

                float along = Math.Max(0.1f, Math.Min(0.9f, (safe.CenterX - r.Bar.Left) / Math.Max(1f, r.Bar.Width)));
                chests.At(safe.CenterX, second + (chestsBlock.Height / 2f))
                    .Spot(r.Bar, 8f, (r.Bar.Height / 2f / u) + 8f)
                    .ArrowTo(r.Bar, ExplainerEdge.Bottom, ExplainerEdge.Top, along);
                ex.Items.Add(chests);
                ex.Items.Add(currency);
                bandBottom = second + chestsBlock.Height;
            }
            else
            {
                bandBottom = bandTop + bandH;
                chests.At(safe.Left + margin + (chestsBlock.Width / 2f), bandTop + (chestsBlock.Height / 2f))
                    .Spot(r.Bar, 8f, (r.Bar.Height / 2f / u) + 8f)
                    .ArrowTo(r.Bar, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.3f);
                ex.Items.Add(chests);
                currency.At(safe.Right - margin - (currencyBlock.Width / 2f), bandTop + (currencyBlock.Height / 2f))
                    .Spot(r.Plaque, 8f, (r.Plaque.Height / 2f / u) + 8f)
                    .ArrowTo(r.Plaque, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f);
                ex.Items.Add(currency);
            }

            float lowest = bandBottom;
            if (hand)
            {
                var item = new ExplainItem(e.T("explain.hand")) { CaptionUnits = 44f };
                (_, _, Box block) = Explainers.Caption(p, item);
                // Over the hand when there is room between it and the two, else under the hand, else under the two.
                float overTop = marker.Top - arrow - block.Height;
                float cy;
                bool above;
                if (marker.Top > bandBottom && overTop >= bandBottom + gap)
                {
                    cy = overTop + (block.Height / 2f);
                    above = true;
                }
                else
                {
                    float under = Math.Max(marker.Bottom + arrow, marker.Bottom < (first != null ? bandBottom : bandTop) ? bandBottom + gap : 0f);
                    cy = under + (block.Height / 2f);
                    above = false;
                }

                item.At(safe.CenterX, cy)
                    .Spot(marker, 10f, 40f)
                    .ArrowTo(marker, above ? ExplainerEdge.Top : ExplainerEdge.Bottom, above ? ExplainerEdge.Bottom : ExplainerEdge.Top, 0.5f);
                ex.Items.Add(item);
                lowest = Math.Max(lowest, Math.Max(marker.Bottom, cy + (block.Height / 2f)));
            }

            ex.TapY = Math.Min(safe.Bottom - p.U(120f), lowest + p.U(150f));
            return ex;
        }
    }
}
