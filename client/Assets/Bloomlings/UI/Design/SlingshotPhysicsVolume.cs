using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One item of Twig's Slingshot+ as the page draws it (the physics reports one a frame for each item, the owner's
    /// "volumetric shapes" of 2026-12-14): its kind, its span (a plank's or a slab's width; 0 for the others), the middle of
    /// its box in world cells (<see cref="PhysicsView"/>), its turn, the hits it took (a cracking item shows its crack after
    /// the first), how often the acorn struck it (tin's dents, rubber's squash line), its flash after a hit (0–1), its
    /// alpha, and which of its kind's designs it wears (the owner's pictures on it, <see cref="IVolumePictures"/>; 0 the
    /// look's own).
    /// </summary>
    public readonly struct VolumeItem
    {
        public VolumeItem(PhysicsItemKind kind, float x, float y, float z, PhysicsRotation rotation, float span = 0f, int damage = 0, int struck = 0, float flash = 0f, float alpha = 1f, int design = 0)
        {
            Design = design;
            Kind = kind;
            X = x;
            Y = y;
            Z = z;
            Rotation = rotation;
            Span = span;
            Damage = damage;
            Struck = struck;
            Flash = flash;
            Alpha = alpha;
        }

        public PhysicsItemKind Kind { get; }

        public float X { get; }

        public float Y { get; }

        public float Z { get; }

        public PhysicsRotation Rotation { get; }

        public float Span { get; }

        public int Damage { get; }

        public int Struck { get; }

        public float Flash { get; }

        public float Alpha { get; }

        /// <summary>Which of its kind's designs it wears (0 the look's own): the same piece keeps its design however it turns.</summary>
        public int Design { get; }

        /// <summary>An item set down in a stage pose, its foot on a surface at height <paramref name="floor"/>, its middle at (x, z).</summary>
        public static VolumeItem Resting(PhysicsItemKind kind, PhysicsPose pose, float x, float z, float floor = 0f, float span = 0f, int design = 0)
        {
            (_, float height, _) = PhysicsVolumes.Posed(kind, pose, span);
            return new VolumeItem(kind, x, floor + (height / 2f), z, PhysicsRotation.Of(pose), span, design: design);
        }

        /// <summary>The same item with another damage, strike count, flash and alpha.</summary>
        public VolumeItem With(int damage, int struck, float flash, float alpha = 1f) =>
            new VolumeItem(Kind, X, Y, Z, Rotation, Span, damage, struck, flash, alpha, Design);

        /// <summary>The same item in another of its kind's designs.</summary>
        public VolumeItem Wearing(int design) => new VolumeItem(Kind, X, Y, Z, Rotation, Span, Damage, Struck, Flash, Alpha, design);
    }

    /// <summary>
    /// The colours of one solid: its sides, its top (+y in its frame), its foot, its cartoon outline, how glossy it is (0–1), and
    /// for a faceted rock the colour of the facets whose normal points up past <see cref="UpperFrom"/> in its frame (the moss).
    /// </summary>
    public readonly struct VolumeSkin
    {
        public VolumeSkin(Rgba side, Rgba top, Rgba foot, Rgba outline, float gloss = 0f)
            : this(side, top, foot, outline, gloss, top, 2f)
        {
        }

        public VolumeSkin(Rgba side, Rgba top, Rgba foot, Rgba outline, float gloss, Rgba upper, float upperFrom)
        {
            Side = side;
            Top = top;
            Foot = foot;
            Outline = outline;
            Gloss = gloss;
            Upper = upper;
            UpperFrom = upperFrom;
        }

        public Rgba Side { get; }

        public Rgba Top { get; }

        public Rgba Foot { get; }

        public Rgba Outline { get; }

        public float Gloss { get; }

        public Rgba Upper { get; }

        public float UpperFrom { get; }
    }

    /// <summary>What a free solid (the table's top and legs, the acorn's parts) does with the items' blob shadows.</summary>
    [Flags]
    public enum VolumeShadow
    {
        None = 0,

        /// <summary>The blob shadows of the items over it are drawn on its top, right after it.</summary>
        Catches = 1,

        /// <summary>It casts a blob shadow on what catches them (the acorn's nut).</summary>
        Casts = 2,
    }

    /// <summary>A solid that is no item: the table's parts and the acorn's, each with its own skin and a tag its look decorates by.</summary>
    public readonly struct VolumeSolid
    {
        public VolumeSolid(PhysicsPartShape shape, float x, float y, float z, float width, float height, float depth, PhysicsRotation rotation, VolumeSkin skin, int tag, float foot = 1f, VolumeShadow shadow = VolumeShadow.None, float alpha = 1f)
        {
            Shape = shape;
            X = x;
            Y = y;
            Z = z;
            Width = width;
            Height = height;
            Depth = depth;
            Rotation = rotation;
            Skin = skin;
            Tag = tag;
            Foot = foot;
            Shadow = shadow;
            Alpha = alpha;
        }

        public PhysicsPartShape Shape { get; }

        public float X { get; }

        public float Y { get; }

        public float Z { get; }

        public float Width { get; }

        public float Height { get; }

        public float Depth { get; }

        public PhysicsRotation Rotation { get; }

        public VolumeSkin Skin { get; }

        public int Tag { get; }

        public float Foot { get; }

        public VolumeShadow Shadow { get; }

        public float Alpha { get; }
    }

    /// <summary>Where a decoration goes: under its solid (a handle on its far side) or over it (a label, a crack, a sprout).</summary>
    public enum VolumeLayer
    {
        Behind,
        Front,
    }

    /// <summary>
    /// The recipes the renderer asks for (the playtest's <c>SlingshotPhysicsVolumeArt</c>): each part's colours, its decorations
    /// (painted through the <see cref="VolumeBrush"/> in the part's own surface coordinates), and the blob shadows' colour.
    /// </summary>
    public interface IVolumeLook
    {
        Rgba Shadow { get; }

        VolumeSkin Skin(in VolumeItem item, int part);

        void Decorate(VolumeBrush brush, in VolumeItem item, int part, VolumeLayer layer);

        void DecorateSolid(VolumeBrush brush, int tag, VolumeLayer layer);
    }

    /// <summary>
    /// The pictures on a round part's surfaces (Slingshot+'s skins: the owner's flat pictures on the volumes), as picture ids the
    /// page resolves (−1: none, the part's own colour shows there): one round its side and one on each cap. A picture's
    /// see-through texels show the part's colour in its light, so a label alone on the side and a lid make a whole jar.
    /// <list type="bullet">
    /// <item><description>The side's picture sits round the side's front (−z) in its middle: <see cref="SideAspect"/> 0 wraps it
    /// once all the way round (a strip, its ends meeting at the back); above 0 it is a label of that width to height, from
    /// <see cref="SideTop"/> to <see cref="SideBottom"/> of the side's height, as wide round the side as that height on the part
    /// it is drawn on makes it (at most once round), so one picture fits a part of any size.</description></item>
    /// <item><description>A cap's picture is the cap seen from straight above (the foot's from below), the picture's top at
    /// the back (the foot's at the front), its disc <see cref="CapShare"/> of the picture's side across.</description></item>
    /// </list>
    /// The default is no picture anywhere.
    /// </summary>
    public readonly struct VolumePictures
    {
        // Stored one up, so the default has no picture.
        private readonly int _side, _top, _foot;

        public VolumePictures(int side, int top = -1, int foot = -1, float sideAspect = 0f, float sideTop = 0f, float sideBottom = 1f, float capShare = 1f)
        {
            _side = side + 1;
            _top = top + 1;
            _foot = foot + 1;
            SideAspect = sideAspect;
            SideTop = sideTop;
            SideBottom = sideBottom;
            CapShare = capShare;
        }

        public int Side => _side - 1;

        public int Top => _top - 1;

        public int Foot => _foot - 1;

        /// <summary>The side picture's width to its height (0: a wrap once round).</summary>
        public float SideAspect { get; }

        /// <summary>Where the side picture's top and bottom edges are, as shares of the side's height from its top.</summary>
        public float SideTop { get; }

        public float SideBottom { get; }

        /// <summary>The cap disc's diameter as a share of its picture's side (the picture's edge round it is cut off).</summary>
        public float CapShare { get; }

        /// <summary>Whether any surface carries a picture.</summary>
        public bool Any => _side > 0 || _top > 0 || _foot > 0;
    }

    /// <summary>A look that puts pictures on some parts (<see cref="VolumePictures"/>); a part it gives none draws as before.</summary>
    public interface IVolumePictures
    {
        VolumePictures Pictures(in VolumeItem item, int part);
    }

    /// <summary>
    /// How a command draws: a filled polygon, a closed outline, an open polyline (round caps and joins), a disc, a ring;
    /// triangles of a picture (<see cref="Mesh"/>), or a place in the drawing order the page fills itself (<see cref="Anchor"/>).
    /// </summary>
    public enum VolumeOp : byte
    {
        Fill,
        Stroke,
        Line,
        Disc,
        Ring,

        /// <summary>
        /// Triangles of the picture <see cref="VolumeCommand.Texture"/>: <see cref="VolumeCommand.Count"/> vertices (every three a
        /// triangle) from <see cref="VolumeCommand.First"/>, their texture coordinates at the same indices of
        /// <see cref="VolumeDrawList.Texels"/> (0–1 across the picture, down from its top). Its colour is the surface's own under
        /// the picture (drawn before it), its alpha the picture's.
        /// </summary>
        Mesh,

        /// <summary>No drawing: where a solid added by <see cref="VolumeRenderer.AddAnchor"/> falls in the order (its tag in
        /// <see cref="VolumeCommand.Part"/>), for the page to draw its own there (a break's pieces).</summary>
        Anchor,
    }

    /// <summary>What a command is, for the tests and the painter's bookkeeping.</summary>
    public enum VolumeRole : byte
    {
        Shadow,
        Outline,
        Base,
        Face,
        Cap,
        Crease,
        Decal,
        Shading,
        Gloss,
        Flash,

        /// <summary>A thin line in the outline's colour along a pictured solid's silhouette, over its pictures' unsmoothed edges.</summary>
        Seal,

        /// <summary>A place in the order (<see cref="VolumeOp.Anchor"/>).</summary>
        Anchor,
    }

    /// <summary>
    /// One drawing command in view-plane cells (U to the right, V up; <see cref="VolumeViewport"/> maps them to pixels): its
    /// points (<see cref="First"/>, <see cref="Count"/> pairs of <see cref="VolumeDrawList.Points"/>; a disc's or a ring's centre is
    /// its one point), its colour (the item's alpha already in it), a stroke's width and a disc's radius; the solid it belongs
    /// to (its place in the drawing order, the item's index in the order added or −1 for a free solid, the part or the solid's
    /// tag) and, for a face or a cap, which one (a box's 0–5: −x, +x, −y, +y, −z, +z; a roof's 0–4: front, back, left, right,
    /// foot; a cylinder's caps 2 and 3, as a box's −y and +y) and a mesh's picture.
    /// </summary>
    public readonly struct VolumeCommand
    {
        public VolumeCommand(VolumeOp op, VolumeRole role, int face, int node, int item, int part, int first, int count, float width, float radius, Rgba color, int texture = -1)
        {
            Texture = texture;
            Op = op;
            Role = role;
            Face = face;
            Node = node;
            Item = item;
            Part = part;
            First = first;
            Count = count;
            Width = width;
            Radius = radius;
            Color = color;
        }

        public VolumeOp Op { get; }

        public VolumeRole Role { get; }

        public int Face { get; }

        public int Node { get; }

        public int Item { get; }

        public int Part { get; }

        public int First { get; }

        public int Count { get; }

        public float Width { get; }

        public float Radius { get; }

        public Rgba Color { get; }

        /// <summary>A <see cref="VolumeOp.Mesh"/>'s picture id (<see cref="VolumePictures"/>), else −1.</summary>
        public int Texture { get; }
    }

    /// <summary>The renderer's output, reused frame to frame: the commands in drawing order (far to near) over one point buffer.</summary>
    public sealed class VolumeDrawList
    {
        private float[] _points = new float[8192];
        private float[] _texels = new float[8192];
        private VolumeCommand[] _commands = new VolumeCommand[1024];

        /// <summary>The points, U then V, two floats a point.</summary>
        public float[] Points => _points;

        /// <summary>The texture coordinates of a mesh's points, at their points' indices (two floats a point; others unused).</summary>
        public float[] Texels => _texels;

        public int PointCount { get; private set; }

        public int Count { get; private set; }

        public VolumeCommand this[int index] => _commands[index];

        /// <summary>The kinds drawn (bit k for <see cref="PhysicsItemKind"/> k), for the asset slots the painter marks.</summary>
        public int Kinds { get; private set; }

        /// <summary>The free solids' tags drawn (bit t for tag t below 32).</summary>
        public int Tags { get; private set; }

        /// <summary>
        /// The item drawn on top at the view-plane point (u, v) (its index in the order added), or −1: the nearest whose
        /// outline holds the point (a tap on the page, through <see cref="VolumeViewport.View"/>).
        /// </summary>
        public int ItemAt(float u, float v)
        {
            for (int c = Count - 1; c >= 0; c--)
            {
                VolumeCommand command = _commands[c];
                if (command.Role != VolumeRole.Outline || command.Item < 0)
                {
                    continue;
                }

                if (command.Op == VolumeOp.Ring)
                {
                    float du = u - _points[command.First * 2], dv = v - _points[(command.First * 2) + 1];
                    if ((du * du) + (dv * dv) <= command.Radius * command.Radius)
                    {
                        return command.Item;
                    }

                    continue;
                }

                if (Inside(command.First, command.Count, u, v))
                {
                    return command.Item;
                }
            }

            return -1;
        }

        /// <summary>Whether a point is inside a convex outline (on the same side of every edge).</summary>
        private bool Inside(int first, int count, float u, float v)
        {
            if (count < 3)
            {
                return false;
            }

            int sign = 0;
            for (int i = 0; i < count; i++)
            {
                int a = (first + i) * 2, b = (first + ((i + 1) % count)) * 2;
                float cross = ((_points[b] - _points[a]) * (v - _points[a + 1])) - ((_points[b + 1] - _points[a + 1]) * (u - _points[a]));
                int side = cross > 0f ? 1 : cross < 0f ? -1 : 0;
                if (side != 0)
                {
                    if (sign != 0 && side != sign)
                    {
                        return false;
                    }

                    sign = side;
                }
            }

            return true;
        }

        internal void Clear()
        {
            PointCount = 0;
            Count = 0;
            Kinds = 0;
            Tags = 0;
        }

        internal void Note(int item, int kind, int tag)
        {
            if (item >= 0)
            {
                Kinds |= 1 << kind;
            }
            else if (tag >= 0 && tag < 32)
            {
                Tags |= 1 << tag;
            }
        }

        internal int Point(float u, float v)
        {
            if ((PointCount + 1) * 2 > _points.Length)
            {
                Array.Resize(ref _points, _points.Length * 2);
                Array.Resize(ref _texels, _points.Length);
            }

            _points[PointCount * 2] = u;
            _points[(PointCount * 2) + 1] = v;
            return PointCount++;
        }

        /// <summary>A mesh's point with its texture coordinates (s across the picture, t down it).</summary>
        internal int Point(float u, float v, float s, float t)
        {
            int index = Point(u, v);
            _texels[index * 2] = s;
            _texels[(index * 2) + 1] = t;
            return index;
        }

        internal void Add(in VolumeCommand command)
        {
            if (Count == _commands.Length)
            {
                Array.Resize(ref _commands, _commands.Length * 2);
            }

            _commands[Count++] = command;
        }
    }

    /// <summary>Where the view plane shows on the page: the pixel of its origin (the world's x = y = z = 0) and the pixels a cell.</summary>
    public readonly struct VolumeViewport
    {
        public VolumeViewport(float originX, float originY, float scale)
        {
            OriginX = originX;
            OriginY = originY;
            Scale = scale;
        }

        public float OriginX { get; }

        public float OriginY { get; }

        public float Scale { get; }

        public float X(float u) => OriginX + (u * Scale);

        public float Y(float v) => OriginY - (v * Scale);

        /// <summary>The view-plane point under the pixel (x, y) (a tap; <see cref="PhysicsView.Unproject"/> takes it on into the world).</summary>
        public (float U, float V) View(float x, float y) => ((x - OriginX) / Scale, (OriginY - y) / Scale);

        /// <summary>The viewport that fits the view-plane rectangle (U from minU to maxU, V from minV to maxV) into a box, centred.</summary>
        public static VolumeViewport Fit(Box area, float minU, float minV, float maxU, float maxV)
        {
            float scale = Math.Min(area.Width / Math.Max(1e-3f, maxU - minU), area.Height / Math.Max(1e-3f, maxV - minV));
            float x = area.CenterX - (((minU + maxU) / 2f) * scale);
            float y = area.CenterY + (((minV + maxV) / 2f) * scale);
            return new VolumeViewport(x, y, scale);
        }
    }

    /// <summary>
    /// The shared numbers of the volumes' look: the one light (from the upper left, a little toward the viewer), the toon steps
    /// a face's colour takes from it, and the line widths, in view-plane cells.
    /// </summary>
    public static class SlingshotPhysicsVolume
    {
        /// <summary>The sides of a cylinder, a frustum and a disc (enough to look round), and the facets of a rock.</summary>
        public const int Segments = 20, RockStacks = 5, RockSlices = 8;

        /// <summary>The cartoon outline round each solid's silhouette, and the thin crease between its faces (cells).</summary>
        public const float OutlineWidth = 0.042f, CreaseWidth = 0.014f;

        /// <summary>The seal along a pictured solid's silhouette (<see cref="VolumeRole.Seal"/>), cells: about two pixels on a phone.</summary>
        public const float SealWidth = 0.012f;

        /// <summary>How far two solids may sink into each other and still count as touching (the physics' contact slop and more).</summary>
        public const float Touch = 0.03f;

        /// <summary>The toon steps of the light: a face's light is rounded to an eighth.</summary>
        public const float Steps = 8f;

        /// <summary>The light's direction (toward it), a unit vector.</summary>
        public static readonly float LightX, LightY, LightZ;

        internal static readonly float Cos = (float)Math.Cos(PhysicsView.Pitch), Sin = (float)Math.Sin(PhysicsView.Pitch);

        static SlingshotPhysicsVolume()
        {
            const float x = -0.45f, y = 0.85f, z = -0.55f;
            float length = (float)Math.Sqrt((x * x) + (y * y) + (z * z));
            LightX = x / length;
            LightY = y / length;
            LightZ = z / length;
        }

        /// <summary>The light a world normal gets, 0 (turned away) to 1 (facing it).</summary>
        public static float Light(float nx, float ny, float nz) => Math.Max(0f, (nx * LightX) + (ny * LightY) + (nz * LightZ));

        /// <summary>Whether a world normal faces the viewer (<see cref="PhysicsView.Direction"/>).</summary>
        public static bool Facing(float nx, float ny, float nz) => (ny * -Sin) + (nz * Cos) < -1e-4f;

        /// <summary>
        /// A colour lit by <paramref name="light"/> (0–1), in toon steps: a face facing the viewer square on (about 0.5) shows
        /// the colour itself, brighter toward the light, darker away from it.
        /// </summary>
        public static Rgba Tone(Rgba color, float light)
        {
            float t = (float)Math.Round(Math.Max(0f, Math.Min(1f, light)) * Steps) / Steps;
            return t >= 0.5f ? color.Lighten((t - 0.5f) * 0.7f) : color.Darken((0.5f - t) * 0.62f);
        }

        /// <summary>A colour on a face with the world normal (nx, ny, nz).</summary>
        public static Rgba Shade(Rgba color, float nx, float ny, float nz) => Tone(color, Light(nx, ny, nz));

        /// <summary>
        /// The light laid over a picture on a face lit by <paramref name="light"/>: white at (t − 0.5) · 0.7 or black at
        /// (0.5 − t) · 0.62 of the toon step t, so any colour under it shows as <see cref="Tone"/> makes it (none at t = 0.5).
        /// </summary>
        public static Rgba Overlay(float light)
        {
            float t = (float)Math.Round(Math.Max(0f, Math.Min(1f, light)) * Steps) / Steps;
            return t >= 0.5f ? Rgba.White.WithAlpha((t - 0.5f) * 0.7f) : Rgba.Black.WithAlpha((0.5f - t) * 0.62f);
        }
    }

    /// <summary>
    /// Draws Slingshot+'s world as flat polygons of simple shaded volumes from the one fixed viewpoint (<see cref="PhysicsView"/>,
    /// a parallel projection): each item's solids (<see cref="PhysicsVolumes.Parts"/>, the physics' colliders) turned and placed,
    /// their faces culled and flat shaded in toon steps, a darker outline round each solid's silhouette and thin creases
    /// between its faces, gloss, the look's decorations, a flash; ordered far to near between solids (a separating plane
    /// between two solids that overlap on the page decides which is in front; solids sunk into each other go by the way they
    /// sink least into each other; a cycle is broken on the cycle), and the items' blob shadows on the table's top. Reuse one
    /// renderer: <see cref="Begin"/>, add the items and solids, then <see cref="Build"/> gives the <see cref="VolumeDrawList"/>,
    /// which the page paints. Engine-free.
    /// </summary>
    public sealed class VolumeRenderer
    {
        private readonly IVolumeLook _look;
        private readonly IVolumePictures? _pictures;
        private readonly VolumeDrawList _list = new VolumeDrawList();
        private readonly VolumeBrush _brush;
        private readonly Dictionary<long, IReadOnlyList<PhysicsPart>> _parts = new Dictionary<long, IReadOnlyList<PhysicsPart>>();
        private VolumeItem[] _items = new VolumeItem[32];
        private VolumeSolid[] _solids = new VolumeSolid[16];
        private Node[] _nodes = new Node[64];
        private int[] _edgeFrom = new int[256], _edgeTo = new int[256];
        private int[] _indegree = new int[64], _order = new int[64];
        private bool[] _done = new bool[64];

        // A cycle's break: the solids left in strongly connected groups (Tarjan's), and which groups something else points into.
        private int[] _sccIndex = new int[64], _sccLow = new int[64], _sccOf = new int[64], _sccStack = new int[64];
        private bool[] _sccOn = new bool[64], _sccFed = new bool[64];
        private int _sccNext, _sccTop, _sccCount;
        private float[] _itemBounds = new float[32 * 6];
        private int _edges;

        public VolumeRenderer(IVolumeLook look)
        {
            _look = look;
            _pictures = look as IVolumePictures;
            _brush = new VolumeBrush(_list);
        }

        public int ItemCount { get; private set; }

        public int SolidCount { get; private set; }

        /// <summary>How many solids the last build drew (items' parts and free solids).</summary>
        public int NodeCount { get; private set; }

        public VolumeDrawList List => _list;

        /// <summary>Starts a new frame: no items, no solids.</summary>
        public void Begin()
        {
            ItemCount = 0;
            SolidCount = 0;
            NodeCount = 0;
        }

        /// <summary>Adds an item (its parts from <see cref="PhysicsVolumes.Parts"/>); its index is the order added.</summary>
        public void Add(in VolumeItem item)
        {
            if (ItemCount == _items.Length)
            {
                Array.Resize(ref _items, _items.Length * 2);
                Array.Resize(ref _itemBounds, _items.Length * 6);
            }

            _items[ItemCount] = item;
            IReadOnlyList<PhysicsPart> parts = Parts(item.Kind, item.Span);
            for (int p = 0; p < parts.Count; p++)
            {
                ref Node node = ref NewNode();
                Place(ref node, parts[p], item.X, item.Y, item.Z, item.Rotation);
                node.Item = ItemCount;
                node.Part = p;
                node.Tag = -1;
                node.Shadow = VolumeShadow.Casts;
                node.Alpha = item.Alpha;
                node.Flash = item.Flash;
                node.Skin = _look.Skin(item, p);
                node.Pictures = _pictures != null ? _pictures.Pictures(item, p) : default;
                node.Ghost = false;
            }

            ItemCount++;
        }

        /// <summary>
        /// Adds a place in the drawing order with no drawing of its own (<see cref="VolumeOp.Anchor"/>, its tag
        /// <paramref name="tag"/>): ordered as the item's first solid would be where it stands, so what the page draws there
        /// (the pieces of a broken jar) stays behind what stood in front of it (the slab it held up) and over what it stood on.
        /// </summary>
        public void AddAnchor(in VolumeItem item, int tag)
        {
            IReadOnlyList<PhysicsPart> parts = Parts(item.Kind, item.Span);
            ref Node node = ref NewNode();
            Place(ref node, parts[0], item.X, item.Y, item.Z, item.Rotation);
            node.Item = -1;
            node.Part = -1;
            node.Tag = tag;
            node.Shadow = VolumeShadow.None;
            node.Alpha = 1f;
            node.Flash = 0f;
            node.Skin = default;
            node.Pictures = default;
            node.Ghost = true;
        }

        /// <summary>
        /// The extent along the unit axis (nx, ny, nz) of an item's solids (<paramref name="parts"/>, <see cref="PhysicsVolumes.Parts"/>)
        /// turned by <paramref name="rotation"/> round its box's middle (x, y, z), as the page draws them: their lowest and highest n·p
        /// (along the view plane's up, (0, cos p, sin p), their lowest and highest V on the page).
        /// </summary>
        public static void Extent(IReadOnlyList<PhysicsPart> parts, float x, float y, float z, PhysicsRotation rotation, float nx, float ny, float nz, out float low, out float high)
        {
            low = float.MaxValue;
            high = float.MinValue;
            Node node = default;
            for (int p = 0; p < parts.Count; p++)
            {
                Place(ref node, parts[p], x, y, z, rotation);
                node.Extent(nx, ny, nz, out float l, out float h);
                low = Math.Min(low, l);
                high = Math.Max(high, h);
            }
        }

        /// <summary>One of an item's solids where it stands: its part turned by the item's turn (and its own tilt) round the item's middle (x, y, z).</summary>
        private static void Place(ref Node node, in PhysicsPart part, float x, float y, float z, PhysicsRotation rotation)
        {
            PhysicsRotation turn = part.Tilt != 0f ? rotation.After(PhysicsRotation.About(0f, 0f, 1f, part.Tilt)) : rotation;
            (float ox, float oy, float oz) = rotation.Rotate(part.X, part.Y, part.Z);
            node.Set(part.Shape, x + ox, y + oy, z + oz, part.Width, part.Height, part.Depth, part.Foot, turn);
        }

        /// <summary>Adds a free solid (the table's parts, the acorn's).</summary>
        public void AddSolid(in VolumeSolid solid)
        {
            if (SolidCount == _solids.Length)
            {
                Array.Resize(ref _solids, _solids.Length * 2);
            }

            _solids[SolidCount] = solid;
            ref Node node = ref NewNode();
            node.Set(solid.Shape, solid.X, solid.Y, solid.Z, solid.Width, solid.Height, solid.Depth, solid.Foot, solid.Rotation);
            node.Item = -1;
            node.Part = SolidCount;
            node.Tag = solid.Tag;
            node.Shadow = solid.Shadow;
            node.Alpha = solid.Alpha;
            node.Flash = 0f;
            node.Skin = solid.Skin;
            node.Pictures = default;
            node.Ghost = false;
            SolidCount++;
        }

        /// <summary>Orders the solids far to near and paints them into <see cref="List"/>.</summary>
        public VolumeDrawList Build()
        {
            _list.Clear();
            int n = NodeCount;
            SortRoom(n);

            ItemBounds();
            _edges = 0;
            float margin = SlingshotPhysicsVolume.OutlineWidth * 2f;
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    ref Node a = ref _nodes[i];
                    ref Node b = ref _nodes[j];
                    if (a.MaxU + margin < b.MinU || b.MaxU + margin < a.MinU || a.MaxV + margin < b.MinV || b.MaxV + margin < a.MinV)
                    {
                        continue;
                    }

                    int order = Order(ref a, ref b);
                    if (order > 0)
                    {
                        Edge(i, j);
                    }
                    else if (order < 0)
                    {
                        Edge(j, i);
                    }
                }
            }

            Sort(n);
            for (int k = 0; k < n; k++)
            {
                int index = _order[k];
                ref Node node = ref _nodes[index];
                if (node.Ghost)
                {
                    _list.Add(new VolumeCommand(VolumeOp.Anchor, VolumeRole.Anchor, -1, k, -1, node.Tag, 0, 0, 0f, 0f, default));
                    continue;
                }

                _brush.Bind(ref node, k);
                _list.Note(node.Item, node.Item >= 0 ? (int)_items[node.Item].Kind : 0, node.Tag);
                if (node.Item >= 0)
                {
                    VolumeItem item = _items[node.Item];
                    _look.Decorate(_brush, item, node.Part, VolumeLayer.Behind);
                    _brush.Body();
                    _look.Decorate(_brush, item, node.Part, VolumeLayer.Front);
                }
                else
                {
                    _look.DecorateSolid(_brush, node.Tag, VolumeLayer.Behind);
                    _brush.Body();
                    _look.DecorateSolid(_brush, node.Tag, VolumeLayer.Front);
                }

                _brush.Finish();
                if ((node.Shadow & VolumeShadow.Catches) != 0)
                {
                    Shadows(ref node, k);
                }
            }

            return _list;
        }

        /// <summary>
        /// After <see cref="Build"/>: each solid drawn (no anchor), far to near, bound to the brush in turn (the brush writes its
        /// hull's points to <see cref="List"/> again): a break's cut reads their surfaces (<see cref="VolumeShards"/>).
        /// </summary>
        internal void EachSolid(Action<VolumeBrush> each)
        {
            for (int k = 0; k < NodeCount; k++)
            {
                ref Node node = ref _nodes[_order[k]];
                if (!node.Ghost)
                {
                    _brush.Bind(ref node, k);
                    each(_brush);
                }
            }
        }

        private ref Node NewNode()
        {
            if (NodeCount == _nodes.Length)
            {
                Array.Resize(ref _nodes, _nodes.Length * 2);
            }

            return ref _nodes[NodeCount++];
        }

        private IReadOnlyList<PhysicsPart> Parts(PhysicsItemKind kind, float span)
        {
            bool spans = kind == PhysicsItemKind.Plank || kind == PhysicsItemKind.Slab;
            long key = ((long)kind << 32) | (spans ? (uint)Math.Round(span * 1000f) : 0u);
            if (!_parts.TryGetValue(key, out IReadOnlyList<PhysicsPart>? parts))
            {
                parts = PhysicsVolumes.Parts(kind, spans ? span : 0f);
                _parts[key] = parts;
            }

            return parts;
        }

        private void Edge(int from, int to)
        {
            if (_edges == _edgeFrom.Length)
            {
                Array.Resize(ref _edgeFrom, _edges * 2);
                Array.Resize(ref _edgeTo, _edges * 2);
            }

            _edgeFrom[_edges] = from;
            _edgeTo[_edges] = to;
            _edges++;
        }

        /// <summary>The sort's lists, long enough for <paramref name="n"/> solids.</summary>
        private void SortRoom(int n)
        {
            if (_indegree.Length < n)
            {
                Array.Resize(ref _indegree, n * 2);
                Array.Resize(ref _order, n * 2);
                Array.Resize(ref _done, n * 2);
                Array.Resize(ref _sccIndex, n * 2);
                Array.Resize(ref _sccLow, n * 2);
                Array.Resize(ref _sccOf, n * 2);
                Array.Resize(ref _sccStack, n * 2);
                Array.Resize(ref _sccOn, n * 2);
                Array.Resize(ref _sccFed, n * 2);
            }
        }

        /// <summary>
        /// Kahn's order over the edges, the farthest ready solid first. A cycle (solids sunk into each other, or three that
        /// overlap round in a ring) is broken at its farthest solid (<see cref="CycleBreak"/>): never at one that merely waits
        /// behind a cycle, which would be pulled ahead of what it stands in front of.
        /// </summary>
        private void Sort(int n)
        {
            for (int i = 0; i < n; i++)
            {
                _indegree[i] = 0;
                _done[i] = false;
            }

            for (int e = 0; e < _edges; e++)
            {
                _indegree[_edgeTo[e]]++;
            }

            for (int k = 0; k < n; k++)
            {
                int best = -1;
                for (int i = 0; i < n; i++)
                {
                    if (!_done[i] && _indegree[i] <= 0 && (best < 0 || _nodes[i].Depth > _nodes[best].Depth + 1e-5f))
                    {
                        best = i;
                    }
                }

                if (best < 0)
                {
                    best = CycleBreak(n);
                }

                _order[k] = best;
                _done[best] = true;
                for (int e = 0; e < _edges; e++)
                {
                    if (_edgeFrom[e] == best)
                    {
                        _indegree[_edgeTo[e]]--;
                    }
                }
            }
        }

        /// <summary>
        /// Where to break a cycle once no solid left is ready: the farthest solid of a cycle that waits on nothing outside it (a
        /// strongly connected group of the solids left that no other solid left points into; one always exists).
        /// </summary>
        private int CycleBreak(int n)
        {
            for (int i = 0; i < n; i++)
            {
                _sccIndex[i] = -1;
                _sccOn[i] = false;
            }

            _sccNext = 0;
            _sccTop = 0;
            _sccCount = 0;
            for (int i = 0; i < n; i++)
            {
                if (!_done[i] && _sccIndex[i] < 0)
                {
                    Strong(i);
                }
            }

            for (int c = 0; c < _sccCount; c++)
            {
                _sccFed[c] = false;
            }

            for (int e = 0; e < _edges; e++)
            {
                int from = _edgeFrom[e], to = _edgeTo[e];
                if (!_done[from] && !_done[to] && _sccOf[from] != _sccOf[to])
                {
                    _sccFed[_sccOf[to]] = true;
                }
            }

            int best = -1;
            for (int pass = 0; pass < 2 && best < 0; pass++)
            {
                for (int i = 0; i < n; i++)
                {
                    if (_done[i] || (pass == 0 && _sccFed[_sccOf[i]]))
                    {
                        continue;
                    }

                    if (best < 0 || _nodes[i].Depth > _nodes[best].Depth + 1e-5f)
                    {
                        best = i;
                    }
                }
            }

            return best;
        }

        /// <summary>Tarjan's step from the solid <paramref name="v"/> over the solids left: their strongly connected groups.</summary>
        private void Strong(int v)
        {
            _sccIndex[v] = _sccLow[v] = _sccNext++;
            _sccStack[_sccTop++] = v;
            _sccOn[v] = true;
            for (int e = 0; e < _edges; e++)
            {
                if (_edgeFrom[e] != v || _done[_edgeTo[e]])
                {
                    continue;
                }

                int w = _edgeTo[e];
                if (_sccIndex[w] < 0)
                {
                    Strong(w);
                    _sccLow[v] = Math.Min(_sccLow[v], _sccLow[w]);
                }
                else if (_sccOn[w])
                {
                    _sccLow[v] = Math.Min(_sccLow[v], _sccIndex[w]);
                }
            }

            if (_sccLow[v] == _sccIndex[v])
            {
                int w;
                do
                {
                    w = _sccStack[--_sccTop];
                    _sccOn[w] = false;
                    _sccOf[w] = _sccCount;
                }
                while (w != v);
                _sccCount++;
            }
        }

        /// <summary>The order the sort gives solids of these depths (farther is larger) under these edges (each drawn before its other end): the tests' way in.</summary>
        internal int[] Sorted(float[] depths, (int From, int To)[] edges)
        {
            Begin();
            for (int i = 0; i < depths.Length; i++)
            {
                NewNode().Depth = depths[i];
            }

            SortRoom(depths.Length);
            _edges = 0;
            foreach ((int from, int to) in edges)
            {
                Edge(from, to);
            }

            Sort(depths.Length);
            var order = new int[depths.Length];
            Array.Copy(_order, order, depths.Length);
            return order;
        }

        /// <summary>
        /// Which of two solids that overlap on the page is drawn first: +1 the first, −1 the second, 0 either (they meet only
        /// edge on). A plane between them (from the candidate axes: their own axes, the world's up and depth, the line between
        /// their middles and their axes' cross products) puts the one on the viewer's side in front. Solids sunk into each other
        /// (a thing resting on the table or on another, a little deeper than <see cref="SlingshotPhysicsVolume.Touch"/>) go by
        /// the candidate they sink least into each other along (the one higher up in front when that is the world's up), and by
        /// the depth of their middles only when no candidate faces the viewer.
        /// </summary>
        internal static int Order(ref Node a, ref Node b)
        {
            float best = float.MaxValue, sunk = float.MaxValue;
            int result = 0, sunkResult = 0;
            bool sideways = false;
            for (int k = 0; k < 19; k++)
            {
                float nx, ny, nz;
                switch (k)
                {
                    case 0: nx = 0f; ny = 1f; nz = 0f; break;
                    case 1: nx = 0f; ny = 0f; nz = 1f; break;
                    case 2: nx = a.Ax; ny = a.Ay; nz = a.Az; break;
                    case 3: nx = a.Bx; ny = a.By; nz = a.Bz; break;
                    case 4: nx = a.Wx; ny = a.Wy; nz = a.Wz; break;
                    case 5: nx = b.Ax; ny = b.Ay; nz = b.Az; break;
                    case 6: nx = b.Bx; ny = b.By; nz = b.Bz; break;
                    case 7: nx = b.Wx; ny = b.Wy; nz = b.Wz; break;
                    case 8: nx = b.Cx - a.Cx; ny = b.Cy - a.Cy; nz = b.Cz - a.Cz; break;
                    default:
                    {
                        int i = (k - 9) / 3, j = (k - 9) % 3;
                        a.Axis(i, out float ux, out float uy, out float uz);
                        b.Axis(j, out float vx, out float vy, out float vz);
                        nx = (uy * vz) - (uz * vy);
                        ny = (uz * vx) - (ux * vz);
                        nz = (ux * vy) - (uy * vx);
                        break;
                    }
                }

                float length = (float)Math.Sqrt((nx * nx) + (ny * ny) + (nz * nz));
                if (length < 1e-4f)
                {
                    continue;
                }

                nx /= length;
                ny /= length;
                nz /= length;
                a.Extent(nx, ny, nz, out float la, out float ha);
                b.Extent(nx, ny, nz, out float lb, out float hb);
                float overlap = Math.Min(ha, hb) - Math.Max(la, lb);
                float toward = (ny * -SlingshotPhysicsVolume.Sin) + (nz * SlingshotPhysicsVolume.Cos);
                bool aNear = ((la + ha) < (lb + hb)) == (toward > 0f);
                if (overlap >= SlingshotPhysicsVolume.Touch)
                {
                    // Sunk into each other along it: kept in case nothing separates them.
                    if (Math.Abs(toward) >= 0.05f && overlap < sunk)
                    {
                        sunk = overlap;
                        sunkResult = aNear ? -1 : 1;
                    }

                    continue;
                }

                if (Math.Abs(toward) < 0.05f)
                {
                    sideways = true;
                    continue;
                }

                if (overlap < best)
                {
                    best = overlap;
                    result = aNear ? -1 : 1;
                }
            }

            if (result != 0 || sideways)
            {
                return result;
            }

            if (sunkResult != 0)
            {
                return sunkResult;
            }

            return a.Depth > b.Depth + 1e-5f ? 1 : b.Depth > a.Depth + 1e-5f ? -1 : 0;
        }

        /// <summary>Each item's world box (the union of its solids' extents), for its blob shadow.</summary>
        private void ItemBounds()
        {
            for (int i = 0; i < ItemCount * 6; i += 6)
            {
                _itemBounds[i] = _itemBounds[i + 2] = _itemBounds[i + 4] = float.MaxValue;
                _itemBounds[i + 1] = _itemBounds[i + 3] = _itemBounds[i + 5] = float.MinValue;
            }

            for (int i = 0; i < NodeCount; i++)
            {
                ref Node node = ref _nodes[i];
                node.Bounds();
                if (node.Item < 0)
                {
                    continue;
                }

                int at = node.Item * 6;
                node.Extent(1f, 0f, 0f, out float lx, out float hx);
                node.Extent(0f, 1f, 0f, out float ly, out float hy);
                node.Extent(0f, 0f, 1f, out float lz, out float hz);
                _itemBounds[at] = Math.Min(_itemBounds[at], lx);
                _itemBounds[at + 1] = Math.Max(_itemBounds[at + 1], hx);
                _itemBounds[at + 2] = Math.Min(_itemBounds[at + 2], ly);
                _itemBounds[at + 3] = Math.Max(_itemBounds[at + 3], hy);
                _itemBounds[at + 4] = Math.Min(_itemBounds[at + 4], lz);
                _itemBounds[at + 5] = Math.Max(_itemBounds[at + 5], hz);
            }
        }

        /// <summary>
        /// The blob shadows on a catcher's top (the table): one soft ellipse under each item (and each solid that casts one)
        /// whose middle is over the top and whose foot is less than <see cref="ShadowReach"/> over it, smaller and fainter the
        /// higher it is, clipped to the top.
        /// </summary>
        private void Shadows(ref Node catcher, int order)
        {
            catcher.Extent(1f, 0f, 0f, out float left, out float right);
            catcher.Extent(0f, 0f, 1f, out float front, out float back);
            catcher.Extent(0f, 1f, 0f, out _, out float top);
            Rgba color = _look.Shadow;
            for (int i = 0; i < NodeCount; i++)
            {
                float x0, x1, y0, z0, z1, alpha;
                ref Node node = ref _nodes[i];
                if (node.Item >= 0)
                {
                    if (node.Part != 0)
                    {
                        continue;
                    }

                    int at = node.Item * 6;
                    x0 = _itemBounds[at];
                    x1 = _itemBounds[at + 1];
                    y0 = _itemBounds[at + 2];
                    z0 = _itemBounds[at + 4];
                    z1 = _itemBounds[at + 5];
                    alpha = _items[node.Item].Alpha;
                }
                else if ((node.Shadow & VolumeShadow.Casts) != 0)
                {
                    node.Extent(1f, 0f, 0f, out x0, out x1);
                    node.Extent(0f, 1f, 0f, out y0, out _);
                    node.Extent(0f, 0f, 1f, out z0, out z1);
                    alpha = node.Alpha;
                }
                else
                {
                    continue;
                }

                float cx = (x0 + x1) / 2f, cz = (z0 + z1) / 2f, height = y0 - top;
                if (cx < left || cx > right || cz < front || cz > back || height < -0.2f || height > ShadowReach)
                {
                    continue;
                }

                float fade = 1f - (Math.Max(0f, height) / ShadowReach);
                float rx = (x1 - x0) * 0.5f * (0.72f + (0.28f * fade)), rz = (z1 - z0) * 0.5f * (0.72f + (0.28f * fade));
                int first = -1;
                const int points = 16;
                for (int k = 0; k < points; k++)
                {
                    double a = k * 2.0 * Math.PI / points;
                    float x = Math.Max(left, Math.Min(right, cx + (rx * (float)Math.Cos(a))));
                    float z = Math.Max(front, Math.Min(back, cz + (rz * (float)Math.Sin(a))));
                    (float u, float v, _) = PhysicsView.Project(x, top, z);
                    int index = _list.Point(u, v);
                    first = first < 0 ? index : first;
                }

                _list.Add(new VolumeCommand(VolumeOp.Fill, VolumeRole.Shadow, -1, order, node.Item, node.Part, first, points, 0f, 0f, color.WithAlpha(color.A / 255f * 0.3f * fade * alpha)));
            }
        }

        /// <summary>How high over the table an item's foot may be and still cast a blob shadow on it (cells).</summary>
        public const float ShadowReach = 1.2f;

        /// <summary>One solid placed in the world: its shape, middle, frame (three unit axes), half sizes and its page bounds.</summary>
        internal struct Node
        {
            public PhysicsPartShape Shape;
            public float Cx, Cy, Cz;
            public float Ax, Ay, Az, Bx, By, Bz, Wx, Wy, Wz;
            public float Hx, Hy, Hz, Foot;
            public int Item, Part, Tag;
            public VolumeShadow Shadow;
            public float Alpha, Flash;
            public VolumeSkin Skin;
            public VolumePictures Pictures;
            public bool Ghost;
            public float Depth, MinU, MaxU, MinV, MaxV;

            public void Set(PhysicsPartShape shape, float x, float y, float z, float width, float height, float depth, float foot, PhysicsRotation turn)
            {
                Shape = shape;
                Cx = x;
                Cy = y;
                Cz = z;
                (Ax, Ay, Az) = turn.Rotate(1f, 0f, 0f);
                (Bx, By, Bz) = turn.Rotate(0f, 1f, 0f);
                (Wx, Wy, Wz) = turn.Rotate(0f, 0f, 1f);
                Hx = width / 2f;
                Hy = height / 2f;
                Hz = (shape == PhysicsPartShape.Cylinder || shape == PhysicsPartShape.Frustum || shape == PhysicsPartShape.Sphere ? width : depth) / 2f;
                if (shape == PhysicsPartShape.Sphere)
                {
                    Hy = Hx;
                }

                Foot = shape == PhysicsPartShape.Frustum ? foot : 1f;
            }

            public void Axis(int index, out float x, out float y, out float z)
            {
                switch (index)
                {
                    case 0: x = Ax; y = Ay; z = Az; break;
                    case 1: x = Bx; y = By; z = Bz; break;
                    default: x = Wx; y = Wy; z = Wz; break;
                }
            }

            /// <summary>The solid's extent along the unit axis (nx, ny, nz): its lowest and highest n·p.</summary>
            public void Extent(float nx, float ny, float nz, out float low, out float high)
            {
                float c = (Cx * nx) + (Cy * ny) + (Cz * nz);
                float a = (Ax * nx) + (Ay * ny) + (Az * nz);
                float b = (Bx * nx) + (By * ny) + (Bz * nz);
                float w = (Wx * nx) + (Wy * ny) + (Wz * nz);
                switch (Shape)
                {
                    case PhysicsPartShape.Sphere:
                        low = c - Hx;
                        high = c + Hx;
                        return;
                    case PhysicsPartShape.Ellipsoid:
                    {
                        float e = (float)Math.Sqrt((Hx * a * Hx * a) + (Hy * b * Hy * b) + (Hz * w * Hz * w));
                        low = c - e;
                        high = c + e;
                        return;
                    }

                    case PhysicsPartShape.Cylinder:
                    case PhysicsPartShape.Frustum:
                    {
                        float radial = (float)Math.Sqrt((a * a) + (w * w));
                        float top = Hy * b, rTop = Hx * radial, rFoot = Hx * Foot * radial;
                        low = c + Math.Min(top - rTop, -top - rFoot);
                        high = c + Math.Max(top + rTop, -top + rFoot);
                        return;
                    }

                    case PhysicsPartShape.Roof:
                    {
                        // The eaves' ends and the ridge's.
                        float eave = Hx * Math.Abs(a), ridge = Hy * b, depth = Hz * Math.Abs(w);
                        low = c + Math.Min(-eave - ridge, ridge) - depth;
                        high = c + Math.Max(eave - ridge, ridge) + depth;
                        return;
                    }

                    default:
                    {
                        float e = (Hx * Math.Abs(a)) + (Hy * Math.Abs(b)) + (Hz * Math.Abs(w));
                        low = c - e;
                        high = c + e;
                        return;
                    }
                }
            }

            /// <summary>The solid's bounds on the view plane and the depth of its middle.</summary>
            public void Bounds()
            {
                Extent(1f, 0f, 0f, out MinU, out MaxU);
                Extent(0f, SlingshotPhysicsVolume.Cos, SlingshotPhysicsVolume.Sin, out MinV, out MaxV);
                Depth = (Cz * SlingshotPhysicsVolume.Cos) - (Cy * SlingshotPhysicsVolume.Sin);
            }
        }
    }

    /// <summary>
    /// Paints the solid being drawn and lets a look decorate it in its own surface coordinates (cells, in the solid's frame round
    /// its middle: x to its right, y up, z away): a box's or a roof's faces, a cylinder's or a frustum's side (an angle round its
    /// axis, 0 at +x and <see cref="Front"/> at −z, and a height) and caps, a ball's surface (directions from its middle), and
    /// free polygons and lines in its frame. What faces away is left out or pushed to the silhouette, and what lies on a face
    /// takes the face's light.
    /// </summary>
    public sealed class VolumeBrush
    {
        /// <summary>The angle round a cylinder of its side that faces the viewer when it stands upright.</summary>
        public const float Front = -(float)Math.PI / 2f;

        private const int N = SlingshotPhysicsVolume.Segments;
        private const float TwoPi = (float)(2.0 * Math.PI);

        private readonly VolumeDrawList _list;
        private VolumeRenderer.Node _node;
        private int _order;

        // The solid's vertices (world) and their projections.
        private readonly float[] _x = new float[64], _y = new float[64], _z = new float[64], _u = new float[64], _v = new float[64];
        private int _vertices;

        // A cylinder's facets: whether each faces the viewer and its light step; its visible arc.
        private readonly bool[] _facetSeen = new bool[N];
        private readonly int[] _facetStep = new int[N];
        private float _arcFrom, _arcLength;
        private readonly bool[] _faceSeen = new bool[6];

        // Scratch: the hull, sorting and a polygon being built.
        private readonly double[] _keys = new double[64];
        private readonly int[] _index = new int[64], _hull = new int[130];
        private readonly float[] _upperU = new float[96], _upperV = new float[96], _lowerU = new float[96], _lowerV = new float[96];
        private readonly int[] _rock = new int[4 * SlingshotPhysicsVolume.RockStacks * SlingshotPhysicsVolume.RockSlices];
        private readonly int[] _facetOrder = new int[SlingshotPhysicsVolume.RockStacks * SlingshotPhysicsVolume.RockSlices];
        private readonly float[] _facetDepth = new float[SlingshotPhysicsVolume.RockStacks * SlingshotPhysicsVolume.RockSlices];
        private int _hullFirst, _hullCount;

        internal VolumeBrush(VolumeDrawList list)
        {
            _list = list;
        }

        public PhysicsPartShape Shape => _node.Shape;

        /// <summary>The solid's full width, height and depth (a cylinder's width is its top's diameter) and a frustum's foot share.</summary>
        public float Width => _node.Hx * 2f;

        public float Height => _node.Hy * 2f;

        public float Depth => _node.Hz * 2f;

        public float Foot => _node.Foot;

        /// <summary>The colours the solid is drawn in.</summary>
        public VolumeSkin Skin => _node.Skin;

        /// <summary>The pictures on the solid's surfaces (none on most): a look leaves out the decorations they carry.</summary>
        public VolumePictures Pictures => _node.Pictures;

        /// <summary>A cylinder's or a frustum's radius at the height <paramref name="y"/> of its frame (a sphere's radius).</summary>
        public float Radius(float y)
        {
            if (_node.Shape != PhysicsPartShape.Frustum)
            {
                return _node.Hx;
            }

            float t = Math.Max(0f, Math.Min(1f, (y + _node.Hy) / (2f * _node.Hy)));
            return _node.Hx * (_node.Foot + ((1f - _node.Foot) * t));
        }

        /// <summary>Whether a face shows: a box's 0–5 (−x, +x, −y, +y, −z, +z), a roof's 0–4 (front, back, left, right, foot), a cylinder's foot (2) and top (3).</summary>
        public bool Visible(int face) => face >= 0 && face < 6 && _faceSeen[face];

        /// <summary>Whether a normal in the solid's frame faces the viewer.</summary>
        public bool Facing(float nx, float ny, float nz)
        {
            World(nx, ny, nz, out float x, out float y, out float z);
            return SlingshotPhysicsVolume.Facing(x, y, z);
        }

        /// <summary>A colour on a surface with the normal (nx, ny, nz) of the solid's frame.</summary>
        public Rgba Shade(Rgba color, float nx, float ny, float nz)
        {
            World(nx, ny, nz, out float x, out float y, out float z);
            float length = (float)Math.Sqrt((x * x) + (y * y) + (z * z));
            return length < 1e-6f ? color : SlingshotPhysicsVolume.Shade(color, x / length, y / length, z / length);
        }

        /// <summary>How far up the solid's own up points in the world (1 upright, 0 lying, −1 upside down).</summary>
        public float Upright => _node.By;

        // ---- Box and roof faces ----

        /// <summary>A shape on a face (its points (a, b) turned by <paramref name="turn"/>, scaled, then put at (u, v) of the face round its middle).</summary>
        public void Face(int face, float[] shape, int count, float u, float v, float scale, float turn, Rgba color) =>
            FaceShape(face, shape, count, u, v, scale, turn, color, VolumeRole.Decal, shaded: true);

        private void FaceShape(int face, float[] shape, int count, float u, float v, float scale, float turn, Rgba color, VolumeRole role, bool shaded)
        {
            if (!Visible(face))
            {
                return;
            }

            FaceFrame(face, out float ox, out float oy, out float oz, out float ux, out float uy, out float uz, out float vx, out float vy, out float vz, out Rgba lit, color);
            lit = shaded ? lit : color;
            float cos = (float)Math.Cos(turn), sin = (float)Math.Sin(turn);
            int first = -1;
            for (int i = 0; i < count; i++)
            {
                float a = shape[i * 2], b = shape[(i * 2) + 1];
                float pu = u + (((a * cos) - (b * sin)) * scale), pv = v + (((a * sin) + (b * cos)) * scale);
                int index = PointAt(ox + (pu * ux) + (pv * vx), oy + (pu * uy) + (pv * vy), oz + (pu * uz) + (pv * vz));
                first = first < 0 ? index : first;
            }

            Command(VolumeOp.Fill, role, face, first, count, 0f, 0f, lit);
        }

        /// <summary>A rectangle on a face, from (u0, v0) to (u1, v1) round its middle.</summary>
        public void FaceRect(int face, float u0, float v0, float u1, float v1, Rgba color)
        {
            if (!Visible(face))
            {
                return;
            }

            FaceFrame(face, out float ox, out float oy, out float oz, out float ux, out float uy, out float uz, out float vx, out float vy, out float vz, out Rgba lit, color);
            int first = PointAt(ox + (u0 * ux) + (v0 * vx), oy + (u0 * uy) + (v0 * vy), oz + (u0 * uz) + (v0 * vz));
            PointAt(ox + (u1 * ux) + (v0 * vx), oy + (u1 * uy) + (v0 * vy), oz + (u1 * uz) + (v0 * vz));
            PointAt(ox + (u1 * ux) + (v1 * vx), oy + (u1 * uy) + (v1 * vy), oz + (u1 * uz) + (v1 * vz));
            PointAt(ox + (u0 * ux) + (v1 * vx), oy + (u0 * uy) + (v1 * vy), oz + (u0 * uz) + (v1 * vz));
            Command(VolumeOp.Fill, VolumeRole.Decal, face, first, 4, 0f, 0f, lit);
        }

        /// <summary>A line on a face from (u0, v0) to (u1, v1), <paramref name="width"/> cells wide.</summary>
        public void FaceLine(int face, float u0, float v0, float u1, float v1, float width, Rgba color)
        {
            if (!Visible(face))
            {
                return;
            }

            FaceFrame(face, out float ox, out float oy, out float oz, out float ux, out float uy, out float uz, out float vx, out float vy, out float vz, out Rgba lit, color);
            int first = PointAt(ox + (u0 * ux) + (v0 * vx), oy + (u0 * uy) + (v0 * vy), oz + (u0 * uz) + (v0 * vz));
            PointAt(ox + (u1 * ux) + (v1 * vx), oy + (u1 * uy) + (v1 * vy), oz + (u1 * uz) + (v1 * vz));
            Command(VolumeOp.Line, VolumeRole.Decal, face, first, 2, width, 0f, lit);
        }

        /// <summary>A round spot on a face at (u, v), <paramref name="radius"/> cells.</summary>
        public void FaceDisc(int face, float u, float v, float radius, Rgba color) => Face(face, Shapes.Circle, Shapes.CircleCount, u, v, radius, 0f, color);

        /// <summary>The half width and half height of a face as its (u, v) run (a box's; a roof's slopes run up its slope).</summary>
        public (float HalfU, float HalfV) FaceSize(int face) => face switch
        {
            0 or 1 => (_node.Hz, _node.Hy),
            2 or 3 => (_node.Hx, _node.Hz),
            _ => (_node.Hx, _node.Hy),
        };

        // ---- Cylinder and frustum sides and caps ----

        /// <summary>A band round the side between the heights y0 and y1, all the way round.</summary>
        public void Band(float y0, float y1, Rgba color) => Band(y0, y1, 0f, TwoPi, color);

        /// <summary>
        /// A band round the side between the heights y0 and y1 and the angles from <paramref name="from"/> to
        /// <paramref name="to"/>, on the facets that face the viewer, in the side's light (coarser than the side's own steps:
        /// a decoration takes a few tones, not one a step).
        /// </summary>
        public void Band(float y0, float y1, float from, float to, Rgba color) => BandOn(y0, y1, from, to, color, VolumeRole.Decal, BandTones);

        /// <summary>A shape on the side: its points (along the surface, up) turned, scaled and put round the angle and height given.</summary>
        public void Sticker(float angle, float y, float[] shape, int count, float scale, float turn, Rgba color)
        {
            if (!IsRound() || !SideFacing(angle))
            {
                return;
            }

            float cos = (float)Math.Cos(turn), sin = (float)Math.Sin(turn);
            int first = -1;
            for (int i = 0; i < count; i++)
            {
                float a = shape[i * 2], b = shape[(i * 2) + 1];
                float along = ((a * cos) - (b * sin)) * scale, up = y + (((a * sin) + (b * cos)) * scale);
                float r = Radius(up);
                int index = SidePoint(Clamp(angle + (along / Math.Max(1e-3f, r))), up, r);
                first = first < 0 ? index : first;
            }

            SideNormalAt(angle, out float nx, out float ny, out float nz);
            Command(VolumeOp.Fill, VolumeRole.Decal, -1, first, count, 0f, 0f, SlingshotPhysicsVolume.Shade(color, nx, ny, nz));
        }

        /// <summary>A line on the side from (angle0, y0) to (angle1, y1) (a stave, a crack), drawn where it faces the viewer.</summary>
        public void SideLine(float angle0, float y0, float angle1, float y1, float width, Rgba color)
        {
            if (!IsRound())
            {
                return;
            }

            const int steps = 8;
            int first = -1, count = 0;
            Rgba lit = color;
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float angle = angle0 + ((angle1 - angle0) * t), y = y0 + ((y1 - y0) * t);
                bool seen = SideFacing(angle);
                if (seen)
                {
                    int index = SidePoint(angle, y, Radius(y));
                    first = count == 0 ? index : first;
                    count++;
                    if (count == 1)
                    {
                        SideNormalAt(angle, out float nx, out float ny, out float nz);
                        lit = SlingshotPhysicsVolume.Shade(color, nx, ny, nz);
                    }
                }

                if ((!seen || i == steps) && count > 0)
                {
                    if (count > 1)
                    {
                        Command(VolumeOp.Line, VolumeRole.Decal, -1, first, count, width, 0f, lit);
                    }

                    count = 0;
                }
            }
        }

        /// <summary>A shape on a cap (the top's or the foot's): its points (x, z of the frame) turned, scaled and put at (x, z).</summary>
        public void Cap(bool top, float[] shape, int count, float x, float z, float scale, float turn, Rgba color)
        {
            int face = top ? 3 : 2;
            if (!Visible(face))
            {
                return;
            }

            float y = top ? _node.Hy : -_node.Hy;
            float cos = (float)Math.Cos(turn), sin = (float)Math.Sin(turn);
            int first = -1;
            for (int i = 0; i < count; i++)
            {
                float a = shape[i * 2], b = shape[(i * 2) + 1];
                int index = LocalPoint(x + (((a * cos) - (b * sin)) * scale), y, z + (((a * sin) + (b * cos)) * scale));
                first = first < 0 ? index : first;
            }

            Command(VolumeOp.Fill, VolumeRole.Decal, face, first, count, 0f, 0f, Shade(color, 0f, top ? 1f : -1f, 0f));
        }

        /// <summary>A round spot on a cap at (x, z), <paramref name="radius"/> cells.</summary>
        public void CapDisc(bool top, float x, float z, float radius, Rgba color) => Cap(top, Shapes.Circle, Shapes.CircleCount, x, z, radius, 0f, color);

        /// <summary>A ring line on a cap round its middle, <paramref name="radius"/> cells out, <paramref name="width"/> wide.</summary>
        public void CapRing(bool top, float radius, float width, Rgba color)
        {
            int face = top ? 3 : 2;
            if (!Visible(face))
            {
                return;
            }

            float y = top ? _node.Hy : -_node.Hy;
            int first = -1;
            for (int i = 0; i < Shapes.CircleCount; i++)
            {
                int index = LocalPoint(Shapes.Circle[i * 2] * radius, y, Shapes.Circle[(i * 2) + 1] * radius);
                first = first < 0 ? index : first;
            }

            Command(VolumeOp.Stroke, VolumeRole.Decal, face, first, Shapes.CircleCount, width, 0f, Shade(color, 0f, top ? 1f : -1f, 0f));
        }

        // ---- Spheres ----

        /// <summary>
        /// The part of a ball within an angle of a direction of its frame (all points whose direction d has d·axis ≥
        /// <paramref name="cosLimit"/>): a hemisphere at 0, a cap above. Where its rim turns away, the region follows the
        /// silhouette instead, on the side that lies inside it.
        /// </summary>
        public void SphereCap(float ax, float ay, float az, float cosLimit, Rgba color)
        {
            if (_node.Shape != PhysicsPartShape.Sphere)
            {
                return;
            }

            Unit(ref ax, ref ay, ref az);
            Tangents(ax, ay, az, out float ex, out float ey, out float ez, out float fx, out float fy, out float fz);
            float sinLimit = (float)Math.Sqrt(Math.Max(0f, 1f - (cosLimit * cosLimit)));
            int start = -1;
            for (int i = 0; i < RimCount; i++)
            {
                CirclePoint(i, RimCount, ax, ay, az, ex, ey, ez, fx, fy, fz, cosLimit, sinLimit, out _rimX[i], out _rimY[i], out _rimZ[i]);
                _rimSeen[i] = Facing(_rimX[i], _rimY[i], _rimZ[i]);
                start = start < 0 && _rimSeen[i] ? i : start;
            }

            (float cu, float cv, _) = PhysicsView.Project(_node.Cx, _node.Cy, _node.Cz);
            if (start < 0)
            {
                // Its whole rim faces away: the cap is the whole disc the viewer sees, or nothing.
                World(ax, ay, az, out float wx, out float wy, out float wz);
                if ((wy * SlingshotPhysicsVolume.Sin) - (wz * SlingshotPhysicsVolume.Cos) >= cosLimit)
                {
                    Command(VolumeOp.Disc, VolumeRole.Decal, -1, _list.Point(cu, cv), 1, 0f, _node.Hx, color);
                }

                return;
            }

            int first = -1, count = 0;
            for (int i = 0; i < RimCount; i++)
            {
                int k = (start + i) % RimCount;
                if (_rimSeen[k])
                {
                    int index = SpherePoint(_rimX[k], _rimY[k], _rimZ[k], out _);
                    first = first < 0 ? index : first;
                    count++;
                    continue;
                }

                // A run of the rim that faces away: from where it leaves the silhouette to where it comes back, along the
                // silhouette's arc that lies inside the cap.
                int j = i;
                while (j + 1 < RimCount && !_rimSeen[(start + j + 1) % RimCount])
                {
                    j++;
                }

                int last = (start + j) % RimCount;
                float from = LimbAngle(_rimX[k], _rimY[k], _rimZ[k]), to = LimbAngle(_rimX[last], _rimY[last], _rimZ[last]);
                float sweep = Wrap(to - from);
                if (!InCap(from + (sweep / 2f), ax, ay, az, cosLimit))
                {
                    sweep -= TwoPi;
                }

                int steps = Math.Max(2, (int)Math.Ceiling(Math.Abs(sweep) / 0.2f));
                float r = _node.Hx;
                for (int s = 0; s <= steps; s++)
                {
                    float angle = from + (sweep * s / steps);
                    _list.Point(cu + (r * (float)Math.Cos(angle)), cv + (r * (float)Math.Sin(angle)));
                    count++;
                }

                i = j;
            }

            Command(VolumeOp.Fill, VolumeRole.Decal, -1, first, count, 0f, 0f, color);
        }

        private const int RimCount = 32;
        private readonly float[] _rimX = new float[RimCount], _rimY = new float[RimCount], _rimZ = new float[RimCount];
        private readonly bool[] _rimSeen = new bool[RimCount];

        /// <summary>The angle on the page (from the ball's middle, U to the right, V up) of a direction of the frame, pushed to the silhouette.</summary>
        private float LimbAngle(float dx, float dy, float dz)
        {
            World(dx, dy, dz, out float wx, out float wy, out float wz);
            return (float)Math.Atan2((wy * SlingshotPhysicsVolume.Cos) + (wz * SlingshotPhysicsVolume.Sin), wx);
        }

        /// <summary>Whether the silhouette's point at an angle on the page lies in the cap round the axis.</summary>
        private bool InCap(float angle, float ax, float ay, float az, float cosLimit)
        {
            // The silhouette's direction in the world: U and V of the page at that angle (V's world direction is (0, cos, sin)).
            float c = (float)Math.Cos(angle), s = (float)Math.Sin(angle);
            float wx = c, wy = s * SlingshotPhysicsVolume.Cos, wz = s * SlingshotPhysicsVolume.Sin;
            float lx = (wx * _node.Ax) + (wy * _node.Ay) + (wz * _node.Az);
            float ly = (wx * _node.Bx) + (wy * _node.By) + (wz * _node.Bz);
            float lz = (wx * _node.Wx) + (wy * _node.Wy) + (wz * _node.Wz);
            return (lx * ax) + (ly * ay) + (lz * az) >= cosLimit;
        }

        /// <summary>A shape on a ball round a direction of its frame: its points (across, up the surface, in cells) turned and scaled.</summary>
        public void SphereSticker(float ax, float ay, float az, float[] shape, int count, float scale, float turn, Rgba color)
        {
            if (!Facing(ax, ay, az))
            {
                return;
            }

            Unit(ref ax, ref ay, ref az);
            Tangents(ax, ay, az, out float ex, out float ey, out float ez, out float fx, out float fy, out float fz);
            float r = _node.Hx, cos = (float)Math.Cos(turn), sin = (float)Math.Sin(turn);
            int first = -1;
            for (int i = 0; i < count; i++)
            {
                float a = shape[i * 2], b = shape[(i * 2) + 1];
                float s = ((a * cos) - (b * sin)) * scale / r, t = ((a * sin) + (b * cos)) * scale / r;
                int index = SpherePoint(ax + (s * ex) + (t * fx), ay + (s * ey) + (t * fy), az + (s * ez) + (t * fz), out _);
                first = first < 0 ? index : first;
            }

            Command(VolumeOp.Fill, VolumeRole.Decal, -1, first, count, 0f, 0f, color);
        }

        /// <summary>A circle on a ball round an axis of its frame, at the angle whose cosine is <paramref name="cosLat"/> (0: a great circle), stroked where it faces the viewer.</summary>
        public void SphereCircle(float ax, float ay, float az, float cosLat, float width, Rgba color)
        {
            Unit(ref ax, ref ay, ref az);
            Tangents(ax, ay, az, out float ex, out float ey, out float ez, out float fx, out float fy, out float fz);
            float sinLat = (float)Math.Sqrt(Math.Max(0f, 1f - (cosLat * cosLat)));
            const int count = 36;

            // Start where the circle faces away, so a run never wraps; all of it facing the viewer is one closed line.
            int start = -1;
            for (int i = 0; i < count && start < 0; i++)
            {
                CirclePoint(i, count, ax, ay, az, ex, ey, ez, fx, fy, fz, cosLat, sinLat, out float dx, out float dy, out float dz);
                start = Facing(dx, dy, dz) ? -1 : i;
            }

            int first = -1, run = 0;
            for (int i = 0; i <= count; i++)
            {
                int k = start < 0 ? i : (start + i) % count;
                CirclePoint(k, count, ax, ay, az, ex, ey, ez, fx, fy, fz, cosLat, sinLat, out float dx, out float dy, out float dz);
                bool seen = (start < 0 && i < count) || (start >= 0 && i > 0 && Facing(dx, dy, dz));
                if (seen)
                {
                    int index = SpherePoint(dx, dy, dz, out _);
                    first = run == 0 ? index : first;
                    run++;
                    continue;
                }

                if (run > 1)
                {
                    Command(start < 0 ? VolumeOp.Stroke : VolumeOp.Line, VolumeRole.Decal, -1, first, run, width, 0f, color);
                }

                run = 0;
            }
        }

        private static void CirclePoint(int i, int count, float ax, float ay, float az, float ex, float ey, float ez, float fx, float fy, float fz, float cosLat, float sinLat, out float dx, out float dy, out float dz)
        {
            double phi = i * 2.0 * Math.PI / count;
            float c = (float)Math.Cos(phi), s = (float)Math.Sin(phi);
            dx = (cosLat * ax) + (sinLat * ((c * ex) + (s * fx)));
            dy = (cosLat * ay) + (sinLat * ((c * ey) + (s * fy)));
            dz = (cosLat * az) + (sinLat * ((c * ez) + (s * fz)));
        }

        /// <summary>A line over a ball through directions of its frame (x, y, z triples), drawn where it faces the viewer.</summary>
        public void SpherePath(float[] directions, int count, float width, Rgba color)
        {
            int first = -1, run = 0;
            for (int i = 0; i <= count; i++)
            {
                bool seen = i < count && Facing(directions[i * 3], directions[(i * 3) + 1], directions[(i * 3) + 2]);
                if (seen)
                {
                    int index = SpherePoint(directions[i * 3], directions[(i * 3) + 1], directions[(i * 3) + 2], out _);
                    first = run == 0 ? index : first;
                    run++;
                    continue;
                }

                if (run > 1)
                {
                    Command(VolumeOp.Line, VolumeRole.Decal, -1, first, run, width, 0f, color);
                }

                run = 0;
            }
        }

        // ---- Free shapes in the solid's frame ----

        /// <summary>A flat polygon through points of the solid's frame (x, y, z triples), in one colour.</summary>
        public void Poly(float[] points, int count, Rgba color)
        {
            int first = -1;
            for (int i = 0; i < count; i++)
            {
                int index = LocalPoint(points[i * 3], points[(i * 3) + 1], points[(i * 3) + 2]);
                first = first < 0 ? index : first;
            }

            Command(VolumeOp.Fill, VolumeRole.Decal, -1, first, count, 0f, 0f, color);
        }

        /// <summary>A line through points of the solid's frame (x, y, z triples), <paramref name="width"/> cells wide.</summary>
        public void Line(float[] points, int count, float width, Rgba color)
        {
            int first = -1;
            for (int i = 0; i < count; i++)
            {
                int index = LocalPoint(points[i * 3], points[(i * 3) + 1], points[(i * 3) + 2]);
                first = first < 0 ? index : first;
            }

            Command(VolumeOp.Line, VolumeRole.Decal, -1, first, count, width, 0f, color);
        }

        /// <summary>A line between two points of the solid's frame.</summary>
        public void Line(float x0, float y0, float z0, float x1, float y1, float z1, float width, Rgba color)
        {
            int first = LocalPoint(x0, y0, z0);
            LocalPoint(x1, y1, z1);
            Command(VolumeOp.Line, VolumeRole.Decal, -1, first, 2, width, 0f, color);
        }

        /// <summary>A disc in the solid's frame: its middle, its normal and its radius (an ellipse on the page).</summary>
        public void Disc(float x, float y, float z, float nx, float ny, float nz, float radius, Rgba color, bool outline = false, float width = 0f)
        {
            Unit(ref nx, ref ny, ref nz);
            Tangents(nx, ny, nz, out float ex, out float ey, out float ez, out float fx, out float fy, out float fz);
            int first = -1;
            for (int i = 0; i < Shapes.CircleCount; i++)
            {
                float a = Shapes.Circle[i * 2] * radius, b = Shapes.Circle[(i * 2) + 1] * radius;
                int index = LocalPoint(x + (a * ex) + (b * fx), y + (a * ey) + (b * fy), z + (a * ez) + (b * fz));
                first = first < 0 ? index : first;
            }

            Command(outline ? VolumeOp.Stroke : VolumeOp.Fill, VolumeRole.Decal, -1, first, Shapes.CircleCount, width, 0f, color);
        }

        /// <summary>
        /// A shape facing the viewer at a point of the solid's frame (a flower's head, a leaf, a drop that would vanish edge
        /// on): its points (cells on the page, y up) turned by <paramref name="turn"/> and, with <paramref name="roll"/>, by the
        /// solid's own turn on the page.
        /// </summary>
        public void Billboard(float x, float y, float z, float[] shape, int count, float scale, float turn, Rgba color, bool roll = true)
        {
            (float u, float v) = Project(x, y, z);
            float angle = turn + (roll ? Roll : 0f);
            float cos = (float)Math.Cos(angle), sin = (float)Math.Sin(angle);
            int first = -1;
            for (int i = 0; i < count; i++)
            {
                float a = shape[i * 2], b = shape[(i * 2) + 1];
                int index = _list.Point(u + (((a * cos) - (b * sin)) * scale), v + (((a * sin) + (b * cos)) * scale));
                first = first < 0 ? index : first;
            }

            Command(VolumeOp.Fill, VolumeRole.Decal, -1, first, count, 0f, 0f, color);
        }

        /// <summary>How far the solid's own up is turned on the page (radians, counter-clockwise; 0 upright).</summary>
        public float Roll => (float)Math.Atan2(-_node.Bx, (_node.By * SlingshotPhysicsVolume.Cos) + (_node.Bz * SlingshotPhysicsVolume.Sin));

        /// <summary>The turn that makes a <see cref="Cap"/> shape's up (+y of its points) point up on the page.</summary>
        public float CapTurn
        {
            get
            {
                float av = (_node.Ay * SlingshotPhysicsVolume.Cos) + (_node.Az * SlingshotPhysicsVolume.Sin);
                float wv = (_node.Wy * SlingshotPhysicsVolume.Cos) + (_node.Wz * SlingshotPhysicsVolume.Sin);
                return (av * av) + (wv * wv) < 1e-8f ? 0f : (float)Math.Atan2(-av, wv);
            }
        }

        /// <summary>Where a point of the solid's frame shows on the view plane.</summary>
        public (float U, float V) Project(float x, float y, float z)
        {
            ToWorld(x, y, z, out float wx, out float wy, out float wz);
            (float u, float v, _) = PhysicsView.Project(wx, wy, wz);
            return (u, v);
        }

        /// <summary>The outline width (cells), for a look's lines that should read as part of the outline.</summary>
        public float OutlineWidth => SlingshotPhysicsVolume.OutlineWidth;

        // ---- The renderer's side ----

        internal void Bind(ref VolumeRenderer.Node node, int order)
        {
            _node = node;
            _order = order;
            _vertices = 0;
            for (int f = 0; f < 6; f++)
            {
                _faceSeen[f] = false;
            }

            switch (node.Shape)
            {
                case PhysicsPartShape.Box:
                    BoxVertices();
                    for (int f = 0; f < 6; f++)
                    {
                        BoxNormal(f, out float nx, out float ny, out float nz);
                        _faceSeen[f] = SlingshotPhysicsVolume.Facing(nx, ny, nz);
                    }

                    break;
                case PhysicsPartShape.Roof:
                    RoofVertices();
                    for (int f = 0; f < 5; f++)
                    {
                        RoofNormal(f, out float nx, out float ny, out float nz);
                        _faceSeen[f] = SlingshotPhysicsVolume.Facing(nx, ny, nz);
                    }

                    break;
                case PhysicsPartShape.Cylinder:
                case PhysicsPartShape.Frustum:
                    RoundVertices();
                    break;
                case PhysicsPartShape.Ellipsoid:
                    RockVertices();
                    break;
            }

            if (node.Shape != PhysicsPartShape.Sphere)
            {
                Hull();
            }
        }

        /// <summary>The solid itself: outline, base, faces, creases, and its gloss for a ball (the shading of a ball comes after its decorations, in <see cref="Finish"/>).</summary>
        internal void Body()
        {
            Rgba outline = _node.Skin.Outline;
            float width = SlingshotPhysicsVolume.OutlineWidth;
            if (_node.Shape == PhysicsPartShape.Sphere)
            {
                (float u, float v, _) = PhysicsView.Project(_node.Cx, _node.Cy, _node.Cz);
                int centre = _list.Point(u, v);
                Command(VolumeOp.Ring, VolumeRole.Outline, -1, centre, 1, width * 2f, _node.Hx, outline);
                Command(VolumeOp.Disc, VolumeRole.Base, -1, centre, 1, 0f, _node.Hx, _node.Skin.Side);
                return;
            }

            Command(VolumeOp.Stroke, VolumeRole.Outline, -1, _hullFirst, _hullCount, width * 2f, 0f, outline);
            Command(VolumeOp.Fill, VolumeRole.Base, -1, _hullFirst, _hullCount, 0f, 0f, _node.Skin.Side);
            switch (_node.Shape)
            {
                case PhysicsPartShape.Box:
                    BoxFaces();
                    break;
                case PhysicsPartShape.Roof:
                    RoofFaces();
                    break;
                case PhysicsPartShape.Cylinder:
                case PhysicsPartShape.Frustum:
                    RoundFaces();
                    break;
                case PhysicsPartShape.Ellipsoid:
                    RockFaces();
                    break;
            }

            if (_node.Pictures.Any && IsRound())
            {
                // The pictures' triangles are not smoothed: a thin line along the silhouette hides their edges there.
                Command(VolumeOp.Stroke, VolumeRole.Seal, -1, _hullFirst, _hullCount, SlingshotPhysicsVolume.SealWidth, 0f, outline);
            }
        }

        /// <summary>After the decorations: a ball's shading, the gloss, the flash.</summary>
        internal void Finish()
        {
            float gloss = _node.Skin.Gloss;
            if (_node.Shape == PhysicsPartShape.Sphere)
            {
                SphereShading(gloss);
            }
            else if (gloss > 0f)
            {
                Gloss(gloss);
            }

            if (_node.Flash > 0f)
            {
                Rgba white = Rgba.White.WithAlpha(0.62f * Math.Min(1f, _node.Flash));
                if (_node.Shape == PhysicsPartShape.Sphere)
                {
                    (float u, float v, _) = PhysicsView.Project(_node.Cx, _node.Cy, _node.Cz);
                    Command(VolumeOp.Disc, VolumeRole.Flash, -1, _list.Point(u, v), 1, 0f, _node.Hx, white);
                }
                else
                {
                    Command(VolumeOp.Fill, VolumeRole.Flash, -1, _hullFirst, _hullCount, 0f, 0f, white);
                }
            }
        }

        private void Command(VolumeOp op, VolumeRole role, int face, int first, int count, float width, float radius, Rgba color, int texture = -1)
        {
            if (count <= 0 || first < 0)
            {
                return;
            }

            float alpha = _node.Alpha;
            Rgba shown = alpha >= 1f ? color : color.WithAlpha(color.A / 255f * Math.Max(0f, alpha));
            _list.Add(new VolumeCommand(op, role, face, _order, _node.Item, _node.Item >= 0 ? _node.Part : _node.Tag, first, count, width, radius, shown, texture));
        }

        // ---- Frames and points ----

        private void World(float x, float y, float z, out float wx, out float wy, out float wz)
        {
            wx = (x * _node.Ax) + (y * _node.Bx) + (z * _node.Wx);
            wy = (x * _node.Ay) + (y * _node.By) + (z * _node.Wy);
            wz = (x * _node.Az) + (y * _node.Bz) + (z * _node.Wz);
        }

        private void ToWorld(float x, float y, float z, out float wx, out float wy, out float wz)
        {
            World(x, y, z, out wx, out wy, out wz);
            wx += _node.Cx;
            wy += _node.Cy;
            wz += _node.Cz;
        }

        private int LocalPoint(float x, float y, float z)
        {
            ToWorld(x, y, z, out float wx, out float wy, out float wz);
            return _list.Point(wx, (wy * SlingshotPhysicsVolume.Cos) + (wz * SlingshotPhysicsVolume.Sin));
        }

        private int PointAt(float wx, float wy, float wz) => _list.Point(wx, (wy * SlingshotPhysicsVolume.Cos) + (wz * SlingshotPhysicsVolume.Sin));

        private int Vertex(float x, float y, float z)
        {
            ToWorld(x, y, z, out float wx, out float wy, out float wz);
            int i = _vertices++;
            _x[i] = wx;
            _y[i] = wy;
            _z[i] = wz;
            _u[i] = wx;
            _v[i] = (wy * SlingshotPhysicsVolume.Cos) + (wz * SlingshotPhysicsVolume.Sin);
            return i;
        }

        private int Emit(int vertex) => _list.Point(_u[vertex], _v[vertex]);

        private static void Unit(ref float x, ref float y, ref float z)
        {
            float length = (float)Math.Sqrt((x * x) + (y * y) + (z * z));
            if (length > 1e-6f)
            {
                x /= length;
                y /= length;
                z /= length;
            }
        }

        /// <summary>Two unit tangents across a unit direction: the first to its right, the second up (as the direction's own frame sees it).</summary>
        private static void Tangents(float ax, float ay, float az, out float ex, out float ey, out float ez, out float fx, out float fy, out float fz)
        {
            float upX = 0f, upY = 1f, upZ = 0f;
            if (Math.Abs(ay) > 0.9f)
            {
                upY = 0f;
                upZ = ay > 0f ? 1f : -1f;
            }

            ex = (ay * upZ) - (az * upY);
            ey = (az * upX) - (ax * upZ);
            ez = (ax * upY) - (ay * upX);
            Unit(ref ex, ref ey, ref ez);
            fx = (ey * az) - (ez * ay);
            fy = (ez * ax) - (ex * az);
            fz = (ex * ay) - (ey * ax);
        }

        // ---- Boxes ----

        private void BoxVertices()
        {
            for (int i = 0; i < 8; i++)
            {
                Vertex((i & 1) != 0 ? _node.Hx : -_node.Hx, (i & 2) != 0 ? _node.Hy : -_node.Hy, (i & 4) != 0 ? _node.Hz : -_node.Hz);
            }
        }

        private static readonly int[] BoxCorners = { 0, 2, 6, 4, 1, 3, 7, 5, 0, 1, 5, 4, 2, 3, 7, 6, 0, 1, 3, 2, 4, 5, 7, 6 };

        // The twelve edges: two corners and the two faces they part.
        private static readonly int[] BoxEdges =
        {
            0, 1, 2, 4, 2, 3, 3, 4, 4, 5, 2, 5, 6, 7, 3, 5,
            0, 2, 0, 4, 1, 3, 1, 4, 4, 6, 0, 5, 5, 7, 1, 5,
            0, 4, 0, 2, 1, 5, 1, 2, 2, 6, 0, 3, 3, 7, 1, 3,
        };

        private void BoxNormal(int face, out float nx, out float ny, out float nz)
        {
            float sign = (face & 1) == 0 ? -1f : 1f;
            _node.Axis(face / 2, out nx, out ny, out nz);
            nx *= sign;
            ny *= sign;
            nz *= sign;
        }

        private void BoxFaces()
        {
            for (int f = 0; f < 6; f++)
            {
                if (!_faceSeen[f])
                {
                    continue;
                }

                BoxNormal(f, out float nx, out float ny, out float nz);
                Rgba color = f == 3 ? _node.Skin.Top : f == 2 ? _node.Skin.Foot : _node.Skin.Side;
                int first = Emit(BoxCorners[f * 4]);
                Emit(BoxCorners[(f * 4) + 1]);
                Emit(BoxCorners[(f * 4) + 2]);
                Emit(BoxCorners[(f * 4) + 3]);
                Command(VolumeOp.Fill, VolumeRole.Face, f, first, 4, 0f, 0f, SlingshotPhysicsVolume.Shade(color, nx, ny, nz));
            }

            Rgba crease = _node.Skin.Outline.WithAlpha(_node.Skin.Outline.A / 255f * 0.55f);
            for (int e = 0; e < 12; e++)
            {
                if (_faceSeen[BoxEdges[(e * 4) + 2]] && _faceSeen[BoxEdges[(e * 4) + 3]])
                {
                    int first = Emit(BoxEdges[e * 4]);
                    Emit(BoxEdges[(e * 4) + 1]);
                    Command(VolumeOp.Line, VolumeRole.Crease, -1, first, 2, SlingshotPhysicsVolume.CreaseWidth, 0f, crease);
                }
            }
        }

        /// <summary>A face's middle (world) and its u and v directions, and the colour lit as it.</summary>
        private void FaceFrame(int face, out float ox, out float oy, out float oz, out float ux, out float uy, out float uz, out float vx, out float vy, out float vz, out Rgba lit, Rgba color)
        {
            float lx, ly, lz, au, bu, cu, av, bv, cv;
            if (_node.Shape == PhysicsPartShape.Roof)
            {
                RoofFace(face, out lx, out ly, out lz, out au, out bu, out cu, out av, out bv, out cv);
            }
            else
            {
                // (u, v) on each face as it is seen from outside: x right on the front, up the face, away on the top.
                (lx, ly, lz, au, bu, cu, av, bv, cv) = face switch
                {
                    0 => (-_node.Hx, 0f, 0f, 0f, 0f, -1f, 0f, 1f, 0f),
                    1 => (_node.Hx, 0f, 0f, 0f, 0f, 1f, 0f, 1f, 0f),
                    2 => (0f, -_node.Hy, 0f, 1f, 0f, 0f, 0f, 0f, -1f),
                    3 => (0f, _node.Hy, 0f, 1f, 0f, 0f, 0f, 0f, 1f),
                    4 => (0f, 0f, -_node.Hz, 1f, 0f, 0f, 0f, 1f, 0f),
                    _ => (0f, 0f, _node.Hz, -1f, 0f, 0f, 0f, 1f, 0f),
                };
            }

            ToWorld(lx, ly, lz, out ox, out oy, out oz);
            World(au, bu, cu, out ux, out uy, out uz);
            World(av, bv, cv, out vx, out vy, out vz);
            if (_node.Shape == PhysicsPartShape.Roof)
            {
                RoofNormal(face, out float nx, out float ny, out float nz);
                lit = SlingshotPhysicsVolume.Shade(color, nx, ny, nz);
            }
            else
            {
                BoxNormal(face, out float nx, out float ny, out float nz);
                lit = SlingshotPhysicsVolume.Shade(color, nx, ny, nz);
            }
        }

        // ---- Roofs ----

        private void RoofVertices()
        {
            float hx = _node.Hx, hy = _node.Hy, hz = _node.Hz;
            Vertex(-hx, -hy, -hz); // 0 eave left, front
            Vertex(hx, -hy, -hz); // 1 eave right, front
            Vertex(0f, hy, -hz); // 2 ridge, front
            Vertex(-hx, -hy, hz); // 3 eave left, back
            Vertex(hx, -hy, hz); // 4 eave right, back
            Vertex(0f, hy, hz); // 5 ridge, back
        }

        // The roof's faces as vertex lists (front, back, left slope, right slope, foot), a count before each.
        private static readonly int[] RoofCorners = { 3, 0, 1, 2, 3, 3, 4, 5, 4, 0, 2, 5, 3, 4, 1, 2, 5, 4, 4, 0, 1, 4, 3 };

        private static readonly int[] RoofEdges =
        {
            2, 5, 2, 3, 0, 3, 2, 4, 1, 4, 3, 4, 0, 2, 0, 2, 1, 2, 0, 3, 3, 5, 1, 2, 4, 5, 1, 3, 0, 1, 0, 4, 3, 4, 1, 4,
        };

        private void RoofNormal(int face, out float nx, out float ny, out float nz)
        {
            float hx = _node.Hx, hy = _node.Hy;
            float lx, ly, lz;
            switch (face)
            {
                case 0: lx = 0f; ly = 0f; lz = -1f; break;
                case 1: lx = 0f; ly = 0f; lz = 1f; break;
                case 2: lx = -2f * hy; ly = hx; lz = 0f; break;
                case 3: lx = 2f * hy; ly = hx; lz = 0f; break;
                default: lx = 0f; ly = -1f; lz = 0f; break;
            }

            Unit(ref lx, ref ly, ref lz);
            World(lx, ly, lz, out nx, out ny, out nz);
        }

        /// <summary>A roof face's middle in the frame and its (u, v) directions: the gables as a box's front and back, the slopes up their slope.</summary>
        private void RoofFace(int face, out float lx, out float ly, out float lz, out float au, out float bu, out float cu, out float av, out float bv, out float cv)
        {
            float hx = _node.Hx, hy = _node.Hy, hz = _node.Hz;
            float slope = (float)Math.Sqrt((hx * hx) + (4f * hy * hy));
            switch (face)
            {
                case 0:
                    (lx, ly, lz, au, bu, cu, av, bv, cv) = (0f, -hy / 3f, -hz, 1f, 0f, 0f, 0f, 1f, 0f);
                    return;
                case 1:
                    (lx, ly, lz, au, bu, cu, av, bv, cv) = (0f, -hy / 3f, hz, -1f, 0f, 0f, 0f, 1f, 0f);
                    return;
                case 2:
                    (lx, ly, lz, au, bu, cu, av, bv, cv) = (-hx / 2f, 0f, 0f, 0f, 0f, -1f, hx / slope, 2f * hy / slope, 0f);
                    return;
                case 3:
                    (lx, ly, lz, au, bu, cu, av, bv, cv) = (hx / 2f, 0f, 0f, 0f, 0f, 1f, -hx / slope, 2f * hy / slope, 0f);
                    return;
                default:
                    (lx, ly, lz, au, bu, cu, av, bv, cv) = (0f, -hy, 0f, 1f, 0f, 0f, 0f, 0f, -1f);
                    return;
            }
        }

        private void RoofFaces()
        {
            int at = 0;
            for (int f = 0; f < 5; f++)
            {
                int count = RoofCorners[at];
                if (_faceSeen[f])
                {
                    RoofNormal(f, out float nx, out float ny, out float nz);
                    Rgba color = f == 2 || f == 3 ? _node.Skin.Top : f == 4 ? _node.Skin.Foot : _node.Skin.Side;
                    int first = -1;
                    for (int i = 0; i < count; i++)
                    {
                        int index = Emit(RoofCorners[at + 1 + i]);
                        first = first < 0 ? index : first;
                    }

                    Command(VolumeOp.Fill, VolumeRole.Face, f, first, count, 0f, 0f, SlingshotPhysicsVolume.Shade(color, nx, ny, nz));
                }

                at += count + 1;
            }

            Rgba crease = _node.Skin.Outline.WithAlpha(_node.Skin.Outline.A / 255f * 0.55f);
            for (int e = 0; e < 9; e++)
            {
                if (_faceSeen[RoofEdges[(e * 4) + 2]] && _faceSeen[RoofEdges[(e * 4) + 3]])
                {
                    int first = Emit(RoofEdges[e * 4]);
                    Emit(RoofEdges[(e * 4) + 1]);
                    Command(VolumeOp.Line, VolumeRole.Crease, -1, first, 2, SlingshotPhysicsVolume.CreaseWidth, 0f, crease);
                }
            }
        }

        // ---- Cylinders and frustums ----

        private bool IsRound() => _node.Shape == PhysicsPartShape.Cylinder || _node.Shape == PhysicsPartShape.Frustum;

        // The ring's angles' cosines and sines (N + 1, the last again the first), and the facets' middles'.
        private static readonly float[] RingCos = Trig(N + 1, 0.0, true), RingSin = Trig(N + 1, 0.0, false);
        private static readonly float[] MidCos = Trig(N, 0.5, true), MidSin = Trig(N, 0.5, false);

        private static float[] Trig(int count, double offset, bool cosine)
        {
            var values = new float[count];
            for (int k = 0; k < count; k++)
            {
                double a = (k + offset) * 2.0 * Math.PI / N;
                values[k] = (float)(cosine ? Math.Cos(a) : Math.Sin(a));
            }

            return values;
        }

        /// <summary>The ring vertices (the top's 0..N−1, the foot's N..2N−1), each facet's sight and light step, and the caps' sight.</summary>
        private void RoundVertices()
        {
            float rTop = _node.Hx, rFoot = _node.Hx * _node.Foot, hy = _node.Hy;
            for (int k = 0; k < N; k++)
            {
                Vertex(rTop * RingCos[k], hy, rTop * RingSin[k]);
            }

            for (int k = 0; k < N; k++)
            {
                Vertex(rFoot * RingCos[k], -hy, rFoot * RingSin[k]);
            }

            float lean = (_node.Hx - (_node.Hx * _node.Foot)) / (2f * _node.Hy);
            int firstHidden = -1;
            for (int k = 0; k < N; k++)
            {
                float lx = MidCos[k], ly = -lean, lz = MidSin[k];
                Unit(ref lx, ref ly, ref lz);
                World(lx, ly, lz, out float nx, out float ny, out float nz);
                _facetSeen[k] = SlingshotPhysicsVolume.Facing(nx, ny, nz);
                _facetStep[k] = (int)Math.Round(SlingshotPhysicsVolume.Light(nx, ny, nz) * SlingshotPhysicsVolume.Steps);
                if (!_facetSeen[k] && firstHidden < 0)
                {
                    firstHidden = k;
                }
            }

            // The arc of facets that face the viewer (one run: the solid is convex).
            _arcFrom = 0f;
            _arcLength = 0f;
            int start = firstHidden < 0 ? 0 : firstHidden;
            for (int i = 1; i <= N; i++)
            {
                int k = (start + i) % N;
                if (_facetSeen[k])
                {
                    if (_arcLength == 0f)
                    {
                        _arcFrom = k * TwoPi / N;
                    }

                    _arcLength += TwoPi / N;
                }
                else if (_arcLength > 0f)
                {
                    break;
                }
            }

            World(0f, 1f, 0f, out float tx, out float ty, out float tz);
            _faceSeen[3] = SlingshotPhysicsVolume.Facing(tx, ty, tz);
            _faceSeen[2] = SlingshotPhysicsVolume.Facing(-tx, -ty, -tz);
        }

        /// <summary>The world normal of the side at an angle round the axis (a frustum's leans with its side).</summary>
        private void SideNormalAt(float angle, out float nx, out float ny, out float nz)
        {
            float lean = (_node.Hx - (_node.Hx * _node.Foot)) / (2f * _node.Hy);
            float lx = (float)Math.Cos(angle), ly = -lean, lz = (float)Math.Sin(angle);
            Unit(ref lx, ref ly, ref lz);
            World(lx, ly, lz, out nx, out ny, out nz);
        }

        private bool SideFacing(float angle)
        {
            SideNormalAt(angle, out float nx, out float ny, out float nz);
            return SlingshotPhysicsVolume.Facing(nx, ny, nz);
        }

        /// <summary>An angle moved into the visible arc (a sticker's points past the silhouette stay on it).</summary>
        private float Clamp(float angle)
        {
            if (_arcLength <= 0f || _arcLength >= TwoPi - 1e-4f)
            {
                return angle;
            }

            float d = Wrap(angle - _arcFrom);
            if (d <= _arcLength)
            {
                return angle;
            }

            return d - _arcLength < TwoPi - d ? _arcFrom + _arcLength : _arcFrom;
        }

        private static float Wrap(float angle)
        {
            angle %= TwoPi;
            return angle < 0f ? angle + TwoPi : angle;
        }

        /// <summary>A point of the side on the true circle (a sticker's).</summary>
        private int SidePoint(float angle, float y, float r) => LocalPoint(r * (float)Math.Cos(angle), y, r * (float)Math.Sin(angle));

        /// <summary>A point on facet k's plane at the angle given (within it) and the height y.</summary>
        private void FacetPoint(int k, float angle, float y, out float u, out float v)
        {
            float step = TwoPi / N, a0 = k * step;
            float t = Math.Max(0f, Math.Min(1f, (angle - a0) / step));
            float r = Radius(y);
            float x0 = r * RingCos[k], z0 = r * RingSin[k];
            float x1 = r * RingCos[k + 1], z1 = r * RingSin[k + 1];
            ToWorld(x0 + ((x1 - x0) * t), y, z0 + ((z1 - z0) * t), out float wx, out float wy, out float wz);
            u = wx;
            v = (wy * SlingshotPhysicsVolume.Cos) + (wz * SlingshotPhysicsVolume.Sin);
        }

        private void RoundFaces()
        {
            // The side, run by run of facets in one light step; under a picture its own colour (the hull's base), the picture,
            // then the light laid over both in the same runs.
            VolumePictures pictures = _node.Pictures;
            if (pictures.Side >= 0)
            {
                SideMesh(pictures.Side);
                BandOn(-_node.Hy, _node.Hy, 0f, TwoPi, Rgba.White, VolumeRole.Shading, 1, overlay: true);
            }
            else
            {
                BandOn(-_node.Hy, _node.Hy, 0f, TwoPi, _node.Skin.Side, VolumeRole.Face, 1);
            }

            Rgba crease = _node.Skin.Outline.WithAlpha(_node.Skin.Outline.A / 255f * 0.55f);
            for (int c = 0; c < 2; c++)
            {
                bool top = c == 1;
                if (!_faceSeen[top ? 3 : 2])
                {
                    continue;
                }

                int first = -1;
                for (int k = 0; k < N; k++)
                {
                    int index = Emit(top ? k : N + k);
                    first = first < 0 ? index : first;
                }

                Rgba color = top ? _node.Skin.Top : _node.Skin.Foot;
                int picture = top ? pictures.Top : pictures.Foot;
                if (picture >= 0)
                {
                    Command(VolumeOp.Fill, VolumeRole.Cap, top ? 3 : 2, first, N, 0f, 0f, color);
                    CapMesh(top, picture, color);
                    Rgba light = CapLight(top);
                    if (light.A > 0)
                    {
                        Command(VolumeOp.Fill, VolumeRole.Shading, top ? 3 : 2, first, N, 0f, 0f, light);
                    }
                }
                else
                {
                    Command(VolumeOp.Fill, VolumeRole.Cap, top ? 3 : 2, first, N, 0f, 0f, Shade(color, 0f, top ? 1f : -1f, 0f));
                }

                Command(VolumeOp.Stroke, VolumeRole.Crease, top ? 3 : 2, first, N, SlingshotPhysicsVolume.CreaseWidth, 0f, crease);
            }
        }

        // ---- Pictures on a round part ----

        /// <summary>
        /// Where a ring vertex k (0 to N; N is 0 again) lies round a side picture: 0.5 at the front (−z, k = 3N/4), rising to the
        /// right as the viewer sees the front, 0 and 1 at the back (+z), where a wrap's two ends meet.
        /// </summary>
        internal static float WrapU(int k) => (((k - (N / 4)) % N) + N) % N / (float)N;

        /// <summary>A facet's run round a side picture: from its ring vertex k to k + 1 (1, not 0, where it ends at the back).</summary>
        internal static void FacetWrap(int k, out float from, out float to)
        {
            from = WrapU(k);
            to = WrapU(k + 1);
            if (to <= from)
            {
                to = 1f;
            }
        }

        /// <summary>
        /// The side picture's window on the side: round it from <paramref name="u0"/> to <paramref name="u1"/> (<see cref="WrapU"/>,
        /// about the front), down it from <paramref name="t0"/> to <paramref name="t1"/> (shares of the side's height from its top).
        /// A label's width round the side comes from its aspect and the height it takes on this part, at the radius of its
        /// middle, so the same picture fits any size.
        /// </summary>
        internal void SideWindow(out float u0, out float u1, out float t0, out float t1)
        {
            VolumePictures pictures = _node.Pictures;
            t0 = Math.Max(0f, Math.Min(1f, pictures.SideTop));
            t1 = Math.Max(t0 + 1e-3f, Math.Min(1f, pictures.SideBottom));
            if (pictures.SideAspect <= 0f)
            {
                u0 = 0f;
                u1 = 1f;
                return;
            }

            float height = 2f * _node.Hy, middle = _node.Hy - ((t0 + t1) / 2f * height);
            float across = Math.Min(1f, (t1 - t0) * height * pictures.SideAspect / (TwoPi * Math.Max(1e-3f, Radius(middle))));
            u0 = 0.5f - (across / 2f);
            u1 = 0.5f + (across / 2f);
        }

        /// <summary>The point of facet k's plane at <paramref name="along"/> (0 at ring vertex k, 1 at k + 1) and <paramref name="down"/> (0 the top ring, 1 the foot's).</summary>
        internal void FacetAt(int k, float along, float down, out float u, out float v)
        {
            int a = k % N, b = (k + 1) % N;
            float tu = _u[a] + ((_u[b] - _u[a]) * along), tv = _v[a] + ((_v[b] - _v[a]) * along);
            float fu = _u[N + a] + ((_u[N + b] - _u[N + a]) * along), fv = _v[N + a] + ((_v[N + b] - _v[N + a]) * along);
            u = tu + ((fu - tu) * down);
            v = tv + ((fv - tv) * down);
        }

        /// <summary>
        /// The side's picture over the facets that face the viewer: in each, the quad its window covers (two triangles a facet,
        /// cut where the window starts and ends round the side), with the picture's coordinates.
        /// </summary>
        private void SideMesh(int picture)
        {
            SideWindow(out float w0, out float w1, out float t0, out float t1);
            int first = -1, count = 0;
            for (int k = 0; k < N; k++)
            {
                if (!_facetSeen[k])
                {
                    continue;
                }

                FacetWrap(k, out float a, out float b);
                float lo = Math.Max(a, w0), hi = Math.Min(b, w1);
                if (hi - lo <= 1e-5f)
                {
                    continue;
                }

                float s0 = (lo - a) / (b - a), s1 = (hi - a) / (b - a);
                float x0 = (lo - w0) / (w1 - w0), x1 = (hi - w0) / (w1 - w0);
                int at = MeshVertex(k, s0, t0, x0, 0f);
                MeshVertex(k, s1, t0, x1, 0f);
                MeshVertex(k, s1, t1, x1, 1f);
                MeshVertex(k, s0, t0, x0, 0f);
                MeshVertex(k, s1, t1, x1, 1f);
                MeshVertex(k, s0, t1, x0, 1f);
                first = first < 0 ? at : first;
                count += 6;
            }

            Command(VolumeOp.Mesh, VolumeRole.Face, -1, first, count, 0f, 0f, _node.Skin.Side, picture);
        }

        private int MeshVertex(int k, float along, float down, float s, float t)
        {
            FacetAt(k, along, down, out float u, out float v);
            return _list.Point(u, v, s, t);
        }

        /// <summary>
        /// Where ring vertex k of a cap lies on its picture: the cap as seen from outside with its picture's top at the back (the
        /// foot's at the front, as the foot shows when the item tips back), its disc <paramref name="share"/> of the picture.
        /// </summary>
        internal static void CapTexel(bool top, int k, float share, out float s, out float t)
        {
            s = 0.5f + (0.5f * RingCos[k % N] * share);
            t = top ? 0.5f - (0.5f * RingSin[k % N] * share) : 0.5f + (0.5f * RingSin[k % N] * share);
        }

        /// <summary>A cap's picture over its polygon: a fan from its first ring vertex, mapped as <see cref="CapTexel"/> (the cap is flat, so the map is the same affine one across it).</summary>
        private void CapMesh(bool top, int picture, Rgba color)
        {
            float share = _node.Pictures.CapShare;
            int first = -1;
            for (int k = 1; k < N - 1; k++)
            {
                for (int i = 0; i < 3; i++)
                {
                    int ring = i == 0 ? 0 : k + i - 1;
                    int vertex = top ? ring : N + ring;
                    CapTexel(top, ring, share, out float s, out float t);
                    int index = _list.Point(_u[vertex], _v[vertex], s, t);
                    first = first < 0 ? index : first;
                }
            }

            Command(VolumeOp.Mesh, VolumeRole.Cap, top ? 3 : 2, first, (N - 2) * 3, 0f, 0f, color, picture);
        }

        /// <summary>The light laid over a cap's picture (<see cref="SlingshotPhysicsVolume.Overlay"/>).</summary>
        internal Rgba CapLight(bool top)
        {
            World(0f, top ? 1f : -1f, 0f, out float nx, out float ny, out float nz);
            return SlingshotPhysicsVolume.Overlay(SlingshotPhysicsVolume.Light(nx, ny, nz));
        }

        // ---- What a break's cut reads (VolumeShards) ----

        internal bool Round => IsRound();

        internal bool CapSeen(bool top) => _faceSeen[top ? 3 : 2];

        internal bool FacetSeen(int k) => _facetSeen[k];

        internal int FacetStep(int k) => _facetStep[k];

        internal float VertexU(int i) => _u[i];

        internal float VertexV(int i) => _v[i];

        internal float HalfHeight => _node.Hy;

        internal int Part => _node.Part;

        /// <summary>How many light steps a decoration's band takes as one tone.</summary>
        private const int BandTones = 3;

        /// <summary>
        /// A band of the side over the facets that face the viewer, from y0 to y1 and from the angle <paramref name="from"/>
        /// to <paramref name="to"/>, one polygon a run of neighbouring facets in the same tone: <paramref name="group"/> light
        /// steps a tone (1: every step, the side itself; 0: no light, one colour).
        /// </summary>
        private void BandOn(float y0, float y1, float from, float to, Rgba color, VolumeRole role, int group, bool overlay = false)
        {
            if (!IsRound())
            {
                return;
            }

            float length = Math.Max(0f, Math.Min(TwoPi, to - from));
            if (length <= 0f)
            {
                return;
            }

            float start = Wrap(from);
            int firstHidden = 0;
            for (int k = 0; k < N; k++)
            {
                if (!_facetSeen[k])
                {
                    firstHidden = k;
                    break;
                }
            }

            int points = 0, step = -1;
            float lastEnd = float.NaN;
            float facet = TwoPi / N;
            for (int i = 1; i <= N; i++)
            {
                int k = (firstHidden + i) % N;
                if (!_facetSeen[k])
                {
                    FlushBand(ref points, step, group, color, role, overlay);
                    continue;
                }

                // The facet's arc, unrolled after the band's start, and its overlap with the band (two pieces when the band wraps).
                float a0 = k * facet;
                for (int piece = 0; piece < 2; piece++)
                {
                    float lo = a0 + (piece * TwoPi), hi = lo + facet;
                    float s = Math.Max(lo, start), e = Math.Min(hi, start + length);
                    if (e - s <= 1e-5f)
                    {
                        continue;
                    }

                    int tone = group > 0 ? _facetStep[k] / group : 0;
                    bool joins = points > 0 && Math.Abs(Wrap(s) - Wrap(lastEnd)) < 1e-4f && tone == step;
                    if (!joins)
                    {
                        FlushBand(ref points, step, group, color, role, overlay);
                        AddBandPoint(ref points, k, s - (piece * TwoPi), y0, y1);
                    }

                    step = tone;
                    AddBandPoint(ref points, k, e - (piece * TwoPi), y0, y1);
                    lastEnd = e;
                }
            }

            FlushBand(ref points, step, group, color, role, overlay);
        }

        private void AddBandPoint(ref int points, int facet, float angle, float y0, float y1)
        {
            if (points >= _upperU.Length)
            {
                return;
            }

            FacetPoint(facet, angle, y1, out _upperU[points], out _upperV[points]);
            FacetPoint(facet, angle, y0, out _lowerU[points], out _lowerV[points]);
            points++;
        }

        private void FlushBand(ref int points, int tone, int group, Rgba color, VolumeRole role, bool overlay = false)
        {
            Rgba light = overlay ? SlingshotPhysicsVolume.Overlay(tone * group / SlingshotPhysicsVolume.Steps) : default;
            if (overlay && light.A == 0)
            {
                // The colour itself, nothing laid over it.
                points = 0;
                return;
            }

            if (points >= 2)
            {
                int first = -1;
                for (int i = 0; i < points; i++)
                {
                    int index = _list.Point(_upperU[i], _upperV[i]);
                    first = first < 0 ? index : first;
                }

                for (int i = points - 1; i >= 0; i--)
                {
                    _list.Point(_lowerU[i], _lowerV[i]);
                }

                Rgba lit = overlay ? light : group <= 0 ? color : SlingshotPhysicsVolume.Tone(color, Math.Min(SlingshotPhysicsVolume.Steps, (tone * group) + (group / 2)) / SlingshotPhysicsVolume.Steps);
                Command(VolumeOp.Fill, role, -1, first, points * 2, 0f, 0f, lit);
            }

            points = 0;
        }

        // ---- Rocks (the boulder, the acorn's cap) ----

        /// <summary>A low-poly rock in its ellipsoid: rings of <see cref="SlingshotPhysicsVolume.RockSlices"/> vertices, a little twisted, pulled in a little at random but the same every frame.</summary>
        private void RockVertices()
        {
            const int stacks = SlingshotPhysicsVolume.RockStacks, slices = SlingshotPhysicsVolume.RockSlices;
            Vertex(0f, _node.Hy * Jitter(0), 0f);
            for (int i = 1; i < stacks; i++)
            {
                double lat = Math.PI * i / stacks;
                for (int j = 0; j < slices; j++)
                {
                    double lon = (j + (0.18 * (i & 1))) * 2.0 * Math.PI / slices;
                    float pull = Jitter((i * slices) + j);
                    float s = (float)Math.Sin(lat);
                    Vertex(_node.Hx * s * (float)Math.Cos(lon) * pull, _node.Hy * (float)Math.Cos(lat) * pull, _node.Hz * s * (float)Math.Sin(lon) * pull);
                }
            }

            Vertex(0f, -_node.Hy * Jitter(99), 0f);
        }

        private static float Jitter(int i)
        {
            uint h = (uint)(i * 374761393) ^ 0x9E3779B9u;
            h = (h ^ (h >> 13)) * 1274126177u;
            return 0.9f + (0.1f * ((h >> 8) & 0xFFFF) / 65535f);
        }

        private void RockFaces()
        {
            const int stacks = SlingshotPhysicsVolume.RockStacks, slices = SlingshotPhysicsVolume.RockSlices;
            int bottom = _vertices - 1, facets = 0;

            // Each facet: three or four vertices (a fourth of −1 for a triangle): the top's fan, the bands, the foot's fan.
            for (int i = 0; i < stacks; i++)
            {
                for (int j = 0; j < slices; j++)
                {
                    int next = (j + 1) % slices, at = facets * 4;
                    int ring = 1 + ((i - 1) * slices), below = 1 + (i * slices);
                    if (i == 0)
                    {
                        (_rock[at], _rock[at + 1], _rock[at + 2], _rock[at + 3]) = (0, 1 + j, 1 + next, -1);
                    }
                    else if (i == stacks - 1)
                    {
                        (_rock[at], _rock[at + 1], _rock[at + 2], _rock[at + 3]) = (ring + j, bottom, ring + next, -1);
                    }
                    else
                    {
                        (_rock[at], _rock[at + 1], _rock[at + 2], _rock[at + 3]) = (ring + j, below + j, below + next, ring + next);
                    }

                    facets++;
                }
            }

            int shown = 0;
            for (int f = 0; f < facets; f++)
            {
                FacetNormal(f, out float nx, out float ny, out float nz, out float depth);
                if (!SlingshotPhysicsVolume.Facing(nx, ny, nz))
                {
                    continue;
                }

                // Far to near (an insertion: a few dozen facets).
                int k = shown++;
                while (k > 0 && _facetDepth[k - 1] < depth)
                {
                    _facetOrder[k] = _facetOrder[k - 1];
                    _facetDepth[k] = _facetDepth[k - 1];
                    k--;
                }

                _facetOrder[k] = f;
                _facetDepth[k] = depth;
            }

            for (int i = 0; i < shown; i++)
            {
                int f = _facetOrder[i];
                FacetNormal(f, out float nx, out float ny, out float nz, out _);
                float up = (nx * _node.Bx) + (ny * _node.By) + (nz * _node.Bz);
                Rgba color = up >= _node.Skin.UpperFrom ? _node.Skin.Upper : _node.Skin.Side;
                int count = _rock[(f * 4) + 3] < 0 ? 3 : 4;
                int first = -1;
                for (int k = 0; k < count; k++)
                {
                    int index = Emit(_rock[(f * 4) + k]);
                    first = first < 0 ? index : first;
                }

                Command(VolumeOp.Fill, VolumeRole.Face, -1, first, count, 0f, 0f, SlingshotPhysicsVolume.Shade(color, nx, ny, nz));
            }
        }

        /// <summary>A rock facet's outward unit normal (world) and the depth of its middle.</summary>
        private void FacetNormal(int f, out float nx, out float ny, out float nz, out float depth)
        {
            int a = _rock[f * 4], b = _rock[(f * 4) + 1], c = _rock[(f * 4) + 2], d = _rock[(f * 4) + 3];
            float e1x, e1y, e1z, e2x, e2y, e2z, mx, my, mz;
            if (d < 0)
            {
                (e1x, e1y, e1z) = (_x[b] - _x[a], _y[b] - _y[a], _z[b] - _z[a]);
                (e2x, e2y, e2z) = (_x[c] - _x[a], _y[c] - _y[a], _z[c] - _z[a]);
                (mx, my, mz) = ((_x[a] + _x[b] + _x[c]) / 3f, (_y[a] + _y[b] + _y[c]) / 3f, (_z[a] + _z[b] + _z[c]) / 3f);
            }
            else
            {
                // A quad's diagonals.
                (e1x, e1y, e1z) = (_x[c] - _x[a], _y[c] - _y[a], _z[c] - _z[a]);
                (e2x, e2y, e2z) = (_x[d] - _x[b], _y[d] - _y[b], _z[d] - _z[b]);
                (mx, my, mz) = ((_x[a] + _x[b] + _x[c] + _x[d]) / 4f, (_y[a] + _y[b] + _y[c] + _y[d]) / 4f, (_z[a] + _z[b] + _z[c] + _z[d]) / 4f);
            }

            nx = (e1y * e2z) - (e1z * e2y);
            ny = (e1z * e2x) - (e1x * e2z);
            nz = (e1x * e2y) - (e1y * e2x);
            if ((nx * (mx - _node.Cx)) + (ny * (my - _node.Cy)) + (nz * (mz - _node.Cz)) < 0f)
            {
                nx = -nx;
                ny = -ny;
                nz = -nz;
            }

            Unit(ref nx, ref ny, ref nz);
            depth = (mz * SlingshotPhysicsVolume.Cos) - (my * SlingshotPhysicsVolume.Sin);
        }

        // ---- Spheres ----

        /// <summary>
        /// A point of a ball's surface in a direction of its frame; one that faces away is pushed to the silhouette (the
        /// direction less its part along the view), so shapes wrap round the edge.
        /// </summary>
        private int SpherePoint(float dx, float dy, float dz, out bool seen)
        {
            Unit(ref dx, ref dy, ref dz);
            World(dx, dy, dz, out float wx, out float wy, out float wz);
            float along = (wy * -SlingshotPhysicsVolume.Sin) + (wz * SlingshotPhysicsVolume.Cos);
            seen = along < 0f;
            if (!seen)
            {
                wy -= along * -SlingshotPhysicsVolume.Sin;
                wz -= along * SlingshotPhysicsVolume.Cos;
                Unit(ref wx, ref wy, ref wz);
            }

            float r = _node.Hx;
            float x = _node.Cx + (wx * r), y = _node.Cy + (wy * r), z = _node.Cz + (wz * r);
            return _list.Point(x, (y * SlingshotPhysicsVolume.Cos) + (z * SlingshotPhysicsVolume.Sin));
        }

        /// <summary>A ball's light: two darker crescents away from the light, a lit patch toward it, and its gloss.</summary>
        private void SphereShading(float gloss)
        {
            (float cu, float cv, _) = PhysicsView.Project(_node.Cx, _node.Cy, _node.Cz);
            float r = _node.Hx;
            Rgba dark = _node.Skin.Outline;

            // The light's direction on the page (to the upper left).
            const float lu = -0.6f, lv = 0.8f;
            Lune(cu, cv, r, lu * r * 0.36f, lv * r * 0.36f, dark.WithAlpha(0.16f));
            Lune(cu, cv, r, lu * r * 0.78f, lv * r * 0.78f, dark.WithAlpha(0.16f));
            Command(VolumeOp.Disc, VolumeRole.Shading, -1, _list.Point(cu + (lu * r * 0.3f), cv + (lv * r * 0.3f)), 1, 0f, r * 0.5f, Rgba.White.WithAlpha(0.14f));
            if (gloss > 0f)
            {
                Command(VolumeOp.Disc, VolumeRole.Gloss, -1, _list.Point(cu + (lu * r * 0.48f), cv + (lv * r * 0.48f)), 1, 0f, r * 0.16f, Rgba.White.WithAlpha(0.85f * Math.Min(1f, gloss)));
                Command(VolumeOp.Disc, VolumeRole.Gloss, -1, _list.Point(cu + (lu * r * 0.2f), cv + (lv * r * 0.66f)), 1, 0f, r * 0.07f, Rgba.White.WithAlpha(0.7f * Math.Min(1f, gloss)));
            }
        }

        /// <summary>The part of the disc (cu, cv, r) outside the same disc moved by (ou, ov): a crescent on the far side.</summary>
        private void Lune(float cu, float cv, float r, float ou, float ov, Rgba color)
        {
            float d = (float)Math.Sqrt((ou * ou) + (ov * ov));
            if (d < 1e-4f || d >= 2f * r)
            {
                return;
            }

            // Where the two circles cross, as angles round each middle.
            float half = (float)Math.Acos(Math.Max(-1f, Math.Min(1f, d / (2f * r))));
            float away = (float)Math.Atan2(-ov, -ou);
            const int steps = 12;
            int first = -1;

            // The outer arc round the far side, then the moved circle's arc back through the disc.
            float span = (float)Math.PI - half;
            for (int i = 0; i <= steps; i++)
            {
                float a = away - span + (2f * span * i / steps);
                int index = _list.Point(cu + (r * (float)Math.Cos(a)), cv + (r * (float)Math.Sin(a)));
                first = first < 0 ? index : first;
            }

            for (int i = 1; i < steps; i++)
            {
                float a = away + half - (2f * half * i / steps);
                _list.Point(cu + ou + (r * (float)Math.Cos(a)), cv + ov + (r * (float)Math.Sin(a)));
            }

            Command(VolumeOp.Fill, VolumeRole.Shading, -1, first, (steps + 1) + (steps - 1), 0f, 0f, color);
        }

        // ---- Gloss ----

        /// <summary>The shine of a glossy solid: a streak up a round side where it mirrors the light, a spot on a box's front.</summary>
        private void Gloss(float gloss)
        {
            Rgba white = Rgba.White.WithAlpha(0.55f * Math.Min(1f, gloss));
            if (IsRound())
            {
                // The side angle whose normal is nearest the half way between the light and the viewer.
                float hx = SlingshotPhysicsVolume.LightX, hy = SlingshotPhysicsVolume.LightY + SlingshotPhysicsVolume.Sin, hz = SlingshotPhysicsVolume.LightZ - SlingshotPhysicsVolume.Cos;
                float a = (hx * _node.Ax) + (hy * _node.Ay) + (hz * _node.Az), w = (hx * _node.Wx) + (hy * _node.Wy) + (hz * _node.Wz);
                if ((a * a) + (w * w) < 1e-4f)
                {
                    return;
                }

                float angle = (float)Math.Atan2(w, a);
                if (!SideFacing(angle))
                {
                    return;
                }

                float h = _node.Hy, low = -h * 0.72f, high = h * 0.78f;
                if (_node.Pictures.Side >= 0 && _node.Pictures.SideAspect > 0f)
                {
                    // A label sits on the glass, not under it: the streak leaves it out where it crosses it.
                    SideWindow(out float u0, out float u1, out float t0, out float t1);
                    float u = (angle / TwoPi) - 0.25f;
                    u -= (float)Math.Floor(u);
                    if (u >= u0 - 0.03f && u <= u1 + 0.03f)
                    {
                        float top = h - (t0 * 2f * h), foot = h - (t1 * 2f * h);
                        if (foot > low)
                        {
                            BandOn(low, Math.Min(foot, high), angle - 0.16f, angle + 0.1f, white, VolumeRole.Gloss, 0);
                        }

                        if (top < high)
                        {
                            BandOn(Math.Max(top, low), high, angle - 0.16f, angle + 0.1f, white, VolumeRole.Gloss, 0);
                        }

                        return;
                    }
                }

                BandOn(low, high, angle - 0.16f, angle + 0.1f, white, VolumeRole.Gloss, 0);
                return;
            }

            if (_node.Shape != PhysicsPartShape.Box)
            {
                return;
            }

            // The side face most square to the viewer: a round spot near its upper left.
            int best = -1;
            float bestToward = 0f;
            for (int f = 0; f < 6; f++)
            {
                if (f == 2 || f == 3 || !_faceSeen[f])
                {
                    continue;
                }

                BoxNormal(f, out _, out float ny, out float nz);
                float toward = (ny * SlingshotPhysicsVolume.Sin) - (nz * SlingshotPhysicsVolume.Cos);
                if (toward > bestToward)
                {
                    best = f;
                    bestToward = toward;
                }
            }

            if (best >= 0)
            {
                (float hu, float hv) = FaceSize(best);
                float spot = Math.Min(hu, hv) * 0.14f;
                FaceShape(best, Shapes.Circle, Shapes.CircleCount, -hu * 0.62f, hv * 0.62f, spot, 0f, white, VolumeRole.Gloss, shaded: false);
                FaceShape(best, Shapes.Circle, Shapes.CircleCount, -hu * 0.4f, hv * 0.7f, spot * 0.5f, 0f, white, VolumeRole.Gloss, shaded: false);
            }
        }

        // ---- The hull ----

        /// <summary>The convex hull of the solid's projected vertices (Andrew's monotone chain), written to the list once.</summary>
        private void Hull()
        {
            int n = _vertices;
            for (int i = 0; i < n; i++)
            {
                _index[i] = i;
                _keys[i] = (_u[i] * 1e6) + _v[i];
            }

            Array.Sort(_keys, _index, 0, n);
            int k = 0;
            for (int i = 0; i < n; i++)
            {
                while (k >= 2 && Cross(_hull[k - 2], _hull[k - 1], _index[i]) <= 0f)
                {
                    k--;
                }

                _hull[k++] = _index[i];
            }

            for (int i = n - 2, lower = k + 1; i >= 0; i--)
            {
                while (k >= lower && Cross(_hull[k - 2], _hull[k - 1], _index[i]) <= 0f)
                {
                    k--;
                }

                _hull[k++] = _index[i];
            }

            int count = Math.Max(1, k - 1);
            _hullFirst = -1;
            for (int i = 0; i < count; i++)
            {
                int index = Emit(_hull[i]);
                _hullFirst = _hullFirst < 0 ? index : _hullFirst;
            }

            _hullCount = count;
        }

        private float Cross(int o, int a, int b) => ((_u[a] - _u[o]) * (_v[b] - _v[o])) - ((_v[a] - _v[o]) * (_u[b] - _u[o]));

        /// <summary>Unit shapes the brush draws with.</summary>
        private static class Shapes
        {
            public const int CircleCount = 16;

            public static readonly float[] Circle = MakeCircle();

            private static float[] MakeCircle()
            {
                var points = new float[CircleCount * 2];
                for (int i = 0; i < CircleCount; i++)
                {
                    double a = i * 2.0 * Math.PI / CircleCount;
                    points[i * 2] = (float)Math.Cos(a);
                    points[(i * 2) + 1] = (float)Math.Sin(a);
                }

                return points;
            }
        }
    }
}
