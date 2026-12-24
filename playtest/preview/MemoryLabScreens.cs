using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>The draft's screens (<see cref="MemoryLab"/>): the profile with its plaques, the two pages, the photo card, the guide.</summary>
    internal static partial class MemoryLab
    {
        /// <summary>What the profile's Achievements plaque shows: the new ones, and the goals closest to done once those were seen.</summary>
        internal sealed record Awards(IReadOnlyList<string> Fresh, IReadOnlyList<(string Id, int Value, int Goal)> Next, int Count, int Total);

        private static readonly (string, int, int)[] Goals = { ("tough_bloom", 7, 10), ("picture_explorer", 16, 25), ("breathing_room", 4, 10) };
        internal static readonly Awards ThreeNew = new Awards(new[] { "young_gardener", "natural_talent", "lotus_mind" }, Goals, 9, 27);
        internal static readonly Awards TwoNew = new Awards(new[] { "young_gardener", "natural_talent" }, Goals, 8, 27);
        internal static readonly Awards Seen = new Awards(Array.Empty<string>(), Goals, 9, 27);

        /// <summary>The plaques in the page's cream (false), or each with a coloured band under its title (true).</summary>
        internal static bool Coloured { get; set; }

        // ---- The profile ----

        /// <summary>The two plaques' boxes under the player's card.</summary>
        internal static (Box Awards, Box Memories) Plaques(IPainter p)
        {
            ProfilePageRegions r = ProfilePageLook.Page(p.Width, p.Height, p.Insets);
            float w = r.W, top = r.Card.Bottom + (w * 0.055f), gap = w * 0.05f, bottom = r.Safe.Bottom - (w * 0.03f);
            float tall = Math.Min(w * 0.60f, (bottom - top - gap) / 2f);
            if (tall < w * 0.60f)
            {
                // A short phone: closer together, and the achievements, with their names and counts, take the larger part.
                top -= w * 0.008f;
                gap = w * 0.034f;
                float both = bottom - top - gap, first = Math.Min(w * 0.60f, both * 0.535f);
                return (new Box(r.Card.Left, top, r.Card.Right, top + first), new Box(r.Card.Left, top + first + gap, r.Card.Right, bottom));
            }

            var one = new Box(r.Card.Left, top, r.Card.Right, top + tall);
            return (one, one.Offset(0f, tall + gap));
        }

        /// <summary>The profile's moments: how far its plaques have risen in, the newest photo has dropped onto its place, and the seen achievements have given theirs to the next goals (each 0 to 1).</summary>
        internal readonly record struct Moment(float Rise, float Drop, float Swap)
        {
            public static readonly Moment Still = new Moment(1f, 1f, 1f);
        }

        internal static void Profile(IPainter p, DesignApp app, Awards awards, IReadOnlyList<Memory> memories, bool fresh, float now, Moment? moment = null, Awards? before = null)
        {
            Moment show = moment ?? Moment.Still;
            ProfilePageRegions r = ProfilePageLook.Page(p.Width, p.Height, p.Insets);
            float w = r.W;

            // The page as it is, its achievements covered by the page's own backdrop, then the plaques.
            ProfileScreen.Draw(p, app);
            p.PushClip(new Box(0f, r.Card.Bottom + (w * 0.022f), p.Width, p.Height));
            Kit.SproutBackdrop(p);
            p.PopClip();
            (Box a, Box m) = Plaques(p);
            float riseA = Kit.Ease(Math.Min(1f, show.Rise * 1.35f)), riseM = Kit.Ease(Math.Max(0f, Math.Min(1f, (show.Rise * 1.35f) - 0.35f)));
            p.PushAlpha(riseA);
            p.PushTransform(0f, (1f - riseA) * w * 0.06f, 1f, 0f, 0f);
            Box well = Plaque(p, a, "Achievements", awards.Count + "/" + awards.Total, w, Rgba.FromHex("#FFB43A"), Rgba.FromHex("#EF7D10"), Rgba.FromHex("#7A2E00"),
                box => p.Sprite(PainterBase.BadgePrefix + "first_bloom", box));
            if (show.Swap < 1f && before != null)
            {
                // One after another a seen one shrinks away and the next goal pops in on its place: the strip never stands empty.
                for (int i = 0; i < 3; i++)
                {
                    float k = Visuals.Clamp01((show.Swap * 1.9f) - (0.45f * i));
                    AwardsStrip(p, well, k < 0.5f ? before : awards, w, now, k < 0.5f ? 1f - Kit.Ease(k * 2f) : Kit.Ease((k - 0.5f) * 2f), ribbons: false, only: i);
                }
            }
            else
            {
                AwardsStrip(p, well, awards, w, now);
            }

            if (awards.Fresh.Count > 0)
            {
                Alert(p, a, w);
            }

            p.PopTransform();
            p.PopAlpha();
            p.PushAlpha(riseM);
            p.PushTransform(0f, (1f - riseM) * w * 0.06f, 1f, 0f, 0f);

            well = Plaque(p, m, SectionName, memories.Count.ToString(), w, Rgba.FromHex("#C08BFF"), Rgba.FromHex("#7E45DB"), Rgba.FromHex("#37107A"), box =>
            {
                PhotosIcon(p, box);
            });
            MemoriesStrip(p, well, memories, fresh, w, show.Drop);
            if (fresh)
            {
                Alert(p, m, w);
            }

            p.PopTransform();
            p.PopAlpha();
        }

        internal const float GloveTipX = 0.19f, GloveTipY = 0.03f;

        internal static string SectionName { get; set; } = "Memory Lane";

        internal static void Alert(IPainter p, Box plaque, float w) =>
            Kit.AlertBadge(p, Box.FromCenter(plaque.Right - (w * 0.024f), plaque.Top + (w * 0.016f), w * 0.066f, w * 0.066f));

        /// <summary>A plaque: the slab (with its band in the coloured look), its icon, its title, the count in a pill, the arrow; returns its well.</summary>
        private static Box Plaque(IPainter p, Box box, string title, string count, float w, Rgba top, Rgba low, Rgba line, Action<Box> icon)
        {
            Slab(p, box, ShopBodyDesign.ProfileCard, w);
            float row = box.Top + (w * 0.075f), arrow = w * 0.098f;
            if (Coloured)
            {
                p.PushClipRound(box.Inset(w * 0.0015f), w * 0.0630f);
                p.FillRoundGradient(new Box(box.Left, box.Top, box.Right, box.Top + (w * 0.142f)), 0f, top, low);
                p.FillRoundGradient(new Box(box.Left, box.Top, box.Right, box.Top + (w * 0.075f)), 0f, Rgba.White.WithAlpha(0.30f), Rgba.White.WithAlpha(0f));
                p.FillRect(new Box(box.Left, box.Top + (w * 0.138f), box.Right, box.Top + (w * 0.142f)), line.WithAlpha(0.55f));
                p.PopClip();
            }

            Box go = Box.FromCenter(box.Right - (w * 0.045f) - (arrow / 2f), row, arrow, arrow);
            Arrow(p, go);
            float pillH = w * 0.066f, pillW = Math.Max(pillH * 1.5f, p.MeasureText(count, Big, pillH * 0.62f / p.U(Big.Size)) + (pillH * 0.9f));
            var pill = new Box(go.Left - (w * 0.022f) - pillW, row - (pillH / 2f), go.Left - (w * 0.022f), row + (pillH / 2f));
            p.FillRound(pill, pillH / 2f, Coloured ? line.WithAlpha(0.35f) : Rgba.FromHex("#F3D7A6"));
            if (!Coloured)
            {
                p.StrokeRound(pill, pillH / 2f, w * 0.0025f, Rgba.FromHex("#D9A866"));
            }

            Label(p, pill, count, Coloured ? Plain(Rgba.White) : ShopBodyDesign.Maroon, share: 0.62f);
            var mark = Box.FromCenter(box.Left + (w * 0.096f), row, w * 0.112f, w * 0.112f);
            icon(mark);
            Label(p, new Box(mark.Right + (w * 0.016f), row - (w * 0.05f), pill.Left - (w * 0.016f), row + (w * 0.05f)), title, Coloured ? White(line) : ShopBodyDesign.AmountLetters, left: true, share: 0.71f);
            var well = new Box(box.Left + (w * 0.032f), box.Top + (w * (Coloured ? 0.162f : 0.148f)), box.Right - (w * 0.032f), box.Bottom - (w * 0.034f));
            Well(p, well, w);
            return well;
        }

        /// <summary>
        /// The plaque's three places: the new achievements under their ribbons, else the goals closest to done, clearly not earned
        /// yet: under a "Next goals" line, smaller and paler, each with its count.
        /// </summary>
        private static void AwardsStrip(IPainter p, Box well, Awards awards, float w, float now, float scale = 1f, bool ribbons = true, int only = -1)
        {
            float cell = well.Width / 3f, nameH = w * 0.052f, foot = w * 0.060f, share = 0.82f, widest = 1f;
            bool goals = awards.Fresh.Count == 0;
            float head = goals ? w * 0.052f : 0f, side = Math.Min(cell * 0.92f, well.Height - head - nameH - foot - (w * (goals ? 0.030f : 0.044f)));
            float free = well.Height - head - side - nameH - foot, top = well.Top + head + (free * (goals ? 0.55f : 0.40f));
            (string Id, int Value, int Goal, bool Fresh) Place(int i) => i < awards.Fresh.Count
                ? (awards.Fresh[i], 1, 1, true)
                : (awards.Next[i - awards.Fresh.Count].Id, awards.Next[i - awards.Fresh.Count].Value, awards.Next[i - awards.Fresh.Count].Goal, false);
            for (int i = 0; i < 3; i++)
            {
                // One size of letters for the three names: the one that fits the longest.
                widest = Math.Max(widest, p.MeasureText(PlaytestText.T("profile.achievement." + Place(i).Id), Big, nameH * share / p.U(Big.Size)) / (cell * 0.90f));
            }

            if (goals && (only < 0 || only == 1))
            {
                p.PushAlpha(only < 0 ? 1f : scale);
                Label(p, Box.FromCenter(well.CenterX, well.Top + (w * 0.034f), well.Width * 0.6f, w * 0.050f), "Next goals", Plain(Rgba.FromHex("#A87443")), share: 0.86f);
                p.PopAlpha();
            }

            for (int i = 0; i < 3; i++)
            {
                (string id, int value, int goal, bool fresh) = Place(i);
                float cx = well.CenterX + ((i - 1) * cell);
                Box art = Box.FromCenter(cx, top + (side / 2f), side, side);
                if (scale < 0.02f || (only >= 0 && i != only))
                {
                    continue;
                }

                p.PushTransform(0f, 0f, scale, cx, only >= 0 ? art.CenterY : well.CenterY);
                if (fresh)
                {
                    // A warm light breathing behind a new one.
                    float breath = 0.5f + (0.5f * (float)Math.Sin((now * 2.6f) + (i * 0.8f)));
                    for (int g = 4; g >= 1; g--)
                    {
                        p.FillCircle(cx, art.CenterY, side * (0.34f + (0.05f * g)), Rgba.FromHex("#FFE27A").WithAlpha(0.13f + (0.05f * breath)));
                    }
                }

                Medal(p, id, Box.FromCenter(cx, art.CenterY, side, side), fresh ? 1f : goals ? 0.88f : 0.78f, fresh ? 1f : 0.62f);
                Label(p, Box.FromCenter(cx, art.Bottom + (nameH / 2f), cell, nameH), PlaytestText.T("profile.achievement." + id), fresh ? ShopBodyDesign.Maroon : Plain(Rgba.FromHex("#8A5A34")), share: share / widest);
                Box pill = Box.FromCenter(cx, art.Bottom + nameH + (foot * 0.5f), cell * 0.74f, w * 0.044f);
                Progress(p, pill, fresh ? "Done!" : value + "/" + goal, value / (float)goal, fresh);
                if (fresh && ribbons)
                {
                    float h = side * 0.20f;
                    NewRibbon(p, Math.Max(well.Left + (w * 0.006f), cx - (side * 0.54f)), art.Top - (w * 0.002f), h, 1f + (0.03f * (float)Math.Sin((now * 4f) + i)));
                }

                p.PopTransform();
            }
        }

        /// <summary>An achievement's medal in its box; a wide one (the row of places) drawn larger, so the row reads as one size.</summary>
        private static void Medal(IPainter p, string id, Box box, float share, float alpha)
        {
            float k = share * (id == "breathing_room" ? 1.16f : 1f);
            p.PushAlpha(alpha);
            p.Sprite(PainterBase.BadgePrefix + id, Box.FromCenter(box.CenterX, box.CenterY, box.Width * k, box.Height * k));
            p.PopAlpha();
        }

        /// <summary>A progress pill: the green one of something done, or the light one filled as far as it is.</summary>
        private static void Progress(IPainter p, Box pill, string text, float k, bool done, float share = 0.78f)
        {
            float line = Math.Max(1.2f, pill.Height * 0.05f);
            if (done)
            {
                p.FillRound(pill.Inset(-line * 1.4f), pill.Height * 0.6f, Rgba.White);
                p.FillRoundGradient(pill, pill.Height / 2f, Rgba.FromHex("#9BE83A"), Rgba.FromHex("#46A814"));
                Label(p, pill, text, ShopBodyDesign.MoneyLetters, share: share);
                return;
            }

            p.FillRound(pill, pill.Height / 2f, Rgba.FromHex("#F1D6A4"));
            if (k > 0f)
            {
                p.PushClipRound(pill, pill.Height / 2f);
                p.FillRoundGradient(new Box(pill.Left, pill.Top, pill.Left + (pill.Width * Math.Max(0.12f, k)), pill.Bottom), 0f, Rgba.FromHex("#B9EE6B"), Rgba.FromHex("#79CB35"));
                p.PopClip();
            }

            p.StrokeRound(pill, pill.Height / 2f, line, Rgba.FromHex("#C08A4E"));
            Label(p, pill, text, ShopBodyDesign.Maroon, share: share);
        }

        private static void MemoriesStrip(IPainter p, Box well, IReadOnlyList<Memory> memories, bool fresh, float w, float drop = 1f)
        {
            float wide = Math.Min(w * 0.244f, well.Height * 0.70f);
            float step = well.Width / 3f;
            for (int i = 0; i < 3; i++)
            {
                float cx = well.CenterX + ((i - 1) * step), cy = well.CenterY, turn = i == 0 ? -5f : i == 1 ? 3f : -3f;
                if (i < memories.Count)
                {
                    float d = i == 0 ? drop : 1f;
                    if (d < 1f)
                    {
                        Empty(p, cx, cy, wide * 0.94f, turn);
                    }

                    if (d > 0f)
                    {
                        // It drops onto its place and swings once.
                        float k = Kit.Ease(Math.Min(1f, d * 1.6f)), swing = d < 1f ? (float)Math.Sin(d * Math.PI * 3f) * (1f - d) * 7f : 0f;
                        Print(p, memories[i], cx, cy - ((1f - k) * w * 0.10f), wide * (1.35f - (0.35f * k)), turn + swing, alpha: Math.Min(1f, d * 4f));
                    }

                    if (i == 0 && fresh && d >= 1f)
                    {
                        NewRibbon(p, cx - (wide * 0.60f), cy - (wide * 0.64f), wide * 0.20f);
                    }
                }
                else
                {
                    Empty(p, cx, cy, wide * 0.94f, turn);
                }
            }
        }

        // ---- The achievements' page ----

        internal static bool FreshOnPage { get; set; } = true;

        internal static void AwardsPage(IPainter p, DesignApp app, float scroll, float now)
        {
            ProfilePageRegions r = ProfilePageLook.Page(p.Width, p.Height, p.Insets);
            float w = r.W;
            Kit.SproutBackdrop(p);
            var strip = new Box(r.Card.Left, r.Card.Top, r.Card.Right, r.Card.Top + (w * 0.13f));
            float gap = w * 0.0141f, tw = (strip.Width - (2f * gap)) / 3f, th = tw * ProfilePageLook.TileAspect, top = strip.Bottom + (w * 0.05f);
            var clip = new Box(0f, strip.Bottom + (w * 0.022f), p.Width, p.Height);
            var values = new Dictionary<string, long>
            {
                ["first_bloom"] = 1, ["natural_talent"] = 1, ["tough_bloom"] = 7, ["breathing_room"] = 4, ["lotus_mind"] = 1, ["better_together"] = 8, ["picture_explorer"] = 16, ["young_gardener"] = 25,
                ["chain_reaction"] = 3, ["key_keeper"] = 3,
            };
            string[] fresh = FreshOnPage ? new[] { "young_gardener", "natural_talent", "lotus_mind" } : Array.Empty<string>();
            List<AchievementDef> all = fresh.Select(id => Achievements.ById(id)!).Concat(Achievements.All.Where(d => values.ContainsKey(d.Id) && !fresh.Contains(d.Id))).Concat(Achievements.All.Where(d => !values.ContainsKey(d.Id))).ToList();
            p.PushClip(clip);
            for (int i = 0; i < all.Count; i++)
            {
                float x = strip.Left + ((i % 3) * (tw + gap)), y = top + ((i / 3) * (th + gap)) - scroll;
                if (y > p.Height || y + th < clip.Top - (w * 0.02f))
                {
                    continue;
                }

                var tile = new Box(x, y, x + tw, y + th);
                AwardTile(p, tile, new AchievementState(all[i], values.TryGetValue(all[i].Id, out long v) ? v : 0), i < fresh.Length, all[i].Id == "first_bloom", w);
            }

            p.PopClip();
            Slab(p, strip, ShopBodyDesign.ProfileCard, w, 0.05f);
            Label(p, new Box(strip.Left + (w * 0.045f), strip.Top, strip.Left + (w * 0.25f), strip.Bottom), "9/27", ShopBodyDesign.AmountLetters, left: true, share: 0.52f);
            float barH = w * 0.05f;
            var bar = new Box(strip.Left + (w * 0.26f), strip.CenterY - (barH / 2f), strip.Right - (w * 0.045f), strip.CenterY + (barH / 2f));
            p.FillRound(bar, barH / 2f, Rgba.FromHex("#D9A866"));
            p.FillRound(bar.Inset(w * 0.004f), barH / 2f, Rgba.FromHex("#C08A4E"));
            p.FillRoundGradient(new Box(bar.Left + (w * 0.004f), bar.Top + (w * 0.004f), bar.Left + (bar.Width * 9f / 27f), bar.Bottom - (w * 0.004f)), barH / 2f, Rgba.FromHex("#9BE83A"), Rgba.FromHex("#46A814"));

            // Today's note stays under the medals: a medal is still worn from here.
            Box note = Box.FromCenter(r.Safe.CenterX, Math.Min(p.Height - (w * 0.07f), r.Safe.Bottom - (w * 0.045f)), w * 0.62f, w * 0.078f);
            p.Mark("ui.profile.note");
            Slab(p, note, ShopBodyDesign.ProfileNote, w, 0.039f);
            Label(p, note.Inset(note.Height * 0.16f), "Tap a badge to wear it", ShopBodyDesign.NoteLetters, share: 0.80f);
            Kit.PageHeader(p, r.Header, "Achievements", back: true);
        }

        /// <summary>
        /// An achievement's card on its page: in full colour with the green check at its corner once its first step is reached (these
        /// are what "9/27" counts), pale with the padlock before; the pill filled as far as its next step is; a new one keeps the
        /// plaque's green "Done!" and its ribbon for the visit; the worn one in today's green rim.
        /// </summary>
        private static void AwardTile(IPainter p, Box tile, AchievementState state, bool fresh, bool worn, float w)
        {
            Slab(p, tile, ShopBodyDesign.ProfileTile, w, 0.047f);
            if (worn)
            {
                p.Mark("ui.profile.worn");
                Box ring = tile.Inset(-w * 0.006f);
                float radius = w * 0.053f, thickness = w * 0.0117f;
                p.Picture("lab.memory.worn", ring, (pw, ph) => ShopBodyRaster.Ring(pw, ph, radius * pw / ring.Width, thickness * pw / ring.Width, ShopBodyDesign.ProfileWorn));
            }

            bool earned = state.Tier > 0 || state.Complete;
            Medal(p, state.Def.Id, ProfilePageLook.TilePicture(tile), 1f, earned ? 1f : 0.45f);
            Label(p, ProfilePageLook.TileLabel(tile), PlaytestText.T(state.Def.NameKey), earned ? ShopBodyDesign.Maroon : Plain(Rgba.FromHex("#8A5A34")), share: 0.86f);
            bool done = fresh || state.Complete;
            Box whole = ProfilePageLook.TilePill(tile), pill = Box.FromCenter(tile.CenterX, whole.CenterY, whole.Width * 0.94f, whole.Height * 0.88f);
            Progress(p, pill, done ? "Done!" : state.Shown + "/" + state.Goal, state.Shown / (float)Math.Max(1, state.Goal), done, 0.74f);
            float mark = w * 0.066f, mx = tile.Right - (w * 0.036f), my = tile.Top + (w * 0.038f);
            if (earned)
            {
                Kit.CheckBadge(p, mx, my, mark);
            }
            else
            {
                Kit.LockBadge(p, mx, my, mark * 0.84f);
            }

            if (fresh)
            {
                NewRibbon(p, tile.Left - (w * 0.006f), tile.Top + (w * 0.012f), w * 0.052f);
            }
        }

        // ---- The memories' page ----

        /// <summary>A memory's card and its View button.</summary>
        internal static (Box Card, Box View) MemoryCard(IPainter p, int index)
        {
            ProfilePageRegions r = ProfilePageLook.Page(p.Width, p.Height, p.Insets);
            float w = r.W, tall = w * 0.54f, gap = w * 0.05f, top = r.Card.Top + (index * (tall + gap));
            var card = new Box(r.Card.Left, top, r.Card.Right, top + tall);
            float bw = w * 0.40f, bh = w * 0.135f, cx = card.Left + (w * 0.667f);
            return (card, Box.FromCenter(cx, card.Bottom - (w * 0.045f) - (bh / 2f), bw, bh));
        }

        /// <summary>A memory's small photo on its card: its middle, width and tilt.</summary>
        internal static (float X, float Y, float Wide, float Turn) CardPrint(IPainter p, int index)
        {
            (Box card, _) = MemoryCard(p, index);
            float w = W(p);
            return (card.Left + (w * 0.218f), card.CenterY - (w * 0.002f), w * 0.342f, index % 2 == 0 ? -4f : 3f);
        }

        internal static void MemoriesPage(IPainter p, IReadOnlyList<Memory> memories, int fresh, float now, int hidden = -1)
        {
            ProfilePageRegions r = ProfilePageLook.Page(p.Width, p.Height, p.Insets);
            float w = r.W;
            Kit.SproutBackdrop(p);
            for (int i = 0; i < memories.Count; i++)
            {
                (Box card, Box view) = MemoryCard(p, i);
                Memory m = memories[i];
                Slab(p, card, ShopBodyDesign.ProfileCard, w);
                (float px, float py, float wide, float turn) = CardPrint(p, i);
                if (i != hidden)
                {
                    Print(p, m, px, py, wide, turn);
                    if (i != fresh)
                    {
                        Tape(p, px, py - (wide * 0.585f), w * 0.12f, w * 0.036f, i % 2 == 0 ? -7f : 6f, m.Accent.Lighten(0.45f));
                    }
                }

                // The name in one size on every card, a long one on two lines.
                float cx = view.CenterX, high = w * 0.088f, room = w * 0.47f;
                bool two = p.MeasureText(m.Name, Big, high * 0.92f / p.U(Big.Size)) > room && m.Name.Contains(' ');
                string[] lines = two ? new[] { m.Name.Substring(0, m.Name.IndexOf(' ')), m.Name.Substring(m.Name.IndexOf(' ') + 1) } : new[] { m.Name };
                float block = (lines.Length * high) + (w * 0.062f), y = card.Top + ((view.Top - card.Top - block) * 0.55f);
                foreach (string line in lines)
                {
                    Label(p, Box.FromCenter(cx, y + (high / 2f), room, high), line, White(m.Deep), share: 0.92f);
                    y += high;
                }

                Label(p, Box.FromCenter(cx, y + (w * 0.034f), room, w * 0.056f), m.Day, ShopBodyDesign.Maroon, share: 0.82f);
                Kit.PrimaryButton(p, view, "View", () => { }, ProfilePageLook.SaveType);
                if (i == fresh)
                {
                    NewRibbon(p, card.Left - (w * 0.006f), card.Top + (w * 0.02f), w * 0.062f);
                }
            }

            // The next one's place: the same raised card with an empty photo.
            (Box after, _) = MemoryCard(p, memories.Count);
            if (after.Bottom < p.Height)
            {
                Slab(p, after, ShopBodyDesign.ProfileCard, w);
                (float ex, float ey, float ew, float turn) = CardPrint(p, memories.Count);
                Empty(p, ex, ey, ew * 0.95f, turn);
                float cx = after.Left + (w * 0.667f), room = w * 0.47f;
                Label(p, Box.FromCenter(cx, after.CenterY - (w * 0.080f), room, w * 0.088f), "Next event", ShopBodyDesign.AmountLetters, share: 0.86f);
                Label(p, Box.FromCenter(cx, after.CenterY + (w * 0.010f), room, w * 0.058f), "Finish it to keep", Plain(Rgba.FromHex("#8A5A34")), share: 0.80f);
                Label(p, Box.FromCenter(cx, after.CenterY + (w * 0.068f), room, w * 0.058f), "its picture here", Plain(Rgba.FromHex("#8A5A34")), share: 0.80f);
            }

            Kit.PageHeader(p, r.Header, SectionName, back: true);
        }

        // ---- The photo ----

        /// <summary>The photo card's boxes: the card, the picture in it and the close.</summary>
        internal static (Box Card, Box Picture, Box Close) PhotoBoxes(IPainter p, PhotoLook look)
        {
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            float w = safe.Width, close = w * 0.125f;
            (float side, float top, float foot) = look switch
            {
                PhotoLook.Instant => (0.042f, 0.042f, 0.185f),
                PhotoLook.Framed => (0.056f, 0.092f, 0.056f),
                _ => (0.075f, 0.075f, 0.215f),
            };
            const float aspect = 1.774f;
            float over = look == PhotoLook.Framed ? w * 0.125f : w * 0.055f, room = safe.Height - (w * 0.05f) - over;
            float share = 0.90f, wide = w * share;
            float tall = ((wide - (2f * side * w)) * aspect) + ((top + foot) * w);
            if (tall > room)
            {
                wide = ((room - ((top + foot) * w)) / aspect) + (2f * side * w);
                tall = room;
            }

            float cy = safe.Top + over + ((safe.Height - over) / 2f) - (w * 0.01f);
            Box card = Box.FromCenter(safe.CenterX, cy, wide, tall);
            var picture = new Box(card.Left + (side * w), card.Top + (top * w), card.Right - (side * w), card.Bottom - (foot * w));
            return (card, picture, Box.FromCenter(card.Right - (close * 0.24f), card.Top + (close * 0.20f), close, close));
        }

        /// <summary>The photo card over the page: the event's own blurred picture under a veil, then the card in one of its looks.</summary>
        internal static void Photo(IPainter p, Memory m, PhotoLook look, float since, float veil = 1f)
        {
            PhotoBackdrop(p, m, veil);
            PhotoCard(p, m, look, 1f);
            (Box card, _, Box close) = PhotoBoxes(p, look);
            float pop = Math.Max(0f, Math.Min(1f, (since - 0.25f) / 0.2f));
            if (pop > 0f)
            {
                p.PushTransform(0f, 0f, Kit.Pop(since - 0.25f), close.CenterX, close.CenterY);
                p.PushAlpha(pop);
                Kit.RoundButton(p, close.CenterX, close.CenterY, close.Width, "ui.close", () => { });
                p.PopAlpha();
                p.PopTransform();
            }

            // A shine sweeping over the picture once.
            float s = (since - 0.35f) / 0.7f;
            if (s > 0f && s < 1f)
            {
                (_, Box picture, _) = PhotoBoxes(p, look);
                p.PushClip(picture);
                float x = picture.Left + ((picture.Width * 1.9f) * s) - (picture.Width * 0.45f), band = picture.Width * 0.16f, lean = picture.Height * 0.22f;
                p.FillPolygon(new[] { x, picture.Top, x + band, picture.Top, x + band - lean, picture.Bottom, x - lean, picture.Bottom }, 4, Rgba.White.WithAlpha(0.32f * (float)Math.Sin(s * Math.PI)));
                p.FillPolygon(new[] { x + (band * 1.3f), picture.Top, x + (band * 1.55f), picture.Top, x + (band * 1.55f) - lean, picture.Bottom, x + (band * 1.3f) - lean, picture.Bottom }, 4, Rgba.White.WithAlpha(0.24f * (float)Math.Sin(s * Math.PI)));
                p.PopClip();
            }
        }

        /// <summary>What lies behind an open photo: the event's own blurred picture under a veil.</summary>
        internal static void PhotoBackdrop(IPainter p, Memory m, float alpha)
        {
            var screen = new Box(0f, 0f, p.Width, p.Height);
            p.PushAlpha(alpha);
            p.FillRect(screen, C.SketchVeil);
            string blur = PainterBase.DecorPrefix + m.Picture.Replace("still", "blur") + ".jpg";
            if (p.SpriteSize(blur) is (int bw, int bh) && bw > 0)
            {
                float k = Math.Max(p.Width / bw, p.Height / bh);
                p.PushAlpha(0.62f);
                p.Sprite(blur, Box.FromCenter(screen.CenterX, screen.CenterY, bw * k, bh * k));
                p.PopAlpha();
            }

            p.PopAlpha();
        }

        /// <summary>
        /// The white photo on its way between the small one on the card (<paramref name="k"/> 0) and the big one (1): its paper, the
        /// picture's cut and its tilt grow together, so it never jumps; the name, the stamp and the tape come in at the end.
        /// </summary>
        internal static void PhotoGrowing(IPainter p, Memory m, int index, float k)
        {
            static float Mix(float a, float b, float t) => a + ((b - a) * t);
            (float sx, float sy, float sw, float turn) = CardPrint(p, index);
            (Box big, Box picture, _) = PhotoBoxes(p, PhotoLook.Instant);
            float w = W(p), wide = Mix(sw, big.Width, k), tall = Mix(sw * 1.18f, big.Height, k), rim = Mix(sw * 0.055f, picture.Left - big.Left, k), foot = Mix(sw * 0.15f, big.Bottom - picture.Bottom, k);
            Box card = Box.FromCenter(Mix(sx, big.CenterX, k), Mix(sy, big.CenterY, k), wide, tall);
            Box part = new Box(Mix(m.Small.Left, m.Big.Left, k), Mix(m.Small.Top, m.Big.Top, k), Mix(m.Small.Right, m.Big.Right, k), Mix(m.Small.Bottom, m.Big.Bottom, k));
            p.PushRotate(Mix(turn, 0f, k), card.CenterX, card.CenterY);
            InstantPaper(p, m, card, new Box(card.Left + rim, card.Top + rim, card.Right - rim, card.Bottom - foot), part, Mix(sw * 0.03f, w * 0.022f, k), w);
            float late = Math.Max(0f, (k - 0.55f) / 0.45f), scale = card.Width / big.Width;
            if (late > 0f)
            {
                p.PushAlpha(late);
                p.PushTransform(card.CenterX - big.CenterX, card.Bottom - big.Bottom, scale, big.CenterX, big.Bottom);
                InstantFoot(p, m, big, picture, w);
                p.PopTransform();
                p.PushTransform(card.CenterX - big.CenterX, card.Top - big.Top, scale, big.CenterX, big.Top);
                InstantTape(p, m, big, w);
                p.PopTransform();
                p.PopAlpha();
            }

            p.PopTransform();
        }

        private static void InstantPaper(IPainter p, Memory m, Box card, Box picture, Box part, float radius, float w)
        {
            Shadow(p, card, radius, card.Width * 0.045f, card.Width * 0.022f, 0.45f);
            p.FillRoundGradient(card, radius, Paper, PaperLow);
            p.StrokeRound(card, radius, Math.Max(1f, w * 0.0025f), PaperEdge);
            Part(p, m.Picture, part, picture);
            p.StrokeRound(picture, w * 0.004f, w * 0.0025f, Rgba.Black.WithAlpha(0.22f));
        }

        private static void InstantTape(IPainter p, Memory m, Box card, float w) => Tape(p, card.CenterX, card.Top + (w * 0.006f), w * 0.25f, w * 0.064f, -3f, m.Accent.Lighten(0.42f));

        private static void InstantFoot(IPainter p, Memory m, Box card, Box picture, float w)
        {
            var foot = new Box(card.Left + (w * 0.05f), picture.Bottom, card.Right - (w * 0.05f), card.Bottom);
            Label(p, new Box(foot.Left, foot.Top + (foot.Height * 0.12f), foot.Right - (w * 0.17f), foot.Top + (foot.Height * 0.62f)), m.Name, White(m.Deep), left: true, share: 0.92f);
            Label(p, new Box(foot.Left + (w * 0.004f), foot.Top + (foot.Height * 0.62f), foot.Right - (w * 0.17f), foot.Top + (foot.Height * 0.89f)), m.Day, ShopBodyDesign.Maroon, left: true, share: 0.88f);
            Postmark(p, m, card.Right - (w * 0.118f), foot.CenterY, w * 0.158f, m.Day.Substring(m.Day.Length - 4));
        }

        /// <summary>The card itself, without the veil and the close.</summary>
        internal static void PhotoCard(IPainter p, Memory m, PhotoLook look, float alpha)
        {
            float w = W(p);
            (Box card, Box picture, _) = PhotoBoxes(p, look);
            switch (look)
            {
                case PhotoLook.Instant:
                {
                    InstantPaper(p, m, card, picture, m.Big, w * 0.022f, w);
                    InstantTape(p, m, card, w);
                    InstantFoot(p, m, card, picture, w);
                    break;
                }

                case PhotoLook.Framed:
                {
                    float corner = w * 0.034f;
                    Shadow(p, card, corner, w * 0.042f, w * 0.02f, 0.5f);
                    p.FillRound(card, corner, C.SketchFrameEdge);
                    p.FillRoundGradient(card.Inset(w * 0.004f), corner - (w * 0.004f), C.SketchFrameTop, C.SketchFrame);
                    Box mat = card.Inset(w * 0.034f);
                    p.FillRound(mat.Inset(-w * 0.004f), corner * 0.6f, C.SketchFrameEdge);
                    p.FillRound(mat, corner * 0.55f, C.SketchMat);
                    Part(p, m.Picture, m.Big, picture);
                    p.StrokeRound(picture, w * 0.004f, w * 0.004f, C.SketchFrameEdge.WithAlpha(0.55f));
                    Box sign = Box.FromCenter(card.CenterX, card.Top - (w * 0.012f), w * 0.64f, w * 0.64f / PageHeader.SignAspect);
                    Kit.WoodSign(p, sign, m.Name, PopupDesign.Title, SignDecor.Ivy);
                    Box plate = Box.FromCenter(card.CenterX, card.Bottom - (w * 0.018f), w * 0.36f, w * 0.074f);
                    p.FillRound(plate.Offset(0f, w * 0.006f), plate.Height / 2f, C.SketchVeil.WithAlpha(0.35f));
                    p.FillRound(plate, plate.Height / 2f, Rgba.FromHex("#A8650F"));
                    p.FillRoundGradient(plate.Inset(w * 0.005f), plate.Height / 2f, Rgba.FromHex("#FFE08A"), Rgba.FromHex("#F0AE2B"));
                    Label(p, plate, m.Day, ShopBodyDesign.Maroon, share: 0.56f);
                    break;
                }

                default:
                {
                    Shadow(p, card, w * 0.03f, w * 0.042f, w * 0.02f, 0.45f);
                    // The page under it, a little turned, then the page.
                    p.PushRotate(1.6f, card.CenterX, card.CenterY);
                    p.FillRound(card, w * 0.03f, Rgba.FromHex("#E3C792"));
                    p.PopTransform();
                    p.FillRoundGradient(card, w * 0.03f, Rgba.FromHex("#FFF6DD"), Rgba.FromHex("#F7E3B6"));
                    p.StrokeRound(card, w * 0.03f, w * 0.004f, Rgba.FromHex("#CFA566"));
                    p.StrokeRound(card.Inset(w * 0.026f), w * 0.018f, w * 0.0035f, m.Accent.WithAlpha(0.6f), w * 0.022f, w * 0.014f);
                    Box paper = picture.Inset(-w * 0.016f);
                    p.FillRect(paper.Offset(w * 0.004f, w * 0.008f), Rgba.Black.WithAlpha(0.2f));
                    p.FillRect(paper, Rgba.White);
                    Part(p, m.Picture, m.Big, picture);
                    foreach ((float x, float y, float dx, float dy) in new[] { (paper.Left, paper.Top, 1f, 1f), (paper.Right, paper.Top, -1f, 1f), (paper.Left, paper.Bottom, 1f, -1f), (paper.Right, paper.Bottom, -1f, -1f) })
                    {
                        float o = w * 0.012f, s = w * 0.085f;
                        p.FillPolygon(new[] { x - (dx * o), y - (dy * o), x + (dx * s), y - (dy * o), x - (dx * o), y + (dy * s) }, 3, m.Deep);
                        p.FillPolygon(new[] { x - (dx * o * 0.4f), y - (dy * o * 0.4f), x + (dx * s * 0.78f), y - (dy * o * 0.4f), x - (dx * o * 0.4f), y + (dy * s * 0.78f) }, 3, m.Accent);
                    }

                    var foot = new Box(card.Left + (w * 0.07f), paper.Bottom, card.Right - (w * 0.07f), card.Bottom);
                    Label(p, new Box(foot.Left, foot.Top + (foot.Height * 0.08f), foot.Right - (w * 0.175f), foot.Top + (foot.Height * 0.52f)), m.Name, White(m.Deep), left: true, share: 0.88f);
                    Label(p, new Box(foot.Left, foot.Top + (foot.Height * 0.53f), foot.Right - (w * 0.175f), foot.Top + (foot.Height * 0.80f)), m.Day, ShopBodyDesign.Maroon, left: true, share: 0.86f);
                    Postmark(p, m, card.Right - (w * 0.135f), paper.Bottom + (w * 0.090f), w * 0.145f, m.Day.Substring(m.Day.Length - 4));
                    break;
                }
            }

            _ = alpha;
        }

        /// <summary>A round postmark: two rings, the event's sticker inside and its day across the foot.</summary>
        private static void Postmark(IPainter p, Memory m, float cx, float cy, float size, string text)
        {
            p.PushRotate(-10f, cx, cy);
            p.FillCircle(cx, cy, size * 0.52f, Rgba.FromHex("#FFF6DD"));
            p.StrokeCircle(cx, cy, size * 0.49f, size * 0.03f, m.Deep.WithAlpha(0.85f));
            p.StrokeCircle(cx, cy, size * 0.43f, size * 0.012f, m.Deep.WithAlpha(0.85f));
            string name = PainterBase.DecorPrefix + m.Sticker;
            if (p.SpriteSize(name) is (int iw, int ih) && iw > 0)
            {
                float art = size * (ReferenceEquals(m, Rooftop) ? 0.66f : 0.50f);
                p.Sprite(name, PainterBase.Fit(Box.FromCenter(cx, cy - (size * 0.12f), art, art), iw, ih));
            }

            Label(p, Box.FromCenter(cx, cy + (size * 0.26f), size * 0.62f, size * 0.22f), text, Plain(m.Deep), share: 0.9f);
            p.PopTransform();
        }

        // ---- The guide ----

        /// <summary>How a step of the guide stands: what is lit, what the ring and the glove mark in it, how dark the rest is.</summary>
        internal sealed record Step(Box Lit, Box Ring, float Radius, string Message, float Dark = 0.82f, bool Below = false, float? HandX = null, float? HandY = null);

        /// <summary>
        /// A forced step of the guide (the game's spotlight, spec 005 FR-035): everything dimmed but the lit place, the glow ring
        /// breathing round what is to be tapped, the message on its parchment and the owner's glove tapping it.
        /// </summary>
        internal static void Guide(IPainter p, Step step, float since, float alpha = 1f)
        {
            Box hole = step.Lit;
            SpotlightLayout layout = Spotlight.Layout(p.Width, p.Height, p.Insets, step.Ring, 1, icon: false, caption: false, hand: true);
            Box b = layout.Bubble;
            bool down = layout.TailDown && !step.Below;
            if (step.Below)
            {
                // Under the lit card and the glove, or the bubble would cover what the player came for.
                b = b.Offset(0f, hole.Bottom + p.U(178f) - b.Top);
            }
            else
            {
                b = b.Offset(0f, down ? -p.U(6f) : p.U(26f));
            }

            p.PushAlpha(alpha * Visuals.Clamp01(since / GuidePainter.FadeSeconds));
            p.Mark("ui.spotlight");
            const float k = Spotlight.RasterShare;
            var holes = new List<Box> { hole };
            p.PushTransform(0f, 0f, 1f / k, 0f, 0f);
            float w = p.Width, h = p.Height;
            p.PushAlpha(step.Dark);
            p.Picture(Spotlight.ScrimKey(holes, w, h), new Box(0f, 0f, w * k, h * k), (pw, ph) => Spotlight.Scrim(holes, w, h, pw, ph, step.Radius));
            p.PopAlpha();
            p.PopTransform();
            float pulse = Spotlight.Pulse(since), grow = p.U(3f + (6f * pulse)), radius = Math.Min(p.U(step.Radius), Math.Min(step.Ring.Width, step.Ring.Height) / 2f);
            p.StrokeRound(step.Ring.Inset(-grow), radius + grow, p.U(6f), C.GardenGlow.WithAlpha(0.95f - (0.45f * pulse)));

            float tail = p.U(Spotlight.TailUnits) * 1.3f, edge = down ? b.Bottom : b.Top;
            p.PushRotate(45f, layout.TailX, edge);
            Box diamond = Box.FromCenter(layout.TailX, edge, tail, tail);
            p.FillRound(diamond, p.U(6f), down ? C.ParchmentBottom : C.ParchmentTop);
            p.StrokeRound(diamond, p.U(6f), p.U(DesignTokens.Garden.OutlineWidth) * 0.8f, C.ParchmentLine);
            p.PopTransform();
            Kit.CardFrame(p, b);
            Label(p, Box.FromCenter(b.CenterX, b.CenterY, b.Width * 0.88f, b.Height * 0.72f), step.Message, ShopBodyDesign.Maroon, share: 0.92f);

            // The owner's glove, its fingertip on what is to be tapped; the whole glove stays on the screen.
            float x = step.HandX ?? step.Ring.CenterX, y = step.HandY ?? step.Ring.Bottom - (step.Ring.Height * 0.26f), lowest = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets).Bottom - p.U(236f);
            Glove(p, x, Math.Min(y, lowest), 0.5f + (0.5f * (float)Math.Sin(since * 6.0)));
            p.PopAlpha();
        }

        /// <summary>Step 1: Home's avatar.</summary>
        internal static Step AvatarStep(IPainter p, Box avatar)
        {
            Box lit = Spotlight.HoleAround(avatar, p.Scale);
            return new Step(lit, lit, 40f, "Your picture is saved here!");
        }

        /// <summary>Step 2: the memories' plaque, the fingertip on the new photo's white foot.</summary>
        internal static Step PlaqueStep(IPainter p)
        {
            Box plaque = Plaques(p).Memories, lit = plaque.Inset(-p.U(8f));
            float w = W(p);
            return new Step(lit, lit, 62f, "Tap to open your memories!", HandX: plaque.Left + (w * 0.205f), HandY: plaque.Bottom - (w * 0.090f));
        }

        /// <summary>Step 3: the first memory's card lit whole, the ring and the glove on its View.</summary>
        internal static Step ViewStep(IPainter p)
        {
            (Box card, Box view) = MemoryCard(p, 0);
            return new Step(card.Inset(-p.U(8f)), view.Inset(-p.U(10f)), 62f, "Tap to see your picture!", Dark: 0.62f, Below: true);
        }

        /// <summary>The player's own fingertip in the film (a plain spot of light; the glove belongs to the guide alone).</summary>
        internal static void Finger(IPainter p, float x, float y, float press, float alpha)
        {
            if (alpha <= 0f)
            {
                return;
            }

            float r = p.U(44f) * (1f - (0.16f * press));
            p.PushAlpha(alpha);
            p.FillCircle(x, y, r, Rgba.White.WithAlpha(0.42f + (0.2f * press)));
            p.StrokeCircle(x, y, r, p.U(5f), Rgba.White.WithAlpha(0.92f));
            p.PopAlpha();
        }

        /// <summary>The owner's glove with its fingertip at (x, y), lifted a little by <paramref name="up"/> (0 pressing, 1 up).</summary>
        internal static void Glove(IPainter p, float x, float y, float up, float alpha = 1f)
        {
            string glove = PainterBase.DecorPrefix + "rooftop-hand";
            if (alpha <= 0f || p.SpriteSize(glove) is not (int gw, int gh) || gw <= 0)
            {
                return;
            }

            float size = p.U(190f) * (1f + (0.05f * up)), lift = p.U(16f) * up;
            float left = x - (size * GloveTipX) + (lift * 0.5f), top = y - (size * GloveTipY) + lift;
            p.PushAlpha(alpha);
            p.Sprite(glove, new Box(left, top, left + size, top + (size * gh / gw)));
            p.PopAlpha();
        }

        /// <summary>A tap's ring spreading from (x, y).</summary>
        internal static void Tapped(IPainter p, float x, float y, float since)
        {
            float k = since / 0.35f;
            if (k > 0f && k < 1f)
            {
                p.StrokeCircle(x, y, p.U(26f + (90f * Kit.Ease(k))), p.U(10f * (1f - k)) + 1f, Rgba.White.WithAlpha(0.9f * (1f - k)));
            }
        }
    }
}
