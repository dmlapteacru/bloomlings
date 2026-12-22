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
    /// Slingshot+'s volumes (the owner's "volumetric shapes" of 2026-12-14, lit smoothly since the owner's request of
    /// 2026-12-15), engine-free: the renderer projects as <see cref="PhysicsView"/> does, draws each solid's body as one mesh
    /// that covers the faces toward the viewer and stays inside its collider, draws what is farther first (a jar on a slab
    /// after it, a jar behind a post before it, lying cylinders side by side front last), gives every kind in every pose an
    /// edge of its own hue inside its projected box (darker on the side away from the light), the same list every time
    /// (copied from the frame before or built again), and stays within its budget.
    /// </summary>
    public class SlingshotPhysicsVolumeTests
    {
        [TearDown]
        public void Back() => PhysicsView.CameraDegrees = PhysicsView.GentleCamera;

        private const float Close = 1e-3f;

        /// <summary>The table's middle, where the tests set their things down.</summary>
        private const float Mid = PhysicsView.Mid;

        /// <summary>One plain skin for everything; the front decorations a test asks for.</summary>
        private sealed class PlainLook : IVolumeLook
        {
            public Action<VolumeBrush, VolumeItem, int>? Front { get; set; }

            /// <summary>A detail picture over every surface (null: none).</summary>
            public string? Detail { get; set; }

            public Rgba Shadow => C.GardenShadow;

            public VolumeSkin Skin(in VolumeItem item, int part) => VolumeSkin.Of(VolumeFamily.Wood, C.WoodMid, C.WoodLight, C.WoodDark, Detail);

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

        private static VolumeDrawList Draw(IEnumerable<VolumeItem> items, PlainLook? look = null, bool table = false, bool caches = true)
        {
            var renderer = new VolumeRenderer(look ?? new PlainLook()) { Caches = caches };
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
            var skin = VolumeSkin.Of(VolumeFamily.Wood, C.WoodEdge, C.WoodLight, C.WoodDark);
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
                // An item's shadows lie on what holds it, drawn with that (the table's top, the keg under it).
                if (list[i].Item == item && list[i].Role != VolumeRole.Shadow && list[i].Role != VolumeRole.Contact)
                {
                    return i;
                }
            }

            Assert.Fail("item " + item + " was not drawn");
            return -1;
        }

        private static (float U, float V) Point(VolumeDrawList list, int index) => (list.Points[index * 2], list.Points[(index * 2) + 1]);

        /// <summary>Whether a mesh's triangles cover the view-plane point (u, v).</summary>
        private static bool Covers(VolumeDrawList list, VolumeCommand mesh, float u, float v)
        {
            for (int t = mesh.IndexFirst; t + 2 < mesh.IndexFirst + mesh.IndexCount; t += 3)
            {
                (float au, float av) = Point(list, mesh.First + list.Indices[t]);
                (float bu, float bv) = Point(list, mesh.First + list.Indices[t + 1]);
                (float cu, float cv) = Point(list, mesh.First + list.Indices[t + 2]);
                float d1 = ((u - bu) * (av - bv)) - ((au - bu) * (v - bv));
                float d2 = ((u - cu) * (bv - cv)) - ((bu - cu) * (v - cv));
                float d3 = ((u - au) * (cv - av)) - ((cu - au) * (v - av));
                bool negative = d1 < 0f || d2 < 0f || d3 < 0f, positive = d1 > 0f || d2 > 0f || d3 > 0f;
                if (!(negative && positive))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The tiles a mesh's light picture coordinates fall in (0 the side, 1 the top, 2 the foot of a three-tile picture).</summary>
        private static HashSet<int> Tiles(VolumeDrawList list, VolumeCommand mesh)
        {
            VolumeTexture texture = SlingshotPhysicsMatcaps.Get(mesh.Texture);
            int tiles = texture.Width / texture.Height;
            var found = new HashSet<int>();
            for (int i = mesh.First; i < mesh.First + mesh.Count; i++)
            {
                found.Add(Math.Min(tiles - 1, (int)(list.Texels[i * 2] * tiles)));
            }

            return found;
        }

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
        public void TheEdgeOfABox_IsTheHullOfItsRoundedMesh_OneSoftStripAllRound_DarkerAwayFromTheLight()
        {
            var crate = new VolumeItem(PhysicsItemKind.Crate, 3f, 0.47f, 0.2f, PhysicsRotation.About(0.2f, 1f, 0.1f, 0.6f));
            VolumeDrawList list = Draw(new[] { crate });
            VolumeCommand outline = Commands(list).Single(c => c.Role == VolumeRole.Outline);
            Assert.That(outline.Op, Is.EqualTo(VolumeOp.Path), "the hull for taps, not drawn");

            // The rounded mesh stands inside the box's corners: its hull reaches each bound within the rounding (≤ 0.10 cells).
            (float minU, float minV, float maxU, float maxV) = BoxBounds(crate);
            var points = Enumerable.Range(outline.First, outline.Count).Select(i => Point(list, i)).ToList();
            Assert.That(points.Min(p => p.U), Is.InRange(minU - Close, minU + 0.1f));
            Assert.That(points.Max(p => p.U), Is.InRange(maxU - 0.1f, maxU + Close));
            Assert.That(points.Min(p => p.V), Is.InRange(minV - Close, minV + 0.1f));
            Assert.That(points.Max(p => p.V), Is.InRange(maxV - 0.1f, maxV + Close));

            // One strip of five rows a hull point, its second row on the hull, feathered out by a pixel and in past the edge.
            VolumeCommand strip = Commands(list).Single(c => c.Role == VolumeRole.Edge);
            Assert.That(strip.Op, Is.EqualTo(VolumeOp.Mesh));
            Assert.That(strip.VertexAlpha, Is.True);
            Assert.That(strip.Count, Is.EqualTo(outline.Count * 5));
            var silhouette = Enumerable.Range(0, outline.Count).Select(i => Point(list, strip.First + (i * 5) + 1)).ToList();
            Assert.That(silhouette, Is.EqualTo(points));
            for (int i = 0; i < outline.Count; i++)
            {
                Assert.That(list.Alphas[strip.First + (i * 5)], Is.EqualTo(0), "the feather outside");
                Assert.That(list.Alphas[strip.First + (i * 5) + 1], Is.EqualTo(255), "the silhouette");
                Assert.That(list.Alphas[strip.First + (i * 5) + 4], Is.EqualTo(0), "fading into the body");
            }

            // Its colour at the silhouette: darker on the side away from the light (down and to the right of the page).
            float cu = points.Average(p => p.U), cv = points.Average(p => p.V);
            var lit = new List<float>();
            var away = new List<float>();
            for (int i = 0; i < outline.Count; i++)
            {
                int at = strip.First + (i * 5) + 1;
                float side = ((points[i].U - cu) * SlingshotPhysicsMatcaps.L2X) + ((points[i].V - cv) * SlingshotPhysicsMatcaps.L2Y);
                Rgba c = Texel(strip.Texture, list.Texels[at * 2], list.Texels[(at * 2) + 1]);
                (side > 0.15f ? lit : side < -0.15f ? away : new List<float>()).Add((float)c.Luminance);
            }

            Assert.That(away.Average(), Is.LessThan(lit.Average()));
        }

        /// <summary>A made picture's texel at (s, t) (0–1, nearest), rendered once a picture.</summary>
        private static Rgba Texel(int texture, float s, float t)
        {
            VolumeTexture picture = SlingshotPhysicsMatcaps.Get(texture);
            if (!s_texels.TryGetValue(texture, out byte[]? bytes))
            {
                bytes = picture.Render!(picture.Width, picture.Height);
                s_texels[texture] = bytes;
            }

            int x = Math.Max(0, Math.Min(picture.Width - 1, (int)(s * picture.Width))), y = Math.Max(0, Math.Min(picture.Height - 1, (int)(t * picture.Height)));
            int at = ((y * picture.Width) + x) * 4;
            return new Rgba(bytes[at], bytes[at + 1], bytes[at + 2], bytes[at + 3]);
        }

        private static readonly Dictionary<int, byte[]> s_texels = new Dictionary<int, byte[]>();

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
        public void AnUprightBox_IsOneMesh_CoveringItsFrontAndTop_ItsTopInTheTopsLight()
        {
            foreach (PhysicsItemKind kind in new[] { PhysicsItemKind.Crate, PhysicsItemKind.Slab, PhysicsItemKind.Post })
            {
                VolumeItem item = VolumeItem.Resting(kind, PhysicsPose.Upright, Mid, 0f, 0f, 2f);
                VolumeDrawList list = Draw(new[] { item });
                VolumeCommand body = Commands(list).Single(c => c.Role == VolumeRole.Face);
                Assert.That(body.Op, Is.EqualTo(VolumeOp.Mesh), kind.ToString());
                (float w, float h, float d) = PhysicsVolumes.Size(kind, 2f);
                (float fu, float fv, _) = PhysicsView.Project(item.X, item.Y, item.Z - (d / 2f));
                (float tu, float tv, _) = PhysicsView.Project(item.X, item.Y + (h / 2f), item.Z);
                Assert.That(Covers(list, body, fu, fv), Is.True, kind + ": its front");
                Assert.That(Covers(list, body, tu, tv), Is.True, kind + ": its top");
                Assert.That(Tiles(list, body), Does.Contain(0).And.Contain(1), kind + ": its sides' light and its top's");
            }

            // Turned a little round its upright axis, one side shows too.
            var turned = new VolumeItem(PhysicsItemKind.Crate, Mid, 0.47f, 0f, PhysicsRotation.About(0f, 1f, 0f, 0.5f));
            VolumeDrawList shown = Draw(new[] { turned });
            VolumeCommand mesh = Commands(shown).Single(c => c.Role == VolumeRole.Face);
            (float cw, _, float cd) = PhysicsVolumes.Size(PhysicsItemKind.Crate);
            (float sx, float sy, float sz) = turned.Rotation.Rotate(cw / 2f, 0f, 0f);
            (float su, float sv, _) = PhysicsView.Project(turned.X + (sx * 0.98f), turned.Y + sy, turned.Z + (sz * 0.98f));
            Assert.That(Covers(shown, mesh, su, sv), Is.True, "the side turned toward the viewer");
        }

        [Test]
        public void AnUprightCylinder_ShowsItsTopCap_AndLyingEndOnItsTopToo()
        {
            // One smooth mesh a solid: its side's light and, where its top shows, the top's; never the foot's when it does not.
            VolumeItem upright = VolumeItem.Resting(PhysicsItemKind.Keg, PhysicsPose.Upright, Mid, 0f);
            VolumeDrawList list = Draw(new[] { upright });
            VolumeCommand body = Commands(list).Single(c => c.Role == VolumeRole.Face);
            (_, float h, _) = PhysicsVolumes.Size(PhysicsItemKind.Keg);
            (float tu, float tv, _) = PhysicsView.Project(upright.X, upright.Y + (h / 2f), upright.Z);
            Assert.That(Covers(list, body, tu, tv), Is.True, "the top cap's middle");
            Assert.That(Tiles(list, body), Does.Contain(0).And.Contain(1), "the side and the top");

            // Lying end on, its top faces the viewer (a jar's lid, a keg's or a can's lid, a bottle's neck), never its foot.
            VolumeItem lying = VolumeItem.Resting(PhysicsItemKind.Keg, PhysicsPose.LyingZ, Mid, 0f);
            VolumeDrawList end = Draw(new[] { lying });
            VolumeCommand face = Commands(end).Single(c => c.Role == VolumeRole.Face);
            (float lu, float lv, _) = PhysicsView.Project(lying.X, lying.Y, lying.Z);
            Assert.That(Covers(end, face, lu, lv), Is.True);
            Assert.That(Tiles(end, face), Does.Contain(1), "its top toward the viewer");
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
        public void EveryKindInEveryPose_HasAnEdge_WithinItsProjectedBox()
        {
            // Without the camera, where it holds exactly: through it a plain part's edge is drawn at its middle's scale (the game's things are forms).
            PhysicsView.CameraDegrees = 0f;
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
            // Thirty items of every kind and pose on the table (more than any stage's 22): the painter calls, the vertices and
            // the triangles stay within what a mid phone draws in a frame.
            var items = Sample().ToList();
            for (int i = 0; items.Count < 30; i++)
            {
                var kind = (PhysicsItemKind)(i % Enum.GetValues(typeof(PhysicsItemKind)).Length);
                items.Add(VolumeItem.Resting(kind, (PhysicsPose)(i % 4), 0.6f + ((i % 8) * (PhysicsView.TableWidth - 1.2f) / 7f), (i % 3) - 1f, 0f, 1.2f));
            }

            VolumeDrawList list = Draw(items, table: true);
            var meshes = Commands(list).Where(c => c.Op == VolumeOp.Mesh).ToList();
            Assert.That(meshes.Count, Is.LessThanOrEqualTo(330), "mesh calls");
            Assert.That(meshes.Sum(m => m.Count), Is.LessThanOrEqualTo(30000), "vertices");
            Assert.That(meshes.Sum(m => m.IndexCount), Is.LessThanOrEqualTo(120000), "indices");
            Assert.That(Commands(list).Count(c => c.Op != VolumeOp.Mesh && c.Op != VolumeOp.Anchor), Is.LessThanOrEqualTo(110), "path fills and strokes");
            Assert.That(list.Count, Is.LessThanOrEqualTo(500));
        }

        [Test]
        public void EveryKindsBody_StaysInsideItsColliders_InEveryPose()
        {
            // The drawing is rounded or turned inside the physics' solids (PhysicsVolumes.Parts): no vertex of a body past its
            // collider by more than 0.002 cells.
            const float Slack = 0.002f;
            var outside = new List<string>();
            PhysicsItemKind kind = default;
            PhysicsPose pose = default;
            VolumeBrush.BodyProbe = (b, x, y, z) =>
            {
                float hx = b.Width / 2f, hy = b.Height / 2f, hz = b.Depth / 2f;
                bool inside;
                switch (b.Shape)
                {
                    case PhysicsPartShape.Cylinder:
                    case PhysicsPartShape.Frustum:
                    case PhysicsPartShape.Turned:
                        inside = Math.Abs(y) <= hy + Slack && Math.Sqrt((x * x) + (z * z)) <= b.Radius(y) + Slack;
                        break;
                    case PhysicsPartShape.Ellipsoid:
                        // Under its flats, and inside the whole ball they cut.
                        float whole = hy / b.Foot;
                        inside = Math.Abs(y) <= hy + Slack && Math.Sqrt(((x / hx) * (x / hx)) + ((y / whole) * (y / whole)) + ((z / hz) * (z / hz))) <= 1f + (Slack / Math.Min(hx, Math.Min(hy, hz)));
                        break;
                    case PhysicsPartShape.Roof:
                        // Under both slopes from the eaves (y = −hy at x = ±hx) to the ridge (y = hy at x = 0).
                        inside = Math.Abs(z) <= hz + Slack && y >= -hy - Slack && y <= hy - (2f * hy * Math.Abs(x) / hx) + Slack;
                        break;
                    default:
                        inside = Math.Abs(x) <= hx + Slack && Math.Abs(y) <= hy + Slack && Math.Abs(z) <= hz + Slack;
                        break;
                }

                if (!inside && outside.Count < 10)
                {
                    outside.Add(kind + " " + pose + " " + b.Shape + " (" + x + ", " + y + ", " + z + ")");
                }
            };

            try
            {
                foreach (PhysicsItemKind k in Enum.GetValues(typeof(PhysicsItemKind)))
                {
                    foreach (PhysicsPose p in Enum.GetValues(typeof(PhysicsPose)))
                    {
                        kind = k;
                        pose = p;
                        Draw(new[] { VolumeItem.Resting(k, p, 4f, 0.1f, 0f, 1.6f) }, caches: false);
                    }
                }
            }
            finally
            {
                VolumeBrush.BodyProbe = null;
            }

            Assert.That(outside, Is.Empty);
        }

        [Test]
        public void EveryKindsBody_IsAsBigAsItsColliders()
        {
            // The other half of it: a body drawn smaller than it collides leaves gaps between things that touch and lets what
            // stands on it hang in the air. On every axis each solid's body reaches at least 95% of its collider (a stone's
            // facets are worn in a little more), or comes within a hair of it (a watering can's rose).
            const float Hair = 0.015f;
            var reach = new Dictionary<(PhysicsPartShape, float, float, float), (float X, float Y, float Z)>();
            VolumeBrush.BodyProbe = (b, x, y, z) =>
            {
                var key = (b.Shape, b.Width, b.Height, b.Depth);
                reach.TryGetValue(key, out (float X, float Y, float Z) far);
                reach[key] = (Math.Max(far.X, Math.Abs(x)), Math.Max(far.Y, Math.Abs(y)), Math.Max(far.Z, Math.Abs(z)));
            };

            var small = new List<string>();
            try
            {
                foreach (PhysicsItemKind kind in Enum.GetValues(typeof(PhysicsItemKind)))
                {
                    reach.Clear();
                    Draw(new[] { VolumeItem.Resting(kind, PhysicsPose.Upright, 4f, 0.1f, 0f, 1.6f) }, caches: false);
                    foreach (var ((shape, w, h, d), far) in reach)
                    {
                        float least = shape == PhysicsPartShape.Ellipsoid && kind != PhysicsItemKind.Apple ? 0.88f : 0.95f;
                        bool Short(float reached, float size) => reached < least * size / 2f && reached < (size / 2f) - Hair;
                        if (Short(far.X, w) || Short(far.Y, h) || Short(far.Z, d))
                        {
                            small.Add(kind + " " + shape + " " + (2f * far.X / w) + ", " + (2f * far.Y / h) + ", " + (2f * far.Z / d));
                        }
                    }
                }
            }
            finally
            {
                VolumeBrush.BodyProbe = null;
            }

            Assert.That(small, Is.Empty);
        }

        [Test]
        public void ACachedBuild_IsTheBuildItCopies_AtRestAndMovedWithoutTurning()
        {
            VolumeItem[] stage = Sample().ToArray();
            var cached = new VolumeRenderer(new PlainLook { Detail = "grain" });
            var fresh = new VolumeRenderer(new PlainLook { Detail = "grain" }) { Caches = false };
            (float[] Points, float[] Texels, (VolumeOp, VolumeRole, int, int, int, int, int, int, Rgba)[] Commands) Build(VolumeRenderer r, float shift)
            {
                r.Begin();
                AddTable(r);
                foreach (VolumeItem item in stage)
                {
                    // Moved along all three axes (falling, sliding toward the viewer), never turned.
                    r.Add(new VolumeItem(item.Kind, item.X + shift, item.Y + (0.6f * shift), item.Z - (0.8f * shift), item.Rotation, item.Span, item.Damage, item.Struck, item.Flash, item.Alpha, item.Design, item.Id));
                }

                VolumeDrawList list = r.Build();
                return (list.Points.Take(list.PointCount * 2).ToArray(), list.Texels.Take(list.PointCount * 2).ToArray(), Commands(list).Select(c => (c.Op, c.Role, c.Item, c.Part, c.First, c.Count, c.IndexFirst, c.IndexCount, c.Color)).ToArray());
            }

            Build(cached, 0f);
            var again = Build(cached, 0f);
            Assert.That(cached.Reused, Is.EqualTo(cached.NodeCount), "every solid copied from the frame before");
            var built = Build(fresh, 0f);
            Assert.That(again.Commands, Is.EqualTo(built.Commands));
            Assert.That(again.Points, Is.EqualTo(built.Points));

            var moved = Build(cached, 0.05f);
            var movedBuilt = Build(fresh, 0.05f);
            Assert.That(moved.Commands, Is.EqualTo(movedBuilt.Commands));
            Assert.That(moved.Points.Length, Is.EqualTo(movedBuilt.Points.Length));
            for (int i = 0; i < moved.Points.Length; i++)
            {
                Assert.That(moved.Points[i], Is.EqualTo(movedBuilt.Points[i]).Within(1e-4f), "point " + (i / 2));
                Assert.That(moved.Texels[i], Is.EqualTo(movedBuilt.Texels[i]).Within(1e-4f), "texel " + (i / 2));
            }
        }

        [Test]
        public void TheEdge_KeepsItsFacesHue_AndIsNeverAnInkOutline()
        {
            // The owner's reference: no black or neutral outline; the edge is the shaded surface's own hue there, a little
            // darker (−5 to −12 L*), never lighter than the body beside it.
            var look = new PlainLook();
            foreach (PhysicsItemKind kind in Enum.GetValues(typeof(PhysicsItemKind)))
            {
                VolumeDrawList list = Draw(new[] { VolumeItem.Resting(kind, PhysicsPose.Upright, 4f, 0f, 0f, 1.6f) }, look);
                VolumeSkin skin = look.Skin(default, 0);
                foreach (VolumeCommand strip in Commands(list).Where(c => c.Role == VolumeRole.Edge))
                {
                    VolumeTexture edge = SlingshotPhysicsMatcaps.Get(strip.Texture);
                    int tiles = edge.Width / edge.Height;
                    int body = tiles == 1 ? SlingshotPhysicsMatcaps.Matcap(skin.Family, skin.Side) : SlingshotPhysicsMatcaps.Matcap(skin.Family, skin.TopFamily, skin.Side, skin.Top, skin.Foot);
                    for (int i = 1; i < strip.Count; i += 5)
                    {
                        float s = list.Texels[(strip.First + i) * 2], t = list.Texels[((strip.First + i) * 2) + 1];
                        Rgba e = Texel(strip.Texture, s, t), f = Texel(body, s, t);
                        SlingshotPhysicsMatcaps.ToHsv(e.R / 255f, e.G / 255f, e.B / 255f, out float hue, out _, out float value);
                        SlingshotPhysicsMatcaps.ToHsv(f.R / 255f, f.G / 255f, f.B / 255f, out float faceHue, out _, out float faceValue);
                        float turn = Math.Abs(((hue - faceHue + 540f) % 360f) - 180f);
                        Assert.That(turn, Is.LessThanOrEqualTo(8f), kind + ": the edge's hue");
                        Assert.That(value, Is.InRange(faceValue * 0.85f, faceValue * 1.0f + 0.01f), kind + ": a little darker than the surface there, never ink, never lighter");
                        float drop = SlingshotPhysicsMatcaps.LStar(f.R / 255f, f.G / 255f, f.B / 255f) - SlingshotPhysicsMatcaps.LStar(e.R / 255f, e.G / 255f, e.B / 255f);
                        Assert.That(drop, Is.LessThanOrEqualTo(12f), kind + ": at most the reference's −12 L*");
                        Assert.That(SlingshotPhysicsMatcaps.LStar(e.R / 255f, e.G / 255f, e.B / 255f), Is.GreaterThanOrEqualTo(28f), kind.ToString());
                    }
                }
            }
        }

        [Test]
        public void TheLight_GivesTheReferencesRatios_ByTheWayASurfaceFaces()
        {
            // The owner's reference (R5): against a face toward the viewer, a top ×1.17–1.38, a side turned away ×0.75–0.87 and
            // more saturated, a face turned down ×0.64–0.73.
            Rgba albedo = C.StoneMoss;
            SlingshotPhysicsVolume.ToView(0f, 1f, 0f, out float ux, out float uy, out float uz);
            Rgba front = SlingshotPhysicsMatcaps.Lit(VolumeFamily.Matte, albedo, 0f, 0f, 1f);
            Rgba up = SlingshotPhysicsMatcaps.Lit(VolumeFamily.Matte, albedo, ux, uy, uz);
            Rgba away = SlingshotPhysicsMatcaps.Lit(VolumeFamily.Matte, albedo, 1f, 0f, 0f);
            Rgba down = SlingshotPhysicsMatcaps.Lit(VolumeFamily.Matte, albedo, 0f, -0.7f, 0.714f);
            float Value(Rgba c) => Math.Max(c.R, Math.Max(c.G, c.B)) / 255f;
            float Saturation(Rgba c)
            {
                SlingshotPhysicsMatcaps.ToHsv(c.R / 255f, c.G / 255f, c.B / 255f, out _, out float sat, out _);
                return sat;
            }

            Assert.That(Value(front) / Value(albedo), Is.InRange(0.95f, 1.05f), "a face toward the viewer is its colour");
            Assert.That(Value(up) / Value(front), Is.InRange(1.1f, 1.45f), "the top lighter");
            Assert.That(Value(away) / Value(front), Is.InRange(0.72f, 0.87f), "a side away from the light darker");
            Assert.That(Saturation(away) - Saturation(front), Is.InRange(0.0f, 0.2f), "and more saturated");
            Assert.That(Value(down) / Value(front), Is.InRange(0.6f, 0.78f), "a face turned down darker still");
        }

        [Test]
        public void TheLightPictures_AreTheSameBytesForTheSameKey_AndNeverInkOrGrey()
        {
            // Made once per family and colour, by a key whose hash is its id (never the order they were asked for); every texel
            // above L* 30 and saturated at least 0.06 unless it is near white (a highlight).
            foreach (VolumeFamily family in Enum.GetValues(typeof(VolumeFamily)))
            {
                foreach (Rgba albedo in new[] { C.WoodDark, C.StoneFace, C.TileStone, C.LotusFill, C.ButtonBlue, C.BadgeHard, C.CreamTop, C.StoneMoss })
                {
                    int id = SlingshotPhysicsMatcaps.Matcap(family, albedo);
                    VolumeTexture texture = SlingshotPhysicsMatcaps.Get(id);
                    Assert.That(texture.Key, Is.EqualTo("mc/" + family + "/" + SlingshotPhysicsMatcaps.Hex(albedo)));
                    Assert.That(id, Is.EqualTo(SlingshotPhysicsMatcaps.IdOf(texture.Key)));
                    Assert.That(texture.Height, Is.EqualTo(VolumeFamilyLight.Of(family).Glossy ? SlingshotPhysicsMatcaps.GlossySize : SlingshotPhysicsMatcaps.MatteSize));
                    byte[] bytes = texture.Render!(texture.Width, texture.Height);
                    Assert.That(texture.Render!(texture.Width, texture.Height), Is.EqualTo(bytes), texture.Key);
                    for (int i = 0; i < bytes.Length; i += 4)
                    {
                        float r = bytes[i] / 255f, g = bytes[i + 1] / 255f, b = bytes[i + 2] / 255f;
                        SlingshotPhysicsMatcaps.ToHsv(r, g, b, out _, out float sat, out float value);
                        Assert.That(SlingshotPhysicsMatcaps.LStar(r, g, b), Is.GreaterThanOrEqualTo(30f), texture.Key + " texel " + (i / 4));
                        Assert.That(sat >= 0.05f || value >= 0.9f, Is.True, texture.Key + " texel " + (i / 4) + " is grey");
                    }
                }
            }
        }

        [Test]
        public void TurningItems_BuildNothingNew_FrameToFrame()
        {
#if NET5_0_OR_GREATER
            var renderer = new VolumeRenderer(new PlainLook());
            VolumeItem[] stage = Sample().ToArray();
            void Frame(int f)
            {
                renderer.Begin();
                AddTable(renderer);
                foreach (VolumeItem item in stage)
                {
                    renderer.Add(new VolumeItem(item.Kind, item.X, item.Y, item.Z, item.Rotation.After(PhysicsRotation.About(0f, 1f, 0f, 0.01f * (f % 9))), item.Span, design: item.Design));
                }

                renderer.Build();
            }

            for (int f = 0; f < 20; f++)
            {
                Frame(f);
            }

            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int f = 0; f < 50; f++)
            {
                Frame(f);
            }

            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.LessThan(1024), "bytes allocated over 50 frames of turning items");
#else
            Assert.Ignore("measured where the runtime counts a thread's allocations (the .NET client check)");
#endif
        }

        [Test]
        public void AContactShadow_LiesOnlyUnderAnItemAtRest_StraightAfterWhatHoldsIt()
        {
            (_, float crateH, _) = PhysicsVolumes.Size(PhysicsItemKind.Crate);
            var crate = VolumeItem.Resting(PhysicsItemKind.Crate, PhysicsPose.Upright, Mid, 0f);
            var can = VolumeItem.Resting(PhysicsItemKind.Can, PhysicsPose.Upright, Mid, 0f, crateH);
            VolumeDrawList resting = Draw(new[] { crate, can });
            var commands = Commands(resting).ToList();
            int contact = commands.FindIndex(c => c.Role == VolumeRole.Contact);
            Assert.That(contact, Is.GreaterThan(commands.FindLastIndex(c => c.Item == 0)), "on the crate's top, after the crate");
            Assert.That(contact, Is.LessThan(FirstOf(resting, 1)), "under the can");
            Assert.That(commands[contact].Item, Is.EqualTo(1));

            var moving = new VolumeItem(can.Kind, can.X, can.Y, can.Z, can.Rotation, moving: true);
            Assert.That(Commands(Draw(new[] { crate, moving })).Any(c => c.Role == VolumeRole.Contact), Is.False, "nothing in the air under a falling can");

            // Its foot's middle past the crate's top (only its rim over it): no shadow floating beside the crate.
            (float crateW, _, _) = PhysicsVolumes.Size(PhysicsItemKind.Crate);
            var over = VolumeItem.Resting(PhysicsItemKind.Can, PhysicsPose.Upright, Mid + (crateW / 2f) + 0.12f, 0f, crateH);
            Assert.That(Commands(Draw(new[] { crate, over })).Any(c => c.Role == VolumeRole.Contact), Is.False);
        }

        [Test]
        public void AContactShadow_OnAFlatTop_StaysOnThatTop()
        {
            (float crateW, float crateH, float crateD) = PhysicsVolumes.Size(PhysicsItemKind.Crate);
            var crate = new VolumeItem(PhysicsItemKind.Crate, Mid, crateH / 2f, 0f, PhysicsRotation.About(0f, 1f, 0f, 0.6f));
            var can = VolumeItem.Resting(PhysicsItemKind.Can, PhysicsPose.Upright, Mid + 0.12f, 0.05f, crateH);
            VolumeDrawList list = Draw(new[] { crate, can });
            VolumeCommand contact = Commands(list).Single(c => c.Role == VolumeRole.Contact);
            var turn = PhysicsRotation.About(0f, 1f, 0f, -0.6f);
            for (int i = 0; i < contact.Count; i++)
            {
                // Back from the page to the top's plane (y = the crate's height), then into the crate's frame.
                float u = list.Points[(contact.First + i) * 2], v = list.Points[((contact.First + i) * 2) + 1];
                float z = (v - (crateH * (float)Math.Cos(PhysicsView.Pitch))) / (float)Math.Sin(PhysicsView.Pitch);
                (float x, _, float lz) = turn.Rotate(u - Mid, 0f, z);
                Assert.That(Math.Abs(x), Is.LessThanOrEqualTo((crateW / 2f) + 0.01f));
                Assert.That(Math.Abs(lz), Is.LessThanOrEqualTo((crateD / 2f) + 0.01f));
            }
        }

        [Test]
        public void AKegOnKegs_GetsASoftTouchOnEach_NotAFlatShadow()
        {
            (float w, float h, _) = PhysicsVolumes.Posed(PhysicsItemKind.Keg, PhysicsPose.LyingZ);
            PhysicsRotation lying = PhysicsRotation.Of(PhysicsPose.LyingZ);
            var items = new[]
            {
                new VolumeItem(PhysicsItemKind.Keg, Mid - (w / 2f), h / 2f, 0f, lying),
                new VolumeItem(PhysicsItemKind.Keg, Mid + (w / 2f), h / 2f, 0f, lying),
                new VolumeItem(PhysicsItemKind.Keg, Mid, (h / 2f) + (h * 0.866f), 0f, lying),
            };
            var commands = Commands(Draw(items)).ToList();
            var contacts = commands.Select((c, i) => (c, i)).Where(x => x.c.Role == VolumeRole.Contact).ToList();
            Assert.That(contacts.Count, Is.EqualTo(2), "one on each keg under it");
            foreach ((VolumeCommand c, int at) in contacts)
            {
                Assert.That(c.Item, Is.EqualTo(2));
                Assert.That(commands[at - 1].Item, Is.Not.EqualTo(2), "drawn with the keg it lies on");
                float minU = float.MaxValue, maxU = float.MinValue;
                VolumeDrawList list = Draw(items);
                for (int i = 0; i < c.Count; i++)
                {
                    minU = Math.Min(minU, list.Points[(c.First + i) * 2]);
                    maxU = Math.Max(maxU, list.Points[(c.First + i) * 2]);
                }

                Assert.That(maxU - minU, Is.LessThan(0.4f), "a small touch, not the keg's whole width");
            }
        }

        [Test]
        public void AnItemsDetail_KeepsItsPlace_WhenAnotherBeforeItIsGone()
        {
            var look = new PlainLook { Detail = "grain" };
            var jar = VolumeItem.Resting(PhysicsItemKind.Jar, PhysicsPose.Upright, Mid - 1.5f, 0f, id: 3);
            var crate = VolumeItem.Resting(PhysicsItemKind.Crate, PhysicsPose.Upright, Mid + 1f, 0f, id: 9);
            float[] Texels(VolumeDrawList list, int item)
            {
                VolumeCommand detail = Commands(list).First(c => c.Role == VolumeRole.Detail && c.Item == item);
                return Enumerable.Range(detail.First * 2, detail.Count * 2).Select(i => list.Texels[i]).ToArray();
            }

            Assert.That(Texels(Draw(new[] { crate }, look), 0), Is.EqualTo(Texels(Draw(new[] { jar, crate }, look), 1)), "the crate's grain stays put when the jar before it pops");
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
