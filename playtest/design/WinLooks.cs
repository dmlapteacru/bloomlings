using System;
using System.Collections.Generic;
using Bloomlings.Client.App.Progression;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.Services.Economy;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Definitions;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>The level's finale: the one in the game, and the minimal ones proposed to the owner on 2026-12-23.</summary>
    public enum WinLook
    {
        /// <summary>The win of spec 005: the sign, the finished picture, the hero, the reward pill, the button, Pause.</summary>
        Picture,

        /// <summary>The win garden with the hero alone on its stone disc.</summary>
        Stage,

        /// <summary>Home's own garden without Home's interface; Continue brings the interface in round it.</summary>
        Home,

        /// <summary>The blue page, the reward big, the hero standing on the button.</summary>
        Button,

        /// <summary>The level itself: the interface leaves and the hero jumps onto the empty board.</summary>
        Board,

        /// <summary>The lotus transition's cover with the hero in its ring of petals, opening on Home by itself.</summary>
        Circle,

        /// <summary>The level darkened strongly, with only the hero, confetti and a button carrying the reward (the owner's own idea).</summary>
        Dark,
    }

    /// <summary>How a finale gives way to Home (<see cref="DesignApp.HomeAfterWin"/>).</summary>
    public enum WinExit
    {
        /// <summary>A loading screen fades in, waits and gives way to Home (<see cref="HeroLoading"/>).</summary>
        Loading,

        /// <summary>Home comes in under the finale, which fades (it stands in Home's garden already).</summary>
        Fade,

        /// <summary>The cover is closed already: it only opens.</summary>
        Open,
    }

    /// <summary>
    /// The minimal finales (the owner's word of 2026-12-23: "variants of the level's finale, minimalist; the level's picture
    /// must go; keep the hero with the animation; remove the pause button"): five compositions and his own sixth ("darken the
    /// screen strongly and show just the hero, confetti and a button with the reward", <see cref="WinLook.Dark"/>), each the hero of the team
    /// playing its Joy (<see cref="HomeTeamScreen.WinHero"/>), the coins won and one way on, nothing else. The owner chose
    /// his own, <see cref="WinLook.Dark"/> (2026-12-23: "Finale dark is excellent, we use it"); the others stay as a library
    /// (<see cref="Shown"/>), the legacy levels of the preview keep the win of spec 005. A milestone's rewards
    /// join the row with "Level N" for the title, so no second screen follows; back does what the button does.
    /// </summary>
    public static class WinLooks
    {
        public const string Slot = "ui.win.look";

        /// <summary>When the hero lands and its Joy starts, seconds; the reward's pop; when a tap anywhere is taken.</summary>
        public const float HeroAt = 0.3f, RewardAt = 0.6f, TapAt = 0.6f;

        /// <summary><see cref="WinLook.Circle"/>: the cover's closing, the ring's filling, and its own opening at the soonest (the hero's Joy plays out first).</summary>
        public const float CoverSeconds = 0.4f, RingFrom = 0.55f, OpensAt = 3.4f;

        /// <summary><see cref="WinLook.Board"/>: how dark the garden round the board gets, <see cref="WinLook.Dark"/>'s whole screen, and the board's glide.</summary>
        private const float BoardDim = 0.45f, DarkDim = 0.86f, GlideSeconds = 0.4f, LeaveSeconds = 0.42f;

        /// <summary>The finale the game shows.</summary>
        public static WinLook Shown { get; set; } = WinLook.Dark;

        /// <summary>Whether one of the minimal finales shows (no picture, no Pause, no second milestone screen).</summary>
        public static bool Minimal => Shown != WinLook.Picture;

        /// <summary>Whether <paramref name="s"/>'s win is a minimal finale: a round level's.</summary>
        public static bool For(ILevelEnd s) => Minimal && s is RoundLevelScreen;

        /// <summary>How long the level still draws under the finale coming in.</summary>
        public static float FadeSeconds => Shown == WinLook.Circle ? CoverSeconds : EndCards.WinFadeSeconds;

        public static WinExit Exit => Shown == WinLook.Home ? WinExit.Fade : Shown == WinLook.Circle ? WinExit.Open : WinExit.Loading;

        private static readonly TextLook Gold = new TextLook(C.OfferLogoGoldTop, C.OfferLogoGold, C.OfferLogoOutline, 0.11f, 0.07f, 0.3f);
        private static readonly TextLook Navy = new TextLook(Rgba.White, C.ParchmentTop, C.OfferLogoOutline, 0.11f, 0.07f, 0.3f);
        private static readonly TextLook Brown = new TextLook(Rgba.White, C.ParchmentTop, C.InkBrown, 0.1f, 0.05f, 0.25f);

        /// <summary>Draws the finale <see cref="Shown"/> <paramref name="since"/> seconds after the board settled.</summary>
        public static void Draw(IPainter p, RoundLevelScreen s, float since)
        {
            p.Mark(Slot);
            // The cover opens on Home only, so an event's level takes the stage.
            WinLook look = Shown == WinLook.Circle && s.Browse != null ? WinLook.Stage : Shown;
            bool fades = look != WinLook.Circle && look != WinLook.Board && look != WinLook.Dark;
            if (fades)
            {
                p.PushAlpha(Kit.Ease(since / EndCards.WinFadeSeconds));
            }

            switch (look)
            {
                case WinLook.Home:
                    HomeGarden(p, s, since);
                    break;
                case WinLook.Button:
                    OnTheButton(p, s, since);
                    break;
                case WinLook.Board:
                    OnTheBoard(p, s, since);
                    break;
                case WinLook.Circle:
                    InTheCircle(p, s, since);
                    break;
                case WinLook.Dark:
                    InTheDark(p, s, since);
                    break;
                default:
                    Stage(p, s, since);
                    break;
            }

            if (fades)
            {
                p.PopAlpha();
            }
        }

        /// <summary>
        /// The finale left <paramref name="t"/> seconds ago, frozen at <paramref name="since"/>, fading over Home coming in
        /// (<see cref="WinExit.Fade"/>) or over the opening cover (<see cref="WinExit.Open"/>: its cover is the transition's).
        /// </summary>
        public static void Leave(IPainter p, ILevelEnd s, float since, float t)
        {
            float gone = Smooth(t / (Shown == WinLook.Circle ? 0.22f : LeaveSeconds));
            if (gone >= 1f)
            {
                return;
            }

            if (Shown == WinLook.Home)
            {
                HomeComesIn(p, s, since, t, gone);
                return;
            }

            p.PushAlpha(1f - gone);
            InTheRing(p, s, since);
            p.PopAlpha();
        }

        /// <summary>
        /// Home's interface coming in: the bare garden fades off it, the win's hero glides to its own place in the team
        /// (<see cref="HomeTeamSession.ArriveFromWin"/>), the coins fly into the header's pill, and the button turns from
        /// Continue into Home's "Level N".
        /// </summary>
        private static void HomeComesIn(IPainter p, ILevelEnd s, float since, float t, float gone)
        {
            ReferenceHomeRegions r = ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));
            p.PushAlpha(1f - gone);
            HomeBackdrop(p, s);
            p.PopAlpha();
            HomeTeamScreen.Arriving(p, s.App);
            float fly = Smooth(t / 0.3f), x = p.Width / 2f, y = HomeRewardY(p, r, Milestone(s) != null);
            Box pill = HomeScreen.CoinPillBox(r);
            if (fly < 1f)
            {
                p.PushTransform((pill.CenterX - x) * fly, (pill.CenterY - y) * fly, 1f - (0.7f * fly), x, y);
                Reward(p, s, y, HomeRewardIcon(p, s), p.Width * 0.84f, Navy, since);
                p.PopTransform();
            }

            Box play = HomeScreen.MockPlay(r);
            bool turned = t >= LeaveSeconds * 0.4f;
            float squeeze = 1f - (0.08f * (1f - Math.Min(1f, Math.Abs(t - (LeaveSeconds * 0.4f)) / (LeaveSeconds * 0.4f))));
            p.PushTransform(0f, 0f, squeeze, play.CenterX, play.CenterY);
            PlayButton(p, r, turned ? PlaytestText.F("common.level", NumberText.Group(HomeRewards.ShownLevel(s.App, s.App.Meta.CurrentLevel))) : s.NextLabel, () => { }, false);
            p.PopTransform();
        }

        private static void HomeBackdrop(IPainter p, ILevelEnd s) =>
            DesignApp.DrawBackdrop(p, BackdropScene.Home, s.Level, DesignApp.HasBackground(p)(OwnerPictures.HomeGarden) ? OwnerPictures.HomeGarden : null);

        /// <summary>The coins in the garden's clear sky, under a milestone's title.</summary>
        private static float HomeRewardY(IPainter p, ReferenceHomeRegions r, bool milestone) => r.Safe.Top + (p.Height * (milestone ? 0.115f : 0.09f));

        private static float HomeRewardIcon(IPainter p, ILevelEnd s) => p.Width * (Milestone(s) != null ? 0.13f : 0.16f);

        /// <summary>Home's own Play button in its place.</summary>
        private static void PlayButton(IPainter p, ReferenceHomeRegions r, string label, Action action, bool breathe) =>
            Kit.PrimaryButton(p, HomeScreen.MockPlay(r), label, action, T.ButtonLarge with { Size = Math.Max(T.ButtonLarge.Size, r.Play.Height * ReferenceHomeRegions.PlayLabelShare / p.Scale) * 0.82f },
                decorate: true, breathe: breathe, hero: true, heroArt: PainterBase.DecorPrefix + SkinSlices.PlayFlowers.Picture, letters: PrimaryActionDesign.MockPlayLetters);

        // ---- The six ----

        private static void Stage(IPainter p, ILevelEnd s, float since)
        {
            Box screen = Screen(p);
            WinRegions r = ScreenLayout.WinScreen(p.Width, p.Height, p.Insets);
            (float top, float ry) = HomeStage.PedestalTop(r.Pedestal);
            DesignApp.DrawBackdrop(p, BackdropScene.Win, s.Level, place: (w, h) => OwnerPictures.TopAnchored(screen, w, h, top, OwnerPictures.WinStageShare));
            p.Hit(screen, () => { });
            float feet = top + (ry * 0.1f), hero = Math.Min(p.Height * 0.3f, p.Width * 0.72f);
            Glow(p, feet - (hero * 0.5f), p.Width * 1.15f, hero * 2f, C.TeamGlow.WithAlpha(0.34f));
            Title(p, s, p.Height * 0.19f, p.Width * 0.82f, p.Width * 0.115f, since, gold: true);
            Hero(p, s, feet, hero, p.Width * 0.72f, since);
            Reward(p, s, p.Height * 0.795f, p.Width * 0.125f, p.Width * 0.8f, Brown, since);
            Go(p, s, Box.FromCenter(p.Width / 2f, p.Height * 0.89f, p.Width * 0.7f, p.Width * 0.155f), since);
        }

        private static void HomeGarden(IPainter p, ILevelEnd s, float since)
        {
            Box screen = Screen(p);
            ReferenceHomeRegions r = ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));
            HomeBackdrop(p, s);
            p.Hit(screen, () => { });
            Box play = HomeScreen.MockPlay(r);
            float hero = Math.Min(p.Height * 0.31f, p.Width * 0.75f), feet = play.Top - (p.Height * 0.02f);
            Glow(p, feet - (hero * 0.5f), p.Width * 1.05f, hero * 1.7f, C.TeamGlow.WithAlpha(0.5f));
            if (Milestone(s) != null)
            {
                Title(p, s, r.Safe.Top + (p.Height * 0.04f), p.Width * 0.8f, p.Width * 0.11f, since, gold: false);
            }

            Reward(p, s, HomeRewardY(p, r, Milestone(s) != null), HomeRewardIcon(p, s), p.Width * 0.84f, Navy, since);
            Hero(p, s, feet, hero, p.Width * 0.75f, since);
            float rise = Kit.Ease((since - 0.35f) / 0.3f);
            p.PushTransform(0f, (1f - rise) * (p.Height - play.Top), 1f, 0f, 0f);
            PlayButton(p, r, s.NextLabel, s.Next, since > HeroAt + 2.6f);
            p.PopTransform();
        }

        private static void OnTheButton(IPainter p, ILevelEnd s, float since)
        {
            Kit.SproutBackdrop(p);
            p.Hit(Screen(p), () => { });
            float h = p.Width * 0.19f;
            Box button = Box.FromCenter(p.Width / 2f, p.Height * 0.845f, p.Width * 0.82f, h);
            float hero = Math.Min(p.Height * 0.31f, p.Width * 0.7f);
            float land = Math.Max(0f, 1f - (Math.Abs(since - HeroAt - 0.2f) / 0.14f));
            float sink = (Kit.Press(p, button, true) * h * 0.07f) + (land * h * 0.07f);
            float rise = Kit.Ease((since - 0.05f) / 0.3f);
            Glow(p, button.Top - (hero * 0.5f), p.Width * 1.2f, hero * 2f, C.TextOnColor.WithAlpha(0.3f));
            Title(p, s, p.Height * 0.16f, p.Width * 0.8f, p.Width * 0.075f, since, gold: false, quiet: true);
            Reward(p, s, p.Height * 0.275f, p.Width * 0.25f, p.Width * 0.84f, Gold, since);
            p.PushTransform(0f, ((1f - rise) * (p.Height - button.Top)) + sink, 1f, 0f, 0f);
            Kit.PrimaryButton(p, button, s.NextLabel, s.Next, T.ButtonLarge);
            p.PopTransform();
            p.PushTransform(0f, sink, 1f, 0f, 0f);
            if (since > HeroAt + 0.15f)
            {
                // Its shadow lies on the button only.
                p.PushClip(button);
                Glow(p, button.Top + (h * 0.12f), hero * 0.62f, h * 0.4f, C.TeamShadow);
                p.PopClip();
            }

            Hero(p, s, button.Top + (h * 0.1f), hero, p.Width * 0.7f, since, shadow: false);
            p.PopTransform();
        }

        private static void OnTheBoard(IPainter p, RoundLevelScreen s, float since)
        {
            Box screen = Screen(p);
            RoundPainter.LayoutCache cache = RoundPainter.Layout(p, s, RoundPainter.HasBoosters(s), false);
            // The level's garden closes over its interface while the board itself stays as it was.
            p.PushAlpha(Kit.Ease(since / EndCards.WinFadeSeconds));
            DesignApp.DrawBackdrop(p, BackdropScene.Gameplay, s.Level);
            p.PopAlpha();
            float glide = Smooth((since - EndCards.WinFadeSeconds) / GlideSeconds);
            p.FillRect(screen, C.InkBrown.WithAlpha(BoardDim * glide));
            Box box = cache.Board.Outer;
            float down = Math.Max(0f, (p.Height * 0.44f) - box.CenterY);
            p.PushTransform(0f, down * glide, 1f, 0f, 0f);
            RoundPainter.Board(p, s, cache);
            p.PopTransform();
            Box board = box.Offset(0f, down);
            float late = since - EndCards.WinFadeSeconds;
            if (Milestone(s) != null)
            {
                Title(p, s, Math.Max(p.Height * 0.12f, board.Top - (p.Width * 0.12f)), p.Width * 0.8f, p.Width * 0.115f, late, gold: true);
            }

            float hero = Math.Min(p.Height * 0.34f, Math.Min(board.Height * 0.84f, p.Width * 0.74f));
            Hero(p, s, board.Bottom - (board.Height * 0.08f), hero, p.Width * 0.74f, late);
            Reward(p, s, board.Bottom + (p.Width * 0.15f), p.Width * 0.16f, p.Width * 0.84f, Brown, late);
            TapAnywhere(p, s, p.Height * 0.9f, late, line: true);
        }

        private static void InTheDark(IPainter p, RoundLevelScreen s, float since)
        {
            Box screen = Screen(p);
            RoundPainter.LayoutCache cache = RoundPainter.Layout(p, s, RoundPainter.HasBoosters(s), false);
            p.PushAlpha(Kit.Ease(since / EndCards.WinFadeSeconds));
            DesignApp.DrawBackdrop(p, BackdropScene.Gameplay, s.Level);
            p.PopAlpha();
            float board = 1f - Smooth(since / EndCards.WinFadeSeconds);
            if (board > 0f)
            {
                p.PushAlpha(board);
                RoundPainter.Board(p, s, cache);
                p.PopAlpha();
            }

            p.FillRect(screen, C.ExplainerVeil.WithAlpha(DarkDim * Smooth(since / EndCards.WinFadeSeconds)));
            p.Hit(screen, () => { });

            (float hero, float feet) = DarkHero(p);
            p.PushAlpha(Kit.Ease(since / 0.6f));
            DarkLight(p);
            p.PopAlpha();
            ConfettiBurst(p, since - HeroAt - 0.1f, front: false);
            Hero(p, s, feet, hero, p.Width * 0.8f, since, shadow: false);
            ConfettiBurst(p, since - HeroAt - 0.1f, front: true);
            if (Milestone(s) != null)
            {
                Title(p, s, p.Height * 0.17f, p.Width * 0.8f, p.Width * 0.115f, since, gold: true);
            }

            // The coins are on the button; what comes besides them stands over it.
            Reward(p, s, p.Height * 0.735f, p.Width * 0.12f, p.Width * 0.84f, Navy, since, coins: false);
            int coins = Coins(s);
            float t = since - RewardAt + 0.15f;
            Box button = DarkButton(p);
            if (t > 0f)
            {
                int now = Math.Max(1, (int)Math.Round(coins * Kit.Ease(t / 0.7f)));
                // Growing in opaque: half clear, the button's slices would show their seams.
                p.PushTransform(0f, 0f, Kit.Pop(t) * Math.Max(0.05f, Kit.Ease(t / 0.12f)), button.CenterX, button.CenterY);
                Kit.PrimaryButton(p, button, coins > 0 ? NumberText.Plus(now) : s.NextLabel, s.Next, DarkButtonType,
                    iconId: coins > 0 ? "currency.petal" : null, breathe: since > HeroAt + 2.6f);
                p.PopTransform();
            }
        }

        /// <summary>The hero's height and where it stands (a little smaller, as the button, since the owner's word of 2026-12-27).</summary>
        private static (float Hero, float Feet) DarkHero(IPainter p) => (Math.Min(p.Height * 0.31f, p.Width * 0.69f), p.Height * 0.645f);

        /// <summary>The button's box: lower on a wide screen, clear of a milestone's boosters over it.</summary>
        private static Box DarkButton(IPainter p) => Box.FromCenter(
            p.Width / 2f, Math.Max(p.Height * 0.84f, (p.Height * 0.735f) + (p.Width * 0.175f)), p.Width * 0.53f, p.Width * 0.162f);

        private static TypeStyle DarkButtonType => T.ButtonLarge;

        /// <summary>
        /// The soft light behind the hero and at its feet. Always of one colour, faded by the painter: the colour is in the
        /// picture's name, so a colour changing frame by frame would be a new picture every frame.
        /// </summary>
        private static void DarkLight(IPainter p)
        {
            (float hero, float feet) = DarkHero(p);
            Glow(p, feet - (hero * 0.5f), p.Width * 1.3f, hero * 2.1f, C.TeamGlow.WithAlpha(0.3f));
            Glow(p, feet, hero * 1.1f, hero * 0.15f, C.TeamGlow.WithAlpha(0.4f));
        }

        /// <summary>
        /// The dark finale's own pictures, drawn only to be made ahead (<see cref="IPictureWarmer.Warm"/>) while the won board
        /// still clears; the hero's frames are <see cref="HomeTeamScreen.WarmWin"/>'s.
        /// </summary>
        public static void WarmDark(IPainter p)
        {
            DarkLight(p);
            Kit.PrimaryButton(p, DarkButton(p), NumberText.Plus(1), () => { }, DarkButtonType, iconId: "currency.petal");
        }

        private static readonly Rgba[] ConfettiColors = { C.OfferLogoGold, C.OfferLogoBlue, C.LotusFill, C.TeamSprig, C.TeamTwig, C.OfferLogoGoldTop };

        /// <summary>
        /// Two poppers from the screen's lower corners: the pieces shoot up and in, slow in the air, then flutter down, each
        /// turning over; every seventh one in <paramref name="front"/> of the hero. A function of the seconds since the pop.
        /// </summary>
        private static void ConfettiBurst(IPainter p, float t, bool front)
        {
            const float drag = 2.4f, life = 5.5f;
            if (t <= 0f || t >= life)
            {
                return;
            }

            p.Mark("fx.confetti");
            for (int i = 0; i < 90; i++)
            {
                if ((i % 7 == 0) != front)
                {
                    continue;
                }

                float a = (i * 0.6180339f) % 1f, b = (i * 0.7548777f) % 1f, c = (i * 0.5698403f) % 1f;
                float at = t - (0.12f * c);
                if (at <= 0f)
                {
                    continue;
                }

                bool left = i % 2 == 0;
                float air = (1f - (float)Math.Exp(-drag * at)) / drag;
                float x = (left ? -0.04f : 1.04f) * p.Width, y = p.Height * 0.78f;
                x += (left ? 1f : -1f) * p.Width * (0.35f + (2f * a)) * air;
                y += p.Height * ((-(1.1f + (1.5f * b)) * air) + ((0.13f + (0.07f * c)) * (at - air)));
                x += p.U(26f) * (float)Math.Sin((at * (1.6f + b)) + (i * 1.7f)) * Math.Min(1f, at);
                float turn = (float)Math.Cos((at * (5f + (4f * c))) + i), size = p.U(20f + (14f * a));
                p.PushAlpha(Visuals.Clamp01((life - t) / 0.8f));
                p.PushRotate((at * (90f + (140f * b)) * (left ? 1f : -1f)) + (i * 40f), x, y);
                p.FillRound(Box.FromCenter(x, y, size, Math.Max(p.U(3f), size * 0.62f * Math.Abs(turn))), p.U(3f), ConfettiColors[i % ConfettiColors.Length]);
                p.PopTransform();
                p.PopAlpha();
            }
        }

        private static void InTheCircle(IPainter p, ILevelEnd s, float since)
        {
            float closing = Visuals.Clamp01(since / CoverSeconds);
            LotusPainter.Cover(p, 1f - (closing * closing));
            if (closing >= 1f)
            {
                InTheRing(p, s, since);
            }
        }

        private static void InTheRing(IPainter p, ILevelEnd s, float since)
        {
            float ring = Math.Min(p.Width * 0.375f, p.Height * 0.2f), cy = p.Height * 0.43f, cx = p.Width / 2f;
            float hero = ring * 1.6f, opens = Math.Max(OpensAt, 0.75f + HeroAt + HomeTeamScreen.WinJoySeconds(s.App, s.Level)), full = opens - 0.3f;
            bool waits = Milestone(s) != null;
            Glow(p, cy, ring * 3f, ring * 3f, LotusIris.GlowColor.WithAlpha(0.42f));
            float lit = Visuals.Clamp01((since - RingFrom) / (full - RingFrom));
            float pulse = 1f + (0.05f * (float)Math.Sin(Math.PI * Visuals.Clamp01((since - full) / (opens - full))));
            var petals = new LotusIrisLayout(p.Width, p.Height, p.Scale, cx, cy, Screen(p), ring * pulse, ring * 0.33f, cy, Screen(p), 0f);
            LotusPainter.Petals(p, petals, Kit.Ease((since - CoverSeconds) / 0.25f), lit, 0f);
            if (Milestone(s) != null)
            {
                Title(p, s, cy - ring - (p.Width * 0.2f), p.Width * 0.8f, p.Width * 0.115f, since - 0.2f, gold: true);
            }

            Hero(p, s, cy + (ring * 0.8f), hero, ring * 1.6f, since - 0.1f, shadow: false);
            Reward(p, s, cy + ring + (p.Width * 0.26f), p.Width * 0.16f, p.Width * 0.84f, Navy, since);
            // A milestone waits for the tap and says so.
            TapAnywhere(p, s, p.Height * 0.88f, since, line: waits);
            if (since >= opens && !waits && s.App.Overlays.Count == 0 && !s.App.Transitioning)
            {
                s.Next();
            }
        }

        // ---- Parts ----

        private static Box Screen(IPainter p) => new Box(0f, 0f, p.Width, p.Height);

        private static float Smooth(float t)
        {
            t = Visuals.Clamp01(t);
            return t * t * (3f - (2f * t));
        }

        /// <summary>The coins the win gave, a milestone's added.</summary>
        private static int Coins(ILevelEnd s) => (s.Payout?.Reward?.Petals ?? 0) + (Milestone(s)?.Petals ?? 0);

        private static MilestoneGrant? Milestone(ILevelEnd s) => s.Payout?.Milestone;

        private static void Glow(IPainter p, float cy, float width, float height, Rgba color)
        {
            p.Picture("ui.win.look/glow/" + color, Box.FromCenter(p.Width / 2f, cy, width, height), (w, h) => UiRaster.TeamLight(w, h, color));
        }

        /// <summary>The team's hero, dropping in and playing its Joy once, then resting; the stock hero while its take is missing.</summary>
        private static void Hero(IPainter p, ILevelEnd s, float feet, float height, float maxWidth, float since, bool shadow = true)
        {
            float t = since - HeroAt, up = Kit.Ease(t / 0.3f);
            s.HeroMoving = true;
            if (t <= 0f)
            {
                return;
            }

            Box picture = HomeStage.Figure(p.Width / 2f, feet, height);
            float box = height / (HomeStage.FeetShare * 0.8f);
            var stand = new Box(picture.CenterX - (box / 2f), feet - (box * HomeStage.FeetShare), picture.CenterX + (box / 2f), feet + (box * (1f - HomeStage.FeetShare)));
            p.PushAlpha(up);
            p.PushTransform(0f, (up - 1f) * height * 0.22f, 1f, 0f, 0f);
            if (!(HomeTeamScreen.Ready(p) && HomeTeamScreen.WinHero(p, s.App, stand, s.Level, t, maxWidth, shadow)))
            {
                Visuals.Group(p, picture);
            }

            p.PopTransform();
            p.PopAlpha();
        }

        /// <summary>"Level complete!" (a milestone's "Level N") in letters on one line; <paramref name="quiet"/>: plain white.</summary>
        private static void Title(IPainter p, ILevelEnd s, float cy, float width, float letters, float since, bool gold, bool quiet = false)
        {
            float t = since - 0.2f;
            if (t <= 0f)
            {
                return;
            }

            string text = Milestone(s) is MilestoneGrant grant ? PlaytestText.F("common.level", NumberText.Group(grant.Level)) : PlaytestText.T("win.title");
            TypeStyle style = NavigationSkin.Title;
            float cx = p.Width / 2f, scale = letters / p.U(style.Size);
            p.PushAlpha(Kit.Ease(t / 0.2f));
            p.PushTransform(0f, 0f, Kit.Pop(t), cx, cy);
            int cut = gold ? text.IndexOf(' ') : -1;
            if (quiet)
            {
                p.Text(text, cx, cy, style, Rgba.White, width, scale);
            }
            else if (cut < 0)
            {
                p.Text(text, cx, cy, style, Navy.FillTop, width, scale, Navy);
            }
            else
            {
                string first = text.Substring(0, cut), second = text.Substring(cut + 1);
                float w1 = p.MeasureText(first, style, scale), w2 = p.MeasureText(second, style, scale), gap = letters * 0.26f, k = Math.Min(1f, width / (w1 + gap + w2));
                float left = cx - ((w1 + gap + w2) * k / 2f);
                p.TextLeft(first, left, cy, style, Gold.FillTop, 0f, scale * k, Gold);
                p.TextLeft(second, left + ((w1 + gap) * k), cy, style, Navy.FillTop, 0f, scale * k, Navy);
            }

            p.PopTransform();
            p.PopAlpha();
        }

        /// <summary>
        /// What the win gave, bare on the scene: the coins counting up (the milestone's added), then each booster with "×N",
        /// one after another in a row round the middle, scaled down to <paramref name="width"/>.
        /// </summary>
        private static void Reward(IPainter p, ILevelEnd s, float cy, float icon, float width, TextLook look, float since, bool coins = true)
        {
            if (s.Payout?.PendingVerification == true)
            {
                p.Text(PlaytestText.T("win.reward_pending"), p.Width / 2f, cy, T.Body, Rgba.White, width, 1f, look);
                return;
            }

            int won = coins ? Coins(s) : 0;
            var items = new List<(Action<Box> Icon, string Full, string Text)>();
            if (won > 0)
            {
                int now = (int)Math.Round(won * Kit.Ease((since - RewardAt) / 0.6f));
                items.Add((box => Kit.Petal(p, box), NumberText.Plus(won), NumberText.Plus(now)));
            }

            if (Milestone(s)?.Item is string itemId)
            {
                // The milestone's frame or badge, by its name.
                CosmeticItem? item = PlaytestMeta.Cosmetics.TryGet(itemId, out CosmeticItem? found) ? found : null;
                string shape = item != null ? ShapeLibrary.CosmeticId(item.Shape) : "ui.star";
                string name = PlaytestText.Has("cosmetic." + itemId) ? PlaytestText.T("cosmetic." + itemId) : item?.Name ?? PlaytestText.T("wardrobe.kind_hat");
                items.Add((box => p.Shape(ShapeLibrary.Has(shape) ? shape : "ui.star", box, item != null ? Visuals.Tint(item) : C.MedalGold), name, name));
            }

            foreach ((BoosterKind kind, int count) in Boosters(s))
            {
                string id = EndCards.IdOf(kind), times = PlaytestText.F("purchase.count", count);
                items.Add((box => Kit.BoosterIcon(p, id, box), times, times));
            }

            if (items.Count == 0 || since <= RewardAt)
            {
                return;
            }

            p.Mark("ui.win.look.reward");
            TypeStyle style = NavigationSkin.Title;
            float scale = icon * 0.86f / p.U(style.Size), gap = icon * 0.1f, between = icon * 0.4f, total = -between;
            foreach ((Action<Box> _, string full, string _) in items)
            {
                total += icon + gap + p.MeasureText(full, style, scale) + between;
            }

            float k = Math.Min(1f, width / total), x = (p.Width - (total * k)) / 2f;
            for (int i = 0; i < items.Count; i++)
            {
                (Action<Box> draw, string full, string text) = items[i];
                float t = since - RewardAt - (i * 0.12f), w = (icon + gap + p.MeasureText(full, style, scale)) * k;
                if (t > 0f)
                {
                    p.PushAlpha(Kit.Ease(t / 0.15f));
                    p.PushTransform(0f, 0f, Kit.Pop(t), x + (w / 2f), cy);
                    draw(Box.FromCenter(x + (icon * k / 2f), cy, icon * k, icon * k));
                    p.TextLeft(text, x + ((icon + gap) * k), cy, style, look.FillTop, 0f, scale * k, look);
                    p.PopTransform();
                    p.PopAlpha();
                }

                x += w + (between * k);
            }
        }

        private static IEnumerable<(BoosterKind Kind, int Count)> Boosters(ILevelEnd s)
        {
            BoosterGrant? grant = Milestone(s)?.Boosters;
            BoosterKind? dropped = s.Payout?.Reward?.DroppedBooster;
            foreach ((BoosterKind kind, int count) in new[]
            {
                (BoosterKind.ExtraSlot, grant?.ExtraSlot ?? 0), (BoosterKind.Shuffle, grant?.Shuffle ?? 0),
                (BoosterKind.Return, grant?.Return ?? 0), (BoosterKind.BloomBurst, grant?.BloomBurst ?? 0),
            })
            {
                int all = count + (dropped == kind ? 1 : 0);
                if (all > 0)
                {
                    yield return (kind, all);
                }
            }
        }

        private static void Go(IPainter p, ILevelEnd s, Box box, float since)
        {
            p.PushAlpha(Kit.Ease((since - 0.25f) / 0.25f));
            Kit.PrimaryButton(p, box, s.NextLabel, s.Next, T.ButtonLarge, breathe: since > HeroAt + 2.6f);
            p.PopAlpha();
        }

        /// <summary>No button: a tap anywhere goes on, with a quiet breathing <paramref name="line"/> saying so.</summary>
        private static void TapAnywhere(IPainter p, ILevelEnd s, float cy, float since, bool line)
        {
            p.Hit(Screen(p), () =>
            {
                if (since >= TapAt)
                {
                    s.Next();
                }
            });
            if (line && since > 1.3f)
            {
                p.PushAlpha(Kit.Ease((since - 1.3f) / 0.3f) * (0.88f + (0.12f * (float)Math.Cos((since - 1.3f) * 2.6f))));
                p.Text(PlaytestText.T("explainer.tap"), p.Width / 2f, cy, T.ButtonSecondary, Rgba.White, p.Width * 0.8f, 1.15f, Navy);
                p.PopAlpha();
            }
        }
    }
}
