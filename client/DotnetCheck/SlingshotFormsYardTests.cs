using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The yard's things of Slingshot+ as whole forms (<see cref="SlingshotFormsYard"/>) against what the physics collides
    /// (<see cref="PhysicsVolumes.Parts"/>): every look of every kind, whole and struck, keeps inside its colliders but for a
    /// perch or a loop, and is as big as they are; none is too heavy; a form's key tells its looks apart and costs nothing to ask.
    /// </summary>
    public class SlingshotFormsYardTests
    {
        private sealed class Yard : IVolumeForms
        {
            public long FormKey(in VolumeItem item) => SlingshotFormsYard.Key(item);

            public void Form(VolumeModelBuilder m, in VolumeItem item) => SlingshotFormsYard.Form(m, item);
        }

        private static readonly PhysicsItemKind[] Kinds =
        {
            PhysicsItemKind.Crate, PhysicsItemKind.Plank, PhysicsItemKind.Birdhouse, PhysicsItemKind.Keg, PhysicsItemKind.Ball, PhysicsItemKind.Yarn,
            PhysicsItemKind.Boot, PhysicsItemKind.Slab, PhysicsItemKind.Post, PhysicsItemKind.Boulder, PhysicsItemKind.Stone, PhysicsItemKind.Brick,
        };

        private static IEnumerable<VolumeItem> Items()
        {
            foreach (PhysicsItemKind kind in Kinds)
            {
                float[] spans = kind == PhysicsItemKind.Stone ? new[] { PhysicsVolumes.Pebble, PhysicsVolumes.Cobble, PhysicsVolumes.BigStone }
                    : PhysicsVolumes.Spans(kind) ? new[] { 1f, 2.4f, 5.6f } : new[] { 0f };
                foreach (float span in spans)
                {
                    var seen = new HashSet<int>();
                    for (int id = 0; id < 200 && seen.Count < SlingshotFormsYard.Looks(kind); id++)
                    {
                        var item = new VolumeItem(kind, 0f, 0f, 0f, PhysicsRotation.Identity, span, id: id);
                        if (seen.Add(SlingshotFormsYard.Look(item)))
                        {
                            yield return item;
                            if (PhysicsItems.Of(kind).Breakable)
                            {
                                yield return item.With(1, 1, 0f);
                            }
                        }
                    }

                    Assert.That(seen.Count, Is.EqualTo(SlingshotFormsYard.Looks(kind)), kind + ": every look turns up among a stage's ids");
                }
            }
        }

        private static VolumeModel Build(in VolumeItem item)
        {
            var m = new VolumeModelBuilder();
            new Yard().Form(m, item);
            return m.Build();
        }

        private static string Name(in VolumeItem item) => item.Kind + " " + item.Span + " look " + SlingshotFormsYard.Look(item) + (item.Damage > 0 ? " struck" : string.Empty);

        /// <summary>How far a point of an item's frame is outside a solid of it (0 inside).</summary>
        private static float Past(in PhysicsPart part, float x, float y, float z)
        {
            x -= part.X;
            y -= part.Y;
            z -= part.Z;
            float hx = part.Width / 2f, hy = part.Height / 2f, hz = part.Depth / 2f;
            switch (part.Shape)
            {
                case PhysicsPartShape.Sphere:
                    return Math.Max(0f, MathF.Sqrt((x * x) + (y * y) + (z * z)) - hx);
                case PhysicsPartShape.Turned:
                    return Math.Max(0f, Math.Max(Math.Abs(y) - hy, MathF.Sqrt((x * x) + (z * z)) - (hx * part.Profile!.At(y / hy))));
                case PhysicsPartShape.Ellipsoid:
                {
                    float whole = hy / part.Foot, r = MathF.Sqrt(((x / hx) * (x / hx)) + ((y / whole) * (y / whole)) + ((z / hz) * (z / hz)));
                    return Math.Max(0f, Math.Max(Math.Abs(y) - hy, (r - 1f) * Math.Min(hx, Math.Min(whole, hz))));
                }

                case PhysicsPartShape.Roof:
                {
                    float slope = MathF.Atan2(2f * hy, hx), over = (y - (hy - (2f * hy * Math.Abs(x) / hx))) * MathF.Cos(slope);
                    return Math.Max(0f, Math.Max(over, Math.Max(Math.Abs(z) - hz, -hy - y)));
                }

                default:
                    return Math.Max(0f, Math.Max(Math.Abs(x) - hx, Math.Max(Math.Abs(y) - hy, Math.Abs(z) - hz)));
            }
        }

        [Test]
        public void EveryForm_StaysInsideItsColliders_AndIsAsBigAsThey()
        {
            foreach (VolumeItem item in Items())
            {
                // What may stand out: a bird's beak and a perch, a boot's instep and loop, a yarn's loose end, a struck keg's snapped staves; else a nail's head.
                float slack = item.Kind switch { PhysicsItemKind.Birdhouse => 0.17f, PhysicsItemKind.Boot => 0.08f, PhysicsItemKind.Yarn => 0.145f, PhysicsItemKind.Keg when item.Damage > 0 => 0.065f, _ => 0.011f };
                VolumeModel m = Build(item);
                IReadOnlyList<PhysicsPart> parts = PhysicsVolumes.Parts(item.Kind, item.Span);
                float worst = 0f, rx = 0f, ry = 0f, rz = 0f;
                for (int i = 0; i < m.VertexCount; i++)
                {
                    (float x, float y, float z) = m.Vertex(i);
                    (rx, ry, rz) = (Math.Max(rx, Math.Abs(x)), Math.Max(ry, Math.Abs(y)), Math.Max(rz, Math.Abs(z)));
                    float past = float.MaxValue;
                    foreach (PhysicsPart part in parts)
                    {
                        past = Math.Min(past, Past(part, x, y, z));
                    }

                    worst = Math.Max(worst, past);
                }

                Assert.That(worst, Is.LessThanOrEqualTo(slack), Name(item) + ": past its colliders");
                (float w, float h, float d) = PhysicsVolumes.Size(item.Kind, item.Span);
                float least = item.Kind is PhysicsItemKind.Stone or PhysicsItemKind.Boulder ? 0.88f : 0.94f;
                Assert.That(2f * rx / w, Is.GreaterThanOrEqualTo(least), Name(item) + ": narrower than it collides");
                Assert.That(2f * ry / h, Is.GreaterThanOrEqualTo(least), Name(item) + ": lower than it collides");
                Assert.That(2f * rz / d, Is.GreaterThanOrEqualTo(least), Name(item) + ": thinner than it collides");
            }
        }

        [Test]
        public void NoForm_IsTooHeavy_AndEveryTriangleHasASizeOnItsSheet()
        {
            foreach (VolumeItem item in Items())
            {
                VolumeModel m = Build(item);
                Assert.That(m.VertexCount, Is.LessThanOrEqualTo(2000), Name(item));
                Assert.That(m.FlatOnSheet, Is.Zero, Name(item));
            }
        }

        [Test]
        public void AKey_TellsTheLooksApart_StaysAPiecesOwn_AndCostsNothing()
        {
            var yard = new Yard();
            var keys = new Dictionary<long, string>();
            var items = new List<VolumeItem>(Items());
            foreach (VolumeItem item in items)
            {
                long key = yard.FormKey(item);
                Assert.That(key, Is.GreaterThanOrEqualTo(0L));
                Assert.That(keys.TryAdd(key, Name(item)), Is.True, Name(item) + " has the key of " + keys[key]);
                var turned = new VolumeItem(item.Kind, 3f, 2f, 1f, PhysicsRotation.About(0f, 1f, 0f, 1f), item.Span, item.Damage, 5, 0.5f, 1f, 0, item.Id, true);
                Assert.That(yard.FormKey(turned), Is.EqualTo(key), "a turn, a place or a flash is no other form");
            }

            Assert.That(yard.FormKey(new VolumeItem(PhysicsItemKind.Jar, 0f, 0f, 0f, PhysicsRotation.Identity)), Is.EqualTo(-1L), "not the yard's");

            // The acorn and what tumbles out of a crate share the forms' one store with the laid table's things, whose keys start at their kind from bit 40
            // on (SlingshotFormsTable.Key): once a plate was drawn as an egg and a vase as a carrot.
            const long PastEveryKind = 1L << 48;
            int things = 0;
            for (int design = 1; yard.FormKey(new VolumeItem(VolumeItem.NoKind, 0f, 0f, 0f, PhysicsRotation.Identity, design: design)) is long key and >= 0L; design++)
            {
                Assert.That(key, Is.GreaterThanOrEqualTo(PastEveryKind), "thing " + design);
                Assert.That(keys.TryAdd(key, "thing " + design), Is.True);
                things++;
            }

            Assert.That(things, Is.GreaterThanOrEqualTo(7), "the acorn, an apple, an egg, a carrot, straw and two hoops");
            long before = GC.GetAllocatedBytesForCurrentThread(), sum = 0;
            for (int i = 0; i < 10000; i++)
            {
                sum += yard.FormKey(items[i % items.Count]);
            }

            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.LessThan(64L), sum.ToString());
        }

        /// <summary>A look with the yard's forms.</summary>
        private sealed class YardLook : IVolumeLook, IVolumeForms, IVolumeBreaks
        {
            private readonly Yard _yard = new Yard();

            public VolumeBreak Break(in VolumeItem item) => SlingshotFormsYard.Break(item);

            public Rgba Shadow => DesignTokens.Colors.GardenShadow;

            public VolumeSkin Skin(in VolumeItem item, int part) => default;

            public void Decorate(VolumeBrush brush, in VolumeItem item, int part, VolumeLayer layer)
            {
            }

            public void DecorateSolid(VolumeBrush brush, int tag, VolumeLayer layer)
            {
            }

            public long FormKey(in VolumeItem item) => _yard.FormKey(item);

            public void Form(VolumeModelBuilder m, in VolumeItem item) => _yard.Form(m, item);
        }

        [Test]
        public void EveryForm_CarriesItsGlintsOnItsSheet_SoItIsDrawnInOneCall()
        {
            foreach (VolumeItem item in Items())
            {
                Assert.That(Build(item).GlintsOnSheet, Is.True, Name(item));
            }
        }

        [Test]
        public void ACrateThatCarriesSomething_HasALid_AndAnOpenOneShowsWhatIsInIt()
        {
            for (int look = 0; look < SlingshotFormsYard.Looks(PhysicsItemKind.Crate); look++)
            {
                VolumeItem Crate(bool open) => new VolumeItem(PhysicsItemKind.Crate, 0f, 0f, 0f, PhysicsRotation.Identity, design: SlingshotFormsYard.DesignOf(look, open));
                bool Lid(VolumeModel m)
                {
                    // A level triangle at its top over its middle.
                    for (int t = 0; t < m.TriangleCount; t++)
                    {
                        (int a, int b, int c) = m.Triangle(t);
                        (float ax, float ay, float az) = m.Vertex(a);
                        (float bx, float by, float bz) = m.Vertex(b);
                        (float cx, float cy, float cz) = m.Vertex(c);
                        float x = 0.03f, z = 0.05f, d = ((bx - ax) * (cz - az)) - ((cx - ax) * (bz - az)), wb = (((x - ax) * (cz - az)) - ((cx - ax) * (z - az))) / d, wc = (((bx - ax) * (z - az)) - ((x - ax) * (bz - az))) / d;
                        if (Math.Min(ay, Math.Min(by, cy)) > 0.46f && Math.Abs(d) > 1e-6f && wb >= 0f && wc >= 0f && wb + wc <= 1f)
                        {
                            return true;
                        }
                    }

                    return false;
                }

                Assert.That(SlingshotFormsYard.Look(Crate(true)), Is.EqualTo(look));
                Assert.That(Lid(Build(Crate(false))), Is.True, "look " + look + " with something on it");
                Assert.That(Lid(Build(Crate(true))), Is.EqualTo(look is 4 or 7), "look " + look + " open (two are nailed shut)");
                Assert.That(SlingshotFormsYard.Key(Crate(true)), Is.Not.EqualTo(SlingshotFormsYard.Key(Crate(false))));
            }
        }

        [Test]
        public void WhatIsMadeOfWoodAndBrick_BreaksWhole_TheSameWayEveryTime_AndWhatWasInItTumblesOut()
        {
            foreach (PhysicsItemKind kind in new[] { PhysicsItemKind.Crate, PhysicsItemKind.Plank, PhysicsItemKind.Birdhouse, PhysicsItemKind.Keg, PhysicsItemKind.Brick })
            {
                foreach (float turn in new[] { 0f, 0.9f, 1.57f })
                {
                    float span = PhysicsVolumes.Spans(kind) ? 2.2f : 0f;
                    var item = new VolumeItem(kind, 2f, 1f, 0f, PhysicsRotation.About(0.3f, 1f, 0.2f, turn), span, 1, 1, design: SlingshotFormsYard.DesignOf(0, true), id: 3);
                    var look = new YardLook();
                    VolumeBreak inside = look.Break(item);
                    var renderer = new VolumeRenderer(look) { Caches = false };
                    renderer.Begin();
                    renderer.Add(inside.Bare > 0 ? item.Wearing(inside.Bare) : item);
                    float whole = Area(renderer.Build(), VolumeRole.Form);
                    var shards = new VolumeShards(look);
                    shards.Cut(item, 5);
                    int things = inside.Things?.Count ?? 0;
                    Assert.That(shards.Count - things, Is.InRange(3, 30), kind + ": bits");
                    float cut = Area(shards.At(0f), VolumeRole.Form) - Loose(look, item, inside);
                    Assert.That(cut, Is.EqualTo(whole).Within(0.03f * whole), kind + " turned " + turn + ": nothing of it lost or drawn twice");
                    VolumeDrawList later = shards.At(0.2f);
                    int points = later.PointCount;
                    float first = later.Points[7];
                    var again = new VolumeShards(look);
                    again.Cut(item, 5);
                    VolumeDrawList same = again.At(0.2f);
                    Assert.That((same.PointCount, same.Points[7]), Is.EqualTo((points, first)), "the same cut");
                    Assert.That(shards.At(VolumeShards.Seconds + 0.01f).Count, Is.Zero, "gone");
                }
            }

            static float Loose(IVolumeLook look, in VolumeItem item, in VolumeBreak inside)
            {
                float sum = 0f;
                for (int i = 0; inside.Things != null && i < inside.Things.Count; i++)
                {
                    VolumeThing thing = inside.Things[i];
                    (float x, float y, float z) = item.Rotation.Rotate(thing.X, thing.Y, thing.Z);
                    var r = new VolumeRenderer(look) { Caches = false };
                    r.Begin();
                    r.AddForm(new VolumeItem(VolumeItem.NoKind, item.X + x, item.Y + y, item.Z + z, item.Rotation.After(thing.Turn), design: thing.Design), new PhysicsPart(PhysicsPartShape.Sphere, 0f, 0f, 0f, 1f, 1f, 1f), thing.Size, 0, VolumeShadow.None);
                    sum += Area(r.Build(), VolumeRole.Form);
                }

                return sum;
            }

            static float Area(VolumeDrawList list, VolumeRole role)
            {
                float sum = 0f;
                for (int c = 0; c < list.Count; c++)
                {
                    VolumeCommand command = list[c];
                    for (int i = command.IndexFirst; command.Op == VolumeOp.Mesh && command.Role == role && i < command.IndexFirst + command.IndexCount; i += 3)
                    {
                        int a = (command.First + list.Indices[i]) * 2, b = (command.First + list.Indices[i + 1]) * 2, d = (command.First + list.Indices[i + 2]) * 2;
                        sum += Math.Abs(((list.Points[b] - list.Points[a]) * (list.Points[d + 1] - list.Points[a + 1])) - ((list.Points[d] - list.Points[a]) * (list.Points[b + 1] - list.Points[a + 1]))) / 2f;
                    }
                }

                return sum;
            }
        }

        [Test]
        public void TheAcorn_IsDrawnAtItsSize_AndATapGoesThroughIt()
        {
            var r = new VolumeRenderer(new YardLook());
            float Wide(float size)
            {
                r.Begin();
                r.Add(new VolumeItem(PhysicsItemKind.Brick, 0f, 0f, 1f, PhysicsRotation.Identity, id: 1));
                Assert.That(r.AddForm(new VolumeItem(VolumeItem.NoKind, 0f, 0.05f, -1f, PhysicsRotation.Identity, design: SlingshotFormsYard.Acorn, moving: true), new PhysicsPart(PhysicsPartShape.Sphere, 0f, 0f, 0f, size, size, size), size, 4), Is.True);
                VolumeDrawList list = r.Build();
                float low = float.MaxValue, high = float.MinValue;
                for (int c = 0; c < list.Count; c++)
                {
                    VolumeCommand command = list[c];
                    for (int i = command.First; command.Item < 0 && command.Role == VolumeRole.Form && i < command.First + command.Count; i++)
                    {
                        low = Math.Min(low, list.Points[i * 2]);
                        high = Math.Max(high, list.Points[i * 2]);
                    }
                }

                (float u, float v, _) = PhysicsView.Project(0f, 0.05f, -1f);
                Assert.That(list.ItemAt(u, v), Is.Not.EqualTo(1), "never the acorn's own number");
                Assert.That(list.Tags & (1 << 4), Is.Not.Zero);
                return high - low;
            }

            float one = Wide(1f), small = Wide(0.4f);
            // A cell before the table's middle: a little bigger through the camera.
            float near = PhysicsView.ScaleAt(PhysicsView.Project(0f, 0.05f, -1f).Depth);
            Assert.That(one, Is.EqualTo(near).Within(0.06f));
            Assert.That(small, Is.EqualTo(0.4f * one).Within(0.03f));
        }

        [Test]
        public void ASkin_RunsSmoothlyAcrossItsCut_AndFacesOutOrIn()
        {
            float[] Ring(float y, float r)
            {
                var p = new float[24 * 3];
                for (int i = 0; i < 24; i++)
                {
                    float a = i * 2f * MathF.PI / 24f;
                    (p[i * 3], p[(i * 3) + 1], p[(i * 3) + 2]) = (r * MathF.Cos(a), y, r * MathF.Sin(a));
                }

                return p;
            }

            foreach (bool inside in new[] { false, true })
            {
                var m = new VolumeModelBuilder();
                m.Skin(new[] { Ring(-0.4f, 0.3f), Ring(-0.1f, 0.35f), Ring(0.2f, 0.4f), Ring(0.4f, 0.38f) }, new VolumePaint(VolumeFamily.Matte, DesignTokens.Colors.WoodLight), inside, cut: 2);
                VolumeModel model = m.Build();
                Assert.That(model.Parts, Is.EqualTo(2));
                for (int i = 0; i < model.VertexCount; i++)
                {
                    (float x, _, float z) = model.Vertex(i);
                    (float nx, _, float nz) = model.Normal(i);
                    Assert.That(((x * nx) + (z * nz)) * (inside ? -1f : 1f), Is.GreaterThan(0.2f));
                }
            }
        }
    }
}
