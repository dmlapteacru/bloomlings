// Written by tools/challenges/frames.py from the owner's videos; never edited by hand.
namespace Bloomlings.Client.UI.Design
{
    /// <summary>The challenge pages' scenes: their clips (<see cref="ReelClip"/>) and where the caught fish is gone.</summary>
    public static class ChallengeReelData
    {
        public const int Width = 836, Height = 1116;

        /// <summary>Where the caught fish is seen last, as Lucky Catch's Catch ends: the light sets out from there.</summary>
        public const float GoneX = 628f, GoneY = 299f;

        public static readonly ChallengeReel LuckyCatch = new ChallengeReel("luckycatch", 156, new[]
        {
            new ReelClip("Rest", 0, 58, 0, 1116, false),
            new ReelClip("Catch", 58, 55, 0, 1116, false),
            new ReelClip("After", 113, 43, 0, 1116, false),
        });

        public static readonly ChallengeReel MovieNight = new ChallengeReel("movienight", 389, new[]
        {
            new ReelClip("Rest0", 0, 37, 430, 890, true),
            new ReelClip("Popcorn", 37, 34, 0, 1116, false),
            new ReelClip("Rest1", 71, 36, 430, 1096, true),
            new ReelClip("Drinks", 107, 31, 430, 1096, true),
            new ReelClip("Rest2", 138, 72, 430, 1090, true),
            new ReelClip("Reel", 210, 60, 0, 1116, false),
            new ReelClip("Rest3", 270, 30, 220, 800, true),
            new ReelClip("Tickets", 300, 44, 0, 1116, false),
            new ReelClip("Rest4", 344, 45, 220, 930, true),
        });
    }
}
