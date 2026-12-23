using System;
using System.Collections.Generic;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>One loading screen: a hero in one pose (a frame of its large take) on its own calm background.</summary>
    public sealed class HeroLoadingScreen
    {
        public HeroLoadingScreen(string take, string frame, Rgba color, Rgba pale)
        {
            Take = take;
            Frame = frame;
            // Calm: the hero's own colour, most of the way to cream.
            SkyTop = C.CreamTop.Mix(pale, 0.3f);
            SkyBottom = C.CreamTop.Mix(pale, 0.7f);
            Disc = Rgba.White.WithAlpha(0.42f);
            Halo = Rgba.White.WithAlpha(0.22f);
            HillFar = C.CreamTop.Mix(pale.Mix(color, 0.2f), 0.75f);
            Hill = C.CreamTop.Mix(pale.Mix(color, 0.34f), 0.8f);
            Ink = color.Darken(0.58f);
        }

        /// <summary>The hero's take ("team-…"), whose large cut (<see cref="HomeTeamWinTakes"/>) holds the pose.</summary>
        public string Take { get; }

        /// <summary>The pose's picture.</summary>
        public string Frame { get; }

        public Rgba SkyTop { get; }

        public Rgba SkyBottom { get; }

        /// <summary>The light round behind the hero and the wider, fainter one round it.</summary>
        public Rgba Disc { get; }

        public Rgba Halo { get; }

        /// <summary>The ground: the hill behind and the one the hero stands on.</summary>
        public Rgba HillFar { get; }

        public Rgba Hill { get; }

        /// <summary>"Loading", its dots and the launch bar's fill.</summary>
        public Rgba Ink { get; }

        /// <summary>The pose in its take, or null while the take is missing.</summary>
        public (HeroVideoLook Look, HeroVideoFrame Frame)? Pose()
        {
            HeroVideoLook? look = HomeTeamWinTakes.Find(Take);
            if (look == null)
            {
                return null;
            }

            if (look.Pose is HeroVideoFrame rest && rest.Name == Frame)
            {
                return (look, rest);
            }

            foreach (HeroVideoFrame frame in look.Clip(HeroVideoAction.Joy).Frames)
            {
                if (frame.Name == Frame)
                {
                    return (look, frame);
                }
            }

            return null;
        }
    }

    /// <summary>
    /// The loading screens (the owner's word of 2026-12-23: "Loading... and three animated dots, on some neutral background, a
    /// hero in some pose; then another loading, another hero; simply make 4 loadings and switch them"), instead of the lotus
    /// loader and the lotus iris of spec 005 FR-039: Sprig, Bloom, Drop and Twig in their everyday looks, each on a calm
    /// background of its own colour, "Loading" with three dots hopping in turn. They show in turn (<see cref="Next"/>), at the
    /// launch (with the logo and a bar of what is made) and between the screens, fading in and out. Everything but the hero
    /// and the logo is plain shapes, so a loading screen never waits for a picture of its own.
    /// </summary>
    public static class HeroLoading
    {
        public static readonly IReadOnlyList<HeroLoadingScreen> Screens = new[]
        {
            new HeroLoadingScreen("team-sprig-bag", "win-sprig-bag-001", C.TeamSprig, C.TeamSprigPale),
            new HeroLoadingScreen("team-bloom-bow", "win-bloom-bow-193", C.TeamBloom, C.TeamBloomPale),
            new HeroLoadingScreen("team-drop-sport", "win-drop-sport-001", C.TeamDrop, C.TeamDropPale),
            new HeroLoadingScreen("team-twig-scarf", "win-twig-scarf-202", C.TeamTwig, C.TeamTwigPale),
        };

        /// <summary>The fade in over the screen left, how long the screen stays at least, and the fade out on the next one.</summary>
        public const float CloseSeconds = 0.25f, HoldSeconds = 1.25f, OpenSeconds = 0.35f;

        /// <summary>When the next screen comes up under the full cover, when the cover starts to go, and when it is gone.</summary>
        public const float SwitchAt = CloseSeconds, OpenAt = CloseSeconds + HoldSeconds, TransitionSeconds = OpenAt + OpenSeconds;

        /// <summary>The longest a transition waits for the next screen's pictures before it opens anyway.</summary>
        public const float LongestWait = 6f;

        /// <summary>The longest it waits when the painter is still busy with something else.</summary>
        public const float BusyWait = 2.5f;

        /// <summary>The launch's bar runs at least this long.</summary>
        public const float SplashSeconds = 1.5f;

        /// <summary>The three dots: each hops in turn, once a round.</summary>
        public const int Dots = 3;

        public const float DotRound = 1.2f, DotHop = 0.45f, DotLag = 0.16f;

        /// <summary>The lettering: the game's Lilita One (<c>type.shop.*</c>).</summary>
        public static readonly TypeStyle TextType = new TypeStyle("type.shop.loading", 92f, true, false, 0f, 40f);

        /// <summary>The screen after <paramref name="screen"/>: all four in turn, never one twice running.</summary>
        public static int Next(int screen) => (Math.Max(-1, screen) + 1) % Screens.Count;

        /// <summary>How much of the cover shows <paramref name="t"/> seconds into a transition (0–1).</summary>
        public static float Cover(float t) =>
            t < CloseSeconds ? Smooth(t / CloseSeconds) : 1f - Smooth((t - OpenAt) / OpenSeconds);

        /// <summary>The launch's bar at <paramref name="t"/> seconds with <paramref name="loaded"/> of the pictures made.</summary>
        public static float SplashProgress(float t, float loaded) => Math.Min(Clamp01(loaded), Smooth(t / SplashSeconds));

        /// <summary>Whether the launch is loaded and its bar has run.</summary>
        public static bool SplashFull(float t, float loaded) => loaded >= 1f && t >= SplashSeconds;

        /// <summary>How high dot <paramref name="index"/> is in its hop at <paramref name="time"/> (0–1).</summary>
        public static float DotUp(int index, float time)
        {
            float t = (time - (index * DotLag)) % DotRound;
            t = t < 0f ? t + DotRound : t;
            return t >= DotHop ? 0f : (float)Math.Sin(Math.PI * t / DotHop);
        }

        /// <summary>The hero's slow breath: how much taller it is at <paramref name="time"/>.</summary>
        public static float Breath(float time) => 1f + (0.014f * (float)Math.Sin(time * Math.PI * 2.0 / 2.6));

        public static HeroLoadingLayout Layout(float width, float height, Insets insets, HeroLoadingScreen screen, bool launch)
        {
            float u = DesignTokens.ScaleFor(width, height);
            Box safe = ScreenLayout.SafeArea(width, height, insets);
            // The launch leaves the logo its room over the hero.
            float feet = safe.Top + (safe.Height * (launch ? 0.72f : 0.66f));
            float tall = Math.Min(safe.Height * (launch ? 0.34f : 0.4f), width * 0.92f);
            Box hero = default;
            float stand = feet;
            if (screen.Pose() is (HeroVideoLook look, HeroVideoFrame frame))
            {
                float k = tall / Math.Max(1, look.Height);
                float w = frame.Width * k, top = feet + ((frame.Y - look.Feet) * k);
                hero = new Box((width - w) / 2f, top, (width + w) / 2f, top + (frame.Height * k));
            }

            float text = feet + (safe.Height * 0.115f);
            float barW = Math.Min(width * 0.56f, 640f * u), barH = 30f * u, barY = text + (100f * u);
            return new HeroLoadingLayout(hero, width / 2f, stand, tall, text,
                new Box((width - barW) / 2f, barY - (barH / 2f), (width + barW) / 2f, barY + (barH / 2f)));
        }

        private static float Smooth(float x)
        {
            x = Clamp01(x);
            return x * x * (3f - (2f * x));
        }

        private static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
    }

    /// <summary>Where a loading screen's parts go.</summary>
    public readonly struct HeroLoadingLayout
    {
        public HeroLoadingLayout(Box hero, float centerX, float feet, float tall, float textY, Box bar)
        {
            Hero = hero;
            CenterX = centerX;
            Feet = feet;
            Tall = tall;
            TextY = textY;
            Bar = bar;
        }

        /// <summary>The pose's picture (empty while its take is missing).</summary>
        public Box Hero { get; }

        public float CenterX { get; }

        /// <summary>The ground under the hero (a jumping one is over it).</summary>
        public float Feet { get; }

        /// <summary>How tall the hero stands.</summary>
        public float Tall { get; }

        public float TextY { get; }

        /// <summary>The launch's bar.</summary>
        public Box Bar { get; }
    }
}
