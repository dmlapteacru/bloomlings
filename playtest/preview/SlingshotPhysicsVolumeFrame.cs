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
    /// The review sheet of Twig's Slingshot+ in volumes (frame 376; the owner's "volumetric shapes" of 2026-12-14): the twenty
    /// kinds each on a small table upright, lying along the table, lying toward the viewer and turned a quarter, the acorn in
    /// four turns; then a big central structure on the full table (mossy posts and slabs framing jars, a pyramid of kegs lying
    /// end on over it, a crate, a can and a boot in front, the acorn on its way), built straight from the kit's solids.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> SlingshotPhysicsVolume(ContentSet content)
        {
            yield return new Fixture(376, "slingshot-physics-volumes", "Twig's Slingshot+ in volumes: the twenty kinds upright, lying along, lying toward the viewer and turned, each on a small table; a big central structure on the full table", (p, data) =>
            {
                p.BeginFrame();
                VolumeSheet(p);
            });
        }

        private static readonly PhysicsPose[] SheetPoses = { PhysicsPose.Upright, PhysicsPose.LyingX, PhysicsPose.LyingZ, PhysicsPose.Turned };

        private static void VolumeSheet(IPainter p)
        {
            Box screen = new Box(0f, 0f, p.Width, p.Height);
            p.FillRoundGradient(screen, 0f, C.RayLight.Mix(C.CreamTop, 0.5f), C.WoodLight.Mix(C.CreamFace, 0.45f));
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            VolumeRenderer renderer = SlingshotPhysicsVolumeArt.NewRenderer();

            // The sheet: three columns of small tables, one a kind and the acorn last; the structure under it.
            float header = p.U(34f), label = p.U(30f);
            const int columns = 3, rows = 7;
            const float TableWidth = 6.4f, TableDepth = 1.8f, Floor = -0.85f;
            const float MinU = -0.25f, MaxU = TableWidth + 0.25f, MinV = -1.0f, MaxV = 1.95f;
            float cellW = safe.Width / columns;
            float cellH = Math.Min((cellW * (MaxV - MinV) / (MaxU - MinU)) + label, (safe.Height - header) * 0.55f / rows);
            p.Text("upright · lying along · lying toward · turned", safe.CenterX, safe.Top + (header / 2f), T.Caption, C.InkBrownSoft, safe.Width * 0.95f);
            int kinds = Enum.GetValues(typeof(PhysicsItemKind)).Length;
            for (int k = 0; k <= kinds; k++)
            {
                int column = k % columns, row = k / columns;
                Box cell = new Box(safe.Left + (column * cellW), safe.Top + header + (row * cellH), safe.Left + ((column + 1) * cellW), safe.Top + header + ((row + 1) * cellH));
                Box art = new Box(cell.Left + p.U(4f), cell.Top, cell.Right - p.U(4f), cell.Bottom - label);
                VolumeViewport view = VolumeViewport.Fit(art, MinU, MinV, MaxU, MaxV);
                renderer.Begin();
                SlingshotPhysicsVolumeArt.AddTable(renderer, 0f, TableWidth, TableDepth, Floor);
                for (int pose = 0; pose < SheetPoses.Length; pose++)
                {
                    float x = (TableWidth / 8f) * ((2 * pose) + 1);
                    if (k < kinds)
                    {
                        var kind = (PhysicsItemKind)k;
                        renderer.Add(VolumeItem.Resting(kind, SheetPoses[pose], x, 0f, 0f, 1.4f));
                    }
                    else
                    {
                        PhysicsRotation turn = PhysicsRotation.About(0f, 0f, 1f, pose * 0.9f).After(PhysicsRotation.About(1f, 0f, 0f, pose * 0.35f));
                        SlingshotPhysicsVolumeArt.AddAcorn(renderer, x, 0.42f, 0f, 0.62f, turn);
                    }
                }

                SlingshotPhysicsVolumeArt.Paint(p, renderer.Build(), view);
                string name = k < kinds ? ((PhysicsItemKind)k).ToString() : "Acorn";
                p.Text(name, cell.CenterX, cell.Bottom - (label / 2f), T.Caption, C.InkBrown, cell.Width * 0.9f);
            }

            // The big central structure on the full table.
            float top = safe.Top + header + (rows * cellH) + p.U(8f);
            Box stage = new Box(safe.Left, top, safe.Right, safe.Bottom);
            float floorV = (PhysicsView.FloorY * VolumePitchCos) - (PhysicsView.Back * VolumePitchSin);
            VolumeViewport full = VolumeViewport.Fit(stage, -0.45f, floorV - 0.1f, PhysicsView.TableWidth + 0.45f, 5.1f);
            renderer.Begin();
            SlingshotPhysicsVolumeArt.AddTable(renderer);
            foreach (VolumeItem item in Structure())
            {
                renderer.Add(item);
            }

            SlingshotPhysicsVolumeArt.AddAcorn(renderer, 2.1f, 3.6f, -0.9f, 0.34f, PhysicsRotation.About(0f, 0f, 1f, 0.4f));
            VolumeDrawList list = renderer.Build();
            SlingshotPhysicsVolumeArt.Paint(p, list, full);
            Expect(list.Count <= 1000, "the structure's seventeen items stay within the volumes' drawing budget (" + list.Count + " commands)");
        }

        private static readonly float VolumePitchCos = (float)Math.Cos(PhysicsView.Pitch), VolumePitchSin = (float)Math.Sin(PhysicsView.Pitch);

        /// <summary>
        /// A sample big structure in the middle of the table: two mossy posts with a slab between their feet and a long slab over
        /// their tops, three jars and a honey pot framed inside, a pyramid of six kegs lying end on over the top slab; a cracked crate,
        /// a twice struck can and a boot in front, a flashing jar.
        /// </summary>
        private static IEnumerable<VolumeItem> Structure()
        {
            const float middle = PhysicsView.TableWidth / 2f;
            (float postW, float postH, _) = PhysicsVolumes.Size(PhysicsItemKind.Post);
            (_, float slabH, _) = PhysicsVolumes.Size(PhysicsItemKind.Slab, 1f);
            float left = middle - 1.95f, right = middle + 1.95f;
            yield return VolumeItem.Resting(PhysicsItemKind.Post, PhysicsPose.Upright, left, 0f);
            yield return VolumeItem.Resting(PhysicsItemKind.Post, PhysicsPose.Upright, right, 0f);
            float inner = (right - left) - postW - 0.04f;
            yield return VolumeItem.Resting(PhysicsItemKind.Slab, PhysicsPose.Upright, middle, 0f, 0f, inner);
            float shelf = slabH;
            yield return VolumeItem.Resting(PhysicsItemKind.Jar, PhysicsPose.Upright, middle - 1.27f, 0f, shelf);
            yield return VolumeItem.Resting(PhysicsItemKind.Jar, PhysicsPose.Upright, middle - 0.45f, 0f, shelf).With(0, 0, 0.55f);
            yield return VolumeItem.Resting(PhysicsItemKind.HoneyPot, PhysicsPose.Upright, middle + 0.41f, 0.05f, shelf);
            yield return VolumeItem.Resting(PhysicsItemKind.Jar, PhysicsPose.Upright, middle + 1.27f, 0f, shelf);
            float lintel = postH;
            yield return VolumeItem.Resting(PhysicsItemKind.Slab, PhysicsPose.Upright, middle, 0f, lintel, (right - left) + postW + 0.3f);

            // The pyramid of kegs lying end on (rolling left and right), as the candies of the owner's video.
            (float kegW, float kegH, _) = PhysicsVolumes.Posed(PhysicsItemKind.Keg, PhysicsPose.LyingZ);
            float floor = lintel + slabH;
            for (int row = 0; row < 3; row++)
            {
                int count = 3 - row;
                for (int i = 0; i < count; i++)
                {
                    float x = middle + ((i - ((count - 1) / 2f)) * kegW);
                    float y = floor + (kegH / 2f) + (row * kegH * 0.866f);
                    yield return new VolumeItem(PhysicsItemKind.Keg, x, y, 0f, PhysicsRotation.Of(PhysicsPose.LyingZ));
                }
            }

            yield return VolumeItem.Resting(PhysicsItemKind.Crate, PhysicsPose.Upright, 0.95f, -0.55f).With(1, 0, 0f);
            yield return VolumeItem.Resting(PhysicsItemKind.Can, PhysicsPose.Upright, 6.75f, -0.75f).With(0, 2, 0f);
            yield return new VolumeItem(PhysicsItemKind.Boot, 7.3f, PhysicsVolumes.Size(PhysicsItemKind.Boot).Height / 2f, 0.35f, PhysicsRotation.About(0f, 1f, 0f, -0.5f));
        }
    }
}
