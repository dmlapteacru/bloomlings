using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Balloon Battle's page (<see cref="BalloonBattleLook.Page"/>): the red back, the title plank with the time left under it and the
    /// blue (i) at the top; the field the five balloons fly in, each place its slot; the streak's four multipliers and "Level N" at
    /// the foot.
    /// </summary>
    public sealed record BalloonRegions(Box Screen, Box Safe, float Unit, Box Back, Box Logo, Box Timer, Box Info, Box Field, Box Streak,
        Box Play, Box[] Slots);

    /// <summary>
    /// Balloon Battle (the owner's BalloonBattle_Assets.zip and mockup of 2026-12-21: "by the principle of the snail race, only the
    /// players fly up on balloons; when the player comes in, the data updates and the balloons change places by the player's place;
    /// slow everything down, then whoosh, they all fly up fast, swap places, and the chests swap and are dealt again"), engine-free:
    /// the page's layout in units of his 1038-wide mockup, each balloon's parts, and the entry: the page opens on the standings the
    /// player saw last, on the meadow; everything slows almost to a stop and dips (<see cref="SlowAt"/>), then the whole race shoots
    /// up into the sky (the meadow falling away under it, the clouds rushing past) while the balloons swap into their new places,
    /// a gainer rising past the others, the numbers counting up and the chests flying to their new holders
    /// (<see cref="WhooshAt"/> to <see cref="SettleAt"/>), and they settle with a small overshoot and bob again.
    /// </summary>
    public static class BalloonBattleLook
    {
        /// <summary>The mockup's width: the page's unit is the screen's width over it.</summary>
        public const float MockWidth = 1038f;

        /// <summary>The balloon pictures' aspect (383 × 484, one shared box).</summary>
        public const float BalloonAspect = 383f / 484f;

        /// <summary>A balloon's width (units).</summary>
        public const float BalloonWidth = 300f;

        /// <summary>
        /// Each place's balloon centre in the field (shares of its width and height), as the mockup has them: the first at the top in
        /// the middle, the second at the left and the third at the right under it, the fourth and fifth lower down.
        /// </summary>
        public static readonly (float X, float Y)[] SlotShares =
        {
            (0.497f, 0.17f), (0.232f, 0.42f), (0.742f, 0.47f), (0.338f, 0.79f), (0.632f, 0.83f),
        };

        public const float HeaderTop = 14f, ButtonSize = 108f, ButtonEdge = 28f, LogoWidth = 640f, TimerWidth = 250f, TimerHeight = 62f,
            TimerOverlap = 22f, StreakWidth = 690f, StreakHeight = 94f, PlayWidth = 560f, PlayHeight = 124f, FootGap = 26f, FootBottom = 24f;

        /// <summary>The page on <paramref name="screen"/> with its <paramref name="safe"/> area.</summary>
        public static BalloonRegions Page(Box screen, Box safe, float unit)
        {
            float u = unit;
            float top = safe.Top + (HeaderTop * u);
            float logoH = LogoWidth * u * 260f / 1024f;
            var logo = Box.FromCenter(safe.CenterX, top + (logoH / 2f), LogoWidth * u, logoH);
            var timer = Box.FromCenter(safe.CenterX, logo.Bottom - (TimerOverlap * u) + (TimerHeight * u / 2f), TimerWidth * u, TimerHeight * u);
            float button = ButtonSize * u, edge = ButtonEdge * u;
            var back = new Box(safe.Left + edge, top + (10f * u), safe.Left + edge + button, top + (10f * u) + button);
            var info = new Box(safe.Right - edge - button, back.Top, safe.Right - edge, back.Bottom);
            var play = Box.FromCenter(safe.CenterX, safe.Bottom - (FootBottom * u) - (PlayHeight * u / 2f), PlayWidth * u, PlayHeight * u);
            var streak = Box.FromCenter(safe.CenterX, play.Top - (FootGap * u) - (StreakHeight * u / 2f), StreakWidth * u, StreakHeight * u);
            var field = new Box(screen.Left, timer.Bottom + (6f * u), screen.Right, streak.Top - (12f * u));
            var slots = new Box[SlotShares.Length];
            float w = BalloonWidth * u, h = w / BalloonAspect;
            for (int i = 0; i < slots.Length; i++)
            {
                float cx = field.Left + (field.Width * SlotShares[i].X);
                float cy = field.Top + (h / 2f) + ((field.Height - h) * SlotShares[i].Y / 0.83f);
                cy = Math.Min(cy, field.Bottom - (h / 2f));
                slots[i] = Box.FromCenter(cx, cy, w, h);
            }

            return new BalloonRegions(screen, safe, u, back, logo, timer, info, field, streak, play, slots);
        }

        // ---- A balloon's parts (shares of its box, measured on his pictures) ------------------------------------------------------

        /// <summary>The score on the envelope: its centre and its letters' height.</summary>
        public static (float X, float Y, float Height) Number(Box balloon) => (balloon.CenterX, balloon.Top + (balloon.Height * 0.3f), balloon.Height * 0.2f);

        /// <summary>The face in its cream ring over the basket's top (the mockup's portrait).</summary>
        public static Box Face(Box balloon) => Box.FromCenter(balloon.CenterX, balloon.Top + (balloon.Height * 0.735f), balloon.Width * 0.44f, balloon.Width * 0.44f);

        /// <summary>The place's medal at the basket's left.</summary>
        public static Box Medal(Box balloon) => Box.FromCenter(balloon.Left + (balloon.Width * 0.2f), balloon.Top + (balloon.Height * 0.8f), balloon.Width * 0.27f, balloon.Width * 0.27f);

        /// <summary>The place's chest at the basket's right.</summary>
        public static Box Chest(Box balloon) => Box.FromCenter(balloon.Right - (balloon.Width * 0.12f), balloon.Top + (balloon.Height * 0.82f), balloon.Width * 0.3f, balloon.Width * 0.3f * 279f / 353f);

        /// <summary>"You" on the green pill under the player's basket.</summary>
        public static Box You(Box balloon) => Box.FromCenter(balloon.CenterX, balloon.Bottom + (balloon.Height * 0.02f), balloon.Width * 0.45f, balloon.Height * 0.085f);

        // ---- The entry -------------------------------------------------------------------------------------------------------------

        /// <summary>The moments of the entry (seconds from the page's opening): calm, slowing down, the whoosh, settled.</summary>
        public const float SlowAt = 0.35f, WhooshAt = 0.85f, SettleAt = 2.15f, EntrySeconds = 2.8f;

        /// <summary>How slow the slowest moment is (the bob's speed at <see cref="WhooshAt"/>).</summary>
        public const float SlowestPace = 0.12f;

        /// <summary>How far the balloons dip before the whoosh (shares of a balloon's height).</summary>
        public const float Dip = 0.05f;

        /// <summary>How high a gainer rises past the others (shares of a balloon's height a place gained) and how far one dropping lags.</summary>
        public const float GainLift = 0.22f, LossSag = 0.08f;

        /// <summary>The bob: its period (seconds at full pace) and its height (shares of a balloon's height).</summary>
        public const float BobPeriod = 3.2f, BobHeight = 0.025f;

        /// <summary>
        /// The pace of everything at <paramref name="t"/> seconds into the entry: full while calm, slowing almost to a stop before the
        /// whoosh, fast in it (the clouds and the bob), back to full once settled.
        /// </summary>
        public static float Pace(float t)
        {
            if (t < SlowAt || t >= EntrySeconds)
            {
                return 1f;
            }

            if (t < WhooshAt)
            {
                float k = Smooth((t - SlowAt) / (WhooshAt - SlowAt));
                return 1f + ((SlowestPace - 1f) * k);
            }

            if (t < SettleAt)
            {
                return SlowestPace;
            }

            return SlowestPace + ((1f - SlowestPace) * Smooth((t - SettleAt) / (EntrySeconds - SettleAt)));
        }

        /// <summary>The bob's own clock: the time lived at <see cref="Pace"/>, so the bob slows down and speeds up without a jump.</summary>
        public static float BobClock(float t)
        {
            // Pace is piecewise: integrate it in small steps (a frame calls it once; 0.02 s steps over at most 3 s).
            if (t <= SlowAt)
            {
                return t;
            }

            float end = Math.Min(t, EntrySeconds), clock = SlowAt;
            const float step = 0.02f;
            for (float s = SlowAt; s < end; s += step)
            {
                float d = Math.Min(step, end - s);
                clock += Pace(s + (d / 2f)) * d;
            }

            return clock + Math.Max(0f, t - EntrySeconds);
        }

        /// <summary>A balloon's bob at <paramref name="clock"/> (its own <paramref name="phase"/>): up is negative, in its height's shares.</summary>
        public static float Bob(float clock, float phase) => -BobHeight * (float)Math.Sin(((clock / BobPeriod) + phase) * Math.PI * 2);

        /// <summary>The dip before the whoosh (shares of a balloon's height, down positive), eased in and released as it starts.</summary>
        public static float DipAt(float t)
        {
            if (t < SlowAt || t >= WhooshAt + 0.25f)
            {
                return 0f;
            }

            if (t < WhooshAt)
            {
                return Dip * Smooth((t - SlowAt) / (WhooshAt - SlowAt));
            }

            return Dip * (1f - Smooth((t - WhooshAt) / 0.25f));
        }

        /// <summary>How far the race has climbed at <paramref name="t"/> (0 on the meadow, 1 in the sky): slow away, fast, slow in.</summary>
        public static float Climb(float t)
        {
            if (t <= WhooshAt)
            {
                return 0f;
            }

            if (t >= SettleAt)
            {
                return 1f;
            }

            float k = (t - WhooshAt) / (SettleAt - WhooshAt);
            return k < 0.5f ? 4f * k * k * k : 1f - ((float)Math.Pow((-2f * k) + 2f, 3) / 2f);
        }

        /// <summary>The climb's speed at <paramref name="t"/> (0 to 1, its peak in the whoosh's middle): the clouds' streaks and the stretch.</summary>
        public static float Speed(float t)
        {
            if (t <= WhooshAt || t >= SettleAt)
            {
                return 0f;
            }

            float k = (t - WhooshAt) / (SettleAt - WhooshAt);
            return (float)Math.Sin(k * Math.PI);
        }

        /// <summary>
        /// How far the balloons have moved from their old places to their new ones at <paramref name="t"/> (0 to 1): during the whoosh,
        /// eased, with a small overshoot as they settle.
        /// </summary>
        public static float Swap(float t)
        {
            float start = WhooshAt + 0.1f, end = SettleAt - 0.05f;
            if (t <= start)
            {
                return 0f;
            }

            if (t >= EntrySeconds)
            {
                return 1f;
            }

            if (t < end)
            {
                return Smooth((t - start) / (end - start)) * 1.06f;
            }

            // The overshoot settling back.
            float k = (t - end) / (EntrySeconds - end);
            return 1.06f - (0.06f * Smooth(k));
        }

        /// <summary>
        /// A balloon's extra height in the swap (shares of its height, up negative): one gaining <paramref name="gained"/> places rises
        /// past the others in an arc, one losing places sags a little; none for a balloon that keeps its place.
        /// </summary>
        public static float SwapLift(float t, int gained)
        {
            float start = WhooshAt + 0.1f, end = SettleAt - 0.05f;
            if (gained == 0 || t <= start || t >= end)
            {
                return 0f;
            }

            float arc = (float)Math.Sin(Math.PI * (t - start) / (end - start));
            return gained > 0 ? -GainLift * Math.Min(3, gained) * arc : LossSag * Math.Min(3, -gained) * arc;
        }

        /// <summary>The stretch of a balloon at the climb's speed (taller and narrower), as (x, y) scales.</summary>
        public static (float X, float Y) Stretch(float t)
        {
            float s = Speed(t);
            return (1f - (0.05f * s), 1f + (0.08f * s));
        }

        /// <summary>A score shown at <paramref name="t"/>: counting up from what the player saw to the new one in the whoosh.</summary>
        public static int Count(int from, int to, float t)
        {
            float start = WhooshAt + 0.2f, end = SettleAt;
            if (t <= start)
            {
                return from;
            }

            if (t >= end)
            {
                return to;
            }

            return from + (int)Math.Round((to - from) * Smooth((t - start) / (end - start)));
        }

        /// <summary>
        /// A chest's flight from its old holder to its new one at <paramref name="t"/>: how far along (0 to 1) and its arc's height
        /// (shares of a balloon's height, up negative); it follows its holder once the swap is done.
        /// </summary>
        public static (float Along, float Arc) ChestFlight(float t)
        {
            float start = WhooshAt + 0.35f, end = SettleAt + 0.2f;
            if (t <= start)
            {
                return (0f, 0f);
            }

            if (t >= end)
            {
                return (1f, 0f);
            }

            float k = (t - start) / (end - start);
            return (Smooth(k), -0.45f * (float)Math.Sin(Math.PI * k));
        }

        /// <summary>The chest's pop as it lands in its new basket (a scale over 1 for 0.3 s).</summary>
        public static float ChestPop(float t)
        {
            float end = SettleAt + 0.2f;
            if (t < end || t > end + 0.3f)
            {
                return 1f;
            }

            return 1f + (0.22f * (float)Math.Sin(Math.PI * (t - end) / 0.3f));
        }

        /// <summary>How far the meadow has fallen (shares of the screen's height) and how much of it shows, at <paramref name="t"/>.</summary>
        public static (float Drop, float Alpha) Meadow(float t)
        {
            float c = Climb(t);
            return (c * 0.85f, 1f - Smooth(Math.Max(0f, (c - 0.55f) / 0.45f)));
        }

        /// <summary>How far the clouds have streamed down at <paramref name="t"/> (shares of the screen's height), slow drift after.</summary>
        public static float CloudTravel(float t) => (Climb(t) * 2.4f) + (Math.Max(0f, t - SettleAt) * 0.004f);

        /// <summary>
        /// A change of points without a change of places (the owner's word of 2026-12-21: "if the places did not change but the data
        /// did, people earned points, just a smooth flight, a little up"): the race rises gently (the balloons lift a little and settle,
        /// the clouds drift down a little), the scores counting up; no meadow and no whoosh.
        /// </summary>
        public const float RiseSeconds = 1.6f, RiseLift = 0.07f, RiseClouds = 0.14f;

        /// <summary>A balloon's lift in the rise at <paramref name="t"/> (shares of its height, up negative): up and back, eased.</summary>
        public static float Rise(float t) => t <= 0f || t >= RiseSeconds ? 0f : -RiseLift * (float)Math.Sin(Math.PI * Smooth(t / RiseSeconds));

        /// <summary>How far a score has counted in the rise at <paramref name="t"/> (0 to 1).</summary>
        public static float RiseCount(float t) => Smooth((t - 0.15f) / (RiseSeconds - 0.45f));

        /// <summary>How far the clouds have drifted down in the rise at <paramref name="t"/> (shares of the screen's height).</summary>
        public static float RiseTravel(float t) => RiseClouds * Smooth(t / RiseSeconds);

        /// <summary>A change of places while the page is open (another racer's level): a quick glide without the whoosh.</summary>
        public const float GlideSeconds = 0.9f;

        /// <summary>How far a glide has gone at <paramref name="t"/> seconds (0 to 1, eased in and out).</summary>
        public static float Glide(float t) => Smooth(t / GlideSeconds);

        /// <summary>A glide's arc at <paramref name="t"/> (0 to 1 and back), for a gainer's rise and a chest's flight.</summary>
        public static float GlideArc(float t) => t <= 0f || t >= GlideSeconds ? 0f : (float)Math.Sin(Math.PI * t / GlideSeconds);

        /// <summary>
        /// The speed lines' alpha and length at the climb's <paramref name="speed"/> (<see cref="Speed"/>): none at rest, long and
        /// clear at its peak.
        /// </summary>
        public static (float Alpha, float Length) Streaks(float speed) => (0.55f * speed, 0.06f + (0.22f * speed));

        private static float Smooth(float x)
        {
            float k = Math.Max(0f, Math.Min(1f, x));
            return k * k * (3f - (2f * k));
        }
    }
}
