using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Client.Meta.DailyReward;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.Meta.DailyChallenge;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The meta card of frame 4 (spec 002 US3, FR-022) in the reference look (spec 005 §4.3, §4.6): the Daily Reward, the
    /// popups' card with the lotus heap and the day's five steps (spec 005 FR-050); the
    /// Remove Ads card of Home's No Ads scene (spec 005 FR-033, preview frame 32); and an item's player-facing name. The
    /// Store, the Leaderboard and the Collection are pages of their own since the owner's notes of 2026-10-04
    /// (<see cref="StoreScreen"/>, <see cref="LeaderboardScreen"/>, <see cref="CollectionScreen"/>).
    /// Ads are unavailable in the playtest (the Daily Reward's ad steps take their stand-in).
    /// </summary>
    public static class MetaCards
    {
        /// <summary>
        /// The Daily Reward card (spec 005 FR-050 as changed by the owner on 2026-12-13, <see cref="DailyRewardCard"/>): the
        /// steps as rows from top to bottom, step 1 on its own row and the others in a well along the progress track, each
        /// with its coin, its amount and its own button; state and the UTC reset come from the reward service.
        /// </summary>
        public static void DailyReward(IPainter p, DesignApp app, float since)
        {
            DailyRewardService daily = app.Meta.DailyReward;
            IReadOnlyList<DailyRewardStep> steps = daily.Steps;
            CardRegions r = Kit.Card(p, DailyRewardCard.ContentUnits(steps.Count), PlaytestText.T("daily_reward.title"), app.CardClose, Kit.Pop(since), sign: SignDecor.None);
            DailyRewardRegions d = DailyRewardCard.Layout(r.Body, p.U(1f), steps.Count);
            int claimed = daily.ClaimedToday;
            (int claimedStep, float claimedSince) = app.DailyClaim;

            Kit.Well(p, d.Well, p.U(36f));
            DailyTrack(p, d, steps, daily, claimed, claimedStep, claimedSince);
            for (int i = 0; i < steps.Count; i++)
            {
                DailyRewardStep step = steps[i];
                DailyRowParts parts = DailyRewardCard.Row(d.Rows[i], step.Petals > 0 && step.Booster.HasValue);
                DailyRow(p, app, daily, step, parts, step.Number == claimedStep ? claimedSince : 10f);
            }

            (string key, object[] args) = DailyRewardCard.Duration(daily.MinutesToNextDay);
            p.Text(PlaytestText.F(DailyRewardCard.CaptionKey(daily.CanClaim), PlaytestText.F(key, args)), d.Caption.CenterX, d.Caption.CenterY, T.Caption, C.InkBrownSoft, d.Caption.Width);
            Kit.EndCard(p);
        }

        /// <summary>A step's row: the cream slab, the coin and amount, and its button or the check.</summary>
        private static void DailyRow(IPainter p, DesignApp app, DailyRewardService daily, DailyRewardStep step, DailyRowParts parts, float claimedSince)
        {
            DailyStepState state = daily.StateOf(step.Number);
            p.Mark("ui.daily.step");
            Kit.RaisedRow(p, parts.Row, parts.Row.Height * 0.3f);
            p.PushAlpha(state == DailyStepState.Claimed ? 0.6f : 1f);
            if (step.Petals > 0)
            {
                Kit.Petal(p, parts.Coin);
                p.TextLeft(NumberText.Group(step.Petals), parts.Amount.Left, parts.Amount.CenterY, PopupDesign.Label, C.InkBrown, parts.Amount.Width, look: TextLook.Plain(C.InkBrown));
            }

            if (step.Booster is BoosterKind booster)
            {
                // Step 3's booster to try alone, step 5's most used one after its coins (the owner, 2026-12-13).
                p.Mark("ui.daily.booster");
                Box boosterBox = step.Petals > 0 ? parts.Icon2 : parts.Coin;
                Box count = step.Petals > 0 ? parts.Amount2 : parts.Amount;
                Kit.BoosterIcon(p, BoosterUsage.IdOf(booster), boosterBox);
                p.TextLeft(PlaytestText.F("daily_reward.booster_count", step.Boosters), count.Left, count.CenterY, PopupDesign.Label, C.InkBrown, count.Width, look: TextLook.Plain(C.InkBrown));
            }

            p.PopAlpha();

            Box button = parts.Button;
            string label = PlaytestText.T(DailyRewardCard.ButtonLabelKey(step.Ad, state == DailyStepState.Ready));
            string? icon = step.Ad ? "ui.ad" : null;
            if (state == DailyStepState.Claimed)
            {
                Box badge = DailyRewardCard.Badge(button);
                Kit.CheckBadge(p, badge.CenterX, badge.CenterY, badge.Width * DailyRewardCard.CheckPop(claimedSince));
            }
            else if (state == DailyStepState.Ready)
            {
                Kit.PrimaryButton(p, button, label, !step.Ad || DailyRewardService.AdStub ? () => app.ClaimDailyStep(step) : (Action?)null, style: PopupDesign.Label, iconId: icon);
            }
            else
            {
                Kit.SecondaryButton(p, button, label, null, iconId: icon);
                Box lockBox = DailyRewardCard.LockBox(button);
                Kit.LockBadge(p, lockBox.CenterX, lockBox.CenterY, lockBox.Width);
            }
        }

        /// <summary>The track down the well's left: a sunk groove, green down to the next step, and a stop by every row.</summary>
        private static void DailyTrack(IPainter p, DailyRewardRegions d, IReadOnlyList<DailyRewardStep> steps, DailyRewardService daily, int claimed, int claimedStep, float claimedSince)
        {
            if (d.Track.Height <= 0f)
            {
                return;
            }

            p.Mark("ui.daily.track");
            Kit.Well(p, d.Track.Inset(-p.U(3f), 0f), d.Track.Width, C.ParchmentEdge);
            if (DailyRewardCard.TrackFill(d, claimed) is Box fill)
            {
                p.FillRound(fill, fill.Width / 2f, GardenLook.Green.Face);
            }

            for (int i = 1; i < steps.Count; i++)
            {
                Box stop = d.Stops[i];
                switch (daily.StateOf(steps[i].Number))
                {
                    case DailyStepState.Claimed:
                        Kit.CheckBadge(p, stop.CenterX, stop.CenterY, stop.Width * (steps[i].Number == claimedStep ? DailyRewardCard.CheckPop(claimedSince) : 1f));
                        break;
                    case DailyStepState.Ready:
                        Kit.StarBadge(p, stop.CenterX, stop.CenterY, stop.Width);
                        break;
                    default:
                        Kit.KnobBadge(p, stop.CenterX, stop.CenterY, stop.Width * 0.86f);
                        break;
                }
            }
        }

        /// <summary>The separate Daily Challenge window. Puzzle content remains native-client only.</summary>
        public static void DailyChallenge(IPainter p,DesignApp app,float since, bool completed = false)
        {
            const float art=260,line=56;
            float content=10+art+24+2*line+22+72+26+DesignTokens.Size.CardPrimaryHeight+40;
            CardRegions r=Kit.Card(p,content,PlaytestText.T("daily.title"),app.CardClose,Kit.Pop(since),sign:SignDecor.None);
            float y=r.Body.Top+p.U(10);
            HomeScreen.ChallengePicture(p,Box.FromCenter(r.Body.CenterX,y+p.U(art/2),p.U(art),p.U(art)));
            if(completed)Kit.CheckBadge(p,r.Body.CenterX+p.U(art*.36f),y+p.U(art*.14f),p.U(art*.25f));
            y+=p.U(art+24);
            var lines=EndCards.Lines(p,PlaytestText.T(completed ? "daily.done" : "daily.description"),T.Body,r.Body.Width*.94f,2);
            for(int i=0;i<2;i++){if(i<lines.Count)p.Text(lines[i],r.Body.CenterX,y+p.U(line/2),T.Body,C.InkBrown,r.Body.Width*.94f);y+=p.U(line);}
            y+=p.U(22);
            Box reward=Box.FromCenter(r.Body.CenterX,y+p.U(36),p.U(340),p.U(72));
            Kit.Petal(p,new Box(reward.Left,reward.Top,reward.Left+p.U(72),reward.Bottom));
            p.Text(completed ? PlaytestText.T("daily.reward_collected") : PlaytestText.F("daily.reward",DailyChallengeRules.RewardPetals),reward.CenterX+p.U(40),reward.CenterY,PopupDesign.Label,C.InkBrown,reward.Width-p.U(80),look:TextLook.Plain(C.InkBrown));
            y+=p.U(72+26);
            Kit.PrimaryButton(p,ScreenLayout.CardButton(r.Body,y,true,p.Scale),PlaytestText.T(completed ? "daily.play_again" : "common.play"),()=>{app.CloseOverlay();app.HomeToast("Daily Challenge: not in the playtest yet");});
            Kit.EndCard(p);
        }

        public static void RemoveAds(IPainter p, DesignApp app, float since)
        {
            const float sceneUnits = 420f;
            const float lineUnits = 58f;
            const float captionUnits = 56f;
            float bodyWidth = ScreenLayout.Card(p.Width, p.Height, p.Insets, 0f).Body.Width;
            List<string> lines = EndCards.Lines(p, PlaytestText.T("remove_ads.body"), T.Body, bodyWidth * 0.92f, 3);
            float sceneHeight = sceneUnits * HomePromo.HeightShare;
            float content = 10f + sceneHeight + 14f + (lines.Count * lineUnits) + 36f + DesignTokens.Size.CardPrimaryHeight + captionUnits + 20f;
            CardRegions r = Kit.Card(p, content, PlaytestText.T("remove_ads.title"), app.CardClose, Kit.Pop(since), sign:SignDecor.None);
            float y = r.Body.Top + p.U(10f);

            // The No Ads scene at its idle pose, small and centered.
            float scene = Math.Min(p.U(sceneUnits), r.Body.Width);
            HomeScreen.Promo(p, PromoScene.NoAds, HomePromo.SceneBox(r.Body.CenterX - (scene / 2f), y, scene), app.PromoSeconds, calling: false);
            y += (scene * HomePromo.HeightShare) + p.U(14f);

            foreach (string line in lines)
            {
                p.Text(line, r.Body.CenterX, y + p.U(lineUnits / 2f), T.Body, C.InkBrown, r.Body.Width, look: TextLook.Plain(C.InkBrown));
                y += p.U(lineUnits);
            }

            // The purchase, off in the playtest: the disabled green button and the offline line under it.
            Box buy = ScreenLayout.CardButton(r.Body, y + p.U(36f), true, p.Scale);
            Kit.PrimaryButton(p, buy, PlaytestText.T("store.unavailable"), null,style:PrimaryActionDesign.Type(T.Button),set:GardenLook.Green.Disabled());
            p.Text(PlaytestText.T("store.offline"), r.Body.CenterX, buy.Bottom + p.U(captionUnits / 2f), T.Caption, C.InkBrownSoft, r.Body.Width);
            Kit.EndCard(p);

            // Home's toast lies under the scrim while this card is open: it shows under the card instead.
            string? toast = app.HomeToastText;
            if (toast != null && !app.DrawingCovered)
            {
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Kit.Toast(p, new Box(safe.Left, r.Card.Bottom, safe.Right, Math.Min(safe.Bottom, r.Card.Bottom + p.U(140f))), toast);
            }
        }

        /// <summary>
        /// The purchase confirmation (spec 005 FR-040; preview frame 49) over whatever asked (<see cref="DesignApp.ConfirmPurchase"/>),
        /// after the owner's mockup of 2026-12-18: the item's picture with its count, its name, a caption only for a state (no
        /// balance: "without the coins' plaque n → y"), Buy with the price (the purchase runs only now) and the red close
        /// instead of Cancel (nothing is bought; the system back too). A pending request that can be cancelled keeps
        /// "Cancel request" as plain text under the button.
        /// </summary>
        public static void Purchase(IPainter p, DesignApp app, float since)
        {
            PurchaseOffer? offer = app.Purchase.Offer;
            if (offer == null)
            {
                return;
            }

            PurchasePanel panel = app.Purchase;
            string note = PurchaseNote(panel, offer);
            bool price = panel.Stage == PurchaseStage.Confirm || panel.Stage == PurchaseStage.Reprice;
            string action = panel.Stage == PurchaseStage.Loading ? "purchase.checking_action" : price ? "purchase.buy" : "purchase.check_action";
            Kit.PurchaseCard(p, offer, app.PurchasePicture, note, panel.CanBuy || panel.CanCheck ? app.BuyConfirmed : (Action?)null,
                app.CloseOverlay, Kit.Pop(since), action, price, app.PurchaseAspect, panel.CanCancelPurchase ? panel.CancelPurchase : (Action?)null);
        }

        /// <summary>The purchase card's caption for the panel's state (empty when there is nothing to say: no balance).</summary>
        public static string PurchaseNote(PurchasePanel panel, PurchaseOffer offer) =>
            !panel.IsOnline && panel.Stage != PurchaseStage.Loading ? PlaytestText.T("purchase.offline") : panel.Stage switch
            {
                PurchaseStage.Loading => PlaytestText.T("purchase.checking"),
                PurchaseStage.Offline => PlaytestText.T("purchase.offline"),
                PurchaseStage.Pending => PlaytestText.T("purchase.pending"),
                PurchaseStage.Reprice => PlaytestText.T("purchase.price_changed"),
                PurchaseStage.Failed => PlaytestText.T(panel.Code == "account-changed" ? "purchase.account_changed" : "purchase.failed"),
                _ => panel.Code == "insufficient-funds" ? PlaytestText.T("gameplay.not_enough_petals") :
                    offer.RealMoney ? PlaytestText.T("purchase.store_next") : string.Empty,
            };

        /// <summary>The open purchase card's layout as <see cref="Purchase"/> lays it (its caption and text action).</summary>
        public static PurchaseConfirmRegions PurchaseLayout(IPainter p, DesignApp app) =>
            ScreenLayout.PurchaseConfirm(p.Width, p.Height, p.Insets, app.PurchaseAspect, app.Purchase.CanCancelPurchase,
                app.Purchase.Offer != null && PurchaseNote(app.Purchase, app.Purchase.Offer).Length > 0);

        /// <summary>
        /// A profile item's picture in a purchase's <paramref name="well"/>: a frame drawn round an empty disc, a badge as
        /// the profile shows it, else its catalog shape in its tint.
        /// </summary>
        public static void ItemPicture(IPainter p, Box well, CosmeticItem item)
        {
            float size = Math.Min(well.Width, well.Height) * 0.8f;
            Box mark = Box.FromCenter(well.CenterX, well.CenterY, size, size);
            switch (item.Kind)
            {
                case CosmeticKind.Frame:
                    Kit.Frame(p, mark.Inset(size * 0.12f), item);
                    return;
                case CosmeticKind.Badge:
                    ProfileGamePainter.Badge(p, mark, item);
                    return;
                default:
                    string shape = ShapeLibrary.CosmeticId(item.Shape);
                    p.Shape(ShapeLibrary.Has(shape) ? shape : "ui.star", mark.Inset(size * 0.08f), Visuals.Tint(item));
                    return;
            }
        }

        /// <summary>An item's player-facing name (<c>cosmetic.{id}</c> in the string table), else its catalog name.</summary>
        public static string ItemName(CosmeticItem item) =>
            item.Id.StartsWith(CosmeticCatalog.AchievementBadgePrefix, StringComparison.Ordinal)
                ? PlaytestText.T("profile.achievement." + item.Id.Substring(CosmeticCatalog.AchievementBadgePrefix.Length))
                : PlaytestText.Has("cosmetic." + item.Id) ? PlaytestText.T("cosmetic." + item.Id) : item.Name;
    }
}
