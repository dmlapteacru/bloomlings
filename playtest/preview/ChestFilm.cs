using System;
using System.Collections.Generic;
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
        /// A mini-game's last chest on film (<c>--chest-film &lt;out dir&gt; [all|wait|open|&lt;times&gt;] [&lt;rewards&gt;] [garden|slingshot|nectar|droplet]</c>; the
        /// owner's words of 2026-12-23, "a proper opening animation of the chest at the end", "the same chest everywhere"): the last stage won on
        /// a 1080 px phone (the garden's last bed dug, unless another game is named), the chest leaping off the bar, the wait, a tap 2.4 s after the show began, the opening, and "Play
        /// again" tapped, at 60 frames a second and half size (<c>NNNN.png</c>); <c>wait</c> writes only the frames up to the tap and <c>open</c>
        /// those after it, so the two may be run apart (each takes a minute or two). With times (<c>0.64,1.16,tap+0.9</c>: seconds from
        /// the show's beginning or from the tap) only those moments, at the phone's own pixels (<c>at-&lt;time&gt;.png</c>). With a number of
        /// rewards the chest gives that many (<see cref="ChestGifts"/>) instead of the game's own.
        /// </summary>
        public static void ChestFilm(ContentSet content, string folder, string? what, int rewards, string game)
        {
            string? times = what == null || what == "wait" || what == "open" || what == "all" ? null : what;
            const float step = 1f / 60f, tapAt = 2.4f, lead = 0.4f;
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, times == null ? "????.png" : "at-*.png").Where(_ => what != "open"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "chest-film-" + game + (times == null ? "" : "-stills"));
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            RunTo(app, p, 1.5f);
            (ChestEnd chest, Action win) = BeforeLastChest(app, p, game, rewards);

            int n = 0;
            bool keeps = what != "open";
            using var half = new SKBitmap(540, 1170);
            void Frame(float dt)
            {
                p.Now += dt;
                p.BeginFrame();
                app.Draw(p, dt);
            }

            void Keep()
            {
                if (!keeps)
                {
                    n++;
                    return;
                }

                using SKImage page = p.Snapshot();
                using (var canvas = new SKCanvas(half))
                {
                    canvas.DrawImage(page, SKRect.Create(1080, 2340), SKRect.Create(540, 1170), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Nearest));
                }

                using SKImage image = SKImage.FromBitmap(half);
                using SKData png = image.Encode(SKEncodedImageFormat.Png, 60);
                File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000", CultureInfo.InvariantCulture) + ".png"), png.ToArray());
            }

            void Film(float seconds)
            {
                for (int i = 0; i < (int)Math.Round(seconds / step); i++)
                {
                    Frame(step);
                    if (times == null)
                    {
                        Keep();
                    }
                }
            }

            Film(times == null ? lead : 0f);
            win();
            Frame(0f);
            while (chest.StartedAt < 0f)
            {
                Film(step);
            }

            void TapAnywhere() => Tap(p, Box.FromCenter(p.Width / 2f, p.Height * 0.5f, 4f, 4f));
            if (times != null)
            {
                bool tapped = false;
                float tap = chest.StartedAt + tapAt;
                foreach (string time in times.Split(','))
                {
                    bool fromTap = time.StartsWith("tap", StringComparison.Ordinal);
                    float at = fromTap ? tap + (time.Length > 3 ? float.Parse(time.Substring(3), CultureInfo.InvariantCulture) : 0f) : chest.StartedAt + float.Parse(time, CultureInfo.InvariantCulture);
                    while (p.Now < at - 1e-5f)
                    {
                        float to = Math.Min(at, tapped || at < tap ? p.Now + step : Math.Min(p.Now + step, tap));
                        Frame(to - p.Now);
                        if (!tapped && p.Now >= tap - 1e-4f)
                        {
                            TapAnywhere();
                            tapped = true;
                        }
                    }

                    using SKImage page = p.Snapshot();
                    using SKData png = page.Encode(SKEncodedImageFormat.Png, 80);
                    File.WriteAllBytes(Path.Combine(folder, "at-" + time.Replace("+", "", StringComparison.Ordinal) + ".png"), png.ToArray());
                }

                return;
            }

            // The frames fall on the show's beginning itself, so the film can be laid beside another of it.
            Film((float)Math.Floor(Math.Max(0f, chest.StartedAt - p.Now) / step) * step);
            Frame(Math.Max(0f, chest.StartedAt - p.Now));
            Console.WriteLine("The show begins at frame " + n.ToString(CultureInfo.InvariantCulture) + "; the tap comes " + tapAt.ToString("0.00", CultureInfo.InvariantCulture) + " s later");
            Keep();
            Film(tapAt);
            if (what == "wait")
            {
                return;
            }

            keeps = true;
            TapAnywhere();
            Film(ChestOpening.DoneAt + ChestOpening.Later(ChestOpening.MaxRewards) + 1.5f);
            Tap(p, p.Hits.Last(h => h.Box.Width > p.U(200f)).Box);
            Film(0.6f);
            Expect(!chest.Runs(app.Now), "Play again: a fresh first stage");
        }

        /// <summary>
        /// The quick opening without a tap (<see cref="ChestOpeningView.Quick"/>, which no page draws yet), the three chests at a dozen moments on one picture
        /// (<c>--chest-quick &lt;out png&gt;</c>).
        /// </summary>
        public static void ChestQuick(string file)
        {
            float[] times = { -0.1f, 0.08f, 0.16f, 0.2f, 0.24f, 0.28f, 0.34f, 0.42f, 0.5f, 0.6f, 0.8f, 1.6f };
            ChestPlan[] plans = { ChestPlan.Garden, ChestPlan.Nectar, new ChestPlan(ChestRig.Red, ChestPlan.Droplet.TitleKey, ChestPlan.Droplet.Things) };
            using var p = new SkiaPainter(times.Length * 330, plans.Length * 520, new Insets(0, 0));
            p.BeginFrame();
            p.FillRect(new Box(0f, 0f, p.Width, p.Height), DesignTokens.Colors.BackdropHillFar);
            for (int row = 0; row < plans.Length; row++)
            {
                for (int i = 0; i < times.Length; i++)
                {
                    ChestOpeningView.Quick(p, plans[row], Box.FromCenter((i * 330f) + 165f, (row * 520f) + 380f, 240f, 240f), times[i], ChestGifts(row + 1));
                }
            }

            using SKImage image = p.Snapshot();
            using SKData png = image.Encode(SKEncodedImageFormat.Png, 90);
            File.WriteAllBytes(file, png.ToArray());
        }

        /// <summary><paramref name="count"/> rewards of every kind, with a long count among them (the owner's word of 2026-12-23: any reward, any number of them).</summary>
        private static SlingshotStage[] ChestGifts(int count) => new[]
        {
            SlingshotStage.Of(SlingshotRewardKind.Coins, 1000), SlingshotStage.Of(SlingshotRewardKind.Booster, 2, "shuffle"), SlingshotStage.Of(SlingshotRewardKind.CoinRush, 120),
            SlingshotStage.Of(SlingshotRewardKind.Booster, 10, "extra_slot"), SlingshotStage.Of(SlingshotRewardKind.Booster, 1, "bloom_burst"),
        }.Take(count).ToArray();

        /// <summary>A stage giving <paramref name="count"/> rewards of every kind (<see cref="ChestGifts"/>).</summary>
        private static SlingshotStage Giving(int count) => ChestGifts(1)[0].And(ChestGifts(count).Skip(1).ToArray());

        /// <summary>A game's stages' rewards with another data's last chest: <paramref name="count"/> rewards in it (0: as they are).</summary>
        private static SlingshotPhysicsCheckpoints LastGives(IReadOnlyList<SlingshotStage> stages, int count) =>
            new SlingshotPhysicsCheckpoints(count == 0 ? stages : stages.Take(stages.Count - 1).Append(Giving(count)).ToArray());

        /// <summary>
        /// Opens <paramref name="game"/>'s page from Home and brings it to its last stage a moment before its end: its chest and what wins the
        /// stage (the garden's last bed tapped, Slingshot+'s last jar shot, the nectar's last recipe mixed, the last drop let fall). With a number of
        /// <paramref name="rewards"/> the game's data give that many in its last chest.
        /// </summary>
        private static (ChestEnd Chest, Action Win) BeforeLastChest(DesignApp app, SkiaPainter p, string game, int rewards = 0)
        {
            switch (game)
            {
                case "slingshot":
                {
                    app.OpenSlingshotPhysics();
                    Run(app, p, 0.4f);
                    SlingshotPhysicsSession s = app.SlingshotPhysics;
                    int last = PhysicsItems.Stages.Count - 1;
                    var stages = PhysicsItems.Stages.Take(last).Append(new PhysicsStage(new[] { new PhysicsPiece(PhysicsItemKind.Jar, 0f, 0f) }, rewards == 0 ? PhysicsItems.Stages[last].Reward : Giving(rewards))).ToArray();
                    s.Show(last, stages);
                    s.Game.AddAcorns(4);
                    Run(app, p, 1.4f);
                    return (s.Chest, () =>
                    {
                        SlingshotRegions r = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
                        (float u, float v) = SlingshotPhysicsBot.Simple(s.Game);
                        (float x, float y) = SlingshotPhysicsLook.ToScreen(r, u, v);
                        Tap(p, Box.FromCenter(x, y, 2f, 2f));
                    });
                }

                case "nectar":
                {
                    app.OpenNectar();
                    Run(app, p, 0.3f);
                    BloomNectarSession s = app.Nectar;
                    s.Checkpoints = LastGives(NectarRecipes.Rewards(NectarRecipes.All), rewards);
                    void Fill()
                    {
                        s.Game.AddDrops(1);
                        foreach (NectarIngredient kind in s.Game.SecretRecipe)
                        {
                            s.Game.Put(kind);
                        }
                    }

                    while (s.Game.Stage + 1 < s.Game.StageCount)
                    {
                        Fill();
                        s.Game.Mix();
                        s.Sync(app.Now);
                        s.Next(app.Now);
                    }

                    Fill();
                    Run(app, p, 1.4f);
                    return (s.Chest, () => Tap(p, BloomNectarScreen.Regions(p, s.Game).Mix));
                }

                case "droplet":
                {
                    app.OpenDroplet();
                    Run(app, p, 0.3f);
                    DropletDropSession s = app.Droplet;
                    s.Checkpoints = LastGives(DropletBoard.Rewards, rewards);
                    s.Game.AddDrops(400);
                    IReadOnlyList<int> goals = DropletBoard.Milestones;
                    while (s.Acknowledged + 1 < goals.Count)
                    {
                        while (s.Game.Points < goals[s.Acknowledged])
                        {
                            s.Game.Drip(3);
                        }

                        s.Sync(app.Now);
                        Run(app, p, DropletDropLook.CreditedAfter + DropletDropLook.ReachedDelay + 0.3f);
                        s.Continue(app.Now);
                    }

                    while (s.Game.Points < goals[goals.Count - 1] - 50)
                    {
                        s.Game.Drip(3);
                    }

                    s.Sync(app.Now);
                    Run(app, p, DropletDropLook.CreditedAfter + 1f);
                    return (s.Chest, () =>
                    {
                        while (s.Game.Points < goals[goals.Count - 1])
                        {
                            s.Game.Drip(3);
                        }
                    });
                }

                default:
                {
                    app.OpenGarden();
                    Run(app, p, 0.3f);
                    SprigGardenSession s = app.Garden;
                    s.Checkpoints = LastGives(GardenStages.Rewards(GardenStages.All), rewards);
                    ToLastFind(app, p, 1);
                    return (s.Chest, () =>
                    {
                        SprigGardenRegions r = SprigGardenLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f), s.Game.Width, s.Game.Height, s.Game.FitColumns, s.Game.FitRows);
                        (int x, int y) = s.Game.Shapes.SelectMany(q => q.Cells).First(c => !s.Game.IsDug(c.X, c.Y));
                        Tap(p, SprigGardenLook.Cell(r, x, y));
                    });
                }
            }
        }

        /// <summary>The open garden's page brought to its last garden with all its shapes' beds dug but the last <paramref name="left"/> and everything found landed.</summary>
        private static void ToLastFind(DesignApp app, SkiaPainter p, int left)
        {
            SprigGardenSession s = app.Garden;
            while (true)
            {
                bool last = s.Game.Stage + 1 >= s.Game.StageCount;
                List<(int X, int Y)> beds = s.Game.Shapes.SelectMany(q => q.Cells).Select(c => (c.X, c.Y)).ToList();
                s.Game.AddShovels(beds.Count);
                foreach ((int x, int y) in beds.Take(beds.Count - (last ? left : 0)))
                {
                    s.Game.Dig(x, y);
                }

                if (last)
                {
                    break;
                }

                s.Next(app.Now);
            }

            Run(app, p, SprigGardenDig.Seconds + SprigGardenLook.LandedAfter() + 1.2f);
        }

        /// <summary>
        /// The other games' ends (the owner's word of 2026-12-23, "the same chest everywhere"; frames 379, 489 and 497): the last stage won, the
        /// chest leaping down, tapped, open with its coins and "Play again", tapped into a fresh first stage; then once more up to the open
        /// chest, which the frame shows.
        /// </summary>
        public static IEnumerable<Fixture> ChestEnds(ContentSet content)
        {
            Action<SkiaPainter, string> End(string game, MiniGameKind kind, SlingshotStage last, Func<DesignApp, bool> fresh) => (p, data) =>
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                RunTo(app, p, 1.5f);
                int petals = app.Meta.Economy.Petals;
                for (int round = 0; round < 2; round++)
                {
                    (ChestEnd chest, Action win) = BeforeLastChest(app, p, game);
                    Expect(!chest.Runs(app.Now), game + ": no chest yet");
                    win();
                    if (round == 0)
                    {
                        // The stages popup opened just as the last stage is won: the chest waits for it, so its leap is seen.
                        Run(app, p, 0.05f);
                        app.OpenStages(kind);
                        Run(app, p, 6f);
                        Expect(chest.StartedAt >= 0f && !chest.Runs(app.Now) && app.IsOpen(Overlay.MiniGameStages), game + ": the show waits while a popup lies over the page");
                        Expect(app.Back() && !app.IsOpen(Overlay.MiniGameStages), game + ": the popup closed");
                    }

                    for (int i = 0; i < 900 && !chest.Runs(app.Now); i++)
                    {
                        Run(app, p, Frame);
                    }

                    Expect(chest.Runs(app.Now), game + ": the last stage won, the chest's show instead of a card");
                    Expect(chest.Since(app.Now) < 0.1f, game + ": from its beginning (" + chest.Since(app.Now) + ")");
                    Run(app, p, ChestOpening.ReadyAt + 0.3f);
                    Expect(Shows(p, PlaytestText.T("minigame.tap_open")) && Shows(p, PlaytestText.T(chest.Plan.TitleKey)), game + ": the title on the sign, Tap to open");
                    Tap(p, Box.FromCenter(p.Width * 0.5f, p.Height * 0.6f, 4f, 4f));
                    Run(app, p, ChestOpening.DoneAt + 0.8f);
                    Expect(Shows(p, PlaytestText.T("minigame.slingshot.again")), game + ": Play again");
                    foreach (SlingshotStage reward in last.Contents)
                    {
                        Expect(Shows(p, SlingshotPhysicsScreen.CountText(reward)), game + ": the chest gives what the last stage's data say (" + reward.Reward + " " + reward.Amount + ")");
                    }

                    Expect(p.DrawnSprites.Contains(ChestOpeningView.Purple) == p.HasSprite(ChestOpeningView.Purple), game + ": the owner's purple chest when the build carries it");
                    Expect(app.Meta.Economy.Petals == petals, game + ": shown, not credited");
                    if (round == 0)
                    {
                        Tap(p, p.Hits.Last(h => h.Box.Width > p.U(200f)).Box);
                        Run(app, p, 0.3f);
                        Expect(!chest.Runs(app.Now) && fresh(app), game + ": Play again, a fresh first stage");
                        CloseAll(app);
                        Run(app, p, 0.2f);
                    }
                }
            };

            yield return new Fixture(379, "slingshot-physics-chest", "Twig's Slingshot+'s end: the last table empty, the purple chest leapt down before it from the bar and opened: coins and acorns on the grass, the coins and two boosters over it, the open chest with its check on the bar, Play again", End("slingshot", MiniGameKind.Slingshot, PhysicsItems.Stages[PhysicsItems.Stages.Count - 1].Reward, app => app.SlingshotPhysics.Game.Stage == 0));
            yield return new Fixture(497, "nectar-chest", "Bloom's Nectar's end: every recipe brewed, the board and the tray dropped away, the purple chest open on the stone floor: coins and a few ingredients round it, the coins and two boosters over it, the open chest with its check on the bar, Play again", End("nectar", MiniGameKind.Nectar, NectarRecipes.All[NectarRecipes.All.Count - 1].Reward, app => app.Nectar.Game.Stage == 0));
            yield return new Fixture(489, "droplet-chest", "Droplet Drop's end: every milestone reached, the branch, the pots and the card dropped away, the purple chest open on the greenhouse's floor: coins and drops round it, the coins and two boosters over it, the open chest with its check on the bar, Play again", (p, data) =>
            {
                Burst(p, data);
                End("droplet", MiniGameKind.Droplet, DropletBoard.Rewards[DropletBoard.Rewards.Count - 1], app => app.Droplet.Acknowledged == 0)(p, data);
            });

            // Quick taps past the last two milestones at once: the fifth's passage first, then the chest's show from its beginning.
            void Burst(SkiaPainter p, string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                app.OpenDroplet();
                Run(app, p, 0.3f);
                DropletDropSession s = app.Droplet;
                IReadOnlyList<int> goals = DropletBoard.Milestones;
                s.Game.AddDrops(400);
                for (int k = 0; k < goals.Count - 2; k++)
                {
                    s.Continue(app.Now);
                }

                while (s.Game.Points < goals[goals.Count - 1])
                {
                    s.Game.Drip(3);
                }

                for (float from = app.Now; s.Passage(app.Now) < 0f && app.Now < from + 10f;)
                {
                    Run(app, p, Frame);
                }

                Expect(s.PassageFrom == goals.Count - 2 && !s.Chest.Runs(app.Now), "droplet: the fifth milestone's passage first");
                while (s.Passage(app.Now) >= 0f)
                {
                    Expect(!s.Chest.Runs(app.Now), "droplet: no chest over the glass");
                    Run(app, p, Frame);
                }

                Run(app, p, 2f * Frame);
                Expect(s.Chest.Runs(app.Now) && s.Chest.Since(app.Now) < 0.1f, "droplet: then the chest's show, from its beginning");
            }
        }
    }
}
