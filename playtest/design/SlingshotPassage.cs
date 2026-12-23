using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;
using Cells = Bloomlings.Client.UI.Design.SlingshotPassageSheet;
using Way = Bloomlings.Client.UI.Design.SlingshotPassage;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The session's part in the passage between two tables (<see cref="Way"/>, the owner's words of 2026-12-23): it begins a moment after the
    /// table is empty and still, and the game goes on to the next table once, behind the show, whatever the clock says when the page is drawn again
    /// (closed meanwhile, it comes back to the table the clock says). After the last table no passage plays.
    /// </summary>
    public sealed partial class SlingshotPhysicsSession
    {
        private int _passageCue;

        /// <summary>When the passage on (or the last one) began on the page's clock, −1 for none; and the table it leaves.</summary>
        public float PassageAt { get; private set; } = -1f;

        public int PassageFrom { get; private set; } = -1;

        /// <summary>The next table's volumes for the passage on, null between passages.</summary>
        internal SlingshotPassageWorld? PassageWorld { get; private set; }

        /// <summary>
        /// The rewards table <paramref name="stage"/> gives, from its data (<see cref="SlingshotStage.All"/>; the owner's word of 2026-12-23: the
        /// rewards and how many a table gives can be changed freely, 1 to <see cref="Way.Most"/>): what springs up over it once it is empty, and what
        /// the target before it shows.
        /// </summary>
        public IReadOnlyList<SlingshotStage> RewardsOf(int stage) => Checkpoints.Next(stage).Reward.All;

        /// <summary>The moments of the passage on.</summary>
        public SlingshotPassageTimes PassageTimes => PassageFrom < 0 ? Way.Times(1, 1) : Way.Times(RewardsOf(PassageFrom).Count, RewardsOf(PassageFrom + 1).Count);

        /// <summary>Whether the table on is empty and another one comes after it: its reward has still to land in its checkpoint, and no card shows.</summary>
        public bool PassageDue => Game.StageCleared && Game.Stage + 1 < Game.StageCount;

        /// <summary>The seconds since the passage's first motion at <paramref name="now"/> (from −<see cref="Way.Hold"/> on), or null when none plays: also once the player shoots at the next table.</summary>
        public float? Passage(float now)
        {
            float p = now - PassageAt - Way.Hold;
            return PassageAt < 0f || p < -Way.Hold - 0.001f || p >= PassageTimes.Ends || (PassageFrom != Game.Stage && (Game.Busy || Game.Shots.Count > 0)) ? (float?)null : p;
        }

        /// <summary>
        /// Begins the passage a moment after a table with another after it is empty and nothing falls from it any more, and brings the next table on in it
        /// (the page's clock). It waits while something lies over the page (<paramref name="covered"/>: the stages' popup or the explainer opened as the last things fell).
        /// </summary>
        public void Pass(float now, bool covered = false)
        {
            if (PassageDue && PassageFrom != Game.Stage && !covered && !Game.Busy && !Game.Falling && Game.Time - LastBreakAt >= Way.Quiet - Way.Hold)
            {
                PassageAt = now;
                PassageFrom = Game.Stage;
                _passageCue = 0;
                PassageWorld = new SlingshotPassageWorld(Game.Stages[Game.Stage + 1].Boards, Game.Stage + 1);
            }

            if (PassageWorld is { Filled: false } waiting && PassageFrom >= 0 && PassageFrom != Game.Stage && Passage(now) != null)
            {
                // A frame after the game went on: each takes a phone a frame of its own.
                waiting.Fill(this);
            }

            if (PassageAt >= 0f && PassageFrom == Game.Stage && now - PassageAt - Way.Hold >= PassageTimes.GoOnAt)
            {
                Game.NextStage();
                WindUp.Reset();
                Tuned = false;
                ReachedAt = -1f;
                // The bar has scrolled in the passage: it stands at the next table's window from now on.
                StageAt = -100f;
            }

            if (PassageWorld != null && Passage(now) == null)
            {
                // The page draws the table itself again, from the list the passage has built of it.
                Renderer = PassageWorld.Renderer ?? Renderer;
                PassageWorld = null;
            }
        }

        private void EndPassage()
        {
            PassageAt = -1f;
            PassageFrom = -1;
            PassageWorld = null;
        }

        /// <summary>
        /// The passage's sounds: the last reward landing on the bar, the ropes catching the target, the old table going under, the next reward up on the bar, the
        /// acorn's blow, and the first and the last of the next table's loads.
        /// </summary>
        private (float At, SoundCue Cue) PassageCue(int i)
        {
            SlingshotPassageTimes times = PassageTimes;
            return i switch
            {
                0 => (times.LandAt, SoundCue.Key),
                1 => (times.CatchAt, SoundCue.Tap),
                2 => (times.SunkAt, SoundCue.Dig),
                3 => (times.FliesInAt(times.Next - 1), SoundCue.Tap),
                4 => (times.HitAt, SoundCue.Clear),
                5 => (times.LoadAt(0), SoundCue.Refused),
                6 => (times.LoadAt(2), SoundCue.Refused),
                _ => (float.MaxValue, SoundCue.Tap),
            };
        }

        /// <summary>Plays each once as the clock comes to it; one longer than a quarter of a second past stays silent.</summary>
        internal void PassageSounds(float now, Action<SoundCue> play)
        {
            for (float p = now - PassageAt - Way.Hold; PassageAt >= 0f && p >= PassageCue(_passageCue).At; _passageCue++)
            {
                if (p < PassageCue(_passageCue).At + 0.25f)
                {
                    play(PassageCue(_passageCue).Cue);
                }
            }
        }
    }

    /// <summary>
    /// The next table's volumes in the passage (<see cref="Way"/>): its tables alone, as they come up out of the ground, then the whole of it, cut into the
    /// loads that fall in. Each is one list of the game's renderer, built once on a worker and painted in parts, every part kept in the
    /// painter's memory (<see cref="IRetainedDrawings"/>), so the whole table costs what it costs at rest. In cells of the view plane, for any page.
    /// </summary>
    internal sealed class SlingshotPassageWorld
    {
        /// <summary>A part of a list painted as one: its commands, and whose they are.</summary>
        internal sealed class Part
        {
            public Part(VolumeRenderer renderer, int[] commands, int load, int table)
            {
                Renderer = renderer;
                Commands = commands;
                Load = load;
                Table = table;
            }

            public VolumeRenderer Renderer { get; }

            public int[] Commands { get; }

            /// <summary>The load it falls with, −1 a table's own.</summary>
            public int Load { get; }

            public int Table { get; }

            /// <summary>Its painting, made once for the page's viewport.</summary>
            private Action? _paint;
            private VolumeViewport _view;
            private IPainter? _painter;

            public void Paint(IPainter p, VolumeViewport view, bool kept = true)
            {
                if (_paint == null || !ReferenceEquals(_painter, p) || _view.OriginX != view.OriginX || _view.OriginY != view.OriginY || _view.Scale != view.Scale)
                {
                    (_painter, _view) = (p, view);
                    _paint = () => SlingshotPhysicsVolumeArt.Paint(p, Renderer.List, view, only: Commands);
                    _version++;
                }

                if (kept && p is IRetainedDrawings memory)
                {
                    memory.Retained(this, _version, _paint);
                }
                else
                {
                    _paint();
                }
            }

            private long _version;
        }

        /// <summary>The next tables alone: the earth's patch, their shade on it, and each of them.</summary>
        private sealed class Bare
        {
            public Part? Earth, Shade;
            public Part[] Tables = Array.Empty<Part>();
        }

        /// <summary>The next tables with their things: the shade of it all, and its parts in the order they are drawn.</summary>
        private sealed class Whole
        {
            public VolumeRenderer Renderer = null!;
            public Part? Shade;
            public Part[] Parts = Array.Empty<Part>();

            /// <summary>Each load: which of the three, its table, its foot in the world and the view plane's columns it covers.</summary>
            public (int Beat, int Table, float X, float Y, float Z, float Left, float Right)[] Loads = Array.Empty<(int, int, float, float, float, float, float)>();
        }

        private readonly System.Threading.Tasks.Task<Bare> _bare;
        private System.Threading.Tasks.Task<Whole>? _whole;

        public SlingshotPassageWorld(IReadOnlyList<PhysicsBoard> boards, int look)
        {
            Boards = boards;
            VolumeRenderer renderer = SlingshotPhysicsVolumeArt.NewRenderer();
            renderer.Begin();
            SlingshotPhysicsScreen.AddTables(renderer, boards, look);
            _bare = System.Threading.Tasks.Task.Run(() => BuildBare(renderer, boards));
        }

        public IReadOnlyList<PhysicsBoard> Boards { get; }

        /// <summary>The next table as the game has set it up: built and cut into its loads on a worker, while the target hangs before it.</summary>
        public void Fill(SlingshotPhysicsSession s)
        {
            IReadOnlyList<PhysicsBoard> boards = Boards;
            VolumeRenderer renderer = SlingshotPhysicsVolumeArt.NewRenderer();
            renderer.Begin();
            SlingshotPhysicsScreen.AddTables(renderer, boards, s.Game.Stage);
            int first = renderer.ItemCount;
            SlingshotPhysicsScreen.AddItems(renderer, s, s.Game.Items);
            var things = s.Game.Items.Select(i => (i.X, i.Y, i.Z, i.Rotation, Parts: i.Parts)).ToArray();
            _whole = System.Threading.Tasks.Task.Run(() => BuildWhole(renderer, boards, things, first));
        }

        /// <summary>The list of the whole table once it is built: the page's own from the passage's end on.</summary>
        public VolumeRenderer? Renderer => _whole?.Result.Renderer;

        public Part? Earth => _bare.Result.Earth;

        public Part? BareShade => _bare.Result.Shade;

        public Part[] BareTables => _bare.Result.Tables;

        /// <summary>Whether the game has set the next table up (its things may be asked for: a worker still building them is waited for).</summary>
        public bool Filled => _whole != null;

        /// <summary>Whether the worker is done with it.</summary>
        public bool Ready => _whole is { IsCompleted: true };

        public Part? WholeShade => _whole?.Result.Shade;

        public Part[] Parts => _whole?.Result.Parts ?? Array.Empty<Part>();

        /// <summary>The loads as they fall on a page (px).</summary>
        public SlingshotPassageStack Stack(SlingshotRegions r, SlingshotPassageTimes times, float u)
        {
            VolumeViewport view = SlingshotPhysicsLook.View(r);
            SlingshotPassageLoad[] loads = _whole!.Result.Loads.Select(o => new SlingshotPassageLoad(o.Beat, o.Table, view.X(o.Left), view.X(o.Right), SlingshotPhysicsLook.Project(r, o.X, o.Y, o.Z).Y, times.LoadAt(o.Beat) + (SlingshotPassageStack.SecondLate * o.Table))).ToArray();
            return new SlingshotPassageStack(loads, Boards.Select(b => SlingshotPhysicsLook.Project(r, b.X, PhysicsView.FloorY, b.Z).Y).ToArray(), 60f * u);
        }

        private static bool IsTable(in VolumeCommand c) => c.Item < 0 && (c.Part == SlingshotPhysicsVolumeArt.TableTop || c.Part == SlingshotPhysicsVolumeArt.TableLeg);

        /// <summary>How many commands at the list's beginning lie on the ground: the patch of earth and the shadows on it.</summary>
        internal static int OnGround(VolumeDrawList list)
        {
            int n = 0;
            while (n < list.Count && list[n].Item < 0 && !IsTable(list[n]) && list[n].Part != SlingshotPhysicsVolumeArt.Acorn && list[n].Op != VolumeOp.Anchor)
            {
                n++;
            }

            return n;
        }

        /// <summary>The table whose top, leg or foot a command draws, −1 none: by where it is across the view, among tables that never stand one behind the other.</summary>
        internal static int TableOf(VolumeDrawList list, int command, IReadOnlyList<PhysicsBoard> boards)
        {
            VolumeCommand c = list[command];
            if (!IsTable(c))
            {
                return -1;
            }

            if (boards.Count == 1 || c.Count == 0)
            {
                return 0;
            }

            float left = float.MaxValue, right = float.MinValue;
            for (int i = c.First; i < c.First + c.Count; i++)
            {
                left = Math.Min(left, list.Points[i * 2]);
                right = Math.Max(right, list.Points[i * 2]);
            }

            return Near((left + right) / 2f, boards, onView: true);
        }

        private static int Near(float x, IReadOnlyList<PhysicsBoard> boards, bool onView = false)
        {
            int near = 0;
            float apart = float.MaxValue;
            for (int j = 0; j < boards.Count; j++)
            {
                float d = Math.Abs(x - (onView ? PhysicsView.Project(boards[j].X, boards[j].Y, boards[j].Z).U : boards[j].X));
                if (d < apart)
                {
                    (near, apart) = (j, d);
                }
            }

            return near;
        }

        private static Bare BuildBare(VolumeRenderer renderer, IReadOnlyList<PhysicsBoard> boards)
        {
            VolumeDrawList list = renderer.Build();
            int low = OnGround(list);
            return new Bare
            {
                Earth = Ground(renderer, low, shade: false),
                Shade = Ground(renderer, low, shade: true),
                Tables = Enumerable.Range(0, boards.Count).Select(j => new Part(renderer, Enumerable.Range(low, list.Count - low).Where(c => TableOf(list, c, boards) == j).ToArray(), -1, j)).ToArray(),
            };
        }

        private static Part? Ground(VolumeRenderer renderer, int low, bool shade)
        {
            int[] commands = Enumerable.Range(0, low).Where(c => renderer.List[c].Role == VolumeRole.Shadow == shade).ToArray();
            return commands.Length == 0 ? null : new Part(renderer, commands, -1, -1);
        }

        private static Whole BuildWhole(VolumeRenderer renderer, IReadOnlyList<PhysicsBoard> boards, (float X, float Y, float Z, PhysicsRotation Rotation, IReadOnlyList<PhysicsPart> Parts)[] things, int first)
        {
            VolumeDrawList list = renderer.Build();
            int low = OnGround(list);

            // Which table each thing stands on, and how high over it; one that reaches past its table's edge lies across two, and then they fall together.
            var on = new int[things.Length];
            var heights = new float[things.Length];
            bool across = false;
            for (int i = 0; i < things.Length; i++)
            {
                (float x, float y, float z, PhysicsRotation rotation, IReadOnlyList<PhysicsPart> parts) = things[i];
                PhysicsBoard board = boards[on[i] = Near(x, boards)];
                VolumeRenderer.Extent(parts, x, y, z, rotation, 0f, 1f, 0f, out float foot, out _);
                VolumeRenderer.Extent(parts, x, y, z, rotation, 1f, 0f, 0f, out float left, out float right);
                heights[i] = foot - board.Y;
                across |= boards.Count > 1 && (left < board.X - (board.Width / 2f) - 0.3f || right > board.X + (board.Width / 2f) + 0.3f);
            }

            var tables = new int[things.Length];
            for (int i = 0; i < things.Length; i++)
            {
                tables[i] = across ? 0 : on[i];
            }

            int[] beats = SlingshotPassageStack.Split(heights, tables);
            var loads = new List<(int Beat, int Table, float X, float Y, float Z, float Left, float Right)>();
            var loadOf = new int[things.Length];
            foreach (var g in Enumerable.Range(0, things.Length).GroupBy(i => (Table: tables[i], Beat: beats[i])).OrderBy(g => g.Key.Table).ThenBy(g => g.Key.Beat))
            {
                int lowest = g.OrderBy(i => heights[i]).First();
                PhysicsBoard board = boards[on[lowest]];
                foreach (int i in g)
                {
                    loadOf[i] = loads.Count;
                }

                loads.Add((g.Key.Beat, g.Key.Table, board.X, heights[lowest] + g.Min(i => boards[on[i]].Y), board.Z - (board.Depth * 0.3f), float.MaxValue, float.MinValue));
            }

            // The parts, in the order the renderer drew them.
            int count = list.Count - low;
            var keys = new int[count];
            var boxes = new float[count * 4];
            for (int c = 0; c < count; c++)
            {
                VolumeCommand m = list[low + c];
                (float l, float b, float r, float t) = (float.MaxValue, float.MaxValue, float.MinValue, float.MinValue);
                for (int i = m.First; i < m.First + m.Count; i++)
                {
                    float u = list.Points[i * 2], v = list.Points[(i * 2) + 1];
                    (l, b, r, t) = (Math.Min(l, u), Math.Min(b, v), Math.Max(r, u), Math.Max(t, v));
                }

                (boxes[c * 4], boxes[(c * 4) + 1], boxes[(c * 4) + 2], boxes[(c * 4) + 3]) = (l, b, r, t);
                if (m.Item >= first && m.Item - first < things.Length)
                {
                    int load = keys[c] = loadOf[m.Item - first];
                    var o = loads[load];
                    loads[load] = (o.Beat, o.Table, o.X, o.Y, o.Z, Math.Min(o.Left, l), Math.Max(o.Right, r));
                }
                else
                {
                    int table = TableOf(list, low + c, boards);
                    keys[c] = -1 - Math.Max(0, table);
                }
            }

            return new Whole
            {
                Renderer = renderer,
                Shade = Ground(renderer, low, shade: true),
                Parts = SlingshotPassageStack.Pictures(keys, boxes).Select(q => new Part(renderer, q.Drawings.Select(c => c + low).ToArray(), Math.Max(-1, q.Key), q.Key < 0 ? -1 - q.Key : loads[q.Key].Table)).ToArray(),
                Loads = loads.ToArray(),
            };
        }
    }

    /// <summary>
    /// The passage between Twig's tables drawn as the page (<see cref="Way"/>, the owner's words of 2026-12-23): the kit says where everything is,
    /// this lays its pictures there, the game's own tables and things among them. The scene and the target are drawn before the page's header
    /// here, so the next table's things and the target fall in behind it.
    /// </summary>
    public static partial class SlingshotPhysicsScreen
    {
        /// <summary>The painter's names of the passage's pictures, in <see cref="Cells.Pictures"/>' order.</summary>
        public static readonly string[] PassagePictures = Array.ConvertAll(Cells.Pictures, n => PainterBase.DecorPrefix + n);

        private static readonly string PassageSign = PainterBase.DecorPrefix + SkinSlices.SignFlowers.Picture;

        private static readonly string PassageAcorn = LadybugMatchScreen.ItemPicture(LadybugItem.Acorn);

        /// <summary>The closed chest the target shows before the last table.</summary>
        internal static readonly string PassageChest = PainterBase.DecorPrefix + OwnerPictures.TreasureChest(TreasureChestTier.Medium, open: false);

        /// <summary>The target's words and the rewards' counts: the game's titles, their outline a little heavier.</summary>
        private static readonly TextLook PassageLetters = NavigationSkin.TitleLetters with { OutlineEm = 0.082f };

        private static PassageShow? s_passage;

        /// <summary>What one passage shows on one page, worked out once: its places, its words and its dust.</summary>
        private sealed class PassageShow
        {
            public PassageShow(IPainter p, SlingshotRegions r, SlingshotPhysicsSession s)
            {
                int from = s.PassageFrom;
                float u = p.U(1f);
                (From, Regions, Width, Height, Unit, Stages, World) = (from, r, p.Width, p.Height, u, s.Game.Stages, s.PassageWorld);
                Won = s.RewardsOf(from);
                Next = s.RewardsOf(from + 1);
                Times = Way.Times(Won.Count, Next.Count);
                View = SlingshotPhysicsLook.View(r);
                ProgressBarParts bar = ProgressBarLook.Parts(r.Bar);
                float spot = bar.X(s.Checkpoints.Track.At(from, s.Checkpoints.First(from)));
                Scene = new SlingshotPassageScene(r, p.Width, u, spot, r.Bar.CenterY, bar.Checkpoint, Way.Pouch(r, s.WindUp.Animation));
                Old = Boards(from);
                New = Boards(from + 1);
                Shared = Old.Length == 1 && New.Length == 1;
                if (Shared)
                {
                    // One strip of grass for both, as wide as the wider of the two tables' tops.
                    Old[0].Half = New[0].Half = Math.Max(Old[0].Half, New[0].Half);
                }

                (float X, float Y, float Half)[] Feet((PhysicsBoard Board, float X, float Y, float Half)[] of) => Array.ConvertAll(of, b => (b.X, b.Y, b.Half));
                Dust = new SlingshotPassageDust(Times, Feet(Old), Feet(New), u);
                WonCounts = Counts(Won);
                NextCounts = Counts(Next);
                Number = new PassageWords(p, PlaytestText.F("minigame.slingshot.table", from + 2), Way.SignLetters, Way.SignWidest);
                (_, float letters, float widest) = Way.Words(Next.Count);
                Words = new PassageWords(p, PlaytestText.T(Next.Count > 1 ? "minigame.passage.next_rewards" : "minigame.next_reward"), letters, widest);

                (PhysicsBoard Board, float X, float Y, float Half)[] Boards(int stage) => s.Game.Stages[stage].Boards.Select(b =>
                {
                    (float x, float y) = SlingshotPhysicsLook.Project(r, b.X, PhysicsView.FloorY, b.Z);
                    return (b, x, y, Way.GrassHalf(r, b, u));
                }).ToArray();
                string[] Counts(IReadOnlyList<SlingshotStage> rewards) => rewards.Select(w => w.Reward == SlingshotRewardKind.Chest ? string.Empty : CountText(w)).ToArray();
            }

            public int From { get; }

            public SlingshotRegions Regions { get; }

            public float Width { get; }

            public float Height { get; }

            public float Unit { get; }

            public IReadOnlyList<PhysicsStage> Stages { get; }

            public SlingshotPassageWorld? World { get; }

            public SlingshotPassageTimes Times { get; }

            public SlingshotPassageScene Scene { get; }

            public VolumeViewport View { get; }

            /// <summary>The empty tables and the next ones: each with its foot on the page and half the width of the grass there (px); and whether the same grass serves both.</summary>
            public (PhysicsBoard Board, float X, float Y, float Half)[] Old { get; }

            public (PhysicsBoard Board, float X, float Y, float Half)[] New { get; }

            public bool Shared { get; }

            public IReadOnlyList<SlingshotStage> Won { get; }

            public IReadOnlyList<SlingshotStage> Next { get; }

            public string[] WonCounts { get; }

            public string[] NextCounts { get; }

            public PassageWords Number { get; }

            public PassageWords Words { get; }

            public SlingshotPassageDust Dust { get; }

            /// <summary>The loads and their dust, once the game has set the next table up and a worker has cut it (waited for only when the first load is due).</summary>
            public SlingshotPassageStack? Stack { get; private set; }

            public SlingshotPassageDust? LoadDust { get; private set; }

            public void Fall(float t)
            {
                if (Stack == null && World is { Filled: true } && (World.Ready || t >= Times.LoadAt(0) - Way.LoadFor))
                {
                    Stack = World.Stack(Regions, Times, Unit);
                    LoadDust = SlingshotPassageDust.Of(Stack, Unit);
                }
            }
        }

        /// <summary>Words laid out once: each word's middle from the whole's (px of a 1080 px page), with a clear gap between their outlines, the letters shrunk where they are too long.</summary>
        private sealed class PassageWords
        {
            public PassageWords(IPainter p, string text, float letters, float widest)
            {
                Words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                At = new float[Words.Length];
                float size = letters / p.U(OfferLook.CountType.Size), gap = letters * Way.WordGap;
                float[] wide = Array.ConvertAll(Words, w => p.MeasureText(w, OfferLook.CountType, size));
                float all = wide.Sum() + (gap * (Words.Length - 1)), k = Math.Min(1f, widest / Math.Max(1f, all)), x = -all * k / 2f;
                for (int i = 0; i < Words.Length; i++)
                {
                    At[i] = x + (wide[i] * k / 2f);
                    x += (wide[i] + gap) * k;
                }

                Scale = size * k;
            }

            public string[] Words { get; }

            public float[] At { get; }

            public float Scale { get; }

            /// <summary>Lays them with their middle at (<paramref name="x"/>, <paramref name="y"/>), under the painter's transform.</summary>
            public void Lay(IPainter p, float x, float y)
            {
                p.Mark("font.shop");
                for (int i = 0; i < Words.Length; i++)
                {
                    p.Text(Words[i], x + At[i], y, OfferLook.CountType, PassageLetters.FillTop, 0f, Scale, PassageLetters);
                }
            }
        }

        /// <summary>
        /// Asks for the passage's pictures: while a table that has another after it is emptied, once a third of it is gone, on the idle queue of a painter
        /// that warms (nothing waits for them), and from the moment the table is empty as the page's own, so that none is missing in the middle of the
        /// show. Before that, and on the last table, which has no passage, they take no memory.
        /// </summary>
        private static void AskForPassage(IPainter p, SlingshotPhysicsSession s, bool plays)
        {
            SlingshotPhysicsGame game = s.Game;
            if (plays || s.PassageDue)
            {
                AskForPictures(p, s, plays ? s.PassageFrom : game.Stage);
            }
            else if (game.Stage + 1 < game.StageCount && game.Items.Count * 3 <= game.Current.Placements.Count * 2 && p is IPictureWarmer { WarmsPictures: true } warmer)
            {
                (s_warmed, s_warmedFor) = (p, s);
                warmer.Warm(s_warm);
            }
        }

        /// <summary>The painter and the page the pictures are warmed for, and the asking itself, made once and not every frame.</summary>
        private static IPainter? s_warmed;

        private static SlingshotPhysicsSession? s_warmedFor;

        private static readonly Action s_warm = () =>
        {
            IPainter p = s_warmed!;
            SlingshotPhysicsSession s = s_warmedFor!;
            AskForPictures(p, s, s.Game.Stage);
            // The stage's plaque is as wide as its words: the next one's, a drawing that is only asked for here.
            ProgressBars.Plaque(p, ProgressBarLook.Parts(SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f)).Bar), StageText(s.Game.Stage + 1, s.Checkpoints.Count));
        };

        /// <summary>From one made size of <see cref="RewardCards.Stopwatch"/> to the next: the width of the icon it stands on.</summary>
        private const float StopwatchStep = 16f / 0.46f;

        /// <summary>The passage's sheets, the plank, the acorn, the glint, the check, and the icons of the rewards of table <paramref name="from"/> and the next one.</summary>
        private static void AskForPictures(IPainter p, SlingshotPhysicsSession s, int from)
        {
            foreach (string name in PassagePictures)
            {
                p.HasSprite(name);
            }

            p.HasSprite(PassageSign);
            p.HasSprite(PassageAcorn);
            p.HasSprite(SprigGardenScreen.DigSheet);
            p.HasSprite(PainterBase.DecorPrefix + OwnerPictures.CheckRound);
            for (int stage = from; stage < Math.Min(s.Game.StageCount, from + 2); stage++)
            {
                IReadOnlyList<SlingshotStage> rewards = s.RewardsOf(stage);
                for (int i = 0; i < rewards.Count; i++)
                {
                    if (rewards[i].Reward == SlingshotRewardKind.Chest)
                    {
                        p.HasSprite(PassageChest);
                    }
                    else
                    {
                        // Past the page's edge: asked for, not seen.
                        SlingshotScreen.RewardIcon(p, rewards[i], new Box(-9f, -9f, -1f, -1f));
                    }

                    // A Coin Rush's stopwatch is a drawing made at a few sizes: all of those its icon goes through on its way to the bar.
                    float most = rewards[i].Reward == SlingshotRewardKind.CoinRush ? Way.Place(i, rewards.Count).Size * p.U(1.35f) : 0f;
                    for (float wide = 0.9f * StopwatchStep; wide < most + StopwatchStep; wide += StopwatchStep)
                    {
                        RewardCards.Stopwatch(p, new Box(-wide - 200f, -wide - 200f, -200f, -200f));
                    }
                }
            }
        }

        /// <summary>
        /// The whole page while the passage plays; false when none does. Its taps: the header's buttons and the test button all the time, the scene
        /// and the bar from the moment the next table is ready.
        /// </summary>
        private static bool Passage(IPainter p, DesignApp app, SlingshotPhysicsSession s)
        {
            s.Pass(app.Now, app.DrawingCovered);
            float? playing = s.Passage(app.Now);
            AskForPassage(p, s, playing != null);
            if (playing is not float t)
            {
                return false;
            }

            SlingshotRegions r = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
            PassageShow show = Show(p, r, s, t);
            SlingshotPassageTimes times = show.Times;
            SlingshotPassageScene scene = show.Scene;
            SlingshotPhysicsGame game = s.Game;
            bool open = t >= times.TapsAt;
            p.Mark("ui.minigame.slingshot_physics");
            p.Mark("ui.minigame.slingshot.passage");
            Box screen = new Box(0f, 0f, p.Width, p.Height);
            p.Hit(screen, () => { });
            SlingshotPhysicsArt.Garden(p, r, p.Width, p.Height);

            // The world trembles as the acorn strikes and the loads land, Twig with it; the backdrop and the page's controls stand still.
            (float gx, float gy) = Shake(game);
            (float dx, float dy) = Way.Shake(show.Stack, times, t, show.Unit);
            p.PushTransform((gx * r.Cell) + dx, (gy * r.Cell) + dy, 1f, 0f, 0f);
            PassageScene(p, show, s, t);
            float left = s.PassageFrom == game.Stage ? Way.Left(t) : 0f;
            if (left > 0.004f)
            {
                p.PushAlpha(left);
                Puffs(p, r, game);
                Debris(p, r, game);
                Pop(p, r, game);
                p.PopAlpha();
            }

            Aim(p, r, s, app.Now);
            Twig(p, r, s, times, t, app.Now);
            AcornPile(p, r, game.Acorns);
            p.PopTransform();
            // It leaves small and whole: fading, its outline would show through its letters.
            Combo(p, r, game, 1f - Way.In2(Way.Clamp(t / 0.22f)));

            float veil = Way.Veil(times, t);
            if (veil > 0.003f)
            {
                p.FillRect(screen, C.SlingshotVeil.WithAlpha(veil));
            }

            // The target falls and breaks behind the page's header, as the next table's things do; only the rewards fly over it.
            Lay(p, Cells.Shade, Way.Shade(scene, times, t));
            Ropes(p, show, t);
            Target(p, show, t);
            Burst(p, show, t);
            (SlingshotPassagePose glow, SlingshotPassagePose dust) = Way.Blow(scene, times, t);
            Lay(p, Cells.Puffs[0], dust);
            Lay(p, Cells.Glow, glow);
            SlingshotPassagePose streak = Way.Streak(scene, times, t);
            Lay(p, Cells.Streak, streak, ax: 1f);
            LayWhole(p, PassageAcorn, Way.AcornSide, Way.AcornSide, Way.Acorn(scene, times, t));
            SpotLights(p, r, s, show, t);
            Header(p, app, r);
            PassageBar(p, r, s, show, t, app.Now);
            Kit.SecondaryButton(p, r.Test, PlaytestText.F("minigame.slingshot.test", SlingshotGame.TestAcorns), () => game.AddAcorns(SlingshotGame.TestAcorns));
            if (open)
            {
                MiniGameStagesCard.BarHit(p, app, r.Bar, MiniGameKind.Slingshot, Kit.Touch(p, r.Test).Top);
                p.Hit(SlingshotPhysicsLook.ShelvesArea(r), () => Tap(app, r, p.TapPoint.X, p.TapPoint.Y));
            }

            WonRewards(p, show, t);
            NextRewards(p, r, s, show, t);

            // With no acorn left the page says so before and after; not while Twig shoots.
            float hint = game.Acorns > 0 ? 0f : Math.Max(1f - Way.Clamp(t / 0.25f), Way.Clamp((t - times.TapsAt) / 0.2f));
            if (hint > 0f)
            {
                p.PushAlpha(hint);
                p.Text(PlaytestText.T("minigame.slingshot.empty"), r.Hint.CenterX, r.Hint.CenterY, T.Caption, C.InkBrown, r.Hint.Width * 0.92f);
                p.PopAlpha();
            }

            Sounds(app, s);
            s.PassageSounds(app.Now, app.Sound.Play);
            return true;
        }

        /// <summary>The passage's show for the table left (made again when the page's shape, the tables or the rewards changed), its loads once the next table is set up.</summary>
        private static PassageShow Show(IPainter p, SlingshotRegions r, SlingshotPhysicsSession s, float t)
        {
            PassageShow? show = s_passage;
            if (show == null || show.From != s.PassageFrom || show.World != s.PassageWorld || show.Width != p.Width || show.Height != p.Height || show.Unit != p.U(1f) || !show.Regions.Bar.Equals(r.Bar) || show.Stages != s.Game.Stages
                || show.Won != s.RewardsOf(s.PassageFrom) || show.Next != s.RewardsOf(s.PassageFrom + 1))
            {
                s_passage = show = new PassageShow(p, r, s);
            }

            show.Fall(t);
            return show;
        }

        // ---- The scene: the tables, the grass at their feet, the loads ----------------------------------------------------------------------

        /// <summary>
        /// The scene of the passage. Until its first motion it is the page's own; then what still lies round the old tables fades, they sink, cut
        /// where they meet the ground, which tall grass hides, the next ones come up, and their things fall onto them.
        /// </summary>
        private static void PassageScene(IPainter p, PassageShow show, SlingshotPhysicsSession s, float t)
        {
            SlingshotPassageTimes times = show.Times;
            float u = show.Unit;
            if (t < 0f)
            {
                Scene(p, show.Regions, s);
                return;
            }

            SlingshotPassageWorld world = show.World!;
            bool old = Way.OldStands(times, t), before = s.PassageFrom == s.Game.Stage;
            float spread = Way.Ground(times, t);
            (float oldShade, float tables, float things) = Way.Shades(times, t, show.New.Length);
            bool left = before && Way.Left(t) > 0.004f;
            VolumeDrawList? list = null;
            int low = 0;
            if (old || spread < 1f || left)
            {
                list = Sinking(show, s, t, old, spread, before);
                low = SlingshotPassageWorld.OnGround(list);
                PaintGround(p, show, list, low, shade: false);
                if (oldShade > 0f)
                {
                    p.PushAlpha(oldShade);
                    PaintGround(p, show, list, low, shade: true);
                    p.PopAlpha();
                }
            }
            else
            {
                world.Earth?.Paint(p, show.View);
            }

            Shade(p, show, world.BareShade, tables);
            if (things > 0f)
            {
                Shade(p, show, world.WholeShade, things);
            }

            if (list != null && low < list.Count)
            {
                PaintSinking(p, show, s, list, low, t);
            }

            for (int j = 0; j < show.New.Length; j++)
            {
                if (Way.Rises(times, t, j) && !Shaded(j))
                {
                    NextTable(p, show, world.BareTables[j], t);
                }
            }

            bool Shaded(int table) => show.Stack is { } fallen && Way.Shaded(fallen, t, table);

            for (int j = 0; j < show.Old.Length; j++)
            {
                Grass(p, show.Old[j], Way.Grass(times, j, next: false, show.Shared), t, u);
            }

            for (int j = 0; j < show.New.Length && !show.Shared; j++)
            {
                Grass(p, show.New[j], Way.Grass(times, j, next: true, shared: false), t, u);
            }

            for (int i = 0; i < show.Dust.Puffs; i++)
            {
                SlingshotPassagePose puff = show.Dust.PuffAt(i, t, out SlingshotPassageCell cell);
                Lay(p, cell, puff, ay: SlingshotPassageDust.PuffFoot);
            }

            for (int i = 0; i < show.Dust.Leaves; i++)
            {
                SlingshotPassagePose leaf = show.Dust.LeafAt(i, t, out SlingshotPassageCell cell);
                Lay(p, cell, leaf);
            }

            if (show.Stack is not { } stack || t < times.LoadAt(0) - Way.LoadFor)
            {
                return;
            }

            for (int i = 0; i < stack.Loads.Count; i++)
            {
                Lay(p, Cells.Ground, Way.LoadShade(stack.Loads[i], t, u));
            }

            SlingshotPassageWorld.Part[] parts = world.Parts;
            for (int i = 0; i < parts.Length; i++)
            {
                SlingshotPassageWorld.Part part = parts[i];
                if (part.Load < 0)
                {
                    if (Shaded(part.Table))
                    {
                        NextTable(p, show, part, t);
                    }
                }
                else if (stack.Load(part.Load, t, out float down, out float squash))
                {
                    SlingshotPassageLoad load = stack.Loads[part.Load];
                    p.PushTransform(0f, down, 1f, 0f, 0f);
                    p.PushSquash(1f + (0.45f * squash), 1f - squash, (load.Left + load.Right) / 2f, load.Foot);
                    part.Paint(p, show.View);
                    p.PopTransform();
                    p.PopTransform();
                }
            }

            for (int i = 0; show.LoadDust is { } dust && i < dust.Puffs; i++)
            {
                SlingshotPassagePose puff = dust.PuffAt(i, t, out SlingshotPassageCell cell);
                Lay(p, cell, puff, ay: SlingshotPassageDust.PuffFoot);
            }
        }

        /// <summary>The page's own list with the old tables on their way down, the earth's patch on its way to the next ones', and what the last shots left lying.</summary>
        private static VolumeDrawList Sinking(PassageShow show, SlingshotPhysicsSession s, float t, bool old, float spread, bool before)
        {
            SlingshotPhysicsGame game = s.Game;
            VolumeRenderer renderer = s.Renderer;
            VolumeGround a = SlingshotFormsBoards.Ground(show.Stages[show.From].Boards), b = SlingshotFormsBoards.Ground(show.Stages[show.From + 1].Boards);
            renderer.Begin();
            renderer.Ground(new VolumeGround(a.Y, a.X0, a.X1, a.Z0, a.Z1, a.Texture, Way.Mix(a.PatchX0, b.PatchX0, spread), Way.Mix(a.PatchX1, b.PatchX1, spread), Way.Mix(a.PatchZ0, b.PatchZ0, spread), Way.Mix(a.PatchZ1, b.PatchZ1, spread), a.Shade, a.Step));
            for (int j = 0; j < show.Old.Length && old; j++)
            {
                PhysicsBoard board = show.Old[j].Board;
                (float deep, float turn) = Way.Sink(show.Times, t, j, board);
                SlingshotFormsBoards.Add(renderer, new PhysicsBoard(board.X, board.Y - deep, board.Z, board.Width, board.Depth, board.Turn + turn), show.From, PhysicsView.FloorY - deep);
            }

            if (before)
            {
                float left = Way.Left(t);
                AddItems(renderer, s, game.Fallen, left);
                AddAcorn(renderer, show.Regions, game, s.WindUp.Animation, left);
                s.Breaks.Add(renderer, game);
            }

            return renderer.Build();
        }

        private static void PaintGround(IPainter p, PassageShow show, VolumeDrawList list, int low, bool shade)
        {
            for (int c = 0; c < low; c++)
            {
                if (list[c].Role == VolumeRole.Shadow == shade)
                {
                    PaintOne(p, show, list, c);
                }
            }
        }

        private static readonly int[] s_one = new int[1];

        private static void PaintOne(IPainter p, PassageShow show, VolumeDrawList list, int command, Action<int>? anchor = null)
        {
            s_one[0] = command;
            SlingshotPhysicsVolumeArt.Paint(p, list, show.View, anchor, only: s_one);
        }

        /// <summary>The old tables and what lies round them in their own order, each table cut where it meets the ground.</summary>
        private static void PaintSinking(IPainter p, PassageShow show, SlingshotPhysicsSession s, VolumeDrawList list, int low, float t)
        {
            float left = Way.Left(t);
            s.Breaks.Begin(p, show.View, s.Game.Time);
            for (int c = low; c < list.Count; c++)
            {
                int table = t > show.Times.SinkAt + 0.06f ? SlingshotPassageWorld.TableOf(list, c, show.Stages[show.From].Boards) : -1;
                if (table >= 0)
                {
                    Cut(p, show.Old[table], show.Unit);
                    PaintOne(p, show, list, c);
                    p.PopClip();
                }
                else if (list[c].Op != VolumeOp.Anchor)
                {
                    PaintOne(p, show, list, c);
                }
                else if (left > 0.004f)
                {
                    // The shards of what broke last fade with the things on the ground, which carry their own alpha.
                    p.PushAlpha(left);
                    PaintOne(p, show, list, c, s.Breaks.Anchor);
                    p.PopAlpha();
                }
            }
        }

        /// <summary>Cuts away what of a table is under the ground, until the clip is popped: along one arc of a circle so big that it is the line the grass grows from.</summary>
        private static void Cut(IPainter p, (PhysicsBoard Board, float X, float Y, float Half) table, float u)
        {
            (float x, float y, float radius) = Way.Edge(table.X, table.Y, table.Half, u);
            p.PushClipRound(Box.FromCenter(x, y, radius * 2f, radius * 2f), radius);
        }

        /// <summary>One of the next tables: still in the ground, or standing and giving under its loads.</summary>
        private static void NextTable(IPainter p, PassageShow show, SlingshotPassageWorld.Part part, float t)
        {
            (PhysicsBoard board, float x, float y, _) = show.New[part.Table];
            float deep = Way.Rise(show.Times, t, part.Table, board).Deep, down = 0f;
            if (deep > 0.004f)
            {
                Cut(p, show.New[part.Table], show.Unit);
                down = SlingshotPhysicsLook.Project(show.Regions, board.X, PhysicsView.FloorY - deep, board.Z).Y - y;
            }

            float give = show.Stack is { } stack ? stack.Table(stack.Loads.Any(static (o, table) => o.Table == table, part.Table) ? part.Table : 0, t) : 0f;
            p.PushTransform(0f, down, 1f, 0f, 0f);
            p.PushSquash(1f, 1f - give, x, y);
            part.Paint(p, show.View);
            p.PopTransform();
            p.PopTransform();
            if (deep > 0.004f)
            {
                p.PopClip();
            }
        }

        private static bool Any<TItem, TArg>(this IReadOnlyList<TItem> list, Func<TItem, TArg, bool> test, TArg arg)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (test(list[i], arg))
                {
                    return true;
                }
            }

            return false;
        }

        private static void Shade(IPainter p, PassageShow show, SlingshotPassageWorld.Part? shade, float alpha)
        {
            if (shade == null || alpha <= 0.004f)
            {
                return;
            }

            p.PushAlpha(alpha);
            shade.Paint(p, show.View, kept: alpha >= 1f);
            p.PopAlpha();
        }

        /// <summary>The grass at a table's foot, before the table, as wide as its top: it hides where the table goes through the ground.</summary>
        private static void Grass(IPainter p, (PhysicsBoard Board, float X, float Y, float Half) table, (float From, float To) grass, float t, float u)
        {
            for (int row = 0; row < Way.GrassRows && t >= grass.From; row++)
            {
                int count = Way.Tufts(table.Half, row, u);
                for (int i = 0; i < count; i++)
                {
                    SlingshotPassagePose tuft = Way.Tuft(table.X, table.Y, table.Half, grass, t, row, i, count, u, out SlingshotPassageCell cell);
                    Lay(p, cell, tuft, ax: Cells.TuftX / cell.Source.Width, ay: Cells.TuftY / cell.Source.Height);
                }
            }
        }

        /// <summary>
        /// Twig in the passage: the owner's frames on its own clock, his acorn in the pouch while he draws, his shot costing none; the frames ahead are asked for
        /// without holding the page, as after a tap (<see cref="Sling"/>, which draws him before his draw begins, once the player may shoot, and while the frames are missing).
        /// </summary>
        private static void Twig(IPainter p, SlingshotRegions r, SlingshotPhysicsSession s, SlingshotPassageTimes times, float t, float now)
        {
            if (s.WindUp.Animation is not { Still: false } twig || t >= times.TapsAt)
            {
                Sling(p, r, s, now);
                return;
            }

            int due = Way.TwigFrame(times, t, twig), frame = due;
            Transient(p, () =>
            {
                for (int ahead = 1; ahead <= FramesAhead; ahead++)
                {
                    p.HasSprite(SlingshotPhysicsSession.TwigSlingFrame(Way.TwigAhead(times, t, twig, ahead)));
                }
            });
            if (due != s.TwigShown && s.TwigShown >= 0)
            {
                bool ready = true;
                Transient(p, () => ready = p.SpriteSize(SlingshotPhysicsSession.TwigSlingFrame(due)) != null);
                frame = ready ? due : s.TwigShown;
            }

            s.TwigShown = frame;
            p.Mark("ui.minigame.twig");
            p.Mark("ui.minigame.sling");
            float stand = r.Cell * SlingshotPhysicsLook.PageScale;
            SlingshotPhysicsArt.SunShadow(p, r.Sling.CenterX - (0.65f * stand), SlingshotPhysicsLook.Floor(r), 0.62f * stand);
            string name = SlingshotPhysicsSession.TwigSlingFrame(frame);
            Box box = SlingshotPhysicsLook.TwigFrameBox(r, twig, 0f);
            p.PushRotate(Way.Strain(times, t), box.CenterX, SlingshotPhysicsLook.Floor(r));
            p.Sprite(name, box);
            SlingshotPassagePose acorn = Way.InPouch(times, t, frame, box);
            if (acorn.Shows && p.SpriteSize(name) is (int w, int h))
            {
                // It lies in the pouch: the pouch's front, from its lip down, over it again.
                LayWhole(p, PassageAcorn, Way.AcornSide, Way.AcornSide, acorn);
                (float x, float lip) = Way.Cup(frame);
                float k = w / TwigSlingAnimation.CanvasWidth, side = Way.CupAcorn * 0.55f;
                Box front = new Box((x - side) * k, (lip - 4f) * k, (x + side) * k, (lip + Way.CupAcorn) * k);
                p.SpritePart(name, front, new Box(box.Left + (front.Left * box.Width / w), box.Top + (front.Top * box.Height / h), box.Left + (front.Right * box.Width / w), box.Top + (front.Bottom * box.Height / h)));
            }

            p.PopTransform();
        }

        // ---- The bar and the rewards ----------------------------------------------------------------------------------------------

        /// <summary>The light behind the bar: on the checkpoint as the last reward lands in it, with its glints, and on the next one as its rewards fly in off the target.</summary>
        private static void SpotLights(IPainter p, SlingshotRegions r, SlingshotPhysicsSession s, PassageShow show, float t)
        {
            SlingshotPassageScene scene = show.Scene;
            (float scale, float alpha) = Way.LandLight(show.Times, t, behind: true);
            Light(p, scene.SpotX, scene.SpotY, scale * scene.SpotSize, alpha);
            float glow = Way.NextSpot(show.Times, t).Glow;
            if (glow > 0f)
            {
                Box next = NextSpot(r, s, show, t);
                Light(p, next.CenterX, next.CenterY, 1.75f * next.Width, glow);
            }

            for (int i = 0; i < Way.Glints; i++)
            {
                LayGlint(p, Way.LandGlint(scene, show.Times, t, i));
            }
        }

        /// <summary>A soft round light as wide as <paramref name="size"/> of the pictures a checkpoint's 136 px were made for.</summary>
        private static void Light(IPainter p, float x, float y, float size, float alpha) => Lay(p, Cells.Glow, new SlingshotPassagePose(x, y, size / 136f, size / 136f, 0f, alpha));

        /// <summary>Where the next table's checkpoint is on the bar now: a step, or the chest at its end.</summary>
        private static Box NextSpot(SlingshotRegions r, SlingshotPhysicsSession s, PassageShow show, float t)
        {
            ProgressBarParts bar = ProgressBarLook.Parts(r.Bar);
            SlingshotPhysicsCheckpoints all = s.Checkpoints;
            return show.From + 1 >= all.Track.Final ? bar.Final : Box.FromCenter(bar.X(all.At(show.From + 1, Offset(all, show.From, show.Times, t))), r.Bar.CenterY, bar.Checkpoint, bar.Checkpoint);
        }

        private static float Offset(SlingshotPhysicsCheckpoints all, int from, SlingshotPassageTimes times, float t) => Way.Mix(all.First(from), all.First(from + 1), Way.Scroll(times, t));

        /// <summary>
        /// The bar's state in the passage at <paramref name="t"/>: the checkpoint is reached as the last won reward lands in it, whatever its fill does; the
        /// plaque turns over, and the window scrolls on by one behind the falling target.
        /// </summary>
        internal static ProgressBarState PassageBar(SlingshotPhysicsSession s, float t, float now)
        {
            SlingshotPhysicsCheckpoints bar = s.Checkpoints;
            SlingshotPassageTimes times = s.PassageTimes;
            int from = s.PassageFrom;
            bool landed = Way.Landed(times, t);
            float filled = s.Fill.Shown(from + 1f, now);
            (float wide, float tall, bool next) = Way.StageTurn(times, t);
            return new ProgressBarState
            {
                Track = bar.Track,
                Label = ProgressLabel.Plaque,
                Text = StageText(next ? from + 1 : from, bar.Count),
                TextScaleX = wide,
                TextScaleY = tall,
                Progress = landed ? Math.Max(filled, from + 1f) : Math.Min(filled, from + 0.999f),
                Offset = Offset(bar, from, times, t),
                CheckScale = landed ? Way.Check(times, t) : 1f,
            };
        }

        /// <summary>The bar in the passage (<see cref="PassageBar(SlingshotPhysicsSession, float, float)"/>), the checkpoint the rewards land in drawn as it takes them, the next one knocked by those that fly into it from the target.</summary>
        private static void PassageBar(IPainter p, SlingshotRegions r, SlingshotPhysicsSession s, PassageShow show, float t, float now)
        {
            SlingshotPhysicsCheckpoints bar = s.Checkpoints;
            int from = show.From;
            ProgressBarState state = PassageBar(s, t, now);
            p.Mark("ui.minigame.progress");
            ProgressBars.Draw(p, r.Bar, state, "ui.minigame.progress", (pp, k, box) =>
            {
                if (k == from)
                {
                    WonSpot(pp, s, show, bar.All[k], box, t);
                }
                else if (k == from + 1)
                {
                    (float scale, float glow) = Way.NextSpot(show.Times, t);
                    Light(pp, box.CenterX, box.CenterY + (6f * show.Unit), 0.80f * box.Width, glow);
                    pp.PushTransform(0f, 0f, scale, box.CenterX, box.CenterY);
                    Checkpoint(pp, bar.All[k], box, false, s.Chest);
                    pp.PopTransform();
                }
                else
                {
                    Checkpoint(pp, bar.All[k], box, k < state.Reached, s.Chest);
                }
            });
        }

        /// <summary>The checkpoint the won rewards land in: dim while they fly, knocked by each, its count gone as the first comes and "+4" ticking down with every other one.</summary>
        private static void WonSpot(IPainter p, SlingshotPhysicsSession s, PassageShow show, SlingshotCheckpoint checkpoint, Box box, float t)
        {
            (float scale, float light) = Way.LandLight(show.Times, t, behind: false);
            Light(p, box.CenterX, box.CenterY, scale * box.Width, light);
            (float alpha, float x, float y, float count) = Way.Spot(show.Times, t);
            p.Mark("ui.minigame.checkpoint");
            p.PushAlpha(alpha);
            p.PushSquash(x, y, box.CenterX, box.CenterY);
            Checkpoint(p, checkpoint, box, reached: true, s.Chest);
            if (count > 0.02f && !checkpoint.Chest)
            {
                p.PushSquash(count, count, box.CenterX, box.Bottom - (box.Height * CountAt));
                Count(p, box, CountText(checkpoint.Reward));
                p.PopTransform();
            }

            if (!checkpoint.Chest)
            {
                More(p, box, checkpoint.Reward.All.Count - Math.Max(1, show.Times.LandedBy(t)));
            }

            p.PopTransform();
            p.PopAlpha();
        }

        /// <summary>The rewards the table gave, on their way into their checkpoint, the first one in front.</summary>
        private static void WonRewards(IPainter p, PassageShow show, float t)
        {
            Lay(p, Cells.Glow, Way.WonLight(show.Scene, show.Times, t));
            for (int i = 0; i < Way.Glints; i++)
            {
                LayGlint(p, Way.WonGlint(show.Scene, t, i));
            }

            for (int i = show.Won.Count - 1; i >= 0; i--)
            {
                SlingshotPassagePose at = Way.Won(show.Scene, show.Times, t, i);
                if (!at.Shows)
                {
                    continue;
                }

                p.Mark("ui.minigame.slingshot.passage.reward");
                Begin(p, at);
                Reward(p, show.Won[i], show.WonCounts[i], at.X, at.Y, Way.Place(i, show.Won.Count).Size, Way.FlyingCount(Way.WonWay(show.Times, t, i)));
                End(p, at);
            }
        }

        /// <summary>The next rewards on their way from the target's board, which turns over once the last one is off it, up to their checkpoint on the bar, the first one in front.</summary>
        private static void NextRewards(IPainter p, SlingshotRegions r, SlingshotPhysicsSession s, PassageShow show, float t)
        {
            if (t < show.Times.LiftAt || t >= show.Times.FliesInAt(show.Next.Count - 1))
            {
                return;
            }

            Box spot = NextSpot(r, s, show, t);
            for (int i = show.Next.Count - 1; i >= 0; i--)
            {
                SlingshotPassagePose at = Way.Fly(show.Scene, show.Times, t, i, spot.CenterX, spot.CenterY, spot.Width);
                if (at.Shows)
                {
                    p.Mark("ui.minigame.slingshot.passage.reward");
                    Begin(p, at);
                    Reward(p, show.Next[i], show.NextCounts[i], at.X, at.Y, Way.Place(i, show.Next.Count).Size, Way.FlyingCount(Way.FlyWay(show.Times, t, i)));
                    End(p, at);
                }
            }
        }

        /// <summary>A reward's icon <paramref name="size"/> px big with its count over its foot, <paramref name="counted"/> of its size, under the painter's transform; a chest is the closed one.</summary>
        private static void Reward(IPainter p, SlingshotStage reward, string count, float x, float y, float size, float counted)
        {
            RewardIcon(p, reward, x, y, size);
            if (counted <= 0.03f)
            {
                return;
            }

            float foot = y + Way.Count(size).Down;
            p.PushSquash(counted, counted, x, foot);
            RewardCount(p, count, x, y, size);
            p.PopTransform();
        }

        private static void RewardIcon(IPainter p, SlingshotStage reward, float x, float y, float size)
        {
            if (reward.Reward == SlingshotRewardKind.Chest && p.SpriteSize(PassageChest) is (int w, int h))
            {
                float wide = size * 1.16f;
                p.Sprite(PassageChest, Box.FromCenter(x, y, wide, wide * h / Math.Max(1, w)));
                return;
            }

            SlingshotScreen.RewardIcon(p, reward, Box.FromCenter(x, y, size, size));
        }

        private static void RewardCount(IPainter p, string count, float x, float y, float size)
        {
            if (count.Length == 0)
            {
                return;
            }

            (float down, float letters, float widest) = Way.Count(size);
            p.Mark("font.shop");
            p.Text(count, x, y + down, OfferLook.CountType, PassageLetters.FillTop, widest, letters / p.U(OfferLook.CountType.Size), PassageLetters);
        }

        // ---- The target ---------------------------------------------------------------------------------------------------------------

        /// <summary>The target on its ropes: its boards, the middle one with "Next reward" and the rewards or its eye, and the sign.</summary>
        private static void Target(IPainter p, PassageShow show, float t)
        {
            SlingshotPassageScene scene = show.Scene;
            SlingshotPassageTimes times = show.Times;
            if (!Way.Hangs(times, t))
            {
                return;
            }

            p.Mark("ui.minigame.slingshot.passage.target");
            Lay(p, Cells.Target, Way.Target(scene, times, t));
            SlingshotPassagePose middle = Way.Middle(scene, times, t, out bool eye);
            Lay(p, Cells.Shade, Way.MiddleShade(scene, times, t));
            Edge(p, middle, Way.Body(times, t) * scene.K);
            Lay(p, eye ? Cells.Eye : Cells.Reward, middle);
            if (!eye)
            {
                Begin(p, middle);
                int count = show.Next.Count;
                show.Words.Lay(p, middle.X, middle.Y + Way.Words(count).Y);
                (float wide, float tall, float turn) = Way.Reward(times, t);
                float rewards = Way.RewardsY(count);
                for (int i = 0; i < count; i++)
                {
                    (float x, float y, float size) = Way.Place(i, count);
                    Lay(p, Cells.Ground, new SlingshotPassagePose(middle.X + x, middle.Y + rewards + y + (size * 0.46f), size / 320f, size / 1100f, 0f, 0.55f * (1f - Way.Clamp(Way.FlyWay(times, t, i) * 4f))));
                }

                // The icons, then every count: none lies under the next reward's icon. Once they lift off they are NextRewards', on their way to the bar.
                for (int pass = 0; pass < 2 && t < times.LiftAt; pass++)
                {
                    for (int i = 0; i < count; i++)
                    {
                        (float x, float y, float size) = Way.Place(i, count);
                        x += middle.X;
                        y += middle.Y + rewards;
                        p.PushRotate(turn, x, y);
                        p.PushSquash(wide, tall, x, y);
                        if (pass == 0)
                        {
                            RewardIcon(p, show.Next[i], x, y, size);
                        }
                        else
                        {
                            RewardCount(p, show.NextCounts[i], x, y, size);
                        }

                        p.PopTransform();
                        p.PopTransform();
                    }
                }

                End(p, middle);
                for (int i = 0; i < Way.BoardGlints; i++)
                {
                    LayGlint(p, Way.BoardGlint(scene, times, t, i));
                }
            }

            Sign(p, show, t);
            Lay(p, Cells.Crack, Way.Cracks(scene, times, t));
        }

        /// <summary>The wooden edge of the target's middle board as it turns, <paramref name="body"/> px of it over (below 0) or under its face: a stack of the board's outline, darker away from the face, so a still frame shows a board and not a flat oval.</summary>
        private static void Edge(IPainter p, SlingshotPassagePose face, float body)
        {
            if (!face.Shows || Math.Abs(body) < 0.5f)
            {
                return;
            }

            float radius = Cells.Rim * face.ScaleX;
            int layers = Math.Max(2, (int)Math.Ceiling(Math.Abs(body) / 3f));
            Turn(p, face);
            for (int i = layers; i >= 0; i--)
            {
                float y = face.Y + (body * i / layers);
                p.PushSquash(1f, face.ScaleY / face.ScaleX, face.X, y);
                p.FillCircle(face.X, y, radius, i == layers ? C.WoodDark : C.WoodDarkTop.Mix(C.ButtonOrange, 0.42f * (1f - ((float)i / layers))));
                p.PopTransform();
            }

            Unturn(p, face);
        }

        /// <summary>The two ropes, up past the screen's top, behind the header.</summary>
        private static void Ropes(IPainter p, PassageShow show, float t)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                SlingshotPassagePose rope = Way.Rope(show.Scene, show.Times, t, side);
                if (!rope.Shows)
                {
                    return;
                }

                // Its picture lies on its side, its lower end at the right: turned to hang, one length over another.
                float length = Cells.Rope.Source.Width * rope.ScaleX, lean = (float)Math.Sin(rope.Turn * Math.PI / 180.0);
                for (float up = 0f; rope.Y - up > 0f; up += length)
                {
                    Lay(p, Cells.Rope, new SlingshotPassagePose(rope.X + (lean * up), rope.Y - up, rope.ScaleX, rope.ScaleY, rope.Turn + 90f), ax: 1f);
                }
            }
        }

        /// <summary>The next table's number on the owner's flowered plank.</summary>
        private static void Sign(IPainter p, PassageShow show, float t)
        {
            SlingshotPassagePose sign = Way.Sign(show.Scene, show.Times, t);
            if (!sign.Shows)
            {
                return;
            }

            (int w, int h) = p.SpriteSize(PassageSign) ?? (1061, 255);
            LayWhole(p, PassageSign, Way.SignWidth, Way.SignWidth * h / Math.Max(1, w), sign);
            Begin(p, sign);
            show.Number.Lay(p, sign.X, sign.Y + Way.SignWordsY);
            End(p, sign);
        }

        /// <summary>The target breaking: dust from its joints, its boards aside and down, the sign springing up on its ropes, the eye's halves, splinters.</summary>
        private static void Burst(IPainter p, PassageShow show, float t)
        {
            SlingshotPassageScene scene = show.Scene;
            SlingshotPassageTimes times = show.Times;
            if (!Way.Bursts(times, t))
            {
                Splinters();
                return;
            }

            p.Mark("ui.minigame.slingshot.passage.burst");
            for (int i = 0; i < Way.BurstPuffs; i++)
            {
                Lay(p, Cells.Puffs[i % Cells.Puffs.Length], Way.BurstPuff(scene, times, t, i));
            }

            for (int i = 0; i < Way.BrokenPieces; i++)
            {
                if (i == Way.BrokenBoards)
                {
                    Sign(p, show, t);
                }

                Lay(p, Way.BrokenCell(i), Way.BrokenPiece(scene, times, t, i));
            }

            Splinters();

            void Splinters()
            {
                for (int i = 0; i < Way.Splinters; i++)
                {
                    Lay(p, Cells.Chips[i % Cells.Chips.Length], Way.Splinter(scene, times, t, i));
                }
            }
        }

        // ---- Laying a picture at its pose -----------------------------------------------------------------------------------------------

        /// <summary>A cell of the passage's pictures with the point (<paramref name="ax"/>, <paramref name="ay"/>), shares of it, at the pose's place; a scale below 0 mirrors it.</summary>
        private static void Lay(IPainter p, SlingshotPassageCell cell, SlingshotPassagePose at, float ax = 0.5f, float ay = 0.5f)
        {
            if (!at.Shows)
            {
                return;
            }

            float w = cell.Source.Width * cell.Scale * Math.Abs(at.ScaleX), h = cell.Source.Height * cell.Scale * at.ScaleY;
            Turn(p, at);
            if (at.ScaleX < 0f)
            {
                p.PushSquash(-1f, 1f, at.X, at.Y);
            }

            p.SpritePart(PassagePictures[cell.Picture], cell.Source, new Box(at.X - (w * ax), at.Y - (h * ay), at.X + (w * (1f - ax)), at.Y + (h * (1f - ay))));
            if (at.ScaleX < 0f)
            {
                p.PopTransform();
            }

            Unturn(p, at);
        }

        /// <summary>The digging sheet's glint, the game's sparkle, as big as the passage counts them: 256 px across at scale 1.</summary>
        private static void LayGlint(IPainter p, SlingshotPassagePose at)
        {
            if (!at.Shows)
            {
                return;
            }

            float size = SprigGardenDigSheet.Glint.Width * at.ScaleX * (256f / 60f);
            Turn(p, at);
            p.SpritePart(SprigGardenScreen.DigSheet, SprigGardenDigSheet.Glint, Box.FromCenter(at.X, at.Y, size, size));
            Unturn(p, at);
        }

        /// <summary>A whole picture <paramref name="width"/> × <paramref name="height"/> px at scale 1, its middle at the pose's place.</summary>
        private static void LayWhole(IPainter p, string name, float width, float height, SlingshotPassagePose at)
        {
            if (!at.Shows || !p.HasSprite(name))
            {
                return;
            }

            Turn(p, at);
            p.Sprite(name, Box.FromCenter(at.X, at.Y, width * at.ScaleX, height * at.ScaleY));
            Unturn(p, at);
        }

        /// <summary>The pose's alpha, turn and scale about its place on the painter, until <see cref="End(IPainter, SlingshotPassagePose)"/>.</summary>
        private static void Begin(IPainter p, SlingshotPassagePose at)
        {
            Turn(p, at);
            p.PushSquash(at.ScaleX, at.ScaleY, at.X, at.Y);
        }

        private static void End(IPainter p, SlingshotPassagePose at)
        {
            p.PopTransform();
            Unturn(p, at);
        }

        private static void Turn(IPainter p, SlingshotPassagePose at)
        {
            if (at.Alpha < 1f)
            {
                p.PushAlpha(at.Alpha);
            }

            if (at.Turn != 0f)
            {
                p.PushRotate(at.Turn, at.X, at.Y);
            }
        }

        private static void Unturn(IPainter p, SlingshotPassagePose at)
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
