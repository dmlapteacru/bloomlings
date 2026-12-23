using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The passage between Droplet Drop's milestones (the owner's words of 2026-12-23, "a custom passage for each mini-game", his choice for the
    /// drops "the misted glass"; frames 406–409 and 436–439): the reward leaping out of the pot, the drop writing, the words read, the leaf's two
    /// bows, several rewards, the way into the last stage, and two milestones reached at once; and its film.
    /// </summary>
    public static partial class Fixtures
    {
        /// <summary>Lets drops fall from the middle until milestone <paramref name="k"/> (from 0) is brought, all at once, and draws on until its count is about to reach it.</summary>
        private static void BringMilestone(DesignApp app, SkiaPainter p, int k)
        {
            DropletDropSession s = app.Droplet;
            s.Game.AddDrops(40);
            while (s.Game.Points < DropletBoard.Milestones[k])
            {
                s.Game.Drip(3);
            }

            s.Sync(app.Now);
            while (s.PassageFrom != k)
            {
                Step(app, p, 1f / 60f);
            }
        }

        /// <summary>Draws on to <paramref name="at"/> seconds of the passage's own time, in steps of a frame.</summary>
        private static void ToDropletPassage(DesignApp app, SkiaPainter p, float at)
        {
            float until = app.Droplet.PassageAt + at;
            for (float left = until - app.Now; left > 0.0005f; left = until - app.Now)
            {
                Step(app, p, Math.Min(1f / 60f, left));
            }
        }

        private static void Step(DesignApp app, SkiaPainter p, float seconds)
        {
            p.Now += seconds;
            p.BeginFrame();
            app.Draw(p, seconds);
        }

        /// <summary>Milestone <paramref name="k"/> brought and its passage played to its end.</summary>
        private static void PastMilestone(DesignApp app, SkiaPainter p, int k)
        {
            BringMilestone(app, p, k);
            ToDropletPassage(app, p, app.Droplet.PassageTimes(k).Seconds + 0.05f);
            Expect(app.Droplet.Acknowledged == k + 1 && app.Droplet.Passage(app.Now) < 0f, "milestone " + (k + 2) + " on after the passage");
        }

        public static IEnumerable<Fixture> DropletPassages(ContentSet content)
        {
            DesignApp Open(SkiaPainter p, string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                RunTo(app, p, 1.5f);
                app.OpenDroplet();
                Run(app, p, 0.3f);
                return app;
            }

            static SlingshotStage Made(SlingshotRewardKind kind, int amount, string? booster = null) => new SlingshotStage(Array.Empty<string>(), Array.Empty<string>(), kind, amount, booster);
            static bool Takes(SkiaPainter p, Box box) => p.Hits.Any(h => Math.Abs(h.Box.CenterX - box.CenterX) < 1f && Math.Abs(h.Box.CenterY - box.CenterY) < 1f);
            static int Of(SkiaPainter p, SlingshotStage reward) => p.Texts.Count(t => t.Text == SlingshotPhysicsScreen.CountText(reward));
            static Box BarHit(DropletDropRegions r) => new Box(r.Bar.Left, r.Bar.Top - (ProgressBarLook.PlaqueRise * r.Bar.Height), r.Bar.Right, r.Bar.Bottom);

            yield return new Fixture(406, "droplet-passage-won", "The passage out of the second milestone begins (the owner's word of 2026-12-23): the struck pot has gulped, its reward in the air on the way to its checkpoint, which still waits for it; the first checkpoint keeps its check, no mist yet, nothing takes taps but the header", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DropletDropSession s = app.Droplet;
                DropletDropRegions r = DropletDropScreen.Regions(p);
                Expect(Takes(p, BarHit(r)) && Takes(p, r.StartHits[3]) && Takes(p, r.Drops), "the bar, the branch and the drops' card take taps before");
                PastMilestone(app, p, 0);
                Expect(Takes(p, BarHit(r)) && Takes(p, r.StartHits[3]) && Takes(p, r.Drops), "and after the first passage");
                BringMilestone(app, p, 1);
                DropletPassageTimes at = s.PassageTimes(1);
                p.Slots.Clear();
                ToDropletPassage(app, p, at.Land - 0.10f);
                Expect(p.Slots.Contains("ui.minigame.droplet.passage.reward") && Of(p, DropletBoard.Rewards[1]) == 2, "the reward in the air with its count, its checkpoint still with its own");
                Expect(s.Acknowledged == 1 && !s.ReachedOnBar(app.Now) && DropletDropScreen.BarState(s, app.Now).Reached == 1 && DropletDropScreen.BarState(s, app.Now).CheckScale == 1f, "the first checkpoint keeps its check, the second waits for its reward");
                Expect(!p.Slots.Contains("ui.minigame.droplet.passage.writing") && !Takes(p, BarHit(r)) && !Takes(p, r.StartHits[3]) && !Takes(p, r.Drops), "nothing takes taps");
                Expect(Takes(p, r.Info) && Takes(p, r.Close), "but the header");
            });

            yield return new Fixture(407, "droplet-passage-writing", "The check has come, the plaque says Stage 2/6 with the next 100 points on the bar in the last clear place; the glass misted over round it, the garden's colours through it, and a drop from the branch writing \"Stage 2\" on it", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DropletDropSession s = app.Droplet;
                BringMilestone(app, p, 0);
                DropletPassageTimes at = s.PassageTimes(0);
                ToDropletPassage(app, p, at.Land + 0.12f);
                Expect(s.ReachedOnBar(app.Now) && Of(p, DropletBoard.Rewards[0]) == 1, "landed: the checkpoint reached, its count gone (a pot's 50 stays)");
                p.Slots.Clear();
                ToDropletPassage(app, p, at.Write + 0.30f);
                Expect(p.Slots.Contains("ui.minigame.droplet.passage.writing") && Shows(p, SlingshotPhysicsScreen.StageText(1, DropletBoard.Milestones.Count)) && Shows(p, PlaytestText.F("minigame.droplet.left", DropletBoard.Milestones[1] - s.Game.Points)), "the writing, Stage 2/6 and what is left to the next milestone");
            });

            yield return new Fixture(408, "droplet-passage-window", "The words read, standing still for 0.8 s: \"Stage 2\" on the misted glass, \"Next reward\" and the reward with its count in the clear window a drop opened; drops running down by the edges; the page not drawn under it, the info button working", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DropletDropSession s = app.Droplet;
                BringMilestone(app, p, 0);
                DropletPassageTimes at = s.PassageTimes(0);
                ToDropletPassage(app, p, at.Written + 0.2f);
                Tap(p, DropletDropScreen.Regions(p).Info);
                Step(app, p, 0.02f);
                Expect(app.IsOpen(Overlay.Explainer) && app.Back() && !app.IsOpen(Overlay.Explainer), "the info button works under the glass");
                p.Slots.Clear();
                ToDropletPassage(app, p, at.Written + 0.45f);
                Expect(s.Acknowledged == 1 && p.Slots.Contains("ui.minigame.droplet.passage.window") && !p.Slots.Contains("ui.minigame.droplet.leaf") && !p.Slots.Contains("ui.minigame.droplet.pot"), "the next milestone on under the glass, the page not drawn");
                Expect(Shows(p, PlaytestText.T("minigame.next_reward")) && Shows(p, SlingshotPhysicsScreen.CountText(DropletBoard.Rewards[1])), "\"Next reward\" with its count");
                Expect(at.Taps - DropletPassageTimes.Hold <= 2.5f, "the next drop at most 2.5 s after the first motion");
            });

            yield return new Fixture(409, "droplet-passage-wipe", "The big wet leaf pressed on the glass wipes the upper bow: clear garden behind it, water before its edge, new drops swelling on the branch; the window has closed to a drop, about to pop", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DropletDropSession s = app.Droplet;
                BringMilestone(app, p, 0);
                DropletPassageTimes at = s.PassageTimes(0);
                ToDropletPassage(app, p, at.Bow1 - 0.05f);
                p.Slots.Clear();
                ToDropletPassage(app, p, at.Bow1 + 0.12f);
                Expect(p.Slots.Contains("ui.minigame.droplet.passage.leaf") && p.Slots.Contains("ui.minigame.droplet.branch") && !Shows(p, PlaytestText.T("minigame.next_reward")), "the leaf, the page behind it, the words gone before it reaches them");
            });

            yield return new Fixture(436, "droplet-passage-back", "The second bow: the leaf comes back over the lower half, six drops nearly full on the branch, the next checkpoint answering with a soft light where the reward waits (no check)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DropletDropSession s = app.Droplet;
                DropletDropRegions r = DropletDropScreen.Regions(p);
                BringMilestone(app, p, 0);
                DropletPassageTimes at = s.PassageTimes(0);
                ToDropletPassage(app, p, at.Bow2 + 0.09f);
                Expect(Shows(p, SlingshotPhysicsScreen.CountText(DropletBoard.Rewards[1])) && DropletDropScreen.BarState(s, app.Now).Reached == 1, "the next reward waits in its checkpoint");
                Expect(!Takes(p, r.StartHits[3]), "no drop falls yet");
                using SKImage frame = p.Snapshot();
                using SKBitmap picture = SKBitmap.FromImage(frame);
                ToDropletPassage(app, p, at.Taps + 0.01f);
                Expect(Takes(p, r.StartHits[3]) && Takes(p, r.Drops) && Takes(p, BarHit(r)), "everything takes taps once the glass is clean");
                int before = s.Game.Runs.Count;
                s.Game.AddDrops(1);
                Tap(p, r.StartHits[3]);
                Expect(s.Game.Runs.Count == before + 1, "and the next drop falls");
                p.Canvas.DrawBitmap(picture, 0f, 0f);
            });

            yield return new Fixture(437, "droplet-passage-rewards", "Several rewards (the owner's word of 2026-12-23: rewards, how many a stage gives and the stages can be changed freely), a made-up list: three won before, five in the wide clear place: 1000 coins, Shuffle ×10, a Coin Rush of 120 minutes, Extra Slot ×3, Bloom Burst ×1", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DropletDropSession s = app.Droplet;
                SlingshotStage coins = Made(SlingshotRewardKind.Coins, 1000), shuffle = Made(SlingshotRewardKind.Booster, 10, "shuffle"), rush = Made(SlingshotRewardKind.CoinRush, 120), slot = Made(SlingshotRewardKind.Booster, 3, "extra_slot"), burst = Made(SlingshotRewardKind.Booster, 1, "bloom_burst"), chest = Made(SlingshotRewardKind.Chest, 1);
                s.Rewards = new[] { new[] { Made(SlingshotRewardKind.Coins, 60), Made(SlingshotRewardKind.Booster, 2, "return"), chest }, new[] { coins, shuffle, rush, slot, burst }, new[] { chest, coins }, new[] { coins }, new[] { rush, slot, burst, chest }, new[] { chest } };
                BringMilestone(app, p, 0);
                DropletPassageTimes at = s.PassageTimes(0);
                ToDropletPassage(app, p, at.First - 0.04f);
                Expect(Shows(p, SlingshotPhysicsScreen.CountText(s.RewardsOf(0)[0])) && Shows(p, SlingshotPhysicsScreen.CountText(s.RewardsOf(0)[1])), "two of the three in the air with their counts");
                ToDropletPassage(app, p, at.First + 0.02f);
                Expect(!s.ReachedOnBar(app.Now), "the first one landed, the checkpoint waits for the last");
                ToDropletPassage(app, p, at.Land + 0.02f);
                Expect(s.ReachedOnBar(app.Now), "reached as the last lands");
                p.Slots.Clear();
                ToDropletPassage(app, p, at.Written + 0.45f);
                Expect(s.RewardsOf(1).All(reward => Shows(p, SlingshotPhysicsScreen.CountText(reward))), "all five with their counts");
                Expect(at.Taps - DropletPassageTimes.Hold <= 2.5f, "and the next drop as soon");
            });

            yield return new Fixture(438, "droplet-passage-last", "The way into the last stage: \"Stage 6\" and the closed chest in the window; and the last milestone reached plays no passage", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DropletDropSession s = app.Droplet;
                for (int k = 0; k < 4; k++)
                {
                    PastMilestone(app, p, k);
                }

                BringMilestone(app, p, 4);
                p.Slots.Clear();
                p.DrawnSprites.Clear();
                ToDropletPassage(app, p, s.PassageTimes(4).Written + 0.45f);
                string chest = PainterBase.DecorPrefix + OwnerPictures.TreasureChest(TreasureChestTier.Medium, open: false);
                Expect(p.DrawnSprites.Contains(chest) == p.HasSprite(chest) && Shows(p, PlaytestText.T("minigame.next_reward")), "the closed chest when the build carries it");
                using SKImage frame = p.Snapshot();
                using SKBitmap picture = SKBitmap.FromImage(frame);
                ToDropletPassage(app, p, s.PassageTimes(4).Seconds + 0.1f);
                Expect(s.Acknowledged == 5, "the last stage on");
                while (s.Game.Points < DropletBoard.Milestones[5])
                {
                    s.Game.AddDrops(1);
                    s.Game.Drip(3);
                }

                s.Sync(app.Now);
                Run(app, p, DropletDropLook.CreditedAfter + 0.5f);
                Expect(s.Passage(app.Now) < 0f && s.PassageFrom == 4 && s.Acknowledged == 5 && s.ReachedOnBar(app.Now), "no passage after the last milestone: its chest");
                p.Canvas.DrawBitmap(picture, 0f, 0f);
            });

            yield return new Fixture(439, "droplet-passage-two", "Drops in the air when a milestone is reached fall and count on behind its passage: the second milestone they bring has its own passage right after the first (here \"Stage 3\" being written, the first two checkpoints with their checks)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                DropletDropSession s = app.Droplet;
                DropletDropRegions r = DropletDropScreen.Regions(p);
                BringMilestone(app, p, 0);
                while (s.Game.Points < DropletBoard.Milestones[1])
                {
                    // Let fall a moment before the first milestone's count reached it.
                    s.Game.Drip(3);
                }

                s.Sync(app.Now - 1.5f);
                int points = s.Game.Points;
                DropletPassageTimes first = s.PassageTimes(0), second = s.PassageTimes(1);
                float began = s.PassageAt;
                ToDropletPassage(app, p, first.Bow2 + 0.1f);
                Expect(s.ShownStage(app.Now) == 2 && s.Acknowledged == 1 && !s.ReachedOnBar(app.Now) && DropletDropScreen.BarState(s, app.Now).Reached == 1, "the second milestone's points counted behind the glass, its checkpoint not reached yet");
                ToDropletPassage(app, p, first.Seconds + 0.02f);
                Expect(s.PassageFrom == 1 && Math.Abs(s.PassageAt - began - first.Seconds) < 0.001f && !Takes(p, r.StartHits[3]), "its passage right after the first, no drop let fall between");
                ToDropletPassage(app, p, second.Land + 0.1f);
                Expect(DropletDropScreen.BarState(s, app.Now).Reached == 2, "the second checkpoint reached as its reward lands");
                ToDropletPassage(app, p, second.Write + 0.24f);
                Expect(s.Game.Points == points && s.ShownPoints(app.Now) == points, "no point lost");

                // Left as the first passage began and opened a minute later: both milestones behind, once, nothing sounding late.
                var other = new DropletDropSession();
                var heard = new List<SoundCue>();
                other.Game.AddDrops(60);
                other.Sync(0f);
                while (other.Game.Points < DropletBoard.Milestones[1])
                {
                    other.Game.Drip(3);
                }

                other.Sync(1f);
                other.Pass(1f);
                Expect(other.Acknowledged == 0 && other.PassageFrom < 0 && other.PassageComing, "the passage waits for the count");
                other.Pass(61f);
                other.PassageSounds(61f, 0.25f, heard.Add);
                Expect(other.Acknowledged == 2 && other.Passage(61f) < 0f && !other.PassageHolds(61f) && heard.Count == 0, "both passed after a long absence, silent");

                // Played on: each of its sounds once.
                while (other.Game.Points < DropletBoard.Milestones[2])
                {
                    other.Game.Drip(3);
                }

                other.Sync(62f);
                for (float now = 62f; now < 72f; now += 1f / 60f)
                {
                    other.Pass(now);
                    other.PassageSounds(now, 0.25f, heard.Add);
                }

                Expect(other.Acknowledged == 3 && heard.SequenceEqual(new[] { SoundCue.Key, SoundCue.Tap, SoundCue.Clear, SoundCue.Clear }), "the landing, the drop on the glass, the window, its last drop");

                // So many drops in the air that they bring all the rest: a passage each, in order, and the last milestone's card only after them.
                while (other.Game.Points < DropletBoard.Milestones[5])
                {
                    other.Game.AddDrops(1);
                    other.Game.Drip(3);
                }

                other.Sync(80f);
                var left = new List<int>();
                bool early = false;
                float over = -1f;
                for (float now = 80f; now < 95f && over < 0f; now += 1f / 60f)
                {
                    other.Pass(now);
                    if (other.Passage(now) >= 0f && !left.Contains(other.PassageFrom))
                    {
                        left.Add(other.PassageFrom);
                    }

                    early |= other.CardDue(now) && other.Passage(now) >= 0f;
                    over = other.CardDue(now) ? now : -1f;
                }

                Expect(left.SequenceEqual(new[] { 3, 4 }) && !early && over > 0f && other.Acknowledged == 5, "two passages, then the last milestone's card, never over the glass");
            });
        }

        /// <summary>
        /// The passage between two of Droplet Drop's milestones on film (<c>--droplet-passage &lt;out dir&gt; [milestone [rewards]]</c>; the owner's word
        /// of 2026-12-23): milestone 1 (or the one named, 1 to 5) brought on a 1080 px phone, then the page from the milestone reached until
        /// everything rests, 60 frames a second at half size (<c>NNNN.png</c>, frame n at n / 60 s of the passage); with <paramref name="rewards"/>
        /// every milestone gives that many made-up rewards, long counts and a chest among them. It prints how long the page took to draw.
        /// </summary>
        public static void DropletPassageFilm(ContentSet content, string folder, int milestone, int rewards = 0)
        {
            if (milestone < 1 || milestone >= DropletBoard.Milestones.Count)
            {
                throw new ArgumentException("--droplet-passage films the way out of milestone 1 to " + (DropletBoard.Milestones.Count - 1) + ", not " + milestone, nameof(milestone));
            }

            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "droplet-passage-" + milestone);
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            RunTo(app, p, 1.5f);
            app.OpenDroplet();
            Run(app, p, 0.3f);
            DropletDropSession s = app.Droplet;
            if (rewards > 0)
            {
                SlingshotStage[] some = new[] { (SlingshotRewardKind.Coins, 1000, (string?)null), (SlingshotRewardKind.Booster, 10, "shuffle"), (SlingshotRewardKind.CoinRush, 120, null), (SlingshotRewardKind.Booster, 3, "extra_slot"), (SlingshotRewardKind.Chest, 1, null) }
                    .Take(rewards).Select(r => new SlingshotStage(Array.Empty<string>(), Array.Empty<string>(), r.Item1, r.Item2, r.Item3)).ToArray();
                s.Rewards = DropletBoard.Milestones.Select(_ => (IReadOnlyList<SlingshotStage>)some).ToArray();
            }

            for (int k = 0; k < milestone - 1; k++)
            {
                PastMilestone(app, p, k);
            }

            BringMilestone(app, p, milestone - 1);
            int frames = (int)Math.Round((s.PassageTimes(milestone - 1).Seconds + 0.4f) * 60f);
            var took = new (double Ms, float At)[frames];
            for (int i = 0; i < frames; i++)
            {
                float step = s.PassageAt + (i / 60f) - app.Now;
                p.Now += step;
                p.BeginFrame();
                var clock = System.Diagnostics.Stopwatch.StartNew();
                app.Draw(p, step);
                using SKImage page = p.Snapshot();
                took[i] = (clock.Elapsed.TotalMilliseconds, i / 60f);
                using SKBitmap full = SKBitmap.FromImage(page);
                using SKBitmap half = full.Resize(new SKImageInfo((int)(p.Width / 2f), (int)(p.Height / 2f)), new SKSamplingOptions(SKCubicResampler.Mitchell));
                using SKData png = half.Encode(SKEncodedImageFormat.Png, 80);
                File.WriteAllBytes(Path.Combine(folder, i.ToString("0000", CultureInfo.InvariantCulture) + ".png"), png.ToArray());
            }

            Console.WriteLine("the passage out of milestone " + milestone + ": " + frames + " frames; drawing a frame took " + took.Average(t => t.Ms).ToString("0.0", CultureInfo.InvariantCulture) + " ms on average, the slowest at "
                + string.Join(", ", took.OrderByDescending(t => t.Ms).Take(5).Select(t => t.At.ToString("0.00", CultureInfo.InvariantCulture) + " s " + t.Ms.ToString("0.0", CultureInfo.InvariantCulture) + " ms")));
        }
    }
}
