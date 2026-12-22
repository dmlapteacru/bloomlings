using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One item of Twig's Slingshot+ as the page draws it (the physics reports one a frame for each item, the owner's
    /// "volumetric shapes" of 2026-12-14): its kind, its span (a plank's or a slab's width; 0 for the others), the middle of
    /// its box in world cells (<see cref="PhysicsView"/>), its turn, the hits it took (a cracking item shows its crack after
    /// the first), how often the acorn struck it (tin's dents, rubber's squash line), its flash after a hit (0–1), its
    /// alpha, which of its kind's designs it wears (the owner's pictures on it, <see cref="IVolumePictures"/>; 0 the
    /// look's own), its stable id (the physics' piece id: its surface's detail and its marks keep their place whatever else
    /// pops; −1 its place in the order added) and whether it is moving (a moving item casts no contact shadow).
    /// </summary>
    public readonly struct VolumeItem
    {
        /// <summary>The kind of a thing that is none of the table's items (the flying acorn, <see cref="VolumeRenderer.AddForm"/>).</summary>
        public const PhysicsItemKind NoKind = (PhysicsItemKind)(-1);

        public VolumeItem(PhysicsItemKind kind, float x, float y, float z, PhysicsRotation rotation, float span = 0f, int damage = 0, int struck = 0, float flash = 0f, float alpha = 1f, int design = 0, int id = -1, bool moving = false)
        {
            Id = id;
            Moving = moving;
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

        /// <summary>The piece's stable id (the physics' <c>PhysicsItem.Id</c>), or −1: then its place in the order added stands in.</summary>
        public int Id { get; }

        /// <summary>Whether it is moving (falling, tumbling, sliding): only an item at rest casts a contact shadow on what holds it.</summary>
        public bool Moving { get; }

        /// <summary>An item set down in a stage pose, its foot on a surface at height <paramref name="floor"/>, its middle at (x, z).</summary>
        public static VolumeItem Resting(PhysicsItemKind kind, PhysicsPose pose, float x, float z, float floor = 0f, float span = 0f, int design = 0, int id = -1)
        {
            (_, float height, _) = PhysicsVolumes.Posed(kind, pose, span);
            return new VolumeItem(kind, x, floor + (height / 2f), z, PhysicsRotation.Of(pose), span, design: design, id: id);
        }

        /// <summary>The same item with another damage, strike count, flash and alpha.</summary>
        public VolumeItem With(int damage, int struck, float flash, float alpha = 1f) =>
            new VolumeItem(Kind, X, Y, Z, Rotation, Span, damage, struck, flash, alpha, Design, Id, Moving);

        /// <summary>The same item in another of its kind's designs.</summary>
        public VolumeItem Wearing(int design) => new VolumeItem(Kind, X, Y, Z, Rotation, Span, Damage, Struck, Flash, Alpha, design, Id, Moving);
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

        /// <summary>It takes no sun shadow (a table's leg, always in its top's shade: its own paint says so, and it stays as clear as its foot).</summary>
        Lit = 4,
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

        /// <summary>No drawing: a solid's closed hull (its silhouette, for taps and the tests) where its edge is a mesh.</summary>
        Path,
    }

    /// <summary>What a command is, for the tests and the painter's bookkeeping.</summary>
    public enum VolumeRole : byte
    {
        Shadow,

        /// <summary>The solid's silhouette, the hull a tap is tested against: a <see cref="VolumeOp.Path"/> (its edge a mesh), or a closed stroke or a ring in its own hue (glossy things' faint rim, yarn's halo).</summary>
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

        /// <summary>A soft contact shadow of an item at rest on what holds it (drawn right after that solid): round its foot on a flat top, a small touch on a round one.</summary>
        Contact,

        /// <summary>The edge strip round a silhouette in the surface's own shaded hue (a mesh), and the edge of a region in another colour (a ball's yellow half).</summary>
        Edge,

        /// <summary>A whole form's surfaces (<see cref="IVolumeForms"/>) in its sheet's picture, lit by its vertices' colours.</summary>
        Form,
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
        public VolumeCommand(VolumeOp op, VolumeRole role, int face, int node, int item, int part, int first, int count, float width, float radius, Rgba color, int texture = -1, int indexFirst = 0, int indexCount = 0, bool vertexAlpha = false, bool tinted = false)
        {
            Tinted = tinted;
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

        /// <summary>Whether a mesh's vertices carry a colour each, multiplied with the picture (<see cref="VolumeDrawList.Tints"/>, their alphas in them): a form's light.</summary>
        public bool Tinted { get; }

        /// <summary>The <see cref="Face"/> of a form's outline: a tap inside it is settled by the form's own triangles.</summary>
        internal const int FormFace = -3;

        /// <summary>The same command moved in its list (a cached solid's replayed at another place in the order).</summary>
        internal VolumeCommand Moved(int node, int pointShift, int indexShift) =>
            new VolumeCommand(Op, Role, Face, node, Item, Part, First + pointShift, Count, Width, Radius, Color, Texture, IndexCount > 0 ? IndexFirst + indexShift : IndexFirst, IndexCount, VertexAlpha, Tinted);
    }

    /// <summary>The renderer's output, reused frame to frame: the commands in drawing order (far to near) over one point buffer.</summary>
    public sealed class VolumeDrawList
    {
        private float[] _points = new float[8192];
        private float[] _texels = new float[8192];
        private byte[] _alphas = new byte[4096];
        private uint[] _tints = new uint[4096];
        private ushort[] _indices = new ushort[16384];
        private VolumeCommand[] _commands = new VolumeCommand[1024];

        /// <summary>The points, U then V, two floats a point.</summary>
        public float[] Points => _points;

        /// <summary>The picture coordinates of a mesh's vertices, at their points' indices (two floats a point; others unused).</summary>
        public float[] Texels => _texels;

        /// <summary>A mesh vertex's alpha (0–255 at its point's index; a feathered skirt's 0), for <see cref="VolumeCommand.VertexAlpha"/>.</summary>
        public byte[] Alphas => _alphas;

        /// <summary>A form's vertices' colours (alpha, red, green, blue from the high byte), at their points' indices, for <see cref="VolumeCommand.Tinted"/> meshes only.</summary>
        public uint[] Tints => _tints;

        /// <summary>The meshes' triangles: vertex numbers counted from each mesh's first point.</summary>
        public ushort[] Indices => _indices;

        public int PointCount { get; private set; }

        public int IndexTotal { get; private set; }

        public int Count { get; private set; }

        public VolumeCommand this[int index] => _commands[index];

        /// <summary>The kinds drawn (bit k for <see cref="PhysicsItemKind"/> k), for the asset slots the painter marks.</summary>
        public long Kinds { get; private set; }

        /// <summary>The free solids' tags drawn (bit t for tag t below 32).</summary>
        public int Tags { get; private set; }

        /// <summary>Whether the list holds a place the page fills itself (<see cref="VolumeOp.Anchor"/>).</summary>
        public bool Anchored { get; private set; }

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
                    if (command.Face == VolumeCommand.FormFace && !OnForm(c, u, v))
                    {
                        continue;
                    }

                    return command.Item;
                }
            }

            return -1;
        }

        /// <summary>Whether a point is on one of the triangles of the form whose outline is command <paramref name="outline"/> (its meshes come right after it).</summary>
        private bool OnForm(int outline, float u, float v)
        {
            for (int c = outline + 1; c < Count && _commands[c].Item == _commands[outline].Item; c++)
            {
                VolumeCommand command = _commands[c];
                if (command.Role != VolumeRole.Form)
                {
                    continue;
                }

                for (int i = command.IndexFirst; i < command.IndexFirst + command.IndexCount; i += 3)
                {
                    int a = (command.First + _indices[i]) * 2, b = (command.First + _indices[i + 1]) * 2, d = (command.First + _indices[i + 2]) * 2;
                    float s0 = ((_points[b] - _points[a]) * (v - _points[a + 1])) - ((_points[b + 1] - _points[a + 1]) * (u - _points[a]));
                    float s1 = ((_points[d] - _points[b]) * (v - _points[b + 1])) - ((_points[d + 1] - _points[b + 1]) * (u - _points[b]));
                    float s2 = ((_points[a] - _points[d]) * (v - _points[d + 1])) - ((_points[a + 1] - _points[d + 1]) * (u - _points[d]));
                    if ((s0 >= 0f && s1 >= 0f && s2 >= 0f) || (s0 <= 0f && s1 <= 0f && s2 <= 0f))
                    {
                        return true;
                    }
                }
            }

            return false;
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
            Anchored = false;
        }

        internal void Note(int item, int kind, int tag)
        {
            if (item >= 0)
            {
                Kinds |= 1L << kind;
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
            Array.Resize(ref _tints, size / 2);
        }

        internal int Point(float u, float v)
        {
            Room(PointCount + 1);
            _points[PointCount * 2] = u;
            _points[(PointCount * 2) + 1] = v;
            _texels[PointCount * 2] = 0f;
            _texels[(PointCount * 2) + 1] = 0f;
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
                    && last.Item == command.Item && last.Part == command.Part && last.Face == command.Face && last.VertexAlpha == command.VertexAlpha && !last.Tinted && !command.Tinted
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
            Anchored |= command.Op == VolumeOp.Anchor;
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

        /// <summary>Appends a form (<see cref="VolumeFormEntry"/>) with its middle at (<paramref name="cu"/>, <paramref name="cv"/>): its outline, its meshes, its glints, a flash; <paramref name="part"/> the tag of a thing that is no item.</summary>
        internal void Append(VolumeFormEntry e, int node, int item, int part, float cu, float cv, float alpha, float flash)
        {
            Room(PointCount + (e.PointCount * (flash > 0f ? 2 : 1)) + e.HullCount);
            int hull = PointCount;
            for (int i = 0; i < e.HullCount; i++)
            {
                Point(cu + e.Hull[i * 2], cv + e.Hull[(i * 2) + 1]);
            }

            Add(new VolumeCommand(VolumeOp.Path, VolumeRole.Outline, VolumeCommand.FormFace, node, item, part, hull, e.HullCount, 0f, 0f, default));
            int first = PointCount, index = IndexTotal;
            Copy(e, cu, cv);
            Array.Copy(e.Tints, 0, _tints, first, e.PointCount);
            Rgba shown = Rgba.White.WithAlpha(Math.Max(0f, Math.Min(1f, alpha)));
            for (int k = 0; k < e.MeshCount; k++)
            {
                VolumeFormEntry.Mesh m = e.Meshes[k];
                Add(new VolumeCommand(VolumeOp.Mesh, m.Glint ? VolumeRole.Gloss : VolumeRole.Form, -1, node, item, part, first + m.First, m.Count, 0f, 0f, shown, m.Texture, index + m.IndexFirst, m.IndexCount, false, true));
            }

            if (flash <= 0f)
            {
                return;
            }

            // Struck: a short warm brightening. Its own colours, lit up as if by a lamp (never a white ghost of it)...
            float lit = Math.Min(1f, flash);
            lit *= lit;
            for (int i = 0; i < e.PointCount; i++)
            {
                if (e.Source[i] >= 0)
                {
                    uint t = _tints[first + i], r = (t >> 16) & 0xFF, g = (t >> 8) & 0xFF, b = t & 0xFF;
                    r = (uint)Math.Min(255f, r * (1f + (0.5f * lit)));
                    g = (uint)Math.Min(255f, g * (1f + (0.42f * lit)));
                    b = (uint)Math.Min(255f, b * (1f + (0.24f * lit)));
                    _tints[first + i] = (t & 0xFF000000u) | (r << 16) | (g << 8) | b;
                }
            }

            // ... and a breath of warm light over it.
            first = PointCount;
            index = IndexTotal;
            Copy(e, cu, cv);
            for (int i = 0; i < e.PointCount; i++)
            {
                _tints[first + i] = ((uint)(e.Source[i] >= 0 ? e.Alpha[i] : 0) << 24) | 0xFFE49Au;

                // As large on the white picture as on the page: a canvas leaves out a triangle with no size on its picture.
                _texels[(first + i) * 2] = 0.5f + (0.2f * e.Points[i * 2]);
                _texels[((first + i) * 2) + 1] = 0.5f + (0.2f * e.Points[(i * 2) + 1]);
            }

            for (int k = 0; k < e.MeshCount; k++)
            {
                VolumeFormEntry.Mesh m = e.Meshes[k];
                if (!m.Glint)
                {
                    Add(new VolumeCommand(VolumeOp.Mesh, VolumeRole.Flash, -1, node, item, part, first + m.First, m.Count, 0f, 0f, Rgba.White.WithAlpha(FlashLight * lit * Math.Min(1f, alpha)), VolumeSheet.White.Texture, index + m.IndexFirst, m.IndexCount, false, true));
                }
            }
        }

        /// <summary>How much warm light lies over a struck form at the blow.</summary>
        private const float FlashLight = 0.13f;

        private void Copy(VolumeFormEntry e, float cu, float cv)
        {
            int at = PointCount * 2, n = e.PointCount * 2;
            for (int i = 0; i < n; i += 2)
            {
                _points[at + i] = e.Points[i] + cu;
                _points[at + i + 1] = e.Points[i + 1] + cv;
            }

            Array.Copy(e.Texels, 0, _texels, at, n);
            while (IndexTotal + e.IndexCount > _indices.Length)
            {
                Array.Resize(ref _indices, _indices.Length * 2);
            }

            Array.Copy(e.Indices, 0, _indices, IndexTotal, e.IndexCount);
            PointCount += e.PointCount;
            IndexTotal += e.IndexCount;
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
    /// The ground of the scene (<see cref="VolumeRenderer.Ground"/>): a flat patch of a picture on the plane y =
    /// <see cref="Y"/> (its picture's top at the back), drawn first, and over it and round it the shadows of everything the sun
    /// sees, on a grid of <see cref="Step"/> cells from (<see cref="X0"/>, <see cref="Z0"/>) to (<see cref="X1"/>, <see cref="Z1"/>).
    /// </summary>
    public readonly struct VolumeGround : IEquatable<VolumeGround>
    {
        public VolumeGround(float y, float x0, float x1, float z0, float z1, int texture, float patchX0, float patchX1, float patchZ0, float patchZ1, Rgba shade, float step = 0.12f)
        {
            Y = y;
            X0 = x0;
            X1 = x1;
            Z0 = z0;
            Z1 = z1;
            Texture = texture;
            PatchX0 = patchX0;
            PatchX1 = patchX1;
            PatchZ0 = patchZ0;
            PatchZ1 = patchZ1;
            Shade = shade;
            Step = step;
        }

        public float Y { get; }

        public float X0 { get; }

        public float X1 { get; }

        public float Z0 { get; }

        public float Z1 { get; }

        /// <summary>The patch's picture (<see cref="SlingshotPhysicsMatcaps.Get"/>; below 0: none, the shadows alone).</summary>
        public int Texture { get; }

        public float PatchX0 { get; }

        public float PatchX1 { get; }

        public float PatchZ0 { get; }

        public float PatchZ1 { get; }

        /// <summary>The shadows' colour, its alpha their darkest.</summary>
        public Rgba Shade { get; }

        public float Step { get; }

        public bool Equals(VolumeGround o) => Y == o.Y && X0 == o.X0 && X1 == o.X1 && Z0 == o.Z0 && Z1 == o.Z1 && Texture == o.Texture && PatchX0 == o.PatchX0 && PatchX1 == o.PatchX1 && PatchZ0 == o.PatchZ0 && PatchZ1 == o.PatchZ1 && Shade.Equals(o.Shade) && Step == o.Step;

        public override bool Equals(object? obj) => obj is VolumeGround o && Equals(o);

        public override int GetHashCode() => HashCode.Combine(Y, X0, X1, Z0, Z1, Texture, Shade, Step);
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

        // The forms (IVolumeForms): drawn whole, at their first solid's place in the order.
        private readonly IVolumeForms? _forms;
        private readonly Dictionary<int, VolumeFormEntry> _entries = new Dictionary<int, VolumeFormEntry>();
        private VolumeFormEntry?[] _formOf = new VolumeFormEntry?[64];

        // The frame before: a table at rest is the same list again.
        private VolumeItem[] _itemsBefore = new VolumeItem[32];
        private Node[] _nodesBefore = new Node[64];
        private int _itemCountBefore = -1, _nodeCountBefore = -1;

        // A form's shadow is still fading back to rest: the next frame differs though nothing moves.
        private bool _settling;

        public VolumeRenderer(IVolumeLook look)
        {
            _look = look;
            _forms = look as IVolumeForms;
            _pictures = look as IVolumePictures;
            _brush = new VolumeBrush(_list);
        }

        /// <summary>Whether a solid drawn as last frame is copied from last frame's output (on by default; the tests compare both ways).</summary>
        public bool Caches { get; set; } = true;

        /// <summary>How many solids the last build copied from the frame before.</summary>
        public int Reused { get; private set; }

        /// <summary>How many forms the last build turned again (the others were copied or moved), and only lit again.</summary>
        public int Turned { get; private set; }

        public int Relit { get; private set; }

        /// <summary>
        /// A number that changes whenever the list does: the same number, the very same list (a table at rest), so a page may draw
        /// it again from its painter's memory (<c>IPainter.Retained</c>).
        /// </summary>
        public int Version { get; private set; }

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
            _ground = null;
        }

        // The sun (VolumeSun) and the ground under everything.
        private VolumeSun? _sunMade;

        /// <summary>Made with the first scene drawn (a megabyte): one that only asks for forms ahead has none.</summary>
        private VolumeSun _sun => _sunMade ??= new VolumeSun();
        private VolumeGround? _ground, _groundBefore;
        private bool _sunBefore;
        private float _cameraBefore;
        private float[] _groundPoints = Array.Empty<float>(), _groundTexels = Array.Empty<float>(), _groundWhite = Array.Empty<float>(), _groundSun = Array.Empty<float>();
        private byte[] _groundShade = Array.Empty<byte>();
        private int _groundAcross, _groundDeep;
        private VolumeGround _groundMade;
        private float _groundCamera = -1f;

        /// <summary>Whether things cast the sun's shadows on each other, on what catches them and on the ground (on by default; the timing and the tests turn it off).</summary>
        public bool Sun { get; set; } = true;

        /// <summary>The ground of this frame: a patch and the shadows on it, before (farther than) everything else.</summary>
        public void Ground(in VolumeGround ground) => _ground = ground;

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
            long form = _forms?.FormKey(item) ?? -1;
            VolumeModel? model = form >= 0 ? VolumeModels.Get(_forms!, form, item) : null;
            for (int p = 0; p < parts.Count; p++)
            {
                ref Node node = ref NewNode();
                Place(ref node, parts[p], item.X, item.Y, item.Z, item.Rotation);
                node.Model = model;
                node.Follows = model != null ? p : 0;
                node.Item = node.Whole = ItemCount;
                node.Seed = item.Id >= 0 ? item.Id : ItemCount;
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
        /// Adds a thing that is no item of the table but has a form of its own (the flying acorn): the look's form for
        /// <paramref name="thing"/> (its <see cref="IVolumeForms.FormKey"/>; <see cref="VolumeItem.NoKind"/>, its
        /// <see cref="VolumeItem.Design"/> says which), drawn <paramref name="size"/> times as big as it was built, in the order as
        /// the solid <paramref name="body"/> (already that big) would be; a tap goes through it. False, and nothing added, when the
        /// look has no such form. With <paramref name="with"/> (what <see cref="ItemCount"/> was when its first part was added) it is
        /// one more part of that thing: the two keep no sun from each other (a table's leg stands in its top's shade by its own paint).
        /// </summary>
        public bool AddForm(in VolumeItem thing, in PhysicsPart body, float size, int tag, VolumeShadow shadow = VolumeShadow.Casts, int with = -1)
        {
            long form = _forms?.FormKey(thing) ?? -1;
            if (form < 0)
            {
                return false;
            }

            if (ItemCount == _items.Length)
            {
                Array.Resize(ref _items, _items.Length * 2);
                Array.Resize(ref _itemBounds, _items.Length * 6);
            }

            _items[ItemCount] = thing;
            ref Node node = ref NewNode();
            Place(ref node, body, thing.X, thing.Y, thing.Z, thing.Rotation);
            node.Size = size;
            node.Model = VolumeModels.Get(_forms!, form, thing);
            node.Follows = 0;
            node.Item = ItemCount;
            node.Whole = with >= 0 ? with : ItemCount;
            node.Seed = thing.Id;
            node.Part = 0;
            node.Tag = tag;
            node.Shadow = shadow;
            node.Alpha = thing.Alpha;
            node.Flash = thing.Flash;
            node.Skin = default;
            node.Pictures = default;
            node.Ghost = false;
            ItemCount++;
            return true;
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
            node.Seed = -1;
            node.Part = -1;
            node.Tag = tag;
            node.Shadow = VolumeShadow.None;
            node.Alpha = 1f;
            node.Flash = 0f;
            node.Skin = default;
            node.Pictures = default;
            node.Ghost = true;
            node.Model = null;
            node.Follows = 0;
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
            node.Set(part.Shape, x + ox, y + oy, z + oz, part.Width, part.Height, part.Depth, part.Foot, turn, part.Profile);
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
            node.Seed = -1;
            node.Part = SolidCount;
            node.Tag = solid.Tag;
            node.Shadow = solid.Shadow;
            node.Alpha = solid.Alpha;
            node.Flash = 0f;
            node.Skin = solid.Skin;
            node.Pictures = default;
            node.Ghost = false;
            node.Model = null;
            node.Follows = 0;
            SolidCount++;
        }

        /// <summary>Orders the solids far to near and paints them into <see cref="List"/> (the list of the frame before when nothing changed).</summary>
        public VolumeDrawList Build()
        {
            int n = NodeCount;
            if (Caches && Unchanged(n))
            {
                Reused = n;
                Turned = 0;
                Relit = 0;
                return _list;
            }

            Version++;
            _list.Clear();
            SortRoom(n);

            ItemBounds();
            Shine(n);
            DrawGround();
            _edges = 0;
            Reused = 0;
            for (int i = 0; i < n; i += Group(i))
            {
                for (int j = i + Group(i); j < n; j += Group(j))
                {
                    int order = OrderGroups(i, j);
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
            Supports();
            Forms(n);
            for (int k = 0; k < n; k++)
            {
                int index = _order[k];
                if (index < 0)
                {
                    // An item's solids after its first: its form is drawn at the first's place.
                    continue;
                }

                ref Node node = ref _nodes[index];
                if (node.Ghost)
                {
                    _list.Add(new VolumeCommand(VolumeOp.Anchor, VolumeRole.Anchor, -1, k, -1, node.Tag, 0, 0, 0f, 0f, default));
                    continue;
                }

                int whose = node.Tag >= 0 ? -1 : node.Item;
                _list.Note(whose, whose >= 0 ? (int)_items[whose].Kind : 0, node.Tag);
                if (node.Model != null)
                {
                    if (_formOf[index] is { } form)
                    {
                        VolumeItem item = _items[node.Item];
                        (float cu, float cv, _) = PhysicsView.Project(form.Cx, form.Cy, form.Cz);
                        _list.Append(form, k, whose, whose < 0 ? node.Tag : 0, cu, cv, item.Alpha, item.Flash);
                    }
                }
                else if (Caches && _cache.Replay(index, ref node, node.Item >= 0 ? _items[node.Item] : default, _list, k))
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

                // The contact shadows on this solid of the items resting on it, straight after it (never over what is farther).
                for (int c = 0; c < _contactCount; c++)
                {
                    if (_contacts[c].Support == index)
                    {
                        ContactShadow(in _contacts[c], k);
                    }
                }
            }

            Remember(n);
            return _list;
        }

        // ---- The sun and the ground ----

        /// <summary>The scene as the sun sees it: every thing's solids (a thing that hardly shows casts nothing).</summary>
        private void Shine(int n)
        {
            if (!Sun)
            {
                return;
            }

            _sun.Clear();
            for (int i = 0; i < n; i++)
            {
                ref Node node = ref _nodes[i];
                if (node.Item >= 0 && !node.Ghost && node.Alpha > 0.03f)
                {
                    _sun.Cast(ref node, node.Whole, node.Alpha);
                }
            }
        }

        /// <summary>The patch, then the shadows on the ground as one mesh: a corner of the grid each its shade, nothing where none falls.</summary>
        private void DrawGround()
        {
            if (_ground is not { } g)
            {
                return;
            }

            if (!g.Equals(_groundMade) || _groundCamera != PhysicsView.CameraDegrees)
            {
                MakeGround(g);
            }

            int across = _groundAcross, deep = _groundDeep, count = across * deep;
            if (g.Texture >= 0)
            {
                int patch = _list.PointCount, from = _list.IndexTotal;
                for (int i = 0; i < count; i++)
                {
                    int at = _list.Point(_groundPoints[i * 2], _groundPoints[(i * 2) + 1], _groundTexels[i * 2], _groundTexels[(i * 2) + 1]);
                    _list.Tints[at] = 0xFFFFFFFFu;
                }

                for (int j = 0; j + 1 < deep; j++)
                {
                    for (int i = 0; i + 1 < across; i++)
                    {
                        int a = (j * across) + i;
                        if (_groundTexels[a * 2] < 1f && _groundTexels[(a + 1) * 2] > 0f && _groundTexels[(a * 2) + 1] > 0f && _groundTexels[((a + across) * 2) + 1] < 1f)
                        {
                            GroundQuad(a, across);
                        }
                    }
                }

                _list.Add(new VolumeCommand(VolumeOp.Mesh, VolumeRole.Form, -1, -1, -1, GroundTag, patch, count, 0f, 0f, Rgba.White, g.Texture, from, _list.IndexTotal - from, false, true));
            }

            if (!Sun)
            {
                return;
            }

            GroundFeet(g);
            // Row by row on several cores (each its own).
            System.Threading.Tasks.Parallel.For(0, deep, _groundRow ??= GroundRow);
            int any = 0;
            for (int i = 0; i < count; i++)
            {
                any |= _groundShade[i];
            }

            if (any == 0)
            {
                return;
            }

            Rgba color = g.Shade;
            uint rgb = ((uint)color.R << 16) | ((uint)color.G << 8) | color.B;
            int first = _list.PointCount, indices = _list.IndexTotal;
            for (int i = 0; i < count; i++)
            {
                int at = _list.Point(_groundPoints[i * 2], _groundPoints[(i * 2) + 1], _groundWhite[i * 2], _groundWhite[(i * 2) + 1]);
                _list.Tints[at] = (uint)(_groundShade[i] * color.A / 255) << 24 | rgb;
            }

            for (int j = 0; j + 1 < deep; j++)
            {
                for (int i = 0; i + 1 < across; i++)
                {
                    int a = (j * across) + i;
                    if ((_groundShade[a] | _groundShade[a + 1] | _groundShade[a + across] | _groundShade[a + across + 1]) > 1)
                    {
                        GroundQuad(a, across);
                    }
                }
            }

            _list.Add(new VolumeCommand(VolumeOp.Mesh, VolumeRole.Shadow, -1, -1, -1, GroundTag, first, count, 0f, 0f, Rgba.White, VolumeSheet.White.Texture, indices, _list.IndexTotal - indices, false, true));
        }

        private Action<int>? _groundRow;

        private void GroundRow(int j)
        {
            float away = j / (_groundDeep - 1f);
            for (int i = j * _groundAcross; i < (j + 1) * _groundAcross; i++)
            {
                // A tall stack's shadow melts into the lawn far behind it, past the tables' own.
                float shade = away >= 1f ? 0f : _sun.Softly(_groundSun[i * 3], _groundSun[(i * 3) + 1], _groundSun[(i * 3) + 2]) * Math.Min(1f, (1f - away) * 4.5f);
                _groundShade[i] = (byte)(shade * 255f);
            }
        }

        /// <summary>What lies on the ground or is about to darkens it all round its foot, as it does a table's top (<see cref="Shadows"/>).</summary>
        private void GroundFeet(in VolumeGround g)
        {
            var plane = new Node { Ax = 1f, Wz = 1f, Hx = 99f, Hz = 99f };
            for (int i = 0; i < NodeCount; i++)
            {
                ref Node node = ref _nodes[i];
                int at = node.Item * 6;
                if (node.Item < 0 || node.Part != 0 || node.Ghost || node.Whole != node.Item || (_itemBounds[at + 2] - g.Y) is not (< GroundNear and > -0.3f))
                {
                    continue;
                }

                float x0 = _itemBounds[at], x1 = _itemBounds[at + 1], z0 = _itemBounds[at + 4], z1 = _itemBounds[at + 5], near = 1f - (Math.Max(0f, _itemBounds[at + 2] - g.Y) / GroundNear);
                Blob((x0 + x1) / 2f, g.Y, (z0 + z1) / 2f, (x1 - x0) * 0.56f, (z1 - z0) * 0.56f, ref plane, VolumeRole.Shadow, -1, -1, GroundTag, _look.Shadow.WithAlpha(_look.Shadow.A / 255f * near * near * node.Alpha));
            }
        }

        /// <summary>How near the ground a thing's foot darkens it (cells).</summary>
        private const float GroundNear = 0.5f;

        /// <summary>The ground's commands' tag.</summary>
        public const int GroundTag = 30;

        private void GroundQuad(int a, int across)
        {
            _list.Index(a);
            _list.Index(a + 1);
            _list.Index(a + across + 1);
            _list.Index(a);
            _list.Index(a + across + 1);
            _list.Index(a + across);
        }

        private void MakeGround(in VolumeGround g)
        {
            _groundMade = g;
            _groundCamera = PhysicsView.CameraDegrees;
            _groundAcross = Math.Max(2, (int)MathF.Ceiling((g.X1 - g.X0) / g.Step) + 1);
            _groundDeep = Math.Max(2, (int)MathF.Ceiling((g.Z1 - g.Z0) / g.Step) + 1);
            int count = _groundAcross * _groundDeep;
            if (_groundShade.Length < count)
            {
                _groundPoints = new float[count * 2];
                _groundTexels = new float[count * 2];
                _groundWhite = new float[count * 2];
                _groundSun = new float[count * 3];
                _groundShade = new byte[count];
            }

            for (int j = 0; j < _groundDeep; j++)
            {
                for (int i = 0; i < _groundAcross; i++)
                {
                    int at = (j * _groundAcross) + i;
                    float x = g.X0 + ((g.X1 - g.X0) * i / (_groundAcross - 1)), z = g.Z0 + ((g.Z1 - g.Z0) * j / (_groundDeep - 1));
                    (_groundPoints[at * 2], _groundPoints[(at * 2) + 1], _) = PhysicsView.Project(x, g.Y, z);
                    _groundTexels[at * 2] = (x - g.PatchX0) / (g.PatchX1 - g.PatchX0);
                    _groundTexels[(at * 2) + 1] = (g.PatchZ1 - z) / (g.PatchZ1 - g.PatchZ0);

                    // On the white picture it has a size too: a canvas leaves out a triangle with none.
                    _groundWhite[at * 2] = 0.2f + (0.6f * i / (_groundAcross - 1));
                    _groundWhite[(at * 2) + 1] = 0.2f + (0.6f * j / (_groundDeep - 1));
                    VolumeSun.At(x, g.Y, z, out _groundSun[at * 3], out _groundSun[(at * 3) + 1], out _groundSun[(at * 3) + 2]);
                }
            }
        }

        // ---- Forms ----

        /// <summary>How many solids the one at <paramref name="i"/> leads: a form's all, any other its own.</summary>
        private int Group(int i)
        {
            if (_nodes[i].Model == null)
            {
                return 1;
            }

            int count = 1;
            while (i + count < NodeCount && _nodes[i + count].Follows > 0 && _nodes[i + count].Item == _nodes[i].Item)
            {
                count++;
            }

            return count;
        }

        /// <summary>
        /// Which of two groups of solids that overlap on the page is drawn first (<see cref="Order"/>): two solids of their own as
        /// they say; a form's solids by all their pairs, each by how much of the page it shares.
        /// </summary>
        private int OrderGroups(int i, int j)
        {
            float margin = SlingshotPhysicsVolume.AwayWidth * 2f, sum = 0f;
            int na = Group(i), nb = Group(j), only = 0;
            for (int p = i; p < i + na; p++)
            {
                for (int q = j; q < j + nb; q++)
                {
                    ref Node a = ref _nodes[p];
                    ref Node b = ref _nodes[q];
                    float u = Math.Min(a.MaxU, b.MaxU) - Math.Max(a.MinU, b.MinU) + margin, v = Math.Min(a.MaxV, b.MaxV) - Math.Max(a.MinV, b.MinV) + margin;
                    if (u < 0f || v < 0f)
                    {
                        continue;
                    }

                    only = Order(ref a, ref b);
                    sum += only * ((u * v) + 1e-6f);
                }
            }

            return na == 1 && nb == 1 ? only : Math.Sign(sum);
        }

        /// <summary>One worker's tools: the forms are readied on several cores when many turn at once, each on its own.</summary>
        private sealed class Bench
        {
            public readonly VolumeFormDrawer Drawer = new VolumeFormDrawer();
            public readonly VolumeOcclusion Near = new VolumeOcclusion();
        }

        /// <summary>The most cores a frame's forms take, and the least turning forms worth more than one.</summary>
        private const int Benches = 4, Worth = 5;

        private readonly Bench?[] _benches = new Bench?[Benches];
        private int[] _jobs = new int[32];
        private int _jobCount, _nextJob, _relit;
        private Action<int>? _work;

        /// <summary>
        /// Readies the forms: one that did not turn is kept (moved, or lit again when its neighbours changed), the others are turned
        /// again, on several cores when there are many (each form is its own work, so the result never depends on them).
        /// </summary>
        private void Forms(int n)
        {
            Turned = Relit = 0;
            _settling = false;
            if (_forms == null)
            {
                return;
            }

            if (_formOf.Length < n)
            {
                _formOf = new VolumeFormEntry?[n * 2];
            }

            if (_jobs.Length < n)
            {
                _jobs = new int[n * 2];
            }

            if (_entries.Count > 400 || _entries.Count > (2 * n) + 40)
            {
                // Things gone for good (a table cleared): their turned forms are let go.
                foreach (int gone in _entries.Where(e => e.Value.Frame < Version - 1).Select(e => e.Key).ToArray())
                {
                    _entries.Remove(gone);
                }
            }

            _jobCount = 0;
            for (int i = 0; i < n; i++)
            {
                _formOf[i] = null;
                ref Node node = ref _nodes[i];
                if (node.Model == null || node.Follows > 0 || _items[node.Item].Alpha <= 0.004f)
                {
                    continue;
                }

                VolumeItem item = _items[node.Item];
                int key = Caches ? (item.Id >= 0 ? item.Id : -1 - node.Item) : i;
                if (!_entries.TryGetValue(key, out VolumeFormEntry? entry))
                {
                    _entries[key] = entry = new VolumeFormEntry();
                }

                if (entry.Frame == Version)
                {
                    // Two items with one id: the second gets its own (never two workers on one).
                    entry = new VolumeFormEntry();
                }

                entry.Frame = Version;
                _formOf[i] = entry;
                _jobs[_jobCount++] = i;
                if (!Caches || !VolumeFormDrawer.Holds(entry, node.Model, node, item))
                {
                    entry.Fresh = !entry.Valid;
                    entry.Valid = false;
                    Turned++;
                }
                else
                {
                    Reused += Group(i);
                }
            }

            _nextJob = 0;
            _relit = 0;
            int benches = Turned >= Worth ? Math.Min(Benches, Environment.ProcessorCount) : 1;
            if (benches > 1)
            {
                System.Threading.Tasks.Parallel.For(0, benches, _work ??= Work);
            }
            else
            {
                Work(0);
            }

            Relit = _relit;

            for (int j = 0; j < _jobCount; j++)
            {
                _settling |= _formOf[_jobs[j]]!.Stir > 0f;
            }
        }

        /// <summary>The thing added as number <paramref name="item"/> (the checks').</summary>
        internal VolumeItem ItemAt(int item) => _items[item];

        /// <summary>The form an item was last drawn as, or null when it was drawn from its solids (the review tools').</summary>
        internal VolumeFormEntry? FormAt(int item)
        {
            for (int j = 0; j < _jobCount; j++)
            {
                if (_nodes[_jobs[j]].Item == item)
                {
                    return _formOf[_jobs[j]];
                }
            }

            return null;
        }

        /// <summary>One worker: takes the next form until none is left.</summary>
        private void Work(int worker)
        {
            Bench bench = _benches[worker] ??= new Bench();
            int job;
            while ((job = System.Threading.Interlocked.Increment(ref _nextJob) - 1) < _jobCount)
            {
                Ready(_jobs[job], bench);
            }
        }

        private void Ready(int index, Bench bench)
        {
            ref Node node = ref _nodes[index];
            VolumeItem item = _items[node.Item];
            VolumeFormEntry entry = _formOf[index]!;
            bool held = entry.Valid, moved = false;
            if (!held)
            {
                bench.Drawer.Build(entry, node.Model!, item.X, item.Y, item.Z, node);
                entry.Stir = entry.Fresh || !item.Moving ? 0f : Math.Min(1f, entry.Stir + 0.12f);
            }
            else
            {
                // A hair's tremble of a thing at rest is no move.
                moved = Math.Abs(entry.Cx - item.X) + Math.Abs(entry.Cy - item.Y) + Math.Abs(entry.Cz - item.Z) > 8e-4f;
                if (moved)
                {
                    (entry.Cx, entry.Cy, entry.Cz) = (item.X, item.Y, item.Z);
                }

                entry.Stir = moved && item.Moving ? Math.Min(1f, entry.Stir + 0.12f) : Math.Max(0f, entry.Stir - 0.08f);
            }

            bool catches = (node.Shadow & VolumeShadow.Catches) != 0;
            if (catches)
            {
                // A table's top takes its things' foot shadows as blobs (Shadows).
                bench.Near.Clear();
            }
            else
            {
                Neighbours(index, bench.Near);
            }

            int sun = VolumeSun.Unshaded;
            bool shaded = Sun && (node.Shadow & VolumeShadow.Lit) == 0;
            if (shaded)
            {
                float a0 = float.MaxValue, a1 = float.MinValue, b0 = float.MaxValue, b1 = float.MinValue, low = float.MaxValue;
                for (int i = index; i < index + Group(index); i++)
                {
                    VolumeSun.Box(ref _nodes[i], ref a0, ref a1, ref b0, ref b1, ref low);
                }

                sun = _sun.Seen(a0, a1, b0, b1, low, node.Whole);
            }

            if (!held || moved || entry.Near != bench.Near.Key || entry.Sun != sun)
            {
                entry.Sun = sun;
                // Nothing between the sun and it: it need not ask.
                VolumeFormDrawer.Light(entry, bench.Near, shaded && sun != VolumeSun.Unshaded ? _sun : null, node.Whole);
                if (held)
                {
                    System.Threading.Interlocked.Increment(ref _relit);
                }
            }
        }

        /// <summary>The solids near enough to a form's item to darken it where they meet: other items' and the table's.</summary>
        private void Neighbours(int index, VolumeOcclusion near)
        {
            near.Clear();
            int item = _nodes[index].Item, at = item * 6;
            const float C = VolumeOcclusion.Contact;
            float x0 = _itemBounds[at] - C, x1 = _itemBounds[at + 1] + C, y0 = _itemBounds[at + 2] - C, y1 = _itemBounds[at + 3] + C, z0 = _itemBounds[at + 4] - C, z1 = _itemBounds[at + 5] + C;
            for (int i = 0; i < NodeCount; i++)
            {
                ref Node node = ref _nodes[i];
                if (node.Item == item || node.Ghost || (node.Item < 0 && (node.Shadow & VolumeShadow.Catches) == 0) || node.Alpha < 0.5f)
                {
                    continue;
                }

                if (node.X1 > x0 && node.X0 < x1 && node.Y1 > y0 && node.Y0 < y1 && node.Z1 > z0 && node.Z0 < z1)
                {
                    near.Add(node);
                }
            }
        }

        // ---- The frame before ----

        private bool Unchanged(int n)
        {
            if (n != _nodeCountBefore || ItemCount != _itemCountBefore || _settling || Sun != _sunBefore || _cameraBefore != PhysicsView.CameraDegrees || !Nullable.Equals(_ground, _groundBefore))
            {
                return false;
            }

            for (int i = 0; i < ItemCount; i++)
            {
                ref VolumeItem a = ref _items[i];
                ref VolumeItem b = ref _itemsBefore[i];
                if (a.X != b.X || a.Y != b.Y || a.Z != b.Z || a.Moving != b.Moving || !VolumeMeshCache.Same(a, b))
                {
                    return false;
                }
            }

            for (int i = 0; i < n; i++)
            {
                ref Node a = ref _nodes[i];
                ref Node b = ref _nodesBefore[i];
                if (a.Cx != b.Cx || a.Cy != b.Cy || a.Cz != b.Cz || !ReferenceEquals(a.Model, b.Model) || !VolumeMeshCache.Same(ref a, ref b))
                {
                    return false;
                }
            }

            return true;
        }

        private void Remember(int n)
        {
            if (!Caches)
            {
                _nodeCountBefore = -1;
                return;
            }

            if (_nodesBefore.Length < n)
            {
                _nodesBefore = new Node[_nodes.Length];
            }

            if (_itemsBefore.Length < ItemCount)
            {
                _itemsBefore = new VolumeItem[_items.Length];
            }

            Array.Copy(_nodes, _nodesBefore, n);
            Array.Copy(_items, _itemsBefore, ItemCount);
            _nodeCountBefore = n;
            _itemCountBefore = ItemCount;
            _groundBefore = _ground;
            _sunBefore = Sun;
            _cameraBefore = PhysicsView.CameraDegrees;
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
                _brush.EdgeUnder();
                _look.Decorate(_brush, item, node.Part, VolumeLayer.Surface);
                _brush.Edge();
                _look.Decorate(_brush, item, node.Part, VolumeLayer.Front);
            }
            else
            {
                _look.DecorateSolid(_brush, node.Tag, VolumeLayer.Behind);
                _brush.Body();
                _brush.EdgeUnder();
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
                _done[i] = _nodes[i].Follows > 0;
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
                if (best < 0)
                {
                    // Only what follows a form's first solid is left.
                    continue;
                }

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
                ref Node node = ref NewNode();
                node.Depth = depths[i];
                node.Follows = 0;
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
            bool sideways = false, camera = PhysicsView.Camera;
            float ex = 0f, ey = 0f, ez = 0f, far = 1f;
            if (camera)
            {
                (ex, ey, ez) = PhysicsView.Eye;
                float mx = ((a.Cx + b.Cx) / 2f) - ex, my = ((a.Cy + b.Cy) / 2f) - ey, mz = ((a.Cz + b.Cz) / 2f) - ez;
                far = (float)Math.Sqrt((mx * mx) + (my * my) + (mz * mz));
            }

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
                if (camera)
                {
                    // On which side of the plane between them the eye is, by how squarely it looks at it.
                    float plane = (Math.Max(la, lb) + Math.Min(ha, hb)) / 2f;
                    toward = (plane - ((nx * ex) + (ny * ey) + (nz * ez))) / far;
                }

                // A plane seen edge on tells nothing; through the camera a hair off it already shows a side.
                float edgeOn = camera ? 0.01f : 0.05f;
                bool aNear = ((la + ha) < (lb + hb)) == (toward > 0f);
                if (overlap >= SlingshotPhysicsVolume.Touch)
                {
                    // Sunk into each other along it: kept in case nothing separates them.
                    if (Math.Abs(toward) >= edgeOn && overlap < sunk)
                    {
                        sunk = overlap;
                        sunkResult = aNear ? -1 : 1;
                    }

                    continue;
                }

                if (Math.Abs(toward) < edgeOn)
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
                node.Extent(1f, 0f, 0f, out float lx, out float hx);
                node.Extent(0f, 1f, 0f, out float ly, out float hy);
                node.Extent(0f, 0f, 1f, out float lz, out float hz);
                (node.X0, node.X1, node.Y0, node.Y1, node.Z0, node.Z1) = (lx, hx, ly, hy, lz, hz);
                if (node.Item < 0)
                {
                    continue;
                }

                int at = node.Item * 6;
                _itemBounds[at] = Math.Min(_itemBounds[at], lx);
                _itemBounds[at + 1] = Math.Max(_itemBounds[at + 1], hx);
                _itemBounds[at + 2] = Math.Min(_itemBounds[at + 2], ly);
                _itemBounds[at + 3] = Math.Max(_itemBounds[at + 3], hy);
                _itemBounds[at + 4] = Math.Min(_itemBounds[at + 4], lz);
                _itemBounds[at + 5] = Math.Max(_itemBounds[at + 5], hz);
            }
        }

        /// <summary>
        /// The foot shadows on a catcher's top (a table's): one soft ellipse under each item (and each solid that casts one)
        /// whose middle is over the top and whose foot is less than <see cref="ShadowReach"/> over it, smaller and fainter the
        /// higher it is, cut off at the top's edges however it is turned. What the sun's own shadow does not do: a thing darkens
        /// what it stands on all round.
        /// </summary>
        private void Shadows(ref Node catcher, int order)
        {
            catcher.Extent(0f, 1f, 0f, out _, out float top);
            Rgba color = _look.Shadow;
            for (int i = 0; i < NodeCount; i++)
            {
                float x0, x1, y0, z0, z1, alpha;
                ref Node node = ref _nodes[i];
                if (node.Item >= 0)
                {
                    if (node.Part != 0 || node.Item == catcher.Item || (node.Shadow & VolumeShadow.Casts) == 0)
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
                float dx = cx - catcher.Cx, dz = cz - catcher.Cz;
                if (Math.Abs((dx * catcher.Ax) + (dz * catcher.Az)) > catcher.Hx || Math.Abs((dx * catcher.Wx) + (dz * catcher.Wz)) > catcher.Hz || height < -0.2f || height > ShadowReach)
                {
                    continue;
                }

                float fade = 1f - (Math.Max(0f, height) / ShadowReach);
                if (node.Model != null)
                {
                    // Forms stand on one another in packs: what rests on another leaves the top's shadow to it; what falls brings its own along.
                    float stir = _formOf[i] is { } form ? form.Stir : 0f, rest = Math.Max(0f, 1f - (Math.Max(0f, height) / 0.12f));
                    fade *= rest + ((1f - rest) * stir * fade);
                    if (fade < 0.01f)
                    {
                        continue;
                    }
                }

                float grow = 1.15f + (0.3f * (1f - fade));
                float rx = (x1 - x0) * 0.5f * grow, rz = (z1 - z0) * 0.5f * grow;
                Blob(cx, top, cz, rx, rz, ref catcher, VolumeRole.Shadow, order, node.Item, node.Part, color.WithAlpha(color.A / 255f * fade * alpha * (Sun ? 0.8f : 1f)));
            }
        }

        /// <summary>A soft shadow ellipse on the plane y = <paramref name="y"/> (an indexed fan over the blob picture), cut off at a level box's edges.</summary>
        private void Blob(float cx, float y, float cz, float rx, float rz, ref Node on, VolumeRole role, int order, int item, int part, Rgba color)
        {
            const int points = 24;
            int texture = SlingshotPhysicsMatcaps.Blob(Rgba.White);
            (float cu, float cv, _) = PhysicsView.Project(cx, y, cz);
            int first = _list.Point(cu, cv, 0.5f, 0.5f);
            for (int k = 0; k < points; k++)
            {
                float x = cx + (rx * BlobCos[k]), z = cz + (rz * BlobSin[k]), dx = x - on.Cx, dz = z - on.Cz;
                float p = (dx * on.Ax) + (dz * on.Az), q = (dx * on.Wx) + (dz * on.Wz);
                if (Math.Abs(p) > on.Hx || Math.Abs(q) > on.Hz)
                {
                    p = Math.Max(-on.Hx, Math.Min(on.Hx, p));
                    q = Math.Max(-on.Hz, Math.Min(on.Hz, q));
                    x = on.Cx + (p * on.Ax) + (q * on.Wx);
                    z = on.Cz + (p * on.Az) + (q * on.Wz);
                }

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

            // Its colour in its vertices over the one white blob: a table's shadows, one after another, go in one call.
            uint tint = ((uint)color.A << 24) | ((uint)color.R << 16) | ((uint)color.G << 8) | color.B;
            for (int k = 0; k <= points; k++)
            {
                _list.Tints[first + k] = tint;
            }

            _list.Add(new VolumeCommand(VolumeOp.Mesh, role, -1, order, item, part, first, points + 1, 0f, 0f, Rgba.White, texture, indexFirst, points * 3, false, true));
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

        /// <summary>One item at rest touching a solid of another under it: where, and how its contact shadow is drawn.</summary>
        private struct Touching
        {
            public int Support, Item, Up;
            public bool Round;
            public float X, Y, Z, Rx, Rz, Du, Dv;
        }

        private Touching[] _contacts = new Touching[32];
        private int _contactCount;

        /// <summary>
        /// Finds what each item at rest stands on (the owner's reference: a gentle darkening wherever things meet): a solid of
        /// another item with a flat top turned up (a box's face, a standing round part's cap) whose top the item's foot middle is
        /// over, touching it; or a round solid (a lying keg, a stone, a ball) the item touches from above. A moving item casts
        /// none (it would float in the air), nor does a fading one.
        /// </summary>
        private void Supports()
        {
            _contactCount = 0;
            for (int item = 0; item < ItemCount; item++)
            {
                VolumeItem it = _items[item];
                if (it.Moving || it.Alpha <= 0.05f)
                {
                    continue;
                }

                int at = item * 6;
                float x0 = _itemBounds[at], x1 = _itemBounds[at + 1], y0 = _itemBounds[at + 2], y1 = _itemBounds[at + 3], z0 = _itemBounds[at + 4], z1 = _itemBounds[at + 5];
                float cx = (x0 + x1) / 2f, cy = (y0 + y1) / 2f, cz = (z0 + z1) / 2f;
                int flat = -1, up = 0;
                float flatTop = float.MinValue;
                for (int i = 0; i < NodeCount; i++)
                {
                    ref Node other = ref _nodes[i];
                    // A form carries its neighbours' shade in its own colours.
                    if (other.Item < 0 || other.Item == item || other.Ghost || other.Alpha <= 0.05f || other.Model != null)
                    {
                        continue;
                    }

                    if (FlatTop(ref other, out int axis, out float top))
                    {
                        if (Math.Abs(top - y0) < 0.06f && top > flatTop && OverTop(ref other, axis, cx, cz))
                        {
                            flat = i;
                            up = axis;
                            flatTop = top;
                        }

                        continue;
                    }

                    if (other.Shape == PhysicsPartShape.Box || other.Shape == PhysicsPartShape.Roof)
                    {
                        continue;
                    }

                    // A round solid under it: the touch on the line from its middle (across its axis for a lying round part).
                    float dx = cx - other.Cx, dy = cy - other.Cy, dz = cz - other.Cz;
                    float along = 0f;
                    if (IsTurned(other.Shape))
                    {
                        float middle = (dx * other.Bx) + (dy * other.By) + (dz * other.Bz);
                        dx -= middle * other.Bx;
                        dy -= middle * other.By;
                        dz -= middle * other.Bz;

                        // The touch runs along the round part's axis where both are: seen at its end toward the viewer.
                        float c = (other.Cx * other.Bx) + (other.Cy * other.By) + (other.Cz * other.Bz);
                        float lo = Math.Max(ItemLow(item, other.Bx, other.By, other.Bz) - c, -0.9f * other.Hy);
                        float hi = Math.Min(-ItemLow(item, -other.Bx, -other.By, -other.Bz) - c, 0.9f * other.Hy);
                        if (lo > hi)
                        {
                            continue;
                        }

                        along = (other.By * SlingshotPhysicsVolume.Sin) - (other.Bz * SlingshotPhysicsVolume.Cos) >= 0f ? hi : lo;
                    }

                    float l = (float)Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
                    if (l < 1e-4f || dy / l < 0.35f)
                    {
                        continue;
                    }

                    dx /= l;
                    dy /= l;
                    dz /= l;
                    other.Extent(dx, dy, dz, out _, out float high);
                    float low = ItemLow(item, dx, dy, dz);
                    if (Math.Abs(low - high) > 0.05f)
                    {
                        continue;
                    }

                    float reach = high - ((other.Cx * dx) + (other.Cy * dy) + (other.Cz * dz));
                    float px = other.Cx + (along * other.Bx) + (dx * reach), py = other.Cy + (along * other.By) + (dy * reach), pz = other.Cz + (along * other.Bz) + (dz * reach);
                    float du = dx, dv = (dy * SlingshotPhysicsVolume.Cos) + (dz * SlingshotPhysicsVolume.Sin), dl = (float)Math.Sqrt((du * du) + (dv * dv));
                    Room(ref _contacts, _contactCount + 1);
                    _contacts[_contactCount++] = new Touching
                    {
                        Support = i, Item = item, Round = true, X = px, Y = py, Z = pz,
                        Rx = Math.Min(0.16f, 0.35f * Math.Min(x1 - x0, z1 - z0) + 0.04f), Rz = 0.05f,
                        Du = dl > 1e-4f ? du / dl : 0f, Dv = dl > 1e-4f ? dv / dl : 1f,
                    };
                }

                if (flat >= 0)
                {
                    Room(ref _contacts, _contactCount + 1);
                    _contacts[_contactCount++] = new Touching
                    {
                        Support = flat, Item = item, Up = up, X = cx, Y = flatTop, Z = cz,
                        Rx = ((x1 - x0) / 2f) + ContactReach, Rz = ((z1 - z0) / 2f) + ContactReach,
                    };
                }
            }
        }

        private static void Room(ref Touching[] array, int length)
        {
            if (array.Length < length)
            {
                Array.Resize(ref array, Math.Max(length, array.Length * 2));
            }
        }

        /// <summary>An item's lowest extent along a unit axis (over all its solids).</summary>
        private float ItemLow(int item, float nx, float ny, float nz)
        {
            float low = float.MaxValue;
            for (int i = 0; i < NodeCount; i++)
            {
                if (_nodes[i].Item == item)
                {
                    _nodes[i].Extent(nx, ny, nz, out float l, out _);
                    low = Math.Min(low, l);
                }
            }

            return low;
        }

        /// <summary>
        /// Whether a solid has a flat top turned up (within about 18° of level): a box's face, a standing round part's cap. Its
        /// axis (1 + the frame's axis, negative for the axis's −side) and the top's height at its middle.
        /// </summary>
        private static bool FlatTop(ref Node node, out int axis, out float top)
        {
            axis = 0;
            top = 0f;
            int from = node.Shape == PhysicsPartShape.Box ? 0 : IsTurned(node.Shape) ? 1 : -1;
            int to = node.Shape == PhysicsPartShape.Box ? 2 : from;
            for (int k = Math.Max(0, from); from >= 0 && k <= to; k++)
            {
                float y = k == 0 ? node.Ay : k == 1 ? node.By : node.Wy;
                if (Math.Abs(y) > 0.95f)
                {
                    float h = k == 0 ? node.Hx : k == 1 ? node.Hy : node.Hz;
                    axis = y > 0f ? k + 1 : -(k + 1);
                    top = node.Cy + (h * Math.Abs(y));
                    return true;
                }
            }

            return false;
        }

        /// <summary>The top face's half sizes in its own two directions (a cap's radius twice).</summary>
        private static void TopSize(ref Node node, int axis, out int a, out int b, out float ha, out float hb, out float radius)
        {
            int k = Math.Abs(axis) - 1;
            a = k == 0 ? 1 : 0;
            b = k == 2 ? 1 : 2;
            ha = a == 0 ? node.Hx : node.Hy;
            hb = b == 1 ? node.Hy : node.Hz;
            radius = 0f;
            if (node.Shape != PhysicsPartShape.Box)
            {
                radius = node.Hx * (axis > 0 ? node.Head : node.Foot);
                a = 0;
                b = 2;
            }
        }

        /// <summary>Whether the point (x, z) is over a solid's flat top (in its own frame).</summary>
        private static bool OverTop(ref Node node, int axis, float x, float z)
        {
            TopSize(ref node, axis, out int a, out int b, out float ha, out float hb, out float radius);
            node.Axis(a, out float ax, out _, out float az);
            node.Axis(b, out float bx, out _, out float bz);
            float dx = x - node.Cx, dz = z - node.Cz;
            float p = (dx * ax) + (dz * az), q = (dx * bx) + (dz * bz);
            return radius > 0f ? (p * p) + (q * q) <= radius * radius : Math.Abs(p) <= ha && Math.Abs(q) <= hb;
        }

        /// <summary>
        /// An item's contact shadow on what holds it (the owner's reference: a gentle darkening of the receiver's own hue where
        /// things meet): on a flat top a soft ellipse round its foot clamped to that top in the top's own frame; on a round solid
        /// a small soft crescent at the touch, which the item itself covers above it.
        /// </summary>
        private void ContactShadow(in Touching touch, int order)
        {
            ref Node support = ref _nodes[touch.Support];
            float alpha = _items[touch.Item].Alpha * Math.Min(1f, support.Alpha);
            VolumeSkin skin = support.Skin;
            if (touch.Round)
            {
                Rgba side = Shade(skin.Family, skin.Side, 0.62f);
                (float u, float v, _) = PhysicsView.Project(touch.X, touch.Y, touch.Z);
                ViewBlob(u, v, touch.Rx, touch.Rz, touch.Du, touch.Dv, VolumeRole.Contact, order, touch.Item, side.WithAlpha(ContactAlpha * 1.1f * alpha));
                return;
            }

            Rgba albedo = touch.Up == 2 ? skin.Top : touch.Up == -2 ? skin.Foot : skin.Side;
            VolumeFamily family = Math.Abs(touch.Up) == 2 ? skin.TopFamily : skin.Family;
            if (support.Shape == PhysicsPartShape.Ellipsoid)
            {
                albedo = skin.Upper;
            }

            Rgba color = Shade(family, albedo, 0.6f);
            TopBlob(ref support, touch.Up, touch.X, touch.Y, touch.Z, touch.Rx, touch.Rz, order, touch.Item, color.WithAlpha(ContactAlpha * alpha));
        }

        /// <summary>A receiver's own hue in the shade of a contact (as a multiply would give): its albedo's value times <paramref name="mul"/>, a little more saturated.</summary>
        private static Rgba Shade(VolumeFamily family, Rgba albedo, float mul) =>
            SlingshotPhysicsMatcaps.Deepen(albedo, mul, family == VolumeFamily.Moss ? 0.04f : 0.08f);

        /// <summary>A soft ellipse on a solid's flat top: its points clamped to the top in the top's own frame, then projected.</summary>
        private void TopBlob(ref Node node, int axis, float cx, float y, float cz, float rx, float rz, int order, int item, Rgba color)
        {
            const int points = 24;
            TopSize(ref node, axis, out int a, out int b, out float ha, out float hb, out float radius);
            node.Axis(a, out float ax, out float ay, out float az);
            node.Axis(b, out float bx, out float by, out float bz);
            node.Axis(Math.Abs(axis) - 1, out float ux, out float uy, out float uz);
            float sign = axis > 0 ? 1f : -1f, h = Math.Abs(axis) == 1 ? node.Hx : Math.Abs(axis) == 2 ? node.Hy : node.Hz;
            float ox = node.Cx + (ux * h * sign), oy = node.Cy + (uy * h * sign), oz = node.Cz + (uz * h * sign);
            int texture = SlingshotPhysicsMatcaps.Blob(color.WithAlpha(1f));
            int first = -1;
            for (int k = -1; k < points; k++)
            {
                float x = k < 0 ? cx : cx + (rx * BlobCos[k]), z = k < 0 ? cz : cz + (rz * BlobSin[k]);
                float p = ((x - ox) * ax) + ((z - oz) * az), q = ((x - ox) * bx) + ((z - oz) * bz);
                if (radius > 0f)
                {
                    float d = (float)Math.Sqrt((p * p) + (q * q));
                    if (d > radius)
                    {
                        p *= radius / d;
                        q *= radius / d;
                    }
                }
                else
                {
                    p = Math.Max(-ha, Math.Min(ha, p));
                    q = Math.Max(-hb, Math.Min(hb, q));
                }

                // On the top's plane, a hair over it.
                float wx = ox + (ax * p) + (bx * q) + (ux * sign * 0.004f), wy = oy + (ay * p) + (by * q) + (uy * sign * 0.004f), wz = oz + (az * p) + (bz * q) + (uz * sign * 0.004f);
                (float u, float v, _) = PhysicsView.Project(wx, wy, wz);
                float s = k < 0 ? 0.5f : 0.5f + (0.5f * (wx - cx) / Math.Max(1e-4f, rx)), t = k < 0 ? 0.5f : 0.5f - (0.5f * (wz - cz) / Math.Max(1e-4f, rz));
                int index = _list.Point(u, v, s, t);
                first = first < 0 ? index : first;
            }

            int indexFirst = _list.IndexTotal;
            for (int k = 0; k < points; k++)
            {
                _list.Index(0);
                _list.Index(1 + k);
                _list.Index(1 + ((k + 1) % points));
            }

            _list.Add(new VolumeCommand(VolumeOp.Mesh, VolumeRole.Contact, -1, order, item, 0, first, points + 1, 0f, 0f, color, texture, indexFirst, points * 3));
        }

        /// <summary>A soft ellipse on the page (half sizes <paramref name="ru"/> along the touch's tangent, <paramref name="rv"/> across it).</summary>
        private void ViewBlob(float cu, float cv, float ru, float rv, float du, float dv, VolumeRole role, int order, int item, Rgba color)
        {
            const int points = 24;
            int texture = SlingshotPhysicsMatcaps.Blob(color.WithAlpha(1f));
            int first = _list.Point(cu, cv, 0.5f, 0.5f);
            for (int k = 0; k < points; k++)
            {
                float c = BlobCos[k], sn = BlobSin[k];
                // The long axis along the tangent (−dv, du), the short one along the touch's direction.
                float u = cu + (ru * c * -dv) + (rv * sn * du), v = cv + (ru * c * du) + (rv * sn * dv);
                _list.Point(u, v, 0.5f + (0.5f * c), 0.5f - (0.5f * sn));
            }

            int indexFirst = _list.IndexTotal;
            for (int k = 0; k < points; k++)
            {
                _list.Index(0);
                _list.Index(1 + k);
                _list.Index(1 + ((k + 1) % points));
            }

            _list.Add(new VolumeCommand(VolumeOp.Mesh, role, -1, order, item, 0, first, points + 1, 0f, 0f, color, texture, indexFirst, points * 3));
        }

        /// <summary>How far a contact shadow reaches past an item's foot (cells) and how dark it is at the foot (a multiply of the receiver's hue).</summary>
        public const float ContactReach = 0.04f, ContactAlpha = 0.4f;

        /// <summary>How high over the table an item's foot may be and still cast a blob shadow on it (cells).</summary>
        public const float ShadowReach = 1.2f;

        /// <summary>Whether a solid is round about its own axis with flat ends: a cylinder, a frustum or one turned by a half outline.</summary>
        internal static bool IsTurned(PhysicsPartShape shape) => shape == PhysicsPartShape.Cylinder || shape == PhysicsPartShape.Frustum || shape == PhysicsPartShape.Turned;

        /// <summary>One solid placed in the world: its shape, middle, frame (three unit axes), half sizes and its page bounds.</summary>
        internal struct Node
        {
            public PhysicsPartShape Shape;
            public float Cx, Cy, Cz;
            public float Ax, Ay, Az, Bx, By, Bz, Wx, Wy, Wz;
            public float Hx, Hy, Hz, Foot;

            /// <summary>A turned solid's half outline (<see cref="PhysicsPartShape.Turned"/>), else null; its top's radius as a share of its widest.</summary>
            public PhysicsProfile? Profile;
            public float Head;
            public int Item, Part, Tag;

            /// <summary>The item it casts the sun's shadow as and never takes it from (its own, or the first part's of a thing of several forms).</summary>
            public int Whole;

            /// <summary>The item's stable id (<see cref="VolumeItem.Id"/>, else its place in the order added); −1 for a free solid.</summary>
            public int Seed;
            public VolumeShadow Shadow;
            public float Alpha, Flash;
            public VolumeSkin Skin;
            public VolumePictures Pictures;
            public bool Ghost;
            public float Depth, MinU, MaxU, MinV, MaxV;

            /// <summary>Its world box.</summary>
            public float X0, X1, Y0, Y1, Z0, Z1;

            /// <summary>The form its item is drawn as (<see cref="IVolumeForms"/>), and its number among that item's solids (0: the first, or no form).</summary>
            public VolumeModel? Model;
            public int Follows;

            /// <summary>How many times as big as it was built its form is drawn.</summary>
            public float Size;

            public void Set(PhysicsPartShape shape, float x, float y, float z, float width, float height, float depth, float foot, PhysicsRotation turn, PhysicsProfile? profile = null)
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
                Hz = (IsTurned(shape) || shape == PhysicsPartShape.Sphere ? width : depth) / 2f;
                if (shape == PhysicsPartShape.Sphere)
                {
                    Hy = Hx;
                }

                Profile = profile;
                Foot = profile != null ? profile.Foot : shape == PhysicsPartShape.Frustum || shape == PhysicsPartShape.Ellipsoid ? foot : 1f;
                Head = profile != null ? profile.Top : 1f;
                Size = 1f;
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
                        // A whole ball's extent, or past its flat (cut at Hy) the flat's rim.
                        float whole = Hy / Foot, level = (float)Math.Sqrt((Hx * a * Hx * a) + (Hz * w * Hz * w));
                        float e = (float)Math.Sqrt((level * level) + (whole * b * whole * b));
                        if (whole * whole * Math.Abs(b) > Hy * e)
                        {
                            e = (Hy * Math.Abs(b)) + (level * (float)Math.Sqrt(Math.Max(0f, 1f - (Foot * Foot))));
                        }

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

                    case PhysicsPartShape.Turned:
                    {
                        float radial = Hx * (float)Math.Sqrt((a * a) + (w * w)), up = Hy * b;
                        low = float.MaxValue;
                        high = float.MinValue;
                        for (int i = 0; i < Profile!.Count; i++)
                        {
                            float at = up * Profile.Y(i), reach = radial * Profile.Radius(i);
                            low = Math.Min(low, at - reach);
                            high = Math.Max(high, at + reach);
                        }

                        low += c;
                        high += c;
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
                if (PhysicsView.Camera)
                {
                    // Its box along the view, nearer end and farther: no smaller than it shows.
                    Extent(0f, -SlingshotPhysicsVolume.Sin, SlingshotPhysicsVolume.Cos, out float near, out float away);
                    float kn = PhysicsView.ScaleAt(near), ka = PhysicsView.ScaleAt(away);
                    const float m = PhysicsView.Mid, e = PhysicsView.EyeV;
                    MinU = m + Math.Min((MinU - m) * kn, (MinU - m) * ka);
                    MaxU = m + Math.Max((MaxU - m) * kn, (MaxU - m) * ka);
                    MinV = e + Math.Min((MinV - e) * kn, (MinV - e) * ka);
                    MaxV = e + Math.Max((MaxV - e) * kn, (MaxV - e) * ka);
                }
            }
        }
    }
}
