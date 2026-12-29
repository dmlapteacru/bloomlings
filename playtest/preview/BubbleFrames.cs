using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using SkiaSharp;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The idle acts of Home's bubbles (the owner's word of 2026-12-23, <see cref="BubbleIdle"/>): 840 every bubble's picture at rest,
    /// put together from its parts, 841–844 each in its act at four moments, 845 Home while one of them plays; <c>--bubbles-motion</c>
    /// writes the video frames of the board (one loop of three seconds) and of Home.
    /// </summary>
    public static partial class Fixtures
    {
        /// <summary>The board's pictures in Home's order, then the ones Home shows only at times.</summary>
        private static readonly string[] BubbleBoard =
        {
            "bubble-heartweek", "bubble-slingshot", "bubble-garden", "bubble-nectar", "bubble-droplet", "bubble-ladybug",
            "bubble-butterfly", "bubble-flowerpop", "promo-challenge-board", "bubble-noads", "bubble-daily", "bubble-lucky",
            "bubble-rooftop", "bubble-treasure", "bubble-bloompass", "bubble-gardenrace", "bubble-balloonbattle", "bubble-offer-bloom-chest",
            "bubble-earthday", "bubble-easter", "bubble-summer-fest", "bubble-looks", "bubble-luckycatch", "bubble-movienight",
        };

        /// <summary>The board: every bubble on its disc, about twice its size on Home, <paramref name="t"/> seconds into its act.</summary>
        private static void DrawBubbleBoard(SkiaPainter p, Func<int, float> t)
        {
            p.FillRect(new Box(0f, 0f, p.Width, p.Height), C.LawnLight);
            const int Columns = 4, Rows = 6;
            float w = p.Width / Columns, h = p.Height / Rows;
            for (int i = 0; i < BubbleBoard.Length; i++)
            {
                float side = Math.Min(w * 0.86f, h * 0.72f);
                Box disc = Box.FromCenter((i % Columns + 0.5f) * w, ((i / Columns) + 0.55f) * h, side, side);
                p.Sprite(PainterBase.DecorPrefix + "bubble-disc", disc);
                float at = t(i);
                string name = BubbleBoard[i];
                if (name == OwnerPictures.EarthDayBubble)
                {
                    Box a = EarthDayLook.GlobeBox(disc);
                    (float lift, float sx, float sy, float spin) = EarthDayLook.Globe(at);
                    Box lifted = a.Offset(0f, -lift * a.Height);
                    p.PushSquash(sx, sy, a.CenterX, a.Bottom);
                    p.PushRotate(spin, lifted.CenterX, lifted.CenterY);
                    p.Sprite(PainterBase.DecorPrefix + name, lifted);
                    p.PopTransform();
                    p.PopTransform();
                    continue;
                }

                BubbleRig? rig = BubbleIdle.Rig(name);
                (int Width, int Height) size = p.SpriteSize(PainterBase.DecorPrefix + name) ?? (1, 1);
                float aspect = rig != null ? rig.Width / rig.Height : size.Width / (float)size.Height;
                // As HomeBubbles.MockPicture: about the disc's size, standing a little over its bottom.
                float ph = Math.Min(disc.Width * 1.02f, disc.Width * 1.02f / aspect), pw = ph * aspect;
                float bottom = disc.Bottom - (disc.Height * 0.12f);
                Expect(BubbleIdles.Draw(p, name, new Box(disc.CenterX - (pw / 2f), bottom - ph, disc.CenterX + (pw / 2f), bottom), at), name + " is drawn");
            }
        }

        /// <summary>Whether the bubble's own picture was drawn: whole, or put together from its parts (<see cref="BubbleIdles"/>).</summary>
        private static bool ShowsBubble(SkiaPainter p, string picture)
        {
            BubbleRig? rig = BubbleIdle.Rig(picture);
            return rig != null
                ? p.DrawnCells.Contains((BubbleIdles.Sheet, rig.Cell)) && rig.Parts.All(part => part.Layer == BubbleLayer.Glint || p.DrawnCells.Contains((BubbleIdles.Sheet, part.Cell)))
                : p.DrawnSprites.Contains(PainterBase.DecorPrefix + picture);
        }

        private static void PaintBoard(SkiaPainter p, Action draw)
        {
            p.Now += Frame;
            p.BeginFrame();
            draw();
        }

        public static IEnumerable<Fixture> Bubbles(ContentSet content)
        {
            void Board(SkiaPainter p, float share)
            {
                PaintBoard(p, () => DrawBubbleBoard(p, i => share * (BubbleBoard[i] == OwnerPictures.EarthDayBubble ? EarthDayLook.GlobeSeconds : BubbleIdle.Of(BubbleBoard[i]).Seconds)));
            }

            yield return new Fixture(840, "bubbles-rest", "Every bubble's picture at rest", (p, data) => Board(p, 0f));
            yield return new Fixture(841, "bubbles-act-1", "The bubbles' acts, a fifth in", (p, data) => Board(p, 0.2f));
            yield return new Fixture(842, "bubbles-act-2", "The bubbles' acts, two fifths in", (p, data) => Board(p, 0.4f));
            yield return new Fixture(843, "bubbles-act-3", "The bubbles' acts, over a half in", (p, data) => Board(p, 0.56f));
            yield return new Fixture(844, "bubbles-act-4", "The bubbles' acts, three quarters in", (p, data) => Board(p, 0.75f));
            yield return new Fixture(845, "bubbles-home", "Home while a bubble plays its act", (p, data) =>
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                Run(app, p, BubbleIdle.FirstAfter + 0.4f);
                Expect(p.Slots.Contains("ui.home.bubble.idle"), "a bubble plays its act");
                foreach (HomeScreen.Bubble b in HomeScreen.Bubbles(app, HomeScreen.Look(app)))
                {
                    Expect(b.Picture == null || ShowsBubble(p, b.Picture) || (b.Alternate != null && ShowsBubble(p, b.Alternate)), b.Key + "'s picture");
                }
            });
        }

        /// <summary>
        /// The bubbles in motion (<c>--bubbles-motion</c>) at 30 frames a second: into <paramref name="folder"/>/board every act side
        /// by side, a loop of three seconds, into <paramref name="folder"/>/home Home for a whole round of turns; <paramref name="which"/> "board" or "home" writes only that one.
        /// </summary>
        public static void BubblesMotionVideo(ContentSet content, string folder, string which)
        {
            string board = Path.Combine(folder, "board"), home = Path.Combine(folder, "home");
            foreach (string one in new[] { board, home }.Where(d => which == "all" || Path.GetFileName(d) == which))
            {
                Directory.CreateDirectory(one);
                foreach (string old in Directory.GetFiles(one, "*.png"))
                {
                    File.Delete(old);
                }
            }

            void Save(SkiaPainter p, string at, int n)
            {
                // Two thirds of the phone's pixels: quick to write, and the small moves still show.
                using SKImage image = p.Snapshot();
                using SKBitmap full = SKBitmap.FromImage(image);
                using SKBitmap part = full.Resize(new SKImageInfo(720, (int)(p.Height * 720 / p.Width)), new SKSamplingOptions(SKCubicResampler.Mitchell));
                using SKData png = part.Encode(SKEncodedImageFormat.Png, 60);
                File.WriteAllBytes(Path.Combine(at, n.ToString("0000") + ".png"), png.ToArray());
            }

            if (which != "home")
            {
                using (var p = new SkiaPainter(1080, 1500, new Insets(0, 0)))
                {
                    for (int n = 0; n < 90; n++)
                    {
                        // Each a little after the one before, every three seconds.
                        float now = n * Frame;
                        PaintBoard(p, () => DrawBubbleBoard(p, i => ((now - 0.2f - (i % 4 * 0.12f) + 3f) % 3f)));
                        Save(p, board, n);
                    }
                }
            }

            if (which == "board")
            {
                return;
            }

            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "bubbles-motion-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(data);
            try
            {
                using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
                CloseAll(app);
                for (int n = 0; n < 21 * 30; n++)
                {
                    Run(app, p, Frame);
                    Save(p, home, n);
                }
            }
            finally
            {
                Directory.Delete(data, recursive: true);
            }
        }
    }
}
