using System;
using Cells = Bloomlings.Client.UI.Design.DropletPassageSheet;
using Colors = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using Way = Bloomlings.Client.UI.Design.DropletPassage;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The passage's clear window with the next rewards (a round one for one reward, a wide wiped patch for more), opening where a drop fell and
    /// closing to a drop of its own water; the rewards won on their way to the bar; and the water the leaf pushes before it and leaves behind it.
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

        /// <summary>How far the window has closed (0 to 1).</summary>
        private float Closing(float t) => Way.Span(t, At.Close, At.Closed - At.Close);

        /// <summary>
        /// The window's edge at <paramref name="t"/>, watery, wobbling as it opens, closing to a drop's round. Gives how much it is still a window
        /// (1 to 0) and how wide it is of its own width.
        /// </summary>
        private (float Open, float Wide) Edge(float t)
        {
            float u = Page.Unit, c = Closing(t), e = (Way.Smooth(c) * 0.7f) + (c * 0.3f), small = 50f * u, grown = Way.Mix(0.22f, 1f, Way.Back(Way.Span(t, At.Burst, 0.17f), 1.5f)), since = t - At.Burst;
            float across = Way.Mix(Places.WindowAcross * grown, small, e), down = Way.Mix(Places.WindowDown * grown, small * 1.12f, e), power = 2f / Way.Mix(Places.WindowPower, 2f, e);
            float wobble = Way.Spring(since - 0.05f, 0.055f, 9f, 36f) + (c > 0f && c < 1f ? 0.05f * Way.Sin(Way.Pi * c) : 0f), uneven = 1f + (3f * Math.Max(0f, 1f - (since / 0.25f)));
            for (int i = 0; i <= Round; i++)
            {
                float f = 2f * Way.Pi * i / Round, cos = Way.Cos(f), sin = Way.Sin(f), r = 1f + (((0.012f * Way.Cos((3f * f) + 1f)) + (0.011f * Way.Cos((5f * f) + 0.4f))) * uneven);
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

            return (1f - e, across / Places.WindowAcross);
        }

        /// <summary>The garden seen clearly through the window: the page's own background, where it is, deeper toward the edge; in the background's picture (shares of it).</summary>
        public void Window(DropletPassageMesh mesh, float t)
        {
            mesh.Begin(1f, 1f);
            if (t < At.Burst || t >= At.Pop)
            {
                return;
            }

            Edge(t);
            float there = t > At.Closed - 0.03f ? Way.Clamp((At.Closed - t) / 0.03f) : 1f;
            Rgba deep = Colors.DropletClear;
            for (int ring = 0; ring < 4; ring++)
            {
                float f = ring switch { 0 => 0f, 1 => 0.60f, 2 => 0.84f, _ => 1f }, bright = ring switch { 0 => 1.12f, 1 => 1.10f, 2 => 1.04f, _ => 0.90f }, far = f * f * f;
                for (int i = 0; i <= Round; i++)
                {
                    float x = Way.Mix(Places.WindowX, _edgeX[i], f), y = Way.Mix(Places.WindowY, _edgeY[i], f), lit = (_outX[i] * LightX) + (_outY[i] * LightY);
                    float shade = bright - (0.30f * Way.Pow(f, 6f) * Way.Clamp(lit)) + (0.10f * Way.Pow(f, 5f) * Way.Clamp(-lit));
                    mesh.Point(x, y, (x - Page.Cover.Left) / Page.Cover.Width, (y - Page.Cover.Top) / Page.Cover.Height,
                        DropletPassageMesh.Tint(shade * Way.Mix(1f, deep.R / 255f, far), shade * Way.Mix(1f, deep.G / 255f, far), shade * Way.Mix(1f, deep.B / 255f, far), there));
                }
            }

            Net(mesh, 0, 4, Round + 1);
        }

        /// <summary>The window's light behind the rewards, its watery rim with the beads the splash left on it, and the splash; then each reward's shade.</summary>
        public void Rim(DropletPassageMesh mesh, float t)
        {
            mesh.Begin(Cells.Width, Cells.Height);
            if (t < At.Burst || t > At.Pop)
            {
                return;
            }

            float u = Page.Unit, x = Places.WindowX, y = Places.WindowY, grown = Way.Mix(0.22f, 1f, Way.Back(Way.Span(t, At.Burst, 0.17f), 1.5f));
            (float open, _) = Edge(t);
            mesh.Cell(Cells.Soft, x, y - (6f * u), Places.WindowAcross * 2.05f * grown, Places.WindowDown * 2.05f * grown, 0f, DropletPassageMesh.Tint(Colors.DropletLight, 0.92f * Way.Span(t, At.Burst + 0.02f, 0.16f) * Way.Pow(open, 1.5f)));

            // The rim laid along the edge again and again, a new piece where the picture begins anew.
            int pieces = Places.Rewards > 1 ? 6 : 4;
            float whole = _along[Round], wide = 27f * u * Way.Mix(0.55f, 1f, open), alpha = Way.Clamp(open * 2.2f);
            for (int j = 0, i = 0; j < pieces; j++)
            {
                float from = whole * j / pieces, to = whole * (j + 1) / pieces;
                int first = mesh.Points, n = 0;
                RimPoint(mesh, from, from, to, wide, alpha);
                n++;
                for (; i <= Round && _along[i] < to - 0.01f; i++)
                {
                    if (_along[i] > from + 0.01f)
                    {
                        RimPoint(mesh, _along[i], from, to, wide, alpha);
                        n++;
                    }
                }

                RimPoint(mesh, to, from, to, wide, alpha);
                Net(mesh, first, n + 1, 2);
            }

            var dice = new DropletPassageDice(4u);
            for (int i = 0; i < 17; i++)
            {
                float f = i < 10 ? dice.Next(0.12f, 0.88f) * Way.Pi : dice.Next(0f, 6.28f), r = dice.Next(4.5f, 13f) * u, off = dice.Next(-4f, 17f) * u, tall = dice.Next(1f, 1.15f), at = f / (2f * Way.Pi) * Round;
                int a = Math.Min(Round - 1, (int)at);
                float ex = Way.Mix(_edgeX[a], _edgeX[a + 1], at - a), ey = Way.Mix(_edgeY[a], _edgeY[a + 1], at - a), dx = ex - x, dy = ey - y, l = Math.Max(1f, (float)Math.Sqrt((dx * dx) + (dy * dy)));
                float v = Way.Span(t, At.Burst + 0.06f + (0.006f * i), 0.10f) * open * open;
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
                    mesh.Cell(Cells.Soft, next.X + (8f * u), next.Y + (22f * u), next.Side * 1.22f * next.Scale, next.Side * 1.12f * next.Scale, 0f, DropletPassageMesh.Tint(Colors.DropletShade, 0.50f * next.Alpha));
                }
            }
        }

        /// <summary>
        /// A point in one plain colour: the soft light's middle, where it is whole. Its places are a little apart (<paramref name="across"/> and
        /// <paramref name="down"/>, −1 to 1): a triangle whose three places are one is not drawn at all.
        /// </summary>
        private static int Lit(DropletPassageMesh mesh, float x, float y, float across, float down, uint tint) => mesh.Point(x, y, Cells.Soft.CenterX + (3f * across), Cells.Soft.CenterY + (3f * down), tint);

        private void RimPoint(DropletPassageMesh mesh, float at, float from, float to, float wide, float alpha)
        {
            int i = 0;
            while (i < Round - 1 && _along[i + 1] < at)
            {
                i++;
            }

            float v = Way.Clamp((at - _along[i]) / Math.Max(1e-4f, _along[i + 1] - _along[i])), x = Way.Mix(_edgeX[i], _edgeX[i + 1], v), y = Way.Mix(_edgeY[i], _edgeY[i + 1], v), nx = Way.Mix(_outX[i], _outX[i + 1], v), ny = Way.Mix(_outY[i], _outY[i + 1], v);
            float lit = Way.Clamp(0.62f + (0.55f * ((nx * LightX) + (ny * LightY)))), place = Cells.Rim.Left + ((at - from) / (to - from) * (Cells.Rim.Width - 1f));
            Rgba dim = Colors.DropletRim;
            uint tint = DropletPassageMesh.Tint(Way.Mix(dim.R / 255f, 1f, lit), Way.Mix(dim.G / 255f, 1f, lit), Way.Mix(dim.B / 255f, 1f, lit), alpha);
            mesh.Point(x + (nx * wide), y + (ny * wide), place, Cells.Rim.Top + 1f, tint);
            mesh.Point(x - (nx * wide), y - (ny * wide), place, Cells.Rim.Bottom - 1f, tint);
        }

        /// <summary>A reward in the window at a moment: its icon's middle and side, its scale, its turn (degrees), its alpha, and its count's scale (0: none yet).</summary>
        public readonly struct Shown
        {
            public Shown(float x, float y, float side, float scale, float turn, float alpha, float count)
            {
                X = x;
                Y = y;
                Side = side;
                Scale = scale;
                Turn = turn;
                Alpha = alpha;
                Count = count;
            }

            public float X { get; }

            public float Y { get; }

            public float Side { get; }

            public float Scale { get; }

            public float Turn { get; }

            public float Alpha { get; }

            public float Count { get; }
        }

        /// <summary>Next reward <paramref name="i"/>: it comes up out of the water, breathes while it is read, and goes under with the window. It never travels: its checkpoint answers it.</summary>
        public Shown? Next(int i, float t)
        {
            float late = DropletPassageTimes.RiseGap * i, v = Way.Span(t, At.Burst + 0.014f + late, 0.125f);
            if (v <= 0f || t >= At.Closed)
            {
                return null;
            }

            float c = Closing(t), wide = Math.Min(1f, WideAt(t)), size = c > 0f ? Way.Pow(wide, 0.75f) : 1f, since = t - At.Burst, u = Page.Unit;
            Box icon = Slots[i].Icon;
            float breath = 1f + (0.012f * Way.Sin((Math.Max(0f, since - 0.3f) * 6.5f) - (i * 0.8f))), turn = Slots.Length == 1 ? Way.Spring(since - 0.05f, 7f, 7.5f, 21f) : Way.Spring(since - 0.035f - late, 5f, 8f, 21f);
            float count = Way.Span(t, At.Burst + 0.04f + late, 0.10f);
            return new Shown(Way.Mix(Places.WindowX, icon.CenterX, wide), Way.Mix(Places.WindowY, icon.CenterY, wide) + (34f * u * (1f - Way.Out2(v))), icon.Height, Way.Back(v, 2f) * size * breath, turn,
                1f - Way.Smooth(Way.Span(c, 0.50f, 0.22f)), count <= 0f ? 0f : Way.Back(count, 2.4f) * size);
        }

        /// <summary>How wide the window is at <paramref name="t"/> of its own width.</summary>
        private float WideAt(float t)
        {
            float c = Closing(t), e = (Way.Smooth(c) * 0.7f) + (c * 0.3f);
            return Way.Mix(Way.Mix(0.22f, 1f, Way.Back(Way.Span(t, At.Burst, 0.17f), 1.5f)), 50f * Page.Unit / Places.WindowAcross, e);
        }

        /// <summary>"Next reward": its place and its scale. It pops up and shrinks away as the window closes, and never fades: an outlined letter half gone shows its outline through its face.</summary>
        public (float Y, float Scale) Words(float t)
        {
            float v = Way.Span(t, At.Burst - 0.01f, 0.13f), gone = Way.Span(t, At.Close, 0.11f);
            return v <= 0f || gone >= 1f ? (0f, 0f) : (Places.WordsY + (14f * Page.Unit * (1f - Way.Out2(v))), Way.Back(v, 2.2f) * (1f - (gone * gone)));
        }

        /// <summary>Over the rewards: two glints while they are read, then the window's own water running together over them, blue.</summary>
        public void Closing(DropletPassageMesh mesh, float t)
        {
            mesh.Begin(Cells.Width, Cells.Height);
            float u = Page.Unit, x = Places.WindowX, y = Places.WindowY;
            for (int i = 0; i < 2; i++)
            {
                (float late, float gx, float gy, float side) = i == 0 ? (0.42f, 0.42f, -0.44f, 92f) : (0.72f, -0.46f, -0.30f, 70f);
                float v = (t - At.Burst - late) / 0.34f;
                if (v > 0f && v < 1f)
                {
                    float s = side * u * Way.Sin(Way.Pi * v);
                    mesh.Cell(Cells.Glint, x + (gx * Places.WindowAcross), y + (gy * Places.WindowDown), s, s, 50f * v, Whole);
                }
            }

            if (t > At.Close && t < At.Closed)
            {
                float c = Closing(t), alpha = Way.Smooth(Way.Span(c, 0.32f, 0.46f)) * (1f - Way.Span(t, At.Closed - 0.03f, 0.03f));
                Edge(t);
                Rgba light = Colors.DropletWaterLight, body = Colors.DropletWater, deep = Colors.DropletWaterDeep;
                float reach = 0f, foot = 0f;
                int first = mesh.Points;
                for (int ring = 0; ring < 3; ring++)
                {
                    for (int i = 0; i <= Round; i++)
                    {
                        float f = ring == 0 ? 0f : ring == 1 ? 0.55f : 1f, lit = 0.10f * ((_outX[i] * LightX) + (_outY[i] * LightY));
                        Rgba tone = ring == 0 ? light : ring == 1 ? body : deep;
                        lit = ring == 0 ? 0f : ring == 1 ? lit : -lit;
                        Lit(mesh, Way.Mix(x, _edgeX[i], f), Way.Mix(y - (ring == 0 ? 10f * u : 0f), _edgeY[i], f), (_edgeX[i] - x) * f / Places.WindowAcross, (_edgeY[i] - y) * f / Places.WindowDown, DropletPassageMesh.Tint((tone.R / 255f) + lit, (tone.G / 255f) + lit, (tone.B / 255f) + lit, alpha));
                        reach = Math.Max(reach, _edgeX[i] - x);
                        foot = Math.Max(foot, _edgeY[i] - y);
                    }
                }

                Net(mesh, first, 3, Round + 1);
                mesh.Cell(Cells.Soft, x - (Way.Mix(Places.WindowAcross, 16f * u, c) * 0.4f), y - (Way.Mix(Places.WindowDown, 22f * u, c) * 0.5f), 60f * u, 40f * u, -30f, DropletPassageMesh.Clear(0.85f * alpha));
                mesh.Cell(Cells.Soft, x, y + (foot * 0.52f), reach * 1.5f, foot * 0.80f, 0f, DropletPassageMesh.Tint(Colors.DropletWaterLight, 0.62f * alpha));
            }

            // The drop the window closed to pops.
            float pop = Way.Span(t, At.Pop, 0.22f);
            if (pop > 0f && pop < 1f)
            {
                float w = 260f * u * Way.Mix(0.35f, 1f, Way.Out3(pop));
                mesh.Cell(Cells.Ring, x, y, w, w, 0f, DropletPassageMesh.Clear(Way.Pow(1f - pop, 1.3f)));
                Spray(mesh, t - At.Pop, x, y, 8, 900f, 31u, 30f * u);
            }
        }

        /// <summary>The drop the window closes to: it gathers, and pops as the next reward's checkpoint lights up; null when there is none.</summary>
        public Blob? Last(float t)
        {
            float from = At.Closed - 0.045f;
            if (t < from || t >= At.Pop)
            {
                return null;
            }

            float strain = Way.Span(t, At.Pop - 0.03f, 0.03f), h = 158f * Page.Unit * Way.Mix(0.80f, 1f, Way.Back(Way.Span(t, from, 0.07f), 2.2f)) * (1f + (0.10f * strain));
            return new Blob(Places.WindowX, Places.WindowY - (10f * Page.Unit), h, 1f + (0.08f * strain), 1f, 0f, Way.Span(t, from, 0.035f), 0.5f);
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
            if (t >= At.Bow1)
            {
                Ridge(mesh, pose, t);
                Trails(mesh, 1, At.Bow1, At.Over1, t);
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

            const int steps = 40;
            float u = Page.Unit, wide = 26f * u, cx = Page.Width / 2f;
            int first = mesh.Points;
            for (int i = 0; i <= steps; i++)
            {
                float x = Way.Mix(-20f * u, Page.Width + (20f * u), i / (float)steps), y = Places.Bow(x) + (3f * u * Way.Sin(x / (37f * u))), side = pose is DropletLeafPose p ? DropletPassageLeaf.Side(p, x, y) : 0f;
                float alpha = t < At.Over1 ? Way.Clamp(-side / (60f * u)) : t >= At.Bow2 ? Way.Clamp((-side / (40f * u)) + 0.5f) : 1f;
                float nx = (x - cx) / Places.Radius1, ny = (y - Places.Elbow1Y) / Places.Radius1, place = Cells.Rim.Left + (Turned(x / (430f * u)) * (Cells.Rim.Width - 1f));
                uint tint = DropletPassageMesh.Clear(alpha);
                mesh.Point(x - (nx * wide), y - (ny * wide), place, Cells.Rim.Top + 1f, tint);
                mesh.Point(x + (nx * wide), y + (ny * wide), place, Cells.Rim.Bottom - 1f, tint);
            }

            Net(mesh, first, steps + 1, 2);
        }

        /// <summary>There and back along a picture: 0 to 1 to 0.</summary>
        private static float Turned(float v)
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
                float place = Cells.Trail.Left + (Turned(i * 40f / 96f) * (Cells.Trail.Width - 1f)), l = p.Size * DropletPassageLeaf.Length;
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
                (float from, float to, int count, float side) = bow == 1 ? (At.Bow1, At.Over1, 9, 1f) : (At.Bow2, At.Over2 - 0.05f, 8, -1f);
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

        /// <summary>The small glints round the next checkpoint as it answers (its light and its swell are the page's: <see cref="Answer"/>).</summary>
        private void Glints(DropletPassageMesh mesh, float t)
        {
            float side = Page.Next.Width;
            for (int i = 0; i < 5; i++)
            {
                float v = (t - AnswersAt - (0.03f * i)) / 0.26f;
                if (v > 0f && v < 1f)
                {
                    float f = -0.4f + (i * 1.257f), s = side * 0.34f * Way.Sin(Way.Pi * v);
                    mesh.Cell(Cells.Glint, Page.Next.CenterX + (Way.Cos(f) * side * 0.74f), Page.Next.CenterY + (Way.Sin(f) * side * 0.62f), s, s, 40f * v, DropletPassageMesh.Tint(Colors.DropletGlow, 1f));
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
                float side = back ? -1f : 1f, there = Way.Clamp((t - At.Press) / 0.03f);
                int first = mesh.Points;
                for (int i = 0; i < steps; i++)
                {
                    float v = Way.Mix(0.10f, 0.97f, i / (steps - 1f)), edge = DropletPassageLeaf.Edge(v, !back), place = Cells.Rim.Left + (Turned(i * 0.22f) * (Cells.Rim.Width - 1f));
                    uint tint = DropletPassageMesh.Clear(0.85f * there * Way.Pow(Way.Sin(Way.Pi * Way.Clamp((v - 0.10f) / 0.87f)), 0.4f));
                    (float ox, float oy) = DropletPassageLeaf.Place(p, v * DropletPassageLeaf.Length, edge + (side * 30f));
                    (float ix, float iy) = DropletPassageLeaf.Place(p, v * DropletPassageLeaf.Length, edge - (side * 22f));
                    mesh.Point(ox, oy, place, Cells.Rim.Top + 1f, tint);
                    mesh.Point(ix, iy, place, Cells.Rim.Bottom - 14f, tint);
                }

                Net(mesh, first, steps, 2);
                float from = back ? At.Bow2 : At.Press;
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
                    float s = r * u * BeadCell / RunnerRadius * Math.Min(1f, v * 8f);
                    mesh.Cell(Cells.Runner, x * Page.Width, (y * Page.Height) + (far * u * ((0.3f * v) + (0.7f * v * v))), s, s, 0f, DropletPassageMesh.Clear(0.75f * (1f - In2(Way.Span(v, 0.6f, 0.4f)))));
                }
            }
        }

        // ---- The rewards won -----------------------------------------------------------------------------------------------

        /// <summary>A won reward on its way: its icon's middle and side, its scale across and down, and its count's scale.</summary>
        public readonly struct Flying
        {
            public Flying(float x, float y, float side, float wide, float tall, float count)
            {
                X = x;
                Y = y;
                Side = side;
                Wide = wide;
                Tall = tall;
                Count = count;
            }

            public float X { get; }

            public float Y { get; }

            public float Side { get; }

            public float Wide { get; }

            public float Tall { get; }

            public float Count { get; }
        }

        /// <summary>The opening of the pot the reward leaps out of; what is under it is inside the pot.</summary>
        private float MouthY => Page.Pot.Top + (Page.Pot.Height * DropletDropLook.MouthY);

        public float ShownAbove => MouthY + (Page.Pot.Width * 0.05f);

        /// <summary>Won reward <paramref name="i"/>: up out of the pot, a breath in the air with its count, down into its checkpoint; a coin turns over once. Null before and after.</summary>
        public Flying? Won(int i, float t, bool coin)
        {
            float v = (t - At.Out - (DropletPassageTimes.Gap * i)) / At.Fly;
            if (v <= 0f || v >= 1f)
            {
                return null;
            }

            int n = At.Won;
            float u = Page.Unit, mx = Page.Pot.CenterX, x2 = Page.Won.CenterX, full = (n == 1 ? 236f : n < 4 ? 188f : 164f) * u, last = Page.Won.Width / full;
            float e = (0.5f * Way.Out2(Way.Clamp(v / 0.52f))) + (0.5f * In2(Way.Clamp((v - 0.48f) / 0.52f))), fan = (i - ((n - 1) / 2f)) * (n < 4 ? 330f : 250f) * u, over = Way.Mix(mx, x2, 0.5f) + (110f * u) + fan;
            float x = ((1f - e) * (1f - e) * mx) + (2f * (1f - e) * e * over) + (e * e * x2), y = Way.Mix(MouthY + (26f * u), Page.Won.CenterY, e);
            float size = v < 0.5f ? Way.Mix(0.42f, 1f, Way.Out2(Way.Clamp(v / 0.40f))) : Way.Mix(1f, last, In2(Way.Clamp((v - 0.52f) / 0.48f)));
            // Out of an outer pot the fan bends along the screen's edge, its counts with it.
            float half = (full * size * 0.62f) + (8f * u);
            x = Math.Max(half, Math.Min(Page.Width - half, x));
            float up = Way.Sin(Way.Pi * Way.Clamp(v / 0.42f)), dive = Way.Sin(Way.Pi * Way.Clamp((v - 0.60f) / 0.40f)), stretch = 0.17f * ((up * up) + (dive * dive));
            float turned = coin && n == 1 ? Math.Max(0.05f, Math.Abs(Way.Cos(Way.Pi * Way.Smooth(Way.Clamp(v / 0.40f))))) : 1f, count = Way.Span(v, 0.20f, 0.20f);
            return new Flying(x, y, full * size, (1f - (stretch * 0.6f)) * turned, 1f + stretch, count <= 0f ? 0f : Way.Back(count, 2.2f) * (1f - Way.Span(v, 0.84f, 0.14f)));
        }

        /// <summary>Under the won rewards: the pot's light, the water leaping with them, each one's soft light, and the ring and the glints where they land.</summary>
        public void WonLight(DropletPassageMesh mesh, float t)
        {
            mesh.Begin(Cells.Width, Cells.Height);
            float u = Page.Unit, mx = Page.Pot.CenterX, my = MouthY, pot = Page.Pot.Width, x2 = Page.Won.CenterX, y2 = Page.Won.CenterY, side = Page.Won.Width;
            int n = At.Won;
            float lit = Way.Span(t, DropletPassageTimes.Hold, 0.10f) * (1f - Way.Span(t, At.Out + (DropletPassageTimes.Gap * (n - 1)) + 0.08f, 0.22f));
            if (lit > 0f)
            {
                mesh.Cell(Cells.Soft, mx, my + (6f * u), pot * 1.9f, pot * 1.1f, 0f, DropletPassageMesh.Tint(Colors.DropletGlow, 0.80f * lit));
            }

            var dice = new DropletPassageDice(3u);
            for (int i = 0; i < 8; i++)
            {
                float f = Way.Mix(-150f, -30f, (i + dice.Next()) / 8f) * Way.Pi / 180f, speed = 1150f * dice.Next(0.55f, 1.1f), life = dice.Next(0.30f, 0.42f), r = dice.Next(8f, 15f), age = t - (At.Out - 0.01f + dice.Next(0f, 0.02f));
                if (age > 0f && age < life)
                {
                    float k = Math.Min(1f, age / life * 8f) * (1f - In2(Way.Span(age / life, 0.6f, 0.4f)));
                    Drop(mesh, 3, mx + (Way.Cos(f) * speed * age * u) + (((i * 0.618f % 1f) - 0.5f) * 60f * u), my + (((Way.Sin(f) * speed * age) + (0.5f * Gravity * age * age)) * u), r * u * k, 1f, 0f, 1f);
                }
            }

            for (int i = 0; i < n; i++)
            {
                if (Won(i, t, coin: false) is Flying w)
                {
                    float v = (t - At.Out - (DropletPassageTimes.Gap * i)) / At.Fly;
                    mesh.Cell(Cells.Soft, w.X, w.Y, w.Side * 1.9f, w.Side * 1.9f, 0f, DropletPassageMesh.Tint(Colors.DropletGlow, 0.50f * Way.Clamp(v * 6f) * (1f - Way.Span(v, 0.8f, 0.2f))));
                }

                bool last = i == n - 1;
                float since = t - At.First - (DropletPassageTimes.Gap * i), ring = since / (last ? 0.30f : 0.16f);
                if (ring > 0f && ring < 1f)
                {
                    float s = side * Way.Mix(1f, last ? 2.1f : 1.5f, Way.Out3(ring));
                    mesh.Cell(Cells.Ring, x2, y2, s, s, 0f, DropletPassageMesh.Tint(Colors.DropletGlow, Way.Pow(1f - ring, 1.4f) * (last ? 1f : 0.6f)));
                }

                for (int j = 0; last && j < 6; j++)
                {
                    float q = (since - (0.012f * j)) / 0.27f;
                    if (q > 0f && q < 1f)
                    {
                        float f = (j * 1.047f) + 0.5f, d = side * Way.Mix(0.50f, 0.98f, Way.Out3(q)), s = side * 0.42f * Way.Pow(Way.Sin(Way.Pi * q), 0.8f);
                        mesh.Cell(Cells.Glint, x2 + (Way.Cos(f) * d), y2 + (Way.Sin(f) * d), s, s, 60f * q, DropletPassageMesh.Tint(Colors.DropletGlow, 1f));
                    }
                }
            }
        }
    }
}
