using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Clock;
using Bloomlings.Client.Services.Economy;
using Bloomlings.Client.Services.Save;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>Rooftop Romance's rules (the owner's terrace of 2026-12-18; the plan's Bloom Makeover): hearts buy the steps in order, chapters close with chests, the progress is kept.</summary>
    public class RooftopRomanceGameTests
    {
        [Test]
        public void ThePlan_PricesEveryStep_AndClosesFourChapters_TheLastWithTheGrandChest()
        {
            Assert.That(RooftopPlan.LastStep, Is.EqualTo(19), "the owner's steps 0–19");
            int[] prices = Enumerable.Range(1, RooftopPlan.LastStep).Select(RooftopPlan.Price).ToArray();
            Assert.That(prices.All(c => c >= 1 && c <= 5), Is.True, "the prototype's 1 to 5 hearts");
            Assert.That(prices.Zip(prices.Skip(1), (a, b) => b >= a).All(x => x), Is.True, "never cheaper further on");
            Assert.That(RooftopPlan.Price(0) == 0 && RooftopPlan.Price(20) == 0, Is.True, "the empty terrace is free, nothing past the surprise");
            Assert.That(RooftopPlan.Total, Is.EqualTo(prices.Sum()));
            Assert.That(RooftopPlan.Chapters.Select(c => c.Last), Is.EqualTo(new[] { 5, 10, 15, 19 }));
            Assert.That(RooftopPlan.Left(0, 3) == 2 && RooftopPlan.Left(0, 7) == 0 && RooftopPlan.Left(3, 12) == 7, Is.True, "the pieces left to a chest");
            Assert.That(RooftopPlan.ChapterOf(1) == 0 && RooftopPlan.ChapterOf(5) == 0 && RooftopPlan.ChapterOf(6) == 1 && RooftopPlan.ChapterOf(19) == 3, Is.True);
            Assert.That(RooftopPlan.Closes(5) && RooftopPlan.Closes(19) && !RooftopPlan.Closes(6), Is.True);
        }

        [Test]
        public void TheBar_RunsAlongEachChaptersSteps_ToTheGrandChest()
        {
            Assert.That(RooftopPlan.Along(0), Is.EqualTo(0f));
            Assert.That(RooftopPlan.Along(3), Is.EqualTo(0.6f).Within(1e-5f), "three of the first chapter's five");
            Assert.That(RooftopPlan.Along(5), Is.EqualTo(1f), "the first chest reached");
            Assert.That(RooftopPlan.Along(12), Is.EqualTo(2.4f).Within(1e-5f));
            Assert.That(RooftopPlan.Along(17), Is.EqualTo(3.5f).Within(1e-5f), "two of the last chapter's four");
            Assert.That(RooftopPlan.Along(19), Is.EqualTo(4f));
            float last = -1f;
            for (int i = 0; i <= RooftopPlan.LastStep; i++)
            {
                Assert.That(RooftopPlan.Along(i), Is.GreaterThan(last), "always on");
                last = RooftopPlan.Along(i);
                Assert.That(RooftopPlan.ChaptersDone(i), Is.EqualTo((int)System.Math.Floor(RooftopPlan.Along(i) + 1e-4f)));
            }
        }

        [Test]
        public void HeartsBuyTheNextStep_InOrder_ToTheSurprise()
        {
            var game = new RooftopRomanceGame();
            Assert.That(game.Progress == 0 && game.Hearts == RooftopRomanceGame.StartHearts && game.Next == 1, Is.True, "the empty terrace");
            Assert.That(game.Buy(), Is.EqualTo(MakeoverBuy.Bought));
            Assert.That(game.Progress == 1 && game.Hearts == RooftopRomanceGame.StartHearts - RooftopPlan.Price(1), Is.True, "the lanterns for their price");
            game = new RooftopRomanceGame(6, 2);
            Assert.That(game.CanBuy, Is.False);
            Assert.That(game.Buy(), Is.EqualTo(MakeoverBuy.Short));
            Assert.That(game.Progress == 6 && game.Hearts == 2, Is.True, "nothing changes when short");
            game.AddHearts(10);
            game.AddHearts(-3);
            Assert.That(game.Hearts, Is.EqualTo(12), "only hearts given count");
            game = new RooftopRomanceGame(0, RooftopPlan.Total);
            for (int i = 1; i <= RooftopPlan.LastStep; i++)
            {
                Assert.That(game.Buy(), Is.EqualTo(MakeoverBuy.Bought), "step " + i);
            }

            Assert.That(game.Finished && game.Hearts == 0 && game.Cost == 0, Is.True, "every step bought with the plan's hearts");
            Assert.That(game.Buy(), Is.EqualTo(MakeoverBuy.Done));
            Assert.That(game.Restart(), Is.False, "never while the grand chest waits");
            Assert.That(game.Open() && game.ChooseAvatar(RooftopPlan.Avatars[0]) && game.Complete(), Is.True);
            Assert.That(game.Restart(), Is.True);
            Assert.That(game.Progress == 0 && game.Hearts == RooftopRomanceGame.StartHearts && game.Run == 2 && game.Finale == MakeoverFinale.None, Is.True,
                "the prototype's start over: the next run");
        }

        [Test]
        public void ThePlayer_PicksWhatToBuild_AmongThePiecesWhoseNeedsAreBuilt()
        {
            var game = new RooftopRomanceGame(0, 100);
            Assert.That(game.Available, Is.EqualTo(new[] { 1, 2, 5, 7, 14 }), "the lanterns, both rugs, the arch and the cake cart from the start (the owner's)");
            Assert.That(game.Buy(9), Is.EqualTo(MakeoverBuy.Locked), "the table stands on the big rug");
            Assert.That(game.Buy(19), Is.EqualTo(MakeoverBuy.Locked), "the surprise last");
            Assert.That(game.Hearts, Is.EqualTo(100));
            Assert.That(game.Buy(14), Is.EqualTo(MakeoverBuy.Bought), "the cart first, as the player likes");
            Assert.That(game.IsBuilt(14) && game.Progress == 1 && game.Hearts == 100 - RooftopPlan.Price(14), Is.True);
            Assert.That(game.Buy(14), Is.EqualTo(MakeoverBuy.Locked), "built once");
            Assert.That(game.Buy(7) == MakeoverBuy.Bought && game.Buy(9) == MakeoverBuy.Bought, Is.True, "the rug, then the table on it");
            Assert.That(game.Available.Contains(10) && !game.Available.Contains(11), Is.True, "the linen on the table, the desserts on the linen");
            for (int step = 1; step <= RooftopPlan.LastStep; step++)
            {
                foreach (int need in RooftopPlan.Requires(step))
                {
                    Assert.That(need, Is.LessThan(step), "the owner's order keeps every piece after what it needs (an old count reads back)");
                }
            }

            // Every order the needs allow ends on the surprise with the plan's hearts.
            var random = new System.Random(7);
            for (int run = 0; run < 50; run++)
            {
                var g = new RooftopRomanceGame(0, RooftopPlan.Total);
                while (!g.Finished)
                {
                    IReadOnlyList<int> open = g.Available;
                    Assert.That(open.Count, Is.GreaterThan(0), "never stuck");
                    int pick = open[random.Next(open.Count)];
                    Assert.That(g.Buy(pick), Is.EqualTo(MakeoverBuy.Bought));
                    Assert.That(pick != RooftopPlan.LastStep || g.Finished, Is.True, "the surprise only as the last piece");
                }

                Assert.That(g.Hearts == 0 && g.Finale == MakeoverFinale.Closed, Is.True, "all of it for the plan's hearts, the grand chest's right saved");
            }

            game = new RooftopRomanceGame(0, 1);
            Assert.That(game.CanBuy && game.CanAfford(1) && !game.CanAfford(5), Is.True, "one heart builds the lanterns, not the arch");
            Assert.That(game.Buy(5), Is.EqualTo(MakeoverBuy.Short));
        }

        [Test]
        public void ThePiecesBuilt_AreKept_AndAnOldCountReadsBackInTheOwnersOrder()
        {
            RooftopRomanceGame game = RooftopRomanceGame.FromBuilt(new[] { 5, 7, 9, 14, 10 }, 3);
            RooftopRomanceGame back = RooftopRomanceGame.Parse(game.Format());
            Assert.That(back.Built == game.Built && back.Progress == 5 && back.Hearts == 3, Is.True);
            Assert.That(RooftopRomanceGame.FromBuilt(new[] { 9, 10, 3 }).Progress, Is.EqualTo(0), "pieces without what they stand on are dropped");
            Assert.That(RooftopRomanceGame.Parse(new[] { "progress=4", "hearts=2" }).Built, Is.EqualTo(RooftopPlan.FirstPieces(4)), "a count written before the choice");
            Assert.That(RooftopRomanceGame.Parse(new[] { "progress=4", "built=7,14" }).Progress, Is.EqualTo(2), "the pieces win over the count");
        }

        [Test]
        public void TheProgress_IsKeptAsWholeNumbers_AndReadBack()
        {
            var game = new RooftopRomanceGame(7, 3);
            RooftopRomanceGame back = RooftopRomanceGame.Parse(game.Format());
            Assert.That(back.Progress == 7 && back.Hearts == 3, Is.True);
            Assert.That(RooftopRomanceGame.Parse(null).Progress, Is.EqualTo(0));
            RooftopRomanceGame broken = RooftopRomanceGame.Parse(new[] { "progress=x", "hearts", "junk=4", "progress=44" });
            Assert.That(broken.Progress == RooftopPlan.LastStep && broken.Hearts == RooftopRomanceGame.StartHearts, Is.True, "clamped to the surprise, bad lines skipped");
        }

        [Test]
        public void TheLastStep_SavesTheChestsRight_WithItsContents_InTheSameState()
        {
            Assert.That(RooftopPlan.Avatars.Count, Is.EqualTo(2), "one or the other (the owner's)");
            Assert.That(RooftopPlan.Avatars.All(id => Bloomlings.Client.Meta.Profile.AvatarCatalog.Get(id) != null), Is.True, "the profile's avatars");
            var game = new RooftopRomanceGame(18, 10);
            Assert.That(game.Finale == MakeoverFinale.None && game.Chest == null && !game.Open(), Is.True, "no chest before the end");
            Assert.That(game.Buy(), Is.EqualTo(MakeoverBuy.Bought));
            Assert.That(game.Finished && game.Finale == MakeoverFinale.Closed && game.Chest == RooftopPlan.Grand && game.Hearts == 10 - RooftopPlan.Price(19), Is.True,
                "one purchase: the spend, the last step and the closed chest with its contents");
            RooftopRomanceGame back = RooftopRomanceGame.Parse(game.Format());
            Assert.That(back.Progress == 19 && back.Hearts == game.Hearts && back.Finale == MakeoverFinale.Closed && back.Chest == RooftopPlan.Grand, Is.True,
                "a restart before the opening finds the closed chest");
            Assert.That(game.Complete() || game.ChooseAvatar(RooftopPlan.Avatars[0]), Is.False, "nothing to take while closed");
            Assert.That(game.Open() && game.Finale == MakeoverFinale.Opened && !game.Open(), Is.True, "opened once");
            Assert.That(game.ChoosesAvatar && !game.CanCollect && !game.Complete(), Is.True, "an avatar first");
            Assert.That(game.ChooseAvatar("avatar.bloom_default"), Is.False, "only one of the two");
            Assert.That(game.ChooseAvatar(RooftopPlan.Avatars[0]) && game.ChooseAvatar(RooftopPlan.Avatars[1]), Is.True, "another pick until Collect");
            back = RooftopRomanceGame.Parse(game.Format());
            Assert.That(back.Finale == MakeoverFinale.Opened && back.Avatar == RooftopPlan.Avatars[1] && back.Chest == RooftopPlan.Grand, Is.True,
                "a restart after the opening: the same rewards and pick");
            Assert.That(game.CanCollect && game.Complete() && game.Finale == MakeoverFinale.Completed, Is.True);
            Assert.That(game.Complete() || game.ChooseAvatar(RooftopPlan.Avatars[0]), Is.False, "completed once, the pick kept");
            Assert.That(RooftopRomanceGame.Parse(game.Format()).Finale, Is.EqualTo(MakeoverFinale.Completed));
            Assert.That(RooftopRomanceGame.Parse(new[] { "progress=19" }).Finale, Is.EqualTo(MakeoverFinale.Closed), "a done terrace never loses its chest");
            Assert.That(RooftopRomanceGame.Parse(new[] { "progress=7", "finale=opened", "avatar=" + RooftopPlan.Avatars[0] }).Finale, Is.EqualTo(MakeoverFinale.None));
            Assert.That(MakeoverChest.Parse(RooftopPlan.Grand.Format()) == RooftopPlan.Grand, Is.True, "the contents read back");
            Assert.That(RooftopPlan.Grand == new MakeoverChest(500, RooftopPlan.Grand.Boosters, new[] { RooftopPlan.Avatars[1], RooftopPlan.Avatars[0] }), Is.False, "the avatars in order");
            Assert.That(MakeoverChest.Parse("coins:x") == null && MakeoverChest.Parse("gems:3") == null && MakeoverChest.Parse("") == null, Is.True);
        }

        [Test]
        public void TheRewardKey_NamesThePlayer_TheEventsLaunch_AndTheReward()
        {
            string key = RooftopRomanceGame.RewardKey("p1");
            Assert.That(key.Contains("p1") && key.Contains(RooftopPlan.EventId) && key.StartsWith(RooftopPlan.GrandReward, StringComparison.Ordinal), Is.True);
            Assert.That(RooftopRomanceGame.RewardKey("p2"), Is.Not.EqualTo(key), "a player's own");
            var game = new RooftopRomanceGame(19, 0, finale: MakeoverFinale.Opened);
            Assert.That(game.CompleteCredited() && game.Finale == MakeoverFinale.Completed, Is.True, "found credited: completed whatever its pick");
            Assert.That(game.CompleteCredited(), Is.False);
            Assert.That(new RooftopRomanceGame(19, 0).CompleteCredited(), Is.True, "a closed chest found credited too");
            Assert.That(new RooftopRomanceGame(7, 0).CompleteCredited(), Is.False, "no chest before the end");
        }

        private sealed class FixedClock : IClock
        {
            public DateTime UtcNow => new DateTime(2027, 2, 14, 20, 0, 0, DateTimeKind.Utc);

            public DateTime UtcToday => UtcNow.Date;
        }

        [Test]
        public void Collect_CreditsOnce_UnderItsKey_AndARetryAfterAFailedWriteAddsNothing()
        {
            PlayerSave save = PlayerSave.CreateNew("0a1b2c3d4e5f60718293a4b5c6d7e8f9", new DateTime(2027, 2, 14, 0, 0, 0, DateTimeKind.Utc));
            int writes = 0;
            bool fail = false;
            Action persist = () =>
            {
                writes++;
                if (fail)
                {
                    throw new System.IO.IOException("disk full");
                }
            };
            var economy = new EconomyService(save, EconomyConfig.Bundled, persist);
            var rewards = new EventRewards(save, economy, new FixedClock(), persist);
            MakeoverChest chest = RooftopPlan.Grand;
            int coins = save.Wallet.Petals, extra = save.Boosters.Get(BoosterKind.ExtraSlot), burst = save.Boosters.Get(BoosterKind.BloomBurst);
            string key = RooftopRomanceGame.RewardKey(save.LocalPlayerId);
            writes = 0;
            Assert.That(rewards.Credit(key, RooftopPlan.GrandReward, chest.Coins, chest.Boosters, RooftopPlan.Avatars[1]), Is.EqualTo(EventCredit.Credited));
            Assert.That(writes, Is.EqualTo(1), "the entry and what it gives in one write");
            Assert.That(save.Wallet.Petals == coins + 500 && save.Boosters.Get(BoosterKind.ExtraSlot) == extra + 2 && save.Boosters.Get(BoosterKind.BloomBurst) == burst + 2, Is.True);
            Assert.That(save.Cosmetics.Owned.Contains(RooftopPlan.Avatars[1]) && save.Cosmetics.Equipped["profile.avatar"] == RooftopPlan.Avatars[1], Is.True, "the avatar owned and shown");
            Assert.That(rewards.Credited(key) && save.Purchases.Ledger.Count(e => e.TransactionId == key) == 1, Is.True);
            Assert.That(rewards.Credit(key, RooftopPlan.GrandReward, chest.Coins, chest.Boosters, RooftopPlan.Avatars[1]), Is.EqualTo(EventCredit.Already), "a second tap");
            Assert.That(save.Wallet.Petals, Is.EqualTo(coins + 500), "credited once");

            // A write that fails: the reward is held once in memory; a retry with the same key writes it again, adding nothing.
            string next = RooftopPlan.GrandReward + ":another-launch:" + save.LocalPlayerId;
            fail = true;
            Assert.Throws<System.IO.IOException>(() => rewards.Credit(next, RooftopPlan.GrandReward, 100, null, null));
            fail = false;
            writes = 0;
            Assert.That(rewards.Credit(next, RooftopPlan.GrandReward, 100, null, null), Is.EqualTo(EventCredit.Already));
            Assert.That(writes == 1 && save.Wallet.Petals == coins + 600, Is.True, "the retry wrote the one credit");

            // What the disk holds after the credit reads back with its entry: a restart finds it and pays nothing again.
            PlayerSave reread = SaveSerializer.Read(SaveSerializer.Write(save));
            Assert.That(reread.Purchases.Contains(key) && reread.Wallet.Petals == save.Wallet.Petals, Is.True);
        }

        [Test]
        public void AWin_GivesHearts_TheSeventhToken()
        {
            Assert.That(MiniGameTokens.Prototype[6], Is.EqualTo(MiniGameToken.Heart));
            Assert.That(MiniGameTokens.Prototype.Count(token => token == MiniGameToken.Heart), Is.EqualTo(1));
        }
    }
}
