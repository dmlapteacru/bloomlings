using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>What the passage needs of the page it plays over, all in surface pixels.</summary>
    public sealed class DropletPassageAnchors
    {
        /// <param name="width">The screen's size.</param>
        /// <param name="height">The screen's height.</param>
        /// <param name="unit">Pixels a reference unit.</param>
        /// <param name="cover">The page's background as it covers the screen.</param>
        /// <param name="won">The checkpoint reached: its icon's box on the bar.</param>
        /// <param name="next">The next checkpoint's, where it stands once the bar has moved on.</param>
        /// <param name="plaque">The bar's plaque.</param>
        /// <param name="pot">The pot the last drop fell into.</param>
        /// <param name="lanes">Where the six drops hang: their middles.</param>
        /// <param name="hang">The hanging drops' tops, and their height.</param>
        /// <param name="drop">A hanging drop's height.</param>
        /// <param name="clear">Where the page's header ends: the words stand under it.</param>
        /// <param name="count">Where across the bar the points left stand.</param>
        public DropletPassageAnchors(float width, float height, float unit, Box cover, Box won, Box next, Box plaque, Box pot, float[] lanes, float hang, float drop, float clear, float count)
        {
            (Width, Height, Unit, Cover, Won, Next, Plaque, Pot, Lanes, Hang, Drop, Clear, Count) = (width, height, unit, cover, won, next, plaque, pot, lanes, hang, drop, clear, count);
        }

        public float Width { get; }

        public float Height { get; }

        public float Unit { get; }

        public Box Cover { get; }

        public Box Won { get; }

        public Box Next { get; }

        public Box Plaque { get; }

        public Box Pot { get; }

        public float[] Lanes { get; }

        public float Hang { get; }

        public float Drop { get; }

        public float Clear { get; }

        public float Count { get; }
    }

    /// <summary>
    /// Where the passage's things stand on any screen: the writing's line, "Next reward" and the clear window with the next rewards, and the
    /// leaf's two bows with their elbows below the page, the upper one passing between the words and the window under them.
    /// </summary>
    public sealed class DropletPassagePlaces
    {
        public DropletPassagePlaces(DropletPassageAnchors a, DropletPassageWriting? writing, int rewards)
        {
            float u = a.Unit;
            (Width, Height, Unit, Rewards) = (a.Width, a.Height, u, Math.Max(1, rewards));
            float words = writing?.Width ?? 4.8f;
            Em = Math.Min(176f * u, (Math.Min(a.Width, 1080f * u) - (130f * u)) / words);
            LineLeft = (a.Width - (words * Em)) / 2f;
            LineY = Math.Min(Math.Max((0.5205f * a.Height) - (450f * u), a.Clear + (34f * u)), a.Height - (1000f * u)) + (176f * u);
            WordsY = LineY + (154f * u);
            WindowX = a.Width / 2f;
            WindowY = LineY + ((Rewards < 4 ? 492f : 516f) * u);
            (float across, float down, float power) = Rewards switch { 1 => (232f, 232f, 2f), 2 => (330f, 214f, 2.7f), 3 => (430f, 206f, 3f), _ => (430f, 248f, 3.4f) };
            (WindowAcross, WindowDown, WindowPower) = (across * u, down * u, power);
            BowY = LineY + (212f * u);
            Radius1 = 1.511f * a.Width;
            Elbow1Y = BowY + Radius1;
            Size1 = (BowY + (175f * u)) / DropletPassageLeaf.Length;
            Stem1 = Radius1 - (62f * Size1);
            Radius2 = 1.10f * a.Width;
            Elbow2Y = a.Height + (40f * u) + Radius2;
            Size2 = (a.Height + (110f * u) - BowY) / DropletPassageLeaf.Length;
        }

        public float Width { get; }

        public float Height { get; }

        public float Unit { get; }

        public int Rewards { get; }

        /// <summary>The writing's height, where its line begins and the line itself.</summary>
        public float Em { get; }

        public float LineLeft { get; }

        public float LineY { get; }

        /// <summary>The height of "Next reward"'s middle; the size of its letters (units).</summary>
        public float WordsY { get; }

        public const float WordsSize = 96f;

        /// <summary>The clear window: its middle, how far it reaches across and down, how square it is (2 a circle).</summary>
        public float WindowX { get; }

        public float WindowY { get; }

        public float WindowAcross { get; }

        public float WindowDown { get; }

        public float WindowPower { get; }

        /// <summary>The upper bow: its lower edge under the page's middle, its elbow's height, its radius there, the leaf's size on it and how far out its stem's end is.</summary>
        public float BowY { get; }

        public float Elbow1Y { get; }

        public float Radius1 { get; }

        public float Size1 { get; }

        public float Stem1 { get; }

        /// <summary>The lower bow: its elbow's height, how far out the leaf's stem's end is, the leaf's size.</summary>
        public float Elbow2Y { get; }

        public float Radius2 { get; }

        public float Size2 { get; }

        /// <summary>The upper bow's lower edge at <paramref name="x"/>.</summary>
        public float Bow(float x) => Elbow1Y - (float)Math.Sqrt(Math.Max(0f, (Radius1 * Radius1) - ((x - (Width / 2f)) * (x - (Width / 2f)))));

        /// <summary>How many rewards stand in the window's upper row (<see cref="RewardRow"/>: up to three in one row, more in two).</summary>
        public int TopRow => Rewards < 4 ? Rewards : (Rewards + 1) / 2;

        /// <summary>
        /// The next rewards' places in the window: one big with its count over its foot; several as every passage shows them
        /// (<see cref="RewardRow"/>), two or three in a row and more in two.
        /// </summary>
        public RewardPlace[] Slots()
        {
            float u = Unit;
            if (Rewards == 1)
            {
                Box icon = Box.FromCenter(WindowX, WindowY - (14f * u), 300f * u, 300f * u);
                return new[] { new RewardPlace(icon, Box.FromCenter(icon.CenterX, icon.CenterY + (icon.Height * 0.45f), icon.Width * 1.22f, icon.Height * 0.40f)) };
            }

            (float across, float down) = Rewards switch { 2 => (620f, 304f), 3 => (790f, 277f), _ => (770f, 424f) };
            return RewardRow.Places(Rewards, Box.FromCenter(WindowX, WindowY - (2f * u), across * u, down * u));
        }
    }
}
