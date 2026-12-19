using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The recipes' shortcuts (<see cref="ShopBodyRaster.FastPaths"/>, the playtest's lag of 2026-12-19: the Shop's cards were
    /// its slowest pictures) give the same bytes as the whole recipe at every sample.
    /// </summary>
    public class ShopBodyRasterTests
    {
        private static IEnumerable<(string Name, Func<int, int, byte[]> Make)> Recipes()
        {
            foreach (ShopGroup group in new[] { ShopGroup.Bundles, ShopGroup.Boosters, ShopGroup.Popular, ShopGroup.Royal, ShopGroup.Mint, ShopGroup.Coins, ShopGroup.Plain })
            {
                ShopGroup g = group;
                yield return ("card/" + g, (w, h) => ShopBodyDesign.Surface(ShopVisualKind.Card, w, h, g));
                yield return ("reward/" + g, (w, h) => ShopBodyDesign.Surface(ShopVisualKind.RewardBox, w, h, g));
                yield return ("corner/" + g, (w, h) => ShopBodyDesign.Surface(ShopVisualKind.Corner, w, h, g));
            }

            yield return ("well", (w, h) => ShopBodyDesign.Surface(ShopVisualKind.Well, w, h));
            yield return ("slot panel", (w, h) => ShopBodyRaster.Framed(w, h, 0.20f, GameplaySkin.StoneRim, ShopBodyDesign.Card, 0.035f, true));
            yield return ("stone", (w, h) => GameplaySkin.Stone(w, h, 0.3f));
            yield return ("booster", GameplaySkin.Booster);
            yield return ("clearing card", ShopCatalogDesign.ClearingSurface);
            yield return ("nav button", (w, h) => NavigationSkin.Button(w, h, 1, true));
        }

        [Test]
        public void FastPaths_GiveTheWholeRecipesBytes()
        {
            var sizes = new[] { (8, 8), (24, 40), (96, 64), (233, 117), (416, 280), (1064, 224) };
            bool before = ShopBodyRaster.FastPaths;
            try
            {
                foreach ((string name, Func<int, int, byte[]> make) in Recipes())
                {
                    foreach ((int w, int h) in sizes)
                    {
                        ShopBodyRaster.FastPaths = false;
                        byte[] whole = make(w, h);
                        ShopBodyRaster.FastPaths = true;
                        byte[] fast = make(w, h);
                        Assert.That(fast, Is.EqualTo(whole), name + " at " + w + "x" + h);
                    }
                }
            }
            finally
            {
                ShopBodyRaster.FastPaths = before;
            }
        }

        [Test]
        public void FastPaths_MakeABigCardFaster()
        {
            bool before = ShopBodyRaster.FastPaths;
            try
            {
                ShopBodyDesign.Surface(ShopVisualKind.Card, 64, 64, ShopGroup.Popular);
                long Time(bool deep)
                {
                    ShopBodyRaster.FastPaths = deep;
                    var watch = System.Diagnostics.Stopwatch.StartNew();
                    ShopBodyDesign.Surface(ShopVisualKind.Card, 1064, 560, ShopGroup.Popular);
                    ShopBodyDesign.Surface(ShopVisualKind.Card, 1064, 424, ShopGroup.Bundles);
                    return watch.ElapsedTicks;
                }

                // The best of three runs each, so a pause of the machine's does not decide it; the shortcuts make it about three
                // to four times faster, the bound asks for less.
                Time(true);
                long whole = long.MaxValue, fast = long.MaxValue;
                for (int run = 0; run < 3; run++)
                {
                    whole = Math.Min(whole, Time(false));
                    fast = Math.Min(fast, Time(true));
                }

                Assert.That(fast, Is.LessThan(whole * 0.7), "the deep inside is most of a card");
            }
            finally
            {
                ShopBodyRaster.FastPaths = before;
            }
        }
    }
}
