// Written by tools/challenges/frames.py from the owner's videos; never edited by hand.
namespace Bloomlings.Client.UI.Design
{
    /// <summary>The challenge pages' scenes: their clips (<see cref="ReelClip"/>) and where the caught fish is in its frame.</summary>
    public static class ChallengeReelData
    {
        public const int Width = 836, Height = 1116;

        /// <summary>The caught fish's box in the last frame of Lucky Catch's Catch (`Decor/luckycatch-catch.png`).</summary>
        public static readonly Box Fish = new Box(482f, 188f, 785f, 404f);

        public static readonly ChallengeReel LuckyCatch = new ChallengeReel("luckycatch", 241, new[]
        {
            new ReelClip("Rest", 0, 58, 0, 1116, false),
            new ReelClip("Catch", 58, 119, 0, 1116, false),
            new ReelClip("After", 177, 64, 0, 1116, false),
        });

        public static readonly ChallengeReel MovieNight = new ChallengeReel("movienight", 557, new[]
        {
            new ReelClip("Rest0", 0, 37, 430, 890, true),
            new ReelClip("Popcorn", 37, 39, 0, 1116, false),
            new ReelClip("Rest1", 76, 49, 430, 1096, true),
            new ReelClip("Drinks", 125, 33, 430, 1096, true),
            new ReelClip("Rest2", 158, 75, 430, 1090, true),
            new ReelClip("Reel", 233, 173, 0, 1116, false),
            new ReelClip("Rest3", 406, 30, 220, 800, true),
            new ReelClip("Tickets", 436, 56, 0, 1116, false),
            new ReelClip("Rest4", 492, 65, 220, 930, true),
        });
    }
}
