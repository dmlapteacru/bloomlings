using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    public static partial class UiRaster
    {
        /// <summary>How light an unplayed picture is: this share of its colour's grey under the paper's.</summary>
        private const float PaleInk = 0.52f;

        /// <summary>
        /// A level's picture small, as its board's cubes seen flat (Summer Bingo's cells): <paramref name="rows"/> its rows from the top by material codes,
        /// <paramref name="colorOf"/> a code's colour (null: no cube there), fitted in <paramref name="width"/> × <paramref name="height"/> about its middle; every cube
        /// with a lit upper and a deeper lower edge where it is big enough to show them. <paramref name="pale"/>: not played yet, a pencil-grey drawing
        /// on <paramref name="paper"/>.
        /// </summary>
        public static byte[] CubePicture(int width, int height, IReadOnlyList<string> rows, Func<char, Rgba?> colorOf, bool pale, Rgba paper)
        {
            Check(width, height);
            var pixels = new byte[width * height * 4];
            int h = rows.Count, w = h == 0 ? 0 : rows[0].Length;
            if (w == 0)
            {
                return pixels;
            }

            var colors = new Color[w * h];
            var there = new bool[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w && x < rows[y].Length; x++)
                {
                    if (colorOf(rows[y][x]) is Rgba c)
                    {
                        there[(y * w) + x] = true;
                        colors[(y * w) + x] = new Color(pale ? c.Grey().Mix(paper, 1f - PaleInk) : c);
                    }
                }
            }

            float cube = Math.Min(width / (float)w, height / (float)h), left = (width - (w * cube)) / 2f, top = (height - (h * cube)) / 2f;
            float edge = Clamp01((cube - 3f) / 6f) * (pale ? 0.5f : 1f), light = 0.10f, deep = 0.13f;
            const int fine = 3;
            Rows(width, height, py =>
            {
                for (int px = 0; px < width; px++)
                {
                    // The mean of nine points: cubes of a few pixels keep their own width.
                    float r = 0f, g = 0f, b = 0f;
                    int seen = 0;
                    for (int s = 0; s < fine * fine; s++)
                    {
                        float x = (px + (((s % fine) + 0.5f) / fine) - left) / cube, y = (py + (((s / fine) + 0.5f) / fine) - top) / cube;
                        int cx = (int)Math.Floor(x), cy = (int)Math.Floor(y);
                        if (cx < 0 || cy < 0 || cx >= w || cy >= h || !there[(cy * w) + cx])
                        {
                            continue;
                        }

                        Color c = colors[(cy * w) + cx];
                        float up = y - cy;
                        if (up < light)
                        {
                            c.Mix(Rgba.White, 0.30f * edge);
                        }
                        else if (up > 1f - deep || x - cx > 0.94f)
                        {
                            c.Mix(Rgba.FromHex("#000000"), 0.16f * edge);
                        }

                        r += c.R;
                        g += c.G;
                        b += c.B;
                        seen++;
                    }

                    if (seen > 0)
                    {
                        Put(pixels, width, px, py, new Color { R = r / seen, G = g / seen, B = b / seen }, seen / (float)(fine * fine));
                    }
                }
            });

            return pixels;
        }
    }
}
