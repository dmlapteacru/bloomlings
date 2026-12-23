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
                foreach (Box b in new[] { r.Info, r.Close, r.Logo, r.Bar, r.Timer, r.Plank, r.Drops }.Concat(r.Pots))
                {
                    Assert.That(b.Within(safe), Is.True, safe + " " + b);
                }

                Assert.That(r.Info.Right < r.Logo.Left && r.Logo.Right < r.Close.Left, Is.True, safe + ": info, the logo, close");
                Assert.That(r.Bar.Top - (ProgressBarLook.PlaqueRise * r.Bar.Height), Is.GreaterThanOrEqualTo(r.Logo.Bottom - 1f), safe + ": the bar's plaque under the logo (one bar, the points on its plaque)");
                Assert.That(r.Timer.Top >= r.Bar.Bottom && System.Math.Abs(r.Timer.CenterX - safe.CenterX) < 1f, Is.True, safe + ": the time left under the bar's middle");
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
        public void TheMotion_WigglesAStruckLeaf_AndShakesARefusedTap()
        {
            Assert.That(DropletDropLook.Wiggle(-0.1f), Is.EqualTo(0f));
            Assert.That(System.Math.Abs(DropletDropLook.Wiggle(0.06f)), Is.GreaterThan(4f));
            Assert.That(DropletDropLook.Wiggle(DropletDropLook.WiggleSeconds), Is.EqualTo(0f));
            Assert.That(DropletDropLook.HitAt(DropletBoard.LeafRows - 1), Is.LessThan(DropletDropLook.FallTotal));
            Assert.That(DropletDropLook.Shake(0.1f), Is.Not.EqualTo(0f));
        }

        [Test]
        public void ALanding_DivesThroughTheMouth_SquashesThePot_ThenSpringsItUp_AndSplashes()
        {
            float enter = DropletDropLook.EnterAt, delay = DropletDropLook.SplashDelay;
            Assert.That(enter + DropletDropLook.SinkSeconds, Is.EqualTo(DropletDropLook.FallTotal).Within(1e-5f), "the dive is the fall's last part");
            Assert.That(DropletDropLook.Dive(0f), Is.EqualTo((1f, 1f)));
            (float dx, float dy) = DropletDropLook.Dive(DropletDropLook.SinkSeconds * 0.5f);
            Assert.That(dx < 0.9f && dy > 1.15f, Is.True, "thinner and longer as it dives");

            Assert.That(DropletDropLook.Squash(0f), Is.EqualTo((1f, 1f)), "still until the water lands");
            (float qx, float qy) = DropletDropLook.Squash(delay + 0.065f);
            Assert.That(qx > 1.05f && qy < 0.93f, Is.True, "squashed as it lands");
            (float tx, float ty) = DropletDropLook.Squash(delay + 0.195f);
            Assert.That(tx < 0.99f && ty > 1.02f, Is.True, "then springing up taller and thinner");
            Assert.That(DropletDropLook.Squash(delay + DropletDropLook.SquashSeconds), Is.EqualTo((1f, 1f)), "settled");

            Assert.That(DropletDropLook.Crown(delay).Alpha, Is.EqualTo(0f));
            Assert.That(DropletDropLook.Crown(delay + (DropletDropLook.CrownSeconds * 0.3f)).Alpha, Is.GreaterThan(0.8f));
            Assert.That(DropletDropLook.Burst(delay + (DropletDropLook.BurstSeconds * 0.2f)).Alpha, Is.GreaterThan(0.5f));
            Assert.That(DropletDropLook.Flash(delay + 0.02f), Is.GreaterThan(0.7f));
            Assert.That(DropletDropLook.Flash(delay + DropletDropLook.FlashSeconds), Is.EqualTo(0f));

            float left = 0f, right = 0f;
            for (int k = 0; k < DropletDropLook.SprayDrops; k++)
            {
                Assert.That(DropletDropLook.Spray(k, delay), Is.Null, "not before the water lands");
                (float x, float y, float size, float turn, float alpha) = DropletDropLook.Spray(k, delay + 0.12f)!.Value;
                Assert.That(y, Is.LessThan(-0.1f), "spray drop " + k + " thrown up out of the mouth");
                Assert.That(size > 0.1f && alpha == 1f, Is.True);
                Assert.That(System.Math.Abs(turn), Is.GreaterThan(90f), "its tip trailing as it rises");
                left = System.Math.Min(left, x);
                right = System.Math.Max(right, x);
                Assert.That(DropletDropLook.Spray(k, delay + DropletDropLook.SpraySeconds), Is.Null, "gone once fallen back");
            }

            Assert.That(left < -0.3f && right > 0.3f, Is.True, "a fan to both sides");
            for (int k = 0; k < DropletDropLook.CrownDrops; k++)
            {
                Assert.That(DropletDropLook.CrownDrop(k, delay), Is.Null);
                (float ex, float ey, float tall, float lean) = DropletDropLook.CrownDrop(k, delay + (DropletDropLook.CrownSeconds * 0.4f))!.Value;
                Assert.That((ex * ex) + (ey * ey), Is.GreaterThan(0.99f), "crown drop " + k + " standing on the mouth's ellipse");
                Assert.That(ey, Is.LessThan(0f), "on its back, behind the drop and clear of the front lip");
                Assert.That(tall, Is.GreaterThan(0.15f));
                Assert.That(lean * ex, Is.GreaterThanOrEqualTo(0f), "leaning out");
            }

            (float _, float my, float _, float ry) = DropletDropLook.Mouth(new Box(0f, 100f, 200f, 300f));
            Assert.That(my - ry, Is.GreaterThan(100f), "the opening inside the pot's top");
            Assert.That(DropletDropLook.Pop(0f), Is.EqualTo(0f), "the +N pops after the dive, out of the splash");
        }

        [Test]
        public void ThePoints_PopOverThePot_FlyIntoTheBar_AndCountUpThere()
        {
            Assert.That(DropletDropLook.Pop(-0.1f), Is.EqualTo(0f));
            Assert.That(DropletDropLook.Pop(DropletDropLook.PopSeconds * 0.5f), Is.GreaterThan(1f), "the +N pops past its size");
            Assert.That(DropletDropLook.Pop(DropletDropLook.PopSeconds), Is.EqualTo(0f), "then flies");
            float x0 = 500f, y0 = 1800f, x1 = 300f, y1 = 380f;
            Assert.That(DropletDropLook.Fly(x0, y0, x1, y1, DropletDropLook.PopSeconds - 0.01f), Is.Null, "not before the pop");
            (float sx, float sy, float ss) = DropletDropLook.Fly(x0, y0, x1, y1, DropletDropLook.PopSeconds + 1e-4f)!.Value;
            Assert.That((sx, sy, ss), Is.EqualTo((x0, y0, 1f)).Using<(float, float, float)>((a, b) => System.Math.Abs(a.Item1 - b.Item1) < 0.5f && System.Math.Abs(a.Item2 - b.Item2) < 0.5f && System.Math.Abs(a.Item3 - b.Item3) < 0.01f), "from over the pot");
            float lastY = sy;
            for (int i = 1; i < 20; i++)
            {
                (float x, float y, _) = DropletDropLook.Fly(x0, y0, x1, y1, DropletDropLook.PopSeconds + (DropletDropLook.FlySeconds * i / 20f))!.Value;
                Assert.That(y, Is.LessThanOrEqualTo(lastY + 0.01f), "always up toward the bar");
                lastY = y;
                Assert.That(x, Is.InRange(System.Math.Min(x0, x1) - 1f, System.Math.Max(x0, x1) + 1f));
            }

            (float ex, float ey, float es) = DropletDropLook.Fly(x0, y0, x1, y1, DropletDropLook.ArriveAfter - 1e-4f)!.Value;
            Assert.That(System.Math.Abs(ex - x1) < 1f && System.Math.Abs(ey - y1) < 1f && es < 0.75f, Is.True, "into the bar's fill end, a little smaller");
            Assert.That(DropletDropLook.Fly(x0, y0, x1, y1, DropletDropLook.ArriveAfter + 1e-3f), Is.Null);

            Assert.That(DropletDropLook.Counted(DropletDropLook.ArriveAfter - 0.01f), Is.EqualTo(0f), "counted only once it arrives");
            Assert.That(DropletDropLook.Counted(DropletDropLook.ArriveAfter + (DropletDropLook.CountSeconds / 2f)), Is.EqualTo(0.5f).Within(1e-3f), "counting up");
            Assert.That(DropletDropLook.Counted(DropletDropLook.ArriveAfter + DropletDropLook.CountSeconds), Is.EqualTo(1f));
            Assert.That(DropletDropLook.Splash(DropletDropLook.ArriveAfter + 0.1f).Alpha, Is.GreaterThan(0f), "a splash where it lands");
            Assert.That(DropletDropLook.CreditedAfter, Is.EqualTo(DropletDropLook.FallTotal + DropletDropLook.ArriveAfter + DropletDropLook.CountSeconds).Within(1e-4f));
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
                (OwnerPictures.DropletPassageMistFile, OwnerPictures.DropletPassageMistFile),
                (OwnerPictures.DropletPassage, OwnerPictures.DropletPassage + ".png"),
                (OwnerPictures.DropletPassageLeaf, OwnerPictures.DropletPassageLeaf + ".png"),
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
