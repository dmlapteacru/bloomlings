using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// What Slingshot+'s things look like next to each other, for their artists: <c>--slingshot-looks</c> every look of a kind
    /// (<see cref="SlingshotFormsYard.Looks"/>), whole and struck, large and at the game's size, the acorn last; and
    /// <c>--slingshot-pack</c> a packed table of them (rows and layers, as the game's), at the game's size and twice it.
    /// </summary>
    internal static class SlingshotLooksReview
    {
        private const float Large = 300f, Game = 147f;

        /// <summary>The first id that wears a look.</summary>
        public static int IdOf(PhysicsItemKind kind, int look)
        {
            for (int id = 0; id < 500; id++)
            {
                if (SlingshotFormsYard.Look(new VolumeItem(kind, 0f, 0f, 0f, PhysicsRotation.Identity, id: id)) == look)
                {
                    return id;
                }
            }

            return 0;
        }

        public static int Looks(string output, IReadOnlyList<PhysicsItemKind>? only)
        {
            var kinds = new List<PhysicsItemKind>(only ?? (PhysicsItemKind[])Enum.GetValues(typeof(PhysicsItemKind)));
            kinds.RemoveAll(k => k != VolumeItem.NoKind && SlingshotFormsYard.Looks(k) < 2);
            if (only == null)
            {
                kinds.Add(VolumeItem.NoKind);
            }

            using var p = new SkiaPainter(6600, kinds.Count * 640, new Insets(0, 0));
            p.BeginFrame();
            p.FillRoundGradient(new Box(0f, 0f, p.Width, p.Height), 0f, C.CreamTop, C.WoodLight.Mix(C.CreamFace, 0.5f));
            VolumeRenderer r = SlingshotPhysicsVolumeArt.NewRenderer();
            r.Caches = false;
            for (int k = 0; k < kinds.Count; k++)
            {
                PhysicsItemKind kind = kinds[k];
                float x = 20f, y = (k * 640f) + 250f;
                if (kind == VolumeItem.NoKind)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        r.Begin();
                        SlingshotPhysicsVolumeArt.AddAcorn(r, 0f, 0f, 0f, i < 4 ? 1f : 0.34f, PhysicsRotation.About(0f, 0f, 1f, i * 0.9f).After(PhysicsRotation.About(1f, 0f, 0f, i * 0.4f)));
                        SlingshotPhysicsVolumeArt.Paint(p, r.Build(), new VolumeViewport(x + 200f, y, i < 4 ? Large : Game));
                        x += i < 4 ? 420f : 120f;
                    }

                    continue;
                }

                float[] spans = kind == PhysicsItemKind.Stone ? new[] { PhysicsVolumes.Pebble, PhysicsVolumes.Cobble, PhysicsVolumes.BigStone } : PhysicsVolumes.Spans(kind) ? new[] { 1.4f, 2.6f } : new[] { 0f };
                bool cracks = PhysicsItems.Of(kind).Class == PhysicsClass.Cracks;
                int looks = SlingshotFormsYard.Looks(kind);
                foreach (float span in spans)
                {
                    float wide = PhysicsVolumes.Size(kind, span).Width + 0.32f;
                    for (int look = 0; look < looks; look++)
                    {
                        int id = IdOf(kind, look);
                        for (int damage = 0; damage <= (cracks ? 1 : 0); damage++)
                        {
                            if (x + (wide * Large) > p.Width)
                            {
                                break;
                            }

                            var turn = PhysicsRotation.About(0f, 1f, 0f, (look & 1) == 0 ? 0f : -0.5f);
                            r.Begin();
                            r.Add(new VolumeItem(kind, 0f, 0f, 0f, turn, span, damage, damage, id: id));
                            SlingshotPhysicsVolumeArt.Paint(p, r.Build(), new VolumeViewport(x + (wide * Large / 2f), y, Large));
                            r.Begin();
                            r.Add(new VolumeItem(kind, 0f, 0f, 0f, turn, span, damage, damage, id: id));
                            SlingshotPhysicsVolumeArt.Paint(p, r.Build(), new VolumeViewport(x + (wide * Large / 2f), y + 290f, Game));
                            x += wide * Large;
                        }
                    }
                }
            }

            File.WriteAllBytes(output, p.Png());
            Console.WriteLine(output);
            return 0;
        }

        /// <summary>A packed table of the yard's things, two and three rows deep and four layers high.</summary>
        public static List<VolumeItem> Table(int which)
        {
            var items = new List<VolumeItem>();
            void Put(PhysicsItemKind kind, float x, float z, float floor, float span = 0f, PhysicsPose pose = PhysicsPose.Upright, float turn = 0f, int damage = 0)
            {
                (_, float high, _) = PhysicsVolumes.Posed(kind, pose, span);
                items.Add(new VolumeItem(kind, x, floor + (high / 2f), z, turn != 0f ? PhysicsRotation.About(0f, 1f, 0f, turn).After(PhysicsRotation.Of(pose)) : PhysicsRotation.Of(pose), span, damage, damage, id: items.Count));
            }

            const float S3 = PhysicsVolumes.Storey3, Board = PhysicsVolumes.Board;
            if (which == 0)
            {
                // Crates and kegs under a shelf of planks, crates, a birdhouse, a boot and balls on it.
                foreach (float z in new[] { 0.52f, -0.52f })
                {
                    for (int i = 0; i < 3; i++)
                    {
                        Put(PhysicsItemKind.Crate, 0.75f + (i * 1.06f), z, 0f, damage: i == 1 && z < 0f ? 1 : 0);
                    }

                    Put(PhysicsItemKind.Keg, 4.4f, z * 0.85f, 0f, damage: z < 0f ? 1 : 0);
                    Put(PhysicsItemKind.Keg, 5.28f, z * 0.85f, 0f);
                    Put(PhysicsItemKind.Keg, 6.1f, z * 0.85f, 0f, pose: PhysicsPose.LyingZ);
                }

                foreach (float z in new[] { 0.71f, 0f, -0.71f })
                {
                    Put(PhysicsItemKind.Plank, 1.81f, z, S3, 3.2f);
                    Put(PhysicsItemKind.Plank, 4.85f, z, S3, 1.8f, damage: z < 0f ? 1 : 0);
                }

                float up = S3 + Board;
                for (int i = 0; i < 2; i++)
                {
                    Put(PhysicsItemKind.Crate, 0.9f + (i * 1.06f), 0.5f, up);
                    Put(PhysicsItemKind.Crate, 0.9f + (i * 1.06f), -0.52f, up);
                    Put(PhysicsItemKind.Ball, 4.3f + (i * 0.7f), -0.5f, up);
                    Put(PhysicsItemKind.Yarn, 4.3f + (i * 0.7f), 0.3f, up);
                }

                Put(PhysicsItemKind.Boot, 2.9f, -0.6f, up, turn: 0.3f);
                Put(PhysicsItemKind.Boot, 2.95f, 0.2f, up);
                Put(PhysicsItemKind.Birdhouse, 1.4f, 0f, up + S3);
                Put(PhysicsItemKind.Stone, 5.6f, -0.4f, up, PhysicsVolumes.Pebble);
                return items;
            }

            // A castle: posts and slabs, a brick wall, stones.
            foreach (float x in new[] { 0.5f, 2.6f })
            {
                Put(PhysicsItemKind.Post, x, -0.45f, 0f);
                Put(PhysicsItemKind.Post, x, 0.45f, 0f);
            }

            float post = PhysicsVolumes.Size(PhysicsItemKind.Post).Height, slab = PhysicsVolumes.Size(PhysicsItemKind.Slab).Height;
            Put(PhysicsItemKind.Slab, 1.55f, -0.45f, post, 2.7f);
            Put(PhysicsItemKind.Slab, 1.55f, 0.45f, post, 2.7f);
            Put(PhysicsItemKind.Boulder, 1.55f, -0.4f, 0f);
            Put(PhysicsItemKind.Stone, 1.1f, -0.3f, post + slab, PhysicsVolumes.BigStone);
            Put(PhysicsItemKind.Stone, 2f, -0.3f, post + slab, PhysicsVolumes.Cobble);
            Put(PhysicsItemKind.Birdhouse, 1.5f, 0.45f, post + slab);
            for (int row = 0; row < 7; row++)
            {
                foreach (float z in new[] { 0.23f, -0.23f })
                {
                    for (int i = 0; i < 3; i++)
                    {
                        Put(PhysicsItemKind.Brick, 3.6f + (i * 0.91f) + ((row & 1) * 0.24f), z, row * 0.32f, damage: (i + row) % 5 == 4 && z < 0f ? 1 : 0);
                    }
                }
            }

            for (int i = 0; i < 4; i++)
            {
                Put(PhysicsItemKind.Stone, 3.6f + (i * 0.72f), -0.8f, 0f, i switch { 0 => PhysicsVolumes.Pebble, 1 => PhysicsVolumes.Cobble, 2 => PhysicsVolumes.BigStone, _ => PhysicsVolumes.Pebble });
            }

            Put(PhysicsItemKind.Slab, 4.7f, 0f, 7 * 0.32f, 1.6f);
            Put(PhysicsItemKind.Keg, 4.7f, 0f, (7 * 0.32f) + slab);
            return items;
        }

        public static int Pack(string output)
        {
            using var p = new SkiaPainter(3200, 2 * 1180, new Insets(0, 0));
            p.BeginFrame();
            p.FillRoundGradient(new Box(0f, 0f, p.Width, p.Height), 0f, C.CreamTop, C.RayLight.Mix(C.StoneMoss, 0.25f));
            for (int which = 0; which < 2; which++)
            {
                foreach ((float cell, float x, float y) in new[] { (Large, 40f, (which * 1180f) + 1040f), (Game, 2160f, (which * 1180f) + 640f) })
                {
                    VolumeRenderer r = SlingshotPhysicsVolumeArt.NewRenderer();
                    r.Begin();
                    SlingshotPhysicsVolumeArt.AddTable(r, floor: -0.7f);
                    foreach (VolumeItem item in Table(which))
                    {
                        r.Add(item);
                    }

                    SlingshotPhysicsVolumeArt.Paint(p, r.Build(), new VolumeViewport(x, y, cell));
                }
            }

            File.WriteAllBytes(output, p.Png());
            Console.WriteLine(output);

            // The same two on the page: the owner's fair behind them, on the owner's tables.
            for (int which = 0; which < 2; which++)
            {
                using var page = new SkiaPainter(1080, 2340, new Insets(110, 63));
                page.BeginFrame();
                SlingshotRegions regions = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(page.Width, page.Height, page.Insets), page.U(1f));
                SlingshotPhysicsArt.Garden(page, regions, page.Width, page.Height);
                VolumeRenderer r = SlingshotPhysicsVolumeArt.NewRenderer();
                r.Begin();
                SlingshotPhysicsVolumeArt.TablePicture? table = SlingshotPhysicsScreen.TablePicture(page, which);
                if (table is { } picture)
                {
                    SlingshotPhysicsVolumeArt.AddTablePicture(r, picture.Table);
                }

                foreach (VolumeItem item in Table(which))
                {
                    r.Add(item);
                }

                SlingshotPhysicsVolumeArt.AddAcorn(r, 5.4f, 2.9f, -1f, SlingshotPhysicsLook.AcornCells * 1.6f, PhysicsRotation.About(0f, 0f, 1f, 0.7f));
                r.Build();
                SlingshotPhysicsVolumeArt.PaintKept(page, r, SlingshotPhysicsLook.View(regions), null, table);
                string path = Path.ChangeExtension(output, null) + "-page" + (which + 1) + ".png";
                File.WriteAllBytes(path, page.Png());
                Console.WriteLine(path);
            }

            return 0;
        }
    }
}
