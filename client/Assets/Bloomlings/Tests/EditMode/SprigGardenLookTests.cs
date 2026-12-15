using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>Sprig's Garden's page (the owner's mockup of 2026-12-15): its layout on phones and a tablet, its beds' taps, its motion, its pictures.</summary>
    public class SprigGardenLookTests
    {
        private static IEnumerable<(SprigGardenRegions R, Box Safe, float U, GardenStage Stage)> Pages()
        {
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1080f, 2520f, 120f, 70f), (1536f, 2048f, 48f, 32f) })
            {
                var safe = new Box(0f, top, w, h - bottom);
                float u = DesignTokens.ScaleFor(w, h);
                var game = new SprigGardenGame();
                foreach (GardenStage stage in GardenStages.All)
                {
                    yield return (SprigGardenLook.Page(safe, u, stage.Width, stage.Height, game.FitColumns, game.FitRows), safe, u, stage);
                }
            }
        }

        [Test]
        public void ThePage_StacksTheMockupsRows_InTheSafeArea()
        {
            foreach ((SprigGardenRegions r, Box safe, _, GardenStage stage) in Pages())
            {
                string shape = safe + " " + stage.Width + "×" + stage.Height;
                foreach (Box b in new[] { r.Info, r.Close, r.Logo, r.Bar, r.Timer, r.Find, r.Board, r.Shovel })
                {
                    Assert.That(b.Within(safe), Is.True, shape + " " + b);
                }

                Assert.That(r.Info.Right < r.Logo.Left && r.Logo.Right < r.Close.Left, Is.True, shape + ": info, the logo, close");
                Assert.That(r.Bar.Top, Is.GreaterThanOrEqualTo(r.Logo.Bottom - 1f), shape);
                Assert.That(r.Timer.Top, Is.GreaterThanOrEqualTo(r.Bar.Bottom), shape);
                Assert.That(r.Find.Top, Is.GreaterThanOrEqualTo(r.Timer.Bottom), shape);
                Assert.That(r.Board.Top, Is.GreaterThanOrEqualTo(r.Find.Bottom), shape + ": the board under Find:");
                Assert.That(r.Shovel.Top, Is.GreaterThanOrEqualTo(r.Board.Bottom), shape + ": the shovel under the board");
                Assert.That(r.Shovel.CenterX, Is.EqualTo(safe.CenterX).Within(1f), shape + ": centred, alone (no bomb, no radar)");
            }
        }

        [Test]
        public void ABed_IsOneSizeInEveryGarden_SoTheBoardsDiffer_TheLastFillingThePage()
        {
            var game = new SprigGardenGame();
            Assert.That((game.FitColumns, game.FitRows), Is.EqualTo((GardenStages.All.Max(s => s.Width), GardenStages.All.Max(s => s.Height))));
            foreach (IGrouping<Box, (SprigGardenRegions R, Box Safe, float U, GardenStage Stage)> page in Pages().GroupBy(p => p.Safe))
            {
                var all = page.ToList();
                Assert.That(all.Select(p => p.R.Cell).Distinct().Count(), Is.EqualTo(1), page.Key + ": one bed size");
                Assert.That(all.Select(p => (p.R.Board.Width, p.R.Board.Height)).Distinct().Count(), Is.EqualTo(all.Count), page.Key + ": every board its own size");
                Box first = all[0].R.Board, last = all[all.Count - 1].R.Board;
                Assert.That(first.Width * first.Height, Is.LessThan(last.Width * last.Height * 0.45f), page.Key + ": the first garden much smaller than the last");
                Assert.That(last.Width, Is.GreaterThan(page.Key.Width * 0.8f).Or.GreaterThan((all[0].R.Shovel.Top - all[0].R.Find.Bottom) * 0.8f), page.Key + ": the last one fills the room");
                foreach ((SprigGardenRegions r, _, _, _) in all)
                {
                    float room = r.Shovel.Top - r.Find.Bottom;
                    Assert.That(r.Board.CenterY, Is.EqualTo(r.Find.Bottom + (room / 2f)).Within(2f), page.Key + ": the board in the middle of the room");
                    Assert.That(r.Board.CenterX, Is.EqualTo(page.Key.CenterX).Within(1f), page.Key + ": centred");
                }
            }
        }

        [Test]
        public void TheBeds_AreSquare_InsideTheFramesSoil_AndATapNamesItsBed()
        {
            foreach ((SprigGardenRegions r, Box safe, float u, GardenStage stage) in Pages())
            {
                string shape = safe + " " + stage.Width + "×" + stage.Height;
                Assert.That((r.Columns, r.Rows), Is.EqualTo((stage.Width, stage.Height)));
                Assert.That(r.Cell, Is.GreaterThan(60f * u), shape + ": beds big enough to tap");
                Assert.That(r.Cell, Is.LessThanOrEqualTo((SprigGardenLook.MaxCell * u) + 0.01f), shape);
                Box grid = SprigGardenLook.Grid(r);
                float k = SprigGardenLook.FrameScale(r);
                Box soil = new Box(r.Board.Left + (SprigGardenLook.SoilLeft * k), r.Board.Top + (SprigGardenLook.SoilTop * k), r.Board.Right - (SprigGardenLook.SoilRight * k), r.Board.Bottom - (SprigGardenLook.SoilBottom * k));
                Assert.That(grid.Within(soil.Inset(-0.5f)), Is.True, shape + ": the beds inside the frame's soil");
                Assert.That(grid.CenterX, Is.EqualTo(soil.CenterX).Within(r.Cell * 0.05f), shape + ": centred in it");
                for (int y = 0; y < stage.Height; y++)
                {
                    for (int x = 0; x < stage.Width; x++)
                    {
                        Box bed = SprigGardenLook.Cell(r, x, y);
                        Assert.That(bed.Width, Is.EqualTo(bed.Height).Within(1e-3f));
                        Assert.That(SprigGardenLook.CellAt(r, bed.CenterX, bed.CenterY), Is.EqualTo(((int, int)?)(x, y)), shape);
                    }
                }

                Assert.That(SprigGardenLook.CellAt(r, grid.Left - 1f, grid.CenterY), Is.Null, shape + ": off the grid, no bed");
                Assert.That(SprigGardenLook.CellAt(r, grid.CenterX, grid.Bottom + 1f), Is.Null, shape);
            }
        }

        [Test]
        public void TheFindPanel_HoldsEveryShape_InItsTiles()
        {
            foreach ((SprigGardenRegions r, Box safe, float u, GardenStage stage) in Pages())
            {
                Box[] tiles = SprigGardenLook.FindTiles(r, stage.Shapes.Length, u);
                Assert.That(tiles.Length, Is.EqualTo(stage.Shapes.Length));
                Box label = SprigGardenLook.FindLabel(r);
                for (int i = 0; i < tiles.Length; i++)
                {
                    Assert.That(tiles[i].Within(r.Find), Is.True, safe + ": tile " + i);
                    Assert.That(tiles[i].Left, Is.GreaterThanOrEqualTo(label.Right - 0.01f), safe + ": after Find:");
                    if (i > 0)
                    {
                        Assert.That(tiles[i].Left, Is.GreaterThan(tiles[i - 1].Right), safe + ": apart");
                    }

                    foreach (Box block in SprigGardenLook.ShapeBlocks(stage.Shapes[i], tiles[i]))
                    {
                        Assert.That(block.Within(tiles[i].Inset(-0.5f)), Is.True, safe + ": " + stage.Shapes[i] + " in its tile");
                    }
                }
            }
        }

        [Test]
        public void TheMotion_StartsAndSettles()
        {
            Assert.That(SprigGardenLook.Lift(-1f), Is.EqualTo((1f, 1f, 0f)), "a bed at rest");
            Assert.That(SprigGardenLook.Lift(SprigGardenLook.DigSeconds).Alpha, Is.EqualTo(0f).Within(1e-5f), "gone once lifted");
            Assert.That(SprigGardenLook.GemPop(-0.1f), Is.EqualTo(0f));
            Assert.That(SprigGardenLook.GemPop(SprigGardenLook.GemPopSeconds), Is.EqualTo(1f));
            Assert.That(SprigGardenLook.GemPop(SprigGardenLook.GemPopSeconds * 0.6f), Is.GreaterThan(0.9f), "a little past full on its way");
            Assert.That(SprigGardenLook.FoundGlow(SprigGardenLook.FoundSeconds + 0.1f), Is.EqualTo(0f));
            Assert.That(SprigGardenLook.FoundGlow(SprigGardenLook.FoundSeconds * 0.25f), Is.GreaterThan(0.5f));
            for (int i = 0; i < SprigGardenLook.Crumbs; i++)
            {
                Assert.That(SprigGardenLook.Crumb(i, 0.1f).Alpha, Is.GreaterThan(0f));
                Assert.That(SprigGardenLook.Crumb(i, SprigGardenLook.DigSeconds * 2f).Alpha, Is.EqualTo(0f));
            }
        }

        [Test]
        public void TheGems_TakeTheirOwnColours()
        {
            var colours = new HashSet<Rgba>();
            foreach (GardenShapeKind kind in System.Enum.GetValues(typeof(GardenShapeKind)))
            {
                colours.Add(SprigGardenLook.GemColor(kind));
            }

            Assert.That(colours.Count, Is.EqualTo(7), "one colour a tetromino");
            Assert.That(DesignTokens.Colors.All.Keys.Count(k => k.StartsWith("minigame.garden.gem.", System.StringComparison.Ordinal)), Is.EqualTo(7));
        }

        [Test]
        public void TheOwnersPictures_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            foreach ((string picture, string file) in new[]
            {
                (OwnerPictures.GardenBackground, OwnerPictures.GardenBackgroundFile),
                (OwnerPictures.GardenLogo, OwnerPictures.GardenLogo + ".png"),
                (OwnerPictures.GardenFrame, OwnerPictures.GardenFrame + ".png"),
                (OwnerPictures.GardenTile, OwnerPictures.GardenTile + ".png"),
                (OwnerPictures.GardenBubble, OwnerPictures.GardenBubble + ".png"),
                (OwnerPictures.GardenShovel, OwnerPictures.GardenShovel + ".png"),
                (OwnerPictures.GardenCard, OwnerPictures.GardenCard + ".png"),
            })
            {
                Assert.That(File.Exists(Path.Combine(folder, file)), Is.True, file);
                Assert.That(notices, Does.Contain("| `client/Assets/Bloomlings/Art/Decor/Resources/Decor/" + file + "` |"), file);
                Assert.That(source, Does.Contain("`" + file + "`"), file);
                Assert.That(AssetSlots.Has(OwnerPictures.SlotOf(picture)), Is.True, picture);
            }
        }
    }
}
