using System;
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
    }

    /// <summary>
    /// What the stages popup shows of a game: its title's string, its checkpoints (a stage's reward each, the chest last), the
    /// stages done, and the colours of its well and cards.
    /// </summary>
    public sealed record MiniGameStagesView(string TitleKey, SlingshotPhysicsCheckpoints Checkpoints, int Reached, RewardTheme Theme);

    /// <summary>
    /// The mini-games' stages popup (the owner's word of 2026-12-16: "a popup that opens when you tap the progress bar, say in
    /// the mini-games, showing all the achievements and stages of that mini-game"; the kit's <see cref="MiniGameStagesLook"/>),
    /// over the game's page. Since his word of 2026-12-21 ("bring them to this format, the cream popup and the cards as in the pass")
    /// it is Bloom Rewards' cream card with the game's title on the wooden sign, the red round close and the time left on the cream
    /// pill, and a well of the pass' rows (<see cref="RewardCards.Road"/>) in the game's colours, the stages from the first at the
    /// bottom to the chest at the top, three quarters of the screen's height and scrolling. Rewards are shown, not credited (the
    /// prototype).
    /// </summary>
    public static class MiniGameStagesCard
    {
        /// <summary>The open game's stages <paramref name="now"/>, as its bar shows them.</summary>
        public static MiniGameStagesView View(DesignApp app, MiniGameKind kind, float now) => kind switch
        {
            MiniGameKind.Garden => new MiniGameStagesView("minigame.garden.title", app.Garden.Checkpoints, SprigGardenScreen.Reached(app.Garden), RewardTheme.Leaf),
            MiniGameKind.Nectar => new MiniGameStagesView("minigame.nectar.title", app.Nectar.Checkpoints, BloomNectarScreen.Reached(app.Nectar, now), RewardTheme.Berry),
            MiniGameKind.Droplet => new MiniGameStagesView("minigame.droplet.title", app.Droplet.Checkpoints, DropletDropScreen.Reached(app.Droplet, now), RewardTheme.Dew),
            MiniGameKind.Ladybug => new MiniGameStagesView("minigame.ladybug.title", app.Ladybug.Checkpoints, LadybugMatchScreen.Reached(app.Ladybug), RewardTheme.Berry),
            _ => new MiniGameStagesView("minigame.slingshot_physics.title", app.SlingshotPhysics.Checkpoints, SlingshotPhysicsScreen.Reached(app.SlingshotPhysics), RewardTheme.Leaf),
        };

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

        /// <summary>The popup as drawn now: following the gold up to the current stage, or where the player scrolled it.</summary>
        public static BloomRewardsRegions Regions(IPainter p, DesignApp app, int count, int reached, float since)
        {
            BloomRewardsRegions unscrolled = MiniGameStagesLook.Layout(p.Width, p.Height, p.Insets, count);
            float scroll = app.StagesScroll ?? MiniGameStagesLook.Following(unscrolled, reached, since);
            return MiniGameStagesLook.Layout(p.Width, p.Height, p.Insets, count, scroll);
        }

        /// <summary>The popup over the open game's page.</summary>
        public static void Draw(IPainter p, DesignApp app, float since)
        {
            MiniGameStagesView view = View(app, app.StagesGame, app.Now);
            int count = view.Checkpoints.Count;
            int reached = Math.Max(0, Math.Min(count, view.Reached));
            BloomRewardsRegions r = Regions(p, app, count, reached, since);
            Kit.Scrim(p);
            p.Mark("ui.minigame.stages");
            p.PushTransform(0f, 0f, Kit.Pop(since), r.Card.CenterX, r.Card.CenterY);
            RewardCards.Panel(p, r.Card, r.K);
            p.Hit(r.Card, () => { });
            p.Mark("ui.offer.timer");
            RewardCards.Timer(p, r.Pill, OfferCatalog.TimeLeft(SlingshotScreen.UntilFriday(app.LocalNow)));
            RewardCards.Road(p, r, view.Theme, reached, since, app.Now, i => MiniGameStagesLook.Gold(i, reached, count),
                i => (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), (i, row) => Reward(p, view.Checkpoints.All[i].Reward, row));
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

        /// <summary>
        /// A stage's reward on its card, as the pass': the coin heap, a booster, a Coin Rush's coin with the stopwatch or the
        /// chest, big in the middle with its amount right under it.
        /// </summary>
        private static void Reward(IPainter p, SlingshotStage reward, Box row)
        {
            p.Mark("ui.minigame.stages.row");
            (Box icon, Box amount) = BloomRewardsLook.Row(row, 1).Slots[0];
            switch (reward.Reward)
            {
                case SlingshotRewardKind.Coins:
                    RewardCards.Coins(p, icon, reward.Amount);
                    break;
                case SlingshotRewardKind.CoinRush:
                    SlingshotScreen.RewardIcon(p, reward, icon.Scale(0.88f, 0.88f));
                    RewardCards.Stopwatch(p, icon.Scale(0.88f, 0.88f));
                    break;
                default:
                    SlingshotScreen.RewardIcon(p, reward, icon.Scale(0.92f, 0.92f));
                    break;
            }

            RewardCards.Count(p, AmountText(reward), amount);
        }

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
