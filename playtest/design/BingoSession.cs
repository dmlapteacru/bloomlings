using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Economy;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Rounds;

namespace Bloomlings.Playtest.Design
{
    /// <summary>What is Summer Bingo's own (the owner's word of 2026-12-26, "делаем лото"): its plan, its names, its pictures.</summary>
    public static class BingoEvent
    {
        /// <summary>The <c>"page"</c> its series names in <c>content/events/events.json</c>.</summary>
        public const string Page = "summer_bingo";

        public const string FileName = "summer-bingo.txt", StatsSet = "summerbingo", BubblePicture = "bubble-summer-fest";

        /// <summary>The page's backgrounds, the owner's two summer scenes softened (<c>tools/summer-bingo</c>): the shore behind the first two cards, the meadow behind the others.</summary>
        public static readonly string[] Backgrounds = { PainterBase.DecorPrefix + "summerbingo-beach.jpg", PainterBase.DecorPrefix + "summerbingo-meadow.jpg" };

        public static BingoPlan Plan => BingoPlans.SummerFest;

        /// <summary>The picture on each card's tab.</summary>
        public static readonly string[] Emblems = { "P9104", "P9003", "P9111", "P9017" };

        private static readonly string[] s_names = { "summerbingo.card1", "summerbingo.card2", "summerbingo.card3", "summerbingo.card4" };

        public static string CardName(int card) => PlaytestText.T(s_names[card]);
    }

    /// <summary>A level's picture as the bingo shows it: its cubes, its colours, whether its level is Hard and how long it takes.</summary>
    internal sealed class BingoPicture
    {
        private readonly Rgba?[] _colors = new Rgba?[128];

        public BingoPicture(RoundPicture picture, IReadOnlyDictionary<char, string>? palette, bool hard)
        {
            Rows = picture.RowsTopFirst;
            Width = picture.Width;
            Height = picture.Height;
            Hard = hard;
            Length = BingoLook.Length(picture.Width * picture.Height);
            foreach (RoundMaterial material in RoundMaterial.All)
            {
                if (material.Code < _colors.Length)
                {
                    _colors[material.Code] = Rgba.FromHex(palette != null && palette.TryGetValue(material.Code, out string? hex) ? hex : material.ColorHex);
                }
            }

            string key = "bingo." + picture.Id;
            (Key, PaleKey) = (key, key + ".pale");
            Render = (w, h) => UiRaster.CubePicture(w, h, Rows, Of, false, DesignTokens.Colors.BingoPaper);
            RenderPale = (w, h) => UiRaster.CubePicture(w, h, Rows, Of, true, DesignTokens.Colors.BingoPaper);
        }

        private Rgba? Of(char code) => code < _colors.Length ? _colors[code] : null;

        public IReadOnlyList<string> Rows { get; }

        public int Width { get; }

        public int Height { get; }

        public bool Hard { get; }

        public BingoLength Length { get; }

        /// <summary>The painter's keys of its coloured picture and of its pencil drawing, and what makes them.</summary>
        public string Key { get; }

        public string PaleKey { get; }

        public Func<int, int, byte[]> Render { get; }

        public Func<int, int, byte[]> RenderPale { get; }
    }

    /// <summary>
    /// The bingo event as it is played (<see cref="BingoGame"/>), kept in its file of the data folder (<see cref="EventFile"/>), its lines, cards and grand prize paid once each
    /// (<see cref="BingoRewards"/>), and what the page shows of it: a won picture taking its colours and flying into its cell, the lines it closes, a full card's
    /// chest, the next card coming in, a picture tapped, the grand prize. What was won is paid before its show: leaving, skipping or closing the
    /// app loses only the animation, and a win not shown yet plays on the next open.
    /// </summary>
    public sealed class BingoSession : IEventPage
    {
        /// <summary>A moment that has not come.</summary>
        public const float Never = float.MinValue;

        private readonly string? _folder;
        private readonly BingoRewards _rewards = new BingoRewards();
        private readonly int[] _levels;
        private readonly Dictionary<int, int> _cells = new Dictionary<int, int>();
        private readonly BingoPicture?[] _pictures;
        private DesignApp? _app;

        /// <summary>Whether the state in memory is newer than the file (a write that failed is made again with the next one, and as the page opens).</summary>
        private bool _unwritten;

        private int _timerSeconds = -1;
        private string _timerText = string.Empty;
        private readonly CachedText _sign = new CachedText("summerbingo.sign");

        /// <summary>The event on its series <paramref name="pack"/>, its state read from its file in <paramref name="folder"/> (null: kept in memory only).</summary>
        public BingoSession(EventPack pack, string? folder)
        {
            Pack = pack;
            _folder = folder;
            _levels = Levels(pack) ?? throw new ArgumentException("The series has a level for every picture of the cards.", nameof(pack));
            _pictures = new BingoPicture?[_levels.Length];
            for (int i = 0; i < _levels.Length; i++)
            {
                _cells[_levels[i]] = i;
            }

            Game = BingoGame.Parse(Plan, EventFile.Read(folder, BingoEvent.FileName, lines => BingoGame.Parse(Plan, lines) != null)) ?? new BingoGame(Plan, string.Empty);
            View = Game.Card;
            CloseTip = () => Tip.Close(Clock);
            _pick = new Action?[Plan.Total];
            _go = new Action?[Plan.Cards];
            Prizes = new IReadOnlyList<SlingshotStage>[Plan.Prizes.Count];
            for (int k = 0; k < Prizes.Length; k++)
            {
                Prizes[k] = BingoLook.Rewards(Plan.Prizes[k]);
            }
        }

        /// <summary>Whether <paramref name="pack"/> has a level for every picture of the cards.</summary>
        public static bool Fits(EventPack pack) => Levels(pack) != null;

        /// <summary>Each cell's level (1-based) by its picture's code, or null when one is missing.</summary>
        private static int[]? Levels(EventPack pack)
        {
            BingoPlan plan = BingoEvent.Plan;
            var levels = new int[plan.Total];
            int found = 0;
            for (int n = 1; n <= pack.Rounds.LevelCount; n++)
            {
                int cell = plan.CellOf(pack.Rounds.Listed(n).PictureId);
                if (cell >= 0 && levels[cell] == 0)
                {
                    levels[cell] = n;
                    found++;
                }
            }

            return found == plan.Total ? levels : null;
        }

        public BingoPlan Plan => BingoEvent.Plan;

        public EventPack Pack { get; }

        public BingoGame Game { get; private set; }

        /// <summary>What each prize holds, as the chests and the bars show rewards.</summary>
        internal IReadOnlyList<SlingshotStage>[] Prizes { get; }

        /// <summary>The level (1-based) of the picture in <paramref name="cell"/>.</summary>
        public int LevelOf(int cell) => _levels[cell];

        /// <summary>The cell of level <paramref name="level"/>, or −1.</summary>
        public int CellOf(int level) => _cells.TryGetValue(level, out int cell) ? cell : -1;

        /// <summary>The picture in <paramref name="cell"/>, read from the pack on first use.</summary>
        internal BingoPicture PictureOf(int cell)
        {
            if (_pictures[cell] == null)
            {
                RoundLevel level = Pack.Rounds.GetLevel(_levels[cell]);
                RoundPicture picture = Pack.Rounds.GetPicture(level).Recolored(level.Recolor);
                _pictures[cell] = new BingoPicture(picture, Pack.PaletteOf(picture.Id), Pack.Rounds.Listed(_levels[cell]).Class != RoundClass.Normal);
            }

            return _pictures[cell]!;
        }

        // ---- What the page shows ---------------------------------------------------------------------------------------------

        /// <summary>The app's clock as the page last had it, and when the page last opened.</summary>
        public float Clock { get; private set; }

        public float OpenedAt { get; private set; }

        /// <summary>The card in view, the one it took the place of and when (<see cref="BingoLook.Slide"/>), and whether it came from the right.</summary>
        public int View { get; private set; }

        public int SlideFrom { get; private set; } = -1;

        public float SlideAt { get; private set; } = Never;

        public bool SlideForward { get; private set; }

        /// <summary>The picture whose win shows now (−1: none) and when the page came back with it.</summary>
        public int WonCell { get; private set; } = -1;

        public float WonAt { get; private set; } = Never;

        /// <summary>The prizes of the lines it closed, by their numbers in the plan, and whether it filled its card.</summary>
        public IReadOnlyList<int> ClosedLines => _closed;

        private readonly List<int> _closed = new List<int>();

        public bool ClosedCard { get; private set; }

        /// <summary>The picture tapped forward (−1: none), when, and when it was let go.</summary>
        public int Picked { get; private set; } = -1;

        public float PickedAt { get; private set; } = Never;

        public float LetGoAt { get; private set; } = Never;

        /// <summary>The tooltip open: a line's prize (0–7), the card's chest (8) or the grand one (9).</summary>
        public RewardTip Tip { get; } = new RewardTip();

        public const int GrandTip = BingoPlan.CardPrizes;

        internal Action CloseTip { get; }

        private readonly Action?[] _pick, _go, _tips = new Action?[GrandTip + 1];

        /// <summary>The tap on the picture in <paramref name="cell"/> and on card <paramref name="card"/>'s tab, each made once.</summary>
        internal Action PickCell(int cell) => _pick[cell] ??= () =>
        {
            _app?.Sound.Play(Bloomlings.Client.Services.Feedback.SoundCue.Click);
            Pick(cell, Clock);
        };

        /// <summary>The tap on a line's prize, on the card's chest or on the grand one: its tooltip.</summary>
        internal Action TapPrize(int tip) => _tips[tip] ??= () =>
        {
            _app?.Sound.Play(Bloomlings.Client.Services.Feedback.SoundCue.Click);
            Tip.Tap(tip, Clock);
        };

        internal Action GoTo(int card) => _go[card] ??= () => Go(card, Clock);

        /// <summary>The chests' shows on <see cref="Show"/>: a full card's opening over it, and the grand prize's.</summary>
        public ChestEnd Chest { get; } = new ChestEnd(ChestPlan.Bingo);

        /// <summary>The page's clock for the chests' shows: never negative, whenever the page opened.</summary>
        public float Show(float now) => now - OpenedAt + 100f;

        /// <summary>When the grand prize was collected and when a write last failed, or <see cref="Never"/>.</summary>
        public float CollectedAt { get; private set; } = Never;

        public float FailedAt { get; private set; } = Never;

        /// <summary>When the first avatar was picked while the page is open: Collect comes up then.</summary>
        public float ChosenAt { get; private set; } = Never;

        /// <summary>Whether the page has shown a whole frame since it opened (<see cref="TrailSession"/>'s rule): from then on it is never held.</summary>
        internal bool Whole { get; private set; }

        private float _drawnAt = float.NaN;

        /// <summary>How many parts of what it may show later were made ahead since it opened.</summary>
        internal int Warmed { get; set; }

        /// <summary>The preview's broken disk: every write of the event's file fails while it is on.</summary>
        public bool FailWrites { get; set; }

        /// <summary>Whether its bubble calls: the grand prize waits to be collected.</summary>
        public bool Calling => Game.Grand.Waiting;

        public void Attach(DesignApp app)
        {
            _app = app;
            Ensure();
        }

        /// <summary>The state of the player whose save is loaded: another's is never taken over; a grand prize collected just before the app was closed is completed.</summary>
        public void Ensure()
        {
            if (_app == null)
            {
                return;
            }

            BingoGame game = Game.For(_app.Meta.Save.LocalPlayerId);
            if (game != Game)
            {
                Game = game;
                Forget();
            }

            if (_rewards.Reconcile(Game, _app.Meta.Events))
            {
                Save();
            }
        }

        /// <summary>What the page was showing, forgotten.</summary>
        private void Forget()
        {
            View = Game.Card;
            SlideFrom = -1;
            SlideAt = Never;
            WonCell = -1;
            WonAt = Never;
            _closed.Clear();
            ClosedCard = false;
            Picked = -1;
            PickedAt = Never;
            LetGoAt = Never;
            CollectedAt = Never;
            FailedAt = Never;
            ChosenAt = Never;
            StopDraw();
            Chest.Reset();
            Tip.Reset();
        }

        /// <summary>Opened from Home or back from a level: a win not shown yet plays, else the card last looked at stands there.</summary>
        public void Opened(float now)
        {
            Ensure();
            if (_unwritten)
            {
                Save();
            }

            CreditReached();
            Clock = now;
            OpenedAt = now;
            Whole = false;
            _drawnAt = float.NaN;
            Warmed = 0;
            Forget();
            if (Game.Unseen)
            {
                ShowWin(Game.FirstUnseen, now);
            }
            else if (Game.Grand.State == MakeoverFinale.Opened)
            {
                Chest.Resume(Show(now));
            }
            else if (Game.Grand.State == MakeoverFinale.Closed)
            {
                Chest.Start(Show(now) + GrandDelay);
            }
        }

        /// <summary>How long the page stands before the grand chest leaves its place, opened from Home.</summary>
        private const float GrandDelay = 0.6f;

        private void ShowWin(int cell, float now)
        {
            int card = cell / BingoPlan.Cells;
            WonCell = cell;
            WonAt = now;
            View = card;
            SlideFrom = -1;
            _closed.Clear();
            for (int line = 0; line < BingoPlan.Lines; line++)
            {
                int prize = BingoPlan.PrizeOf(card, line);
                if (Game.Reached(prize) && !Game.Reached(prize, shown: true))
                {
                    _closed.Add(prize);
                }
            }

            int full = BingoPlan.PrizeOf(card, BingoPlan.Lines);
            ClosedCard = Game.Reached(full) && !Game.Reached(full, shown: true);
            if (ClosedCard)
            {
                Chest.Leaves(Show(now) + BingoLook.ChestAt);
            }
        }

        /// <summary>The seconds since the page came back with the win shown now (−1: none shows).</summary>
        public float Since(float now) => WonCell < 0 ? -1f : now - WonAt;

        /// <summary>Whether the picture in <paramref name="cell"/> stands in its cell in its colours at <paramref name="now"/>: one won now only once it has landed.</summary>
        public bool Shown(int cell, float now) => Game.Won(cell) && (cell != WonCell || Since(now) >= BingoLook.Land);

        /// <summary>The pictures of <paramref name="card"/> the page counts at <paramref name="now"/>.</summary>
        public int Counted(int card, float now) => Game.Count(card) - (WonCell >= 0 && WonCell / BingoPlan.Cells == card && Since(now) < BingoLook.Land ? 1 : 0);

        /// <summary>Whether prize <paramref name="prize"/> counts as won at <paramref name="now"/>: one won now only once its show gets there (a line's as it leaves its place, the card's as its chest does).</summary>
        public bool Taken(int prize, float now) => Game.Reached(prize)
            && (!_closed.Contains(prize) || Since(now) >= BingoLook.PrizeAt)
            && (!ClosedCard || prize != BingoPlan.PrizeOf(WonCell / BingoPlan.Cells, BingoPlan.Lines) || Since(now) >= BingoLook.ChestAt);

        /// <summary>Whether the page takes taps on its cards at <paramref name="now"/>: not while a win flies in or the draw runs, nor once the grand chest is about to leap.</summary>
        public bool Free(float now) => Drawn.Count == 0 && Game.Grand.State != MakeoverFinale.Closed && (WonCell < 0 || Since(now) >= BingoLook.FreeAt(ClosedCard));

        /// <summary>Whether nothing on the page moves at <paramref name="now"/>: the host may draw it at the calm rate.</summary>
        public bool Resting(float now) => WonCell < 0 && Drawn.Count == 0 && !Game.Grand.Waiting && Leaving(now) >= 1f && now - OpenedAt > 1f && now - SlideAt > BingoLook.SlideFor + 0.1f
            && (Picked < 0 || (LetGoAt == Never && now - PickedAt > 1f)) && (Tip.Shown < 0 || now - Tip.At > 0.5f) && (Tip.Gone < 0 || now - Tip.GoneAt > 0.3f);

        /// <summary>The system back: the draw, a tooltip or the picture in front goes first; false when there is none, and the page closes.</summary>
        public bool Back(float now)
        {
            if (Drawn.Count > 0)
            {
                StopDraw();
                return true;
            }

            if (Tip.Shown >= 0)
            {
                Tip.Close(now);
                return true;
            }

            if (Picked >= 0 && LetGoAt == Never)
            {
                LetGo(now);
                return true;
            }

            return false;
        }

        /// <summary>Whether the grand prize's show lies over the page.</summary>
        public bool GrandOn(float now) => (Game.Grand.Waiting && Chest.Runs(Show(now))) || Leaving(now) < 1f;

        /// <summary>How far the page has come back after Collect (1: there).</summary>
        public float Leaving(float now) => CollectedAt == Never ? 1f : Motion.Span(now, CollectedAt + 0.25f, BingoLook.LeaveFor);

        // ---- What happens ----------------------------------------------------------------------------------------------------

        /// <summary>The page's clock moves on: a win's show over is written down as seen, a full card gives way to the next, the last one to the grand prize.</summary>
        internal void Tick(float now)
        {
            Whole |= now > _drawnAt;
            _drawnAt = now;
            Clock = now;
            if (Picked >= 0 && LetGoAt != Never && now - LetGoAt >= BingoLook.BackFor)
            {
                Picked = -1;
            }

            if (WonCell < 0 || Since(now) < BingoLook.ShownBy(_closed.Count, ClosedCard))
            {
                return;
            }

            bool card = ClosedCard;
            SeenAll();
            WonCell = -1;
            _closed.Clear();
            ClosedCard = false;
            if (Game.Grand.State == MakeoverFinale.Closed)
            {
                Chest.Reset();
                Chest.Start(Show(now));
            }
            else if (card && Game.NextOpen(View) is int next && next >= 0)
            {
                Go(next, now);
            }
        }

        private void SeenAll()
        {
            if (Game.Unseen)
            {
                Game.MarkSeen();
                Save();
            }
        }

        /// <summary>The page is closed or left for a level: what it was showing counts as seen, the card in view is the one it opens on.</summary>
        public void Leave()
        {
            bool looked = Game.Look(View);
            if (Game.Unseen)
            {
                SeenAll();
            }
            else if (looked)
            {
                Save();
            }
        }

        /// <summary>Another card comes in: from the right when it lies further on.</summary>
        public void Go(int card, float now)
        {
            if (card == View || card < 0 || card >= Plan.Cards)
            {
                return;
            }

            SlideFrom = View;
            SlideForward = card > View;
            SlideAt = now;
            View = card;
            Tip.Close(now);
        }

        /// <summary>A tap on a picture: it comes forward.</summary>
        public void Pick(int cell, float now)
        {
            Tip.Close(now);
            Picked = cell;
            PickedAt = now;
            LetGoAt = Never;
        }

        /// <summary>The picture in front goes back.</summary>
        public void LetGo(float now)
        {
            if (Picked >= 0 && LetGoAt == Never)
            {
                LetGoAt = now;
            }
        }

        /// <summary>The pictures the draw lights up in their order, the last the one it falls on (<see cref="BingoGame.Draw"/>); empty: none runs. And when it began.</summary>
        public IReadOnlyList<int> Drawn { get; private set; } = Array.Empty<int>();

        public float DrawnAt { get; private set; } = Never;

        /// <summary>The picture the last draw fell on: the next one falls on another.</summary>
        internal int LastDrawn { get; private set; } = -1;

        private static readonly Random s_random = new Random();

        /// <summary>The draw's chance; the preview sets its own.</summary>
        internal Func<int, int> Dice { get; set; } = s_random.Next;

        /// <summary>
        /// The green button, for a player who does not want to choose: a draw among the pictures left on the card in view (or on the next one that has any, once it is there); its
        /// level starts as the draw ends (<see cref="TakeDrawn"/>).
        /// </summary>
        public void PickForMe(float now)
        {
            int card = Game.Count(View) < BingoPlan.Cells ? View : Game.NextOpen(View);
            if (card < 0)
            {
                return;
            }

            DrawnAt = card == View ? now : now + BingoLook.SlideFor;
            Go(card, now);
            Tip.Close(now);
            Drawn = Game.Draw(card, BingoLook.DrawSteps, Dice, LastDrawn);
        }

        private bool _taken;

        /// <summary>The picture whose level starts now, the draw over at <paramref name="now"/>, once; −1 while none is due. It stays lit until the page is left (<see cref="StopDraw"/>).</summary>
        internal int TakeDrawn(float now)
        {
            if (Drawn.Count == 0 || _taken || now - DrawnAt < BingoLook.DrawEnds(Drawn.Count))
            {
                return -1;
            }

            _taken = true;
            LastDrawn = Drawn[Drawn.Count - 1];
            return LastDrawn;
        }

        internal void StopDraw()
        {
            _taken = false;
            Drawn = Array.Empty<int>();
            DrawnAt = Never;
        }

        public bool Won(int level)
        {
            Ensure();
            if (!Game.Win(CellOf(level)))
            {
                return false;
            }

            Save();
            CreditReached();
            return true;
        }

        /// <summary>The test button: the picture that closes the most (<see cref="BingoGame.Suggest"/>), won at once and shown as a level's would be; every picture won, the cards from their start.</summary>
        public void Test(float now)
        {
            if (Game.Done)
            {
                if (Game.Restart())
                {
                    Save();
                    Forget();
                }

                return;
            }

            int cell = Game.Suggest(View);
            Game.MarkSeen();
            Game.Win(cell);
            Save();
            CreditReached();
            Picked = -1;
            Tip.Reset();
            ShowWin(cell, now);
        }

        /// <summary>The preview's jump: exactly the pictures in <paramref name="cells"/> won, all shown, their prizes paid as the page opens.</summary>
        public void Set(IEnumerable<int> cells, float now)
        {
            var game = new BingoGame(Plan, Game.Player);
            foreach (int cell in cells)
            {
                game.Win(cell);
            }

            game.MarkSeen();
            Game = game;
            Clock = now;
            Forget();
            Save();
        }

        private void CreditReached()
        {
            if (_app != null)
            {
                _rewards.CreditReached(Game, _app.Meta.Events);
            }
        }

        // ---- The grand prize -------------------------------------------------------------------------------------------------

        /// <summary>The tap that opens it, written before its show; false (<see cref="FailedAt"/>) when it cannot be written, and before "Tap to open" is there.</summary>
        public bool OpenGrand(float now)
        {
            float show = Show(now);
            if (Game.Grand.State != MakeoverFinale.Closed || !Chest.Runs(show) || Chest.Since(show) < ChestOpening.TapFrom || !Written(now, game => game.Open()))
            {
                return false;
            }

            Chest.Tap(show);
            return true;
        }

        /// <summary>A tap on avatar <paramref name="index"/> of the open one: picked (another until Collect) and written; not after a Collect the save refused (<see cref="BingoRewards.Pending"/>).</summary>
        public bool PickAvatar(int index)
        {
            MakeoverChest? chest = Game.Grand.Chest;
            bool first = Game.Grand.Picked < 0;
            if (chest == null || _rewards.Pending(Game) || index < 0 || index >= chest.Avatars.Count || !Written(Clock, game => game.Grand.Choose(chest.Avatars[index])))
            {
                return false;
            }

            ChosenAt = first ? Clock : ChosenAt;
            return true;
        }

        /// <summary>Whether Collect takes a tap at <paramref name="now"/>.</summary>
        public bool CanCollect(float now) => Game.Grand.CanCollect && Chest.Tau(Show(now)) >= BingoLook.CollectAt;

        /// <summary>Collect: everything it holds credited once in one save write, then it is completed. Null when it cannot be yet, or when the save could not be written: Collect stays.</summary>
        public EventCredit? Collect(float now)
        {
            if (_app == null || !CanCollect(now))
            {
                return null;
            }

            EventCredit? credit = _rewards.Collect(Game, _app.Meta.Events);
            if (credit == null)
            {
                FailedAt = now;
                return null;
            }

            CollectedAt = now;
            Save();
            return credit;
        }

        /// <summary>A change that counts only once it is written: undone, and the moment kept, when the file cannot be written.</summary>
        private bool Written(float now, Func<BingoGame, bool> change)
        {
            string[] before = Game.Format();
            if (!change(Game))
            {
                return false;
            }

            if (Save())
            {
                return true;
            }

            Game = BingoGame.Parse(Plan, before)!;
            FailedAt = now;
            return false;
        }

        private bool Save()
        {
            _unwritten = !EventFile.Write(_folder, BingoEvent.FileName, Game.Format(), FailWrites);
            return !_unwritten;
        }

        // ---- The event's page ------------------------------------------------------------------------------------------------

        string IEventPage.StatsSet => BingoEvent.StatsSet;

        /// <summary>A level's sign: its card's name and how many of its pictures are won ("Beach 9/16").</summary>
        public string Sign(int level)
        {
            int card = Math.Max(0, CellOf(level)) / BingoPlan.Cells;
            return BingoEvent.CardName(card) + " " + _sign.For(Game.Count(card), BingoPlan.Cells);
        }

        LevelReward IEventPage.Pay(int level, DifficultyClass difficulty, int boostersUsed) =>
            _app?.Meta.Events.CreditLevel(Game.Plan.EventId, level, Game.Player, Game.Run, difficulty, boostersUsed) ?? new LevelReward(0, null);

        void IEventPage.Return(DesignApp app) => app.ReturnToBingo();

        void IEventPage.Ahead(IPainter p, DesignApp app, IPictureWarmer? warmer) => BingoScreen.Ahead(p, app, this, warmer);

        /// <summary>The time left to the end of the event's window ("9d 04h").</summary>
        public string TimerText(DateTime localNow)
        {
            TimeSpan left = Plan.Window.EndsAt(localNow) - localNow;
            int seconds = (int)Math.Max(0d, Math.Min(int.MaxValue, left.TotalSeconds));
            if (seconds != _timerSeconds)
            {
                _timerSeconds = seconds;
                _timerText = OfferCatalog.TimeLeft(TimeSpan.FromSeconds(seconds));
            }

            return _timerText;
        }

        /// <summary>
        /// A session that keeps nothing, as this one will stand with the grand prize's show at <paramref name="opened"/> seconds after its tap (less than none: before it), the first
        /// avatar picked: drawn unseen for its pictures.
        /// </summary>
        internal BingoSession Rehearsal(float now, float opened)
        {
            var s = new BingoSession(Pack, null);
            s.Set(System.Linq.Enumerable.Range(0, Plan.Total), now);
            s.OpenedAt = now;
            s.Chest.Reset();
            s.Chest.Start(s.Show(now) - ChestOpening.TapFrom - 0.2f - Math.Max(0f, opened));
            if (opened < 0f)
            {
                return s;
            }

            s.Chest.Tap(s.Show(now) - opened);
            s.Game.Open();
            s.Game.Grand.Choose(Plan.Grand.Avatars[0]);
            return s;
        }
    }
}
