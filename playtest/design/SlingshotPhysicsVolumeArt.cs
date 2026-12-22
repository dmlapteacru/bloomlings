using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Twig's Slingshot+'s world as shaded volumes (the owner's choice of 2026-12-14: real 3D bodies drawn from one fixed
    /// viewpoint; the owner's request of 2026-12-15: "more volumetric, cartoon realistic, natural textures", no dark outline):
    /// the twenty-two kinds with their identity on their surfaces, each part of a material family (<see cref="VolumeFamily"/>:
    /// glass, porcelain, clay, wood, tin, rubber, wool, stone, moss…) lit smoothly by its light pictures
    /// (<see cref="SlingshotPhysicsMatcaps"/>), a detail picture over it (pits, grain, pores, flecks), its decorations raised on
    /// or grooved into its surface in the same light; the one wooden table as a volume, the acorn as a small one. The kit's
    /// <see cref="VolumeRenderer"/> builds, turns, culls, lights, edges and orders the solids; this class gives it each kind's
    /// skins and decorations (<see cref="IVolumeLook"/>), then paints its draw list through the painter.
    /// <para>Each frame: <c>r.Begin()</c>, <see cref="AddTable"/>, <c>r.Add(item)</c> for every item, <see cref="AddAcorn"/> while
    /// one flies, then <see cref="Paint"/>(p, r.Build(), view); or <see cref="Stage"/> for all of it.</para>
    /// </summary>
    public static class SlingshotPhysicsVolumeArt
    {
        /// <summary>The free solids' tags: the table's top (it catches the blob shadows), its apron and legs, the acorn's nut, cap and stem.</summary>
        public const int TableTop = 1, TableApron = 2, TableLeg = 3, AcornNut = 4, AcornCap = 5, AcornStem = 6;

        /// <summary>The table's legs and apron (cells), the legs set in from the ends and the edges.</summary>
        public const float LegSize = 0.3f, LegInsetX = 0.42f, LegInsetZ = 0.3f, ApronHeight = 0.22f;

        /// <summary>The look every renderer of the page shares (it keeps no state).</summary>
        public static readonly IVolumeLook Look = new Recipes();

        /// <summary>A renderer with this look; keep one per page and reuse it every frame.</summary>
        public static VolumeRenderer NewRenderer() => new VolumeRenderer(Look);

        /// <summary>
        /// The one wooden table: its top plate from <paramref name="left"/> over <paramref name="width"/> cells and
        /// <paramref name="depth"/> deep, its top at the world's y = 0 (it catches the items' blob shadows), an apron under it,
        /// and four square legs down to <paramref name="floor"/>.
        /// </summary>
        public static void AddTable(VolumeRenderer r, float left = 0f, float width = PhysicsView.TableWidth, float depth = PhysicsView.TableDepth, float floor = PhysicsView.FloorY)
        {
            float thick = PhysicsView.TableThickness, right = left + width;
            VolumeSkin top = VolumeSkin.Of(VolumeFamily.Wood, WoodFront, SlingshotPhysicsMatcaps.Tone(C.WoodLight, 0.88f, 0.12f), C.WoodDark, "grain", 0.2f);
            r.AddSolid(new VolumeSolid(PhysicsPartShape.Box, left + (width / 2f), -thick / 2f, 0f, width, thick, depth, PhysicsRotation.Identity, top, TableTop, shadow: VolumeShadow.Catches));
            float apronTop = -thick, legTop = apronTop - ApronHeight;
            VolumeSkin apron = VolumeSkin.Of(VolumeFamily.Wood, C.WoodDark, detail: "grain");
            r.AddSolid(new VolumeSolid(PhysicsPartShape.Box, left + (width / 2f), apronTop - (ApronHeight / 2f), 0f, width - (2f * LegInsetX), ApronHeight, depth - (2f * LegInsetZ), PhysicsRotation.Identity, apron, TableApron));
            if (floor >= legTop)
            {
                return;
            }

            VolumeSkin leg = VolumeSkin.Of(VolumeFamily.Wood, C.WoodDarkTop, foot: C.WoodDark, detail: "grain");
            float height = legTop - floor;
            for (int i = 0; i < 4; i++)
            {
                float x = (i & 1) == 0 ? left + LegInsetX + (LegSize / 2f) : right - LegInsetX - (LegSize / 2f);
                float z = (i & 2) == 0 ? -(depth / 2f) + LegInsetZ + (LegSize / 2f) : (depth / 2f) - LegInsetZ - (LegSize / 2f);
                r.AddSolid(new VolumeSolid(PhysicsPartShape.Box, x, floor + (height / 2f), z, LegSize, height, LegSize, PhysicsRotation.Identity, leg, TableLeg));
            }
        }

        /// <summary>
        /// The tags of the owner's table picture's order proxies (<see cref="AddTablePicture"/>): its top, its front-left and
        /// front-right legs (each drawn as a slice of the picture), and the apron and back legs (drawn as nothing).
        /// </summary>
        public const int PictureTop = 7, PictureLeftLeg = 8, PictureRightLeg = 9, PictureHidden = 10;

        private const int TableTags = (1 << TableTop) | (1 << TableApron) | (1 << TableLeg) | (1 << PictureTop) | (1 << PictureLeftLeg) | (1 << PictureRightLeg) | (1 << PictureHidden);

        /// <summary>
        /// The physics table as the order proxies of the owner's table picture (<see cref="SlingshotScenePictures"/>): the same
        /// top and apron as <see cref="AddTable"/>, its front legs under the picture's front legs (their feet across the table,
        /// from <see cref="SlingshotScenePictures.LegFrontZ"/> back) and the back legs behind them. Nothing of it is painted:
        /// <see cref="Paint"/> draws the picture's slices at the top's and the front legs' turns instead (by their tags,
        /// <see cref="PictureTop"/>, <see cref="PictureLeftLeg"/>, <see cref="PictureRightLeg"/>).
        /// </summary>
        public static void AddTablePicture(VolumeRenderer r, SlingshotTablePicture table)
        {
            float thick = PhysicsView.TableThickness, width = PhysicsView.TableWidth, depth = PhysicsView.TableDepth;
            VolumeSkin skin = VolumeSkin.Of(VolumeFamily.Wood, WoodFront);
            r.AddSolid(new VolumeSolid(PhysicsPartShape.Box, width / 2f, -thick / 2f, 0f, width, thick, depth, PhysicsRotation.Identity, skin, PictureTop, shadow: VolumeShadow.Catches));
            float apronTop = -thick, legTop = apronTop - ApronHeight;
            r.AddSolid(new VolumeSolid(PhysicsPartShape.Box, width / 2f, apronTop - (ApronHeight / 2f), 0f, width - (2f * LegInsetX), ApronHeight, depth - (2f * LegInsetZ), PhysicsRotation.Identity, skin, PictureHidden));
            float height = legTop - PhysicsView.FloorY;
            const float LegDepth = SlingshotScenePictures.LegDepth;
            for (int i = 0; i < 4; i++)
            {
                (float from, float to) = (i & 1) == 0 ? table.LeftLeg : table.RightLeg;
                float z = (i & 2) == 0 ? SlingshotScenePictures.LegFrontZ + (LegDepth / 2f) : -SlingshotScenePictures.LegFrontZ - (LegDepth / 2f);
                int tag = (i & 2) != 0 ? PictureHidden : (i & 1) == 0 ? PictureLeftLeg : PictureRightLeg;
                r.AddSolid(new VolumeSolid(PhysicsPartShape.Box, (from + to) / 2f, PhysicsView.FloorY + (height / 2f), z, to - from, height, LegDepth, PhysicsRotation.Identity, skin, tag));
            }
        }

        /// <summary>
        /// The owner's table picture drawn at its proxies' turns in a draw list (<see cref="AddTablePicture"/>): the picture's
        /// name in the painter and its slice lines.
        /// </summary>
        public readonly struct TablePicture
        {
            public TablePicture(string name, SlingshotTablePicture table)
            {
                Name = name;
                Table = table;
            }

            public string Name { get; }

            public SlingshotTablePicture Table { get; }
        }

        /// <summary>
        /// One slice of the owner's table picture where its proxy stands in the order: the top with its cloth and apron at the
        /// top's turn, the left and right legs at the front legs'; nothing for the apron and the back legs. The slice comes
        /// from the stored picture's own pixels (the APK may keep it smaller than made).
        /// </summary>
        private static void TableSlice(IPainter p, TablePicture table, int tag, VolumeViewport view)
        {
            SlingshotScenePictures.Slice slice;
            switch (tag)
            {
                case PictureTop:
                    slice = SlingshotScenePictures.Slice.Top;
                    break;
                case PictureLeftLeg:
                    slice = SlingshotScenePictures.Slice.LeftLegs;
                    break;
                case PictureRightLeg:
                    slice = SlingshotScenePictures.Slice.RightLegs;
                    break;
                default:
                    return;
            }

            (int w, int h) = p.SpriteSize(table.Name) ?? (SlingshotScenePictures.CanvasWidth, SlingshotScenePictures.CanvasHeight);
            Box source = SlingshotScenePictures.Scaled(SlingshotScenePictures.Source(table.Table, slice), w, h);
            p.SpritePart(table.Name, source, SlingshotScenePictures.Place(table.Table, slice, view));
        }

        /// <summary>The acorn (<see cref="SlingshotFormsYard"/>), <paramref name="size"/> cells across, turned; it casts a blob shadow on the table.</summary>
        public static void AddAcorn(VolumeRenderer r, float x, float y, float z, float size, PhysicsRotation turn, float alpha = 1f)
        {
            var thing = new VolumeItem(VolumeItem.NoKind, x, y, z, turn, alpha: alpha, design: SlingshotFormsYard.Acorn, moving: true);
            r.AddForm(thing, new PhysicsPart(PhysicsPartShape.Sphere, 0f, 0f, 0f, size, size, size), size, AcornNut);
        }

        /// <summary>
        /// Builds the forms (<see cref="IVolumeForms"/>) of every table's items on a worker thread, each whole and after a hit, so
        /// the first frame of a table never builds them on the drawing thread (a few milliseconds each on a computer); the page
        /// calls it once as it opens. A form asked for meanwhile is waited for or built where it is asked for.
        /// </summary>
        public static void Prepare(IReadOnlyList<VolumeItem> items)
        {
            if (!(Look is IVolumeForms) || items.Count == 0)
            {
                return;
            }

            var copy = new List<VolumeItem>(items);
            System.Threading.Tasks.Task.Run(() =>
            {
                for (int damage = 0; damage < 2; damage++)
                {
                    foreach (VolumeItem item in copy)
                    {
                        VolumeForms.Of(Look, item.With(damage, damage, 0f));
                    }
                }
            });
        }

        /// <summary>
        /// Makes ahead every picture a table's items will ask for (a warming painter's, <see cref="IPictureWarmer"/>: the APK's):
        /// each item whole and after a hit, lying too, the table, the acorn, a jar's pieces. A made picture missing on a device
        /// holds the frame until it is made, so the page calls this when a table comes on (it draws nothing on its own).
        /// </summary>
        public static void Warm(IPainter p, IReadOnlyList<VolumeItem> items)
        {
            if (!(p is IPictureWarmer warmer) || !warmer.WarmsPictures)
            {
                return;
            }

            warmer.Warm(() =>
            {
                VolumeRenderer r = NewRenderer();
                r.Caches = false;
                r.Begin();
                AddTable(r);
                VolumeItem? jar = null;
                for (int i = 0; i < items.Count; i++)
                {
                    VolumeItem item = items[i];
                    float x = 0.5f + (i % 6);
                    r.Add(new VolumeItem(item.Kind, x, 0.6f, -1f, item.Rotation, item.Span, design: item.Design));
                    r.Add(new VolumeItem(item.Kind, x, 0.6f, 1f, PhysicsRotation.Of(PhysicsPose.LyingZ), item.Span, 1, 1, 0f, 1f, item.Design));
                    jar = item.Kind == PhysicsItemKind.Jar ? item : jar;
                }

                AddAcorn(r, 3f, 2f, 0f, 0.4f, PhysicsRotation.Identity);
                var view = new VolumeViewport(0f, 0f, 100f);
                Paint(p, r.Build(), view);
                if (jar is { } broken)
                {
                    var shards = new VolumeShards(Look);
                    shards.Cut(broken, 1);
                    Paint(p, shards.At(0.1f), view);
                }
            });
        }

        /// <summary>The table and the items, built and painted in one go (no acorn); the draw list it painted.</summary>
        public static VolumeDrawList Stage(IPainter p, VolumeRenderer r, IReadOnlyList<VolumeItem> items, VolumeViewport view, bool table = true)
        {
            r.Begin();
            if (table)
            {
                AddTable(r);
            }

            for (int i = 0; i < items.Count; i++)
            {
                r.Add(items[i]);
            }

            VolumeDrawList list = r.Build();
            Paint(p, list, view);
            return list;
        }

        // The points in pixels: one buffer for a list and one for a list painted at its anchor (a break's pieces).
        [ThreadStatic]
        private static float[]? s_screen;

        [ThreadStatic]
        private static float[]? s_anchorScreen;

        [ThreadStatic]
        private static int s_depth;

        /// <summary>
        /// Paints a draw list, its view-plane cells mapped to pixels by <paramref name="view"/>, and marks the asset slots it drew:
        /// a mesh with its picture (<see cref="SlingshotPhysicsSkins.Texture"/>), and at an anchor whatever
        /// <paramref name="anchor"/> paints there (its tag; a break's pieces, which it may paint with this again). With
        /// <paramref name="table"/> the table's solids (<see cref="AddTablePicture"/>) are not painted: the owner's table
        /// picture's slices are drawn at their turns instead (the blob shadows on its top still are).
        /// </summary>
        public static void Paint(IPainter p, VolumeDrawList list, VolumeViewport view, Action<int>? anchor = null, TablePicture? table = null)
        {
            int floats = list.PointCount * 2;
            float[] screen;
            if (s_depth == 0)
            {
                screen = s_screen != null && s_screen.Length >= floats ? s_screen : (s_screen = new float[Math.Max(8192, floats * 2)]);
            }
            else
            {
                screen = s_anchorScreen != null && s_anchorScreen.Length >= floats ? s_anchorScreen : (s_anchorScreen = new float[Math.Max(2048, floats * 2)]);
            }

            float[] points = list.Points;
            for (int i = 0; i < floats; i += 2)
            {
                screen[i] = view.OriginX + (points[i] * view.Scale);
                screen[i + 1] = view.OriginY - (points[i + 1] * view.Scale);
            }

            int sliced = -1;
            for (int c = 0; c < list.Count; c++)
            {
                VolumeCommand command = list[c];
                // A free solid's commands carry its tag (an item's, its part): the picture's proxies are drawn as its slices.
                if (table is { } picture && command.Item < 0 && command.Role != VolumeRole.Shadow && command.Part >= PictureTop && command.Part <= PictureHidden)
                {
                    if (command.Node != sliced)
                    {
                        sliced = command.Node;
                        TableSlice(p, picture, command.Part, view);
                    }

                    continue;
                }

                float width = Math.Max(1f, command.Width * view.Scale);
                switch (command.Op)
                {
                    case VolumeOp.Fill:
                        p.FillPolygon(screen, command.First, command.Count, command.Color);
                        break;
                    case VolumeOp.Stroke:
                        p.StrokePolygon(screen, command.First, command.Count, width, command.Color, closed: true);
                        break;
                    case VolumeOp.Line:
                        p.StrokePolygon(screen, command.First, command.Count, width, command.Color, closed: false);
                        break;
                    case VolumeOp.Disc:
                        p.FillCircle(screen[command.First * 2], screen[(command.First * 2) + 1], command.Radius * view.Scale, command.Color);
                        break;
                    case VolumeOp.Ring:
                        p.StrokeCircle(screen[command.First * 2], screen[(command.First * 2) + 1], command.Radius * view.Scale, width, command.Color);
                        break;
                    case VolumeOp.Mesh:
                        c = Mesh(p, list, c, screen);
                        break;
                    case VolumeOp.Anchor:
                        if (anchor != null && s_depth == 0)
                        {
                            s_depth++;
                            try
                            {
                                anchor(command.Part);
                            }
                            finally
                            {
                                s_depth--;
                            }
                        }

                        break;
                }
            }

            for (int k = 0; k < KindCount; k++)
            {
                if ((list.Kinds & (1 << k)) != 0)
                {
                    p.Mark(Slot((PhysicsItemKind)k));
                }
            }

            if ((list.Tags & TableTags) != 0)
            {
                p.Mark("ui.minigame.table");
            }

            if ((list.Tags & ((1 << AcornNut) | (1 << AcornCap) | (1 << AcornStem))) != 0)
            {
                p.Mark("ui.minigame.sling");
            }
        }

        /// <summary>
        /// Whether meshes pass their vertices' alphas to the painter (a decoration's feathered border): on unless a host's device
        /// check shows its vertex colours do not modulate the picture, when the borders step by a pixel instead (the silhouettes
        /// stay smooth through the edge strokes and the hulls under the meshes).
        /// </summary>
        public static bool VertexAlpha { get; set; } = true;

        // Consecutive forms' triangles over one picture, their vertex numbers counted from the first one's.
        [ThreadStatic]
        private static ushort[]? s_joined;

        /// <summary>
        /// One indexed mesh through the painter with its picture: a made light, detail or shadow picture, a form's sheet, or the
        /// owner's. Forms that follow one another over the same sheet (a wall of bricks) go in one call. The last command drawn.
        /// </summary>
        private static int Mesh(IPainter p, VolumeDrawList list, int at, float[] screen)
        {
            VolumeCommand command = list[at];
            if (command.Texture < 0 || command.IndexCount < 3)
            {
                return at;
            }

            VolumeTexture texture = SlingshotPhysicsMatcaps.Get(command.Texture);
            MeshTexture picture;
            if (texture.Picture >= 0)
            {
                picture = SlingshotPhysicsSkins.Texture(p, texture.Picture);
                if (SlingshotPhysicsSkins.IsJar(texture.Picture))
                {
                    p.Mark(SlingshotPhysicsSkins.Slot);
                }
            }
            else
            {
                picture = MeshTexture.Made(texture.Key, texture.Width, texture.Height, texture.Render!, texture.Repeat);
                p.Mark(texture.Repeat || command.Role == VolumeRole.Form ? DetailSlot : command.Role == VolumeRole.Shadow || command.Role == VolumeRole.Contact ? ShadowSlot : MatcapSlot);
            }

            ushort[] indices = list.Indices;
            int vertices = command.Count, first = command.IndexFirst, count = command.IndexCount, last = at;
            if (command.Tinted)
            {
                for (int n = at + 1; n < list.Count; n++)
                {
                    VolumeCommand next = list[n];
                    if (next.Op == VolumeOp.Path)
                    {
                        continue;
                    }

                    int shift = next.First - command.First;
                    if (next.Op != VolumeOp.Mesh || !next.Tinted || next.Texture != command.Texture || !next.Color.Equals(command.Color) || shift + next.Count > ushort.MaxValue)
                    {
                        break;
                    }

                    ushort[] joined = s_joined != null && s_joined.Length >= count + next.IndexCount ? s_joined : new ushort[(count + next.IndexCount) * 2];
                    if (last == at || !ReferenceEquals(joined, s_joined))
                    {
                        Array.Copy(indices, first, joined, 0, count);
                    }

                    s_joined = joined;
                    for (int i = 0; i < next.IndexCount; i++)
                    {
                        joined[count + i] = (ushort)(list.Indices[next.IndexFirst + i] + shift);
                    }

                    indices = joined;
                    first = 0;
                    count += next.IndexCount;
                    vertices = shift + next.Count;
                    last = n;
                }
            }

            p.Triangles(picture, screen, list.Texels, indices, command.First, vertices, first, count, command.Color.A / 255f, command.VertexAlpha && VertexAlpha ? list.Alphas : null, command.Tinted ? list.Tints : null);
            return last;
        }

        /// <summary>
        /// Paints a renderer's list (<see cref="Paint"/>) from the painter's memory while nothing in it moves
        /// (<see cref="IRetainedDrawings"/>; <see cref="VolumeRenderer.Version"/>): a table at rest costs one call. A list with a
        /// place the page fills itself (a break's pieces) is painted every time.
        /// </summary>
        public static void PaintKept(IPainter p, VolumeRenderer renderer, VolumeViewport view, Action<int>? anchor = null, TablePicture? table = null)
        {
            VolumeDrawList list = renderer.List;
            bool still = p is IRetainedDrawings && !list.Anchored;
            if (!still)
            {
                Paint(p, list, view, anchor, table);
                return;
            }

            long version = HashCode.Combine(renderer.Version, view.OriginX, view.OriginY, view.Scale, table?.Name) & 0x7FFFFFFFL | ((long)renderer.Version << 32);
            ((IRetainedDrawings)p).Retained(renderer, version, () => Paint(p, list, view, anchor, table));
        }

        /// <summary>The asset slots of the volumes' made pictures: their light pictures, their detail pictures, their soft shadows.</summary>
        public const string MatcapSlot = "ui.minigame.matcap", DetailSlot = "ui.minigame.detail", ShadowSlot = "ui.minigame.shadow";

        /// <summary>How many kinds there are (the draw list's bits).</summary>
        private static readonly int KindCount = Enum.GetValues(typeof(PhysicsItemKind)).Length;

        /// <summary>The asset slot an item's volume stands in for (the 2D sheet's, <c>SlingshotPhysicsArt</c>).</summary>
        public static string Slot(PhysicsItemKind kind) => kind switch
        {
            PhysicsItemKind.Jar => "ui.minigame.glass",
            PhysicsItemKind.Bottle => "ui.minigame.bottle",
            PhysicsItemKind.Cup => "ui.minigame.cup",
            PhysicsItemKind.Plate => "ui.minigame.plate",
            PhysicsItemKind.Vase => "ui.minigame.vase",
            PhysicsItemKind.Apple => "ui.minigame.apple",
            PhysicsItemKind.Pot => "ui.minigame.clay",
            PhysicsItemKind.HoneyPot => "ui.minigame.honey_pot",
            PhysicsItemKind.Crate => "ui.minigame.crate",
            PhysicsItemKind.Plank => "ui.minigame.plank",
            PhysicsItemKind.Birdhouse => "ui.minigame.birdhouse",
            PhysicsItemKind.Keg => "ui.minigame.keg",
            PhysicsItemKind.Can => "ui.minigame.can",
            PhysicsItemKind.WateringCan => "ui.minigame.watering_can",
            PhysicsItemKind.Ball => "ui.minigame.ball",
            PhysicsItemKind.Yarn => "ui.minigame.yarn",
            PhysicsItemKind.Boot => "ui.minigame.boot",
            PhysicsItemKind.Slab => "ui.minigame.slab",
            PhysicsItemKind.Post => "ui.minigame.post",
            PhysicsItemKind.Stone => "ui.minigame.stone",
            PhysicsItemKind.Brick => "ui.minigame.brick",
            _ => "ui.minigame.boulder",
        };

        // ---- The palette (tokens and their mixes, as the 2D sheet's) ----
        private static readonly Rgba Porcelain = Rgba.White.Mix(C.CreamTop, 0.25f);
        internal static readonly Rgba Jam = C.LotusFill.Mix(C.BadgeHard, 0.3f);
        internal static readonly Rgba JamGlass = C.FxGlass.Mix(C.LotusTip, 0.35f);
        internal static readonly Rgba Gingham = C.BadgeHard.Mix(C.LotusFill, 0.35f);
        private static readonly Rgba DewGlass = C.FxGlass.Mix(C.StateLink2, 0.4f);
        private static readonly Rgba Dew = C.StateLink2.Mix(C.ButtonBlue, 0.4f);
        private static readonly Rgba VaseGlaze = C.LotusTip.Mix(Rgba.White, 0.25f);
        private static readonly Rgba Clay = C.ButtonOrange.Mix(C.BadgeHard, 0.45f).Mix(C.WoodMid, 0.2f);
        private static readonly Rgba Soil = C.WoodDark.Darken(0.35f);
        private static readonly Rgba Amber = C.ButtonOrange.Mix(C.WoodDarkTop, 0.35f);
        // The honey's drips: a deep translucent amber with their own highlight (never a pale yellow stick).
        private static readonly Rgba Honey = C.MedalGold.Mix(C.ButtonOrange, 0.3f);
        private static readonly Rgba Rope = C.WoodLight.Mix(C.ButtonOrange, 0.2f);
        private static readonly Rgba RoofWood = C.WoodDark.Mix(C.BadgeHard, 0.22f);
        private static readonly Rgba Stave = C.WoodEdge.Mix(C.WoodDarkTop, 0.55f);
        private static readonly Rgba Lid = C.WoodMid.Mix(C.WoodEdge, 0.3f);
        private static readonly Rgba CrateGap = C.WoodDark.Mix(C.WoodGrain, 0.25f);
        private static readonly Rgba Tin = C.MedalSilver;
        private static readonly Rgba CanBlue = C.ButtonBlue;
        private static readonly Rgba YarnPink = C.LotusFill.Lighten(0.12f);
        private static readonly Rgba BootYellow = C.MedalGold;
        private static readonly Rgba BoulderStone = C.TileStone.Mix(C.StoneMoss, 0.2f);
        private static readonly Rgba Moss = C.StoneMoss.Mix(C.FoliageDeep, 0.15f);
        private static readonly Rgba RiverStone = C.TileStone;
        private static readonly Rgba BrickRed = C.BadgeHard.Mix(C.WoodDark, 0.42f);
        private static readonly Rgba WoodFront = C.WoodEdge;
        private static readonly Rgba AcornBrown = C.ButtonOrange.Mix(C.WoodDarkTop, 0.45f);
        private static readonly Rgba Tea = C.WoodGrain.Mix(C.ButtonOrange, 0.25f);


        // ---- Unit shapes (x, y pairs) ----
        private static readonly float[] Circle = Round(16, 1f, 1f);
        private static readonly float[] Oval = Round(16, 1f, 0.62f);
        private static readonly float[] Flower = Petals(5, 40);
        private static readonly float[] LeafShape = Leaf(14);
        private static readonly float[] DropShape = Drop(20);
        private static readonly float[] Label = RoundRect(1.6f, 1f, 0.28f);
        private static readonly float[] Star = MakeStar(5, 1f, 0.48f);
        private static readonly float[] AcornNutShape = Round(16, 0.72f, 0.95f);
        private static readonly float[] AcornCapShape = Dome(10);
        private static readonly float[] Square = { -1f, -1f, 1f, -1f, 1f, 1f, -1f, 1f };

        private static float[] Dome(int count)
        {
            var points = new float[(count + 3) * 2];
            int at = 0;
            points[at++] = -1f;
            points[at++] = -0.12f;
            for (int i = count; i >= 0; i--)
            {
                double a = i * Math.PI / count;
                points[at++] = (float)Math.Cos(a);
                points[at++] = 0.62f * (float)Math.Sin(a);
            }

            points[at++] = 1f;
            points[at] = -0.12f;
            return points;
        }

        private static float[] Round(int count, float rx, float ry)
        {
            var points = new float[count * 2];
            for (int i = 0; i < count; i++)
            {
                double a = i * 2.0 * Math.PI / count;
                points[i * 2] = rx * (float)Math.Cos(a);
                points[(i * 2) + 1] = ry * (float)Math.Sin(a);
            }

            return points;
        }

        private static float[] Petals(int petals, int count)
        {
            var points = new float[count * 2];
            for (int i = 0; i < count; i++)
            {
                double a = (i * 2.0 * Math.PI / count) + (Math.PI / 2.0);
                float r = 0.5f + (0.5f * (float)Math.Abs(Math.Cos(petals * 0.5 * (a - (Math.PI / 2.0)))));
                points[i * 2] = r * (float)Math.Cos(a);
                points[(i * 2) + 1] = r * (float)Math.Sin(a);
            }

            return points;
        }

        private static float[] MakeStar(int tips, float outer, float inner)
        {
            var points = new float[tips * 2 * 2];
            for (int i = 0; i < tips * 2; i++)
            {
                double a = (Math.PI / 2.0) + (i * Math.PI / tips);
                float r = (i & 1) == 0 ? outer : inner;
                points[i * 2] = r * (float)Math.Cos(a);
                points[(i * 2) + 1] = r * (float)Math.Sin(a);
            }

            return points;
        }

        private static float[] Leaf(int count)
        {
            var points = new float[count * 2];
            int half = count / 2;
            for (int i = 0; i < count; i++)
            {
                bool upper = i < half;
                float t = upper ? i / (float)half : (i - half) / (float)half;
                float x = upper ? -1f + (2f * t) : 1f - (2f * t);
                float y = 0.42f * (float)Math.Sqrt(Math.Max(0f, 1f - (x * x))) * (upper ? 1f : -1f);
                points[i * 2] = x;
                points[(i * 2) + 1] = y;
            }

            return points;
        }

        private static float[] Drop(int count)
        {
            var points = new float[count * 2];
            for (int i = 0; i < count; i++)
            {
                double t = i * 2.0 * Math.PI / count;
                points[i * 2] = 0.8f * (float)(Math.Sin(t) * Math.Sin(t / 2.0));
                points[(i * 2) + 1] = -(float)Math.Cos(t);
            }

            return points;
        }

        private static float[] RoundRect(float width, float height, float radius)
        {
            var points = new float[16 * 2];
            float hw = (width / 2f) - radius, hh = (height / 2f) - radius;
            int at = 0;
            for (int corner = 0; corner < 4; corner++)
            {
                float cx = corner == 0 || corner == 3 ? hw : -hw, cy = corner < 2 ? hh : -hh;
                for (int i = 0; i < 4; i++)
                {
                    double a = (corner * Math.PI / 2.0) + (i * Math.PI / 6.0);
                    points[at++] = cx + (radius * (float)Math.Cos(a));
                    points[at++] = cy + (radius * (float)Math.Sin(a));
                }
            }

            return points;
        }

        private sealed class Recipes : IVolumeLook, IVolumePictures, IVolumeForms
        {
            private readonly float[] _path = new float[96];
            private readonly float[] _fringe = new float[256];
            private readonly float[] _quad = new float[8];

            // The soft shadows: a warm, saturated darkening (the owner's reference), at most 0.38 dark.
            public Rgba Shadow => C.MinigameShadow.WithAlpha(0.38f);

            /// <summary>Which kinds are whole forms, each artist's in a file of his own; a kind in neither is drawn from its solids below.</summary>
            public long FormKey(in VolumeItem item)
            {
                // The table's things (SlingshotFormsTable).

                // The yard's things and the acorn (SlingshotFormsYard).
                long yard = SlingshotFormsYard.Key(item);
                if (yard >= 0)
                {
                    return yard;
                }

                return -1;
            }

            public void Form(VolumeModelBuilder m, in VolumeItem item)
            {
                // The table's things (SlingshotFormsTable).

                // The yard's things and the acorn (SlingshotFormsYard).
                if (SlingshotFormsYard.Key(item) >= 0)
                {
                    SlingshotFormsYard.Form(m, item);
                }
            }

            public VolumePictures Pictures(in VolumeItem item, int part)
            {
                if (item.Kind != PhysicsItemKind.Jar)
                {
                    return default;
                }

                return SlingshotPhysicsSkins.JarPictures(item.Design, part);
            }

            public VolumeSkin Skin(in VolumeItem item, int part)
            {
                switch (item.Kind)
                {
                    case PhysicsItemKind.Jar:
                    {
                        return SlingshotPhysicsSkins.JarSkin(item.Design, part);
                    }

                    case PhysicsItemKind.Bottle:
                        return part == 0 ? VolumeSkin.Of(VolumeFamily.ClearGlass, DewGlass) : VolumeSkin.Of(VolumeFamily.ClearGlass, DewGlass, C.WoodMid, round: 0.1f);
                    case PhysicsItemKind.Cup:
                        return VolumeSkin.Of(VolumeFamily.Porcelain, Porcelain, Porcelain, Porcelain, round: part == 0 ? 0.1f : 0.4f);
                    case PhysicsItemKind.Plate:
                        return VolumeSkin.Of(VolumeFamily.Porcelain, Porcelain, round: 0.45f);
                    case PhysicsItemKind.Vase:
                        return VolumeSkin.Of(VolumeFamily.Porcelain, VaseGlaze, round: 0.12f);
                    case PhysicsItemKind.Apple:
                        return VolumeSkin.Of(VolumeFamily.Fruit, C.BadgeHard, detail: "fruit");
                    case PhysicsItemKind.Pot:
                        return VolumeSkin.Of(VolumeFamily.Clay, Clay, Clay, Clay, detail: "pores", round: 0.1f);
                    case PhysicsItemKind.HoneyPot:
                        // Satin glazed clay (it cracks at two hits, never the glossy things that pop): a soft sheen, its pores.
                        return VolumeSkin.Of(VolumeFamily.Glaze, Amber, detail: "pores");
                    case PhysicsItemKind.Crate:
                        // Its frame's light wood all round (so its edge is the wood's own), its open top's dark inside.
                        return VolumeSkin.Of(VolumeFamily.Wood, C.WoodEdge, C.WoodDark.Darken(0.2f), C.WoodEdge, round: 0.06f);
                    case PhysicsItemKind.Plank:
                        return VolumeSkin.Of(VolumeFamily.Wood, C.WoodEdge, C.WoodLight, C.WoodEdge, "grain", 0.25f);
                    case PhysicsItemKind.Birdhouse:
                        // The roof's gables are boards with their grain (engraved below), its slopes the painted shingles.
                        return part == 0 ? VolumeSkin.Of(VolumeFamily.Wood, C.WoodMid, C.WoodMid, C.WoodEdge, "grain", 0.08f) : VolumeSkin.Of(VolumeFamily.Wood, C.WoodMid.Darken(0.06f), RoofWood, C.WoodDark, "grain", topFamily: VolumeFamily.Satin);
                    case PhysicsItemKind.Keg:
                        return VolumeSkin.Of(VolumeFamily.Wood, Stave, Lid, Lid, "grain", 0.1f);
                    case PhysicsItemKind.Can:
                        return VolumeSkin.Of(VolumeFamily.Metal, Tin, Tin.Lighten(0.1f), Tin, round: 0.1f);
                    case PhysicsItemKind.WateringCan:
                        return VolumeSkin.Of(VolumeFamily.Lacquer, CanBlue, CanBlue.Lighten(0.12f), CanBlue, round: part == 1 ? 0.4f : 0.12f);
                    case PhysicsItemKind.Ball:
                        return VolumeSkin.Of(VolumeFamily.Satin, C.ButtonBlue);
                    case PhysicsItemKind.Yarn:
                        return VolumeSkin.Of(VolumeFamily.Wool, YarnPink, detail: "strands");
                    case PhysicsItemKind.Boot:
                        return part == 0 ? VolumeSkin.Of(VolumeFamily.Satin, BootYellow, Soil, C.WoodDark, round: 0.16f) : VolumeSkin.Of(VolumeFamily.Satin, BootYellow, BootYellow, C.WoodDark, round: 0.3f);
                    case PhysicsItemKind.Boulder:
                        return VolumeSkin.Of(VolumeFamily.Grey, BoulderStone, detail: "flecks", upper: Moss, upperFrom: 0.5f, topFamily: VolumeFamily.Moss, topDetail: "moss");
                    case PhysicsItemKind.Stone:
                        // A big stone wears a little moss cap over its top (in its own frame).
                        return item.Span >= PhysicsVolumes.BigStone - 0.01f
                            ? VolumeSkin.Of(VolumeFamily.Grey, RiverStone, detail: "flecks", upper: Moss, upperFrom: 0.86f, topFamily: VolumeFamily.Moss, topDetail: "moss")
                            : VolumeSkin.Of(VolumeFamily.Grey, RiverStone, detail: "flecks");
                    case PhysicsItemKind.Brick:
                        return VolumeSkin.Of(VolumeFamily.Clay, BrickRed, BrickRed.Lighten(0.06f), BrickRed.Darken(0.1f), "pores", 0.14f);
                    default:
                        return VolumeSkin.Of(VolumeFamily.Stone, C.StoneFace, Moss, C.StoneLip, "pits", 0.2f, topFamily: VolumeFamily.Moss, topDetail: "moss");
                }
            }

            public void Decorate(VolumeBrush b, in VolumeItem item, int part, VolumeLayer layer)
            {
                bool cracked = item.Damage > 0;
                switch (item.Kind)
                {
                    case PhysicsItemKind.Jar:
                        if (layer == VolumeLayer.Surface)
                        {
                            if (part == 0)
                            {
                                JarBody(b, item.Design);
                            }
                            else
                            {
                                JarLid(b, item.Design);
                            }
                        }

                        break;
                    case PhysicsItemKind.Bottle:
                        if (layer == VolumeLayer.Surface)
                        {
                            Bottle(b, part);
                        }

                        break;
                    case PhysicsItemKind.Cup:
                        Cup(b, part, layer);
                        break;
                    case PhysicsItemKind.Plate:
                        if (layer == VolumeLayer.Surface)
                        {
                            Plate(b);
                        }

                        break;
                    case PhysicsItemKind.Vase:
                        Vase(b, part, layer);
                        break;
                    case PhysicsItemKind.Apple:
                        Apple(b, layer);
                        break;
                    case PhysicsItemKind.Pot:
                        Pot(b, part, layer, cracked);
                        break;
                    case PhysicsItemKind.HoneyPot:
                        HoneyPot(b, part, layer, cracked);
                        break;
                    case PhysicsItemKind.Crate:
                        if (layer == VolumeLayer.Surface)
                        {
                            Crate(b, cracked);
                        }

                        break;
                    case PhysicsItemKind.Plank:
                        if (layer == VolumeLayer.Surface)
                        {
                            Plank(b, cracked);
                        }

                        break;
                    case PhysicsItemKind.Birdhouse:
                        Birdhouse(b, part, layer, cracked);
                        break;
                    case PhysicsItemKind.Keg:
                        if (layer == VolumeLayer.Surface)
                        {
                            Keg(b, cracked);
                        }

                        break;
                    case PhysicsItemKind.Can:
                        if (layer == VolumeLayer.Surface)
                        {
                            Can(b, item.Struck);
                        }

                        break;
                    case PhysicsItemKind.WateringCan:
                        WateringCan(b, part, layer, item.Struck);
                        break;
                    case PhysicsItemKind.Ball:
                        if (layer == VolumeLayer.Surface)
                        {
                            Ball(b, item.Struck);
                        }

                        break;
                    case PhysicsItemKind.Yarn:
                        Yarn(b, layer);
                        break;
                    case PhysicsItemKind.Boot:
                        if (layer == VolumeLayer.Surface)
                        {
                            Boot(b, part, item.Struck);
                        }

                        break;
                    case PhysicsItemKind.Slab:
                    case PhysicsItemKind.Post:
                        if (layer == VolumeLayer.Surface)
                        {
                            Masonry(b, item.Kind == PhysicsItemKind.Post);
                        }

                        break;
                    case PhysicsItemKind.Brick:
                        if (layer == VolumeLayer.Surface && cracked)
                        {
                            BrickCrack(b);
                        }

                        break;
                }
            }

            public void DecorateSolid(VolumeBrush b, int tag, VolumeLayer layer)
            {
                if (layer != VolumeLayer.Surface)
                {
                    return;
                }

                if (tag == TableTop)
                {
                    TableBoards(b);
                }
            }

            // ---- Glass, porcelain, fruit ----

            private void JarBody(VolumeBrush b, int design)
            {
                float h = b.Height / 2f, r = b.Radius(0f);
                Rgba jam = SlingshotPhysicsSkins.Jam(design), glass = SlingshotPhysicsSkins.Glass(design);

                // The jam's top under the lid a little lighter through the glass, its meniscus a soft raised line.
                b.Band(h - (b.Height * 0.12f), h + 0.01f, SlingshotPhysicsMatcaps.Tone(jam, 1.08f, -0.12f), VolumeFamily.Glass);
                b.Band(h - (b.Height * 0.135f), h - (b.Height * 0.11f), SlingshotPhysicsMatcaps.Tone(jam, 1.15f, -0.12f), VolumeFamily.Glass, 0.01f);
                if (b.Pictures.Side < 0)
                {
                    float y = -h + (b.Height * 0.44f);
                    b.Sticker(VolumeBrush.Front, y, Label, Label.Length / 2, r * 0.5f, 0f, C.CreamTop, VolumeFamily.Matte, 0.025f);
                    b.Sticker(VolumeBrush.Front, y, Flower, Flower.Length / 2, r * 0.22f, 0f, C.LotusFill, VolumeFamily.Matte, 0.02f);
                    b.Sticker(VolumeBrush.Front, y, Circle, Circle.Length / 2, r * 0.07f, 0f, C.GardenFlowerCenter, VolumeFamily.Matte, 0.02f);
                }
            }

            private void JarLid(VolumeBrush b, int design)
            {
                float h = b.Height / 2f, r = b.Radius(0f);
                Rgba rim = SlingshotPhysicsSkins.Rim(design);

                // The lid's skirt: a bead round its foot.
                b.Band(-h, -h + (b.Height * 0.28f), SlingshotPhysicsMatcaps.Tone(rim, 0.95f), VolumeFamily.Satin, 0.02f);
                if (SlingshotPhysicsSkins.Owners(design))
                {
                    return;
                }

                Rgba check = Rgba.White.WithAlpha(0.5f);
                const int stripes = 10;
                float step = 2f * (float)Math.PI / stripes;
                for (int k = 0; k < stripes; k++)
                {
                    b.Band(-h, h, k * step, (k + 0.45f) * step, check, VolumeFamily.Satin);
                }
            }

            private void Bottle(VolumeBrush b, int part)
            {
                float h = b.Height / 2f, r = b.Radius(0f);
                if (part == 0)
                {
                    b.Band(-h - 0.01f, -h + (b.Height * 0.38f), Dew, VolumeFamily.Glass);
                    b.Band(-h + (b.Height * 0.36f), -h + (b.Height * 0.4f), SlingshotPhysicsMatcaps.Tone(Dew, 1.25f, -0.25f), VolumeFamily.ClearGlass, 0.012f);
                    float y = h - (b.Height * 0.38f);
                    b.Sticker(VolumeBrush.Front, y, Label, Label.Length / 2, r * 0.62f, 0f, C.CreamTop, VolumeFamily.Matte, 0.02f);
                    b.Sticker(VolumeBrush.Front, y, DropShape, DropShape.Length / 2, r * 0.26f, 0f, C.ButtonBlue, VolumeFamily.Lacquer, 0.03f);
                    return;
                }

                b.Band(h - (b.Height * 0.3f), h + 0.01f, C.WoodMid, VolumeFamily.Wood, 0.015f);
                b.Band(h - (b.Height * 0.4f), h - (b.Height * 0.3f), SlingshotPhysicsMatcaps.Tone(DewGlass, 1.1f, -0.1f), VolumeFamily.ClearGlass, 0.012f);
                b.CapRing(true, r * 0.55f, 0.016f, SlingshotPhysicsMatcaps.Tone(C.WoodMid, 0.8f, 0.1f), VolumeFamily.Wood);
            }

            private void Cup(VolumeBrush b, int part, VolumeLayer layer)
            {
                float h = b.Height / 2f, r = b.Radius(h);
                if (part != 0 || layer != VolumeLayer.Surface)
                {
                    return;
                }

                b.CapDisc(true, 0f, 0f, r * 0.86f, SlingshotPhysicsMatcaps.Tone(Tea, 0.8f, 0.12f), VolumeFamily.Glaze);
                b.CapRing(true, r * 0.86f, 0.022f, SlingshotPhysicsMatcaps.Tone(Porcelain, 0.82f, 0.04f), VolumeFamily.Porcelain, -1f);
                b.Band(h - (b.Height * 0.16f), h - (b.Height * 0.04f), C.LotusFill, VolumeFamily.Porcelain);
                b.Sticker(VolumeBrush.Front, -h * 0.15f, Flower, Flower.Length / 2, 0.09f, 0f, C.LotusFill, VolumeFamily.Porcelain);
                b.Sticker(VolumeBrush.Front, -h * 0.15f, Circle, Circle.Length / 2, 0.028f, 0f, C.GardenFlowerCenter, VolumeFamily.Porcelain);
            }

            private void Plate(VolumeBrush b)
            {
                float r = b.Radius(0f);
                b.CapDisc(true, 0f, 0f, r * 0.9f, C.GardenLeaf3, VolumeFamily.Porcelain);
                b.CapDisc(true, 0f, 0f, r * 0.74f, Porcelain, VolumeFamily.Porcelain);
                b.CapRing(true, r * 0.52f, 0.03f, SlingshotPhysicsMatcaps.Tone(Porcelain, 0.86f), VolumeFamily.Porcelain, -1f);
                for (int i = 0; i < 10; i++)
                {
                    float a = i * 2f * (float)Math.PI / 10f;
                    b.Cap(true, LeafShape, LeafShape.Length / 2, r * 0.82f * (float)Math.Cos(a), r * 0.82f * (float)Math.Sin(a), r * 0.1f, a + ((float)Math.PI / 2f), (i & 1) == 0 ? C.GardenLeaf1 : C.GardenLeaf2, VolumeFamily.Porcelain);
                }
            }

            private void Vase(VolumeBrush b, int part, VolumeLayer layer)
            {
                float h = b.Height / 2f, r = b.Radius(h);
                bool mouthSeen = b.Visible(3);
                if (part == 1 && b.Upright > -0.9f && layer != VolumeLayer.Surface && (layer == VolumeLayer.Front) == mouthSeen)
                {
                    Daisy(b, 0f, h, 0f, 0.07f, h + 0.3f, 0.09f);
                }

                if (layer != VolumeLayer.Surface)
                {
                    return;
                }

                if (part == 0)
                {
                    b.Band(-h + (b.Height * 0.06f), -h + (b.Height * 0.12f), C.LotusFill, VolumeFamily.Porcelain);
                    b.Band(h - (b.Height * 0.1f), h, C.LotusFill, VolumeFamily.Porcelain);
                    b.Sticker(VolumeBrush.Front, 0f, Flower, Flower.Length / 2, 0.1f, 0f, Rgba.White, VolumeFamily.Porcelain);
                    b.Sticker(VolumeBrush.Front, 0f, Circle, Circle.Length / 2, 0.03f, 0f, C.GardenFlowerCenter, VolumeFamily.Porcelain);
                    return;
                }

                b.Band(h - (b.Height * 0.3f), h + 0.01f, C.LotusLine, VolumeFamily.Porcelain);
                b.CapDisc(true, 0f, 0f, r * 0.62f, SlingshotPhysicsMatcaps.Tone(C.LotusLine, 0.45f, 0.1f), VolumeFamily.Matte);
            }

            private void Daisy(VolumeBrush b, float x, float y, float z, float lean, float top, float size)
            {
                b.Line(x, y, z, x + lean, top, z, 0.035f, C.GardenLeaf1, VolumeFamily.Moss);
                b.Billboard(x + (lean * 0.45f) + 0.05f, y + ((top - y) * 0.45f), z, LeafShape, LeafShape.Length / 2, 0.075f, 0.5f, C.GardenLeaf2, fold: true);
                b.Billboard(x + lean, top, z, Flower, Flower.Length / 2, size, 0f, Rgba.White, mat: VolumeFamily.Matte);
                b.Billboard(x + lean, top, z, Circle, Circle.Length / 2, size * 0.32f, 0f, C.GardenFlowerCenter, mat: VolumeFamily.Satin);
            }

            private void Apple(VolumeBrush b, VolumeLayer layer)
            {
                float r = b.Height / 2f;
                bool topSeen = b.Facing(0f, 1f, 0f) || b.Upright > 0.3f;
                if (layer != VolumeLayer.Surface && (layer == VolumeLayer.Front) == topSeen)
                {
                    b.Line(0f, r * 0.9f, 0f, r * 0.12f, r + 0.13f, 0f, 0.038f, C.WoodDark, VolumeFamily.Wood);
                    b.Billboard(r * 0.32f, r + 0.07f, 0f, LeafShape, LeafShape.Length / 2, 0.11f, 0.35f, C.GardenLeaf1, fold: true);
                }
            }

            // ---- Clay and wood ----

            private void Pot(VolumeBrush b, int part, VolumeLayer layer, bool cracked)
            {
                float h = b.Height / 2f, r = b.Radius(h);
                if (part == 1 && b.Upright > -0.9f && layer != VolumeLayer.Surface && (layer == VolumeLayer.Front) == b.Visible(3))
                {
                    Sprout(b, 0f, h, 0f, h + 0.24f);
                }

                if (layer != VolumeLayer.Surface)
                {
                    return;
                }

                if (part == 0)
                {
                    if (cracked)
                    {
                        SideCrack(b, h, -h * 0.55f, Clay);
                    }

                    return;
                }

                b.CapDisc(true, 0f, 0f, r * 0.84f, Soil, VolumeFamily.Matte, 0.04f, -0.7f);
                b.CapDisc(true, r * 0.25f, r * 0.2f, r * 0.08f, SlingshotPhysicsMatcaps.Tone(Soil, 1.4f), VolumeFamily.Matte, 0.08f);
            }

            private void Sprout(VolumeBrush b, float x, float y, float z, float top)
            {
                b.Line(x, y, z, x, top, z, 0.034f, C.GardenLeaf2, VolumeFamily.Moss);
                b.Billboard(x - 0.085f, top + 0.035f, z, LeafShape, LeafShape.Length / 2, 0.1f, -0.45f, C.GardenLeaf1, fold: true);
                b.Billboard(x + 0.085f, top + 0.065f, z, LeafShape, LeafShape.Length / 2, 0.1f, 0.45f, C.GardenLeaf2, fold: true);
            }

            /// <summary>
            /// A crack down a round part's front from <paramref name="y0"/> to <paramref name="y1"/>: a random walk seeded by the
            /// piece (<see cref="VolumeBrush.CrackWalk"/>; along the staves on wood, <paramref name="turns"/> small), its width
            /// tapering from 0.03 to 0.008 cells, engraved in the surface's own hue: a lit lip on its lower right, a dark core.
            /// </summary>
            private void SideCrack(VolumeBrush b, float y0, float y1, Rgba surface, float turns = 1f)
            {
                float r = Math.Max(0.05f, b.Radius((y0 + y1) / 2f)), a = VolumeBrush.Front - 0.1f + (0.12f * ((b.Seed * 7 % 5) - 2) / 2f);
                int n = VolumeBrush.CrackWalk(a * r, y0, (a + (0.15f * turns)) * r, y1, b.Seed * 31 + 5, _crackPath, 6, turns);
                int m = VolumeBrush.CrackWalk(_crackPath[(n / 2) * 2], _crackPath[((n / 2) * 2) + 1], _crackPath[(n / 2) * 2] + (0.14f * (b.Seed % 2 == 0 ? 1f : -1f)), _crackPath[((n / 2) * 2) + 1] + ((y1 - y0) * 0.25f), b.Seed * 31 + 9, _branchPath, 3, turns);
                Rgba lip = SlingshotPhysicsMatcaps.Tone(surface, 1.15f, -0.04f).WithAlpha(0.75f), core = SlingshotPhysicsMatcaps.Tone(surface, 0.6f, 0.08f);
                for (int pass = 0; pass < 2; pass++)
                {
                    for (int k = 0; k < 2; k++)
                    {
                        float[] path = k == 0 ? _crackPath : _branchPath;
                        int count = k == 0 ? n : m;
                        for (int i = 0; i + 1 < count; i++)
                        {
                            float w = k == 0 ? 0.03f - (0.022f * i / (count - 1)) : 0.012f - (0.004f * i / count);
                            float o = pass == 0 ? w * 0.6f : 0f;
                            b.SideLine((path[i * 2] + o) / r, path[(i * 2) + 1] - o, (path[(i + 1) * 2] + o) / r, path[((i + 1) * 2) + 1] - o, pass == 0 ? w * 0.45f : w, pass == 0 ? lip : core, bead: pass == 0);
                        }
                    }
                }
            }

            private readonly float[] _crackPath = new float[32], _branchPath = new float[32];

            private void HoneyPot(VolumeBrush b, int part, VolumeLayer layer, bool cracked)
            {
                float h = b.Height / 2f, r = b.Radius(0f);
                if (layer != VolumeLayer.Surface)
                {
                    return;
                }

                if (part == 0)
                {
                    // Honey run down from under the lid, a rope round the belly.
                    b.Band(h * 0.45f, h + 0.01f, Honey, VolumeFamily.Honey, 0.02f);
                    for (int i = 0; i < 5; i++)
                    {
                        float a = VolumeBrush.Front + ((i - 2) * 0.42f), low = h * (0.1f - (0.22f * ((i * 7) % 3)));
                        b.SideLine(a, h * 0.5f, a, low, 0.08f, Honey, VolumeFamily.Honey);
                        b.Sticker(a, low, Circle, Circle.Length / 2, 0.05f, 0f, Honey, VolumeFamily.Honey);
                    }

                    b.Band((-h * 0.45f) - 0.03f, (-h * 0.45f) + 0.03f, Rope, VolumeFamily.Wool, 0.02f);
                    if (cracked)
                    {
                        SideCrack(b, h * 0.4f, -h * 0.8f, Amber);
                    }

                    return;
                }

                b.Band(-h, -h * 0.1f, SlingshotPhysicsMatcaps.Tone(Amber, 0.86f, 0.06f), VolumeFamily.Glaze);
                b.CapRing(true, r * 0.8f, 0.02f, SlingshotPhysicsMatcaps.Tone(Amber, 0.8f, 0.08f), VolumeFamily.Glaze);
                b.CapDisc(true, 0f, 0f, r * 0.3f, SlingshotPhysicsMatcaps.Tone(Amber, 1.08f), VolumeFamily.Glaze, 0.04f, 0.6f);
            }

            private void Crate(VolumeBrush b, bool cracked)
            {
                Rgba slat = C.WoodMid, post = C.WoodEdge;
                b.Detail = "grain";
                for (int f = 0; f < 6; f++)
                {
                    if (!b.Visible(f))
                    {
                        continue;
                    }

                    (float hu, float hv) = b.FaceSize(f);
                    if (f == 2)
                    {
                        float board = ((2f * hv) - 0.12f) / 3f;
                        for (int i = 0; i < 3; i++)
                        {
                            float v0 = -hv + 0.03f + (i * (board + 0.03f));
                            b.FaceRect(2, -hu + 0.03f, v0, hu - 0.03f, v0 + board, slat.Darken(0.06f), VolumeFamily.Wood, 0.02f);
                        }

                        continue;
                    }

                    if (f == 3)
                    {
                        // The open top: its rim, then apples heaped in it (round fruit facing the viewer, lit at their upper
                        // left, the back ones first), their lower halves behind the front rail drawn with the sides.
                        float rim = 0.09f;
                        b.Detail = "grain";
                        b.FaceRect(3, -hu, -hv, hu, -hv + rim, slat, VolumeFamily.Wood, 0.02f);
                        b.FaceRect(3, -hu, hv - rim, hu, hv, slat, VolumeFamily.Wood, 0.02f);
                        b.FaceRect(3, -hu, -hv, -hu + rim, hv, slat, VolumeFamily.Wood, 0.02f);
                        b.FaceRect(3, hu - rim, -hv, hu, hv, slat, VolumeFamily.Wood, 0.02f);
                        b.Detail = null;
                        float y = (b.Height / 2f) - 0.02f, ar = Math.Min(0.14f, Math.Min(hu, hv) * 0.42f);
                        b.Billboard(-hu * 0.4f, y, hv * 0.3f, Circle, Circle.Length / 2, ar, 0f, C.BadgeHard.Darken(0.12f), false, VolumeFamily.Fruit, dome: 2.5f);
                        b.Billboard(hu * 0.38f, y, hv * 0.35f, Circle, Circle.Length / 2, ar * 0.95f, 0f, C.BadgeHard.Darken(0.06f), false, VolumeFamily.Fruit, dome: 2.5f);
                        b.Billboard(hu * 0.02f, y - 0.01f, -hv * 0.3f, Circle, Circle.Length / 2, ar, 0f, C.BadgeHard, false, VolumeFamily.Fruit, dome: 2.5f);
                        continue;
                    }

                    float postW = 0.12f, gap = 0.06f, slatH = ((2f * hv) - (4f * gap)) / 3f;

                    // The dark inside showing between the slats (they lie over it; the frame's rails above and below).
                    b.Detail = null;
                    b.FaceRect(f, -hu + postW - 0.01f, -hv + gap + slatH - 0.01f, hu - postW + 0.01f, hv - gap - slatH + 0.01f, CrateGap, VolumeFamily.Wood, -0.01f);
                    b.Detail = "grain";
                    for (int i = 0; i < 3; i++)
                    {
                        float v0 = -hv + gap + (i * (slatH + gap)), v1 = v0 + slatH;
                        if (cracked && f == 4 && i == 1)
                        {
                            b.FaceDisc(4, -hu * 0.25f, (v0 + v1) / 2f, slatH * 0.45f, C.BadgeHard.Darken(0.15f), VolumeFamily.Fruit, 1f);
                            b.FaceDisc(4, hu * 0.22f, (v0 + v1) / 2f, slatH * 0.42f, C.BadgeHard, VolumeFamily.Fruit, 1f);
                            b.FaceRect(4, -hu + postW, v0 + (slatH * 0.2f), -hu + postW + 0.1f, v1 - (slatH * 0.1f), slat.Darken(0.08f), VolumeFamily.Wood, 0.015f);
                            b.FaceRect(4, hu - postW - 0.08f, v0, hu - postW, v1 - (slatH * 0.3f), slat.Darken(0.08f), VolumeFamily.Wood, 0.015f);
                            continue;
                        }

                        b.FaceRect(f, -hu + postW, v0, hu - postW, v1, SlingshotPhysicsMatcaps.Tone(slat, 1f + (0.04f * (((i + b.Seed + f) % 3) - 1))), VolumeFamily.Wood, 0.022f);
                    }

                    b.Detail = null;
                    b.FaceRect(f, -hu, -hv, -hu + postW, hv, post, VolumeFamily.Wood, 0.022f);
                    b.FaceRect(f, hu - postW, -hv, hu, hv, post, VolumeFamily.Wood, 0.022f);
                    if (f == 4 || f == 5 || f == 0 || f == 1)
                    {
                        // The top rail (it hides the apples' lower halves in the opening behind it).
                        b.FaceRect(f, -hu + postW - 0.005f, hv - gap, hu - postW + 0.005f, hv + 0.01f, post, VolumeFamily.Wood, 0.012f);
                    }

                    b.Detail = "grain";
                }

                b.Detail = null;
            }

            private static void Plank(VolumeBrush b, bool cracked)
            {
                (float hu, float hv) = b.FaceSize(3);
                for (int face = 2; face <= 3; face++)
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        b.FaceDisc(face, s * (hu - 0.14f), 0f, 0.03f, C.MedalSilver, VolumeFamily.Metal, 1f);
                    }
                }

                if (cracked)
                {
                    // Along the grain (the board's length), from its end in.
                    float x = hu * 0.08f;
                    b.FaceCrack(3, -hu * 0.95f, -hv * 0.2f, x, hv * 0.15f, 0.026f, C.WoodLight, b.Seed * 13 + 1);
                    (float fu, float fv) = b.FaceSize(4);
                    b.FaceCrack(4, -fu * 0.9f, fv * 0.1f, x * 0.6f, -fv * 0.2f, 0.022f, C.WoodEdge, b.Seed * 13 + 2);
                }
            }

            private void Birdhouse(VolumeBrush b, int part, VolumeLayer layer, bool cracked)
            {
                if (part == 1)
                {
                    if (layer != VolumeLayer.Surface)
                    {
                        return;
                    }

                    // The roof's shingle steps: grooves along each slope.
                    for (int side = 0; side < 2; side++)
                    {
                        int face = 2 + side;
                        if (!b.Visible(face))
                        {
                            continue;
                        }

                        (float hu, float hv) = (b.Depth / 2f, 0f);
                        float slope = (float)Math.Sqrt((b.Width * b.Width / 4f) + (b.Height * b.Height)) / 2f;
                        for (int k = -1; k <= 1; k++)
                        {
                            b.FaceGroove(face, -hu * 0.95f, k * slope * 0.5f, hu * 0.95f, k * slope * 0.5f, 0.022f, RoofWood, VolumeFamily.Satin, 0.72f);
                        }

                        if (cracked && side == 1)
                        {
                            b.FaceCrack(face, -hu * 0.4f, -slope * 0.7f, hu * 0.15f, slope * 0.5f, 0.024f, RoofWood, b.Seed * 19 + 3, VolumeFamily.Satin);
                        }
                    }

                    // The gables' boards: engraved joints across the triangle (its base 2/3 of the half height below its middle).
                    for (int gable = 0; gable < 2; gable++)
                    {
                        if (!b.Visible(gable))
                        {
                            continue;
                        }

                        float hy = b.Height / 2f, hx = b.Width / 2f, baseV = -2f * hy / 3f, apexV = 4f * hy / 3f;
                        for (int k = 1; k <= 2; k++)
                        {
                            float v = baseV + ((apexV - baseV) * k / 3.2f), half = hx * (apexV - v) / (apexV - baseV) * 0.92f;
                            b.FaceGroove(gable, -half, v, half, v, 0.018f, C.WoodMid.Darken(0.06f), VolumeFamily.Wood);
                        }
                    }

                    return;
                }

                (float fu4, float fv4) = b.FaceSize(4);
                float hole = Math.Min(fu4, fv4) * 0.36f, holeV = fv4 * 0.18f;
                if (layer != VolumeLayer.Surface && (layer == VolumeLayer.Front) == b.Visible(4))
                {
                    float hz = b.Depth / 2f, y = holeV - hole - 0.07f;
                    b.Line(0f, y, -hz, 0f, y, -hz - 0.12f, 0.05f, C.WoodMid, VolumeFamily.Wood);
                }

                if (layer != VolumeLayer.Surface)
                {
                    return;
                }

                for (int f = 0; f < 6; f++)
                {
                    if (f == 2 || f == 3 || !b.Visible(f))
                    {
                        continue;
                    }

                    (float fu, float fv) = b.FaceSize(f);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        b.FaceGroove(f, k * fu * 0.34f, -fv, k * fu * 0.34f, fv, 0.02f, C.WoodMid, VolumeFamily.Wood);
                    }

                    // The shade under the roof's overhang.
                    b.FaceRect(f, -fu - 0.01f, fv - 0.06f, fu + 0.01f, fv + 0.01f, SlingshotPhysicsMatcaps.Tone(C.WoodMid, 0.72f, 0.08f).WithAlpha(0.5f), VolumeFamily.Wood);
                }

                b.FaceDisc(4, 0f, holeV, hole + 0.03f, C.WoodMid, VolumeFamily.Wood, 0.6f);
                b.FaceDisc(4, 0f, holeV, hole, SlingshotPhysicsMatcaps.Tone(C.WoodDark, 0.4f, 0.1f), VolumeFamily.Matte, -0.9f);
                if (!cracked)
                {
                    b.FaceDisc(4, 0f, holeV - (hole * 0.2f), hole * 0.72f, C.ButtonBlue, VolumeFamily.Satin, 1f);
                    b.FaceDisc(4, -hole * 0.25f, holeV, hole * 0.16f, Rgba.White, VolumeFamily.Glaze, 0.8f);
                    b.FaceDisc(4, -hole * 0.22f, holeV, hole * 0.08f, C.InkBrown, VolumeFamily.Glaze, 0.8f);
                    b.Face(4, Square, 4, hole * 0.15f, holeV - (hole * 0.15f), hole * 0.11f, 0.785f, C.ButtonOrange, VolumeFamily.Satin);
                }
            }

            private void Keg(VolumeBrush b, bool cracked)
            {
                float h = b.Height / 2f, r = b.Radius(0f);
                // The staves' joints engraved: a lit lip just right of each (away from the light), then its core.
                Rgba lip = SlingshotPhysicsMatcaps.Tone(Stave, 1.15f, -0.04f).WithAlpha(0.7f), joint = SlingshotPhysicsMatcaps.Tone(Stave, 0.82f, 0.08f);
                for (int pass = 0; pass < 2; pass++)
                {
                    for (int k = 0; k < 12; k++)
                    {
                        float a = ((k + 0.5f) * 2f * (float)Math.PI / 12f) + (pass == 0 ? 0.012f / Math.Max(0.05f, r) : 0f);
                        b.SideLine(a, -h, a, h, pass == 0 ? 0.008f : 0.016f, pass == 0 ? lip : joint, bead: pass == 0);
                    }
                }

                for (int hoop = 0; hoop < 2; hoop++)
                {
                    float y = hoop == 0 ? -h * 0.62f : h * 0.62f;
                    if (cracked && hoop == 1)
                    {
                        continue;
                    }

                    // A thin shade under the rope, the rope, and its twist (short diagonal strands, light and dark).
                    b.Band(y - 0.075f, y - 0.055f, SlingshotPhysicsMatcaps.Tone(Stave, 0.7f, 0.08f).WithAlpha(0.55f), VolumeFamily.Wood);
                    b.Band(y - 0.06f, y + 0.06f, Rope, VolumeFamily.Wool, 0.035f);
                    for (int k = 0; k < 18; k++)
                    {
                        float a = k * 2f * (float)Math.PI / 18f;
                        b.SideLine(a, y - 0.045f, a + (0.11f / Math.Max(0.05f, r)), y + 0.045f, 0.012f, SlingshotPhysicsMatcaps.Tone(Rope, 0.78f, 0.06f).WithAlpha(0.8f), VolumeFamily.Wool);
                    }
                }

                for (int c = 0; c < 2; c++)
                {
                    bool top = c == 1;
                    // The bulged keg's ends are 0.86 of its radius: the lid's ring and boards inside their rounded edge.
                    b.CapRing(top, r * 0.72f, 0.03f, SlingshotPhysicsMatcaps.Tone(Lid, 0.78f, 0.08f), VolumeFamily.Wood, -1f);
                    for (int i = -1; i <= 1; i += 2)
                    {
                        float x = i * r * 0.26f, reach = (float)Math.Sqrt((r * r * 0.72f * 0.72f) - (x * x)) * 0.96f;
                        Set2(_quad, 0, x - 0.008f, -reach);
                        Set2(_quad, 1, x + 0.008f, -reach);
                        Set2(_quad, 2, x + 0.008f, reach);
                        Set2(_quad, 3, x - 0.008f, reach);
                        b.Cap(top, _quad, 4, 0f, 0f, 1f, 0f, SlingshotPhysicsMatcaps.Tone(Lid, 0.8f, 0.08f), VolumeFamily.Wood);
                    }

                    // The bung: a round plug off the middle of the lid in a sunk ring, where each keg has its own (it turns with
                    // the lid's boards, never stays upright on the page).
                    float at = (b.Seed * 2.39996f) + (top ? 0f : 1.7f), dist = r * (0.36f + (0.08f * ((b.Seed * 5) % 3) / 2f));
                    float bx = (float)Math.Cos(at) * dist, bz = (float)Math.Sin(at) * dist;
                    b.CapDisc(top, bx, bz, r * 0.12f, SlingshotPhysicsMatcaps.Tone(Lid, 0.74f, 0.08f), VolumeFamily.Wood, 0.012f, -0.7f);
                    b.CapDisc(top, bx, bz, r * 0.085f, SlingshotPhysicsMatcaps.Tone(Lid, 1.04f, -0.02f), VolumeFamily.Wood, r * 0.07f, 0.6f);
                }

                if (cracked)
                {
                    SideCrack(b, h * 0.9f, -h * 0.2f, Stave, 0.3f);
                }
            }

            private void Can(VolumeBrush b, int struck)
            {
                float h = b.Height / 2f, r = b.Radius(0f);
                b.Band(-h * 0.62f, h * 0.62f, C.GardenLeaf3, VolumeFamily.Lacquer);
                b.Band(h * 0.58f, h * 0.66f, SlingshotPhysicsMatcaps.Tone(C.GardenLeaf3, 0.7f, 0.1f), VolumeFamily.Lacquer, 0.02f);
                b.Band(-h * 0.66f, -h * 0.58f, SlingshotPhysicsMatcaps.Tone(C.GardenLeaf3, 0.7f, 0.1f), VolumeFamily.Lacquer, 0.02f);
                b.Band(h - 0.1f, h - 0.075f, Tin, VolumeFamily.Metal, -0.012f);
                b.Band(-h + 0.075f, -h + 0.1f, Tin, VolumeFamily.Metal, -0.012f);
                b.Sticker(VolumeBrush.Front, 0f, Oval, Oval.Length / 2, r * 0.6f, 0f, C.CreamTop, VolumeFamily.Lacquer);
                for (int i = -1; i <= 1; i++)
                {
                    b.Sticker(VolumeBrush.Front + (i * 0.32f), 0f, Circle, Circle.Length / 2, r * 0.12f, 0f, C.GardenLeaf2, VolumeFamily.Lacquer, r * 0.11f, 1.0f);
                }

                for (int c = 0; c < 2; c++)
                {
                    b.CapRing(c == 1, r * 0.84f, 0.03f, Tin, VolumeFamily.Metal, 1f);
                    b.CapRing(c == 1, r * 0.55f, 0.02f, Tin, VolumeFamily.Metal, -1f);
                }

                Dents(b, struck, h, C.GardenLeaf3);
            }

            /// <summary>
            /// Tin's dents where the acorn struck: shading only, in the colour of what is dented (<paramref name="under"/>: the
            /// can's label, the watering can's paint): a thin lighter lip on the dent's far side (lower right) and the dent itself
            /// a little darker over it, its normals sunk a little (−0.4), so it reads as pressed in, never a sticker.
            /// </summary>
            private static void Dents(VolumeBrush b, int struck, float h, Rgba under)
            {
                float r = Math.Max(0.05f, b.Radius(0f));
                Rgba lip = SlingshotPhysicsMatcaps.Tone(under, 1.2f, -0.06f).WithAlpha(0.55f), dent = SlingshotPhysicsMatcaps.Tone(under, 0.8f, 0.05f).WithAlpha(0.6f);
                for (int i = 0; i < Math.Min(3, struck); i++)
                {
                    float a = VolumeBrush.Front + (i == 0 ? -0.35f : i == 1 ? 0.4f : 0.05f), y = h * (i == 0 ? 0.25f : i == 1 ? -0.3f : 0.5f);
                    b.Sticker(a + (0.018f / r), y - 0.014f, Oval, Oval.Length / 2, 0.075f, 0.4f * i, lip, VolumeFamily.Matte);
                    b.Sticker(a, y, Oval, Oval.Length / 2, 0.07f, 0.4f * i, dent, VolumeFamily.Matte, 0.06f, -0.4f);
                }
            }

            private void WateringCan(VolumeBrush b, int part, VolumeLayer layer, int struck)
            {
                float h = b.Height / 2f, r = b.Radius(0f);
                if (part != 0)
                {
                    if (part == 2 && layer == VolumeLayer.Surface)
                    {
                        // The rose's sieve.
                        b.CapDisc(true, 0f, 0f, r * 0.8f, SlingshotPhysicsMatcaps.Tone(CanBlue, 0.7f), VolumeFamily.Lacquer, 0.01f, -0.6f);
                    }

                    return;
                }

                if (layer == VolumeLayer.Surface)
                {
                    b.Band(h - 0.06f, h + 0.01f, SlingshotPhysicsMatcaps.Tone(CanBlue, 1.08f), VolumeFamily.Lacquer, 0.02f);
                    b.CapDisc(true, -r * 0.15f, r * 0.15f, r * 0.42f, SlingshotPhysicsMatcaps.Tone(CanBlue, 0.4f, 0.1f), VolumeFamily.Matte, 0.05f, -0.8f);
                    b.Sticker(VolumeBrush.Front, -h * 0.05f, DropShape, DropShape.Length / 2, r * 0.32f, 0f, Rgba.White, VolumeFamily.Lacquer);
                    Dents(b, struck, h, CanBlue);
                }
            }

            private static void Ball(VolumeBrush b, int struck)
            {
                b.SphereCap(0f, -1f, 0f, 0f, C.MedalGold, VolumeFamily.Satin);
                b.SphereCircle(0f, 1f, 0f, 0f, 0.06f, Rgba.White, VolumeFamily.Satin, 0.8f);
                b.SphereSticker(-0.4f, 0.55f, -0.75f, Star, Star.Length / 2, 0.07f, 0f, Rgba.White, VolumeFamily.Satin);
                if (struck > 0)
                {
                    // Rubber takes a hit with a soft scuff, a little darker (never a drawn ring).
                    b.SphereSticker(0.3f, 0.2f, -1f, Oval, Oval.Length / 2, 0.11f, 0.5f, SlingshotPhysicsMatcaps.Tone(C.ButtonBlue, 0.86f, 0.04f).WithAlpha(0.55f), VolumeFamily.Satin);
                }
            }

            private void Yarn(VolumeBrush b, VolumeLayer layer)
            {
                float r = b.Radius(0f);
                bool endSeen = b.Facing(1f, -0.3f, -0.4f);
                if (layer != VolumeLayer.Surface && (layer == VolumeLayer.Front) == endSeen)
                {
                    int n = 0;
                    for (int i = 0; i <= 10; i++)
                    {
                        float t = i / 10f;
                        double a = t * 2.6 * Math.PI;
                        float x = (r * 0.85f) + (t * 0.22f) + (0.05f * (float)Math.Cos(a));
                        float y = (-r * 0.35f) - (t * 0.12f) + (0.05f * (float)Math.Sin(a));
                        Set3(_path, n++, x, y, -r * 0.4f);
                    }

                    b.Tube(_path, n, 0.035f, YarnPink, VolumeFamily.Wool);
                }

                if (layer != VolumeLayer.Surface)
                {
                    return;
                }

                // The strands are the ball's detail picture; over them a few raised bundles wound two ways, the light catching
                // their upper edges.
                Rgba strand = SlingshotPhysicsMatcaps.Tone(YarnPink, 0.98f), alt = SlingshotPhysicsMatcaps.Tone(YarnPink, 1.04f, -0.04f);
                for (int k = -1; k <= 1; k++)
                {
                    b.SphereCircle(1f, 0.35f, 0.2f, k * 0.42f, 0.06f, k == 0 ? alt : strand, VolumeFamily.Wool, 1.1f);
                }

                b.SphereCircle(-0.35f, 1f, 0.45f, 0.2f, 0.06f, alt, VolumeFamily.Wool, 1.1f);
            }

            private static void Boot(VolumeBrush b, int part, int struck)
            {
                if (part == 2)
                {
                    float r = b.Radius(0f), sole = Math.Max(0f, Math.Min(0.95f, (r - 0.08f) / r));
                    b.SphereCap(0f, -1f, 0f, sole, SlingshotPhysicsMatcaps.Tone(C.WoodDark, 1.2f, -0.05f), VolumeFamily.Satin);

                    // The toe cap meets the foot: a soft shade on its back.
                    b.SphereCap(-1f, 0.15f, 0f, 0.82f, SlingshotPhysicsMatcaps.Tone(BootYellow, 0.78f, 0.06f).WithAlpha(0.45f), VolumeFamily.Satin);
                    return;
                }

                if (part == 1)
                {
                    // The foot's crease where it runs out of the shaft (a shade, then the light catching the fold over it).
                    for (int f = 3; f <= 5; f++)
                    {
                        if (f != 3 && f != 4 || !b.Visible(f))
                        {
                            continue;
                        }

                        (float cu, float cv) = b.FaceSize(f);
                        b.FaceRect(f, -cu - 0.01f, -cv, -cu + 0.05f, cv + 0.01f, SlingshotPhysicsMatcaps.Tone(BootYellow, 0.75f, 0.06f).WithAlpha(0.5f), VolumeFamily.Satin);
                        b.FaceRect(f, -cu + 0.05f, -cv, -cu + 0.075f, cv, SlingshotPhysicsMatcaps.Tone(BootYellow, 1.12f, -0.08f).WithAlpha(0.5f), VolumeFamily.Satin);
                    }
                }

                if (part == 0)
                {
                    float h = b.Height / 2f, r = b.Radius(h);
                    b.Band(-h - 0.01f, -h + 0.08f, SlingshotPhysicsMatcaps.Tone(C.WoodDark, 1.2f, -0.05f), VolumeFamily.Satin, 0.02f);
                    b.Band(h - 0.12f, h + 0.01f, SlingshotPhysicsMatcaps.Tone(BootYellow, 1.08f, -0.18f), VolumeFamily.Satin, 0.03f);
                    b.CapDisc(true, 0f, 0f, r * 0.8f, SlingshotPhysicsMatcaps.Tone(Soil, 0.9f, 0.05f), VolumeFamily.Matte, 0.05f, -0.8f);
                    b.Sticker(VolumeBrush.Front, h * 0.25f, DropShape, DropShape.Length / 2, 0.1f, 0f, C.ButtonBlue, VolumeFamily.Satin, 0.03f);
                    if (struck > 0)
                    {
                        // A soft scuff where the acorn struck (rubber: never a drawn line).
                        b.Sticker(VolumeBrush.Front - 0.2f, -h * 0.2f, Oval, Oval.Length / 2, 0.1f, 0.08f, SlingshotPhysicsMatcaps.Tone(BootYellow, 0.84f, 0.05f).WithAlpha(0.5f), VolumeFamily.Satin);
                    }

                    return;
                }

                for (int f = 0; f < 6; f++)
                {
                    if (f == 2 || f == 3 || !b.Visible(f))
                    {
                        continue;
                    }

                    (float hu, float hv) = b.FaceSize(f);
                    b.FaceRect(f, -hu - 0.02f, -hv - 0.02f, hu + 0.02f, -hv + 0.08f, SlingshotPhysicsMatcaps.Tone(C.WoodDark, 1.2f, -0.05f), VolumeFamily.Satin, 0.02f);
                }
            }

            // ---- Stone ----

            private static void BrickCrack(VolumeBrush b)
            {
                for (int f = 2; f < 6; f++)
                {
                    if (!b.Visible(f))
                    {
                        continue;
                    }

                    (float hu, float hv) = b.FaceSize(f);
                    float u = hu * 0.08f;
                    b.FaceCrack(f, u, hv, u + (hu * 0.15f), -hv, 0.026f, BrickRed, b.Seed * 17 + f);
                }
            }

            private void Masonry(VolumeBrush b, bool post)
            {
                for (int f = 0; f < 6; f++)
                {
                    if (f == 2 || f == 3 || !b.Visible(f))
                    {
                        continue;
                    }

                    (float hu, float hv) = b.FaceSize(f);
                    if (post)
                    {
                        for (float v = -hv + 0.5f; v < hv - 0.25f; v += 0.5f)
                        {
                            b.FaceGroove(f, -hu, v, hu, v, 0.022f, C.StoneFace, VolumeFamily.Stone);
                        }
                    }
                    else
                    {
                        for (float u = -hu + 1f; u < hu - 0.25f; u += 1f)
                        {
                            b.FaceGroove(f, u, -hv, u, hv - 0.06f, 0.022f, C.StoneFace, VolumeFamily.Stone);
                        }
                    }

                    // Moss over the top edge in rounded lobes of random widths (0.1–0.26 cells), each a cos bump, sampled every
                    // 0.02 cells (never a zigzag of straight cuts).
                    int count = Math.Min(_fringe.Length, Math.Max(12, (int)Math.Round(hu * 2f / 0.02f)));
                    uint lobeSeed = (uint)((b.Seed + 11) * 2654435761u) ^ (uint)(f * 40503);
                    int lobe = 0;
                    float lobeStart = -hu, lobeWidth = LobeWidth(lobeSeed, 0), lobeDepth = LobeDepth(lobeSeed, 0);
                    for (int i = 0; i < count; i++)
                    {
                        float u = ((i / (float)(count - 1)) * 2f * hu) - hu;
                        while (u > lobeStart + lobeWidth)
                        {
                            lobeStart += lobeWidth;
                            lobe++;
                            lobeWidth = LobeWidth(lobeSeed, lobe);
                            lobeDepth = LobeDepth(lobeSeed, lobe);
                        }

                        float t = (u - lobeStart) / lobeWidth;
                        _fringe[i] = 0.03f + (lobeDepth * (0.5f - (0.5f * (float)Math.Cos(t * 2f * Math.PI))));
                    }

                    b.Detail = "moss";
                    b.FaceFringe(f, hu, hv, _fringe, count, Moss, VolumeFamily.Moss);
                    b.Detail = null;
                }


            }

            private static float LobeWidth(uint seed, int lobe) => 0.1f + (0.16f * Hash01(seed, (uint)(lobe * 2)));

            private static float LobeDepth(uint seed, int lobe) => 0.03f + (0.045f * Hash01(seed, (uint)((lobe * 2) + 1)));

            private static float Hash01(uint seed, uint i)
            {
                uint h = (seed ^ (i * 0x9E3779B1u)) * 0x85EBCA77u;
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFF) / 65535f;
            }

            private static void TableBoards(VolumeBrush b)
            {
                (float hu, float hv) = b.FaceSize(3);
                const int boards = 4;
                float board = 2f * hv / boards;
                for (int i = 1; i < boards; i++)
                {
                    float v = -hv + (i * board);
                    b.FaceGroove(3, -hu, v, hu, v, 0.025f, C.WoodLight, VolumeFamily.Wood, 0.72f);
                }

                for (int i = 0; i < boards; i++)
                {
                    float v = -hv + ((i + 0.5f) * board);
                    b.FaceDisc(3, -hu + 0.16f, v, 0.03f, C.MedalSilver, VolumeFamily.Metal, 1f);
                    b.FaceDisc(3, hu - 0.16f, v, 0.03f, C.MedalSilver, VolumeFamily.Metal, 1f);
                }
            }

            private static void Set2(float[] points, int index, float x, float y)
            {
                points[index * 2] = x;
                points[(index * 2) + 1] = y;
            }

            private static void Set3(float[] points, int index, float x, float y, float z)
            {
                points[index * 3] = x;
                points[(index * 3) + 1] = y;
                points[(index * 3) + 2] = z;
            }
        }
    }
}
