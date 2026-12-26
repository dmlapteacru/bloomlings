namespace Bloomlings.Client.UI.Design
{
    /// <summary>Where Egg Trail's pictures lie on their sheets (scale: the map's pixels). Written by <c>tools/egg-trail/sheets.py</c>; do not edit by hand.</summary>
    public static class EggTrailSheet
    {
        /// <summary>The Decor picture of 720 x 520 pixels.</summary>
        public const string EggtrailEgg1 = "eggtrail-egg-1";

        /// <summary>The Decor picture of 720 x 520 pixels.</summary>
        public const string EggtrailEgg2 = "eggtrail-egg-2";

        /// <summary>The Decor picture of 720 x 520 pixels.</summary>
        public const string EggtrailEgg3 = "eggtrail-egg-3";

        /// <summary>The Decor picture of 720 x 520 pixels.</summary>
        public const string EggtrailEgg4 = "eggtrail-egg-4";

        /// <summary>The Decor picture of 720 x 524 pixels.</summary>
        public const string EggtrailEgg5 = "eggtrail-egg-5";

        /// <summary>The Decor picture of 720 x 520 pixels.</summary>
        public const string EggtrailEgg6 = "eggtrail-egg-6";

        /// <summary>The Decor picture of 720 x 520 pixels.</summary>
        public const string EggtrailEgg7 = "eggtrail-egg-7";

        /// <summary>The Decor picture of 720 x 520 pixels.</summary>
        public const string EggtrailEgg8 = "eggtrail-egg-8";

        /// <summary>The Decor picture of 720 x 520 pixels.</summary>
        public const string EggtrailEgg9 = "eggtrail-egg-9";

        /// <summary>The Decor picture of 1900 x 1448 pixels.</summary>
        public const string EggtrailGold = "eggtrail-gold";

        /// <summary>The Decor picture of 1024 x 1056 pixels.</summary>
        public const string EggtrailSmall = "eggtrail-small";

        /// <summary>The Decor picture of 640 x 384 pixels.</summary>
        public const string EggtrailSails = "eggtrail-sails";

        /// <summary>Each stop's egg; its anchor the egg's middle, as of all its parts.</summary>
        public static readonly SheetCell[] Whole =
        {
            new SheetCell(EggtrailEgg1, new Box(4f, 4f, 220f, 252f), 108f, 122.9f, 0.709677f),
            new SheetCell(EggtrailEgg2, new Box(4f, 4f, 220f, 252f), 108f, 122.9f, 0.709677f),
            new SheetCell(EggtrailEgg3, new Box(4f, 4f, 220f, 252f), 108f, 122.9f, 0.709677f),
            new SheetCell(EggtrailEgg4, new Box(4f, 4f, 220f, 252f), 108f, 122.9f, 0.709677f),
            new SheetCell(EggtrailEgg5, new Box(4f, 4f, 220f, 252f), 108f, 122.9f, 0.709677f),
            new SheetCell(EggtrailEgg6, new Box(4f, 4f, 220f, 252f), 108f, 122.9f, 0.709677f),
            new SheetCell(EggtrailEgg7, new Box(4f, 4f, 220f, 252f), 108f, 122.9f, 0.709677f),
            new SheetCell(EggtrailEgg8, new Box(4f, 4f, 220f, 252f), 108f, 122.9f, 0.709677f),
            new SheetCell(EggtrailEgg9, new Box(4f, 4f, 220f, 252f), 108f, 122.9f, 0.709677f),
        };

        /// <summary>The shell under the crack, its inside showing.</summary>
        public static readonly SheetCell[] Low =
        {
            new SheetCell(EggtrailEgg1, new Box(224f, 4f, 440f, 190f), 108f, 60.9f, 0.709677f),
            new SheetCell(EggtrailEgg2, new Box(224f, 4f, 440f, 192f), 108f, 62.9f, 0.709677f),
            new SheetCell(EggtrailEgg3, new Box(224f, 4f, 440f, 193f), 108f, 63.9f, 0.709677f),
            new SheetCell(EggtrailEgg4, new Box(224f, 4f, 440f, 190f), 108f, 60.9f, 0.709677f),
            new SheetCell(EggtrailEgg5, new Box(224f, 4f, 440f, 192f), 108f, 62.9f, 0.709677f),
            new SheetCell(EggtrailEgg6, new Box(224f, 4f, 440f, 190f), 108f, 60.9f, 0.709677f),
            new SheetCell(EggtrailEgg7, new Box(224f, 4f, 440f, 190f), 108f, 60.9f, 0.709677f),
            new SheetCell(EggtrailEgg8, new Box(224f, 4f, 440f, 192f), 108f, 62.9f, 0.709677f),
            new SheetCell(EggtrailEgg9, new Box(224f, 4f, 440f, 190f), 108f, 60.9f, 0.709677f),
        };

        /// <summary>That shell's near wall alone: what rises out of the egg is drawn between the two.</summary>
        public static readonly SheetCell[] Front =
        {
            new SheetCell(EggtrailEgg1, new Box(4f, 256f, 220f, 418f), 108f, 36.9f, 0.709677f),
            new SheetCell(EggtrailEgg2, new Box(4f, 256f, 220f, 417f), 108f, 35.9f, 0.709677f),
            new SheetCell(EggtrailEgg3, new Box(4f, 256f, 220f, 415f), 108f, 33.9f, 0.709677f),
            new SheetCell(EggtrailEgg4, new Box(4f, 256f, 220f, 415f), 108f, 33.9f, 0.709677f),
            new SheetCell(EggtrailEgg5, new Box(4f, 256f, 220f, 419f), 108f, 37.9f, 0.709677f),
            new SheetCell(EggtrailEgg6, new Box(4f, 256f, 220f, 417f), 108f, 35.9f, 0.709677f),
            new SheetCell(EggtrailEgg7, new Box(4f, 256f, 220f, 417f), 108f, 35.9f, 0.709677f),
            new SheetCell(EggtrailEgg8, new Box(4f, 256f, 220f, 417f), 108f, 35.9f, 0.709677f),
            new SheetCell(EggtrailEgg9, new Box(4f, 256f, 220f, 417f), 108f, 35.9f, 0.709677f),
        };

        /// <summary>The top lying beside the nest, its mouth toward us; its anchor the point it turns about.</summary>
        public static readonly SheetCell[] Rest =
        {
            new SheetCell(EggtrailEgg1, new Box(444f, 4f, 606f, 184f), 55.9f, 105.1f, 0.709677f),
            new SheetCell(EggtrailEgg2, new Box(444f, 4f, 606f, 182f), 55.4f, 104.1f, 0.709677f),
            new SheetCell(EggtrailEgg3, new Box(444f, 4f, 608f, 184f), 57.4f, 104.2f, 0.709677f),
            new SheetCell(EggtrailEgg4, new Box(444f, 4f, 606f, 184f), 55.4f, 104.1f, 0.709677f),
            new SheetCell(EggtrailEgg5, new Box(444f, 4f, 608f, 184f), 57.4f, 104.1f, 0.709677f),
            new SheetCell(EggtrailEgg6, new Box(444f, 4f, 606f, 182f), 55.9f, 103.8f, 0.709677f),
            new SheetCell(EggtrailEgg7, new Box(444f, 4f, 604f, 182f), 54.1f, 103.9f, 0.709677f),
            new SheetCell(EggtrailEgg8, new Box(444f, 4f, 606f, 184f), 55.8f, 104.6f, 0.709677f),
            new SheetCell(EggtrailEgg9, new Box(444f, 4f, 606f, 184f), 56.2f, 104f, 0.709677f),
        };

        /// <summary>The top in flight, ten moments of its turn an egg.</summary>
        public static readonly SheetCell[] Fly =
        {
            new SheetCell(EggtrailEgg1, new Box(398f, 422f, 503f, 496f), 51.2f, 28.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(291f, 422f, 394f, 498f), 44.2f, 28.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(190f, 422f, 287f, 504f), 36.2f, 28.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(95f, 422f, 186f, 510f), 31.2f, 29.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(4f, 422f, 91f, 514f), 31.2f, 30.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(584f, 256f, 667f, 354f), 30.2f, 35.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(403f, 256f, 484f, 358f), 29.2f, 41.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(316f, 256f, 399f, 361f), 29.2f, 48.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(224f, 256f, 312f, 362f), 30.2f, 55.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(488f, 256f, 580f, 358f), 32.2f, 59.8f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(399f, 421f, 504f, 495f), 53f, 28.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(292f, 421f, 395f, 497f), 45f, 28.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(190f, 421f, 288f, 503f), 37f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(94f, 421f, 186f, 509f), 32f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(4f, 421f, 90f, 513f), 30f, 30.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(582f, 256f, 664f, 353f), 29f, 35.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(402f, 256f, 483f, 358f), 29f, 41.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(224f, 256f, 307f, 360f), 29f, 48.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(311f, 256f, 398f, 360f), 30f, 54.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(487f, 256f, 578f, 357f), 31f, 58.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(404f, 419f, 510f, 493f), 53f, 28.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(296f, 419f, 400f, 495f), 46f, 28.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(193f, 419f, 292f, 501f), 38f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(96f, 419f, 189f, 509f), 33f, 31.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(4f, 419f, 92f, 513f), 32f, 32.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(584f, 256f, 667f, 354f), 30f, 36.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(403f, 256f, 484f, 359f), 29f, 42.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(224f, 256f, 307f, 362f), 29f, 50.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(311f, 256f, 399f, 361f), 31f, 55.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(488f, 256f, 580f, 358f), 32f, 58.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(401f, 419f, 505f, 493f), 51.3f, 28.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(294f, 419f, 397f, 496f), 44.3f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(191f, 419f, 290f, 501f), 38.3f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(94f, 419f, 187f, 507f), 33.3f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(4f, 419f, 90f, 513f), 30.3f, 32.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(584f, 256f, 666f, 354f), 29.3f, 36.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(404f, 256f, 485f, 359f), 29.3f, 42.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(316f, 256f, 400f, 360f), 30.3f, 48.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(224f, 256f, 312f, 361f), 30.3f, 54.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(489f, 256f, 580f, 358f), 31.3f, 58.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(405f, 423f, 509f, 497f), 51.3f, 28.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(296f, 423f, 401f, 500f), 46.3f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(192f, 423f, 292f, 505f), 39.3f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(96f, 423f, 188f, 512f), 32.3f, 30.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(4f, 423f, 92f, 517f), 31.3f, 32.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(584f, 256f, 666f, 353f), 29.3f, 35.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(403f, 256f, 484f, 358f), 29.3f, 41.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(224f, 256f, 307f, 361f), 29.3f, 48.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(311f, 256f, 399f, 361f), 30.3f, 54.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(488f, 256f, 580f, 358f), 32.3f, 58.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(401f, 421f, 506f, 495f), 53f, 28.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(294f, 421f, 397f, 497f), 45f, 28.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(191f, 421f, 290f, 503f), 38f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(95f, 421f, 187f, 509f), 32f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(4f, 421f, 91f, 514f), 31f, 31.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(583f, 256f, 666f, 352f), 30f, 34.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(402f, 256f, 483f, 357f), 29f, 40.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(224f, 256f, 307f, 360f), 29f, 48.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(311f, 256f, 398f, 360f), 30f, 54.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(487f, 256f, 579f, 357f), 32f, 58.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(400f, 421f, 504f, 495f), 51.3f, 28.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(294f, 421f, 396f, 498f), 43.3f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(191f, 421f, 290f, 503f), 38.3f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(94f, 421f, 187f, 509f), 33.3f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(4f, 421f, 90f, 514f), 30.3f, 31.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(584f, 256f, 666f, 354f), 29.3f, 36.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(404f, 256f, 485f, 358f), 29.3f, 41.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(224f, 256f, 308f, 360f), 30.3f, 48.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(312f, 256f, 400f, 360f), 30.3f, 54.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(489f, 256f, 580f, 357f), 31.3f, 58.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(402f, 421f, 507f, 495f), 52.7f, 28.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(295f, 421f, 398f, 498f), 44.7f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(192f, 421f, 291f, 503f), 37.7f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(95f, 421f, 188f, 509f), 32.7f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(4f, 421f, 91f, 513f), 30.7f, 30.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(585f, 256f, 668f, 353f), 29.7f, 35.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(403f, 256f, 485f, 358f), 29.7f, 41.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(315f, 256f, 399f, 359f), 29.7f, 47.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(224f, 256f, 311f, 360f), 29.7f, 54.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(489f, 256f, 581f, 357f), 31.7f, 58.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(404f, 421f, 509f, 495f), 52.9f, 28.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(296f, 421f, 400f, 497f), 45.9f, 28.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(193f, 421f, 292f, 503f), 37.9f, 29.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(96f, 421f, 189f, 511f), 32.9f, 31.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(4f, 421f, 92f, 515f), 31.9f, 32.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(585f, 256f, 668f, 353f), 29.9f, 35.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(404f, 256f, 485f, 359f), 28.9f, 42.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(224f, 256f, 308f, 360f), 29.9f, 48.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(312f, 256f, 400f, 360f), 30.9f, 54.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(489f, 256f, 581f, 358f), 31.9f, 58.7f, 1.25714f),
        };

        /// <summary>Three bits of each shell.</summary>
        public static readonly SheetCell[] Chips =
        {
            new SheetCell(EggtrailEgg1, new Box(507f, 422f, 547f, 462f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg1, new Box(551f, 422f, 591f, 462f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg1, new Box(595f, 422f, 635f, 462f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg2, new Box(508f, 421f, 548f, 461f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg2, new Box(552f, 421f, 592f, 461f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg2, new Box(596f, 421f, 636f, 461f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg3, new Box(514f, 419f, 554f, 459f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg3, new Box(558f, 419f, 598f, 459f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg3, new Box(602f, 419f, 642f, 459f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg4, new Box(509f, 419f, 549f, 459f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg4, new Box(553f, 419f, 593f, 459f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg4, new Box(597f, 419f, 637f, 459f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg5, new Box(513f, 423f, 553f, 463f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg5, new Box(557f, 423f, 597f, 463f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg5, new Box(601f, 423f, 641f, 463f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg6, new Box(510f, 421f, 550f, 461f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg6, new Box(554f, 421f, 594f, 461f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg6, new Box(598f, 421f, 638f, 461f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg7, new Box(508f, 421f, 548f, 461f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg7, new Box(552f, 421f, 592f, 461f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg7, new Box(596f, 421f, 636f, 461f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg8, new Box(511f, 421f, 551f, 461f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg8, new Box(555f, 421f, 595f, 461f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg8, new Box(599f, 421f, 639f, 461f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg9, new Box(513f, 421f, 553f, 461f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg9, new Box(557f, 421f, 597f, 461f), 20f, 20f, 0.709677f),
            new SheetCell(EggtrailEgg9, new Box(601f, 421f, 641f, 461f), 20f, 20f, 0.709677f),
        };

        /// <summary>The eggs in their nests as the bar shows them.</summary>
        public static readonly SheetCell[] Icons =
        {
            new SheetCell(EggtrailSmall, new Box(240f, 464f, 412f, 610f), 86f, 73f, 1f),
            new SheetCell(EggtrailSmall, new Box(424f, 464f, 596f, 610f), 86f, 73f, 1f),
            new SheetCell(EggtrailSmall, new Box(608f, 464f, 780f, 610f), 86f, 73f, 1f),
            new SheetCell(EggtrailSmall, new Box(792f, 464f, 964f, 610f), 86f, 73f, 1f),
            new SheetCell(EggtrailSmall, new Box(12f, 659f, 184f, 805f), 86f, 73f, 1f),
            new SheetCell(EggtrailSmall, new Box(196f, 659f, 368f, 805f), 86f, 73f, 1f),
            new SheetCell(EggtrailSmall, new Box(380f, 659f, 552f, 805f), 86f, 73f, 1f),
            new SheetCell(EggtrailSmall, new Box(564f, 659f, 736f, 805f), 86f, 73f, 1f),
            new SheetCell(EggtrailSmall, new Box(748f, 659f, 920f, 805f), 86f, 73f, 1f),
            new SheetCell(EggtrailSmall, new Box(12f, 464f, 228f, 647f), 108f, 91.5f, 1f),
        };

        public static readonly SheetCell NestBack = new SheetCell(EggtrailSmall, new Box(12f, 817f, 325f, 960f), 153.3f, 16.6f, 0.676923f);

        public static readonly SheetCell NestFront = new SheetCell(EggtrailSmall, new Box(477f, 817f, 815f, 945f), 170.3f, -27.4f, 0.676923f);

        /// <summary>A hare's foot in the sand, toes up.</summary>
        public static readonly SheetCell[] Paws =
        {
            new SheetCell(EggtrailSmall, new Box(827f, 817f, 911f, 901f), 42f, 42f, 0.666667f),
            new SheetCell(EggtrailSmall, new Box(923f, 817f, 1007f, 901f), 42f, 42f, 0.666667f),
        };

        public static readonly SheetCell Glow = new SheetCell(EggtrailSmall, new Box(337f, 817f, 465f, 945f), 64f, 64f, 1f);

        /// <summary>The soft shade a nest casts on its stone.</summary>
        public static readonly SheetCell Shade = new SheetCell(EggtrailSmall, new Box(624f, 972f, 720f, 1006f), 48f, 17f, 1f);

        public static readonly SheetCell Rays = new SheetCell(EggtrailSmall, new Box(12f, 12f, 452f, 452f), 220f, 220f, 1f);

        public static readonly SheetCell[] Blossoms =
        {
            new SheetCell(EggtrailSmall, new Box(332f, 972f, 378f, 1016f), 23f, 22f, 1f),
            new SheetCell(EggtrailSmall, new Box(390f, 972f, 436f, 1016f), 23f, 22f, 1f),
            new SheetCell(EggtrailSmall, new Box(448f, 972f, 494f, 1016f), 23f, 22f, 1f),
            new SheetCell(EggtrailSmall, new Box(565f, 972f, 612f, 1015f), 23.5f, 21.5f, 1f),
            new SheetCell(EggtrailSmall, new Box(506f, 972f, 553f, 1016f), 23.5f, 22f, 1f),
        };

        /// <summary>Two butterflies: left wing, right wing, body.</summary>
        public static readonly SheetCell[] Butterflies =
        {
            new SheetCell(EggtrailSmall, new Box(126f, 972f, 171f, 1042f), 44f, 37.9f, 1f),
            new SheetCell(EggtrailSmall, new Box(183f, 972f, 228f, 1042f), 1f, 37.9f, 1f),
            new SheetCell(EggtrailSmall, new Box(286f, 972f, 320f, 1033f), 17f, 35.9f, 1f),
            new SheetCell(EggtrailSmall, new Box(12f, 972f, 57f, 1042f), 44f, 37.9f, 1f),
            new SheetCell(EggtrailSmall, new Box(69f, 972f, 114f, 1042f), 1f, 37.9f, 1f),
            new SheetCell(EggtrailSmall, new Box(240f, 972f, 274f, 1033f), 17f, 35.9f, 1f),
        };

        /// <summary>The golden egg whole in its nest, as it stands on the map.</summary>
        public static readonly SheetCell GoldStanding = new SheetCell(EggtrailSmall, new Box(464f, 12f, 896f, 378f), 215.49f, 202.33f, 0.813609f);

        public static readonly SheetCell Gold = new SheetCell(EggtrailGold, new Box(4f, 4f, 454f, 652f), 225f, 387.1f, 0.423077f);

        public static readonly SheetCell GoldLow = new SheetCell(EggtrailGold, new Box(1062f, 4f, 1512f, 398f), 225f, 133.1f, 0.423077f);

        public static readonly SheetCell GoldFront = new SheetCell(EggtrailGold, new Box(4f, 656f, 454f, 995f), 225f, 78.1f, 0.423077f);

        public static readonly SheetCell GoldNestBack = new SheetCell(EggtrailGold, new Box(458f, 656f, 1118f, 943f), 330.6f, 34.8f, 0.423077f);

        public static readonly SheetCell GoldNestFront = new SheetCell(EggtrailGold, new Box(1122f, 656f, 1798f, 908f), 340.6f, -57.2f, 0.423077f);

        public static readonly SheetCell[] Wings =
        {
            new SheetCell(EggtrailGold, new Box(458f, 4f, 756f, 500f), 238.2f, 377f, 0.423077f),
            new SheetCell(EggtrailGold, new Box(760f, 4f, 1058f, 500f), 59.8f, 377f, 0.423077f),
        };

        public static readonly SheetCell[] GoldFly =
        {
            new SheetCell(EggtrailGold, new Box(4f, 1239f, 196f, 1441f), 95.4f, 118.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(933f, 999f, 1152f, 1223f), 110.4f, 126.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(466f, 999f, 699f, 1229f), 110.4f, 117.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(1371f, 999f, 1589f, 1205f), 94.4f, 95.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(200f, 1239f, 398f, 1430f), 79.4f, 98.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(703f, 999f, 929f, 1226f), 98.4f, 109.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(4f, 999f, 237f, 1235f), 112.4f, 106.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(1156f, 999f, 1367f, 1210f), 110.4f, 88.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(1593f, 999f, 1786f, 1202f), 94.4f, 82.7f, 0.846154f),
            new SheetCell(EggtrailGold, new Box(241f, 999f, 462f, 1230f), 109.4f, 101.7f, 0.846154f),
        };

        /// <summary>The mill's sails, its anchor their hub.</summary>
        public static readonly SheetCell Sails = new SheetCell(EggtrailSails, new Box(4f, 4f, 379f, 379f), 187.2f, 187.7f, 1f);
    }
}
