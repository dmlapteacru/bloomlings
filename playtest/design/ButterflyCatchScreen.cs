using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Butterfly Catch's game in the app's memory (<see cref="ButterflyCatchGame"/>, the rules) with its flight
    /// (<see cref="ButterflyMotion"/>, the A+ brief's) and what the page needs beside them: the finger held on the meadow (the
    /// aim shows after <see cref="ButterflyField.HoldSeconds"/>), the net in flight, the captions, and the passage to the next
    /// meadow (the meadow left behind sliding out with its bees as the next slides in). The flight runs on the page's own clock:
    /// it stops while the page is covered (the explainer) or the app is away, every timer with it. Leaving the page keeps all
    /// of it (the meadow in play and the nets stay while the app runs).
    /// </summary>
    public sealed class ButterflyCatchSession
    {
        /// <summary>No time yet (the app's clock starts near 0, so −1 would be a real time).</summary>
        public const float Never = float.MinValue;

        private readonly List<int> _hits = new List<int>(16);
        private readonly List<bool> _bees = new List<bool>(16);
        private readonly List<int> _aim = new List<int>(16);
        private float _lastNow = float.NaN;
        private float _clock;

        public ButterflyCatchSession()
        {
            Motion = new ButterflyMotion(Game.Insects);
            Drag = (phase, x, y) =>
            {
                switch (phase)
                {
                    case DragPhase.Down:
                        Down(x, y, _clock);
                        break;
                    case DragPhase.Move:
                        Move(x, y);
                        break;
                    case DragPhase.Up:
                        Up(Layout, x, y, _clock);
                        break;
                    default:
                        Cancel();
                        break;
                }
            };
        }

        /// <summary>The meadow's touch (made once: a frame makes no delegate), on the layout last drawn (<see cref="Layout"/>).</summary>
        public Action<DragPhase, float, float> Drag { get; }

        /// <summary>The page's layout as last drawn.</summary>
        public ButterflyRegions Layout { get; set; }

        /// <summary>The bar's fill in motion (the owner's "the filling animated everywhere").</summary>
        public ProgressMotion Fill { get; } = new ProgressMotion();

        /// <summary>
        /// The butterflies of the meadow on that have landed in the goal (caught and their catch animation over): the goals'
        /// count, its colour and the bar follow these, so they change as each catch arrives, not at the release.
        /// </summary>
        public int Landed()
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

        /// <summary>The finger held on the meadow (screen pixels), when it went down, or null.</summary>
        public (float X, float Y)? Held { get; private set; }

        public float HeldAt { get; private set; } = Never;

        /// <summary>The last throw: its net, its point (screen pixels), its outcome and when.</summary>
        public float ShotAt { get; private set; } = Never;

        public NetShape ShotNet { get; private set; }

        public float ShotX { get; private set; }

        public float ShotY { get; private set; }

        public ButterflyThrowOutcome Outcome { get; private set; }

        /// <summary>When a butterfly last reached the goal's plaque (it pops), a tap found no net, and the throw's caption.</summary>
        public float CaughtAt { get; private set; } = Never;

        public float EmptyAt { get; private set; } = Never;

        public float CaptionAt { get; private set; } = Never;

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
        /// closed or the app away), so the throw, the captions, the passage and the end wait with the flight.
        /// </summary>
        public float Clock => _clock;

        /// <summary>
        /// Whether a new throw waits: the passage, the end's show, the last net still in the air (his demo's), or a meadow
        /// already caught whose last catch is still flying to the goal (the passage comes once it lands).
        /// </summary>
        public bool Busy(float now) => Passage(now) >= 0f || FinalAt != Never || Game.MeadowDone || (ShotAt != Never && now - ShotAt < ButterflyCatchLook.ThrowEnd);

        /// <summary>The insects inside the aimed net now (the aim's highlight), filled into a reused list.</summary>
        public IReadOnlyList<int> AimHits(NetShape net, float fx, float fy)
        {
            Motion.Contains(net, fx, fy, _aim);
            return _aim;
        }

        /// <summary>
        /// Moves the page's clock (<see cref="Clock"/>) and the flight on by the app's time since the last frame (none while
        /// <paramref name="running"/> is false: the flight and every timer of the page stop), and runs the passage and the end
        /// once the last catch has landed. The rest of the session's times are on <see cref="Clock"/>.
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
            if (Game.MeadowDone && !Motion.AnyCaught && PassageAt == Never && FinalAt == Never)
            {
                if (Game.AllDone)
                {
                    FinalAt = now;
                }
                else
                {
                    PassageAt = now;
                    PassageFrom = Game.Meadow;
                }
            }

            float t = Passage(now);
            if (t >= ButterflyCatchLook.PanFrom && Leaving == null && Game.Meadow == PassageFrom)
            {
                // The camera starts to pan: the next meadow is laid out and slides in; the one left (its bees) slides out.
                Leaving = Motion;
                Game.NextMeadow();
                Motion = new ButterflyMotion(Game.Insects);
            }

            if (PassageAt != Never && t < 0f)
            {
                PassageAt = Never;
                Leaving = null;
            }
        }

        /// <summary>A finger down on the meadow: held for the aim (a tap with no net nudges the stock).</summary>
        public void Down(float x, float y, float now)
        {
            if (Busy(now))
            {
                return;
            }

            if (!Game.CanThrow)
            {
                if (Game.Nets <= 0)
                {
                    EmptyAt = now;
                }

                return;
            }

            Held = (x, y);
            HeldAt = now;
        }

        public void Move(float x, float y)
        {
            if (Held.HasValue)
            {
                Held = (x, y);
            }
        }

        public void Cancel() => Held = null;

        /// <summary>
        /// The finger lifts: a release on the meadow throws the current net there (a tap or after holding: the same throw, his
        /// README), anywhere else it cancels and spends nothing. The catch's make-up is fixed now (the flight's
        /// <see cref="ButterflyMotion.Throw"/>); the rules spend the net and say what was caught; the caught ones go to the catch
        /// animation, a bee in the net frees the butterflies in it (they flee) and is angry.
        /// </summary>
        public void Up(ButterflyRegions r, float x, float y, float now)
        {
            if (!Held.HasValue)
            {
                return;
            }

            Held = null;
            if (!r.Meadow.Contains(x, y) || Busy(now) || !Game.CanThrow)
            {
                return;
            }

            float fx = r.FieldX(x), fy = r.FieldY(y);
            NetShape net = Game.Net;
            Motion.Throw(net, fx, fy, _hits);
            _bees.Clear();
            foreach (int id in _hits)
            {
                _bees.Add(id >= 0 && id < Game.Insects.Count && Game.Insects[id].Bee);
            }

            ButterflyThrowOutcome outcome = Game.Throw(_hits, _bees);
            if (outcome.Result == ButterflyThrowResult.Refused)
            {
                return;
            }

            Outcome = outcome;
            ShotNet = net;
            ShotX = x;
            ShotY = y;
            ShotAt = now;
            float tx = r.FieldX(r.GoalIcon.CenterX), ty = r.FieldY(r.GoalIcon.CenterY);
            for (int i = 0; i < _hits.Count; i++)
            {
                int id = _hits[i];
                if (_bees[i])
                {
                    Motion.Anger(id);
                }
                else if (outcome.Result == ButterflyThrowResult.Freed)
                {
                    Motion.Startle(id, fx, fy);
                }
                else if (outcome.Result == ButterflyThrowResult.Caught && Game.IsCaught(id))
                {
                    Motion.Capture(id, fx, fy, tx, ty);
                }
            }

            if (outcome.Result == ButterflyThrowResult.Caught)
            {
                CaughtAt = now + Motion.Settings.GatherSeconds + Motion.Settings.FlySeconds;
            }

            if (outcome.Result == ButterflyThrowResult.Freed)
            {
                Say(PlaytestText.T("minigame.butterfly.bee"), true, now);
            }
            else if (outcome.Bonus > 0)
            {
                Say(PlaytestText.F("minigame.butterfly.bonus", outcome.Bonus), false, now);
            }
        }

        /// <summary>The prototype's test refill: ten nets when none is left.</summary>
        public void Refill() => Game.Refill();

        /// <summary>Plays again from the first meadow (the nets stay), the butterflies flying in.</summary>
        public void Restart()
        {
            Game.Restart();
            Fill.Shown(0f, _clock);
            Motion = new ButterflyMotion(Game.Insects, enter: true);
            Leaving = null;
            Held = null;
            ShotAt = CaughtAt = EmptyAt = CaptionAt = PassageAt = FinalAt = Never;
        }

        private void Say(string text, bool warns, float now)
        {
            Caption = text;
            CaptionWarns = warns;
            CaptionAt = now;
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
    /// bar with the meadows' chests and the crowned final one; the goals' plaque (the meadow, its butterfly and the catch); the
    /// butterflies and bees in flight seen from above (<see cref="ButterflyMotion"/>: routes, turns, flaps, glides, altitude);
    /// the tray with the nets' stock, the current net glowing and the next one. A tap on the meadow throws the current net
    /// there; a finger held 0.21 s shows the aim at it (the net at 70 % with the insects inside it lit, a bee in red) and its
    /// release throws; a release off the meadow cancels. The nets come in his fixed queue. Two or more butterflies in one net
    /// give a bonus; a bee in it frees the whole catch. The last butterfly caught, the passage slides the next meadow in.
    /// Rewards are shown, not credited.
    /// </summary>
    public static class ButterflyCatchScreen
    {
        private static readonly string[] ColorNames = { "orange", "blue", "pink", "violet", "green", "gold" };
        private static readonly string[] NetNames = { "circle", "oval", "triangle", "square", "diamond" };

        public static readonly string Background = PainterBase.DecorPrefix + OwnerPictures.ButterflyBackgroundFile;

        public static readonly string Body = PainterBase.DecorPrefix + OwnerPictures.ButterflyBody;

        // The pictures' names made once (a frame builds no string).
        private static readonly string[] Wholes = Array.ConvertAll(ColorNames, c => PainterBase.DecorPrefix + OwnerPictures.ButterflyWhole(c));
        private static readonly string[] LeftWings = Array.ConvertAll(ColorNames, c => PainterBase.DecorPrefix + OwnerPictures.ButterflyWing(c, true));
        private static readonly string[] RightWings = Array.ConvertAll(ColorNames, c => PainterBase.DecorPrefix + OwnerPictures.ButterflyWing(c, false));
        private static readonly string[] Nets = Array.ConvertAll(NetNames, n => PainterBase.DecorPrefix + OwnerPictures.ButterflyNet(n, false));
        private static readonly string[] Tools = Array.ConvertAll(NetNames, n => PainterBase.DecorPrefix + OwnerPictures.ButterflyNet(n, true));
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

        public static string Net(NetShape shape, bool tool) => tool ? Tools[(int)shape] : Nets[(int)shape];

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
                Insects(p, r, s.Leaving, -pan * span, s.Leaving.Insects, caught: false);
            }

            Insects(p, r, s.Motion, s.Leaving != null ? (1f - pan) * span : 0f, game.Insects, caught: false);
            p.PopClip();
            Top(p, app, r, s, game, now, t);
            Tray(p, app, r, s, game, now);

            // Over the page's top and tray (his demo draws the nets last): the catches flying to the goal, the aim, the thrown
            // net and its caption.
            Insects(p, r, s.Motion, 0f, game.Insects, caught: true);
            Aim(p, r, s, game, now);
            Shot(p, r, s, now);
            Captions(p, r, s, now);
            if (t >= 0f)
            {
                PassageBanner(p, r, s, game, t);
            }

            if (s.FinalAt != Ending.Never)
            {
                Final(p, app, r, s, game, now - s.FinalAt);
            }
        }

        /// <summary>The end's "never" (the session's).</summary>
        private static class Ending
        {
            public const float Never = ButterflyCatchSession.Never;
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

        /// <summary>A meadow's insects shifted by <paramref name="dx"/>: their soft shadows and the flying ones, or (<paramref name="caught"/>) those in their catch animation.</summary>
        private static void Insects(IPainter p, ButterflyRegions r, ButterflyMotion motion, float dx, IReadOnlyList<ButterflyInsect> insects, bool caught)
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

            DrawPoses(p, r, insects, s_poses, caught);
            if (dx != 0f)
            {
                p.PopTransform();
            }
        }

        /// <summary>
        /// Insects drawn from their poses (<paramref name="poses"/>[i] is <paramref name="insects"/>[i]'s): the shadows of those
        /// flying, then the flying ones; or (<paramref name="caught"/>) those in their catch animation, drawn over the page's top
        /// and tray as they fly to the goal. The bench draws the demo's loop with it too.
        /// </summary>
        public static void DrawPoses(IPainter p, ButterflyRegions r, IReadOnlyList<ButterflyInsect> insects, IReadOnlyList<ButterflyPose> poses, bool caught)
        {
            if (!caught)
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
            }

            for (int i = 0; i < insects.Count; i++)
            {
                ButterflyInsect insect = insects[i];
                ButterflyPose pose = poses[i];
                if (pose.State == ButterflyState.Gone || (pose.State == ButterflyState.Caught) != caught)
                {
                    continue;
                }

                if (insect.Bee)
                {
                    DrawBee(p, r, pose);
                }
                else
                {
                    DrawButterfly(p, r, insect.Color, pose);
                }
            }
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

        /// <summary>The aim: the current net at the held finger at 70 %, the insects inside it lit (a bee in red with its "!").</summary>
        private static void Aim(IPainter p, ButterflyRegions r, ButterflyCatchSession s, ButterflyCatchGame game, float now)
        {
            if (!(s.Held is (float X, float Y) held) || now - s.HeldAt < ButterflyField.HoldSeconds || !r.Meadow.Contains(held.X, held.Y))
            {
                return;
            }

            p.Mark("ui.minigame.butterfly.aim");
            NetShape net = game.Net;
            float fx = r.FieldX(held.X), fy = r.FieldY(held.Y);
            IReadOnlyList<int> hits = s.AimHits(net, fx, fy);
            for (int h = 0; h < hits.Count; h++)
            {
                int id = hits[h];
                ButterflyPose pose = s.Motion.Pose(id);
                bool bee = game.Insects[id].Bee;
                float cx = r.ScreenX(pose.X), cy = r.ScreenY(pose.Y), radius = 70f * r.K;
                p.StrokeCircle(cx, cy, radius, 5f * r.K, bee ? C.ButterflyAimBee : C.ButterflyAimHit);
                if (bee)
                {
                    p.Text("!", cx + (radius * 0.8f), cy - (radius * 0.8f), NavigationSkin.Balance, C.TextOnColor, radius, radius * 0.9f / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
                }
            }

            p.PushAlpha(ButterflyCatchLook.AimAlpha);
            NetPicture(p, net, held.X, held.Y, ButterflyNets.AimScale * r.K);
            p.PopAlpha();
        }

        /// <summary>The thrown net flying from the tray to its point, holding a moment, then fading (his demo's).</summary>
        private static void Shot(IPainter p, ButterflyRegions r, ButterflyCatchSession s, float now)
        {
            float t = now - s.ShotAt;
            if (s.ShotAt == ButterflyCatchSession.Never || t >= ButterflyCatchLook.ThrowEnd)
            {
                return;
            }

            p.Mark("ui.minigame.butterfly.net");
            float a = ButterflyCatchLook.ThrowAlong(t);
            (float fromX, float fromY) = r.ThrowFrom;
            float x = fromX + ((s.ShotX - fromX) * a), y = fromY + ((s.ShotY - fromY) * a);
            p.PushAlpha(ButterflyCatchLook.ThrowAlpha(t));
            NetPicture(p, s.ShotNet, x, y, ButterflyNets.AimScale * r.K * ButterflyCatchLook.ThrowScale(t));
            p.PopAlpha();
        }

        /// <summary>A net picture centred at (x, y) at <paramref name="scale"/> screen pixels a picture pixel (its outline while it loads).</summary>
        private static void NetPicture(IPainter p, NetShape net, float x, float y, float scale)
        {
            Box box = Box.FromCenter(x, y, ButterflyNets.Width(net) * scale, ButterflyNets.Height(net) * scale);
            if (!Stretch(p, Net(net, false), box))
            {
                p.StrokeRound(box.Inset(32f * scale), Math.Min(box.Width, box.Height) * 0.3f, 6f * scale / ButterflyNets.AimScale, C.ButterflyNetGlow);
            }
        }

        /// <summary>The throw's caption over its point: the group bonus or the bee's warning, rising and fading.</summary>
        private static void Captions(IPainter p, ButterflyRegions r, ButterflyCatchSession s, float now)
        {
            float t = now - s.CaptionAt;
            if (s.CaptionAt == ButterflyCatchSession.Never || t >= ButterflyCatchLook.CaptionSeconds || s.Caption.Length == 0)
            {
                return;
            }

            p.Mark("ui.minigame.butterfly.caption");
            float alpha = Math.Min(1f, (ButterflyCatchLook.CaptionSeconds - t) / 0.3f);
            float y = s.ShotY - ((90f + (70f * t)) * r.K);
            float x = Math.Max(r.Safe.Left + (260f * r.K), Math.Min(r.Safe.Right - (260f * r.K), s.ShotX));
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
            // last his final), each popping as the fill reaches it.
            p.Mark("ui.minigame.butterfly.bar");
            int meadows = game.Meadows.Count;
            int meadow = passage >= 0f && s.Leaving == null ? s.PassageFrom : game.Meadow;
            int total = game.Meadows[meadow].Butterflies;
            int landed = game.Meadow == meadow ? s.Landed() : total;
            float share = s.Fill.Shown(ButterflyCatchLook.Progress(meadow, landed, total, meadows), now);
            Slice3(p, Ui("track"), r.Track);
            if (share > 0f)
            {
                Box fill = r.FillSpan;
                p.PushClip(new Box(fill.Left, fill.Top - r.K, fill.Left + (fill.Width * share), fill.Bottom + r.K));
                Slice3(p, Ui("fill"), fill);
                p.PopClip();
            }

            p.Mark("ui.minigame.butterfly.chest");
            for (int i = 0; i < meadows; i++)
            {
                bool final = i == meadows - 1;
                float at = ButterflyCatchLook.CheckpointShare(i, meadows);
                Box chest = r.Chest(at, final);
                float pop = ButterflyCatchLook.Pop(s.Fill.SinceReached(final ? 1f : at, now), 0.6f);
                p.PushTransform(0f, 0f, pop, chest.CenterX, chest.CenterY);
                Kit.OwnerPicture(p, Ui(final ? "final" : "chest"), chest);
                p.PopTransform();
            }

            // The goals' plaque: the meadow, the butterfly flying in (else the next one free) and the catches landed.
            p.Mark("ui.minigame.butterfly.pill");
            Slice3(p, Ui("pill"), r.Goal);
            Letters(p, r.GoalText, s.MeadowText.For(meadow + 1), 42f * r.K, C.ButterflyPlaqueInk);
            float goalPop = ButterflyCatchLook.Pop(now - s.CaughtAt, 0.35f);
            p.PushTransform(0f, 0f, goalPop, r.GoalIcon.CenterX, r.GoalIcon.CenterY);
            Kit.OwnerPicture(p, Whole(GoalColor(s, game)), r.GoalIcon);
            p.PopTransform();
            Letters(p, r.GoalCount, s.CountText.For(landed, total), 44f * r.K, C.ButterflyPlaqueInk);
        }

        /// <summary>The goal's butterfly: the one flying in to it, else the first still free, else the meadow's first.</summary>
        private static ButterflyColor GoalColor(ButterflyCatchSession s, ButterflyCatchGame game)
        {
            IReadOnlyList<ButterflyInsect> insects = game.Insects;
            for (int i = 0; i < insects.Count; i++)
            {
                if (!insects[i].Bee && s.Motion.Pose(insects[i].Id).State == ButterflyState.Caught)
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

            if (game.Nets > 0 && s.FinalAt == ButterflyCatchSession.Never)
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

                // The net in the hand is gone while it flies.
                bool flying = s.ShotAt != ButterflyCatchSession.Never && now - s.ShotAt < ButterflyCatchLook.ThrowEnd;
                if (!flying)
                {
                    p.PushTransform(0f, 0f, breath, net.CenterX, net.CenterY);
                    Kit.OwnerPicture(p, Net(game.Net, true), net);
                    p.PopTransform();
                }

                if (game.Nets > 1)
                {
                    Letters(p, r.NextLabel, PlaytestText.T("minigame.butterfly.next"), 36f * r.K, C.TextOnColor);
                    Letters(p, r.NextArrow, "‹", 84f * r.K, C.TextOnColor);
                    Kit.OwnerPicture(p, Net(game.NextNet, true), r.NextNet);
                }
            }
        }

        /// <summary>The passage's banner: the meadow done with its reward popping out of its chest, then the next meadow's name.</summary>
        private static void PassageBanner(IPainter p, ButterflyRegions r, ButterflyCatchSession s, ButterflyCatchGame game, float t)
        {
            p.Mark("ui.minigame.butterfly.passage");
            float alpha = Math.Min(1f, Math.Min(t / 0.2f, (ButterflyCatchLook.PassageSeconds - t) / 0.3f));
            float cy = r.ScreenY(ButterflyField.FlightTop + 160f);
            p.PushAlpha(alpha);
            bool done = t < ButterflyCatchLook.PanTo;
            string line = done ? s.DoneText.For(s.PassageFrom + 1) : s.MeadowText.For(game.Meadow + 1);
            Letters(p, Box.FromCenter(r.Screen.CenterX, cy, 700f * r.K, 90f * r.K), line, 70f * r.K, C.TextOnColor);
            if (done && s.PassageFrom < game.Meadows.Count)
            {
                float size = 150f * r.K * ButterflyCatchLook.Pop(t, 0.6f);
                SlingshotScreen.RewardIcon(p, game.Meadows[s.PassageFrom].Reward, Box.FromCenter(r.Screen.CenterX, cy + (150f * r.K), size, size));
            }

            p.PopAlpha();
        }

        /// <summary>The end: every meadow cleared, the final chest with its reward, and Play again.</summary>
        private static void Final(IPainter p, DesignApp app, ButterflyRegions r, ButterflyCatchSession s, ButterflyCatchGame game, float t)
        {
            p.Mark("ui.minigame.butterfly.final");
            float alpha = Math.Min(1f, t / 0.4f);
            p.PushAlpha(alpha * 0.55f);
            p.FillRect(r.Screen, C.ButterflyVeil);
            p.PopAlpha();
            p.PushAlpha(alpha);
            float cy = r.ScreenY(ButterflyField.FlightTop + 200f);
            Letters(p, Box.FromCenter(r.Screen.CenterX, cy, 760f * r.K, 90f * r.K), PlaytestText.T("minigame.butterfly.all"), 68f * r.K, C.TextOnColor);
            float size = 300f * r.K * ButterflyCatchLook.Pop(t - 0.2f, 0.7f);
            Box chest = Box.FromCenter(r.Screen.CenterX, cy + (260f * r.K), size, size * 0.88f);
            Kit.OwnerPicture(p, Ui("final"), chest);
            SlingshotPhysicsCheckpointsLabel(p, r, game, chest);
            var button = Box.FromCenter(r.Screen.CenterX, chest.Bottom + (130f * r.K), 460f * r.K, 130f * r.K);
            Kit.PrimaryButton(p, button, PlaytestText.T("minigame.butterfly.again"), app.DrawingCovered || t < 0.6f ? (Action?)null : s.Restart);
            p.PopAlpha();
        }

        /// <summary>The final chest's reward under it.</summary>
        private static void SlingshotPhysicsCheckpointsLabel(IPainter p, ButterflyRegions r, ButterflyCatchGame game, Box chest)
        {
            if (game.Meadows.Count == 0)
            {
                return;
            }

            SlingshotStage reward = game.Meadows[game.Meadows.Count - 1].Reward;
            float icon = 90f * r.K;
            SlingshotScreen.RewardIcon(p, reward, Box.FromCenter(chest.CenterX, chest.Bottom + (10f * r.K), icon, icon));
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

            var aim = new ExplainItem(PlaytestText.T("minigame.butterfly.explain.aim")) { CaptionUnits = 44f };
            float art = p.U(220f);
            aim.Art(Box.FromCenter(safe.CenterX, r.ScreenY(870f), art, art * 0.55f), (pp, box) =>
            {
                NetShape net = ButterflyNets.At(0);
                float k = Math.Min(box.Width / ButterflyNets.Width(net), box.Height / ButterflyNets.Height(net));
                NetPicture(pp, net, box.CenterX, box.CenterY, k);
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
