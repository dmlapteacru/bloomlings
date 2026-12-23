using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The four loading screens (the owner's word of 2026-12-23, <see cref="HeroLoading"/>): 832–835 each hero between two
    /// screens, 836–838 the launch with Bloom, Drop and Twig (frame 1 has Sprig), each half loaded; <c>--loading-motion</c>
    /// writes the video frames of a launch and the three loadings after it.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> LoadingScreens(ContentSet content)
        {
            // The turn before the wanted one, as the last launch left it.
            DesignApp App(string data, int screen, bool splash)
            {
                if (screen > 0)
                {
                    File.WriteAllText(Path.Combine(data, "loading.txt"), (screen - 1).ToString());
                }

                return new DesignApp(data, content, new Silence(), splash);
            }

            void Between(SkiaPainter p, string data, int screen)
            {
                DesignApp app = App(data, screen, false);
                CloseAll(app);
                Run(app, p, 0.1f);
                app.NextLevel();
                Run(app, p, 1.05f);
                Expect(app.Transitioning && app.Loading.Index == screen, "the loading of hero " + screen + " has its turn");
                Expect(p.DrawnSprites.Contains(PainterBase.HeroMotionPrefix + HeroLoading.Screens[screen].Frame), "its hero stands on it");
                Expect(Shows(p, PlaytestText.T("loading.word")) && p.Slots.Contains("ui.loading"), "it says Loading");
                Expect(File.ReadAllText(Path.Combine(data, "loading.txt")) == screen.ToString(), "the next launch goes on from it");
            }

            void Launch(SkiaPainter p, string data, int screen)
            {
                DesignApp app = App(data, screen, true);
                Run(app, p, 0.8f);
                Expect(app.Screen == Design.Screen.Splash && app.Loading.Index == screen, "the launch shows the hero after the last loading's");
                Expect(p.DrawnSprites.Contains(PainterBase.HeroMotionPrefix + HeroLoading.Screens[screen].Frame) && p.Slots.Contains("brand.wordmark"), "the hero and the logo");
            }

            yield return new Fixture(832, "loading-sprig", "The loading screen with Sprig", (p, data) => Between(p, data, 0));
            yield return new Fixture(833, "loading-bloom", "The loading screen with Bloom", (p, data) => Between(p, data, 1));
            yield return new Fixture(834, "loading-drop", "The loading screen with Drop", (p, data) => Between(p, data, 2));
            yield return new Fixture(835, "loading-twig", "The loading screen with Twig", (p, data) => Between(p, data, 3));
            yield return new Fixture(836, "launch-bloom", "The launch with Bloom", (p, data) => Launch(p, data, 1));
            yield return new Fixture(837, "launch-drop", "The launch with Drop", (p, data) => Launch(p, data, 2));
            yield return new Fixture(838, "launch-twig", "The launch with Twig", (p, data) => Launch(p, data, 3));
        }

        /// <summary>The loadings in motion: the launch on Home, Play's on the level, a win's back to Home, and Play's again, as half-size PNG frames at 30 a second.</summary>
        public static void LoadingMotionVideo(string root, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "loading-motion-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(data);
            try
            {
                string published = Path.Combine(root, "content", "game", "rounds", "published");
                RoundContentSet rounds = RoundContentSet.Read(path =>
                {
                    string file = Path.Combine(published, path);
                    return File.Exists(file) ? File.ReadAllBytes(file) : null;
                });
                var empty = new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>());
                using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
                // A player with a save: the launch opens on Home.
                var first = new DesignApp(data, empty, new Silence(), false, rounds: rounds);
                first.Meta.SkipTo(6);
                first.Dispose();
                var app = new DesignApp(data, empty, new Silence(), true, rounds: rounds);
                int n = 0;
                void Film(float seconds)
                {
                    for (float t = 0f; t < seconds; t += Frame)
                    {
                        Run(app, p, Frame);
                        using SKImage image = p.Snapshot();
                        using SKBitmap full = SKBitmap.FromImage(image);
                        using SKBitmap half = full.Resize(new SKImageInfo(540, 1170), new SKSamplingOptions(SKCubicResampler.Mitchell));
                        using SKData png = half.Encode(SKEncodedImageFormat.Png, 90);
                        File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000") + ".png"), png.ToArray());
                    }
                }

                Film(HeroLoading.SplashSeconds + HeroLoading.OpenSeconds + 0.6f);
                app.NextLevel();
                Film(HeroLoading.TransitionSeconds + 0.6f);
                app.HomeAfterWin(app.Round!.Level, DifficultyClass.Normal);
                Film(HeroLoading.TransitionSeconds + 0.6f);
                app.NextLevel();
                Film(HeroLoading.TransitionSeconds + 0.4f);
                app.Dispose();
            }
            finally
            {
                Directory.Delete(data, true);
            }
        }
    }
}
