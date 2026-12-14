using System;
using System.Globalization;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The playtest's bubble constructor (not the product; the owner's ask of 2026-12-13: "give me a constructor, else how
    /// do we play with the sizes"): opened from the Settings card's dev row, it lays a panel over Home's lower half with a
    /// − and + for each of <see cref="HomeBubbles.Tuning"/>'s values, so the bubbles change live over the real Home. The
    /// values live while the app runs; the owner sends a screenshot of the panel and the chosen ones become the constants.
    /// </summary>
    public static class BubbleTuner
    {
        private static readonly (string Key, float Step, float Min, float Max, Func<HomeBubbles.Tuning, float> Get, Action<HomeBubbles.Tuning, float> Set)[] Rows =
        {
            ("dev.bubbles.style", 1f, 0f, 3f, t => t.Style, (t, v) => t.Style = v),
            ("dev.bubbles.hue", 1f, 0f, 6f, t => t.Hue, (t, v) => t.Hue = v),
            ("dev.bubbles.size", 0.05f, 0.4f, 2.5f, t => t.Size, (t, v) => t.Size = v),
            ("dev.bubbles.picture", 0.01f, 0.08f, 0.6f, t => t.Picture, (t, v) => t.Picture = v),
            ("dev.bubbles.wide", 0.05f, 0.5f, 2.5f, t => t.Wide, (t, v) => t.Wide = v),
            ("dev.bubbles.overlap", 0.02f, -0.4f, 0.6f, t => t.Overlap, (t, v) => t.Overlap = v),
            ("dev.bubbles.plank", 0.01f, 0.12f, 0.5f, t => t.Plank, (t, v) => t.Plank = v),
            ("dev.bubbles.plank_high", 0.005f, 0.04f, 0.2f, t => t.PlankHigh, (t, v) => t.PlankHigh = v),
            ("dev.bubbles.pitch", 0.01f, 0.1f, 0.7f, t => t.Pitch, (t, v) => t.Pitch = v),
            ("dev.bubbles.column", 0.005f, 0.08f, 0.4f, t => t.Column, (t, v) => t.Column = v),
            ("dev.bubbles.top", 0.005f, -0.1f, 0.3f, t => t.Top, (t, v) => t.Top = v),
            ("dev.bubbles.floor", 0.02f, 0.2f, 0.95f, t => t.Floor, (t, v) => t.Floor = v),
        };

        /// <summary>Whether the panel is folded to its small pill, so the whole Home shows.</summary>
        public static bool Folded;

        public static void Draw(IPainter p, ReferenceHomeRegions r, DesignApp app)
        {
            float row = p.U(44f), gap = p.U(4f), pad = p.U(10f);
            if (Folded)
            {
                Box chip = new Box(r.Safe.Left + pad, r.Safe.Bottom - row - pad, r.Safe.Left + pad + p.U(170f), r.Safe.Bottom - pad);
                Pill(p, chip, PlaytestText.T("dev.bubbles"), () => Folded = false);
                return;
            }

            int lines = Rows.Length + 1;
            Box panel = new Box(r.Safe.Left + pad, r.Safe.Bottom - pad - (lines * (row + gap)) - (pad * 2f), r.Safe.Right - pad, r.Safe.Bottom - pad);
            p.BlockInput(panel);
            p.FillRound(panel, p.U(18f), C.CreamFace.WithAlpha(0.93f));
            p.StrokeRound(panel, p.U(18f), p.U(2f), C.InkBrown.WithAlpha(0.5f));
            Box inner = panel.Inset(pad);

            // The header: the title, Reset, Fold, Done.
            Box head = new Box(inner.Left, inner.Top, inner.Right, inner.Top + row);
            float title = head.Width * 0.34f;
            p.TextLeft(PlaytestText.T("dev.bubbles"), head.Left, head.CenterY, T.ButtonSecondary, C.InkBrown, title, 0.8f, TextLook.Plain(C.InkBrown));
            Box[] buttons = ScreenLayout.Row(new Box(head.Left + title, head.Top, head.Right, head.Bottom), 3, gap * 2f, float.MaxValue, square: false);
            Pill(p, buttons[0], PlaytestText.T("dev.bubbles.reset"), () => HomeBubbles.Tune = new HomeBubbles.Tuning());
            Pill(p, buttons[1], PlaytestText.T("dev.bubbles.fold"), () => Folded = true);
            Pill(p, buttons[2], PlaytestText.T("dev.bubbles.done"), () => app.BubbleTuner = false);

            HomeBubbles.Tuning tune = HomeBubbles.Tune;
            for (int i = 0; i < Rows.Length; i++)
            {
                var item = Rows[i];
                float top = head.Bottom + gap + (i * (row + gap));
                Box line = new Box(inner.Left, top, inner.Right, top + row);
                float label = line.Width * 0.44f, value = line.Width * 0.2f;
                p.TextLeft(PlaytestText.T(item.Key), line.Left, line.CenterY, T.Caption, C.InkBrown, label - gap, 1f, TextLook.Plain(C.InkBrown));
                float now = item.Get(tune);
                bool changed = Math.Abs(now - item.Get(Defaults)) > 0.0001f;
                Rgba ink = changed ? C.InkBrown : C.InkBrown.WithAlpha(0.55f);
                p.Text(now.ToString("0.000", CultureInfo.InvariantCulture), line.Left + label + (value / 2f), line.CenterY, T.Caption, ink, value, 1f, TextLook.Plain(ink));
                Box[] steps = ScreenLayout.Row(new Box(line.Left + label + value, line.Top, line.Right, line.Bottom), 2, gap * 2f, float.MaxValue, square: false);
                Pill(p, steps[0], "−", () => item.Set(tune, Math.Max(item.Min, (float)Math.Round(item.Get(tune) - item.Step, 3))));
                Pill(p, steps[1], "+", () => item.Set(tune, Math.Min(item.Max, (float)Math.Round(item.Get(tune) + item.Step, 3))));
            }
        }

        private static readonly HomeBubbles.Tuning Defaults = new HomeBubbles.Tuning();

        private static void Pill(IPainter p, Box cell, string label, Action action)
        {
            Box pill = Box.FromCenter(cell.CenterX, cell.CenterY, cell.Width, cell.Height * 0.9f);
            Kit.RaisedRow(p, pill, pill.Height / 2f);
            p.Text(label, pill.CenterX, pill.CenterY - (pill.Height * 0.03f), T.ButtonSecondary, C.InkBrown, pill.Width * 0.86f, 0.7f, TextLook.Plain(C.InkBrown));
            p.Hit(cell, action);
        }
    }
}
