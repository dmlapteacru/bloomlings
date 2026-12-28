using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>One fill of the opening's bar: within the tier <see cref="Tier"/> (its number) from one share to another, then a burst if it ends full.</summary>
    public readonly struct BloomPassFill
    {
        public BloomPassFill(int tier, float from, float to, float start, float end, bool burst)
        {
            Tier = tier;
            From = from;
            To = to;
            Start = start;
            End = end;
            Burst = burst;
        }

        /// <summary>The tier being filled (its number, 1 first; the bar's node shows it).</summary>
        public int Tier { get; }

        public float From { get; }

        public float To { get; }

        public float Start { get; }

        public float End { get; }

        /// <summary>Whether it ends full and bursts (the node then pops to the next tier).</summary>
        public bool Burst { get; }
    }

    /// <summary>What the bar shows at a moment of the opening.</summary>
    public readonly struct BloomPassBarPose
    {
        public BloomPassBarPose(float share, int hearts, int node, bool nodeReached, float burstAge)
        {
            Share = share;
            Hearts = hearts;
            Node = node;
            NodeReached = nodeReached;
            BurstAge = burstAge;
        }

        /// <summary>The fill's share of the bar, 0 to 1.</summary>
        public float Share { get; }

        /// <summary>The hearts toward the node's tier (the "n/10" on the bar).</summary>
        public int Hearts { get; }

        /// <summary>The tier at the bar's right (its number).</summary>
        public int Node { get; }

        /// <summary>Whether that tier is reached (the pass complete).</summary>
        public bool NodeReached { get; }

        /// <summary>Seconds since the last burst, or a negative number when none went off yet.</summary>
        public float BurstAge { get; }
    }

    /// <summary>The divider's coin at a moment: its size, how wide it stands as it turns about its upright (1 facing us, 0 edge on), and the padlock on its face (its size, 0 none).</summary>
    public readonly struct BloomPassCoinPose
    {
        public BloomPassCoinPose(float scale, float turn, float padlock)
        {
            Scale = scale;
            Turn = turn;
            Padlock = padlock;
        }

        public float Scale { get; }

        public float Turn { get; }

        public float Padlock { get; }
    }

    /// <summary>
    /// The padlock that sprang off the coin: its middle from the coin's (units, y down), its height (units), its turn (degrees, clockwise), and its
    /// shackle, how far it has opened (0 shut, 1 open).
    /// </summary>
    public readonly struct BloomPassLockPose
    {
        public BloomPassLockPose(float x, float y, float height, float turn, float open)
        {
            X = x;
            Y = y;
            Height = height;
            Turn = turn;
            Open = open;
        }

        public float X { get; }

        public float Y { get; }

        public float Height { get; }

        public float Turn { get; }

        public float Open { get; }
    }

    /// <summary>
    /// The pass page's opening after hearts came in, as a timeline in seconds from the page's opening (the owner's word of 2026-12-21; their word and
    /// recording of 2026-12-28, "I also meant how the progress bar fills, the padlock opens, the rewards scroll and the dividing line appears"):
    /// <list type="number">
    /// <item><description>the bar starts at the hearts the player last saw and fills to the new ones; at each tier's end it stands full, bursts, and is empty with the
    /// next tier on its node (<see cref="Bar"/>);</description></item>
    /// <item><description>if a tier was reached, the gold line runs back into its coin from both sides (<see cref="LineGrowth"/>), the coin turns over to its empty face
    /// (<see cref="Coin"/>) as the padlock springs up off it, clicks open at the top of its leap and tumbles down out of the well (<see cref="Padlock"/>), the coin twirling away;</description></item>
    /// <item><description>the rows go up through the boundary, which keeps its place on the screen in a soft light, so the new reward comes out of the dark into it
    /// (<see cref="ScrollShare"/>, <see cref="Edge"/>, <see cref="Light"/>), its node turning green as it passes (<see cref="NodeSwell"/>);</description></item>
    /// <item><description>an empty coin pops up at the boundary with the new Claims, turns over with the padlock stamped on it, and the line grows out of it both ways.</description></item>
    /// </list>
    /// With no line yet (the first tier) the rows go at once, with none to come (the last) nothing appears after them. Engine-free.
    /// </summary>
    public sealed class BloomPassOpening
    {
        /// <summary>
        /// The bar's times (s): a wait before it moves, a whole tier's fill (a part of one in proportion, never shorter than <see cref="MinFillSeconds"/>), how long
        /// it stands full at a tier's end, and from there to the next fill.
        /// </summary>
        public const float OpenDelay = 0.3f, TierFillSeconds = 0.55f, MinFillSeconds = 0.2f, FullSeconds = 0.1f, NextFillAfter = 0.4f;

        /// <summary>The bursts an opening shows at most (more tiers crossed: the bar starts that many tiers before the end).</summary>
        public const int MaxBursts = 3;

        /// <summary>The old divider's times (s): the pause after the bar, the line running back into the coin, the coin's turn, the padlock's leap to its top, and from there to the rows' start.</summary>
        public const float AfterBarSeconds = 0.25f, LineInSeconds = 0.28f, TurnSeconds = 0.28f, LeapSeconds = 0.27f, RowsAfterLeap = 0.3f;

        /// <summary>The empty coin's twirl away (s), from this long after the leap's top.</summary>
        public const float CoinAwayAfter = 0.06f, CoinAwaySeconds = 0.24f;

        /// <summary>The rows' way up (s): for one tier, for each more, and at most.</summary>
        public const float ScrollSeconds = 0.85f, ScrollMore = 0.16f, ScrollMost = 1.35f;

        /// <summary>The new divider's times (s): the empty coin's pop (the Claims with it), from there to its turn, the line's growth out of it, and the Claims' own pop.</summary>
        public const float CoinInSeconds = 0.24f, TurnAfter = 0.2f, LineSeconds = 0.42f, ClaimShowSeconds = 0.3f;

        /// <summary>How high the padlock leaps over the coin's middle, how far it drifts to the right a second, how fast it falls (units, units/s²), and its height at the top of its leap.</summary>
        public const float LeapHeight = 104f, Drift = 150f, Fall = 3300f, LeapLock = 88f;

        private readonly BloomPassFill[] _fills;

        private readonly float[] _crossedAt;

        public BloomPassOpening(int from, int to, int perTier, int tiers)
        {
            int total = Math.Max(1, perTier) * Math.Max(0, tiers);
            perTier = Math.Max(1, perTier);
            To = Math.Max(0, Math.Min(total, to));
            From = Math.Max(0, Math.Min(To, from));
            Tiers = tiers;
            PerTier = perTier;
            FromReached = Math.Min(tiers, From / perTier);
            ToReached = Math.Min(tiers, To / perTier);

            // More tiers crossed than the bursts shown: the bar starts that many tiers before the end.
            int barFrom = ToReached - FromReached > MaxBursts ? (ToReached - MaxBursts) * perTier : From;
            BarFrom = barFrom;
            var fills = new List<BloomPassFill>();
            float t = OpenDelay;
            int v = barFrom;
            while (v < To)
            {
                int tierStart = (v / perTier) * perTier;
                int end = Math.Min(To, tierStart + perTier);
                float span = (end - v) / (float)perTier;
                float seconds = Math.Max(MinFillSeconds, TierFillSeconds * span);
                bool burst = end == tierStart + perTier;
                fills.Add(new BloomPassFill((v / perTier) + 1, (v - tierStart) / (float)perTier, (end - tierStart) / (float)perTier, t, t + seconds, burst));
                t += seconds + (burst ? NextFillAfter : 0f);
                v = end;
            }

            _fills = fills.ToArray();
            BarEnd = t;
            _crossedAt = new float[Crossed];
            if (Crossed == 0)
            {
                LineInAt = LeapAt = ScrollStart = ScrollEnd = CoinAt = LineStart = Total = BarEnd;
                return;
            }

            LineInAt = BarEnd + AfterBarSeconds;
            LeapAt = LineInAt + LineInSeconds + (TurnSeconds / 2f);
            ScrollStart = HadLine ? TopAt + RowsAfterLeap : LineInAt;
            ScrollEnd = ScrollStart + Math.Min(ScrollMost, ScrollSeconds + (ScrollMore * (Crossed - 1)));
            CoinAt = ScrollEnd - 0.05f;
            LineStart = CoinAt + TurnAfter + (TurnSeconds * 0.8f);
            Total = HasLine ? LineStart + LineSeconds : CoinAt + ClaimShowSeconds;
            for (int i = 0; i < _crossedAt.Length; i++)
            {
                // When the boundary passes this tier's node, half way down its row.
                float low = ScrollStart, high = ScrollEnd;
                for (int step = 0; step < 24; step++)
                {
                    float middle = (low + high) / 2f;
                    (low, high) = Edge(middle) < FromReached + i + 0.5f ? (middle, high) : (low, middle);
                }

                _crossedAt[i] = high;
            }
        }

        /// <summary>The hearts last seen and now.</summary>
        public int From { get; }

        public int To { get; }

        /// <summary>The hearts the bar starts at (<see cref="From"/>, or <see cref="MaxBursts"/> tiers before the end).</summary>
        public int BarFrom { get; }

        public int Tiers { get; }

        public int PerTier { get; }

        /// <summary>The tiers reached as last seen and now.</summary>
        public int FromReached { get; }

        public int ToReached { get; }

        /// <summary>The tiers newly reached (the bar's bursts are at most <see cref="MaxBursts"/> of them).</summary>
        public int Crossed => ToReached - FromReached;

        /// <summary>Whether a line stood between the reached tiers and the rest before, and whether one stands there after.</summary>
        public bool HadLine => FromReached > 0 && FromReached < Tiers;

        public bool HasLine => ToReached > 0 && ToReached < Tiers;

        /// <summary>The bar's fills in order.</summary>
        public IReadOnlyList<BloomPassFill> Fills => _fills;

        /// <summary>When the bar is done, the old line starts back into its coin, and the padlock leaps off it (s).</summary>
        public float BarEnd { get; }

        public float LineInAt { get; }

        public float LeapAt { get; }

        /// <summary>When the padlock is at the top of its leap and its shackle springs open.</summary>
        public float TopAt => LeapAt + LeapSeconds;

        /// <summary>When the rows start up and are there, the new coin pops up with the Claims, its padlock is stamped on it, the line starts out of it, and all is done.</summary>
        public float ScrollStart { get; }

        public float ScrollEnd { get; }

        public float CoinAt { get; }

        public float StampedAt => CoinAt + TurnAfter + (TurnSeconds / 2f);

        public float LineStart { get; }

        public float Total { get; }

        /// <summary>Whether the opening is over at <paramref name="t"/>.</summary>
        public bool Done(float t) => t >= Total;

        /// <summary>The bar at <paramref name="t"/>.</summary>
        public BloomPassBarPose Bar(float t)
        {
            bool complete = ToReached >= Tiers;
            int rest = To - (ToReached * PerTier);
            float burstAge = -1f;
            float share = _fills.Length > 0 ? _fills[0].From : rest / (float)PerTier;
            int tier = _fills.Length > 0 ? _fills[0].Tier : ToReached + 1;
            bool reached = false;
            foreach (BloomPassFill f in _fills)
            {
                if (t < f.Start)
                {
                    break;
                }

                tier = f.Tier;
                if (t < f.End)
                {
                    // On to a burst it runs into the end, faster and faster; to its last place it settles.
                    float u = Motion.Span(t, f.Start, f.End - f.Start);
                    share = Motion.Mix(f.From, f.To, f.Burst ? u * (0.7f + (0.3f * u)) : 1f - ((1f - u) * (1f - u)));
                    break;
                }

                share = f.To;
                if (f.Burst)
                {
                    // Full for a moment, then empty with the next tier on its node (the pass' last stays full on its own).
                    burstAge = t - f.End;
                    reached = f.Tier >= Tiers;
                    if (!reached && burstAge >= FullSeconds)
                    {
                        share = 0f;
                        tier = f.Tier + 1;
                    }
                }
            }

            if (_fills.Length == 0 && complete)
            {
                (share, tier, reached) = (1f, Tiers, true);
            }

            return new BloomPassBarPose(share, (int)Math.Floor((share * PerTier) + 1e-3f), Math.Min(tier, Tiers), reached, burstAge);
        }

        /// <summary>The rows' way from the old tier being earned to the new one, 0 to 1.</summary>
        public float ScrollShare(float t) => Crossed <= 0 ? 0f : Motion.Glide(t, ScrollStart, ScrollEnd - ScrollStart);

        /// <summary>The boundary between the reached tiers and the rest, in tiers from the first card's top (<see cref="BloomPassLook.EdgeY"/>): the rows' way and it go together, so it keeps its place on the screen.</summary>
        public float Edge(float t) => FromReached + (Crossed * ScrollShare(t));

        /// <summary>The tiers whose nodes the boundary has passed.</summary>
        public int RowsReached(float t) => Math.Max(FromReached, Math.Min(ToReached, (int)Math.Floor(Edge(t) + 0.5f)));

        /// <summary>A node's size as the boundary passes it: a newly reached tier's, and the next one's, which is being earned from then on.</summary>
        public float NodeSwell(int tier, float t)
        {
            float swell = 1f;
            for (int i = 0; i < _crossedAt.Length; i++)
            {
                if (tier == FromReached + i + 1 || tier == FromReached + i + 2)
                {
                    swell += 0.22f * Motion.Bump(t, _crossedAt[i], 0.32f);
                }
            }

            return swell;
        }

        /// <summary>The soft light over the boundary: coming as the line goes, gone as the new one stands.</summary>
        public float Light(float t) => Crossed <= 0 ? 0f : Motion.Glide(t, LineInAt, LineInSeconds + 0.2f) * (1f - Motion.Glide(t, LineStart, LineSeconds));

        /// <summary>The line's length out of its coin, both ways (1 whole): the old one's until the rows move, then the new one's.</summary>
        public float LineGrowth(float t)
        {
            if (Crossed <= 0)
            {
                return 1f;
            }

            if (t < ScrollStart)
            {
                float k = Motion.Span(t, LineInAt, LineInSeconds);
                return HadLine ? 1f - (k * k) : 0f;
            }

            float u = 1f - Motion.Span(t, LineStart, LineSeconds);
            return HasLine ? 1f - (u * u) : 0f;
        }

        /// <summary>The coin on the track: the old one's until it is gone, then the new one's.</summary>
        public BloomPassCoinPose Coin(float t)
        {
            if (Crossed <= 0)
            {
                return new BloomPassCoinPose(1f, 1f, 1f);
            }

            if (t < CoinAt)
            {
                if (!HadLine)
                {
                    return default;
                }

                // Over to its empty face, a swell while the padlock clicks over it, then away in a twirl.
                float turned = Motion.Glide(t, LineInAt + LineInSeconds, TurnSeconds);
                float away = Motion.Span(t, TopAt + CoinAwayAfter, CoinAwaySeconds);
                float swell = 1f + (0.14f * Motion.Glide(t, LeapAt, LeapSeconds));
                return new BloomPassCoinPose(swell * (1f - (away * away)), Math.Abs((float)Math.Cos(Math.PI * (turned + away))), turned < 0.5f ? 1f : 0f);
            }

            if (!HasLine)
            {
                return default;
            }

            // Up empty, then over, the padlock stamped on its other face.
            float back = Motion.Glide(t, CoinAt + TurnAfter, TurnSeconds);
            float stamp = back < 0.5f ? 0f : 1f + (0.45f * (1f - Motion.Out(Motion.Span(t, StampedAt, 0.24f))));
            return new BloomPassCoinPose(BloomPassLook.PopIn(t - CoinAt, CoinInSeconds) * (1f + (0.12f * Motion.Bump(t, StampedAt, 0.26f))), Math.Abs((float)Math.Cos(Math.PI * back)), stamp);
        }

        /// <summary>The padlock off its coin, or null while it is on one or long gone (<paramref name="room"/>: how far under the coin it may still be seen, units).</summary>
        public BloomPassLockPose? Padlock(float t, float room)
        {
            float s = t - LeapAt;
            if (Crossed <= 0 || !HadLine || s < 0f)
            {
                return null;
            }

            // Thrown up, slower and slower; from the top it falls, turning over as it goes.
            float up = Motion.Span(s, 0f, LeapSeconds), down = Math.Max(0f, s - LeapSeconds);
            float y = -LeapHeight * (1f - ((1f - up) * (1f - up))) + (0.5f * Fall * down * down);
            if (y > room + LeapLock)
            {
                return null;
            }

            float height = Motion.Mix(BloomPassLook.DiscSize * BloomPassLook.LockOnDisc, LeapLock, Motion.Out(up));
            float open = Motion.Back(Motion.Span(s, LeapSeconds - 0.07f, 0.16f), 2.2f);
            float along = Math.Max(0f, s - (LeapSeconds * 0.5f)), x = Drift * along * along / (along + 0.12f);
            return new BloomPassLockPose(x, y, height, (10f * Motion.Bump(s, 0.04f, LeapSeconds)) + (360f * down * down) + (40f * down), Math.Max(0f, open));
        }

        /// <summary>Whether tier <paramref name="tier"/>'s Claims are shown at <paramref name="t"/> (a newly reached tier's from <see cref="CoinAt"/>).</summary>
        public bool ClaimShown(int tier, float t) => tier <= FromReached || t >= CoinAt;

        /// <summary>A newly reached tier's Claim's scale as it pops in with the coin.</summary>
        public float ClaimScale(int tier, float t) => tier <= FromReached ? 1f : BloomPassLook.PopIn(t - CoinAt, ClaimShowSeconds);
    }
}
