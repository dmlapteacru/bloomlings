namespace Bloomlings.Client.UI.Design
{
    /// <summary>Where Egg Trail's pictures lie on their sheets (scale: the map's pixels). Written by <c>tools/egg-trail/sheets.py</c>; do not edit by hand.</summary>
    public static class EggTrailSheet
    {
        /// <summary>The Decor picture of 720 x 524 pixels.</summary>
        public const string EggtrailEgg1 = "eggtrail-egg-1";

        /// <summary>The Decor picture of 720 x 524 pixels.</summary>
        public const string EggtrailEgg2 = "eggtrail-egg-2";

        /// <summary>The Decor picture of 720 x 520 pixels.</summary>
        public const string EggtrailEgg3 = "eggtrail-egg-3";

        /// <summary>The Decor picture of 720 x 520 pixels.</summary>
        public const string EggtrailEgg4 = "eggtrail-egg-4";

        /// <summary>The Decor picture of 720 x 524 pixels.</summary>
        public const string EggtrailEgg5 = "eggtrail-egg-5";

        /// <summary>The Decor picture of 720 x 524 pixels.</summary>
        public const string EggtrailEgg6 = "eggtrail-egg-6";

        /// <summary>The Decor picture of 720 x 524 pixels.</summary>
        public const string EggtrailEgg7 = "eggtrail-egg-7";

        /// <summary>The Decor picture of 720 x 524 pixels.</summary>
        public const string EggtrailEgg8 = "eggtrail-egg-8";

        /// <summary>The Decor picture of 720 x 540 pixels.</summary>
        public const string EggtrailEgg9 = "eggtrail-egg-9";

        /// <summary>The Decor picture of 1900 x 1444 pixels.</summary>
        public const string EggtrailGold = "eggtrail-gold";

        /// <summary>The Decor picture of 1024 x 1056 pixels.</summary>
        public const string EggtrailSmall = "eggtrail-small";

        /// <summary>The Decor picture of 640 x 384 pixels.</summary>
        public const string EggtrailSails = "eggtrail-sails";

        /// <summary>Each stop's egg; its anchor the egg's middle, as of all its parts.</summary>
        public static readonly SheetCell[] Whole =
        {
            new SheetCell(EggtrailEgg1, new Box(4f, 4f, 219f, 254f), 107f, 123.9f, 0.709677f),
            new SheetCell(EggtrailEgg2, new Box(4f, 4f, 219f, 254f), 107f, 123.9f, 0.709677f),
            new SheetCell(EggtrailEgg3, new Box(4f, 4f, 219f, 254f), 107f, 123.9f, 0.709677f),
            new SheetCell(EggtrailEgg4, new Box(4f, 4f, 219f, 254f), 107f, 123.9f, 0.709677f),
            new SheetCell(EggtrailEgg5, new Box(4f, 4f, 219f, 254f), 107f, 123.9f, 0.709677f),
            new SheetCell(EggtrailEgg6, new Box(4f, 4f, 219f, 254f), 107f, 123.9f, 0.709677f),
            new SheetCell(EggtrailEgg7, new Box(4f, 4f, 219f, 254f), 107f, 123.9f, 0.709677f),
            new SheetCell(EggtrailEgg8, new Box(4f, 4f, 219f, 254f), 107f, 123.9f, 0.709677f),
            new SheetCell(EggtrailEgg9, new Box(4f, 4f, 219f, 254f), 107f, 123.9f, 0.709677f),
        };

        /// <summary>The shell under the crack, its inside showing.</summary>
        public static readonly SheetCell[] Low =
        {
            new SheetCell(EggtrailEgg1, new Box(223f, 4f, 439f, 192f), 108f, 61.9f, 0.709677f),
            new SheetCell(EggtrailEgg2, new Box(223f, 4f, 439f, 194f), 108f, 63.9f, 0.709677f),
            new SheetCell(EggtrailEgg3, new Box(223f, 4f, 439f, 195f), 108f, 64.9f, 0.709677f),
            new SheetCell(EggtrailEgg4, new Box(223f, 4f, 439f, 192f), 108f, 61.9f, 0.709677f),
            new SheetCell(EggtrailEgg5, new Box(223f, 4f, 439f, 193f), 108f, 62.9f, 0.709677f),
            new SheetCell(EggtrailEgg6, new Box(223f, 4f, 439f, 192f), 108f, 61.9f, 0.709677f),
            new SheetCell(EggtrailEgg7, new Box(223f, 4f, 439f, 192f), 108f, 61.9f, 0.709677f),
            new SheetCell(EggtrailEgg8, new Box(223f, 4f, 439f, 193f), 108f, 62.9f, 0.709677f),
            new SheetCell(EggtrailEgg9, new Box(223f, 4f, 439f, 192f), 108f, 61.9f, 0.709677f),
        };

        /// <summary>That shell's near wall alone: what rises out of the egg is drawn between the two.</summary>
        public static readonly SheetCell[] Front =
        {
            new SheetCell(EggtrailEgg1, new Box(4f, 258f, 220f, 419f), 108f, 34.9f, 0.709677f),
            new SheetCell(EggtrailEgg2, new Box(4f, 258f, 220f, 420f), 108f, 35.9f, 0.709677f),
            new SheetCell(EggtrailEgg3, new Box(4f, 258f, 220f, 416f), 108f, 31.9f, 0.709677f),
            new SheetCell(EggtrailEgg4, new Box(4f, 258f, 220f, 417f), 108f, 32.9f, 0.709677f),
            new SheetCell(EggtrailEgg5, new Box(4f, 258f, 220f, 421f), 108f, 36.9f, 0.709677f),
            new SheetCell(EggtrailEgg6, new Box(4f, 258f, 220f, 420f), 108f, 35.9f, 0.709677f),
            new SheetCell(EggtrailEgg7, new Box(4f, 258f, 220f, 420f), 108f, 35.9f, 0.709677f),
            new SheetCell(EggtrailEgg8, new Box(4f, 258f, 220f, 420f), 108f, 35.9f, 0.709677f),
            new SheetCell(EggtrailEgg9, new Box(443f, 4f, 659f, 190f), 108f, 59.9f, 0.709677f),
        };

        /// <summary>The top lying beside the nest, its mouth toward us; its anchor the point it turns about.</summary>
        public static readonly SheetCell[] Rest =
        {
            new SheetCell(EggtrailEgg1, new Box(443f, 4f, 605f, 185f), 55.9f, 105.1f, 0.709677f),
            new SheetCell(EggtrailEgg2, new Box(443f, 4f, 604f, 182f), 55.4f, 104.1f, 0.709677f),
            new SheetCell(EggtrailEgg3, new Box(443f, 4f, 606f, 185f), 57.4f, 104.2f, 0.709677f),
            new SheetCell(EggtrailEgg4, new Box(443f, 4f, 604f, 185f), 55.4f, 104.1f, 0.709677f),
            new SheetCell(EggtrailEgg5, new Box(443f, 4f, 606f, 185f), 57.4f, 104.1f, 0.709677f),
            new SheetCell(EggtrailEgg6, new Box(443f, 4f, 605f, 183f), 55.9f, 103.8f, 0.709677f),
            new SheetCell(EggtrailEgg7, new Box(443f, 4f, 604f, 183f), 55.1f, 103.9f, 0.709677f),
            new SheetCell(EggtrailEgg8, new Box(443f, 4f, 605f, 184f), 55.8f, 104.6f, 0.709677f),
            new SheetCell(EggtrailEgg9, new Box(4f, 258f, 166f, 439f), 56.2f, 104f, 0.709677f),
        };

        /// <summary>The top in flight, ten moments of its turn an egg.</summary>
        public static readonly SheetCell[] Fly =
        {
            new SheetCell(EggtrailEgg1, new Box(402f, 423f, 506f, 499f), 51.2f, 29.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(295f, 423f, 398f, 500f), 44.2f, 29.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(193f, 423f, 291f, 506f), 36.2f, 29.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(96f, 423f, 189f, 512f), 32.2f, 30.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(4f, 423f, 92f, 517f), 31.2f, 31.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(589f, 258f, 673f, 357f), 30.2f, 35.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(405f, 258f, 488f, 361f), 30.2f, 41.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(224f, 258f, 309f, 364f), 30.2f, 48.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(313f, 258f, 401f, 363f), 30.2f, 54.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(492f, 258f, 585f, 361f), 32.2f, 59.8f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(400f, 424f, 505f, 499f), 53f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(293f, 424f, 396f, 501f), 45f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(191f, 424f, 289f, 507f), 37f, 30.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(95f, 424f, 187f, 513f), 32f, 30.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(4f, 424f, 91f, 517f), 31f, 31.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(587f, 258f, 670f, 355f), 30f, 34.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(404f, 258f, 487f, 360f), 30f, 41.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(224f, 258f, 309f, 362f), 30f, 48.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(313f, 258f, 400f, 362f), 30f, 54.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(491f, 258f, 583f, 360f), 31f, 58.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(406f, 420f, 512f, 495f), 53f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(298f, 420f, 402f, 497f), 46f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(194f, 420f, 294f, 503f), 39f, 30.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(96f, 420f, 190f, 510f), 34f, 31.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(4f, 420f, 92f, 515f), 32f, 33.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(590f, 258f, 674f, 357f), 31f, 36.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(405f, 258f, 488f, 362f), 30f, 43.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(224f, 258f, 309f, 364f), 30f, 50.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(313f, 258f, 401f, 364f), 31f, 55.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(492f, 258f, 586f, 361f), 33f, 58.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(403f, 421f, 506f, 496f), 51.3f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(297f, 421f, 399f, 498f), 44.3f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(194f, 421f, 293f, 504f), 38.3f, 30.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(96f, 421f, 190f, 510f), 33.3f, 30.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(4f, 421f, 92f, 515f), 31.3f, 32.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(591f, 258f, 675f, 357f), 30.3f, 36.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(407f, 258f, 490f, 361f), 30.3f, 42.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(317f, 258f, 403f, 362f), 31.3f, 48.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(224f, 258f, 313f, 363f), 31.3f, 54.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(494f, 258f, 587f, 361f), 32.3f, 58.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(406f, 425f, 509f, 500f), 51.3f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(299f, 425f, 402f, 502f), 45.3f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(195f, 425f, 295f, 508f), 39.3f, 30.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(97f, 425f, 191f, 515f), 33.3f, 31.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(4f, 425f, 93f, 520f), 32.3f, 33.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(591f, 258f, 675f, 356f), 30.3f, 35.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(504f, 258f, 587f, 360f), 30.3f, 41.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(317f, 258f, 402f, 362f), 30.3f, 47.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(224f, 258f, 313f, 363f), 31.3f, 54.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(406f, 258f, 500f, 361f), 33.3f, 58.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(402f, 424f, 507f, 499f), 53f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(295f, 424f, 398f, 501f), 45f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(192f, 424f, 291f, 507f), 38f, 30.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(95f, 424f, 188f, 513f), 33f, 30.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(4f, 424f, 91f, 517f), 31f, 31.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(588f, 258f, 671f, 355f), 30f, 34.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(501f, 258f, 584f, 359f), 30f, 40.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(315f, 258f, 400f, 361f), 30f, 47.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(224f, 258f, 311f, 362f), 30f, 54.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(404f, 258f, 497f, 360f), 32f, 58.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(402f, 424f, 505f, 499f), 51.3f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(297f, 424f, 398f, 501f), 43.3f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(194f, 424f, 293f, 507f), 38.3f, 30.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(96f, 424f, 190f, 513f), 33.3f, 30.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(4f, 424f, 92f, 518f), 31.3f, 32.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(590f, 258f, 674f, 357f), 30.3f, 36.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(407f, 258f, 490f, 360f), 30.3f, 41.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(317f, 258f, 403f, 361f), 31.3f, 47.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(224f, 258f, 313f, 362f), 31.3f, 54.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(494f, 258f, 586f, 360f), 31.3f, 58.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(401f, 424f, 505f, 499f), 51.7f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(295f, 424f, 397f, 501f), 44.7f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(192f, 424f, 291f, 507f), 37.7f, 30.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(95f, 424f, 188f, 513f), 32.7f, 30.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(4f, 424f, 91f, 517f), 30.7f, 31.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(586f, 258f, 669f, 355f), 29.7f, 34.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(500f, 258f, 582f, 359f), 29.7f, 40.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(316f, 258f, 400f, 361f), 29.7f, 47.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(224f, 258f, 312f, 362f), 30.7f, 54.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(404f, 258f, 496f, 360f), 31.7f, 58.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(313f, 443f, 418f, 518f), 52.9f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(206f, 443f, 309f, 520f), 45.9f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(102f, 443f, 202f, 526f), 38.9f, 30.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(4f, 443f, 98f, 533f), 33.9f, 31.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(621f, 258f, 709f, 353f), 31.9f, 33.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(534f, 258f, 617f, 357f), 29.9f, 36.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(351f, 258f, 433f, 361f), 29.9f, 42.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(170f, 258f, 254f, 362f), 29.9f, 48.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(258f, 258f, 347f, 362f), 31.9f, 54.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(437f, 258f, 530f, 361f), 32.9f, 58.7f, 1.25714f),
        };

        /// <summary>Three bits of each shell.</summary>
        public static readonly SheetCell[] Chips =
        {
            new SheetCell(EggtrailEgg1, new Box(510f, 423f, 550f, 463f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg1, new Box(554f, 423f, 594f, 463f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg1, new Box(598f, 423f, 638f, 463f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg2, new Box(509f, 424f, 549f, 464f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg2, new Box(553f, 424f, 593f, 464f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg2, new Box(597f, 424f, 637f, 464f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg3, new Box(516f, 420f, 556f, 460f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg3, new Box(560f, 420f, 600f, 460f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg3, new Box(604f, 420f, 644f, 460f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg4, new Box(510f, 421f, 550f, 461f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg4, new Box(554f, 421f, 594f, 461f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg4, new Box(598f, 421f, 638f, 461f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg5, new Box(513f, 425f, 553f, 465f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg5, new Box(557f, 425f, 597f, 465f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg5, new Box(601f, 425f, 641f, 465f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg6, new Box(511f, 424f, 551f, 464f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg6, new Box(555f, 424f, 595f, 464f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg6, new Box(599f, 424f, 639f, 464f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg7, new Box(509f, 424f, 549f, 464f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg7, new Box(553f, 424f, 593f, 464f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg7, new Box(597f, 424f, 637f, 464f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg8, new Box(509f, 424f, 549f, 464f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg8, new Box(553f, 424f, 593f, 464f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg8, new Box(597f, 424f, 637f, 464f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg9, new Box(422f, 443f, 462f, 483f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg9, new Box(466f, 443f, 506f, 483f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg9, new Box(510f, 443f, 550f, 483f), 20f, 20f, 0.709677f),
        };

        /// <summary>The eggs in their nests as the bar shows them.</summary>
        public static readonly SheetCell[] Icons =
        {
            new SheetCell(EggtrailSmall, new Box(748f, 659f, 920f, 804f), 86f, 72.5f, 1f),
            new SheetCell(EggtrailSmall, new Box(240f, 464f, 412f, 610f), 86f, 73f, 1f),
            new SheetCell(EggtrailSmall, new Box(424f, 464f, 596f, 610f), 86f, 73f, 1f),
            new SheetCell(EggtrailSmall, new Box(608f, 464f, 780f, 610f), 86f, 73f, 1f),
            new SheetCell(EggtrailSmall, new Box(792f, 464f, 964f, 610f), 86f, 73f, 1f),
            new SheetCell(EggtrailSmall, new Box(12f, 659f, 184f, 805f), 86f, 73f, 1f),
            new SheetCell(EggtrailSmall, new Box(196f, 659f, 368f, 805f), 86f, 73f, 1f),
            new SheetCell(EggtrailSmall, new Box(380f, 659f, 552f, 805f), 86f, 73f, 1f),
            new SheetCell(EggtrailSmall, new Box(564f, 659f, 736f, 805f), 86f, 73f, 1f),
            new SheetCell(EggtrailSmall, new Box(12f, 464f, 228f, 647f), 108f, 91.5f, 1f),
        };

        public static readonly SheetCell NestBack = new SheetCell(EggtrailSmall, new Box(12f, 817f, 324f, 959f), 153.3f, 15.6f, 0.676923f);

        public static readonly SheetCell NestFront = new SheetCell(EggtrailSmall, new Box(476f, 817f, 813f, 945f), 169.3f, -26.4f, 0.676923f);

        /// <summary>A hare's foot in the sand, toes up.</summary>
        public static readonly SheetCell[] Paws =
        {
            new SheetCell(EggtrailSmall, new Box(825f, 817f, 909f, 901f), 42f, 42f, 0.666667f),
            new SheetCell(EggtrailSmall, new Box(921f, 817f, 1005f, 901f), 42f, 42f, 0.666667f),
        };

        public static readonly SheetCell Glow = new SheetCell(EggtrailSmall, new Box(336f, 817f, 464f, 945f), 64f, 64f, 1f);

        /// <summary>The soft shade a nest casts on its stone.</summary>
        public static readonly SheetCell Shade = new SheetCell(EggtrailSmall, new Box(626f, 971f, 722f, 1005f), 48f, 17f, 1f);

        public static readonly SheetCell Rays = new SheetCell(EggtrailSmall, new Box(12f, 12f, 452f, 452f), 220f, 220f, 1f);

        public static readonly SheetCell[] Blossoms =
        {
            new SheetCell(EggtrailSmall, new Box(326f, 971f, 374f, 1017f), 24f, 23f, 1f),
            new SheetCell(EggtrailSmall, new Box(567f, 971f, 614f, 1015f), 23.5f, 22f, 1f),
            new SheetCell(EggtrailSmall, new Box(446f, 971f, 494f, 1016f), 24f, 22.5f, 1f),
            new SheetCell(EggtrailSmall, new Box(506f, 971f, 555f, 1016f), 24.5f, 22.5f, 1f),
            new SheetCell(EggtrailSmall, new Box(386f, 971f, 434f, 1017f), 24f, 23f, 1f),
        };

        /// <summary>Two butterflies: left wing, right wing, body.</summary>
        public static readonly SheetCell[] Butterflies =
        {
            new SheetCell(EggtrailSmall, new Box(69f, 971f, 114f, 1042f), 44f, 38.9f, 1f),
            new SheetCell(EggtrailSmall, new Box(182f, 971f, 226f, 1041f), 0f, 37.9f, 1f),
            new SheetCell(EggtrailSmall, new Box(282f, 971f, 314f, 1031f), 16f, 35.9f, 1f),
            new SheetCell(EggtrailSmall, new Box(12f, 971f, 57f, 1042f), 44f, 38.9f, 1f),
            new SheetCell(EggtrailSmall, new Box(126f, 971f, 170f, 1041f), 0f, 37.9f, 1f),
            new SheetCell(EggtrailSmall, new Box(238f, 971f, 270f, 1031f), 16f, 35.9f, 1f),
        };

        /// <summary>The golden egg whole in its nest, as it stands on the map.</summary>
        public static readonly SheetCell GoldStanding = new SheetCell(EggtrailSmall, new Box(464f, 12f, 895f, 377f), 215.01f, 202.85f, 0.813609f);

        public static readonly SheetCell Gold = new SheetCell(EggtrailGold, new Box(4f, 4f, 454f, 652f), 224f, 388.1f, 0.423077f);

        public static readonly SheetCell GoldLow = new SheetCell(EggtrailGold, new Box(1061f, 4f, 1511f, 396f), 224f, 132.1f, 0.423077f);

        public static readonly SheetCell GoldFront = new SheetCell(EggtrailGold, new Box(4f, 656f, 454f, 995f), 224f, 79.1f, 0.423077f);

        public static readonly SheetCell GoldNestBack = new SheetCell(EggtrailGold, new Box(458f, 656f, 1117f, 942f), 331.6f, 33.8f, 0.423077f);

        public static readonly SheetCell GoldNestFront = new SheetCell(EggtrailGold, new Box(1121f, 656f, 1792f, 907f), 338.6f, -57.2f, 0.423077f);

        public static readonly SheetCell[] Wings =
        {
            new SheetCell(EggtrailGold, new Box(458f, 4f, 755f, 500f), 236.2f, 377f, 0.423077f),
            new SheetCell(EggtrailGold, new Box(759f, 4f, 1057f, 500f), 59.8f, 377f, 0.423077f),
        };

        public static readonly SheetCell[] GoldFly =
        {
            new SheetCell(EggtrailGold, new Box(4f, 1239f, 197f, 1440f), 95.4f, 118.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(929f, 999f, 1148f, 1224f), 109.4f, 127.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(464f, 999f, 697f, 1230f), 110.4f, 117.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(1367f, 999f, 1585f, 1203f), 95.4f, 94.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(201f, 1239f, 401f, 1430f), 80.4f, 99.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(701f, 999f, 925f, 1226f), 97.4f, 108.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(4f, 999f, 236f, 1235f), 111.4f, 105.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(1152f, 999f, 1363f, 1208f), 110.4f, 87.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(1589f, 999f, 1783f, 1202f), 95.4f, 82.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(240f, 999f, 460f, 1232f), 109.4f, 102.7f, 0.846154f),
        };

        /// <summary>The mill's sails, its anchor their hub.</summary>
        public static readonly SheetCell Sails = new SheetCell(EggtrailSails, new Box(4f, 4f, 379f, 379f), 187.2f, 188.7f, 1f);
    }
}
