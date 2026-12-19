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
    /// <summary>Treasure Trail's rules (the owner's pack "V5 Light" of 2026-12-19; his brief §1, §2, §6 and the acceptance of §9).</summary>
    public class TreasureTrailGameTests
    {
        private static readonly DateTime Now = new DateTime(2026, 12, 19, 12, 0, 0, DateTimeKind.Utc);

        /// <summary>A run moved to <paramref name="step"/> (the chests before it claimed, the forks before it on <paramref name="branch"/>), waiting for a Roll with ten dice.</summary>
        private static TreasureTrailGame At(int step, string branch = "R")
        {
            var game = new TreasureTrailGame("test-run", 7UL, null, Now.AddHours(72).Ticks);
            if (step == 0)
            {
                game.AddDice(7);
                return game;
            }

            TreasureExpedition route = game.Expedition;
            var lines = game.Format().ToList();
            string Set(string key, string value) => lines[lines.FindIndex(l => l.StartsWith(key + "=", StringComparison.Ordinal))] = key + "=" + value;
            Set("position", step.ToString());
            Set("dice", "10");
            Set("phase", route.ForkAfter(step) != null ? "Choice" : "Idle");
            Set("branches", string.Join(",", route.Forks.Select(f => f.After < step ? branch : "-")));
            Set("chests", string.Join(",", route.Stages.Select(s => s.End < step ? "1" : "0")));
            return TreasureTrailGame.Parse(lines)!;
        }

        /// <summary>Hops until the roll stops (or a chest or a choice waits), returning what each hop did.</summary>
        private static List<TreasureHop> HopAll(TreasureTrailGame game)
        {
            var hops = new List<TreasureHop>();
            while (game.Phase == TreasurePhase.Moving)
            {
                hops.Add(game.Hop());
            }

            return hops;
        }

        [Test]
        public void TheRoute_SumsTheRegionsSteps_ChestsAtTheirEnds_AndForksMergeAfterTwoCells()
        {
            var route = new TreasureExpedition();
            Assert.That(route.Total, Is.EqualTo(TreasureTrailConfig.Regions.Sum(r => r.Steps)));
            Assert.That(route.Stages.Select(s => s.End), Is.EqualTo(new[] { 20, 40, 60 }), "the sums of the steps");
            Assert.That(route.Forks.Select(f => f.After), Is.EqualTo(new[] { 8, 24, 36, 49 }));
            Assert.That(route.Forks.All(f => f.Merge == f.After + 3), Is.True, "two parallel cells, then the merge");
            Assert.That(route.CellPrize(9, TreasureBranch.Left).Coins, Is.EqualTo(20), "left: coins");
            Assert.That(route.CellPrize(9, TreasureBranch.Right).Return, Is.EqualTo(1), "right: boosters");
            Assert.That(route.CellPrize(20, TreasureBranch.None).IsEmpty && route.CellPrize(9, TreasureBranch.None).IsEmpty, Is.True, "a chest's step and a fork's cell off its branches give nothing");
        }

        [Test]
        public void EveryRoll_IsOneToFour_EquallyLikely_AndTheSameForTheSameSeed()
        {
            var counts = new int[5];
            for (int i = 0; i < 40000; i++)
            {
                int v = TreasureTrailGame.Value(12345UL, i);
                Assert.That(v, Is.InRange(1, 4));
                counts[v]++;
            }

            for (int v = 1; v <= 4; v++)
            {
                Assert.That(counts[v], Is.InRange(9400, 10600), "about a quarter each: " + v);
            }

            Assert.That(TreasureTrailGame.Value(99UL, 3), Is.EqualTo(TreasureTrailGame.Value(99UL, 3)));
            for (int face = 1; face <= 4; face++)
            {
                TreasureTrailGame game = At(2);
                game.ForceNext = face;
                Assert.That(game.RollDie(Now) && game.Roll == face && game.Remaining == face, Is.True);
                HopAll(game);
                Assert.That(game.Position, Is.EqualTo(2 + face), "one cell a hop");
            }
        }

        [Test]
        public void ARoll_SpendsADie_AndIsSavedBeforeTheFirstHop()
        {
            TreasureTrailGame game = At(0);
            int dice = game.Dice;
            game.ForceNext = 3;
            Assert.That(game.RollDie(Now), Is.True);
            Assert.That(game.Dice == dice - 1 && game.Rolls == 1 && game.Phase == TreasurePhase.Moving && game.Position == 0, Is.True);
            TreasureTrailGame back = TreasureTrailGame.Parse(game.Format())!;
            Assert.That(back.Roll == 3 && back.Remaining == 3 && back.Phase == TreasurePhase.Moving && back.Dice == dice - 1, Is.True, "the die and the roll written together");
            Assert.That(game.RollDie(Now), Is.False, "no second roll while one runs");
        }

        [Test]
        public void ACell_PaysOnlyWhereTwigStops()
        {
            TreasureTrailGame game = At(0);
            game.ForceNext = 3;
            game.RollDie(Now);
            Assert.That(HopAll(game), Is.EqualTo(new[] { TreasureHop.Moved, TreasureHop.Moved, TreasureHop.Landed }));
            Assert.That(game.Earned.Count, Is.EqualTo(1), "cells 1 and 2 passed, not paid");
            Assert.That(game.Earned[0].Step == 3 && game.Earned[0].Prize.Coins == 10, Is.True);
            game.ForceNext = 1;
            int dice = game.Dice;
            game.RollDie(Now);
            HopAll(game);
            Assert.That(game.Dice, Is.EqualTo(dice - 1 + 1), "cell 4's die into the stock at once");
        }

        [Test]
        public void Roll18Plus4_StopsAtTheChest_ThenAfterItsClaimGoesOnTo22WithNoNewDie()
        {
            TreasureTrailGame game = At(18);
            game.ForceNext = 4;
            game.RollDie(Now);
            int dice = game.Dice;
            Assert.That(HopAll(game), Is.EqualTo(new[] { TreasureHop.Moved, TreasureHop.Chest }));
            Assert.That(game.Position == 20 && game.Phase == TreasurePhase.Chest && game.Remaining == 2, Is.True, "stopped at the chest");
            Assert.That(game.Hop(), Is.EqualTo(TreasureHop.Refused), "nothing until its Claim");
            TreasureEarned? chest = game.Claim();
            Assert.That(chest?.Source == TreasureSource.Chest && chest.Value.Prize.Equals(TreasureTrailConfig.SmallChest), Is.True);
            Assert.That(game.Phase, Is.EqualTo(TreasurePhase.Moving));
            HopAll(game);
            Assert.That(game.Position == 22 && game.Dice == dice && game.Phase == TreasurePhase.Idle, Is.True, "on to 22 with no new die");
            Assert.That(game.Earned.Select(e => e.Id), Is.EqualTo(new[] { "chest/20/-", "cell/22/-" }), "19 and 21 passed");
        }

        [Test]
        public void Roll19Plus1_GivesOnlyTheChest_AndWaitsThere()
        {
            TreasureTrailGame game = At(19);
            game.ForceNext = 1;
            game.RollDie(Now);
            Assert.That(HopAll(game), Is.EqualTo(new[] { TreasureHop.Chest }));
            game.Claim();
            Assert.That(game.Position == 20 && game.Phase == TreasurePhase.Idle && game.Earned.Count == 1, Is.True, "only the chest");
            Assert.That(game.Stage, Is.EqualTo(0));
            Assert.That(game.Expedition.ShownStage(20, true), Is.EqualTo(1), "the next region shows, its own count at 0 / 20");
        }

        [Test]
        public void Roll39Plus4_ClaimsTheMediumChest_AndGoesOnTo43()
        {
            TreasureTrailGame game = At(39);
            game.ForceNext = 4;
            game.RollDie(Now);
            HopAll(game);
            Assert.That(game.Position == 40 && game.Remaining == 3 && game.Phase == TreasurePhase.Chest, Is.True);
            Assert.That(game.Claim()!.Value.Prize, Is.EqualTo(TreasureTrailConfig.MediumChest));
            HopAll(game);
            Assert.That(game.Position, Is.EqualTo(43));
            Assert.That(game.Earned.Select(e => e.Id), Is.EqualTo(new[] { "chest/40/-", "cell/43/-" }));
        }

        [Test]
        public void Roll59Plus4_EndsAtTheGrandChest_TheRestLost_AndTakesNoMoreDice()
        {
            TreasureTrailGame game = At(59);
            game.ForceNext = 4;
            game.RollDie(Now);
            HopAll(game);
            Assert.That(game.Position == 60 && game.Phase == TreasurePhase.Chest && game.Remaining == 3, Is.True);
            Assert.That(game.Claim()!.Value.Prize, Is.EqualTo(TreasureTrailConfig.GrandChest));
            Assert.That(game.Finished && game.Remaining == 0 && game.Position == 60, Is.True, "the rest lost, the expedition over");
            int dice = game.Dice;
            game.AddDice(3);
            Assert.That(game.Dice == dice && !game.RollDie(Now) && game.Claim() == null, Is.True, "nothing more");
        }

        [Test]
        public void Roll7Plus4_ForcesTheChoiceAt8_AndMergesAt11()
        {
            TreasureTrailGame game = At(7);
            game.ForceNext = 4;
            game.RollDie(Now);
            Assert.That(game.Hop(), Is.EqualTo(TreasureHop.Moved));
            Assert.That(game.Position == 8 && game.Phase == TreasurePhase.Choice && game.Remaining == 3, Is.True, "the choice before the next hop");
            Assert.That(game.Hop(), Is.EqualTo(TreasureHop.Refused));
            Assert.That(game.Choose(TreasureBranch.None), Is.False);
            Assert.That(game.Choose(TreasureBranch.Right), Is.True);
            HopAll(game);
            Assert.That(game.Position == 11 && game.BranchOf(0) == TreasureBranch.Right && game.Phase == TreasurePhase.Idle, Is.True, "merged at 11");
            Assert.That(game.Earned.Select(e => e.Id), Is.EqualTo(new[] { "cell/11/-" }), "8, 9R and 10R passed");
            Assert.That(game.Choose(TreasureBranch.Left), Is.False, "the other branch closed for the run");
        }

        [Test]
        public void BothBranches_PayTheirOwnCell_AndARollEndingOnTheForkPaysItThenAsks()
        {
            foreach ((TreasureBranch branch, string id, TreasurePrize prize) in new[]
            {
                (TreasureBranch.Left, "fork/10/L", TreasurePrize.Of(20, 0, 0, 0, 0, 0)),
                (TreasureBranch.Right, "fork/10/R", TreasurePrize.Of(10, 0, 0, 0, 0, 0)),
            })
            {
                TreasureTrailGame game = At(7);
                game.ForceNext = 3;
                game.RollDie(Now);
                HopAll(game);
                game.Choose(branch);
                HopAll(game);
                Assert.That(game.Position, Is.EqualTo(10));
                Assert.That(game.Earned.Single().Id, Is.EqualTo(id));
                Assert.That(game.Earned.Single().Prize, Is.EqualTo(prize));
                Assert.That(game.BranchAt(10), Is.EqualTo(branch));
            }

            TreasureTrailGame onFork = At(4);
            onFork.ForceNext = 4;
            onFork.RollDie(Now);
            Assert.That(HopAll(onFork).Last(), Is.EqualTo(TreasureHop.Landed));
            Assert.That(onFork.Position == 8 && onFork.Phase == TreasurePhase.Choice, Is.True, "landed on the fork: its choice shown before going on");
            Assert.That(onFork.Earned.Single().Id, Is.EqualTo("cell/8/-"), "the fork's own cell pays");
            Assert.That(onFork.RollDie(Now), Is.False, "no roll before the choice");
            onFork.Choose(TreasureBranch.Left);
            Assert.That(onFork.Phase, Is.EqualTo(TreasurePhase.Idle));
        }

        [Test]
        public void AWholeExpedition_GivesEveryPrizeOnce_WithinTheBudget()
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var game = new TreasureTrailGame("run-" + seed, (ulong)seed, null, Now.AddHours(72).Ticks);
                game.AddDice(100);
                int guard = 0;
                while (!game.Finished && guard++ < 500)
                {
                    switch (game.Phase)
                    {
                        case TreasurePhase.Idle:
                            Assert.That(game.RollDie(Now), Is.True);
                            break;
                        case TreasurePhase.Choice:
                            game.Choose(seed % 2 == 0 ? TreasureBranch.Left : TreasureBranch.Right);
                            break;
                        case TreasurePhase.Chest:
                            game.Claim();
                            break;
                        default:
                            game.Hop();
                            break;
                    }
                }

                Assert.That(game.Finished, Is.True);
                Assert.That(game.Earned.Select(e => e.Id).Distinct().Count(), Is.EqualTo(game.Earned.Count), "no prize twice");
                Assert.That(game.Earned.Count(e => e.Source == TreasureSource.Chest), Is.EqualTo(3));
                TreasurePrize sum = default;
                foreach (TreasureEarned e in game.Earned)
                {
                    sum += e.Prize;
                }

                Assert.That(sum.Within(game.Expedition.MaxRewards()), Is.True);
                Assert.That(game.Earned.Where(e => e.Source == TreasureSource.Fork).All(e => e.Branch == (seed % 2 == 0 ? TreasureBranch.Left : TreasureBranch.Right)), Is.True, "only the chosen branch");
            }

            Assert.That(new TreasureExpedition().MaxRewards().Within(TreasureTrailConfig.Limits), Is.True, "every path within the config's limits");
        }

        [Test]
        public void At32_TheFirstChestIsOpen_TheMarkerSixtyPercentFromTheFirstIsland()
        {
            TreasureTrailGame game = At(32);
            Assert.That(game.ChestsClaimed, Is.EqualTo(new[] { true, false, false }));
            Assert.That(game.Stage, Is.EqualTo(1));
            Assert.That(game.Expedition.Stages[1].Start, Is.EqualTo(20));
        }

        [Test]
        public void NoDice_NoRoll_AndAWinsDiceAddUp()
        {
            TreasureTrailGame game = At(5);
            game.AddDice(-100);
            Assert.That(game.Dice == 0 && !game.CanRoll(Now) && !game.RollDie(Now), Is.True);
            game.AddDice(TreasureTrailGame.TestDice);
            Assert.That(game.Dice, Is.EqualTo(10));
            Assert.That(MiniGameTokens.Prototype, Does.Contain(MiniGameToken.Die));
            Assert.That(game.CanRoll(Now.AddHours(80)), Is.False, "no new roll after the window");
        }

        [Test]
        public void TheState_IsRestoredMidRollAndAtAFork_AndGoesOnTheSame()
        {
            TreasureTrailGame game = At(6);
            game.ForceNext = 4;
            game.RollDie(Now);
            game.Hop();
            TreasureTrailGame mid = TreasureTrailGame.Parse(game.Format())!;
            Assert.That(mid.Position == 7 && mid.Remaining == 3 && mid.Phase == TreasurePhase.Moving, Is.True, "mid-roll");
            game.Hop();
            mid.Hop();
            Assert.That(mid.Phase == TreasurePhase.Choice && game.Phase == TreasurePhase.Choice, Is.True);
            TreasureTrailGame fork = TreasureTrailGame.Parse(mid.Format())!;
            Assert.That(fork.Phase == TreasurePhase.Choice && fork.PendingFork?.After == 8 && fork.Remaining == 2, Is.True, "the choice restored");
            fork.Choose(TreasureBranch.Left);
            game.Choose(TreasureBranch.Left);
            HopAll(fork);
            HopAll(game);
            Assert.That(fork.Format(), Is.EqualTo(game.Format()), "the same run after a restart");
            Assert.That(TreasureTrailGame.Parse(new[] { "nothing" }), Is.Null);
            Assert.That(TreasureTrailGame.Parse(new[] { "run=x", "seed=1", "order=0,1,2", "ends=0", "position=99", "dice=1", "rolls=0", "roll=0", "remaining=0", "phase=Idle", "branches=-,-,-,-", "chests=0,0,0", "earned=" }), Is.Null, "a step off the route");
        }

        private sealed class FixedClock : IClock
        {
            public DateTime UtcNow => Now;

            public DateTime UtcToday => Now.Date;
        }

        [Test]
        public void AChest_IsCreditedOnceUnderItsKey()
        {
            PlayerSave save = PlayerSave.CreateNew("0a1b2c3d4e5f60718293a4b5c6d7e8f9", Now);
            var economy = new EconomyService(save, EconomyConfig.Bundled, () => { });
            var rewards = new EventRewards(save, economy, new FixedClock(), () => { });
            TreasureTrailGame game = At(19);
            game.ForceNext = 1;
            game.RollDie(Now);
            HopAll(game);
            TreasureEarned chest = game.Claim()!.Value;
            string key = TreasureTrailGame.RewardKey(save.LocalPlayerId, game.RunId, chest);
            Assert.That(key, Is.EqualTo("treasure/" + save.LocalPlayerId + "/test-run/chest/20/-"), "player / run / source / step / branch");
            int coins = save.Wallet.Petals, back = save.Boosters.Get(BoosterKind.Return);
            Assert.That(rewards.Credit(key, TreasureTrailGame.RewardId(chest), chest.Prize.Coins, chest.Prize.Boosters, null), Is.EqualTo(EventCredit.Credited));
            Assert.That(rewards.Credit(key, TreasureTrailGame.RewardId(chest), chest.Prize.Coins, chest.Prize.Boosters, null), Is.EqualTo(EventCredit.Already));
            Assert.That(save.Wallet.Petals == coins + 50 && save.Boosters.Get(BoosterKind.Return) == back + 1, Is.True, "50 coins and a Return, once");
            TreasureTrailGame again = TreasureTrailGame.Parse(game.Format())!;
            Assert.That(again.Claim(), Is.Null, "a restart finds the chest claimed");
        }

        [Test]
        public void EverySixOrder_KeepsSmallMediumGrandByPosition()
        {
            Assert.That(TreasureExpedition.Orders.Count, Is.EqualTo(6));
            Assert.That(TreasureExpedition.Orders.Select(o => string.Join("", o)).Distinct().Count(), Is.EqualTo(6));
            foreach (int[] order in TreasureExpedition.Orders)
            {
                var route = new TreasureExpedition(order);
                Assert.That(route.Stages.Select(s => s.Tier), Is.EqualTo(new[] { TreasureChestTier.Small, TreasureChestTier.Medium, TreasureChestTier.Grand }));
                Assert.That(route.Stages.Select(s => s.Region.Id), Is.EqualTo(order.Select(i => TreasureTrailConfig.Regions[i].Id)), "the map and the board share the order");
                Assert.That(route.ChestPrize(2), Is.EqualTo(TreasureTrailConfig.GrandChest), "the grand prize always last");
                Assert.That(route.Total, Is.EqualTo(60));
                var game = new TreasureTrailGame("o", 1UL, order);
                Assert.That(TreasureTrailGame.Parse(game.Format())!.Expedition.Order, Is.EqualTo(order));
            }

            Assert.Throws<ArgumentException>(() => new TreasureExpedition(new[] { 0, 0, 1 }));
        }
    }
}
