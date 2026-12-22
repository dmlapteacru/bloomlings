using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// What a thing is inside when it breaks (<see cref="IVolumeBreaks"/>): the colour of its broken edge and of its pieces'
    /// backs (white porcelain, raw clay, an apple's flesh), how thick its wall is, and what spills out of it.
    /// </summary>
    public readonly struct VolumeBreak
    {
        public VolumeBreak(Rgba core, float thick, Rgba spill = default, int drops = 0, bool wet = true, Rgba pip = default, int bare = 0, int loose = 0, VolumeGrain? grain = null, IReadOnlyList<VolumeThing>? things = null, int seeds = 0)
        {
            Grain = grain;
            Things = things;
            Seeds = seeds;
            Bare = bare;
            Loose = loose;
            Core = core;
            Thick = thick;
            Spill = spill;
            Drops = drops;
            Wet = wet;
            Pip = pip;
        }

        public Rgba Core { get; }

        /// <summary>The wall's thickness (cells); 0: the pieces are thin as paper and never turn over.</summary>
        public float Thick { get; }

        /// <summary>The colour of what spills, and in how many drops (<see cref="Wet"/>: jam, honey, juice) or crumbs (earth).</summary>
        public Rgba Spill { get; }

        public int Drops { get; }

        public bool Wet { get; }

        /// <summary>A dark spot on some pieces' backs (an apple's pips), or none.</summary>
        public Rgba Pip { get; }

        /// <summary>
        /// The designs to cut and to let fall whole in place of its own (0: none): the thing without what stands in it, and what
        /// stood in it alone (a bunch of flowers, a honey dipper), which drops as it is and is never cut.
        /// </summary>
        public int Bare { get; }

        public int Loose { get; }

        /// <summary>How it splits when it is made of boards or staves (null: into shards).</summary>
        public VolumeGrain? Grain { get; }

        /// <summary>What tumbles out of it, each thing whole: a crate's apples, a keg's hoops.</summary>
        public IReadOnlyList<VolumeThing>? Things { get; }

        /// <summary>How many shards it breaks into (0: nine to twelve).</summary>
        public int Seeds { get; }
    }

    /// <summary>
    /// A thing that falls out of a broken one, whole: the look's form of a thing that is no item
    /// (<see cref="VolumeItem.NoKind"/>, its <see cref="VolumeItem.Design"/>), its place and its turn in the broken thing's frame, its size
    /// (<see cref="VolumeRenderer.AddForm"/>), and whether it was round the outside (a hoop: it shows over the pieces from the
    /// first moment; what was inside comes out from behind them).
    /// </summary>
    public readonly struct VolumeThing
    {
        public VolumeThing(int design, float x, float y, float z, PhysicsRotation turn, float size = 1f, bool outside = false)
        {
            Design = design;
            X = x;
            Y = y;
            Z = z;
            Turn = turn;
            Size = size;
            Outside = outside;
        }

        public int Design { get; }

        public float X { get; }

        public float Y { get; }

        public float Z { get; }

        public PhysicsRotation Turn { get; }

        public float Size { get; }

        public bool Outside { get; }
    }

    /// <summary>
    /// How a wooden thing breaks: along its boards and across them with splintered ends (<see cref="VolumeBreak.Grain"/>). Its rows
    /// are its boards' edges in its own frame (cells from its middle, low to high), across the grain.
    /// </summary>
    public sealed class VolumeGrain
    {
        public VolumeGrain(bool upright, float[] rows, float length, float jag, VolumeSheet sheet, VolumeRegion back, Rgba tone, bool round = false, bool around = false, float cap = 0f)
        {
            Upright = upright;
            Rows = rows;
            Length = length;
            Jag = jag;
            Sheet = sheet;
            Back = back;
            Tone = tone;
            Round = round;
            Around = around;
            Cap = cap;
        }

        /// <summary>Whether its boards stand (a keg's staves, a house's front) rather than lie along its width.</summary>
        public bool Upright { get; }

        public float[] Rows { get; }

        /// <summary>About how long a broken bit of board is, and how long its splinters are (cells).</summary>
        public float Length { get; }

        public float Jag { get; }

        /// <summary>The sheet and the board on it (its grain along its width) that a piece shows on its back, and its tone.</summary>
        public VolumeSheet Sheet { get; }

        public VolumeRegion Back { get; }

        public Rgba Tone { get; }

        /// <summary>Whether it is round about its grain: its rows lie across what is seen of it.</summary>
        public bool Round { get; }

        /// <summary>Whether its boards run round it: along its depth where its side is seen.</summary>
        public bool Around { get; }

        /// <summary>Where its top begins, along upright boards (a keg's head, a house's roof), which breaks for itself; 0: nowhere.</summary>
        public float Cap { get; }
    }

    /// <summary>A look that knows what its things are inside (<see cref="VolumeShards"/>).</summary>
    public interface IVolumeBreaks
    {
        VolumeBreak Break(in VolumeItem item);
    }

    /// <summary>
    /// A pictured item's break in Slingshot+ (the skins plan's P4, the owner's pilot on the jars of 2026-12-14; the new look of
    /// 2026-12-15): the item as it was drawn at the break is cut into pieces on the page, each piece carrying its part of every
    /// mesh the item was drawn with (its light, its label and lid pictures with their light, its decorations), so the shards
    /// show the label and the lid they were cut from; the glass itself turns to shards of its own colour with a touch of
    /// iridescence (<see cref="VolumeFamily.Shard"/>, <see cref="SlingshotPhysicsMatcaps.Shard(Rgba)"/>), each piece with a thin
    /// white edge where the light catches it and a pixel-wide border in the glass's own hue (never a dark outline). No snapshot and no
    /// drawing off the page: a piece is drawn with the same indexed triangles of the same pictures (<see cref="VolumeOp.Mesh"/>),
    /// so it works the same on every painter.
    /// <list type="bullet">
    /// <item><description>The cut (<see cref="Cut"/>): the item's silhouette on the page (the hull of all a form draws, or of its solids' edges)
    /// into nine to twelve convex cells round seeds scattered over it (a Voronoi cut), every mesh triangle clipped to each cell,
    /// then each piece's outline drawn in to what of the item is in it (<see cref="Trim"/>). Seeded by the item's id: the same
    /// break always cuts the same way.</description></item>
    /// <item><description>The flight (<see cref="At"/>): as the debris' shards (<see cref="SlingshotPhysicsDebris"/>), each piece
    /// pops a little out from the item's middle and up, keeps <see cref="SlingshotPhysicsDebris.Inherit"/> of the item's
    /// velocity, falls, spins about its middle and fades out within 0.42–0.68 s; a white glint runs along its lit edges as it
    /// turns. A piece of a thing with a wall (<see cref="IVolumeBreaks"/>) turns over as it falls, foreshortened: its broken edge
    /// shows as it tips, its raw inside once it is over; what was in it falls in drops or crumbs beside it.</description></item>
    /// </list>
    /// Keep one for each break being shown: it reuses its buffers. Engine-free.
    /// </summary>
    public sealed partial class VolumeShards
    {
        /// <summary>The pieces' fall (cells a second squared) and the air's drag on them (a second), as the debris'.</summary>
        private const float Gravity = SlingshotPhysicsDebris.Gravity, Drag = 0.8f;

        /// <summary>The white glint along a piece's lit edges (cells: about a pixel and a half on a phone).</summary>
        public const float GlintWidth = 0.012f;

        /// <summary>A piece's anti-aliased border in the glass's own hue (cells, about a pixel on a phone).</summary>
        public const float BorderWidth = 0.008f;

        private const int MaxCell = 64;

        private readonly IVolumeLook _look;
        private readonly VolumeRenderer _renderer;
        private readonly VolumeDrawList _list = new VolumeDrawList();
        private Piece[] _pieces = new Piece[12];
        private Source[] _sources = new Source[16];
        private int _sourceCount;

        // The pieces' cells (convex polygons on the page, u, v pairs) and the clipped triangles (u, v, s, t, alpha, red, green, blue, piece a vertex).
        private const int Stride = 9;
        private float[] _cells = new float[2 * MaxCell * 12];
        private float[] _tris = new float[Stride * 3 * 1024];
        private int _triVerts;

        // Scratch: the hull, the seeds, the clips.
        private float[] _hull = new float[2 * 256];
        private float[] _seeds = new float[2 * 24];
        private const int Carried = Stride - 1;
        private readonly float[] _clipA = new float[Carried * MaxCell], _clipB = new float[Carried * MaxCell];
        private readonly float[] _cellA = new float[2 * MaxCell], _cellB = new float[2 * MaxCell];
        private int[] _hullOrder = new int[256];
        private double[] _hullKeys = new double[256];
        private int _seed;
        private PhysicsItemKind _kind;
        private Rgba _tint = C.MinigameShardLilac;
        private VolumeBreak _break;
        private VolumeItem _shown;
        private float _cu, _cv;

        public VolumeShards(IVolumeLook look)
        {
            _look = look;
            _renderer = new VolumeRenderer(look) { Caches = false, Sun = false };
        }

        /// <summary>How many pieces the last cut made.</summary>
        public int Count { get; private set; }

        /// <summary>The longest a piece shows.</summary>
        public const float Seconds = 0.82f;

        /// <summary>The longest one that lies on the ground shows: its fall, a hop and about a second.</summary>
        public const float LyingSeconds = 1.9f;

        /// <summary>How long a fallen piece lies whole (and up to a half longer), and how thin it shows lying: the ground is seen from low down.</summary>
        private const float Lies = 0.62f, LyingFlat = 0.34f;

        /// <summary>How long what was in a thing shows from behind its pieces before it is out among them.</summary>
        private const float Inside = 0.09f;

        private struct Piece
        {
            /// <summary>Its outline (counter-clockwise), the same with the hole in it cut in from its edge (a cup's handle; one polygon to fill), and that in triangles.</summary>
            public int CellFirst, CellCount, FillFirst, FillCount, EarFirst, EarCount;
            public float Cu, Cv;

            /// <summary>The cell's bounds on the page (a triangle clear of them is not cut to it).</summary>
            public float U0, V0, U1, V1;

            /// <summary>The seed its cell lies round.</summary>
            public float SeedU, SeedV;

            /// <summary>What was in the thing, whole (<see cref="VolumeBreak.Loose"/>, <see cref="VolumeBreak.Things"/>), and whether it was round its outside.</summary>
            public bool Loose, Outside;
        }

        /// <summary>One mesh of the item as drawn, its triangles cut into the pieces: its picture, its role, its alpha.</summary>
        private struct Source
        {
            public int Texture, Part, Face, First, Count;
            public VolumeRole Role;
            public byte Alpha;

            /// <summary>Whether it is a form's (its vertices carry their light), and the loose thing it is all of (−1: the pieces').</summary>
            public bool Tinted;
            public int Loose;
        }

        /// <summary>A convex part of a piece, which the thing's triangles are cut to: a shard is one, a bit of board one for each of its splinters.</summary>
        private struct Cell
        {
            public int First, Count, Piece;
            public float U0, V0, U1, V1;
        }

        private Cell[] _parts = new Cell[64];
        private int _partCount;

        /// <summary>
        /// Cuts <paramref name="item"/> as it stood at the break (its design, its turn; no flash) into pieces of its drawn meshes,
        /// seeded by <paramref name="seed"/> (the item's id).
        /// </summary>
        public void Cut(in VolumeItem item, int seed)
        {
            Count = 0;
            _sourceCount = 0;
            _triVerts = 0;
            _partCount = 0;
            _earCount = 0;
            _seed = seed;
            _kind = item.Kind;
            (_cu, _cv, _) = PhysicsView.Project(item.X, item.Y, item.Z);
            _renderer.Begin();
            VolumeItem shown = item.With(item.Damage, item.Struck, 0f, 1f);
            _break = _look is IVolumeBreaks breaks ? breaks.Break(shown) : default;
            shown = _break.Bare > 0 ? shown.Wearing(_break.Bare) : shown;
            _shown = shown;
            _tint = _break.Thick > 0f ? _break.Core : _look.Skin(shown, 0).Side;
            _renderer.Add(shown);
            VolumeDrawList drawn = _renderer.Build();
            if (!Hull(drawn))
            {
                return;
            }

            _grained = _break.Grain is { } grain && Boards(shown, grain);
            if (!_grained)
            {
                Cells();
            }

            for (int c = 0; c < drawn.Count; c++)
            {
                VolumeCommand command = drawn[c];
                // The pieces are the surface's: no edge strip round the whole jar, no shadow.
                if (command.Op != VolumeOp.Mesh || command.Item < 0 || command.Role == VolumeRole.Contact || command.Role == VolumeRole.Shadow || command.Role == VolumeRole.Edge)
                {
                    continue;
                }

                VolumeSkin skin = _look.Skin(shown, command.Part);
                // The glass's own light (not a picture on it) becomes the shards' pastel glass.
                bool glass = command.Role == VolumeRole.Face && (skin.Family == VolumeFamily.Glass || skin.Family == VolumeFamily.ClearGlass)
                    && SlingshotPhysicsMatcaps.Get(command.Texture).Picture < 0;
                AddSource(drawn, command, glass);
            }

            if (_break.Thick > 0f)
            {
                Trim();
            }

            Fills();
            if (_break.Loose > 0)
            {
                _renderer.Begin();
                _renderer.Add(shown.Wearing(_break.Loose));
                Whole(_renderer.Build(), false);
            }

            for (int i = 0; _break.Things != null && i < _break.Things.Count; i++)
            {
                VolumeThing thing = _break.Things[i];
                (float x, float y, float z) = shown.Rotation.Rotate(thing.X, thing.Y, thing.Z);
                _renderer.Begin();
                var whole = new VolumeItem(VolumeItem.NoKind, shown.X + x, shown.Y + y, shown.Z + z, shown.Rotation.After(thing.Turn), design: thing.Design);
                if (_renderer.AddForm(whole, new PhysicsPart(PhysicsPartShape.Sphere, 0f, 0f, 0f, thing.Size, thing.Size, thing.Size), thing.Size, 0, VolumeShadow.None))
                {
                    Whole(_renderer.Build(), thing.Outside);
                }
            }
        }

        /// <summary>What was in the thing as one more piece, uncut and without an outline: it falls and turns on the page, never over.</summary>
        private void Whole(VolumeDrawList drawn, bool outside)
        {
            int index = Count, first = _triVerts;
            NewPiece();
            for (int c = 0; c < drawn.Count; c++)
            {
                VolumeCommand command = drawn[c];
                if (command.Op != VolumeOp.Mesh || !command.Tinted)
                {
                    continue;
                }

                ref Source source = ref NewSource();
                source.Loose = index;
                source.Texture = command.Texture;
                source.Part = command.Part;
                source.Face = command.Face;
                source.Role = command.Role;
                source.Alpha = command.Color.A;
                source.Tinted = true;
                source.First = _triVerts;
                for (int i = command.IndexFirst; i < command.IndexFirst + command.IndexCount; i++)
                {
                    int vertex = command.First + drawn.Indices[i];
                    uint tint = drawn.Tints[vertex];
                    _clipA[0] = drawn.Points[vertex * 2];
                    _clipA[1] = drawn.Points[(vertex * 2) + 1];
                    _clipA[2] = drawn.Texels[vertex * 2];
                    _clipA[3] = drawn.Texels[(vertex * 2) + 1];
                    _clipA[4] = tint >> 24;
                    _clipA[5] = (tint >> 16) & 0xFF;
                    _clipA[6] = (tint >> 8) & 0xFF;
                    _clipA[7] = tint & 0xFF;
                    TriVertex(_clipA, 0, index);
                }

                source.Count = _triVerts - source.First;
            }

            float cu = 0f, cv = 0f;
            for (int v = first; v < _triVerts; v++)
            {
                cu += _tris[v * Stride];
                cv += _tris[(v * Stride) + 1];
            }

            ref Piece piece = ref _pieces[index];
            piece.Loose = true;
            piece.Outside = outside;
            piece.Cu = cu / Math.Max(1, _triVerts - first);
            piece.Cv = cv / Math.Max(1, _triVerts - first);
        }

        private ref Source NewSource()
        {
            if (_sourceCount == _sources.Length)
            {
                Array.Resize(ref _sources, _sources.Length * 2);
            }

            return ref _sources[_sourceCount++];
        }

        /// <summary>The finest a piece's outline is found (squares along the thing's longer side).</summary>
        private const int Fine = 128;

        private byte[] _mask = Array.Empty<byte>(), _walked = Array.Empty<byte>();
        private float[] _trace = new float[2 * 512], _kept = new float[2 * 128];
        private int[] _spans = new int[2 * 64];
        private bool[] _stays = new bool[512];

        /// <summary>
        /// Draws each piece's outline in from its cell to what of the item is in it: a cell takes in the air beside a bottle's neck,
        /// under a pot's collar, in a cup's handle, and a broken edge must never be drawn there. The pieces' triangles are laid on a
        /// fine grid, the edge of each piece's largest patch followed round (counter-clockwise, V up) and straightened, what lies
        /// along its cell's cuts put back on them.
        /// </summary>
        private void Trim()
        {
            float minU = float.MaxValue, maxU = float.MinValue, minV = float.MaxValue, maxV = float.MinValue;
            for (int v = 0; v < _triVerts; v++)
            {
                float u = _tris[v * Stride], w = _tris[(v * Stride) + 1];
                minU = Math.Min(minU, u);
                maxU = Math.Max(maxU, u);
                minV = Math.Min(minV, w);
                maxV = Math.Max(maxV, w);
            }

            int end = 0;
            for (int p = 0; p < Count; p++)
            {
                end = Math.Max(end, _pieces[p].CellFirst + _pieces[p].CellCount);
            }

            // A long board as finely as a crate.
            float size = Math.Max(maxU - minU, maxV - minV), square = size / Math.Max(Fine, Math.Min(3 * Fine, size * 110f));
            if (_triVerts < 3 || !(square > 0f) || Count > 254)
            {
                return;
            }

            // A clear square all round, so the walk never leaves the grid.
            int wide = (int)((maxU - minU) / square) + 3, tall = (int)((maxV - minV) / square) + 3;
            (minU, minV) = (minU - square, minV - square);
            if (_mask.Length < wide * tall)
            {
                _mask = new byte[wide * tall];
                _walked = new byte[wide * tall];
            }

            Array.Clear(_mask, 0, wide * tall);
            Array.Clear(_walked, 0, wide * tall);
            for (int v = 0; v + 2 < _triVerts; v += 3)
            {
                // What is there to see, but not the soft border round it (it fades across itself).
                float a = _tris[(v * Stride) + 4], b = _tris[((v + 1) * Stride) + 4], c = _tris[((v + 2) * Stride) + 4], most = Math.Max(a, Math.Max(b, c));
                if (most >= 60f && most - Math.Min(a, Math.Min(b, c)) < 120f)
                {
                    Lay(v, minU, minV, square, wide, tall);
                }
            }

            for (int p = 0; p < Count; p++)
            {
                ref Piece piece = ref _pieces[p];
                int cell = piece.CellFirst, corners = _grained ? 0 : piece.CellCount, best = 0;
                float most = 0f, hollow = -60f;
                _holeCount = 0;
                piece.CellFirst = end;
                int x0 = Math.Max(1, (int)((piece.U0 - minU) / square) - 1), x1 = Math.Min(wide - 2, (int)((piece.U1 - minU) / square) + 1);
                int y0 = Math.Max(1, (int)((piece.V0 - minV) / square) - 1), y1 = Math.Min(tall - 2, (int)((piece.V1 - minV) / square) + 1);
                byte own = (byte)(p + 1);
                for (int y = y0; y <= y1; y++)
                {
                    for (int x = x0; x <= x1; x++)
                    {
                        // A square of the patch with nothing of it below, its foot not walked yet, starts a walk: every edge of every patch once, the holes' too.
                        if (_mask[(y * wide) + x] != own || _mask[((y - 1) * wide) + x] == own || _walked[(y * wide) + x] == own)
                        {
                            continue;
                        }

                        int n = Walk(x, y, own, wide);
                        float area = 0f;
                        for (int i = 0; i < n; i++)
                        {
                            int j = (i + 1) % n;
                            area += (_trace[i * 2] * _trace[(j * 2) + 1]) - (_trace[j * 2] * _trace[(i * 2) + 1]);
                        }

                        if (area > most)
                        {
                            most = area;
                            best = Straighten(n);
                        }
                        else if (area < hollow)
                        {
                            // The largest hole in it (walked the other way round).
                            hollow = area;
                            Hollow(n);
                        }
                    }
                }

                piece.CellCount = piece.FillCount = 0;
                if (best < 3 || most * square * square < 0.0004f)
                {
                    continue;
                }

                if ((end + best) * 2 > _cells.Length)
                {
                    Array.Resize(ref _cells, Math.Max((end + best) * 2, _cells.Length * 2));
                }

                float cu = 0f, cv = 0f, whole = 0f;
                for (int i = 0; i < best; i++)
                {
                    float u = minU + (_kept[i * 2] * square), v = minV + (_kept[(i * 2) + 1] * square);
                    for (int e = 0; e < corners; e++)
                    {
                        int a = (cell + e) * 2, b = (cell + ((e + 1) % corners)) * 2;
                        float eu = _cells[b] - _cells[a], ev = _cells[b + 1] - _cells[a + 1], l = (float)Math.Sqrt((eu * eu) + (ev * ev));
                        float away = l > 1e-5f ? (((v - _cells[a + 1]) * eu) - ((u - _cells[a]) * ev)) / l : float.MaxValue;
                        if (Math.Abs(away) < 1.5f * square && Parts(piece, a, eu, ev, l))
                        {
                            u += ev / l * away;
                            v -= eu / l * away;
                        }
                    }

                    _cells[(end + i) * 2] = u;
                    _cells[((end + i) * 2) + 1] = v;
                }

                for (int i = 0; i < best; i++)
                {
                    int a = (end + i) * 2, b = (end + ((i + 1) % best)) * 2;
                    float cross = (_cells[a] * _cells[b + 1]) - (_cells[b] * _cells[a + 1]);
                    whole += cross;
                    cu += (_cells[a] + _cells[b]) * cross;
                    cv += (_cells[a + 1] + _cells[b + 1]) * cross;
                }

                if (whole > 1e-6f)
                {
                    piece.CellCount = piece.FillCount = best;
                    piece.FillFirst = piece.CellFirst;
                    piece.Cu = cu / (3f * whole);
                    piece.Cv = cv / (3f * whole);
                    end += best;
                    if (_holeCount >= 3)
                    {
                        end += Holed(ref piece, end, minU, minV, square);
                    }
                }
            }
        }

        /// <summary>Marks the grid's squares whose middles are in a triangle as its piece's.</summary>
        private void Lay(int v, float minU, float minV, float square, int wide, int tall)
        {
            int a = v * Stride, b = a + Stride, c = b + Stride;
            float ax = (_tris[a] - minU) / square, ay = (_tris[a + 1] - minV) / square, bx = (_tris[b] - minU) / square, by = (_tris[b + 1] - minV) / square, cx = (_tris[c] - minU) / square, cy = (_tris[c + 1] - minV) / square;
            float twice = ((bx - ax) * (cy - ay)) - ((by - ay) * (cx - ax));
            if (Math.Abs(twice) < 1e-6f)
            {
                return;
            }

            float way = twice > 0f ? 1f : -1f;
            byte own = (byte)(_tris[a + Carried] + 1f);
            int x0 = Math.Max(1, (int)(Math.Min(ax, Math.Min(bx, cx)) - 0.5f)), x1 = Math.Min(wide - 2, (int)(Math.Max(ax, Math.Max(bx, cx)) + 0.5f));
            int y0 = Math.Max(1, (int)(Math.Min(ay, Math.Min(by, cy)) - 0.5f)), y1 = Math.Min(tall - 2, (int)(Math.Max(ay, Math.Max(by, cy)) + 0.5f));
            const float Least = -1e-3f;

            // How far inside its three edges a square's middle is, step by step along a row.
            float ex = -way * (by - ay), ey = way * (bx - ax), fx = -way * (cy - by), fy = way * (cx - bx), gx = -way * (ay - cy), gy = way * (ax - cx);
            for (int y = y0; y <= y1; y++)
            {
                float py = y + 0.5f, px = x0 + 0.5f;
                float e = (ey * (py - ay)) + (ex * (px - ax)), f = (fy * (py - by)) + (fx * (px - bx)), g = (gy * (py - cy)) + (gx * (px - cx));
                int row = y * wide;
                for (int x = x0; x <= x1; x++, e += ex, f += fx, g += gx)
                {
                    if (e >= Least && f >= Least && g >= Least)
                    {
                        _mask[row + x] = own;
                    }
                }
            }
        }

        /// <summary>Walks round a patch from the foot of its square (x, y), the patch at the left hand; the corners' count, in <see cref="_trace"/>.</summary>
        private int Walk(int x, int y, byte own, int wide)
        {
            int startX = x, startY = y, way = 0, n = 0, limit = 4 * Fine * Fine;
            bool Own(int px, int py) => _mask[(py * wide) + px] == own;
            do
            {
                // One step along, then where the patch goes on: past its corner to the left, straight, or round to the right.
                int from = way;
                if (way == 0)
                {
                    _walked[(y * wide) + x] = own;
                }

                (x, y) = way == 0 ? (x + 1, y) : way == 1 ? (x, y + 1) : way == 2 ? (x - 1, y) : (x, y - 1);
                bool left = way == 0 ? Own(x, y) : way == 1 ? Own(x - 1, y) : way == 2 ? Own(x - 1, y - 1) : Own(x, y - 1);
                bool right = way == 0 ? Own(x, y - 1) : way == 1 ? Own(x, y) : way == 2 ? Own(x - 1, y) : Own(x - 1, y - 1);
                way = !left ? (way + 1) & 3 : right ? (way + 3) & 3 : way;
                if (way != from || (x == startX && y == startY))
                {
                    if ((n + 1) * 2 > _trace.Length)
                    {
                        Array.Resize(ref _trace, _trace.Length * 2);
                    }

                    _trace[n * 2] = x;
                    _trace[(n * 2) + 1] = y;
                    n++;
                }
            }
            while ((x != startX || y != startY || way != 0) && --limit > 0);
            return n;
        }

        /// <summary>The walk's corners without its steps: only those farther than a step from the line between the ones kept (<see cref="_kept"/>).</summary>
        private int Straighten(int n)
        {
            if (_stays.Length < n + 1)
            {
                _stays = new bool[Math.Max(n + 1, _stays.Length * 2)];
            }

            Array.Clear(_stays, 0, n + 1);
            int far = 0;
            float most = 0f;
            for (int i = 1; i < n; i++)
            {
                float du = _trace[i * 2] - _trace[0], dv = _trace[(i * 2) + 1] - _trace[1], d = (du * du) + (dv * dv);
                (far, most) = d > most ? (i, d) : (far, most);
            }

            _stays[0] = true;
            _stays[far] = true;
            int spans = 0;
            Span(0, far);
            Span(far, n);
            while (spans > 0)
            {
                spans--;
                int a = _spans[spans * 2], b = _spans[(spans * 2) + 1], end = b % n, at = -1;
                float du = _trace[end * 2] - _trace[a * 2], dv = _trace[(end * 2) + 1] - _trace[(a * 2) + 1], l = Math.Max(1e-6f, (float)Math.Sqrt((du * du) + (dv * dv))), past = 1.05f;
                for (int i = a + 1; i < b; i++)
                {
                    float d = Math.Abs(((_trace[i * 2] - _trace[a * 2]) * dv) - ((_trace[(i * 2) + 1] - _trace[(a * 2) + 1]) * du)) / l;
                    (at, past) = d > past ? (i, d) : (at, past);
                }

                if (at >= 0)
                {
                    _stays[at] = true;
                    Span(a, at);
                    Span(at, b);
                }
            }

            int kept = 0;
            for (int i = 0; i < n; i++)
            {
                if (_stays[i])
                {
                    if ((kept + 1) * 2 > _kept.Length)
                    {
                        Array.Resize(ref _kept, _kept.Length * 2);
                    }

                    _kept[kept * 2] = _trace[i * 2];
                    _kept[(kept * 2) + 1] = _trace[(i * 2) + 1];
                    kept++;
                }
            }

            return kept;

            void Span(int a, int b)
            {
                if (b - a > 1)
                {
                    if ((spans + 1) * 2 > _spans.Length)
                    {
                        Array.Resize(ref _spans, _spans.Length * 2);
                    }

                    _spans[spans * 2] = a;
                    _spans[(spans * 2) + 1] = b;
                    spans++;
                }
            }
        }

        /// <summary>
        /// The pieces <paramref name="since"/> seconds after the break, as a draw list in view-plane cells (cleared and refilled:
        /// keep the result only until the next call), the item moving at (<paramref name="vu"/>, <paramref name="vv"/>) view-plane
        /// cells a second as it broke (V up). Empty before the break and once every piece has gone. One mesh for each of the item's
        /// meshes (its pieces' alphas in their vertices) and a glint for each piece. With a <paramref name="floor"/> (how far under the
        /// item's middle, V down) nothing goes out in the air: each piece falls to it, hops once, tips over flat and lies there for a moment
        /// before it fades (up to <see cref="LyingSeconds"/> after the break).
        /// </summary>
        public VolumeDrawList At(float since, float vu = 0f, float vv = 0f, float floor = float.PositiveInfinity)
        {
            _list.Clear();
            bool grounded = !float.IsInfinity(floor);
            if (since < 0f || since > (grounded ? LyingSeconds : Seconds) || float.IsNaN(since) || Count == 0)
            {
                return _list;
            }

            _list.Note(0, (int)_kind, -1);
            float iu = vu * SlingshotPhysicsDebris.Inherit, iv = vv * SlingshotPhysicsDebris.Inherit;
            Span<float> cos = stackalloc float[Count], sin = stackalloc float[Count], ou = stackalloc float[Count], ov = stackalloc float[Count];
            Span<byte> alpha = stackalloc byte[Count];
            Span<float> glint = stackalloc float[Count];
            Span<float> over = stackalloc float[Count], tip = stackalloc float[Count], axisCos = stackalloc float[Count], axisSin = stackalloc float[Count];
            for (int i = 0; i < Count; i++)
            {
                ref Piece piece = ref _pieces[i];
                bool board = _grained && !piece.Loose;
                float life = (piece.Loose ? 0.6f : board ? 0.54f : 0.42f) + (Hash(i, 3) * (piece.Loose ? 0.2f : 0.26f));
                float a = since > life ? 0f : Math.Max(0f, Math.Min(1f, (life - since) / 0.22f));
                alpha[i] = (byte)Math.Round(a * 255f);

                // Out from the item's middle a little, up a little, then falling; spinning about its own middle.
                float du = piece.Cu - _cu, dv = piece.Cv - _cv, dv0 = dv, length = (float)Math.Sqrt((du * du) + (dv * dv));
                if (length < 1e-4f)
                {
                    du = 0f;
                    dv = 1f;
                    length = 1f;
                }

                float burst = (0.25f + (Hash(i, 1) * 0.45f)) * (board ? 0.75f : piece.Loose ? 1.5f : 1f);
                float startU = (du / length * burst) + ((Hash(i, 2) - 0.5f) * 0.3f) + iu;
                float startV = (dv / length * burst * 0.6f) + 0.15f + (Hash(i, 4) * (piece.Loose ? 1.1f : 0.55f)) + iv;
                // Until it lands: where its fall takes it to its own place on the ground, a little nearer or farther than the next piece's.
                float drop = grounded ? Math.Min(-0.02f, (Hash(i, 13) * 0.3f) - 0.16f - floor - dv0) : float.NegativeInfinity, fall = grounded ? Landing(startV, drop, since) : since, lain = since - fall;
                (float wentU, float wentV, float speed) = Fall(startU, startV, fall);
                (ou[i], ov[i]) = (wentU, wentV);
                float spin = (Hash(i, 8) < 0.5f ? -1f : 1f) * (piece.Loose ? 70f + (60f * Hash(i, 9)) : board ? 40f + (Hash(i, 9) * 130f) : 160f + (Hash(i, 9) * 220f)) * (float)Math.PI / 180f;
                float turn = spin * (fall + (0.07f * (1f - (float)Math.Exp(-12f * lain))));
                cos[i] = (float)Math.Cos(turn);
                sin[i] = (float)Math.Sin(turn);

                // A piece with a wall turns over about a line across it.
                float flip = _break.Thick > 0f && !piece.Loose ? (3.2f + (Hash(i, 11) * 4.2f)) * (_break.Thick > 0.1f ? 0.4f : 1f) * fall : 0f, axis = board ? _along + ((Hash(i, 12) - 0.5f) * 0.7f) : Hash(i, 12) * (float)Math.PI * 2f;
                if (lain > 0f)
                {
                    // A small hop, a short slide, and over onto a flat side, seen from low over the ground.
                    float hop = 0.2f * speed;
                    ov[i] = drop + Math.Max(0f, (hop * lain) - (Gravity / 2f * lain * lain));
                    ou[i] += startU * 0.12f * (1f - (float)Math.Exp(-8f * lain));
                    a = Math.Max(0f, Math.Min(1f, (Lies + (0.3f * Hash(i, 14)) - lain) / 0.3f));
                    float down = Math.Min(1f, lain / 0.1f), level = -turn;
                    level += (float)Math.Round((axis - level) / Math.PI) * (float)Math.PI;
                    axis += (level - axis) * down;
                    float lying = _break.Thick > 0.1f ? 0.6f : LyingFlat;
                    flip = piece.Loose ? flip : flip + ((((float)Math.Round(flip / Math.PI) * (float)Math.PI) + (float)Math.Acos(lying) - flip) * down);
                    alpha[i] = (byte)Math.Round(a * 255f);
                }
                else if (grounded)
                {
                    alpha[i] = 255;
                }

                over[i] = (float)Math.Cos(flip);
                tip[i] = (float)Math.Sin(flip);
                axisCos[i] = (float)Math.Cos(axis);
                axisSin[i] = (float)Math.Sin(axis);
                if (lain > 0f && a > 0f && piece.CellCount >= 3)
                {
                    Under(piece, ou[i], ov[i], Math.Min(1f, lain / 0.1f) * a);
                }

                glint[i] = (float)Math.Pow(Math.Abs(Math.Sin((turn * 2f) + (Hash(i, 7) * 3f))), 10.0);
            }

            // What was in it, still behind the pieces.
            Things(since, false, alpha, cos, sin, ou, ov);

            // The broken edges beside the pieces, as deep as their walls as they tip.
            if (_break.Thick > 0f)
            {
                Sides(alpha, cos, sin, ou, ov, over, tip, axisCos, axisSin);
            }

            for (int m = 0; m < _sourceCount; m++)
            {
                ref Source source = ref _sources[m];
                if (source.Loose >= 0)
                {
                    continue;
                }

                int first = _list.PointCount, indexFirst = _list.IndexTotal, count = 0;
                for (int v = source.First; v < source.First + source.Count; v += 3)
                {
                    int p = (int)_tris[(v * Stride) + Carried];
                    if (alpha[p] == 0 || over[p] <= 0f)
                    {
                        continue;
                    }

                    for (int k = 0; k < 3; k++)
                    {
                        int at = (v + k) * Stride;
                        Move(_pieces[p], _tris[at], _tris[at + 1], new Turn(cos[p], sin[p], ou[p], ov[p], over[p], 0f, axisCos[p], axisSin[p]), out float u, out float w);
                        byte shown = (byte)Math.Round(alpha[p] * source.Alpha * _tris[at + 4] / (255f * 255f));
                        int point = _list.Point(u, w, _tris[at + 2], _tris[at + 3], shown);
                        if (source.Tinted)
                        {
                            _list.Tints[point] = ((uint)shown << 24) | ((uint)_tris[at + 5] << 16) | ((uint)_tris[at + 6] << 8) | (uint)_tris[at + 7];
                        }

                        _list.Index(count++);
                    }
                }

                if (count > 0)
                {
                    _list.Add(new VolumeCommand(VolumeOp.Mesh, source.Role, source.Face, 0, 0, source.Part, first, count, 0f, 0f, Rgba.White, source.Texture, indexFirst, count, !source.Tinted, source.Tinted));
                }
            }

            // The pieces that lie over show their raw inside: shaded across as a hollow is, or the board's own grain.
            if (_break.Thick > 0f)
            {
                Backs(alpha, cos, sin, ou, ov, over, axisCos, axisSin);
            }

            // Each piece's border in the glass's own hue, a pixel wide (the painters smooth strokes, never the triangles' edges).
            Rgba border = SlingshotPhysicsMatcaps.Tone(_tint, 0.92f, 0.04f);
            for (int i = 0; i < Count; i++)
            {
                if (alpha[i] > 0 && _pieces[i].CellCount >= 3)
                {
                    ref Piece piece = ref _pieces[i];
                    int first = -1;
                    for (int k = 0; k < piece.CellCount; k++)
                    {
                        int at = (piece.CellFirst + k) * 2;
                        Move(piece, _cells[at], _cells[at + 1], new Turn(cos[i], sin[i], ou[i], ov[i], over[i], 0f, axisCos[i], axisSin[i]), out float u, out float v);
                        int index = _list.Point(u, v);
                        first = first < 0 ? index : first;
                    }

                    _list.Add(new VolumeCommand(VolumeOp.Stroke, VolumeRole.Base, -1, 0, 0, 0, first, piece.CellCount, BorderWidth, 0f, border.WithAlpha(0.7f * alpha[i] / 255f)));
                }
            }

            for (int i = 0; i < Count; i++)
            {
                if (alpha[i] > 0 && over[i] > 0f && _pieces[i].CellCount >= 3 && (_break.Thick <= 0f || Shiny))
                {
                    Glint(i, new Turn(cos[i], sin[i], ou[i], ov[i], over[i], 0f, axisCos[i], axisSin[i]), Rgba.White.WithAlpha((0.45f + (0.5f * glint[i])) * alpha[i] / 255f));
                }
            }

            Things(since, true, alpha, cos, sin, ou, ov);
            Spill(since, iu, iv, floor);
            return _list;
        }

        /// <summary>How far a piece that left at (<paramref name="u"/>, <paramref name="v"/>) cells a second has gone after so many seconds, and how fast it then falls.</summary>
        private static (float U, float V, float Speed) Fall(float u, float v, float after)
        {
            float left = (float)Math.Exp(-Drag * after), slow = (1f - left) / Drag, terminal = Gravity / Drag;
            return (u * slow, (v * slow) - (terminal * (after - slow)), Math.Max(0f, terminal - ((v + terminal) * left)));
        }

        /// <summary>When a piece thrown up at <paramref name="v"/> comes down to <paramref name="drop"/> (under where it was), or <paramref name="since"/> while it is still in the air.</summary>
        private static float Landing(float v, float drop, float since)
        {
            if (Fall(0f, v, since).V > drop)
            {
                return since;
            }

            float before = 0f, after = since;
            for (int k = 0; k < 14; k++)
            {
                float middle = (before + after) / 2f;
                (before, after) = Fall(0f, v, middle).V > drop ? (middle, after) : (before, middle);
            }

            return after;
        }

        /// <summary>The dark a piece lying on the ground makes under itself: without it, it would seem to float.</summary>
        private void Under(in Piece piece, float ou, float ov, float shown)
        {
            float half = Math.Min(0.26f, (piece.U1 - piece.U0) * 0.55f);
            int first = -1;
            for (int k = 0; k < 8; k++)
            {
                double a = k * Math.PI / 4.0;
                int index = _list.Point(piece.Cu + ou + 0.02f + (half * (float)Math.Cos(a)), piece.Cv + ov - 0.025f + (half * 0.24f * (float)Math.Sin(a)));
                first = first < 0 ? index : first;
            }

            _list.Add(new VolumeCommand(VolumeOp.Fill, VolumeRole.Shadow, -1, 0, 0, 0, first, 8, 0f, 0f, C.InkBrown.WithAlpha(0.24f * shown)));
        }

        /// <summary>Whether its pieces glint along their edges (glass and glaze; never clay or fruit).</summary>
        private bool Shiny => _kind == PhysicsItemKind.Jar || _kind == PhysicsItemKind.Bottle || _kind == PhysicsItemKind.Cup || _kind == PhysicsItemKind.Plate || _kind == PhysicsItemKind.Vase || _kind == PhysicsItemKind.Preserve;

        /// <summary>What was in it: round drops with a light on each, or crumbs, dropping from among the pieces.</summary>
        private void Spill(float since, float iu, float iv, float floor)
        {
            for (int k = 0; k < _break.Drops && Count > 0; k++)
            {
                int s = 100 + k;
                bool grounded = !float.IsInfinity(floor);
                float life = (grounded ? 1f : 0.4f) + (Hash(s, 3) * 0.26f), a = since > life ? 0f : Math.Min(1f, (life - since) / 0.18f);
                ref Piece from = ref _pieces[k % Count];
                if (a <= 0f || from.CellCount == 0)
                {
                    continue;
                }

                float slow = (1f - (float)Math.Exp(-Drag * since)) / Drag, terminal = Gravity / Drag, angle = Hash(s, 5) * (float)Math.PI * 2f, speed = 0.25f + (0.5f * Hash(s, 1));
                float su = ((float)Math.Cos(angle) * speed) + iu, sv = ((float)Math.Sin(angle) * speed * 0.6f) + 0.2f + (Hash(s, 4) * 0.4f) + iv;
                float u = from.Cu + (su * slow), v = Math.Max(from.Cv + (sv * slow) - ((terminal * since) - (terminal * slow)), grounded ? _cv - floor - 0.2f + (0.34f * Hash(s, 13)) : float.NegativeInfinity);
                float size = (_break.Wet ? 0.018f + (0.03f * Hash(s, 6)) : 0.014f + (0.026f * Hash(s, 6))) * Math.Min(1f, since / 0.05f);
                if (size < 0.002f)
                {
                    continue;
                }

                Rgba color = SlingshotPhysicsMatcaps.Tone(_break.Spill, 0.86f + (0.28f * Hash(s, 7)));
                if (_break.Wet)
                {
                    // A drop, a longer one where it falls faster, and the light in it.
                    float fall = Math.Min(1.6f, 1f + (0.9f * since));
                    _list.Add(new VolumeCommand(VolumeOp.Disc, VolumeRole.Decal, -1, 0, 0, 0, _list.Point(u, v + (size * (fall - 1f))), 1, 0f, size * 0.7f, color.WithAlpha(a)));
                    _list.Add(new VolumeCommand(VolumeOp.Disc, VolumeRole.Decal, -1, 0, 0, 0, _list.Point(u, v), 1, 0f, size, color.WithAlpha(a)));
                    _list.Add(new VolumeCommand(VolumeOp.Disc, VolumeRole.Gloss, -1, 0, 0, 0, _list.Point(u - (size * 0.32f), v + (size * 0.34f)), 1, 0f, size * 0.3f, Rgba.White.WithAlpha(0.7f * a)));
                    continue;
                }

                int first = -1;
                float turn = angle + (since * 9f * (Hash(s, 8) - 0.5f));
                for (int e = 0; e < 6; e++)
                {
                    float w = turn + (e * (float)Math.PI / 3f), r = size * (0.7f + (0.5f * Hash(s, 20 + e)));
                    int index = _list.Point(u + (r * (float)Math.Cos(w)), v + (r * (float)Math.Sin(w)));
                    first = first < 0 ? index : first;
                }

                _list.Add(new VolumeCommand(VolumeOp.Fill, VolumeRole.Decal, -1, 0, 0, 0, first, 6, 0f, 0f, color.WithAlpha(a)));
            }
        }

        /// <summary>Where a piece is: its turn on the page, its way, and how far over it lies (its height across its axis foreshortened, <see cref="Off"/> of its wall off it).</summary>
        private readonly struct Turn
        {
            public Turn(float cos, float sin, float ou, float ov, float over, float off, float axisCos, float axisSin)
            {
                Cos = cos;
                Sin = sin;
                Ou = ou;
                Ov = ov;
                Over = over;
                Off = off;
                AxisCos = axisCos;
                AxisSin = axisSin;
            }

            public readonly float Cos, Sin, Ou, Ov, Over, Off, AxisCos, AxisSin;
        }

        private static void Move(in Piece piece, float u, float v, in Turn turn, out float mu, out float mv)
        {
            float du = u - piece.Cu, dv = v - piece.Cv;
            float along = (du * turn.AxisCos) + (dv * turn.AxisSin), across = (((dv * turn.AxisCos) - (du * turn.AxisSin)) * turn.Over) + turn.Off;
            du = (along * turn.AxisCos) - (across * turn.AxisSin);
            dv = (along * turn.AxisSin) + (across * turn.AxisCos);
            mu = piece.Cu + (du * turn.Cos) - (dv * turn.Sin) + turn.Ou;
            mv = piece.Cv + (du * turn.Sin) + (dv * turn.Cos) + turn.Ov;
        }

        /// <summary>A white line along a piece's edges that face the light: their longest run.</summary>
        private void Glint(int i, in Turn turn, Rgba color)
        {
            float cos = turn.Cos, sin = turn.Sin, longest = 0f;
            ref Piece piece = ref _pieces[i];
            int n = piece.CellCount, start = -1, run = 0;
            for (int e = 0; e < n; e++)
            {
                if (!Lit(piece, e, cos, sin) || Lit(piece, (e + n - 1) % n, cos, sin))
                {
                    continue;
                }

                float length = 0f;
                int count = 0;
                while (count < n && Lit(piece, (e + count) % n, cos, sin))
                {
                    int a = (piece.CellFirst + ((e + count) % n)) * 2, b = (piece.CellFirst + ((e + count + 1) % n)) * 2;
                    length += Math.Abs(_cells[b] - _cells[a]) + Math.Abs(_cells[b + 1] - _cells[a + 1]);
                    count++;
                }

                (start, run, longest) = length > longest ? (e, count, length) : (start, run, longest);
            }

            if (start < 0)
            {
                return;
            }

            int first = -1;
            for (int k = 0; k <= run; k++)
            {
                int at = (piece.CellFirst + ((start + k) % n)) * 2;
                Move(piece, _cells[at], _cells[at + 1], turn, out float u, out float v);
                int index = _list.Point(u, v);
                first = first < 0 ? index : first;
            }

            _list.Add(new VolumeCommand(VolumeOp.Line, VolumeRole.Gloss, -1, 0, 0, 0, first, run + 1, GlintWidth, 0f, color));
        }

        /// <summary>Whether a piece's edge e, turned, faces the light (its cell runs counter-clockwise, V up).</summary>
        private bool Lit(in Piece piece, int e, float cos, float sin)
        {
            int n = piece.CellCount;
            int a = (piece.CellFirst + e) * 2, b = (piece.CellFirst + ((e + 1) % n)) * 2;
            float du = _cells[b] - _cells[a], dv = _cells[b + 1] - _cells[a + 1];
            float ru = (du * cos) - (dv * sin), rv = (du * sin) + (dv * cos), l = (float)Math.Sqrt((ru * ru) + (rv * rv));
            return l > 1e-5f && (((rv / l) * SlingshotPhysicsMatcaps.L2X) - ((ru / l) * SlingshotPhysicsMatcaps.L2Y)) > 0.3f;
        }

        // ---- The cut ----

        /// <summary>
        /// The item's silhouette on the page (counter-clockwise, V up): the convex hull of what a form draws, every point of it (its
        /// colliders' ends would leave out a jar's shoulder and a vase's belly), or of its solids' edges.
        /// </summary>
        private bool Hull(VolumeDrawList drawn)
        {
            int m = 0;
            for (int c = 0; c < drawn.Count; c++)
            {
                VolumeCommand command = drawn[c];
                if (command.Op == VolumeOp.Mesh && command.Item >= 0 && command.Tinted)
                {
                    for (int i = command.First; i < command.First + command.Count; i++)
                    {
                        AddHullPoint(ref m, drawn.Points[i * 2], drawn.Points[(i * 2) + 1]);
                    }
                }
            }

            bool form = m >= 3;
            for (int c = 0; c < drawn.Count && !form; c++)
            {
                VolumeCommand command = drawn[c];
                if (command.Role != VolumeRole.Outline)
                {
                    continue;
                }

                if (command.Op == VolumeOp.Ring)
                {
                    float u = drawn.Points[command.First * 2], v = drawn.Points[(command.First * 2) + 1];
                    for (int k = 0; k < 24; k++)
                    {
                        double a = k * Math.PI / 12.0;
                        AddHullPoint(ref m, u + (command.Radius * (float)Math.Cos(a)), v + (command.Radius * (float)Math.Sin(a)));
                    }

                    continue;
                }

                for (int i = command.First; i < command.First + command.Count; i++)
                {
                    AddHullPoint(ref m, drawn.Points[i * 2], drawn.Points[(i * 2) + 1]);
                }
            }

            if (m < 3)
            {
                return false;
            }

            for (int i = 0; i < m; i++)
            {
                _hullOrder[i] = i;
                _hullKeys[i] = (_hull[i * 2] * 1e6) + _hull[(i * 2) + 1];
            }

            Array.Sort(_hullKeys, _hullOrder, 0, m);
            if (_chain.Length < (2 * m) + 2)
            {
                _chain = new int[(4 * m) + 2];
            }

            int[] chain = _chain;
            int k2 = 0;
            for (int i = 0; i < m; i++)
            {
                while (k2 >= 2 && Cross(chain[k2 - 2], chain[k2 - 1], _hullOrder[i]) <= 0f)
                {
                    k2--;
                }

                chain[k2++] = _hullOrder[i];
            }

            for (int i = m - 2, lower = k2 + 1; i >= 0; i--)
            {
                while (k2 >= lower && Cross(chain[k2 - 2], chain[k2 - 1], _hullOrder[i]) <= 0f)
                {
                    k2--;
                }

                chain[k2++] = _hullOrder[i];
            }

            int count = Math.Min(MaxCell - 8, k2 - 1);
            Span<float> hull = stackalloc float[count * 2];
            for (int i = 0; i < count; i++)
            {
                // Evenly through the chain when it is longer than a cell may be.
                int at = chain[(int)((long)i * (k2 - 1) / count)];
                hull[i * 2] = _hull[at * 2];
                hull[(i * 2) + 1] = _hull[(at * 2) + 1];
            }

            // A hair past a form's own points, so none of it is cut off between the hull's corners.
            float middleU = 0f, middleV = 0f;
            for (int i = 0; i < count; i++)
            {
                middleU += hull[i * 2] / count;
                middleV += hull[(i * 2) + 1] / count;
            }

            for (int i = 0; i < count; i++)
            {
                float wide = form ? 1.02f : 1f;
                _cellA[i * 2] = middleU + ((hull[i * 2] - middleU) * wide);
                _cellA[(i * 2) + 1] = middleV + ((hull[(i * 2) + 1] - middleV) * wide);
            }

            _hullCount = count;
            return count >= 3;
        }

        private int _hullCount;
        private int[] _chain = new int[512];
        private int _seedCount;

        /// <summary>Whether a line of a piece's cell parts it from another piece (another seed is its own's mirror in it), not from the air round the thing.</summary>
        private bool Parts(in Piece piece, int a, float eu, float ev, float length)
        {
            float away = (((piece.SeedV - _cells[a + 1]) * eu) - ((piece.SeedU - _cells[a]) * ev)) / length;
            float mu = piece.SeedU + (2f * away * ev / length), mv = piece.SeedV - (2f * away * eu / length);
            for (int i = 0; i < _seedCount; i++)
            {
                if (Math.Abs(_seeds[i * 2] - mu) + Math.Abs(_seeds[(i * 2) + 1] - mv) < 2e-3f)
                {
                    return true;
                }
            }

            return false;
        }

        private void AddHullPoint(ref int m, float u, float v)
        {
            if ((m + 1) * 2 > _hull.Length)
            {
                Array.Resize(ref _hull, _hull.Length * 2);
                Array.Resize(ref _hullOrder, _hull.Length / 2);
                Array.Resize(ref _hullKeys, _hull.Length / 2);
            }

            _hull[m * 2] = u;
            _hull[(m * 2) + 1] = v;
            m++;
        }

        private float Cross(int o, int a, int b) =>
            ((_hull[a * 2] - _hull[o * 2]) * (_hull[(b * 2) + 1] - _hull[(o * 2) + 1])) - ((_hull[(a * 2) + 1] - _hull[(o * 2) + 1]) * (_hull[b * 2] - _hull[o * 2]));

        /// <summary>The pieces' cells: seeds scattered over the hull, each seed's cell the hull clipped to the half-planes nearer to it than to every other seed.</summary>
        private void Cells()
        {
            float minU = float.MaxValue, maxU = float.MinValue, minV = float.MaxValue, maxV = float.MinValue;
            for (int i = 0; i < _hullCount; i++)
            {
                minU = Math.Min(minU, _cellA[i * 2]);
                maxU = Math.Max(maxU, _cellA[i * 2]);
                minV = Math.Min(minV, _cellA[(i * 2) + 1]);
                maxV = Math.Max(maxV, _cellA[(i * 2) + 1]);
            }

            int seeds = _break.Seeds > 0 ? Math.Min(_break.Seeds, _seeds.Length / 2) : 9 + (int)(Hash(900, 1) * 4f);
            int placed = 0;
            for (int attempt = 0; attempt < 200 && placed < seeds; attempt++)
            {
                float u = minU + ((maxU - minU) * (0.08f + (0.84f * Hash(1000 + attempt, 2))));
                float v = minV + ((maxV - minV) * (0.08f + (0.84f * Hash(1000 + attempt, 3))));
                if (InsideHull(u, v))
                {
                    _seeds[placed * 2] = u;
                    _seeds[(placed * 2) + 1] = v;
                    placed++;
                }
            }

            Span<float> hull = stackalloc float[_hullCount * 2];
            for (int i = 0; i < _hullCount * 2; i++)
            {
                hull[i] = _cellA[i];
            }

            int cellAt = 0;
            _seedCount = placed;
            for (int s = 0; s < placed; s++)
            {
                int n = _hullCount;
                for (int i = 0; i < n * 2; i++)
                {
                    _cellA[i] = hull[i];
                }

                float[] from = _cellA, to = _cellB;
                float su = _seeds[s * 2], sv = _seeds[(s * 2) + 1];
                for (int o = 0; o < placed && n >= 3; o++)
                {
                    if (o == s)
                    {
                        continue;
                    }

                    // Nearer to s than to o: (o − s)·p ≤ (|o|² − |s|²)/2.
                    float ouu = _seeds[o * 2], ovv = _seeds[(o * 2) + 1];
                    float a = -(ouu - su), b = -(ovv - sv), c = (((ouu * ouu) + (ovv * ovv)) - ((su * su) + (sv * sv))) / 2f;
                    n = ClipCell(from, n, to, a, b, c);
                    (from, to) = (to, from);
                }

                if (n < 3)
                {
                    continue;
                }

                if ((cellAt + n) * 2 > _cells.Length)
                {
                    Array.Resize(ref _cells, Math.Max((cellAt + n) * 2, _cells.Length * 2));
                }

                ref Piece piece = ref NewPiece();
                piece.CellFirst = piece.FillFirst = cellAt;
                piece.CellCount = piece.FillCount = n;
                (piece.SeedU, piece.SeedV) = (su, sv);
                float cu = 0f, cv = 0f;
                (piece.U0, piece.V0, piece.U1, piece.V1) = (float.MaxValue, float.MaxValue, float.MinValue, float.MinValue);
                for (int i = 0; i < n; i++)
                {
                    piece.U0 = Math.Min(piece.U0, from[i * 2]);
                    piece.V0 = Math.Min(piece.V0, from[(i * 2) + 1]);
                    piece.U1 = Math.Max(piece.U1, from[i * 2]);
                    piece.V1 = Math.Max(piece.V1, from[(i * 2) + 1]);
                    _cells[(cellAt + i) * 2] = from[i * 2];
                    _cells[((cellAt + i) * 2) + 1] = from[(i * 2) + 1];
                    cu += from[i * 2];
                    cv += from[(i * 2) + 1];
                }

                piece.Cu = cu / n;
                piece.Cv = cv / n;
                NewPart(new Cell { First = cellAt, Count = n, Piece = Count - 1, U0 = piece.U0, V0 = piece.V0, U1 = piece.U1, V1 = piece.V1 });
                cellAt += n;
            }
        }

        private bool InsideHull(float u, float v)
        {
            for (int i = 0; i < _hullCount; i++)
            {
                int j = (i + 1) % _hullCount;
                float cross = ((_cellA[j * 2] - _cellA[i * 2]) * (v - _cellA[(i * 2) + 1])) - ((_cellA[(j * 2) + 1] - _cellA[(i * 2) + 1]) * (u - _cellA[i * 2]));
                if (cross < 0f)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>A convex polygon (u, v pairs) clipped to the half-plane a·u + b·v + c ≥ 0 (Sutherland–Hodgman); the count kept.</summary>
        private static int ClipCell(float[] from, int count, float[] to, float a, float b, float c)
        {
            int kept = 0;
            for (int i = 0; i < count; i++)
            {
                float pu = from[i * 2], pv = from[(i * 2) + 1];
                float qu = from[((i + 1) % count) * 2], qv = from[(((i + 1) % count) * 2) + 1];
                float dp = (a * pu) + (b * pv) + c, dq = (a * qu) + (b * qv) + c;
                if (dp >= 0f && kept < MaxCell)
                {
                    to[kept * 2] = pu;
                    to[(kept * 2) + 1] = pv;
                    kept++;
                }

                if ((dp >= 0f) != (dq >= 0f) && kept < MaxCell)
                {
                    float t = dp / (dp - dq);
                    to[kept * 2] = pu + ((qu - pu) * t);
                    to[(kept * 2) + 1] = pv + ((qv - pv) * t);
                    kept++;
                }
            }

            return kept;
        }

        /// <summary>
        /// One of the item's meshes cut into the pieces: each triangle clipped to each piece's cell and fanned. The glass's own
        /// light becomes the shards' pastel light at the same normals (its texels taken back into one tile).
        /// </summary>
        private void AddSource(VolumeDrawList drawn, in VolumeCommand command, bool glass)
        {
            int tiles = 1;
            int texture = command.Texture;
            if (glass)
            {
                VolumeTexture made = SlingshotPhysicsMatcaps.Get(command.Texture);
                tiles = Math.Max(1, made.Width / Math.Max(1, made.Height));
                texture = SlingshotPhysicsMatcaps.Shard(_look.Skin(_shown, command.Part).Side);
            }

            ref Source source = ref NewSource();
            source.Texture = texture;
            source.Part = command.Part;
            source.Face = command.Face;
            source.Role = command.Role;
            source.Alpha = command.Color.A;
            source.Tinted = command.Tinted;
            source.Loose = -1;
            source.First = _triVerts;
            for (int t = command.IndexFirst; t + 2 < command.IndexFirst + command.IndexCount; t += 3)
            {
                int ta = (command.First + drawn.Indices[t]) * 2, tb = (command.First + drawn.Indices[t + 1]) * 2, tc = (command.First + drawn.Indices[t + 2]) * 2;
                float[] points = drawn.Points;
                float u0 = Math.Min(points[ta], Math.Min(points[tb], points[tc])), u1 = Math.Max(points[ta], Math.Max(points[tb], points[tc]));
                float v0 = Math.Min(points[ta + 1], Math.Min(points[tb + 1], points[tc + 1])), v1 = Math.Max(points[ta + 1], Math.Max(points[tb + 1], points[tc + 1]));
                for (int p = 0; p < _partCount; p++)
                {
                    ref Cell cell = ref _parts[p];
                    if (u1 < cell.U0 || u0 > cell.U1 || v1 < cell.V0 || v0 > cell.V1)
                    {
                        continue;
                    }

                    // Clear of one of its edges: nothing of it is in; inside them all: it goes in whole, and is in no other.
                    bool clear = false, within = true;
                    for (int e = 0; e < cell.Count && !clear; e++)
                    {
                        int a = (cell.First + e) * 2, b = (cell.First + ((e + 1) % cell.Count)) * 2;
                        float eu = _cells[b] - _cells[a], ev = _cells[b + 1] - _cells[a + 1], c = (ev * _cells[a]) - (eu * _cells[a + 1]);
                        float da = (eu * points[ta + 1]) - (ev * points[ta]) + c, db = (eu * points[tb + 1]) - (ev * points[tb]) + c, dc = (eu * points[tc + 1]) - (ev * points[tc]) + c;
                        clear = da < 0f && db < 0f && dc < 0f;
                        within &= da >= 0f && db >= 0f && dc >= 0f;
                    }

                    if (clear)
                    {
                        continue;
                    }

                    int n = 3;
                    for (int k = 0; k < 3; k++)
                    {
                        int vertex = command.First + drawn.Indices[t + k];
                        float s = drawn.Texels[vertex * 2], tt = drawn.Texels[(vertex * 2) + 1];
                        if (glass)
                        {
                            float x = s * tiles;
                            s = x - (float)Math.Floor(Math.Min(x, tiles - 1e-4f));
                        }

                        int c = k * Carried;
                        uint tint = command.Tinted ? drawn.Tints[vertex] : ((uint)drawn.Alphas[vertex] << 24) | 0xFFFFFFu;
                        _clipA[c] = drawn.Points[vertex * 2];
                        _clipA[c + 1] = drawn.Points[(vertex * 2) + 1];
                        _clipA[c + 2] = s;
                        _clipA[c + 3] = tt;
                        _clipA[c + 4] = tint >> 24;
                        _clipA[c + 5] = (tint >> 16) & 0xFF;
                        _clipA[c + 6] = (tint >> 8) & 0xFF;
                        _clipA[c + 7] = tint & 0xFF;
                    }

                    if (within)
                    {
                        TriVertex(_clipA, 0, cell.Piece);
                        TriVertex(_clipA, 1, cell.Piece);
                        TriVertex(_clipA, 2, cell.Piece);
                        break;
                    }

                    float[] from = _clipA, to = _clipB;
                    for (int e = 0; e < cell.Count && n >= 3; e++)
                    {
                        int a = (cell.First + e) * 2, b = (cell.First + ((e + 1) % cell.Count)) * 2;
                        float eu = _cells[b] - _cells[a], ev = _cells[b + 1] - _cells[a + 1];

                        // Inside a counter-clockwise cell: left of each edge.
                        n = ClipVertices(from, n, to, -ev, eu, (ev * _cells[a]) - (eu * _cells[a + 1]));
                        (from, to) = (to, from);
                    }

                    for (int f = 1; f + 1 < n; f++)
                    {
                        TriVertex(from, 0, cell.Piece);
                        TriVertex(from, f, cell.Piece);
                        TriVertex(from, f + 1, cell.Piece);
                    }
                }
            }

            source.Count = _triVerts - source.First;
        }

        private void TriVertex(float[] from, int i, int piece)
        {
            if ((_triVerts + 1) * Stride > _tris.Length)
            {
                Array.Resize(ref _tris, _tris.Length * 2);
            }

            int at = _triVerts * Stride;
            Array.Copy(from, i * Carried, _tris, at, Carried);
            _tris[at + Carried] = piece;
            _triVerts++;
        }

        /// <summary>A convex polygon of mesh vertices (u, v, s, t, alpha, its colour) clipped to a·u + b·v + c ≥ 0, its picture coordinates carried along.</summary>
        private static int ClipVertices(float[] from, int count, float[] to, float a, float b, float c)
        {
            int kept = 0;
            for (int i = 0; i < count; i++)
            {
                int p = i * Carried, q = ((i + 1) % count) * Carried;
                float dp = (a * from[p]) + (b * from[p + 1]) + c, dq = (a * from[q]) + (b * from[q + 1]) + c;
                if (dp >= 0f && kept < MaxCell)
                {
                    Array.Copy(from, p, to, kept * Carried, Carried);
                    kept++;
                }

                if ((dp >= 0f) != (dq >= 0f) && kept < MaxCell)
                {
                    float t = dp / (dp - dq);
                    for (int k = 0; k < Carried; k++)
                    {
                        to[(kept * Carried) + k] = from[p + k] + ((from[q + k] - from[p + k]) * t);
                    }

                    kept++;
                }
            }

            return kept;
        }

        private ref Piece NewPiece()
        {
            if (Count == _pieces.Length)
            {
                Array.Resize(ref _pieces, Count * 2);
            }

            _pieces[Count] = default;
            return ref _pieces[Count++];
        }

        /// <summary>A number in [0, 1) from the cut's seed, the piece and what it is for (the cut's and the flight's only chance).</summary>
        private float Hash(int piece, int salt)
        {
            unchecked
            {
                uint h = ((uint)_seed * 0x9E3779B1u) ^ ((uint)piece * 0x85EBCA77u) ^ ((uint)salt * 0xC2B2AE3Du);
                h ^= h >> 16;
                h *= 0x7FEB352Du;
                h ^= h >> 15;
                h *= 0x846CA68Bu;
                h ^= h >> 16;
                return (h & 0xFFFFFFu) / 16777216f;
            }
        }
    }
}
