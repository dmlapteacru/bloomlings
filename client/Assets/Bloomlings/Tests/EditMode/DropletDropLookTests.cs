using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>Droplet Drop's page (the owner's mockup of 2026-12-16): its layout on phones and a tablet, the lanes and leaves, a drop's fall, its pictures.</summary>
    public class DropletDropLookTests
    {
        private static IEnumerable<(DropletDropRegions R, Box Safe, float U)> Pages()
        {
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1080f, 2520f, 120f, 70f), (1536f, 2048f, 48f, 32f) })
            {
                var safe = new Box(0f, top, w, h - bottom);
                float u = DesignTokens.ScaleFor(w, h);
                yield return (DropletDropLook.Page(safe, u), safe, u);
            }
        }

        [Test]
        public void ThePage_StacksTheMockupsRows_InTheSafeArea()
        {
            foreach ((DropletDropRegions r, Box safe, _) in Pages())
            {
                foreach (Box b in new[] { r.Info, r.Close, r.Logo, r.Bar, r.Timer, r.Points, r.Plank, r.Drops }.Concat(r.Pots))
                {
                    Assert.That(b.Within(safe), Is.True, safe + " " + b);
                }

                Assert.That(r.Info.Right < r.Logo.Left && r.Logo.Right < r.Close.Left, Is.True, safe + ": info, the logo, close");
                Assert.That(r.Bar.Top, Is.GreaterThanOrEqualTo(r.Logo.Bottom - 1f), safe.ToString());
                Assert.That(r.Timer.Top >= r.Bar.Bottom && r.Points.Top >= r.Bar.Bottom && r.Points.Left > r.Timer.Right, Is.True, safe + ": the time left and the points side by side under the bar");
                Assert.That(r.Branch.Top, Is.GreaterThanOrEqualTo(r.Timer.Bottom), safe + ": the branch under them");
                Assert.That(r.RowYs[0] - (r.LeafHeight / 2f), Is.GreaterThan(r.HangY + (r.DropHeight / 2f)), safe + ": the leaves under the hanging drops");
                Assert.That(r.Pots[0].Top, Is.GreaterThan(r.RowYs[r.RowYs.Count - 1] + (r.LeafHeight / 2f)), safe + ": the pots under the leaves");
                Assert.That(r.Drops.Top, Is.GreaterThanOrEqualTo(r.Plank.Bottom), safe + ": the drops' card under the plank");
                Assert.That(r.Drops.CenterX, Is.EqualTo(safe.CenterX).Within(1f));
            }
        }

        [Test]
        public void TheLanes_HoldAHangingDropAPotAndATapEach_TheLeavesInRowsOfSixAndFive()
        {
            foreach ((DropletDropRegions r, Box safe, float u) in Pages())
            {
                Assert.That(r.StartHits.Count, Is.EqualTo(DropletBoard.Lanes));
                Assert.That(r.Pots.Count, Is.EqualTo(DropletBoard.Lanes));
                Assert.That(r.RowYs.Count, Is.EqualTo(DropletBoard.LeafRows));
                float min = DesignTokens.Size.TouchMin * u * 0.95f;
                for (int lane = 0; lane < DropletBoard.Lanes; lane++)
                {
                    Box hit = r.StartHits[lane];
                    Assert.That(System.Math.Min(hit.Width, hit.Height), Is.GreaterThanOrEqualTo(min), safe + ": lane " + lane + "'s tap");
                    Assert.That(DropletDropLook.Hanging(r, lane).Within(hit), Is.True, safe + ": its drop inside its tap");
                    Assert.That(r.Pots[lane].CenterX, Is.EqualTo(DropletDropLook.X(r, lane)).Within(0.5f), safe + ": its pot under it");
                    if (lane > 0)
                    {
                        Assert.That(hit.Left, Is.GreaterThan(r.StartHits[lane - 1].Right));
                        Assert.That(r.Pots[lane].Left, Is.GreaterThanOrEqualTo(r.Pots[lane - 1].Right - 0.5f), "pots side by side");
                    }
                }

                for (int row = 1; row < r.RowYs.Count; row++)
                {
                    Assert.That(r.RowYs[row] - r.RowYs[row - 1], Is.GreaterThan(r.LeafHeight), safe + ": rows apart");
                }

                Assert.That(DropletDropLook.Leaf(r, 0, 0f).Left, Is.GreaterThanOrEqualTo(safe.Left), "the outer leaves on the page");
                Assert.That(DropletDropLook.Leaf(r, 0, DropletBoard.Lanes - 1).Right, Is.LessThanOrEqualTo(safe.Right));
            }
        }

        [Test]
        public void ADrop_FallsOntoTheFirstLeaf_HopsLeafToLeaf_AndSinksIntoItsPot()
        {
            (DropletDropRegions r, _, _) = Pages().First();
            float[] path = DropletBoard.Fall(3, 0b1010_0110u);
            Assert.That(DropletDropLook.DropAt(r, path, -0.1f), Is.Null);
            Assert.That(DropletDropLook.DropAt(r, path, DropletDropLook.FallTotal), Is.Null, "gone once in its pot");
            (float x0, float y0, float a0) = DropletDropLook.DropAt(r, path, 0f)!.Value;
            Assert.That((x0, a0), Is.EqualTo((DropletDropLook.X(r, 3), 1f)));
            Assert.That(y0, Is.EqualTo(r.HangY).Within(0.5f), "from where it hung");
            for (int row = 0; row < DropletBoard.LeafRows; row++)
            {
                (float x, float y, _) = DropletDropLook.DropAt(r, path, DropletDropLook.HitAt(row) + 1e-4f)!.Value;
                Assert.That(x, Is.EqualTo(DropletDropLook.X(r, path[row])).Within(1f), "on leaf row " + row);
                Assert.That(y, Is.LessThan(r.RowYs[row]), "resting on its top");
                Assert.That(DropletBoard.HasLeaf(row, path[row]), Is.True);
            }

            (float xe, float ye, float ae) = DropletDropLook.DropAt(r, path, DropletDropLook.FallTotal - 0.01f)!.Value;
            Box pot = r.Pots[(int)System.Math.Round(path[path.Length - 1])];
            Assert.That(xe, Is.EqualTo(pot.CenterX).Within(1f), "over its pot");
            Assert.That(ye, Is.GreaterThan(pot.Top), "into it");
            Assert.That(ae, Is.LessThan(0.2f), "fading");
        }

        [Test]
        public void TheMotion_WigglesAStruckLeaf_PulsesThePot_AndRisesItsPoints()
        {
            Assert.That(DropletDropLook.Wiggle(-0.1f), Is.EqualTo(0f));
            Assert.That(System.Math.Abs(DropletDropLook.Wiggle(0.06f)), Is.GreaterThan(4f));
            Assert.That(DropletDropLook.Wiggle(DropletDropLook.WiggleSeconds), Is.EqualTo(0f));
            Assert.That(DropletDropLook.Gain(0.1f).Scale, Is.GreaterThan(1.05f));
            Assert.That(DropletDropLook.Gain(0.5f).Rise, Is.GreaterThan(DropletDropLook.Gain(0.1f).Rise), "+N rises");
            Assert.That(DropletDropLook.Gain(DropletDropLook.GainSeconds).Alpha, Is.EqualTo(0f));
            Assert.That(DropletDropLook.HitAt(DropletBoard.LeafRows - 1), Is.LessThan(DropletDropLook.FallTotal));
            Assert.That(DropletDropLook.Shake(0.1f), Is.Not.EqualTo(0f));
        }

        [Test]
        public void TheOwnersPictures_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            foreach ((string picture, string file) in new[]
            {
                (OwnerPictures.DropletBackground, OwnerPictures.DropletBackgroundFile),
                (OwnerPictures.DropletLogo, OwnerPictures.DropletLogo + ".png"),
                (OwnerPictures.DropletBranch, OwnerPictures.DropletBranch + ".png"),
                (OwnerPictures.DropletDrop, OwnerPictures.DropletDrop + ".png"),
                (OwnerPictures.DropletLeaf, OwnerPictures.DropletLeaf + ".png"),
                (OwnerPictures.DropletPot, OwnerPictures.DropletPot + ".png"),
                (OwnerPictures.DropletPlank, OwnerPictures.DropletPlank + ".png"),
                (OwnerPictures.DropletBubble, OwnerPictures.DropletBubble + ".png"),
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
