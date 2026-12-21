using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Flower Pop's game (<see cref="FlowerPopGame"/>) with what its page needs beside it: the page's own clock (it stops while
    /// the page is covered or away), the chosen flower, the watering being shown (the pond before it and its plan), the sakura
    /// wave between stages and the end. The state is kept in the app's data folder (<c>flower-pop.txt</c>, written whole and
    /// swapped in with a <c>.bak</c>, as Rooftop Romance's), a watering written with its can spent before its show (the owner's
    /// README: "save the result, the spend and the operation's id atomically before playing"), and a stage's chest credited
    /// once under its key (<see cref="EventRewards"/>) when the pond is cleared, before the wave shows it.
    /// </summary>
    public sealed class FlowerPopSession
    {
        private const string FileName = "flower-pop.txt";

        /// <summary>No time yet (the page's clock starts at 0, so −1 would be a real time).</summary>
        public const float Never = float.MinValue;

        private readonly string? _folder;
        private float _lastApp = Never;
        private float _clock;

        public FlowerPopSession(string? folder)
        {
            _folder = folder;
            string[]? lines = folder == null ? null : Read(Path.Combine(folder, FileName)) ?? Read(Path.Combine(folder, FileName + ".bak"));
            Game = FlowerPopGame.Parse(lines);
        }

        public FlowerPopGame Game { get; private set; }

        /// <summary>The page's clock in seconds (it runs only while the page shows).</summary>
        public float Clock => _clock;

        /// <summary>The chosen flower (−1 none) and when it was chosen (the ring's breath).</summary>
        public int Selected { get; private set; } = -1;

        /// <summary>The watering being shown: its plan, the pond before it, when it started on the page's clock.</summary>
        public FlowerPopPlan? Plan { get; private set; }

        public FlowerCell[] Before { get; } = new FlowerCell[FlowerPopRules.Cells];

        public float PlayAt { get; private set; } = Never;

        /// <summary>The sakura wave: when it starts (after the last ray), the stage it closes (0-based) and the chest that stage won.</summary>
        public float PassageAt { get; private set; } = Never;

        public int PassageFrom { get; private set; }

        public FlowerPopReward? PassageReward { get; private set; }

        /// <summary>When the end showed (every stage cleared: the royal chest's reward and Play again).</summary>
        public float FinalAt { get; private set; } = Never;

        /// <summary>When a tap found no can (the can's shake).</summary>
        public float EmptyAt { get; private set; } = Never;

        /// <summary>Whether the last write failed (the next watering retries it).</summary>
        public bool Unsaved { get; private set; }

        /// <summary>The bar's fill in motion.</summary>
        public ProgressMotion Fill { get; } = new ProgressMotion();

        internal readonly CachedText StageText = new CachedText("minigame.flowerpop.stage");
        internal readonly CachedText CountText = new CachedText("minigame.flowerpop.count");
        internal readonly CachedText CansText = new CachedText("minigame.flowerpop.cans");
        internal readonly CachedText NextText = new CachedText("minigame.flowerpop.next");
        internal readonly CachedText CoinsText = new CachedText("minigame.flowerpop.coins");

        /// <summary>The watering's time on the page's clock (−1 when none plays).</summary>
        public float Playing(float now) => Plan != null && now >= PlayAt && now - PlayAt < FlowerPopLook.ShowSeconds(Plan.EndMs) ? now - PlayAt : -1f;

        /// <summary>The wave's time (−1 when it does not run). The last stage's wave stops in the middle (the end shows over it).</summary>
        public float Passage(float now)
        {
            if (PassageAt == Never)
            {
                return -1f;
            }

            // While it waits for its start (the last ray's 0.42 s) the next pond is already laid out: the wave stands above the
            // screen, every bud still shut.
            float t = Math.Max(0f, now - PassageAt);
            if (FinalAt != Never)
            {
                return Math.Min(t, FlowerPopLook.PassageSeconds / 2f);
            }

            return t < FlowerPopLook.PassageSeconds + FlowerPopLook.BloomSeconds ? t : -1f;
        }

        /// <summary>Whether taps on the pond wait (a watering shows, the wave runs, or the end shows).</summary>
        public bool Busy(float now) => Plan != null || PassageAt != Never || FinalAt != Never;

        /// <summary>
        /// Moves the page's clock with the app's (only while <paramref name="running"/>: not under a card, not away) and plays the
        /// show on: a watering's end, the wave after a cleared pond (the next pond laid out and written as it starts), the end.
        /// </summary>
        public void Advance(float appNow, bool running)
        {
            if (_lastApp != Never && running)
            {
                _clock += Math.Max(0f, Math.Min(0.25f, appNow - _lastApp));
            }

            _lastApp = appNow;
            float now = _clock;
            if (Plan != null && now - PlayAt >= FlowerPopLook.ShowSeconds(Plan.EndMs))
            {
                Plan = null;
                PlayAt = Never;
            }

            if (Plan == null && PassageAt == Never && Game.Cleared)
            {
                StartPassage(now + FlowerPopLook.PassageDelay);
            }

            if (PassageAt != Never && FinalAt == Never && Game.Finished && now - PassageAt >= FlowerPopLook.PassageSeconds / 2f)
            {
                FinalAt = now;
            }

            if (PassageAt != Never && FinalAt == Never && now - PassageAt >= FlowerPopLook.PassageSeconds + FlowerPopLook.BloomSeconds)
            {
                PassageAt = Never;
                PassageReward = null;
            }
        }

        /// <summary>The wave from <paramref name="at"/>: the stage closed and its chest kept for the plaque; the next pond laid out and written.</summary>
        private void StartPassage(float at)
        {
            PassageAt = at;
            PassageFrom = Game.Stage;
            PassageReward = FlowerPopPlanData.Reward(Game.Stage);
            Selected = -1;
            if (!Game.Finished && Game.Advance())
            {
                Unsaved = !Save();
            }
        }

        /// <summary>
        /// A tap on pad <paramref name="cell"/> (−1: the pond elsewhere): a flower not chosen is chosen (free), the chosen one is
        /// watered (one can, the chain's show starts; the state written first, a cleared stage's chest credited once), anything
        /// else clears the choice. Taps wait while something plays.
        /// </summary>
        public void Tap(int cell, EventRewards? rewards, string playerId, ISoundOut? sound)
        {
            float now = _clock;
            if (Busy(now))
            {
                return;
            }

            if (cell < 0 || cell >= FlowerPopRules.Cells || !Game.Board[cell].IsFlower)
            {
                Selected = -1;
                return;
            }

            if (Selected != cell)
            {
                Selected = cell;
                sound?.Play(SoundCue.Tap);
                return;
            }

            if (Game.Cans <= 0)
            {
                EmptyAt = now;
                sound?.Play(SoundCue.Refused);
                return;
            }

            for (int i = 0; i < FlowerPopRules.Cells; i++)
            {
                Before[i] = Game.Board[i];
            }

            int stage = Game.Stage;
            FlowerPopPlan? plan = Game.Water(cell);
            if (plan == null)
            {
                return;
            }

            Unsaved = !Save();
            if (Game.Cleared && FlowerPopPlanData.Reward(stage) is FlowerPopReward reward && rewards != null)
            {
                try
                {
                    rewards.Credit(FlowerPopGame.RewardKey(stage, playerId), FlowerPopPlanData.RewardId(stage), reward.Coins, reward.Boosters, null);
                }
                catch (IOException)
                {
                    // The reward stays credited once in memory; the next write of the save takes it.
                }
            }

            Plan = plan;
            PlayAt = now;
            Selected = -1;
            sound?.Play(SoundCue.Tap);
        }

        private Action[]? _taps;

        /// <summary>The pond's tap actions (a pad's each, then the pond elsewhere), made once for the app.</summary>
        public Action[] Taps(DesignApp app)
        {
            if (_taps == null)
            {
                _taps = new Action[FlowerPopRules.Cells + 1];
                for (int i = 0; i <= FlowerPopRules.Cells; i++)
                {
                    int cell = i < FlowerPopRules.Cells ? i : -1;
                    _taps[i] = () => Tap(cell, app.Meta.Events, app.Meta.Save.LocalPlayerId, app.Sound);
                }
            }

            return _taps;
        }

        /// <summary>Adds cans (a win's tokens) and writes them.</summary>
        public void AddCans(int cans)
        {
            Game.AddCans(cans);
            Unsaved = !Save();
        }

        /// <summary>The prototype's test: ten cans on a tap on the empty can.</summary>
        public void Refill() => AddCans(FlowerPopPlanData.TestCans);

        /// <summary>Play again after the end: the first pond, the cans kept.</summary>
        public void Restart()
        {
            Game.Restart();
            FinalAt = Never;
            PassageAt = Never;
            PassageReward = null;
            Plan = null;
            Selected = -1;
            Fill.Shown(0f, _clock);
            Unsaved = !Save();
        }

        /// <summary>The preview's broken disk: every write fails while it is on.</summary>
        public bool FailWrites { get; set; }

        /// <summary>Writes the state (whole, then swapped in); false when it could not be written.</summary>
        private bool Save()
        {
            if (_folder == null)
            {
                return true;
            }

            try
            {
                if (FailWrites)
                {
                    throw new IOException("the preview's broken disk");
                }

                Directory.CreateDirectory(_folder);
                string path = Path.Combine(_folder, FileName), part = path + ".part";
                using (var stream = new FileStream(part, FileMode.Create, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(stream, new System.Text.UTF8Encoding(false)))
                {
                    foreach (string line in Game.Format())
                    {
                        writer.WriteLine(line);
                    }

                    writer.Flush();
                    stream.Flush(true);
                }

                if (File.Exists(path))
                {
                    File.Replace(part, path, path + ".bak");
                }
                else
                {
                    File.Move(part, path);
                }

                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }

        /// <summary>A written state's lines, or null when the file is missing or unreadable (then the backup is read).</summary>
        private static string[]? Read(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return null;
                }

                string[] lines = File.ReadAllLines(path);
                return Array.Exists(lines, l => l.StartsWith("stage=", StringComparison.Ordinal)) ? lines : null;
            }
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
        }
    }

    /// <summary>
    /// Flower Pop's page (the owner's Flower_Pop.zip of 2026-12-19, "Bloomlings · Flower Pop · Японский пруд", catalogue game 10):
    /// his pond covering the screen; the game's (i) and red round close (his word: "use our navigation buttons from the game")
    /// round his title plank; his bar with two chests and the royal one; his plaque with the stage, the flower and the flowers
    /// left; five by five pads with his koi gliding under them; the flowers composed from his parts, each with its number; the
    /// chosen flower in his ring with his arrows along its rays; his can with the cans left. A tap chooses a flower, a second
    /// tap waters it: his drop arcs from the can's spout, the flower swells and is gone, his petals fly along its rays cell by
    /// cell, each flower they meet popping in turn. A cleared pond brings his sakura wave from the top down, slowing in the
    /// middle with the plaque of the next stage (or the chest just won), the next pond's buds opening row by row behind it.
    /// </summary>
    public static class FlowerPopScreen
    {
        public static readonly string Pond = PainterBase.DecorPrefix + OwnerPictures.FlowerPopPondFile;

        private static readonly string[] Flowers = Array.ConvertAll(FlowerPopData.Letters, l => PainterBase.DecorPrefix + OwnerPictures.FlowerPopFlower(l));
        private static readonly string[] Digits = { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };
        private static readonly Dictionary<string, string> ArtNames = new Dictionary<string, string>(StringComparer.Ordinal);

        /// <summary>One of his page's pictures by its piece (<see cref="OwnerPictures.FlowerPopUi"/>).</summary>
        public static string Art(string piece)
        {
            if (!ArtNames.TryGetValue(piece, out string? name))
            {
                name = PainterBase.DecorPrefix + OwnerPictures.FlowerPopUi(piece);
                ArtNames[piece] = name;
            }

            return name;
        }

        /// <summary>A flower type's picture.</summary>
        public static string Flower(int type) => Flowers[type];

        /// <summary>The page's layout on this screen.</summary>
        public static FlowerPopRegions Regions(IPainter p) =>
            FlowerPopLook.Page(new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets));

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            FlowerPopSession s = app.FlowerPop;
            FlowerPopGame game = s.Game;
            s.Advance(app.Now, !app.DrawingCovered);
            float now = s.Clock;
            p.Mark("ui.minigame.flowerpop");
            FlowerPopRegions r = Regions(p);
            var screen = new Box(0f, 0f, p.Width, p.Height);
            p.Hit(screen, () => { });
            Ground(p, screen);
            if (!app.DrawingCovered && s.FinalAt == FlowerPopSession.Never)
            {
                // The pond's taps: a pad's square chooses or waters its flower, the pond elsewhere clears the choice (made once).
                Action[] taps = s.Taps(app);
                p.Hit(r.Pond, taps[FlowerPopRules.Cells]);
                for (int i = 0; i < FlowerPopRules.Cells; i++)
                {
                    p.Hit(r.Hit(i), taps[i]);
                }
            }

            Koi(p, r, now);
            Pads(p, r, s, game, now);
            float t = s.Passage(now);
            if (t >= 0f)
            {
                Wave(p, app, r, s, game, t);
            }

            Top(p, app, r, s, game, now, t);
            Bottom(p, app, r, s, game, now);
            Middle(p, r, s, game, now);
            if (s.FinalAt != FlowerPopSession.Never)
            {
                Final(p, app, r, s, now - s.FinalAt);
            }
        }

        /// <summary>His pond covering the screen (cut at its edges), the water's colours while it loads.</summary>
        private static void Ground(IPainter p, Box screen)
        {
            p.Mark("ui.minigame.flowerpop.ground");
            p.FillRoundGradient(screen, 0f, C.FlowerPopWater, C.FlowerPopWaterDeep);
            if (p.SpriteSize(Pond) is (int w, int h) && w > 0 && h > 0)
            {
                float k = Math.Max(screen.Width / w, screen.Height / h);
                p.Sprite(Pond, Box.FromCenter(screen.CenterX, screen.CenterY, w * k, h * k));
            }
        }

        /// <summary>His two koi gliding slowly under the pads.</summary>
        private static void Koi(IPainter p, FlowerPopRegions r, float now)
        {
            p.Mark("ui.minigame.flowerpop.koi");
            for (int which = 0; which < 2; which++)
            {
                (float x, float y, float degrees) = FlowerPopLook.Koi(which, now);
                string name = Art(which == 0 ? "koi-a" : "koi-b");
                float w = 47f * r.K, h = w * (which == 0 ? 298f / 162f : 295f / 162f);
                float cx = r.ScreenX(x), cy = r.ScreenY(y);
                p.PushRotate(degrees, cx, cy);
                p.PushAlpha(0.85f);
                Kit.OwnerPicture(p, name, Box.FromCenter(cx, cy, w, h));
                p.PopAlpha();
                p.PopTransform();
            }
        }

        /// <summary>
        /// The pads with their soft shadows, the flowers on them (the pond before a watering while it shows, each flower swelling
        /// and gone at its hit, the ripple and its petals' burst), the chosen flower's ring and arrows, and the watering's drop
        /// and ray petals over them.
        /// </summary>
        private static void Pads(IPainter p, FlowerPopRegions r, FlowerPopSession s, FlowerPopGame game, float now)
        {
            p.Mark("ui.minigame.flowerpop.pad");
            float pad = FlowerPopLook.PadSize * r.K;
            for (int i = 0; i < FlowerPopRules.Cells; i++)
            {
                (float x, float y) = r.Cell(i);
                p.PushAlpha(0.45f);
                p.Picture("ui.minigame.flowerpop.pad.shadow", Box.FromCenter(x, y + (10f * r.K), pad * 1.08f, pad * 1.08f), (w, h) => UiRaster.RoundShadow(w, h, w * 0.14f, h * 0.14f, w * 0.36f, w * 0.08f, 1f, C.FlowerPopShadow));
                p.PopAlpha();
                Kit.OwnerPicture(p, Art("pad"), Box.FromCenter(x, y, pad, pad));
            }

            float play = s.Playing(now);
            FlowerPopPlan? plan = play >= 0f ? s.Plan : null;
            float wave = s.Passage(now);
            p.Mark("ui.minigame.flowerpop.flower");
            for (int i = 0; i < FlowerPopRules.Cells; i++)
            {
                FlowerCell cell = plan != null ? s.Before[i] : game.Board[i];
                if (!cell.IsFlower)
                {
                    continue;
                }

                float scale = 1f;
                float ms = FlowerPopLook.PlanMs(play);
                if (plan != null)
                {
                    int hit = plan.HitAt(i);
                    if (hit >= 0 && ms >= hit)
                    {
                        float pop = (ms - hit) / FlowerPopData.PopMs;
                        Flash(p, r, i, ms - hit);
                        Ripple(p, r, i, (ms - hit) / 1000f);
                        Burst(p, r, i, (ms - hit) / 1000f);
                        if (pop >= 1f)
                        {
                            continue;
                        }

                        scale = FlowerPopLook.PopScale(pop);
                    }
                }
                else if (wave >= 0f && s.FinalAt == FlowerPopSession.Never)
                {
                    // The next pond's buds open once the foam has gone over their row, left to right a moment apart.
                    float span = FlowerPopLook.WaveSpan(r);
                    (float _, float cy) = r.Cell(i);
                    float crossed = FlowerPopLook.WaveAt(cy, r.PondMiddle, span) * FlowerPopLook.PassageSeconds;
                    scale = FlowerPopLook.Bloom(wave - crossed - (0.05f * (i % FlowerPopRules.Side)));
                    if (scale <= 0.01f)
                    {
                        continue;
                    }
                }

                if (i == s.Selected)
                {
                    scale *= FlowerPopLook.SelectedScale;
                }

                FlowerAt(p, r, cell, i, scale);
            }

            if (s.Selected >= 0 && plan == null && wave < 0f)
            {
                Selection(p, r, game, s.Selected, now);
            }

            if (plan != null)
            {
                Water(p, r, plan, FlowerPopLook.PlanMs(play));
                Chain(p, r, plan, FlowerPopLook.PlanMs(play));
            }
        }

        /// <summary>A flower on pad <paramref name="i"/> at <paramref name="scale"/>: its soft shadow, its picture and its number.</summary>
        private static void FlowerAt(IPainter p, FlowerPopRegions r, FlowerCell cell, int i, float scale)
        {
            (float x, float y) = r.Cell(i);
            float size = FlowerPopLook.FlowerSize * r.K;
            p.PushTransform(0f, 0f, scale, x, y);
            p.PushAlpha(0.4f);
            p.Picture("ui.minigame.flowerpop.flower.shadow", Box.FromCenter(x, y + (6f * r.K), size * 0.9f, size * 0.9f), (w, h) => UiRaster.RoundShadow(w, h, w * 0.2f, h * 0.2f, w * 0.3f, w * 0.06f, 1f, C.FlowerPopShadow));
            p.PopAlpha();
            Kit.OwnerPicture(p, Flower(cell.Type), Box.FromCenter(x, y, size, size));
            Number(p, r, x, y + (FlowerPopLook.DigitDrop * r.K), cell.Reach);
            p.PopTransform();
        }

        /// <summary>The number on a flower's core (dark, in a pale gold outline, never turned).</summary>
        private static void Number(IPainter p, FlowerPopRegions r, float x, float y, int reach)
        {
            string digit = reach >= 0 && reach < Digits.Length ? Digits[reach] : "?";
            float h = FlowerPopLook.DigitSize * r.K;
            p.Text(digit, x, y, NavigationSkin.Balance, C.FlowerPopDigit, h * 1.4f, h / p.U(NavigationSkin.Balance.Size), s_digitLook);
        }

        /// <summary>The chosen flower: his ring breathing round it and his arrows along its rays (turned d × 45°).</summary>
        private static void Selection(IPainter p, FlowerPopRegions r, FlowerPopGame game, int i, float now)
        {
            FlowerCell cell = game.Board[i];
            if (!cell.IsFlower)
            {
                return;
            }

            p.Mark("ui.minigame.flowerpop.select");
            (float x, float y) = r.Cell(i);
            float ring = FlowerPopLook.RingSize * r.K * FlowerPopLook.Breath(now);
            Kit.OwnerPicture(p, Art("ring"), Box.FromCenter(x, y, ring, ring));
            float arrow = FlowerPopLook.ArrowSize * r.K, reach = FlowerPopLook.ArrowReach * r.K;
            float h = arrow * 100f / 128f;
            for (int d = 0; d < 8; d++)
            {
                if (!FlowerPopRules.HasRay(cell.Type, d))
                {
                    continue;
                }

                (int dx, int dy) = FlowerPopRules.Step(d);
                float ax = x + (dx * reach), ay = y + (dy * reach);
                p.PushRotate(FlowerPopLook.ArrowDegrees(d), ax, ay);
                Kit.OwnerPicture(p, Art("arrow"), Box.FromCenter(ax, ay, arrow, h));
                p.PopTransform();
            }
        }

        /// <summary>A popped flower's ripple on its pad (a pale ring growing and fading).</summary>
        private static void Ripple(IPainter p, FlowerPopRegions r, int i, float t)
        {
            const float Seconds = 0.5f;
            if (t >= Seconds)
            {
                return;
            }

            (float x, float y) = r.Cell(i);
            float u = t / Seconds;
            p.PushAlpha(0.7f * (1f - u));
            p.StrokeCircle(x, y, (40f + (55f * u)) * r.K, (6f - (4f * u)) * r.K, C.FlowerPopRipple);
            p.PopAlpha();
        }

        /// <summary>His petals bursting out of a popped flower (five, fading in 0.4 s).</summary>
        private static void Burst(IPainter p, FlowerPopRegions r, int i, float t)
        {
            const float Seconds = 0.4f;
            if (t >= Seconds)
            {
                return;
            }

            p.Mark("ui.minigame.flowerpop.petal");
            (float x, float y) = r.Cell(i);
            float u = t / Seconds, far = (30f + (60f * (1f - ((1f - u) * (1f - u))))) * r.K, size = 30f * r.K * (1f - (0.4f * u));
            p.PushAlpha(1f - (u * u));
            for (int k = 0; k < 5; k++)
            {
                double a = (2.0 * Math.PI * k / 5.0) + (i * 0.7);
                float px = x + ((float)Math.Cos(a) * far), py = y + ((float)Math.Sin(a) * far);
                p.PushRotate((float)(a * 180.0 / Math.PI) + (300f * u), px, py);
                Kit.OwnerPicture(p, Art("petal"), Box.FromCenter(px, py, size, size * 208f / 238f));
                p.PopTransform();
            }

            p.PopAlpha();
        }

        /// <summary>
        /// The watering at model time <paramref name="ms"/> (played <see cref="FlowerPopLook.ShowSlow"/> times slower than his): the
        /// drop arcing from the can's spout to the tapped flower with a trail of fading ghosts behind it, its splash where it lands
        /// (a ring and droplets thrown out), each pad a ray reaches glowing a moment, and the rays' petals flying cell by cell, each
        /// with smaller petals trailing it (the owner's word of 2026-12-20: "spectacular, beautiful, addictive").
        /// </summary>
        private static void Water(IPainter p, FlowerPopRegions r, FlowerPopPlan plan, float ms)
        {
            if (plan.Hits.Count > 0)
            {
                (float sx, float sy) = r.Spout;
                (float fx, float fy) = r.Cell(plan.Hits[0].Cell);
                float w = FlowerPopLook.DropSize * r.K;
                if (ms < FlowerPopData.WaterMs)
                {
                    p.Mark("ui.minigame.flowerpop.drop");
                    float u = ms / FlowerPopData.WaterMs;
                    for (int k = FlowerPopLook.DropTrail; k >= 1; k--)
                    {
                        float back = u - (k * FlowerPopLook.DropTrailStep);
                        if (back <= 0f)
                        {
                            continue;
                        }

                        (float gx, float gy) = FlowerPopLook.Drop(sx, sy, fx, fy, back, r.K);
                        float fade = 1f - (k / (float)(FlowerPopLook.DropTrail + 1));
                        p.PushAlpha(0.45f * fade);
                        float gw = w * (0.45f + (0.45f * fade));
                        Kit.OwnerPicture(p, Art("drop"), Box.FromCenter(gx, gy, gw, gw * 240f / 178f));
                        p.PopAlpha();
                    }

                    (float x, float y) = FlowerPopLook.Drop(sx, sy, fx, fy, u, r.K);
                    Kit.OwnerPicture(p, Art("drop"), Box.FromCenter(x, y, w, w * 240f / 178f));
                }
                else if (ms < FlowerPopData.WaterMs + FlowerPopLook.SplashMs)
                {
                    // The splash: a ring and droplets thrown out round the flower.
                    p.Mark("ui.minigame.flowerpop.drop");
                    float u = (ms - FlowerPopData.WaterMs) / FlowerPopLook.SplashMs;
                    float out1 = 1f - ((1f - u) * (1f - u));
                    p.PushAlpha(0.8f * (1f - u));
                    p.StrokeCircle(fx, fy, (50f + (90f * out1)) * r.K, (9f - (6f * u)) * r.K, C.FlowerPopRipple);
                    p.PopAlpha();
                    p.PushAlpha(1f - (u * u));
                    for (int k = 0; k < 8; k++)
                    {
                        double a = (2.0 * Math.PI * k / 8.0) + 0.3;
                        float far = (40f + (120f * out1)) * r.K, lift = 60f * r.K * (float)Math.Sin(Math.PI * u);
                        float dx = fx + ((float)Math.Cos(a) * far), dy = fy + ((float)Math.Sin(a) * far * 0.7f) - lift;
                        float dw = w * 0.32f * (1f - (0.5f * u));
                        Kit.OwnerPicture(p, Art("drop"), Box.FromCenter(dx, dy, dw, dw * 240f / 178f));
                    }

                    p.PopAlpha();
                }
            }

            p.Mark("ui.minigame.flowerpop.petal");
            float size = FlowerPopLook.PetalSize * r.K;
            for (int k = 0; k < plan.Rays.Count; k++)
            {
                FlowerRay ray = plan.Rays[k];
                if (ms >= ray.EndMs && ms < ray.EndMs + FlowerPopLook.PadGlowMs)
                {
                    // The pad the ray reached glows a moment.
                    (float gx, float gy) = r.Cell(ray.To);
                    float g = (ms - ray.EndMs) / FlowerPopLook.PadGlowMs;
                    p.PushAlpha(0.55f * (1f - g));
                    p.FillCircle(gx, gy, FlowerPopLook.PadSize * r.K * (0.42f + (0.12f * g)), C.FlowerPopFoamCrest);
                    p.PopAlpha();
                }

                if (ms < ray.StartMs || ms >= ray.EndMs + ((ray.EndMs - ray.StartMs) * FlowerPopLook.RayTrailStep * FlowerPopLook.RayTrail))
                {
                    continue;
                }

                (float ax, float ay) = r.Cell(ray.From);
                (float bx, float by) = r.Cell(ray.To);
                float lead = (ms - ray.StartMs) / (ray.EndMs - ray.StartMs);
                for (int t = FlowerPopLook.RayTrail; t >= 0; t--)
                {
                    float u = lead - (t * FlowerPopLook.RayTrailStep);
                    if (u < 0f || u >= 1f)
                    {
                        continue;
                    }

                    float x = ax + ((bx - ax) * u), y = ay + ((by - ay) * u);
                    float fade = 1f - (t / (float)(FlowerPopLook.RayTrail + 1));
                    float sz = size * (t == 0 ? 1f : 0.45f + (0.35f * fade));
                    p.PushAlpha(t == 0 ? 1f : 0.6f * fade);
                    p.PushRotate(FlowerPopLook.PetalDegrees(ray.Direction) + (t * 25f), x, y);
                    Kit.OwnerPicture(p, Art("petal"), Box.FromCenter(x, y, sz, sz * 208f / 238f));
                    p.PopTransform();
                    p.PopAlpha();
                }
            }
        }

        /// <summary>A pop's flash: a pale disc swelling out of the flower and fading (model ms since its hit).</summary>
        private static void Flash(IPainter p, FlowerPopRegions r, int i, float since)
        {
            if (since >= FlowerPopLook.FlashMs)
            {
                return;
            }

            (float x, float y) = r.Cell(i);
            float u = since / FlowerPopLook.FlashMs;
            p.PushAlpha(0.75f * (1f - u));
            p.FillCircle(x, y, FlowerPopLook.FlowerSize * r.K * (0.35f + (0.4f * u)), C.FlowerPopFoamCrest);
            p.PopAlpha();
        }

        /// <summary>
        /// The chain's count: from the second flower popped on, "×N" rising over each popped flower and fading (N its place in
        /// the chain), so a long chain reads as it grows.
        /// </summary>
        private static void Chain(IPainter p, FlowerPopRegions r, FlowerPopPlan plan, float ms)
        {
            bool marked = false;
            for (int k = 1; k < plan.Hits.Count; k++)
            {
                FlowerHit hit = plan.Hits[k];
                float since = ms - hit.AtMs;
                if (since < 0f || since >= FlowerPopLook.ChainMs)
                {
                    continue;
                }

                if (!marked)
                {
                    p.Mark("ui.minigame.flowerpop.chain");
                    p.Mark("font.shop");
                    marked = true;
                }

                (float x, float y) = r.Cell(hit.Cell);
                float u = since / FlowerPopLook.ChainMs;
                float rise = 90f * r.K * (1f - ((1f - u) * (1f - u)));
                float pop = u < 0.2f ? 0.6f + (2f * u * 1.2f) : 1.08f - (0.08f * Math.Min(1f, (u - 0.2f) / 0.2f));
                float h = 64f * r.K * pop;
                p.PushAlpha(u < 0.75f ? 1f : 1f - ((u - 0.75f) / 0.25f));
                p.Text(ChainText(k + 1), x, y - (40f * r.K) - rise, NavigationSkin.Balance, C.FlowerPopTitle, h * 3f, h / p.U(NavigationSkin.Balance.Size), s_titleLook);
                p.PopAlpha();
            }
        }

        /// <summary>"×N" for the chain's count (made once each).</summary>
        private static string ChainText(int n)
        {
            if (n >= s_chain.Length)
            {
                return PlaytestText.F("offer.times", n);
            }

            return s_chain[n] ??= PlaytestText.F("offer.times", n);
        }

        private static readonly string?[] s_chain = new string?[FlowerPopRules.Cells + 1];

        /// <summary>
        /// The sakura wave: its turquoise foam from the top down (his edge, crest and tail colours over a rippling line), his
        /// petals along it, and in its middle his plaque with the chest the stage just won (and what it gave) or the next stage
        /// and its nearest chest; on the last stage the royal chest, stopping in the middle for the end.
        /// </summary>
        private static void Wave(IPainter p, DesignApp app, FlowerPopRegions r, FlowerPopSession s, FlowerPopGame game, float t)
        {
            float q = Math.Min(1f, t / FlowerPopLook.PassageSeconds);
            if (q >= 1f)
            {
                return;
            }

            p.Mark("ui.minigame.flowerpop.wave");
            float span = FlowerPopLook.WaveSpan(r);
            float y = FlowerPopLook.WaveY(q, r.PondMiddle, span);
            float half = FlowerPopLook.FoamHalf * r.K;
            const int Slices = 90;
            float sliceW = r.Screen.Width / Slices;
            for (int k = 0; k < Slices; k++)
            {
                float x0 = r.Screen.Left + (k * sliceW), x1 = x0 + sliceW + 1f;
                float ripple = FlowerPopLook.Ripple((x0 + x1) / 2f, q, r.K);
                float c = y + ripple;
                p.FillRoundGradient(new Box(x0, c - half, x1, c - (half / 2f)), 0f, C.FlowerPopFoamEdge.WithAlpha(0f), C.FlowerPopFoam.WithAlpha(0.93f));
                p.FillRoundGradient(new Box(x0, c - (half / 2f), x1, c), 0f, C.FlowerPopFoam.WithAlpha(0.93f), C.FlowerPopFoamCrest);
                p.FillRoundGradient(new Box(x0, c, x1, c + (half / 2f)), 0f, C.FlowerPopFoamCrest, C.FlowerPopFoamTail.WithAlpha(0.93f));
                p.FillRoundGradient(new Box(x0, c + (half / 2f), x1, c + half), 0f, C.FlowerPopFoamTail.WithAlpha(0.93f), C.FlowerPopFoamTail.WithAlpha(0f));
            }

            p.Mark("ui.minigame.flowerpop.petal");
            float petal = 56f * r.K;
            for (int i = 0; i < FlowerPopLook.WavePetals; i++)
            {
                (float px, float dy, float degrees) = FlowerPopLook.WavePetal(i, q);
                float sx = r.ScreenX(px), sy = y + (dy * r.K);
                float scale = 0.7f + (0.3f * (float)Math.Abs(Math.Sin(i * 1.7)));
                p.PushRotate(degrees, sx, sy);
                Kit.OwnerPicture(p, Art("petal"), Box.FromCenter(sx, sy, petal * scale, petal * scale * 208f / 238f));
                p.PopTransform();
            }

            if (s.FinalAt == FlowerPopSession.Never)
            {
                WavePlaque(p, r, s, game, y);
            }
        }

        /// <summary>His plaque on the wave: the chest the stage won with what it gave, else the next stage with its nearest chest.</summary>
        private static void WavePlaque(IPainter p, FlowerPopRegions r, FlowerPopSession s, FlowerPopGame game, float y)
        {
            p.Mark("ui.minigame.flowerpop.pill");
            Box pill = Box.FromCenter(r.Screen.CenterX, y, 600f * r.K, 136f * r.K);
            Slice3(p, Art("pill"), pill);
            Box chest = new Box(pill.Left + (24f * r.K), pill.Top - (8f * r.K), pill.Left + (176f * r.K), pill.Bottom + (8f * r.K));
            p.Mark("ui.minigame.flowerpop.chest");
            FlowerPopReward? won = s.PassageReward;
            int next = FlowerPopPlanData.NextChest(game.Finished ? FlowerPopPlanData.Stages : s.PassageFrom + 1);
            bool royal = won != null ? won.Royal : next >= 0 && FlowerPopPlanData.Reward(next)!.Royal;
            ChestPicture(p, royal, chest);
            var text = new Box(chest.Right + (10f * r.K), pill.Top, pill.Right - (24f * r.K), pill.Bottom);
            if (won != null)
            {
                RewardRow(p, r, s, won, text);
            }
            else
            {
                Letters(p, text, s.NextText.For(Math.Min(FlowerPopPlanData.Stages, s.PassageFrom + 2)), 54f * r.K, C.FlowerPopInk);
            }
        }

        /// <summary>A chest's reward in a row: the coins and each booster with its count.</summary>
        private static void RewardRow(IPainter p, FlowerPopRegions r, FlowerPopSession s, FlowerPopReward reward, Box row)
        {
            int boosters = Count(reward);
            float icon = Math.Min(row.Height * 0.62f, row.Width / (3.4f + (1.25f * boosters)));
            float x = row.Left + (icon * 0.1f);
            Kit.Petal(p, Box.FromCenter(x + (icon / 2f), row.CenterY, icon, icon));
            x += icon * 1.05f;
            float coinsW = icon * 2.1f;
            Letters(p, new Box(x, row.Top, x + coinsW, row.Bottom), s.CoinsText.For(reward.Coins), Math.Min(44f * r.K, icon * 0.9f), C.FlowerPopInk);
            x += coinsW + (icon * 0.15f);
            foreach ((string id, int n) in Boosters(reward))
            {
                if (n <= 0)
                {
                    continue;
                }

                Kit.BoosterIcon(p, id, Box.FromCenter(x + (icon / 2f), row.CenterY, icon, icon));
                x += icon * 1.25f;
            }
        }

        private static int Count(FlowerPopReward reward)
        {
            int n = 0;
            foreach ((string _, int c) in Boosters(reward))
            {
                n += c > 0 ? 1 : 0;
            }

            return n;
        }

        private static (string Id, int Count)[] Boosters(FlowerPopReward reward) => s_boosters(reward);

        private static readonly Func<FlowerPopReward, (string, int)[]> s_boosters = reward => new[]
        {
            ("extra_slot", reward.Boosters.ExtraSlot), ("shuffle", reward.Boosters.Shuffle), ("return", reward.Boosters.Return), ("bloom_burst", reward.Boosters.BloomBurst),
        };

        /// <summary>His chest or his royal chest fitted in <paramref name="box"/>.</summary>
        private static void ChestPicture(IPainter p, bool royal, Box box) => Kit.OwnerPicture(p, Art(royal ? "royal" : "chest"), box);

        /// <summary>The top: the game's (i) and close round his title plank, his bar with its chests, his plaque.</summary>
        private static void Top(IPainter p, DesignApp app, FlowerPopRegions r, FlowerPopSession s, FlowerPopGame game, float now, float passage)
        {
            Logo(p, r, r.Title);
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, app.DrawingCovered ? (Action?)null : () => app.OpenExplainer(pp => Guide(pp, app)));
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", app.CardClose);

            // The bar: the fill runs to the stages done once a watering's show is over, the chests popping as it reaches them.
            p.Mark("ui.minigame.flowerpop.bar");
            int stages = FlowerPopPlanData.Stages;
            // A cleared pond counts once its chain's show is over (the pond is laid out anew when the wave starts).
            int done = Done(s);

            float share = s.Fill.Shown(FlowerPopLook.Progress(done, stages), now);
            Slice3(p, Art("track"), r.Track);
            if (share > 0f)
            {
                Box fill = r.FillSpan;
                p.PushClip(new Box(fill.Left, fill.Top - r.K, fill.Left + (fill.Width * share), fill.Bottom + r.K));
                Slice3(p, Art("fill"), fill);
                p.PopClip();
            }

            p.Mark("ui.minigame.flowerpop.chest");
            float[] at = s_shares ??= FlowerPopLook.CheckpointShares(stages);
            for (int i = 0; i < stages; i++)
            {
                if (at[i] < 0f)
                {
                    continue;
                }

                bool royal = FlowerPopPlanData.Reward(i)!.Royal;
                float pop = FlowerPop.Pop(s.Fill.SinceReached(at[i], now));
                Box chest = r.Chest(FlowerPopLook.ChestPlace(at[i]), royal);
                p.PushTransform(0f, 0f, pop, chest.CenterX, chest.CenterY);
                ChestPicture(p, royal, chest);
                p.PopTransform();
                if (done > i)
                {
                    float c = chest.Height * 0.5f;
                    Kit.CheckBadge(p, chest.Right - (c * 0.3f), chest.Bottom - (c * 0.3f), c);
                }
            }

            MiniGameStagesCard.TrackHit(p, app, new Box(r.Track.Left, Kit.Touch(p, r.Close).Bottom + r.K, r.Track.Right, r.Pill.Bottom), MiniGameKind.FlowerPop);

            // The plaque: the stage of the pond on show (the next one from the wave's middle), his cut, the flower and the count.
            p.Mark("ui.minigame.flowerpop.pill");
            Slice3(p, Art("pill"), r.Pill);
            bool waveBefore = passage >= 0f && passage < FlowerPopLook.PassageSeconds / 2f;
            int stage = waveBefore || game.Finished ? s.PassageFrom : game.Stage;
            Letters(p, r.StageText, s.StageText.For(Math.Min(stages, stage + 1), stages), 41f * r.K, C.FlowerPopInk);
            Letters(p, r.Cut, "|", 39f * r.K, C.FlowerPopCut);
            Kit.OwnerPicture(p, Flower(0), r.PillIcon);
            Letters(p, r.PillCount, s.CountText.For(Left(s, game, now, waveBefore)), 43f * r.K, C.FlowerPopInk);
        }

        private static float[]? s_shares;

        /// <summary>The stages done as the bar counts them: a cleared pond once its chain's show is over.</summary>
        private static int Done(FlowerPopSession s) => s.Plan != null && s.Game.Cleared ? s.Game.StagesDone - 1 : s.Game.StagesDone;

        /// <summary>
        /// The stages popup of the page's bar (the owner's word of 2026-12-21: "make such a popup for Butterfly Catch and Flower
        /// Pop too"): a row for each stage with a chest, its node the stage's number, its card what the chest gives, on the berry
        /// red well.
        /// </summary>
        internal static MiniGameStagesView Stages(IPainter p, FlowerPopSession s)
        {
            int stages = FlowerPopPlanData.Stages, done = Done(s), reached = 0;
            var rows = new List<MiniGameStageRow>();
            for (int i = 0; i < stages; i++)
            {
                if (!(FlowerPopPlanData.Reward(i) is FlowerPopReward reward))
                {
                    continue;
                }

                var items = new List<RewardCards.Item> { RewardCards.CoinsItem(p, reward.Coins) };
                items.AddRange(RewardCards.BoosterItems(reward.Boosters));
                rows.Add(new MiniGameStageRow(i + 1, items));
                reached += done > i ? 1 : 0;
            }

            return new MiniGameStagesView("minigame.flowerpop.title", rows, reached, RewardTheme.Berry, PlaytestText.F("minigame.stage", Math.Min(stages, done + 1), stages));
        }

        /// <summary>The flowers left on show: the pond before a watering minus those already hit, the cleared pond's none until the wave's middle.</summary>
        private static int Left(FlowerPopSession s, FlowerPopGame game, float now, bool waveBefore)
        {
            if (waveBefore)
            {
                return 0;
            }

            float play = s.Playing(now);
            if (play < 0f || s.Plan == null)
            {
                return game.Finished || game.Cleared ? 0 : game.Flowers;
            }

            int left = FlowerPopRules.Flowers(s.Before), ms = (int)FlowerPopLook.PlanMs(play);
            foreach (FlowerHit hit in s.Plan.Hits)
            {
                if (hit.AtMs <= ms)
                {
                    left--;
                }
            }

            return left;
        }

        /// <summary>The bottom: his can with the cans left on his plaque; with none, the game's green plus (the prototype's ten).</summary>
        private static void Bottom(IPainter p, DesignApp app, FlowerPopRegions r, FlowerPopSession s, FlowerPopGame game, float now)
        {
            p.Mark("ui.minigame.flowerpop.can");
            float nudge = now - s.EmptyAt < 0.5f ? (float)Math.Sin((now - s.EmptyAt) * 40f) * 8f * r.K : 0f;
            float tilt = s.Plan != null && s.Playing(now) is float t && t >= 0f && t < 0.7f ? -14f * (float)Math.Sin(t / 0.7f * Math.PI) : 0f;
            p.PushTransform(nudge, 0f, 1f, 0f, 0f);
            Slice3(p, Art("pill"), r.CanPill);
            Letters(p, r.CanCount, s.CansText.For(game.Cans), 54f * r.K, C.FlowerPopInk);
            p.PushRotate(tilt, r.Can.Right, r.Can.CenterY);
            Kit.OwnerPicture(p, Art("can"), r.Can);
            p.PopTransform();
            if (game.Cans <= 0)
            {
                float plus = 64f * r.K;
                Box mark = Box.FromCenter(r.CanPill.Right - (plus * 0.25f), r.CanPill.Top + (plus * 0.2f), plus, plus);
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
            if (game.Cans <= 0 && !app.DrawingCovered)
            {
                p.Hit(Kit.Touch(p, new Box(r.Can.Left, Math.Min(r.Can.Top, r.CanPill.Top), r.CanPill.Right, Math.Max(r.Can.Bottom, r.CanPill.Bottom))), s.Refill);
            }
        }

        /// <summary>The middle's message: out of water while flowers wait (win levels for cans; the prototype's test on the can).</summary>
        private static void Middle(IPainter p, FlowerPopRegions r, FlowerPopSession s, FlowerPopGame game, float now)
        {
            if (game.Cans > 0 || s.Busy(now) || game.Cleared || game.Finished)
            {
                return;
            }

            p.Mark("ui.minigame.flowerpop.caption");
            Box pill = Box.FromCenter(r.Screen.CenterX, r.PondMiddle, 695f * r.K, 142f * r.K);
            Slice3(p, Art("pill"), pill);
            Letters(p, new Box(pill.Left, pill.Top + (14f * r.K), pill.Right, pill.CenterY + (6f * r.K)), PlaytestText.T("minigame.flowerpop.out"), 56f * r.K, C.FlowerPopInk);
            Letters(p, new Box(pill.Left + (40f * r.K), pill.CenterY + (6f * r.K), pill.Right - (40f * r.K), pill.Bottom - (14f * r.K)), PlaytestText.T("minigame.flowerpop.out_hint"), 34f * r.K, C.FlowerPopInk);
            Letters(p, new Box(r.Safe.Left, r.Can.Top - (64f * r.K), r.Safe.Right, r.Can.Top - (8f * r.K)), PlaytestText.T("minigame.flowerpop.empty"), 38f * r.K, C.TextOnColor);
        }

        /// <summary>The end: the royal chest held in the middle with what it gave, the pond in bloom, and Play again.</summary>
        private static void Final(IPainter p, DesignApp app, FlowerPopRegions r, FlowerPopSession s, float t)
        {
            p.Mark("ui.minigame.flowerpop.final");
            float alpha = Math.Min(1f, t / 0.4f);
            p.PushAlpha(alpha * 0.5f);
            p.FillRect(r.Screen, C.FlowerPopVeil);
            p.PopAlpha();
            p.PushAlpha(alpha);
            float cy = r.PondMiddle;
            Letters(p, Box.FromCenter(r.Screen.CenterX, cy - (300f * r.K), 780f * r.K, 96f * r.K), PlaytestText.T("minigame.flowerpop.done"), 66f * r.K, C.TextOnColor);
            float size = 320f * r.K * FlowerPop.Pop(t - 0.1f, 0.7f);
            Box chest = Box.FromCenter(r.Screen.CenterX, cy - (40f * r.K), size, size * 295f / 349f);
            ChestPicture(p, true, chest);
            if (FlowerPopPlanData.Reward(FlowerPopPlanData.Stages - 1) is FlowerPopReward royal)
            {
                p.Mark("ui.minigame.flowerpop.pill");
                Box row = Box.FromCenter(r.Screen.CenterX, cy + (190f * r.K), 640f * r.K, 120f * r.K);
                Slice3(p, Art("pill"), row);
                RewardRow(p, r, s, royal, row.Inset(36f * r.K, 0f));
            }

            var button = Box.FromCenter(r.Screen.CenterX, cy + (380f * r.K), 460f * r.K, 130f * r.K);
            Kit.PrimaryButton(p, button, PlaytestText.T("minigame.flowerpop.again"), app.DrawingCovered || t < 0.6f ? (Action?)null : s.Restart);
            p.PopAlpha();
        }

        /// <summary>His title plank with the title in his cream letters in a brown outline.</summary>
        private static void Logo(IPainter p, FlowerPopRegions r, Box box)
        {
            p.Mark("ui.minigame.flowerpop.title");
            if (!Kit.OwnerPicture(p, Art("title"), box))
            {
                Kit.WoodSign(p, box, string.Empty, DesignTokens.Type.Title, SignDecor.Ivy);
            }

            float k = box.Width / r.Title.Width;
            Box line = Box.FromCenter(box.CenterX, box.Top + ((r.TitleText.CenterY - r.Title.Top) * k), r.TitleText.Width * k, r.TitleText.Height * k);
            p.Mark("font.shop");
            float h = 64f * r.K * k;
            p.Text(PlaytestText.T("minigame.flowerpop.title"), line.CenterX, line.CenterY, NavigationSkin.Balance, C.FlowerPopTitle, line.Width, h / p.U(NavigationSkin.Balance.Size), s_titleLook);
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

        /// <summary>Lilita One letters: plum on his plaques, white in a plum outline over the pond.</summary>
        private static void Letters(IPainter p, Box line, string text, float height, Rgba color)
        {
            p.Mark("font.shop");
            TextLook look = color.Equals(C.FlowerPopInk) ? s_inkLook : color.Equals(C.FlowerPopCut) ? s_cutLook : s_lightLook;
            p.Text(text, line.CenterX, line.CenterY, NavigationSkin.Balance, color, line.Width, height / p.U(NavigationSkin.Balance.Size), look);
        }

        private static readonly TextLook s_inkLook = TextLook.Plain(C.FlowerPopInk);
        private static readonly TextLook s_cutLook = TextLook.Plain(C.FlowerPopCut);
        private static readonly TextLook s_lightLook = new TextLook(C.TextOnColor, C.TextOnColor, C.FlowerPopInk, 0.08f, 0.03f, 0.16f);
        private static readonly TextLook s_titleLook = new TextLook(C.FlowerPopTitle, C.FlowerPopTitle, C.FlowerPopOutline, 0.1f, 0.04f, 0.2f);
        private static readonly TextLook s_digitLook = new TextLook(C.FlowerPopDigit, C.FlowerPopDigit, C.FlowerPopDigitOutline, 0.09f, 0f, 0.1f);

        /// <summary>The page's explainer (its (i)): choosing, watering, the number's reach, the chain, the bar's chests, the cans.</summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            FlowerPopRegions r = Regions(p);
            float u = p.U(1f);
            Box safe = r.Safe;
            var ex = new Explainer { Logo = (pp, box) => Logo(pp, r, box), LogoBox = r.Title };

            var bar = new ExplainItem(PlaytestText.T("minigame.flowerpop.explain.bar")) { CaptionUnits = 44f };
            (_, float barLine, _) = Explainers.Caption(p, bar);
            bar.At(safe.Left + (safe.Width * 0.5f), r.Pill.Bottom + p.U(70f) + barLine)
                .Spot(r.Track, 8f, (r.Track.Height / 2f / u) + 8f)
                .ArrowTo(r.Track, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f);
            ex.Items.Add(bar);

            var pick = new ExplainItem(PlaytestText.T("minigame.flowerpop.explain.pick")) { CaptionUnits = 44f };
            (_, float pickLine, _) = Explainers.Caption(p, pick);
            Box centre = r.Pad(12);
            pick.At(safe.CenterX, r.Pad(7).CenterY - pickLine)
                .SpotCircle(centre.CenterX, centre.CenterY, (FlowerPopLook.RingSize * r.K / 2f / u) + 4f)
                .ArrowTo(Box.FromCenter(centre.CenterX, centre.CenterY, FlowerPopLook.RingSize * r.K, FlowerPopLook.RingSize * r.K), ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
            ex.Items.Add(pick);

            var reach = new ExplainItem(PlaytestText.T("minigame.flowerpop.explain.reach")) { CaptionUnits = 44f };
            float art = p.U(180f);
            reach.Art(Box.FromCenter(safe.CenterX, r.Pad(17).CenterY, art * 2.4f, art), (pp, box) =>
            {
                // Three flowers with their numbers: how far each one's rays reach.
                for (int k = 0; k < 3; k++)
                {
                    Box cell = new Box(box.Left + (box.Width * k / 3f), box.Top, box.Left + (box.Width * (k + 1) / 3f), box.Bottom);
                    float side = Math.Min(cell.Width, cell.Height) * 0.9f;
                    Kit.OwnerPicture(pp, Flower(k == 0 ? 2 : k == 1 ? 0 : 4), Box.FromCenter(cell.CenterX, cell.CenterY, side, side));
                    Number(pp, r, cell.CenterX, cell.CenterY + (FlowerPopLook.DigitDrop * r.K * side / (FlowerPopLook.FlowerSize * r.K)), k + 1);
                }
            });
            ex.Items.Add(reach);

            var can = new ExplainItem(PlaytestText.T("minigame.flowerpop.explain.can")) { CaptionUnits = 44f };
            (_, float canLine, _) = Explainers.Caption(p, can);
            can.At(safe.CenterX, r.Can.Top - p.U(110f) - canLine)
                .Spot(r.Can, 8f, (r.Can.Height / 2f / u) + 6f)
                .ArrowTo(r.Can, ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
            ex.Items.Add(can);
            ex.TapY = Math.Min(r.Safe.Bottom - p.U(30f), r.Can.Bottom + p.U(40f));
            return ex;
        }
    }

    /// <summary>Flower Pop's small pops (a chest reached, the royal chest coming in).</summary>
    internal static class FlowerPop
    {
        public static float Pop(float t, float seconds = 0.5f)
        {
            if (t < 0f || t >= seconds)
            {
                return 1f;
            }

            float x = t / seconds;
            return 1f + (0.22f * (float)Math.Sin(Math.PI * x) * (1f - (0.35f * x)));
        }
    }
}
