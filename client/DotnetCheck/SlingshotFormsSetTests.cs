using System;
using System.Collections.Generic;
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
    /// The building set's whole forms (<see cref="SlingshotFormsSet"/>): every look, whole and struck, keeps inside its unit box
    /// and reaches its sides, so what stands touching is seen touching; none is too heavy; a key tells the looks apart; a block's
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

                // A toadstool's spots stand out by a hair; a pot's flower grows over it.
                const float Hair = 0.011f;
                bool blooms = item.Kind == PhysicsItemKind.Planter && (item.Design & 1) == 0;
                Assert.That(rx, Is.InRange(0.465f * w, (w / 2f) + Hair), Name(item) + ": its width");
                Assert.That(rz, Is.InRange(0.465f * d, (d / 2f) + Hair), Name(item) + ": its depth");
                Assert.That(foot, Is.EqualTo(-h / 2f).Within(Hair), Name(item) + ": its foot");
                Assert.That(top, blooms ? Is.InRange(h / 2f, (h / 2f) + 0.45f) : Is.EqualTo(h / 2f).Within(Hair), Name(item) + ": its top");
            }
        }

        [Test]
        public void NoForm_IsTooHeavy_AndAKeyTellsThemApart()
        {
            var keys = new Dictionary<long, string>();
            foreach (VolumeItem item in Items())
            {
                VolumeModel m = Build(item);
                
                // A pot in bloom, a table's crown or two, may be richer.
                Assert.That(m.VertexCount, Is.LessThanOrEqualTo(item.Kind == PhysicsItemKind.Planter && (item.Design & 1) == 0 ? 1300 : 1100), Name(item));
                Assert.That(m.FlatOnSheet, Is.Zero, Name(item));
                Assert.That(keys.TryAdd(SlingshotFormsSet.Key(item), Name(item)), Is.True, Name(item) + " has the key of " + keys[SlingshotFormsSet.Key(item)]);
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

            // Round a body it lies on it all over.
            var bent = new VolumeModelBuilder();
            bent.Emblem(square, 0.2f, 0.03f, 0.04f, new VolumePaint(VolumeFamily.Matte, Rgba.White), _ => 0.3f);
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
