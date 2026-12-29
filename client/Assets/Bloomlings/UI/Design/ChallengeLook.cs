using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Lucky Catch's page: the header (<see cref="Hat"/>, the picture across the whole screen with the time's tab under it; on it info, his logo, close and the bar with its three
    /// chests in a cream field), the scene in the window under it (<see cref="Scene"/>, the video's box, its top always behind the header), and the panel of the same material
    /// (<see cref="Plate"/>, the picture; <see cref="Panel"/>, from its edge down) with the title, three cards and the line under them.
    /// </summary>
    public sealed record LuckyCatchRegions(Box Screen, Box Safe, float V, float S, Box Hat, float HatEdge, Box Info, Box Close, Box Logo, Box Field, Box Bar, Box Count, Box Timer, Box Scene, Box Plate, Box Panel, Box Title,
        IReadOnlyList<ChallengeCard> Cards, Box Foot);

    /// <summary>A challenge's card on Lucky Catch: the picture, the words, its own little bar, the fish it brings and the button.</summary>
    public sealed record ChallengeCard(Box Card, Box Icon, Box Text, Box Bar, Box Prize, Box Button);

    /// <summary>
    /// Movie Night's page, made as Lucky Catch's: the header with the film strip, the four things and the chest on it (<see cref="Strip"/>), the scene in the window under it, and the
    /// panel with the thing to get, how many are claimed, and the list.
    /// </summary>
    public sealed record MovieNightRegions(Box Screen, Box Safe, float V, float S, Box Hat, float HatEdge, Box Info, Box Close, Box Logo, Box Strip, IReadOnlyList<Box> Things, Box Chest, Box Timer, Box Scene, Box Plate, Box Panel,
        Box Title, Box Counter, IReadOnlyList<ChallengeRow> Rows);

    /// <summary>A challenge's row on Movie Night: the picture, the words, its bar, and the mark of a claimed one.</summary>
    public sealed record ChallengeRow(Box Row, Box Icon, Box Text, Box Bar, Box Mark);

    /// <summary>
    /// The two challenge pages (the owner's mockups, pictures and videos of 2026-12-29), engine-free: where everything is, and the moments of what they
    /// show. Sizes in reference units, <c>V</c> pixels each: 1080 across, and smaller on a screen shorter than <see cref="Tall"/>; what goes across the page
    /// has <c>S</c> pixels a unit. A header and a panel of one material (the owner's word of 2026-12-29) leave a window between them, about as high as wide: his videos (3:4) fill it on
    /// every phone, a little of their top behind the header and of their foot behind the panel. A tablet has the scene's own sides mirrored beside it.
    /// </summary>
    public static class ChallengeLook
    {
        /// <summary>The page's width, and the height it needs at full size.</summary>
        public const float Wide = 1080f, Tall = 2300f;

        /// <summary>The header's sizes: the margins, the round buttons, the logo (his pictures' proportion), the cream field with the bar in it, the time left.</summary>
        public const float HeaderSide = 24f, ButtonSize = 108f, LogoAspect = 1100f / 250f, LogoWidth = 640f, FieldHeight = 196f, BarHeight = 132f, TimerWidth = 214f, PillHeight = 58f;

        /// <summary>
        /// The plates' pictures (tools/challenges/plates.py), as wide as the screen: the header's size and its lower edge in it, the panel's size and its upper edge; how deep their
        /// outline, band and gold line are; and the header's tab for the time left, under its edge.
        /// </summary>
        public const float HatHeight = 860f, HatEdgeAt = 760f, PlateHeight = 1290f, PlateEdgeAt = 34f, RimDeep = 42f, TabDeep = 64f;

        /// <summary>The scene's height at the page's width (his videos' proportion).</summary>
        public const float SceneHeight = Wide * ChallengeReelData.Height / ChallengeReelData.Width;

        /// <summary>What lies under a scene (<c>Decor/luckycatch-foot.jpg</c>, <c>movienight-foot.jpg</c>), the video's pixels high.</summary>
        public const float FootRows = 880f;

        /// <summary>Where a chest on the way opens: over the pond beside Twig.</summary>
        public static Box ChestPlace(LuckyCatchRegions r)
        {
            float side = 360f * r.V, x = r.Scene.CenterX + (0.215f * r.Scene.Width);
            return Box.FromCenter(x, ((r.HatEdge + r.Panel.Top) / 2f) + (110f * r.V), side, side);
        }

        /// <summary>The scene's box with its top at <paramref name="top"/>.</summary>
        private static Box SceneAt(float cx, float top, float v) => new Box(cx - (Wide * v / 2f), top, cx + (Wide * v / 2f), top + (SceneHeight * v));

        /// <summary>A point of the video's frame on the page.</summary>
        public static (float X, float Y) At(Box scene, float x, float y) =>
            (scene.Left + (x / ChallengeReelData.Width * scene.Width), scene.Top + (y / ChallengeReelData.Height * scene.Height));

        /// <summary>A box of the video's frame on the page.</summary>
        public static Box At(Box scene, Box box)
        {
            (float x0, float y0) = At(scene, box.Left, box.Top);
            (float x1, float y1) = At(scene, box.Right, box.Bottom);
            return new Box(x0, y0, x1, y1);
        }

        private static float Unit(Box screen) => Math.Min(screen.Width / Wide, screen.Height / Tall);

        /// <summary>The unit across the page (<c>S</c>): on a short screen the scene, the header and the cards stay as wide as the screen while the panel's rows get lower.</summary>
        private static float Across(Box screen, float v) => Math.Min(screen.Width / Wide, 1.22f * v);

        /// <summary>The header's row: info, the logo, close; and the space over them.</summary>
        private static (Box Info, Box Logo, Box Close) Row(Box safe, float cx, float left, float right, float s)
        {
            float w = LogoWidth * s, h = w / LogoAspect, top = safe.Top, y = top + (h / 2f), side = HeaderSide * s, half = ButtonSize * s / 2f;
            return (Box.FromCenter(left + side + half, y, 2f * half, 2f * half), Box.FromCenter(cx, y, w, h), Box.FromCenter(right - side - half, y, 2f * half, 2f * half));
        }

        /// <summary>The header's picture with its lower edge at <paramref name="edge"/>, the panel's with its upper one there, and the place of the time left in the header's tab.</summary>
        private static Box HatOf(Box screen, float edge)
        {
            float k = screen.Width / Wide;
            return new Box(screen.Left, edge - (HatEdgeAt * k), screen.Right, edge + ((HatHeight - HatEdgeAt) * k));
        }

        private static Box PlateOf(Box screen, float edge)
        {
            float k = screen.Width / Wide;
            return new Box(screen.Left, edge - (PlateEdgeAt * k), screen.Right, edge + ((PlateHeight - PlateEdgeAt) * k));
        }

        private static Box TimerOf(Box screen, float edge)
        {
            float k = screen.Width / Wide;
            return Box.FromCenter(screen.CenterX, edge - (7f * k), TimerWidth * k, PillHeight * k);
        }

        /// <summary>How much of the page Lucky Catch's panel takes from its edge down to what is last on it.</summary>
        private const float PanelRoom = 816f;

        /// <summary>
        /// Lucky Catch's page. The header and the panel take what they need, the window between them shows the rest: the scene hangs so that the caught fish (row 188 of the video)
        /// is right under the header; on a tall phone the float (row 905) and the water round it are whole over the panel.
        /// </summary>
        public static LuckyCatchRegions LuckyCatch(Box screen, Box safe)
        {
            float v = Unit(screen), s = Across(screen, v), k = screen.Width / Wide, cx = screen.CenterX, half = Wide * s / 2f, left = Math.Max(safe.Left, cx - half), right = Math.Min(safe.Right, cx + half);
            (Box info, Box logo, Box close) = Row(safe, cx, left, right, s);
            var field = new Box(left + (28f * s), logo.Bottom - (20f * s), right - (28f * s), logo.Bottom + ((FieldHeight - 20f) * s));
            float barTop = field.Top + (22f * s), edge = field.Bottom + ((RimDeep + 6f) * k);
            var bar = new Box(field.Left + (112f * s), barTop, field.Right - (18f * s), barTop + (BarHeight * s));
            Box count = Box.FromCenter(field.Left + (88f * s), field.Bottom - (32f * s), 126f * s, 45f * s);

            float foot = Math.Max(safe.Bottom, screen.Bottom - (64f * v)) - (14f * v), panelTop = foot - (PanelRoom * v), row = SceneHeight * s / ChallengeReelData.Height;
            float sceneTop = Math.Min(edge + (6f * s) - (186f * row), Math.Max(panelTop - (31f * v) - (905f * row), panelTop + (340f * v) - (SceneHeight * s)));
            Box scene = SceneAt(cx, Math.Max(sceneTop, panelTop + (60f * k) - (SceneHeight * s)), s);
            var panel = new Box(screen.Left, panelTop, screen.Right, screen.Bottom);
            var title = new Box(cx - (330f * v), panelTop + (RimDeep * k) + (16f * v), cx + (330f * v), panelTop + (RimDeep * k) + (94f * v));
            float gap = 18f * v, margin = 26f * v, w = ((2f * half) - (2f * margin) - (2f * gap)) / 3f, cardTop = title.Bottom + (20f * v), cardBottom = foot - (62f * v);
            var cards = new ChallengeCard[LuckyCatchGame.Offers];
            for (int i = 0; i < cards.Length; i++)
            {
                float x = cx - half + margin + (i * (w + gap)), mid = x + (w / 2f);
                var card = new Box(x, cardTop, x + w, cardBottom);
                float buttonH = 104f * v, barH = 46f * v, prizeH = 68f * v, y = card.Bottom - (24f * v);
                Box push = new Box(x + (18f * v), y - buttonH, x + w - (18f * v), y);
                Box own = new Box(x + (24f * v), push.Top - (12f * v) - barH, x + w - (24f * v), push.Top - (12f * v));
                Box prize = Box.FromCenter(mid, own.Top - (10f * v) - (prizeH / 2f), 190f * v, prizeH);
                Box text = new Box(x + (16f * v), prize.Top - (10f * v) - (116f * v), x + w - (16f * v), prize.Top - (10f * v));
                float icon = Math.Min(190f * v, text.Top - card.Top - (20f * v));
                cards[i] = new ChallengeCard(card, Box.FromCenter(mid, card.Top + (16f * v) + (icon / 2f), icon, icon), text, own, prize, push);
            }

            return new LuckyCatchRegions(screen, safe, v, s, HatOf(screen, edge), edge, info, close, logo, field, bar, count, TimerOf(screen, edge), scene, PlateOf(screen, panelTop), panel, title, cards,
                new Box(cx - half + (60f * v), cardBottom + (10f * v), cx + half - (60f * v), foot));
        }

        /// <summary>The film strip's picture (<c>Decor/movienight-strip.png</c>): its size, its four frames and the chest's place on it.</summary>
        public const float StripWidth = 1000f, StripHeight = 204f;

        private static readonly Box ChestOnStrip = new Box(764f, -6f, 972f, 196f);

        /// <summary>From one row to the next on a short screen, and the panel's height on the others: rows a good deal higher than a finger, their bars with them (the owner's words of 2026-12-29).</summary>
        private const float RowPitch = 134f, ListRoom = 812f;

        /// <summary>The video's row that stands right under Movie Night's header (the top of the heroes' screen), and the lowest it may be: over the countdown's figures.</summary>
        private const float ScreenRow = 226f, FiguresRow = 230f;

        /// <summary>Movie Night's page: the strip on the header, the heroes' screen right under it, the popcorn and the cups whole over the panel where there is room.</summary>
        public static MovieNightRegions MovieNight(Box screen, Box safe)
        {
            float v = Unit(screen), s = Across(screen, v), k = screen.Width / Wide, cx = screen.CenterX, half = Wide * s / 2f, left = Math.Max(safe.Left, cx - half), right = Math.Min(safe.Right, cx + half);
            (Box info, Box logo, Box close) = Row(safe, cx, left, right, s);
            float stripW = 984f * s, stripH = stripW * StripHeight / StripWidth, q = stripW / StripWidth, stripTop = logo.Bottom - (16f * s), edge = stripTop + stripH + ((RimDeep + 8f) * k);
            var strip = new Box(cx - (stripW / 2f), stripTop, cx + (stripW / 2f), stripTop + stripH);
            var things = new Box[MovieNightGame.Things];
            for (int i = 0; i < things.Length; i++)
            {
                things[i] = new Box(strip.Left + ((44f + (i * 164f)) * q), strip.Top + (35f * q), strip.Left + ((196f + (i * 164f)) * q), strip.Top + (166f * q));
            }

            var chest = new Box(strip.Left + (ChestOnStrip.Left * q), strip.Top + (ChestOnStrip.Top * q), strip.Left + (ChestOnStrip.Right * q), strip.Top + (ChestOnStrip.Bottom * q));

            float foot = Math.Max(safe.Bottom, screen.Bottom - (64f * v)) - (16f * v), row = SceneHeight * s / ChallengeReelData.Height;
            float room = s > 1.05f * v ? (RimDeep * k) + (128f * v) + (4f * RowPitch * s) : ListRoom * v, panelTop = foot - room;
            float sceneTop = Math.Max(Math.Min(edge - (ScreenRow * row), panelTop - (1050f * row)), Math.Max(edge - (Math.Min(FiguresRow, 285f - (0.95f * TabDeep * k / row)) * row), panelTop + (60f * k) - (SceneHeight * s)));
            var panel = new Box(screen.Left, panelTop, screen.Right, screen.Bottom);
            var title = new Box(cx - half + (52f * v), panelTop + (RimDeep * k) + (8f * v), cx + half - (240f * v), panelTop + (RimDeep * k) + (80f * v));
            Box counter = new Box(cx + half - (212f * v), title.CenterY - (35f * v), cx + half - (48f * v), title.CenterY + (35f * v));
            float rowsTop = title.Bottom + (15f * v), gap = 14f * v, h = Math.Min(190f * v, (foot - rowsTop - (3f * gap)) / MovieNightGame.PerThing), margin = 30f * v;
            var rows = new ChallengeRow[MovieNightGame.PerThing];
            for (int i = 0; i < rows.Length; i++)
            {
                float y = rowsTop + (i * (h + gap));
                var line = new Box(cx - half + margin, y, cx + half - margin, y + h);
                float icon = h * 0.80f, textLeft = line.Left + (34f * v) + icon + (22f * v), textRight = line.Right - (38f * v);
                rows[i] = new ChallengeRow(line, Box.FromCenter(line.Left + (26f * v) + (icon / 2f), line.CenterY, icon, icon), new Box(textLeft, line.Top + (h * 0.11f), textRight, line.Top + (h * 0.48f)),
                    new Box(textLeft, line.Top + (h * 0.51f), textRight, line.Top + (h * 0.86f)), Box.FromCenter(line.Right - (86f * v), line.CenterY, 104f * v, 104f * v));
            }

            return new MovieNightRegions(screen, safe, v, s, HatOf(screen, edge), edge, info, close, logo, strip, things, chest, TimerOf(screen, edge), SceneAt(cx, sceneTop, s), PlateOf(screen, panelTop), panel, title, counter, rows);
        }

        // ---------------------------------------------------------------- the scenes

        /// <summary>How long one clip fades into another where the video has no way between them.</summary>
        public const float FadeSeconds = 0.3f;

        private static readonly ReelClip Calm = ChallengeReelData.LuckyCatch["Rest"], Bite = ChallengeReelData.LuckyCatch["Catch"], After = ChallengeReelData.LuckyCatch["After"];

        /// <summary>The frame of Twig's rest the catch goes on from (the ones after it only join the round up), and the one most like the end of what follows a catch.</summary>
        private const int CalmEnds = 48, CalmFrom = 46;

        /// <summary>How long Twig takes from wherever his rest is to the frame the catch begins with, so nothing fades or jumps.</summary>
        public const float RunUp = 0.3f;

        /// <summary>
        /// From a catch's beginning: the fish, off the hook, is gone in the scene and a light sets out from there; the light is in the bar; and Twig is fishing again. The
        /// owner's word of 2026-12-29: the fish simply vanishes, "some ray flies into the progress bar and fills it", and all of it about twice as fast as at first.
        /// </summary>
        public const float FishAt = RunUp + (55 / ChallengeReel.Fps), FlySeconds = 0.5f, LandAt = FishAt + FlySeconds, CalmAt = FishAt + (43 / ChallengeReel.Fps);

        /// <summary>How far Twig's rest is, in seconds, when it is <see cref="CalmAt"/>.</summary>
        public const float CalmPhase = CalmFrom / ChallengeReel.Fps;

        /// <summary>
        /// What Twig's scene shows <paramref name="t"/> seconds into a catch (negative: none is on), his rest having gone on for <paramref name="rest"/> seconds (at the
        /// catch's beginning, while one is on): the clip, and over it another one fading in.
        /// </summary>
        public static (ReelPose Pose, ReelPose? Over, float Alpha) Fishing(float t, float rest)
        {
            ReelPose calm = ChallengeReel.Loop(Calm, rest);
            if (t < 0f)
            {
                return (calm, null, 0f);
            }

            if (t < RunUp)
            {
                return (new ReelPose(Calm, (float)Math.Round(Motion.Mix(calm.Frame, CalmEnds, Motion.Smooth(t / RunUp)))), null, 0f);
            }

            if (t < FishAt)
            {
                return (ChallengeReel.Once(Bite, t - RunUp), null, 0f);
            }

            ReelPose after = ChallengeReel.Once(After, t - FishAt), again = ChallengeReel.Loop(Calm, t - CalmAt + CalmPhase);
            return t < CalmAt ? (after, null, 0f) : t < CalmAt + FadeSeconds ? (after, again, Motion.Smooth((t - CalmAt) / FadeSeconds)) : (again, null, 0f);
        }

        /// <summary>The light's head and the bits of its tail, each on the same way a little after the one before it.</summary>
        public const int LightBits = 34;

        private const float LightLag = 0.0068f;

        /// <summary>
        /// Bit <paramref name="i"/> of the light on its way from where the fish vanished to the end of the bar's fill: a dip down over the water and up into the bar, setting out at
        /// once and faster all the way, so it halts nowhere. Its size is a share of the head's; nothing of it before and after.
        /// </summary>
        public static (float X, float Y, float Size, float Alpha) Light(float t, int i, (float X, float Y) from, (float X, float Y) to)
        {
            float k = (t - FishAt - (i * LightLag)) / FlySeconds;
            if (k < 0f || k >= 1f)
            {
                return default;
            }

            float dx = to.X - from.X, dy = to.Y - from.Y, far = (float)Math.Sqrt((dx * dx) + (dy * dy)), way = k * (0.72f + (0.28f * k)), rest = 1f - way;
            float cx = from.X + (0.42f * dx), cy = Math.Max(from.Y, to.Y) + (0.24f * far), near = 1f - (i / (float)LightBits);
            return ((rest * rest * from.X) + (2f * rest * way * cx) + (way * way * to.X), (rest * rest * from.Y) + (2f * rest * way * cy) + (way * way * to.Y),
                Motion.Mix(0.16f, 1f, near) * Motion.Mix(0.6f, 1f, Motion.Span(t, FishAt, 0.12f)), near * near);
        }

        /// <summary>How bright it flares where the fish vanishes, and at the end of the fill as the light comes in and while the bar runs up.</summary>
        public static float Vanish(float t) => Motion.Bump(t, FishAt - 0.16f, 0.42f);

        public static float Fills(float t) => t < LandAt - 0.03f ? 0f : Math.Min(Motion.Span(t, LandAt - 0.03f, 0.06f), 1f - Motion.Smooth((t - LandAt - 0.2f) / 0.55f));

        /// <summary>How dark the scene is while a chest opens before it, <paramref name="t"/> seconds after it left the bar and until its stay ends.</summary>
        public static float Veil(float t, float stays) => t <= 0f || t >= stays ? 0f : 0.34f * Math.Min(Motion.Smooth(t / 0.3f), Motion.Smooth((stays - t) / 0.3f));

        /// <summary>From the light in the bar: the bar has filled up (<see cref="ProgressMotion"/>), so a chest it reached opens; and how long it is away.</summary>
        public const float ChestAt = LandAt + ProgressMotion.Seconds + 0.15f;

        /// <summary>How long a chest that opens by itself stays before the page, and when it is back on the bar.</summary>
        public static float ChestStays(int rewards) => ChestOpening.FetchedBackAt(rewards) + 1.1f;

        /// <summary>When the three new challenges come: with the bar running up, or once the chest is on its way back.</summary>
        public static float NewAt(int chestRewards) => chestRewards > 0 ? ChestAt + ChestStays(chestRewards) - 0.35f : LandAt + 0.25f;

        /// <summary>A card turning over to its next challenge: how wide it is, and whether the new one shows.</summary>
        public const float TurnSeconds = 0.42f, TurnGap = 0.09f;

        public static (float Wide, bool New) Turn(float t, int card)
        {
            float k = Motion.Span(t, card * TurnGap, TurnSeconds);
            return (Math.Max(0.02f, Math.Abs((float)Math.Cos(Math.PI * k))), k >= 0.5f);
        }

        /// <summary>When the last card has turned, so a challenge may be picked.</summary>
        public static float PickFrom(int chestRewards) => NewAt(chestRewards) + (TurnGap * 2f) + TurnSeconds;

        private static readonly ReelClip[] Rests = { ChallengeReelData.MovieNight["Rest0"], ChallengeReelData.MovieNight["Rest1"], ChallengeReelData.MovieNight["Rest2"], ChallengeReelData.MovieNight["Rest3"], ChallengeReelData.MovieNight["Rest4"] };

        private static readonly ReelClip[] Comes = { ChallengeReelData.MovieNight["Popcorn"], ChallengeReelData.MovieNight["Drinks"], ChallengeReelData.MovieNight["Reel"], ChallengeReelData.MovieNight["Tickets"] };

        /// <summary>The rests' pace, frames a second: the first (its frames doubled) and the one by the running projector are short, so they go slowly.</summary>
        private static readonly float[] RestFps = { 17f, 20f, 21f, 15f, 24f };

        /// <summary>
        /// From a thing's last claim: the row's mark and the strip's frame first, while the heroes come from wherever their rest is to its last frame; then the
        /// scene plays the thing's coming, which goes on from there.
        /// </summary>
        public const float ThingAt = 0.5f;

        /// <summary>How long thing <paramref name="thing"/> takes to come, from <see cref="ThingAt"/>.</summary>
        public static float ComesFor(int thing) => ChallengeReel.Seconds(Comes[thing]);

        /// <summary>When the next list comes, from the last claim: the thing is there.</summary>
        public static float NextListAt(int thing) => ThingAt + ComesFor(thing) - 0.25f;

        /// <summary>
        /// What the film's scene shows with <paramref name="got"/> things there, <paramref name="t"/> seconds after the last one was claimed (negative:
        /// long ago), the heroes' rest having gone on for <paramref name="rest"/> seconds (at that claim, while <paramref name="t"/> counts).
        /// </summary>
        public static ReelPose Film(int got, float t, float rest)
        {
            if (got <= 0 || t < 0f)
            {
                return ChallengeReel.Sway(Rests[got], rest, RestFps[got]);
            }

            float k = t - ThingAt;
            if (k < 0f)
            {
                ReelPose held = ChallengeReel.Sway(Rests[got - 1], rest, RestFps[got - 1]);
                return new ReelPose(held.Clip, (float)Math.Round(Motion.Mix(held.Frame, held.Clip.Count - 1, Motion.Smooth(t / ThingAt))));
            }

            float end = ComesFor(got - 1);
            if (k < end)
            {
                return ChallengeReel.Once(Comes[got - 1], k);
            }

            // The film: the heroes look round once and turn to the screen, then they watch.
            if (got == MovieNightGame.Things)
            {
                float on = k - end, look = Rests[got].Count / RestFps[got];
                return new ReelPose(Rests[got], on < look ? (float)Math.Floor(on * RestFps[got]) : Rests[got].Count - 1 - Watch(on - look));
            }

            return ChallengeReel.Sway(Rests[got], k - end, RestFps[got]);
        }

        /// <summary>The heroes watching: the last few frames, back and forth slowly.</summary>
        private static float Watch(float t) => (1f - (float)Math.Cos(t * 1.3f)) * 5f;

        /// <summary>From the last claim of all: the countdown's 2, its 1, and the end of it, when the chest leaves the strip.</summary>
        public static readonly float TwoAt = ThingAt + ComesFor((int)MovieThing.Tickets) + 0.65f, OneAt = TwoAt + 0.7f, StartAt = OneAt + 0.7f;

        /// <summary>The screen's middle in the video's frame (<c>Decor/movienight-count-2.png</c>, <c>-1.png</c>).</summary>
        public static readonly Box CountBox = new Box(438f, 245f, 588f, 415f);

        /// <summary>How much of the countdown's 2 and of its 1 shows, and the flash as the film starts.</summary>
        public static (float Two, float One, float Flash) Countdown(float t) =>
            (Motion.Span(t, TwoAt, 0.08f), Motion.Span(t, OneAt, 0.08f), t < StartAt ? 0f : Motion.Bump(t, StartAt - 0.12f, 0.7f));

        /// <summary>
        /// A done challenge's Claim, as big as its whole row (the owner's word of 2026-12-29), <paramref name="t"/> seconds after its bar was full: how big it is and how much of it
        /// shows; the row stands behind it until it is all there.
        /// </summary>
        public static (float Size, float Alpha) ClaimIn(float t) => (Motion.Mix(0.82f, 1f, Motion.Back(t / ClaimSeconds)), Motion.Span(t, 0f, 0.1f));

        public const float ClaimSeconds = 0.3f;

        /// <summary>The Claim tapped: it turns over about its middle line and its back is the light green row; the mark pops up on that (<see cref="MarkFrom"/>).</summary>
        public static (float Tall, bool Row) ClaimOut(float t)
        {
            float k = Motion.Span(t, 0f, 0.32f);
            return (Math.Max(0.02f, Math.Abs((float)Math.Cos(Math.PI * k))), k >= 0.5f);
        }

        public const float MarkFrom = 0.2f, MarkSeconds = 0.36f;

        /// <summary>When the last row of the next list has turned over, so it takes a Claim.</summary>
        public static float ClaimFrom(int thing) => NextListAt(thing) + (TurnGap * (MovieNightGame.PerThing - 1)) + TurnSeconds;
    }
}
