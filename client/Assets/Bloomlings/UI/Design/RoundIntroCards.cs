using System;
using System.Collections.Generic;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Variants;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>Whether an introduction card explains a mechanic (its first meeting) or reminds of it (its second).</summary>
    public enum RoundIntroKind
    {
        /// <summary>The first meeting (L6 hidden pods, L11 links, L16 the bridge, L61 the latch, L101 the channel, L121 the shutters, L201 the repair, L251 the bud, L351 the well): the explanation card.</summary>
        Explanation,

        /// <summary>The second meeting (L8, L13, L18, L63, L103, L123, L203, L253, L353): a short reminder card.</summary>
        Reminder,
    }

    /// <summary>What an introduction card shows above its lines (the host draws it from the kit's pieces).</summary>
    public enum RoundIntroPicture
    {
        /// <summary>A pod with "?" beside the same pod revealed (and glowing, <see cref="RoundLook.RevealGlow"/>).</summary>
        HiddenPod,

        /// <summary>Two pods side by side joined by the link tube (<see cref="LinkTube"/>), each half in its pod's colour.</summary>
        LinkedPair,

        /// <summary>A strip of stream with a plank across it (<see cref="UiRaster.Water"/>, the bridge's plank).</summary>
        Bridge,

        /// <summary>
        /// The hero of the held pod's colour holding the padlock in that colour in the pod's place (<see cref="RoundLook.HeroCell"/>) beside
        /// a patch of the board with its key standing upright and turning over its cell between cubes
        /// (<see cref="UiRaster.UprightKey"/>; 17 §8, the owner's look of 2026-11-02, laid out by <see cref="RoundIntroLatch"/>); in
        /// a loop (<see cref="RoundIntroLatch.Since"/>) the key flies to the keyhole, the padlock opens and the hero steps aside from
        /// the pod.
        /// </summary>
        Latch,

        /// <summary>
        /// A patch of the board with the water channel (17 §8 «Drop Водный канал», FR-069; the owner's look A of 2026-11-05, laid out
        /// by <see cref="RoundIntroChannel"/>): the spring, a stream between cubes and an exit; in a loop the exits call, one is
        /// chosen, the water runs to it and a walker's bubble rides it.
        /// </summary>
        Channel,

        /// <summary>
        /// A patch of the board with a crate lid over cubes and its tag (17 §8 «Twig Деревянные створки», FR-070; the owner's look B
        /// of 2026-11-05, laid out by <see cref="RoundIntroShutters"/>): in a loop the tag counts down and the slats pop off.
        /// </summary>
        Shutters,

        /// <summary>
        /// A short row of cubes over the places, the fifth boarded up with its tag (17 §8 «Twig Ремонт пятого места», FR-071; the
        /// owner's look B of 2026-12-13, laid out by <see cref="RoundIntroRepair"/>): in a loop the tag counts the amber cubes as
        /// they go, then Twig hammers and the planks pop off.
        /// </summary>
        Repair,

        /// <summary>
        /// A patch of the board under Bloom's closed bud with its counter (17 §8 «Bloom Закрытый бутон», FR-072; the owner's look A
        /// of 2026-12-24, laid out by <see cref="RoundIntroBud"/>): in a loop cubes of every colour go round it, each one's spark
        /// flying to the counter, which counts down; at zero Bloom hops in and the bud opens as a lotus over ordinary cubes.
        /// </summary>
        Bud,

        /// <summary>
        /// A patch of the board with Drop's well (17 §8 «Drop Колодец», FR-073; the owner's look B1 of 2026-12-27, laid out by
        /// <see cref="RoundIntroWell"/>): in a loop Bloomlings of its colour come and jump in, its number falls and its water rises; at
        /// zero Drop bobs up, the stones hop off and the place is free.
        /// </summary>
        Well,

        /// <summary>
        /// A place between two columns on green beds, and Bloom (17 §8 «Bloom Семечко», FR-074; the owner's look A of 2026-12-28, laid
        /// out by <see cref="RoundIntroSeed"/>): in a loop the pod with the sprout does its work, its sprout hops into Bloom's hands,
        /// both columns show where the new pod may stand and it is planted on one.
        /// </summary>
        Seed,
    }

    /// <summary>
    /// The channel card's picture (<see cref="RoundIntroPicture.Channel"/>), the same in both builds: a small board of its own
    /// (<see cref="Board"/>, only its surface and cubes drawn) with a spring at its left, two exits and their routes, laid out
    /// in the card's area; <see cref="Pose"/> and <see cref="Bubble"/> play its loop.
    /// </summary>
    public sealed class RoundIntroChannel
    {
        /// <summary>One loop of the card's picture, in seconds.</summary>
        public const float LoopSeconds = 4f;

        /// <summary>When in the loop the right exit is chosen.</summary>
        public const float ChooseAt = 1.4f;

        /// <summary>When in the loop the walker's bubble starts its ride, and how long it rides.</summary>
        public const float RideAt = 2.5f;

        public const float RideSeconds = 1f;

        private static readonly string[] Rows =
        {
            "###########",
            "#GGGGGGGG.#",
            "#.........#",
            "#BBBBBBBBB#",
            "###########",
        };

        private RoundIntroChannel(RoundBoardLayout board, RoundChannel channel)
        {
            Board = board;
            Look = ChannelLook.For(board, channel)!;
        }

        /// <summary>The picture's small board (its <see cref="RoundBoardLayout.Surface"/> and cubes are drawn).</summary>
        public RoundBoardLayout Board { get; }

        public ChannelLook Look { get; }

        /// <summary>The picture laid out in <paramref name="area"/>.</summary>
        public static RoundIntroChannel In(Box area)
        {
            var rows = new List<string>(Rows);
            rows.Reverse();
            int w = Rows[0].Length;
            int at(int x, int yTop) => ((Rows.Length - 1 - yTop) * w) + x;
            var straight = new List<int>();
            for (int x = 1; x <= 9; x++)
            {
                straight.Add(at(x, 2));
            }

            var up = new List<int>();
            for (int x = 1; x <= 8; x++)
            {
                up.Add(at(x, 2));
            }

            up.Add(at(9, 2));
            up.Add(at(9, 1));
            var channel = new RoundChannel(at(1, 2), new[] { new RoundChannelExit(at(9, 1), up, 1000), new RoundChannelExit(at(9, 2), straight, 1000) });
            float cell = Math.Min(area.Width / (w + 1f), area.Height / 4.6f);
            var box = Box.FromCenter(area.CenterX, area.CenterY, cell * (w + 1.4f), cell * 4.4f);
            RoundBoardLayout board = RoundBoardLayout.Fit(box, w, Rows.Length, rows, Array.Empty<int>(), null);
            return new RoundIntroChannel(board, channel);
        }

        /// <summary>The material of the cubes at <paramref name="cell"/>, or -1.</summary>
        public int MaterialOf(int cell) => Board.MaterialOf(cell);

        /// <summary>The channel's look <paramref name="seconds"/> into the card (its loop): calling, then the straight exit chosen.</summary>
        public static ChannelPose Pose(float seconds)
        {
            float t = seconds % LoopSeconds;
            if (t < ChooseAt)
            {
                return new ChannelPose(Math.Min(1f, t / ChannelLook.AwakeSeconds), t > 0.3f, RoundBoardLayout.BridgePulse(t), -1, 0f, -1f);
            }

            float since = t - ChooseAt;
            float k = Math.Min(1f, since / ChannelLook.RunSeconds);
            return new ChannelPose(1f, false, 0f, 1, k * k * (3f - (2f * k)), since);
        }

        /// <summary>The walker's bubble <paramref name="seconds"/> into the card, while it rides the chosen route.</summary>
        public bool Bubble(float seconds, out Box bubble)
        {
            float t = seconds % LoopSeconds;
            bubble = default;
            if (t < RideAt || t >= RideAt + RideSeconds)
            {
                return false;
            }

            float k = (t - RideAt) / RideSeconds;
            ChannelPath path = Look.RouteCells(1);
            (float x, float y) = Look.Screen(path.PointAt(path.Length * k * k * (3f - (2f * k))));
            float d = Board.Cell * ChannelLook.BubbleCells * (0.55f + (0.45f * Math.Min(1f, Math.Min(k, 1f - k) / 0.12f)));
            bubble = Box.FromCenter(x, y - (Board.Cell * 0.12f), d, d);
            return true;
        }

        /// <summary>The bubble's material (a Drop's water blue).</summary>
        public const int BubbleMaterial = 2;
    }

    /// <summary>
    /// The shutters card's picture (<see cref="RoundIntroPicture.Shutters"/>), the same in both builds: a small board of its own
    /// with a crate lid over a block of cubes counting the green ones round it (<see cref="Look"/>); in a loop the tag counts
    /// down from <see cref="Count"/> as the green cubes go, then the slats pop off.
    /// </summary>
    public sealed class RoundIntroShutters
    {
        /// <summary>One loop of the card's picture, in seconds.</summary>
        public const float LoopSeconds = 4f;

        /// <summary>The tag's count at the loop's start.</summary>
        public const int Count = 4;

        /// <summary>When the tag counts each cube (seconds into the loop).</summary>
        public const float FirstCount = 0.6f;

        public const float CountStep = 0.45f;

        private static readonly string[] Rows =
        {
            "#########",
            "#GGGGGGG#",
            "#GYYYYYG#",
            "#GYYYYYG#",
            "#GGGGGGG#",
            "#########",
        };

        private RoundIntroShutters(RoundBoardLayout board, ShutterLook look, int[] counted)
        {
            Board = board;
            Look = look;
            Counted = counted;
        }

        /// <summary>The picture's small board (its surface and cubes are drawn).</summary>
        public RoundBoardLayout Board { get; }

        public ShutterLook Look { get; }

        /// <summary>The green cubes the tag counts, in the order they go.</summary>
        public IReadOnlyList<int> Counted { get; }

        /// <summary>The picture laid out in <paramref name="area"/>; <paramref name="tagMin"/> the tag's least size.</summary>
        public static RoundIntroShutters In(Box area, float tagMin)
        {
            var rows = new List<string>(Rows);
            rows.Reverse();
            int w = Rows[0].Length;
            int at(int x, int yTop) => ((Rows.Length - 1 - yTop) * w) + x;
            var cells = new List<int>();
            for (int y = 2; y <= 3; y++)
            {
                for (int x = 2; x <= 6; x++)
                {
                    cells.Add(at(x, y));
                }
            }

            cells.Sort();
            var shutter = new RoundShutter(cells, 'G', Count);
            float cell = Math.Min(area.Width / (w + 1f), area.Height / 5.6f);
            var box = Box.FromCenter(area.CenterX, area.CenterY, cell * (w + 1.2f), cell * 5.4f);
            RoundBoardLayout board = RoundBoardLayout.Fit(box, w, Rows.Length, rows, Array.Empty<int>(), null);
            int[] counted = { at(1, 4), at(2, 4), at(3, 4), at(4, 4) };
            return new RoundIntroShutters(board, ShutterLook.Of(board, shutter, 0, tagMin), counted);
        }

        /// <summary>How many of <see cref="Counted"/> are gone <paramref name="seconds"/> into the card.</summary>
        public static int Gone(float seconds)
        {
            float t = seconds % LoopSeconds;
            return t < FirstCount ? 0 : Math.Min(Count, 1 + (int)((t - FirstCount) / CountStep));
        }

        /// <summary>Seconds since the last count (negative before the first).</summary>
        public static float SinceCount(float seconds)
        {
            float t = seconds % LoopSeconds;
            int gone = Gone(seconds);
            return gone == 0 ? -1f : t - (FirstCount + ((gone - 1) * CountStep));
        }

        /// <summary>The opening's share <paramref name="seconds"/> into the card (0 while closed).</summary>
        public static float Open(float seconds)
        {
            float t = seconds % LoopSeconds;
            float at = FirstCount + ((Count - 1) * CountStep) + 0.3f;
            return ShutterLook.OpenShare(t - at);
        }
    }

    /// <summary>
    /// The repair card's picture (<see cref="RoundIntroPicture.Repair"/>), the same in both builds: a small board of its own with
    /// a row of amber cubes (<see cref="Board"/>) over a row of five places (<see cref="Plates"/>), the fifth boarded up with the
    /// tag (<see cref="RepairLook"/>); in a loop the tag counts down from <see cref="Count"/> as the cubes go, each one's spark
    /// flying to it, then Twig repairs the place.
    /// </summary>
    public sealed class RoundIntroRepair
    {
        /// <summary>One loop of the card's picture, in seconds.</summary>
        public const float LoopSeconds = 5.6f;

        /// <summary>The tag's count at the loop's start.</summary>
        public const int Count = 5;

        /// <summary>The counted material (Twig's amber).</summary>
        public const char Code = 'A';

        /// <summary>When the tag counts each cube (seconds into the loop).</summary>
        public const float FirstCount = 0.6f;

        public const float CountStep = 0.4f;

        /// <summary>When the repair starts (seconds into the loop): a little after the last cube's spark lands.</summary>
        public const float RepairAt = FirstCount + ((Count - 1) * CountStep) + 0.65f;

        private static readonly string[] Rows =
        {
            "#######",
            "#AAAAA#",
            "#######",
        };

        private RoundIntroRepair(RoundBoardLayout board, IReadOnlyList<Box> plates, int[] counted)
        {
            Board = board;
            Plates = plates;
            Counted = counted;
        }

        /// <summary>The picture's small board (its surface and cubes are drawn).</summary>
        public RoundBoardLayout Board { get; }

        /// <summary>The five places' plates, left to right; the last is the broken one.</summary>
        public IReadOnlyList<Box> Plates { get; }

        /// <summary>The broken place's plate.</summary>
        public Box Broken => Plates[Plates.Count - 1];

        /// <summary>The cubes the tag counts, in the order they go.</summary>
        public IReadOnlyList<int> Counted { get; }

        /// <summary>The counted material.</summary>
        public static RoundMaterial Material => RoundMaterial.Of(Code);

        /// <summary>The picture laid out in <paramref name="area"/>.</summary>
        public static RoundIntroRepair In(Box area)
        {
            var rows = new List<string>(Rows);
            rows.Reverse();
            int w = Rows[0].Length;
            float cell = Math.Min(area.Width / (w + 1f), area.Height * 0.4f / 3.2f);
            var box = Box.FromCenter(area.CenterX, area.Top + (area.Height * 0.2f), cell * (w + 0.2f), cell * 3.2f);
            RoundBoardLayout board = RoundBoardLayout.Fit(box, w, Rows.Length, rows, Array.Empty<int>(), null);
            float ps = Math.Min(area.Width / 6f, area.Height * 0.4f);
            float gap = ps * 0.12f;
            float left = area.CenterX - (((5f * ps) + (4f * gap)) / 2f);
            float cy = area.Bottom - (ps * 0.62f);
            var plates = new Box[5];
            for (int k = 0; k < 5; k++)
            {
                plates[k] = Box.FromCenter(left + (ps / 2f) + (k * (ps + gap)), cy, ps, ps);
            }

            var counted = new int[Count];
            for (int k = 0; k < Count; k++)
            {
                counted[k] = w + 1 + k;
            }

            return new RoundIntroRepair(board, plates, counted);
        }

        /// <summary>How many of <see cref="Counted"/> are gone <paramref name="seconds"/> into the card.</summary>
        public static int Gone(float seconds)
        {
            float t = seconds % LoopSeconds;
            return t < FirstCount ? 0 : Math.Min(Count, 1 + (int)((t - FirstCount) / CountStep));
        }

        /// <summary>Seconds since the last count (negative before the first).</summary>
        public static float SinceCount(float seconds)
        {
            float t = seconds % LoopSeconds;
            int gone = Gone(seconds);
            return gone == 0 ? -1f : t - (FirstCount + ((gone - 1) * CountStep));
        }

        /// <summary>The repair's progress <paramref name="seconds"/> into the card (-1 before it, 1 once it has played).</summary>
        public static float Progress(float seconds) => RepairLook.Progress((seconds % LoopSeconds) - RepairAt);

        /// <summary>The counted cubes' sparks <paramref name="seconds"/> into the card.</summary>
        public void Sparks(float seconds, List<Box> into)
        {
            into.Clear();
            float t = seconds % LoopSeconds;
            for (int k = 0; k < Gone(seconds); k++)
            {
                Box? spark = RepairLook.Spark(Broken, Board.CellBox(Counted[k]), t - (FirstCount + (k * CountStep)), Board.Cell);
                if (spark.HasValue)
                {
                    into.Add(spark.Value);
                }
            }
        }
    }

    /// <summary>
    /// The bud card's picture (<see cref="RoundIntroPicture.Bud"/>), the same in both builds: a small board of its own
    /// (<see cref="Board"/>) with a ring of cubes of five colours round a 5×4 patch under Bloom's closed bud (<see cref="Look"/>,
    /// cut to the card's picture); in a loop the cubes of the ring go one after another, whatever their colour, the counter
    /// counts down from <see cref="Count"/> as each spark lands, and at zero the bud opens; the patch's cubes are then ordinary.
    /// </summary>
    public sealed class RoundIntroBud
    {
        /// <summary>One loop of the card's picture, in seconds.</summary>
        public const float LoopSeconds = 6.6f;

        /// <summary>The counter's count at the loop's start: any colour counts.</summary>
        public const int Count = 6;

        /// <summary>When the counter counts each cube (seconds into the loop).</summary>
        public const float FirstCount = 0.6f;

        public const float CountStep = 0.4f;

        /// <summary>When the bud opens (seconds into the loop): a little after the last cube's spark lands.</summary>
        public const float OpenAt = FirstCount + ((Count - 1) * CountStep) + 0.65f;

        private static readonly string[] Rows =
        {
            "#############",
            "#ROGBYROGBYR#",
            "#GBRPPPPPOGB#",
            "#BYOPPPPPRYO#",
            "#YGBPPPPPGBR#",
            "#ORYPPPPPYOG#",
            "#BGROYBGROYB#",
            "#############",
        };

        private RoundIntroBud(Box area, RoundBoardLayout board, BudLook look, int[] counted)
        {
            Area = area;
            Board = board;
            Look = look;
            Counted = counted;
        }

        /// <summary>The card's picture area it is laid out in.</summary>
        public Box Area { get; }

        /// <summary>The picture's small board (its surface and cubes are drawn).</summary>
        public RoundBoardLayout Board { get; }

        /// <summary>The bud over the patch.</summary>
        public BudLook Look { get; }

        /// <summary>The ring's cubes the counter counts, in the order they go (of every colour).</summary>
        public IReadOnlyList<int> Counted { get; }

        /// <summary>The picture laid out in <paramref name="area"/> (its opening cut to it).</summary>
        public static RoundIntroBud In(Box area)
        {
            var rows = new List<string>(Rows);
            rows.Reverse();
            int w = Rows[0].Length;
            int at(int x, int yTop) => ((Rows.Length - 1 - yTop) * w) + x;
            var cells = new List<int>();
            for (int y = 2; y <= 5; y++)
            {
                for (int x = 4; x <= 8; x++)
                {
                    cells.Add(at(x, y));
                }
            }

            cells.Sort();
            float cell = Math.Min(area.Width / (w + 1f), area.Height / (Rows.Length + 0.6f));
            var box = Box.FromCenter(area.CenterX, area.CenterY, cell * (w + 1.2f), cell * (Rows.Length + 0.4f));
            RoundBoardLayout board = RoundBoardLayout.Fit(box, w, Rows.Length, rows, Array.Empty<int>(), null);
            int[] counted = { at(3, 3), at(6, 6), at(9, 2), at(3, 5), at(10, 4), at(6, 1) };
            var colors = new List<Rgba>();
            foreach (char code in "ROGBYP")
            {
                colors.Add(RoundLook.ColorOf(RoundMaterial.IndexOf(code)));
            }

            return new RoundIntroBud(area, board, BudLook.Of(board, new RoundBud(cells, Count), 0, colors, area), counted);
        }

        /// <summary>How many of <see cref="Counted"/> are gone <paramref name="seconds"/> into the card.</summary>
        public static int Gone(float seconds)
        {
            float t = seconds % LoopSeconds;
            return t < FirstCount ? 0 : Math.Min(Count, 1 + (int)((t - FirstCount) / CountStep));
        }

        /// <summary>Seconds since the last count (large before the first).</summary>
        public static float SinceCount(float seconds)
        {
            float t = seconds % LoopSeconds;
            int gone = Gone(seconds);
            return gone == 0 ? 99f : t - (FirstCount + ((gone - 1) * CountStep));
        }

        /// <summary>Seconds into the opening <paramref name="seconds"/> into the card (-1 while closed).</summary>
        public static float OpenSince(float seconds)
        {
            float t = (seconds % LoopSeconds) - OpenAt;
            return t < 0f ? -1f : t;
        }

        /// <summary>The counted cubes' sparks <paramref name="seconds"/> into the card: each one's cell, seconds since it went and colour.</summary>
        public void Sparks(float seconds, List<(Box From, float Since, Rgba Color)> into)
        {
            into.Clear();
            float t = seconds % LoopSeconds;
            for (int k = 0; k < Gone(seconds); k++)
            {
                float since = t - (FirstCount + (k * CountStep));
                if (since >= 0f && since <= BudLook.SparkSeconds)
                {
                    int m = Board.MaterialOf(Counted[k]);
                    into.Add((Board.CellBox(Counted[k]), since, m >= 0 ? RoundLook.ColorOf(m) : Rgba.White));
                }
            }
        }
    }

    /// <summary>
    /// The well card's picture (<see cref="RoundIntroPicture.Well"/>), the same in both builds: a small board of its own
    /// (<see cref="Board"/>) with Drop's well (<see cref="Look"/>) between cubes of other colours and a way along its bottom row; in a
    /// loop <see cref="Count"/> Bloomlings of the well's colour come from both sides, one after another, and jump in, then the
    /// well's finish plays and its place stays free for a moment.
    /// </summary>
    public sealed class RoundIntroWell
    {
        /// <summary>The well's number at the loop's start.</summary>
        public const int Count = 5;

        /// <summary>When the first Bloomling falls into the water (seconds into the loop), and how long after it each next one.</summary>
        public const float FirstCount = 1.3f;

        public const float CountStep = 0.62f;

        /// <summary>When the well is full: with the last one.</summary>
        public const float OpenAt = FirstCount + ((Count - 1) * CountStep);

        /// <summary>One loop of the card's picture, in seconds: its place stays free for the last of it.</summary>
        public const float LoopSeconds = OpenAt + WellLook.Seconds + 0.9f;

        /// <summary>How long a Bloomling walks along the way to the well.</summary>
        public const float WalkSeconds = 0.8f;

        private const char Code = 'N';

        private static readonly string[] Rows =
        {
            "#############",
            "#GYR.....RYG#",
            "#YRG.....GRY#",
            "#RGY.....YGR#",
            "#GYR.....RYG#",
            "#YRG.....GRY#",
            "#...........#",
            "#############",
        };

        private readonly List<WellJumper> _jumpers = new List<WellJumper>();
        private readonly List<WellItem> _well = new List<WellItem>();

        private RoundIntroWell(Box area, RoundBoardLayout board, WellLook look)
        {
            Area = area;
            Board = board;
            Look = look;
        }

        /// <summary>The card's picture area it is laid out in.</summary>
        public Box Area { get; }

        /// <summary>The picture's small board (its surface and cubes are drawn).</summary>
        public RoundBoardLayout Board { get; }

        public WellLook Look { get; }

        /// <summary>The picture laid out in <paramref name="area"/>.</summary>
        public static RoundIntroWell In(Box area)
        {
            var rows = new List<string>(Rows);
            rows.Reverse();
            int w = Rows[0].Length;
            var cells = new List<int>();
            for (int y = 1; y <= 5; y++)
            {
                for (int x = 4; x <= 8; x++)
                {
                    cells.Add(((Rows.Length - 1 - y) * w) + x);
                }
            }

            cells.Sort();
            float cell = Math.Min(area.Width / (w + 1f), area.Height / (Rows.Length + 0.6f));
            var box = Box.FromCenter(area.CenterX, area.CenterY, cell * (w + 1.2f), cell * (Rows.Length + 0.4f));
            RoundBoardLayout board = RoundBoardLayout.Fit(box, w, Rows.Length, rows, Array.Empty<int>(), null);
            return new RoundIntroWell(area, board, WellLook.Of(board, new RoundWell(cells, Code, Count), 0));
        }

        /// <summary>How many are in the well <paramref name="seconds"/> into the card.</summary>
        public static int Fallen(float seconds)
        {
            float t = seconds % LoopSeconds;
            return t < FirstCount ? 0 : Math.Min(Count, 1 + (int)((t - FirstCount) / CountStep));
        }

        /// <summary>Everything over the cubes <paramref name="seconds"/> into the card, in drawing order (<see cref="WellItem"/>).</summary>
        public void Items(float seconds, List<WellItem> into)
        {
            float t = seconds % LoopSeconds, size = Look.WalkerPixels;
            float fill = 0f;
            into.Clear();
            _jumpers.Clear();
            _well.Clear();
            for (int k = 0; k < Count; k++)
            {
                float at = FirstCount + (k * CountStep), jump = at - WellLook.JumpSeconds, since = t - at;
                (float x, float y) = Board.Point((1 * Board.Width) + 6);
                float side = k % 2 == 0 ? -1f : 1f;
                x += side * Board.Cell * 0.7f;
                fill += Motion.Smooth(since / WellLook.RiseSeconds) / Count;
                if (t >= jump && since < WellLook.SplashSeconds)
                {
                    _jumpers.Add(new WellJumper(k, x, y, size, Motion.Clamp01((t - jump) / WellLook.JumpSeconds), since < 0f ? -1f : since));
                }

                float walked = (t - (jump - WalkSeconds)) / WalkSeconds;
                if (walked > 0f && t < jump)
                {
                    // Small even steps from the way's end to the well's edge.
                    float step = (float)Math.Abs(Math.Sin(walked * Math.PI * 4f));
                    float from = Board.Point((1 * Board.Width) + (side < 0f ? 1 : Board.Width - 2)).X;
                    float foot = y + (size * 0.5f) - (step * size * 0.16f), w = size * (1.05f - (0.07f * step)), h = size * (0.95f + (0.07f * step));
                    float cx = Motion.Mix(from, x, walked);
                    _well.Add(new WellItem(WellPiece.Walker, new Box(cx - (w * 0.5f), foot - h, cx + (w * 0.5f), foot), Motion.Clamp01(walked * 6f)));
                }
            }

            int done = Fallen(seconds);
            float q = (t - OpenAt) / WellLook.Seconds;
            if (q < 1f)
            {
                Look.Items(Count - done, fill, q < 0f ? -1f : q, done == 0 ? 99f : t - (FirstCount + ((done - 1) * CountStep)), seconds, _jumpers, into);
            }

            into.AddRange(_well);
        }
    }

    /// <summary>One pod of the seed card's columns: its place, material, number, whether it is drawn as a waiting one, and how clear it is.</summary>
    public readonly struct RoundIntroPod
    {
        public RoundIntroPod(Box place, int material, int count, bool waiting, float alpha)
        {
            Place = place;
            Material = material;
            Count = count;
            Waiting = waiting;
            Alpha = alpha;
        }

        public Box Place { get; }

        public int Material { get; }

        public int Count { get; }

        public bool Waiting { get; }

        public float Alpha { get; }
    }

    /// <summary>
    /// The seed card's picture (<see cref="RoundIntroPicture.Seed"/>), the same in both builds: the pod with the sprout in a waiting
    /// place (<see cref="Plate"/>), a column on a green bed at each side of it and Bloom at the right (<see cref="Look"/>); in a loop its
    /// number falls to nothing, the sprout hops into her hands and grows, the columns make room, and it is planted on the left one.
    /// </summary>
    public sealed class RoundIntroSeed
    {
        /// <summary>The first pod's number at the loop's start; one goes every <see cref="CountStep"/> from <see cref="FirstCount"/> on.</summary>
        public const int Count = 4;

        public const float FirstCount = 0.6f, CountStep = 0.35f;

        /// <summary>When its work is done and the sprout leaves it (seconds into the loop), when the planting opens and when it is planted.</summary>
        public const float DoneAt = FirstCount + ((Count - 1) * CountStep);

        public const float ChooseAt = DoneAt + SeedLook.HopSeconds + 0.05f;

        public const float PlantAt = ChooseAt + 1.5f;

        /// <summary>One loop of the card's picture, in seconds.</summary>
        public const float LoopSeconds = PlantAt + SeedLook.FlySeconds + SeedLook.SettleSeconds + 1.2f;

        private const int Rows = 2;
        private const float Gap = 0.12f, RoomSeconds = 0.3f;

        private static readonly (char Code, int Count)[][] Columns =
        {
            new[] { ('G', 18), ('Y', 12) },
            new[] { ('V', 16), ('A', 20) },
        };

        private readonly Box[] _tops;

        private RoundIntroSeed(Box area, Box plate, Box[] tops, SeedLook look)
        {
            Area = area;
            Plate = plate;
            Look = look;
            _tops = tops;
        }

        /// <summary>The card's picture area it is laid out in.</summary>
        public Box Area { get; }

        /// <summary>The waiting place the first pod works in.</summary>
        public Box Plate { get; }

        public SeedLook Look { get; }

        /// <summary>The first pod's material: what it carries is another colour.</summary>
        public static int Material { get; } = RoundMaterial.IndexOf('E');

        /// <summary>The picture laid out in <paramref name="area"/>.</summary>
        public static RoundIntroSeed In(Box area)
        {
            // In pods: two columns and the place between them, Bloom beside them; the beds' leaves over the top row.
            float u = Math.Min(area.Width / 6.6f, area.Height / 2.75f);
            float left = area.CenterX - (3.3f * u), top = area.CenterY - (((2f + Gap) * u) / 2f) + (0.12f * u);
            Box Top(float x) => new Box(left + (x * u), top, left + ((x + 1f) * u), top + u);
            Box[] tops = { Top(0.2f), Top(3.1f) };
            float bottom = top + ((Rows + ((Rows - 1) * Gap)) * u);
            Box plate = Box.FromCenter(left + (2.15f * u), top + (((2f + Gap) * u) / 2f), 1.3f * u, 1.3f * u);
            float hero = 2.05f * u;
            Box cell = RoundLook.HeroCell(new Box(left + (5.5f * u) - (hero * 0.5f), bottom + (0.12f * u) - hero, left + (5.5f * u) + (hero * 0.5f), bottom + (0.12f * u)));
            var look = new SeedLook(0, RoundMaterial.IndexOf('P'), 9, tops[0], tops[1], bottom, cell, area.Bottom + u);
            return new RoundIntroSeed(area, plate, tops, look);
        }

        /// <summary>What the first pod still has to do <paramref name="seconds"/> into the card: 0 once it is gone.</summary>
        public static int Left(float seconds)
        {
            float t = seconds % LoopSeconds;
            return t < FirstCount ? Count : Math.Max(0, Count - 1 - (int)((t - FirstCount) / CountStep));
        }

        /// <summary>Where its seed is in its story then; Bloom stands there all along.</summary>
        public SeedMoment Moment(float seconds)
        {
            float t = seconds % LoopSeconds;
            return new SeedMoment(t - DoneAt, t < PlantAt ? t - ChooseAt : -1f, t - PlantAt, 0, ReferenceGameplayRegions.SlotTile(Plate), 0f, 1f);
        }

        /// <summary>The columns' pods then, the lower ones first: a row down while there is room for the new one, which stands on the left ones at the end.</summary>
        public void Pods(float seconds, List<RoundIntroPod> into)
        {
            into.Clear();
            float t = seconds % LoopSeconds, u = _tops[0].Height, planted = t - PlantAt;
            bool stands = planted >= SeedLook.FlySeconds + SeedLook.SettleSeconds;
            for (int c = 0; c < 2; c++)
            {
                float room = Motion.Glide(t, ChooseAt, RoomSeconds) * (c == 0 ? 1f : 1f - Motion.Glide(planted, 0.15f, RoomSeconds));
                for (int k = Rows - 1; k >= 0; k--)
                {
                    float row = k + room, clear = Motion.Clamp01(1f - ((row - (Rows - 1)) * 4f)); // gone before it leaves the picture
                    if (clear > 0f)
                    {
                        bool under = k > 0 || (c == 0 && planted >= SeedLook.FlySeconds * 0.8f);
                        into.Add(new RoundIntroPod(_tops[c].Offset(0f, row * (1f + Gap) * u), RoundMaterial.IndexOf(Columns[c][k].Code), Columns[c][k].Count, under, clear));
                    }
                }
            }

            if (stands)
            {
                into.Add(new RoundIntroPod(_tops[0], Look.Material, Look.Count, false, 1f));
            }
        }
    }

    /// <summary>
    /// The latch card's picture (<see cref="RoundIntroPicture.Latch"/>), the same in both builds: the held pod's place at the
    /// left with the hero of its colour and his padlock in it, a patch of the board at the right with cubes round an empty cell in its
    /// bottom row and the upright key over it, in the pod's colour.
    /// </summary>
    public sealed class RoundIntroLatch
    {
        /// <summary>The locked pod's material (the key's colour).</summary>
        public const int Material = 2;

        /// <summary>The locked pod's number.</summary>
        public const int Count = 9;

        /// <summary>One loop of the card's picture, in seconds: the latch closed for <see cref="ClosedSeconds"/>, then its opening and a pause.</summary>
        public const float LoopSeconds = 3f;

        /// <summary>How long the loop shows the latch closed, the key turning over its cell.</summary>
        public const float ClosedSeconds = 1.5f;

        /// <summary>
        /// Seconds since the loop's opening began at <paramref name="seconds"/> of the card (negative while closed): the
        /// <c>since</c> of <see cref="RoundLook.KeyFlight"/>, <see cref="RoundLook.PadlockOpen"/> and <see cref="RoundLook.HeroStep"/>.
        /// </summary>
        public static float Since(float seconds) => (seconds % LoopSeconds) - ClosedSeconds;

        private RoundIntroLatch(Box pod, Box patch, float cell, IReadOnlyList<(Box Cube, int Material)> cubes, Box keyCell)
        {
            Pod = pod;
            Patch = patch;
            Cell = cell;
            Cubes = cubes;
            KeyCell = keyCell;
        }

        /// <summary>The held pod's place (the hero's is <see cref="RoundLook.HeroCell"/> of it, the pod's cube <see cref="PodChip.Cube"/>).</summary>
        public Box Pod { get; }

        /// <summary>The patch of board surface.</summary>
        public Box Patch { get; }

        /// <summary>The patch's cell width.</summary>
        public float Cell { get; }

        /// <summary>The cubes on the patch (picture boxes, top face and front) with their materials, back rows first.</summary>
        public IReadOnlyList<(Box Cube, int Material)> Cubes { get; }

        /// <summary>The key's empty cell (its top face's box).</summary>
        public Box KeyCell { get; }

        /// <summary>The upright key's picture box over <see cref="KeyCell"/> (<see cref="RoundLook.KeyBox"/>).</summary>
        public Box KeyBox => RoundLook.KeyBox(KeyCell);

        /// <summary>The hero of the pod's colour holding its padlock (<see cref="RoundLook.LatchFamily"/>).</summary>
        public static Family Hero => RoundLook.LatchFamily(Material);

        /// <summary>The padlock's square in the hero's hands (<see cref="RoundLook.HeroLock"/>).</summary>
        public Box Lock => RoundLook.HeroLock(RoundLook.HeroCell(Pod), Hero);

        /// <summary>The picture laid out in <paramref name="area"/>.</summary>
        public static RoundIntroLatch In(Box area)
        {
            float h = area.Height;
            float pw = h * 0.7f;
            var pod = Box.FromCenter(area.Left + (area.Width * 0.25f), area.CenterY + (h * 0.12f), pw, pw);
            float cell = Math.Min(h * 0.2f, area.Width * 0.1f);
            BoardCubeLook look = BoardCubeLook.Default;
            float row = cell * look.RowShare;
            const int cols = 5;
            const int rows = 3;
            float px = area.Left + (area.Width * 0.66f);
            var patch = Box.FromCenter(px, area.CenterY + (h * 0.12f), (cols * cell) + (cell * 0.5f), (rows * row) + (cell * look.Overhang) + (cell * 0.5f));
            float left = patch.CenterX - (cols * cell / 2f);
            float top = patch.Top + (cell * 0.25f);
            var cubes = new List<(Box, int)>();
            int[] materials = { 0, 8, 0, 4, 8 };
            Box key = default;
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    var box = new Box(left + (x * cell), top + (y * row), left + ((x + 1) * cell), top + ((y + 1) * row));
                    if (y == rows - 1 && x == 2)
                    {
                        key = box;
                        continue;
                    }

                    // the bottom row's cubes left of the key are cleared: the way the Bloomlings came
                    if (y == rows - 1 && (x == 1 || x == 0))
                    {
                        continue;
                    }

                    cubes.Add((look.PictureBox(box, cell), materials[(x + (y * 2)) % materials.Length]));
                }
            }

            return new RoundIntroLatch(pod, patch, cell, cubes, key);
        }
    }

    /// <summary>
    /// One introduction card of a round level (spec 006 FR-045): its <see cref="Id"/> (to remember it was seen), the
    /// mechanic, its kind, its picture, its title and lines as <c>Strings_en.csv</c> keys (hosts read them with
    /// <c>Loc.T</c> / <c>PlaytestText.T</c>), and the key of its one button.
    /// </summary>
    public sealed class RoundIntroCard
    {
        internal RoundIntroCard(string mechanic, RoundIntroKind kind, RoundIntroPicture picture, string titleKey, IReadOnlyList<string> lineKeys)
        {
            Mechanic = mechanic;
            Kind = kind;
            Picture = picture;
            TitleKey = titleKey;
            LineKeys = lineKeys;
        }

        /// <summary>The id the save keeps once the card was shown: <c>round.intro.{mechanic}</c>, with <c>.reminder</c> for a reminder.</summary>
        public string Id => RoundIntroCards.IdOf(Mechanic, Kind == RoundIntroKind.Reminder);

        /// <summary>
        /// The mechanic: <see cref="RoundIntroCards.Hidden"/>, <see cref="RoundIntroCards.Links"/>, <see cref="RoundIntroCards.Bridge"/>,
        /// <see cref="RoundIntroCards.Latch"/>, <see cref="RoundIntroCards.Canal"/> or <see cref="RoundIntroCards.Shutters"/>.
        /// </summary>
        public string Mechanic { get; }

        public RoundIntroKind Kind { get; }

        public RoundIntroPicture Picture { get; }

        public string TitleKey { get; }

        /// <summary>The card's lines, in order: three for an explanation, one for a reminder.</summary>
        public IReadOnlyList<string> LineKeys { get; }

        /// <summary>The card's one button.</summary>
        public string ButtonKey => RoundIntroCards.ButtonKey;
    }

    /// <summary>
    /// The introduction cards of the round levels' six mechanics with a card (spec 006 FR-045, FR-066, FR-069, FR-070,
    /// contracts/presentation.md, rules 17 §9): a level whose <c>introduction</c> names a mechanic opens with that mechanic's
    /// explanation card at its first meeting (L6 hidden pods, L11 links, L16 the bridge, L61 the latch, L101 the water
    /// channel, L121 the wooden shutters, L201 Twig's repair, L251 Bloom's closed bud, L351 Drop's well, L451 Bloom's seed) and with a short reminder card at its second
    /// (<c>second: true</c>; L8, L13, L18, L63, L103, L123, L203, L253, L353, L453). Hidden cells (L51, L53) open with no card (the owner, 2026-11-01). Each card shows once (<see cref="ToShow"/> with the save's seen ids, as the
    /// game's demo cards). Content only: the level screen draws the card and records <see cref="RoundIntroCard.Id"/>.
    /// Engine-free.
    /// </summary>
    public static class RoundIntroCards
    {
        public const string Hidden = "hidden";

        public const string Links = "links";

        public const string Bridge = "bridge";

        /// <summary>
        /// The latch with its acorn key (17 §8 «Засов и жёлудь-ключ», introduced on L61 and L63 by the owner's amendment of
        /// 2026-11-01). Hidden cells (L51, L53) have no card: the player sees the «?» and the cells reveal by themselves
        /// (the owner, 2026-11-01).
        /// </summary>
        public const string Latch = "latch";

        /// <summary>The Drop water channel (17 §8 «Drop Водный канал», introduced on L101 and L103; the levels' mechanic id <c>canal</c>).</summary>
        public const string Canal = "canal";

        /// <summary>The Twig wooden shutters (17 §8 «Twig Деревянные створки», introduced on L121 and L123).</summary>
        public const string Shutters = "shutters";

        /// <summary>Twig's repair of the fifth place (17 §8 «Twig Ремонт пятого места», introduced on L201 and L203; FR-071).</summary>
        public const string Repair = "repair";

        /// <summary>Bloom's closed bud (17 §8 «Bloom Закрытый бутон», introduced on L251 and L253; FR-072).</summary>
        public const string Bud = "bud";

        /// <summary>Drop's well (17 §8 «Drop Колодец», introduced on L351 and L353; FR-073).</summary>
        public const string Well = "well";

        /// <summary>Bloom's seed (17 §8 «Bloom Семечко», introduced on L451 and L453; FR-074).</summary>
        public const string Seed = "seed";

        /// <summary>The cards' button.</summary>
        public const string ButtonKey = "round.intro.got_it";

        /// <summary>The mechanics with a card, in the order the levels meet them.</summary>
        public static IReadOnlyList<string> Mechanics { get; } = new[] { Hidden, Links, Bridge, Latch, Canal, Shutters, Repair, Bud, Well, Seed };

        private static readonly Dictionary<string, RoundIntroCard> Explanations = new Dictionary<string, RoundIntroCard>(StringComparer.Ordinal)
        {
            [Hidden] = new RoundIntroCard(Hidden, RoundIntroKind.Explanation, RoundIntroPicture.HiddenPod, "round.intro.hidden.title", new[] { "round.intro.hidden.1", "round.intro.hidden.2", "round.intro.hidden.3" }),
            [Links] = new RoundIntroCard(Links, RoundIntroKind.Explanation, RoundIntroPicture.LinkedPair, "round.intro.links.title", new[] { "round.intro.links.1", "round.intro.links.2", "round.intro.links.3" }),
            [Bridge] = new RoundIntroCard(Bridge, RoundIntroKind.Explanation, RoundIntroPicture.Bridge, "round.intro.bridge.title", new[] { "round.intro.bridge.1", "round.intro.bridge.2", "round.intro.bridge.3" }),
            [Latch] = new RoundIntroCard(Latch, RoundIntroKind.Explanation, RoundIntroPicture.Latch, "round.intro.latch.title", new[] { "round.intro.latch.1", "round.intro.latch.2", "round.intro.latch.3" }),
            [Canal] = new RoundIntroCard(Canal, RoundIntroKind.Explanation, RoundIntroPicture.Channel, "round.intro.canal.title", new[] { "round.intro.canal.1", "round.intro.canal.2", "round.intro.canal.3" }),
            [Shutters] = new RoundIntroCard(Shutters, RoundIntroKind.Explanation, RoundIntroPicture.Shutters, "round.intro.shutters.title", new[] { "round.intro.shutters.1", "round.intro.shutters.2", "round.intro.shutters.3" }),
            [Repair] = new RoundIntroCard(Repair, RoundIntroKind.Explanation, RoundIntroPicture.Repair, "round.intro.repair.title", new[] { "round.intro.repair.1", "round.intro.repair.2", "round.intro.repair.3" }),
            [Bud] = new RoundIntroCard(Bud, RoundIntroKind.Explanation, RoundIntroPicture.Bud, "round.intro.bud.title", new[] { "round.intro.bud.1", "round.intro.bud.2", "round.intro.bud.3" }),
            [Well] = new RoundIntroCard(Well, RoundIntroKind.Explanation, RoundIntroPicture.Well, "round.intro.well.title", new[] { "round.intro.well.1", "round.intro.well.2", "round.intro.well.3" }),
            [Seed] = new RoundIntroCard(Seed, RoundIntroKind.Explanation, RoundIntroPicture.Seed, "round.intro.seed.title", new[] { "round.intro.seed.1", "round.intro.seed.2", "round.intro.seed.3" }),
        };

        private static readonly Dictionary<string, RoundIntroCard> Reminders = new Dictionary<string, RoundIntroCard>(StringComparer.Ordinal)
        {
            [Hidden] = new RoundIntroCard(Hidden, RoundIntroKind.Reminder, RoundIntroPicture.HiddenPod, "round.intro.hidden.title", new[] { "round.intro.hidden.reminder" }),
            [Links] = new RoundIntroCard(Links, RoundIntroKind.Reminder, RoundIntroPicture.LinkedPair, "round.intro.links.title", new[] { "round.intro.links.reminder" }),
            [Bridge] = new RoundIntroCard(Bridge, RoundIntroKind.Reminder, RoundIntroPicture.Bridge, "round.intro.bridge.title", new[] { "round.intro.bridge.reminder" }),
            [Latch] = new RoundIntroCard(Latch, RoundIntroKind.Reminder, RoundIntroPicture.Latch, "round.intro.latch.title", new[] { "round.intro.latch.reminder" }),
            [Canal] = new RoundIntroCard(Canal, RoundIntroKind.Reminder, RoundIntroPicture.Channel, "round.intro.canal.title", new[] { "round.intro.canal.reminder" }),
            [Shutters] = new RoundIntroCard(Shutters, RoundIntroKind.Reminder, RoundIntroPicture.Shutters, "round.intro.shutters.title", new[] { "round.intro.shutters.reminder" }),
            [Repair] = new RoundIntroCard(Repair, RoundIntroKind.Reminder, RoundIntroPicture.Repair, "round.intro.repair.title", new[] { "round.intro.repair.reminder" }),
            [Bud] = new RoundIntroCard(Bud, RoundIntroKind.Reminder, RoundIntroPicture.Bud, "round.intro.bud.title", new[] { "round.intro.bud.reminder" }),
            [Well] = new RoundIntroCard(Well, RoundIntroKind.Reminder, RoundIntroPicture.Well, "round.intro.well.title", new[] { "round.intro.well.reminder" }),
            [Seed] = new RoundIntroCard(Seed, RoundIntroKind.Reminder, RoundIntroPicture.Seed, "round.intro.seed.title", new[] { "round.intro.seed.reminder" }),
        };

        /// <summary>The id a card is remembered by: <c>round.intro.{mechanic}</c>, <c>round.intro.{mechanic}.reminder</c>.</summary>
        public static string IdOf(string mechanic, bool reminder) => "round.intro." + mechanic + (reminder ? ".reminder" : string.Empty);

        /// <summary>The card of a mechanic's first (<paramref name="second"/> false) or second meeting, or null for an unknown mechanic.</summary>
        public static RoundIntroCard? For(string mechanic, bool second) =>
            (second ? Reminders : Explanations).TryGetValue(mechanic, out RoundIntroCard? card) ? card : null;

        /// <summary>The card a level's <c>introduction</c> calls for, or null when it introduces nothing.</summary>
        public static RoundIntroCard? For(RoundIntroduction? introduction) =>
            introduction == null ? null : For(introduction.Mechanic, introduction.Second);

        /// <summary>
        /// The card to open when the level starts: the one its <paramref name="introduction"/> calls for, unless the player
        /// has seen it (<paramref name="seen"/> of its <see cref="RoundIntroCard.Id"/>, the save's demos seen).
        /// </summary>
        public static RoundIntroCard? ToShow(RoundIntroduction? introduction, Func<string, bool> seen)
        {
            RoundIntroCard? card = For(introduction);
            return card != null && !seen(card.Id) ? card : null;
        }

        /// <summary>Every string key the cards use (titles, lines and the button), for the localization tests.</summary>
        public static IEnumerable<string> Keys()
        {
            yield return ButtonKey;
            foreach (Dictionary<string, RoundIntroCard> cards in new[] { Explanations, Reminders })
            {
                foreach (RoundIntroCard card in cards.Values)
                {
                    yield return card.TitleKey;
                    foreach (string line in card.LineKeys)
                    {
                        yield return line;
                    }
                }
            }
        }
    }
}
