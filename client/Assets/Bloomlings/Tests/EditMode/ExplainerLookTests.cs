using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// A page's explainer, "How to play?" (the owner's words of 2026-12-15 and 2026-12-28): its steps' timing and taps, where they stand on every screen, whatever
    /// is on the page, its arrows' way and its motion.
    /// </summary>
    public class ExplainerLookTests
    {
        private const float Close = 1e-4f;

        [Test]
        public void TheElements_ComeOneAfterAnother_TheNoteAfterTheSteps_TapToContinueLast()
        {
            var clock = new ExplainerClock(3, true, 10f);
            Assert.That(clock.Count, Is.EqualTo(5));
            Assert.That(clock.Note, Is.EqualTo(3));
            Assert.That(clock.TapLine, Is.EqualTo(4));
            float[] at = Enumerable.Range(0, clock.Count).Select(clock.StartOf).ToArray();
            Assert.That(at, Is.EqualTo(new[] { 10.3f, 11.0f, 11.7f, 12.4f, 13.0f }).Within(Close));
            Assert.That(clock.Shown(0, 10.29f), Is.False);
            Assert.That(clock.Shown(0, 10.3f), Is.True);
            Assert.That(clock.Since(1, 10.5f), Is.LessThan(0f), "not yet");
            Assert.That(clock.Since(1, 11.25f), Is.EqualTo(0.25f).Within(Close));
            Assert.That(clock.NextDue(10.5f), Is.EqualTo(11.0f).Within(Close));
            Assert.That(clock.Finished(12.99f), Is.False);
            Assert.That(clock.Finished(13.0f), Is.True);
            Assert.That(clock.NextDue(13.5f), Is.EqualTo(ExplainerClock.Pending));

            var plain = new ExplainerClock(2, false, 0f);
            Assert.That(plain.Note, Is.EqualTo(-1));
            Assert.That(Enumerable.Range(0, plain.Count).Select(plain.StartOf), Is.EqualTo(new[] { 0.3f, 1.0f, 1.6f }).Within(Close));
        }

        [Test]
        public void ATap_ShowsTheNextAtOnce_TheRestFollowFromThere_NothingSkipped()
        {
            var clock = new ExplainerClock(3, true, 0f);
            Assert.That(clock.Tap(0.1f), Is.EqualTo(ExplainerTap.Next), "a tap before the first item shows it");
            Assert.That(clock.StartOf(0), Is.EqualTo(0.1f).Within(Close));
            Assert.That(clock.StartOf(1), Is.EqualTo(0.8f).Within(Close));
            Assert.That(clock.Tap(0.5f), Is.EqualTo(ExplainerTap.Next));
            Assert.That(clock.Shown(1, 0.5f) && !clock.Shown(2, 0.5f), Is.True, "only the next one");
            Assert.That(Enumerable.Range(2, 3).Select(clock.StartOf), Is.EqualTo(new[] { 1.2f, 1.9f, 2.5f }).Within(Close));
        }

        [Test]
        public void OnceAllHaveShown_ATapCloses_ButNotRightAfterTapToContinue()
        {
            var clock = new ExplainerClock(2, false, 0f);
            Assert.That(clock.Tap(0.4f), Is.EqualTo(ExplainerTap.Next));
            Assert.That(clock.Tap(0.45f), Is.EqualTo(ExplainerTap.Next));
            Assert.That(clock.Finished(0.45f), Is.True);
            Assert.That(clock.Tap(0.5f), Is.EqualTo(ExplainerTap.Wait), "a double tap never closes it unread");
            Assert.That(clock.Tap(0.46f + ExplainerClock.CloseGuardSeconds), Is.EqualTo(ExplainerTap.Close));
            Assert.That(new ExplainerClock(1, false, 0f).Tap(5f), Is.EqualTo(ExplainerTap.Close), "left alone, a tap closes it");
        }

        [Test]
        public void ACaption_IsSplitAtItsBars() =>
            Assert.That(ExplainerLook.Lines("Clear all the tables| to get rewards!"), Is.EqualTo(new[] { "Clear all the tables", "to get rewards!" }));

        private static IEnumerable<(Box Safe, float U, string Name)> Screens()
        {
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 63f, 0f), (1080f, 2520f, 120f, 70f), (1536f, 2048f, 48f, 32f), (720f, 1280f, 48f, 0f) })
            {
                yield return (new Box(0f, top, w, h - bottom), DesignTokens.ScaleFor(w, h), w + "×" + h);
            }
        }

        private static readonly ExplainerShape[][] Guides =
        {
            new[] { new ExplainerShape(1, false), new ExplainerShape(1, false), new ExplainerShape(2, false), new ExplainerShape(2, true) },
            new[] { new ExplainerShape(2, false), new ExplainerShape(2, false), new ExplainerShape(2, false), new ExplainerShape(2, true) },
            new[] { new ExplainerShape(1, false), new ExplainerShape(1, false), new ExplainerShape(1, false), new ExplainerShape(1, true) },
            new[] { new ExplainerShape(1, false), new ExplainerShape(1, false), new ExplainerShape(2, true) },
        };

        [Test]
        public void TheSteps_StandLeftAndRight_OneUnderAnother_AllOnTheScreen()
        {
            foreach ((Box safe, float u, string name) in Screens())
            {
                foreach (ExplainerShape[] steps in Guides)
                {
                    for (int note = 0; note <= 2; note++)
                    {
                        ExplainerPage page = ExplainerLook.Layout(safe, u, steps, note);
                        float line = ExplainerLook.CaptionUnits * ExplainerLook.LineShare * page.V;
                        Assert.That(page.V, Is.InRange(0.74f * u, u + Close), name + ": hardly smaller than the page");
                        Assert.That(page.TitleY - (0.6f * ExplainerLook.TitleUnits * page.V), Is.GreaterThanOrEqualTo(safe.Top), name);
                        Assert.That(page.TapY + (0.6f * ExplainerLook.TapUnits * page.V), Is.LessThanOrEqualTo(safe.Bottom + 0.5f), name);
                        for (int i = 0; i < steps.Length; i++)
                        {
                            Box picture = page.Pictures[i];
                            float end = page.Captions[i] + (steps[i].Lines * line);
                            Assert.That(picture.Within(safe), Is.True, name + ": picture " + i);
                            Assert.That(page.Captions[i], Is.GreaterThan(picture.Bottom));
                            Assert.That(steps[i].Wide || (i % 2 == 0) == (picture.CenterX < page.X), Is.True, "left, right, left");
                            Assert.That(i == 0 || picture.Top > page.Pictures[i - 1].Top, Is.True, "one under another");
                            Assert.That(end, Is.LessThan(note > 0 ? page.NoteTop : page.TapY - (0.5f * ExplainerLook.TapUnits * page.V)), name);
                            for (int j = i + 1; j < steps.Length; j++)
                            {
                                Box other = page.Pictures[j];
                                Assert.That(picture.Overlaps(other), Is.False, name + ": pictures " + i + " and " + j);
                                bool under = Math.Abs(other.CenterX - picture.CenterX) < 0.5f * (picture.Width + other.Width);
                                Assert.That(!under || other.Top >= end - 0.5f, Is.True, name + ": picture " + j + " under caption " + i);
                            }
                        }

                        Assert.That(note == 0 || page.NoteTop + (note * ExplainerLook.NoteUnits * ExplainerLook.LineShare * page.V) < page.TapY - (0.5f * ExplainerLook.TapUnits * page.V), Is.True, name + ": the note over Tap to continue");
                    }
                }
            }
        }

        [Test]
        public void AnArrow_LeadsFromAStepToTheNext_Short_AndPastNoPicture()
        {
            foreach ((Box safe, float u, string name) in Screens())
            {
                foreach (ExplainerShape[] steps in Guides)
                {
                    ExplainerPage page = ExplainerLook.Layout(safe, u, steps, 1);
                    Assert.That(page.Arrows.Count, Is.EqualTo(steps.Length - 1));
                    for (int i = 0; i < page.Arrows.Count; i++)
                    {
                        ExplainerCurve way = page.Arrows[i];
                        Box from = page.Pictures[i], to = page.Pictures[i + 1];
                        Assert.That(way.Y3, Is.GreaterThan(way.Y0), "down the page");
                        Assert.That((way.X3 > way.X0) == (to.CenterX > from.CenterX), Is.True, "to the next one's side");
                        float length = (float)Math.Sqrt(((way.X3 - way.X0) * (way.X3 - way.X0)) + ((way.Y3 - way.Y0) * (way.Y3 - way.Y0)));
                        Assert.That(length, Is.InRange(120f * page.V, 330f * page.V), name + ": arrow " + i);
                        for (float t = 0.1f; t <= 0.95f; t += 0.05f)
                        {
                            (float x, float y) = way.At(t);
                            Assert.That(page.Pictures.Any(b => b.Contains(x, y)), Is.False, name + ": arrow " + i + " over a picture");
                        }
                    }
                }
            }
        }

        [Test]
        public void AnArrowsOutline_IsAClosedShapeAlongItsWay_GrowingFromItsTail()
        {
            var way = new ExplainerCurve(300f, 480f, 300f, 380f, 220f, 320f, 200f, 212f, 1f);
            float[] points = ExplainerArrow.NewBuffer();
            int full = ExplainerArrow.Outline(way, 38f, 1f, points, out _, out float ay, out float top, out float bottom);
            Assert.That(full, Is.GreaterThan(2 * ExplainerArrow.Samples));
            Assert.That(2 * full, Is.LessThanOrEqualTo(points.Length));
            Assert.That(points.Take(2 * full).All(v => !float.IsNaN(v) && !float.IsInfinity(v)), Is.True);
            Assert.That(ay, Is.LessThan(0f), "the head points along its way");
            Assert.That(top, Is.LessThanOrEqualTo(way.Y3 + 1f));
            Assert.That(bottom, Is.GreaterThanOrEqualTo(way.Y0 - 1f));

            int part = ExplainerArrow.Outline(way, 38f, 0.4f, points, out _, out _, out float partTop, out _);
            Assert.That(part, Is.GreaterThan(0));
            Assert.That(partTop, Is.GreaterThan(top), "grown less of its way, it reaches less far");
        }

        [Test]
        public void TheMotion_SettlesWhereItShould()
        {
            Assert.That(ExplainerLook.Veil(0f), Is.Zero);
            Assert.That(ExplainerLook.Veil(1f), Is.EqualTo(ExplainerLook.Dark));
            Assert.That(new[] { ExplainerLook.Title(0f), ExplainerLook.Picture(0f), ExplainerLook.Caption(0f), ExplainerLook.Tap(0f), ExplainerLook.ArrowGrow(-ExplainerLook.ArrowBefore) }, Is.All.EqualTo(0f), "nothing before its time");
            Assert.That(new[] { ExplainerLook.Title(2f), ExplainerLook.Picture(2f), ExplainerLook.Caption(2f), ExplainerLook.ArrowGrow(2f) }, Is.All.EqualTo(1f).Within(Close));
            Assert.That(ExplainerLook.ArrowGrow(0f), Is.GreaterThan(0.5f), "the arrow is on its way before the step comes");
            Assert.That(ExplainerLook.Bob(0.1f, 3f, 0), Is.Zero, "still while it pops");
            Assert.That(ExplainerLook.Tap(5f), Is.InRange(0.96f, 1.04f));
            Assert.That(ExplainerLook.CaptionType.Name, Does.StartWith("type.shop."), "the game's round display letters");
            for (float t = 0f; t < 3f; t += 1f / 120f)
            {
                Assert.That(Math.Abs(ExplainerLook.Bob(t + (1f / 120f), t + (1f / 120f), 1) - ExplainerLook.Bob(t, t, 1)), Is.LessThan(0.2f), "it floats without a jump");
            }
        }
    }
}
