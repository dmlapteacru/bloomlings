using System.IO;
using System.Linq;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The Leaderboard page after the owner's word, pictures and mockup of 2026-12-16: the rank tiers and their badges, the
    /// player's note, the season's end, the places' texts, the page's layout on phones and a tablet, a row's parts and the
    /// owner's badges and background with their records.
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
        public void TheTopThousand_HoldFiveBadges_GroupedByRank_AndSilverPastIt()
        {
            (int Rank, LeagueBadge Badge)[] cases =
            {
                (1, LeagueBadge.Red), (10, LeagueBadge.Red), (11, LeagueBadge.Blue), (50, LeagueBadge.Blue),
                (51, LeagueBadge.Purple), (100, LeagueBadge.Purple), (101, LeagueBadge.Green), (500, LeagueBadge.Green),
                (501, LeagueBadge.Bronze), (1000, LeagueBadge.Bronze), (1001, LeagueBadge.Silver), (0, LeagueBadge.Silver), (-3, LeagueBadge.Silver),
            };
            foreach ((int rank, LeagueBadge badge) in cases)
            {
                Assert.That(LeaderboardLeagueLook.BadgeOf(rank), Is.EqualTo(badge), "place " + rank);
            }

            Assert.That(LeaderboardLeagueLook.Tiers.Select(t => t.Badge).Append(LeaderboardLeagueLook.Beyond).Distinct().Count(), Is.EqualTo(6), "a colour each");
            Assert.That(LeaderboardLeagueLook.Tiers.Last().Last, Is.EqualTo(LeaderboardLeagueLook.Top));
            Assert.That(LeaderboardLeagueLook.BadgePicture(LeagueBadge.Bronze), Is.EqualTo("leaderboard-badge-bronze"));
            Assert.That(LeaderboardLeagueLook.BadgeSlot(LeagueBadge.Red), Is.EqualTo("ui.leaderboard.badge.red"));
        }

        [Test]
        public void ThePlayersNote_CountsTheSproutsToTheTierAbove()
        {
            Assert.That(LeaderboardLeagueLook.NextTop(184), Is.EqualTo(100));
            Assert.That(LeaderboardLeagueLook.NextTop(101), Is.EqualTo(100));
            Assert.That(LeaderboardLeagueLook.NextTop(100), Is.EqualTo(50));
            Assert.That(LeaderboardLeagueLook.NextTop(11), Is.EqualTo(10));
            Assert.That(LeaderboardLeagueLook.NextTop(1000), Is.EqualTo(500));
            Assert.That(LeaderboardLeagueLook.NextTop(1001), Is.EqualTo(1000));
            Assert.That(LeaderboardLeagueLook.NextTop(0), Is.EqualTo(1000), "no place yet: the Top 1000");
            Assert.That(LeaderboardLeagueLook.NextTop(10), Is.Null, "none in the top 10");
            Assert.That(LeaderboardLeagueLook.NextTop(1), Is.Null);
            Assert.That(LeaderboardLeagueLook.SproutsTo(1820, 1904), Is.EqualTo(85), "one more than the place's points");
            Assert.That(LeaderboardLeagueLook.SproutsTo(1820.9, 1904.4), Is.EqualTo(85), "whole points");
            Assert.That(LeaderboardLeagueLook.SproutsTo(0, 40), Is.EqualTo(41));
            Assert.That(LeaderboardLeagueLook.SproutsTo(500, 500), Is.EqualTo(1), "a tie takes one more");
            Assert.That(LeaderboardLeagueLook.SproutsTo(600, 500), Is.EqualTo(1), "never below one");
        }

        [Test]
        public void TheSeason_EndsWithTheUtcMonth()
        {
            Assert.That(LeaderboardLeagueLook.SeasonEnd(new System.DateTime(2026, 12, 17, 0, 0, 0, System.DateTimeKind.Utc)), Is.EqualTo(new System.DateTime(2027, 1, 1, 0, 0, 0, System.DateTimeKind.Utc)));
            Assert.That(LeaderboardLeagueLook.SeasonEnd(new System.DateTime(2027, 2, 1, 0, 0, 0, System.DateTimeKind.Utc)), Is.EqualTo(new System.DateTime(2027, 3, 1, 0, 0, 0, System.DateTimeKind.Utc)));
            Assert.That(LeaderboardLeagueLook.SeasonEnd(new System.DateTime(2027, 2, 28, 23, 59, 59, System.DateTimeKind.Utc)), Is.EqualTo(new System.DateTime(2027, 3, 1, 0, 0, 0, System.DateTimeKind.Utc)));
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
            Assert.That(LeaderboardLeagueLook.TabColor(1, true), Is.EqualTo(DesignTokens.Colors.LeaderboardTabYou), "the player's tab green");
        }

        [Test]
        public void ThePage_TitleBetweenBackAndInfo_TheTimerUnderIt_BigRowsAboutNineAScreen_TheOwnRowOnTheListsBottom()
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
                Assert.That(r.Timer.Top, Is.GreaterThanOrEqualTo(r.Header.Row.Bottom), "the timer under the header's row");
                Assert.That(r.Timer.CenterX, Is.EqualTo(r.Safe.CenterX).Within(0.5f), "the timer in the middle");
                Assert.That(r.List.Top, Is.GreaterThan(r.Timer.Bottom));
                Assert.That(r.List.Top, Is.GreaterThan(r.Title.Bottom));
                Assert.That(r.List.Bottom, Is.LessThan(ScreenLayout.BottomNavTop(width, height, insets)), "the list over the bottom menu");
                Assert.That(r.Own.Bottom, Is.EqualTo(r.List.Bottom).Within(0.01f), "the own row on the list's bottom");
                Assert.That(r.Own.Height, Is.EqualTo(r.RowHeight).Within(0.01f));
                float rows = r.List.Height / (r.RowHeight + r.RowGap);
                Assert.That(rows, Is.InRange(6.5f, 12f), "big rows, about nine a screen on " + phone);
                Assert.That(r.Row(0, 0f).Top - r.Pad, Is.GreaterThanOrEqualTo(r.List.Top), "the first row is not cut");
                Box last = r.Row(LeaderboardLeagueLook.Top - 1, r.MaxScroll(LeaderboardLeagueLook.Top));
                Assert.That(last.Bottom, Is.LessThanOrEqualTo(r.Own.Top).And.GreaterThan(r.Own.Top - r.RowHeight), "scrolled to the end, the last place stands just above the own row on " + phone);
                Assert.That(r.MaxScroll(3), Is.EqualTo(0f), "three places never scroll");
            }
        }

        [Test]
        public void ARow_LeftToRight_TabAvatarNameBadgePointsLineLevel()
        {
            var row = new Box(22f, 400f, 1058f, 540f);
            LeagueRowParts parts = LeaderboardLeagueLook.Row(row);
            Assert.That(parts.Tab.Left, Is.EqualTo(row.Left));
            Assert.That(parts.Slab.Left, Is.LessThan(parts.Tab.Right), "the slab laid over the tab's edge");
            Assert.That(parts.Slab.Right, Is.EqualTo(row.Right));
            Assert.That(parts.Rank.Left, Is.GreaterThanOrEqualTo(parts.Tab.Left));
            Assert.That(parts.Rank.Right, Is.LessThanOrEqualTo(parts.Slab.Left), "the rank on the tab's visible part");
            Assert.That(parts.Avatar.Left, Is.GreaterThan(parts.Slab.Left));
            Assert.That(parts.Avatar.Height, Is.LessThan(row.Height));
            Assert.That(parts.Name.Left, Is.GreaterThan(parts.Avatar.Right));
            Box ring = LeaderboardLeagueLook.Ring(parts.Badge);
            Assert.That(parts.Name.Right, Is.LessThan(ring.Left), "the name ends before the badge");
            Assert.That(parts.Note.Top, Is.GreaterThan(parts.Name.Top).And.LessThan(parts.Name.Bottom), "the note in the name's lower half");
            Assert.That(ring.Height, Is.EqualTo(row.Height * LeaderboardLeagueLook.BadgeRingShare).Within(0.01f));
            Assert.That(ring.Width, Is.EqualTo(ring.Height).Within(0.5f), "the badge's ring is round");
            Assert.That(ring.CenterY, Is.EqualTo(row.CenterY).Within(0.5f), "the ring on the row's middle");
            Assert.That(parts.Badge.Top, Is.GreaterThanOrEqualTo(row.Top), "the crown stays in the row");
            Assert.That(parts.Badge.Width / parts.Badge.Height, Is.EqualTo(LeaderboardLeagueLook.BadgeAspect).Within(0.001f));
            Assert.That(parts.Points.Left, Is.GreaterThan(ring.Right), "the points beside the badge");
            Assert.That(parts.Divider.Left, Is.GreaterThanOrEqualTo(parts.Points.Right), "the line after the points");
            Assert.That(parts.Level.Left, Is.GreaterThan(parts.Divider.Right), "the level after the line");
            Assert.That(parts.Level.Right, Is.LessThan(row.Right));
            Assert.That(parts.LevelCaption.Bottom, Is.EqualTo(parts.Level.Top).Within(0.01f), "the caption over the level");
        }

        [Test]
        public void TheOwnersBadgesAndBackground_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            var files = System.Enum.GetValues(typeof(LeagueBadge)).Cast<LeagueBadge>()
                .Select(b => (Picture: LeaderboardLeagueLook.BadgePicture(b), File: LeaderboardLeagueLook.BadgePicture(b) + ".png", Slot: LeaderboardLeagueLook.BadgeSlot(b)))
                .Append((Picture: LeaderboardLeagueLook.BackgroundPicture, File: LeaderboardLeagueLook.BackgroundPicture + ".jpg", Slot: "ui.leaderboard.background"));
            foreach ((string picture, string file, string slot) in files)
            {
                Assert.That(File.Exists(Path.Combine(folder, file)), Is.True, file);
                Assert.That(notices, Does.Contain("| `client/Assets/Bloomlings/Art/Decor/Resources/Decor/" + file + "` |"), file);
                Assert.That(source, Does.Contain("`" + file + "`"), file);
                Assert.That(OwnerPictures.SlotOf(picture), Is.EqualTo(slot));
                Assert.That(AssetSlots.Has(slot), Is.True, picture);
            }

            Assert.That(Directory.GetFiles(folder, "leaderboard-shield-*"), Is.Empty, "the shields of the first try are gone");
            Assert.That(DesignTokens.Colors.All.Keys.Count(k => k.StartsWith("ui.leaderboard.", System.StringComparison.Ordinal)), Is.EqualTo(9));
        }
    }
}
