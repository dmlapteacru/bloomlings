using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Definitions;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>A win's rewards handed out on Home (the owner's word and video of 2026-12-18).</summary>
    public class HomeRewardFlightTests
    {
        [Test]
        public void AWin_GivesEachMiniGame_OneTwoOrThreeTokens_ByItsClass()
        {
            Assert.That(MiniGameTokens.ForWin(DifficultyClass.Normal), Is.EqualTo(1));
            Assert.That(MiniGameTokens.ForWin(DifficultyClass.Hard), Is.EqualTo(2));
            Assert.That(MiniGameTokens.ForWin(DifficultyClass.SuperHard), Is.EqualTo(3));
            Assert.That(MiniGameTokens.Prototype, Is.EqualTo(new[] { MiniGameToken.Acorn, MiniGameToken.Shovel, MiniGameToken.Nectar, MiniGameToken.Drop, MiniGameToken.Leaf, MiniGameToken.Basket, MiniGameToken.Heart, MiniGameToken.Net, MiniGameToken.Can, MiniGameToken.Die, MiniGameToken.PassHeart, MiniGameToken.Snail, MiniGameToken.EarthShovel, MiniGameToken.Balloon }), "the prototype has all ten open, the pass, the race, Earth Day and Balloon Battle");
            for (int n = 1; n <= 9; n++)
            {
                float outer = HomeRewardFlight.FanSpread(n) * (n - 1) / 2f;
                Assert.That(outer + 0.075f, Is.LessThan(0.5f), n + " tokens: the outer ones stay on the page");
            }

            Assert.That(HomeRewardFlight.FanSpread(4), Is.EqualTo(0.15f), "the old spread while they fit");
        }

        [Test]
        public void ManyTokens_StandInRowsOfSeven_ApartAndOnThePage()
        {
            (float X, float Y) from = (500f, 1800f);
            const float unit = 1000f, token = 0.13f * unit;
            for (int i = 0; i < 4; i++)
            {
                Assert.That(HomeRewardFlight.FanPlace(i, 4, from, unit), Is.EqualTo(HomeRewardFlight.FanSpot(i, 4, from, unit * HomeRewardFlight.FanSpread(4))), "one row while they fit");
            }

            for (int n = HomeRewardFlight.FanRow + 1; n <= MiniGameTokens.Prototype.Count + 3; n++)
            {
                var spots = Enumerable.Range(0, n).Select(i => HomeRewardFlight.FanPlace(i, n, from, unit)).ToList();
                for (int i = 0; i < n; i++)
                {
                    Assert.That(System.Math.Abs(spots[i].X - from.X) + (token / 2f), Is.LessThan(unit / 2f), n + " tokens: on the page");
                    Assert.That(spots[i].Y, Is.LessThan(from.Y), "over Play");
                    for (int j = i + 1; j < n; j++)
                    {
                        float dx = System.Math.Abs(spots[i].X - spots[j].X), dy = System.Math.Abs(spots[i].Y - spots[j].Y);
                        Assert.That(dx >= 0.1f * unit || dy >= 0.18f * unit, Is.True, n + " tokens: " + i + " and " + j + " apart with their labels");
                    }
                }
            }
        }

        [Test]
        public void TheLevel_TurnsWithABurst_ThenTheBar_ThenTheTokens_LandOneAfterAnother()
        {
            Assert.That(HomeRewardFlight.NewLevel(HomeRewardFlight.LevelBurstAt - 0.01f), Is.False);
            Assert.That(HomeRewardFlight.NewLevel(HomeRewardFlight.LevelBurstAt), Is.True);
            Assert.That(HomeRewardFlight.LevelPop(HomeRewardFlight.LevelBurstAt + (HomeRewardFlight.LevelPopSeconds / 2f)), Is.GreaterThan(1.1f), "Play swells");
            Assert.That(HomeRewardFlight.LevelPop(HomeRewardFlight.LevelBurstAt + HomeRewardFlight.LevelPopSeconds), Is.EqualTo(1f), "and settles");
            Assert.That(HomeRewardFlight.BarLandAt, Is.LessThan(HomeRewardFlight.LandAt(0, 4)), "the bar's token lands before the mini-games'");
            for (int i = 1; i < 4; i++)
            {
                Assert.That(HomeRewardFlight.PopAt(i), Is.GreaterThan(HomeRewardFlight.PopAt(i - 1)), "they pop out one after another");
                Assert.That(HomeRewardFlight.LandAt(i, 4), Is.GreaterThan(HomeRewardFlight.LandAt(i - 1, 4)), "and land one after another");
            }

            Assert.That(HomeRewardFlight.FlyAt(0, 4), Is.GreaterThan(HomeRewardFlight.PopAt(3)), "all of them hover before the first flies");
            Assert.That(HomeRewardFlight.Duration(4), Is.EqualTo(HomeRewardFlight.LandAt(3, 4) + HomeRewardFlight.PillIn + HomeRewardFlight.PillHold + HomeRewardFlight.PillOut).Within(1e-5f));
            Assert.That(HomeRewardFlight.Duration(4), Is.LessThan(6f), "about the video's length");
        }

        [Test]
        public void AToken_PopsOutAtPlay_HoversWithItsLabel_ThenFliesIntoItsBubble()
        {
            (float X, float Y) from = (500f, 1800f), to = (120f, 500f);
            (float X, float Y) hover = HomeRewardFlight.FanSpot(0, 4, from, 150f);
            Assert.That(HomeRewardFlight.Token(0, 4, HomeRewardFlight.PopAt(0) - 0.01f, from, hover, to), Is.Null, "not before it pops out");
            FlightPose start = HomeRewardFlight.Token(0, 4, HomeRewardFlight.PopAt(0), from, hover, to)!.Value;
            Assert.That(start.X, Is.EqualTo(from.X).Within(0.01f));
            Assert.That(start.Scale, Is.EqualTo(0f).Within(0.01f), "it grows out of Play");
            FlightPose hovering = HomeRewardFlight.Token(0, 4, HomeRewardFlight.FlyAt(0, 4) - 0.01f, from, hover, to)!.Value;
            Assert.That(hovering.X, Is.EqualTo(hover.X).Within(1f));
            Assert.That(hovering.Y, Is.EqualTo(hover.Y).Within(6f));
            Assert.That(hovering.LabelAlpha, Is.EqualTo(1f), "its +k shows while it hovers");
            float mid = HomeRewardFlight.FlyAt(0, 4) + (HomeRewardFlight.FlightSeconds / 2f);
            FlightPose flying = HomeRewardFlight.Token(0, 4, mid, from, hover, to)!.Value;
            Assert.That(flying.Y, Is.LessThan(System.Math.Min(hover.Y, to.Y) + ((System.Math.Max(hover.Y, to.Y) - System.Math.Min(hover.Y, to.Y)) / 2f)), "it arcs above the straight line");
            Assert.That(flying.LabelAlpha, Is.EqualTo(0f), "its label left behind");
            FlightPose last = HomeRewardFlight.Token(0, 4, HomeRewardFlight.LandAt(0, 4) - 0.001f, from, hover, to)!.Value;
            Assert.That(last.X, Is.EqualTo(to.X).Within(2f));
            Assert.That(last.Y, Is.EqualTo(to.Y).Within(2f));
            Assert.That(last.Scale, Is.EqualTo(0.55f).Within(0.01f), "smaller as it lands");
            Assert.That(HomeRewardFlight.Token(0, 4, HomeRewardFlight.LandAt(0, 4), from, hover, to), Is.Null, "gone once landed");
        }

        [Test]
        public void TheFan_IsSymmetric_ItsMiddleHigher()
        {
            (float X, float Y) from = (500f, 1800f);
            var spots = Enumerable.Range(0, 4).Select(i => HomeRewardFlight.FanSpot(i, 4, from, 100f)).ToList();
            Assert.That(spots[0].X + spots[3].X, Is.EqualTo(2f * from.X).Within(0.01f));
            Assert.That(spots[1].Y, Is.LessThan(spots[0].Y), "the middle ones higher");
            Assert.That(spots.All(s => s.Y < from.Y), "all over Play");
        }

        [Test]
        public void ALandedBubble_Pops_ItsPillShowsThenFades_AndABurstEnds()
        {
            Assert.That(HomeRewardFlight.BubblePop(-0.01f), Is.EqualTo(1f));
            Assert.That(HomeRewardFlight.BubblePop(HomeRewardFlight.BubblePopSeconds / 2f), Is.GreaterThan(1.1f));
            Assert.That(HomeRewardFlight.BubblePop(HomeRewardFlight.BubblePopSeconds), Is.EqualTo(1f));
            Assert.That(HomeRewardFlight.PillAlpha(-0.01f), Is.EqualTo(0f));
            Assert.That(HomeRewardFlight.PillAlpha(HomeRewardFlight.PillIn + 0.5f), Is.EqualTo(1f));
            Assert.That(HomeRewardFlight.PillAlpha(HomeRewardFlight.PillIn + HomeRewardFlight.PillHold + (HomeRewardFlight.PillOut / 2f)), Is.EqualTo(0.5f).Within(0.01f));
            Assert.That(HomeRewardFlight.PillAlpha(HomeRewardFlight.PillIn + HomeRewardFlight.PillHold + HomeRewardFlight.PillOut), Is.EqualTo(0f));
            Assert.That(HomeRewardFlight.Burst(0.2f, 10).Count(), Is.EqualTo(10));
            Assert.That(HomeRewardFlight.Burst(HomeRewardFlight.BurstSeconds, 10), Is.Empty);
            Assert.That(HomeRewardFlight.Burst(0.6f, 10).All(s => s.Dx * s.Dx + s.Dy * s.Dy <= 1.0001f), "inside the burst's radius");
        }
    }
}
