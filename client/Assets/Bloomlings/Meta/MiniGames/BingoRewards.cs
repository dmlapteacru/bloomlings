namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// What a bingo's lines, cards and grand prize hold, paid (<see cref="EventPayer"/>): each line and card once under its key as it is won, before the page shows
    /// it, the grand prize only by Collect. A reward the save could not write is tried again with the next call, so nothing is lost and
    /// nothing is paid twice.
    /// </summary>
    public sealed class BingoRewards
    {
        private readonly EventPayer _payer = new EventPayer();

        /// <summary>
        /// Credits every line and card <paramref name="game"/> has won that is not credited yet, and a collected grand prize the save has lost (read back
        /// from its backup); false when the save could not be written (call it again later). Called on a win and as the page opens, never every frame.
        /// </summary>
        public bool CreditReached(BingoGame game, EventRewards rewards)
        {
            BingoPlan plan = game.Plan;
            for (int k = 0; k < plan.Prizes.Count; k++)
            {
                string key = BingoPlan.RewardKey(plan.RewardId(k), game.Player);
                if (game.Reached(k) && !_payer.Paid(key, rewards) && _payer.Credit(key, plan.RewardId(k), plan.Prizes[k], null, rewards) == null)
                {
                    return false;
                }
            }

            string grand = GrandKey(game);
            return game.Grand.State != MakeoverFinale.Completed || _payer.Paid(grand, rewards)
                || _payer.Credit(grand, plan.GrandReward, game.Grand.Chest ?? plan.Grand, game.Grand.Avatar, rewards) != null;
        }

        /// <summary>
        /// Collect: the open grand prize's coins, charges, frame and the avatar picked credited in one save write, then it is completed. Null when it cannot be
        /// collected now or the save could not be written: it stays open for another tap. A server economy pays no event rewards yet: it is
        /// completed all the same, its rewards shown (<see cref="EventCredit.Unavailable"/>).
        /// </summary>
        public EventCredit? Collect(BingoGame game, EventRewards rewards)
        {
            if (!game.Grand.CanCollect || game.Grand.Chest == null)
            {
                return null;
            }

            EventCredit? credit = _payer.Credit(GrandKey(game), game.Plan.GrandReward, game.Grand.Chest, game.Grand.Avatar, rewards);
            if (credit != null)
            {
                game.Grand.Complete();
            }

            return credit;
        }

        /// <summary>Whether the open grand prize's Collect was refused by the disk: no other avatar may be picked until the retry writes it (<see cref="TrailRewards.Pending"/>).</summary>
        public bool Pending(BingoGame game) => game.Grand.State == MakeoverFinale.Opened && _payer.Pending(GrandKey(game));

        /// <summary>An open grand prize whose reward is in the written save already (the bingo's own file was not written after Collect): completed, true when it was.</summary>
        public bool Reconcile(BingoGame game, EventRewards rewards) =>
            game.Grand.State == MakeoverFinale.Opened && _payer.Paid(GrandKey(game), rewards) && game.Grand.CompleteCredited();

        private static string GrandKey(BingoGame game) => BingoPlan.RewardKey(game.Plan.GrandReward, game.Player);
    }
}
