using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Variants;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Drop's well (17 §8 «Drop Колодец», spec 006 FR-073; the owner's look B1 of 2026-12-27), drawn over the cubes from the kit's
    /// <see cref="WellLook"/>: its list of still pictures, moved, scaled and faded, the number still to go in the pods' count digits,
    /// the Bloomlings jumping in as the level's own walkers, and Drop from his stock frame. What moves for a moment (a jump, its
    /// splash, the finish) never holds the phone's frame.
    /// </summary>
    public static partial class Kit
    {
        private static readonly List<WellItem> WellItems = new List<WellItem>();
        private static (IPainter Painter, WellLook Look) s_well;

        /// <summary>The well <paramref name="look"/> as <paramref name="a"/> shows it at <paramref name="seconds"/> of its idle clock, with the <paramref name="jumpers"/> on their way in.</summary>
        public static void Well(IPainter p, WellLook look, RoundAnimator a, float seconds, IReadOnlyList<WellJumper> jumpers)
        {
            look.Items(a, seconds, jumpers, WellItems);
            WellPictures(p, look);
        }

        /// <summary>The introduction card's well <paramref name="seconds"/> into its loop, with the Bloomlings coming to it.</summary>
        public static void Well(IPainter p, RoundIntroWell look, float seconds)
        {
            look.Items(seconds, WellItems);
            WellPictures(p, look.Look);
        }

        private static void WellPictures(IPainter p, WellLook look)
        {
            if (WellItems.Count == 0)
            {
                return;
            }

            p.Mark(WellLook.Slot);
            s_well = (p, look);
            if (p is IPictureWarmer warmer && warmer.WarmsPictures)
            {
                warmer.Warm(s_wellWarm);
            }

            if (p is ITransientPictures transient)
            {
                // The well itself comes with the board; a jump and the finish show what is ready.
                WellItemsOf(true);
                transient.Transient(s_wellMoving);
            }
            else
            {
                foreach (WellItem item in WellItems)
                {
                    DrawWellItem(p, look, item);
                }
            }
        }

        // What stands at rest is asked for as any part of the page; from the first thing that moves on, only what is ready shows.
        private static readonly Action s_wellMoving = () => WellItemsOf(false);

        private static void WellItemsOf(bool still)
        {
            (IPainter p, WellLook look) = s_well;
            int first = WellItems.FindIndex(i => i.Piece != WellPiece.Count && !IsResting(i.Piece));
            first = first < 0 ? WellItems.Count : first;
            for (int i = still ? 0 : first; i < (still ? first : WellItems.Count); i++)
            {
                DrawWellItem(p, look, WellItems[i]);
            }
        }

        private static bool IsResting(WellPiece piece)
        {
            foreach (WellPiece resting in WellLook.Resting)
            {
                if (resting == piece)
                {
                    return true;
                }
            }

            return false;
        }

        private static readonly Action s_wellWarm = () =>
        {
            (IPainter p, WellLook look) = s_well;
            foreach ((WellPiece piece, int count) in WellLook.Pictures)
            {
                (float w, float h) = look.RestOf(piece);
                for (int i = 0; i < count; i++)
                {
                    (string key, Func<int, int, byte[]> render) = look.Picture(piece, i);
                    p.Picture(key, Box.FromCenter(look.Area.CenterX, look.Area.CenterY, w, h), render);
                }
            }

            Visuals.Hero(p, look.HeroBox, Family.Drop);
        };

        private static void DrawWellItem(IPainter p, WellLook look, WellItem item)
        {
            Box box = item.Box;
            if (item.Cut is { } cut)
            {
                p.PushClipRound(Box.FromCenter(cut.X, cut.Y, cut.R * 2f, cut.R * 2f), cut.R);
            }

            p.PushAlpha(item.Alpha);
            switch (item.Piece)
            {
                case WellPiece.Count:
                    CubeCount(p, box, item.Index, false);
                    break;
                case WellPiece.Walker:
                {
                    // The walker's picture at its own size, squashed about its feet.
                    float size = look.WalkerPixels > 0f ? look.WalkerPixels : box.Width;
                    p.PushRotate(item.Turn, box.CenterX, box.CenterY);
                    p.PushSquash(box.Width / size, box.Height / size, box.CenterX, box.Bottom);
                    Visuals.Walker(p, new Box(box.CenterX - (size * 0.5f), box.Bottom - size, box.CenterX + (size * 0.5f), box.Bottom), RoundMaterial.All[look.Material]);
                    p.PopTransform();
                    p.PopTransform();
                    break;
                }

                case WellPiece.Hero:
                {
                    Box rest = look.HeroBox;
                    p.PushSquash(box.Width / rest.Width, box.Height / rest.Height, box.CenterX, box.Bottom);
                    Visuals.Hero(p, new Box(box.CenterX - (rest.Width * 0.5f), box.Bottom - rest.Height, box.CenterX + (rest.Width * 0.5f), box.Bottom), Family.Drop);
                    p.PopTransform();
                    break;
                }

                default:
                {
                    // Every picture is made once at its rest size and scaled.
                    (float w, float h) = look.RestOf(item.Piece);
                    (string key, Func<int, int, byte[]> render) = look.Picture(item.Piece, item.Index);
                    float scale = box.Width / w;
                    Box at = Box.FromCenter(box.CenterX, box.CenterY, w, h);
                    if (Math.Abs(scale - 1f) > 1e-4f)
                    {
                        p.PushTransform(0f, 0f, scale, box.CenterX, box.CenterY);
                        p.Picture(key, at, render);
                        p.PopTransform();
                    }
                    else
                    {
                        p.Picture(key, at, render);
                    }

                    break;
                }
            }

            p.PopAlpha();
            if (item.Cut.HasValue)
            {
                p.PopClip();
            }
        }
    }
}
