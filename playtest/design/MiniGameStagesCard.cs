using System;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>The weekly mini-games whose bar opens the stages popup (<see cref="MiniGameStagesCard"/>).</summary>
    public enum MiniGameKind
    {
        Slingshot,
        Garden,
        Nectar,
        Droplet,
    }

    /// <summary>
    /// What the stages popup shows of a game: its title's string, its checkpoints (a stage's reward each, the chest last), the
    /// stages done, and each stage's goal where the game has one (Droplet Drop's points; null elsewhere).
    /// </summary>
    public sealed record MiniGameStagesView(string TitleKey, SlingshotPhysicsCheckpoints Checkpoints, int Reached, Func<int, string?> Goal);

    /// <summary>
    /// The mini-games' stages popup (the owner's word of 2026-12-16: "a popup that opens when you tap the progress bar, say in
    /// the mini-games, showing all the achievements and stages of that mini-game; adapt it to our design"; the kit's
    /// <see cref="MiniGameStagesLook"/>): over the game's page, the popups' card with the game's title on its sign and the
    /// round close, the time left on the dark pill, and the well of stages from the first at the bottom to the chest at the
    /// top along the Daily Reward's track: done stages faded with the check, the one being played in the own row's green with
    /// its node breathing in a warm glow, later ones with the padlock. On opening the green climbs the groove to the current
    /// stage, each done node popping as it passes. Rewards are shown, not credited (the prototype).
    /// </summary>
    public static class MiniGameStagesCard
    {
        /// <summary>The open game's stages <paramref name="now"/>, as its bar shows them.</summary>
        public static MiniGameStagesView View(DesignApp app, MiniGameKind kind, float now) => kind switch
        {
            MiniGameKind.Garden => new MiniGameStagesView("minigame.garden.title", app.Garden.Checkpoints, SprigGardenScreen.Reached(app.Garden), NoGoal),
            MiniGameKind.Nectar => new MiniGameStagesView("minigame.nectar.title", app.Nectar.Checkpoints, BloomNectarScreen.Reached(app.Nectar, now), NoGoal),
            MiniGameKind.Droplet => new MiniGameStagesView("minigame.droplet.title", app.Droplet.Checkpoints, DropletDropScreen.Reached(app.Droplet, now), DropletGoal),
            _ => new MiniGameStagesView("minigame.slingshot_physics.title", app.SlingshotPhysics.Checkpoints, SlingshotPhysicsScreen.Reached(app.SlingshotPhysics), NoGoal),
        };

        private static string? NoGoal(int stage) => null;

        /// <summary>Droplet Drop's goal of a stage: the points its milestone needs.</summary>
        private static string? DropletGoal(int stage) =>
            stage >= 0 && stage < DropletBoard.Milestones.Count ? PlaytestText.F("minigame.stages.points", NumberText.Group(DropletBoard.Milestones[stage])) : null;

        /// <summary>
        /// The bar as a touch target on its game's page (<paramref name="bar"/>, and the plaque standing over its top, down to
        /// <paramref name="bottom"/> where a button stands close under it): a tap opens the stages popup, unless something lies
        /// over the page.
        /// </summary>
        public static void BarHit(IPainter p, DesignApp app, Box bar, MiniGameKind kind, float? bottom = null)
        {
            if (app.DrawingCovered)
            {
                return;
            }

            float foot = Math.Min(bar.Bottom, bottom ?? bar.Bottom);
            p.Hit(new Box(bar.Left, bar.Top - (ProgressBarLook.PlaqueRise * bar.Height), bar.Right, foot), () => app.OpenStages(kind));
        }

        /// <summary>The popup over the open game's page.</summary>
        public static void Draw(IPainter p, DesignApp app, float since)
        {
            MiniGameStagesView view = View(app, app.StagesGame, app.Now);
            int count = view.Checkpoints.Count;
            CardRegions card = Kit.Card(p, MiniGameStagesLook.ContentUnits(count), PlaytestText.T(view.TitleKey), app.CardClose, Kit.Pop(since), sign: SignDecor.None);
            p.Mark("ui.minigame.stages");
            MiniGameStagesRegions r = MiniGameStagesLook.Layout(card.Body, p.U(1f), count);
            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(SlingshotScreen.UntilFriday(app.LocalNow)), prefix: false);
            Kit.Well(p, r.Well, p.U(36f));
            int reached = Math.Max(0, Math.Min(count, view.Reached));
            Track(p, r, reached, since);
            for (int i = 0; i < count; i++)
            {
                string? goal = view.Goal(i);
                Row(p, view.Checkpoints.All[i], MiniGameStagesLook.Row(r.Rows[i], i == count - 1, goal != null), MiniGameStagesLook.State(i, reached), goal);
            }

            for (int i = 0; i < count; i++)
            {
                StageRowState state = MiniGameStagesLook.State(i, reached);
                float scale = state switch
                {
                    StageRowState.Done => MiniGameStagesLook.NodePop(since - MiniGameStagesLook.PassedAt(i, reached, count)),
                    StageRowState.Current => MiniGameStagesLook.CurrentNodeScale * MiniGameStagesLook.Breath(Math.Max(0f, since - MiniGameStagesLook.PassedAt(i, reached, count))),
                    _ => 1f,
                };
                Node(p, r.Nodes[i], i + 1, state, scale);
            }

            Kit.EndCard(p);
        }

        /// <summary>The groove down the well's left and its green climbing from the first node to the current one.</summary>
        private static void Track(IPainter p, MiniGameStagesRegions r, int reached, float since)
        {
            if (r.Track.Height <= 0f)
            {
                return;
            }

            p.Mark("ui.minigame.stages.track");
            Kit.Well(p, r.Track.Inset(-p.U(3f), 0f), r.Track.Width, C.ParchmentEdge);
            if (MiniGameStagesLook.Fill(r, reached, since) is Box fill)
            {
                p.FillRound(fill, fill.Width / 2f, GardenLook.Green.Face);
            }
        }

        /// <summary>
        /// A stage's row: the raised slab (the own row's green on the current stage), its reward's icon and amount (faded once
        /// done), its goal under the amount, and the check (done) or the padlock (later) at its right.
        /// </summary>
        private static void Row(IPainter p, SlingshotCheckpoint checkpoint, StageRowParts parts, StageRowState state, string? goal)
        {
            p.Mark("ui.minigame.stages.row");
            Kit.RaisedRow(p, parts.Row, Math.Min(parts.Row.Height, p.U(MiniGameStagesLook.RowUnits)) * 0.3f, state == StageRowState.Current ? GardenLook.RowYou : null);
            p.PushAlpha(state == StageRowState.Done ? MiniGameStagesLook.DoneAlpha : 1f);
            SlingshotScreen.RewardIcon(p, checkpoint.Reward, parts.Icon);
            p.TextLeft(AmountText(checkpoint.Reward), parts.Amount.Left, parts.Amount.CenterY, PopupDesign.Label, C.InkBrown, parts.Amount.Width, look: TextLook.Plain(C.InkBrown));
            if (goal != null)
            {
                p.TextLeft(goal, parts.Goal.Left, parts.Goal.CenterY, T.Caption, C.InkBrownSoft, parts.Goal.Width, 0.9f, TextLook.Plain(C.InkBrownSoft));
            }

            p.PopAlpha();
            Box badge = parts.Badge;
            if (state == StageRowState.Done)
            {
                Kit.CheckBadge(p, badge.CenterX, badge.CenterY, badge.Width);
            }
            else if (state == StageRowState.Later)
            {
                Kit.LockBadge(p, badge.CenterX, badge.CenterY, badge.Width);
            }
        }

        /// <summary>
        /// A reward's amount on its row: a booster's charges as the bar counts them (×1), else the reward's words
        /// (<see cref="SlingshotScreen.RewardText"/>: the coins, a Coin Rush's minutes, the chest's coins and boosters).
        /// </summary>
        internal static string AmountText(SlingshotStage reward) =>
            reward.Reward == SlingshotRewardKind.Booster ? PlaytestText.F("offer.times", reward.Amount) : SlingshotScreen.RewardText(reward);

        /// <summary>
        /// A stage's node on the track with its number: a done stage's green ball and the current one's (in a warm glow), each
        /// in a white ring with white letters; a later one's cream knob with brown letters.
        /// </summary>
        private static void Node(IPainter p, Box node, int number, StageRowState state, float scale)
        {
            p.Mark("ui.minigame.stages.node");
            float size = node.Width * scale;
            float cx = node.CenterX, cy = node.CenterY;
            Box disc = Box.FromCenter(cx, cy, size, size);
            string text = number.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (state == StageRowState.Later)
            {
                float knobRing = size * 0.08f;
                Box knobOuter = disc.Inset(-knobRing);
                Kit.SoftShadow(p, knobOuter, knobOuter.Width / 2f, 0.25f, 0.06f);
                p.FillCircle(cx, cy, knobOuter.Width / 2f, C.CreamLine);
                p.Picture("ui.toggle/knob", disc, (w, h) => UiRaster.ToggleKnob(Math.Min(w, h)));
                p.Text(text, cx, cy, OfferLook.CountType, C.InkBrown, size * 0.8f, size * 0.52f / p.U(OfferLook.CountType.Size), TextLook.Plain(C.InkBrown));
                return;
            }

            if (state == StageRowState.Current)
            {
                // A warm glow round the stage being played.
                for (int k = 3; k >= 1; k--)
                {
                    p.FillCircle(cx, cy, size * (0.5f + (0.16f * k)), C.GardenGlow.WithAlpha(0.16f));
                }
            }

            float ring = size * 0.1f;
            Box outer = disc.Inset(-ring);
            Kit.SoftShadow(p, outer, outer.Width / 2f, 0.25f, 0.06f);
            p.FillCircle(cx, cy, outer.Width / 2f, Rgba.White);
            ColorSet green = GardenLook.Green;
            p.Picture("ui.badge.ball/green", disc, (w, h) => UiRaster.Ball(Math.Min(w, h), green.Face, green.Top, green.Lip, green.Line));
            p.Text(text, cx, cy, OfferLook.CountType, Rgba.White, size * 0.8f, size * 0.52f / p.U(OfferLook.CountType.Size), TextLook.OnColor(green));
        }
    }
}
