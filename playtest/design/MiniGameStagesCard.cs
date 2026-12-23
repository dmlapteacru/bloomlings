using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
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
        Ladybug,
        Butterfly,
        FlowerPop,
    }

    /// <summary>
    /// What the stages popup shows of a game: its title's string, a row for each stage with a reward (its number on the node and
    /// its rewards on the card), the rows reached, and the pill's words where the game has no
    /// time of its own (null: the time left to Friday, the weekly games').
    /// </summary>
    internal sealed record MiniGameStagesView(string TitleKey, IReadOnlyList<MiniGameStageRow> Rows, int Reached, string? Pill = null);

    /// <summary>A stage of the popup: its number (1-based) and its rewards.</summary>
    internal sealed record MiniGameStageRow(int Number, IReadOnlyList<RewardCards.Item> Rewards);

    /// <summary>
    /// The mini-games' stages popup (the owner's word of 2026-12-16: "a popup that opens when you tap the progress bar, say in
    /// the mini-games, showing all the achievements and stages of that mini-game"; the kit's <see cref="MiniGameStagesLook"/>),
    /// over the game's page. Since his word of 2026-12-21 ("bring them to this format, the cream popup and the cards as in the pass")
    /// it is Bloom Rewards' cream card with the game's title on the wooden sign, the red round close and the time left on the cream
    /// pill, and a well of the pass' rows (<see cref="RewardCards.Road"/>) in the game's colours, the stages from the first at the
    /// bottom to the chest at the top, three quarters of the screen's height and scrolling. A claimed stage's card shows only
    /// the check in its middle (his next word that day). Butterfly Catch and Flower Pop have it too since that word, with a row for each
    /// of their chests and "Stage n/y" on the pill (they have no deadline); with three rows the popup is only as tall as they need.
    /// </summary>
    public static class MiniGameStagesCard
    {
        /// <summary>The open game's stages <paramref name="now"/>, as its bar shows them.</summary>
        internal static MiniGameStagesView View(IPainter p, DesignApp app, MiniGameKind kind, float now) => kind switch
        {
            MiniGameKind.Garden => new MiniGameStagesView("minigame.garden.title", Rows(p, app.Garden.Checkpoints, app.Garden.Chest), SprigGardenScreen.Reached(app.Garden)),
            MiniGameKind.Nectar => new MiniGameStagesView("minigame.nectar.title", Rows(p, app.Nectar.Checkpoints, app.Nectar.Chest), BloomNectarScreen.Reached(app.Nectar, now)),
            MiniGameKind.Droplet => new MiniGameStagesView("minigame.droplet.title", Rows(p, app.Droplet.Checkpoints, app.Droplet.Chest), DropletDropScreen.Reached(app.Droplet, now)),
            MiniGameKind.Ladybug => new MiniGameStagesView("minigame.ladybug.title", Rows(p, app.Ladybug.Checkpoints), LadybugMatchScreen.Reached(app.Ladybug)),
            MiniGameKind.Butterfly => ButterflyCatchScreen.Stages(p, app.Butterfly),
            MiniGameKind.FlowerPop => FlowerPopScreen.Stages(p, app.FlowerPop),
            _ => new MiniGameStagesView("minigame.slingshot_physics.title", Rows(p, app.SlingshotPhysics.Checkpoints, app.SlingshotPhysics.Chest), SlingshotPhysicsScreen.Reached(app.SlingshotPhysics)),
        };

        /// <summary>A row for each checkpoint of a weekly game's bar; the last one's chest is the game's own where it has one (<paramref name="chest"/>).</summary>
        private static MiniGameStageRow[] Rows(IPainter p, SlingshotPhysicsCheckpoints checkpoints, ChestEnd? chest = null)
        {
            var rows = new MiniGameStageRow[checkpoints.Count];
            for (int i = 0; i < rows.Length; i++)
            {
                SlingshotStage reward = checkpoints.All[i].Reward;
                rows[i] = new MiniGameStageRow(i + 1, new[] { chest != null && reward.Reward == SlingshotRewardKind.Chest
                    ? new RewardCards.Item((pp, box) => ChestOpeningView.Rest(pp, chest.Plan.Rig, box), AmountText(reward), 0.02f, 0.98f) : Reward(p, reward) });
            }

            return rows;
        }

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

        /// <summary>The bar of a page whose plaque hangs under it (Butterfly Catch, Flower Pop) as a touch target: from under the page's top row down over the plaque.</summary>
        public static void TrackHit(IPainter p, DesignApp app, Box room, MiniGameKind kind)
        {
            if (!app.DrawingCovered)
            {
                p.Hit(room, () => app.OpenStages(kind));
            }
        }

        /// <summary>The popup as drawn now: following the fill up to the current stage, or where the player scrolled it.</summary>
        public static BloomRewardsRegions Regions(IPainter p, DesignApp app, int count, int reached, float since)
        {
            BloomRewardsRegions unscrolled = MiniGameStagesLook.Layout(p.Width, p.Height, p.Insets, count);
            float scroll = app.StagesScroll ?? MiniGameStagesLook.Following(unscrolled, reached, since);
            return MiniGameStagesLook.Layout(p.Width, p.Height, p.Insets, count, scroll);
        }

        /// <summary>The popup over the open game's page.</summary>
        public static void Draw(IPainter p, DesignApp app, float since)
        {
            MiniGameStagesView view = View(p, app, app.StagesGame, app.Now);
            int count = view.Rows.Count;
            int reached = Math.Max(0, Math.Min(count, view.Reached));
            BloomRewardsRegions r = Regions(p, app, count, reached, since);
            Kit.Scrim(p);
            p.Mark("ui.minigame.stages");
            p.PushTransform(0f, 0f, Kit.Pop(since), r.Card.CenterX, r.Card.CenterY);
            RewardCards.Panel(p, r.Card);
            p.Hit(r.Card, () => { });
            p.Mark("ui.offer.timer");
            RewardCards.Timer(p, r.Pill, view.Pill ?? OfferCatalog.TimeLeft(SlingshotScreen.UntilFriday(app.LocalNow)), view.Pill == null);
            RewardCards.Road(p, r, RewardTheme.Sand, reached, since, i => view.Rows[i].Number.ToString(System.Globalization.CultureInfo.InvariantCulture), (i, row) =>
                {
                    p.Mark("ui.minigame.stages.row");
                    RewardCards.Rewards(p, row, view.Rows[i].Rewards);
                });
            Kit.WoodSign(p, r.Sign, PlaytestText.T(view.TitleKey), T.Title, SignDecor.Ivy);
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", app.CardClose);
            p.PopTransform();

            // A drag over the stages scrolls them (a finger moving down shows the stages above); the view stops following.
            if (!app.DrawingCovered)
            {
                float max = r.MaxScroll;
                p.VerticalScroll(r.View, dy => app.StagesScroll = Math.Max(0f, Math.Min(max, (app.StagesScroll ?? MiniGameStagesLook.Following(MiniGameStagesLook.Layout(p.Width, p.Height, p.Insets, count), reached, since)) + dy)));
            }
        }

        /// <summary>A weekly game's stage's reward: the coin heap, a booster, a Coin Rush's coin with the stopwatch or the chest, with its amount.</summary>
        internal static RewardCards.Item Reward(IPainter p, SlingshotStage reward) => reward.Reward switch
        {
            SlingshotRewardKind.Coins => RewardCards.CoinsItem(p, reward.Amount),
            SlingshotRewardKind.Booster => RewardCards.BoosterItem(reward.Booster ?? "shuffle", reward.Amount).Scaled(0.92f),
            SlingshotRewardKind.CoinRush => new RewardCards.Item((pp, box) =>
            {
                SlingshotScreen.RewardIcon(pp, reward, box);
                RewardCards.Stopwatch(pp, box);
            }, AmountText(reward), 0.01f, 0.99f).Scaled(0.88f),
            _ => new RewardCards.Item((pp, box) => SlingshotScreen.RewardIcon(pp, reward, box), AmountText(reward), 0.02f, 0.98f),
        };

        /// <summary>A reward's amount on its card: the coins "+N", a booster's charges "×N", a Coin Rush's minutes "60m", the chest's words.</summary>
        internal static string AmountText(SlingshotStage reward) => reward.Reward switch
        {
            SlingshotRewardKind.Coins => PlaytestText.F("bloompass.plus", NumberText.Group(reward.Amount)),
            SlingshotRewardKind.Booster => PlaytestText.F("offer.times", reward.Amount),
            SlingshotRewardKind.CoinRush => PlaytestText.F("bloompass.minutes", reward.Amount),
            _ => SlingshotScreen.RewardText(reward),
        };
    }
}
