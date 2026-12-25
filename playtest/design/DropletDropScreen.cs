using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Droplet Drop's game in the app's memory (<see cref="DropletDropGame"/>) with what its page needs beside it: the bar's
    /// checkpoints, when each drop was let fall on the page's clock (its fall plays from there, its points show once it sank),
    /// and the milestones left behind (their passage: <c>DropletPassage.cs</c>).
    /// </summary>
    public sealed partial class DropletDropSession
    {
        private readonly List<float> _runAt = new List<float>();

        public DropletDropGame Game { get; private set; } = new DropletDropGame();

        /// <summary>The bar's checkpoints: one a milestone, each its own reward, the chest at the end.</summary>
        public SlingshotPhysicsCheckpoints Checkpoints { get; set; } = new SlingshotPhysicsCheckpoints(DropletBoard.Rewards);

        /// <summary>The milestones left behind; when the bar's window last moved; when a tap found no drop (−1 never).</summary>
        public int Acknowledged { get; private set; }

        public float StageAt { get; private set; }

        public float EmptyAt { get; set; } = -1f;

        /// <summary>The last chest's opening (the owner's word of 2026-12-23, "the same chest everywhere"): it begins a moment after the last milestone is reached.</summary>
        public ChestEnd Chest { get; } = new ChestEnd(ChestPlan.Droplet);

        /// <summary>When drop <paramref name="n"/> was let fall, and when it sank into its pot.</summary>
        public float RunAt(int n) => n < _runAt.Count ? _runAt[n] : float.MaxValue;

        public float LandedAt(int n) => RunAt(n) + DropletDropLook.FallTotal;

        /// <summary>Stamps the game's new drops with the page's clock <paramref name="now"/>.</summary>
        public void Sync(float now)
        {
            while (_runAt.Count < Game.Runs.Count)
            {
                _runAt.Add(now);
            }

            if (ChestDue(now))
            {
                // Quick taps may pass the last two milestones at once: then the show waits for the passage between them.
                float before = PassageFrom < 0 ? StageAt : Math.Max(StageAt, PassageAt + AfterReached(PassageFrom, PassageTimes(PassageFrom).Seconds));
                Chest.Start(Math.Max(before, ReachedAt(Acknowledged) + DropletDropLook.ReachedDelay));
            }
        }

        /// <summary>
        /// The points counted on the bar by <paramref name="now"/>: each drop's once its "+N" flew into the bar, counting up
        /// over <see cref="DropletDropLook.CountSeconds"/> (<see cref="DropletDropLook.Counted"/>).
        /// </summary>
        public float ShownPoints(float now)
        {
            float points = 0f;
            for (int i = 0; i < Game.Runs.Count; i++)
            {
                points += Game.Runs[i].Points * DropletDropLook.Counted(now - LandedAt(i));
            }

            return points;
        }

        /// <summary>The milestones the counted points reach.</summary>
        public int ShownStage(float now)
        {
            float points = ShownPoints(now) + 1e-3f;
            int n = 0;
            while (n < DropletBoard.Milestones.Count && points >= DropletBoard.Milestones[n])
            {
                n++;
            }

            return n;
        }

        /// <summary>
        /// When milestone <paramref name="k"/> was reached: the moment the count crossed it, with several drops counting at once too (MaxValue
        /// before any drop brings it).
        /// </summary>
        public float ReachedAt(int k)
        {
            if (k < 0 || k >= DropletBoard.Milestones.Count)
            {
                return float.MaxValue;
            }

            int points = 0;
            for (int i = 0; i < Game.Runs.Count; i++)
            {
                int before = points;
                points += Game.Runs[i].Points;
                if (points >= DropletBoard.Milestones[k])
                {
                    float share = (DropletBoard.Milestones[k] - before) / (float)Math.Max(1, Game.Runs[i].Points), at = LandedAt(i) + DropletDropLook.ArriveAfter;
                    bool alone = (i == 0 || LandedAt(i) - LandedAt(i - 1) >= DropletDropLook.CountSeconds) && (i + 1 >= Game.Runs.Count || LandedAt(i + 1) - LandedAt(i) >= DropletDropLook.CountSeconds);
                    return at >= float.MaxValue || alone ? at + (share * DropletDropLook.CountSeconds) : Crossed(k, i);
                }
            }

            return float.MaxValue;
        }

        /// <summary>The moment the count crosses milestone <paramref name="k"/>, which drop <paramref name="i"/> brings while others count too: found between its landing and its count's end (kept, asked for every frame).</summary>
        private float Crossed(int k, int i)
        {
            if (_crossed.TryGetValue(k, out (int Runs, float At) known) && known.Runs == _runAt.Count)
            {
                return known.At;
            }

            float from = LandedAt(0), to = LandedAt(i) + DropletDropLook.ArriveAfter + DropletDropLook.CountSeconds;
            for (int step = 0; step < 24; step++)
            {
                float middle = (from + to) / 2f;
                (from, to) = ShownPoints(middle) + 1e-3f >= DropletBoard.Milestones[k] ? (from, middle) : (middle, to);
            }

            _crossed[k] = (_runAt.Count, to);
            return to;
        }

        private readonly Dictionary<int, (int Runs, float At)> _crossed = new Dictionary<int, (int, float)>();

        /// <summary>Whether the last chest's show is due: its milestone reached, its drop sunk a moment ago, the passage before it over (between milestones a passage plays, <see cref="Pass"/>).</summary>
        public bool ChestDue(float now) => Acknowledged + 1 >= DropletBoard.Milestones.Count && Acknowledged < ShownStage(now) && Passage(now) < 0f && now - ReachedAt(Acknowledged) >= DropletDropLook.ReachedDelay;

        /// <summary>Leaves the milestone behind at once, without its passage: the bar moves on to the next.</summary>
        public void Continue(float now)
        {
            Acknowledged++;
            StageAt = now;
            EndPassage();
        }

        /// <summary>Starts over (after the last milestone, the chest's Play again), with the drops left of the round before: they were won on levels.</summary>
        public void Restart(float now)
        {
            int left = Game.Drops;
            Game = new DropletDropGame();
            Game.AddDrops(left - DropletDropGame.StartDrops);
            _runAt.Clear();
            _crossed.Clear();
            Acknowledged = 0;
            StageAt = now;
            EmptyAt = -1f;
            EndPassage();
            Chest.Reset();
        }
    }

    /// <summary>
    /// Droplet Drop's page (the owner's mockup and pictures of 2026-12-16; plan §1.6): the owner's greenhouse behind it, the
    /// header (the blue info button opening the explainer, the owner's logo, the red round close), the checkpoints' bar with
    /// each milestone's reward and the chest (the points to the next milestone on its plaque, one bar since the owner's word of
    /// 2026-12-16), the time left, the owner's branch with a drop over each of six lanes, seven rows of leaves, the pots of 5,
    /// 10, 20, 50, 20 and 10 on the plank, and the drops' card. A tap on a lane lets its drop fall for one drop: onto the first
    /// leaf, hopping from leaf to leaf (each struck leaf wiggles), over the pots' rim into a pot, which pulses; its "+N" pops
    /// and flies as a drop into the bar, which fills with it. A milestone reached, the glass mists over and shows the next one and its
    /// reward (<see cref="DropletPassage"/>), after the last one the chest opens (<see cref="LastChest"/>). Rewards are shown, not credited.
    /// </summary>
    public static partial class DropletDropScreen
    {
        /// <summary>The owner's pictures by the painter's names (the Decor folder).</summary>
        public static readonly string Background = PainterBase.DecorPrefix + OwnerPictures.DropletBackgroundFile;

        public static readonly string Logo = PainterBase.DecorPrefix + OwnerPictures.DropletLogo;

        public static readonly string Branch = PainterBase.DecorPrefix + OwnerPictures.DropletBranch;

        public static readonly string Drop = PainterBase.DecorPrefix + OwnerPictures.DropletDrop;

        public static readonly string Leaf = PainterBase.DecorPrefix + OwnerPictures.DropletLeaf;

        public static readonly string Pot = PainterBase.DecorPrefix + OwnerPictures.DropletPot;

        public static readonly string Plank = PainterBase.DecorPrefix + OwnerPictures.DropletPlank;

        /// <summary>The pot with the most points (the 50), gilded.</summary>
        public static int BestPot
        {
            get
            {
                int best = 0;
                for (int i = 1; i < DropletBoard.PotPoints.Count; i++)
                {
                    best = DropletBoard.PotPoints[i] > DropletBoard.PotPoints[best] ? i : best;
                }

                return best;
            }
        }

        /// <summary>The page's regions on this painter.</summary>
        public static DropletDropRegions Regions(IPainter p) => DropletDropLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            DropletDropSession s = app.Droplet;
            DropletDropGame game = s.Game;
            s.Sync(app.Now);
            float now = app.Now;
            s.Pass(now, app.DrawingCovered);
            s.PassageSounds(now, 0.25f, app.Sound.Play);
            p.Mark("ui.minigame.droplet");
            Box screen = new Box(0f, 0f, p.Width, p.Height);
            p.Hit(screen, () => { });
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            DropletDropRegions r = Regions(p);
            if (s.Acknowledged + 1 >= DropletBoard.Milestones.Count)
            {
                // From the last stage's coming on, so under the glass of the passage into it: the chest may be reached in the moment after it.
                ChestOpeningView.Warm(p, s.Chest.Plan, ChestEnd.Rewards(s.Checkpoints.Chest.Reward));
                if (s.Passage(now) < 0f)
                {
                    if (app.DrawingCovered)
                    {
                        s.Chest.Hold(now);
                    }

                    if (s.Chest.Runs(now))
                    {
                        LastChest(p, app, screen, safe, r, s);
                        return;
                    }
                }
            }

            // The passage between two milestones (DropletPassage): from the milestone reached until the next drop may fall the branch, the
            // drops' card and the bar take no taps (the bar none while a drop in the air brings one), the header's buttons do all the
            // time; while the glass is misted over whole only they are under it, and under the leaf's first bow only the page's upper part.
            AskForPassage(p, s, r, now);
            float passage = s.Passage(now);
            bool held = s.PassageHolds(now), bow = false;
            if (passage >= 0f)
            {
                DropletPassageTimes at = s.PassageTimes(s.PassageFrom);
                if (passage >= at.Covered && passage < at.Come)
                {
                    WarmBar(p, r, s, now);
                    Header(p, app, r);
                    Passage(p, s, r, passage, now);
                    return;
                }

                bow = passage >= at.Come && passage < at.Bow2;
            }

            if (bow)
            {
                p.PushClip(new Box(0f, 0f, p.Width, Show(p, s, r, s.PassageFrom).Scene.ShownTo(passage)));
            }

            Backdrop(p, screen);
            Header(p, app, r);
            Progress(p, r, s, now);
            if (!held && !s.PassageComing)
            {
                MiniGameStagesCard.BarHit(p, app, r.Bar, MiniGameKind.Droplet);
            }

            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(SlingshotScreen.UntilFriday(app.LocalNow)), prefix: false);
            DrawBranch(p, r, s, now);
            Leaves(p, r, s, now);
            Pots(p, r, s, now);
            Falling(p, r, s, now);
            Splashes(p, r, s, now);
            Flights(p, r, s, now);
            bool open = !game.Finished && !s.ChestDue(now) && !held && s.Acknowledged >= s.ShownStage(now);
            for (int lane = 0; lane < DropletBoard.Lanes; lane++)
            {
                int start = lane;
                if (open)
                {
                    p.Hit(r.StartHits[lane], () => Tap(app, start));
                }
            }

            DropsCard(p, app, r, s, now, held);
            if (game.Drops <= 0 && !game.Finished)
            {
                // On the plank's free part under the pots, as a sign on the shelf.
                float cy = r.Plank.Top + (r.Plank.Height * 0.66f);
                Box line = new Box(r.Plank.Left + (r.Plank.Height * 0.8f), cy - p.U(26f), r.Plank.Right - (r.Plank.Height * 0.8f), cy + p.U(26f));
                p.Mark("font.shop");
                p.Text(PlaytestText.T("minigame.droplet.empty"), line.CenterX, line.CenterY, NavigationSkin.Balance, C.TextOnColor, line.Width * 0.94f, Math.Min(p.U(40f), r.Plank.Height * 0.5f) / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
            }

            if (bow)
            {
                p.PopClip();
            }

            if (passage >= 0f)
            {
                Passage(p, s, r, passage, now);
            }
        }

        /// <summary>
        /// The page once the last milestone is reached (<see cref="ChestOpening"/>): the drops' card, then the branch with its leaves and the
        /// pots drop away, and the chest leaps down onto the greenhouse's floor, waits for a tap and opens.
        /// </summary>
        private static void LastChest(IPainter p, DesignApp app, Box screen, Box safe, DropletDropRegions r, DropletDropSession s)
        {
            float now = app.Now;
            ChestShow show = ChestOpeningView.Begin(p, app, s.Chest, app.Now, screen, safe, ProgressBarLook.Parts(r.Bar).Final, ChestOpening.SignPlace(r.Timer, p.U(1f)), Backdrop);
            if (ChestOpeningView.PushDrop(p, show, r.Drops, -0.03f, -7f))
            {
                DropsCard(p, app, r, s, now);
                ChestOpeningView.PopDrop(p);
            }

            if (ChestOpeningView.PushDrop(p, show, new Box(r.Branch.Left, r.Branch.Top, r.Branch.Right, r.Plank.Bottom), 0f, 2.2f))
            {
                DrawBranch(p, r, s, now);
                Leaves(p, r, s, now);
                Pots(p, r, s, now);
                Falling(p, r, s, now);
                Splashes(p, r, s, now);
                ChestOpeningView.PopDrop(p);
            }

            ChestOpeningView.Taps(p, s.Chest, app.Now, screen);
            Header(p, app, r);
            Progress(p, r, s, now);
            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(SlingshotScreen.UntilFriday(app.LocalNow)), prefix: false);
            Flights(p, r, s, now);
            ChestOpeningView.Dim(p, show);
            ChestOpeningView.Draw(p, show, ChestEnd.Rewards(s.Checkpoints.Chest.Reward), () => s.Restart(app.Now));
        }

        /// <summary>The owner's greenhouse behind the page, covering it (the drawn sky and lawn while it is missing).</summary>
        private static void Backdrop(IPainter p, Box screen)
        {
            p.Mark("ui.minigame.droplet.ground");
            if (p.SpriteSize(Background) is (int Width, int Height) size && size.Width > 0 && size.Height > 0)
            {
                float scale = Math.Max(screen.Width / size.Width, screen.Height / size.Height);
                p.Sprite(Background, Box.FromCenter(screen.CenterX, screen.CenterY, size.Width * scale, size.Height * scale));
                return;
            }

            p.FillRoundGradient(new Box(0f, 0f, screen.Width, screen.Height * 0.4f), 0f, C.BackdropSkyTop, C.BackdropSkyBottom);
            p.FillRoundGradient(new Box(0f, screen.Height * 0.4f, screen.Width, screen.Height), 0f, C.BackdropHillFar, C.BackdropHillFar.Darken(0.15f));
        }

        /// <summary>The header: the blue info button (the explainer), the owner's logo, the red round close.</summary>
        private static void Header(IPainter p, DesignApp app, DropletDropRegions r)
        {
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, app.DrawingCovered ? (Action?)null : () => app.OpenExplainer(pp => Guide(pp, app)));
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", app.CardClose);
            DrawLogo(p, r.Logo);
        }

        private static void DrawLogo(IPainter p, Box box)
        {
            if (p.SpriteSize(Logo) is (int Width, int Height) size)
            {
                p.Mark("ui.minigame.droplet.logo");
                float scale = Math.Min(box.Width / Math.Max(1, size.Width), box.Height / Math.Max(1, size.Height));
                p.Sprite(Logo, Box.FromCenter(box.CenterX, box.CenterY, size.Width * scale, size.Height * scale));
                return;
            }

            Kit.WoodSign(p, Box.FromCenter(box.CenterX, box.CenterY, box.Width, box.Height * 0.62f), PlaytestText.T("minigame.droplet.title"), T.Title, SignDecor.Ivy);
        }

        /// <summary>
        /// The bar's state <paramref name="now"/>: the window on the milestone on, the fill with the counted points toward it (reached once
        /// its reward has come off it, its check popping in; the plaque turning over to the next stage then), the stage on its plaque ("Stage 2/6"; the points left to the milestone stand on
        /// the bar, <see cref="PointsLeft"/>; the owner's word of 2026-12-16), the reached checkpoint's pop.
        /// </summary>
        public static ProgressBarState BarState(DropletDropSession s, float now)
        {
            SlingshotPhysicsCheckpoints bar = s.Checkpoints;
            int count = DropletBoard.Milestones.Count;
            int k = Math.Min(s.Acknowledged, count - 1);
            bool reached = s.ReachedOnBar(now), leaves = s.Passage(now) >= 0f && s.PassageFrom == s.Acknowledged;
            float shown = s.ShownPoints(now), check = 1f, tall = 1f;
            float progress;
            if (reached || s.Acknowledged >= count)
            {
                progress = Math.Min(count, k + 1);
            }
            else
            {
                int prev = k == 0 ? 0 : DropletBoard.Milestones[k - 1], next = DropletBoard.Milestones[k];
                progress = k + Math.Max(0f, Math.Min(0.999f, (shown - prev) / Math.Max(1, next - prev)));
            }

            float since = reached ? now - s.ReachedAt(s.Acknowledged) : -1f;
            int stage = k;
            if (leaves)
            {
                DropletPassageTimes at = s.PassageTimes(k);
                (float height, bool turned) = DropletPassage.Turn(at, s.Passage(now));
                (tall, stage) = (height, turned ? k + 1 : k);
                if (reached)
                {
                    since = now - s.PassageAt - StageReward.OutAt;
                    check = StageReward.Check(now - s.PassageAt, s.RewardsOf(k).Count);
                }
            }

            return new ProgressBarState
            {
                Track = bar.Track,
                Label = ProgressLabel.Plaque,
                Text = SlingshotPhysicsScreen.StageText(stage, count),
                TextScaleY = tall,
                CheckScale = check,
                Progress = progress,
                Offset = bar.Offset(k, now - s.StageAt),
                SinceReached = since,
            };
        }

        /// <summary>The milestones reached <paramref name="now"/>, as the bar and the stages popup count them (<see cref="MiniGameStagesCard"/>).</summary>
        internal static int Reached(DropletDropSession s, float now) => BarState(s, now).Reached;

        /// <summary>How much of the milestone on is done, as the bar shows it: the stages popup's way to the next stage.</summary>
        internal static float Part(DropletDropSession s, float now)
        {
            ProgressBarState state = BarState(s, now);
            return Math.Max(0f, Math.Min(1f, state.Progress - state.Reached));
        }

        /// <summary>Where the bar's fill ends <paramref name="now"/> (the flying "+N"'s target).</summary>
        public static (float X, float Y) FillEnd(DropletDropRegions r, DropletDropSession s, float now)
        {
            ProgressBarState state = BarState(s, now);
            ProgressBarParts parts = ProgressBarLook.Parts(r.Bar, final: true);
            float x = parts.X(state.Track!.Fill(state.Progress, state.Offset));
            Box well = UiRaster.ProgressWell(parts.Channel);
            return (Math.Max(well.Left + (well.Height * 0.5f), Math.Min(well.Right, x)), parts.Channel.CenterY);
        }

        /// <summary>The checkpoints' bar (the game's, <see cref="ProgressBars"/>): a milestone a checkpoint with its reward and count, the chest at the end; the fill grows with the points counted, their count on its plaque.</summary>
        private static void Progress(IPainter p, DropletDropRegions r, DropletDropSession s, float now)
        {
            SlingshotPhysicsCheckpoints bar = s.Checkpoints;
            RewardCards.Warm(p, bar);
            ProgressBarState state = s.Chest.OnBar(BarState(s, now), now);
            int k = Math.Min(s.Acknowledged, DropletBoard.Milestones.Count - 1);
            bool reached = s.ReachedOnBar(now);
            p.Mark("ui.minigame.droplet.progress");
            ProgressBarParts parts = ProgressBars.Draw(p, r.Bar, state, "ui.minigame.droplet.progress", (pp, cp, box) => SlingshotPhysicsScreen.Checkpoint(pp, bar.All[cp], PassageAnswer(pp, s, now, cp, box), SlingshotPhysicsCheckpoints.Reached(cp, k, reached), s.Chest, PassageCount(s, now, cp)));
            int left = PointsLeft(s, now);
            float there = PassagePoints(s, now);
            if (left >= 0 && there > 0f && !s.Chest.Runs(now))
            {
                BarCount(p, parts, left, there * CountBump(s, now));
            }
        }

        /// <summary>
        /// The points still to drop for the milestone on <paramref name="now"/> (the owner's word of 2026-12-16: "the drops on the
        /// bar itself, one number that just goes down"): the milestone less the points counted, 0 once it is reached, then the next one's
        /// counting up as the leaf has uncovered them again; −1 once every milestone is reached.
        /// </summary>
        public static int PointsLeft(DropletDropSession s, float now)
        {
            int count = DropletBoard.Milestones.Count;
            if (s.Acknowledged >= count)
            {
                return -1;
            }

            int left = Math.Max(0, DropletBoard.Milestones[s.Acknowledged] - (int)Math.Floor(s.ShownPoints(now) + 1e-3f));
            return (int)Math.Round(left * PassageCounted(s, now));
        }

        /// <summary>The count's bump while points land on the bar: up and back over the count's run (1 when none is counting).</summary>
        private static float CountBump(DropletDropSession s, float now)
        {
            float bump = 1f;
            for (int i = 0; i < s.Game.Runs.Count; i++)
            {
                float t = (now - s.LandedAt(i) - DropletDropLook.ArriveAfter) / DropletDropLook.CountSeconds;
                if (t > 0f && t < 1f)
                {
                    bump = Math.Max(bump, 1f + (DropletDropLook.CountBump * (float)Math.Sin(t * Math.PI)));
                }
            }

            return bump;
        }

        /// <summary>
        /// The points left on the bar: the owner's drop and the number in the bar's letters, at the middle of the window between
        /// its two checkpoints, bumping while points land.
        /// </summary>
        private static void BarCount(IPainter p, ProgressBarParts parts, int left, float bump)
        {
            Box channel = parts.Channel;
            string text = PlaytestText.F("minigame.droplet.left", left);
            float scale = channel.Height * ProgressBarLook.OnBarText / p.U(NavigationSkin.Balance.Size);
            float textW = p.MeasureText(text, NavigationSkin.Balance, scale);
            float dropH = channel.Height * DropletDropLook.BarDropShare, dropW = dropH * DropletDropLook.DropAspect, gap = channel.Height * 0.12f;
            float cx = parts.X(0.5f), left0 = cx - ((dropW + gap + textW) / 2f);
            p.PushTransform(0f, 0f, bump, cx, channel.CenterY);
            DrawDrop(p, Box.FromCenter(left0 + (dropW / 2f), channel.CenterY, dropW, dropH), 0f);
            ProgressBars.OnBar(p, channel, left0 + dropW + gap + (textW / 2f), textW * 1.2f, text);
            p.PopTransform();
        }

        /// <summary>
        /// The points' flights (the owner's word of 2026-12-16: "the +50 must fly beautifully as a drop into the progress bar and
        /// fill it, so the player sees where they go and why"): a drop's "+N" pops over its pot, then flies as a drop with its
        /// "+N" up and over into the bar's fill end, a few smaller drops trailing it; where it lands a soft spray springs up, while
        /// the fill and the plaque's count fill with its points.
        /// </summary>
        private static void Flights(IPainter p, DropletDropRegions r, DropletDropSession s, float now)
        {
            if (s.Game.Runs.Count == 0)
            {
                return;
            }

            p.Mark("ui.minigame.droplet.gain");
            (float tx, float ty) = FillEnd(r, s, now);
            float h = r.DropHeight * DropletDropLook.FlightShare;
            TextLook look = NavigationSkin.TitleLetters;
            for (int i = 0; i < s.Game.Runs.Count; i++)
            {
                DropletRun run = s.Game.Runs[i];
                float since = now - s.LandedAt(i);
                if (since < 0f || since > DropletDropLook.ArriveAfter + DropletDropLook.SplashSeconds)
                {
                    continue;
                }

                Box pot = r.Pots[run.Pot];
                float x0 = pot.CenterX, y0 = pot.Top - (pot.Height * 0.32f);
                string gain = PlaytestText.F("minigame.droplet.gain", run.Points);
                float pop = DropletDropLook.Pop(since);
                if (pop > 0f)
                {
                    Box d = Box.FromCenter(x0 - (h * 0.5f), y0, h * DropletDropLook.DropAspect * pop, h * pop);
                    DrawDrop(p, d, 0f);
                    p.Mark("font.shop");
                    p.Text(gain, x0 + (h * 0.42f), y0, OfferLook.CountType, look.FillTop, pot.Width * 2f * pop, h * 0.66f * pop / p.U(OfferLook.CountType.Size), look);
                }

                // The trail: the same flight a moment earlier, smaller and fainter.
                for (int k = 3; k >= 0; k--)
                {
                    if (DropletDropLook.Fly(x0, y0, tx, ty, since - (k * 0.045f)) is not (float x, float y, float scale))
                    {
                        continue;
                    }

                    float kh = h * scale * (k == 0 ? 1f : 0.62f - (k * 0.1f));
                    p.PushAlpha(k == 0 ? 1f : 0.55f - (k * 0.12f));
                    if (k == 0)
                    {
                        // A soft light round the flying drop, so the eye follows it up to the bar.
                        p.FillCircle(x, y, kh * 0.62f, C.CreamTop.WithAlpha(0.35f));
                    }

                    DrawDrop(p, Box.FromCenter(x, y, kh * DropletDropLook.DropAspect, kh), 0f);
                    if (k == 0)
                    {
                        p.Mark("font.shop");
                        p.Text(gain, x + (kh * 0.75f), y + (kh * 0.06f), OfferLook.CountType, look.FillTop, pot.Width * 2f, kh * 0.6f / p.U(OfferLook.CountType.Size), look);
                    }

                    p.PopAlpha();
                }

                (float grow, float alpha) = DropletDropLook.Splash(since);
                if (alpha > 0f)
                {
                    // Where the points landed, not where the fill has run on to since: a soft light and a low spray, no disc over the bar's words.
                    (float lx, float ly) = FillEnd(r, s, s.LandedAt(i) + DropletDropLook.ArriveAfter);
                    PotLight(p, lx, ly, h * 1.3f, gold: false, 1f, 0.5f * alpha);
                    for (int k = 0; k < DropletDropLook.BarDrops; k++)
                    {
                        (float dx, float dy, float size, float turn, float a) = DropletDropLook.BarSpray(k, grow);
                        Box drop = Box.FromCenter(lx + (dx * h), ly + (dy * h), size * h * DropletDropLook.DropAspect, size * h);
                        p.PushAlpha(a);
                        DrawDrop(p, drop, turn, drop.CenterX, drop.CenterY);
                        p.PopAlpha();
                    }
                }
            }
        }

        /// <summary>A four-pointed sparkle.</summary>
        private static void Star(IPainter p, float cx, float cy, float s, Rgba color)
        {
            float[] points =
            {
                cx, cy - s, cx + (s * 0.22f), cy - (s * 0.22f), cx + s, cy, cx + (s * 0.22f), cy + (s * 0.22f),
                cx, cy + s, cx - (s * 0.22f), cy + (s * 0.22f), cx - s, cy, cx - (s * 0.22f), cy - (s * 0.22f),
            };
            p.FillPolygon(points, 0, 8, color);
        }

        /// <summary>The owner's branch with a drop hanging over each lane, swaying gently; a lane's drop regrows after it fell.</summary>
        private static void DrawBranch(IPainter p, DropletDropRegions r, DropletDropSession s, float now)
        {
            p.Mark("ui.minigame.droplet.branch");
            if (p.HasSprite(Branch))
            {
                p.Sprite(Branch, r.Branch);
            }
            else
            {
                float rod = r.Branch.Top + (r.Branch.Height * DropletDropLook.RodShare);
                p.FillRound(new Box(r.Branch.Left, rod - (r.Branch.Height * 0.12f), r.Branch.Right, rod + (r.Branch.Height * 0.12f)), r.Branch.Height * 0.12f, C.WoodDark);
            }

            var lastAt = new float[DropletBoard.Lanes];
            for (int i = 0; i < lastAt.Length; i++)
            {
                lastAt[i] = float.MinValue;
            }

            for (int i = 0; i < s.Game.Runs.Count; i++)
            {
                lastAt[s.Game.Runs[i].Start] = Math.Max(lastAt[s.Game.Runs[i].Start], s.RunAt(i));
            }

            for (int lane = 0; lane < DropletBoard.Lanes; lane++)
            {
                float since = now - lastAt[lane];
                float grow = (lastAt[lane] == float.MinValue ? 1f : Math.Max(0f, Math.Min(1f, (since - 0.15f) / 0.35f))) * PassageDrop(s, now, lane);
                if (grow <= 0f)
                {
                    continue;
                }

                Box hang = DropletDropLook.Hanging(r, lane, grow);
                float top = r.HangY - (r.DropHeight * 0.5f);
                hang = new Box(hang.Left, top, hang.Right, top + hang.Height);
                DrawDrop(p, hang, DropletDropLook.Sway(lane, now), hang.CenterX, top);
            }
        }

        /// <summary>A drop: the owner's, or a drawn one while it is missing; turned by <paramref name="degrees"/> round its top.</summary>
        private static void DrawDrop(IPainter p, Box box, float degrees, float pivotX = float.NaN, float pivotY = float.NaN)
        {
            p.Mark("ui.minigame.droplet.drop");
            bool turn = Math.Abs(degrees) > 0.01f;
            if (turn)
            {
                p.PushRotate(degrees, float.IsNaN(pivotX) ? box.CenterX : pivotX, float.IsNaN(pivotY) ? box.Top : pivotY);
            }

            if (p.HasSprite(Drop))
            {
                p.Sprite(Drop, box);
            }
            else
            {
                float w = box.Width;
                float[] tip = { box.CenterX, box.Top, box.CenterX + (w * 0.42f), box.Top + (box.Height * 0.58f), box.CenterX - (w * 0.42f), box.Top + (box.Height * 0.58f) };
                p.FillPolygon(tip, 0, 3, C.ButtonBlue);
                p.FillCircle(box.CenterX, box.Bottom - (w * 0.5f), w * 0.5f, C.ButtonBlue);
                p.FillCircle(box.CenterX - (w * 0.16f), box.Bottom - (w * 0.62f), w * 0.12f, C.CreamTop.WithAlpha(0.8f));
            }

            if (turn)
            {
                p.PopTransform();
            }
        }

        /// <summary>The leaves: seven rows, six on the lanes' middles and five between them in turn; a struck leaf wiggles.</summary>
        private static void Leaves(IPainter p, DropletDropRegions r, DropletDropSession s, float now)
        {
            p.Mark("ui.minigame.droplet.leaf");
            var wiggle = new Dictionary<(int Row, int Half), float>();
            for (int i = 0; i < s.Game.Runs.Count; i++)
            {
                float since = now - s.RunAt(i);
                if (since < 0f || since > DropletDropLook.FallTotal + DropletDropLook.WiggleSeconds)
                {
                    continue;
                }

                IReadOnlyList<float> path = s.Game.Runs[i].Path;
                for (int row = 0; row < DropletBoard.LeafRows; row++)
                {
                    float w = DropletDropLook.Wiggle(since - DropletDropLook.HitAt(row));
                    if (w != 0f)
                    {
                        var key = (row, (int)Math.Round(path[row] * 2f));
                        wiggle[key] = wiggle.TryGetValue(key, out float had) && Math.Abs(had) > Math.Abs(w) ? had : w;
                    }
                }
            }

            for (int row = 0; row < DropletBoard.LeafRows; row++)
            {
                for (int half = 0; half <= (DropletBoard.Lanes - 1) * 2; half++)
                {
                    float x = half * 0.5f;
                    if (!DropletBoard.HasLeaf(row, x))
                    {
                        continue;
                    }

                    Box leaf = DropletDropLook.Leaf(r, row, x);
                    // The leaves lean in turn, as the mockup's.
                    float lean = ((row + half) % 2 == 0 ? -12f : 10f) + (wiggle.TryGetValue((row, half), out float w) ? w : 0f) + PassageShake(s, now, leaf);
                    p.PushRotate(lean, leaf.CenterX, leaf.CenterY);
                    if (p.HasSprite(Leaf))
                    {
                        p.Sprite(Leaf, leaf);
                    }
                    else
                    {
                        p.FillRound(leaf, leaf.Height * 0.5f, C.GardenGemZ);
                        p.Line(leaf.Left + (leaf.Width * 0.12f), leaf.CenterY, leaf.Right - (leaf.Width * 0.12f), leaf.CenterY, leaf.Height * 0.08f, C.GardenGemZ.Darken(0.25f));
                    }

                    p.PopTransform();
                }
            }
        }

        /// <summary>
        /// The falling drops, drawn over the pots: each hops down its way, and once its foot is past its pot's rim it slips into
        /// the opening, thinning and stretching as it dives (drawn above the mouth's middle and inside the opening only, so the
        /// pot's front lip hides it).
        /// </summary>
        private static void Falling(IPainter p, DropletDropRegions r, DropletDropSession s, float now)
        {
            float h = r.DropHeight * DropletDropLook.FallingShare;
            for (int i = 0; i < s.Game.Runs.Count; i++)
            {
                DropletRun run = s.Game.Runs[i];
                float since = now - s.RunAt(i);
                if (DropletDropLook.DropAt(r, run.Path, since) is not (float x, float y, float alpha))
                {
                    continue;
                }

                (float sx, float sy) = DropletDropLook.Dive(since - DropletDropLook.EnterAt);
                Box drop = Box.FromCenter(x, y, h * DropletDropLook.DropAspect * sx, h * sy);
                Box pot = PotBox(r, s, now, run.Pot);
                if (alpha < 1f)
                {
                    p.PushAlpha(Math.Max(0f, alpha));
                }

                if (drop.Bottom <= pot.Top)
                {
                    DrawDrop(p, drop, 0f);
                }
                else
                {
                    (float mx, float my, float rx, float ry) = DropletDropLook.Mouth(pot);
                    float line = (float)Math.Round(my);
                    if (drop.Top < line)
                    {
                        p.PushClip(new Box(drop.Left - 2f, drop.Top - 2f, drop.Right + 2f, line));
                        DrawDrop(p, drop, 0f);
                        p.PopClip();
                    }

                    p.PushClip(new Box(mx - rx, line, mx + rx, my + ry));
                    p.PushClipRound(new Box(mx - rx, my - ry, mx + rx, my + ry), ry);
                    DrawDrop(p, drop, 0f);
                    p.PopClip();
                    p.PopClip();
                }

                if (alpha < 1f)
                {
                    p.PopAlpha();
                }
            }
        }

        /// <summary>Pot <paramref name="pot"/> as drawn at <paramref name="now"/>: squashed and stretched about its foot by its latest landing.</summary>
        private static Box PotBox(DropletDropRegions r, DropletDropSession s, float now, int pot)
        {
            (float sx, float sy) = (1f, 1f);
            for (int i = 0; i < s.Game.Runs.Count; i++)
            {
                if (s.Game.Runs[i].Pot != pot)
                {
                    continue;
                }

                (float x, float y) = DropletDropLook.Squash(now - s.RunAt(i) - DropletDropLook.EnterAt);
                if (Math.Abs(y - 1f) > Math.Abs(sy - 1f))
                {
                    (sx, sy) = (x, y);
                }
            }

            Box b = r.Pots[pot];
            return new Box(b.CenterX - (b.Width * sx / 2f), b.Bottom - (b.Height * sy), b.CenterX + (b.Width * sx / 2f), b.Bottom);
        }

        /// <summary>
        /// The plank and the pots on it with their points; the 50's gilded in a glow. A drop landing in a pot lights it from
        /// behind, squashes it and springs it up in a fading wobble, and flashes it (its splash, <see cref="Splashes"/>, and its
        /// "+N", <see cref="Flights"/>, follow).
        /// </summary>
        private static void Pots(IPainter p, DropletDropRegions r, DropletDropSession s, float now)
        {
            p.Mark("ui.minigame.droplet.plank");
            if (p.HasSprite(Plank))
            {
                p.Sprite(Plank, r.Plank);
            }
            else
            {
                p.FillRound(r.Plank, r.Plank.Height * 0.4f, C.WoodMid);
            }

            p.Mark("ui.minigame.droplet.pot");
            var burst = new (float Grow, float Alpha)[DropletBoard.Lanes];
            var flash = new float[DropletBoard.Lanes];
            for (int i = 0; i < s.Game.Runs.Count; i++)
            {
                DropletRun run = s.Game.Runs[i];
                float since = now - s.RunAt(i) - DropletDropLook.EnterAt;
                (float grow, float alpha) = DropletDropLook.Burst(since);
                if (alpha > burst[run.Pot].Alpha)
                {
                    burst[run.Pot] = (grow, alpha);
                }

                flash[run.Pot] = Math.Max(flash[run.Pot], DropletDropLook.Flash(since));
            }

            // The lights first, behind all the pots, each soft to nothing: the pots themselves stay solid in front of them.
            int best = BestPot;
            for (int i = 0; i < r.Pots.Count; i++)
            {
                Box pot = r.Pots[i];
                if (i == best)
                {
                    PotLight(p, pot.CenterX, pot.CenterY, pot.Width * 2f, gold: true, 1f, 0.75f);
                }

                if (burst[i].Alpha > 0f)
                {
                    p.Mark("ui.minigame.droplet.splash");
                    PotLight(p, pot.CenterX, pot.Top + (pot.Height * 0.3f), pot.Width * 2f, gold: i == best, 0.7f + (0.6f * burst[i].Grow), burst[i].Alpha);
                }
            }

            p.Mark("ui.minigame.droplet.pot");
            for (int i = 0; i < r.Pots.Count; i++)
            {
                Box drawn = PotBox(r, s, now, i);
                if (p.HasSprite(Pot))
                {
                    p.Sprite(Pot, drawn);
                    if (i == best)
                    {
                        p.SpriteTint(Pot, drawn, C.GardenGemO.WithAlpha(0.55f));
                    }

                    if (flash[i] > 0f)
                    {
                        p.SpriteTint(Pot, drawn, C.CreamTop.WithAlpha(0.3f * flash[i]));
                    }
                }
                else
                {
                    Rgba clay = (i == best ? C.GardenGemO : C.ButtonOrange).Lighten(0.25f * flash[i]);
                    float[] body = { drawn.Left + (drawn.Width * 0.08f), drawn.Top + (drawn.Height * 0.2f), drawn.Right - (drawn.Width * 0.08f), drawn.Top + (drawn.Height * 0.2f), drawn.Right - (drawn.Width * 0.2f), drawn.Bottom, drawn.Left + (drawn.Width * 0.2f), drawn.Bottom };
                    p.FillPolygon(body, 0, 4, clay);
                    p.FillRound(new Box(drawn.Left, drawn.Top + (drawn.Height * 0.06f), drawn.Right, drawn.Top + (drawn.Height * 0.3f)), drawn.Height * 0.08f, clay.Lighten(0.12f));
                }

                p.Mark("font.shop");
                TextLook look = NavigationSkin.TitleLetters;
                Box value = new Box(drawn.Left, drawn.Top + (drawn.Height * 0.42f), drawn.Right, drawn.Bottom - (drawn.Height * 0.1f));
                p.Text(PlaytestText.F("minigame.droplet.value", DropletBoard.PotPoints[i]), value.CenterX, value.CenterY, OfferLook.CountType, look.FillTop, value.Width * 0.8f, value.Height * 0.7f / p.U(OfferLook.CountType.Size), look);
            }
        }

        /// <summary>A soft light <paramref name="side"/> pixels wide about (x, y), one picture whatever its <paramref name="scale"/>: gold behind the 50 and the pot that pays, water's behind the others.</summary>
        private static void PotLight(IPainter p, float x, float y, float side, bool gold, float scale, float alpha)
        {
            p.PushAlpha(alpha);
            p.PushTransform(0f, 0f, scale, x, y);
            p.Picture(gold ? UiRaster.DropletGoldKey : UiRaster.DropletWaterKey, Box.FromCenter(x, y, side, side), gold ? s_gold : s_water);
            p.PopTransform();
            p.PopAlpha();
        }

        private static readonly Func<int, int, byte[]> s_gold = (w, h) => UiRaster.DropletLight(w, h, C.DropletGlow, C.GardenGemO), s_water = (w, h) => UiRaster.DropletLight(w, h, C.CreamTop, C.ButtonBlue.Lighten(0.45f));

        /// <summary>
        /// The splash of a drop landing in its pot: a crown of water spreading round the mouth and a spray of drops thrown up in a
        /// fan and falling back; gold sparkles with them out of the 50.
        /// </summary>
        private static void Splashes(IPainter p, DropletDropRegions r, DropletDropSession s, float now)
        {
            int best = BestPot;
            for (int i = 0; i < s.Game.Runs.Count; i++)
            {
                DropletRun run = s.Game.Runs[i];
                float since = now - s.RunAt(i) - DropletDropLook.EnterAt;
                if (since <= DropletDropLook.SplashDelay || since >= DropletDropLook.SplashDelay + DropletDropLook.SpraySeconds)
                {
                    continue;
                }

                p.Mark("ui.minigame.droplet.splash");
                Box pot = PotBox(r, s, now, run.Pot);
                (float mx, float my, float rx, float ry) = DropletDropLook.Mouth(pot);
                (float grow, float alpha) = DropletDropLook.Crown(since);
                if (alpha > 0f)
                {
                    float cx = rx * (0.7f + (0.5f * grow)), cy = ry * (0.7f + (0.6f * grow));
                    p.PushSquash(1f, cy / cx, mx, my);
                    p.StrokeCircle(mx, my, cx, pot.Width * 0.09f * (1f - (0.6f * grow)), C.ButtonBlue.Lighten(0.3f).WithAlpha(0.85f * alpha));
                    p.StrokeCircle(mx, my, cx, pot.Width * 0.035f * (1f - (0.6f * grow)), C.CreamTop.WithAlpha(alpha));
                    p.PopTransform();
                }

                float w = pot.Width;
                for (int k = 0; k < DropletDropLook.CrownDrops; k++)
                {
                    if (DropletDropLook.CrownDrop(k, since) is not (float ex, float ey, float tall, float lean) || tall * w < 2f)
                    {
                        continue;
                    }

                    float fx = mx + (ex * rx), fy = my + (ey * ry);
                    Box spike = new Box(fx - (tall * w * DropletDropLook.DropAspect / 2f), fy - (tall * w), fx + (tall * w * DropletDropLook.DropAspect / 2f), fy);
                    DrawDrop(p, spike, lean, fx, fy);
                }

                for (int k = 0; k < DropletDropLook.SprayDrops; k++)
                {
                    if (DropletDropLook.Spray(k, since) is not (float dx, float dy, float size, float turn, float a))
                    {
                        continue;
                    }

                    Box drop = Box.FromCenter(mx + (dx * w), my + (dy * w), size * w * DropletDropLook.DropAspect, size * w);
                    p.PushAlpha(a);
                    DrawDrop(p, drop, turn, drop.CenterX, drop.CenterY);
                    if (run.Pot == best)
                    {
                        Star(p, mx - (dx * w * 0.85f), my + (dy * w * 0.95f), size * w * 0.42f, C.GardenGemO.Lighten(0.3f));
                    }

                    p.PopAlpha();
                }
            }
        }

        /// <summary>
        /// The drops' card at the bottom (the garden's card): the owner's drop with the count, the green "+" once none is left (a
        /// tap then gets more: the prototype's test); it shakes when a tap found no drop.
        /// </summary>
        private static void DropsCard(IPainter p, DesignApp app, DropletDropRegions r, DropletDropSession s, float now, bool held = false)
        {
            DropletDropGame game = s.Game;
            p.Mark("ui.minigame.droplet.drops");
            Box tile = r.Drops;
            if (s.EmptyAt >= 0f)
            {
                tile = tile.Offset(DropletDropLook.Shake(now - s.EmptyAt) * tile.Width, 0f);
            }

            SprigGardenScreen.Card(p, tile);
            (_, Box icon, Box plus, Box countBox) = SprigGardenLook.Tool(tile);
            if (game.Drops <= 0)
            {
                p.PushAlpha(0.5f);
            }

            float h = icon.Height * 0.86f;
            DrawDrop(p, Box.FromCenter(icon.CenterX, icon.CenterY, h * DropletDropLook.DropAspect, h), 0f);
            if (game.Drops <= 0)
            {
                p.PopAlpha();
            }

            p.Mark("font.shop");
            TextLook look = NavigationSkin.TitleLetters;
            p.Text(PlaytestText.F("minigame.droplet.count", game.Drops), countBox.CenterX, countBox.CenterY, OfferLook.CountType, look.FillTop, countBox.Width * 1.2f, countBox.Height * 0.92f / p.U(OfferLook.CountType.Size), look);
            if (p.HasSprite(GameNavigationDesign.Plus))
            {
                p.Sprite(GameNavigationDesign.Plus, plus);
            }
            else
            {
                p.FillCircle(plus.CenterX, plus.CenterY, plus.Width / 2f, C.ButtonPrimary);
                p.Line(plus.CenterX - (plus.Width * 0.22f), plus.CenterY, plus.CenterX + (plus.Width * 0.22f), plus.CenterY, plus.Width * 0.12f, C.TextOnColor);
                p.Line(plus.CenterX, plus.CenterY - (plus.Width * 0.22f), plus.CenterX, plus.CenterY + (plus.Width * 0.22f), plus.Width * 0.12f, C.TextOnColor);
            }

            if (held)
            {
                return;
            }

            p.Hit(r.Drops, () =>
            {
                if (s.Game.Drops <= 0)
                {
                    s.Game.AddDrops(DropletDropGame.TestDrops);
                }

                app.Sound.Play(SoundCue.Click);
            });
        }

        /// <summary>A tap on a lane: its drop falls for one drop; with none left the drops' card shakes.</summary>
        private static void Tap(DesignApp app, int lane)
        {
            DropletDropSession s = app.Droplet;
            if (s.Game.Drip(lane) != null)
            {
                app.Sound.Play(SoundCue.Tap);
            }
            else if (s.Game.Drops <= 0)
            {
                s.EmptyAt = app.Now;
                app.Sound.Play(SoundCue.Refused);
            }
        }

        /// <summary>
        /// Droplet Drop's explainer (<see cref="Explainers"/>, as the other mini-games'): the logo bright; the bar and the points lit,
        /// their caption under them (points fill the bar for the rewards); the branch lit, its caption under it (tap a drop: it
        /// bounces down the leaves for one drop); the pots lit, their caption over them (each pot its points, 50 in the middle).
        /// </summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            float u = p.U(1f);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            DropletDropRegions r = Regions(p);
            if (app.Droplet.Chest.Runs(app.Now))
            {
                return ChestOpeningView.Guide(p, app.Droplet.Chest.Plan, DrawLogo, r.Logo, ProgressBarLook.Parts(r.Bar).Final, ChestOpening.SignPlace(r.Timer, u));
            }

            var ex = new Explainer { Logo = DrawLogo, LogoBox = r.Logo };

            // The bar and the points lit, their caption just under the hanging drops (no arrow: the branch lies between).
            Box hanging = new Box(r.Branch.Left, r.Branch.Top, r.Branch.Right, r.HangY + (r.DropHeight * 0.6f));
            var points = new ExplainItem(PlaytestText.T("minigame.droplet.explain.points")) { CaptionUnits = 46f };
            (_, float pointsLine, _) = Explainers.Caption(p, points);
            points.At(safe.CenterX, hanging.Bottom + p.U(70f) + pointsLine)
                .Spot(new Box(r.Bar.Left, r.Bar.Top - (ProgressBarLook.PlaqueRise * r.Bar.Height), r.Bar.Right, r.Bar.Bottom), 2f, 30f);
            ex.Items.Add(points);

            // The drops lit, their caption over the leaves' middle, its arrow from its right side up past the first caption.
            var drop = new ExplainItem(PlaytestText.T("minigame.droplet.explain.drop")) { CaptionUnits = 44f };
            (_, float dropLine, _) = Explainers.Caption(p, drop);
            float middle = (r.RowYs[0] + r.RowYs[r.RowYs.Count - 1]) / 2f;
            drop.At(safe.CenterX, middle + dropLine)
                .Spot(hanging, 6f, 30f)
                .ArrowTo(hanging, ExplainerEdge.Bottom, ExplainerEdge.Right, 0.9f);
            ex.Items.Add(drop);

            Box pots = new Box(r.Plank.Left, r.Pots[0].Top, r.Plank.Right, r.Plank.Bottom);
            var gain = new ExplainItem(PlaytestText.T("minigame.droplet.explain.pots")) { CaptionUnits = 44f };
            (_, float gainLine, _) = Explainers.Caption(p, gain);
            gain.At(safe.CenterX, pots.Top - p.U(90f) - gainLine)
                .Spot(pots, 6f, 30f)
                .ArrowTo(r.Pots[BestPot], ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
            ex.Items.Add(gain);
            ex.TapY = r.Drops.CenterY;
            return ex;
        }
    }
}
