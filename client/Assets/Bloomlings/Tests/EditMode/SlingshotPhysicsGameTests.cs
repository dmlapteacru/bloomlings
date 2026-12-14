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
    /// Twig's Slingshot with physics, the owner's comparison prototype of 2026-12-13 on one table, the acorn striking where
    /// it is aimed (the owner's videos): the same shots on the same build give the same table bit for bit, whatever the frame
    /// rate; every item is classed by its strength, its fall and its break, the scaffolding unbreakable and no target; every
    /// stage stands still when placed; a strike throws the stack over its point; every shot ends within its cap with
    /// everything still and nothing nudged; and the bots clear every stage on the acorn budget.
    /// </summary>
    public class SlingshotPhysicsGameTests
    {
        /// <summary>A one-stage game on its own rows (top row first, seven columns).</summary>
        private static SlingshotPhysicsGame On(params string[] rows) =>
            new SlingshotPhysicsGame(new[] { new PhysicsStage(rows, SlingshotGame.Stages[0]) });

        /// <summary>One strike at the item's middle, played to its end.</summary>
        private static void ShootAt(SlingshotPhysicsGame game, PhysicsItem item) => Shoot(game, (item.X, item.Y));

        private static void Shoot(SlingshotPhysicsGame game, (float X, float Y) point)
        {
            game.AddAcorns(1);
            Assert.That(game.FireAt(point.X, point.Y), Is.True);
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

                (float x, float y) = SlingshotPhysicsBot.Simple(a);
                a.AddAcorns(1);
                b.AddAcorns(1);
                Assert.That(a.FireAt(x, y), Is.True);
                Assert.That(b.FireAt(x, y), Is.True);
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
                (float x, float y) = SlingshotPhysicsBot.Simple(slow);
                slow.FireAt(x, y);
                uneven.FireAt(x, y);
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
        public void TheWait_BeforeAShot_NeverChangesTheResult()
        {
            // The rules count whole steps, never the float clock: a player who waits 10 s, or between shots, gets the same table
            // (the review of 2026-12-13 found a cooldown and the shot's end flipping with the clock's size).
            var now = new SlingshotPhysicsGame();
            var later = new SlingshotPhysicsGame();
            later.Advance(10.37f);
            for (int shot = 0; shot < 6 && !now.StageCleared; shot++)
            {
                (float x, float y) = SlingshotPhysicsBot.Simple(now);
                Assert.That(now.FireAt(x, y), Is.True);
                Assert.That(later.FireAt(x, y), Is.True);
                while (now.Busy)
                {
                    now.Advance(1f / 60f);
                }

                while (later.Busy)
                {
                    later.Advance(1f / 30f);
                }

                later.Advance(2.9f + shot);
                Assert.That(State(later), Is.EqualTo(State(now)), "after shot " + shot);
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
        public void TheTwentyItems_AreClassedByTheirMaterial_TheirFall_AndTheirEnd()
        {
            // The owner's twenty of 2026-12-14 (plan §4.6): four classes read from the material, at most two hits, no counters.
            Assert.That(PhysicsItems.All.Count, Is.EqualTo(20));
            Assert.That(PhysicsItems.All.Select(s => s.Kind), Is.EqualTo(Enum.GetValues(typeof(PhysicsItemKind)).Cast<PhysicsItemKind>()), "one spec a kind, in order");
            Assert.That(PhysicsItems.All.Select(s => s.Code).Distinct().Count(), Is.EqualTo(PhysicsItems.All.Count), "one code a kind");
            foreach (PhysicsItemSpec spec in PhysicsItems.All)
            {
                Assert.That(PhysicsItems.ByCode(spec.Code), Is.SameAs(spec));
                Assert.That(spec.Width, Is.GreaterThan(0f).And.LessThanOrEqualTo(1f), spec.Kind.ToString());
                Assert.That(spec.Height, Is.GreaterThan(0f).And.LessThanOrEqualTo(1.3f), spec.Kind.ToString());
                switch (spec.Class)
                {
                    case PhysicsClass.Pops:
                        Assert.That(spec.Hits, Is.EqualTo(1), spec.Kind + ": pops at one hit");
                        Assert.That(spec.Break, Is.AnyOf(PhysicsBreak.Shatter, PhysicsBreak.Splat), spec.Kind.ToString());
                        break;
                    case PhysicsClass.Cracks:
                        Assert.That(spec.Hits, Is.EqualTo(2), spec.Kind + ": cracks first, breaks at the second");
                        Assert.That(spec.Break, Is.AnyOf(PhysicsBreak.Crumble, PhysicsBreak.Splinter), spec.Kind.ToString());
                        break;
                    default:
                        Assert.That(spec.Breakable, Is.False, spec.Kind + ": never breaks, it has to be knocked off");
                        Assert.That(float.IsPositiveInfinity(spec.Threshold), Is.True, spec.Kind + ": knocks never hurt it");
                        break;
                }

                Assert.That(spec.Hits, Is.LessThanOrEqualTo(2), spec.Kind + ": at most two hits");
                if (spec.Shape == PhysicsShape.Circle)
                {
                    Assert.That(spec.AngularDamping, Is.GreaterThanOrEqualTo(1f), spec.Kind + ": a round thing rolls to a stop");
                }

                if (spec.Fall == PhysicsFall.Tippy && spec.Shape != PhysicsShape.Spout && spec.Shape != PhysicsShape.House && spec.Shape != PhysicsShape.Boot)
                {
                    // (The compound shapes tip by their shape: the can onto its spout, the house under its roof, the boot backwards.)
                    Assert.That(spec.Height, Is.GreaterThan(spec.Width), spec.Kind + ": a tippy item is tall and narrow");
                }
            }

            Assert.That(PhysicsItems.All.Count(s => s.Class == PhysicsClass.Pops), Is.EqualTo(6));
            Assert.That(PhysicsItems.All.Count(s => s.Class == PhysicsClass.Cracks), Is.EqualTo(6));
            Assert.That(PhysicsItems.All.Count(s => s.Class == PhysicsClass.Shoves), Is.EqualTo(5));
            Assert.That(PhysicsItems.All.Count(s => s.Class == PhysicsClass.Moss), Is.EqualTo(3));
            Assert.That(PhysicsItems.Of(PhysicsItemKind.Can).Breakable, Is.False, "tin cans are knocked off, never broken (the owner)");

            // Thresholds rise from glass to wood; the mossy stone is the densest.
            float Th(PhysicsMaterial m) => PhysicsItems.ThresholdOf(m);
            Assert.That(Th(PhysicsMaterial.Glass), Is.LessThan(Th(PhysicsMaterial.Clay)));
            Assert.That(Th(PhysicsMaterial.Porcelain), Is.LessThan(Th(PhysicsMaterial.Clay)));
            Assert.That(Th(PhysicsMaterial.Fruit), Is.LessThan(Th(PhysicsMaterial.Clay)));
            Assert.That(Th(PhysicsMaterial.Clay), Is.LessThan(Th(PhysicsMaterial.Wood)));
            Assert.That(PhysicsItems.Of(PhysicsItemKind.Boulder).Density, Is.EqualTo(PhysicsItems.All.Max(s => s.Density)));

            // A fall from a jar's height onto the table is faster than glass's threshold: glass breaks when it falls.
            float fall = (float)Math.Sqrt(2.0 * SlingshotPhysicsGame.Gravity * PhysicsItems.Of(PhysicsItemKind.Jar).Height * 0.5);
            Assert.That(fall, Is.GreaterThan(Th(PhysicsMaterial.Glass)));
        }

        [Test]
        public void EveryShape_BuildsItsBody()
        {
            // Every kind on two tables: the compound shapes (bottle, birdhouse, watering can, boot) build their bodies.
            var one = On("bnlsvhm", "gucwrpa", "#######", "|.ty.|o");
            var two = On("=======", "g.....g");
            var kinds = one.Items.Concat(two.Items).Select(i => i.Kind).Distinct().ToList();
            Assert.That(kinds, Is.EquivalentTo(Enum.GetValues(typeof(PhysicsItemKind)).Cast<PhysicsItemKind>()));
            foreach (PhysicsItem item in one.Items.Concat(two.Items))
            {
                Assert.That(item.Body.Mass, Is.GreaterThan(0.05f), item.Kind.ToString());
            }
        }

        [Test]
        public void TheRows_StackItemsOnEachOther_AndAPlankSpansItsRun()
        {
            List<PhysicsPlacement> slab = PhysicsItems.Place(new[] { "## ##  " });
            Assert.That(slab.Count, Is.EqualTo(2), "a run of # is one slab");
            Assert.That(slab[0].Width, Is.EqualTo(2f - (2f * PhysicsItems.PlankInset)).Within(1e-5f));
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
        public void TheAcorn_StrikesAfterItsFlight_AndTheTableWaitsForIt()
        {
            var game = On("       ", "   g   ");
            PhysicsItem jar = game.Items.Single();
            float x = jar.X, y = jar.Y;
            Assert.That(game.FireAt(x, y), Is.True);
            Assert.That(game.Strike, Is.Not.Null);
            Assert.That(game.Strike!.Value.Struck, Is.False);
            int steps = (int)Math.Floor((SlingshotPhysicsGame.FlightSeconds / SlingshotPhysicsGame.Step) - 1f);
            for (int i = 0; i < steps; i++)
            {
                game.Advance(SlingshotPhysicsGame.Step);
            }

            Assert.That(game.Strike!.Value.Struck, Is.False, "still in the air");
            Assert.That((jar.X, jar.Y, game.Hits.Count), Is.EqualTo((x, y, 0)), "the table waits for the acorn");
            game.Advance(SlingshotPhysicsGame.Step * 2f);
            Assert.That(game.Strike!.Value.Struck, Is.True);
            Assert.That(game.StruckId, Is.EqualTo(jar.Id));
            Assert.That(game.Hits.First().Cause, Is.EqualTo(PhysicsBreakCause.Acorn));
        }

        [Test]
        public void TheStrike_FindsTheItemUnderThePoint_OrMisses()
        {
            var game = On("       ", " g   w ");
            PhysicsItem jar = game.Items[0], crate = game.Items[1];
            Assert.That(game.ItemAt(jar.X, jar.Y), Is.SameAs(jar));
            Assert.That(game.ItemAt(crate.X + (crate.Width * 0.45f), crate.Y), Is.SameAs(crate), "on its side");
            Assert.That(game.ItemAt(crate.X + (crate.Width / 2f) + (SlingshotPhysicsGame.StrikeReach * 0.5f), crate.Y), Is.SameAs(crate), "just off its side");
            Assert.That(game.ItemAt(3.5f, 2f), Is.Null, "thin air");
            Shoot(game, (3.5f, 3f));
            Assert.That(game.StruckId, Is.EqualTo(-1));
            Assert.That(game.Hits.Where(h => h.Cause == PhysicsBreakCause.Acorn), Is.Empty, "a miss takes no hit");
        }

        [Test]
        public void TheMossyStone_NeverBreaks_AndTheTableIsClearOnlyWhenEmpty()
        {
            // The goal is an empty table (the owner, 2026-12-14): the stage is clear only when the mossy stone is gone too, and
            // only a fall takes it away.
            var game = On("       ", "      o");
            Assert.That(game.StageCleared, Is.False);
            PhysicsItem boulder = game.Items.Single();
            for (int i = 0; i < 6 && !game.StageCleared; i++)
            {
                Shoot(game, (boulder.X - (boulder.Width * 0.4f), boulder.Y));
                Assert.That(game.Hits.Where(h => h.Kind == PhysicsItemKind.Boulder && h.Broke).All(h => h.Cause == PhysicsBreakCause.Fall), Is.True, "only a fall takes the stone away");
            }

            Assert.That(game.StageCleared, Is.True, "a few strikes on its inner side push the boulder off the table's end");
        }

        [Test]
        public void APop_PushesNothing_AndWhatStoodOnItFalls()
        {
            // A jar between two cups and under a plate: the strike pops it where it stands. Nothing round it is pushed (no blast,
            // no burst: the owner's word of 2026-12-14); the cups stay put, the plate drops.
            var game = On("...p...", "..ugu..");
            PhysicsItem jar = game.Items.First(i => i.Kind == PhysicsItemKind.Jar);
            PhysicsItem[] cups = game.Items.Where(i => i.Kind == PhysicsItemKind.Cup).ToArray();
            var at = cups.Select(c => (c.X, c.Y)).ToArray();
            ShootAt(game, jar);
            Assert.That(game.Hits.First().Id, Is.EqualTo(jar.Id));
            Assert.That(game.Items, Has.No.Member(jar));
            for (int i = 0; i < cups.Length; i++)
            {
                Assert.That(game.Items, Has.Member(cups[i]), "the cups are not blown away");
                Assert.That(Math.Abs(cups[i].X - at[i].X), Is.LessThan(0.15f), "the cups barely move");
            }
        }

        [Test]
        public void ACrate_CracksAtTheFirstHit_AndBreaksAtTheSecond()
        {
            var game = On("       ", "   w   ");
            PhysicsItem crate = game.Items.Single();
            ShootAt(game, crate);
            Assert.That(game.Hits.Count(h => h.Id == crate.Id && h.Cause == PhysicsBreakCause.Acorn), Is.EqualTo(1));
            if (game.Items.Contains(crate))
            {
                Assert.That(crate.Hp, Is.EqualTo(1), "cracked");
                ShootAt(game, crate);
            }

            Assert.That(game.StageCleared, Is.True, "broken at the second hit, or knocked off");
        }

        [Test]
        public void APop_DropsTheTowerOverIt_AndTheFallBreaksIt()
        {
            // Three jars stacked: the acorn pops the bottom one, the two over it drop onto the table and break.
            var game = On(" g     ", " g     ", " g     ");
            PhysicsItem bottom = game.Items.OrderBy(i => i.Y).First();
            ShootAt(game, bottom);
            Assert.That(game.Hits.First().Id, Is.EqualTo(bottom.Id));
            Assert.That(game.Hits.Count(h => h.Broke), Is.EqualTo(3));
            Assert.That(game.StageCleared, Is.True);
        }

        [Test]
        public void ATinCan_NeverBreaks_ItIsKnockedOffTheTable()
        {
            // The owner: "tin cans, do not break them, let them fly off the table".
            var game = On("       ", "      t");
            PhysicsItem can = game.Items.Single();
            for (int i = 0; i < 4 && !game.StageCleared; i++)
            {
                Shoot(game, (can.X - (can.Width * 0.4f), can.Y));
                Assert.That(game.Hits.Where(h => h.Id == can.Id && h.Broke).All(h => h.Cause == PhysicsBreakCause.Fall), Is.True, "only a fall takes it away");
                Assert.That(!game.Items.Contains(can) || can.Hp == 1, Is.True, "never damaged while it is on the table");
            }

            Assert.That(can.Struck, Is.GreaterThanOrEqualTo(1));
            Assert.That(game.StageCleared, Is.True, "struck on its inner side, it flies off the table's end");
        }

        [Test]
        public void EveryShot_EndsWithinItsCap_WithEverythingStill_AndNothingNudged()
        {
            int cap = (int)Math.Ceiling((SlingshotPhysicsGame.FlightSeconds + SlingshotPhysicsGame.HardCapSeconds) / SlingshotPhysicsGame.Step) + 2;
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

                // Random points over the table: most strike something, some miss.
                float x = -0.3f + ((float)random.NextDouble() * (SlingshotPhysicsGame.TableWidth + 0.6f));
                float y = (float)random.NextDouble() * 4f;
                int before = game.Steps;
                var standing = game.Items.ToList();
                Shoot(game, (x, y));
                Assert.That(game.Steps - before, Is.LessThanOrEqualTo(cap), "shot " + shot);
                Assert.That(game.Busy, Is.False);
                Assert.That(game.Items.All(i => !i.Moving && i.Vx == 0f && i.Vy == 0f), Is.True, "shot " + shot + ": everything stands still after it");
                Assert.That(game.Items.All(i => i.Hp > 0 && i.Y > SlingshotPhysicsGame.FloorY), Is.True);
                Assert.That(game.Hits.Where(h => !PhysicsItems.Of(h.Kind).Breakable && h.Broke).All(h => h.Cause == PhysicsBreakCause.Fall), Is.True, "what never breaks only leaves by falling");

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
        /// The balance's bounds (tools/slingshot-physics, 2026-12-14, the "edges" stages, every item off the table: simple 23,
        /// greedy 20, a new player's bot about 35 over 40 seeds and 34.8 over the test's four, 5.0 to 6.6 a stage): the simple
        /// bot's total, the casual bot's mean total over the test's four seeds, one stage's most for the simple bot (5). Physics
        /// is chaotic, so the bounds leave room; the starting 25 acorns carry a new player through about four of the six tables,
        /// the test button's 10 through the last.
        /// </summary>
        private static readonly (int Min, int Max) BudgetSimple = (16, 30);

        private const double BudgetCasual = 40;

        private const int BudgetStage = 7;

        [Test]
        public void NoAcorn_NoShot_AndOneAcornAShot()
        {
            var game = new SlingshotPhysicsGame();
            Assert.That(game.Acorns, Is.EqualTo(SlingshotGame.StartAcorns));
            (float x, float y) = SlingshotPhysicsBot.Simple(game);
            Assert.That(game.FireAt(x, y), Is.True);
            Assert.That(game.Acorns, Is.EqualTo(SlingshotGame.StartAcorns - 1));
            Assert.That(game.FireAt(x, y), Is.False, "no second shot while one plays");
            game.RunShot();
            while (game.Acorns > 0 && !game.StageCleared)
            {
                (x, y) = SlingshotPhysicsBot.Simple(game);
                game.FireAt(x, y);
                game.RunShot();
            }

            if (!game.StageCleared)
            {
                Assert.That(game.FireAt(x, y), Is.False, "no acorn, no shot");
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

            // A pull aims the opposite way into the scene, a full one over the tallest stage; the finger point for a target
            // aims at it.
            SlingshotRegions page = SlingshotPhysicsLook.Page(new Box(0f, 0f, 1080f, 2340f), 1f);
            (float ox, float oy) = SlingshotPhysicsLook.Pouch(page);
            (float fx, float fy) = SlingshotPhysicsLook.ToScreen(page, ox + 3f, oy - 3f);
            var pull = SlingshotPhysicsLook.Pull(page, fx, fy);
            Assert.That(pull.Shoots, Is.True);
            Assert.That(pull.Strength, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(pull.TargetX, Is.LessThan(ox));
            Assert.That(pull.TargetY, Is.GreaterThan(0f));
            (float gx, float gy) = SlingshotPhysicsLook.FingerFor(page, 1.5f, 2f);
            var aimed = SlingshotPhysicsLook.Pull(page, gx, gy);
            Assert.That((aimed.TargetX, aimed.TargetY), Is.EqualTo((1.5f, 2f)).Using<(float, float)>((a, b) => Math.Abs(a.Item1 - b.Item1) < 1e-3f && Math.Abs(a.Item2 - b.Item2) < 1e-3f ? 0 : 1));
            Assert.That(aimed.Shoots, Is.True);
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
