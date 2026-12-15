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
    /// The colours and material of one solid (the owner's request of 2026-12-15: lit smoothly by its family's light pictures,
    /// <see cref="SlingshotPhysicsMatcaps"/>, with no dark outline): its family (<see cref="VolumeFamily"/>), its sides', top's
    /// (+y in its frame) and foot's albedos, the top's own family and detail where they differ (moss over stone), the detail
    /// picture laid over its surface (pits, grain, pores, flecks), the rounding of its edges (a share of its short side; below 0
    /// its family's), and for a rock the colour of the cap over its top past <see cref="UpperFrom"/> in its frame (the moss).
    /// </summary>
    public readonly struct VolumeSkin
    {
        public VolumeSkin(VolumeFamily family, Rgba side, Rgba top, Rgba foot, string? detail = null, float round = -1f, Rgba? upper = null, float upperFrom = 2f, VolumeFamily? topFamily = null, string? topDetail = null, VolumeTurn turn = VolumeTurn.None)
        {
            Turn = turn;
            Family = family;
            Side = side;
            Top = top;
            Foot = foot;
            Detail = detail;
            Round = round;
            Upper = upper ?? top;
            UpperFrom = upperFrom;
            TopFamily = topFamily ?? family;
            TopDetail = topDetail ?? detail;
        }

        /// <summary>A skin of one family, its top and foot the side's unless given.</summary>
        public static VolumeSkin Of(VolumeFamily family, Rgba side, Rgba? top = null, Rgba? foot = null, string? detail = null, float round = -1f, Rgba? upper = null, float upperFrom = 2f, VolumeFamily? topFamily = null, string? topDetail = null, VolumeTurn turn = VolumeTurn.None) =>
            new VolumeSkin(family, side, top ?? side, foot ?? side, detail, round, upper, upperFrom, topFamily, topDetail, turn);

        /// <summary>How a round part's side is turned inside its collider (a keg's bulge, a jar's shoulder; none: straight).</summary>
        public VolumeTurn Turn { get; }

        /// <summary>The material family: its light picture and its edge.</summary>
        public VolumeFamily Family { get; }

        /// <summary>The top's family where it differs (moss over stone), else the side's.</summary>
        public VolumeFamily TopFamily { get; }

        public Rgba Side { get; }

        public Rgba Top { get; }

        public Rgba Foot { get; }

        /// <summary>The detail picture over the body in its surface cells (<see cref="SlingshotPhysicsMatcaps.Detail"/>), or null.</summary>
        public string? Detail { get; }

        /// <summary>The top's own detail (moss clumps over a stone's pits), else the side's.</summary>
        public string? TopDetail { get; }

        /// <summary>The rounded edges' radius as a share of the short side (below 0: the family's).</summary>
        public float Round { get; }

        /// <summary>A rock's cap colour over its top (the moss).</summary>
        public Rgba Upper { get; }

        /// <summary>From which height of a rock's unit frame its cap starts (above 1: none).</summary>
        public float UpperFrom { get; }

        /// <summary>Whether two skins draw the same (the renderer's cache).</summary>
        public bool Same(in VolumeSkin other) =>
            Family == other.Family && TopFamily == other.TopFamily && Turn == other.Turn && Side.Equals(other.Side) && Top.Equals(other.Top) && Foot.Equals(other.Foot)
            && Upper.Equals(other.Upper) && UpperFrom == other.UpperFrom && Round == other.Round
            && string.Equals(Detail, other.Detail, StringComparison.Ordinal) && string.Equals(TopDetail, other.TopDetail, StringComparison.Ordinal);
    }

    /// <summary>How a round part's side is turned, always inside its collider (<see cref="VolumeBrush.Turned"/>).</summary>
    public enum VolumeTurn : byte
    {
        /// <summary>A straight side (a cylinder's or a frustum's).</summary>
        None,

        /// <summary>A keg's bulge: full in its middle, 0.86 of its radius at its ends.</summary>
        Bulge,

        /// <summary>A jar's shoulder: straight, rounding in toward its top.</summary>
        Shoulder,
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

    /// <summary>
    /// Where a decoration goes: under its solid (a handle on its far side), on its surface before its edge is drawn (bands,
    /// labels, slats, grooves: the edge runs over their ends), or over it (a stalk, a sprout, a spout's rose).
    /// </summary>
    public enum VolumeLayer
    {
        Behind,
        Front,
        Surface,
    }

    /// <summary>
    /// The recipes the renderer asks for (the playtest's <c>SlingshotPhysicsVolumeArt</c>): each part's skin, its decorations
    /// (made through the <see cref="VolumeBrush"/> on the part's own rounded surface, lit by the same light), and the soft
    /// shadows' colour (its alpha their darkest).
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

        /// <summary>Whether two sets of pictures are the same (the renderer's cache).</summary>
        public bool Same(in VolumePictures other) =>
            _side == other._side && _top == other._top && _foot == other._foot && SideAspect == other.SideAspect && SideTop == other.SideTop
            && SideBottom == other.SideBottom && CapShare == other.CapShare;
    }

    /// <summary>A look that puts pictures on some parts (<see cref="VolumePictures"/>); a part it gives none draws as before.</summary>
    public interface IVolumePictures
    {
        VolumePictures Pictures(in VolumeItem item, int part);
    }

    /// <summary>
    /// How a command draws: a filled polygon, a closed stroke, an open polyline (round caps and joins), a disc, a ring;
    /// indexed triangles of a picture (<see cref="Mesh"/>), or a place in the drawing order the page fills itself (<see cref="Anchor"/>).
    /// </summary>
    public enum VolumeOp : byte
    {
        Fill,
        Stroke,
        Line,
        Disc,
        Ring,

        /// <summary>
        /// Indexed triangles of the picture <see cref="VolumeCommand.Texture"/> (<see cref="SlingshotPhysicsMatcaps.Get"/>):
        /// <see cref="VolumeCommand.IndexCount"/> indices of <see cref="VolumeDrawList.Indices"/> from
        /// <see cref="VolumeCommand.IndexFirst"/>, every three a triangle, each a vertex number from <see cref="VolumeCommand.First"/>
        /// (<see cref="VolumeCommand.Count"/> vertices); their picture coordinates at the same indices of
        /// <see cref="VolumeDrawList.Texels"/> and, with <see cref="VolumeCommand.VertexAlpha"/>, their alphas in
        /// <see cref="VolumeDrawList.Alphas"/>. Its colour's alpha is the mesh's.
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

        /// <summary>The solid's edge round its whole silhouette (a closed stroke or a ring) in its own hue: the lit run, and the hull a tap is tested against.</summary>
        Outline,

        /// <summary>The anti-aliased hull under a solid's mesh (its own colour at its rim), so the mesh's unsmoothed border sits on its own colour.</summary>
        Base,
        Face,
        Cap,
        Decal,

        /// <summary>The light laid over one of the owner's pictures.</summary>
        Shading,
        Gloss,
        Flash,

        /// <summary>A place in the order (<see cref="VolumeOp.Anchor"/>).</summary>
        Anchor,

        /// <summary>A detail picture over a body (pits, grain) in its surface cells.</summary>
        Detail,

        /// <summary>A soft contact shadow at an item's foot on what it stands on.</summary>
        Contact,

        /// <summary>The edge's darker run on the side away from the light, and the edge of a region in another colour (a ball's yellow half).</summary>
        Edge,
    }

    /// <summary>
    /// One drawing command in view-plane cells (U to the right, V up; <see cref="VolumeViewport"/> maps them to pixels): its
    /// points (<see cref="First"/>, <see cref="Count"/> pairs of <see cref="VolumeDrawList.Points"/>; a disc's or a ring's centre is
    /// its one point; a mesh's vertices), its colour (the item's alpha already in it), a stroke's width and a disc's radius; the
    /// solid it belongs to (its place in the drawing order, the item's index in the order added or −1 for a free solid, the part
    /// or the solid's tag) and, for a face or a cap, which one (a box's 0–5: −x, +x, −y, +y, −z, +z; a cylinder's caps 2 and 3);
    /// a mesh's picture and its triangles.
    /// </summary>
    public readonly struct VolumeCommand
    {
        public VolumeCommand(VolumeOp op, VolumeRole role, int face, int node, int item, int part, int first, int count, float width, float radius, Rgba color, int texture = -1, int indexFirst = 0, int indexCount = 0, bool vertexAlpha = false)
        {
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
            Texture = texture;
            IndexFirst = indexFirst;
            IndexCount = indexCount;
            VertexAlpha = vertexAlpha;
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

        /// <summary>A <see cref="VolumeOp.Mesh"/>'s picture (<see cref="SlingshotPhysicsMatcaps.Get"/>), else −1.</summary>
        public int Texture { get; }

        /// <summary>A mesh's triangles: <see cref="IndexCount"/> indices from <see cref="IndexFirst"/> of <see cref="VolumeDrawList.Indices"/>.</summary>
        public int IndexFirst { get; }

        public int IndexCount { get; }

        /// <summary>Whether a mesh's vertices carry their own alphas (<see cref="VolumeDrawList.Alphas"/>: a feathered skirt fades to 0).</summary>
        public bool VertexAlpha { get; }

        /// <summary>The same command moved in its list (a cached solid's replayed at another place in the order).</summary>
        internal VolumeCommand Moved(int node, int pointShift, int indexShift) =>
            new VolumeCommand(Op, Role, Face, node, Item, Part, First + pointShift, Count, Width, Radius, Color, Texture, IndexFirst + indexShift, IndexCount, VertexAlpha);
    }

    /// <summary>The renderer's output, reused frame to frame: the commands in drawing order (far to near) over one point buffer.</summary>
    public sealed class VolumeDrawList
    {
        private float[] _points = new float[8192];
        private float[] _texels = new float[8192];
        private byte[] _alphas = new byte[4096];
        private ushort[] _indices = new ushort[16384];
        private VolumeCommand[] _commands = new VolumeCommand[1024];

        /// <summary>The points, U then V, two floats a point.</summary>
        public float[] Points => _points;

        /// <summary>The picture coordinates of a mesh's vertices, at their points' indices (two floats a point; others unused).</summary>
        public float[] Texels => _texels;

        /// <summary>A mesh vertex's alpha (0–255 at its point's index; a feathered skirt's 0), for <see cref="VolumeCommand.VertexAlpha"/>.</summary>
        public byte[] Alphas => _alphas;

        /// <summary>The meshes' triangles: vertex numbers counted from each mesh's first point.</summary>
        public ushort[] Indices => _indices;

        public int PointCount { get; private set; }

        public int IndexTotal { get; private set; }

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
            IndexTotal = 0;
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

        private void Room(int points)
        {
            if (points * 2 <= _points.Length)
            {
                return;
            }

            int size = _points.Length;
            while (size < points * 2)
            {
                size *= 2;
            }

            Array.Resize(ref _points, size);
            Array.Resize(ref _texels, size);
            Array.Resize(ref _alphas, size / 2);
        }

        internal int Point(float u, float v)
        {
            Room(PointCount + 1);
            _points[PointCount * 2] = u;
            _points[(PointCount * 2) + 1] = v;
            _alphas[PointCount] = 255;
            return PointCount++;
        }

        /// <summary>A mesh's vertex with its picture coordinates (s across the picture, t down it) and its alpha.</summary>
        internal int Point(float u, float v, float s, float t, byte alpha = 255)
        {
            int index = Point(u, v);
            _texels[index * 2] = s;
            _texels[(index * 2) + 1] = t;
            _alphas[index] = alpha;
            return index;
        }

        internal void Index(int vertex)
        {
            if (IndexTotal == _indices.Length)
            {
                Array.Resize(ref _indices, _indices.Length * 2);
            }

            _indices[IndexTotal++] = (ushort)vertex;
        }

        /// <summary>
        /// Adds a command; a mesh right after one of the same solid, picture, role, colour and alphas whose points and triangles
        /// it continues joins it (one painter call: a keg's staves, a crate's slats of one colour).
        /// </summary>
        internal void Add(in VolumeCommand command)
        {
            if (command.Op == VolumeOp.Mesh && Count > 0)
            {
                VolumeCommand last = _commands[Count - 1];
                if (last.Op == VolumeOp.Mesh && last.Texture == command.Texture && last.Role == command.Role && last.Node == command.Node
                    && last.Item == command.Item && last.Part == command.Part && last.Face == command.Face && last.VertexAlpha == command.VertexAlpha
                    && last.Color.Equals(command.Color) && last.First + last.Count == command.First && last.IndexFirst + last.IndexCount == command.IndexFirst
                    && last.Count + command.Count <= ushort.MaxValue)
                {
                    for (int i = command.IndexFirst; i < command.IndexFirst + command.IndexCount; i++)
                    {
                        _indices[i] = (ushort)(_indices[i] + last.Count);
                    }

                    _commands[Count - 1] = new VolumeCommand(VolumeOp.Mesh, last.Role, last.Face, last.Node, last.Item, last.Part, last.First, last.Count + command.Count, last.Width, last.Radius, last.Color, last.Texture, last.IndexFirst, last.IndexCount + command.IndexCount, last.VertexAlpha);
                    return;
                }
            }

            if (Count == _commands.Length)
            {
                Array.Resize(ref _commands, _commands.Length * 2);
            }

            _commands[Count++] = command;
        }

        /// <summary>Copies a run of the list (points, texels, alphas, indices and commands from the given starts) into a cache entry.</summary>
        internal void CopyOut(int point, int index, int command, ref float[] points, ref float[] texels, ref byte[] alphas, ref ushort[] indices, ref VolumeCommand[] commands)
        {
            int np = PointCount - point, ni = IndexTotal - index, nc = Count - command;
            Fit(ref points, np * 2);
            Fit(ref texels, np * 2);
            Fit(ref alphas, np);
            Fit(ref indices, ni);
            Fit(ref commands, nc);
            Array.Copy(_points, point * 2, points, 0, np * 2);
            Array.Copy(_texels, point * 2, texels, 0, np * 2);
            Array.Copy(_alphas, point, alphas, 0, np);
            Array.Copy(_indices, index, indices, 0, ni);
            Array.Copy(_commands, command, commands, 0, nc);
        }

        /// <summary>
        /// Appends a cached run (as <see cref="CopyOut"/> stored it from <paramref name="fromPoint"/> and <paramref name="fromIndex"/>)
        /// at <paramref name="node"/>'s place, its points shifted by (<paramref name="du"/>, <paramref name="dv"/>).
        /// </summary>
        internal void Append(int node, int fromPoint, int fromIndex, float[] points, float[] texels, byte[] alphas, int np, ushort[] indices, int ni, VolumeCommand[] commands, int nc, float du = 0f, float dv = 0f)
        {
            Room(PointCount + np);
            if (du == 0f && dv == 0f)
            {
                Array.Copy(points, 0, _points, PointCount * 2, np * 2);
            }
            else
            {
                int at = PointCount * 2;
                for (int i = 0; i < np * 2; i += 2)
                {
                    _points[at + i] = points[i] + du;
                    _points[at + i + 1] = points[i + 1] + dv;
                }
            }

            Array.Copy(texels, 0, _texels, PointCount * 2, np * 2);
            Array.Copy(alphas, 0, _alphas, PointCount, np);
            while (IndexTotal + ni > _indices.Length)
            {
                Array.Resize(ref _indices, _indices.Length * 2);
            }

            Array.Copy(indices, 0, _indices, IndexTotal, ni);
            int pointShift = PointCount - fromPoint, indexShift = IndexTotal - fromIndex;
            PointCount += np;
            IndexTotal += ni;
            for (int c = 0; c < nc; c++)
            {
                Add(commands[c].Moved(node, pointShift, indexShift));
            }
        }

        private static void Fit<T>(ref T[] array, int length)
        {
            if (array.Length < length)
            {
                Array.Resize(ref array, Math.Max(length, array.Length * 2));
            }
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
    /// The shared numbers of the volumes' look: the one light (from the upper left, a little toward the viewer), the edge's
    /// widths, the round solids' segments, in view-plane cells.
    /// </summary>
    public static class SlingshotPhysicsVolume
    {
        /// <summary>The segments round a cylinder, a frustum and a cap.</summary>
        public const int Segments = 24;

        /// <summary>
        /// The edge round a solid's silhouette in its own darker hue (the owner's reference: 2–4 pixels on a phone, no dark
        /// outline): its run on the side toward the light, and the wider, darker run on the side away from it (cells).
        /// </summary>
        public const float EdgeWidth = 0.018f, AwayWidth = 0.026f;

        /// <summary>How far two solids may sink into each other and still count as touching (the physics' contact slop and more).</summary>
        public const float Touch = 0.03f;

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

        /// <summary>A world normal in view space (x right, y up, z toward the viewer).</summary>
        public static void ToView(float nx, float ny, float nz, out float vx, out float vy, out float vz)
        {
            vx = nx;
            vy = (ny * Cos) + (nz * Sin);
            vz = (ny * Sin) - (nz * Cos);
        }
    }

    /// <summary>
    /// Draws Slingshot+'s world as flat 2D triangles and polygons of shaded volumes from the one fixed viewpoint
    /// (<see cref="PhysicsView"/>, a parallel projection; the owner's request of 2026-12-15): each item's solids
    /// (<see cref="PhysicsVolumes.Parts"/>, the physics' colliders) as rounded meshes inside them (<see cref="VolumeBrush"/>),
    /// turned and placed, culled, lit smoothly through their family's light pictures (<see cref="SlingshotPhysicsMatcaps"/>), a
    /// detail picture over their surface, the look's decorations on the same surface in the same light, a thin edge of their
    /// own hue round their silhouette (no dark outline), a flash; ordered far to near between solids (a separating plane
    /// between two solids that overlap on the page decides which is in front; solids sunk into each other go by the way they
    /// sink least into each other; a cycle is broken on the cycle), the items' soft blob shadows on the table's top and a soft
    /// contact shadow under an item resting on another. A solid drawn the same as last frame (a resting item) is copied from
    /// last frame's output instead of being built again. Reuse one renderer: <see cref="Begin"/>, add the items and solids,
    /// then <see cref="Build"/> gives the <see cref="VolumeDrawList"/>, which the page paints. Engine-free.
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
        private readonly VolumeMeshCache _cache = new VolumeMeshCache();

        public VolumeRenderer(IVolumeLook look)
        {
            _look = look;
            _pictures = look as IVolumePictures;
            _brush = new VolumeBrush(_list);
        }

        /// <summary>Whether a solid drawn as last frame is copied from last frame's output (on by default; the tests compare both ways).</summary>
        public bool Caches { get; set; } = true;

        /// <summary>How many solids the last build copied from the frame before.</summary>
        public int Reused { get; private set; }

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
            Reused = 0;
            float margin = SlingshotPhysicsVolume.AwayWidth * 2f;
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

                _list.Note(node.Item, node.Item >= 0 ? (int)_items[node.Item].Kind : 0, node.Tag);
                if (node.Item >= 0 && node.Part == 0)
                {
                    Contact(node.Item, k);
                }

                if (Caches && _cache.Replay(index, ref node, node.Item >= 0 ? _items[node.Item] : default, _list, k))
                {
                    Reused++;
                }
                else
                {
                    int point = _list.PointCount, indices = _list.IndexTotal, commands = _list.Count;
                    Draw(ref node, k);
                    if (Caches)
                    {
                        _cache.Store(index, ref node, node.Item >= 0 ? _items[node.Item] : default, _list, point, indices, commands);
                    }
                }

                if ((node.Shadow & VolumeShadow.Catches) != 0)
                {
                    Shadows(ref node, k);
                }
            }

            return _list;
        }

        /// <summary>One solid through the brush: its body, the look's decorations under, on and over it, its edge, its flash.</summary>
        private void Draw(ref Node node, int k)
        {
            _brush.Bind(ref node, k);
            if (node.Item >= 0)
            {
                VolumeItem item = _items[node.Item];
                _look.Decorate(_brush, item, node.Part, VolumeLayer.Behind);
                _brush.Body();
                _look.Decorate(_brush, item, node.Part, VolumeLayer.Surface);
                _brush.Edge();
                _look.Decorate(_brush, item, node.Part, VolumeLayer.Front);
            }
            else
            {
                _look.DecorateSolid(_brush, node.Tag, VolumeLayer.Behind);
                _brush.Body();
                _look.DecorateSolid(_brush, node.Tag, VolumeLayer.Surface);
                _brush.Edge();
                _look.DecorateSolid(_brush, node.Tag, VolumeLayer.Front);
            }

            _brush.Finish();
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
            bool spans = PhysicsVolumes.TakesSpan(kind);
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
                float grow = 1.15f + (0.3f * (1f - fade));
                float rx = (x1 - x0) * 0.5f * grow, rz = (z1 - z0) * 0.5f * grow;
                Blob(cx, top, cz, rx, rz, left, right, front, back, VolumeRole.Shadow, order, node.Item, node.Part, color.WithAlpha(color.A / 255f * fade * alpha));
            }
        }

        /// <summary>A soft shadow ellipse on the plane y = <paramref name="y"/> (an indexed fan over the blob picture), clamped to a rectangle.</summary>
        private void Blob(float cx, float y, float cz, float rx, float rz, float left, float right, float front, float back, VolumeRole role, int order, int item, int part, Rgba color)
        {
            const int points = 24;
            int texture = SlingshotPhysicsMatcaps.Blob(color.WithAlpha(1f));
            (float cu, float cv, _) = PhysicsView.Project(cx, y, cz);
            int first = _list.Point(cu, cv, 0.5f, 0.5f);
            for (int k = 0; k < points; k++)
            {
                float c = BlobCos[k], sn = BlobSin[k];
                float x = Math.Max(left, Math.Min(right, cx + (rx * c)));
                float z = Math.Max(front, Math.Min(back, cz + (rz * sn)));
                (float u, float v, _) = PhysicsView.Project(x, y, z);
                _list.Point(u, v, 0.5f + (0.5f * (x - cx) / Math.Max(1e-4f, rx)), 0.5f - (0.5f * (z - cz) / Math.Max(1e-4f, rz)));
            }

            int indexFirst = _list.IndexTotal;
            for (int k = 0; k < points; k++)
            {
                _list.Index(0);
                _list.Index(1 + k);
                _list.Index(1 + ((k + 1) % points));
            }

            _list.Add(new VolumeCommand(VolumeOp.Mesh, role, -1, order, item, part, first, points + 1, 0f, 0f, color, texture, indexFirst, points * 3));
        }

        private static readonly float[] BlobCos = Ring(24, true), BlobSin = Ring(24, false);

        private static float[] Ring(int count, bool cosine)
        {
            var values = new float[count];
            for (int k = 0; k < count; k++)
            {
                double a = k * 2.0 * Math.PI / count;
                values[k] = (float)(cosine ? Math.Cos(a) : Math.Sin(a));
            }

            return values;
        }

        /// <summary>
        /// A soft contact shadow under an item resting on another solid (not the table, whose top catches the blob shadows; the
        /// owner's reference: ×0.77 fading over 0.07 cells round the foot): drawn just before the item on what it stands on,
        /// clamped to that solid's top.
        /// </summary>
        private void Contact(int item, int order)
        {
            int at = item * 6;
            float x0 = _itemBounds[at], x1 = _itemBounds[at + 1], y0 = _itemBounds[at + 2], z0 = _itemBounds[at + 4], z1 = _itemBounds[at + 5];
            float alpha = _items[item].Alpha;
            if (alpha <= 0.05f)
            {
                return;
            }

            float left = 0f, right = 0f, front = 0f, back = 0f;
            bool held = false;
            for (int i = 0; i < NodeCount && !held; i++)
            {
                ref Node other = ref _nodes[i];
                if (other.Item == item || other.Ghost || (other.Shadow & VolumeShadow.Catches) != 0)
                {
                    continue;
                }

                other.Extent(0f, 1f, 0f, out _, out float top);
                other.Extent(1f, 0f, 0f, out left, out right);
                other.Extent(0f, 0f, 1f, out front, out back);
                held = Math.Abs(top - y0) < 0.08f && right > x0 + 0.05f && left < x1 - 0.05f && back > z0 && front < z1;
            }

            if (!held)
            {
                return;
            }

            Rgba color = _look.Shadow;
            float cx = (x0 + x1) / 2f, cz = (z0 + z1) / 2f;
            float rx = ((x1 - x0) / 2f) + ContactReach, rz = ((z1 - z0) / 2f) + ContactReach;
            Blob(cx, y0 + 0.004f, cz, rx * 1.2f, rz * 1.2f, left, right, front, back, VolumeRole.Contact, order, item, 0, color.WithAlpha(ContactAlpha * alpha));
        }

        /// <summary>How far a contact shadow reaches past an item's foot (cells) and how dark it is at the foot.</summary>
        public const float ContactReach = 0.07f, ContactAlpha = 0.23f;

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
}
