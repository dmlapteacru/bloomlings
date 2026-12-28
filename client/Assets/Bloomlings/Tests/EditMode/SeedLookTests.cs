using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Rounds;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Bloom's seed as both builds show it (rules 17 §8 «Bloom Семечко», spec 006 FR-074; the owner's look A of 2026-12-28): the sprout
    /// goes with its pod until that pod leaves its place, the beds stand from the start, while the planting is open the rules' clock and
    /// the walkers stand still and both columns make room, the planted pod is drawn by the seed until it has settled and by its
    /// column after, two seeds go one after the other, a restore shows the same, and everything is a list of still pictures only moved,
    /// turned, scaled and faded.
    /// </summary>
    public class SeedLookTests
    {
        private static readonly string[] RowsTop =
        {
            "#############",
            "#GGGGGGGGGGG#",
            "#RRRRRRRRRRR#",
            "#BBBBBBBBBBB#",
            "#PPPPPPPPPPP#",
            "#CCCCCCCCCCC#",
            "#...........#",
            "######.######",
        };

        private const double Frame = 1.0 / 60.0;

        private static RoundLevel Level(RoundPod[] pods, int[][] tray, params RoundSeed[] seeds) =>
            new RoundLevel(1, RowsTop[0].Length, RowsTop.Length, RowsTop.Reverse().ToArray(), pods, tray, new[] { 6 }, mechanics: new[] { "seed" }, seeds: seeds);

        /// <summary>The first column's C carries P 11 for the second column (R) or the third (B, G).</summary>
        private static RoundLevel One() => Level(
            new[] { new RoundPod('C', 11), new RoundPod('R', 11), new RoundPod('B', 11), new RoundPod('G', 11), new RoundPod('P', 11) },
            new[] { new[] { 0 }, new[] { 1 }, new[] { 2, 3 } }, new RoundSeed(0, 4, new[] { 1, 2 }));

        /// <summary>Two C pods carry P 11 and R 11, both for the first column (B) or the second (G).</summary>
        private static RoundLevel Two() => Level(
            new[] { new RoundPod('C', 5), new RoundPod('C', 6), new RoundPod('B', 11), new RoundPod('G', 11), new RoundPod('P', 11), new RoundPod('R', 11) },
            new[] { new[] { 0, 2 }, new[] { 1, 3 } }, new RoundSeed(0, 4, new[] { 0, 1 }), new RoundSeed(1, 5, new[] { 0, 1 }));

        private static ReferenceGameplayRegions Regions(RoundLevel level) =>
            ScreenLayout.RoundGameplay(1080f, 2340f, new Insets(0f, 80f, 0f, 40f), level.Tray.Count, RoundRules.Capacity, true, false);

        private static void Until(RoundPlay play, Func<bool> done, Action? each = null)
        {
            for (int k = 0; k < 100_000 && !done(); k++)
            {
                play.Advance(Frame, 1);
                each?.Invoke();
            }

            Assert.That(done(), Is.True);
        }

        [Test]
        public void TheSproutGoesWithItsPod_ThePlantingStopsTheClock_AndThePlantedPodStandsOnItsColumn()
        {
            RoundLevel level = One();
            var play = new RoundPlay(level);
            RoundAnimator a = play.Animator;
            ReferenceGameplayRegions r = Regions(level);
            SeedLook look = SeedLook.For(r, level).Single();
            var items = new List<SeedItem>();
            Assert.That((a.SeedCount, a.SeedPod(0), a.SeedWaits(0), a.ChoosingSeed, a.SeedOfCapsule(4)), Is.EqualTo((1, 0, true, -1, 0)));
            Assert.That(look.Bed(0).CenterX, Is.EqualTo(r.Pod(1, 0).CenterX).Within(0.5f));
            Assert.That(look.Bed(1).CenterX, Is.EqualTo(r.Pod(2, 0).CenterX).Within(0.5f));
            play.Commit(RoundAction.Tap(0));
            look.Over(look.Moment(a, r.Slots), items);
            Assert.That(items.Count, Is.EqualTo(0), "nothing over the tray while it grows on its pod");
            Until(play, () => a.SeedPod(0) < 0);
            Assert.That(a.PlaceOf(0), Is.EqualTo(-1), "it leaves its pod as that leaves its place");
            Assert.That(a.SeedPlace(0), Is.EqualTo(0), "and hops from there");
            Until(play, () => a.ChoosingSeed == 0);
            Assert.That(play.Timeline.Choosing, Is.True);
            Assert.That(play.Settled, Is.False, "no end card and no rest while it waits");
            Assert.That((a.RoomIn(0), a.RoomIn(1), a.RoomIn(2)), Is.EqualTo((0, 1, 1)), "both columns make room");
            long rules = play.Timeline.Now, shown = a.Now;
            int walkers = a.ShownWalkers.Count(w => w.Clear > a.Now);
            for (int k = 0; k < 120; k++)
            {
                play.Advance(Frame, 1);
            }

            Assert.That(play.Timeline.Now, Is.EqualTo(rules), "the rules' clock stands still");
            Assert.That(a.Now, Is.GreaterThan(shown), "the picture lives on");
            Assert.That(a.ShownWalkers.Count(w => w.Clear > a.Now), Is.EqualTo(walkers), "and nobody reaches a cube meanwhile");
            Assert.That(play.Check(RoundAction.Tap(1)), Is.EqualTo(RoundRefusal.PlantFirst));
            Assert.That(play.Check(RoundAction.Plant(0, 0)), Is.EqualTo(RoundRefusal.SeedColumn));

            var restored = new RoundAnimator(level);
            restored.Reset(play.Timeline, a.Now);
            Assert.That((restored.ChoosingSeed, restored.SeedPod(0), restored.RoomIn(2)), Is.EqualTo((0, -1, 1)), "a restore opens it again");
            look.Over(look.Moment(restored, r.Slots), items = new List<SeedItem>());
            Assert.That(items.Select(i => i.Piece), Does.Contain(SeedPiece.Cube).And.Contain(SeedPiece.Ghost).And.Contain(SeedPiece.Hands));

            play.Commit(RoundAction.Plant(0, 2));
            play.Advance(Frame, 1);
            Assert.That((a.ChoosingSeed, a.SeedWaits(0), a.SeedColumn(0), a.RoomIn(1), a.RoomIn(2)), Is.EqualTo((-1, false, 2, 0, 0)));
            Assert.That(look.Moment(a, r.Slots).Side, Is.EqualTo(1));
            Assert.That(Enumerable.Range(0, a.Waiting(2)).Select(k => a.At(2, k)), Is.EqualTo(new[] { 4, 2, 3 }), "before the pods it was planted on");
            Assert.That(a.SeedFlies(0) && a.Busy, Is.True);
            Until(play, () => !a.SeedFlies(0), () =>
            {
                items.Clear();
                SeedMoment m = look.Moment(a, r.Slots);
                look.Over(m, items);
                Assert.That(items.Count(i => i.Piece == SeedPiece.Cube || i.Piece == SeedPiece.Pod), Is.EqualTo(a.SeedFlies(0) ? 1 : 0), "drawn by the seed or by its column, never both");
            });
            Assert.That(items.Count, Is.EqualTo(0));
            foreach (int pod in new[] { 4, 2, 1, 3 })
            {
                Assert.That(play.Commit(RoundAction.Tap(pod)).Accepted, Is.True, "pod " + pod);
            }

            Until(play, () => play.Settled);
            Assert.That(play.Status, Is.EqualTo(RoundStatus.Won));
            Assert.That(a.ShowsRulesState(play.Timeline, out string difference), Is.True, difference);
        }

        [Test]
        public void TwoSeeds_AreHeldAndPlantedOneAfterTheOther_OnOneBedAColumn_WithBloomUpAllAlong()
        {
            RoundLevel level = Two();
            var play = new RoundPlay(level);
            RoundAnimator a = play.Animator;
            ReferenceGameplayRegions r = Regions(level);
            List<SeedLook> looks = SeedLook.For(r, level);
            SeedMoment[] Now() => looks.Select(l => l.Moment(a, r.Slots)).ToArray();
            var items = new List<SeedItem>();
            SeedLook.Beds(looks, Now(), items);
            Assert.That(items.Select(i => i.Piece), Is.EqualTo(new[] { SeedPiece.Bed, SeedPiece.Bed }), "one bed a column, whichever seeds it waits for");
            play.Commit(RoundAction.Tap(0));
            play.Commit(RoundAction.Tap(1));
            Until(play, () => a.ChoosingSeed == 0);
            Until(play, () => a.Now > a.SeedChoiceAt(0) + 1_000_000);
            play.Commit(RoundAction.Plant(0, 1));
            float beside = 0f, least = 1f;
            Until(play, () => a.ChoosingSeed == 1, () =>
            {
                SeedMoment[] m = Now();
                if (m[1].Freed >= 0f)
                {
                    beside = Math.Max(beside, m[1].Aside);
                    least = Math.Min(least, m[1].Rise);
                }

                items.Clear();
                looks[0].Over(m[0], items);
                looks[1].Over(m[1], items);
                Assert.That(items.Count(i => i.Piece == SeedPiece.Hands), Is.LessThanOrEqualTo(1), "her hands hold one");
            });
            Assert.That(a.SeedChoiceAt(1), Is.GreaterThanOrEqualTo(a.SeedPlantedAt(0) + RoundAnimator.SeedFlyUs + RoundAnimator.SeedSettleUs));
            Assert.That(beside, Is.InRange(0f, 1f));
            Assert.That(Now()[1].Aside, Is.EqualTo(0f).Within(1e-3f), "in her hands once it may be planted");
            Until(play, () => a.Now > a.SeedChoiceAt(1) + 500_000);
            Assert.That(Now()[1].Rise, Is.EqualTo(1f).Within(1e-3f));
            play.Commit(RoundAction.Plant(1, 0));
            Until(play, () => !a.SeedMoving);
            items.Clear();
            SeedLook.Beds(looks, Now(), items);
            Assert.That(items.Count, Is.EqualTo(0), "the beds go with the last of them");
            Assert.That((a.At(0, 0), a.At(1, 0)), Is.EqualTo((5, 4)));
            foreach (int pod in new[] { 4, 5, 2, 3 })
            {
                Assert.That(play.Commit(RoundAction.Tap(pod)).Accepted, Is.True, "pod " + pod);
            }

            Until(play, () => play.Settled);
            Assert.That(play.Status, Is.EqualTo(RoundStatus.Won));
            Assert.That(SeedLook.Rise(a), Is.EqualTo(0f).Within(1e-3f), "Bloom has gone down");
            Assert.That(a.ShowsRulesState(play.Timeline, out string difference), Is.True, difference);
        }

        [Test]
        public void EveryMoment_IsAShortListOfStillPictures_ScaledEvenly_AndTheEndLeavesNothing()
        {
            RoundLevel level = One();
            ReferenceGameplayRegions r = Regions(level);
            SeedLook look = SeedLook.For(r, level).Single();
            var screen = new Box(0f, 0f, 1080f, 2340f);
            var items = new List<SeedItem>();
            var seen = new HashSet<SeedPiece>();
            for (int side = 0; side < 2; side++)
            {
                for (float t = 0f; t < 3.2f; t += 1f / 60f)
                {
                    float planted = t - 2f;
                    var m = new SeedMoment(t, planted < 0f ? t - 0.6f : -1f, planted, side, ReferenceGameplayRegions.SlotTile(r.Slots[0]), 0f, 1f);
                    items.Clear();
                    look.OnPod(PodChip.Cube(r.Pod(0, 0)).Frame, items);
                    SeedLook.Beds(new[] { look }, new[] { m }, items);
                    look.Hero(m, items);
                    look.Over(m, items);
                    Assert.That(items.Count, Is.LessThanOrEqualTo(28), "a small list");
                    foreach (SeedItem item in items)
                    {
                        seen.Add(item.Piece);
                        Assert.That(item.Alpha, Is.InRange(0f, 1f), item.Piece.ToString());
                        Assert.That(item.Box.CenterX > screen.Left && item.Box.CenterX < screen.Right && item.Box.CenterY > screen.Top && item.Box.CenterY < screen.Bottom, Is.True, item.Piece + " on the screen");
                        if (item.Piece != SeedPiece.Pod && item.Piece != SeedPiece.Hero && item.Piece != SeedPiece.Hands)
                        {
                            (float w, float h) = look.RestOf(item.Piece);
                            Assert.That(item.Box.Width / w, Is.EqualTo(item.Box.Height / h).Within(1e-3f), item.Piece + " is one picture scaled");
                            Assert.That(item.Box.Width / w, Is.LessThanOrEqualTo(1.05f), item.Piece + " is never drawn far above its size");
                        }
                    }
                }

                items.Clear();
                var over = new SeedMoment(9f, -1f, SeedLook.FlySeconds + SeedLook.SettleSeconds, side, null, 0f, 0f);
                look.Over(over, items);
                look.Hero(over, items);
                SeedLook.Beds(new[] { look }, new[] { over }, items);
                Assert.That(items.Count, Is.EqualTo(0), "nothing is left once it stands");
            }

            Assert.That(seen.Count, Is.EqualTo(Enum.GetValues(typeof(SeedPiece)).Length), "every piece plays");
        }

        [Test]
        public void ThePictures_AreDeterministic_InsideTheirBoxes_AndFewBytes()
        {
            long bytes = 0;
            SeedLook look = SeedLook.For(Regions(One()), One()).Single();
            foreach (SeedPiece piece in SeedLook.Pictures)
            {
                (float w, float h) = look.RestOf(piece);
                (string key, Func<int, int, byte[]> render) = look.Picture(piece);
                Assert.That(key, Does.StartWith(SeedLook.Slot + "/"));
                bytes += WellLookTests.AssertWhole(key, render, UiRaster.Quantize(w), UiRaster.Quantize(h));
            }

            Assert.That(bytes, Is.LessThan(3L * 1024 * 1024), "all of a seed's pictures together");
            Assert.That(SeedLook.Pictures, Is.EquivalentTo(Enum.GetValues(typeof(SeedPiece)).Cast<SeedPiece>()
                .Except(new[] { SeedPiece.Cube, SeedPiece.Ghost, SeedPiece.Pod, SeedPiece.Hero, SeedPiece.Hands })), "every picture is asked for ahead");
        }

        [Test]
        public void TheCardsSeed_CountsDown_IsPlantedOnTheLeft_AndEverythingStaysInThePicture()
        {
            var area = new Box(100f, 50f, 700f, 300f);
            RoundIntroSeed card = RoundIntroSeed.In(area);
            var pods = new List<RoundIntroPod>();
            var items = new List<SeedItem>();
            int last = RoundIntroSeed.Count;
            bool ghosts = false, stands = false;
            for (float t = 0f; t < RoundIntroSeed.LoopSeconds; t += 1f / 30f)
            {
                int left = RoundIntroSeed.Left(t);
                Assert.That(left, Is.InRange(0, last));
                last = left;
                card.Pods(t, pods);
                Assert.That(pods.All(p => p.Alpha > 0f && p.Place.Left >= area.Left && p.Place.Right <= area.Right && p.Place.Top >= area.Top && p.Place.Bottom <= area.Bottom + (p.Place.Height * 0.1f)), Is.True, "the pods at " + t);
                items.Clear();
                card.Look.Over(card.Moment(t), items);
                ghosts |= items.Count(i => i.Piece == SeedPiece.Ghost) == 2;
                stands |= items.Count == 0 && pods.Any(p => p.Material == card.Look.Material && p.Count == card.Look.Count && !p.Waiting);
            }

            Assert.That((last, ghosts, stands), Is.EqualTo((0, true, true)));
            Assert.That(RoundIntroSeed.Left(RoundIntroSeed.LoopSeconds + 0.01f), Is.EqualTo(RoundIntroSeed.Count), "it begins again");
        }
    }
}
