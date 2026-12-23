using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Sprig's Garden's end (the owner's word of 2026-12-23: "a proper opening animation of the chest at the end", his choice "the chest from
    /// the bar"): the last garden done, its page's things drop away and the chest at the bar's end leaps down into the turned earth, waits
    /// for a tap and opens (the kit's <see cref="ChestOpening"/>, drawn by <see cref="ChestOpeningView"/>), where the other
    /// gardens have their passage.
    /// </summary>
    public static partial class SprigGardenScreen
    {
        /// <summary>The shovel's card sets out a little before the beds and tips over the other way (seconds, degrees).</summary>
        private const float ShovelLate = -0.03f, ShovelTurn = -7f, BedsTurn = 2.2f;

        /// <summary>
        /// The page while its last chest opens and after: a tap anywhere opens the chest once "Tap to open" is due, the info and close buttons
        /// work all the time, nothing else takes taps until "Play again".
        /// </summary>
        private static void LastChest(IPainter p, DesignApp app, Box screen, Box safe, SprigGardenRegions r, SprigGardenSession s)
        {
            float now = app.Now;
            ChestShow show = ChestOpeningView.Begin(p, app, s.Chest, app.Now, screen, safe, ProgressBarLook.Parts(r.Bar).Final, r.Find, Backdrop);
            if (ChestOpeningView.PushDrop(p, show, r.Shovel, ShovelLate, ShovelTurn))
            {
                Shovel(p, app, r, s, now);
                ChestOpeningView.PopDrop(p);
            }

            if (ChestOpeningView.PushDrop(p, show, r.Board, 0f, BedsTurn))
            {
                Board(p, r, s, now);
                ChestOpeningView.PopDrop(p);
            }

            ChestOpeningView.Taps(p, s.Chest, app.Now, screen);
            Header(p, app, r);
            Progress(p, r, s, now);
            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(SlingshotScreen.UntilFriday(app.LocalNow)), prefix: false);
            ChestOpeningView.Dim(p, show);
            if (ChestOpeningView.PushPanel(p, show, r.Find))
            {
                Find(p, r, s, now);
                ChestOpeningView.PopPanel(p);
            }

            ChestOpeningView.Draw(p, show, ChestEnd.Rewards(s.Checkpoints.Chest.Reward), () => s.Restart(app.Now));
        }
    }
}
