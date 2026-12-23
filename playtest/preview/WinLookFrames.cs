using System;
using System.Collections.Generic;
using System.IO;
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
    /// The minimal finales proposed to the owner (<see cref="WinLooks"/>, his word of 2026-12-23), frames 820–831: each of the
    /// six over the same round level won by its saved solution, then each with a milestone's rewards;
    /// <c>--win-looks Stage|Home|Button|Board|Circle|Dark</c> writes one's video frames, from the last move to Home.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> WinLookFrames(string root)
        {
            if (!File.Exists(Path.Combine(root, "content", "game", "rounds", "published", "manifest.json")))
            {
                yield break;
            }

            yield return new Fixture(820, "win-stage", "A minimal finale: the win garden, the title in letters, the hero alone on the stone disc, the coins and the button", Finale(root, WinLook.Stage, 31));
            yield return new Fixture(821, "win-home", "A minimal finale: Home's garden without its interface, the coins in the sky, the hero, the button in Play's place", Finale(root, WinLook.Home, 31));
            yield return new Fixture(822, "win-button", "A minimal finale: the blue page, a small caption over big coins, the hero standing on the button", Finale(root, WinLook.Button, 31));
            yield return new Fixture(823, "win-board", "A minimal finale: the level's own empty board as the stage, the coins under it, a tap anywhere going on", Finale(root, WinLook.Board, 31));
            yield return new Fixture(824, "win-circle", "A minimal finale: the lotus' cover with the hero in its filling ring of petals and the coins, opening on Home by itself", Finale(root, WinLook.Circle, 31));
            yield return new Fixture(825, "win-stage-milestone", "The stage finale on a milestone: \"Level 25\" and its rewards in the same row", Finale(root, WinLook.Stage, 25));
            yield return new Fixture(826, "win-home-milestone", "The Home finale on a milestone with a frame: \"Level 50\", the coins, the frame's name and the boosters in one row", Finale(root, WinLook.Home, 50));
            yield return new Fixture(827, "win-button-milestone", "The button finale on a milestone", Finale(root, WinLook.Button, 25));
            yield return new Fixture(828, "win-board-milestone", "The board finale on a milestone", Finale(root, WinLook.Board, 25));
            yield return new Fixture(829, "win-circle-milestone", "The circle finale on a milestone: it waits for a tap and says so", Finale(root, WinLook.Circle, 25));
            yield return new Fixture(830, "win-dark", "The owner's own finale (2026-12-23): the level darkened strongly, the hero, confetti and a button with the coins on it", Finale(root, WinLook.Dark, 31));
            yield return new Fixture(831, "win-dark-milestone", "The dark finale on a milestone: \"Level 50\", the frame and the boosters over the button with the coins", Finale(root, WinLook.Dark, 50));
        }

        /// <summary>The finale <paramref name="look"/> over <paramref name="level"/> won, 2.3 s in, checked and left by one tap.</summary>
        private static Action<SkiaPainter, string> Finale(string root, WinLook look, int level) => (p, data) =>
        {
            WinLook before = WinLooks.Shown;
            WinLooks.Shown = look;
            try
            {
                (DesignApp app, RoundLevelScreen s) = Won(root, p, data, level);
                Expect(app.Back() && !app.Transitioning, "back waits until the finale has covered the level");
                Run(app, p, 2.3f);
                p.Slots.Clear();
                Run(app, p, Frame);
                Expect(p.Slots.Contains(WinLooks.Slot) && p.Slots.Contains("ui.win.team"), "the finale with the team's hero");
                Expect(!p.Slots.Contains("ui.pause") && !p.Slots.Contains("fx.win_shine"), "no Pause and no picture");
                Expect((s.Payout?.Milestone != null) == (level % 25 == 0), "the milestone where it is due");
                Expect(app.Back() && app.Transitioning && !s.ShowingMilestone, "back does what the button does: one step leads Home, on a milestone too");
            }
            finally
            {
                WinLooks.Shown = before;
            }
        };

        /// <summary>A round level just won by its saved solution, its finale about to come on.</summary>
        private static (DesignApp App, RoundLevelScreen Screen) Won(string root, SkiaPainter p, string data, int level)
        {
            string rounds = Path.Combine(root, "content", "game", "rounds");
            RoundContentSet set = RoundContentSet.Read(path =>
            {
                string file = Path.Combine(rounds, "published", path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            });
            var app = new DesignApp(data, new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>()), new Silence(), false, rounds: set);
            app.Meta.Save.Progression.HighestCompletedLevel = level - 1;
            CloseAll(app);
            app.GoHome();
            Run(app, p, 0.3f);
            app.LoadLevel(level);
            RoundLevelScreen s = app.Round!;
            s.SkipGuide();
            s.CloseIntro();
            void Step(float seconds, Func<bool>? until)
            {
                for (float t = 0f; t < seconds && (until == null || !until()); t += Frame)
                {
                    Run(app, p, Frame);
                }
            }

            RoundPlayPreview.PlayUntil(s, RoundJson.ReadProof(File.ReadAllText(Path.Combine(rounds, "proofs", $"L{level:0000}.json"))), Step, () => s.Won);
            Step(90f, () => s.Play.Settled && s.EndShownAt >= 0f);
            return (app, s);
        }

        /// <summary>One finale's video: it comes on over the level, plays, is left at its tap (Circle by itself), and Home comes in.</summary>
        public static void WinLookVideo(string root, WinLook look, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "win-look-" + look);
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            WinLooks.Shown = look;
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            (DesignApp app, RoundLevelScreen s) = Won(root, p, data, 31);
            for (int n = 0; n < (int)(7.2f / Frame); n++)
            {
                if (n == (int)(4.2f / Frame) && app.Screen == Screen.RoundLevel && !app.Transitioning)
                {
                    s.Next();
                }

                Run(app, p, Frame);
                using SKImage image = p.Snapshot();
                using SKBitmap full = SKBitmap.FromImage(image);
                using SKBitmap half = full.Resize(new SKImageInfo(540, 1170), new SKSamplingOptions(SKCubicResampler.Mitchell));
                using SKData png = half.Encode(SKEncodedImageFormat.Png, 90);
                File.WriteAllBytes(Path.Combine(folder, n.ToString("0000") + ".png"), png.ToArray());
            }
        }
    }
}
