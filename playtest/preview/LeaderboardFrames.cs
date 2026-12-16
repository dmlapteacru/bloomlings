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
    /// The Leaderboard page after the owner's word, pictures and mockup of 2026-12-16 (frames 540–545): the playtest's sample
    /// board at its top (the crowned red badges), scrolled to the blue and purple badges, to the green and bronze ones, to its
    /// end with the player's own row pinned at "1000+" in silver, a board with the player in the list, their row green and
    /// none pinned, and the mockup's: the player pinned at 184, "You" over the Golden Sprouts to the Top 100.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> Leaderboard(ContentSet content)
        {
            DesignApp Open(SkiaPainter p, string data)
            {
                var app = new DesignApp(data, content, new Silence(), false);
                app.LocalClock = () => new DateTime(2026, 12, 17, 0, 0, 0, DateTimeKind.Utc);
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

            // The page's common parts, and the badges of these tiers (and only these) on its rows; the eleventh place's blue
            // badge peeks in at the list's top on a long phone only (maybeBlue).
            void ExpectPage(DesignApp app, SkiaPainter p, string what, params LeagueBadge[] badges) => ExpectTiers(app, p, what, false, badges);

            void ExpectTiers(DesignApp app, SkiaPainter p, string what, bool maybeBlue, params LeagueBadge[] badges)
            {
                Expect(p.Slots.Contains("ui.leaderboard.page") && Shows(p, PlaytestText.T("leaderboard.title")), what + ": the page and its title");
                Expect(p.Slots.Contains("ui.leaderboard.background") && p.Slots.Contains("ui.skin.sign"), what + ": the owner's blue page and the pages' wooden sign");
                Expect(p.Slots.Contains("ui.info.round"), what + ": the info button");
                Expect(p.Slots.Contains("ui.offer.timer") && p.Texts.Any(t => t.Text.StartsWith(PlaytestText.F("offer.ends_in", string.Empty), StringComparison.Ordinal)), what + ": the season's time left under the title");
                Expect(Shows(p, PlaytestText.F("offer.ends_in", "15d 00h")), what + ": the season ends with the month (UTC)");
                Expect(Shows(p, PlaytestText.T("leaderboard.level").ToUpperInvariant()), what + ": the level's caption");
                foreach (LeagueBadge badge in Enum.GetValues(typeof(LeagueBadge)))
                {
                    if (maybeBlue && badge == LeagueBadge.Blue)
                    {
                        continue;
                    }

                    bool expected = badges.Contains(badge);
                    Expect(p.Slots.Contains(LeaderboardLeagueLook.BadgeSlot(badge)) == expected, what + ": the " + badge + " badge " + (expected ? "shows" : "does not show"));
                }

                LeaderboardLeagueRegions r = LeaderboardLeagueLook.Page(p.Width, p.Height, p.Insets);
                int shown = p.Texts.Count(t => t.Text == PlaytestText.T("leaderboard.level").ToUpperInvariant() && t.Box.CenterY > r.List.Top && t.Box.CenterY < r.List.Bottom);
                Expect(shown >= 7 && shown <= 12, what + ": about eight to eleven big rows a screen (" + shown + ")");
            }

            yield return new Fixture(540, "leaderboard-top", "Leaderboard: the sample board's first places, the player pinned at 1000+", (p, data) =>
            {
                DesignApp app = Open(p, data);
                p.Slots.Clear();
                Run(app, p, 0.1f);
                ExpectTiers(app, p, "the top", true, LeagueBadge.Red, LeagueBadge.Silver);
                Expect(Shows(p, "1") && Shows(p, "2") && Shows(p, "3"), "the first three places on their gold, silver and bronze tabs");
                Expect(Shows(p, "1000+") && Shows(p, PlaytestText.T("leaderboard.you")) && Shows(p, "87"), "the player's own row pinned at 1000+ with their level");
                Expect(p.Texts.Any(t => t.Text.EndsWith(" Top 1000", StringComparison.Ordinal)), "the player's note: the Golden Sprouts to the Top 1000");
            });

            yield return new Fixture(541, "leaderboard-blue-purple", "Leaderboard: scrolled to the blue and purple badges", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ScrollTo(app, p, 45);
                ExpectPage(app, p, "places 45 on", LeagueBadge.Blue, LeagueBadge.Purple, LeagueBadge.Silver);
                Expect(Shows(p, "50") && Shows(p, "51"), "the last blue place and the first purple one");
            });

            yield return new Fixture(542, "leaderboard-green-bronze", "Leaderboard: scrolled to the green and bronze badges", (p, data) =>
            {
                DesignApp app = Open(p, data);
                ScrollTo(app, p, 496);
                ExpectPage(app, p, "places 496 on", LeagueBadge.Green, LeagueBadge.Bronze, LeagueBadge.Silver);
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
                ExpectPage(app, p, "the end", LeagueBadge.Bronze, LeagueBadge.Silver);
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
                    rows.Add(rank == 6 ? you : new LeaderboardEntry(rank, rank == 2 ? "AVeryLongGardenersNameThatMustNotCoverTheBadge" : "Gardener " + rank, 400 - rank, false, 3600 - (rank * 120), new LeaderboardAppearance("avatar.sprig_default", rank % 3 == 0 ? "frame.flower_wreath" : null, null, null)));
                }

                app.PreviewLeaderboard = new LeaderboardPage(rows, you);
                p.Slots.Clear();
                Run(app, p, 0.1f);
                ExpectTiers(app, p, "the player sixth", true, LeagueBadge.Red);
                Expect(p.Texts.Count(t => t.Text == PlaytestText.T("leaderboard.you")) == 1, "the player's row shows once, in the list");
                Expect(!Shows(p, "1000+"), "no row pinned at 1000+");
                Expect(Shows(p, "2905"), "the player's Golden Sprouts beside their badge");
                Expect(!p.Texts.Any(t => t.Text.Contains(" Top ", StringComparison.Ordinal)), "no note in the top 10");
                Expect(p.Texts.Any(t => t.Text.EndsWith("…", StringComparison.Ordinal)), "a long name ends in an ellipsis before the badge");
            });

            yield return new Fixture(545, "leaderboard-mockup", "Leaderboard: the owner's mockup, the player pinned at 184 with the Golden Sprouts to the Top 100", (p, data) =>
            {
                DesignApp app = Open(p, data);
                string[] names = { "Pip Petal", "Clover", "Maple Dew", "Ivy Petal", "Wren89", "Juniper", "Moss Root", "Twiggy" };
                string[] avatars = { "avatar.bloom_default", "avatar.sprig_default", "avatar.twig_default", "avatar.drop_default" };
                var rows = new List<LeaderboardEntry>();
                LeaderboardEntry you = new LeaderboardEntry(184, "You", 187, true, 1820);
                for (int rank = 1; rank <= 200; rank++)
                {
                    double points = 3605 - Math.Round(rank * 9.7);
                    rows.Add(rank == 184 ? you : new LeaderboardEntry(rank, rank <= names.Length ? names[rank - 1] : "Gardener " + rank, 900 - (rank * 3), false, points, new LeaderboardAppearance(avatars[rank % avatars.Length], rank == 1 ? "frame.flower_wreath" : null, null, null)));
                }

                app.PreviewLeaderboard = new LeaderboardPage(rows, you);
                p.Slots.Clear();
                Run(app, p, 0.1f);
                ExpectTiers(app, p, "the mockup", true, LeagueBadge.Red, LeagueBadge.Green);
                Expect(Shows(p, "Pip Petal") && Shows(p, "3595") && Shows(p, "184") && Shows(p, "1820") && Shows(p, "187"), "the mockup's first place and the player's own row");
                Expect(Shows(p, PlaytestText.F("leaderboard.to_top", 2635 - 1820 + 1, 100)), "the player's note: the Golden Sprouts past the 100th place's 2635");
            });
        }
    }
}
