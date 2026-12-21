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
    /// from below; what a form draws is the same however it was kept; a table at rest is the very same list; what stands close
    /// darkens what it touches; what is wholly hidden is not drawn; a painted sheet is the same bytes every time.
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
            Assert.That(renderer.Turned, Is.EqualTo(0), "it slid: its drawing only moves");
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

        [Test]
        public void WhatIsWhollyHidden_IsNotDrawn()
        {
            var look = new FormLook((PhysicsItemKind.Brick, Brick), (PhysicsItemKind.Crate, (m, item) => m.Box(1.04f, 0.94f, 1f, 0.02f, Plain)));
            var renderer = new VolumeRenderer(look);
            void Frame(float x)
            {
                renderer.Begin();
                renderer.Add(new VolumeItem(PhysicsItemKind.Brick, x, 0.16f, 0.85f, PhysicsRotation.About(0f, 1f, 0f, (float)Math.PI / 2f), id: 0));
                renderer.Add(new VolumeItem(PhysicsItemKind.Crate, 3f, 0.47f, -0.2f, PhysicsRotation.Identity, id: 1));
                renderer.Build();
            }

            Frame(3f);
            Assert.That(renderer.Hidden, Is.EqualTo(1), "behind the crate");
            Assert.That(Enumerable.Range(0, renderer.List.Count).Any(i => renderer.List[i].Item == 0), Is.False);
            Frame(3.55f);
            Assert.That(renderer.Hidden, Is.EqualTo(0), "half out from behind it");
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
