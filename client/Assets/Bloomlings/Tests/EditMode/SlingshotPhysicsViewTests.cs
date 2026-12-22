using System;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Slingshot+'s view (<see cref="PhysicsView"/>): the game's gentle camera and, behind its one switch
    /// (<see cref="PhysicsView.CameraDegrees"/>), the parallel projection it had before. Everything goes by it: where a point shows and back, a tap's
    /// line into the scene, what shows bigger, which sides show, what stands before what; and the sun's shadows
    /// (<see cref="VolumeSun"/>), which no view moves.
    /// </summary>
    public class SlingshotPhysicsViewTests
    {
        private const float Close = 2e-3f;

        [TearDown]
        public void Back() => PhysicsView.CameraDegrees = PhysicsView.GentleCamera;

        [Test]
        public void TheCamera_IsOn_AndGentle()
        {
            // Constitution VII: one fixed viewpoint with a gentle perspective (the owner, 2026-12-22).
            Assert.That(PhysicsView.CameraDegrees, Is.EqualTo(PhysicsView.GentleCamera).And.InRange(20f, 32f));
            Assert.That(PhysicsView.Camera, Is.True);
            Assert.That(PhysicsView.ScaleAt(3f), Is.InRange(0.8f, 0.95f));

            // What lies far off on the ground comes to the horizon, which the background's goes on.
            Assert.That(PhysicsView.Project(PhysicsView.Mid, PhysicsView.FloorY, 20000f).V, Is.EqualTo(PhysicsView.HorizonV).Within(0.01f));
            float horizon = PhysicsView.HorizonV;
            PhysicsView.CameraDegrees = 0f;
            Assert.That(PhysicsView.HorizonV, Is.EqualTo(horizon));
            Assert.That(PhysicsView.ScaleAt(3f), Is.EqualTo(1f));
            Assert.That(PhysicsView.Pitch, Is.InRange(0.1f, 0.28f), "nearly level at the table's top, the ground still wide enough to land on");
        }

        [TestCase(0f)]
        [TestCase(PhysicsView.GentleCamera)]
        public void APoint_ShowsWhereItsLineGoes_AndComesBack(float degrees)
        {
            PhysicsView.CameraDegrees = degrees;
            foreach ((float x, float y, float z) in new[] { (PhysicsView.Mid, 0f, 0f), (0f, 0f, -1.1f), (5.4f, 4.4f, 1f), (1.2f, PhysicsView.FloorY, 3f), (4f, 1f, -3f) })
            {
                (float u, float v, float depth) = PhysicsView.Project(x, y, z);
                (float bx, float by, float bz) = PhysicsView.Unproject(u, v, depth);
                Assert.That(Math.Abs(bx - x) + Math.Abs(by - y) + Math.Abs(bz - z), Is.LessThan(Close));

                // A tap there: the line starts before the point, goes into the scene and passes through it.
                ((float ox, float oy, float oz), (float dx, float dy, float dz)) = PhysicsView.Ray(u, v, 30f);
                Assert.That((dx * dx) + (dy * dy) + (dz * dz), Is.EqualTo(1f).Within(1e-4f));
                Assert.That(dz, Is.GreaterThan(0.8f), "into the scene");
                float along = ((x - ox) * dx) + ((y - oy) * dy) + ((z - oz) * dz);
                Assert.That(along, Is.GreaterThan(5f), "it starts well before everything");
                float off = Math.Abs(ox + (dx * along) - x) + Math.Abs(oy + (dy * along) - y) + Math.Abs(oz + (dz * along) - z);
                Assert.That(off, Is.LessThan(0.01f));
                (float tx, float ty, float tz) = PhysicsView.Toward(x, y, z);
                Assert.That((tx * dx) + (ty * dy) + (tz * dz), Is.EqualTo(-1f).Within(1e-3f), "back along the same line to the viewer");
            }
        }

        [Test]
        public void TheCamera_DrawsWhatIsNearBigger_AndLeavesTheTablesMiddleWhereItWas()
        {
            PhysicsView.CameraDegrees = 0f;
            (float u, float v, float d) = PhysicsView.Project(PhysicsView.Mid, 0f, 0f);
            float Wide(float z) => PhysicsView.Project(3f, 0f, z).U - PhysicsView.Project(2f, 0f, z).U;
            Assert.That(Wide(-2f), Is.EqualTo(Wide(2f)).Within(1e-4f));
            PhysicsView.CameraDegrees = PhysicsView.GentleCamera;
            (float cu, float cv, float cd) = PhysicsView.Project(PhysicsView.Mid, 0f, 0f);
            Assert.That((cu, cv, cd), Is.EqualTo((u, v, d)));
            Assert.That(Wide(-2f), Is.GreaterThan(Wide(0f) * 1.05f));
            Assert.That(Wide(2f), Is.LessThan(Wide(0f) * 0.95f));
            Assert.That(Wide(-2f), Is.LessThan(1.25f), "a gentle one");

            // The table's top is seen from nearly level, the ground from higher.
            float Seen(float y, float z) => (float)Math.Asin(PhysicsView.Toward(PhysicsView.Mid, y, z).Y);
            Assert.That(Seen(0f, 0f), Is.LessThan(PhysicsView.Pitch));
            Assert.That(Seen(PhysicsView.FloorY, -1f), Is.GreaterThan(PhysicsView.Pitch));
        }

#if BLOOMLINGS_PHYSICS3D
        [TestCase(0f)]
        [TestCase(PhysicsView.GentleCamera)]
        public void ATap_StrikesTheThingOnItsOwnLine(float degrees)
        {
            PhysicsView.CameraDegrees = degrees;
            using var game = new SlingshotPhysicsGame(PhysicsItems.Stages, 3);
            int struck = 0;
            for (float u = 0.4f; u < 5.2f; u += 0.3f)
            {
                for (float v = 0.15f; v < 3f; v += 0.3f)
                {
                    if (game.ItemAt(u, v) is not { } hit)
                    {
                        continue;
                    }

                    struck++;
                    (float pu, float pv, float depth) = PhysicsView.Project(hit.X, hit.Y, hit.Z);
                    Assert.That((pu, pv), Is.EqualTo((u, v)).Using<(float, float)>((a, b) => Math.Abs(a.Item1 - b.Item1) + Math.Abs(a.Item2 - b.Item2) < 0.01f ? 0 : 1), "struck where it was tapped");
                    Assert.That(depth, Is.InRange(-3f, 3f));
                }
            }

            Assert.That(struck, Is.GreaterThan(60));
        }
#endif

        /// <summary>Boxes as forms, whole.</summary>
        private sealed class Boxes : IVolumeLook, IVolumeForms
        {
            public Rgba Shadow => C.GardenShadow;

            public VolumeSkin Skin(in VolumeItem item, int part) => VolumeSkin.Of(VolumeFamily.Matte, C.WoodMid);

            public void Decorate(VolumeBrush brush, in VolumeItem item, int part, VolumeLayer layer)
            {
            }

            public void DecorateSolid(VolumeBrush brush, int tag, VolumeLayer layer)
            {
            }

            public long FormKey(in VolumeItem item) => (long)item.Kind;

            public void Form(VolumeModelBuilder m, in VolumeItem item)
            {
                (float w, float h, float d) = PhysicsVolumes.Size(item.Kind, item.Span);
                m.Box(w, h, d, 0.02f, new VolumePaint(VolumeFamily.Matte, C.WoodMid));
            }
        }

        private static VolumeRenderer Draw(params VolumeItem[] items)
        {
            var r = new VolumeRenderer(new Boxes());
            r.Begin();
            foreach (VolumeItem item in items)
            {
                r.Add(item);
            }

            r.Build();
            return r;
        }

        private static int Turn(VolumeRenderer r, int item)
        {
            for (int c = 0; c < r.List.Count; c++)
            {
                if (r.List[c].Item == item && r.List[c].Role == VolumeRole.Form)
                {
                    return c;
                }
            }

            return -1;
        }

        [Test]
        public void TheCamera_ShowsTheSideTowardIt_AndPutsTheOneOnThatSideBefore()
        {
            var crate = VolumeItem.Resting(PhysicsItemKind.Crate, PhysicsPose.Upright, 0.6f, 0f, id: 1);

            // How much of the crate's right side (its normal along x) is among what is drawn.
            int Right(VolumeRenderer r)
            {
                VolumeFormEntry e = r.FormAt(0)!;
                int n = 0;
                for (int i = 0; i < e.SeenCount; i++)
                {
                    n += e.Model!.Normal(e.Seen[i]).X > 0.9f ? 1 : 0;
                }

                return n;
            }

            PhysicsView.CameraDegrees = 0f;
            int edge = Right(Draw(crate));
            PhysicsView.CameraDegrees = PhysicsView.GentleCamera;
            VolumeRenderer seen = Draw(crate);
            Assert.That(Right(seen), Is.GreaterThan(edge + 9), "its side toward the page's middle, edge on without perspective");

            // Two crates side by side left of the middle, the outer one a little nearer: the inner one hides its side all the same.
            var outer = VolumeItem.Resting(PhysicsItemKind.Crate, PhysicsPose.Upright, 0.1f, -0.1f, id: 2);
            var inner = VolumeItem.Resting(PhysicsItemKind.Crate, PhysicsPose.Upright, 0.96f, 0f, id: 3);
            VolumeRenderer two = Draw(outer, inner);
            Assert.That(Turn(two, 1), Is.GreaterThan(Turn(two, 0)), "the one on the eye's side of the gap between them");

            // And right of it the other way round.
            var left = VolumeItem.Resting(PhysicsItemKind.Crate, PhysicsPose.Upright, 4.4f, 0f, id: 4);
            var right = VolumeItem.Resting(PhysicsItemKind.Crate, PhysicsPose.Upright, 5.26f, -0.1f, id: 5);
            two = Draw(left, right);
            Assert.That(Turn(two, 0), Is.GreaterThan(Turn(two, 1)));
        }

        [TestCase(1.2f)]
        [TestCase(1.9f)]
        [TestCase(2.8f)]
        [TestCase(3.4f)]
        public void TheCamera_PutsAStoreyBeforeTheOneItsEyeIsBehind(float plane)
        {
            // One crate on another, the plane between them a little under or over the eye's height: seen from over it the upper one hides
            // the lower one's top, from under it the lower one hides the upper one's underside.
            PhysicsView.CameraDegrees = PhysicsView.GentleCamera;
            float half = PhysicsVolumes.Size(PhysicsItemKind.Crate).Height / 2f;
            VolumeRenderer r = Draw(new VolumeItem(PhysicsItemKind.Crate, PhysicsView.Mid, plane - half, 0f, PhysicsRotation.Identity, id: 1), new VolumeItem(PhysicsItemKind.Crate, PhysicsView.Mid, plane + half, 0f, PhysicsRotation.Identity, id: 2));
            Assert.That(Turn(r, 1) > Turn(r, 0), Is.EqualTo(plane < PhysicsView.Eye.Y), "the eye is at " + PhysicsView.Eye.Y);
        }

        [Test]
        public void AFormThroughTheCamera_LiesWhereItsPointsShow_KeptOrMoved()
        {
            PhysicsView.CameraDegrees = PhysicsView.GentleCamera;
            var r = new VolumeRenderer(new Boxes());
            for (int f = 0; f < 3; f++)
            {
                // It falls without turning: its page picture changes all the same.
                float y = 1.5f - (0.4f * f);
                r.Begin();
                r.Add(new VolumeItem(PhysicsItemKind.Crate, 0.7f, y, 0.3f, PhysicsRotation.Identity, id: 1, moving: true));
                r.Build();
                VolumeFormEntry e = r.FormAt(0)!;
                int first = -1;
                for (int c = 0; c < r.List.Count && first < 0; c++)
                {
                    first = r.List[c].Role == VolumeRole.Form ? r.List[c].First : -1;
                }

                for (int i = 0; i < e.PointCount; i++)
                {
                    if (e.Source[i] < 0 || e.Alpha[i] == 0)
                    {
                        continue;
                    }

                    (float x, float py, float z) = e.Model!.Vertex(e.Source[i]);
                    (float u, float v, _) = PhysicsView.Project(0.7f + x, y + py, 0.3f + z);
                    Assert.That(r.List.Points[(first + i) * 2], Is.EqualTo(u).Within(Close));
                    Assert.That(r.List.Points[((first + i) * 2) + 1], Is.EqualTo(v).Within(Close));
                }
            }
        }

        [Test]
        public void TheSun_ShadesWhatLiesBehindAThing_NeverTheThingItself()
        {
            var sun = new VolumeSun();
            sun.Clear();
            var crate = VolumeItem.Resting(PhysicsItemKind.Crate, PhysicsPose.Upright, 2.7f, 0f, 0.6f);
            var ball = new VolumeItem(PhysicsItemKind.Ball, 1f, 1f, 0f, PhysicsRotation.Identity);
            foreach ((VolumeItem item, int id, float shown) in new[] { (crate, 0, 1f), (ball, 1, 0.5f) })
            {
                foreach (PhysicsPart part in PhysicsVolumes.Parts(item.Kind, item.Span))
                {
                    var node = default(VolumeRenderer.Node);
                    node.Set(part.Shape, item.X + part.X, item.Y + part.Y, item.Z + part.Z, part.Width, part.Height, part.Depth, part.Foot, PhysicsRotation.Identity, part.Profile);
                    sun.Cast(ref node, id, shown);
                }
            }

            float At(VolumeItem from, float away, int own)
            {
                // A point so far from the thing's middle straight away from the sun.
                VolumeSun.At(from.X - (SlingshotPhysicsVolume.LightX * away), from.Y - (SlingshotPhysicsVolume.LightY * away), from.Z - (SlingshotPhysicsVolume.LightZ * away), out float a, out float b, out float h);
                return sun.Shade(a, b, h, own, 2f, 0.02f);
            }

            Assert.That(At(crate, 1.2f, VolumeSun.Ground), Is.EqualTo(1f).Within(0.01f), "behind the crate");
            Assert.That(At(crate, 1.2f, 0), Is.EqualTo(0f), "its own parts are not asked");
            Assert.That(At(crate, -1.2f, VolumeSun.Ground), Is.EqualTo(0f), "between it and the sun");
            Assert.That(At(ball, 0.6f, VolumeSun.Ground), Is.EqualTo(0.5f).Within(0.02f), "what half shows throws half a shadow");
            VolumeSun.At(4.5f, 0f, -0.5f, out float x, out float y, out float up);
            Assert.That(sun.Shade(x, y, up, VolumeSun.Ground, 2f, 0.02f), Is.EqualTo(0f), "beside them the sun shines");
        }

        [Test]
        public void AKnock_OnATablesTop_IsSeen_AndOneBehindItIsHidden()
        {
            PhysicsBoard board = PhysicsBoard.Usual;
            var boards = new[] { board };
            Assert.That(SlingshotPhysicsLook.Hidden(boards, PhysicsView.Mid, -0.005f, 0f), Is.False, "things land a hair into the top");
            Assert.That(SlingshotPhysicsLook.Hidden(boards, PhysicsView.Mid, 0.4f, 0f), Is.False);
            Assert.That(SlingshotPhysicsLook.Hidden(boards, PhysicsView.Mid, -0.2f, board.Z + (board.Depth / 2f) + 0.2f), Is.True, "just behind and under it");
            Assert.That(SlingshotPhysicsLook.Hidden(boards, PhysicsView.Mid, PhysicsView.FloorY, board.Z - (board.Depth / 2f) - 0.5f), Is.False, "on the ground before it");
        }
    }
}
