using System;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>What a thrown net does once it lands (the rules fix it at the tap).</summary>
    public enum NetThrowKind
    {
        /// <summary>Nothing under it: it snaps shut on nothing and fades.</summary>
        Empty,

        /// <summary>Butterflies under it and no bee: it snaps shut on them, holds a moment, and they fly out to the bar.</summary>
        Caught,

        /// <summary>A bee under it: it closes part way, shakes, and bursts open; the butterflies flee, the bee flies off angry.</summary>
        Freed,
    }

    /// <summary>
    /// A thrown net's timeline in Butterfly Catch, after the owner's word of 2026-12-19 ("the player taps, the net flies, and on a
    /// catch it shrinks as if it snapped shut, and the butterflies caught fly off into the progress bar"): seconds after the tap,
    /// shared by the flight (<see cref="ButterflyMotion"/>: where an insect under the net stands, when a caught one leaves it and
    /// arrives) and the page (the net's picture: its flight from the tray, its landing, its closing, its fading). Engine-free
    /// and pure: every curve a function of the time alone.
    /// <para>
    /// The net flies from the tray to the tapped point in <see cref="FlightSeconds"/> (seen from above, so it grows as it rises
    /// and comes down to its full size, <see cref="FlightScale"/>), lands with a small squash (<see cref="LandSeconds"/>), then:
    /// a catch swells it a little and then squeezes it, faster and faster with a twist, down to almost nothing
    /// (<see cref="ClosedScale"/>) in <see cref="CloseSeconds"/>, fading as it goes, the insects under it squeezed in with it
    /// (<see cref="InNet"/>, <see cref="InNetSize"/>); where it shut a pop goes off (<see cref="Pop"/>), and after
    /// <see cref="BundleSeconds"/> the butterflies burst out of that point one after another (<see cref="FlyStagger"/> apart),
    /// each flying to the bar in <see cref="FlySeconds"/>. An empty net squeezes to nothing the same way, without the pop. A net with a bee closes part way (<see cref="FreedScale"/>) shaking, and
    /// bursts open at <see cref="BurstAt"/>: the insects under it, held there until then, go free.
    /// </para>
    /// </summary>
    public static class ButterflyNetThrow
    {
        /// <summary>From the tap to the net's landing on its point (0.32 s until the owner's word of 2026-12-20: "the net must be thrown faster, for dynamics").</summary>
        public const float FlightSeconds = 0.2f;

        /// <summary>The landing's squash, before the net closes.</summary>
        public const float LandSeconds = 0.08f;

        /// <summary>
        /// The net snapping shut: a short swell (<see cref="SwellShare"/> of it), then squeezing faster and faster down to
        /// almost nothing (<see cref="ClosedScale"/>), as if it snapped shut (the owner's word of 2026-12-19: "squeeze the net
        /// harder, almost to 0, and then they fly to the progress").
        /// </summary>
        public const float CloseSeconds = 0.34f;

        /// <summary>The share of <see cref="CloseSeconds"/> the net swells in before it squeezes.</summary>
        public const float SwellShare = 0.24f;

        /// <summary>How much the net swells before it squeezes.</summary>
        public const float Swell = 0.08f;

        /// <summary>The shut net's dot held (its pop going off) before the first catch bursts out of it.</summary>
        public const float BundleSeconds = 0.06f;

        /// <summary>The pop where a catch's net snapped shut: a flash and a ring of sparkles from its point.</summary>
        public const float PopSeconds = 0.5f;

        /// <summary>A caught butterfly's flight from the closed net to the bar.</summary>
        public const float FlySeconds = 0.75f;

        /// <summary>Between two butterflies leaving the same net.</summary>
        public const float FlyStagger = 0.1f;

        /// <summary>The net fading out as it squeezes down to its dot (from <see cref="FadeSeconds"/> before it is shut).</summary>
        public const float FadeSeconds = 0.12f;

        /// <summary>The shut net's size, a share of the open one: almost nothing.</summary>
        public const float ClosedScale = 0.04f;

        /// <summary>A caught butterfly's size in the shut net (it squeezed down with it), the size it bursts out at.</summary>
        public const float BunchedSize = 0.14f;

        /// <summary>How far a net with a bee closes before it bursts.</summary>
        public const float FreedScale = 0.78f;

        /// <summary>How long a net with a bee shakes before it bursts.</summary>
        public const float ShakeSeconds = 0.34f;

        /// <summary>The burst: the net growing open and fading.</summary>
        public const float BurstSeconds = 0.28f;

        /// <summary>When the net starts to close.</summary>
        public const float CloseAt = FlightSeconds + LandSeconds;

        /// <summary>When the net is shut.</summary>
        public const float ClosedAt = CloseAt + CloseSeconds;

        /// <summary>When a net with a bee bursts open and its insects go free.</summary>
        public const float BurstAt = CloseAt + ShakeSeconds;

        /// <summary>How soon after a tap the next one may throw: once this net has landed.</summary>
        public const float NextThrowAt = FlightSeconds;

        /// <summary>When the <paramref name="order"/>th butterfly of a catch (0, 1, ...) leaves the closed net.</summary>
        public static float LeaveAt(int order) => ClosedAt + BundleSeconds + (Math.Max(0, order) * FlyStagger);

        /// <summary>When the <paramref name="order"/>th butterfly of a catch reaches the bar (it is then gone).</summary>
        public static float ArriveAt(int order) => LeaveAt(order) + FlySeconds;

        /// <summary>
        /// When the shot is off the page: an empty net once it squeezed to nothing, a catch's once its pop died out (its
        /// butterflies, out of it by then or on their way, are the flight's), a burst one.
        /// </summary>
        public static float EndAt(NetThrowKind kind, int caught) => kind switch
        {
            NetThrowKind.Caught => Math.Max(ClosedAt + PopSeconds, LeaveAt(Math.Max(1, caught) - 1) + 0.1f),
            NetThrowKind.Freed => BurstAt + BurstSeconds,
            _ => ClosedAt,
        };

        /// <summary>The pop's time at <paramref name="t"/> (0 → 1 over <see cref="PopSeconds"/> from the net shutting), or −1 outside it.</summary>
        public static float Pop(float t)
        {
            float u = (t - ClosedAt) / PopSeconds;
            return u < 0f || u >= 1f ? -1f : u;
        }

        /// <summary>The net's way from the tray to its point (0 → 1, quick then settling) at <paramref name="t"/>.</summary>
        public static float Along(float t) => OutCubic(Clamp01(t / FlightSeconds));

        /// <summary>The net's height over the meadow on its way (0 at the tray and at the landing, 1 at the top of its arc).</summary>
        public static float Height(float t)
        {
            float u = Clamp01(t / FlightSeconds);
            return 4f * u * (1f - u);
        }

        /// <summary>
        /// The net's size, a share of its open size at its point: small at the tray, larger near the top of its arc (nearer the
        /// eye seen from above), its full size as it lands, a small squash after.
        /// </summary>
        public static float FlightScale(float t)
        {
            if (t < FlightSeconds)
            {
                return (0.42f + (0.58f * Along(t))) * (1f + (0.16f * Height(t)));
            }

            float u = Clamp01((t - FlightSeconds) / LandSeconds);
            return 1f - (0.06f * (float)Math.Sin(Math.PI * u));
        }

        /// <summary>
        /// How shut the net is (0 open, 1 shut) at <paramref name="t"/>: nothing during the swell, then faster and faster to
        /// the end, as a snap.
        /// </summary>
        public static float Closing(float t)
        {
            float u = Clamp01((((t - CloseAt) / CloseSeconds) - SwellShare) / (1f - SwellShare));
            return u * u * u;
        }

        /// <summary>The swell before the squeeze (0 → <see cref="Swell"/> → 0 over its share), as the net gathers itself.</summary>
        private static float Swelling(float t)
        {
            float u = (t - CloseAt) / (CloseSeconds * SwellShare);
            return u <= 0f || u >= 1.6f ? 0f : Swell * (float)Math.Sin(Math.PI * u / 1.6f);
        }

        /// <summary>
        /// The net's scale for its <paramref name="kind"/> at <paramref name="t"/> (the flight's included): a catch's or an
        /// empty one's swelling a little, then squeezed down to <see cref="ClosedScale"/>, almost nothing; a bee's part way, then
        /// growing open as it bursts.
        /// </summary>
        public static float NetScale(NetThrowKind kind, float t)
        {
            if (t < CloseAt)
            {
                return FlightScale(t);
            }

            if (kind == NetThrowKind.Freed)
            {
                if (t < BurstAt)
                {
                    float u = Clamp01((t - CloseAt) / ShakeSeconds);
                    return 1f - ((1f - FreedScale) * OutCubic(u));
                }

                return FreedScale + ((1.25f - FreedScale) * OutCubic(Clamp01((t - BurstAt) / BurstSeconds)));
            }

            return ((1f - ((1f - ClosedScale) * Closing(t))) * (1f + Swelling(t)));
        }

        /// <summary>The net's turn in degrees: a twist as it snaps shut (a catch's or an empty one's), a shake before a bee bursts it.</summary>
        public static float Twist(NetThrowKind kind, float t)
        {
            if (t < CloseAt)
            {
                return 0f;
            }

            if (kind == NetThrowKind.Freed)
            {
                return t < BurstAt ? 7f * (float)Math.Sin((t - CloseAt) * 2f * Math.PI * 11f) : 0f;
            }

            return 75f * Closing(t);
        }

        /// <summary>The net's opacity for its <paramref name="kind"/> with <paramref name="caught"/> butterflies at <paramref name="t"/>.</summary>
        public static float NetAlpha(NetThrowKind kind, int caught, float t)
        {
            if (kind == NetThrowKind.Freed)
            {
                return t < BurstAt ? 1f : 1f - Clamp01((t - BurstAt) / BurstSeconds);
            }

            return 1f - Clamp01((t - (ClosedAt - FadeSeconds)) / FadeSeconds);
        }

        /// <summary>
        /// Where an insect under the net stands at <paramref name="t"/>, as a share of its offset from the net's centre at the
        /// tap: 1 while the net flies and lands, then following the net's size as it closes (so it stays under the mesh).
        /// </summary>
        public static float InNet(NetThrowKind kind, float t) => t < CloseAt ? 1f : Math.Min(1f, NetScale(kind, t));

        /// <summary>A caught butterfly's size under the closing net: 1 open, squeezed with it down to <see cref="BunchedSize"/> once shut.</summary>
        public static float InNetSize(float t) => 1f - ((1f - BunchedSize) * Closing(t));

        /// <summary>
        /// A caught butterfly's flight out to the bar, <paramref name="u"/> 0 → 1 of <see cref="FlySeconds"/>: its way along an
        /// arc (eased in and out), its size (bursting out of the shut net's dot at <see cref="BunchedSize"/>, a little over its
        /// own size soon after, small as it lands) and its opacity (fading at the end).
        /// </summary>
        public static (float Way, float Size, float Alpha) Flight(float u)
        {
            u = Clamp01(u);
            float way = u < 0.5f ? 4f * u * u * u : 1f - ((float)Math.Pow((-2f * u) + 2f, 3) / 2f);
            const float Out = 0.28f, Full = 1.12f, Landed = 0.55f;
            float size = u < Out
                ? BunchedSize + ((Full - BunchedSize) * OutBack(u / Out))
                : Full - ((Full - Landed) * Smooth((u - Out) / (1f - Out)));
            float alpha = u < 0.8f ? 1f : 1f - ((u - 0.8f) / 0.2f);
            return (way, size, Clamp01(alpha));
        }

        /// <summary>
        /// The control point of a caught butterfly's arc from (<paramref name="fromX"/>, <paramref name="fromY"/>) to
        /// (<paramref name="toX"/>, <paramref name="toY"/>): a quarter of the way's length off the straight line, to one side or
        /// the other in turn by its <paramref name="order"/>, so a catch of several fans out.
        /// </summary>
        public static (float X, float Y) ArcControl(float fromX, float fromY, float toX, float toY, int order)
        {
            float dx = toX - fromX, dy = toY - fromY;
            float side = (order % 2 == 0 ? 1f : -1f) * (0.22f + (0.06f * (order / 2)));
            return ((fromX + toX) / 2f - (dy * side), (fromY + toY) / 2f + (dx * side));
        }

        /// <summary>A point of the quadratic arc at <paramref name="w"/> (0 → 1).</summary>
        public static (float X, float Y) Arc(float fromX, float fromY, float cx, float cy, float toX, float toY, float w)
        {
            float a = (1f - w) * (1f - w), b = 2f * (1f - w) * w, c = w * w;
            return ((a * fromX) + (b * cx) + (c * toX), (a * fromY) + (b * cy) + (c * toY));
        }

        private static float OutCubic(float x)
        {
            float u = 1f - Clamp01(x);
            return 1f - (u * u * u);
        }

        private static float OutBack(float x)
        {
            float u = Clamp01(x) - 1f;
            return 1f + (u * u * ((2.2f * u) + 1.2f));
        }

        private static float Smooth(float x)
        {
            float u = Clamp01(x);
            return u * u * (3f - (2f * u));
        }

        private static float Clamp01(float x) => x < 0f ? 0f : x > 1f ? 1f : x;
    }
}
