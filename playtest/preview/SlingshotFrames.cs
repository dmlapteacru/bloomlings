using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Twig's Slingshot (the owner's prototype of 2026-12-13, "precomputed falls"; frames 363–365): Home's bubble opening its
    /// page, a shot mid-chain (the bottom jar of three broken, the two over it falling), and the first shelf cleared with its
    /// reward on the card.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> Slingshot(ContentSet content)
        {
            DesignApp App(string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                return app;
            }

            ReferenceHomeRegions Regions(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));
            SlingshotRegions Page(SkiaPainter p) => SlingshotLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));

            DesignApp Open(SkiaPainter p, string data)
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Expect(Shows(p, PlaytestText.T("minigame.slingshot.bubble")), "Home shows the slingshot bubble");
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "minigame:slingshot"));
                Run(app, p, 0.2f);
                Expect(app.IsOpen(Overlay.MiniGame), "the bubble opens the slingshot's page");
                return app;
            }

            yield return new Fixture(363, "slingshot-page", "Twig's Slingshot: the first shelf, 25 acorns (the owner's prototype of 2026-12-13)", (p, data) =>
            {
                DesignApp app = Open(p, data);
                Expect(Shows(p, PlaytestText.T("minigame.slingshot.title")), "the title sign");
                Expect(Shows(p, PlaytestText.F("minigame.slingshot.shelf", 1, SlingshotGame.Stages.Count)), "the progress says shelf 1 / 6");
                Expect(Shows(p, PlaytestText.F("minigame.count", SlingshotGame.StartAcorns)), "the acorns left");
                Expect(app.Back() && app.Overlays.Count == 0, "the system back closes the page");
                Run(app, p, 0.2f);
                Tap(p, HomeScreen.BubbleBox(Regions(p), app, "minigame:slingshot"));
                Run(app, p, 0.4f);
            });

            yield return new Fixture(364, "slingshot-shot", "Twig's Slingshot: the bottom jar of three hit, the two over it falling", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotGame game = app.Slingshot.Game;
                int column = FindColumn(game, 1, "ggg");
                Tap(p, SlingshotLook.Cell(Page(p), 1, column, 0));
                Run(app, p, 0.05f);
                SlingshotShot? shot = app.Slingshot.Shot;
                Expect(shot != null && shot.Broken == 3, "the bottom jar breaks and the two falling over it break too");
                Expect(game.Acorns == SlingshotGame.StartAcorns - 1, "one acorn spent");
                Expect(game.Column(1, column).Count == 0, "the column is empty in the rules at once");
                float[] times = SlingshotLook.StepTimes(shot!);
                Run(app, p, times[1] - 0.05f - 0.06f);
            });

            yield return new Fixture(365, "slingshot-cleared", "Twig's Slingshot: the first shelf cleared, its reward on the card", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotGame game = app.Slingshot.Game;
                // Every item but the last by the rules, the last by a tap.
                while (Remaining(game) is (int shelf, int column, int level) next && !LastOne(game))
                {
                    game.Shoot(next.shelf, next.column, next.level);
                }

                (int s, int c, int l) = Remaining(game)!.Value;
                while (!game.StageCleared)
                {
                    Tap(p, SlingshotLook.Cell(Page(p), s, c, l));
                    Run(app, p, SlingshotLook.Duration(app.Slingshot.Shot!) + 0.1f);
                }

                Expect(Shows(p, PlaytestText.T("minigame.slingshot.cleared")), "the cleared card");
                Expect(Shows(p, PlaytestText.T("minigame.slingshot.next")), "its Next shelf button");
                Run(app, p, 0.4f);
            });

            yield return new Fixture(366, "slingshot-crates", "Twig's Slingshot: shelf 4, crates and pots among the jars, a crate cracked by a hit", (p, data) =>
            {
                DesignApp app = Open(p, data);
                SlingshotGame game = app.Slingshot.Game;
                for (int i = 0; i < 3; i++)
                {
                    ClearStage(game);
                }

                Expect(game.Stage == 3, "shelf 4 is on");
                Run(app, p, 0.1f);
                // The crate at the bottom of the upper shelf's first column takes one hit of its three.
                Tap(p, SlingshotLook.Cell(Page(p), 0, 0, 0));
                Run(app, p, SlingshotLook.Duration(app.Slingshot.Shot!) + 0.1f);
                Expect(game.Column(0, 0)[0].Hp == 2, "a crate holds after one hit and shows it");
                Expect(Shows(p, PlaytestText.F("minigame.slingshot.shelf", 4, SlingshotGame.Stages.Count)), "the progress says shelf 4 / 6");
            });
        }

        private static void ClearStage(SlingshotGame game)
        {
            while (!game.StageCleared && Remaining(game) is (int shelf, int column, int level) next)
            {
                game.AddAcorns(1);
                game.Shoot(next.shelf, next.column, next.level);
            }

            game.NextStage();
        }

        private static int FindColumn(SlingshotGame game, int shelf, string codes)
        {
            for (int c = 0; c < SlingshotGame.Columns; c++)
            {
                IReadOnlyList<ShelfItem> stack = game.Column(shelf, c);
                if (stack.Count == codes.Length && stack.Count > 0 && stack[0].Kind == ShelfItemKind.Glass)
                {
                    return c;
                }
            }

            throw new InvalidOperationException("no column " + codes);
        }

        private static (int shelf, int column, int level)? Remaining(SlingshotGame game)
        {
            for (int s = 0; s < SlingshotGame.Shelves; s++)
            {
                for (int c = 0; c < SlingshotGame.Columns; c++)
                {
                    if (game.Column(s, c).Count > 0)
                    {
                        return (s, c, 0);
                    }
                }
            }

            return null;
        }

        private static bool LastOne(SlingshotGame game)
        {
            int count = 0;
            for (int s = 0; s < SlingshotGame.Shelves; s++)
            {
                for (int c = 0; c < SlingshotGame.Columns; c++)
                {
                    count += game.Column(s, c).Count;
                }
            }

            return count <= 1;
        }
    }
}
