using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Rooftop Romance as a makeover (the owner's Rooftop_Romance_Full.zip of 2026-12-18): the terrace's plan
    /// (<see cref="RooftopPlan"/>), its hearts, its file <c>rooftop-romance.txt</c>, its finale video and sound, its 862 × 1825
    /// scene drawn by <see cref="RooftopRomanceScreen.Scene"/>, its slots <c>ui.minigame.rooftop.*</c>, its texts
    /// <c>minigame.rooftop.*</c>, its colours, logo, heart, chests and the Heart Week window's time left.
    /// </summary>
    public sealed class RooftopEvent : MakeoverEvent
    {
        private static readonly MakeoverSlots RooftopSlots = new MakeoverSlots("ui.minigame.rooftop", "hearts", "heart");

        private static readonly MakeoverColors RooftopColors = new MakeoverColors(C.RooftopLogoOutline, C.RooftopHeartTop, C.RooftopHeart,
            C.RooftopHeartDeep, C.RooftopMarkerEdge, C.RooftopMarkerRing, C.RooftopMarkerShade, C.RooftopTipFace, C.RooftopTipInk,
            C.RooftopFinaleBlack, ProgressTints.Pink);

        /// <summary>The event (it keeps no state of its own, so the page's helpers and the session share it).</summary>
        public static readonly RooftopEvent Instance = new RooftopEvent();
        public override MakeoverPlan Plan => RooftopPlan.Plan;

        public override string FileName => "rooftop-romance.txt";

        public override string TrackName => RooftopRomanceSession.TrackName;

        public override MakeoverVideo Video => RooftopFinaleLook.Video;

        public override float SceneWidth => RooftopScene.Width;

        public override float SceneHeight => RooftopScene.Height;

        public override MakeoverSlots Slots => RooftopSlots;

        public override string TextPrefix => "minigame.rooftop";

        public override MakeoverColors Colors => RooftopColors;

        public override string Still => RooftopRomanceScreen.Still;

        public override string Blurred => RooftopRomanceScreen.Blurred;

        public override string HandPicture => RooftopRomanceScreen.HandPicture;

        public override float Seconds(int step) => RooftopRomanceLook.Seconds(step);

        /// <summary>The footer with the red back, the time, (i) and the magnifier (the owner's word of 2026-12-21, as Earth Day's); the header keeps the logo and the bar.</summary>
        public override bool HasFooter => true;

        public override Rgba BandColor => C.RooftopBand;

        public override Rgba BandEdgeColor => C.RooftopBandEdge;

        /// <summary>The owner's pencil sketch of the finished terrace (2026-12-21).</summary>
        public override string? SketchPicture => RooftopRomanceScreen.SketchPicture;

        public override void DrawScene(IPainter p, MakeoverRegions r, MakeoverSession s, float now) => RooftopRomanceScreen.Scene(p, r, s, now);

        public override (float X, float Y) Anchor(MakeoverSession s, int step) => RooftopRomanceLook.Anchor(step);

        public override void DrawLogo(IPainter p, Box box) => RooftopRomanceScreen.DrawLogo(p, box);

        public override void DrawCurrency(IPainter p, Box box) => RooftopRomanceScreen.Heart(p, box);

        public override void DrawChest(IPainter p, Box box, int chapter, bool grand, bool open) => RooftopRomanceScreen.Chest(p, box, grand);

        public override TimeSpan TimeLeft(DesignApp app) => HeartWeekLook.EndsAt(app.LocalNow) - app.LocalNow;
    }

    /// <summary>Rooftop Romance's page on the playtest (<see cref="MakeoverSession"/> for <see cref="RooftopEvent"/>).</summary>
    public sealed class RooftopRomanceSession : MakeoverSession
    {
        /// <summary>The finale video's sound (<c>playtest/audio/rooftop-finale.m4a</c>, the APK's asset).</summary>
        public const string TrackName = "rooftop-finale";

        /// <summary>The game read from <c>rooftop-romance.txt</c> in <paramref name="folder"/> (none: not kept).</summary>
        public RooftopRomanceSession(string? folder)
            : base(RooftopEvent.Instance, folder)
        {
        }
    }

    /// <summary>
    /// Rooftop Romance's page (the generic <see cref="MakeoverScreen"/> for <see cref="RooftopEvent"/>) and its own drawing: the
    /// owner's terrace with the night fading in and the linen over the table, the title as a logo, his heart, glove and chests.
    /// </summary>
    public static class RooftopRomanceScreen
    {
        /// <summary>A layer's picture by the painter's name (the Decor folder).</summary>
        public static string Picture(string picture) => PainterBase.DecorPrefix + OwnerPictures.RooftopFile(picture);

        public static readonly string Day = Picture(OwnerPictures.RooftopDay);

        public static readonly string Night = Picture(OwnerPictures.RooftopNight);

        /// <summary>The finale's still with the heroes (the video's last frame) and its blurred copy, by the painter's names.</summary>
        public static readonly string Still = Picture(OwnerPictures.RooftopFinaleStill);

        /// <summary>The owner's pencil sketch of the finished terrace (the magnifier's card).</summary>
        public static readonly string SketchPicture = Picture(OwnerPictures.RooftopSketch);

        public static readonly string Blurred = Picture(OwnerPictures.RooftopFinaleBlur);

        /// <summary>A video frame by the painter's name (drawn as the heroes' takes, decoded on demand).</summary>
        public static string FramePicture(int index) => RooftopEvent.Instance.FramePicture(index);

        /// <summary>The page's regions.</summary>
        public static MakeoverRegions Regions(IPainter p) => MakeoverScreen.Regions(p, RooftopEvent.Instance);

        /// <summary>The finale's chest screen on this page for <paramref name="chest"/>.</summary>
        public static MakeoverFinaleRegions FinaleRegions(IPainter p, MakeoverChest chest) => MakeoverScreen.FinaleRegions(p, chest);

        /// <summary>Rooftop Romance's page at <paramref name="app"/>'s now.</summary>
        public static void Draw(IPainter p, DesignApp app, float since) => MakeoverScreen.Draw(p, app, app.Rooftop, since);

        /// <summary>Skip's box on this page (the preview's taps).</summary>
        internal static Box SkipBox(IPainter p, MakeoverSession s) => MakeoverScreen.SkipBox(p, s);

        /// <summary>The chests on the bar now (the preview's taps).</summary>
        internal static List<(int Chapter, Box Box)> ChestsOf(IPainter p, MakeoverSession s, float now) => MakeoverScreen.ChestsOf(p, s, now);

        /// <summary>The marker's touch box for step <paramref name="step"/> on this page (the preview's taps).</summary>
        internal static Box MarkerTouch(IPainter p, MakeoverSession s, int step) => MakeoverScreen.MarkerTouch(p, s, step);

        /// <summary>The (i)'s explainer over the page.</summary>
        public static Explainer Guide(IPainter p, DesignApp app) => MakeoverScreen.Guide(p, app, app.Rooftop);

        /// <summary>The terrace's slots (<see cref="RooftopEvent.Slots"/>).</summary>
        private static MakeoverSlots Slots => RooftopEvent.Instance.Slots;

        // ---- The scene ---------------------------------------------------------------------------------------------------------

        /// <summary>
        /// The owner's terrace: its edges mirrored out beside it on a wider screen, the sky's top row carried up over the free
        /// height on a taller one, then every layer in z order as the progress shows it (the step just bought appearing), and the next step's objects
        /// faint in their places, breathing (the plan's sketch of the scene to come), while nothing appears and the terrace is not
        /// done (never the night, the whole sky).
        /// </summary>
        internal static void Scene(IPainter p, MakeoverRegions r, MakeoverSession s, float now)
        {
            p.Mark(Slots.Ground);
            p.FillRect(r.Screen, C.RooftopBackdrop);
            MakeoverGame game = s.Game;
            float night = !game.IsBuilt(RooftopScene.NightStep) ? 0f : s.Since(RooftopScene.NightStep, now) is float t && t >= 0f ? MakeoverLook.Fade(t, RooftopRomanceLook.NightSeconds) : 1f;
            if (r.Scene.Top > r.Screen.Top + 0.5f)
            {
                var band = new Box(r.Scene.Left, r.Screen.Top, r.Scene.Right, r.Scene.Top + 1f);
                TopRow(p, Day, band);
                if (night > 0f)
                {
                    p.PushAlpha(night);
                    TopRow(p, Night, band);
                    p.PopAlpha();
                }
            }

            if (r.Scene.Left > r.Screen.Left + 0.5f)
            {
                Sides(p, r, Day);
                if (night > 0f)
                {
                    p.PushAlpha(night);
                    Sides(p, r, Night);
                    p.PopAlpha();
                }

                p.FillRect(new Box(r.Screen.Left, r.Scene.Top, r.Scene.Left, r.Scene.Bottom), C.RooftopBackdrop.WithAlpha(0.35f));
                p.FillRect(new Box(r.Scene.Right, r.Scene.Top, r.Screen.Right, r.Scene.Bottom), C.RooftopBackdrop.WithAlpha(0.35f));
            }

            p.PushClip(r.Scene);
            int built = game.Built, bought = s.BoughtStep;
            float since = s.Since(bought, now);
            bool sketch = !game.Finished && !s.Busy(now);
            float faint = MakeoverLook.Sketch(now);
            foreach (RooftopLayer l in RooftopScene.Layers)
            {
                if (!RooftopRomanceLook.Shown(l, built, bought, since))
                {
                    // The objects of every piece that can be built now faint in their places, breathing, in their own order.
                    if (sketch && game.CanBuild(l.Step) && !l.Background)
                    {
                        p.Mark(Slots.Sketch);
                        Layer(p, r, l, faint, 1f, 0f, shadow: false);
                    }

                    continue;
                }

                if (l.Step == bought && since >= 0f)
                {
                    if (l.Background)
                    {
                        Layer(p, r, l, MakeoverLook.Fade(since, RooftopRomanceLook.NightSeconds), 1f, 0f);
                    }
                    else if (bought == RooftopScene.LinenStep)
                    {
                        // The owner's Rooftop_Romance.html fades the linen in place over the table (as the night), with no
                        // grow: the two tables share their foot (his README), so the linen covers the table exactly.
                        Layer(p, r, l, MakeoverLook.Fade(since, RooftopRomanceLook.AppearSeconds), 1f, 0f);
                    }
                    else
                    {
                        (float alpha, float scale, float up) = MakeoverLook.Appear(since);
                        Layer(p, r, l, alpha, scale, up);
                    }
                }
                else
                {
                    Layer(p, r, l, 1f, 1f, 0f);
                }
            }

            p.PopClip();
        }

        /// <summary>
        /// The picture's edges mirrored out beside the scene on a wider screen (a tablet), so the terrace runs on past its sides
        /// (the band dimmed a little in the plum, outside the scene proper).
        /// </summary>
        private static void Sides(IPainter p, MakeoverRegions r, string picture)
        {
            if (!(p.SpriteSize(picture) is (int Width, int Height) size) || size.Width <= 0)
            {
                return;
            }

            float band = r.Scene.Left - r.Screen.Left, k = band / r.Scale * size.Width / RooftopScene.Width;
            float cy = r.Scene.CenterY;
            p.PushSquash(-1f, 1f, r.Scene.Left, cy);
            p.SpritePart(picture, new Box(0f, 0f, k, size.Height), new Box(r.Scene.Left, r.Scene.Top, r.Scene.Left + band, r.Scene.Bottom));
            p.PopTransform();
            p.PushSquash(-1f, 1f, r.Scene.Right, cy);
            p.SpritePart(picture, new Box(size.Width - k, 0f, size.Width, size.Height), new Box(r.Scene.Right - band, r.Scene.Top, r.Scene.Right, r.Scene.Bottom));
            p.PopTransform();
        }

        /// <summary>The picture's top row stretched over <paramref name="band"/> (the sky above the scene on a taller screen).</summary>
        private static void TopRow(IPainter p, string picture, Box band)
        {
            if (p.SpriteSize(picture) is (int Width, int Height) size && size.Width > 0)
            {
                p.SpritePart(picture, new Box(0f, 0f, size.Width, 1f), band);
            }
        }

        /// <summary>
        /// One layer: its contact shadow, then its picture, stretched to its box (the owner's "no preserve aspect"), mirrored about
        /// its middle when flipped, faded, grown and lifted as it appears about its foot.
        /// </summary>
        private static void Layer(IPainter p, MakeoverRegions r, RooftopLayer l, float alpha, float scale, float up, bool shadow = true)
        {
            string picture = Picture(l.Picture);
            if (!(p.SpriteSize(picture) is (int Width, int Height) size) || size.Width <= 0)
            {
                return;
            }

            p.Mark(l.Background ? Slots.Ground : Slots.Layer);
            Box box = RooftopRomanceLook.Layer(r, l);
            bool moved = scale != 1f || up != 0f;
            if (alpha < 1f)
            {
                p.PushAlpha(alpha);
            }

            if (moved)
            {
                (float px, float py) = MakeoverLook.Pivot(box);
                p.PushTransform(0f, -up * r.Scale, scale, px, py);
            }

            if (l.Flip)
            {
                p.PushSquash(-1f, 1f, box.CenterX, box.CenterY);
            }

            if (shadow && l.ShadowPicture != null && p.SpriteSize(Picture(l.ShadowPicture)) is { } under && under.Width > 0)
            {
                p.Mark(Slots.Shadow);
                p.SpritePart(Picture(l.ShadowPicture), new Box(0f, 0f, under.Width, under.Height), RooftopRomanceLook.Shadow(r, l));
            }

            p.SpritePart(picture, new Box(0f, 0f, size.Width, size.Height), box);
            if (l.Flip)
            {
                p.PopTransform();
            }

            if (moved)
            {
                p.PopTransform();
            }

            if (alpha < 1f)
            {
                p.PopAlpha();
            }
        }

        /// <summary>The title as a logo (no picture of the owner's yet): "Rooftop" in gold over "Romance" in pink, chunky letters in a deep wine outline, leaning a little.</summary>
        internal static void DrawLogo(IPainter p, Box box)
        {
            p.Mark(Slots.Logo);
            p.Mark("font.shop");
            (string first, string second) = OfferStyleLook.LogoLines(PlaytestText.T("minigame.rooftop.title"));
            TypeStyle style = NavigationSkin.Title;
            var gold = new TextLook(C.OfferLogoGoldTop, C.OfferLogoGold, C.RooftopLogoOutline, 0.11f, 0.07f, 0.3f);
            var pink = new TextLook(C.RooftopLogoPinkTop, C.RooftopLogoPink, C.RooftopLogoOutline, 0.11f, 0.07f, 0.3f);
            p.PushRotate(-3f, box.CenterX, box.CenterY);
            if (second.Length == 0)
            {
                p.Text(first, box.CenterX, box.CenterY, style, gold.FillTop, box.Width, box.Height * 0.62f / p.U(style.Size), gold);
            }
            else
            {
                float h1 = box.Height * 0.46f, h2 = box.Height - h1;
                p.Text(first, box.CenterX, box.Top + (h1 * 0.55f), style, gold.FillTop, box.Width, h1 * 0.8f / p.U(style.Size), gold);
                p.Text(second, box.CenterX, box.Top + h1 + (h2 * 0.42f), style, pink.FillTop, box.Width, h2 * 0.84f / p.U(style.Size), pink);
            }

            p.PopTransform();
        }

        /// <summary>
        /// A checkpoint on the bar: only chests (the base plan's "a bar with intermediate chests"): the owner's blue chest with a
        /// heart for a chapter and his crowned red and gold chest at the end (his pictures sent after the first look); Heart Week's
        /// chests, then the album's, stand in while one is missing.
        /// </summary>
        internal static void Chest(IPainter p, Box box, bool grand)
        {
            p.Mark(Slots.Chest);
            string own = PainterBase.DecorPrefix + (grand ? OwnerPictures.RooftopGrandChest : OwnerPictures.RooftopChest);
            string standIn = PainterBase.DecorPrefix + (grand ? HeartWeekMap.GrandChest : HeartWeekMap.Chest);
            if (!Kit.OwnerPicture(p, own, box) && !Kit.OwnerPicture(p, standIn, box)
                && !Kit.OwnerPicture(p, PainterBase.AlbumPrefix + Bloomlings.Client.Meta.Album.AlbumCatalog.ChestPicture, box))
            {
                Kit.Petal(p, box.Inset(box.Width * 0.12f));
            }
        }

        /// <summary>The owner's heart and glove (sent after the first look), by the painter's names.</summary>
        public static readonly string HeartPicture = PainterBase.DecorPrefix + OwnerPictures.RooftopHeart;

        public static readonly string HandPicture = PainterBase.DecorPrefix + OwnerPictures.RooftopHand;

        /// <summary>The hearts' icon: the owner's glossy red heart in a gold rim, fitted to <paramref name="box"/>; a drawn one while it is missing.</summary>
        internal static void Heart(IPainter p, Box box)
        {
            p.Mark(Slots.Icon);
            if (p.SpriteSize(HeartPicture) is (int Width, int Height) size && size.Width > 0)
            {
                float k = Math.Min(box.Width / size.Width, box.Height / size.Height);
                p.Sprite(HeartPicture, Box.FromCenter(box.CenterX, box.CenterY, size.Width * k, size.Height * k));
                return;
            }

            float[] outline = HeartWeekScreen.HeartPoints(box, 1f);
            float[] face = HeartWeekScreen.HeartPoints(box.Offset(0f, -box.Height * 0.02f), 0.84f);
            float[] top = HeartWeekScreen.HeartPoints(Box.FromCenter(box.CenterX, box.CenterY - (box.Height * 0.1f), box.Width * 0.8f, box.Height * 0.7f), 0.8f);
            p.FillPolygon(outline, outline.Length / 2, C.RooftopHeartDeep);
            p.FillPolygon(face, face.Length / 2, C.RooftopHeart);
            p.PushAlpha(0.55f);
            p.FillPolygon(top, top.Length / 2, C.RooftopHeartTop);
            p.PopAlpha();
            float[] shine = HeartWeekScreen.HeartPoints(Box.FromCenter(box.CenterX - (box.Width * 0.2f), box.CenterY - (box.Height * 0.2f), box.Width * 0.24f, box.Height * 0.2f), 1f);
            p.FillPolygon(shine, shine.Length / 2, Rgba.White.WithAlpha(0.75f));
        }
    }
}
