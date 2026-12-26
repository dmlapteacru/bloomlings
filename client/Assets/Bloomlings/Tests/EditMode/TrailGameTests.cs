using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// A trail event's rules (<see cref="TrailGame"/>; Heart Week's of 2026-12-15 first): the levels cut into the stops, the bar's count, the
    /// window, the wins in order and what the page has shown of them, the grand stop that waits, the start over, and the state written and
    /// read back.
    /// </summary>
    public class TrailGameTests
    {
        private const int HeartLevels = 51, EggLevels = 52;

        private static TrailGame Heart(int wins = 0) => Walked(new TrailGame(TrailPlans.HeartWeek, HeartLevels, "me"), wins);

        private static TrailGame Egg(int wins = 0) => Walked(new TrailGame(TrailPlans.EggTrail, EggLevels, "me"), wins);

        private static TrailGame Walked(TrailGame game, int wins)
        {
            for (int i = 0; i < wins; i++)
            {
                Assert.That(game.AddWin(), Is.True);
            }

            return game;
        }

        private static TrailGame Again(TrailGame game) => TrailGame.Parse(game.Plan, game.Cut.Levels, game.Format())!;

        [Test]
        public void TheTrail_CutsTheLevelsIntoTheStops_AtEvenShares()
        {
            var trail = new TrailCut(HeartLevels, 10);
            Assert.That(Enumerable.Range(0, 10).Select(trail.Bound), Is.EqualTo(new[] { 5, 10, 15, 20, 26, 31, 36, 41, 46, 51 }));
            Assert.That(trail.Reached(0), Is.EqualTo(0));
            Assert.That(trail.Reached(4), Is.EqualTo(0));
            Assert.That(trail.Reached(5), Is.EqualTo(1));
            Assert.That(trail.Reached(50), Is.EqualTo(9));
            Assert.That(trail.Reached(51), Is.EqualTo(10));
            Assert.That(trail.Next(51), Is.EqualTo(9), "the last stop once every stop is reached");
            Assert.That(Enumerable.Range(0, 10).Select(new TrailCut(EggLevels, 10).Bound), Is.EqualTo(new[] { 5, 10, 16, 21, 26, 31, 36, 42, 47, 52 }), "Easter's levels");

            var even = new TrailCut(10, 10);
            Assert.That(Enumerable.Range(0, 10).Select(even.Bound), Is.EqualTo(Enumerable.Range(1, 10)), "one level a stop");
            Assert.Throws<ArgumentException>(() => new TrailCut(9, 10), "fewer levels than stops");
            Assert.Throws<ArgumentException>(() => new TrailCut(9, 0), "no stop");
        }

        [Test]
        public void TheBar_CountsTheWinsTowardTheNextStop_AndTheTrackMovesWithThem()
        {
            var trail = new TrailCut(HeartLevels, 10);
            Assert.That(trail.Toward(0), Is.EqualTo((0, 5)));
            Assert.That(trail.Toward(4), Is.EqualTo((4, 5)));
            Assert.That(trail.Toward(5), Is.EqualTo((0, 5)), "the second stop's five");
            Assert.That(trail.Toward(23), Is.EqualTo((3, 6)), "20 to 26");
            Assert.That(trail.Toward(51), Is.EqualTo((5, 5)), "the last stop's, full, once every stop is reached");
            Assert.That(trail.Progress(0), Is.EqualTo(0f));
            Assert.That(trail.Progress(23), Is.EqualTo(4.5f).Within(1e-5f));
            Assert.That(trail.Progress(51), Is.EqualTo(10f));
            Assert.That(trail.NextLevel(0), Is.EqualTo(1));
            Assert.That(trail.NextLevel(23), Is.EqualTo(24));
            Assert.That(trail.NextLevel(51), Is.EqualTo(51), "the last once all are won");
            Assert.That(trail.Done(50), Is.False);
            Assert.That(trail.Done(51), Is.True);
        }

        [Test]
        public void TheWindow_EndsInItsDays_ElseTheTimerCountsToTheNextMonday()
        {
            TrailWindow egg = TrailPlans.EggTrail.Window;
            Assert.That(egg.EndsAt(new DateTime(2027, 3, 19)), Is.EqualTo(new DateTime(2027, 4, 6)), "from the first day");
            Assert.That(egg.EndsAt(new DateTime(2027, 4, 5, 23, 59, 0)), Is.EqualTo(new DateTime(2027, 4, 6)), "to the end of 5 April");
            Assert.That(egg.EndsAt(new DateTime(2027, 4, 6)).DayOfWeek, Is.EqualTo(DayOfWeek.Monday));
            Assert.That(egg.EndsAt(new DateTime(2026, 12, 20, 22, 0, 0)), Is.EqualTo(new DateTime(2026, 12, 28)), "Sunday night: at least a day away");
            Assert.That(EarthDayLook.EndsAt(new DateTime(2027, 4, 20)), Is.EqualTo(new DateTime(2027, 4, 24)), "Earth Day's through the same window");
            Assert.Throws<ArgumentException>(() => new TrailWindow(new DateTime(2027, 4, 6), new DateTime(2027, 4, 6)));
        }

        [Test]
        public void ThePlans_HoldPrizesOnEveryStop_AndNameTheirRewardsOnce()
        {
            foreach (TrailPlan plan in new[] { TrailPlans.HeartWeek, TrailPlans.EggTrail })
            {
                Assert.That(plan.Chests.All(c => c.Coins > 0), Is.True, plan.EventId);
                Assert.That(plan.Chests.Take(plan.GrandStop).All(c => c.Avatars.Count == 0 && c.Frame == null && c.Coins < plan.Grand.Coins), Is.True, plan.EventId);
                Assert.That(Enumerable.Range(0, plan.Stops).Select(plan.RewardId).Distinct().Count(), Is.EqualTo(plan.Stops), plan.EventId);
            }

            Assert.That(TrailPlans.HeartWeek.RewardId(2), Is.EqualTo("event.heart_week_2027.stop3"), "the third stop, counted from one");
            Assert.That(TrailPlans.HeartWeek.RewardKey(2, "me"), Is.EqualTo("event.heart_week_2027.stop3:me"));
            Assert.That(TrailPlans.EggTrail.GrandReward, Is.EqualTo("event.egg_trail_2027.grand"), "as a makeover's, so the event memories find it");
            Assert.That(TrailPlans.HeartWeek.GrandWaits, Is.False);
            Assert.That(TrailPlans.HeartWeek.Grand.Avatars, Is.Empty);
            Assert.That(TrailPlans.EggTrail.GrandWaits, Is.True);
            Assert.That(TrailPlans.EggTrail.Grand.Avatars, Is.EqualTo(TrailPlans.EggAvatars));
            Assert.That(TrailPlans.EggTrail.Grand.Frame, Is.EqualTo("frame.egg_trail"));
            Assert.That(TrailPlans.EggTrail.Grand with { Avatars = Array.Empty<string>(), Frame = null }, Is.EqualTo(TrailPlans.HeartWeek.Grand), "the same table for now");
            Assert.Throws<ArgumentException>(() => new TrailPlan("a:b", TrailPlans.HeartWeek.Chests, false, TrailPlans.HeartWeek.Window));
        }

        [Test]
        public void OnlyTheNextLevel_Counts_AndOnlyOnce()
        {
            TrailGame game = Heart();
            Assert.That(game.Won(2), Is.False, "a later level");
            Assert.That(game.Won(1), Is.True);
            Assert.That(game.Won(1), Is.False, "won again");
            Assert.That(game.Wins, Is.EqualTo(1));
            Assert.That(game.Unseen, Is.True, "the page has not shown it");
            game.MarkSeen();
            Assert.That(game.Unseen, Is.False);

            TrailGame done = Heart(HeartLevels);
            Assert.That(done.Won(HeartLevels + 1), Is.False);
            Assert.That(done.AddWin(), Is.False);
            Assert.That(done.Finale, Is.EqualTo(MakeoverFinale.None), "Heart Week's grand chest does not wait");
            Assert.That(done.Chest, Is.Null);
        }

        [Test]
        public void TheLastWin_GivesTheRightToAGrandStopThatWaits_OpenedPickedAndCollectedOnce()
        {
            TrailGame game = Egg(EggLevels - 1);
            Assert.That(game.Finale, Is.EqualTo(MakeoverFinale.None));
            Assert.That(game.Open(), Is.False, "not reached");
            game.AddWin();
            Assert.That(game.Finale, Is.EqualTo(MakeoverFinale.Closed));
            Assert.That(game.GrandWaiting, Is.True);
            Assert.That(game.Chest, Is.EqualTo(TrailPlans.EggTrail.Grand));
            Assert.That(game.ChooseAvatar(TrailPlans.EggAvatars[0]), Is.False, "closed");
            Assert.That(game.Restart(), Is.False, "its right would be lost");
            Assert.That(game.Open(), Is.True);
            Assert.That(game.Open(), Is.False);
            Assert.That(game.CanCollect, Is.False, "an avatar first");
            Assert.That(game.ChooseAvatar("avatar.someone"), Is.False);
            Assert.That(game.ChooseAvatar(TrailPlans.EggAvatars[0]) && game.ChooseAvatar(TrailPlans.EggAvatars[1]), Is.True, "another until Collect");
            Assert.That(game.Restart(), Is.False);
            Assert.That(game.Complete(), Is.True);
            Assert.That(game.Complete(), Is.False);
            Assert.That(game.Avatar, Is.EqualTo(TrailPlans.EggAvatars[1]));
            Assert.That(game.GrandWaiting, Is.False);
        }

        [Test]
        public void AnOpenedGrandStop_HasItsLastWinShown_SoARestartFindsItOpenAtOnce()
        {
            TrailGame game = Egg(EggLevels - 1);
            game.MarkSeen();
            game.AddWin();
            Assert.That(game.Unseen, Is.True, "it comes forward while the last win still shows");
            game.Open();
            TrailGame read = Again(game);
            Assert.That((read.Finale, read.Unseen), Is.EqualTo((MakeoverFinale.Opened, false)));
            TrailGame odd = TrailGame.Parse(TrailPlans.EggTrail, EggLevels, new[] { "player=me", "wins=52", "seen=51", "finale=opened" })!;
            Assert.That(odd.Unseen, Is.False, "whatever the lines say");
        }

        [Test]
        public void AStartOver_BeginsTheNextRun_AndKeepsTheRewardKeys()
        {
            TrailGame game = Heart(7);
            string key = game.Plan.RewardKey(0, game.Player);
            Assert.That(game.Restart(), Is.True);
            Assert.That((game.Wins, game.Seen, game.Run), Is.EqualTo((0, 0, 2)));
            Assert.That(game.Plan.RewardKey(0, game.Player), Is.EqualTo(key), "a launch pays a stop once, whatever the run");
            Assert.That(Again(game).Run, Is.EqualTo(2));
        }

        [Test]
        public void AnotherPlayersState_IsNeverTakenOver()
        {
            TrailGame game = Heart(12);
            Assert.That(game.For("me"), Is.SameAs(game));
            TrailGame fresh = game.For("someone new");
            Assert.That((fresh.Player, fresh.Wins, fresh.Run), Is.EqualTo(("someone new", 0, 1)));
        }

        [Test]
        public void TheState_IsWrittenAndReadBack_AsItWas()
        {
            Assert.That(Heart().Format(), Is.EqualTo(new[] { "player=me", "run=1", "wins=0" }));
            TrailGame game = Heart(22);
            game.MarkSeen();
            Assert.That(game.Format(), Is.EqualTo(new[] { "player=me", "run=1", "wins=22" }), "nothing waits to be shown");
            game.AddWin();
            Assert.That(game.Format(), Is.EqualTo(new[] { "player=me", "run=1", "wins=23", "seen=22" }));

            TrailGame egg = Egg(EggLevels);
            egg.MarkSeen();
            Assert.That(egg.Format(), Is.EqualTo(new[]
            {
                "player=me", "run=1", "wins=52", "finale=closed",
                "chest=coins:500;extra_slot:2;shuffle:2;return:2;bloom_burst:2;avatars:avatar.bloom_golden_egg_motion|avatar.twig_egg_detective_motion;frame:frame.egg_trail",
            }));
            egg.Open();
            egg.ChooseAvatar(TrailPlans.EggAvatars[1]);
            TrailGame open = Again(egg);
            Assert.That((open.Finale, open.Avatar, open.CanCollect), Is.EqualTo((MakeoverFinale.Opened, TrailPlans.EggAvatars[1], true)), "a restart finds it open with the pick");
            Assert.That(open.Chest, Is.EqualTo(TrailPlans.EggTrail.Grand));
            open.Complete();
            Assert.That(Again(open).Finale, Is.EqualTo(MakeoverFinale.Completed));
            foreach (TrailGame state in new[] { game, egg, open })
            {
                Assert.That(Again(state).Format(), Is.EqualTo(state.Format()));
            }
        }

        [Test]
        public void WhatTheLinesDoNotSay_IsNeverMadeUp_AndTheGrandStopIsNeverLost()
        {
            TrailGame? Read(TrailPlan plan, int levels, params string[] lines) => TrailGame.Parse(plan, levels, lines);
            Assert.That(TrailGame.Parse(TrailPlans.HeartWeek, HeartLevels, null), Is.Null);
            Assert.That(Read(TrailPlans.HeartWeek, HeartLevels), Is.Null, "nothing written: the backup is read");
            Assert.That(Read(TrailPlans.HeartWeek, HeartLevels, "player=me", "run=1"), Is.Null, "cut short");
            Assert.That(Read(TrailPlans.HeartWeek, HeartLevels, "player=me", "wins=-3"), Is.Null);
            Assert.That(Read(TrailPlans.HeartWeek, HeartLevels, "wins=five"), Is.Null);

            TrailGame odd = Read(TrailPlans.HeartWeek, HeartLevels, "player=me", "wins=9", "seen=40", "run=0", "finale=closed", "hello", "colour=blue")!;
            Assert.That((odd.Wins, odd.Seen, odd.Run, odd.Finale), Is.EqualTo((9, 9, 1, MakeoverFinale.None)), "seen no further than won; no grand chest before the end");
            Assert.That(Read(TrailPlans.HeartWeek, HeartLevels, "wins=900")!.Wins, Is.EqualTo(HeartLevels));
            Assert.That(Read(TrailPlans.HeartWeek, HeartLevels, "wins=9")!.Player, Is.Empty, "nobody's: no player takes it over");

            TrailGame lost = Read(TrailPlans.EggTrail, EggLevels, "player=me", "wins=52")!;
            Assert.That((lost.Finale, lost.Chest), Is.EqualTo((MakeoverFinale.Closed, TrailPlans.EggTrail.Grand)), "every level won: the golden egg waits though its line is lost");
            TrailGame earlier = Read(TrailPlans.EggTrail, EggLevels, "wins=51", "finale=opened", "chest=coins:1")!;
            Assert.That((earlier.Finale, earlier.Chest), Is.EqualTo((MakeoverFinale.None, (MakeoverChest?)null)));
            TrailGame kept = Read(TrailPlans.EggTrail, EggLevels, "wins=52", "finale=opened", "chest=coins:9;avatars:avatar.a", "avatar=avatar.b")!;
            Assert.That((kept.Chest!.Coins, kept.Avatar), Is.EqualTo((9, (string?)null)), "what was promised is kept, a pick it does not hold is not");
        }

        [Test]
        public void AnOpenGrandStop_FoundCredited_IsCompleted_AClosedOneIsOpenedAgain()
        {
            TrailGame game = Egg(EggLevels);
            Assert.That(game.CompleteCredited(), Is.False, "a new run's golden egg shows again, and pays nothing again");
            game.Open();
            Assert.That(game.CompleteCredited(), Is.True);
            Assert.That(game.Finale, Is.EqualTo(MakeoverFinale.Completed));
        }

        [Test]
        public void AChestsFrame_IsWrittenOnlyWhereThereIsOne()
        {
            var plain = new MakeoverChest(500, new BoosterGrant(2, 2, 2, 2), new[] { "avatar.a" });
            Assert.That(plain.Format(), Does.Not.Contain("frame"), "Rooftop Romance's and Earth Day's files stay as they were");
            Assert.That(MakeoverChest.Parse(plain.Format()), Is.EqualTo(plain));
            MakeoverChest framed = plain with { Frame = "frame.egg_trail" };
            Assert.That(framed, Is.Not.EqualTo(plain));
            Assert.That(framed.Format(), Does.EndWith(";frame:frame.egg_trail"));
            Assert.That(MakeoverChest.Parse(framed.Format()), Is.EqualTo(framed));
        }
    }
}
