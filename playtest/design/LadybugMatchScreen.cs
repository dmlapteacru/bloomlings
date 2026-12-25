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
    /// Ladybug Match's game in the app's memory (<see cref="LadybugMatchGame"/>) with what its page needs beside it: the bar's
    /// checkpoints, when each card last turned and was found on the page's clock, the miss held up, the golden pair's show and
    /// the passage to the next layout (its motion plays from those moments). Leaving the page keeps all of it.
    /// </summary>
    public sealed class LadybugMatchSession
    {
        private float[] _upAt = Array.Empty<float>();
        private float[] _downAt = Array.Empty<float>();
        private float[] _foundAt = Array.Empty<float>();

        public LadybugMatchSession()
        {
            Reset(0f);
        }

        public LadybugMatchGame Game { get; private set; } = new LadybugMatchGame();

        /// <summary>
        /// The last chest's opening (the owner's word of 2026-12-23: the same chest here too): it begins on the stage as the curtains open after the
        /// last layout.
        /// </summary>
        public ChestEnd Chest { get; } = new ChestEnd(ChestPlan.Ladybug);

        /// <summary>The bar's checkpoints: one a layout, each its own rewards, the chest at the end.</summary>
        public SlingshotPhysicsCheckpoints Checkpoints { get; set; } = new SlingshotPhysicsCheckpoints(LadybugStages.Rewards(LadybugStages.All));

        /// <summary>The bar's fill in motion (<see cref="ProgressMotion"/>).</summary>
        public ProgressMotion Fill { get; } = new ProgressMotion();

        /// <summary>When the layout on came on (its checkpoint's scroll waits from here).</summary>
        public float StageAt { get; private set; }

        /// <summary>When the last miss turned its two cards up (−1 none), the golden pair matched (−1 none), the last layout was done (−1 none), a tap found no leaf (−1 never).</summary>
        public float MissAt { get; private set; } = -1f;

        public float RevealAt { get; private set; } = -1f;

        public float PassageAt { get; private set; } = -1f;

        public float EmptyAt { get; set; } = -1f;

        /// <summary>The layout done as it stood, drawn in the passage until the leaf covers it; its cards' found moments.</summary>
        public LadybugBoard? PassageFrom { get; private set; }

        public float[] PassageFoundAt { get; private set; } = Array.Empty<float>();

        /// <summary>When card <paramref name="i"/> of the layout on last turned up and down, and was found (−∞ never).</summary>
        public float UpAt(int i) => i < _upAt.Length ? _upAt[i] : float.NegativeInfinity;

        public float DownAt(int i) => i < _downAt.Length ? _downAt[i] : float.NegativeInfinity;

        public float FoundAt(int i) => i < _foundAt.Length ? _foundAt[i] : float.NegativeInfinity;

        /// <summary>What the layout done gave: it comes off the bar before the curtains close (<see cref="StageReward"/>; the owner's word of 2026-12-23); nothing after the last one, whose chest opens on the stage.</summary>
        public IReadOnlyList<SlingshotStage> Won => PassageFrom == null || Game.Finished ? Array.Empty<SlingshotStage>() : Checkpoints.Next(PassageFrom.Stage).Reward.All;

        /// <summary>The seconds since the bar began to fill for the layout done (below 0 before; the reward's clock).</summary>
        public float RewardTime(float now) => now - PassageAt - LadybugMatchLook.PairSeconds;

        /// <summary>How long the passage's clock waits for that.</summary>
        private float Waits => Won.Count == 0 ? 0f : LadybugMatchLook.PairSeconds + StageReward.Seconds(Won.Count) - LadybugMatchLook.HoldSeconds;

        /// <summary>When the passage's own clock stands at <paramref name="t"/>, in seconds after <see cref="PassageAt"/>.</summary>
        public float AfterDone(float t) => Waits + t;

        /// <summary>The passage's time at <paramref name="now"/>, or −1 when none plays: nought, the curtains still open, while the bar shows what the layout gave.</summary>
        public float Passage(float now)
        {
            if (PassageAt < 0f)
            {
                return -1f;
            }

            float t = Math.Max(0f, now - PassageAt - Waits);
            return t < LadybugMatchLook.PassageSeconds ? t : -1f;
        }

        /// <summary>Whether a tap on the cards waits: a miss held up, the golden pair's show (from its match on), the passage.</summary>
        public bool Busy(float now) =>
            (Game.Missed.A >= 0 && MissAt >= 0f && now - MissAt < LadybugMatchLook.MissHold)
            || (RevealAt >= 0f && now - RevealAt >= -LadybugMatchLook.TurnSeconds && now - RevealAt < LadybugMatchLook.RevealSeconds)
            || Passage(now) >= 0f;

        /// <summary>Turns a miss back once it was held long enough (the page's clock).</summary>
        public void Update(float now)
        {
            if (Game.Missed.A >= 0 && MissAt >= 0f && now - MissAt >= LadybugMatchLook.MissHold)
            {
                (int a, int b) = Game.Missed;
                Game.Conceal();
                float at = MissAt + LadybugMatchLook.MissHold;
                Stamp(_downAt, a, at);
                Stamp(_downAt, b, at);
            }
        }

        /// <summary>A tap on card <paramref name="i"/> at <paramref name="now"/>: the rules' turn, stamped for the page's motion.</summary>
        public LadybugFlip Tap(int i, float now)
        {
            (int heldA, int heldB) = Game.Missed;
            LadybugFlip flip = Game.Flip(i);
            if (flip.Kind == LadybugFlipKind.Refused)
            {
                return flip;
            }

            if (heldA >= 0 && Game.Missed.A != heldA)
            {
                // The miss turned back by this tap.
                Stamp(_downAt, heldA, now);
                Stamp(_downAt, heldB, now);
            }

            switch (flip.Kind)
            {
                case LadybugFlipKind.First:
                    Stamp(_upAt, i, now);
                    break;
                case LadybugFlipKind.Mismatch:
                    Stamp(_upAt, i, now);
                    MissAt = now;
                    break;
                case LadybugFlipKind.Match:
                    Stamp(_upAt, i, now);
                    Stamp(_foundAt, flip.First, now);
                    Stamp(_foundAt, flip.Second, now);
                    if (flip.Cleared)
                    {
                        PassageFrom = Game.Previous;
                        PassageFoundAt = (float[])_foundAt.Clone();
                        PassageAt = now;
                        RevealAt = -1f;
                        // The bar scrolls on once the curtains open.
                        StageAt = now + AfterDone(LadybugMatchLook.OpenAt);
                        if (Game.Finished)
                        {
                            Chest.Start(StageAt);
                        }

                        Fresh();
                    }
                    else if (flip.Golden)
                    {
                        // The golden pair shows the rest for a moment (not after the last pair: nothing is left to show).
                        RevealAt = now + LadybugMatchLook.TurnSeconds;
                    }

                    break;
            }

            return flip;
        }

        /// <summary>Starts over from the first layout (after the last).</summary>
        public void Restart(float now)
        {
            // The leaves left of the round before stay: they were won on levels.
            int left = Game.Leaves;
            Game = new LadybugMatchGame();
            Game.AddLeaves(left - LadybugMatchGame.StartLeaves);
            Reset(now);
        }

        private void Reset(float now)
        {
            StageAt = now;
            MissAt = -1f;
            RevealAt = -1f;
            PassageAt = -1f;
            PassageFrom = null;
            EmptyAt = -1f;
            Chest.Reset();
            Fresh();
        }

        private void Fresh()
        {
            int n = Game.Items.Count;
            _upAt = Filled(n);
            _downAt = Filled(n);
            _foundAt = Filled(n);
        }

        private static float[] Filled(int n)
        {
            var a = new float[n];
            for (int i = 0; i < n; i++)
            {
                a[i] = float.NegativeInfinity;
            }

            return a;
        }

        private static void Stamp(float[] at, int i, float now)
        {
            if (i >= 0 && i < at.Length)
            {
                at[i] = now;
            }
        }
    }

    /// <summary>
    /// Ladybug Match's page (the owner's pictures and preview of 2026-12-18, "making the mini-game"; the plan's addendum 02 §3,
    /// game 05): the owner's theatre behind it, the header (the blue info button opening the explainer, the owner's logo, the
    /// red round close), the checkpoints' bar with each layout's reward and the chest, the time left, the caption ("Find the
    /// pairs · 2 / 6"), the cards (the owner's leaf backs, cream faces with the owner's pictures, the golden pair's gold faces,
    /// a found pair's check) and the leaves' card at the bottom with its count and its "+". A tap turns a card over; two make an
    /// attempt: a pair stays open, a miss costs a leaf, shakes and turns back; the golden pair shows the rest for 2 s. The last
    /// pair found, the passage plays (the owner's curtains close over the page with the next scene, its reward and what wins it,
    /// and open on the new cards face down) and the next layout is playable at once: no popup between stages (addendum 02's
    /// binding rule). After the last layout they open on the bare stage, where the chest off the bar's end is tapped open (<see cref="LastChest"/>).
    /// Rewards are shown, not credited.
    /// </summary>
    public static class LadybugMatchScreen
    {
        /// <summary>The owner's pictures by the painter's names (the Decor folder).</summary>
        public static readonly string Background = PainterBase.DecorPrefix + OwnerPictures.LadybugBackgroundFile;

        public static readonly string Logo = PainterBase.DecorPrefix + OwnerPictures.LadybugLogo;

        public static readonly string Back = PainterBase.DecorPrefix + OwnerPictures.LadybugCardBack;

        public static readonly string Front = PainterBase.DecorPrefix + OwnerPictures.LadybugCardFront;

        public static readonly string Gold = PainterBase.DecorPrefix + OwnerPictures.LadybugCardGold;

        public static readonly string Leaf = PainterBase.DecorPrefix + OwnerPictures.LadybugLeaf;

        public static readonly string CheckPicture = PainterBase.DecorPrefix + OwnerPictures.LadybugCheck;

        public static readonly string Runner = PainterBase.DecorPrefix + OwnerPictures.LadybugRunner;

        public static readonly string CurtainLeft = PainterBase.DecorPrefix + OwnerPictures.LadybugCurtainLeftFile;

        public static readonly string CurtainRight = PainterBase.DecorPrefix + OwnerPictures.LadybugCurtainRightFile;

        /// <summary>A picture's painter name.</summary>
        public static string ItemPicture(LadybugItem item) => PainterBase.DecorPrefix + OwnerPictures.LadybugItemPicture(item);

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            LadybugMatchSession s = app.Ladybug;
            LadybugMatchGame game = s.Game;
            float now = app.Now;
            s.Update(now);
            p.Mark("ui.minigame.ladybug");
            Box screen = new Box(0f, 0f, p.Width, p.Height);
            p.Hit(screen, () => { });
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            float t = s.Passage(now);
            // The layout just done shows until the curtains are closed; after the last one they open on the bare stage and its chest.
            bool old = s.PassageFrom != null && t >= 0f && t < LadybugMatchLook.ClosedAt;

            LadybugRegions r = s.PassageFrom != null && (old || game.Finished)
                ? LadybugMatchLook.Page(safe, p.U(1f), s.PassageFrom!.Columns, s.PassageFrom.Rows)
                : LadybugMatchLook.Page(safe, p.U(1f), game.Columns, game.Rows);

            if (game.Stage + 1 >= game.StageCount)
            {
                ChestOpeningView.Warm(p, s.Chest.Plan, ChestEnd.Rewards(s.Checkpoints.Chest.Reward));
                if (app.DrawingCovered)
                {
                    s.Chest.Hold(now);
                }

                if (s.Chest.Runs(now))
                {
                    LastChest(p, app, screen, safe, r, s, now, t);
                    return;
                }
            }

            Backdrop(p, screen);
            Header(p, app, r);
            Progress(p, r, s, now, t);
            if (t < 0f)
            {
                // Not over the reward coming off the bar, nor under the curtains.
                MiniGameStagesCard.BarHit(p, app, r.Bar, MiniGameKind.Ladybug);
            }

            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(SlingshotScreen.UntilFriday(app.LocalNow)), prefix: false);
            Caption(p, r, s, now, t);
            if (old)
            {
                OldBoard(p, r, s, now);
            }
            else if (!game.Finished)
            {
                Board(p, r, s, now);
            }

            if (!game.Finished && !s.Busy(now))
            {
                p.Hit(r.Board.Inset(-r.Gap), () => Tap(app, r, p.TapPoint.X, p.TapPoint.Y));
            }

            LeavesCard(p, app, r, s, now);
            if (game.Leaves <= 0 && game.First < 0 && !game.Finished && t < 0f)
            {
                Box line = new Box(safe.Left, r.Leaves.Top - p.U(66f), safe.Right, r.Leaves.Top - p.U(10f));
                Letters(p, line, PlaytestText.T("minigame.ladybug.empty"), p.U(40f));
            }

            if (t >= 0f)
            {
                Curtains(p, safe, s, t);
                if (s.Won.Count > 0)
                {
                    StageRewardView.Draw(p, s.Won, s.RewardTime(now), StageRewardView.Spot(r.Bar, s.Checkpoints, s.PassageFrom!.Stage), RewardPicture);
                }
            }
            else if (!game.Finished && game.Found > 0 && game.Stage + 1 < game.StageCount && p is IPictureWarmer warmer && warmer.WarmsPictures)
            {
                (s_warmed, s_warmedFor) = (p, s);
                warmer.Warm(s_warm);
            }
        }

        /// <summary>The painter and the page the reward's pictures are asked ahead for, once a pair of the layout is found, and the asking itself.</summary>
        private static IPainter? s_warmed;

        private static LadybugMatchSession? s_warmedFor;

        private static readonly Action s_warm = () =>
        {
            SlingshotPhysicsCheckpoints all = s_warmedFor!.Checkpoints;
            LadybugRegions r = LadybugMatchLook.Page(ScreenLayout.SafeArea(s_warmed!.Width, s_warmed.Height, s_warmed.Insets), s_warmed.U(1f), s_warmedFor.Game.Columns, s_warmedFor.Game.Rows);
            StageRewardView.Warm(s_warmed, all.Next(s_warmedFor.Game.Stage).Reward.All, StageRewardView.Spot(r.Bar, all, s_warmedFor.Game.Stage), RewardPicture);
        };

        /// <summary>A reward's picture as large as <paramref name="box"/>: its icon, or the bar's own small chest, shut.</summary>
        private static void RewardPicture(IPainter p, SlingshotStage reward, Box box)
        {
            if (reward.Reward == SlingshotRewardKind.Chest)
            {
                ChestOpeningView.Rest(p, ChestPlan.Ladybug.Small, box);
            }
            else
            {
                SlingshotScreen.RewardIcon(p, reward, box);
            }
        }

        /// <summary>
        /// The page once the last layout's curtains open (<see cref="ChestOpening"/>): the bare stage, the leaves' card dropping away, and the
        /// chest leaping off the bar down onto the boards, where it waits for a tap and opens; "Play again" under it.
        /// </summary>
        private static void LastChest(IPainter p, DesignApp app, Box screen, Box safe, LadybugRegions r, LadybugMatchSession s, float now, float t)
        {
            ChestShow show = ChestOpeningView.Begin(p, app, s.Chest, now, screen, safe, ProgressBarLook.Parts(r.Bar).Final, ChestOpening.SignPlace(r.Timer, p.U(1f)), (pp, box) =>
            {
                Backdrop(pp, box);
                Stage(pp, box, safe, r);
            });
            if (ChestOpeningView.PushDrop(p, show, r.Leaves, 0f, -7f))
            {
                LeavesCard(p, app, r, s, now);
                ChestOpeningView.PopDrop(p);
            }

            ChestOpeningView.Taps(p, s.Chest, now, screen);
            Header(p, app, r);
            Progress(p, r, s, now, t);
            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(SlingshotScreen.UntilFriday(app.LocalNow)), prefix: false);
            ChestOpeningView.Dim(p, show);
            ChestOpeningView.Draw(p, show, ChestEnd.Rewards(s.Checkpoints.Chest.Reward), () => s.Restart(app.Now));
            if (t >= 0f)
            {
                Curtains(p, safe, s, t);
            }
        }

        /// <summary>The owner's stage deep enough for the chest (<see cref="LadybugMatchStage"/>), over his theatre: the chest stands on its boards, the treasure before it.</summary>
        private static void Stage(IPainter p, Box screen, Box safe, LadybugRegions r)
        {
            if (p.HasSprite(Background))
            {
                ChestOpeningLayout l = ChestOpening.Layout(screen, safe, ProgressBarLook.Parts(r.Bar).Final, ChestOpening.SignPlace(r.Timer, p.U(1f)), p.U(1f));
                s_stage.Lay(screen, l.Ground - (84f * l.V), l.Ground + (216f * l.V));
                p.Mark("ui.minigame.ladybug.stage");
                p.Triangles(MeshTexture.Sprite(Background), s_stage.Positions, s_stage.Uvs, s_stage.Indices, 0, s_stage.VertexCount, 0, s_stage.Indices.Length, 1f, s_stage.Alphas);
            }
        }

        private static readonly LadybugMatchStage s_stage = new LadybugMatchStage();

        /// <summary>The owner's theatre behind the page, covering it (a drawn purple stage while it is missing).</summary>
        private static void Backdrop(IPainter p, Box screen)
        {
            p.Mark("ui.minigame.ladybug.ground");
            if (p.SpriteSize(Background) is (int Width, int Height) size && size.Width > 0 && size.Height > 0)
            {
                float scale = Math.Max(screen.Width / size.Width, screen.Height / size.Height);
                p.Sprite(Background, Box.FromCenter(screen.CenterX, screen.CenterY, size.Width * scale, size.Height * scale));
                return;
            }

            p.FillRoundGradient(screen, 0f, C.BubblePurple.Lighten(0.2f), C.BubblePurple.Darken(0.35f));
            p.FillRoundGradient(new Box(0f, 0f, screen.Width, screen.Height * 0.07f), 0f, C.BubbleRed, C.BubbleRed.Darken(0.2f));
        }

        /// <summary>The header: the blue info button (the explainer), the owner's logo, the red round close.</summary>
        private static void Header(IPainter p, DesignApp app, LadybugRegions r)
        {
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, app.DrawingCovered ? (Action?)null : () => app.OpenExplainer(pp => Guide(pp, app)));
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", app.CardClose);
            DrawLogo(p, r.Logo);
        }

        private static void DrawLogo(IPainter p, Box box)
        {
            if (p.SpriteSize(Logo) is (int Width, int Height) size)
            {
                p.Mark("ui.minigame.ladybug.logo");
                float scale = Math.Min(box.Width / Math.Max(1, size.Width), box.Height / Math.Max(1, size.Height));
                p.Sprite(Logo, Box.FromCenter(box.CenterX, box.CenterY, size.Width * scale, size.Height * scale));
                return;
            }

            Kit.WoodSign(p, Box.FromCenter(box.CenterX, box.CenterY, box.Width, box.Height * 0.62f), PlaytestText.T("minigame.ladybug.title"), T.Title, SignDecor.Ivy);
        }

        /// <summary>The layouts done, as the stages popup counts them (<see cref="MiniGameStagesCard"/>).</summary>
        internal static int Reached(LadybugMatchSession s) => Math.Min(s.Checkpoints.Count, s.Game.Stage);

        /// <summary>How much of the layout on is done, as the bar shows it: the stages popup's way to the next stage.</summary>
        internal static float Part(LadybugMatchSession s) => s.Game.Finished || s.Game.Pairs == 0 ? 0f : s.Game.Found / (float)s.Game.Pairs;

        /// <summary>The checkpoints' bar (the game's, <see cref="ProgressBars"/>): a layout a checkpoint with its reward and count, the chest at the end; the fill grows with the pairs found.</summary>
        private static void Progress(IPainter p, LadybugRegions r, LadybugMatchSession s, float now, float t)
        {
            LadybugMatchGame game = s.Game;
            SlingshotPhysicsCheckpoints bar = s.Checkpoints;
            RewardCards.Warm(p, bar);
            int stage = Math.Min(game.Stage, game.StageCount - 1);
            float target = Math.Min(game.Stage, game.StageCount) + Part(s);
            int reached = game.Stage;
            bool left = false;
            if (s.PassageFrom is LadybugBoard from && t >= 0f && t < LadybugMatchLook.OpenAt)
            {
                // Until the curtains open the bar stays on the scene before: one pair short until the last one has been seen, then filled to its
                // checkpoint, off which what it gave comes (after the last scene the chest waits for the open stage).
                stage = from.Stage;
                reached = from.Stage;
                left = s.Won.Count > 0;
                target = left && s.RewardTime(now) >= 0f ? from.Stage + 1f : from.Stage + ((from.Pairs - 1f) / from.Pairs);
            }

            var state = new ProgressBarState
            {
                Track = bar.Track,
                Label = ProgressLabel.Plaque,
                Text = SlingshotPhysicsScreen.StageText(stage, bar.Count),
                Progress = s.Fill.Shown(target, now),
                Offset = bar.Offset(stage, now - s.StageAt),
                SinceReached = reached > 0 && s.PassageAt >= 0f ? s.Fill.SinceReached(reached, now) : -1f,
            };
            state = left ? StageRewardView.OnBar(state, stage, s.RewardTime(now), s.Won.Count) : s.Chest.OnBar(state, now);
            p.Mark("ui.minigame.ladybug.progress");
            ProgressBars.Draw(p, r.Bar, state, "ui.minigame.ladybug.progress", (pp, k, box) => SlingshotPhysicsScreen.Checkpoint(pp, bar.All[k], box, k < state.Reached, s.Chest, left && k == stage ? StageReward.Count(s.RewardTime(now)) : -1f));
        }

        /// <summary>The caption over the cards: the pairs found ("Find the pairs · 2 / 6"), "Remember them!" while the golden pair shows the rest; none once every layout is done (the sign says it then).</summary>
        private static void Caption(IPainter p, LadybugRegions r, LadybugMatchSession s, float now, float t)
        {
            LadybugMatchGame game = s.Game;
            bool old = t >= 0f && t < LadybugMatchLook.ClosedAt;
            if (game.Finished && !old)
            {
                return;
            }

            string text = s.PassageFrom is LadybugBoard from && old
                ? PlaytestText.F("minigame.ladybug.find", from.Pairs, from.Pairs)
                : s.RevealAt >= 0f && LadybugMatchLook.Revealing(now - s.RevealAt)
                    ? PlaytestText.T("minigame.ladybug.remember")
                    : PlaytestText.F("minigame.ladybug.find", game.Found, game.Pairs);
            Letters(p, r.Caption, text, r.Caption.Height * 0.62f);
        }

        /// <summary>White Lilita One letters in a dark outline (the garden's empty line).</summary>
        private static void Letters(IPainter p, Box line, string text, float height)
        {
            p.Mark("font.shop");
            p.Text(text, line.CenterX, line.CenterY, NavigationSkin.Balance, C.TextOnColor, line.Width * 0.94f, height / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
        }

        /// <summary>
        /// The cards of the layout on: each its face as its state, the moment it turned and the golden pair's show decide (a
        /// turn plays over <see cref="LadybugMatchLook.TurnSeconds"/>), a miss shaking while held, a found pair popping with its
        /// check (a new layout comes on under the closed curtains).
        /// </summary>
        private static void Board(IPainter p, LadybugRegions r, LadybugMatchSession s, float now)
        {
            LadybugMatchGame game = s.Game;
            p.Mark("ui.minigame.ladybug.card");
            bool revealing = s.RevealAt >= 0f && now - s.RevealAt < LadybugMatchLook.RevealSeconds + LadybugMatchLook.TurnSeconds && now >= s.RevealAt;
            if (revealing)
            {
                p.Mark("ui.minigame.ladybug.reveal");
            }

            for (int i = 0; i < game.Items.Count; i++)
            {
                Box card = LadybugMatchLook.Card(r, i);
                LadybugCardState state = game.States[i];
                bool up = state != LadybugCardState.Down;
                float changed = up ? s.UpAt(i) : s.DownAt(i);
                if (!up && s.RevealAt >= 0f && now >= s.RevealAt)
                {
                    float end = s.RevealAt + LadybugMatchLook.RevealSeconds;
                    if (now < end)
                    {
                        up = true;
                        changed = Math.Max(changed, s.RevealAt);
                    }
                    else if (end > changed)
                    {
                        changed = end;
                    }
                }

                if (game.Missed.A == i || game.Missed.B == i)
                {
                    card = card.Offset(LadybugMatchLook.Shake(now - s.MissAt) * card.Width, 0f);
                }

                float pop = 1f, check = state == LadybugCardState.Found ? 1f : 0f;
                if (state == LadybugCardState.Found)
                {
                    (pop, check) = LadybugMatchLook.Pop(now - s.FoundAt(i) - LadybugMatchLook.TurnSeconds);
                }

                DrawCard(p, Box.FromCenter(card.CenterX, card.CenterY, card.Width * pop, card.Height * pop), game.Items[i], up, now - changed, check);
            }
        }

        /// <summary>The layout just done, every pair open (its last pair still popping), under the ladybug's run and until the leaf covers it.</summary>
        private static void OldBoard(IPainter p, LadybugRegions r, LadybugMatchSession s, float now)
        {
            LadybugBoard from = s.PassageFrom!;
            p.Mark("ui.minigame.ladybug.card");
            for (int i = 0; i < from.Items.Count; i++)
            {
                Box card = LadybugMatchLook.Card(r, i);
                float foundAt = i < s.PassageFoundAt.Length ? s.PassageFoundAt[i] : float.NegativeInfinity;
                (float pop, float check) = LadybugMatchLook.Pop(now - foundAt - LadybugMatchLook.TurnSeconds);
                DrawCard(p, Box.FromCenter(card.CenterX, card.CenterY, card.Width * pop, card.Height * pop), from.Items[i], true, now - foundAt, check);
            }
        }

        /// <summary>
        /// A card: the owner's leaf back or its face (cream, gold for the star) with its picture, turning over
        /// <paramref name="sinceTurn"/> seconds after its last turn to <paramref name="up"/>; a found one's check grown to <paramref name="check"/>.
        /// </summary>
        internal static void DrawCard(IPainter p, Box card, LadybugItem item, bool up, float sinceTurn, float check)
        {
            (float width, bool newFace, float lift) = LadybugMatchLook.Turn(sinceTurn);
            bool face = newFace ? up : !up;
            // The turn squeezes the whole card (its picture with it) about its middle, lifted a little.
            p.PushSquash(Math.Max(0.02f, width), lift, card.CenterX, card.CenterY);
            p.FillRound(card.Offset(0f, card.Height * 0.05f).Inset(card.Width * 0.04f, card.Height * 0.02f), card.Width * 0.18f, C.GardenShadow.WithAlpha(0.35f));
            if (!face)
            {
                CardPicture(p, Back, card, C.ButtonPrimary);
                p.PopTransform();
                return;
            }

            CardPicture(p, item == LadybugItem.Star ? Gold : Front, card, item == LadybugItem.Star ? C.MedalGold : C.CreamFace);
            p.Mark("ui.minigame.ladybug.item");
            Box picture = LadybugMatchLook.Picture(card);
            if (p.HasSprite(ItemPicture(item)))
            {
                p.Sprite(ItemPicture(item), picture);
            }
            else
            {
                p.FillCircle(picture.CenterX, picture.CenterY, picture.Height * 0.32f, C.ButtonOrange);
            }

            p.PopTransform();

            if (check > 0f && width > 0.98f)
            {
                p.Mark("ui.minigame.ladybug.check");
                Box c = LadybugMatchLook.Check(card);
                Box grown = Box.FromCenter(c.CenterX, c.CenterY, c.Width * check, c.Height * check);
                if (p.HasSprite(CheckPicture))
                {
                    p.Sprite(CheckPicture, grown);
                }
                else
                {
                    Kit.CheckBadge(p, grown.CenterX, grown.CenterY, grown.Width);
                }
            }
        }

        private static void CardPicture(IPainter p, string picture, Box box, Rgba standIn)
        {
            if (p.HasSprite(picture))
            {
                p.Sprite(picture, box);
                return;
            }

            p.FillRound(box, box.Width * 0.18f, standIn.Darken(0.25f));
            p.FillRound(box.Inset(box.Width * 0.05f), box.Width * 0.15f, standIn);
        }

        /// <summary>
        /// The passage between layouts (the owner's curtains of 2026-12-18): the theatre's two curtains (the owner's pictures,
        /// plain red while they are missing) close over the whole page from its sides; closed, they show the next scene's card
        /// (<see cref="SceneCard"/>), then open on the next layout. Taps wait under them.
        /// </summary>
        private static void Curtains(IPainter p, Box safe, LadybugMatchSession s, float t)
        {
            float closed = LadybugMatchLook.Curtain(t);
            if (closed > 0f)
            {
                p.Mark("ui.minigame.ladybug.passage");
                p.Mark("ui.minigame.ladybug.curtain");
                Box screen = new Box(0f, 0f, p.Width, p.Height);
                (Box left, Box right) = LadybugMatchLook.Doors(screen, closed);
                Door(p, CurtainLeft, left, right: false);
                Door(p, CurtainRight, right, right: true);
                p.Hit(screen, () => { });
            }

            (float alpha, float scale) = LadybugMatchLook.Prize(t);
            if (alpha > 0f)
            {
                SceneCard(p, safe, s, t, alpha, scale);
            }
        }

        /// <summary>A curtain stretched over its box (the owner's picture is as tall as the page), its inner edge's shade over the page.</summary>
        private static void Door(IPainter p, string picture, Box box, bool right)
        {
            float shade = box.Width * 0.06f;
            Box edge = right ? new Box(box.Left - shade, box.Top, box.Left, box.Bottom) : new Box(box.Right, box.Top, box.Right + shade, box.Bottom);
            p.FillRect(edge, C.GardenShadow.WithAlpha(0.18f));
            if (p.SpriteSize(picture) is (int Width, int Height) size && size.Width > 0 && size.Height > 0)
            {
                p.SpritePart(picture, new Box(0f, 0f, size.Width, size.Height), box);
                return;
            }

            p.FillRoundGradient(box, 0f, C.BubbleRed.Lighten(0.08f), C.BubbleRed.Darken(0.2f));
            float trim = box.Width * 0.03f;
            p.FillRect(right ? new Box(box.Left, box.Top, box.Left + trim, box.Bottom) : new Box(box.Right - trim, box.Top, box.Right, box.Bottom), C.MedalGold);
        }

        /// <summary>
        /// The card on the closed curtains (the owner's words: "the curtains must show the next reward too, and a caption so the
        /// player understands"): the running ladybug bobbing, the next scene's title ("Scene 3"), "Next reward" over its reward
        /// big on a round medallion with its count, and what wins it ("Find 6 pairs to win it!"); after the last scene "Bravo!",
        /// "Grand prize" over the chest and "You won the grand prize!". It pops in and fades as the demo's (<see cref="LadybugMatchLook.Prize"/>).
        /// </summary>
        private static void SceneCard(IPainter p, Box safe, LadybugMatchSession s, float t, float alpha, float scale)
        {
            LadybugMatchGame game = s.Game;
            (Box runner, Box title, Box label, Box reward, Box caption) = LadybugMatchLook.PrizeCard(safe, p.U(1f));
            SlingshotCheckpoint prize = s.Checkpoints.All[Math.Min(game.Stage, s.Checkpoints.Count - 1)];
            string head = game.Finished ? PlaytestText.T("minigame.ladybug.bravo") : PlaytestText.F("minigame.ladybug.scene", game.Stage + 1);
            string over = game.Finished ? PlaytestText.T("minigame.ladybug.grand_prize") : PlaytestText.T("minigame.ladybug.next_reward");
            string line = game.Finished ? PlaytestText.T("minigame.ladybug.grand") : PlaytestText.F("minigame.ladybug.win_it", game.Pairs);
            float cx = safe.CenterX, cy = (runner.Top + caption.Bottom) / 2f;
            p.PushAlpha(alpha);
            p.PushTransform(0f, 0f, scale, cx, cy);
            float bob = LadybugMatchLook.Bob(t) * runner.Height;
            RunnerAt(p, runner.Offset(0f, -bob));
            Letters(p, title, head, title.Height * 0.8f);
            Letters(p, label, over, label.Height * 0.7f);
            Medallions(p, safe, reward, prize, s.Chest);
            Letters(p, caption, line, caption.Height * 0.62f);
            p.PopTransform();
            p.PopAlpha();
        }

        /// <summary>The rewards on the curtains (<see cref="SlingshotStage.All"/>), each on its medallion: one big in <paramref name="box"/>, two or three side by side, four and five in two rows.</summary>
        private static void Medallions(IPainter p, Box safe, Box box, SlingshotCheckpoint prize, ChestEnd end)
        {
            IReadOnlyList<SlingshotStage> given = prize.Reward.All;
            int rows = given.Count <= 3 ? 1 : 2, columns = (given.Count + rows - 1) / rows;
            float side = Math.Min(box.Height * (given.Count == 1 ? 1f : rows == 1 ? 0.84f : 0.53f), safe.Width * 0.94f / columns);
            for (int i = 0; i < given.Count; i++)
            {
                int row = i / columns, across = row == 0 ? columns : given.Count - columns;
                float x = box.CenterX + (((i - (row * columns)) - ((across - 1) / 2f)) * side), y = box.CenterY + ((row - ((rows - 1) / 2f)) * side);
                Medallion(p, Box.FromCenter(x, y, side, side), new SlingshotCheckpoint(prize.Stage, SlingshotStage.Of(given[i].Reward, given[i].Amount, given[i].Booster)), end);
            }
        }

        /// <summary>A reward on the curtains: a soft light, a round medallion (a gold ring round a cream face, a shadow under it) and the reward's icon with its count.</summary>
        private static void Medallion(IPainter p, Box box, SlingshotCheckpoint prize, ChestEnd end)
        {
            p.Mark("ui.minigame.ladybug.passage");
            Box glow = Box.FromCenter(box.CenterX, box.CenterY, box.Width * 1.45f, box.Height * 1.45f);
            p.Picture("ui.minigame.ladybug.passage/" + C.CreamTop.ToString(), glow, (w, h) => UiRaster.TeamLight(w, h, C.CreamTop));
            float r = box.Width * 0.46f;
            p.FillCircle(box.CenterX, box.CenterY + (r * 0.07f), r * 1.02f, C.GardenShadow.WithAlpha(0.4f));
            p.FillCircle(box.CenterX, box.CenterY, r, C.MedalGold.Darken(0.12f));
            p.FillCircle(box.CenterX, box.CenterY - (r * 0.03f), r * 0.95f, C.MedalGold);
            p.FillCircle(box.CenterX, box.CenterY, r * 0.84f, C.CreamTop);
            SlingshotPhysicsScreen.Checkpoint(p, prize, Box.FromCenter(box.CenterX, box.CenterY - (r * 0.04f), box.Width * 0.6f, box.Height * 0.6f), false, end);
        }

        /// <summary>The owner's running ladybug in <paramref name="box"/> (a red dot while the picture is missing).</summary>
        private static void RunnerAt(IPainter p, Box box)
        {
            p.Mark("ui.minigame.ladybug.runner");
            if (p.HasSprite(Runner))
            {
                p.Sprite(Runner, box);
                return;
            }

            p.FillCircle(box.CenterX, box.CenterY, box.Height * 0.4f, C.BubbleRed);
        }

        /// <summary>
        /// The leaves' card at the bottom (the garden's shovel card): the owner's leaf with the count and the "+"; with none left
        /// a tap on it gets more (the prototype's test); it shakes when a tap found no leaf.
        /// </summary>
        private static void LeavesCard(IPainter p, DesignApp app, LadybugRegions r, LadybugMatchSession s, float now)
        {
            LadybugMatchGame game = s.Game;
            p.Mark("ui.minigame.ladybug.leaves");
            Box tile = r.Leaves;
            if (s.EmptyAt >= 0f && now - s.EmptyAt < 0.4f)
            {
                float k = (now - s.EmptyAt) / 0.4f;
                tile = tile.Offset((float)Math.Sin(k * Math.PI * 6) * (1f - k) * tile.Width * 0.06f, 0f);
            }

            SprigGardenScreen.Card(p, tile);
            (_, Box icon, Box plus, Box countBox) = LadybugMatchLook.Leaves(tile);
            if (game.Leaves <= 0)
            {
                p.PushAlpha(0.5f);
            }

            LeafIcon(p, icon);
            if (game.Leaves <= 0)
            {
                p.PopAlpha();
            }

            p.Mark("font.shop");
            TextLook look = NavigationSkin.TitleLetters;
            p.Text(PlaytestText.F("minigame.garden.count", game.Leaves), countBox.CenterX, countBox.CenterY, OfferLook.CountType, look.FillTop, countBox.Width * 1.2f, countBox.Height * 0.92f / p.U(OfferLook.CountType.Size), look);
            if (p.HasSprite(GameNavigationDesign.Plus))
            {
                p.Sprite(GameNavigationDesign.Plus, plus);
            }
            else
            {
                p.FillCircle(plus.CenterX, plus.CenterY, plus.Width / 2f, C.ButtonPrimary);
            }

            p.Hit(tile, () =>
            {
                if (s.Game.Leaves <= 0)
                {
                    s.Game.AddLeaves(LadybugMatchGame.TestLeaves);
                }

                app.Sound.Play(SoundCue.Click);
            });
        }

        /// <summary>The leaves' icon: the owner's leaf, or a drawn one.</summary>
        internal static void LeafIcon(IPainter p, Box box)
        {
            p.Mark("ui.minigame.ladybug.leaf");
            if (p.SpriteSize(Leaf) is (int Width, int Height) size && size.Width > 0)
            {
                float k = Math.Min(box.Width / size.Width, box.Height / size.Height);
                p.Sprite(Leaf, Box.FromCenter(box.CenterX, box.CenterY, size.Width * k, size.Height * k));
                return;
            }

            p.FillRound(box.Inset(box.Width * 0.18f, box.Height * 0.08f), box.Width * 0.3f, C.ButtonPrimary);
        }

        /// <summary>A tap on the cards: the card under the finger turned over.</summary>
        private static void Tap(DesignApp app, LadybugRegions r, float x, float y)
        {
            LadybugMatchSession s = app.Ladybug;
            int i = LadybugMatchLook.CardAt(r, x, y);
            if (i < 0)
            {
                return;
            }

            LadybugFlip flip = s.Tap(i, app.Now);
            switch (flip.Kind)
            {
                case LadybugFlipKind.First:
                    app.Sound.Play(SoundCue.Tap);
                    break;
                case LadybugFlipKind.Match:
                    app.Sound.Play(flip.Cleared ? SoundCue.Win : SoundCue.Clear);
                    break;
                case LadybugFlipKind.Mismatch:
                    app.Sound.Play(SoundCue.Tap);
                    break;
                default:
                    if (s.Game.Leaves <= 0 && s.Game.First < 0 && s.Game.States[i] == LadybugCardState.Down)
                    {
                        s.EmptyAt = app.Now;
                        app.Sound.Play(SoundCue.Refused);
                    }

                    break;
            }
        }

        /// <summary>
        /// Ladybug Match's explainer (<see cref="Explainers"/>, as the garden's): the logo bright; the bar and the cards lit, the
        /// caption over the cards (find the pairs for the rewards); the leaves' card lit, its caption over it (a miss costs a
        /// leaf, a pair is free); the golden pair's card drawn, its caption under it (it shows every card for a moment).
        /// </summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            LadybugMatchGame game = app.Ladybug.Game;
            float u = p.U(1f);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            LadybugRegions r = LadybugMatchLook.Page(safe, u, game.Columns, game.Rows);
            if (app.Ladybug.Chest.Runs(app.Now))
            {
                return ChestOpeningView.Guide(p, app.Ladybug.Chest.Plan, DrawLogo, r.Logo, ProgressBarLook.Parts(r.Bar).Final, ChestOpening.SignPlace(r.Timer, u));
            }

            var ex = new Explainer { Logo = DrawLogo, LogoBox = r.Logo };

            var pairs = new ExplainItem(PlaytestText.T("minigame.ladybug.explain.pairs")) { CaptionUnits = 48f };
            (_, float pairsLine, _) = Explainers.Caption(p, pairs);
            pairs.At(safe.CenterX, r.Board.Top + p.U(40f) + pairsLine)
                .Spot(new Box(r.Bar.Left, r.Bar.Top - (ProgressBarLook.PlaqueRise * r.Bar.Height), r.Bar.Right, r.Bar.Bottom), 8f, (r.Bar.Height / 2f / u) + 8f)
                .ArrowTo(r.Bar, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f);
            ex.Items.Add(pairs);

            float card = Math.Min(r.Card, p.U(220f));
            Box gold = Box.FromCenter(safe.CenterX, r.Board.CenterY - p.U(20f), card, card);
            var golden = new ExplainItem(PlaytestText.T("minigame.ladybug.explain.golden")) { CaptionUnits = 46f };
            golden.Art(gold, (pp, box) => DrawCard(pp, box, LadybugItem.Star, true, 1f, 0f));
            ex.Items.Add(golden);

            Box leaves = r.Leaves;
            var miss = new ExplainItem(PlaytestText.T("minigame.ladybug.explain.leaves")) { CaptionUnits = 46f };
            (_, float missLine, _) = Explainers.Caption(p, miss);
            miss.At(safe.CenterX, leaves.Top - p.U(170f) - missLine)
                .Spot(leaves, 8f, (leaves.Height * 0.24f / u) + 8f)
                .ArrowTo(leaves, ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
            ex.Items.Add(miss);
            ex.TapY = r.Board.Top + (r.Board.Height * 0.78f);
            return ex;
        }
    }
}
