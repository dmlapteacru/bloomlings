using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Rounds;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Twig's repair of the fifth place as both builds show it (rules 17 §8, spec 006 FR-071; the owner's look B of 2026-12-13):
    /// the row is laid out for five places while the fifth is broken, the tag shows the rules' count, the animator follows
    /// <c>repair</c>, and the planks, tag, Twig and hammer move as the look says.
    /// </summary>
    public class RepairLookTests
    {
        private static readonly string[] RowsTop =
        {
            "###########",
            "#.........#",
            "#.AAAAAAA.#",
            "#.AGGGGGA.#",
            "#.AGGGGGA.#",
            "#.AAAAAAA.#",
            "#.BBBBBBB.#",
            "#.........#",
            "#####.#####",
        };

        private static RoundLevel RepairToy() =>
            new RoundLevel(201, 11, 9, RowsTop.Reverse().ToArray(), new[] { new RoundPod('A', 18), new RoundPod('B', 7), new RoundPod('G', 10) },
                new IReadOnlyList<int>[] { new[] { 0 }, new[] { 1 }, new[] { 2 } }, new[] { 5 }, mechanics: new[] { "repair" }, repair: new RoundRepair('A', 10));

        [Test]
        public void TheBrokenPlace_IsLaidOutAtTheRowsRight_AndTheTagShowsTheRulesCount_UntilTheRepair()
        {
            var play = new RoundPlay(RepairToy());
            RoundAnimator a = play.Animator;
            Assert.That(a.HasRepair && a.RepairBroken, Is.True);
            Assert.That(a.PlaceCount, Is.EqualTo(4));
            Assert.That(a.RowPlaces, Is.EqualTo(5), "the row keeps room for the broken fifth");
            Assert.That(a.RepairPlace, Is.EqualTo(4));
            Assert.That(a.RepairLeft, Is.EqualTo(10));
            Assert.That(a.RepairSince(), Is.EqualTo(-1f));
            play.Commit(RoundAction.Tap(0));
            bool repaired = false;
            for (int k = 0; k < 100_000 && (play.Timeline.Pending || a.Busy); k++)
            {
                foreach (RoundEvent e in play.Advance(1.0 / 60.0, 1))
                {
                    if (e.Type == RoundEventType.Repair)
                    {
                        repaired = true;
                        Assert.That(e.Slot, Is.EqualTo(4));
                    }
                }

                RoundState s = play.Timeline.State;
                if (s.Broken)
                {
                    Assert.That(a.RepairLeft, Is.EqualTo(s.RepairLeft), "the tag shows the rules' count");
                    Assert.That(a.RowPlaces, Is.EqualTo(5));
                }
                else
                {
                    Assert.That(a.RowPlaces, Is.EqualTo(5), "the same row after the repair: nothing moves");
                }
            }

            Assert.That(repaired, Is.True);
            Assert.That(a.PlaceCount, Is.EqualTo(5));
            Assert.That(a.ShowsRulesState(play.Timeline, out string difference), Is.True, difference);
            for (int k = 0; k < 200; k++)
            {
                play.Advance(1.0 / 60.0, 1);
            }

            Assert.That(a.RepairPlace, Is.EqualTo(-1), "the repair has played");
        }

        [Test]
        public void ThePlanksPopOff_TheTagFades_TwigComesAndGoes_AndHisHammerTapsTwice()
        {
            var plate = new Box(0f, 0f, 100f, 100f);
            Assert.That(RepairLook.Progress(-1f), Is.EqualTo(-1f));
            Assert.That(RepairLook.Progress(RepairLook.Seconds), Is.EqualTo(1f));
            Assert.That(RepairLook.Plank(plate, 0, 0f).Alpha, Is.EqualTo(1f));
            Assert.That(RepairLook.Plank(plate, 0, 0f).Degrees, Is.EqualTo(RepairLook.PlankDegrees));
            Assert.That(RepairLook.Plank(plate, 1, 0f).Degrees, Is.EqualTo(-RepairLook.PlankDegrees), "crossed");
            Assert.That(RepairLook.Plank(plate, 0, 1f).Alpha, Is.LessThan(0.01f));
            Assert.That(RepairLook.Plank(plate, 0, 0.3f).Box.CenterY, Is.LessThan(plate.CenterY), "it lifts");
            Assert.That(RepairLook.Veil(-1f), Is.GreaterThan(0f));
            Assert.That(RepairLook.Veil(1f), Is.EqualTo(0f));
            Assert.That(RepairLook.TagAlpha(-1f), Is.EqualTo(1f));
            Assert.That(RepairLook.TagAlpha(0.5f), Is.EqualTo(0f));
            Assert.That(RepairLook.TagScale(0.1f), Is.GreaterThan(1f), "it pops at a counted cube");
            Assert.That(RepairLook.Hero(plate, -1f).Alpha, Is.EqualTo(0f), "no Twig before the repair");
            Assert.That(RepairLook.Hero(plate, 0.4f).Alpha, Is.EqualTo(1f));
            Assert.That(RepairLook.Hero(plate, 1f).Alpha, Is.EqualTo(0f), "he has stepped aside");
            Assert.That(RepairLook.Hammer(0.05f).Alpha, Is.EqualTo(0f));
            Assert.That(RepairLook.Hammer(0.4f).Alpha, Is.EqualTo(1f));
            int strikes = 0;
            bool striking = false;
            for (float q = 0f; q <= 1f; q += 0.001f)
            {
                bool now = RepairLook.Hammer(q).Strike > 0f;
                strikes += now && !striking ? 1 : 0;
                striking = now;
            }

            Assert.That(strikes, Is.EqualTo(RepairLook.HammerTaps));
            Box? spark = RepairLook.Spark(plate, new Box(0f, -500f, 10f, -490f), 0.3f, 10f);
            Assert.That(spark.HasValue && RepairLook.Spark(plate, plate, 1f, 10f) == null, Is.True);
        }

        [Test]
        public void ThePlankPicture_IsDeterministic()
        {
            Assert.That(RepairLook.PlankPicture(80, 20, 1), Is.EqualTo(RepairLook.PlankPicture(80, 20, 1)));
            Assert.That(RepairLook.PlankKey(1), Does.StartWith(RepairLook.Slot));
        }
    }
}
