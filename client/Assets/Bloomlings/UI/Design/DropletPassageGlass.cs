using System;
using System.Collections.Generic;
using Cells = Bloomlings.Client.UI.Design.DropletPassageSheet;
using Colors = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using Way = Bloomlings.Client.UI.Design.DropletPassage;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>The passage's water on the misted glass, each layer into one mesh of the sheet: the beads standing on it, drops running down by the page's edges, the writing and its drips.</summary>
    public sealed partial class DropletPassageScene
    {
        /// <summary>A bead's radius and its cell's side, in the sheet's pixels.</summary>
        private const float BeadRadius = 25f, BeadCell = 84f, RunnerRadius = 18f;

        private static readonly uint Whole = DropletPassageMesh.Clear(1f);

        private readonly struct Bead
        {
            public Bead(float x, float y, float radius, int garden, float turn, float tall, float arrives)
            {
                X = x;
                Y = y;
                Radius = radius;
                Garden = garden;
                Turn = turn;
                Tall = tall;
                Arrives = arrives;
            }

            public float X { get; }

            public float Y { get; }

            public float Radius { get; }

            public int Garden { get; }

            public float Turn { get; }

            public float Tall { get; }

            public float Arrives { get; }
        }

        private Bead[] _beads = Array.Empty<Bead>();

        /// <summary>How many beads stand on the glass.</summary>
        public int BeadCount => _beads.Length;

        /// <summary>The beads: many by the page's edges, few in its middle and none on the words and the window, each with the garden of its place in it.</summary>
        private void Scatter()
        {
            var dice = new DropletPassageDice(77u);
            var beads = new List<Bead>();
            float w = Page.Width, h = Page.Height, u = Page.Unit;
            void Some(int tries, float least, float most, float gap)
            {
                for (int k = 0; k < tries; k++)
                {
                    float x = dice.Next(0f, w), y = dice.Next(0f, h), r = Way.Mix(least, most, Way.Pow(dice.Next(), 1.7f)) * u, e = dice.Next(), f = dice.Next();
                    if (y > Places.LineY - (215f * u) && y < Places.WindowY + Places.WindowDown + (46f * u) && x > 62f * u && x < w - (62f * u))
                    {
                        continue;
                    }

                    float edge = Math.Max(Math.Abs((x / w * 2f) - 1f), Way.Pow(Math.Abs((y / h * 2f) - 1f), 0.8f) * 0.92f);
                    if (e > 0.12f + (0.88f * edge * edge))
                    {
                        continue;
                    }

                    bool taken = false;
                    foreach (Bead b in beads)
                    {
                        float reach = (r + b.Radius) * gap;
                        if (((x - b.X) * (x - b.X)) + ((y - b.Y) * (y - b.Y)) < reach * reach)
                        {
                            taken = true;
                            break;
                        }
                    }

                    if (taken)
                    {
                        continue;
                    }

                    float hx = x / w, hy = y / h;
                    int garden = hy < 0.26f ? (hx < 0.3f && f < 0.5f ? 1 : hx < 0.4f ? 0 : hx > 0.75f ? 2 : 3)
                        : hy < 0.5f ? (hx > 0.15f && hx < 0.85f ? 3 : 4)
                        : hy < 0.74f ? (hx < 0.3f ? 5 : 4)
                        : f < 0.5f ? 6 : 7;
                    beads.Add(new Bead(x, y, r, garden, dice.Next(-14f, 14f), dice.Next(0.92f, 1.12f), Arrives(x, y)));
                }
            }

            Some(150, 13f, 27f, 1.5f);
            Some(620, 5.5f, 12f, 1.6f);
            _beads = beads.ToArray();
        }

        /// <summary>Everything of water on the misted glass at <paramref name="t"/>, the writing over the drips.</summary>
        public void Water(DropletPassageMesh mesh, float t)
        {
            mesh.Begin(Cells.Width, Cells.Height);
            if (t < At.Land || t >= At.Over2)
            {
                return;
            }

            DropletLeafPose? pose = Leaf.Pose(t);
            Beads(mesh, pose, t);
            Runners(mesh, pose, t);
            if (Written)
            {
                Drips(mesh, pose, t);
                Letters(mesh, pose, t);
            }
        }

        /// <summary>A bead of <paramref name="radius"/> pixels: its cell, or the small one for the little ones.</summary>
        private static void Drop(DropletPassageMesh mesh, int garden, float x, float y, float radius, float tall, float turn, float alpha)
        {
            float side = radius * BeadCell / BeadRadius;
            mesh.Cell(side < 46f ? Cells.SmallBeads[garden] : Cells.Beads[garden], x, y, side, side * tall, turn, DropletPassageMesh.Clear(alpha));
        }

        private void Beads(DropletPassageMesh mesh, in DropletLeafPose? pose, float t)
        {
            foreach (Bead b in _beads)
            {
                float alpha = Way.Smooth(Way.Clamp((t - b.Arrives - 0.03f) / 0.13f));
                if (alpha <= 0.01f)
                {
                    continue;
                }

                float kept = Kept(pose, t, b.X, b.Y);
                Drop(mesh, b.Garden, b.X, b.Y, b.Radius * (0.55f + (0.45f * alpha)), b.Tall, b.Turn, alpha * kept);
            }
        }

        /// <summary>The drops that gather and run down by the page's edges: shares of the screen (from where, how far down), when, for how long, their size.</summary>
        private static readonly (float X, float Y, float Far, float At, float For, float Size)[] Runs =
        {
            (0.0426f, 0.20f, 0.13f, 0.10f, 1.5f, 1.0f), (0.963f, 0.075f, 0.27f, 0.22f, 1.35f, 1.12f), (0.17f, 0.775f, 0.13f, 0.42f, 1.2f, 0.92f), (0.80f, 0.80f, 0.19f, 0.62f, 1.15f, 1.05f), (0.60f, 0.055f, 0.14f, 0.52f, 1.2f, 0.9f),
        };

        /// <summary>Down in steps: a drop sticks, gathers, runs on.</summary>
        private static float Run(float v) => (0.30f * Way.Smooth(Way.Clamp(v / 0.34f))) + (0.22f * Way.Smooth(Way.Clamp((v - 0.42f) / 0.16f))) + (0.48f * Way.Smooth(Way.Clamp((v - 0.66f) / 0.34f)));

        private void Runners(DropletPassageMesh mesh, in DropletLeafPose? pose, float t)
        {
            const int steps = 7;
            float u = Page.Unit;
            foreach ((float sx, float sy, float far, float late, float time, float size) in Runs)
            {
                float from = At.Zone + late;
                if (t < from - 0.22f)
                {
                    continue;
                }

                float x = sx * Page.Width, y = sy * Page.Height, long_ = far * Page.Height, kept = Kept(pose, t, x, y + (long_ * 0.5f)), v = Way.Span(t, from - 0.10f, time), down = Run(v), head = y + (long_ * down);
                if (kept < 0.01f)
                {
                    continue;
                }

                if (head - y > 6f * u)
                {
                    // The lane's picture up from the drop, drawn out once the drop has run farther than it is long.
                    float wide = 25f * u * size, share = Math.Min(1f, (Cells.Lane.Height - 8f) * u * size / (head - y));
                    int first = mesh.Points;
                    for (int i = 0; i < steps; i++)
                    {
                        float f = i / (steps - 1f), ly = Way.Mix(y, head, f), lx = x + (6f * u * size * Way.Sin((ly - y) / (62f * u))), place = Cells.Lane.Bottom - 4f - ((head - ly) / u / size * share);
                        uint tint = DropletPassageMesh.Clear(kept * Way.Clamp(f * 2.2f));
                        mesh.Point(lx - wide, ly, Cells.Lane.Left + 10f, place, tint);
                        mesh.Point(lx + wide, ly, Cells.Lane.Right - 10f, place, tint);
                    }

                    Net(mesh, first, steps, 2);
                }

                float quick = Math.Min(1f, Math.Abs(down - Run(v - 0.02f)) * 14f), side = 88f * u * size * Way.Back(Way.Span(t, from - 0.22f, 0.14f), 1.6f);
                mesh.Cell(Cells.Runner, x + (6f * u * size * Way.Sin((head - y) / (62f * u))), head, side * (1f - (0.06f * quick)), side * (1f + (0.14f * quick)), 0f, DropletPassageMesh.Clear(kept));
            }
        }

        /// <summary>Where water runs off the letters: the letter (from the end when below nought), its place in it (ems), how long after it is written, how far (units), for how long.</summary>
        private static readonly (int Letter, float X, float Y, float Late, float Far, float For)[] DripsOf =
        {
            (0, 0.24f, 0.10f, 0.10f, 92f, 1.0f), (1, 0.27f, 0.06f, 0.16f, 40f, 0.8f), (-1, 0f, 0.09f, 0.06f, 58f, 0.9f),
        };

        private void Drips(DropletPassageMesh mesh, in DropletLeafPose? pose, float t)
        {
            float u = Page.Unit, k = 0.62f * Places.Em / Cells.Em;
            foreach ((int index, float dx, float dy, float late, float far, float time) in DripsOf)
            {
                int letter = index < 0 ? Writing.Glyphs.Length + index : index;
                if (letter >= Writing.Glyphs.Length)
                {
                    continue;
                }

                float v = Way.Span(t, DoneAt(letter) + late, time);
                if (v <= 0f)
                {
                    continue;
                }

                // A digit's drip hangs from the middle of its foot.
                float foot = index >= 0 ? dx : Writing.Glyphs[letter].Letter switch { '4' => 0.50f, '7' => 0.23f, '9' => 0.33f, '1' => 0.27f, _ => 0.28f };
                float x = LetterX(Writing.Lefts[letter] + foot), y = LetterY(dy), head = y + (far * u * ((0.5f * Way.Out2(v)) + (0.5f * Way.Smooth(Way.Clamp((v * 1.6f) - 0.5f))))), kept = Kept(pose, t, x, head, letters: true);
                if (kept < 0.01f)
                {
                    continue;
                }

                uint tint = DropletPassageMesh.Clear(kept);
                float from = Cells.Drip.Top + 150f - Math.Min(140f, (head - y) / k), to = Cells.Drip.Top + 150f, half = 22f * k, top = y - (14f * u);
                int p = mesh.Point(x - half, top, Cells.Drip.Left, from, tint);
                mesh.Point(x + half, top, Cells.Drip.Right, from, tint);
                mesh.Point(x - half, head, Cells.Drip.Left, to, tint);
                mesh.Point(x + half, head, Cells.Drip.Right, to, tint);
                mesh.Quad(p, p + 1, p + 2, p + 3);
                float side = 62f * u * (float)Math.Sqrt(Way.Clamp(v * 5f));
                mesh.Cell(Cells.Runner, x, head, side, side, 0f, tint);
            }
        }

        // ---- The writing ---------------------------------------------------------------------------------------------------

        private float Share(float t) => (t - At.Write) / (At.Written - At.Write);

        private float DoneAt(int letter) => At.Write + ((At.Written - At.Write) * Writing.DoneShares[letter]);

        /// <summary>The bits a round end of a band is drawn with; and the scratch lines one band at a time is laid along.</summary>
        private const int CapSteps = 6;

        private readonly float[] _bandX = new float[160], _bandY = new float[160], _bandLeft = new float[160], _bandRight = new float[160];

        /// <summary>
        /// The letters show through bands laid along their strokes as far as the drop has come, a plain light edge under them where their own is
        /// still to be written; a finished letter is its whole cell, in a few pieces while the leaf goes over it.
        /// </summary>
        private void Letters(DropletPassageMesh mesh, in DropletLeafPose? pose, float t)
        {
            float k = Places.Em / Cells.Em;
            for (int i = 0; i < Writing.Glyphs.Length; i++)
            {
                DropletGlyph glyph = Writing.Glyphs[i];
                if (t >= DoneAt(i) + 0.07f)
                {
                    int across = t < At.Bow1 ? 1 : 4, down = t < At.Bow1 ? 1 : 5, first = mesh.Points;
                    float left = LetterX(Writing.Lefts[i] + glyph.AtX), top = LetterY(glyph.AtY);
                    if (t >= At.Over1)
                    {
                        continue;
                    }

                    for (int row = 0; row <= down; row++)
                    {
                        for (int column = 0; column <= across; column++)
                        {
                            float cu = glyph.Cell.Width * column / across, cv = glyph.Cell.Height * row / down, x = left + (cu * k), y = top + (cv * k);
                            mesh.Point(x, y, glyph.Cell.Left + cu, glyph.Cell.Top + cv, DropletPassageMesh.Clear(Kept(pose, t, x, y, letters: true)));
                        }
                    }

                    Net(mesh, first, down + 1, across + 1);
                    continue;
                }

                for (int layer = 0; layer < 2; layer++)
                {
                    foreach ((int letter, int from, int to) in Writing.Pieces)
                    {
                        if (letter == i)
                        {
                            Band(mesh, i, from, to, Share(t), t, edge: layer == 0, k);
                        }
                    }
                }
            }
        }

        private void Band(DropletPassageMesh mesh, int letter, int from, int to, float share, float t, bool edge, float k)
        {
            float[] times = Writing.Times;
            if (share <= times[from])
            {
                return;
            }

            int n = 0;
            float em = Places.Em, plain = ((Cells.PenWidth / 2f) + (Cells.RimWidth * 0.9f)) * k;
            for (int i = from; i <= to && times[i] < share; i++, n++)
            {
                (_bandX[n], _bandY[n]) = (LetterX(Writing.Xs[i]), LetterY(Writing.Ys[i]));
                (_bandLeft[n], _bandRight[n]) = edge ? (plain, plain) : (Writing.WideLeft[i] * em, Writing.WideRight[i] * em);
            }

            if (share < times[to])
            {
                int a = from + n - 1;
                float v = (share - times[a]) / Math.Max(1e-6f, times[a + 1] - times[a]);
                (_bandX[n], _bandY[n]) = (LetterX(Way.Mix(Writing.Xs[a], Writing.Xs[a + 1], v)), LetterY(Way.Mix(Writing.Ys[a], Writing.Ys[a + 1], v)));
                (_bandLeft[n], _bandRight[n]) = (_bandLeft[n - 1], _bandRight[n - 1]);
                n++;
            }

            if (n < 2)
            {
                return;
            }

            float past = t - (At.Write + ((At.Written - At.Write) * times[to]));
            int first = mesh.Points;
            for (int i = 0; i < n; i++)
            {
                (float dx, float dy) = Along(i, n);
                float x = _bandX[i], y = _bandY[i];
                Inked(mesh, letter, x - (dy * _bandLeft[i]), y + (dx * _bandLeft[i]), edge, k);
                Inked(mesh, letter, x + (dy * _bandRight[i]), y - (dx * _bandRight[i]), edge, k);
            }

            Net(mesh, first, n, 2);
            (float bx, float by) = Along(0, n);
            Cap(mesh, letter, _bandX[0], _bandY[0], -bx, -by, Math.Min(_bandLeft[0], _bandRight[0]), edge, k);
            if (past > 0f)
            {
                (float ex, float ey) = Along(n - 1, n);
                Cap(mesh, letter, _bandX[n - 1], _bandY[n - 1], ex, ey, Math.Min(_bandLeft[n - 1], _bandRight[n - 1]) * Way.Clamp(past / 0.03f), edge, k);
            }
        }

        /// <summary>The way the band goes at its point <paramref name="i"/>.</summary>
        private (float X, float Y) Along(int i, int n)
        {
            int a = Math.Max(0, i - 1), b = Math.Min(n - 1, i + 1);
            float dx = _bandX[b] - _bandX[a], dy = _bandY[b] - _bandY[a], l = Math.Max(1e-5f, (float)Math.Sqrt((dx * dx) + (dy * dy)));
            return (dx / l, dy / l);
        }

        /// <summary>A band's round end about (x, y), looking the way (dx, dy).</summary>
        private void Cap(DropletPassageMesh mesh, int letter, float x, float y, float dx, float dy, float r, bool edge, float k)
        {
            if (r < 0.2f)
            {
                return;
            }

            int middle = Inked(mesh, letter, x, y, edge, k);
            for (int i = 0; i <= CapSteps; i++)
            {
                float a = ((i / (float)CapSteps) - 0.5f) * Way.Pi, c = Way.Cos(a) * r, s = Way.Sin(a) * r;
                Inked(mesh, letter, x + (dx * c) - (dy * s), y + (dy * c) + (dx * s), edge, k);
            }

            for (int i = 1; i <= CapSteps; i++)
            {
                mesh.Triangle(middle, middle + i, middle + i + 1);
            }
        }

        /// <summary>A point of the letter's own picture where it lies on the page, or of its plain light edge.</summary>
        private int Inked(DropletPassageMesh mesh, int letter, float x, float y, bool edge, float k)
        {
            if (edge)
            {
                return Lit(mesh, x, y, (x - LetterX(Writing.Lefts[letter])) / Places.Em, (y - LetterY(0f)) / Places.Em, Whole);
            }

            DropletGlyph glyph = Writing.Glyphs[letter];
            return mesh.Point(x, y, glyph.Cell.Left + ((x - LetterX(Writing.Lefts[letter] + glyph.AtX)) / k), glyph.Cell.Top + ((y - LetterY(glyph.AtY)) / k), Whole);
        }

        // ---- The drop that writes ------------------------------------------------------------------------------------------

        /// <summary>How long the drop swells on its branch before it lets go.</summary>
        internal const float PenSwellFor = 0.12f;

        /// <summary>A drop on the surface: where its box's anchor stands (shares of it), its height, how it is stretched, its turn (degrees) and its alpha.</summary>
        public readonly struct Blob
        {
            public Blob(float x, float y, float height, float wide, float tall, float turn, float alpha, float anchor)
            {
                X = x;
                Y = y;
                Height = height;
                Wide = wide;
                Tall = tall;
                Turn = turn;
                Alpha = alpha;
                Anchor = anchor;
            }

            public float X { get; }

            public float Y { get; }

            public float Height { get; }

            public float Wide { get; }

            public float Tall { get; }

            public float Turn { get; }

            public float Alpha { get; }

            public float Anchor { get; }
        }

        /// <summary>The drop that writes: swelling on its branch, falling onto the glass, writing (its belly on the line, its tip trailing), spent; null when there is none. On its branch it still sways by <paramref name="sway"/> degrees.</summary>
        public Blob? Pen(float t, float sway = 0f)
        {
            const float grown = 1.55f, spent = 1.22f;
            if (!Written || t <= At.Go - PenSwellFor || t >= At.Written + 0.16f)
            {
                return null;
            }

            float u = Page.Unit, h = Page.Drop, lane = Page.Lanes[PenLane];
            if (t < At.Go)
            {
                float s = Way.Smooth(Way.Span(t, At.Go - PenSwellFor, PenSwellFor));
                return new Blob(lane, Page.Hang, h * Way.Mix(1f, grown, s), 1f - (0.05f * s), 1f + (0.05f * s), sway * (1f - s), 1f, 0f);
            }

            (float x, float y) = PenAt(t);
            float v = Way.Span(t, At.Go, At.Write - At.Go), stretch = v < 1f ? 0.10f * Way.Sin(Way.Pi * v) : 0f;
            if (v < 1f)
            {
                x = Way.Mix(lane, x, Way.Smooth(v));
                y = Way.Mix(Page.Hang + (h * grown * 0.80f), y, (In2(v) * 0.6f) + (v * 0.4f));
            }

            float speed = 0f;
            const float step = 0.018f;
            for (int i = 0; i < 5; i++)
            {
                speed += (PenAt(Math.Min(At.Written, t - (step * i))).X - PenAt(t - (step * (i + 1))).X) * (1f - (i / 5f));
            }

            float lean = -24f * (float)Math.Tanh(speed / (step * 3f) / u / 1500f) * Way.Span(t, At.Write - 0.02f, 0.06f), end = In2(Way.Span(t, At.Written, 0.15f));
            float size = h * Way.Mix(grown, spent, Way.Smooth(Way.Span(t, At.Write, At.Written - At.Write))) * (1f - (0.75f * end));
            return new Blob(x, y + (26f * u * end), size, 1f - (stretch * 0.6f), 1f + stretch, lean, 1f - Way.Span(t, At.Written + 0.02f, 0.11f), 0.70f);
        }

        private static float In2(float v) => v * v;

        private (float X, float Y) PenAt(float t)
        {
            (float x, float y, _) = Writing.Pen(Way.Clamp(Share(t)));
            return (LetterX(x), LetterY(y));
        }

        /// <summary>The writing drop's shade on the glass.</summary>
        public void PenShade(DropletPassageMesh mesh, float t)
        {
            mesh.Begin(Cells.Width, Cells.Height);
            float near = Way.Span(t, At.Go + ((At.Write - At.Go) * 0.6f), (At.Write - At.Go) * 0.4f), u = Page.Unit;
            if (near > 0f && Pen(t) is Blob pen)
            {
                mesh.Cell(Cells.Soft, pen.X + (8f * u), pen.Y + (12f * u), pen.Height * 1.15f, pen.Height * 0.72f, 0f, DropletPassageMesh.Tint(Colors.DropletShade, 0.55f * pen.Alpha * near));
            }
        }

        /// <summary>The drop that falls from the lowest letter and opens the window; null when there is none.</summary>
        public Blob? Falling(float t)
        {
            if (t <= At.Drop || t >= At.Burst)
            {
                return null;
            }

            float v = Way.Out2(Way.Span(t, At.Drop - 0.01f, 0.045f)), e = Way.Span(t, At.Drop, At.Burst - At.Drop), bulge = Way.Sin(Way.Pi * e);
            float x = LetterX(Writing.TailX), y = LetterY(Writing.TailY) + (Cells.PenWidth * 0.5f * Places.Em / Cells.Em);
            return new Blob(Way.Mix(x, Places.WindowX, Way.Smooth(e)), Way.Mix(y + (8f * Page.Unit * v), Places.WindowY, (0.25f * e) + (0.75f * e * e)), Page.Drop * Way.Mix(0.55f, 0.98f, v) * Way.Mix(1f, 1.15f, e), 1f - (0.12f * bulge), 1f + (0.18f * bulge), 0f, 1f, 0.55f);
        }
    }
}
