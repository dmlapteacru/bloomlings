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
        Ladybug,
        Rooftop,
    }

    /// <summary>
    /// What the stages popup shows of a game: its title's string, its checkpoints (a stage's reward each, the chest last) and
    /// the stages done.
    /// </summary>
    public sealed record MiniGameStagesView(string TitleKey, SlingshotPhysicsCheckpoints Checkpoints, int Reached);

    /// <summary>
    /// The mini-games' stages popup (the owner's word of 2026-12-16: "a popup that opens when you tap the progress bar, say in
    /// the mini-games, showing all the achievements and stages of that mini-game; adapt it to our design"; the kit's
    /// <see cref="MiniGameStagesLook"/>): over the game's page, the popups' card with the game's title on its sign and the
    /// round close, the time left on the dark pill, and the well of stages from the first at the bottom to the chest at the
    /// top along the Daily Reward's track, each the Store's card clear of the edges and the dots, its reward big in the
    /// middle and no points (the owner's words of that day): a claimed stage's card the check instead of its reward, the one
    /// being played in the green border with its node breathing in a warm glow, later ones their reward with the album's
    /// padlock on the corner. The popup is three quarters of the screen's height and its cards scroll, about four at a time;
    /// on opening the green climbs the groove to the current stage, each done node popping as it passes, the view following
    /// it. Rewards are shown, not credited (the prototype).
    /// </summary>
    public static class MiniGameStagesCard
    {
        /// <summary>The open game's stages <paramref name="now"/>, as its bar shows them.</summary>
        public static MiniGameStagesView View(DesignApp app, MiniGameKind kind, float now) => kind switch
        {
            MiniGameKind.Garden => new MiniGameStagesView("minigame.garden.title", app.Garden.Checkpoints, SprigGardenScreen.Reached(app.Garden)),
            MiniGameKind.Nectar => new MiniGameStagesView("minigame.nectar.title", app.Nectar.Checkpoints, BloomNectarScreen.Reached(app.Nectar, now)),
            MiniGameKind.Droplet => new MiniGameStagesView("minigame.droplet.title", app.Droplet.Checkpoints, DropletDropScreen.Reached(app.Droplet, now)),
            MiniGameKind.Ladybug => new MiniGameStagesView("minigame.ladybug.title", app.Ladybug.Checkpoints, LadybugMatchScreen.Reached(app.Ladybug)),
            MiniGameKind.Rooftop => new MiniGameStagesView("minigame.rooftop.title", app.Rooftop.Checkpoints, RooftopRomanceScreen.Reached(app.Rooftop)),
            _ => new MiniGameStagesView("minigame.slingshot_physics.title", app.SlingshotPhysics.Checkpoints, SlingshotPhysicsScreen.Reached(app.SlingshotPhysics)),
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

        /// <summary>The popup over the open game's page.</summary>
        public static void Draw(IPainter p, DesignApp app, float since)
        {
            MiniGameStagesView view = View(app, app.StagesGame, app.Now);
            int count = view.Checkpoints.Count;
            CardRegions card = Kit.Card(p, MiniGameStagesLook.ContentUnits(p.Width, p.Height, p.Insets), PlaytestText.T(view.TitleKey), app.CardClose, Kit.Pop(since), sign: SignDecor.None);
            p.Mark("ui.minigame.stages");
            int reached = Math.Max(0, Math.Min(count, view.Reached));
            float unit = p.U(1f);
            MiniGameStagesRegions unscrolled = MiniGameStagesLook.Layout(card.Body, unit, count);
            float scroll = Math.Max(0f, Math.Min(unscrolled.MaxScroll, app.StagesScroll ?? MiniGameStagesLook.Following(unscrolled, reached, since)));
            MiniGameStagesRegions r = MiniGameStagesLook.Layout(card.Body, unit, count, scroll);
            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(SlingshotScreen.UntilFriday(app.LocalNow)), prefix: false);
            Kit.Well(p, r.Well, p.U(36f));
            p.PushClipRound(r.View, p.U(30f));
            Track(p, r, reached, since);
            for (int i = 0; i < count; i++)
            {
                if (r.Rows[i].Bottom < r.View.Top || r.Rows[i].Top > r.View.Bottom)
                {
                    continue;
                }

                Row(p, view.Checkpoints.All[i], MiniGameStagesLook.Row(r.Rows[i]), MiniGameStagesLook.State(i, reached));
            }

            for (int i = 0; i < count; i++)
            {
                if (r.Nodes[i].Bottom < r.View.Top || r.Nodes[i].Top > r.View.Bottom)
                {
                    continue;
                }

                StageRowState state = MiniGameStagesLook.State(i, reached);
                float scale = state switch
                {
                    StageRowState.Done => MiniGameStagesLook.NodePop(since - MiniGameStagesLook.PassedAt(i, reached, count)),
                    StageRowState.Current => MiniGameStagesLook.CurrentNodeScale * MiniGameStagesLook.Breath(Math.Max(0f, since - MiniGameStagesLook.PassedAt(i, reached, count))),
                    _ => 1f,
                };
                Node(p, r.Nodes[i], i + 1, state, scale);
            }

            p.PopClip();

            // A drag over the stages scrolls them (a finger moving down shows the stages above); the view stops following.
            float max = r.MaxScroll;
            p.VerticalScroll(r.View, dy => app.StagesScroll = Math.Max(0f, Math.Min(max, (app.StagesScroll ?? scroll) + dy)));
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
        /// A stage's card: the Store's card (its gold border, the green one on the current stage), and on it the check in the
        /// middle once claimed, else the reward's icon big in the middle on a soft light with the amount under it (and the
        /// album's padlock on the bottom right corner on a later stage).
        /// </summary>
        private static void Row(IPainter p, SlingshotCheckpoint checkpoint, StageRowParts parts, StageRowState state)
        {
            p.Mark("ui.minigame.stages.row");
            Box row = parts.Row;
            // The Store's card: its gold border (the coin packs'), the stage being played in the green one.
            ShopGroup group = state == StageRowState.Current ? ShopGroup.NoAds : ShopGroup.Petals;
            p.Picture("shop.surface/" + ShopVisualKind.Card + "/" + group, row, (w, h) => ShopBodyDesign.Surface(ShopVisualKind.Card, w, h, group));
            Box amount = parts.Amount;
            if (state == StageRowState.Done)
            {
                // A claimed stage: the check instead of the reward.
                Box check = parts.Check;
                Kit.CheckBadge(p, check.CenterX, check.CenterY, check.Width);
                return;
            }

            Box light = parts.Light;
            Rgba glow = state == StageRowState.Current ? C.GardenGlow : C.CreamTop;
            for (int k = 3; k >= 1; k--)
            {
                p.FillCircle(light.CenterX, light.CenterY, light.Width * (0.2f + (0.1f * k)), glow.WithAlpha(state == StageRowState.Current ? 0.2f : 0.3f));
            }

            SlingshotScreen.RewardIcon(p, checkpoint.Reward, parts.Icon);

            // The amount in the offers' count letters (white in the dark outline).
            TextLook count = NavigationSkin.TitleLetters;
            p.Text(AmountText(checkpoint.Reward), amount.CenterX, amount.CenterY, OfferLook.CountType, count.FillTop, amount.Width, amount.Height * 0.86f / p.U(OfferLook.CountType.Size), count);
            if (state == StageRowState.Later)
            {
                Padlock(p, parts.Badge);
            }
        }

        /// <summary>The album's gold padlock (<see cref="AlbumNotebook.PadlockPicture"/>) fitted in <paramref name="box"/>; the drawn one while it is missing.</summary>
        private static void Padlock(IPainter p, Box box)
        {
            p.Mark("ui.album.padlock");
            string picture = PainterBase.AlbumPrefix + AlbumNotebook.PadlockPicture;
            if (p.HasSprite(picture))
            {
                (int Width, int Height)? size = p.SpriteSize(picture);
                p.Sprite(picture, AlbumLook.Fit(box, size?.Width ?? 1, size?.Height ?? 1));
            }
            else
            {
                p.Shape("ui.lock", box, C.MedalGold);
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
