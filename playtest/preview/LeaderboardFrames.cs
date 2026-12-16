using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Services.Backend;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The Leaderboard page after the owner's word and pictures of 2026-12-16 (frames 540–544): the playtest's sample board
    /// at its top (purple shields), scrolled to the red and blue shields, to the green and bronze ones, to its end with the
    /// player's own row pinned at "1000+", and a board with the player in the list, their row green and none pinned.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> Leaderboard(ContentSet content)
        {
            DesignApp Open(SkiaPainter p, string data)
            {
                var app = new DesignApp(data, content, new Silence(), false);
                app.Meta.SkipTo(87);
                app.GoHome();
                app.OpenLeaderboard();
                Run(app, p, 0.4f);
                Expect(app.Screen == Design.Screen.Leaderboard, "the Leaderboard page is open");
                return app;
            }

            // The page scrolled so place <rank> is the list's first row.
            void ScrollTo(DesignApp app, SkiaPainter p, int rank)
            {
                LeaderboardLeagueRegions r = LeaderboardLeagueLook.Page(p.Width, p.Height, p.Insets);
                app.LeaderboardScrollOffset = r.Row(rank - 1, 0f).Top - r.List.Top - r.Pad;
                p.Slots.Clear();
                Run(app, p, 0.1f);
            }

            // The page's common parts, and the shields of these tiers (and only these) on its rows.
            void ExpectPage(DesignApp app, SkiaPainter p, string what, params LeagueShield[] shields)
            {
                Expect(p.Slots.Contains("ui.leaderboard.page") && Shows(p, PlaytestText.T("leaderboard.title")), what + ": the page's colour and its title");
                Expect(p.Slots.Contains("ui.info.round"), what + ": the info button");
                Expect(Shows(p, PlaytestText.T("leaderboard.level")), what + ": the level's caption");
                foreach (LeagueShield shield in Enum.GetValues(typeof(LeagueShield)))
                {
                    bool expected = shields.Contains(shield);
                    Expect(p.Slots.Contains(LeaderboardLeagueLook.ShieldSlot(shield)) == expected, what + ": the " + shield + " shield " + (expected ? "shows" : "does not show"));
                }

                LeaderboardLeagueRegions r = LeaderboardLeagueLook.Page(p.Width, p.Height, p.Insets);
                int shown = p.Texts.Count(t => t.Text == PlaytestText.T("leaderboard.level") && t.Box.CenterY > r.List.Top && t.Box.CenterY < r.List.Bottom);
                Expect(shown >= 7 && shown <= 12, what + ": about eight to eleven big rows a screen (" + shown + ")");
            }

            yield return new Fixture(540, "leaderboard-top", "Leaderboard: the sample board's first places, the player pinned at 1000+", (p, data) =>
            {
                DesignApp app = Open(p, data);
                p.Slots.Clear();
                Run(app, p, 0.1f);
                ExpectPage(app, p, "the top", LeagueShield.Purple);
                Expect(Shows(p, "1") && Shows(p, "2") && Shows(p, "3"), "the first three places on their gold, silver and bronze tabs");
                Expect(Shows(p, "1000+") && Shows(p, PlaytestText.T("leaderboard.you")) && Shows(p, "87"), "the player's own row pinned at 1000+ with their level");
            });

            yield return new Fixture(541, "leaderboard-red-blue", "Leaderboard: scrolled to the red and blue shields", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ScrollTo(app, p, 45);
                ExpectPage(app, p, "places 45 on", LeagueShield.Red, LeagueShield.Blue);
                Expect(Shows(p, "50") && Shows(p, "51"), "the last red place and the first blue one");
            });

            yield return new Fixture(542, "leaderboard-green-bronze", "Leaderboard: scrolled to the green and bronze shields", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ScrollTo(app, p, 496);
                ExpectPage(app, p, "places 496 on", LeagueShield.Green, LeagueShield.Bronze);
                Expect(Shows(p, "500") && Shows(p, "501"), "the last green place and the first bronze one");
            });

            yield return new Fixture(543, "leaderboard-end", "Leaderboard: the list's end above the pinned own row", (p, data) =>
            {
                DesignApp app = Open(p, data);
                LeaderboardLeagueRegions r = LeaderboardLeagueLook.Page(p.Width, p.Height, p.Insets);
                Drag(p, r.List.CenterX, r.List.CenterY, r.List.CenterX, r.List.CenterY - (r.W * 0.4f));
                Run(app, p, 0.1f);
                Expect(app.LeaderboardScrollOffset > 0f, "a drag scrolls the places");
                ScrollTo(app, p, LeaderboardLeagueLook.Top + 5);
                Expect(Math.Abs(app.LeaderboardScrollOffset - r.MaxScroll(LeaderboardLeagueLook.Top)) < 0.5f, "the list stops at its end");
                ExpectPage(app, p, "the end", LeagueShield.Bronze);
                Box last = p.Texts.Last(t => t.Text == "1000").Box;
                Expect(last.Bottom < r.Own.Top, "the thousandth place stands above the pinned own row");
                Expect(Shows(p, "1000+"), "the player's own row stays pinned");
            });

            yield return new Fixture(544, "leaderboard-you-in-list", "Leaderboard: the player in the list, their row green, none pinned", (p, data) =>
            {
                DesignApp app = Open(p, data);
                var rows = new List<LeaderboardEntry>();
                LeaderboardEntry you = new LeaderboardEntry(6, "You", 87, true, 2905);
                for (int rank = 1; rank <= 40; rank++)
                {
                    rows.Add(rank == 6 ? you : new LeaderboardEntry(rank, rank == 2 ? "AVeryLongGardenersNameThatMustNotCoverTheShield" : "Gardener " + rank, 400 - rank, false, 3600 - (rank * 120), new LeaderboardAppearance("avatar.sprig_default", rank % 3 == 0 ? "frame.flower_wreath" : null, null, null)));
                }

                app.PreviewLeaderboard = new LeaderboardPage(rows, you);
                p.Slots.Clear();
                Run(app, p, 0.1f);
                ExpectPage(app, p, "the player sixth", LeagueShield.Purple);
                Expect(p.Texts.Count(t => t.Text == PlaytestText.T("leaderboard.you")) == 1, "the player's row shows once, in the list");
                Expect(!Shows(p, "1000+"), "no row pinned at 1000+");
                Expect(Shows(p, "2905"), "the player's Golden Sprouts in their shield");
                Expect(p.Texts.Any(t => t.Text.EndsWith("…", StringComparison.Ordinal)), "a long name ends in an ellipsis before the shield");
            });
        }
    }
}
