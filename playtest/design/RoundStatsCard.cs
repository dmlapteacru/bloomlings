using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.Stats;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The round statistics' card (the owner's word of 2026-12-18; Settings' "Stats" beside Privacy policy, the playtest's, not the product):
    /// the totals, then every attempt newest first, a raised row each (the level, its class and how it ended, its time from
    /// start to end; the try, the playing time, the taps and jams; the boosters by kind and x2), a page at a time with ‹ ›,
    /// and under them Share (the whole CSV file through the phone's share sheet) and Clear (a second tap within 3 s).
    /// </summary>
    public static class RoundStatsCard
    {
        /// <summary>How long Clear waits for its second tap.</summary>
        public const float ClearSeconds = 3f;

        /// <summary>A row's height in reference units.</summary>
        private const float RowUnits = 150f;

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            p.Mark("ui.stats");
            CardRegions r = Kit.Card(p, 1600f, PlaytestText.T("stats.title"), app.CardClose, Kit.Pop(since));
            Box body = r.Body;
            float u = p.U(1f);
            RoundStatsLog log = app.Stats.Log;
            RoundStatsSummary sum = log.Summary();

            // The totals.
            float y = body.Top + (34f * u);
            p.Text(PlaytestText.F("stats.summary", sum.Attempts, sum.LevelsWon, RoundAttempt.Clock(sum.Seconds)), body.CenterX, y, T.Body, C.InkBrown, body.Width);
            y += 52f * u;
            p.Text(PlaytestText.F("stats.summary_more", sum.FirstTryWins, sum.Wins, sum.Boosters, sum.X2Attempts), body.CenterX, y, T.Caption, C.InkBrownSoft, body.Width);
            y += 44f * u;

            // The buttons at the bottom: the pager over Share and Clear.
            float button = p.U(DesignTokens.Size.CardSecondaryHeight);
            Box actions = new Box(body.Left, body.Bottom - button, body.Right, body.Bottom);
            Box pager = new Box(body.Left, actions.Top - (20f * u) - button, body.Right, actions.Top - (20f * u));
            Box list = new Box(body.Left, y, body.Right, pager.Top - (16f * u));

            IReadOnlyList<RoundAttempt> attempts = log.Attempts;
            float rowH = RowUnits * u, gap = 12f * u;
            int perPage = Math.Max(1, (int)((list.Height + gap) / (rowH + gap)));
            int pages = Math.Max(1, (attempts.Count + perPage - 1) / perPage);
            app.StatsPage = Math.Max(0, Math.Min(app.StatsPage, pages - 1));
            if (attempts.Count == 0)
            {
                p.Text(PlaytestText.T("stats.empty"), list.CenterX, list.Top + (list.Height * 0.3f), T.Body, C.InkBrownSoft, list.Width);
            }

            for (int k = 0; k < perPage; k++)
            {
                int index = attempts.Count - 1 - (app.StatsPage * perPage) - k;
                if (index < 0)
                {
                    break;
                }

                float top = list.Top + (k * (rowH + gap));
                Row(p, new Box(list.Left, top, list.Right, top + rowH), attempts[index], u);
            }

            // ‹ page / pages ›
            float side = pager.Height;
            Box prev = new Box(pager.Left, pager.Top, pager.Left + (side * 1.6f), pager.Bottom);
            Box next = new Box(pager.Right - (side * 1.6f), pager.Top, pager.Right, pager.Bottom);
            Kit.SecondaryButton(p, prev, "‹", app.StatsPage > 0 ? () => app.StatsPage-- : (Action?)null, style: PopupDesign.Label);
            Kit.SecondaryButton(p, next, "›", app.StatsPage < pages - 1 ? () => app.StatsPage++ : (Action?)null, style: PopupDesign.Label);
            p.Text(PlaytestText.F("stats.page", app.StatsPage + 1, pages), pager.CenterX, pager.CenterY, T.Body, C.InkBrown, pager.Width - (side * 3.4f));

            // Share and Clear.
            Box share = new Box(actions.Left, actions.Top, actions.CenterX - (10f * u), actions.Bottom);
            Box clear = new Box(actions.CenterX + (10f * u), actions.Top, actions.Right, actions.Bottom);
            Kit.SecondaryButton(p, share, PlaytestText.T("stats.share"), app.ShareText != null && attempts.Count > 0 ? () => app.ShareText!.Share(PlaytestText.T("stats.share_title"), app.Stats.Csv()) : (Action?)null, style: PopupDesign.Label);
            bool armed = app.Now - app.StatsClearAt < ClearSeconds;
            Kit.SecondaryButton(p, clear, PlaytestText.T(armed ? "stats.clear_confirm" : "stats.clear"), attempts.Count == 0 ? (Action?)null : () =>
            {
                if (app.Now - app.StatsClearAt < ClearSeconds)
                {
                    app.Stats.Clear();
                    app.StatsClearAt = float.NegativeInfinity;
                    app.StatsPage = 0;
                }
                else
                {
                    app.StatsClearAt = app.Now;
                }
            }, style: PopupDesign.Label);
            Kit.EndCard(p);
        }

        /// <summary>The level's name in a row: "L31", "Heart Week 3", "Event 3".</summary>
        public static string LevelName(RoundAttempt a) =>
            a.Set == "main" ? PlaytestText.F("stats.level_main", a.Level)
            : TrailEvents.StatsKey(a.Set) is string key ? PlaytestText.F(key, a.Level)
            : PlaytestText.F("stats.level_event", a.Level);

        /// <summary>The class's name: Normal, Hard, Super Hard.</summary>
        public static string ClassName(RoundAttempt a) => PlaytestText.T(a.Class switch
        {
            "hard" => "difficulty.hard",
            "super_hard" => "difficulty.super_hard",
            _ => "stats.class_normal",
        });

        /// <summary>How the attempt ended: Won, Restarted, Left, App closed.</summary>
        public static string OutcomeName(RoundAttempt a) => PlaytestText.T(a.Outcome switch
        {
            RoundOutcome.Won => "stats.outcome_won",
            RoundOutcome.Restart => "stats.outcome_restart",
            RoundOutcome.Left => "stats.outcome_left",
            _ => "stats.outcome_closed",
        });

        /// <summary>The boosters used by kind ("Extra Slot ×1, Shuffle ×2"), or "No boosters".</summary>
        public static string BoosterText(RoundAttempt a)
        {
            var parts = new List<string>();
            void Add(int n, string key)
            {
                if (n > 0)
                {
                    parts.Add(PlaytestText.F("stats.booster", PlaytestText.T(key), n));
                }
            }

            Add(a.ExtraSlot, "booster.extra_slot");
            Add(a.Return, "booster.return");
            Add(a.Shuffle, "booster.shuffle");
            Add(a.BloomBurst, "booster.bloom_burst");
            return parts.Count == 0 ? PlaytestText.T("stats.no_boosters") : string.Join(", ", parts);
        }

        private static void Row(IPainter p, Box row, RoundAttempt a, float u)
        {
            Kit.RaisedRow(p, row, 26f * u);
            float pad = 26f * u, line = row.Height / 3.2f;
            float left = row.Left + pad, width = row.Width - (2f * pad);
            string time = RoundAttempt.Clock(a.Seconds);
            float timeW = p.MeasureText(time, T.Title) * 0.8f;
            Rgba classColor = a.Class == "hard" ? C.ProgressRedDeep : a.Class == "super_hard" ? C.BubblePurple : C.InkBrown;
            Rgba outcomeColor = a.Outcome == RoundOutcome.Won ? C.BadgeGreen : C.InkBrownSoft;

            // L31 · Hard · Won                     1:42
            float y1 = row.Top + (line * 0.75f);
            string level = LevelName(a) + " · ";
            float x = left;
            p.TextLeft(level, x, y1, T.ButtonSecondary, C.InkBrown, width - timeW, 0.8f);
            x += p.MeasureText(level, T.ButtonSecondary) * 0.8f;
            string cls = ClassName(a) + " · ";
            p.TextLeft(cls, x, y1, T.ButtonSecondary, classColor, Math.Max(1f, row.Right - pad - timeW - x), 0.8f);
            x += p.MeasureText(cls, T.ButtonSecondary) * 0.8f;
            p.TextLeft(OutcomeName(a), x, y1, T.ButtonSecondary, outcomeColor, Math.Max(1f, row.Right - pad - timeW - x), 0.8f);
            p.TextLeft(time, row.Right - pad - timeW, y1, T.Title, a.Outcome == RoundOutcome.Won ? C.BadgeGreen : C.InkBrown, timeW, 0.8f);

            // 18.12 11:02 · try 2 · play 1:20 · taps 34 · jams 1 · wait 0:12
            string when = a.StartedLocal.ToString("dd.MM HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            p.TextLeft(PlaytestText.F("stats.row_play", when, a.Try, RoundAttempt.Clock(a.ActiveSeconds), a.Taps, a.Jams, RoundAttempt.Clock(a.WaitSeconds)), left, row.Top + (line * 1.75f), T.Caption, C.InkBrownSoft, width);

            // Extra Slot ×1, Shuffle ×1 · x2 0:40
            string x2 = a.X2Used ? PlaytestText.F("stats.x2_on", RoundAttempt.Clock(a.X2Seconds)) : PlaytestText.T("stats.x2_off");
            p.TextLeft(BoosterText(a) + " · " + x2, left, row.Top + (line * 2.65f), T.Caption, C.InkBrownSoft, width);
        }
    }
}
