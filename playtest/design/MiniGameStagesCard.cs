using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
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
    /// its rewards on the card), the rows reached and how much of the way to the next one is done as the game's bar shows it, and the pill's words where the game has no
    /// time of its own (null: the time left to Friday, the weekly games').
    /// </summary>
    internal sealed record MiniGameStagesView(string TitleKey, IReadOnlyList<MiniGameStageRow> Rows, int Reached, float Part, string? Pill = null);

    /// <summary>A stage of the popup: its number (1-based), its rewards as its card shows them, and what its chest holds where one of them is a chest (null: none is).</summary>
    internal sealed record MiniGameStageRow(int Number, IReadOnlyList<RewardCards.Item> Rewards, IReadOnlyList<RewardCards.Item>? Chest = null);

    /// <summary>
    /// The mini-games' stages popup (the owner's word of 2026-12-16: "a popup that opens when you tap the progress bar, say in
    /// the mini-games, showing all the achievements and stages of that mini-game"; the kit's <see cref="MiniGameStagesLook"/>),
    /// over the game's page. Since his word of 2026-12-21 ("bring them to this format, the cream popup and the cards as in the pass")
    /// it is Bloom Rewards' cream card with the game's title on the wooden sign, the red round close and the time left on the cream
    /// pill, and a well of the pass' rows (<see cref="RewardCards.Road"/>) in the game's colours, the stages from the first at the
    /// bottom to the chest at the top, three quarters of the screen's height and scrolling. A claimed stage's card shows only
    /// the check in its middle (his next word that day). Butterfly Catch and Flower Pop have it too since that word, with a row for each
    /// of their chests and "Stage n/y" on the pill (they have no deadline); with three rows the popup is only as tall as they need. Since his
    /// word of 2026-12-25 a chest is shown as the chest the game's bar has, what it holds on its tooltip, and every card takes a press: a little
    /// smaller under the finger, then the tooltip with what wins it (<see cref="RewardTips"/>). A tap on a chest on the bar itself opens the
    /// same tooltip over the page (<see cref="BarTip"/>), the rest of the bar the popup.
    /// </summary>
    public static class MiniGameStagesCard
    {
        /// <summary>The open game's stages <paramref name="now"/>, as its bar shows them.</summary>
        internal static MiniGameStagesView View(IPainter p, DesignApp app, MiniGameKind kind, float now) => kind switch
        {
            MiniGameKind.Garden => new MiniGameStagesView("minigame.garden.title", Rows(p, app.Garden.Checkpoints.All.Select(c => c.Reward), app.Garden.Chest.Plan), SprigGardenScreen.Reached(app.Garden), SprigGardenScreen.Part(app.Garden, now)),
            MiniGameKind.Nectar => new MiniGameStagesView("minigame.nectar.title", Rows(p, app.Nectar.Checkpoints.All.Select(c => c.Reward), app.Nectar.Chest.Plan), BloomNectarScreen.Reached(app.Nectar, now), BloomNectarScreen.Part(app.Nectar, now)),
            MiniGameKind.Droplet => new MiniGameStagesView("minigame.droplet.title", Rows(p, app.Droplet.Checkpoints.All.Select(c => c.Reward), app.Droplet.Chest.Plan), DropletDropScreen.Reached(app.Droplet, now), DropletDropScreen.Part(app.Droplet, now)),
            MiniGameKind.Ladybug => new MiniGameStagesView("minigame.ladybug.title", Rows(p, app.Ladybug.Checkpoints.All.Select(c => c.Reward), app.Ladybug.Chest.Plan), LadybugMatchScreen.Reached(app.Ladybug), LadybugMatchScreen.Part(app.Ladybug)),
            MiniGameKind.Butterfly => ButterflyCatchScreen.Stages(p, app.Butterfly),
            MiniGameKind.FlowerPop => FlowerPopScreen.Stages(p, app.FlowerPop),
            _ => new MiniGameStagesView("minigame.slingshot_physics.title", Rows(p, app.SlingshotPhysics.Checkpoints.All.Select(c => c.Reward), app.SlingshotPhysics.Chest.Plan), SlingshotPhysicsScreen.Reached(app.SlingshotPhysics), SlingshotPhysicsScreen.Part(app.SlingshotPhysics)),
        };

        /// <summary>
        /// A row for each stage with all the rewards it gives (<see cref="SlingshotStage.All"/>), a chest shut: another's the small one, the last
        /// stage's the game's own whatever its rewards are, as on the bar (<paramref name="plan"/>).
        /// </summary>
        internal static MiniGameStageRow[] Rows(IPainter p, IEnumerable<SlingshotStage> stages, ChestPlan plan)
        {
            SlingshotStage[] all = stages.ToArray();
            return all.Select((stage, i) =>
                i == all.Length - 1 ? ChestRow(p, i + 1, stage, plan.Rig)
                : IsChest(stage) ? ChestRow(p, i + 1, stage, plan.Small)
                : new MiniGameStageRow(i + 1, stage.All.Select(reward => Reward(p, reward)).ToArray())).ToArray();
        }

        private static bool IsChest(SlingshotStage reward) => reward.Reward == SlingshotRewardKind.Chest;

        /// <summary>The row of a stage whose bar shows a chest whatever its rewards are (Butterfly Catch, Flower Pop): the chest, its rewards in it.</summary>
        internal static MiniGameStageRow ChestRow(IPainter p, int number, SlingshotStage stage, ChestRig rig) =>
            new MiniGameStageRow(number, new[] { RewardCards.ChestItem(rig) }, stage.Contents.Select(reward => Reward(p, reward)).ToArray());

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
            var room = new Box(bar.Left, bar.Top - (ProgressBarLook.PlaqueRise * bar.Height), bar.Right, foot);
            p.Hit(room, () => app.OpenStages(kind));
            app.BarChests.Boxes.Clear();
            app.BarChests.Kind = kind;
            ChestHit(p, app, room, ProgressBarLook.Parts(bar).Final, -1);
        }

        /// <summary>
        /// A chest on the page's bar as a touch target of its own (the owner's recording of 2026-12-25): a tap opens its tooltip, what it holds
        /// (<see cref="BarTip"/>). It stays inside the bar's own <paramref name="room"/> (<see cref="RewardTipLook.Inside"/>); <paramref name="row"/> is its row in the popup (−1: the last).
        /// </summary>
        private static void ChestHit(IPainter p, DesignApp app, Box room, Box chest, int row)
        {
            app.BarChests.Boxes.Add((chest, row));
            int index = app.BarChests.Boxes.Count - 1;
            p.Hit(RewardTipLook.Inside(Kit.Touch(p, chest), room), () =>
            {
                app.BarChests.Tip.Tap(index, app.Now);
                app.Sound.Play(SoundCue.Click);
            });
        }

        /// <summary>
        /// The open tooltip of a chest on the bar of the page drawn this frame, over the page: what the chest holds, or that it is taken; a tap
        /// anywhere closes it. A page that let its bar take no tap this frame (a passage, the last chest's show, a popup over it) has none.
        /// </summary>
        public static void BarTip(IPainter p, DesignApp app)
        {
            BarChests bar = app.BarChests;
            RewardTip tip = bar.Tip;
            bar.Drawn = bar.Boxes.Select(b => b.Box).ToArray();
            if (bar.Boxes.Count == 0)
            {
                tip.Reset();
                bar.Since = -1f;
                return;
            }

            bar.Since = bar.Since < 0f ? app.Now : bar.Since;
            RewardTips.Warm(p, app.Now - bar.Since, () => View(p, app, bar.Kind, app.Now).Rows.Select(row => row.Chest));

            bool going = tip.Gone >= 0 && app.Now - tip.GoneAt < RewardTipLook.CloseSeconds;
            if ((tip.Shown >= 0 || going) && Math.Max(tip.Shown, going ? tip.Gone : -1) < bar.Boxes.Count)
            {
                if (tip.Shown >= 0)
                {
                    p.Hit(new Box(0f, 0f, p.Width, p.Height), () => tip.Close(app.Now));
                }

                MiniGameStagesView view = View(p, app, bar.Kind, app.Now);
                (Box Box, int Row)[] chests = bar.Boxes.Select(b => (b.Box, b.Row < 0 ? view.Rows.Count - 1 : b.Row)).ToArray();
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets).Inset(p.U(14f));
                IReadOnlyList<RewardCards.Item>? Held(int i) => chests[i].Row < view.Reached ? null : view.Rows[chests[i].Row].Chest;
                string Said(int i) => RewardTips.Said("stage", view.Rows[chests[i].Row].Number, 1, chests[i].Row < view.Reached);
                RewardTips.Draw(p, tip, app.Now,
                    i => Held(i) is { } held ? RewardTipLook.Rewards(chests[i].Box, safe, p.U(1f), held.Count) : RewardTips.Words(p, Said(i), chests[i].Box, safe, onCard: false),
                    (i, t) =>
                    {
                        if (Held(i) is { } held)
                        {
                            RewardTips.RewardsOn(p, held, t);
                        }
                        else
                        {
                            RewardTips.WordsOn(p, Said(i), t);
                        }
                    });
            }

            bar.Boxes.Clear();
        }

        /// <summary>The bar of a page whose plaque hangs under it (Butterfly Catch, Flower Pop) as a touch target: from under the page's top row down over the plaque.</summary>
        /// <param name="chests">Each chest's box on the bar, in the popup's rows' order.</param>
        public static void TrackHit(IPainter p, DesignApp app, Box room, MiniGameKind kind, IEnumerable<Box> chests)
        {
            if (app.DrawingCovered)
            {
                return;
            }

            // The last chest stands out over the bar's end: the bar takes the finger as far as it does.
            Box[] boxes = chests.ToArray();
            room = new Box(Math.Min(room.Left, boxes.Min(b => b.Left)), room.Top, Math.Max(room.Right, boxes.Max(b => b.Right)), room.Bottom);
            p.Hit(room, () => app.OpenStages(kind));
            app.BarChests.Boxes.Clear();
            app.BarChests.Kind = kind;
            int row = 0;
            foreach (Box chest in boxes)
            {
                ChestHit(p, app, room, chest, row++);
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
            p.Hit(r.Card, () => app.CardTip.Close(app.Now));
            p.Mark("ui.offer.timer");
            RewardCards.Timer(p, r.Pill, view.Pill ?? OfferCatalog.TimeLeft(SlingshotScreen.UntilFriday(app.LocalNow)), view.Pill == null);
            RewardCards.Road(p, r, RewardTheme.Sand, reached, view.Part, since, i => view.Rows[i].Number.ToString(System.Globalization.CultureInfo.InvariantCulture), (i, row) =>
                {
                    p.Mark("ui.minigame.stages.row");
                    RewardCards.Rewards(p, row, view.Rows[i].Rewards);
                }, app.CardTip, app);
            Kit.WoodSign(p, r.Sign, PlaytestText.T(view.TitleKey), T.Title, SignDecor.Ivy);
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", app.CardClose);
            RewardTips.Warm(p, since, () => view.Rows.Select(row => row.Chest));
            RewardCards.Tip(p, r, app.CardTip, app, i => RewardTips.Said("stage", view.Rows[i].Number, view.Rows[i].Rewards.Count, i < reached), i => i < reached ? null : view.Rows[i].Chest);
            p.PopTransform();

            // A drag over the stages scrolls them (a finger moving down shows the stages above); the view stops following.
            if (!app.DrawingCovered)
            {
                float max = r.MaxScroll;
                p.VerticalScroll(r.View, dy =>
                {
                    app.CardTip.Close(app.Now);
                    app.StagesScroll = Math.Max(0f, Math.Min(max, (app.StagesScroll ?? MiniGameStagesLook.Following(MiniGameStagesLook.Layout(p.Width, p.Height, p.Insets, count), reached, since)) + dy));
                });
            }
        }

        /// <summary>One of a stage's rewards: the coin heap, a booster, or a Coin Rush's coin with the stopwatch, with its amount.</summary>
        internal static RewardCards.Item Reward(IPainter p, SlingshotStage reward) => reward.Reward switch
        {
            SlingshotRewardKind.Booster => RewardCards.BoosterItem(reward.Booster ?? "shuffle", reward.Amount).Scaled(0.92f),
            SlingshotRewardKind.CoinRush => new RewardCards.Item((pp, box) => SlingshotScreen.RewardIcon(pp, reward, box), PlaytestText.F("bloompass.minutes", reward.Amount), 0.01f, 0.99f).Scaled(0.88f),
            _ => RewardCards.CoinsItem(p, reward.Amount),
        };
    }
}
