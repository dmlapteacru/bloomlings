using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Two doors closing over a mini-game's page between its stages, from its sides (the owner's demos of 2026-12-18: Ladybug
    /// Match's theatre curtains, Lucky Mushrooms' rock walls): each a picture as tall as the page and a little over half as wide,
    /// sliding in from past its own side; and the CSS-style easing curves the demos time them with. Engine-free.
    /// </summary>
    public static class MiniGameDoors
    {
        /// <summary>A door's width as a share of the page's (the demos' 50.1852 %: the two overlap a little at the middle).</summary>
        public const float DoorShare = 0.501852f;

        /// <summary>The two doors' boxes over <paramref name="screen"/> when <paramref name="closed"/> (0 open, 1 closed; each slides out past its own side, the demos' 101 %).</summary>
        public static (Box Left, Box Right) Boxes(Box screen, float closed)
        {
            float w = screen.Width * DoorShare, shift = (1f - closed) * w * 1.01f;
            return (new Box(screen.Left - shift, screen.Top, screen.Left + w - shift, screen.Bottom),
                new Box(screen.Right - w + shift, screen.Top, screen.Right + shift, screen.Bottom));
        }

        /// <summary>A CSS cubic-bezier(<paramref name="x1"/>, <paramref name="y1"/>, <paramref name="x2"/>, <paramref name="y2"/>) easing at <paramref name="x"/> (0–1).</summary>
        public static float Bezier(float x, float x1, float y1, float x2, float y2)
        {
            if (x <= 0f)
            {
                return 0f;
            }

            if (x >= 1f)
            {
                return 1f;
            }

            // Solve the curve's x(s) = x for its parameter by bisection, then read its y(s).
            float lo = 0f, hi = 1f, s = x;
            for (int i = 0; i < 24; i++)
            {
                s = (lo + hi) / 2f;
                if (Cubic(s, x1, x2) < x)
                {
                    lo = s;
                }
                else
                {
                    hi = s;
                }
            }

            return Cubic(s, y1, y2);
        }

        /// <summary>CSS's ease-in-out, cubic-bezier(.42, 0, .58, 1).</summary>
        public static float EaseInOut(float x) => Bezier(x, 0.42f, 0f, 0.58f, 1f);

        private static float Cubic(float s, float a, float b)
        {
            float r = 1f - s;
            return (3f * r * r * s * a) + (3f * r * s * s * b) + (s * s * s);
        }
    }
}
