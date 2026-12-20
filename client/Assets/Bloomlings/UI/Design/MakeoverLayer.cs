namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One layer of an owner's makeover scene in his v5 format (the Earth Day pond's scene.json of 2026-12-20,
    /// <see cref="EarthDayScene.Layers"/>): its id, its picture, the group it moves and leaves with (an object and its shadow, a
    /// cleanup item and its shadow), the step it comes with and the step it goes at (past the last step: it stays), its box in scene
    /// pixels from the scene's top left (the box counts the picture's transparent margin and is drawn stretched, never fitted),
    /// whether the picture is mirrored about the box's middle, its pivot (shares of the box from its top left: where it grows from)
    /// and its delay (milliseconds from its step's start, so a fence's boards come one after another).
    /// </summary>
    public sealed record MakeoverLayer(string Id, string Picture, string Group, int Step, int Until, float X, float Y, float W, float H,
        bool Flip, float Px, float Py, int Delay)
    {
        /// <summary>
        /// Whether the layer shows with the pieces <paramref name="built"/> (a set of bits, bit n for step n): its step built (step 0,
        /// the start, always) and the step it goes at not (a step past <paramref name="lastStep"/> never comes).
        /// </summary>
        public bool Shows(int built, int lastStep) =>
            (Step == 0 || (built & (1 << Step)) != 0) && (Until > lastStep || (built & (1 << Until)) == 0);

        /// <summary>Whether it is a soft shadow (its picture one of the scene's shadow textures).</summary>
        public bool Shadow => Picture.Contains("-shadow-");
    }
}
