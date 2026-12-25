using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Variants;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The round levels' walkers are the classic ones only (the owner, 2026-12-19: the Creatures and Heroes of Settings are gone):
    /// each style keeps its act's linger, and Head Bonk takes its cube in its hands and bonks it on its head. Presentation only.
    /// </summary>
    public class ClassicWalkerTests
    {
        // The styles that play with their cube in the air, over the other walkers: Head Bonk and the three of 2026-12-24 (Ninja, Paper Plane and the draft UFO).
        private static readonly ClearStyle[] Aloft = { ClearStyle.Bonk, ClearStyle.Ufo, ClearStyle.Ninja, ClearStyle.Plane };

        [TearDown]
        public void BackToTheDefault() => ClearStyles.Use(ClearStyles.Default);

        [Test]
        public void EveryStyle_KeepsTheGamesLinger_TheActsWithACubeInTheAirALongerOne()
        {
            foreach (ClearStyle style in Enum.GetValues(typeof(ClearStyle)).Cast<ClearStyle>())
            {
                ClearStyles.Use(style);
                Assert.That(ClearStyles.Linger, Is.EqualTo(ClearStyles.LingerFor(style)), style.ToString());
                Assert.That(ClearStyles.Linger, Aloft.Contains(style) ? Is.InRange(1f, 1.4f) : Is.EqualTo(ClearStyles.LiveLinger), style.ToString());
            }
        }

        [Test]
        public void Bonk_TakesTheCubeInItsHands_AndBonksItOnItsHead_OverTheOtherWalkers()
        {
            ClearStyles.Use(ClearStyle.Bonk);
            var points = new List<(float X, float Y)> { (0.5f, 6.5f), (1.5f, 6.5f), (2.5f, 6.5f), (3.5f, 6.5f) };
            ClearWalk walk = ClearWalk.Live(points, 0, RoundLook.WalkerVariant(Family.Sprig), 0f, 0.4f, 0.5f, 0.9f, null, 40f);
            bool lifted = false;
            for (float t = 0.4f; t < 1.5f; t += 0.05f)
            {
                var list = new FxList();
                ClearLook.Walker(list, ClearStyle.Bonk, walk, t);
                lifted |= list.Items.Any(i => i.Kind == FxKind.Tile && i.Lifted && i.Material == 0);
                Assert.That(list.Items.Any(i => i.Kind == FxKind.Character), Is.True, "the walker at " + t);
            }

            Assert.That(lifted, Is.True, "the cube held, tossed and bonked over the walkers");
        }

        [Test]
        public void UfoNinjaAndPlane_PlayWithTheirCubeOverTheOtherWalkers_AndLeaveNothingBehind()
        {
            var points = new List<(float X, float Y)> { (0.5f, 6.5f), (1.5f, 6.5f), (2.5f, 6.5f), (3.5f, 6.5f) };
            foreach (ClearStyle style in Aloft.Where(ClearLook.IsTrick))
            {
                ClearStyles.Use(style);
                ClearWalk walk = ClearWalk.Live(points, 0, RoundLook.WalkerVariant(Family.Sprig), 0f, 0.4f, 0.5f, 0.9f, null, 40f);
                bool lifted = false, walker = false;
                float home = 0.5f + ClearStyles.Linger;
                for (float t = 0f; t < home + 3f; t += 0.02f)
                {
                    var list = new FxList();
                    ClearLook.Walker(list, style, walk, t);
                    lifted |= list.Items.Any(i => i.Lifted);
                    walker |= t > 0.4f && t < home && list.Items.Any(i => i.Kind == FxKind.Character && i.Material == 0);
                    Assert.That(list.Items.All(i => !float.IsNaN(i.X) && !float.IsNaN(i.Y) && i.Alpha >= 0f && i.Alpha <= 1.0001f), Is.True, style + " at " + t);
                    Assert.That(list.Items.All(i => i.Slot == ClearLook.SlotOf(style)), Is.True, style + " at " + t);
                    if (t > ClearStyles.LiveHomeAt(0f, 0.4f, 0.5f, 0.9f) + 0.02f)
                    {
                        Assert.That(list.Items, Is.Empty, style + " at " + t + ": all gone once the walker is home");
                    }
                }

                Assert.That(lifted, Is.True, style + "'s act is over the walkers");
                Assert.That(walker, Is.True, style + "'s walker plays it");
            }
        }

        [Test]
        public void TheOtherStyles_PlayAtTheCube_WithoutAHeldCube()
        {
            var points = new List<(float X, float Y)> { (0.5f, 6.5f), (1.5f, 6.5f), (2.5f, 6.5f), (3.5f, 6.5f) };
            foreach (ClearStyle style in Enum.GetValues(typeof(ClearStyle)).Cast<ClearStyle>().Where(s => !Aloft.Contains(s)))
            {
                ClearStyles.Use(style);
                ClearWalk walk = ClearWalk.Live(points, 0, RoundLook.WalkerVariant(Family.Sprig), 0f, 0.4f, 0.5f, 0.9f, null, 40f);
                for (float t = 0.4f; t < 1.5f; t += 0.05f)
                {
                    var list = new FxList();
                    ClearLook.Walker(list, style, walk, t);
                    Assert.That(list.Items.Any(i => i.Lifted), Is.False, style + " at " + t);
                }
            }
        }
    }
}
