using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>What a piece of debris looks like (<see cref="DebrisPiece"/>): the painter picks its picture from it.</summary>
    public enum DebrisShape
    {
        /// <summary>A sharp sliver of glass or porcelain.</summary>
        Shard,

        /// <summary>A lump of clay or stone, a chip of wood, a bit of apple.</summary>
        Chunk,

        /// <summary>A long thin stick of wood with pointed ends.</summary>
        Splinter,

        /// <summary>A round drop of juice, stretched along its flight.</summary>
        Droplet,

        /// <summary>A ring spreading from the break: a tin's clang, a splash.</summary>
        Ring,

        /// <summary>A twinkle (a cross of two lines) or, with no height, a single ray of a clang's star.</summary>
        Spark,

        /// <summary>A soft round puff of dust or sawdust.</summary>
        Dust,
    }

    /// <summary>
    /// One piece of a break at a moment (<see cref="SlingshotPhysicsDebris.Pieces"/>), in cells from the break point (x right,
    /// y down as on the screen): its shape, its tone (0 the material's body colour, 1 its accent, 2 its light: sparkles, dust,
    /// a clang), its size, its turn, its alpha and a glint flashing over it as it turns.
    /// </summary>
    public readonly struct DebrisPiece
    {
        public DebrisPiece(DebrisShape shape, int tone, float x, float y, float width, float height, float turn, float alpha, float glint)
        {
            Shape = shape;
            Tone = tone;
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Turn = turn;
            Alpha = alpha;
            Glint = glint;
        }

        public DebrisShape Shape { get; }

        /// <summary>0 the material's body colour, 1 its accent, 2 its light.</summary>
        public int Tone { get; }

        /// <summary>The piece's middle, in cells from the break point (x right, y down).</summary>
        public float X { get; }

        public float Y { get; }

        /// <summary>
        /// The piece's length along its turn and its thickness, in cells; a ring's and a puff's diameter is its width (a ring's
        /// line its height); a ray's height is 0.
        /// </summary>
        public float Width { get; }

        public float Height { get; }

        /// <summary>Degrees, clockwise on the screen.</summary>
        public float Turn { get; }

        /// <summary>0–1: it fades out before its life ends.</summary>
        public float Alpha { get; }

        /// <summary>0–1: a shard catching the light as it turns.</summary>
        public float Glint { get; }
    }

    /// <summary>
    /// The physics slingshot's debris (the owner's ask of 2026-12-13: spectacular breaks), engine-free and deterministic: what a
    /// break of each style throws, at a moment after it, as a pure function of the style, a seed (the item's id), the time and
    /// the item's velocity as it broke (its pieces keep about 40 % of it). Glass and porcelain shatter into many small sharp
    /// shards flung fast with a few sparkles; clay and stone crumble into a few big chunks with crumbs and a dust cloud; wood
    /// splinters into long thin spinning sticks; tin only dents, with a clang's ring and star; fruit splats into droplets.
    /// Everything falls under gravity (dust drifts and rises a little) and fades out within <see cref="DebrisSeconds"/>.
    /// </summary>
    public static class SlingshotPhysicsDebris
    {
        /// <summary>The longest a break's debris shows, and a hard landing's dust puff.</summary>
        public const float DebrisSeconds = 0.9f, PuffSeconds = 0.4f;

        /// <summary>The fall's pull (cells a second squared, y down) and the share of the item's velocity its pieces keep.</summary>
        public const float Gravity = 9f, Inherit = 0.4f;

        /// <summary>How long a piece takes to fade out at the end of its life.</summary>
        private const float Fade = 0.28f;

        /// <summary>
        /// The pieces of a <paramref name="style"/> break <paramref name="since"/> seconds after it, for the item
        /// <paramref name="seed"/> moving at (<paramref name="vx"/>, <paramref name="vy"/>) cells a second as it broke (screen
        /// directions, y down): none before the break or after <see cref="DebrisSeconds"/>. The same arguments always give the
        /// same pieces.
        /// </summary>
        public static IEnumerable<DebrisPiece> Pieces(PhysicsBreak style, int seed, float since, float vx, float vy)
        {
            var pieces = new List<DebrisPiece>();
            if (since < 0f || since > DebrisSeconds || float.IsNaN(since))
            {
                return pieces;
            }

            float ix = vx * Inherit, iy = vy * Inherit;
            switch (style)
            {
                case PhysicsBreak.Shatter:
                    Shatter(pieces, seed, since, ix, iy);
                    break;
                case PhysicsBreak.Crumble:
                    Crumble(pieces, seed, since, ix, iy);
                    break;
                case PhysicsBreak.Splinter:
                    Splinter(pieces, seed, since, ix, iy);
                    break;
                case PhysicsBreak.Clank:
                    Dent(pieces, seed, since, ix, iy);
                    break;
                case PhysicsBreak.Thud:
                    Crumble(pieces, seed, since, ix, iy);
                    break;
                case PhysicsBreak.Splat:
                    Splat(pieces, seed, since, ix, iy);
                    break;
                default:
                    // Rubber bounces and wool flops away whole: no pieces (the page shows its landing's dust).
                    break;
            }

            return pieces;
        }

        /// <summary>Many small sharp shards flung fast and glinting as they spin, and a few sparkles where it broke.</summary>
        private static void Shatter(List<DebrisPiece> pieces, int seed, float t, float ix, float iy)
        {
            int count = 10 + (int)(Hash(seed, 0, 1) * 5f);
            for (int i = 1; i <= count; i++)
            {
                float angle = Up + ((Hash(seed, i, 1) - 0.5f) * 2.9f);
                float speed = 2.6f + (Hash(seed, i, 2) * 2.8f);
                float life = 0.6f + (Hash(seed, i, 3) * 0.3f);
                if (t > life)
                {
                    continue;
                }

                (float x, float y) = Fly(Cos(angle) * speed + ix, Sin(angle) * speed + iy, t, 0.6f, Gravity);
                x += (Hash(seed, i, 4) - 0.5f) * 0.36f;
                y += (Hash(seed, i, 5) - 0.5f) * 0.4f;
                float width = 0.1f + (Hash(seed, i, 6) * 0.14f);
                float height = width * (0.45f + (Hash(seed, i, 7) * 0.35f));
                float turn = (Hash(seed, i, 8) * 360f) + (Spin(seed, i, 500f, 650f) * t);
                float glint = (float)Math.Pow(Math.Abs(Math.Sin(turn * Math.PI / 90.0)), 14.0);
                pieces.Add(new DebrisPiece(DebrisShape.Shard, i % 3 == 0 ? 1 : 0, x, y, width, height, turn, FadeOut(t, life), glint));
            }

            int sparkles = 3 + (int)(Hash(seed, 0, 2) * 2f);
            for (int i = 1; i <= sparkles; i++)
            {
                float life = 0.32f + (Hash(seed, 40 + i, 1) * 0.2f);
                float delay = Hash(seed, 40 + i, 2) * 0.08f;
                float u = (t - delay) / life;
                if (u < 0f || u > 1f)
                {
                    continue;
                }

                float angle = Hash(seed, 40 + i, 3) * 2f * (float)Math.PI;
                (float x, float y) = Fly((Cos(angle) * 1.4f) + ix, (Sin(angle) * 1.4f) + iy, t - delay, 3f, 0f);
                float size = (0.2f + (Hash(seed, 40 + i, 4) * 0.12f)) * Sin(u * (float)Math.PI);
                pieces.Add(new DebrisPiece(DebrisShape.Spark, 2, x, y, size, size, (Hash(seed, 40 + i, 5) * 90f) + (t * 200f), 1f, 1f));
            }
        }

        /// <summary>A few big chunks tumbling, small crumbs, and a dust cloud drifting up and spreading.</summary>
        private static void Crumble(List<DebrisPiece> pieces, int seed, float t, float ix, float iy)
        {
            // The dust first, so the chunks show over it.
            int puffs = 5;
            for (int i = 1; i <= puffs; i++)
            {
                float life = 0.6f + (Hash(seed, 60 + i, 1) * 0.3f);
                if (t > life)
                {
                    continue;
                }

                float angle = Up + ((Hash(seed, 60 + i, 2) - 0.5f) * 4.2f);
                float speed = 0.5f + (Hash(seed, 60 + i, 3) * 0.9f);
                (float x, float y) = Fly((Cos(angle) * speed) + (ix * 0.5f), (Sin(angle) * speed) + (iy * 0.5f), t, 3.5f, -0.6f);
                float u = t / life;
                float size = (0.3f + (Hash(seed, 60 + i, 4) * 0.16f)) * (1f + (1.5f * (float)Math.Sqrt(u)));
                pieces.Add(new DebrisPiece(DebrisShape.Dust, 2, x, y + 0.1f, size, size, 0f, 0.55f * (1f - u) * (1f - u), 0f));
            }

            int chunks = 3 + (int)(Hash(seed, 0, 3) * 3f);
            for (int i = 1; i <= chunks; i++)
            {
                float life = 0.75f + (Hash(seed, i, 11) * 0.15f);
                if (t > life)
                {
                    continue;
                }

                float angle = Up + ((Hash(seed, i, 12) - 0.5f) * 2.4f);
                float speed = 1.3f + (Hash(seed, i, 13) * 1.4f);
                (float x, float y) = Fly((Cos(angle) * speed) + ix, (Sin(angle) * speed) + iy, t, 0.2f, Gravity);
                x += (Hash(seed, i, 14) - 0.5f) * 0.3f;
                y += (Hash(seed, i, 15) - 0.5f) * 0.3f;
                float width = 0.2f + (Hash(seed, i, 16) * 0.14f);
                float height = width * (0.65f + (Hash(seed, i, 17) * 0.3f));
                float turn = (Hash(seed, i, 18) * 360f) + (Spin(seed, i, 120f, 260f) * t);
                pieces.Add(new DebrisPiece(DebrisShape.Chunk, i % 2, x, y, width, height, turn, FadeOut(t, life), 0f));
            }

            for (int i = 1; i <= 4; i++)
            {
                float life = 0.55f + (Hash(seed, 20 + i, 1) * 0.25f);
                if (t > life)
                {
                    continue;
                }

                float angle = Up + ((Hash(seed, 20 + i, 2) - 0.5f) * 3f);
                float speed = 1.8f + (Hash(seed, 20 + i, 3) * 1.2f);
                (float x, float y) = Fly((Cos(angle) * speed) + ix, (Sin(angle) * speed) + iy, t, 0.4f, Gravity);
                float size = 0.06f + (Hash(seed, 20 + i, 4) * 0.04f);
                pieces.Add(new DebrisPiece(DebrisShape.Chunk, 1, x, y, size, size * 0.8f, Hash(seed, 20 + i, 5) * 360f + (t * 300f), FadeOut(t, life), 0f));
            }
        }

        /// <summary>Long thin sticks spinning fast, a few light chips and a little sawdust.</summary>
        private static void Splinter(List<DebrisPiece> pieces, int seed, float t, float ix, float iy)
        {
            for (int i = 1; i <= 2; i++)
            {
                float life = 0.5f + (Hash(seed, 60 + i, 1) * 0.2f);
                if (t > life)
                {
                    continue;
                }

                float u = t / life;
                float side = i == 1 ? -1f : 1f;
                (float x, float y) = Fly((side * 0.7f) + (ix * 0.5f), -0.3f + (iy * 0.5f), t, 3f, -0.4f);
                float size = (0.24f + (Hash(seed, 60 + i, 2) * 0.1f)) * (1f + (1.2f * (float)Math.Sqrt(u)));
                pieces.Add(new DebrisPiece(DebrisShape.Dust, 2, x, y, size, size, 0f, 0.45f * (1f - u) * (1f - u), 0f));
            }

            int sticks = 5 + (int)(Hash(seed, 0, 4) * 3f);
            for (int i = 1; i <= sticks; i++)
            {
                float life = 0.7f + (Hash(seed, i, 21) * 0.2f);
                if (t > life)
                {
                    continue;
                }

                float angle = Up + ((Hash(seed, i, 22) - 0.5f) * 2.6f);
                float speed = 2f + (Hash(seed, i, 23) * 1.8f);
                (float x, float y) = Fly((Cos(angle) * speed) + ix, (Sin(angle) * speed) + iy, t, 0.4f, Gravity);
                x += (Hash(seed, i, 24) - 0.5f) * 0.4f;
                y += (Hash(seed, i, 25) - 0.5f) * 0.3f;
                float length = 0.32f + (Hash(seed, i, 26) * 0.28f);
                float thick = 0.055f + (Hash(seed, i, 27) * 0.03f);
                float turn = (Hash(seed, i, 28) * 180f) + (Spin(seed, i, 450f, 600f) * t);
                pieces.Add(new DebrisPiece(DebrisShape.Splinter, i % 3 == 0 ? 1 : 0, x, y, length, thick, turn, FadeOut(t, life), 0f));
            }

            for (int i = 1; i <= 3; i++)
            {
                float life = 0.55f + (Hash(seed, 30 + i, 1) * 0.2f);
                if (t > life)
                {
                    continue;
                }

                float angle = Up + ((Hash(seed, 30 + i, 2) - 0.5f) * 3f);
                float speed = 1.5f + (Hash(seed, 30 + i, 3) * 1f);
                (float x, float y) = Fly((Cos(angle) * speed) + ix, (Sin(angle) * speed) + iy, t, 0.4f, Gravity);
                float size = 0.07f + (Hash(seed, 30 + i, 4) * 0.03f);
                pieces.Add(new DebrisPiece(DebrisShape.Chunk, 2, x, y, size, size * 0.7f, (Hash(seed, 30 + i, 5) * 360f) + (t * 400f), FadeOut(t, life), 0f));
            }
        }

        /// <summary>No pieces: a clang, two white rings spreading and a star of rays bursting out, with a few twinkles.</summary>
        private static void Dent(List<DebrisPiece> pieces, int seed, float t, float ix, float iy)
        {
            float driftX = ix * t * 0.5f, driftY = iy * t * 0.5f;
            for (int ring = 0; ring < 2; ring++)
            {
                const float RingLife = 0.36f;
                float u = (t - (ring * 0.07f)) / RingLife;
                if (u < 0f || u > 1f)
                {
                    continue;
                }

                float ease = 1f - ((1f - u) * (1f - u));
                float size = 0.4f + ((ring == 0 ? 1.1f : 0.6f) * ease);
                pieces.Add(new DebrisPiece(DebrisShape.Ring, 2, driftX, driftY, size, (0.1f * (1f - u)) + 0.02f, 0f, 1f - u, 0f));
            }

            const float RayLife = 0.3f;
            float r = t / RayLife;
            if (r <= 1f)
            {
                int rays = 8;
                float start = Hash(seed, 0, 5) * 45f;
                float ease = 1f - ((1f - r) * (1f - r));
                for (int i = 0; i < rays; i++)
                {
                    float degrees = start + (i * 360f / rays);
                    float angle = degrees * (float)Math.PI / 180f;
                    float reach = (i % 2 == 0 ? 1f : 0.75f) * (0.3f + (0.75f * ease));
                    float length = (i % 2 == 0 ? 0.26f : 0.18f) * (1f - (0.6f * r));
                    pieces.Add(new DebrisPiece(DebrisShape.Spark, 1, driftX + (Cos(angle) * reach), driftY + (Sin(angle) * reach), length, 0f, degrees, 1f - (r * r), 0f));
                }
            }

            for (int i = 1; i <= 3; i++)
            {
                float life = 0.28f + (Hash(seed, 50 + i, 1) * 0.15f);
                float delay = 0.05f + (Hash(seed, 50 + i, 2) * 0.1f);
                float u = (t - delay) / life;
                if (u < 0f || u > 1f)
                {
                    continue;
                }

                float angle = Hash(seed, 50 + i, 3) * 2f * (float)Math.PI;
                float reach = 0.35f + (Hash(seed, 50 + i, 4) * 0.35f);
                float size = (0.16f + (Hash(seed, 50 + i, 5) * 0.08f)) * Sin(u * (float)Math.PI);
                pieces.Add(new DebrisPiece(DebrisShape.Spark, 2, driftX + (Cos(angle) * reach), driftY + (Sin(angle) * reach), size, size, 45f, 1f, 1f));
            }
        }

        /// <summary>A splash: a quick wet ring, round droplets of juice stretched along their flight, two bits of the fruit.</summary>
        private static void Splat(List<DebrisPiece> pieces, int seed, float t, float ix, float iy)
        {
            const float RingLife = 0.26f;
            if (t <= RingLife)
            {
                float u = t / RingLife;
                pieces.Add(new DebrisPiece(DebrisShape.Ring, 1, 0f, 0f, 0.25f + (0.6f * (1f - ((1f - u) * (1f - u)))), 0.07f * (1f - u) + 0.02f, 0f, 0.7f * (1f - u), 0f));
            }

            for (int i = 1; i <= 2; i++)
            {
                float life = 0.75f + (Hash(seed, 70 + i, 1) * 0.15f);
                if (t > life)
                {
                    continue;
                }

                float side = i == 1 ? -1f : 1f;
                float angle = Up + (side * (0.7f + (Hash(seed, 70 + i, 2) * 0.5f)));
                float speed = 1.2f + (Hash(seed, 70 + i, 3) * 0.7f);
                (float x, float y) = Fly((Cos(angle) * speed) + ix, (Sin(angle) * speed) + iy, t, 0.3f, Gravity);
                float width = 0.15f + (Hash(seed, 70 + i, 4) * 0.06f);
                float turn = (Hash(seed, 70 + i, 5) * 360f) + (side * 300f * t);
                pieces.Add(new DebrisPiece(DebrisShape.Chunk, 1, x, y, width, width * 0.8f, turn, FadeOut(t, life), 0f));
            }

            int drops = 7 + (int)(Hash(seed, 0, 6) * 3f);
            for (int i = 1; i <= drops; i++)
            {
                float life = 0.6f + (Hash(seed, i, 31) * 0.25f);
                if (t > life)
                {
                    continue;
                }

                float angle = Up + ((Hash(seed, i, 32) - 0.5f) * 2.9f);
                float speed = 1.6f + (Hash(seed, i, 33) * 2f);
                float dvx = (Cos(angle) * speed) + ix, dvy = (Sin(angle) * speed) + iy;
                const float Drag = 0.5f;
                (float x, float y) = Fly(dvx, dvy, t, Drag, Gravity);

                // Stretched along where it flies now.
                float decay = (float)Math.Exp(-Drag * t);
                float nvx = dvx * decay, nvy = (Gravity / Drag) + ((dvy - (Gravity / Drag)) * decay);
                float now = (float)Math.Sqrt((nvx * nvx) + (nvy * nvy));
                float size = 0.07f + (Hash(seed, i, 34) * 0.09f);
                float turn = (float)(Math.Atan2(nvy, nvx) * 180.0 / Math.PI);
                pieces.Add(new DebrisPiece(DebrisShape.Droplet, i % 3 == 0 ? 1 : 0, x, y, size * (1f + (0.12f * now)), size, turn, FadeOut(t, life), 0f));
            }
        }

        /// <summary>Straight up on the screen (y down).</summary>
        private const float Up = -(float)Math.PI / 2f;

        /// <summary>
        /// Where a piece thrown at (<paramref name="vx"/>, <paramref name="vy"/>) is after <paramref name="t"/> seconds, under
        /// <paramref name="gravity"/> (y down) with an air drag of <paramref name="drag"/> a second (0: none).
        /// </summary>
        private static (float X, float Y) Fly(float vx, float vy, float t, float drag, float gravity)
        {
            if (drag < 1e-3f)
            {
                return (vx * t, (vy * t) + (0.5f * gravity * t * t));
            }

            float slow = (1f - (float)Math.Exp(-drag * t)) / drag;
            float terminal = gravity / drag;
            return (vx * slow, (terminal * t) + ((vy - terminal) * slow));
        }

        /// <summary>A spin of <paramref name="least"/> to <paramref name="least"/> + <paramref name="more"/> degrees a second, either way.</summary>
        private static float Spin(int seed, int i, float least, float more) =>
            (Hash(seed, i, 90) < 0.5f ? -1f : 1f) * (least + (Hash(seed, i, 91) * more));

        /// <summary>Full until the last <see cref="Fade"/> of its life, then down to nothing.</summary>
        private static float FadeOut(float t, float life) => Math.Max(0f, Math.Min(1f, (life - t) / Fade));

        private static float Cos(float a) => (float)Math.Cos(a);

        private static float Sin(float a) => (float)Math.Sin(a);

        /// <summary>A number in [0, 1) from the seed, the piece and what it is for: the debris' only source of chance.</summary>
        private static float Hash(int seed, int piece, int salt)
        {
            unchecked
            {
                uint h = ((uint)seed * 0x9E3779B1u) ^ ((uint)piece * 0x85EBCA77u) ^ ((uint)salt * 0xC2B2AE3Du);
                h ^= h >> 16;
                h *= 0x7FEB352Du;
                h ^= h >> 15;
                h *= 0x846CA68Bu;
                h ^= h >> 16;
                return (h & 0xFFFFFFu) / 16777216f;
            }
        }
    }
}
