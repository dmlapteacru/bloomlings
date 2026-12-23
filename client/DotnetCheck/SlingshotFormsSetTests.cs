using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;
using NUnit.Framework;

namespace Bloomlings.Playtest.Design
{
    /// <summary>What the building set takes from the page (SlingshotFormsSetFruits.cs there): plain stand-ins, for the forms alone are checked here.</summary>
    internal static partial class SlingshotFormsSet
    {
        private static Rgba JamOf(int fruit) => DesignTokens.Colors.BadgeHard.Mix(DesignTokens.Colors.ButtonOrange, 0.25f * fruit);

        private static (int Picture, float Share, Rgba Rim) LidOf(int fruit) => (2 + fruit, 0.97f, DesignTokens.Colors.BadgeHard);
    }
}

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The building set's whole forms (<see cref="SlingshotFormsSet"/>): every look, whole and struck, keeps inside its unit box (but for a
    /// toadstool's brim) and reaches its sides, so what stands touching is seen touching; none is too heavy; a key tells the looks apart; a block's
    /// sunk sides, its emblem and a roof's courses are drawn in the right order.
    /// </summary>
    public class SlingshotFormsSetTests
    {
        private static IEnumerable<VolumeItem> Items()
        {
            foreach (PhysicsItemKind kind in (PhysicsItemKind[])Enum.GetValues(typeof(PhysicsItemKind)))
            {
                for (int look = 0; PhysicsSet.Has(kind) && look < PhysicsSet.Looks(kind); look++)
                {
                    var item = new VolumeItem(kind, 0f, 0f, 0f, PhysicsRotation.Identity, design: SlingshotFormsYard.DesignOf(look, false));
                    yield return item;
                    if (PhysicsItems.Of(kind).Hits == 2)
                    {
                        yield return item.With(1, 1, 0f);
                    }

                    if (kind == PhysicsItemKind.Planter)
                    {
                        yield return item.Wearing(SlingshotFormsYard.DesignOf(look, true));
                    }
                }
            }
        }

        private static string Name(in VolumeItem item) => item.Kind + " design " + item.Design + (item.Damage > 0 ? " struck" : string.Empty);

        private static VolumeModel Build(in VolumeItem item)
        {
            var m = new VolumeModelBuilder();
            SlingshotFormsSet.Build(m, item);
            return m.Build();
        }

        [Test]
        public void EveryForm_FillsItsUnits_AndNoMore()
        {
            foreach (VolumeItem item in Items())
            {
                VolumeModel m = Build(item);
                (float w, float h, float d) = PhysicsVolumes.Size(item.Kind);
                float rx = 0f, top = float.MinValue, foot = float.MaxValue, rz = 0f;
                for (int i = 0; i < m.VertexCount; i++)
                {
                    (float x, float y, float z) = m.Vertex(i);
                    (rx, rz, top, foot) = (Math.Max(rx, Math.Abs(x)), Math.Max(rz, Math.Abs(z)), Math.Max(top, y), Math.Min(foot, y));
                }

                // A pot's flower grows over it; a toadstool's cap hangs over its unit on every side, wider than the barrel it stands on.
                const float Hair = 0.011f;
                if (item.Kind == PhysicsItemKind.Toadstool)
                {
                    Assert.That(Math.Min(rx, rz), Is.GreaterThan(1.2f * w / 2f), Name(item) + ": its cap is broad");
                    Assert.That(Math.Max(rx, rz), Is.LessThan((w / 2f) + SlingshotFormsSet.Overhang + 0.015f), Name(item) + ": its cap, a spot standing out by a hair");
                    (rx, rz) = (w / 2f, d / 2f);
                }

                bool blooms = item.Kind == PhysicsItemKind.Planter && (item.Design & 1) == 0;
                Assert.That(rx, Is.InRange(0.465f * w, (w / 2f) + Hair), Name(item) + ": its width");
                Assert.That(rz, Is.InRange(0.465f * d, (d / 2f) + Hair), Name(item) + ": its depth");
                Assert.That(foot, Is.EqualTo(-h / 2f).Within(Hair), Name(item) + ": its foot");
                Assert.That(top, blooms ? Is.InRange(h / 2f, (h / 2f) + 0.45f) : Is.EqualTo(h / 2f).Within(Hair), Name(item) + ": its top");
            }
        }

        [Test]
        public void NothingStands_UnderAToadstoolsBrim_OnTheGamesTables()
        {
            foreach (PhysicsStage stage in PhysicsItems.Stages)
            {
                foreach (PhysicsPlacement cap in stage.Placements.Where(o => o.Kind == PhysicsItemKind.Toadstool))
                {
                    foreach (PhysicsPlacement o in stage.Placements.Where(o => o.Top > cap.Y - (0.3f * cap.Height) && o.Y - (o.Height / 2f) < cap.Top - 0.05f && (o.X != cap.X || o.Z != cap.Z)))
                    {
                        // From its middle to the other thing's box, whatever way that is turned.
                        float apart = (float)Math.Sqrt(Math.Pow(o.X - cap.X, 2) + Math.Pow(o.Z - cap.Z, 2)) - (0.5f * Math.Max(o.Width, o.Depth));
                        Assert.That(apart, Is.GreaterThan((PhysicsVolumes.Unit / 2f) + SlingshotFormsSet.Overhang), "a " + o.Kind + " stands in a toadstool's cap");
                    }
                }
            }
        }

        [Test]
        public void NoForm_IsTooHeavy_AndAKeyTellsThemApart()
        {
            var keys = new Dictionary<long, string>();
            foreach (VolumeItem item in Items())
            {
                VolumeModel m = Build(item);

                // As it is drawn, its sides cut for the sun's shadows (VolumeModelBuilder.Divide). What walls and pillars are built of is the
                // lightest; a jar, a gable and a pot in bloom, a few to a table, may be richer.
                bool many = item.Kind is PhysicsItemKind.Block or PhysicsItemKind.Beam or PhysicsItemKind.Barrel or PhysicsItemKind.Churn;
                Assert.That(m.VertexCount, Is.LessThanOrEqualTo(many ? 1100 : item.Kind == PhysicsItemKind.Planter && (item.Design & 1) == 0 ? 1300 : 1200), Name(item));
                Assert.That(m.FlatOnSheet, Is.Zero, Name(item));
                Assert.That(keys.TryAdd(SlingshotFormsSet.Key(item), Name(item)), Is.True, Name(item) + " has the key of " + keys[SlingshotFormsSet.Key(item)]);
            }
        }

        /// <summary>The set alone, as the page draws it.</summary>
        private sealed class SetLook : IVolumeLook, IVolumeForms, IVolumeBreaks
        {
            public VolumeBreak Break(in VolumeItem item) => SlingshotFormsSet.Break(item);

            public Rgba Shadow => DesignTokens.Colors.GardenShadow;

            public VolumeSkin Skin(in VolumeItem item, int part) => default;

            public void Decorate(VolumeBrush brush, in VolumeItem item, int part, VolumeLayer layer)
            {
            }

            public void DecorateSolid(VolumeBrush brush, int tag, VolumeLayer layer)
            {
            }

            public long FormKey(in VolumeItem item) => SlingshotFormsSet.Key(item);

            public void Form(VolumeModelBuilder m, in VolumeItem item) => SlingshotFormsSet.Build(m, item);
        }

        [Test]
        public void WhatBreaksOnTheGround_ComesDownToIt_AndLiesThere()
        {
            // The recordings of 2026-12-22: what lands breaks in view and its pieces lie; they used to go out in the air over the ground.
            const float Floor = 0.36f;
            foreach (PhysicsItemKind kind in new[] { PhysicsItemKind.Block, PhysicsItemKind.Barrel, PhysicsItemKind.Preserve, PhysicsItemKind.Planter, PhysicsItemKind.Toadstool, PhysicsItemKind.Gable })
            {
                var shards = new VolumeShards(new SetLook());
                int damage = PhysicsItems.Of(kind).Hits - 1;
                var item = new VolumeItem(kind, 2.7f, PhysicsView.FloorY + Floor, -1.6f, PhysicsRotation.About(0.3f, 1f, 0.2f, 0.7f), 0f, damage, damage, design: 1, id: 5);
                shards.Cut(item, 5);
                float middle = PhysicsView.Project(item.X, item.Y, item.Z).V;
                (float low, float high) = Span(shards.At(0.9f, 0f, 0f, Floor));
                Assert.That(low, Is.GreaterThan(middle - Floor - 0.42f), kind + ": nothing sinks into the ground");
                Assert.That(high, Is.LessThan(middle - Floor + 0.42f), kind + ": all of it lies there");
                Assert.That(shards.At(0.9f).Count, Is.Zero, kind + ": without a floor it is long gone");
                Assert.That(shards.At(VolumeShards.LyingSeconds + 0.01f, 0f, 0f, Floor).Count, Is.Zero, kind + ": and it goes");
            }

            static (float, float) Span(VolumeDrawList list)
            {
                Assert.That(list.Count, Is.GreaterThan(0));
                IEnumerable<float> v = Enumerable.Range(0, list.PointCount).Select(i => list.Points[(i * 2) + 1]);
                return (v.Min(), v.Max());
            }
        }

        [Test]
        public void AnEmblem_RisesOffItsSide_AndLooksOutward()
        {
            var flat = new VolumeModelBuilder();
            float[] square = { -1f, -1f, 1f, -1f, 1f, 1f, -1f, 1f };
            flat.Emblem(square, 0.2f, 0.03f, 0.04f, new VolumePaint(VolumeFamily.Matte, Rgba.White));
            VolumeModel m = flat.Build();
            float near = 0f;
            for (int t = 0; t < m.TriangleCount; t++)
            {
                Assert.That(m.Face(t).Z, Is.LessThan(0f), "every side of it is seen from the front");
            }

            for (int i = 0; i < m.VertexCount; i++)
            {
                near = Math.Min(near, m.Vertex(i).Z);
                Assert.That(Math.Abs(m.Vertex(i).X), Is.LessThanOrEqualTo(0.2001f), "within its outline");
            }

            Assert.That(near, Is.EqualTo(-0.03f).Within(1e-4f));

            // Round a body it lies on it all over, between its points too (an outline of as many as the set's).
            var round = new float[48];
            for (int i = 0; i < 24; i++)
            {
                (round[i * 2], round[(i * 2) + 1]) = (MathF.Cos(i * MathF.PI / 12f), MathF.Sin(i * MathF.PI / 12f));
            }

            var bent = new VolumeModelBuilder();
            bent.Emblem(round, 0.2f, 0.03f, 0.04f, new VolumePaint(VolumeFamily.Matte, Rgba.White), _ => 0.3f);
            VolumeModel b = bent.Build();
            for (int i = 0; i < b.VertexCount; i++)
            {
                (float x, _, float z) = b.Vertex(i);
                Assert.That(MathF.Sqrt((x * x) + (z * z)), Is.InRange(0.2999f, 0.3301f));
            }
        }

        [Test]
        public void ARoofsTwoSlopes_CloseIt_EachWithItsCoursesInOnePart_FromTheEavesUp()
        {
            var builder = new VolumeModelBuilder();
            var tile = new VolumePaint(VolumeFamily.Clay, Rgba.White);
            foreach (int side in new[] { -1, 1 })
            {
                builder.Shingles(side, 0.96f, -0.32f, 0.32f, 0.64f, 0.115f, 4, 0.036f, tile, tile);
            }

            VolumeModel m = builder.Build();
            Assert.That(m.OpenEdges, Is.Zero, "a closed body: no turn looks into it");
            Assert.That(m.Parts, Is.EqualTo(4), "a slope's courses, and its ends with its under side");

            // The first part is the left slope's courses: in the order they are made each lies higher up (its axis), a course's edge over the one under it.
            float last = float.MinValue;
            for (int t = 0; t < 4 * 18; t++)
            {
                (int a, int b, int c) = m.Triangle(t);
                float up = m.Vertex(a).Y + m.Vertex(b).Y + m.Vertex(c).Y;
                Assert.That(m.Vertex(a).X, Is.LessThanOrEqualTo(1e-4f));
                if (t % 18 == 0)
                {
                    Assert.That(up, Is.GreaterThan(last));
                    last = up;
                }
            }
        }

        [Test]
        public void ACoffersRecess_IsSeenWithItsSide_AndItsFrameIsDrawnAfterIt()
        {
            var builder = new VolumeModelBuilder();
            builder.Coffer(1f, 1f, 1f, 0.1f, 0.08f, 0.05f, VolumeFaces.All(new VolumePaint(VolumeFamily.Matte, Rgba.White)));
            VolumeModel m = builder.Build();
            int lastSunk = -1, firstFrame = int.MaxValue;
            for (int t = 0; t < m.TriangleCount; t++)
            {
                (int a, int b, int c) = m.Triangle(t);
                float Out(int i)
                {
                    (float x, float y, float z) = m.Vertex(i);
                    return Math.Max(Math.Abs(x), Math.Max(Math.Abs(y), Math.Abs(z)));
                }

                bool sunk = Math.Min(Out(a), Math.Min(Out(b), Out(c))) < 0.4501f && Math.Max(Out(a), Math.Max(Out(b), Out(c))) <= 0.5001f && Out(a) + Out(b) + Out(c) < 1.4501f;
                lastSunk = sunk ? t : lastSunk;
                (float fx, float fy, float fz) = m.Face(t);
                if (sunk)
                {
                    Assert.That(Math.Max(Math.Abs(fx), Math.Max(Math.Abs(fy), Math.Abs(fz))), Is.EqualTo(1f).Within(1e-4f), "it goes by its side");
                }
                else
                {
                    firstFrame = Math.Min(firstFrame, t);
                }
            }

            Assert.That(lastSunk, Is.GreaterThanOrEqualTo(0));
            Assert.That(firstFrame, Is.GreaterThan(0));
            Assert.That(m.OpenEdges, Is.Zero, "a closed body");
        }
    }
}
