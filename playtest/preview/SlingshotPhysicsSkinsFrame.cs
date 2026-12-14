using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The owner's check of the skins pilot (frame 376; the owner's jar pictures of 2026-12-14): a Spring jar and a Valentine jar
    /// tumbling through six turns, the eight labels on upright jars and the six lids on jars lying toward the viewer, a jar
    /// popping on a small table (whole, struck, then its pieces cut from it carrying its label and lid), a jar popping under a
    /// slab it held up (its pieces stay under the slab), and the drawn jar the game shows while a picture is missing.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> SlingshotPhysicsSkinsPilot(ContentSet content)
        {
            yield return new Fixture(376, "slingshot-physics-skins", "Twig's Slingshot+'s skins pilot: the owner's jar labels and lids in both themes, a jar tumbling, its pop cut from the drawn jar, a pop under a slab, and the drawn stand-in", (p, data) =>
            {
                p.BeginFrame();
                SkinsSheet(p);
            });
        }

        /// <summary>The six turns a tumbling jar is shown in.</summary>
        private static readonly PhysicsRotation[] Tumble =
        {
            PhysicsRotation.About(0f, 1f, 0f, 0.15f),
            PhysicsRotation.About(0f, 0f, 1f, -0.45f).After(PhysicsRotation.About(0f, 1f, 0f, 0.35f)),
            PhysicsRotation.About(1f, 0f, 0f, -0.95f).After(PhysicsRotation.About(0f, 1f, 0f, -0.2f)),
            PhysicsRotation.About(0f, 0f, 1f, 0.5f).After(PhysicsRotation.Of(PhysicsPose.LyingZ)),
            PhysicsRotation.About(0f, 0f, 1f, 2.4f).After(PhysicsRotation.About(0f, 1f, 0f, -0.5f)),
            PhysicsRotation.About(1f, 0f, 0f, 0.35f).After(PhysicsRotation.Of(PhysicsPose.LyingX)),
        };

        private static void SkinsSheet(SkiaPainter p)
        {
            Box screen = new Box(0f, 0f, p.Width, p.Height);
            p.FillRoundGradient(screen, 0f, C.RayLight.Mix(C.CreamTop, 0.5f), C.WoodLight.Mix(C.CreamFace, 0.45f));
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            VolumeRenderer renderer = SlingshotPhysicsVolumeArt.NewRenderer();
            float label = p.U(26f);
            string[] titles =
            {
                "Spring: a jar tumbling",
                "Valentine: a jar tumbling",
                "the eight labels (Spring, then Valentine)",
                "the six lids: four fruits, the spring and the hearts",
                "a pop: whole, struck, its pieces at 0.05, 0.15 and 0.3 s",
                "a pop under the slab it held: its pieces stay under it",
                "the drawn jar while a picture is missing, and its pop",
            };
            float top = safe.Top + p.U(8f), row = (safe.Bottom - p.U(8f) - top) / titles.Length;
            for (int r = 0; r < titles.Length; r++)
            {
                Box band = new Box(safe.Left, top + (r * row), safe.Right, top + ((r + 1) * row));
                p.Text(titles[r], band.CenterX, band.Top + (label / 2f), T.Caption, C.InkBrownSoft, band.Width * 0.95f);
                Box art = new Box(band.Left + p.U(4f), band.Top + label, band.Right - p.U(4f), band.Bottom - p.U(4f));
                switch (r)
                {
                    case 0:
                    case 1:
                    {
                        SlingshotTheme theme = r == 0 ? SlingshotTheme.Spring : SlingshotTheme.Valentine;
                        int design = SlingshotPhysicsSkins.Design(theme, r == 0 ? 0 : 3, false);
                        for (int i = 0; i < Tumble.Length; i++)
                        {
                            JarCell(p, renderer, Cell(art, i, Tumble.Length), new VolumeItem(PhysicsItemKind.Jar, 0f, 0f, 0f, Tumble[i], design: design));
                        }

                        break;
                    }

                    case 2:
                        for (int i = 0; i < 8; i++)
                        {
                            int design = SlingshotPhysicsSkins.Design(i < 4 ? SlingshotTheme.Spring : SlingshotTheme.Valentine, i % 4, false);
                            JarCell(p, renderer, Cell(art, i, 8), new VolumeItem(PhysicsItemKind.Jar, 0f, 0f, 0f, PhysicsRotation.Identity, design: design));
                        }

                        break;
                    case 3:
                        for (int i = 0; i < 6; i++)
                        {
                            SlingshotTheme theme = i == 5 ? SlingshotTheme.Valentine : SlingshotTheme.Spring;
                            int design = SlingshotPhysicsSkins.Design(theme, i % 4, i >= 4);
                            JarCell(p, renderer, Cell(art, i, 6), new VolumeItem(PhysicsItemKind.Jar, 0f, 0f, 0f, PhysicsRotation.Of(PhysicsPose.LyingZ), design: design));
                        }

                        break;
                    case 4:
                        PopRow(p, renderer, art, SlingshotPhysicsSkins.Design(SlingshotTheme.Spring, 2, true), 21);
                        break;
                    case 5:
                        SlabPop(p, renderer, art);
                        break;
                    default:
                    {
                        // Design 0 (the drawn label and gingham lid) in two turns, then its pop.
                        JarCell(p, renderer, Cell(art, 0, 5), new VolumeItem(PhysicsItemKind.Jar, 0f, 0f, 0f, Tumble[0]));
                        JarCell(p, renderer, Cell(art, 1, 5), new VolumeItem(PhysicsItemKind.Jar, 0f, 0f, 0f, Tumble[3]));
                        JarCell(p, renderer, Cell(art, 2, 5), new VolumeItem(PhysicsItemKind.Jar, 0f, 0f, 0f, Tumble[1]));
                        PopCell(p, renderer, Cell(art, 3, 5), 0, 0.08f, 31);
                        PopCell(p, renderer, Cell(art, 4, 5), 0, 0.2f, 31);
                        break;
                    }
                }
            }

            Expect(p.Slots.Contains(SlingshotPhysicsSkins.Slot), "the jars wear their pictures");
            foreach (string name in SlingshotPhysicsSkins.OwnerNames())
            {
                Expect(p.HasSprite(name), "the owner's " + name + " is carried");
            }
        }

        private static Box Cell(Box art, int i, int count)
        {
            float w = art.Width / count;
            return new Box(art.Left + (i * w), art.Top, art.Left + ((i + 1) * w), art.Bottom);
        }

        /// <summary>The view of a cell: a jar's turns all fit (a cell and a half wide, a little more high), its foot at the cell's bottom.</summary>
        private static VolumeViewport JarView(Box cell) => VolumeViewport.Fit(cell, -0.72f, -0.72f, 0.72f, 0.78f);

        /// <summary>One jar in the air over its soft shadow.</summary>
        private static void JarCell(SkiaPainter p, VolumeRenderer renderer, Box cell, VolumeItem jar)
        {
            VolumeViewport view = JarView(cell);
            p.FillRound(Box.FromCenter(view.X(0f), view.Y(-0.66f), view.Scale * 0.9f, view.Scale * 0.12f), view.Scale * 0.06f, C.GardenShadow.WithAlpha(0.12f));
            renderer.Begin();
            renderer.Add(jar);
            SlingshotPhysicsVolumeArt.Paint(p, renderer.Build(), view);
        }

        /// <summary>A jar popping on a small table: whole, struck (its flash), then its pieces at three moments.</summary>
        private static void PopRow(SkiaPainter p, VolumeRenderer renderer, Box art, int design, int seed)
        {
            float[] moments = { -1f, 0f, 0.05f, 0.15f, 0.3f };
            for (int i = 0; i < moments.Length; i++)
            {
                PopCell(p, renderer, Cell(art, i, moments.Length), design, moments[i], seed);
            }
        }

        /// <summary>
        /// A jar on a small table <paramref name="since"/> seconds after it popped (−1: whole; 0: just struck, flashing), its
        /// pieces anchored where it stood and its sparkles over them.
        /// </summary>
        private static void PopCell(SkiaPainter p, VolumeRenderer renderer, Box cell, int design, float since, int seed)
        {
            const float Width = 1.6f, Depth = 1.2f;
            VolumeViewport view = VolumeViewport.Fit(cell, -0.15f, -0.95f, Width + 0.15f, 1.35f);
            (_, float height, _) = PhysicsVolumes.Size(PhysicsItemKind.Jar);
            var jar = new VolumeItem(PhysicsItemKind.Jar, Width / 2f, height / 2f, 0f, PhysicsRotation.About(0f, 1f, 0f, 0.1f), design: design);
            renderer.Begin();
            SlingshotPhysicsVolumeArt.AddTable(renderer, 0f, Width, Depth, -0.7f);
            var shards = new VolumeShards(SlingshotPhysicsVolumeArt.Look);
            if (since <= 0f)
            {
                renderer.Add(since < 0f ? jar : jar.With(0, 1, 0.9f));
                SlingshotPhysicsVolumeArt.Paint(p, renderer.Build(), view);
                return;
            }

            shards.Cut(jar, seed);
            Expect(shards.Count >= 9, "a jar pops into nine or more pieces (" + shards.Count + ")");
            renderer.AddAnchor(jar, SlingshotPhysicsBreaks.FirstTag);
            SlingshotPhysicsVolumeArt.Paint(p, renderer.Build(), view, tag => SlingshotPhysicsVolumeArt.Paint(p, shards.At(since), view));
            (float u, float v, _) = PhysicsView.Project(jar.X, jar.Y, jar.Z);
            SlingshotPhysicsArt.Debris(p, PhysicsItemKind.Jar, view.X(u), view.Y(v), 0f, 0f, since, view.Scale, seed, shards: false);
        }

        /// <summary>A slab on two jars, the right one popping at two moments: its pieces drawn where it stood in the order, under the slab.</summary>
        private static void SlabPop(SkiaPainter p, VolumeRenderer renderer, Box art)
        {
            float[] moments = { 0.06f, 0.22f };
            for (int i = 0; i < moments.Length; i++)
            {
                Box cell = Cell(art, i, moments.Length);
                const float Width = 3.4f, Depth = 1.2f;
                VolumeViewport view = VolumeViewport.Fit(cell, -0.15f, -0.95f, Width + 0.15f, 1.75f);
                (_, float height, _) = PhysicsVolumes.Size(PhysicsItemKind.Jar);
                int left = SlingshotPhysicsSkins.Design(SlingshotTheme.Valentine, 0, true), right = SlingshotPhysicsSkins.Design(SlingshotTheme.Valentine, 3, false);
                var popped = new VolumeItem(PhysicsItemKind.Jar, Width - 0.75f, height / 2f, 0f, PhysicsRotation.Identity, design: right);
                renderer.Begin();
                SlingshotPhysicsVolumeArt.AddTable(renderer, 0f, Width, Depth, -0.7f);
                renderer.Add(new VolumeItem(PhysicsItemKind.Jar, 0.75f, height / 2f, 0f, PhysicsRotation.Identity, design: left));
                renderer.Add(VolumeItem.Resting(PhysicsItemKind.Slab, PhysicsPose.Upright, Width / 2f, 0f, height, 2.9f));
                var shards = new VolumeShards(SlingshotPhysicsVolumeArt.Look);
                shards.Cut(popped, 41);
                renderer.AddAnchor(popped, SlingshotPhysicsBreaks.FirstTag);
                VolumeDrawList list = renderer.Build();
                int anchorAt = -1, slabAt = -1;
                for (int c = 0; c < list.Count; c++)
                {
                    anchorAt = list[c].Op == VolumeOp.Anchor ? c : anchorAt;
                    slabAt = slabAt < 0 && list[c].Item == 1 && list[c].Role == VolumeRole.Outline ? c : slabAt;
                }

                Expect(anchorAt >= 0 && slabAt > anchorAt, "the popped jar's pieces are drawn before the slab it held up");
                float since = moments[i];
                SlingshotPhysicsVolumeArt.Paint(p, list, view, tag => SlingshotPhysicsVolumeArt.Paint(p, shards.At(since), view));
            }
        }
    }
}
