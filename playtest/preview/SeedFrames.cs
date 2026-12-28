using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Rounds;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// Bloom's seed in the game (spec 006 FR-074; the owner's look A of 2026-12-28, «Берём росток и грядки»; frames 920–928). The wave
    /// L451–L500 is not built yet, so the frames play a dev level made here: Level 417's picture shown as "Level 451", its second
    /// column's first pod with a sprout whose new pod goes to the first column or the third. Every frame is the game's own screen,
    /// played by the rules.
    /// </summary>
    public static partial class Fixtures
    {
        internal const int SeedParent = 1;

        private const int SeedLeft = 0, SeedRight = 2, SeedCount = 24;

        /// <summary>The dev level: columns 1 and 3 on beds, the sprout on the second column's first pod.</summary>
        internal static RoundLevel SeedLevel(RoundContentSet rounds, int number = 451)
        {
            RoundLevel src = rounds.GetLevel(417);
            (char, int)[][] tray =
            {
                new[] { ('Y', 32), ('K', 40), ('A', 48) },
                new[] { ('E', 20), ('M', 36), ('C', 40) },
                new[] { ('G', 42), ('R', 30), ('E', 50) },
                new[] { ('E', 44), ('P', 50), ('G', 46) },
            };
            return ChannelShutterMock.Copy(src, number, ChannelShutterMock.RowsTop(src), src.Entries, tray, null, new RoundIntroduction(RoundIntroCards.Seed, number == 453), new[] { "seed" },
                new[] { (SeedParent, 'P', SeedCount, SeedLeft, SeedRight) });
        }

        /// <summary>The same with two seeds that share the third column: the fourth column's first pod carries the other.</summary>
        internal static RoundLevel TwoSeedsLevel(RoundContentSet rounds)
        {
            RoundLevel src = rounds.GetLevel(417);
            (char, int)[][] tray =
            {
                new[] { ('Y', 32), ('K', 40), ('A', 48) },
                new[] { ('E', 20), ('M', 36), ('C', 40) },
                new[] { ('G', 42), ('R', 30), ('E', 50) },
                new[] { ('E', 24), ('P', 50), ('G', 46) },
            };
            return ChannelShutterMock.Copy(src, 461, ChannelShutterMock.RowsTop(src), src.Entries, tray, null, null, new[] { "seed" },
                new[] { (SeedParent, 'P', SeedCount, SeedLeft, SeedRight), (3, 'R', 12, SeedParent, SeedRight) });
        }

        private static RoundLevelScreen OpenSeed(DesignApp app, RoundLevel level, bool intro)
        {
            app.Meta.Save.Progression.HighestCompletedLevel = level.Number - 1;
            var s = new RoundLevelScreen(app, level.Number, level, null);
            app.ShowRound(s);
            s.SkipGuide();
            if (s.Intro != null && !intro)
            {
                s.CloseIntro();
            }

            return s;
        }

        /// <summary>The dev level's screen in a fresh app of its own, its card closed (<see cref="SeedLoadingCheck"/>).</summary>
        internal static RoundLevelScreen OpenSeedLevel(string root, string folder)
        {
            RoundContentSet rounds = PublishedRounds(root);
            DesignApp app = SeedApp(folder, rounds);
            while (app.Overlays.Count > 0)
            {
                app.CloseOverlay();
            }

            return OpenSeed(app, SeedLevel(rounds), false);
        }

        private static DesignApp SeedApp(string data, RoundContentSet rounds) =>
            new DesignApp(data, new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>()), new Silence(), false, rounds: rounds);

        // The middle of a bed, below its top pod: any place of it plants.
        private static void TapBed(SkiaPainter p, RoundLevelScreen s, int side)
        {
            int seed = s.Animator.ChoosingSeed;
            Expect(seed >= 0, "a seed waits to be planted");
            Box bed = RoundPainter.SeedBed(s, seed, side);
            p.Dispatch(bed.CenterX, Motion.Mix(bed.Top, bed.Bottom, 0.7f));
        }

        /// <summary><c>--seed-motion</c>: the dev level filmed from its pod's tap to the new pod's first tap.</summary>
        internal static void SeedFilm(string root, string folder)
        {
            RoundLevelScreen? s = null;
            using var film = new Film(folder, "seed", (data, p) =>
            {
                RoundContentSet rounds = PublishedRounds(root);
                DesignApp app = SeedApp(data, rounds);
                s = OpenSeed(app, SeedLevel(rounds), false);
                return app;
            });
            RoundAnimator a = s!.Animator;
            film.Until(0.6f);
            film.Shoot(0.8f);
            TapColumn(s, SeedParent);
            film.Shoot(0.6f);
            TapColumn(s, 3);
            for (int part = 0; part < 200 && a.ChoosingSeed < 0; part++)
            {
                film.Shoot(0.1f);
            }

            film.Shoot(1.6f);
            TapBed(film.P, s, 0);
            film.Shoot(1.4f);
            s.Tap(s.Round.Seeds[0].Child);
            film.Shoot(1.6f);
        }

        public static IEnumerable<Fixture> Seeds(string root)
        {
            RoundContentSet? rounds = null;
            RoundContentSet Rounds() => rounds ??= PublishedRounds(root);

            (DesignApp App, RoundLevelScreen Screen) Open(SkiaPainter p, string data, RoundLevel level, bool intro = false)
            {
                DesignApp app = SeedApp(data, Rounds());
                RoundLevelScreen s = OpenSeed(app, level, intro);
                Run(app, p, 0.1f);
                return (app, s);
            }

            void Until(DesignApp app, SkiaPainter p, Func<bool> done)
            {
                for (int step = 0; step < 4000 && !done(); step++)
                {
                    Run(app, p, Frame);
                }

                Expect(done(), "the level came to the moment");
            }

            // To the moment the rules wait for the player.
            void Choose(DesignApp app, SkiaPainter p, RoundLevelScreen s, float since)
            {
                TapColumn(s, SeedParent);
                Until(app, p, () => s.Animator.ChoosingSeed == 0);
                Run(app, p, since);
            }

            string number = SeedCount.ToString(CultureInfo.InvariantCulture);
            yield return new Fixture(920, "seed-start", "Bloom's seed: the sprout on its pod, its new pod's colour and number shown, its two columns on green beds (spec 006 FR-074)", (p, data) =>
            {
                RoundLevel level = SeedLevel(Rounds());
                List<string> wrong = RoundLevelValidator.Validate(level);
                Expect(wrong.Count == 0, "the dev level keeps the rules: " + string.Join("; ", wrong));
                (DesignApp app, RoundLevelScreen s) = Open(p, data, level);
                Run(app, p, 0.6f);
                Expect(p.Slots.Contains(SeedLook.Slot), "the seed is drawn");
                Expect(Shows(p, number), "it shows the new pod's number");
                Expect(s.Animator.ChoosingSeed < 0 && !s.Animator.Busy, "nothing to plant yet");
            });

            yield return new Fixture(921, "seed-hop", "Bloom's seed: its pod's last Bloomlings set off, the sprout hops up to Bloom (spec 006 FR-074)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, SeedLevel(Rounds()));
                TapColumn(s, SeedParent);
                Until(app, p, () => s.Animator.SecondsSince(s.Animator.SeedFreedAt(0)) >= SeedLook.HopSeconds * 0.5f);
                Expect(!s.Play.Timeline.Choosing, "its pod's work is not done yet");
                Expect(p.Slots.Contains(SeedLook.Slot), "it is on its way");
            });

            yield return new Fixture(922, "seed-choice", "Bloom's seed: the game waits, the new pod grown in Bloom's hands and pale on both beds (spec 006 FR-074)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, SeedLevel(Rounds()));
                Choose(app, p, s, 1.2f);
                long clock = s.Play.Timeline.Now;
                Run(app, p, 0.5f);
                Expect(s.Play.Timeline.Now == clock, "the rules' clock stands while the player chooses");
                Expect(p.Texts.Count(t => t.Text == number) >= 3, "the number shows in her hands and on both beds");
                foreach (int other in new[] { SeedLeft, 3 })
                {
                    int pod = s.Round.Tray[other][0];
                    Expect(s.Play.Check(RoundAction.Tap(pod)) == RoundRefusal.PlantFirst, "no pod is taken before it is planted");
                }
            });

            yield return new Fixture(923, "seed-refused", "Bloom's seed: a tap on another pod while it waits only says what to do (spec 006 FR-074)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, SeedLevel(Rounds()));
                Choose(app, p, s, 1.0f);
                Box pod = s.PodBoxes[s.Round.Tray[3][0]]!.Value;
                Tap(p, pod);
                Run(app, p, 0.4f);
                Expect(Shows(p, PlaytestText.T("round.plant_first")), "it says what to do");
                Expect(s.Animator.ChoosingSeed == 0, "the choice is still open");
            });

            yield return new Fixture(924, "seed-flight", "Bloom's seed: planted on the right bed, on its way over, the left column closing up (spec 006 FR-074)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, SeedLevel(Rounds()));
                Choose(app, p, s, 1.0f);
                TapBed(p, s, 1);
                Expect(!s.Play.Timeline.Choosing && s.Play.Timeline.State.Front![SeedRight].Contains(s.Round.Seeds[0].Child), "the rules put it on top of the right column");
                Until(app, p, () => s.Animator.SecondsSince(s.Animator.SeedPlantedAt(0)) >= SeedLook.FlySeconds * 0.55f);
            });

            yield return new Fixture(925, "seed-landed", "Bloom's seed: landed on the left bed with a few leaves, Bloom going down (spec 006 FR-074)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, SeedLevel(Rounds()));
                Choose(app, p, s, 1.0f);
                TapBed(p, s, 0);
                Until(app, p, () => s.Animator.SecondsSince(s.Animator.SeedPlantedAt(0)) >= SeedLook.FlySeconds + (SeedLook.SettleSeconds * 0.35f));
            });

            yield return new Fixture(926, "seed-planted", "Bloom's seed: the new pod an ordinary one on top of its column, the beds gone (spec 006 FR-074)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, SeedLevel(Rounds()));
                Choose(app, p, s, 1.0f);
                TapBed(p, s, 0);
                Run(app, p, 1.6f);
                p.Slots.Remove(SeedLook.Slot);
                Run(app, p, Frame);
                Expect(!p.Slots.Contains(SeedLook.Slot), "nothing of the seed is drawn any more");
                Box pod = s.PodBoxes[s.Round.Seeds[0].Child]!.Value;
                Tap(p, pod);
                Run(app, p, Frame);
                Expect(!s.Play.Timeline.State.Front![SeedLeft].Contains(s.Round.Seeds[0].Child), "a tap takes it as any other");
            });

            yield return new Fixture(927, "seed-two", "Bloom's seed: two at once, one in her hands, the other waiting beside her (spec 006 FR-074)", (p, data) =>
            {
                RoundLevel level = TwoSeedsLevel(Rounds());
                List<string> wrong = RoundLevelValidator.Validate(level);
                Expect(wrong.Count == 0, "the dev level keeps the rules: " + string.Join("; ", wrong));
                (DesignApp app, RoundLevelScreen s) = Open(p, data, level);
                TapColumn(s, SeedParent);
                TapColumn(s, 3);
                Until(app, p, () => s.Animator.ChoosingSeed == 0 && s.Animator.SecondsSince(s.Animator.SeedFreedAt(1)) > 0.8f);
                Run(app, p, 1.0f);
            });

            yield return new Fixture(928, "seed-intro", "Bloom's seed: its introduction card on its first level (L451; spec 006 FR-074)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, SeedLevel(Rounds()), intro: true);
                Expect(s.Intro != null && s.Intro.Picture == RoundIntroPicture.Seed, "the seed's card opens on its first level");
                Run(app, p, RoundIntroSeed.ChooseAt + 1.0f);
                Expect(Shows(p, PlaytestText.T("round.intro.seed.title")), "the card shows its title");
            });

            yield return new Fixture(929, "seed-reminder", "Bloom's seed: its reminder card on its second level (L453; spec 006 FR-074)", (p, data) =>
            {
                (DesignApp app, RoundLevelScreen s) = Open(p, data, SeedLevel(Rounds(), 453), intro: true);
                Expect(s.Intro != null && s.Intro.Kind == RoundIntroKind.Reminder && s.Intro.Picture == RoundIntroPicture.Seed, "the reminder card opens on its second level");
                Run(app, p, 0.4f);
                Expect(Shows(p, PlaytestText.T("round.intro.seed.title")), "the card shows its title");
            });
        }
    }
}
