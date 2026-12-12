// The four accepted modular heroes in their stock look: the only hero pictures the game ships.
// The 3D-hero Wardrobe and its outfit frames were removed on 2026-12-09 (the owner) and archived in
// archive/wardrobe-3d/; tools/heroanim/stock-heroes.json pins these eight frames (node tools/heroanim/check.mjs).
using System;
using System.Collections.Generic;
using Bloomlings.Core.Variants;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Each family's stock hero: one frontal frame (win, milestone, profile, splash, latch) and one gentle three-quarter
    /// frame for Home, both in <see cref="HeroMotion.Folder"/>. Heroes always wear their stock look (Sprig's leafy hair,
    /// Bloom's petals, Drop's own drop, Twig's acorn hat). Engine-free.
    /// </summary>
    public static class StockHeroArt
    {
        private static readonly HeroFrame SprigFront = new HeroFrame("sprigv2-base-hairleafy", 60, 31, 316, 424, .5f, .68f, .5f, .35f);
        private static readonly HeroFrame BloomFront = new HeroFrame("bloomv2-base-hairpetals", 55, 19, 338, 436, .5f, .68f, .5f, .35f);
        private static readonly HeroFrame DropFront = new HeroFrame("dropv2-base-nativedrop", 100, 74, 250, 381, .5f, .68f, .5f, .35f);
        // The stock Acorn hat's file keeps its bake name.
        private static readonly HeroFrame TwigFront = new HeroFrame("twigv2-base-pumpkinhat", 78, 11, 292, 444, .5f, .68f, .5f, .35f);

        private static readonly HeroFrame SprigHome = new HeroFrame("homehero-sprig-001", 74, 31, 289, 424, .5f, .68f, .5f, .35f);
        private static readonly HeroFrame BloomHome = new HeroFrame("homehero-bloom-001", 55, 19, 338, 436, .5f, .68f, .5f, .35f);
        private static readonly HeroFrame DropHome = new HeroFrame("homehero-drop-000", 94, 74, 246, 381, .5f, .68f, .5f, .35f);
        private static readonly HeroFrame TwigHome = new HeroFrame("homehero-twig-001", 81, 11, 283, 444, .5f, .68f, .5f, .35f);

        /// <summary>The family's frontal stock frame.</summary>
        public static HeroFrame Front(Family family) => family switch
        {
            Family.Sprig => SprigFront,
            Family.Bloom => BloomFront,
            Family.Drop => DropFront,
            Family.Twig => TwigFront,
            _ => throw new ArgumentOutOfRangeException(nameof(family)),
        };

        /// <summary>The family's stock frame turned toward Home's middle.</summary>
        public static HeroFrame Home(Family family) => family switch
        {
            Family.Sprig => SprigHome,
            Family.Bloom => BloomHome,
            Family.Drop => DropHome,
            Family.Twig => TwigHome,
            _ => throw new ArgumentOutOfRangeException(nameof(family)),
        };

        /// <summary>The frame for a view: Home's turned one or the frontal one.</summary>
        public static HeroFrame Of(Family family, bool home) => home ? Home(family) : Front(family);

        /// <summary>Every shipped hero frame: the four frontal ones, then the four Home ones.</summary>
        public static IReadOnlyList<HeroFrame> AllFrames { get; } = new[]
        {
            SprigFront, BloomFront, DropFront, TwigFront, SprigHome, BloomHome, DropHome, TwigHome,
        };

        /// <summary>A restrained common breath until the separate action feature is authored.</summary>
        public static Box PoseCell(Box cell, HeroPose pose, Family family)
        {
            int count = Math.Max(1, HeroMotion.FrameCount(family, pose.Clip));
            float wave = (float)Math.Sin(2 * Math.PI * pose.Index / count);
            float sx = 1 + wave * .003f, sy = 1 + wave * .006f;
            float foot = cell.Top + cell.Height * .9f;
            return new Box(cell.CenterX - cell.Width * sx / 2, foot - (foot - cell.Top) * sy,
                cell.CenterX + cell.Width * sx / 2, foot + (cell.Bottom - foot) * sy);
        }
    }
}
