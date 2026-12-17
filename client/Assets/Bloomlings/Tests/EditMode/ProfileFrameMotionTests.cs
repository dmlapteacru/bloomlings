using System;
using System.Linq;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The owner's animated profile frames of 2026-12-18 (<see cref="ProfileFrameMotion"/>), against the check tables of his
    /// notes (<c>tools/profile-motion/source/notes/</c>).
    /// </summary>
    public sealed class ProfileFrameMotionTests
    {
        [Test]
        public void BothFrames_AreFreeCatalogFrames_WithTheirOwnGeometry()
        {
            Assert.That(ProfileFrameMotion.Of("royal_hearts"), Is.SameAs(ProfileFrameMotion.RoyalHearts));
            Assert.That(ProfileFrameMotion.Of("egg_trail"), Is.SameAs(ProfileFrameMotion.EggTrail));
            Assert.That(ProfileFrameMotion.Of("wood_ring"), Is.Null);
            Assert.That(CosmeticCatalog.Shapes[CosmeticKind.Frame], Does.Contain("royal_hearts").And.Contain("egg_trail"));

            // The portrait square lands on the avatar's disc; the clip is the frame's own, a little different from it.
            var disc = new Box(100f, 200f, 400f, 500f);
            Box canvas = ProfileFrameMotion.CanvasBox(ProfileFrameMotion.EggTrail, disc);
            Box portrait = ProfileFrameMotion.Portrait(ProfileFrameMotion.EggTrail, canvas);
            Assert.That(portrait.Left, Is.EqualTo(disc.Left).Within(0.01f));
            Assert.That(portrait.Top, Is.EqualTo(disc.Top).Within(0.01f));
            Assert.That(portrait.Width, Is.EqualTo(disc.Width).Within(0.01f));
            Assert.That(canvas.Width, Is.EqualTo(disc.Width * 1254f / 878f).Within(0.01f));
            var (clip, radius) = ProfileFrameMotion.Clip(ProfileFrameMotion.EggTrail, canvas);
            Assert.That(clip.Width / canvas.Width, Is.EqualTo(890f / 1254f).Within(0.0001f));
            Assert.That(clip.Height / canvas.Width, Is.EqualTo(866f / 1254f).Within(0.0001f));
            Assert.That(radius / canvas.Width, Is.EqualTo(118f / 1254f).Within(0.0001f));
        }

        [Test]
        public void RoyalHearts_ShinesOnce_GlowsTwice_AndSparklesInTurn()
        {
            OwnerFrame royal = ProfileFrameMotion.RoyalHearts;
            Assert.That(royal.LoopSeconds, Is.EqualTo(6f));
            Assert.That(ProfileFrameMotion.Time(royal, 7.5f), Is.EqualTo(1.5f).Within(0.0001f), "the interface's clock, looped");

            // 0.00 and 6.00: as the still picture, the shine off the picture.
            Assert.That(ProfileFrameMotion.ShineX(0f), Is.EqualTo(ProfileFrameMotion.ShineX(6f - 1e-4f) - 2120f * (6f / 1.88f)).Within(1f).Or.LessThan(-500f));
            Assert.That(ProfileFrameMotion.ShineX(0f) + 232f, Is.LessThan(0f), "the band starts left of the picture");
            Assert.That(ProfileFrameMotion.GlowPulse(0f), Is.EqualTo(0f).Within(1e-5f));
            Assert.That(ProfileFrameMotion.Sparkles(0f), Is.Empty);
            Assert.That(ProfileFrameMotion.ShineStep(1.85f), Is.EqualTo(-1), "one sweep a loop");
            Assert.That(ProfileFrameMotion.ShineStep(5.9f), Is.EqualTo(-1));

            // 0.65: the shine on its way across the frame.
            Assert.That(ProfileFrameMotion.ShineStep(0.65f), Is.InRange(0, ProfileFrameMotion.ShineSteps - 1));
            Assert.That(ProfileFrameMotion.ShineX(0.65f), Is.InRange(0f, 1254f));
            Assert.That(ProfileFrameMotion.ShineAlpha(0.5f), Is.EqualTo(0.49f).Within(1e-5f));
            Assert.That(ProfileFrameMotion.ShineAlpha(-0.1f), Is.EqualTo(0f));
            Assert.That(ProfileFrameMotion.ShineAlpha(1.1f), Is.EqualTo(0f));

            // 1.46, 3.42, 5.32: a star on the crown's ruby, then the lower left heart, then the lower right one.
            AssertSparkle(1.46f, 604f, 131f);
            AssertSparkle(3.42f, 208f, 1120f);
            AssertSparkle(5.32f, 1040f, 1117f);
            Assert.That(ProfileFrameMotion.Sparkles(2.4f), Is.Empty, "between the stars");

            // 1.50 and 4.50: the ruby's glow at its peaks.
            Assert.That(ProfileFrameMotion.GlowPulse(1.5f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(ProfileFrameMotion.GlowPulse(4.5f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(ProfileFrameMotion.GlowPulse(3f), Is.EqualTo(0f).Within(1e-5f));
        }

        [Test]
        public void EggTrail_TwitchesItsEars_ThenRunsTenPrints_ThenRests()
        {
            OwnerFrame egg = ProfileFrameMotion.EggTrail;
            Assert.That(egg.LoopSeconds, Is.EqualTo(8f));
            Assert.That(ProfileFrameMotion.EarOffset(0f), Is.EqualTo(0f));
            Assert.That(ProfileFrameMotion.EarOffset(0.53f), Is.EqualTo(17f).Within(1e-4f), "0.53: right 17 px");
            Assert.That(ProfileFrameMotion.EarOffset(0.8f), Is.EqualTo(-10f).Within(1e-4f), "0.80: left 10 px");
            Assert.That(ProfileFrameMotion.EarOffset(1.32f), Is.EqualTo(0f).Within(1e-4f), "1.32: back in place");
            Assert.That(ProfileFrameMotion.EarWeight(0f), Is.EqualTo(1f), "the ears' tips take it all");
            Assert.That(ProfileFrameMotion.EarWeight(165f), Is.EqualTo(0f), "their foot none");

            Assert.That(ProfileFrameMotion.Paws(1.32f).Select(p => (p.X, p.Y)), Is.EqualTo(new[] { (364f, 207f) }), "1.32: the first print showing");
            FramePaw[] top = ProfileFrameMotion.Paws(2.43f).ToArray();
            Assert.That(top.Length, Is.GreaterThanOrEqualTo(3));
            Assert.That(top.All(p => p.Y < 260f), Is.True, "2.43: prints on the top edge");
            FramePaw right = ProfileFrameMotion.Paws(3.3f).Single(p => p.X == 1080f && p.Y == 360f);
            Assert.That(right.Opacity, Is.EqualTo(0.89f).Within(1e-4f), "3.30: the right edge's first print at its peak");
            Assert.That(ProfileFrameMotion.Paws(4.82f).Any(p => p.X == 1080f && p.Y == 894f), Is.True, "4.82: the last print over the eggs");
            for (float t = 5.94f; t <= 8f; t += 0.01f)
            {
                Assert.That(ProfileFrameMotion.Paws(t), Is.Empty, "rest to the loop's end");
                Assert.That(ProfileFrameMotion.EarOffset(t), Is.EqualTo(0f));
            }

            for (float t = 0f; t < 8f; t += 0.01f)
            {
                Assert.That(ProfileFrameMotion.Paws(t).Count(), Is.LessThanOrEqualTo(4), "at most four at once");
            }

            Assert.That(ProfileFrameMotion.Keys(ProfileFrameMotion.PawScale, 0.19f), Is.EqualTo(1.08f).Within(1e-5f), "108 % at 0.19 s");
        }

        [Test]
        public void TheRasters_KeepTheFramesAlpha_AndDrawTheirShapes()
        {
            // No shine where the frame is clear (its opening), the band's own opacity where it is opaque.
            var clear = new byte[16 * 16];
            Assert.That(ProfileFrameMotion.ShineOverlay(clear, 16, 16, 32, 32, 300f).Where((b, i) => i % 4 == 3).All(a => a == 0), Is.True);
            var solid = Enumerable.Repeat((byte)255, 16 * 16).ToArray();
            byte[] shine = ProfileFrameMotion.ShineOverlay(solid, 16, 16, 64, 64, 300f);
            Assert.That(shine.Where((b, i) => i % 4 == 3).Max(), Is.InRange(110, 126), "at most 0.49 of the frame");

            byte[] star = ProfileFrameMotion.Star(64, 80);
            Assert.That(star[(((40 * 64) + 32) * 4) + 3], Is.EqualTo(255), "the star's middle is solid");
            Assert.That(star[3], Is.LessThan(40), "its corner nearly clear");

            byte[] paw = ProfileFrameMotion.Paw(54, DesignTokens.Colors.FramePaw);
            int pad = ((int)((27f + 8f) * 54f / 54f) * 54) + 27;
            Assert.That(paw[(pad * 4) + 3], Is.EqualTo(255), "the pad");
            Assert.That(paw[3], Is.EqualTo(0), "nothing in the corner");
        }

        private static void AssertSparkle(float t, float x, float y)
        {
            FrameSparkle[] at = ProfileFrameMotion.Sparkles(t).ToArray();
            Assert.That(at.Length, Is.EqualTo(1), t + " s");
            Assert.That((at[0].X, at[0].Y), Is.EqualTo((x, y)));
            Assert.That(at[0].Strength, Is.EqualTo(1f).Within(1e-5f), "at its peak");
            Assert.That(ProfileFrameMotion.Sparkles(t - 0.48f), Is.Empty, "0.47 s before it, nothing");
        }
    }
}
