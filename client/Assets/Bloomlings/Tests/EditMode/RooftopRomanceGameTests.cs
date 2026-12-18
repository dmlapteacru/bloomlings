using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>Rooftop Romance's rules (the owner's terrace of 2026-12-18; the plan's Bloom Makeover): hearts buy the steps in order, chapters close with chests, the progress is kept.</summary>
    public class RooftopRomanceGameTests
    {
        [Test]
        public void ThePlan_PricesEveryStep_AndClosesFourChapters_TheLastWithTheGrandChest()
        {
            Assert.That(RooftopPlan.LastStep, Is.EqualTo(19), "the owner's steps 0–19");
            int[] prices = Enumerable.Range(1, RooftopPlan.LastStep).Select(RooftopPlan.Price).ToArray();
            Assert.That(prices.All(c => c >= 1 && c <= 5), Is.True, "the prototype's 1 to 5 hearts");
            Assert.That(prices.Zip(prices.Skip(1), (a, b) => b >= a).All(x => x), Is.True, "never cheaper further on");
            Assert.That(RooftopPlan.Price(0) == 0 && RooftopPlan.Price(20) == 0, Is.True, "the empty terrace is free, nothing past the surprise");
            Assert.That(RooftopPlan.Total, Is.EqualTo(prices.Sum()));
            Assert.That(RooftopPlan.Chapters.Select(c => c.Last), Is.EqualTo(new[] { 5, 10, 15, 19 }));
            Assert.That(RooftopPlan.Left(0, 3) == 2 && RooftopPlan.Left(0, 7) == 0 && RooftopPlan.Left(3, 12) == 7, Is.True, "the pieces left to a chest");
            Assert.That(RooftopPlan.ChapterOf(1) == 0 && RooftopPlan.ChapterOf(5) == 0 && RooftopPlan.ChapterOf(6) == 1 && RooftopPlan.ChapterOf(19) == 3, Is.True);
            Assert.That(RooftopPlan.Closes(5) && RooftopPlan.Closes(19) && !RooftopPlan.Closes(6), Is.True);
        }

        [Test]
        public void TheBar_RunsAlongEachChaptersSteps_ToTheGrandChest()
        {
            Assert.That(RooftopPlan.Along(0), Is.EqualTo(0f));
            Assert.That(RooftopPlan.Along(3), Is.EqualTo(0.6f).Within(1e-5f), "three of the first chapter's five");
            Assert.That(RooftopPlan.Along(5), Is.EqualTo(1f), "the first chest reached");
            Assert.That(RooftopPlan.Along(12), Is.EqualTo(2.4f).Within(1e-5f));
            Assert.That(RooftopPlan.Along(17), Is.EqualTo(3.5f).Within(1e-5f), "two of the last chapter's four");
            Assert.That(RooftopPlan.Along(19), Is.EqualTo(4f));
            float last = -1f;
            for (int i = 0; i <= RooftopPlan.LastStep; i++)
            {
                Assert.That(RooftopPlan.Along(i), Is.GreaterThan(last), "always on");
                last = RooftopPlan.Along(i);
                Assert.That(RooftopPlan.ChaptersDone(i), Is.EqualTo((int)System.Math.Floor(RooftopPlan.Along(i) + 1e-4f)));
            }
        }

        [Test]
        public void HeartsBuyTheNextStep_InOrder_ToTheSurprise()
        {
            var game = new RooftopRomanceGame();
            Assert.That(game.Progress == 0 && game.Hearts == RooftopRomanceGame.StartHearts && game.Next == 1, Is.True, "the empty terrace");
            Assert.That(game.Buy(), Is.EqualTo(RooftopBuy.Bought));
            Assert.That(game.Progress == 1 && game.Hearts == RooftopRomanceGame.StartHearts - RooftopPlan.Price(1), Is.True, "the lanterns for their price");
            game = new RooftopRomanceGame(6, 2);
            Assert.That(game.CanBuy, Is.False);
            Assert.That(game.Buy(), Is.EqualTo(RooftopBuy.Short));
            Assert.That(game.Progress == 6 && game.Hearts == 2, Is.True, "nothing changes when short");
            game.AddHearts(10);
            game.AddHearts(-3);
            Assert.That(game.Hearts, Is.EqualTo(12), "only hearts given count");
            game = new RooftopRomanceGame(0, RooftopPlan.Total);
            for (int i = 1; i <= RooftopPlan.LastStep; i++)
            {
                Assert.That(game.Buy(), Is.EqualTo(RooftopBuy.Bought), "step " + i);
            }

            Assert.That(game.Finished && game.Hearts == 0 && game.Cost == 0, Is.True, "every step bought with the plan's hearts");
            Assert.That(game.Buy(), Is.EqualTo(RooftopBuy.Done));
            game.Restart();
            Assert.That(game.Progress == 0 && game.Hearts == RooftopRomanceGame.StartHearts, Is.True, "the prototype's start over");
        }

        [Test]
        public void TheProgress_IsKeptAsWholeNumbers_AndReadBack()
        {
            var game = new RooftopRomanceGame(7, 3);
            RooftopRomanceGame back = RooftopRomanceGame.Parse(game.Format());
            Assert.That(back.Progress == 7 && back.Hearts == 3, Is.True);
            Assert.That(RooftopRomanceGame.Parse(null).Progress, Is.EqualTo(0));
            RooftopRomanceGame broken = RooftopRomanceGame.Parse(new[] { "progress=x", "hearts", "junk=4", "progress=44" });
            Assert.That(broken.Progress == RooftopPlan.LastStep && broken.Hearts == RooftopRomanceGame.StartHearts, Is.True, "clamped to the surprise, bad lines skipped");
        }

        [Test]
        public void TheGrandChest_OffersTwoAvatars_PickedOnceTheTerraceIsDone()
        {
            Assert.That(RooftopPlan.Avatars.Count, Is.EqualTo(2), "one or the other (the owner's)");
            Assert.That(RooftopPlan.Avatars.All(id => Bloomlings.Client.Meta.Profile.AvatarCatalog.Get(id) != null), Is.True, "the profile's avatars");
            var game = new RooftopRomanceGame(18, 10);
            Assert.That(game.ChoosesAvatar, Is.False, "not before the terrace is done");
            Assert.That(game.ChooseAvatar(RooftopPlan.Avatars[0]), Is.False);
            game.Buy();
            Assert.That(game.Finished && game.ChoosesAvatar, Is.True, "the surprise bought: pick one");
            Assert.That(game.ChooseAvatar("avatar.bloom_default"), Is.False, "only one of the two");
            Assert.That(game.ChooseAvatar(RooftopPlan.Avatars[1]), Is.True);
            Assert.That(game.Avatar == RooftopPlan.Avatars[1] && !game.ChoosesAvatar, Is.True);
            Assert.That(game.ChooseAvatar(RooftopPlan.Avatars[0]), Is.False, "only once");
            RooftopRomanceGame back = RooftopRomanceGame.Parse(game.Format());
            Assert.That(back.Avatar, Is.EqualTo(RooftopPlan.Avatars[1]), "kept with the progress");
            Assert.That(RooftopRomanceGame.Parse(new[] { "progress=7", "avatar=" + RooftopPlan.Avatars[0] }).Avatar, Is.Null, "no avatar before the end");
            game.Restart();
            Assert.That(game.Avatar == null && game.Progress == 0, Is.True, "the prototype's start over clears it");
        }

        [Test]
        public void AWin_GivesHearts_TheSeventhToken()
        {
            Assert.That(MiniGameTokens.Prototype.Last(), Is.EqualTo(MiniGameToken.Heart));
            Assert.That(MiniGameTokens.Prototype.Count, Is.EqualTo(7));
        }
    }
}
