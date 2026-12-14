using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Slingshot+'s volumes (the owner's "volumetric shapes" of 2026-12-14), engine-free: the renderer projects as
    /// <see cref="PhysicsView"/> does, shows a solid's faces toward the viewer and never those turned away, draws what is
    /// farther first (a jar on a slab after it, a jar behind a post before it, lying cylinders side by side front last), gives
    /// every kind in every pose an outline inside its projected box, the same list every time, and stays within its budget.
    /// </summary>
    public class SlingshotPhysicsVolumeTests
    {
        private const float Close = 1e-3f;

        /// <summary>The table's middle, where the tests set their things down.</summary>
        private const float Mid = PhysicsView.Mid;

        /// <summary>One plain skin for everything; the front decorations a test asks for.</summary>
        private sealed class PlainLook : IVolumeLook
        {
            public Action<VolumeBrush, VolumeItem, int>? Front { get; set; }

            public Rgba Shadow => C.GardenShadow;

            public VolumeSkin Skin(in VolumeItem item, int part) => new VolumeSkin(C.WoodMid, C.WoodLight, C.WoodDark, C.WoodLine, 0.5f);

            public void Decorate(VolumeBrush brush, in VolumeItem item, int part, VolumeLayer layer)
            {
                if (layer == VolumeLayer.Front)
                {
                    Front?.Invoke(brush, item, part);
                }
            }

            public void DecorateSolid(VolumeBrush brush, int tag, VolumeLayer layer)
            {
            }
        }

        private static VolumeDrawList Draw(IEnumerable<VolumeItem> items, PlainLook? look = null, bool table = false)
        {
            var renderer = new VolumeRenderer(look ?? new PlainLook());
            renderer.Begin();
            if (table)
            {
                AddTable(renderer);
            }

            foreach (VolumeItem item in items)
            {
                renderer.Add(item);
            }

            return renderer.Build();
        }

        private static void AddTable(VolumeRenderer renderer)
        {
            var skin = new VolumeSkin(C.WoodEdge, C.WoodLight, C.WoodDark, C.WoodLine);
            renderer.AddSolid(new VolumeSolid(PhysicsPartShape.Box, PhysicsView.TableWidth / 2f, -PhysicsView.TableThickness / 2f, 0f, PhysicsView.TableWidth, PhysicsView.TableThickness, PhysicsView.TableDepth, PhysicsRotation.Identity, skin, 1, shadow: VolumeShadow.Catches));
        }

        private static IEnumerable<VolumeCommand> Commands(VolumeDrawList list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                yield return list[i];
            }
        }

        /// <summary>Where an item's first command is in the drawing order (its blob shadow on the table is drawn with the table).</summary>
        private static int FirstOf(VolumeDrawList list, int item)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Item == item && list[i].Role != VolumeRole.Shadow)
                {
                    return i;
                }
            }

            Assert.Fail("item " + item + " was not drawn");
            return -1;
        }

        private static (float U, float V) Point(VolumeDrawList list, int index) => (list.Points[index * 2], list.Points[(index * 2) + 1]);

        /// <summary>The page bounds of an item's box: its eight corners turned, placed and projected.</summary>
        private static (float MinU, float MinV, float MaxU, float MaxV) BoxBounds(VolumeItem item)
        {
            (float w, float h, float d) = PhysicsVolumes.Size(item.Kind, item.Span);
            float minU = float.MaxValue, minV = float.MaxValue, maxU = float.MinValue, maxV = float.MinValue;
            for (int i = 0; i < 8; i++)
            {
                (float x, float y, float z) = item.Rotation.Rotate((i & 1) == 0 ? -w / 2f : w / 2f, (i & 2) == 0 ? -h / 2f : h / 2f, (i & 4) == 0 ? -d / 2f : d / 2f);
                (float u, float v, _) = PhysicsView.Project(item.X + x, item.Y + y, item.Z + z);
                minU = Math.Min(minU, u);
                minV = Math.Min(minV, v);
                maxU = Math.Max(maxU, u);
                maxV = Math.Max(maxV, v);
            }

            return (minU, minV, maxU, maxV);
        }

        [Test]
        public void TheOutlineOfABox_IsTheHullOfItsCornersAsPhysicsViewProjectsThem()
        {
            var crate = new VolumeItem(PhysicsItemKind.Crate, 3f, 0.47f, 0.2f, PhysicsRotation.About(0.2f, 1f, 0.1f, 0.6f));
            VolumeDrawList list = Draw(new[] { crate });
            VolumeCommand outline = Commands(list).Single(c => c.Role == VolumeRole.Outline);
            Assert.That(outline.Op, Is.EqualTo(VolumeOp.Stroke));
            (float minU, float minV, float maxU, float maxV) = BoxBounds(crate);
            var points = Enumerable.Range(outline.First, outline.Count).Select(i => Point(list, i)).ToList();
            Assert.That(points.Min(p => p.U), Is.EqualTo(minU).Within(Close));
            Assert.That(points.Max(p => p.U), Is.EqualTo(maxU).Within(Close));
            Assert.That(points.Min(p => p.V), Is.EqualTo(minV).Within(Close));
            Assert.That(points.Max(p => p.V), Is.EqualTo(maxV).Within(Close));
        }

        [Test]
        public void TheViewport_MapsTheViewPlaneToPixelsAndBack()
        {
            var view = VolumeViewport.Fit(new Box(100f, 200f, 900f, 600f), 0f, -1f, 8f, 3f);
            Assert.That(view.Scale, Is.EqualTo(100f).Within(Close));
            Assert.That(view.X(4f), Is.EqualTo(500f).Within(Close));
            Assert.That(view.Y(1f), Is.EqualTo(400f).Within(Close));
            (float u, float v) = view.View(view.X(2.5f), view.Y(-0.75f));
            Assert.That(u, Is.EqualTo(2.5f).Within(Close));
            Assert.That(v, Is.EqualTo(-0.75f).Within(Close));
        }

        [Test]
        public void AnUprightBox_ShowsItsFrontAndTop_NeverItsBackOrBottom()
        {
            foreach (PhysicsItemKind kind in new[] { PhysicsItemKind.Crate, PhysicsItemKind.Slab, PhysicsItemKind.Post })
            {
                VolumeDrawList list = Draw(new[] { VolumeItem.Resting(kind, PhysicsPose.Upright, Mid, 0f, 0f, 2f) });
                var faces = Commands(list).Where(c => c.Role == VolumeRole.Face).Select(c => c.Face).OrderBy(f => f).ToArray();
                Assert.That(faces, Is.EqualTo(new[] { 3, 4 }), kind.ToString());
            }

            // Turned a little round its upright axis, one side shows too; the back and the bottom never.
            var turned = new VolumeItem(PhysicsItemKind.Crate, Mid, 0.47f, 0f, PhysicsRotation.About(0f, 1f, 0f, 0.5f));
            var shown = Commands(Draw(new[] { turned })).Where(c => c.Role == VolumeRole.Face).Select(c => c.Face).ToList();
            Assert.That(shown, Does.Contain(3).And.Contain(4));
            Assert.That(shown.Count, Is.EqualTo(3));
            Assert.That(shown, Does.Not.Contain(2).And.Not.Contain(5));
        }

        [Test]
        public void AnUprightCylinder_ShowsItsTopCap_AndLyingEndOnItsTopToo()
        {
            VolumeDrawList upright = Draw(new[] { VolumeItem.Resting(PhysicsItemKind.Keg, PhysicsPose.Upright, Mid, 0f) });
            var caps = Commands(upright).Where(c => c.Role == VolumeRole.Cap).Select(c => c.Face).ToList();
            Assert.That(caps, Is.EqualTo(new[] { 3 }));
            Assert.That(Commands(upright).Count(c => c.Role == VolumeRole.Face), Is.InRange(2, 10), "the side in a few bands of light");

            // Lying end on, its top faces the viewer (a jar's lid, a keg's or a can's lid, a bottle's neck), never its foot.
            VolumeDrawList lying = Draw(new[] { VolumeItem.Resting(PhysicsItemKind.Keg, PhysicsPose.LyingZ, Mid, 0f) });
            Assert.That(Commands(lying).Where(c => c.Role == VolumeRole.Cap).Select(c => c.Face).ToList(), Is.EqualTo(new[] { 3 }));

            // A jar lying end on shows its gingham lid's top and the body's shoulder round it; a bottle its neck's end over its body's.
            foreach (PhysicsItemKind kind in new[] { PhysicsItemKind.Jar, PhysicsItemKind.Bottle })
            {
                VolumeDrawList jar = Draw(new[] { VolumeItem.Resting(kind, PhysicsPose.LyingZ, Mid, 0f) });
                var shown = Commands(jar).Where(c => c.Role == VolumeRole.Cap).Select(c => (c.Part, c.Face)).ToList();
                Assert.That(shown, Is.EquivalentTo(new[] { (0, 3), (1, 3) }), kind + ": the tops of both its parts, never a foot");
            }
        }

        [Test]
        public void AFartherSolid_IsDrawnBeforeANearerOne()
        {
            var back = VolumeItem.Resting(PhysicsItemKind.Crate, PhysicsPose.Upright, Mid, 0.7f);
            var front = VolumeItem.Resting(PhysicsItemKind.Crate, PhysicsPose.Upright, Mid + 0.3f, -0.7f);
            Assert.That(FirstOf(Draw(new[] { front, back }), 1), Is.LessThan(FirstOf(Draw(new[] { front, back }), 0)));
            Assert.That(FirstOf(Draw(new[] { back, front }), 0), Is.LessThan(FirstOf(Draw(new[] { back, front }), 1)));
        }

        [Test]
        public void AJarStandingOnASlab_IsDrawnAfterIt_EvenAtTheSlabsBackEnd()
        {
            // A slab running back from the viewer, a jar at its far end: the jar's middle is farther than the slab's.
            var slab = VolumeItem.Resting(PhysicsItemKind.Slab, PhysicsPose.Turned, Mid, 0f, 0f, 2.4f);
            (_, float slabH, _) = PhysicsVolumes.Posed(PhysicsItemKind.Slab, PhysicsPose.Turned, 2.4f);
            var jar = VolumeItem.Resting(PhysicsItemKind.Jar, PhysicsPose.Upright, Mid, 0.75f, slabH);
            VolumeDrawList list = Draw(new[] { jar, slab });
            Assert.That(FirstOf(list, 1), Is.LessThan(FirstOf(list, 0)));
        }

        [Test]
        public void AJarBehindAPost_IsDrawnBeforeIt_AndOneInFrontAfterIt()
        {
            var post = VolumeItem.Resting(PhysicsItemKind.Post, PhysicsPose.Upright, Mid, -0.2f);
            var behind = VolumeItem.Resting(PhysicsItemKind.Jar, PhysicsPose.Upright, Mid + 0.35f, 0.55f);
            var before = VolumeItem.Resting(PhysicsItemKind.Jar, PhysicsPose.Upright, Mid - 0.4f, -0.95f);
            VolumeDrawList list = Draw(new[] { post, behind, before });
            Assert.That(FirstOf(list, 1), Is.LessThan(FirstOf(list, 0)), "behind the post");
            Assert.That(FirstOf(list, 2), Is.GreaterThan(FirstOf(list, 0)), "in front of the post");
        }

        [Test]
        public void LyingCylindersSideBySide_TheFrontOneIsDrawnLast()
        {
            // Two cans lying along the table, touching one behind the other; two kegs lying end on, touching side by side.
            float r = PhysicsVolumes.Size(PhysicsItemKind.Can).Width / 2f;
            var far = VolumeItem.Resting(PhysicsItemKind.Can, PhysicsPose.LyingX, Mid, r);
            var near = VolumeItem.Resting(PhysicsItemKind.Can, PhysicsPose.LyingX, Mid + 0.1f, -r);
            VolumeDrawList cans = Draw(new[] { near, far });
            Assert.That(FirstOf(cans, 1), Is.LessThan(FirstOf(cans, 0)));

            float keg = PhysicsVolumes.Size(PhysicsItemKind.Keg).Width;
            VolumeDrawList kegs = Draw(new[] { VolumeItem.Resting(PhysicsItemKind.Keg, PhysicsPose.LyingZ, Mid, 0f), VolumeItem.Resting(PhysicsItemKind.Keg, PhysicsPose.LyingZ, Mid + keg, 0f) });
            Assert.That(Commands(kegs).Count(c => c.Role == VolumeRole.Outline), Is.EqualTo(2));
        }

        [Test]
        public void APyramidOfKegs_DrawsEachUpperKegAfterTheOnesItRestsOn()
        {
            (float w, float h, _) = PhysicsVolumes.Posed(PhysicsItemKind.Keg, PhysicsPose.LyingZ);
            PhysicsRotation lying = PhysicsRotation.Of(PhysicsPose.LyingZ);
            var items = new[]
            {
                new VolumeItem(PhysicsItemKind.Keg, Mid - (w / 2f), h / 2f, 0f, lying),
                new VolumeItem(PhysicsItemKind.Keg, Mid + (w / 2f), h / 2f, 0f, lying),
                new VolumeItem(PhysicsItemKind.Keg, Mid, (h / 2f) + (h * 0.866f), 0f, lying),
            };
            // Added top first: the top keg is item 0, the two under it 1 and 2.
            VolumeDrawList list = Draw(items.Reverse());
            Assert.That(FirstOf(list, 0), Is.GreaterThan(FirstOf(list, 1)).And.GreaterThan(FirstOf(list, 2)));
        }

        [Test]
        public void AnItemPartlyBehindAPost_IsDrawnBeforeIt()
        {
            var post = VolumeItem.Resting(PhysicsItemKind.Post, PhysicsPose.Upright, Mid, -0.4f);
            var crate = VolumeItem.Resting(PhysicsItemKind.Crate, PhysicsPose.Upright, Mid + 0.6f, 0.45f);
            VolumeDrawList list = Draw(new[] { post, crate });
            Assert.That(FirstOf(list, 1), Is.LessThan(FirstOf(list, 0)));
        }

        [Test]
        public void TheTablesTop_TakesTheBlobShadows_BeforeTheItemsOnIt_AndAfterWhatFellBehindIt()
        {
            var standing = VolumeItem.Resting(PhysicsItemKind.Jar, PhysicsPose.Upright, 3f, 0f);
            var fallen = new VolumeItem(PhysicsItemKind.Can, 5f, -1.2f, PhysicsView.Back + 0.6f, PhysicsRotation.Identity);
            VolumeDrawList list = Draw(new[] { standing, fallen }, table: true);
            var commands = Commands(list).ToList();
            int table = commands.FindIndex(c => c.Item < 0);
            int shadow = commands.FindIndex(c => c.Role == VolumeRole.Shadow);
            Assert.That(shadow, Is.GreaterThan(table));
            Assert.That(commands[shadow].Item, Is.EqualTo(0), "only the jar over the table casts one");
            Assert.That(FirstOf(list, 0), Is.GreaterThan(shadow));
            Assert.That(FirstOf(list, 1), Is.LessThan(table), "the can behind the table is hidden by it");
        }

        [Test]
        public void ASlabRestingOnTheTableAtOneEnd_IsDrawnAfterTheTable_AsIsWhatStandsBesideIt()
        {
            // The review of 2026-12-14: a long slab propped up at one end, its other end sunk into the table's top a little
            // deeper than the touch (the physics' slop) with nothing separating them, went by its middle's depth and was drawn
            // under the table, pulling the things round it under the table's top too.
            const float Span = 5.7f, Tilt = 0.205f;
            (float w, float h, _) = PhysicsVolumes.Size(PhysicsItemKind.Slab, Span);
            PhysicsRotation turn = PhysicsRotation.About(0f, 0f, 1f, Tilt);
            float lowest = -((w / 2f) * (float)Math.Sin(Tilt)) - ((h / 2f) * (float)Math.Cos(Tilt));
            var slab = new VolumeItem(PhysicsItemKind.Slab, Mid, -0.045f - lowest, 0.54f, turn, Span);
            var jar = VolumeItem.Resting(PhysicsItemKind.Jar, PhysicsPose.Upright, Mid + 2.5f, 0.54f);
            var bottle = VolumeItem.Resting(PhysicsItemKind.Bottle, PhysicsPose.LyingX, Mid + 0.5f, 0.54f);
            VolumeDrawList list = Draw(new[] { slab, jar, bottle }, table: true);
            var commands = Commands(list).ToList();
            int table = commands.FindIndex(c => c.Item < 0 && c.Role != VolumeRole.Shadow);
            Assert.That(FirstOf(list, 0), Is.GreaterThan(table), "the slab on the table");
            Assert.That(FirstOf(list, 1), Is.GreaterThan(table), "the jar standing on it");
            Assert.That(FirstOf(list, 2), Is.GreaterThan(table), "the bottle lying on it");
        }

        [Test]
        public void ACycle_IsBrokenOnTheCycle_NeverAtWhatWaitsBehindIt()
        {
            // Three solids in a ring (0 before 1 before 2 before 0) and a farther one (3) that the ring's first must be drawn
            // before: the ring is broken at its own farthest solid, and 3 still comes after 0.
            var renderer = new VolumeRenderer(new PlainLook());
            int[] order = renderer.Sorted(new[] { 0.5f, 0.3f, 0.4f, 2f }, new[] { (0, 1), (1, 2), (2, 0), (0, 3) });
            Assert.That(order, Is.EquivalentTo(new[] { 0, 1, 2, 3 }));
            Assert.That(Array.IndexOf(order, 3), Is.GreaterThan(Array.IndexOf(order, 0)), string.Join(", ", order));
            Assert.That(order[0], Is.EqualTo(0), "the ring's farthest first");

            // Without a cycle it is Kahn's order, the farthest ready first.
            Assert.That(renderer.Sorted(new[] { 0.1f, 0.9f, 0.5f }, new[] { (2, 0) }), Is.EqualTo(new[] { 1, 2, 0 }));
        }

        [Test]
        public void TheDrawList_IsTheSameEveryTime()
        {
            VolumeItem[] stage = Sample().ToArray();
            var renderer = new VolumeRenderer(new PlainLook());
            float[] Build(VolumeRenderer r, out VolumeCommand[] commands)
            {
                r.Begin();
                AddTable(r);
                foreach (VolumeItem item in stage)
                {
                    r.Add(item);
                }

                VolumeDrawList list = r.Build();
                commands = Commands(list).ToArray();
                return list.Points.Take(list.PointCount * 2).ToArray();
            }

            float[] first = Build(renderer, out VolumeCommand[] a);
            float[] again = Build(renderer, out VolumeCommand[] b);
            float[] fresh = Build(new VolumeRenderer(new PlainLook()), out VolumeCommand[] c);
            Assert.That(again, Is.EqualTo(first));
            Assert.That(fresh, Is.EqualTo(first));
            Assert.That(b.Select(x => (x.Op, x.Role, x.Item, x.Part, x.First, x.Count, x.Color)), Is.EqualTo(a.Select(x => (x.Op, x.Role, x.Item, x.Part, x.First, x.Count, x.Color))));
            Assert.That(c.Length, Is.EqualTo(a.Length));
        }

        [Test]
        public void EveryKindInEveryPose_HasAnOutline_WithinItsProjectedBox()
        {
            foreach (PhysicsItemKind kind in Enum.GetValues(typeof(PhysicsItemKind)))
            {
                foreach (PhysicsPose pose in Enum.GetValues(typeof(PhysicsPose)))
                {
                    VolumeItem item = VolumeItem.Resting(kind, pose, 4f, 0.1f, 0f, 1.6f);
                    VolumeDrawList list = Draw(new[] { item });
                    var outlines = Commands(list).Where(c => c.Role == VolumeRole.Outline).ToList();
                    string what = kind + " " + pose;
                    Assert.That(outlines.Count, Is.EqualTo(PhysicsVolumes.Parts(kind, 1.6f).Count), what);
                    (float minU, float minV, float maxU, float maxV) = BoxBounds(item);

                    // The watering can's spout runs to its box's corner, so its square end pokes out by half its thickness.
                    float slack = kind == PhysicsItemKind.WateringCan ? 0.05f : Close;
                    foreach (VolumeCommand outline in outlines)
                    {
                        Assert.That(outline.Count, Is.GreaterThan(0), what);
                        if (outline.Op == VolumeOp.Ring)
                        {
                            (float cu, float cv) = Point(list, outline.First);
                            Assert.That(cu - outline.Radius, Is.GreaterThanOrEqualTo(minU - Close), what);
                            Assert.That(cu + outline.Radius, Is.LessThanOrEqualTo(maxU + Close), what);
                            Assert.That(cv - outline.Radius, Is.GreaterThanOrEqualTo(minV - Close), what);
                            Assert.That(cv + outline.Radius, Is.LessThanOrEqualTo(maxV + Close), what);
                            continue;
                        }

                        Assert.That(outline.Count, Is.GreaterThanOrEqualTo(3), what);
                        for (int i = outline.First; i < outline.First + outline.Count; i++)
                        {
                            (float u, float v) = Point(list, i);
                            Assert.That(u, Is.InRange(minU - slack, maxU + slack), what);
                            Assert.That(v, Is.InRange(minV - slack, maxV + slack), what);
                        }
                    }
                }
            }
        }

        [Test]
        public void AJarAndAStone_AreDrawnAtTheirSize_TheSameSolidsScaled()
        {
            // The owner's word of 2026-12-14: "jars of different sizes, stones". Each size is drawn from its own solids (the
            // renderer keeps them by kind and size), its outline as big as its box on the page, in proportion to the size.
            foreach ((PhysicsItemKind kind, float small, float large) in new[]
            {
                (PhysicsItemKind.Jar, PhysicsVolumes.SmallJar, PhysicsVolumes.LargeJar),
                (PhysicsItemKind.Stone, PhysicsVolumes.Pebble, PhysicsVolumes.BigStone),
            })
            {
                var a = VolumeItem.Resting(kind, PhysicsPose.Upright, Mid - 1.5f, 0f, 0f, small);
                var b = VolumeItem.Resting(kind, PhysicsPose.Upright, Mid + 1.5f, 0f, 0f, large);
                VolumeDrawList list = Draw(new[] { a, b });
                float Extent(int item, bool across)
                {
                    float low = float.MaxValue, high = float.MinValue;
                    foreach (VolumeCommand outline in Commands(list).Where(c => c.Role == VolumeRole.Outline && c.Item == item))
                    {
                        for (int i = outline.First; i < outline.First + outline.Count; i++)
                        {
                            (float u, float v) = Point(list, i);
                            low = Math.Min(low, across ? u : v);
                            high = Math.Max(high, across ? u : v);
                        }
                    }

                    return high - low;
                }

                Assert.That(Commands(list).Count(c => c.Role == VolumeRole.Outline && c.Item == 0), Is.EqualTo(PhysicsVolumes.Parts(kind, small).Count), kind + ": the same solids at every size");
                Assert.That(Extent(1, true) / Extent(0, true), Is.EqualTo(large / small).Within(6).Percent, kind + ": its width in proportion to its size");
                Assert.That(Extent(1, false) / Extent(0, false), Is.EqualTo(large / small).Within(6).Percent, kind + ": its height too");
                foreach (VolumeItem item in new[] { a, b })
                {
                    // A stone's facets are jittered inward by up to a tenth: it is a little narrower than its box.
                    (float minU, _, float maxU, _) = BoxBounds(item);
                    Assert.That(Extent(item.X < Mid ? 0 : 1, true), Is.InRange(0.88f * (maxU - minU), maxU - minU + Close), kind + " " + item.Span + ": as wide as its box on the page");
                }
            }
        }

        [Test]
        public void AHalfBall_IsTheHalfItNames_WhereverItsRimTurnsAway()
        {
            // The lower half of an upright ball: its rim's back half faces away, and the region must follow the bottom of the
            // silhouette, not the top.
            var look = new PlainLook { Front = (b, item, part) => b.SphereCap(0f, -1f, 0f, 0f, C.MedalGold) };
            var ball = VolumeItem.Resting(PhysicsItemKind.Ball, PhysicsPose.Upright, Mid, 0f);
            VolumeDrawList list = Draw(new[] { ball }, look);
            VolumeCommand half = Commands(list).Single(c => c.Role == VolumeRole.Decal);
            (float _, float cv, _) = PhysicsView.Project(ball.X, ball.Y, ball.Z);
            float r = PhysicsVolumes.Size(PhysicsItemKind.Ball).Width / 2f;
            var points = Enumerable.Range(half.First, half.Count).Select(i => Point(list, i)).ToList();
            Assert.That(points.Min(p => p.V), Is.EqualTo(cv - r).Within(0.02f), "it reaches the bottom of the silhouette");
            Assert.That(points.Max(p => p.V), Is.LessThan(cv + (r * 0.3f)), "and stays in the lower part");
        }

        [Test]
        public void ATapOnThePage_FindsTheItemDrawnOnTopThere()
        {
            var post = VolumeItem.Resting(PhysicsItemKind.Post, PhysicsPose.Upright, Mid, -0.2f);
            var behind = VolumeItem.Resting(PhysicsItemKind.Jar, PhysicsPose.Upright, Mid + 0.35f, 0.55f);
            var ball = VolumeItem.Resting(PhysicsItemKind.Ball, PhysicsPose.Upright, Mid + 2f, 0f);
            VolumeDrawList list = Draw(new[] { post, behind, ball });
            (float pu, float pv, _) = PhysicsView.Project(post.X, post.Y, post.Z - 0.3f);
            Assert.That(list.ItemAt(pu, pv), Is.EqualTo(0), "the post hides the jar where they overlap");
            (float ju, float jv, _) = PhysicsView.Project(behind.X + 0.3f, behind.Y, behind.Z - 0.4f);
            Assert.That(list.ItemAt(ju, jv), Is.EqualTo(1), "the jar where the post does not cover it");
            (float bu, float bv, _) = PhysicsView.Project(ball.X, ball.Y, ball.Z);
            Assert.That(list.ItemAt(bu, bv), Is.EqualTo(2));
            Assert.That(list.ItemAt(1f, 5f), Is.EqualTo(-1));
        }

        [Test]
        public void AFlashAndAnAlpha_ShowInTheList()
        {
            var crate = VolumeItem.Resting(PhysicsItemKind.Crate, PhysicsPose.Upright, Mid, 0f);
            Assert.That(Commands(Draw(new[] { crate })).Any(c => c.Role == VolumeRole.Flash), Is.False);
            Assert.That(Commands(Draw(new[] { crate.With(0, 0, 0.8f) })).Count(c => c.Role == VolumeRole.Flash), Is.EqualTo(1));
            Assert.That(Commands(Draw(new[] { crate.With(0, 0, 0f, 0.5f) })).All(c => c.Color.A <= 128), Is.True);
        }

        [Test]
        public void ABusyStage_StaysWithinItsDrawingBudget()
        {
            var items = Sample().ToList();
            for (int i = 0; items.Count < 30; i++)
            {
                var kind = (PhysicsItemKind)(i % Enum.GetValues(typeof(PhysicsItemKind)).Length);
                items.Add(VolumeItem.Resting(kind, (PhysicsPose)(i % 4), 0.6f + ((i % 8) * (PhysicsView.TableWidth - 1.2f) / 7f), (i % 3) - 1f, 0f, 1.2f));
            }

            VolumeDrawList list = Draw(items, table: true);
            Assert.That(list.Count, Is.LessThanOrEqualTo(1500));
        }

        /// <summary>A sample stage: mossy posts and slabs framing jars, a pyramid of kegs on top, a crate, a can and a boot in front.</summary>
        private static IEnumerable<VolumeItem> Sample()
        {
            yield return VolumeItem.Resting(PhysicsItemKind.Post, PhysicsPose.Upright, Mid - 1.95f, 0f);
            yield return VolumeItem.Resting(PhysicsItemKind.Post, PhysicsPose.Upright, Mid + 1.95f, 0f);
            yield return VolumeItem.Resting(PhysicsItemKind.Slab, PhysicsPose.Upright, Mid, 0f, 0f, 3.3f);
            for (int i = 0; i < 3; i++)
            {
                yield return VolumeItem.Resting(PhysicsItemKind.Jar, PhysicsPose.Upright, Mid - 0.9f + (0.9f * i), 0f, 0.52f);
            }

            yield return VolumeItem.Resting(PhysicsItemKind.Slab, PhysicsPose.Upright, Mid, 0f, 1.56f, 4.6f);
            (float w, float h, _) = PhysicsVolumes.Posed(PhysicsItemKind.Keg, PhysicsPose.LyingZ);
            for (int row = 0; row < 3; row++)
            {
                for (int i = 0; i < 3 - row; i++)
                {
                    float x = Mid + ((i - ((2 - row) / 2f)) * w);
                    yield return new VolumeItem(PhysicsItemKind.Keg, x, 2.08f + (h / 2f) + (row * h * 0.866f), 0f, PhysicsRotation.Of(PhysicsPose.LyingZ));
                }
            }

            yield return VolumeItem.Resting(PhysicsItemKind.Crate, PhysicsPose.Upright, Mid - 2.5f, -0.6f);
            yield return VolumeItem.Resting(PhysicsItemKind.Can, PhysicsPose.Upright, Mid + 1.9f, -0.7f);
            yield return VolumeItem.Resting(PhysicsItemKind.Boot, PhysicsPose.Upright, Mid + 2.75f, 0.3f);
        }
    }
}
