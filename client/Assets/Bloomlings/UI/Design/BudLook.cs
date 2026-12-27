using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Bloomlings.Core.Rounds;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Bloom's closed bud on a round board (rules 17 §8 «Bloom Закрытый бутон», spec 006 FR-072; the owner's look A of 2026-12-24,
    /// «Большой бутон на листьях, Bloom появляется, искры оставляем. Но надо красивее нарисовать. Прям постораться», then
    /// «Утверждаю, встраивай бутон в движок.»; its stills in <c>product/previews/bud-A-2026-12-24/</c>). The drawing is the kit's
    /// <see cref="BudArt"/>; this class lays it on the board and splits it into pictures a phone can show every frame:
    /// <list type="bullet">
    /// <item><description>Closed, it is a few still pictures made once (<see cref="Part"/>: the leaf cushion, the bud, the
    /// counter's two ribbon tails and its rosette, all drawn at <see cref="BudFrame.Time"/> 0), moved each frame only by turns,
    /// squashes and moves (<see cref="Pose"/>: the bud's breath and tilt, the counter's rise, bump and the tails' sway); the
    /// number is the host's cube count digits, the count's flash ring a stroke, the drifting twinkles and each counted cube's
    /// spark small cached sprites (<see cref="Motes"/>, <see cref="Spark"/>).</description></item>
    /// <item><description>Its opening (<see cref="Seconds"/>, from the rules' <c>budOpen</c>) is a run of whole pictures made
    /// ahead on the picture workers once the bud is near its count (<see cref="Near"/>), at a fixed rate whose memory stays under
    /// <see cref="BudgetBytes"/> (<see cref="Frames"/>); the host shows the nearest made frame (or the closed bud), and
    /// draws over it the number while it shows and Bloom from his stock frame with the hearts and twinkles round him
    /// (<see cref="Hero"/>).</description></item>
    /// </list>
    /// Screen pixels; engine-free (both builds draw these: the playtest's <c>Kit.Bud</c>, Unity's <c>BudView</c>); presentation
    /// only: the cells under a closed bud are no targets, so hosts do not draw their cubes; from the event on they are work.
    /// </summary>
    public sealed class BudLook
    {
        /// <summary>The asset slot of the bud's pictures.</summary>
        public const string Slot = "board.bud";

        /// <summary>What the opening frames' keys start with (<see cref="OpenFrame"/>): shown once, never worth keeping on the disk.</summary>
        public const string OpenKeys = Slot + "/open/";

        /// <summary>How long the opening plays (seconds of display time, <see cref="RoundAnimator.BudOpenUs"/>).</summary>
        public const float Seconds = RoundAnimator.BudOpenUs / 1_000_000f;

        /// <summary>How long a counted cube's spark flies to the counter (as the approved clip).</summary>
        public const float SparkSeconds = 0.6f;

        /// <summary>The bytes the opening's frames may take (on a phone with the least memory the picture cache keeps 64 MiB).</summary>
        public const long FrameBudgetBytes = 32L * 1024 * 1024;

        /// <summary>The bytes the openings of all of a level's buds may take together (up to three on a Super Hard level; they may all be near at once).</summary>
        public const long LevelBudgetBytes = 48L * 1024 * 1024;

        /// <summary>The counter's least radius as a share of the board's width (37 px on the 1080 px reference: its digits about as big as the shutter tag's).</summary>
        public const float CounterLeastShare = 0.035f;

        private float CounterLeast => _board.Outer.Width * CounterLeastShare;

        /// <summary>The opening's frame rates tried, fastest first, and the least share of the screen's resolution a frame keeps.</summary>
        public static readonly float[] FrameRates = { 30f, 24f, 20f };

        public const float FrameScaleWanted = 0.72f;

        public const float FrameScaleLeast = 0.5f;

        /// <summary>The bud is near its count (its opening's frames are made ahead) once this share of its count is left, or <see cref="NearLeast"/>.</summary>
        public const float NearShare = 0.75f;

        public const int NearLeast = 12;

        // How far the opening reaches: the petal shower in cells round the bud's middle (they fall far below it), the leaves in
        // cells out of the patch, the light in the patch's widths and heights; until the petals fly (EarlyUntil) only the leaves
        // and the light (checked by BudLookTests on seven shapes: nothing is drawn outside a frame's box, nothing from EmptyFrom on).
        private const float ShowerAcross = 7.8f, ShowerUp = 4.6f, ShowerDown = 11.4f, LeavesOut = 2.4f, LightReach = 0.72f;
        private const float EarlyUntil = 0.46f, EarlyCells = 1.6f, EarlyLight = 0.5f, GlowReach = 0.56f;

        /// <summary>From this share of the opening on nothing is drawn (the last petals are gone).</summary>
        public const float EmptyFrom = 0.96f;

        private readonly RoundBoardLayout _board;
        private readonly string _geometry;
        private readonly IReadOnlyList<Rgba> _colors;

        private BudLook(RoundBoardLayout board, RoundBud bud, int index, IReadOnlyList<Rgba> colors, Box? clip = null, int buds = 1, int burstMost = 0)
        {
            _board = board;
            _burstMost = burstMost;
            BudgetBytes = Math.Min(FrameBudgetBytes, LevelBudgetBytes / Math.Max(1, buds));
            Bud = bud;
            Index = index;
            _colors = colors;
            int w = board.Width;
            int x0 = int.MaxValue, x1 = int.MinValue, y0 = int.MaxValue, y1 = int.MinValue;
            foreach (int cell in bud.Cells)
            {
                x0 = Math.Min(x0, cell % w);
                x1 = Math.Max(x1, cell % w);
                y0 = Math.Min(y0, cell / w);
                y1 = Math.Max(y1, cell / w);
            }

            Columns = (x0, x1);
            Rows = (y0, y1);
            Area = AreaOf(board, bud.Cells);
            float c = board.Cell;
            (float lx, float ly) = LightMiddle(Area, c);

            // The petal shower flies a fixed number of cells from the bud's middle, the open lotus spreads with the bud's size,
            // the light with the patch's width (BudArt: Shower, OpenPose, Flash).
            (float budW, float budH, float _) = BudArt.SizeOf(Area, c, CounterLeast);
            float ox = Area.CenterX, oy = Area.Bottom - (Area.Height * 0.41f);
            float flower = (((0.3f * budW) + (0.55f * budH)) * 1.1f) + (c * 2.9f);
            float half = Math.Max(Math.Max(c * ShowerAcross, (Area.Width / 2f) + (c * LeavesOut)), Math.Max(flower, Area.Width * LightReach));
            float upDown = Math.Max(Area.Width * LightReach, Area.Height * GlowReach);
            PictureBox = new Box(
                ox - half,
                Math.Min(Math.Min(Area.Top - (c * LeavesOut), oy - (c * ShowerUp)), ly - upDown),
                ox + half,
                Math.Max(Math.Max(Area.Bottom + (c * LeavesOut), oy + (c * ShowerDown)), ly + upDown));
            float early = Math.Max(Area.Width * EarlyLight, Area.Height * GlowReach);
            EarlyBox = new Box(
                Math.Min(Area.Left - (c * EarlyCells), lx - early),
                Math.Min(Area.Top - (c * EarlyCells), ly - early),
                Math.Max(Area.Right + (c * EarlyCells), lx + early),
                Math.Max(Area.Bottom + (c * EarlyCells), ly + early));
            if (clip is Box within)
            {
                // A card's picture: the frames are cut to its area (the host clips there too).
                PictureBox = Cut(PictureBox, within);
                EarlyBox = Cut(EarlyBox, within);
            }

            var key = new StringBuilder();
            key.Append(Area.Width.ToString("0.0", CultureInfo.InvariantCulture)).Append('x').Append(Area.Height.ToString("0.0", CultureInfo.InvariantCulture));
            key.Append('/').Append(c.ToString("0.00", CultureInfo.InvariantCulture)).Append('/').Append(board.RowPitch.ToString("0.00", CultureInfo.InvariantCulture)).Append('/');
            foreach (Rgba color in colors)
            {
                key.Append(color.R.ToString("x2", CultureInfo.InvariantCulture)).Append(color.G.ToString("x2", CultureInfo.InvariantCulture)).Append(color.B.ToString("x2", CultureInfo.InvariantCulture));
            }

            if (clip is Box cut)
            {
                key.Append("/cut").Append((PictureBox.Left - Area.Left).ToString("0.0", CultureInfo.InvariantCulture)).Append(',').Append((PictureBox.Top - Area.Top).ToString("0.0", CultureInfo.InvariantCulture))
                    .Append(',').Append(PictureBox.Width.ToString("0.0", CultureInfo.InvariantCulture)).Append(',').Append(PictureBox.Height.ToString("0.0", CultureInfo.InvariantCulture));
            }

            _geometry = key.ToString();
            (FrameRate, FrameScale) = FramesFor(this);
        }

        /// <summary>The look of each of <paramref name="level"/>'s buds on <paramref name="board"/>.</summary>
        public static List<BudLook> For(RoundBoardLayout board, RoundLevel level)
        {
            var list = new List<BudLook>();
            if (level.Buds.Count == 0)
            {
                return list;
            }

            IReadOnlyList<Rgba> colors = Colors(level);
            int burst = BurstMost(level);
            for (int i = 0; i < level.Buds.Count; i++)
            {
                list.Add(new BudLook(board, level.Buds[i], i, colors, buds: level.Buds.Count, burstMost: burst));
            }

            return list;
        }

        /// <summary>
        /// The look of one bud (<paramref name="index"/> of its level's) on <paramref name="board"/>, the counter's beads
        /// <paramref name="colors"/>; with <paramref name="clip"/> (a card's picture) its opening's frames are cut to it.
        /// </summary>
        public static BudLook Of(RoundBoardLayout board, RoundBud bud, int index, IReadOnlyList<Rgba> colors, Box? clip = null) => new BudLook(board, bud, index, colors, clip);

        /// <summary>The most cubes one Bloom Burst can count at once: the largest colour's cells outside every bud on the start board.</summary>
        private static int BurstMost(RoundLevel level)
        {
            var under = new HashSet<int>();
            foreach (RoundBud bud in level.Buds)
            {
                under.UnionWith(bud.Cells);
            }

            IReadOnlyList<sbyte> cells = level.Prepare().Board;
            var volume = new int[RoundMaterial.All.Count];
            int most = 0;
            for (int i = 0; i < cells.Count; i++)
            {
                if (cells[i] >= 0 && !under.Contains(i))
                {
                    most = Math.Max(most, ++volume[cells[i]]);
                }
            }

            return most;
        }

        private readonly int _burstMost;

        private static Box Cut(Box box, Box clip) => new Box(Math.Max(box.Left, clip.Left), Math.Max(box.Top, clip.Top), Math.Max(Math.Max(box.Left, clip.Left) + 1f, Math.Min(box.Right, clip.Right)), Math.Max(Math.Max(box.Top, clip.Top) + 1f, Math.Min(box.Bottom, clip.Bottom)));

        /// <summary>The colours of <paramref name="level"/>'s materials on its start board, in the palette's order (the counter's beads: any of them counts).</summary>
        public static IReadOnlyList<Rgba> Colors(RoundLevel level)
        {
            var seen = new bool[RoundMaterial.All.Count];
            foreach (sbyte m in level.Prepare().Board)
            {
                if (m >= 0)
                {
                    seen[m] = true;
                }
            }

            var list = new List<Rgba>();
            for (int i = 0; i < seen.Length; i++)
            {
                if (seen[i])
                {
                    list.Add(RoundLook.ColorOf(i));
                }
            }

            return list;
        }

        public RoundBud Bud { get; }

        /// <summary>Its index in the level's buds (the events').</summary>
        public int Index { get; }

        /// <summary>The bytes this bud's opening may take: <see cref="FrameBudgetBytes"/>, or its share of <see cref="LevelBudgetBytes"/>.</summary>
        public long BudgetBytes { get; }

        /// <summary>Its columns and rows on the board (row 0 at the bottom).</summary>
        public (int First, int Last) Columns { get; }

        public (int First, int Last) Rows { get; }

        /// <summary>The covered patch on screen: its cells' tops and the front band of its bottom row (the drawing's <see cref="BudFrame.Area"/>).</summary>
        public Box Area { get; }

        /// <summary>Where the opening's frames are drawn once the petals fly: the patch and the room its leaves, light and falling petals take.</summary>
        public Box PictureBox { get; }

        /// <summary>Where the opening's frames are drawn before the petals fly: the leaves, the bud and its first light.</summary>
        public Box EarlyBox { get; }

        /// <summary>The middle of the opening's light (the drawing's <c>B(0, 0.3)</c>) for the patch <paramref name="area"/>.</summary>
        private static (float X, float Y) LightMiddle(Box area, float cell) => (area.CenterX, area.Bottom - (area.Height * 0.13f) - (BudArt.SizeOf(area, cell, 0f).H * 0.3f));

        public float Cell => _board.Cell;

        /// <summary>The level's colours (the counter's beads).</summary>
        public IReadOnlyList<Rgba> BeadColors => _colors;

        /// <summary>Whether the cell lies under this bud.</summary>
        public bool Covers(int cell)
        {
            int x = cell % _board.Width;
            int y = cell / _board.Width;
            return x >= Columns.First && x <= Columns.Last && y >= Rows.First && y <= Rows.Last;
        }

        /// <summary>The patch's box for <paramref name="cells"/> on <paramref name="board"/>.</summary>
        public static Box AreaOf(RoundBoardLayout board, IReadOnlyList<int> cells)
        {
            float l = float.MaxValue, t = float.MaxValue, r = float.MinValue, b = float.MinValue;
            foreach (int c in cells)
            {
                Box x = board.CellBox(c);
                l = Math.Min(l, x.Left);
                t = Math.Min(t, x.Top);
                r = Math.Max(r, x.Right);
                b = Math.Max(b, x.Bottom);
            }

            return new Box(l - (board.Cell * 0.06f), t - (board.Cell * 0.06f), r + (board.Cell * 0.06f), b + (board.RowPitch * 0.32f));
        }

        /// <summary>The drawing's frame on screen: closed (<paramref name="q"/> -1) or opening, the count shown and the clock.</summary>
        public BudFrame Frame(float q, int left, float sinceCount, float time)
        {
            return new BudFrame
            {
                Area = Area,
                Cell = _board.Cell,
                RowPitch = _board.RowPitch,
                CounterLeast = CounterLeast,
                Room = _board.Outer,
                Q = q,
                Left = left,
                Start = Bud.Count,
                Done = Math.Max(0, Bud.Count - left),
                SinceCount = sinceCount,
                Time = time,
                Colors = _colors,
            };
        }

        /// <summary>The opening's share 0–1 at <paramref name="since"/> seconds after the event (-1 before it).</summary>
        public static float Progress(float since) => since < 0f ? -1f : Math.Min(1f, since / Seconds);

        /// <summary>
        /// Whether the bud is near its count with <paramref name="left"/> still to do (its opening is made ahead from then on): by
        /// its share, or where one Bloom Burst could take the count to zero at once.
        /// </summary>
        public bool Near(int left) => left <= Math.Max(Math.Max(NearLeast, _burstMost + NearLeast), (int)Math.Ceiling(Bud.Count * NearShare));

        /// <summary>
        /// The materials lying under the bud on the start board, each once: a host has their cubes' pictures made while the bud is
        /// closed, as a material found nowhere else is first drawn at the opening.
        /// </summary>
        public IReadOnlyList<int> Materials => _materials ??= MaterialsUnder();

        private IReadOnlyList<int>? _materials;

        private IReadOnlyList<int> MaterialsUnder()
        {
            var list = new List<int>();
            foreach (int cell in Bud.Cells)
            {
                int m = _board.MaterialOf(cell);
                if (m >= 0 && !list.Contains(m))
                {
                    list.Add(m);
                }
            }

            return list;
        }

        // ------------------------------------------------------------------------------------------------ the closed bud

        /// <summary>The closed bud's moving parts at <paramref name="time"/> (seconds) with <paramref name="left"/> shown and a count <paramref name="sinceCount"/> seconds ago.</summary>
        public BudPose Pose(float time, int left, float sinceCount) => BudArt.PoseOf(Frame(-1f, left, sinceCount, time));

        /// <summary>The closed parts' layers, drawn in this order (<see cref="Part"/>).</summary>
        public static readonly BudLayers[] Parts = { BudLayers.Bed, BudLayers.Bud, BudLayers.TailLeft, BudLayers.TailRight, BudLayers.Medallion };

        /// <summary>
        /// One still part of the closed bud (<see cref="Parts"/>), drawn at Time 0 and with no count's bump: its screen box, cache
        /// key and renderer (straight RGBA of the size the painter asks for, the box stretched to it). The host moves it by
        /// <see cref="Pose"/>: the bud turned by <c>Tilt − RestTilt</c> and squashed about its foot, the tails turned by their sway
        /// and the counter's three moved and scaled about its middle.
        /// </summary>
        public (Box Box, string Key, Func<int, int, byte[]> Render) Part(BudLayers layer)
        {
            int i = Array.IndexOf(Parts, layer);
            if (i >= 0)
            {
                _parts ??= new (Box, string, Func<int, int, byte[]>)?[Parts.Length];
                _parts[i] ??= MakePart(layer);
                return _parts[i]!.Value;
            }

            return MakePart(layer);
        }

        private (Box, string, Func<int, int, byte[]>)?[]? _parts;

        private (Box Box, string Key, Func<int, int, byte[]> Render) MakePart(BudLayers layer)
        {
            Box box = PartBox(layer);
            BudFrame rest = Frame(-1f, 0, 99f, 0f);
            rest.Layers = layer;
            Box local = box;
            string key = Slot + "/" + LayerName(layer) + "/" + _geometry;
            return (box, key, (w, h) => Render(rest, local, w, h));
        }

        /// <summary>The box a closed part is drawn in (with the room its shadow, glow and sway take).</summary>
        public Box PartBox(BudLayers layer)
        {
            float c = _board.Cell;
            Box a = Area;
            BudPose pose = Pose(0f, 0, 99f);
            switch (layer)
            {
                case BudLayers.Bed:
                    return new Box(a.Left - (c * 2.2f), a.Top - (c * 2.2f), a.Right + (c * 2.2f), a.Bottom + (c * 2.4f));
                case BudLayers.Bud:
                {
                    (float w, float h, float _) = BudArt.SizeOf(a, c, CounterLeast);
                    return new Box(pose.FootX - (w * 0.85f) - (c * 1.4f), pose.FootY - (h * 1.12f) - (c * 1.4f), pose.FootX + (w * 0.85f) + (c * 1.8f), pose.FootY + (c * 2.2f));
                }

                default:
                {
                    float r = BudArt.SizeOf(a, c, CounterLeast).Counter;
                    return new Box(pose.CounterX - (r * 3.4f) - c, pose.RestCounterY - (r * 2.2f) - c, pose.CounterX + (r * 3.4f) + c, pose.RestCounterY + (r * 3.6f) + c);
                }
            }
        }

        private static string LayerName(BudLayers layer) => layer switch
        {
            BudLayers.Bed => "bed",
            BudLayers.Bud => "bud",
            BudLayers.TailLeft => "tail-l",
            BudLayers.TailRight => "tail-r",
            BudLayers.Medallion => "medallion",
            _ => ((int)layer).ToString(CultureInfo.InvariantCulture),
        };

        /// <summary>The closed bud's drifting twinkles at <paramref name="time"/> (<see cref="TwinklePicture"/> sprites).</summary>
        public void Motes(float time, List<BudSprite> into) => BudArt.MoteItems(Frame(-1f, 0, 99f, time), into);

        /// <summary>The count's flash ring (a stroke) a count <paramref name="sinceCount"/> seconds ago, or null.</summary>
        public (float X, float Y, float R, float Width, float Alpha)? Flash(float time, float sinceCount) => BudArt.CountFlash(Frame(-1f, 0, sinceCount, time));

        /// <summary>
        /// A counted cube's spark <paramref name="since"/> seconds after its clear from <paramref name="from"/> (null outside
        /// <see cref="SparkSeconds"/>): its head, the orb's radius, the tail's far end, and into <paramref name="glitter"/> the
        /// glitter and the orb's twinkle (sprites).
        /// </summary>
        public (VPoint Head, float R, VPoint TailEnd)? Spark(Box from, float since, Rgba color, List<BudSprite> glitter)
        {
            float k = since / SparkSeconds;
            if (k < 0f || k > 1f)
            {
                glitter.Clear();
                return null;
            }

            return BudArt.SparkOf(Frame(-1f, 0, 99f, 0f), new BudSpark(from, k, color), glitter);
        }

        /// <summary>
        /// The counted cubes flying to the counters now (every bud counts them all): the cell each left on <paramref name="board"/>,
        /// the seconds since its clear at the display clock and its colour.
        /// </summary>
        public static void Sparks(RoundAnimator a, RoundBoardLayout board, List<(Box From, float Since, Rgba Color)> into)
        {
            into.Clear();
            const long window = (long)(SparkSeconds * 1_000_000f);
            foreach (int c in a.ColourCells)
            {
                long at = a.ClearedAt(c);
                if (at != -1 && at != RoundAnimator.Before && at <= a.Now && a.Now - at <= window)
                {
                    into.Add((board.CellBox(c), (a.Now - at) / 1_000_000f, RoundLook.ColorOf(a.OriginalMaterial(c))));
                }
            }

            // A jump into one of Drop's wells counts too: its spark leaves the well.
            foreach (RoundDelivery d in a.Deliveries)
            {
                if (d.At <= a.Now && a.Now - d.At <= window)
                {
                    into.Add((board.CellBox(d.Cell), (a.Now - d.At) / 1_000_000f, RoundLook.ColorOf(d.Material)));
                }
            }
        }

        /// <summary>Seconds since the last counted cube at the display clock (large for none since the start).</summary>
        public static float SinceCount(RoundAnimator a)
        {
            long counted = a.BudCountedAt;
            return counted == RoundAnimator.Before ? 99f : (a.Now - counted) / 1_000_000f;
        }

        /// <summary>A bud's own idle clock at <paramref name="seconds"/> of the level's, a little apart from the others'.</summary>
        public static float IdleSeconds(float seconds, int bud) => seconds + (bud * 0.9f);

        /// <summary>
        /// The spark tail's picture (<see cref="SparkTailBox"/>) stretched from the tail's far end to the head and turned along the
        /// flight: its box before the turn and the clockwise degrees it turns about the box's own middle (a host whose images turn
        /// about their middles); null for a spark that has only just left.
        /// </summary>
        public (Box Box, float Degrees)? SparkTail(VPoint head, float r, VPoint end)
        {
            float dx = head.X - end.X, dy = head.Y - end.Y;
            float length = (float)Math.Sqrt((dx * dx) + (dy * dy));
            if (length <= 0.5f)
            {
                return null;
            }

            float kx = length / SparkTailLength, ky = r / SparkRadius;
            Box rest = SparkTailBox;
            float ox = rest.CenterX * kx, oy = rest.CenterY * ky;
            float cos = dx / length, sin = dy / length;
            Box box = Box.FromCenter(head.X + (ox * cos) - (oy * sin), head.Y + (ox * sin) + (oy * cos), rest.Width * kx, rest.Height * ky);
            return (box, (float)(Math.Atan2(dy, dx) * 180.0 / Math.PI));
        }

        /// <summary>The radius of a spark's orb at its start (the sprites' size, <see cref="SparkOrbPicture"/>).</summary>
        public float SparkRadius => Math.Max(5f, _board.Cell * 0.4f);

        /// <summary>The spark tail's length in its picture (stretched from the tail's end to the head when drawn).</summary>
        public float SparkTailLength => SparkRadius * 4f;

        /// <summary>The spark tail's picture box with its head at (0, 0), lying along X to the left (unturned).</summary>
        public Box SparkTailBox
        {
            get
            {
                float r = SparkRadius;
                float m = r * 1.6f;
                float half = (r * 1.05f) + m;
                return new Box(-SparkTailLength - m, -half, m, half);
            }
        }

        /// <summary>The cache key of a spark's tail of <paramref name="color"/>.</summary>
        public string SparkTailKey(Rgba color) => Slot + "/tail/" + Hex(color) + "/" + SparkRadius.ToString("0.0", CultureInfo.InvariantCulture);

        /// <summary>A spark tail's picture (<see cref="BudArt.DrawSparkTail"/> over <see cref="SparkTailBox"/>).</summary>
        public byte[] SparkTailPicture(int width, int height, Rgba color)
        {
            Box box = SparkTailBox;
            float r = SparkRadius;
            float length = SparkTailLength;
            return Raster(box, width, height, cv =>
            {
                cv.Translate(-length, 0f);
                BudArt.DrawSparkTail(cv, length, r, color);
            });
        }

        /// <summary>The spark orb's picture box round (0, 0).</summary>
        public Box SparkOrbBox
        {
            get
            {
                float e = SparkRadius * 3.3f;
                return new Box(-e, -e, e, e);
            }
        }

        public string SparkOrbKey(Rgba color) => Slot + "/orb/" + Hex(color) + "/" + SparkRadius.ToString("0.0", CultureInfo.InvariantCulture);

        /// <summary>A spark orb's picture (<see cref="BudArt.DrawSparkOrb"/> over <see cref="SparkOrbBox"/>).</summary>
        public byte[] SparkOrbPicture(int width, int height, Rgba color)
        {
            float r = SparkRadius;
            return Raster(SparkOrbBox, width, height, cv => BudArt.DrawSparkOrb(cv, 0f, 0f, r, color));
        }

        // ------------------------------------------------------------------------------------------------ sprites

        /// <summary>
        /// The size the twinkle and heart sprites are made at on this board (a twinkle's arm, a heart's size): hosts draw each one
        /// at this size scaled by <c>r / SpriteSize</c> about its middle, so a sprite is made once, not at every size it passes.
        /// </summary>
        public float SpriteSize => Math.Max(6f, _board.Cell * 0.5f);

        /// <summary>A twinkle sprite's box for arms <paramref name="r"/> long round (<paramref name="x"/>, <paramref name="y"/>): with its glow.</summary>
        public static Box TwinkleBox(float x, float y, float r) => Box.FromCenter(x, y, r * 2f * TwinkleMargin, r * 2f * TwinkleMargin);

        private const float TwinkleMargin = 1.85f;

        /// <summary>The cache key of a twinkle sprite of <paramref name="color"/>.</summary>
        public static string TwinkleKey(Rgba color) => Slot + "/twinkle/" + Hex(color);

        /// <summary>A twinkle sprite filling its picture (<see cref="BudArt.DrawTwinkle"/>), drawn at alpha 1: the host fades it.</summary>
        public static byte[] TwinklePicture(int width, int height, Rgba color)
        {
            float r = Math.Min(width, height) / 2f / TwinkleMargin;
            return Raster(new Box(0f, 0f, width, height), width, height, cv => BudArt.DrawTwinkle(cv, width / 2f, height / 2f, r, 1f, color));
        }

        /// <summary>A heart sprite's box for size <paramref name="r"/> at (<paramref name="x"/>, <paramref name="y"/>).</summary>
        public static Box HeartBox(float x, float y, float r) => Box.FromCenter(x, y - (r * 0.05f), r * 3.2f, r * 3.2f);

        public const string HeartKey = Slot + "/heart";

        /// <summary>The little heart's sprite filling its picture (<see cref="BudArt.DrawHeartlet"/>), at alpha 1.</summary>
        public static byte[] HeartPicture(int width, int height)
        {
            float r = Math.Min(width, height) / 3.2f;
            return Raster(new Box(0f, 0f, width, height), width, height, cv => BudArt.DrawHeartlet(cv, width / 2f, (height / 2f) + (r * 0.05f), r, 1f));
        }

        // ------------------------------------------------------------------------------------------------ the opening

        /// <summary>The opening's frames a second (<see cref="FramesFor"/>).</summary>
        public float FrameRate { get; }

        /// <summary>The share of the screen's resolution the opening's frames are made at (1, or less on a big bud to keep the budget).</summary>
        public float FrameScale { get; }

        /// <summary>How many frames the opening has: up to <see cref="EmptyFrom"/> (after it nothing is drawn).</summary>
        public int Frames => FramesAt(FrameRate);

        private static int FramesAt(float rate) => (int)Math.Ceiling(EmptyFrom * Seconds * rate);

        /// <summary>The bytes the opening's frames take, made at the painter's sizes (rounded up to 8 pixels).</summary>
        public long FramesBytes => BytesAt(FrameRate, FrameScale);

        private long BytesAt(float rate, float scale)
        {
            long bytes = 0;
            for (int i = 0; i < FramesAt(rate); i++)
            {
                Box box = BoxAt(i / rate / Seconds);
                bytes += (long)UiRaster.Quantize(box.Width * scale) * UiRaster.Quantize(box.Height * scale) * 4;
            }

            return bytes;
        }

        /// <summary>The box a frame at the opening's share <paramref name="q"/> is drawn in.</summary>
        public Box BoxAt(float q) => q < EarlyUntil ? EarlyBox : PictureBox;

        /// <summary>
        /// The frame rate and resolution of <paramref name="look"/>'s opening: the fastest of <see cref="FrameRates"/> whose frames
        /// stay under <see cref="BudgetBytes"/> at <see cref="FrameScaleWanted"/> of the resolution or more (at most 1), else
        /// the slowest at what the budget allows (at least <see cref="FrameScaleLeast"/>).
        /// </summary>
        private static (float Rate, float Scale) FramesFor(BudLook look)
        {
            float rate = FrameRates[FrameRates.Length - 1];
            float scale = FrameScaleLeast;
            foreach (float r in FrameRates)
            {
                float s = (float)Math.Sqrt(look.BudgetBytes / (double)look.BytesAt(r, 1f));
                rate = r;
                scale = Math.Max(FrameScaleLeast, Math.Min(1f, s));
                while (scale > FrameScaleLeast && look.BytesAt(r, scale) > look.BudgetBytes)
                {
                    scale -= 0.01f;
                }

                if (scale >= FrameScaleWanted)
                {
                    break;
                }
            }

            return (rate, scale);
        }

        // From this share of the opening on the closed bud standing in for frames not made fades.
        private const float StandInFade = 0.55f;

        /// <summary>The alpha of the closed bud standing in at the opening's share <paramref name="q"/> while no frame is made: whole until the petals would fly, gone at <see cref="EmptyFrom"/>.</summary>
        public static float StandInAlpha(float q) => Math.Max(0f, Math.Min(1f, (EmptyFrom - q) / (EmptyFrom - StandInFade)));

        /// <summary>The frame to show <paramref name="since"/> seconds into the opening (-1 before it and from <see cref="EmptyFrom"/> on: nothing to draw).</summary>
        public int FrameAt(float since)
        {
            if (since < 0f || since >= EmptyFrom * Seconds)
            {
                return -1;
            }

            int frame = (int)(since * FrameRate);
            return frame < Frames ? frame : -1;
        }

        /// <summary>The opening's share a frame shows.</summary>
        public float FrameQ(int frame) => frame / FrameRate / Seconds;

        /// <summary>
        /// Opening frame <paramref name="frame"/>: the box it is made for (its <see cref="BoxAt"/> scaled by <see cref="FrameScale"/>
        /// about its top left corner, so the host draws it under a scale of 1 / <see cref="FrameScale"/> about that corner), its
        /// key and renderer. Every part but the number, Bloom and the hearts and twinkles round him, which the host draws over it.
        /// </summary>
        public (Box Box, string Key, Func<int, int, byte[]> Render) OpenFrame(int frame)
        {
            if (frame < 0 || frame >= Frames)
            {
                return MakeFrame(frame);
            }

            _frames ??= new (Box, string, Func<int, int, byte[]>)?[Frames];
            _frames[frame] ??= MakeFrame(frame);
            return _frames[frame]!.Value;
        }

        private (Box, string, Func<int, int, byte[]>)?[]? _frames;

        private (Box Box, string Key, Func<int, int, byte[]> Render) MakeFrame(int frame)
        {
            float q = FrameQ(frame);
            Box pic = BoxAt(q);
            float s = FrameScale;
            var box = new Box(pic.Left, pic.Top, pic.Left + (pic.Width * s), pic.Top + (pic.Height * s));
            BudFrame f = Frame(q, 0, 99f, 0f);
            f.Layers = OpenLayers;
            string key = OpenKeys + _geometry + "/" + FrameRate.ToString("0", CultureInfo.InvariantCulture) + "/" + s.ToString("0.000", CultureInfo.InvariantCulture) + "/" + frame.ToString(CultureInfo.InvariantCulture);
            return (box, key, (w, h) => Render(f, pic, w, h));
        }

        /// <summary>The parts an opening frame holds (the host draws the number, Bloom and what is round him).</summary>
        public const BudLayers OpenLayers = BudLayers.All & ~(BudLayers.HeroFx | BudLayers.Sparks | BudLayers.Motes);

        /// <summary>Bloom at the opening's share <paramref name="q"/>: his shadow and picture boxes, alpha, whether he shows, and the sprites over him.</summary>
        public (Box Shadow, Box Hero, float Alpha, bool Shown) Hero(float q, List<BudSprite> items) => BudArt.HeroOf(Frame(q, 0, 99f, 0f), items);

        /// <summary>The counter's number box and alpha at the opening's share <paramref name="q"/> (the burst "0").</summary>
        public (Box Box, float Alpha) OpenNumber(float q)
        {
            BudPose pose = BudArt.PoseOf(Frame(q, 0, 99f, 0f));
            return (pose.Number, pose.NumberAlpha);
        }

        // ------------------------------------------------------------------------------------------------ rendering

        /// <summary>
        /// <paramref name="f"/> drawn by the kit's raster over <paramref name="box"/> (screen pixels) into a picture of
        /// <paramref name="width"/> × <paramref name="height"/> (straight RGBA); the counter's number and Bloom are left to the host.
        /// </summary>
        public static byte[] Render(BudFrame f, Box box, int width, int height) =>
            Raster(box, width, height, cv => BudArt.Draw(cv, f, NoOverlay.Instance));

        private static byte[] Raster(Box box, int width, int height, Action<IVectorCanvas> draw)
        {
            float sx = width / Math.Max(1f, box.Width);
            float sy = height / Math.Max(1f, box.Height);
            var raster = new VectorRaster(width, height, box.Left, box.Top, sx);
            if (Math.Abs(sy - sx) > 1e-4f)
            {
                raster.Scale(1f, sy / sx, box.Left, box.Top);
            }

            draw(raster);
            return raster.ToRgba();
        }

        private static string Hex(Rgba c) => c.R.ToString("x2", CultureInfo.InvariantCulture) + c.G.ToString("x2", CultureInfo.InvariantCulture) + c.B.ToString("x2", CultureInfo.InvariantCulture) + c.A.ToString("x2", CultureInfo.InvariantCulture);

        /// <summary>The host's parts left out of a picture: no number, no Bloom.</summary>
        private sealed class NoOverlay : IBudOverlay
        {
            public static readonly NoOverlay Instance = new NoOverlay();

            public void Number(Box box, int left, float alpha)
            {
            }

            public void Hero(Box shadow, Box hero, float alpha)
            {
            }
        }
    }
}
