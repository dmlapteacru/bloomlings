using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The playtest's state of the physics slingshot (the owner's comparison prototype of 2026-12-13): the game, the screen
    /// clock it last moved the game to, the wind-up of the next shot (the tapped point and Twig's motion; the owner's word of
    /// 2026-12-14: a tap, no pull), the hits already heard, and the volumes' renderer the page reuses every frame. In memory
    /// only.
    /// </summary>
    public sealed partial class SlingshotPhysicsSession
    {
        /// <summary>The owner's animation of Twig with his slingshot, read once (null: some of it is missing, the drawn stand-in shows).</summary>
        private static readonly Lazy<TwigSlingAnimation?> s_twigSling = new Lazy<TwigSlingAnimation?>(LoadTwigSling);

        public SlingshotPhysicsGame Game { get; private set; } = new SlingshotPhysicsGame();

        /// <summary>The progress bar's checkpoints of the game's tables (<see cref="SlingshotPhysicsCheckpoints"/>).</summary>
        public SlingshotPhysicsCheckpoints Checkpoints { get; internal set; } = SlingshotPhysicsCheckpoints.Of(PhysicsItems.Stages);

        /// <summary>The screen clock when the table on now came on (the bar's scroll runs from it), and when it was emptied (its checkpoint's pop; −1 before).</summary>
        public float StageAt { get; private set; } = -100f;

        public float ReachedAt { get; set; } = -1f;

        /// <summary>The bar's fill in motion (<see cref="ProgressMotion"/>, the owner's word of 2026-12-16: the filling animated).</summary>
        public ProgressMotion Fill { get; } = new ProgressMotion();

        /// <summary>The renderer of the scene's volumes, kept for the page (its lists are reused frame to frame); a passage hands its own over with the next table in it (SlingshotPassage.cs).</summary>
        public VolumeRenderer Renderer { get; private set; } = SlingshotPhysicsVolumeArt.NewRenderer();

        /// <summary>The renderer of the few things shown alone, on the explainer and the How to play card.</summary>
        public VolumeRenderer Samples { get; } = SlingshotPhysicsVolumeArt.NewRenderer(sun: false);

        /// <summary>The next shot's wind-up and the tap waiting after it, Twig's frame or the drawn band at a moment.</summary>
        public SlingshotWindUp WindUp { get; } = new SlingshotWindUp(TwigSling);

        /// <summary>The player's taps and the page's clock: what Twig shoots, and when (<see cref="SlingshotPhysicsTaps"/>).</summary>
        public SlingshotPhysicsTaps Taps { get; }

        public SlingshotPhysicsSession()
        {
            Taps = new SlingshotPhysicsTaps(WindUp);
        }

        /// <summary>The pictured jars' breaks being shown, cut from the jars as drawn (reused frame to frame).</summary>
        public SlingshotPhysicsBreaks Breaks { get; } = new SlingshotPhysicsBreaks();

        /// <summary>
        /// The owner's frames of Twig shooting his slingshot (<see cref="OwnerPictures.TwigSling"/>, the Decor folder), when the
        /// build carries their <c>twig-sling.json</c> and every frame it counts; else null.
        /// </summary>
        public static TwigSlingAnimation? TwigSling => s_twigSling.Value;

        /// <summary>The tables whose things' pictures were asked for ahead (<see cref="Warm"/>): the one on now, and the one after it (−1 none yet), and that one's first thing's number.</summary>
        private int _warmedStage = -1, _warmedNext = -1, _nextFirst;

        /// <summary>The table whose forms, and the next one's, were asked for ahead (<see cref="Prepare"/>; −1 none yet).</summary>
        private int _preparedStage = -1;

        /// <summary>The workers' building of them (null before the first table's was asked for): the checks wait for it.</summary>
        internal System.Threading.Tasks.Task? Prepared { get; private set; }

        /// <summary>Builds the forms of the table on now and of the one after it on workers, once a table (an idle Home asks for the first one's before the page is opened).</summary>
        public void Prepare()
        {
            if (_preparedStage == Game.Stage || Game.Items.Count == 0)
            {
                return;
            }

            _preparedStage = Game.Stage;
            int first = Game.Items[0].Id, stage = Game.Stage;
            IReadOnlyList<PhysicsStage> stages = Game.Stages;
            Prepared = SlingshotPhysicsVolumeArt.Prepare(SlingshotPhysicsBreaks.Things(stages, stage, first), () => SlingshotPhysicsBreaks.Things(stages, stage + 1, first + stages[stage].Placements.Count), SlingshotPhysicsScreen.Tables(stages, stage));
        }

        /// <summary>
        /// Makes ahead the pictures the table on now asks for, then, once those are made, the next one's while this one is played (a
        /// painter that warms, the APK's): a stone's or a board's sheet takes seconds to paint on a phone, and a missing one holds the page. An
        /// idle Home asks for the first table's.
        /// </summary>
        public void Warm(IPainter p)
        {
            if (!(p is IPictureWarmer warmer) || !warmer.WarmsPictures || Game.Items.Count == 0)
            {
                return;
            }

            if (_warmedStage != Game.Stage)
            {
                // The things are numbered on from the first of this table.
                (_warmedStage, _nextFirst) = (Game.Stage, Game.Items[0].Id + Game.Stages[Game.Stage].Placements.Count);
                SlingshotPhysicsVolumeArt.Warm(p, SlingshotPhysicsBreaks.Things(Game.Stages, Game.Stage, Game.Items[0].Id));
            }
            else if (_warmedNext != Game.Stage + 1 && Game.Stage + 1 < Game.StageCount && warmer.WarmProgress >= 1f)
            {
                _warmedNext = Game.Stage + 1;
                SlingshotPhysicsVolumeArt.Warm(p, SlingshotPhysicsBreaks.Things(Game.Stages, Game.Stage + 1, _nextFirst));
            }
        }

        /// <summary>
        /// The owner's frame of Twig drawn last (−1 none yet): a phone decodes the frames on its picture thread, so a frame not
        /// ready yet leaves this one on the page rather than none (<see cref="SlingshotPhysicsScreen"/>'s Sling).
        /// </summary>
        public int TwigShown { get; set; } = -1;

        /// <summary>The moment (the game's clock) up to which the hits, on the tables and on the ground, have been heard, and whether the table's tune has.</summary>
        public float Heard { get; set; } = -1f;

        public bool Tuned { get; set; }

        /// <summary>Moves the game on to the screen's clock <paramref name="now"/>, Twig's shots with it (<see cref="SlingshotPhysicsTaps.Update"/>).</summary>
        public void Update(float now) => Tuned &= !Taps.Update(Game, now);

        /// <summary>Fires the acorn at the view-plane point (u, v) now, with no wind-up (the preview's set shots).</summary>
        public bool FireAt(float u, float v)
        {
            bool fired = Game.FireAt(u, v);
            Tuned &= !fired;
            return fired;
        }

        /// <summary>
        /// A new round from the first table at the screen clock <paramref name="now"/> (after the chest's Play again), with the acorns
        /// left of the one before: they were won on levels.
        /// </summary>
        public void Restart(float now)
        {
            int left = Game.Acorns;
            Game.Dispose();
            Game = new SlingshotPhysicsGame();
            Game.AddAcorns(left - SlingshotPhysicsGame.StartAcorns);
            Checkpoints = SlingshotPhysicsCheckpoints.Of(Game.Stages);
            EndPassage();
            WindUp.Reset();
            Heard = -1f;
            Tuned = false;
            StageAt = now;
            ReachedAt = -1f;
            Chest.Reset();
        }

        /// <summary>A round that starts at table <paramref name="stage"/> (from 0) of the game's or of <paramref name="stages"/>, for the review tools.</summary>
        internal void Show(int stage, IReadOnlyList<PhysicsStage>? stages = null)
        {
            Game.Dispose();
            Game = new SlingshotPhysicsGame(stages ?? PhysicsItems.Stages, stage);
            Checkpoints = SlingshotPhysicsCheckpoints.Of(Game.Stages);
            EndPassage();
            WindUp.Reset();
            Heard = -1f;
        }

        /// <summary>The next table at the screen clock <paramref name="now"/> at once, without its passage (<see cref="Pass"/> brings it on in play): the bar scrolls on from it when more checkpoints wait.</summary>
        public void Next(float now)
        {
            EndPassage();
            Game.NextStage();
            WindUp.Reset();
            Tuned = false;
            StageAt = now;
            ReachedAt = -1f;
        }

        private static TwigSlingAnimation? LoadTwigSling()
        {
            TwigSlingAnimation? twig = TwigSlingAnimation.Parse(PlaytestFiles.ReadText(TwigSlingFile));
            if (twig == null)
            {
                return null;
            }

            for (int i = 0; i < twig.Frames; i++)
            {
                if (!PlaytestFiles.Has(PainterBase.SpriteResource(TwigSlingFrame(i))))
                {
                    return null;
                }
            }

            return twig;
        }

        /// <summary>The painter's name of a frame of the owner's Twig with his slingshot (<c>decor/twig-sling.00</c>).</summary>
        public static string TwigSlingFrame(int index) => PainterBase.DecorPrefix + OwnerPictures.TwigSlingFrame(index);

        /// <summary>The build's file of the animation's numbers, beside its frames in the Decor folder.</summary>
        private const string TwigSlingFile = "decor/" + OwnerPictures.TwigSlingData;

        private bool _cleared;

        /// <summary>The last chest's opening (the owner's word of 2026-12-23, "the same chest everywhere"): it begins once the last table's card would be up.</summary>
        public ChestEnd Chest { get; } = new ChestEnd(ChestPlan.Slingshot);

        /// <summary>
        /// Whether the last table's end is due (its chest): a moment after the last thing went or broke on the ground, with nothing still
        /// falling. Once due it stays so.
        /// </summary>
        public bool Cleared() => _cleared = Game.StageCleared && !Game.Busy && (_cleared || (!Game.Falling && Game.Time - LastBreakAt >= SlingshotPhysicsLook.ClearedDelay));

        /// <summary>When the last item of the shot was gone from the table, or broke on the ground under it (the game's clock), or −1.</summary>
        public float LastBreakAt
        {
            get
            {
                float at = -1f;
                IReadOnlyList<PhysicsHit> hits = Game.Hits;
                for (int i = 0; i < hits.Count; i++)
                {
                    if (hits[i].Took)
                    {
                        at = Math.Max(at, hits[i].At);
                    }
                }

                IReadOnlyList<PhysicsHit> ground = Game.GroundHits;
                return at >= 0f && ground.Count > 0 ? Math.Max(at, ground[ground.Count - 1].At) : at;
            }
        }
    }

    /// <summary>
    /// The physics slingshot's page (<see cref="SlingshotPhysicsLook"/>, <see cref="SlingshotPhysicsGame"/>; the owner's ask
    /// of 2026-12-13 to play the same mini-game with physics beside the precomputed one, in 3D since the owner's word of
    /// 2026-12-14, opened from Home's one slingshot bubble): its own header (<see cref="Header"/>: info, the owner's logo,
    /// the timer, the close) and the checkpoints' progress bar (<see cref="Progress"/>), the acorns, the reward and the cleared
    /// card of <see cref="SlingshotScreen"/> showing the next checkpoint's reward, and under them the scene as the owner's storyboard lays it out, in the owner's pictures
    /// of 2026-12-14 where the build carries them (<see cref="SlingshotScenePictures"/>: the spring-fair background, a table
    /// with a tablecloth a stage): one table across the page's width with a big structure of the owner's
    /// twenty-two kinds of things on it (plan §4.6: what pops, what cracks, what never breaks, mossy stone), real 3D rigid bodies
    /// drawn as shaded volumes from the one fixed viewpoint (<see cref="SlingshotPhysicsVolumeArt"/>: no perspective), the
    /// garden's ground in front of and under the table where what falls lands, and on the page's bottom Twig, his slingshot
    /// and the reward. A tap on a thing (or near one) aims there, the owner's word of 2026-12-14 (no pull): a ring closes in on
    /// the point while Twig winds up (the owner's frames, else the drawn band drawn back), and at the release the acorn flies
    /// into the scene as a small volume and strikes there. Twig is ready again nine tenths of a second after the tap, whatever still falls (the owner's word of
    /// 2026-12-22), and a tap before that is the next shot. The goal is an empty table. A break pops in place, what never breaks rings when struck and lands on the ground with its material's sound,
    /// what falls behind the table drops out of sight, hard knocks raise dust and shake the page, and three or more gone one after
    /// another pop a combo. Damage shows on the items, never as a number. Rewards are shown, not credited.
    /// </summary>
    public static partial class SlingshotPhysicsScreen
    {
        public static void Draw(IPainter p, DesignApp app, float since)
        {
            SlingshotPhysicsSession s = app.SlingshotPhysics;
            s.Update(app.Now);
            // Between two tables the passage is the page (SlingshotPassage.cs, the owner's word of 2026-12-23).
            if (Passage(p, app, s))
            {
                return;
            }

            SlingshotPhysicsGame game = s.Game;
            // This table's pictures and forms, and the next one's while it is played, made ahead on workers.
            s.Warm(p);
            s.Prepare();

            p.Mark("ui.minigame.slingshot_physics");
            Box screen = new Box(0f, 0f, p.Width, p.Height);
            p.Hit(screen, () => { });
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            SlingshotRegions r = SlingshotPhysicsLook.Page(safe, p.U(1f));
            if (game.Stage + 1 >= game.StageCount)
            {
                ChestOpeningView.Warm(p, s.Chest.Plan, ChestEnd.Rewards(s.Checkpoints.Chest.Reward));
                if (s.Cleared())
                {
                    s.Chest.Start(app.Now);
                }

                if (app.DrawingCovered)
                {
                    s.Chest.Hold(app.Now);
                }

                if (s.Chest.Runs(app.Now))
                {
                    LastChest(p, app, screen, safe, r, s);
                    return;
                }
            }

            SlingshotPhysicsArt.Garden(p, r, p.Width, p.Height);
            Header(p, app, r);
            Progress(p, r, s, app.Now);
            if (!s.PassageDue)
            {
                MiniGameStagesCard.BarHit(p, app, r.Bar, MiniGameKind.Slingshot, Kit.Touch(p, r.Test).Top);
            }

            // The world shakes on a hard knock; the page's controls stand still.
            (float dx, float dy) = Shake(game);
            p.PushTransform(dx * r.Cell, dy * r.Cell, 1f, 0f, 0f);
            if (PictureTables)
            {
                SlingshotPhysicsArt.Patch(p, r, earth: !SlingshotPhysicsArt.HasBackground(p));
            }

            Scene(p, r, s);
            Trail(p, r, s);
            Puffs(p, r, game);
            Debris(p, r, game);
            Pop(p, r, game);
            Aim(p, r, s, app.Now);
            p.PopTransform();
            if (!game.StageCleared && game.Items.Count > 0)
            {
                // The scene is one touch target, also while things still fall (the owner's word of 2026-12-22): a tap winds up a shot at the
                // first item on the viewer's line through the finger, or the nearest within reach; one that comes before Twig is ready is the next.
                p.Hit(SlingshotPhysicsLook.ShelvesArea(r), () => Tap(app, r, p.TapPoint.X, p.TapPoint.Y));
            }

            Sling(p, r, s, app.Now);
            Combo(p, r, game);
            // No reward card (the owner's word of 2026-12-15: the bar says it) and no acorns' plaque: the acorns are a stack by the slingshot.
            AcornPile(p, r, game.Acorns);
            Kit.SecondaryButton(p, r.Test, PlaytestText.F("minigame.slingshot.test", SlingshotGame.TestAcorns), () => game.AddAcorns(SlingshotGame.TestAcorns));
            // No hint under the scene (the owner, 2026-12-14: "remove the hint, we will do it later"); only the empty pouch says so.
            if (game.Acorns <= 0)
            {
                p.Text(PlaytestText.T("minigame.slingshot.empty"), r.Hint.CenterX, r.Hint.CenterY, T.Caption, C.InkBrown, r.Hint.Width * 0.92f);
            }

            Sounds(app, s);
        }

        /// <summary>The near edge of the earth the table stands on: where the last chest lands, before the table's foot.</summary>
        private static float BeforeTable(SlingshotRegions r)
        {
            (_, _, float middle, _, float half) = SlingshotPhysicsLook.Ground(r);
            return middle + half;
        }

        /// <summary>
        /// The page once the last table is cleared (<see cref="ChestOpening"/>): Twig and his acorns drop away, the chest leaps down onto the
        /// grass before the empty table, waits for a tap and opens; no shots until "Play again".
        /// </summary>
        private static void LastChest(IPainter p, DesignApp app, Box screen, Box safe, SlingshotRegions r, SlingshotPhysicsSession s)
        {
            ChestShow show = ChestOpeningView.Begin(p, app, s.Chest, app.Now, screen, safe, ProgressBarLook.Parts(r.Bar).Final, ChestOpening.SignPlace(r.Timer, p.U(1f)), (pp, _) => SlingshotPhysicsArt.Garden(pp, r, pp.Width, pp.Height), BeforeTable(r));
            Scene(p, r, s);
            Puffs(p, r, s.Game);
            Debris(p, r, s.Game);
            Combo(p, r, s.Game);
            if (ChestOpeningView.PushDrop(p, show, new Box(screen.Left, r.Sling.Top, screen.Right, screen.Bottom), 0f, 0f))
            {
                Sling(p, r, s, app.Now);
                AcornPile(p, r, s.Game.Acorns);
                ChestOpeningView.PopDrop(p);
            }

            Sounds(app, s);
            ChestOpeningView.Taps(p, s.Chest, app.Now, screen);
            Header(p, app, r);
            Progress(p, r, s, app.Now);
            ChestOpeningView.Dim(p, show);
            ChestOpeningView.Draw(p, show, ChestEnd.Rewards(s.Checkpoints.Chest.Reward), () => s.Restart(app.Now));
        }

        /// <summary>
        /// The page's header (the owner's word of 2026-12-14): the owner's blue info button at the top left opening the page's
        /// explainer (<see cref="Guide"/>, the owner's word of 2026-12-15; it opened the "How to play" card before), the owner's
        /// red round close at the top right doing what back did (closing the page, as the system back does), the owner's logo
        /// between them, bigger than the old title place's (the wooden sign with the title while it is missing), and the time
        /// left to Friday's end on a pill under it.
        /// </summary>
        /// <summary>The scene alone as the page shows it at this moment, without the page's controls (the review film's).</summary>
        internal static void Moment(IPainter p, SlingshotRegions r, SlingshotPhysicsSession s)
        {
            SlingshotPhysicsGame game = s.Game;
            SlingshotPhysicsArt.Garden(p, r, p.Width, p.Height);
            (float dx, float dy) = Shake(game);
            p.PushTransform(dx * r.Cell, dy * r.Cell, 1f, 0f, 0f);
            if (PictureTables)
            {
                SlingshotPhysicsArt.Patch(p, r, earth: !SlingshotPhysicsArt.HasBackground(p));
            }

            Scene(p, r, s);
            Trail(p, r, s);
            Puffs(p, r, game);
            Debris(p, r, game);
            Pop(p, r, game);
            p.PopTransform();
            Combo(p, r, game);
        }

        /// <summary>The aim's rings and what stands on the page's bottom at this moment, without the page (the review pictures').</summary>
        internal static void AtTheBottom(IPainter p, SlingshotRegions r, SlingshotPhysicsSession s, float now)
        {
            Aim(p, r, s, now);
            Sling(p, r, s, now);
            AcornPile(p, r, s.Game.Acorns);
        }

        private static void Header(IPainter p, DesignApp app, SlingshotRegions r)
        {
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, app.DrawingCovered ? (Action?)null : () => app.OpenExplainer(pp => Guide(pp, app)));
            Kit.RoundButton(p, r.Back.CenterX, r.Back.CenterY, r.Back.Width, "ui.close", app.CardClose);
            DrawLogo(p, r.Title);
            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(SlingshotScreen.UntilFriday(app.LocalNow)), prefix: false);
        }

        /// <summary>The owner's logo fitted in <paramref name="title"/> (the wooden sign with the title while it is missing).</summary>
        private static void DrawLogo(IPainter p, Box title)
        {
            if (p.SpriteSize(Logo) is (int Width, int Height) size)
            {
                p.Mark("ui.minigame.logo");
                float scale = Math.Min(title.Width / Math.Max(1, size.Width), title.Height / Math.Max(1, size.Height));
                p.Sprite(Logo, Box.FromCenter(title.CenterX, title.CenterY, size.Width * scale, size.Height * scale));
            }
            else
            {
                Box sign = Box.FromCenter(title.CenterX, title.CenterY, title.Width, title.Height * 0.62f);
                Kit.WoodSign(p, sign, PlaytestText.T("minigame.slingshot_physics.title"), T.Title, SignDecor.Ivy);
            }
        }

        /// <summary>
        /// Slingshot+'s explainer (<see cref="Explainers"/>, the owner's word of 2026-12-15: Squeeze Pop's (i)), laid out from the
        /// page's regions, so it keeps its aim on any screen: the logo bright; the bar lit with its caption at the right under
        /// the acorns' row and a short arrow up onto the chest at its end (tables for rewards); the acorns lit with their
        /// caption under them on the same row (a shot takes an acorn); the structure on the table lit with its caption above it and a short
        /// arrow down onto it (tap a thing to shoot it); what pops and what cracks as pictures of a few things side by side under
        /// the table; then the red band: what never breaks must be knocked off; "Tap to continue" at the bottom.
        /// </summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            SlingshotPhysicsSession s = app.SlingshotPhysics;
            SlingshotPhysicsGame game = s.Game;
            float u = p.U(1f);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            SlingshotRegions r = SlingshotPhysicsLook.Page(safe, u);
            if (s.Chest.Runs(app.Now))
            {
                return ChestOpeningView.Guide(p, s.Chest.Plan, DrawLogo, r.Title, ProgressBarLook.Parts(r.Bar).Final, ChestOpening.SignPlace(r.Timer, u), BeforeTable(r));
            }

            var ex = new Explainer { Logo = DrawLogo, LogoBox = r.Title };

            // 1. The bar: lit whole, its caption at the right under the row under it (the test button's), a short arrow up onto
            //    the chest at its end.
            // 2. The acorns: their caption on the same row at the left beside a picture of the acorns' stack (the stack itself
            //    stands at the page's bottom, under the band; the owner's word of 2026-12-15 moved it there).
            var bar = new ExplainItem(PlaytestText.T("minigame.slingshot_physics.explain.bar")) { CaptionUnits = 46f };
            var acorns = new ExplainItem(PlaytestText.T("minigame.slingshot_physics.explain.acorns")) { CaptionUnits = 46f };
            ProgressBarParts parts = ProgressBarLook.Parts(r.Bar);
            (_, float rowLine, Box barBlock) = Explainers.Caption(p, bar);
            float rowY = r.Test.Bottom + p.U(30f) + rowLine;
            bar.At(safe.Right - p.U(ExplainerLook.MarginUnits) - (barBlock.Width / 2f), rowY)
                .Spot(new Box(r.Bar.Left, r.Bar.Top - (ProgressBarLook.PlaqueRise * r.Bar.Height), r.Bar.Right, r.Bar.Bottom), 8f, (r.Bar.Height / 2f / u) + 8f)
                .ArrowTo(parts.Final, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f, 0.35f);
            ex.Items.Add(bar);
            Box acornsBlock = Explainers.Caption(p, acorns).Block;
            float pileW = p.U(PileUnits), pileH = pileW * AcornStack.Aspect;
            float pileLeft = safe.Left + p.U(ExplainerLook.MarginUnits);
            Box pile = new Box(pileLeft, rowY - (pileH / 2f), pileLeft + pileW, rowY + (pileH / 2f));
            if (p.HasSprite(AcornSackPicture))
            {
                float sackH = pileW * AcornSack.Aspect;
                pile = new Box(pileLeft, rowY - (sackH / 2f), pileLeft + pileW, rowY + (sackH / 2f));
            }

            acorns.At(pile.Right + p.U(10f) + (acornsBlock.Width / 2f), rowY)
                .Art(pile, (pp, box) => Pile(pp, box, AcornStack.Most, count: false));
            ex.Items.Add(acorns);

            // 3. The structure on the table: lit, its caption above it at the right, a short arrow down onto its top.
            Box structure = Structure(r, game);
            var shoot = new ExplainItem(PlaytestText.T("minigame.slingshot_physics.explain.shoot"));
            (_, float shootLine, Box shootBlock) = Explainers.Caption(p, shoot);
            float shootY = structure.Top - p.U(70f) - shootLine;
            shoot.At(Math.Min(safe.Right - p.U(ExplainerLook.MarginUnits) - (shootBlock.Width / 2f), structure.CenterX + (structure.Width * 0.3f)), shootY)
                .Spot(structure, 12f, 36f)
                .ArrowTo(structure, ExplainerEdge.Top, ExplainerEdge.Left, 0.42f);
            ex.Items.Add(shoot);

            // 4, 5. What pops and what cracks, as pictures under the table; then the band (what never breaks) and "Tap to continue".
            float tapY = p.Height - p.Insets.Bottom - p.U(ExplainerLook.TapFromBottomUnits);
            float bandY = tapY - p.U(52f) - p.U(ExplainerLook.BandUnits / 2f);
            float captionBottom = bandY - p.U(ExplainerLook.BandUnits / 2f) - p.U(28f);
            var pop = new ExplainItem(PlaytestText.T("minigame.slingshot_physics.explain.pop")) { CaptionUnits = 44f };
            var crack = new ExplainItem(PlaytestText.T("minigame.slingshot_physics.explain.crack")) { CaptionUnits = 44f };
            (_, float matLine, _) = Explainers.Caption(p, pop);
            float artBottom = captionBottom - (2f * matLine) - p.U(2f);
            float floor = r.Planks.Length > 0 ? r.Planks[0].Bottom + p.U(16f) : structure.Bottom + p.U(16f);
            float artH = Math.Max(p.U(90f), Math.Min(p.U(190f), artBottom - floor));
            float artW = safe.Width * 0.4f;
            Box popArt = new Box(safe.Left + (safe.Width * 0.06f), artBottom - artH, safe.Left + (safe.Width * 0.06f) + artW, artBottom);
            Box crackArt = new Box(safe.Right - (safe.Width * 0.06f) - artW, artBottom - artH, safe.Right - (safe.Width * 0.06f), artBottom);
            pop.Art(popArt, (pp, box) => Volumes(pp, app, new[] { PhysicsItemKind.Preserve, PhysicsItemKind.Toadstool }, box));
            crack.Art(crackArt, (pp, box) => Volumes(pp, app, new[] { PhysicsItemKind.Planter, PhysicsItemKind.Block, PhysicsItemKind.Barrel }, box));
            ex.Items.Add(pop);
            ex.Items.Add(crack);

            ex.Warning = new ExplainWarning(bandY, PlaytestText.T("minigame.slingshot_physics.explain.solid"))
            {
                Icon = (pp, box) => Volumes(pp, app, new[] { PhysicsItemKind.Beam }, box),
            };
            ex.TapY = tapY;
            return ex;
        }

        /// <summary>The page box round the things standing on the table (each one's box turned as it is and projected), or the scene's area when none stands.</summary>
        internal static Box Structure(SlingshotRegions r, SlingshotPhysicsGame game)
        {
            float l = float.MaxValue, t = float.MaxValue, right = float.MinValue, b = float.MinValue;
            foreach (PhysicsItem item in game.Items)
            {
                if (SlingshotPhysicsLook.Shown(item.Parts, item.X, item.Y, item.Z, item.Rotation) <= 0.01f)
                {
                    continue;
                }

                for (int c = 0; c < 8; c++)
                {
                    float sx = (c & 1) == 0 ? -0.5f : 0.5f, sy = (c & 2) == 0 ? -0.5f : 0.5f, sz = (c & 4) == 0 ? -0.5f : 0.5f;
                    (float x, float y, float z) = item.Rotation.Rotate(sx * item.Width, sy * item.Height, sz * item.Depth);
                    (float px, float py) = SlingshotPhysicsLook.Project(r, item.X + x, item.Y + y, item.Z + z);
                    l = Math.Min(l, px);
                    t = Math.Min(t, py);
                    right = Math.Max(right, px);
                    b = Math.Max(b, py);
                }
            }

            return l < right && t < b ? new Box(l, t, right, b) : SlingshotPhysicsLook.ShelvesArea(r);
        }

        /// <summary>
        /// The progress bar at the page's top (the owner's word of 2026-12-14; Home's channel and fill,
        /// <see cref="UiRaster.ProgressChannel"/>, <see cref="UiRaster.ProgressFill"/>): one checkpoint a table
        /// (<see cref="SlingshotPhysicsCheckpoints"/>), the owner's booster icons in the window between the bar's start and the
        /// chest at its fixed right end (the game's own, <see cref="ChestPlan.Slingshot"/>). The fill grows with the things gone
        /// from the table on and reaches a checkpoint when it is emptied; a reached checkpoint pops, then keeps the check; the
        /// next one breathes. The game's bar (<see cref="ProgressBars"/>, the owner's word of 2026-12-15): the last reached
        /// checkpoint keeps the first place, and when the next table comes on and more wait beyond the window the checkpoints
        /// and the fill scroll left by one, the reached one sliding to the first place, the one before it out past the bar's
        /// start and a new one coming in from under the chest.
        /// </summary>
        private static void Progress(IPainter p, SlingshotRegions r, SlingshotPhysicsSession s, float now)
        {
            SlingshotPhysicsGame game = s.Game;
            SlingshotPhysicsCheckpoints bar = s.Checkpoints;
            RewardCards.Warm(p, bar);
            if (game.StageCleared && s.ReachedAt < 0f)
            {
                s.ReachedAt = now;
            }

            int placed = Math.Max(1, game.Current.Pieces.Count);
            float table = game.StageCleared ? 1f : Math.Max(0f, Math.Min(1f, 1f - (game.Items.Count / (float)placed)));
            ProgressBarState state = s.Chest.OnBar(new ProgressBarState
            {
                Track = bar.Track,
                Label = ProgressLabel.Plaque,
                Text = StageText(game.Stage, bar.Count),
                // Before another table the checkpoint is reached in the passage, as the reward lands in it.
                Progress = s.PassageDue ? Math.Min(s.Fill.Shown(game.Stage + table, now), game.Stage + 0.999f) : s.Fill.Shown(game.Stage + table, now),
                Offset = bar.Offset(game.Stage, now - s.StageAt),
                SinceReached = game.StageCleared && !s.PassageDue ? s.Fill.SinceReached(game.Stage + 1, now) : -1f,
            }, now);
            p.Mark("ui.minigame.progress");
            ProgressBars.Draw(p, r.Bar, state, "ui.minigame.progress", (pp, k, box) => Checkpoint(pp, bar.All[k], box, k < state.Reached, s.Chest));
        }

        /// <summary>The tables cleared, as the stages popup counts them (<see cref="MiniGameStagesCard"/>).</summary>
        internal static int Reached(SlingshotPhysicsSession s) =>
            Math.Min(s.Checkpoints.Count, s.Game.Stage + (s.Game.StageCleared ? 1 : 0));

        /// <summary>
        /// The stage on, on the bar's plaque ("Stage 2/6"; the owner's word of 2026-12-16: "the plaque stage n/y is missing, to
        /// know how many are left to the final prize"): <paramref name="stage"/> the one on (0-based) of <paramref name="count"/>.
        /// </summary>
        internal static string StageText(int stage, int count) =>
            PlaytestText.F("minigame.stage", Math.Max(1, Math.Min(count, stage + 1)), count);

        /// <summary>
        /// A checkpoint's picture on the bar: a booster's icon (the owner's <c>Icons/booster-*.png</c>), the coin, or the game's own chest
        /// (<paramref name="end"/>'s, <see cref="ChestPlan"/>), and until it is reached its count over its foot
        /// (the owner's word of 2026-12-15, "numbers by the boosters and the coins, ×1, as we do in the game": "×1" a booster,
        /// the coins' amount, a Coin Rush's minutes; none on the chest), with how many more it gives (<see cref="More"/>); <see cref="ProgressBars"/>
        /// adds the check once it is reached. While the stage's rewards fly into it one by one, <paramref name="landed"/> of them are in ("+4", "+3"
        /// and so on), and as the first one lands its count goes (<paramref name="count"/>, 1 to 0 of its size; less than none: there until it is reached).
        /// </summary>
        internal static void Checkpoint(IPainter p, SlingshotCheckpoint checkpoint, Box box, bool reached, ChestEnd end, int landed = 0, float count = -1f)
        {
            p.Mark(checkpoint.Chest ? "ui.minigame.chest" : "ui.minigame.checkpoint");
            if (checkpoint.Chest)
            {
                // The game's own chest, shut: the one its opening opens (ChestOpening); once that runs the last one's place is the show's.
                if (!checkpoint.Final || !end.Runs(p.Now))
                {
                    ChestOpeningView.Rest(p, checkpoint.Final ? end.Plan.Rig : end.Plan.Small, box);
                }
            }
            else
            {
                // The table's own reward: a booster's icon, or the coin for coins and a Coin Rush (the owner's word of
                // 2026-12-14: "bring the coins back").
                SlingshotScreen.RewardIcon(p, checkpoint.Reward, box);
                float there = count >= 0f ? count : reached ? 0f : 1f;
                if (there > 0.01f)
                {
                    p.PushTransform(0f, 0f, there, box.CenterX, box.Bottom - (box.Height * CountAt));
                    Count(p, box, CountText(checkpoint.Reward));
                    p.PopTransform();
                }

                // How many more it gives, down to none as they land; the count above goes with the first of them.
                if (there > 0.01f || !reached)
                {
                    More(p, box, checkpoint.Reward.All.Count - Math.Max(1, landed));
                }
            }
        }

        /// <summary>
        /// How many more rewards the stage gives than the one its checkpoint shows (the owner's word of 2026-12-23: any number of them): "+2" on
        /// the small purple pill the game's won tokens have, over the icon's right side, clear of the count at its foot. Nothing for one reward.
        /// </summary>
        private static void More(IPainter p, Box box, int more)
        {
            if (more <= 0)
            {
                return;
            }

            p.Mark("ui.minigame.checkpoint.more");
            float h = box.Height * MoreShare, w = h * 1.5f, x = box.Right + (box.Width * MoreAcross), y = box.Bottom - (box.Height * MoreUp);
            Box face = Kit.Skin(p, SkinSlices.PillPurple, Box.FromCenter(x, y, w, h));
            TextLook look = NavigationSkin.TitleLetters;
            p.Text(PlaytestText.F("minigame.reward.more", more), face.CenterX, face.CenterY, OfferLook.CountType, look.FillTop, face.Width, h * 0.62f / p.U(OfferLook.CountType.Size), look);
        }

        /// <summary>The pill's height, and how far its middle stands beyond the icon's right edge and over its foot (shares of the icon's).</summary>
        private const float MoreShare = 0.36f, MoreAcross = 0.07f, MoreUp = 0.50f;

        /// <summary>A reward's count on its icon: "×1" a booster's charges, the coins' amount, a Coin Rush's minutes ("60m").</summary>
        internal static string CountText(SlingshotStage reward) => CountText(reward.Reward, reward.Amount);

        internal static string CountText(SlingshotRewardKind kind, int amount) => kind switch
        {
            SlingshotRewardKind.Booster => PlaytestText.F("offer.times", amount),
            SlingshotRewardKind.CoinRush => PlaytestText.F("minigame.slingshot_physics.rush_count", amount),
            _ => PlaytestText.F("minigame.reward.coins", amount),
        };

        /// <summary>A count over the foot of an icon in <paramref name="box"/>: the game's counts, white Lilita One letters in a dark brown outline.</summary>
        private static void Count(IPainter p, Box box, string text)
        {
            p.Mark("font.shop");
            TextLook look = NavigationSkin.TitleLetters;
            float h = box.Height * CountShare;
            p.Text(text, box.CenterX, box.Bottom - (box.Height * CountAt), OfferLook.CountType, look.FillTop, box.Width * 1.5f, h / p.U(OfferLook.CountType.Size), look);
        }

        /// <summary>A checkpoint's count: its height as a share of the icon's, and how far its middle stands over the icon's foot.</summary>
        private const float CountShare = 0.46f, CountAt = 0.1f;

        /// <summary>
        /// The acorns left by the slingshot (the owner's words of 2026-12-15: "remove the acorns' plaque, put a stack of acorns
        /// by the slingshot and write on it how many", then "use this instead of the stack"): a soft shadow on the ground, the
        /// owner's sack of acorns (<see cref="AcornSack"/>; faded when none is left) with the count written big over the acorn
        /// on its front; the drawn pyramid of acorns (<see cref="AcornStack"/>) while the picture is missing.
        /// </summary>
        private static void AcornPile(IPainter p, SlingshotRegions r, int acorns) => Pile(p, r.Acorns, acorns, count: true);

        /// <summary>The owner's sack of acorns, by the painter's name (<see cref="OwnerPictures.SlingshotAcornSack"/>).</summary>
        internal static readonly string AcornSackPicture = PainterBase.DecorPrefix + OwnerPictures.SlingshotAcornSack;

        /// <summary>The explainer's picture of the acorns, as wide as this (reference units).</summary>
        private const float PileUnits = 150f;

        /// <summary>The acorns in <paramref name="box"/>: the owner's sack, else the drawn stack; with <paramref name="count"/> the number on it.</summary>
        private static void Pile(IPainter p, Box box, int acorns, bool count)
        {
            p.Mark("ui.minigame.acorns");
            if (p.HasSprite(AcornSackPicture))
            {
                SlingshotPhysicsArt.SunShadow(p, box.Left + (box.Width * 0.6f), box.Bottom - (box.Height * 0.02f), box.Width * 0.4f);
                if (acorns <= 0 && count)
                {
                    p.PushAlpha(0.45f);
                }

                p.Sprite(AcornSackPicture, box);
                if (acorns <= 0 && count)
                {
                    p.PopAlpha();
                }

                if (count)
                {
                    Number(p, AcornSack.Number(box), box.Width, acorns);
                }

                return;
            }

            Box stack = AcornSack.Stand(box);
            float a = stack.Width * AcornStack.Size;
            p.FillRound(new Box(stack.Left + (a * 0.15f), stack.Bottom - (a * 0.16f), stack.Right - (a * 0.15f), stack.Bottom + (a * 0.12f)), a * 0.14f, C.GardenShadow.WithAlpha(0.28f));
            if (acorns <= 0)
            {
                p.PushAlpha(0.4f);
            }

            foreach (Box acorn in AcornStack.Acorns(stack, acorns))
            {
                SlingshotScreen.Acorn(p, acorn);
            }

            if (acorns <= 0)
            {
                p.PopAlpha();
            }

            if (!count)
            {
                return;
            }

            Number(p, AcornStack.Number(stack), stack.Width, acorns);
        }

        /// <summary>The acorns' count written big in <paramref name="number"/>: the game's counts, white Lilita One letters in a dark brown outline.</summary>
        private static void Number(IPainter p, Box number, float width, int acorns)
        {
            p.Mark("font.shop");
            TextLook look = NavigationSkin.TitleLetters;
            p.Text(PlaytestText.F("minigame.slingshot_physics.acorns", acorns), number.CenterX, number.CenterY, OfferLook.CountType, look.FillTop, width * 1.2f, number.Height / p.U(OfferLook.CountType.Size), look);
        }

        /// <summary>
        /// Slingshot+'s "How to play" card (<see cref="Overlay.MiniGameInfo"/>, the owner's word of 2026-12-14), in the game's
        /// popup look over the page: a tap shoots, an empty table reaches the next checkpoint, then what each material does, each
        /// beside a few of the things in their volumes (the acorn, the chest); "Got it" and the round close close it.
        /// </summary>
        public static void Info(IPainter p, DesignApp app, float since)
        {
            p.Mark("ui.minigame.info");
            (string Key, PhysicsItemKind[] Kinds)[] rows =
            {
                ("minigame.slingshot_physics.info.shoot", Array.Empty<PhysicsItemKind>()),
                ("minigame.slingshot_physics.info.goal", Array.Empty<PhysicsItemKind>()),
                ("minigame.slingshot_physics.info.pop", new[] { PhysicsItemKind.Preserve, PhysicsItemKind.Toadstool }),
                ("minigame.slingshot_physics.info.crack", new[] { PhysicsItemKind.Planter, PhysicsItemKind.Block, PhysicsItemKind.Barrel }),
                ("minigame.slingshot_physics.info.solid", new[] { PhysicsItemKind.Churn, PhysicsItemKind.Beam }),
            };
            const float RowUnits = 160f, ButtonUnits = 190f;
            CardRegions card = Kit.Card(p, (rows.Length * RowUnits) + ButtonUnits, PlaytestText.T("minigame.slingshot_physics.info.title"), app.CardClose, Kit.Pop(since));
            Box body = card.Body;
            Box button = ScreenLayout.CardButton(body, body.Bottom - p.U(DesignTokens.Size.CardPrimaryHeight) - p.U(14f), true, p.U(1f));
            float rowH = (button.Top - p.U(16f) - body.Top) / rows.Length, artW = body.Width * 0.3f;
            for (int i = 0; i < rows.Length; i++)
            {
                Box row = new Box(body.Left, body.Top + (i * rowH), body.Right, body.Top + ((i + 1) * rowH));
                Box art = new Box(row.Left, row.Top + p.U(8f), row.Left + artW, row.Bottom - p.U(8f));
                InfoArt(p, app, i, rows[i].Kinds, art);
                Box text = new Box(art.Right + p.U(16f), row.Top, row.Right, row.Bottom);
                IReadOnlyList<string> lines = EndCards.Lines(p, PlaytestText.T(rows[i].Key), T.Body, text.Width, 2);
                float lineH = Math.Min(p.U(44f), rowH / 2.6f), y = text.CenterY - ((lines.Count - 1) * lineH / 2f);
                foreach (string line in lines)
                {
                    p.TextLeft(line, text.Left, y, T.Body, C.InkBrown, text.Width, 1f, TextLook.Plain(C.InkBrown));
                    y += lineH;
                }
            }

            Kit.PrimaryButton(p, button, PlaytestText.T("minigame.slingshot_physics.info.ok"), app.CardClose);
            Kit.EndCard(p);
        }

        /// <summary>A "How to play" row's picture: the acorn, the chest, or the row's things as volumes standing side by side.</summary>
        private static void InfoArt(IPainter p, DesignApp app, int row, PhysicsItemKind[] kinds, Box art)
        {
            float side = Math.Min(art.Width, art.Height);
            if (row == 0)
            {
                SlingshotScreen.Acorn(p, Box.FromCenter(art.CenterX, art.CenterY, side * 0.8f, side * 0.8f));
                return;
            }

            if (row == 1)
            {
                p.Mark("ui.minigame.chest");
                ChestOpeningView.Rest(p, app.SlingshotPhysics.Chest.Plan.Rig, Box.FromCenter(art.CenterX, art.CenterY, side, side));
                return;
            }

            Volumes(p, app, kinds, art);
        }

        /// <summary>A few things as volumes standing side by side, fitted in <paramref name="art"/> (the How to play card's rows, the explainer's pictures).</summary>
        private static void Volumes(IPainter p, DesignApp app, PhysicsItemKind[] kinds, Box art)
        {
            // Not the scene's renderer: things without a number are told apart by their place in the list, as its tables are.
            VolumeRenderer renderer = app.SlingshotPhysics.Samples;
            renderer.Begin();
            float x = 0f, height = 0f;
            var widths = new float[kinds.Length];
            for (int i = 0; i < kinds.Length; i++)
            {
                (float w, float h, _) = PhysicsVolumes.Size(kinds[i]);
                widths[i] = w;
                height = Math.Max(height, h);
            }

            const float Gap = 0.12f;
            for (int i = 0; i < kinds.Length; i++)
            {
                x += widths[i] / 2f;
                renderer.Add(VolumeItem.Resting(kinds[i], PhysicsPose.Upright, x, 0f, 0f, 0f));
                x += (widths[i] / 2f) + Gap;
            }

            float span = x - Gap;
            VolumeViewport view = VolumeViewport.Fit(art, -0.1f, -0.25f, span + 0.1f, height + 0.35f);
            SlingshotPhysicsVolumeArt.Paint(p, renderer.Build(), view);
        }

        /// <summary>The painter's name of the owner's logo, the page's title (the wooden sign stands in while it is missing).</summary>
        public static readonly string Logo = PainterBase.DecorPrefix + OwnerPictures.SlingshotLogo;

        /// <summary>
        /// The owner's table picture of a stage (<see cref="SlingshotScenePictures.TableFor"/>, the tables taken in turn) when
        /// the build carries it, else null: the drawn table stands in.
        /// </summary>
        internal static SlingshotPhysicsVolumeArt.TablePicture? TablePicture(IPainter p, int stage)
        {
            SlingshotTablePicture table = SlingshotScenePictures.TableFor(stage);
            string name = TableNames[Array.IndexOf(SlingshotScenePictures.Tables, table)];
            return p.HasSprite(name) ? new SlingshotPhysicsVolumeArt.TablePicture(name, table) : null;
        }

        /// <summary>The painter's names of the table pictures, in <see cref="SlingshotScenePictures.Tables"/>' order (made once).</summary>
        private static readonly string[] TableNames = Array.ConvertAll(SlingshotScenePictures.Tables, t => PainterBase.DecorPrefix + t.Picture);

        /// <summary>
        /// Draws the owner's four table pictures of 2026-12-14 in place of the tables as objects (off since his word of 2026-12-22;
        /// kept to compare: one table of the usual size only).
        /// </summary>
        public static bool PictureTables { get; set; }

        /// <summary>The tables of the stage on now.</summary>
        private static IReadOnlyList<PhysicsBoard> Boards(SlingshotPhysicsGame game) => game.Stages[game.Stage].Boards;

        /// <summary>The ground of a stage and its tables on it (<see cref="SlingshotFormsBoards"/>), before its things.</summary>
        internal static void AddTables(VolumeRenderer renderer, IReadOnlyList<PhysicsBoard> boards, int stage)
        {
            renderer.Ground(SlingshotFormsBoards.Ground(boards));
            for (int i = 0; i < boards.Count; i++)
            {
                SlingshotFormsBoards.Add(renderer, boards[i], stage);
            }
        }

        /// <summary>The tables of a stage and of the one after it with their paint, to build ahead, and the stage's own turned, as they go down in the passage.</summary>
        internal static IReadOnlyList<(IReadOnlyList<PhysicsBoard> Boards, int Look)> Tables(IReadOnlyList<PhysicsStage> stages, int stage)
        {
            var tables = new List<(IReadOnlyList<PhysicsBoard>, int)>(4);
            for (int i = stage; i < Math.Min(stages.Count, stage + 2); i++)
            {
                tables.Add((stages[i].Boards, i));
            }

            if (stage + 1 < stages.Count)
            {
                // Turning, a top shows its medals on every side but where it stands square.
                foreach (float turn in new[] { MathF.PI / 4f, 0f })
                {
                    tables.Add((stages[stage].Boards.Select(b => new PhysicsBoard(b.X, b.Y, b.Z, b.Width, b.Depth, turn)).ToArray(), stage));
                }
            }

            return tables;
        }

        /// <summary>
        /// The scene's volumes, built and painted in one go: the table (the owner's picture of the stage in slices at its
        /// physics pieces' turns, or the drawn table), every item on it as its body is (turned, its damage, a white flash after
        /// a hit, fading out of sight once it has fallen behind the table), and the acorn: flying from the pouch into the
        /// scene to the point it strikes, then as its body is, among the items (<see cref="SlingshotPhysicsGame.Acorn"/>). The
        /// draw list it painted.
        /// </summary>
        internal static VolumeDrawList Scene(IPainter p, SlingshotRegions r, SlingshotPhysicsSession s)
        {
            SlingshotPhysicsGame game = s.Game;
            VolumeRenderer renderer = s.Renderer;
            renderer.Begin();
            SlingshotPhysicsVolumeArt.TablePicture? table = PictureTables ? TablePicture(p, game.Stage) : null;
            if (table is { } picture)
            {
                SlingshotPhysicsVolumeArt.AddTablePicture(renderer, picture.Table);
            }
            else
            {
                AddTables(renderer, Boards(game), game.Stage);
            }

            AddItems(renderer, s, game.Items);
            AddItems(renderer, s, game.Fallen);
            AddAcorn(renderer, r, game, s.WindUp.Animation);

            // A jar's break: its pieces, cut from the jar as drawn, where it stood in the order.
            s.Breaks.Add(renderer, game);
            VolumeDrawList list = renderer.Build();
            VolumeViewport view = SlingshotPhysicsLook.View(r);
            s.Breaks.Begin(p, view, game.Time);
            SlingshotPhysicsVolumeArt.PaintKept(p, renderer, view, s.Breaks.Anchor, table);
            return list;
        }

        /// <summary>Things as their bodies are: on the table, or falling past it and lying on the ground, fading at their end.</summary>
        internal static void AddItems(VolumeRenderer renderer, SlingshotPhysicsSession s, IReadOnlyList<PhysicsItem> items, float shown = 1f)
        {
            SlingshotPhysicsGame game = s.Game;
            for (int i = 0; i < items.Count; i++)
            {
                PhysicsItem item = items[i];
                float alpha = item.Shown * shown * (PictureTables ? SlingshotPhysicsLook.Shown(item.Parts, item.X, item.Y, item.Z, item.Rotation) : 1f);
                if (alpha <= 0.01f)
                {
                    continue;
                }

                float flash = item.HitAt >= 0f ? Math.Max(0f, 1f - ((game.Time - item.HitAt) / SlingshotLook.FlashSeconds)) : 0f;
                int damage = item.Spec.Breakable ? item.Spec.Hits - item.Hp : 0;
                int design = s.Breaks.Design(game, item);
                renderer.Add(new VolumeItem(item.Kind, item.X, item.Y, item.Z, item.Rotation, item.Span, damage, item.Struck, flash, alpha, design, item.Id, item.Moving));
            }
        }

        /// <summary>
        /// The acorns as volumes, some of the scene's: each in flight from the pouch where the release left it (the
        /// owner's release frame's pouch point, else the drawn band's full draw) to the strike, then where its body is and as it is
        /// turned, going out of sight behind the table as the items do, or into the distance when it flies on past everything.
        /// </summary>
        private static void AddAcorn(VolumeRenderer renderer, SlingshotRegions r, SlingshotPhysicsGame game, TwigSlingAnimation? twig, float shown = 1f)
        {
            const float Size = SlingshotPhysicsLook.AcornCells;
            IReadOnlyList<PhysicsAcorn> spent = game.SpentAcorns;
            for (int i = 0; i < spent.Count; i++)
            {
                AddAcorn(renderer, spent[i], shown);
            }

            for (int i = 0; i < game.Acting.Count; i++)
            {
                AddAcorn(renderer, game.Acting[i], shown);
            }

            for (int i = 0; i < game.Shots.Count; i++)
            {
                PhysicsShot shot = game.Shots[i];
                if (!shot.Struck)
                {
                    float since = game.Time - shot.FiredAt;
                    (float x, float y, float z, float scale) = Flying(r, shot, twig, since);
                    SlingshotPhysicsVolumeArt.AddAcorn(renderer, x, y, z, Size * scale, shot.Turn(SlingshotPhysicsGame.FlightSeconds - since));
                }
            }
        }

        private static void AddAcorn(VolumeRenderer renderer, PhysicsAcorn acorn, float shown)
        {
            float alpha = acorn.Shown * shown * (PictureTables ? SlingshotPhysicsLook.AcornShown(acorn.X, acorn.Y, acorn.Z, SlingshotPhysicsGame.OffZ) : 1f);
            if (alpha > 0.01f)
            {
                SlingshotPhysicsVolumeArt.AddAcorn(renderer, acorn.X, acorn.Y, acorn.Z, SlingshotPhysicsLook.AcornCells * SlingshotPhysicsLook.AcornFar, acorn.Rotation, alpha);
            }
        }

        /// <summary>Where the acorn is <paramref name="since"/> seconds after its release, on its way to where it strikes, and its size's share.</summary>
        private static (float X, float Y, float Z, float Scale) Flying(SlingshotRegions r, PhysicsShot shot, TwigSlingAnimation? twig, float since)
        {
            (float rx, float ry) = SlingshotPhysicsLook.ReleasePouch(r, twig);
            (float u0, float v0) = SlingshotPhysicsLook.ToWorld(r, rx, ry);
            float depth0 = PhysicsView.Project(SlingshotPhysicsGame.PouchX, SlingshotPhysicsGame.PouchY, SlingshotPhysicsGame.PouchZ).Depth;
            (float x, float y, float z) = shot.From;
            return SlingshotPhysicsLook.Flight(u0, v0, depth0, x, y, z, since / SlingshotPhysicsGame.FlightSeconds);
        }

        /// <summary>Each acorn's short soft trail while it flies to the table: soft puffs behind it from cream to gold, smaller and fainter the older.</summary>
        private static void Trail(IPainter p, SlingshotRegions r, SlingshotPhysicsSession s)
        {
            for (int i = 0; i < s.Game.Shots.Count; i++)
            {
                if (!s.Game.Shots[i].Struck)
                {
                    Trail(p, r, s, s.Game.Shots[i]);
                }
            }
        }

        private static void Trail(IPainter p, SlingshotRegions r, SlingshotPhysicsSession s, PhysicsShot shot)
        {
            p.Mark("ui.minigame.puff");
            float since = s.Game.Time - shot.FiredAt;
            for (int i = SlingshotPhysicsLook.TrailPuffs; i >= 1; i--)
            {
                float at = since - ((i + 1.2f) * SlingshotPhysicsLook.TrailGap);
                if (at < 0f)
                {
                    continue;
                }

                (float x, float y, float z, float scale) = Flying(r, shot, s.WindUp.Animation, at);
                (float px, float py) = SlingshotPhysicsLook.Project(r, x, y, z);
                (float width, float alpha) = SlingshotPhysicsLook.Trail(i);
                float radius = SlingshotPhysicsLook.AcornCells * scale * width * r.Cell / 2f * PhysicsView.ScaleAt(PhysicsView.Project(x, y, z).Depth);
                SlingshotPhysicsArt.SoftBlob(p, px, py, radius * 1.3f, radius * 1.3f, C.CreamTop.Mix(C.MedalGold, 0.45f * i / SlingshotPhysicsLook.TrailPuffs), alpha);
            }
        }

        /// <summary>
        /// A tap on the scene at the page point (x, y): a shot at the thing showing under it, moving or not, else at the nearest within
        /// <see cref="SlingshotPhysicsLook.TapReach"/>; a tap on nothing does nothing (<see cref="SlingshotPhysicsTaps.Tap"/>).
        /// </summary>
        private static void Tap(DesignApp app, SlingshotRegions r, float x, float y)
        {
            (float u, float v) = SlingshotPhysicsLook.View(r).View(x, y);
            if (app.SlingshotPhysics.Taps.Tap(app.SlingshotPhysics.Game, u, v, app.Now, out bool empty))
            {
                app.Sound.Play(SoundCue.Tap);
            }
            else if (empty)
            {
                app.Sound.Play(SoundCue.Refused);
            }
        }

        /// <summary>
        /// The page's shake now: the shot's hits weighed by the mass of what took them and its thuds by the mass behind them
        /// (<see cref="SlingshotPhysicsLook.Knock"/>; nothing is built for it).
        /// </summary>
        private static (float Dx, float Dy) Shake(SlingshotPhysicsGame game)
        {
            float amount = 0f, phase = 0f, now = game.Time;
            for (int k = 0; k < 3; k++)
            {
                IReadOnlyList<PhysicsHit> hits = k == 0 ? game.Hits : k == 1 ? game.GroundHits : game.EarlierHits;
                for (int i = 0; i < hits.Count; i++)
                {
                    PhysicsHit hit = hits[i];
                    if (hit.Cause == PhysicsBreakCause.Fall)
                    {
                        // Over the edge: nothing is knocked until it lands.
                        continue;
                    }

                    PhysicsItemSpec spec = PhysicsItems.Of(hit.Kind);
                    (float w, float h, float d) = PhysicsVolumes.Size(hit.Kind);
                    float mass = spec.Density * w * h * d * 0.6f;
                    SlingshotPhysicsLook.Knock(ref amount, ref phase, hit.At, hit.Strength, mass / 2.5f, now);
                }

                IReadOnlyList<PhysicsThud> thuds = Thuds(game, k);
                for (int i = 0; i < thuds.Count; i++)
                {
                    PhysicsThud thud = thuds[i];
                    SlingshotPhysicsLook.Knock(ref amount, ref phase, thud.At, thud.Strength, thud.Mass / 2.5f, now);
                }
            }

            return SlingshotPhysicsLook.Tremble(amount, phase);
        }

        /// <summary>The thuds on the tables, on the ground, and of the shots just before these.</summary>
        private static IReadOnlyList<PhysicsThud> Thuds(SlingshotPhysicsGame game, int k) => k == 0 ? game.Thuds : k == 1 ? game.GroundThuds : game.EarlierThuds;

        /// <summary>
        /// The debris of what broke in this shot, where it broke: on the table it pops in place over the item's middle, on the ground
        /// where it landed (<see cref="SlingshotPhysicsGame.GroundHits"/>); what never breaks lies there itself. A struck can rings
        /// round its middle (a churn is too tall for it: the blow shows where it was struck).
        /// </summary>
        private static void Debris(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game)
        {
            Debris(p, r, game, game.Hits);
            Debris(p, r, game, game.GroundHits);
            Debris(p, r, game, game.EarlierHits);
        }

        private static void Debris(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game, IReadOnlyList<PhysicsHit> hits)
        {
            float cell = r.Cell;
            for (int i = 0; i < hits.Count; i++)
            {
                PhysicsHit hit = hits[i];
                float since = game.Time - hit.At;
                PhysicsItemSpec spec = PhysicsItems.Of(hit.Kind);
                if (since < 0f || since > SlingshotPhysicsDebris.DebrisSeconds || SlingshotPhysicsLook.Hidden(Boards(game), hit.X, hit.Y, hit.Z)
                    || (!hit.Broke && !(hit.Kind == PhysicsItemKind.Can && hit.Cause == PhysicsBreakCause.Acorn)))
                {
                    continue;
                }

                // Its velocity on the page: cells a second, y down (on the ground its pieces stay where it landed).
                bool ground = hit.Cause == PhysicsBreakCause.Ground;
                float vu = hit.Vx * (ground ? 0.4f : 1f), vv = ground ? 0f : -((hit.Vy * PitchCos) + (hit.Vz * PitchSin));
                (float x, float y) = SlingshotPhysicsLook.Project(r, hit.X, hit.Y, hit.Z);
                if (SlingshotPhysicsDebris.IsLanding(spec.Break))
                {
                    // A struck can rings round its middle: the landing's pieces are placed from the ground under it.
                    y += PhysicsVolumes.Size(hit.Kind).Height * cell / 2f;
                }

                // Its pieces are cut from it in the scene (SlingshotPhysicsBreaks): only its sparkles here.
                SlingshotPhysicsArt.Debris(p, hit.Kind, x, y, vu, vv, since, cell, hit.Id, shards: !SlingshotPhysicsBreaks.Cuts(hit));
            }
        }

        private static readonly float PitchCos = (float)Math.Cos(PhysicsView.Pitch), PitchSin = (float)Math.Sin(PhysicsView.Pitch);

        /// <summary>A little dust where something knocked hard without breaking (none where the table hides it).</summary>
        private static void Puffs(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game)
        {
            for (int k = 0; k < 3; k++)
            {
                IReadOnlyList<PhysicsThud> thuds = Thuds(game, k);
                for (int i = 0; i < thuds.Count; i++)
                {
                    PhysicsThud thud = thuds[i];
                    float since = game.Time - thud.At;
                    if (since < 0f || since > SlingshotPhysicsDebris.PuffSeconds || SlingshotPhysicsLook.Hidden(Boards(game), thud.X, thud.Y, thud.Z))
                    {
                        continue;
                    }

                    (float x, float y) = SlingshotPhysicsLook.Project(r, thud.X, thud.Y, thud.Z);
                    SlingshotPhysicsArt.Puff(p, x, y, Math.Min(1f, (thud.Strength - SlingshotPhysicsGame.ThudSpeed) / 6f), since, r.Cell);
                }
            }

            // The acorns' own knocks.
            Touches(p, r, game, game.EarlierTouches);
            Touches(p, r, game, game.Touches);
        }

        private static void Touches(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game, IReadOnlyList<PhysicsTouch> touches)
        {
            for (int i = 0; i < touches.Count; i++)
            {
                PhysicsTouch touch = touches[i];
                float since = game.Time - touch.At;
                if (since < 0f || since > SlingshotPhysicsDebris.PuffSeconds || SlingshotPhysicsLook.Hidden(Boards(game), touch.X, touch.Y, touch.Z))
                {
                    continue;
                }

                (float x, float y) = SlingshotPhysicsLook.Project(r, touch.X, touch.Y, touch.Z);
                SlingshotPhysicsArt.Touch(p, touch.Kind, x, y, touch.Strength, since, r.Cell, i);
            }
        }

        /// <summary>
        /// The blow in the colours of what was struck (<see cref="SlingshotPhysicsArt.Blow"/>) where the acorn struck (the view-plane point it
        /// was aimed at, on the struck surface); none for a miss.
        /// </summary>
        private static void Pop(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game)
        {
            for (int i = 0; i < game.Shots.Count; i++)
            {
                PhysicsShot shot = game.Shots[i];
                float after = game.Time - shot.StrikeAt;
                if (!shot.Struck || shot.StruckKind is not { } kind || after < 0f || after >= SlingshotPhysicsLook.PopSeconds)
                {
                    continue;
                }

                (float x, float y) = SlingshotPhysicsLook.ToScreen(r, shot.U, shot.V);
                p.Mark("ui.minigame.acorn_pop");
                SlingshotPhysicsArt.Blow(p, kind, x, y, SlingshotScreen.AcornSize(r), after / SlingshotPhysicsLook.PopSeconds);
            }
        }

        /// <summary>
        /// Three or more gone one after another: "Combo ×N" pops up in the sky over where the first shot of it struck and stays there, counting on
        /// over the next quick shots for as long as things keep going (<see cref="SlingshotPhysicsGame.Combo"/>).
        /// </summary>
        private static void Combo(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game, float left = 1f)
        {
            IReadOnlyList<float> gone = game.Combo;
            int broken = gone.Count;
            if (broken < SlingshotPhysicsLook.ComboFrom)
            {
                return;
            }

            (float scale, float alpha) = SlingshotPhysicsLook.Combo(game.Time - gone[SlingshotPhysicsLook.ComboFrom - 1], game.Time - gone[broken - 1]);
            scale *= left;
            if (alpha <= 0f || scale < 0.02f)
            {
                return;
            }

            p.Mark("ui.minigame.combo");
            (float x, float y) = SlingshotPhysicsLook.ToScreen(r, Math.Max(1.7f, Math.Min(SlingshotPhysicsLook.TableWidth - 1.7f, game.ComboU)), SlingshotPhysicsLook.ComboV);
            p.PushAlpha(alpha);
            p.Text(PlaytestText.F("minigame.slingshot_physics.combo", broken), x, y, T.Reward, C.InkBrown, r.Shelves.Width * 0.8f, scale * (1f + (0.05f * Math.Min(6, broken - SlingshotPhysicsLook.ComboFrom))), TextLook.Headline);
            p.PopAlpha();
        }

        /// <summary>The owner's frames of Twig asked for ahead of the one due (at 60 a second a tenth of a second and more).</summary>
        private const int FramesAhead = 8;

        /// <summary>
        /// Draws <paramref name="draw"/> without holding the frame for its pictures where the painter can (the phone's,
        /// <see cref="ITransientPictures"/>): a picture not ready there is asked for and left out.
        /// </summary>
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

        /// <summary>
        /// Twig and his slingshot on the page's bottom. With the owner's frames (<see cref="SlingshotPhysicsSession.TwigSling"/>)
        /// it is the frame of the moment, standing on the page's bottom line with its release pouch over the slingshot's place:
        /// frame 0 at rest, the frames from the first after a tap; the frames carry the band, the pouch and the acorn, so
        /// nothing is drawn over them, and the next <see cref="FramesAhead"/> frames are asked for ahead (at rest the shot's
        /// first ones), a frame not decoded yet leaving the last one drawn on the page. Without them Twig's stock frame stands at the
        /// left and the drawn band and pouch, the acorn in it, go back from the fork toward him over the wind-up and snap
        /// forward at the release, when the acorn leaves the pouch. (The acorn in flight and spent is a volume of the scene.)
        /// </summary>
        private static void Sling(IPainter p, SlingshotRegions r, SlingshotPhysicsSession s, float now)
        {
            SlingshotPhysicsGame game = s.Game;
            SlingshotWindUp windUp = s.WindUp;
            if (windUp.Animation is { } twig)
            {
                p.Mark("ui.minigame.twig");
                p.Mark("ui.minigame.sling");
                int due = windUp.Frame(now), frame = due;
                if (frame != s.TwigShown && s.TwigShown >= 0)
                {
                    // Asked for without holding the page (a phone's painter keeps its last complete frame, shows its loading ring and
                    // stops the page's clock while a picture of the frame is missing): a frame not decoded yet leaves the last one.
                    bool ready = true;
                    Transient(p, () => ready = p.SpriteSize(SlingshotPhysicsSession.TwigSlingFrame(due)) != null);
                    if (!ready)
                    {
                        frame = s.TwigShown;
                    }
                }

                s.TwigShown = frame;
                float stand = r.Cell * SlingshotPhysicsLook.PageScale;
                SlingshotPhysicsArt.SunShadow(p, r.Sling.CenterX - (0.65f * stand), SlingshotPhysicsLook.Floor(r), 0.62f * stand);
                p.Sprite(SlingshotPhysicsSession.TwigSlingFrame(frame), SlingshotPhysicsLook.TwigFrameBox(r, twig, twig.Still ? windUp.Draw(now) : 0f));
                if (!twig.Still)
                {
                    Transient(p, () =>
                    {
                        for (int ahead = 1; ahead <= FramesAhead; ahead++)
                        {
                            p.HasSprite(SlingshotPhysicsSession.TwigSlingFrame(twig.Ahead(windUp.Since(now), ahead)));
                        }
                    });
                }

                return;
            }

            (float px, float py) = SlingshotPhysicsLook.DrawnPouch(r, windUp.Draw(now));
            SlingshotScreen.SlingFrame(p, r, px, py);
            float acorn = SlingshotScreen.AcornSize(r);
            if (windUp.Winding || (!windUp.Playing(now) && game.Acorns > 0 && !game.StageCleared))
            {
                SlingshotScreen.Acorn(p, Box.FromCenter(px, py, acorn, acorn));
            }

            SlingshotScreen.PouchLeather(p, r, px, py);
        }

        /// <summary>
        /// The tapped thing while Twig winds up: a cream ring with a soft ink-brown rim closing in on it until the acorn leaves
        /// the pouch (<see cref="SlingshotPhysicsLook.AimRing"/>), going with it when it moves; and the one tapped for the next shot in a ring
        /// that waits, so the player sees at once that the tap was taken.
        /// </summary>
        private static void Aim(IPainter p, SlingshotRegions r, SlingshotPhysicsSession s, float now)
        {
            if (s.Taps.Aimed(s.Game) is (float u, float v))
            {
                Ring(p, r, u, v, SlingshotPhysicsLook.AimRing(s.WindUp.Since(now) / s.WindUp.ReleaseSeconds, s.WindUp.SinceTap(now)));
            }

            if (s.Taps.NextAimed(s.Game) is (float nu, float nv))
            {
                Ring(p, r, nu, nv, SlingshotPhysicsLook.AimRing(0f, s.WindUp.SinceNext(now)));
            }
        }

        private static void Ring(IPainter p, SlingshotRegions r, float u, float v, (float Radius, float Alpha) look)
        {
            p.Mark("ui.minigame.aim");
            (float x, float y) = SlingshotPhysicsLook.ToScreen(r, u, v);
            float ring = look.Radius * r.Cell, width = Math.Max(1.5f, r.Cell * 0.05f);
            p.StrokeCircle(x, y, ring + width, Math.Max(1f, width * 0.6f), C.InkBrown.WithAlpha(0.45f * look.Alpha));
            p.StrokeCircle(x, y, ring, width, C.CreamTop.WithAlpha(0.95f * look.Alpha));
        }

        /// <summary>The shot's hits as they happen: a break's clink, a knock's thud (one of each a frame), the table's tune when it empties.</summary>
        private static void Sounds(DesignApp app, SlingshotPhysicsSession s)
        {
            SlingshotPhysicsGame game = s.Game;
            bool broke = false, cracked = false;
            for (int k = 0; k < 2; k++)
            {
                // The last run's hits too: a new one may have begun inside this frame.
                IReadOnlyList<PhysicsHit> hits = k == 0 ? game.Hits : game.EarlierHits;
                for (int i = hits.Count - 1; i >= 0 && hits[i].At > s.Heard; i--)
                {
                    broke |= hits[i].Broke;
                    cracked |= !hits[i].Broke && hits[i].Cause != PhysicsBreakCause.Fall;
                }
            }

            // What lands under the table is heard there: its break, or a thud.
            broke |= game.GroundHits.Count > 0 && game.GroundHits[game.GroundHits.Count - 1].At > s.Heard;
            cracked |= game.GroundThuds.Count > 0 && game.GroundThuds[game.GroundThuds.Count - 1].At > s.Heard;
            s.Heard = game.Time;

            if (broke)
            {
                app.Sound.Play(SoundCue.Clear);
            }
            else if (cracked)
            {
                app.Sound.Play(SoundCue.Refused);
            }

            if (!s.Tuned && game.StageCleared && !game.Busy)
            {
                s.Tuned = true;
                app.Sound.Play(SoundCue.PodDone);
            }
        }
    }
}
