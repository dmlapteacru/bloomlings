using System;
using System.Collections.Generic;
using Bloomlings.Client.App.Progression;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The popup of Home's progress bar (the owner's mockup "Bloom Rewards" and his sprites of 2026-12-19: "Home has a progress
    /// bar; implement its opening, like the mockup; the buttons and some things from our game; the title"; the kit's
    /// <see cref="BloomRewardsLook"/>): a tap on the bar opens it over Home. His cream card, the game's wooden title sign with the
    /// blue (i) and the red round close over its corners, Home's bar (the wins toward the next milestone, its fill running from
    /// empty as it opens), the wins to go on the cream pill, and his green well with the milestones from the oldest at the bottom,
    /// drawn as the Bloom Pass' rows since his word of 2026-12-21 (<see cref="RewardCards.Road"/>): the last two granted (his green
    /// node, the check over the card's corner), the next one (his gold node with leaves and the pass' gold card, breathing) and the
    /// ones further on (his cream node, the padlock over the corner; the major ones gold), each card the milestone's rewards as the
    /// win's milestone card grants them, the coins "+N", the boosters and the item "×N". The rows scroll. Nothing is granted here:
    /// the milestones pay on the win, as before.
    /// </summary>
    public static class BloomRewardsCard
    {
        /// <summary>The room the popup takes on Home: between the header row and the bottom menu.</summary>
        public static Box Area(IPainter p)
        {
            ReferenceHomeRegions r = ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));
            float gap = r.W * 0.02f;
            return new Box(0f, r.Header.Bottom + gap, p.Width, Math.Max(r.Header.Bottom + gap + 1f, r.NavTop - gap));
        }

        /// <summary>The popup's rows for the player now.</summary>
        public static IReadOnlyList<BloomStep> Steps(DesignApp app) => BloomRewardsLook.Steps(app.Meta.Milestones, app.Meta.Progression.HighestCompletedLevel);

        /// <summary>The popup as drawn now: its rows scrolled where the player left them, or to the next milestone.</summary>
        public static BloomRewardsRegions Regions(IPainter p, DesignApp app, int count, int current)
        {
            Box area = Area(p);
            BloomRewardsRegions unscrolled = BloomRewardsLook.Layout(p.Width, area, count);
            float scroll = app.BloomRewardsScroll ?? BloomRewardsLook.Focus(unscrolled, current);
            return BloomRewardsLook.Layout(p.Width, area, count, scroll);
        }

        /// <summary>The popup over Home.</summary>
        public static void Draw(IPainter p, DesignApp app, float since)
        {
            IReadOnlyList<BloomStep> steps = Steps(app);
            int current = BloomRewardsLook.CurrentIndex(steps);
            BloomRewardsRegions r = Regions(p, app, steps.Count, current);
            Kit.Scrim(p);
            p.Mark("ui.bloomrewards");
            p.PushTransform(0f, 0f, Kit.Pop(since), r.Card.CenterX, r.Card.CenterY);
            RewardCards.Panel(p, r.Card, r.K);
            p.Hit(r.Card, () => { });
            Bar(p, app, r, since);
            Pill(p, app, r);
            RewardCards.Road(p, r, RewardTheme.Leaf, current, since, app.Now, i => BloomRewardsLook.Gold(steps[i]), i => NumberText.Group(steps[i].Level), (i, row) => Row(p, steps[i], row));
            Title(p, r);
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, app.DrawingCovered ? (Action?)null : () => app.OpenExplainer(pp => Guide(pp, app)));
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", app.CardClose);
            p.PopTransform();

            // A drag over the well scrolls the rows (a finger moving down shows the ones above).
            float max = r.MaxScroll, scroll = app.BloomRewardsScroll ?? BloomRewardsLook.Focus(BloomRewardsLook.Layout(p.Width, Area(p), steps.Count), current);
            if (!app.DrawingCovered)
            {
                p.VerticalScroll(r.View, dy => app.BloomRewardsScroll = Math.Max(0f, Math.Min(max, (app.BloomRewardsScroll ?? scroll) + dy)));
            }
        }

        /// <summary>The game's wooden title sign (the pages' plank) with "Bloom Rewards".</summary>
        private static void Title(IPainter p, BloomRewardsRegions r)
        {
            Kit.WoodSign(p, r.Sign, PlaytestText.T("bloomrewards.title"), T.Title, SignDecor.Ivy);
        }

        /// <summary>
        /// Home's bar (the same channel, green fill, end pictures and count): the wins toward the next milestone, the fill
        /// running from empty to them as the popup opens.
        /// </summary>
        private static void Bar(IPainter p, DesignApp app, BloomRewardsRegions r, float since)
        {
            p.Mark("ui.progress.bar");
            (int done, int span) = Span(app);
            float u = Math.Max(0f, Math.Min(1f, (since - BloomRewardsLook.BarDelay) / BloomRewardsLook.BarSeconds));
            float shown = done * (1f - ((1f - u) * (1f - u) * (1f - u)));
            Box channel = HomeBubbles.Channel(r.Bar);
            Box well = UiRaster.ProgressWell(channel);
            ProgressBars.ChannelAndFill(p, channel, shown > 1e-3f ? well.Left + Math.Max(well.Height * Math.Min(1f, shown), well.Width * shown / span) : well.Left, ProgressTints.Green, "ui.bloomrewards.bar");
            p.Mark("ui.home.progress.end");
            Kit.BoosterIcon(p, HomeBubbles.ProgressLeftIcon, HomeBubbles.BarEnd(r.Bar, false));
            Kit.BoosterIcon(p, HomeBubbles.ProgressRightIcon, HomeBubbles.BarEnd(r.Bar, true));
            ProgressBars.OnBar(p, channel, channel.CenterX, well.Width, (int)Math.Floor(shown + 1e-3f) + "/" + span);
        }

        /// <summary>The wins done and the span of Home's bar (from the last milestone to the next), as Home counts them.</summary>
        public static (int Done, int Span) Span(DesignApp app)
        {
            PlaytestMeta meta = app.Meta;
            int highest = meta.Progression.HighestCompletedLevel;
            if (!(meta.Milestones.Next(highest) is (int Level, MilestoneCadence _, int WinsToGo) next))
            {
                return (0, 1);
            }

            return BloomRewardsLook.Span(meta.Milestones.Table, next.Level, next.WinsToGo);
        }

        /// <summary>The wins to go on the cream pill under the bar ("21 wins to go").</summary>
        private static void Pill(IPainter p, DesignApp app, BloomRewardsRegions r)
        {
            (int done, int span) = Span(app);
            int left = Math.Max(0, span - done);
            Box pill = r.Pill;
            p.Mark("ui.skin.pill");
            Box text = Kit.HasSkin(p, SkinSlices.PillCream) ? Kit.Skin(p, SkinSlices.PillCream, pill) : pill;
            if (!Kit.HasSkin(p, SkinSlices.PillCream))
            {
                Kit.RaisedRow(p, pill, pill.Height / 2f);
            }

            p.Mark("font.shop");
            string words = left == 1 ? PlaytestText.T("bloomrewards.togo_one") : PlaytestText.F("bloomrewards.togo", left);
            p.Text(words, pill.CenterX, pill.CenterY, NavigationSkin.Balance, C.InkBrown, text.Width * 0.94f, pill.Height * 0.5f / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.InkBrown));
        }

        /// <summary>A milestone's rewards on its card, each with its count right under it: the coins "+N", the rest "×N" (as the pass').</summary>
        private static void Row(IPainter p, BloomStep step, Box row)
        {
            if (step.Grant == null)
            {
                return;
            }

            List<(Action<IPainter, Box> Icon, string Count)> rewards = Rewards(step.Grant);
            BloomRowParts parts = BloomRewardsLook.Row(row, rewards.Count);
            for (int k = 0; k < rewards.Count; k++)
            {
                (Box icon, Box count) = parts.Slots[k];
                rewards[k].Icon(p, icon);
                RewardCards.Count(p, rewards[k].Count, count);
            }
        }

        /// <summary>
        /// A milestone's rewards as the win's milestone card grants them: the coins (the coin heap that fits the amount), each
        /// booster with charges, and the item (its shape in its tint).
        /// </summary>
        public static List<(Action<IPainter, Box> Icon, string Count)> Rewards(MilestoneGrant grant)
        {
            var list = new List<(Action<IPainter, Box> Icon, string Count)>();
            if (grant.Petals > 0)
            {
                int coins = grant.Petals;
                list.Add(((p, box) => RewardCards.Coins(p, box, coins), PlaytestText.F("bloompass.plus", NumberText.Group(coins))));
            }

            if (grant.Boosters is BoosterGrant b)
            {
                foreach ((string id, int count) in new[] { ("extra_slot", b.ExtraSlot), ("shuffle", b.Shuffle), ("return", b.Return), ("bloom_burst", b.BloomBurst) })
                {
                    if (count > 0)
                    {
                        string booster = id;
                        list.Add(((p, box) => Kit.BoosterIcon(p, booster, box), PlaytestText.F("offer.times", count)));
                    }
                }
            }

            if (grant.Item != null)
            {
                CosmeticItem? item = PlaytestMeta.Cosmetics.TryGet(grant.Item, out CosmeticItem? found) ? found : null;
                list.Add(((p, box) => Item(p, box, item), PlaytestText.F("offer.times", 1)));
            }

            return list;
        }

        /// <summary>
        /// A milestone's item: a frame round a cream square (its picture where the shop has one), a badge as the profile shows it,
        /// else its shape in its tint (a star while it is unknown).
        /// </summary>
        private static void Item(IPainter p, Box box, CosmeticItem? item)
        {
            if (item != null && item.Id.StartsWith("frame.", StringComparison.Ordinal))
            {
                Box avatar = box.Scale(0.78f, 0.78f);
                p.FillRound(avatar, AvatarLook.Radius(avatar), C.CreamTop);
                Kit.Frame(p, avatar, item);
                return;
            }

            if (item != null && item.Id.StartsWith("badge.", StringComparison.Ordinal))
            {
                ProfileGamePainter.Badge(p, box, item);
                return;
            }

            string shape = item != null ? ShapeLibrary.CosmeticId(item.Shape) : "ui.star";
            p.Shape(ShapeLibrary.Has(shape) ? shape : "ui.star", box, item != null ? Visuals.Tint(item) : C.MedalGold);
        }

        /// <summary>The popup's explainer (its (i)): the bar, then the next milestone's card under it.</summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            IReadOnlyList<BloomStep> steps = Steps(app);
            int current = BloomRewardsLook.CurrentIndex(steps);
            BloomRewardsRegions r = Regions(p, app, steps.Count, current);
            float u = p.U(1f);
            var ex = new Explainer { Logo = (pp, box) => Kit.WoodSign(pp, box, PlaytestText.T("bloomrewards.title"), T.Title, SignDecor.Ivy), LogoBox = r.Sign };

            var bar = new ExplainItem(PlaytestText.T("bloomrewards.explain.bar")) { CaptionUnits = 44f };
            (_, float barLine, _) = Explainers.Caption(p, bar);
            bar.At(r.Card.CenterX, r.Pill.Bottom + p.U(60f) + barLine)
                .Spot(r.Bar, 6f, (r.Bar.Height / 2f / u) + 6f)
                .ArrowTo(r.Bar, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f);
            ex.Items.Add(bar);

            if (current < steps.Count && Visible(r, current))
            {
                Box row = r.Rows[current];
                var next = new ExplainItem(PlaytestText.T("bloomrewards.explain.next")) { CaptionUnits = 44f };
                (_, float nextLine, _) = Explainers.Caption(p, next);
                next.At(r.Card.CenterX, row.Bottom + p.U(80f) + nextLine)
                    .Spot(row, 6f, 24f)
                    .ArrowTo(row, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f);
                ex.Items.Add(next);
            }

            return ex;
        }

        /// <summary>Whether row <paramref name="index"/> is whole in the well's view.</summary>
        private static bool Visible(BloomRewardsRegions r, int index) => r.Rows[index].Top >= r.View.Top && r.Rows[index].Bottom <= r.View.Bottom;
    }
}
