using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using Cells = Bloomlings.Client.UI.Design.BloomNectarPassageSheet;
using DigCells = Bloomlings.Client.UI.Design.SprigGardenDigSheet;
using Way = Bloomlings.Client.UI.Design.BloomNectarPassage;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The session's part in the passage between two recipes (<see cref="Way"/>, the owner's word of 2026-12-23): it begins as the last
    /// place of the solving mix shows green, and the game goes on to the next recipe once, as the nectar stands over the board, whatever
    /// the clock says when the page is drawn again (closed meanwhile, it comes back to the recipe the clock says). After the last recipe
    /// no passage plays.
    /// </summary>
    public sealed partial class BloomNectarSession
    {
        private int _passageCue;

        /// <summary>When the passage on (or the last one) began, −1 for none; and the recipe it leaves.</summary>
        public float PassageAt { get; private set; } = -1f;

        public int PassageFrom { get; private set; } = -1;

        /// <summary>
        /// Each recipe's rewards, a list a recipe (the owner's word of 2026-12-23: the rewards and how many a stage gives can be changed
        /// freely; 1 to <see cref="RewardRow.Most"/>): today the one its checkpoint shows. Read through <see cref="RewardsOf"/> alone.
        /// </summary>
        public IReadOnlyList<IReadOnlyList<SlingshotStage>>? Rewards { get; set; }

        /// <summary>The rewards recipe <paramref name="stage"/> gives: what springs out of the jar once it is guessed, and what the sign before it shows.</summary>
        public IReadOnlyList<SlingshotStage> RewardsOf(int stage)
        {
            Rewards ??= Checkpoints.All.Select(c => (IReadOnlyList<SlingshotStage>)new[] { c.Reward }).ToArray();
            return Rewards[Math.Max(0, Math.Min(Rewards.Count - 1, stage))];
        }

        /// <summary>How long after the passage's start the last won reward lands in its checkpoint.</summary>
        private float LandedAt => Way.LandedAt(PassageFrom < 0 ? 1 : RewardsOf(PassageFrom).Count);

        /// <summary>The seconds since the passage on began at <paramref name="now"/>, or −1 when none plays.</summary>
        public float Passage(float now)
        {
            float t = now - PassageAt;
            return PassageAt < 0f || t < 0f || t >= Way.Seconds ? -1f : t;
        }

        /// <summary>The seconds since the last won reward landed in its checkpoint (below 0 before it has).</summary>
        public float SinceLanded(float now) => now - PassageAt - LandedAt;

        /// <summary>When the bar goes on to the next recipe's window: so that it scrolls half a second after the landing.</summary>
        public float BarOnAt => PassageAt + LandedAt + 0.15f;

        /// <summary>Begins the passage once a recipe with another after it is guessed, and brings the next recipe on once the nectar covers the board (the page's clock).</summary>
        public void Pass(float now)
        {
            if (Game.Solved && SolvedAt >= 0f && Game.Stage + 1 < Game.StageCount && PassageFrom != Game.Stage)
            {
                PassageAt = SolvedAt;
                PassageFrom = Game.Stage;
                _passageCue = 0;
            }

            if (PassageAt >= 0f && PassageFrom == Game.Stage && now - PassageAt >= Way.CoveredAt)
            {
                Game.NextRecipe();
                Reset(BarOnAt);
            }
        }

        private void EndPassage()
        {
            PassageAt = -1f;
            PassageFrom = -1;
        }

        /// <summary>
        /// The passage's sounds as the page's clock comes to them, each once: the last won reward landing on the bar, the flood rising, the
        /// sign breaking the surface, the clean board. One long past (the page was closed) stays silent.
        /// </summary>
        public void PassageSounds(float now, Action<SoundCue> play)
        {
            const float early = 0.04f, late = 0.25f;
            for (float t = now + early - PassageAt; PassageAt >= 0f && _passageCue < 4; _passageCue++)
            {
                (float at, SoundCue cue) = _passageCue switch
                {
                    0 => (LandedAt, SoundCue.Key),
                    1 => (Math.Max(Way.RiseAt, LandedAt + 0.05f), SoundCue.Booster),
                    2 => (Way.SignUpAt, SoundCue.Tap),
                    _ => (Way.EmptyAt - 0.1f, SoundCue.Clear),
                };
                if (t < at)
                {
                    return;
                }

                if (t < at + late)
                {
                    play(cue);
                }
            }
        }
    }

    /// <summary>
    /// The passage between Bloom's Nectar's recipes drawn over the page (<see cref="Way"/>, the owner's word of 2026-12-23): the kit says
    /// where everything is, this lays its pictures there. The page draws the recipe the session is on, its jar at the passage's pose, its
    /// bar, its plaque turning over and its places and ingredients hopping in; what the nectar covers is not drawn.
    /// </summary>
    public static partial class BloomNectarScreen
    {
        /// <summary>The passage's pictures (<see cref="Cells"/>): the nectar under its surface, the sign that floats in it, the sheet.</summary>
        public static readonly string PassageBody = PainterBase.DecorPrefix + OwnerPictures.NectarPassageBodyFile;

        public static readonly string PassageSign = PainterBase.DecorPrefix + OwnerPictures.NectarPassageSign;

        public static readonly string PassageSheet = PainterBase.DecorPrefix + OwnerPictures.NectarPassage;

        /// <summary>The next stage's chest on the sign: the owner's closed one of Treasure Trail, and where it stands in its picture (shares of it).</summary>
        private static readonly string PassageChest = PainterBase.DecorPrefix + OwnerPictures.TreasureChest(TreasureChestTier.Medium, open: false);

        private static readonly Box PassageChestPart = new Box(19f / 470f, 66f / 420f, 432f / 470f, 407f / 420f);

        private static readonly NectarCell BodyCell = new NectarCell(new Box(0f, 0f, Cells.BodyWidth, Cells.BodyHeight), 0f, 0f, Cells.BodyScale);

        private static readonly NectarCell[] DropCells = { Cells.Drop0, Cells.Drop1, Cells.Drop2 };

        /// <summary>The sign's lettering: the recipe's number on the berry ribbon, "Next reward" on the cream, and the rewards' counts, as the game's titles and counts, a little heavier.</summary>
        private static readonly TextLook RibbonLetters = NavigationSkin.TitleLetters with { Outline = C.NectarSignInk, OutlineEm = 0.085f, ExtrudeEm = 0.07f };

        private static readonly TextLook CreamLetters = new TextLook(C.NectarSignWords, C.NectarSignWords, C.NectarSignWords, 0f, 0f, 0f);

        private static readonly TextLook CountLetters = NavigationSkin.TitleLetters with { OutlineEm = 0.095f, ExtrudeEm = 0.06f };

        /// <summary>Mix while the page is not clear yet: drawn as it will be, taking no tap.</summary>
        private static readonly Action MixWaits = () => { };

        private static PassageShow? s_show;

        /// <summary>What one passage shows, worked out once: its places and its words; and the surface, the stream and the mesh, set every frame.</summary>
        private sealed class PassageShow
        {
            public PassageShow(IPainter p, BloomNectarSession s, Box safe, int from)
            {
                float u = p.U(1f);
                (From, At, Width, Height, Safe, Unit) = (from, s.PassageAt, p.Width, p.Height, safe, u);
                BloomNectarGame game = s.Game;
                Recipes = game.Recipes;
                NectarRecipe done = Recipes[from], next = Recipes[from + 1];
                BloomNectarRegions a = BloomNectarLook.Page(safe, u, done.Slots, done.Kinds.Length, game.FitSlots), b = BloomNectarLook.Page(safe, u, next.Slots, next.Kinds.Length, game.FitSlots);
                Bar = ProgressBarLook.Parts(a.Bar);
                // The solved row where its mix stands on the grid (the page may be opened again when the game is past it: the grid's last row then).
                int mixes = game.Stage == from ? game.Guesses.Count : a.Rows, at = Math.Max(0, mixes - 1 - BloomNectarLook.Shown(a.Rows, mixes, open: false).FirstMix);
                NectarIngredient[] secret = BloomNectarGame.Secret(done);
                var row = new (NectarIngredient Kind, float X, float Y, float Size)[secret.Length];
                for (int i = 0; i < row.Length; i++)
                {
                    Box cell = BloomNectarLook.Cell(a, i, at);
                    row[i] = (secret[i], cell.CenterX / u, cell.CenterY / u, BloomNectarLook.Icon(cell, PlaceIcon).Height / u);
                }

                Scene = new NectarPassageScene(p.Width / u, p.Height / u, Units(b.Jar, u), Units(a.Timer, u), a.Bar.CenterY / u, Bar.X(s.Checkpoints.Track.At(from, s.Checkpoints.First(from))) / u,
                    b.TrayTiles[1].Bottom / u, row, done.Kinds, next.Kinds);
                Panel = Units(b.Panel, u);
                Won = s.RewardsOf(from);
                Next = s.RewardsOf(from + 1);
                WonCounts = Counts(Won);
                NextCounts = Counts(Next);
                Number = PlaytestText.F("minigame.nectar.recipe", from + 2);
                Words = PlaytestText.T("minigame.next_reward");
                Places = Way.RewardPlaces(Next.Count);
                Surface = new NectarSurface(Scene.Width);
            }

            /// <summary>The recipe left, and when its passage began: each has its own, as the solved row stands where its mix was.</summary>
            public int From { get; }

            public float At { get; }

            public float Width { get; }

            public float Height { get; }

            public Box Safe { get; }

            public float Unit { get; }

            public IReadOnlyList<NectarRecipe> Recipes { get; }

            public NectarPassageScene Scene { get; }

            /// <summary>The checkpoints' bar on the screen, the same in every recipe.</summary>
            public ProgressBarParts Bar { get; }

            /// <summary>The board's cream panel (reference units).</summary>
            public Box Panel { get; }

            /// <summary>The rewards won and the next recipe's, each with its count's words (none for a chest).</summary>
            public IReadOnlyList<SlingshotStage> Won { get; }

            public IReadOnlyList<SlingshotStage> Next { get; }

            public string[] WonCounts { get; }

            public string[] NextCounts { get; }

            public NectarRewardPlace[] Places { get; }

            /// <summary>"Recipe 2" and "Next reward".</summary>
            public string Number { get; }

            public string Words { get; }

            public NectarSurface Surface { get; }

            public NectarStream Stream { get; } = new NectarStream();

            public NectarMesh Mesh { get; } = new NectarMesh();

            private static string[] Counts(IReadOnlyList<SlingshotStage> rewards) =>
                rewards.Select(r => r.Reward == SlingshotRewardKind.Chest ? string.Empty : SlingshotPhysicsScreen.CountText(r)).ToArray();

            private static Box Units(Box b, float u) => new Box(b.Left / u, b.Top / u, b.Right / u, b.Bottom / u);
        }

        /// <summary>The show of the passage on (made again when the screen's shape, the recipes or their rewards changed), its rewards' pictures asked for ahead.</summary>
        private static PassageShow Show(IPainter p, BloomNectarSession s, Box safe)
        {
            PassageShow? show = s_show;
            if (show == null || show.From != s.PassageFrom || show.At != s.PassageAt || show.Width != p.Width || show.Height != p.Height || show.Unit != p.U(1f) || show.Safe.Top != safe.Top || show.Safe.Bottom != safe.Bottom
                || show.Recipes != s.Game.Recipes || show.Won != s.RewardsOf(s.PassageFrom) || show.Next != s.RewardsOf(s.PassageFrom + 1))
            {
                show = new PassageShow(p, s, safe, s.PassageFrom);
                s_show = show;
                WarmShow(p, show);
            }

            return show;
        }

        private static void WarmShow(IPainter p, PassageShow show)
        {
            if (p is IPictureWarmer warmer && warmer.WarmsPictures)
            {
                warmer.Warm(() =>
                {
                    foreach (SlingshotStage reward in show.Won)
                    {
                        RewardPicture(p, reward, Box.FromCenter(0f, 0f, Way.WonSize * show.Unit, Way.WonSize * show.Unit), onSign: false);
                    }

                    for (int i = 0; i < show.Next.Count; i++)
                    {
                        RewardPicture(p, show.Next[i], Box.FromCenter(0f, 0f, show.Places[i].Side * show.Unit, show.Places[i].Side * show.Unit), onSign: true);
                    }

                    foreach (NectarIngredient kind in show.Scene.Next)
                    {
                        p.HasSprite(Ingredient(kind));
                    }
                });
            }
        }

        /// <summary>
        /// Asks for the passage's pictures ahead, so that none is read from the disk in the middle of it: from the recipe's first ingredient
        /// put, as idle work the page never waits for; from the solving mix on as its own, the show worked out while its places turn over.
        /// Before that, and in the last recipe, which has no passage, they take no memory.
        /// </summary>
        private static void AskForPassage(IPainter p, BloomNectarSession s, Box safe, float now)
        {
            bool plays = s.PassageAt >= 0f && (now < s.PassageAt || s.Passage(now) >= 0f);
            if (plays)
            {
                PassagePictures(p);
                Show(p, s, safe);
            }
            else if ((s.Game.Filled > 0 || s.Game.Guesses.Count > 0) && s.Game.Stage + 1 < s.Game.StageCount)
            {
                if (p is IPictureWarmer warmer && warmer.WarmsPictures)
                {
                    s_warmed = p;
                    warmer.Warm(s_warm);
                }
                else
                {
                    PassagePictures(p);
                }
            }
        }

        /// <summary>The painter the pictures are warmed on, and the asking itself, made once and not every frame.</summary>
        private static IPainter? s_warmed;

        private static readonly Action s_warm = () => PassagePictures(s_warmed!);

        private static void PassagePictures(IPainter p)
        {
            p.HasSprite(PassageBody);
            p.HasSprite(PassageSign);
            p.HasSprite(PassageSheet);
            p.HasSprite(SprigGardenScreen.DigSheet);
            p.HasSprite(PassageChest);
        }

        // ---- What the page asks ---------------------------------------------------------------------------------------------------

        /// <summary>Sets the passage's surface and stream for this frame; how far down the page shows over the nectar (screen pixels; all of it while no nectar stands).</summary>
        private static float Flow(IPainter p, BloomNectarSession s, Box safe, float t)
        {
            PassageShow show = Show(p, s, safe);
            bool floods = Way.Floods(t);
            if (floods)
            {
                show.Surface.Set(show.Scene, t);
            }

            show.Stream.Set(show.Scene, t, floods ? show.Surface : null, Way.Jar(show.Scene, t).Y);
            return floods ? Math.Min(p.Height, (show.Surface.PageShowsTo + 4f) * show.Unit) : p.Height;
        }

        /// <summary>A place of the grid as the next recipe's hop in behind the falling surface: its scale; 1 when no passage plays, and in the recipe left.</summary>
        private static float PlaceScale(BloomNectarSession s, float now, int column, Box cell)
        {
            float t = s.Passage(now);
            return t < 0f || s.PassageFrom == s.Game.Stage || s_show is not PassageShow show ? 1f : Way.Place(show.Scene, t, column, cell.Bottom / show.Unit);
        }

        /// <summary>The same for ingredient <paramref name="i"/> on the tray, across and down about its foot.</summary>
        private static (float X, float Y) TileScale(BloomNectarSession s, float now, int i)
        {
            float t = s.Passage(now);
            return t < 0f || s.PassageFrom == s.Game.Stage || s_show is not PassageShow show ? (1f, 1f) : Way.Tile(show.Scene, t, i);
        }

        /// <summary>
        /// Pushes the jar's pose in the passage, its turn and squash about its foot (ended by two <see cref="IPainter.PopTransform"/>), and
        /// lays its shade under it as it hops; <paramref name="lift"/> is how far it is off the frame (screen pixels). False, and nothing
        /// pushed, when no passage plays.
        /// </summary>
        private static bool PushJar(IPainter p, BloomNectarSession s, float now, Box jar, out float lift)
        {
            float t = s.Passage(now);
            lift = 0f;
            if (t < 0f || s_show is not PassageShow show)
            {
                return false;
            }

            (float off, float wide, float tall, float turn) = Way.Jar(show.Scene, t);
            LayDig(p, DigCells.Shade, Way.JarShade(show.Scene, off), show.Unit);
            lift = off * show.Unit;
            p.PushRotate(turn, jar.CenterX, jar.Bottom - lift);
            p.PushSquash(wide, tall, jar.CenterX, jar.Bottom - lift);
            return true;
        }

        /// <summary>How much of the jar's soft glow shows: all of it when no passage plays.</summary>
        private static float JarGlow(BloomNectarSession s, float now) => s.Passage(now) is float t && t >= 0f ? Way.JarGlow(t) : 1f;

        /// <summary>
        /// What the bar shows in the passage: the checkpoint is reached as the last won reward lands in it, wherever the fill's own run is
        /// (it starts when the page is first drawn), with its pop and its check, the one before keeping its own until then; the plaque
        /// turns over to the next stage and the window scrolls on right after, though the game goes on to that recipe only under the nectar.
        /// </summary>
        private static ProgressBarState PassageBar(BloomNectarSession s, float now, int stage, float filled)
        {
            float since = s.SinceLanded(now);
            bool landed = since >= 0f, left = stage == s.PassageFrom;
            (float turn, bool turned) = Way.StageTurn(since);
            return new ProgressBarState
            {
                Track = s.Checkpoints.Track,
                Label = ProgressLabel.Plaque,
                Text = SlingshotPhysicsScreen.StageText(turned ? s.PassageFrom + 1 : s.PassageFrom, s.Checkpoints.Count),
                TextScaleY = turn,
                Progress = !left ? filled : landed ? Math.Max(filled, stage + 1f) : Math.Min(filled, stage + 0.999f),
                Offset = landed ? s.Checkpoints.Offset(s.PassageFrom + 1, now - s.BarOnAt) : s.Checkpoints.Offset(s.PassageFrom, now - s.StageAt),
                SinceReached = landed ? since : -1f,
                CheckScale = landed ? Way.Check(since) : 1f,
            };
        }

        // ---- The passage over the page ----------------------------------------------------------------------------------------------

        /// <summary>The passage over the page at <paramref name="t"/> of its own time (<see cref="Flow"/> has set its surface and stream).</summary>
        private static void Passage(IPainter p, BloomNectarSession s, Box safe, float t, float now)
        {
            PassageShow show = Show(p, s, safe);
            NectarPassageScene scene = show.Scene;
            NectarSurface? surface = Way.Floods(t) ? show.Surface : null;
            float u = show.Unit;
            p.Mark("ui.minigame.nectar.passage");
            if (surface != null)
            {
                Flood(p, show, surface, t);
            }
            else
            {
                Stream(p, show);
                Lay(p, Cells.Brim, Way.Brim(scene, t), u);
            }

            for (int i = 0; i < scene.Drops.Length; i++)
            {
                Lay(p, DropCells[scene.Drops[i].Kind], Way.Drop(scene, surface, i, t), u);
            }

            Answer(p, show, s, t, now);
            int won = show.Won.Count;
            for (int i = 0; i < won; i++)
            {
                WonReward(p, show, i, t);
            }

            for (int i = 0; i < won; i++)
            {
                LayDig(p, DigCells.Light, Way.Flash(scene, t, i, won), u);
            }

            for (int i = 0; i < Way.LandingStars; i++)
            {
                LayDig(p, DigCells.Glint, Way.LandingStar(scene, t, won, i), u);
            }

            for (int i = 0; i < Way.BoardStars; i++)
            {
                LayDig(p, DigCells.Glint, Way.BoardStar(show.Panel, t, i), u);
            }
        }

        /// <summary>Everything of the flood, from its surface's back edge down.</summary>
        private static void Flood(IPainter p, PassageShow show, NectarSurface surface, float t)
        {
            NectarPassageScene scene = show.Scene;
            float u = show.Unit;
            if (surface.Level < scene.Height + 80f || t < Way.RiseAt + 0.1f)
            {
                // Its top, seen from a little above, and the whirl in it as it runs out.
                Across(p, show, Cells.Band, surface.Back, 0f, surface.Front, 3f, t * 80f);
                NectarPose whirl = Way.Whirl(scene, surface, t);
                if (whirl.Shows)
                {
                    Box cell = Cells.Whirl.Source;
                    p.PushAlpha(whirl.Alpha);
                    p.PushSquash(whirl.ScaleX, whirl.ScaleY, whirl.X * u, whirl.Y * u);
                    p.PushRotate(whirl.Turn, whirl.X * u, whirl.Y * u);
                    p.SpritePart(PassageSheet, cell, Box.FromCenter(whirl.X * u, whirl.Y * u, cell.Width * Cells.Whirl.Scale * u, cell.Height * Cells.Whirl.Scale * u));
                    p.PopTransform();
                    p.PopTransform();
                    p.PopAlpha();
                }
            }

            for (int i = 0; i < Way.Rings; i++)
            {
                Lay(p, Cells.Ring, Way.Ring(scene, surface, t, i), u);
            }

            Lay(p, Cells.Mound, Way.Swell(scene, surface, t), u);
            Crowns(p, scene, surface, t, u, near: false);
            Stream(p, show);
            Lay(p, Cells.Brim, Way.Brim(scene, t), u);
            Crowns(p, scene, surface, t, u, near: true);
            if (surface.Highest > scene.Height + 2f)
            {
                return;
            }

            (float wide, float tall, float sway) = Way.Body(scene, t);
            if (p.HasSprite(PassageBody))
            {
                Across(p, show, BodyCell, surface.Front, 0f, surface.Front, Cells.BodyHeight * Cells.BodyScale * tall, sway, 1f, wide, PassageBody, Cells.BodyWidth, Cells.BodyHeight, repeats: false);
            }
            else
            {
                p.FillRect(new Box(0f, surface.Level * u, p.Width, p.Height), C.NectarFlood);
            }

            (float slide, float shine) = Way.Net(t);
            Across(p, show, Cells.Caustic, surface.Front, 8f, surface.Front, 300f, slide, shine);
            for (int i = 0; i < Way.Rays; i++)
            {
                Lay(p, Cells.Ray, Way.Ray(scene, surface, t, i), u);
            }

            for (int i = 0; i < Way.Plumes; i++)
            {
                Lay(p, Cells.Plume, Way.Plume(scene, surface, t, i), u);
            }

            for (int i = 0; i < Way.FarFruit; i++)
            {
                Lay(p, Cells.Far[(int)Way.DeepKind(scene, i)], Way.DeepFruit(scene, surface, t, i), u);
            }

            Bubbles(p, scene, surface, t, u, near: false);
            for (int i = 0; i < Way.Glints; i++)
            {
                LayDig(p, DigCells.Glint, Way.Glint(scene, surface, t, i), u);
            }

            for (int i = 0; i < scene.Row.Length; i++)
            {
                LayFruit(p, scene.Row[i].Kind, Way.RowFruit(scene, surface, t, i), u);
            }

            for (int i = 0; i < Way.MoreFruit; i++)
            {
                LayFruit(p, Way.OtherKind(scene, i), Way.OtherFruit(scene, surface, t, i), u);
            }

            Across(p, show, Cells.Edge, surface.Front, -21f, surface.Front, 51f, t * 50f);
            (float drift, float high, float foam) = Way.Foam(t);
            Across(p, show, Cells.Foam, surface.Front, -76f * high, surface.Front, 70f * high, drift, foam);
            Sign(p, show, surface, t);
            Bubbles(p, scene, surface, t, u, near: true);
        }

        private static void Crowns(IPainter p, NectarPassageScene scene, NectarSurface surface, float t, float u, bool near)
        {
            for (int i = 0; i < Way.Crowns; i++)
            {
                Lay(p, Cells.Splash, Way.Crown(scene, surface, t, i, near), u);
            }
        }

        private static void Bubbles(IPainter p, NectarPassageScene scene, NectarSurface surface, float t, float u, bool near)
        {
            for (int i = 0; i < scene.Bubbles; i++)
            {
                Lay(p, Cells.Bubble, Way.Bubble(scene, surface, t, i, near), u);
            }
        }

        /// <summary>The nectar over the jar's lip and down to the surface: the stream, its ends' drops, the sheet it runs out from under.</summary>
        private static void Stream(IPainter p, PassageShow show)
        {
            NectarStream stream = show.Stream;
            float u = show.Unit;
            if (stream.Count > 1)
            {
                p.Mark("ui.minigame.nectar.passage.stream");
                NectarMesh mesh = show.Mesh;
                mesh.Down(Cells.Stream, Cells.Width, Cells.Height, stream, Cells.StreamClear, u);
                p.Triangles(MeshTexture.Sprite(PassageSheet), mesh.Positions, mesh.Uvs, mesh.Indices, 0, mesh.Quads * 4, 0, mesh.Quads * 6, 1f, mesh.Alphas);
            }

            Lay(p, Cells.Drop2, stream.End, u);
            Lay(p, Cells.Bead, stream.Bead, u);
            Lay(p, Cells.Drape, stream.Drape, u);
            Lay(p, Cells.Bead, stream.Last, u);
        }

        /// <summary>
        /// The floating sign: its ribbon's tails, the next recipe's own fruit about its ring, the cream round, "Next reward" and the rewards
        /// with their counts (a chest for a stage that gives one), and the ribbon with the recipe's number.
        /// </summary>
        private static void Sign(IPainter p, PassageShow show, NectarSurface surface, float t)
        {
            NectarPassageScene scene = show.Scene;
            NectarSign sign = Way.Sign(scene, surface, t);
            if (!sign.Shows)
            {
                return;
            }

            float u = show.Unit;
            p.Mark("ui.minigame.nectar.passage.sign");
            Lay(p, Cells.TailLeft, Way.Tail(sign, t, right: false), u);
            Lay(p, Cells.TailRight, Way.Tail(sign, t, right: true), u);
            for (int i = Way.BunchBefore; i < Way.Bunch; i++)
            {
                LayFruit(p, Way.BunchKind(scene, i), Way.BunchFruit(sign, t, i), u);
            }

            Lay(p, Cells.Medal, sign.Part(0f, 0f), u);
            for (int i = 0; i < Way.BunchBefore; i++)
            {
                LayDig(p, DigCells.Shade, Way.BunchShade(sign, i), u);
                LayFruit(p, Way.BunchKind(scene, i), Way.BunchFruit(sign, t, i), u);
            }

            Lay(p, Way.FoamPiece, Way.SignFoam(scene, surface, sign, t, right: false), u);
            Lay(p, Way.FoamPiece, Way.SignFoam(scene, surface, sign, t, right: true), u);
            LayWords(p, show.Words, NavigationSkin.Balance, CreamLetters, Way.WordsLetters, sign.Part(0f, Way.WordsY), u, Way.WordsWidest);
            LayDig(p, DigCells.Light, Way.RewardsLight(sign, t), u);
            int count = show.Places.Length;
            for (int i = 0; i < count; i++)
            {
                bool chest = show.NextCounts[i].Length == 0;
                (NectarPose picture, NectarPose shade, NectarPose words) = Way.Reward(sign, t, i, show.Places[i], chest);
                LayDig(p, DigCells.Shade, shade, u);
                float side = show.Places[i].Side * (chest ? Way.ChestOver : 1f);
                Begin(p, picture, u, 1f / side);
                RewardPicture(p, show.Next[i], Box.FromCenter(picture.X * u, picture.Y * u, side * u, side * u), onSign: true);
                End(p, picture);
                if (!chest)
                {
                    LayWords(p, show.NextCounts[i], OfferLook.CountType, CountLetters, Way.RewardLetters(count), words, u, Way.RewardWidest(count, show.Places[i].Side));
                }
            }

            Lay(p, Cells.Ribbon, Way.Ribbon(sign, t), u);
            LayWords(p, show.Number, NavigationSkin.Balance, RibbonLetters, Way.TitleLetters, sign.Part(0f, Way.TitleY), u, Way.TitleWidest);
        }

        /// <summary>A reward's picture in <paramref name="box"/>: the game's icons, a chest on the sign the owner's closed one.</summary>
        private static void RewardPicture(IPainter p, SlingshotStage reward, Box box, bool onSign)
        {
            if (onSign && reward.Reward == SlingshotRewardKind.Chest && p.SpriteSize(PassageChest) is (int Width, int Height) size)
            {
                Box part = new Box(PassageChestPart.Left * size.Width, PassageChestPart.Top * size.Height, PassageChestPart.Right * size.Width, PassageChestPart.Bottom * size.Height);
                float k = Math.Min(box.Width / part.Width, box.Height / part.Height);
                p.SpritePart(PassageChest, part, Box.FromCenter(box.CenterX, box.CenterY, part.Width * k, part.Height * k));
                return;
            }

            SlingshotScreen.RewardIcon(p, reward, box);
        }

        /// <summary>Won reward <paramref name="i"/>, out of the jar's neck and into the recipe's checkpoint, its count over its foot.</summary>
        private static void WonReward(IPainter p, PassageShow show, int i, float t)
        {
            NectarPassageScene scene = show.Scene;
            int count = show.Won.Count;
            NectarPose at = Way.Won(scene, t, i, count);
            if (!at.Shows)
            {
                return;
            }

            float u = show.Unit;
            p.Mark("ui.minigame.nectar.passage.reward");
            for (int k = 0; k < Way.WonStars(count); k++)
            {
                LayDig(p, DigCells.Glint, Way.WonStar(scene, t, i, count, k), u);
            }

            LayDig(p, DigCells.Light, Way.WonLight(scene, t, i, count), u);
            p.PushClip(new Box(0f, 0f, p.Width, Way.WonCut(scene, t, i) * u));
            Begin(p, at, u);
            RewardPicture(p, show.Won[i], Box.FromCenter(at.X * u, at.Y * u, Way.WonSize * u, Way.WonSize * u), onSign: false);
            float words = Way.WonCountAlpha(t, i);
            if (words > 0f && show.WonCounts[i].Length > 0)
            {
                p.Mark("font.shop");
                p.PushAlpha(words);
                p.Text(show.WonCounts[i], at.X * u, (at.Y + Way.WonCountY) * u, OfferLook.CountType, CountLetters.FillTop, Way.WonSize * 1.5f * u, Way.WonCount / OfferLook.CountType.Size, CountLetters);
                p.PopAlpha();
            }

            End(p, at);
            p.PopClip();
        }

        /// <summary>The next checkpoint answers as the sign goes under: a soft light behind it, its picture a little larger over it, a few glints.</summary>
        private static void Answer(IPainter p, PassageShow show, BloomNectarSession s, float t, float now)
        {
            int next = show.From + 1;
            if (t <= Way.DrainAt || s.Game.Stage != next)
            {
                return;
            }

            ProgressBarState state = BarState(s, now);
            ProgressBarParts bar = show.Bar;
            bool final = next >= s.Checkpoints.Steps;
            float u = show.Unit, x = final ? bar.Final.CenterX : bar.X(s.Checkpoints.At(next, state.Offset)), y = bar.Bar.CenterY;
            NectarPose light = Way.AnswerLight(t, x / u, y / u);
            if (!light.Shows)
            {
                return;
            }

            LayDig(p, DigCells.Light, light, u);
            float side = (final ? bar.Final.Height : bar.Checkpoint) * ProgressBarLook.Scale(next, state.Reached, state.SinceReached, p.Now), k = Way.AnswerScale(t, final);
            p.PushTransform(0f, 0f, k, x, y);
            SlingshotPhysicsScreen.Checkpoint(p, s.Checkpoints.All[next], Box.FromCenter(x, y, side, side), reached: false);
            p.PopTransform();
            for (int i = 0; i < Way.AnswerStars; i++)
            {
                LayDig(p, DigCells.Glint, Way.AnswerStar(t, x / u, y / u, i), u);
            }
        }

        // ---- Laying a picture at its pose -----------------------------------------------------------------------------------------------

        /// <summary>A repeating cell of the sheet laid across the page between two edges of the surface.</summary>
        private static void Across(IPainter p, PassageShow show, NectarCell cell, float[] top, float over, float[] bottom, float under, float slide, float alpha = 1f) =>
            Across(p, show, cell, top, over, bottom, under, slide, alpha, 1f, PassageSheet, Cells.Width, Cells.Height, repeats: true);

        private static void Across(IPainter p, PassageShow show, NectarCell cell, float[] top, float over, float[] bottom, float under, float slide, float alpha, float stretch, string picture, float width, float height, bool repeats)
        {
            if (alpha <= 0.004f)
            {
                return;
            }

            NectarMesh mesh = show.Mesh;
            mesh.Across(cell, width, height, show.Surface.X, top, over, bottom, under, slide, stretch, repeats, show.Unit);
            p.Triangles(MeshTexture.Sprite(picture), mesh.Positions, mesh.Uvs, mesh.Indices, 0, mesh.Quads * 4, 0, mesh.Quads * 6, alpha);
        }

        /// <summary>A cell of the passage's pictures, its anchor at the pose's place.</summary>
        private static void Lay(IPainter p, in NectarCell cell, NectarPose at, float u)
        {
            if (!at.Shows)
            {
                return;
            }

            float kx = Math.Abs(at.ScaleX) * cell.Scale * u, ky = at.ScaleY * cell.Scale * u, x = at.X * u, y = at.Y * u;
            Box s = cell.Source, box = new Box(x - (cell.AnchorX * kx), y - (cell.AnchorY * ky), x + ((s.Width - cell.AnchorX) * kx), y + ((s.Height - cell.AnchorY) * ky));
            Turn(p, at, x, y);
            if (at.ScaleX < 0f)
            {
                p.PushSquash(-1f, 1f, x, y);
            }

            p.SpritePart(cell.Sign ? PassageSign : PassageSheet, s, box);
            if (at.ScaleX < 0f)
            {
                p.PopTransform();
            }

            Unturn(p, at);
        }

        /// <summary>An ingredient's picture, its middle at the pose's place, the pose's scale its side (reference units).</summary>
        private static void LayFruit(IPainter p, NectarIngredient kind, NectarPose at, float u)
        {
            if (!at.Shows)
            {
                return;
            }

            float x = at.X * u, y = at.Y * u;
            Turn(p, at, x, y);
            Ingredient(p, Box.FromCenter(x, y, at.ScaleX * u, at.ScaleY * u), kind);
            Unturn(p, at);
        }

        /// <summary>A cell of the garden's digging sheet (a glint, a shade, a light), its middle at the pose's place.</summary>
        private static void LayDig(IPainter p, Box cell, NectarPose at, float u)
        {
            if (!at.Shows)
            {
                return;
            }

            float x = at.X * u, y = at.Y * u;
            Turn(p, at, x, y);
            p.SpritePart(SprigGardenScreen.DigSheet, cell, Box.FromCenter(x, y, cell.Width * at.ScaleX * u, cell.Height * at.ScaleY * u));
            Unturn(p, at);
        }

        /// <summary>Words of <paramref name="size"/> units' letters, their middle at the pose's place, shrunk to <paramref name="widest"/> units where they are longer: one size of them under the pose's scale.</summary>
        private static void LayWords(IPainter p, string words, TypeStyle type, TextLook look, float size, NectarPose at, float u, float widest)
        {
            if (!at.Shows)
            {
                return;
            }

            p.Mark("font.shop");
            Begin(p, at, u);
            p.Text(words, at.X * u, at.Y * u, type, look.FillTop, widest * u, size / type.Size, look);
            End(p, at);
        }

        /// <summary>The pose's alpha, turn and scale (times <paramref name="k"/>) about its place on the painter, until <see cref="End(IPainter, NectarPose)"/>.</summary>
        private static void Begin(IPainter p, NectarPose at, float u, float k = 1f)
        {
            Turn(p, at, at.X * u, at.Y * u);
            p.PushSquash(at.ScaleX * k, at.ScaleY * k, at.X * u, at.Y * u);
        }

        private static void End(IPainter p, NectarPose at)
        {
            p.PopTransform();
            Unturn(p, at);
        }

        private static void Turn(IPainter p, NectarPose at, float x, float y)
        {
            if (at.Alpha < 1f)
            {
                p.PushAlpha(at.Alpha);
            }

            if (at.Turn != 0f)
            {
                p.PushRotate(at.Turn, x, y);
            }
        }

        private static void Unturn(IPainter p, NectarPose at)
        {
            if (at.Turn != 0f)
            {
                p.PopTransform();
            }

            if (at.Alpha < 1f)
            {
                p.PopAlpha();
            }
        }
    }
}
