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
    /// The Leaderboard page after the owner's word and pictures of 2026-12-16 (the kit's <see cref="LeaderboardLeagueLook"/>):
    /// one solid colour, back, the title on the pages' wooden sign and the blue info button (the Bloom League card, <see cref="Rules"/>), the
    /// places as big rows (the rank's tab, the avatar, the name, the rank tier's shield with the season's Golden Sprouts
    /// under its sprout, the level), scrolling, and the player's own row pinned at the bottom while their place in the list
    /// is out of view. Preview fixtures give their own board (<see cref="DesignApp.PreviewLeaderboard"/>); the playtest
    /// shows <see cref="LeaderboardSample"/> while the league is not live.
    /// </summary>
    public static class LeaderboardScreen
    {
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
            p.FillRect(new Box(0f, 0f, p.Width, p.Height), C.LeaderboardBackground);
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
            float rise = r.RowHeight * LeaderboardLeagueLook.ShieldRiseShare;
            bool ownInView = false;
            p.PushClip(r.List);
            for (int i = 0; i < rows.Count; i++)
            {
                Box row = r.Row(i, scroll);
                if (rows[i].IsPlayer)
                {
                    ownInView = row.Top - rise >= r.List.Top && row.Bottom <= r.Own.Top - rise;
                }

                if (row.Bottom > r.List.Top && row.Top - rise < r.List.Bottom)
                {
                    Row(p, row, rows[i], app);
                }
            }

            p.PopClip();
            p.VerticalScroll(r.List, dy => app.LeaderboardScrollOffset = Math.Max(0f, Math.Min(max, app.LeaderboardScrollOffset - dy)));
            if (!ownInView)
            {
                LeaderboardEntry own = page.Player ?? new LeaderboardEntry(0, PlaytestText.T("leaderboard.you"), app.Meta.Progression.HighestCompletedLevel, true);
                Row(p, r.Own, own, app);
            }

            Kit.WoodSign(p, r.Title, PlaytestText.T("leaderboard.title"), T.Title, SignDecor.Ivy, ivyScale: PageHeader.IvyScale);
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
        /// loss) and the five shields with the places each holds.
        /// </summary>
        public static void Rules(IPainter p, DesignApp app, float since)
        {
            p.Mark("ui.leaderboard.rules");
            CardRegions r = Kit.Card(p, 860, PlaytestText.T("leaderboard.league"), app.CardClose, Kit.Pop(since));
            float y = r.Body.Top + p.U(10);
            AccountScreen.Paragraph(p, r.Body, ref y, "leaderboard.league_earn", 3);
            AccountScreen.Paragraph(p, r.Body, ref y, "leaderboard.league_bonus", 3);
            int count = LeaderboardLeagueLook.Tiers.Length;
            float cell = r.Body.Width / count;
            float shieldHeight = Math.Min(p.U(150), cell * 0.82f / LeaderboardLeagueLook.ShieldAspect);
            int first = 1;
            for (int i = 0; i < count; i++)
            {
                (int last, LeagueShield shield) = LeaderboardLeagueLook.Tiers[i];
                float cx = r.Body.Left + (cell * (i + 0.5f));
                Shield(p, Box.FromCenter(cx, y + (shieldHeight / 2f), shieldHeight * LeaderboardLeagueLook.ShieldAspect, shieldHeight), shield);
                var caption = new Box(cx - (cell * 0.48f), y + shieldHeight + p.U(4), cx + (cell * 0.48f), y + shieldHeight + p.U(46));
                ProfileGamePainter.Label(p, caption, PlaytestText.F("leaderboard.tier", first, last), LeaderboardLeagueLook.CaptionType, TextLook.Plain(C.InkBrown), heightShare: 0.8f);
                first = last + 1;
            }

            y += shieldHeight + p.U(70);
            Kit.PrimaryButton(p, ScreenLayout.CardButton(r.Body, y, true, p.Scale), PlaytestText.T("common.close"), app.CardClose);
            Kit.EndCard(p);
        }

        /// <summary>One place: the tab in the rank's colour under the slab, the rank on it, the avatar, the name, the shield and the level.</summary>
        private static void Row(IPainter p, Box row, LeaderboardEntry entry, DesignApp app)
        {
            LeagueRowParts parts = LeaderboardLeagueLook.Row(row);
            float radius = row.Height * 0.22f;
            Rgba tab = LeaderboardLeagueLook.TabColor(entry.Rank, entry.IsPlayer);
            Kit.RaisedRow(p, row, radius, ColorSet.From("set.leaderboard.tab." + tab.Hex, tab));
            Kit.RaisedRow(p, parts.Slab, radius, entry.IsPlayer ? GardenLook.RowYou : GardenLook.RowCream);
            ProfileGamePainter.Label(p, parts.Rank, LeaderboardLeagueLook.RankText(entry.Rank), LeaderboardLeagueLook.RankType, NavigationSkin.TabLetters, heightShare: 0.62f);
            Portrait(p, parts.Avatar, entry, app);
            Name(p, parts.Name, DisplayName(entry));
            if (LeaderboardLeagueLook.ShieldOf(entry.Rank) is LeagueShield shield)
            {
                Shield(p, parts.Shield, shield);
                ProfileGamePainter.Label(p, parts.Points, LeaderboardLeagueLook.PointsText(entry.Score), LeaderboardLeagueLook.PointsType, NavigationSkin.TabLetters, heightShare: 0.82f);
            }

            ProfileGamePainter.Label(p, parts.LevelCaption, PlaytestText.T("leaderboard.level"), LeaderboardLeagueLook.CaptionType, TextLook.Plain(C.InkBrownSoft), heightShare: 0.9f);
            ProfileGamePainter.Label(p, parts.Level, entry.Level.ToString(System.Globalization.CultureInfo.InvariantCulture), LeaderboardLeagueLook.LevelType, ProfileGameDesign.Ink, heightShare: 0.86f);
        }

        /// <summary>A tier's shield: the owner's picture, or while it is missing a gold rounded shape with the tier's colour in it.</summary>
        private static void Shield(IPainter p, Box box, LeagueShield shield)
        {
            p.Mark(LeaderboardLeagueLook.ShieldSlot(shield));
            if (Kit.OwnerPicture(p, PainterBase.DecorPrefix + LeaderboardLeagueLook.ShieldPicture(shield), box))
            {
                return;
            }

            ColorSet set = shield switch
            {
                LeagueShield.Purple => GardenLook.Purple,
                LeagueShield.Red => GardenLook.Red,
                LeagueShield.Blue => GardenLook.Blue,
                LeagueShield.Green => GardenLook.Green,
                _ => GardenLook.Orange,
            };
            p.FillRound(box, box.Width * 0.3f, C.MedalGold);
            p.FillRound(box.Inset(box.Width * 0.1f), box.Width * 0.24f, set.Face);
        }

        private static string DisplayName(LeaderboardEntry entry) =>
            entry.IsPlayer ? PlaytestText.T("leaderboard.you")
            : string.IsNullOrWhiteSpace(entry.Appearance?.Name ?? entry.Name) ? PlaytestText.T("leaderboard.anonymous")
            : entry.Appearance?.Name ?? entry.Name;

        private static void Name(IPainter p, Box box, string full)
        {
            TypeStyle type = LeaderboardLeagueLook.NameType;
            float size = Math.Min(p.U(type.Size), box.Height * 0.5f), scale = size / p.U(type.Size);
            string fitted = LeaderboardHonorDesign.FitName(full, box.Width, text => p.MeasureText(text, type, scale));
            ProfileGamePainter.Label(p, box, fitted, type, ProfileGameDesign.Ink, left: true, heightShare: 0.5f);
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
