using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using static Bloomlings.Client.UI.Design.BloomNectarPassage;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A drop thrown into the air: from when and for how long, from where, how fast (reference units a second), which of the sheet's three it is and its size.</summary>
    public readonly struct NectarDrop
    {
        public NectarDrop(float at, float time, float x, float y, float speedX, float speedY, int kind, float size)
        {
            At = at;
            Time = time;
            X = x;
            Y = y;
            SpeedX = speedX;
            SpeedY = speedY;
            Kind = kind;
            Size = size;
        }

        public float At { get; }

        public float Time { get; }

        public float X { get; }

        public float Y { get; }

        public float SpeedX { get; }

        public float SpeedY { get; }

        public int Kind { get; }

        public float Size { get; }
    }

    /// <summary>
    /// A loose drop that flies out of the jar beside the sheet of nectar: when it leaves (after the sheet's own start), where across the
    /// sheet, how much faster than the sheet there it goes (reference units a second), which of the sheet's drops it is and its size.
    /// </summary>
    internal readonly struct NectarFling
    {
        public NectarFling(float across, float at, float speedX, float speedY, float size, int kind)
        {
            Across = across;
            At = at;
            SpeedX = speedX;
            SpeedY = speedY;
            Size = size;
            Kind = kind;
        }

        public float Across { get; }

        public float At { get; }

        public float SpeedX { get; }

        public float SpeedY { get; }

        public float Size { get; }

        public int Kind { get; }
    }

    /// <summary>An ingredient of the solved row on the board: which, the middle of its place, its size there, and when the flood lifts it off.</summary>
    public readonly struct NectarRowPiece
    {
        public NectarRowPiece(NectarIngredient kind, float x, float y, float size, float liftAt)
        {
            Kind = kind;
            X = x;
            Y = y;
            Size = size;
            LiftAt = liftAt;
        }

        public NectarIngredient Kind { get; }

        public float X { get; }

        public float Y { get; }

        public float Size { get; }

        public float LiftAt { get; }
    }

    /// <summary>
    /// One passage's places, worked out once from the page's boxes in reference units: the jar and its neck, the surface at rest under the
    /// time left, the sign's place in it, the checkpoint the won rewards fly to; its moments; and what is drawn from fixed seeds (the
    /// drops, the bubbles), the same every time.
    /// </summary>
    public sealed class NectarPassageScene
    {
        /// <summary>The surface at rest stands so far under the time left's pill, and the sign's middle so far under the surface: its rim looks out of it.</summary>
        private const float UnderTimer = 100f, SignDepth = 314f;

        private readonly List<(float At, float Front)> _falls = new List<(float At, float Front)>();

        /// <param name="at">The passage's moments, by how many rewards were won and come next.</param>
        /// <param name="width">The page's width and height.</param>
        /// <param name="height">The page's height.</param>
        /// <param name="jar">The jar standing on the frame.</param>
        /// <param name="timer">The time left's pill: the flood stops short of it.</param>
        /// <param name="barY">The bar's middle, and the checkpoint reached along it.</param>
        /// <param name="spotX">The checkpoint's middle.</param>
        /// <param name="tray">The next recipe's tray tiles' foot.</param>
        /// <param name="row">The solved row's ingredients with their places' middles and their size there.</param>
        /// <param name="kinds">The solved recipe's ingredients: what drifts in the nectar.</param>
        /// <param name="next">The next recipe's: what is tucked behind the sign's rim.</param>
        public NectarPassageScene(NectarMoments at, float width, float height, Box jar, Box timer, float barY, float spotX, float tray, IReadOnlyList<(NectarIngredient Kind, float X, float Y, float Size)> row,
            IReadOnlyList<NectarIngredient> kinds, IReadOnlyList<NectarIngredient> next)
        {
            At = at;
            Width = width;
            Height = height;
            JarX = jar.CenterX;
            JarFoot = jar.Bottom;
            JarHeight = jar.Height;
            MouthX = JarX;
            MouthY = jar.Top + (0.078f * jar.Height);
            Level = timer.Bottom + UnderTimer;
            Low = height + 150f;
            JarSinks = Level + 60f - jar.Top;
            SignX = width / 2f;
            SignY = Level + SignDepth;
            UnderSign = SignY + BloomNectarPassageSheet.SignRadius + 40f;
            Bed = height - 10f;
            Fruit = Math.Min(1f, Math.Max(0.70f, (Bed - UnderSign) / 900f));
            SpotX = spotX;
            BarY = barY;
            FallPull = 1.60f * (height - (jar.Bottom - (JarMiddle * jar.Height))) / (NectarMoments.FallFor * NectarMoments.FallFor);
            Next = next;
            Deep = Clear(kinds);
            Drops = MakeDrops();
            Flung = MakeFlung();
            BubbleBits = MakeBubbles();

            var surface = new NectarSurface(width);
            Row = new NectarRowPiece[row.Count];
            var lift = new float[row.Count];
            const float step = 1f / 240f;
            for (int i = (int)(at.Rise / step) + 1, left = row.Count; left > 0 && i * step < at.Drain; i++)
            {
                surface.Set(this, i * step);
                for (int k = 0; k < lift.Length; k++)
                {
                    if (lift[k] <= 0f && surface.At(row[k].X) <= row[k].Y - (LiftShare * row[k].Size))
                    {
                        lift[k] = i * step;
                        left--;
                    }
                }
            }

            for (int k = 0; k < Row.Length; k++)
            {
                Row[k] = new NectarRowPiece(row[k].Kind, row[k].X, row[k].Y, row[k].Size, lift[k] > 0f ? lift[k] : at.Full);
            }

            for (int i = (int)Math.Ceiling(at.Drain / step); i * step < at.Empty + 0.1f; i++)
            {
                surface.Set(this, i * step);
                _falls.Add((i * step, surface.Highest));
            }

            TrayPassedAt = PassedAt(tray);
        }

        /// <summary>When what happens in it.</summary>
        public NectarMoments At { get; }

        public float Width { get; }

        public float Height { get; }

        /// <summary>The jar at rest: its middle, its foot on the frame, its height; the middle of its neck's rim.</summary>
        public float JarX { get; }

        public float JarFoot { get; }

        public float JarHeight { get; }

        public float MouthX { get; }

        public float MouthY { get; }

        /// <summary>How far the jar goes under in the flood: all of it beneath the surface.</summary>
        public float JarSinks { get; }

        /// <summary>The surface at rest, and before it has come up.</summary>
        public float Level { get; }

        public float Low { get; }

        /// <summary>The sign's middle at rest.</summary>
        public float SignX { get; }

        public float SignY { get; }

        /// <summary>The room under the sign, where the fruit floats: from here to the page's bed, and how big the fruit is in it.</summary>
        public float UnderSign { get; }

        public float Bed { get; }

        public float Fruit { get; }

        /// <summary>The checkpoint the won rewards fly to, and the bar's middle.</summary>
        public float SpotX { get; }

        public float BarY { get; }

        /// <summary>What pulls the thrown nectar down (reference units a second, a second): it reaches the page's foot as the flood comes up there.</summary>
        public float FallPull { get; }

        public NectarRowPiece[] Row { get; }

        /// <summary>
        /// The solved recipe's ingredients that drift deep in the nectar, small and hazy: not the pale ones, which there would only be
        /// soft pale lumps in pink.
        /// </summary>
        public IReadOnlyList<NectarIngredient> Deep { get; }

        public IReadOnlyList<NectarIngredient> Next { get; }

        public NectarDrop[] Drops { get; }

        internal NectarFling[] Flung { get; }

        /// <summary>How many bubbles rise in the nectar.</summary>
        public int Bubbles => BubbleBits.Length;

        internal NectarBubble[] BubbleBits { get; }

        /// <summary>When the falling surface has passed the tray's tiles.</summary>
        public float TrayPassedAt { get; }

        /// <summary>When the whole falling surface has passed <paramref name="y"/>.</summary>
        public float PassedAt(float y)
        {
            foreach ((float at, float front) in _falls)
            {
                if (front > y)
                {
                    return at;
                }
            }

            return At.Empty;
        }

        /// <summary>How far over the middle of a place's ingredient the surface has come as it lifts it off (a share of its size).</summary>
        internal const float LiftShare = 0.30f;

        private static IReadOnlyList<NectarIngredient> Clear(IReadOnlyList<NectarIngredient> kinds)
        {
            var clear = new List<NectarIngredient>();
            foreach (NectarIngredient kind in kinds)
            {
                if (kind != NectarIngredient.Ginger && kind != NectarIngredient.Coconut && kind != NectarIngredient.Vanilla)
                {
                    clear.Add(kind);
                }
            }

            return clear.Count > 0 ? clear : kinds;
        }

        private static NectarFling[] MakeFlung()
        {
            var r = new NectarRandom(31u);
            var flung = new NectarFling[14];
            for (int i = 0; i < flung.Length; i++)
            {
                // One beside the other across the sheet, none on another.
                float across = ((i * 5 % flung.Length) + r.Between(0.2f, 0.8f)) / flung.Length, at = r.Between(-0.015f, 0.26f) * (i % 3 != 0 ? 1f : 0.1f), x = r.Between(-260f, 300f), y = r.Between(-420f, 160f);
                flung[i] = new NectarFling(across, at, x, y, r.Between(0.30f, 0.80f), i % 2);
            }

            return flung;
        }

        private NectarDrop[] MakeDrops()
        {
            var drops = new List<NectarDrop>();
            float land = LandsShare * Width, rise = At.Rise, full = At.Full, up = At.SignUp - 0.08f;
            // Where the nectar comes down; at the page's sides as the flood nears its line; round the sign as it breaks through.
            Spray(drops, 7, rise - 0.02f, land, Height - 90f, 10, 2100f, 38f, -96f, 130f, 0.42f, 0.95f, 0.42f, 0.60f);
            Spray(drops, 8, rise + 0.08f, land - 60f, Height * 0.80f, 6, 1700f, 42f, -100f, 150f, 0.36f, 0.80f, 0.36f, 0.5f);
            Spray(drops, 9, full - 0.24f, Width * 0.20f, Level + 90f, 5, 1150f, 34f, -82f, 150f, 0.4f, 0.9f, 0.34f, 0.46f);
            Spray(drops, 12, full - 0.22f, Width * 0.82f, Level + 90f, 5, 1150f, 34f, -98f, 150f, 0.4f, 0.9f, 0.34f, 0.46f);
            for (int i = 0; i < 6; i++)
            {
                // Small ones, each on its own.
                float side = i < 3 ? -1f : 1f, out_ = i % 3;
                drops.Add(new NectarDrop(up + (0.035f * out_) + (i < 3 ? 0f : 0.02f), 0.36f, SignX + (side * (215f + (72f * out_))), Level + 10f, side * (90f + (70f * out_)), -980f + (170f * out_), 2, 0.44f - (0.08f * out_)));
            }

            return drops.ToArray();
        }

        /// <summary>Where across the page the thrown nectar comes down, and the flood comes up.</summary>
        internal const float LandsShare = 0.75f;

        private static void Spray(List<NectarDrop> drops, uint seed, float at, float x, float y, int count, float speed, float spread, float aim, float wide, float small, float big, float shortest, float longest)
        {
            var r = new NectarRandom(seed);
            for (int i = 0; i < count; i++)
            {
                float a = Radians(aim + r.Between(-spread, spread)), v = speed * r.Between(0.5f, 1.12f), late = r.Between(0f, 0.06f), life = r.Between(shortest, longest), dx = r.Between(-wide, wide);
                drops.Add(new NectarDrop(at + late, life, x + dx, y, Cos(a) * v, Sin(a) * v, i % 3, r.Between(small, big) * (1.25f - (0.55f * i / count))));
            }
        }

        private static NectarBubble[] MakeBubbles()
        {
            var r = new NectarRandom(5u);
            var bubbles = new NectarBubble[12];
            for (int i = 0; i < bubbles.Length; i++)
            {
                bool near = i % 4 == 0;
                float place = r.Between(0.03f, 0.97f), phase = r.Next(), speed = r.Between(170f, 400f), size = near ? r.Between(0.36f, 0.60f) : r.Between(0.13f, 0.28f), sway = r.Between(8f, 22f), turn = r.Between(0f, 6.3f), beat = r.Between(2.2f, 4.4f);
                // The near ones pass beside the sign, never over its words.
                bubbles[i] = new NectarBubble(near ? (i % 8 != 0 ? 0.02f : 0.83f) + (0.15f * place) : place, phase, speed, size, sway, turn, beat, near);
            }

            return bubbles;
        }
    }

    /// <summary>A bubble rising in the nectar: its place across, where in its rise it starts, its speed, size, sway, that sway's phase and beat, and whether it passes before the fruit.</summary>
    internal readonly struct NectarBubble
    {
        public NectarBubble(float place, float phase, float speed, float size, float sway, float turn, float beat, bool near)
        {
            Place = place;
            Phase = phase;
            Speed = speed;
            Size = size;
            Sway = sway;
            Turn = turn;
            Beat = beat;
            Near = near;
        }

        public float Place { get; }

        public float Phase { get; }

        public float Speed { get; }

        public float Size { get; }

        public float Sway { get; }

        public float Turn { get; }

        public float Beat { get; }

        public bool Near { get; }
    }

    /// <summary>A tiny seeded generator (xorshift), so that a passage's bits lie the same every time.</summary>
    internal struct NectarRandom
    {
        private uint _x;

        public NectarRandom(uint seed)
        {
            _x = unchecked((seed * 2654435761u) + 1u);
            _x = _x == 0u ? 1u : _x;
        }

        public float Next()
        {
            _x ^= _x << 13;
            _x ^= _x >> 17;
            _x ^= _x << 5;
            return (float)(_x / 4294967296.0);
        }

        public float Between(float a, float b) => a + ((b - a) * Next());
    }

    /// <summary>
    /// The nectar's surface at a moment: its front and back edge at <see cref="Points"/> points across the page (reference units), seen a
    /// little from above. One is made for a passage and set every frame.
    /// </summary>
    public sealed class NectarSurface
    {
        /// <summary>The points along it, and how high it swells at the page's side opposite to where the nectar fell in (reference units).</summary>
        public const int Points = 33;

        private const float Slosh = 58f;

        public NectarSurface(float width)
        {
            Width = width;
            X = new float[Points];
            Front = new float[Points];
            Back = new float[Points];
            for (int i = 0; i < Points; i++)
            {
                X[i] = width * i / (Points - 1);
            }
        }

        public float Width { get; }

        public float[] X { get; }

        public float[] Front { get; }

        public float[] Back { get; }

        /// <summary>Its height in the page's middle without the waves, and half the height its top shows with.</summary>
        public float Level { get; private set; }

        public float Open { get; private set; }

        /// <summary>The front edge's highest point (the least y), and the lowest of its back edge and, while its top is a line, its front one: above that the page shows.</summary>
        public float Highest { get; private set; }

        public float PageShowsTo { get; private set; }

        public void Set(NectarPassageScene scene, float t)
        {
            float rise = scene.At.Rise, full = scene.At.Full, drain = scene.At.Drain;
            Level = BloomNectarPassage.Level(scene, t);
            Open = (9f + (0.058f * Math.Max(0f, Level - scene.Level))) * Mix(0.30f, 1f, Span(t, rise, 0.15f));
            float m = Width / 2f, lands = NectarPassageScene.LandsShare * Width;
            float rough = 1f + (2.6f * (Span(t, rise, 0.1f) - Smooth(Span(t, full - 0.24f, 0.50f)))) + (1.8f * (Span(t, drain, 0.10f) - (0.6f * Span(t, drain + 0.2f, 0.2f))));
            // It comes up under where the nectar falls and runs over to the other side; the swell goes there and back, dying away.
            float young = 1f - Span(t, rise, 0.30f), mound = 170f * young * Span(t, rise, 0.05f), wide = 260f + (900f * (1f - young));
            float tilt = t < drain + 0.3f ? Wave(t - rise - 0.10f, Slosh, 3.4f, 6.6f) : 0f, up = t - scene.At.SignUp + 0.06f;
            Highest = float.MaxValue;
            float back = float.MinValue, front = float.MinValue;
            for (int i = 0; i < Points; i++)
            {
                float x = X[i], d = Math.Abs(x - m), q = (x - lands) / wide, hill = Exp(-q * q);
                float wave = rough * ((5.5f * Sin((x * 0.0082f) + (t * 5.2f))) + (3.6f * Sin((x * 0.0151f) - (t * 6.4f) + 1.1f)) + (1.8f * Sin((x * 0.031f) + (t * 9f) + 2f)));
                wave += (tilt * (m - x) / m) - (mound * hill) + (230f * young * (1f - hill));
                if (up > 0f && up < 1.2f)
                {
                    // The ring the sign throws as it breaks the surface.
                    float f = d - 330f - (1100f * up), a = f / 85f, b = (f + 180f) / 100f;
                    wave += ((-34f * Exp(-a * a)) + (12f * Exp(-b * b) * Clamp(up * 8f))) * Exp(-3.6f * up);
                }

                float r = d / (m * 1.2f), e = (float)Math.Sqrt(Math.Max(0f, 1f - (r * r)));
                Front[i] = Level + (Open * e) + wave;
                Back[i] = Level - (Open * e) + (0.55f * wave);
                Highest = Math.Min(Highest, Front[i]);
                front = Math.Max(front, Front[i]);
                back = Math.Max(back, Back[i]);
            }

            PageShowsTo = Open < 30f ? Math.Max(front, back) : back;
        }

        /// <summary>The front edge, the back one, and the middle between them, at <paramref name="x"/>.</summary>
        public float At(float x) => At(Front, x);

        public float BackAt(float x) => At(Back, x);

        public float MiddleAt(float x) => (At(Front, x) + At(Back, x)) / 2f;

        private float At(float[] edge, float x)
        {
            float q = Math.Max(0f, Math.Min(Points - 1.001f, x / Width * (Points - 1)));
            int i = (int)q;
            return edge[i] + ((edge[i + 1] - edge[i]) * (q - i));
        }
    }
}
