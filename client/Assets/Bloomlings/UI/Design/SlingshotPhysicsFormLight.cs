using System;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The light on the forms (<see cref="VolumeModel"/>): the volumes' one light, laid in two passes. A surface's colour is its
    /// sheet's picture times its vertices' tint (<see cref="Tint"/>: how squarely it faces the light, its shade warm on warm
    /// things and cool on stone, glass and tin, a little darker toward the silhouette, times what its own parts and its
    /// neighbours keep from it), so any painted colour keeps its hue in the shade; over it, on glossy materials only, one shared
    /// picture of glints (<see cref="Glints"/>): for each material what mirrors at each direction (a hot spot, a rim, tin's
    /// horizon) and what runs along a turned body's side (a window's panes on glass, a streak on porcelain, bands on tin),
    /// whichever way the body lies.
    /// </summary>
    public static class SlingshotPhysicsFormLight
    {
        /// <summary>The tint tables' side.</summary>
        private const int Side = 64;

        /// <summary>A glint tile's side and the picture's tiles across and down (each glossy material has two).</summary>
        public const int Tile = 128, Across = 5, Down = 4;

        private static readonly VolumeFamily[] Glints_ =
        {
            VolumeFamily.Glass, VolumeFamily.ClearGlass, VolumeFamily.Porcelain, VolumeFamily.Fruit, VolumeFamily.Satin,
            VolumeFamily.Metal, VolumeFamily.Lacquer, VolumeFamily.Honey, VolumeFamily.Glaze, VolumeFamily.Shard,
        };

        /// <summary>A glint tile's side on a form's own sheet (<see cref="VolumeSheet"/>): as much as a thing is wide on a phone.</summary>
        public const int SheetTile = 96;

        private static readonly sbyte[] TileOf = Tiles();
        private static readonly float[][] Tables = Make();
        private static int s_glints = -1;

        /// <summary>The glints' picture (<see cref="SlingshotPhysicsMatcaps.Get"/>).</summary>
        public static int Glints => s_glints >= 0 ? s_glints : s_glints = SlingshotPhysicsMatcaps.Sheet("glints", Tile * Across, Tile * Down, GlintPixels);

        /// <summary>Whether a material mirrors anything (it takes the second pass).</summary>
        public static bool Glossy(VolumeFamily family) => TileOf[(int)family] >= 0;

        private static sbyte[] Tiles()
        {
            var tiles = new sbyte[Enum.GetValues(typeof(VolumeFamily)).Length];
            Array.Fill(tiles, (sbyte)-1);
            for (int i = 0; i < Glints_.Length; i++)
            {
                tiles[(int)Glints_[i]] = (sbyte)i;
            }

            return tiles;
        }

        /// <summary>Where a direction's glint is on its material's first tile (shares of it): a view normal (x right, y up).</summary>
        internal static void ByNormal(float nx, float ny, float nz, out float u, out float v)
        {
            if (nz < 0f)
            {
                float l = MathF.Sqrt((nx * nx) + (ny * ny));
                if (l > 1e-5f)
                {
                    nx /= l;
                    ny /= l;
                }
            }

            u = 0.5f + (0.48f * nx);
            v = 0.5f - (0.48f * ny);
        }

        /// <summary>Where a turned body's reflection is on its material's second tile: how far round it from the viewer (−1 its lit side's silhouette, 1 the other) and how far up its side.</summary>
        internal static void AlongSide(float across, float up, out float u, out float v)
        {
            u = 0.5f + (0.48f * Math.Max(-1f, Math.Min(1f, across)));
            v = 0.98f - (0.96f * up);
        }

        /// <summary>A place on a material's tile (its first, or its second: <paramref name="along"/>) on the shared picture of glints.</summary>
        internal static void Place(VolumeFamily family, bool along, float u, float v, out float s, out float t)
        {
            int tile = TileOf[(int)family] + (along ? Glints_.Length : 0);
            s = ((tile % Across) + u) / Across;
            t = ((tile / Across) + v) / Down;
        }

        // ---- The tint ----

        /// <summary>How deep a material's shade goes (1 a matte thing's; less on what is bright all through) and how cool it is (0 warm, 1 cool).</summary>
        private static (float Range, float Cool, float Rim) Body(VolumeFamily family) => family switch
        {
            VolumeFamily.Glass => (0.55f, 0.2f, 0.16f),
            VolumeFamily.ClearGlass => (0.5f, 0.7f, 0.16f),
            // Glaze, paper and drink stay bright and only a little cool: white must read as white on the sunny fair.
            VolumeFamily.Porcelain => (0.46f, 0.4f, 0.05f),
            VolumeFamily.Honey => (0.48f, 0f, 0.08f),
            VolumeFamily.Grey => (0.84f, 0.75f, 0.08f),
            VolumeFamily.Stone => (0.68f, 0.3f, 0.08f),
            VolumeFamily.Metal => (0.8f, 0.7f, 0.14f),
            VolumeFamily.Moss => (1f, 0.5f, 0.08f),
            VolumeFamily.Wool => (0.76f, 0f, -0.05f),
            VolumeFamily.Wood => (0.62f, 0.08f, 0.1f),
            VolumeFamily.Lacquer => (0.95f, 0.3f, 0.08f),
            VolumeFamily.Satin => (0.95f, 0.1f, 0.06f),
            _ => (1f, 0.05f, 0.1f),
        };

        /// <summary>
        /// How much of the dark between packed things a material takes: what is pale or lit through throws the light on among its
        /// neighbours (a pile of white plates stays white between its rims), the rest takes it whole.
        /// </summary>
        public static float Shut(VolumeFamily family) => family switch
        {
            VolumeFamily.Porcelain => 0.55f,
            VolumeFamily.Honey or VolumeFamily.Glass or VolumeFamily.ClearGlass => 0.75f,
            _ => 1f,
        };

        private static float[][] Make()
        {
            int families = Enum.GetValues(typeof(VolumeFamily)).Length;
            var tables = new float[families][];
            const float Ka = 0.9f, Kd = 0.45f;
            
            // A surface facing the viewer shows 0.88 of its picture; what faces the light more than a level top shows it whole.
            const float most = 1.16f;
            for (int f = 0; f < families; f++)
            {
                (float range, float cool, float rim) = Body((VolumeFamily)f);
                var table = new float[Side * Side * 3];
                for (int y = 0; y < Side; y++)
                {
                    for (int x = 0; x < Side; x++)
                    {
                        float nx = (((x + 0.5f) / Side) * 2f) - 1f, ny = 1f - (((y + 0.5f) / Side) * 2f), d = (nx * nx) + (ny * ny), nz = 0f;
                        if (d >= 1f)
                        {
                            float l = MathF.Sqrt(d);
                            nx /= l;
                            ny /= l;
                        }
                        else
                        {
                            nz = MathF.Sqrt(1f - d);
                        }

                        float light = Math.Max(0f, (nx * SlingshotPhysicsMatcaps.LX) + (ny * SlingshotPhysicsMatcaps.LY) + (nz * SlingshotPhysicsMatcaps.LZ));
                        float m = ((Ka * (0.8f + (0.2f * ny))) + (Kd * light)) / most;
                        m = Math.Min(1f, 1f - ((1f - m) * range));
                        m *= 1f - (rim * SheetPainter.Smooth(0.42f, 0.02f, nz));

                        // The shade's hue: red-brown on warm things, blue on cool ones (a surface facing the viewer is neutral).
                        float shade = Math.Max(0f, 0.88f - m) * 1.1f;
                        float r = m * (1f + (shade * (0.42f - (0.62f * cool)))), g = m * (1f - (shade * (0.26f - (0.2f * cool)))), b = m * (1f + (shade * (-0.05f + (0.36f * cool))));
                        int at = ((y * Side) + x) * 3;
                        table[at] = Math.Min(1f, r);
                        table[at + 1] = Math.Min(1f, g);
                        table[at + 2] = Math.Min(1f, b);
                    }
                }

                tables[f] = table;
            }

            return tables;
        }

        /// <summary>The share of its picture's colour a surface of a material shows at a view normal (x right, y up; turned away: its rim's).</summary>
        public static void Tint(VolumeFamily family, float nx, float ny, float nz, out float r, out float g, out float b)
        {
            if (nz < 0f)
            {
                float l = MathF.Sqrt((nx * nx) + (ny * ny));
                if (l > 1e-5f)
                {
                    nx /= l;
                    ny /= l;
                }
            }

            int x = (int)(((nx * 0.5f) + 0.5f) * (Side - 0.01f)), y = (int)((0.5f - (ny * 0.5f)) * (Side - 0.01f));
            x = x < 0 ? 0 : x >= Side ? Side - 1 : x;
            y = y < 0 ? 0 : y >= Side ? Side - 1 : y;
            float[] table = Tables[(int)family];
            int at = ((y * Side) + x) * 3;
            r = table[at];
            g = table[at + 1];
            b = table[at + 2];
        }

        // ---- The glints' picture ----

        private static float Bump(float x, float at, float wide) => MathF.Exp(-((x - at) / wide) * ((x - at) / wide));

        private static float Window(float x, float from, float to, float soft) => SheetPainter.Smooth(from - soft, from + soft, x) * SheetPainter.Smooth(to + soft, to - soft, x);

        private static byte[] GlintPixels(int w, int h)
        {
            var rgba = new byte[w * h * 4];
            for (int tile = 0; tile < 2 * Glints_.Length; tile++)
            {
                PaintTile(rgba, w, (tile % Across) * Tile, (tile / Across) * Tile, Tile, Glints_[tile % Glints_.Length], tile >= Glints_.Length);
            }

            return rgba;
        }

        /// <summary>One tile of glints (a material's by direction, or along a turned side) painted at (<paramref name="x0"/>, <paramref name="y0"/>) of a picture <paramref name="w"/> texels wide, its border carried <paramref name="round"/> texels past it (a picture drawn small looks there too).</summary>
        internal static void PaintTile(byte[] rgba, int w, int x0, int y0, int side, VolumeFamily family, bool along, int round = 0)
        {
            for (int ty = -round; ty < side + round; ty++)
            {
                for (int tx = -round; tx < side + round; tx++)
                {
                    int x = Math.Max(0, Math.Min(side - 1, tx)), y = Math.Max(0, Math.Min(side - 1, ty));
                    float u = ((x + 0.5f) / side - 0.5f) / 0.48f, v = ((y + 0.5f) / side - 0.5f) / 0.48f;
                    float white, dark;
                    if (!along)
                    {
                        float nx = u, ny = -v, d = (nx * nx) + (ny * ny);
                        if (d > 1f)
                        {
                            float l = MathF.Sqrt(d);
                            nx /= l;
                            ny /= l;
                            d = 1f;
                        }

                        Mirror(family, nx, ny, MathF.Sqrt(1f - d), out white, out dark);
                    }
                    else
                    {
                        Tall(family, Math.Max(-1f, Math.Min(1f, u)), Math.Max(0f, Math.Min(1f, 0.5f - (v / 2f))), out white, out dark);
                    }

                    white = Math.Min(0.96f, Math.Max(0f, white));
                    dark = Math.Min(0.8f, Math.Max(0f, dark)) * (1f - white);
                    float a = white + dark, c = a > 1e-4f ? white / a : 1f;
                    int at = (((y0 + ty) * w) + x0 + tx) * 4;

                    // The dark is a deep cool one (what tin and glass mirror of the ground).
                    rgba[at] = SlingshotPhysicsMatcaps.B8(c + ((1f - c) * 0.16f));
                    rgba[at + 1] = SlingshotPhysicsMatcaps.B8(c + ((1f - c) * 0.15f));
                    rgba[at + 2] = SlingshotPhysicsMatcaps.B8(c + ((1f - c) * 0.27f));
                    rgba[at + 3] = SlingshotPhysicsMatcaps.B8(a);
                }
            }
        }

        /// <summary>What a material mirrors at a view normal: white (the light, the sky) and dark (the ground).</summary>
        private static void Mirror(VolumeFamily family, float nx, float ny, float nz, out float white, out float dark)
        {
            float hx = SlingshotPhysicsMatcaps.HX * 1.02f, hy = SlingshotPhysicsMatcaps.HY * 1.02f, d = MathF.Sqrt(((nx - hx) * (nx - hx)) + ((ny - hy) * (ny - hy)));
            float away = SheetPainter.Smooth(0.1f, 0.8f, (nx * -SlingshotPhysicsMatcaps.L2X) + (ny * -SlingshotPhysicsMatcaps.L2Y)), rim = SheetPainter.Smooth(0.52f, 0.12f, nz);
            float sky = SheetPainter.Smooth(0.45f, 0.95f, ny);
            dark = 0f;
            switch (family)
            {
                case VolumeFamily.Glass:
                case VolumeFamily.ClearGlass:
                {
                    // A window: four panes round the hot spot, bent with the surface; a light rim on the far side.
                    float a = (nx - hx) - (0.25f * (ny - hy)), b = (ny - hy) + (0.2f * (nx - hx));
                    float pane = Window(Math.Abs(a), 0.018f, 0.15f, 0.014f) * Window(Math.Abs(b), 0.018f, 0.17f, 0.014f);
                    white = (0.92f * pane) + (0.16f * Bump(d, 0f, 0.4f)) + (0.42f * rim * away) + (0.18f * sky);
                    dark = 0.14f * SheetPainter.Smooth(0.35f, 0.02f, nz) * (1f - away);
                    break;
                }

                case VolumeFamily.Porcelain:
                    white = (0.95f * SheetPainter.Smooth(0.17f, 0.1f, d)) + (0.26f * Bump(d, 0f, 0.36f)) + (0.2f * rim * away);
                    break;
                case VolumeFamily.Lacquer:
                    white = (0.9f * SheetPainter.Smooth(0.15f, 0.08f, d)) + (0.26f * Bump(d, 0f, 0.34f)) + (0.22f * rim * away) + (0.1f * sky);
                    break;
                case VolumeFamily.Fruit:
                    white = (0.7f * SheetPainter.Smooth(0.2f, 0.05f, d)) + (0.34f * Bump(d, 0f, 0.3f)) + (0.2f * rim * away);
                    break;
                case VolumeFamily.Honey:
                    white = (0.9f * SheetPainter.Smooth(0.15f, 0.07f, d)) + (0.3f * Bump(d, 0f, 0.3f)) + (0.34f * rim * away);
                    break;
                case VolumeFamily.Glaze:
                    white = (0.72f * SheetPainter.Smooth(0.16f, 0.06f, d)) + (0.24f * Bump(d, 0f, 0.34f)) + (0.2f * rim * away);
                    break;
                case VolumeFamily.Satin:
                    white = (0.34f * Bump(d, 0f, 0.36f)) + (0.12f * rim * away);
                    break;
                case VolumeFamily.Metal:
                    // Tin mirrors the bright sky over a dark horizon.
                    white = (0.85f * SheetPainter.Smooth(0.16f, 0.06f, d)) + (0.34f * Bump(ny, 0.5f, 0.24f)) + (0.2f * rim * away);
                    dark = 0.34f * Bump(ny, -0.12f, 0.2f);
                    break;
                default:
                    white = (0.7f * SheetPainter.Smooth(0.2f, 0.08f, d)) + (0.3f * rim);
                    break;
            }
        }

        /// <summary>What a turned body's side mirrors: across it (−1 the lit silhouette, 1 the other) and up it (0–1).</summary>
        private static void Tall(VolumeFamily family, float u, float h, out float white, out float dark)
        {
            float ends = Window(h, 0.06f, 0.94f, 0.035f);
            dark = 0f;
            switch (family)
            {
                case VolumeFamily.Glass:
                case VolumeFamily.ClearGlass:
                {
                    // A window's two by two panes high on the lit side, its light run down from it; the far side's light rim, the
                    // glass's own dark edges.
                    float x = (u + 0.45f) / 0.17f, y = (h - 0.72f) / 0.19f;
                    float pane = Window(Math.Abs(x), 0.1f, 0.92f, 0.07f) * Window(Math.Abs(y), 0.09f, 0.92f, 0.06f);
                    float tail = Bump(u, -0.52f, 0.05f) * Window(h, 0.08f, 0.44f, 0.04f);
                    white = (0.8f * pane) + (0.45f * tail) + (0.07f * Bump(u, -0.4f, 0.26f)) + (0.55f * Bump(u, 0.84f, 0.045f) * Window(h, 0.07f, 0.9f, 0.05f)) + (0.05f * Bump(u, 0.62f, 0.16f));
                    dark = 0.34f * SheetPainter.Smooth(0.88f, 1f, Math.Abs(u));
                    break;
                }

                case VolumeFamily.Porcelain:
                    white = (0.82f * SheetPainter.Smooth(0.085f, 0.04f, Math.Abs(u + 0.42f)) * ends) + (0.2f * Bump(u, -0.38f, 0.24f)) + (0.16f * Bump(u, 0.8f, 0.1f));
                    break;
                case VolumeFamily.Lacquer:
                    white = (0.72f * SheetPainter.Smooth(0.08f, 0.035f, Math.Abs(u + 0.44f)) * ends) + (0.24f * Bump(u, -0.38f, 0.22f)) + (0.2f * Bump(u, 0.82f, 0.08f));
                    break;
                case VolumeFamily.Metal:
                    white = (0.88f * Bump(u, -0.46f, 0.075f)) + (0.34f * Bump(u, -0.42f, 0.2f)) + (0.42f * Bump(u, 0.6f, 0.07f));
                    dark = (0.4f * Bump(u, 0.16f, 0.17f)) + (0.32f * SheetPainter.Smooth(0.78f, 1f, Math.Abs(u))) + (0.16f * Bump(u, -0.76f, 0.08f));
                    break;
                case VolumeFamily.Honey:
                    white = (0.66f * SheetPainter.Smooth(0.09f, 0.03f, Math.Abs(u + 0.42f)) * ends) + (0.2f * Bump(u, -0.38f, 0.2f)) + (0.3f * Bump(u, 0.7f, 0.14f) * (1f - h));
                    break;
                case VolumeFamily.Glaze:
                    white = (0.56f * SheetPainter.Smooth(0.08f, 0.03f, Math.Abs(u + 0.42f)) * Window(h, 0.12f, 0.86f, 0.06f)) + (0.2f * Bump(u, -0.38f, 0.22f)) + (0.14f * Bump(u, 0.8f, 0.09f));
                    break;
                case VolumeFamily.Satin:
                    white = (0.26f * Bump(u, -0.38f, 0.2f)) + (0.1f * Bump(u, 0.82f, 0.09f));
                    break;
                default:
                    white = 0.4f * Bump(u, -0.4f, 0.1f);
                    break;
            }
        }
    }

    /// <summary>
    /// What an item's neighbours keep from it: the light round it where they touch or stand close (the dark between packed
    /// things, under a shelf, at a foot on the table) and the light's own soft shadow of what stands between. The neighbours are
    /// their colliders, asked how far away their surface is.
    /// </summary>
    internal sealed class VolumeOcclusion
    {
        internal struct Solid
        {
            public PhysicsPartShape Shape;
            public float Cx, Cy, Cz, Ax, Ay, Az, Bx, By, Bz, Wx, Wy, Wz, Hx, Hy, Hz, Foot, Reach;

            /// <summary>Whether it stands near enough to darken the item where they meet, and toward the light so its shadow may fall on it.</summary>
            public bool Meets, Throws;
        }

        /// <summary>How far a neighbour's contact darkens (cells) and how far its shadow is looked for.</summary>
        public const float Contact = 0.15f, Cast = 0.95f;

        /// <summary>How dark a surface shut against a neighbour gets, how dark a neighbour's shadow is, and the least light left.</summary>
        private const float ContactDark = 0.44f, CastDark = 0.25f, Least = 0.48f;

        private Solid[] _near = new Solid[32];

        public int Count { get; private set; }

        /// <summary>A number that changes when the neighbours do (by more than a hair).</summary>
        public int Key { get; private set; }

        public void Clear()
        {
            Count = 0;
            Key = 17;
        }

        public void Add(in VolumeRenderer.Node node, bool meets, bool throws)
        {
            if (Count == _near.Length)
            {
                Array.Resize(ref _near, Count * 2);
            }

            _near[Count++] = new Solid
            {
                Shape = node.Shape, Cx = node.Cx, Cy = node.Cy, Cz = node.Cz, Ax = node.Ax, Ay = node.Ay, Az = node.Az, Bx = node.Bx, By = node.By, Bz = node.Bz,
                Wx = node.Wx, Wy = node.Wy, Wz = node.Wz, Hx = node.Hx, Hy = node.Hy, Hz = node.Hz, Foot = node.Foot,
                Reach = MathF.Sqrt((node.Hx * node.Hx) + (node.Hy * node.Hy) + (node.Hz * node.Hz)), Meets = meets, Throws = throws,
            };
            unchecked
            {
                int k = Key;
                k = (k * 31) + (int)MathF.Round(node.Cx * 90f);
                k = (k * 31) + (int)MathF.Round(node.Cy * 90f);
                k = (k * 31) + (int)MathF.Round(node.Cz * 90f);
                k = (k * 31) + (int)MathF.Round(node.Ax * 40f) + ((int)MathF.Round(node.By * 40f) * 101) + ((int)MathF.Round(node.Wz * 40f) * 10007) + ((int)MathF.Round(node.Bx * 40f) * 1009);
                k = (k * 31) + (int)node.Shape + (int)MathF.Round(node.Hx * 200f);
                Key = k;
            }
        }

        /// <summary>The distance from a world point to a solid's surface, below 0 inside.</summary>
        private static float Away(in Solid s, float x, float y, float z)
        {
            float dx = x - s.Cx, dy = y - s.Cy, dz = z - s.Cz;
            float a = (dx * s.Ax) + (dy * s.Ay) + (dz * s.Az), b = (dx * s.Bx) + (dy * s.By) + (dz * s.Bz), c = (dx * s.Wx) + (dy * s.Wy) + (dz * s.Wz);
            switch (s.Shape)
            {
                case PhysicsPartShape.Sphere:
                    return MathF.Sqrt((a * a) + (b * b) + (c * c)) - s.Hx;
                case PhysicsPartShape.Ellipsoid:
                {
                    float k = MathF.Sqrt((a * a / (s.Hx * s.Hx)) + (b * b / (s.Hy * s.Hy)) + (c * c / (s.Hz * s.Hz)));
                    return (k - 1f) * Math.Min(s.Hx, Math.Min(s.Hy, s.Hz));
                }

                default:
                {
                    // Every body round about its own axis (a cylinder, a frustum, one turned by an outline): its foot to its width.
                    float t = Math.Max(0f, Math.Min(1f, (b + s.Hy) / (2f * s.Hy)));
                    float r = MathF.Sqrt((a * a) + (c * c)) - (s.Hx * (s.Foot + ((1f - s.Foot) * t))), h = Math.Abs(b) - s.Hy;
                    float ro = Math.Max(r, 0f), ho = Math.Max(h, 0f);
                    return MathF.Sqrt((ro * ro) + (ho * ho)) + Math.Min(Math.Max(r, h), 0f);
                }

                case PhysicsPartShape.Box:
                case PhysicsPartShape.Roof:
                {
                    float wide = s.Shape == PhysicsPartShape.Roof ? s.Hx * Math.Max(0f, Math.Min(1f, 0.5f - (0.5f * b / s.Hy))) : s.Hx;
                    float qa = Math.Abs(a) - wide, qb = Math.Abs(b) - s.Hy, qc = Math.Abs(c) - s.Hz;
                    float oa = Math.Max(qa, 0f), ob = Math.Max(qb, 0f), oc = Math.Max(qc, 0f);
                    return MathF.Sqrt((oa * oa) + (ob * ob) + (oc * oc)) + Math.Min(Math.Max(qa, Math.Max(qb, qc)), 0f);
                }
            }
        }

        /// <summary>The share of its light a surface point keeps among the neighbours.</summary>
        public float At(float x, float y, float z, float nx, float ny, float nz)
        {
            float keep = 1f, shadow = 0f;
            float facing = (nx * SlingshotPhysicsVolume.LightX) + (ny * SlingshotPhysicsVolume.LightY) + (nz * SlingshotPhysicsVolume.LightZ);
            float ox = x + (nx * Contact), oy = y + (ny * Contact), oz = z + (nz * Contact);
            for (int i = 0; i < Count; i++)
            {
                ref Solid s = ref _near[i];
                float dx = x - s.Cx, dy = y - s.Cy, dz = z - s.Cz, far = (dx * dx) + (dy * dy) + (dz * dz);
                float reach = s.Reach + (2f * Contact);
                if (s.Meets && far < reach * reach)
                {
                    float d = Away(s, ox, oy, oz);
                    if (d < Contact)
                    {
                        float close = d <= 0f ? 1f : 1f - (d / Contact);
                        keep *= 1f - (ContactDark * close * close * (3f - (2f * close)));
                    }
                }

                // Only what lies toward the light from the point can stand in it.
                if (!s.Throws || facing <= 0.05f)
                {
                    continue;
                }

                float toward = -((dx * SlingshotPhysicsVolume.LightX) + (dy * SlingshotPhysicsVolume.LightY) + (dz * SlingshotPhysicsVolume.LightZ));
                if (toward > -s.Reach)
                {
                    reach = s.Reach + Cast;
                    if (far < reach * reach && far - (toward * toward) < (s.Reach + 0.2f) * (s.Reach + 0.2f))
                    {
                        for (int k = 0; k < 2 && shadow < 0.95f; k++)
                        {
                            float t = k == 0 ? 0.24f : 0.68f, soft = 0.03f + (0.2f * t);
                            float d = Away(s, x + (nx * 0.03f) + (SlingshotPhysicsVolume.LightX * t), y + (ny * 0.03f) + (SlingshotPhysicsVolume.LightY * t), z + (nz * 0.03f) + (SlingshotPhysicsVolume.LightZ * t));
                            if (d < soft)
                            {
                                shadow = Math.Max(shadow, Math.Min(1f, (soft - d) / (1.6f * soft)) * (1f - (0.4f * t)));
                            }
                        }
                    }
                }
            }

            keep *= 1f - (CastDark * shadow * Math.Min(1f, facing * 2f));
            return Math.Max(Least, keep);
        }
    }
}
