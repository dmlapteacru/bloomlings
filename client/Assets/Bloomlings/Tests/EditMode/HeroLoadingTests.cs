using System.Linq;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>The four loading screens (the owner's word of 2026-12-23, contracts/look.md §6.28).</summary>
    public class HeroLoadingTests
    {
        private static readonly (float W, float H, Insets Insets)[] Shapes =
        {
            (1080f, 1920f, new Insets(63f, 0f)),
            (1080f, 2340f, new Insets(110f, 63f)),
            (1080f, 2520f, new Insets(120f, 66f)),
            (1536f, 2048f, new Insets(0f, 0f)),
        };

        [Test]
        public void FourHeroes_EachInItsPose_TakeTheirTurns()
        {
            Assert.That(HeroLoading.Screens.Count, Is.EqualTo(4));
            Assert.That(HeroLoading.Screens.Select(s => s.Pose()!.Value.Look.Family).Distinct().Count(), Is.EqualTo(4), "four different heroes, each pose in its take");
            Assert.That(HeroLoading.Next(-1), Is.EqualTo(0), "the first launch starts with the first");
            int at = 0;
            for (int i = 0; i < 4; i++)
            {
                int next = HeroLoading.Next(at);
                Assert.That(next, Is.Not.EqualTo(at), "never one twice running");
                at = next;
            }

            Assert.That(at, Is.EqualTo(0), "all four before the first again");
        }

        [Test]
        public void TheCover_FadesInHoldsAndFadesOut_AndTheNextScreenComesUpUnderIt()
        {
            Assert.That(HeroLoading.Cover(0f), Is.EqualTo(0f));
            Assert.That(HeroLoading.Cover(HeroLoading.SwitchAt), Is.EqualTo(1f));
            Assert.That(HeroLoading.Cover(HeroLoading.OpenAt), Is.EqualTo(1f));
            Assert.That(HeroLoading.Cover(HeroLoading.TransitionSeconds), Is.EqualTo(0f).Within(1e-4f));
            Assert.That(HeroLoading.TransitionSeconds, Is.LessThan(2f), "no longer than the lotus was");
        }

        [Test]
        public void TheLaunch_WaitsForThePictures_AndForItsBar()
        {
            Assert.That(HeroLoading.SplashFull(60f, 0.9f), Is.False, "never before the pictures are made");
            Assert.That(HeroLoading.SplashFull(0.5f, 1f), Is.False);
            Assert.That(HeroLoading.SplashFull(HeroLoading.SplashSeconds, 1f), Is.True);
            Assert.That(HeroLoading.SplashProgress(60f, 0.4f), Is.EqualTo(0.4f));
        }

        [Test]
        public void TheDots_HopOneAfterAnother()
        {
            for (int i = 0; i < HeroLoading.Dots; i++)
            {
                float top = (i * HeroLoading.DotLag) + (HeroLoading.DotHop / 2f);
                Assert.That(HeroLoading.DotUp(i, top), Is.EqualTo(1f).Within(1e-3f));
                Assert.That(HeroLoading.DotUp(i, top + HeroLoading.DotRound), Is.EqualTo(1f).Within(1e-3f), "again every round");
                Assert.That(HeroLoading.DotUp(i, i * HeroLoading.DotLag), Is.EqualTo(0f).Within(1e-3f));
            }
        }

        [Test]
        public void EverythingFits_OnEveryShape()
        {
            foreach ((float w, float h, Insets insets) in Shapes)
            {
                Box safe = ScreenLayout.SafeArea(w, h, insets);
                foreach (HeroLoadingScreen screen in HeroLoading.Screens)
                {
                    foreach (bool launch in new[] { false, true })
                    {
                        HeroLoadingLayout l = HeroLoading.Layout(w, h, insets, screen, launch);
                        string at = screen.Frame + " on " + w + "x" + h + (launch ? " at the launch" : string.Empty);
                        Assert.That(l.Hero.Left >= 0f && l.Hero.Right <= w && l.Hero.Top >= safe.Top, at);
                        Assert.That(l.TextY, Is.GreaterThan(l.Feet), at);
                        Assert.That(l.Bar.Bottom, Is.LessThan(safe.Bottom), at);
                    }
                }
            }
        }
    }
}
