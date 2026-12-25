using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// One thrown net of Butterfly Catch (<see cref="ButterflyNetThrow"/>'s timeline from its tap): its shape, where it was
    /// thrown from and to (screen pixels; the point also in field units), when, what it does once it lands, and the insects
    /// under it (drawn under its mesh while they are in it). The session keeps a few, reused (a frame makes none).
    /// </summary>
    public sealed class NetShot
    {
        public NetShape Net { get; internal set; }

        /// <summary>The tray's point it leaves from and the tapped point it lands on, in screen pixels.</summary>
        public float FromX { get; internal set; }

        public float FromY { get; internal set; }

        public float X { get; internal set; }

        public float Y { get; internal set; }

        /// <summary>The tapped point in field units (the insects' coordinates).</summary>
        public float FieldX { get; internal set; }

        public float FieldY { get; internal set; }

        /// <summary>The tap, on the page's clock (<see cref="ButterflyCatchSession.Never"/> for a net not thrown).</summary>
        public float At { get; internal set; } = ButterflyCatchSession.Never;

        public NetThrowKind Kind { get; internal set; }

        /// <summary>Whether it has landed and its catch is decided (until then it flies, the insects flying on under it).</summary>
        public bool Landed { get; internal set; } = true;

        /// <summary>The butterflies it caught (they leave it one after another).</summary>
        public int Caught { get; internal set; }

        /// <summary>The insects under it at the tap (the first <see cref="Count"/>).</summary>
        public int[] Ids { get; } = new int[ButterflyMeadow.MaxButterflies + ButterflyMeadow.MaxBees];

        public int Count { get; internal set; }

        /// <summary>Its time since the tap at <paramref name="now"/>, or −1 when it is not on the page.</summary>
        public float Time(float now)
        {
            if (At == ButterflyCatchSession.Never)
            {
                return -1f;
            }

            float t = now - At;
            return t >= 0f && t < ButterflyNetThrow.EndAt(Kind, Caught) ? t : -1f;
        }
    }

    /// <summary>
    /// Butterfly Catch's game in the app's memory (<see cref="ButterflyCatchGame"/>, the rules) with its flight
    /// (<see cref="ButterflyMotion"/>, the A+ brief's) and what the page needs beside them: the nets thrown and their show
    /// (<see cref="NetShot"/>, the owner's word of 2026-12-19: a tap throws, the net flies, snaps shut on a catch, and the
    /// butterflies fly off into the progress bar), the captions, and the passage to the next meadow (the meadow left behind
    /// sliding out with its bees as the next slides in). Everything runs on the page's own clock: it stops while the page is
    /// covered (the explainer) or the app is away. Leaving the page keeps all of it (the meadow in play and the nets stay while
    /// the app runs).
    /// </summary>
    public sealed class ButterflyCatchSession
    {
        /// <summary>No time yet (the app's clock starts near 0, so −1 would be a real time).</summary>
        public const float Never = float.MinValue;

        private readonly List<int> _hits = new List<int>(16);
        private readonly List<bool> _bees = new List<bool>(16);
        private readonly List<int> _aim = new List<int>(16);
        private readonly NetShot[] _shots = { new NetShot(), new NetShot(), new NetShot(), new NetShot(), new NetShot(), new NetShot(), new NetShot(), new NetShot() };
        private int _nextShot;
        private float _lastNow = float.NaN;
        private float _clock;

        public ButterflyCatchSession()
        {
            Motion = new ButterflyMotion(Game.Insects) { Chaos = ButterflyMotion.ChaosFor(Game.Meadow, Game.Meadows.Count) };
            Drag = (phase, x, y) =>
            {
                if (phase == DragPhase.Down)
                {
                    Tap(Layout, x, y, _clock);
                }
            };
        }

        /// <summary>The meadow's touch (made once: a frame makes no delegate), on the layout last drawn (<see cref="Layout"/>).</summary>
        public Action<DragPhase, float, float> Drag { get; }

        /// <summary>The page's layout as last drawn.</summary>
        public ButterflyRegions Layout { get; set; }

        /// <summary>The bar's fill in motion (the owner's "the filling animated everywhere").</summary>
        public ProgressMotion Fill { get; } = new ProgressMotion();

        /// <summary>The last chest's opening on the page's clock (the owner's word of 2026-12-23: the chests here need an animation too): it begins with <see cref="FinalAt"/>.</summary>
        public ChestEnd Chest { get; } = new ChestEnd(ChestPlan.Butterfly);

        /// <summary>What the last meadow's chest gives.</summary>
        internal IReadOnlyList<SlingshotStage> LastGives => ChestEnd.Rewards(Game.Meadows[Game.Meadows.Count - 1].Reward);

        /// <summary>
        /// The butterflies of the meadow on that have reached the bar (caught and their flight out of the net over), worked out
        /// once a frame: the goals' count, its colour and the bar follow these, so they change as each catch arrives.
        /// </summary>
        public int Landed { get; private set; }

        /// <summary>When a caught butterfly last reached the bar (its head glows, the goal pops).</summary>
        public float ArrivedAt { get; private set; } = Never;

        /// <summary>The nets thrown (a few, reused; <see cref="NetShot.Time"/> tells which are on the page).</summary>
        public IReadOnlyList<NetShot> Shots => _shots;

        /// <summary>The last net thrown, or null.</summary>
        public NetShot? LastShot { get; private set; }

        /// <summary>The page's texts, made again only when what they say changes (a frame builds no string).</summary>
        internal readonly CachedText MeadowText = new CachedText("minigame.butterfly.meadow");

        internal readonly CachedText CountText = new CachedText("minigame.butterfly.count");

        internal readonly CachedText NetsText = new CachedText("minigame.butterfly.nets");

        internal readonly CachedText DoneText = new CachedText("minigame.butterfly.done");

        public ButterflyCatchGame Game { get; private set; } = new ButterflyCatchGame();

        /// <summary>The meadow's insects in flight.</summary>
        public ButterflyMotion Motion { get; private set; }

        /// <summary>The meadow left behind, sliding out during the passage (its bees), else null.</summary>
        public ButterflyMotion? Leaving { get; private set; }

        /// <summary>The last throw's outcome (the rules').</summary>
        public ButterflyThrowOutcome Outcome { get; private set; }

        /// <summary>When a tap found no net (the stock shakes), and the throw's caption (shown from <see cref="CaptionAt"/>).</summary>
        public float EmptyAt { get; private set; } = Never;

        public float CaptionAt { get; private set; } = Never;

        public float CaptionX { get; private set; }

        public float CaptionY { get; private set; }

        public string Caption { get; private set; } = string.Empty;

        public bool CaptionWarns { get; private set; }

        /// <summary>The passage to the next meadow (its start), the meadow it left, and the end's show (all caught).</summary>
        public float PassageAt { get; private set; } = Never;

        public int PassageFrom { get; private set; }

        public float FinalAt { get; private set; } = Never;

        /// <summary>The passage's time at <paramref name="now"/>, or −1 when none plays.</summary>
        public float Passage(float now)
        {
            if (PassageAt == Never)
            {
                return -1f;
            }

            float t = now - PassageAt;
            return t >= 0f && t < ButterflyCatchLook.PassageSeconds ? t : -1f;
        }

        /// <summary>
        /// The page's own clock in seconds: it moves only while the page runs (not under the explainer, not while the page is
        /// closed or the app away), so the nets, the captions, the passage and the end wait with the flight.
        /// </summary>
        public float Clock => _clock;

        /// <summary>
        /// Whether a tap waits: the passage, the end's show, a meadow already caught whose last catch is still on its way to the
        /// bar (the passage comes once it lands), or the last net not landed yet (the next may fly once it has).
        /// </summary>
        public bool Busy(float now) =>
            Passage(now) >= 0f || FinalAt != Never || Game.MeadowDone || (LastShot != null && now - LastShot.At < ButterflyNetThrow.NextThrowAt);

        /// <summary>Whether a net is still on the page (flying, closing, or its catch leaving it).</summary>
        public bool AnyShot(float now)
        {
            foreach (NetShot shot in _shots)
            {
                if (shot.Time(now) >= 0f)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The insects a net of <paramref name="net"/> would hold where it lands, flying straight on (<see cref="ButterflyMotion.ContainsAhead"/>).</summary>
        public IReadOnlyList<int> AimHitsAtLanding(NetShape net, float fx, float fy)
        {
            Motion.ContainsAhead(net, fx, fy, ButterflyNetThrow.FlightSeconds, _ahead);
            return _ahead;
        }

        private readonly List<int> _ahead = new List<int>();

        /// <summary>The insects a net of <paramref name="net"/> would hold at a field point now, filled into a reused list.</summary>
        public IReadOnlyList<int> AimHits(NetShape net, float fx, float fy)
        {
            Motion.Contains(net, fx, fy, _aim);
            return _aim;
        }

        /// <summary>
        /// Moves the page's clock (<see cref="Clock"/>) and the flight on by the app's time since the last frame (none while
        /// <paramref name="running"/> is false: the flight and every timer of the page stop), counts the catches that reached the
        /// bar, and runs the passage and the end once the meadow's last catch has landed and its net is gone.
        /// </summary>
        public void Advance(float appNow, bool running)
        {
            float dt = running && !float.IsNaN(_lastNow) ? Math.Max(0f, Math.Min(0.1f, appNow - _lastNow)) : 0f;
            _lastNow = appNow;
            if (!running)
            {
                return;
            }

            _clock += dt;
            float now = _clock;
            Motion.Update(dt);
            Leaving?.Update(dt);
            if (LastShot != null && !LastShot.Landed && LastShot.At != Never && now - LastShot.At >= ButterflyNetThrow.FlightSeconds)
            {
                Land(LastShot, now);
            }

            int landed = CountLanded();
            if (landed > Landed)
            {
                ArrivedAt = now;
            }

            Landed = landed;
            if (Game.MeadowDone && !Motion.AnyCaught && !AnyShot(now) && PassageAt == Never && FinalAt == Never)
            {
                if (Game.AllDone)
                {
                    FinalAt = now;
                    Chest.Start(now);
                }
                else
                {
                    PassageAt = now;
                    PassageFrom = Game.Meadow;
                    Chest.Leaves(now + ButterflyCatchLook.ChestAt);
                }
            }

            float t = Passage(now);
            if (t >= ButterflyCatchLook.PanFrom && Leaving == null && Game.Meadow == PassageFrom)
            {
                // The camera starts to pan: the next meadow is laid out and slides in; the one left (its bees) slides out.
                Leaving = Motion;
                Game.NextMeadow();
                Motion = new ButterflyMotion(Game.Insects) { Chaos = ButterflyMotion.ChaosFor(Game.Meadow, Game.Meadows.Count) };
                Landed = 0;
            }

            if (PassageAt != Never && t < 0f)
            {
                PassageAt = Never;
                Leaving = null;
            }
        }

        private int CountLanded()
        {
            int landed = 0;
            IReadOnlyList<ButterflyInsect> insects = Game.Insects;
            for (int i = 0; i < insects.Count; i++)
            {
                int id = insects[i].Id;
                if (Game.IsCaught(id) && Motion.Pose(id).State == ButterflyState.Gone)
                {
                    landed++;
                }
            }

            return landed;
        }

        /// <summary>
        /// A tap on the meadow throws the current net there at once (the owner's word of 2026-12-19: "the throw by a tap, not a
        /// hold"); a tap with no net shakes the stock. The net is spent at the tap (<see cref="ButterflyCatchGame.Release"/>) and
        /// flies down onto the point; the insects fly on meanwhile, and what it holds is decided where it lands
        /// (<see cref="Land"/>; the owner's word of 2026-12-20: "a bit of dynamics", so a throw can miss).
        /// </summary>
        public void Tap(ButterflyRegions r, float x, float y, float now)
        {
            if (!r.Meadow.Contains(x, y) || Busy(now))
            {
                return;
            }

            if (!Game.Release(out NetShape net))
            {
                if (Game.Nets <= 0)
                {
                    EmptyAt = now;
                }

                return;
            }

            // The meadow's chaos: a bee near where it lands may dart into it, a butterfly near it may dodge (the owner's word of 2026-12-20).
            Motion.React(r.FieldX(x), r.FieldY(y));
            NetShot shot = _shots[_nextShot];
            _nextShot = (_nextShot + 1) % _shots.Length;
            (float fromX, float fromY) = r.ThrowFrom;
            shot.Net = net;
            shot.FromX = fromX;
            shot.FromY = fromY;
            shot.X = x;
            shot.Y = y;
            shot.FieldX = r.FieldX(x);
            shot.FieldY = r.FieldY(y);
            shot.At = now;
            shot.Kind = NetThrowKind.Empty;
            shot.Caught = 0;
            shot.Count = 0;
            shot.Landed = false;
            LastShot = shot;
            _landing = r;
        }

        /// <summary>
        /// The net in the air landed (<see cref="ButterflyNetThrow.FlightSeconds"/> after its tap, on the first frame past it): the
        /// insects under it now are its catch (<see cref="ButterflyMotion.Throw"/>), the rules say what it caught
        /// (<see cref="ButterflyCatchGame.Land"/>), and the catch's show runs on the net's timeline from its tap: a catch's
        /// butterflies are pulled in as it snaps shut and then fly out to the bar, each to the place its arrival fills to; a bee in
        /// it holds them all until the net bursts, then they flee and the bee flies off angry.
        /// </summary>
        private void Land(NetShot shot, float now)
        {
            shot.Landed = true;
            ButterflyRegions r = _landing;
            float fx = shot.FieldX, fy = shot.FieldY, since = now - shot.At;
            int before = Game.Caught;
            Motion.Throw(shot.Net, fx, fy, _hits);
            ButterflyThrowOutcome outcome = Game.Land(shot.Net, _hits);
            Outcome = outcome;
            shot.Kind = outcome.Bees > 0 ? NetThrowKind.Freed : outcome.Result == ButterflyThrowResult.Caught ? NetThrowKind.Caught : NetThrowKind.Empty;
            shot.Caught = outcome.Caught;
            int order = 0;
            for (int i = 0; i < _hits.Count && shot.Count < shot.Ids.Length; i++)
            {
                int id = _hits[i];
                shot.Ids[shot.Count++] = id;
                if (shot.Kind == NetThrowKind.Freed)
                {
                    Motion.Free(id, fx, fy, since);
                }
                else if (Game.IsCaught(id))
                {
                    // Each to the place on the bar its arrival fills to.
                    float share = ButterflyCatchLook.Progress(Game.Meadow, before + order + 1, Game.Butterflies, Game.Meadows.Count);
                    float tx = r.FieldX(r.FillSpan.Left + (r.FillSpan.Width * share)), ty = r.FieldY(r.FillSpan.CenterY);
                    Motion.Capture(id, fx, fy, tx, ty, order++, since);
                }
            }

            if (shot.Kind == NetThrowKind.Freed && outcome.Freed > 0)
            {
                Say(PlaytestText.T("minigame.butterfly.bee"), true, shot.At + ButterflyNetThrow.BurstAt, shot.X, shot.Y);
            }
            else if (outcome.Bonus > 0)
            {
                Say(PlaytestText.F("minigame.butterfly.bonus", outcome.Bonus), false, shot.At + ButterflyNetThrow.ClosedAt, shot.X, shot.Y);
            }
        }

        /// <summary>Where the net in the air was thrown from (the layout at its tap), for its landing.</summary>
        private ButterflyRegions _landing;

        /// <summary>The prototype's test refill: ten nets when none is left.</summary>
        public void Refill() => Game.Refill();

        /// <summary>Plays again from the first meadow (the nets stay), the butterflies flying in.</summary>
        public void Restart()
        {
            Game.Restart();
            Fill.Shown(0f, _clock);
            Motion = new ButterflyMotion(Game.Insects, enter: true) { Chaos = ButterflyMotion.ChaosFor(Game.Meadow, Game.Meadows.Count) };
            Leaving = null;
            Landed = 0;
            foreach (NetShot shot in _shots)
            {
                shot.At = Never;
            }

            LastShot = null;
            EmptyAt = CaptionAt = ArrivedAt = PassageAt = FinalAt = Never;
            Chest.Reset();
        }

        private void Say(string text, bool warns, float at, float x, float y)
        {
            Caption = text;
            CaptionWarns = warns;
            CaptionAt = at;
            CaptionX = x;
            CaptionY = y;
        }
    }

    /// <summary>A text of the strings formatted with one or two numbers, made again only when they change.</summary>
    internal sealed class CachedText
    {
        private readonly string _key;
        private int _a = int.MinValue;
        private int _b = int.MinValue;
        private string _text = string.Empty;

        public CachedText(string key) => _key = key;

        public string For(int a)
        {
            if (a != _a || _b != int.MinValue)
            {
                _a = a;
                _b = int.MinValue;
                _text = PlaytestText.F(_key, a);
            }

            return _text;
        }

        public string For(int a, int b)
        {
            if (a != _a || b != _b || b == int.MinValue)
            {
                _a = a;
                _b = b;
                _text = PlaytestText.F(_key, a, b);
            }

            return _text;
        }
    }

    /// <summary>
    /// Butterfly Catch's page (the owner's Butterfly_Catch.zip of 2026-12-19, variant B of the addendum's game 16, with his
    /// flight brief "Полёт A+"): his night meadow; his header plank with the title, back (closes) and (i) (the explainer); the
    /// bar with the meadows' chests and the red final one; the goals' plaque (the meadow, its butterfly and the catch); the
    /// butterflies and bees in flight seen from above (<see cref="ButterflyMotion"/>: routes, turns, flaps, glides, altitude);
    /// the tray with the nets' stock, the current net glowing and the next one. A tap on the meadow throws the current net
    /// there (the owner's word of 2026-12-19): it flies out of the tray, lands on its point, snaps shut on what it caught and
    /// the butterflies fly out of it into the bar, which glows and fills as each arrives; a bee in it frees the whole catch
    /// (the net bursts open). The nets are the game's own, twelve shapes in a fixed queue (<see cref="ButterflyNetArt"/>). Two
    /// or more butterflies in one net give a bonus. The last butterfly landed, the passage slides the next meadow in, the meadow's chest flying
    /// off the bar and opening by itself meanwhile; after the last meadow the red chest leaps off the bar and is tapped open
    /// (<see cref="LastChest"/>). Rewards are shown, not credited.
    /// </summary>
    public static class ButterflyCatchScreen
    {
        private static readonly string[] ColorNames = { "orange", "blue", "pink", "violet", "green", "gold" };

        public static readonly string Background = PainterBase.DecorPrefix + OwnerPictures.ButterflyBackgroundFile;

        public static readonly string Body = PainterBase.DecorPrefix + OwnerPictures.ButterflyBody;

        // The pictures' names made once (a frame builds no string).
        private static readonly string[] Wholes = Array.ConvertAll(ColorNames, c => PainterBase.DecorPrefix + OwnerPictures.ButterflyWhole(c));
        private static readonly string[] LeftWings = Array.ConvertAll(ColorNames, c => PainterBase.DecorPrefix + OwnerPictures.ButterflyWing(c, true));
        private static readonly string[] RightWings = Array.ConvertAll(ColorNames, c => PainterBase.DecorPrefix + OwnerPictures.ButterflyWing(c, false));
        private static readonly NetShape[] AllNets = (NetShape[])Enum.GetValues(typeof(NetShape));
        private static readonly string[] NetKeys = Array.ConvertAll(AllNets, n => "ui.minigame.butterfly.net." + n.ToString().ToLowerInvariant());
        private static readonly Func<int, int, byte[]>[] NetRenders = Array.ConvertAll(AllNets, n => (Func<int, int, byte[]>)((w, h) => ButterflyNetArt.Picture(w, h, n)));

        /// <summary>The owner's net handle (the tray's nets stand on it).</summary>
        public static readonly string Handle = PainterBase.DecorPrefix + OwnerPictures.ButterflyNetHandle;
        private static readonly Dictionary<string, string> BeeNames = new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly Dictionary<string, string> UiNames = new Dictionary<string, string>(StringComparer.Ordinal);

        public static string Whole(ButterflyColor color) => Wholes[(int)color];

        public static string Wing(ButterflyColor color, bool left) => left ? LeftWings[(int)color] : RightWings[(int)color];

        public static string Bee(string part)
        {
            if (!BeeNames.TryGetValue(part, out string? name))
            {
                name = PainterBase.DecorPrefix + OwnerPictures.ButterflyBee(part);
                BeeNames[part] = name;
            }

            return name;
        }

        public static string Ui(string piece)
        {
            if (!UiNames.TryGetValue(piece, out string? name))
            {
                name = PainterBase.DecorPrefix + OwnerPictures.ButterflyUi(piece);
                UiNames[piece] = name;
            }

            return name;
        }

        /// <summary>The page's layout on this screen.</summary>
        public static ButterflyRegions Regions(IPainter p) =>
            ButterflyCatchLook.Page(new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets));

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            ButterflyCatchSession s = app.Butterfly;
            ButterflyCatchGame game = s.Game;
            s.Advance(app.Now, !app.DrawingCovered);
            float now = s.Clock;
            p.Mark("ui.minigame.butterfly");
            ButterflyRegions r = Regions(p);
            s.Layout = r;
            var screen = new Box(0f, 0f, p.Width, p.Height);
            p.Hit(screen, () => { });
            ChestOpeningView.Warm(p, s.Chest.Plan, game.Meadow + 1 >= game.Meadows.Count ? s.LastGives : game.Meadows[game.Meadow].Reward.Contents);
            if (s.Chest.Runs(now))
            {
                LastChest(p, app, screen, r, s, game, now);
                return;
            }

            if (!app.DrawingCovered)
            {
                p.Drag(r.Meadow, s.Drag);
            }

            // The passage pans by the picture's width: the next meadow comes in as its mirror against the one going out, and
            // stays mirrored (every second meadow), so the pan ends on the very picture the next meadow shows.
            float t = s.Passage(now);
            float pan = t >= 0f ? ButterflyCatchLook.Pan(t) : 0f;
            float span = GroundWidth(p, screen);
            int shownMeadow = t >= 0f && s.Leaving == null ? s.PassageFrom : game.Meadow;
            Ground(p, screen, pan, t >= 0f ? s.PassageFrom % 2 == 1 : shownMeadow % 2 == 1);

            // The insects stay in the demo's field: on a screen wider than it (a tablet) they never show beside it.
            Box field = new Box(Math.Max(screen.Left, r.ScreenX(0f)), screen.Top, Math.Min(screen.Right, r.ScreenX(ButterflyField.Width)), screen.Bottom);
            p.PushClip(field);
            if (s.Leaving != null)
            {
                Insects(p, r, s.Leaving, -pan * span, s.Leaving.Insects);
            }

            Insects(p, r, s.Motion, s.Leaving != null ? (1f - pan) * span : 0f, game.Insects);
            p.PopClip();
            Top(p, app, r, s, game, now, t);
            Tray(p, app, r, s, game, now);

            // Over the page's top and tray (his demo draws the nets last): the nets thrown with the insects under them, the
            // catches flying out to the bar, and the throw's caption.
            p.Mark("ui.minigame.butterfly.net");
            for (int k = 0; k < s.Shots.Count; k++)
            {
                DrawShot(p, r, s, s.Shots[k], now);
            }

            FlyingOut(p, r, s.Motion, game.Insects);
            Captions(p, r, s, now);
            if (t >= 0f)
            {
                PassageBanner(p, r, s, game, t);
                ChestOpeningView.Sounds(app, s.Chest, now);
            }
        }

        /// <summary>The width his night meadow covers on this screen (the passage's pan), the screen's while it is missing.</summary>
        private static float GroundWidth(IPainter p, Box screen) =>
            p.SpriteSize(Background) is (int Width, int Height) size && size.Width > 0 && size.Height > 0
                ? size.Width * Math.Max(screen.Width / size.Width, screen.Height / size.Height)
                : screen.Width;

        /// <summary>
        /// His night meadow covering the screen, <paramref name="mirrored"/> on every second meadow; during the passage it pans
        /// left by its own width, the next meadow's picture (its mirror) coming in against its right edge, so the seam matches
        /// and the pan ends on what the next meadow shows.
        /// </summary>
        private static void Ground(IPainter p, Box screen, float pan, bool mirrored)
        {
            p.Mark("ui.minigame.butterfly.ground");
            if (!(p.SpriteSize(Background) is (int Width, int Height) size) || size.Width <= 0 || size.Height <= 0)
            {
                p.FillRoundGradient(screen, 0f, C.ButterflyNightTop, C.ButterflyNightBottom);
                return;
            }

            float scale = Math.Max(screen.Width / size.Width, screen.Height / size.Height);
            Box cover = Box.FromCenter(screen.CenterX, screen.CenterY, size.Width * scale, size.Height * scale);
            float shift = pan * cover.Width;
            Night(p, cover, -shift, mirrored);
            if (pan > 0f)
            {
                Night(p, cover, cover.Width - shift, !mirrored);
            }
        }

        private static void Night(IPainter p, Box cover, float dx, bool mirrored)
        {
            p.PushTransform(dx, 0f, 1f, 0f, 0f);
            if (mirrored)
            {
                p.PushSquash(-1f, 1f, cover.CenterX, cover.CenterY);
            }

            p.Sprite(Background, cover);
            if (mirrored)
            {
                p.PopTransform();
            }

            p.PopTransform();
        }

        /// <summary>The poses of the meadow on, reused frame to frame (no allocation a frame).</summary>
        private static ButterflyPose[] s_poses = new ButterflyPose[16];

        /// <summary>A meadow's free insects shifted by <paramref name="dx"/> (those under a net and those flying out are drawn with their net).</summary>
        private static void Insects(IPainter p, ButterflyRegions r, ButterflyMotion motion, float dx, IReadOnlyList<ButterflyInsect> insects)
        {
            if (s_poses.Length < insects.Count)
            {
                s_poses = new ButterflyPose[insects.Count * 2];
            }

            for (int i = 0; i < insects.Count; i++)
            {
                s_poses[i] = motion.Pose(insects[i].Id);
            }

            if (dx != 0f)
            {
                p.PushTransform(dx, 0f, 1f, 0f, 0f);
            }

            DrawPoses(p, r, insects, s_poses);
            if (dx != 0f)
            {
                p.PopTransform();
            }
        }

        /// <summary>
        /// The free insects drawn from their poses (<paramref name="poses"/>[i] is <paramref name="insects"/>[i]'s): their soft
        /// shadows, then the insects flying or flying in. The bench draws the demo's loop with it too.
        /// </summary>
        public static void DrawPoses(IPainter p, ButterflyRegions r, IReadOnlyList<ButterflyInsect> insects, IReadOnlyList<ButterflyPose> poses)
        {
            p.Mark("ui.minigame.butterfly.shadow");
            for (int i = 0; i < insects.Count; i++)
            {
                ButterflyPose pose = poses[i];
                if (pose.State == ButterflyState.Flying || pose.State == ButterflyState.Entering)
                {
                    Shadow(p, r, insects[i], pose);
                }
            }

            for (int i = 0; i < insects.Count; i++)
            {
                ButterflyPose pose = poses[i];
                if (pose.State == ButterflyState.Flying || pose.State == ButterflyState.Entering)
                {
                    DrawInsect(p, r, insects[i], pose);
                }
            }
        }

        private static void DrawInsect(IPainter p, ButterflyRegions r, ButterflyInsect insect, ButterflyPose pose)
        {
            if (insect.Bee)
            {
                DrawBee(p, r, pose);
            }
            else
            {
                DrawButterfly(p, r, insect.Color, pose);
            }
        }

        /// <summary>The caught butterflies on their way out of their net to the bar, over the page's top.</summary>
        private static void FlyingOut(IPainter p, ButterflyRegions r, ButterflyMotion motion, IReadOnlyList<ButterflyInsect> insects)
        {
            for (int i = 0; i < insects.Count; i++)
            {
                ButterflyPose pose = motion.Pose(insects[i].Id);
                if (pose.State == ButterflyState.Caught && !pose.InNet)
                {
                    DrawInsect(p, r, insects[i], pose);
                }
            }
        }

        /// <summary>
        /// A thrown net and the insects under it (<see cref="ButterflyNetThrow"/>): its shadow on the meadow while it flies from
        /// the tray (an arc, growing as it rises, its full size as it lands with a small squash), then the insects held under its
        /// mesh, and the net over them: snapping shut with a twist on a catch or on nothing, then fading; a bee's shaking part
        /// shut and bursting open.
        /// </summary>
        private static void DrawShot(IPainter p, ButterflyRegions r, ButterflyCatchSession s, NetShot shot, float now)
        {
            float t = shot.Time(now);
            if (t < 0f)
            {
                return;
            }

            for (int i = 0; i < shot.Count; i++)
            {
                int id = shot.Ids[i];
                if (id < 0 || id >= s.Game.Insects.Count)
                {
                    continue;
                }

                ButterflyPose pose = s.Motion.Pose(id);
                if (pose.InNet)
                {
                    DrawInsect(p, r, s.Game.Insects[id], pose);
                }
            }

            float along = ButterflyNetThrow.Along(t), height = ButterflyNetThrow.Height(t);
            float gx = shot.FromX + ((shot.X - shot.FromX) * along), gy = shot.FromY + ((shot.Y - shot.FromY) * along);
            float x = gx, y = gy - (height * 110f * r.K);
            float scale = ButterflyNetThrow.NetScale(shot.Kind, t);
            float alpha = ButterflyNetThrow.NetAlpha(shot.Kind, shot.Caught, t);
            Box box = NetBox(r, shot.Net, shot.X, shot.Y);
            if (t < ButterflyNetThrow.CloseAt)
            {
                // Its shadow on the meadow under it: further and fainter the higher it is.
                float sh = scale * (1f - (0.25f * height));
                p.Mark("ui.minigame.butterfly.shadow");
                p.PushAlpha(0.32f * (1f - (0.5f * height)));
                p.PushTransform(gx - shot.X + (height * 30f * r.K), gy - shot.Y + (height * 70f * r.K), 1f, 0f, 0f);
                p.PushTransform(0f, 0f, sh, shot.X, shot.Y);
                p.Picture("ui.minigame.butterfly.shadow.net", box, (w, h) => UiRaster.RoundShadow(w, h, w * 0.12f, h * 0.12f, Math.Min(w, h) * 0.4f, Math.Min(w, h) * 0.06f, 1f, C.ButterflyShadow));
                p.PopTransform();
                p.PopTransform();
                p.PopAlpha();
            }

            p.PushAlpha(alpha);
            p.PushTransform(x - shot.X, y - shot.Y, 1f, 0f, 0f);
            p.PushTransform(0f, 0f, scale, shot.X, shot.Y);
            p.PushRotate(ButterflyNetThrow.Twist(shot.Kind, t), shot.X, shot.Y);
            NetPicture(p, shot.Net, box);
            p.PopTransform();
            p.PopTransform();
            p.PopTransform();
            p.PopAlpha();

            if (shot.Kind == NetThrowKind.Caught)
            {
                SnapPop(p, box, ButterflyNetThrow.Pop(t));
            }
        }

        /// <summary>
        /// The pop where a catch's net snapped shut (<see cref="ButterflyNetThrow.Pop"/>, <paramref name="u"/> 0 → 1): a mint
        /// flash swelling and fading over its point, and a ring of the profile frames' four-pointed sparkles flying out of it,
        /// growing, then shrinking and fading.
        /// </summary>
        private static void SnapPop(IPainter p, Box net, float u)
        {
            if (u < 0f)
            {
                return;
            }

            p.Mark("ui.minigame.butterfly.pop");
            float reach = Math.Max(net.Width, net.Height) * 0.5f;
            float flash = reach * (0.5f + (0.9f * (1f - ((1f - u) * (1f - u)))));
            p.PushAlpha(0.9f * (1f - u) * (1f - u));
            p.Picture("ui.minigame.butterfly.pop.flash", Box.FromCenter(net.CenterX, net.CenterY, flash, flash), (w, h) => UiRaster.RoundShadow(w, h, w * 0.28f, h * 0.28f, h * 0.22f, h * 0.14f, 1f, C.ButterflyNetGlow));
            p.PopAlpha();

            const int Count = 10;
            float far = reach * 0.75f * (1f - ((1f - u) * (1f - u) * (1f - u)));
            float grow = u < 0.25f ? u / 0.25f : 1f - ((u - 0.25f) / 0.75f * 0.7f);
            float alpha = u < 0.55f ? 1f : 1f - ((u - 0.55f) / 0.45f);
            for (int i = 0; i < Count; i++)
            {
                double a = 2.0 * Math.PI * ((i + 0.25) / Count);
                float k = i % 2 == 0 ? 1f : 0.68f;
                float side = reach * 0.2f * grow * k;
                if (side <= 0.5f)
                {
                    continue;
                }

                float x = net.CenterX + ((float)Math.Cos(a) * far * k), y = net.CenterY + ((float)Math.Sin(a) * far * k);
                p.PushAlpha(alpha);
                p.Picture("frame.sparkle", Box.FromCenter(x, y, side, side * 1.3f), (w, h) => ProfileFrameMotion.Star(w, h));
                p.PopAlpha();
            }
        }

        /// <summary>A net's picture box on the screen, its centre at (<paramref name="x"/>, <paramref name="y"/>), at the meadow's scale.</summary>
        private static Box NetBox(ButterflyRegions r, NetShape net, float x, float y)
        {
            (float hw, float hh) = ButterflyNetArt.Half(net);
            return Box.FromCenter(x, y, 2f * hw * r.K, 2f * hh * r.K);
        }

        /// <summary>
        /// Every net in the queue's order, three to a row in <paramref name="area"/> at the meadow's scale or smaller (the preview's
        /// sheet of the nets); the first row's three also as the tray shows them, on the owner's handle.
        /// </summary>
        public static void DrawNetSheet(IPainter p, ButterflyRegions r, Box area)
        {
            p.Mark("ui.minigame.butterfly.net");
            int n = ButterflyNets.Queue.Count, rows = ((n + 2) / 3) + 1;
            float cw = area.Width / 3f, ch = area.Height / rows;
            for (int i = 0; i < n; i++)
            {
                NetShape net = ButterflyNets.At(i);
                var cell = new Box(area.Left + (cw * (i % 3)), area.Top + (ch * (i / 3)), area.Left + (cw * ((i % 3) + 1)), area.Top + (ch * ((i / 3) + 1)));
                (float hw, float hh) = ButterflyNetArt.Half(net);
                float k = Math.Min(r.K, Math.Min(cell.Width * 0.92f / (2f * hw), cell.Height * 0.92f / (2f * hh)));
                NetPicture(p, net, Box.FromCenter(cell.CenterX, cell.CenterY, 2f * hw * k, 2f * hh * k));
            }

            for (int i = 0; i < 3; i++)
            {
                var cell = new Box(area.Left + (cw * i), area.Bottom - ch, area.Left + (cw * (i + 1)), area.Bottom);
                ToolNet(p, ButterflyNets.At(i), cell.Inset(cw * 0.08f, ch * 0.04f));
            }
        }

        /// <summary>A net's picture (the game's own: its hoop and its mesh) in <paramref name="box"/>.</summary>
        private static void NetPicture(IPainter p, NetShape net, Box box) => p.Picture(NetKeys[(int)net], box, NetRenders[(int)net]);

        /// <summary>
        /// A net on the tray in <paramref name="area"/>: the game's net upright over the owner's handle, the handle standing from
        /// the hoop's bottom (<see cref="ButterflyNetArt.HandleTop"/>), all fitted in the area.
        /// </summary>
        private static void ToolNet(IPainter p, NetShape net, Box area)
        {
            (float hw, float hh) = ButterflyNetArt.Half(net);
            float handleTop = ButterflyNetArt.HandleTop(net);
            const float handleLength = 150f, handleWidth = 52f;
            float tall = hh + handleTop + handleLength - ButterflyNetArt.Margin;
            float k = Math.Min(area.Width * 0.94f / (2f * hw), area.Height * 0.96f / tall);
            float cy = area.CenterY - ((tall * k) / 2f) + (hh * k);
            float hx = area.CenterX, hy = cy + ((handleTop - 8f) * k);
            if (p.HasSprite(Handle))
            {
                p.Sprite(Handle, new Box(hx - (handleWidth * k / 2f), hy, hx + (handleWidth * k / 2f), hy + (handleLength * k)));
            }

            NetPicture(p, net, Box.FromCenter(area.CenterX, cy, 2f * hw * k, 2f * hh * k));
        }

        /// <summary>A soft shadow on the meadow under an insect: lower and fainter the higher it flies (its altitude's scale).</summary>
        private static void Shadow(IPainter p, ButterflyRegions r, ButterflyInsect insect, ButterflyPose pose)
        {
            float k = r.K * (insect.Bee ? ButterflyField.BeeScale : ButterflyField.ButterflyScale);
            float lift = (pose.Scale - 0.9f) / 0.15f;
            float w = 300f * k * (insect.Bee ? 0.9f : 0.8f), h = w * 0.42f;
            float cx = r.ScreenX(pose.X) + (10f * k), cy = r.ScreenY(pose.Y) + ((120f + (90f * lift)) * k);
            p.PushAlpha(Math.Max(0.15f, 0.55f - (0.3f * lift)) * pose.Alpha);
            p.Picture("ui.minigame.butterfly.shadow", Box.FromCenter(cx, cy, w, h), (pw, ph) => UiRaster.RoundShadow(pw, ph, pw * 0.2f, ph * 0.2f, ph * 0.3f, ph * 0.18f, 1f, C.ButterflyShadow));
            p.PopAlpha();
        }

        /// <summary>
        /// A butterfly from its pose: its two wings narrowed round the hinge (each by its own width, the inner one narrower on a
        /// turn) and its body over them, all turned round its logical centre by its heading, at its altitude's scale.
        /// </summary>
        public static void DrawButterfly(IPainter p, ButterflyRegions r, ButterflyColor color, ButterflyPose pose)
        {
            p.Mark("ui.minigame.butterfly.insect");
            float scale = r.K * ButterflyField.ButterflyScale * pose.Scale * pose.CatchScale;
            float cx = r.ScreenX(pose.X), cy = r.ScreenY(pose.Y);
            (Box left, Box right, Box body) = ButterflyCatchLook.Butterfly(cx, cy, scale, pose.LeftWidth, pose.RightWidth);
            p.PushAlpha(pose.Alpha);
            p.PushRotate(pose.Angle * 180f / (float)Math.PI, cx, cy);
            if (!Stretch(p, Wing(color, true), left) | !Stretch(p, Wing(color, false), right) | !Stretch(p, Body, body))
            {
                // A picture still on its way: the whole butterfly (or its drawn stand-in) for this frame.
                Box whole = ButterflyCatchLook.Whole(cx, cy, scale, false);
                if (!Kit.OwnerPicture(p, Whole(color), whole))
                {
                    p.FillCircle(cx, cy, 120f * scale, C.ButterflyTitle);
                }
            }

            p.PopTransform();
            p.PopAlpha();
        }

        /// <summary>A bee from its pose: its two wings swinging behind its calm or angry body, the whole bee mirrored while it flies left.</summary>
        public static void DrawBee(IPainter p, ButterflyRegions r, ButterflyPose pose)
        {
            p.Mark("ui.minigame.butterfly.bee");
            float scale = r.K * ButterflyField.BeeScale * pose.Scale * pose.CatchScale;
            float cx = r.ScreenX(pose.X), cy = r.ScreenY(pose.Y);
            (Box body, float hx, float hy) = ButterflyCatchLook.Bee(cx, cy, scale);
            p.PushAlpha(pose.Alpha);
            if (pose.FacingLeft)
            {
                p.PushSquash(-1f, 1f, cx, cy);
            }

            string wing = Bee("wing");
            foreach (float rest in ButterflyCatchLook.BeeWingRest)
            {
                p.PushRotate(rest + (pose.WingAngle * 180f / (float)Math.PI), hx, hy);
                Stretch(p, wing, ButterflyCatchLook.BeeWing(hx, hy, scale));
                p.PopTransform();
            }

            if (!Stretch(p, Bee(pose.Angry ? "angry-body" : "calm-body"), body))
            {
                Kit.OwnerPicture(p, Bee(pose.Angry ? "angry" : "calm"), ButterflyCatchLook.Whole(cx, cy, scale, true));
            }

            if (pose.FacingLeft)
            {
                p.PopTransform();
            }

            p.PopAlpha();
        }

        /// <summary>A picture stretched into a box (its whole source), false while it is not there yet.</summary>
        private static bool Stretch(IPainter p, string name, Box box)
        {
            if (!(p.SpriteSize(name) is (int Width, int Height) size) || size.Width <= 0 || size.Height <= 0)
            {
                return false;
            }

            p.SpritePart(name, new Box(0f, 0f, size.Width, size.Height), box);
            return true;
        }

        /// <summary>The throw's caption over its point: the group bonus or the bee's warning, rising and fading.</summary>
        private static void Captions(IPainter p, ButterflyRegions r, ButterflyCatchSession s, float now)
        {
            float t = now - s.CaptionAt;
            if (s.CaptionAt == ButterflyCatchSession.Never || t < 0f || t >= ButterflyCatchLook.CaptionSeconds || s.Caption.Length == 0)
            {
                return;
            }

            p.Mark("ui.minigame.butterfly.caption");
            float alpha = Math.Min(1f, (ButterflyCatchLook.CaptionSeconds - t) / 0.3f);
            float y = Math.Max(r.Goal.Bottom + (60f * r.K), s.CaptionY - ((90f + (70f * t)) * r.K));
            float x = Math.Max(r.Safe.Left + (260f * r.K), Math.Min(r.Safe.Right - (260f * r.K), s.CaptionX));
            p.PushAlpha(alpha);
            float pop = ButterflyCatchLook.Pop(t, 0.4f);
            p.PushTransform(0f, 0f, pop, x, y);
            Letters(p, Box.FromCenter(x, y, 520f * r.K, 70f * r.K), s.Caption, 56f * r.K, s.CaptionWarns ? C.ButterflyAimBee : C.TextOnColor);
            p.PopTransform();
            p.PopAlpha();
        }

        /// <summary>His header plank with the title on it, in <paramref name="box"/> (the page's header, or the explainer's logo).</summary>
        private static void Logo(IPainter p, ButterflyRegions r, Box box)
        {
            if (!Kit.OwnerPicture(p, Ui("header"), box))
            {
                Kit.WoodSign(p, box, string.Empty, DesignTokens.Type.Title, SignDecor.Ivy);
            }

            float k = box.Width / r.Header.Width;
            var title = new Box(box.Left + ((r.Title.Left - r.Header.Left) * k), box.Top + ((r.Title.Top - r.Header.Top) * k), box.Left + ((r.Title.Right - r.Header.Left) * k), box.Top + ((r.Title.Bottom - r.Header.Top) * k));
            Letters(p, title, PlaytestText.T("minigame.butterfly.title"), 52f * r.K * k, C.ButterflyTitle, outline: true);
        }

        /// <summary>The top: the header plank with the title, back and (i), the bar with its chests, the goals' plaque.</summary>
        private static void Top(IPainter p, DesignApp app, ButterflyRegions r, ButterflyCatchSession s, ButterflyCatchGame game, float now, float passage)
        {
            p.Mark("ui.minigame.butterfly.header");
            Logo(p, r, r.Header);
            p.Mark("ui.minigame.butterfly.button");
            Action? close = app.CardClose;
            if (!Kit.OwnerPicture(p, Ui("back"), r.Back))
            {
                Kit.RoundButton(p, r.Back.CenterX, r.Back.CenterY, r.Back.Width, "ui.close", close);
            }
            else if (close != null)
            {
                p.Hit(Kit.Touch(p, r.Back), close);
            }

            Kit.OwnerPicture(p, Ui("info"), r.Info);
            if (!app.DrawingCovered)
            {
                p.Hit(Kit.Touch(p, r.Info), () => app.OpenExplainer(pp => Guide(pp, app)));
            }

            // The bar: his track, the fill running to the meadows done and the catches landed so far, the chests over it (the
            // last the red one), each popping as the fill reaches it, then away to open, and back open with its check.
            p.Mark("ui.minigame.butterfly.bar");
            int meadows = game.Meadows.Count;
            int meadow = passage >= 0f && s.Leaving == null ? s.PassageFrom : game.Meadow;
            int total = game.Meadows[meadow].Butterflies;
            int landed = game.Meadow == meadow ? s.Landed : total;
            float share = s.Fill.Shown(ButterflyCatchLook.Progress(meadow, landed, total, meadows), now);
            Slice3(p, Ui("track"), r.Track);
            if (share > 0f)
            {
                Box fill = r.FillSpan;
                p.PushClip(new Box(fill.Left, fill.Top - r.K, fill.Left + (fill.Width * share), fill.Bottom + r.K));
                Slice3(p, Ui("fill"), fill);
                p.PopClip();
            }

            // A butterfly reaching the bar: a glow at the fill's head, fading.
            float glowT = now - s.ArrivedAt;
            if (s.ArrivedAt != ButterflyCatchSession.Never && glowT >= 0f && glowT < ButterflyCatchLook.ArriveGlowSeconds)
            {
                p.Mark("ui.minigame.butterfly.glow");
                Box fill = r.FillSpan;
                float size = fill.Height * 3.2f * ButterflyCatchLook.Pop(glowT, ButterflyCatchLook.ArriveGlowSeconds);
                p.PushAlpha(0.85f * (1f - (glowT / ButterflyCatchLook.ArriveGlowSeconds)));
                p.Picture("ui.minigame.butterfly.glow.bar", Box.FromCenter(fill.Left + (fill.Width * share), fill.CenterY, size, size), (w, h) => UiRaster.RoundShadow(w, h, w * 0.3f, h * 0.3f, h * 0.2f, h * 0.12f, 1f, C.ButterflyNetGlow));
                p.PopAlpha();
            }

            p.Mark("ui.minigame.butterfly.chest");
            for (int i = 0; i < meadows; i++)
            {
                bool final = i == meadows - 1, leaves = passage >= 0f && i == s.PassageFrom;
                float pop = final ? 1f : ButterflyCatchLook.Pop(s.Fill.SinceReached(ButterflyCatchLook.CheckpointShare(i, meadows), now), 0.6f);
                Box chest = ChestBox(r, i, meadows);
                p.PushTransform(0f, 0f, pop, chest.CenterX, chest.CenterY);
                ChestOpeningView.OnBar(p, s.Chest, chest, final, i < meadow, now, leaves ? passage - ButterflyCatchLook.ChestAt : -1f, game.Meadows[i].Reward.Contents.Count);
                p.PopTransform();
            }

            if (!s.Chest.Runs(now))
            {
                MiniGameStagesCard.TrackHit(p, app, new Box(r.Track.Left, Math.Max(r.Header.Bottom, Math.Max(Kit.Touch(p, r.Back).Bottom, Kit.Touch(p, r.Info).Bottom)) + r.K, r.Track.Right, r.Goal.Bottom), MiniGameKind.Butterfly, Enumerable.Range(0, meadows).Select(i => ChestBox(r, i, meadows)));
            }

            // The goals' plaque: the meadow, the butterfly flying in (else the next one free) and the catches landed.
            p.Mark("ui.minigame.butterfly.pill");
            Slice3(p, Ui("pill"), r.Goal);
            Letters(p, r.GoalText, s.MeadowText.For(meadow + 1), 42f * r.K, C.ButterflyPlaqueInk);
            float goalPop = ButterflyCatchLook.Pop(now - s.ArrivedAt, 0.35f);
            p.PushTransform(0f, 0f, goalPop, r.GoalIcon.CenterX, r.GoalIcon.CenterY);
            Kit.OwnerPicture(p, Whole(GoalColor(s, game)), r.GoalIcon);
            p.PopTransform();
            Letters(p, r.GoalCount, s.CountText.For(landed, total), 44f * r.K, C.ButterflyPlaqueInk);
        }

        /// <summary>Meadow <paramref name="i"/>'s chest's box on the bar.</summary>
        private static Box ChestBox(ButterflyRegions r, int i, int meadows) =>
            r.Chest(ButterflyCatchLook.CheckpointShare(i, meadows), i == meadows - 1, ButterflyCatchLook.ChestScale(meadows));

        /// <summary>The meadows done, as the bar and the stages popup count them: the last one once its catches have landed.</summary>
        internal static int Reached(ButterflyCatchSession s) =>
            s.FinalAt != ButterflyCatchSession.Never ? s.Game.Meadows.Count : s.PassageAt != ButterflyCatchSession.Never ? s.PassageFrom + 1 : s.Game.Meadow;

        /// <summary>The stages popup of the page's bar (the owner's word of 2026-12-21: "make such a popup for Butterfly Catch and Flower Pop too"): a row a meadow with its chest.</summary>
        internal static MiniGameStagesView Stages(IPainter p, ButterflyCatchSession s)
        {
            SlingshotStage[] rewards = ButterflyMeadows.Rewards(s.Game.Meadows).ToArray();
            MiniGameStageRow[] rows = rewards.Select((reward, i) => MiniGameStagesCard.ChestRow(p, i + 1, reward, i == rewards.Length - 1 ? s.Chest.Plan.Rig : s.Chest.Plan.Small)).ToArray();
            int reached = Reached(s);
            float part = reached == s.Game.Meadow && reached < rows.Length ? s.Landed / (float)Math.Max(1, s.Game.Meadows[reached].Butterflies) : 0f;
            return new MiniGameStagesView("minigame.butterfly.title", rows, reached, part, PlaytestText.F("minigame.stage", Math.Min(rows.Length, reached + 1), rows.Length));
        }

        /// <summary>The goal's butterfly: the one flying in to it, else the first still free, else the meadow's first.</summary>
        private static ButterflyColor GoalColor(ButterflyCatchSession s, ButterflyCatchGame game)
        {
            IReadOnlyList<ButterflyInsect> insects = game.Insects;
            for (int i = 0; i < insects.Count; i++)
            {
                if (!insects[i].Bee && s.Motion.Pose(insects[i].Id).State == ButterflyState.Caught && !s.Motion.Pose(insects[i].Id).InNet)
                {
                    return insects[i].Color;
                }
            }

            for (int i = 0; i < insects.Count; i++)
            {
                if (!insects[i].Bee && !game.IsCaught(insects[i].Id))
                {
                    return insects[i].Color;
                }
            }

            return insects.Count > 0 ? insects[0].Color : ButterflyColor.Orange;
        }

        /// <summary>The tray: the nets' stock (a tap on it with none left gives ten, the test), the current net glowing and the next one.</summary>
        private static void Tray(IPainter p, DesignApp app, ButterflyRegions r, ButterflyCatchSession s, ButterflyCatchGame game, float now)
        {
            p.Mark("ui.minigame.butterfly.tray");
            Box tray = r.Tray;
            if (!Stretch(p, Ui("tray"), new Box(tray.Left, tray.Top, tray.Right, Math.Max(tray.Bottom, r.Screen.Bottom))))
            {
                p.FillRound(tray, 40f * r.K, C.ButterflyVeil);
            }

            p.Mark("ui.minigame.butterfly.stock");
            float nudge = now - s.EmptyAt < 0.5f ? (float)Math.Sin((now - s.EmptyAt) * 40f) * 8f * r.K : 0f;
            p.PushTransform(nudge, 0f, 1f, 0f, 0f);
            Slice3(p, Ui("pill"), r.StockPill);
            Kit.OwnerPicture(p, Ui("stock"), r.StockIcon);
            Letters(p, r.StockCount, s.NetsText.For(game.Nets), 54f * r.K, C.ButterflyPlaqueInk);
            if (game.Nets <= 0)
            {
                // The prototype's test: the green plus on the stock, the stock's tap giving ten.
                float plus = 64f * r.K;
                Box mark = Box.FromCenter(r.StockPill.Right - (plus * 0.2f), r.StockPill.Top + (plus * 0.2f), plus, plus);
                if (p.HasSprite(GameNavigationDesign.Plus))
                {
                    p.Sprite(GameNavigationDesign.Plus, mark);
                }
                else
                {
                    p.FillCircle(mark.CenterX, mark.CenterY, mark.Width / 2f, C.ButtonPrimary);
                }
            }

            p.PopTransform();
            if (game.Nets <= 0 && !app.DrawingCovered)
            {
                p.Hit(Kit.Touch(p, r.StockPill), s.Refill);
                Letters(p, new Box(r.Safe.Left, r.Tray.Top - (80f * r.K), r.Safe.Right, r.Tray.Top - (20f * r.K)), PlaytestText.T("minigame.butterfly.empty"), 40f * r.K, C.TextOnColor);
            }

            if (game.Nets > 0)
            {
                p.Mark("ui.minigame.butterfly.net");
                bool ready = !s.Busy(now);
                float breath = ready ? ButterflyCatchLook.Breath(now) : 1f;
                Box net = r.Net;
                if (ready)
                {
                    p.Mark("ui.minigame.butterfly.glow");
                    float glow = net.Width * 1.05f;
                    p.PushAlpha(0.55f);
                    p.Picture("ui.minigame.butterfly.glow", Box.FromCenter(net.CenterX, net.CenterY, glow, glow), (w, h) => UiRaster.RoundShadow(w, h, w * 0.22f, h * 0.22f, h * 0.28f, h * 0.12f, 1f, C.ButterflyNetGlow));
                    p.PopAlpha();
                }

                // The next net comes into the hand as the last one leaves it.
                float since = s.LastShot != null ? now - s.LastShot.At : float.MaxValue;
                float into = since < ButterflyCatchLook.NetInSeconds ? ButterflyCatchLook.OutCubic(since / ButterflyCatchLook.NetInSeconds) : 1f;
                p.PushAlpha(into);
                p.PushTransform(0f, 0f, breath * (0.6f + (0.4f * into)), net.CenterX, net.CenterY);
                ToolNet(p, game.Net, net);
                p.PopTransform();
                p.PopAlpha();
                if (game.Nets > 1)
                {
                    Letters(p, r.NextLabel, PlaytestText.T("minigame.butterfly.next"), 36f * r.K, C.TextOnColor);
                    Letters(p, r.NextArrow, "‹", 84f * r.K, C.TextOnColor);
                    ToolNet(p, game.NextNet, r.NextNet);
                }
            }
        }

        /// <summary>The passage's banner: the meadow done with its chest, off the bar, opening by itself over its rewards, then the next meadow's name.</summary>
        private static void PassageBanner(IPainter p, ButterflyRegions r, ButterflyCatchSession s, ButterflyCatchGame game, float t)
        {
            p.Mark("ui.minigame.butterfly.passage");
            float alpha = Math.Min(1f, Math.Min(t / 0.2f, (ButterflyCatchLook.PassageSeconds - t) / 0.3f));
            float cy = r.ScreenY(ButterflyField.FlightTop + 160f);
            // One line gives way to the other, neither in one frame.
            bool done = t < ButterflyCatchLook.PanTo;
            p.PushAlpha(alpha * Math.Min(1f, Math.Abs(t - ButterflyCatchLook.PanTo) / 0.12f));
            string line = done ? s.DoneText.For(s.PassageFrom + 1) : s.MeadowText.For(game.Meadow + 1);
            Letters(p, Box.FromCenter(r.Screen.CenterX, cy, 700f * r.K, 90f * r.K), line, 70f * r.K, C.TextOnColor);
            p.PopAlpha();
            float side = 350f * r.K;
            ChestOpeningView.Fetched(p, s.Chest.Plan, ChestBox(r, s.PassageFrom, game.Meadows.Count), Box.FromCenter(r.Screen.CenterX, cy + (405f * r.K), side, side),
                t - ButterflyCatchLook.ChestAt, ButterflyCatchLook.ChestGone - ButterflyCatchLook.ChestAt, game.Meadows[s.PassageFrom].Reward.Contents);
        }

        /// <summary>Where the last chest should stand: on the grass at the foot of his night valley.</summary>
        private static float Grass(Box screen) => screen.Bottom - (0.13f * screen.Height);

        /// <summary>
        /// The page once the last meadow is cleared (<see cref="ChestOpening"/>): the tray drops away and the red chest leaps off the bar down onto
        /// the grass, the bees left fading into the night, waits for a tap and opens; "Play again" under it.
        /// </summary>
        private static void LastChest(IPainter p, DesignApp app, Box screen, ButterflyRegions r, ButterflyCatchSession s, ButterflyCatchGame game, float now)
        {
            p.Mark("ui.minigame.butterfly.final");
            int meadows = game.Meadows.Count;
            ChestShow show = ChestOpeningView.Begin(p, app, s.Chest, now, screen, r.Safe, ChestBox(r, meadows - 1, meadows), ChestOpening.SignPlace(r.Goal, p.U(1f)), (pp, box) => Ground(pp, box, 0f, game.Meadow % 2 == 1), Grass(screen));
            // The bees left fade into the night, and are not drawn once they are gone.
            float bees = 1f - (show.T / 0.6f);
            if (bees > 0f)
            {
                p.PushAlpha(bees);
                p.PushClip(new Box(Math.Max(screen.Left, r.ScreenX(0f)), screen.Top, Math.Min(screen.Right, r.ScreenX(ButterflyField.Width)), screen.Bottom));
                Insects(p, r, s.Motion, 0f, game.Insects);
                p.PopClip();
                p.PopAlpha();
            }

            if (ChestOpeningView.PushDrop(p, show, new Box(screen.Left, r.Tray.Top, screen.Right, Math.Max(r.Tray.Bottom, screen.Bottom)), 0f, 0f))
            {
                Tray(p, app, r, s, game, now);
                ChestOpeningView.PopDrop(p);
            }

            ChestOpeningView.Taps(p, s.Chest, now, screen);
            Top(p, app, r, s, game, now, -1f);
            Captions(p, r, s, now);
            ChestOpeningView.Dim(p, show);
            ChestOpeningView.Draw(p, show, s.LastGives, s.Restart);
        }

        /// <summary>A picture stretched in three: its round ends kept (half its height each), its middle stretched (his plaques and bar).</summary>
        private static void Slice3(IPainter p, string name, Box box)
        {
            if (!(p.SpriteSize(name) is (int Width, int Height) size) || size.Width <= 0 || size.Height <= 0)
            {
                p.FillRound(box, box.Height / 2f, C.ButterflyPlaque);
                return;
            }

            float cap = size.Height / 2f;
            float capOnScreen = Math.Min(box.Width / 2f, box.Height / 2f);
            p.SpritePart(name, new Box(0f, 0f, cap, size.Height), new Box(box.Left, box.Top, box.Left + capOnScreen, box.Bottom));
            p.SpritePart(name, new Box(cap, 0f, size.Width - cap, size.Height), new Box(box.Left + capOnScreen, box.Top, box.Right - capOnScreen, box.Bottom));
            p.SpritePart(name, new Box(size.Width - cap, 0f, size.Width, size.Height), new Box(box.Right - capOnScreen, box.Top, box.Right, box.Bottom));
        }

        /// <summary>Lilita One letters in the page's colours: plum on the plaques, white in a plum outline over the meadow.</summary>
        private static void Letters(IPainter p, Box line, string text, float height, Rgba color, bool outline = false)
        {
            p.Mark("font.shop");
            bool light = outline || color.Equals(C.TextOnColor) || color.Equals(C.ButterflyAimBee);
            TextLook look = light ? LightLook(color) : color.Equals(C.ButterflyPlaqueInk) ? s_inkLook : TextLook.Plain(color);
            p.Text(text, line.CenterX, line.CenterY, NavigationSkin.Balance, color, line.Width, height / p.U(NavigationSkin.Balance.Size), look);
        }

        private static readonly TextLook s_inkLook = TextLook.Plain(C.ButterflyPlaqueInk);
        private static readonly TextLook s_lightWhite = Light(C.TextOnColor);
        private static readonly TextLook s_lightBee = Light(C.ButterflyAimBee);
        private static readonly TextLook s_lightTitle = Light(C.ButterflyTitle);

        private static TextLook Light(Rgba color) => new TextLook(color, color, C.ButterflyOutline, 0.08f, 0.03f, 0.16f);

        /// <summary>White, red or gold letters in the plum outline (made once each).</summary>
        private static TextLook LightLook(Rgba color) =>
            color.Equals(C.TextOnColor) ? s_lightWhite : color.Equals(C.ButterflyAimBee) ? s_lightBee : color.Equals(C.ButterflyTitle) ? s_lightTitle : Light(color);

        /// <summary>
        /// The page's explainer (its (i)): the goal (catch every butterfly), the bar and its chests, the nets' stock, the current
        /// and the next net, how to throw and aim, and the bee's warning.
        /// </summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            ButterflyRegions r = Regions(p);
            float u = p.U(1f);
            Box safe = r.Safe;
            ButterflyCatchSession session = app.Butterfly;
            if (session.Chest.Runs(session.Clock))
            {
                int meadows = session.Game.Meadows.Count;
                return ChestOpeningView.Guide(p, session.Chest.Plan, (pp, box) => Logo(pp, r, box), r.Header, ChestBox(r, meadows - 1, meadows), ChestOpening.SignPlace(r.Goal, u), Grass(new Box(0f, 0f, p.Width, p.Height)));
            }

            var ex = new Explainer { Logo = (pp, box) => Logo(pp, r, box), LogoBox = r.Header };

            var bar = new ExplainItem(PlaytestText.T("minigame.butterfly.explain.bar")) { CaptionUnits = 44f };
            (_, float barLine, _) = Explainers.Caption(p, bar);
            // The bar's caption at the left, its arrow onto the track between the meadow's name and its butterfly; the goal's
            // caption lower at the right, its arrow onto the count: the two arrows never cross a caption.
            bar.At(safe.Left + (safe.Width * 0.36f), r.Goal.Bottom + p.U(90f) + barLine)
                .Spot(r.Track, 8f, (r.Track.Height / 2f / u) + 8f)
                .ArrowTo(r.Track, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.43f);
            ex.Items.Add(bar);

            var goal = new ExplainItem(PlaytestText.T("minigame.butterfly.explain.goal")) { CaptionUnits = 44f };
            (_, float goalLine, _) = Explainers.Caption(p, goal);
            goal.At(safe.Left + (safe.Width * 0.66f), r.Goal.Bottom + p.U(260f) + (3f * goalLine))
                .Spot(r.Goal, 8f, (r.Goal.Height / 2f / u) + 8f)
                .ArrowTo(r.Goal, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.8f);
            ex.Items.Add(goal);

            var aim = new ExplainItem(PlaytestText.T("minigame.butterfly.explain.throw")) { CaptionUnits = 44f };
            float art = p.U(220f);
            aim.Art(Box.FromCenter(safe.CenterX, r.ScreenY(870f), art * 1.6f, art * 0.8f), (pp, box) =>
            {
                // Three of the nets side by side.
                for (int k = 0; k < 3; k++)
                {
                    NetShape net = ButterflyNets.At(k);
                    (float hw, float hh) = ButterflyNetArt.Half(net);
                    Box cell = new Box(box.Left + (box.Width * k / 3f), box.Top, box.Left + (box.Width * (k + 1) / 3f), box.Bottom);
                    float s = Math.Min(cell.Width * 0.9f / (2f * hw), cell.Height * 0.9f / (2f * hh));
                    NetPicture(pp, net, Box.FromCenter(cell.CenterX, cell.CenterY, 2f * hw * s, 2f * hh * s));
                }
            });
            ex.Items.Add(aim);

            var nets = new ExplainItem(PlaytestText.T("minigame.butterfly.explain.nets")) { CaptionUnits = 44f };
            (_, float netsLine, _) = Explainers.Caption(p, nets);
            nets.At(safe.CenterX, r.Tray.Top - p.U(70f) - netsLine)
                .Spot(r.Net, 8f, (r.Net.Height / 2f / u) * 0.6f)
                .ArrowTo(r.NextNet, ExplainerEdge.Top, ExplainerEdge.Right, 0.5f, -0.3f);
            ex.Items.Add(nets);

            ex.Warning = new ExplainWarning(r.ScreenY(1180f), PlaytestText.T("minigame.butterfly.explain.bee"))
            {
                Icon = (pp, box) => Kit.OwnerPicture(pp, Bee("angry"), box),
            };
            // "Tap to continue" between the aim's caption and the bee's band, clear of the lit net.
            ex.TapY = r.ScreenY(1180f) - (120f * r.K);
            return ex;
        }
    }
}
