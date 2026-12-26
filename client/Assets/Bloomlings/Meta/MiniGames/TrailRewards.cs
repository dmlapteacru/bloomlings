using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// What a trail's stops hold, paid (<see cref="EventRewards"/>): each stop once under its key (<see cref="TrailPlan.RewardKey"/>) as it is
    /// reached, a grand stop that waits only by Collect. A reward the save could not write is tried again with the next call, under the
    /// same key, so nothing is lost and nothing is paid twice; until then it is in memory only and never counts as paid.
    /// </summary>
    public sealed class TrailRewards
    {
        /// <summary>The keys credited in memory whose save was not written.</summary>
        private readonly HashSet<string> _unwritten = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>
        /// Credits every stop <paramref name="game"/> has reached that is not credited yet, a grand stop that waits only once it is collected (then
        /// it is credited already, unless the save was read back from its backup); false when the save could not be written (call it again
        /// later). Called on a win and as the page opens, never every frame: the ledger is searched for each stop.
        /// </summary>
        public bool CreditReached(TrailGame game, EventRewards rewards)
        {
            TrailPlan plan = game.Plan;
            int stops = plan.GrandWaits && game.Finale != MakeoverFinale.Completed ? Math.Min(game.Reached, plan.GrandStop) : game.Reached;
            for (int k = 0; k < stops; k++)
            {
                string key = plan.RewardKey(k, game.Player);
                if (rewards.Credited(key) && !_unwritten.Contains(key))
                {
                    continue;
                }

                bool collected = plan.GrandWaits && k == plan.GrandStop;
                if (Credit(plan, k, key, collected && game.Chest != null ? game.Chest : plan.Chests[k], collected ? game.Avatar : null, rewards) == null)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Collect: the open grand stop's coins, charges, frame and the avatar picked credited in one save write, then it is completed. Null when
        /// it cannot be collected now or the save could not be written: it stays open for another tap. A server economy pays no event
        /// rewards yet: it is completed all the same, its rewards shown (<see cref="EventCredit.Unavailable"/>).
        /// </summary>
        public EventCredit? Collect(TrailGame game, EventRewards rewards)
        {
            if (!game.CanCollect || game.Chest == null)
            {
                return null;
            }

            TrailPlan plan = game.Plan;
            EventCredit? credit = Credit(plan, plan.GrandStop, plan.RewardKey(plan.GrandStop, game.Player), game.Chest, game.Avatar, rewards);
            if (credit != null)
            {
                game.Complete();
            }

            return credit;
        }

        /// <summary>
        /// Whether the open grand stop's Collect was refused by the disk: its rewards, the avatar among them, are held in memory until the retry
        /// writes them, so no other avatar may be picked meanwhile (the player would be shown one and own the other).
        /// </summary>
        public bool Pending(TrailGame game) =>
            game.Finale == MakeoverFinale.Opened && _unwritten.Contains(game.Plan.RewardKey(game.Plan.GrandStop, game.Player));

        /// <summary>
        /// An open grand stop whose reward is in the save already (Collect's save was written, the trail's own file was not): completed, true
        /// when it was. Never one that is only in memory (<see cref="Pending"/>): the file would say it is done, and the app closed then would lose it.
        /// </summary>
        public bool Reconcile(TrailGame game, EventRewards rewards) =>
            game.Finale == MakeoverFinale.Opened && !Pending(game) && rewards.Credited(game.Plan.RewardKey(game.Plan.GrandStop, game.Player)) && game.CompleteCredited();

        private EventCredit? Credit(TrailPlan plan, int stop, string key, MakeoverChest chest, string? avatar, EventRewards rewards)
        {
            EventCredit? credit = rewards.TryCredit(key, plan.RewardId(stop), chest.Coins, chest.Boosters, avatar, chest.Frame);
            if (credit == null)
            {
                _unwritten.Add(key);
            }
            else
            {
                _unwritten.Remove(key);
            }

            return credit;
        }
    }
}
