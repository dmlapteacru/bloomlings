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
        /// The passage between two of Bloom's Nectar's recipes on film (<c>--nectar-passage &lt;out dir&gt; [recipe [rewards]]</c>; the owner's
        /// word of 2026-12-23): recipe 1 (or the one named, 1 to 5) guessed at its third mix on a 1080 px phone, then the page from the last
        /// place showing green until everything rests, 60 frames a second at half size (<c>NNNN.png</c>, frame n at n / 60 s of the passage);
        /// with <paramref name="rewards"/> every recipe gives that many made-up rewards (<see cref="MadeUpRewards"/>). It prints how long the page
        /// took to draw, frame by frame, with its slowest moments.
        /// </summary>
        public static void NectarPassageFilm(ContentSet content, string folder, int recipe, int rewards = 0)
        {
            if (recipe < 1 || recipe >= NectarRecipes.All.Count)
            {
                throw new ArgumentException("--nectar-passage films the way out of recipe 1 to " + (NectarRecipes.All.Count - 1) + ", not " + recipe, nameof(recipe));
            }

            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "nectar-passage-" + recipe);
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            RunTo(app, p, 1.5f);
            app.OpenNectar();
            Run(app, p, 0.3f);
            BloomNectarSession s = app.Nectar;
            if (rewards > 0)
            {
                s.Checkpoints = MadeUpRewards(_ => rewards);
            }

            while (s.Game.Stage < recipe - 1)
            {
                MixAt(app, s.Game.SecretRecipe);
                s.Next(app.Now);
            }

            Run(app, p, 1.5f);
            NectarIngredient[] secret = s.Game.SecretRecipe.ToArray(), turned = secret.Skip(1).Concat(secret.Take(1)).ToArray();
            MixAt(app, turned);
            Run(app, p, 1.2f);
            MixAt(app, turned.Reverse());
            Run(app, p, 1.2f);
            MixAt(app, secret);
            ToPassage(app, p, 0f);

            int frames = (int)Math.Round((BloomNectarPassage.Seconds + 0.4f) * 60f);
            var took = new (double Ms, float At)[frames];
            for (int i = 0; i < frames; i++)
            {
                var clock = Stopwatch.StartNew();
                Step(app, p, s.PassageAt + (i / 60f) - app.Now);
                using SKImage page = p.Snapshot();
                took[i] = (clock.Elapsed.TotalMilliseconds, i / 60f);
                using SKBitmap full = SKBitmap.FromImage(page);
                using SKBitmap half = full.Resize(new SKImageInfo((int)(p.Width / 2f), (int)(p.Height / 2f)), new SKSamplingOptions(SKCubicResampler.Mitchell));
                using SKData png = half.Encode(SKEncodedImageFormat.Png, 80);
                File.WriteAllBytes(Path.Combine(folder, i.ToString("0000", CultureInfo.InvariantCulture) + ".png"), png.ToArray());
            }

            string N(double v) => v.ToString("0.0", CultureInfo.InvariantCulture);
            Console.WriteLine("the passage out of recipe " + recipe + ": " + took.Length + " frames; drawing a frame took " + N(took.Average(t => t.Ms)) + " ms on average, the slowest at "
                + string.Join(", ", took.OrderByDescending(t => t.Ms).Take(5).Select(t => t.At.ToString("0.00", CultureInfo.InvariantCulture) + " s " + N(t.Ms) + " ms")));
            foreach ((string part, float from, float to) in new[]
            {
                ("the page at rest", 0f, BloomNectarPassage.HoldEnds), ("the jar, the reward and the pour", BloomNectarPassage.HoldEnds, BloomNectarPassage.RiseAt), ("the flood rising", BloomNectarPassage.RiseAt, BloomNectarPassage.SignUpAt),
                ("the sign", BloomNectarPassage.SignUpAt, BloomNectarPassage.DrainAt), ("the nectar running out", BloomNectarPassage.DrainAt, BloomNectarPassage.EmptyAt), ("the page again", BloomNectarPassage.EmptyAt, 9f),
            })
            {
                double[] ms = took.Where(t => t.At >= from && t.At < to).Select(t => t.Ms).OrderBy(v => v).ToArray();
                Console.WriteLine("  " + part + ": the middle frame " + N(ms[ms.Length / 2]) + " ms, the slowest " + N(ms[ms.Length - 1]) + " ms");
            }
        }

        /// <summary>Every recipe gives so many made-up rewards (<paramref name="count"/> of it, 1 to 5): long counts, a Coin Rush and a chest among them; the last one's chest holds them.</summary>
        private static SlingshotPhysicsCheckpoints MadeUpRewards(Func<int, int> count) =>
            new SlingshotPhysicsCheckpoints(NectarRecipes.All.Select((_, i) => MadeUp[0].And(MadeUp.Skip(1).Take(count(i) - 1).ToArray())).ToArray());

        private static readonly SlingshotStage[] MadeUp =
        {
            SlingshotStage.Of(SlingshotRewardKind.Coins, 1000), SlingshotStage.Of(SlingshotRewardKind.Booster, 10, "shuffle"), SlingshotStage.Of(SlingshotRewardKind.CoinRush, 120),
            SlingshotStage.Of(SlingshotRewardKind.Chest, 1), SlingshotStage.Of(SlingshotRewardKind.Booster, 1, "return"),
        };

        /// <summary>Puts a whole row in the recipe on at once and mixes it, a drop added for it.</summary>
        private static void MixAt(DesignApp app, IEnumerable<NectarIngredient> row)
        {
            BloomNectarSession s = app.Nectar;
            s.Game.AddDrops(1);
            foreach (NectarIngredient kind in row.ToArray())
            {
                s.Game.Put(kind);
            }

            s.Game.Mix();
            s.Sync(app.Now);
        }

        /// <summary>Runs the page in its own small steps to <paramref name="t"/> seconds after the solving mix's last place showed green.</summary>
        private static void ToPassage(DesignApp app, SkiaPainter p, float t)
        {
            BloomNectarSession s = app.Nectar;
            Step(app, p, 0.001f);
            for (float left = s.PassageAt + t - app.Now; left > 0.0005f; left = s.PassageAt + t - app.Now)
            {
                Step(app, p, Math.Min(1f / 60f, left));
            }
        }

        /// <summary>One frame, <paramref name="seconds"/> later.</summary>
        private static void Step(DesignApp app, SkiaPainter p, float seconds)
        {
            p.Now += seconds;
            p.BeginFrame();
            app.Draw(p, seconds);
        }
    }
}
