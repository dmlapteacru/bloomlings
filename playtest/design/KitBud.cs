using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Variants;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Bloom's closed bud (17 §8 «Bloom Закрытый бутон», spec 006 FR-072; the owner's look A of 2026-12-24), drawn from the kit's
    /// <see cref="BudLook"/> over the cubes: closed, its still pictures moved by turns and squashes, the counter's number, its
    /// flash, the drifting twinkles and the counted cubes' sparks; opening, the frames made ahead on the picture workers (the
    /// nearest made one, never holding the phone's frame), the burst "0", and Bloom from his stock frame with the hearts and
    /// twinkles round him.
    /// </summary>
    public static partial class Kit
    {
        private static readonly List<BudSprite> BudItems = new List<BudSprite>();
        private static readonly List<BudSprite> BudGlitter = new List<BudSprite>();

        /// <summary>
        /// The closed bud <paramref name="look"/> at <paramref name="time"/> seconds with <paramref name="left"/> still to do, a
        /// count <paramref name="sinceCount"/> seconds ago, and the counted cubes' sparks (<paramref name="sparks"/>: the cell each
        /// left, the seconds since and its colour).
        /// </summary>
        public static void BudClosed(IPainter p, BudLook look, int left, float sinceCount, float time, IReadOnlyList<(Box From, float Since, Rgba Color)> sparks)
        {
            p.Mark(BudLook.Slot);
            WarmBudSparks(p, look);
            BudPose pose = look.Pose(time, left, sinceCount);
            BudPart(p, look, BudLayers.Bed);

            // The bud breathes and sways about its foot (its picture is made at rest, turned by its rest tilt).
            p.PushRotate(pose.Tilt, pose.FootX, pose.FootY);
            p.PushSquash(pose.Sx, pose.Sy, pose.FootX, pose.FootY);
            p.PushRotate(-pose.RestTilt, pose.FootX, pose.FootY);
            BudPart(p, look, BudLayers.Bud);
            p.PopTransform();
            p.PopTransform();
            p.PopTransform();

            // The sparks dive in under the counter.
            if (sparks.Count > 0)
            {
                BudTransient(p, () =>
                {
                    foreach ((Box from, float since, Rgba color) in sparks)
                    {
                        BudSpark(p, look, from, since, color);
                    }
                });
            }

            // The counter rises and falls with the bud's breath and bumps at a count; its tails sway.
            p.PushTransform(0f, pose.CounterY - pose.RestCounterY, pose.CounterScale, pose.CounterX, pose.RestCounterY);
            p.PushRotate(pose.SwayLeft - pose.RestSwayLeft, pose.CounterX, pose.RestCounterY);
            BudPart(p, look, BudLayers.TailLeft);
            p.PopTransform();
            p.PushRotate(pose.SwayRight - pose.RestSwayRight, pose.CounterX, pose.RestCounterY);
            BudPart(p, look, BudLayers.TailRight);
            p.PopTransform();
            BudPart(p, look, BudLayers.Medallion);
            p.PopTransform();
            CubeCount(p, pose.Number, left, false);

            if (look.Flash(time, sinceCount) is { } ring && ring.Alpha > 0f && ring.Width > 0f)
            {
                p.StrokeCircle(ring.X, ring.Y, ring.R, ring.Width, Rgba.White.WithAlpha(ring.Alpha));
            }

            look.Motes(time, BudItems);
            foreach (BudSprite mote in BudItems)
            {
                DrawBudSprite(p, look, mote);
            }
        }

        /// <summary>
        /// The opening of <paramref name="look"/> <paramref name="since"/> seconds after its event: the newest made frame up to the
        /// one due (<paramref name="shown"/> keeps the last one shown), the burst number, Bloom and what is round him. While no
        /// frame is made yet (a slow phone, or a burst that took the count from far to zero) the closed bud stands, as at
        /// <paramref name="time"/>, and fades once the petals would fly. Nothing from <see cref="BudLook.EmptyFrom"/> on, and
        /// nothing of it ever holds the phone's frame.
        /// </summary>
        public static void BudOpening(IPainter p, BudLook look, float since, float time, ref int shown)
        {
            p.Mark(BudLook.Slot);
            int due = look.FrameAt(since);
            if (due < 0)
            {
                return;
            }

            // The frame due if it is made, else the newest made one since the last shown (frames are made in their order).
            int frame = due;
            if (p is IPictureReady ready)
            {
                WarmBudOpening(p, look, due);
                frame = -1;
                for (int f = due; f >= Math.Max(0, shown); f--)
                {
                    (Box fb, string fk, Func<int, int, byte[]> _) = look.OpenFrame(f);
                    if (ready.PictureReady(fk, fb))
                    {
                        frame = f;
                        break;
                    }
                }
            }

            if (frame >= 0)
            {
                shown = frame;
            }

            float q = BudLook.Progress(since);
            BudTransient(p, () => BudOpeningPictures(p, look, frame, q, time));
        }

        private static void BudOpeningPictures(IPainter p, BudLook look, int frame, float q, float time)
        {
            if (frame < 0)
            {
                p.PushAlpha(BudLook.StandInAlpha(q));
                BudClosed(p, look, 0, 99f, time, Array.Empty<(Box, float, Rgba)>());
                p.PopAlpha();
            }
            else
            {
                (Box box, string key, Func<int, int, byte[]> render) = look.OpenFrame(frame);
                p.PushTransform(0f, 0f, 1f / look.FrameScale, box.Left, box.Top);
                p.Picture(key, box, render);
                p.PopTransform();

                (Box number, float alpha) = look.OpenNumber(q);
                if (alpha > 0f)
                {
                    p.PushAlpha(alpha);
                    CubeCount(p, number, 0, false);
                    p.PopAlpha();
                }
            }

            (Box shadow, Box hero, float heroAlpha, bool heroShown) = look.Hero(q, BudItems);
            if (heroShown)
            {
                p.PushAlpha(heroAlpha);
                p.Picture(UiRaster.SoftOvalKey, shadow, (w, h) => UiRaster.SoftOval(w, h));
                Visuals.Hero(p, hero, Family.Bloom);
                p.PopAlpha();
            }

            foreach (BudSprite item in BudItems)
            {
                DrawBudSprite(p, look, item);
            }
        }

        /// <summary>
        /// Asks for every picture of <paramref name="look"/>'s opening from frame <paramref name="from"/> on ahead (in their order,
        /// on the picture workers), or with a painter that makes pictures as they are drawn, nothing (it makes each one the frame
        /// it shows).
        /// </summary>
        public static void WarmBudOpening(IPainter p, BudLook look, int from = 0)
        {
            if (p is IPictureWarmer warmer && warmer.WarmsPictures)
            {
                s_budWarmed = (p, look, from);
                warmer.Warm(s_budWarm);
            }
        }

        /// <summary>Asks for the sparks of every colour of the level ahead: the first cube counted must not wait for its spark.</summary>
        private static void WarmBudSparks(IPainter p, BudLook look)
        {
            if (p is IPictureWarmer warmer && warmer.WarmsPictures)
            {
                s_budWarmed = (p, look, 0);
                warmer.Warm(s_budWarmSparks);
            }
        }

        private static readonly Action s_budWarmSparks = () =>
        {
            (IPainter p, BudLook look, int _) = s_budWarmed;
            float size = look.SpriteSize;
            foreach (Rgba color in BudArt.TwinkleColors)
            {
                p.Picture(BudLook.TwinkleKey(color), BudLook.TwinkleBox(0f, 0f, size), (w, h) => BudLook.TwinklePicture(w, h, color));
            }

            foreach (Rgba color in look.BeadColors)
            {
                p.Picture(look.SparkTailKey(color), look.SparkTailBox, (w, h) => look.SparkTailPicture(w, h, color));
                p.Picture(look.SparkOrbKey(color), look.SparkOrbBox, (w, h) => look.SparkOrbPicture(w, h, color));
            }
        };

        private static (IPainter Painter, BudLook Look, int From) s_budWarmed;

        /// <summary>
        /// Asks for the cubes lying under the closed bud <paramref name="look"/> ahead, their side faces too: a material found nowhere
        /// else on <paramref name="board"/> is first drawn as the bud opens.
        /// </summary>
        public static void WarmBudCubes(IPainter p, BudLook look, RoundBoardLayout board)
        {
            if (p is IPictureWarmer warmer && warmer.WarmsPictures)
            {
                s_budCubes = (p, look, board);
                warmer.Warm(s_budWarmCubes);
            }
        }

        private static (IPainter Painter, BudLook Look, RoundBoardLayout Board) s_budCubes;

        private static readonly Action s_budWarmCubes = () =>
        {
            (IPainter p, BudLook look, RoundBoardLayout board) = s_budCubes;
            foreach (int cell in look.Bud.Cells)
            {
                int material = board.MaterialOf(cell);
                if (material >= 0)
                {
                    BoardCube(p, board.CubeBox(cell), RoundMaterial.All[material], board.Look);
                    SideFace(p, board.SideBox(cell), RoundMaterial.All[material], board.SideStepOf(cell) < 0, board.SideTopShare);
                }
            }
        };

        private static readonly Action s_budWarm = () =>
        {
            (IPainter p, BudLook look, int from) = s_budWarmed;

            // Bloom, his shadow and the hearts first: they are drawn from the opening's first frame on.
            (Box shadow, Box hero, float _, bool _) = look.Hero(0.3f, BudItems);
            p.Picture(UiRaster.SoftOvalKey, shadow, (w, h) => UiRaster.SoftOval(w, h));
            Visuals.Hero(p, hero, Family.Bloom);
            float size = look.SpriteSize;
            p.Picture(BudLook.HeartKey, BudLook.HeartBox(0f, 0f, size), (w, h) => BudLook.HeartPicture(w, h));
            for (int i = from; i < look.Frames; i++)
            {
                (Box box, string key, Func<int, int, byte[]> render) = look.OpenFrame(i);
                p.Picture(key, box, render);
            }
        };

        private static void BudPart(IPainter p, BudLook look, BudLayers layer)
        {
            (Box box, string key, Func<int, int, byte[]> render) = look.Part(layer);
            p.Picture(key, box, render);
        }

        /// <summary>A counted cube's spark: its tail turned and stretched from its far end to the head, its glitter, its orb and the orb's twinkle.</summary>
        private static void BudSpark(IPainter p, BudLook look, Box from, float since, Rgba color)
        {
            if (!(look.Spark(from, since, color, BudGlitter) is { } spark))
            {
                return;
            }

            (VPoint head, float r, VPoint end) = spark;
            float r0 = look.SparkRadius;
            float dx = head.X - end.X, dy = head.Y - end.Y;
            float length = (float)Math.Sqrt((dx * dx) + (dy * dy));
            if (length > 0.5f)
            {
                float degrees = (float)(Math.Atan2(dy, dx) * 180.0 / Math.PI);
                p.PushRotate(degrees, head.X, head.Y);
                p.PushSquash(length / look.SparkTailLength, r / r0, head.X, head.Y);
                Box tail = look.SparkTailBox.Offset(head.X, head.Y);
                p.Picture(look.SparkTailKey(color), tail, (w, h) => look.SparkTailPicture(w, h, color));
                p.PopTransform();
                p.PopTransform();
            }

            for (int i = 0; i < BudGlitter.Count - 1; i++)
            {
                DrawBudSprite(p, look, BudGlitter[i]);
            }

            p.PushTransform(0f, 0f, r / r0, head.X, head.Y);
            p.Picture(look.SparkOrbKey(color), look.SparkOrbBox.Offset(head.X, head.Y), (w, h) => look.SparkOrbPicture(w, h, color));
            p.PopTransform();
            if (BudGlitter.Count > 0)
            {
                DrawBudSprite(p, look, BudGlitter[BudGlitter.Count - 1]);
            }
        }

        /// <summary>A twinkle, a heart or a dot, each sprite made once at the board's <see cref="BudLook.SpriteSize"/> and scaled.</summary>
        private static void DrawBudSprite(IPainter p, BudLook look, BudSprite s)
        {
            if (s.Alpha <= 0f || s.R <= 0f)
            {
                return;
            }

            if (s.Kind == BudSpriteKind.Dot)
            {
                p.FillCircle(s.X, s.Y, s.R, s.Color.WithAlpha(s.Color.A / 255f * s.Alpha));
                return;
            }

            float size = look.SpriteSize;
            p.PushAlpha(s.Alpha);
            p.PushTransform(0f, 0f, s.R / size, s.X, s.Y);
            if (s.Kind == BudSpriteKind.Heart)
            {
                p.Picture(BudLook.HeartKey, BudLook.HeartBox(s.X, s.Y, size), (w, h) => BudLook.HeartPicture(w, h));
            }
            else
            {
                Rgba color = s.Color;
                p.Picture(BudLook.TwinkleKey(color), BudLook.TwinkleBox(s.X, s.Y, size), (w, h) => BudLook.TwinklePicture(w, h, color));
            }

            p.PopTransform();
            p.PopAlpha();
        }

        private static void BudTransient(IPainter p, Action draw)
        {
            if (p is ITransientPictures transient)
            {
                transient.Transient(draw);
            }
            else
            {
                draw();
            }
        }
    }
}
