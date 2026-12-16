using System;
using System.Globalization;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The Bloom League's rank tiers, each the owner's round badge of its own colour (2026-12-16): the crowned red one for
    /// places 1–10 down to the plain silver one past the top 1000.
    /// </summary>
    public enum LeagueBadge
    {
        Red,
        Blue,
        Purple,
        Green,
        Bronze,
        Silver,
    }

    /// <summary>
    /// The Leaderboard page after the owner's mockup of 2026-12-16 (<see cref="LeaderboardLeagueLook.Page"/>): the pages'
    /// header row with back at the left, the pages' wooden title sign in the middle (<see cref="Title"/>, the header's
    /// banner) and the blue info button at the right; under the sign the season's time left on a pill (<see cref="Timer"/>);
    /// under it the list of places (<see cref="List"/>), rows <see cref="RowHeight"/> tall <see cref="RowGap"/> apart,
    /// scrolling; and the player's own row pinned at the list's bottom (<see cref="Own"/>).
    /// </summary>
    public sealed record LeaderboardLeagueRegions(Box Safe, float W, PageHeader Header, Box Title, Box Info, Box Timer, Box List, Box Own, float RowHeight, float RowGap)
    {
        /// <summary>The room over the first row and under the last, so a raised row's lip and shadow are not cut.</summary>
        public float Pad => RowHeight * LeaderboardLeagueLook.PadShare;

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
    /// the rank's number on the tab, the avatar, the name (the player's own row: "You" over <see cref="Note"/>, how many
    /// Golden Sprouts to the next tier), the rank tier's round badge, the points beside it, the thin line before the level,
    /// and the level, its caption over its number.
    /// </summary>
    public sealed record LeagueRowParts(Box Row, Box Tab, Box Slab, Box Rank, Box Avatar, Box Name, Box Note, Box Badge, Box Points, Box Divider, Box LevelCaption, Box Level);

    /// <summary>
    /// The Leaderboard page after the owner's word and pictures of 2026-12-16 ("the page's title, big rows of the users'
    /// places: the place's number, the avatar, the name, … grouped by colour and rank, and the player's level") and the
    /// owner's mockup of that day ("updates for the leaderboard; without the switch to global or local"): the owner's
    /// blue page with rows of sprouts (<see cref="BackgroundPicture"/>, <c>ui.leaderboard.bg</c> its stand-in), the title on
    /// the pages' wooden sign (the owner: "for the pages' titles use 1", <c>ui9-sign-flowers</c>), the season's time left on a
    /// pill under it, each place a big row with its rank on a tab (gold, silver and bronze for the first three, the
    /// player's green, <c>ui.leaderboard.tab*</c>), the avatar, the name, the round badge of the rank's tier
    /// (<see cref="BadgeOf"/>, the owner's pictures, <see cref="BadgePicture"/>) with the season's Golden Sprouts beside it,
    /// a thin line and the level, "Level" over its number. Engine-free.
    /// </summary>
    public static class LeaderboardLeagueLook
    {
        /// <summary>The places ranked by number; past it a place shows "1000+".</summary>
        public const int Top = 1000;

        /// <summary>
        /// The tiers by the last place each holds: 1–10 red with the crown, 11–50 blue, 51–100 purple, 101–500 green,
        /// 501–1000 bronze; past them (or with no place yet) <see cref="Beyond"/>.
        /// </summary>
        public static readonly (int Last, LeagueBadge Badge)[] Tiers =
        {
            (10, LeagueBadge.Red),
            (50, LeagueBadge.Blue),
            (100, LeagueBadge.Purple),
            (500, LeagueBadge.Green),
            (Top, LeagueBadge.Bronze),
        };

        /// <summary>The badge past the top 1000: the owner's plain silver one.</summary>
        public const LeagueBadge Beyond = LeagueBadge.Silver;

        /// <summary>The owner's blue page with rows of sprouts in the Decor folder (841 × 1870), drawn to cover the screen.</summary>
        public const string BackgroundPicture = "leaderboard-background";

        /// <summary>The background's file, an opaque JPEG found by its name with the extension.</summary>
        public const string BackgroundFile = BackgroundPicture + ".jpg";

        /// <summary>A row's height and the room between two, as shares of the safe width W (the mockup's about 0.125 W).</summary>
        public const float RowShare = 0.13f, GapShare = 0.016f;

        /// <summary>The room over the first row and under the last, as a share of a row's height.</summary>
        public const float PadShare = 0.08f;

        /// <summary>The list's side margins and its room under the timer and over the bottom menu, as shares of W.</summary>
        public const float SideShare = 0.02f, TopShare = 0.025f, BottomShare = 0.02f;

        /// <summary>The timer pill's width and height and its room under the header's row, as shares of W (the mockup's).</summary>
        public const float TimerWidthShare = 0.42f, TimerHeightShare = 0.062f, TimerGapShare = 0.008f;

        /// <summary>
        /// The owner's badge pictures (<c>tools/leaderboard/prepare_badges.py</c>, 266 × 288, the six cut by one box): the
        /// width over the height, and the ring's top and bottom as shares of the height (the crowned one's crown rises over
        /// <see cref="BadgeRingTop"/>; the ring stands <see cref="BadgeRingSide"/> of the width in from either side).
        /// </summary>
        public const float BadgeAspect = 266f / 288f, BadgeRingTop = 0.098f, BadgeRingBottom = 0.993f, BadgeRingSide = 0.0145f;

        /// <summary>The badge's ring as a share of its row's height (the mockup's about 0.69).</summary>
        public const float BadgeRingShare = 0.68f;

        /// <summary>
        /// The page's lettering, the game's Lilita One: a rank, a name, the own row's note under "You", the points, the
        /// level's caption (upper case, as the mockup's) and its number.
        /// </summary>
        public static readonly TypeStyle RankType = new TypeStyle("type.shop.leaderboard_place", 56, true, false, 0, 22),
            NameType = new TypeStyle("type.shop.leaderboard_row_name", 46, true, false, 0, 22),
            NoteType = new TypeStyle("type.shop.leaderboard_note", 30, true, false, 0, 14),
            PointsType = new TypeStyle("type.shop.leaderboard_points", 50, true, false, 0, 18),
            CaptionType = new TypeStyle("type.shop.leaderboard_caption", 26, true, true, 0, 12),
            LevelType = new TypeStyle("type.shop.leaderboard_level", 46, true, false, 0, 18);

        /// <summary>The tier of place <paramref name="rank"/>: one of <see cref="Tiers"/>, else <see cref="Beyond"/>.</summary>
        public static LeagueBadge BadgeOf(int rank)
        {
            if (rank >= 1)
            {
                foreach ((int last, LeagueBadge badge) in Tiers)
                {
                    if (rank <= last)
                    {
                        return badge;
                    }
                }
            }

            return Beyond;
        }

        /// <summary>
        /// The last place of the tier over <paramref name="rank"/>'s, the player's next goal ("85 to Top 100"): 1000 past the
        /// top or with no place, 500 for places 501–1000, …, 10 for places 11–50; none in the top 10.
        /// </summary>
        public static int? NextTop(int rank)
        {
            if (rank < 1 || rank > Top)
            {
                return Top;
            }

            int? above = null;
            foreach ((int last, LeagueBadge _) in Tiers)
            {
                if (rank <= last)
                {
                    return above;
                }

                above = last;
            }

            return above;
        }

        /// <summary>The Golden Sprouts that take <paramref name="own"/> past <paramref name="atPlace"/>'s: one more than its whole points.</summary>
        public static long SproutsTo(double own, double atPlace) =>
            Math.Max(1L, (long)Math.Floor(atPlace) - Math.Max(0L, (long)Math.Floor(own)) + 1L);

        /// <summary>The tier's badge in the Decor folder: <c>leaderboard-badge-red</c>, …</summary>
        public static string BadgePicture(LeagueBadge badge) => "leaderboard-badge-" + badge.ToString().ToLowerInvariant();

        /// <summary>The asset slot of a tier's badge.</summary>
        public static string BadgeSlot(LeagueBadge badge) => "ui.leaderboard.badge." + badge.ToString().ToLowerInvariant();

        /// <summary>A place as the tab writes it: its number up to <see cref="Top"/>, "1000+" past it or with no place.</summary>
        public static string RankText(int rank) =>
            rank >= 1 && rank <= Top ? rank.ToString(CultureInfo.InvariantCulture) : Top.ToString(CultureInfo.InvariantCulture) + "+";

        /// <summary>The points as the row writes them: the plain number, never below zero.</summary>
        public static string PointsText(double points) =>
            Math.Max(0L, (long)Math.Floor(points)).ToString(CultureInfo.InvariantCulture);

        /// <summary>The tab's colour: gold, silver and bronze for the first three, the player's green, else a deeper cream.</summary>
        public static Rgba TabColor(int rank, bool player) =>
            player ? DesignTokens.Colors.LeaderboardTabYou
            : rank == 1 ? DesignTokens.Colors.LeaderboardTabGold
            : rank == 2 ? DesignTokens.Colors.LeaderboardTabSilver
            : rank == 3 ? DesignTokens.Colors.LeaderboardTabBronze
            : DesignTokens.Colors.LeaderboardTab;

        /// <summary>The end of the season holding <paramref name="utc"/>: a season is a UTC calendar month (the owner's Golden Sprouts plan).</summary>
        public static DateTime SeasonEnd(DateTime utc)
        {
            var month = new DateTime(utc.Year, utc.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            return month.AddMonths(1);
        }

        /// <summary>
        /// The page in fractions of the safe width W: the pages' header (<see cref="ScreenLayout.PageHeader(Box)"/>) for
        /// its back button and its wooden sign in the middle (the title), the info button mirroring back at the right; the
        /// timer pill <see cref="TimerGapShare"/> under the header's row; the list from <see cref="TopShare"/> under the timer
        /// to <see cref="BottomShare"/> over the bottom menu, <see cref="SideShare"/> in from the sides; the own row on its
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
            float timerTop = header.Row.Bottom + (TimerGapShare * w);
            var timer = new Box(safe.CenterX - (TimerWidthShare * w / 2f), timerTop, safe.CenterX + (TimerWidthShare * w / 2f), timerTop + (TimerHeightShare * w));
            float navTop = ScreenLayout.BottomNavTop(width, height, insets);
            var list = new Box(safe.Left + (SideShare * w), timer.Bottom + (TopShare * w), safe.Right - (SideShare * w), navTop - (BottomShare * w));
            float row = RowShare * w;
            float gap = GapShare * w;
            var own = new Box(list.Left, list.Bottom - row, list.Right, list.Bottom);
            return new LeaderboardLeagueRegions(safe, w, header, title, info, timer, list, own, row, gap);
        }

        /// <summary>
        /// A row's parts in shares of its width and height, after the owner's mockup: the tab over its left 0.135, the slab
        /// from 0.12 to its right end, the rank in the tab's visible part; the avatar 0.88 of the height from 0.015 past the
        /// slab's edge; the name from 0.028 past the avatar to 0.02 before the badge (the own row's note under it); the
        /// badge's ring <see cref="BadgeRingShare"/> of the height, centred at 0.6; the points from 0.655 to 0.83; a thin line
        /// at 0.845; the level from 0.86 to 0.985, its caption over the upper part.
        /// </summary>
        public static LeagueRowParts Row(Box row)
        {
            float w = row.Width;
            float h = row.Height;
            var tab = new Box(row.Left, row.Top, row.Left + (0.135f * w), row.Bottom);
            var slab = new Box(row.Left + (0.12f * w), row.Top, row.Right, row.Bottom);
            var rank = new Box(row.Left + (0.012f * w), row.Top + (h * 0.18f), slab.Left - (0.008f * w), row.Bottom - (h * 0.18f));
            float side = 0.88f * h;
            Box avatar = Box.FromCenter(slab.Left + (0.015f * w) + (side / 2f), row.CenterY, side, side);
            float ring = BadgeRingShare * h;
            float badgeHeight = ring / (BadgeRingBottom - BadgeRingTop);
            float badgeWidth = badgeHeight * BadgeAspect;
            float ringCenter = (BadgeRingTop + BadgeRingBottom) / 2f;
            float badgeTop = row.CenterY - (badgeHeight * ringCenter);
            float badgeX = row.Left + (0.6f * w);
            var badge = new Box(badgeX - (badgeWidth / 2f), badgeTop, badgeX + (badgeWidth / 2f), badgeTop + badgeHeight);
            var name = new Box(avatar.Right + (0.028f * w), row.Top + (h * 0.12f), badgeX - (ring / 2f) - (0.02f * w), row.Bottom - (h * 0.12f));
            var note = new Box(name.Left, row.CenterY + (h * 0.02f), name.Right, row.Bottom - (h * 0.12f));
            var points = new Box(badgeX + (ring / 2f) + (0.012f * w), row.Top + (h * 0.14f), row.Left + (0.83f * w), row.Bottom - (h * 0.14f));
            float lineWidth = Math.Max(1f, 0.0028f * w);
            var divider = new Box(row.Left + (0.845f * w) - (lineWidth / 2f), row.Top + (h * 0.24f), row.Left + (0.845f * w) + (lineWidth / 2f), row.Bottom - (h * 0.24f));
            var level = new Box(row.Left + (0.86f * w), row.Top + (h * 0.14f), row.Left + (0.985f * w), row.Bottom - (h * 0.12f));
            var caption = new Box(level.Left, level.Top, level.Right, level.Top + (level.Height * 0.36f));
            var number = new Box(level.Left, caption.Bottom, level.Right, level.Bottom);
            return new LeagueRowParts(row, tab, slab, rank, avatar, name, note, badge, points, divider, caption, number);
        }

        /// <summary>The badge's ring in a badge drawn in <paramref name="badge"/> (the crown, if any, over its top).</summary>
        public static Box Ring(Box badge) =>
            new Box(
                badge.Left + (badge.Width * BadgeRingSide),
                badge.Top + (badge.Height * BadgeRingTop),
                badge.Right - (badge.Width * BadgeRingSide),
                badge.Top + (badge.Height * BadgeRingBottom));
    }
}
