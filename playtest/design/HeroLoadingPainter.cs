using System;
using System.IO;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Whose turn it is among the loading screens (<see cref="HeroLoading.Screens"/>): the next one at every loading, the
    /// last one kept between launches (<c>loading.txt</c> in the data folder), so the same hero never shows twice running.
    /// </summary>
    public sealed class LoadingTurn
    {
        private const string FileName = "loading.txt";

        private readonly string? _folder;

        /// <summary>When the hero of this turn was first there to draw, or −1.</summary>
        internal float HeroSince = -1f;

        public LoadingTurn(string? folder)
        {
            _folder = folder;
            int last = -1;
            try
            {
                string path = Path.Combine(folder ?? string.Empty, FileName);
                if (folder != null && File.Exists(path) && int.TryParse(File.ReadAllText(path).Trim(), out int saved))
                {
                    last = saved % HeroLoading.Screens.Count;
                }
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
            }

            Index = last;
        }

        /// <summary>The screen showing, or the last one shown (−1 before the first).</summary>
        public int Index { get; private set; }

        public HeroLoadingScreen Screen => HeroLoading.Screens[Math.Max(0, Index)];

        /// <summary>The screen that comes next (its hero is asked for ahead).</summary>
        public HeroLoadingScreen Coming => HeroLoading.Screens[HeroLoading.Next(Index)];

        /// <summary>A loading starts: the next screen's turn.</summary>
        public void Start()
        {
            Index = HeroLoading.Next(Index);
            HeroSince = -1f;
            if (_folder == null)
            {
                return;
            }

            try
            {
                Directory.CreateDirectory(_folder);
                File.WriteAllText(Path.Combine(_folder, FileName), Index.ToString(System.Globalization.CultureInfo.InvariantCulture));
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
            }
        }
    }

    /// <summary>
    /// Draws a loading screen (the kit's <see cref="HeroLoading"/>) over everything: the sky, the light round, the two hills,
    /// the hero on its shadow, "Loading" with its three dots, and at the launch the logo and the bar. The hero and the logo
    /// are asked for in passing and fade in when they are there, so the screen itself never holds the phone's page.
    /// </summary>
    public static class HeroLoadingPainter
    {
        private const int ShadowSteps = 8;

        /// <param name="alpha">How much of the screen shows (its fade in and out).</param>
        /// <param name="progress">The launch's bar (0–1), with the logo; null between screens.</param>
        public static void Draw(IPainter p, DesignApp app, float alpha, float? progress = null)
        {
            if (alpha <= 0f)
            {
                return;
            }

            LoadingTurn turn = app.Loading;
            HeroLoadingScreen s = turn.Screen;
            HeroLoadingLayout l = HeroLoading.Layout(p.Width, p.Height, p.Insets, s, progress.HasValue);
            p.Mark("ui.loading");
            bool fades = alpha < 1f;
            if (fades)
            {
                p.PushAlpha(alpha);
            }

            Ground(p, l, s);
            Hero(p, l, s, turn, app.Now);
            if (progress.HasValue)
            {
                Logo(p);
            }

            Text(p, l, s, app.Now);
            if (progress is float done)
            {
                Bar(p, l, s, done);
            }

            if (fades)
            {
                p.PopAlpha();
            }

            // It takes every tap while it shows (a second Continue, a tap on the screen coming up under it).
            p.Hit(new Box(0f, 0f, p.Width, p.Height), () => { });
        }

        /// <summary>Keeps the next loading's hero decoded, so it stands there from its first frame.</summary>
        public static void Warm(IPainter p, LoadingTurn turn) => Transient(p, () => Ready(p, turn.Coming));

        private static bool Ready(IPainter p, HeroLoadingScreen s) =>
            p.HasSprite(PainterBase.HeroMotionPrefix + s.Frame) && p.SpriteSize(PainterBase.HeroMotionPrefix + s.Frame) != null;

        private static void Ground(IPainter p, HeroLoadingLayout l, HeroLoadingScreen s)
        {
            float w = p.Width, h = p.Height;
            p.FillRoundGradient(new Box(0f, 0f, w, h), 0f, s.SkyTop, s.SkyBottom);
            float cy = l.Feet - (l.Tall * 0.52f);
            p.FillCircle(l.CenterX, cy, l.Tall * 0.78f, s.Halo);
            p.FillCircle(l.CenterX, cy, l.Tall * 0.62f, s.Disc);
            // Two wide round hills; the hero stands on the nearer one.
            float far = w * 1.5f, near = w * 2.1f;
            p.FillCircle(w * 0.98f, l.Feet - (l.Tall * 0.1f) + far, far, s.HillFar);
            p.FillCircle(w * 0.36f, l.Feet - (l.Tall * 0.07f) + near, near, s.Hill);
        }

        private static void Hero(IPainter p, HeroLoadingLayout l, HeroLoadingScreen s, LoadingTurn turn, float now)
        {
            if (l.Hero.Width <= 0f)
            {
                return;
            }

            Transient(p, () =>
            {
                if (!Ready(p, s))
                {
                    return;
                }

                if (turn.HeroSince < 0f)
                {
                    turn.HeroSince = now;
                }

                // There already when it was asked for ahead; at a launch it comes on a moment later.
                float up = Kit.Ease((now - turn.HeroSince + 0.05f) / 0.25f);
                float air = Math.Max(0f, l.Feet - l.Hero.Bottom), high = Math.Min(1f, air / (l.Tall * 0.35f));
                float shadowW = l.Tall * 0.56f * (1f - (0.3f * high)), breath = HeroLoading.Breath(now);
                p.PushAlpha(up);
                p.PushSquash(1f, 0.16f, l.CenterX, l.Feet);
                for (int i = 0; i < ShadowSteps; i++)
                {
                    // Rings one in another: a soft edge out of plain shapes.
                    p.FillCircle(l.CenterX, l.Feet, shadowW * (0.54f - (0.3f * i / ShadowSteps)), s.Ink.WithAlpha(0.045f));
                }

                p.PopTransform();
                p.PushSquash(1f / breath, breath, l.CenterX, l.Feet);
                p.Sprite(PainterBase.HeroMotionPrefix + s.Frame, l.Hero);
                p.PopTransform();
                p.PopAlpha();
            });
        }

        private static void Logo(IPainter p) => Transient(p, () =>
        {
            string logo = PainterBase.BrandPrefix + OwnerPictures.Logo;
            if (p.HasSprite(logo) && p.SpriteSize(logo) == null)
            {
                return;
            }

            p.Mark("brand.splash_art");
            HomeScreen.Wordmark(p, ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)));
        });

        /// <summary>"Loading" and its three dots, centred together.</summary>
        private static void Text(IPainter p, HeroLoadingLayout l, HeroLoadingScreen s, float now)
        {
            string word = PlaytestText.T("loading.word");
            float r = p.U(8.5f), step = p.U(30f), gap = p.U(12f), hop = p.U(24f);
            float width = p.MeasureText(word, HeroLoading.TextType);
            float left = l.CenterX - ((width + gap + (step * (HeroLoading.Dots - 1)) + (r * 2f)) / 2f);
            p.TextLeft(word, left, l.TextY, HeroLoading.TextType, s.Ink);
            for (int i = 0; i < HeroLoading.Dots; i++)
            {
                float x = left + width + gap + r + (i * step);
                p.FillCircle(x, l.TextY + p.U(23f) - (hop * HeroLoading.DotUp(i, now)), r, s.Ink);
            }
        }

        private static void Bar(IPainter p, HeroLoadingLayout l, HeroLoadingScreen s, float done)
        {
            float round = l.Bar.Height / 2f, inset = p.U(5f);
            p.FillRound(l.Bar, round, C.CreamTop.WithAlpha(0.85f));
            Box well = new Box(l.Bar.Left + inset, l.Bar.Top + inset, l.Bar.Right - inset, l.Bar.Bottom - inset);
            float right = well.Left + Math.Max(well.Height, well.Width * Visuals.Clamp01(done));
            p.FillRound(new Box(well.Left, well.Top, right, well.Bottom), well.Height / 2f, s.Ink);
        }

        private static void Transient(IPainter p, Action draw)
        {
            if (p is ITransientPictures transient)
            {
                transient.Transient(draw);
            }
            else
            {
                draw();
            }
        }
    }
}
