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
                    Assert.That(tiles[i].Within(SprigGardenLook.FindWell(r)), Is.True, safe + ": tile " + i + " inside the card's well");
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
        public void TheSilhouettes_AreTurnedAsTheShapesLieOnTheBeds()
        {
            // The owner's word of 2026-12-16: "the silhouette must match the shape on the beds".
            var box = new Box(0f, 0f, 120f, 120f);
            foreach (GardenShapeKind kind in System.Enum.GetValues(typeof(GardenShapeKind)))
            {
                for (int turn = 0; turn < GardenShapes.Turns(kind); turn++)
                {
                    (int X, int Y)[] beds = GardenShapes.Cells(kind, turn).Select(c => (c.X + 3, c.Y + 2)).ToArray();
                    Box[] blocks = SprigGardenLook.ShapeBlocks(beds, box);
                    float size = blocks[0].Width;
                    for (int k = 1; k < beds.Length; k++)
                    {
                        Assert.That((blocks[k].Left - blocks[0].Left) / size, Is.EqualTo(beds[k].Item1 - beds[0].Item1).Within(1e-3f), kind + " turn " + turn + ": block " + k + " across as on the beds");
                        Assert.That((blocks[k].Top - blocks[0].Top) / size, Is.EqualTo(beds[k].Item2 - beds[0].Item2).Within(1e-3f), kind + " turn " + turn + ": and down");
                        Assert.That(blocks[k].Within(box.Inset(-0.01f)), Is.True, kind + " turn " + turn + ": inside its slot");
                    }
                }
            }
        }

        [Test]
        public void AFoundShape_FliesOutOfTheBeds_BlockByBlock_AndPlopsIntoItsSilhouette()
        {
            var from = new Box(100f, 900f, 180f, 980f);
            var to = new Box(500f, 200f, 540f, 240f);
            Assert.That(SprigGardenLook.FlyBox(from, to, 0, SprigGardenLook.FlightStart(0) - 0.01f), Is.Null, "on the bed while it glows");
            Box start = SprigGardenLook.FlyBox(from, to, 0, SprigGardenLook.FlightStart(0) + 1e-4f)!.Value;
            Assert.That((start.CenterX, start.CenterY), Is.EqualTo((from.CenterX, from.CenterY)).Using<(float, float)>((a, b) => System.Math.Abs(a.Item1 - b.Item1) < 1f && System.Math.Abs(a.Item2 - b.Item2) < 1f), "from its bed");
            Box mid = SprigGardenLook.FlyBox(from, to, 0, SprigGardenLook.FlightStart(0) + (SprigGardenLook.FlySeconds * 0.5f))!.Value;
            Assert.That(mid.CenterY, Is.LessThan(from.CenterY).And.GreaterThan(to.CenterY), "on its way up");
            Assert.That(mid.Width, Is.GreaterThan((from.Width + to.Width) / 2f), "swelling a little");
            Assert.That(SprigGardenLook.FlyBox(from, to, 0, SprigGardenLook.LandAt(0)), Is.Null, "landed");
            Assert.That(SprigGardenLook.FlightStart(1), Is.GreaterThan(SprigGardenLook.FlightStart(0)), "one block after another");
            Assert.That(SprigGardenLook.LandedAfter(), Is.EqualTo(SprigGardenLook.LandAt(3)).Within(1e-5f));
            (float px, float py) = SprigGardenLook.Plop(0.01f);
            Assert.That(px > 1.1f && py < 0.9f, Is.True, "a plop: squashed wide as it lands");
            Assert.That(SprigGardenLook.Plop(SprigGardenLook.PlopSeconds), Is.EqualTo((1f, 1f)));
            Assert.That(SprigGardenLook.SlotPop(-0.1f), Is.EqualTo((1f, 0f)), "no check before the last block is in");
            Assert.That(SprigGardenLook.SlotPop(SprigGardenLook.SlotPopSeconds * 0.5f).Scale, Is.GreaterThan(1.1f));
            Assert.That(SprigGardenLook.SlotPop(SprigGardenLook.SlotPopSeconds + 0.1f), Is.EqualTo((1f, 1f)));
        }

        [Test]
        public void TheMotion_StartsAndSettles()
        {
            Assert.That(SprigGardenLook.FoundGlow(SprigGardenLook.FoundSeconds + 0.1f), Is.EqualTo(0f));
            Assert.That(SprigGardenLook.FoundGlow(SprigGardenLook.FoundSeconds * 0.25f), Is.GreaterThan(0.5f));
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
        public void TheGemsSheet_HoldsACellAShape_CutInTheTokensColours()
        {
            byte[] png = File.ReadAllBytes(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder, OwnerPictures.GardenGems + ".png"));
            Assert.That(((png[16] << 24) | (png[17] << 16) | (png[18] << 8) | png[19], (png[20] << 24) | (png[21] << 16) | (png[22] << 8) | png[23]), Is.EqualTo((SprigGardenGemSheet.Width, SprigGardenGemSheet.Height)));
            var sheet = new Box(0f, 0f, SprigGardenGemSheet.Width, SprigGardenGemSheet.Height);
            var kinds = new[] { GardenShapeKind.I, GardenShapeKind.O, GardenShapeKind.T, GardenShapeKind.L, GardenShapeKind.J, GardenShapeKind.S, GardenShapeKind.Z };
            float right = 0f;
            for (int i = 0; i < kinds.Length; i++)
            {
                Box cell = SprigGardenLook.GemCell(kinds[i]);
                Assert.That(cell.Within(sheet) && cell.Left > right, Is.True, kinds[i] + ": its own cell");
                Assert.That(cell.Width, Is.EqualTo(cell.Height), kinds[i] + ": square, as a bed");
                Assert.That(SprigGardenLook.GemColor(kinds[i]), Is.EqualTo(Rgba.FromHex(SprigGardenGemSheet.Colours[i])), kinds[i] + ": run tools/sprig-garden/gem_sheet.py after changing its token");
                right = cell.Right;
            }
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
                (OwnerPictures.GardenDig, OwnerPictures.GardenDig + ".png"),
                (OwnerPictures.GardenGems, OwnerPictures.GardenGems + ".png"),
                (OwnerPictures.GardenPassageEarthFile, OwnerPictures.GardenPassageEarthFile),
                (OwnerPictures.GardenPassageEdges, OwnerPictures.GardenPassageEdges + ".png"),
                (OwnerPictures.GardenPassage, OwnerPictures.GardenPassage + ".png"),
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
