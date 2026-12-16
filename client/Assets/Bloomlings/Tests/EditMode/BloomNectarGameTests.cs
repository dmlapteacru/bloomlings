using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>Bloom's Nectar's rules (the owner's mockup of 2026-12-16, plan §1.5): Wordle's marks, the recipes, putting, taking back and mixing for a drop.</summary>
    public class BloomNectarGameTests
    {
        private const NectarIngredient H = NectarIngredient.Hibiscus, B = NectarIngredient.Blueberries, L = NectarIngredient.Lemon, Y = NectarIngredient.Honeycomb, M = NectarIngredient.Mint;

        [Test]
        public void TheMarks_AreWordles_ADoubledIngredientLightingOnlyAsOftenAsTheRecipeHoldsIt()
        {
            Assert.That(BloomNectarGame.Compare(new[] { H, B, L }, new[] { H, B, L }), Is.EqualTo(new[] { NectarMark.Right, NectarMark.Right, NectarMark.Right }));
            Assert.That(BloomNectarGame.Compare(new[] { H, B, L }, new[] { L, H, B }), Is.EqualTo(new[] { NectarMark.Elsewhere, NectarMark.Elsewhere, NectarMark.Elsewhere }));
            Assert.That(BloomNectarGame.Compare(new[] { H, B, L }, new[] { M, Y, M }), Is.EqualTo(new[] { NectarMark.Absent, NectarMark.Absent, NectarMark.Absent }));

            // One hibiscus in the recipe: of two mixed, the one in its place is right, the other absent.
            Assert.That(BloomNectarGame.Compare(new[] { H, B, L, M }, new[] { H, H, Y, Y }), Is.EqualTo(new[] { NectarMark.Right, NectarMark.Absent, NectarMark.Absent, NectarMark.Absent }));
            // One hibiscus elsewhere: only the first of two mixed lights yellow.
            Assert.That(BloomNectarGame.Compare(new[] { B, H, L, M }, new[] { H, Y, H, Y }), Is.EqualTo(new[] { NectarMark.Elsewhere, NectarMark.Absent, NectarMark.Absent, NectarMark.Absent }));
            // Two hibiscus, one in its place: the other mixed one elsewhere lights yellow.
            Assert.That(BloomNectarGame.Compare(new[] { H, B, H, M }, new[] { H, H, Y, Y }), Is.EqualTo(new[] { NectarMark.Right, NectarMark.Elsewhere, NectarMark.Absent, NectarMark.Absent }));
            // A right place is never taken by an earlier yellow.
            Assert.That(BloomNectarGame.Compare(new[] { Y, B, L, H }, new[] { H, B, L, H }), Is.EqualTo(new[] { NectarMark.Absent, NectarMark.Right, NectarMark.Right, NectarMark.Right }));
        }

        [Test]
        public void TheRecipes_Grow_FromThreePlacesOfFourToFiveOfSix_EveryIngredientOnSomeTray_TheChestLast()
        {
            IReadOnlyList<NectarRecipe> all = NectarRecipes.All;
            Assert.That(all.Count, Is.EqualTo(6));
            Assert.That((all[0].Slots, all[0].Kinds.Length), Is.EqualTo((3, 4)));
            Assert.That((all[all.Count - 1].Slots, all[all.Count - 1].Kinds.Length), Is.EqualTo((5, 6)));
            for (int i = 1; i < all.Count; i++)
            {
                Assert.That(all[i].Slots, Is.GreaterThanOrEqualTo(all[i - 1].Slots));
                Assert.That(all[i].Kinds.Length, Is.GreaterThanOrEqualTo(all[i - 1].Kinds.Length));
            }

            Assert.That(all.SelectMany(r => r.Kinds).Distinct().Count(), Is.EqualTo(12), "every one of the owner's ingredients on some tray");
            Assert.That(all.All(r => r.Kinds.Distinct().Count() == r.Kinds.Length), Is.True, "no ingredient twice on a tray");
            Assert.That(all[all.Count - 1].Reward.Reward, Is.EqualTo(SlingshotRewardKind.Chest));
            Assert.That(all.Take(all.Count - 1).All(r => r.Reward.Reward != SlingshotRewardKind.Chest), Is.True);
        }

        [Test]
        public void ASecret_IsTheSeedsAlways_FromItsTray_NoIngredientOverItsRepeats()
        {
            foreach (NectarRecipe recipe in NectarRecipes.All)
            {
                NectarIngredient[] a = BloomNectarGame.Secret(recipe), b = BloomNectarGame.Secret(recipe);
                Assert.That(a, Is.EqualTo(b), "deterministic");
                Assert.That(a.Length, Is.EqualTo(recipe.Slots));
                Assert.That(a.All(k => recipe.Kinds.Contains(k)), Is.True, "from the tray");
                Assert.That(a.GroupBy(k => k).Max(g => g.Count()), Is.LessThanOrEqualTo(recipe.Repeats));
            }

            Assert.That(NectarRecipes.All.Select(r => string.Join(",", BloomNectarGame.Secret(r))).Distinct().Count(), Is.EqualTo(NectarRecipes.All.Count), "every recipe its own");
        }

        [Test]
        public void PuttingAndTakingBack_FillTheRowsFirstEmptyPlace_AndUndoTheLast()
        {
            var game = new BloomNectarGame();
            NectarIngredient[] tray = game.Kinds.ToArray();
            Assert.That(game.Put(NectarIngredient.Vanilla), Is.EqualTo(-1), "not on this tray");
            Assert.That(game.Put(tray[0]), Is.EqualTo(0));
            Assert.That(game.Put(tray[1]), Is.EqualTo(1));
            Assert.That(game.Undo(), Is.EqualTo(1));
            Assert.That(game.Row[1], Is.Null);
            Assert.That(game.Put(tray[2]), Is.EqualTo(1));
            Assert.That(game.Put(tray[2]), Is.EqualTo(2));
            Assert.That(game.RowFull, Is.True);
            Assert.That(game.Put(tray[3]), Is.EqualTo(-1), "the row is full");
            Assert.That(game.Undo(), Is.EqualTo(2));
            Assert.That(game.Undo(), Is.EqualTo(1));
            Assert.That(game.Undo(), Is.EqualTo(0));
            Assert.That(game.Undo(), Is.EqualTo(-1), "nothing left to take back");
        }

        [Test]
        public void AMix_TakesAFullRow_AndADrop_MarksIt_AndNoDropMixesNothing()
        {
            var game = new BloomNectarGame();
            Assert.That(game.Drops, Is.EqualTo(BloomNectarGame.StartDrops));
            NectarIngredient other = game.Kinds.First(k => !game.SecretRecipe.Contains(k));
            game.Put(other);
            Assert.That(game.Mix(), Is.Null, "the row is not full");
            game.Put(other);
            game.Put(other);
            NectarGuess? guess = game.Mix();
            Assert.That(guess, Is.Not.Null);
            Assert.That(guess!.Marks.All(m => m == NectarMark.Absent), Is.True);
            Assert.That(game.Known(other), Is.EqualTo(NectarMark.Absent));
            Assert.That(game.Drops, Is.EqualTo(BloomNectarGame.StartDrops - 1));
            Assert.That(game.Filled, Is.EqualTo(0), "a new row");
            while (game.Drops > 0)
            {
                Fill(game, Enumerable.Repeat(other, game.Slots).ToArray());
                Assert.That(game.Mix(), Is.Not.Null);
            }

            Fill(game, game.SecretRecipe.ToArray());
            Assert.That(game.Mix(), Is.Null, "no drop, no mix");
            Assert.That(game.Solved, Is.False);
            game.AddDrops(BloomNectarGame.TestDrops);
            Assert.That(game.Mix()!.Solved, Is.True, "the recipe guessed");
            Assert.That(game.Solved && game.Put(game.Kinds[0]) == -1 && game.Mix() == null, Is.True, "nothing more to put or mix");
        }

        [Test]
        public void TheRecipes_ComeOneAfterAnother_AndTheGameEndsAfterTheLast()
        {
            var game = new BloomNectarGame();
            game.AddDrops(100);
            Assert.That(game.NextRecipe(), Is.False, "not before it is guessed");
            for (int stage = 0; stage < NectarRecipes.All.Count; stage++)
            {
                Assert.That((game.Stage, game.Slots, game.Guesses.Count), Is.EqualTo((stage, NectarRecipes.All[stage].Slots, 0)));
                Fill(game, game.SecretRecipe.ToArray());
                Assert.That(game.Mix()!.Solved, Is.True);
                Assert.That(game.NextRecipe(), Is.True);
            }

            Assert.That(game.Finished, Is.True);
            Assert.That(game.NextRecipe(), Is.False);
            Assert.That(game.FitSlots, Is.EqualTo(BloomNectarGame.MaxSlots));
        }

        [Test]
        public void EveryRecipe_IsGuessedInAFewMixes_ByAPlayerWhoKeepsToWhatTheMarksSay()
        {
            // A player who always mixes the first recipe the marks so far allow (plan §1.5: about three mixes for the first
            // recipes, about five for the last; the page shows the latest rows, never runs out of them).
            var counts = new List<int>();
            for (int stage = 0; stage < NectarRecipes.All.Count; stage++)
            {
                var game = new BloomNectarGame(stage: stage);
                game.AddDrops(100);
                List<NectarIngredient[]> candidates = Candidates(game.Current).ToList();
                int mixes = 0;
                while (!game.Solved)
                {
                    NectarIngredient[] pick = candidates[0];
                    Fill(game, pick);
                    NectarGuess guess = game.Mix()!;
                    mixes++;
                    candidates = candidates.Where(c => BloomNectarGame.Compare(c, pick).SequenceEqual(guess.Marks)).ToList();
                    Assert.That(candidates, Is.Not.Empty);
                }

                counts.Add(mixes);
            }

            TestContext.WriteLine("mixes a recipe: " + string.Join(", ", counts));
            Assert.That(counts.All(c => c >= 2 && c <= 7), Is.True, string.Join(", ", counts));
        }

        private static void Fill(BloomNectarGame game, NectarIngredient[] row)
        {
            while (game.Undo() >= 0)
            {
            }

            foreach (NectarIngredient kind in row)
            {
                Assert.That(game.Put(kind), Is.GreaterThanOrEqualTo(0));
            }
        }

        private static IEnumerable<NectarIngredient[]> Candidates(NectarRecipe recipe)
        {
            int k = recipe.Kinds.Length, total = 1;
            for (int i = 0; i < recipe.Slots; i++)
            {
                total *= k;
            }

            for (int n = 0; n < total; n++)
            {
                var row = new NectarIngredient[recipe.Slots];
                int v = n;
                for (int i = 0; i < row.Length; i++)
                {
                    row[i] = recipe.Kinds[v % k];
                    v /= k;
                }

                if (row.GroupBy(x => x).All(g => g.Count() <= recipe.Repeats))
                {
                    yield return row;
                }
            }
        }
    }
}
