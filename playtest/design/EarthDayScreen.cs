using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Earth Day as a makeover (the owner's pack of 2026-12-20: "this is the makeover mechanic, we did it with the rooftop date;
    /// reuse the functionality and logic with a new idea and assets"): the park's plan (<see cref="EarthDayPlan"/>), its shovels,
    /// its file <c>earth-day.txt</c>, its finale video and sound, its 887 × 1774 scene drawn by <see cref="EarthDayScreen.Scene"/>
    /// (the cleanup's items tapped away, each step appearing as his Preview.html shows it, the pond's water flowing), its sketch
    /// behind the magnifier, its slots <c>ui.minigame.earthday.*</c>, its texts <c>minigame.earthday.*</c>, its colours, logo,
    /// shovel, chests and the Earth Day week's time left.
    /// </summary>
    public sealed class EarthDayEvent : MakeoverEvent
    {
        private static readonly MakeoverSlots EarthSlots = new MakeoverSlots("ui.minigame.earthday", "shovels", "shovel");

        private static readonly MakeoverColors EarthColors = new MakeoverColors(C.EarthDayLogoOutline, C.EarthDayShovelTop, C.EarthDayShovel,
            C.EarthDayShovelDeep, C.EarthDayMarkerEdge, C.EarthDayMarkerRing, C.EarthDayMarkerShade, C.EarthDayTipFace, C.EarthDayTipInk,
            C.EarthDayFinaleBlack, ProgressTints.Green);

        private static readonly MakeoverVideo FinaleVideo = new MakeoverVideo("earthday-finale-", EarthDayScene.FinaleFrames, EarthDayScene.FinaleFps);

        /// <summary>The event (its page's own state lives in the session, <see cref="EarthDaySession"/>).</summary>
        public static readonly EarthDayEvent Instance = new EarthDayEvent();

        public override MakeoverPlan Plan => EarthDayPlan.Plan;

        public override string FileName => "earth-day.txt";

        public override string TrackName => EarthDaySession.TrackName;

        public override MakeoverVideo Video => FinaleVideo;

        public override float SceneWidth => EarthDayScene.Width;

        public override float SceneHeight => EarthDayScene.Height;

        public override MakeoverSlots Slots => EarthSlots;

        public override string TextPrefix => "minigame.earthday";

        public override MakeoverColors Colors => EarthColors;

        public override string Still => EarthDayScreen.Still;

        public override string Blurred => EarthDayScreen.Blurred;

        /// <summary>The owner's pointing glove (Rooftop Romance's; the Earth Day pack has none of its own).</summary>
        public override string HandPicture => RooftopRomanceScreen.HandPicture;

        public override float Seconds(int step) => EarthDayLook.Seconds(step);

        /// <summary>The scene between a solid header (the bar and the shovels) and a footer ((i), the magnifier, the time, close; the owner's word of 2026-12-21).</summary>
        public override MakeoverRegions Layout(Box screen, Box safe, float u) => EarthDayLook.Page(screen, safe, u, SceneWidth, SceneHeight, EarthDayScene.Sky);

        /// <summary>Three hands at most (the owner's word of 2026-12-21: "too many to choose from, limit it to 3–4").</summary>
        public override int MaxHands => 3;

        /// <summary>The red round back (the owner's word of 2026-12-21: "instead of the cross, the red back button we made", Butterfly Catch's) at the footer's left.</summary>
        public override void DrawClose(IPainter p, Box box, Action? onTap)
        {
            p.Mark("ui.minigame.earthday.back");
            float press = onTap != null && p.Pressed(box) ? 0.92f : 1f;
            p.PushTransform(0f, 0f, press, box.CenterX, box.CenterY);
            bool drawn = Kit.OwnerPicture(p, EarthDayScreen.BackPicture, box);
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

        /// <summary>No logo in the header (the owner's word of 2026-12-21).</summary>
        public override bool ShowsLogo => false;

        /// <summary>A tap on a piece of litter sweeps its whole pile into the bin (<see cref="EarthDayLook.Piles"/>).</summary>
        public override IReadOnlyList<string> CleanupGroup(MakeoverSession s, string item)
        {
            IReadOnlyList<string> pile = EarthDayLook.Pile(item);
            return pile.Count > 0 ? pile : new[] { item };
        }

        /// <summary>While the broom sweeps a pile no other tap is taken and no hand shows.</summary>
        public override bool CleanupBusy(MakeoverSession s, float now)
        {
            (float at, int count) = EarthDayScreen.LastSweep(s);
            return at >= 0f && now - at < EarthDayLook.SweepSeconds(count);
        }

        public override void DrawScene(IPainter p, MakeoverRegions r, MakeoverSession s, float now) => EarthDayScreen.Scene(p, r, s, now);

        public override void SceneTaps(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, float now) => EarthDayScreen.SceneTaps(p, app, r, s, now);

        public override (float X, float Y) Anchor(MakeoverSession s, int step)
        {
            if (step == Plan.CleanupStep)
            {
                return CleanupTarget(s) is string item ? EarthDayLook.HandAt(item) : EarthDayLook.LawnAnchor;
            }

            return EarthDayLook.Anchor(step);
        }

        public override void DrawLogo(IPainter p, Box box) => EarthDayScreen.DrawLogo(p, box);

        public override void DrawCurrency(IPainter p, Box box) => EarthDayScreen.Shovel(p, box);

        public override void DrawChest(IPainter p, Box box, int chapter, bool grand, bool open) => EarthDayScreen.Chest(p, box, chapter, open);

        public override TimeSpan TimeLeft(DesignApp app) => EarthDayLook.EndsAt(app.LocalNow) - app.LocalNow;

        public override void HeaderExtras(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, bool taps) => EarthDayScreen.Magnifier(p, app, r, s, taps);

        public override bool DrawOverlay(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, float now) => EarthDayScreen.Sketch(p, app, r, s, now);

        /// <summary>The cleanup's hand on the litter nearest the park's path (<see cref="EarthDayLook.CleanupHand"/>).</summary>
        public override string? CleanupTarget(MakeoverSession s) => EarthDayLook.CleanupHand(s.Game.Remaining);

        /// <summary>The litter under a tap on the cleanup's hand (his ellipses, <see cref="EarthDayLook.HitItem"/>).</summary>
        public override string? CleanupAt(MakeoverRegions r, MakeoverSession s, float x, float y) =>
            EarthDayLook.HitItem((x - r.Scene.Left) / r.Scale, (y - r.Scene.Top) / r.Scale, s.Game.Remains);

        /// <summary>The system back closes the sketch first.</summary>
        public override bool Back(MakeoverSession s, float now) => s is EarthDaySession e && e.CloseSketch(now);

        /// <summary>The first entry shows the owner's sketch (his README: "on the first entry show the sketch, then through the magnifier"), once.</summary>
        public override void Entered(MakeoverSession s, float now)
        {
            if (!(s is EarthDaySession e))
            {
                return;
            }

            e.Quiet(now);
            if (!s.Game.HasFlag(EarthDayPlan.SketchSeen))
            {
                e.OpenSketch(now);
                s.Mark(EarthDayPlan.SketchSeen);
            }
        }

        public override void Reset(MakeoverSession s, float now)
        {
            if (s is EarthDaySession e)
            {
                e.ForgetPage(now);
            }
        }

        /// <summary>The (i)'s explainer: the magnifier first, then the chests, the shovels and the hand.</summary>
        public override Explainer Guide(IPainter p, DesignApp app, MakeoverSession s)
        {
            MakeoverRegions r = MakeoverScreen.Regions(p, this);
            Explainer ex = MakeoverScreen.Guide(p, app, s);
            // The magnifier in the footer (since 2026-12-21): its caption over it at the left, its arrow down onto it, first.
            var magnifier = new ExplainItem(PlaytestText.T("minigame.earthday.explain.magnifier")) { CaptionUnits = 44f };
            (_, _, Box block) = Explainers.Caption(p, magnifier);
            Box part = EarthDayLook.Magnifier(r);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            float margin = p.U(ExplainerLook.MarginUnits), arrow = p.U(120f);
            magnifier.At(Math.Max(safe.Left + margin + (block.Width / 2f), Math.Min(safe.Right - margin - (block.Width / 2f), part.CenterX)), part.Top - arrow - (block.Height / 2f))
                .SpotCircle(part.CenterX, part.CenterY, part.Width / 2f, 8f)
                .ArrowTo(part, ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
            ex.Items.Insert(0, magnifier);
            ex.TapY = Math.Min(ex.TapY, part.Top - arrow - block.Height - p.U(70f));
            return ex;
        }
    }

    /// <summary>
    /// Earth Day's page on the playtest (<see cref="MakeoverSession"/> for <see cref="EarthDayEvent"/>) with the page's own state:
    /// the sketch open or closing, when the player last did something (the hint ring waits for a quiet moment), and the water's
    /// frame last shown (kept while the next one decodes).
    /// </summary>
    public sealed class EarthDaySession : MakeoverSession
    {
        /// <summary>The finale video's sound (<c>playtest/audio/earthday-finale.m4a</c>, the APK's asset).</summary>
        public const string TrackName = "earthday-finale";

        /// <summary>The game read from <c>earth-day.txt</c> in <paramref name="folder"/> (none: not kept).</summary>
        public EarthDaySession(string? folder)
            : base(EarthDayEvent.Instance, folder)
        {
        }

        /// <summary>When the sketch opened (−1: not open) and when it began to close (−1: not closing).</summary>
        public float SketchAt { get; private set; } = -1f;

        public float SketchClosedAt { get; private set; } = -1f;

        /// <summary>Whether the sketch is up (open, not closing).</summary>
        public bool SketchOpen => SketchAt >= 0f && SketchClosedAt < 0f;

        /// <summary>When the player last did something on the page (opening it, closing the sketch, a tap on the scene).</summary>
        public float QuietSince { get; private set; }

        /// <summary>The water's frame last drawn (−1: none yet), shown again while the next one decodes.</summary>
        public int WaterShown { get; set; } = -1;

        /// <summary>Opens the owner's sketch over the scene (the first entry, the magnifier).</summary>
        public void OpenSketch(float now)
        {
            SketchAt = now;
            SketchClosedAt = -1f;
            CloseTip();
        }

        /// <summary>Starts closing the sketch; false when it was not open.</summary>
        public bool CloseSketch(float now)
        {
            if (!SketchOpen)
            {
                return false;
            }

            SketchClosedAt = now;
            QuietSince = now;
            return true;
        }

        /// <summary>A moment of the player's (the hint ring waits after it).</summary>
        public void Quiet(float now) => QuietSince = now;

        /// <summary>The page's own state forgotten (the session's jump or start over).</summary>
        public void ForgetPage(float now)
        {
            SketchAt = -1f;
            SketchClosedAt = -1f;
            QuietSince = now;
        }
    }

    /// <summary>
    /// Earth Day's page (the generic <see cref="MakeoverScreen"/> for <see cref="EarthDayEvent"/>) and its own drawing: the owner's
    /// park with its light changing, the litter lifted away, each step's objects appearing by his Preview.html, the water's loop
    /// over the wet pond, the hint ring, the magnifier and the sketch, the title as a logo, his shovel and chests.
    /// </summary>
    public static class EarthDayScreen
    {
        /// <summary>The Home bubble's key (the win's shovels fly into it).</summary>
        public const string BubbleKey = "minigame:earthday";

        /// <summary>A picture by the painter's name (the Decor folder).</summary>
        public static string Picture(string picture) => PainterBase.DecorPrefix + OwnerPictures.EarthDayFile(picture);

        /// <summary>The finale's still with the heroes (the video's last frame) and its blurred copy, by the painter's names.</summary>
        public static readonly string Still = Picture(OwnerPictures.EarthDayFinaleStill);

        public static readonly string Blurred = Picture(OwnerPictures.EarthDayFinaleBlur);

        /// <summary>The owner's shovel, magnifier and sketch, by the painter's names.</summary>
        public static readonly string ShovelPicture = Picture(OwnerPictures.EarthDayShovel);

        public static readonly string ZoomPicture = Picture(OwnerPictures.EarthDayZoom);

        public static readonly string SketchPicture = Picture(OwnerPictures.EarthDaySketch);

        /// <summary>Each layer's picture by the painter's name, in the scene's order (made once).</summary>
        private static readonly string[] LayerPictures = Names();

        /// <summary>The chests' pictures, closed then open, by chapter (made once).</summary>
        private static readonly string[] ChestPictures = Chests();

        /// <summary>The water's frames by the painter's names (made once).</summary>
        private static readonly string[] WaterPictures = WaterNames();

        /// <summary>The water's frames asked for ahead of the one shown.</summary>
        private const int WaterAhead = 4;

        private static string[] Names()
        {
            var names = new string[EarthDayScene.Layers.Length];
            for (int i = 0; i < names.Length; i++)
            {
                names[i] = Picture(EarthDayScene.Layers[i].Picture);
            }

            return names;
        }

        private static string[] Chests()
        {
            IReadOnlyList<string> chests = EarthDayPlan.ChestNames;
            var names = new string[chests.Count * 2];
            for (int i = 0; i < chests.Count; i++)
            {
                names[2 * i] = Picture(OwnerPictures.EarthDayChest(chests[i], false));
                names[(2 * i) + 1] = Picture(OwnerPictures.EarthDayChest(chests[i], true));
            }

            return names;
        }

        private static string[] WaterNames()
        {
            var names = new string[EarthDayScene.WaterFrames];
            for (int i = 0; i < names.Length; i++)
            {
                names[i] = PainterBase.HeroMotionPrefix + EarthDayLook.WaterName(i);
            }

            return names;
        }

        /// <summary>The page's regions.</summary>
        public static MakeoverRegions Regions(IPainter p) => MakeoverScreen.Regions(p, EarthDayEvent.Instance);

        /// <summary>Earth Day's page at <paramref name="app"/>'s now.</summary>
        public static void Draw(IPainter p, DesignApp app, float since) => MakeoverScreen.Draw(p, app, app.EarthDay, since);

        /// <summary>The (i)'s explainer over the page.</summary>
        public static Explainer Guide(IPainter p, DesignApp app) => EarthDayEvent.Instance.Guide(p, app, app.EarthDay);

        private static MakeoverSlots Slots => EarthDayEvent.Instance.Slots;

        // ---- The scene ---------------------------------------------------------------------------------------------------------

        /// <summary>
        /// The owner's park: its edges mirrored out beside it on a wider screen, the sky's top row carried up over the free height on
        /// a taller one, then every layer in z order as the pieces built show it: the cleanup's items until each is tapped away (lifting,
        /// shrinking and fading), the step just built appearing by his Preview.html (the park's light and the wet pond fading over
        /// what they replace, the bud fading under the opening lotus, everything else growing from its pivot after its delay), the
        /// water's loop over the wet pond; then the hint ring round the hand's item while litter remains.
        /// </summary>
        internal static void Scene(IPainter p, MakeoverRegions r, MakeoverSession s, float now)
        {
            p.Mark(Slots.Ground);
            p.FillRect(r.Screen, C.EarthDayBackdrop);
            MakeoverGame game = s.Game;
            int built = game.Built, bought = s.BoughtStep;
            float since = s.Since(bought, now);
            bool appearing = bought > 0 && since >= 0f && since < EarthDayLook.Seconds(bought);

            // The park's light round the scene (the one showing; the new one fading over it while it appears).
            (int under, int over, float fade) = Park(built, bought, since, appearing);
            if (r.Scene.Top > r.Header.Bottom + 0.5f)
            {
                var band = new Box(r.Scene.Left, r.Screen.Top, r.Scene.Right, r.Scene.Top + 1f);
                Around(p, LayerPictures[under], band, null);
                if (over >= 0)
                {
                    p.PushAlpha(fade);
                    Around(p, LayerPictures[over], band, null);
                    p.PopAlpha();
                }
            }

            if (r.Scene.Left > r.Screen.Left + 0.5f)
            {
                Around(p, LayerPictures[under], new Box(0f, 0f, 0f, 0f), r);
                if (over >= 0)
                {
                    p.PushAlpha(fade);
                    Around(p, LayerPictures[over], new Box(0f, 0f, 0f, 0f), r);
                    p.PopAlpha();
                }

                p.FillRect(new Box(r.Screen.Left, r.Scene.Top, r.Scene.Left, r.Scene.Bottom), C.EarthDayBackdrop.WithAlpha(0.35f));
                p.FillRect(new Box(r.Scene.Right, r.Scene.Top, r.Screen.Right, r.Scene.Bottom), C.EarthDayBackdrop.WithAlpha(0.35f));
            }

            p.PushClip(r.Scene);
            MakeoverLayer[] layers = EarthDayScene.Layers;
            for (int i = 0; i < layers.Length; i++)
            {
                MakeoverLayer l = layers[i];
                if (EarthDayLook.IsCleanup(l.Group))
                {
                    // A cleanup item and its shadow: in place until swept (the item then flies into the bin, drawn after the
                    // park; its shadow fades where it lay as it leaves).
                    if (!game.IsCleared(l.Group))
                    {
                        Layer(p, r, l, i, 1f, 1f, 1f, 0f, centre: true);
                    }
                    else if (l.Shadow && Swept(s, l.Group, now) is { } flight && flight.Shadow > 0f)
                    {
                        Layer(p, r, l, i, flight.Shadow, 1f, 1f, 0f, centre: true);
                    }

                    continue;
                }

                if (!l.Shows(built, EarthDayScene.LastStep))
                {
                    // The bud fades under the opening lotus (the owner's 390 ms); what a cross-fade replaces is drawn by it.
                    if (appearing && bought == EarthDayLook.LotusStep && l.Until == bought && l.Id == "lotus_bud")
                    {
                        float bud = EarthDayLook.Bud(since);
                        if (bud > 0f)
                        {
                            Layer(p, r, l, i, bud, 1f, 1f, 0f);
                        }
                    }

                    continue;
                }

                float alphaNow = 1f;
                if (appearing && l.Step == bought)
                {
                    EarthDayPose pose = EarthDayLook.Appear(l, since);
                    if (pose.CrossFade)
                    {
                        if (pose.Alpha < 1f && EarthDayLook.Replaced(l) is MakeoverLayer old)
                        {
                            Layer(p, r, old, Array.IndexOf(layers, old), 1f, 1f, 1f, 0f);
                        }

                        alphaNow = pose.Alpha;
                        Layer(p, r, l, i, pose.Alpha, 1f, 1f, 0f);
                    }
                    else
                    {
                        Layer(p, r, l, i, pose.Alpha, pose.ScaleX, pose.ScaleY, pose.Up);
                    }
                }
                else
                {
                    Layer(p, r, l, i, 1f, 1f, 1f, 0f);
                }

                if (l.Id == EarthDayScene.WaterLayer)
                {
                    Water(p, r, s, l, alphaNow, now);
                }
            }

            Sweep(p, r, s, now);
            Hint(p, r, s, now);
            p.PopClip();
            Bands(p, r);
        }

        // ---- The bands (the owner's word of 2026-12-21) -------------------------------------------------------------------------

        /// <summary>The solid header and footer over the scene's top and foot, each with a leaf-green line along its edge and a soft shade on the scene.</summary>
        private static void Bands(IPainter p, MakeoverRegions r)
        {
            p.Mark("ui.minigame.earthday.band");
            float line = p.U(4f), shade = p.U(EarthDayLook.BandShade);
            p.FillRect(r.Header, C.EarthDayBand);
            p.FillRect(r.Footer, C.EarthDayBand);
            const int strips = 6;
            for (int k = 0; k < strips; k++)
            {
                float a = 0.22f * (1f - (k / (float)strips));
                float h = shade / strips;
                p.FillRect(new Box(r.Header.Left, r.Header.Bottom + (k * h), r.Header.Right, r.Header.Bottom + ((k + 1) * h)), C.EarthDayFinaleBlack.WithAlpha(a));
                p.FillRect(new Box(r.Footer.Left, r.Footer.Top - ((k + 1) * h), r.Footer.Right, r.Footer.Top - (k * h)), C.EarthDayFinaleBlack.WithAlpha(a));
            }

            p.FillRect(new Box(r.Header.Left, r.Header.Bottom - line, r.Header.Right, r.Header.Bottom), C.EarthDayBandEdge);
            p.FillRect(new Box(r.Footer.Left, r.Footer.Top, r.Footer.Right, r.Footer.Top + line), C.EarthDayBandEdge);
        }

        // ---- The sweep (the owner's word and pictures of 2026-12-21) -----------------------------------------------------------

        /// <summary>The red round back (the owner's, Butterfly Catch's <c>Decor/butterfly-back.png</c>).</summary>
        public static readonly string BackPicture = PainterBase.DecorPrefix + OwnerPictures.ButterflyUi("back");

        /// <summary>The broom's and the bin's pictures (the owner's).</summary>
        public static readonly string BroomPicture = Picture(OwnerPictures.EarthDayBroom), BinPicture = Picture(OwnerPictures.EarthDayBin);

        /// <summary>The broom's size in the scene (scene pixels across; its picture's 384 × 405), its bristles' middle and its grip in its picture.</summary>
        private const float BroomWidth = 230f, BristleX = 0.3f, BristleY = 0.76f, GripX = 0.88f, GripY = 0.08f;

        /// <summary>The last tap's sweep on this page: when, and how many items it swept (−1, 0: none).</summary>
        internal static (float At, int Count) LastSweep(MakeoverSession s)
        {
            float last = -1f;
            int count = 0;
            foreach (string id in EarthDayScene.Cleanup)
            {
                float at = s.ClearedAt(id);
                if (at > last)
                {
                    last = at;
                    count = 1;
                }
                else if (at >= 0f && at == last)
                {
                    count++;
                }
            }

            return (last, count);
        }

        /// <summary>A swept item's place in its sweep (its index among the items cleared by the same tap, in the broom's order), or −1.</summary>
        private static int SweepIndex(MakeoverSession s, string id, float at)
        {
            int k = 0;
            foreach (string other in EarthDayLook.Pile(id))
            {
                if (other == id)
                {
                    return k;
                }

                if (s.ClearedAt(other) == at)
                {
                    k++;
                }
            }

            return -1;
        }

        /// <summary>Item <paramref name="id"/>'s flight if a tap on this page swept it (null: never swept here, or in the bin).</summary>
        private static (float X, float Y, float Scale, float Turn, bool Into, float Shadow)? Swept(MakeoverSession s, string id, float now)
        {
            float at = s.ClearedAt(id);
            int k = at >= 0f ? SweepIndex(s, id, at) : -1;
            if (k < 0)
            {
                return null;
            }

            (float x, float y) = EarthDayLook.ItemCentre(id);
            return EarthDayLook.Flight(k, now - at, x, y);
        }

        /// <summary>
        /// The sweep (the owner's word of 2026-12-21: "a broom sweeping, the wind carrying it all into the bin"): his bin on the lawn
        /// while litter remains (bumping as each item lands, hopping away once the last is in), the swept items flying into it (under
        /// it once they drop past its rim), the dust of each stroke and his broom moving from item to item, flicking each.
        /// </summary>
        private static void Sweep(IPainter p, MakeoverRegions r, MakeoverSession s, float now)
        {
            MakeoverGame game = s.Game;
            int step = s.Plan.CleanupStep;
            (float at, int count) = LastSweep(s);
            float t = at >= 0f ? now - at : -1f;
            bool built = game.IsBuilt(step);
            bool leaving = built && s.BoughtStep == step && t >= 0f && t < EarthDayLook.CleanupSeconds;
            if (built && !leaving)
            {
                return;
            }

            // The items flying, those dropping in under the bin.
            if (t >= 0f && t < EarthDayLook.SweepSeconds(count))
            {
                FlyingItems(p, r, s, now, into: true);
            }

            // The bin: bumping as each item lands; leaving once the last one is in.
            float sx = 1f, sy = 1f, alpha = 1f;
            if (t >= 0f)
            {
                for (int k = 0; k < count; k++)
                {
                    (float bx, float by) = EarthDayLook.Bump(t - EarthDayLook.Landing(k));
                    sx = Math.Max(sx, bx);
                    sy = Math.Min(sy, by);
                }

                if (leaving)
                {
                    (float scale, float a) = EarthDayLook.Leave(t - EarthDayLook.Landing(count - 1) - (EarthDayLook.BumpSeconds * 0.5f));
                    sx *= scale;
                    sy *= scale;
                    alpha = a;
                }
            }

            if (alpha > 0.001f && sx > 0.001f)
            {
                p.Mark("ui.minigame.earthday.bin");
                Box bin = MakeoverLook.SceneBox(r, EarthDayLook.BinBox.Left, EarthDayLook.BinBox.Top, EarthDayLook.BinBox.Width, EarthDayLook.BinBox.Height);
                p.PushAlpha(alpha);
                float foot = bin.Bottom - (bin.Height * 0.02f), shadowR = bin.Width * 0.46f * sx;
                p.PushSquash(1f, 0.16f, bin.CenterX, foot);
                p.FillCircle(bin.CenterX, foot, shadowR, C.EarthDayFinaleBlack.WithAlpha(0.22f));
                p.PopTransform();
                p.PushSquash(sx, sy, bin.CenterX, bin.Bottom);
                if (!Kit.OwnerPicture(p, BinPicture, bin))
                {
                    p.FillRect(bin.Inset(bin.Width * 0.12f), C.EarthDayMarkerRing);
                }

                p.PopTransform();
                p.PopAlpha();
            }

            if (t < 0f || t >= EarthDayLook.SweepSeconds(count))
            {
                return;
            }

            FlyingItems(p, r, s, now, into: false);

            // The broom over the swept items, the dust of each stroke under it.
            var points = new List<(float X, float Y)>(count);
            foreach (string[] pile in EarthDayLook.Piles)
            {
                foreach (string id in pile)
                {
                    if (s.ClearedAt(id) == at)
                    {
                        points.Add(EarthDayLook.ItemCentre(id));
                    }
                }
            }

            p.Mark("ui.minigame.earthday.sweep");
            for (int k = 0; k < points.Count; k++)
            {
                float start = EarthDayLook.BroomIn + (k * EarthDayLook.Stroke);
                for (int j = 0; j < 3; j++)
                {
                    if (EarthDayLook.Puff(t - start - (j * 0.06f)) is { } puff)
                    {
                        (float x, float y) = MakeoverLook.At(r, points[k].X + ((j - 1) * 26f), points[k].Y + 18f - puff.Up);
                        p.FillCircle(x, y, 26f * puff.Size * r.Scale, C.EarthDayDust.WithAlpha(puff.Alpha));
                    }
                }
            }

            if (EarthDayLook.Broom(points, t) is { } broom && p.SpriteSize(BroomPicture) is (int Width, int Height) size && size.Width > 0)
            {
                p.Mark("ui.minigame.earthday.broom");
                float w = BroomWidth * r.Scale * broom.Scale, h = w * size.Height / size.Width;
                (float bx, float by) = MakeoverLook.At(r, broom.X, broom.Y);
                bool flip = broom.X > EarthDayLook.Mouth.X;
                float dir = flip ? -1f : 1f;
                // The bristles' middle on the item, a little behind it (away from the bin), the handle up.
                float left = bx - (w * (flip ? 1f - BristleX : BristleX)) - (dir * w * 0.08f), top = by - (h * BristleY);
                var box = new Box(left, top, left + w, top + h);
                float gx = box.Left + (w * (flip ? 1f - GripX : GripX)), gy = box.Top + (h * GripY);
                p.PushAlpha(broom.Alpha);
                p.PushRotate(broom.Swing * dir, gx, gy);
                if (flip)
                {
                    p.PushSquash(-1f, 1f, box.CenterX, box.CenterY);
                }

                p.Sprite(BroomPicture, box);
                if (flip)
                {
                    p.PopTransform();
                }

                p.PopTransform();
                p.PopAlpha();
            }
        }

        /// <summary>The items in flight: <paramref name="into"/> those dropping past the bin's rim (drawn under it), else those still over it.</summary>
        private static void FlyingItems(IPainter p, MakeoverRegions r, MakeoverSession s, float now, bool into)
        {
            MakeoverLayer[] layers = EarthDayScene.Layers;
            for (int i = 0; i < layers.Length; i++)
            {
                MakeoverLayer l = layers[i];
                if (l.Shadow || !EarthDayLook.IsCleanup(l.Group) || l.Id != l.Group || !(Swept(s, l.Id, now) is { } f) || f.Into != into)
                {
                    continue;
                }

                string picture = LayerPictures[i];
                if (!(p.SpriteSize(picture) is (int Width, int Height) size) || size.Width <= 0)
                {
                    continue;
                }

                p.Mark(Slots.Layer);
                Box box = MakeoverLook.SceneBox(r, l.X, l.Y, l.W, l.H);
                (float x, float y) = MakeoverLook.At(r, f.X, f.Y);
                p.PushTransform(x - box.CenterX, y - box.CenterY, f.Scale, box.CenterX, box.CenterY);
                p.PushRotate(f.Turn, box.CenterX, box.CenterY);
                if (l.Flip)
                {
                    p.PushSquash(-1f, 1f, box.CenterX, box.CenterY);
                }

                p.SpritePart(picture, new Box(0f, 0f, size.Width, size.Height), box);
                if (l.Flip)
                {
                    p.PopTransform();
                }

                p.PopTransform();
                p.PopTransform();
            }
        }

        /// <summary>
        /// The park layers showing (their indexes in the scene): the one under, and the one fading over it while its step appears
        /// (−1: none) with its opacity.
        /// </summary>
        private static (int Under, int Over, float Fade) Park(int built, int bought, float since, bool appearing)
        {
            MakeoverLayer[] layers = EarthDayScene.Layers;
            int shown = 0;
            for (int i = 0; i < layers.Length; i++)
            {
                MakeoverLayer l = layers[i];
                if (l.Group != EarthDayLook.ParkGroup || !l.Shows(built, EarthDayScene.LastStep))
                {
                    continue;
                }

                shown = i;
                if (appearing && l.Step == bought && EarthDayLook.Replaced(l) is MakeoverLayer old)
                {
                    float t = EarthDayLook.Appear(l, since).Alpha;
                    if (t < 1f)
                    {
                        return (Array.IndexOf(layers, old), i, t);
                    }
                }
            }

            return (shown, -1, 0f);
        }

        /// <summary>
        /// A park picture round the scene: its top row stretched over <paramref name="band"/> (the sky above it on a taller screen),
        /// or with <paramref name="r"/> its edges mirrored out beside it on a wider one.
        /// </summary>
        private static void Around(IPainter p, string picture, Box band, MakeoverRegions? r)
        {
            if (!(p.SpriteSize(picture) is (int Width, int Height) size) || size.Width <= 0)
            {
                return;
            }

            if (r == null)
            {
                p.SpritePart(picture, new Box(0f, 0f, size.Width, 1f), band);
                return;
            }

            float side = r.Scene.Left - r.Screen.Left, k = side / r.Scale * size.Width / EarthDayScene.Width;
            float cy = r.Scene.CenterY;
            p.PushSquash(-1f, 1f, r.Scene.Left, cy);
            p.SpritePart(picture, new Box(0f, 0f, k, size.Height), new Box(r.Scene.Left, r.Scene.Top, r.Scene.Left + side, r.Scene.Bottom));
            p.PopTransform();
            p.PushSquash(-1f, 1f, r.Scene.Right, cy);
            p.SpritePart(picture, new Box(size.Width - k, 0f, size.Width, size.Height), new Box(r.Scene.Right - side, r.Scene.Top, r.Scene.Right, r.Scene.Bottom));
            p.PopTransform();
        }

        /// <summary>
        /// One layer, stretched to its box (the owner's), mirrored about its middle when flipped, at <paramref name="alpha"/>, scaled
        /// by (<paramref name="sx"/>, <paramref name="sy"/>) about its pivot (about its box's middle with <paramref name="centre"/>:
        /// a cleanup item) and lifted by <paramref name="up"/> scene pixels.
        /// </summary>
        private static void Layer(IPainter p, MakeoverRegions r, MakeoverLayer l, int index, float alpha, float sx, float sy, float up, bool centre = false)
        {
            if (alpha <= 0.001f || index < 0)
            {
                return;
            }

            string picture = LayerPictures[index];
            if (!(p.SpriteSize(picture) is (int Width, int Height) size) || size.Width <= 0)
            {
                return;
            }

            p.Mark(l.Group == EarthDayLook.ParkGroup ? Slots.Ground : l.Shadow ? Slots.Shadow : Slots.Layer);
            Box box = MakeoverLook.SceneBox(r, l.X, l.Y, l.W, l.H);
            bool moved = sx != 1f || sy != 1f || up != 0f;
            if (alpha < 1f)
            {
                p.PushAlpha(alpha);
            }

            if (moved)
            {
                (float px, float py) = centre ? (box.CenterX, box.CenterY) : MakeoverLook.At(r, l.X + (l.W * l.Px), l.Y + (l.H * l.Py));
                p.PushTransform(0f, -up * r.Scale, 1f, px, py);
                p.PushSquash(sx, sy, px, py);
            }

            if (l.Flip)
            {
                p.PushSquash(-1f, 1f, box.CenterX, box.CenterY);
            }

            p.SpritePart(picture, new Box(0f, 0f, size.Width, size.Height), box);
            if (l.Flip)
            {
                p.PopTransform();
            }

            if (moved)
            {
                p.PopTransform();
                p.PopTransform();
            }

            if (alpha < 1f)
            {
                p.PopAlpha();
            }
        }

        /// <summary>
        /// The pond's water once it is back (the owner's PondFlow shader baked by tools/water-flow): the loop's two neighbouring
        /// overlay frames stretched over their crop of the wet pond, cross-faded, at the pond's own opacity; a frame not decoded yet
        /// leaves the last one shown (the frames ahead asked for without holding the page).
        /// </summary>
        private static void Water(IPainter p, MakeoverRegions r, MakeoverSession s, MakeoverLayer pond, float alpha, float now)
        {
            if (alpha <= 0.001f)
            {
                return;
            }

            p.Mark("ui.minigame.earthday.water");
            Box crop = EarthDayLook.WaterBox(pond);
            Box box = MakeoverLook.SceneBox(r, crop.Left, crop.Top, crop.Width, crop.Height);
            (int first, int second, float mix) = EarthDayLook.Water(now);
            bool a = Ready(p, WaterPictures[first]), b = Ready(p, WaterPictures[second]);
            Ahead(p, second);
            var session = s as EarthDaySession;
            if (pond.Flip)
            {
                p.PushSquash(-1f, 1f, box.CenterX, box.CenterY);
            }

            if (a && b)
            {
                Frame(p, WaterPictures[first], box, alpha * (1f - mix));
                Frame(p, WaterPictures[second], box, alpha * mix);
                if (session != null)
                {
                    session.WaterShown = first;
                }
            }
            else if (session != null && session.WaterShown >= 0 && Ready(p, WaterPictures[session.WaterShown]))
            {
                Frame(p, WaterPictures[session.WaterShown], box, alpha);
            }
            else if (a)
            {
                Frame(p, WaterPictures[first], box, alpha);
            }

            if (pond.Flip)
            {
                p.PopTransform();
            }
        }

        private static void Frame(IPainter p, string picture, Box box, float alpha)
        {
            if (alpha <= 0.001f || !(p.SpriteSize(picture) is (int Width, int Height) size) || size.Width <= 0)
            {
                return;
            }

            p.PushAlpha(alpha);
            p.SpritePart(picture, new Box(0f, 0f, size.Width, size.Height), box);
            p.PopAlpha();
        }

        /// <summary>Whether a picture is decoded, asked for without holding the page when it is not.</summary>
        private static bool Ready(IPainter p, string picture)
        {
            if (p is ITransientPictures transient)
            {
                bool ready = false;
                transient.Transient(() => ready = p.SpriteSize(picture) != null);
                return ready;
            }

            return p.SpriteSize(picture) != null;
        }

        /// <summary>The water's frames after <paramref name="frame"/> asked for ahead, without holding the page.</summary>
        private static void Ahead(IPainter p, int frame)
        {
            if (!(p is ITransientPictures transient))
            {
                return;
            }

            transient.Transient(() =>
            {
                for (int ahead = 1; ahead <= WaterAhead; ahead++)
                {
                    p.SpriteSize(WaterPictures[(frame + ahead) % WaterPictures.Length]);
                }
            });
        }

        /// <summary>
        /// The hint ring round the item the cleanup's hand points at (the owner's glow): a cream line in an orange glow, its radius
        /// breathing, fading in and out over 1.25 s, after a quiet moment and again now and then while litter remains (never while a
        /// piece appears or the sketch is up).
        /// </summary>
        private static void Hint(IPainter p, MakeoverRegions r, MakeoverSession s, float now)
        {
            MakeoverGame game = s.Game;
            if (!(s is EarthDaySession e) || (e.SketchAt >= 0f && (e.SketchOpen || now - e.SketchClosedAt < EarthDayLook.SketchSeconds))
                || game.IsBuilt(s.Plan.CleanupStep) || game.Finished || s.Busy(now) || !(s.Event.CleanupTarget(s) is string item))
            {
                return;
            }

            float t = EarthDayLook.Hint(now - Math.Max(e.QuietSince, LastCleared(s)));
            if (t < 0f)
            {
                return;
            }

            p.Mark("ui.minigame.earthday.hint");
            (float radius, float alpha) = EarthDayLook.HintRing(t);
            (float cx, float cy) = EarthDayLook.ItemCentre(item);
            (float x, float y) = MakeoverLook.At(r, cx, cy);
            float rr = radius * r.Scale, line = 7f * r.Scale;
            p.PushAlpha(alpha);
            p.PushAlpha(0.22f);
            p.StrokeCircle(x, y, rr, line * 3.4f, C.EarthDayHintGlow);
            p.PopAlpha();
            p.PushAlpha(0.45f);
            p.StrokeCircle(x, y, rr, line * 1.9f, C.EarthDayHintGlow);
            p.PopAlpha();
            p.StrokeCircle(x, y, rr, line, C.EarthDayHint);
            p.PopAlpha();
        }

        /// <summary>When the last item was cleared on this page (−1: none).</summary>
        private static float LastCleared(MakeoverSession s)
        {
            float last = -1f;
            foreach (string id in EarthDayScene.Cleanup)
            {
                last = Math.Max(last, s.ClearedAt(id));
            }

            return last;
        }

        /// <summary>
        /// A tap on the scene while litter remains (the owner's: within an item's ellipse, the nearest): clears that item (the first
        /// pays the cleanup's price; too few shovels shake the plaque and the hand).
        /// </summary>
        internal static void SceneTaps(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, float now)
        {
            if (s.Game.IsBuilt(s.Plan.CleanupStep) || s.Game.Remaining.Count == 0 || (s is EarthDaySession e && e.SketchOpen))
            {
                return;
            }

            p.Hit(r.Scene, () =>
            {
                (float x, float y) = p.TapPoint;
                TapScene(app, r, s, x, y);
            });
        }

        /// <summary>A tap at (<paramref name="x"/>, <paramref name="y"/>) on the page (the preview's taps too): clears the item it hits, if any.</summary>
        internal static void TapScene(DesignApp app, MakeoverRegions r, MakeoverSession s, float x, float y)
        {
            float sx = (x - r.Scene.Left) / r.Scale, sy = (y - r.Scene.Top) / r.Scale;
            string? item = EarthDayLook.HitItem(sx, sy, s.Game.Remains);
            if (item == null)
            {
                return;
            }

            MakeoverClear cleared = s.ClearGroup(app.Now, EarthDayEvent.Instance.CleanupGroup(s, item));
            (s as EarthDaySession)?.Quiet(app.Now);
            app.Sound.Play(cleared == MakeoverClear.Built || cleared == MakeoverClear.Cleared ? SoundCue.PodDone : SoundCue.Refused);
        }

        /// <summary>An item's middle on the page (the preview's taps).</summary>
        internal static (float X, float Y) ItemOnPage(MakeoverRegions r, string id)
        {
            (float cx, float cy) = EarthDayLook.ItemCentre(id);
            return MakeoverLook.At(r, cx, cy);
        }

        // ---- The magnifier and the sketch --------------------------------------------------------------------------------------

        /// <summary>The magnifier beside the info button (the owner's picture): a tap opens his sketch over the scene.</summary>
        internal static void Magnifier(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, bool taps)
        {
            Box box = EarthDayLook.Magnifier(r);
            p.Mark("ui.minigame.earthday.magnifier");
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
            if (taps && s is EarthDaySession e)
            {
                p.Hit(Kit.Touch(p, box), () =>
                {
                    e.OpenSketch(app.Now);
                    app.Sound.Play(SoundCue.Click);
                });
            }
        }

        /// <summary>
        /// The owner's sketch of the park done over the scene (his drawing is the scene's whole, aligned with it), the paper round it,
        /// fading in and out in 0.3 s; the logo and the red close over it and a short caption at its foot; a tap anywhere (or back)
        /// closes it. True while it shows.
        /// </summary>
        internal static bool Sketch(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, float now)
        {
            if (!(s is EarthDaySession e) || e.SketchAt < 0f)
            {
                return false;
            }

            float alpha = EarthDayLook.SketchAlpha(now - e.SketchAt, e.SketchClosedAt >= 0f ? now - e.SketchClosedAt : -1f);
            if (e.SketchClosedAt >= 0f && alpha <= 0f)
            {
                return false;
            }

            p.Mark(Slots.Sketch);
            p.PushAlpha(alpha);
            p.FillRect(r.Screen, C.EarthDaySketchPaper);
            if (p.SpriteSize(SketchPicture) is (int Width, int Height) size && size.Width > 0)
            {
                p.SpritePart(SketchPicture, new Box(0f, 0f, size.Width, size.Height), EarthDayLook.SketchBox(r));
            }

            // The page has no logo since 2026-12-21; the sketch keeps it where the header showed it.
            EarthDayEvent.Instance.DrawLogo(p, MakeoverLook.Page(r.Screen, r.Safe, r.Unit, EarthDayScene.Width, EarthDayScene.Height - EarthDayScene.Sky).Logo);
            EarthDayEvent.Instance.DrawClose(p, r.Close, null);
            Box caption = EarthDayLook.SketchCaption(r);
            Box pill = caption.Inset(caption.Width * 0.08f, -caption.Height * 0.45f);
            p.Picture("ui.minigame.earthday.sketch_pill", pill, (w, h) => UiRaster.HeaderPill(w, h, C.HeaderPill.WithAlpha(0.84f)));
            p.Mark("font.shop");
            p.Text(PlaytestText.T("minigame.earthday.sketch"), pill.CenterX, pill.Top + (pill.Height * 0.36f), NavigationSkin.Balance, C.TextOnColor,
                pill.Width * 0.9f, pill.Height * 0.36f / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
            p.Text(PlaytestText.T("minigame.earthday.sketch_close"), pill.CenterX, pill.Top + (pill.Height * 0.72f), NavigationSkin.Balance, C.CreamFace,
                pill.Width * 0.9f, pill.Height * 0.22f / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.CreamFace));
            p.PopAlpha();
            if (e.SketchOpen && !app.DrawingCovered)
            {
                p.Hit(r.Screen, () =>
                {
                    e.CloseSketch(app.Now);
                    app.Sound.Play(SoundCue.Click);
                });
            }

            return true;
        }

        // ---- The logo, the shovel and the chests -------------------------------------------------------------------------------

        /// <summary>The title as a logo: its first word in leaf green over the second in sky blue, chunky letters in a deep forest outline, leaning a little.</summary>
        internal static void DrawLogo(IPainter p, Box box)
        {
            p.Mark(Slots.Logo);
            p.Mark("font.shop");
            (string first, string second) = OfferStyleLook.LogoLines(PlaytestText.T("minigame.earthday.title"));
            TypeStyle style = NavigationSkin.Title;
            var green = new TextLook(C.EarthDayLogoGreenTop, C.EarthDayLogoGreen, C.EarthDayLogoOutline, 0.11f, 0.07f, 0.3f);
            var blue = new TextLook(C.EarthDayLogoBlueTop, C.EarthDayLogoBlue, C.EarthDayLogoOutline, 0.11f, 0.07f, 0.3f);
            p.PushRotate(-3f, box.CenterX, box.CenterY);
            if (second.Length == 0)
            {
                p.Text(first, box.CenterX, box.CenterY, style, green.FillTop, box.Width, box.Height * 0.62f / p.U(style.Size), green);
            }
            else
            {
                float h1 = box.Height * 0.5f, h2 = box.Height - h1;
                p.Text(first, box.CenterX, box.Top + (h1 * 0.55f), style, green.FillTop, box.Width, h1 * 0.82f / p.U(style.Size), green);
                p.Text(second, box.CenterX, box.Top + h1 + (h2 * 0.42f), style, blue.FillTop, box.Width, h2 * 0.82f / p.U(style.Size), blue);
            }

            p.PopTransform();
        }

        /// <summary>The shovels' icon: the owner's shovel fitted to <paramref name="box"/>; a drawn one while it is missing.</summary>
        public static void Shovel(IPainter p, Box box)
        {
            p.Mark(Slots.Icon);
            if (p.SpriteSize(ShovelPicture) is (int Width, int Height) size && size.Width > 0)
            {
                float k = Math.Min(box.Width / size.Width, box.Height / size.Height);
                p.Sprite(ShovelPicture, Box.FromCenter(box.CenterX, box.CenterY, size.Width * k, size.Height * k));
                return;
            }

            p.FillRect(Box.FromCenter(box.CenterX, box.Top + (box.Height * 0.34f), box.Width * 0.12f, box.Height * 0.6f), C.EarthDayShovelDeep);
            p.FillCircle(box.CenterX, box.Top + (box.Height * 0.72f), box.Width * 0.24f, C.EarthDayShovel);
        }

        /// <summary>Chapter <paramref name="chapter"/>'s chest (the owner's sprout, tulip, butterfly and Earth), open once reached; Heart Week's chest stands in.</summary>
        internal static void Chest(IPainter p, Box box, int chapter, bool open)
        {
            p.Mark(Slots.Chest);
            int k = Math.Max(0, Math.Min((ChestPictures.Length / 2) - 1, chapter));
            if (!Kit.OwnerPicture(p, ChestPictures[(2 * k) + (open ? 1 : 0)], box) && !Kit.OwnerPicture(p, PainterBase.DecorPrefix + HeartWeekMap.Chest, box))
            {
                Kit.Petal(p, box.Inset(box.Width * 0.12f));
            }
        }
    }
}
