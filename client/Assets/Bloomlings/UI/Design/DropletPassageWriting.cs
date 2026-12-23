using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// What a drop writes on the misted glass ("Stage 2"): its letters laid out on a line and the finger's way through all their strokes, in
    /// ems and shares of the whole time: calm in the turns, a short lift between two strokes. Any words of the letters and digits the sheet has.
    /// </summary>
    public sealed class DropletPassageWriting
    {
        /// <summary>Between two letters, between two digits, and what a space adds (ems).</summary>
        private const float LetterGap = 0.235f, DigitGap = 0.193f, Space = 0.25f;

        private DropletPassageWriting(List<(DropletGlyph Glyph, float X)> letters, float width, int digits)
        {
            Width = width;
            Digits = digits;
            Glyphs = new DropletGlyph[letters.Count];
            Lefts = new float[letters.Count];
            DoneShares = new float[letters.Count];
            var starts = new List<int>();
            var owners = new List<int>();
            var pieces = new List<(int Letter, int From, int To)>();
            int points = 0;
            foreach ((DropletGlyph glyph, _) in letters)
            {
                foreach (DropletStroke stroke in glyph.Strokes)
                {
                    points += stroke.Count;
                }
            }

            (Xs, Ys, Times, WideLeft, WideRight) = (new float[points], new float[points], new float[points], new float[points], new float[points]);
            int n = 0;
            float at = 0f;
            for (int i = 0; i < letters.Count; i++)
            {
                (Glyphs[i], Lefts[i]) = letters[i];
                foreach (DropletStroke stroke in Glyphs[i].Strokes)
                {
                    float[] p = stroke.Points;
                    if (n > 0)
                    {
                        // A lift to where the next stroke begins takes its time too.
                        float dx = Lefts[i] + p[0] - Xs[n - 1], dy = p[1] - Ys[n - 1];
                        at += 0.20f + (0.16f * (float)Math.Sqrt((dx * dx) + (dy * dy)));
                    }

                    starts.Add(n);
                    owners.Add(i);
                    for (int c = 0; c + 1 < stroke.Corners.Length; c++)
                    {
                        pieces.Add((i, n + stroke.Corners[c], n + stroke.Corners[c + 1]));
                    }

                    for (int k = 0; k < p.Length; k += DropletStroke.Stride, n++)
                    {
                        (Xs[n], Ys[n], Times[n], WideLeft[n], WideRight[n]) = (Lefts[i] + p[k], p[k + 1], at + p[k + 2], p[k + 3], p[k + 4]);
                    }

                    at = Times[n - 1];
                }

                DoneShares[i] = at;
            }

            starts.Add(n);
            (Starts, Pieces) = (starts.ToArray(), pieces.ToArray());
            for (int i = 0; i < n; i++)
            {
                Times[i] /= at;
            }

            for (int i = 0; i < DoneShares.Length; i++)
            {
                DoneShares[i] /= at;
            }

            // The lowest place written before the last letter (the g's tail): a drop falls from it and opens the window.
            int low = 0;
            for (int s = 0; s + 1 < Starts.Length; s++)
            {
                for (int i = Starts[s]; i < Starts[s + 1]; i++)
                {
                    if ((owners[s] < letters.Count - 1 || letters.Count == 1) && Ys[i] > Ys[low])
                    {
                        low = i;
                    }
                }
            }

            (TailX, TailY, TailShare) = (Xs[low], Ys[low], Times[low]);
        }

        /// <summary>The letters, and where each begins on the line (ems from its left end); the line's width and how many digits it has.</summary>
        public DropletGlyph[] Glyphs { get; }

        public float[] Lefts { get; }

        public float Width { get; }

        public int Digits { get; }

        /// <summary>When each letter is written (shares of the whole time).</summary>
        public float[] DoneShares { get; }

        /// <summary>Every stroke's points one after another: ems along the line and down from it, the share of the time, the band's widths.</summary>
        internal float[] Xs { get; }

        internal float[] Ys { get; }

        internal float[] Times { get; }

        internal float[] WideLeft { get; }

        internal float[] WideRight { get; }

        /// <summary>Where each stroke begins among them (and the end); the strokes cut at their corners, each with its letter.</summary>
        internal int[] Starts { get; }

        internal (int Letter, int From, int To)[] Pieces { get; }

        /// <summary>The lowest place written before the last letter, and when.</summary>
        public float TailX { get; }

        public float TailY { get; }

        public float TailShare { get; }

        /// <summary>The words laid out, or null when one of their letters has no strokes (another language's): the page writes them in its own letters then.</summary>
        public static DropletPassageWriting? Of(string words)
        {
            var letters = new List<(DropletGlyph, float)>();
            float x = 0f, gap = 0f;
            int digits = 0;
            foreach (char c in words)
            {
                if (c == ' ')
                {
                    x += Space;
                    continue;
                }

                int found = Array.FindIndex(DropletPassageSheet.Glyphs, g => g.Letter == c);
                if (found < 0)
                {
                    return null;
                }

                DropletGlyph glyph = DropletPassageSheet.Glyphs[found];
                bool digit = c >= '0' && c <= '9';
                digits += digit ? 1 : 0;
                gap = digit ? DigitGap : LetterGap;
                letters.Add((glyph, x));
                x += glyph.Advance + gap;
            }

            return letters.Count == 0 ? null : new DropletPassageWriting(letters, x - gap, digits);
        }

        /// <summary>The finger's place at <paramref name="share"/> of the time (ems), and whether it is on the glass: lifted in a little arc between two strokes.</summary>
        public (float X, float Y, bool Down) Pen(float share)
        {
            if (share <= 0f)
            {
                return (Xs[0], Ys[0], true);
            }

            for (int s = 0; s + 1 < Starts.Length; s++)
            {
                int from = Starts[s], to = Starts[s + 1] - 1;
                if (share > Times[to])
                {
                    continue;
                }

                if (share < Times[from])
                {
                    float v = (share - Times[from - 1]) / (Times[from] - Times[from - 1]), e = DropletPassage.Smooth(v);
                    return (DropletPassage.Mix(Xs[from - 1], Xs[from], e), DropletPassage.Mix(Ys[from - 1], Ys[from], e) - (0.17f * DropletPassage.Sin(DropletPassage.Pi * v)), false);
                }

                for (int i = from + 1; i <= to; i++)
                {
                    if (share <= Times[i])
                    {
                        float v = (share - Times[i - 1]) / Math.Max(1e-6f, Times[i] - Times[i - 1]);
                        return (DropletPassage.Mix(Xs[i - 1], Xs[i], v), DropletPassage.Mix(Ys[i - 1], Ys[i], v), true);
                    }
                }
            }

            return (Xs[Xs.Length - 1], Ys[Ys.Length - 1], true);
        }
    }
}
