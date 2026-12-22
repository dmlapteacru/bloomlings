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

        /// <summary>A round drop of juice, stretched along its fall.</summary>
        Droplet,

        /// <summary>A ring spreading from where it rang: a tin's clank, a splash.</summary>
        Ring,

        /// <summary>A twinkle (a cross of two lines) or, with no height, a single ray.</summary>
        Spark,

        /// <summary>A soft puff of dust or sawdust, round, or flattened along the ground when its height is less than its width.</summary>
        Dust,

        /// <summary>A loose curl of thread lying where wool landed.</summary>
        Curl,
    }

    /// <summary>
    /// One piece of a break or a landing at a moment (<see cref="SlingshotPhysicsDebris.Pieces"/>), in cells from the break
    /// point (x right, y down as on the screen): its shape, its tone (0 the material's body colour, 1 its accent, 2 its light:
    /// sparkles, dust, a clank), its size, its turn, its alpha and a glint flashing over it as it turns.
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
        /// line its height, a flattened puff's height its height); a ray's height is 0; a curl's width its size, its height
        /// the thread's thickness.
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
    /// The physics slingshot's debris and landings (the owner's decisions of 2026-12-14, plan §4.6), engine-free and
    /// deterministic: what an item's end throws, at a moment after it, as a pure function of the style, a seed (the item's id),
    /// the time, the item's velocity and its size. A broken item pops in place: its pieces start over the place it stood, keep
    /// only <see cref="Inherit"/> of its velocity and a small spread, fall mostly straight down and fade where it was, never
    /// flung out like a blast (glass and porcelain into small shards with a sparkle or two, fruit into drops, clay into chunks
    /// and a little dust, wood into sticks). What never breaks lands whole on the floor in front of the table: tin with a small
    /// white ring and a couple of sparks round its middle, rubber with a soft squash puff, wool with a soft puff and a loose
    /// curl of thread, mossy stone with dust and a few small chips; a landing's pieces are placed from the ground under the
    /// item's middle. Everything fades out within <see cref="DebrisSeconds"/>.
    /// </summary>
    public static class SlingshotPhysicsDebris
    {
        /// <summary>The longest a break's debris or a landing shows, and a hard landing's dust puff.</summary>
        public const float DebrisSeconds = 0.9f, PuffSeconds = 0.4f;

        /// <summary>The pieces' fall (cells a second squared, y down) and the share of the item's velocity they keep.</summary>
        public const float Gravity = 9f, Inherit = 0.12f;

        /// <summary>How long a piece takes to fade out at the end of its life.</summary>
        private const float Fade = 0.22f;

        /// <summary>Whether a style is a landing of something whole (its pieces placed from the ground under the item's middle) rather than a break.</summary>
        public static bool IsLanding(PhysicsBreak style) =>
            style == PhysicsBreak.Clank || style == PhysicsBreak.Bounce || style == PhysicsBreak.Flop || style == PhysicsBreak.Thud;

        /// <summary>
        /// The pieces of a <paramref name="style"/> end <paramref name="since"/> seconds after it, for the item
        /// <paramref name="seed"/> moving at (<paramref name="vx"/>, <paramref name="vy"/>) cells a second as it ended (screen
        /// directions, y down), <paramref name="width"/> × <paramref name="height"/> cells: none before it or after
        /// <see cref="DebrisSeconds"/>. A break's pieces are placed from the item's middle, a landing's (see
        /// <see cref="IsLanding"/>) from the ground under it. The same arguments always give the same pieces.
        /// </summary>
        public static IEnumerable<DebrisPiece> Pieces(PhysicsBreak style, int seed, float since, float vx, float vy, float width = 0.6f, float height = 0.6f)
        {
            var pieces = new List<DebrisPiece>();
            Fill(pieces, style, seed, since, vx, vy, width, height);
            return pieces;
        }

        /// <summary>
        /// <see cref="Pieces"/> into a list the page keeps (cleared first), so a frame's debris builds nothing new: the same
        /// pieces in the same order.
        /// </summary>
        public static void Fill(List<DebrisPiece> pieces, PhysicsBreak style, int seed, float since, float vx, float vy, float width = 0.6f, float height = 0.6f)
        {
            pieces.Clear();
            if (since < 0f || since > DebrisSeconds || float.IsNaN(since))
            {
                return;
            }

            float ix = vx * Inherit, iy = vy * Inherit;
            float w = Math.Max(0.2f, Math.Min(1.2f, width)), h = Math.Max(0.12f, Math.Min(1.3f, height));
            switch (style)
            {
                case PhysicsBreak.Shatter:
                    Shatter(pieces, seed, since, ix, iy, w, h);
                    break;
                case PhysicsBreak.Splat:
                    Splat(pieces, seed, since, ix, iy, w, h);
                    break;
                case PhysicsBreak.Crumble:
                    Crumble(pieces, seed, since, ix, iy, w, h);
                    break;
                case PhysicsBreak.Splinter:
                    Splinter(pieces, seed, since, ix, iy, w, h);
                    break;
                case PhysicsBreak.Clank:
                    Clank(pieces, seed, since, w, h);
                    break;
                case PhysicsBreak.Bounce:
                    Squash(pieces, seed, since, w);
                    break;
                case PhysicsBreak.Flop:
                    Flop(pieces, seed, since, w);
                    break;
                default:
                    Thud(pieces, seed, since, w);
                    break;
            }
        }

        /// <summary>How long a knock's glint shows.</summary>
        public const float GlintSeconds = 0.22f;

        /// <summary>
        /// The glint where the acorn rings off stone or tin (its place the middle), <paramref name="strength"/> 0–1: a few short
        /// sparks thrown out round it, the harder the knock the more and the farther, into a list the page keeps (cleared first).
        /// </summary>
        public static void FillGlint(List<DebrisPiece> pieces, int seed, float since, float strength)
        {
            pieces.Clear();
            if (!(since >= 0f) || since > GlintSeconds || strength <= 0f)
            {
                return;
            }

            float u = since / GlintSeconds, s = Math.Min(1f, strength), ease = 1f - ((1f - u) * (1f - u));
            int sparks = 3 + (int)(3f * s);
            for (int i = 1; i <= sparks; i++)
            {
                float angle = Up + (((i - 0.5f) / sparks) - 0.5f + ((Hash(seed, 110 + i, 1) - 0.5f) * 0.2f)) * 4.2f;
                float reach = (0.08f + (0.3f * s * (0.7f + (0.6f * Hash(seed, 110 + i, 2))))) * ease;
                float size = (0.07f + (0.08f * s)) * (1f - u);
                pieces.Add(new DebrisPiece(DebrisShape.Spark, 2, Cos(angle) * reach, Sin(angle) * reach, size, size, (angle * 180f / (float)Math.PI) + 45f, 1f - (u * u), 1f));
            }
        }

        /// <summary>Small sharp shards over the place it stood, dropping and glinting as they turn, and a sparkle or two.</summary>
        private static void Shatter(List<DebrisPiece> pieces, int seed, float t, float ix, float iy, float w, float h)
        {
            int count = 9 + (int)(Hash(seed, 0, 1) * 4f);
            for (int i = 1; i <= count; i++)
            {
                float life = 0.42f + (Hash(seed, i, 3) * 0.26f);
                if (t > life)
                {
                    continue;
                }

                (float x, float y) = Drop(seed, i, t, ix, iy, w, h, 0.5f);
                float width = (0.09f + (Hash(seed, i, 6) * 0.09f)) * (0.6f + (0.6f * w));
                float height = width * (0.45f + (Hash(seed, i, 7) * 0.35f));
                float turn = (Hash(seed, i, 8) * 360f) + (Spin(seed, i, 160f, 220f) * t);
                float glint = (float)Math.Pow(Math.Abs(Math.Sin(turn * Math.PI / 90.0)), 14.0);
                pieces.Add(new DebrisPiece(DebrisShape.Shard, i % 3 == 0 ? 1 : 0, x, y, width, height, turn, FadeOut(t, life), glint));
            }

            int sparkles = 2 + (int)(Hash(seed, 0, 2) * 2f);
            for (int i = 1; i <= sparkles; i++)
            {
                float life = 0.26f + (Hash(seed, 40 + i, 1) * 0.14f);
                float delay = Hash(seed, 40 + i, 2) * 0.1f;
                float u = (t - delay) / life;
                if (u < 0f || u > 1f)
                {
                    continue;
                }

                float x = (Hash(seed, 40 + i, 3) - 0.5f) * w * 0.8f;
                float y = (Hash(seed, 40 + i, 4) - 0.5f) * h * 0.7f;
                float size = (0.12f + (Hash(seed, 40 + i, 5) * 0.08f)) * Sin(u * (float)Math.PI);
                pieces.Add(new DebrisPiece(DebrisShape.Spark, 2, x, y, size, size, (Hash(seed, 40 + i, 6) * 90f) + (t * 120f), 1f, 1f));
            }
        }

        /// <summary>A little wet ring where it burst, drops of juice falling from where it was, two bits of the fruit.</summary>
        private static void Splat(List<DebrisPiece> pieces, int seed, float t, float ix, float iy, float w, float h)
        {
            const float RingLife = 0.24f;
            if (t <= RingLife)
            {
                float u = t / RingLife;
                float ease = 1f - ((1f - u) * (1f - u));
                pieces.Add(new DebrisPiece(DebrisShape.Ring, 1, 0f, 0f, (w * 0.5f) + (w * 0.5f * ease), (0.05f * (1f - u)) + 0.015f, 0f, 0.7f * (1f - u), 0f));
            }

            for (int i = 1; i <= 2; i++)
            {
                float life = 0.6f + (Hash(seed, 70 + i, 1) * 0.15f);
                if (t > life)
                {
                    continue;
                }

                float side = i == 1 ? -1f : 1f;
                (float x, float y) = Fly((side * 0.35f) + ix, -0.5f + iy, t, 0.4f, Gravity);
                x += side * w * 0.15f;
                float width = (0.13f + (Hash(seed, 70 + i, 4) * 0.05f)) * (0.6f + (0.6f * w));
                float turn = (Hash(seed, 70 + i, 5) * 360f) + (side * 160f * t);
                pieces.Add(new DebrisPiece(DebrisShape.Chunk, i == 1 ? 1 : 0, x, y, width, width * 0.8f, turn, FadeOut(t, life), 0f));
            }

            int drops = 7 + (int)(Hash(seed, 0, 6) * 3f);
            for (int i = 1; i <= drops; i++)
            {
                float life = 0.45f + (Hash(seed, i, 31) * 0.2f);
                if (t > life)
                {
                    continue;
                }

                // Out a little from the burst, then down: stretched along the way it falls now.
                float angle = Up + ((Hash(seed, i, 32) - 0.5f) * 2.6f);
                float speed = 0.5f + (Hash(seed, i, 33) * 0.7f);
                float dvx = (Cos(angle) * speed) + ix, dvy = (Sin(angle) * speed) + iy;
                const float Drag = 0.6f;
                (float x, float y) = Fly(dvx, dvy, t, Drag, Gravity);
                x += (Hash(seed, i, 35) - 0.5f) * w * 0.4f;
                y += (Hash(seed, i, 36) - 0.5f) * h * 0.3f;
                float decay = (float)Math.Exp(-Drag * t);
                float nvx = dvx * decay, nvy = (Gravity / Drag) + ((dvy - (Gravity / Drag)) * decay);
                float now = (float)Math.Sqrt((nvx * nvx) + (nvy * nvy));
                float size = 0.05f + (Hash(seed, i, 34) * 0.06f);
                float turn = (float)(Math.Atan2(nvy, nvx) * 180.0 / Math.PI);
                pieces.Add(new DebrisPiece(DebrisShape.Droplet, i % 3 == 0 ? 1 : 0, x, y, size * (1f + (0.15f * now)), size, turn, FadeOut(t, life), 0f));
            }
        }

        /// <summary>A little dust where it stood, a few chunks and crumbs dropping and tumbling slowly.</summary>
        private static void Crumble(List<DebrisPiece> pieces, int seed, float t, float ix, float iy, float w, float h)
        {
            // The dust first, so the chunks show over it.
            for (int i = 1; i <= 3; i++)
            {
                float life = 0.5f + (Hash(seed, 60 + i, 1) * 0.2f);
                if (t > life)
                {
                    continue;
                }

                float u = t / life;
                float x = (Hash(seed, 60 + i, 2) - 0.5f) * w * 0.7f;
                float y = ((Hash(seed, 60 + i, 3) - 0.3f) * h * 0.5f) - (0.15f * u);
                float size = (0.2f + (Hash(seed, 60 + i, 4) * 0.12f)) * (0.7f + (0.5f * w)) * (1f + (0.8f * (float)Math.Sqrt(u)));
                pieces.Add(new DebrisPiece(DebrisShape.Dust, 2, x, y, size, size, 0f, 0.5f * (1f - u) * (1f - u), 0f));
            }

            int chunks = 4 + (int)(Hash(seed, 0, 3) * 3f);
            for (int i = 1; i <= chunks; i++)
            {
                float life = 0.5f + (Hash(seed, i, 11) * 0.2f);
                if (t > life)
                {
                    continue;
                }

                (float x, float y) = Drop(seed, i + 10, t, ix, iy, w, h, 0.4f);
                float width = (0.12f + (Hash(seed, i, 16) * 0.1f)) * (0.6f + (0.6f * w));
                float height = width * (0.65f + (Hash(seed, i, 17) * 0.3f));
                float turn = (Hash(seed, i, 18) * 360f) + (Spin(seed, i, 60f, 120f) * t);
                pieces.Add(new DebrisPiece(DebrisShape.Chunk, i % 2, x, y, width, height, turn, FadeOut(t, life), 0f));
            }

            for (int i = 1; i <= 4; i++)
            {
                float life = 0.42f + (Hash(seed, 20 + i, 1) * 0.2f);
                if (t > life)
                {
                    continue;
                }

                (float x, float y) = Drop(seed, i + 20, t, ix, iy, w, h, 0.6f);
                float size = 0.045f + (Hash(seed, 20 + i, 4) * 0.035f);
                pieces.Add(new DebrisPiece(DebrisShape.Chunk, 1, x, y, size, size * 0.8f, (Hash(seed, 20 + i, 5) * 360f) + (t * 160f), FadeOut(t, life), 0f));
            }
        }

        /// <summary>Sticks of wood dropping from where it stood and turning slowly, a few light chips and a breath of sawdust.</summary>
        private static void Splinter(List<DebrisPiece> pieces, int seed, float t, float ix, float iy, float w, float h)
        {
            for (int i = 1; i <= 2; i++)
            {
                float life = 0.45f + (Hash(seed, 60 + i, 1) * 0.15f);
                if (t > life)
                {
                    continue;
                }

                float u = t / life;
                float side = i == 1 ? -1f : 1f;
                float x = side * w * 0.2f * (1f + (0.5f * u));
                float y = (h * 0.15f) - (0.12f * u);
                float size = (0.18f + (Hash(seed, 60 + i, 2) * 0.08f)) * (0.7f + (0.5f * w)) * (1f + (0.8f * (float)Math.Sqrt(u)));
                pieces.Add(new DebrisPiece(DebrisShape.Dust, 2, x, y, size, size, 0f, 0.4f * (1f - u) * (1f - u), 0f));
            }

            int sticks = 5 + (int)(Hash(seed, 0, 4) * 3f);
            for (int i = 1; i <= sticks; i++)
            {
                float life = 0.5f + (Hash(seed, i, 21) * 0.2f);
                if (t > life)
                {
                    continue;
                }

                (float x, float y) = Drop(seed, i + 30, t, ix, iy, w, h, 0.45f);
                float length = (0.18f + (Hash(seed, i, 26) * 0.16f)) * (0.6f + (0.5f * w));
                float thick = 0.045f + (Hash(seed, i, 27) * 0.025f);
                float turn = (Hash(seed, i, 28) * 180f) + (Spin(seed, i, 90f, 160f) * t);
                pieces.Add(new DebrisPiece(DebrisShape.Splinter, i % 3 == 0 ? 1 : 0, x, y, length, thick, turn, FadeOut(t, life), 0f));
            }

            for (int i = 1; i <= 3; i++)
            {
                float life = 0.42f + (Hash(seed, 30 + i, 1) * 0.2f);
                if (t > life)
                {
                    continue;
                }

                (float x, float y) = Drop(seed, i + 40, t, ix, iy, w, h, 0.6f);
                float size = 0.06f + (Hash(seed, 30 + i, 4) * 0.03f);
                pieces.Add(new DebrisPiece(DebrisShape.Chunk, 1, x, y, size, size * 0.75f, (Hash(seed, 30 + i, 5) * 360f) + (t * 200f), FadeOut(t, life), 0f));
            }
        }

        /// <summary>Tin rings: one small white ring spreading round its middle (half its height over the ground) and a couple of sparks.</summary>
        private static void Clank(List<DebrisPiece> pieces, int seed, float t, float w, float h)
        {
            float middle = -h / 2f;
            const float RingLife = 0.42f;
            float u = t / RingLife;
            if (u <= 1f)
            {
                float ease = 1f - ((1f - u) * (1f - u));
                float size = (Math.Max(w, h) * 0.3f) + (0.3f * ease);
                pieces.Add(new DebrisPiece(DebrisShape.Ring, 2, 0f, middle, size, (0.06f * (1f - u)) + 0.015f, 0f, 1f - u, 0f));
            }

            for (int i = 1; i <= 2; i++)
            {
                float life = 0.3f + (Hash(seed, 50 + i, 1) * 0.12f);
                float delay = 0.02f + (Hash(seed, 50 + i, 2) * 0.06f);
                float v = (t - delay) / life;
                if (v < 0f || v > 1f)
                {
                    continue;
                }

                float angle = Up + ((i == 1 ? -0.6f : 0.6f) * (0.5f + Hash(seed, 50 + i, 3)));
                float reach = (Math.Max(w, h) * 0.3f) + (0.12f * v);
                float size = (0.14f + (Hash(seed, 50 + i, 5) * 0.06f)) * Sin(v * (float)Math.PI);
                pieces.Add(new DebrisPiece(DebrisShape.Spark, 1, Cos(angle) * reach, middle + (Sin(angle) * reach), size, size, 45f, 1f, 1f));
            }
        }

        /// <summary>Rubber lands with a soft squash puff: flattened puffs pressed out along the ground to both sides.</summary>
        private static void Squash(List<DebrisPiece> pieces, int seed, float t, float w)
        {
            const float Life = 0.42f;
            float u = t / Life;
            if (u > 1f)
            {
                return;
            }

            float ease = 1f - ((1f - u) * (1f - u));
            float alpha = 0.9f * (1f - (u * u));
            for (int side = -1; side <= 1; side++)
            {
                float x = side * ((w * 0.35f) + (w * 0.5f * ease));
                float size = (side == 0 ? w * 0.85f : w * 0.5f) * (0.8f + (0.5f * ease));
                float height = size * (0.42f + (0.06f * Hash(seed, 80 + side, 1)));
                pieces.Add(new DebrisPiece(DebrisShape.Dust, 2, x, -height * 0.4f, size, height, 0f, side == 0 ? alpha * 0.8f : alpha, 0f));
            }
        }

        /// <summary>Wool lands softly: a few slow puffs and a loose curl of its thread lying on the ground.</summary>
        private static void Flop(List<DebrisPiece> pieces, int seed, float t, float w)
        {
            for (int i = 0; i < 3; i++)
            {
                float life = 0.5f + (Hash(seed, 85 + i, 1) * 0.12f);
                float u = t / life;
                if (u > 1f)
                {
                    continue;
                }

                float x = (i - 1) * ((w * 0.35f) + (0.12f * u));
                float size = (0.22f + (Hash(seed, 85 + i, 2) * 0.08f)) * (1f + (0.7f * (float)Math.Sqrt(u)));
                pieces.Add(new DebrisPiece(DebrisShape.Dust, 2, x, -(size * 0.4f) - (0.06f * u), size, size * 0.8f, 0f, 0.8f * (1f - u) * (1f - u), 0f));
            }

            const float CurlLife = 0.85f;
            if (t <= CurlLife)
            {
                float side = Hash(seed, 89, 1) < 0.5f ? -1f : 1f;
                float u = t / CurlLife;
                float size = w * (0.7f + (0.1f * u));
                pieces.Add(new DebrisPiece(DebrisShape.Curl, 0, side * w * 0.55f, -size * 0.08f, size, 0.028f, side * 4f * u, FadeOut(t, CurlLife), 0f));
            }
        }

        /// <summary>Mossy stone thuds down: dust rolling out along the ground and a few small chips hopping low and settling.</summary>
        private static void Thud(List<DebrisPiece> pieces, int seed, float t, float w)
        {
            for (int i = 0; i < 4; i++)
            {
                float life = 0.5f + (Hash(seed, 90 + i, 1) * 0.15f);
                float u = t / life;
                if (u > 1f)
                {
                    continue;
                }

                float side = i < 2 ? -1f : 1f;
                float ease = 1f - ((1f - u) * (1f - u));
                float x = side * ((w * (0.15f + (0.2f * (i % 2)))) + (0.45f * ease));
                float size = (0.24f + (Hash(seed, 90 + i, 2) * 0.1f)) * (0.8f + (0.6f * ease));
                pieces.Add(new DebrisPiece(DebrisShape.Dust, 2, x, -size * 0.35f, size, size * 0.7f, 0f, 0.85f * (1f - (u * u)), 0f));
            }

            int chips = 3 + (int)(Hash(seed, 0, 7) * 2f);
            for (int i = 1; i <= chips; i++)
            {
                float life = 0.5f + (Hash(seed, 95 + i, 1) * 0.15f);
                if (t > life)
                {
                    continue;
                }

                float side = i % 2 == 0 ? -1f : 1f;
                float vx = side * (0.5f + (Hash(seed, 95 + i, 2) * 0.7f));
                float vy = -(0.9f + (Hash(seed, 95 + i, 3) * 0.6f));
                (float x, float y) = Fly(vx, vy, t, 0.5f, 12f);
                x += side * w * 0.25f;
                float size = 0.07f + (Hash(seed, 95 + i, 4) * 0.05f);

                // A chip settles on the ground, never falls through it.
                y = Math.Min(y, -size * 0.4f);
                pieces.Add(new DebrisPiece(DebrisShape.Chunk, i % 2, x, y, size, size * 0.8f, (Hash(seed, 95 + i, 5) * 360f) + (side * 240f * Math.Min(t, 0.25f)), FadeOut(t, life), 0f));
            }
        }

        /// <summary>
        /// Where piece <paramref name="i"/> of a pop is <paramref name="t"/> seconds on: it starts somewhere over the place the
        /// item stood (<paramref name="w"/> × <paramref name="h"/> cells), hops up a little at most, and falls; it keeps the
        /// item's inherited velocity, with a spread of <paramref name="spread"/> cells a second.
        /// </summary>
        private static (float X, float Y) Drop(int seed, int i, float t, float ix, float iy, float w, float h, float spread)
        {
            float x0 = (Hash(seed, i, 4) - 0.5f) * w * 0.75f;
            float y0 = (Hash(seed, i, 5) - 0.5f) * h * 0.7f;
            float vx = ((Hash(seed, i, 1) - 0.5f) * 2f * spread) + ix;
            float vy = -(0.15f + (Hash(seed, i, 2) * 0.55f)) + iy;
            (float x, float y) = Fly(vx, vy, t, 0.8f, Gravity);
            return (x0 + x, y0 + y);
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
