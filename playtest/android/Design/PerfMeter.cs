using System;
using Android.Graphics;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Droid
{
    /// <summary>
    /// The playtest's performance meter (Settings' "FPS" button, <see cref="Design.DesignApp.PerfMeter"/>), drawn by
    /// <see cref="DesignView"/> over the frame at the top left, under the status bar: per second, the frames drawn, the
    /// screens' mean and slowest drawing time on the UI thread, the frames that waited for pictures, the pictures queued, and
    /// the picture caches against their budgets. It measures the phone itself, where the desktop harness cannot (the render
    /// thread, the GPU, the cores the workers get). Plain text on a parchment plate: no pictures of its own.
    /// </summary>
    internal sealed class PerfMeter
    {
        private readonly Paint _plate = new Paint(PaintFlags.AntiAlias);
        private readonly Paint _text = new Paint(PaintFlags.AntiAlias);
        private long _windowStart;
        private int _frames, _waited, _drawn;
        private double _drawSum, _drawMax;
        private string[] _lines = { "FPS …" };

        /// <summary>Counts a frame (its screens' drawing time, 0 for a kept frame redrawn) and draws the meter.</summary>
        public void Draw(Canvas canvas, long now, double drawMs, bool waited, int insetTop, int width)
        {
            if (_windowStart == 0)
            {
                _windowStart = now;
            }

            _frames++;
            if (waited)
            {
                _waited++;
            }

            if (drawMs > 0)
            {
                _drawn++;
            }

            _drawSum += drawMs;
            _drawMax = Math.Max(_drawMax, drawMs);
            long span = now - _windowStart;
            if (span >= 1000)
            {
                (long sprites, long spriteBudget, long made, long madeBudget, long heroes) = AndroidPainter.CacheMiB;
                _lines = new[]
                {
                    $"FPS {_frames * 1000.0 / span:0}  waiting {_waited}",
                    $"draw {_drawSum / Math.Max(1, _drawn):0.0} ms  max {_drawMax:0}",
                    $"queue {AndroidPainter.WorkPending}  sprites {sprites}/{spriteBudget}",
                    $"made {made}/{madeBudget}  heroes {heroes} MiB",
                };
                _windowStart = now;
                _frames = _waited = _drawn = 0;
                _drawSum = _drawMax = 0;
            }

            float size = Math.Max(22f, width * 0.026f);
            _text.TextSize = size;
            _text.Color = ToColor(DesignTokens.Colors.InkBrown);
            float lineHeight = size * 1.25f, pad = size * 0.5f;
            float plateWidth = 0f;
            foreach (string line in _lines)
            {
                plateWidth = Math.Max(plateWidth, _text.MeasureText(line));
            }

            float left = width * 0.02f, top = insetTop + (size * 0.3f);
            _plate.Color = ToColor(DesignTokens.Colors.ParchmentTop.WithAlpha(0.88f));
            canvas.DrawRoundRect(left, top, left + plateWidth + (pad * 2f), top + (lineHeight * _lines.Length) + pad, size * 0.4f, size * 0.4f, _plate);
            float y = top + (pad * 0.5f) + size;
            foreach (string line in _lines)
            {
                canvas.DrawText(line, left + pad, y, _text);
                y += lineHeight;
            }
        }

        private static Color ToColor(Rgba c) => Color.Argb(c.A, c.R, c.G, c.B);
    }
}
