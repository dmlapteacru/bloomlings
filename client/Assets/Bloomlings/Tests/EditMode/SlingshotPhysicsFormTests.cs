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
    /// Slingshot+'s whole forms (the owner's word of 2026-12-21: "so the objects look more like themselves"), engine-free: every
    /// builder's surface is closed, its outside outward and inside the size asked for; a cup shows its tea from above and its foot
    /// from below; a hoop lies before its body in front and behind it at the back; every triangle and soft border has a size on its
    /// picture (a canvas may leave out one that has none); no light jumps from side to side, none lies over what stands before
    /// it; what a form draws is the same however it was kept; a table at rest is the very same list; what stands close darkens
    /// what it touches; a painted sheet is the same bytes every time.
    /// </summary>
    public class SlingshotPhysicsFormTests
    {
        private static readonly VolumePaint Plain = new VolumePaint(VolumeFamily.Matte, C.WoodLight);

        /// <summary>A look that gives a kind one form (the others their solids).</summary>
        private sealed class FormLook : IVolumeLook, IVolumeForms
        {
            private readonly Dictionary<PhysicsItemKind, Action<VolumeModelBuilder, VolumeItem>> _forms;

            public FormLook(params (PhysicsItemKind Kind, Action<VolumeModelBuilder, VolumeItem> Form)[] forms) => _forms = forms.ToDictionary(f => f.Kind, f => f.Form);

            public Rgba Shadow => C.GardenShadow;

            public VolumeSkin Skin(in VolumeItem item, int part) => VolumeSkin.Of(VolumeFamily.Wood, C.WoodMid);

            public void Decorate(VolumeBrush brush, in VolumeItem item, int part, VolumeLayer layer)
            {
            }

            public void DecorateSolid(VolumeBrush brush, int tag, VolumeLayer layer)
            {
            }

            public long FormKey(in VolumeItem item) => _forms.ContainsKey(item.Kind) ? (long)item.Kind : -1;

            public void Form(VolumeModelBuilder m, in VolumeItem item) => _forms[item.Kind](m, item);
        }

        private static VolumeModel Build(Action<VolumeModelBuilder> make)
        {
            var m = new VolumeModelBuilder();
            make(m);
            return m.Build();
        }

        private static readonly Rgba Red = new Rgba(200, 20, 20), Green = new Rgba(20, 200, 20), Blue = new Rgba(20, 20, 200);

        /// <summary>A cup as big as its collider: blue outside, red inside, green tea in it.</summary>
        private static void Cup(VolumeModelBuilder m, VolumeItem item)
        {
            (float w, float h, _) = PhysicsVolumes.Size(PhysicsItemKind.Cup);
            float r = w / 2f, y = h / 2f;
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Matte, Blue)).To(0f, -y).Round(r * 0.6f, -y, 0.03f).To(r * 0.95f, y).To(r * 0.88f, y)
                .Paint(new VolumePaint(VolumeFamily.Matte, Red)).To(r * 0.8f, y * 0.4f).Paint(new VolumePaint(VolumeFamily.Matte, Green)).To(0f, y * 0.4f));
        }

        private static void Brick(VolumeModelBuilder m, VolumeItem item)
        {
            (float w, float h, float d) = PhysicsVolumes.Size(item.Kind);
            m.Box(w, h, d, 0.03f, Plain);
        }

        private static IEnumerable<(string Name, float X, float Y, float Z, Action<VolumeModelBuilder> Make)> Builders()
        {
            yield return ("a turned body", 0.4f, 0.5f, 0.4f, m => m.Lathe(new VolumeProfile().Paint(Plain).To(0f, -0.5f).Round(0.4f, -0.5f, 0.08f).Curve(0.4f, 0.3f, 0.2f, 0.4f).To(0.2f, 0.5f).To(0f, 0.5f)));
            yield return ("an open cup", 0.4f, 0.4f, 0.4f, m => m.Lathe(new VolumeProfile().Paint(Plain).To(0f, -0.4f).To(0.3f, -0.4f).To(0.4f, 0.4f).To(0.37f, 0.4f).To(0.3f, 0f).To(0f, 0f)));
            yield return ("a dish", 0.55f, 0.1f, 0.55f, m => m.Lathe(new VolumeProfile().Paint(Plain).To(0f, -0.05f).To(0.3f, -0.05f).Curve(0.45f, -0.04f, 0.55f, 0.06f).To(0.53f, 0.08f).Curve(0.4f, 0f, 0.3f, 0f).To(0f, 0f)));
            yield return ("a loft along a bend", 0.6f, 0.6f, 0.22f, m => m.Loft(new[] { new LoftSection(-0.3f, 0.5f, 0f, 0.2f, 0.2f, 2.5f), new LoftSection(-0.3f, 0f, 0f, 0.2f, 0.2f, 2.5f), new LoftSection(-0.1f, -0.3f, 0f, 0.2f, 0.2f, 3f), new LoftSection(0.45f, -0.35f, 0f, 0.15f, 0.12f) }, Plain, LoftEnd.Flat, LoftEnd.Round, steps: 3));
            yield return ("a tube", 0.4f, 0.35f, 0.1f, m => m.Tube(new[] { -0.3f, 0f, 0f, 0f, 0.3f, 0f, 0.3f, 0f, 0f }, 0.04f, 0.03f, Plain));
            yield return ("a slat", 0.5f, 0.1f, 0.03f, m => m.Slat(1f, 0.2f, 0.06f, 0.01f, Plain, Plain, 3));
            yield return ("an upright slat", 0.1f, 0.5f, 0.03f, m => m.Slat(0.2f, 1f, 0.06f, 0.01f, Plain, Plain, 3));
            yield return ("a box", 0.5f, 0.2f, 0.3f, m => m.Box(1f, 0.4f, 0.6f, 0.05f, Plain));
            yield return ("a worn box", 0.5f, 0.2f, 0.3f, m => m.Box(1f, 0.4f, 0.6f, 0.05f, Plain, rough: 0.015f, seed: 4));
            yield return ("a ball", 0.4f, 0.3f, 0.35f, m => m.Ball(0.4f, 0.3f, 0.35f, Plain));
            yield return ("a panel with a hole", 0.4f, 0.5f, 0.03f, m => m.Panel(new[] { -0.4f, -0.5f, 0.4f, -0.5f, 0.4f, 0.2f, 0f, 0.5f, -0.4f, 0.2f }, 0.06f, 0.008f, Plain, Plain, 0f, -0.05f, 0.14f));
            yield return ("a leaf", 0.3f, 0.2f, 0.3f, m => m.Leaf(0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f, 0f, 0.3f, 0.16f, Plain, 0.06f));
        }

        [Test]
        public void EveryBuilder_IsClosed_OutsideOut_AndAsBigAsAskedFor()
        {
            foreach ((string name, float x, float y, float z, Action<VolumeModelBuilder> make) in Builders())
            {
                VolumeModel m = Build(make);
                Assert.That(m.TriangleCount, Is.GreaterThan(20), name);
                Assert.That(m.TriangleCount, Is.LessThan(1500), name);

                // A lathe that ends on what is in it is closed by it; every other surface closes on itself.
                Assert.That(m.OpenEdges, Is.EqualTo(0), name + ": an edge with a surface on one side only");
                double volume = 0.0;
                for (int t = 0; t < m.TriangleCount; t++)
                {
                    (int a, int b, int c) = m.Triangle(t);
                    var p = m.Vertex(a);
                    var q = m.Vertex(b);
                    var r = m.Vertex(c);
                    volume += ((p.X * ((q.Y * r.Z) - (q.Z * r.Y))) + (p.Y * ((q.Z * r.X) - (q.X * r.Z))) + (p.Z * ((q.X * r.Y) - (q.Y * r.X)))) / 6.0;
                    var face = m.Face(t);
                    foreach (int v in new[] { a, b, c })
                    {
                        var n = m.Normal(v);
                        Assert.That(Math.Sqrt((n.X * n.X) + (n.Y * n.Y) + (n.Z * n.Z)), Is.EqualTo(1.0).Within(1e-3), name);
                        Assert.That((n.X * face.X) + (n.Y * face.Y) + (n.Z * face.Z), Is.GreaterThan(-0.35f), name + ": a normal turned into its surface");
                    }
                }

                Assert.That(volume, Is.GreaterThan(name == "a leaf" ? -1e-6 : 1e-5), name + ": its outside is out");
                for (int v = 0; v < m.VertexCount; v++)
                {
                    var p = m.Vertex(v);
                    Assert.That(Math.Abs(p.X), Is.LessThanOrEqualTo(x + 0.002f), name);
                    Assert.That(Math.Abs(p.Y), Is.LessThanOrEqualTo(y + 0.002f), name);
                    Assert.That(Math.Abs(p.Z), Is.LessThanOrEqualTo(z + 0.002f), name);
                    Assert.That(m.Openness(v), Is.InRange(0f, 1f), name);
                }
            }
        }

        [Test]
        public void TheInsideOfACup_IsDarkerThanItsOutside()
        {
            var item = new VolumeItem(PhysicsItemKind.Cup, 0f, 0f, 0f, PhysicsRotation.Identity);
            VolumeModel m = Build(b => Cup(b, item));
            float Mean(Func<(float X, float Y, float Z), (float X, float Y, float Z), bool> of) => Enumerable.Range(0, m.VertexCount).Where(v => of(m.Vertex(v), m.Normal(v))).Average(v => m.Openness(v));
            float inside = Mean((p, n) => (p.X * n.X) + (p.Z * n.Z) < -0.1f), outside = Mean((p, n) => (p.X * n.X) + (p.Z * n.Z) > 0.1f && p.Y > -0.1f);
            Assert.That(outside, Is.GreaterThan(0.9f));
            Assert.That(inside, Is.LessThan(outside - 0.15f));
        }

        /// <summary>The colour of the last triangle of the list drawn over a page point (the strongest channel: 0 red, 1 green, 2 blue), or −1.</summary>
        private static int Seen(VolumeDrawList list, float u, float v)
        {
            int seen = -1;
            for (int c = 0; c < list.Count; c++)
            {
                VolumeCommand command = list[c];
                if (command.Role != VolumeRole.Form)
                {
                    continue;
                }

                for (int i = command.IndexFirst; i < command.IndexFirst + command.IndexCount; i += 3)
                {
                    int a = command.First + list.Indices[i], b = command.First + list.Indices[i + 1], d = command.First + list.Indices[i + 2];
                    if ((list.Tints[a] >> 24) < 255 || (list.Tints[b] >> 24) < 255 || (list.Tints[d] >> 24) < 255)
                    {
                        continue;
                    }

                    float Side(int p, int q) => ((list.Points[q * 2] - list.Points[p * 2]) * (v - list.Points[(p * 2) + 1])) - ((list.Points[(q * 2) + 1] - list.Points[(p * 2) + 1]) * (u - list.Points[p * 2]));
                    float s0 = Side(a, b), s1 = Side(b, d), s2 = Side(d, a);
                    if ((s0 >= 0f && s1 >= 0f && s2 >= 0f) || (s0 <= 0f && s1 <= 0f && s2 <= 0f))
                    {
                        uint tint = list.Tints[a], r = (tint >> 16) & 0xFF, g = (tint >> 8) & 0xFF, bl = tint & 0xFF;
                        seen = r > g && r > bl ? 0 : g > bl ? 1 : 2;
                    }
                }
            }

            return seen;
        }

        private static VolumeDrawList Draw(FormLook look, params VolumeItem[] items)
        {
            var renderer = new VolumeRenderer(look);
            renderer.Begin();
            foreach (VolumeItem item in items)
            {
                renderer.Add(item);
            }

            return renderer.Build();
        }

        [Test]
        public void ACup_ShowsItsTeaFromAbove_ItsFarInside_AndOnlyItsOutsideUpsideDown()
        {
            var look = new FormLook((PhysicsItemKind.Cup, Cup));
            VolumeDrawList upright = Draw(look, new VolumeItem(PhysicsItemKind.Cup, 0f, 0f, 0f, PhysicsRotation.Identity));
            (_, float rim, _) = PhysicsView.Project(0f, 0.28f, 0f);
            Assert.That(Seen(upright, 0f, 0f), Is.EqualTo(2), "its front");
            Assert.That(Seen(upright, 0f, rim + 0.07f), Is.EqualTo(0), "the far wall's inside over the near rim");

            // Tipped toward the viewer: into it.
            VolumeDrawList toward = Draw(look, new VolumeItem(PhysicsItemKind.Cup, 0f, 0f, 0f, PhysicsRotation.About(1f, 0f, 0f, -1f)));
            (float u, float v, _) = PhysicsView.Project(0f, 0.11f * (float)Math.Cos(1.0), -0.11f * (float)Math.Sin(1.0));
            Assert.That(Seen(toward, u, v), Is.EqualTo(1), "the tea");

            foreach (float turn in new[] { 2f, 2.6f, 3.1f })
            {
                VolumeDrawList over = Draw(look, new VolumeItem(PhysicsItemKind.Cup, 0f, 0f, 0f, PhysicsRotation.About(1f, 0f, 0f, turn)));
                for (float dv = -0.2f; dv <= 0.2f; dv += 0.05f)
                {
                    int seen = Seen(over, 0.03f, dv);
                    Assert.That(seen == 2 || seen == -1, Is.True, "upside down (" + turn + ") at " + dv + ": " + seen);
                }
            }
        }

        [Test]
        public void ATap_GoesThroughAHandle_AndHitsWhatIsDrawn()
        {
            var look = new FormLook((PhysicsItemKind.Cup, (m, item) =>
            {
                Cup(m, item);
                m.Tube(new[] { 0.3f, 0.15f, 0f, 0.55f, 0.1f, 0f, 0.55f, -0.12f, 0f, 0.28f, -0.15f, 0f }, 0.03f, 0.03f, Plain);
            }));
            VolumeDrawList list = Draw(look, new VolumeItem(PhysicsItemKind.Cup, 0f, 0f, 0f, PhysicsRotation.Identity));
            Assert.That(list.ItemAt(0f, 0f), Is.EqualTo(0));
            Assert.That(list.ItemAt(0.43f, 0f), Is.EqualTo(-1), "between the cup and its handle");
            Assert.That(list.ItemAt(0.57f, 0f), Is.EqualTo(0), "the handle");
        }

        private static List<VolumeItem> Wall()
        {
            var items = new List<VolumeItem>();
            for (int row = 0; row < 3; row++)
            {
                for (int i = 0; i < 4; i++)
                {
                    items.Add(new VolumeItem(PhysicsItemKind.Brick, 1.5f + (0.91f * i) + (0.4f * (row & 1)), 0.16f + (0.32f * row), 0f, PhysicsRotation.Identity, id: items.Count));
                }
            }

            return items;
        }

        [Test]
        public void ATableAtRest_IsTheVerySameList_AndAMoveMakesANewOne()
        {
            var renderer = new VolumeRenderer(new FormLook((PhysicsItemKind.Brick, Brick)));
            List<VolumeItem> wall = Wall();
            VolumeDrawList Frame(float shift)
            {
                renderer.Begin();
                for (int i = 0; i < wall.Count; i++)
                {
                    VolumeItem b = wall[i];
                    renderer.Add(i == 0 ? new VolumeItem(b.Kind, b.X + shift, b.Y, b.Z, b.Rotation, id: b.Id) : b);
                }

                return renderer.Build();
            }

            Frame(0f);
            int version = renderer.Version, count = Frame(0f).Count;
            Assert.That(renderer.Version, Is.EqualTo(version), "nothing moved: the painter may show its kept drawing");
            Assert.That(renderer.Turned, Is.EqualTo(0));
            Assert.That(Frame(-0.2f).Count, Is.EqualTo(count));
            Assert.That(renderer.Version, Is.Not.EqualTo(version));
            Assert.That(renderer.Turned, Is.EqualTo(PhysicsView.Camera ? 1 : 0), "it slid: the camera sees it from another side; without perspective its drawing only moves");
            Assert.That(renderer.Relit, Is.InRange(1, 6), "it and what stood by it are lit again, not the whole wall");
        }

        [Test]
        public void AKeptForm_IsTheOneItCopies_AndManyAtOnceAreTheSameAsOneByOne()
        {
            var look = new FormLook((PhysicsItemKind.Brick, Brick), (PhysicsItemKind.Cup, Cup));
            List<VolumeItem> items = Wall().Select((b, i) => new VolumeItem(i % 3 == 0 ? PhysicsItemKind.Cup : b.Kind, b.X, b.Y, b.Z, PhysicsRotation.About(0.3f, 1f, 0.2f, 0.4f * i), id: i)).ToList();
            (float[], uint[], ushort[]) Copy(VolumeDrawList list) => (list.Points.Take(list.PointCount * 2).ToArray(), list.Tints.Take(list.PointCount).ToArray(), list.Indices.Take(list.IndexTotal).ToArray());
            var first = Copy(Draw(look, items.ToArray()));
            for (int k = 0; k < 4; k++)
            {
                var again = Copy(Draw(look, items.ToArray()));
                Assert.That(again.Item1, Is.EqualTo(first.Item1));
                Assert.That(again.Item2, Is.EqualTo(first.Item2));
                Assert.That(again.Item3, Is.EqualTo(first.Item3));
            }

            // One turned to where the others are, frame by frame: built again among kept ones, the same drawing.
            var renderer = new VolumeRenderer(look);
            for (int f = 0; f < 3; f++)
            {
                renderer.Begin();
                foreach (VolumeItem item in items)
                {
                    renderer.Add(item.Id == 5 && f < 2 ? new VolumeItem(item.Kind, item.X, item.Y, item.Z, item.Rotation.After(PhysicsRotation.About(0f, 1f, 0f, 0.1f * (2 - f))), id: item.Id) : item);
                }

                renderer.Build();
            }

            Assert.That(renderer.Turned, Is.EqualTo(1));
            var kept = Copy(renderer.List);
            Assert.That(kept.Item1, Is.EqualTo(first.Item1));
            Assert.That(kept.Item3, Is.EqualTo(first.Item3));
        }

        [Test]
        public void WhatStandsClose_DarkensWhatItTouches()
        {
            var look = new FormLook((PhysicsItemKind.Brick, Brick));
            var under = new VolumeItem(PhysicsItemKind.Brick, 3f, 0.16f, 0f, PhysicsRotation.Identity, id: 0);
            float Mean(VolumeDrawList list, int item)
            {
                VolumeCommand c = Enumerable.Range(0, list.Count).Select(i => list[i]).First(x => x.Role == VolumeRole.Form && x.Item == item);
                return (float)Enumerable.Range(c.First, c.Count).Average(i => (list.Tints[i] >> 8) & 0xFF);
            }

            float alone = Mean(Draw(look, under), 0);
            float shut = Mean(Draw(look, under, new VolumeItem(PhysicsItemKind.Brick, 3f, 0.48f, 0f, PhysicsRotation.Identity, id: 1)), 0);
            float far = Mean(Draw(look, under, new VolumeItem(PhysicsItemKind.Brick, 5.4f, 0.16f, 0f, PhysicsRotation.Identity, id: 1)), 0);
            Assert.That(shut, Is.LessThan(alone * 0.93f), "a brick on it");
            Assert.That(far, Is.EqualTo(alone).Within(0.01f), "a brick far off");
        }

        /// <summary>A round body with a red hoop round its middle: blue body, green lid.</summary>
        private static void Hooped(VolumeModelBuilder m, VolumeItem item)
        {
            m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Matte, Blue)).To(0f, -0.4f).To(0.3f, -0.4f).To(0.3f, 0.4f).Paint(new VolumePaint(VolumeFamily.Matte, Green)).To(0f, 0.4f));
            m.Hoop(0.3f, -0.05f, 0.3f, 0.05f, 0.03f, new VolumePaint(VolumeFamily.Matte, Red));
        }

        [Test]
        public void AHoop_LiesBeforeItsBodyInFront_AndBehindItAtTheBack_InEveryTurn()
        {
            var look = new FormLook((PhysicsItemKind.Keg, Hooped));
            (float tx, float ty, float tz) = PhysicsView.Toward(0f, 0f, 0f);
            foreach ((float x, float y, float z) in new[] { (0f, 1f, 0f), (1f, 0f, 0f), (0f, 0f, 1f), (0.6f, 0.3f, 0.7f) })
            {
                for (int step = 0; step < 90; step++)
                {
                    var turn = PhysicsRotation.About(x, y, z, step * (float)Math.PI / 45f);
                    VolumeDrawList list = Draw(look, new VolumeItem(PhysicsItemKind.Keg, 0f, 0f, 0f, turn));
                    for (int k = 0; k < 24; k++)
                    {
                        // Points of the hoop's outer side: seen when they face the viewer, unless the body's end stands before them.
                        double a = (k * Math.PI / 12.0) + 0.05;
                        (float nx, float ny, float nz) = turn.Rotate((float)Math.Cos(a), 0f, (float)Math.Sin(a));
                        if ((nx * tx) + (ny * ty) + (nz * tz) < 0.25f)
                        {
                            continue;
                        }

                        (float u, float v, _) = PhysicsView.Project(nx * 0.327f, ny * 0.327f, nz * 0.327f);
                        Assert.That(Seen(list, u, v), Is.EqualTo(0), $"the hoop at {k} of 24 after {step} steps about ({x}, {y}, {z})");
                    }

                    // The middles of the ends, when they face the viewer: never crossed by the hoop's far side.
                    foreach (float end in new[] { -0.4f, 0.4f })
                    {
                        (float ex, float ey, float ez) = turn.Rotate(0f, end, 0f);
                        if (((ex * tx) + (ey * ty) + (ez * tz)) / 0.4f > 0.1f)
                        {
                            (float u, float v, _) = PhysicsView.Project(ex, ey, ez);
                            Assert.That(Seen(list, u, v), Is.EqualTo(end > 0f ? 1 : 2), $"an end after {step} steps about ({x}, {y}, {z})");
                        }
                    }
                }
            }
        }

        [Test]
        public void EveryTriangle_HasASizeOnItsPicture_InTheForm_AndAsDrawn()
        {
            // The hoops are left out of the closed ones: their insides lie on a body.
            (string, float, float, float, Action<VolumeModelBuilder>)[] hoops = { ("a cord", 0f, 0f, 0f, m => m.Hoop(0.3f, -0.01f, 0.3f, 0.01f, 0.02f, Plain)), ("a flat hoop", 0f, 0f, 0f, m => m.Hoop(0.3f, -0.05f, 0.28f, 0.05f, 0.02f, Plain)) };
            foreach ((string name, _, _, _, Action<VolumeModelBuilder> make) in Builders().Concat(hoops))
            {
                Assert.That(Build(make).FlatOnSheet, Is.EqualTo(0), name);
                var look = new FormLook((PhysicsItemKind.Brick, (m, _) => make(m)));
                for (int turn = 0; turn < 12; turn++)
                {
                    VolumeDrawList list = Draw(look, new VolumeItem(PhysicsItemKind.Brick, 0f, 0f, 0f, PhysicsRotation.About(0.3f, 1f, 0.2f * turn, 0.55f * turn)));
                    for (int c = 0; c < list.Count; c++)
                    {
                        VolumeCommand command = list[c];
                        if (command.Role != VolumeRole.Form)
                        {
                            continue;
                        }

                        VolumeTexture picture = SlingshotPhysicsMatcaps.Get(command.Texture);
                        for (int i = command.IndexFirst; i < command.IndexFirst + command.IndexCount; i += 3)
                        {
                            int p = (command.First + list.Indices[i]) * 2, q = (command.First + list.Indices[i + 1]) * 2, r = (command.First + list.Indices[i + 2]) * 2;
                            float page = Area(list.Points, p, q, r), sheet = Area(list.Texels, p, q, r) * picture.Width * picture.Height;
                            Assert.That(page < 1e-5f || sheet > 5e-8f, Is.True, name + ": a triangle (or its soft border) no canvas need draw: " + page + " on the page, " + sheet + " on the sheet");
                        }
                    }
                }
            }

            static float Area(float[] of, int p, int q, int r) => Math.Abs(((of[q] - of[p]) * (of[r + 1] - of[p + 1])) - ((of[r] - of[p]) * (of[q + 1] - of[p + 1])));
        }

        [Test]
        public void TheLightAlongASide_NeverJumps_AsABodyTumbles()
        {
            // How much light lies left of the middle and right of it, frame by frame.
            var look = new FormLook((PhysicsItemKind.Can, (m, _) => m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Porcelain, C.ButtonBlue)).To(0f, -0.4f).To(0.3f, -0.4f).To(0.3f, 0.4f).To(0f, 0.4f))));
            VolumeTexture glints = SlingshotPhysicsMatcaps.Get(SlingshotPhysicsFormLight.Glints);
            byte[] bytes = glints.Render!(glints.Width, glints.Height);
            double before = -1.0, greatest = 0.0, most = 0.0, least = double.MaxValue;
            for (int f = 0; f < 720; f++)
            {
                VolumeDrawList list = Draw(look, new VolumeItem(PhysicsItemKind.Can, PhysicsView.Mid, 0f, 0f, PhysicsRotation.About(0f, 0f, 1f, f * (float)Math.PI / 360f)));
                double light = 0.0;
                for (int c = 0; c < list.Count; c++)
                {
                    VolumeCommand command = list[c];
                    for (int i = command.IndexFirst; i < command.IndexFirst + command.IndexCount && command.Role == VolumeRole.Gloss; i += 3)
                    {
                        int p = command.First + list.Indices[i], q = command.First + list.Indices[i + 1], r = command.First + list.Indices[i + 2];
                        float u = (list.Points[p * 2] + list.Points[q * 2] + list.Points[r * 2]) / 3f;
                        double area = Math.Abs(((list.Points[q * 2] - list.Points[p * 2]) * (list.Points[(r * 2) + 1] - list.Points[(p * 2) + 1])) - ((list.Points[r * 2] - list.Points[p * 2]) * (list.Points[(q * 2) + 1] - list.Points[(p * 2) + 1])));
                        for (int k = 1; k < 8; k++)
                        {
                            // Along the triangle, a few places of the picture.
                            float a = k / 8f, b = (1f - a) * 0.5f;
                            float s = (a * list.Texels[p * 2]) + (b * (list.Texels[q * 2] + list.Texels[r * 2])), t = (a * list.Texels[(p * 2) + 1]) + (b * (list.Texels[(q * 2) + 1] + list.Texels[(r * 2) + 1]));
                            int x = Math.Max(0, Math.Min(glints.Width - 1, (int)(s * glints.Width))), y = Math.Max(0, Math.Min(glints.Height - 1, (int)(t * glints.Height)));
                            light += area * (u - PhysicsView.Mid) * bytes[(((y * glints.Width) + x) * 4) + 3] / 255.0 * (list.Tints[p] >> 24) / 255.0;
                        }
                    }
                }

                most = Math.Max(most, light);
                least = Math.Min(least, light);
                greatest = f > 0 ? Math.Max(greatest, Math.Abs(light - before)) : greatest;
                before = light;
            }

            Assert.That(most - least, Is.GreaterThan(0.01), "it moves from side to side");
            Assert.That(greatest, Is.LessThan((most - least) * 0.12), "never in one step");
        }

        [Test]
        public void AGlint_IsLaidBeforeWhatStandsBeforeIt()
        {
            // A glossy ball behind a matte board: the ball's glints come before the board in the list.
            var look = new FormLook((PhysicsItemKind.Crate, (m, _) =>
            {
                m.Push().At(0f, 0f, 0.3f).Ball(0.3f, 0.3f, 0.3f, new VolumePaint(VolumeFamily.Porcelain, Blue));
                m.Pop();
                m.Push().At(0f, -0.1f, -0.2f).Box(0.9f, 0.4f, 0.05f, 0.01f, new VolumePaint(VolumeFamily.Matte, Red));
                m.Pop();
            }));
            List<VolumeRole> Roles(float turn) => Meshes(Draw(look, new VolumeItem(PhysicsItemKind.Crate, 0f, 0f, 0f, PhysicsRotation.About(0f, 1f, 0f, turn))));
            Assert.That(Roles(0f), Is.EqualTo(new[] { VolumeRole.Form, VolumeRole.Gloss, VolumeRole.Form }), "the ball, its glints, the board");
            Assert.That(Roles((float)Math.PI), Is.EqualTo(new[] { VolumeRole.Form, VolumeRole.Gloss }), "from behind: the board, the ball, its glints");

            static List<VolumeRole> Meshes(VolumeDrawList list) => Enumerable.Range(0, list.Count).Where(i => list[i].Op == VolumeOp.Mesh).Select(i => list[i].Role).ToList();
        }

        [Test]
        public void ARoundFlat_HasNoSpokes_AndAFloorCutsAPartOffFlat()
        {
            VolumeModel m = Build(b => Cup(b, new VolumeItem(PhysicsItemKind.Cup, 0f, 0f, 0f, PhysicsRotation.Identity)));
            float tea = PhysicsVolumes.Size(PhysicsItemKind.Cup).Height * 0.2f;
            foreach (var ring in Enumerable.Range(0, m.VertexCount).Where(v => Math.Abs(m.Vertex(v).Y - tea) < 1e-4f && m.Normal(v).Y > 0.99f).GroupBy(v => Math.Round(Math.Sqrt((m.Vertex(v).X * m.Vertex(v).X) + (m.Vertex(v).Z * m.Vertex(v).Z)), 3)))
            {
                Assert.That(ring.Select(v => m.Openness(v)).Distinct().Count(), Is.EqualTo(1), "one light round the tea at " + ring.Key);
            }

            VolumeModel cut = Build(b => b.Floor(-0.2f).Ball(0.3f, 0.3f, 0.3f, Plain));
            Assert.That(Enumerable.Range(0, cut.VertexCount).Min(v => cut.Vertex(v).Y), Is.EqualTo(-0.2f).Within(1e-5f));
            Assert.That(cut.OpenEdges, Is.EqualTo(0));
        }

        [Test]
        public void ASheet_IsTheSameBytesEveryTime_AndEachMaterialIsItsOwnColourWithSomethingToSee()
        {
            var layout = new SheetLayout(512);
            VolumeRegion[] r = Enumerable.Range(0, 12).Select(_ => layout.Take(110, 64)).ToArray();
            VolumeRegion ball = layout.Ball(0.4f);
            Rgba wood = C.WoodLight, clay = C.ButtonOrange;
            VolumeSheet Make() => layout.Sheet("test/materials", s =>
            {
                s.Wood(r[0], wood, 3);
                s.EndGrain(r[1], wood, 3);
                s.Clay(r[2], clay, 3);
                s.Porcelain(r[3], Rgba.White, 3);
                s.Tin(r[4], C.MedalSilver, 3, 1f);
                s.Enamel(r[5], C.ButtonBlue, 3);
                s.Rubber(r[6], C.MedalGold, 3);
                s.Masonry(r[7], C.StoneFace, 3);
                s.Brick(r[8], C.BadgeHard, 3);
                s.Moss(r[9], C.StoneMoss, 3);
                s.Jam(r[10], C.LotusFill, 3);
                s.Cloth(r[11], Rgba.White, C.BadgeHard, 3);
                s.Apple(ball, C.BadgeHard, C.MedalGold, C.StoneMoss, 3);
            });
            VolumeSheet sheet = Make();
            byte[] bytes = sheet.Pixels(sheet.Width, sheet.Height);
            Assert.That(Make().Pixels(sheet.Width, sheet.Height), Is.EqualTo(bytes));
            Assert.That(bytes.Take(VolumeSheet.PlainSize * 4), Is.All.EqualTo((byte)255), "the white corner");
            Assert.That(SlingshotPhysicsMatcaps.Get(sheet.Texture).Key, Is.EqualTo("sheet/test/materials"));
            for (int k = 0; k < r.Length; k++)
            {
                var light = new List<float>();
                for (int y = r[k].Y; y < r[k].Y + r[k].Height; y += 2)
                {
                    for (int x = r[k].X; x < r[k].X + r[k].Width; x += 2)
                    {
                        int at = ((y * sheet.Width) + x) * 4;
                        light.Add(SlingshotPhysicsMatcaps.LStar(bytes[at] / 255f, bytes[at + 1] / 255f, bytes[at + 2] / 255f));
                    }
                }

                float mean = light.Average(), spread = (float)Math.Sqrt(light.Average(l => (l - mean) * (l - mean)));
                Assert.That(mean, Is.InRange(28f, 100f), "region " + k);
                Assert.That(spread, Is.GreaterThan(k == 3 ? 0.05f : k == 6 ? 0.3f : 0.6f), "region " + k + " is no flat colour (porcelain and rubber nearly are)");
            }
        }

        [Test]
        public void TheGlints_AreMadeOnce_AndOnlyGlossyMaterialsTakeThem()
        {
            VolumeTexture glints = SlingshotPhysicsMatcaps.Get(SlingshotPhysicsFormLight.Glints);
            byte[] bytes = glints.Render!(glints.Width, glints.Height);
            Assert.That(glints.Render!(glints.Width, glints.Height), Is.EqualTo(bytes));
            Assert.That(bytes.Where((_, i) => i % 4 == 3).Max(b => (int)b), Is.GreaterThan(200), "a hot spot");
            Assert.That(SlingshotPhysicsFormLight.Glossy(VolumeFamily.Porcelain) && !SlingshotPhysicsFormLight.Glossy(VolumeFamily.Wood), Is.True);
            var wood = new FormLook((PhysicsItemKind.Brick, Brick));
            var tin = new FormLook((PhysicsItemKind.Brick, (m, item) => m.Box(0.9f, 0.32f, 0.45f, 0.03f, new VolumePaint(VolumeFamily.Metal, C.MedalSilver))));
            var item = new VolumeItem(PhysicsItemKind.Brick, 0f, 0f, 0f, PhysicsRotation.Identity);
            Assert.That(Roles(Draw(wood, item)), Has.None.EqualTo(VolumeRole.Gloss));
            Assert.That(Roles(Draw(tin, item)), Has.Some.EqualTo(VolumeRole.Gloss));

            static List<VolumeRole> Roles(VolumeDrawList list) => Enumerable.Range(0, list.Count).Select(i => list[i].Role).ToList();
        }

        [Test]
        public void AStruckForm_Flashes_InTrianglesACanvasDraws()
        {
            // A canvas leaves out a triangle that has no size on its picture: the flash's have one, as the form's own do.
            var item = new VolumeItem(PhysicsItemKind.Cup, 0f, 0f, 0f, PhysicsRotation.Identity).With(0, 1, 0.9f);
            VolumeDrawList list = Draw(new FormLook((PhysicsItemKind.Cup, Cup)), item);
            var flashes = Enumerable.Range(0, list.Count).Select(i => list[i]).Where(c => c.Role == VolumeRole.Flash).ToList();
            Assert.That(flashes, Is.Not.Empty);
            int flat = 0, all = 0;
            foreach (VolumeCommand c in flashes)
            {
                for (int i = c.IndexFirst; i < c.IndexFirst + c.IndexCount; i += 3)
                {
                    int p = (c.First + list.Indices[i]) * 2, q = (c.First + list.Indices[i + 1]) * 2, r = (c.First + list.Indices[i + 2]) * 2;
                    float Twice(float[] of) => Math.Abs(((of[q] - of[p]) * (of[r + 1] - of[p + 1])) - ((of[r] - of[p]) * (of[q + 1] - of[p + 1])));
                    all += Twice(list.Points) > 1e-5f ? 1 : 0;
                    flat += Twice(list.Points) > 1e-5f && Twice(list.Texels) < 1e-7f ? 1 : 0;
                }
            }

            Assert.That(all, Is.GreaterThan(50));
            Assert.That(flat, Is.EqualTo(0));
        }

        [Test]
        public void AThingWithAWall_BreaksIntoPiecesThatTurnOver_AndSpillsWhatWasInIt()
        {
            var look = new BreakingLook((PhysicsItemKind.Cup, Cup));
            var shards = new VolumeShards(look);
            shards.Cut(new VolumeItem(PhysicsItemKind.Cup, 3f, 0.3f, 0f, PhysicsRotation.Identity), 7);
            Assert.That(shards.Count, Is.InRange(6, 13), "its pieces and the bunch that stood in it");
            VolumeDrawList start = shards.At(0f);
            Assert.That(Commands(start).Any(c => c.Op == VolumeOp.Fill || c.Op == VolumeOp.Disc), Is.False, "at the break it is whole: no edge, no drop yet");
            int whole = Commands(start).Where(c => c.Role == VolumeRole.Form).Sum(c => c.IndexCount);
            Assert.That(Commands(start).Any(c => c.Role == VolumeRole.Decal), Is.False);
            VolumeDrawList later = shards.At(0.35f);
            Assert.That(Commands(later).Count(c => c.Op == VolumeOp.Mesh && c.Role == VolumeRole.Decal && c.Texture == VolumeSheet.White.Texture), Is.EqualTo(2), "their broken edges and their raw insides, a mesh each");
            Assert.That(Commands(later).Count(c => c.Op == VolumeOp.Disc), Is.GreaterThan(6), "drops with a light on each");
            Assert.That(Commands(later).Where(c => c.Role == VolumeRole.Form).Sum(c => c.IndexCount), Is.LessThan(whole), "the pieces that lie over hide their painted side");
            Assert.That(shards.At(VolumeShards.Seconds + 0.01f).Count, Is.EqualTo(0));

            static IEnumerable<VolumeCommand> Commands(VolumeDrawList list) => Enumerable.Range(0, list.Count).Select(i => list[i]);
        }

        [Test]
        public void WhatNeverBreaks_IsNeverCutIntoPieces()
        {
            // The page cuts what a hit broke unless its end is a landing (SlingshotPhysicsBreaks.Cuts): a can on the grass clanks and stays a can.
            foreach (PhysicsItemKind kind in Enum.GetValues(typeof(PhysicsItemKind)))
            {
                PhysicsItemSpec spec = PhysicsItems.Of(kind);
                Assert.That(SlingshotPhysicsDebris.IsLanding(spec.Break), Is.EqualTo(!spec.Breakable), kind.ToString());
            }
        }

        [Test]
        public void ABrokenPiecesWall_FillsTheWayToItsFarFace_EvenSeenEdgeOn()
        {
            // Drawn as its outline twice, a piece seen edge on was two thin lines with the air between them.
            var shards = new VolumeShards(new BreakingLook((PhysicsItemKind.Cup, Cup)));
            shards.Cut(new VolumeItem(PhysicsItemKind.Cup, 3f, 0.3f, 0f, PhysicsRotation.Identity), 7);
            int thin = 0;
            for (float since = 0.05f; since < 0.4f; since += 0.0025f)
            {
                VolumeDrawList list = shards.At(since);
                VolumeCommand sides = Enumerable.Range(0, list.Count).Select(i => list[i]).First(c => c.Role == VolumeRole.Decal);
                foreach (VolumeCommand outline in Enumerable.Range(0, list.Count).Select(i => list[i]).Where(c => c.Op == VolumeOp.Stroke))
                {
                    float area = 0f, u = 0f, v = 0f, round = 0f;
                    for (int i = 0; i < outline.Count; i++)
                    {
                        int a = (outline.First + i) * 2, b = (outline.First + ((i + 1) % outline.Count)) * 2;
                        area += (list.Points[a] * list.Points[b + 1]) - (list.Points[b] * list.Points[a + 1]);
                        round += MathF.Sqrt(Square(list.Points[b] - list.Points[a]) + Square(list.Points[b + 1] - list.Points[a + 1]));
                        (u, v) = (u + (list.Points[a] / outline.Count), v + (list.Points[a + 1] / outline.Count));
                    }

                    if (Math.Abs(area) / 2f > 0.003f * round || round < 0.3f)
                    {
                        continue;
                    }

                    // Edge on: half its wall away from it, on the one side or the other, there is wood.
                    thin++;
                    (float du, float dv) = Along(list, outline);
                    Assert.That(Covers(list, sides, u - (dv * 0.015f), v + (du * 0.015f)) || Covers(list, sides, u + (dv * 0.015f), v - (du * 0.015f)), Is.True, "at " + since);
                }
            }

            Assert.That(thin, Is.GreaterThan(3), "some were seen edge on");

            static float Square(float x) => x * x;

            static (float U, float V) Along(VolumeDrawList list, VolumeCommand outline)
            {
                float best = 0f, du = 1f, dv = 0f;
                for (int i = 0; i < outline.Count; i++)
                {
                    float u = list.Points[(outline.First + i) * 2] - list.Points[outline.First * 2], v = list.Points[((outline.First + i) * 2) + 1] - list.Points[(outline.First * 2) + 1], l = MathF.Sqrt((u * u) + (v * v));
                    (best, du, dv) = l > best ? (l, u / l, v / l) : (best, du, dv);
                }

                return (du, dv);
            }

            static bool Covers(VolumeDrawList list, VolumeCommand mesh, float u, float v)
            {
                for (int i = mesh.IndexFirst; i < mesh.IndexFirst + mesh.IndexCount; i += 3)
                {
                    int a = (mesh.First + list.Indices[i]) * 2, b = (mesh.First + list.Indices[i + 1]) * 2, c = (mesh.First + list.Indices[i + 2]) * 2;
                    float Side(int p, int q) => ((list.Points[q] - list.Points[p]) * (v - list.Points[p + 1])) - ((list.Points[q + 1] - list.Points[p + 1]) * (u - list.Points[p]));
                    float x = Side(a, b), y = Side(b, c), z = Side(c, a);
                    if ((x >= 0f && y >= 0f && z >= 0f) || (x <= 0f && y <= 0f && z <= 0f))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        [Test]
        public void ABreak_KeepsAllOfTheThing_AndDrawsNoEdgeInTheAirBesideIt()
        {
            // A long neck on a wide body: its colliders' ends and its convex outline both differ from it (the first cuts lost its
            // shoulders and drew the broken edge from neck to foot).
            static void Flask(VolumeModelBuilder m, VolumeItem item) => m.Lathe(new VolumeProfile().Paint(Plain).To(0f, -0.6f).To(0.24f, -0.6f).To(0.24f, 0.05f).To(0.07f, 0.12f).To(0.07f, 0.6f).To(0f, 0.6f), 24);
            var look = new BreakingLook((PhysicsItemKind.Bottle, Flask));
            var item = new VolumeItem(PhysicsItemKind.Bottle, 3f, 0.7f, 0f, PhysicsRotation.Identity);
            var renderer = new VolumeRenderer(look) { Caches = false };
            renderer.Begin();
            renderer.Add(item);
            float whole = Area(renderer.Build());
            for (int seed = 1; seed < 9; seed++)
            {
                var shards = new VolumeShards(look);
                shards.Cut(item, seed);
                VolumeDrawList pieces = shards.At(0f);
                float ball = 0.0314f, edges = 0f;
                Assert.That(Area(pieces) - ball, Is.EqualTo(whole).Within(0.03f * whole), "nothing of it is cut away");
                foreach (VolumeCommand c in Enumerable.Range(0, pieces.Count).Select(i => pieces[i]).Where(c => c.Op == VolumeOp.Stroke))
                {
                    for (int i = 0; i < c.Count; i++)
                    {
                        int a = (c.First + i) * 2, b = (c.First + ((i + 1) % c.Count)) * 2;
                        edges += ((pieces.Points[a] * pieces.Points[b + 1]) - (pieces.Points[b] * pieces.Points[a + 1])) / 2f;
                    }
                }

                Assert.That(edges, Is.EqualTo(whole).Within(0.05f * whole), "the pieces' outlines hold it and no air");
            }

            static float Area(VolumeDrawList list)
            {
                float area = 0f;
                foreach (VolumeCommand c in Enumerable.Range(0, list.Count).Select(i => list[i]).Where(c => c.Op == VolumeOp.Mesh && c.Role == VolumeRole.Form))
                {
                    for (int i = c.IndexFirst; i < c.IndexFirst + c.IndexCount; i += 3)
                    {
                        int p = (c.First + list.Indices[i]) * 2, q = (c.First + list.Indices[i + 1]) * 2, r = (c.First + list.Indices[i + 2]) * 2;
                        if (Math.Min(list.Tints[p / 2] >> 24, Math.Min(list.Tints[q / 2] >> 24, list.Tints[r / 2] >> 24)) < 250)
                        {
                            // The soft border.
                            continue;
                        }

                        area += Math.Abs(((list.Points[q] - list.Points[p]) * (list.Points[r + 1] - list.Points[p + 1])) - ((list.Points[r] - list.Points[p]) * (list.Points[q + 1] - list.Points[p + 1]))) / 2f;
                    }
                }

                return area;
            }
        }

        [Test]
        public void ABallsHollow_IsAPartOfItsOwn_AndTheBallStaysWhole()
        {
            static float Shape(float x, float y, float z) => y > 0.8f ? 0.7f : 1f;
            VolumeModel plain = Form((m, _) => m.Ball(0.3f, 0.3f, 0.3f, Plain, Shape, 6)), parted = Form((m, _) => m.Ball(0.3f, 0.3f, 0.3f, Plain, Shape, 6, (x, y, z) => y > 0.8f));
            Assert.That(parted.PieceCount, Is.EqualTo(plain.PieceCount + 1));
            Assert.That(parted.TriangleCount, Is.EqualTo(plain.TriangleCount));

            static VolumeModel Form(Action<VolumeModelBuilder, VolumeItem> build) =>
                VolumeForms.Of(new FormLook((PhysicsItemKind.Apple, build)), new VolumeItem(PhysicsItemKind.Apple, 0f, 0f, 0f, PhysicsRotation.Identity))!;
        }

        /// <summary>A form look whose cup is white inside, holds tea and (as design 9) something that falls out whole.</summary>
        private sealed class BreakingLook : IVolumeLook, IVolumeForms, IVolumeBreaks
        {
            private readonly FormLook _forms;

            public BreakingLook(params (PhysicsItemKind Kind, Action<VolumeModelBuilder, VolumeItem> Form)[] forms) => _forms = new FormLook(forms);

            public Rgba Shadow => _forms.Shadow;

            public VolumeBreak Break(in VolumeItem item) => new VolumeBreak(Rgba.White, 0.04f, Green, 12, loose: 9);

            public VolumeSkin Skin(in VolumeItem item, int part) => _forms.Skin(item, part);

            public void Decorate(VolumeBrush brush, in VolumeItem item, int part, VolumeLayer layer)
            {
            }

            public void DecorateSolid(VolumeBrush brush, int tag, VolumeLayer layer)
            {
            }

            public long FormKey(in VolumeItem item) => (_forms.FormKey(item) * 10) + item.Design;

            public void Form(VolumeModelBuilder m, in VolumeItem item)
            {
                if (item.Design == 9)
                {
                    m.Ball(0.1f, 0.1f, 0.1f, Plain, null, 3);
                    return;
                }

                _forms.Form(m, item);
            }
        }

        [Test]
        public void ABrokenForm_IsCutIntoPiecesOfItsOwnColours()
        {
            var shards = new VolumeShards(new FormLook((PhysicsItemKind.Cup, Cup)));
            shards.Cut(new VolumeItem(PhysicsItemKind.Cup, 3f, 0.3f, 0f, PhysicsRotation.Identity), 7);
            Assert.That(shards.Count, Is.InRange(5, 13));
            VolumeDrawList list = shards.At(0.1f);
            VolumeCommand mesh = Enumerable.Range(0, list.Count).Select(i => list[i]).First(c => c.Op == VolumeOp.Mesh);
            Assert.That(mesh.Tinted, Is.True);
            Assert.That(Enumerable.Range(mesh.First, mesh.Count).Count(i => (list.Tints[i] & 0xFF) > ((list.Tints[i] >> 16) & 0xFF)), Is.GreaterThan(mesh.Count / 2), "blue, as the cup");
        }
    }
}
