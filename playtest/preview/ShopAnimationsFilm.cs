using System.IO;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The Shop's Animations tab on film (<c>--shop-animations &lt;dir&gt;</c>; the owner's word of 2026-12-24 on its walkers): every
    /// clearing style's live preview from the list's top, or from its end, half-size PNG frames at 30 a second.
    /// </summary>
    public static partial class Fixtures
    {
        public static void ShopAnimationsFilm(ContentSet content, string folder, bool end, float seconds)
        {
            Directory.CreateDirectory(folder);
            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "shop-animations" + (end ? "-end" : ""));
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 44);
            app.Meta.Economy.Grant(12000, null);
            CloseAll(app);
            app.OpenStore();
            Run(app, p, 0.1f);
            Box tabs = ScreenLayout.ReferenceStore(p.Width, p.Height, p.Insets).Tabs;
            Tap(p, Box.FromCenter(tabs.Right - (tabs.Width / 4f), tabs.CenterY, 1f, 1f));
            Run(app, p, 0.5f);
            app.ShopScrollOffset = end ? 1e6f : 0f;
            for (int n = 0; n < seconds / Frame; n++)
            {
                Run(app, p, Frame);
                using SKImage image = p.Snapshot();
                using SKBitmap full = SKBitmap.FromImage(image);
                using SKBitmap half = full.Resize(new SKImageInfo(540, 1170), new SKSamplingOptions(SKCubicResampler.Mitchell));
                using SKData png = half.Encode(SKEncodedImageFormat.Png, 90);
                File.WriteAllBytes(Path.Combine(folder, n.ToString("0000") + ".png"), png.ToArray());
            }
        }
    }
}
