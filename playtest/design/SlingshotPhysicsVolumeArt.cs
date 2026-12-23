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
        /// <summary>The free solids' tags: the table's top (it catches the blob shadows), its apron and legs, the acorn.</summary>
        public const int TableTop = SlingshotFormsBoards.TopTag, TableApron = 2, TableLeg = SlingshotFormsBoards.LegTag, Acorn = 4;

        /// <summary>The table's legs and apron (cells), the legs set in from the ends and the edges.</summary>
        public const float LegSize = 0.3f, LegInsetX = 0.42f, LegInsetZ = 0.3f, ApronHeight = 0.22f;

        /// <summary>The look every renderer of the page shares (it keeps no state).</summary>
        public static readonly IVolumeLook Look = new Recipes();

        /// <summary>A renderer with this look; keep one per page and reuse it every frame.</summary>
        public static VolumeRenderer NewRenderer(bool sun = true) => new VolumeRenderer(Look) { Sun = sun };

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
            var thing = new VolumeItem(VolumeItem.NoKind, x, y, z, InProfile(turn), alpha: alpha, design: SlingshotFormsYard.Acorn, moving: true);
            r.AddForm(thing, new PhysicsPart(PhysicsPartShape.Sphere, 0f, 0f, 0f, size, size, size), size, Acorn);
        }

        /// <summary>
        /// The acorn as it turns, always seen from its side: end over end into the scene it would show the cap's or the nut's round end
        /// half the time, a brown ball at the size it has there. Its long axis turns on the page instead, by as much as it tumbles, seen
        /// a little from over its cap, so its cap, its nut and its stalk read at once.
        /// </summary>
        private static PhysicsRotation InProfile(PhysicsRotation turn)
        {
            (float x, float y, float z) = turn.Rotate(0f, 1f, 0f);
            float into = MathF.Atan2(z, y), aside = MathF.Asin(Math.Max(-1f, Math.Min(1f, -x)));
            float page = into + (aside * MathF.Cos(into)), pitch = PhysicsView.Pitch;
            return PhysicsRotation.About(0f, MathF.Sin(pitch), -MathF.Cos(pitch), -page).After(PhysicsRotation.About(1f, 0f, 0f, 0.14f));
        }

        /// <summary>
        /// Builds a table's forms (<see cref="IVolumeForms"/>) on worker threads as it comes on, in the order they are needed: every
        /// thing whole, then as it is after a hit and what it breaks into, then the same of the table after it
        /// (<paramref name="next"/>), so a table's first frame finds its forms made. What only earlier tables wore is let go. A form asked for
        /// meanwhile is waited for or built where it is asked for.
        /// </summary>
        public static System.Threading.Tasks.Task Prepare(IReadOnlyList<VolumeItem> now, Func<IReadOnlyList<VolumeItem>> next, IReadOnlyList<(IReadOnlyList<PhysicsBoard> Boards, int Look)>? tables = null)
        {
            int table = VolumeForms.NewTable();
            return System.Threading.Tasks.Task.Run(() =>
            {
                var few = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Math.Min(3, Environment.ProcessorCount - 1)) };
                foreach ((IReadOnlyList<PhysicsBoard> boards, int look) in tables ?? Array.Empty<(IReadOnlyList<PhysicsBoard>, int)>())
                {
                    SlingshotFormsBoards.Prepare(Look, boards, look);
                }

                for (int t = 0; t < 2; t++)
                {
                    IReadOnlyList<VolumeItem> items = t == 0 ? now : next();
                    System.Threading.Tasks.Parallel.For(0, items.Count, few, i => VolumeForms.Of(Look, items[i].With(0, 0, 0f)));
                    System.Threading.Tasks.Parallel.For(0, items.Count, few, i =>
                    {
                        VolumeItem item = items[i];
                        int damage = PhysicsItems.Of(item.Kind).Breakable ? PhysicsItems.Of(item.Kind).Hits - 1 : 0;
                        VolumeForms.Of(Look, item.With(damage, damage, 0f));
                        SlingshotFormsTable.Prepare(Look, item, damage);
                        SlingshotFormsSet.Prepare(Look, item, damage);
                        SlingshotFormsYard.Prepare(Look, item);
                    });
                }

                VolumeForms.Of(Look, new VolumeItem(VolumeItem.NoKind, 0f, 0f, 0f, PhysicsRotation.Identity, design: SlingshotFormsYard.Acorn));
                VolumeForms.Forget(table);
            });
        }

        /// <summary>
        /// Makes ahead every picture a table's items will ask for (a warming painter's, <see cref="IPictureWarmer"/>: the APK's): its
        /// kinds' sheets, the acorn's, its jars' labels and lids, the soft shadow. A made
        /// picture missing on a device holds the frame until it is made, so the page calls this when a table comes on (it draws
        /// nothing on its own, and builds no form: that is <see cref="Prepare"/>'s, on the workers).
        /// </summary>
        public static void Warm(IPainter p, IReadOnlyList<VolumeItem> items)
        {
            if (!(p is IPictureWarmer warmer) || !warmer.WarmsPictures)
            {
                return;
            }

            warmer.Warm(() =>
            {
                float[] points = { 0f, 0f, 8f, 0f, 0f, 8f }, texels = { 0f, 0f, 0.1f, 0f, 0f, 0.1f };
                var asked = new HashSet<int>();
                void Ask(int id)
                {
                    if (!asked.Add(id))
                    {
                        return;
                    }

                    VolumeTexture texture = SlingshotPhysicsMatcaps.Get(id);
                    p.Triangles(texture.Picture >= 0 ? SlingshotPhysicsSkins.Texture(p, texture.Picture) : MeshTexture.Made(texture.Key, texture.Width, texture.Height, texture.Render!, texture.Repeat), points, texels, new ushort[] { 0, 1, 2 }, 0, 3, 0, 3, 1f);
                }

                for (int i = 0; i < items.Count; i++)
                {
                    VolumeItem item = items[i];
                    Ask((SlingshotFormsSet.Draws(item.Kind) ? SlingshotFormsSet.SheetOf(item.Kind) : SlingshotFormsTable.SheetOf(item.Kind) ?? SlingshotFormsYard.SheetOf(item.Kind)).Texture);
                    if (item.Kind == PhysicsItemKind.Preserve)
                    {
                        Ask(SlingshotPhysicsMatcaps.Picture(SlingshotFormsSet.PictureOf(item)));
                    }

                    if (item.Kind == PhysicsItemKind.Jar)
                    {
                        Ask(SlingshotPhysicsMatcaps.Picture(SlingshotPhysicsSkins.JarPictures(item.Design, 0).Side));
                        Ask(SlingshotPhysicsMatcaps.Picture(SlingshotPhysicsSkins.JarPictures(item.Design, 1).Top));
                    }
                }

                Ask(SlingshotFormsYard.SheetOf(VolumeItem.NoKind).Texture);
                Ask(SlingshotFormsBoards.Sheet.Texture);
                Ask(SlingshotFormsBoards.Earth);
                Ask(VolumeSheet.White.Texture);
                Ask(SlingshotPhysicsMatcaps.Blob(Rgba.White));
                SlingshotPhysicsArt.WarmCrumbs(p);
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
        /// picture's slices are drawn at their turns instead (the blob shadows on its top still are). With <paramref name="only"/> no
        /// other commands of the list than those (their numbers, rising) are painted: a part of the scene (SlingshotPassage.cs).
        /// </summary>
        public static void Paint(IPainter p, VolumeDrawList list, VolumeViewport view, Action<int>? anchor = null, TablePicture? table = null, int[]? only = null)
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

            int sliced = -1, count = only?.Length ?? list.Count;
            for (int c = 0; c < count; c++)
            {
                VolumeCommand command = list[only == null ? c : only[c]];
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
                        c = Mesh(p, list, c, screen, only);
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
                if ((list.Kinds & (1L << k)) != 0)
                {
                    p.Mark(Slot((PhysicsItemKind)k));
                }
            }

            if ((list.Tags & TableTags) != 0)
            {
                p.Mark("ui.minigame.table");
            }

            if ((list.Tags & (1 << Acorn)) != 0)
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

        /// <summary>Whether a mesh goes in one call with the one before it: both carry their colours in their vertices, over one picture.</summary>
        internal static bool Joins(in VolumeCommand before, in VolumeCommand next) =>
            before.Op == VolumeOp.Mesh && next.Op == VolumeOp.Mesh && before.Tinted && next.Tinted && next.Texture == before.Texture && next.Color.Equals(before.Color);

        /// <summary>
        /// One indexed mesh through the painter with its picture: a made light, detail or shadow picture, a form's sheet, or the
        /// owner's. Forms that follow one another over the same sheet (a wall of bricks) go in one call. The last command drawn.
        /// </summary>
        private static int Mesh(IPainter p, VolumeDrawList list, int at, float[] screen, int[]? only)
        {
            VolumeCommand command = list[only == null ? at : only[at]];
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
                for (int n = at + 1; n < (only?.Length ?? list.Count); n++)
                {
                    VolumeCommand next = list[only == null ? n : only[n]];
                    if (next.Op == VolumeOp.Path)
                    {
                        continue;
                    }

                    int shift = next.First - command.First;
                    if (!Joins(command, next) || shift + next.Count > ushort.MaxValue)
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
            >= PhysicsItemKind.Block => "ui.minigame.set",
            _ => "ui.minigame.boulder",
        };

        // ---- The palette (tokens and their mixes) ----
        internal static readonly Rgba Jam = C.LotusFill.Mix(C.BadgeHard, 0.3f);
        internal static readonly Rgba Gingham = C.BadgeHard.Mix(C.LotusFill, 0.35f);
        private static readonly Rgba WoodFront = C.WoodEdge;

        private sealed class Recipes : IVolumeLook, IVolumeForms, IVolumeBreaks
        {
            // The soft shadows: a warm, saturated darkening (the owner's reference), at most 0.38 dark.
            public Rgba Shadow => C.MinigameShadow.WithAlpha(0.38f);

            /// <summary>What a thing is inside when it breaks: the table's things (<see cref="SlingshotFormsTable"/>), the yard's (<see cref="SlingshotFormsYard"/>).</summary>
            public VolumeBreak Break(in VolumeItem item) => SlingshotFormsSet.Draws(item.Kind) ? SlingshotFormsSet.Break(item) : SlingshotFormsTable.Draws(item.Kind) ? SlingshotFormsTable.Break(item) : SlingshotFormsYard.Break(item);

            /// <summary>Every kind is a whole form: the laid table's things and the yard's (with the acorn), each in a file of its own.</summary>
            public long FormKey(in VolumeItem item) => SlingshotFormsBoards.Draws(item) ? SlingshotFormsBoards.Key(item)
                : SlingshotFormsSet.Draws(item.Kind) ? SlingshotFormsSet.Key(item)
                : SlingshotFormsTable.Draws(item.Kind) ? SlingshotFormsTable.Key(item) : SlingshotFormsYard.Key(item);

            public void Form(VolumeModelBuilder m, in VolumeItem item)
            {
                if (SlingshotFormsBoards.Draws(item))
                {
                    SlingshotFormsBoards.Form(m, item);
                }
                else if (SlingshotFormsSet.Draws(item.Kind))
                {
                    SlingshotFormsSet.Build(m, item);
                }
                else if (SlingshotFormsTable.Draws(item.Kind))
                {
                    SlingshotFormsTable.Build(m, item);
                }
                else
                {
                    SlingshotFormsYard.Form(m, item);
                }
            }

            /// <summary>Only what asks a solid's own colour asks this: the items are whole forms.</summary>
            public VolumeSkin Skin(in VolumeItem item, int part) => SlingshotFormsTable.Draws(item.Kind)
                ? VolumeSkin.Of(VolumeFamily.Porcelain, C.CreamTop)
                : VolumeSkin.Of(VolumeFamily.Wood, C.WoodEdge, C.WoodLight, C.WoodDark);

            public void Decorate(VolumeBrush b, in VolumeItem item, int part, VolumeLayer layer)
            {
            }

            public void DecorateSolid(VolumeBrush b, int tag, VolumeLayer layer)
            {
                if (layer == VolumeLayer.Surface && tag == TableTop)
                {
                    TableBoards(b);
                }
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
        }
    }
}
