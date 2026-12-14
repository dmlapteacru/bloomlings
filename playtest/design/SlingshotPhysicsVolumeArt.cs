using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Twig's Slingshot+'s world as simple shaded volumes (the owner's choice of 2026-12-14: real 3D bodies drawn from one fixed
    /// viewpoint, flat polygons only): the twenty-two kinds in the cartoon garden look of the 2D sheet (<c>SlingshotPhysicsArt</c>)
    /// with their identity painted on their surfaces, the one wooden table as a volume, the acorn as a small one. The kit's
    /// <see cref="VolumeRenderer"/> turns, culls, shades, outlines and orders the solids; this class gives it each kind's
    /// colours and decorations (<see cref="IVolumeLook"/>), then paints its draw list through the painter.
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
            VolumeSkin top = new VolumeSkin(WoodFront, C.WoodLight, C.WoodDark, WoodOutline);
            r.AddSolid(new VolumeSolid(PhysicsPartShape.Box, left + (width / 2f), -thick / 2f, 0f, width, thick, depth, PhysicsRotation.Identity, top, TableTop, shadow: VolumeShadow.Catches));
            float apronTop = -thick, legTop = apronTop - ApronHeight;
            VolumeSkin apron = new VolumeSkin(C.WoodDark, C.WoodDark, C.WoodDark, C.WoodDarkLine);
            r.AddSolid(new VolumeSolid(PhysicsPartShape.Box, left + (width / 2f), apronTop - (ApronHeight / 2f), 0f, width - (2f * LegInsetX), ApronHeight, depth - (2f * LegInsetZ), PhysicsRotation.Identity, apron, TableApron));
            if (floor >= legTop)
            {
                return;
            }

            VolumeSkin leg = new VolumeSkin(C.WoodDarkTop, C.WoodDarkTop, C.WoodDark, C.WoodDarkLine);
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
            VolumeSkin skin = new VolumeSkin(WoodFront, C.WoodLight, C.WoodDark, WoodOutline);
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

        /// <summary>The acorn as a small volume: its nut (casting a blob shadow on the table), its scaly cap and its stem, <paramref name="size"/> cells across, turned.</summary>
        public static void AddAcorn(VolumeRenderer r, float x, float y, float z, float size, PhysicsRotation turn, float alpha = 1f)
        {
            VolumeSkin nut = new VolumeSkin(AcornBrown, AcornBrown, AcornBrown, AcornOutline, 0.8f);
            r.AddSolid(new VolumeSolid(PhysicsPartShape.Sphere, x, y - (size * 0.08f), z, size * 0.86f, size * 0.86f, size * 0.86f, turn, nut, AcornNut, shadow: VolumeShadow.Casts, alpha: alpha));
            (float cx, float cy, float cz) = turn.Rotate(0f, size * 0.28f, 0f);
            VolumeSkin cap = new VolumeSkin(C.WoodDark, C.WoodDark, C.WoodDark, AcornOutline, 0f, C.WoodDarkTop, 0.55f);
            r.AddSolid(new VolumeSolid(PhysicsPartShape.Ellipsoid, x + cx, y + cy, z + cz, size * 1.02f, size * 0.46f, size * 1.02f, turn, cap, AcornCap, alpha: alpha));
            (float sx, float sy, float sz) = turn.Rotate(0f, size * 0.58f, 0f);
            VolumeSkin stem = new VolumeSkin(C.WoodDarkLine, C.WoodDark, C.WoodDarkLine, C.WoodDarkLine);
            r.AddSolid(new VolumeSolid(PhysicsPartShape.Cylinder, x + sx, y + sy, z + sz, size * 0.12f, size * 0.22f, size * 0.12f, turn, stem, AcornStem, alpha: alpha));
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
                        p.Triangles(SlingshotPhysicsSkins.Texture(p, command.Texture), screen, list.Texels, command.First, command.Count, command.Color.A / 255f);
                        if (SlingshotPhysicsSkins.IsJar(command.Texture))
                        {
                            p.Mark(SlingshotPhysicsSkins.Slot);
                        }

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
        private static readonly Rgba PorcelainShade = C.CreamTop.Mix(C.MedalSilver, 0.45f);
        private static readonly Rgba PorcelainEdge = C.MedalSilver.Darken(0.42f);
        internal static readonly Rgba Jam = C.LotusFill.Mix(C.BadgeHard, 0.3f);
        internal static readonly Rgba JamGlass = C.FxGlass.Mix(C.LotusTip, 0.35f);
        internal static readonly Rgba Gingham = C.BadgeHard.Mix(C.LotusFill, 0.35f);
        private static readonly Rgba DewGlass = C.FxGlass.Mix(C.StateLink2, 0.4f);
        private static readonly Rgba Dew = C.StateLink2.Mix(C.ButtonBlue, 0.4f);
        private static readonly Rgba DewEdge = C.ButtonBlue.Darken(0.4f);
        private static readonly Rgba VaseGlaze = C.LotusTip.Mix(Rgba.White, 0.25f);
        private static readonly Rgba VaseEdge = C.LotusLine.Mix(C.MedalSilver.Darken(0.3f), 0.45f).Darken(0.15f);
        private static readonly Rgba Clay = C.ButtonOrange.Mix(C.BadgeHard, 0.45f).Mix(C.WoodMid, 0.2f);
        private static readonly Rgba Soil = C.WoodDark.Darken(0.35f);
        private static readonly Rgba Amber = C.ButtonOrange.Mix(C.WoodDarkTop, 0.35f);
        private static readonly Rgba Honey = C.MedalGold.Lighten(0.3f);
        private static readonly Rgba HoneyEdge = C.ButtonOrange.Darken(0.3f);
        private static readonly Rgba Rope = C.WoodLight.Mix(C.ButtonOrange, 0.2f);
        private static readonly Rgba RoofWood = C.WoodDark.Mix(C.BadgeHard, 0.22f);
        private static readonly Rgba Stave = C.WoodEdge.Mix(C.WoodDarkTop, 0.55f);
        private static readonly Rgba Lid = C.WoodMid.Mix(C.WoodEdge, 0.3f);
        private static readonly Rgba Tin = C.MedalSilver;
        private static readonly Rgba TinDark = C.TileStoneEdge;
        private static readonly Rgba CanBlue = C.ButtonBlue;
        private static readonly Rgba YarnPink = C.LotusFill.Lighten(0.12f);
        private static readonly Rgba BootYellow = C.MedalGold;
        private static readonly Rgba BootEdge = C.ButtonOrange.Darken(0.45f);
        private static readonly Rgba BoulderStone = C.TileStone.Mix(C.StoneMoss, 0.2f);
        private static readonly Rgba BoulderEdge = C.TileStoneEdge.Darken(0.4f);
        private static readonly Rgba Moss = C.StoneMoss;
        private static readonly Rgba RiverStone = C.TileStone.Mix(C.StoneLine, 0.12f);
        private static readonly Rgba RiverStoneTop = C.TileStone.Mix(C.CreamTop, 0.42f);
        private static readonly Rgba RiverStoneEdge = C.TileStoneEdge.Darken(0.45f);
        private static readonly Rgba BrickRed = C.BadgeHard.Mix(C.WoodDark, 0.42f);
        private static readonly Rgba BrickEdge = BrickRed.Darken(0.55f);
        private static readonly Rgba Mortar = C.CreamLip.Mix(C.StoneTop, 0.5f);
        private static readonly Rgba WoodFront = C.WoodEdge;
        private static readonly Rgba WoodOutline = C.WoodLine;
        private static readonly Rgba AcornBrown = C.ButtonOrange.Mix(C.WoodDarkTop, 0.45f);
        private static readonly Rgba AcornOutline = C.WoodDarkLine;

        // ---- Unit shapes (x, y pairs) ----

        private static readonly float[] Circle = Round(16, 1f, 1f);
        private static readonly float[] Oval = Round(16, 1f, 0.62f);
        private static readonly float[] Flower = Petals(5, 30);
        private static readonly float[] LeafShape = Leaf(12);
        private static readonly float[] DropShape = Drop(16);
        private static readonly float[] Label = RoundRect(1.6f, 1f, 0.28f);
        private static readonly float[] Square = { -1f, -1f, 1f, -1f, 1f, 1f, -1f, 1f };
        private static readonly float[] AcornNutShape = Round(16, 0.72f, 0.95f);
        private static readonly float[] AcornCapShape = Dome(10);

        private static float[] Dome(int count)
        {
            // The upper half of an ellipse over a flat foot, a little stalk on top.
            var points = new float[(count + 4) * 2];
            int at = 0;
            for (int i = 0; i <= count; i++)
            {
                double a = i * Math.PI / count;
                points[at++] = (float)Math.Cos(a);
                points[at++] = 0.62f * (float)Math.Sin(a);
                if (i == count / 2)
                {
                    points[at++] = -0.1f;
                    points[at++] = 0.95f;
                }
            }

            points[at++] = -1f;
            points[at++] = -0.12f;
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

        private static float[] Leaf(int count)
        {
            // An almond from (−1, 0) to (1, 0), its upper edge then its lower edge.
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
            // A teardrop pointing up: x = sin t · sin(t/2), y = cos t.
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

        /// <summary>The recipes: each kind's colours a part, and its decorations.</summary>
        private sealed class Recipes : IVolumeLook, IVolumePictures
        {
            // Scratch for shapes built per draw (a moss fringe, a chord, a 3D path): the page draws on one thread.
            private readonly float[] _shape = new float[2 * (MossScallops * 2 + 3)];
            private readonly float[] _path = new float[96];

            public Rgba Shadow => C.GardenShadow;

            /// <summary>The owner's pictures on the jars (<see cref="SlingshotPhysicsSkins"/>, the skins pilot); none on the other kinds yet.</summary>
            public VolumePictures Pictures(in VolumeItem item, int part) =>
                item.Kind == PhysicsItemKind.Jar ? SlingshotPhysicsSkins.JarPictures(item.Design, part) : default;

            public VolumeSkin Skin(in VolumeItem item, int part)
            {
                switch (item.Kind)
                {
                    case PhysicsItemKind.Jar:
                        // The design's jam behind the glass and its lid's rim (the drawn jar's pink and gingham for design 0).
                        return SlingshotPhysicsSkins.JarSkin(item.Design, part);
                    case PhysicsItemKind.Bottle:
                        return part == 0
                            ? new VolumeSkin(DewGlass, DewGlass.Lighten(0.2f), Dew, DewEdge, 1f)
                            : new VolumeSkin(DewGlass, C.WoodMid, DewGlass, DewEdge, 0.8f);
                    case PhysicsItemKind.Cup:
                        return new VolumeSkin(Porcelain, PorcelainShade, PorcelainShade, PorcelainEdge, 0.7f);
                    case PhysicsItemKind.Plate:
                        return new VolumeSkin(PorcelainShade, Porcelain, PorcelainShade, PorcelainEdge, 0.5f);
                    case PhysicsItemKind.Vase:
                        return new VolumeSkin(VaseGlaze, VaseGlaze.Darken(0.15f), VaseGlaze, VaseEdge, 0.8f);
                    case PhysicsItemKind.Apple:
                        return new VolumeSkin(C.BadgeHard, C.BadgeHard, C.BadgeHard, C.BadgeHard.Darken(0.5f), 0.7f);
                    case PhysicsItemKind.Pot:
                        return new VolumeSkin(Clay, Soil, Clay.Darken(0.1f), Clay.Darken(0.55f));
                    case PhysicsItemKind.HoneyPot:
                        return new VolumeSkin(Amber, Amber, Amber, Amber.Darken(0.55f), 0.5f);
                    case PhysicsItemKind.Crate:
                        return new VolumeSkin(C.WoodDark.Darken(0.15f), C.WoodDark.Darken(0.35f), C.WoodEdge, C.WoodDarkLine);
                    case PhysicsItemKind.Plank:
                        return new VolumeSkin(C.WoodEdge, C.WoodLight, C.WoodEdge, C.WoodLine);
                    case PhysicsItemKind.Birdhouse:
                        return part == 0
                            ? new VolumeSkin(C.WoodMid, C.WoodMid, C.WoodEdge, C.WoodLine)
                            : new VolumeSkin(C.WoodMid.Darken(0.06f), RoofWood, C.WoodDark, RoofWood.Darken(0.5f));
                    case PhysicsItemKind.Keg:
                        return new VolumeSkin(Stave, Lid, Lid, C.WoodDarkLine);
                    case PhysicsItemKind.Can:
                        return new VolumeSkin(Tin, Tin.Lighten(0.15f), Tin.Lighten(0.1f), TinDark.Darken(0.4f), 0.9f);
                    case PhysicsItemKind.WateringCan:
                        return new VolumeSkin(CanBlue, CanBlue.Lighten(0.15f), CanBlue, CanBlue.Darken(0.5f), 0.7f);
                    case PhysicsItemKind.Ball:
                        return new VolumeSkin(C.ButtonBlue, C.ButtonBlue, C.ButtonBlue, C.ButtonBlue.Darken(0.5f), 1f);
                    case PhysicsItemKind.Yarn:
                        return new VolumeSkin(YarnPink, YarnPink, YarnPink, C.LotusLine.Darken(0.3f));
                    case PhysicsItemKind.Boot:
                        return part == 0
                            ? new VolumeSkin(BootYellow, Soil, C.WoodDark, BootEdge, 0.6f)
                            : new VolumeSkin(BootYellow, BootYellow, C.WoodDark, BootEdge, 0.6f);
                    case PhysicsItemKind.Boulder:
                        return new VolumeSkin(BoulderStone, BoulderStone, BoulderStone, BoulderEdge, 0f, Moss, 0.55f);
                    case PhysicsItemKind.Stone:
                        // Grey river stone, its upper facets lighter (worn and sunlit), whatever way up it has come to rest.
                        return new VolumeSkin(RiverStone, RiverStone, RiverStone, RiverStoneEdge, 0f, RiverStoneTop, 0.5f);
                    case PhysicsItemKind.Brick:
                        return new VolumeSkin(BrickRed, BrickRed.Lighten(0.1f), BrickRed.Darken(0.12f), BrickEdge);
                    default:
                        // The slab and the post: the garden wall's warm sandstone with moss over its top.
                        return new VolumeSkin(C.StoneFace, Moss, C.StoneLip, C.StoneLine);
                }
            }

            public void Decorate(VolumeBrush b, in VolumeItem item, int part, VolumeLayer layer)
            {
                bool front = layer == VolumeLayer.Front;
                bool cracked = item.Damage > 0;
                switch (item.Kind)
                {
                    case PhysicsItemKind.Jar:
                        if (front)
                        {
                            if (part == 0)
                            {
                                JarBody(b, item.Design);
                            }
                            else
                            {
                                GinghamLid(b, item.Design);
                            }
                        }

                        break;
                    case PhysicsItemKind.Bottle:
                        if (front)
                        {
                            Bottle(b, part);
                        }

                        break;
                    case PhysicsItemKind.Cup:
                        Cup(b, front);
                        break;
                    case PhysicsItemKind.Plate:
                        if (front)
                        {
                            Plate(b);
                        }

                        break;
                    case PhysicsItemKind.Vase:
                        Vase(b, front);
                        break;
                    case PhysicsItemKind.Apple:
                        Apple(b, front);
                        break;
                    case PhysicsItemKind.Pot:
                        Pot(b, front, cracked);
                        break;
                    case PhysicsItemKind.HoneyPot:
                        HoneyPot(b, front, cracked);
                        break;
                    case PhysicsItemKind.Crate:
                        if (front)
                        {
                            Crate(b, cracked);
                        }

                        break;
                    case PhysicsItemKind.Plank:
                        if (front)
                        {
                            Plank(b, cracked);
                        }

                        break;
                    case PhysicsItemKind.Birdhouse:
                        Birdhouse(b, part, front, cracked);
                        break;
                    case PhysicsItemKind.Keg:
                        if (front)
                        {
                            Keg(b, cracked);
                        }

                        break;
                    case PhysicsItemKind.Can:
                        if (front)
                        {
                            Can(b, item.Struck);
                        }

                        break;
                    case PhysicsItemKind.WateringCan:
                        WateringCan(b, part, front, item.Struck);
                        break;
                    case PhysicsItemKind.Ball:
                        if (front)
                        {
                            Ball(b, item.Struck);
                        }

                        break;
                    case PhysicsItemKind.Yarn:
                        Yarn(b, front);
                        break;
                    case PhysicsItemKind.Boot:
                        if (front)
                        {
                            Boot(b, part, item.Struck);
                        }

                        break;
                    case PhysicsItemKind.Slab:
                    case PhysicsItemKind.Post:
                        if (front)
                        {
                            Masonry(b, item.Kind == PhysicsItemKind.Post);
                        }

                        break;
                    case PhysicsItemKind.Stone:
                        if (front)
                        {
                            Stone(b);
                        }

                        break;
                    case PhysicsItemKind.Brick:
                        if (front)
                        {
                            Brick(b, cracked);
                        }

                        break;
                }
            }

            public void DecorateSolid(VolumeBrush b, int tag, VolumeLayer layer)
            {
                if (layer != VolumeLayer.Front)
                {
                    return;
                }

                switch (tag)
                {
                    case TableTop:
                        TableBoards(b);
                        break;
                    case TableLeg:
                        for (int f = 0; f < 6; f++)
                        {
                            (float hu, float hv) = b.FaceSize(f);
                            b.FaceLine(f, -hu * 0.5f, hv * 0.92f, -hu * 0.5f, -hv * 0.9f, 0.03f, C.WoodDarkTop.Lighten(0.18f));
                        }

                        break;
                    case AcornCap:
                        break;
                }
            }

            // ---- What pops: glass, porcelain, fruit ----

            /// <summary>
            /// A jam jar (Bloom): its design's jam behind the glass up to its shoulder, clear glass over it, and its label (the
            /// owner's banner or the drawn one, a picture on the body, <see cref="SlingshotPhysicsSkins"/>; the drawn cream label
            /// with a pink flower when the body has no picture).
            /// </summary>
            private void JarBody(VolumeBrush b, int design)
            {
                float h = b.Height / 2f, r = b.Radius(0f);
                Rgba jam = SlingshotPhysicsSkins.Jam(design), glass = SlingshotPhysicsSkins.Glass(design);
                b.Band(h - (b.Height * 0.16f), h, glass);
                b.Band(h - (b.Height * 0.17f), h - (b.Height * 0.15f), jam.Lighten(0.25f));
                b.Band(-h, -h + 0.05f, glass.Darken(0.05f));
                if (b.Pictures.Side < 0)
                {
                    float y = -h + (b.Height * 0.44f);
                    b.Sticker(VolumeBrush.Front, y, Label, Label.Length / 2, r * 0.5f, 0f, C.CreamTop);
                    b.Sticker(VolumeBrush.Front, y, Flower, Flower.Length / 2, r * 0.22f, 0f, C.LotusFill);
                    b.Sticker(VolumeBrush.Front, y, Circle, Circle.Length / 2, r * 0.07f, 0f, C.GardenFlowerCenter);
                }

                b.CapDisc(true, 0f, 0f, r * 0.95f, glass.Lighten(0.2f));
            }

            /// <summary>
            /// The cover over the jar's lid: the drawn gingham (white checks round its side, its top the drawn lid's picture or
            /// stripes, a cord under it), or under the owner's lid picture its rim's colour round the side with a lighter edge
            /// and the cord.
            /// </summary>
            private void GinghamLid(VolumeBrush b, int design)
            {
                float h = b.Height / 2f, r = b.Radius(0f);
                if (SlingshotPhysicsSkins.Owners(design))
                {
                    Rgba rim = SlingshotPhysicsSkins.Rim(design);
                    b.Band(h - (b.Height * 0.2f), h, rim.Lighten(0.18f));
                    b.Band(-h, -h + (b.Height * 0.2f), rim.Darken(0.25f));
                    return;
                }

                // Gingham: white stripes down it and one round it, crossing in paler checks.
                Rgba check = Rgba.White.WithAlpha(0.45f);
                const int stripes = 10;
                float step = 2f * (float)Math.PI / stripes;
                for (int k = 0; k < stripes; k++)
                {
                    b.Band(-h, h, k * step, (k + 0.45f) * step, check);
                }

                b.Band(-h * 0.2f, h * 0.45f, check);

                b.Band(-h, -h + (b.Height * 0.22f), C.WoodDark);
                if (b.Pictures.Top >= 0)
                {
                    // The top's checks are in its picture.
                    return;
                }

                for (int s = -1; s <= 1; s += 2)
                {
                    Chord(b, true, r, s * r * 0.35f, r * 0.13f, check, across: false);
                    Chord(b, true, r, s * r * 0.35f, r * 0.13f, check, across: true);
                }
            }

            /// <summary>A stripe across a round cap at an offset from its middle, as wide as given, clipped to the cap.</summary>
            private void Chord(VolumeBrush b, bool top, float r, float at, float half, Rgba color, bool across)
            {
                float near = Math.Min(Math.Abs(at - half), Math.Abs(at + half));
                float far = Math.Max(Math.Abs(at - half), Math.Abs(at + half));
                if (far >= r)
                {
                    return;
                }

                float reachNear = (float)Math.Sqrt((r * r) - (near * near)) * 0.97f, reachFar = (float)Math.Sqrt((r * r) - (far * far)) * 0.97f;
                float lo = at - half, hi = at + half;
                float reachLo = Math.Abs(lo) > Math.Abs(hi) ? reachFar : reachNear, reachHi = Math.Abs(lo) > Math.Abs(hi) ? reachNear : reachFar;
                Set(_shape, 0, -reachLo, lo);
                Set(_shape, 1, reachLo, lo);
                Set(_shape, 2, reachHi, hi);
                Set(_shape, 3, -reachHi, hi);
                if (across)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        (_shape[i * 2], _shape[(i * 2) + 1]) = (_shape[(i * 2) + 1], _shape[i * 2]);
                    }
                }

                b.Cap(top, _shape, 4, 0f, 0f, 1f, 0f, color);
            }

            /// <summary>A dew bottle (Drop): light blue glass, dew in its bottom, a cream label with a blue drop; a cork in its neck.</summary>
            private void Bottle(VolumeBrush b, int part)
            {
                float h = b.Height / 2f, r = b.Radius(0f);
                if (part == 0)
                {
                    b.Band(-h, -h + (b.Height * 0.38f), Dew.WithAlpha(0.85f));
                    b.Band(-h + (b.Height * 0.37f), -h + (b.Height * 0.4f), Rgba.White.WithAlpha(0.5f));
                    float y = h - (b.Height * 0.38f);
                    b.Sticker(VolumeBrush.Front, y, Label, Label.Length / 2, r * 0.62f, 0f, C.CreamTop);
                    b.Sticker(VolumeBrush.Front, y, DropShape, DropShape.Length / 2, r * 0.26f, 0f, C.ButtonBlue);
                    return;
                }

                b.Band(h - (b.Height * 0.3f), h, C.WoodMid);
                b.Band(h - (b.Height * 0.38f), h - (b.Height * 0.3f), DewGlass.Lighten(0.35f));
                b.CapRing(true, r * 0.6f, 0.012f, C.WoodGrain);
            }

            /// <summary>A white porcelain cup (Bloom) on its narrow foot: tea in it, a pink rim, a pink flower, its handle at its side.</summary>
            private void Cup(VolumeBrush b, bool front)
            {
                float h = b.Height / 2f, r = b.Radius(h);
                bool handleSeen = b.Facing(1f, 0f, 0f);
                if (front == handleSeen)
                {
                    // The handle: a loop out of its right side.
                    float y0 = h * 0.5f, y1 = -h * 0.45f, x0 = b.Radius(y0) * 0.92f, x1 = b.Radius(y1) * 0.92f, reach = r + 0.1f;
                    int n = 0;
                    for (int i = 0; i <= 8; i++)
                    {
                        double a = (Math.PI / 2.0) - (i * Math.PI / 8.0);
                        float t = i / 8f;
                        float x = x0 + ((x1 - x0) * t) + ((reach - r) * (float)Math.Cos(a));
                        float y = ((y0 + y1) / 2f) + (((y0 - y1) / 2f) * (float)Math.Sin(a));
                        Set3(_path, n++, x, y, 0f);
                    }

                    b.Line(_path, n, 0.1f, PorcelainEdge);
                    b.Line(_path, n, 0.055f, Porcelain);
                }

                if (!front)
                {
                    return;
                }

                b.CapDisc(true, 0f, 0f, r * 0.84f, C.WoodGrain.Mix(C.ButtonOrange, 0.25f));
                b.CapRing(true, r * 0.84f, 0.014f, PorcelainEdge.WithAlpha(0.6f));
                b.Band(h - (b.Height * 0.16f), h - (b.Height * 0.04f), C.LotusFill);
                b.Sticker(VolumeBrush.Front, -h * 0.15f, Flower, Flower.Length / 2, 0.09f, 0f, C.LotusFill);
                b.Sticker(VolumeBrush.Front, -h * 0.15f, Circle, Circle.Length / 2, 0.028f, 0f, C.GardenFlowerCenter);
            }

            /// <summary>A white plate (Sprig): a green leaf rim round its white well.</summary>
            private void Plate(VolumeBrush b)
            {
                float r = b.Radius(0f);
                b.CapDisc(true, 0f, 0f, r * 0.9f, C.GardenLeaf3);
                b.CapDisc(true, 0f, 0f, r * 0.74f, Porcelain);
                b.CapRing(true, r * 0.5f, 0.012f, PorcelainShade.Darken(0.1f));
                for (int i = 0; i < 10; i++)
                {
                    float a = i * 2f * (float)Math.PI / 10f;
                    b.Cap(true, LeafShape, LeafShape.Length / 2, r * 0.82f * (float)Math.Cos(a), r * 0.82f * (float)Math.Sin(a), r * 0.1f, a + ((float)Math.PI / 2f), (i & 1) == 0 ? C.GardenLeaf1 : C.GardenLeaf2);
                }

                b.CapRing(false, r * 0.6f, 0.014f, PorcelainEdge);
            }

            /// <summary>A small porcelain bud vase (Bloom) in a pale pink glaze: a pink lip and bands, a white flower, a white daisy rising from its mouth.</summary>
            private void Vase(VolumeBrush b, bool front)
            {
                float h = b.Height / 2f, r = b.Radius(h);
                bool mouthSeen = b.Visible(3);
                if (front == mouthSeen)
                {
                    Daisy(b, 0f, h, 0f, 0.07f, h + 0.3f, 0.09f);
                }

                if (!front)
                {
                    return;
                }

                b.Band(h - (b.Height * 0.07f), h, C.LotusLine);
                b.Band(h - (b.Height * 0.17f), h - (b.Height * 0.11f), C.LotusFill);
                b.Band(-h + (b.Height * 0.06f), -h + (b.Height * 0.11f), C.LotusFill);
                b.CapDisc(true, 0f, 0f, r * 0.62f, C.LotusLine.Darken(0.4f));
                b.Sticker(VolumeBrush.Front, 0f, Flower, Flower.Length / 2, 0.1f, 0f, Rgba.White);
                b.Sticker(VolumeBrush.Front, 0f, Circle, Circle.Length / 2, 0.03f, 0f, C.GardenFlowerCenter);
            }

            /// <summary>A daisy on a stem from (x, y, z) of the frame up to (x + lean, top): white petals round a yellow middle, facing the viewer.</summary>
            private void Daisy(VolumeBrush b, float x, float y, float z, float lean, float top, float size)
            {
                b.Line(x, y, z, x + lean, top, z, 0.045f, C.GardenLeafLine);
                b.Line(x, y, z, x + lean, top, z, 0.025f, C.GardenLeaf1);
                b.Billboard(x + (lean * 0.45f) + 0.05f, y + ((top - y) * 0.45f), z, LeafShape, LeafShape.Length / 2, 0.07f, 0.5f, C.GardenLeaf2);
                b.Billboard(x + lean, top, z, Flower, Flower.Length / 2, size, 0f, C.GardenFlowerLine);
                b.Billboard(x + lean, top, z, Flower, Flower.Length / 2, size * 0.86f, 0f, Rgba.White);
                b.Billboard(x + lean, top, z, Circle, Circle.Length / 2, size * 0.32f, 0f, C.GardenFlowerCenter);
            }

            /// <summary>A leaf facing the viewer beside a stalk's end at (x, y, z), to its left (−1) or right (1), outlined.</summary>
            private static void Leaf(VolumeBrush b, float x, float y, float z, float side, float size, Rgba color)
            {
                float lx = x + (side * size * 0.85f), ly = y + (size * 0.35f);
                b.Billboard(lx, ly, z, LeafShape, LeafShape.Length / 2, size * 1.2f, side * 0.45f, C.GardenLeafLine);
                b.Billboard(lx, ly, z, LeafShape, LeafShape.Length / 2, size, side * 0.45f, color);
            }

            /// <summary>A red apple (Sprig): a dimple on top, its stalk and a green leaf.</summary>
            private void Apple(VolumeBrush b, bool front)
            {
                float r = b.Radius(0f);
                bool topSeen = b.Facing(0f, 1f, 0f) || b.Upright > 0.3f;
                if (front == topSeen)
                {
                    b.Line(0f, r * 0.78f, 0f, r * 0.12f, r + 0.13f, 0f, 0.05f, C.WoodDarkLine);
                    b.Line(0f, r * 0.78f, 0f, r * 0.12f, r + 0.13f, 0f, 0.028f, C.WoodDark);
                    b.Billboard(r * 0.3f, r + 0.07f, 0f, LeafShape, LeafShape.Length / 2, 0.11f, 0.35f, C.GardenLeafLine);
                    b.Billboard(r * 0.3f, r + 0.07f, 0f, LeafShape, LeafShape.Length / 2, 0.092f, 0.35f, C.GardenLeaf1);
                }

                if (front)
                {
                    b.SphereSticker(0f, 1f, 0f, Circle, Circle.Length / 2, r * 0.22f, 0f, C.BadgeHard.Darken(0.22f));
                    b.SphereSticker(-0.5f, 0.3f, -0.8f, Oval, Oval.Length / 2, r * 0.25f, 0.6f, C.BadgeHard.Lighten(0.18f));
                }
            }

            // ---- What cracks: clay, wood ----

            /// <summary>A terracotta flower pot (Sprig): a thick rim, soil, a green sprout; a zig-zag crack once cracked.</summary>
            private void Pot(VolumeBrush b, bool front, bool cracked)
            {
                float h = b.Height / 2f, r = b.Radius(h);
                if (front == b.Visible(3))
                {
                    Sprout(b, 0f, h, 0f, h + 0.24f);
                }

                if (!front)
                {
                    return;
                }

                b.Band(h - (b.Height * 0.22f), h, Clay.Lighten(0.12f));
                b.Band(h - (b.Height * 0.24f), h - (b.Height * 0.22f), Clay.Darken(0.35f));
                b.CapRing(true, r * 0.93f, 0.03f, Clay.Darken(0.2f));
                b.CapDisc(true, r * 0.25f, r * 0.2f, r * 0.1f, Soil.Lighten(0.12f));
                if (cracked)
                {
                    SideCrack(b, h - (b.Height * 0.22f), -h * 0.55f, Clay.Darken(0.6f));
                }
            }

            /// <summary>A sprout from (x, y, z) up to <paramref name="top"/>: a stalk and two leaves.</summary>
            private void Sprout(VolumeBrush b, float x, float y, float z, float top)
            {
                b.Line(x, y, z, x, top, z, 0.05f, C.GardenLeafLine);
                b.Line(x, y, z, x, top, z, 0.028f, C.GardenLeaf2);
                Leaf(b, x, top, z, -1f, 0.1f, C.GardenLeaf1);
                Leaf(b, x, top + 0.03f, z, 1f, 0.1f, C.GardenLeaf2);
            }

            /// <summary>A zig-zag crack down a round side's front from y0 to y1.</summary>
            private static void SideCrack(VolumeBrush b, float y0, float y1, Rgba color)
            {
                float a = VolumeBrush.Front - 0.1f;
                const int steps = 5;
                for (int i = 0; i < steps; i++)
                {
                    float t0 = i / (float)steps, t1 = (i + 1) / (float)steps;
                    float a0 = a + ((i & 1) == 0 ? -0.18f : 0.18f), a1 = a + ((i & 1) == 0 ? 0.18f : -0.18f);
                    b.SideLine(a0, y0 + ((y1 - y0) * t0), a1, y0 + ((y1 - y0) * t1), 0.035f, color);
                }
            }

            /// <summary>A round honey pot (Bloom) of amber clay: honey over its top running down in drips, a rope round its middle, a dipper; a crack once cracked.</summary>
            private void HoneyPot(VolumeBrush b, bool front, bool cracked)
            {
                float r = b.Radius(0f);
                bool topSeen = b.Facing(0f, 1f, 0f) || b.Upright > 0.3f;
                if (front == topSeen)
                {
                    b.Line(-0.04f, r * 0.8f, 0f, r * 0.42f, r + 0.22f, 0.06f, 0.07f, C.WoodLine);
                    b.Line(-0.04f, r * 0.8f, 0f, r * 0.42f, r + 0.22f, 0.06f, 0.045f, C.WoodMid);
                    b.Disc(r * 0.44f, r + 0.24f, 0.06f, 0f, 0f, -1f, 0.05f, C.WoodLine);
                }

                if (!front)
                {
                    return;
                }

                b.SphereCircle(0f, 1f, 0f, -0.02f, 0.075f, Rope.Darken(0.35f));
                b.SphereCircle(0f, 1f, 0f, -0.02f, 0.05f, Rope);
                b.SphereCap(0f, 1f, 0f, 0.6f, HoneyEdge);
                b.SphereCap(0f, 1f, 0f, 0.64f, Honey);
                for (int i = 0; i < 5; i++)
                {
                    // Drips: down from the honey's edge on the side facing the viewer, each ending in a drop.
                    float a = (float)(-Math.PI / 2.0) + ((i - 2) * 0.42f);
                    float length = 0.18f + (0.1f * ((i * 7) % 3));
                    float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
                    int n = 0;
                    for (int k = 0; k <= 4; k++)
                    {
                        float lat = 0.64f - (length * k / 4f);
                        float side = (float)Math.Sqrt(Math.Max(0f, 1f - (lat * lat)));
                        Set3(_path, n++, side * c, lat, side * s);
                    }

                    b.SpherePath(_path, n, 0.07f, Honey);
                    float end = 0.64f - length, sideEnd = (float)Math.Sqrt(Math.Max(0f, 1f - (end * end)));
                    b.SphereSticker(sideEnd * c, end, sideEnd * s, Circle, Circle.Length / 2, 0.045f, 0f, Honey);
                }

                b.SphereSticker(0f, 1f, 0f, Oval, Oval.Length / 2, r * 0.32f, 0f, HoneyEdge.Darken(0.2f));
                b.SphereSticker(-0.45f, 0.55f, -0.7f, Oval, Oval.Length / 2, r * 0.12f, 0.5f, Rgba.White.WithAlpha(0.7f));
                if (cracked)
                {
                    int n = 0;
                    for (int k = 0; k <= 6; k++)
                    {
                        float lat = 0.2f - (k * 0.12f), lon = (float)(-Math.PI / 2.0) + 0.25f + ((k & 1) == 0 ? -0.12f : 0.12f);
                        float side = (float)Math.Sqrt(Math.Max(0f, 1f - (lat * lat)));
                        Set3(_path, n++, side * (float)Math.Cos(lon), lat, side * (float)Math.Sin(lon));
                    }

                    b.SpherePath(_path, n, 0.035f, Amber.Darken(0.6f));
                }
            }

            /// <summary>An apple crate (Twig): slats between corner posts on each side, apples inside; once cracked its front's middle slat is gone.</summary>
            private void Crate(VolumeBrush b, bool cracked)
            {
                Rgba slat = C.WoodMid, post = C.WoodEdge;
                for (int f = 0; f < 6; f++)
                {
                    if (!b.Visible(f))
                    {
                        continue;
                    }

                    (float hu, float hv) = b.FaceSize(f);
                    if (f == 2)
                    {
                        // The bottom: three boards across it.
                        float board = ((2f * hv) - 0.12f) / 3f;
                        for (int i = 0; i < 3; i++)
                        {
                            float v0 = -hv + 0.03f + (i * (board + 0.03f));
                            b.FaceRect(2, -hu + 0.03f, v0, hu - 0.03f, v0 + board, slat.Darken(0.06f));
                            b.FaceDisc(2, -hu + 0.1f, v0 + (board / 2f), 0.022f, C.WoodDarkLine);
                            b.FaceDisc(2, hu - 0.1f, v0 + (board / 2f), 0.022f, C.WoodDarkLine);
                        }

                        continue;
                    }

                    if (f == 3)
                    {
                        // The open top: apples inside, the rim round it.
                        b.FaceDisc(3, -hu * 0.35f, -hv * 0.1f, 0.2f, C.BadgeHard.Darken(0.1f));
                        b.FaceDisc(3, hu * 0.3f, hv * 0.25f, 0.2f, C.BadgeHard.Darken(0.2f));
                        b.FaceDisc(3, hu * 0.25f, -hv * 0.35f, 0.18f, C.BadgeHard);
                        b.FaceDisc(3, -hu * 0.42f, -hv * 0.2f, 0.06f, Rgba.White.WithAlpha(0.55f));
                        float rim = 0.09f;
                        b.FaceRect(3, -hu, -hv, hu, -hv + rim, slat);
                        b.FaceRect(3, -hu, hv - rim, hu, hv, slat);
                        b.FaceRect(3, -hu, -hv, -hu + rim, hv, slat);
                        b.FaceRect(3, hu - rim, -hv, hu, hv, slat);
                        continue;
                    }

                    float postW = 0.12f, gap = 0.06f, slatH = ((2f * hv) - (4f * gap)) / 3f;
                    for (int i = 0; i < 3; i++)
                    {
                        float v0 = -hv + gap + (i * (slatH + gap)), v1 = v0 + slatH;
                        if (cracked && f == 4 && i == 1)
                        {
                            // Knocked out: the apples inside show, splintered stubs at the posts.
                            b.FaceDisc(4, -hu * 0.25f, (v0 + v1) / 2f, slatH * 0.45f, C.BadgeHard.Darken(0.15f));
                            b.FaceDisc(4, hu * 0.22f, (v0 + v1) / 2f, slatH * 0.42f, C.BadgeHard);
                            b.FaceRect(4, -hu + postW, v0 + (slatH * 0.2f), -hu + postW + 0.1f, v1 - (slatH * 0.1f), slat.Darken(0.08f));
                            b.FaceRect(4, hu - postW - 0.08f, v0, hu - postW, v1 - (slatH * 0.3f), slat.Darken(0.08f));
                            continue;
                        }

                        b.FaceRect(f, -hu + postW, v0, hu - postW, v1, slat);
                        b.FaceLine(f, -hu + postW, v0 + 0.01f, hu - postW, v0 + 0.01f, 0.02f, C.WoodEdge.Darken(0.1f));
                        b.FaceLine(f, -hu * 0.4f, (v0 + v1) / 2f, -hu * 0.05f, (v0 + v1) / 2f, 0.012f, C.WoodGrain);
                        b.FaceLine(f, hu * 0.15f, ((v0 + v1) / 2f) + 0.02f, hu * 0.5f, ((v0 + v1) / 2f) + 0.02f, 0.012f, C.WoodGrain);
                    }

                    b.FaceRect(f, -hu, -hv, -hu + postW, hv, post);
                    b.FaceRect(f, hu - postW, -hv, hu, hv, post);
                    b.FaceDisc(f, -hu + (postW / 2f), hv - 0.12f, 0.022f, C.WoodDarkLine);
                    b.FaceDisc(f, hu - (postW / 2f), hv - 0.12f, 0.022f, C.WoodDarkLine);
                    b.FaceDisc(f, -hu + (postW / 2f), -hv + 0.12f, 0.022f, C.WoodDarkLine);
                    b.FaceDisc(f, hu - (postW / 2f), -hv + 0.12f, 0.022f, C.WoodDarkLine);
                }
            }

            /// <summary>A long wooden board (Twig): grain along its top, a nail near each end; a crack across its middle once cracked.</summary>
            private static void Plank(VolumeBrush b, bool cracked)
            {
                (float hu, float hv) = b.FaceSize(3);
                for (int face = 2; face <= 3; face++)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        float v = -hv * 0.55f + (i * hv * 0.55f);
                        float shift = ((i * 37) % 5) * 0.08f;
                        b.FaceLine(face, -hu + 0.15f + shift, v, -hu + (hu * 0.8f) + shift, v, 0.016f, C.WoodGrain);
                        b.FaceLine(face, hu * 0.1f + shift, v + (hv * 0.15f), hu - 0.2f, v + (hv * 0.15f), 0.016f, C.WoodGrain);
                    }

                    for (int s = -1; s <= 1; s += 2)
                    {
                        b.FaceDisc(face, s * (hu - 0.14f), 0f, 0.035f, C.WoodDarkLine);
                        b.FaceDisc(face, (s * (hu - 0.14f)) - 0.01f, 0.01f, 0.014f, C.MedalSilver);
                    }
                }

                (float fu, float fv) = b.FaceSize(4);
                b.FaceLine(4, -fu + 0.05f, fv - 0.02f, fu - 0.05f, fv - 0.02f, 0.02f, C.WoodLight);
                if (cracked)
                {
                    float x = hu * 0.08f;
                    b.FaceLine(3, x - 0.05f, -hv, x + 0.05f, -hv * 0.3f, 0.03f, C.WoodDarkLine);
                    b.FaceLine(3, x + 0.05f, -hv * 0.3f, x - 0.04f, hv * 0.3f, 0.03f, C.WoodDarkLine);
                    b.FaceLine(3, x - 0.04f, hv * 0.3f, x + 0.04f, hv, 0.03f, C.WoodDarkLine);
                    b.FaceLine(4, x - 0.03f, fv, x + 0.03f, -fv * 0.2f, 0.03f, C.WoodDarkLine);
                }
            }

            /// <summary>A wooden birdhouse (Twig): boards, a round hole with a perch and a little blue bird; once cracked the bird is gone and the roof cracked.</summary>
            private void Birdhouse(VolumeBrush b, int part, bool front, bool cracked)
            {
                if (part == 1)
                {
                    if (!front)
                    {
                        return;
                    }

                    // The roof's shingles: lines along each slope that shows.
                    float hx = b.Width / 2f, hy = b.Height / 2f, hz = b.Depth / 2f;
                    for (int side = 0; side < 2; side++)
                    {
                        if (!b.Visible(2 + side))
                        {
                            continue;
                        }

                        float sign = side == 0 ? -1f : 1f;
                        for (int k = 1; k <= 2; k++)
                        {
                            float t = k / 3f, x = sign * hx * (1f - t), y = -hy + (2f * hy * t);
                            b.Line(x, y + 0.01f, -hz, x, y + 0.01f, hz, 0.022f, RoofWood.Darken(0.3f));
                        }

                        if (cracked && side == 1)
                        {
                            b.Line(hx * 0.6f, -hy * 0.6f, -hz * 0.3f, hx * 0.35f, -hy * 0.1f, hz * 0.05f, 0.03f, C.WoodDarkLine);
                            b.Line(hx * 0.35f, -hy * 0.1f, hz * 0.05f, hx * 0.15f, hy * 0.5f, -hz * 0.2f, 0.03f, C.WoodDarkLine);
                        }
                    }

                    return;
                }

                (float hu, float hv) = b.FaceSize(4);
                float hole = Math.Min(hu, hv) * 0.36f, holeV = hv * 0.18f;
                if (front == b.Visible(4))
                {
                    // The perch under the hole: a dowel out of the front, its round end toward the viewer.
                    float hz = b.Depth / 2f, y = holeV - hole - 0.07f;
                    b.Line(0f, y, -hz, 0f, y, -hz - 0.12f, 0.075f, C.WoodLine);
                    b.Line(0f, y, -hz, 0f, y, -hz - 0.12f, 0.045f, C.WoodMid);
                    b.Disc(0f, y, -hz - 0.12f, 0f, 0f, -1f, 0.03f, C.WoodLight);
                }

                if (!front)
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
                        b.FaceLine(f, k * fu * 0.34f, -fv * 0.95f, k * fu * 0.34f, fv * 0.95f, 0.014f, C.WoodGrain);
                    }
                }

                b.FaceDisc(4, 0f, holeV, hole + 0.025f, C.WoodLine);
                b.FaceDisc(4, 0f, holeV, hole, C.WoodDarkLine);
                if (!cracked)
                {
                    // The little blue bird peeking out.
                    b.FaceDisc(4, 0f, holeV - (hole * 0.2f), hole * 0.72f, C.ButtonBlue);
                    b.FaceDisc(4, -hole * 0.25f, holeV, hole * 0.16f, Rgba.White);
                    b.FaceDisc(4, -hole * 0.22f, holeV, hole * 0.08f, C.InkBrown);
                    b.Face(4, Square, 4, hole * 0.15f, holeV - (hole * 0.15f), hole * 0.11f, 0.785f, C.ButtonOrange);
                }
            }

            /// <summary>A small keg of acorns (Twig): staves, two rope hoops, lids with a ring and an acorn burnt in; once cracked its upper hoop has sprung.</summary>
            private void Keg(VolumeBrush b, bool cracked)
            {
                float h = b.Height / 2f, r = b.Radius(0f);
                for (int k = 0; k < 12; k++)
                {
                    float a = (k + 0.5f) * 2f * (float)Math.PI / 12f;
                    b.SideLine(a, -h, a, h, 0.016f, C.WoodLine.WithAlpha(0.7f));
                }

                for (int hoop = 0; hoop < 2; hoop++)
                {
                    float y = hoop == 0 ? -h * 0.62f : h * 0.62f;
                    if (cracked && hoop == 1)
                    {
                        continue;
                    }

                    b.Band(y - 0.065f, y + 0.065f, C.WoodLine);
                    b.Band(y - 0.05f, y + 0.05f, Rope);
                    b.Band(y - 0.008f, y + 0.008f, Rope.Darken(0.2f));
                }

                for (int c = 0; c < 2; c++)
                {
                    bool top = c == 1;
                    b.CapRing(top, r * 0.84f, 0.03f, C.WoodLine);
                    for (int i = -1; i <= 1; i += 2)
                    {
                        Chord(b, top, r * 0.84f, i * r * 0.28f, 0.008f, C.WoodLine.WithAlpha(0.6f), across: false);
                    }

                    // The acorn burnt in, upright on the page.
                    float turn = b.CapTurn, ux = -(float)Math.Sin(turn), uz = (float)Math.Cos(turn);
                    b.Cap(top, AcornNutShape, AcornNutShape.Length / 2, -ux * r * 0.05f, -uz * r * 0.05f, r * 0.17f, turn, C.WoodDark);
                    b.Cap(top, AcornCapShape, AcornCapShape.Length / 2, ux * r * 0.1f, uz * r * 0.1f, r * 0.2f, turn, C.WoodDarkLine);
                }

                if (cracked)
                {
                    // The sprung hoop hangs loose down the front, acorns spilling.
                    b.SideLine(VolumeBrush.Front - 0.6f, h * 0.62f, VolumeBrush.Front + 0.1f, h * 0.2f, 0.05f, Rope);
                    b.SideLine(VolumeBrush.Front + 0.1f, h * 0.2f, VolumeBrush.Front + 0.35f, h * 0.45f, 0.05f, Rope);
                    SideCrack(b, h * 0.9f, h * 0.1f, C.WoodDarkLine);
                    b.Sticker(VolumeBrush.Front + 0.45f, h * 0.7f, Circle, Circle.Length / 2, 0.06f, 0f, AcornBrown);
                    b.Sticker(VolumeBrush.Front + 0.45f, h * 0.7f + 0.05f, Oval, Oval.Length / 2, 0.06f, 0f, C.WoodDark);
                }
            }

            /// <summary>A tin can of peas: rims and ribs, a green label with peas on a cream oval; a dent for each strike.</summary>
            private void Can(VolumeBrush b, int struck)
            {
                float h = b.Height / 2f, r = b.Radius(0f);
                b.Band(h - 0.045f, h, Tin.Lighten(0.2f));
                b.Band(-h, -h + 0.045f, Tin.Lighten(0.2f));
                b.Band(h - 0.1f, h - 0.085f, TinDark);
                b.Band(-h + 0.085f, -h + 0.1f, TinDark);
                b.Band(-h * 0.62f, h * 0.62f, C.GardenLeaf3);
                b.Band(h * 0.6f, h * 0.64f, C.GardenLeafLine);
                b.Band(-h * 0.64f, -h * 0.6f, C.GardenLeafLine);
                b.Sticker(VolumeBrush.Front, 0f, Oval, Oval.Length / 2, r * 0.6f, 0f, C.CreamTop);
                for (int i = -1; i <= 1; i++)
                {
                    b.Sticker(VolumeBrush.Front + (i * 0.32f), 0f, Circle, Circle.Length / 2, r * 0.13f, 0f, C.GardenLeafLine);
                    b.Sticker(VolumeBrush.Front + (i * 0.32f), 0f, Circle, Circle.Length / 2, r * 0.1f, 0f, C.GardenLeaf2);
                }

                for (int c = 0; c < 2; c++)
                {
                    b.CapRing(c == 1, r * 0.86f, 0.02f, TinDark);
                    b.CapRing(c == 1, r * 0.55f, 0.012f, TinDark.WithAlpha(0.6f));
                }

                Dents(b, struck, h);
            }

            /// <summary>A dent for each time the acorn struck tin (at most three), at fixed spots round the front.</summary>
            private static void Dents(VolumeBrush b, int struck, float h)
            {
                for (int i = 0; i < Math.Min(3, struck); i++)
                {
                    float a = VolumeBrush.Front + (i == 0 ? -0.35f : i == 1 ? 0.4f : 0.05f), y = h * (i == 0 ? 0.25f : i == 1 ? -0.3f : 0.5f);
                    b.Sticker(a, y, Oval, Oval.Length / 2, 0.08f, 0.4f * i, TinDark.Darken(0.1f).WithAlpha(0.8f));
                    b.Sticker(a + 0.05f, y - 0.015f, Oval, Oval.Length / 2, 0.05f, 0.4f * i, Rgba.White.WithAlpha(0.45f));
                }
            }

            /// <summary>A blue tin watering can (Drop): a handle arcing over its body, a white drop on its side, its spout's rose; a dent for each strike.</summary>
            private void WateringCan(VolumeBrush b, int part, bool front, int struck)
            {
                float h = b.Height / 2f, r = b.Radius(0f);
                if (part == 1)
                {
                    if (!front)
                    {
                        return;
                    }

                    // The rose at the spout's end (its frame runs along the spout).
                    float end = b.Width / 2f;
                    b.Disc(end + 0.02f, 0f, 0f, 1f, 0f, 0f, 0.1f, CanBlue.Darken(0.5f));
                    b.Disc(end + 0.03f, 0f, 0f, 1f, 0f, 0f, 0.08f, CanBlue.Lighten(0.2f));
                    b.Disc(end + 0.04f, 0f, 0f, 1f, 0f, 0f, 0.03f, CanBlue.Darken(0.3f));
                    return;
                }

                if (front)
                {
                    b.Band(h - 0.06f, h, CanBlue.Lighten(0.2f));
                    b.CapDisc(true, -r * 0.15f, r * 0.15f, r * 0.42f, CanBlue.Darken(0.55f));
                    b.Sticker(VolumeBrush.Front, -h * 0.05f, DropShape, DropShape.Length / 2, r * 0.32f, 0f, Rgba.White.WithAlpha(0.92f));
                    Dents(b, struck, h);
                }

                // The handle over the top, from its left to the spout's side: over the body while its top shows, else behind it.
                if (front == (b.Visible(3) || b.Upright > 0.3f))
                {
                    int n = 0;
                    for (int i = 0; i <= 8; i++)
                    {
                        double t = i / 8.0;
                        float x = -r * 0.82f + ((float)t * r * 1.5f);
                        float y = h - 0.02f + (0.26f * (float)Math.Sin(t * Math.PI));
                        Set3(_path, n++, x, y, 0f);
                    }

                    b.Line(_path, n, 0.11f, CanBlue.Darken(0.5f));
                    b.Line(_path, n, 0.065f, CanBlue);
                }
            }

            /// <summary>A bright rubber ball (Drop): blue over yellow, a white seam; a squash line once struck.</summary>
            private static void Ball(VolumeBrush b, int struck)
            {
                b.SphereCap(0f, -1f, 0f, 0f, C.MedalGold);
                b.SphereCircle(0f, 1f, 0f, 0f, 0.06f, Rgba.White);
                b.SphereSticker(-0.4f, 0.55f, -0.75f, Flower, Flower.Length / 2, 0.06f, 0f, Rgba.White.WithAlpha(0.8f));
                if (struck > 0)
                {
                    b.SphereCircle(0.3f, 0.2f, -1f, 0.82f, 0.025f, C.ButtonBlue.Darken(0.45f).WithAlpha(0.6f));
                }
            }

            /// <summary>A pink ball of yarn (Bloom): strands wound three ways round it, a loose end curling out.</summary>
            private void Yarn(VolumeBrush b, bool front)
            {
                float r = b.Radius(0f);
                bool endSeen = b.Facing(1f, -0.3f, -0.4f);
                if (front == endSeen)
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

                    b.Line(_path, n, 0.05f, C.LotusLine.Darken(0.25f));
                    b.Line(_path, n, 0.03f, YarnPink);
                }

                if (!front)
                {
                    return;
                }

                Rgba strand = C.LotusLine, light = C.LotusTip.WithAlpha(0.75f);
                for (int k = -2; k <= 2; k++)
                {
                    b.SphereCircle(1f, 0.35f, 0.2f, k * 0.28f, 0.024f, strand);
                    b.SphereCircle(-0.35f, 1f, 0.45f, k * 0.3f, 0.022f, k == 0 ? light : strand);
                }

                for (int k = -1; k <= 1; k++)
                {
                    b.SphereCircle(0.2f, -0.5f, 1f, 0.15f + (k * 0.25f), 0.02f, light);
                }
            }

            /// <summary>A yellow rubber boot (Drop): a cuff and the dark opening at its top, a dark sole, a blue drop, a round toe cap; a squash line once struck.</summary>
            private static void Boot(VolumeBrush b, int part, int struck)
            {
                if (part == 2)
                {
                    BootToe(b);
                    return;
                }

                for (int f = 0; f < 6; f++)
                {
                    if (f == 2 || f == 3 || !b.Visible(f))
                    {
                        continue;
                    }

                    (float hu, float hv) = b.FaceSize(f);
                    b.FaceRect(f, -hu, -hv, hu, -hv + 0.08f, C.WoodDark);
                    b.FaceLine(f, -hu, -hv + 0.08f, hu, -hv + 0.08f, 0.015f, BootEdge);
                    if (part == 0)
                    {
                        b.FaceRect(f, -hu, hv - 0.13f, hu, hv, BootYellow.Lighten(0.32f));
                        b.FaceLine(f, -hu, hv - 0.13f, hu, hv - 0.13f, 0.015f, BootEdge.WithAlpha(0.7f));
                    }
                }

                if (part == 0)
                {
                    (float tu, float tv) = b.FaceSize(3);
                    b.FaceRect(3, -tu + 0.05f, -tv + 0.05f, tu - 0.05f, tv - 0.05f, Soil);
                    (float fu, float fv) = b.FaceSize(4);
                    b.Face(4, DropShape, DropShape.Length / 2, fu * 0.05f, fv * 0.05f, 0.1f, 0f, C.ButtonBlue);
                    if (struck > 0)
                    {
                        b.FaceLine(4, -fu * 0.6f, -fv * 0.3f, fu * 0.5f, -fv * 0.36f, 0.025f, BootEdge.WithAlpha(0.55f));
                    }
                }
            }

            /// <summary>The boot's round rubber toe cap: the dark sole running on under it, a thin edge over the sole, its gloss.</summary>
            private static void BootToe(VolumeBrush b)
            {
                // The sole is 0.08 cells deep on the foot's faces: the cap's part below that line is the sole.
                float r = b.Radius(0f), sole = Math.Max(0f, Math.Min(0.95f, (r - 0.08f) / r));
                b.SphereCap(0f, -1f, 0f, sole, C.WoodDark);
                b.SphereCircle(0f, -1f, 0f, sole, 0.015f, BootEdge);
            }

            // ---- Stone and brick ----

            /// <summary>
            /// The flecks on a stone, as directions from its middle in its frame and a size (a share of its width): darker grains
            /// and pale specks scattered over it; and the moss tufts on a big one's top.
            /// </summary>
            private static readonly (float X, float Y, float Z, float Size, bool Light)[] Flecks =
            {
                (-0.35f, 0.25f, -0.9f, 0.05f, false), (0.42f, -0.1f, -0.85f, 0.04f, false), (0.05f, -0.45f, -0.88f, 0.035f, true),
                (-0.7f, -0.2f, -0.6f, 0.035f, false), (0.75f, 0.3f, -0.55f, 0.04f, true), (0.2f, 0.75f, -0.5f, 0.03f, false),
                (-0.25f, 0.9f, 0.3f, 0.04f, true), (0.6f, 0.1f, 0.75f, 0.04f, false), (-0.6f, -0.3f, 0.7f, 0.035f, true),
                (0.1f, -0.95f, 0.2f, 0.04f, false),
            };

            private static readonly (float X, float Y, float Z, float Size)[] MossTufts =
            {
                (-0.15f, 1f, 0.1f, 0.16f), (0.25f, 0.95f, -0.25f, 0.11f), (-0.4f, 0.85f, -0.3f, 0.09f), (0.35f, 0.9f, 0.35f, 0.1f),
            };

            /// <summary>
            /// A grey river stone: darker grains and pale specks over it, a big one with tufts of moss over its top. Each mark sits
            /// a little inside the rock's facets (they are jittered inward up to a tenth) and shows only where it faces the viewer.
            /// </summary>
            private static void Stone(VolumeBrush b)
            {
                float hx = b.Width / 2f, hy = b.Height / 2f, hz = b.Depth / 2f;
                foreach ((float x, float y, float z, float size, bool light) in Flecks)
                {
                    StoneMark(b, hx, hy, hz, x, y, z, size * b.Width, light ? RiverStoneTop.Lighten(0.25f) : RiverStoneEdge.WithAlpha(0.55f));
                }

                if (b.Width >= PhysicsVolumes.BigStone - 0.01f)
                {
                    foreach ((float x, float y, float z, float size) in MossTufts)
                    {
                        StoneMark(b, hx, hy, hz, x, y, z, size * b.Width, Moss);
                    }
                }
            }

            /// <summary>A round mark on a rock's surface in the direction (x, y, z) of its frame, lying flat on it.</summary>
            private static void StoneMark(VolumeBrush b, float hx, float hy, float hz, float x, float y, float z, float radius, Rgba color)
            {
                float length = (float)Math.Sqrt((x * x) + (y * y) + (z * z));
                float dx = x / length, dy = y / length, dz = z / length;
                float nx = dx / hx, ny = dy / hy, nz = dz / hz;
                if (!b.Facing(nx, ny, nz))
                {
                    return;
                }

                const float Inside = 0.88f;
                b.Disc(dx * hx * Inside, dy * hy * Inside, dz * hz * Inside, nx, ny, nz, radius, color);
            }

            /// <summary>
            /// A brick (of the pot's clay): a mortar-coloured bevel round each face just inside its edges, a few pits; after its
            /// first hit a crack round its middle, across its faces.
            /// </summary>
            private static void Brick(VolumeBrush b, bool cracked)
            {
                Rgba pit = BrickRed.Darken(0.35f);
                for (int f = 0; f < 6; f++)
                {
                    if (!b.Visible(f))
                    {
                        continue;
                    }

                    (float hu, float hv) = b.FaceSize(f);
                    float inset = Math.Min(0.03f, Math.Min(hu, hv) * 0.25f), line = 0.026f;
                    float u0 = -hu + inset, u1 = hu - inset, v0 = -hv + inset, v1 = hv - inset;
                    b.FaceLine(f, u0, v1, u1, v1, line, Mortar);
                    b.FaceLine(f, u0, v0, u1, v0, line, Mortar.Darken(0.12f));
                    b.FaceLine(f, u0, v0, u0, v1, line, Mortar);
                    b.FaceLine(f, u1, v0, u1, v1, line, Mortar.Darken(0.12f));
                    b.FaceDisc(f, -hu * 0.55f, hv * 0.25f, 0.016f, pit);
                    b.FaceDisc(f, hu * 0.3f, -hv * 0.3f, 0.014f, pit);
                    b.FaceDisc(f, hu * 0.62f, hv * 0.35f, 0.012f, pit);
                    if (cracked && f >= 2)
                    {
                        // A zig-zag across the face near the brick's middle: its long faces and its top and foot run along x
                        // (u), so the crack rings the brick.
                        float u = hu * 0.08f;
                        b.FaceLine(f, u - 0.03f, -hv, u + 0.03f, -hv * 0.3f, 0.032f, BrickEdge);
                        b.FaceLine(f, u + 0.03f, -hv * 0.3f, u - 0.025f, hv * 0.35f, 0.032f, BrickEdge);
                        b.FaceLine(f, u - 0.025f, hv * 0.35f, u + 0.02f, hv, 0.032f, BrickEdge);
                    }
                }
            }

            /// <summary>The scaffolding: the garden wall's sandstone, moss over its top hanging over its sides, joints and speckles.</summary>
            private void Masonry(VolumeBrush b, bool post)
            {
                for (int f = 0; f < 6; f++)
                {
                    if (f == 3 || !b.Visible(f))
                    {
                        continue;
                    }

                    (float hu, float hv) = b.FaceSize(f);
                    if (f == 2)
                    {
                        // The underside: speckles and a joint, no moss.
                        b.FaceDisc(2, -hu * 0.4f, hv * 0.3f, 0.03f, C.StoneLine.WithAlpha(0.35f));
                        b.FaceDisc(2, hu * 0.3f, -hv * 0.2f, 0.025f, C.StoneLine.WithAlpha(0.35f));
                        b.FaceLine(2, hu * 0.1f, -hv * 0.85f, hu * 0.1f, hv * 0.85f, 0.02f, C.StoneLine.WithAlpha(0.4f));
                        continue;
                    }

                    if (post)
                    {
                        for (float v = -hv + 0.5f; v < hv - 0.25f; v += 0.5f)
                        {
                            b.FaceLine(f, -hu * 0.82f, v, hu * 0.82f, v, 0.02f, C.StoneLine.WithAlpha(0.45f));
                        }
                    }
                    else
                    {
                        for (float u = -hu + 1f; u < hu - 0.25f; u += 1f)
                        {
                            b.FaceLine(f, u, -hv * 0.8f, u, hv * 0.5f, 0.02f, C.StoneLine.WithAlpha(0.45f));
                        }
                    }

                    for (int i = 0; i < 3; i++)
                    {
                        float u = -hu + ((0.3f + (0.27f * i)) * 2f * hu), v = -hv * (0.2f + (0.2f * (i % 2)));
                        b.FaceDisc(f, u, v, 0.022f, C.StoneLip);
                    }

                    b.FaceLine(f, -hu, -hv + 0.02f, hu, -hv + 0.02f, 0.03f, C.StoneLip);
                    MossFringe(b, f, hu, hv);
                }

                if (b.Visible(3))
                {
                    (float tu, float tv) = b.FaceSize(3);
                    b.FaceDisc(3, -tu * 0.4f, tv * 0.2f, Math.Min(tu, tv) * 0.35f, Moss.Lighten(0.15f));
                    b.FaceDisc(3, tu * 0.45f, -tv * 0.25f, Math.Min(tu, tv) * 0.25f, Moss.Lighten(0.15f));
                }
            }

            /// <summary>The most scallops a moss fringe takes (a longer face takes wider ones): the shape's buffer holds them all.</summary>
            private const int MossScallops = 40;

            /// <summary>Moss hanging over a face's top edge in soft scallops, about 0.22 cells each, all the way along it.</summary>
            private void MossFringe(VolumeBrush b, int face, float hu, float hv)
            {
                int scallops = Math.Min(MossScallops, Math.Max(2, (int)Math.Round(hu * 2f / 0.22f)));
                int n = 0;
                Set(_shape, n++, -hu, hv);
                Set(_shape, n++, hu, hv);
                for (int i = scallops * 2; i >= 0; i--)
                {
                    float u = -hu + (hu * i / scallops);
                    float drop = (i & 1) == 0 ? 0.05f : 0.1f + (0.03f * ((i * 5) % 3));
                    Set(_shape, n++, u, hv - drop);
                }

                b.Face(face, _shape, n, 0f, 0f, 1f, 0f, Moss);
            }

            // ---- The table ----

            /// <summary>The table's top: boards along it with seams and grain, a nail at their ends, a light front edge.</summary>
            private static void TableBoards(VolumeBrush b)
            {
                (float hu, float hv) = b.FaceSize(3);
                const int boards = 4;
                float board = 2f * hv / boards;
                for (int i = 1; i < boards; i++)
                {
                    float v = -hv + (i * board);
                    b.FaceLine(3, -hu + 0.04f, v, hu - 0.04f, v, 0.025f, C.WoodGrain);
                }

                for (int i = 0; i < boards; i++)
                {
                    float v = -hv + ((i + 0.5f) * board);
                    for (float u = -hu + 0.6f + (0.9f * (i % 2)); u < hu - 1.4f; u += 2.2f)
                    {
                        b.FaceLine(3, u, v + (board * 0.12f), u + 0.9f, v + (board * 0.12f), 0.014f, C.WoodGrain.WithAlpha(0.6f));
                    }

                    b.FaceDisc(3, -hu + 0.16f, v, 0.03f, C.WoodLine);
                    b.FaceDisc(3, hu - 0.16f, v, 0.03f, C.WoodLine);
                }

                (float fu, float fv) = b.FaceSize(4);
                b.FaceLine(4, -fu + 0.03f, fv - 0.03f, fu - 0.03f, fv - 0.03f, 0.03f, C.WoodLight);
                b.FaceLine(4, -fu + 0.03f, -fv + 0.03f, fu - 0.03f, -fv + 0.03f, 0.025f, C.WoodLine.WithAlpha(0.6f));
            }

            private static void Set(float[] points, int index, float x, float y)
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
