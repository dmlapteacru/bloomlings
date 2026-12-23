using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Rounds;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// A win's rewards handed out on Home (the owner's word and video of 2026-12-18, frames 580–584): the round level won and
    /// its Continue, Home's Play turning to the next level with a burst while the bar's "+1" pops out, the bar's token landed and
    /// the mini-games' tokens fanned out over Play, the tokens flying into their bubbles, and every bubble landed with its "+k"
    /// on a Hard level; <c>--reward-motion</c> writes the whole way's video frames, from the win's Continue to the hand-out's end.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> HomeRewardFlights(string root)
        {
            string published = Path.Combine(root, "content", "game", "rounds", "published");
            if (!File.Exists(Path.Combine(published, "manifest.json")))
            {
                yield break;
            }

            RoundContentSet Rounds() => RoundContentSet.Read(path =>
            {
                string file = Path.Combine(published, path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            });

            RoundProof Proof(int level) =>
                RoundJson.ReadProof(File.ReadAllText(Path.Combine(root, "content", "game", "rounds", "proofs", $"L{level:0000}.json")));

            // The player has won the levels before <paramref name="level"/>; Home.
            DesignApp App(string data, int level)
            {
                var empty = new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>());
                var app = new DesignApp(data, empty, new Silence(), false, rounds: Rounds());
                app.Meta.Save.Progression.HighestCompletedLevel = level - 1;
                CloseAll(app);
                app.GoHome();
                return app;
            }

            // A win of <paramref name="level"/> through its Continue (what RoundLevelScreen.Next does on the main run), then
            // Home at <paramref name="t"/> seconds into the hand-out.
            DesignApp HomeAt(SkiaPainter p, string data, int level, DifficultyClass difficulty, float t)
            {
                DesignApp app = App(data, level);
                Run(app, p, 0.5f);
                app.Meta.CompleteLevel(level, difficulty, 0);
                app.HomeAfterWin(level, difficulty);
                Run(app, p, LotusIris.SwitchAt + 0.2f);
                Expect(app.Screen == Screen.Home && Shows(p, PlaytestText.T("splash.loading")), "the lotus closed on Loading..., Home under it");
                Expect(app.HomeReward is { StartAt: > 0f } waiting && waiting.FromLevel == level && waiting.ToLevel == level + 1 && HomeRewards.Time(app) == null, "the hand-out waits for the iris to open");
                Run(app, p, LotusIris.TransitionSeconds - LotusIris.SwitchAt);
                HomeReward reward = app.HomeReward ?? throw new InvalidOperationException("no hand-out");
                Run(app, p, Math.Max(Frame, reward.StartAt + t - app.Now));
                return app;
            }

            int Tokens(DesignApp app) =>
                app.SlingshotPhysics.Game.Acorns + app.Garden.Game.Shovels + app.Nectar.Game.Drops + app.Droplet.Game.Drops;

            yield return new Fixture(580, "reward-continue", "A round level won on the main run: the win's button says Continue (back to Home, not on to the next level); its tap starts the lotus (closing on \"Loading...\", opening on Home) and every mini-game gets its token at once", (p, data) =>
            {
                const int Level = 31;
                DesignApp app = App(data, Level);
                Run(app, p, 0.3f);
                app.LoadLevel(Level);
                RoundLevelScreen s = app.Round!;
                s.SkipGuide();
                s.CloseIntro();
                void Step(float seconds, Func<bool>? until)
                {
                    for (float t = 0f; t < seconds; t += Frame)
                    {
                        Run(app, p, Frame);
                        if (until != null && until())
                        {
                            return;
                        }
                    }
                }

                bool won = RoundPlayPreview.PlayUntil(s, Proof(Level), Step, () => s.Won);
                Step(90f, () => s.Play.Settled && s.EndShownAt >= 0f);
                Run(app, p, 1.6f);
                Expect(won && s.Won && s.NextLabel == PlaytestText.T("home.continue") && Shows(p, NumberText.Plus(s.Payout!.Reward!.Petals)), "the win's button carries its coins");
                int before = Tokens(app);
                int k = MiniGameTokens.ForWin(s.Difficulty);
                if (s.ShowingMilestone || s.Payout?.Milestone != null)
                {
                    s.Next();
                    Run(app, p, 0.5f);
                }

                // The picture stays the win with its Continue: the tap's effects are checked without drawing again.
                s.Next();
                Expect(app.Transitioning && Tokens(app) == before + (4 * k), "the tokens are credited at the Continue, " + k + " to each mini-game");
                Expect(app.HomeReward is { FromLevel: Level, ToLevel: Level + 1, StartAt: < 0f }, "the hand-out waits for Home");
            });

            yield return new Fixture(581, "reward-level", "Home 0.62 s into the hand-out: Play turned from Level 31 to Level 32 with a burst of sparkles and a pop, and the bar's \"+1\" popping out over it", (p, data) =>
            {
                DesignApp app = HomeAt(p, data, 31, DifficultyClass.Normal, 0.62f);
                Expect(Shows(p, PlaytestText.F("common.level", 32)) && !Shows(p, PlaytestText.F("common.level", 31)), "Play shows the next level");
                Expect(p.Slots.Contains(HomeRewards.Slot) && Shows(p, "+1"), "the bar's token with its +1");
                Expect(HomeRewards.PlayScale(app) > 1f, "Play popping");
            });

            yield return new Fixture(582, "reward-fan", "Home 0.2 s after the last token popped out (2.19 s in with nine): the bar's token landed in the bar's picture with a burst (the bar's fill running to its new count), every mini-game's token fanned out over Play with its +1", (p, data) =>
            {
                // Timed by the tokens' count (each new mini-game's token pops out 0.08 s later), before the first one takes off.
                DesignApp app = HomeAt(p, data, 31, DifficultyClass.Normal, HomeRewardFlight.PopAt(MiniGameTokens.Prototype.Count - 1) + 0.2f);
                Expect(p.Texts.Count(t => t.Text == "+1") == MiniGameTokens.Prototype.Count(g => MiniGameTokens.Amount(g, 1) == 1) && Shows(p, "+" + MiniGameTokens.Amount(MiniGameToken.PassHeart, 1)),
                    "every token hovering, each with its +1 (the pass' hearts with their +3)");
                Expect(p.DrawnSprites.Contains(PainterBase.DecorPrefix + OwnerPictures.GardenShovel) || !p.HasSprite(PainterBase.DecorPrefix + OwnerPictures.GardenShovel), "the owner's shovel among them");
            });

            yield return new Fixture(583, "reward-flight", "Home between the second and the third landing (3.19 s in with eight, 3.27 s with nine): the acorn and the shovel landed in the slingshot's and the garden's bubbles (each popping in a burst, a \"+1\" pill beside it), the nectar, the drop, the leaf, the basket, the heart and the net still flying in their arcs", (p, data) =>
            {
                int n = MiniGameTokens.Prototype.Count;
                DesignApp app = HomeAt(p, data, 31, DifficultyClass.Normal, (HomeRewardFlight.LandAt(1, n) + HomeRewardFlight.LandAt(2, n)) / 2f);
                float t = HomeRewards.Time(app) ?? -1f;
                Expect(t > HomeRewardFlight.LandAt(1, n) && t < HomeRewardFlight.LandAt(2, n), "two landed, the others in flight");
                Expect(HomeRewards.BubbleScale(app, "minigame:garden") > 1f, "the garden's bubble popping");
                Expect(p.Texts.Count(x => x.Text == "+1") >= 2, "a +1 pill beside each of the two landed (the last ones to take off still fading theirs)");
            });

            yield return new Fixture(584, "reward-landed", "Home 0.1 s after the last token landed after a Hard level (3.95 s with eight, 4.03 s with nine): every token landed, \"+2\" beside each mini-game's bubble, the bar filled to its new count", (p, data) =>
            {
                string other = data + "-over";
                if (Directory.Exists(other))
                {
                    Directory.Delete(other, recursive: true);
                }

                Directory.CreateDirectory(other);
                DesignApp over = HomeAt(p, other, 35, DifficultyClass.Hard, HomeRewardFlight.Duration(MiniGameTokens.Prototype.Count) + 0.2f);
                p.Slots.Clear();
                Run(over, p, Frame);
                Expect(over.HomeReward == null && !p.Slots.Contains(HomeRewards.Slot), "the hand-out ends by itself");
                DesignApp app = HomeAt(p, data, 35, DifficultyClass.Hard, HomeRewardFlight.LandAt(MiniGameTokens.Prototype.Count - 1, MiniGameTokens.Prototype.Count) + 0.1f);
                Expect(p.Texts.Count(t => t.Text == "+2") == MiniGameTokens.Prototype.Count(g => MiniGameTokens.Amount(g, 2) == 2) && Shows(p, "+" + MiniGameTokens.Amount(MiniGameToken.PassHeart, 2)),
                    "+2 beside each bubble (+6 beside the pass')");
                Expect(app.SlingshotPhysics.Game.Acorns == SlingshotPhysicsGame.StartAcorns + 2, "the slingshot got its two acorns");
            });
        }

        /// <summary>
        /// The whole way after a win (<c>--reward-motion</c>): Level 31 won through its saved solution, a second of the win,
        /// Continue, the lotus closing on "Loading..." and opening on Home, and the hand-out to its end, as half-size PNG frames
        /// at 30 a second into <paramref name="folder"/>.
        /// </summary>
        public static void RewardMotionVideo(string root, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "reward-motion");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            string published = Path.Combine(root, "content", "game", "rounds", "published");
            RoundContentSet rounds = RoundContentSet.Read(path =>
            {
                string file = Path.Combine(published, path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            });
            var empty = new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>());
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            var app = new DesignApp(data, empty, new Silence(), false, rounds: rounds);
            app.Meta.Save.Progression.HighestCompletedLevel = 30;
            CloseAll(app);
            app.GoHome();
            Run(app, p, 0.5f);
            app.LoadLevel(31);
            RoundLevelScreen s = app.Round!;
            s.SkipGuide();
            s.CloseIntro();
            void Step(float seconds, Func<bool>? until)
            {
                for (float t = 0f; t < seconds; t += Frame)
                {
                    Run(app, p, Frame);
                    if (until != null && until())
                    {
                        return;
                    }
                }
            }

            RoundProof proof = RoundJson.ReadProof(File.ReadAllText(Path.Combine(root, "content", "game", "rounds", "proofs", "L0031.json")));
            RoundPlayPreview.PlayUntil(s, proof, Step, () => s.Won);
            Step(90f, () => s.Play.Settled && s.EndShownAt >= 0f);
            Run(app, p, 1.2f);
            if (s.Payout?.Milestone != null)
            {
                s.Next();
                Run(app, p, 0.5f);
            }

            int n = 0;
            const float WinShown = 1f;
            float end = WinShown + LotusIris.TransitionSeconds + HomeRewardFlight.Duration(MiniGameTokens.Prototype.Count) + 0.4f;
            for (float t = 0f; t < end; t += Frame)
            {
                if (t >= WinShown && !app.Transitioning && app.Screen == Screen.RoundLevel)
                {
                    // The win's Continue.
                    s.Next();
                }

                Run(app, p, Frame);
                using SKImage image = p.Snapshot();
                using SKBitmap full = SKBitmap.FromImage(image);
                using SKBitmap half = full.Resize(new SKImageInfo(540, 1170), new SKSamplingOptions(SKCubicResampler.Mitchell));
                using SKData png = half.Encode(SKEncodedImageFormat.Png, 90);
                File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000") + ".png"), png.ToArray());
            }
        }
    }
}
