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
    /// Twig's Slingshot with physics, the owner's comparison prototype of 2026-12-13 on one table: the same shots on the same
    /// build give the same table bit for bit, whatever the frame rate; every item is classed by its strength, its fall and
    /// its break; every stage stands still when placed; the acorn goes through what it breaks and a break throws its
    /// neighbours; every shot ends within its cap with everything still and nothing nudged; and the bots clear every stage on
    /// the acorn budget.
    /// </summary>
    public class SlingshotPhysicsGameTests
    {
        private const float X = SlingshotPhysicsGame.PouchX, Y = SlingshotPhysicsGame.PouchY;

        /// <summary>A one-stage game on its own rows (top row first, seven columns).</summary>
        private static SlingshotPhysicsGame On(params string[] rows) =>
            new SlingshotPhysicsGame(new[] { new PhysicsStage(rows, SlingshotGame.Stages[0]) });

        private static void ShootAt(SlingshotPhysicsGame game, PhysicsItem item)
        {
            (float vx, float vy) = game.AimAtItem(item, X, Y);
            Assert.That(game.Fire(X, Y, vx, vy), Is.True);
        }

        private static void Shoot(SlingshotPhysicsGame game, (float Vx, float Vy) aim)
        {
            game.AddAcorns(1);
            Assert.That(game.Fire(X, Y, aim.Vx, aim.Vy), Is.True);
            game.RunShot();
        }

        /// <summary>The table as numbers: every item's id, hits left, position and turn, bit for bit.</summary>
        private static string State(SlingshotPhysicsGame game) =>
            game.Steps + ";" + string.Join("|", game.Items.Select(i =>
                i.Id + ":" + i.Hp + ":" + BitConverter.SingleToInt32Bits(i.X) + ":" + BitConverter.SingleToInt32Bits(i.Y) + ":" + BitConverter.SingleToInt32Bits(i.Angle)));

        [Test]
        public void TheSameShots_GiveTheSameTable_BitForBit()
        {
            var a = new SlingshotPhysicsGame();
            var b = new SlingshotPhysicsGame();
            for (int shot = 0; shot < 12 && !a.Finished; shot++)
            {
                if (a.StageCleared)
                {
                    a.NextStage();
                    b.NextStage();
                }

                (float vx, float vy) = SlingshotPhysicsBot.Simple(a);
                a.AddAcorns(1);
                b.AddAcorns(1);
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
                (float vx, float vy) = SlingshotPhysicsBot.Simple(slow);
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
        public void BetweenShots_TheTableStandsStill()
        {
            var game = new SlingshotPhysicsGame();
            string before = State(game);
            game.Advance(5f);
            Assert.That(State(game), Is.EqualTo(before));
            Assert.That(game.Time, Is.EqualTo(5f).Within(1e-4f), "the clock runs on for the debris");
        }

        [Test]
        public void EveryItem_IsClassedByItsStrength_ItsFall_AndItsBreak()
        {
            Assert.That(PhysicsItems.All.Select(s => s.Kind), Is.EqualTo(Enum.GetValues(typeof(PhysicsItemKind)).Cast<PhysicsItemKind>()), "one spec a kind, in order");
            Assert.That(PhysicsItems.All.Select(s => s.Code).Distinct().Count(), Is.EqualTo(PhysicsItems.All.Count), "one code a kind");
            foreach (PhysicsItemSpec spec in PhysicsItems.All)
            {
                Assert.That(PhysicsItems.ByCode(spec.Code), Is.SameAs(spec));
                Assert.That(spec.Width, Is.GreaterThan(0f).And.LessThanOrEqualTo(1f), spec.Kind.ToString());
                Assert.That(spec.Height, Is.GreaterThan(0f).And.LessThanOrEqualTo(1.2f), spec.Kind.ToString());
                switch (spec.Strength)
                {
                    case PhysicsStrength.Fragile:
                        Assert.That(spec.Hp, Is.EqualTo(1), spec.Kind + ": fragile breaks at one hit");
                        break;
                    case PhysicsStrength.Brittle:
                        Assert.That(spec.Hp, Is.EqualTo(2), spec.Kind + ": brittle cracks first");
                        break;
                    case PhysicsStrength.Tough:
                        Assert.That(float.IsPositiveInfinity(spec.Threshold), Is.True, spec.Kind + ": knocks never hurt tin");
                        break;
                    default:
                        Assert.That(spec.Hp, Is.GreaterThanOrEqualTo(2), spec.Kind.ToString());
                        break;
                }

                if (spec.Fall == PhysicsFall.Roller)
                {
                    Assert.That(spec.Shape, Is.EqualTo(PhysicsShape.Circle), spec.Kind + ": a roller is round");
                    Assert.That(spec.AngularDamping, Is.GreaterThan(0.2f), spec.Kind + ": a roller rolls to a stop");
                }

                if (spec.Fall == PhysicsFall.Tippy && spec.Shape != PhysicsShape.Triangle)
                {
                    Assert.That(spec.Height, Is.GreaterThan(spec.Width), spec.Kind + ": a tippy item is tall and narrow");
                }
            }

            // Thresholds rise from the fragile to the heavy; the stone is the heaviest.
            float Th(PhysicsMaterial m) => PhysicsItems.ThresholdOf(m);
            Assert.That(Th(PhysicsMaterial.Glass), Is.LessThan(Th(PhysicsMaterial.Clay)));
            Assert.That(Th(PhysicsMaterial.Porcelain), Is.LessThan(Th(PhysicsMaterial.Clay)));
            Assert.That(Th(PhysicsMaterial.Clay), Is.LessThan(Th(PhysicsMaterial.Wood)));
            Assert.That(Th(PhysicsMaterial.Wood), Is.LessThan(Th(PhysicsMaterial.Stone)));
            Assert.That(PhysicsItems.Of(PhysicsItemKind.Stone).Density, Is.EqualTo(PhysicsItems.All.Max(s => s.Density)));

            // A fall from a jar's height onto the table is faster than glass's threshold: glass breaks when it falls.
            float fall = (float)Math.Sqrt(2.0 * SlingshotPhysicsGame.Gravity * PhysicsItems.Of(PhysicsItemKind.Jar).Height * 0.5);
            Assert.That(fall, Is.GreaterThan(Th(PhysicsMaterial.Glass)));
        }

        [Test]
        public void TheRows_StackItemsOnEachOther_AndAPlankSpansItsRun()
        {
            List<PhysicsPlacement> placed = PhysicsItems.Place(new[] { " ===   ", " g w   " });
            Assert.That(placed.Count, Is.EqualTo(3));
            PhysicsPlacement jar = placed[0], crate = placed[1], plank = placed[2];
            Assert.That(jar.Kind, Is.EqualTo(PhysicsItemKind.Jar));
            Assert.That(jar.X, Is.EqualTo(1.5f));
            Assert.That(jar.Y - (jar.Height / 2f), Is.EqualTo(0f), "on the table");
            Assert.That(plank.Kind, Is.EqualTo(PhysicsItemKind.Plank));
            Assert.That(plank.X, Is.EqualTo(2.5f).Within(1e-5f));
            Assert.That(plank.Width, Is.EqualTo(3f - (2f * PhysicsItems.PlankInset)).Within(1e-5f));
            Assert.That(plank.Y - (plank.Height / 2f), Is.EqualTo(Math.Max(jar.Top, crate.Top) + PhysicsItems.StackGap).Within(1e-5f), "on the taller of the two");
            Assert.Throws<ArgumentException>(() => PhysicsItems.Place(new[] { "        " }), "a row wider than the table");
            Assert.Throws<ArgumentException>(() => PhysicsItems.Place(new[] { "   x   " }), "an unknown code");
        }

        [Test]
        public void EveryStage_StandsStillWhenPlaced()
        {
            for (int s = 0; s < PhysicsItems.Stages.Count; s++)
            {
                List<PhysicsPlacement> placed = PhysicsItems.Place(PhysicsItems.Stages[s].Rows);
                var game = new SlingshotPhysicsGame(PhysicsItems.Stages, s);
                Assert.That(game.Items.Count, Is.EqualTo(placed.Count), "stage " + (s + 1) + ": nothing falls off while it settles");
                for (int i = 0; i < placed.Count; i++)
                {
                    PhysicsItem item = game.Items[i];
                    Assert.That(Math.Abs(item.X - placed[i].X) + Math.Abs(item.Y - placed[i].Y), Is.LessThan(0.06f), "stage " + (s + 1) + ": " + item.Kind + " #" + item.Id + " stays where it was put");
                    Assert.That(Math.Abs(item.Angle), Is.LessThan(0.06f), "stage " + (s + 1) + ": " + item.Kind + " #" + item.Id + " stays upright");
                }

                Assert.That(game.Items.Select(i => i.Kind).Distinct().Count(), Is.GreaterThanOrEqualTo(Math.Min(3, s + 2)), "stage " + (s + 1) + " mixes its items");
            }
        }

        [Test]
        public void EveryKind_StandsOnTheTableInSomeStage()
        {
            var used = PhysicsItems.Stages.SelectMany(s => PhysicsItems.Place(s.Rows)).Select(p => p.Kind).ToHashSet();
            Assert.That(used, Is.EquivalentTo(Enum.GetValues(typeof(PhysicsItemKind)).Cast<PhysicsItemKind>()));
        }

        [Test]
        public void TheAcorn_GoesThroughTheGlassItBreaks()
        {
            // Three jars stacked over the pouch: one straight shot smashes them one after another.
            var game = On("   g   ", "   g   ", "   g   ");
            Shoot(game, (0f, SlingshotPhysicsGame.MaxSpeed));
            Assert.That(game.Hits.Count(h => h.Broke && h.Cause == PhysicsBreakCause.Acorn), Is.GreaterThanOrEqualTo(2), "the acorn breaks through");
            Assert.That(game.StageCleared, Is.True);
        }

        [Test]
        public void ACrate_TakesOneHitFromTheAcorn_AndHolds()
        {
            var game = On("       ", "   w   ");
            PhysicsItem crate = game.Items.Single();
            ShootAt(game, crate);
            game.RunShot();
            Assert.That(game.Items, Has.Member(crate));
            Assert.That(game.Hits.Count(h => h.Id == crate.Id && h.Cause == PhysicsBreakCause.Acorn), Is.EqualTo(1));
            Assert.That(crate.Hp, Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void ABreak_ThrowsTheTowerOverIt()
        {
            // Three jars stacked off the pouch's side: the acorn breaks the bottom one, and the two over it do not just sink,
            // they are thrown and break: the whole tower goes in one shot.
            var game = On(" g     ", " g     ", " g     ");
            PhysicsItem bottom = game.Items.OrderBy(i => i.Y).First();
            ShootAt(game, bottom);
            game.RunShot();
            Assert.That(game.Hits.First().Id, Is.EqualTo(bottom.Id));
            Assert.That(game.Hits.Count(h => h.Broke), Is.EqualTo(3));
            Assert.That(game.StageCleared, Is.True);
        }

        [Test]
        public void ATinCan_IsDentedByTheAcorn_AndGoneWhenItFallsOff()
        {
            var game = On("       ", "      t");
            PhysicsItem can = game.Items.Single();
            ShootAt(game, can);
            game.RunShot();
            Assert.That(game.Hits.Any(h => h.Id == can.Id && h.Cause == PhysicsBreakCause.Acorn), Is.True);
            Assert.That(game.Hits.Any(h => h.Cause == PhysicsBreakCause.Impact), Is.False, "knocks never hurt tin");
            Assert.That(game.StageCleared || can.Hp == 1, Is.True, "dented, or off the table and gone");
        }

        [Test]
        public void EveryShot_EndsWithinItsCap_WithEverythingStill_AndNothingNudged()
        {
            int cap = (int)Math.Ceiling(SlingshotPhysicsGame.HardCapSeconds / SlingshotPhysicsGame.Step) + 2;
            var random = new Random(11);
            var game = new SlingshotPhysicsGame();
            int leaning = 0;
            for (int shot = 0; shot < 200; shot++)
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
                double angle = (Math.PI / 2) + ((random.NextDouble() - 0.5) * 1.8);
                float speed = 8f + ((float)random.NextDouble() * 14f);
                int before = game.Steps;
                var standing = game.Items.ToList();
                Shoot(game, ((float)Math.Cos(angle) * speed, (float)Math.Sin(angle) * speed));
                Assert.That(game.Steps - before, Is.LessThanOrEqualTo(cap), "shot " + shot);
                Assert.That(game.Busy, Is.False);
                Assert.That(game.Items.All(i => !i.Moving && i.Vx == 0f && i.Vy == 0f), Is.True, "shot " + shot + ": everything stands still after it");
                Assert.That(game.Items.All(i => i.Hp > 0 && i.Y > SlingshotPhysicsGame.FloorY), Is.True);
                Assert.That(game.Hits.Where(h => h.Kind == PhysicsItemKind.Can).All(h => h.Cause != PhysicsBreakCause.Impact), Is.True, "knocks never hurt tin");

                // What is gone was hit, knocked or fell: nothing breaks for resting where it rests.
                foreach (PhysicsItem gone in standing.Where(i => !game.Items.Contains(i)))
                {
                    Assert.That(game.Hits.Any(h => h.Id == gone.Id && h.Broke), Is.True, "shot " + shot + ": #" + gone.Id + " left with a reason");
                }

                leaning += game.Items.Count(i => SlingshotPhysicsLook.Degrees(i.Angle) is float d && Math.Abs(((d % 90f) + 90f) % 90f - 45f) < 35f);
            }

            Assert.That(leaning, Is.GreaterThan(0), "items come to rest leaning, and stay");
        }

        [Test]
        public void ATap_ShootsTheStrongestStraightShot_ThatReachesTheItem()
        {
            var game = new SlingshotPhysicsGame();
            PhysicsItem low = game.Items.OrderBy(i => i.Y).ThenBy(i => Math.Abs(i.X - X)).First();
            (float vx, float vy) = game.AimAtItem(low, X, Y);
            Assert.That(Math.Sqrt((vx * vx) + (vy * vy)), Is.EqualTo(SlingshotPhysicsGame.MaxSpeed).Within(1e-3));
            Assert.That(game.FirstOnPath(X, Y, vx, vy), Is.SameAs(low));
            var hit = game.PathHit(X, Y, vx, vy);
            Assert.That(hit, Is.Not.Null);
            Assert.That(SlingshotPhysicsLook.DistanceToItem(hit!.Value.X, hit.Value.Y, low.X, low.Y, low.Width, low.Height, low.Angle), Is.LessThan(SlingshotPhysicsGame.AcornRadius + 0.05f), "the dots end on its outline");

            // An item over another is reached from above, by a lob.
            PhysicsItem high = game.Items.OrderByDescending(i => i.Y).First();
            Assert.That(game.Reachable(high, X, Y), Is.True, "the top of a tower takes a lob");
        }

        [Test]
        public void EveryStage_IsClearedByTheBots_OnTheBudget()
        {
            // The acorn budget (product/plans/minigames-and-hero-rewards-2026-12-13.md §4.4): a simple bot, a casual one with a
            // shaky aim, and a greedy one; each stage harder than the first, none out of reach.
            var simple = new List<int>();
            var casual = new List<double>();
            var greedy = new List<int>();
            for (int s = 0; s < PhysicsItems.Stages.Count; s++)
            {
                PhysicsStageRun run = SlingshotPhysicsBot.Play(PhysicsItems.Stages, s, (g, h) => SlingshotPhysicsBot.Simple(g));
                Assert.That(run.Cleared, Is.True, "stage " + (s + 1) + ": the simple bot clears it");
                simple.Add(run.Shots);
                PhysicsStageRun best = SlingshotPhysicsBot.Play(PhysicsItems.Stages, s, (g, h) => SlingshotPhysicsBot.Greedy(g, h));
                Assert.That(best.Cleared, Is.True, "stage " + (s + 1) + ": the greedy bot clears it");
                greedy.Add(best.Shots);
                var runs = new List<int>();
                for (int seed = 1; seed <= 4; seed++)
                {
                    var random = new Random((seed * 7919) + s);
                    PhysicsStageRun c = SlingshotPhysicsBot.Play(PhysicsItems.Stages, s, (g, h) => SlingshotPhysicsBot.Casual(g, random));
                    Assert.That(c.Cleared, Is.True, "stage " + (s + 1) + ", casual seed " + seed);
                    runs.Add(c.Shots);
                }

                casual.Add(runs.Average());
            }

            string numbers = "simple " + string.Join(", ", simple) + "; greedy " + string.Join(", ", greedy) + "; casual " + string.Join(", ", casual.Select(c => c.ToString("0.0")));
            Assert.That(simple.Sum(), Is.InRange(BudgetSimple.Min, BudgetSimple.Max), numbers);
            Assert.That(casual.Sum(), Is.LessThanOrEqualTo(BudgetCasual), numbers);
            Assert.That(greedy.Sum(), Is.LessThanOrEqualTo(simple.Sum()), numbers);
            Assert.That(simple.Skip(1).All(n => n >= simple[0]), Is.True, "the first stage is the easiest: " + numbers);
            Assert.That(simple.Max(), Is.LessThanOrEqualTo(BudgetStage), numbers);
        }

        /// <summary>
        /// The balance's bounds (tools/slingshot-physics, 2026-12-13: simple 29, greedy 24, a new player's bot about 37 over 40
        /// seeds, 4.9 to 7.5 a stage): the simple bot's total, the casual bot's mean total over the test's four seeds, one
        /// stage's most for the simple bot. Physics is chaotic, so the bounds leave room; the starting 25 acorns and the test
        /// button's 10 carry a new player through about four of the six tables.
        /// </summary>
        private static readonly (int Min, int Max) BudgetSimple = (22, 42);

        private const double BudgetCasual = 46;

        private const int BudgetStage = 10;

        [Test]
        public void TheDots_AreWhereTheAcornFlies()
        {
            // Into the empty sky over an empty table: the acorn's body follows the aim's dotted arc.
            var game = On("       ", "      a");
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
            (float vx, float vy) = SlingshotPhysicsBot.Simple(game);
            Assert.That(game.Fire(X, Y, vx, vy), Is.True);
            Assert.That(game.Acorns, Is.EqualTo(SlingshotGame.StartAcorns - 1));
            Assert.That(game.Fire(X, Y, 0f, 10f), Is.False, "no second shot while one plays");
            game.RunShot();
            while (game.Acorns > 0 && !game.StageCleared)
            {
                (vx, vy) = SlingshotPhysicsBot.Simple(game);
                game.Fire(X, Y, vx, vy);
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
        public void TheWorld_LiesOverThePagesTable()
        {
            Assert.That((SlingshotPhysicsLook.PouchX, SlingshotPhysicsLook.PouchY), Is.EqualTo((SlingshotPhysicsGame.PouchX, SlingshotPhysicsGame.PouchY)));
            Assert.That((SlingshotPhysicsLook.TableWidth, SlingshotPhysicsLook.TableOverhang, SlingshotPhysicsLook.TableThickness, SlingshotPhysicsLook.FloorY),
                Is.EqualTo((SlingshotPhysicsGame.TableWidth, SlingshotPhysicsGame.TableOverhang, SlingshotPhysicsGame.TableThickness, SlingshotPhysicsGame.FloorY)));
            foreach ((float w, float h) in new[] { (1080f, 2340f), (1080f, 1920f), (1536f, 2048f) })
            {
                SlingshotRegions r = SlingshotPhysicsLook.Page(new Box(0f, 0f, w, h), 1f);
                (float px, float py) = SlingshotLook.Pouch(r.Sling, 0f);
                Assert.That(SlingshotPhysicsLook.ToWorld(r, px, py).X, Is.EqualTo(SlingshotPhysicsGame.PouchX).Within(1e-3f), "the slingshot is drawn over the world's pouch");
                Assert.That(SlingshotPhysicsLook.ToWorld(r, px, py).Y, Is.EqualTo(SlingshotPhysicsGame.PouchY).Within(1e-3f));
                (float tx, float ty) = SlingshotPhysicsLook.ToScreen(r, 0f, 0f);
                Assert.That(tx, Is.EqualTo(r.Shelves.Left).Within(1e-3f));
                Assert.That(ty, Is.EqualTo(r.Planks[0].Top).Within(1e-3f), "the table's top is the world's y = 0");
                Assert.That(r.Planks[0].Height, Is.EqualTo(SlingshotPhysicsGame.TableThickness * r.Cell).Within(1e-2f));
                Assert.That(r.Sling.Bottom, Is.EqualTo(SlingshotPhysicsLook.Floor(r)).Within(1e-2f), "the slingshot stands on the floor");
                Assert.That(r.Hero.Top, Is.GreaterThanOrEqualTo(r.Planks[0].Bottom), "Twig stands under the table");
                Assert.That(r.Reward.Top, Is.GreaterThanOrEqualTo(r.Planks[0].Bottom), "the reward stands under the table");
                Assert.That(r.Hero.Right, Is.LessThan(r.Sling.Left), "Twig beside the slingshot");
                Assert.That(r.Reward.Left, Is.GreaterThan(r.Sling.Right), "the reward beside it");
                Assert.That(r.Shelves.Top, Is.GreaterThanOrEqualTo(r.Acorns.Bottom), "the sky under the acorns");
                Assert.That(r.Planks[0].Left, Is.GreaterThanOrEqualTo(0f));
                Assert.That(r.Planks[0].Right, Is.LessThanOrEqualTo(w));
            }

            // A full pull launches at the fastest speed, the opposite way.
            SlingshotRegions page = SlingshotPhysicsLook.Page(new Box(0f, 0f, 1080f, 2340f), 1f);
            (float ox, float oy) = SlingshotPhysicsLook.Pouch(page);
            (float fx, float fy) = SlingshotPhysicsLook.ToScreen(page, ox + 3f, oy - 3f);
            var pull = SlingshotPhysicsLook.Pull(page, fx, fy, SlingshotPhysicsGame.MaxSpeed);
            Assert.That(pull.Shoots, Is.True);
            Assert.That(pull.Strength, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(Math.Sqrt((pull.Vx * pull.Vx) + (pull.Vy * pull.Vy)), Is.EqualTo(SlingshotPhysicsGame.MaxSpeed).Within(1e-3));
            Assert.That(pull.Vx, Is.LessThan(0f));
            Assert.That(pull.Vy, Is.GreaterThan(0f));
        }

        [Test]
        public void TheShake_AndTheCombo_ComeAndGo()
        {
            Assert.That(SlingshotPhysicsLook.Shake(new[] { (1f, 2f, 1f) }, 1.05f), Is.EqualTo((0f, 0f)), "a light knock does not shake");
            (float dx, float dy) = SlingshotPhysicsLook.Shake(new[] { (1f, 12f, 1f) }, 1.01f);
            Assert.That(Math.Abs(dx) + Math.Abs(dy), Is.GreaterThan(0f).And.LessThanOrEqualTo(SlingshotPhysicsLook.ShakeCells * 2f));
            Assert.That(SlingshotPhysicsLook.Shake(new[] { (1f, 12f, 1f) }, 1f + SlingshotPhysicsLook.ShakeSeconds + 0.01f), Is.EqualTo((0f, 0f)), "it dies away");
            Assert.That(SlingshotPhysicsLook.Combo(0f).Scale, Is.LessThan(1f));
            Assert.That(SlingshotPhysicsLook.Combo(0.3f).Alpha, Is.EqualTo(1f));
            Assert.That(SlingshotPhysicsLook.Combo(SlingshotPhysicsLook.ComboSeconds + 0.01f).Alpha, Is.EqualTo(0f));
        }
    }
}
#endif
