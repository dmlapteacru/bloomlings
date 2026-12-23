using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// A look that draws items as whole forms (the owner's word of 2026-12-21: "so the objects look more like themselves"): a cup
    /// with a wall and tea in it, a boot with a shaft and a sole, a crate of slats, in place of the item's colliders one to one. The
    /// form is built once for each key (<see cref="Form"/>) and only turned, lit and ordered every frame.
    /// </summary>
    public interface IVolumeForms
    {
        /// <summary>
        /// The key of the item's form (the same key, the same form: its kind, its span, its design, whether it is cracked, one of
        /// a few variants by its id), or −1 when it is drawn from its solids as before.
        /// </summary>
        long FormKey(in VolumeItem item);

        /// <summary>Builds the item's form in its own frame (the colliders': its box's middle at the origin, x right, y up, z away from the viewer).</summary>
        void Form(VolumeModelBuilder m, in VolumeItem item);
    }

    /// <summary>A rectangle of a sheet (texels): what one surface of a form shows. The default is the sheet's plain white, so the paint's colour alone shows.</summary>
    public readonly struct VolumeRegion
    {
        public VolumeRegion(int x, int y, int width, int height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public int X { get; }

        public int Y { get; }

        public int Width { get; }

        public int Height { get; }

        /// <summary>No region: the sheet's white corner.</summary>
        public bool Plain => Width <= 0 || Height <= 0;

        /// <summary>A part of the region, from and to shares of it.</summary>
        public VolumeRegion Part(float x0, float y0, float x1, float y1) =>
            new VolumeRegion(X + (int)Math.Round(Width * x0), Y + (int)Math.Round(Height * y0), Math.Max(1, (int)Math.Round(Width * (x1 - x0))), Math.Max(1, (int)Math.Round(Height * (y1 - y0))));
    }

    /// <summary>
    /// The one picture a form wears (its texture atlas): its size and how it is painted (<see cref="SheetPainter"/>), engine-free,
    /// the same bytes for the same key every time. Keep it in a static field; about <see cref="TexelsPerCell"/> texels a cell of
    /// surface is sharp on a phone and holds at twice its size.
    /// </summary>
    public sealed class VolumeSheet
    {
        /// <summary>The texels a cell of surface gets.</summary>
        public const int TexelsPerCell = 192;

        /// <summary>The sheet's top-left corner every painter leaves white (<see cref="VolumeRegion.Plain"/> surfaces show it).</summary>
        public const int PlainSize = 8;

        private readonly Action<SheetPainter> _paint;
        private readonly (VolumeFamily Family, VolumeRegion ByNormal, VolumeRegion Along)[] _glints;
        private int _texture = -1;

        public VolumeSheet(string name, int width, int height, Action<SheetPainter> paint, params (VolumeFamily Family, VolumeRegion ByNormal, VolumeRegion Along)[] glints)
        {
            _glints = glints;
            Name = name;
            Width = width;
            Height = height;
            _paint = paint;
        }

        private readonly Func<int, int, byte[]>? _pixels;

        /// <summary>
        /// A sheet that is a picture made elsewhere (the owner's, on a template of tools/slingshot-skins/set-templates), its pixels straight RGBA
        /// asked for once. It carries no glints: what shines on it takes the shared picture's.
        /// </summary>
        public VolumeSheet(string name, int width, int height, Func<int, int, byte[]> pixels)
            : this(name, width, height, _ => { }) => _pixels = pixels;

        /// <summary>A name of its own: the picture's key is <c>sheet/&lt;name&gt;</c>, and the same name must always paint the same.</summary>
        public string Name { get; }

        public int Width { get; }

        public int Height { get; }

        /// <summary>The picture's id (<see cref="SlingshotPhysicsMatcaps.Get"/>).</summary>
        public int Texture => _texture >= 0 ? _texture : _texture = SlingshotPhysicsMatcaps.Sheet("sheet/" + Name, Width, Height, Pixels);

        /// <summary>The sheet's bytes (straight RGBA, rows from the top).</summary>
        public byte[] Pixels(int width, int height)
        {
            if (_pixels != null)
            {
                return _pixels(width, height);
            }

            var painter = new SheetPainter(Width, Height);
            _paint(painter);
            byte[] bytes = painter.Bytes();
            foreach ((VolumeFamily family, VolumeRegion byNormal, VolumeRegion along) in _glints)
            {
                SlingshotPhysicsFormLight.PaintTile(bytes, Width, byNormal.X, byNormal.Y, byNormal.Width, family, false, SheetLayout.Margin);
                SlingshotPhysicsFormLight.PaintTile(bytes, Width, along.X, along.Y, along.Width, family, true, SheetLayout.Margin);
            }

            return bytes;
        }

        /// <summary>Whether the sheet carries a material's glints itself: then the forms that wear it are drawn with one picture, their glints in their places among the surfaces.</summary>
        public bool Glints(VolumeFamily family) => GlintAt(family) >= 0;

        private int GlintAt(VolumeFamily family)
        {
            for (int i = 0; i < _glints.Length; i++)
            {
                if (_glints[i].Family == family)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>A place on a material's glint tile (<see cref="SlingshotPhysicsFormLight.ByNormal"/>, <see cref="SlingshotPhysicsFormLight.AlongSide"/>) on this sheet.</summary>
        internal void Place(VolumeFamily family, bool along, float u, float v, out float s, out float t)
        {
            ref readonly var glints = ref _glints[GlintAt(family)];
            VolumeRegion r = along ? glints.Along : glints.ByNormal;
            s = (r.X + (u * r.Width)) / Width;
            t = (r.Y + (v * r.Height)) / Height;
        }

        /// <summary>A sheet of nothing but white: a form in plain colours.</summary>
        public static readonly VolumeSheet White = new VolumeSheet("white", 8, 8, _ => { });
    }

    /// <summary>
    /// What a surface is made of: its material (<see cref="VolumeFamily"/>: how it takes the light and what glints on it), its
    /// colour (multiplied with its region of the sheet: white shows the region as painted; its alpha makes it see-through, such as
    /// glass) and that region.
    /// </summary>
    public readonly struct VolumePaint
    {
        public VolumePaint(VolumeFamily family, Rgba color, VolumeRegion region = default, float gloss = 1f, int around = 1, bool clear = false)
        {
            Family = family;
            Color = color;
            Region = region;
            Gloss = gloss;
            Around = around;
            Clear = clear || color.A < 230;
        }

        /// <summary>A region of the sheet as it is painted.</summary>
        public static VolumePaint Of(VolumeFamily family, VolumeRegion region, float gloss = 1f, int around = 1, bool clear = false) => new VolumePaint(family, Rgba.White, region, gloss, around, clear);

        public VolumeFamily Family { get; }

        public Rgba Color { get; }

        public VolumeRegion Region { get; }

        /// <summary>How much of its family's glints it shows (0 none, 1 all).</summary>
        public float Gloss { get; }

        /// <summary>How many times the region goes round a turned or lofted surface.</summary>
        public int Around { get; }

        /// <summary>Whether what is behind it shows through (glass: its colour's alpha, or its region's texels').</summary>
        public bool Clear { get; }

        public VolumePaint With(Rgba color) => new VolumePaint(Family, color, Region, Gloss, Around, Clear);

        public VolumePaint On(VolumeRegion region) => new VolumePaint(Family, Color, region, Gloss, Around, Clear);
    }

    /// <summary>
    /// The line a turned form is turned from (<see cref="VolumeModelBuilder.Lathe"/>): radius and height pairs from the middle of
    /// its foot, out and up its outside, over its lip and, for an open vessel, down its inside to the middle of its bottom (or of
    /// what is in it). A bend of more than about 35° is a hard edge; <see cref="Round"/> gives a corner a radius and
    /// <see cref="Curve"/> bends the line. <see cref="Paint"/> changes the material from there on.
    /// </summary>
    public sealed class VolumeProfile
    {
        internal struct Node
        {
            public float R, Y, Radius;
            public int Paint;
            public bool Smooth, Hard;
        }

        internal readonly List<Node> Nodes = new List<Node>();
        internal readonly List<VolumePaint> Paints = new List<VolumePaint>();
        private int _paint = -1;

        /// <summary>The surface from the last point on is of this material; its region runs once round (<see cref="VolumePaint.Around"/>) and from the run's top edge down to its bottom.</summary>
        public VolumeProfile Paint(VolumePaint paint)
        {
            Paints.Add(paint);
            _paint = Paints.Count - 1;
            return this;
        }

        /// <summary>A straight line to (<paramref name="r"/>, <paramref name="y"/>); the first call is where the line starts.</summary>
        public VolumeProfile To(float r, float y)
        {
            Nodes.Add(new Node { R = Math.Max(0f, r), Y = y, Paint = _paint });
            return this;
        }

        /// <summary>A line to a corner rounded by <paramref name="radius"/> (cells; shortened where its sides are short).</summary>
        public VolumeProfile Round(float r, float y, float radius)
        {
            Nodes.Add(new Node { R = Math.Max(0f, r), Y = y, Radius = radius, Paint = _paint });
            return this;
        }

        /// <summary>A line to a point that keeps its edge sharp whatever the bend.</summary>
        public VolumeProfile Hard(float r, float y)
        {
            Nodes.Add(new Node { R = Math.Max(0f, r), Y = y, Paint = _paint, Hard = true });
            return this;
        }

        /// <summary>A curve to (r, y) pulled toward (<paramref name="cr"/>, <paramref name="cy"/>), smooth along it, in <paramref name="steps"/> steps.</summary>
        public VolumeProfile Curve(float cr, float cy, float r, float y, int steps = 5)
        {
            Node from = Nodes[Nodes.Count - 1];
            for (int i = 1; i <= steps; i++)
            {
                float t = i / (float)steps, a = (1f - t) * (1f - t), b = 2f * t * (1f - t), c = t * t;
                Nodes.Add(new Node { R = Math.Max(0f, (a * from.R) + (b * cr) + (c * r)), Y = (a * from.Y) + (b * cy) + (c * y), Paint = _paint, Smooth = i < steps });
            }

            return this;
        }
    }

    /// <summary>One cross section of a <see cref="VolumeModelBuilder.Loft"/>: its middle, its half width across the bend and half height in it, and how square it is (2 an oval, 4 and more a rounded box).</summary>
    public readonly struct LoftSection
    {
        public LoftSection(float x, float y, float z, float halfWidth, float halfHeight, float square = 2f)
        {
            X = x;
            Y = y;
            Z = z;
            HalfWidth = halfWidth;
            HalfHeight = halfHeight;
            Square = square;
        }

        public float X { get; }

        public float Y { get; }

        public float Z { get; }

        public float HalfWidth { get; }

        public float HalfHeight { get; }

        public float Square { get; }
    }

    /// <summary>How a loft's or a tube's end closes.</summary>
    public enum LoftEnd
    {
        /// <summary>Not at all (it runs into something).</summary>
        None,

        /// <summary>A flat end with a sharp edge.</summary>
        Flat,

        /// <summary>A rounded end, bulging past its last section by about half its size.</summary>
        Round,

        /// <summary>An open end: a lip, a wall inside it and what is in it (<see cref="VolumeModelBuilder.Hollow"/>).</summary>
        Open,
    }

    /// <summary>
    /// A form built once and drawn many times: its vertices (place, normal, place on the sheet, colour, family, how open to the
    /// sky it is among the form's own parts), its triangles, each with its outward normal and the piece it belongs to, and the
    /// edges between them (its silhouette's from any side). A piece is a run of triangles that never hide one another drawn in
    /// their order (or in the opposite order when its axis points the other way); the drawer finds the order of the pieces from
    /// where the viewer stands.
    /// </summary>
    public sealed class VolumeModel
    {
        internal float[] X = new float[256], Y = new float[256], Z = new float[256];
        internal float[] Nx = new float[256], Ny = new float[256], Nz = new float[256];
        internal float[] S = new float[256], T = new float[256];
        internal Rgba[] Color = new Rgba[256];
        internal byte[] Family = new byte[256], Gloss = new byte[256], Open = new byte[256];

        /// <summary>How far along a turned body's straight side a vertex is (0 its foot, 1 its top; below 0: not on one): its tall reflections run along it.</summary>
        internal float[] Tall = new float[256];
        internal int Vertices;

        internal int[] Tri = new int[768];
        internal float[] Fx = new float[256], Fy = new float[256], Fz = new float[256];
        internal int[] Picture = new int[256];
        internal int Triangles;

        internal struct Piece
        {
            public int First, Count;

            /// <summary>The axis its triangles are sorted along (farther along it later), or zero: any order does.</summary>
            public float Ax, Ay, Az;

            /// <summary>Whether what is behind it shows through (glass).</summary>
            public bool Clear;

            /// <summary>Whether anything of it glints.</summary>
            public bool Glossy;

            /// <summary>Whether it keeps its triangles as they were made: a small raised thing with points enough, no side of it is cut.</summary>
            public bool Whole;

            /// <summary>The piece it lies on, one more than its place in the list (0: none), and the way out of that one (<see cref="VolumeModelBuilder.On"/>).</summary>
            public int On;

            public float OnX, OnY, OnZ;
        }

        internal Piece[] Pieces = new Piece[16];
        internal int PieceCount;

        // An edge's two triangles (the second −1 where the surface ends) and its two ends in each (a seam's differ).
        internal int[] EdgeA0 = Array.Empty<int>(), EdgeB0 = Array.Empty<int>(), EdgeA1 = Array.Empty<int>(), EdgeB1 = Array.Empty<int>(), EdgeT0 = Array.Empty<int>(), EdgeT1 = Array.Empty<int>();
        internal int[] Weld = Array.Empty<int>();
        internal int Edges;
        internal bool Glossy;

        /// <summary>Whether its sheet carries the glints of every material it glints with.</summary>
        internal bool OwnGlints;

        /// <summary>Whether it needs no picture of glints beside its sheet: it glints nowhere, or its sheet carries them.</summary>
        public bool GlintsOnSheet => !Glossy || OwnGlints;

        /// <summary>The picture its surfaces are cut from.</summary>
        public VolumeSheet Sheet { get; internal set; } = VolumeSheet.White;

        /// <summary>How far its farthest vertex is from the item's middle.</summary>
        public float Reach { get; internal set; }

        public int VertexCount => Vertices;

        public int TriangleCount => Triangles;

        public int Parts => PieceCount;

        /// <summary>What its arrays hold (bytes).</summary>
        public long Bytes => (4L * (X.Length + Y.Length + Z.Length + Nx.Length + Ny.Length + Nz.Length + S.Length + T.Length + Color.Length + Tall.Length + Tri.Length + Fx.Length + Fy.Length + Fz.Length + Picture.Length + Weld.Length + EdgeA0.Length + EdgeB0.Length + EdgeA1.Length + EdgeB1.Length + EdgeT0.Length + EdgeT1.Length)) + Family.Length + Gloss.Length + Open.Length + (20L * Pieces.Length);

        /// <summary>A vertex's place in the item's frame (the tests').</summary>
        public (float X, float Y, float Z) Vertex(int i) => (X[i], Y[i], Z[i]);

        /// <summary>A vertex's outward normal in the item's frame.</summary>
        public (float X, float Y, float Z) Normal(int i) => (Nx[i], Ny[i], Nz[i]);

        /// <summary>A triangle's three vertices.</summary>
        public (int A, int B, int C) Triangle(int t) => (Tri[t * 3], Tri[(t * 3) + 1], Tri[(t * 3) + 2]);

        /// <summary>A triangle's outward normal (unit).</summary>
        public (float X, float Y, float Z) Face(int t) => (Fx[t], Fy[t], Fz[t]);

        /// <summary>How open a vertex is to the sky among the form's own parts (0 shut in, 1 open).</summary>
        public float Openness(int i) => Open[i] / 255f;

        /// <summary>How many edges have a triangle on one side only (0 for a closed form).</summary>
        public int OpenEdges
        {
            get
            {
                int open = 0;
                for (int e = 0; e < Edges; e++)
                {
                    open += EdgeT1[e] < 0 ? 1 : 0;
                }

                return open;
            }
        }

        /// <summary>How many triangles have a size but none on their picture: a canvas may leave those out (0 for a built form).</summary>
        public int FlatOnSheet
        {
            get
            {
                int flat = 0;
                for (int t = 0; t < Triangles; t++)
                {
                    flat += Math.Abs(OnSheet(t)) < Smallest ? 1 : 0;
                }

                return flat;
            }
        }

        /// <summary>The least a triangle may take of its picture (twice its texels).</summary>
        internal const float Smallest = 0.002f;

        /// <summary>Twice a triangle's size on its picture, in texels (one of the owner's pictures is taken for 256 texels a side).</summary>
        internal float OnSheet(int t)
        {
            float w = Picture[t] < 0 ? Sheet.Width : 256f, h = Picture[t] < 0 ? Sheet.Height : 256f;
            int a = Tri[t * 3], b = Tri[(t * 3) + 1], c = Tri[(t * 3) + 2];
            return (((S[b] - S[a]) * (T[c] - T[a])) - ((S[c] - S[a]) * (T[b] - T[a]))) * w * h;
        }
    }

    /// <summary>
    /// The forms made so far, by the look that made them and their key: a form is built the first time it is asked for (or ahead,
    /// on the warming thread) and shared by every renderer.
    /// </summary>
    internal static class VolumeModels
    {
        private static readonly object Gate = new object();
        private static readonly Dictionary<(IVolumeForms Look, long Key), Entry> Made = new Dictionary<(IVolumeForms, long), Entry>();

        /// <summary>A form, made when it is first asked for, and the table it was last asked for at.</summary>
        private sealed class Entry
        {
            public Entry(Lazy<VolumeModel> model) => Model = model;

            public Lazy<VolumeModel> Model { get; }

            public int Table;
        }

        private static int s_table;

        /// <summary>A new table comes on: what is asked for from now on is its own (<see cref="Forget"/>). Its number.</summary>
        public static int NewTable()
        {
            lock (Gate)
            {
                return ++s_table;
            }
        }

        /// <summary>Lets go of the forms not asked for since table <paramref name="table"/> came on, unless another came on since.</summary>
        public static void Forget(int table)
        {
            lock (Gate)
            {
                if (table != s_table)
                {
                    return;
                }

                var old = new List<(IVolumeForms, long)>();
                foreach (KeyValuePair<(IVolumeForms Look, long Key), Entry> made in Made)
                {
                    if (made.Value.Table < table)
                    {
                        old.Add(made.Key);
                    }
                }

                old.ForEach(key => Made.Remove(key));
            }
        }

        /// <summary>What the forms kept now hold (bytes), and how many there are.</summary>
        public static (int Count, long Bytes) Held()
        {
            lock (Gate)
            {
                long bytes = 0;
                foreach (Entry entry in Made.Values)
                {
                    bytes += entry.Model.IsValueCreated ? entry.Model.Value.Bytes : 0;
                }

                return (Made.Count, bytes);
            }
        }

        /// <summary>The most forms kept (a page uses a few dozen).</summary>
        private const int Kept = 512;

        public static VolumeModel Get(IVolumeForms look, long key, in VolumeItem item)
        {
            Entry? made;
            lock (Gate)
            {
                if (!Made.TryGetValue((look, key), out made))
                {
                    if (Made.Count >= Kept)
                    {
                        Made.Clear();
                    }

                    // Built outside the gate, once: another thread that asks meanwhile waits for this form alone.
                    VolumeItem of = item;
                    Made[(look, key)] = made = new Entry(new Lazy<VolumeModel>(() =>
                    {
                        var builder = new VolumeModelBuilder();
                        look.Form(builder, of);
                        return builder.Build();
                    }));
                }

                made.Table = s_table;
            }

            return made.Model.Value;
        }
    }

    /// <summary>Building forms ahead of their first frame.</summary>
    public static class VolumeForms
    {
        /// <summary>A new table comes on: the forms asked for from now on are its own. Its number, for <see cref="Forget"/>.</summary>
        public static int NewTable() => VolumeModels.NewTable();

        /// <summary>Lets go of the forms nothing asked for since table <paramref name="table"/> came on (nothing, when another came on since).</summary>
        public static void Forget(int table) => VolumeModels.Forget(table);

        /// <summary>How many forms are kept now and what they hold (bytes).</summary>
        public static (int Count, long Bytes) Held() => VolumeModels.Held();

        /// <summary>The form a look gives an item (built now when it was not yet), or null when it is drawn from its solids.</summary>
        public static VolumeModel? Of(IVolumeLook look, in VolumeItem item)
        {
            long key = look is IVolumeForms forms ? forms.FormKey(item) : -1;
            return key < 0 ? null : VolumeModels.Get((IVolumeForms)look, key, item);
        }
    }
}
