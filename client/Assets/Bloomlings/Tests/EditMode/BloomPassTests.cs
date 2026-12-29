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
                Assert.That(r.PremiumLabel.Bottom, Is.LessThanOrEqualTo(r.Unlock.Top + 1f), "\"Premium\" over its price");
                Assert.That(r.Unlock.CenterX, Is.EqualTo(r.Premium[0].CenterX).Within(1f), "the price in the middle over its cards");
                Assert.That(r.FreePill.CenterX, Is.EqualTo(r.Free[0].CenterX).Within(1f), "Free in the middle over its cards");
                Assert.That(r.Unlock.Width, Is.LessThan(r.Premium[0].Width * 0.8f), "the price button short (the owner's word of 2026-12-25)");
                Assert.That((r.Heart.Left + r.Badge.Right) / 2f, Is.EqualTo(w / 2f).Within(3f), "the hearts bar with its heart and node in the page's middle");
                Assert.That(r.Bar.Width, Is.LessThan(w * 0.4f), "half as long as it was");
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
        public void TheCards_KeepTheirPartsInside_ThePadlockAndCheckOverTheCorner_AndTheMotionsSettle()
        {
            var card = new Box(0f, 0f, 430f, 226f);
            foreach (bool counted in new[] { true, false })
            {
                BloomPassCardParts parts = BloomPassLook.Card(card, counted);
                foreach (Box part in new[] { parts.Icon, parts.Count })
                {
                    Assert.That(part.Left >= card.Left && part.Right <= card.Right && part.Top >= card.Top && part.Bottom <= card.Bottom, Is.True, part.ToString());
                }

                // The owner's word of 2026-12-21: the padlock and the check big over the bottom right corner, the Claim on the bottom edge.
                foreach (Box corner in new[] { parts.Padlock, parts.Check })
                {
                    Assert.That(card.Contains(corner.CenterX, corner.CenterY), Is.True, "its middle on the card");
                    Assert.That(corner.Right, Is.GreaterThan(card.Right), "over the right edge");
                    Assert.That(corner.Bottom, Is.GreaterThan(card.Bottom), "over the bottom edge");
                    Assert.That(corner.Height, Is.GreaterThanOrEqualTo(card.Height * 0.35f), "big");
                }

                Assert.That(parts.Padlock, Is.EqualTo(parts.Check), "the check where the padlock was");
                Assert.That(parts.Claim.Top, Is.LessThan(card.Bottom).And.GreaterThan(card.CenterY), "the Claim at the card's foot");
                Assert.That(parts.Claim.Bottom, Is.GreaterThanOrEqualTo(card.Bottom), "on its bottom edge");
                Assert.That(parts.Claim.Right, Is.LessThan(parts.Padlock.Left), "clear of the corner");
                Assert.That(parts.Icon.Bottom, Is.LessThanOrEqualTo(parts.Claim.Top + (card.Height * 0.06f)), "the Claim under the icon (touching at most)");
            }

            Assert.That(BloomPassLook.ClaimPop(BloomPassLook.ClaimSeconds * 0.5f), Is.GreaterThan(1.05f));
            Assert.That(BloomPassLook.ClaimPop(BloomPassLook.ClaimSeconds), Is.EqualTo(1f));
            Assert.That(BloomPassLook.PadlockScale(-1f), Is.EqualTo(1f));
            Assert.That(BloomPassLook.PadlockScale(BloomPassLook.UnlockSeconds * 0.2f), Is.GreaterThan(1f), "a swell first");
            Assert.That(BloomPassLook.PadlockScale(BloomPassLook.UnlockSeconds), Is.EqualTo(0f).Within(1e-4f));
            Assert.That(BloomPassLook.State(3, 8, 20), Is.EqualTo(BloomPassRowState.Reached));
            Assert.That(BloomPassLook.State(9, 8, 20), Is.EqualTo(BloomPassRowState.Current));
            Assert.That(BloomPassLook.State(10, 8, 20), Is.EqualTo(BloomPassRowState.Later));

            // The gold cards' shimmer sweeps across each card in turn down the column, then rests until the next loop.
            Assert.That(BloomPassLook.Shimmer(0f, 0), Is.EqualTo(0f));
            Assert.That(BloomPassLook.Shimmer(BloomPassLook.ShimmerSeconds * 0.5f, 0), Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(BloomPassLook.Shimmer(BloomPassLook.ShimmerSeconds + 0.01f, 0), Is.EqualTo(-1f));
            Assert.That(BloomPassLook.Shimmer(BloomPassLook.ShimmerStagger, 1), Is.EqualTo(0f).Within(1e-4f), "the next tier a little later");
            Assert.That(BloomPassLook.Shimmer(BloomPassLook.ShimmerLoop + 0.1f, 0), Is.EqualTo(BloomPassLook.Shimmer(0.1f, 0)).Within(1e-4f), "a loop");

            // A claim's copy leaps up, grows a little and fades out above the card; its stars twinkle out with it.
            Assert.That(BloomPassLook.ClaimFly(-0.01f), Is.Null);
            Assert.That(BloomPassLook.ClaimFly(BloomPassLook.ClaimFlySeconds), Is.Null);
            (float Rise, float Scale, float Alpha) early = BloomPassLook.ClaimFly(0.05f)!.Value;
            (float Rise, float Scale, float Alpha) late = BloomPassLook.ClaimFly(BloomPassLook.ClaimFlySeconds * 0.95f)!.Value;
            Assert.That(late.Rise, Is.GreaterThan(early.Rise).And.LessThanOrEqualTo(BloomPassLook.ClaimFlyRise));
            Assert.That(early.Alpha, Is.EqualTo(1f));
            Assert.That(late.Alpha, Is.LessThan(0.2f));
            Assert.That(Enumerable.Range(0, BloomPassLook.ClaimStars).All(i => BloomPassLook.ClaimStar(i, 0.3f) != null), Is.True);
            Assert.That(BloomPassLook.ClaimStar(0, BloomPassLook.ClaimFlySeconds), Is.Null);
            Assert.That(BloomPassLook.BarSparkle(0, BloomPassLook.SparkleSeconds), Is.Null);
            Assert.That(Enumerable.Range(0, BloomPassLook.BarSparkles).Select(i => BloomPassLook.BarSparkle(i, 0.1f)!.Value.X).All(x => x >= 0f && x <= 1f), Is.True, "along the bar");
            Assert.That(BloomPassLook.NodePop(BloomPassLook.BurstSeconds * 0.5f), Is.GreaterThan(1.1f));
            Assert.That(BloomPassLook.NodePop(BloomPassLook.BurstSeconds), Is.EqualTo(1f));
            Assert.That(BloomPassLook.PopIn(0f, 0.2f), Is.EqualTo(0f));
            Assert.That(BloomPassLook.PopIn(0.14f, 0.2f), Is.GreaterThan(1f), "an overshoot");
            Assert.That(BloomPassLook.PopIn(0.2f, 0.2f), Is.EqualTo(1f));

            // The gold cards' motes rise out from behind the card's top edge, over its width, a few seen at any time, each its own loop.
            var motes = new List<BloomPassMote>();
            for (float at = 0f; at < 10f; at += 0.05f)
            {
                for (int m = 0; m < BloomPassLook.Motes; m++)
                {
                    if (BloomPassLook.Mote(3, m, at) is BloomPassMote mote)
                    {
                        motes.Add(mote);
                    }
                }

                int seen = Enumerable.Range(0, BloomPassLook.Motes).Count(m => BloomPassLook.Mote(3, m, at) != null);
                Assert.That(seen, Is.GreaterThanOrEqualTo(2), "always a few in the air");
            }

            Assert.That(motes.All(m => m.X > 0.05f && m.X < 0.95f), Is.True, "over the card's width");
            Assert.That(motes.All(m => m.Y >= BloomPassLook.MoteStart - 1e-3f && m.Y <= BloomPassLook.MoteRise + 1e-3f), Is.True);
            Assert.That(motes.All(m => m.Alpha > 0f && m.Alpha <= 1f && m.Scale > 0f && m.Scale <= 1f), Is.True);
            Assert.That(motes.Max(m => m.Y), Is.GreaterThan(0.2f), "up through the gap above the card");
            Assert.That(BloomPassLook.Mote(3, 0, 1.7f)?.Y, Is.Not.EqualTo(BloomPassLook.Mote(4, 0, 1.7f)?.Y), "each card its own motes");
        }

        [Test]
        public void TheSeenHearts_AreWrittenOnlyWhileUnseen_AndAnOlderFileReadsAsAllSeen()
        {
            var g = new BloomPassGame("sweet-hearts.2", 0L);
            g.StartAt(Now);
            Assert.That((g.Seen, g.Unseen), Is.EqualTo((0, false)), "a new season starts from 0");
            Assert.That(g.Format().Any(l => l.StartsWith("seen=", StringComparison.Ordinal)), Is.False, "nothing unseen, no line");
            g.AddPoints(27);
            Assert.That((g.Seen, g.Unseen, g.SeenReached), Is.EqualTo((0, true, 0)), "the win's hearts not seen yet");
            Assert.That(g.Format(), Has.Member("seen=0"));
            BloomPassGame back = BloomPassGame.Parse(g.Format())!;
            Assert.That((back.Seen, back.Points), Is.EqualTo((0, 27)));
            Assert.That(back.Format(), Is.EqualTo(g.Format()));
            g.MarkSeen();
            Assert.That((g.Seen, g.Unseen, g.SeenReached), Is.EqualTo((27, false, 2)));
            Assert.That(g.Format().Any(l => l.StartsWith("seen=", StringComparison.Ordinal)), Is.False, "everything seen: the line goes");
            g.AddPoints(5);
            Assert.That(BloomPassGame.Parse(g.Format())!.Seen, Is.EqualTo(27));

            // An older file (before 2026-12-21) has no line: everything seen, so its first open plays nothing.
            BloomPassGame old = BloomPassGame.Parse(new[] { "season=sweet-hearts.1", "ends=1", "points=57", "premium=0", "free=0", "paid=0" })!;
            Assert.That((old.Seen, old.Unseen), Is.EqualTo((57, false)));
            Assert.That(BloomPassGame.Parse(new[] { "season=x", "points=40", "seen=99" })!.Seen, Is.EqualTo(40), "never past the hearts");
            Assert.That(BloomPassGame.Parse(new[] { "season=x", "points=40", "seen=-3" })!.Seen, Is.EqualTo(0));
            Assert.That(BloomPassGame.Parse(new[] { "season=x", "points=40", "seen=x" })!.Seen, Is.EqualTo(40), "unreadable: all seen");
        }

        [Test]
        public void TheOpening_FillsFromTheSeenHearts_BurstingAtEachTier_ThenScrollsAndMovesTheDivider()
        {
            // 6 seen, 27 now: tier 1 from 6/10 to full, tier 2 whole, tier 3 to 7/10.
            var o = new BloomPassOpening(6, 27, 10, 20);
            Assert.That((o.FromReached, o.ToReached, o.Crossed, o.BarFrom), Is.EqualTo((0, 2, 2, 6)));
            Assert.That(o.Fills.Count, Is.EqualTo(3));
            Assert.That(o.Fills.Select(f => (f.Tier, f.Burst)), Is.EqualTo(new[] { (1, true), (2, true), (3, false) }));
            Assert.That(o.Fills[0].From, Is.EqualTo(0.6f).Within(1e-5f));
            Assert.That(o.Fills[0].To, Is.EqualTo(1f));
            Assert.That(o.Fills[2].To, Is.EqualTo(0.7f).Within(1e-5f));
            Assert.That(o.Fills[0].Start, Is.EqualTo(BloomPassOpening.OpenDelay));
            Assert.That(o.Fills[0].End - o.Fills[0].Start, Is.EqualTo(BloomPassOpening.TierFillSeconds * 0.4f).Within(1e-4f), "a part tier in proportion");
            Assert.That(o.Fills[1].End - o.Fills[1].Start, Is.EqualTo(BloomPassOpening.TierFillSeconds).Within(1e-4f), "a whole tier");
            Assert.That(o.Fills[1].Start - o.Fills[0].End, Is.EqualTo(BloomPassOpening.NextFillAfter).Within(1e-4f), "the burst between");
            Assert.That(o.BarEnd, Is.EqualTo(o.Fills[2].End).Within(1e-4f));

            BloomPassBarPose start = o.Bar(0f);
            Assert.That((start.Share, start.Hearts, start.Node, start.BurstAge < 0f), Is.EqualTo((0.6f, 6, 1, true)), "the bar opens on what was seen");
            BloomPassBarPose filling = o.Bar((o.Fills[0].Start + o.Fills[0].End) / 2f);
            Assert.That(filling.Share, Is.GreaterThan(0.6f).And.LessThan(1f));
            Assert.That(filling.Node, Is.EqualTo(1));
            BloomPassBarPose full = o.Bar(o.Fills[0].End + 0.05f);
            Assert.That((full.Share, full.Hearts, full.Node), Is.EqualTo((1f, 10, 1)), "full for a moment: 10/10 is seen");
            Assert.That(full.BurstAge, Is.EqualTo(0.05f).Within(1e-4f));
            BloomPassBarPose burst = o.Bar(o.Fills[0].End + BloomPassOpening.FullSeconds + 0.01f);
            Assert.That((burst.Share, burst.Hearts, burst.Node), Is.EqualTo((0f, 0, 2)), "then empty, tier 2 on its node");
            BloomPassBarPose second = o.Bar(o.Fills[1].End + BloomPassOpening.FullSeconds + 0.01f);
            Assert.That((second.Share, second.Node), Is.EqualTo((0f, 3)));
            BloomPassBarPose end = o.Bar(o.Total + 1f);
            Assert.That((end.Hearts, end.Node, end.NodeReached), Is.EqualTo((7, 3, false)));
            Assert.That(end.Share, Is.EqualTo(0.7f).Within(1e-5f));

            // From no tier there is no old line: the rows go at once.
            Assert.That((o.HadLine, o.HasLine), Is.EqualTo((false, true)));
            Assert.That(o.ScrollStart, Is.EqualTo(o.BarEnd + BloomPassOpening.AfterBarSeconds).Within(1e-4f));
            Assert.That((o.LineGrowth(0f), o.Coin(0f).Scale, o.Padlock(o.LeapAt + 0.1f, 1000f)), Is.EqualTo((0f, 0f, (BloomPassLockPose?)null)));
            Assert.That(o.ScrollEnd - o.ScrollStart, Is.EqualTo(BloomPassOpening.ScrollSeconds + BloomPassOpening.ScrollMore).Within(1e-4f), "a little longer over two tiers");
            Assert.That((o.RowsReached(o.ScrollStart), o.RowsReached(o.ScrollEnd)), Is.EqualTo((0, 2)));
            Assert.That((o.ScrollShare(o.ScrollStart), o.ScrollShare(o.ScrollEnd)), Is.EqualTo((0f, 1f)));
            Assert.That(o.ClaimShown(2, o.CoinAt - 0.01f) || o.ClaimShown(1, o.CoinAt - 0.01f), Is.False, "the new Claims wait for the coin");
            Assert.That(o.ClaimShown(2, o.CoinAt), Is.True);
            Assert.That(o.Done(o.Total) && !o.Done(o.Total - 0.01f), Is.True);

            // Hearts within one tier: only the fill.
            var small = new BloomPassOpening(13, 15, 10, 20);
            Assert.That((small.Crossed, small.Fills.Count, small.Total), Is.EqualTo((0, 1, small.BarEnd)));
            Assert.That(small.Fills[0].End - small.Fills[0].Start, Is.EqualTo(BloomPassOpening.MinFillSeconds).Within(1e-4f), "never shorter than the least fill");
            Assert.That((small.Coin(0f).Scale, small.Coin(0f).Padlock, small.LineGrowth(0f), small.RowsReached(0f)), Is.EqualTo((1f, 1f, 1f, 1)));

            // Many tiers crossed: the bar shows the last three bursts only; the rows still move from the seen tier.
            var many = new BloomPassOpening(0, 86, 10, 20);
            Assert.That((many.BarFrom, many.FromReached, many.ToReached), Is.EqualTo((50, 0, 8)));
            Assert.That(many.Fills.Count(f => f.Burst), Is.EqualTo(BloomPassOpening.MaxBursts));
            Assert.That(many.Bar(0f).Node, Is.EqualTo(6));

            // The pass completed: the last tier bursts and stays full on its node.
            var last = new BloomPassOpening(195, 200, 10, 20);
            BloomPassBarPose all = last.Bar(last.BarEnd - 0.01f);
            Assert.That((all.Share, all.Node, all.NodeReached), Is.EqualTo((1f, 20, true)));
            Assert.That(last.Bar(last.Total + 1f).Hearts, Is.EqualTo(10));
            Assert.That((last.HadLine, last.HasLine, last.LineGrowth(last.Total), last.Coin(last.Total).Scale), Is.EqualTo((true, false, 0f, 0f)), "nothing left to lock: no new line");
        }

        [Test]
        public void TheOpening_TakesTheOldLineIn_ThePadlockSpringsOffOpen_TheRowsGoThroughTheBoundary_AndTheNewLineGrows()
        {
            var o = new BloomPassOpening(83, 94, 10, 20);
            Assert.That((o.FromReached, o.ToReached, o.HadLine, o.HasLine), Is.EqualTo((8, 9, true, true)));
            Assert.That(o.Total, Is.GreaterThan(3.5f).And.LessThan(5f), "about four seconds for one tier, as in the owner's recording");

            // One after another, nothing standing still between.
            float[] order = { o.BarEnd, o.LineInAt, o.LeapAt, o.TopAt, o.ScrollStart, o.CoinAt, o.StampedAt, o.LineStart, o.Total };
            Assert.That(order, Is.Ordered);
            Assert.That(o.Padlock(o.ScrollStart, 700f), Is.Not.Null, "the padlock still falls as the rows set out");
            Assert.That(o.CoinAt, Is.LessThan(o.ScrollEnd), "the coin comes as the rows arrive");

            // The old line goes into its coin, which turns over to its empty face as the padlock leaps.
            Assert.That(o.LineGrowth(o.LineInAt), Is.EqualTo(1f));
            Assert.That(o.LineGrowth(o.LineInAt + BloomPassOpening.LineInSeconds), Is.EqualTo(0f).Within(1e-4f));
            Assert.That((o.Coin(0f).Padlock, o.Coin(o.LeapAt + 0.01f).Padlock), Is.EqualTo((1f, 0f)));
            Assert.That(o.Coin(o.LeapAt).Turn, Is.LessThan(0.1f), "edge on as the padlock leaves it");
            Assert.That(o.Coin(o.TopAt).Scale, Is.GreaterThan(1f));
            Assert.That(o.Coin(o.ScrollStart + 0.05f).Scale, Is.EqualTo(0f));

            // Up shut, open at the top, down over the rows and gone.
            BloomPassLockPose first = o.Padlock(o.LeapAt, 700f)!.Value, top = o.Padlock(o.TopAt + 0.05f, 700f)!.Value, falling = o.Padlock(o.TopAt + 0.4f, 700f)!.Value;
            Assert.That((first.X, first.Y, first.Open), Is.EqualTo((0f, 0f, 0f)), "off the coin's middle, shut");
            Assert.That(first.Height, Is.EqualTo(BloomPassLook.DiscSize * BloomPassLook.LockOnDisc).Within(0.5f), "as large as it was on the coin");
            Assert.That(top.Y, Is.LessThan(-90f));
            Assert.That(top.Open, Is.GreaterThan(0.9f));
            Assert.That(falling.Y, Is.GreaterThan(100f));
            Assert.That(falling.X, Is.GreaterThan(top.X));
            Assert.That(falling.Turn, Is.GreaterThan(40f));
            Assert.That(o.Padlock(o.TopAt + 0.8f, 700f), Is.Null);
            Assert.That(o.Padlock(o.LeapAt - 0.01f, 700f), Is.Null);

            // The boundary keeps its place on the screen while the rows go up through it; the node it passes is reached then.
            var insets = new Insets(110f, 63f);
            BloomPassRegions Rows(float t)
            {
                BloomPassRegions still = BloomPassLook.Layout(1080f, 2340f, insets, 20, 8);
                float from = BloomPassLook.Focus(still, 8), to = BloomPassLook.Focus(still, 9);
                return BloomPassLook.Layout(1080f, 2340f, insets, 20, 8, Motion.Mix(from, to, o.ScrollShare(t)));
            }

            float line = BloomPassLook.EdgeY(Rows(0f).Free, o.Edge(0f));
            Assert.That(line, Is.EqualTo(Rows(0f).Line!.Value).Within(0.01f), "at rest it is the divider's place");
            for (float t = o.ScrollStart; t <= o.ScrollEnd; t += 1f / 60f)
            {
                BloomPassRegions r = Rows(t);
                Assert.That(BloomPassLook.EdgeY(r.Free, o.Edge(t)), Is.EqualTo(line).Within(0.5f), "at " + t);
                Assert.That(o.RowsReached(t), Is.EqualTo(r.Nodes[8].CenterY <= line + 0.01f ? 9 : 8), "at " + t);
            }

            Assert.That((o.Light(0f), o.Light(o.ScrollStart), o.Light(o.Total)), Is.EqualTo((0f, 1f, 0f)));

            // The new coin: empty, over, its padlock stamped on, the line out of it.
            Assert.That((o.Coin(o.CoinAt + 0.1f).Padlock, o.Coin(o.StampedAt + 0.01f).Padlock > 1.2f, o.LineGrowth(o.LineStart)), Is.EqualTo((0f, true, 0f)));
            BloomPassCoinPose rest = o.Coin(o.Total);
            Assert.That(rest.Scale, Is.EqualTo(1f).Within(0.01f));
            Assert.That(rest.Turn, Is.EqualTo(1f).Within(0.01f));
            Assert.That(rest.Padlock, Is.EqualTo(1f).Within(0.02f));
            Assert.That(o.LineGrowth(o.Total), Is.EqualTo(1f));
        }

        [TestCase(83, 94)]
        [TestCase(36, 57)]
        [TestCase(3, 11)]
        [TestCase(0, 200)]
        [TestCase(188, 200)]
        public void TheOpening_NeverJumps(int from, int to)
        {
            var o = new BloomPassOpening(from, to, 10, 20);
            const float step = 1f / 240f;
            (float Line, float Scroll, float Light, float Coin, float Turn, float Swell) before = At(-1f);
            BloomPassLockPose? lockBefore = null;
            for (float t = -1f; t < o.Total + 1f; t += step)
            {
                var now = At(t);
                foreach (float v in new[] { now.Line, now.Scroll, now.Light, now.Coin, now.Turn, now.Swell, o.Bar(t).Share, o.Coin(t).Padlock })
                {
                    Assert.That(float.IsFinite(v) && v >= 0f && v < 1.6f, Is.True, v + " at " + t);
                }

                Assert.That(Math.Abs(now.Line - before.Line), Is.LessThan(0.04f), "the line at " + t);
                Assert.That(now.Scroll - before.Scroll, Is.InRange(0f, 0.02f), "the rows only go up, at " + t);
                Assert.That(Math.Abs(now.Light - before.Light), Is.LessThan(0.03f), "the light at " + t);
                Assert.That(Math.Abs(now.Coin - before.Coin), Is.LessThan(0.09f), "the coin at " + t);
                Assert.That(Math.Abs(now.Turn - before.Turn) * Math.Max(now.Coin, before.Coin), Is.LessThan(0.09f), "its turn at " + t);
                Assert.That(Math.Abs(now.Swell - before.Swell), Is.LessThan(0.03f), "the node at " + t);
                BloomPassLockPose? padlock = o.Padlock(t, 900f);
                if (padlock is BloomPassLockPose p && lockBefore is BloomPassLockPose q)
                {
                    Assert.That(Math.Abs(p.X - q.X) + Math.Abs(p.Y - q.Y), Is.LessThan(16f), "the padlock at " + t);
                    Assert.That(Math.Abs(p.Turn - q.Turn), Is.LessThan(4f), "the padlock's turn at " + t);
                    Assert.That(p.Open, Is.InRange(0f, 1.25f));
                }

                (before, lockBefore) = (now, padlock);
            }

            (float Line, float Scroll, float Light, float Coin, float Turn, float Swell) At(float t) => (o.LineGrowth(t), o.ScrollShare(t), o.Light(t), o.Coin(t).Scale, o.Coin(t).Turn, o.NodeSwell(o.ToReached, t));
        }

        [Test]
        public void TheDividersPictures_LieInsideTheirSheet_AndAreRecorded()
        {
            Assert.That(OwnerPictures.SlotOf(BloomPassDividerSheet.BloompassDivider), Is.EqualTo("ui.bloompass.divider"));
            foreach (string record in new[] { Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"), Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md") })
            {
                Assert.That(File.ReadAllText(record), Does.Contain("bloompass-divider.png"), record);
            }

            SheetCell[] cells = { BloomPassDividerSheet.Coin, BloomPassDividerSheet.Body, BloomPassDividerSheet.Shackle };
            for (int i = 0; i < cells.Length; i++)
            {
                Box a = cells[i].Source;
                Assert.That(a.Left >= 0f && a.Top >= 0f && a.Right <= 640f && a.Bottom <= 188f, Is.True);
                for (int k = 0; k < i; k++)
                {
                    Assert.That(a.Overlaps(cells[k].Source), Is.False);
                }
            }

            // The shackle shut stands where the owner's whole padlock has it: over the body, its feet hidden behind it.
            Box body = BloomPassDividerSheet.Body.At(0f, 0f, 1f), bow = BloomPassDividerSheet.Shackle.At(BloomPassDividerSheet.HingeX, BloomPassDividerSheet.HingeY, 1f);
            Assert.That(bow.Top, Is.EqualTo(-0.5f).Within(0.02f));
            Assert.That(body.Bottom, Is.EqualTo(0.5f).Within(0.02f));
            Assert.That(bow.Bottom, Is.GreaterThan(body.Top).And.LessThan(body.CenterY));
            Assert.That(bow.CenterX, Is.EqualTo(body.CenterX).Within(0.02f));
        }

        [Test]
        public void TheDivider_SitsBetweenTheReachedAndTheRest_TheDiscOnTheTrack_TheLineAcrossTheWell()
        {
            var insets = new Insets(80f, 60f);
            BloomPassRegions r = BloomPassLook.Layout(1080f, 2340f, insets, 20, 8);
            float y = r.Line!.Value;
            (Box line, Box disc) = BloomPassLook.Divider(r, y, 1f);
            Assert.That(disc.CenterX, Is.EqualTo(r.Track.CenterX).Within(0.5f), "the disc on the track");
            Assert.That(disc.CenterY, Is.EqualTo(y).Within(0.01f));
            Assert.That(disc.Top, Is.GreaterThan(r.Nodes[7].CenterY).And.Not.GreaterThan(r.Free[8].Top), "between tier 8's node and tier 9");
            Assert.That(disc.Bottom, Is.LessThan(r.Nodes[8].CenterY));
            Assert.That(line.Left, Is.LessThan(r.Free[8].Left).And.GreaterThanOrEqualTo(r.Well.Left), "across the whole list");
            Assert.That(line.Right, Is.GreaterThan(r.Premium[8].Right).And.LessThanOrEqualTo(r.Well.Right));
            Assert.That(line.CenterY, Is.EqualTo(y).Within(0.01f));
            (Box none, _) = BloomPassLook.Divider(r, y, 0f);
            Assert.That(none.Width, Is.EqualTo(0f).Within(0.01f), "it grows out of the disc");
            Assert.That(none.CenterX, Is.EqualTo(disc.CenterX).Within(0.01f));
            (Box half, _) = BloomPassLook.Divider(r, y, 0.5f);
            Assert.That(half.Left, Is.GreaterThan(line.Left).And.LessThan(disc.CenterX));
            Assert.That(half.Right, Is.LessThan(line.Right).And.GreaterThan(disc.CenterX), "both ways at once");
            Assert.That(BloomPassLook.DimFrom(r, 8), Is.EqualTo(y), "the rows past it dimmed");
            Assert.That(BloomPassLook.DimFrom(r, 0), Is.EqualTo(r.View.Top), "all dimmed before the first tier");
            Assert.That(BloomPassLook.DimFrom(r, 20), Is.Null, "none once all are reached");
            Assert.That(BloomPassLook.LineAt(r.Free, 2), Is.GreaterThan(r.Free[1].Bottom).And.LessThan(r.Free[2].Top));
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
                (OwnerPictures.BloomPassFreeCard, OwnerPictures.BloomPassFreeCard + ".png"),
                (OwnerPictures.BloomPassPremiumCard, OwnerPictures.BloomPassPremiumCard + ".png"),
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
