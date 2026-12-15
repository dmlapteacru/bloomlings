using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Preview
{
    public static partial class Fixtures
    {
        /// <summary>
        /// The game's progress bar (the owner's word of 2026-12-15, after the reference game's "Cannon Fest"): 440 its tints,
        /// 441 where its count shows (on the bar, on the plaque, none) and the caption tags, 442 the checkpoints' scroll step by
        /// step. <c>--progress-motion</c> writes the scroll's frames for a video.
        /// </summary>
        public static IEnumerable<Fixture> ProgressBarDemos(ContentSet content)
        {
            yield return new Fixture(440, "progress-tints", "The progress bar in its seven tints, the plaque over it and the checkpoints on it", (p, data) => ProgressDemo.Tints(p));
            yield return new Fixture(441, "progress-labels", "The progress bar's count on the bar, on the plaque or none; a step's caption tag", (p, data) => ProgressDemo.Labels(p));
            yield return new Fixture(442, "progress-scroll", "The progress bar's checkpoints step by step: reached in place, reached in the middle then scrolled left, held near the end, the final prize", (p, data) => ProgressDemo.Scroll(p));
        }
    }

    /// <summary>The progress bar's demo frames and video (preview only).</summary>
    internal static class ProgressDemo
    {
        /// <summary>The demo's checkpoints: seven steps and the chest.</summary>
        public const int Count = 8;

        private static readonly string?[] Rewards = { "shuffle", null, "extra_slot", "return", null, "bloom_burst", "shuffle" };

        private static readonly string?[] Captions = { null, "100", "15 min", null, "250", null, "x2" };

        /// <summary>A demo checkpoint's picture: a booster's icon, the coin, or the chest at the end.</summary>
        public static void Art(IPainter p, int k, Box box)
        {
            if (k >= Count - 1)
            {
                if (!Kit.OwnerPicture(p, PainterBase.AlbumPrefix + Bloomlings.Client.Meta.Album.AlbumCatalog.ChestPicture, box))
                {
                    Kit.Petal(p, box.Inset(box.Width * 0.12f));
                }

                return;
            }

            string? booster = Rewards[k % Rewards.Length];
            if (booster != null)
            {
                Kit.BoosterIcon(p, booster, box);
            }
            else
            {
                Kit.Petal(p, box.Inset(box.Width * 0.1f));
            }
        }

        public static string? Caption(int k) => k < Count - 1 ? Captions[k % Captions.Length] : null;

        public static void Tints(SkiaPainter p)
        {
            Box safe = Backdrop(p);
            Heading(p, safe, "Progress bar: tints");
            var track = new CheckpointTrack(Count);
            float top = safe.Top + p.U(230f), step = (safe.Bottom - p.U(40f) - top) / ProgressTints.All.Count;
            float width = safe.Width * 0.86f, height = p.U(84f);
            for (int i = 0; i < ProgressTints.All.Count; i++)
            {
                ProgressTint tint = ProgressTints.All[i];
                float y = top + (step * i);
                Label(p, new Box(safe.Left + p.U(24f), y, safe.Left + p.U(200f), y + p.U(40f)), tint.Name);
                var state = new ProgressBarState
                {
                    Tint = tint,
                    Label = ProgressLabel.Plaque,
                    Text = "Stage 3/" + Count,
                    Track = track,
                    Progress = 2.45f,
                    Offset = track.First(2),
                };
                Box bar = Box.FromCenter(safe.CenterX, y + (step * 0.52f), width, height);
                ProgressBars.Draw(p, bar, state, "demo.progress", Art, Caption);
            }
        }

        public static void Labels(SkiaPainter p)
        {
            Box safe = Backdrop(p);
            Heading(p, safe, "Progress bar: the count");
            var track = new CheckpointTrack(Count);
            (string Name, ProgressBarState State)[] rows =
            {
                ("On the bar, no checkpoints (Home)", new ProgressBarState { Label = ProgressLabel.OnBar, Text = "6/10", Progress = 0.6f }),
                ("On the bar, another tint", new ProgressBarState { Tint = ProgressTints.Blue, Label = ProgressLabel.OnBar, Text = "3/8", Progress = 3f / 8f }),
                ("On the plaque", new ProgressBarState { Tint = ProgressTints.Orange, Label = ProgressLabel.Plaque, Text = "Stage 4/20", Track = track, Progress = 3.5f, Offset = track.First(3) }),
                ("No count (Slingshot+)", new ProgressBarState { Label = ProgressLabel.None, Track = track, Progress = 1.6f, Offset = track.First(1) }),
                ("Plaque, no checkpoints", new ProgressBarState { Tint = ProgressTints.Purple, Label = ProgressLabel.Plaque, Text = "12 / 30", Progress = 0.4f }),
            };
            float top = safe.Top + p.U(250f), step = (safe.Bottom - p.U(60f) - top) / rows.Length;
            for (int i = 0; i < rows.Length; i++)
            {
                float y = top + (step * i);
                Label(p, new Box(safe.Left + p.U(24f), y, safe.Right - p.U(24f), y + p.U(44f)), (i + 1) + ". " + rows[i].Name);
                Box bar = Box.FromCenter(safe.CenterX, y + (step * 0.55f), safe.Width * 0.88f, p.U(96f));
                ProgressBars.Draw(p, bar, rows[i].State, "demo.progress", Art, Caption);
            }
        }

        /// <summary>The moments of the scroll: what each row shows, how far along, the window and the seconds since the last reach.</summary>
        private static (string Name, float Progress, float Offset, float Since)[] Moments(CheckpointTrack t) => new[]
        {
            ("1. Start: the next one breathes", 0.45f, t.Offset(0, 0f), -1f),
            ("2. 1st reached: it pops, no scroll", 1f, t.Offset(1, CheckpointTrack.PopSeconds / 2f), CheckpointTrack.PopSeconds / 2f),
            ("3. 2nd reached in the middle: it pops", 2f, t.Offset(2, CheckpointTrack.PopSeconds / 2f), CheckpointTrack.PopSeconds / 2f),
            ("4. ...then the bar scrolls left", 2f, t.Offset(2, CheckpointTrack.AfterPop + (CheckpointTrack.ScrollSeconds / 2f)), 2f),
            ("5. Scrolled: the reached one first", 2.4f, t.Offset(2, 5f), -1f),
            ("6. Near the end the window holds", 6.5f, t.Offset(6, 5f), -1f),
            ("7. The final prize reached", 8f, t.Offset(8, CheckpointTrack.PopSeconds / 2f), CheckpointTrack.PopSeconds / 2f),
        };

        public static void Scroll(SkiaPainter p)
        {
            Box safe = Backdrop(p);
            Heading(p, safe, "Progress bar: checkpoints");
            var track = new CheckpointTrack(Count);
            var moments = Moments(track);
            float top = safe.Top + p.U(220f), step = (safe.Bottom - p.U(40f) - top) / moments.Length;
            for (int i = 0; i < moments.Length; i++)
            {
                float y = top + (step * i);
                Label(p, new Box(safe.Left + p.U(24f), y, safe.Right - p.U(24f), y + p.U(40f)), moments[i].Name);
                var state = new ProgressBarState
                {
                    Label = ProgressLabel.Plaque,
                    Text = "Stage " + Math.Min(Count, (int)Math.Floor(moments[i].Progress + 1e-4f) + 1) + "/" + Count,
                    Track = track,
                    Progress = moments[i].Progress,
                    Offset = moments[i].Offset,
                    SinceReached = moments[i].Since,
                };
                Box bar = Box.FromCenter(safe.CenterX, y + (step * 0.56f), safe.Width * 0.88f, p.U(84f));
                ProgressBars.Draw(p, bar, state, "demo.progress", Art, Caption);
            }
        }

        /// <summary>
        /// The scroll's video frames (<c>--progress-motion</c>): the demo bar filling checkpoint by checkpoint at 30 frames a
        /// second, each reach popping, then the window scrolling left while more wait, held near the end, the chest at last.
        /// </summary>
        public static void Motion(string folder)
        {
            Directory.CreateDirectory(folder);
            const int Fps = 30, Width = 1080, Height = 560;
            const float Fill = 0.8f, Hold = CheckpointTrack.AfterPop + CheckpointTrack.ScrollSeconds + 0.35f;
            var track = new CheckpointTrack(Count);
            using var p = new SkiaPainter(Width, Height, new Insets(0, 0), true);
            float total = (Count * (Fill + Hold)) + 1.2f;
            for (int i = 0; i < (int)(total * Fps); i++)
            {
                float t = i / (float)Fps;
                int segment = (int)Math.Floor(t / (Fill + Hold));
                float into = t - (segment * (Fill + Hold));
                float progress, since;
                int reached;
                if (segment >= Count)
                {
                    progress = Count;
                    reached = Count;
                    since = t - (Count * (Fill + Hold)) + Hold;
                }
                else if (into < Fill)
                {
                    progress = segment + (into / Fill);
                    reached = segment;
                    since = segment > 0 ? into + Hold : -1f;
                }
                else
                {
                    progress = segment + 1;
                    reached = segment + 1;
                    since = into - Fill;
                }

                p.Now = t;
                p.BeginFrame();
                p.FillRoundGradient(new Box(0, 0, Width, Height), 0f, Rgba.FromHex("#BFE6FF"), Rgba.FromHex("#F3E7FF"));
                var state = new ProgressBarState
                {
                    Label = ProgressLabel.Plaque,
                    Text = "Stage " + Math.Min(Count, reached + 1) + "/" + Count,
                    Track = track,
                    Progress = progress,
                    Offset = track.Offset(reached, since),
                    SinceReached = since,
                };
                ProgressBars.Draw(p, Box.FromCenter(Width / 2f, Height * 0.38f, Width * 0.9f, Height * 0.2f), state, "demo.progress", Art, Caption);
                var plain = new ProgressBarState { Tint = ProgressTints.Blue, Label = ProgressLabel.OnBar, Text = Math.Min(Count, reached) + "/" + Count, Progress = progress / Count };
                ProgressBars.Draw(p, Box.FromCenter(Width / 2f, Height * 0.78f, Width * 0.8f, Height * 0.16f), plain, "demo.progress.plain");
                File.WriteAllBytes(Path.Combine(folder, $"{i:0000}.png"), p.Png());
            }
        }

        private static Box Backdrop(SkiaPainter p)
        {
            var screen = new Box(0f, 0f, p.Width, p.Height);
            string bg = PainterBase.BackgroundPrefix + OwnerPictures.HomeGarden;
            if (p.SpriteSize(bg) is (int Width, int Height) size)
            {
                float scale = Math.Max(screen.Width / size.Width, screen.Height / size.Height);
                p.Sprite(bg, Box.FromCenter(screen.CenterX, screen.CenterY, size.Width * scale, size.Height * scale));
            }
            else
            {
                p.FillRoundGradient(screen, 0f, C.CreamTop, C.CreamFace);
            }

            p.FillRound(screen, 0f, Rgba.FromHex("#1E140C").WithAlpha(0.18f));
            return ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
        }

        private static void Heading(IPainter p, Box safe, string text)
        {
            Box sign = Box.FromCenter(safe.CenterX, safe.Top + p.U(110f), safe.Width * 0.82f, p.U(110f));
            Kit.WoodSign(p, sign, text, PopupDesign.Title, SignDecor.Ivy);
        }

        private static void Label(IPainter p, Box box, string text)
        {
            float w = Math.Min(box.Width, p.MeasureText(text, NavigationSkin.Balance, box.Height * 0.62f / p.U(NavigationSkin.Balance.Size)) + (box.Height * 1.2f));
            Box pill = new Box(box.Left, box.Top, box.Left + w, box.Bottom);
            p.FillRound(pill, pill.Height / 2f, C.HeaderPill.WithAlpha(0.82f));
            p.Text(text, pill.CenterX, pill.CenterY, NavigationSkin.Balance, C.TextOnColor, pill.Width - (box.Height * 0.8f), box.Height * 0.62f / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.TextOnColor));
        }
    }
}
