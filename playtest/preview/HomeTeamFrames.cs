using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using Bloomlings.Solver;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Home's team and "My Glade" (the owner's mockup and skin takes of 2026-12-17; frames 560–570, and 555–557 the 3D Sprig): the heroes on Home
    /// resting on their poses with the menu's Wardrobe calling (the owner's word of 2026-12-20; the Looks bubble hidden until
    /// switched on in Settings), a hero's card, the heroes playing (an idle, a Joy), the editor opened from the menu's
    /// Wardrobe, a hero selected, a hero removed, the team saved on Home, and the last hero alone.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> HomeTeam(ContentSet content)
        {
            DesignApp App(string data)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                return app;
            }

            ReferenceHomeRegions Regions(SkiaPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));

            string Pose(int hero) => PainterBase.HeroMotionPrefix + HomeTeamTakes.Find(HomeTeamCatalog.Heroes[hero].Skins[0].Take)!.Pose!.Value.Name;

            TeamEditorRegions Editor(SkiaPainter p) =>
                HomeTeamLook.Regions(new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets));

            DesignApp OpenEditor(SkiaPainter p, string data)
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Tap(p, NavTouch(p, app, NavPlace.Wardrobe));
                Run(app, p, 0.5f);
                Expect(app.IsOpen(Overlay.HomeTeam) && app.Screen == Design.Screen.Home, "the menu's Wardrobe opens My Glade");
                return app;
            }

            yield return new Fixture(560, "team-home", "Home's team: the four heroes and the fifth, the owner's 3D model of Sprig, beside the video Sprig (his comparison of 2026-12-22), each on its Home Pose, the menu's Wardrobe with its \"!\" (the Looks bubble hidden)", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Expect(HomeTeamScreen.Ready(p), "the takes are in");
                Expect(p.Slots.Contains("ui.home.team") && !p.DrawnSprites.Contains(PainterBase.DecorPrefix + "home-heroes"), "the team instead of the four heroes' picture");
                Expect(Enumerable.Range(0, HomeTeamCatalog.Count).All(h => p.DrawnSprites.Contains(Pose(h))), "each hero on its pose");
                // The owner's word of 2026-12-20: the menu's Wardrobe opens My Glade, the Looks bubble hidden until switched on.
                Expect(!Shows(p, PlaytestText.T("team.bubble")) && !HomeScreen.Bubbles(app, HomeScreen.Look(app)).Any(b => b.Key == "looks"), "no Looks bubble");
                Expect(MenuCards.BubbleChoices(app).Any(b => b.Key == "looks"), "Settings lists it, to switch it on");
                Expect(HomeScreen.Look(app).WardrobeNews && p.Slots.Contains("ui.badge.alert"), "the menu's Wardrobe calls until the editor was opened once");
                app.BubbleSwitches.Toggle("looks");
                Run(app, p, 0.1f);
                IReadOnlyList<HomeScreen.Bubble> bubbles = HomeScreen.Bubbles(app, HomeScreen.Look(app));
                HomeScreen.Bubble looks = bubbles.Single(b => b.Key == "looks");
                Expect(looks.Right && looks.Row == bubbles.Max(b => b.Row) && looks.Calling, "switched on, it stands at the right column's bottom, calling");
                app.BubbleSwitches.Toggle("looks");
                Run(app, p, 0.1f);
                Box play = HomeScreen.MockPlay(Regions(p));
                Expect(app.Team.Drawn.Count == 5 && app.Team.Drawn.Values.All(d => d.Y <= play.Top + 1f && d.Box.Top > HomeBubbles.Bar(Regions(p)).Bottom), "standing between the bar and Play");
            });

            yield return new Fixture(561, "team-card", "A tap on Sprig: his card over his head in the owner's choice E1 (the dark glass, two blue pills) with his Special (Peek in the bag) and Celebrate", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Tap(p, app.Team.Parts[0]);
                Run(app, p, 0.4f);
                Expect(app.Team.Menu == 0, "Sprig's card");
                Expect(Shows(p, PlaytestText.T("family.sprig")) && Shows(p, PlaytestText.T("team.act.sprig.bag")) && Shows(p, PlaytestText.T("team.act.joy")), "his name, his Special and his Joy");
                Expect(!Shows(p, "Change look") && !app.IsOpen(Overlay.HomeTeam), "no way into the editor but the menu's Wardrobe (the owner's words of 2026-12-17 and 2026-12-20)");
                Expect(p.Slots.Contains("ui.home.team.menu"), "the card's slot");
            });

            yield return new Fixture(562, "team-playing", "The heroes playing: Twig's Joy (a jump) picked from his card, Bloom's Peekaboo, the others resting", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                TeamHeroPlayer twig = app.Team.Player(2, app.Now)!;
                TeamHeroPlayer bloom = app.Team.Player(1, app.Now)!;
                Expect(twig.Play(HeroVideoAction.Joy, app.Now) && bloom.Play(HeroVideoAction.Special, app.Now), "a pick plays from the pose");
                Expect(!twig.Play(HeroVideoAction.Special, app.Now), "a busy hero takes no new pick");
                Run(app, p, 0.62f);
                Expect(twig.Playing == HeroVideoAction.Joy && bloom.Playing == HeroVideoAction.Special, "playing");
                Expect(p.DrawnSprites.Any(n => n.StartsWith(PainterBase.HeroMotionPrefix + "team-twig-scarf-", StringComparison.Ordinal) && n != Pose(2)), "Twig's Joy frames");
            });

            yield return new Fixture(563, "team-editor", "My Glade from the Looks bubble: everything off Home but the garden, the title, the five badges in their glass, the hint, the heroes larger with Sprig selected in his glow and ring, the panel with his name, Remove, his skin, Cancel and Done", (p, data) =>
            {
                DesignApp app = OpenEditor(p, data);
                TeamEditorRegions g = Editor(p);
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                Expect(new[] { g.Glass, g.Remove, g.Cards, g.Cancel, g.Done }.All(b => b.Within(safe)), "the controls in the safe area");
                Expect(g.Glass.Bottom < g.HintY && g.Field.Top >= g.HintY && g.Field.Bottom <= g.Panel.Top + 1f && g.Cards.Bottom < g.Cancel.Top, "the rows in the mockup's order");
                Expect(Shows(p, PlaytestText.T("team.title")) && Shows(p, PlaytestText.T("team.hint.tap")), "the title and the hint");
                Expect(Shows(p, PlaytestText.T("family.sprig")) && Shows(p, PlaytestText.T("team.skin.sprig.bag")) && Shows(p, "\u2212  " + PlaytestText.T("team.remove")), "Sprig's name, his skin and Remove");
                Expect(Shows(p, PlaytestText.T("common.cancel")) && Shows(p, PlaytestText.T("team.done")), "Cancel and Done");
                Expect(!Shows(p, PlaytestText.T("team.bubble")) && !Shows(p, PlaytestText.F("common.level", "30")), "Home's bubbles and Play are gone");
                Expect(new[] { "ui.team.badge", "ui.team.card", "ui.team.selected", "ui.team.panel" }.All(p.Slots.Contains), "the editor's parts");
                IEnumerable<string> shown = HomeTeamCatalog.Heroes.Select(h => h.Skins[0].Wardrobe).OfType<string>().Concat(HomeTeamCatalog.Heroes[0].Skins.Select(s => s.Wardrobe).OfType<string>());
                Expect(shown.All(n => p.DrawnSprites.Contains(PainterBase.DecorPrefix + n) == p.HasSprite(PainterBase.DecorPrefix + n)), "each badge's skin and Sprig's skin cards in their Wardrobe pictures when the build carries them");
                Expect(app.Team.TipSeen, "the tip is seen once the editor opened");
                Expect(app.Team.Drawn.Values.All(d => d.Box.Top >= g.Field.Top - 1f && d.Y <= g.Field.Bottom + 1f), "the heroes in the field");
            });

            yield return new Fixture(564, "team-select", "A tap on Bloom's badge: Bloom selected, gold and larger, her glow and ring, her name and her skin in the panel", (p, data) =>
            {
                DesignApp app = OpenEditor(p, data);
                Run(app, p, 0.2f);
                Tap(p, Editor(p).Badges[1]);
                Run(app, p, 0.4f);
                Expect(app.Team.Editor!.Selected == 1, "Bloom selected");
                Expect(Shows(p, PlaytestText.T("family.bloom")) && Shows(p, PlaytestText.T("team.skin.bloom.bow")), "her name and her skin");
            });

            yield return new Fixture(565, "team-removed", "Remove on Bloom: her badge greyed with the plus, the hint to bring her back, the toast, the four left standing, the two Sprigs still side by side", (p, data) =>
            {
                DesignApp app = OpenEditor(p, data);
                Run(app, p, 0.2f);
                Tap(p, Editor(p).Badges[1]);
                Run(app, p, 0.2f);
                Tap(p, Editor(p).Remove);
                Run(app, p, 0.2f);
                HomeTeamEditor editor = app.Team.Editor!;
                Expect(!editor.Team.IsOn(1) && editor.Selected == 0 && app.Team.Saved.IsOn(1), "Bloom off the edited team, not yet the saved one");
                Expect(Shows(p, PlaytestText.F("team.removed", PlaytestText.T("family.bloom"))) && Shows(p, PlaytestText.T("team.hint.plus")), "the toast and the hint");
                Run(app, p, 0.3f);
                Expect(app.Team.Drawn.Count == 4, "four heroes");
            });

            yield return new Fixture(566, "team-saved", "Done: Home with the four heroes left and \"Glade saved\"; the team kept in the data folder", (p, data) =>
            {
                DesignApp app = OpenEditor(p, data);
                Run(app, p, 0.2f);
                Tap(p, Editor(p).Badges[1]);
                Run(app, p, 0.2f);
                Tap(p, Editor(p).Remove);
                Run(app, p, 0.2f);
                Tap(p, Editor(p).Done);
                Run(app, p, 0.45f);
                Expect(!app.IsOpen(Overlay.HomeTeam) && !app.Team.Saved.IsOn(1), "the team kept");
                Expect(Shows(p, PlaytestText.T("team.saved")), "Glade saved");
                Expect(app.Team.Drawn.Count == 4 && !HomeScreen.Look(app).WardrobeNews, "four heroes, the menu's Wardrobe calls no more");
                Expect(new HomeTeamSession(data).Saved.Equals(app.Team.Saved), "read back from the data folder");

                // Cancel drops the edits.
                app.OpenTeam(null);
                Run(app, p, 0.3f);
                Tap(p, Editor(p).Badges[1]);
                Run(app, p, 0.2f);
                Expect(app.Team.Editor!.Team.IsOn(1), "the plus brings Bloom back");
                Tap(p, Editor(p).Cancel);
                Run(app, p, 0.45f);
                Expect(!app.Team.Saved.IsOn(1) && app.Team.Drawn.Count == 4, "Cancel keeps the saved team");
                Run(app, p, HomeTeamLook.ToastSeconds);
            });

            yield return new Fixture(569, "team-swap", "Swap: Sprig selected, Swap breathing, the others' rings pulsing and the hint; a tap on Twig swaps their places (the owner's word of 2026-12-17)", (p, data) =>
            {
                DesignApp app = OpenEditor(p, data);
                Run(app, p, 0.2f);
                Expect(Shows(p, PlaytestText.T("team.swap")) && p.Slots.Contains("ui.team.button"), "Swap in the panel, in Done's shape");
                Tap(p, Editor(p).Swap);
                Run(app, p, 0.2f);
                Expect(app.Team.Editor!.Swapping && Shows(p, PlaytestText.F("team.hint.swap", PlaytestText.T("family.sprig"))), "waiting for the hero to swap with");
                TeamPlace sprig = app.Team.Drawn[0], twig = app.Team.Drawn[2];
                Box twigBox = twig.Box;
                Tap(p, new Box(twigBox.Right - (twigBox.Width * 0.3f), twigBox.Top + (twigBox.Height * 0.3f), twigBox.Right - (twigBox.Width * 0.2f), twigBox.Top + (twigBox.Height * 0.4f)));
                Run(app, p, 0.5f);
                HomeTeam team = app.Team.Editor!.Team;
                Expect(team.PlaceOf(2) == 0 && team.PlaceOf(0) == 2 && !app.Team.Editor.Swapping, "Twig in front, Sprig at the right");
                Expect(Math.Abs(app.Team.Drawn[2].X - sprig.X) < 2f && Math.Abs(app.Team.Drawn[0].X - twig.X) < 2f, "they glided to each other's places");
                Expect(Shows(p, PlaytestText.F("team.swapped", PlaytestText.T("family.sprig"), PlaytestText.T("family.twig"))), "the toast");
                Tap(p, Editor(p).Swap);
                Run(app, p, 0.3f);
            });

            yield return new Fixture(570, "team-skins", "Skins: Bloom's six cards (her bow, bouquet, bunny, mimosa, tulips and sun hat); the bouquet worn, Done, Home shows her with the bouquet and her card its Special; back in My Glade, the bouquet's card selected; the Easter skins' cards show their Home Pose", (p, data) =>
            {
                DesignApp app = OpenEditor(p, data);
                Run(app, p, 0.2f);
                Tap(p, Editor(p).Badges[1]);
                Run(app, p, 0.2f);
                TeamEditorRegions g = Editor(p);
                IReadOnlyList<Box> cards = HomeTeamLook.Cards(g.Cards, HomeTeamCatalog.Heroes[1].Skins.Count, g.K);
                Expect(HomeTeamCatalog.Heroes[1].Skins.All(s => Shows(p, PlaytestText.T(s.NameKey))), "her six skins");
                Expect(cards.All(c => c.Within(g.Panel)) && cards.Zip(cards.Skip(1), (x, y) => x.Right <= y.Left).All(b => b), "six cards side by side in the panel");
                string bunnyPose = PainterBase.HeroMotionPrefix + HomeTeamTakes.Find("team-bloom-bunny")!.Pose!.Value.Name;
                Expect(p.DrawnSprites.Contains(bunnyPose) == p.HasSprite(bunnyPose), "the bunny's card shows its Home Pose (no front picture yet)");
                Tap(p, cards[1]);
                Run(app, p, 0.3f);
                Expect(app.Team.Editor!.Team.SkinOf(1) == 1, "the bouquet worn");
                Tap(p, g.Done);
                Run(app, p, 0.2f);
                p.DrawnSprites.Clear();
                Run(app, p, 0.3f);
                string bouquet = PainterBase.HeroMotionPrefix + "team-bloom-bouquet-";
                Expect(app.Team.Saved.SkinOf(1) == 1 && p.DrawnSprites.Any(n => n.StartsWith(bouquet, StringComparison.Ordinal)), "Home shows Bloom with her bouquet");
                Expect(!p.DrawnSprites.Any(n => n.StartsWith(PainterBase.HeroMotionPrefix + "team-bloom-bow-", StringComparison.Ordinal)), "and no longer her bow");
                app.Team.Menu = 1;
                app.Team.MenuAt = app.Now - 1f;
                Run(app, p, 0.1f);
                Expect(Shows(p, PlaytestText.T("team.act.bloom.bouquet")), "her card offers the bouquet's own Special");
                app.Team.Menu = -1;
                Run(app, p, HomeTeamLook.ToastSeconds);
                Tap(p, NavTouch(p, app, NavPlace.Wardrobe));
                Run(app, p, 0.5f);
                Tap(p, Editor(p).Badges[1]);
                Run(app, p, 0.6f);
                Expect(app.IsOpen(Overlay.HomeTeam) && app.Team.Editor!.Team.SkinOf(1) == 1, "back in My Glade, Bloom in her bouquet");
            });

            yield return new Fixture(567, "team-solo", "Drop alone: a finger resting on him opens nothing (only the menu's Wardrobe opens My Glade), \"Keep at least one\" instead of Remove; on Home he stands alone in the middle", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Box drop = app.Team.Parts[3];
                p.Finger = (drop.CenterX, drop.CenterY);
                Run(app, p, 0.8f);
                p.Finger = null;
                Run(app, p, 0.1f);
                Expect(!app.IsOpen(Overlay.HomeTeam), "a long press opens nothing");
                Tap(p, NavTouch(p, app, NavPlace.Wardrobe));
                Run(app, p, 0.4f);
                Expect(app.IsOpen(Overlay.HomeTeam), "the menu's Wardrobe opens My Glade");
                foreach (int hero in new[] { 0, 1, 2, 4 })
                {
                    Tap(p, Editor(p).Badges[hero]);
                    Run(app, p, 0.1f);
                    Tap(p, Editor(p).Remove);
                    Run(app, p, 0.1f);
                }

                Run(app, p, 0.4f);
                Expect(app.Team.Editor!.Team.Active.SequenceEqual(new[] { 3 }) && Shows(p, PlaytestText.T("team.keep_one")) && !Shows(p, "\u2212  " + PlaytestText.T("team.remove")), "the last one stays");
                Tap(p, Editor(p).Done);
                Run(app, p, 0.6f);
                Expect(app.Team.Drawn.Count == 1 && Math.Abs(app.Team.Drawn[3].X - (p.Width / 2f)) < p.Width * 0.02f, "Drop alone in the middle");
            });

            // The owner's comparison of 2026-12-22: his 3D model of Sprig as the fifth hero, handled as the video heroes.
            const int Model = 4;
            string modelFrames = PainterBase.HeroMotionPrefix + "team-sprig-3d-";

            yield return new Fixture(555, "team-3d-card", "A tap on the 3D Sprig: his card with his three animations, Peek in the bag, Celebrate and Wave; each plays from its button", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                foreach ((string key, HeroVideoAction action) in new[] { ("team.act.sprig.bag", HeroVideoAction.Special), ("team.act.joy", HeroVideoAction.Joy), ("team.act.wave", HeroVideoAction.Wave) })
                {
                    Tap(p, app.Team.Parts[Model]);
                    Run(app, p, 0.4f);
                    Expect(app.Team.Menu == Model && Shows(p, PlaytestText.T("team.hero.sprig3d")), "the 3D Sprig's card");
                    Expect(Shows(p, PlaytestText.T(key)), key);
                    Tap(p, p.Texts.Last(t => t.Text == PlaytestText.T(key)).Box);
                    TeamHeroPlayer player = app.Team.Player(Model, app.Now)!;
                    Expect(player.Playing == action && app.Team.Menu == -1, action + " plays from its button");
                    p.DrawnSprites.Clear();
                    Run(app, p, 1f);
                    Expect(p.DrawnSprites.Count(n => n.StartsWith(modelFrames, StringComparison.Ordinal)) > 10, "its frames follow one another");
                    Run(app, p, player.EndsAt(app.Now) - app.Now + 0.3f);
                    Expect(!player.Busy || player.Playing == HeroVideoAction.Idle, "and end on the pose");
                }

                Run(app, p, 6f);
                while (app.Team.Player(Model, app.Now)!.Busy)
                {
                    Run(app, p, 0.1f);
                }

                Tap(p, app.Team.Parts[Model]);
                Run(app, p, 0.4f);
            });

            yield return new Fixture(556, "team-3d-both", "The two Sprigs side by side in the same moment of Celebrate: the video one at the left, the 3D one at the right", (p, data) =>
            {
                DesignApp app = App(data);
                RunTo(app, p, 1.5f);
                Expect(app.Team.Player(0, app.Now)!.Play(HeroVideoAction.Joy, app.Now) && app.Team.Player(Model, app.Now)!.Play(HeroVideoAction.Joy, app.Now), "both play");
                Run(app, p, 1.05f);
                TeamPlace video = app.Team.Drawn[0], model = app.Team.Drawn[Model];
                Expect(Math.Abs(video.Y - model.Y) < 1f && Math.Abs(video.Height - model.Height) < 1f && model.X > video.X, "on one line, the same height");
            });

            yield return new Fixture(557, "team-3d-editor", "My Glade: the 3D Sprig taken off by Remove, brought back by his badge's plus, selected with his one skin; Done keeps him", (p, data) =>
            {
                DesignApp app = OpenEditor(p, data);
                Run(app, p, 0.2f);
                Tap(p, Editor(p).Badges[Model]);
                Run(app, p, 0.2f);
                Tap(p, Editor(p).Remove);
                Run(app, p, 0.4f);
                Expect(!app.Team.Editor!.Team.IsOn(Model) && app.Team.Drawn.Count == 4, "off");
                Tap(p, Editor(p).Done);
                Run(app, p, 0.5f);
                Expect(!app.Team.Saved.IsOn(Model) && !new HomeTeamSession(data).Saved.IsOn(Model), "Home without him, kept");
                Tap(p, NavTouch(p, app, NavPlace.Wardrobe));
                Run(app, p, 0.5f);
                Tap(p, Editor(p).Badges[Model]);
                Run(app, p, 0.4f);
                Expect(app.Team.Editor!.Team.IsOn(Model) && app.Team.Drawn.Count == 5 && Shows(p, PlaytestText.T("team.skin.sprig3d")), "back, with his skin card");
                Tap(p, Editor(p).Done);
                Run(app, p, 0.5f);
                Expect(new HomeTeamSession(data).Saved.IsOn(Model) && app.Team.Drawn.Count == 5, "kept on Home");
                Run(app, p, HomeTeamLook.ToastSeconds);
                Tap(p, NavTouch(p, app, NavPlace.Wardrobe));
                Run(app, p, 0.5f);
                Tap(p, Editor(p).Badges[Model]);
                Run(app, p, 0.5f);
            });
        }

        public static IEnumerable<Fixture> HomeTeamWin(ContentSet content)
        {
            yield return new Fixture(568, "team-win", "The win: a hero of the team on Home in its skin, playing its Joy once from its pose (the doc's §9)", (p, data) =>
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                app.Meta.SkipTo(11);
                app.LoadLevel(12);
                CloseDemo(app);
                Run(app, p, 0.1f);
                SolveResult win = new Solver.Solver().Solve(Session(content, 12), SolveOptions.Default);
                Play(app, p, win.Trace, win.Trace.Count);
                Settle(app, p);
                Run(app, p, 0.9f);
                int hero = app.Team.WinHero(12);
                Expect(app.Team.Saved.IsOn(hero) && p.Slots.Contains("ui.win.team"), "a hero of the team comes out");
                string skin = HomeTeamCatalog.Skin(app.Team.Saved, hero).Take;
                HeroVideoLook look = HomeTeamWinTakes.Find(skin) ?? HomeTeamTakes.Find(skin)!;
                string take = PainterBase.HeroMotionPrefix + look.Id + "-";
                string pose = PainterBase.HeroMotionPrefix + look.Pose!.Value.Name;
                Expect(p.DrawnSprites.Any(n => n.StartsWith(take, StringComparison.Ordinal) && n != pose), "playing its Joy");
                var recent = new List<int>();
                HomeTeam team = Client.UI.Design.HomeTeam.Default();
                for (int level = 1; level <= 200; level++)
                {
                    recent.Add(Client.UI.Design.HomeTeamWin.Pick(team, recent, level));
                    Expect(recent.Count < 3 || !(recent[^1] == recent[^2] && recent[^2] == recent[^3]), "never three wins running");
                }

                Expect(Enumerable.Range(0, 5).All(h => recent.Count(x => x == h) > 25), "each of five heroes of the same release comes out about as often");
            });
        }

        /// <summary>
        /// The hero card's looks side by side (<c>--team-cards</c>, the owner's word of 2026-12-17: "use another popup look, show me
        /// and I'll pick, and of the buttons"): Sprig's card on Home in each popup look A–E (rows) with each button look 1–4
        /// (columns), cropped round the card, labelled, into <c>team-cards.png</c>.
        /// </summary>
        public static void TeamCards(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "team-cards");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            RunTo(app, p, 1.5f);
            int looks = HomeTeamScreen.CardLooks.Length, buttons = HomeTeamScreen.ButtonLooks.Length;
            const float Cell = 0.5f;
            Box crop = default;
            var cells = new List<SKImage>();
            for (int look = 0; look < looks; look++)
            {
                for (int b = 0; b < buttons; b++)
                {
                    HomeTeamScreen.CardLook = look;
                    HomeTeamScreen.ButtonLook = b;
                    app.Team.Menu = 0;
                    app.Team.MenuAt = app.Now - 1f;
                    Run(app, p, Frame);
                    Box sprig = app.Team.Drawn[0].Box;
                    crop = new Box(p.Width * 0.03f, sprig.Top - (p.Width * 0.5f), p.Width * 0.97f, sprig.Top + (p.Width * 0.06f));
                    using SKImage frame = p.Snapshot();
                    cells.Add(frame.Subset(new SKRectI((int)crop.Left, (int)crop.Top, (int)crop.Right, (int)crop.Bottom)));
                }
            }

            HomeTeamScreen.CardLook = HomeTeamScreen.ChosenCardLook;
            HomeTeamScreen.ButtonLook = HomeTeamScreen.ChosenButtonLook;
            int cw = (int)(crop.Width * Cell), ch = (int)(crop.Height * Cell), gap = 14, label = 40;
            var info = new SKImageInfo((buttons * (cw + gap)) + gap + label, (looks * (ch + gap)) + gap + label);
            using var surface = SKSurface.Create(info);
            SKCanvas canvas = surface.Canvas;
            canvas.Clear(new SKColor(34, 34, 34));
            using var font = new SKFont(SKTypeface.Default, 30f);
            using var paint = new SKPaint { Color = SKColors.White, IsAntialias = true };
            for (int b = 0; b < buttons; b++)
            {
                canvas.DrawText(HomeTeamScreen.ButtonLooks[b], label + gap + (b * (cw + gap)) + (cw / 2f) - 8f, 32f, font, paint);
            }

            for (int look = 0; look < looks; look++)
            {
                canvas.DrawText(HomeTeamScreen.CardLooks[look], 8f, label + gap + (look * (ch + gap)) + (ch / 2f) + 10f, font, paint);
                for (int b = 0; b < buttons; b++)
                {
                    SKImage cell = cells[(look * buttons) + b];
                    var dest = SKRect.Create(label + gap + (b * (cw + gap)), label + gap + (look * (ch + gap)), cw, ch);
                    canvas.DrawImage(cell, dest, new SKSamplingOptions(SKCubicResampler.Mitchell));
                    using var tag = new SKPaint { Color = new SKColor(20, 20, 20, 210), IsAntialias = true };
                    canvas.DrawRoundRect(SKRect.Create(dest.Left + 6f, dest.Top + 6f, 62f, 40f), 10f, 10f, tag);
                    canvas.DrawText(HomeTeamScreen.CardLooks[look] + HomeTeamScreen.ButtonLooks[b], dest.Left + 14f, dest.Top + 37f, font, paint);
                }
            }

            foreach (SKImage cell in cells)
            {
                cell.Dispose();
            }

            using SKImage sheet = surface.Snapshot();
            using SKData png = sheet.Encode(SKEncodedImageFormat.Png, 90);
            File.WriteAllBytes(Path.Combine(folder, "team-cards.png"), png.ToArray());
        }

        /// <summary>
        /// Home's team on video (<c>--team-motion</c>, 19.5×9 at 30 frames a second, written at half size): Home resting, an idle,
        /// Sprig's card and his Special, Twig's Joy, the Looks bubble opening My Glade, Sprig and Twig swapping places, Bloom
        /// in her bouquet, her mimosa and her sun hat, Sprig as the planet keeper, Bloom removed, Done back to Home with the three gliding
        /// into place.
        /// </summary>
        public static void TeamMotion(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "team-motion");
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            ReferenceHomeRegions r = ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));
            TeamEditorRegions g() => HomeTeamLook.Regions(new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets));
            int n = 0;
            void Film(float seconds)
            {
                for (int i = 0; i < (int)Math.Round(seconds / Frame); i++)
                {
                    Run(app, p, Frame);
                    using SKImage frame = p.Snapshot();
                    using SKBitmap full = SKBitmap.FromImage(frame);
                    using SKBitmap half = full.Resize(new SKImageInfo((int)(p.Width / 2f), (int)(p.Height / 2f)), new SKSamplingOptions(SKCubicResampler.Mitchell));
                    using SKData png = half.Encode(SKEncodedImageFormat.Png, 90);
                    File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000") + ".png"), png.ToArray());
                }
            }

            CloseAll(app);
            RunTo(app, p, 1.5f);
            Film(5.5f);
            Tap(p, app.Team.Parts[0]);
            Film(1.2f);
            Tap(p, app.Team.Parts[0]);
            app.Team.Player(0, app.Now)!.Play(HeroVideoAction.Special, app.Now);
            Film(5.2f);
            app.Team.Player(2, app.Now)!.Play(HeroVideoAction.Joy, app.Now);
            Film(3.4f);
            Tap(p, NavTouch(p, app, NavPlace.Wardrobe));
            Film(1.6f);
            Tap(p, g().Swap);
            Film(1.4f);
            Box twig = app.Team.Drawn[2].Box;
            Tap(p, new Box(twig.Right - (twig.Width * 0.3f), twig.Top + (twig.Height * 0.3f), twig.Right - (twig.Width * 0.2f), twig.Top + (twig.Height * 0.4f)));
            Film(1.6f);
            Tap(p, g().Badges[1]);
            Film(1.2f);
            Tap(p, HomeTeamLook.Cards(g().Cards, 6, g().K)[1]);
            Film(1.4f);
            Tap(p, HomeTeamLook.Cards(g().Cards, 6, g().K)[3]);
            Film(1.4f);
            Tap(p, HomeTeamLook.Cards(g().Cards, 6, g().K)[5]);
            Film(1.4f);
            Tap(p, g().Badges[0]);
            Film(0.8f);
            Tap(p, HomeTeamLook.Cards(g().Cards, 5, g().K)[3]);
            Film(1.4f);
            Tap(p, g().Badges[1]);
            Film(0.6f);
            Tap(p, g().Remove);
            Film(1.8f);
            Tap(p, g().Done);
            Film(2.5f);
        }
    }
}
