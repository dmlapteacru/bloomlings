using System;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>The themes the jars' pictures come in (the owner's pictures of 2026-12-14): a table, or a week, wears one.</summary>
    public enum SlingshotTheme
    {
        Spring,
        Valentine,
    }

    /// <summary>
    /// The owner's pictures on Slingshot+'s volumes, the skins plan's pilot on the jars (the owner's pictures of 2026-12-14, made
    /// with AI): a jar wears a design, a front label banner (<see cref="OwnerPictures.JarLabel"/>, about 2.5 : 1) wrapped round
    /// its body's front, and a lid disc (<see cref="OwnerPictures.JarLid"/>, 512 × 512) on its lid's top, over its fruit's jam
    /// behind the glass. Two themes, Spring and Valentine, each four fruits (peach, blackberry, raspberry, strawberry); a fruit's
    /// lid goes with its labels, and about a third of a theme's jars wear the theme's own lid (the spring lid, the hearts lid)
    /// instead, so all six lids show. A piece keeps its design (chosen from its id) wherever it rolls.
    /// <para>The theme the tables wear is <see cref="Theme"/>, the one place to switch it. Design 0 is the drawn jar: the
    /// drawn label (a cream banner with the pink flower) and the drawn gingham lid over today's pink jam, which also stand in
    /// for any owner picture the build does not carry.</para>
    /// </summary>
    public static class SlingshotPhysicsSkins
    {
        /// <summary>The theme the playtest's tables wear (the owner switches it here).</summary>
        public const SlingshotTheme Theme = SlingshotTheme.Spring;

        /// <summary>The fruits, in the designs' order (<see cref="OwnerPictures.JarFruits"/>).</summary>
        public const int Fruits = 4;

        /// <summary>
        /// Where the label sits on the jar's body: its top and bottom edges as shares of the body's side from its top (the jam's
        /// glass band over it, a strip of the jam under it); its width round the body follows from its aspect (about 180° round
        /// a jar of today's size: the name reads on a jar that faces the viewer, the banner's ends turn away round its sides).
        /// </summary>
        public const float LabelTop = 0.2f, LabelBottom = 0.8f;

        /// <summary>The owner's label banner's width to height (704 × 280); the drawn label is made the same.</summary>
        public const float LabelAspect = 704f / 280f;

        /// <summary>
        /// The lid's disc on its picture: the owner's discs fill the square to 4 px of 512 with a soft edge, so the lid's rim
        /// takes 97 % of the picture's side (the soft edge is cut off).
        /// </summary>
        public const float LidShare = 0.97f;

        /// <summary>The drawn label's and lid's sizes (the owner's pictures').</summary>
        public const int LabelWidth = 704, LabelHeight = 280, LidSize = 512;

        /// <summary>The picture ids: the drawn label and lid, then the owner's labels (theme × 4 + fruit) and lids (the four fruits', the hearts, the spring).</summary>
        public const int DrawnLabel = 0, DrawnLid = 1, FirstLabel = 2, FirstLid = FirstLabel + (2 * Fruits);

        private const int HeartsLid = FirstLid + Fruits, SpringLid = FirstLid + Fruits + 1, Pictures = SpringLid + 1;

        /// <summary>The asset slot the jar's pictures fill.</summary>
        public const string Slot = "ui.minigame.skin.jar";

        private static readonly string[] Names = MakeNames();
        private static readonly Func<int, int, byte[]> DrawnLabelPicture = DrawnLabelPixels, DrawnLidPicture = DrawnLidPixels;

        private static string[] MakeNames()
        {
            var names = new string[Pictures];
            for (int theme = 0; theme < 2; theme++)
            {
                for (int fruit = 0; fruit < Fruits; fruit++)
                {
                    names[FirstLabel + (theme * Fruits) + fruit] = PainterBase.SlingshotPrefix + OwnerPictures.JarLabel(OwnerPictures.JarThemes[theme], OwnerPictures.JarFruits[fruit]);
                }
            }

            for (int fruit = 0; fruit < Fruits; fruit++)
            {
                names[FirstLid + fruit] = PainterBase.SlingshotPrefix + OwnerPictures.JarLid(OwnerPictures.JarFruits[fruit]);
            }

            names[HeartsLid] = PainterBase.SlingshotPrefix + OwnerPictures.JarLid(OwnerPictures.JarHearts);
            names[SpringLid] = PainterBase.SlingshotPrefix + OwnerPictures.JarLid(OwnerPictures.JarSpring);
            return names;
        }

        // ---- Designs ----

        /// <summary>The design a piece of <paramref name="kind"/> wears in the playtest's <see cref="Theme"/> (0 for a kind without pictures).</summary>
        public static int Design(PhysicsItemKind kind, int piece) => kind == PhysicsItemKind.Jar ? Design(Theme, piece) : 0;

        /// <summary>A jar's design in a theme, from its piece's id: its fruit, and whether it wears the theme's lid (about one in three).</summary>
        public static int Design(SlingshotTheme theme, int piece)
        {
            uint h = Mix(unchecked(((uint)piece * 0x9E3779B1u) + 0x85EBCA77u));

            // Fruits by the golden ratio: pieces near one another in a pack (one apart in its depth, two or three along it) differ.
            return Design(theme, (int)(SlingshotFormsTable.Spread(piece, 0.13f) * Fruits), (h / Fruits) % 3 == 0);
        }

        /// <summary>The design of a theme's fruit (0–3: peach, blackberry, raspberry, strawberry) with its fruit's lid or the theme's.</summary>
        public static int Design(SlingshotTheme theme, int fruit, bool themeLid) => 1 + ((int)theme * 2 * Fruits) + (fruit * 2) + (themeLid ? 1 : 0);

        private static void Decode(int design, out SlingshotTheme theme, out int fruit, out bool themeLid)
        {
            int d = Math.Max(0, design - 1) % (4 * Fruits);
            theme = (SlingshotTheme)(d / (2 * Fruits));
            fruit = (d % (2 * Fruits)) / 2;
            themeLid = (d & 1) == 1;
        }

        /// <summary>The pictures a jar's part wears: the label round the body's front, the lid on the lid's top.</summary>
        public static VolumePictures JarPictures(int design, int part)
        {
            int label = DrawnLabel, lid = DrawnLid;
            if (design > 0)
            {
                Decode(design, out SlingshotTheme theme, out int fruit, out bool themeLid);
                label = FirstLabel + ((int)theme * Fruits) + fruit;
                lid = themeLid ? (theme == SlingshotTheme.Valentine ? HeartsLid : SpringLid) : FirstLid + fruit;
            }

            return part == 0
                ? new VolumePictures(label, sideAspect: LabelAspect, sideTop: LabelTop, sideBottom: LabelBottom)
                : new VolumePictures(-1, top: lid, capShare: LidShare);
        }

        /// <summary>
        /// A jar's skins: its body glossy glass (<see cref="VolumeFamily.Glass"/>) over the fruit's jam (peach orange, blackberry
        /// deep purple, raspberry pink-red, strawberry red; the drawn jar's pink), its glass top a little of the jam's colour; its
        /// lid satin in the lid's rim colour, well rounded. Their light is laid over the owner's pictures more gently (the
        /// brush's <see cref="VolumeBrush.LabelLight"/> and <see cref="VolumeBrush.LidLight"/>), so a label keeps its colours.
        /// </summary>
        public static VolumeSkin JarSkin(int design, int part)
        {
            if (part == 0)
            {
                Rgba jam = Jam(design), glass = Glass(design);
                return VolumeSkin.Of(VolumeFamily.Glass, jam, glass, jam, turn: VolumeTurn.Shoulder);
            }

            Rgba rim = Rim(design);
            return VolumeSkin.Of(VolumeFamily.Satin, rim, rim.Lighten(0.08f), rim, round: 0.2f);
        }

        /// <summary>The jam behind a design's glass.</summary>
        public static Rgba Jam(int design)
        {
            if (design <= 0)
            {
                return SlingshotPhysicsVolumeArt.Jam;
            }

            Decode(design, out _, out int fruit, out _);
            return fruit switch
            {
                0 => PeachJam,
                1 => BlackberryJam,
                2 => RaspberryJam,
                _ => StrawberryJam,
            };
        }

        /// <summary>The clear glass over a design's jam, tinted by it.</summary>
        public static Rgba Glass(int design) => design <= 0 ? SlingshotPhysicsVolumeArt.JamGlass : C.FxGlass.Mix(Jam(design), 0.3f);

        /// <summary>The colour of a design's lid round its side (the owner's lid's rim).</summary>
        public static Rgba Rim(int design)
        {
            if (design <= 0)
            {
                return SlingshotPhysicsVolumeArt.Gingham;
            }

            Decode(design, out SlingshotTheme theme, out int fruit, out bool themeLid);
            if (themeLid)
            {
                return theme == SlingshotTheme.Valentine ? HeartsRim : SpringRim;
            }

            return fruit switch
            {
                0 => PeachRim,
                1 => BlackberryRim,
                2 => RaspberryRim,
                _ => StrawberryRim,
            };
        }

        /// <summary>Whether a design is the owner's (else the drawn jar).</summary>
        public static bool Owners(int design) => design > 0;

        // The fruits' jams and the lids' rims: tokens and their mixes, near the owner's pictures' colours.
        private static readonly Rgba PeachJam = C.ButtonOrange.Mix(C.BadgeHard, 0.38f);
        private static readonly Rgba BlackberryJam = C.BadgeSuperHard.Mix(C.LotusLine, 0.2f).Darken(0.48f);
        private static readonly Rgba RaspberryJam = C.LotusLine.Mix(C.BadgeHard, 0.35f).Darken(0.06f);
        private static readonly Rgba StrawberryJam = C.BadgeHard.Darken(0.12f);
        private static readonly Rgba PeachRim = C.ButtonOrange.Mix(C.BadgeHard, 0.5f);
        private static readonly Rgba BlackberryRim = C.BadgeSuperHard.Mix(C.LotusLine, 0.45f).Darken(0.1f);
        private static readonly Rgba RaspberryRim = C.LotusLine.Mix(C.BadgeHard, 0.45f);
        private static readonly Rgba StrawberryRim = C.BadgeHard;
        private static readonly Rgba HeartsRim = C.LotusLine.Mix(C.BadgeHard, 0.6f);
        private static readonly Rgba SpringRim = C.LawnLight.Darken(0.06f);

        // ---- The pictures ----

        /// <summary>
        /// A picture id's picture on this painter: the owner's, when the build carries it, else the drawn label or lid of the same
        /// size and shape (made once).
        /// </summary>
        public static MeshTexture Texture(IPainter p, int id)
        {
            if (id >= FirstLabel && id < Pictures && p.HasSprite(Names[id]))
            {
                return MeshTexture.Sprite(Names[id]);
            }

            bool lid = id == DrawnLid || id >= FirstLid;
            return lid
                ? MeshTexture.Made("ui.minigame.skin.jar/drawn-lid", LidSize, LidSize, DrawnLidPicture)
                : MeshTexture.Made("ui.minigame.skin.jar/drawn-label", LabelWidth, LabelHeight, DrawnLabelPicture);
        }

        /// <summary>Whether a picture id is one of the jar's (for the asset slot the page marks).</summary>
        public static bool IsJar(int id) => id >= 0 && id < Pictures;

        /// <summary>The sprite name of an owner picture id (null for the drawn ones).</summary>
        public static string? Name(int id) => id >= FirstLabel && id < Pictures ? Names[id] : null;

        /// <summary>Every owner picture's sprite name.</summary>
        public static string[] OwnerNames()
        {
            var names = new string[Pictures - FirstLabel];
            Array.Copy(Names, FirstLabel, names, 0, names.Length);
            return names;
        }

        /// <summary>
        /// The drawn label, the stand-in for the owner's banner (the drawn jar's look): a cream banner with rounded ends in a
        /// darker rim, a thin line inside it, a pink flower with two leaves in its middle. Straight-alpha RGBA, rows from the top.
        /// </summary>
        public static byte[] DrawnLabelPixels(int width, int height)
        {
            var rgba = new byte[width * height * 4];
            float sx = width / (float)LabelWidth, sy = height / (float)LabelHeight, s = Math.Min(sx, sy);
            float cx = width / 2f, cy = height / 2f, hw = 343f * sx, hh = 120f * sy, radius = 56f * s;
            Rgba rim = C.CreamLine, face = C.CreamTop, line = C.CreamLip, petal = C.LotusFill, middle = C.GardenFlowerCenter;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f;
                    float d = RoundBox(px - cx, py - cy, hw, hh, radius);
                    Rgba color = Rgba.Transparent;
                    color = Over(color, rim, Cover(d));
                    color = Over(color, face, Cover(d + (9f * s)));
                    color = Over(color, line, Cover(Math.Abs(d + (20f * s)) - (2.5f * s)));

                    // Two leaves under the flower, out to its sides.
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float lx = px - (cx + (side * 78f * s)), ly = py - (cy + (14f * s));
                        float leaf = Leaf(lx * side, ly, 62f * s, 24f * s);
                        color = Over(color, C.GardenLeafLine, Cover(leaf));
                        color = Over(color, side < 0 ? C.GardenLeaf1 : C.GardenLeaf2, Cover(leaf + (4f * s)));
                    }

                    // The flower: five round petals, its middle.
                    float fx = px - cx, fy = py - cy, r = (float)Math.Sqrt((fx * fx) + (fy * fy));
                    double a = Math.Atan2(fy, fx) + (Math.PI / 2.0);
                    float petals = (58f * s * (0.62f + (0.38f * (float)Math.Abs(Math.Cos(2.5 * a))))) - r;
                    color = Over(color, C.LotusLine, Cover(-petals));
                    color = Over(color, petal, Cover(-petals + (4f * s)));
                    color = Over(color, middle, Cover(r - (19f * s)));
                    Put(rgba, ((y * width) + x) * 4, color);
                }
            }

            return rgba;
        }

        /// <summary>
        /// The drawn lid, the stand-in for the owner's lid disc (the drawn jar's gingham cover): a disc to 4 px of the square in
        /// the gingham's pink with white checks crossing in paler squares, a darker fold ring near its edge. Straight-alpha RGBA.
        /// </summary>
        public static byte[] DrawnLidPixels(int width, int height)
        {
            var rgba = new byte[width * height * 4];
            float s = Math.Min(width, height) / (float)LidSize;
            float cx = width / 2f, cy = height / 2f, radius = 252f * s, period = 64f * s;
            Rgba base_ = SlingshotPhysicsVolumeArt.Gingham.Lighten(0.08f), check = Rgba.White.WithAlpha(0.42f), fold = SlingshotPhysicsVolumeArt.Gingham.Darken(0.18f);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float px = x + 0.5f - cx, py = y + 0.5f - cy, r = (float)Math.Sqrt((px * px) + (py * py));
                    Rgba color = Over(Rgba.Transparent, base_, Cover(r - radius));
                    float u = Frac(px / period), v = Frac(py / period);
                    float across = u < 0.45f ? 1f : 0f, down = v < 0.45f ? 1f : 0f;
                    float edge = Cover(r - (radius * 0.98f));
                    color = Over(color, check, across * edge);
                    color = Over(color, check, down * edge);
                    color = Over(color, fold, Cover(Math.Abs(r - (radius * 0.86f)) - (5f * s)) * 0.8f);
                    Put(rgba, ((y * width) + x) * 4, color);
                }
            }

            return rgba;
        }

        private static float Frac(float x) => x - (float)Math.Floor(x);

        /// <summary>The signed distance to a rounded box round the origin (half sizes hw × hh, corner radius r), pixels.</summary>
        private static float RoundBox(float x, float y, float hw, float hh, float r)
        {
            float qx = Math.Abs(x) - (hw - r), qy = Math.Abs(y) - (hh - r);
            float ox = Math.Max(qx, 0f), oy = Math.Max(qy, 0f);
            return (float)Math.Sqrt((ox * ox) + (oy * oy)) + Math.Min(Math.Max(qx, qy), 0f) - r;
        }

        /// <summary>A leaf pointing right from the origin: an almond <paramref name="length"/> long, <paramref name="width"/> wide (about a distance in pixels).</summary>
        private static float Leaf(float x, float y, float length, float width)
        {
            float t = x / length;
            if (t < 0f || t > 1f)
            {
                return Math.Min(Math.Abs(x), Math.Abs(x - length)) + Math.Abs(y);
            }

            float half = width * (float)Math.Sin(t * Math.PI) * 0.5f;
            return Math.Abs(y) - half;
        }

        /// <summary>How much of a pixel a shape covers at signed distance <paramref name="d"/> (one pixel of smoothing).</summary>
        private static float Cover(float d) => Math.Max(0f, Math.Min(1f, 0.5f - d));

        /// <summary>A colour over another, straight alpha.</summary>
        private static Rgba Over(Rgba under, Rgba over, float coverage)
        {
            float a = over.A / 255f * coverage;
            if (a <= 0f)
            {
                return under;
            }

            float b = under.A / 255f * (1f - a), out_ = a + b;
            byte Channel(byte top, byte bottom) => (byte)Math.Round(((top * a) + (bottom * b)) / out_);
            return new Rgba(Channel(over.R, under.R), Channel(over.G, under.G), Channel(over.B, under.B), (byte)Math.Round(out_ * 255f));
        }

        private static void Put(byte[] rgba, int at, Rgba color)
        {
            rgba[at] = color.R;
            rgba[at + 1] = color.G;
            rgba[at + 2] = color.B;
            rgba[at + 3] = color.A;
        }

        private static uint Mix(uint h)
        {
            unchecked
            {
                h ^= h >> 16;
                h *= 0x7FEB352Du;
                h ^= h >> 15;
                h *= 0x846CA68Bu;
                h ^= h >> 16;
                return h;
            }
        }
    }
}
