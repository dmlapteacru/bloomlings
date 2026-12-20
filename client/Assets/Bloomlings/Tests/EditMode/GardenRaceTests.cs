using System;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Definitions;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>Garden Race (the owner's GardenRace_Unity_Assets.zip of 2026-12-20): its snails and streak, the others' play, the order, the saved state, the page's layout and its pictures.</summary>
    public class GardenRaceTests
    {
        private static readonly DateTime Start = new DateTime(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc);

        private static GardenRaceGame NewRace() => new GardenRaceGame("garden-race.1", 12345UL, Start.Ticks);

        [Test]
        public void AWin_GivesItsSnails_TimesTheStreaksMultiplier_TakenBeforeTheStreakGrows()
        {
            GardenRaceGame g = NewRace();
            Assert.That(GardenRacePlan.Multipliers, Is.EqualTo(new[] { 1, 2, 5, 10 }));
            Assert.That(g.Win(DifficultyClass.Normal, Start.AddMinutes(1)), Is.EqualTo(1), "×1 after no win");
            Assert.That(g.Win(DifficultyClass.Hard, Start.AddMinutes(2)), Is.EqualTo(4), "Hard 2 × 2");
            Assert.That(g.Win(DifficultyClass.SuperHard, Start.AddMinutes(3)), Is.EqualTo(15), "Super Hard 3 × 5");
            Assert.That(g.Win(DifficultyClass.Normal, Start.AddMinutes(4)), Is.EqualTo(10), "×10 after three");
            Assert.That(g.Win(DifficultyClass.Normal, Start.AddMinutes(5)), Is.EqualTo(10), "×10 stays");
            Assert.That((g.Score, g.Streak), Is.EqualTo((40, 5)));
            Assert.That(g.ReachedSeconds, Is.EqualTo(300d).Within(1e-6));
            Assert.That(g.Lose(), Is.True);
            Assert.That((g.Score, g.Streak, g.Multiplier), Is.EqualTo((40, 0, 1)), "a lost level keeps the snails, ends the streak");
            Assert.That(g.Lose(), Is.False, "no streak to end");
            Assert.That(g.Win(DifficultyClass.Hard, Start.AddHours(2)), Is.EqualTo(0), "nothing once the two hours are over");
            Assert.That(g.Score, Is.EqualTo(40));
        }

        [Test]
        public void TheOthers_PlayTheSameFromTheSeed_OnlyGrowing_AndStopAtTheEnd()
        {
            for (int id = 1; id <= 4; id++)
            {
                int last = 0;
                for (int minute = 0; minute <= 130; minute += 5)
                {
                    (int score, double reached) = GardenRacePlan.Bot(12345UL, id, minute * 60d);
                    Assert.That(score, Is.GreaterThanOrEqualTo(last), "racer " + id + " never loses snails");
                    Assert.That(reached, Is.LessThanOrEqualTo(minute * 60d));
                    Assert.That(GardenRacePlan.Bot(12345UL, id, minute * 60d), Is.EqualTo((score, reached)), "the same every time");
                    last = score;
                }

                Assert.That(GardenRacePlan.Bot(12345UL, id, 7200d), Is.EqualTo(GardenRacePlan.Bot(12345UL, id, 99999d)), "nothing after the end");
                Assert.That(last, Is.GreaterThan(0), "racer " + id + " scores in two hours");
            }

            Assert.That(GardenRacePlan.Bot(1UL, 1, 3600d), Is.Not.EqualTo(GardenRacePlan.Bot(2UL, 1, 3600d)), "another race plays otherwise");
        }

        [Test]
        public void TheOrder_IsTheMostSnails_ThenWhoReachedItFirst_ThenTheId()
        {
            GardenRaceGame g = NewRace();
            GardenStanding[] start = g.Standings(Start);
            Assert.That(start.Select(s => s.Racer.Id), Is.EqualTo(new[] { 0, 1, 2, 3, 4 }), "all at 0: by id");
            Assert.That(start.Select(s => s.Place), Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));
            DateTime mid = Start.AddMinutes(40);
            GardenStanding[] rows = g.Standings(mid);
            for (int i = 1; i < rows.Length; i++)
            {
                Assert.That(rows[i - 1].Score > rows[i].Score || (rows[i - 1].Score == rows[i].Score && rows[i - 1].ReachedSeconds <= rows[i].ReachedSeconds), Is.True, "row " + i);
            }

            g.Set(rows[0].Score, 0, 39 * 60d);
            int leaderId = rows[0].Racer.Id;
            GardenStanding[] tied = g.Standings(mid);
            Assert.That(tied[0].Racer.Id == 0 || (leaderId != 0 && tied[0].ReachedSeconds <= 39 * 60d), Is.True, "the earlier of a tie first");
            g.Set(100000, 0, 0);
            Assert.That(g.Place(mid), Is.EqualTo(1));
        }

        [Test]
        public void TheRiders_AreTheFourHeroes_ThePlayersTheAvatars_AndThePlayerRidesTheMiddleLane()
        {
            foreach (string hero in GardenRacePlan.Heroes)
            {
                for (ulong seed = 1; seed <= 20; seed++)
                {
                    string[] riders = GardenRacePlan.Riders(seed, hero);
                    Assert.That(riders.Length, Is.EqualTo(5));
                    Assert.That(riders[0], Is.EqualTo(hero), "the player's the avatar's hero");
                    Assert.That(riders.All(r => GardenRacePlan.Heroes.Contains(r)), Is.True, "only the four heroes");
                    Assert.That(GardenRacePlan.Heroes.All(h => riders.Contains(h)), Is.True, "every hero rides");
                    Assert.That(riders.Skip(1).Count(r => r == hero), Is.EqualTo(0), "no other racer rides the player's hero");
                    Assert.That(GardenRacePlan.Riders(seed, hero), Is.EqualTo(riders), "the same for the race");
                    int[] lanes = GardenRacePlan.Lanes(seed);
                    Assert.That(lanes[0], Is.EqualTo(GardenRacePlan.PlayerLane), "the player in the middle");
                    Assert.That(lanes.OrderBy(l => l), Is.EqualTo(new[] { 0, 1, 2, 3, 4 }), "one racer a lane");
                }
            }

            Assert.That(GardenRacePlan.Riders(1UL, "unknown")[0], Is.EqualTo("sprig"), "Sprig for an unknown hero");
            Assert.That(Enumerable.Range(1, 30).Select(i => string.Join(",", GardenRacePlan.Lanes((ulong)i))).Distinct().Count(), Is.GreaterThan(5), "the others' lanes vary from race to race");
        }

        [Test]
        public void ThePrizes_AreTheFirstThrees_AndTheStateRoundTrips()
        {
            Assert.That(GardenRacePlan.Prize(1)!.Coins, Is.EqualTo(300));
            Assert.That(GardenRacePlan.Prize(3)!.Boosters.Return, Is.EqualTo(1));
            Assert.That(GardenRacePlan.Prize(4), Is.Null);
            Assert.That(GardenRacePlan.Prize(0), Is.Null);

            GardenRaceGame g = NewRace();
            g.Win(DifficultyClass.Hard, Start.AddMinutes(10));
            g.Win(DifficultyClass.Normal, Start.AddMinutes(13));
            GardenRaceGame back = GardenRaceGame.Parse(g.Format())!;
            Assert.That(back.Format(), Is.EqualTo(g.Format()));
            Assert.That((back.Score, back.Streak, back.Seed, back.StartUtcTicks), Is.EqualTo((4, 2, 12345UL, Start.Ticks)));
            Assert.That(back.Over(Start.AddMinutes(119)), Is.False);
            Assert.That(back.Over(Start.AddHours(2)), Is.True);
            Assert.That(back.Left(Start.AddMinutes(35)), Is.EqualTo(TimeSpan.FromMinutes(85)));
            back.Claim();
            Assert.That(GardenRaceGame.Parse(back.Format())!.Claimed, Is.True);
            Assert.That(GardenRaceGame.Parse(new[] { "race=x" }), Is.Null, "no seed, no state");
            Assert.That(back.PrizeKey("p1"), Is.EqualTo("gardenrace/p1/garden-race.1/prize"));
            Assert.That(GardenRaceLook.Clock(TimeSpan.FromSeconds(5076)), Is.EqualTo("01:24:36"));
            Assert.That(GardenRaceLook.Clock(TimeSpan.FromSeconds(-3)), Is.EqualTo("00:00:00"));
        }

        [Test]
        public void TheLayout_KeepsHisRows_TheFooterOnTheBottom_AndTheButtonsInTheSafeArea()
        {
            foreach ((float w, float h) in new[] { (1080f, 1920f), (1080f, 2340f), (1080f, 2520f) })
            {
                var insets = new Insets(110f, 63f);
                GardenRaceRegions r = GardenRaceLook.Layout(w, h, insets);
                Assert.That(r.Info.Top, Is.GreaterThanOrEqualTo(insets.Top - 1f), "the (i) under the safe area's top");
                Assert.That(r.Lanes.Top, Is.EqualTo(r.Backdrop.Bottom).Within(0.01f));
                Assert.That(r.Grass.Top, Is.EqualTo(r.Lanes.Bottom).Within(0.01f));
                Assert.That(r.Lanes.Height, Is.EqualTo(GardenRaceLook.LanesHeight * r.K).Within(0.01f));
                for (int i = 0; i < r.Rows.Count; i++)
                {
                    Assert.That(r.Rows[i], Is.GreaterThan(r.Lanes.Top).And.LessThan(r.Lanes.Bottom), "row " + i + " on the lanes");
                }

                Assert.That(r.Play.Bottom, Is.LessThanOrEqualTo(h - insets.Bottom + 1f), "Play over the safe area's bottom");
                Assert.That(r.Streak.Count, Is.EqualTo(4));
                Assert.That(GardenRaceLook.RacerX(r, 0, 0), Is.EqualTo(GardenRaceLook.RacerStart * r.K).Within(0.01f));
                Assert.That(GardenRaceLook.RacerX(r, 50, 50), Is.EqualTo((GardenRaceLook.RacerStart + GardenRaceLook.RacerSpan) * r.K).Within(0.01f));
                Assert.That(GardenRaceLook.Racer(r, GardenRaceLook.RacerX(r, 50, 50), r.Rows[0]).Right, Is.LessThanOrEqualTo(GardenRaceLook.Finish(r).Left + (4f * r.K)), "the leader rides up to the finish line");
                Assert.That(GardenRaceLook.Finish(r).Right, Is.LessThan(GardenRaceLook.Chest(r, 0).Left + (30f * r.K)), "the finish line before the chests");
                Assert.That(GardenRaceLook.Plaque(r, r.Rows[1]).Top, Is.GreaterThan(GardenRaceLook.Plaque(r, r.Rows[0]).Bottom - (2f * r.K)), "the plaques apart");
                Assert.That(GardenRaceLook.Plaque(r, r.Rows[0]).Right, Is.LessThan(GardenRaceLook.Racer(r, GardenRaceLook.RacerX(r, 0, 1), r.Rows[0]).Left + (30f * r.K)), "the racers start clear of the plaques");
            }

            Assert.That(GardenRaceLook.Move(0f), Is.EqualTo(0f));
            Assert.That(GardenRaceLook.Move(GardenRaceLook.MoveSeconds), Is.EqualTo(1f));
        }

        [Test]
        public void TheOwnersPictures_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            var names = new[]
            {
                "racer-sprig", "racer-bloom", "racer-drop", "racer-twig", "racer-berry", "racer-blueberry", "chest-gold", "chest-silver", "chest-bronze",
                "snail", "fire", "pointer", "dust", "player", "you", "place1", "place2", "place3", "goal", "streak-done", "streak-current", "streak-next",
                "footer", "timer", "tooltip", "logo",
            };
            var pictures = names.Select(n => (OwnerPictures.GardenRace(n), OwnerPictures.GardenRace(n) + ".png")).ToList();
            pictures.Add((OwnerPictures.GardenRaceBubble, OwnerPictures.GardenRaceBubble + ".png"));
            foreach (string file in new[] { OwnerPictures.GardenRaceBackdropFile, OwnerPictures.GardenRaceLanesFile, OwnerPictures.GardenRaceGrassFile })
            {
                pictures.Add((file, file));
            }

            Assert.That(pictures.Count, Is.EqualTo(30));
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
