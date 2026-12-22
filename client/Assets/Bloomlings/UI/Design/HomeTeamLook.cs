using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A hero standing on the screen: its feet's middle, its height and width there, and its spot's order (0 in front).</summary>
    public readonly struct TeamPlace
    {
        public TeamPlace(int hero, int order, float x, float y, float width, float height)
        {
            Hero = hero;
            Order = order;
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public int Hero { get; }

        public int Order { get; }

        public float X { get; }

        public float Y { get; }

        public float Width { get; }

        public float Height { get; }

        /// <summary>The standing box (feet on its bottom).</summary>
        public Box Box => new Box(X - (Width / 2f), Y - Height, X + (Width / 2f), Y);

        /// <summary>This place moved <paramref name="t"/> of the way to <paramref name="to"/>.</summary>
        public TeamPlace Toward(TeamPlace to, float t) => new TeamPlace(to.Hero, to.Order,
            X + ((to.X - X) * t), Y + ((to.Y - Y) * t), Width + ((to.Width - Width) * t), Height + ((to.Height - Height) * t));
    }

    /// <summary>
    /// The editor's regions on the screen (the mockup's "My Glade"): the title, the row of badges in its blue glass, each
    /// badge, the hint under them, the field the heroes stand in, the panel at the bottom with the hero's name, Swap (the
    /// owner's word of 2026-12-17) and Remove, the skin cards' row, Cancel and Done, the toast's place, and the mockup's scale
    /// (screen pixels a page unit).
    /// </summary>
    public sealed record TeamEditorRegions(float K, Box Title, Box Glass, IReadOnlyList<Box> Badges, float HintY, float HintHeight,
        Box Field, Box Panel, Box Name, Box Swap, Box Remove, Box Cards, Box Cancel, Box Done, float ToastY);

    /// <summary>
    /// Home's team on the screen (the owner's mockup of 2026-12-17, a 684 × 1536 page): the heroes' places on Home (their feet
    /// on Play's top, as high as the room under the bar allows) and in the editor, the editor's regions, the transition's
    /// curve, and the badge's and skin card's sizes. Engine-free: the playtest draws with it.
    /// </summary>
    public static class HomeTeamLook
    {
        /// <summary>The mockup page's height; its width is <see cref="HomeTeamLineup.PageWidth"/>.</summary>
        public const float PageHeight = 1536f;

        /// <summary>The mockup's Home: the bar's bottom and Play's top, the heroes standing between.</summary>
        public const float HomeBar = 324f, HomePlay = 1156f;

        /// <summary>The mockup's editor: the status band over the title, the hint's bottom, the panel's top, Done's bottom (and the margin under it).</summary>
        public const float EditStatus = 62f, EditHint = 427f, EditPanel = 1081f, EditBottom = 1519f;

        /// <summary>How long a change of the team glides (the mockup's 330 ms, smoothstep).</summary>
        public const float GlideSeconds = 0.33f;

        /// <summary>How long a toast shows (the mockup's 2 s).</summary>
        public const float ToastSeconds = 2f;

        /// <summary>The glide's progress <paramref name="seconds"/> after a change: smoothstep over <see cref="GlideSeconds"/>.</summary>
        public static float Glide(float seconds)
        {
            float v = Math.Max(0f, Math.Min(1f, seconds / GlideSeconds));
            return v * v * (3f - (2f * v));
        }

        /// <summary>
        /// The heroes' places on Home: the mockup's spots, its page across the screen's width, its feet line on
        /// <paramref name="playTop"/>, squeezed (sizes and heights) when the room under <paramref name="barBottom"/> is
        /// shorter than the mockup's. <paramref name="aspect"/> gives a hero's picture's width to its height.
        /// </summary>
        public static IReadOnlyList<TeamPlace> Home(HomeTeam team, float screenWidth, float barBottom, float playTop, Func<int, float> aspect) =>
            Places(team, false, screenWidth, barBottom, playTop, HomeBar, HomePlay, aspect);

        /// <summary>The heroes' places in the editor's field (<see cref="TeamEditorRegions.Field"/>).</summary>
        public static IReadOnlyList<TeamPlace> Editor(HomeTeam team, TeamEditorRegions regions, float screenWidth, Func<int, float> aspect) =>
            Places(team, true, screenWidth, regions.Field.Top, regions.Field.Bottom, EditHint, EditPanel, aspect);

        private static IReadOnlyList<TeamPlace> Places(HomeTeam team, bool edit, float width, float top, float bottom, float pageTop, float pageBottom, Func<int, float> aspect)
        {
            float k = width / HomeTeamLineup.PageWidth;
            float s = Math.Max(0.4f, Math.Min(1f, (bottom - top) / Math.Max(1f, (pageBottom - pageTop) * k)));
            IReadOnlyList<TeamSpot> spots = HomeTeamLineup.Spots(team, edit);
            var places = new List<TeamPlace>(spots.Count);
            for (int i = 0; i < spots.Count; i++)
            {
                TeamSpot spot = spots[i];
                (float x, float y, float w, float h) = HomeTeamLineup.Stand(spot, aspect(spot.Hero), edit, spots.Count);
                float cx = (width / 2f) + ((x - (HomeTeamLineup.PageWidth / 2f)) * k);
                float feet = bottom - ((pageBottom - y) * k * s);
                places.Add(new TeamPlace(spot.Hero, i, cx, feet, w * k * s, h * k * s));
            }

            return places;
        }

        /// <summary>The places far to near (the front one last), so a nearer hero covers a farther one.</summary>
        public static IReadOnlyList<TeamPlace> FarToNear(IReadOnlyList<TeamPlace> places)
        {
            var list = new List<TeamPlace>(places);
            list.Sort((a, b) => a.Y != b.Y ? a.Y.CompareTo(b.Y) : b.Order.CompareTo(a.Order));
            return list;
        }

        /// <summary>
        /// The editor's regions on a screen (<paramref name="screen"/>, its safe area <paramref name="safe"/>): the top part
        /// from the safe top (the mockup's status band left out), the panel's from the safe bottom, the field between.
        /// </summary>
        public static TeamEditorRegions Regions(Box screen, Box safe)
        {
            float k = screen.Width / HomeTeamLineup.PageWidth;
            float Top(float y) => safe.Top + ((y - EditStatus) * k);
            float Bottom(float y) => safe.Bottom - ((EditBottom - y) * k);
            float X(float x) => screen.Left + (x * k);
            Box Page(float x, float y, float w, float h, bool fromBottom) =>
                new Box(X(x), fromBottom ? Bottom(y) : Top(y), X(x + w), (fromBottom ? Bottom(y) : Top(y)) + (h * k));

            var title = new Box(screen.Left, Top(122f - 40f), screen.Right, Top(122f + 40f));
            Box glass = Page(38f, 193f, 608f, 156f, false);
            var badges = new List<Box>(HomeTeamCatalog.Count);
            int count = HomeTeamCatalog.Count;

            // The mockup's four, 150 apart; more share the same glass closer together and a little smaller.
            float step = Math.Min(150f, 600f / count), size = Math.Min(112f, step - 22f);
            for (int i = 0; i < count; i++)
            {
                badges.Add(Box.FromCenter(X(342f + ((i - ((count - 1) / 2f)) * step)), Top(269f), size * k, size * k));
            }

            float panelTop = Bottom(EditPanel);
            var field = new Box(screen.Left, Top(EditHint), screen.Right, panelTop);
            var panel = new Box(screen.Left, panelTop, screen.Right, Math.Max(screen.Bottom, Bottom(PageHeight)));
            return new TeamEditorRegions(k, title, glass, badges, Top(397.5f), 55f * k, field, panel,
                Page(43f, 1112f, 200f, 56f, true), Page(255f, 1106f, 156f, 65f, true), Page(423f, 1106f, 220f, 65f, true), Page(32f, 1202f, 620f, 180f, true),
                Page(35f, 1412f, 232f, 85f, true), Page(287f, 1412f, 362f, 85f, true), Top(472f));
        }

        /// <summary>A badge's box: a little larger when its hero is selected (the mockup's 65 over 56).</summary>
        public static Box Badge(Box badge, bool selected) => selected ? Box.FromCenter(badge.CenterX, badge.CenterY, badge.Width * 65f / 56f, badge.Height * 65f / 56f) : badge;

        /// <summary>The skin cards in their row: as wide as the mockup's (174 at most, 13 apart), centered.</summary>
        public static IReadOnlyList<Box> Cards(Box row, int count, float k)
        {
            float gap = 13f * k;
            float w = Math.Min(174f * k, (row.Width - ((count - 1) * gap)) / Math.Max(1, count));
            float left = row.CenterX - (((w + gap) * count) - gap) / 2f;
            var cards = new List<Box>(count);
            for (int i = 0; i < count; i++)
            {
                float x = left + (i * (w + gap));
                cards.Add(new Box(x, row.Top, x + w, row.Bottom));
            }

            return cards;
        }
    }
}
