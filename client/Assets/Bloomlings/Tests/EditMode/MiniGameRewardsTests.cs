using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The mini-games' rewards are data (the owner's word of 2026-12-23: the kinds, the amounts, how many rewards a stage gives and how many
    /// stages there are can be changed freely): a stage's list has one source (<see cref="SlingshotStage"/>), and the bar, the stages
    /// popup, a passage's sign and the last chest follow it whatever it says.
    /// </summary>
    public class MiniGameRewardsTests
    {
        private static SlingshotStage Coins(int amount) => SlingshotStage.Of(SlingshotRewardKind.Coins, amount);

        private static SlingshotStage Booster(string id, int amount = 1) => SlingshotStage.Of(SlingshotRewardKind.Booster, amount, id);

        private static SlingshotStage Rush(int minutes) => SlingshotStage.Of(SlingshotRewardKind.CoinRush, minutes);

        private static SlingshotStage Chest(int coins) => SlingshotStage.Of(SlingshotRewardKind.Chest, coins);

        private static (SlingshotRewardKind, int, string?)[] Read(IEnumerable<SlingshotStage> rewards) => rewards.Select(r => (r.Reward, r.Amount, r.Booster)).ToArray();

        /// <summary>Data of <paramref name="stages"/> stages giving <paramref name="each"/> rewards of every kind in turn, a chest's too, the last one a chest or not.</summary>
        private static SlingshotStage[] Data(int stages, int each, bool chestLast)
        {
            SlingshotStage[] kinds = { Coins(75), Booster("shuffle", 2), Rush(30), Booster("bloom_burst"), Coins(1200), Booster("return", 3) };
            return Enumerable.Range(0, stages).Select(i =>
            {
                SlingshotStage[] list = Enumerable.Range(0, each).Select(k => kinds[(i + k) % kinds.Length]).ToArray();
                bool chest = i == stages - 1 ? chestLast : i % 3 == 2;
                return chest ? Chest(0).And(list) : list[0].And(list.Skip(1).ToArray());
            }).ToArray();
        }

        [Test]
        public void AStage_GivesItsFirstReward_ThenTheMore()
        {
            SlingshotStage one = Coins(50), three = one.And(Booster("shuffle"), Rush(60));
            Assert.That(Read(one.All), Is.EqualTo(new[] { (SlingshotRewardKind.Coins, 50, (string?)null) }));
            Assert.That(one.Contents, Is.EqualTo(one.All));
            Assert.That((three.Reward, three.Amount), Is.EqualTo((SlingshotRewardKind.Coins, 50)), "the first is what a bar shows");
            Assert.That(Read(three.All), Is.EqualTo(new[] { (SlingshotRewardKind.Coins, 50, (string?)null), (SlingshotRewardKind.Booster, 1, "shuffle"), (SlingshotRewardKind.CoinRush, 60, null) }));
            Assert.That(Read(three.Contents), Is.EqualTo(Read(three.All)));
            Assert.That(three.All, Is.SameAs(three.All), "the same list every time: a page may ask every frame");
            Assert.That(Read(three.And(Coins(5)).All), Is.EqualTo(Read(three.All.Append(Coins(5)))), "added to what was added");
            Assert.That(one.All.Count, Is.EqualTo(1), "the stage it was made from is as it was");

            var shelves = new SlingshotStage(new[] { "g" }, new[] { "c" }, SlingshotRewardKind.Coins, 50);
            Assert.That((shelves.And(Rush(5)).Upper, shelves.And(Rush(5)).Lower), Is.EqualTo((shelves.Upper, shelves.Lower)), "its shelves stay");
        }

        [Test]
        public void AChest_IsOneReward_UntilItIsOpened()
        {
            SlingshotStage chest = Chest(300).And(Booster("shuffle"), Booster("extra_slot"));
            Assert.That(Read(chest.All), Is.EqualTo(new[] { (SlingshotRewardKind.Chest, 300, (string?)null) }), "on a bar and on a sign the chest alone");
            Assert.That(Read(chest.Contents), Is.EqualTo(new[] { (SlingshotRewardKind.Coins, 300, (string?)null), (SlingshotRewardKind.Booster, 1, "shuffle"), (SlingshotRewardKind.Booster, 1, "extra_slot") }));
            Assert.That(Read(Chest(0).And(Rush(20)).Contents), Is.EqualTo(new[] { (SlingshotRewardKind.CoinRush, 20, (string?)null) }), "a chest without coins");
            SlingshotStage beside = Coins(10).And(chest);
            Assert.That(beside.All.Select(r => r.Reward), Is.EqualTo(new[] { SlingshotRewardKind.Coins, SlingshotRewardKind.Chest }), "a chest beside another reward is a chest");
            Assert.That(Read(beside.Contents), Is.EqualTo(Read(new[] { Coins(10) }.Concat(chest.Contents))), "and what it holds once opened");
        }

        [Test]
        public void AStage_GivesAtMostFive()
        {
            SlingshotStage[] four = { Coins(1), Coins(2), Coins(3), Coins(4) };
            Assert.That(Coins(50).And(four).All.Count, Is.EqualTo(SlingshotStage.Most));
            Assert.That(Chest(50).And(four).Contents.Count, Is.EqualTo(SlingshotStage.Most));
            Assert.Throws<ArgumentException>(() => Coins(50).And(four).And(Coins(5)));
            Assert.Throws<ArgumentException>(() => Chest(50).And(four).And(Coins(5)));
            Assert.That((ChestOpening.MaxRewards, RewardRow.Most), Is.EqualTo((SlingshotStage.Most, SlingshotStage.Most)), "and every place that shows them has room for as many");
        }

        [Test]
        public void EveryScreen_FollowsTheData([Values(4, 6, 8)] int stages, [Values(1, 2, 3, 4, 5)] int each, [Values] bool chestLast)
        {
            SlingshotStage[] data = Data(stages, each, chestLast);
            var bar = new SlingshotPhysicsCheckpoints(data);
            Assert.That(bar.Count, Is.EqualTo(stages), "a checkpoint a stage");
            for (int i = 0; i < stages; i++)
            {
                SlingshotStage reward = bar.All[i].Reward;
                Assert.That((bar.All[i].Stage, bar.All[i].Final), Is.EqualTo((i, i == stages - 1)));
                Assert.That(Read(reward.Contents), Is.EqualTo(Read(data[i].Contents)), "stage " + (i + 1) + ": what the popup and an opened chest show");
                Assert.That(reward.Contents.Count, Is.EqualTo(each), "stage " + (i + 1));
                Assert.That(reward.Contents.All(r => r.Reward != SlingshotRewardKind.Chest), Is.True, "nothing left shut in it");
                if (i < stages - 1)
                {
                    Assert.That(reward, Is.SameAs(data[i]), "stage " + (i + 1) + ": the bar's first reward and a sign's list are the data's");
                }
            }

            Assert.That(bar.Timed, Is.EqualTo(data.Any(stage => stage.Contents.Any(r => r.Reward == SlingshotRewardKind.CoinRush))), "whether the page needs the stopwatch");

            // The bar on the way: the stages won before, then all of them, the chest's check left to its show.
            var end = new ChestEnd(ChestPlan.Garden);
            for (int stage = 0; stage < stages; stage++)
            {
                ProgressBarState on = end.OnBar(new ProgressBarState { Track = bar.Track, Progress = stage + 0.5f, Offset = bar.First(stage) }, 1f);
                Assert.That(on.Reached, Is.EqualTo(stage));
                Assert.That(bar.Opacity(stage, bar.First(stage)), Is.EqualTo(1f).Within(1e-3f), "the stage on shows its reward");
            }

            // The last chest gives its stage's list, whatever kind of reward the data end with, each in its place under the sign.
            Assert.That(bar.Chest.Chest && bar.Chest.Final, Is.True, "the bar ends in a chest");
            IReadOnlyList<SlingshotStage> given = ChestEnd.Rewards(bar.Chest.Reward);
            Assert.That(Read(given), Is.EqualTo(Read(data[stages - 1].Contents)));
            Assert.That(ChestEnd.Rewards(bar.Chest.Reward), Is.SameAs(given), "no new list a frame");
            ChestOpeningLayout show = Show();
            for (int i = 0; i < given.Count; i++)
            {
                (float x, float y, float size) = show.Slot(i, given.Count);
                float half = ChestOpening.IconSize * size * show.V / 2f;
                Assert.That(Box.FromCenter(x, y, 2f * half, 2f * half).Within(show.Screen), Is.True, given.Count + " rewards: " + (i + 1));
            }
        }

        [Test]
        public void APopupsCard_HasRoomForEveryNumber()
        {
            var card = new Box(100f, 100f, 660f, 340f);
            for (int count = 1; count <= SlingshotStage.Most; count++)
            {
                IReadOnlyList<(Box Icon, Box Count)> slots = BloomRewardsLook.Settle(card, BloomRewardsLook.Row(card, count).Slots, Enumerable.Repeat((0f, 1f), count).ToArray());
                Assert.That(slots.Count, Is.EqualTo(count));
                for (int i = 0; i < count; i++)
                {
                    Assert.That(slots[i].Icon.Within(card) && slots[i].Count.CenterY < card.Bottom, Is.True, count + " rewards: " + (i + 1) + " on the card");
                    Assert.That(slots.Take(i).All(o => o.Icon.Right <= slots[i].Icon.Left + 0.5f || o.Icon.Bottom <= slots[i].Icon.Top + 0.5f), Is.True, count + " rewards: apart");
                }
            }
        }

        [Test]
        public void ThePagesOwnBars_TakeAnyNumberOfChests([Values(1, 2, 3, 4, 6, 8)] int stages)
        {
            var butterfly = Enumerable.Range(0, stages).Select(m => ButterflyCatchLook.CheckpointShare(m, stages)).ToArray();
            float[] pond = FlowerPopLook.CheckpointShares(Enumerable.Repeat(true, stages).ToArray());
            foreach ((float[] at, float width, float size) in new[] { (butterfly, 694f, 98f * ButterflyCatchLook.ChestScale(stages)), (pond.Select(FlowerPopLook.ChestPlace).ToArray(), 656f, 92f * FlowerPopLook.ChestScale(stages)) })
            {
                for (int i = 1; i < stages; i++)
                {
                    Assert.That((at[i] - at[i - 1]) * width, Is.GreaterThan(size * 0.98f), stages + " chests: " + i + " and " + (i + 1) + " apart");
                }

                Assert.That(at[0] > 0f && at[stages - 1] < 1f, Is.True);
            }

            for (int m = 0; m < stages; m++)
            {
                Assert.That(ButterflyCatchLook.Progress(m, 1, 1, stages), Is.EqualTo(m == stages - 1 ? 1f : butterfly[m]).Within(1e-4f), "the fill comes to each");
            }

            Assert.That(FlowerPopLook.CheckpointShares(new[] { false, true, false, true, false, true }), Is.EqualTo(FlowerPopLook.CheckpointShares(6)), "his places for his three");
        }

        [Test]
        public void FlowerPopsChests_CreditWhatTheirListHolds()
        {
            var chest = new FlowerPopReward(Chest(80).And(Booster("shuffle", 2), Booster("return"), Rush(30)));
            Assert.That((chest.Coins, chest.Boosters.ExtraSlot, chest.Boosters.Shuffle, chest.Boosters.Return, chest.Boosters.BloomBurst), Is.EqualTo((80, 0, 2, 1, 0)));
            Assert.That(chest.Given.Contents.Count, Is.EqualTo(4), "the Coin Rush shown too");
            Assert.That(Enumerable.Range(0, 7).Select(s => FlowerPopPlanData.Reward(s)?.Coins ?? 0), Is.EqualTo(new[] { 0, 50, 0, 100, 0, 250, 0 }));
            FlowerPopReward royal = FlowerPopPlanData.Reward(5)!;
            Assert.That((royal.Royal, royal.Boosters.ExtraSlot, royal.Boosters.Shuffle, royal.Boosters.Return, royal.Boosters.BloomBurst), Is.EqualTo((true, 1, 1, 1, 1)));
        }

        /// <summary>The games' data today: every game's last chest holds 300 coins, Shuffle and Extra Slot (the "+ boosters" its popup had always promised), and every stage a list a screen can show.</summary>
        [Test]
        public void EveryGamesLastChest_HoldsWhatWasPromised()
        {
            foreach ((string game, IReadOnlyList<SlingshotStage> stages) in new (string, IReadOnlyList<SlingshotStage>)[]
            {
                ("Sprig's Garden", GardenStages.Rewards(GardenStages.All)), ("Slingshot+", PhysicsItems.Stages.Select(s => s.Reward).ToArray()), ("Bloom's Nectar", NectarRecipes.Rewards(NectarRecipes.All)),
                ("Droplet Drop", DropletBoard.Rewards), ("Ladybug Match", LadybugStages.Rewards(LadybugStages.All)), ("Butterfly Catch", ButterflyMeadows.Rewards(ButterflyMeadows.All)), ("Twig's Slingshot", SlingshotGame.Stages),
            })
            {
                SlingshotStage last = stages[stages.Count - 1];
                Assert.That(last.Reward, Is.EqualTo(SlingshotRewardKind.Chest), game);
                Assert.That(Read(last.Contents), Is.EqualTo(new[] { (SlingshotRewardKind.Coins, 300, (string?)null), (SlingshotRewardKind.Booster, 1, "shuffle"), (SlingshotRewardKind.Booster, 1, "extra_slot") }), game);
                Assert.That(stages.All(s => s.Contents.Count is >= 1 and <= SlingshotStage.Most && s.Contents.All(r => r.Amount > 0 && (r.Reward != SlingshotRewardKind.Booster || OwnerPictures.Boosters.Contains(r.Booster)))), Is.True, game);
            }
        }

        private static ChestOpeningLayout Show()
        {
            var screen = new Box(0f, 0f, 1080f, 2340f);
            var safe = new Box(0f, 110f, 1080f, 2277f);
            var timer = new Box(440f, 520f, 640f, 570f);
            return ChestOpening.Layout(screen, safe, new Box(900f, 400f, 1040f, 540f), ChestOpening.SignPlace(timer, 1f), 1f);
        }
    }
}
