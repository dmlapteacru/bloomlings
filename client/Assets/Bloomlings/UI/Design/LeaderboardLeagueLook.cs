using System;
using System.Globalization;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>The Bloom League's rank tiers, each a shield of its own colour (the owner's word of 2026-12-16).</summary>
    public enum LeagueShield
    {
        Purple,
        Red,
        Blue,
        Green,
        Bronze,
    }

    /// <summary>
    /// The Leaderboard page as the owner asked on 2026-12-16 (<see cref="LeaderboardLeagueLook.Page"/>): the pages' header
    /// row with back at the left, the pages' wooden title sign in the middle (<see cref="Title"/>, the header's banner) and
    /// the blue info button at the right (where the Scene Album has All Scenes); under it the list of places (<see cref="List"/>), rows <see cref="RowHeight"/> tall
    /// <see cref="RowGap"/> apart, scrolling; and the player's own row pinned at the list's bottom (<see cref="Own"/>).
    /// </summary>
    public sealed record LeaderboardLeagueRegions(Box Safe, float W, PageHeader Header, Box Title, Box Info, Box List, Box Own, float RowHeight, float RowGap)
    {
        /// <summary>The room over the first row and under the last, so a shield standing out of its row is not cut.</summary>
        public float Pad => RowHeight * LeaderboardLeagueLook.ShieldRiseShare * 1.6f;

        /// <summary>The row of place <paramref name="index"/> (0 the first), the list scrolled by <paramref name="scroll"/>.</summary>
        public Box Row(int index, float scroll)
        {
            float top = List.Top + Pad + (index * (RowHeight + RowGap)) - scroll;
            return new Box(List.Left, top, List.Right, top + RowHeight);
        }

        /// <summary>The list's height for <paramref name="count"/> places, with room under the last for the pinned own row.</summary>
        public float ContentHeight(int count) =>
            count <= 0 ? 0f : (2f * Pad) + (count * RowHeight) + ((count - 1) * RowGap) + (List.Bottom - Own.Top);

        /// <summary>The furthest the list scrolls, its last place above the pinned own row.</summary>
        public float MaxScroll(int count) => Math.Max(0f, ContentHeight(count) - List.Height);
    }

    /// <summary>
    /// One row's parts (<see cref="LeaderboardLeagueLook.Row"/>), left to right: the rank's tab, the slab over the rest,
    /// the rank's number on the tab, the avatar, the name, the rank tier's shield (standing a little out of the row, its
    /// points in <see cref="Points"/> under the sprout and the laurels), and the level, its caption over its number.
    /// </summary>
    public sealed record LeagueRowParts(Box Row, Box Tab, Box Slab, Box Rank, Box Avatar, Box Name, Box Shield, Box Points, Box LevelCaption, Box Level);

    /// <summary>
    /// The Leaderboard page after the owner's word and pictures of 2026-12-16 ("the page's title, some solid colour, big
    /// rows of the users' places: the place's number, the avatar, the name, in our case shields of different colours for
    /// the top 1000 grouped by colour and rank, and the player's level; the points in the shield under the sprout and the
    /// laurels"): the page on one colour (<c>ui.leaderboard.bg</c>), the title on the pages' wooden sign (the owner's later word
    /// of that day: "the title must be the wooden plank we have on every page"), each place
    /// a big row with its rank on a coloured tab (gold, silver and bronze for the first three, <c>ui.leaderboard.tab*</c>),
    /// the avatar, the name, the shield of the rank's tier (<see cref="ShieldOf"/>: the owner's shield, its face in the
    /// tier's colour, <see cref="ShieldPicture"/>) with the season's Golden Sprouts written under its sprout, and the level.
    /// Places past <see cref="Top"/> show "1000+" and no shield. Engine-free.
    /// </summary>
    public static class LeaderboardLeagueLook
    {
        /// <summary>The places that hold a shield.</summary>
        public const int Top = 1000;

        /// <summary>The tiers by the last place each holds: 1–10 purple, 11–50 red, 51–100 blue, 101–500 green, 501–1000 bronze.</summary>
        public static readonly (int Last, LeagueShield Shield)[] Tiers =
        {
            (10, LeagueShield.Purple),
            (50, LeagueShield.Red),
            (100, LeagueShield.Blue),
            (500, LeagueShield.Green),
            (Top, LeagueShield.Bronze),
        };

        /// <summary>A row's height and the room between two, as shares of the safe width W (the reference's about 0.145 W).</summary>
        public const float RowShare = 0.15f, GapShare = 0.026f;

        /// <summary>The list's side margins and its room under the header and over the bottom menu, as shares of W.</summary>
        public const float SideShare = 0.025f, TopShare = 0.03f, BottomShare = 0.02f;

        /// <summary>The shield's height over its row's and how far it stands out over the row's top, as shares of the row's height.</summary>
        public const float ShieldShare = 1.12f, ShieldRiseShare = 0.1f;

        /// <summary>The owner's shield picture's width over its height (360 × 406).</summary>
        public const float ShieldAspect = 360f / 406f;

        /// <summary>
        /// The points' box in the shield, as shares of the picture: under the sprout and the laurels (they end at 0.47 of
        /// its height) and inside the face as it narrows toward the tip (<c>tools/leaderboard/prepare_shields.py</c>).
        /// </summary>
        public const float PointsLeft = 0.19f, PointsTop = 0.5f, PointsRight = 0.81f, PointsBottom = 0.79f;

        /// <summary>
        /// The page's lettering, the game's Lilita One: a rank, a name, the shield's points, the level's caption and its number.
        /// </summary>
        public static readonly TypeStyle RankType = new TypeStyle("type.shop.leaderboard_place", 56, true, false, 0, 22),
            NameType = new TypeStyle("type.shop.leaderboard_row_name", 46, true, false, 0, 22),
            PointsType = new TypeStyle("type.shop.leaderboard_points", 44, true, false, 0, 16),
            CaptionType = new TypeStyle("type.shop.leaderboard_caption", 28, true, false, 0, 14),
            LevelType = new TypeStyle("type.shop.leaderboard_level", 50, true, false, 0, 20);

        /// <summary>The tier of place <paramref name="rank"/>, or none past <see cref="Top"/> (or with no place).</summary>
        public static LeagueShield? ShieldOf(int rank)
        {
            if (rank < 1)
            {
                return null;
            }

            foreach ((int last, LeagueShield shield) in Tiers)
            {
                if (rank <= last)
                {
                    return shield;
                }
            }

            return null;
        }

        /// <summary>The tier's shield in the Decor folder: <c>leaderboard-shield-purple</c>, …</summary>
        public static string ShieldPicture(LeagueShield shield) => "leaderboard-shield-" + shield.ToString().ToLowerInvariant();

        /// <summary>The asset slot of a tier's shield.</summary>
        public static string ShieldSlot(LeagueShield shield) => "ui.leaderboard.shield." + shield.ToString().ToLowerInvariant();

        /// <summary>A place as the tab writes it: its number up to <see cref="Top"/>, "1000+" past it or with no place.</summary>
        public static string RankText(int rank) =>
            rank >= 1 && rank <= Top ? rank.ToString(CultureInfo.InvariantCulture) : Top.ToString(CultureInfo.InvariantCulture) + "+";

        /// <summary>The points as the shield writes them: the plain number, never below zero.</summary>
        public static string PointsText(double points) =>
            Math.Max(0L, (long)Math.Floor(points)).ToString(CultureInfo.InvariantCulture);

        /// <summary>The tab's colour: gold, silver and bronze for the first three, the player's green, else tan.</summary>
        public static Rgba TabColor(int rank, bool player) =>
            player ? DesignTokens.Colors.ButtonPrimary
            : rank == 1 ? DesignTokens.Colors.LeaderboardTabGold
            : rank == 2 ? DesignTokens.Colors.LeaderboardTabSilver
            : rank == 3 ? DesignTokens.Colors.LeaderboardTabBronze
            : DesignTokens.Colors.LeaderboardTab;

        /// <summary>
        /// The page in fractions of the safe width W: the pages' header (<see cref="ScreenLayout.PageHeader(Box)"/>) for
        /// its back button and its wooden sign in the middle (the title), the info button mirroring back at the right; the list from <see cref="TopShare"/> under the header to
        /// <see cref="BottomShare"/> over the bottom menu, <see cref="SideShare"/> in from the sides; the own row on its
        /// bottom, hiding the places that scroll under it.
        /// </summary>
        public static LeaderboardLeagueRegions Page(float width, float height, Insets insets)
        {
            Box safe = ScreenLayout.SafeArea(width, height, insets);
            float w = safe.Width;
            PageHeader header = ScreenLayout.PageHeader(safe);
            Box back = header.Back;
            Box info = Box.FromCenter(safe.Right - (back.CenterX - safe.Left), back.CenterY, back.Width, back.Height);
            Box title = header.Banner;
            float navTop = ScreenLayout.BottomNavTop(width, height, insets);
            var list = new Box(safe.Left + (SideShare * w), header.Row.Bottom + (TopShare * w), safe.Right - (SideShare * w), navTop - (BottomShare * w));
            float row = RowShare * w;
            float gap = GapShare * w;
            var own = new Box(list.Left, list.Bottom - row, list.Right, list.Bottom);
            return new LeaderboardLeagueRegions(safe, w, header, title, info, list, own, row, gap);
        }

        /// <summary>
        /// A row's parts in shares of its width and height: the tab over its left 0.12, the slab from 0.105 to its right
        /// end; the avatar 0.92 of the height from 0.022 past the tab; the name from 0.028 past the avatar to 0.02 before
        /// the shield; the shield <see cref="ShieldShare"/> of the height, standing <see cref="ShieldRiseShare"/> out over
        /// the row's top, centred at 0.765; the level from 0.855 to 0.985, its caption over the upper 0.42 of the height.
        /// </summary>
        public static LeagueRowParts Row(Box row)
        {
            float w = row.Width;
            float h = row.Height;
            var tab = new Box(row.Left, row.Top, row.Left + (0.12f * w), row.Bottom);
            var slab = new Box(row.Left + (0.105f * w), row.Top, row.Right, row.Bottom);
            Box rank = tab.Inset(tab.Width * 0.1f, h * 0.18f);
            float side = 0.92f * h;
            Box avatar = Box.FromCenter(tab.Right + (0.022f * w) + (side / 2f), row.CenterY, side, side);
            float shieldHeight = ShieldShare * h;
            float shieldWidth = shieldHeight * ShieldAspect;
            float shieldTop = row.Top - (ShieldRiseShare * h);
            var shield = new Box(row.Left + (0.765f * w) - (shieldWidth / 2f), shieldTop, row.Left + (0.765f * w) + (shieldWidth / 2f), shieldTop + shieldHeight);
            var name = new Box(avatar.Right + (0.028f * w), row.Top + (h * 0.12f), shield.Left - (0.02f * w), row.Bottom - (h * 0.12f));
            var level = new Box(row.Left + (0.855f * w), row.Top + (h * 0.1f), row.Left + (0.985f * w), row.Bottom - (h * 0.1f));
            var caption = new Box(level.Left, level.Top, level.Right, level.Top + (level.Height * 0.4f));
            var number = new Box(level.Left, caption.Bottom, level.Right, level.Bottom);
            return new LeagueRowParts(row, tab, slab, rank, avatar, name, shield, PointsBox(shield), caption, number);
        }

        /// <summary>The points' box in a shield drawn in <paramref name="shield"/> (<see cref="PointsLeft"/>, …).</summary>
        public static Box PointsBox(Box shield) =>
            new Box(
                shield.Left + (shield.Width * PointsLeft),
                shield.Top + (shield.Height * PointsTop),
                shield.Left + (shield.Width * PointsRight),
                shield.Top + (shield.Height * PointsBottom));
    }
}
