using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Twig's Slingshot, the owner's prototype of 2026-12-13 ("precomputed falls"): a hit takes one of an item's hits, the
    /// items over a broken one fall together, glass breaks on landing, clay loses a hit, a crate holds, and the chain goes on
    /// while landings break things. The same shots always give the same shelves.
    /// </summary>
    public class SlingshotGameTests
    {
        private static int Find(SlingshotGame game, int shelf, string codes)
        {
            for (int c = 0; c < SlingshotGame.Columns; c++)
            {
                string kinds = new string(game.Column(shelf, c).Select(i => i.Kind switch
                {
                    ShelfItemKind.Glass => 'g',
                    ShelfItemKind.Clay => 'c',
                    _ => 'w',
                }).ToArray());
                if (kinds == codes)
                {
                    return c;
                }
            }

            Assert.Fail("no column " + codes);
            return -1;
        }

        [Test]
        public void TheBottomJarOfThree_BreaksAndTheTwoFallingOverItBreakToo()
        {
            var game = new SlingshotGame();
            int column = Find(game, 1, "ggg");
            SlingshotShot shot = game.Shoot(1, column, 0)!;
            Assert.That(shot.Broken, Is.EqualTo(3));
            Assert.That(shot.Steps.Count, Is.EqualTo(2), "the hit, then one fall of the two together");
            Assert.That(shot.Steps[1].Falls.Count, Is.EqualTo(2));
            Assert.That(game.Column(1, column), Is.Empty);
            Assert.That(game.Acorns, Is.EqualTo(SlingshotGame.StartAcorns - 1));
        }

        [Test]
        public void TheTopJar_BreaksAlone()
        {
            var game = new SlingshotGame();
            int column = Find(game, 1, "ggg");
            SlingshotShot shot = game.Shoot(1, column, 2)!;
            Assert.That(shot.Broken, Is.EqualTo(1));
            Assert.That(game.Column(1, column).Count, Is.EqualTo(2));
        }

        [Test]
        public void ClayTakesTwoHits_AndAFallTakesOne()
        {
            var game = new SlingshotGame();
            int pot = Find(game, 0, "c");
            Assert.That(game.Shoot(0, pot, 0)!.Broken, Is.Zero);
            Assert.That(game.Column(0, pot)[0].Hp, Is.EqualTo(1));
            Assert.That(game.Shoot(0, pot, 0)!.Broken, Is.EqualTo(1));

            game.AddAcorns(10);
            int mixed = Find(game, 1, "gg");
            game.Shoot(1, mixed, 1);
            Assert.That(game.Column(1, mixed).Count, Is.EqualTo(1));

            // Shelf 2's "cg" column: the glass over the clay; breaking the clay lets the glass fall and break.
            var second = new SlingshotGame();
            Clear(second);
            second.NextStage();
            int cg = Find(second, 1, "cg");
            second.AddAcorns(5);
            second.Shoot(1, cg, 0);
            SlingshotShot shot = second.Shoot(1, cg, 0)!;
            Assert.That(shot.Broken, Is.EqualTo(2));
        }

        [Test]
        public void ACrate_HoldsAFall_AndTakesThreeHits()
        {
            var game = new SlingshotGame();
            for (int i = 0; i < 3; i++)
            {
                Clear(game);
                game.NextStage();
            }

            game.AddAcorns(20);
            // Shelf 4's "gwg": the jar under the crate breaks, the crate falls and holds, the jar over it falls and breaks.
            int column = Find(game, 1, "gwg");
            SlingshotShot shot = game.Shoot(1, column, 0)!;
            Assert.That(shot.Broken, Is.EqualTo(2));
            Assert.That(game.Column(1, column).Count, Is.EqualTo(1));
            Assert.That(game.Column(1, column)[0].Kind, Is.EqualTo(ShelfItemKind.Crate));
            Assert.That(game.Column(1, column)[0].Hp, Is.EqualTo(3));
            Assert.That(game.Shoot(1, column, 0)!.Broken, Is.Zero);
            Assert.That(game.Shoot(1, column, 0)!.Broken, Is.Zero);
            Assert.That(game.Shoot(1, column, 0)!.Broken, Is.EqualTo(1));
        }

        [Test]
        public void TheSameShots_GiveTheSameShelves()
        {
            string Play()
            {
                var game = new SlingshotGame();
                game.AddAcorns(200);
                var log = new System.Text.StringBuilder();
                while (!game.Finished)
                {
                    Clear(game, log);
                    game.NextStage();
                }

                return log.ToString();
            }

            Assert.That(Play(), Is.EqualTo(Play()));
        }

        [Test]
        public void AShot_WithoutAcorns_IsRefused()
        {
            var game = new SlingshotGame();
            while (game.Acorns > 0)
            {
                if (game.StageCleared)
                {
                    game.NextStage();
                }

                (int s, int c) = First(game);
                game.Shoot(s, c, game.Column(s, c).Count - 1);
            }

            if (game.StageCleared)
            {
                game.NextStage();
            }

            (int shelf, int column) = First(game);
            Assert.That(game.Shoot(shelf, column, 0), Is.Null);
            Assert.That(game.Acorns, Is.Zero);
        }

        [Test]
        public void AClearedStage_TakesNoShots_AndWaitsForNext()
        {
            var won = new SlingshotGame();
            Clear(won);
            Assert.That(won.StageCleared && won.Empty);
            Assert.That(won.Shoot(1, 0, 0), Is.Null);
            won.NextStage();
            Assert.That(won.Stage, Is.EqualTo(1));
            Assert.That(won.StageCleared, Is.False);
        }

        [Test]
        public void EveryStage_ClearsByBottomShots_OnFewerAcornsThanItsHits()
        {
            // Hitting the bottom items saves acorns: every shelf takes fewer acorns than its items' hits in all.
            var game = new SlingshotGame();
            game.AddAcorns(1000);
            while (!game.Finished)
            {
                int hits = 0;
                for (int s = 0; s < SlingshotGame.Shelves; s++)
                {
                    for (int c = 0; c < SlingshotGame.Columns; c++)
                    {
                        hits += game.Column(s, c).Sum(i => i.Hp);
                    }
                }

                int before = game.Acorns;
                while (!game.StageCleared)
                {
                    (int s, int c) = First(game);
                    game.Shoot(s, c, 0);
                }

                Assert.That(before - game.Acorns, Is.LessThan(hits), "stage " + (game.Stage + 1));
                game.NextStage();
            }
        }

        [Test]
        public void TheShotsTimeline_PlaysTheHitThenEachFall_AndEndsOnTheRulesState()
        {
            var game = new SlingshotGame();
            int column = Find(game, 1, "ggg");
            SlingshotShot shot = game.Shoot(1, column, 0)!;
            float[] times = SlingshotLook.StepTimes(shot);
            Assert.That(times.Length, Is.EqualTo(shot.Steps.Count));
            Assert.That(times, Is.Ordered);
            Assert.That(SlingshotLook.Duration(shot), Is.GreaterThan(times[times.Length - 1]));
            (var start, _) = SlingshotLook.Pose(shot, 0f);
            Assert.That(start.Count(i => i.Shown), Is.EqualTo(3), "before the hit the three jars stand");
            (var end, _) = SlingshotLook.Pose(shot, SlingshotLook.Duration(shot));
            Assert.That(end.Count(i => i.Shown), Is.Zero, "at the end the column is as the rules left it");
        }

        private static (int Shelf, int Column) First(SlingshotGame game)
        {
            for (int s = 0; s < SlingshotGame.Shelves; s++)
            {
                for (int c = 0; c < SlingshotGame.Columns; c++)
                {
                    if (game.Column(s, c).Count > 0)
                    {
                        return (s, c);
                    }
                }
            }

            return (-1, -1);
        }

        private static void Clear(SlingshotGame game, System.Text.StringBuilder? log = null)
        {
            game.AddAcorns(50);
            while (!game.StageCleared)
            {
                (int s, int c) = First(game);
                SlingshotShot shot = game.Shoot(s, c, 0)!;
                log?.Append(shot.TargetId).Append(':').Append(shot.Broken).Append(';');
            }
        }
    }
}
