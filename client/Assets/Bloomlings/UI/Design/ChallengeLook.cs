using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Lucky Catch's page: the header (info, his logo, close, the bar with its three chests, the time left), the scene (<see cref="Scene"/>, the video's box; a
    /// phone taller than it has the sky and the tree over it, <see cref="Sky"/>), and the cream panel with the title, three cards and the line under them.
    /// </summary>
    public sealed record LuckyCatchRegions(Box Screen, Box Safe, float V, float S, Box Info, Box Close, Box Logo, Box Timer, Box Count, Box Bar, Box Scene, Box Sky, Box Panel, Box Title,
        IReadOnlyList<ChallengeCard> Cards, Box Foot);

    /// <summary>A challenge's card on Lucky Catch: the picture, the words, its own little bar, the fish it brings and the button.</summary>
    public sealed record ChallengeCard(Box Card, Box Icon, Box Text, Box Bar, Box Prize, Box Button);

    /// <summary>
    /// Movie Night's page: the header, the scene, the film strip with the four things and the chest (<see cref="Strip"/>), and the panel with the thing to
    /// get, how many are claimed, and the list.
    /// </summary>
    public sealed record MovieNightRegions(Box Screen, Box Safe, float V, float S, Box Info, Box Close, Box Logo, Box Timer, Box Scene, Box Strip, IReadOnlyList<Box> Things, Box Chest, Box Panel, Box Title,
        Box Counter, Box Line, IReadOnlyList<ChallengeRow> Rows);

    /// <summary>A challenge's row on Movie Night: the picture, the words, its bar, and the mark of a claimed one.</summary>
    public sealed record ChallengeRow(Box Row, Box Icon, Box Text, Box Bar, Box Mark);

    /// <summary>
    /// The two challenge pages (the owner's mockups, pictures and videos of 2026-12-29), engine-free: where everything is, and the moments of what they
    /// show. Sizes in reference units, <c>V</c> pixels each: 1080 across, and smaller on a screen shorter than <see cref="Tall"/>; what goes across the page
    /// has <c>S</c> pixels a unit. A tablet has the scene's own sides mirrored beside it.
    /// </summary>
    public static class ChallengeLook
    {
        /// <summary>The page's width, and the height it needs at full size.</summary>
        public const float Wide = 1080f, Tall = 2300f;

        /// <summary>The header's sizes, as the other mini-games': the margins, the round buttons, the logo (his pictures' proportion), the bar and the time left.</summary>
        public const float HeaderSide = 24f, HeaderTop = 10f, ButtonSize = 112f, LogoAspect = 1100f / 250f, LogoWidth = 700f, BarSide = 14f, BarHeight = 168f, TimerWidth = 210f, PillHeight = 58f;

        /// <summary>The scene's height at the page's width (his videos' proportion).</summary>
        public const float SceneHeight = Wide * ChallengeReelData.Height / ChallengeReelData.Width;

        /// <summary>The sky's picture over Lucky Catch's scene, in the video's pixels: its rows over the scene, and those hanging down over its edge.</summary>
        public const float SkyRows = 320f, SkyOver = 120f;

        /// <summary>What lies under a scene (<c>Decor/luckycatch-foot.jpg</c>, <c>movienight-foot.jpg</c>), the video's pixels high.</summary>
        public const float FootRows = 880f;

        /// <summary>Where a chest on the way opens: over the pond beside Twig.</summary>
        public static Box ChestPlace(LuckyCatchRegions r)
        {
            float side = 360f * r.V, x = r.Scene.CenterX + (0.215f * r.Scene.Width);
            return Box.FromCenter(x, ((r.Timer.Bottom + r.Panel.Top) / 2f) + (120f * r.V), side, side);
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

        /// <summary>Lucky Catch's page. The float stays over the panel, the caught fish hangs right under the bar it flies to.</summary>
        public static LuckyCatchRegions LuckyCatch(Box screen, Box safe)
        {
            float v = Unit(screen), s = Across(screen, v), cx = screen.CenterX, half = Wide * s / 2f, top = safe.Top + (HeaderTop * s), side = HeaderSide * s, button = ButtonSize * s;
            float left = Math.Max(safe.Left, cx - half), right = Math.Min(safe.Right, cx + half);
            var info = new Box(left + side, top, left + side + button, top + button);
            var close = new Box(right - side - button, top, right - side, top + button);
            float logoW = LogoWidth * s, logoH = logoW / LogoAspect;
            var logo = new Box(cx - (logoW / 2f), top - (2f * s), cx + (logoW / 2f), top - (2f * s) + logoH);
            float barTop = logo.Bottom + (6f * v) + (ProgressBarLook.PlaqueRise * BarHeight * s);
            var count = new Box(left + (BarSide * s), barTop, left + (BarSide * s) + (150f * s), barTop + (BarHeight * s));
            var bar = new Box(count.Left + (74f * s), barTop, right - (BarSide * s), barTop + (BarHeight * s));
            Box timer = Box.FromCenter(cx, bar.Bottom + (2f * s) + (PillHeight * s / 2f), TimerWidth * s, PillHeight * s);

            // The panel's own height, then the scene as high as its fish (row 188 of the video) under the bar allows, so that as much of the pond as can be shows over the
            // panel: the float (row 905) whole wherever there is room.
            float foot = Math.Max(safe.Bottom, screen.Bottom - (64f * v)) - (18f * v), panelTop = foot - (PanelRoom * v), row = SceneHeight * s / ChallengeReelData.Height;
            float sceneTop = Math.Min(bar.Bottom + (14f * v) - (186f * row), Math.Max(panelTop - (18f * v) - (905f * row), panelTop + (340f * v) - (SceneHeight * s)));
            sceneTop = Math.Max(sceneTop, panelTop + (40f * v) - (SceneHeight * s));
            Box scene = SceneAt(cx, sceneTop, s);
            float k = scene.Width / ChallengeReelData.Width;
            var sky = new Box(scene.Left, scene.Top - (SkyRows * k), scene.Right, scene.Top + (SkyOver * k));
            var panel = new Box(screen.Left - (22f * v), panelTop, screen.Right + (22f * v), screen.Bottom + (70f * v));
            var title = new Box(cx - half + (60f * v), panelTop + (20f * v), cx + half - (60f * v), panelTop + (104f * v));
            float gap = 16f * v, margin = 22f * v, w = ((2f * half) - (2f * margin) - (2f * gap)) / 3f, cardTop = title.Bottom + (4f * v), cardBottom = foot - (64f * v);
            var cards = new ChallengeCard[LuckyCatchGame.Offers];
            for (int i = 0; i < cards.Length; i++)
            {
                float x = cx - half + margin + (i * (w + gap)), mid = x + (w / 2f), h = cardBottom - cardTop;
                var card = new Box(x, cardTop, x + w, cardBottom);
                float buttonH = 104f * v, barH = 46f * v, prizeH = 70f * v, y = card.Bottom - (20f * v);
                Box push = new Box(x + (14f * v), y - buttonH, x + w - (14f * v), y);
                Box own = new Box(x + (22f * v), push.Top - (14f * v) - barH, x + w - (22f * v), push.Top - (14f * v));
                Box prize = Box.FromCenter(mid, own.Top - (12f * v) - (prizeH / 2f), 190f * v, prizeH);
                Box text = new Box(x + (14f * v), prize.Top - (12f * v) - (118f * v), x + w - (14f * v), prize.Top - (12f * v));
                float icon = Math.Min(190f * v, text.Top - card.Top - (18f * v));
                cards[i] = new ChallengeCard(card, Box.FromCenter(mid, card.Top + (12f * v) + (icon / 2f), icon, icon), text, own, prize, push);
            }

            return new LuckyCatchRegions(screen, safe, v, s, info, close, logo, timer, count, bar, scene, sky, panel, title, cards, new Box(title.Left, cardBottom + (10f * v), title.Right, foot));
        }

        /// <summary>How much of the page Lucky Catch's panel takes.</summary>
        private const float PanelRoom = 784f;

        /// <summary>The film strip's picture (<c>Decor/movienight-strip.png</c>): its size, its four frames and the chest's place on it.</summary>
        public const float StripWidth = 1000f, StripHeight = 204f;

        private static readonly Box ChestOnStrip = new Box(764f, -6f, 972f, 196f);

        /// <summary>From one row to the next on a short screen, and the panel's height on the others: the rows a good deal higher than a finger, their bars with them (the owner's word of 2026-12-29).</summary>
        private const float RowPitch = 146f, ListRoom = 850f;

        /// <summary>How much of the garden stands over the strip: the popcorn whole, the cups but for their feet; a tall screen shows them whole.</summary>
        private const float GardenRoom = 1318f;

        /// <summary>Movie Night's page: the strip under the popcorn and the cups, the panel under the strip.</summary>
        public static MovieNightRegions MovieNight(Box screen, Box safe)
        {
            float v = Unit(screen), s = Across(screen, v), cx = screen.CenterX, half = Wide * s / 2f, top = safe.Top + (HeaderTop * s), side = HeaderSide * s, button = ButtonSize * s;
            float left = Math.Max(safe.Left, cx - half), right = Math.Min(safe.Right, cx + half);
            var info = new Box(left + side, top, left + side + button, top + button);
            var close = new Box(right - side - button, top, right - side, top + button);
            float logoW = LogoWidth * s, logoH = logoW / LogoAspect;
            var logo = new Box(cx - (logoW / 2f), top - (2f * s), cx + (logoW / 2f), top - (2f * s) + logoH);

            // The time left stands at the right under the title's end, off the numbers on the heroes' screen; on a short screen the panel does without its second line, so that its rows keep their height.
            bool low = s > 1.05f * v;
            Box timer = Box.FromCenter(close.Right - (TimerWidth * s / 2f), logo.Bottom + (PillHeight * s * 0.56f), TimerWidth * s, PillHeight * s);

            float foot = Math.Max(safe.Bottom, screen.Bottom - (64f * v)) - (16f * v);
            float stripW = 1036f * s, stripH = stripW * StripHeight / StripWidth, k = stripW / StripWidth;
            float room = low ? (126f * v) + (4f * RowPitch * s) : ListRoom * v, panelTop = foot - room, stripTop = panelTop + (30f * v) - stripH;
            // On a short screen the garden goes further under the strip rather than its countdown (row 285 of the video on) behind the title.
            float sceneTop = Math.Min(screen.Top, Math.Max(stripTop - (GardenRoom * s), logo.Bottom - (285f * SceneHeight * s / ChallengeReelData.Height)));
            var strip = new Box(cx - (stripW / 2f), stripTop, cx + (stripW / 2f), stripTop + stripH);
            var things = new Box[MovieNightGame.Things];
            for (int i = 0; i < things.Length; i++)
            {
                things[i] = new Box(strip.Left + ((44f + (i * 164f)) * k), strip.Top + (35f * k), strip.Left + ((196f + (i * 164f)) * k), strip.Top + (166f * k));
            }

            var chest = new Box(strip.Left + (ChestOnStrip.Left * k), strip.Top + (ChestOnStrip.Top * k), strip.Left + (ChestOnStrip.Right * k), strip.Top + (ChestOnStrip.Bottom * k));
            var panel = new Box(screen.Left - (22f * v), panelTop, screen.Right + (22f * v), screen.Bottom + (70f * v));
            var title = new Box(cx - half + (56f * v), panelTop + (34f * v), cx + half - (240f * v), panelTop + (112f * v));
            Box counter = new Box(cx + half - (216f * v), title.CenterY - (38f * v), cx + half - (52f * v), title.CenterY + (38f * v));
            var line = new Box(title.Left, title.Bottom - (4f * v), cx + half - (56f * v), low ? title.Bottom - (4f * v) : title.Bottom + (42f * v));
            float rowsTop = line.Bottom + (8f * v), gap = 12f * v, h = Math.Min(190f * v, (foot - rowsTop - (3f * gap)) / MovieNightGame.PerThing), margin = 36f * v;
            var rows = new ChallengeRow[MovieNightGame.PerThing];
            for (int i = 0; i < rows.Length; i++)
            {
                float y = rowsTop + (i * (h + gap));
                var row = new Box(cx - half + margin, y, cx + half - margin, y + h);
                float icon = h * 0.82f, textLeft = row.Left + (30f * v) + icon + (22f * v), textRight = row.Right - (34f * v);
                rows[i] = new ChallengeRow(row, Box.FromCenter(row.Left + (22f * v) + (icon / 2f), row.CenterY, icon, icon), new Box(textLeft, row.Top + (h * 0.10f), textRight, row.Top + (h * 0.48f)),
                    new Box(textLeft, row.Top + (h * 0.51f), textRight, row.Top + (h * 0.87f)), Box.FromCenter(row.Right - (82f * v), row.CenterY, 104f * v, 104f * v));
            }

            return new MovieNightRegions(screen, safe, v, s, info, close, logo, timer, SceneAt(cx, sceneTop, s), strip, things, chest, panel, title, counter, line, rows);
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
