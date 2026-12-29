using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Variants;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Bloom's seed (17 §8 «Bloom Семечко», spec 006 FR-074; the owner's look A of 2026-12-28), drawn in the tray from the kit's
    /// <see cref="SeedLook"/>: its list of still pictures, moved, turned, scaled and faded, the new pod's cube with its number, and
    /// Bloom from her stock frame. What moves for a moment never holds the phone's frame.
    /// </summary>
    public static partial class Kit
    {
        private static readonly List<SeedItem> SeedItems = new List<SeedItem>();
        private static readonly List<SeedMoment> SeedMoments = new List<SeedMoment>();
        private static (IPainter Painter, SeedLook Look) s_seed;

        /// <summary>One layer of the seeds of <paramref name="looks"/> as <paramref name="a"/> shows them (<paramref name="places"/> the waiting places' plates).</summary>
        public static void Seeds(IPainter p, IReadOnlyList<SeedLook> looks, RoundAnimator a, IReadOnlyList<Box> places, SeedLayer layer)
        {
            SeedMoments.Clear();
            foreach (SeedLook look in looks)
            {
                SeedMoments.Add(look.Moment(a, places));
            }

            Seeds(p, looks, SeedMoments, layer);
        }

        /// <summary>One layer of <paramref name="looks"/>, each at its own of <paramref name="moments"/>.</summary>
        public static void Seeds(IPainter p, IReadOnlyList<SeedLook> looks, IReadOnlyList<SeedMoment> moments, SeedLayer layer)
        {
            if (looks.Count == 0)
            {
                return;
            }

            SeedItems.Clear();
            switch (layer)
            {
                case SeedLayer.Behind:
                    looks[0].Hero(moments[0], SeedItems);
                    break;
                case SeedLayer.Under:
                    SeedLook.Beds(looks, moments, SeedItems);
                    break;
                default:
                    for (int i = 0; i < looks.Count; i++)
                    {
                        looks[i].Over(moments[i], SeedItems);
                        SeedPictures(p, looks[i], false);
                        SeedItems.Clear();
                    }

                    return;
            }

            SeedPictures(p, looks[0], layer == SeedLayer.Under);
        }

        /// <summary>The sprout on the pod whose cube is drawn in <paramref name="cube"/>, while it still grows on it.</summary>
        public static void SeedOnPod(IPainter p, IReadOnlyList<SeedLook> looks, RoundAnimator a, int pod, Box cube)
        {
            foreach (SeedLook look in looks)
            {
                if (a.SeedPod(look.Index) == pod)
                {
                    SeedOnPod(p, look, cube);
                }
            }
        }

        public static void SeedOnPod(IPainter p, SeedLook look, Box cube)
        {
            SeedItems.Clear();
            look.OnPod(cube, SeedItems);
            SeedPictures(p, look, true);
        }

        // What stands from the level's start is asked for as any part of the tray; the rest shows what is ready.
        private static void SeedPictures(IPainter p, SeedLook look, bool still)
        {
            if (SeedItems.Count == 0)
            {
                return;
            }

            p.Mark(SeedLook.Slot);
            s_seed = (p, look);
            if (p is IPictureWarmer warmer && warmer.WarmsPictures)
            {
                warmer.Warm(s_seedWarm);
            }

            if (!still && p is ITransientPictures transient)
            {
                transient.Transient(s_seedDraw);
            }
            else
            {
                s_seedDraw();
            }
        }

        private static readonly Action s_seedDraw = () =>
        {
            (IPainter p, SeedLook look) = s_seed;
            foreach (SeedItem item in SeedItems)
            {
                DrawSeedItem(p, look, item);
            }
        };

        private static readonly Action s_seedWarm = () =>
        {
            (IPainter p, SeedLook look) = s_seed;
            foreach (SeedPiece piece in SeedLook.Pictures)
            {
                (float w, float h) = look.RestOf(piece);
                (string key, Func<int, int, byte[]> render) = look.Picture(piece);
                p.Picture(key, Box.FromCenter(look.Bed(0).CenterX, look.Bed(0).CenterY, w, h), render);
            }

            (float side, _) = look.RestOf(SeedPiece.Cube);
            PlacedCube(p, Box.FromCenter(look.Bed(0).CenterX, look.Bed(0).CenterY, side, side), RoundMaterial.All[look.Material], look.Count, false);
            PlacedCube(p, Box.FromCenter(look.Bed(0).CenterX, look.Bed(0).CenterY, side, side), RoundMaterial.All[look.Material], look.Count, true);
            RoundPod(p, PodChip.Cube(Box.FromCenter(look.Bed(0).CenterX, look.Bed(0).CenterY, side, side)), RoundMaterial.All[look.Material], look.Count, PodLook.Exposed, false);
            var none = new List<SeedItem>();
            look.Hero(new SeedMoment(1f, -1f, -1f, 0, null, 0f, 1f), none);
            Visuals.Hero(p, none[0].Box, Family.Bloom);
        };

        private static void DrawSeedItem(IPainter p, SeedLook look, SeedItem item)
        {
            Box box = item.Box;
            RoundMaterial material = RoundMaterial.All[look.Material];
            switch (item.Piece)
            {
                case SeedPiece.Hero:
                    // Nothing of her shows under the places' panel she stands behind.
                    p.PushClip(new Box(0f, 0f, p.Width, look.Floor));
                    Visuals.Hero(p, box, Family.Bloom);
                    p.PopClip();
                    return;
                case SeedPiece.Hands:
                {
                    (Box left, Box right) = RoundLook.HeroHands(box, Family.Bloom);
                    foreach (Box hand in new[] { left, right })
                    {
                        p.PushClipRound(hand, hand.Width / 2f);
                        Visuals.Hero(p, box, Family.Bloom);
                        p.PopClip();
                    }

                    return;
                }
            }

            // Every picture is made once at its rest size and scaled.
            (float w, float h) = look.RestOf(item.Piece);
            Box at = Box.FromCenter(box.CenterX, box.CenterY, w, h);
            p.PushAlpha(item.Alpha);
            p.PushRotate(item.Turn, box.CenterX, box.CenterY);
            p.PushSquash(box.Width / w, box.Height / h, box.CenterX, box.CenterY);
            switch (item.Piece)
            {
                case SeedPiece.Cube:
                    PlacedCube(p, at, material, look.Count, false);
                    break;
                case SeedPiece.Ghost:
                    PlacedCube(p, at, material, look.Count, true);
                    break;
                case SeedPiece.Pod:
                    RoundPod(p, PodChip.Cube(at), material, look.Count, PodLook.Exposed, false);
                    break;
                default:
                {
                    (string key, Func<int, int, byte[]> render) = look.Picture(item.Piece);
                    p.Picture(key, at, render);
                    break;
                }
            }

            p.PopTransform();
            p.PopTransform();
            p.PopAlpha();
        }
    }
}
