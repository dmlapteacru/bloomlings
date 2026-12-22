using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;
using NUnit.Framework;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Slingshot+'s table as an object (<see cref="SlingshotFormsBoards"/>, the owner's word of 2026-12-22): any size, turn and height
    /// of <see cref="PhysicsBoard"/> gives a top exactly as big as the physics' own, on one leg and a foot that reach the ground;
    /// each size and paint is a form of its own; what lies on the ground is drawn behind the leg or before it as it lies, what
    /// stands on the top after the top; the sun throws the table's shadow on the ground and the things' on the table.
    /// </summary>
    public class SlingshotFormsBoardsTests
    {
        private sealed class BoardsLook : IVolumeLook, IVolumeForms
        {
            public Rgba Shadow => C.MinigameShadow.WithAlpha(0.38f);

            public VolumeSkin Skin(in VolumeItem item, int part) => VolumeSkin.Of(VolumeFamily.Wood, C.WoodMid);

            public void Decorate(VolumeBrush brush, in VolumeItem item, int part, VolumeLayer layer)
            {
            }

            public void DecorateSolid(VolumeBrush brush, int tag, VolumeLayer layer)
            {
            }

            public long FormKey(in VolumeItem item) => SlingshotFormsBoards.Draws(item) ? SlingshotFormsBoards.Key(item) : SlingshotFormsYard.Key(item);

            public void Form(VolumeModelBuilder m, in VolumeItem item)
            {
                if (SlingshotFormsBoards.Draws(item))
                {
                    SlingshotFormsBoards.Form(m, item);
                }
                else
                {
                    SlingshotFormsYard.Form(m, item);
                }
            }
        }

        private static readonly BoardsLook Look = new BoardsLook();

        private static readonly PhysicsBoard[] Sizes =
        {
            PhysicsBoard.Usual, new PhysicsBoard(PhysicsView.Mid, 0f, 0f, 4f, 2f), new PhysicsBoard(1.3f, 0f, 0f, 2.4f, 2.1f), new PhysicsBoard(4.1f, 0.5f, 0.2f, 2.1f, 2.1f, (float)Math.PI / 4f),
        };

        private static VolumeRenderer Scene(IReadOnlyList<PhysicsBoard> boards, bool ground = true, bool sun = true, params VolumeItem[] items)
        {
            var r = new VolumeRenderer(Look) { Sun = sun };
            r.Begin();
            if (ground)
            {
                r.Ground(SlingshotFormsBoards.Ground(boards));
            }

            foreach (PhysicsBoard board in boards)
            {
                SlingshotFormsBoards.Add(r, board, 0);
            }

            foreach (VolumeItem item in items)
            {
                r.Add(item);
            }

            r.Build();
            return r;
        }

        private static int First(VolumeDrawList list, Func<VolumeCommand, bool> which)
        {
            for (int c = 0; c < list.Count; c++)
            {
                if (list[c].Role == VolumeRole.Form && which(list[c]))
                {
                    return c;
                }
            }

            return -1;
        }

        [Test]
        public void ATop_IsAsBigAsThePhysicsOwn_AndTheLegReachesTheGround()
        {
            foreach (PhysicsBoard board in Sizes)
            {
                VolumeRenderer r = Scene(new[] { board }, ground: false);
                Assert.That(r.ItemCount, Is.EqualTo(3), "a top, a leg, a foot");
                VolumeFormEntry top = r.FormAt(0)!, foot = r.FormAt(2)!;
                float x = 0f, z = 0f, high = float.MinValue, low = float.MaxValue, wide = 0f;
                for (int i = 0; i < top.Model!.VertexCount; i++)
                {
                    (float px, float py, float pz) = top.Model.Vertex(i);
                    x = Math.Max(x, Math.Abs(px));
                    z = Math.Max(z, Math.Abs(pz));
                    high = Math.Max(high, py);
                }

                Assert.That(x, Is.InRange(board.Width / 2f - 0.03f, (board.Width / 2f) + 0.08f), "its length, but for a medal");
                Assert.That(z, Is.InRange(board.Depth / 2f - 0.03f, (board.Depth / 2f) + 0.08f), "its depth, but for a medal");
                Assert.That(top.Cy + high, Is.EqualTo(board.Y).Within(1e-3f), "things stand on it, not in it");
                for (int i = 0; i < foot.Model!.VertexCount; i++)
                {
                    (float px, float py, float pz) = foot.Model.Vertex(i);
                    low = Math.Min(low, py);
                    wide = Math.Max(wide, MathF.Sqrt((px * px) + (pz * pz)));
                }

                Assert.That(foot.Cy + low, Is.EqualTo(PhysicsView.FloorY).Within(0.02f), "on the ground");
                Assert.That(wide, Is.LessThan(board.FootRadius + 0.2f), "the grass round its foot stays by it");
                Assert.That(new[] { top.Model, r.FormAt(1)!.Model!, foot.Model }.All(m => m.FlatOnSheet == 0 && m.GlintsOnSheet), Is.True, "every triangle has a size on its sheet, its glints on it");
                Assert.That(top.SeenCount, Is.LessThan(3400), "light enough to shade again whenever something on it moves");
            }
        }

        [Test]
        public void EverySizeAndPaint_IsAFormOfItsOwn_AboveEveryKindsKeys()
        {
            var keys = new HashSet<long>();
            foreach (PhysicsBoard board in Sizes)
            {
                for (int look = 0; look < SlingshotFormsBoards.Looks; look++)
                {
                    var r = new Keys();
                    var renderer = new VolumeRenderer(r);
                    renderer.Begin();
                    SlingshotFormsBoards.Add(renderer, board, look);
                    foreach (long key in r.Asked)
                    {
                        Assert.That(keys.Add(key), Is.True, "one form for two tables");
                        Assert.That(key, Is.GreaterThan((1L << 56) | 0xFFFF), "clear of the things' keys");
                    }
                }
            }

            Assert.That(keys.Count, Is.EqualTo(Sizes.Length * SlingshotFormsBoards.Looks * 3));
        }

        /// <summary>Notes the keys asked for.</summary>
        private sealed class Keys : IVolumeLook, IVolumeForms
        {
            public List<long> Asked { get; } = new List<long>();

            public Rgba Shadow => C.MinigameShadow;

            public VolumeSkin Skin(in VolumeItem item, int part) => default;

            public void Decorate(VolumeBrush brush, in VolumeItem item, int part, VolumeLayer layer)
            {
            }

            public void DecorateSolid(VolumeBrush brush, int tag, VolumeLayer layer)
            {
            }

            public long FormKey(in VolumeItem item)
            {
                long key = SlingshotFormsBoards.Key(item);
                Asked.Add(key);
                return key;
            }

            public void Form(VolumeModelBuilder m, in VolumeItem item) => SlingshotFormsBoards.Form(m, item);
        }

        [TestCase(0f)]
        [TestCase(PhysicsView.GentleCamera)]
        public void WhatLiesOnTheGround_GoesBehindTheLeg_OrBeforeIt_AndUnderTheTop(float degrees)
        {
            PhysicsView.CameraDegrees = degrees;
            try
            {
                VolumeItem Ball(float x, float y, float z, int id) => new VolumeItem(PhysicsItemKind.Ball, x, y, z, PhysicsRotation.Identity, id: id);
                foreach (PhysicsBoard board in Sizes)
                {
                    float floor = PhysicsView.FloorY + 0.24f;
                    VolumeDrawList list = Scene(new[] { board }, items: new[] { Ball(board.X + 0.1f, floor, board.Z + 1.3f, 1), Ball(board.X - 0.1f, floor, board.Z - 1.3f, 2), Ball(board.X, board.Y + 0.24f, board.Z, 3) }).List;
                    int top = First(list, c => c.Item < 0 && c.Part == SlingshotFormsBoards.TopTag), leg = First(list, c => c.Item < 0 && c.Part == SlingshotFormsBoards.LegTag);
                    int behind = First(list, c => c.Item == 3), before = First(list, c => c.Item == 4), on = First(list, c => c.Item == 5);
                    Assert.That(behind, Is.LessThan(leg).And.LessThan(top), "behind the leg and the top");
                    Assert.That(before, Is.GreaterThan(leg), "before the leg");
                    Assert.That(on, Is.GreaterThan(top), "on the top");
                    Assert.That(list[0].Part, Is.EqualTo(VolumeRenderer.GroundTag), "the ground before all of it");
                }
            }
            finally
            {
                PhysicsView.CameraDegrees = PhysicsView.GentleCamera;
            }
        }

        [Test]
        public void TheSun_ThrowsTheTablesShadowOnTheGround_AndAThingsOnTheTable()
        {
            VolumeDrawList lit = Scene(PhysicsBoard.One, sun: false).List, shaded = Scene(PhysicsBoard.One).List;
            int Shadows(VolumeDrawList list)
            {
                int dark = 0;
                for (int c = 0; c < list.Count; c++)
                {
                    if (list[c].Role == VolumeRole.Shadow && list[c].Part == VolumeRenderer.GroundTag && list[c].Texture == VolumeSheet.White.Texture)
                    {
                        for (int i = list[c].First; i < list[c].First + list[c].Count; i++)
                        {
                            dark += list.Tints[i] >> 24 > 60 ? 1 : 0;
                        }
                    }
                }

                return dark;
            }

            Assert.That(Shadows(lit), Is.EqualTo(0));

            // About its top's size and more: some hundreds of the grid's corners.
            Assert.That(Shadows(shaded), Is.GreaterThan(350));

            // A crate standing on the top darkens it away from the light, at its right behind it, not at its left before it.
            var crate = VolumeItem.Resting(PhysicsItemKind.Crate, PhysicsPose.Upright, PhysicsView.Mid, 0f, id: 5);
            VolumeFormEntry bare = Scene(PhysicsBoard.One).FormAt(0)!, under = Scene(PhysicsBoard.One, items: crate).FormAt(0)!;
            float Shade(VolumeFormEntry e, float x, float z)
            {
                float best = float.MaxValue, shade = -1f;
                for (int i = 0; i < e.SeenCount; i++)
                {
                    int v = e.Seen[i];
                    (float px, float py, float pz) = e.Model!.Vertex(v);
                    float d = MathF.Abs(e.Cx + px - x) + MathF.Abs(e.Cz + pz - z) + (e.Model.Normal(v).Y > 0.9f ? 0f : 9f);
                    if (d < best)
                    {
                        (best, shade) = (d, e.Shade[v]);
                    }
                }

                return shade;
            }

            Assert.That(Shade(bare, PhysicsView.Mid + 0.55f, 0.45f), Is.EqualTo(0f));
            Assert.That(Shade(under, PhysicsView.Mid + 0.55f, 0.45f), Is.GreaterThan(0.6f), "away from the sun");
            Assert.That(Shade(under, PhysicsView.Mid - 0.8f, -0.6f), Is.EqualTo(0f), "toward the sun");
        }

        [Test]
        public void AShadow_NeverFallsBetweenTwoVertices_OfWhatAShotStrikes()
        {
            // An acorn's shadow is asked at the vertices alone (a crate of 28 slats is left coarser, for its weight).
            foreach (PhysicsItemKind kind in new[] { PhysicsItemKind.Brick, PhysicsItemKind.Keg, PhysicsItemKind.Slab })
            {
                VolumeItem item = VolumeItem.Resting(kind, PhysicsPose.Upright, PhysicsView.Mid, 0f, span: PhysicsVolumes.Spans(kind) ? 0.8f : 0f, id: 3);
                VolumeModel m = Scene(PhysicsBoard.One, items: item).FormAt(3)!.Model!;
                float front = float.MaxValue, longest = 0f;
                for (int i = 0; i < m.VertexCount; i++)
                {
                    front = Math.Min(front, m.Vertex(i).Z);
                }

                for (int t = 0; t < m.TriangleCount; t++)
                {
                    (int a, int b, int c) = m.Triangle(t);
                    if (m.Face(t).Z < -0.7f && Math.Max(m.Vertex(a).Z, Math.Max(m.Vertex(b).Z, m.Vertex(c).Z)) < front + 0.06f)
                    {
                        longest = Math.Max(longest, Math.Max(Away(a, b), Math.Max(Away(b, c), Away(c, a))));
                    }
                }

                Assert.That(longest, Is.LessThan(0.24f), $"{kind}'s front");
                Assert.That(m.TriangleCount, Is.LessThan(3000), $"{kind} stays light");

                float Away(int a, int b)
                {
                    (float X, float Y, float Z) p = m.Vertex(a), q = m.Vertex(b);
                    return MathF.Sqrt(((p.X - q.X) * (p.X - q.X)) + ((p.Y - q.Y) * (p.Y - q.Y)) + ((p.Z - q.Z) * (p.Z - q.Z)));
                }
            }
        }

        [Test]
        public void TheScene_IsTheSame_KeptOrMadeAgain()
        {
            var r = new VolumeRenderer(Look);
            var again = new VolumeRenderer(Look) { Caches = false };
            for (int f = 0; f < 4; f++)
            {
                foreach (VolumeRenderer one in new[] { r, again })
                {
                    one.Begin();
                    one.Ground(SlingshotFormsBoards.Ground(Sizes));
                    SlingshotFormsBoards.Add(one, Sizes[2], 1);
                    SlingshotFormsBoards.Add(one, Sizes[3], 1);
                    one.Add(VolumeItem.Resting(PhysicsItemKind.Keg, PhysicsPose.Upright, 1.3f, 0f, id: 7));
                    one.Add(VolumeItem.Resting(PhysicsItemKind.Brick, PhysicsPose.Upright, 1.3f, 0f, 0.8f, id: 8));
                    one.Add(new VolumeItem(PhysicsItemKind.Ball, 0.9f, 1.4f - (0.1f * f), -0.75f, PhysicsRotation.Identity, id: 9));
                    one.Build();
                }

                Assert.That(r.List.Count, Is.EqualTo(again.List.Count));
                Assert.That(r.List.PointCount, Is.EqualTo(again.List.PointCount));
                for (int i = 0; i < r.List.PointCount; i++)
                {
                    Assert.That(r.List.Points[i * 2], Is.EqualTo(again.List.Points[i * 2]).Within(1e-3f));
                }

                for (int c = 0; c < r.List.Count; c++)
                {
                    if (r.List[c].Role != VolumeRole.Form || r.List[c].Part == VolumeRenderer.GroundTag)
                    {
                        continue;
                    }

                    for (int i = r.List[c].First; i < r.List[c].First + r.List[c].Count; i++)
                    {
                        // To a hair: a kept form is lit again only once its shadow has moved by one.
                        Assert.That(Math.Abs((int)(r.List.Tints[i] & 0xFF) - (int)(again.List.Tints[i] & 0xFF)), Is.LessThan(20));
                    }
                }
            }

            int version = r.Version;
            r.Begin();
            r.Ground(SlingshotFormsBoards.Ground(Sizes));
            SlingshotFormsBoards.Add(r, Sizes[2], 1);
            SlingshotFormsBoards.Add(r, Sizes[3], 1);
            r.Add(VolumeItem.Resting(PhysicsItemKind.Keg, PhysicsPose.Upright, 1.3f, 0f, id: 7));
            r.Add(VolumeItem.Resting(PhysicsItemKind.Brick, PhysicsPose.Upright, 1.3f, 0f, 0.8f, id: 8));
            r.Add(new VolumeItem(PhysicsItemKind.Ball, 0.9f, 1.4f - (0.1f * 3), -0.75f, PhysicsRotation.Identity, id: 9));
            r.Build();
            Assert.That(r.Version, Is.EqualTo(version), "at rest the very same list, drawn from the painter's memory");
        }
    }
}
