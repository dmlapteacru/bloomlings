using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>Bloom's Nectar's page (the owner's mockup of 2026-12-16): its layout on phones and a tablet, its places and tray, its motion, its pictures.</summary>
    public class BloomNectarLookTests
    {
        private static IEnumerable<(BloomNectarRegions R, Box Safe, float U, NectarRecipe Recipe)> Pages()
        {
            var game = new BloomNectarGame();
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1080f, 2520f, 120f, 70f), (1536f, 2048f, 48f, 32f) })
            {
                var safe = new Box(0f, top, w, h - bottom);
                float u = DesignTokens.ScaleFor(w, h);
                foreach (NectarRecipe recipe in NectarRecipes.All)
                {
                    yield return (BloomNectarLook.Page(safe, u, recipe.Slots, recipe.Kinds.Length, game.FitSlots), safe, u, recipe);
                }
            }
        }

        [Test]
        public void ThePage_StacksTheMockupsRows_InTheSafeArea_TheJarOnTheFrame()
        {
            foreach ((BloomNectarRegions r, Box safe, _, NectarRecipe recipe) in Pages())
            {
                string shape = safe + " " + recipe.Slots + " of " + recipe.Kinds.Length;
                foreach (Box b in new[] { r.Info, r.Close, r.Logo, r.Bar, r.Timer, r.Jar, r.Frame, r.Title, r.Tray, r.Mix, r.Drops })
                {
                    Assert.That(b.Within(safe), Is.True, shape + " " + b);
                }

                Assert.That(r.Info.Right < r.Logo.Left && r.Logo.Right < r.Close.Left, Is.True, shape + ": info, the logo, close");
                Assert.That(r.Bar.Top, Is.GreaterThanOrEqualTo(r.Logo.Bottom - 1f), shape);
                Assert.That(r.Timer.Top, Is.GreaterThanOrEqualTo(r.Bar.Bottom), shape);
                Assert.That(r.Jar.Top, Is.GreaterThanOrEqualTo(r.Timer.Bottom), shape + ": the jar under the time left");
                Assert.That(r.Frame.Top, Is.LessThan(r.Jar.Bottom), shape + ": the jar standing on the frame");
                Assert.That(r.Title.Top, Is.GreaterThanOrEqualTo(r.Jar.Bottom - (r.Jar.Height * 0.1f)), shape + ": the title under the jar");
                Assert.That(r.Tray.Top, Is.GreaterThanOrEqualTo(r.Frame.Bottom), shape + ": the tray under the frame");
                Assert.That(r.Mix.Top, Is.GreaterThanOrEqualTo(r.Tray.Bottom), shape + ": Mix under the tray");
                Assert.That(r.Drops.Left, Is.GreaterThan(r.Mix.Right), shape + ": the drops beside Mix");
                Assert.That(r.Mix.CenterX, Is.EqualTo(safe.CenterX).Within(1f), shape + ": Mix in the middle");
            }
        }

        [Test]
        public void ThePlaces_AreOneSizeInEveryRecipe_InsideThePanel_FiveRowsAtLeast()
        {
            foreach (IGrouping<Box, (BloomNectarRegions R, Box Safe, float U, NectarRecipe Recipe)> page in Pages().GroupBy(p => p.Safe))
            {
                var all = page.ToList();
                Assert.That(all.Select(p => (p.R.CellWidth, p.R.CellHeight)).Distinct().Count(), Is.EqualTo(1), page.Key + ": one place size");
                foreach ((BloomNectarRegions r, _, float u, NectarRecipe recipe) in all)
                {
                    string shape = page.Key + " " + recipe.Slots;
                    Assert.That((r.Columns, r.Rows >= BloomNectarLook.LeastRows, r.Rows <= BloomNectarLook.MostRows), Is.EqualTo((recipe.Slots, true, true)), shape);
                    Assert.That(r.CellHeight, Is.GreaterThan(60f * u), shape + ": places big enough to read");
                    Box grid = BloomNectarLook.Grid(r);
                    Assert.That(grid.Within(r.Panel.Inset(-0.5f)), Is.True, shape + ": the places inside the cream panel");
                    Assert.That(grid.Top, Is.GreaterThanOrEqualTo(r.Title.Bottom), shape + ": under the title");
                    Assert.That(grid.CenterX, Is.EqualTo(r.Panel.CenterX).Within(1f), shape + ": in the panel's middle");
                    Box last = BloomNectarLook.Cell(r, r.Columns - 1, r.Rows - 1);
                    Assert.That(last.Right, Is.EqualTo(grid.Right).Within(0.01f));
                    Assert.That(last.Bottom, Is.EqualTo(grid.Bottom).Within(0.01f));
                }
            }
        }

        [Test]
        public void TheTray_HoldsTheTakeBackTileAndEveryIngredient_EachTapBigEnough_NoneOverlapping()
        {
            foreach ((BloomNectarRegions r, Box safe, float u, NectarRecipe recipe) in Pages())
            {
                string shape = safe + " " + recipe.Kinds.Length;
                Assert.That(r.TrayTiles.Count, Is.EqualTo(recipe.Kinds.Length + 1));
                Assert.That(r.TrayHits.Count, Is.EqualTo(r.TrayTiles.Count));
                float min = DesignTokens.Size.TouchMin * u * 0.95f;
                for (int i = 0; i < r.TrayHits.Count; i++)
                {
                    Box hit = r.TrayHits[i];
                    Assert.That(System.Math.Min(hit.Width, hit.Height), Is.GreaterThanOrEqualTo(min), shape + ": a tap's box " + hit);
                    Assert.That(r.TrayTiles[i].Within(hit), Is.True, shape + ": the tile inside its tap's box");
                    Assert.That(r.TrayTiles[i].Within(r.Tray), Is.True, shape + ": on the plank");
                    if (i > 0)
                    {
                        Assert.That(hit.Left, Is.GreaterThan(r.TrayHits[i - 1].Right), shape + ": a pixel apart");
                    }
                }

                Assert.That(System.Math.Min(r.Mix.Height, r.Drops.Height), Is.GreaterThanOrEqualTo(min), shape + ": Mix and the drops big enough");
            }
        }

        [Test]
        public void TheGrid_ShowsTheLatestMixes_AndTheRowBeingFilledUnderThem()
        {
            Assert.That(BloomNectarLook.Shown(7, 0, true), Is.EqualTo((0, 0)));
            Assert.That(BloomNectarLook.Shown(7, 3, true), Is.EqualTo((0, 3)));
            Assert.That(BloomNectarLook.Shown(7, 6, true), Is.EqualTo((0, 6)), "the last row the one being filled");
            Assert.That(BloomNectarLook.Shown(7, 7, true), Is.EqualTo((1, 6)), "the first mix scrolls off");
            Assert.That(BloomNectarLook.Shown(7, 9, true), Is.EqualTo((3, 6)));
            Assert.That(BloomNectarLook.Shown(7, 7, false), Is.EqualTo((0, -1)), "guessed: every row a mix");
            Assert.That(BloomNectarLook.Shown(7, 9, false), Is.EqualTo((2, -1)));
        }

        [Test]
        public void TheMotion_PopsAPut_TurnsAMixsPlacesOneAfterAnother_AndHopsTheJar()
        {
            Assert.That(BloomNectarLook.Put(-0.1f), Is.EqualTo(0f));
            Assert.That(BloomNectarLook.Put(0f), Is.EqualTo(0.6f).Within(1e-4f));
            Assert.That(BloomNectarLook.Put(BloomNectarLook.PutSeconds * 0.6f), Is.GreaterThan(1f));
            Assert.That(BloomNectarLook.Put(BloomNectarLook.PutSeconds), Is.EqualTo(1f));

            Assert.That(BloomNectarLook.Flip(0f, 0), Is.EqualTo((1f, false)));
            (float half, bool shows) = BloomNectarLook.Flip(BloomNectarLook.FlipSeconds * 0.5f, 0);
            Assert.That(half, Is.EqualTo(0f).Within(1e-3f));
            Assert.That(BloomNectarLook.Flip(BloomNectarLook.FlipSeconds * 0.75f, 0).Shows, Is.True, "the mark shows on the way back up");
            Assert.That(BloomNectarLook.Flip(BloomNectarLook.FlipSeconds * 0.75f, 1).Shows, Is.False, "the next place turns later");
            Assert.That(BloomNectarLook.Flip(BloomNectarLook.RevealSeconds(5), 4), Is.EqualTo((1f, true)), "every place shown once the reveal is over");
            _ = shows;

            Assert.That(BloomNectarLook.Brew(-1f), Is.EqualTo((0f, 0f)));
            Assert.That(BloomNectarLook.Brew(0.25f).Hop, Is.GreaterThan(0.08f), "the jar hops");
            Assert.That(BloomNectarLook.Brew(3f).Hop, Is.EqualTo(0f));
            Assert.That(BloomNectarLook.Brew(3f).Glow, Is.GreaterThan(0f), "and keeps a glow");
            Assert.That(Enumerable.Range(0, BloomNectarLook.Sparkles).Count(i => BloomNectarLook.Sparkle(i, 0.4f).Alpha > 0f), Is.EqualTo(BloomNectarLook.Sparkles));
            Assert.That(BloomNectarLook.Shake(0.1f), Is.Not.EqualTo(0f));
            Assert.That(BloomNectarLook.Shake(BloomNectarLook.ShakeSeconds), Is.EqualTo(0f));
        }

        [Test]
        public void TheMarks_AreGreenYellowGrey_EachItsOwnToken()
        {
            Rgba[] colours = { BloomNectarLook.MarkColor(NectarMark.Right), BloomNectarLook.MarkColor(NectarMark.Elsewhere), BloomNectarLook.MarkColor(NectarMark.Absent) };
            Assert.That(colours.Distinct().Count(), Is.EqualTo(3));
            Assert.That(DesignTokens.Colors.All.Keys.Count(k => k.StartsWith("minigame.nectar.", System.StringComparison.Ordinal)), Is.EqualTo(8), "the marks, the wells and the jar's glow, and the passage's three");
            Assert.That(System.Enum.GetValues(typeof(NectarIngredient)).Cast<NectarIngredient>().Select(BloomNectarLook.FallbackColor).Distinct().Count(), Is.EqualTo(12), "every ingredient's stand-in its own hue");
        }

        [Test]
        public void TheOwnersPictures_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            var pictures = new List<(string Picture, string File)>
            {
                (OwnerPictures.NectarBackground, OwnerPictures.NectarBackgroundFile),
                (OwnerPictures.NectarLogo, OwnerPictures.NectarLogo + ".png"),
                (OwnerPictures.NectarJar, OwnerPictures.NectarJar + ".png"),
                (OwnerPictures.NectarFrame, OwnerPictures.NectarFrame + ".png"),
                (OwnerPictures.NectarTray, OwnerPictures.NectarTray + ".png"),
                (OwnerPictures.NectarBubble, OwnerPictures.NectarBubble + ".png"),
                (OwnerPictures.NectarPassageBodyFile, OwnerPictures.NectarPassageBodyFile),
                (OwnerPictures.NectarPassageSign, OwnerPictures.NectarPassageSign + ".png"),
                (OwnerPictures.NectarPassage, OwnerPictures.NectarPassage + ".png"),
            };
            foreach (NectarIngredient kind in System.Enum.GetValues(typeof(NectarIngredient)))
            {
                pictures.Add((OwnerPictures.NectarIngredientPicture(kind), OwnerPictures.NectarIngredientPicture(kind) + ".png"));
            }

            foreach ((string picture, string file) in pictures)
            {
                Assert.That(File.Exists(Path.Combine(folder, file)), Is.True, file);
                Assert.That(notices, Does.Contain("| `client/Assets/Bloomlings/Art/Decor/Resources/Decor/" + file + "` |"), file);
                Assert.That(source, Does.Contain("`" + file + "`"), file);
                Assert.That(AssetSlots.Has(OwnerPictures.SlotOf(picture)), Is.True, picture);
            }
        }
    }
}
