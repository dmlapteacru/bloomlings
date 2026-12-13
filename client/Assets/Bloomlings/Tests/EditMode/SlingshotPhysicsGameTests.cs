// The physics slingshot's tests need Aether.Physics2D, which only client/DotnetCheck references (it defines
// BLOOMLINGS_PHYSICS2D); Unity compiles this file to nothing, as it does the game.
#if BLOOMLINGS_PHYSICS2D
using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Twig's Slingshot with physics, the owner's comparison prototype of 2026-12-13: the same shots on the same build give the
    /// same shelf bit for bit, whatever the frame rate; glass breaks on a fall, a crate takes a light knock and an acorn's hit;
    /// every shot ends within its cap with nothing left stuck; and a simple bot clears every stage on a sane number of acorns.
    /// </summary>
    public class SlingshotPhysicsGameTests
    {
        private const float X = SlingshotPhysicsGame.PouchX, Y = SlingshotPhysicsGame.PouchY;

        private static SlingshotStage Lower(params string[] columns) =>
            new SlingshotStage(new[] { "", "", "", "", "", "" }, columns, SlingshotRewardKind.Coins, 1);

        /// <summary>The bot's target: the lowest item an arc reaches before any other (falls then do the most), else the first.</summary>
        private static PhysicsItem Pick(SlingshotPhysicsGame game)
        {
            PhysicsItem? pick = null;
            foreach (PhysicsItem item in game.Items)
            {
                (float vx, float vy) = game.AimAtItem(item, X, Y);
                if (game.FirstOnPath(X, Y, vx, vy) == item && (pick == null || item.Y < pick.Y))
                {
                    pick = item;
                }
            }

            return pick ?? game.Items[0];
        }

        private static void ShootAt(SlingshotPhysicsGame game, PhysicsItem item)
        {
            (float vx, float vy) = game.AimAtItem(item, X, Y);
            Assert.That(game.Fire(X, Y, vx, vy), Is.True);
        }

        /// <summary>The shelf as numbers: every item's id, hits left, position and turn, bit for bit.</summary>
        private static string State(SlingshotPhysicsGame game) =>
            game.Steps + ";" + string.Join("|", game.Items.Select(i =>
                i.Id + ":" + i.Hp + ":" + BitConverter.SingleToInt32Bits(i.X) + ":" + BitConverter.SingleToInt32Bits(i.Y) + ":" + BitConverter.SingleToInt32Bits(i.Angle)));

        [Test]
        public void TheSameShots_GiveTheSameShelf_BitForBit()
        {
            var a = new SlingshotPhysicsGame();
            var b = new SlingshotPhysicsGame();
            for (int shot = 0; shot < 8 && !a.StageCleared; shot++)
            {
                PhysicsItem target = Pick(a);
                (float vx, float vy) = a.AimAtItem(target, X, Y);
                Assert.That(a.Fire(X, Y, vx, vy), Is.True);
                Assert.That(b.Fire(X, Y, vx, vy), Is.True);
                a.RunShot();
                b.RunShot();
                Assert.That(State(b), Is.EqualTo(State(a)), "after shot " + shot);
                Assert.That(b.Hits.Select(h => (h.Id, h.HpAfter, h.Cause, h.At)), Is.EqualTo(a.Hits.Select(h => (h.Id, h.HpAfter, h.Cause, h.At))));
            }
        }

        [Test]
        public void TheFrameRate_NeverChangesTheResult()
        {
            // One game played at 30 frames a second, one at uneven frames of 3 to 45 ms: the world takes the same fixed steps.
            var slow = new SlingshotPhysicsGame();
            var uneven = new SlingshotPhysicsGame();
            var random = new Random(5);
            for (int shot = 0; shot < 5 && !slow.StageCleared; shot++)
            {
                PhysicsItem target = Pick(slow);
                (float vx, float vy) = slow.AimAtItem(target, X, Y);
                slow.Fire(X, Y, vx, vy);
                uneven.Fire(X, Y, vx, vy);
                while (slow.Busy)
                {
                    slow.Advance(1f / 30f);
                }

                while (uneven.Busy)
                {
                    uneven.Advance(0.003f + ((float)random.NextDouble() * 0.042f));
                }

                Assert.That(State(uneven), Is.EqualTo(State(slow)), "after shot " + shot);
            }
        }

        [Test]
        public void BetweenShots_TheShelfStandsStill()
        {
            var game = new SlingshotPhysicsGame();
            string before = State(game);
            game.Advance(5f);
            Assert.That(State(game), Is.EqualTo(before));
            Assert.That(game.Time, Is.EqualTo(5f).Within(1e-4f), "the clock runs on for the shards");
        }

        [Test]
        public void AGlassJar_BreaksWhenItFalls()
        {
            // Two jars stacked: the acorn breaks the bottom one, the top one drops a level onto the plank and breaks on landing.
            var game = new SlingshotPhysicsGame(new[] { Lower("gg", "", "", "", "", "") });
            PhysicsItem bottom = game.Items.OrderBy(i => i.Y).First(), top = game.Items.OrderBy(i => i.Y).Last();
            ShootAt(game, bottom);
            game.RunShot();
            Assert.That(game.Hits.First().Id, Is.EqualTo(bottom.Id));
            Assert.That(game.Hits.First().Cause, Is.EqualTo(PhysicsBreakCause.Acorn));
            Assert.That(game.Hits.Any(h => h.Id == top.Id && h.Broke && h.Cause == PhysicsBreakCause.Impact), Is.True, "the top jar breaks from its fall, not from the acorn");
            Assert.That(game.StageCleared, Is.True);
        }

        [Test]
        public void ACrate_TakesOneHitFromTheAcorn_AndHolds()
        {
            var game = new SlingshotPhysicsGame(new[] { Lower("", "", "w", "", "", "") });
            PhysicsItem crate = game.Items.Single();
            ShootAt(game, crate);
            game.RunShot();
            Assert.That(game.Items, Has.Member(crate));
            Assert.That(crate.Hp, Is.EqualTo(2).Or.EqualTo(1), "the acorn's hit, and at most one more if it was thrown up and landed hard");
            Assert.That(game.Hits.Count(h => h.Id == crate.Id && h.Cause == PhysicsBreakCause.Acorn), Is.EqualTo(1));
            Assert.That(game.StageCleared, Is.False);
        }

        [Test]
        public void ACrate_SurvivesALightKnock_FromAJarLandingOnIt()
        {
            // A crate under two jars: the acorn breaks the lower jar, the upper one drops onto the crate. A light jar's landing
            // takes far less speed from the heavy crate than its threshold: the crate keeps all its hits; the jar breaks.
            var game = new SlingshotPhysicsGame(new[] { Lower("wgg", "", "", "", "", "") });
            PhysicsItem[] column = game.Items.OrderBy(i => i.Y).ToArray();
            PhysicsItem crate = column[0], middle = column[1], top = column[2];
            (float vx, float vy) = game.AimAtItem(middle, X, Y);
            Assert.That(game.FirstOnPath(X, Y, vx, vy), Is.SameAs(middle), "an arc reaches the middle jar first");
            game.Fire(X, Y, vx, vy);
            game.RunShot();
            Assert.That(game.Hits.Any(h => h.Id == top.Id && h.Broke), Is.True, "the top jar breaks");
            Assert.That(game.Items, Has.Member(crate));
            Assert.That(crate.Hp, Is.EqualTo(SlingshotGame.HitsOf(ShelfItemKind.Crate)), "the jar's landing is a light knock for the crate");
        }

        [Test]
        public void TheThresholds_GoFromGlassToCrate()
        {
            Assert.That(SlingshotPhysicsGame.Threshold(ShelfItemKind.Glass), Is.LessThan(SlingshotPhysicsGame.Threshold(ShelfItemKind.Clay)));
            Assert.That(SlingshotPhysicsGame.Threshold(ShelfItemKind.Clay), Is.LessThan(SlingshotPhysicsGame.Threshold(ShelfItemKind.Crate)));

            // A fall of one level onto a plank is faster than glass's threshold: glass always breaks on a fall.
            float fall = (float)Math.Sqrt(2.0 * SlingshotPhysicsGame.Gravity * (SlingshotPhysicsGame.ItemHeight * 0.5));
            Assert.That(fall, Is.GreaterThan(SlingshotPhysicsGame.Threshold(ShelfItemKind.Glass)));
        }

        [Test]
        public void EveryShot_EndsWithinItsCap_AndLeavesNothingStuck()
        {
            int cap = (int)Math.Ceiling((SlingshotPhysicsGame.CapSeconds + SlingshotPhysicsGame.NudgeSeconds) / SlingshotPhysicsGame.Step) + 2;
            var random = new Random(11);
            var game = new SlingshotPhysicsGame();
            for (int shot = 0; shot < 160; shot++)
            {
                if (game.StageCleared)
                {
                    game.NextStage();
                    if (game.Finished)
                    {
                        game = new SlingshotPhysicsGame();
                    }
                }

                // Random aims, upwards: most hit something, some miss.
                double angle = (Math.PI / 2) + ((random.NextDouble() - 0.5) * 1.6);
                float speed = 8f + ((float)random.NextDouble() * 13f);
                game.AddAcorns(1);
                int before = game.Steps;
                Assert.That(game.Fire(X, Y, (float)Math.Cos(angle) * speed, (float)Math.Sin(angle) * speed), Is.True);
                game.RunShot();
                Assert.That(game.Steps - before, Is.LessThanOrEqualTo(cap), "shot " + shot);
                Assert.That(game.Busy, Is.False);
                Assert.That(game.Stuck(), Is.Empty, "shot " + shot + ": nothing leans, hangs or moves after a shot");
                Assert.That(game.Items.All(i => i.Hp > 0 && i.Y > SlingshotPhysicsGame.FloorY), Is.True);
            }
        }

        [Test]
        public void ALeaningItem_IsToldFromOneLyingOnASide()
        {
            Assert.That(SlingshotPhysicsGame.Leaning(0f), Is.False);
            Assert.That(SlingshotPhysicsGame.Leaning((float)(Math.PI / 2)), Is.False);
            Assert.That(SlingshotPhysicsGame.Leaning((float)-Math.PI), Is.False);
            Assert.That(SlingshotPhysicsGame.Leaning(0.1f), Is.False);
            Assert.That(SlingshotPhysicsGame.Leaning(0.6f), Is.True);
            Assert.That(SlingshotPhysicsGame.Leaning(-0.8f), Is.True);
        }

        [Test]
        public void EveryStage_IsClearedByASimpleBot_OnASaneNumberOfAcorns()
        {
            // The precomputed version's bot needs 6, 9, 10, 17, 19 and 19 acorns (80); the physics one must stay near it.
            var game = new SlingshotPhysicsGame();
            var shots = new List<int>();
            for (int stage = 0; stage < SlingshotGame.Stages.Count; stage++)
            {
                int n = 0;
                while (!game.StageCleared && n < 40)
                {
                    game.AddAcorns(1);
                    ShootAt(game, Pick(game));
                    game.RunShot();
                    n++;
                }

                Assert.That(game.StageCleared, Is.True, "stage " + (stage + 1));
                shots.Add(n);
                game.NextStage();
            }

            Assert.That(game.Finished, Is.True);
            Assert.That(shots.Max(), Is.LessThanOrEqualTo(25), string.Join(", ", shots));
            Assert.That(shots.Sum(), Is.LessThanOrEqualTo(100), string.Join(", ", shots));
        }

        [Test]
        public void TheDots_AreWhereTheAcornFlies()
        {
            // Into the empty sky over an empty shelf: the acorn's body follows the aim's dotted arc.
            var game = new SlingshotPhysicsGame(new[] { Lower("", "", "", "", "", "g") });
            const float vx = -3f, vy = 14f;
            (float px, float py, float t) = SlingshotPhysicsGame.Trajectory(X, Y, vx, vy, 6, 0.05f).Last();
            game.Fire(X, Y, vx, vy);
            int steps = (int)Math.Round(t / SlingshotPhysicsGame.Step);
            for (int i = 0; i < steps; i++)
            {
                game.Advance(SlingshotPhysicsGame.Step);
            }

            Assert.That(game.Acorn, Is.Not.Null);
            Assert.That(game.Acorn!.Value.X, Is.EqualTo(px).Within(0.02f));
            Assert.That(game.Acorn!.Value.Y, Is.EqualTo(py).Within(0.02f));
        }

        [Test]
        public void NoAcorn_NoShot_AndOneAcornAShot()
        {
            var game = new SlingshotPhysicsGame();
            Assert.That(game.Acorns, Is.EqualTo(SlingshotGame.StartAcorns));
            ShootAt(game, Pick(game));
            Assert.That(game.Acorns, Is.EqualTo(SlingshotGame.StartAcorns - 1));
            Assert.That(game.Fire(X, Y, 0f, 10f), Is.False, "no second shot while one plays");
            game.RunShot();
            while (game.Acorns > 0 && !game.StageCleared)
            {
                ShootAt(game, Pick(game));
                game.RunShot();
            }

            if (!game.StageCleared)
            {
                Assert.That(game.Fire(X, Y, 0f, 10f), Is.False, "no acorn, no shot");
                game.AddAcorns(SlingshotGame.TestAcorns);
                Assert.That(game.Acorns, Is.EqualTo(SlingshotGame.TestAcorns));
            }
        }

        [Test]
        public void TheWorld_LiesOverThePagesShelves()
        {
            SlingshotRegions r = SlingshotPhysicsLook.Page(new Box(0f, 0f, 1080f, 2340f), 1f);
            Assert.That((SlingshotPhysicsLook.PouchX, SlingshotPhysicsLook.PouchY), Is.EqualTo((SlingshotPhysicsGame.PouchX, SlingshotPhysicsGame.PouchY)));
            (float px, float py) = SlingshotLook.Pouch(r.Sling, 0f);
            Assert.That(SlingshotPhysicsLook.ToWorld(r, px, py).X, Is.EqualTo(SlingshotPhysicsGame.PouchX).Within(1e-3f), "the slingshot is drawn over the world's pouch");
            Assert.That(SlingshotPhysicsLook.ToWorld(r, px, py).Y, Is.EqualTo(SlingshotPhysicsGame.PouchY).Within(1e-3f));
            Assert.That((r.Planks[1].Top - r.Planks[0].Top) / r.Cell, Is.EqualTo(SlingshotPhysicsGame.UpperPlankTop).Within(1e-3f));
            Assert.That(SlingshotPhysicsLook.ItemWidth, Is.EqualTo(SlingshotPhysicsGame.ItemWidth));
            Assert.That(SlingshotPhysicsLook.ItemHeight, Is.EqualTo(SlingshotPhysicsGame.ItemHeight));
            (float sx, float sy) = SlingshotPhysicsLook.ToScreen(r, 0f, SlingshotPhysicsGame.UpperPlankTop);
            Assert.That(sx, Is.EqualTo(r.Shelves.Left).Within(1e-3f));
            Assert.That(sy, Is.EqualTo(r.Planks[0].Top).Within(1e-2f));

            // A full pull launches at the fastest speed, the opposite way.
            (float ox, float oy) = SlingshotPhysicsLook.Pouch(r);
            (float fx, float fy) = SlingshotPhysicsLook.ToScreen(r, ox + 3f, oy - 3f);
            var pull = SlingshotPhysicsLook.Pull(r, fx, fy, SlingshotPhysicsGame.MaxSpeed);
            Assert.That(pull.Shoots, Is.True);
            Assert.That(pull.Strength, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(Math.Sqrt((pull.Vx * pull.Vx) + (pull.Vy * pull.Vy)), Is.EqualTo(SlingshotPhysicsGame.MaxSpeed).Within(1e-3));
            Assert.That(pull.Vx, Is.LessThan(0f));
            Assert.That(pull.Vy, Is.GreaterThan(0f));
        }
    }
}
#endif
