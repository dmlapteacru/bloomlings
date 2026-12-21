using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One layer of the owner's Rooftop Romance scene (his scene.json, <see cref="RooftopScene.Layers"/>): its id, its picture, the
    /// step it comes with and the step it goes at (none stays), its box in scene pixels from the scene's top left (the box counts
    /// the sprite's transparent margin and is drawn stretched, never fitted), whether the picture is mirrored about the box's
    /// middle, its contact shadow's radius (scene pixels, 0 none) and the shadow's baked picture with its padding round the box
    /// (shares of the box's width and height).
    /// </summary>
    public sealed record RooftopLayer(string Id, string Picture, int Step, int? Until, float X, float Y, float W, float H, bool Flip,
        int Shadow, string? ShadowPicture, float ShadowPadX, float ShadowPadY)
    {
        /// <summary>
        /// Whether the layer shows at <paramref name="progress"/>: the owner's rule, "show it when step &lt;= progress and (until is
        /// null or progress &lt; until)".
        /// </summary>
        public bool Visible(int progress) => Shows(RooftopPlan.FirstPieces(progress));

        /// <summary>
        /// Whether the layer shows with the pieces <paramref name="built"/> (a set of bits, <see cref="RooftopPlan.Bit"/>) since the
        /// player chooses the order: its piece built (the empty terrace always) and the piece it goes at (the linen over the table) not.
        /// </summary>
        public bool Shows(int built) => (Step == 0 || (built & RooftopPlan.Bit(Step)) != 0) && (Until is not int until || (built & RooftopPlan.Bit(until)) == 0);

        /// <summary>Whether it covers the whole scene (the day or the night).</summary>
        public bool Background => X <= 0f && Y <= 0f && W >= RooftopScene.Width && H >= RooftopScene.Height;
    }

    /// <summary>The scene's rules beside its generated data (<c>RooftopScene.cs</c>).</summary>
    public static partial class RooftopScene
    {
        /// <summary>The step whose night fades in over the day under every object (the owner's 17, "Evening lights").</summary>
        public const int NightStep = 17;

        /// <summary>The step whose linen lays over the table, the table hidden once it has (the owner's 10, "Tablecloth").</summary>
        public const int LinenStep = 10;

        /// <summary>The layers that come with step <paramref name="step"/> (one action shows them all).</summary>
        public static IEnumerable<RooftopLayer> Of(int step)
        {
            foreach (RooftopLayer l in Layers)
            {
                if (l.Step == step)
                {
                    yield return l;
                }
            }
        }

        /// <summary>The layers that go at step <paramref name="step"/> (the table under the linen).</summary>
        public static IEnumerable<RooftopLayer> Leaving(int step)
        {
            foreach (RooftopLayer l in Layers)
            {
                if (l.Until == step)
                {
                    yield return l;
                }
            }
        }
    }

    /// <summary>
    /// Rooftop Romance's page (the owner's Rooftop_Romance_Full.zip of 2026-12-18 and his README; the plan's Bloom Makeover,
    /// catalogue game 23), engine-free: a makeover's page (<see cref="MakeoverLook"/>) for the scene of 862 × 1825; each layer's box
    /// on the page and its contact shadow's; the markers' anchors in the terrace; and its own motion beside the makeover's: the
    /// linen fading in over the table, which goes once it has, and the night fading in over the day in 0.95 s, all of a step's
    /// layers at once; the purchase waits until they have.
    /// </summary>
    public static class RooftopRomanceLook
    {
        /// <summary>The page's regions on <paramref name="screen"/> (<see cref="MakeoverLook.Page"/> for the terrace's scene).</summary>
        public static MakeoverRegions Page(Box screen, Box safe, float u) =>
            MakeoverLook.Page(screen, safe, u, RooftopScene.Width, RooftopScene.Height);

        /// <summary>A layer's box on the page.</summary>
        public static Box Layer(MakeoverRegions r, RooftopLayer l) => MakeoverLook.SceneBox(r, l.X, l.Y, l.W, l.H);

        /// <summary>A layer's contact shadow on the page: its picture's box round the layer's, moved down by the radius (the owner's "offset down by r").</summary>
        public static Box Shadow(MakeoverRegions r, RooftopLayer l)
        {
            Box b = Layer(r, l);
            float px = b.Width * l.ShadowPadX, py = b.Height * l.ShadowPadY, down = l.Shadow * r.Scale;
            return new Box(b.Left - px, b.Top - py + down, b.Right + px, b.Bottom + py + down);
        }

        /// <summary>An object's appearance (the makeover's) and the night's fade, the owner's.</summary>
        public const float AppearSeconds = MakeoverLook.AppearSeconds, NightSeconds = 0.95f;

        /// <summary>How long step <paramref name="step"/>'s appearance takes: the night's 0.95 s, else 0.48 s.</summary>
        public static float Seconds(int step) => step == RooftopScene.NightStep ? NightSeconds : AppearSeconds;

        /// <summary>Whether the purchase waits <paramref name="since"/> step <paramref name="step"/> was bought (the owner's "block re-spending until it is done").</summary>
        public static bool Busy(int step, float since) => MakeoverLook.Busy(Seconds(step), since);

        /// <summary>
        /// Whether a layer shows at <paramref name="progress"/>, <paramref name="since"/> that step was bought: the owner's rule, and
        /// the table kept under the linen while the linen appears (his "keep the table while the linen appears over it, then hide it").
        /// </summary>
        public static bool Shown(RooftopLayer l, int progress, float since) =>
            Shown(l, RooftopPlan.FirstPieces(progress), progress, since);

        /// <summary>
        /// Whether a layer shows with the pieces <paramref name="built"/>, piece <paramref name="bought"/> bought <paramref name="since"/>
        /// seconds ago: its own rule, and the table kept under the linen while the linen appears.
        /// </summary>
        public static bool Shown(RooftopLayer l, int built, int bought, float since) =>
            l.Shows(built) || (l.Until == bought && (l.Step == 0 || (built & RooftopPlan.Bit(l.Step)) != 0) && since >= 0f && since < Seconds(bought));

        /// <summary>
        /// Chapter <paramref name="chapter"/>'s chest's prizes (stand-ins until the owner sets them, as Heart Week's chests: coins
        /// growing along the chapters and a booster's charge or two, the grand chest the most), shown in its tooltip, not credited.
        /// </summary>
        public static IReadOnlyList<HeartWeekPrize> Prizes(int chapter) => MakeoverLook.Prizes(RooftopPlan.Plan, chapter);

        /// <summary>The bar's track: a chest a chapter, the grand chest fixed at the end (<see cref="MakeoverLook.Track"/>).</summary>
        public static CheckpointTrack Track() => MakeoverLook.Track(RooftopPlan.Chapters.Count);

        /// <summary>Where the night's marker stands (the night has no object of its own): over the town, left of the timer (scene pixels).</summary>
        public static readonly (float X, float Y) NightAnchor = (250f, 470f);

        /// <summary>
        /// Where step <paramref name="step"/>'s marker stands in the scene (scene pixels): the middle of its objects, or for a group
        /// spread wide (the lanterns along the balustrade, the petals over the floor) the middle of the one nearest that middle;
        /// the night's over the town.
        /// </summary>
        public static (float X, float Y) Anchor(int step)
        {
            var layers = new List<RooftopLayer>();
            foreach (RooftopLayer l in RooftopScene.Of(step))
            {
                if (!l.Background)
                {
                    layers.Add(l);
                }
            }

            if (layers.Count == 0)
            {
                return NightAnchor;
            }

            float left = float.MaxValue, topY = float.MaxValue, right = float.MinValue, bottom = float.MinValue;
            foreach (RooftopLayer l in layers)
            {
                left = Math.Min(left, l.X);
                topY = Math.Min(topY, l.Y);
                right = Math.Max(right, l.X + l.W);
                bottom = Math.Max(bottom, l.Y + l.H);
            }

            float cx = (left + right) / 2f, cy = (topY + bottom) / 2f;
            if (right - left <= SpreadWide)
            {
                return (cx, cy);
            }

            RooftopLayer best = layers[0];
            float bestD = float.MaxValue;
            foreach (RooftopLayer l in layers)
            {
                float dx = l.X + (l.W / 2f) - cx, dy = l.Y + (l.H / 2f) - cy, d = (dx * dx) + (dy * dy);
                if (d < bestD)
                {
                    bestD = d;
                    best = l;
                }
            }

            return (best.X + (best.W / 2f), best.Y + (best.H / 2f));
        }

        /// <summary>A step's objects spread wider than this (scene pixels) count as a spread group (<see cref="Anchor"/>).</summary>
        public const float SpreadWide = 420f;

        /// <summary>
        /// Step <paramref name="step"/>'s marker on the page: the circle on its anchor (kept in the safe area, under the bar's row),
        /// the price's pill beside it at its right, or at its left near the right edge (<c>PillLeft</c>), and the whole
        /// touch box.
        /// </summary>
        public static (Box Circle, Box Pill, bool PillLeft, Box Touch) Marker(MakeoverRegions r, int step)
        {
            (float ax, float ay) = Anchor(step);
            (float x, float y) = MakeoverLook.At(r, ax, ay);
            return MakeoverLook.Place(r, x, y);
        }

        /// <summary>The markers of the pieces that can be built now, one each (<see cref="MakeoverLook.Markers"/> on the terrace's anchors).</summary>
        public static List<(int Step, Box Circle, Box Pill, bool PillLeft, Box Touch)> Markers(MakeoverRegions r, IReadOnlyList<int> steps) =>
            MakeoverLook.Markers(r, steps, Anchor);
    }
}
