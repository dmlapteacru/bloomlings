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
    /// Slingshot+'s skins (the owner's pictures on the volumes, the pilot on the jars of 2026-12-14), engine-free: a side picture's
    /// middle is the front and its seam the back, a cap's picture keeps its top at the back by one affine map, a label is as
    /// wide round the jar as its aspect makes it on the jar's real size, the light laid over a picture is the family's light
    /// compressed (a label keeps its colours), a pictured jar keeps its silhouette and its edge, a break cuts the drawn jar into
    /// pieces that carry its pictures, a break's anchor is ordered as the jar stood, and the renderer builds nothing new frame
    /// to frame.
    /// </summary>
    public class SlingshotPhysicsSkinTests
    {
        private const float Close = 1e-3f;
        private const int N = SlingshotPhysicsVolume.Segments;

        /// <summary>Plain colours; with pictures, a label (picture 0) round the jar's body and a lid (picture 1) on its lid.</summary>
        private sealed class Look : IVolumeLook, IVolumePictures
        {
            public bool Pictured { get; set; } = true;

            public float Aspect { get; set; } = 2.5f;

            public Rgba Shadow => C.GardenShadow;

            public VolumeSkin Skin(in VolumeItem item, int part) => VolumeSkin.Of(part == 0 ? VolumeFamily.Glass : VolumeFamily.Satin, C.LotusFill, C.FxGlass, C.LotusFill);

            public VolumePictures Pictures(in VolumeItem item, int part)
            {
                if (!Pictured || item.Kind != PhysicsItemKind.Jar)
                {
                    return default;
                }

                return part == 0 ? new VolumePictures(0, sideAspect: Aspect, sideTop: 0.25f, sideBottom: 0.85f) : new VolumePictures(-1, top: 1, capShare: 0.97f);
            }

            public void Decorate(VolumeBrush brush, in VolumeItem item, int part, VolumeLayer layer)
            {
            }

            public void DecorateSolid(VolumeBrush brush, int tag, VolumeLayer layer)
            {
            }
        }

        private static VolumeDrawList Draw(Look look, params VolumeItem[] items)
        {
            var renderer = new VolumeRenderer(look);
            renderer.Begin();
            foreach (VolumeItem item in items)
            {
                renderer.Add(item);
            }

            return renderer.Build();
        }

        private static IEnumerable<VolumeCommand> Commands(VolumeDrawList list) => Enumerable.Range(0, list.Count).Select(i => list[i]);

        private static (float U, float V, float S, float T) Vertex(VolumeDrawList list, int i) =>
            (list.Points[i * 2], list.Points[(i * 2) + 1], list.Texels[i * 2], list.Texels[(i * 2) + 1]);

        private static VolumeItem Jar(PhysicsRotation turn) => new VolumeItem(PhysicsItemKind.Jar, PhysicsView.Mid, 0.48f, 0f, turn);

        [Test]
        public void TheWrapsMiddle_IsTheFront_ItsEndsMeetAtTheBack()
        {
            // Ring vertex k sits at the angle k · 2π/N round the axis from +x toward +z: 3N/4 is the front (−z), N/4 the back.
            Assert.That(VolumeBrush.WrapU(3 * N / 4), Is.EqualTo(0.5f).Within(Close), "the front is the picture's middle");
            Assert.That(VolumeBrush.WrapU(N / 4), Is.EqualTo(0f).Within(Close), "the back is the seam");
            VolumeBrush.FacetWrap((N / 4) - 1, out float from, out float to);
            Assert.That(to, Is.EqualTo(1f).Within(Close), "the facet that ends at the back runs to the picture's right end");
            Assert.That(from, Is.LessThan(to));
            Assert.That(VolumeBrush.WrapU((3 * N / 4) + 1), Is.GreaterThan(0.5f), "right of the front (as the viewer sees it) is right on the picture");
            Assert.That(Math.Cos(((3 * N / 4) + 1) * 2.0 * Math.PI / N), Is.GreaterThan(0.0), "that vertex is toward +x, the viewer's right");
        }

        [Test]
        public void AnUprightJarsLabel_RunsLeftToRightAcrossItsFront_ItsMiddleOnTheJarsMiddle()
        {
            VolumeItem jar = Jar(PhysicsRotation.Identity);
            VolumeDrawList list = Draw(new Look { Aspect = 0f }, jar);
            VolumeCommand mesh = Commands(list).Single(c => c.Op == VolumeOp.Mesh && c.Texture == SlingshotPhysicsMatcaps.Picture(0));
            Assert.That(mesh.IndexCount % 3, Is.EqualTo(0));
            var vertices = Enumerable.Range(mesh.First, mesh.Count).Select(i => Vertex(list, i)).ToList();
            Assert.That(vertices.All(v => v.S >= -Close && v.S <= 1f + Close && v.T >= -Close && v.T <= 1f + Close), "texels stay on the picture");

            // A wrap once round: the front half shows, s rising with u from about 0.25 to 0.75, 0.5 under the jar's middle.
            var left = vertices.OrderBy(v => v.U).First();
            var right = vertices.OrderBy(v => v.U).Last();
            Assert.That(left.S, Is.LessThan(right.S));
            Assert.That(left.S, Is.EqualTo(0.25f).Within(0.08f));
            Assert.That(right.S, Is.EqualTo(0.75f).Within(0.08f));
            var middle = vertices.OrderBy(v => Math.Abs(v.U - jar.X)).First();
            Assert.That(middle.S, Is.EqualTo(0.5f).Within(0.03f));

            // Its top is the side's top: higher on the page, smaller t.
            Assert.That(vertices.OrderBy(v => v.V).Last().T, Is.LessThan(vertices.OrderBy(v => v.V).First().T));
        }

        [Test]
        public void ALabel_IsAsWideRoundTheJarAsItsAspectMakesIt_OnTheJarsRealSize()
        {
            foreach (float aspect in new[] { 1.5f, 2.5f })
            {
                var look = new Look { Aspect = aspect };
                VolumeDrawList list = Draw(look, Jar(PhysicsRotation.Identity));
                VolumeCommand mesh = Commands(list).Single(c => c.Op == VolumeOp.Mesh && c.Texture == SlingshotPhysicsMatcaps.Picture(0));
                var vertices = Enumerable.Range(mesh.First, mesh.Count).Select(i => Vertex(list, i)).ToList();

                // The label's window: its picture from top to bottom (t 0–1) over 0.25–0.85 of the side's height, as wide round the
                // side as its aspect on the jar's real size makes it, about the front.
                IReadOnlyList<PhysicsPart> parts = PhysicsVolumes.Parts(PhysicsItemKind.Jar);
                float height = parts[0].Height, radius = parts[0].Width / 2f;
                var front = vertices.Where(v => Math.Abs(v.S - 0.5f) < 0.03f).ToList();
                float top = front.Max(v => v.V), bottom = front.Min(v => v.V);
                Assert.That((top - bottom) / (height * SlingshotPhysicsVolume.Cos), Is.EqualTo(0.6f).Within(0.03f), "aspect " + aspect + ": its height");
                float across = 0.6f * height * aspect / radius;
                float half = Math.Min((float)Math.PI, across / 2f);
                float wide = vertices.Max(v => v.U) - vertices.Min(v => v.U);
                Assert.That(wide, Is.EqualTo(2f * radius * (float)Math.Sin(Math.Min(Math.PI / 2.0, half))).Within(0.03f), "aspect " + aspect + ": as wide round the jar as its aspect makes it");
                Assert.That((vertices.Max(v => v.U) + vertices.Min(v => v.U)) / 2f, Is.EqualTo(PhysicsView.Mid).Within(0.02f), "about the front");
            }
        }

        [Test]
        public void ACapsPicture_KeepsItsTopAtTheBack_ByOneAffineMap()
        {
            // Upright, the lid's back is higher on the page; lying toward the viewer (its top toward the viewer), its back is up.
            foreach (PhysicsRotation turn in new[] { PhysicsRotation.Identity, PhysicsRotation.Of(PhysicsPose.LyingZ), PhysicsRotation.About(0.3f, 1f, 0.2f, 0.7f).After(PhysicsRotation.Of(PhysicsPose.LyingZ)) })
            {
                VolumeItem jar = Jar(turn);
                VolumeDrawList list = Draw(new Look(), jar);
                VolumeCommand cap = Commands(list).Single(c => c.Op == VolumeOp.Mesh && c.Texture == SlingshotPhysicsMatcaps.Picture(1));
                Assert.That(cap.Role, Is.EqualTo(VolumeRole.Cap));
                var all = Enumerable.Range(cap.First, cap.Count).Select(i => Vertex(list, i)).ToList();

                // The cap's flat (its rim rounds over into the side, off the plane).
                var vertices = all.Where(v => Math.Sqrt(((v.S - 0.5) * (v.S - 0.5)) + ((v.T - 0.5) * (v.T - 0.5))) <= 0.28).ToList();
                Assert.That(vertices.Count, Is.GreaterThanOrEqualTo(6));

                // One affine map from the page to the picture: fitted on three vertices, it holds for every one.
                var a = vertices[0];
                var b = vertices.OrderByDescending(v => Math.Abs(((v.U - a.U) * 1f) + ((v.V - a.V) * 0.3f))).First();
                var c = vertices.OrderByDescending(v => Math.Abs(((v.U - a.U) * (b.V - a.V)) - ((v.V - a.V) * (b.U - a.U)))).First();
                float det = ((b.U - a.U) * (c.V - a.V)) - ((c.U - a.U) * (b.V - a.V));
                Assert.That(Math.Abs(det), Is.GreaterThan(1e-4f));
                foreach (var v in vertices)
                {
                    float x = (((v.U - a.U) * (c.V - a.V)) - ((c.U - a.U) * (v.V - a.V))) / det;
                    float y = (((b.U - a.U) * (v.V - a.V)) - ((v.U - a.U) * (b.V - a.V))) / det;
                    Assert.That(a.S + (x * (b.S - a.S)) + (y * (c.S - a.S)), Is.EqualTo(v.S).Within(2e-3f));
                    Assert.That(a.T + (x * (b.T - a.T)) + (y * (c.T - a.T)), Is.EqualTo(v.T).Within(2e-3f));
                }

                // The lid's back (+z of its frame) on the page, and the picture's top.
                (float x0, float y0, float z0) = turn.Rotate(0f, 0.4f, 0f);
                (float xb, float yb, float zb) = turn.Rotate(0f, 0.4f, 0.3f);
                (float bu, float bv, _) = PhysicsView.Project(xb - x0, yb - y0, zb - z0);
                var top = all.OrderBy(v => v.T).First();
                var bottom = all.OrderBy(v => v.T).Last();
                float alongBack = ((top.U - bottom.U) * bu) + ((top.V - bottom.V) * bv);
                Assert.That(alongBack, Is.GreaterThan(0f), "the picture's top toward the lid's back, turn " + turn.X + "," + turn.Y + "," + turn.Z + "," + turn.W);
                Assert.That(top.T, Is.EqualTo(0.5f - (0.5f * 0.97f)).Within(0.02f), "the disc's rim at its share of the picture");
            }
        }

        [Test]
        public void TheLightOverAPicture_IsTheFamilysLight_Compressed()
        {
            // The owner's reference: a label takes at most about 35 % of the body's light (a lid 55 %), so the owner's pictures
            // keep their colours as the jar turns; nothing over a face toward the viewer, darker toward its rim.
            foreach ((float compress, bool vignette) in new[] { (VolumeBrush.LabelLight, true), (VolumeBrush.LidLight, false) })
            {
                VolumeTexture overlay = SlingshotPhysicsMatcaps.Get(SlingshotPhysicsMatcaps.Overlay(VolumeFamily.Glass, C.LotusLine, compress, 0f, vignette));
                byte[] rgba = overlay.Render!(overlay.Width, overlay.Height);
                int size = overlay.Width;
                byte AlphaAt(float nx, float ny)
                {
                    SlingshotPhysicsMatcaps.Texel(nx, ny, out float u, out float v);
                    int x = Math.Min(size - 1, (int)(u * size)), y = Math.Min(size - 1, (int)(v * size));
                    return rgba[(((y * size) + x) * 4) + 3];
                }

                Assert.That(AlphaAt(0f, 0f), Is.LessThanOrEqualTo(20), "nothing much over the front");
                VolumeFamilyLight glass = VolumeFamilyLight.Of(VolumeFamily.Glass);
                float front = (glass.Ka * 0.8f) + (glass.Kd * SlingshotPhysicsMatcaps.LZ);
                float side = glass.Ka * 0.8f;
                float darkest = (1f - side / front) * compress / 0.85f;
                Assert.That(AlphaAt(0.99f, 0f) / 255f, Is.InRange(darkest * 0.5f, (darkest * 1.5f) + (vignette ? 0.15f : 0.02f)), "the side away compressed to " + compress);
            }

            // The same key always makes the same picture, and its id is the key's (never the order asked for).
            int id = SlingshotPhysicsMatcaps.Overlay(VolumeFamily.Glass, C.LotusLine, VolumeBrush.LabelLight, 0.5f, true);
            VolumeTexture made = SlingshotPhysicsMatcaps.Get(id);
            Assert.That(id, Is.EqualTo(SlingshotPhysicsMatcaps.IdOf(made.Key)));
            Assert.That(made.Render!(made.Width, made.Height), Is.EqualTo(made.Render!(made.Width, made.Height)));
        }

        [Test]
        public void APicturedJar_HasTheSameSilhouette_AsAPlainOne_AndItsEdge()
        {
            foreach (PhysicsRotation turn in new[] { PhysicsRotation.Identity, PhysicsRotation.Of(PhysicsPose.LyingX), PhysicsRotation.About(1f, 0.4f, 0.2f, 2.1f) })
            {
                VolumeItem jar = Jar(turn);
                VolumeDrawList plain = Draw(new Look { Pictured = false }, jar);
                var plainOutlines = Commands(plain).Where(c => c.Role == VolumeRole.Outline).Select(c => Enumerable.Range(c.First, c.Count).Select(i => (plain.Points[i * 2], plain.Points[(i * 2) + 1])).ToList()).ToList();
                Assert.That(Commands(plain).Any(c => c.Op == VolumeOp.Mesh && SlingshotPhysicsMatcaps.Get(c.Texture).Picture >= 0), Is.False, "a part without pictures shows none");

                VolumeDrawList pictured = Draw(new Look(), jar);
                var outlines = Commands(pictured).Where(c => c.Role == VolumeRole.Outline).Select(c => Enumerable.Range(c.First, c.Count).Select(i => (pictured.Points[i * 2], pictured.Points[(i * 2) + 1])).ToList()).ToList();
                Assert.That(outlines, Is.EqualTo(plainOutlines));
                Assert.That(Commands(pictured).Count(c => c.Role == VolumeRole.Outline), Is.EqualTo(2), "each part edged along its silhouette");
                Assert.That(Commands(pictured).Where(c => c.Op == VolumeOp.Mesh).All(c => SlingshotPhysicsMatcaps.Has(c.Texture) && c.IndexCount % 3 == 0), Is.True);
                var edges = Commands(pictured).Where(c => c.Role == VolumeRole.Outline && c.Op != VolumeOp.Path).Select(c => c.Color).ToList();
                Assert.That(edges.All(e => SlingshotPhysicsMatcaps.LStar(e.R / 255f, e.G / 255f, e.B / 255f) >= 30f), Is.True, "no dark outline over a picture");
            }
        }

        [Test]
        public void ABreak_CutsTheDrawnJarIntoPiecesThatCarryItsPictures_TheSameEveryTime()
        {
            VolumeItem jar = Jar(PhysicsRotation.About(0f, 1f, 0f, 0.3f));
            var shards = new VolumeShards(new Look());
            shards.Cut(jar, 17);
            Assert.That(shards.Count, Is.InRange(9, 24));
            VolumeDrawList start = shards.At(0f);
            var meshes = Commands(start).Where(c => c.Op == VolumeOp.Mesh).ToList();
            var textures = meshes.Select(m => m.Texture).Distinct().ToList();
            Assert.That(textures, Does.Contain(SlingshotPhysicsMatcaps.Picture(0)).And.Contain(SlingshotPhysicsMatcaps.Picture(1)), "pieces of the label and of the lid");
            Assert.That(textures.Any(t => SlingshotPhysicsMatcaps.Get(t).Key.StartsWith("mc/Shard/", StringComparison.Ordinal)), Is.True, "the glass as shards of its own colour");
            Assert.That(textures, Does.Not.Contain(SlingshotPhysicsMatcaps.Shard()), "never the chips' whole pastels on the big pieces");
            Assert.That(Commands(start).Any(c => c.Role == VolumeRole.Outline || c.Role == VolumeRole.Edge), Is.False, "no outline round a piece");
            foreach (VolumeCommand mesh in meshes.Where(m => SlingshotPhysicsMatcaps.Get(m.Texture).Picture >= 0))
            {
                Assert.That(mesh.IndexCount % 3, Is.EqualTo(0));
                for (int i = mesh.First; i < mesh.First + mesh.Count; i++)
                {
                    Assert.That(start.Texels[i * 2], Is.InRange(-Close, 1f + Close));
                    Assert.That(start.Texels[(i * 2) + 1], Is.InRange(-Close, 1f + Close));
                }
            }

            // At the break they stand where the jar was drawn: within its outline's bounds.
            VolumeDrawList whole = Draw(new Look(), jar);
            var hull = Commands(whole).Where(c => c.Role == VolumeRole.Outline).SelectMany(c => Enumerable.Range(c.First, c.Count)).ToList();
            float pad = SlingshotPhysicsVolume.EdgeWidth;
            float minU = hull.Min(i => whole.Points[i * 2]) - pad, maxU = hull.Max(i => whole.Points[i * 2]) + pad;
            float minV = hull.Min(i => whole.Points[(i * 2) + 1]) - pad, maxV = hull.Max(i => whole.Points[(i * 2) + 1]) + pad;
            for (int i = 0; i < start.PointCount; i++)
            {
                Assert.That(start.Points[i * 2], Is.InRange(minU, maxU));
                Assert.That(start.Points[(i * 2) + 1], Is.InRange(minV, maxV));
            }

            // Later they have flown apart and fallen, and once their time is over nothing is left (the list is reused: read it first).
            float startV = Enumerable.Range(0, start.PointCount).Average(i => start.Points[(i * 2) + 1]);
            float[] at = shards.At(0.3f).Points.Take(shards.At(0.3f).PointCount * 2).ToArray();
            var again = new VolumeShards(new Look());
            again.Cut(jar, 17);
            VolumeDrawList later = again.At(0.3f);
            Assert.That(later.Points.Take(later.PointCount * 2).ToArray(), Is.EqualTo(at), "the same break, the same pieces");
            Assert.That(Enumerable.Range(0, later.PointCount).Average(i => later.Points[(i * 2) + 1]), Is.LessThan(startV), "falling");
            Assert.That(shards.At(VolumeShards.Seconds + 0.01f).Count, Is.EqualTo(0));
        }

        [Test]
        public void ABreaksAnchor_IsOrderedAsTheJarStood_UnderTheSlabItHeld()
        {
            (_, float height, _) = PhysicsVolumes.Size(PhysicsItemKind.Jar);
            var renderer = new VolumeRenderer(new Look());
            renderer.Begin();
            renderer.Add(VolumeItem.Resting(PhysicsItemKind.Jar, PhysicsPose.Upright, PhysicsView.Mid - 1f, 0f));
            renderer.Add(VolumeItem.Resting(PhysicsItemKind.Slab, PhysicsPose.Upright, PhysicsView.Mid, 0f, height, 2.6f));
            renderer.AddAnchor(VolumeItem.Resting(PhysicsItemKind.Jar, PhysicsPose.Upright, PhysicsView.Mid + 1f, 0f), 64);
            VolumeDrawList list = renderer.Build();
            int anchor = Commands(list).ToList().FindIndex(c => c.Op == VolumeOp.Anchor);
            int slab = Commands(list).ToList().FindIndex(c => c.Item == 1);
            Assert.That(anchor, Is.GreaterThanOrEqualTo(0));
            Assert.That(list[anchor].Part, Is.EqualTo(64));
            Assert.That(list[anchor].Count, Is.EqualTo(0), "an anchor draws nothing itself");
            Assert.That(slab, Is.GreaterThan(anchor), "the slab over the popped jar is drawn after its pieces");
            Assert.That(list.ItemAt(PhysicsView.Mid + 1f, 0.3f), Is.EqualTo(-1), "an anchor takes no tap");
        }

        [Test]
        public void TheRenderer_BuildsNothingNew_FrameToFrame()
        {
#if NET5_0_OR_GREATER
            var look = new Look();
            var renderer = new VolumeRenderer(look);
            var shards = new VolumeShards(look);
            var items = new List<VolumeItem>();
            for (int i = 0; i < 8; i++)
            {
                items.Add(new VolumeItem(PhysicsItemKind.Jar, 0.6f + (i * 0.7f), 0.48f, (i % 3) * 0.3f, PhysicsRotation.About(0.2f, 1f, 0.3f * i, 0.4f * i)));
            }

            shards.Cut(items[0], 5);
            void Frame(int f)
            {
                renderer.Begin();
                foreach (VolumeItem item in items)
                {
                    renderer.Add(item);
                }

                renderer.AddAnchor(items[0], 64);
                renderer.Build();
                shards.At(0.01f * (f % 30));
            }

            for (int f = 0; f < 10; f++)
            {
                Frame(f);
            }

            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int f = 0; f < 50; f++)
            {
                Frame(f);
            }

            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.That(allocated, Is.LessThan(1024), "bytes allocated over 50 frames");
#else
            Assert.Ignore("measured where the runtime counts a thread's allocations (the .NET client check)");
#endif
        }
    }
}
