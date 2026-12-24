using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The clearing styles waiting for the owner's choice (<see cref="ClearStyles.Drafts"/>; the owner's word of 2026-12-24: "come up
    /// with three more animations and show them"): frame 846 their live previews in the Shop's box, one under another, and
    /// <c>--clear-drafts &lt;dir&gt; [seconds]</c> the same page on film, PNG frames at 30 a second. On a level:
    /// <c>--clear-video &lt;level&gt; &lt;seconds&gt; &lt;dir&gt; clear.ufo|clear.ninja|clear.plane</c>.
    /// </summary>
    public static class ClearDraftsFilm
    {
        public static IEnumerable<Fixture> Frames()
        {
            yield return new Fixture(846, "clear-drafts", "Three clearing styles for the owner's choice: UFO, Ninja and Paper Plane in the Shop's box", (p, data) =>
            {
                // Every moment of the acts, so every shape of theirs is drawn.
                for (int i = 0; i < 40; i++)
                {
                    p.Now += 0.09f;
                    p.BeginFrame();
                    Page(p);
                }
            });
        }

        public static void Write(string folder, float seconds)
        {
            Directory.CreateDirectory(folder);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            for (int n = 0; n < seconds * 30f; n++)
            {
                p.Now += 1f / 30f;
                p.BeginFrame();
                Page(p);
                File.WriteAllBytes(Path.Combine(folder, n.ToString("0000") + ".png"), p.Png());
            }
        }

        /// <summary>One act of each draft step by step, a row of moments a style, big (<c>--clear-drafts-sheet &lt;png&gt;</c>), for a look at its drawing.</summary>
        public static void Sheet(string file, ClearStyle style, int material, float from, float to)
        {
            const int columns = 7, rows = 3;
            const float cell = 62f, w = 400f, h = 400f;
            using var p = new SkiaPainter((int)(columns * w), (int)(rows * h), default);
            p.BeginFrame();
            ClearStyles.Use(style);
            var points = new List<(float X, float Y)> { (0.5f, 5.5f), (1.5f, 5.5f), (1.5f, 4.5f), (2.5f, 4.5f), (3.5f, 4.5f) };
            ClearWalk walk = ClearWalk.Live(points, material, RoundLook.WalkerVariant(Bloomlings.Core.Rounds.RoundMaterial.All[material].Family), 0f, 0.44f, 0.54f, 0.98f, null, 21f);
            float act = 0.1f + ClearStyles.Linger;
            for (int i = 0; i < columns * rows; i++)
            {
                float k = from + ((to - from) * i / ((columns * rows) - 1f)), left = (i % columns) * w, top = (i / columns) * h;
                p.PushClip(new Box(left, top, left + w - 4f, top + h - 4f));
                p.FillRect(new Box(left, top, left + w, top + h), Rgba.FromHex("#E4DCC8"));
                for (int x = 0; x < 7; x++)
                {
                    for (int y = 0; y < 7; y++)
                    {
                        bool open = y >= 5 || (x == 1 && y == 4) || (x == 2 && y == 4) || (x == 3 && y == 4);
                        if (!open)
                        {
                            Kit.MaterialTile(p, new Box(left + (x * cell), top + (y * cell), left + ((x + 1) * cell), top + ((y + 1) * cell)), Bloomlings.Core.Rounds.RoundMaterial.All[(x + y) % 3 == 0 ? 7 : 2], RoundLook.CubeStyle);
                        }
                    }
                }

                var list = new FxList();
                ClearLook.Walker(list, style, walk, 0.44f + (k * act));
                ClearPainter.DrawItems(p, list.Items, FxLayer.Board, left, top, cell);
                ClearPainter.DrawItems(p, list.Items, FxLayer.Over, left, top, cell);
                p.Text(k.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), left + 40f, top + 20f, DesignTokens.Type.Caption, Rgba.Black);
                p.PopClip();
            }

            ClearStyles.Use(ClearStyles.Default);
            File.WriteAllBytes(file, p.Png());
        }

        private static void Page(IPainter p)
        {
            Kit.SproutBackdrop(p);
            float w = p.Width, top = p.Insets.Top + (0.03f * w), each = (p.Height - top - p.Insets.Bottom - (0.02f * w)) / 3f;
            for (int i = 0; i < ClearStyles.Drafts.Count; i++)
            {
                ClearStyle style = ClearStyles.Drafts[i];
                TypeStyle type = ShopBodyDesign.CoinAmount;
                TextLook look = ShopBodyDesign.CoinLetters;
                float title = 0.075f * w, y = top + (i * each);
                p.Mark("font.shop");
                p.Text(PlaytestText.T(ClearStyles.NameKey(style)), w / 2f, y + (title / 2f), type, look.FillTop, w * 0.8f, title * 0.8f / p.U(type.Size), look);
                Box room = new Box(0.05f * w, y + title + (0.012f * w), 0.95f * w, y + each - (0.035f * w));
                ShopCatalogPainter.ClearingBox(p, ShopCatalogDesign.ClearingBoxIn(room), style);
            }
        }
    }
}
