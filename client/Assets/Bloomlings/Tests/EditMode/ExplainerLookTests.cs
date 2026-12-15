using System;
using System.Linq;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The explainer (the owner's word of 2026-12-15: Squeeze Pop's (i), "the info that shows how a screen or a feature works"):
    /// its items' timing and taps, its captions' marks, its arrows' way from the caption onto the part, its lit parts and its
    /// pictures.
    /// </summary>
    public class ExplainerLookTests
    {
        private const float Close = 1e-4f;

        [Test]
        public void TheElements_ComeOneAfterAnother_TheBandAfterTheItems_TapToContinueLast()
        {
            var clock = new ExplainerClock(3, true, 10f);
            Assert.That(clock.Count, Is.EqualTo(5));
            Assert.That(clock.Warning, Is.EqualTo(3));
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
            Assert.That(plain.Warning, Is.EqualTo(-1));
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
        public void ACaption_SplitsIntoLines_ItsKeysSkyBlue_ItsPrizesGold()
        {
            var lines = ExplainerLook.Lines("Clear the *tables*| for ^rewards^ ");
            Assert.That(lines.Select(l => l.Plain), Is.EqualTo(new[] { "Clear the tables", "for rewards" }));
            Assert.That(lines[0].Marks.Single(), Is.EqualTo(new ExplainerMark(10, 16, ExplainerInk.Key)));
            Assert.That(lines[1].Marks.Single(), Is.EqualTo(new ExplainerMark(4, 11, ExplainerInk.Prize)));

            ExplainerLine two = ExplainerLook.Parse("*Stone* and *tin* never break");
            Assert.That(two.Plain, Is.EqualTo("Stone and tin never break"));
            Assert.That(two.Marks.Select(m => (m.Start, m.End)), Is.EqualTo(new[] { (0, 5), (10, 13) }));

            ExplainerLine nested = ExplainerLook.Parse("*a^b* c");
            Assert.That(nested.Plain, Is.EqualTo("a^b c"), "the other mark inside a run is a letter");
            Assert.That(nested.Marks.Single(), Is.EqualTo(new ExplainerMark(0, 3, ExplainerInk.Key)));

            ExplainerLine open = ExplainerLook.Parse("knock them ^off the table!");
            Assert.That(open.Marks.Single(), Is.EqualTo(new ExplainerMark(11, 25, ExplainerInk.Prize)), "an unclosed mark runs to the end");
            Assert.That(ExplainerLook.Parse("**x").Marks, Is.Empty, "an empty pair marks nothing");
        }

        [Test]
        public void AnArrow_LandsJustOffItsPartsEdge_ArrivingSquare_FromOutsideItsCaption()
        {
            var caption = new Box(400f, 600f, 700f, 700f);
            var part = new Box(100f, 200f, 300f, 300f);
            var spec = new ExplainerArrowSpec { Aim = ExplainerAim.ToBox, Target = part, Onto = ExplainerEdge.Bottom, Leave = ExplainerEdge.Top, Along = 0.25f };
            ExplainerCurve way = ExplainerArrow.Resolve(spec, caption, 2f);
            Assert.That(way.X3, Is.EqualTo(150f).Within(Close), "a quarter along the bottom edge");
            Assert.That(way.Y3, Is.EqualTo(300f + (6f * 2f)).Within(Close), "the tip gap below it");
            Assert.That(way.Y2, Is.GreaterThan(way.Y3), "arriving upward, square to the edge");
            Assert.That(way.Y0, Is.EqualTo(600f - (12f * 2f)).Within(Close), "the tail the tail gap above the caption's top");
            Assert.That(way.X0, Is.InRange(caption.Left, caption.Right));
            Assert.That(way.At(0f).X, Is.EqualTo(way.X0).Within(Close));
            Assert.That(way.At(1f).Y, Is.EqualTo(way.Y3).Within(Close));

            var auto = new ExplainerArrowSpec { Aim = ExplainerAim.ToBox, Target = part };
            ExplainerCurve facing = ExplainerArrow.Resolve(auto, new Box(500f, 200f, 700f, 300f), 1f);
            Assert.That(facing.X3, Is.EqualTo(part.Right + 6f).Within(Close), "the edge facing the caption");
            Assert.That(ExplainerArrow.Facing(part, 200f, 900f), Is.EqualTo(ExplainerEdge.Bottom));
            Assert.That(ExplainerArrow.Facing(part, -500f, 250f), Is.EqualTo(ExplainerEdge.Left));
        }

        [Test]
        public void AnArrowOntoARoundPart_LandsOffItsRimAtItsAngle()
        {
            var spec = new ExplainerArrowSpec { Aim = ExplainerAim.ToCircle, Target = Box.FromCenter(500f, 500f, 100f, 100f), Along = 90f };
            ExplainerCurve way = ExplainerArrow.Resolve(spec, new Box(400f, 800f, 600f, 900f), 1f);
            Assert.That(way.X3, Is.EqualTo(500f).Within(0.01f));
            Assert.That(way.Y3, Is.EqualTo(500f + 50f + 6f).Within(0.01f), "below the rim by the tip gap");
        }

        [Test]
        public void AnArrowsOutline_IsAClosedShapeAlongItsWay_GrowingFromItsTail()
        {
            var spec = new ExplainerArrowSpec { Aim = ExplainerAim.ToBox, Target = new Box(100f, 100f, 300f, 200f), Onto = ExplainerEdge.Bottom };
            ExplainerCurve way = ExplainerArrow.Resolve(spec, new Box(150f, 500f, 450f, 600f), 1f);
            float[] points = ExplainerArrow.NewBuffer();
            int full = ExplainerArrow.Outline(way, 38f, 1f, points, out float ax, out float ay, out float top, out float bottom);
            Assert.That(full, Is.GreaterThan(2 * ExplainerArrow.Samples));
            Assert.That(2 * full, Is.LessThanOrEqualTo(points.Length));
            Assert.That(points.Take(2 * full).All(v => !float.IsNaN(v) && !float.IsInfinity(v)), Is.True);
            Assert.That(ay, Is.LessThan(0f), "the head points up, onto the part");
            Assert.That(top, Is.LessThanOrEqualTo(way.Y3 + 1f));
            Assert.That(bottom, Is.GreaterThanOrEqualTo(way.Y0 - 1f));

            int part = ExplainerArrow.Outline(way, 38f, 0.4f, points, out _, out _, out float partTop, out _);
            Assert.That(part, Is.GreaterThan(0));
            Assert.That(partTop, Is.GreaterThan(top), "grown less of its way, it reaches less far");
        }

        [Test]
        public void ALitPart_IsItsBoxGrown_ItsCornersAtMostHalfItsShortSide_OrADiscRoundIt()
        {
            var part = new Box(100f, 100f, 300f, 140f);
            ExplainerHole box = ExplainerLook.Spot(part, 10f, 100f, false);
            Assert.That(box.Box.Left, Is.EqualTo(90f).Within(Close));
            Assert.That(box.Box.Height, Is.EqualTo(60f).Within(Close));
            Assert.That(box.Radius, Is.EqualTo(30f).Within(Close));
            ExplainerHole disc = ExplainerLook.Spot(part, 10f, 0f, true);
            Assert.That(disc.Round, Is.True);
            Assert.That(disc.Radius, Is.EqualTo(110f).Within(Close));
            Assert.That(disc.Box.CenterX, Is.EqualTo(200f).Within(Close));

            Assert.That(ExplainerLook.VeilKey(new[] { box }, 540, 1170), Is.Not.EqualTo(ExplainerLook.VeilKey(new[] { disc }, 540, 1170)));
            Assert.That(ExplainerLook.VeilSize(1080f), Is.EqualTo(540));
            Assert.That(ExplainerLook.VeilSize(4f), Is.EqualTo(8));
        }

        [Test]
        public void TheVeil_IsDark_ClearInsideTheLitParts()
        {
            Assert.That(C.ExplainerVeil.A, Is.EqualTo(216), "the reference's dark veil");
            var holes = new[] { new ExplainerHole(new Box(10f, 10.5f, 30f, 30f), 4f, false), new ExplainerHole(Box.FromCenter(60f, 60f, 20f, 20f), 10f, true) };
            byte[] veil = UiRaster.ExplainerVeil(80, 80, holes);
            Assert.That(veil.Length, Is.EqualTo(80 * 80 * 4));
            int Alpha(int x, int y) => veil[(((y * 80) + x) * 4) + 3];
            Assert.That(Alpha(20, 20), Is.EqualTo(0), "inside the lit box");
            Assert.That(Alpha(60, 60), Is.EqualTo(0), "inside the lit disc");
            Assert.That(Alpha(75, 5), Is.EqualTo(216), "the veil elsewhere");
            Assert.That(Alpha(20, 10), Is.InRange(1, 215), "its edge soft");
            Assert.That(Alpha(10, 11), Is.EqualTo(216), "its rounded corner");
            Assert.That(UiRaster.ExplainerVeil(80, 80, holes), Is.EqualTo(veil), "the same picture every time");

            byte[] band = UiRaster.ExplainerBand(64, 16);
            Assert.That(band.Length, Is.EqualTo(64 * 16 * 4));
            int mid = ((8 * 64) + 32) * 4;
            Assert.That(band[mid], Is.GreaterThan(band[mid + 1] + 60), "red");
        }

        [Test]
        public void TheMotion_SettlesWhereItShould()
        {
            Assert.That(ExplainerLook.Veil(0f), Is.EqualTo(0f));
            Assert.That(ExplainerLook.Veil(1f), Is.EqualTo(1f));
            Assert.That(ExplainerLook.Logo(2f).Scale, Is.EqualTo(ExplainerLook.LogoScale).Within(Close));
            Assert.That(ExplainerLook.ArtScale(2f), Is.EqualTo(1f).Within(Close));
            Assert.That(ExplainerLook.Caption(2f).Scale, Is.EqualTo(1f).Within(Close));
            Assert.That(ExplainerLook.Caption(2f).Alpha, Is.EqualTo(1f));
            Assert.That(ExplainerLook.ArrowGrow(ExplainerLook.ArrowDelay), Is.EqualTo(0f));
            Assert.That(ExplainerLook.ArrowGrow(2f), Is.EqualTo(1f));
            Assert.That(ExplainerLook.Nudge(ExplainerLook.ArrowDelay + ExplainerLook.ArrowSeconds), Is.EqualTo(0f));
            Assert.That(ExplainerLook.Nudge(ExplainerLook.ArrowDelay + ExplainerLook.ArrowSeconds + (ExplainerLook.NudgePeriod / 2f)), Is.EqualTo(ExplainerLook.NudgeUnits).Within(0.01f));
            Assert.That(ExplainerLook.Bob(0.1f, 3f, 0), Is.EqualTo(0f), "still while it pops");
            Assert.That(ExplainerLook.Band(2f).Open, Is.EqualTo(1f).Within(Close));
            Assert.That(ExplainerLook.Tap(0f).Alpha, Is.EqualTo(0f));
            Assert.That(ExplainerLook.Tap(5f).Alpha, Is.InRange(0.84f, 1f));
            Assert.That(ExplainerLook.CaptionType.Name, Does.StartWith("type.shop."), "the game's round display letters");
        }
    }
}
