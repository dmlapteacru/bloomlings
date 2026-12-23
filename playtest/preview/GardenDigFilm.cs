using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    public static partial class Fixtures
    {
        /// <summary>
        /// Sprig's Garden's digging on film (<c>--garden-dig &lt;out dir&gt; gem|plain|crowd</c>; the owner's word of 2026-12-22): the
        /// mockup's garden on a 1080 px phone, a bed with a gem dug, a plain one, or five quick taps one after another (a part a run, so
        /// the three may run at once), the beds cropped at the phone's own pixels at 60 frames a second (<c>&lt;part&gt;/NNNN.png</c>),
        /// and <c>&lt;part&gt;.png</c>, the first dig every 1/30 s, close up.
        /// </summary>
        public static void GardenDig(ContentSet content, string folder, string part)
        {
            if (part != "gem" && part != "plain" && part != "crowd")
            {
                throw new ArgumentException("--garden-dig films gem, plain or crowd, not " + part, nameof(part));
            }

            const float step = 1f / 60f;
            string film = Path.Combine(folder, part);
            Directory.CreateDirectory(film);
            foreach (string old in Directory.GetFiles(film, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "garden-dig-" + part);
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            RunTo(app, p, 1.5f);
            app.OpenGarden();
            Run(app, p, 0.3f);
            SprigGardenSession s = app.Garden;
            while (s.Game.Stage < 3)
            {
                s.Game.AddShovels(40);
                foreach (GardenShape shape in s.Game.Shapes)
                {
                    foreach ((int x, int y) in shape.Cells)
                    {
                        s.Game.Dig(x, y);
                    }
                }

                s.Next(app.Now);
            }

            s.Game.AddShovels(60);
            Run(app, p, 1.5f);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            SprigGardenRegions r = SprigGardenLook.Page(safe, p.U(1f), s.Game.Width, s.Game.Height, s.Game.FitColumns, s.Game.FitRows);
            var area = new SKRectI((int)r.Board.Left - 20, (int)r.Board.Top - 40, (int)r.Board.Right + 20, (int)r.Board.Bottom + 20);
            area = new SKRectI(area.Left, area.Top, area.Left + (area.Width / 2 * 2), area.Top + (area.Height / 2 * 2));
            int n = 0;
            SKImage Shot()
            {
                using SKImage page = p.Snapshot();
                return page.Subset(area);
            }

            void Film(float seconds)
            {
                for (int i = 0; i < (int)Math.Round(seconds / step); i++)
                {
                    p.Now += step;
                    p.BeginFrame();
                    app.Draw(p, step);
                    using SKImage beds = Shot();
                    using SKData png = beds.Encode(SKEncodedImageFormat.Png, 80);
                    File.WriteAllBytes(Path.Combine(film, (n++).ToString("0000") + ".png"), png.ToArray());
                }
            }

            // A bed with a gem away from the edges, a plain one, then five in a row over both.
            SprigGardenGame game = s.Game;
            var gems = game.Shapes.SelectMany(q => q.Cells).Where(c => c.X > 0 && c.Y > 0 && c.X < game.Width - 1 && c.Y < game.Height - 1).ToList();
            var plain = new List<(int X, int Y)>();
            for (int y = 1; y < game.Height - 1; y++)
            {
                for (int x = 1; x < game.Width - 1; x++)
                {
                    if (game.ShapeAt(x, y) < 0)
                    {
                        plain.Add((x, y));
                    }
                }
            }

            (int X, int Y)[] taps = part == "gem" ? new[] { gems[0] } : part == "plain" ? new[] { plain[0] } : new[] { gems[1], gems[2], plain[1], gems[3], gems[4] };
            (int X, int Y) first = taps[0];
            Film(0.1f);
            int from = n;
            foreach ((int x, int y) in taps)
            {
                Tap(p, SprigGardenLook.Cell(r, x, y));
                Film(taps.Length > 1 ? 0.2f : 1.1f);
            }

            if (taps.Length > 1)
            {
                Film(1f);
            }

            // One dig close up, every other frame.
            float side = r.Cell * 2.9f;
            Box bed = SprigGardenLook.Cell(r, first.X, first.Y);
            var crop = SKRect.Create(bed.CenterX - (side / 2f) - area.Left, bed.CenterY - (side * 0.58f) - area.Top, side, side);
            const int columns = 8, rows = 4, size = 420;
            using var sheet = new SKBitmap(columns * (size + 6), rows * (size + 6));
            using (var canvas = new SKCanvas(sheet))
            {
                canvas.Clear(SKColors.White);
                using var paint = new SKPaint { Color = SKColors.White, IsAntialias = true };
                using var font = new SKFont(SKTypeface.Default, 26f);
                for (int i = 0; i < columns * rows; i++)
                {
                    int f = Math.Min(n - 1, from + (i * 2));
                    using SKImage frame = SKImage.FromEncodedData(Path.Combine(film, f.ToString("0000") + ".png"));
                    var at = SKRect.Create(3 + (i % columns * (size + 6)), 3 + (i / columns * (size + 6)), size, size);
                    canvas.DrawImage(frame, crop, at, new SKSamplingOptions(SKCubicResampler.Mitchell));
                    canvas.DrawText(((f - from + 1) * step).ToString("0.000", System.Globalization.CultureInfo.InvariantCulture), at.Left + 8, at.Top + 28, font, paint);
                }
            }

            using SKImage whole = SKImage.FromBitmap(sheet);
            using SKData bytes = whole.Encode(SKEncodedImageFormat.Png, 90);
            File.WriteAllBytes(Path.Combine(folder, part + ".png"), bytes.ToArray());
        }
    }
}
