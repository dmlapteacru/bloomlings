using System;
using System.Collections.Generic;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The material families of Slingshot+'s volumes (the owner's request of 2026-12-15: "more volumetric, cartoon realistic,
    /// natural textures", measured from the owner's reference): how a surface takes the one light, through its light picture
    /// (<see cref="SlingshotPhysicsMatcaps"/>), and the edge round its silhouette.
    /// </summary>
    public enum VolumeFamily : byte
    {
        /// <summary>Paint and paper: labels, stickers, generic.</summary>
        Matte,

        /// <summary>The cream sandstone of the slabs and posts: cool sky on their tops.</summary>
        Stone,

        /// <summary>The grey river stones and the boulder's rock: warm on the lit side, cool blue-grey in shade.</summary>
        Grey,

        /// <summary>Terracotta and brick.</summary>
        Clay,

        /// <summary>Satin wood.</summary>
        Wood,

        /// <summary>Glossy translucent glass with jam behind it (the jar).</summary>
        Glass,

        /// <summary>The clear bottle: lighter, a stronger streak, a little see-through.</summary>
        ClearGlass,

        /// <summary>Glossy opaque and light (cup, plate, vase).</summary>
        Porcelain,

        /// <summary>Glossy organic (the apple).</summary>
        Fruit,

        /// <summary>Rubber: a broad soft highlight, no hot spot.</summary>
        Satin,

        /// <summary>Tin: vertical reflection bands.</summary>
        Metal,

        /// <summary>Painted tin (the watering can, a can's label): glossy opaque with a streak.</summary>
        Lacquer,

        /// <summary>Yarn: matte fibre, a soft halo instead of an edge.</summary>
        Wool,

        /// <summary>Moss: matte and soft.</summary>
        Moss,

        /// <summary>Honey: glossy translucent amber.</summary>
        Honey,

        /// <summary>The honey pot's glaze: glossy opaque, toned down so clay never reads as porcelain.</summary>
        Glaze,

        /// <summary>A broken jar's glass: iridescent pastels by facing.</summary>
        Shard,
    }

    /// <summary>
    /// A family's light: ambient (<see cref="Ka"/>, a sky term from above) and key diffuse (<see cref="Kd"/>) as a multiplier on
    /// the albedo, the sky's tint on up-facing surfaces, the shade's saturation and hue shift, the highlights (the vertical
    /// streak, the shoulder band, the hot spot, the sheen), the rim (a light rim on glossy things, a darker own-hue ring on
    /// matte ones), the shadow core, the catch light on lit bevels, the metal's bands, the translucent glow, the grey stones'
    /// warm and cool tints, the edge's darkening and alpha, and the rounding of its edges (a share of the short side).
    /// </summary>
    public sealed class VolumeFamilyLight
    {
        public float Ka = 1f, Kd = 0.29f, SkyTint = 0.10f;
        public float ShadeSat = 0.10f, ShadeHue = -5f;
        public float Streak, StreakX = -0.30f, StreakW = 0.10f, StreakBroad;
        public float Shoulder;
        public float Hot, HotPow = 200f, Sheen, SheenPow = 8f;
        public float Rim, Core, Catch;
        public float Metal, Glow, WarmLit, CoolShade;
        public Rgba Cool = C.MinigameStoneCool;
        public float Blob;

        /// <summary>The least saturation of its light, even where it is light (a grey stone is never neutral grey; 0: none).</summary>
        public float MinSat;
        public float EdgeMul = 0.85f, EdgeAlpha = 0.8f;
        public float Round = 0.12f;

        /// <summary>Whether its light has sharp highlights (its picture is drawn at 128 texels, a matte one's at 64).</summary>
        public bool Glossy => Streak > 0f || Hot > 0f || Metal > 0f;

        /// <summary>Whether its edge is only the light-coloured rim (glossy translucent things, the apple): no darker run.</summary>
        public bool LitRim => Rim >= 0.2f;

        /// <summary>Each family's light, by <see cref="VolumeFamily"/>.</summary>
        public static readonly VolumeFamilyLight[] All = Make();

        public static VolumeFamilyLight Of(VolumeFamily family) => All[(int)family];

        private static VolumeFamilyLight[] Make()
        {
            var f = new VolumeFamilyLight[Enum.GetValues(typeof(VolumeFamily)).Length];
            f[(int)VolumeFamily.Matte] = new VolumeFamilyLight { Ka = 1.00f, Kd = 0.29f, SkyTint = 0.10f, ShadeSat = 0.10f, ShadeHue = -5f, Rim = -0.06f, Catch = 0.10f, EdgeMul = 0.85f, EdgeAlpha = 0.75f, Round = 0.12f };
            f[(int)VolumeFamily.Stone] = new VolumeFamilyLight { Ka = 1.00f, Kd = 0.29f, SkyTint = 0.14f, ShadeSat = 0.12f, ShadeHue = -6f, Rim = -0.06f, Catch = 0.16f, EdgeMul = 0.84f, EdgeAlpha = 0.80f, Round = 0.2f };
            f[(int)VolumeFamily.Grey] = new VolumeFamilyLight { Ka = 1.00f, Kd = 0.30f, SkyTint = 0.08f, ShadeSat = 0.08f, ShadeHue = 0f, Sheen = 0.05f, SheenPow = 6f, Rim = -0.03f, Catch = 0.12f, WarmLit = 0.03f, CoolShade = 0.26f, MinSat = 0.075f, EdgeMul = 0.86f, EdgeAlpha = 0.80f, Round = 0.12f };
            f[(int)VolumeFamily.Clay] = new VolumeFamilyLight { Ka = 1.02f, Kd = 0.30f, SkyTint = 0.12f, ShadeSat = 0.08f, ShadeHue = -5f, Rim = -0.06f, Catch = 0.06f, EdgeMul = 0.84f, EdgeAlpha = 0.80f, Round = 0.12f };
            f[(int)VolumeFamily.Glaze] = new VolumeFamilyLight { Ka = 0.95f, Kd = 0.38f, SkyTint = 0.06f, ShadeSat = 0.10f, ShadeHue = -6f, Hot = 0.25f, HotPow = 70f, Sheen = 0.07f, SheenPow = 20f, Rim = 0.08f, EdgeMul = 0.82f, EdgeAlpha = 0.80f, Round = 0.12f };
            f[(int)VolumeFamily.Wood] = new VolumeFamilyLight { Ka = 0.98f, Kd = 0.31f, SkyTint = 0.06f, ShadeSat = 0.11f, ShadeHue = -8f, Sheen = 0.06f, SheenPow = 5f, Rim = -0.05f, Catch = 0.12f, EdgeMul = 0.86f, EdgeAlpha = 0.80f, Round = 0.10f };
            f[(int)VolumeFamily.Glass] = new VolumeFamilyLight { Ka = 1.10f, Kd = 0.17f, SkyTint = 0.05f, ShadeSat = 0.12f, ShadeHue = 3f, Streak = 0.40f, StreakX = -0.30f, StreakW = 0.10f, StreakBroad = 0.25f, Shoulder = 0.42f, Hot = 1f, HotPow = 240f, Rim = 0.80f, Core = 0.13f, Glow = 0.8f, EdgeMul = 0.97f, EdgeAlpha = 0.60f, Round = 0.15f };
            f[(int)VolumeFamily.ClearGlass] = new VolumeFamilyLight { Ka = 1.12f, Kd = 0.14f, SkyTint = 0.05f, ShadeSat = 0.10f, ShadeHue = 6f, Streak = 0.60f, StreakX = -0.30f, StreakW = 0.09f, StreakBroad = 0.25f, Shoulder = 0.40f, Hot = 1f, HotPow = 200f, Rim = 0.80f, Core = 0.08f, Glow = 0.8f, EdgeMul = 0.92f, EdgeAlpha = 0.60f, Round = 0.15f };
            f[(int)VolumeFamily.Porcelain] = new VolumeFamilyLight { Ka = 1.06f, Kd = 0.28f, SkyTint = 0.08f, ShadeSat = 0.08f, ShadeHue = 0f, Streak = 0.45f, StreakX = -0.30f, StreakW = 0.07f, StreakBroad = 0.20f, Shoulder = 0.25f, Hot = 1f, HotPow = 160f, Rim = 0.12f, CoolShade = 0.08f, Cool = C.MinigamePorcelainCool, EdgeMul = 0.84f, EdgeAlpha = 0.80f, Round = 0.14f };
            f[(int)VolumeFamily.Fruit] = new VolumeFamilyLight { Ka = 0.85f, Kd = 0.52f, SkyTint = 0.04f, ShadeSat = 0.16f, ShadeHue = -8f, Hot = 1f, HotPow = 200f, Sheen = 0.42f, SheenPow = 40f, Rim = 0.22f, Blob = 0.45f, EdgeMul = 0.82f, EdgeAlpha = 0.80f, Round = 0.12f };
            f[(int)VolumeFamily.Satin] = new VolumeFamilyLight { Ka = 0.86f, Kd = 0.46f, SkyTint = 0.05f, ShadeSat = 0.10f, ShadeHue = -4f, Sheen = 0.22f, SheenPow = 8f, Rim = -0.04f, EdgeMul = 0.86f, EdgeAlpha = 0.80f, Round = 0.16f };
            f[(int)VolumeFamily.Metal] = new VolumeFamilyLight { Ka = 0.92f, Kd = 0.30f, SkyTint = 0.10f, ShadeSat = 0.05f, ShadeHue = 0f, Hot = 1f, HotPow = 120f, Metal = 1f, Rim = 0.10f, CoolShade = 0.06f, EdgeMul = 0.80f, EdgeAlpha = 0.80f, Round = 0.12f };
            f[(int)VolumeFamily.Lacquer] = new VolumeFamilyLight { Ka = 0.92f, Kd = 0.36f, SkyTint = 0.06f, ShadeSat = 0.10f, ShadeHue = -4f, Streak = 0.42f, StreakX = -0.30f, StreakW = 0.08f, StreakBroad = 0.30f, Shoulder = 0.25f, Hot = 1f, HotPow = 180f, Rim = 0.12f, EdgeMul = 0.80f, EdgeAlpha = 0.80f, Round = 0.14f };
            f[(int)VolumeFamily.Wool] = new VolumeFamilyLight { Ka = 0.90f, Kd = 0.40f, SkyTint = 0.04f, ShadeSat = 0.12f, ShadeHue = -6f, EdgeMul = 1.08f, EdgeAlpha = 0.50f, Round = 0.12f };
            f[(int)VolumeFamily.Moss] = new VolumeFamilyLight { Ka = 0.94f, Kd = 0.36f, SkyTint = 0.05f, ShadeSat = 0.10f, ShadeHue = 8f, Rim = -0.06f, EdgeMul = 0.80f, EdgeAlpha = 0.80f, Round = 0.12f };
            f[(int)VolumeFamily.Honey] = new VolumeFamilyLight { Ka = 1.08f, Kd = 0.20f, SkyTint = 0.03f, ShadeSat = 0.10f, ShadeHue = -8f, Hot = 1f, HotPow = 150f, Sheen = 0.30f, SheenPow = 30f, Rim = 0.30f, Glow = 0.8f, EdgeMul = 0.85f, EdgeAlpha = 0.60f, Round = 0.12f };
            f[(int)VolumeFamily.Shard] = new VolumeFamilyLight { Ka = 1.06f, Kd = 0.20f, SkyTint = 0.05f, ShadeSat = 0.06f, ShadeHue = 0f, Hot = 1f, HotPow = 120f, Sheen = 0.25f, SheenPow = 20f, Rim = 0.5f, EdgeMul = 1f, EdgeAlpha = 0f, Round = 0.1f };
            return f;
        }
    }

    /// <summary>
    /// One picture a volume's mesh samples (<see cref="VolumeCommand.Texture"/> is its <see cref="Id"/>): a light picture, a
    /// picture's light, a detail picture, the shadow blob, or one of the owner's pictures (<see cref="Picture"/>, resolved by the
    /// page). A made one renders the same bytes for the same key on every run and device.
    /// </summary>
    public sealed class VolumeTexture
    {
        internal VolumeTexture(int id, string key, int width, int height, Func<int, int, byte[]>? render, bool repeat, int picture)
        {
            Id = id;
            Key = key;
            Width = width;
            Height = height;
            Render = render;
            Repeat = repeat;
            Picture = picture;
        }

        /// <summary>The stable id: a hash of <see cref="Key"/>, never the order pictures were first asked for.</summary>
        public int Id { get; }

        /// <summary>The cache key: <c>mc/&lt;family&gt;/&lt;side hex&gt;[/&lt;top&gt;/&lt;foot&gt;]</c>, <c>ov/…</c>, <c>detail/&lt;name&gt;/&lt;hex&gt;</c>, <c>shadow/blob/&lt;hex&gt;</c> or <c>pic/&lt;id&gt;</c>.</summary>
        public string Key { get; }

        public int Width { get; }

        public int Height { get; }

        /// <summary>The bytes (straight RGBA, rows from the top) at the given size; null for an owner's picture.</summary>
        public Func<int, int, byte[]>? Render { get; }

        /// <summary>Whether it repeats over its surface (a detail picture in surface cells).</summary>
        public bool Repeat { get; }

        /// <summary>The owner's picture's id (the skins'), else −1.</summary>
        public int Picture { get; }
    }

    /// <summary>
    /// The light of Slingshot+'s volumes (the owner's request of 2026-12-15 after the owner's reference): small light pictures
    /// ("matcaps") the game makes once per family and colour and looks up by the direction each surface faces on the page, so a
    /// mesh is lit smoothly from vertex to vertex with no toon steps and no dark outline; the same light laid gently over the
    /// owner's pictures; detail pictures repeating over a surface in its own cells (stone pits, wood grain, clay pores, flecks,
    /// moss clumps); and the soft shadow blob. Engine-free, deterministic: the same key always makes the same bytes.
    /// <list type="bullet">
    /// <item><description>View space: x to the right, y up, z toward the viewer. A matcap texel (u, v) holds the colour of the
    /// view normal (2u − 1, 1 − 2v) / 0.96 (<see cref="Texel"/>); outside its disc the rim's.</description></item>
    /// <item><description>The light is the volumes' one light (<see cref="SlingshotPhysicsVolume.LightX"/>) turned by the
    /// view's 16°: (−0.39, 0.58, 0.67), from the upper left and toward the viewer.</description></item>
    /// <item><description>A colour: the albedo times Ka·(0.8 + 0.2·ny) + Kd·max(0, n·L); shade more saturated and hue-shifted
    /// by w = (n·L + 0.35)/1.35; up-facing mixed toward the sky; highlights mixed toward white (and so less saturated); the
    /// grey stones warm in light and cool in shade; never below L* 31 or saturation 0.06.</description></item>
    /// </list>
    /// </summary>
    public static class SlingshotPhysicsMatcaps
    {
        /// <summary>A matte family's light picture (64 texels a tile) and a glossy one's (128).</summary>
        public const int MatteSize = 64, GlossySize = 128;

        /// <summary>A detail picture's side (texels) and the surface cells it covers before it repeats.</summary>
        public const int DetailSize = 256;

        public const float DetailCells = 2f;

        /// <summary>The share of a matcap tile's half the unit normal's disc takes (a hair inside, so the rim is sampled whole).</summary>
        public const float Disc = 0.48f;

        /// <summary>The light (toward it) and the half vector to the viewer, in view space; the light's direction on the page.</summary>
        public static readonly float LX, LY, LZ, HX, HY, HZ, L2X, L2Y;

        private static readonly object Gate = new object();
        private static readonly Dictionary<int, VolumeTexture> ById = new Dictionary<int, VolumeTexture>();
        private static readonly Dictionary<(byte, byte, uint, uint, uint, byte), int> MatcapIds = new Dictionary<(byte, byte, uint, uint, uint, byte), int>();
        private static readonly Dictionary<(byte, uint, int, int), int> OverlayIds = new Dictionary<(byte, uint, int, int), int>();
        private static readonly Dictionary<(string, uint), int> DetailIds = new Dictionary<(string, uint), int>();
        private static readonly Dictionary<uint, int> BlobIds = new Dictionary<uint, int>();
        private static readonly Dictionary<int, int> PictureIds = new Dictionary<int, int>();

        static SlingshotPhysicsMatcaps()
        {
            float wx = SlingshotPhysicsVolume.LightX, wy = SlingshotPhysicsVolume.LightY, wz = SlingshotPhysicsVolume.LightZ;
            float c = SlingshotPhysicsVolume.Cos, s = SlingshotPhysicsVolume.Sin;
            LX = wx;
            LY = (wy * c) + (wz * s);
            LZ = (wy * s) - (wz * c);
            float hx = LX, hy = LY, hz = LZ + 1f, hl = (float)Math.Sqrt((hx * hx) + (hy * hy) + (hz * hz));
            HX = hx / hl;
            HY = hy / hl;
            HZ = hz / hl;
            float l2 = (float)Math.Sqrt((LX * LX) + (LY * LY));
            L2X = LX / l2;
            L2Y = LY / l2;
        }

        // ---- The registry: stable ids by key ----

        /// <summary>The picture with this id (from <see cref="VolumeCommand.Texture"/>).</summary>
        public static VolumeTexture Get(int id)
        {
            lock (Gate)
            {
                return ById[id];
            }
        }

        /// <summary>Whether an id names a picture made or asked for so far.</summary>
        public static bool Has(int id)
        {
            lock (Gate)
            {
                return ById.ContainsKey(id);
            }
        }

        /// <summary>A key's stable id: its FNV-1a hash, positive (the same key, the same id on every run).</summary>
        public static int IdOf(string key)
        {
            uint hash = 2166136261u;
            for (int i = 0; i < key.Length; i++)
            {
                hash = (hash ^ key[i]) * 16777619u;
            }

            return (int)(hash & 0x7FFFFFFFu);
        }

        private static int Register(string key, int width, int height, Func<int, int, byte[]>? render, bool repeat, int picture)
        {
            int id = IdOf(key);
            if (ById.TryGetValue(id, out VolumeTexture? known))
            {
                if (!string.Equals(known.Key, key, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException("Two volume pictures share an id: " + known.Key + " and " + key);
                }

                return id;
            }

            ById[id] = new VolumeTexture(id, key, width, height, render, repeat, picture);
            return id;
        }

        private static uint Pack(Rgba c) => ((uint)c.R << 16) | ((uint)c.G << 8) | c.B;

        public static string Hex(Rgba c) => c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2");

        /// <summary>A family's light picture over one albedo (<c>mc/&lt;family&gt;/&lt;hex&gt;</c>).</summary>
        public static int Matcap(VolumeFamily family, Rgba albedo) => Matcap(family, family, albedo, albedo, albedo, 1);

        /// <summary>
        /// A family's light picture over the side's, the top's and the foot's albedos side by side (tiles 0, 1 and 2); the top's
        /// tile may take another family (moss over stone). One tile when all three are the same.
        /// </summary>
        public static int Matcap(VolumeFamily family, VolumeFamily topFamily, Rgba side, Rgba top, Rgba foot) =>
            family == topFamily && side.Equals(top) && side.Equals(foot) ? Matcap(family, family, side, side, side, 1) : Matcap(family, topFamily, side, top, foot, 3);

        private static int Matcap(VolumeFamily family, VolumeFamily topFamily, Rgba side, Rgba top, Rgba foot, byte tiles)
        {
            var look = ((byte)family, (byte)topFamily, Pack(side), Pack(top), Pack(foot), tiles);
            lock (Gate)
            {
                if (MatcapIds.TryGetValue(look, out int id))
                {
                    return id;
                }

                id = MakeMatcap(family, topFamily, side, top, foot, tiles);
                MatcapIds[look] = id;
                return id;
            }
        }

        // The makers run only when a picture is first asked for: the closures they build are never made on a lookup.
        private static int MakeMatcap(VolumeFamily family, VolumeFamily topFamily, Rgba side, Rgba top, Rgba foot, byte tiles)
        {
            string key = "mc/" + family + (topFamily != family ? "+" + topFamily : string.Empty) + "/" + Hex(side) + (tiles > 1 ? "/" + Hex(top) + "/" + Hex(foot) : string.Empty);
            VolumeFamily[] families = { family, topFamily, family };
            Rgba[] albedos = { side, top, foot };
            int size = TileSize(family, topFamily);
            return Register(key, size * tiles, size, (w, h) => MatcapPixels(families, albedos, tiles, w, h), false, -1);
        }

        /// <summary>
        /// A light picture's edge (<c>edge/…</c>, the same tiles as <see cref="Matcap(VolumeFamily, VolumeFamily, Rgba, Rgba, Rgba)"/>):
        /// looked up by the silhouette's direction on the page, at its rim (radius 1) the surface's own shaded colour there a little
        /// darker (×<see cref="EdgeLit"/> toward the light, slightly less saturated, ×<see cref="EdgeAway"/> away from it; the
        /// owner's reference: −5 to −12 L*, never a dark outline), and inside (radius 0.8) a light rim (+<see cref="EdgeCatch"/>) on
        /// the lit side, the shaded colour itself on the other.
        /// </summary>
        public static int Edge(VolumeFamily family, VolumeFamily topFamily, Rgba side, Rgba top, Rgba foot, int tiles)
        {
            var look = ((byte)family, (byte)topFamily, Pack(side), Pack(top), Pack(foot), (byte)(tiles | 0x80));
            lock (Gate)
            {
                if (MatcapIds.TryGetValue(look, out int id))
                {
                    return id;
                }

                id = MakeEdge(family, topFamily, side, top, foot, tiles);
                MatcapIds[look] = id;
                return id;
            }
        }

        // Its own method: the closure is made only on a miss (a lookup allocates nothing).
        private static int MakeEdge(VolumeFamily family, VolumeFamily topFamily, Rgba side, Rgba top, Rgba foot, int tiles)
        {
            string key = "edge/" + family + (topFamily != family ? "+" + topFamily : string.Empty) + "/" + Hex(side) + (tiles > 1 ? "/" + Hex(top) + "/" + Hex(foot) : string.Empty);
            VolumeFamily[] families = { family, topFamily, family };
            Rgba[] albedos = { side, top, foot };
            return Register(key, MatteSize * tiles, MatteSize, (w, h) => EdgePixels(families, albedos, tiles, w, h), false, -1);
        }

        /// <summary>The edge's multipliers of the shaded rim: toward the light, away from it, and the light rim just inside on the lit side.</summary>
        public const float EdgeLit = 0.94f, EdgeAway = 0.92f, EdgeCatch = 0.07f;

        /// <summary>The share of a silhouette's run that turns toward the light, by its outward direction on the page (0 away, 1 toward).</summary>
        public static float EdgeLitShare(float du, float dv) => Smooth(-0.35f, 0.35f, (du * L2X) + (dv * L2Y));

        /// <summary>A light picture's tile size: the glossy families' 128 texels, the others' 64.</summary>
        public static int TileSize(VolumeFamily family, VolumeFamily other) =>
            VolumeFamilyLight.Of(family).Glossy || VolumeFamilyLight.Of(other).Glossy ? GlossySize : MatteSize;

        /// <summary>
        /// The light laid over one of the owner's pictures on a surface of a family, looked up as a matcap: its multiplier
        /// compressed to m' = 1 + c·(m − 1) (<paramref name="compress"/> c: 0.35 on a label, 0.55 on a lid, so the picture keeps its
        /// colours), a darker one a deep tone of <paramref name="deep"/>'s, a lighter one white, the family's highlights at
        /// <paramref name="gloss"/> of their strength (at most half), and with <paramref name="vignette"/> a warm dome toward its
        /// rim (×0.88).
        /// </summary>
        public static int Overlay(VolumeFamily family, Rgba deep, float compress, float gloss, bool vignette)
        {
            int c = (int)Math.Round(compress * 100f), g = (int)Math.Round(gloss * 100f) | (vignette ? 1 << 16 : 0);
            var look = ((byte)family, Pack(deep), c, g);
            lock (Gate)
            {
                if (OverlayIds.TryGetValue(look, out int id))
                {
                    return id;
                }

                id = MakeOverlay(family, deep, compress, gloss, vignette, c, g);
                OverlayIds[look] = id;
                return id;
            }
        }

        private static int MakeOverlay(VolumeFamily family, Rgba deep, float compress, float gloss, bool vignette, int c, int g)
        {
            string key = "ov/" + family + "/" + Hex(deep) + "/" + c + "/" + (g & 0xFFFF) + (vignette ? "/dome" : string.Empty);
            VolumeFamilyLight light = VolumeFamilyLight.Of(family);
            return Register(key, GlossySize, GlossySize, (w, h) => OverlayPixels(light, deep, compress, gloss, vignette, w, h), false, -1);
        }

        /// <summary>A detail picture of a kind (pits, flecks, pores, grain, moss, fruit, strands) over an albedo, repeating in surface cells.</summary>
        public static int Detail(string name, Rgba albedo)
        {
            var look = (name, Pack(albedo));
            lock (Gate)
            {
                if (DetailIds.TryGetValue(look, out int id))
                {
                    return id;
                }

                id = MakeDetail(name, albedo);
                DetailIds[look] = id;
                return id;
            }
        }

        private static int MakeDetail(string name, Rgba albedo) =>
            Register("detail/" + name + "/" + Hex(albedo), DetailSize, DetailSize, (w, h) => DetailPixels(name, albedo, w, h), true, -1);

        /// <summary>A form's own picture (<see cref="VolumeSheet"/>) or the forms' glints: made once, by a key of its own.</summary>
        internal static int Sheet(string key, int width, int height, Func<int, int, byte[]> render)
        {
            lock (Gate)
            {
                return Register(key, width, height, render, false, -1);
            }
        }

        /// <summary>The soft shadow blob in a colour: dark to about two thirds of its radius, then a soft penumbra to nothing.</summary>
        public static int Blob(Rgba color)
        {
            uint packed = Pack(color);
            lock (Gate)
            {
                if (BlobIds.TryGetValue(packed, out int id))
                {
                    return id;
                }

                id = MakeBlob(color);
                BlobIds[packed] = id;
                return id;
            }
        }

        private static int MakeBlob(Rgba color) => Register("shadow/blob/" + Hex(color), 64, 64, (w, h) => BlobPixels(color, w, h), false, -1);

        /// <summary>One of the owner's pictures (the skins' id; the page resolves it).</summary>
        public static int Picture(int picture)
        {
            lock (Gate)
            {
                if (PictureIds.TryGetValue(picture, out int id))
                {
                    return id;
                }

                id = Register("pic/" + picture, 0, 0, null, false, picture);
                PictureIds[picture] = id;
                return id;
            }
        }

        /// <summary>The light picture of broken glass chips (<see cref="VolumeFamily.Shard"/>): iridescent pastels by facing.</summary>
        public static int Shard() => Matcap(VolumeFamily.Shard, C.MinigameShardLilac);

        /// <summary>
        /// The light picture of a broken jar's big pieces: its own glass (<paramref name="glass"/>, the jam's colour through it)
        /// with at most a quarter of the pastels by facing, so a red jar's pieces stay red.
        /// </summary>
        public static int Shard(Rgba glass) => Matcap(VolumeFamily.Shard, glass.WithAlpha(1f));

        // ---- The light ----

        /// <summary>The matcap texel (u, v of one tile, 0–1) of a view normal: u = 0.5 + 0.48·nx, v = 0.5 − 0.48·ny.</summary>
        public static void Texel(float nx, float ny, out float u, out float v)
        {
            u = 0.5f + (Disc * nx);
            v = 0.5f - (Disc * ny);
        }

        /// <summary>The view normal of a matcap texel (u, v of its tile, 0–1), on the rim outside its disc.</summary>
        public static void TexelNormal(float u, float v, out float nx, out float ny, out float nz)
        {
            nx = (u - 0.5f) / Disc;
            ny = (0.5f - v) / Disc;
            float d = (nx * nx) + (ny * ny);
            if (d >= 1f)
            {
                float l = (float)Math.Sqrt(d);
                nx /= l;
                ny /= l;
                nz = 0f;
                return;
            }

            nz = (float)Math.Sqrt(1f - d);
        }

        /// <summary>
        /// The colour (sRGB 0–1) of an albedo lit through a family at the view normal (nx, ny, nz): see the class's notes; the
        /// shard family takes its albedo from its pastels by facing instead.
        /// </summary>
        public static void Shade(VolumeFamily family, float ar, float ag, float ab, float nx, float ny, float nz, out float r, out float g, out float b)
        {
            VolumeFamilyLight f = VolumeFamilyLight.Of(family);
            if (family == VolumeFamily.Shard)
            {
                // The chips' own lilac takes the pastels whole; a jar's glass keeps its colour with a quarter of them.
                Rgba lilac = C.MinigameShardLilac;
                bool chips = B8(ar) == lilac.R && B8(ag) == lilac.G && B8(ab) == lilac.B;
                Pastel(nx, ny, nz, out float pr, out float pg, out float pb);
                float k = chips ? 1f : 0.25f;
                ar += (pr - ar) * k;
                ag += (pg - ag) * k;
                ab += (pb - ab) * k;
            }

            float ndl = (nx * LX) + (ny * LY) + (nz * LZ);
            float m = (f.Ka * (0.8f + (0.2f * ny))) + (f.Kd * Math.Max(0f, ndl));
            float core = 0f;
            if (f.Core > 0f)
            {
                core = f.Core * (float)Math.Exp(-Sq((ndl - 0.12f) / 0.14f)) * Smooth(0.05f, 0.35f, nz);
                m *= 1f - core;
            }

            r = ar * m;
            g = ag * m;
            b = ab * m;
            float w = Clamp01((ndl + 0.35f) / 1.35f);
            ToHsv(Math.Max(0f, r), Math.Max(0f, g), Math.Max(0f, b), out float h, out float s, out float v);
            float hue = f.ShadeHue * (1f - w), sat = (f.ShadeSat * (1f - w)) + (core > 0f ? 0.12f * core / f.Core : 0f);
            float edge = Smooth(0.35f, 0f, nz);
            if (f.Rim < 0f)
            {
                // A darker ring of its own hue toward the silhouette.
                v *= 1f + (f.Rim * edge);
                sat += 0.1f * edge * Math.Min(1f, -f.Rim * 10f);
            }
            else if (f.Rim > 0f)
            {
                // A light rim on the side away from the light: brighter, less saturated, its hue turned a little.
                float rim = edge * Smooth(0.2f, -0.1f, ndl);
                v *= 1f + (0.25f * f.Rim * rim);
                s *= 1f - (0.4f * rim * Math.Min(1f, f.Rim * 2f));
                hue -= 26f * rim * Math.Min(1f, f.Rim * 2f);
            }

            if (f.Glow > 0f)
            {
                // Translucent: where the body turns down and away the light comes through it, lighter and of a neighbour hue.
                float glow = Smooth(-0.3f, -0.6f, ny) * Smooth(0.5f, 0.2f, nz) * f.Glow;
                v *= 1f + (0.12f * glow);
                hue -= 25f * glow;
            }

            if (f.Catch > 0f)
            {
                // The highlight line a lit bevel catches.
                float bevel = Smooth(0.25f, 0.4f, nz) * Smooth(0.85f, 0.7f, nz);
                v = Math.Min(1f, v * (1f + (f.Catch * bevel * Smooth(0.75f, 0.85f, ndl))));
            }

            if (s > 0.02f)
            {
                s = Clamp01(s + sat);
                h += hue;
            }

            FromHsv(h, s, v, out r, out g, out b);
            if (f.WarmLit > 0f)
            {
                Rgba warm = C.MinigameStoneWarm;
                float t = f.WarmLit * w;
                r += ((warm.R / 255f) - r) * t;
                g += ((warm.G / 255f) - g) * t;
                b += ((warm.B / 255f) - b) * t;
            }

            if (f.CoolShade > 0f)
            {
                Rgba cool = f.Cool;
                float t = f.CoolShade * (1f - w);
                r += ((cool.R / 255f) - r) * t;
                g += ((cool.G / 255f) - g) * t;
                b += ((cool.B / 255f) - b) * t;
            }

            Rgba skyColor = C.MinigameSky;
            float sky = f.SkyTint * Math.Max(0f, ny);
            r += ((skyColor.R / 255f) - r) * sky;
            g += ((skyColor.G / 255f) - g) * sky;
            b += ((skyColor.B / 255f) - b) * sky;

            float white = Highlight(f, nx, ny, nz);
            if (f.Metal > 0f)
            {
                float band = Smooth(0.62f, 0.4f, Math.Abs(ny));
                float dark = (float)Math.Exp(-Sq((nx - 0.12f) / 0.16f)) * band, second = (float)Math.Exp(-Sq((nx - 0.65f) / 0.1f)) * band;
                float mul = (1f - (0.32f * dark)) * (1f + (0.1f * second));
                r *= mul;
                g *= mul;
                b *= mul;
                white += f.Metal * band * ((0.75f * (float)Math.Exp(-Sq((nx + 0.42f) / 0.07f))) + (0.25f * (float)Math.Exp(-Sq((nx + 0.42f) / 0.2f))));
            }

            white = Clamp01(white);
            r = SoftClip(r + ((1f - r) * white));
            g = SoftClip(g + ((1f - g) * white));
            b = SoftClip(b + ((1f - b) * white));
            Floor(ref r, ref g, ref b);
            if (f.MinSat > 0f && white < 0.3f)
            {
                ToHsv(r, g, b, out float fh, out float fs, out float fv);
                if (fs < f.MinSat)
                {
                    // Toward the albedo's own hue (its cool blue-grey), never a turn of hue that would pass through grey.
                    ToHsv(ar, ag, ab, out float ah, out float asat, out _);
                    FromHsv(asat > 0.01f ? ah : 220f, f.MinSat, fv, out r, out g, out b);
                }
            }
        }

        /// <summary>The share of white a family's highlights lay at a view normal: the vertical streak, the shoulder band, the hot spot, the sheen, the apple's blob.</summary>
        public static float Highlight(VolumeFamilyLight f, float nx, float ny, float nz)
        {
            float nh = Math.Max(0f, (nx * HX) + (ny * HY) + (nz * HZ));
            float white = (f.Hot * (float)Math.Pow(nh, f.HotPow)) + (f.Sheen * (float)Math.Pow(nh, f.SheenPow));
            if (f.Streak > 0f)
            {
                // The tall softbox's reflection: upright on a standing body, none along a lying one (it fades where |ny| grows).
                float fade = (1f - Smooth(0.55f, 0.75f, Math.Abs(ny))) * Smooth(0.05f, 0.3f, nz);
                white += fade * ((f.Streak * (float)Math.Exp(-Sq((nx - f.StreakX) / f.StreakW))) + (f.StreakBroad * (float)Math.Exp(-Sq((nx - f.StreakX) / 0.22f))));
            }

            if (f.Shoulder > 0f)
            {
                white += f.Shoulder * (float)Math.Exp(-Sq((ny - 0.66f) / 0.11f)) * Smooth(0.45f, -0.25f, nx) * Smooth(0.05f, 0.3f, nz);
            }

            if (f.Blob > 0f)
            {
                white += f.Blob * (float)Math.Exp(-(Sq(nx - (HX * 0.9f)) + Sq(ny - (HY * 0.9f))) / Sq(0.2f));
            }

            return white;
        }

        /// <summary>A broken glass's pastel by facing: sky blue, lilac and pink round the normal's turn.</summary>
        private static void Pastel(float nx, float ny, float nz, out float r, out float g, out float b)
        {
            Rgba a = C.MinigameShardBlue, m = C.MinigameShardLilac, z = C.MinigameShardPink;
            float t = Clamp01(0.5f + (0.45f * nx) - (0.35f * ny) + (0.15f * (1f - nz)));
            if (t < 0.5f)
            {
                float k = t * 2f;
                r = ((a.R + ((m.R - a.R) * k)) / 255f);
                g = ((a.G + ((m.G - a.G) * k)) / 255f);
                b = ((a.B + ((m.B - a.B) * k)) / 255f);
                return;
            }

            float q = (t - 0.5f) * 2f;
            r = (m.R + ((z.R - m.R) * q)) / 255f;
            g = (m.G + ((z.G - m.G) * q)) / 255f;
            b = (m.B + ((z.B - m.B) * q)) / 255f;
        }

        /// <summary>The colour of an albedo lit through a family at a view normal, as a colour.</summary>
        public static Rgba Lit(VolumeFamily family, Rgba albedo, float nx, float ny, float nz)
        {
            Shade(family, albedo.R / 255f, albedo.G / 255f, albedo.B / 255f, nx, ny, nz, out float r, out float g, out float b);
            return new Rgba(B8(r), B8(g), B8(b), albedo.A);
        }

        // ---- The pictures ----

        private static byte[] MatcapPixels(VolumeFamily[] families, Rgba[] albedos, int tiles, int w, int h)
        {
            var rgba = new byte[w * h * 4];
            int tile = w / tiles;
            for (int t = 0; t < tiles; t++)
            {
                float ar = albedos[t].R / 255f, ag = albedos[t].G / 255f, ab = albedos[t].B / 255f;
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < tile; x++)
                    {
                        TexelNormal((x + 0.5f) / tile, (y + 0.5f) / h, out float nx, out float ny, out float nz);
                        Shade(families[t], ar, ag, ab, nx, ny, nz, out float r, out float g, out float b);
                        int at = ((y * w) + (t * tile) + x) * 4;
                        rgba[at] = B8(r);
                        rgba[at + 1] = B8(g);
                        rgba[at + 2] = B8(b);
                        rgba[at + 3] = 255;
                    }
                }
            }

            return rgba;
        }

        private static byte[] EdgePixels(VolumeFamily[] families, Rgba[] albedos, int tiles, int w, int h)
        {
            var rgba = new byte[w * h * 4];
            int tile = w / tiles;
            for (int t = 0; t < tiles; t++)
            {
                float ar = albedos[t].R / 255f, ag = albedos[t].G / 255f, ab = albedos[t].B / 255f;
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < tile; x++)
                    {
                        float nx = (((x + 0.5f) / tile) - 0.5f) / Disc, ny = (0.5f - ((y + 0.5f) / h)) / Disc;
                        float rho = (float)Math.Sqrt((nx * nx) + (ny * ny));
                        if (rho > 1e-4f)
                        {
                            nx /= rho;
                            ny /= rho;
                        }

                        // The shaded colour at the rim in this direction (grazing: the normal on the page plane).
                        Shade(families[t], ar, ag, ab, nx, ny, 0f, out float r, out float g, out float b);
                        float lit = Smooth(-0.35f, 0.35f, (nx * L2X) + (ny * L2Y));
                        float edge = EdgeAway + ((EdgeLit - EdgeAway) * lit), inner = 1f + (EdgeCatch * lit);
                        float mul = inner + ((edge - inner) * Smooth(0.8f, 0.95f, rho));
                        ToHsv(Clamp01(r * mul), Clamp01(g * mul), Clamp01(b * mul), out float hh, out float ss, out float vv);
                        FromHsv(hh, ss * (1f - (0.12f * lit * Smooth(0.8f, 0.95f, rho))), vv, out r, out g, out b);
                        int at = ((y * w) + (t * tile) + x) * 4;
                        rgba[at] = B8(r);
                        rgba[at + 1] = B8(g);
                        rgba[at + 2] = B8(b);
                        rgba[at + 3] = 255;
                    }
                }
            }

            return rgba;
        }

        private static byte[] OverlayPixels(VolumeFamilyLight f, Rgba deep, float compress, float gloss, bool vignette, int w, int h)
        {
            var rgba = new byte[w * h * 4];
            float front = (f.Ka * 0.8f) + (f.Kd * Math.Max(0f, LZ));
            float dr = deep.R / 255f, dg = deep.G / 255f, db = deep.B / 255f;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    TexelNormal((x + 0.5f) / w, (y + 0.5f) / h, out float nx, out float ny, out float nz);
                    float ndl = (nx * LX) + (ny * LY) + (nz * LZ);
                    float m = ((f.Ka * (0.8f + (0.2f * ny))) + (f.Kd * Math.Max(0f, ndl))) / front;
                    m = 1f + (compress * (m - 1f));
                    if (vignette)
                    {
                        m *= 1f - (0.12f * Smooth(0.6f, 0.05f, nz));
                    }

                    float cr, cg, cb, a;
                    if (m < 1f)
                    {
                        (cr, cg, cb, a) = (dr, dg, db, Clamp01((1f - m) / 0.85f));
                    }
                    else
                    {
                        (cr, cg, cb, a) = (1f, 1f, 1f, Clamp01((m - 1f) * 0.9f));
                    }

                    float white = Clamp01(Highlight(f, nx, ny, nz) * Math.Min(0.5f, gloss));
                    float outA = white + (a * (1f - white));
                    if (outA > 1e-4f)
                    {
                        cr = (white + (cr * a * (1f - white))) / outA;
                        cg = (white + (cg * a * (1f - white))) / outA;
                        cb = (white + (cb * a * (1f - white))) / outA;
                    }

                    int at = ((y * w) + x) * 4;
                    rgba[at] = B8(cr);
                    rgba[at + 1] = B8(cg);
                    rgba[at + 2] = B8(cb);
                    rgba[at + 3] = B8(outA);
                }
            }

            return rgba;
        }

        private static byte[] BlobPixels(Rgba color, int w, int h)
        {
            var rgba = new byte[w * h * 4];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = ((x + 0.5f) / w * 2f) - 1f, dy = ((y + 0.5f) / h * 2f) - 1f, r = (float)Math.Sqrt((dx * dx) + (dy * dy));
                    float a = Smooth(1f, 0.66f, r);
                    a = (float)Math.Pow(a, 1.3) * (1f - (0.15f * Smooth(0.66f, 0f, r)));
                    int at = ((y * w) + x) * 4;
                    rgba[at] = color.R;
                    rgba[at + 1] = color.G;
                    rgba[at + 2] = color.B;
                    rgba[at + 3] = B8(a);
                }
            }

            return rgba;
        }

        // ---- Detail pictures (straight alpha, repeating; light marks white-ish, dark marks the albedo's deep tone) ----

        private static uint Hash(uint x)
        {
            x ^= x >> 16;
            x *= 0x7FEB352Du;
            x ^= x >> 15;
            x *= 0x846CA68Bu;
            x ^= x >> 16;
            return x;
        }

        private static float Rand(uint seed, uint i) => (Hash((seed * 0x9E3779B1u) + (i * 0x85EBCA77u) + 1u) & 0xFFFFFF) / 16777216f;

        /// <summary>Light (positive) and dark (negative) laid over a surface, wrapping at its edges.</summary>
        private sealed class Layer
        {
            public readonly float[] Value;
            public readonly int W, H;

            public Layer(int w, int h)
            {
                W = w;
                H = h;
                Value = new float[w * h];
            }

            public void Add(int x, int y, float v)
            {
                x = ((x % W) + W) % W;
                y = ((y % H) + H) % H;
                Value[(y * W) + x] += v;
            }

            /// <summary>
            /// A dent (the owner's reference: dark pits, never raised drops): an oval with a dark inside, its wall toward the
            /// viewer's side of the light (its upper left, in the shade) darker still, and only a thin lit lip on the far wall
            /// (its lower right, facing the upper-left light); its mean 8–12 L* below the face.
            /// </summary>
            public void Pit(float cx, float cy, float rx, float ry, float turn, float depth)
            {
                float c = (float)Math.Cos(turn), s = (float)Math.Sin(turn), reach = Math.Max(rx, ry) + 2f;
                for (int y = (int)Math.Floor(cy - reach); y <= (int)(cy + reach); y++)
                {
                    for (int x = (int)Math.Floor(cx - reach); x <= (int)(cx + reach); x++)
                    {
                        float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
                        float a = ((dx * c) + (dy * s)) / rx, b = ((-dx * s) + (dy * c)) / ry;
                        float d = (float)Math.Sqrt((a * a) + (b * b));
                        if (d > 1.15f)
                        {
                            continue;
                        }

                        float cover = Smooth(1.12f, 0.9f, d);
                        float gx = dx / Math.Max(1f, rx), gy = dy / Math.Max(1f, ry), gl = (float)Math.Sqrt((gx * gx) + (gy * gy));
                        if (gl > 1e-4f)
                        {
                            gx /= gl;
                            gy /= gl;
                        }

                        // The texture's y runs down: the light comes from (L2X, −L2Y) on it.
                        float facing = (gy * L2Y) - (gx * L2X);
                        float inside = -0.35f * Smooth(1f, 0.55f, d);
                        float wall = facing > 0f ? 0.6f * facing * Smooth(0.62f, 0.85f, d) * Smooth(1.1f, 0.95f, d) : 1.4f * facing * Smooth(0.15f, 0.7f, d);
                        Add(x, y, depth * cover * (inside + wall));
                    }
                }
            }

            /// <summary>A soft mottle over the whole surface (2–3 octaves of value noise repeating with the picture), ±<paramref name="amount"/>.</summary>
            public void Mottle(uint seed, float amount)
            {
                float[] o1 = Lattice(seed, 4), o2 = Lattice(seed + 17u, 8), o3 = Lattice(seed + 41u, 16);
                for (int y = 0; y < H; y++)
                {
                    for (int x = 0; x < W; x++)
                    {
                        float u = (float)x / W, v = (float)y / H;
                        float m = (0.55f * Noise(o1, 4, u, v)) + (0.3f * Noise(o2, 8, u, v)) + (0.15f * Noise(o3, 16, u, v));
                        Value[(y * W) + x] += amount * m;
                    }
                }
            }

            public static float[] Lattice(uint seed, int n)
            {
                var values = new float[n * n];
                for (int i = 0; i < values.Length; i++)
                {
                    values[i] = (Rand(seed, (uint)(5000 + i)) * 2f) - 1f;
                }

                return values;
            }

            /// <summary>Smooth value noise on an n×n lattice that wraps (u, v in 0–1).</summary>
            public static float Noise(float[] lattice, int n, float u, float v)
            {
                float x = u * n, y = v * n;
                int x0 = (int)Math.Floor(x), y0 = (int)Math.Floor(y);
                float tx = x - x0, ty = y - y0;
                tx = tx * tx * (3f - (2f * tx));
                ty = ty * ty * (3f - (2f * ty));
                int xa = ((x0 % n) + n) % n, xb = (xa + 1) % n, ya = ((y0 % n) + n) % n, yb = (ya + 1) % n;
                float a = lattice[(ya * n) + xa], b = lattice[(ya * n) + xb], c = lattice[(yb * n) + xa], d = lattice[(yb * n) + xb];
                float top = a + ((b - a) * tx), bottom = c + ((d - c) * tx);
                return top + ((bottom - top) * ty);
            }

            public void Dot(float cx, float cy, float r, float v)
            {
                for (int y = (int)Math.Floor(cy - r - 1); y <= (int)(cy + r + 1); y++)
                {
                    for (int x = (int)Math.Floor(cx - r - 1); x <= (int)(cx + r + 1); x++)
                    {
                        float dx = x + 0.5f - cx, dy = y + 0.5f - cy, d = (float)Math.Sqrt((dx * dx) + (dy * dy));
                        Add(x, y, v * Smooth(r + 0.6f, r - 0.6f, d));
                    }
                }
            }

            public byte[] Pixels(Rgba albedo, float lightGain, float darkGain)
            {
                ToHsv(albedo.R / 255f, albedo.G / 255f, albedo.B / 255f, out float h, out float s, out float v);
                FromHsv(h, s > 0.03f ? 1f : s, 0.3f, out float dr, out float dg, out float db);
                FromHsv(h, s * 0.5f, 1f, out float lr, out float lg, out float lb);
                var rgba = new byte[W * H * 4];
                for (int i = 0; i < W * H; i++)
                {
                    float x = Value[i];
                    int at = i * 4;
                    if (x >= 0f)
                    {
                        rgba[at] = B8(lr);
                        rgba[at + 1] = B8(lg);
                        rgba[at + 2] = B8(lb);
                        rgba[at + 3] = B8(Math.Min(0.8f, x * lightGain));
                    }
                    else
                    {
                        rgba[at] = B8(dr);
                        rgba[at + 1] = B8(dg);
                        rgba[at + 2] = B8(db);
                        rgba[at + 3] = B8(Math.Min(0.8f, -x * darkGain));
                    }
                }

                return rgba;
            }
        }

        private static byte[] DetailPixels(string name, Rgba albedo, int w, int h)
        {
            var layer = new Layer(w, h);
            uint seed = (uint)IdOf(name) ^ Pack(albedo);
            switch (name)
            {
                case "pits":
                {
                    // A soft mottle (±3 L*), then 10 dents a cell² (0.05–0.12 cells across, ovals turned at random), a few small.
                    layer.Mottle(seed, 0.11f);
                    int count = (int)(10f * DetailCells * DetailCells);
                    for (uint i = 0; i < count; i++)
                    {
                        float size = (Rand(seed, (i * 5) + 9) < 0.35f ? 2f : 3f) + (Rand(seed, i * 5) * 4.5f);
                        layer.Pit(Rand(seed, (i * 5) + 1) * w, Rand(seed, (i * 5) + 2) * h, size, size * (0.6f + (0.35f * Rand(seed, (i * 5) + 3))), Rand(seed, (i * 5) + 4) * 3.14f, 0.55f);
                    }

                    break;
                }

                case "flecks":
                {
                    // Grey stones: a soft mottle, a few small pits (half the stone's) and flecks of ±6 L*, one each 150 texels².
                    layer.Mottle(seed, 0.1f);
                    int count = (int)(3f * DetailCells * DetailCells);
                    for (uint i = 0; i < count; i++)
                    {
                        float size = 2.5f + (Rand(seed, i * 5) * 3f);
                        layer.Pit(Rand(seed, (i * 5) + 1) * w, Rand(seed, (i * 5) + 2) * h, size, size * 0.75f, Rand(seed, (i * 5) + 4) * 3.14f, 0.45f);
                    }

                    for (uint i = 0; i < (uint)(w * h / 150); i++)
                    {
                        layer.Dot(Rand(seed, (i * 3) + 9001) * w, Rand(seed, (i * 3) + 9002) * h, 0.6f + Rand(seed, (i * 3) + 9003), Rand(seed, i + 7777) < 0.5f ? 0.16f : -0.16f);
                    }

                    break;
                }

                case "pores":
                {
                    // Clay: a soft mottle, pores of 2–4 texels (±6 L*), one each 250 texels², and a few chips.
                    layer.Mottle(seed, 0.12f);
                    for (uint i = 0; i < (uint)(w * h / 250); i++)
                    {
                        float r = 0.8f + (Rand(seed, i * 3) * 1.2f);
                        float x = Rand(seed, (i * 3) + 1) * w, y = Rand(seed, (i * 3) + 2) * h;
                        layer.Dot(x, y, r, -0.12f);
                        layer.Dot(x + 0.9f, y + 0.9f, r * 0.8f, 0.07f);
                    }

                    int chips = (int)(2f * DetailCells * DetailCells);
                    for (uint i = 0; i < chips; i++)
                    {
                        float size = 3f + (Rand(seed, (i * 7) + 50) * 3f);
                        layer.Pit(Rand(seed, (i * 7) + 51) * w, Rand(seed, (i * 7) + 52) * h, size, size * 0.7f, Rand(seed, (i * 7) + 53) * 3.14f, 0.4f);
                    }

                    break;
                }

                case "grain":
                    Grain(layer, seed);
                    break;

                case "moss":
                    Moss(layer, seed);
                    break;

                case "fruit":
                {
                    // An apple's skin: small lighter flecks.
                    for (uint i = 0; i < (uint)(w * h / 110); i++)
                    {
                        layer.Dot(Rand(seed, (i * 3) + 1) * w, Rand(seed, (i * 3) + 2) * h, 0.8f + (Rand(seed, i * 3) * 0.6f), 0.13f);
                    }

                    break;
                }

                case "strands":
                    Strands(layer, seed);
                    break;
            }

            return name switch
            {
                "grain" => layer.Pixels(albedo, 1.3f, 1.3f),
                "moss" => layer.Pixels(albedo, 1.2f, 1.1f),
                _ => layer.Pixels(albedo, 1.0f, 1.0f),
            };
        }

        /// <summary>
        /// Wood grain along the surface's length (s): soft streaks 2–4 texels wide and 8–14 apart, lighter and darker by 3–5 L*,
        /// wavy by 1–3 texels, bent round a knot (an oval of rings) now and then.
        /// </summary>
        private static void Grain(Layer layer, uint seed)
        {
            int w = layer.W, h = layer.H;
            var rows = new float[h + 1];
            for (int i = 0; i <= h; i++)
            {
                rows[i] = (Rand(seed, (uint)(100 + i)) * 2f) - 1f;
            }

            const int knots = 2;
            var kx = new float[knots];
            var ky = new float[knots];
            for (int k = 0; k < knots; k++)
            {
                kx[k] = Rand(seed, (uint)(1 + (k * 2))) * w;
                ky[k] = Rand(seed, (uint)(2 + (k * 2))) * h;
            }

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float fx = x / (float)w * 6.2831853f;
                    float bend = 0f, ring = 0f;
                    for (int k = 0; k < knots; k++)
                    {
                        float kdx = Wrap(x - kx[k], w), kdy = Wrap(y - ky[k], h);
                        float kd = (float)Math.Sqrt((kdx * kdx / 5f) + (kdy * kdy));
                        bend += 9f * (float)Math.Exp(-kd * kd / 450f) * Math.Sign(kdy);

                        // A knot: a small dark oval core the grain bends round, its rings only a whisper (never a drawn "O").
                        float core = (float)Math.Sqrt((kdx * kdx / 2.2f) + (kdy * kdy));
                        ring -= 0.16f * Smooth(3.2f, 1.2f, core);
                        if (kd < 13f)
                        {
                            ring += 0.035f * (float)Math.Sin(kd * 1.15f) * Smooth(13f, 4f, kd);
                        }
                    }

                    float yy = y + (1.6f * (float)Math.Sin(fx + (y * 0.031f))) + (0.8f * (float)Math.Sin((fx * 3f) + 1.3f)) + bend;
                    float cellY = yy / 5.5f;
                    int i0 = (int)Math.Floor(cellY);
                    float t = cellY - i0;
                    t = t * t * (3f - (2f * t));
                    float a = rows[((i0 % h) + h) % h], b = rows[(((i0 + 1) % h) + h) % h];
                    float v = 0.075f * (a + ((b - a) * t));
                    v += 0.035f * (float)Math.Sin(yy * 6.2831853f / 11f);
                    layer.Value[(y * w) + x] = v + ring;
                }
            }
        }

        /// <summary>
        /// Moss (the owner's reference): a bumpy height of soft clumps (four octaves of value noise, the coarsest about 30 texels
        /// across, the finest tufts 4), lit as a relief from the upper left (each clump's upper left light, its lower right in
        /// shade), its low hollows darker between the clumps, and a few thin lighter strands; never round blotches or dots.
        /// </summary>
        private static void Moss(Layer layer, uint seed)
        {
            int w = layer.W, h = layer.H;
            float[] o1 = Layer.Lattice(seed, 8), o2 = Layer.Lattice(seed + 5u, 16), o3 = Layer.Lattice(seed + 11u, 32), o4 = Layer.Lattice(seed + 23u, 64);
            var height = new float[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = (float)x / w, v = (float)y / h;
                    height[(y * w) + x] = (0.45f * Layer.Noise(o1, 8, u, v)) + (0.3f * Layer.Noise(o2, 16, u, v)) + (0.17f * Layer.Noise(o3, 32, u, v)) + (0.1f * Layer.Noise(o4, 64, u, v));
                }
            }

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float hx = height[(y * w) + ((x + 1) % w)] - height[(y * w) + ((x + w - 1) % w)];
                    float hy = height[(((y + 1) % h) * w) + x] - height[(((y + h - 1) % h) * w) + x];

                    // The relief's light: the texture's y runs down, the light comes from (L2X, −L2Y) on it.
                    float lit = ((-hx * L2X) + (hy * L2Y)) * 2.6f;
                    float hollow = -0.16f * Smooth(0.05f, -0.45f, height[(y * w) + x]);
                    float crest = 0.05f * Smooth(0.15f, 0.5f, height[(y * w) + x]);
                    layer.Value[(y * w) + x] = Math.Max(-0.3f, Math.Min(0.2f, lit)) + hollow + crest;
                }
            }

            // A few thin strands, lighter, 3–5 texels long.
            for (uint i = 0; i < (uint)(w * h / 900); i++)
            {
                float x0 = Rand(seed, (i * 4) + 9001) * w, y0 = Rand(seed, (i * 4) + 9002) * h, a = Rand(seed, (i * 4) + 9003) * 6.2831853f, len = 3f + (2f * Rand(seed, (i * 4) + 9004));
                for (float k = 0f; k <= len; k += 0.5f)
                {
                    layer.Add((int)(x0 + ((float)Math.Cos(a) * k)), (int)(y0 + ((float)Math.Sin(a) * k)), 0.04f);
                }
            }
        }

        /// <summary>Yarn: strand bundles 3–5 texels wide along two crossing diagonals, their middles lighter and the gaps between them dark.</summary>
        private static void Strands(Layer layer, uint seed)
        {
            int w = layer.W, h = layer.H;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float a = ((x + y) * 6.2831853f / 8f) + (0.6f * (float)Math.Sin(y * 6.2831853f / 64f));
                    float b = ((x - y) * 6.2831853f / 9f) + (0.5f * (float)Math.Sin(x * 6.2831853f / 64f));
                    bool first = ((((x / 32) + (y / 32)) & 1) == 0) ^ (Rand(seed, (uint)(((y / 32) * 64) + (x / 32))) < 0.3f);
                    float s = (float)Math.Cos(first ? a : b);
                    layer.Value[(y * w) + x] = s > 0.55f ? 0.05f * Smooth(0.55f, 1f, s) : s < -0.75f ? -0.1f * Smooth(-0.75f, -1f, s) : 0f;
                }
            }
        }

        private static float Wrap(float d, float size)
        {
            d %= size;
            if (d > size / 2f)
            {
                d -= size;
            }
            else if (d < -size / 2f)
            {
                d += size;
            }

            return d;
        }

        // ---- Colours (sRGB 0–1) ----

        public static void ToHsv(float r, float g, float b, out float h, out float s, out float v)
        {
            float max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b)), d = max - min;
            v = max;
            s = max <= 1e-6f ? 0f : d / max;
            if (d <= 1e-6f)
            {
                h = 0f;
                return;
            }

            if (max == r)
            {
                h = 60f * (((g - b) / d) % 6f);
            }
            else if (max == g)
            {
                h = 60f * (((b - r) / d) + 2f);
            }
            else
            {
                h = 60f * (((r - g) / d) + 4f);
            }

            if (h < 0f)
            {
                h += 360f;
            }
        }

        public static void FromHsv(float h, float s, float v, out float r, out float g, out float b)
        {
            h = ((h % 360f) + 360f) % 360f;
            s = Clamp01(s);
            float c = v * s, x = c * (1f - Math.Abs(((h / 60f) % 2f) - 1f)), m = v - c;
            if (h < 60f)
            {
                (r, g, b) = (c, x, 0f);
            }
            else if (h < 120f)
            {
                (r, g, b) = (x, c, 0f);
            }
            else if (h < 180f)
            {
                (r, g, b) = (0f, c, x);
            }
            else if (h < 240f)
            {
                (r, g, b) = (0f, x, c);
            }
            else if (h < 300f)
            {
                (r, g, b) = (x, 0f, c);
            }
            else
            {
                (r, g, b) = (c, 0f, x);
            }

            r += m;
            g += m;
            b += m;
        }

        /// <summary>A colour's own darker hue (an edge, a groove): its value times <paramref name="mul"/>, its saturation up by <paramref name="sat"/>, never below L* 28.</summary>
        public static Rgba Deepen(Rgba c, float mul, float sat)
        {
            ToHsv(c.R / 255f, c.G / 255f, c.B / 255f, out float h, out float s, out float v);
            FromHsv(h, s > 0.03f ? Math.Min(1f, s + sat) : s, Clamp01(v * mul), out float r, out float g, out float b);
            Floor(ref r, ref g, ref b, 28f);
            return new Rgba(B8(r), B8(g), B8(b), c.A);
        }

        /// <summary>A colour with its value, saturation and hue moved.</summary>
        public static Rgba Tone(Rgba c, float mul, float sat = 0f, float hue = 0f)
        {
            ToHsv(c.R / 255f, c.G / 255f, c.B / 255f, out float h, out float s, out float v);
            FromHsv(h + hue, Clamp01(s + sat), Clamp01(v * mul), out float r, out float g, out float b);
            return new Rgba(B8(r), B8(g), B8(b), c.A);
        }

        /// <summary>
        /// The floor of the reference: no surface below about L* 31 (a darker one lifted keeping its hue) and no neutral grey
        /// below saturation 0.06 (whites and the highlights stay white).
        /// </summary>
        public static void Floor(ref float r, ref float g, ref float b, float least = 31f)
        {
            for (int i = 0; i < 16 && LStar(r, g, b) < least; i++)
            {
                r = Math.Min(1f, (r * 1.05f) + 0.004f);
                g = Math.Min(1f, (g * 1.05f) + 0.004f);
                b = Math.Min(1f, (b * 1.05f) + 0.004f);
            }

            ToHsv(r, g, b, out float h, out float s, out float v);
            if (s < 0.06f && v > 0.02f && v < 0.92f)
            {
                // A neutral grey takes a little of its own hue, or a cool one when it has none.
                FromHsv(s < 0.005f ? 220f : h, 0.06f, v, out r, out g, out b);
            }
        }

        /// <summary>CIELAB L* of an sRGB colour (0–1).</summary>
        public static float LStar(float r, float g, float b)
        {
            float y = (0.2126f * Lin(r)) + (0.7152f * Lin(g)) + (0.0722f * Lin(b));
            return y > 0.008856f ? (116f * (float)Math.Pow(y, 1.0 / 3.0)) - 16f : 903.3f * y;
        }

        private static float Lin(float c) => c <= 0.04045f ? c / 12.92f : (float)Math.Pow((c + 0.055f) / 1.055f, 2.4);

        public static byte B8(float x) => (byte)Math.Max(0, Math.Min(255, (int)Math.Round(x * 255f)));

        private static float Smooth(float e0, float e1, float x)
        {
            float t = Clamp01((x - e0) / (e1 - e0));
            return t * t * (3f - (2f * t));
        }

        private static float SoftClip(float c) => c < 0.82f ? c : 0.82f + (0.18f * (float)Math.Tanh((c - 0.82f) / 0.18f));

        private static float Clamp01(float x) => x < 0f ? 0f : x > 1f ? 1f : x;

        private static float Sq(float x) => x * x;
    }
}
