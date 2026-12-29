using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Variants;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>What a <see cref="WellItem"/> shows: a picture of <see cref="WellLook.Picture"/>, or one of the host's own things (the number, a walker, Drop).</summary>
    public enum WellPiece
    {
        Slab,
        Shade,
        Hole,
        Water,

        /// <summary>A ring over the whole water.</summary>
        Ripple,

        /// <summary>The ring round a Bloomling that has jumped in.</summary>
        Ring,
        Rim,

        /// <summary>One stone of the rim (<see cref="WellItem.Index"/>), as they go one after another.</summary>
        Stone,

        /// <summary>A bead of a jump's spray, and one of the water thrown up as Drop comes.</summary>
        Spray,
        Bead,

        /// <summary>The water's edge round Drop's waist.</summary>
        Lip,
        Twinkle,

        /// <summary>The number still to go (<see cref="WellItem.Index"/>), in the pods' count digits (the host's).</summary>
        Count,

        /// <summary>A Bloomling of the well's colour on its way in (the host's walker).</summary>
        Walker,

        /// <summary>Drop in his stock look (the host's).</summary>
        Hero,
    }

    /// <summary>
    /// One thing to draw of a well now: <see cref="Piece"/> stretched to <see cref="Box"/>, turned by <see cref="Turn"/> degrees
    /// clockwise about its middle, at <see cref="Alpha"/>. One that goes under the water shows only inside the circle
    /// <see cref="Cut"/>, whose lower edge is the water's.
    /// </summary>
    public readonly struct WellItem
    {
        public WellItem(WellPiece piece, Box box, float alpha = 1f, int index = 0, float turn = 0f, (float X, float Y, float R)? cut = null)
        {
            Piece = piece;
            Box = box;
            Alpha = alpha;
            Index = index;
            Turn = turn;
            Cut = cut;
        }

        public WellPiece Piece { get; }

        public Box Box { get; }

        public float Alpha { get; }

        public int Index { get; }

        public float Turn { get; }

        public (float X, float Y, float R)? Cut { get; }
    }

    /// <summary>
    /// A Bloomling jumping into a well: its middle where it stopped at the well's edge (<see cref="X"/>, <see cref="Y"/>, screen),
    /// its size, <see cref="K"/> 0–1 from its crouch to its touching the water, then <see cref="Age"/> seconds in it (-1 before).
    /// </summary>
    public readonly struct WellJumper
    {
        public WellJumper(int id, float x, float y, float size, float k, float age)
        {
            Id = id;
            X = x;
            Y = y;
            Size = size;
            K = k;
            Age = age;
        }

        public int Id { get; }

        public float X { get; }

        public float Y { get; }

        public float Size { get; }

        public float K { get; }

        public float Age { get; }
    }

    /// <summary>
    /// Drop's well on a round board (rules 17 §8 «Drop Колодец», spec 006 FR-073; the owner's look B1 of 2026-12-27: «Чем проще тем
    /// лучше», «нужно, чтобы персонажи тогда не просто подходили к фонтану, а просто прыгали в него. Как будто исчезает там, то
    /// есть наполняется фонтан»): a rim of ten big stones on a plain slab over the well's empty patch, water in the colour it takes
    /// and the number still to go on it. A Bloomling sent to it walks to its edge, crouches, leaps over the stones and is gone
    /// under the water with a splash; the number falls and the water rises. At the last one Drop bobs up to his waist, cheers and
    /// dips back, the stones hop off one after another and the water fades: the patch is a free way (from the rules' event on).
    /// <para>Everything is a list of <see cref="WellItem"/>s made each frame (<see cref="Items"/>), the same for both builds: still
    /// pictures made once at their rest size (<see cref="Picture"/>, <see cref="RestOf"/>, small, so nothing is made ahead but
    /// asked for with the board), only moved, scaled and faded, and the host's number, walkers and Drop.</para>
    /// </summary>
    public sealed class WellLook
    {
        /// <summary>The asset slot, and the pictures' key prefix.</summary>
        public const string Slot = "board.well";

        /// <summary>The finish, from the last delivery to the free way (<see cref="RoundAnimator.WellOpenUs"/>).</summary>
        public const float Seconds = RoundAnimator.WellOpenUs / 1_000_000f;

        /// <summary>A jump from the edge to the water, before the rules' delivery: its walk is that much quicker.</summary>
        public const float JumpSeconds = 0.46f;

        /// <summary>How long a jumper's splash plays after its delivery.</summary>
        public const float SplashSeconds = RoundAnimator.WellSplashUs / 1_000_000f;

        /// <summary>How long the water takes to rise by a delivery.</summary>
        public const float RiseSeconds = RoundAnimator.WellRiseUs / 1_000_000f;

        // How long a jumper takes to go under once it touches the water, and its crouch's share of the jump.
        private const float UnderSeconds = 0.24f, Crouch = 0.20f;

        // The number is at least this many cells high, as the water allows.
        private const float CountCells = 2.8f;

        private readonly WellArt.Shape _g;
        private readonly WellArt.Tone _tone;
        private readonly float _cell;
        private readonly string _geometry;
        private readonly string _color;
        private readonly VPoint[] _stones;
        private readonly int[] _order;

        private WellLook(RoundBoardLayout board, RoundWell well, int index)
        {
            Well = well;
            Index = index;
            Material = RoundMaterial.IndexOf(well.Code);
            Area = BudLook.AreaOf(board, well.Cells);
            _cell = board.Cell;
            WalkerPixels = WalkerSize(board);
            _g = new WellArt.Shape(Area);
            Rgba color = RoundLook.ColorOf(Material);
            _tone = WellArt.Tone.Of(color);
            (_stones, _order) = WellArt.StonesOf(_g);
            _geometry = Area.Width.ToString("0.0", CultureInfo.InvariantCulture) + "x" + Area.Height.ToString("0.0", CultureInfo.InvariantCulture);
            _color = color.R.ToString("x2", CultureInfo.InvariantCulture) + color.G.ToString("x2", CultureInfo.InvariantCulture) + color.B.ToString("x2", CultureInfo.InvariantCulture);
        }

        /// <summary>The look of each of <paramref name="level"/>'s wells on <paramref name="board"/>.</summary>
        public static List<WellLook> For(RoundBoardLayout board, RoundLevel level)
        {
            var list = new List<WellLook>();
            for (int i = 0; i < level.Wells.Count; i++)
            {
                list.Add(new WellLook(board, level.Wells[i], i));
            }

            return list;
        }

        /// <summary>The look of one well (<paramref name="index"/> of its level's) on <paramref name="board"/>.</summary>
        public static WellLook Of(RoundBoardLayout board, RoundWell well, int index) => new WellLook(board, well, index);

        public RoundWell Well { get; }

        /// <summary>Its index in the level's wells (the events').</summary>
        public int Index { get; }

        /// <summary>The one material it takes (<see cref="RoundMaterial.Index"/>).</summary>
        public int Material { get; }

        /// <summary>The well's patch on screen (its slab).</summary>
        public Box Area { get; }

        // ------------------------------------------------------------------------------------------------ the way to it

        /// <summary>A walker's size on <paramref name="board"/>, pixels.</summary>
        public static float WalkerSize(RoundBoardLayout board) => ClearStyles.WalkerCubes(board.Surface.Width / Math.Max(1f, board.Cell)) * board.Cell;

        /// <summary>When <paramref name="walk"/>'s jump begins (display µs): <see cref="JumpSeconds"/> before its delivery, never in the first part of a very short way.</summary>
        public static long JumpAtUs(RoundWalk walk) => Math.Max(walk.Clear - (long)(JumpSeconds * 1_000_000f), walk.Start + ((walk.Clear - walk.Start) / 3));

        /// <summary>Where a walker to <paramref name="well"/> stops (screen): the last cell of its way before the patch, three abreast.</summary>
        public static (float X, float Y) Stop(RoundBoardLayout board, RoundWell well, RoundWalk walk)
        {
            int last = walk.Route.Count > 0 ? walk.Route[0] : walk.Cell;
            foreach (int cell in walk.Route)
            {
                if (Holds(well, cell))
                {
                    break;
                }

                last = cell;
            }

            (float x, float y) = board.Point(last);
            return (x + (((walk.Id % 3) - 1) * board.Cell * 0.8f), y);
        }

        /// <summary>A walker's way to <paramref name="well"/> in cell units of the grid (a <see cref="ClearWalk"/>'s points): its route up to the patch, then its <see cref="Stop"/>.</summary>
        public static void Way(RoundBoardLayout board, RoundWell well, RoundWalk walk, List<(float X, float Y)> into)
        {
            into.Clear();
            foreach (int cell in walk.Route)
            {
                if (Holds(well, cell))
                {
                    break;
                }

                (float px, float py) = board.Point(cell);
                into.Add(((px - board.Grid.Left) / board.Cell, (py - board.Grid.Top) / board.Cell));
            }

            (float x, float y) = Stop(board, well, walk);
            into.Add(((x - board.Grid.Left) / board.Cell, (y - board.Grid.Top) / board.Cell));
        }

        /// <summary>
        /// A walker on its way to a well at <paramref name="now"/> (display seconds) in <paramref name="list"/>, along
        /// <paramref name="points"/> (<see cref="Way"/>): the game's plain walk in every clearing style, there is no cube to act on.
        /// From its jump on the well draws it (<see cref="Items"/>), and nobody walks home.
        /// </summary>
        public static void Approach(FxList list, IReadOnlyList<(float X, float Y)> points, RoundWalk walk, VariantId variant, float now, float cubesAcross)
        {
            float jump = JumpAtUs(walk) / 1_000_000f, clear = walk.Clear / 1_000_000f;
            if (now < jump)
            {
                ClearLook.Walker(list, ClearStyle.Munchers, ClearWalk.Live(points, walk.Material, variant, walk.Start / 1_000_000f, jump, clear, clear, null, cubesAcross), now);
            }
        }

        private static bool Holds(RoundWell well, int cell)
        {
            foreach (int c in well.Cells)
            {
                if (c == cell)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The Bloomlings of <paramref name="a"/> jumping into this well now, the nearer ones last.</summary>
        public void Jumpers(RoundAnimator a, RoundBoardLayout board, List<WellJumper> into)
        {
            into.Clear();
            foreach (RoundWalk walk in a.ShownWalkers)
            {
                if (walk.Well != Index)
                {
                    continue;
                }

                long from = JumpAtUs(walk);
                float since = (a.Now - walk.Clear) / 1_000_000f;
                if (a.Now <= from || since >= SplashSeconds)
                {
                    continue;
                }

                (float x, float y) = Stop(board, Well, walk);
                into.Add(new WellJumper(walk.Id, x, y, WalkerSize(board), Math.Min(1f, (a.Now - from) / (float)Math.Max(1L, walk.Clear - from)), since < 0f ? -1f : since));
            }

            into.Sort((i, j) => i.Y != j.Y ? i.Y.CompareTo(j.Y) : i.Id.CompareTo(j.Id));
        }

        /// <summary>A well's own idle clock at <paramref name="seconds"/> of the level's, a little apart from the others'.</summary>
        public static float IdleSeconds(float seconds, int well) => seconds + (well * 0.9f);

        // ------------------------------------------------------------------------------------------------ what is drawn

        /// <summary>
        /// Everything of this well at <paramref name="seconds"/> of its idle clock, in drawing order: as <paramref name="a"/> shows it
        /// (<see cref="RoundAnimator.WellLeft"/>, <see cref="RoundAnimator.WellFull"/>, <see cref="RoundAnimator.WellOpenSince"/>).
        /// Nothing once its finish has played.
        /// </summary>
        public void Items(RoundAnimator a, float seconds, IReadOnlyList<WellJumper> jumpers, List<WellItem> into)
        {
            into.Clear();
            if (!a.WellShown(Index))
            {
                return;
            }

            long filled = a.WellFilledAt(Index);
            float since = a.WellOpenSince(Index);
            Items(a.WellLeft(Index), a.WellFull(Index), since < 0f ? -1f : since / Seconds, filled == RoundAnimator.Before ? 99f : (a.Now - filled) / 1_000_000f, seconds, jumpers, into);
        }

        /// <summary>
        /// The same for a given state (a card's picture): <paramref name="left"/> still to go, the water's share <paramref name="fill"/>,
        /// the finish's share <paramref name="q"/> (-1 before it) and the seconds since the last delivery.
        /// </summary>
        public void Items(int left, float fill, float q, float sinceCount, float seconds, IReadOnlyList<WellJumper> jumpers, List<WellItem> into)
        {
            into.Clear();
            float u = _g.U, slab = q < 0f ? 1f : 1f - Motion.Glide(q, 0.80f, 0.18f), wet = q < 0f ? 1f : 1f - Motion.Glide(q, 0.64f, 0.24f), shade = q < 0f ? 1f : 1f - Motion.Glide(q, 0.58f, 0.12f);
            Add(into, WellPiece.Slab, Area.CenterX, Area.CenterY, 1f, slab);
            Add(into, WellPiece.Shade, Area.CenterX, Area.CenterY, 1f, shade);

            // The water, low at the start, up to the rim at the end; it gives under each Bloomling and comes back a little higher.
            float low = _g.Iy * 0.62f * (1f - Motion.Smooth(Motion.Clamp01(fill))), bob = (float)Math.Sin(seconds * 1.8f) * u * 0.05f;
            foreach (WellJumper j in jumpers)
            {
                bob += u * ((0.16f * Bell(j.Age, 0f, 0.05f, 0.14f)) - (0.14f * Bell(j.Age, 0.10f, 0.20f, 0.42f)));
            }

            if (wet >= 1f)
            {
                // Once it fades the water is up: the inside under it would show through.
                Add(into, WellPiece.Hole, Area.CenterX, Area.CenterY, 1f, 1f);
            }

            Add(into, WellPiece.Water, Area.CenterX, Area.CenterY + low + bob, 1f, wet);
            float water = _g.Cy + (low * 0.5f);
            foreach (WellJumper j in jumpers)
            {
                float k = j.Age / 0.6f;
                if (j.Age >= 0f && k < 1f)
                {
                    VPoint at = Landing(j, water);
                    Add(into, WellPiece.Ring, at.X, at.Y, (0.7f + (1.9f * Motion.Out(k))) / RingUnits, 0.95f * (1f - k) * wet);
                }
            }

            if (q >= 0f)
            {
                Ripple(into, water, (q - 0.06f) / 0.34f, wet);
                Ripple(into, water, (q - 0.52f) / 0.34f, wet);
            }

            Rim(into, q);

            // In the far part of the water, so the near part is free for those who jump in.
            float shown = q < 0f ? 1f : 1f - Motion.Glide(q, 0f, 0.1f);
            if (shown > 0f)
            {
                float size = CountSize.Height * (1f + (0.16f * Bell(sinceCount, 0f, 0.07f, 0.24f)) + (0.4f * (1f - shown)));
                into.Add(new WellItem(WellPiece.Count, Box.FromCenter(_g.Cx, water - (_g.Iy * 0.27f), size * CountWide, size), shown, left));
            }

            foreach (WellJumper j in jumpers)
            {
                Jump(into, j, water);
            }

            if (q >= 0f)
            {
                Hero(into, q, water);
            }
        }

        /// <summary>The number's box at rest.</summary>
        public (float Width, float Height) CountSize
        {
            get
            {
                float size = Math.Min(Math.Max(_g.Iy * 0.86f, _cell * CountCells), _g.Ix * 1.15f);
                return (size * CountWide, size);
            }
        }

        private const float CountWide = 1.7f;

        // A picture's item: its rest box moved so that its own middle is at (x, y), scaled about it.
        private void Add(List<WellItem> into, WellPiece piece, float x, float y, float scale, float alpha, int index = 0)
        {
            if (alpha > 0.004f && scale > 0.01f)
            {
                (float w, float h) = RestOf(piece);
                into.Add(new WellItem(piece, Box.FromCenter(x, y, w * scale, h * scale), alpha, index));
            }
        }

        private void Ripple(List<WellItem> into, float y, float k, float wet)
        {
            if (k > 0f && k < 1f)
            {
                Add(into, WellPiece.Ripple, _g.Cx, y, 0.25f + (0.75f * Motion.Out(k)), 0.9f * (1f - k) * wet);
            }
        }

        /// <summary>The rim: whole, or at the finish its stones hopping off in turn, each leaving a twinkle.</summary>
        private void Rim(List<WellItem> into, float q)
        {
            if (q < StonesGo)
            {
                Add(into, WellPiece.Rim, Area.CenterX, Area.CenterY, 1f, 1f);
                return;
            }

            float u = _g.U;
            foreach (int i in _order)
            {
                float turn = q - StonesGo - (0.14f * i / WellArt.Stones), off = Motion.Clamp01(turn / 0.12f), glint = (turn - 0.07f) / 0.17f;
                VPoint c = _stones[i];
                if (glint > 0f && glint < 1f)
                {
                    float shine = (float)Math.Sin(glint * Math.PI);
                    Add(into, WellPiece.Twinkle, c.X, c.Y - (u * 0.9f * glint), shine, shine);
                }

                if (off < 1f)
                {
                    float size = off <= 0f ? 1f : off < 0.35f ? 1f + (0.14f * Motion.Smooth(off / 0.35f)) : 1.14f * (1f - Motion.Smooth((off - 0.35f) / 0.65f));
                    Add(into, WellPiece.Stone, c.X, c.Y - (u * 0.5f * (float)Math.Sin(off * Math.PI)), size, 1f, i);
                }
            }
        }

        private const float StonesGo = 0.60f;

        /// <summary>
        /// Where a jumper meets the water: in the near part, before the number, under where it comes from (from behind, at the
        /// number's side).
        /// </summary>
        private VPoint Landing(WellJumper j, float water)
        {
            float x = (Math.Max(-1f, Math.Min(1f, (j.X - _g.Cx) / _g.Rx)) * 0.5f) + ((Motion.Vary(j.Id, 0) - 0.5f) * 0.34f);
            if (j.Y + (j.Size * 0.5f) < _g.Cy)
            {
                return new VPoint(_g.Cx + (_g.Ix * (x < 0f ? -0.62f : 0.62f)), water + (_g.Iy * 0.28f));
            }

            return new VPoint(_g.Cx + (_g.Ix * x), water + (_g.Iy * (0.60f - (0.45f * x * x) + ((Motion.Vary(j.Id, 1) - 0.5f) * 0.08f))));
        }

        /// <summary>One jump: a crouch at the edge, an arc over the stones, feet first into the water and under it, with a small splash.</summary>
        private void Jump(List<WellItem> into, WellJumper j, float water)
        {
            float u = _g.U, size = j.Size, foot0 = j.Y + (size * 0.5f);
            VPoint to = Landing(j, water);
            if (j.Age < UnderSeconds)
            {
                float crouch = Bell(j.K, 0f, Crouch * 0.7f, Crouch * 1.25f), t = Motion.Clamp01((j.K - Crouch) / (1f - Crouch));
                float high = (size * 0.9f) + (u * 0.9f);
                float x = Motion.Mix(j.X, to.X, t), foot = Motion.Mix(foot0, to.Y, t) - (high * 4f * t * (1f - t));
                float lean = (to.X >= j.X ? 13f : -13f) * (float)Math.Sin(t * Math.PI), stretch = (float)Math.Sin(Math.Min(1f, t * 1.15f) * Math.PI);
                (float, float, float)? cut = null;
                if (j.Age >= 0f)
                {
                    // Going under: cut at the water round it, a curve a little lower in its middle.
                    float k = j.Age / UnderSeconds, r = size * 1.56f;
                    foot = to.Y + (size * 1.25f * k);
                    lean = 0f;
                    stretch = 0.5f * (1f - k);
                    cut = (to.X, to.Y + (size * 0.08f) - r, r);
                }

                float w = size * (1f + (0.15f * crouch) - (0.08f * stretch)), h = size * (1f - (0.18f * crouch) + (0.11f * stretch));
                into.Add(new WellItem(WellPiece.Walker, new Box(x - (w * 0.5f), foot - h, x + (w * 0.5f), foot), 1f, 0, lean, cut));
            }

            if (j.Age < 0f)
            {
                return;
            }

            // The splash goes off to both sides, clear of its face as it goes under.
            for (int i = 0; i < 6; i++)
            {
                int pair = i / 2;
                float side = i % 2 == 0 ? -1f : 1f, far = 0.55f + (0.3f * pair) + (0.2f * Motion.Vary(j.Id, i, 2));
                float k = (j.Age - (0.02f * pair)) / (0.30f + (0.05f * pair));
                if (k > 0f && k < 1f)
                {
                    float bx = to.X + (side * size * (0.42f + (far * k))), by = to.Y - (size * (1.1f - (0.22f * pair)) * 4f * k * (1f - k));
                    Bead(into, WellPiece.Spray, bx, by, size * (0.13f - (0.02f * pair)) * (1f - (0.35f * k)), 1f - (k * k * k));
                }
            }
        }

        private void Bead(List<WellItem> into, WellPiece piece, float x, float y, float r, float alpha) => Add(into, piece, x, y, r / BeadRadius, alpha);

        /// <summary>Drop bobs up out of the water to his waist, cheers once and dips back: he never leaves the well.</summary>
        private void Hero(List<WellItem> into, float q, float water)
        {
            const int Beads = 9;
            float u = _g.U, k = (q - 0.10f) / 0.26f, height = _g.Iy * 0.8f;
            for (int i = 0; i < Beads && k > 0f && k < 1f; i++)
            {
                float side = (((i + 0.5f) / Beads) * 2f) - 1f + ((Motion.Vary(i, 0, 3) - 0.5f) * 0.3f), kk = Motion.Clamp01((k * 1.15f) - (0.15f * Motion.Vary(i, 1, 3)));
                if (kk > 0f && kk < 1f)
                {
                    float h = height * (1.05f - (0.55f * Math.Abs(side))) * (0.65f + (0.5f * Motion.Vary(i, 2, 3)));
                    Bead(into, WellPiece.Bead, _g.Cx + (side * height * 1.05f * Motion.Out(kk)), water - (h * 4f * kk * (1f - kk)) + (height * 0.25f * kk), u * (0.13f + (0.2f * Motion.Vary(i, 3, 3))) * (1f - (0.3f * kk)), 1f - (kk * kk * kk));
                }
            }

            float up = q < 0.08f ? 0f : q < 0.24f ? Motion.Out((q - 0.08f) / 0.16f) * 1.1f : q < 0.32f ? 1.1f - (0.1f * Motion.Glide(q, 0.24f, 0.08f)) : q < 0.52f ? 1f : 1f - Motion.Glide(q, 0.52f, 0.12f);
            if (up <= 0.01f)
            {
                return;
            }

            // Cut at the water round him; gone from sight before only the tip of his head is left over it (it reads as a fin).
            float size = HeroSize, hop = Bell(q, 0.34f, 0.42f, 0.50f), line = water + (_g.Iy * 0.40f), foot = line + (size * (1f - (0.68f * up))) - (hop * size * 0.12f);
            float w = size * (1f - (0.05f * hop)), hi = size * (1f + (0.06f * hop)), r = u * 9.2f;
            float seen = q < 0.5f ? 1f : Motion.Glide(up, 0.42f, 0.3f);
            into.Add(new WellItem(WellPiece.Hero, new Box(_g.Cx - (w * 0.5f), foot - hi, _g.Cx + (w * 0.5f), foot), seen, 0, 0f, (_g.Cx, line + (u * 0.32f) - r, r)));
            Add(into, WellPiece.Lip, _g.Cx, line + (u * 0.12f), 1f, Motion.Clamp01(up * 2f) * (q < 0.5f ? 1f : seen));
        }

        private float HeroSize => Math.Min(_g.U * 6.2f, _g.Ix * 1.7f);

        /// <summary>Drop's box at rest (his picture is made once at this size).</summary>
        public Box HeroBox => Box.FromCenter(_g.Cx, _g.Cy, HeroSize, HeroSize);

        /// <summary>A walker's size on this well's board, pixels (its picture's).</summary>
        public float WalkerPixels { get; }

        private static float Bell(float t, float from, float top, float to) => t <= from || t >= to ? 0f : t < top ? Motion.Smooth((t - from) / (top - from)) : 1f - Motion.Smooth((t - top) / (to - top));

        // ------------------------------------------------------------------------------------------------ the pictures

        // The ring's half width in U in its rest picture, and a bead's radius in pixels (the largest one's on this well).
        private const float RingUnits = 1.8f;

        private float BeadRadius => Math.Max(4f, Math.Max(_g.U * 0.33f, _cell * 0.2f));

        /// <summary>A picture's size at rest, about its middle (which for the patch's own parts is the patch's middle).</summary>
        public (float Width, float Height) RestOf(WellPiece piece)
        {
            float u = _g.U;
            switch (piece)
            {
                case WellPiece.Slab:
                case WellPiece.Shade:
                case WellPiece.Hole:
                case WellPiece.Water:
                case WellPiece.Rim:
                    return (Area.Width + (u * 0.4f), Area.Height + (u * 0.4f));
                case WellPiece.Ripple:
                    return ((_g.Ix * 2f) + (u * 0.6f), (_g.Iy * 2f) + (u * 0.6f));
                case WellPiece.Ring:
                    return (u * (RingUnits + 0.3f) * 2f, u * ((RingUnits * 0.62f) + 0.3f) * 2f);
                case WellPiece.Stone:
                    return (_g.Rx * 1.1f, (_g.Rx * 1.1f) + _g.Face);
                case WellPiece.Spray:
                case WellPiece.Bead:
                    return (BeadRadius * 2.4f, BeadRadius * 2.4f);
                case WellPiece.Lip:
                    return ((HeroSize * 0.72f) + (u * 0.6f), u * 1.2f);
                case WellPiece.Twinkle:
                {
                    Box box = BudLook.TwinkleBox(0f, 0f, u * 0.75f);
                    return (box.Width, box.Height);
                }

                default:
                    return (0f, 0f);
            }
        }

        /// <summary>The pictures (not the host's own pieces), each with the stones it has: what a host asks for with the board.</summary>
        public static readonly IReadOnlyList<(WellPiece Piece, int Count)> Pictures = new[]
        {
            (WellPiece.Slab, 1), (WellPiece.Shade, 1), (WellPiece.Hole, 1), (WellPiece.Water, 1), (WellPiece.Rim, 1), (WellPiece.Ring, 1), (WellPiece.Spray, 1),
            (WellPiece.Ripple, 1), (WellPiece.Bead, 1), (WellPiece.Lip, 1), (WellPiece.Twinkle, 1), (WellPiece.Stone, WellArt.Stones),
        };

        /// <summary>What stands on the board at rest: it comes with the level, the rest is asked for with it.</summary>
        public static readonly IReadOnlyList<WellPiece> Resting = new[] { WellPiece.Slab, WellPiece.Shade, WellPiece.Hole, WellPiece.Water, WellPiece.Rim };

        private readonly Dictionary<int, (string Key, Func<int, int, byte[]> Render)> _made = new Dictionary<int, (string, Func<int, int, byte[]>)>();

        /// <summary>A picture's cache key and renderer (straight RGBA of the size the painter asks for, at <see cref="RestOf"/> or near it).</summary>
        public (string Key, Func<int, int, byte[]> Render) Picture(WellPiece piece, int index = 0)
        {
            int id = ((int)piece * 100) + index;
            if (!_made.TryGetValue(id, out (string, Func<int, int, byte[]>) made))
            {
                made = Make(piece, index);
                _made[id] = made;
            }

            return made;
        }

        private (string, Func<int, int, byte[]>) Make(WellPiece piece, int index)
        {
            (float w, float h) = RestOf(piece);
            WellArt.Shape g = _g;
            WellArt.Tone m = _tone;
            float u = g.U;
            Box patch = Box.FromCenter(Area.CenterX, Area.CenterY, w, h), small = Box.FromCenter(0f, 0f, w, h);
            string own = Slot + "/" + piece.ToString().ToLowerInvariant() + "/" + _geometry, coloured = own + "/" + _color;
            switch (piece)
            {
                case WellPiece.Slab:
                    return (own, (pw, ph) => Raster(patch, pw, ph, cv => WellArt.DrawSlab(cv, g)));
                case WellPiece.Shade:
                    return (own, (pw, ph) => Raster(patch, pw, ph, cv => WellArt.DrawShade(cv, g)));
                case WellPiece.Hole:
                    return (own, (pw, ph) => Raster(patch, pw, ph, cv => WellArt.DrawHole(cv, g)));
                case WellPiece.Water:
                    return (coloured, (pw, ph) => Raster(patch, pw, ph, cv => WellArt.DrawWater(cv, g, m)));
                case WellPiece.Rim:
                    return (own, (pw, ph) => Raster(patch, pw, ph, cv => WellArt.DrawRim(cv, g)));
                case WellPiece.Stone:
                {
                    VPoint c = _stones[index];
                    Box at = Box.FromCenter(c.X, c.Y, w, h);
                    return (own + "/" + index.ToString(CultureInfo.InvariantCulture), (pw, ph) => Raster(at, pw, ph, cv => WellArt.DrawStone(cv, g, index)));
                }

                case WellPiece.Ripple:
                    return (coloured, (pw, ph) => Raster(small, pw, ph, cv => WellArt.DrawRing(cv, g.Ix, g.Iy, u * 0.2f, m)));
                case WellPiece.Ring:
                    return (coloured, (pw, ph) => Raster(small, pw, ph, cv => WellArt.DrawRing(cv, u * RingUnits, u * RingUnits * 0.62f, u * 0.17f, m)));
                case WellPiece.Spray:
                {
                    float r = BeadRadius;
                    return (coloured, (pw, ph) => Raster(small, pw, ph, cv => WellArt.DrawBead(cv, r, m.Spray)));
                }

                case WellPiece.Bead:
                {
                    float r = BeadRadius;
                    return (coloured, (pw, ph) => Raster(small, pw, ph, cv => WellArt.DrawBead(cv, r, m)));
                }

                case WellPiece.Lip:
                {
                    float half = HeroSize * 0.36f;
                    return (coloured, (pw, ph) => Raster(small, pw, ph, cv => WellArt.DrawLip(cv, half, u, m)));
                }

                case WellPiece.Twinkle:
                    return (BudLook.TwinkleKey(Rgba.White), (pw, ph) => BudLook.TwinklePicture(pw, ph, Rgba.White));
                default:
                    throw new ArgumentOutOfRangeException(nameof(piece), piece, "the host's own piece");
            }
        }

        /// <summary>A small still picture of <paramref name="box"/> of a drawing in screen pixels, at the size a painter asks for.</summary>
        internal static byte[] Raster(Box box, int width, int height, Action<IVectorCanvas> draw)
        {
            float sx = width / Math.Max(1f, box.Width), sy = height / Math.Max(1f, box.Height);
            var raster = new VectorRaster(width, height, box.Left, box.Top, sx);
            if (Math.Abs(sy - sx) > 1e-4f)
            {
                raster.Scale(1f, sy / sx, box.Left, box.Top);
            }

            draw(raster);
            return raster.ToRgba();
        }
    }
}
