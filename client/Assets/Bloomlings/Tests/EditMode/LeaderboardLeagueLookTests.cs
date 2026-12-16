using System.IO;
using System.Linq;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The Leaderboard page after the owner's word and pictures of 2026-12-16: the rank tiers and their shields, the places'
    /// texts, the page's layout on phones and a tablet, a row's parts and the owner's shields with their records.
    /// </summary>
    public class LeaderboardLeagueLookTests
    {
        private static readonly (float Width, float Height, Insets Insets)[] Phones =
        {
            (1080f, 2340f, new Insets(110f, 63f)),
            (1080f, 1920f, new Insets(0f, 0f)),
            (1080f, 2520f, new Insets(120f, 60f)),
            (1440f, 3200f, new Insets(140f, 80f)),
        };

        [Test]
        public void TheTopThousand_HoldFiveShields_GroupedByRank()
        {
            (int Rank, LeagueShield? Shield)[] cases =
            {
                (1, LeagueShield.Purple), (10, LeagueShield.Purple), (11, LeagueShield.Red), (50, LeagueShield.Red),
                (51, LeagueShield.Blue), (100, LeagueShield.Blue), (101, LeagueShield.Green), (500, LeagueShield.Green),
                (501, LeagueShield.Bronze), (1000, LeagueShield.Bronze), (1001, null), (0, null), (-3, null),
            };
            foreach ((int rank, LeagueShield? shield) in cases)
            {
                Assert.That(LeaderboardLeagueLook.ShieldOf(rank), Is.EqualTo(shield), "place " + rank);
            }

            Assert.That(LeaderboardLeagueLook.Tiers.Select(t => t.Shield).Distinct().Count(), Is.EqualTo(5), "a colour each");
            Assert.That(LeaderboardLeagueLook.Tiers.Last().Last, Is.EqualTo(LeaderboardLeagueLook.Top));
            Assert.That(LeaderboardLeagueLook.ShieldPicture(LeagueShield.Bronze), Is.EqualTo("leaderboard-shield-bronze"));
            Assert.That(LeaderboardLeagueLook.ShieldSlot(LeagueShield.Purple), Is.EqualTo("ui.leaderboard.shield.purple"));
        }

        [Test]
        public void APlace_ShowsItsNumber_Or1000PlusPastTheTop_AndThePointsWhole()
        {
            Assert.That(LeaderboardLeagueLook.RankText(1), Is.EqualTo("1"));
            Assert.That(LeaderboardLeagueLook.RankText(1000), Is.EqualTo("1000"));
            Assert.That(LeaderboardLeagueLook.RankText(1001), Is.EqualTo("1000+"));
            Assert.That(LeaderboardLeagueLook.RankText(0), Is.EqualTo("1000+"), "no place yet");
            Assert.That(LeaderboardLeagueLook.PointsText(3595.7), Is.EqualTo("3595"));
            Assert.That(LeaderboardLeagueLook.PointsText(-4), Is.EqualTo("0"));
            Assert.That(LeaderboardLeagueLook.TabColor(1, false), Is.EqualTo(DesignTokens.Colors.LeaderboardTabGold));
            Assert.That(LeaderboardLeagueLook.TabColor(2, false), Is.EqualTo(DesignTokens.Colors.LeaderboardTabSilver));
            Assert.That(LeaderboardLeagueLook.TabColor(3, false), Is.EqualTo(DesignTokens.Colors.LeaderboardTabBronze));
            Assert.That(LeaderboardLeagueLook.TabColor(4, false), Is.EqualTo(DesignTokens.Colors.LeaderboardTab));
            Assert.That(LeaderboardLeagueLook.TabColor(1, true), Is.EqualTo(DesignTokens.Colors.ButtonPrimary), "the player's tab green");
        }

        [Test]
        public void ThePage_TitleBetweenBackAndInfo_BigRowsAboutNineAScreen_TheOwnRowOnTheListsBottom()
        {
            foreach ((float width, float height, Insets insets) in Phones)
            {
                LeaderboardLeagueRegions r = LeaderboardLeagueLook.Page(width, height, insets);
                string phone = width + "×" + height;
                Assert.That(r.Info.Width, Is.EqualTo(r.Header.Back.Width).Within(0.01f));
                Assert.That(r.Info.CenterY, Is.EqualTo(r.Header.Back.CenterY).Within(0.01f), "info on back's line");
                Assert.That(r.Safe.Right - r.Info.Right, Is.EqualTo(r.Header.Back.Left - r.Safe.Left).Within(0.5f), "info mirrors back");
                Assert.That(r.Title, Is.EqualTo(r.Header.Banner), "the title on the pages' wooden sign");
                Assert.That(r.Title.Left, Is.GreaterThan(r.Header.Back.Right));
                Assert.That(r.Title.Right, Is.LessThan(r.Info.Left));
                Assert.That(r.Title.CenterX, Is.EqualTo(r.Safe.CenterX).Within(0.5f), "the title in the middle");
                Assert.That(r.List.Top, Is.GreaterThan(r.Title.Bottom));
                Assert.That(r.List.Bottom, Is.LessThan(ScreenLayout.BottomNavTop(width, height, insets)), "the list over the bottom menu");
                Assert.That(r.Own.Bottom, Is.EqualTo(r.List.Bottom).Within(0.01f), "the own row on the list's bottom");
                Assert.That(r.Own.Height, Is.EqualTo(r.RowHeight).Within(0.01f));
                float rows = r.List.Height / (r.RowHeight + r.RowGap);
                Assert.That(rows, Is.InRange(6.5f, 12f), "big rows, about nine a screen on " + phone);
                Assert.That(r.Row(0, 0f).Top - (r.RowHeight * LeaderboardLeagueLook.ShieldRiseShare), Is.GreaterThanOrEqualTo(r.List.Top), "the first shield is not cut");
                Box last = r.Row(LeaderboardLeagueLook.Top - 1, r.MaxScroll(LeaderboardLeagueLook.Top));
                Assert.That(last.Bottom, Is.LessThanOrEqualTo(r.Own.Top).And.GreaterThan(r.Own.Top - r.RowHeight), "scrolled to the end, the last place stands just above the own row on " + phone);
                Assert.That(r.MaxScroll(3), Is.EqualTo(0f), "three places never scroll");
            }
        }

        [Test]
        public void ARow_LeftToRight_TabAvatarNameShieldLevel_ThePointsUnderTheSprout()
        {
            var row = new Box(27f, 400f, 1053f, 562f);
            LeagueRowParts parts = LeaderboardLeagueLook.Row(row);
            Assert.That(parts.Tab.Left, Is.EqualTo(row.Left));
            Assert.That(parts.Slab.Left, Is.LessThan(parts.Tab.Right), "the slab laid over the tab's edge");
            Assert.That(parts.Slab.Right, Is.EqualTo(row.Right));
            Assert.That(parts.Rank.Left, Is.GreaterThanOrEqualTo(parts.Tab.Left));
            Assert.That(parts.Rank.Right, Is.LessThanOrEqualTo(parts.Tab.Right));
            Assert.That(parts.Avatar.Left, Is.GreaterThan(parts.Tab.Right));
            Assert.That(parts.Avatar.Height, Is.LessThan(row.Height));
            Assert.That(parts.Name.Left, Is.GreaterThan(parts.Avatar.Right));
            Assert.That(parts.Name.Right, Is.LessThan(parts.Shield.Left), "the name ends before the shield");
            Assert.That(parts.Shield.Right, Is.LessThan(parts.Level.Left));
            Assert.That(parts.Level.Right, Is.LessThan(row.Right));
            Assert.That(parts.Shield.Top, Is.LessThan(row.Top), "the shield stands out over the row's top");
            Assert.That(parts.Shield.Width / parts.Shield.Height, Is.EqualTo(LeaderboardLeagueLook.ShieldAspect).Within(0.001f));
            Assert.That(parts.Points.Top, Is.GreaterThan(parts.Shield.Top + (parts.Shield.Height * 0.47f)), "the points under the sprout and the laurels");
            Assert.That(parts.Points.Bottom, Is.LessThan(parts.Shield.Bottom));
            Assert.That(parts.Points.Left, Is.GreaterThan(parts.Shield.Left));
            Assert.That(parts.Points.Right, Is.LessThan(parts.Shield.Right));
            Assert.That(parts.LevelCaption.Bottom, Is.EqualTo(parts.Level.Top).Within(0.01f), "the caption over the level");
        }

        [Test]
        public void TheOwnersShields_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            foreach (LeagueShield shield in System.Enum.GetValues(typeof(LeagueShield)))
            {
                string picture = LeaderboardLeagueLook.ShieldPicture(shield);
                string file = picture + ".png";
                Assert.That(File.Exists(Path.Combine(folder, file)), Is.True, file);
                Assert.That(notices, Does.Contain("| `client/Assets/Bloomlings/Art/Decor/Resources/Decor/" + file + "` |"), file);
                Assert.That(source, Does.Contain("`" + file + "`"), file);
                Assert.That(OwnerPictures.SlotOf(picture), Is.EqualTo(LeaderboardLeagueLook.ShieldSlot(shield)));
                Assert.That(AssetSlots.Has(LeaderboardLeagueLook.ShieldSlot(shield)), Is.True, picture);
            }

            Assert.That(DesignTokens.Colors.All.Keys.Count(k => k.StartsWith("ui.leaderboard.", System.StringComparison.Ordinal)), Is.EqualTo(5));
        }
    }
}
