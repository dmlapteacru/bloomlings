using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>The Bloom Pass (the owner's mockup "Bloom Pass · Sweet Hearts" of 2026-12-20): its tiers, its hearts, its claims, its saved state, its page's layout and its pictures.</summary>
    public class BloomPassTests
    {
        private static readonly DateTime Now = new DateTime(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc);

        [Test]
        public void ThePlan_HasTwentyTiersOfTenHearts_TheMockupsTiersSevenToTen()
        {
            IReadOnlyList<BloomPassTier> tiers = BloomPassPlan.Tiers;
            Assert.That(tiers.Count, Is.EqualTo(20));
            Assert.That(tiers.Select(t => t.Number), Is.EqualTo(Enumerable.Range(1, 20)));
            Assert.That(BloomPassPlan.TotalPoints, Is.EqualTo(200));
            Assert.That(tiers[6].Free, Is.EqualTo(new BloomPassReward(BloomPassRewardKind.Coins, 50)), "tier 7: 50 coins");
            Assert.That(tiers[6].Premium, Is.EqualTo(new BloomPassReward(BloomPassRewardKind.Coins, 150)), "tier 7 premium: 150 coins");
            Assert.That(tiers[7].Free.Boosters, Is.EqualTo(new BoosterGrant(0, 0, 1, 0)), "tier 8: a Return");
            Assert.That(tiers[7].Premium.Boosters, Is.EqualTo(new BoosterGrant(3, 0, 0, 0)), "tier 8 premium: three Extra Slots");
            Assert.That(tiers[8].Premium.Kind, Is.EqualTo(BloomPassRewardKind.Unlimited), "tier 9 premium: Return without limit");
            Assert.That(tiers[8].Premium.Amount, Is.EqualTo(15));
            Assert.That(tiers[9].Free.Kind, Is.EqualTo(BloomPassRewardKind.Gift), "tier 10: the gift");
            Assert.That(tiers[9].Premium.Kind, Is.EqualTo(BloomPassRewardKind.Avatar), "tier 10 premium: an avatar");
            foreach (BloomPassTier tier in tiers)
            {
                foreach (BloomPassReward reward in new[] { tier.Free, tier.Premium })
                {
                    Assert.That(reward.Amount, Is.GreaterThan(0), "tier " + tier.Number);
                    Assert.That(reward.Kind != BloomPassRewardKind.Avatar || AvatarCatalog.Get(reward.Avatar!) != null, Is.True, "tier " + tier.Number + "'s avatar is in the catalog");
                    Assert.That(reward.Kind != BloomPassRewardKind.Booster || reward.Boosters != null, Is.True, "tier " + tier.Number + "'s booster is known");
                }
            }
        }

        [Test]
        public void Hearts_FillTheTiersOneAfterAnother_NeverPastTheLast()
        {
            var g = new BloomPassGame("s.1", 0L);
            Assert.That((g.Reached, g.Current, g.InTier, g.Complete), Is.EqualTo((0, 1, 0, false)));
            g.AddPoints(86);
            Assert.That((g.Reached, g.Current, g.InTier), Is.EqualTo((8, 9, 6)), "the mockup's 6/10 toward tier 9");
            g.AddPoints(-5);
            Assert.That(g.Points, Is.EqualTo(86), "no hearts taken away");
            g.AddPoints(1000);
            Assert.That((g.Points, g.Reached, g.Current, g.InTier, g.Complete), Is.EqualTo((200, 20, 20, 10, true)));
            Assert.That(MiniGameTokens.Amount(MiniGameToken.PassHeart, 2), Is.EqualTo(6), "a Hard win: six hearts");
            Assert.That(MiniGameTokens.Amount(MiniGameToken.Acorn, 2), Is.EqualTo(2), "the others keep one a token");
        }

        [Test]
        public void Claims_AreOnceEach_TheFreeRowWhenReached_ThePremiumRowOnceUnlocked()
        {
            var g = new BloomPassGame("s.1", 0L);
            g.AddPoints(30);
            Assert.That(g.Claimable, Is.EqualTo(3));
            Assert.That(g.Claim(4, BloomPassTrack.Free), Is.EqualTo(BloomPassClaim.NotReached));
            Assert.That(g.Claim(0, BloomPassTrack.Free), Is.EqualTo(BloomPassClaim.NotReached));
            Assert.That(g.Claim(2, BloomPassTrack.Premium), Is.EqualTo(BloomPassClaim.Locked));
            Assert.That(g.Claim(2, BloomPassTrack.Free), Is.EqualTo(BloomPassClaim.Claimed));
            Assert.That(g.Claim(2, BloomPassTrack.Free), Is.EqualTo(BloomPassClaim.Already));
            Assert.That(g.IsClaimed(2, BloomPassTrack.Free) && !g.IsClaimed(1, BloomPassTrack.Free), Is.True);
            Assert.That(g.Claimable, Is.EqualTo(2));
            Assert.That(g.Unlock(), Is.True);
            Assert.That(g.Unlock(), Is.False, "bought once");
            Assert.That(g.Claimable, Is.EqualTo(5), "the three premium rewards join");
            Assert.That(g.Claim(2, BloomPassTrack.Premium), Is.EqualTo(BloomPassClaim.Claimed));
            Assert.That(g.RewardKey("p1", 2, BloomPassTrack.Premium), Is.EqualTo("bloompass/p1/s.1/2/premium"));
            Assert.That(g.RewardKey("p1", 2, BloomPassTrack.Free), Is.Not.EqualTo(g.RewardKey("p1", 2, BloomPassTrack.Premium)));
        }

        [Test]
        public void TheState_RoundTrips_AndTheSeasonEndsAfterFourteenDays()
        {
            var g = new BloomPassGame("sweet-hearts.3", 0L);
            Assert.That(g.Expired(Now), Is.False, "no end before the first open");
            g.StartAt(Now);
            g.AddPoints(57);
            g.Unlock();
            g.Claim(1, BloomPassTrack.Free);
            g.Claim(5, BloomPassTrack.Premium);
            BloomPassGame back = BloomPassGame.Parse(g.Format())!;
            Assert.That(back.Format(), Is.EqualTo(g.Format()));
            Assert.That((back.Season, back.Points, back.Premium), Is.EqualTo(("sweet-hearts.3", 57, true)));
            Assert.That(back.IsClaimed(1, BloomPassTrack.Free) && back.IsClaimed(5, BloomPassTrack.Premium) && !back.IsClaimed(5, BloomPassTrack.Free), Is.True);
            Assert.That(back.Expired(Now.AddDays(13.9)), Is.False);
            Assert.That(back.Expired(Now.AddDays(BloomPassPlan.DurationDays)), Is.True);
            Assert.That(BloomPassGame.Parse(new[] { "points=5" }), Is.Null, "no season, no state");
            BloomPassGame odd = BloomPassGame.Parse(new[] { "season=x", "points=9999", "free=18446744073709551615", "premium=yes" })!;
            Assert.That((odd.Points, odd.Premium), Is.EqualTo((200, false)), "kept within the plan");
            Assert.That(Enumerable.Range(1, 20).All(t => odd.IsClaimed(t, BloomPassTrack.Free)), Is.True);
        }

        [Test]
        public void TheLayout_PutsTheRowsUnderTheHead_TheFocusOnTheTierBeingEarned()
        {
            foreach ((float w, float h) in new[] { (1080f, 1920f), (1080f, 2340f), (1080f, 2520f), (1536f, 2048f) })
            {
                var insets = new Insets(80f, 60f);
                BloomPassRegions r = BloomPassLook.Layout(w, h, insets, 20, 8);
                Assert.That(r.Header.Top, Is.EqualTo(0f));
                Assert.That(r.Info.Top, Is.GreaterThanOrEqualTo(insets.Top), "the buttons under the safe area's top");
                Assert.That(r.Logo.Bottom, Is.LessThanOrEqualTo(r.Timer.Top + 1f), "the timer under the logo");
                Assert.That(r.Timer.Bottom, Is.LessThan(r.Panel.Top), "the timer on the scene");
                Assert.That(r.Bar.Top, Is.GreaterThan(r.Panel.Top));
                Assert.That(r.Well.Top, Is.GreaterThan(r.Bar.Bottom));
                Assert.That(r.Well.Bottom, Is.LessThanOrEqualTo(h - insets.Bottom + 0.5f), "the well inside the safe area");
                Assert.That(r.Unlock.Bottom, Is.LessThan(r.View.Top), "the head row over the rows");
                Assert.That(r.Free[0].Top, Is.GreaterThanOrEqualTo(r.View.Top));
                for (int i = 0; i < 20; i++)
                {
                    Assert.That(r.Free[i].Right, Is.LessThan(r.Nodes[i].CenterX), "free left of the track");
                    Assert.That(r.Premium[i].Left, Is.GreaterThan(r.Nodes[i].CenterX), "premium right of the track");
                    Assert.That(r.Free[i].CenterY, Is.EqualTo(r.Premium[i].CenterY).Within(0.01f));
                    if (i > 0)
                    {
                        Assert.That(r.Free[i].Top, Is.GreaterThan(r.Free[i - 1].Bottom), "the rows apart, the first tier at the top");
                    }
                }

                Assert.That(r.Line, Is.GreaterThan(r.Free[7].Bottom).And.LessThan(r.Free[8].Top), "the line under tier 8");
                float focus = BloomPassLook.Focus(r, 8);
                BloomPassRegions shown = BloomPassLook.Layout(w, h, insets, 20, 8, focus);
                Assert.That(shown.Free[6].Top, Is.EqualTo(shown.View.Top + (BloomPassLook.RowHead * shown.K)).Within(1f), "two rows over tier 9, as the mockup");
                BloomPassRegions end = BloomPassLook.Layout(w, h, insets, 20, 20, 1e6f);
                Assert.That(end.Free[19].Bottom, Is.LessThanOrEqualTo(end.View.Bottom + 0.5f), "the scroll stops at the last tier");
                Assert.That(end.Line, Is.Null, "no line once all are reached");
            }
        }

        [Test]
        public void TheCards_KeepTheirPartsInside_AndTheMotionsSettle()
        {
            var card = new Box(0f, 0f, 430f, 226f);
            foreach (bool counted in new[] { true, false })
            {
                BloomPassCardParts parts = BloomPassLook.Card(card, counted);
                foreach (Box part in new[] { parts.Icon, parts.Count, parts.Claim, parts.Check, parts.Padlock })
                {
                    Assert.That(part.Left >= card.Left && part.Right <= card.Right && part.Top >= card.Top && part.Bottom <= card.Bottom, Is.True, part.ToString());
                }

                Assert.That(parts.Icon.Bottom, Is.LessThanOrEqualTo(parts.Claim.Top + (card.Height * 0.06f)), "the Claim under the icon (touching at most)");
            }

            Assert.That(BloomPassLook.Fill(0.6f, 0f), Is.EqualTo(0f));
            Assert.That(BloomPassLook.Fill(0.6f, 5f), Is.EqualTo(0.6f).Within(1e-4f));
            Assert.That(BloomPassLook.ClaimPop(BloomPassLook.ClaimSeconds * 0.5f), Is.GreaterThan(1.05f));
            Assert.That(BloomPassLook.ClaimPop(BloomPassLook.ClaimSeconds), Is.EqualTo(1f));
            Assert.That(BloomPassLook.PadlockScale(-1f), Is.EqualTo(1f));
            Assert.That(BloomPassLook.PadlockScale(BloomPassLook.UnlockSeconds * 0.2f), Is.GreaterThan(1f), "a swell first");
            Assert.That(BloomPassLook.PadlockScale(BloomPassLook.UnlockSeconds), Is.EqualTo(0f).Within(1e-4f));
            Assert.That(BloomPassLook.State(3, 8, 20), Is.EqualTo(BloomPassRowState.Reached));
            Assert.That(BloomPassLook.State(9, 8, 20), Is.EqualTo(BloomPassRowState.Current));
            Assert.That(BloomPassLook.State(10, 8, 20), Is.EqualTo(BloomPassRowState.Later));
        }

        [Test]
        public void TheOwnersPictures_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            var pictures = new[]
            {
                (OwnerPictures.BloomPassLogo, OwnerPictures.BloomPassLogo + ".png"),
                (OwnerPictures.BloomPassBubble, OwnerPictures.BloomPassBubble + ".png"),
                (OwnerPictures.BloomPassHeaderFile, OwnerPictures.BloomPassHeaderFile),
                (OwnerPictures.BloomPassWellFile, OwnerPictures.BloomPassWellFile),
            };
            foreach ((string picture, string file) in pictures)
            {
                Assert.That(File.Exists(Path.Combine(folder, file)), Is.True, file);
                Assert.That(notices, Does.Contain("| `client/Assets/Bloomlings/Art/Decor/Resources/Decor/" + file + "` |"), file);
                Assert.That(source, Does.Contain("| `" + file + "` |"), file);
                Assert.That(AssetSlots.Has(OwnerPictures.SlotOf(picture)), Is.True, picture);
            }
        }
    }
}
