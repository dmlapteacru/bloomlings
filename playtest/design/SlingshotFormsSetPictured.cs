using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The other way to dress the building set (the owner's question of 2026-12-22: "maybe we can stretch a texture; you
    /// advise"): one flat picture wrapped on a plain form, its sides where the templates of tools/slingshot-skins/set-templates
    /// put them. Three kinds, for the comparison (<c>--slingshot-textures</c>); the game wears the painted sheet.
    /// </summary>
    internal static partial class SlingshotFormsSet
    {
        /// <summary>Added to a design for the form in a picture.</summary>
        public const int PictureDesign = 10000;

        /// <summary>And for the picture's materials on the set's own form, the emblem cut from it and raised (both ways together).</summary>
        public const int RaisedDesign = 20000;

        /// <summary>The pictures at hand, a sheet a kind; none in the game.</summary>
        public static readonly Dictionary<PhysicsItemKind, VolumeSheet> Pictures = new Dictionary<PhysicsItemKind, VolumeSheet>();

        /// <summary>The templates' side (their numbers are pixels of it, <c>make_templates.py</c>'s LAYOUT).</summary>
        private const int TemplateSize = 1024;

        private static bool Pictured(VolumeModelBuilder m, PhysicsItemKind kind, bool raised)
        {
            if (!Pictures.TryGetValue(kind, out VolumeSheet? sheet))
            {
                return false;
            }

            m.Sheet(sheet);
            VolumePaint At(VolumeFamily family, int x, int y, int w, int h, float gloss = 0f, int around = 1)
            {
                float k = sheet.Width / (float)TemplateSize;
                return VolumePaint.Of(family, new VolumeRegion((int)(x * k), (int)(y * k), (int)(w * k), (int)(h * k)), gloss, around);
            }

            // An emblem's box on its side (pixels of the template, from the side's middle) in the same picture.
            void Raise(float[] outline, float size, float sunk, float high, int cx, int cy, float half, VolumeFamily family)
            {
                (float x0, float x1, float y0, float y1) = (0f, 0f, 0f, 0f);
                for (int i = 0; i < outline.Length; i += 2)
                {
                    (x0, x1, y0, y1) = (Math.Min(x0, outline[i]), Math.Max(x1, outline[i]), Math.Min(y0, outline[i + 1]), Math.Max(y1, outline[i + 1]));
                }

                for (int k = 0; k < 4; k++)
                {
                    m.Push().Turn(0f, 1f, 0f, k * Pi / 2f).At(0f, 0f, -H + sunk);
                    m.Emblem(outline, size / 2f, high, 0.042f, At(family, (int)(cx + (x0 * half)), (int)(cy - (y1 * half)), (int)((x1 - x0) * half), (int)((y1 - y0) * half)));
                    m.Pop();
                }
            }

            switch (kind)
            {
                case PhysicsItemKind.Block:
                {
                    VolumePaint front = At(VolumeFamily.Wood, 16, 16, 488, 488), side = At(VolumeFamily.Wood, 520, 16, 488, 488), top = At(VolumeFamily.Wood, 16, 520, 488, 488);
                    if (raised)
                    {
                        m.Coffer(U, U, U, Round, Frame, Sunk, VolumeFaces.All(top));
                        Raise(Flower, 0.38f, Sunk, 0.024f, 260, 260, 145f, VolumeFamily.Wood);
                        return true;
                    }

                    m.Box(U, U, U, Round, new VolumeFaces { Front = front, Back = front, Left = side, Right = side, Top = top, Bottom = top }, 0.27f);
                    return true;
                }

                case PhysicsItemKind.Beam:
                {
                    VolumePaint front = At(VolumeFamily.Porcelain, 16, 16, 312, 936), side = At(VolumeFamily.Porcelain, 352, 16, 312, 936), end = At(VolumeFamily.Porcelain, 688, 16, 312, 312);
                    if (raised)
                    {
                        // The stone beside the leaf twice over: a side's upper part and the same turned over is not worth a region here.
                        VolumePaint stone = At(VolumeFamily.Porcelain, 688, 352, 312, 588);
                        m.Coffer(U, 3f * U, U, 0.075f, 0.05f, 0.018f, new VolumeFaces { Front = stone, Back = stone, Left = stone, Right = stone, Top = end, Bottom = end }, 0.32f);
                        Raise(LeafShape, 0.42f * 1.05f, 0.018f, 0.018f, 172, 484, 107f, VolumeFamily.Wood);
                        return true;
                    }

                    m.Box(U, 3f * U, U, 0.075f, new VolumeFaces { Front = front, Back = front, Left = side, Right = side, Top = end, Bottom = end }, 0.27f);
                    return true;
                }

                case PhysicsItemKind.Preserve:
                {
                    float neck = H - (U * PhysicsVolumes.SetLidShare);

                    // What goes round it twice meets at the front: a quarter turn brings a middle there.
                    m.Push().Turn(0f, 1f, 0f, Pi / 2f);
                    m.Lathe(new VolumeProfile().Paint(At(VolumeFamily.Honey, 480, 680, 320, 320)).To(0f, -H).To(0.24f, -H).Paint(At(VolumeFamily.Glass, 16, 16, 992, 508, 1f, 2)).Round(0.318f, -H, 0.08f)
                        .To(0.318f, neck - 0.09f).Curve(0.318f, neck - 0.02f, 0.29f, neck, 3).Paint(At(VolumeFamily.Honey, 480, 680, 320, 320)).To(0f, neck), 20);
                    m.Lathe(new VolumeProfile().Paint(new VolumePaint(VolumeFamily.Matte, C.BadgeHard.Darken(0.4f))).To(0f, neck + 0.0005f).To(0.3f, neck + 0.0005f)
                        .Paint(At(VolumeFamily.Lacquer, 480, 560, 528, 72, 0.7f, 2)).Round(0.306f, neck + 0.001f, 0.008f).To(0.306f, H - 0.03f).Round(0.304f, H, 0.026f).To(0.27f, H), 20);
                    m.Pop();
                    m.Disc(0.27f, H, At(VolumeFamily.Porcelain, 16, 560, 440, 440, 0.2f), -1, 1f, 0f, 20);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
