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
        /// The passage between two of Twig's tables on film (<c>--slingshot-passage &lt;out dir&gt; [table [rewards]]</c>; the owner's word of
        /// 2026-12-23): table 1 (or the one named, 1 to 5) shot empty on a 1080 px phone, then the page from the passage's beginning until
        /// everything rests, 60 frames a second at half size (<c>NNNN.png</c>, frame n at n / 60 s of the passage); with
        /// <paramref name="rewards"/> every table gives that many made-up rewards, long counts and a chest among them. It prints how long the
        /// page took to draw (and, apart, to paint into pixels here, which a phone's graphics chip does), moment by moment.
        /// </summary>
        public static void SlingshotPassageFilm(ContentSet content, string folder, int table, int rewards = 0)
        {
            if (table < 1 || table >= PhysicsItems.Stages.Count)
            {
                throw new ArgumentException("--slingshot-passage films the way out of table 1 to " + (PhysicsItems.Stages.Count - 1) + ", not " + table, nameof(table));
            }

            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "slingshot-passage-" + table);
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = SlingshotPage(content, p, data);
            Run(app, p, 0.3f);
            SlingshotPhysicsSession s = app.SlingshotPhysics;
            s.Show(table - 1);
            if (rewards > 0)
            {
                s.Checkpoints = MadeUpRewards(rewards);
            }

            Run(app, p, 1.5f);
            ShootEmpty(app, p);
            float began = s.PassageAt;
            SlingshotPassageTimes times = s.PassageTimes;
            int frames = (int)Math.Round((SlingshotPassage.Hold + times.Ends + 0.4f) * 60f);
            var took = new (double Ms, double Raster, float At)[frames];
            for (int i = 0; i < frames; i++)
            {
                if (i > 0)
                {
                    float step = began + (i / 60f) - app.Now;
                    p.Now += step;
                    p.BeginFrame();
                    var clock = Stopwatch.StartNew();
                    app.Draw(p, step);
                    took[i].Ms = clock.Elapsed.TotalMilliseconds;
                }

                var raster = Stopwatch.StartNew();
                using SKImage page = p.Snapshot();
                (took[i].Raster, took[i].At) = (raster.Elapsed.TotalMilliseconds, i / 60f);
                using SKBitmap full = SKBitmap.FromImage(page);
                using SKBitmap half = full.Resize(new SKImageInfo((int)(p.Width / 2f), (int)(p.Height / 2f)), new SKSamplingOptions(SKCubicResampler.Mitchell));
                using SKData png = half.Encode(SKEncodedImageFormat.Png, 80);
                File.WriteAllBytes(Path.Combine(folder, i.ToString("0000", CultureInfo.InvariantCulture) + ".png"), png.ToArray());
            }

            string N(double v) => v.ToString("0.0", CultureInfo.InvariantCulture);
            Console.WriteLine("the passage out of table " + table + ": " + took.Length + " frames; drawing a frame took " + N(took.Average(t => t.Ms)) + " ms on average (and " + N(took.Average(t => t.Raster)) + " to paint), the slowest at "
                + string.Join(", ", took.OrderByDescending(t => t.Ms).Take(6).Select(t => t.At.ToString("0.00", CultureInfo.InvariantCulture) + " s " + N(t.Ms) + " ms")));
            float hold = SlingshotPassage.Hold;
            foreach ((string part, float from, float to) in new[]
            {
                ("the empty table", 0f, hold), ("the reward", hold, hold + times.SinkAt), ("the table going down, the target falling", hold + times.SinkAt, hold + times.CatchAt), ("the next one coming up", hold + times.CatchAt, hold + times.RisenAt),
                ("the game going on", hold + times.RisenAt, hold + times.FlipAt), ("the shot and the burst", hold + times.FlipAt, hold + times.TapsAt), ("the last loads settling", hold + times.TapsAt, hold + times.Ends), ("the page again", hold + times.Ends, 99f),
            })
            {
                double[] ms = took.Where(t => t.At >= from && t.At < to).Select(t => t.Ms).OrderBy(v => v).ToArray();
                Console.WriteLine("  " + part + ": the middle frame " + N(ms[ms.Length / 2]) + " ms, the slowest " + N(ms[ms.Length - 1]) + " ms; painting at most " + N(took.Where(t => t.At >= from && t.At < to).Max(t => t.Raster)) + " ms");
            }
        }

        /// <summary>The bar's checkpoints with every table giving <paramref name="count"/> made-up rewards: long counts and a chest among them.</summary>
        private static SlingshotPhysicsCheckpoints MadeUpRewards(int count)
        {
            SlingshotStage[] some = new[] { SlingshotStage.Of(SlingshotRewardKind.Coins, 1000), SlingshotStage.Of(SlingshotRewardKind.Booster, 10, "shuffle"), SlingshotStage.Of(SlingshotRewardKind.Chest, 0), SlingshotStage.Of(SlingshotRewardKind.CoinRush, 120), SlingshotStage.Of(SlingshotRewardKind.Booster, 1, "return") };
            return TablesGive(PhysicsItems.Stages.Select(_ => some.Take(count).ToArray()).ToArray());
        }

        /// <summary>The bar's checkpoints with the first tables giving <paramref name="given"/>, a list of rewards a table, and the rest their own.</summary>
        private static SlingshotPhysicsCheckpoints TablesGive(params SlingshotStage[][] given) =>
            new SlingshotPhysicsCheckpoints(PhysicsItems.Stages.Select((stage, i) => i < given.Length ? given[i][0].And(given[i].Skip(1).ToArray()) : stage.Reward).ToArray());

        /// <summary>
        /// Shoots the page's table empty, the last things on the page's own clock as a player does, and stops on the frame the passage begins
        /// (the last table: once it is empty). The acorns shot are given back.
        /// </summary>
        private static void ShootEmpty(DesignApp app, SkiaPainter p)
        {
            SlingshotPhysicsSession s = app.SlingshotPhysics;
            SlingshotPhysicsGame game = s.Game;
            int left = game.Acorns;
            for (int shots = 0; game.Items.Count > 1; shots++)
            {
                Expect(shots < 80, "the simple bot leaves one item within 80 acorns");
                game.AddAcorns(1);
                (float x, float y) = SlingshotPhysicsBot.Simple(game);
                game.FireAt(x, y);
                game.RunShot();
            }

            Run(app, p, 1f / 30f);
            for (int i = 0; i < 12 && !game.StageCleared; i++)
            {
                if (game.Items.Count == 0)
                {
                    Run(app, p, 0.1f);
                    continue;
                }

                game.AddAcorns(Math.Max(0, left + 1 - game.Acorns));
                PhysicsItem last = game.Items[0];
                (float u, float v) = SlingshotPhysicsBot.Visible(game, last, 0f, 0f) ?? SlingshotPhysicsBot.Simple(game);
                (float x, float y) = SlingshotPhysicsLook.ToScreen(SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f)), u, v);
                Tap(p, Box.FromCenter(x, y, 2f, 2f));
                Expect(s.WindUp.Winding, "a tap on the last thing winds up a shot at it");
                for (int f = 0; f < 500 && !game.StageCleared && (game.Busy || s.WindUp.Winding); f++)
                {
                    Run(app, p, Frame);
                }

                if (!game.StageCleared)
                {
                    Run(app, p, 0.1f);
                }
            }

            Expect(game.StageCleared, "the table is empty");
            for (int f = 0; f < 400 && s.PassageFrom != game.Stage && game.Stage + 1 < game.StageCount; f++)
            {
                Run(app, p, Frame);
            }

            Expect(game.Stage + 1 >= game.StageCount || s.PassageFrom == game.Stage, "the passage begins once the last thing has landed");
        }
    }
}
