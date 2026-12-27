using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Summer Bingo's rules (<see cref="BingoGame"/>, <see cref="BingoPlan"/>): 64 pictures on four cards, played in any order; a row, a column and a card won once
    /// all their pictures are, the grand prize once every card is; its file read back as it was.
    /// </summary>
    public class BingoGameTests
    {
        private static readonly BingoPlan Plan = BingoPlans.SummerFest;

        private static readonly string Me = new string('a', 32);

        private static BingoGame Won(params int[] cells)
        {
            var game = new BingoGame(Plan, Me);
            foreach (int cell in cells)
            {
                Assert.That(game.Win(cell), Is.True);
            }

            return game;
        }

        [Test]
        public void ThePlan_HasFourCardsOfSixteen_EachPictureOnce_AndAPrizeForEveryLineAndCard()
        {
            Assert.That((Plan.Cards, Plan.Total, Plan.Prizes.Count), Is.EqualTo((4, 64, 36)));
            Assert.That(Enumerable.Range(0, 64).Select(Plan.Picture).Distinct().Count(), Is.EqualTo(64));
            Assert.That(Enumerable.Range(0, 64).All(i => Plan.CellOf(Plan.Picture(i)) == i), Is.True);
            Assert.That(Plan.CellOf("P0001"), Is.EqualTo(-1));
            Assert.That(Plan.Prizes.All(c => c.Avatars.Count == 0 && c.Coins + Charges(c) > 0), Is.True, "no empty line");
            for (int card = 0; card < Plan.Cards; card++)
            {
                MakeoverChest full = Plan.Prizes[BingoPlan.PrizeOf(card, BingoPlan.Lines)];
                Assert.That((full.Coins, Charges(full)), Is.EqualTo((250, 1)));
            }

            Assert.That(Plan.Prizes.Sum(c => c.Coins) + Plan.Grand.Coins, Is.EqualTo(2200));
            Assert.That(Plan.Prizes.Sum(Charges) + Charges(Plan.Grand), Is.EqualTo(24));
            int[] kinds = { Plan.Prizes.Sum(c => c.Boosters.Return), Plan.Prizes.Sum(c => c.Boosters.Shuffle), Plan.Prizes.Sum(c => c.Boosters.ExtraSlot), Plan.Prizes.Sum(c => c.Boosters.BloomBurst) };
            Assert.That(kinds, Is.All.EqualTo(4), "each booster as often as the others");
            Assert.That(Enumerable.Range(0, 36).Select(Plan.RewardId).Append(Plan.GrandReward).Distinct().Count(), Is.EqualTo(37));
            Assert.That((Plan.RewardId(1), Plan.RewardId(6), Plan.RewardId(17)), Is.EqualTo(("event.summer_fest_2027.card1.row2", "event.summer_fest_2027.card1.column3", "event.summer_fest_2027.card2.full")));
        }

        private static int Charges(MakeoverChest c) => c.Boosters.Return + c.Boosters.Shuffle + c.Boosters.ExtraSlot + c.Boosters.BloomBurst;

        [Test]
        public void ARowAndAColumn_AreWonWithTheirLastPicture_InAnyOrder()
        {
            BingoGame game = Won(5, 7, 4);
            Assert.That((game.LineCount(0, 1), game.Reached(1)), Is.EqualTo((3, false)));
            Assert.That(game.Win(6), Is.True);
            Assert.That(game.Win(6), Is.False, "once");
            Assert.That(game.Reached(1), Is.True, "the second row");
            Assert.That(Enumerable.Range(0, 36).Count(k => game.Reached(k)), Is.EqualTo(1));

            // The third column's others, the last closing the fourth row with it.
            foreach (int cell in new[] { 2, 10, 12, 13, 15 })
            {
                game.Win(cell);
            }

            Assert.That((game.Reached(3), game.Reached(6)), Is.EqualTo((false, false)));
            game.Win(14);
            Assert.That((game.Reached(3), game.Reached(6), game.Reached(8)), Is.EqualTo((true, true, false)), "the fourth row and the third column at once");
            Assert.That(game.Win(-1) || game.Win(64), Is.False);
        }

        [Test]
        public void AWinWaitsToBeShown_AndTheLinesAsShownFollow()
        {
            BingoGame game = Won(0, 1, 2);
            game.MarkSeen();
            game.Win(3);
            Assert.That((game.Unseen, game.FirstUnseen, game.Reached(0), game.Reached(0, shown: true), game.Count(0), game.Count(0, shown: true)), Is.EqualTo((true, 3, true, false, 4, 3)));
            game.MarkSeen();
            Assert.That((game.Unseen, game.Reached(0, shown: true)), Is.EqualTo((false, true)));
        }

        [Test]
        public void EveryCardFull_GivesTheRightToTheGrandPrize_AndNotBefore()
        {
            BingoGame game = Won(Enumerable.Range(0, 63).ToArray());
            Assert.That((game.Done, game.Grand.State, game.Reached(BingoPlan.PrizeOf(2, 8)), game.Reached(BingoPlan.PrizeOf(3, 8))), Is.EqualTo((false, MakeoverFinale.None, true, false)));
            Assert.That(game.Open(), Is.False);
            game.Win(63);
            Assert.That((game.Done, game.Grand.State, game.Grand.Waiting), Is.EqualTo((true, MakeoverFinale.Closed, true)));
            Assert.That(game.Grand.Chest, Is.EqualTo(Plan.Grand));
            Assert.That(game.Restart(), Is.False, "its right would be lost");
            Assert.That(game.Open(), Is.True);
            Assert.That(game.Unseen, Is.False);
            Assert.That(game.Grand.CanCollect, Is.False, "an avatar first");
            Assert.That(game.Grand.Choose("avatar.sprig_default"), Is.False, "not one of its");
            Assert.That(game.Grand.Choose(BingoPlans.SummerAvatars[1]), Is.True);
            Assert.That((game.Grand.Picked, game.Grand.CanCollect), Is.EqualTo((1, true)));
            Assert.That(game.Grand.Complete(), Is.True);
            Assert.That(game.Restart(), Is.True);
            Assert.That((game.Run, game.Wins, game.Grand.State, game.Grand.Chest), Is.EqualTo((2, 0, MakeoverFinale.None, (MakeoverChest?)null)));
        }

        [Test]
        public void ADraw_LightsOnlyPicturesLeft_NeverTwiceRunning_AndFallsOnEachAsOften()
        {
            var random = new Random(5);
            BingoGame game = Won(0, 2, 4, 5, 7, 10, 12, 13, 14, 20);
            int[] left = Enumerable.Range(0, 16).Where(i => !game.Won(i)).ToArray();
            var falls = new Dictionary<int, int>();
            int last = -1;
            for (int n = 0; n < 7000; n++)
            {
                IReadOnlyList<int> lit = game.Draw(0, 10, random.Next, last);
                Assert.That(lit.Count, Is.EqualTo(10));
                Assert.That(lit.All(left.Contains), Is.True, "only pictures left on the card");
                Assert.That(Enumerable.Range(1, 9).All(i => lit[i] != lit[i - 1]), Is.True, "another one every time");
                Assert.That(lit[9], Is.Not.EqualTo(last), "not the one of the draw before");
                last = lit[9];
                falls[last] = falls.TryGetValue(last, out int k) ? k + 1 : 1;
            }

            Assert.That(left.All(i => falls[i] > 850 && falls[i] < 1150), Is.True, "each of the seven about as often as another");
            Assert.That(Won(Enumerable.Range(0, 16).Where(i => i != 9).ToArray()).Draw(0, 10, random.Next, 9), Is.EqualTo(new[] { 9 }), "one left: it alone, again if need be");
            Assert.That(Won(Enumerable.Range(0, 16).ToArray()).Draw(0, 10, random.Next), Is.Empty, "a full card draws nothing");
            IReadOnlyList<int> two = Won(Enumerable.Range(0, 16).Where(i => i != 9 && i != 3).ToArray()).Draw(0, 10, random.Next, 3);
            Assert.That(two[9], Is.EqualTo(9));
            Assert.That(two.Distinct().Count(), Is.EqualTo(2));
        }

        [Test]
        public void Suggest_ClosesTheMostLines_ThenTheFullest_AndGoesOnToTheNextCard()
        {
            Assert.That(new BingoGame(Plan, Me).Suggest(0), Is.EqualTo(0));
            Assert.That(Won(4, 5, 7).Suggest(0), Is.EqualTo(6), "closes the second row");
            Assert.That(Won(4, 5, 7, 2, 10, 14).Suggest(0), Is.EqualTo(6), "closes a row and a column");
            Assert.That(Won(1, 5, 9, 15).Suggest(0), Is.EqualTo(13), "closes the second column");
            Assert.That(Won(16 + 3).Suggest(1), Is.EqualTo(16), "the fullest line's first");
            Assert.That(Won(Enumerable.Range(0, 16).ToArray()).Suggest(0), Is.EqualTo(16));
            BingoGame all = Won(Enumerable.Range(0, 64).ToArray());
            Assert.That((all.Suggest(2), all.NextOpen(2)), Is.EqualTo((-1, -1)));
            Assert.That(Won(Enumerable.Range(16, 16).ToArray()).NextOpen(0), Is.EqualTo(2), "a full card is passed over");
        }

        [Test]
        public void TheFile_IsReadBackAsItWas()
        {
            var random = new Random(5);
            for (int run = 0; run < 200; run++)
            {
                var game = new BingoGame(Plan, Me);
                int wins = run % 65;
                foreach (int cell in Enumerable.Range(0, 64).OrderBy(_ => random.Next()).Take(wins))
                {
                    game.Win(cell);
                    if (random.Next(3) > 0)
                    {
                        game.MarkSeen();
                    }
                }

                game.Look(random.Next(4));
                if (wins == 64 && random.Next(2) == 0)
                {
                    game.Open();
                    game.Grand.Choose(BingoPlans.SummerAvatars[random.Next(2)]);
                }

                BingoGame read = BingoGame.Parse(Plan, game.Format())!;
                Assert.That(read.Format(), Is.EqualTo(game.Format()));
                Assert.That((read.Wins, read.Card, read.Player, read.Grand.State, read.Grand.Avatar), Is.EqualTo((game.Wins, game.Card, Me, game.Grand.State, game.Grand.Avatar)));
                Assert.That(Enumerable.Range(0, 64).All(i => read.Won(i) == game.Won(i) && read.Seen(i) == game.Seen(i)), Is.True);
            }
        }

        [Test]
        public void ABrokenFile_HoldsNoState_AndStrangeLinesAreSafe()
        {
            Assert.That(BingoGame.Parse(Plan, null), Is.Null);
            Assert.That(BingoGame.Parse(Plan, new[] { "player=x", "card=2" }), Is.Null, "no won=: the backup is read");
            BingoGame game = BingoGame.Parse(Plan, new[] { "player=" + Me, "run=-3", "card=99", "won=P9104,,P0001, P9107 ,P9104", "unseen=P9107,P9105", "finale=opened", "avatar=avatar.x", "strange" })!;
            Assert.That((game.Wins, game.Run, game.Card, game.Grand.State, game.Grand.Avatar), Is.EqualTo((2, 1, 3, MakeoverFinale.None, (string?)null)), "no grand prize without its wins");
            Assert.That(game.FirstUnseen, Is.EqualTo(Plan.CellOf("P9107")), "P9105 is not won");
            Assert.That(BingoGame.Parse(Plan, new[] { "won=" })!.Wins, Is.EqualTo(0));

            string all = "won=" + string.Join(",", Enumerable.Range(0, 64).Select(Plan.Picture));
            Assert.That(BingoGame.Parse(Plan, new[] { all })!.Grand.State, Is.EqualTo(MakeoverFinale.Closed), "its line lost, the right is still the player's");
        }

        [Test]
        public void AnotherPlayersFile_IsNeverTakenOver()
        {
            BingoGame game = Won(0, 1, 2, 3);
            Assert.That(game.For(Me), Is.SameAs(game));
            Assert.That((game.For("b").Wins, game.For("b").Player), Is.EqualTo((0, "b")));
        }

        [Test]
        public void TheWindow_IsSummerFests()
        {
            Assert.That((Plan.Window.Starts, Plan.Window.Ends), Is.EqualTo((new DateTime(2027, 6, 18), new DateTime(2027, 7, 6))));
        }
    }
}
