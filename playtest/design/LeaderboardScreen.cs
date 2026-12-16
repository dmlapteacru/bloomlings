using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.Services.Backend;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The Leaderboard page after the owner's word, pictures and mockup of 2026-12-16 (the kit's
    /// <see cref="LeaderboardLeagueLook"/>): the owner's blue page with rows of sprouts, back, the title on the pages' wooden
    /// sign, the blue info button (the Bloom League card, <see cref="Rules"/>) and the season's time left on a pill under the
    /// sign; the places as big rows (the rank's tab, the avatar, the name, the rank tier's round badge with the season's
    /// Golden Sprouts beside it, a thin line, the level), scrolling, and the player's own row pinned at the bottom while their
    /// place in the list is out of view, "You" over the Golden Sprouts to the next tier. No switch between global and local
    /// (the owner). Preview fixtures give their own board (<see cref="DesignApp.PreviewLeaderboard"/>); the playtest shows
    /// <see cref="LeaderboardSample"/> while the league is not live.
    /// </summary>
    public static class LeaderboardScreen
    {
        private static readonly string Background = PainterBase.DecorPrefix + LeaderboardLeagueLook.BackgroundFile;

        public static void Draw(IPainter p, DesignApp app)
        {
            var look = HomeScreen.Look(app);
            if (!BottomNav.IsOpen(NavPlace.Leaderboard, look))
            {
                DesignApp.DrawBackdrop(p, BackdropScene.Home, app.Meta.CurrentLevel, OwnerPictures.Leaderboard);
                Locked(p, app, look);
                return;
            }

            p.Mark("ui.leaderboard.page");
            Backdrop(p);
            LeaderboardLeagueRegions r = LeaderboardLeagueLook.Page(p.Width, p.Height, p.Insets);
            LeaderboardPage page = app.PreviewLeaderboard ?? LeaderboardSample.For(PlaytestText.T("leaderboard.you"), app.Meta.Progression.HighestCompletedLevel);
            var rows = new List<LeaderboardEntry>();
            foreach (LeaderboardEntry entry in page.Entries)
            {
                if (entry.Rank >= 1 && entry.Rank <= LeaderboardLeagueLook.Top)
                {
                    rows.Add(entry);
                }
            }

            rows.Sort((a, b) => a.Rank.CompareTo(b.Rank));
            float max = r.MaxScroll(rows.Count);
            app.LeaderboardScrollOffset = Math.Max(0f, Math.Min(max, app.LeaderboardScrollOffset));
            float scroll = app.LeaderboardScrollOffset;
            bool ownInView = false;
            p.PushClip(r.List);
            for (int i = 0; i < rows.Count; i++)
            {
                Box row = r.Row(i, scroll);
                if (rows[i].IsPlayer)
                {
                    ownInView = row.Top >= r.List.Top && row.Bottom <= r.Own.Top - r.Pad;
                }

                if (row.Bottom + r.Pad > r.List.Top && row.Top - r.Pad < r.List.Bottom)
                {
                    Row(p, row, rows[i], rows, app);
                }
            }

            p.PopClip();
            p.VerticalScroll(r.List, dy => app.LeaderboardScrollOffset = Math.Max(0f, Math.Min(max, app.LeaderboardScrollOffset - dy)));
            if (!ownInView)
            {
                LeaderboardEntry own = page.Player ?? new LeaderboardEntry(0, PlaytestText.T("leaderboard.you"), app.Meta.Progression.HighestCompletedLevel, true);
                Row(p, r.Own, own, rows, app);
            }

            Kit.WoodSign(p, r.Title, PlaytestText.T("leaderboard.title"), T.Title, SignDecor.Ivy, ivyScale: PageHeader.IvyScale);
            DateTime now = app.LocalNow;
            DateTime utc = now.Kind == DateTimeKind.Utc ? now : now.ToUniversalTime();
            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(LeaderboardLeagueLook.SeasonEnd(utc) - utc), fill: C.LeaderboardTimer.WithAlpha(0.92f));
            Box back = r.Header.Back;
            Kit.RoundButton(p, back.CenterX, back.CenterY, back.Width, "ui.back", app.CloseLeaderboard);
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, () => app.OpenOverlay(Overlay.CompetitionRules));
            Kit.BottomNav(p, HomeScreen.Nav(p, NavPlace.Leaderboard), look, app.Navigate);
            if (app.HomeToastText != null)
            {
                Kit.Toast(p, r.Own, app.HomeToastText);
            }
        }

        /// <summary>The info button opening the Bloom League card.</summary>
        public static Box InfoButton(IPainter p) => LeaderboardLeagueLook.Page(p.Width, p.Height, p.Insets).Info;

        /// <summary>
        /// The Bloom League card behind the info button: the owner's short text of 2026-12-16 (Golden Sprouts for wins, half
        /// as many again on the first try, boosters allowed, the bonus lost by a restart after a move or a continue after a
        /// loss) and the six round badges, three a row, with the places each holds.
        /// </summary>
        public static void Rules(IPainter p, DesignApp app, float since)
        {
            p.Mark("ui.leaderboard.rules");
            CardRegions r = Kit.Card(p, 980, PlaytestText.T("leaderboard.league"), app.CardClose, Kit.Pop(since));
            float y = r.Body.Top + p.U(10);
            AccountScreen.Paragraph(p, r.Body, ref y, "leaderboard.league_earn", 3);
            AccountScreen.Paragraph(p, r.Body, ref y, "leaderboard.league_bonus", 3);
            int count = LeaderboardLeagueLook.Tiers.Length + 1;
            const int PerRow = 3;
            float cell = r.Body.Width / PerRow;
            float badgeHeight = Math.Min(p.U(140), cell * 0.62f / LeaderboardLeagueLook.BadgeAspect);
            float rowHeight = badgeHeight + p.U(58);
            int first = 1;
            for (int i = 0; i < count; i++)
            {
                bool beyond = i == LeaderboardLeagueLook.Tiers.Length;
                LeagueBadge badge = beyond ? LeaderboardLeagueLook.Beyond : LeaderboardLeagueLook.Tiers[i].Badge;
                float cx = r.Body.Left + (cell * ((i % PerRow) + 0.5f));
                float top = y + (rowHeight * (i / PerRow));
                Badge(p, Box.FromCenter(cx, top + (badgeHeight / 2f), badgeHeight * LeaderboardLeagueLook.BadgeAspect, badgeHeight), badge);
                var caption = new Box(cx - (cell * 0.48f), top + badgeHeight + p.U(4), cx + (cell * 0.48f), top + badgeHeight + p.U(46));
                string places = beyond ? LeaderboardLeagueLook.RankText(0) : PlaytestText.F("leaderboard.tier", first, LeaderboardLeagueLook.Tiers[i].Last);
                ProfileGamePainter.Label(p, caption, places, LeaderboardLeagueLook.NoteType, TextLook.Plain(C.InkBrown), heightShare: 0.8f);
                if (!beyond)
                {
                    first = LeaderboardLeagueLook.Tiers[i].Last + 1;
                }
            }

            y += (rowHeight * ((count + PerRow - 1) / PerRow)) + p.U(20);
            Kit.PrimaryButton(p, ScreenLayout.CardButton(r.Body, y, true, p.Scale), PlaytestText.T("common.close"), app.CardClose);
            Kit.EndCard(p);
        }

        /// <summary>The owner's blue page with rows of sprouts covering the screen, or its colour while the picture is missing.</summary>
        private static void Backdrop(IPainter p)
        {
            p.Mark("ui.leaderboard.background");
            var screen = new Box(0f, 0f, p.Width, p.Height);
            p.FillRect(screen, C.LeaderboardBackground);
            if (p.SpriteSize(Background) is (int Width, int Height) size && size.Width > 0 && size.Height > 0)
            {
                float scale = Math.Max(screen.Width / size.Width, screen.Height / size.Height);
                p.Sprite(Background, Box.FromCenter(screen.CenterX, screen.CenterY, size.Width * scale, size.Height * scale));
            }
        }

        /// <summary>
        /// One place: the tab in the rank's colour under the slab, the rank on it, the avatar, the name (the player's: "You"
        /// over the Golden Sprouts to the next tier), the tier's badge with the points beside it, a thin line and the level.
        /// </summary>
        private static void Row(IPainter p, Box row, LeaderboardEntry entry, IReadOnlyList<LeaderboardEntry> places, DesignApp app)
        {
            LeagueRowParts parts = LeaderboardLeagueLook.Row(row);
            float radius = row.Height * 0.22f;
            Rgba tab = LeaderboardLeagueLook.TabColor(entry.Rank, entry.IsPlayer);
            Kit.RaisedRow(p, row, radius, ColorSet.From("set.leaderboard.tab." + tab.Hex, tab));
            Kit.RaisedRow(p, parts.Slab, radius, entry.IsPlayer ? ColorSet.From("set.leaderboard.you", C.LeaderboardRowYou) : GardenLook.RowCream);
            TextLook rankLook = entry.IsPlayer ? TextLook.Plain(C.CreamTop) : ProfileGameDesign.Ink;
            string rank = LeaderboardLeagueLook.RankText(entry.Rank);
            ProfileGamePainter.Label(p, parts.Rank, rank, LeaderboardLeagueLook.RankType, rankLook, heightShare: rank.Length > 3 ? 0.48f : 0.62f);
            Portrait(p, parts.Avatar, entry, app);
            string? note = entry.IsPlayer ? Note(entry, places) : null;
            if (note != null)
            {
                Name(p, new Box(parts.Name.Left, parts.Name.Top, parts.Name.Right, parts.Note.Top), DisplayName(entry), 0.78f);
                ProfileGamePainter.Label(p, parts.Note, note, LeaderboardLeagueLook.NoteType, TextLook.Plain(C.InkBrownSoft), left: true, heightShare: 0.62f);
            }
            else
            {
                Name(p, parts.Name, DisplayName(entry), 0.5f);
            }

            Badge(p, parts.Badge, LeaderboardLeagueLook.BadgeOf(entry.Rank));
            ProfileGamePainter.Label(p, parts.Points, LeaderboardLeagueLook.PointsText(entry.Score), LeaderboardLeagueLook.PointsType, ProfileGameDesign.Ink, left: true, heightShare: 0.62f);
            p.FillRound(parts.Divider, parts.Divider.Width / 2f, C.InkBrown.WithAlpha(0.16f));
            ProfileGamePainter.Label(p, parts.LevelCaption, PlaytestText.T("leaderboard.level"), LeaderboardLeagueLook.CaptionType, TextLook.Plain(C.LeaderboardCaption), heightShare: 0.9f);
            ProfileGamePainter.Label(p, parts.Level, entry.Level.ToString(System.Globalization.CultureInfo.InvariantCulture), LeaderboardLeagueLook.LevelType, ProfileGameDesign.Ink, heightShare: 0.86f);
        }

        /// <summary>
        /// The player's note under "You": the Golden Sprouts that take them past the last place of the tier over theirs
        /// ("85 to Top 100"), none in the top 10 or while that place is not on the board.
        /// </summary>
        private static string? Note(LeaderboardEntry entry, IReadOnlyList<LeaderboardEntry> places)
        {
            if (LeaderboardLeagueLook.NextTop(entry.Rank) is not int top)
            {
                return null;
            }

            foreach (LeaderboardEntry place in places)
            {
                if (place.Rank == top)
                {
                    return PlaytestText.F("leaderboard.to_top", LeaderboardLeagueLook.SproutsTo(entry.Score, place.Score), top);
                }
            }

            return null;
        }

        /// <summary>A tier's round badge: the owner's picture, or while it is missing a gold disc with the tier's colour in it.</summary>
        private static void Badge(IPainter p, Box box, LeagueBadge badge)
        {
            p.Mark(LeaderboardLeagueLook.BadgeSlot(badge));
            if (Kit.OwnerPicture(p, PainterBase.DecorPrefix + LeaderboardLeagueLook.BadgePicture(badge), box))
            {
                return;
            }

            ColorSet set = badge switch
            {
                LeagueBadge.Red => GardenLook.Red,
                LeagueBadge.Blue => GardenLook.Blue,
                LeagueBadge.Purple => GardenLook.Purple,
                LeagueBadge.Green => GardenLook.Green,
                LeagueBadge.Bronze => GardenLook.Orange,
                _ => GardenLook.Tan,
            };
            Box ring = LeaderboardLeagueLook.Ring(box);
            p.FillRound(ring, ring.Width / 2f, C.MedalGold);
            Box face = ring.Inset(ring.Width * 0.1f);
            p.FillRound(face, face.Width / 2f, set.Face);
        }

        private static string DisplayName(LeaderboardEntry entry) =>
            entry.IsPlayer ? PlaytestText.T("leaderboard.you")
            : string.IsNullOrWhiteSpace(entry.Appearance?.Name ?? entry.Name) ? PlaytestText.T("leaderboard.anonymous")
            : entry.Appearance?.Name ?? entry.Name;

        private static void Name(IPainter p, Box box, string full, float share)
        {
            TypeStyle type = LeaderboardLeagueLook.NameType;
            float size = Math.Min(p.U(type.Size), box.Height * share), scale = size / p.U(type.Size);
            string fitted = LeaderboardHonorDesign.FitName(full, box.Width, text => p.MeasureText(text, type, scale));
            ProfileGamePainter.Label(p, box, fitted, type, ProfileGameDesign.Ink, left: true, heightShare: share);
        }

        private static void Portrait(IPainter p, Box box, LeaderboardEntry entry, DesignApp app)
        {
            ProfileLook style = entry.IsPlayer ? app.Meta.Wardrobe.Profile : LeaderboardHonorDesign.Look(entry.Appearance, app.Meta.Wardrobe.Catalog);
            AvatarItem? avatar = entry.IsPlayer ? app.Meta.Profile.Avatar : AvatarCatalog.Get(entry.Appearance?.Avatar);
            if (avatar != null)
            {
                Kit.Avatar(p, box, avatar, style.Frame, style.Badge, null, sceneFrame: true);
            }
            else
            {
                p.Mark("ui.person");
                p.Shape("ui.person", box, ShopBodyDesign.Card.Line);
            }
        }

        private static void Locked(IPainter p, DesignApp app, HomeLook look)
        {
            var r = ScreenLayout.LockedPage(p.Width, p.Height, p.Insets);
            Kit.CardFrame(p, r.Panel);
            Kit.LockedNotice(p, r.Notice, NavPlace.Leaderboard, app.UnlockLevel(NavPlace.Leaderboard));
            Kit.BottomNav(p, HomeScreen.Nav(p, NavPlace.Leaderboard), look, app.Navigate);
            Kit.PageHeader(p, r.Header, PlaytestText.T("leaderboard.title"), app.CloseLeaderboard, app.ShownPetals, look.Store ? app.OpenStore : (Action?)null);
        }
    }
}
