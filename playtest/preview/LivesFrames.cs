using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.Lives;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Rounds;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The lives (the owner's word and hearts of 2026-12-20; frames 770–774): Home's lives pill beside the coins', full; three
    /// lives with the time to the next; a round left in its middle from the pause card (a life lost, his broken heart falling on
    /// Home; a round left before its first tap and a restart cost none); Play with no life left (the "Out of lives" card); and a
    /// life come back after 25 minutes.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> LivesFrames(string root)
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

            DesignApp Launch(SkiaPainter p, string data)
            {
                var empty = new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>());
                var app = new DesignApp(data, empty, new Silence(), false, rounds: Rounds());
                app.Meta.Save.Progression.HighestCompletedLevel = Math.Max(app.Meta.Save.Progression.HighestCompletedLevel, 30);
                CloseAll(app);
                app.GoHome();
                Run(app, p, 3f);
                return app;
            }

            void ExpectPill(DesignApp app, SkiaPainter p, int count, string text)
            {
                p.Slots.Clear();
                p.Texts.Clear();
                Run(app, p, 0.05f);
                Expect(p.Slots.Contains("ui.home.lives") && p.Slots.Contains("ui.lives.heart"), "the lives' pill with his heart");
                Expect(Shows(p, count.ToString(System.Globalization.CultureInfo.InvariantCulture)), "the count on the heart: " + count);
                Expect(Shows(p, text), "the pill says " + text);
            }

            void TapText(SkiaPainter p, string text)
            {
                (Box Box, string Text) at = p.Texts.LastOrDefault(t => t.Text == text);
                Expect(at.Text == text, "\"" + text + "\" on the screen");
                Tap(p, at.Box);
            }

            RoundLevelScreen Play(DesignApp app, SkiaPainter p, int taps)
            {
                app.LoadLevel(31);
                RoundLevelScreen s = app.Round!;
                s.SkipGuide();
                s.CloseIntro();
                Run(app, p, 1f);
                if (taps > 0)
                {
                    RoundProof proof = RoundJson.ReadProof(File.ReadAllText(Path.Combine(root, "content", "game", "rounds", "proofs", "L0031.json")));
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

                    RoundPlayPreview.PlayUntil(s, proof, Step, () => s.Play.Inputs.Count >= taps);
                }

                return s;
            }

            void LeaveByPause(DesignApp app, SkiaPainter p)
            {
                app.OpenOverlay(Overlay.Pause);
                p.Texts.Clear();
                Run(app, p, 0.6f);
                TapText(p, PlaytestText.T("pause.home"));
                Run(app, p, Frame);
            }

            yield return new Fixture(770, "lives-full", "Home with every life: the lives' pill at the coins' left, his heart with 5 on it, Full", (p, data) =>
            {
                DesignApp app = Launch(p, data);
                ExpectPill(app, p, Lives.Max, PlaytestText.T("lives.full"));
            });

            yield return new Fixture(771, "lives-three", "Home with three lives, the next one coming back in 12:00 (13 minutes after the last was lost)", (p, data) =>
            {
                DesignApp app = Launch(p, data);
                app.Lives.Set(app.LocalNow, 3, TimeSpan.FromMinutes(13));
                ExpectPill(app, p, 3, Lives.Clock(app.Lives.State.NextIn(app.LocalNow.ToUniversalTime())!.Value));
                Expect(app.Lives.State.NextIn(app.LocalNow.ToUniversalTime())!.Value.TotalMinutes is > 11.9 and <= 12.0, "12 minutes to the next life");
            });

            yield return new Fixture(772, "lives-lost", "L31 left before a tap (no life lost), then restarted after taps (none lost), then left from the pause card's Home after taps: a life lost, Home 0.5 s later with his broken heart popping under the pill's, −1, 4 lives and 25:00", (p, data) =>
            {
                DesignApp app = Launch(p, data);
                Play(app, p, 0);
                Expect(!app.InMidRound, "before the first tap the round is not in its middle");
                LeaveByPause(app, p);
                Expect(app.Screen == Screen.Home && app.Lives.Count(app.LocalNow) == Lives.Max, "left before a tap: Home, every life kept");

                RoundLevelScreen s = Play(app, p, 3);
                Expect(app.InMidRound, "after taps the round is in its middle");
                s.Restart();
                Run(app, p, 0.3f);
                Expect(app.Lives.Count(app.LocalNow) == Lives.Max, "a restart costs no life");

                Play(app, p, 3);
                LeaveByPause(app, p);
                Expect(app.Screen == Screen.Home && app.Lives.Count(app.LocalNow) == Lives.Max - 1, "left in its middle: Home, a life lost");
                Expect(LivesUi.Moving(app), "the broken heart showing");
                p.Slots.Clear();
                p.Texts.Clear();
                Run(app, p, 0.5f);
                Expect(p.Slots.Contains("ui.lives.lost") && Shows(p, PlaytestText.T("lives.lost")), "his broken heart with −1");
                Expect(Shows(p, "4"), "4 on the heart");
            });

            yield return new Fixture(773, "lives-none", "No life left (the last lost 3 minutes ago): Level N tapped on Home, the Out of lives card with his broken heart, Next life in 22:00, the note and OK", (p, data) =>
            {
                DesignApp app = Launch(p, data);
                app.Lives.Set(app.LocalNow, 0, TimeSpan.FromMinutes(3));
                p.Texts.Clear();
                Run(app, p, 0.1f);
                app.StartLevel();
                Expect(app.IsOpen(Overlay.NoLives) && app.Screen == Screen.Home, "no level: the card on Home");
                p.Slots.Clear();
                p.Texts.Clear();
                Run(app, p, 0.6f);
                Expect(p.Slots.Contains("ui.lives.none") && Shows(p, PlaytestText.T("lives.none.title")), "Out of lives");
                Expect(Shows(p, PlaytestText.F("lives.none.next", "22:00")), "the time to the next life");
                Expect(Shows(p, PlaytestText.F("lives.none.note", Lives.RegenMinutes)), "the note");
                Expect(Shows(p, PlaytestText.T("common.ok")), "OK");
            });

            yield return new Fixture(774, "lives-back", "A life come back: none left 26 minutes ago, now one life with the next in 24:00, and Level N starts the level", (p, data) =>
            {
                DesignApp app = Launch(p, data);
                app.Lives.Set(app.LocalNow, 0, TimeSpan.FromMinutes(26));
                ExpectPill(app, p, 1, "24:00");
                app.StartLevel();
                Expect(!app.IsOpen(Overlay.NoLives), "a life there: no card");
                app.GoHome();
                ExpectPill(app, p, 1, "24:00");
            });
        }
    }
}
