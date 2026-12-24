using System;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Variants;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Three more clearing styles (the owner's word of 2026-12-24: "come up with three more animations and show them, something
    /// interesting"), each one act of its own at the cube on a clock that runs on past the act (<see cref="ActTime"/>), so a
    /// saucer or a paper plane still flies off while its walker is already on its way home:
    /// <list type="bullet">
    /// <item><description>UFO: a little flying saucer with a green pilot swings in, its beam lifts the cube inside, and nearly the
    /// walker too, which hangs in the light, kicking, and plops down as the beam goes out;</description></item>
    /// <item><description>Ninja: a walker in a headband kicks its cube up, leaps through it with a flash of the blade, and only then
    /// the two halves slide apart;</description></item>
    /// <item><description>Paper Plane: the walker jumps its cube flat into a sheet, folds a plane of it and throws it, and the plane
    /// loops the loop and is off.</description></item>
    /// </list>
    /// Everything is as big as the walker (<see cref="ClearWalk.LiveScale"/>), so it reads on a level's small cubes too. Engine-free.
    /// </summary>
    public static partial class ClearLook
    {
        /// <summary>Whether a style is one of these three: it plays its own whole trip, in the Shop's preview and on a level alike.</summary>
        public static bool IsTrick(ClearStyle style) => style == ClearStyle.Ufo || style == ClearStyle.Ninja || style == ClearStyle.Plane;

        // The time since the walker reached its cube, in acts: 0 as it gets there, 1 at the act's end, on past it on the way home.
        private static float ActTime(ClearStyle style, in ClearWalk walk, float now)
        {
            if (walk.IsLive)
            {
                return (now - walk.ArriveAt) / Math.Max(1e-4f, walk.ClearAt + ClearStyles.Linger - walk.ArriveAt);
            }

            ClearLegs legs = ClearStyles.LegsOf(style, walk.Cells);
            float t = (now - walk.Start) * legs.Total / Math.Max(0.05f, walk.Arrival);
            return (t - legs.Out) / Math.Max(1e-4f, legs.Act);
        }

        private static void Trick(FxList list, ClearStyle style, in ClearWalk walk, Spot spot, float now)
        {
            // It stops a little before its cube, as Head Bonk does, so what happens to the cube is seen.
            float walker = WalkerSize * (_pop > 0f ? _pop : 1f);
            int segments = Math.Max(1, walk.Points.Count - 1);
            float end = Math.Max(0f, 1f - (Math.Min(StopCells, walker / 3f) / segments));
            (float x, float y) = Along(walk.Points, spot.Leg == Leg.Out ? spot.U * end : spot.Leg == Leg.Act ? end : spot.Leg == Leg.Back ? (1f - spot.U) * end : 0f);
            Spot at = spot;
            (at.X, at.Y) = (x, y);
            float k = ActTime(style, walk, now);
            (float tx, _) = Toward(walk.Points, segments - 1);
            int seed = (int)((walk.Target.X * 7f) + (walk.Target.Y * 13f));
            float side = tx > 0.1f ? 1f : tx < -0.1f ? -1f : (seed & 1) == 0 ? 1f : -1f;
            if (!walk.IsLive && Math.Abs(walk.Target.X - walk.Points[0].X) > 0.4f)
            {
                // The Shop's little board: toward its middle, or its box would cut the act.
                side = walk.Target.X < walk.Points[0].X ? 1f : -1f;
            }

            switch (style)
            {
                case ClearStyle.Ufo:
                    Ufo(list, walk, at, walker, k, side, seed);
                    break;
                case ClearStyle.Ninja:
                    Ninja(list, walk, at, walker, k, side, now);
                    break;
                default:
                    Plane(list, walk, at, walker, k, side);
                    break;
            }

            list.Lifted = false;
        }

        // A walker on its way, or hopping into the arch in the preview's last leg.
        private static void Going(FxList list, in ClearWalk walk, Spot spot)
        {
            if (spot.Leg != Leg.Fin)
            {
                Walking(list, walk, spot, WalkerSize);
                return;
            }

            float sink = 1f - (0.35f * spot.U);
            Body(list, spot.X, spot.Y, WalkerSize, (float)Math.Sin(spot.U * Math.PI) * 0.16f, 0f, sink, sink, 1f - spot.U, walk.Variant);
        }

        // A place over the cube, kept on the Shop's little board (whose box cuts what flies out of it).
        private static float Above(in ClearWalk walk, float y, float least) => walk.IsLive ? y : Math.Max(least, y);

        // ---- UFO ----

        private static void Ufo(FxList list, in ClearWalk walk, Spot spot, float w, float k, float side, int seed)
        {
            (float tx, float ty) = walk.Target;
            float hoverY = Above(walk, ty - (1.02f * w) - 0.25f, 0.42f), size = walk.IsLive ? 1.12f * w : w;
            if (spot.Leg != Leg.Act)
            {
                Going(list, walk, spot);
            }
            else
            {
                // It starts, then floats up in the light, kicking, and drops as the light goes out.
                float start = Bump(k, 0.10f, 0.13f);
                float up = Smooth((k - 0.40f) / 0.16f) * (1f - Smooth((k - 0.755f) / 0.05f));
                float land = Bump(k, 0.80f, 0.12f);
                float kick = up * (float)Math.Sin(k * Math.PI * 17f) * 13f;
                Body(list, Lerp(spot.X, tx, 0.85f * up), Lerp(spot.Y, ty, 0.6f * up), WalkerSize, (0.10f * w * start) + (0.34f * Math.Min(w, 2.2f) * up), kick, 1f - (0.06f * up) + (0.17f * land), 1f + (0.08f * up) + (0.06f * start) - (0.19f * land), 1f, walk.Variant);
            }

            if (k < 0f || k > 1.2f)
            {
                return;
            }

            // Where the saucer is: in on a swoop with a swing past its place, then off with a stretch.
            float come = Clamp01(k / 0.22f), go = Clamp01((k - 0.84f) / 0.26f);
            float inX = 1f - Back(come), away = go * go;
            float sx = tx + (side * inX * 4.2f * w) - (side * away * 6.5f * w), sy = hoverY - (Math.Max(0f, inX) * 2.1f * w) - (away * 4.6f * w);
            sy += (float)Math.Sin((k * Math.PI * 5f) + seed) * 0.035f * w * (1f - go);
            float tilt = (side * -17f * Clamp(inX * 2.2f, -0.6f, 1f)) - (side * 24f * Smooth(go * 2f)) + ((float)Math.Sin(k * Math.PI * 4f) * 3f);
            float fade = 1f - Smooth((go - 0.72f) / 0.28f);
            Rgba color = ColorOf(walk);
            list.Lifted = true;

            // The beam, a cone from the saucer to the cube's cell with rings of light rising in it.
            float beam = Smooth((k - 0.20f) / 0.09f) * (1f - Smooth((k - 0.75f) / 0.06f));
            float foot = ty + 0.46f, top = sy + (0.10f * w);
            float wide = Math.Max(1.25f, 0.95f * w);
            if (beam > 0.01f && foot > top)
            {
                Box cone = new Box(sx - (wide * beam / 2f), top, sx + (wide * beam / 2f), foot);
                list.Ellipse(Box.FromCenter(tx, foot, wide * 1.06f * beam, wide * 0.30f * beam), C.FxUfoBeam.WithAlpha(0.55f * beam));
                list.Shape("fx.beam", cone, C.FxUfoBeam.WithAlpha(0.46f * beam));
                list.Shape("fx.beam", new Box(sx - (wide * beam * 0.3f), top, sx + (wide * beam * 0.3f), foot), Rgba.White.WithAlpha(0.34f * beam));
                for (int i = 0; i < 3; i++)
                {
                    float r = ((k * 3.4f) + (i / 3f)) % 1f;
                    float ry = Lerp(foot, top, r), rw = Lerp(wide, wide * 0.36f, r) * beam;
                    list.PushSquash(1f, 0.26f, sx, ry);
                    list.Ring(sx, ry, rw / 2f, 0.05f * w, Rgba.White.WithAlpha(0.75f * beam * (float)Math.Sin(r * Math.PI)));
                    list.Pop();
                }
            }

            // The cube: loose, up the light, turning and growing small, and in.
            float lift = Smooth((k - 0.27f) / 0.45f);
            if (lift < 1f && spot.Leg == Leg.Act)
            {
                float loose = Clamp01((k - 0.18f) / 0.1f) * (1f - lift);
                float cy = Lerp(ty, sy + (0.05f * w), lift), cx = Lerp(tx, sx, lift) + ((float)Math.Sin(k * Math.PI * 9f) * 0.07f * w * lift * (1f - lift) * 4f);
                float big = Lerp(1f, Math.Max(1f, 0.52f * w), Smooth(lift / 0.35f));
                Cube(list, walk, cx, cy, big * Lerp(1f, 0.34f, Smooth((lift - 0.4f) / 0.6f)), ((float)Math.Sin(k * Math.PI * 22f) * 5f * loose) + (side * 250f * lift * lift));
                list.Lifted = true;
            }

            float gulp = Bump(k, 0.70f, 0.14f);
            list.PushAlpha(fade);
            list.PushTurn(tilt, sx, sy);
            list.PushSquash((1f + (0.10f * gulp)) * (1f + (0.35f * go)), (1f + (0.24f * gulp)) * (1f - (0.2f * go)), sx, sy);
            Saucer(list, sx, sy, size, color, k > 0.71f, k);
            list.Pop();
            list.Pop();
            list.Pop();

            // A twinkle where it was last seen.
            float twinkle = Bump(k, 1.0f, 0.18f);
            if (twinkle > 0f && walk.IsLive)
            {
                float lx = tx - (side * 5.4f * w), ly = hoverY - (3.8f * w), s = 0.7f * w * twinkle;
                list.Shape("fx.sparkle", Box.FromCenter(lx, ly, s, s), Rgba.White);
            }
        }

        // The saucer s cells wide about (x, y): a glass dome with its pilot, a violet hull with a light rim, lamps in the cube's colour.
        private static void Saucer(FxList list, float x, float y, float s, Rgba color, bool full, float k)
        {
            float line = 0.035f * s;
            list.Ellipse(Box.FromCenter(x, y + (0.115f * s), 0.46f * s, 0.17f * s), C.FxUfoLine);
            list.Ellipse(Box.FromCenter(x, y + (0.115f * s), 0.40f * s, 0.115f * s), full ? color.Lighten(0.35f) : C.FxFireflyGlow);
            list.Ellipse(Box.FromCenter(x, y - (0.15f * s), (0.54f * s) + (line * 2f), (0.52f * s) + (line * 2f)), C.FxUfoLine);
            list.Ellipse(Box.FromCenter(x, y - (0.15f * s), 0.54f * s, 0.52f * s), C.FxGlass);
            list.Ellipse(Box.FromCenter(x, y - (0.17f * s), 0.36f * s, 0.35f * s), C.FxUfoPilot.Darken(0.35f));
            list.Ellipse(Box.FromCenter(x, y - (0.17f * s), 0.32f * s, 0.31f * s), C.FxUfoPilot);
            for (int e = -1; e <= 1; e += 2)
            {
                float ex = x + (e * 0.075f * s), ey = y - (0.20f * s);
                list.PushTurn(e * -20f, ex, ey);
                list.Ellipse(Box.FromCenter(ex, ey, 0.092f * s, 0.135f * s), C.FxUfoLine);
                list.Pop();
                list.Circle(ex + (0.014f * s), ey - (0.03f * s), 0.017f * s, Rgba.White);
            }

            list.PushTurn(-28f, x - (0.15f * s), y - (0.29f * s));
            list.Ellipse(Box.FromCenter(x - (0.15f * s), y - (0.29f * s), 0.15f * s, 0.06f * s), Rgba.White.WithAlpha(0.9f));
            list.Pop();
            list.Ellipse(Box.FromCenter(x, y + (0.03f * s), s + (line * 2f), (0.30f * s) + (line * 2f)), C.FxUfoLine);
            list.Ellipse(Box.FromCenter(x, y + (0.03f * s), s, 0.30f * s), C.FxUfoHull);
            list.Ellipse(Box.FromCenter(x, y - (0.015f * s), 0.90f * s, 0.17f * s), C.FxUfoShine);
            list.Ellipse(Box.FromCenter(x, y + (0.012f * s), 0.90f * s, 0.17f * s), C.FxUfoHull);
            for (int i = 0; i < 5; i++)
            {
                float a = (i - 2f) / 2f;
                float lx = x + (a * 0.38f * s), ly = y + (0.115f * s) - (a * a * 0.055f * s);
                bool lit = (((int)(k * 22f)) + i) % 2 == 0;
                list.Circle(lx, ly, 0.046f * s, C.FxUfoLine);
                list.Circle(lx, ly, 0.034f * s, lit ? Rgba.White : color.Lighten(0.12f));
            }
        }

        // ---- Ninja ----

        private static void Ninja(FxList list, in ClearWalk walk, Spot spot, float w, float k, float side, float now)
        {
            (float tx, float ty) = walk.Target;
            float held = Math.Max(1f, HeldShare * 1.12f * w);
            float airY = Above(walk, ty - (0.62f * w), 0.5f), airX = tx;
            float fromX = spot.X, fromY = spot.Y, toX = tx + (side * 0.92f * w), toY = Math.Max(fromY, ty + (0.1f * w));
            Rgba color = ColorOf(walk);

            // The cube: kicked up, spinning, until the blade; then it hangs whole for a blink with the cut shining across it.
            float cutTurn = side * -45f;
            if (k >= 0f && k < Part && spot.Leg == Leg.Act)
            {
                float up = Ease(Clamp01((k - 0.08f) / (Cut - 0.08f)));
                float cy = Lerp(ty, airY, up) - (0.05f * w * Bump(k, Cut, Part - Cut));
                Cube(list, walk, airX, cy, Lerp(1f, held, Smooth(up / 0.5f)), side * 360f * up);
            }

            // The ninja: a crouch and a kick, the leap through the cube, its landing beyond, the proud pause, and back.
            if (spot.Leg == Leg.Act)
            {
                float leap = Clamp01((k - 0.27f) / 0.15f);
                if (leap > 0f && leap < 1f)
                {
                    for (int g = 3; g >= 1; g--)
                    {
                        (float gx, float gy) = LeapAt(Math.Max(0f, leap - (g * 0.17f)), fromX, fromY, toX, toY, airY, w);
                        NinjaBody(list, walk, gx, gy, w, side * 24f, 1f, 1f, 0.34f - (g * 0.08f), side, now, 0f);
                    }
                }

                float home = Smooth((k - 0.86f) / 0.12f);
                (float x, float y) = leap <= 0f ? (fromX, fromY) : leap < 1f ? LeapAt(leap, fromX, fromY, toX, toY, airY, w) : (Lerp(toX, fromX, home), Lerp(toY, fromY, home));
                float crouch = Bump(k, 0f, 0.14f) + (0.9f * Bump(k, 0.18f, 0.10f)) + (1.1f * Bump(k, 0.41f, 0.13f));
                float kickLean = side * -16f * Bump(k, 0.06f, 0.12f);
                float lean = leap > 0f && leap < 1f ? side * Lerp(28f, 8f, leap) : home > 0f && home < 1f ? side * -20f : kickLean;
                float nod = 0.09f * w * Bump(k, 0.70f, 0.13f);
                list.Lifted = leap > 0f && leap < 1f;
                NinjaBody(list, walk, x, y, w, lean, 1f + (0.15f * crouch), 1f - (0.17f * crouch), 1f, home > 0f ? -side : side, now, nod);
            }
            else
            {
                NinjaGoing(list, walk, spot, w, now);
            }

            if (k < 0f || k > 1.02f || spot.Leg == Leg.Out)
            {
                return;
            }

            list.Lifted = true;
            // The blade's flash: a long thin crescent across the cube, there at once and thinning out.
            float slash = Clamp01((k - (Cut - 0.05f)) / 0.24f);
            if (slash > 0f && slash < 1f)
            {
                float reach = held * 2.7f * Ease(Clamp01(slash / 0.28f)), thin = held * 0.42f * (1f - Smooth((slash - 0.15f) / 0.85f));
                list.PushTurn(cutTurn, airX, airY);
                list.Shape("fx.slash", Box.FromCenter(airX, airY, reach * 1.08f, thin * 1.9f), color.Lighten(0.55f).WithAlpha(0.6f * (1f - slash)));
                list.Shape("fx.slash", Box.FromCenter(airX, airY, reach, thin), Rgba.White);
                list.Pop();
            }

            // Two halves: they slide along the cut, then fall apart with a splash of the colour.
            float t = (k - Part) / (1f - Part);
            if (t >= 0f && t < 1f)
            {
                float slide = 0.20f * Ease(Clamp01(t / 0.25f));
                double c = cutTurn * Math.PI / 180.0;
                float ux = (float)Math.Cos(c), uy = (float)Math.Sin(c);
                float fall = 2.7f * t * t, gone = 1f - Smooth((t - 0.70f) / 0.30f);
                for (int h = 0; h < 2; h++)
                {
                    float d = h == 0 ? 1f : -1f;
                    // Along the cut, away from it, and down; the upper half hops first.
                    float px = airX + (d * ux * slide * held) + (d * uy * 0.75f * held * t);
                    float py = airY + (d * uy * slide * held) - (d * ux * 0.42f * held * Ease(t)) + (held * fall * (h == 0 ? 1.02f : 0.86f));
                    list.PushAlpha(gone);
                    list.PushTurn(cutTurn + (h == 0 ? 0f : 180f) + (d * side * 120f * t), px, py);
                    HalfCube(list, px, py, held, color);
                    list.Pop();
                    list.Pop();
                }

                for (int i = 0; i < 7; i++)
                {
                    double a = ((i / 7.0) * Math.PI * 2.0) + 0.4;
                    float far = held * (0.35f + ((0.75f + (0.12f * (i % 3))) * Ease(Clamp01(t / 0.7f))));
                    float r = 0.105f * held * (1f - Clamp01(t / 0.75f));
                    float dx = airX + ((float)Math.Cos(a) * far), dy = airY + ((float)Math.Sin(a) * far) + (held * 0.9f * t * t);
                    if (r > 0.004f)
                    {
                        list.Circle(dx, dy, r * 1.35f, Rgba.White.WithAlpha(0.9f));
                        list.Circle(dx, dy, r, color.Lighten(0.1f));
                    }
                }
            }
        }

        /// <summary>Ninja's blade through its cube, and its halves parting, in shares of the act (<see cref="ActTime"/>).</summary>
        public const float Cut = 0.36f, Part = 0.50f;

        // The leap's arc from the crouch to the landing, through the cube at its top.
        private static (float X, float Y) LeapAt(float u, float fromX, float fromY, float toX, float toY, float airY, float w)
        {
            float line = Lerp(fromY, toY, u), top = Math.Max(0f, Lerp(fromY, toY, 0.5f) - (airY + (0.12f * w)));
            return (Lerp(fromX, toX, u), line - (4f * u * (1f - u) * top));
        }

        // A half of the cube, cut corner to corner: its colour, its lighter cut face along the blade's line.
        private static void HalfCube(FxList list, float x, float y, float side, Rgba color)
        {
            const float Diagonal = 1.4142f;
            list.Shape("fx.slice", Box.FromCenter(x, y, side * Diagonal * 1.10f, side * Diagonal * 1.10f), color.Darken(0.32f));
            list.Shape("fx.slice", Box.FromCenter(x, y - (side * 0.02f), side * Diagonal, side * Diagonal), color);
            list.Shape("fx.slice", Box.FromCenter(x, y - (side * 0.10f), side * Diagonal * 0.72f, side * Diagonal * 0.72f), color.Lighten(0.16f));
            list.Round(Box.FromCenter(x, y - (0.05f * side), side * Diagonal * 0.94f, side * 0.11f), side * 0.05f, color.Lighten(0.62f));
        }

        private static void NinjaGoing(FxList list, in ClearWalk walk, Spot spot, float w, float now)
        {
            if (spot.Leg == Leg.Fin)
            {
                float sink = 1f - (0.35f * spot.U);
                NinjaBody(list, walk, spot.X, spot.Y, w, 0f, sink, sink, 1f - spot.U, 1f, now, (float)Math.Sin(spot.U * Math.PI) * 0.16f, armed: false);
                return;
            }

            // A ninja runs low and leaning, its band streaming behind.
            float swing = Swing(spot);
            float way = Math.Abs(spot.DirX) > 0.1f ? Math.Sign(spot.DirX) : 0f;
            NinjaBody(list, walk, spot.X, spot.Y, w, (way * 9f) + (swing * 4f), 1.02f, 0.97f, 1f, way == 0f ? 1f : way, now, spot.Walking ? Math.Abs(swing) * 0.05f : 0f, armed: false);
        }

        // The walker in its headband, whose two tails stream behind it; at its cube (armed) with its sword across its back and
        // longer tails: on the way a crowd of them would only flicker.
        private static void NinjaBody(FxList list, in ClearWalk walk, float x, float y, float w, float lean, float sx, float sy, float alpha, float side, float now, float hop, bool armed = true)
        {
            if (alpha <= 0f)
            {
                return;
            }

            Family family = walk.Material >= 0 ? RoundMaterial.All[walk.Material].Family : VariantCatalog.Default.TryGet(walk.Variant, out VariantInfo info) ? info.Family : Family.Sprig;
            // Where the band sits over the eyes, and how wide the figure is there (shares of its picture).
            (float at, float half) = family switch
            {
                Family.Bloom => (0.405f, 0.40f),
                Family.Drop => (0.495f, 0.255f),
                Family.Twig => (0.505f, 0.375f),
                _ => (0.485f, 0.295f),
            };
            Box body = Box.FromCenter(x, y - (WalkerSize * 0.1f * (_pop > 0f ? _pop : 1f)) - hop, w, w);
            list.PushAlpha(alpha);
            list.PushTurn(lean, x, body.Bottom);
            list.PushSquash(sx, sy, x, body.Bottom);
            float cx = body.CenterX, cy = body.Top + (at * w), thick = 0.115f * w;

            // The sword, behind it: a dark sheath, a gold guard, a wrapped hilt over its shoulder.
            float bx = cx, by = body.CenterY + (0.02f * w);
            if (armed)
            {
                list.PushTurn(side * -48f, bx, by);
                list.Round(Box.FromCenter(bx, by, 1.10f * w, 0.115f * w), 0.05f * w, C.FxNinjaLine);
                list.Round(Box.FromCenter(bx + (side * 0.47f * w), by, 0.22f * w, 0.08f * w), 0.03f * w, C.FxNinjaBand);
                list.Round(Box.FromCenter(bx + (side * 0.35f * w), by, 0.055f * w, 0.20f * w), 0.02f * w, C.FxFirefly);
                list.Pop();
            }

            // The band's tails, behind it and behind its way.
            for (int i = 0; i < 2; i++)
            {
                float kx = cx - (side * half * 0.93f * w), wave = (float)Math.Sin((now * 15f) + (i * 1.5f) + x) * 11f;
                float length = (armed ? 0.36f - (0.07f * i) : 0.22f - (0.04f * i)) * w, droop = side * ((i == 0 ? -4f : 24f) + wave);
                list.PushTurn(-droop, kx, cy);
                list.Round(Box.FromCenter(kx - (side * length / 2f), cy, length + (0.05f * w), 0.13f * w), 0.05f * w, C.FxNinjaLine);
                list.Round(Box.FromCenter(kx - (side * length / 2f), cy, length, 0.085f * w), 0.035f * w, C.FxNinjaBand);
                list.Pop();
            }

            list.Pop();
            list.Pop();
            list.Pop();
            Body(list, x, y, WalkerSize, hop, lean, sx, sy, alpha, walk.Variant);

            list.PushAlpha(alpha);
            list.PushTurn(lean, x, body.Bottom);
            list.PushSquash(sx, sy, x, body.Bottom);
            list.Round(Box.FromCenter(cx, cy, (half * 2f * w) + (0.045f * w), thick + (0.045f * w)), thick * 0.55f, C.FxNinjaLine);
            list.Round(Box.FromCenter(cx, cy, half * 2f * w, thick), thick * 0.45f, C.FxNinjaBand);
            list.Round(Box.FromCenter(cx, cy - (thick * 0.24f), half * 1.86f * w, thick * 0.22f), thick * 0.11f, Rgba.White.WithAlpha(0.35f));
            list.Circle(cx - (side * half * 0.93f * w), cy, 0.085f * w, C.FxNinjaLine);
            list.Circle(cx - (side * half * 0.93f * w), cy, 0.062f * w, C.FxNinjaBand);
            list.Pop();
            list.Pop();
            list.Pop();
        }

        // ---- Paper Plane ----

        private static void Plane(FxList list, in ClearWalk walk, Spot spot, float w, float k, float side)
        {
            (float tx, float ty) = walk.Target;
            Rgba color = ColorOf(walk);
            float g = Math.Max(1f, 0.80f * w);
            // On the Shop's little board the loop is smaller, and a plane thrown from its top row loops down.
            float loop = walk.IsLive ? 0.72f * w : 0.52f * w, sky = walk.IsLive || walk.Target.Y > 1.8f ? 1f : -1f;
            const float Flat = 0.17f, Up = 0.29f, Fold = 0.38f, Made = 0.47f, Throw = 0.60f;
            float handX = spot.X + (side * 0.30f * w), handY = Above(walk, spot.Y - (0.86f * w), 0.55f);
            if (spot.Leg != Leg.Act)
            {
                Going(list, walk, spot);
            }
            else
            {
                // Up and down on the cube, then its hands are busy, then a swing of its whole body.
                const float Lands = 0.13f;
                float jump = Clamp01(k / Lands), press = Smooth((k - Lands) / 0.03f);
                float on = Smooth(jump) * (1f - Smooth((k - Flat) / 0.1f));
                // On the cube its feet are on its top, then on the flat sheet.
                float x = Lerp(spot.X, tx, on), y = Lerp(spot.Y, ty - (0.30f * (1f - (1.6f * press))) - (0.36f * w), on);
                float hop = 0.42f * Math.Min(w, 2f) * (float)Math.Sin(jump * Math.PI);
                float land = Bump(k, Lands, 0.11f), busy = Bump(k, Up, Fold - Up) + Bump(k, Fold, Made - Fold);
                float back = Smooth((k - Made - 0.02f) / 0.07f) * (1f - Smooth((k - Throw + 0.03f) / 0.05f)), front = Bump(k, Throw - 0.02f, 0.2f);
                float watch = 0.07f * w * (Bump(k, 0.74f, 0.1f) + Bump(k, 0.85f, 0.1f));
                if (k < Flat)
                {
                    // The cube waits, and the landing flattens it.
                    float flat = 1f - (0.74f * press);
                    Cube(list, walk, tx, ty + (0.5f * (1f - flat)), 1f, 0f, 1f + (0.16f * press), flat);
                    list.Lifted = true;
                }

                Body(list, x, y, WalkerSize, Math.Min(0.8f, hop + watch), side * ((-17f * back) + (15f * front)), 1f + (0.16f * land) + (0.05f * busy), 1f - (0.18f * land) - (0.06f * busy), 1f, walk.Variant);
                list.Lifted = true;
                if (k >= Flat && k < Up)
                {
                    // A sheet flips up into its hands, showing its lighter back.
                    float u = Smooth((k - Flat) / (Up - Flat));
                    float cx = Lerp(tx, handX, u), cy = Lerp(ty + 0.25f, handY, u) - ((float)Math.Sin(u * Math.PI) * 0.45f * w);
                    float turn = (float)Math.Cos(u * Math.PI * 2f), size = Lerp(1.05f, g, u);
                    list.PushTurn(side * 24f * (float)Math.Sin(u * Math.PI), cx, cy);
                    list.PushSquash(1f, Math.Max(0.10f, Math.Abs(turn)) * Lerp(0.3f, 1f, Smooth(u * 2f)), cx, cy);
                    Sheet(list, cx, cy, size, turn < 0f ? color.Lighten(0.5f) : color, color);
                    list.Pop();
                    list.Pop();
                }
                else if (k >= Up && k < Made)
                {
                    // Two folds, each with a snap: the corners in, then the sides down.
                    bool second = k >= Fold;
                    float u = second ? (k - Fold) / (Made - Fold) : (k - Up) / (Fold - Up);
                    float snap = 1f + (0.20f * Bump(u, 0f, 0.6f));
                    list.PushTurn(side * (second ? 52f : 12f) * Smooth(u * 1.6f), handX, handY);
                    list.PushSquash(snap * (second ? 0.72f : 1f), snap, handX, handY);
                    Folded(list, handX, handY, g, color);
                    list.Pop();
                    list.Pop();
                    float glint = 0.55f * g * Bump(u, 0.05f, 0.7f);
                    list.Shape("fx.sparkle", Box.FromCenter(handX + ((second ? -0.5f : 0.5f) * side * g), handY - (0.45f * g), glint, glint), Rgba.White);
                }
                else if (k >= Made && k < Throw)
                {
                    float u = Smooth((k - Made) / (Throw - Made - 0.03f));
                    float pop = 1f + (0.28f * Bump(k, Made, 0.07f));
                    PaperPlane(list, handX - (side * 0.42f * w * u), handY - (0.05f * w * u), g * 1.16f * pop, -12f - (10f * u), side, color);
                }
            }

            if (k < Throw || k > 1.32f)
            {
                return;
            }

            // Away: a start, one loop, and off up the sky, dashes behind it.
            list.Lifted = true;
            float gone = 1f - Smooth((k - 1.14f) / 0.18f);
            float s = (k - Throw) / (1.24f - Throw);
            s *= 1f + (0.12f * (1f - s));
            for (int d = 7; d >= 1; d--)
            {
                float at = s - (d * 0.036f);
                if (at <= 0.02f)
                {
                    continue;
                }

                (float dx, float dy, float heading) = Flight(at, handX, handY, w, loop, sky, side);
                list.PushAlpha(gone * (0.85f - (d * 0.09f)));
                list.PushTurn(heading * side, dx, dy);
                list.Round(Box.FromCenter(dx, dy, 0.17f * w, 0.062f * w), 0.03f * w, Rgba.White);
                list.Pop();
                list.Pop();
            }

            (float px, float py, float h) = Flight(s, handX, handY, w, loop, sky, side);
            list.PushAlpha(gone);
            PaperPlane(list, px, py, g * 1.16f, h, side, color);
            list.Pop();
        }

        // The plane's way at share s of its flight and its heading in degrees (y down, as if it flew right): ahead, a loop up and over, off.
        private static (float X, float Y, float Heading) Flight(float s, float x, float y, float w, float r, float up, float side)
        {
            const float Start = 0.17f, Loop = 0.62f;
            float ahead = 1.15f * w;
            float px, py, heading;
            if (s < Start)
            {
                float u = s / Start;
                (px, py, heading) = (ahead * u, -0.10f * w * u, -8f);
            }
            else if (s < Loop)
            {
                double a = (s - Start) / (Loop - Start) * Math.PI * 2.0;
                (px, py) = (ahead + ((float)Math.Sin(a) * r) + (0.3f * w * (float)(a / (Math.PI * 2.0))), (-0.10f * w) - (r * (1f - (float)Math.Cos(a))));
                heading = (float)(-a * 180.0 / Math.PI) - 8f;
            }
            else
            {
                float u = (s - Loop) / (1f - Loop);
                (px, py) = (ahead + (0.3f * w) + (4.6f * w * u), (-0.10f * w) - (2.6f * w * u * u) - (0.35f * w * u));
                heading = -8f - (float)(Math.Atan2(5.2f * u, 4.6f) * 180.0 / Math.PI * 0.8);
            }

            return (x + (side * px), y + (py * up), heading * up);
        }

        private static void Sheet(FxList list, float x, float y, float size, Rgba face, Rgba color)
        {
            list.Round(Box.FromCenter(x, y, size * 1.09f, size * 1.09f), size * 0.09f, color.Darken(0.38f));
            list.Round(Box.FromCenter(x, y, size, size), size * 0.06f, face);
            list.Round(Box.FromCenter(x, y, size * 0.035f, size * 0.96f), size * 0.015f, face.Lighten(0.4f));
        }

        private static void Folded(FxList list, float x, float y, float size, Rgba color)
        {
            list.Shape("fx.fold", Box.FromCenter(x, y, size * 1.11f, size * 1.11f), color.Darken(0.38f));
            list.Shape("fx.fold", Box.FromCenter(x, y, size, size), color);
            list.Shape("fx.fold_flaps", Box.FromCenter(x, y, size, size), color.Lighten(0.5f));
        }

        // The plane size cells long about (x, y), its nose along heading (degrees, y down) as if it flew right; side −1 mirrors it.
        private static void PaperPlane(FxList list, float x, float y, float size, float heading, float side, Rgba color)
        {
            list.PushSquash(side, 1f, x, y);
            list.PushTurn(heading, x, y);
            list.Shape("fx.plane", Box.FromCenter(x, y, size * 1.13f, size * 1.13f), color.Darken(0.42f));
            Box box = Box.FromCenter(x, y, size, size);
            list.Shape("fx.plane_far", box, color.Lighten(0.42f));
            list.Shape("fx.plane_keel", box, color.Darken(0.06f));
            list.Shape("fx.plane_near", box, color.Lighten(0.76f));
            list.Pop();
            list.Pop();
        }

        /// <summary>One smooth bump from <paramref name="from"/> over <paramref name="length"/>: 0 before and after, 1 in its middle.</summary>
        private static float Bump(float t, float from, float length)
        {
            float u = (t - from) / length;
            return u <= 0f || u >= 1f ? 0f : (float)Math.Sin(u * Math.PI);
        }
    }
}
