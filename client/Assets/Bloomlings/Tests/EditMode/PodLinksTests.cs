using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests.EditMode
{
    /// <summary>
    /// The connected pods' marks (spec 005 FR-043; the owner's Level 54 of 2026-10-08: a tap on the flower pod on top of the
    /// third column said "Take the top pod first", because its partner waited under the fifth column's "+2", and no mark
    /// showed which pod it was linked to).
    /// </summary>
    public sealed class PodLinksTests
    {
        [Test]
        public void TheHint_PulsesTwice_ThenStops()
        {
            Assert.That(PodLinks.Hint(-0.1f), Is.Zero);
            Assert.That(PodLinks.Hint(0f), Is.Zero.Within(1e-4));
            float quarter = PodLinks.HintSeconds / (2f * PodLinks.HintPulses);
            Assert.That(PodLinks.Hint(quarter), Is.EqualTo(1f).Within(1e-4), "the top of the first pulse");
            Assert.That(PodLinks.Hint(quarter * 2f), Is.Zero.Within(1e-4), "between the pulses");
            Assert.That(PodLinks.Hint(quarter * 3f), Is.EqualTo(1f).Within(1e-4), "the top of the second pulse");
            Assert.That(PodLinks.Hint(PodLinks.HintSeconds), Is.Zero);
        }

        [Test]
        public void TheBadges_SitAtTheFramesBottomLeft_AndAtThePlusN()
        {
            PodChip chip = PodChip.In(new Box(0f, 0f, 200f, 100f));
            Box link = chip.Link;
            Assert.That(link.CenterX, Is.LessThan(chip.Frame.CenterX), "the left side: the count takes the right");
            Assert.That(link.CenterY, Is.GreaterThan(chip.Frame.CenterY), "the bottom stays visible in an overlapping stack");
            Assert.That(link.Height, Is.EqualTo(chip.Frame.Height * PodLinks.PictureShare).Within(1e-3));
            Box hidden = PodLinks.HiddenMark(chip);
            Assert.That(hidden.Height, Is.LessThan(link.Height));
            Assert.That(hidden.Left, Is.GreaterThan(chip.Badge.CenterX + (chip.Badge.Height * 0.4f)), "clear of the +N's digits");
            Assert.That(hidden.Left, Is.LessThan(chip.Badge.CenterX + (chip.Badge.Height * 0.63f)), "over the badge's ring");
        }

        [Test]
        public void TheLinkBadge_IsADiscWithAWhiteChain_AndTheSameEveryTime()
        {
            const int size = 64;
            byte[] badge = UiRaster.LinkBadge(size, DesignTokens.Colors.StateLink);
            Assert.That(badge.Length, Is.EqualTo(size * size * 4));
            Assert.That(badge, Is.EqualTo(UiRaster.LinkBadge(size, DesignTokens.Colors.StateLink)), "deterministic");
            Assert.That(badge[3], Is.Zero, "the corners are clear");

            // A white chain over the face (besides the white ring), and the link color beside the chain.
            int Mid(int x, int y) => ((y * size) + x) * 4;
            int white = 0;
            for (int y = size / 4; y < size * 3 / 4; y++)
            {
                for (int x = size / 4; x < size * 3 / 4; x++)
                {
                    int i = Mid(x, y);
                    white += badge[i] > 230 && badge[i + 1] > 230 && badge[i + 2] > 230 && badge[i + 3] == 255 ? 1 : 0;
                }
            }

            Assert.That(white, Is.GreaterThan(size * size / 4 / 10), "the chain's links");
            int face = Mid((int)(size * 0.32f), (int)(size * 0.32f));
            Assert.That(badge[face + 3], Is.EqualTo(255));
            Assert.That(badge[face + 1], Is.GreaterThan(badge[face]), "teal: more green than red");
            Assert.That(UiRaster.LinkBadge(size, DesignTokens.Colors.StateLink3), Is.Not.EqualTo(badge), "each group its color");
        }
    }
}
