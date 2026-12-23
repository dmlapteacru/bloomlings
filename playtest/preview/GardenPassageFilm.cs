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
        /// <paramref name="rewards"/> every garden gives that many made-up rewards, long counts and a chest among them, and with
        /// <c>--shape 16x9</c>, <c>21x9</c> or <c>4x3</c> beside it the screen is another phone's or a tablet's. It
        /// prints how long the page took to draw, frame by frame, with its slowest moments, how many screens of pictures it laid over each
        /// other, and how much of the page the slide covers and the trench opens at every frame.
        /// </summary>
        public static void GardenPassageFilm(ContentSet content, string folder, int garden, int rewards = 0, string? shape = null)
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
            (int width, int height, Insets insets) = shape switch { "16x9" => (1080, 1920, new Insets(63, 0)), "21x9" => (1080, 2520, new Insets(120, 70)), "4x3" => (1536, 2048, new Insets(48, 32)), _ => (1080, 2340, new Insets(110, 63)) };
            using var p = new SkiaPainter(width, height, insets);
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            RunTo(app, p, 1.5f);
            app.OpenGarden();
            Run(app, p, 0.3f);
            SprigGardenSession s = app.Garden;
            if (rewards > 0)
            {
                // Each garden its own list, so that the bar, the flight and the sign can be told to agree; a chest only as a fifth reward.
                (SlingshotRewardKind, int, string?)[] some = { (SlingshotRewardKind.Coins, 1000, null), (SlingshotRewardKind.Booster, 10, "shuffle"), (SlingshotRewardKind.CoinRush, 120, null), (SlingshotRewardKind.Booster, 2, "bloom_burst"), (SlingshotRewardKind.Booster, 1, "return") };
                s.Checkpoints = new SlingshotPhysicsCheckpoints(GardenStages.All.Select((_, garden) =>
                {
                    SlingshotStage[] own = Enumerable.Range(0, Math.Min(rewards, 5)).Select(i => i == 4 ? (SlingshotRewardKind.Chest, 1, null) : some[(i + (garden * 2)) % some.Length]).Select(r => SlingshotStage.Of(r.Item1, r.Item2, r.Item3)).ToArray();
                    return own[0].And(own.Skip(1).ToArray());
                }).ToArray());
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

            int won = s.RewardsOf(garden - 1).Count, next = s.RewardsOf(garden).Count;
            float late = SprigGardenPassage.Late(won), all = late + SprigGardenPassage.Rest(next);
            int frames = (int)Math.Round((SprigGardenPassage.Seconds + all + 0.4f) * 60f);
            var took = new (double Ms, float At, double Screens, int Pictures)[frames];
            for (int i = 0; i < frames; i++)
            {
                float step = s.PassageAt + (i / 60f) - app.Now;
                p.Now += step;
                p.BeginFrame();
                p.Painted = default;
                var clock = Stopwatch.StartNew();
                app.Draw(p, step);
                using SKImage page = p.Snapshot();
                took[i] = (clock.Elapsed.TotalMilliseconds, i / 60f, p.Painted.Pixels / (p.Width * p.Height), p.Painted.Pictures);
                using SKBitmap full = SKBitmap.FromImage(page);
                using SKBitmap half = full.Resize(new SKImageInfo((int)(p.Width / 2f), (int)(p.Height / 2f)), new SKSamplingOptions(SKCubicResampler.Mitchell));
                using SKData png = half.Encode(SKEncodedImageFormat.Png, 80);
                File.WriteAllBytes(Path.Combine(folder, i.ToString("0000", CultureInfo.InvariantCulture) + ".png"), png.ToArray());
            }

            string N(double v) => v.ToString("0.0", CultureInfo.InvariantCulture);
            Console.WriteLine("won " + won + ", next " + next + ": the slide from " + N2(SprigGardenPassage.SlideAt + late) + " s, the first bite at " + N2(SprigGardenPassage.BiteAt + all) + " s, taps from " + N2(SprigGardenPassage.TapsAt + all) + " s");
            Console.WriteLine("the passage out of garden " + garden + ": " + took.Length + " frames; drawing a frame took " + N(took.Average(t => t.Ms)) + " ms on average, the slowest at "
                + string.Join(", ", took.OrderByDescending(t => t.Ms).Take(5).Select(t => t.At.ToString("0.00", CultureInfo.InvariantCulture) + " s " + N(t.Ms) + " ms")));
            foreach ((string part, float from, float to) in new[]
            {
                ("the page at rest", 0f, SprigGardenPassage.HoldEnds), ("the reward", SprigGardenPassage.HoldEnds, SprigGardenPassage.SlideAt + late), ("the slide", SprigGardenPassage.SlideAt + late, SprigGardenPassage.ShutAt + late),
                ("the sign", SprigGardenPassage.ShutAt + late, SprigGardenPassage.BiteAt + all), ("the first bite", SprigGardenPassage.BiteAt + all, SprigGardenPassage.Bite2At + all), ("the second bite", SprigGardenPassage.Bite2At + all, SprigGardenPassage.OpenAt + all),
                ("the page again", SprigGardenPassage.OpenAt + all, 9f),
            })
            {
                double[] ms = took.Where(t => t.At >= from && t.At < to).Select(t => t.Ms).OrderBy(v => v).ToArray();
                var laid = took.Where(t => t.At >= from && t.At < to).ToArray();
                Console.WriteLine("  " + part + ": the middle frame " + N(ms[ms.Length / 2]) + " ms, the slowest " + N(ms[ms.Length - 1]) + " ms; " + N2(laid.Average(t => t.Screens)) + " screens of pictures on average, "
                    + N2(laid.Max(t => t.Screens)) + " at most, " + laid.Max(t => t.Pictures) + " pictures at most");
            }

            // The owner's measure of the covering and of the opening: neither may ever stand still.
            var scene = SprigGardenScreen.PassagePlaces(p, s, garden - 1);
            Console.WriteLine("  covered, %: " + Shares(t => SprigGardenPassage.Covered(scene, t), SprigGardenPassage.SlideAt, SprigGardenPassage.ShutAt + 0.02f));
            Console.WriteLine("  opened, %: " + Shares(t => SprigGardenPassage.Opened(scene, t), SprigGardenPassage.BiteAt - 0.01f, SprigGardenPassage.OpenAt + 0.02f));

            static string N2(double v) => v.ToString("0.00", CultureInfo.InvariantCulture);

            static string Shares(Func<float, float> share, float from, float to) => string.Join(" ", Enumerable.Range((int)Math.Ceiling(from * 60f), (int)((to - from) * 60f) + 1)
                .Select(i => (i / 60f).ToString("0.000", CultureInfo.InvariantCulture) + " " + (share(i / 60f) * 100f).ToString("0.0", CultureInfo.InvariantCulture)));
        }
    }
}
