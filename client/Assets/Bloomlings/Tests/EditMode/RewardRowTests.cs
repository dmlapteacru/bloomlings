using System;
using System.Linq;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>A stage's rewards in a panel (the owner's word of 2026-12-23: rewards and how many can be changed freely): one to five, short counts and long ones.</summary>
    public class RewardRowTests
    {
        /// <summary>The sign's panel in Sprig's Garden's passage (the same on every screen: the sign is a fixed number of reference units), a narrow one, a low one and a small one in pixels.</summary>
        private static readonly Box[] Panels = { SprigGardenPassage.RewardPanel, new Box(40f, 60f, 340f, 400f), new Box(-500f, 0f, 500f, 180f), new Box(10f, 10f, 190f, 93f) };

        [Test]
        public void EveryRewardAndItsCount_StandInThePanel_ApartFromTheOthers()
        {
            foreach (Box panel in Panels)
            {
                for (int count = 1; count <= RewardRow.Most; count++)
                {
                    RewardPlace[] places = RewardRow.Places(count, panel);
                    Assert.That(places.Length, Is.EqualTo(count));
                    foreach (RewardPlace place in places)
                    {
                        Assert.That(Inside(place.Icon, panel) && Inside(place.Count, panel), Is.True, count + " in " + panel + ": " + place.Icon + ", " + place.Count);
                        Assert.That(place.Icon.Width, Is.EqualTo(place.Icon.Height).Within(0.01f));
                        Assert.That(place.Count.Width, Is.GreaterThan(place.Icon.Width * 0.6f), "room for a long count");
                        Assert.That(place.Count.Height / place.Icon.Height, Is.InRange(0.4f, 0.5f), "letters as on the bar");
                    }

                    Assert.That(places.All(p => Math.Abs(p.Icon.Width - places[0].Icon.Width) < 0.01f), Is.True, "one size");
                    for (int i = 0; i < count; i++)
                    {
                        for (int j = i + 1; j < count; j++)
                        {
                            Assert.That(Apart(places[i].Icon, places[j].Icon) && Apart(places[i].Count, places[j].Count) && Apart(places[i].Icon, places[j].Count) && Apart(places[i].Count, places[j].Icon), Is.True, count + " in " + panel + ": " + i + " and " + j);
                        }
                    }
                }
            }
        }

        [Test]
        public void OneIsBig_WithItsCountBesideIt_ThreeInARow_FiveInTwo()
        {
            Box panel = SprigGardenPassage.RewardPanel;
            RewardPlace one = RewardRow.Places(1, panel, 132f)[0];
            Assert.That(one.Icon.Height, Is.EqualTo(270f).Within(0.01f), "as in the owner's film");
            Assert.That(one.Count.Left, Is.GreaterThan(one.Icon.Right - 10f), "its count beside it");
            Assert.That(one.Count.CenterY, Is.EqualTo(one.Icon.CenterY));
            float left = one.Icon.CenterX - (one.Icon.Width * 0.47f), right = one.Count.Right;
            Assert.That((left + right) / 2f, Is.EqualTo(panel.CenterX).Within(0.5f), "the two in the middle as one");

            RewardPlace chest = RewardRow.Places(1, panel, 0f)[0];
            Assert.That((chest.Icon.CenterX, chest.Icon.CenterY), Is.EqualTo((panel.CenterX, panel.CenterY)), "a chest alone in the middle");
            Assert.That(chest.Icon.Width, Is.EqualTo(372f).Within(1f), "as in the owner's film");

            foreach (int count in new[] { 2, 3 })
            {
                RewardPlace[] row = RewardRow.Places(count, panel);
                Assert.That(row.Select(p => p.Icon.CenterY).Distinct().Count(), Is.EqualTo(1), count + " in a row");
                Assert.That(row.All(p => p.Count.CenterY > p.Icon.Bottom - 1f && Math.Abs(p.Count.CenterX - p.Icon.CenterX) < 0.01f), Is.True, "their counts under them");
                Assert.That(row.Average(p => p.Icon.CenterX), Is.EqualTo(panel.CenterX).Within(0.01f));
                Assert.That(row[0].Icon.Width, Is.GreaterThan(170f), "still big");
            }

            foreach (int count in new[] { 4, 5 })
            {
                RewardPlace[] rows = RewardRow.Places(count, panel);
                Assert.That(rows.GroupBy(p => (int)p.Icon.CenterY).Select(g => g.Count()), Is.EqualTo(count == 4 ? new[] { 2, 2 } : new[] { 3, 2 }), count + " in two rows");
                Assert.That(rows.GroupBy(p => (int)p.Icon.CenterY).All(g => Math.Abs(g.Average(p => p.Icon.CenterX) - panel.CenterX) < 0.01f), Is.True, "each row in the middle");
                Assert.That(rows[0].Icon.Width, Is.GreaterThan(100f), "no smaller than the bar's icons by much");
            }
        }

        [Test]
        public void ALongCount_TakesNoMoreThanItsBox()
        {
            // "1000", "×10", "120m": Lilita One's letters are at most about 0.62 of their height across.
            foreach (Box panel in Panels)
            {
                float letters = RewardRow.LoneLetters(panel);
                foreach (int length in new[] { 2, 3, 4, 7 })
                {
                    float words = length * 0.62f * letters;
                    RewardPlace place = RewardRow.Places(1, panel, words)[0];
                    Assert.That(Inside(place.Icon, panel) && Inside(place.Count, panel), Is.True, length + " letters in " + panel);
                    Assert.That(place.Count.Width, Is.LessThanOrEqualTo(words + 0.01f));
                    float shrunk = Math.Min(1f, place.Count.Width / words);
                    Assert.That(shrunk * letters, Is.GreaterThan(length <= 4 ? letters * 0.6f : letters * 0.35f), "and stays readable");
                }

                for (int count = 2; count <= RewardRow.Most; count++)
                {
                    RewardPlace place = RewardRow.Places(count, panel)[0];
                    float words = 4 * 0.62f * place.Count.Height;
                    Assert.That(Math.Min(1f, place.Count.Width / words), Is.GreaterThan(0.6f), count + ": \"1000\" under its icon");
                }
            }
        }

        private static bool Inside(Box a, Box b) => a.Left >= b.Left - 0.01f && a.Top >= b.Top - 0.01f && a.Right <= b.Right + 0.01f && a.Bottom <= b.Bottom + 0.01f;

        private static bool Apart(Box a, Box b) => a.Right <= b.Left + 0.01f || b.Right <= a.Left + 0.01f || a.Bottom <= b.Top + 0.01f || b.Bottom <= a.Top + 0.01f;
    }
}
