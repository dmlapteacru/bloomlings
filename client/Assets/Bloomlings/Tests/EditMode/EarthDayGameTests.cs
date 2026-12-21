using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Earth Day's plan (<see cref="EarthDayPlan"/>: the owner's park of 2026-12-20 as a makeover): its steps, prices, what each
    /// stands on, its chapters and chests, its cleanup of twelve items, its shovels; and the event's marks (<see cref="MakeoverGame.Flags"/>,
    /// the sketch shown once) saved only when set, kept by a start over.
    /// </summary>
    public class EarthDayGameTests
    {
        [Test]
        public void ThePlan_IsTheOwnersNineteenSteps_WithItsShovelsAndCleanup()
        {
            MakeoverPlan plan = EarthDayPlan.Plan;
            Assert.That(plan.LastStep, Is.EqualTo(EarthDayScene.LastStep).And.EqualTo(19));
            Assert.That(plan.CurrencyKey, Is.EqualTo("shovels"));
            Assert.That(plan.StartCurrency, Is.EqualTo(EarthDayPlan.StartShovels));
            Assert.That(plan.TestCurrency, Is.EqualTo(EarthDayPlan.TestShovels));
            Assert.That(plan.CleanupStep, Is.EqualTo(1));
            Assert.That(plan.CleanupItems, Is.EqualTo(EarthDayScene.Cleanup), "the scene's twelve items in the owner's order");
            Assert.That(Enumerable.Range(1, plan.LastStep).All(step => plan.Price(step) >= 1 && plan.Price(step) <= 5), Is.True, "1 to 5 shovels a step");
            Assert.That(plan.Total, Is.EqualTo(Enumerable.Range(1, plan.LastStep).Sum(plan.Price)));
            Assert.That(plan.Chapters.Select(c => c.Last), Is.EqualTo(new[] { 5, 10, 15, 19 }));
            Assert.That(plan.Grand, Is.EqualTo(EarthDayPlan.Grand));
            Assert.That(plan.Grand.Avatars, Is.Empty, "no avatars to pick");
            Assert.That(EarthDayPlan.ChestNames.Count, Is.EqualTo(plan.Chapters.Count), "a chest picture for each chapter");
            Assert.That(plan.GrandReward, Is.EqualTo("event.earth_day_2027.grand"));
        }

        [Test]
        public void EveryStep_StandsOnWhatComesFirst()
        {
            MakeoverPlan plan = EarthDayPlan.Plan;
            var expected = new Dictionary<int, int[]>
            {
                { 1, new int[0] }, { 2, new[] { 1 } }, { 3, new[] { 1 } }, { 4, new[] { 1 } },
                { 14, new[] { 4 } }, { 15, new[] { 4 } }, { 16, new[] { 10, 12 } }, { 17, new[] { 16 } }, { 18, new[] { 15 } },
                { 19, Enumerable.Range(1, 18).ToArray() },
            };
            for (int step = 5; step <= 13; step++)
            {
                expected[step] = new[] { 3 };
            }

            for (int step = 1; step <= plan.LastStep; step++)
            {
                Assert.That(plan.Requires(step), Is.EquivalentTo(expected[step]), "step " + step);
            }

            var game = new MakeoverGame(plan, 0, 1000);
            Assert.That(game.Available, Is.EqualTo(new[] { 1 }), "the litter first");
            game = new MakeoverGame(plan, 1, 1000);
            Assert.That(game.Available, Is.EqualTo(new[] { 2, 3, 4 }), "the fence, the lawn and the water on the clean park");
            Assert.That(game.Buy(5), Is.EqualTo(MakeoverBuy.Locked), "the bench on the lawn");
            game = new MakeoverGame(plan, 4, 1000);
            Assert.That(game.Available, Is.EqualTo(new[] { 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 }), "everything on the lawn and by the water");
            Assert.That(game.Buy(19), Is.EqualTo(MakeoverBuy.Locked), "the lotus last");

            // In every order of building, every piece reached.
            var random = new Random(7);
            for (int trial = 0; trial < 200; trial++)
            {
                game = new MakeoverGame(plan, EarthDayPlan.CleanupStep, 1000);
                while (!game.Finished)
                {
                    IReadOnlyList<int> available = game.Available;
                    Assert.That(available.Count, Is.InRange(1, 12));
                    Assert.That(game.Buy(available[random.Next(available.Count)]), Is.EqualTo(MakeoverBuy.Bought));
                }

                Assert.That(game.Progress, Is.EqualTo(plan.LastStep));
            }
        }

        [Test]
        public void TheCleanup_PaysOnce_AndItsLastItemBuildsStepOne()
        {
            var game = new MakeoverGame(EarthDayPlan.Plan);
            int start = game.Currency;
            Assert.That(game.Clear("clean_four"), Is.EqualTo(MakeoverClear.Cleared));
            Assert.That(game.Currency, Is.EqualTo(start - EarthDayPlan.Plan.Price(1)));
            foreach (string id in EarthDayPlan.CleanupItems.Where(id => id != "clean_four" && id != "clean_twelve"))
            {
                Assert.That(game.Clear(id), Is.EqualTo(MakeoverClear.Cleared));
            }

            Assert.That(game.Currency, Is.EqualTo(start - EarthDayPlan.Plan.Price(1)), "the others free");
            Assert.That(game.Clear("clean_twelve"), Is.EqualTo(MakeoverClear.Built));
            Assert.That(game.IsBuilt(1) && game.Progress == 1, Is.True);
        }

        [Test]
        public void TheSketchMark_IsWrittenOnlyOnceSet_ReadBack_AndKeptByAStartOver()
        {
            var game = new MakeoverGame(EarthDayPlan.Plan);
            Assert.That(game.Format().Any(l => l.StartsWith("flags=", StringComparison.Ordinal)), Is.False, "no line while no mark");
            Assert.That(game.HasFlag(EarthDayPlan.SketchSeen), Is.False);
            Assert.That(game.SetFlag(EarthDayPlan.SketchSeen), Is.True);
            Assert.That(game.SetFlag(EarthDayPlan.SketchSeen), Is.False, "once");
            Assert.That(game.SetFlag("Bad Name"), Is.False, "names of lower-case letters, digits and _ only");
            Assert.That(game.SetFlag("flags=x"), Is.False);
            Assert.That(game.Format(), Does.Contain("flags=" + EarthDayPlan.SketchSeen));

            MakeoverGame back = MakeoverGame.Parse(EarthDayPlan.Plan, game.Format());
            Assert.That(back.HasFlag(EarthDayPlan.SketchSeen), Is.True);
            Assert.That(back.Format(), Is.EqualTo(game.Format()));

            var done = new MakeoverGame(EarthDayPlan.Plan, EarthDayPlan.LastStep, 3, 1, MakeoverFinale.Completed);
            done.KeepFlags(back);
            Assert.That(done.Restart(), Is.True);
            Assert.That(done.HasFlag(EarthDayPlan.SketchSeen), Is.True, "a start over keeps it");
            Assert.That(done.Run, Is.EqualTo(2));
        }

        [Test]
        public void RooftopRomancesLines_HaveNoMarks()
        {
            var game = new MakeoverGame(RooftopPlan.Plan, 7, 4);
            Assert.That(game.Flags, Is.Empty);
            Assert.That(game.Format().Any(l => l.StartsWith("flags=", StringComparison.Ordinal)), Is.False);
            Assert.That(MakeoverGame.Parse(RooftopPlan.Plan, new[] { "progress=2", "built=1,2", "hearts=3", "run=1", "flags=one,two" }).Flags,
                Is.EqualTo(new[] { "one", "two" }), "read back sorted");
        }
    }
}
