using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The passage between two of Twig's tables (the owner's word of 2026-12-23, "a custom passage for each mini-game", his choice "3", the target;
    /// frames 453–457): the won reward in its checkpoint and the table going down, the target read with five rewards before two
    /// tables, its burst with the next table's things falling in, the chest before the last table, and the first shot at once. That the game
    /// goes on once, what takes taps, the sounds and the bar are checked in frame 372. <c>--slingshot-passage</c> films it.
    /// </summary>
    public static partial class Fixtures
    {
        private static IEnumerable<Fixture> SlingshotPassages(ContentSet content)
        {
            // The page on table <stage> (from 0) with other data's checkpoints or the game's own, at rest.
            DesignApp Open(SkiaPainter p, string data, int stage, SlingshotPhysicsCheckpoints? checkpoints = null)
            {
                DesignApp app = SlingshotPage(content, p, data);
                app.SlingshotPhysics.Show(stage);
                app.SlingshotPhysics.Checkpoints = checkpoints ?? app.SlingshotPhysics.Checkpoints;
                Run(app, p, 1f);
                return app;
            }

            static string Count(SlingshotStage reward) => SlingshotPhysicsScreen.CountText(reward);

            yield return new Fixture(453, "slingshot-passage-reward", "The passage between two tables (the owner's word of 2026-12-23), its first motion: the booster the second table won just landed in its checkpoint, which takes its check beside the first one's, \"Stage 3/6\" turning over, and the empty table starting down behind the tall grass grown at its foot, as wide as its top", (p, data) =>
            {
                DesignApp app = Open(p, data, 1);
                SlingshotPhysicsSession s = app.SlingshotPhysics;
                ShootEmpty(app, p);
                SlingshotPassageTimes times = s.PassageTimes;
                SlingshotStage won = s.Checkpoints.All[1].Reward;
                p.Slots.Clear();
                ToSlingshotPassage(app, p, times.LeapAt + 0.06f);
                Expect(p.Slots.Contains("ui.minigame.slingshot.passage") && p.Slots.Contains("ui.minigame.slingshot.passage.reward") && !p.Slots.Contains("ui.minigame.slingshot.passage.target"), "the reward in the air, no target yet");
                Expect(p.Texts.Count(t => t.Text == Count(won)) >= 2, "its count beside it and on the bar still");
                Expect(p.Slots.Contains("ui.check.round"), "the first checkpoint keeps its check");
                p.Slots.Clear();
                ToSlingshotPassage(app, p, times.FallAt - 0.002f);
                Expect(s.Game.Stage == 1 && !ShowsWords(p, PlaytestText.F("minigame.slingshot.table", 3)), "the second table still, no number yet");
            });

            yield return new Fixture(454, "slingshot-passage-target", "The target hanging on its ropes, read, with several rewards (the owner's word of 2026-12-23: rewards, how many a table gives and the tables can be changed freely), a made-up list: \"Table 3\" on the owner's flowered plank, \"Next rewards\" over 1000 coins, Bloom Burst ×10, a Coin Rush of 120 minutes, the chest and Return in two rows; the two stands coming up behind it", (p, data) =>
            {
                SlingshotStage coins = SlingshotStage.Of(SlingshotRewardKind.Coins, 1000), burst = SlingshotStage.Of(SlingshotRewardKind.Booster, 10, "bloom_burst"), rush = SlingshotStage.Of(SlingshotRewardKind.CoinRush, 120), chest = SlingshotStage.Of(SlingshotRewardKind.Chest, 0), back = SlingshotStage.Of(SlingshotRewardKind.Booster, 2, "return");
                SlingshotStage[] five = { coins, burst, rush, chest, back }, two = { SlingshotStage.Of(SlingshotRewardKind.Coins, 500), SlingshotStage.Of(SlingshotRewardKind.Booster, 3, "shuffle") };
                DesignApp app = Open(p, data, 1, TablesGive(two, two, five));
                SlingshotPhysicsSession s = app.SlingshotPhysics;
                ShootEmpty(app, p);
                SlingshotPassageTimes times = s.PassageTimes;
                Expect(times.Won == 2 && times.LandAt > times.FirstLandAt, "the two won rewards land one after the other");
                int Times(SlingshotStage reward) => p.Texts.Count(t => t.Text == Count(reward));
                string more = PlaytestText.F("minigame.reward.more", 1);
                ToSlingshotPassage(app, p, times.LeapAt + 0.06f);
                Expect(Times(two[0]) == 2 && Times(two[1]) == 1 && Shows(p, more), "the first on its way, its count on the bar still, the second waiting, one more on the bar");
                ToSlingshotPassage(app, p, times.FirstLandAt - 0.02f);
                Expect(Times(two[0]) == 1, "no count on the first one as it comes to the bar");
                ToSlingshotPassage(app, p, times.LandAt + 0.03f);
                Expect(Times(two[0]) == 0 && Times(two[1]) == 0, "both landed, the count gone from the bar");
                ToSlingshotPassage(app, p, times.ReadableAt);

                // One to five on the middle board, each count inside it; the frame shows five.
                float at = times.ReadableAt + 0.02f, u = p.U(1f);
                foreach (int count in new[] { 1, 2, 3, 4, 5 })
                {
                    s.Checkpoints = TablesGive(two, two, five.Take(count).ToArray());
                    p.Slots.Clear();
                    ToSlingshotPassage(app, p, at += 0.07f);
                    SlingshotRegions r = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), u);
                    var scene = new SlingshotPassageScene(r, p.Width, u, 0f, 0f, 1f, (0f, 0f, 1f));
                    Box bed = Box.FromCenter(scene.X, scene.Y, 2f * SlingshotPassageSheet.Bed * scene.K, 2f * SlingshotPassageSheet.Bed * scene.K);
                    var counts = p.Texts.Where(t => five.Any(f => f != chest && t.Text == Count(f)) && t.Box.Within(bed)).ToArray();
                    Expect(counts.Length == (count < 4 ? count : count - 1) && p.Slots.Contains("ui.minigame.slingshot.passage.target"), count + " rewards on the board, " + counts.Length + " counts inside it");
                }

                Expect(ShowsWords(p, PlaytestText.F("minigame.slingshot.table", 3)) && ShowsWords(p, PlaytestText.T("minigame.passage.next_rewards")), "the next table's number, Next rewards");
                foreach (string name in SlingshotPhysicsScreen.PassagePictures)
                {
                    int i = Array.IndexOf(SlingshotPhysicsScreen.PassagePictures, name);
                    Expect(p.SpriteSize(name) == SlingshotPassageSheet.Sizes[i], name + " in its own size");
                }
            });

            yield return new Fixture(455, "slingshot-passage-burst", "Twig's acorn has struck the eye: the target bursting into boards thrown aside and down, its plank springing up on the ropes, the acorn bouncing off, while the two stands behind it wait for their first things", (p, data) =>
            {
                DesignApp app = Open(p, data, 1);
                SlingshotPhysicsSession s = app.SlingshotPhysics;
                ShootEmpty(app, p);
                SlingshotPassageTimes times = s.PassageTimes;
                int acorns = s.Game.Acorns;
                ToSlingshotPassage(app, p, times.BurstAt + 0.02f);
                p.Slots.Clear();
                ToSlingshotPassage(app, p, times.BurstAt + 0.05f);
                Expect(p.Slots.Contains("ui.minigame.slingshot.passage.burst") && !p.Slots.Contains("ui.minigame.slingshot.passage.target"), "the target's pieces, the target gone");
                Expect(s.Game.Stage == 2 && s.Game.Acorns == acorns && s.Game.Shots.Count == 0, "the third table on, the shot cost no acorn");
            });

            yield return new Fixture(456, "slingshot-passage-chest", "The passage into the last table: \"Table 6\", the closed chest as the next reward on the target, the castle's table coming up behind it", (p, data) =>
            {
                int last = PhysicsItems.Stages.Count - 1;
                DesignApp app = Open(p, data, last - 1);
                SlingshotPhysicsSession s = app.SlingshotPhysics;
                ShootEmpty(app, p);
                ToSlingshotPassage(app, p, s.PassageTimes.ReadableAt + 0.16f);
                p.Slots.Clear();
                ToSlingshotPassage(app, p, s.PassageTimes.ReadableAt + 0.18f);
                Expect(ShowsWords(p, PlaytestText.F("minigame.slingshot.table", last + 1)), "the last table's number");
                string chest = PainterBase.DecorPrefix + OwnerPictures.TreasureChest(TreasureChestTier.Medium, open: false);
                Expect(p.HasSprite(chest) == p.DrawnSprites.Contains(chest), "the closed chest when the build carries it");
            });

            yield return new Fixture(458, "slingshot-passage-eye", "The two next rewards off the target and on their way up to their checkpoint on the bar, one after the other, and only then its middle board turning over to the eye, its wooden edge and its shadow on the planks in sight: nobody thinks Twig shoots at the prize", (p, data) =>
            {
                SlingshotStage[] two = { SlingshotStage.Of(SlingshotRewardKind.Coins, 500), SlingshotStage.Of(SlingshotRewardKind.Booster, 3, "shuffle") };
                DesignApp app = Open(p, data, 0, TablesGive(two, two));
                SlingshotPhysicsSession s = app.SlingshotPhysics;
                ShootEmpty(app, p);
                SlingshotPassageTimes times = s.PassageTimes;
                ToSlingshotPassage(app, p, times.LiftAt + 0.05f);
                Expect(ShowsWords(p, PlaytestText.T("minigame.passage.next_rewards")) && p.Texts.Count(t => t.Text == Count(two[1])) == 1, "both lifted off the board, its words still there");
                p.Slots.Clear();
                ToSlingshotPassage(app, p, times.FlipAt + 0.056f);
                Expect(p.Slots.Contains("ui.minigame.slingshot.passage.reward") && p.Slots.Contains("ui.minigame.slingshot.passage.target"), "the last reward in the air, the board turning");
                Expect(times.DrawAt > times.FlipAt && times.ReleaseAt - times.DrawAt >= 0.3f, "the eye open 0.3 s before the acorn flies");
            });

            yield return new Fixture(459, "slingshot-passage-blow", "Twig's acorn on the eye: the target knocked back from its upper edge and swinging aside on its ropes, split from the middle of the yellow along a jagged line that veers aside, a moment before it bursts", (p, data) =>
            {
                DesignApp app = Open(p, data, 2);
                SlingshotPhysicsSession s = app.SlingshotPhysics;
                ShootEmpty(app, p);
                p.Slots.Clear();
                ToSlingshotPassage(app, p, s.PassageTimes.BurstAt - 0.012f);
                Expect(p.Slots.Contains("ui.minigame.slingshot.passage.target") && !p.Slots.Contains("ui.minigame.slingshot.passage.burst"), "still whole");
            });

            yield return new Fixture(457, "slingshot-passage-open", "The next table on, its last things just landed: a tap winds Twig up at once, the ring on the thing it aims at, \"Stage 2/6\" over the bar", (p, data) =>
            {
                DesignApp app = Open(p, data, 0);
                SlingshotPhysicsSession s = app.SlingshotPhysics;
                ShootEmpty(app, p);
                SlingshotRegions r = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
                SlingshotPassageTimes times = s.PassageTimes;
                ToSlingshotPassage(app, p, times.TapsAt - 0.02f);
                (float u, float v) = SlingshotPhysicsBot.Simple(s.Game);
                (float x, float y) = SlingshotPhysicsLook.ToScreen(r, u, v);
                Tap(p, Box.FromCenter(x, y, 2f, 2f));
                Expect(!s.WindUp.Winding, "no tap a moment before the table stands");
                int acorns = s.Game.Acorns;
                ToSlingshotPassage(app, p, times.TapsAt + 0.001f);
                Tap(p, Box.FromCenter(x, y, 2f, 2f));
                Expect(s.WindUp.Winding, "the first tap winds Twig up at once");
                p.Slots.Clear();
                ToSlingshotPassage(app, p, times.TapsAt + 0.14f);
                Expect(s.Passage(app.Now) != null && Shows(p, SlingshotPhysicsScreen.StageText(1, s.Checkpoints.Count)), "the last loads still settling, Stage 2/6");
                for (int i = 0; i < 60 && s.Game.Shots.Count == 0; i++)
                {
                    ToSlingshotPassage(app, p, app.Now - s.PassageAt - SlingshotPassage.Hold + (1f / 60f));
                }

                Expect(s.Game.Acorns == acorns - 1 && s.Passage(app.Now) == null, "the acorn leaves, and the page is the table's again");
                p.Slots.Clear();
                Run(app, p, 0.05f);
            });
        }

        /// <summary>The slingshot's page opened over Home, its first table on.</summary>
        internal static DesignApp SlingshotPage(ContentSet content, SkiaPainter p, string data)
        {
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(app);
            RunTo(app, p, 1.5f);
            app.OpenSlingshotPhysics();
            return app;
        }

        /// <summary>Runs the slingshot's page at 60 frames a second until its passage's clock (<see cref="SlingshotPassageTimes"/>) stands at <paramref name="at"/>.</summary>
        private static void ToSlingshotPassage(DesignApp app, SkiaPainter p, float at)
        {
            SlingshotPhysicsSession s = app.SlingshotPhysics;
            for (int i = 0; i < 600 && app.Now - s.PassageAt - SlingshotPassage.Hold < at - 0.0005f; i++)
            {
                float step = Math.Min(1f / 60f, Math.Max(0.001f, s.PassageAt + SlingshotPassage.Hold + at - app.Now));
                p.Now += step;
                p.BeginFrame();
                app.Draw(p, step);
            }
        }

        /// <summary>The target's words, laid one by one.</summary>
        private static bool ShowsWords(SkiaPainter p, string text) => text.Split(' ').All(word => Shows(p, word));

        /// <summary>Empties a page's table without the page, everything landed long ago on its clock.</summary>
        internal static void EmptyTable(SlingshotPhysicsSession s)
        {
            for (int shots = 0; shots < 80 && !s.Game.StageCleared; shots++)
            {
                if (s.Game.Items.Count > 0)
                {
                    s.Game.AddAcorns(1);
                    (float u, float v) = SlingshotPhysicsBot.Simple(s.Game);
                    s.Game.FireAt(u, v);
                }

                s.Game.RunShot();
            }

            for (int i = 0; i < 400 && (s.Game.Busy || s.Game.Falling || s.Game.Time - s.LastBreakAt < SlingshotPhysicsLook.ClearedDelay); i++)
            {
                s.Game.Advance(1f / 60f);
            }

            Expect(s.Game.StageCleared, "the simple bot clears the table within 80 acorns");
        }

        /// <summary>The slingshot bar's touch target (MiniGameStagesCard.BarHit): its plaque with it.</summary>
        private static Box SlingshotBarTap(SkiaPainter p, SlingshotRegions r) => new Box(r.Bar.Left, r.Bar.Top - (ProgressBarLook.PlaqueRise * r.Bar.Height), r.Bar.Right, Math.Min(r.Bar.Bottom, Kit.Touch(p, r.Test).Top));

        private static bool Takes(SkiaPainter p, Box box) => p.Hits.Any(h => Math.Abs(h.Box.CenterX - box.CenterX) < 1f && Math.Abs(h.Box.CenterY - box.CenterY) < 1f && Math.Abs(h.Box.Width - box.Width) < 1f);
    }
}
