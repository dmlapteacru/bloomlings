using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using Cells = Bloomlings.Client.UI.Design.BloomNectarPassageSheet;
using DigCells = Bloomlings.Client.UI.Design.SprigGardenDigSheet;
using Moments = Bloomlings.Client.UI.Design.NectarMoments;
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
        /// The rewards recipe <paramref name="stage"/> gives (<see cref="SlingshotStage.All"/>, one to <see cref="RewardRow.Most"/>; the owner's word
        /// of 2026-12-23: they, how many a stage gives and how many stages there are can be changed freely): what springs out of the jar once
        /// it is guessed, and what the sign before it shows. The passage takes every reward from here.
        /// </summary>
        public IReadOnlyList<SlingshotStage> RewardsOf(int stage) => Checkpoints.Next(stage).Reward.All;

        /// <summary>The moments of the passage on (or the last one), by how many rewards its recipe won and the next stage gives.</summary>
        public Moments Moments { get; private set; } = new Moments(1, 1);

        /// <summary>The seconds since the passage on began at <paramref name="now"/>, or −1 when none plays.</summary>
        public float Passage(float now)
        {
            float t = now - PassageAt;
            return PassageAt < 0f || t < 0f || t >= Moments.Ends ? -1f : t;
        }

        /// <summary>The seconds since the last won reward landed in its checkpoint (below 0 before it has).</summary>
        public float SinceLanded(float now) => now - PassageAt - Moments.Landed;

        /// <summary>When the bar goes on to the next recipe's window: so that it scrolls as its plaque turns over, while the sign stands.</summary>
        public float BarOnAt => PassageAt + Moments.StageTurn - SlingshotPhysicsCheckpoints.ScrollDelay;

        /// <summary>Begins the passage once a recipe with another after it is guessed, and brings the next recipe on once the nectar covers the board (the page's clock).</summary>
        public void Pass(float now)
        {
            if (Game.Solved && SolvedAt >= 0f && Game.Stage + 1 < Game.StageCount && PassageFrom != Game.Stage)
            {
                PassageAt = SolvedAt;
                PassageFrom = Game.Stage;
                Moments = new Moments(RewardsOf(PassageFrom).Count, RewardsOf(PassageFrom + 1).Count);
                _passageCue = 0;
            }

            if (PassageAt >= 0f && PassageFrom == Game.Stage && now - PassageAt >= Moments.Covered)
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
        /// The passage's sounds as the page's clock comes to them, each once: the last won reward landing on the bar, the jar throwing its
        /// nectar out, the sign breaking the surface, the clean board. One long past (the page was closed) stays silent.
        /// </summary>
        public void PassageSounds(float now, Action<SoundCue> play)
        {
            const float early = 0.04f, late = 0.25f;
            for (float t = now + early - PassageAt; PassageAt >= 0f && _passageCue < 4; _passageCue++)
            {
                (float at, SoundCue cue) = _passageCue switch
                {
                    0 => (Moments.Landed, SoundCue.Key),
                    1 => (Moments.Spill, SoundCue.Booster),
                    2 => (Moments.SignUp, SoundCue.Tap),
                    _ => (Moments.Empty - 0.1f, SoundCue.Clear),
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

        private static readonly NectarCell BodyCell = new NectarCell(new Box(0f, 0f, Cells.BodyWidth, Cells.BodyHeight), 0f, 0f, Cells.BodyScale);

        /// <summary>A solved place seen through the nectar: its colour, so that it fades into it and not through grey.</summary>
        private static readonly ColorSet s_sunk = new ColorSet("nectar.sunk", C.NectarFlood.Lighten(0.25f), C.NectarFlood.Lighten(0.45f), C.NectarFlood.Lighten(0.08f), C.NectarFlood.Darken(0.08f));

        private static readonly NectarCell[] DropCells = { Cells.Drop0, Cells.Drop1, Cells.Drop2 };

        /// <summary>The sign's lettering: the recipe's number on the berry ribbon, "Next reward" (or rewards) on the cream, and the rewards' counts, as the game's titles and counts, a little heavier.</summary>
        private static readonly TextLook RibbonLetters = NavigationSkin.TitleLetters with { Outline = C.NectarSignInk, OutlineEm = 0.085f, ExtrudeEm = 0.07f };

        private static readonly TextLook CreamLetters = new TextLook(C.NectarSignWords, C.NectarSignWords, C.NectarSignWords, 0f, 0f, 0f);

        private static readonly TextLook CountLetters = NavigationSkin.TitleLetters with { OutlineEm = 0.095f, ExtrudeEm = 0.06f };

        /// <summary>Mix while the page is not clear yet: drawn as it will be, taking no tap.</summary>
        private static readonly Action MixWaits = () => { };

        private static PassageShow? s_show;

        /// <summary>What one passage shows, worked out once: its places and its words; and the surface, the thrown sheet and the mesh, set every frame.</summary>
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
                Tiles = new Box[secret.Length];
                var row = new (NectarIngredient Kind, float X, float Y, float Size)[secret.Length];
                for (int i = 0; i < row.Length; i++)
                {
                    Box cell = BloomNectarLook.Cell(a, i, at);
                    Tiles[i] = cell;
                    row[i] = (secret[i], cell.CenterX / u, cell.CenterY / u, BloomNectarLook.Icon(cell, PlaceIcon).Height / u);
                }

                Scene = new NectarPassageScene(s.Moments, p.Width / u, p.Height / u, Units(b.Jar, u), Units(a.Timer, u), a.Bar.CenterY / u, Bar.X(s.Checkpoints.Track.At(from, s.Checkpoints.First(from))) / u,
                    b.TrayTiles[1].Bottom / u, row, done.Kinds, next.Kinds);
                Panel = Units(b.Panel, u);
                Won = s.RewardsOf(from);
                Next = s.RewardsOf(from + 1);
                WonCounts = Counts(Won);
                NextCounts = Counts(Next);
                Number = PlaytestText.F("minigame.nectar.recipe", from + 2);
                Words = PlaytestText.T(Next.Count > 1 ? "minigame.passage.next_rewards" : "minigame.next_reward");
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

            /// <summary>The solved row's places on the screen.</summary>
            public Box[] Tiles { get; }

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

            /// <summary>"Recipe 2" and "Next reward", "Next rewards" for more than one.</summary>
            public string Number { get; }

            public string Words { get; }

            public NectarSurface Surface { get; }

            public NectarThrow Throw { get; } = new NectarThrow();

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
                        RewardPicture(p, reward, Box.FromCenter(0f, 0f, show.Bar.Checkpoint, show.Bar.Checkpoint));
                    }

                    for (int i = 0; i < show.Next.Count; i++)
                    {
                        RewardPicture(p, show.Next[i], Box.FromCenter(0f, 0f, show.Places[i].Side * show.Unit, show.Places[i].Side * show.Unit));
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
            p.HasSprite(PainterBase.DecorPrefix + OwnerPictures.CheckRound);
        }

        // ---- What the page asks ---------------------------------------------------------------------------------------------------

        /// <summary>Sets the passage's surface and thrown sheet for this frame; how far down the page shows over the nectar (screen pixels; all of it while no nectar stands).</summary>
        private static float Flow(IPainter p, BloomNectarSession s, Box safe, float t)
        {
            PassageShow show = Show(p, s, safe);
            bool floods = Way.Floods(show.Scene, t);
            if (floods)
            {
                show.Surface.Set(show.Scene, t);
            }

            show.Throw.Set(show.Scene, t, floods ? show.Surface : null);
            return floods ? Math.Min(p.Height, (show.Surface.PageShowsTo + 4f) * show.Unit) : p.Height;
        }

        /// <summary>A place of the grid as the next recipe's hop in behind the falling surface: its scale; 1 when no passage plays, and in the recipe left.</summary>
        private static float PlaceScale(BloomNectarSession s, float now, int column, Box cell)
        {
            float t = s.Passage(now);
            return t < 0f || s.PassageFrom == s.Game.Stage || s_show is not PassageShow show ? 1f : Way.Place(show.Scene, t, column, cell.Bottom / show.Unit);
        }

        /// <summary>The same for ingredient <paramref name="i"/> on the tray.</summary>
        private static float TileScale(BloomNectarSession s, float now, int i)
        {
            float t = s.Passage(now);
            return t < 0f || s.PassageFrom == s.Game.Stage || s_show is not PassageShow show ? 1f : Way.Tile(show.Scene, t, i);
        }

        /// <summary>
        /// The jar in the passage (its box at rest <paramref name="rest"/>): its shade under it while it is off the frame, the owner's full
        /// jar, or in its place the same jar empty with its nectar in it, that lies level as the jar tips and runs out of it.
        /// </summary>
        private static void PassageJar(IPainter p, PassageShow show, Box rest, float t)
        {
            NectarPassageScene scene = show.Scene;
            NectarJar jar = Way.Jar(scene, t);
            float u = show.Unit, x = jar.X * u, y = jar.Y * u, k = scene.JarHeight / 200f;
            LayDig(p, DigCells.Shade, Way.JarShade(scene, t), u);
            bool layered = jar.Whole < 1f && p.HasSprite(PassageSheet);
            if (layered)
            {
                NectarMesh mesh = show.Mesh;
                Lay(p, Cells.JarGlass, new NectarPose(jar.X, jar.Y, k * jar.ScaleX, k * jar.ScaleY, jar.Turn), u);
                mesh.Filled(Cells.JarWine, Cells.Width, Cells.Height, jar, scene.JarHeight, u);
                p.Triangles(MeshTexture.Sprite(PassageSheet), mesh.Positions, mesh.Uvs, mesh.Indices, 0, mesh.Quads * 4, 0, mesh.Quads * 6, 1f);
                Lay(p, Cells.JarTop, Way.JarTop(scene, jar), u);
            }

            if (!layered || jar.Whole > 0.004f)
            {
                p.PushAlpha(layered ? jar.Whole : 1f);
                p.PushRotate(jar.Turn, x, y);
                p.PushSquash(jar.ScaleX, jar.ScaleY, x, y);
                JarPicture(p, rest.Offset(x - rest.CenterX, y - (rest.Bottom - (Way.JarMiddle * rest.Height))));
                p.PopTransform();
                p.PopTransform();
                p.PopAlpha();
            }
        }

        /// <summary>How much of the jar's soft glow shows: all of it when no passage plays.</summary>
        private static float JarGlow(BloomNectarSession s, float now) => s.Passage(now) is float t && t >= 0f && s_show is PassageShow show ? Way.JarGlow(show.Scene, t) : 1f;

        /// <summary>The bar's checkpoint the won rewards fly to: it gives as each of them lands on it, one less to come, and its count shrinks away as its check comes.</summary>
        private static void WonSpot(IPainter p, BloomNectarSession s, SlingshotCheckpoint checkpoint, Box box, float now)
        {
            float t = s.Passage(now), squash = s_show is PassageShow show ? Way.SpotSquash(show.Scene, t) : 0f;
            p.PushSquash(1f + (0.7f * squash), 1f - squash, box.CenterX, box.Bottom);
            SlingshotPhysicsScreen.Checkpoint(p, checkpoint, box, s.SinceLanded(now) >= 0f, s.Chest, s.Moments.LandedBy(t), Way.SpotCount(s.SinceLanded(now)));
            p.PopTransform();
        }

        /// <summary>
        /// What the bar shows in the passage: the checkpoint is reached as the last won reward lands in it, wherever the fill's own run is
        /// (it starts when the page is first drawn), with its pop and its check, the one before keeping its own until then; the plaque
        /// turns over to the next stage and the window scrolls on while the sign stands, whenever the game went on to that recipe.
        /// </summary>
        private static ProgressBarState PassageBar(BloomNectarSession s, float now, int stage, float filled)
        {
            float since = s.SinceLanded(now);
            bool landed = since >= 0f;
            (float turn, bool turned) = Way.StageTurn(s.Passage(now) - s.Moments.StageTurn);
            return new ProgressBarState
            {
                Track = s.Checkpoints.Track,
                Label = ProgressLabel.Plaque,
                Text = SlingshotPhysicsScreen.StageText(turned ? s.PassageFrom + 1 : s.PassageFrom, s.Checkpoints.Count),
                TextScaleY = turn,
                Progress = landed ? Math.Max(filled, s.PassageFrom + 1f) : Math.Min(filled, stage + 0.999f),
                Offset = landed ? s.Checkpoints.Offset(s.PassageFrom + 1, now - s.BarOnAt) : s.Checkpoints.Offset(s.PassageFrom, now - s.StageAt),
                SinceReached = landed ? since : -1f,
                CheckScale = landed ? Way.Check(since) : 1f,
            };
        }

        // ---- The passage over the page ----------------------------------------------------------------------------------------------

        /// <summary>The passage over the page at <paramref name="t"/> of its own time (<see cref="Flow"/> has set its surface and thrown sheet).</summary>
        private static void Passage(IPainter p, BloomNectarSession s, Box safe, float t, float now)
        {
            PassageShow show = Show(p, s, safe);
            NectarPassageScene scene = show.Scene;
            NectarSurface? surface = Way.Floods(scene, t) ? show.Surface : null;
            float u = show.Unit;
            p.Mark("ui.minigame.nectar.passage");
            if (surface != null)
            {
                Flood(p, show, surface, t);
            }
            else
            {
                Throw(p, show);
            }

            for (int i = 0; i < scene.Flung.Length; i++)
            {
                Lay(p, DropCells[scene.Flung[i].Kind], Way.Flung(scene, surface, i, t), u);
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
                LayDig(p, DigCells.Light, Way.Flash(scene, t, i), u);
            }

            for (int i = 0; i < Way.LandingStars; i++)
            {
                LayDig(p, DigCells.Glint, Way.LandingStar(scene, t, i), u);
            }

            for (int i = 0; i < Way.BoardStars; i++)
            {
                LayDig(p, DigCells.Glint, Way.BoardStar(scene, show.Panel, t, i), u);
            }
        }

        /// <summary>Everything of the flood, from its surface's back edge down.</summary>
        private static void Flood(IPainter p, PassageShow show, NectarSurface surface, float t)
        {
            NectarPassageScene scene = show.Scene;
            float u = show.Unit;
            if (surface.Level < scene.Height + 80f || t < scene.At.Rise + 0.1f)
            {
                // Its top, seen from a little above, and the light turning on it as it runs out.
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

            Throw(p, show);
            Lay(p, Cells.Splash, Way.Crown(scene, surface, t), u);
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

            (float slide, float shine) = Way.Net(scene, t);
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
                RowPiece(p, show, surface, t, i);
            }

            Across(p, show, Cells.Edge, surface.Front, -21f, surface.Front, 51f, t * 50f);
            (float drift, float high, float foam) = Way.Foam(scene, t);
            Across(p, show, Cells.Foam, surface.Front, -76f * high, surface.Front, 70f * high, drift, foam);
            Sign(p, show, surface, t);
            Bubbles(p, scene, surface, t, u, near: true);
        }

        /// <summary>
        /// Ingredient <paramref name="i"/> of the solved row in the nectar: on its place while the surface climbs over it (what is still out of
        /// the nectar the page shows, green), then floating, the place, pink through the nectar, fading away under it.
        /// </summary>
        private static void RowPiece(IPainter p, PassageShow show, NectarSurface surface, float t, int i)
        {
            NectarPassageScene scene = show.Scene;
            NectarRowPiece piece = scene.Row[i];
            NectarPose at = Way.RowFruit(scene, surface, t, i);
            if (!at.Shows)
            {
                return;
            }

            bool stands = t < piece.LiftAt;
            float tile = Way.RowTile(scene, t, i);
            if (stands)
            {
                p.PushClip(new Box(0f, surface.At(piece.X) * show.Unit, p.Width, p.Height));
            }

            if (tile > 0f)
            {
                p.PushAlpha(tile);
                PlaceFace(p, show.Tiles[i], s_sunk);
                p.PopAlpha();
            }

            LayFruit(p, piece.Kind, at, show.Unit);
            if (stands)
            {
                p.PopClip();
            }
        }

        private static void Bubbles(IPainter p, NectarPassageScene scene, NectarSurface surface, float t, float u, bool near)
        {
            for (int i = 0; i < scene.Bubbles; i++)
            {
                Lay(p, Cells.Bubble, Way.Bubble(scene, surface, t, i, near), u);
            }
        }

        /// <summary>The nectar the tipped jar throws out, in the air.</summary>
        private static void Throw(IPainter p, PassageShow show)
        {
            if (!show.Throw.Shows)
            {
                return;
            }

            p.Mark("ui.minigame.nectar.passage.pour");
            NectarMesh mesh = show.Mesh;
            mesh.Sheet(Cells.Width, Cells.Height, show.Throw, show.Unit);
            p.Triangles(MeshTexture.Sprite(PassageSheet), mesh.Positions, mesh.Uvs, mesh.Indices, 0, mesh.Quads * 4, 0, mesh.Quads * 6, 1f, mesh.Alphas);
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
            Lay(p, Cells.TailLeft, Way.Tail(scene, sign, t, right: false), u);
            Lay(p, Cells.TailRight, Way.Tail(scene, sign, t, right: true), u);
            for (int i = Way.BunchBefore; i < Way.Bunch; i++)
            {
                LayFruit(p, Way.BunchKind(scene, i), Way.BunchFruit(scene, sign, t, i), u);
            }

            Lay(p, Cells.Medal, sign.Part(0f, 0f), u);
            for (int i = 0; i < Way.BunchBefore; i++)
            {
                LayDig(p, DigCells.Shade, Way.BunchShade(sign, i), u);
                LayFruit(p, Way.BunchKind(scene, i), Way.BunchFruit(scene, sign, t, i), u);
            }

            Lay(p, Way.FoamPiece, Way.SignFoam(scene, surface, sign, t, right: false), u);
            Lay(p, Way.FoamPiece, Way.SignFoam(scene, surface, sign, t, right: true), u);
            LayWords(p, show.Words, NavigationSkin.Balance, CreamLetters, Way.WordsLetters, sign.Part(0f, Way.WordsY), u, Way.WordsWidest);
            LayDig(p, DigCells.Light, Way.RewardsLight(scene, sign, t), u);
            int count = show.Places.Length;
            for (int i = 0; i < count; i++)
            {
                bool chest = show.NextCounts[i].Length == 0;
                (NectarPose picture, NectarPose shade, NectarPose words) = Way.Reward(scene, sign, t, i, show.Places[i], chest);
                LayDig(p, DigCells.Shade, shade, u);
                float side = show.Places[i].Side * (chest ? Way.ChestOver : 1f);
                Begin(p, picture, u, 1f / side);
                RewardPicture(p, show.Next[i], Box.FromCenter(picture.X * u, picture.Y * u, side * u, side * u));
                End(p, picture);
                if (!chest)
                {
                    LayWords(p, show.NextCounts[i], OfferLook.CountType, CountLetters, Way.RewardLetters(count), words, u, Way.RewardWidest(count, show.Places[i].Side));
                }
            }

            Lay(p, Cells.Ribbon, Way.Ribbon(scene, sign, t), u);
            LayWords(p, show.Number, NavigationSkin.Balance, RibbonLetters, Way.TitleLetters, sign.Part(0f, Way.TitleY), u, Way.TitleWidest);
        }

        /// <summary>A reward's picture in <paramref name="box"/>: the game's icons, a chest the game's own, shut, as on the bar and as it opens at the end.</summary>
        private static void RewardPicture(IPainter p, SlingshotStage reward, Box box)
        {
            if (reward.Reward == SlingshotRewardKind.Chest)
            {
                ChestOpeningView.Rest(p, ChestPlan.Nectar.Rig, box);
                return;
            }

            SlingshotScreen.RewardIcon(p, reward, box);
        }

        /// <summary>Won reward <paramref name="i"/>, out of the jar's neck and into the recipe's checkpoint, its count over its foot.</summary>
        private static void WonReward(IPainter p, PassageShow show, int i, float t)
        {
            NectarPassageScene scene = show.Scene;
            NectarPose at = Way.Won(scene, t, i);
            if (!at.Shows)
            {
                return;
            }

            float u = show.Unit, side = show.Bar.Checkpoint;
            p.Mark("ui.minigame.nectar.passage.reward");
            for (int k = 0; k < Way.WonStars(show.Won.Count); k++)
            {
                LayDig(p, DigCells.Glint, Way.WonStar(scene, t, i, k), u);
            }

            LayDig(p, DigCells.Light, Way.WonLight(scene, t, i), u);
            p.PushClip(new Box(0f, 0f, p.Width, Way.WonCut(scene, t, i) * u));
            Begin(p, at, u);
            RewardPicture(p, show.Won[i], Box.FromCenter(at.X * u, at.Y * u, side, side));
            float words = Way.WonCountScale(t, i);
            if (words > 0.02f && show.WonCounts[i].Length > 0)
            {
                float x = at.X * u, y = (at.Y * u) + (Way.WonCountY * side);
                p.Mark("font.shop");
                p.PushTransform(0f, 0f, words, x, y);
                p.Text(show.WonCounts[i], x, y, OfferLook.CountType, CountLetters.FillTop, side * 1.5f, Way.WonCount * side / p.U(OfferLook.CountType.Size), CountLetters);
                p.PopTransform();
            }

            End(p, at);
            p.PopClip();
        }

        /// <summary>The next checkpoint answers as the sign goes under: a soft light behind it, its picture a little larger over it, a few glints.</summary>
        private static void Answer(IPainter p, PassageShow show, BloomNectarSession s, float t, float now)
        {
            int next = show.From + 1;
            if (t <= show.Scene.At.Drain || s.Game.Stage != next)
            {
                return;
            }

            ProgressBarState state = BarState(s, now);
            ProgressBarParts bar = show.Bar;
            bool final = next >= s.Checkpoints.Steps;
            float u = show.Unit, x = final ? bar.Final.CenterX : bar.X(s.Checkpoints.At(next, state.Offset)), y = bar.Bar.CenterY;
            NectarPose light = Way.AnswerLight(show.Scene, t, x / u, y / u);
            if (!light.Shows)
            {
                return;
            }

            LayDig(p, DigCells.Light, light, u);
            float side = (final ? bar.Final.Height : bar.Checkpoint) * ProgressBarLook.Scale(next, state.Reached, state.SinceReached, p.Now), k = Way.AnswerScale(show.Scene, t, final);
            p.PushTransform(0f, 0f, k, x, y);
            SlingshotPhysicsScreen.Checkpoint(p, s.Checkpoints.All[next], Box.FromCenter(x, y, side, side), reached: false, s.Chest);
            p.PopTransform();
            for (int i = 0; i < Way.AnswerStars; i++)
            {
                LayDig(p, DigCells.Glint, Way.AnswerStar(show.Scene, t, x / u, y / u, i), u);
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
