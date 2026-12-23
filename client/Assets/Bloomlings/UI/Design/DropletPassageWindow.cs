using System;
using Cells = Bloomlings.Client.UI.Design.DropletPassageSheet;
using Colors = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using Way = Bloomlings.Client.UI.Design.DropletPassage;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The passage's clear window with the next rewards (a round one for one reward, a wide wiped patch for more), opening where a drop fell and
    /// standing whole until the leaf wipes it away; the rewards won on their way to the bar; and the water the leaf pushes before it and leaves
    /// behind it.
    /// </summary>
    public sealed partial class DropletPassageScene
    {
        /// <summary>The window's edge: points round it.</summary>
        private const int Round = 60;

        /// <summary>How small drops fall (units a second squared).</summary>
        private const float Gravity = 4200f;

        /// <summary>The light falls from the upper left.</summary>
        private const float LightX = -0.55f, LightY = -0.835f;

        private readonly float[] _edgeX = new float[Round + 1], _edgeY = new float[Round + 1], _outX = new float[Round + 1], _outY = new float[Round + 1], _along = new float[Round + 1];

        /// <summary>How far the window has opened, of its own size: half of it at once, then past it and back.</summary>
        private float Grown(float t) => Way.Mix(0.5f, 1f, Way.Back(Way.Span(t, At.Burst, 0.17f), 1.5f));

        /// <summary>The window's edge at <paramref name="t"/>, watery, as smooth on its first frame as later, wobbling as it opens.</summary>
        private void Outline(float t)
        {
            float grown = Grown(t), since = t - At.Burst, across = Places.WindowAcross * grown, down = Places.WindowDown * grown, power = 2f / Places.WindowPower;
            float wobble = Way.Spring(since - 0.05f, 0.055f, 9f, 36f);
            for (int i = 0; i <= Round; i++)
            {
                float f = 2f * Way.Pi * i / Round, cos = Way.Cos(f), sin = Way.Sin(f), r = 1f + (0.012f * Way.Cos((3f * f) + 1f)) + (0.011f * Way.Cos((5f * f) + 0.4f));
                _edgeX[i] = Places.WindowX + (across * (1f + wobble) * r * Math.Sign(cos) * Way.Pow(Math.Abs(cos), power));
                _edgeY[i] = Places.WindowY + (down * (1f - wobble) * r * Math.Sign(sin) * Way.Pow(Math.Abs(sin), power));
            }

            _along[0] = 0f;
            for (int i = 0; i <= Round; i++)
            {
                int a = i == 0 ? Round - 1 : i - 1, b = i == Round ? 1 : i + 1;
                float dx = _edgeX[b] - _edgeX[a], dy = _edgeY[b] - _edgeY[a], l = Math.Max(1e-5f, (float)Math.Sqrt((dx * dx) + (dy * dy)));
                (_outX[i], _outY[i]) = (dy / l, -dx / l);
                if (i > 0)
                {
                    float sx = _edgeX[i] - _edgeX[i - 1], sy = _edgeY[i] - _edgeY[i - 1];
                    _along[i] = _along[i - 1] + (float)Math.Sqrt((sx * sx) + (sy * sy));
                }
            }
        }

        // ---- What the leaf has left of the words and the window --------------------------------------------------------------

        /// <summary>
        /// What is left of "Next reward" at <paramref name="t"/>, from here to the right: the leaf's first bow wipes it away with the letters. The cut is
        /// straight down, under the leaf over its whole height.
        /// </summary>
        public float WordsFrom(float t)
        {
            float half = DropletPassagePlaces.WordsSize * 0.42f * Page.Unit;
            return t < At.Come ? 0f : t >= At.Over1 ? Page.Width : Leaf.Pose(t) is DropletLeafPose p ? Way.Clamp(DropletPassageLeaf.Cut(p, Places.WordsY - half, Places.WordsY + half) / Page.Width) * Page.Width : 0f;
        }

        /// <summary>What is left of the window and its rewards at <paramref name="t"/>, from the left to here: the leaf's second bow wipes them away.</summary>
        public float WindowTo(float t)
        {
            float half = Places.WindowDown * 0.8f;
            return t < At.Bow2 ? Page.Width : t >= At.Over2 ? 0f : Leaf.Pose(t) is DropletLeafPose p ? Way.Clamp(DropletPassageLeaf.Cut(p, Places.WindowY - half, Places.WindowY + half) / Page.Width) * Page.Width : 0f;
        }

        /// <summary>The garden seen clearly through the window: the page's own background, where it is, deeper toward the edge; in the background's picture (shares of it).</summary>
        public void Window(DropletPassageMesh mesh, float t)
        {
            mesh.Begin(1f, 1f);
            if (t < At.Burst || t >= At.Over2)
            {
                return;
            }

            Outline(t);
            Rgba deep = Colors.DropletClear;
            for (int ring = 0; ring < 4; ring++)
            {
                float f = ring switch { 0 => 0f, 1 => 0.60f, 2 => 0.84f, _ => 1f }, bright = ring switch { 0 => 1.12f, 1 => 1.10f, 2 => 1.04f, _ => 0.90f }, far = f * f * f;
                for (int i = 0; i <= Round; i++)
                {
                    float x = Way.Mix(Places.WindowX, _edgeX[i], f), y = Way.Mix(Places.WindowY, _edgeY[i], f), lit = (_outX[i] * LightX) + (_outY[i] * LightY);
                    float shade = bright - (0.30f * Way.Pow(f, 6f) * Way.Clamp(lit)) + (0.10f * Way.Pow(f, 5f) * Way.Clamp(-lit));
                    mesh.Point(x, y, (x - Page.Cover.Left) / Page.Cover.Width, (y - Page.Cover.Top) / Page.Cover.Height,
                        DropletPassageMesh.Tint(shade * Way.Mix(1f, deep.R / 255f, far), shade * Way.Mix(1f, deep.G / 255f, far), shade * Way.Mix(1f, deep.B / 255f, far), 1f));
                }
            }

            Net(mesh, 0, 4, Round + 1);
        }

        /// <summary>The window's light behind the rewards, its watery rim with the beads the splash left on it, and the splash; then each reward's shade.</summary>
        public void Rim(DropletPassageMesh mesh, float t)
        {
            mesh.Begin(Cells.Width, Cells.Height);
            if (t < At.Burst || t >= At.Over2)
            {
                return;
            }

            float u = Page.Unit, x = Places.WindowX, y = Places.WindowY, grown = Grown(t);
            Outline(t);
            mesh.Cell(Cells.Soft, x, y - (6f * u), Places.WindowAcross * 2.05f * grown, Places.WindowDown * 2.05f * grown, 0f, DropletPassageMesh.Tint(Colors.DropletLight, 0.92f * Way.Span(t, At.Burst + 0.02f, 0.16f)));

            // The rim laid along the edge again and again, a new piece where the picture begins anew.
            int pieces = Places.Rewards > 1 ? 6 : 4;
            float whole = _along[Round], wide = 27f * u * Math.Min(1f, 0.4f + (0.6f * grown));
            for (int j = 0, i = 0; j < pieces; j++)
            {
                float from = whole * j / pieces, to = whole * (j + 1) / pieces;
                int first = mesh.Points, n = 0;
                RimPoint(mesh, from, from, to, wide);
                n++;
                for (; i <= Round && _along[i] < to - 0.01f; i++)
                {
                    if (_along[i] > from + 0.01f)
                    {
                        RimPoint(mesh, _along[i], from, to, wide);
                        n++;
                    }
                }

                RimPoint(mesh, to, from, to, wide);
                Net(mesh, first, n + 1, 2);
            }

            var dice = new DropletPassageDice(4u);
            for (int i = 0; i < 17; i++)
            {
                float f = i < 10 ? dice.Next(0.12f, 0.88f) * Way.Pi : dice.Next(0f, 6.28f), r = dice.Next(4.5f, 13f) * u, off = dice.Next(-4f, 17f) * u, tall = dice.Next(1f, 1.15f), at = f / (2f * Way.Pi) * Round;
                int a = Math.Min(Round - 1, (int)at);
                float ex = Way.Mix(_edgeX[a], _edgeX[a + 1], at - a), ey = Way.Mix(_edgeY[a], _edgeY[a + 1], at - a), dx = ex - x, dy = ey - y, l = Math.Max(1f, (float)Math.Sqrt((dx * dx) + (dy * dy)));
                float v = Way.Span(t, At.Burst + 0.06f + (0.006f * i), 0.10f);
                Drop(mesh, 3 + (i % 2), ex + (dx / l * off), ey + (dy / l * off), r * v, tall, 0f, v);
            }

            float splash = Way.Span(t, At.Burst, 0.30f);
            if (splash < 1f)
            {
                float w = Places.WindowAcross * 2f * Way.Mix(0.5f, 1.42f, Way.Out3(splash));
                mesh.Cell(Cells.Ring, x, y, w, w * Places.WindowDown / Places.WindowAcross, 0f, DropletPassageMesh.Clear(0.95f * Way.Pow(1f - splash, 1.4f)));
                Spray(mesh, t - At.Burst, x, y, 11, 1500f, 9u, Places.WindowAcross * 0.55f);
            }

            for (int i = 0; i < Slots.Length; i++)
            {
                if (Next(i, t) is Shown next)
                {
                    mesh.Cell(Cells.Soft, next.X + (8f * u), next.Y + (22f * u), next.Side * 1.22f * next.Scale, next.Side * 1.12f * next.Scale, 0f, DropletPassageMesh.Tint(Colors.DropletShade, 0.50f));
                }
            }
        }

        /// <summary>
        /// A point in one plain colour: the soft light's middle, where it is whole. Its places are a little apart (<paramref name="across"/> and
        /// <paramref name="down"/>, −1 to 1): a triangle whose three places are one is not drawn at all.
        /// </summary>
        private static int Lit(DropletPassageMesh mesh, float x, float y, float across, float down, uint tint) => mesh.Point(x, y, Cells.Soft.CenterX + (3f * across), Cells.Soft.CenterY + (3f * down), tint);

        private void RimPoint(DropletPassageMesh mesh, float at, float from, float to, float wide)
        {
            int i = 0;
            while (i < Round - 1 && _along[i + 1] < at)
            {
                i++;
            }

            float v = Way.Clamp((at - _along[i]) / Math.Max(1e-4f, _along[i + 1] - _along[i])), x = Way.Mix(_edgeX[i], _edgeX[i + 1], v), y = Way.Mix(_edgeY[i], _edgeY[i + 1], v), nx = Way.Mix(_outX[i], _outX[i + 1], v), ny = Way.Mix(_outY[i], _outY[i + 1], v);
            float lit = Way.Clamp(0.62f + (0.55f * ((nx * LightX) + (ny * LightY)))), place = Cells.Rim.Left + ((at - from) / (to - from) * (Cells.Rim.Width - 1f));
            Rgba dim = Colors.DropletRim;
            uint tint = DropletPassageMesh.Tint(Way.Mix(dim.R / 255f, 1f, lit), Way.Mix(dim.G / 255f, 1f, lit), Way.Mix(dim.B / 255f, 1f, lit), 1f);
            mesh.Point(x + (nx * wide), y + (ny * wide), place, Cells.Rim.Top + 1f, tint);
            mesh.Point(x - (nx * wide), y - (ny * wide), place, Cells.Rim.Bottom - 1f, tint);
        }

        /// <summary>A reward in the window at a moment: its icon's middle and side, its scale, its turn (degrees), and its count's scale (0: none yet).</summary>
        public readonly struct Shown
        {
            public Shown(float x, float y, float side, float scale, float turn, float count)
            {
                X = x;
                Y = y;
                Side = side;
                Scale = scale;
                Turn = turn;
                Count = count;
            }

            public float X { get; }

            public float Y { get; }

            public float Side { get; }

            public float Scale { get; }

            public float Turn { get; }

            public float Count { get; }
        }

        /// <summary>Next reward <paramref name="i"/>: it is in the window from its first frame and grows with it, breathes while it is read, and stays where it is until the leaf wipes it away: its checkpoint answers it.</summary>
        public Shown? Next(int i, float t)
        {
            if (t < At.Burst || t >= At.Over2)
            {
                return null;
            }

            float since = t - At.Burst, open = Math.Min(1f, Grown(t)), v = Way.Span(since, 0f, 0.15f);
            Box icon = Slots[i].Icon;
            float breath = 1f + (0.012f * Way.Sin((Math.Max(0f, since - 0.3f) * 6.5f) - (i * 0.8f))), turn = Slots.Length == 1 ? Way.Spring(since - 0.05f, 7f, 7.5f, 21f) : Way.Spring(since - 0.035f, 5f, 8f, 21f), scale = Way.Mix(0.5f, 1f, Way.Back(v, 2f));
            return new Shown(Way.Mix(Places.WindowX, icon.CenterX, open), Way.Mix(Places.WindowY, icon.CenterY, open), icon.Height, scale * breath, turn, scale);
        }

        /// <summary>"Next reward": its place, its scale and its alpha. It comes in over five frames from the drop's hit, from four fifths of its size.</summary>
        public (float Y, float Scale, float Alpha) Words(float t)
        {
            float v = Way.Span(t, At.Burst - (WordsFor / 5f), WordsFor);
            return v <= 0f || t >= At.Over1 ? (0f, 0f, 0f) : (Places.WordsY + (10f * Page.Unit * (1f - Way.Out2(v))), Way.Mix(0.80f, 1f, Way.Back(v, 1.7f)), Way.Smooth(v));
        }

        /// <summary>How long "Next reward" takes to come in.</summary>
        private const float WordsFor = 5f / 60f;

        /// <summary>Two glints while the rewards are read, on the upper corners of the row's last icon and its first one, clear of their counts.</summary>
        public void Shine(DropletPassageMesh mesh, float t)
        {
            mesh.Begin(Cells.Width, Cells.Height);
            for (int i = 0; i < 2; i++)
            {
                Box icon = Slots[i == 0 ? Places.TopRow - 1 : 0].Icon;
                (float late, float x, float side) = i == 0 ? (0.42f, icon.Right - (icon.Width * 0.14f), 92f) : (0.66f, icon.Left + (icon.Width * 0.10f), 70f);
                float v = (t - At.Burst - late) / 0.34f;
                if (v > 0f && v < 1f)
                {
                    float s = side * Page.Unit * Way.Sin(Way.Pi * v);
                    mesh.Cell(Cells.Glint, x, icon.Top + (icon.Height * 0.12f), s, s, 50f * v, Whole);
                }
            }
        }

        /// <summary>Small drops thrown out all round.</summary>
        private void Spray(DropletPassageMesh mesh, float t, float x, float y, int count, float speed, uint seed, float off)
        {
            var dice = new DropletPassageDice(seed);
            float u = Page.Unit;
            for (int i = 0; i < count; i++)
            {
                float f = 2f * Way.Pi * (i + dice.Next()) / count, v = speed * dice.Next(0.55f, 1.1f), life = dice.Next(0.24f, 0.36f), r = dice.Next(6f, 15f), reach = off + (v * t * u);
                if (t > 0f && t < life)
                {
                    float k = Math.Min(1f, t / life * 8f) * (1f - In2(Way.Span(t / life, 0.5f, 0.5f)));
                    Drop(mesh, 3, x + (Way.Cos(f) * reach), y + (Way.Sin(f) * ((off * 0.8f) + (v * t * u))) - (160f * u * t) + (0.5f * Gravity * u * t * t), r * u * k, 1f, 0f, 1f);
                }
            }
        }

        // ---- The leaf and its water ----------------------------------------------------------------------------------------

        /// <summary>The leaf's own net: points across it and along it.</summary>
        private const int LeafAcross = 3, LeafAlong = 16;

        /// <summary>Under the leaf: the water standing along the first bow's edge, the wet lines behind the leaf, the drops it throws ahead, and its shade.</summary>
        public void UnderLeaf(DropletPassageMesh mesh, float t)
        {
            mesh.Begin(Cells.Width, Cells.Height);
            DropletLeafPose? pose = Leaf.Pose(t);
            if (t >= At.Come)
            {
                Ridge(mesh, pose, t);
                Trails(mesh, 1, At.Come, At.Over1, t);
                Trails(mesh, 2, At.Bow2, At.Over2, t);
                Flung(mesh, t);
            }

            Glints(mesh, t);
            if (pose is DropletLeafPose p)
            {
                float u = Page.Unit, dx = (22f + (60f * p.Lift)) * u, dy = (34f + (80f * p.Lift)) * u;
                LeafNet(mesh, p, dx, dy, shade: true, DropletPassageMesh.Tint(Colors.DropletShade, 0.46f - (0.16f * p.Lift)));
            }
        }

        /// <summary>The leaf itself, in its own picture.</summary>
        public void LeafBlade(DropletPassageMesh mesh, float t)
        {
            mesh.Begin(Cells.LeafWidth, Cells.LeafHeight);
            if (Leaf.Pose(t) is DropletLeafPose p)
            {
                LeafNet(mesh, p, 0f, 0f, shade: false, Whole);
            }
        }

        private static void LeafNet(DropletPassageMesh mesh, in DropletLeafPose p, float dx, float dy, bool shade, uint tint)
        {
            int first = mesh.Points;
            for (int row = 0; row < LeafAlong; row++)
            {
                float v = row / (LeafAlong - 1f), along = DropletPassageLeaf.Length - (((v * Cells.LeafHeight) - Cells.LeafTipY) / Cells.LeafScale);
                for (int column = 0; column < LeafAcross; column++)
                {
                    float c = column / (LeafAcross - 1f);
                    (float x, float y) = DropletPassageLeaf.Place(p, along, (c - 0.5f) * Cells.LeafWidth / Cells.LeafScale);
                    if (shade)
                    {
                        mesh.Point(x + dx, y + dy, Cells.LeafShade.Left + (((c * Cells.LeafWidth) + Cells.ShadeMargin) / Cells.ShadeWidth * Cells.LeafShade.Width), Cells.LeafShade.Top + (((v * Cells.LeafHeight) + Cells.ShadeMargin) / Cells.ShadeHeight * Cells.LeafShade.Height), tint);
                    }
                    else
                    {
                        mesh.Point(x, y, c * Cells.LeafWidth, v * Cells.LeafHeight, tint);
                    }
                }
            }

            Net(mesh, first, LeafAlong, LeafAcross);
        }

        /// <summary>The water the leaf pushed to the first bow's edge: it stands there until the second bow takes it.</summary>
        private void Ridge(DropletPassageMesh mesh, in DropletLeafPose? pose, float t)
        {
            if (t >= At.Over2)
            {
                return;
            }

            float u = Page.Unit, wide = 26f * u, along = 0f, px = 0f, py = 0f;
            int first = mesh.Points;
            for (int i = 0; i <= LowerColumns; i++)
            {
                float x = LowerX(i, t), y = Edge(x, t), xa = LowerX(Math.Max(0, i - 1), t), xb = LowerX(Math.Min(LowerColumns, i + 1), t), dx = xb - xa, dy = Edge(xb, t) - Edge(xa, t), l = Math.Max(1e-3f, (float)Math.Sqrt((dx * dx) + (dy * dy)));
                float side = pose is DropletLeafPose p ? DropletPassageLeaf.Side(p, x, y) : 0f, alpha = t < At.Over1 ? Way.Clamp(-side / (60f * u)) : t >= At.Bow2 ? Way.Clamp((-side / (40f * u)) + 0.5f) : 1f;
                if (t < At.Bow2 && y > Places.Bow(x) + 1f)
                {
                    // On the turn's way down it thins out toward the leaf, under which that ends.
                    alpha *= Way.Clamp((TurnedDown(x, t) - (y - Places.Bow(x))) / (120f * u));
                }

                along += i == 0 ? 0f : (float)Math.Sqrt(((x - px) * (x - px)) + ((y - py) * (y - py)));
                (px, py) = (x, y);
                float nx = -dy / l, ny = dx / l, place = Cells.Rim.Left + (ThereAndBack(along / (430f * u)) * (Cells.Rim.Width - 1f));
                uint tint = DropletPassageMesh.Clear(alpha);
                mesh.Point(x - (nx * wide), y - (ny * wide), place, Cells.Rim.Top + 1f, tint);
                mesh.Point(x + (nx * wide), y + (ny * wide), place, Cells.Rim.Bottom - 1f, tint);
            }

            Net(mesh, first, LowerColumns + 1, 2);
        }

        /// <summary>There and back along a picture: 0 to 1 to 0.</summary>
        private static float ThereAndBack(float v)
        {
            float m = v - (2f * (float)Math.Floor(v / 2f));
            return Math.Abs(m - 1f);
        }

        private const float TrailFor = 0.30f;

        /// <summary>The wet lines behind the leaf, strongest right behind it, running down and off.</summary>
        private void Trails(DropletPassageMesh mesh, int bow, float from, float to, float t)
        {
            if (t <= from || t >= to + TrailFor)
            {
                return;
            }

            const int steps = 15;
            float u = Page.Unit, a = Math.Max(from, t - TrailFor), b = Math.Min(to, t) - 1e-4f;
            (float low, float high) = bow == 1 ? (0.05f, 1f) : (0.02f, 0.98f);
            int first = mesh.Points;
            for (int i = 0; i < steps; i++)
            {
                float q = Way.Mix(a, b, i / (steps - 1f)), age = Math.Max(0f, t - q), alpha = 0.62f * Way.Pow(1f - (age / TrailFor), 1.5f) * Math.Min(1f, age / 0.02f), run = 540f * Way.Pow(age, 1.3f) * u;
                DropletLeafPose p = Leaf.Straight(q);
                float place = Cells.Trail.Left + (ThereAndBack(i * 40f / 96f) * (Cells.Trail.Width - 1f)), l = p.Size * DropletPassageLeaf.Length;
                uint tint = DropletPassageMesh.Clear(alpha);
                mesh.Point(p.X + (l * high * p.AlongX), p.Y - (l * high * p.AlongY) + run, place, Cells.Trail.Top + 1f, tint);
                mesh.Point(p.X + (l * low * p.AlongX), p.Y - (l * low * p.AlongY) + run, place, Cells.Trail.Bottom - 1f, tint);
            }

            Net(mesh, first, steps, 2);
        }

        /// <summary>The drops the leaf throws off its fore edge, falling out of its way.</summary>
        private void Flung(DropletPassageMesh mesh, float t)
        {
            var dice = new DropletPassageDice(23u);
            float u = Page.Unit;
            for (int bow = 1; bow <= 2; bow++)
            {
                (float from, float to, int count, float side) = bow == 1 ? (At.Come + 0.02f, At.Over1, 9, 1f) : (At.Bow2, At.Over2 - 0.05f, 8, -1f);
                for (int i = 0; i < count; i++)
                {
                    float at = Way.Mix(from, to, (i + dice.Next()) / count * 0.92f), v = dice.Next(0.12f, 0.92f), life = dice.Next(0.20f, 0.30f), sx = side * dice.Next(700f, 1900f), sy = dice.Next(-1150f, 0f), r = dice.Next(7f, 19f), age = t - at;
                    if (age > 0f && age < life && at + life < At.Taps + 0.22f && Leaf.Pose(at) is DropletLeafPose p)
                    {
                        (float x, float y) = DropletPassageLeaf.Place(p, v * DropletPassageLeaf.Length, DropletPassageLeaf.Edge(v, side > 0f));
                        float k = Math.Min(1f, age / life * 7f) * (1f - In2(Way.Span(age / life, 0.55f, 0.45f)));
                        Drop(mesh, 3 + (i % 2), x + (sx * u * age), y + (((sy * age) + (0.5f * Gravity * age * age)) * u), r * u * k, 1f, 0f, 1f);
                    }
                }
            }
        }

        /// <summary>The small glints at the next checkpoint's right as it answers, clear of the plaque over it, its count under it and the points at its left (its light and its swell are the page's: <see cref="Answer"/>).</summary>
        private void Glints(DropletPassageMesh mesh, float t)
        {
            float side = Page.Next.Width;
            for (int i = 0; i < 3; i++)
            {
                float v = (t - AnswersAt - (0.04f * i)) / 0.26f;
                if (v > 0f && v < 1f)
                {
                    float f = i == 0 ? -0.62f : i == 1 ? 0.06f : -1.02f, far = side * (i == 1 ? 0.86f : 0.74f), s = side * (i == 1 ? 0.26f : 0.34f) * Way.Sin(Way.Pi * v);
                    mesh.Cell(Cells.Glint, Page.Next.CenterX + (Way.Cos(f) * far), Page.Next.CenterY + (Way.Sin(f) * far), s, s, 40f * v, DropletPassageMesh.Tint(Colors.DropletGlow, 1f));
                }
            }
        }

        /// <summary>Beads that roll down along the leaf's fore edge: from where along it, how fast, their radius (units).</summary>
        private static readonly (float From, float Speed, float Radius)[] Rolling = { (0.98f, 1.7f, 30f), (0.80f, 1.3f, 22f), (0.62f, 1.5f, 34f), (0.45f, 1.1f, 20f), (0.33f, 0.8f, 27f), (1.12f, 1.6f, 24f) };

        /// <summary>Drops left on the clean glass that run off at once: shares of the screen, how far (units), their radius (units).</summary>
        private static readonly (float X, float Y, float Far, float Radius)[] Leftover = { (0.05f, 0.30f, 210f, 15f), (0.955f, 0.36f, 220f, 14f), (0.93f, 0.62f, 200f, 15f), (0.06f, 0.66f, 180f, 14f) };

        /// <summary>Over the leaf: the water pushed before its fore edge, the beads rolling on it, and a few last drops running off the clean glass.</summary>
        public void OverLeaf(DropletPassageMesh mesh, float t)
        {
            mesh.Begin(Cells.Width, Cells.Height);
            float u = Page.Unit;
            if (Leaf.Pose(t) is DropletLeafPose p)
            {
                const int steps = 15;
                bool back = t >= (At.Over1 + At.Bow2) / 2f;
                float side = back ? -1f : 1f, there = Way.Clamp((t - At.Come - 0.03f) / 0.03f);
                int first = mesh.Points;
                for (int i = 0; i < steps; i++)
                {
                    float v = Way.Mix(0.10f, 0.97f, i / (steps - 1f)), edge = DropletPassageLeaf.Edge(v, !back), place = Cells.Rim.Left + (ThereAndBack(i * 0.22f) * (Cells.Rim.Width - 1f));
                    uint tint = DropletPassageMesh.Clear(0.85f * there * Way.Pow(Way.Sin(Way.Pi * Way.Clamp((v - 0.10f) / 0.87f)), 0.4f));
                    (float ox, float oy) = DropletPassageLeaf.Place(p, v * DropletPassageLeaf.Length, edge + (side * 30f));
                    (float ix, float iy) = DropletPassageLeaf.Place(p, v * DropletPassageLeaf.Length, edge - (side * 22f));
                    mesh.Point(ox, oy, place, Cells.Rim.Top + 1f, tint);
                    mesh.Point(ix, iy, place, Cells.Rim.Bottom - 14f, tint);
                }

                Net(mesh, first, steps, 2);
                float from = back ? At.Bow2 : At.Come + 0.05f;
                for (int i = 0; i < Rolling.Length; i++)
                {
                    float v = Rolling[i].From - (Rolling[i].Speed * Math.Max(0f, t - from) * 1.1f);
                    if (v > 0.08f && v < 0.97f)
                    {
                        (float x, float y) = DropletPassageLeaf.Place(p, v * DropletPassageLeaf.Length, DropletPassageLeaf.Edge(v, !back) - (side * 8f));
                        Drop(mesh, i % 2 == 0 ? 3 : 4, x, y, Rolling[i].Radius * p.Size, 1.12f, 0f, Way.Span(t, from, 0.03f));
                    }
                }
            }

            for (int i = 0; i < Leftover.Length; i++)
            {
                float at = i == 0 ? At.Over1 - 0.04f : i == 1 ? At.Over1 + 0.06f : i == 2 ? At.Bow2 + 0.10f : At.Over2 - 0.04f, v = (t - at) / 0.30f;
                if (v > 0f && v < 1f)
                {
                    (float x, float y, float far, float r) = Leftover[i];
                    Drop(mesh, GardenAt(x, y, 1f), x * Page.Width, (y * Page.Height) + (far * u * ((0.3f * v) + (0.7f * v * v))), r * u * Math.Min(1f, v * 8f), 1.08f, 0f, 0.75f * (1f - In2(Way.Span(v, 0.6f, 0.4f))));
                }
            }
        }

        // ---- The rewards won -----------------------------------------------------------------------------------------------

        /// <summary>A won reward on its way: its icon's middle and side, its scale across and down, its count's scale, and whether it is still in the pot.</summary>
        public readonly struct Flying
        {
            public Flying(float x, float y, float side, float wide, float tall, float count, bool inside)
            {
                X = x;
                Y = y;
                Side = side;
                Wide = wide;
                Tall = tall;
                Count = count;
                Inside = inside;
            }

            public float X { get; }

            public float Y { get; }

            public float Side { get; }

            public float Wide { get; }

            public float Tall { get; }

            public float Count { get; }

            public bool Inside { get; }
        }

        /// <summary>The opening of the pot the reward comes out of.</summary>
        private float MouthY => Page.Pot.Top + (Page.Pot.Height * DropletDropLook.MouthY);

        /// <summary>
        /// Won reward <paramref name="i"/>: it rises out of the pot's mouth behind its lip and flies up. A single one goes right on, a breath in the air
        /// with its count, a coin turning over once, never edge on; several fan out over the garden first (<see cref="Fanned"/>) and hang there
        /// together to be seen, then leave one after another. Each dives right onto its checkpoint and goes into it. Null before and after.
        /// </summary>
        public Flying? Won(int i, float t, bool coin)
        {
            float s = t - At.Out - (DropletPassageTimes.FanGap * i), dived = (t - At.Leave - (DropletPassageTimes.Gap * i)) / At.Dive, met = (dived - 1f) * At.Dive / DropletPassageTimes.Meet;
            if (s <= 0f || met >= 1f)
            {
                return null;
            }

            float mx = Page.Pot.CenterX, x2 = Page.Won.CenterX, y2 = Page.Won.CenterY, full = WonSide, last = Page.Won.Width / full, small = Math.Min(0.56f, Page.Pot.Width * 0.72f / full);
            float low = MouthY + (full * small * 0.50f), high = MouthY - (full * small * 0.30f);
            if (s <= At.Rise)
            {
                float rise = Way.Clamp(s / At.Rise);
                return new Flying(mx, Way.Mix(low, high, (0.6f * rise) + (0.4f * rise * rise)), full * small, 1f, 1f, 0f, true);
            }

            if (met >= 0f)
            {
                return new Flying(x2, y2, full * last * Way.Mix(1f, 0.40f, Way.In2(met)), 1f, 1f, 0f, false);
            }

            return At.Won == 1 ? Single(dived, coin, full, small, last, high) : Fanning(i, t, (s - At.Rise) / At.Fly, dived, full, small, last, high);
        }

        /// <summary>How big a won reward is in the air: smaller the more there are.</summary>
        private float WonSide => (At.Won switch { 1 => 236f, 2 => 212f, 3 => 204f, 4 => 184f, _ => 162f }) * Page.Unit;

        /// <summary>A single won reward's way, <paramref name="v"/> of it done.</summary>
        private Flying Single(float v, bool coin, float full, float small, float last, float high)
        {
            float u = Page.Unit, mx = Page.Pot.CenterX, x2 = Page.Won.CenterX;
            float up = Way.Clamp(v / 0.52f), down = Way.Clamp((v - 0.48f) / 0.52f), e = (0.5f * ((0.35f * up) + (0.65f * Way.Smooth(up)))) + (0.5f * ((0.30f * down) + (0.70f * down * down)));
            float over = Way.Mix(mx, x2, 0.5f) + (110f * u);
            float x = ((1f - e) * (1f - e) * mx) + (2f * (1f - e) * e * over) + (e * e * x2), y = Way.Mix(high, Page.Won.CenterY, e);
            float size = v < 0.5f ? Way.Mix(small, 1f, Way.Smooth(Way.Clamp(v / 0.42f))) : Way.Mix(1f, last, Way.In2(Way.Clamp((v - 0.52f) / 0.48f)));
            // Out of an outer pot it bends along the screen's edge, its count with it.
            float half = (full * size * 0.62f) + (8f * u);
            x = Math.Max(half, Math.Min(Page.Width - half, x));
            float climb = Way.Sin(Way.Pi * Way.Clamp(v / 0.42f)), dive = Way.Sin(Way.Pi * Way.Clamp((v - 0.60f) / 0.40f)), stretch = 0.17f * ((climb * climb) + (dive * dive));
            float turned = coin ? Math.Max(0.38f, Math.Abs(Way.Cos(Way.Pi * Way.Smooth(Way.Clamp(v / 0.44f))))) : 1f;
            return new Flying(x, y, full * size, (1f - (stretch * 0.6f)) * turned, 1f + stretch, CountOf(v, 0.20f, 0.20f), false);
        }

        /// <summary>The place of won reward <paramref name="i"/> in the fan they hang in: a row bent down at its ends, over the page's middle, midway between the pots and the bar.</summary>
        public (float X, float Y) Fanned(int i)
        {
            float u = Page.Unit, middle = (At.Won - 1) / 2f, step = At.Won switch { 2 => 300f, 3 => 288f, 4 => 240f, _ => 204f }, off = i - middle;
            return ((Page.Width / 2f) + (off * step * u), Way.Mix(MouthY, Page.Won.CenterY, 0.52f) + (At.Won < 3 ? 0f : 34f * off * off * u));
        }

        /// <summary>One of several won rewards: up to its place in the fan (<paramref name="v"/> of the way), hanging there, then onto the bar (<paramref name="dived"/> of that way).</summary>
        private Flying Fanning(int i, float t, float v, float dived, float full, float small, float last, float high)
        {
            float u = Page.Unit, leave = At.Leave + (DropletPassageTimes.Gap * i), there = leave - DropletPassageTimes.Hang;
            (float px, float py) = Fanned(i);
            float e = Way.Out2(Way.Clamp(v)), climb = Way.Sin(Way.Pi * Way.Clamp(v)), gather = Way.Smooth(Way.Span(t, leave - 0.07f, 0.07f));
            // Up fast and out, a breath of a sway while they hang, a little dip before each leaves.
            py += u * ((-6f * Way.Sin(Math.Max(0f, t - there) * 9f)) + (16f * gather));
            float x = Way.Mix(Page.Pot.CenterX, px, e), y = Way.Mix(high, py, e), size = Way.Mix(small, 1f, Way.Back(Way.Clamp(v), 1.4f)) * (1f + (0.05f * gather)), stretch = 0.15f * climb * climb;
            if (dived > 0f)
            {
                // Up first, then across: past the ones still hanging, not over them.
                float k = (0.2f * dived) + (0.8f * dived * dived), cx = Way.Mix(px, Page.Won.CenterX, 0.04f), cy = Way.Mix(py, Page.Won.CenterY, 0.70f), fast = Way.Sin(Way.Pi * dived);
                x = ((1f - k) * (1f - k) * px) + (2f * (1f - k) * k * cx) + (k * k * Page.Won.CenterX);
                y = ((1f - k) * (1f - k) * py) + (2f * (1f - k) * k * cy) + (k * k * Page.Won.CenterY);
                size = Way.Mix(1.05f, last, Way.In2(dived));
                stretch = 0.15f * fast * fast;
            }

            return new Flying(x, y, full * size, 1f - (stretch * 0.6f), 1f + stretch, CountOf(v, 0.35f, 0.45f), false);
        }

        /// <summary>A won reward's count popping up on it, <paramref name="v"/> of the way done.</summary>
        private static float CountOf(float v, float from, float time)
        {
            float count = Way.Span(v, from, time);
            return count <= 0f ? 0f : Way.Mix(0.5f, 1f, Way.Back(count, 2.2f));
        }

        /// <summary>How strong the light behind the pot the rewards leave is: the page draws it, behind the pot.</summary>
        public float PotLight(float t) => Way.Smooth(Way.Span(t, DropletPassageTimes.Hold, 0.10f)) * (1f - Way.Smooth(Way.Span(t, At.Out + (DropletPassageTimes.FanGap * (At.Won - 1)) + 0.12f, 0.30f)));

        /// <summary>Under the won rewards: the water leaping out of the pot with them, each one's soft light, and the rings and the glints where they land.</summary>
        public void WonLight(DropletPassageMesh mesh, float t)
        {
            mesh.Begin(Cells.Width, Cells.Height);
            float u = Page.Unit, mx = Page.Pot.CenterX, my = MouthY, x2 = Page.Won.CenterX, y2 = Page.Won.CenterY, side = Page.Won.Width, away = x2 < Page.Plaque.CenterX ? -1f : 1f;
            int n = At.Won;
            var dice = new DropletPassageDice(3u);
            for (int i = 0; i < 8; i++)
            {
                float f = Way.Mix(-150f, -30f, (i + dice.Next()) / 8f) * Way.Pi / 180f, speed = 1150f * dice.Next(0.55f, 1.1f), life = dice.Next(0.30f, 0.42f), r = dice.Next(8f, 15f), age = t - (At.Out + (At.Rise * 0.5f) + dice.Next(0f, 0.02f));
                if (age > 0f && age < life)
                {
                    float k = Math.Min(1f, age / life * 8f) * (1f - In2(Way.Span(age / life, 0.6f, 0.4f)));
                    Drop(mesh, 3, mx + (Way.Cos(f) * speed * age * u) + (((i * 0.618f % 1f) - 0.5f) * 60f * u), my + (((Way.Sin(f) * speed * age) + (0.5f * Gravity * age * age)) * u), r * u * k, 1f, 0f, 1f);
                }
            }

            for (int i = 0; i < n; i++)
            {
                if (Won(i, t, coin: false) is Flying w && !w.Inside)
                {
                    float risen = At.Out + At.Rise + (DropletPassageTimes.FanGap * i), lands = At.First + (DropletPassageTimes.Gap * i);
                    mesh.Cell(Cells.Soft, w.X, w.Y, w.Side * 1.9f, w.Side * 1.9f, 0f, DropletPassageMesh.Tint(Colors.DropletGlow, 0.50f * Way.Span(t, risen, 0.05f) * (1f - Way.Span(t, lands, DropletPassageTimes.Meet))));
                }

                bool last = i == n - 1;
                float since = t - At.First - (DropletPassageTimes.Gap * i), ring = since / (last ? 0.30f : 0.16f);
                if (ring > 0f && ring < 1f)
                {
                    float s = side * Way.Mix(1f, last ? 1.75f : 1.5f, Way.Out3(ring));
                    mesh.Cell(Cells.Ring, x2, y2, s, s, 0f, DropletPassageMesh.Tint(Colors.DropletGlow, Way.Pow(1f - ring, 1.4f) * (last ? 1f : 0.8f)));
                }

                // Glints at the checkpoint's side away from the plaque: none over the stage's number.
                for (int j = 0; last && j < 5; j++)
                {
                    float q = (since - (0.012f * j)) / 0.27f;
                    if (q > 0f && q < 1f)
                    {
                        float f = Way.Mix(-46f, 58f, j / 4f) * Way.Pi / 180f, d = side * Way.Mix(0.54f, 1.02f, Way.Out3(q)), s = side * 0.42f * Way.Pow(Way.Sin(Way.Pi * q), 0.8f);
                        mesh.Cell(Cells.Glint, x2 + (away * Way.Cos(f) * d), y2 + (Way.Sin(f) * d), s, s, 60f * q, DropletPassageMesh.Tint(Colors.DropletGlow, 1f));
                    }
                }
            }
        }
    }
}
