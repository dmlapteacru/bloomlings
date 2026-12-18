using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>Lucky Mushrooms' rules (the plan's addendum 02 §3, game 09): a basket opens a glade, the mushrooms are free, a snail loses the basket, Take saves it.</summary>
    public class LuckyMushroomsGameTests
    {
        private static int First(LuckyMushroomsGame game, LuckyFindKind kind) =>
            Enumerable.Range(0, game.Finds.Count).First(i => !game.Opened[i] && game.Finds[i].Kind == kind);

        [Test]
        public void TheGlades_GoRoundTheHtmlsSizes_WithTheirSnails()
        {
            Assert.That(LuckyGlades.All.Select(g => g.Mushrooms), Is.EqualTo(new[] { 6, 9, 12, 16 }));
            Assert.That(LuckyGlades.All.Select(g => g.Snails), Is.EqualTo(new[] { 1, 1, 2, 3 }));
            Assert.That(LuckyGlades.All.SelectMany(g => g.Multipliers).Distinct().OrderBy(m => m), Is.EqualTo(new[] { 2, 3, 5 }));
            Assert.That(LuckyGlades.Of(4), Is.SameAs(LuckyGlades.All[0]), "round and round");
            for (int n = 0; n < 8; n++)
            {
                LuckyGlade glade = LuckyGlades.Of(n);
                LuckyFind[] finds = LuckyMushroomsGame.Layout(n);
                Assert.That(finds.Length, Is.EqualTo(glade.Mushrooms));
                Assert.That(finds.Count(f => f.Kind == LuckyFindKind.Snail), Is.EqualTo(glade.Snails));
                Assert.That(finds.Count(f => f.Kind == LuckyFindKind.Booster), Is.EqualTo(glade.Boosters.Count));
                Assert.That(finds.Where(f => f.Kind == LuckyFindKind.Multiplier).Select(f => f.Amount).OrderBy(m => m), Is.EqualTo(glade.Multipliers.OrderBy(m => m)));
                Assert.That(finds.Where(f => f.Kind == LuckyFindKind.Coins).All(f => f.Amount >= 5 && f.Amount <= 25 && f.Amount % 5 == 0), Is.True);
                Assert.That(LuckyMushroomsGame.Layout(n).Select(f => (f.Kind, f.Amount)), Is.EqualTo(finds.Select(f => (f.Kind, f.Amount))), "the same layout every time");
            }
        }

        [Test]
        public void TheLootAhead_IsTheCoinsTotal_EachBoosterKind_ThenTheCrystals()
        {
            for (int n = 0; n < 8; n++)
            {
                LuckyGlade glade = LuckyGlades.Of(n);
                LuckyFind[] finds = LuckyMushroomsGame.Layout(n);
                var loot = LuckyMushroomsGame.Loot(n);
                Assert.That(loot[0].Kind, Is.EqualTo(LuckyFindKind.Coins));
                Assert.That(loot[0].Amount, Is.EqualTo(finds.Where(f => f.Kind == LuckyFindKind.Coins).Sum(f => f.Amount)), "the coins' total");
                Assert.That(loot.Where(f => f.Kind == LuckyFindKind.Booster).Sum(f => f.Amount), Is.EqualTo(glade.Boosters.Count));
                Assert.That(loot.Where(f => f.Kind == LuckyFindKind.Booster).Select(f => f.Booster).Distinct().Count(), Is.EqualTo(loot.Count(f => f.Kind == LuckyFindKind.Booster)), "one a kind");
                Assert.That(loot.Where(f => f.Kind == LuckyFindKind.Multiplier).Select(f => f.Amount), Is.EqualTo(glade.Multipliers.OrderBy(m => m)), "the crystals, smallest first");
                Assert.That(loot.Any(f => f.Kind == LuckyFindKind.Snail), Is.False, "the snails apart");
            }
        }

        [Test]
        public void ABasket_OpensTheGlade_AndTheMushroomsAreFree()
        {
            var game = new LuckyMushroomsGame();
            Assert.That(game.State, Is.EqualTo(LuckyState.Ready));
            Assert.That(game.Pick(0), Is.EqualTo(LuckyPick.Refused), "not before its basket");
            Assert.That(game.Open(), Is.True);
            Assert.That(game.Baskets, Is.EqualTo(LuckyMushroomsGame.StartBaskets - 1));
            Assert.That(game.Open(), Is.False, "once");
            int coin = First(game, LuckyFindKind.Coins);
            Assert.That(game.Pick(coin), Is.EqualTo(LuckyPick.Found));
            Assert.That(game.Baskets, Is.EqualTo(LuckyMushroomsGame.StartBaskets - 1), "a mushroom costs nothing");
            Assert.That(game.BasketCoins, Is.EqualTo(game.Finds[coin].Amount));
            Assert.That(game.Pick(coin), Is.EqualTo(LuckyPick.Refused), "a mushroom opens once");
            Assert.That(game.Closed, Is.EqualTo(game.Glade.Mushrooms - 1));
            Assert.That(game.SnailsLeft, Is.EqualTo(game.Glade.Snails));
        }

        [Test]
        public void Take_SavesTheBasket_AndEndsTheGlade_ThenNextWaitsForABasket()
        {
            var game = new LuckyMushroomsGame();
            game.Open();
            Assert.That(game.Take(), Is.False, "nothing to take yet");
            int coin = First(game, LuckyFindKind.Coins);
            game.Pick(coin);
            int loot = game.BasketCoins;
            Assert.That(game.Take(), Is.True);
            Assert.That(game.State, Is.EqualTo(LuckyState.Saved));
            Assert.That(game.SavedCoins, Is.EqualTo(loot));
            Assert.That(game.Outcome, Is.EqualTo(loot));
            Assert.That(game.BasketCoins, Is.EqualTo(0));
            Assert.That(game.Pick(First(game, LuckyFindKind.Coins)), Is.EqualTo(LuckyPick.Refused), "the glade is over");
            Assert.That(game.Next(), Is.True);
            Assert.That(game.Number, Is.EqualTo(1));
            Assert.That(game.State, Is.EqualTo(LuckyState.Ready));
            Assert.That(game.Opened.Any(o => o), Is.False);
            Assert.That(game.SavedCoins, Is.EqualTo(loot), "the saved coins stay");
        }

        [Test]
        public void ASnail_LosesOnlyTheBasket_AndClosesTheGlade()
        {
            var game = new LuckyMushroomsGame();
            game.Open();
            game.Pick(First(game, LuckyFindKind.Coins));
            game.Take();
            int saved = game.SavedCoins;
            game.Next();
            game.Open();
            game.Pick(First(game, LuckyFindKind.Coins));
            game.Pick(First(game, LuckyFindKind.Booster));
            int basket = game.BasketCoins;
            int snail = First(game, LuckyFindKind.Snail);
            Assert.That(game.Pick(snail), Is.EqualTo(LuckyPick.Snail));
            Assert.That(game.State, Is.EqualTo(LuckyState.Lost));
            Assert.That(game.Outcome, Is.EqualTo(basket));
            Assert.That(game.OutcomeBoosters, Is.EqualTo(1));
            Assert.That(game.SavedCoins, Is.EqualTo(saved), "the saved coins never move");
            Assert.That(game.SavedBoosters, Is.EqualTo(0));
            Assert.That(game.BasketCoins == 0 && game.BasketBoosters.Count == 0, Is.True);
            Assert.That(game.SnailAt, Is.EqualTo(snail));
            Assert.That(game.Take(), Is.False);
            Assert.That(game.Pick(First(game, LuckyFindKind.Coins)), Is.EqualTo(LuckyPick.Refused), "nothing opens after the snail");
        }

        [Test]
        public void ACrystal_MultipliesTheBasketsCoins_FromABaseOfFiveWhenEmpty_NeverTheBoosters()
        {
            var game = new LuckyMushroomsGame();
            game.Open();
            int crystal = First(game, LuckyFindKind.Multiplier);
            int factor = game.Finds[crystal].Amount;
            game.Pick(crystal);
            Assert.That(game.BasketCoins, Is.EqualTo(LuckyMushroomsGame.MultiplierBase * factor), "the prototype's base");

            game = new LuckyMushroomsGame();
            game.Open();
            int coin = First(game, LuckyFindKind.Coins);
            game.Pick(coin);
            int coins = game.BasketCoins;
            game.Pick(First(game, LuckyFindKind.Multiplier));
            Assert.That(game.BasketCoins, Is.EqualTo(coins * factor));
        }

        [Test]
        public void TheLastSafeMushroom_SavesTheBasketByItself()
        {
            var game = new LuckyMushroomsGame();
            game.Open();
            LuckyPick last = LuckyPick.Refused;
            while (game.State == LuckyState.Open)
            {
                int i = Enumerable.Range(0, game.Finds.Count).First(k => !game.Opened[k] && game.Finds[k].Kind != LuckyFindKind.Snail);
                last = game.Pick(i);
            }

            Assert.That(last, Is.EqualTo(LuckyPick.Cleared));
            Assert.That(game.State, Is.EqualTo(LuckyState.Saved));
            Assert.That(game.SavedCoins, Is.GreaterThan(0));
            Assert.That(game.Closed, Is.EqualTo(game.Glade.Snails), "only the snails stay closed");
        }

        [Test]
        public void NoBasket_NoGlade_UntilMoreCome()
        {
            var game = new LuckyMushroomsGame();
            for (int i = 0; i < LuckyMushroomsGame.StartBaskets; i++)
            {
                Assert.That(game.Open(), Is.True);
                game.Pick(First(game, LuckyFindKind.Snail));
                game.Next();
            }

            Assert.That(game.Baskets, Is.EqualTo(0));
            Assert.That(game.Open(), Is.False);
            game.AddBaskets(LuckyMushroomsGame.TestBaskets);
            Assert.That(game.Open(), Is.True);
            game.AddBaskets(-100);
            Assert.That(game.Baskets, Is.EqualTo(0));
        }
    }
}
