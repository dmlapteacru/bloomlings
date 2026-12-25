using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The profile's Memory Lane and achievements as the player sees them (the owner's word and choice of 2026-12-24; the kit's
    /// <see cref="MemoryLaneLook"/> lays them out): the two plaques under the player's card, the achievements' page, the memories' page
    /// and the white photo card. What they show and when it changes is <see cref="MemoryLaneHost"/>'s.
    /// </summary>
    public static class MemoryLane
    {
        // ---- The profile's plaques ----

        /// <summary>The two plaques: Achievements with the new ones (or the next goals), Memory Lane with the last three photos.</summary>
        public static void Plaques(IPainter p, DesignApp app, ProfilePageRegions r, bool covered)
        {
            MemoryLaneHost m = app.Memory;
            (PlaqueRegions awards, PlaqueRegions lane) = Layout(p, app, r);
            float since = app.Now - m.ProfileAt;
            Rising(p, r.W, MemoryLaneLook.Rise(since, 0), () =>
            {
                Plaque(p, awards, r.W, PlaytestText.T("profile.achievements"), Count(app), box => p.Sprite(PainterBase.BadgePrefix + "first_bloom", box));
                Awards(p, awards, m, app.Now);
                if (m.Fresh.Count > 0)
                {
                    Kit.AlertBadge(p, awards.Alert);
                }
            });
            Rising(p, r.W, MemoryLaneLook.Rise(since, 1), () =>
            {
                Plaque(p, lane, r.W, PlaytestText.T("memories.title"), NumberText.Group(m.Memories.Count), box => PhotosIcon(p, box));
                Photos(p, lane, m, since);
                if (m.MemoryNews)
                {
                    Kit.AlertBadge(p, lane.Alert);
                }
            });
            if (!covered)
            {
                p.Hit(awards.Slab, app.OpenAchievements);
                p.Hit(lane.Slab, app.OpenMemories);
            }
        }

        /// <summary>The plaques' boxes on this screen, their pills as wide as today's counts.</summary>
        public static (PlaqueRegions Awards, PlaqueRegions Memories) Layout(IPainter p, DesignApp app, ProfilePageRegions r)
        {
            float Width(string text)
            {
                float high = r.W * 0.066f * MemoryLaneLook.CountShare;
                return p.MeasureText(text, MemoryLaneLook.Letters, high / p.U(MemoryLaneLook.Letters.Size)) / r.W;
            }

            return MemoryLaneLook.Plaques(r, Width(Count(app)), Width(NumberText.Group(app.Memory.Memories.Count)));
        }

        private static string Count(DesignApp app) => PlaytestText.F("profile.achievement_progress", NumberText.Group(app.Memory.Earned), NumberText.Group(Achievements.All.Count));

        /// <summary>A plaque coming up as the page opens.</summary>
        private static void Rising(IPainter p, float w, float rise, Action draw)
        {
            if (rise >= 1f)
            {
                draw();
                return;
            }

            p.PushAlpha(rise);
            p.PushTransform(0f, (1f - rise) * w * 0.06f, 1f, 0f, 0f);
            draw();
            p.PopTransform();
            p.PopAlpha();
        }

        private static void Plaque(IPainter p, PlaqueRegions r, float w, string title, string count, Action<Box> icon)
        {
            p.Mark("ui.profile.plaque");
            ProfileScreen.Slab(p, r.Slab, ShopBodyDesign.ProfileCard, w * 0.0646f, w * 0.008f, w * 0.003f, w * 0.0094f, w * 0.016f);
            ProfileScreen.RoundButton(p, r.Arrow, pencil: false, enabled: true);
            p.FillRound(r.Count, r.Count.Height / 2f, C.ProfileCount);
            p.StrokeRound(r.Count, r.Count.Height / 2f, w * 0.0025f, C.ProfileCountLine);
            Label(p, r.Count, count, ShopBodyDesign.Maroon, share: MemoryLaneLook.CountShare);
            icon(r.Icon);
            Label(p, r.Title, title, ShopBodyDesign.AmountLetters, left: true, share: 0.71f);
            p.Mark("ui.profile.well");
            Box well = r.Well;
            float u = r.Unit;
            p.Picture("ui.profile.well/plaque", well, (pw, ph) =>
            {
                float k = pw / well.Width;
                return ShopBodyRaster.SunkWell(pw, ph, u * 0.04f * k, u * 0.0047f * k, u * 0.16f * k, ShopBodyDesign.EditWell);
            });
        }

        /// <summary>The Achievements plaque's three places: the new ones under their ribbons, else "Next goals", smaller and paler; after a visit to their page the seen ones give way one after another.</summary>
        private static void Awards(IPainter p, PlaqueRegions r, MemoryLaneHost m, float now)
        {
            float since = m.SwapAt < 0f ? 10f : now - m.SwapAt;
            bool swapping = since < MemoryLaneLook.SwapAt + MemoryLaneLook.SwapSeconds && m.Before.Count > 0 && m.Fresh.Count == 0 && m.Goals.Count > 0;
            bool goals = m.Fresh.Count == 0 && m.Goals.Count > 0;
            if (goals)
            {
                float shown = swapping ? MemoryLaneLook.Swap(since, 1) is (true, float scale) ? scale : 0f : 1f;
                p.PushAlpha(shown);
                Label(p, MemoryLaneLook.GoalsLine(r), PlaytestText.T("profile.next_goals"), Plain(C.ProfileGoals), share: 0.86f);
                p.PopAlpha();
            }

            float letters = swapping ? Letters(p, r, false, m.Before, m.BeforeFill) : goals ? Letters(p, r, true, m.Goals) : Letters(p, r, false, m.Fresh, m.Fill, m.Shelf), pale = swapping ? Letters(p, r, true, m.Goals) : letters;
            for (int i = 0; i < 3; i++)
            {
                if (swapping)
                {
                    (bool goal, float scale) = MemoryLaneLook.Swap(since, i);
                    if (goal)
                    {
                        Goal(p, r, m.Goals, i, i, scale, pale, goals: true);
                    }
                    else if (i < m.Before.Count)
                    {
                        New(p, r, m.Before[i], i, now, scale, letters, ribbon: false);
                    }
                    else
                    {
                        // Beside fewer than three new ones stood the closest goals: they give way in their turn too.
                        Goal(p, r, m.BeforeFill, i - m.Before.Count, i, scale, letters, goals: false);
                    }
                }
                else if (i < m.Fresh.Count)
                {
                    New(p, r, m.Fresh[i], i, now, 1f, letters, ribbon: true);
                }
                else if (i - m.Fresh.Count < m.Shelf.Count)
                {
                    // Every level won: the last earned ones, in colour, nothing glowing.
                    New(p, r, m.Shelf[i - m.Fresh.Count], i, now, 1f, letters, ribbon: false, glow: false);
                }
                else
                {
                    // Fewer than three new ones: the closest goals fill the row, under no line of their own.
                    Goal(p, r, goals ? m.Goals : m.Fill, i - m.Fresh.Count, i, 1f, letters, goals);
                }
            }

            if (m.Fresh.Count > 3)
            {
                // More than fit: how many wait behind the third.
                MedalPlace last = MemoryLaneLook.Medal(r, 2, false);
                float high = last.Art.Height * 0.27f;
                string more = PlaytestText.F("profile.more_new", m.Fresh.Count - 3);
                float wide = Math.Max(high, p.MeasureText(more, MemoryLaneLook.Letters, high * 0.62f / p.U(MemoryLaneLook.Letters.Size)) + (high * 0.6f));
                Box pill = Box.FromCenter(last.Art.Right - (wide * 0.45f), last.Art.Bottom - (high * 0.45f), wide, high);
                p.Mark("ui.album.new");
                p.FillRound(pill.Inset(-high * 0.09f), high * 0.59f, Rgba.White);
                p.FillRoundGradient(pill, high / 2f, GardenLook.Red.Top, GardenLook.Red.Face);
                Label(p, pill, more, TextLook.OnColor(GardenLook.Red), share: 0.62f);
            }
        }

        /// <summary>The three names in one size of letters: the share of their line that lets the longest fit.</summary>
        private static float Letters(IPainter p, PlaqueRegions r, bool goals, params IReadOnlyList<AchievementState>[] lists)
        {
            const float share = 0.82f;
            float widest = 1f;
            int place = 0;
            foreach (IReadOnlyList<AchievementState> list in lists)
            {
                for (int i = 0; i < list.Count && place < 3; i++, place++)
                {
                    Box line = MemoryLaneLook.Medal(r, place, goals).Name;
                    widest = Math.Max(widest, p.MeasureText(PlaytestText.T(list[i].Def.NameKey), MemoryLaneLook.Letters, line.Height * share / p.U(MemoryLaneLook.Letters.Size)) / (line.Width * 0.90f));
                }
            }

            return share / widest;
        }

        private static void New(IPainter p, PlaqueRegions r, AchievementState state, int index, float now, float scale, float letters, bool ribbon, bool glow = true)
        {
            if (scale < 0.02f)
            {
                return;
            }

            MedalPlace place = MemoryLaneLook.Medal(r, index, false);
            p.PushTransform(0f, 0f, scale, place.Art.CenterX, place.Art.CenterY);
            // A warm light breathing behind a new one.
            float breath = 0.5f + (0.5f * (float)Math.Sin((now * 2.6f) + (index * 0.8f)));
            for (int g = glow ? 4 : 0; g >= 1; g--)
            {
                p.FillCircle(place.Art.CenterX, place.Art.CenterY, place.Art.Width * (0.34f + (0.05f * g)), C.ProfileGlow.WithAlpha(0.13f + (0.05f * breath)));
            }

            Medal(p, state.Def.Id, place.Art, 1f, 1f);
            Label(p, place.Name, PlaytestText.T(state.Def.NameKey), ShopBodyDesign.Maroon, share: letters);
            Progress(p, place.Pill, PlaytestText.T("profile.done"), 1f, done: true);
            if (ribbon)
            {
                Ribbon(p, place.RibbonX, place.RibbonY, place.RibbonHeight, 1f + (0.03f * (float)Math.Sin((now * 4f) + index)));
            }

            p.PopTransform();
        }

        private static void Goal(IPainter p, PlaqueRegions r, IReadOnlyList<AchievementState> list, int goal, int index, float scale, float letters, bool goals)
        {
            if (scale < 0.02f || goal < 0 || goal >= list.Count)
            {
                return;
            }

            AchievementState state = list[goal];
            MedalPlace place = MemoryLaneLook.Medal(r, index, goals);
            p.PushTransform(0f, 0f, scale, place.Art.CenterX, place.Art.CenterY);
            Medal(p, state.Def.Id, place.Art, goals ? 0.88f : 0.78f, 0.62f);
            Label(p, place.Name, PlaytestText.T(state.Def.NameKey), Plain(C.ProfileSoft), share: letters);
            Progress(p, place.Pill, PlaytestText.F("profile.achievement_progress", NumberText.Group(state.Shown), NumberText.Group(state.Goal)), state.Shown / (float)Math.Max(1, state.Goal), done: false);
            p.PopTransform();
        }

        /// <summary>A medal in its box; a wide one (the row of places) drawn larger, so a row of them reads as one size.</summary>
        private static void Medal(IPainter p, string id, Box box, float share, float alpha)
        {
            float k = share * (id == "breathing_room" ? 1.16f : 1f);
            Box art = Box.FromCenter(box.CenterX, box.CenterY, box.Width * k, box.Height * k);
            p.PushAlpha(alpha);
            if (p.HasSprite(PainterBase.BadgePrefix + id))
            {
                p.Sprite(PainterBase.BadgePrefix + id, art);
            }
            else
            {
                p.Shape("ui.trophy", art, ShopBodyDesign.Ink);
            }

            p.PopAlpha();
        }

        /// <summary>A progress pill: the green one of a step reached, or the light one filled as far as it is.</summary>
        private static void Progress(IPainter p, Box pill, string text, float k, bool done, float share = 0.78f)
        {
            p.Mark("ui.profile.pill");
            float line = Math.Max(1.2f, pill.Height * 0.05f);
            if (done)
            {
                p.FillRound(pill.Inset(-line * 1.4f), pill.Height * 0.6f, Rgba.White);
                p.FillRoundGradient(pill, pill.Height / 2f, C.ProfileDoneTop, C.ProfileDone);
                Label(p, pill, text, ShopBodyDesign.MoneyLetters, share: share);
                return;
            }

            p.FillRound(pill, pill.Height / 2f, C.ProfileBar);
            if (k > 0f)
            {
                p.PushClipRound(pill, pill.Height / 2f);
                p.FillRoundGradient(new Box(pill.Left, pill.Top, pill.Left + (pill.Width * Math.Max(0.12f, k)), pill.Bottom), 0f, C.ProfileBarTop, C.ProfileBarFill);
                p.PopClip();
            }

            p.StrokeRound(pill, pill.Height / 2f, line, C.ProfileBarLine);
            Label(p, pill, text, ShopBodyDesign.Maroon, share: share);
        }

        /// <summary>The last three memories as small photos, the empty places dashed; the newest one drops onto its place as the page opens while it is new.</summary>
        private static void Photos(IPainter p, PlaqueRegions r, MemoryLaneHost m, float since)
        {
            for (int i = 0; i < 3; i++)
            {
                PhotoPlace place = MemoryLaneLook.PlaquePhoto(r, i);
                if (i >= m.Memories.Count)
                {
                    Empty(p, place, 0.94f);
                    continue;
                }

                (MemoryDef def, EventMemory memory) = m.Memories[i];
                float drop = m.MemoryNews && memory.New && i == m.NewIndex ? MemoryLaneLook.In(since, MemoryLaneLook.DropAt, MemoryLaneLook.DropSeconds) : 1f;
                if (drop < 1f)
                {
                    Empty(p, place, 0.94f);
                }

                if (drop > 0f)
                {
                    // It drops onto its place and swings once.
                    float k = Kit.Ease(Math.Min(1f, drop * 1.6f)), swing = drop < 1f ? (float)Math.Sin(drop * Math.PI * 3f) * (1f - drop) * 7f : 0f;
                    p.PushAlpha(Math.Min(1f, drop * 4f));
                    Small(p, def, new PhotoPlace(place.X, place.Y - ((1f - k) * r.Unit * 0.10f), place.Wide * (1.35f - (0.35f * k)), place.Turn + swing));
                    p.PopAlpha();
                }

                if (memory.New && drop >= 1f)
                {
                    Ribbon(p, place.X - (place.Wide * 0.60f), place.Y - (place.Wide * 0.64f), place.Wide * 0.20f);
                }
            }
        }

        // ---- The achievements' page ----

        /// <summary>Every achievement three to a row: the ones new on this visit first, then the earned ones, the ones under way and the rest; a tap wears an earned badge or says how to earn it, as it did on the profile.</summary>
        public static void AchievementsPage(IPainter p, DesignApp app)
        {
            MemoryLaneHost m = app.Memory;
            bool covered = app.Overlays.Count > 0;
            AwardsPageRegions r = MemoryLaneLook.Awards(p.Width, p.Height, p.Insets);
            float w = r.W, max = r.MaxScroll(m.Page.Count), scroll = Math.Min(max, m.AwardsScroll);
            Kit.SproutBackdrop(p);
            string? worn = app.Meta.Wardrobe.Profile.Badge?.Id;
            p.PushClip(r.List);
            for (int i = 0; i < m.Page.Count; i++)
            {
                Box tile = r.Tile(i, scroll);
                if (tile.Top > p.Height || tile.Bottom < r.List.Top)
                {
                    continue;
                }

                AchievementState state = m.Page[i];
                Tile(p, tile, state, m.VisitFresh.Contains(state.Def.Id), state.Def.BadgeId == worn, w);
                Box shown = new Box(tile.Left, Math.Max(r.Strip.Bottom, tile.Top), tile.Right, Math.Min(r.Safe.Bottom, tile.Bottom));
                if (!covered && shown.Height > w * 0.12f)
                {
                    p.Hit(shown, () =>
                    {
                        bool wears = state.Tier > 0 && app.Meta.Wardrobe.Show(state.Def.BadgeId);
                        app.HomeToast(PlaytestText.T(wears ? "profile.badge_equipped" : "profile.achievement_help." + state.Def.Id));
                    });
                }
            }

            p.PopClip();
            if (!covered)
            {
                // Over the cards' taps: a drag past the slop scrolls and taps nothing.
                p.VerticalScroll(r.List, dy => m.AwardsScroll = Math.Max(0f, Math.Min(max, Math.Min(max, m.AwardsScroll) - dy)));
            }

            ProfileScreen.Slab(p, r.Strip, ShopBodyDesign.ProfileCard, w * 0.05f, w * 0.008f, w * 0.003f, w * 0.0094f, w * 0.016f);
            Label(p, r.Count, Count(app), ShopBodyDesign.AmountLetters, left: true, share: 0.52f);
            p.Mark("ui.profile.pill");
            float radius = r.Bar.Height / 2f, rim = w * 0.004f;
            p.FillRound(r.Bar, radius, C.ProfileCountLine);
            Box channel = r.Bar.Inset(rim);
            p.FillRound(channel, radius, C.ProfileBarLine);
            float share = m.Earned / (float)Math.Max(1, Achievements.All.Count);
            if (share > 0f)
            {
                p.FillRoundGradient(new Box(channel.Left, channel.Top, channel.Left + Math.Max(channel.Height, channel.Width * share), channel.Bottom), channel.Height / 2f, C.ProfileDoneTop, C.ProfileDone);
            }

            string? toast = covered ? null : app.HomeToastText;
            if (toast == null)
            {
                ProfileScreen.Note(p, r.Note, PlaytestText.T("profile.badge_hint"), w);
            }

            Kit.PageHeader(p, r.Header, PlaytestText.T("profile.achievements"), back: true, onBack: covered ? null : app.ProfileBack);
            if (toast != null)
            {
                // In the note's place: never over the badge just tapped.
                Kit.Toast(p, new Box(r.Safe.Left + (w * 0.02f), r.Note.Top, r.Safe.Right - (w * 0.02f), r.Note.Bottom + (w * 0.02f)), toast);
            }
        }

        /// <summary>
        /// An achievement's card: in full colour with the green check at its corner once its first step is reached (these are what the
        /// count counts), pale with the padlock before; the pill filled as far as its next step is; new on this visit it keeps the plaque's
        /// "Done!" under its ribbon; the worn one in the green rim.
        /// </summary>
        private static void Tile(IPainter p, Box tile, AchievementState state, bool fresh, bool worn, float w)
        {
            p.Mark("ui.achievement");
            ProfileScreen.Slab(p, tile, ShopBodyDesign.ProfileTile, w * 0.047f, w * 0.005f, w * 0.0035f, w * 0.006f, w * 0.012f);
            if (worn)
            {
                ProfileScreen.WornRim(p, tile, w);
            }

            bool earned = state.Tier > 0, done = fresh || state.Complete;
            Medal(p, state.Def.Id, ProfilePageLook.TilePicture(tile), 1f, earned ? 1f : 0.45f);
            Label(p, ProfilePageLook.TileLabel(tile), PlaytestText.T(state.Def.NameKey), earned ? ShopBodyDesign.Maroon : Plain(C.ProfileSoft), share: 0.86f);
            Progress(p, ProfilePageLook.TilePill(tile), done ? PlaytestText.T("profile.done") : PlaytestText.F("profile.achievement_progress", NumberText.Group(state.Shown), NumberText.Group(state.Goal)),
                state.Shown / (float)Math.Max(1, state.Goal), done, 0.74f);
            Box mark = MemoryLaneLook.TileMark(tile, w);
            if (earned)
            {
                Kit.CheckBadge(p, mark.CenterX, mark.CenterY, mark.Width);
            }
            else
            {
                Kit.LockBadge(p, mark.CenterX, mark.CenterY, mark.Width * 0.84f);
            }

            if (fresh)
            {
                Ribbon(p, tile.Left - (w * 0.006f), tile.Top + (w * 0.012f), w * 0.052f);
            }
        }

        // ---- Memory Lane's page ----

        /// <summary>The finished events, the last one first, each with its photo, its name, its day and View; under them the next one's empty place.</summary>
        public static void Page(IPainter p, DesignApp app)
        {
            MemoryLaneHost m = app.Memory;
            bool covered = app.Overlays.Count > 0;
            ProfilePageRegions r = ProfilePageLook.Page(p.Width, p.Height, p.Insets);
            float w = r.W, max = MemoryLaneLook.MaxScroll(r, m.Memories.Count + 1), scroll = Math.Min(max, m.LaneScroll);
            Kit.SproutBackdrop(p);
            var list = new Box(0f, r.Header.Row.Bottom + (w * 0.004f), p.Width, p.Height);
            p.PushClip(list);
            int open = app.IsOpen(Overlay.MemoryPhoto) ? m.PhotoIndex : -1;
            for (int i = 0; i < m.Memories.Count; i++)
            {
                (MemoryDef def, EventMemory memory) = m.Memories[i];
                MemoryCardRegions c = MemoryLaneLook.Card(r, i, scroll);
                if (c.Card.Top > p.Height || c.Card.Bottom < 0f)
                {
                    continue;
                }

                Card(p, c, w);
                int index = i;
                if (!covered)
                {
                    // The whole card opens its photo too.
                    p.Hit(c.Card, () => app.OpenMemory(index));
                }

                // Its photo is out while it is open.
                if (i != open || !m.PhotoOut)
                {
                    Small(p, def, c.Photo);
                    if (!memory.New)
                    {
                        Tape(p, c.Photo.X, c.Photo.Y - (c.Photo.Wide * 0.585f), w * 0.12f, w * 0.036f, i % 2 == 0 ? -7f : 6f, def.Accent.Lighten(0.45f));
                    }
                }

                // The name in one size on every card, a long one on two lines.
                string name = PlaytestText.T(def.NameKey);
                float high = w * MemoryLaneLook.NameShare;
                int space = name.IndexOf(' ');
                bool two = space > 0 && p.MeasureText(name, MemoryLaneLook.Letters, high * 0.92f / p.U(MemoryLaneLook.Letters.Size)) > c.Name.Width;
                string[] lines = two ? new[] { name.Substring(0, space), name.Substring(space + 1) } : new[] { name };
                float y = MemoryLaneLook.NameTop(c, w, lines.Length);
                foreach (string line in lines)
                {
                    Label(p, Box.FromCenter(c.Name.CenterX, y + (high / 2f), c.Name.Width, high), line, White(def.Deep), share: 0.92f);
                    y += high;
                }

                Label(p, Box.FromCenter(c.Name.CenterX, y + (w * 0.034f), c.Name.Width, w * 0.056f), Day(def, memory), ShopBodyDesign.Maroon, share: 0.82f);
                // Under the open photo it stays as it is (a button without an action is faded).
                Kit.PrimaryButton(p, c.View, PlaytestText.T("memories.view"), covered ? () => { } : () => app.OpenMemory(index), ProfilePageLook.SaveType);
                if (memory.New)
                {
                    Ribbon(p, c.Card.Left - (w * 0.006f), c.Card.Top + (w * 0.02f), w * 0.062f);
                }
            }

            // The next one's place: the same raised card with an empty photo.
            MemoryCardRegions next = MemoryLaneLook.Card(r, m.Memories.Count, scroll);
            if (next.Card.Top < p.Height)
            {
                Card(p, next, w);
                Empty(p, next.Photo, 0.95f);
                string[] note = PlaytestText.T("memories.next_note").Split('|');
                float x = next.Name.CenterX, wide = next.Name.Width;
                Label(p, Box.FromCenter(x, next.Card.CenterY - (w * 0.080f), wide, w * 0.088f), PlaytestText.T("memories.next_title"), ShopBodyDesign.AmountLetters, share: 0.86f);
                for (int i = 0; i < note.Length; i++)
                {
                    Label(p, Box.FromCenter(x, next.Card.CenterY + (w * (0.010f + (0.058f * i))), wide, w * 0.058f), note[i], Plain(C.ProfileSoft), share: 0.80f);
                }
            }

            p.PopClip();
            if (!covered)
            {
                p.VerticalScroll(list, dy => m.LaneScroll = Math.Max(0f, Math.Min(max, Math.Min(max, m.LaneScroll) - dy)));
            }

            // A card scrolled away under the title takes no tap there.
            p.BlockInput(new Box(0f, 0f, p.Width, list.Top));
            Kit.PageHeader(p, r.Header, PlaytestText.T("memories.title"), back: true, onBack: covered ? () => { } : app.ProfileBack);
        }

        private static void Card(IPainter p, MemoryCardRegions c, float w)
        {
            p.Mark("ui.memory.card");
            ProfileScreen.Slab(p, c.Card, ShopBodyDesign.ProfileCard, w * 0.0646f, w * 0.008f, w * 0.003f, w * 0.0094f, w * 0.016f);
        }

        /// <summary>A memory's day as it is written on its card: the day its chest was collected, else the event's month.</summary>
        public static string Day(MemoryDef def, EventMemory memory) => memory.Day == null
            ? def.EventDay.ToString(PlaytestText.T("memories.month"), CultureInfo.InvariantCulture)
            : memory.Day.Value.ToLocalTime().ToString(PlaytestText.T("memories.date"), CultureInfo.InvariantCulture);

        private static string Year(MemoryDef def, EventMemory memory) => (memory.Day?.ToLocalTime() ?? def.EventDay).Year.ToString(CultureInfo.InvariantCulture);

        // ---- The photo ----

        /// <summary>
        /// Whether a picture is drawn here far below its size (the big photo at the end of its flight into the avatar, the small ones on the
        /// plaque, the bubble's picture in the stamp): a painter keeps such pictures smooth with mipmaps.
        /// </summary>
        public static bool Shrinks(string name) => name.StartsWith(PainterBase.DecorPrefix + OwnerPictures.MemoryPrefix, StringComparison.Ordinal) || Stamps.Contains(name);

        private static readonly HashSet<string> Stamps = new HashSet<string>(MemoryCatalog.All.Select(def => PainterBase.DecorPrefix + def.Stamp), StringComparer.Ordinal);

        /// <summary>The open photo over Memory Lane: growing out of its card, open with its close (a shine crosses it once), going back into its card.</summary>
        public static void Photo(IPainter p, DesignApp app)
        {
            MemoryLaneHost m = app.Memory;
            var screen = new Box(0f, 0f, p.Width, p.Height);
            p.Hit(screen, () => { });
            m.DrawLeft(p);
            if (m.PhotoIndex < 0 || m.PhotoIndex >= m.Memories.Count || !m.PhotoOut)
            {
                return;
            }

            (MemoryDef def, EventMemory memory) = m.Memories[m.PhotoIndex];
            float w = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets).Width, since = app.Now - m.PhotoAt, closing = m.PhotoClosingAt < 0f ? -1f : app.Now - m.PhotoClosingAt;
            float k = MemoryLaneLook.Opened(since, closing);
            PhotoCardRegions r = MemoryLaneLook.Photo(p.Width, p.Height, p.Insets);
            Backdrop(p, def, k);
            ProfilePageRegions page = ProfilePageLook.Page(p.Width, p.Height, p.Insets);
            PhotoPlace from = MemoryLaneLook.Card(page, m.PhotoIndex, Math.Min(MemoryLaneLook.MaxScroll(page, m.Memories.Count + 1), m.LaneScroll)).Photo;
            PhotoShape shape = MemoryLaneLook.Growing(from, r, def, k);
            float written = MemoryLaneLook.Written(k), scale = shape.Paper.Width / r.Card.Width;
            p.PushRotate(shape.Turn, shape.Paper.CenterX, shape.Paper.CenterY);
            Paper(p, def, shape, w);
            if (written > 0f)
            {
                p.PushAlpha(written);
                p.PushTransform(shape.Paper.CenterX - r.Card.CenterX, shape.Paper.Bottom - r.Card.Bottom, scale, r.Card.CenterX, r.Card.Bottom);
                Label(p, r.Name, PlaytestText.T(def.NameKey), White(def.Deep), left: true, share: 0.92f);
                Label(p, r.Day, Day(def, memory), ShopBodyDesign.Maroon, left: true, share: 0.88f);
                Stamp(p, def, r.Stamp, Year(def, memory));
                p.PopTransform();
                p.PushTransform(shape.Paper.CenterX - r.Card.CenterX, shape.Paper.Top - r.Card.Top, scale, r.Card.CenterX, r.Card.Top);
                Tape(p, r.Card.CenterX, r.Card.Top + (w * 0.006f), r.Card.Width * 0.28f, r.Card.Width * 0.071f, -3f, def.Accent.Lighten(0.42f));
                p.PopTransform();
                p.PopAlpha();
            }

            p.PopTransform();
            if (closing >= 0f)
            {
                return;
            }

            float shine = MemoryLaneLook.In(since, MemoryLaneLook.ShineAt, MemoryLaneLook.ShineSeconds);
            if (shine > 0f && shine < 1f)
            {
                Shine(p, r.Picture, shine);
            }

            float shown = since - MemoryLaneLook.CloseShows;
            if (shown > 0f)
            {
                p.PushTransform(0f, 0f, Kit.Pop(shown), r.Close.CenterX, r.Close.CenterY);
                Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", app.CloseMemory);
                p.PopTransform();
            }
        }

        /// <summary>What lies behind an open photo: its own blurred picture over the whole screen, a little darkened.</summary>
        public static void Backdrop(IPainter p, MemoryDef def, float alpha, float veil = 0.38f)
        {
            if (alpha <= 0f)
            {
                return;
            }

            var screen = new Box(0f, 0f, p.Width, p.Height);
            p.PushAlpha(alpha);
            p.FillRect(screen, C.SketchVeil);
            string blur = PainterBase.DecorPrefix + MemoryCatalog.Blur(def);
            if (p.SpriteSize(blur) is (int bw, int bh) && bw > 0)
            {
                float k = Math.Max(p.Width / bw, p.Height / bh);
                p.PushAlpha(1f - veil);
                p.Sprite(blur, Box.FromCenter(screen.CenterX, screen.CenterY, bw * k, bh * k));
                p.PopAlpha();
            }

            p.PopAlpha();
        }

        /// <summary>A photo's paper with the part of its big picture in it.</summary>
        public static void Paper(IPainter p, MemoryDef def, PhotoShape shape, float w)
        {
            p.Mark("ui.memory.photo");
            Box card = shape.Paper;
            Shadow(p, card, 0.45f);
            p.FillRoundGradient(card, shape.Radius, C.MemoryPaper, C.MemoryPaperLow);
            p.StrokeRound(card, shape.Radius, Math.Max(1f, w * 0.0025f), C.MemoryPaperEdge);
            Part(p, MemoryCatalog.Photo(def), shape.Part, shape.Picture);
            p.StrokeRound(shape.Picture, w * 0.004f, w * 0.0025f, C.MemoryShadow.WithAlpha(0.22f));
        }

        private static void Shine(IPainter p, Box picture, float s)
        {
            p.PushClip(picture);
            float x = picture.Left + (picture.Width * 1.9f * s) - (picture.Width * 0.45f), band = picture.Width * 0.16f, lean = picture.Height * 0.22f, light = (float)Math.Sin(s * Math.PI);
            p.FillPolygon(new[] { x, picture.Top, x + band, picture.Top, x + band - lean, picture.Bottom, x - lean, picture.Bottom }, 4, Rgba.White.WithAlpha(0.32f * light));
            p.FillPolygon(new[] { x + (band * 1.3f), picture.Top, x + (band * 1.55f), picture.Top, x + (band * 1.55f) - lean, picture.Bottom, x + (band * 1.3f) - lean, picture.Bottom }, 4, Rgba.White.WithAlpha(0.24f * light));
            p.PopClip();
        }

        // ---- Small pieces ----

        /// <summary>A memory's small photo (its own small picture).</summary>
        public static void Small(IPainter p, MemoryDef def, PhotoPlace place)
        {
            p.Mark("ui.memory.photo");
            PhotoShape shape = MemoryLaneLook.SmallPhoto(place, def);
            float wide = place.Wide;
            p.PushRotate(place.Turn, place.X, place.Y);
            Shadow(p, shape.Paper, 0.45f, 0.032f);
            p.FillRoundGradient(shape.Paper, shape.Radius, C.MemoryPaper, C.MemoryPaperLow);
            p.StrokeRound(shape.Paper, shape.Radius, Math.Max(1f, wide * 0.006f), C.MemoryPaperEdge.WithAlpha(0.8f));
            string picture = PainterBase.DecorPrefix + MemoryCatalog.Small(def);
            if (p.SpriteSize(picture) != null)
            {
                p.Sprite(picture, shape.Picture);
            }

            p.StrokeRound(shape.Picture, 1f, Math.Max(1f, wide * 0.005f), C.MemoryShadow.WithAlpha(0.18f));
            p.PopTransform();
        }

        /// <summary>The part of a decor picture (shares of it) in <paramref name="box"/>.</summary>
        private static void Part(IPainter p, string picture, Box part, Box box)
        {
            string name = PainterBase.DecorPrefix + picture;
            if (p.SpriteSize(name) is (int w, int h) && w > 0)
            {
                p.SpritePart(name, new Box(part.Left * w, part.Top * h, part.Right * w, part.Bottom * h), box);
            }
        }

        /// <summary>The next memory's empty place: a dashed outline with a soft question mark.</summary>
        private static void Empty(IPainter p, PhotoPlace place, float share)
        {
            p.Mark("ui.memory.place");
            float wide = place.Wide * share;
            Box box = Box.FromCenter(place.X, place.Y, wide, wide * MemoryLaneLook.SmallPaperAspect);
            p.PushRotate(place.Turn, place.X, place.Y);
            p.FillRound(box, wide * 0.06f, C.MemoryPlace.WithAlpha(0.75f));
            p.StrokeRound(box, wide * 0.06f, wide * 0.022f, C.MemoryPlaceLine.WithAlpha(0.75f), wide * 0.08f, wide * 0.06f);
            Label(p, box.Inset(wide * 0.2f), PlaytestText.T("memories.unknown"), Plain(C.MemoryPlaceLine), share: 0.6f);
            p.PopTransform();
        }

        /// <summary>The section's icon: two tilted photos, the front one with the game's lotus.</summary>
        private static void PhotosIcon(IPainter p, Box box)
        {
            p.Mark("ui.memory.icon");
            float wide = box.Width * 0.62f, tall = wide * 1.2f, rim = wide * 0.09f;
            for (int i = 0; i < 2; i++)
            {
                float cx = box.CenterX + ((i == 0 ? 0.17f : -0.13f) * box.Width), cy = box.CenterY + ((i == 0 ? -0.02f : 0.03f) * box.Width);
                Box paper = Box.FromCenter(cx, cy, wide, tall);
                p.PushRotate(i == 0 ? 13f : -9f, cx, cy);
                Shadow(p, paper, 0.45f, 0.05f);
                p.FillRoundGradient(paper, wide * 0.07f, C.MemoryPaper, C.MemoryPaperLow);
                p.StrokeRound(paper, wide * 0.07f, Math.Max(1f, wide * 0.02f), C.MemoryPaperEdge);
                var picture = new Box(paper.Left + rim, paper.Top + rim, paper.Right - rim, paper.Bottom - (wide * 0.24f));
                p.FillRoundGradient(picture, wide * 0.03f, i == 0 ? C.MemorySky : C.MemorySun, i == 0 ? C.MemorySkyDeep : C.MemoryRose);
                if (i == 1)
                {
                    Kit.Lotus(p, Box.FromCenter(picture.CenterX, picture.CenterY, picture.Width * 0.92f, picture.Width * 0.92f));
                }

                p.PopTransform();
            }
        }

        /// <summary>The round stamp in a photo's foot: two rings, the event's picture and the year.</summary>
        private static void Stamp(IPainter p, MemoryDef def, Box box, string year)
        {
            p.Mark("ui.memory.stamp");
            float cx = box.CenterX, cy = box.CenterY, size = box.Width;
            p.PushRotate(-10f, cx, cy);
            p.FillCircle(cx, cy, size * 0.52f, C.MemoryStamp);
            p.StrokeCircle(cx, cy, size * 0.49f, size * 0.03f, def.Deep.WithAlpha(0.85f));
            p.StrokeCircle(cx, cy, size * 0.43f, size * 0.012f, def.Deep.WithAlpha(0.85f));
            string name = PainterBase.DecorPrefix + def.Stamp;
            if (p.SpriteSize(name) is (int iw, int ih) && iw > 0)
            {
                p.Sprite(name, PainterBase.Fit(Box.FromCenter(cx, cy - (size * 0.12f), size * def.StampShare, size * def.StampShare), iw, ih));
            }

            Label(p, Box.FromCenter(cx, cy + (size * 0.26f), size * 0.62f, size * 0.22f), year, Plain(def.Deep), share: 0.9f);
            p.PopTransform();
        }

        /// <summary>A strip of paper tape about (cx, cy): one shape with its torn ends, all but opaque, a gloss inside it and a thin shadow.</summary>
        private static void Tape(IPainter p, float cx, float cy, float wide, float tall, float turn, Rgba color)
        {
            p.Mark("ui.memory.tape");
            const int teeth = 5;
            Box b = Box.FromCenter(cx, cy, wide, tall);
            float[] Strip(float dy)
            {
                var points = new List<float>();
                float bite = tall * 0.10f;
                for (int i = 0; i <= teeth; i++)
                {
                    float y = b.Top + (tall * i / teeth) + dy;
                    points.Add(b.Right);
                    points.Add(y);
                    if (i < teeth)
                    {
                        points.Add(b.Right + bite);
                        points.Add(y + (tall * 0.5f / teeth));
                    }
                }

                for (int i = teeth; i >= 0; i--)
                {
                    float y = b.Top + (tall * i / teeth) + dy;
                    points.Add(b.Left);
                    points.Add(y);
                    if (i > 0)
                    {
                        points.Add(b.Left - bite);
                        points.Add(y - (tall * 0.5f / teeth));
                    }
                }

                return points.ToArray();
            }

            p.PushRotate(turn, cx, cy);
            float[] shade = Strip(tall * 0.09f), strip = Strip(0f);
            p.FillPolygon(shade, shade.Length / 2, C.MemoryShadow.WithAlpha(0.16f));
            p.FillPolygon(strip, strip.Length / 2, color.WithAlpha(0.97f));
            p.FillRect(new Box(b.Left, b.Top + (tall * 0.14f), b.Right, b.Top + (tall * 0.36f)), Rgba.White.WithAlpha(0.26f));
            p.PopTransform();
        }

        /// <summary>
        /// A soft shadow under a photo: one blurred picture stretched to any photo's size (a blur does not show it), so a photo growing
        /// frame by frame asks for nothing new and never holds a slow phone's page.
        /// </summary>
        private static void Shadow(IPainter p, Box box, float alpha, float drop = 0.024f)
        {
            p.Mark("ui.memory.shadow");
            const float wide = 220f, tall = 320f, blur = 9f;
            float spread = box.Width * blur / (wide - (2f * blur)), high = box.Height * blur / (tall - (2f * blur));
            var drawn = new Box(box.Left - spread, box.Top - high + (box.Width * drop), box.Right + spread, box.Bottom + high + (box.Width * drop));
            p.PushAlpha(alpha);
            p.PushSquash(drawn.Width / wide, drawn.Height / tall, drawn.CenterX, drawn.CenterY);
            p.Picture("ui.memory.shadow", Box.FromCenter(drawn.CenterX, drawn.CenterY, wide, tall), (pw, ph) => UiRaster.PhotoShadow(pw, ph, blur * pw / wide, 5f * pw / wide));
            p.PopTransform();
            p.PopAlpha();
        }

        /// <summary>The album's red ribbon with "NEW", its left end at (x, y), <paramref name="h"/> tall, tilted.</summary>
        private static void Ribbon(IPainter p, float x, float y, float h, float scale = 1f)
        {
            p.Mark("ui.album.new");
            string text = PlaytestText.T("profile.new");
            float letters = p.MeasureText(text, MemoryLaneLook.Letters, h * 0.66f / p.U(MemoryLaneLook.Letters.Size)), wide = letters + h, notch = h * 0.3f, inset = h * 0.08f;
            var band = new Box(x, y, x + wide, y + h);
            ColorSet red = GardenLook.Red;
            p.PushTransform(0f, 0f, scale, band.CenterX, band.CenterY);
            p.PushRotate(-7f, band.Left, band.Bottom);
            p.FillPolygon(new[] { band.Left, band.Top, band.Right, band.Top, band.Right - notch, band.CenterY, band.Right, band.Bottom, band.Left, band.Bottom }, 5, red.Line);
            p.FillPolygon(new[] { band.Left + inset, band.Top + inset, band.Right - (inset * 1.8f), band.Top + inset, band.Right - notch - inset, band.CenterY, band.Right - (inset * 1.8f), band.Bottom - inset, band.Left + inset, band.Bottom - inset }, 5, red.Face);
            p.FillRect(new Box(band.Left + inset, band.Top + (h * 0.14f), band.Right - notch - inset, band.Top + (h * 0.34f)), red.Top.WithAlpha(0.55f));
            Label(p, new Box(band.Left + (h * 0.2f), band.Top, band.Right - notch, band.Bottom), text, TextLook.OnColor(red), share: 0.66f);
            p.PopTransform();
            p.PopTransform();
        }

        internal static void Label(IPainter p, Box box, string text, TextLook look, bool left = false, float share = 0.9f) =>
            ProfileGamePainter.Label(p, box, text, MemoryLaneLook.Letters, look, left, share);

        private static TextLook Plain(Rgba c) => new TextLook(c, c, c, 0f, 0f, 0f);

        internal static TextLook White(Rgba outline) => new TextLook(Rgba.White, ShopBodyDesign.Cream, outline, 0.085f, 0.03f, 0.1f);
    }
}
