using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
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
        /// The passage between two of Sprig's gardens on film (<c>--garden-passage &lt;out dir&gt; [garden [rewards]]</c>; the owner's word of
        /// 2026-12-23): garden 1 (or the one named, 1 to 5) dug out on a 1080 px phone, then the page from the last gem's landing on
        /// "Find:" until everything rests, 60 frames a second at half size (<c>NNNN.png</c>, frame n at n / 60 s of the passage); with
        /// <paramref name="rewards"/> every garden gives that many made-up rewards, long counts and a chest among them. It
        /// prints how long the page took to draw, frame by frame, with its slowest moments.
        /// </summary>
        public static void GardenPassageFilm(ContentSet content, string folder, int garden, int rewards = 0)
        {
            if (garden < 1 || garden >= GardenStages.All.Count)
            {
                throw new ArgumentException("--garden-passage films the way out of garden 1 to " + (GardenStages.All.Count - 1) + ", not " + garden, nameof(garden));
            }

            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "garden-passage-" + garden);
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
            if (rewards > 0)
            {
                SlingshotStage[] some = new[] { (SlingshotRewardKind.Coins, 1000, (string?)null), (SlingshotRewardKind.Booster, 10, "shuffle"), (SlingshotRewardKind.Chest, 1, null), (SlingshotRewardKind.CoinRush, 120, null), (SlingshotRewardKind.Booster, 1, "return") }
                    .Take(rewards).Select(r => new SlingshotStage(Array.Empty<string>(), Array.Empty<string>(), r.Item1, r.Item2, r.Item3)).ToArray();
                s.Rewards = GardenStages.All.Select(_ => (IReadOnlyList<SlingshotStage>)some).ToArray();
            }

            void DigOut()
            {
                s.Game.AddShovels(s.Game.Shapes.Sum(shape => shape.Cells.Count));
                foreach (GardenShape shape in s.Game.Shapes.ToArray())
                {
                    foreach ((int x, int y) in shape.Cells)
                    {
                        s.Game.Dig(x, y);
                    }
                }
            }

            while (s.Game.Stage < garden - 1)
            {
                DigOut();
                s.Next(app.Now);
            }

            Run(app, p, 1.5f);
            DigOut();
            Run(app, p, 0.1f);
            for (float left = s.PassageAt - app.Now; left > 0.0005f; left = s.PassageAt - app.Now)
            {
                // Up to the last gem's landing in the page's own small steps (it takes no longer one than a tenth of a second).
                float step = Math.Min(1f / 60f, left);
                p.Now += step;
                p.BeginFrame();
                app.Draw(p, step);
            }

            int frames = (int)Math.Round((SprigGardenPassage.Seconds + SprigGardenPassage.Late(rewards) + 0.4f) * 60f);
            var took = new (double Ms, float At)[frames];
            for (int i = 0; i < frames; i++)
            {
                float step = s.PassageAt + (i / 60f) - app.Now;
                p.Now += step;
                p.BeginFrame();
                var clock = Stopwatch.StartNew();
                app.Draw(p, step);
                using SKImage page = p.Snapshot();
                took[i] = (clock.Elapsed.TotalMilliseconds, i / 60f);
                using SKBitmap full = SKBitmap.FromImage(page);
                using SKBitmap half = full.Resize(new SKImageInfo((int)(p.Width / 2f), (int)(p.Height / 2f)), new SKSamplingOptions(SKCubicResampler.Mitchell));
                using SKData png = half.Encode(SKEncodedImageFormat.Png, 80);
                File.WriteAllBytes(Path.Combine(folder, i.ToString("0000", CultureInfo.InvariantCulture) + ".png"), png.ToArray());
            }

            string N(double v) => v.ToString("0.0", CultureInfo.InvariantCulture);
            Console.WriteLine("the passage out of garden " + garden + ": " + took.Length + " frames; drawing a frame took " + N(took.Average(t => t.Ms)) + " ms on average, the slowest at "
                + string.Join(", ", took.OrderByDescending(t => t.Ms).Take(5).Select(t => t.At.ToString("0.00", CultureInfo.InvariantCulture) + " s " + N(t.Ms) + " ms")));
            float late = SprigGardenPassage.Late(rewards);
            foreach ((string part, float from, float to) in new[]
            {
                ("the page at rest", 0f, SprigGardenPassage.HoldEnds), ("the reward and the earth creeping in", SprigGardenPassage.EarthAt, SprigGardenPassage.SurgeAt + late), ("the earth shutting", SprigGardenPassage.SurgeAt + late, SprigGardenPassage.ShutAt + late),
                ("the sign", SprigGardenPassage.ShutAt + late, SprigGardenPassage.BiteAt + late), ("the first bite", SprigGardenPassage.BiteAt + late, SprigGardenPassage.Bite2At + late), ("the second bite", SprigGardenPassage.Bite2At + late, SprigGardenPassage.OpenAt + late),
                ("the page again", SprigGardenPassage.OpenAt + late, 9f),
            })
            {
                double[] ms = took.Where(t => t.At >= from && t.At < to).Select(t => t.Ms).OrderBy(v => v).ToArray();
                Console.WriteLine("  " + part + ": the middle frame " + N(ms[ms.Length / 2]) + " ms, the slowest " + N(ms[ms.Length - 1]) + " ms");
            }
        }
    }
}
