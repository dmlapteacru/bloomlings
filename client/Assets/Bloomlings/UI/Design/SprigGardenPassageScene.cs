using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// A clod of the slide: where across a page of 1080 units, how far under the slide's front it is at first and at the end (units;
    /// over it if less than none), its size, how far on it rocks on the way (degrees of its swing), where in its swing and its hops it is and how high they are, and which
    /// of the sheet's five it is.
    /// </summary>
    public readonly struct PassageTumble
    {
        public PassageTumble(float x, float from, float to, float size, float spin, float phase, float hop, int kind)
        {
            X = x;
            From = from;
            To = to;
            Size = size;
            Spin = spin;
            Phase = phase;
            Hop = hop;
            Kind = kind;
        }

        public float X { get; }

        public float From { get; }

        public float To { get; }

        public float Size { get; }

        public float Spin { get; }

        public float Phase { get; }

        public float Hop { get; }

        public int Kind { get; }
    }

    /// <summary>A piece of a picture that is drawn straight, without a turn: its box in the picture (whole pixels, so the phone cuts it as it is) and on the page (units).</summary>
    public readonly struct PassagePiece
    {
        public PassagePiece(Box source, Box to)
        {
            Source = source;
            To = to;
        }

        public Box Source { get; }

        public Box To { get; }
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
    /// the first bite's trench over the next garden's foot (its beds, frame and lawn show in it at once), the checkpoint the won reward
    /// flies to, the shovel's card and the trowel's way home to it; and its bits drawn from fixed seeds (the slide's clods, crumbs,
    /// leaves, puffs), the same every time.
    /// </summary>
    public sealed class PassageScene
    {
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
            Wide = width / 1080f;
            Braking = SprigGardenPassage.Braking(height);
            In1X = FootX + 182f;
            In1Y = FootY + 16f;
            Hole = new Box(FootX - 470f, Math.Min(next.Bottom - 380f, FootY - 190f), In1X + 40f, Math.Min(next.Bottom + 130f, height - 90f));
            In2X = Hole.Right - 214f;
            In2Y = Hole.Top + 44f;
            // The owner's trowel on its card: its tip's place in his picture (garden-shovel.png) and its length there.
            TipX = icon.Left + (icon.Width * SprigGardenDig.TipX / SprigGardenDig.TrowelPixels);
            TipY = icon.Top + (icon.Height * SprigGardenDig.TipY / 385f);
            HomeSize = icon.Width * 1.4f / (SprigGardenPassageSheet.Trowel.Source.Height * SprigGardenPassageSheet.Trowel.Scale);
            Home = SprigGardenPassage.HomeKeys(this);

            // The clods that tumble before the slide, the biggest first, and those that roll down over it.
            var r = new Seeds(5u);
            Ahead = new PassageTumble[Sizes.Length];
            for (int i = 0; i < Ahead.Length; i++)
            {
                float from = r.Between(-60f, 120f), to = r.Between(130f, 600f), spin = r.Between(300f, 760f), phase = r.Between(0f, 3f);
                Ahead[i] = new PassageTumble(Sizes[i].X, from, to, Sizes[i].Size * 0.8f, i % 2 == 1 ? spin : -spin, phase, r.Between(50f, 150f), i % 5);
            }

            Rolls = new PassageTumble[18];
            for (int i = 0; i < Rolls.Length; i++)
            {
                float x = r.Between(20f, 1060f), from = r.Between(-860f, -160f), on = r.Between(90f, 420f), size = r.Between(0.26f, 0.66f), spin = r.Between(200f, 620f);
                Rolls[i] = new PassageTumble(x, from, from + on, size, i % 3 != 0 ? spin : -spin, i * 1.7f, 0f, i % 5);
            }

            // The dust at the slide's front all the way down, and as it comes to rest at the page's foot.
            float hit = SprigGardenPassage.SignHitAt, bite = SprigGardenPassage.BiteAt, bite2 = SprigGardenPassage.Bite2At, slide = SprigGardenPassage.SlideAt;
            Puffs = new PassageThrow[9 + Dust + 6 + 2];
            int n = 9;
            for (int i = 0; i < Dust; i++)
            {
                float at = slide + 0.03f + (0.0145f * i), x = r.Between(0f, 1080f), size = r.Between(1.4f, 2.4f);
                Puffs[n++] = new PassageThrow(at, r.Between(0.22f, 0.32f), x * Wide, SprigGardenPassage.Front(height, x, at) - 30f, 0f, 0f, 0, size, 0f);
            }

            for (int i = 0; i < 6; i++)
            {
                Puffs[n++] = new PassageThrow(SprigGardenPassage.ShutAt - 0.03f + (0.006f * i), 0.32f, (60f + (192f * i)) * Wide, height - 40f - (50f * (i % 2)), 0f, 0f, 0, 2.6f, 0f);
            }

            // The heap bursts in dust as the trench breaks through it, gone again before the beds in that are to be seen.
            Puffs[n++] = new PassageThrow(SprigGardenPassage.BiteAt - 0.012f, 0.095f, FootX - 150f, FootY + 60f, 0f, 0f, 0, 1.7f, 0f);
            Puffs[n] = new PassageThrow(SprigGardenPassage.BiteAt - 0.012f, 0.10f, In1X + 30f, FootY + 70f, 0f, 0f, 0, 1.8f, 0f);

            // The sign's landing and the bites raise dust round the trench, never over the beds in it: the second bite's goes up with the wall it breaks.
            Puffs[0] = new PassageThrow(hit, 0.24f, FootX - 190f, FootY + 20f, 0f, 0f, 0, 1.05f, 0f);
            Puffs[1] = new PassageThrow(hit + 0.01f, 0.24f, FootX + 190f, FootY + 24f, 0f, 0f, 0, 1.15f, 0f);
            Puffs[2] = new PassageThrow(SprigGardenPassage.StabAt, 0.24f, In1X - 80f, In1Y + 26f, 0f, 0f, 0, 0.9f, 0f);
            Puffs[3] = new PassageThrow(bite - 0.005f, 0.24f, Hole.Left + 60f, Hole.Top + 40f, 0f, 0f, 0, 1.4f, 0f);
            Puffs[4] = new PassageThrow(bite, 0.24f, Hole.Right + 70f, Hole.Top + 90f, 0f, 0f, 0, 1.5f, 0f);
            Puffs[5] = new PassageThrow(bite, 0.24f, Hole.Left + 250f, Hole.Top - 70f, 0f, 0f, 0, 1.5f, 0f);
            Puffs[6] = new PassageThrow(bite2 + 0.02f, 0.13f, In2X - 60f, In2Y - 520f, 0f, 0f, 0, 1.4f, 0f);
            Puffs[7] = new PassageThrow(bite2 + 0.03f, 0.13f, In2X - 360f, In2Y - 560f, 0f, 0f, 0, 1.4f, 0f);
            Puffs[8] = new PassageThrow(bite2 + 0.04f, 0.13f, In2X + 160f, In2Y - 640f, 0f, 0f, 0, 1.3f, 0f);

            // The crumbs: thrown up along the slide's front, then by each blow.
            Crumbs = new PassageThrow[58 + 12 + 9 + 8 + 8 + 22];
            n = 0;
            for (int i = 0; i < 58; i++)
            {
                float at = slide + (0.0075f * i), time = r.Between(0.16f, 0.24f), x = r.Between(0f, 1080f), vx = r.Between(-500f, 500f), vy = r.Between(-300f, 1100f), size = r.Between(0.5f, 1.2f);
                Crumbs[n++] = new PassageThrow(at, time, x * Wide, SprigGardenPassage.Front(height, x, at) + 30f, vx, vy, i % 6, size, r.Between(-520f, 520f));
            }

            Spray(3u, hit, FootX, FootY - 34f, 12, 1000f, 62f, -90f, 0.22f, 0.30f, 150f, ref n);
            Spray(11u, SprigGardenPassage.StabAt, In1X - 40f, In1Y - 10f, 9, 1200f, 60f, -120f, 0.24f, 0.30f, 70f, ref n);
            Spray(21u, bite, In1X - 150f, In1Y - 10f, 8, 2000f, 58f, -100f, 0.20f, 0.27f, 170f, ref n);
            Spray(27u, SprigGardenPassage.Stab2At, In2X, In2Y, 8, 1100f, 60f, -110f, 0.16f, 0.22f, 70f, ref n);
            Spray(31u, bite2, In2X - 60f, In2Y - 40f, 22, 3300f, 40f, -116f, 0.12f, 0.19f, 190f, ref n);
            KeepOffTheStones();

            // The leaves off the sign: quick, out over the page's sides, and gone before the trench reaches "Find:".
            r = new Seeds(91u);
            Leaves = new PassageThrow[5];
            for (int i = 0; i < Leaves.Length; i++)
            {
                float side = i == 0 || i == 3 ? -1f : 1f, time = r.Between(0.17f, 0.20f), x = FootX + (side * r.Between(260f, 420f)), y = FootY - r.Between(520f, 1060f);
                float vx = side * r.Between(1100f, 1900f), vy = -r.Between(500f, 1300f), size = r.Between(0.30f, 0.42f), spin = r.Between(-300f, 300f);
                Leaves[i] = new PassageThrow(bite + (0.005f * i), time, x, y, vx, vy, 0, size, spin, r.Between(0f, 360f));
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

        /// <summary>The first bite's trench.</summary>
        public Box Hole { get; }

        /// <summary>The trowel's tip on its card, and its size there (1: the sheet's own).</summary>
        public float TipX { get; }

        public float TipY { get; }

        public float HomeSize { get; }

        /// <summary>The page's width beside a phone's 1080 units: what lies across the slide is spread by it.</summary>
        internal float Wide { get; }

        /// <summary>When the slide's face begins to brake, where its foot is then and how fast it goes.</summary>
        internal (float At, float Foot, float Speed) Braking { get; }

        /// <summary>The trowel's way home from the second bite: its places, leans and sizes, worked out once.</summary>
        internal PassageWay Home { get; }

        /// <summary>The slide's clods: those tumbling before it, and those rolling down over it.</summary>
        public PassageTumble[] Ahead { get; }

        public PassageTumble[] Rolls { get; }

        public PassageThrow[] Crumbs { get; }

        public PassageThrow[] Puffs { get; }

        public PassageThrow[] Leaves { get; }

        /// <summary>The puffs of dust along the slide's front.</summary>
        private const int Dust = 27;

        /// <summary>Where the clods before the slide start across the page and how big they are, no two alike: a dozen clods, then as many crumbs of clods between them.</summary>
        private static readonly (float X, float Size)[] Sizes =
        {
            (150f, 1.0f), (330f, 0.62f), (505f, 1.12f), (690f, 0.50f), (880f, 0.80f), (1010f, 0.55f), (240f, 0.42f), (600f, 0.72f), (790f, 0.40f), (60f, 0.55f), (420f, 0.38f), (960f, 0.36f),
            (110f, 0.30f), (280f, 0.26f), (460f, 0.30f), (560f, 0.24f), (650f, 0.33f), (740f, 0.26f), (840f, 0.30f), (920f, 0.24f), (1040f, 0.30f), (380f, 0.22f), (200f, 0.24f), (720f, 0.22f),
        };

        /// <summary>No crumb flies across a stone in the earth: one whose way would starts a little to one side, or is left out (it has no time to fly) where that does not help.</summary>
        private void KeepOffTheStones()
        {
            for (int i = 0; i < Crumbs.Length; i++)
            {
                PassageThrow c = Crumbs[i];
                for (int aside = 0; CrossesAStone(i); aside++)
                {
                    if (aside == 8)
                    {
                        Crumbs[i] = new PassageThrow(c.At, 0f, c.X, c.Y, c.SpeedX, c.SpeedY, c.Kind, c.Size, c.Spin);
                        break;
                    }

                    float dx = 60f * ((aside / 2) + 1) * (aside % 2 == 0 ? 1f : -1f);
                    Crumbs[i] = new PassageThrow(c.At, c.Time, c.X + dx, c.Y, c.SpeedX, c.SpeedY, c.Kind, c.Size, c.Spin);
                }
            }
        }

        private bool CrossesAStone(int i)
        {
            for (int step = 0; step <= 40; step++)
            {
                float t = Crumbs[i].At + (Crumbs[i].Time * step / 40f);
                PassagePose at = SprigGardenPassage.Crumb(this, i, t);
                if (at.Shows && SprigGardenPassage.OnAStone(this, at.X, at.Y, 24f, t))
                {
                    return true;
                }
            }

            return false;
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
