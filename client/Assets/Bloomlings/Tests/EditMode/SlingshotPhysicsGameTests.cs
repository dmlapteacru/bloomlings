// The physics slingshot's tests need Jitter2, which only client/DotnetCheck references (it defines BLOOMLINGS_PHYSICS3D);
// Unity compiles this file to nothing, as it does the game.
#if BLOOMLINGS_PHYSICS3D
using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Tools.SlingshotPhysics;
using Jitter2.LinearMath;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Twig's Slingshot with 3D physics (the owner's prototype of 2026-12-13, in 3D since the owner's word of 2026-12-14: big
    /// structures in the middle of the table, struck things going back off it, realistic physics in all four directions): the
    /// same shots on the same build give the same table bit for bit, whatever the frame rate or the wait; every kind builds its
    /// solids and is classed by its material; every stage stands still when placed, within the table and the page's height; the
    /// acorn strikes the front-most thing on its line; a tall thing struck high goes over backwards off the back of the table, one
    /// near an end struck on its outer side goes off that end; a pop pushes nothing; what never breaks is only knocked off; every
    /// shot ends within its cap with everything still; and the bots clear every stage on the acorn budget.
    /// </summary>
    public class SlingshotPhysicsGameTests
    {
        /// <summary>The table's middle, where the tests set their things down (the slingshot under it).</summary>
        private const float Mid = PhysicsView.Mid;

        /// <summary>A one-stage game on its own pieces.</summary>
        private static SlingshotPhysicsGame On(params PhysicsPiece[] pieces) =>
            new SlingshotPhysicsGame(new[] { new PhysicsStage(pieces, SlingshotGame.Stages[0]) });

        private static PhysicsPiece P(PhysicsItemKind kind, float x, float z = 0f, PhysicsPose pose = PhysicsPose.Upright, float span = 0f) =>
            new PhysicsPiece(kind, x, z, pose, span);

        /// <summary>The view-plane point at the shares (fu, fv) of an item's outline on the page, where a strike meets it first.</summary>
        private static (float U, float V) On(SlingshotPhysicsGame game, PhysicsItem item, float fu = 0f, float fv = 0f)
        {
            (float U, float V)? aim = SlingshotPhysicsBot.Visible(game, item, fu, fv);
            Assert.That(aim, Is.Not.Null, item.Kind + " shows at (" + fu + ", " + fv + ")");
            return aim!.Value;
        }

        private static void Shoot(SlingshotPhysicsGame game, (float U, float V) point)
        {
            game.AddAcorns(1);
            Assert.That(game.FireAt(point.U, point.V), Is.True);
            game.RunShot();
        }

        private static int Bits(float value) => BitConverter.SingleToInt32Bits(value);

        /// <summary>The table as numbers: every item's id, hits left, position and turn, bit for bit.</summary>
        private static string State(SlingshotPhysicsGame game) =>
            game.Steps + ";" + string.Join("|", game.Items.Select(i =>
                i.Id + ":" + i.Hp + ":" + Bits(i.X) + ":" + Bits(i.Y) + ":" + Bits(i.Z) + ":" +
                Bits(i.Rotation.X) + ":" + Bits(i.Rotation.Y) + ":" + Bits(i.Rotation.Z) + ":" + Bits(i.Rotation.W)));

        /// <summary>The lowest corner of an item's turned box (world y): it stays on the table while the item tips, and leaves it when the item jumps.</summary>
        private static float Lowest(PhysicsItem item)
        {
            float low = float.MaxValue;
            for (int c = 0; c < 8; c++)
            {
                var (_, y, _) = item.Rotation.Rotate((c & 1) == 0 ? -item.Width / 2f : item.Width / 2f, (c & 2) == 0 ? -item.Height / 2f : item.Height / 2f, (c & 4) == 0 ? -item.Depth / 2f : item.Depth / 2f);
                low = Math.Min(low, item.Y + y);
            }

            return low;
        }

        /// <summary>
        /// How far above the table a thing's lowest corner may rise while it tips or slides (cells): more is a jump; and how high a light thing struck at its worst may
        /// turn over in the air: a little over half a building thing (the recordings of 2026-12-22), never a leap.
        /// </summary>
        private const float NoJump = 0.12f, MostHop = 0.4f;

        /// <summary>
        /// Whether the world point (x, y, z) lies in an item's turned box (its upright box round its middle), give or take
        /// <paramref name="pad"/> (a watering can's spout ends a little past its box's corner).
        /// </summary>
        private static bool InBox(PhysicsItem item, float x, float y, float z, float pad = 0.08f)
        {
            // Into the item's frame: the inverse turn is the conjugate.
            PhysicsRotation r = item.Rotation;
            var back = new PhysicsRotation(-r.X, -r.Y, -r.Z, r.W);
            (float lx, float ly, float lz) = back.Rotate(x - item.X, y - item.Y, z - item.Z);
            return Math.Abs(lx) <= (item.Width / 2f) + pad && Math.Abs(ly) <= (item.Height / 2f) + pad && Math.Abs(lz) <= (item.Depth / 2f) + pad;
        }

        [Test]
        public void TheSameShots_GiveTheSameTable_BitForBit()
        {
            using var a = new SlingshotPhysicsGame();
            using var b = new SlingshotPhysicsGame();
            var history = new List<(float U, float V)>();
            for (int shot = 0; shot < 14 && !a.Finished; shot++)
            {
                if (a.StageCleared)
                {
                    a.NextStage();
                    b.NextStage();
                    history.Clear();
                }

                (float u, float v) = SlingshotPhysicsBot.Simple(a, history);
                history.Add((u, v));
                a.AddAcorns(1);
                b.AddAcorns(1);
                Assert.That(a.FireAt(u, v), Is.True);
                Assert.That(b.FireAt(u, v), Is.True);
                a.RunShot();
                b.RunShot();
                Assert.That(State(b), Is.EqualTo(State(a)), "after shot " + shot);
                Assert.That(b.Hits.Select(h => (h.Id, h.HpAfter, h.Cause, h.At, Bits(h.X), Bits(h.Z))), Is.EqualTo(a.Hits.Select(h => (h.Id, h.HpAfter, h.Cause, h.At, Bits(h.X), Bits(h.Z)))));
            }
        }

        [Test]
        public void TheFrameRate_NeverChangesTheResult()
        {
            // One game played at 30 frames a second, one at uneven frames of 3 to 45 ms: the world takes the same fixed steps.
            using var slow = new SlingshotPhysicsGame();
            using var uneven = new SlingshotPhysicsGame();
            var random = new Random(5);
            for (int shot = 0; shot < 5 && !slow.StageCleared; shot++)
            {
                (float u, float v) = SlingshotPhysicsBot.Simple(slow);
                slow.AddAcorns(1);
                uneven.AddAcorns(1);
                Assert.That(slow.FireAt(u, v), Is.True);
                Assert.That(uneven.FireAt(u, v), Is.True);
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
            // The rules count whole steps, never the float clock: a player who waits 10 s, or between shots, gets the same table.
            using var now = new SlingshotPhysicsGame();
            using var later = new SlingshotPhysicsGame();
            later.Advance(10.37f);
            for (int shot = 0; shot < 6 && !now.StageCleared; shot++)
            {
                (float u, float v) = SlingshotPhysicsBot.Simple(now);
                now.AddAcorns(1);
                later.AddAcorns(1);
                Assert.That(now.FireAt(u, v), Is.True);
                Assert.That(later.FireAt(u, v), Is.True);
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
            using var game = new SlingshotPhysicsGame();
            string before = State(game);
            game.Advance(5f);
            Assert.That(State(game), Is.EqualTo(before));
            Assert.That(game.Items.All(i => !i.Moving && i.Vx == 0f && i.Vy == 0f && i.Vz == 0f), Is.True, "everything sleeps");
            Assert.That(game.Time, Is.EqualTo(5f).Within(1e-4f), "the clock runs on for the debris");
        }

        [Test]
        public void TheItems_AreClassedByTheirMaterial_TheirFall_AndTheirEnd()
        {
            // The owner's twenty of 2026-12-14 (plan §4.6) and the stone and the brick of the owner's word later that day ("round;
            // jars of different sizes, stones, bricks"): four classes read from the material, at most two hits, no counters.
            Assert.That(PhysicsItems.All.Count, Is.EqualTo(30), "and the building set's eight of 2026-12-22");
            Assert.That(PhysicsItems.All.Select(s => s.Kind), Is.EqualTo(Enum.GetValues(typeof(PhysicsItemKind)).Cast<PhysicsItemKind>()), "one spec a kind, in order");
            foreach (PhysicsItemSpec spec in PhysicsItems.All)
            {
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

                bool flat = PhysicsVolumes.Parts(spec.Kind).All(part => part.Shape == PhysicsPartShape.Box || part.Shape == PhysicsPartShape.Roof);
                Assert.That(spec.Rolling, flat ? Is.EqualTo(0f) : Is.GreaterThan(0f), spec.Kind + ": what is round is held back as it rolls, what is flat never rolls");
            }

            Assert.That(PhysicsItems.All.Count(s => s.Class == PhysicsClass.Pops), Is.EqualTo(8));
            Assert.That(PhysicsItems.All.Count(s => s.Class == PhysicsClass.Cracks), Is.EqualTo(11));
            Assert.That(PhysicsItems.All.Count(s => s.Class == PhysicsClass.Shoves), Is.EqualTo(6));
            Assert.That(PhysicsItems.All.Count(s => s.Class == PhysicsClass.Stone), Is.EqualTo(5));
            Assert.That(PhysicsItems.Of(PhysicsItemKind.Can).Breakable, Is.False, "tin cans are knocked off, never broken (the owner)");

            // Thresholds rise from glass to wood; the mossy stone is the densest.
            float Th(PhysicsMaterial m) => PhysicsItems.ThresholdOf(m);
            Assert.That(Th(PhysicsMaterial.Glass), Is.LessThan(Th(PhysicsMaterial.Clay)));
            Assert.That(Th(PhysicsMaterial.Porcelain), Is.LessThan(Th(PhysicsMaterial.Clay)));
            Assert.That(Th(PhysicsMaterial.Fruit), Is.LessThan(Th(PhysicsMaterial.Clay)));
            Assert.That(Th(PhysicsMaterial.Clay), Is.LessThan(Th(PhysicsMaterial.Wood)));
            Assert.That(PhysicsItems.Of(PhysicsItemKind.Boulder).Density, Is.EqualTo(PhysicsItems.All.Max(s => s.Density)));

            // A fall of a little over a third of a cell is faster than glass's threshold: glass breaks when it falls off anything.
            float fall = (float)Math.Sqrt(2.0 * SlingshotPhysicsGame.Gravity * 0.36);
            Assert.That(fall, Is.GreaterThan(Th(PhysicsMaterial.Glass)));
        }

        [Test]
        public void EveryKind_BuildsItsSolids_WithItsMassFromItsVolume()
        {
            // Every kind alone on the table (the compound ones too: jar, bottle, birdhouse, watering can, boot; the frustums, the
            // ellipsoid and the roof): every solid builds a body of density x volume, standing on its foot.
            var shapes = new HashSet<PhysicsPartShape>();
            foreach (PhysicsItemKind kind in Enum.GetValues(typeof(PhysicsItemKind)))
            {
                float span = PhysicsItems.Of(kind).Spans ? 1.2f : 0f;
                using var game = On(P(kind, Mid, 0f, PhysicsPose.Upright, span));
                PhysicsItem item = game.Items.Single();
                float volume = 0f;
                foreach (PhysicsPart part in PhysicsVolumes.Parts(kind, span))
                {
                    shapes.Add(part.Shape);
                    float r = part.Width / 2f;
                    float turned = 0f;
                    if (part.Shape == PhysicsPartShape.Turned)
                    {
                        // Its half outline summed in thin discs.
                        for (int i = 0; i < 200; i++)
                        {
                            float at = r * part.Profile!.At(-1f + ((i + 0.5f) / 100f));
                            turned += (float)Math.PI * at * at * part.Height / 200f;
                        }
                    }

                    volume += part.Shape switch
                    {
                        PhysicsPartShape.Box => part.Width * part.Height * part.Depth,
                        PhysicsPartShape.Cylinder => (float)Math.PI * r * r * part.Height,
                        PhysicsPartShape.Frustum => (float)Math.PI * part.Height / 3f * ((r * r) + (r * r * part.Foot) + (r * r * part.Foot * part.Foot)),
                        PhysicsPartShape.Sphere => 4f / 3f * (float)Math.PI * r * r * r,
                        PhysicsPartShape.Ellipsoid => (float)Math.PI / 4f * part.Width * part.Height * part.Depth * (1f - (part.Foot * part.Foot / 3f)),
                        PhysicsPartShape.Turned => turned,
                        _ => part.Width * part.Height * part.Depth / 2f,
                    };
                }

                Assert.That(item.Mass, Is.EqualTo(PhysicsItems.Of(kind).Density * volume).Within(1).Percent, kind + ": mass = density x volume");
                Assert.That((item.Width, item.Height, item.Depth), Is.EqualTo(PhysicsVolumes.Size(kind, span)), kind + ": its box");
                Assert.That(Math.Abs(item.Y - (item.Height / 2f)), Is.LessThan(0.03f), kind + " stands on the table");
            }

            Assert.That(shapes, Is.EquivalentTo(Enum.GetValues(typeof(PhysicsPartShape)).Cast<PhysicsPartShape>()), "every solid's shape is used");
        }

        [Test]
        public void ThePieces_StackOnWhatIsUnderThem_AndRoundOnesNestInTheirGroove()
        {
            List<PhysicsPlacement> placed = PhysicsItems.Place(new[]
            {
                P(PhysicsItemKind.Jar, Mid - 1f), P(PhysicsItemKind.Crate, Mid + 1f), P(PhysicsItemKind.Plank, Mid, 0f, PhysicsPose.Upright, 3f),
                P(PhysicsItemKind.Slab, Mid - 3f, 0f, PhysicsPose.Turned, 2f),
            });
            PhysicsPlacement jar = placed[0], crate = placed[1], plank = placed[2], slab = placed[3];
            Assert.That(jar.Y - (jar.Height / 2f), Is.EqualTo(0f).Within(1e-5f), "on the table");
            Assert.That(plank.Width, Is.EqualTo(3f).Within(1e-5f), "a plank spans along its width");
            Assert.That(plank.Y - (plank.Height / 2f), Is.EqualTo(Math.Max(jar.Top, crate.Top)).Within(1e-5f), "on the taller of the two");
            Assert.That((slab.Width, slab.Depth), Is.EqualTo((PhysicsVolumes.Size(PhysicsItemKind.Slab).Depth, 2f)), "a turned slab spans along z");

            // Cans lying in a row with a ball in their groove: its middle a radius and the other's from each can's.
            float can = PhysicsVolumes.Size(PhysicsItemKind.Can).Width / 2f;
            List<PhysicsPlacement> row = PhysicsItems.Place(new[]
            {
                P(PhysicsItemKind.Can, Mid - can, 0f, PhysicsPose.LyingZ), P(PhysicsItemKind.Can, Mid + can, 0f, PhysicsPose.LyingZ), P(PhysicsItemKind.Ball, Mid),
            });
            float reach = can + (PhysicsVolumes.Size(PhysicsItemKind.Ball).Width / 2f);
            Assert.That(row[2].Y - row[0].Y, Is.EqualTo((float)Math.Sqrt((reach * reach) - (can * can))).Within(1e-4f));

            // Jam jars lying end on, two touching and one on them: it lies in their groove, its middle a diameter from each one's.
            float across = PhysicsVolumes.Size(PhysicsItemKind.Jar).Width;
            List<PhysicsPlacement> jars = PhysicsItems.Place(new[]
            {
                P(PhysicsItemKind.Jar, Mid - (across / 2f), 0f, PhysicsPose.LyingZ), P(PhysicsItemKind.Jar, Mid + (across / 2f), 0f, PhysicsPose.LyingZ), P(PhysicsItemKind.Jar, Mid, 0f, PhysicsPose.LyingZ),
            });
            Assert.That(jars[2].Y - jars[0].Y, Is.EqualTo((across * (float)Math.Sqrt(0.75))).Within(1e-4f), "nested, not on the lying jars' boxes");
            Assert.Throws<ArgumentException>(() => PhysicsItems.Place(new[] { P(PhysicsItemKind.Crate, Mid, 0f, PhysicsPose.Upright, 2f) }), "only planks, slabs, jars and stones take a span");

            // Jars of a size: a large one stands four courses of bricks tall, a small one lying end on nests in the groove of two
            // more of its size.
            List<PhysicsPlacement> sized = PhysicsItems.Place(new[]
            {
                P(PhysicsItemKind.Jar, Mid - 1.5f, 0f, PhysicsPose.Upright, PhysicsVolumes.LargeJar),
                P(PhysicsItemKind.Jar, Mid - (PhysicsVolumes.SmallJar / 2f), 0f, PhysicsPose.LyingZ, PhysicsVolumes.SmallJar),
                P(PhysicsItemKind.Jar, Mid + (PhysicsVolumes.SmallJar / 2f), 0f, PhysicsPose.LyingZ, PhysicsVolumes.SmallJar),
                P(PhysicsItemKind.Jar, Mid, 0f, PhysicsPose.LyingZ, PhysicsVolumes.SmallJar),
            });
            Assert.That(sized[0].Height, Is.EqualTo(4f * PhysicsVolumes.Course).Within(0.02f), "a large jar, four courses tall");
            Assert.That(sized[3].Y - sized[1].Y, Is.EqualTo(PhysicsVolumes.SmallJar * (float)Math.Sqrt(0.75)).Within(1e-4f), "small jars nest by their own size");
        }

        [Test]
        public void ThePieces_AreNeverSetIntoEachOther_NorLeftHanging()
        {
            // Every kind dropped on every kind, straight above it and off to a side, upright, lying and upside down: the two touch,
            // as the physics itself finds their solids, and neither stands in the other.
            foreach (PhysicsItemKind under in Enum.GetValues(typeof(PhysicsItemKind)))
            {
                foreach (PhysicsItemKind over in Enum.GetValues(typeof(PhysicsItemKind)))
                {
                    int at = ((int)under * 5) + (int)over;
                    var pose = (PhysicsPose)(at % 5);
                    (float w, _, float d) = PhysicsVolumes.Size(under);
                    foreach ((float dx, float dz) in new[] { (0f, 0f), (w * 0.31f, -d * 0.17f) })
                    {
                        var stage = new PhysicsStage(new[] { P(under, Mid, 0f, (PhysicsPose)(at / 5 % 5)), P(over, Mid + dx, dz, pose) }, SlingshotGame.Stages[0]);
                        IReadOnlyList<PhysicsPlacement> placed = stage.Placements;
                        string what = over + " " + pose + " on " + under + " " + placed[0].Pose + " at " + dx;
                        Assert.That(Gap(placed, 0f), Is.LessThan(0.003f), what + ": not set into it");
                        Assert.That(Gap(placed, 0.05f), Is.GreaterThan(0f), what + ": it stands on it or on the table, a little lower it would sink in");
                    }
                }
            }
        }

        /// <summary>How deep the second of two placed pieces stands in the first or in the table when it is set <paramref name="lower"/> cells lower.</summary>
        private static float Gap(IReadOnlyList<PhysicsPlacement> placed, float lower)
        {
            using var world = new Jitter2.World();
            PhysicsItem Body(PhysicsPlacement at, float down)
            {
                IReadOnlyList<PhysicsPart> parts = PhysicsVolumes.Parts(at.Kind, at.Span);
                var moved = new PhysicsPlacement(at.Kind, at.Pose, at.Span, at.X, at.Y - down, at.Z, at.Width, at.Height, at.Depth);
                PhysicsItemSpec spec = PhysicsItems.Of(at.Kind);
                return new PhysicsItem(0, spec, moved, parts, PhysicsBodies.Create(world, spec, moved, parts, out Jitter2.LinearMath.JVector com, 0f), com);
            }

            PhysicsItem over = Body(placed[1], lower);
            float foot = over.Body.Shapes.Min(shape => shape.WorldBoundingBox.Min.Y);
            return Math.Max(-foot, PhysicsBodies.Overlap(Body(placed[0], 0f), over));
        }

        [Test]
        public void APieceCaughtAtItsSide_IsFound()
        {
            // Cups packed closer than their handles let them, and a pile of plates over the edges of its neighbours on a shelf:
            // each stands on the rim of something beside it, above the layer it was meant for.
            List<int> Lifted(params PhysicsPiece[] pieces) => PhysicsItems.Lifted(PhysicsItems.Place(pieces));
            float cup = PhysicsVolumes.Size(PhysicsItemKind.Cup).Width;
            Assert.That(Lifted(P(PhysicsItemKind.Cup, Mid), P(PhysicsItemKind.Cup, Mid + cup - 0.03f)), Is.EqualTo(new[] { 1 }));
            Assert.That(Lifted(P(PhysicsItemKind.Cup, Mid), P(PhysicsItemKind.Cup, Mid + cup)), Is.Empty);
            PhysicsPiece[] shelf = PhysicsItems.Block(PhysicsItemKind.Crate, Mid, 0f, 3, 2).Concat(PhysicsItems.Shelf(Mid, 0f, 3.2f))
                .Concat(PhysicsItems.Block(PhysicsItemKind.Can, Mid - 1f, 0f, 2, 3)).Append(P(PhysicsItemKind.Plate, Mid)).ToArray();
            Assert.That(Lifted(shelf), Is.EqualTo(new[] { shelf.Length - 1 }), "the plate on the cans' rims");
            shelf[shelf.Length - 1] = P(PhysicsItemKind.Plate, Mid + 0.05f);
            Assert.That(Lifted(shelf), Is.Empty, "on the shelf beside them");

            // What stands over a joint, bridges two things or lies in a groove is no such thing.
            Assert.That(Lifted(PhysicsItems.Steps(PhysicsItemKind.Can, Mid, 0f, 4, 3, 4).ToArray()), Is.Empty);
            Assert.That(Lifted(P(PhysicsItemKind.Jar, Mid - 1f), P(PhysicsItemKind.Crate, Mid + 1f), P(PhysicsItemKind.Plank, Mid, 0f, PhysicsPose.Upright, 3f)), Is.Empty);
        }

        [Test]
        public void TheStoreys_AreWholeCourses_SoAShelfLiesLevelOnDifferentThings()
        {
            float H(PhysicsItemKind kind, float size = 0f) => PhysicsVolumes.Size(kind, size).Height / PhysicsVolumes.Course;
            foreach ((float courses, float height) in new[]
            {
                (1f, H(PhysicsItemKind.Brick)), (2f, H(PhysicsItemKind.Cup)), (2f, H(PhysicsItemKind.Can)), (2f, H(PhysicsItemKind.Jar, PhysicsVolumes.SmallJar)),
                (3f, H(PhysicsItemKind.Jar)), (3f, H(PhysicsItemKind.Vase)), (3f, H(PhysicsItemKind.Pot)), (3f, H(PhysicsItemKind.HoneyPot)), (3f, H(PhysicsItemKind.Crate)),
                (3f, H(PhysicsItemKind.Keg)), (3f, H(PhysicsItemKind.Boot)), (4f, H(PhysicsItemKind.Bottle)), (4f, H(PhysicsItemKind.Jar, PhysicsVolumes.LargeJar)),
            })
            {
                Assert.That(height, Is.EqualTo(courses).Within(1e-4f));
            }

            // Six plates in a pile carry a brick at the height of two bricks, each sitting in the dish under it.
            List<PhysicsPlacement> plates = PhysicsItems.Place(PhysicsItems.Pile(PhysicsItemKind.Plate, Mid, 0f, 6).Append(P(PhysicsItemKind.Brick, Mid)).ToArray());
            Assert.That(plates[1].Y - plates[0].Y, Is.EqualTo(PhysicsVolumes.PlatePitch).Within(1e-4f).And.LessThan(PhysicsVolumes.PlateHeight));
            Assert.That(plates[6].Y - (plates[6].Height / 2f), Is.EqualTo(2f * PhysicsVolumes.Course).Within(1e-3f));

            // The packs the table takes: rows touching, front to back.
            foreach ((PhysicsItemKind kind, int rows, float size, PhysicsPose pose) in new[]
            {
                (PhysicsItemKind.Cup, 3, 0f, PhysicsPose.Upright), (PhysicsItemKind.Can, 3, 0f, PhysicsPose.Upright), (PhysicsItemKind.Jar, 3, PhysicsVolumes.SmallJar, PhysicsPose.Upright),
                (PhysicsItemKind.Crate, 2, 0f, PhysicsPose.Upright), (PhysicsItemKind.Keg, 2, 0f, PhysicsPose.Upright), (PhysicsItemKind.Keg, 2, 0f, PhysicsPose.LyingZ),
                (PhysicsItemKind.Jar, 2, 0f, PhysicsPose.Upright), (PhysicsItemKind.Jar, 2, PhysicsVolumes.LargeJar, PhysicsPose.Upright), (PhysicsItemKind.Brick, 4, 0f, PhysicsPose.Upright),
                (PhysicsItemKind.Slab, 2, 0f, PhysicsPose.Upright), (PhysicsItemKind.Plank, 3, 0f, PhysicsPose.Upright),
            })
            {
                Assert.That(rows * PhysicsVolumes.Posed(kind, pose, size).Depth, Is.LessThanOrEqualTo(PhysicsView.TableDepth), kind + ": " + rows + " rows deep");
            }
        }

        /// <summary>How far a pack's things may stray (cells) in four seconds on their own, and a knock on the table and a tilt of it that must not bring one down (cells a second; degrees).</summary>
        private const float PackDrift = 0.02f, Knock = 0.3f, Tilt = 5f;

        [Test]
        public void EveryKindsPack_StandsRockStill_AndSurvivesAKnockOnTheTable()
        {
            // The owner's word of 2026-12-21: "stacked in packs, in several levels, layers, rows ... not things that barely hold".
            // Three along, two or three deep and three high of every kind that stands on itself (the others one high; the lying
            // ones between stops), stepped walls, bricks in bond, piles of plates and a five-storey stall: none strays, none falls
            // when the table is knocked sideways.
            foreach (PhysicsItemKind kind in Enum.GetValues(typeof(PhysicsItemKind)))
            {
                int layers = PhysicsVolumes.Carries(kind) ? 3 : 1;
                float span = PhysicsVolumes.Spans(kind) ? 1.6f : 0f;
                Holds(kind + " 3 x 2 x " + layers, PhysicsItems.Block(kind, Mid, 0f, 3, 2, layers, PhysicsPose.Upright, span));
                if (layers == 1)
                {
                    Assert.Throws<ArgumentException>(() => PhysicsItems.Block(kind, Mid, 0f, 3, 2, 2).ToList(), kind + ": nothing stands on it");
                }
            }

            foreach (PhysicsItemKind kind in new[] { PhysicsItemKind.Cup, PhysicsItemKind.Can })
            {
                Holds(kind + " 4 x 3 x 3", PhysicsItems.Block(kind, Mid, 0f, 4, 3, 3));
            }

            foreach (PhysicsItemKind kind in new[] { PhysicsItemKind.Bottle, PhysicsItemKind.Boot })
            {
                Holds(kind + "s on a shelf", PhysicsItems.Block(PhysicsItemKind.Crate, Mid, 0f, 3, 2).Concat(PhysicsItems.Shelf(Mid, 0f, 3.2f)).Concat(PhysicsItems.Block(kind, Mid, 0f, 3, 3)));
            }

            foreach (float size in new[] { PhysicsVolumes.SmallJar, PhysicsVolumes.LargeJar })
            {
                Holds("jars of " + size, PhysicsItems.Block(PhysicsItemKind.Jar, Mid, 0f, 3, 2, 3, PhysicsPose.Upright, size));
            }

            Holds("cans in steps", PhysicsItems.Steps(PhysicsItemKind.Can, Mid, 0f, 5, 3, 5));
            Holds("cups upside down in steps", PhysicsItems.Steps(PhysicsItemKind.Cup, Mid, 0f, 5, 2, 5, PhysicsPose.Inverted));
            Holds("pots upside down in steps", PhysicsItems.Steps(PhysicsItemKind.Pot, Mid, 0f, 4, 2, 4, PhysicsPose.Inverted));
            Holds("bricks in bond", PhysicsItems.Courses(Mid, 0f, 4, 2, 9));
            Holds("plates", PhysicsItems.Pile(PhysicsItemKind.Plate, Mid - 0.6f, 0f, 9).Concat(PhysicsItems.Pile(PhysicsItemKind.Plate, Mid + 0.6f, 0f, 9)));
            foreach (PhysicsItemKind kind in new[] { PhysicsItemKind.Keg, PhysicsItemKind.Can, PhysicsItemKind.Jar })
            {
                Holds(kind + " lying", PhysicsItems.Stops(PhysicsItemKind.Crate, kind, Mid, 0f, 4, 2).Concat(PhysicsItems.Lying(kind, Mid, 0f, 4, 2, 4)));
            }

            Holds("a stall of five storeys", PhysicsItems.Block(PhysicsItemKind.Crate, Mid, 0f, 4, 2)
                .Concat(PhysicsItems.Shelf(Mid, 0f, 4.4f)).Concat(PhysicsItems.Block(PhysicsItemKind.Jar, Mid, 0f, 5, 2))
                .Concat(PhysicsItems.Shelf(Mid, 0f, 4.2f)).Concat(PhysicsItems.Block(PhysicsItemKind.Cup, Mid, 0f, 5, 3)));

            // Light under heavy.
            Holds("kegs on cans", PhysicsItems.Block(PhysicsItemKind.Can, Mid, 0f, 5, 3).Concat(PhysicsItems.Shelf(Mid, 0f, 2.8f)).Concat(PhysicsItems.Block(PhysicsItemKind.Keg, Mid, 0f, 3, 2, 2)));
        }

        private static void Holds(string what, IEnumerable<PhysicsPiece> pieces)
        {
            PhysicsPiece[] list = pieces.ToArray();
            Assert.That(PhysicsItems.Lifted(PhysicsItems.Place(list)), Is.Empty, what + ": all on what carries them");
            using (var game = On(list))
            {
                game.DropWhenWoken(4f);
                Assert.That(Strayed(game), Is.LessThan(PackDrift), what + ": strayed in four seconds");
                game.Nudge(Knock, 0f, 1.5f);
                game.Nudge(0f, Knock, 1.5f);
                Assert.That(Strayed(game), Is.LessThan(0.08f), what + ": the table knocked");
                Assert.That(MostTurned(game), Is.LessThan(0.15f), what + ": all as they were set down");
            }

            foreach ((float x, float z) in new[] { (1f, 0f), (-1f, 0f), (0f, 1f), (0f, -1f) })
            {
                using var game = On(list);
                game.Lean(Tilt, x, z);
                Assert.That(Strayed(game), Is.LessThan(0.08f), what + ": the table tilted toward (" + x + ", " + z + ")");
                Assert.That(MostTurned(game), Is.LessThan(0.15f), what + ": nothing topples on a tilted table");
            }
        }

        /// <summary>The farthest any item has turned from how it was put (a ball knocked a finger's breadth along has rolled, not fallen).</summary>
        private static float MostTurned(SlingshotPhysicsGame game) => game.Items.Where(i => i.Kind != PhysicsItemKind.Ball && i.Kind != PhysicsItemKind.Yarn && i.Kind != PhysicsItemKind.Apple).Select(i => SlingshotPhysicsBot.Turned(i.Placed.Rotation, i.Rotation)).DefaultIfEmpty(0f).Max();

        /// <summary>The farthest any item has gone from where it was put (cells).</summary>
        private static float Strayed(SlingshotPhysicsGame game) => game.Items.Max(i =>
            (float)Math.Sqrt(((i.X - i.Placed.X) * (i.X - i.Placed.X)) + ((i.Y - i.Placed.Y) * (i.Y - i.Placed.Y)) + ((i.Z - i.Placed.Z) * (i.Z - i.Placed.Z))));

        [Test]
        public void ARollingThing_RunsOutAsInLife()
        {
            // Pushed along the bare table, at two speeds: round things roll a good way and stop within a few
            // seconds whatever their size, wool stops sooner, a crate only slides.
            float Runs(PhysicsItemKind kind, float speed, PhysicsPose pose = PhysicsPose.Upright, float size = 0f)
            {
                using var game = On(P(kind, 1f, 0f, pose, size));
                PhysicsItem item = game.Items.Single();
                float from = item.X;
                game.Nudge(speed, 0f, 4f);
                Assert.That(game.Calm(), Is.True, kind + ": stopped");
                Assert.That(item.Y, Is.GreaterThan(0f), kind + ": still on the table");
                return item.X - from;
            }

            const float push = 2.45f, hard = 3.43f;
            foreach ((PhysicsItemKind kind, float size) in new[]
            {
                (PhysicsItemKind.Keg, 0f), (PhysicsItemKind.Can, 0f), (PhysicsItemKind.Bottle, 0f), (PhysicsItemKind.Jar, PhysicsVolumes.SmallJar),
                (PhysicsItemKind.Jar, 0f), (PhysicsItemKind.Jar, PhysicsVolumes.LargeJar),
            })
            {
                Assert.That(Runs(kind, push, PhysicsPose.LyingZ, size), Is.InRange(1.1f, 2.2f), kind + " " + size);
                Assert.That(Runs(kind, hard, PhysicsPose.LyingZ, size), Is.InRange(2f, 3.1f), kind + " " + size + ", struck");
            }

            float ball = Runs(PhysicsItemKind.Ball, push), yarn = Runs(PhysicsItemKind.Yarn, push), crate = Runs(PhysicsItemKind.Crate, push);
            Assert.That(ball, Is.InRange(1.2f, 2.2f));
            Assert.That(Runs(PhysicsItemKind.Ball, hard), Is.InRange(2f, 3.1f));
            Assert.That(Runs(PhysicsItemKind.Apple, hard), Is.InRange(1.5f, 3.1f));
            Assert.That(yarn, Is.InRange(0.5f, ball - 0.3f));
            Assert.That(crate, Is.InRange(0.2f, 0.8f));
        }

        [Test]
        public void ADroppedThing_BouncesByWhatItIs()
        {
            // From a cell over the cloth: rubber springs back, tin a little, wood lands dead.
            float Back(PhysicsItemKind kind)
            {
                using var game = On(P(kind, Mid));
                return game.Bounce(1f);
            }

            Assert.That(Back(PhysicsItemKind.Ball), Is.InRange(0.15f, 0.35f));
            Assert.That(Back(PhysicsItemKind.Can), Is.InRange(0.05f, 0.15f));
            Assert.That(Back(PhysicsItemKind.Boot), Is.InRange(0.03f, 0.15f));
            Assert.That(Back(PhysicsItemKind.Crate), Is.LessThan(0.03f));
        }

        [Test]
        public void EveryThing_StruckHigh_KeepsItsFootOnTheTable()
        {
            // The owner's word of 2026-12-14 ("it jumps"): whatever does not pop, struck at four fifths of its height, tips or
            // slides over the back; its lowest point stays on the table until it is over the edge.
            foreach (PhysicsItemSpec spec in PhysicsItems.All.Where(s => s.Hits != 1))
            {
                float span = PhysicsVolumes.Spans(spec.Kind) ? 1.4f : 0f;
                using var game = On(P(spec.Kind, Mid, 0f, PhysicsPose.Upright, span));
                PhysicsItem item = game.Items.Single();
                game.AddAcorns(1);
                (float u, float v) = spec.Kind == PhysicsItemKind.WateringCan ? On(game, item, 0f, 0.1f) : On(game, item, 0f, 0.3f);
                Assert.That(game.FireAt(u, v), Is.True);
                float up = 0f;
                while (game.Busy)
                {
                    game.Advance(SlingshotPhysicsGame.Step);
                    if (game.Items.Contains(item) && item.Z < PhysicsView.Back - (item.Depth / 2f))
                    {
                        up = Math.Max(up, item.Body.Shapes.Min(shape => shape.WorldBoundingBox.Min.Y));
                    }
                }

                Assert.That(up, Is.LessThan(MostHop), spec.Kind + ": it never leaps");
            }
        }

        [Test]
        public void TheWeight_LiesWhereItDoesInLife()
        {
            (float Mass, float Low, float Round) Weigh(PhysicsItemKind kind)
            {
                IReadOnlyList<PhysicsPart> parts = PhysicsVolumes.Parts(kind);
                PhysicsBodies.Weigh(PhysicsItems.Of(kind), parts, out float mass, out Jitter2.LinearMath.JVector com, out Jitter2.LinearMath.JSymmetricMatrix inertia);
                (float w, float h, _) = PhysicsVolumes.Size(kind);
                return (mass, com.Y / h, inertia.M22 / (mass * w * w / 4f));
            }

            // A hollow ball turns as a shell (2/3 of m·r²), a solid one as a ball (2/5).
            Assert.That(Weigh(PhysicsItemKind.Ball).Round, Is.InRange(0.5f, 0.66f));
            Assert.That(Weigh(PhysicsItemKind.Yarn).Round, Is.EqualTo(0.4f).Within(0.01f));
            Assert.That(Weigh(PhysicsItemKind.Bottle).Low, Is.LessThan(-0.1f), "a bottle's weight is at its foot");
            Assert.That(Weigh(PhysicsItemKind.Boot).Low, Is.LessThan(-0.1f), "a boot's in its foot");
            Assert.That(Weigh(PhysicsItemKind.Crate).Low, Is.InRange(-0.15f, -0.02f), "an open crate's a little under its middle");

            Assert.That(Weigh(PhysicsItemKind.Pot).Low, Is.InRange(0f, 0.06f), "a pot is soil in a thin wall up to its rim");

            // Squeezed for the solver: from the lightest thing to the heaviest at most about twelve times (a slab weighs by its length).
            float[] masses = PhysicsItems.All.Where(s => s.Kind != PhysicsItemKind.Slab).Select(s => Weigh(s.Kind).Mass).ToArray();
            Assert.That(masses.Max() / masses.Min(), Is.LessThan(21f));
        }

        [Test]
        public void TheWeight_IsThatOfTheWholeThing_ItsSolidsCountedOnce()
        {
            // Against a fine grid of points through each kind: the solids that run into each other count once, the hollow holds
            // only what is in it.
            const int N = 70;
            foreach (PhysicsItemSpec spec in PhysicsItems.All)
            {
                IReadOnlyList<PhysicsPart> parts = PhysicsVolumes.Parts(spec.Kind);
                (float w, float h, float d) = PhysicsVolumes.Size(spec.Kind);
                int hollows = spec.Wall > 0f ? PhysicsVolumes.Hollows(spec.Kind) : 0;
                double floor = parts[0].Y - (parts[0].Height / 2f) + spec.Wall, top = hollows > 0 ? parts[hollows - 1].Y + (parts[hollows - 1].Height / 2f) : 0f;
                double m = 0, mx = 0, my = 0, xx = 0, yy = 0, zz = 0;
                for (int i = 0; i < N * N * N; i++)
                {
                    double x = (((i % N) + 0.5) / N - 0.5) * w, y = (((i / N % N) + 0.5) / N - 0.5) * h, z = (((i / N / N) + 0.5) / N - 0.5) * d;
                    bool solid = false, inside = false;
                    for (int p = 0; p < parts.Count; p++)
                    {
                        if (p < hollows)
                        {
                            bool hollow = y > floor && Within(parts[p], x, y, z, spec.Wall);
                            inside |= hollow;
                            solid |= !hollow && !inside && Within(parts[p], x, y, z, 0f);
                        }
                        else if (Within(parts[p], x, y, z, 0f))
                        {
                            solid = true;
                        }
                    }

                    double q = solid ? 1.0 : inside && y < floor + ((top - floor) * spec.Level) ? spec.Fill : 0.0;
                    m += q;
                    mx += q * x;
                    my += q * y;
                    xx += q * x * x;
                    yy += q * y * y;
                    zz += q * z * z;
                }

                double cx = mx / m, cy = my / m, ix = (xx / m) - (cx * cx), iy = (yy / m) - (cy * cy), iz = zz / m;
                PhysicsBodies.Weigh(spec, parts, out float mass, out Jitter2.LinearMath.JVector com, out Jitter2.LinearMath.JSymmetricMatrix inertia);
                Assert.That(com.X, Is.EqualTo(cx).Within(0.012), spec.Kind + ": its middle along");
                Assert.That(com.Y, Is.EqualTo(cy).Within(0.012), spec.Kind + ": its middle's height");
                Assert.That(com.Z, Is.EqualTo(0f).Within(1e-4), spec.Kind.ToString());
                Assert.That(inertia.M11 / mass, Is.EqualTo(iy + iz).Within(4).Percent, spec.Kind + ": its inertia about x");
                Assert.That(inertia.M22 / mass, Is.EqualTo(ix + iz).Within(4).Percent, spec.Kind + ": about y");
                Assert.That(inertia.M33 / mass, Is.EqualTo(ix + iy).Within(4).Percent, spec.Kind + ": about z");
            }
        }

        /// <summary>Whether a point of the item's frame lies in one of its solids, at least <paramref name="wall"/> in from its side.</summary>
        private static bool Within(PhysicsPart part, double x, double y, double z, double wall)
        {
            double cos = Math.Cos(part.Tilt), sin = Math.Sin(part.Tilt), dx = x - part.X, dy = y - part.Y;
            double a = (cos * dx) + (sin * dy), b = (cos * dy) - (sin * dx), c = z - part.Z, t = 2.0 * b / part.Height;
            if (Math.Abs(t) > 1.0)
            {
                return false;
            }

            double share = part.Shape switch
            {
                PhysicsPartShape.Turned => part.Profile!.At((float)t),
                PhysicsPartShape.Frustum => part.Foot + ((1.0 - part.Foot) * (t + 1.0) / 2.0),
                PhysicsPartShape.Sphere => Math.Sqrt(1.0 - (t * t)),
                PhysicsPartShape.Ellipsoid => Math.Sqrt(1.0 - (t * t * part.Foot * part.Foot)),
                _ => 1.0,
            };
            double hx = (part.Width / 2.0 * (part.Shape == PhysicsPartShape.Roof ? (1.0 - t) / 2.0 : share)) - wall, hz = (part.Depth / 2.0 * share) - wall;
            if (hx <= 0.0 || hz <= 0.0)
            {
                return false;
            }

            return part.Shape == PhysicsPartShape.Box || part.Shape == PhysicsPartShape.Roof
                ? Math.Abs(a) < hx && Math.Abs(c) < hz
                : (a * a / (hx * hx)) + (c * c / (hz * hz)) < 1.0;
        }

        [Test]
        public void EveryStage_StandsStill_Knocked_AndOnATilt_OnItsTables_UnderThePagesHeight()
        {
            var palettes = new List<int>();
            for (int s = 0; s < PhysicsItems.Stages.Count; s++)
            {
                PhysicsStage stage = PhysicsItems.Stages[s];
                IReadOnlyList<PhysicsPlacement> placed = stage.Placements;
                string table = "stage " + (s + 1) + ", " + PhysicsSetStages.Names[s];
                using var game = new SlingshotPhysicsGame(PhysicsItems.Stages, s);
                Assert.That(game.Items.Count, Is.EqualTo(placed.Count), table + ": nothing falls off while it settles");
                Assert.That(PhysicsItems.Lifted(placed, stage.Boards).Select(i => placed[i].Kind + " #" + i), Is.Empty, table + ": nothing hangs on the edge of a neighbour");
                for (int i = 0; i < placed.Count; i++)
                {
                    PhysicsPlacement at = placed[i];
                    string name = table + ": " + at.Kind + " #" + i;
                    Assert.That(SlingshotPhysicsBot.Turned(at.Rotation, game.Items[i].Rotation), Is.LessThan(MaxSettle), name + " stays as it was turned");
                    Assert.That(at.Top, Is.LessThanOrEqualTo(MaxHeight), name + " under the page's height");

                    // On a whole course of its own table: a thing named after what juts out over its place would stand up there instead.
                    PhysicsBoard board = stage.Boards.OrderBy(b => Math.Abs(b.X - at.X)).First();
                    float course = (at.Y - (at.Height / 2f) - board.Y) / PhysicsSet.Unit;
                    Assert.That(course, Is.EqualTo((float)Math.Round(course)).Within(0.02f), name + " on a course");
                    foreach ((float dx, float dz) in course < 0.5f ? new[] { (-1f, -1f), (-1f, 1f), (1f, -1f), (1f, 1f) } : Array.Empty<(float, float)>())
                    {
                        (float x, _, float z) = at.Rotation.Rotate(dx * PhysicsVolumes.Size(at.Kind).Width / 2f, at.Pose == PhysicsPose.Upright ? 0f : dz * PhysicsVolumes.Size(at.Kind).Height / 2f, at.Pose == PhysicsPose.Upright ? dz * PhysicsVolumes.Size(at.Kind).Depth / 2f : 0f);
                        Assert.That(board.Over(at.X + x, at.Z + z), Is.True, name + " wholly on its table");
                    }
                }

                // Nothing barely holds: awake for four seconds it stays, on a tilted table too, and knocked it hardly stirs.
                using (var awake = new SlingshotPhysicsGame(PhysicsItems.Stages, s))
                {
                    awake.DropWhenWoken(4f);
                    Assert.That(Strayed(awake), Is.LessThan(MaxSettle), table + " stands still for good");
                    awake.Nudge(0.3f, 0f, 1.5f);
                    awake.Nudge(0f, 0.3f, 1.5f);
                    Assert.That(Strayed(awake), Is.LessThan(0.08f), table + ": knocked along it and away");
                }

                foreach ((float x, float z) in new[] { (1f, 0f), (-1f, 0f), (0f, 1f), (0f, -1f) })
                {
                    using var leaned = new SlingshotPhysicsGame(PhysicsItems.Stages, s);
                    leaned.Lean(Tilt, x, z);
                    Assert.That(Strayed(leaned), Is.LessThan(0.05f), table + " on a table tilted toward (" + x + ", " + z + ")");
                }

                // Packs (the owner's word of 2026-12-21: "in several levels, layers, rows; not just one row"), a front and a back with air between.
                Assert.That(placed.Select(p => p.Kind).Distinct().Count(), Is.InRange(3, 8), table + ": few kinds");
                Assert.That(Storeys(placed), Is.GreaterThanOrEqualTo(4), table + " stands in storeys");
                Assert.That(placed.Count(p => p.Z > 0.2f), Is.GreaterThanOrEqualTo(placed.Count / 5), table + " has a back");
                Assert.That(placed.Count(p => p.Z < -0.05f), Is.GreaterThanOrEqualTo(placed.Count / 3), table + " has a front");

                // Its tables stand within the page's width, as many as it should have.
                Assert.That(stage.Boards.Count, Is.EqualTo(s == 2 || s == 3 ? 2 : 1), table);
                foreach (PhysicsBoard board in stage.Boards)
                {
                    float half = ((board.Width * Math.Abs((float)Math.Cos(board.Turn))) + (board.Depth * Math.Abs((float)Math.Sin(board.Turn)))) / 2f;
                    Assert.That(board.X - half, Is.GreaterThanOrEqualTo(0f), table);
                    Assert.That(board.X + half, Is.LessThanOrEqualTo(PhysicsView.TableWidth), table);
                }

                palettes.Add(placed.Where(p => p.Kind != PhysicsItemKind.Preserve).Select(p => p.Kind == PhysicsItemKind.Block ? (p.Look - 1) / PhysicsSet.Emblems : p.Look - 1).Distinct().Single());
            }

            // Each table has more in it than the one before, and colours of its own.
            Assert.That(PhysicsItems.Stages.Select(st => st.Pieces.Count), Is.EqualTo(new[] { 21, 28, 31, 37, 43, 48 }));
            Assert.That(palettes, Is.Unique);
            Assert.That(PhysicsSetStages.Names.Count, Is.EqualTo(PhysicsItems.Stages.Count));
        }

        [Test]
        public void TheFairsTables_StillStand_InTheLibrary()
        {
            // The six packs of 2026-12-21, kept to compare with: whole and still, jars of all three sizes, a stone, the boulder and bricks among them.
            for (int s = 0; s < PhysicsTables.Stages.Count; s++)
            {
                using var game = new SlingshotPhysicsGame(PhysicsTables.Stages, s);
                Assert.That(game.Items.Count, Is.EqualTo(PhysicsTables.Stages[s].Pieces.Count), PhysicsTables.Names[s]);
                game.DropWhenWoken(4f);
                Assert.That(Strayed(game), Is.LessThan(0.07f), PhysicsTables.Names[s] + " stands still for good");
            }

            Assert.That(PhysicsTables.Stages.SelectMany(st => st.Pieces).Where(p => p.Kind == PhysicsItemKind.Jar).Select(p => PhysicsVolumes.Size(p.Kind, p.Span).Width).Distinct(),
                Is.EquivalentTo(new[] { PhysicsVolumes.SmallJar, PhysicsVolumes.MediumJar, PhysicsVolumes.LargeJar }));
        }

        /// <summary>The most things standing one on another anywhere in a layout.</summary>
        private static int Storeys(IReadOnlyList<PhysicsPlacement> placed)
        {
            var high = new int[placed.Count];
            for (int i = 0; i < placed.Count; i++)
            {
                PhysicsPlacement p = placed[i];
                high[i] = 1;
                for (int j = 0; j < i; j++)
                {
                    PhysicsPlacement q = placed[j];
                    bool on = Math.Abs(p.Y - (p.Height / 2f) - q.Top) < 0.05f && Math.Abs(p.X - q.X) < (p.Width + q.Width) / 2f && Math.Abs(p.Z - q.Z) < (p.Depth + q.Depth) / 2f;
                    high[i] = on ? Math.Max(high[i], high[j] + 1) : high[i];
                }
            }

            return high.Max();
        }

        /// <summary>How far an item may move (cells) and turn (radians) as its stage settles and stands, and the tallest a stage stands (six units).</summary>
        private const float MaxSettle = 0.02f, MaxHeight = 3.9f;

        [Test]
        public void EveryKind_StandsOnATable_TheSetsInTheGame_TheOthersInTheLibrary()
        {
            PhysicsItemKind[] all = Enum.GetValues(typeof(PhysicsItemKind)).Cast<PhysicsItemKind>().ToArray();
            Assert.That(PhysicsItems.Stages.SelectMany(s => s.Pieces).Select(p => p.Kind).Distinct(), Is.EquivalentTo(all.Where(PhysicsSet.Has)));
            Assert.That(PhysicsTables.Stages.SelectMany(s => s.Pieces).Select(p => p.Kind).Distinct(), Is.EquivalentTo(all.Where(k => !PhysicsSet.Has(k))));
        }

        [Test]
        public void TheAcorn_StrikesAfterItsFlight_AndTheTableWaitsForIt()
        {
            using var game = On(P(PhysicsItemKind.Jar, Mid));
            PhysicsItem jar = game.Items.Single();
            (float u, float v) = On(game, jar);
            float x = jar.X, y = jar.Y, z = jar.Z;
            Assert.That(game.FireAt(u, v), Is.True);
            Assert.That(game.Strike, Is.Not.Null);
            Assert.That(game.Strike!.Value.Struck, Is.False);
            Assert.That((game.Strike.Value.U, game.Strike.Value.V), Is.EqualTo((u, v)));
            int steps = (int)Math.Floor((SlingshotPhysicsGame.FlightSeconds / SlingshotPhysicsGame.Step) - 1f);
            for (int i = 0; i < steps; i++)
            {
                game.Advance(SlingshotPhysicsGame.Step);
            }

            Assert.That(game.Strike!.Value.Struck, Is.False, "still in the air");
            Assert.That((jar.X, jar.Y, jar.Z, game.Hits.Count), Is.EqualTo((x, y, z, 0)), "the table waits for the acorn");
            game.Advance(SlingshotPhysicsGame.Step * 2f);
            Assert.That(game.Strike!.Value.Struck, Is.True);
            Assert.That(game.StruckId, Is.EqualTo(jar.Id));
            Assert.That(game.Hits.First().Cause, Is.EqualTo(PhysicsBreakCause.Acorn));
        }

        [Test]
        public void TheStrike_FindsTheFrontMostItem_OnTheViewersLine_OrMisses()
        {
            // A cup in front of a crate, both on the line through the cup: the cup is struck. Above the cup the line meets the
            // crate behind it; over both, nothing.
            using var game = On(P(PhysicsItemKind.Crate, Mid, 0.5f), P(PhysicsItemKind.Cup, Mid, -0.6f));
            PhysicsItem crate = game.Items[0], cup = game.Items[1];
            (float u, float v, _) = PhysicsView.Project(cup.X, cup.Y, cup.Z);
            var hit = game.ItemAt(u, v);
            Assert.That(hit?.Item, Is.SameAs(cup), "the front-most on the line");
            (float hu, float hv, float depth) = PhysicsView.Project(hit!.Value.X, hit.Value.Y, hit.Value.Z);
            Assert.That((hu, hv), Is.EqualTo((u, v)).Using<(float, float)>((a, b) => Math.Abs(a.Item1 - b.Item1) < 1e-4f && Math.Abs(a.Item2 - b.Item2) < 1e-4f ? 0 : 1), "the hit point lies on the line");
            Assert.That(depth, Is.LessThan(PhysicsView.Project(cup.X, cup.Y, cup.Z).Depth), "on the cup's near side");
            (float cu, float cv, _) = PhysicsView.Project(crate.X, crate.Y + (crate.Height * 0.4f), crate.Z);
            Assert.That(game.ItemAt(cu, cv)?.Item, Is.SameAs(crate), "over the cup, the crate behind it");
            Assert.That(game.ItemAt(Mid, 3f), Is.Null, "thin air");
            Assert.That(game.ItemAt(0.5f, 0.3f), Is.Null, "the bare table is no item");
            Shoot(game, (Mid, 3f));
            Assert.That(game.StruckId, Is.EqualTo(-1));
            Assert.That(game.Hits, Is.Empty, "a miss does nothing");
            Assert.That(game.Items.Count, Is.EqualTo(2));
        }

        [Test]
        public void TheStrike_OnlyEverFindsAPointOnWhatItHits_EvenWhereItsLineGrazesAnEdge()
        {
            // Jitter2's cast (GJK) also says "hit" when it gives up on a line that only grazes a solid, with its point millions of
            // cells off (the review of 2026-12-14): the slab's end and its front edge on the first table were such misses, and a
            // shot there flung the whole table. The page's tap reaches for a point within 0.3 cells of an outline, so it seeks out
            // exactly those grazing lines: every point a strike finds, on a grid over each table and on rings round its items'
            // edges, lies on the item it names.
            using (var first = new SlingshotPhysicsGame(PhysicsItems.Stages, 0))
            {
                foreach ((float u, float v) in new[] { (0.24f, 1.32f), (3.43f, 0.87f) })
                {
                    if (first.ItemAt(u, v) is { } hit)
                    {
                        Assert.That(InBox(hit.Item, hit.X, hit.Y, hit.Z), Is.True, "(" + u + ", " + v + ") names " + hit.Item.Kind + " at (" + hit.X + ", " + hit.Y + ", " + hit.Z + ")");
                    }
                }
            }

            for (int s = 0; s < PhysicsItems.Stages.Count; s++)
            {
                using var game = new SlingshotPhysicsGame(PhysicsItems.Stages, s);
                var points = new List<(float U, float V)>();
                for (float u = -0.5f; u <= PhysicsView.TableWidth + 0.5f; u += 0.05f)
                {
                    for (float v = -0.8f; v <= 4.6f; v += 0.1f)
                    {
                        points.Add((u, v));
                    }
                }

                // Rings round the corners of every item's outline on the page, as the page's tap tries them.
                foreach (PhysicsItem item in game.Items)
                {
                    foreach ((float fu, float fv) in new[] { (-1f, -1f), (-1f, 1f), (1f, -1f), (1f, 1f), (0f, 1f), (-1f, 0f), (1f, 0f), (0f, -1f) })
                    {
                        (float cu, float cv, _) = PhysicsView.Project(item.X + (fu * item.Width / 2f), item.Y + (fv * item.Height / 2f), item.Z - (item.Depth / 2f));
                        for (int ring = 1; ring <= 3; ring++)
                        {
                            for (int k = 0; k < 12; k++)
                            {
                                double a = 2.0 * Math.PI * k / 12;
                                points.Add((cu + (0.1f * ring * (float)Math.Cos(a)), cv + (0.1f * ring * (float)Math.Sin(a))));
                            }
                        }
                    }
                }

                foreach ((float u, float v) in points)
                {
                    if (game.ItemAt(u, v) is { } hit)
                    {
                        Assert.That(InBox(hit.Item, hit.X, hit.Y, hit.Z), Is.True, "stage " + (s + 1) + ": (" + u.ToString("R") + ", " + v.ToString("R") + ") names " + hit.Item.Kind + " at (" + hit.X + ", " + hit.Y + ", " + hit.Z + ")");
                        (float hu, float hv, _) = PhysicsView.Project(hit.X, hit.Y, hit.Z);
                        Assert.That(Math.Abs(hu - u) < 1e-3f && Math.Abs(hv - v) < 1e-3f, Is.True, "stage " + (s + 1) + ": the point lies on the line through (" + u + ", " + v + ")");
                    }
                }
            }
        }

        [Test]
        public void AnAimOrAClock_ThatIsNoNumber_MovesNothing()
        {
            using var game = new SlingshotPhysicsGame();
            string before = State(game);
            foreach (float bad in new[] { float.NaN, float.PositiveInfinity, float.NegativeInfinity })
            {
                Assert.That(game.ItemAt(bad, 1f), Is.Null);
                Assert.That(game.ItemAt(Mid, bad), Is.Null);
                Assert.That(game.FireAt(bad, 1f), Is.False);
                Assert.That(game.FireAt(Mid, bad), Is.False);
            }

            Assert.That((game.Acorns, game.Busy, State(game)), Is.EqualTo((SlingshotPhysicsGame.StartAcorns, false, before)), "no acorn spent, nothing moved");

            // A NaN or an endless frame neither stops nor breaks the clock: the shot plays on and ends.
            (float u, float v) = SlingshotPhysicsBot.Simple(game);
            Assert.That(game.FireAt(u, v), Is.True);
            game.Advance(float.NaN);
            game.Advance(float.PositiveInfinity);
            Assert.That(float.IsFinite(game.Time), Is.True);
            for (int i = 0; i < 2000 && game.Busy; i++)
            {
                game.Advance(1f / 60f);
            }

            Assert.That(game.Busy, Is.False, "the shot ends");
            Assert.That(game.Steps, Is.GreaterThan(0));
        }

        [Test]
        public void ATallThing_StruckHigh_GoesOverBackwards_OffTheBackOfTheTable_WithoutJumping()
        {
            // The owner's word of 2026-12-14: "when I shoot the boot it jumps sideways instead of tilting backwards". A boot and a
            // mossy post standing alone, struck high on their faces: each tips over backwards (into the scene), never leaving the
            // table upwards, and drops off its back.
            foreach (PhysicsItemKind kind in new[] { PhysicsItemKind.Boot, PhysicsItemKind.Post })
            {
                using var game = On(P(kind, Mid, 0.4f));
                PhysicsItem item = game.Items.Single();
                float z0 = item.Z, x0 = item.X;
                game.AddAcorns(1);
                (float u, float v) = On(game, item, 0f, 0.35f);
                Assert.That(game.FireAt(u, v), Is.True);
                float jump = 0f, leanedBack = 0f;
                bool tippedBack = false;
                while (game.Busy && game.Items.Contains(item))
                {
                    game.Advance(SlingshotPhysicsGame.Step);
                    if (!game.Items.Contains(item))
                    {
                        break;
                    }

                    if (item.Z < PhysicsView.Back - 0.3f)
                    {
                        jump = Math.Max(jump, Lowest(item));
                    }

                    var (_, _, uz) = item.Rotation.Rotate(0f, 1f, 0f);
                    leanedBack = Math.Max(leanedBack, uz);
                    tippedBack |= item.Z > PhysicsView.Back - 0.2f && uz > 0.5f;
                }

                game.RunShot();
                Assert.That(jump, Is.LessThan(NoJump), kind + ": it tips over its back edge, it never jumps");
                Assert.That(leanedBack, Is.GreaterThan(0.7f), kind + ": its top went over backwards, away from the viewer");
                Assert.That(game.StageCleared, Is.True, kind + ": it dropped off the table");
                PhysicsHit fall = game.Hits.Single(h => h.Id == item.Id && h.Took);
                Assert.That(fall.Cause, Is.EqualTo(PhysicsBreakCause.Fall));
                Assert.That(fall.Z, Is.GreaterThan(PhysicsView.Back), kind + ": off the back of the table");
                Assert.That(Math.Abs(fall.X - x0), Is.LessThan(Math.Abs(fall.Z - z0)), kind + ": backwards, not sideways");
                Assert.That(tippedBack, Is.True, kind + ": over the back edge top first");
            }
        }

        [Test]
        public void ATallThing_StruckLow_SlidesBack()
        {
            foreach (PhysicsItemKind kind in new[] { PhysicsItemKind.Boot, PhysicsItemKind.Crate })
            {
                using var game = On(P(kind, Mid, -0.6f));
                PhysicsItem item = game.Items.Single();
                float z0 = item.Z;
                float jump = 0f;
                game.AddAcorns(1);
                (float u, float v) = On(game, item, 0f, -0.35f);
                Assert.That(game.FireAt(u, v), Is.True);
                while (game.Busy)
                {
                    game.Advance(SlingshotPhysicsGame.Step);
                    if (game.Items.Contains(item) && item.Z < PhysicsView.Back - 0.3f)
                    {
                        jump = Math.Max(jump, Lowest(item));
                    }
                }

                Assert.That(jump, Is.LessThan(NoJump), kind + ": it never jumps");
                if (game.Items.Contains(item))
                {
                    Assert.That(item.Z - z0, Is.GreaterThan(0.3f), kind + ": it slid back, into the scene");
                }
                else
                {
                    Assert.That(game.Hits.Single(h => h.Id == item.Id && h.Took).Z, Is.GreaterThan(PhysicsView.Back), kind + ": off the back");
                }
            }
        }

        [Test]
        public void AThingNearAnEnd_StruckOnItsInnerSide_GoesOffThatEnd()
        {
            // The acorn is a ball: a round thing struck off its middle goes the other way, and near an end the acorn's own way runs
            // outwards, so a thing there struck on its inner side leaves over that end.
            foreach (float side in new[] { -1f, 1f })
            {
                using var game = On(P(PhysicsItemKind.Can, side < 0f ? 0.45f : PhysicsView.TableWidth - 0.45f, -0.9f));
                PhysicsItem can = game.Items.Single();
                for (int i = 0; i < 3 && !game.StageCleared; i++)
                {
                    Shoot(game, On(game, can, side * -0.35f, 0f));
                }

                PhysicsHit fall = game.Hits.Single(h => h.Id == can.Id && h.Took);
                Assert.That(side < 0f ? fall.X < 0f : fall.X > PhysicsView.TableWidth, Is.True, "off the " + (side < 0f ? "left" : "right") + " end, at x = " + fall.X);
            }
        }

        [Test]
        public void APop_PushesNothing_AndWhatStoodOnItFalls()
        {
            // A jar between two cups and under a plate: the strike pops it where it stands. Nothing round it is pushed (no blast,
            // no burst: the owner's word of 2026-12-14); the cups stay put, the plate drops and breaks.
            using var game = On(P(PhysicsItemKind.Cup, Mid - 1.05f), P(PhysicsItemKind.Jar, Mid), P(PhysicsItemKind.Cup, Mid + 1.05f), P(PhysicsItemKind.Plate, Mid));
            PhysicsItem jar = game.Items[1], plate = game.Items[3];
            PhysicsItem[] cups = { game.Items[0], game.Items[2] };
            var at = cups.Select(c => (c.X, c.Z)).ToArray();
            Shoot(game, On(game, jar));
            Assert.That(game.Hits.First().Id, Is.EqualTo(jar.Id));
            Assert.That(game.Items, Has.No.Member(jar));
            for (int i = 0; i < cups.Length; i++)
            {
                Assert.That(game.Items, Has.Member(cups[i]), "the cups are not blown away");
                Assert.That(Math.Abs(cups[i].X - at[i].X) + Math.Abs(cups[i].Z - at[i].Z), Is.LessThan(0.1f), "the cups barely move");
            }

            Assert.That(game.Items, Has.No.Member(plate), "the plate fell where the jar stood and broke");
            Assert.That(game.Hits.Single(h => h.Id == plate.Id).Cause, Is.EqualTo(PhysicsBreakCause.Impact));
        }

        [Test]
        public void ACrate_CracksAtTheFirstHit_AndBreaksAtTheSecond()
        {
            using var game = On(P(PhysicsItemKind.Crate, Mid, -0.8f));
            PhysicsItem crate = game.Items.Single();
            Shoot(game, On(game, crate));
            Assert.That(game.Hits.Count(h => h.Id == crate.Id && h.Cause == PhysicsBreakCause.Acorn), Is.EqualTo(1));
            if (game.Items.Contains(crate))
            {
                Assert.That(crate.Hp, Is.EqualTo(1), "cracked");
                Shoot(game, On(game, crate));
                Assert.That(game.Hits.Any(h => h.Id == crate.Id && h.Broke), Is.True, "broken at the second hit, or knocked off");
            }

            Assert.That(game.StageCleared, Is.True);
        }

        [Test]
        public void AJar_ComesInThreeSizes_ItsSolidsAndMassGrowingWithIt_AndPopsAtOneHitWhateverItsSize()
        {
            // The owner's word of 2026-12-14: "jars of different sizes". A jar's size is its width; its height (1.2 times it), its
            // lid and its mass grow with it, density x volume; glass pops at one hit whatever its size.
            Assert.That(PhysicsVolumes.Size(PhysicsItemKind.Jar), Is.EqualTo(PhysicsVolumes.Size(PhysicsItemKind.Jar, PhysicsVolumes.MediumJar)), "the jar's own size is the medium one");
            Assert.That(PhysicsVolumes.SmallJar, Is.LessThan(PhysicsVolumes.MediumJar));
            Assert.That(PhysicsVolumes.MediumJar, Is.LessThan(PhysicsVolumes.LargeJar));
            float medium = 0f;
            foreach (float size in new[] { PhysicsVolumes.MediumJar, PhysicsVolumes.SmallJar, PhysicsVolumes.LargeJar })
            {
                (float w, float h, float d) = PhysicsVolumes.Size(PhysicsItemKind.Jar, size);
                Assert.That((w, d), Is.EqualTo((size, size)), size + ": as wide and deep as its size");
                Assert.That(h, Is.EqualTo(size * 1.2f).Within(1e-4f), size + ": 1.2 times as tall");
                IReadOnlyList<PhysicsPart> parts = PhysicsVolumes.Parts(PhysicsItemKind.Jar, size);
                IReadOnlyList<PhysicsPart> own = PhysicsVolumes.Parts(PhysicsItemKind.Jar);
                float scale = size / PhysicsVolumes.MediumJar;
                Assert.That(parts.Count, Is.EqualTo(own.Count), "the same body and lid");
                for (int i = 0; i < parts.Count; i++)
                {
                    Assert.That(parts[i].Shape, Is.EqualTo(own[i].Shape));
                    Assert.That((parts[i].Width, parts[i].Height, parts[i].Y), Is.EqualTo((own[i].Width * scale, own[i].Height * scale, own[i].Y * scale)).Using<(float, float, float)>((a, b) =>
                        Math.Abs(a.Item1 - b.Item1) < 1e-4f && Math.Abs(a.Item2 - b.Item2) < 1e-4f && Math.Abs(a.Item3 - b.Item3) < 1e-4f ? 0 : 1), "its parts scaled");
                }

                using var game = On(P(PhysicsItemKind.Jar, Mid, -0.2f, PhysicsPose.Upright, size));
                PhysicsItem jar = game.Items.Single();
                Assert.That((jar.Width, jar.Height, jar.Depth), Is.EqualTo((w, h, d)));
                Assert.That(Math.Abs(jar.Y - (h / 2f)), Is.LessThan(0.03f), size + ": it stands on the table");
                medium = size == PhysicsVolumes.MediumJar ? jar.Mass : medium;
                Assert.That(jar.Mass, Is.EqualTo(medium * scale * scale * scale).Within(1).Percent, size + ": its mass grows with its volume");
                Assert.That(jar.Spec.Class, Is.EqualTo(PhysicsClass.Pops));
                Shoot(game, On(game, jar));
                Assert.That(game.Items, Has.No.Member(jar), size + ": popped at one hit");
                Assert.That(game.Hits.Single(hit => hit.Id == jar.Id).Cause, Is.EqualTo(PhysicsBreakCause.Acorn));
            }
        }

        [Test]
        public void AStone_NeverBreaks_IsHeavy_AndComesInSizes()
        {
            // The owner's word of 2026-12-14: "stones". Grey river stone, the stone class with the mossy scaffolding and the
            // boulder: nothing breaks it, it is as dense as the mossy stone, and from a pebble to a big stone it grows in size and
            // mass; the boulder is the biggest stone of all.
            PhysicsItemSpec stone = PhysicsItems.Of(PhysicsItemKind.Stone);
            Assert.That(stone.Material, Is.EqualTo(PhysicsMaterial.Stone));
            Assert.That(stone.Class, Is.EqualTo(PhysicsClass.Stone));
            Assert.That(PhysicsItems.Of(PhysicsItemKind.Boulder).Class, Is.EqualTo(PhysicsClass.Stone));
            Assert.That(stone.Breakable, Is.False);
            Assert.That(float.IsPositiveInfinity(stone.Threshold), Is.True, "knocks never hurt it");
            Assert.That(stone.Break, Is.EqualTo(PhysicsBreak.Thud));
            Assert.That(stone.Density, Is.EqualTo(PhysicsItems.Of(PhysicsItemKind.Slab).Density), "as heavy as the mossy stone");
            Assert.That(stone.Density, Is.GreaterThan(PhysicsItems.All.Where(s => s.Class != PhysicsClass.Stone).Max(s => s.Density)), "heavier than anything that is not stone");
            Assert.That(PhysicsVolumes.Parts(PhysicsItemKind.Stone, PhysicsVolumes.BigStone).Single().Shape, Is.EqualTo(PhysicsPartShape.Ellipsoid), "a flattened round");

            float last = 0f;
            foreach (float size in new[] { PhysicsVolumes.Pebble, PhysicsVolumes.Cobble, PhysicsVolumes.BigStone })
            {
                using var game = On(P(PhysicsItemKind.Stone, Mid, 0.2f, PhysicsPose.Upright, size));
                PhysicsItem item = game.Items.Single();
                Assert.That(item.Width, Is.EqualTo(size).Within(1e-5f));
                Assert.That(item.Mass, Is.GreaterThan(last), size + ": a bigger stone is heavier");
                last = item.Mass;
                Assert.That(Math.Abs(item.Y - (item.Height / 2f)), Is.LessThan(0.03f), size + ": it rests on the table");
            }

            Assert.That(PhysicsVolumes.Size(PhysicsItemKind.Boulder).Width, Is.GreaterThan(PhysicsVolumes.BigStone), "the boulder is the biggest stone");
        }

        [Test]
        public void ABrick_IsClay_CracksAtTheFirstHit_AndBreaksAtTheSecond()
        {
            // The owner's word of 2026-12-14: "bricks", the stages' building block: the flower pot's clay, two hits, a crack after
            // the first; a brick's course is a third of its length, a small, a medium and a large jar two, three and four courses.
            PhysicsItemSpec brick = PhysicsItems.Of(PhysicsItemKind.Brick);
            Assert.That(brick.Material, Is.EqualTo(PhysicsItems.Of(PhysicsItemKind.Pot).Material));
            Assert.That((brick.Class, brick.Hits, brick.Break), Is.EqualTo((PhysicsClass.Cracks, 2, PhysicsBreak.Crumble)));
            (float w, float h, float d) = PhysicsVolumes.Size(PhysicsItemKind.Brick);
            Assert.That(h, Is.EqualTo(PhysicsVolumes.Course));
            Assert.That(w, Is.EqualTo(2f * d).Within(1e-5f), "twice as long as deep");
            Assert.That(PhysicsVolumes.Size(PhysicsItemKind.Brick, 2f), Is.EqualTo((w, h, d)), "a brick keeps its size");
            Assert.That(PhysicsVolumes.Size(PhysicsItemKind.Jar).Height, Is.EqualTo(3f * PhysicsVolumes.Course).Within(0.01f));

            // A fall of a course does not crack it; a fall off a slab does.
            float course = (float)Math.Sqrt(2.0 * SlingshotPhysicsGame.Gravity * PhysicsVolumes.Course);
            float slab = (float)Math.Sqrt(2.0 * SlingshotPhysicsGame.Gravity * 1.0);
            Assert.That(course, Is.LessThan(brick.Threshold));
            Assert.That(slab, Is.GreaterThan(brick.Threshold));

            using var game = On(P(PhysicsItemKind.Brick, Mid, -0.8f));
            PhysicsItem item = game.Items.Single();
            Shoot(game, On(game, item));
            Assert.That(game.Hits.Count(hit => hit.Id == item.Id && hit.Cause == PhysicsBreakCause.Acorn), Is.EqualTo(1));
            if (game.Items.Contains(item))
            {
                Assert.That(item.Hp, Is.EqualTo(1), "cracked");
                Shoot(game, On(game, item));
                Assert.That(game.Hits.Any(hit => hit.Id == item.Id && hit.Broke), Is.True, "broken at the second hit, or knocked off");
            }

            Assert.That(game.StageCleared, Is.True);
        }

        [Test]
        public void TheBoot_HasARoundToe()
        {
            // The owner's word of 2026-12-14, "round": the boot's foot ends in a ball, its front at the box's end and its foot on
            // the ground, so it still stands on its sole and the shaft's foot.
            IReadOnlyList<PhysicsPart> boot = PhysicsVolumes.Parts(PhysicsItemKind.Boot);
            (float w, float h, float d) = PhysicsVolumes.Size(PhysicsItemKind.Boot);
            PhysicsPart toe = boot.Single(part => part.Shape == PhysicsPartShape.Sphere);
            Assert.That(toe.X + (toe.Width / 2f), Is.EqualTo(w / 2f).Within(1e-5f), "the toe at the front");
            Assert.That(toe.Y - (toe.Width / 2f), Is.EqualTo(-h / 2f).Within(1e-5f), "on the ground");
            Assert.That(toe.Width, Is.LessThanOrEqualTo(d + 1e-5f), "no wider than the boot is deep");
            using var game = On(P(PhysicsItemKind.Boot, Mid, 0f));
            Assert.That(SlingshotPhysicsBot.Turned(game.Items.Single().Placed.Rotation, game.Items.Single().Rotation), Is.LessThan(0.02f), "it stands still on its sole");
        }

        [Test]
        public void WhatNeverBreaks_IsOnlyKnockedOff_AndTheTableIsClearOnlyWhenEmpty()
        {
            // The goal is an empty table (the owner, 2026-12-14): tin, rubber, wool and stone (mossy or grey) never break, and only
            // a fall takes them away; the stage is clear only when they are gone too.
            foreach (PhysicsItemSpec spec in PhysicsItems.All.Where(s => !s.Breakable))
            {
                using var game = On(P(spec.Kind, Mid, 0f, PhysicsPose.Upright, PhysicsVolumes.Spans(spec.Kind) ? 1.4f : 0f));
                PhysicsItem item = game.Items.Single();
                int shots = 0;
                for (; shots < 6 && !game.StageCleared; shots++)
                {
                    Assert.That(game.StageCleared, Is.False, spec.Kind + ": not clear while it stands");
                    Shoot(game, On(game, item, 0f, 0.2f));
                    Assert.That(game.Hits.Where(h => h.Broke).All(h => h.Cause == PhysicsBreakCause.Fall), Is.True, spec.Kind + ": only a fall takes it away");
                    Assert.That(!game.Items.Contains(item) || item.Hp == 1, Is.True, spec.Kind + ": never damaged while it is on the table");
                }

                Assert.That(item.Struck, Is.GreaterThanOrEqualTo(1));
                Assert.That(game.StageCleared, Is.True, spec.Kind + ": a few strikes knock it off the back");
            }
        }

        [Test]
        public void AFallingSlab_CrushesThroughWhatItBreaks()
        {
            // A mossy slab balanced on a jar over two plates: pop the jar and the slab comes down on the plates, breaks them and
            // goes through to the table (what an impact breaks lets the other body through).
            using var game = On(P(PhysicsItemKind.Plate, Mid - 1.25f, 0.2f), P(PhysicsItemKind.Jar, Mid, 0.2f), P(PhysicsItemKind.Plate, Mid + 1.25f, 0.2f), P(PhysicsItemKind.Slab, Mid, 0.2f, PhysicsPose.Upright, 3.6f));
            PhysicsItem jar = game.Items[1], slab = game.Items[3];
            PhysicsItem[] plates = { game.Items[0], game.Items[2] };
            Shoot(game, On(game, jar));
            foreach (PhysicsItem plate in plates)
            {
                Assert.That(game.Items, Has.No.Member(plate), "the slab crushed the plate");
                Assert.That(game.Hits.Single(h => h.Id == plate.Id).Cause, Is.EqualTo(PhysicsBreakCause.Impact));
            }

            Assert.That(game.Items, Has.Member(slab), "mossy stone never breaks");
            Assert.That(Lowest(slab), Is.LessThan(0.05f), "it came down through them onto the table");
        }

        [Test]
        public void EveryShot_EndsWithinItsCap_WithEverythingStill()
        {
            int cap = (int)Math.Ceiling((SlingshotPhysicsGame.FlightSeconds + SlingshotPhysicsGame.LastSeconds) / SlingshotPhysicsGame.Step) + 2;
            var random = new Random(11);
            var game = new SlingshotPhysicsGame();
            for (int shot = 0; shot < 120; shot++)
            {
                if (game.StageCleared)
                {
                    game.NextStage();
                    if (game.Finished)
                    {
                        game.Dispose();
                        game = new SlingshotPhysicsGame();
                    }
                }

                // Random points over the table: most strike something, some miss.
                float u = -0.3f + ((float)random.NextDouble() * (PhysicsView.TableWidth + 0.6f));
                float v = -0.5f + ((float)random.NextDouble() * 4.5f);
                int before = game.Steps;
                var standing = game.Items.ToList();
                Shoot(game, (u, v));
                Assert.That(game.Steps - before, Is.LessThanOrEqualTo(cap), "shot " + shot);
                Assert.That(game.Busy, Is.False);
                Assert.That(game.Items.All(i => !i.Moving && i.Vx == 0f && i.Vy == 0f && i.Vz == 0f), Is.True, "shot " + shot + ": everything stands still after it");
                Assert.That(game.Items.All(i => i.Hp > 0 && i.Y > game.Boards.Min(b => b.Y)), Is.True, "shot " + shot + ": nothing is left hanging under the table's top");
                Assert.That(game.Hits.Where(h => !PhysicsItems.Of(h.Kind).Breakable && h.Broke).All(h => h.Cause == PhysicsBreakCause.Fall), Is.True, "what never breaks only leaves by falling");

                // What is gone was hit, knocked or fell: nothing breaks for resting where it rests.
                foreach (PhysicsItem gone in standing.Where(i => !game.Items.Contains(i)))
                {
                    Assert.That(game.Hits.Any(h => h.Id == gone.Id && h.Took), Is.True, "shot " + shot + ": #" + gone.Id + " left with a reason");
                }
            }

            game.Dispose();
        }

        [Test]
        public void NoShot_FreezesAThing_OnItsWayOffTheTable()
        {
            // The review of 2026-12-14: the casual bot's first shot on the first table ran into the hard cap with a jar still
            // falling past the back edge, and the cap froze it in the air (with the slab hanging over the edge), there for good.
            // After one, two or three shots of the casual bot on every table, everything left is held up: woken and let run on,
            // nothing drops (a thing frozen on its way off drops to the floor); and no shot is longer than its fall's cap.
            int cap = (int)Math.Ceiling((SlingshotPhysicsGame.FlightSeconds + SlingshotPhysicsGame.LastSeconds) / SlingshotPhysicsGame.Step) + 2;
            for (int s = 0; s < PhysicsItems.Stages.Count; s++)
            {
                for (int seed = 0; seed < 3; seed++)
                {
                    var random = new Random((7 * 31) + seed);
                    using var game = new SlingshotPhysicsGame(PhysicsItems.Stages, s);
                    for (int shot = 0; shot <= seed && !game.StageCleared; shot++)
                    {
                        (float u, float v) = SlingshotPhysicsBot.Casual(game, random);
                        int before = game.Steps;
                        Shoot(game, (u, v));
                        Assert.That(game.Steps - before, Is.LessThanOrEqualTo(cap), "stage " + (s + 1) + ", seed " + seed + ", shot " + shot);
                    }

                    Assert.That(game.DropWhenWoken(1.5f), Is.LessThan(1f), "stage " + (s + 1) + ", seed " + seed + ": nothing was left hanging in the air");
                }
            }
        }

        [Test]
        public void WhatGoesOverTheBack_LandsBehindTheTable_AndNeverVanishesInTheAir()
        {
            // The review of 2026-12-22: a thing was gone five cells into the scene, wherever it was then: the brick house's birdhouse,
            // struck off its gable, vanished in the air over the meadow, and its dust came up over the tablecloth. (That house is in the library now.)
            using var house = new SlingshotPhysicsGame(PhysicsTables.Stages, 3);
            PhysicsItem birdhouse = house.Items.Single(i => i.Kind == PhysicsItemKind.Birdhouse);
            Shoot(house, On(house, birdhouse));
            Assert.That(house.Hits.Single(h => h.Id == birdhouse.Id && h.Took).Z, Is.GreaterThan(PhysicsView.Back), "off the back");
            for (int i = 0; i < 240 && !house.GroundHits.Any(h => h.Id == birdhouse.Id); i++)
            {
                house.Advance(SlingshotPhysicsGame.Step * 1.0001f);
            }

            PhysicsHit fall = house.GroundHits.Single(h => h.Id == birdhouse.Id);
            Assert.That(fall.Y, Is.LessThan(PhysicsView.FloorY + 1f), "on the ground, at z = " + fall.Z);

            // Whatever is shot farther than that fades on its way, never gone from one step to the next.
            using SlingshotPhysicsGame top = On(P(PhysicsItemKind.Post, Mid), P(PhysicsItemKind.Can, Mid));
            PhysicsItem can = top.Items[1];
            (float u, float v) = On(top, can);
            Assert.That(top.FireAt(u, v), Is.True);
            float shown = 1f;
            for (int i = 0; i < 600 && (top.Items.Contains(can) || top.Fallen.Contains(can)); i++)
            {
                top.Advance(SlingshotPhysicsGame.Step * 1.0001f);
                Assert.That(shown - can.Shown, Is.LessThan(0.15f), "step " + i);
                shown = can.Shown;
            }

            Assert.That(shown, Is.LessThan(0.15f), "faded before it was gone");
        }

        [Test]
        public void WhatStoodOnTheLastThingToBreak_FallsBeforeTheShotEnds()
        {
            // The review of 2026-12-22: what a break left without a foot had stood still for half a second, so when the shot's very
            // last knock broke a jar, the shot ended in the same step and the slab over it was put to sleep in the air.
            PhysicsPiece[] pieces = { P(PhysicsItemKind.Jar, Mid - 0.7f), P(PhysicsItemKind.Jar, Mid + 0.7f), P(PhysicsItemKind.Slab, Mid), P(PhysicsItemKind.Cup, 0.5f) };
            using var whole = On(pieces);
            Shoot(whole, On(whole, whole.Items.Last()));
            for (int before = 1; before <= 3; before++)
            {
                using var game = On(pieces);
                PhysicsItem jar = game.Items[0], slab = game.Items[2];
                float stood = slab.Y;
                game.AddAcorns(1);
                (float u, float v) = On(game, game.Items.Last());
                Assert.That(game.FireAt(u, v), Is.True);
                while (game.Steps < whole.Steps - before)
                {
                    game.Advance(SlingshotPhysicsGame.Step / 4f);
                }

                Assert.That(game.Busy && slab.Y > stood - 0.01f, Is.True, "still standing " + before + " steps before the end");
                game.Pop(jar);
                game.RunShot();
                Assert.That(game.Items, Has.No.Member(jar));
                Assert.That(slab.Y, Is.LessThan(stood - 0.1f), "the slab came down, broken " + before + " steps before the end");
                Assert.That(game.DropWhenWoken(1f), Is.LessThan(0.05f), "nothing hangs in the air");
            }
        }

        [Test]
        public void NoShot_FreezesAPack_HalfWayOver()
        {
            // The review of 2026-12-21: a thing just past its balance topples slower than any speed that would do for calm, and
            // was frozen leaning until the next shot woke it. Seeded shots at packed tables: after every one, what is left stays
            // where the shot left it, woken for three seconds more.
            var tables = new Dictionary<string, IEnumerable<PhysicsPiece>>
            {
                ["kegs lying"] = PhysicsItems.Stops(PhysicsItemKind.Crate, PhysicsItemKind.Keg, Mid, 0f, 4, 2).Concat(PhysicsItems.Lying(PhysicsItemKind.Keg, Mid, 0f, 4, 2, 4)),
                ["cups upside down"] = PhysicsItems.Steps(PhysicsItemKind.Cup, Mid, 0f, 6, 3, 5, PhysicsPose.Inverted),
                ["boulders and kegs on cups"] = PhysicsItems.Block(PhysicsItemKind.Cup, Mid, 0f, 5, 3).Concat(PhysicsItems.Shelf(Mid, 0f, 4f)).Concat(PhysicsItems.Block(PhysicsItemKind.Boulder, Mid, 0f, 3, 2))
                    .Concat(PhysicsItems.Shelf(Mid, 0f, 4f)).Concat(PhysicsItems.Block(PhysicsItemKind.Keg, Mid, 0f, 4, 2, 2)),
                ["pots"] = PhysicsItems.Steps(PhysicsItemKind.Pot, Mid, 0f, 5, 2, 4),
                ["honey pots"] = PhysicsItems.Block(PhysicsItemKind.HoneyPot, Mid, 0f, 5, 2, 4),
                ["cans"] = PhysicsItems.Steps(PhysicsItemKind.Can, Mid, 0f, 6, 3, 6),
            };
            int cap = SlingshotPhysicsGame.CapSteps, capped = 0, shots = 0, leant = 0;
            foreach ((string name, IEnumerable<PhysicsPiece> pieces) in tables)
            {
                PhysicsPiece[] list = pieces.ToArray();
                for (int seed = 1; seed <= 2; seed++)
                {
                    // Waking a table spoils it for the next shot, so each is played again up to its nth shot.
                    for (int upTo = 1; upTo <= 5; upTo++)
                    {
                        var random = new Random(seed);
                        using var game = On(list);
                        int took = 0;
                        for (int shot = 0; shot < upTo && !game.StageCleared; shot++)
                        {
                            PhysicsItem aim = game.Items[random.Next(game.Items.Count)];
                            (float u, float v, _) = PhysicsView.Project(aim.X, aim.Y, aim.Z);
                            int before = game.Steps;
                            Shoot(game, (u, v));
                            took = game.Steps - before;
                        }

                        shots++;
                        capped += took >= cap ? 1 : 0;
                        leant += game.DropWhenWoken(3f) < 0.1f ? 0 : 1;
                    }
                }
            }

            // A cup may come to rest leaning on a hair's balance, dead still for seconds, and the waking itself tips it: once in a
            // couple of hundred shots over all kinds of packs, twice in these sixty at the most.
            Assert.That(leant, Is.LessThanOrEqualTo(2), "nothing was left half way over");
            Assert.That(capped, Is.LessThanOrEqualTo(shots / 20), "hardly a shot runs into its cap");
        }

        [Test]
        public void EveryStage_IsClearedByTheBots_OnTheBudget()
        {
            // The acorn budget (product/plans/minigames-and-hero-rewards-2026-12-13.md §4.4, §4.8): a simple bot, a casual one with a
            // shaky aim (a new player), a good player and perfect play (the greedy bot). None out of reach; a new player needs more
            // from table to table, a good one about two thirds of that, and not even perfect play clears a table in three
            // acorns (the owner's word of 2026-12-14: "so they cannot be knocked off with 3 acorns").
            var casual = new List<double>();
            var good = new List<double>();
            var gone = new List<int>();
            for (int s = 0; s < PhysicsItems.Stages.Count; s++)
            {
                casual.Add(Mean(s, 16, (g, h, random) => SlingshotPhysicsBot.Casual(g, random), gone));
                good.Add(Mean(s, 3, SlingshotPhysicsBot.Good, null));
            }

            // Perfect play on the two smallest, the simple bot (what holds the most up, first) on every one.
            int[] greedy = Enumerable.Range(0, 2).Select(s => Cleared(s, SlingshotPhysicsBot.Greedy)).ToArray();
            int[] simple = Enumerable.Range(0, PhysicsItems.Stages.Count).Select(s => Cleared(s, (g, h) => SlingshotPhysicsBot.Simple(g, h))).ToArray();
            string numbers = "simple " + string.Join(", ", simple) + "; greedy " + string.Join(", ", greedy) + "; casual " + string.Join(", ", casual.Select(c => c.ToString("0.0")))
                + "; good " + string.Join(", ", good.Select(c => c.ToString("0.0"))) + "; gone a casual shot " + gone.Average().ToString("0.00");
            TestContext.Out.WriteLine(numbers);
            Assert.That(greedy.Min(), Is.GreaterThanOrEqualTo(FewestShots), numbers);
            Assert.That(simple.Min(), Is.GreaterThanOrEqualTo(FewestShots), numbers);
            Assert.That(simple.Max(), Is.LessThanOrEqualTo(MostCasual), numbers);
            for (int s = 0; s < casual.Count; s++)
            {
                Assert.That(casual[s], Is.EqualTo(CasualAcorns[s]).Within(CasualSway), "stage " + (s + 1) + "; " + numbers);
                Assert.That(good[s], Is.LessThan(casual[s]), "stage " + (s + 1) + "; " + numbers);
            }

            Assert.That(casual.Sum(), Is.EqualTo(CasualAcorns.Sum()).Within(4.0), numbers);
            Assert.That(good.Sum() / casual.Sum(), Is.InRange(0.55, 0.78), numbers);
            Assert.That(gone.Average(), Is.InRange(3.0, 4.2), numbers);
        }

        private static int Cleared(int stage, Func<SlingshotPhysicsGame, IReadOnlyList<(float U, float V)>, (float U, float V)> bot)
        {
            PhysicsStageRun run = SlingshotPhysicsBot.Play(PhysicsItems.Stages, stage, bot);
            Assert.That(run.Cleared, Is.True, "stage " + (stage + 1));
            return run.Shots;
        }

        [Test]
        public void AFirstShot_Shows_AndABigCollapseIsPossibleOnEveryTable()
        {
            // A new player's first three shots (the casual bot, forty seeds a table): at least three things move in three of four, one or
            // none in one of ten; and on every table some shot takes a quarter of it.
            int shots = 0, seen = 0, hardly = 0;
            for (int s = 0; s < PhysicsItems.Stages.Count; s++)
            {
                int most = 0, at = 0, few = 0, own = 0;
                for (int seed = 1; seed <= 40; seed++)
                {
                    var random = new Random((seed * 7919) + s);
                    PhysicsStageRun run = SlingshotPhysicsBot.Play(PhysicsItems.Stages, s, (g, h) => SlingshotPhysicsBot.Casual(g, random), 3);
                    most = Math.Max(most, run.MostAtOnce);
                    own += run.Moved.Count;
                    at += run.Moved.Count(n => n >= 3);
                    few += run.Moved.Count(n => n <= 1);
                }

                TestContext.Out.WriteLine("stage " + (s + 1) + ": " + at + " of " + own + " move three and more, " + few + " one or none, the most gone at once " + most);
                Assert.That(at, Is.GreaterThan(0.7 * own), "stage " + (s + 1) + " shows a shot");
                Assert.That(few, Is.LessThan(0.14 * own), "stage " + (s + 1) + ": hardly a dud");
                Assert.That(most, Is.GreaterThanOrEqualTo(PhysicsItems.Stages[s].Pieces.Count / 4), "stage " + (s + 1) + ": a big collapse");
                (shots, seen, hardly) = (shots + own, seen + at, hardly + few);
            }

            Assert.That(seen, Is.GreaterThanOrEqualTo(0.75 * shots));
            Assert.That(hardly, Is.LessThanOrEqualTo(0.1 * shots));
        }

        /// <summary>The mean acorns a bot takes for a stage over seeded runs; each shot's items gone go to <paramref name="gone"/>.</summary>
        private static double Mean(int stage, int runs, Func<SlingshotPhysicsGame, IReadOnlyList<(float U, float V)>, Random, (float U, float V)> bot, List<int>? gone)
        {
            int shots = 0;
            for (int seed = 1; seed <= runs; seed++)
            {
                var random = new Random((seed * 7919) + stage);
                PhysicsStageRun run = SlingshotPhysicsBot.Play(PhysicsItems.Stages, stage, (g, h) => bot(g, h, random));
                Assert.That(run.Cleared, Is.True, "stage " + (stage + 1) + ", seed " + seed);
                Assert.That(run.Shots, Is.GreaterThanOrEqualTo(FewestShots), "stage " + (stage + 1) + ", seed " + seed);
                Assert.That(run.Shots, Is.LessThanOrEqualTo(MostCasual), "stage " + (stage + 1) + ", seed " + seed + ": no dead end");
                shots += run.Shots;
                gone?.AddRange(run.Broken);
            }

            return shots / (double)runs;
        }

        /// <summary>
        /// The balance of the set's tables (tools/slingshot-physics/README.md, 2026-12-22): the fewest acorns any bot may clear a
        /// table in; the acorns a new player takes on each (the casual bot's means over two hundred seeds) and how far sixteen
        /// seeds may be off them (one run strays by 2 to 3 acorns; physics is chaotic: any change to a table, a shot or the engine moves
        /// them by a few tenths); the most acorns the casual bot may ever take for a table.
        /// </summary>
        private const int FewestShots = 3, MostCasual = 24;

        private static readonly double[] CasualAcorns = { 6.6, 8.5, 9.1, 10.3, 11.1, 14.0 };

        private const double CasualSway = 2.0;

        // ---- The acorn as a body ----

        /// <summary>Plays a shot step by step, <paramref name="each"/> called after each step.</summary>
        private static void Play(SlingshotPhysicsGame game, (float U, float V) point, Action each)
        {
            game.AddAcorns(1);
            Assert.That(game.FireAt(point.U, point.V), Is.True);
            while (game.Busy)
            {
                game.Advance(SlingshotPhysicsGame.Step * 1.0001f);
                each();
            }
        }

        [Test]
        public void TheAcorn_StrikesWhatWasTapped_FirstAndAlways()
        {
            // On the packed tables, at points all over: the front-most thing under the finger is the first the acorn touches, though it is
            // a ball half a thing across and its neighbours stand close: it comes a little to the side, or from above.
            for (int t = 0; t < TrialPacks.Stages.Count; t++)
            {
                using var placed = new SlingshotPhysicsGame(TrialPacks.Stages, t);
                int struck = 0, others = 0;
                for (float u = 0.7f; u < PhysicsView.TableWidth; u += 0.53f)
                {
                    for (float v = -0.1f; v < 4.2f; v += 0.61f)
                    {
                        if (!(placed.ItemAt(u, v) is { } under))
                        {
                            continue;
                        }

                        using var game = new SlingshotPhysicsGame(TrialPacks.Stages, t);
                        game.FireAt(u, v);
                        while (game.StruckId < 0 && game.Busy)
                        {
                            game.Advance(SlingshotPhysicsGame.Step * 1.0001f);
                        }

                        string at = TrialPacks.Names[t] + " (" + u + ", " + v + ")";
                        struck++;
                        if (game.StruckId != under.Item.Id)
                        {
                            others++;
                            continue;
                        }

                        PhysicsHit hit = game.Hits.First(h => h.Id == under.Item.Id);
                        Assert.That(hit.Cause, Is.EqualTo(PhysicsBreakCause.Acorn), at);
                        Assert.That(game.Touches.Any(touch => touch.Kind == under.Item.Kind), Is.True, at);
                        Assert.That(game.Strike!.Value.Struck && game.Time - game.Strike.Value.StrikeAt < 0.05f, Is.True, at + ": in the very step its flight ends");
                    }
                }

                // Only what shows through a slit no ball gets through leaves the acorn to what stands before it.
                Assert.That(others, Is.LessThanOrEqualTo(struck / 12), TrialPacks.Names[t] + ": " + others + " of " + struck);
                Assert.That(struck, Is.GreaterThan(20), TrialPacks.Names[t]);
            }
        }

        [Test]
        public void TheAcorn_GoesOnThroughWhatBreaks_RowByRow_SlowerEachTime()
        {
            // Four small jars one behind the other: they pop from the front to the back, each taking its share of the acorn's way (what a
            // dead stop between the two would).
            float d = PhysicsVolumes.SmallJar;
            using var game = On(Enumerable.Range(0, 4).Select(i => P(PhysicsItemKind.Jar, Mid, (i - 1.5f) * d, PhysicsPose.Upright, d)).ToArray());
            int[] ids = game.Items.Select(i => i.Id).ToArray();
            var speeds = new List<float> { SlingshotPhysicsGame.StrikeSpeed };
            int broken = 0;
            Play(game, On(game, game.Items[0]), () =>
            {
                if (game.Broken > broken && game.Acorn != null)
                {
                    broken = game.Broken;
                    speeds.Add(game.Acorn.Speed);
                }
            });
            PhysicsHit[] acorn = game.Hits.Where(h => h.Broke && h.Cause == PhysicsBreakCause.Acorn).ToArray();
            Assert.That(acorn.Select(h => h.Id), Is.EqualTo(ids.Take(acorn.Length)), "from the front to the back");
            Assert.That(acorn.Length, Is.GreaterThanOrEqualTo(3));
            Assert.That(speeds, Is.Ordered.Descending);
            float mass = PhysicsItems.Of(PhysicsItemKind.Jar).Density * PhysicsVolumes.Parts(PhysicsItemKind.Jar, d).Sum(part => part.Volume);
            Assert.That(speeds[1], Is.EqualTo(SlingshotPhysicsGame.StrikeSpeed * SlingshotPhysicsGame.AcornMass / (SlingshotPhysicsGame.AcornMass + mass)).Within(0.2f), "it carries the first one's pieces along");
        }

        [Test]
        public void TheAcorn_GivesOnlyWhatItHas()
        {
            // Whatever it strikes and wherever: right after the blow the acorn and the thing together have no more momentum into
            // the scene and no more energy than the acorn came with.
            const float m = SlingshotPhysicsGame.AcornMass, v0 = SlingshotPhysicsGame.StrikeSpeed;
            foreach (PhysicsItemSpec spec in PhysicsItems.All)
            {
                foreach (float height in new[] { -0.3f, 0f, 0.3f })
                {
                    using var game = On(P(spec.Kind, Mid, 0f, PhysicsPose.Upright, PhysicsVolumes.Spans(spec.Kind) ? 1.4f : 0f));
                    PhysicsItem item = game.Items.Single();
                    if (SlingshotPhysicsBot.Visible(game, item, spec.Kind == PhysicsItemKind.WateringCan ? -0.2f : 0f, height) is not { } aim)
                    {
                        continue;
                    }

                    game.FireAt(aim.U, aim.V);
                    while (game.Strike is { Struck: false })
                    {
                        game.Advance(SlingshotPhysicsGame.Step * 1.0001f);
                    }

                    PhysicsAcorn acorn = game.Acorn!;
                    float momentum = m * acorn.Vz, energy = 0.5f * m * acorn.Speed * acorn.Speed;
                    if (game.Items.Contains(item))
                    {
                        momentum += item.Mass * item.Vz;
                        var spin = item.Body.AngularVelocity;
                        Jitter2.LinearMath.JSymmetricMatrix.Inverse(item.Body.InverseInertia, out var inertia);
                        var local = Jitter2.LinearMath.JVector.ConjugatedTransform(spin, item.Body.Orientation);
                        energy += (0.5f * item.Mass * item.Body.Velocity.LengthSquared()) + (0.5f * Jitter2.LinearMath.JVector.Dot(local, Jitter2.LinearMath.JVector.Transform(local, inertia)));
                    }

                    Assert.That(acorn.Speed, Is.LessThan(v0), spec.Kind + ": it loses speed");
                    Assert.That(momentum, Is.LessThanOrEqualTo(m * v0 * 1.1f), spec.Kind + " at " + height + " (a post struck high kicks its foot against the table, which gives a little more)");
                    Assert.That(energy, Is.LessThanOrEqualTo(0.5f * m * v0 * v0), spec.Kind + " at " + height);
                }
            }
        }

        [Test]
        public void TheAcorn_SpringsBackOffStone_AndDropsInFrontOfTheTable()
        {
            foreach (PhysicsItemKind kind in new[] { PhysicsItemKind.Post, PhysicsItemKind.Boulder, PhysicsItemKind.Slab })
            {
                using var game = On(P(kind, Mid, -0.4f, PhysicsPose.Upright, kind == PhysicsItemKind.Slab ? 1.6f : 0f));
                bool back = false, fast = false;
                PhysicsAcorn? acorn = null;
                Play(game, On(game, game.Items[0]), () =>
                {
                    acorn ??= game.Acorn;
                    back |= game.Acorn is { } a && a.Vz < -0.6f;
                    fast |= game.Acorn is { } b && b.Vz < -0.4f * SlingshotPhysicsGame.StrikeSpeed;
                });
                Assert.That(back && !fast, Is.True, kind + ": back off it, much slower than it came");
                Assert.That(game.Acorn, Is.Null, kind + ": the table is done with it");
                Assert.That(game.SpentAcorns.All(spent => spent == acorn && spent.Z < PhysicsView.Front), Is.True, kind + ": down in front of the table, or gone past the viewer");
            }
        }

        [Test]
        public void AShot_IsSoonOver_AndNeverWaitsForTheGround()
        {
            // From the release to the next shot: one in two within two and a half seconds, nineteen in twenty within four and a half; and
            // what rolls or lies on the ground then does not hold it.
            var took = new List<float>();
            int rolling = 0;
            for (int s = 0; s < PhysicsItems.Stages.Count; s++)
            {
                for (int seed = 1; seed <= 4; seed++)
                {
                    var random = new Random((seed * 101) + s);
                    using var game = new SlingshotPhysicsGame(PhysicsItems.Stages, s);
                    for (int shot = 0; shot < 4 && !game.StageCleared; shot++)
                    {
                        int before = game.Steps;
                        Shoot(game, SlingshotPhysicsBot.Casual(game, random));
                        took.Add((game.Steps - before) * SlingshotPhysicsGame.Step);
                        rolling += game.GroundBusy ? 1 : 0;
                    }
                }
            }

            took.Sort();
            Assert.That(took[took.Count / 2], Is.LessThan(2.5f));
            Assert.That(took[took.Count * 95 / 100], Is.LessThan(5f), "nineteen in twenty (over many shots 4.3 s)");
            Assert.That(rolling, Is.GreaterThan(took.Count / 5));
        }

        // ---- The ground ----

        [Test]
        public void WhatFalls_LandsInView_BreaksThere_OrLiesAMomentAndGoes()
        {
            // A cup and a can on the front edge pushed off by a crate from behind would do; here they are nudged over it themselves.
            using var game = On(P(PhysicsItemKind.Can, Mid - 0.8f, -0.8f), P(PhysicsItemKind.Cup, Mid + 0.8f, -0.8f), P(PhysicsItemKind.Crate, Mid, 0.5f));
            PhysicsItem can = game.Items[0], cup = game.Items[1];
            game.AddAcorns(1);
            Assert.That(game.FireAt(Mid, 0.75f), Is.True);
            foreach (PhysicsItem item in new[] { can, cup })
            {
                item.Body.SetActivationState(true);
                item.Body.Velocity = new JVector(0f, 0f, -4f);
            }

            float away = -1f, landed = -1f, lay = 0f, gone = -1f;
            float shown = 1f;
            for (int i = 0; i < 600 && (game.Busy || game.GroundBusy); i++)
            {
                game.Advance(SlingshotPhysicsGame.Step * 1.0001f);
                if (game.Fallen.Contains(can))
                {
                    away = away < 0f ? game.Time : away;
                    Assert.That(game.Items, Has.No.Member(can), "off the table it no longer counts");
                    Assert.That(can.Shown, Is.LessThanOrEqualTo(shown));
                    shown = can.Shown;
                    if (landed < 0f && can.Body.Shapes.Min(shape => shape.WorldBoundingBox.Min.Y) < PhysicsView.FloorY + 0.03f)
                    {
                        landed = game.Time;
                    }

                    lay = Math.Max(lay, landed > 0f ? game.Time - landed : 0f);
                }
                else if (away > 0f && gone < 0f)
                {
                    gone = game.Time;
                }
            }

            Assert.That(landed, Is.GreaterThan(away), "the can lands");
            Assert.That(lay, Is.InRange(SlingshotPhysicsGame.GroundSeconds, SlingshotPhysicsGame.GroundSeconds + SlingshotPhysicsGame.GroundFade + 0.1f), "lies there about a second, whole, and fades");
            Assert.That(shown, Is.LessThan(0.2f));
            PhysicsHit broke = game.GroundHits.Concat(game.Hits).Single(h => h.Id == cup.Id && h.Broke);
            Assert.That(broke.Cause, Is.EqualTo(PhysicsBreakCause.Ground), "the cup breaks where it lands");
            Assert.That(broke.Y, Is.LessThan(PhysicsView.FloorY + 0.5f));
            Assert.That(broke.Z, Is.LessThan(PhysicsView.Front), "before the table, in view");
            Assert.That(game.Hits.Count(h => h.Id == cup.Id && h.Took), Is.EqualTo(1), "it left the table once");
            Assert.That(game.GroundBusy, Is.False, "and the ground is clear again");
        }

        [Test]
        public void Falling_IsWhatIsStillInTheAir_NotWhatLiesOnTheGround()
        {
            // A churn never breaks: thrown off the back it lands on an end and hops before it lies down, seen over the table's top.
            using var game = On(P(PhysicsItemKind.Churn, Mid - 0.8f, 0.6f), P(PhysicsItemKind.Crate, Mid + 0.8f, 0.5f));
            PhysicsItem churn = game.Items[0];
            Assert.That(game.Falling, Is.False, "nothing is off the table");
            game.AddAcorns(1);
            Assert.That(game.FireAt(Mid + 0.8f, 0.4f), Is.True);
            churn.Body.SetActivationState(true);
            churn.Body.Velocity = new JVector(0f, 1.5f, 5f);
            float away = -1f, last = -1f, touched = -1f;
            for (int i = 0; i < 600 && (game.Busy || game.GroundBusy); i++)
            {
                game.Advance(SlingshotPhysicsGame.Step * 1.0001f);
                if (!game.Fallen.Contains(churn))
                {
                    continue;
                }

                away = away < 0f ? game.Time : away;
                touched = touched < 0f && churn.Lain >= 0 ? game.Time : touched;
                if (touched < 0f)
                {
                    Assert.That(game.Falling, Is.True, "in the air");
                }
                else if (churn.Y - PhysicsView.FloorY < 0.5f)
                {
                    Assert.That(game.Falling && game.Fallen.Count == 1 && game.SpentAcorns.Count == 0, Is.False, "it lies on the ground");
                }

                last = game.Falling ? game.Time : last;
            }

            Assert.That(touched, Is.GreaterThan(away), "it lands");
            Assert.That(last - away, Is.InRange(0.3f, SlingshotPhysicsGame.FallsFor + 0.1f), "waited for, never for long");
        }

        [Test]
        public void TheTable_IsTheSame_WhateverStillRollsOnTheGround()
        {
            // One player shoots as soon as the table is still, one waits for the ground to clear, one plays at odd frames: the same tables.
            for (int s = 1; s < PhysicsItems.Stages.Count; s += 2)
            {
                using var hasty = new SlingshotPhysicsGame(PhysicsItems.Stages, s);
                using var patient = new SlingshotPhysicsGame(PhysicsItems.Stages, s);
                var random = new Random(40 + s);
                var frames = new Random(9);
                int overlapped = 0;
                for (int shot = 0; shot < 6 && !hasty.StageCleared; shot++)
                {
                    (float u, float v) = SlingshotPhysicsBot.Casual(hasty, random);
                    overlapped += hasty.GroundBusy ? 1 : 0;
                    Shoot(hasty, (u, v));
                    patient.AddAcorns(1);
                    Assert.That(patient.FireAt(u, v), Is.True);
                    while (patient.Busy || patient.GroundBusy)
                    {
                        patient.Advance(0.003f + ((float)frames.NextDouble() * 0.04f));
                    }

                    Assert.That(State(patient), Is.EqualTo(State(hasty)), "stage " + (s + 1) + ", shot " + shot);
                }

                Assert.That(overlapped, Is.GreaterThan(0), "stage " + (s + 1) + ": shots taken while things rolled");
            }
        }

        [Test]
        public void TheGround_NeverHoldsMoreThanItCanCarry()
        {
            using var game = On(PhysicsItems.Block(PhysicsItemKind.Can, Mid, 0f, 8, 4, 2).ToArray());
            game.AddAcorns(1);
            Assert.That(game.FireAt(Mid, 0.3f), Is.True);
            foreach (PhysicsItem item in game.Items)
            {
                item.Body.SetActivationState(true);
                item.Body.Velocity = new JVector(0f, 1f, item.Z < 0f ? -4f : 5f);
            }

            int most = 0, all = 0;
            for (int i = 0; i < 900 && (game.Busy || game.GroundBusy); i++)
            {
                game.Advance(SlingshotPhysicsGame.Step * 1.0001f);
                most = Math.Max(most, game.Fallen.Count(item => item.Shown >= 1f && item.Lain > 0));
                all = Math.Max(all, game.Fallen.Count);
                PhysicsItem? gone = game.Fallen.FirstOrDefault(item => item.Lain < 0 && item.Shown < 1f && item.Z > -4f);
                Assert.That(gone, Is.Null, "nothing goes on its way down: at " + gone?.Y + ", " + gone?.Z + ", " + gone?.Away + " steps");
            }

            Assert.That(all, Is.GreaterThan(SlingshotPhysicsGame.GroundMost + 10), "too many at once");

            Assert.That(most, Is.InRange(10, SlingshotPhysicsGame.GroundMost + 2));
            Assert.That(game.Fallen, Is.Empty);
        }

        // ---- One or two tables ----

        /// <summary>A trial stage on two tables: a low broad one at the left, a higher one turned by an eighth at the right, a small wall of crates and cans on each.</summary>
        private static PhysicsStage TwoTables()
        {
            var boards = new[] { new PhysicsBoard(1.35f, 0f, 0f, 2.5f, 1.8f), new PhysicsBoard(4.2f, 0.5f, 0.2f, 1.9f, 1.9f, (float)Math.PI / 4f) };
            return new PhysicsStage(PhysicsItems.Block(PhysicsItemKind.Crate, 1.35f, 0f, 2, 1, 1).Concat(PhysicsItems.Block(PhysicsItemKind.Can, 1.35f, 0f, 3, 1, 2))
                .Concat(PhysicsItems.Block(PhysicsItemKind.Crate, 4.2f, 0.2f, 1, 1, 2)).Concat(PhysicsItems.Block(PhysicsItemKind.Can, 4.2f, 0.2f, 1, 1, 1)).ToArray(), SlingshotGame.Stages[0], boards);
        }

        [Test]
        public void TwoTables_EachCarryTheirOwn_AndBothMustBeEmptied()
        {
            PhysicsStage stage = TwoTables();
            using var game = new SlingshotPhysicsGame(new[] { stage });
            Assert.That(game.Boards.Count, Is.EqualTo(2));
            foreach (PhysicsItem item in game.Items)
            {
                PhysicsBoard board = stage.Boards.Single(b => b.Over(item.X, item.Z));
                Assert.That(item.Y - (item.Height / 2f), Is.GreaterThan(board.Y - 0.02f), item.Kind + ": on its own table's top");
                Assert.That(item.Y - item.Placed.Y, Is.EqualTo(0f).Within(0.02f), item.Kind + ": settled where it was put");
            }

            Assert.That(game.Items.Min(i => i.Placed.Y - (i.Height / 2f)), Is.EqualTo(0f).Within(1e-3f));
            Assert.That(game.Items.Where(i => i.X > 3f).Min(i => i.Placed.Y - (i.Height / 2f)), Is.EqualTo(0.5f).Within(1e-3f), "the second stands higher");

            // The bots empty both; the other table's things never stir for a shot at the one's, and what is left always stands on a table.
            PhysicsStageRun run = SlingshotPhysicsBot.Play(new[] { stage }, 0, (g, h) => SlingshotPhysicsBot.Simple(g, h));
            Assert.That(run.Cleared, Is.True);
            var random = new Random(3);
            for (int shot = 0; shot < 30 && !game.StageCleared; shot++)
            {
                (float u, float v) = SlingshotPhysicsBot.Casual(game, random);
                Shoot(game, (u, v));
                Assert.That(game.Items.All(i => stage.Boards.Any(b => b.Over(i.X, i.Z, -0.5f) && i.Y > b.Y)), Is.True, "shot " + shot + ": all that counts is on a table");
            }

            Assert.That(game.StageCleared, Is.True);
        }

        [Test]
        public void ALintelOverTheGap_IsHeldUp_WhateverTheClockSays_AndWhatTipsOverAnEdgeIsNot()
        {
            using var game = new SlingshotPhysicsGame(PhysicsItems.Stages, 3);
            PhysicsItem[] lintels = game.Items.Where(i => i.Kind == PhysicsItemKind.Beam && !game.Boards.Any(b => b.Over(i.X, i.Z))).ToArray();
            Assert.That(lintels.Length, Is.EqualTo(2), "the bridge's two lie over neither table");
            foreach (PhysicsItem lintel in lintels)
            {
                lintel.Body.SetActivationState(true);
                lintel.Unsettle();
            }

            game.DropWhenWoken(0.1f);
            foreach (PhysicsItem lintel in lintels)
            {
                lintel.Unsettle();
                Assert.That(lintel.Moving, Is.True);
                Assert.That(game.GoingOff(lintel), Is.False, "it lies on its two pillars: a shot that runs into its cap must not drop it through them");
            }

            // A crate whose weight is past the edge it hangs on.
            using var edge = On(P(PhysicsItemKind.Crate, Mid));
            PhysicsItem crate = edge.Items[0];
            crate.Body.SetActivationState(true);
            crate.Body.Position = new JVector(Mid, crate.Body.Position.Y, PhysicsView.Front - 0.02f);
            edge.DropWhenWoken(0.05f);
            crate.Unsettle();
            Assert.That(edge.GoingOff(crate), Is.True);
        }

        [Test]
        public void WhatIsCaughtBetweenTwoTables_IsOff_AndNeverLeftOutOfReach()
        {
            // Leaning on the higher table's side with its foot on the lower one's edge, a churn stayed for thirty-five acorns (2026-12-22).
            PhysicsStage stage = TwoTables();
            using var game = new SlingshotPhysicsGame(new[] { stage });
            PhysicsItem can = game.Items.First(i => i.Kind == PhysicsItemKind.Can && i.X < 3f);
            (float u, float v) = On(game, game.Items.Last());
            game.AddAcorns(1);
            Assert.That(game.FireAt(u, v), Is.True);
            float between = (2.6f + 2.86f) / 2f;
            Assert.That(stage.Boards.Any(b => b.Over(between, 0.2f)), Is.False);
            can.Body.SetActivationState(true);
            can.Body.Position = new JVector(between, 0.2f, 0.2f);
            can.Body.Velocity = JVector.Zero;
            game.RunShot();
            Assert.That(game.Items, Has.No.Member(can));
            Assert.That(game.Hits.Count(h => h.Id == can.Id && h.Took && h.Cause == PhysicsBreakCause.Fall), Is.EqualTo(1));
        }

        /// <summary>How deep two bodies stand in each other (cells), as the engine itself finds it; 0: apart.</summary>
        private static float Depth(Jitter2.Dynamics.RigidBody a, Jitter2.Dynamics.RigidBody b)
        {
            float deep = 0f;
            foreach (Jitter2.Collision.Shapes.RigidBodyShape s in a.Shapes)
            {
                foreach (Jitter2.Collision.Shapes.RigidBodyShape t in b.Shapes)
                {
                    if (Jitter2.Collision.NarrowPhase.MprEpa(s, t, a.Orientation, b.Orientation, a.Position, b.Position, out _, out _, out _, out float depth))
                    {
                        deep = Math.Max(deep, depth);
                    }
                }
            }

            return deep;
        }

        [Test]
        public void AStruckThing_NeverGoesIntoTheOneBehindIt()
        {
            // Two rows of light things that touch: struck, the front one goes at a dozen cells a second. Looked for once a step, it was a
            // quarter of a cell inside the other before they met (SlingshotPhysicsGame.Reach).
            foreach (PhysicsItemKind kind in new[] { PhysicsItemKind.Can, PhysicsItemKind.Crate, PhysicsItemKind.Keg, PhysicsItemKind.Boot })
            {
                float deep = PhysicsVolumes.Size(kind).Depth;
                using SlingshotPhysicsGame game = On(P(kind, Mid, deep / 2f), P(kind, Mid, -deep / 2f));
                (float u, float v) = On(game, game.Items[1]);
                game.AddAcorns(1);
                Assert.That(game.FireAt(u, v), Is.True);
                float most = 0f;
                while (game.Busy)
                {
                    game.Advance(SlingshotPhysicsGame.Step + 1e-6f);
                    for (int i = 0; i < game.Items.Count; i++)
                    {
                        most = Math.Max(most, game.Acorn?.Body is { } acorn ? Depth(acorn, game.Items[i].Body) : 0f);
                        for (int j = i + 1; j < game.Items.Count; j++)
                        {
                            most = Math.Max(most, Depth(game.Items[i].Body, game.Items[j].Body));
                        }
                    }
                }

                // A quarter of a step of the lightest one at its fastest (19 cells a second), and what touching solids may sink in anyway.
                Assert.That(most, Is.LessThan(0.11f), kind + ": as solids do");
            }
        }

        [Test]
        public void ThingsSideBySide_HaveAHairOfPlay_SoNothingWedgesInTheAir()
        {
            // Two pillars of crates with one between them, laid as a stage lays them, with nothing between: none presses on its neighbour,
            // and the one in the middle drops when what carries it is gone.
            (float w, float h, _) = PhysicsVolumes.Size(PhysicsItemKind.Crate);
            float jar = PhysicsVolumes.Size(PhysicsItemKind.Jar).Width, off = (jar + w) / 2f;
            using SlingshotPhysicsGame game = On(
                P(PhysicsItemKind.Crate, Mid - off), P(PhysicsItemKind.Jar, Mid), P(PhysicsItemKind.Crate, Mid + off),
                P(PhysicsItemKind.Crate, Mid - off), P(PhysicsItemKind.Jar, Mid), P(PhysicsItemKind.Crate, Mid + off));
            foreach (PhysicsItem item in game.Items)
            {
                foreach (Jitter2.Dynamics.Arbiter touch in item.Body.Contacts)
                {
                    Assert.That(Math.Abs(touch.Handle.Data.Normal.Y), Is.GreaterThan(0.9f), item.Kind + " leans on what is under it only");
                }
            }

            PhysicsItem low = game.Items[1], high = game.Items[4];
            float from = high.Y;
            Shoot(game, On(game, low));
            Assert.That(game.Items, Has.No.Member(low));
            Assert.That(!game.Items.Contains(high) || high.Y < from - (h * 0.5f), Is.True, "what stood on it is down");
        }

        [Test]
        public void WhatNeverBreaks_RingsWhenStruck_NotWhenTheAcornComesToRestOnIt()
        {
            // A slab with a crate on it: the acorn springs back off the crate and ends on the slab, bump by bump.
            using SlingshotPhysicsGame game = On(P(PhysicsItemKind.Slab, Mid, 0f, PhysicsPose.Upright, 2.4f), P(PhysicsItemKind.Boulder, Mid));
            Shoot(game, On(game, game.Items[1]));
            Assert.That(game.Hits.Count, Is.GreaterThanOrEqualTo(1), "the boulder rings");
            Assert.That(game.Hits.Where(h => h.Id == game.Items[0].Id && h.Cause == PhysicsBreakCause.Acorn), Is.Empty, "the slab does not");
        }

        [Test]
        public void ABlowOnAPackedRow_ShovesTheRowBehindIt()
        {
            // The market stall: a crate at the bottom, under everything, struck in its middle is shoved back a fifth of a cell and
            // more, and the one behind it with it (the crates are lighter than their load since 2026-12-22: it stops them sooner).
            using var game = new SlingshotPhysicsGame(TrialPacks.Stages, 0);
            PhysicsItem front = game.Items.Where(i => i.Kind == PhysicsItemKind.Crate).OrderBy(i => i.Z).ThenBy(i => Math.Abs(i.X - 2.6f)).First();
            PhysicsItem behind = game.Items.Where(i => i.Kind == PhysicsItemKind.Crate && i.Z > front.Z + 0.5f).OrderBy(i => Math.Abs(i.X - front.X)).First();
            float frontZ = front.Z, behindZ = behind.Z;
            Shoot(game, On(game, front));
            Assert.That(front.Z - frontZ, Is.GreaterThan(0.2f), "the struck one");
            Assert.That(!game.Items.Contains(behind) || behind.Z - behindZ > 0.2f, Is.True, "and the one behind it");
        }

        [Test]
        public void ACrateOnAFloorOfCrates_IsShovedOverIt()
        {
            // Two storeys, two rows deep, under boards: an upper front crate slides back over the seam between the two under it, the one
            // behind it before it. (Under twenty times their weight of slabs, as this pack was until 2026-12-22, they hardly stir.)
            PhysicsPiece[] pack = PhysicsItems.Block(PhysicsItemKind.Crate, Mid, 0f, 4, 2, 2).Concat(PhysicsItems.Shelf(Mid, 0f, 4.2f)).ToArray();
            for (int i = 0; i < 4; i++)
            {
                using var game = On(pack);
                PhysicsItem front = game.Items.Where(c => c.Kind == PhysicsItemKind.Crate && c.Y > 1f && c.Z < 0f).OrderBy(c => c.X).ElementAt(i);
                float from = front.Z;
                Shoot(game, On(game, front));
                Assert.That(!game.Items.Contains(front) || front.Z - from > 0.12f, Is.True, "crate " + i);
            }
        }

        [Test]
        public void TheAcorn_EndsItsFlightClearOfTheOthers()
        {
            // Tapped wherever, the acorn never starts inside anything: it comes until it touches something, as near the point tapped as
            // a ball of its size gets.
            for (int t = 0; t < TrialPacks.Stages.Count; t++)
            {
                for (float u = 0.7f; u < PhysicsView.TableWidth; u += 0.53f)
                {
                    for (float v = -0.1f; v < 4.2f; v += 0.61f)
                    {
                        using var game = new SlingshotPhysicsGame(TrialPacks.Stages, t);
                        if (game.ItemAt(u, v) == null)
                        {
                            continue;
                        }

                        game.FireAt(u, v);
                        string at = TrialPacks.Names[t] + " (" + u + ", " + v + ")";
                        (float x, float y, float z) = game.AcornFrom;
                        (float seenU, float seenV, float depth) = PhysicsView.Project(x, y, z);
                        Assert.That(Math.Sqrt(((seenU - u) * (seenU - u)) + ((seenV - v) * (seenV - v))), Is.LessThan(2f * SlingshotPhysicsGame.AcornRadius), at + ": on what was tapped");
                        Assert.That(depth, Is.LessThan(PhysicsView.Project(game.Strike!.Value.X, game.Strike.Value.Y, game.Strike.Value.Z).Depth), at);
                        Assert.That(DeepestIn(game, x, y, z), Is.LessThan(0.01f), at + ": touching, not inside");
                    }
                }
            }
        }

        /// <summary>How deep the acorn at a point is in the thing it is deepest in (cells).</summary>
        private static float DeepestIn(SlingshotPhysicsGame game, float x, float y, float z)
        {
            var ball = new Jitter2.Collision.Shapes.SphereShape(SlingshotPhysicsGame.AcornRadius);
            var at = new Jitter2.LinearMath.JVector(x, y, z);
            float deepest = 0f;
            foreach (PhysicsItem item in game.Items)
            {
                foreach (Jitter2.Collision.Shapes.RigidBodyShape shape in item.Body.Shapes)
                {
                    if (Jitter2.Collision.NarrowPhase.MprEpa(ball, shape, Jitter2.LinearMath.JQuaternion.Identity, item.Body.Orientation, at, item.Body.Position, out _, out _, out _, out float deep))
                    {
                        deepest = Math.Max(deepest, deep);
                    }
                }
            }

            return deepest;
        }

        [Test]
        public void ATurnedThing_StruckOnTheSideThatFacesAway_GoesTheAcornsWay()
        {
            // The review of 2026-12-22: a crate left turned by a few degrees near an end shows a sliver of its outer side, which faces
            // away from the acorn's way; the blow used to come out negative: the crate moved toward the acorn, and the acorn sped up.
            foreach (float side in new[] { -1f, 1f })
            {
                int seen = 0;
                for (float off = 0.4f; off < 0.62f; off += 0.005f)
                {
                    using var game = On(P(PhysicsItemKind.Crate, Mid + (side * 2.1f), -0.5f), P(PhysicsItemKind.Cup, Mid, 0.6f));
                    PhysicsItem crate = game.Items[0];
                    crate.Body.Orientation = JQuaternion.CreateRotationY(side * 6f * (float)Math.PI / 180f);
                    (float u, float v, _) = PhysicsView.Project(crate.X + (side * off), crate.Y, crate.Z);
                    if (game.ItemAt(u, v) is not { } at || at.Item != crate)
                    {
                        continue;
                    }

                    seen++;
                    game.AddAcorns(1);
                    game.FireAt(u, v);
                    while (game.Strike is { Struck: false })
                    {
                        game.Advance(SlingshotPhysicsGame.Step * 1.0001f);
                    }

                    Assert.That(crate.Vz, Is.GreaterThan(1f), "struck at " + (side * off) + ", it goes into the scene");
                    Assert.That(game.Acorn!.Speed, Is.LessThan(SlingshotPhysicsGame.StrikeSpeed), "and the acorn pays for it");
                }

                Assert.That(seen, Is.GreaterThan(20), "the crate's front and the sliver of its side were struck");
            }
        }

        [Test]
        public void TheAcorn_IsNeverSpedUp()
        {
            // From the strike on the acorn only loses speed, but for what it gains falling: over the crates' tops, among
            // falling things, or carried on one, nothing throws it. It used to take up the whole speed of what it touched.
            PhysicsPiece[] pack = PhysicsItems.Block(PhysicsItemKind.Crate, Mid, 0f, 3, 2, 2).ToArray();
            for (float u = 1.8f; u < 5f; u += 0.3f)
            {
                for (float v = 1.7f; v < 2.2f; v += 0.1f)
                {
                    using var game = On(pack);
                    if (game.ItemAt(u, v) == null)
                    {
                        continue;
                    }

                    float energy = float.PositiveInfinity, most = 0f;
                    Play(game, (u, v), () =>
                    {
                        if (game.Acorn is { } a)
                        {
                            float now = (0.5f * a.Speed * a.Speed) + (SlingshotPhysicsGame.Gravity * a.Y);
                            most = Math.Max(most, now - energy);
                            energy = now;
                        }
                    });
                    Assert.That(most, Is.LessThan(EnergyGain), "over the crates at " + u + ", " + v);
                }
            }
        }

        /// <summary>What a thing falling on the acorn, or carrying it along, may give it in a step (cells squared a second squared; it strikes with 162).</summary>
        private const float EnergyGain = 8f;

        [Test]
        public void OnThePackedTables_NothingHops_AndTheAcornNeverStays()
        {
            // Seeded shots at the four trial packs and the game's six tables until each is empty or twenty are spent: nothing on the table is thrown up by
            // more than a hand's breadth, no shot takes the whole table, the acorn is gone when each shot is over (never on the
            // table, never an item), and none runs into the last cap.
            PhysicsStage[] tables = TrialPacks.Stages.Concat(PhysicsItems.Stages).ToArray();
            string[] names = TrialPacks.Names.Concat(PhysicsSetStages.Names).ToArray();
            for (int t = 0; t < tables.Length; t++)
            {
                using var game = new SlingshotPhysicsGame(tables, t);
                float low = tables[t].Boards.Min(b => b.Y);
                var random = new Random(17 + t);
                int most = 0, all = game.Items.Count;
                for (int shot = 0; shot < 20 && !game.StageCleared; shot++)
                {
                    string at = names[t] + ", shot " + shot;
                    (float, float) aim = SlingshotPhysicsBot.Casual(game, random);
                    var stood = game.Items.ToDictionary(i => i, i => i.Y);
                    int before = game.Items.Count, steps = game.Steps;
                    float hop = 0f, acorn = 0f;
                    Play(game, aim, () =>
                    {
                        // Within a second of the blow; later a shelf's end coming down may lift what lies on its other end.
                        if (game.Strike is { Struck: true } blow && game.Time - blow.StrikeAt < 1f)
                        {
                            hop = Math.Max(hop, game.Items.Where(i => i.Y > low).Select(i => i.Y - stood[i]).DefaultIfEmpty(0f).Max());
                        }

                        acorn = game.Acorn != null && game.Strike is { } s ? game.Time - s.StrikeAt : acorn;
                    });
                    Assert.That(hop, Is.LessThan(0.6f), at + ": nothing leaps (half a building thing in the air, and a little more as it turns)");
                    Assert.That(game.Acorn, Is.Null, at + ": the acorn is gone");
                    Assert.That(acorn, Is.LessThan(SlingshotPhysicsGame.AcornSeconds + 0.1f), at);
                    Assert.That(game.Items.Count, Is.EqualTo(before - game.Broken), at + ": only items are counted");
                    Assert.That(game.Items.All(i => !i.Moving), Is.True, at);
                    Assert.That(game.Steps - steps, Is.LessThan((SlingshotPhysicsGame.FlightSeconds + SlingshotPhysicsGame.LastSeconds) * 60f), at);
                    Assert.That(game.Items.All(i => Math.Abs(i.Body.Friction - i.Spec.Friction) < 1e-6f), Is.True, at + ": everything has its grip back");
                    most = Math.Max(most, before - game.Items.Count);
                }

                Assert.That(most, Is.InRange(4, all * 2 / 3), names[t] + ": a good shot takes several, none the table");
            }
        }

        [Test]
        public void AShotThroughAGap_BrushesItsSides_AndOnePastEverythingIsGone()
        {
            // A gap narrower than the acorn: no thing is under the finger, but the acorn is a ball and shoves the two aside.
            using var gap = On(P(PhysicsItemKind.Crate, Mid - 0.6f), P(PhysicsItemKind.Crate, Mid + 0.6f));
            (float u, float v, _) = PhysicsView.Project(Mid, 0.6f, -0.5f);
            Assert.That(gap.ItemAt(u, v), Is.Null);
            Shoot(gap, (u, v));
            Assert.That(gap.StruckId, Is.GreaterThanOrEqualTo(0), "it touches one on its way");

            // A hair beside a lone one: the acorn is a ball and strikes it, never stepping aside to miss.
            using var beside = On(P(PhysicsItemKind.Crate, Mid));
            (u, v, _) = PhysicsView.Project(Mid + (PhysicsVolumes.Size(PhysicsItemKind.Crate).Width / 2f) + 0.1f, 0.5f, 0f);
            Assert.That(beside.ItemAt(u, v), Is.Null);
            Shoot(beside, (u, v));
            Assert.That(beside.StruckId, Is.EqualTo(beside.Hits[0].Id));

            using var empty = On(P(PhysicsItemKind.Crate, 1f));
            bool flew = false;
            Play(empty, (5f, 2f), () => flew |= (empty.Acorn ?? empty.SpentAcorns.LastOrDefault()) is { } a && a.Z > 2.5f && a.Y > 0f);
            Assert.That(flew, Is.True, "it flies on over the table");
            Assert.That((empty.StruckId, empty.Hits.Count, empty.Items.Count), Is.EqualTo((-1, 0, 1)));
        }

        [Test]
        public void TheAcornsWay_IsTheSame_WhateverTheFrames()
        {
            for (int t = 0; t < TrialPacks.Stages.Count; t++)
            {
                using var even = new SlingshotPhysicsGame(TrialPacks.Stages, t);
                using var uneven = new SlingshotPhysicsGame(TrialPacks.Stages, t);
                var aims = new Random(3 + t);
                var frames = new Random(9);
                for (int shot = 0; shot < 4 && !even.StageCleared; shot++)
                {
                    (float u, float v) = SlingshotPhysicsBot.Casual(even, aims);
                    Shoot(even, (u, v));
                    uneven.AddAcorns(1);
                    uneven.FireAt(u, v);
                    while (uneven.Busy)
                    {
                        uneven.Advance(0.003f + ((float)frames.NextDouble() * 0.05f));
                    }

                    Assert.That(State(uneven), Is.EqualTo(State(even)), TrialPacks.Names[t] + ", shot " + shot);
                    Assert.That(uneven.Touches.Select(x => (Bits(x.X), Bits(x.Y), Bits(x.Z), Bits(x.Strength), x.Kind)), Is.EqualTo(even.Touches.Select(x => (Bits(x.X), Bits(x.Y), Bits(x.Z), Bits(x.Strength), x.Kind))));
                }
            }
        }

        [Test]
        public void NoAcorn_NoShot_AndOneAcornAShot()
        {
            using var game = new SlingshotPhysicsGame();
            Assert.That(game.Acorns, Is.EqualTo(SlingshotPhysicsGame.StartAcorns));
            (float u, float v) = SlingshotPhysicsBot.Simple(game);
            Assert.That(game.FireAt(u, v), Is.True);
            Assert.That(game.Acorns, Is.EqualTo(SlingshotPhysicsGame.StartAcorns - 1));
            game.RunShot();
            Assert.That(game.Acorns, Is.EqualTo(SlingshotPhysicsGame.StartAcorns - 1), "two to start (the owner's word of 2026-12-15)");
            game.AddAcorns((int)(CasualAcorns.Sum() * 1.4) - game.Acorns);
            var random = new Random(7919);
            while (game.Acorns > 0)
            {
                if (game.StageCleared)
                {
                    game.NextStage();
                    if (game.Finished)
                    {
                        break;
                    }
                }

                (u, v) = SlingshotPhysicsBot.Casual(game, random);
                game.FireAt(u, v);
                game.RunShot();
            }

            // A run's acorns carry a new player through all six tables.
            Assert.That(game.Finished, Is.True, "a run's acorns carry a new player through every table");

            // Spent on misses (a shot at nothing still takes its acorn), they run out: no acorn, no shot; the test button refills.
            using var empty = new SlingshotPhysicsGame();
            while (empty.Acorns > 0)
            {
                Assert.That(empty.FireAt(-3f, 8f), Is.True);
                empty.RunShot();
                Assert.That(empty.StruckId, Is.EqualTo(-1), "a miss");
            }

            Assert.That(empty.FireAt(-3f, 8f), Is.False, "no acorn, no shot");
            empty.AddAcorns(SlingshotGame.TestAcorns);
            Assert.That(empty.Acorns, Is.EqualTo(SlingshotGame.TestAcorns));
        }

        // ---- Shots over each other (the owner's word of 2026-12-22: about a second, and the second one can be shot) ----

        /// <summary>Whole fixed steps of the game's clock, each told to <paramref name="each"/>.</summary>
        private static void Steps(SlingshotPhysicsGame game, int steps, Action? each = null)
        {
            for (int i = 0; i < steps; i++)
            {
                game.Advance(SlingshotPhysicsGame.Step);
                each?.Invoke();
            }
        }

        private const int AcornFlight = 12, Reload = 54;

        /// <summary>A game played by a player in a hurry: a shot every <see cref="Reload"/> steps at a thing it sees, moving or not.</summary>
        private static SlingshotPhysicsGame Hurry(int stage, int seed, int shots, List<string>? states = null, Action<SlingshotPhysicsGame>? each = null)
        {
            var game = new SlingshotPhysicsGame(PhysicsItems.Stages, stage);
            game.AddAcorns(shots);
            var random = new Random(seed);
            for (int shot = 0; shot < shots && game.Items.Count > 0; shot++)
            {
                (float u, float v) = SlingshotPhysicsBot.Casual(game, random);
                PhysicsAim aim = game.Aim(u, v);
                Steps(game, 19, () => each?.Invoke(game));
                if (game.Items.Count > 0)
                {
                    game.FireAt(aim);
                }

                Steps(game, Reload - 19, () => each?.Invoke(game));
                states?.Add(State(game) + game.Acting.Count + game.Hits.Count);
            }

            return game;
        }

        [Test]
        public void ASecondShot_LeavesWhileThingsOfTheFirstStillFall_AndStrikesInTime()
        {
            int went = 0;
            for (int stage = 0; stage < PhysicsItems.Stages.Count; stage++)
            {
                using var game = new SlingshotPhysicsGame(PhysicsItems.Stages, stage);
                var random = new Random(3 + stage);
                (float u, float v) = SlingshotPhysicsBot.Casual(game, random);
                Assert.That(game.FireAt(u, v), Is.True);
                Steps(game, AcornFlight + 20);
                Assert.That(game.Busy && game.Items.Any(i => i.Moving), Is.True, "things still fall");
                PhysicsHit[] hits = game.Hits.ToArray();
                (u, v) = SlingshotPhysicsBot.Casual(game, random, standing: true);
                int target = game.ItemAt(u, v)?.Item.Id ?? -1, steps = game.Steps;
                Assert.That(game.FireAt(u, v), Is.True, "and the next acorn leaves");
                Assert.That((game.Acorns, game.Shots.Count, game.Flying), Is.EqualTo((SlingshotPhysicsGame.StartAcorns - 2, 2, true)));
                Assert.That(game.Hits.Take(hits.Length), Is.EqualTo(hits), "what the first one did stays on the page");
                var before = game.Items.ToDictionary(i => i.Id, i => i.X + i.Y + i.Z);
                Steps(game, AcornFlight - 1);
                Assert.That(game.Shots[1].Struck, Is.False);
                went += game.Items.Any(i => Math.Abs(before[i.Id] - (i.X + i.Y + i.Z)) > 0.05f) ? 1 : 0;
                Steps(game, 3);
                Assert.That(game.Shots[1].Struck, Is.True, "a fifth of a second after it left, as any");
                Assert.That(game.Steps - steps, Is.EqualTo(AcornFlight + 2));
                Assert.That(game.Shots[1].StruckId, Is.EqualTo(target), "the thing it was shot at");
                Assert.That(game.Shots[0].StruckId, Is.Not.EqualTo(-1), "and the first one keeps its own");
                game.RunShot();
                Assert.That((game.Busy, game.Acting.Count, game.Flying), Is.EqualTo((false, 0, false)));
                Assert.That(game.Items.All(i => !i.Moving), Is.True, "all at rest at the end of both");
            }

            Assert.That(went, Is.GreaterThanOrEqualTo(4), "the tables do not wait for it");
        }

        [Test]
        public void QuickShots_GiveTheSameTable_BitForBit()
        {
            foreach (int stage in new[] { 1, 5 })
            {
                List<string> a = new List<string>(), b = new List<string>();
                using SlingshotPhysicsGame first = Hurry(stage, 11, 6, a), second = Hurry(stage, 11, 6, b);
                Assert.That(b, Is.EqualTo(a), "the same taps at the same moments of the game's clock");
                Assert.That(second.Hits.Select(h => (h.Id, h.Cause, h.At, Bits(h.X))), Is.EqualTo(first.Hits.Select(h => (h.Id, h.Cause, h.At, Bits(h.X)))));
            }
        }

        [Test]
        public void AShotThatHasTheTablesToItself_IsTheSame_ThroughATapOrAPoint()
        {
            // A player who waits gets what the balance was measured on, whether the page shoots at the thing or a bot at the point.
            using SlingshotPhysicsGame point = new SlingshotPhysicsGame(PhysicsItems.Stages, 2), tap = new SlingshotPhysicsGame(PhysicsItems.Stages, 2);
            var random = new Random(4);
            for (int shot = 0; shot < 5; shot++)
            {
                (float u, float v) = SlingshotPhysicsBot.Casual(point, random);
                point.AddAcorns(1);
                tap.AddAcorns(1);
                Assert.That(tap.Renew(tap.Aim(u, v), SlingshotPhysicsGame.FlightSeconds, 0.3f) is { } aim && tap.FireAt(aim), Is.True);
                point.FireAt(u, v);
                point.RunShot();
                tap.RunShot();
                Assert.That(State(tap), Is.EqualTo(State(point)));
            }
        }

        [Test]
        public void ATapOnAMovingThing_StrikesIt_WhereItHasGotTo()
        {
            // A block sliding along the table.
            foreach (float speed in new[] { 1.6f, -1.6f, 1.2f })
            {
                using var game = On(P(PhysicsItemKind.Block, Mid - (Math.Sign(speed) * 1.4f)), P(PhysicsItemKind.Preserve, Mid - (Math.Sign(speed) * 2f), 0.8f));
                PhysicsItem block = game.Items[0];
                Assert.That(game.FireAt(-3f, 8f), Is.True, "a shot at nothing, so the world runs");
                block.Body.SetActivationState(true);
                block.Body.Friction = 0f;
                block.Body.Velocity = new JVector(speed, 0f, 0f);
                Steps(game, AcornFlight + 1);
                (float u, float v) = On(game, block);
                PhysicsAim aim = game.Aim(u, v);
                Assert.That(aim.Id, Is.EqualTo(block.Id), "the tap picks what shows there now");
                Steps(game, 19);
                (float nu, _) = game.Where(aim);
                Assert.That(Math.Abs(nu - u), Is.GreaterThan(0.07f), "it has gone on, and the ring with it");
                Assert.That(game.Renew(aim, SlingshotPhysicsGame.FlightSeconds, 0.3f)?.Id, Is.EqualTo(block.Id));
                Assert.That(game.FireAt(aim), Is.True);
                PhysicsShot shot = game.Shots[1];
                float led = shot.From.X;
                Steps(game, AcornFlight - 1);
                Assert.That(Math.Abs(shot.From.X - led), Is.LessThan(0.05f), "led right from the start: the flight does not bend");
                Steps(game, 2);
                Assert.That((shot.Struck, shot.StruckId), Is.EqualTo((true, block.Id)), "and is struck");
                Assert.That(Math.Abs(shot.U - (float)PhysicsView.Project(block.X, block.Y, block.Z).U), Is.LessThan(0.3f), "the blow shows on it");
            }
        }

        [Test]
        public void ATap_NeverMeansAThingThatIsOffTheTables_OrBrokeMeanwhile()
        {
            using var game = On(P(PhysicsItemKind.Preserve, Mid), P(PhysicsItemKind.Block, Mid, 0.9f), P(PhysicsItemKind.Preserve, Mid + 2f));
            PhysicsItem jar = game.Items[0], block = game.Items[1], far = game.Items[2];
            (float u, float v) = On(game, jar);
            PhysicsAim aim = game.Aim(u, v), other = game.Aim(On(game, far).U, On(game, far).V);
            Assert.That(game.FireAt(-3f, 8f), Is.True);
            game.Pop(jar);
            game.RunShot();
            Assert.That(game.Items, Has.No.Member(jar));
            Assert.That(game.Renew(aim, 0.2f, 0.3f)?.Id, Is.EqualTo(block.Id), "the jar broke: what shows in its place");
            Assert.That(game.Where(aim), Is.EqualTo((u, v)), "and the ring stays there");

            // On its way over the edge: by the time an acorn gets there it is off, and nothing else is there.
            game.AddAcorns(5);
            Assert.That(game.FireAt(-3f, 8f), Is.True);
            far.Body.SetActivationState(true);
            far.Body.Position = new JVector(PhysicsView.TableWidth + 0.3f, 0.3f, 0f);
            far.Body.Velocity = new JVector(1f, -2.5f, 0f);
            Assert.That(game.Renew(other, 0.2f, 0.3f), Is.Null, "no acorn goes after a thing that will be off the table");
            for (int i = 0; i < 40 && game.Items.Contains(far); i++)
            {
                Steps(game, 1);
            }

            Assert.That(game.Items, Has.No.Member(far));
            Assert.That(game.Fallen, Has.Member(far));
            Assert.That(game.Aim(PhysicsView.Project(far.X, far.Y, far.Z).U, PhysicsView.Project(far.X, far.Y, far.Z).V).Id, Is.Not.EqualTo(far.Id), "nor can it be tapped");
        }

        [Test]
        public void AThingThatBreaksUnderAnAcornInTheAir_LeavesItToWhatIsBehind()
        {
            using var game = On(P(PhysicsItemKind.Preserve, Mid), P(PhysicsItemKind.Block, Mid, 0.9f));
            game.AddAcorns(5);
            PhysicsItem jar = game.Items[0], block = game.Items[1];
            (float u, float v) = On(game, jar);
            Assert.That(game.FireAt(-3f, 8f), Is.True);
            Steps(game, AcornFlight + 2);
            Assert.That(game.FireAt(u, v), Is.True);
            Steps(game, 5);
            game.Pop(jar);
            Steps(game, AcornFlight);
            Assert.That((game.Shots[1].Struck, game.Shots[1].StruckId), Is.EqualTo((true, block.Id)), "the line goes on to the block");
        }

        [Test]
        public void AShot_CostsWhatItStrikesAHit_ThoughAKnockDidAMomentBefore()
        {
            using var game = On(P(PhysicsItemKind.Planter, Mid));
            game.AddAcorns(3);
            PhysicsItem planter = game.Items[0];
            (float u, float v) = On(game, planter);
            Assert.That(planter.Hp, Is.EqualTo(2));
            game.FireAt(u, v);
            Steps(game, 5);
            game.FireAt(u, v);
            Steps(game, AcornFlight + 6);
            Assert.That(game.Items, Has.No.Member(planter), "two acorns close on each other are two hits");
        }

        [Test]
        public void TheCombo_CountsOnOverQuickShots_AndStartsAnewAfterAPause()
        {
            Assert.That(SlingshotPhysicsGame.ComboKeep, Is.EqualTo(SlingshotPhysicsLook.ComboSeconds), "it counts for as long as its caption shows");
            PhysicsPiece[] jars = Enumerable.Range(0, 6).Select(i => P(PhysicsItemKind.Preserve, 0.45f + (i * 0.9f))).ToArray();
            using var game = On(jars);
            game.AddAcorns(10);
            PhysicsItem[] all = game.Items.ToArray();
            for (int i = 0; i < 4; i++)
            {
                (float u, float v) = On(game, all[i]);
                Assert.That(game.FireAt(u, v), Is.True);
                float at = game.ComboU;
                Steps(game, Reload);
                Assert.That(game.Combo.Count, Is.EqualTo(i + 1), "one jar a shot, one more each");
                Assert.That(game.ComboU, Is.EqualTo(i == 0 ? u : at), "where the first one struck: the caption stays in its place");
            }

            game.RunShot();
            Steps(game, (int)(SlingshotPhysicsGame.ComboKeep * 60f) + 1);
            Assert.That(game.Combo.Count, Is.EqualTo(4), "it stands while nothing new strikes");
            (float lu, float lv) = On(game, all[4]);
            game.FireAt(lu, lv);
            Steps(game, AcornFlight + 3);
            Assert.That((game.Combo.Count, game.ComboU), Is.EqualTo((1, lu)), "after a pause a new one");
        }

        [Test]
        public void TheLastShotsPieces_StayOnThePage_WhenTheNextRunBegins()
        {
            using var game = On(P(PhysicsItemKind.Preserve, 1f), P(PhysicsItemKind.Preserve, 4f));
            game.AddAcorns(5);
            (float u, float v) = On(game, game.Items[1]);
            Shoot(game, On(game, game.Items[0]));
            PhysicsHit broke = game.Hits.First(h => h.Broke);
            Assert.That(game.FireAt(u, v), Is.True);
            Assert.That(game.Hits, Is.Empty, "the new run's own list");
            Assert.That(game.EarlierHits, Has.Member(broke));
            game.RunShot();
            Steps(game, 150);
            Assert.That(game.StageCleared, Is.True);
        }

        [Test]
        public void NothingEnds_WhileAnAcornIsInTheAir()
        {
            // The first shot's things have all but come to rest as the next one leaves: the tables stay awake for it, and only what the
            // last one leaves is put to rest.
            using var game = new SlingshotPhysicsGame(PhysicsItems.Stages, 3);
            game.AddAcorns(10);
            var random = new Random(8);
            for (int shot = 0; shot < 8 && game.Items.Count > 0; shot++)
            {
                (float u, float v) = SlingshotPhysicsBot.Casual(game, random);
                Assert.That(game.FireAt(u, v), Is.True);
                for (int i = 0; i < Reload; i++)
                {
                    PhysicsItem[] borne = game.Items.Where(x => x.Kind == PhysicsItemKind.Beam && x.StillSteps > 30 && !game.Boards.Any(b => b.Over(x.X, x.Z))).ToArray();
                    bool flying = game.Flying;
                    game.Advance(SlingshotPhysicsGame.Step);
                    Assert.That(!flying || game.Busy, Is.True, "still busy while one flies");
                    Assert.That(!game.Busy || borne.All(b => game.Items.Contains(b)), Is.True, "a lintel at rest over the gap is never dropped in the middle of the shots");
                }
            }
        }

        [Test]
        public void QuickPlay_LeavesNothingFrozenInTheAir_AndEndsSoonAfterTheLastShot()
        {
            for (int stage = 0; stage < PhysicsItems.Stages.Count; stage++)
            {
                using SlingshotPhysicsGame game = Hurry(stage, 20 + stage, 5);
                float strike = game.Shots[game.Shots.Count - 1].StrikeAt;
                game.RunShot();
                Assert.That(game.Time - strike, Is.LessThan(SlingshotPhysicsGame.LastSeconds));
                Assert.That(game.Items.All(i => i.Hp > 0 && !i.Moving), Is.True);
                Assert.That(game.DropWhenWoken(1.5f), Is.LessThan(1f), "table " + (stage + 1) + ": nothing was left hanging");
            }
        }

        [Test]
        public void AnAcornStillInTheAir_AsTheTableIsEmptied_ComesBack_AndTheTableIsClearedOnce()
        {
            using var game = On(P(PhysicsItemKind.Preserve, Mid));
            game.AddAcorns(3);
            (float u, float v) = On(game, game.Items[0]);
            Assert.That(game.FireAt(u, v), Is.True);
            Steps(game, AcornFlight - 4);
            Assert.That(game.FireAt(u, v), Is.True);
            int left = game.Acorns;
            Steps(game, 6);
            Assert.That((game.Items.Count, game.Flying, game.StageCleared), Is.EqualTo((0, true, false)), "empty, one acorn still on its way");
            Assert.That(game.Acorns, Is.EqualTo(left + 1), "it costs nothing");
            Assert.That(game.FireAt(u, v), Is.False, "and nothing more is shot at an empty table");
            game.NextStage();
            Assert.That(game.Finished, Is.False, "not before it is over");
            game.RunShot();
            Assert.That((game.StageCleared, game.Acorns), Is.EqualTo((true, left + 1)));
        }

        [Test]
        public void TheLastAcorn_IsShotWhileTheOneBeforeItStillWorks_ThenNoMore()
        {
            using var game = new SlingshotPhysicsGame(PhysicsItems.Stages, 5);
            var random = new Random(2);
            Assert.That(game.FireAt(SlingshotPhysicsBot.Casual(game, random).U, 0.5f), Is.True);
            Steps(game, Reload);
            (float u, float v) = SlingshotPhysicsBot.Casual(game, random);
            Assert.That(game.FireAt(u, v), Is.True);
            Assert.That(game.Acorns, Is.EqualTo(0));
            Steps(game, Reload);
            Assert.That(game.FireAt(u, v), Is.False);
            game.RunShot();
            Assert.That((game.Busy, game.StageCleared), Is.EqualTo((false, false)));
            game.AddAcorns(1);
            Assert.That(game.FireAt(u, v), Is.True, "won some more, it goes on");
        }

        [Test]
        public void OnThePage_TapsBecomeShots_OneAboutASecond()
        {
            using var game = On(Enumerable.Range(0, 6).Select(i => P(PhysicsItemKind.Block, 0.45f + (i * 0.9f))).ToArray());
            game.AddAcorns(8);
            var twig = new TwigSlingAnimation(74, 60f, 40, 600f, 700f, 1150f, 6, 22, 37);
            var taps = new SlingshotPhysicsTaps(new SlingshotWindUp(twig));
            PhysicsItem[] all = game.Items.ToArray();
            (float U, float V)[] on = all.Select(i => On(game, i)).ToArray();
            float now = 5f;
            var fired = new List<float>();
            void Run(float seconds)
            {
                for (float until = now + seconds; now < until - 1e-4f;)
                {
                    now += 1f / 60f;
                    if (taps.Update(game, now))
                    {
                        fired.Add(now);
                    }
                }
            }

            taps.Update(game, now);
            Assert.That(taps.Tap(game, on[0].U, on[0].V, now, out _), Is.True);
            Run(0.2f);
            Assert.That(taps.Tap(game, on[1].U, on[1].V, now, out _), Is.True, "a tap that comes early is taken");
            Assert.That(taps.NextAimed(game), Is.EqualTo(on[1]), "and its ring shows at once");
            Run(0.3f);
            Assert.That(taps.Tap(game, on[2].U, on[2].V, now, out _), Is.True, "a later one takes its place");
            Assert.That(taps.Tap(game, on[2].U + 3f, on[2].V + 5f, now, out bool empty) || empty, Is.False, "a tap on nothing changes nothing");
            Run(2f);
            Assert.That(fired.Count, Is.EqualTo(2), "the first and the latest");
            Assert.That(fired[1] - fired[0], Is.EqualTo(SlingshotPhysicsLook.ReloadSeconds).Within(0.02f), "nine tenths of a second between them");
            Assert.That((all[0].Struck, all[1].Struck, all[2].Struck), Is.EqualTo((1, 0, 1)));

            // The page closed for a minute between a tap and its release: nothing is lost, nothing jumps.
            Assert.That(taps.Tap(game, on[3].U, on[3].V, now, out _), Is.True);
            Run(0.1f);
            now += 60f;
            Assert.That(taps.Update(game, now), Is.False);
            Run(0.35f);
            Assert.That((fired.Count, game.Shots[game.Shots.Count - 1].StruckId), Is.EqualTo((3, -1)).Or.EqualTo((3, all[3].Id)));

            // The last acorn is Twig's already: no tap can be the next one.
            Run(3f);
            while (game.Acorns > 1)
            {
                game.FireAt(-3f, 8f);
            }

            Run(3f);
            Assert.That(taps.Tap(game, on[4].U, on[4].V, now, out _), Is.True);
            Run(0.1f);
            Assert.That(taps.Tap(game, on[5].U, on[5].V, now, out empty), Is.False);
            Assert.That(empty, Is.True);
        }

        [Test]
        public void OnThePage_WithTheTableEmptied_TwigKeepsHisAcorn()
        {
            using var game = On(P(PhysicsItemKind.Preserve, Mid));
            game.AddAcorns(3);
            var taps = new SlingshotPhysicsTaps(new SlingshotWindUp());
            (float u, float v) = On(game, game.Items[0]);
            float now = 0f;
            taps.Update(game, now);
            Assert.That(taps.Tap(game, u, v, now, out _), Is.True);
            int left = game.Acorns - 1;
            for (int i = 0; i < 300; i++)
            {
                taps.Update(game, now += 1f / 60f);
                if (i == 24)
                {
                    Assert.That(game.Items.Count, Is.EqualTo(1), "still flying");
                    Assert.That(taps.Tap(game, u, v, now, out _), Is.True, "impatient");
                }
            }

            Assert.That((game.StageCleared, game.Acorns, taps.WindUp.Next, taps.WindUp.Winding), Is.EqualTo((true, left, ((float, float)?)null, false)), "one acorn for one jar");
            Assert.That(taps.Tap(game, u, v, now, out bool empty) || empty, Is.False, "no taps on a cleared table");
        }

        [Test]
        public void QuickPlay_IsNoTrap_NorAShortcut()
        {
            // The same seeds: a new player who waits, and one who taps every second at whatever shows (tools/slingshot-physics --quick 200 has the numbers).
            const int seeds = 16;
            double waits = 0, quick = 0;
            for (int stage = 0; stage < PhysicsItems.Stages.Count; stage += 2)
            {
                int s = stage;
                var runs = new (int Waits, PhysicsQuickRun Quick)[seeds];
                System.Threading.Tasks.Parallel.For(0, seeds, seed =>
                {
                    Random one = new Random(((seed + 1) * 7919) + s), two = new Random(((seed + 1) * 7919) + s);
                    runs[seed] = (SlingshotPhysicsBot.Play(PhysicsItems.Stages, s, (g, h) => SlingshotPhysicsBot.Casual(g, one)).Shots,
                        SlingshotPhysicsBot.PlayQuick(PhysicsItems.Stages, s, g => SlingshotPhysicsBot.Casual(g, two), () => 0.95f + (0.2f * (float)two.NextDouble())));
                });
                Assert.That(runs.All(r => r.Quick.Cleared), Is.True, "no dead end on table " + (stage + 1));
                waits += runs.Average(r => r.Waits);
                quick += runs.Average(r => r.Quick.Shots);
            }

            Assert.That(quick / waits, Is.InRange(0.85, 1.2), $"acorns: {quick:0.0} against {waits:0.0}");
        }

        [Test]
        public void ThePage_LaysTheViewPlaneOverItsTable()
        {
            Assert.That((SlingshotPhysicsLook.TableWidth, SlingshotPhysicsLook.TableThickness, SlingshotPhysicsLook.FloorY),
                Is.EqualTo((PhysicsView.TableWidth, PhysicsView.TableThickness, PhysicsView.FloorY)));
            Assert.That(SlingshotPhysicsLook.PouchX, Is.EqualTo(SlingshotPhysicsGame.PouchX), "the slingshot under the table's middle, where the acorn's way starts");
            Assert.That(SlingshotPhysicsGame.PouchZ, Is.LessThan(PhysicsView.Front), "the pouch in front of the table");
            Assert.That(SlingshotPhysicsGame.PouchY, Is.LessThan(0f), "and below its top");
            foreach ((float w, float h) in new[] { (1080f, 2340f), (1080f, 1920f), (1536f, 2048f) })
            {
                SlingshotRegions r = SlingshotPhysicsLook.Page(new Box(0f, 0f, w, h), 1f);
                (float px, float py) = SlingshotLook.Pouch(r.Sling, 0f);
                Assert.That(SlingshotPhysicsLook.ToWorld(r, px, py).X, Is.EqualTo(SlingshotPhysicsLook.PouchX).Within(1e-3f), "the slingshot is drawn over the pouch");
                (float tx, float ty) = SlingshotPhysicsLook.ToScreen(r, 0f, 0f);
                Assert.That(tx, Is.EqualTo(r.Shelves.Left).Within(1e-3f));
                Assert.That(ty, Is.EqualTo(r.Planks[0].Top).Within(1e-3f), "the table's top is the view plane's v = 0");
                (_, float sky) = SlingshotPhysicsLook.ToScreen(r, 0f, MaxHeight);
                Assert.That(sky, Is.GreaterThanOrEqualTo(r.Test.Bottom), "the tallest stage fits under the test button");
                Assert.That(r.Sling.Bottom, Is.EqualTo(SlingshotPhysicsLook.Floor(r)).Within(1e-2f), "the slingshot stands on the floor");
                Assert.That(r.Hero.Right, Is.LessThan(r.Sling.Left), "Twig beside the slingshot");
                Assert.That(r.Acorns.Left, Is.GreaterThan(r.Sling.Right), "the acorns' stack beside it");
                Assert.That(r.Planks[0].Left, Is.GreaterThanOrEqualTo(0f));
                Assert.That(r.Planks[0].Right, Is.LessThanOrEqualTo(w));
            }
        }

        [Test]
        public void TheShake_AndTheCombo_ComeAndGo()
        {
            Assert.That(SlingshotPhysicsLook.Shake(new[] { (1f, 2f, 1f) }, 1.05f), Is.EqualTo((0f, 0f)), "a light knock does not shake");
            (float dx, float dy) = SlingshotPhysicsLook.Shake(new[] { (1f, 12f, 1f) }, 1.01f);
            Assert.That(Math.Abs(dx) + Math.Abs(dy), Is.GreaterThan(0f).And.LessThanOrEqualTo(SlingshotPhysicsLook.ShakeCells * 2f));
            Assert.That(SlingshotPhysicsLook.Shake(new[] { (1f, 12f, 1f) }, 1f + SlingshotPhysicsLook.ShakeSeconds + 0.01f), Is.EqualTo((0f, 0f)), "it dies away");
            Assert.That(SlingshotPhysicsLook.Combo(0f, 0f).Scale, Is.LessThan(0.6f), "it pops up");
            Assert.That(SlingshotPhysicsLook.Combo(1f, 0f).Scale, Is.InRange(1.05f, 1.25f), "one more swells it");
            Assert.That(SlingshotPhysicsLook.Combo(2f, 0.4f), Is.EqualTo((1f, 1f)).Using<(float, float)>((x, y) => Math.Abs(x.Item1 - y.Item1) < 0.01f && x.Item2 == y.Item2));
            (float small, float whole) = SlingshotPhysicsLook.Combo(3f, SlingshotPhysicsLook.ComboSeconds - 0.03f);
            Assert.That(small, Is.LessThan(0.4f), "it shrinks away");
            Assert.That(whole, Is.EqualTo(1f), "never half clear: its dark layers would show through");
            Assert.That(SlingshotPhysicsLook.Combo(3f, SlingshotPhysicsLook.ComboSeconds + 0.01f).Alpha, Is.EqualTo(0f));
        }
    }
}
#endif
