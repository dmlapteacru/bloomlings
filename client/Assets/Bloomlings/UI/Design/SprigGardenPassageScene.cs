using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A clod on the hole's edge: its place round it (the oval's parameter), its size, which of the sheet's five it is, its turn, where in its roll it is, how far out over the edge it sits, and how late it moves.</summary>
    public readonly struct PassageClod
    {
        public PassageClod(float place, float size, int kind, float turn, float phase, float outward, float late)
        {
            Place = place;
            Size = size;
            Kind = kind;
            Turn = turn;
            Phase = phase;
            Outward = outward;
            Late = late;
        }

        public float Place { get; }

        public float Size { get; }

        public int Kind { get; }

        public float Turn { get; }

        public float Phase { get; }

        public float Outward { get; }

        public float Late { get; }
    }

    /// <summary>Something thrown: from when and for how long, from where, how fast, which picture of its kind, its size, its spin (degrees a second) and its first turn.</summary>
    public readonly struct PassageThrow
    {
        public PassageThrow(float at, float time, float x, float y, float speedX, float speedY, int kind, float size, float spin, float turn = 0f)
        {
            At = at;
            Time = time;
            X = x;
            Y = y;
            SpeedX = speedX;
            SpeedY = speedY;
            Kind = kind;
            Size = size;
            Spin = spin;
            Turn = turn;
        }

        public float At { get; }

        public float Time { get; }

        public float X { get; }

        public float Y { get; }

        public float SpeedX { get; }

        public float SpeedY { get; }

        public int Kind { get; }

        public float Size { get; }

        public float Spin { get; }

        public float Turn { get; }
    }

    /// <summary>
    /// One passage's places, worked out once from the page's boxes in reference units: where the sign stands, where the trowel bites,
    /// the first hole over the next garden's foot (its beds, frame and lawn show in it at once), the checkpoint the won reward flies to,
    /// the shovel's card; and its bits drawn from fixed seeds (the clods round the hole, crumbs, leaves, puffs), the same every time.
    /// </summary>
    public sealed class PassageScene
    {
        /// <summary>The clods round the hole as it shuts; every <see cref="Spared"/>-th stays away as it opens.</summary>
        public const int ClodCount = 32, Spared = 3;

        /// <param name="width">The screen's width and height.</param>
        /// <param name="height">The screen's height.</param>
        /// <param name="next">The next garden's board (its frame's box).</param>
        /// <param name="done">The board of the garden done: the won reward springs out of its middle.</param>
        /// <param name="spotX">The checkpoint reached: its middle.</param>
        /// <param name="spotY">Its middle's height.</param>
        /// <param name="spotSize">Its icon's side.</param>
        /// <param name="card">The shovel's card, and its icon's box in it.</param>
        /// <param name="icon">The shovel's icon.</param>
        public PassageScene(float width, float height, Box next, Box done, float spotX, float spotY, float spotSize, Box card, Box icon)
        {
            Width = width;
            Height = height;
            Next = next;
            Card = card;
            SpotX = spotX;
            SpotY = spotY;
            SpotSize = spotSize;
            BedsX = done.CenterX;
            BedsY = done.CenterY;
            FootX = width / 2f;
            FootY = height * 0.735f;
            In1X = FootX + 182f;
            In1Y = FootY + 16f;
            Hole = new Box(FootX - 432f, Math.Min(next.Bottom - 400f, FootY - 190f), In1X + 14f, Math.Min(next.Bottom + 150f, height - 90f));
            In2X = width - 172f;
            In2Y = Hole.Top - 60f;
            // The owner's trowel on its card: its tip's place in his picture (garden-shovel.png) and its length there.
            TipX = icon.Left + (icon.Width * SprigGardenDig.TipX / SprigGardenDig.TrowelPixels);
            TipY = icon.Top + (icon.Height * SprigGardenDig.TipY / 385f);
            HomeSize = icon.Width * 1.4f / (SprigGardenPassageSheet.Trowel.Source.Height * SprigGardenPassageSheet.Trowel.Scale);
            Clods = RoundTheHole(width, height);

            Crumbs = new PassageThrow[12 + 9 + 8 + 6 + 8];
            int n = 0;
            Spray(3u, SprigGardenPassage.SignHitAt, FootX, FootY - 34f, 12, 1000f, 62f, -90f, 0.22f, 0.30f, 150f, ref n);
            Spray(11u, SprigGardenPassage.StabAt, In1X - 40f, In1Y - 10f, 9, 1200f, 60f, -120f, 0.24f, 0.30f, 70f, ref n);
            Spray(21u, SprigGardenPassage.BiteAt, In1X - 150f, In1Y - 10f, 8, 2000f, 58f, -100f, 0.20f, 0.27f, 170f, ref n);
            Spray(27u, SprigGardenPassage.Stab2At, In2X, In2Y, 6, 1000f, 60f, -95f, 0.18f, 0.22f, 70f, ref n);
            Spray(31u, SprigGardenPassage.Bite2At, In2X + 10f, In2Y, 8, 1900f, 34f, -72f, 0.13f, 0.17f, 80f, ref n);

            // The bites' dust rises round the hole, never over the beds in it.
            float bite = SprigGardenPassage.BiteAt, bite2 = SprigGardenPassage.Bite2At, hit = SprigGardenPassage.SignHitAt;
            Puffs = new[]
            {
                new PassageThrow(hit, 0.24f, FootX - 190f, FootY + 20f, 0f, 0f, 0, 1.05f, 0f), new PassageThrow(hit + 0.01f, 0.24f, FootX + 190f, FootY + 24f, 0f, 0f, 0, 1.15f, 0f),
                new PassageThrow(SprigGardenPassage.StabAt, 0.24f, In1X - 80f, In1Y + 26f, 0f, 0f, 0, 0.9f, 0f), new PassageThrow(bite - 0.005f, 0.24f, Hole.Left + 60f, Hole.Top + 40f, 0f, 0f, 0, 1.4f, 0f),
                new PassageThrow(bite, 0.24f, Hole.Right + 70f, Hole.Top + 90f, 0f, 0f, 0, 1.5f, 0f), new PassageThrow(bite, 0.24f, Hole.Left + 250f, Hole.Top - 70f, 0f, 0f, 0, 1.5f, 0f),
                new PassageThrow(bite2 - 0.005f, 0.09f, In2X + 10f, In2Y - 110f, 0f, 0f, 0, 1.0f, 0f), new PassageThrow(bite2, 0.12f, In2X + 90f, In2Y + 10f, 0f, 0f, 0, 1.2f, 0f),
            };

            var r = new Seeds(91u);
            Leaves = new PassageThrow[5];
            for (int i = 0; i < Leaves.Length; i++)
            {
                float side = i == 0 || i == 3 ? -1f : 1f, time = r.Between(0.36f, 0.42f), x = FootX + (side * r.Between(260f, 420f)), y = FootY - r.Between(520f, 1060f);
                float vx = side * r.Between(500f, 1100f), vy = -r.Between(700f, 1500f), size = r.Between(0.30f, 0.42f), spin = r.Between(-300f, 300f);
                Leaves[i] = new PassageThrow(bite + (0.008f * i), time, x, y, vx, vy, 0, size, spin, r.Between(0f, 360f));
            }
        }

        public float Width { get; }

        public float Height { get; }

        /// <summary>The next garden's board, and the shovel's card.</summary>
        public Box Next { get; }

        public Box Card { get; }

        /// <summary>The checkpoint the won reward lands in, and the beds it springs out of.</summary>
        public float SpotX { get; }

        public float SpotY { get; }

        public float SpotSize { get; }

        public float BedsX { get; }

        public float BedsY { get; }

        /// <summary>The sign's foot in the earth.</summary>
        public float FootX { get; }

        public float FootY { get; }

        /// <summary>Where the blade goes in, the first time and the second.</summary>
        public float In1X { get; }

        public float In1Y { get; }

        public float In2X { get; }

        public float In2Y { get; }

        /// <summary>The first bite's hole.</summary>
        public Box Hole { get; }

        /// <summary>The trowel's tip on its card, and its size there (1: the sheet's own).</summary>
        public float TipX { get; }

        public float TipY { get; }

        public float HomeSize { get; }

        public PassageClod[] Clods { get; }

        public PassageThrow[] Crumbs { get; }

        public PassageThrow[] Puffs { get; }

        public PassageThrow[] Leaves { get; }

        /// <summary>A point of the hole's edge, a rounded oval of half axes <paramref name="a"/> and <paramref name="b"/>, from its middle.</summary>
        internal static (float X, float Y) Edge(float place, float a, float b)
        {
            double c = Math.Cos(place), s = Math.Sin(place), n = 2.0 / SprigGardenPassageSheet.HoleN;
            return ((float)(Math.Sign(c) * Math.Pow(Math.Abs(c), n)) * a, (float)(Math.Sign(s) * Math.Pow(Math.Abs(s), n)) * b);
        }

        /// <summary>The clods, evenly along the hole's edge as it first stands in from the screen's, the upper ones first (the lower lie over them).</summary>
        private static PassageClod[] RoundTheHole(float width, float height)
        {
            const int steps = 512;
            float a = width * 0.43f, b = height * 0.455f;
            var along = new double[steps + 1];
            (float x, float y) = Edge(0f, a, b);
            for (int i = 1; i <= steps; i++)
            {
                (float nx, float ny) = Edge((float)(2.0 * Math.PI * i / steps), a, b);
                along[i] = along[i - 1] + Math.Sqrt(((nx - x) * (double)(nx - x)) + ((ny - y) * (double)(ny - y)));
                (x, y) = (nx, ny);
            }

            var r = new Seeds(7u);
            var clods = new PassageClod[ClodCount];
            for (int i = 0; i < ClodCount; i++)
            {
                double at = (i + r.Between(-0.22f, 0.22f) + 0.5) / ClodCount * along[steps];
                int k = 1;
                while (k < steps && along[k] < at)
                {
                    k++;
                }

                float place = (float)((k - 1 + ((at - along[k - 1]) / (along[k] - along[k - 1]))) / steps * 2.0 * Math.PI);
                float size = 0.56f + (0.80f * (float)Math.Pow(r.Next(), 1.3));
                int kind = (int)(r.Next() * 5f);
                float turn = r.Between(-35f, 35f), phase = r.Between(0f, 6.28f), outward = r.Between(0.02f, 0.62f);
                clods[i] = new PassageClod(place, size, Math.Min(4, kind), turn, phase, outward, r.Next());
            }

            Array.Sort(clods, (p, q) => Math.Sin(p.Place).CompareTo(Math.Sin(q.Place)));
            return clods;
        }

        /// <summary>Small bits thrown up about <paramref name="aim"/> degrees, each on its own way.</summary>
        private void Spray(uint seed, float at, float x, float y, int count, float speed, float spread, float aim, float shortest, float longest, float wide, ref int n)
        {
            var r = new Seeds(seed);
            for (int i = 0; i < count; i++)
            {
                float angle = SprigGardenPassage.Radians(aim + r.Between(-spread, spread)), v = speed * r.Between(0.5f, 1.15f);
                float late = r.Between(0f, 0.03f), time = r.Between(shortest, longest), px = x + r.Between(-wide, wide), py = y + r.Between(-26f, 26f), size = r.Between(0.42f, 0.92f);
                Crumbs[n++] = new PassageThrow(at + late, time, px, py, SprigGardenPassage.Cos(angle) * v, SprigGardenPassage.Sin(angle) * v, i % 6, size, r.Between(-520f, 520f));
            }
        }

        /// <summary>A small seeded run of numbers (xorshift), the same on every machine.</summary>
        private struct Seeds
        {
            private uint _state;

            public Seeds(uint seed)
            {
                _state = unchecked((seed * 2654435761u) + 1u);
                if (_state == 0)
                {
                    _state = 1u;
                }
            }

            public float Next()
            {
                uint x = _state;
                x ^= x << 13;
                x ^= x >> 17;
                x ^= x << 5;
                _state = x;
                return (float)(x / 4294967296.0);
            }

            public float Between(float a, float b) => a + ((b - a) * Next());
        }
    }
}
