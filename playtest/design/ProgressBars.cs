using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The game's progress bar drawn (the owner's word of 2026-12-15, after the reference game's "Cannon Fest": "the bar we have
    /// is good; make sure it can be of different colours, can show a progress plaque instead of the numbers on the bar, and can
    /// carry checkpoints; a checkpoint reached in the middle, if it is not the last, shifts left like a scroll after its
    /// animation; the last one always stays in its place"): the kit's <see cref="ProgressBarLook"/>,
    /// <see cref="CheckpointTrack"/> and <see cref="ProgressBarState"/> over Home's channel and fill.
    /// </summary>
    public static class ProgressBars
    {
        /// <summary>Draws checkpoint <paramref name="checkpoint"/>'s picture (a step's reward, or the final prize) in <paramref name="box"/>.</summary>
        public delegate void CheckpointArt(IPainter p, int checkpoint, Box box);

        /// <summary>
        /// The bar <paramref name="bar"/> (the checkpoints' row; a plaque rises <see cref="ProgressBarLook.PlaqueRise"/> of its
        /// height over it) as <paramref name="state"/> says: the plaque, the channel and the tinted fill, the count on the bar,
        /// the steps of the window (the next one breathing, the one just reached popping, the reached ones with the check, the
        /// ones scrolling out or in fading, a step's caption on its tag) and the final prize fixed at the right end.
        /// <paramref name="key"/> names its pictures in the cache; <paramref name="art"/> draws each checkpoint's picture and
        /// <paramref name="caption"/> gives a step's tag ("15 min"), none for no tag.
        /// </summary>
        public static ProgressBarParts Draw(IPainter p, Box bar, ProgressBarState state, string key, CheckpointArt? art = null, Func<int, string?>? caption = null)
        {
            CheckpointTrack? track = state.Track;
            ProgressBarParts parts = ProgressBarLook.Parts(bar, final: track != null);
            p.Mark("ui.progress.bar");
            if (state.Label == ProgressLabel.Plaque && !string.IsNullOrEmpty(state.Text))
            {
                Plaque(p, parts, state.Text!, state.TextScaleX, state.TextScaleY);
            }

            float end = track != null
                ? parts.X(track.Fill(state.Progress, state.Offset))
                : parts.Well.Left + (parts.Well.Width * Math.Max(0f, Math.Min(1f, state.Progress)));
            end += (parts.Well.Right - end) * Math.Max(0f, Math.Min(1f, state.Past));
            ChannelAndFill(p, parts.Channel, end, state.Tint, key);
            if (state.Label == ProgressLabel.OnBar && !string.IsNullOrEmpty(state.Text))
            {
                float right = track != null ? parts.Final.Left : parts.Channel.Right;
                OnBar(p, parts.Channel, (parts.Channel.Left + right) / 2f, right - parts.Channel.Left, state.Text!);
            }

            if (track == null || art == null)
            {
                return parts;
            }

            int reached = state.Reached;
            for (int k = 0; k < track.Steps; k++)
            {
                float alpha = track.Opacity(k, state.Offset);
                if (alpha <= 0.01f)
                {
                    continue;
                }

                float size = parts.Checkpoint * ProgressBarLook.Scale(k, reached, state.SinceReached, p.Now);
                Box icon = Box.FromCenter(parts.X(track.At(k, state.Offset)), bar.CenterY, size, size);
                p.PushAlpha(alpha);
                Checkpoint(p, art, k, icon, CheckpointTrack.IsReached(k, reached), final: false, k == reached - 1 ? state.CheckScale : 1f);
                string? tag = caption?.Invoke(k);
                if (!string.IsNullOrEmpty(tag) && !CheckpointTrack.IsReached(k, reached))
                {
                    Tag(p, ProgressBarLook.Tag(Box.FromCenter(icon.CenterX, icon.CenterY, parts.Checkpoint, parts.Checkpoint)), tag!);
                }

                p.PopAlpha();
            }

            int last = track.Final;
            float prize = parts.Final.Height * ProgressBarLook.Scale(last, reached, state.SinceReached, p.Now);
            Checkpoint(p, art, last, Box.FromCenter(parts.Final.CenterX, parts.Final.CenterY, prize, prize), CheckpointTrack.IsReached(last, reached), final: true);
            return parts;
        }

        /// <summary>
        /// The channel in its thick outline and the fill in <paramref name="tint"/> up to <paramref name="end"/>: a tube that
        /// keeps its round ends (at least as long as it is high, cut at its end while it is shorter). It is one picture, as long as the channel, at any
        /// length: its left part from the start, its right end moved to <paramref name="end"/> (between its ends it is the same all along). A picture for
        /// each length was made anew in every frame of a filling bar, and a slow phone held the page for them (2026-12-28).
        /// </summary>
        public static void ChannelAndFill(IPainter p, Box channel, float end, ProgressTint tint, string key)
        {
            p.Picture(key + ".channel", channel, (w, h) => UiRaster.ProgressChannel(w, h));
            Box well = UiRaster.ProgressWell(channel);
            end = Math.Min(end, well.Right);
            if (end <= well.Left + 1f)
            {
                return;
            }

            float tube = Math.Max(well.Height, end - well.Left);
            (string name, Func<int, int, byte[]> fill) = FillOf(key, tint);
            if (tube > well.Width - 0.5f)
            {
                p.Picture(name, well, fill);
                return;
            }

            // The two parts meet a ball's width before the end (in the middle of a short tube), a pixel over one another.
            float right = well.Left + tube, seam = (float)Math.Floor(right - Math.Min(well.Height, tube / 2f));
            p.PushClip(new Box(well.Left, well.Top - 1f, Math.Min(end, seam + 1f), well.Bottom + 1f));
            p.Picture(name, well, fill);
            p.PopClip();
            if (end > seam)
            {
                p.PushClip(new Box(seam, well.Top - 1f, end, well.Bottom + 1f));
                p.Picture(name, well.Offset(right - well.Right, 0f), fill);
                p.PopClip();
            }
        }

        private static readonly Dictionary<(string, string), (string Name, Func<int, int, byte[]> Make)> Fills = new Dictionary<(string, string), (string, Func<int, int, byte[]>)>();

        /// <summary>The fill's picture: its name and how it is made, put together once.</summary>
        private static (string Name, Func<int, int, byte[]> Make) FillOf(string key, ProgressTint tint)
        {
            if (!Fills.TryGetValue((key, tint.Name), out (string Name, Func<int, int, byte[]> Make) fill))
            {
                Fills[(key, tint.Name)] = fill = (key + ".fill." + tint.Name, (w, h) => UiRaster.ProgressFill(w, h, tint));
            }

            return fill;
        }

        /// <summary>The count over the bar ("3/10"): white letters outlined in ink, centred at <paramref name="cx"/>.</summary>
        public static void OnBar(IPainter p, Box channel, float cx, float maxWidth, string text)
        {
            p.Mark("font.shop");
            var look = new TextLook(C.TextOnColor, C.CreamFace, C.InkBrown, 0.07f, 0.03f, 0.15f);
            float scale = channel.Height * ProgressBarLook.OnBarText / p.U(NavigationSkin.Balance.Size);
            p.Text(text, cx, channel.CenterY, NavigationSkin.Balance, look.FillTop, maxWidth, scale, look);
        }

        /// <summary>
        /// The count's plaque over the bar's top ("Stage 4/20"; <see cref="UiRaster.ProgressPlaque"/>), sized to its text, its
        /// bottom tucked under the channel: drawn before the channel, which covers it.
        /// </summary>
        public static Box Plaque(IPainter p, ProgressBarParts parts, string text, float wide = 1f, float tall = 1f)
        {
            p.Mark("ui.progress.plaque");
            float h = parts.Bar.Height * ProgressBarLook.PlaqueShare;
            float scale = h * ProgressBarLook.PlaqueText / p.U(NavigationSkin.Balance.Size);
            Box box = ProgressBarLook.Plaque(parts, p.MeasureText(text, NavigationSkin.Balance, scale));
            p.Picture("ui.progress.plaque", box, (w, hh) => UiRaster.ProgressPlaque(w, hh));
            p.Mark("font.shop");
            float line = box.Top + (box.Height * ProgressBarLook.PlaqueTextAt);
            p.PushSquash(wide, tall, box.CenterX, line);
            p.Text(text, box.CenterX, line, NavigationSkin.Balance, C.InkBrown, box.Width - h, scale, TextLook.Plain(C.InkBrown));
            p.PopTransform();
            return box;
        }

        /// <summary>A checkpoint's picture; once reached, the check over its lower right.</summary>
        private static void Checkpoint(IPainter p, CheckpointArt art, int k, Box box, bool reached, bool final, float checkScale = 1f)
        {
            p.Mark(final ? "ui.progress.final" : "ui.progress.checkpoint");
            if (reached && ProgressBarLook.ReachedAlpha < 1f)
            {
                p.PushAlpha(ProgressBarLook.ReachedAlpha);
            }

            art(p, k, box);
            if (reached && ProgressBarLook.ReachedAlpha < 1f)
            {
                p.PopAlpha();
            }

            if (reached)
            {
                float check = box.Height * ProgressBarLook.CheckShare, cx = box.Right - (check * 0.45f), cy = box.Bottom - (check * 0.45f);
                if (checkScale <= 0f)
                {
                    return;
                }

                p.PushTransform(0f, 0f, checkScale, cx, cy);
                Kit.CheckBadge(p, cx, cy, check);
                p.PopTransform();
            }
        }

        /// <summary>A step's caption on a small red tag under it ("15 min"), white letters outlined in its deep red.</summary>
        private static void Tag(IPainter p, Box box, string text)
        {
            p.Mark("ui.progress.tag");
            float r = box.Height * 0.32f;
            p.FillRound(box, r, C.WoodLine);
            Box face = box.Inset(Math.Max(1f, box.Height * 0.08f));
            p.FillRound(face, r * 0.8f, C.ProgressRed);
            p.FillRound(new Box(face.Left, face.Top, face.Right, face.Top + (face.Height * 0.45f)), r * 0.8f, C.ProgressRedTop.WithAlpha(0.35f));
            p.Mark("font.shop");
            var look = new TextLook(C.TextOnColor, C.CreamFace, C.ProgressRedDeep, 0.08f, 0.02f, 0.1f);
            float scale = face.Height * 0.78f / p.U(NavigationSkin.Balance.Size);
            p.Text(text, face.CenterX, face.CenterY, NavigationSkin.Balance, look.FillTop, face.Width * 0.92f, scale, look);
        }
    }
}
