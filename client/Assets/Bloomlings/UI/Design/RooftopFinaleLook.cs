namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Rooftop Romance's finale (the owner's Makeover_Finale.md of 2026-12-18, with his video of the heroes' date on the done
    /// terrace): the makeover's finale (<see cref="MakeoverFinaleLook"/>) with the terrace's video, <c>rooftop-finale-001</c> to
    /// <c>-241</c> at 24 a second (<see cref="RooftopScene.FinaleFrames"/>, <see cref="RooftopScene.FinaleFps"/>).
    /// </summary>
    public static class RooftopFinaleLook
    {
        /// <summary>The terrace's finale video.</summary>
        public static MakeoverVideo Video { get; } = new MakeoverVideo("rooftop-finale-", RooftopScene.FinaleFrames, RooftopScene.FinaleFps);

        /// <summary>The video's length (its frames at its rate).</summary>
        public static float VideoSeconds => Video.Seconds;

        /// <summary>A video frame's picture name (<c>rooftop-finale-001</c> the first).</summary>
        public static string FrameName(int index) => Video.FrameName(index);

        /// <summary>The frame due <paramref name="videoTime"/> seconds into the video (the first before it, the last after it).</summary>
        public static int Frame(float videoTime) => Video.Frame(videoTime);
    }
}
