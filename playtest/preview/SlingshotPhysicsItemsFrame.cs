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
    /// The review sheet of Twig's Slingshot+'s volumes (frame 373; the owner's twenty objects and "volumetric shapes" of
    /// 2026-12-14, then the stones and bricks of the same day): the twenty-two kinds each on a small table upright, lying along
    /// the table, lying toward the viewer and turned a quarter with its damage (a cracking item at its last hit, tin struck
    /// twice), the acorn in four turns; the sizes on one long table (a small, a medium and a large jar, a pebble, a cobble, a big
    /// stone and the boulder); then a big central structure on the full table built straight from the kit's solids (mossy posts
    /// and slabs framing jars, a pyramid of kegs lying end on over it, a crate, a brick, a stone, a can and a boot in front, the
    /// acorn on its way), a jar popping on it (its pieces cut from the jar's pictures, under the top slab; the jars wear the
    /// owner's labels and lids of both themes), a can's clank and a boot's landing on the ground in front, and a hard knock's dust.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> SlingshotPhysicsItems(ContentSet content)
        {
            yield return new Fixture(373, "slingshot-physics-items", "Twig's Slingshot+'s volumes: the twenty-two kinds upright, lying along, lying toward the viewer and turned with their damage, each on a small table; the jars' and stones' sizes; a big central structure on the full table with a break, two landings and a puff", (p, data) =>
            {
                p.BeginFrame();
                VolumeSheet(p);
            });
        }

        private static readonly PhysicsPose[] SheetPoses = { PhysicsPose.Upright, PhysicsPose.LyingX, PhysicsPose.LyingZ, PhysicsPose.Turned };

        /// <summary>The sizes row: a small, a medium and a large jar, a pebble, a cobble and a big stone (their widths), and the boulder.</summary>
        private static readonly (PhysicsItemKind Kind, float Size)[] SheetSizes =
        {
            (PhysicsItemKind.Jar, PhysicsVolumes.SmallJar), (PhysicsItemKind.Jar, PhysicsVolumes.MediumJar), (PhysicsItemKind.Jar, PhysicsVolumes.LargeJar),
            (PhysicsItemKind.Stone, PhysicsVolumes.Pebble), (PhysicsItemKind.Stone, PhysicsVolumes.Cobble), (PhysicsItemKind.Stone, PhysicsVolumes.BigStone),
            (PhysicsItemKind.Boulder, 0f),
        };

        private static void VolumeSheet(IPainter p)
        {
            Box screen = new Box(0f, 0f, p.Width, p.Height);
            p.FillRoundGradient(screen, 0f, C.RayLight.Mix(C.CreamTop, 0.5f), C.WoodLight.Mix(C.CreamFace, 0.45f));
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            VolumeRenderer renderer = SlingshotPhysicsVolumeArt.NewRenderer();

            // The sheet: three columns of small tables, one a kind and the acorn last; the sizes on one long table; the structure
            // under them.
            float header = p.U(34f), label = p.U(30f);
            int kinds = Enum.GetValues(typeof(PhysicsItemKind)).Length;
            const int columns = 3, SizeRows = 2;
            int rows = (kinds + columns) / columns;
            const float TableWidth = 6.4f, TableDepth = 1.8f, Floor = -0.85f;
            const float MinU = -0.25f, MaxU = TableWidth + 0.25f, MinV = -1.0f, MaxV = 1.95f;
            float cellW = safe.Width / columns;
            float cellH = Math.Min((cellW * (MaxV - MinV) / (MaxU - MinU)) + label, (safe.Height - header) * 0.6f / (rows + SizeRows));
            p.Text("upright · lying along · lying toward · turned and hit", safe.CenterX, safe.Top + (header / 2f), T.Caption, C.InkBrownSoft, safe.Width * 0.95f);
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
                        VolumeItem item = VolumeItem.Resting(kind, SheetPoses[pose], x, 0f, 0f, PhysicsVolumes.Spans(kind) ? 1.4f : 0f, SheetDesign(kind, pose));
                        if (SheetPoses[pose] == PhysicsPose.Turned)
                        {
                            PhysicsItemSpec spec = PhysicsItems.Of(kind);
                            item = item.With(spec.Class == PhysicsClass.Cracks ? 1 : 0, 2, 0f);
                        }

                        renderer.Add(item);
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

            // The sizes: the jar's three and the stones', from a pebble to the boulder, on one long table.
            const float SizesWidth = 7.1f;
            Box sizes = new Box(safe.Left, safe.Top + header + (rows * cellH), safe.Right, safe.Top + header + ((rows + SizeRows) * cellH));
            Box sizesArt = new Box(sizes.Left + p.U(4f), sizes.Top, sizes.Right - p.U(4f), sizes.Bottom - label);
            VolumeViewport sizesView = VolumeViewport.Fit(sizesArt, -0.25f, MinV, SizesWidth + 0.25f, 1.6f);
            renderer.Begin();
            SlingshotPhysicsVolumeArt.AddTable(renderer, 0f, SizesWidth, TableDepth, Floor);
            float sizeX = 0.25f;
            foreach ((PhysicsItemKind kind, float size) in SheetSizes)
            {
                float w = PhysicsVolumes.Size(kind, size).Width;
                sizeX += (w / 2f) + 0.18f;
                renderer.Add(VolumeItem.Resting(kind, PhysicsPose.Upright, sizeX, 0f, 0f, size));
                sizeX += w / 2f;
            }

            SlingshotPhysicsVolumeArt.Paint(p, renderer.Build(), sizesView);
            p.Text("jars: small · medium · large   stones: pebble · cobble · big · boulder", sizes.CenterX, sizes.Bottom - (label / 2f), T.Caption, C.InkBrown, sizes.Width * 0.95f);

            // The big central structure on the full table.
            float top = sizes.Bottom + p.U(8f);
            Box stage = new Box(safe.Left, top, safe.Right, safe.Bottom);
            float floorV = (PhysicsView.FloorY * SheetPitchCos) + (PhysicsView.Front * SheetPitchSin);
            VolumeViewport full = VolumeViewport.Fit(stage, -0.45f, floorV - 0.5f, PhysicsView.TableWidth + 0.45f, 5.1f);
            renderer.Begin();
            SlingshotPhysicsVolumeArt.AddTable(renderer);
            foreach (VolumeItem item in Structure())
            {
                renderer.Add(item);
            }

            SlingshotPhysicsVolumeArt.AddAcorn(renderer, PhysicsView.Mid - 1.9f, 3.6f, -0.9f, 0.34f, PhysicsRotation.About(0f, 0f, 1f, 0.4f));

            // A jar popping on the structure: its pieces cut from the jar as drawn, where it stood under the top slab.
            (_, float slabTop, _) = PhysicsVolumes.Size(PhysicsItemKind.Slab, 1f);
            VolumeItem popped = VolumeItem.Resting(PhysicsItemKind.Jar, PhysicsPose.Upright, PhysicsView.Mid + 1.27f, 0f, slabTop, design: SlingshotPhysicsSkins.Design(SlingshotTheme.Spring, 3, false));
            var shards = new VolumeShards(SlingshotPhysicsVolumeArt.Look);
            shards.Cut(popped, 11);
            renderer.AddAnchor(popped, SlingshotPhysicsBreaks.FirstTag);
            VolumeDrawList list = renderer.Build();
            SlingshotPhysicsVolumeArt.Paint(p, list, full, tag => SlingshotPhysicsVolumeArt.Paint(p, shards.At(0.15f, 0.4f, -0.6f), full));
            Expect(list.Count <= 1000, "the structure's nineteen items stay within the volumes' drawing budget (" + list.Count + " commands)");

            // The popping jar's sparkles, a can's clank and a boot's landing on the ground in front, a hard knock's dust.
            float cell1 = full.Scale;
            (float ju, float jv, _) = PhysicsView.Project(popped.X, popped.Y, popped.Z);
            SlingshotPhysicsArt.Debris(p, PhysicsItemKind.Jar, full.X(ju), full.Y(jv), 0.4f, 0.6f, 0.15f, cell1, 11, shards: false);
            (float cu, float cv, _) = PhysicsView.Project(PhysicsView.Mid - 2.4f, PhysicsView.FloorY, PhysicsView.Front - 0.6f);
            SlingshotPhysicsArt.Debris(p, PhysicsItemKind.Can, full.X(cu), full.Y(cv), 0f, 0f, 0.12f, cell1, 12);
            (float bu, float bv, _) = PhysicsView.Project(PhysicsView.Mid + 2.9f, PhysicsView.FloorY, PhysicsView.Front - 0.5f);
            SlingshotPhysicsArt.Debris(p, PhysicsItemKind.Boot, full.X(bu), full.Y(bv), 0f, 0f, 0.14f, cell1, 13);
            (float pu, float pv, _) = PhysicsView.Project(PhysicsView.Mid + 1.95f, 0f, -0.3f);
            SlingshotPhysicsArt.Puff(p, full.X(pu), full.Y(pv), 0.8f, 0.12f, cell1);
        }

        /// <summary>The jars' designs on the sheet (the owner's pictures, both themes; the other kinds have none).</summary>
        private static int SheetDesign(PhysicsItemKind kind, int pose) => kind != PhysicsItemKind.Jar ? 0 : pose switch
        {
            0 => SlingshotPhysicsSkins.Design(SlingshotTheme.Spring, 0, false),
            1 => SlingshotPhysicsSkins.Design(SlingshotTheme.Valentine, 1, false),
            2 => SlingshotPhysicsSkins.Design(SlingshotTheme.Valentine, 2, true),
            _ => SlingshotPhysicsSkins.Design(SlingshotTheme.Spring, 3, true),
        };

        private static readonly float SheetPitchCos = (float)Math.Cos(PhysicsView.Pitch), SheetPitchSin = (float)Math.Sin(PhysicsView.Pitch);

        /// <summary>
        /// A sample big structure in the middle of the table: two mossy posts with a slab between their feet and a long slab over
        /// their tops, three jars and a honey pot framed inside, a pyramid of six kegs lying end on over the top slab; a cracked crate,
        /// a cracked brick with a big mossy stone on it, a twice struck can and a boot in front, a flashing jar.
        /// </summary>
        private static IEnumerable<VolumeItem> Structure()
        {
            const float middle = PhysicsView.Mid;
            (float postW, float postH, _) = PhysicsVolumes.Size(PhysicsItemKind.Post);
            (_, float slabH, _) = PhysicsVolumes.Size(PhysicsItemKind.Slab, 1f);
            float left = middle - 1.95f, right = middle + 1.95f;
            yield return VolumeItem.Resting(PhysicsItemKind.Post, PhysicsPose.Upright, left, 0f);
            yield return VolumeItem.Resting(PhysicsItemKind.Post, PhysicsPose.Upright, right, 0f);
            float inner = (right - left) - postW - 0.04f;
            yield return VolumeItem.Resting(PhysicsItemKind.Slab, PhysicsPose.Upright, middle, 0f, 0f, inner);
            float shelf = slabH;
            yield return VolumeItem.Resting(PhysicsItemKind.Jar, PhysicsPose.Upright, middle - 1.27f, 0f, shelf, design: SlingshotPhysicsSkins.Design(SlingshotTheme.Spring, 0, false));
            yield return VolumeItem.Resting(PhysicsItemKind.Jar, PhysicsPose.Upright, middle - 0.45f, 0f, shelf, design: SlingshotPhysicsSkins.Design(SlingshotTheme.Spring, 2, true)).With(0, 0, 0.55f);
            yield return VolumeItem.Resting(PhysicsItemKind.HoneyPot, PhysicsPose.Upright, middle + 0.41f, 0.05f, shelf);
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

            yield return VolumeItem.Resting(PhysicsItemKind.Crate, PhysicsPose.Upright, middle - 2.45f, -0.55f).With(1, 0, 0f);
            (_, float brickH, _) = PhysicsVolumes.Size(PhysicsItemKind.Brick);
            yield return VolumeItem.Resting(PhysicsItemKind.Brick, PhysicsPose.Upright, middle - 1.2f, -0.75f).With(1, 0, 0f);
            yield return VolumeItem.Resting(PhysicsItemKind.Stone, PhysicsPose.Upright, middle - 1.2f, -0.75f, brickH, PhysicsVolumes.BigStone);
            yield return VolumeItem.Resting(PhysicsItemKind.Can, PhysicsPose.Upright, middle + 2.35f, -0.75f).With(0, 2, 0f);
            yield return new VolumeItem(PhysicsItemKind.Boot, middle + 2.75f, PhysicsVolumes.Size(PhysicsItemKind.Boot).Height / 2f, 0.35f, PhysicsRotation.About(0f, 1f, 0f, -0.5f));
        }
    }
}
