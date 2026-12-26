using System;
using System.Collections.Generic;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One of the owner's profile frame pictures with its own geometry (2026-12-18, his notes in
    /// <c>tools/profile-motion/source/notes/</c>): the square RGBA picture laid over a canvas of <see cref="Canvas"/> units, the
    /// square the portrait fills in it and the rounded rectangle that clips the portrait (the frame itself is never clipped),
    /// and its loop, or none for a still one.
    /// </summary>
    public sealed class OwnerFrame
    {
        public OwnerFrame(string shape, string picture, float squareX, float squareY, float squareSide, float clipX, float clipY, float clipWidth, float clipHeight, float clipRadius, float loopSeconds, FrameParticle? particle = null, bool still = false)
        {
            Particle = particle;
            Still = still;
            Shape = shape;
            Picture = picture;
            SquareX = squareX;
            SquareY = squareY;
            SquareSide = squareSide;
            ClipX = clipX;
            ClipY = clipY;
            ClipWidth = clipWidth;
            ClipHeight = clipHeight;
            ClipRadius = clipRadius;
            LoopSeconds = loopSeconds;
        }

        /// <summary>The cosmetic catalog's frame shape (<c>royal_hearts</c>).</summary>
        public string Shape { get; }

        /// <summary>The owner's picture in the Decor folder (<c>frame-royal-hearts</c>).</summary>
        public string Picture { get; }

        /// <summary>The picture's side in its own pixels, the notes' coordinates (top left origin, y down).</summary>
        public float Canvas => ProfileFrameMotion.Canvas;

        public float SquareX { get; }
        public float SquareY { get; }
        public float SquareSide { get; }
        public float ClipX { get; }
        public float ClipY { get; }
        public float ClipWidth { get; }
        public float ClipHeight { get; }
        public float ClipRadius { get; }

        /// <summary>The motion's loop in seconds, from the interface's clock.</summary>
        public float LoopSeconds { get; }

        /// <summary>Its one keyed particle over the picture (Morning Dew's drop, Spring Breeze's petal), or null.</summary>
        public FrameParticle? Particle { get; }

        /// <summary>Whether it never moves (the owner's standard frames): drawn as its picture alone, asking for no frames.</summary>
        public bool Still { get; }
    }

    /// <summary>The shape of a frame's particle, drawn by the game: an ellipse (dew) or two cubic curves (a petal).</summary>
    public enum FrameParticleShape
    {
        Dew,
        Petal,
    }

    /// <summary>
    /// A frame's one procedural particle (the owner's notes of 2026-12-18, <c>Earth_Day_Frame.md</c>, <c>March_8_Frame.md</c>):
    /// its shape, its keys (rows of six: seconds, x, y, clockwise degrees, scale, opacity; x and y its centre in the picture's
    /// pixels), the half sides of its picture about its centre at scale 1, and the colours of its radial gradient (the light
    /// middle at 0, <see cref="Colour"/> at 62 %, <see cref="Deep"/> at the edge and beyond).
    /// </summary>
    public sealed class FrameParticle
    {
        public FrameParticle(FrameParticleShape shape, float[] keys, float halfWidth, float halfHeight, Rgba colour, Rgba deep)
        {
            Shape = shape;
            Keys = keys;
            HalfWidth = halfWidth;
            HalfHeight = halfHeight;
            Colour = colour;
            Deep = deep;
        }

        public FrameParticleShape Shape { get; }
        public float[] Keys { get; }
        public float HalfWidth { get; }
        public float HalfHeight { get; }
        public Rgba Light => DesignTokens.Colors.FrameParticleLight;
        public Rgba Colour { get; }
        public Rgba Deep { get; }

        /// <summary>The picture's cache key (one picture a shape, turned, scaled and faded where it is drawn).</summary>
        public string PictureKey => "frame.particle." + (Shape == FrameParticleShape.Dew ? "dew" : "petal");
    }

    /// <summary>A frame's particle at a moment: its centre in the picture's pixels, its turn (clockwise degrees), scale and opacity.</summary>
    public readonly struct FrameParticleState
    {
        public FrameParticleState(float x, float y, float angle, float scale, float opacity)
        {
            X = x;
            Y = y;
            Angle = angle;
            Scale = scale;
            Opacity = opacity;
        }

        public float X { get; }
        public float Y { get; }
        public float Angle { get; }
        public float Scale { get; }
        public float Opacity { get; }
    }

    /// <summary>A sparkle of Royal Hearts at a moment: its centre in the picture's pixels and its strength (scale and opacity), 0–1.</summary>
    public readonly struct FrameSparkle
    {
        public FrameSparkle(float x, float y, float strength)
        {
            X = x;
            Y = y;
            Strength = strength;
        }

        public float X { get; }
        public float Y { get; }
        public float Strength { get; }
    }

    /// <summary>A paw print of Egg Trail at a moment: its centre and turn (clockwise degrees) in the picture's pixels, its scale and opacity.</summary>
    public readonly struct FramePaw
    {
        public FramePaw(float x, float y, float angle, float scale, float opacity)
        {
            X = x;
            Y = y;
            Angle = angle;
            Scale = scale;
            Opacity = opacity;
        }

        public float X { get; }
        public float Y { get; }
        public float Angle { get; }
        public float Scale { get; }
        public float Opacity { get; }
    }

    /// <summary>
    /// The owner's animated profile frames of 2026-12-18 ("animate the frames separately, ourselves"), after his notes
    /// (<c>Royal_Hearts_Animation.md</c>, <c>Egg_Trail_Animation.md</c>, then <c>Earth_Day_Frame.md</c>, <c>March_8_Frame.md</c>):
    /// one still picture each, the motion drawn over it from the interface's clock (never the level's), the portrait under it
    /// independent of it.
    /// <list type="bullet">
    /// <item><description>Royal Hearts, a 6 s loop: a diagonal shine sweeps the rim once (<see cref="ShineX"/>,
    /// <see cref="ShineAlpha"/>), the crown's ruby glows twice (<see cref="GlowPulse"/>), three stones sparkle in turn
    /// (<see cref="Sparkles"/>).</description></item>
    /// <item><description>Egg Trail, an 8 s loop: the bunny's ears twitch (<see cref="EarOffset"/>, the top of the ears'
    /// box moving sideways, <see cref="EarWeight"/>), then ten paw prints run along the top and the right edge to the eggs
    /// (<see cref="Paws"/>).</description></item>
    /// <item><description>Morning Dew and Spring Breeze, 8 s loops: one keyed particle each over the still frame, a dew drop
    /// and a petal (<see cref="FrameParticle"/>, <see cref="ParticleAt"/>, <see cref="ParticlePicture"/>).</description></item>
    /// </list>
    /// Positions are in the picture's own pixels (<see cref="Canvas"/>); <see cref="CanvasBox"/> lays the picture so its
    /// portrait square is the avatar's. The rasters (<see cref="ShineOverlay"/>, <see cref="GlowOverlay"/>,
    /// <see cref="Star"/>, <see cref="Paw"/>) are straight-alpha RGBA rows from the top, made once a size. Engine-free.
    /// </summary>
    public static class ProfileFrameMotion
    {
        /// <summary>The pictures' side in their own pixels.</summary>
        public const float Canvas = 1254f;

        public static readonly OwnerFrame RoyalHearts = new OwnerFrame("royal_hearts", "frame-royal-hearts", 148f, 230f, 954f, 148f, 230f, 954f, 934f, 165f, 6f);

        public static readonly OwnerFrame EggTrail = new OwnerFrame("egg_trail", "frame-egg-trail", 173f, 252f, 878f, 168f, 247f, 890f, 866f, 118f, 8f);

        /// <summary>Morning Dew's drop (Earth Day): an ellipse of radii 21 × 25 that swells on the top left leaf (0.6–1.5 s), runs to its tip and falls to the vine, gone at 3 s; then a rest to 8 s.</summary>
        public static readonly FrameParticle Dew = new FrameParticle(
            FrameParticleShape.Dew,
            new[]
            {
                0.6f, 181f, 152f, 0f, 0f, 0f,
                1.5f, 156f, 193f, 0f, 1f, 0.95f,
                2f, 143f, 214f, 0f, 1f, 0.95f,
                2.35f, 121f, 251f, 0f, 0.96f, 0.93f,
                2.55f, 114f, 290f, 0f, 0.89f, 0.85f,
                2.85f, 110f, 414f, 0f, 0.78f, 0.65f,
                3f, 109f, 504f, 0f, 0.2f, 0f,
            },
            DewRadiusX + 1.5f,
            DewRadiusY + 1.5f,
            C.FrameDew,
            C.FrameDewDeep);

        /// <summary>Spring Breeze's petal (March 8): it leaves the bow at 0.45 s, spins along the top edge and drifts down the right to the tulips, gone at 5.3 s; then a rest to 8 s.</summary>
        public static readonly FrameParticle Petal = new FrameParticle(
            FrameParticleShape.Petal,
            new[]
            {
                0.45f, 328f, 165f, 35f, 0.35f, 0f,
                0.9f, 420f, 148f, 70f, 1f, 0.95f,
                1.5f, 559f, 162f, 137f, 0.92f, 0.9f,
                2.1f, 677f, 141f, 215f, 1f, 0.94f,
                2.8f, 855f, 162f, 278f, 0.82f, 0.87f,
                3.4f, 1001f, 203f, 333f, 1f, 0.9f,
                4f, 1086f, 338f, 398f, 0.96f, 0.9f,
                4.6f, 1063f, 501f, 468f, 0.83f, 0.8f,
                5.3f, 1100f, 731f, 560f, 0.3f, 0f,
            },
            27f,
            41f,
            C.FramePetal,
            C.FramePetalDeep);

        /// <summary>Morning Dew (the owner's Earth Day frame): wood, a vine, a daisy and a ladybird, with its dew drop.</summary>
        public static readonly OwnerFrame MorningDew = new OwnerFrame("earth_day", "frame-earth-day", 181f, 223f, 837f, 181f, 223f, 837f, 837f, 147f, 8f, Dew);

        /// <summary>Spring Breeze (the owner's March 8 frame): lilac in a copper rim, a pink bow and tulips, with its petal.</summary>
        public static readonly OwnerFrame SpringBreeze = new OwnerFrame("march_8", "frame-march-8", 219f, 234f, 790f, 219f, 234f, 790f, 790f, 145f, 8f, Petal);

        /// <summary>All four animated ones, in the edit card's order.</summary>
        public static IReadOnlyList<OwnerFrame> All { get; } = new[] { RoyalHearts, EggTrail, MorningDew, SpringBreeze };

        // The owner's standard frames of 2026-12-18 ("the standard free frames and avatars: replace all the free ones with these,
        // remove the old ones from the game"): glossy rounded squares in one colour, 512 × 512 pictures, still. Their geometry is
        // in the same 1254 units as the others' (the picture is laid over the whole canvas box): the portrait square and its
        // clip reach 6 of the picture's pixels under the ring's inner edge, the clip's corners the opening's plus those 6.

        /// <summary>The orange standard frame, the first of the free frames and the one shown while none is chosen.</summary>
        public static readonly OwnerFrame Orange = new OwnerFrame("orange", "frame-orange", 183.7f, 182.5f, 881.7f, 183.7f, 186.1f, 881.7f, 874.4f, 171.7f, 1f, still: true);

        public static readonly OwnerFrame Pink = new OwnerFrame("pink", "frame-pink", 183.7f, 198.4f, 881.7f, 183.7f, 205.7f, 881.7f, 867f, 172.6f, 1f, still: true);

        public static readonly OwnerFrame Blue = new OwnerFrame("blue", "frame-blue", 191f, 183.7f, 879.3f, 191f, 186.1f, 879.3f, 874.4f, 170.8f, 1f, still: true);

        public static readonly OwnerFrame Green = new OwnerFrame("green", "frame-green", 188.6f, 198.4f, 881.7f, 188.6f, 205.7f, 881.7f, 867f, 172.8f, 1f, still: true);

        /// <summary>The four standard frames, in the edit card's order (the free frames' first).</summary>
        public static IReadOnlyList<OwnerFrame> Standard { get; } = new[] { Orange, Pink, Blue, Green };

        /// <summary>Summer Shore, Summer Bingo's (2026-12-26): a white and blue rope between gold hoops, hibiscus, a ball, a starfish and a shell; made by <c>tools/summer-bingo</c>, a stand-in until the owner gives his own; still.</summary>
        public static readonly OwnerFrame SummerShore = new OwnerFrame("summer_fest", "frame-summer-fest", 203f, 203f, 848f, 203f, 203f, 848f, 848f, 100f, 1f, still: true);

        /// <summary>The frame an avatar on a page wears while none is chosen (Home, the profile, a leaderboard row).</summary>
        public static OwnerFrame Default => Orange;

        /// <summary>The owner's frame of a catalog shape, or null.</summary>
        public static OwnerFrame? Of(string? shape) => shape switch
        {
            "orange" => Orange,
            "pink" => Pink,
            "blue" => Blue,
            "green" => Green,
            "royal_hearts" => RoyalHearts,
            "egg_trail" => EggTrail,
            "earth_day" => MorningDew,
            "march_8" => SpringBreeze,
            "summer_fest" => SummerShore,
            _ => null,
        };

        /// <summary>The asset slot of an owner's frame (<c>cosmetic.frame.royal_hearts</c>).</summary>
        public static string Slot(OwnerFrame frame) => "cosmetic.frame." + frame.Shape;

        // ------------------------------------------------------------------ geometry

        /// <summary>The picture's box when its portrait square is <paramref name="portrait"/> (the avatar's framed disc).</summary>
        public static Box CanvasBox(OwnerFrame frame, Box portrait)
        {
            float k = portrait.Width / frame.SquareSide;
            float left = portrait.Left - (frame.SquareX * k);
            float top = portrait.Top - (frame.SquareY * k);
            return new Box(left, top, left + (Canvas * k), top + (Canvas * k));
        }

        /// <summary>A box of the picture's pixels laid in <paramref name="canvas"/>.</summary>
        public static Box Map(Box canvas, float x, float y, float width, float height)
        {
            float k = canvas.Width / Canvas;
            return new Box(canvas.Left + (x * k), canvas.Top + (y * k), canvas.Left + ((x + width) * k), canvas.Top + ((y + height) * k));
        }

        /// <summary>The portrait's square in <paramref name="canvas"/>.</summary>
        public static Box Portrait(OwnerFrame frame, Box canvas) => Map(canvas, frame.SquareX, frame.SquareY, frame.SquareSide, frame.SquareSide);

        /// <summary>The portrait's clip in <paramref name="canvas"/>, and its corner radius.</summary>
        public static (Box Box, float Radius) Clip(OwnerFrame frame, Box canvas) =>
            (Map(canvas, frame.ClipX, frame.ClipY, frame.ClipWidth, frame.ClipHeight), frame.ClipRadius * canvas.Width / Canvas);

        /// <summary>The time in the frame's loop: <paramref name="seconds"/> of the interface's clock plus the phase.</summary>
        public static float Time(OwnerFrame frame, float seconds, float phase = 0f)
        {
            float t = (seconds + phase) % frame.LoopSeconds;
            return t < 0f ? t + frame.LoopSeconds : t;
        }

        /// <summary>A value from keys (time, value), eased by smoothstep between neighbours, the nearest end outside them.</summary>
        public static float Keys(float[] keys, float t)
        {
            if (t <= keys[0])
            {
                return keys[1];
            }

            for (int i = 2; i < keys.Length; i += 2)
            {
                if (t <= keys[i])
                {
                    float q = Math.Clamp((t - keys[i - 2]) / (keys[i] - keys[i - 2]), 0f, 1f);
                    return keys[i - 1] + ((keys[i + 1] - keys[i - 1]) * q * q * (3f - (2f * q)));
                }
            }

            return keys[keys.Length - 1];
        }

        private static float Linear(float[] stops, float u)
        {
            if (u < stops[0] || u > stops[stops.Length - 2])
            {
                return 0f;
            }

            for (int i = 2; i < stops.Length; i += 2)
            {
                if (u <= stops[i])
                {
                    float q = (u - stops[i - 2]) / (stops[i] - stops[i - 2]);
                    return stops[i - 1] + ((stops[i + 1] - stops[i - 1]) * q);
                }
            }

            return 0f;
        }

        private static float Smooth(float q)
        {
            q = Math.Clamp(q, 0f, 1f);
            return q * q * (3f - (2f * q));
        }

        // ------------------------------------------------------------------ Royal Hearts

        /// <summary>The shine's phase, start, travel and travel time: it crosses 2120 px in 1.88 s once a loop.</summary>
        public const float ShinePhase = 0.08f;
        public const float ShineStart = -710f;
        public const float ShineTravel = 2120f;
        public const float ShineSeconds = 1.88f;
        public const float ShineAxisX = 200f;
        public const float ShineAxisY = 80f;

        /// <summary>The shine's opacity across its band, u from 0 to 1 (linear between the stops).</summary>
        public static readonly float[] ShineStops = { 0f, 0f, 0.36f, 0.14f, 0.5f, 0.49f, 0.64f, 0.14f, 1f, 0f };

        /// <summary>How many places the shine takes in its sweep (its pictures, one each, made once a size).</summary>
        public const int ShineSteps = 48;

        /// <summary>The shine band's x where it meets y = 0, at loop time <paramref name="t"/>.</summary>
        public static float ShineX(float t) => ShineStart + (ShineTravel * (((t + ShinePhase) % RoyalHearts.LoopSeconds) / ShineSeconds));

        /// <summary>The shine's opacity at u across its band (0 outside).</summary>
        public static float ShineAlpha(float u) => Linear(ShineStops, u);

        /// <summary>The shine's step at loop time <paramref name="t"/>, or -1 while it is off the picture.</summary>
        public static int ShineStep(float t)
        {
            float travelled = ((t + ShinePhase) % RoyalHearts.LoopSeconds) / ShineSeconds;
            return travelled >= 1f ? -1 : Math.Min(ShineSteps - 1, (int)(travelled * ShineSteps));
        }

        /// <summary>The band's x of a step (its middle).</summary>
        public static float ShineXOfStep(int step) => ShineStart + (ShineTravel * ((step + 0.5f) / ShineSteps));

        /// <summary>The crown's ruby: its centre, radius, period and the glow's peak opacity.</summary>
        public const float GlowX = 626f;
        public const float GlowY = 152f;
        public const float GlowRadius = 74f;
        public const float GlowPeriod = 3f;
        public const float GlowPeak = 0.36f;

        /// <summary>The ruby's pulse, 0–1: peaks at 1.5 s and 4.5 s.</summary>
        public static float GlowPulse(float t) => 0.5f * (1f - (float)Math.Cos(2.0 * Math.PI * t / GlowPeriod));

        /// <summary>The ruby glow's box in the picture's pixels.</summary>
        public static readonly (float X, float Y, float W, float H) GlowBox = (GlowX - GlowRadius, GlowY - GlowRadius, 2f * GlowRadius, 2f * GlowRadius);

        /// <summary>The three sparkles (x, y, the moment of their peak), half their run either side of it, their half size.</summary>
        public static readonly float[] SparkleItems = { 604f, 131f, 1.46f, 208f, 1120f, 3.42f, 1040f, 1117f, 5.32f };
        public const float SparkleHalf = 0.47f;
        public const float SparkleHalfWidth = 40f;
        public const float SparkleHalfHeight = 55f;

        /// <summary>The sparkle's halo, in the picture's pixels (the notes' blur of 9 on a 720 px layer).</summary>
        public const float SparkleHalo = 9f * Canvas / 720f;

        /// <summary>The sparkles shining at loop time <paramref name="t"/> (strength above 0).</summary>
        public static IEnumerable<FrameSparkle> Sparkles(float t)
        {
            for (int i = 0; i < SparkleItems.Length; i += 3)
            {
                float k = Smooth(1f - (Math.Abs(t - SparkleItems[i + 2]) / SparkleHalf));
                if (k > 0f)
                {
                    yield return new FrameSparkle(SparkleItems[i], SparkleItems[i + 1], k);
                }
            }
        }

        // ------------------------------------------------------------------ Egg Trail

        /// <summary>The ears' box (x, y, width, height from the top left), whose top moves sideways.</summary>
        public const float EarsWidth = 380f;
        public const float EarsHeight = 165f;

        /// <summary>The ears' offset keys (time, px): right 17 px at 0.53 s, left 10 px at 0.80 s, still from 1.32 s.</summary>
        public static readonly float[] EarKeys = { 0f, 0f, 0.32f, 0f, 0.53f, 17f, 0.8f, -10f, 1.07f, 5f, 1.32f, 0f, 8f, 0f };

        /// <summary>The ears' sideways offset at loop time <paramref name="t"/>, px at their top.</summary>
        public static float EarOffset(float t) => Keys(EarKeys, t);

        /// <summary>How much of the offset a row at <paramref name="y"/> takes: all at the top, none at the ears' foot.</summary>
        public static float EarWeight(float y) => Smooth(1f - (y / EarsHeight));

        /// <summary>The paw prints (the moment each appears, x, y, its turn), each living <see cref="PawLife"/> s.</summary>
        public static readonly float[] PawItems =
        {
            1.1f, 364f, 207f, 80f, 1.48f, 511f, 224f, 99f, 1.86f, 658f, 206f, 82f, 2.24f, 805f, 224f, 99f, 2.62f, 951f, 208f, 103f,
            3.14f, 1080f, 360f, 170f, 3.52f, 1100f, 494f, 189f, 3.9f, 1080f, 628f, 172f, 4.28f, 1100f, 762f, 189f, 4.66f, 1080f, 894f, 174f,
        };

        public const float PawLife = 1.28f;

        /// <summary>A print's opacity and scale from the moment it appeared.</summary>
        public static readonly float[] PawOpacity = { 0f, 0f, 0.16f, 0.89f, 0.56f, 0.74f, 1.28f, 0f };
        public static readonly float[] PawScale = { 0f, 0.68f, 0.19f, 1.08f, 0.32f, 1f, 1.28f, 1f };

        /// <summary>The shadow's drop under a print, px down the screen whatever its turn.</summary>
        public const float PawShadowDrop = 3f;

        /// <summary>The prints showing at loop time <paramref name="t"/> (at most four at once).</summary>
        public static IEnumerable<FramePaw> Paws(float t)
        {
            for (int i = 0; i < PawItems.Length; i += 4)
            {
                float dt = t - PawItems[i];
                if (dt < 0f || dt >= PawLife)
                {
                    continue;
                }

                float opacity = Keys(PawOpacity, dt);
                if (opacity > 0f)
                {
                    yield return new FramePaw(PawItems[i + 1], PawItems[i + 2], PawItems[i + 3], Keys(PawScale, dt), opacity);
                }
            }
        }

        /// <summary>The print's shape: a pad and three toes, ellipses (cx, cy, rx, ry) about its centre, in the picture's pixels.</summary>
        public static readonly float[] PawEllipses = { 0f, 8f, 17f, 13f, -17f, -9f, 6f, 8f, 0f, -16f, 6f, 9f, 17f, -9f, 6f, 8f };

        /// <summary>The print's picture box about its centre, half its side in the picture's pixels.</summary>
        public const float PawHalf = 27f;

        // ------------------------------------------------------------------ the keyed particles (Morning Dew, Spring Breeze)

        /// <summary>The dew drop's radii at scale 1 (42 × 50 px).</summary>
        public const float DewRadiusX = 21f;
        public const float DewRadiusY = 25f;

        /// <summary>
        /// The particle at loop time <paramref name="t"/>, or null outside its keys (hidden; the last key never joins the
        /// first): between rows A and B, u = (t − A) / (B − A) moves its centre and turn linearly, and smoothstep(u) its scale
        /// and opacity (the notes' rule).
        /// </summary>
        public static FrameParticleState? ParticleAt(FrameParticle particle, float t)
        {
            float[] k = particle.Keys;
            int rows = k.Length / 6;
            if (rows == 0 || t < k[0] || t > k[(rows - 1) * 6])
            {
                return null;
            }

            for (int i = 1; i < rows; i++)
            {
                int b = i * 6, a = b - 6;
                if (t <= k[b])
                {
                    float u = Math.Clamp((t - k[a]) / (k[b] - k[a]), 0f, 1f);
                    float v = u * u * (3f - (2f * u));
                    return new FrameParticleState(
                        k[a + 1] + ((k[b + 1] - k[a + 1]) * u),
                        k[a + 2] + ((k[b + 2] - k[a + 2]) * u),
                        k[a + 3] + ((k[b + 3] - k[a + 3]) * u),
                        k[a + 4] + ((k[b + 4] - k[a + 4]) * v),
                        k[a + 5] + ((k[b + 5] - k[a + 5]) * v));
                }
            }

            return null;
        }

        /// <summary>
        /// Where a point of the particle (its own pixels about its centre, y down) falls on the notes' radial gradient: the
        /// largest ω with |p − c(ω)| = r(ω) and r(ω) ≥ 0, the circles running from centre (−8, −10) radius 1 at ω = 0 to centre
        /// (0, 0) radius 34 at ω = 1 (a canvas's two-circle gradient), held to 0–1.
        /// </summary>
        public static float GradientAt(float x, float y)
        {
            const float X0 = -8f, Y0 = -10f, R0 = 1f, X1 = 0f, Y1 = 0f, R1 = 34f;
            float cdx = X1 - X0, cdy = Y1 - Y0, dr = R1 - R0;
            float pdx = x - X0, pdy = y - Y0;
            float a = (cdx * cdx) + (cdy * cdy) - (dr * dr);
            float b = (pdx * cdx) + (pdy * cdy) + (R0 * dr);
            float c = (pdx * pdx) + (pdy * pdy) - (R0 * R0);
            float best;
            if (Math.Abs(a) < 1e-6f)
            {
                best = c / (2f * b);
            }
            else
            {
                float disc = (b * b) - (a * c);
                if (disc < 0f)
                {
                    return 0f;
                }

                float root = (float)Math.Sqrt(disc);
                float t1 = (b + root) / a, t2 = (b - root) / a;
                best = float.NegativeInfinity;
                foreach (float w in new[] { t1, t2 })
                {
                    if (R0 + (w * dr) >= 0f && w > best)
                    {
                        best = w;
                    }
                }

                if (float.IsNegativeInfinity(best))
                {
                    return 0f;
                }
            }

            return Math.Clamp(best, 0f, 1f);
        }

        /// <summary>The particle's colour at gradient place <paramref name="w"/>: light at 0, its colour at 0.62, deep at 1.</summary>
        public static Rgba GradientColour(FrameParticle particle, float w) =>
            w <= 0.62f ? particle.Light.Mix(particle.Colour, w / 0.62f) : particle.Colour.Mix(particle.Deep, (w - 0.62f) / 0.38f);

        /// <summary>Whether a point (its own pixels about its centre) is inside the particle's outline.</summary>
        public static bool InsideParticle(FrameParticle particle, float x, float y)
        {
            if (particle.Shape == FrameParticleShape.Dew)
            {
                float dx = x / DewRadiusX, dy = y / DewRadiusY;
                return (dx * dx) + (dy * dy) <= 1f;
            }

            return Inside(PetalOutline, x, y);
        }

        /// <summary>
        /// The petal of the notes: from (0, 39) a cubic through (−38, 8), (−26, −49) to (0, −30), then one through (26, −49),
        /// (38, 8) back to (0, 39), as a polygon.
        /// </summary>
        public static readonly float[] PetalOutline = Cubics(new[] { 0f, 39f, -38f, 8f, -26f, -49f, 0f, -30f, 26f, -49f, 38f, 8f, 0f, 39f });

        /// <summary>
        /// The particle at scale 1 over ±(<see cref="FrameParticle.HalfWidth"/>, <see cref="FrameParticle.HalfHeight"/>),
        /// <paramref name="width"/> × <paramref name="height"/>: its outline (4 × 4 samples a pixel) filled with its radial
        /// gradient, straight alpha.
        /// </summary>
        public static byte[] ParticlePicture(FrameParticle particle, int width, int height)
        {
            var bytes = new byte[width * height * 4];
            float hw = particle.HalfWidth, hh = particle.HalfHeight;
            const int Sub = 4;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int inside = 0;
                    for (int sy = 0; sy < Sub; sy++)
                    {
                        for (int sx = 0; sx < Sub; sx++)
                        {
                            float px = -hw + ((x + ((sx + 0.5f) / Sub)) * 2f * hw / width);
                            float py = -hh + ((y + ((sy + 0.5f) / Sub)) * 2f * hh / height);
                            if (InsideParticle(particle, px, py))
                            {
                                inside++;
                            }
                        }
                    }

                    if (inside == 0)
                    {
                        continue;
                    }

                    float cx = -hw + ((x + 0.5f) * 2f * hw / width);
                    float cy = -hh + ((y + 0.5f) * 2f * hh / height);
                    Rgba c = GradientColour(particle, GradientAt(cx, cy));
                    int o = ((y * width) + x) * 4;
                    bytes[o] = c.R;
                    bytes[o + 1] = c.G;
                    bytes[o + 2] = c.B;
                    bytes[o + 3] = (byte)Math.Round(255f * inside / (Sub * Sub));
                }
            }

            return bytes;
        }

        private static float[] Cubics(float[] points)
        {
            // points: a start, then three points a curve.
            const int Segments = 24;
            var outline = new List<float>();
            for (int c = 0; c + 7 < points.Length; c += 6)
            {
                float x0 = points[c], y0 = points[c + 1], x1 = points[c + 2], y1 = points[c + 3];
                float x2 = points[c + 4], y2 = points[c + 5], x3 = points[c + 6], y3 = points[c + 7];
                for (int s = 0; s < Segments; s++)
                {
                    float t = s / (float)Segments, m = 1f - t;
                    outline.Add((m * m * m * x0) + (3f * m * m * t * x1) + (3f * m * t * t * x2) + (t * t * t * x3));
                    outline.Add((m * m * m * y0) + (3f * m * m * t * y1) + (3f * m * t * t * y2) + (t * t * t * y3));
                }
            }

            return outline.ToArray();
        }

        // ------------------------------------------------------------------ rasters

        /// <summary>
        /// The shine over the frame at the band's <paramref name="bandX"/>, <paramref name="width"/> × <paramref name="height"/>
        /// covering the whole picture: the shine colour where the band crosses the frame, its opacity the band's times the
        /// frame's own alpha (so it never lights the opening).
        /// </summary>
        public static byte[] ShineOverlay(byte[] frameAlpha, int alphaWidth, int alphaHeight, int width, int height, float bandX)
        {
            var bytes = new byte[width * height * 4];
            Rgba colour = C.FrameShine;
            float axis = (ShineAxisX * ShineAxisX) + (ShineAxisY * ShineAxisY);
            for (int y = 0; y < height; y++)
            {
                float py = (y + 0.5f) * Canvas / height;
                int ay = Math.Min(alphaHeight - 1, (int)(py * alphaHeight / Canvas));
                for (int x = 0; x < width; x++)
                {
                    float px = (x + 0.5f) * Canvas / width;
                    float u = (((px - bandX) * ShineAxisX) + (py * ShineAxisY)) / axis;
                    float a = ShineAlpha(u);
                    if (a <= 0f)
                    {
                        continue;
                    }

                    int ax = Math.Min(alphaWidth - 1, (int)(px * alphaWidth / Canvas));
                    float frame = frameAlpha[(ay * alphaWidth) + ax] / 255f;
                    int o = ((y * width) + x) * 4;
                    bytes[o] = colour.R;
                    bytes[o + 1] = colour.G;
                    bytes[o + 2] = colour.B;
                    bytes[o + 3] = (byte)Math.Round(255f * a * frame);
                }
            }

            return bytes;
        }

        /// <summary>
        /// The ruby's glow over <see cref="GlowBox"/>, <paramref name="width"/> × <paramref name="height"/>: from the centre's
        /// colour to the edge's by the distance, at most <see cref="GlowPeak"/> in the middle, times the frame's alpha; the
        /// pulse is the opacity it is drawn with.
        /// </summary>
        public static byte[] GlowOverlay(byte[] frameAlpha, int alphaWidth, int alphaHeight, int width, int height)
        {
            var bytes = new byte[width * height * 4];
            Rgba centre = C.FrameGlowCenter, edge = C.FrameGlowEdge;
            for (int y = 0; y < height; y++)
            {
                float py = GlowBox.Y + ((y + 0.5f) * GlowBox.H / height);
                for (int x = 0; x < width; x++)
                {
                    float px = GlowBox.X + ((x + 0.5f) * GlowBox.W / width);
                    float r = Math.Min(1f, (float)Math.Sqrt(((px - GlowX) * (px - GlowX)) + ((py - GlowY) * (py - GlowY))) / GlowRadius);
                    if (r >= 1f)
                    {
                        continue;
                    }

                    int ax = Math.Clamp((int)(px * alphaWidth / Canvas), 0, alphaWidth - 1);
                    int ay = Math.Clamp((int)(py * alphaHeight / Canvas), 0, alphaHeight - 1);
                    float frame = frameAlpha[(ay * alphaWidth) + ax] / 255f;
                    Rgba c = centre.Mix(edge, r);
                    int o = ((y * width) + x) * 4;
                    bytes[o] = c.R;
                    bytes[o + 1] = c.G;
                    bytes[o + 2] = c.B;
                    bytes[o + 3] = (byte)Math.Round(255f * GlowPeak * (1f - r) * frame);
                }
            }

            return bytes;
        }

        /// <summary>The sparkle's picture box about its centre, half its sides in the picture's pixels (the star and its halo).</summary>
        public static (float HalfWidth, float HalfHeight) StarHalf => (SparkleHalfWidth + (2f * SparkleHalo), SparkleHalfHeight + (2f * SparkleHalo));

        /// <summary>
        /// The four-pointed star of the notes (M 0 -55 Q 4 -4 40 0 Q 4 4 0 55 Q -4 4 -40 0 Q -4 -4 0 -55 Z) in its pale colour
        /// over a soft golden halo, <paramref name="width"/> × <paramref name="height"/> over <see cref="StarHalf"/>.
        /// </summary>
        public static byte[] Star(int width, int height)
        {
            var (hw, hh) = StarHalf;
            float[] outline = StarOutline();
            var coverage = new float[width * height];
            const int Sub = 4;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int inside = 0;
                    for (int sy = 0; sy < Sub; sy++)
                    {
                        for (int sx = 0; sx < Sub; sx++)
                        {
                            float px = -hw + ((x + ((sx + 0.5f) / Sub)) * 2f * hw / width);
                            float py = -hh + ((y + ((sy + 0.5f) / Sub)) * 2f * hh / height);
                            if (Inside(outline, px, py))
                            {
                                inside++;
                            }
                        }
                    }

                    coverage[(y * width) + x] = inside / (float)(Sub * Sub);
                }
            }

            float sigma = SparkleHalo * 0.5f * width / (2f * hw);
            float[] halo = Blur(coverage, width, height, Math.Max(0.5f, sigma));
            var bytes = new byte[width * height * 4];
            Rgba star = C.FrameSparkle, glow = C.FrameSparkleGlow;
            for (int i = 0; i < coverage.Length; i++)
            {
                float body = coverage[i];
                float soft = Math.Min(1f, halo[i] * 1.6f) * 0.85f;
                float a = body + (soft * (1f - body));
                if (a <= 0f)
                {
                    continue;
                }

                // The star over its halo (straight alpha).
                float share = body / a;
                bytes[i * 4] = (byte)Math.Round((star.R * share) + (glow.R * (1f - share)));
                bytes[(i * 4) + 1] = (byte)Math.Round((star.G * share) + (glow.G * (1f - share)));
                bytes[(i * 4) + 2] = (byte)Math.Round((star.B * share) + (glow.B * (1f - share)));
                bytes[(i * 4) + 3] = (byte)Math.Round(255f * Math.Min(1f, a));
            }

            return bytes;
        }

        /// <summary>A paw print in <paramref name="colour"/>, <paramref name="size"/> square over ±<see cref="PawHalf"/>, its edge smoothed.</summary>
        public static byte[] Paw(int size, Rgba colour)
        {
            var bytes = new byte[size * size * 4];
            const int Sub = 4;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int inside = 0;
                    for (int sy = 0; sy < Sub; sy++)
                    {
                        for (int sx = 0; sx < Sub; sx++)
                        {
                            float px = -PawHalf + ((x + ((sx + 0.5f) / Sub)) * 2f * PawHalf / size);
                            float py = -PawHalf + ((y + ((sy + 0.5f) / Sub)) * 2f * PawHalf / size);
                            for (int e = 0; e < PawEllipses.Length; e += 4)
                            {
                                float dx = (px - PawEllipses[e]) / PawEllipses[e + 2];
                                float dy = (py - PawEllipses[e + 1]) / PawEllipses[e + 3];
                                if ((dx * dx) + (dy * dy) <= 1f)
                                {
                                    inside++;
                                    break;
                                }
                            }
                        }
                    }

                    if (inside == 0)
                    {
                        continue;
                    }

                    int o = ((y * size) + x) * 4;
                    bytes[o] = colour.R;
                    bytes[o + 1] = colour.G;
                    bytes[o + 2] = colour.B;
                    bytes[o + 3] = (byte)Math.Round(colour.A * inside / (float)(Sub * Sub));
                }
            }

            return bytes;
        }

        private static float[] StarOutline()
        {
            // The notes' path: four quadratic curves from tip to tip.
            float[] tips = { 0f, -55f, 40f, 0f, 0f, 55f, -40f, 0f };
            float[] controls = { 4f, -4f, 4f, 4f, -4f, 4f, -4f, -4f };
            const int Segments = 16;
            var points = new List<float>();
            for (int c = 0; c < 4; c++)
            {
                float x0 = tips[c * 2], y0 = tips[(c * 2) + 1];
                float x2 = tips[((c + 1) % 4) * 2], y2 = tips[(((c + 1) % 4) * 2) + 1];
                float x1 = controls[c * 2], y1 = controls[(c * 2) + 1];
                for (int s = 0; s < Segments; s++)
                {
                    float t = s / (float)Segments, m = 1f - t;
                    points.Add((m * m * x0) + (2f * m * t * x1) + (t * t * x2));
                    points.Add((m * m * y0) + (2f * m * t * y1) + (t * t * y2));
                }
            }

            return points.ToArray();
        }

        private static bool Inside(float[] polygon, float x, float y)
        {
            bool inside = false;
            int n = polygon.Length / 2;
            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                float xi = polygon[i * 2], yi = polygon[(i * 2) + 1], xj = polygon[j * 2], yj = polygon[(j * 2) + 1];
                if (((yi > y) != (yj > y)) && (x < ((xj - xi) * (y - yi) / (yj - yi)) + xi))
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        private static float[] Blur(float[] source, int width, int height, float sigma)
        {
            int radius = Math.Max(1, (int)Math.Ceiling(sigma * 3f));
            var kernel = new float[(radius * 2) + 1];
            float sum = 0f;
            for (int i = -radius; i <= radius; i++)
            {
                kernel[i + radius] = (float)Math.Exp(-(i * i) / (2f * sigma * sigma));
                sum += kernel[i + radius];
            }

            for (int i = 0; i < kernel.Length; i++)
            {
                kernel[i] /= sum;
            }

            var across = new float[source.Length];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float v = 0f;
                    for (int k = -radius; k <= radius; k++)
                    {
                        int xx = Math.Clamp(x + k, 0, width - 1);
                        v += source[(y * width) + xx] * kernel[k + radius];
                    }

                    across[(y * width) + x] = v;
                }
            }

            var down = new float[source.Length];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float v = 0f;
                    for (int k = -radius; k <= radius; k++)
                    {
                        int yy = Math.Clamp(y + k, 0, height - 1);
                        v += across[(yy * width) + x] * kernel[k + radius];
                    }

                    down[(y * width) + x] = v;
                }
            }

            return down;
        }
    }
}
