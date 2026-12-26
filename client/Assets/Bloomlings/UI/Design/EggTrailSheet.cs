namespace Bloomlings.Client.UI.Design
{
    /// <summary>Where Egg Trail's pictures lie on their sheets (scale: the map's pixels). Written by <c>tools/egg-trail/sheets.py</c>; do not edit by hand.</summary>
    public static class EggTrailSheet
    {
        /// <summary>The Decor picture of 720 x 708 pixels.</summary>
        public const string EggtrailEgg1 = "eggtrail-egg-1";

        /// <summary>The Decor picture of 720 x 704 pixels.</summary>
        public const string EggtrailEgg2 = "eggtrail-egg-2";

        /// <summary>The Decor picture of 720 x 704 pixels.</summary>
        public const string EggtrailEgg3 = "eggtrail-egg-3";

        /// <summary>The Decor picture of 720 x 704 pixels.</summary>
        public const string EggtrailEgg4 = "eggtrail-egg-4";

        /// <summary>The Decor picture of 720 x 704 pixels.</summary>
        public const string EggtrailEgg5 = "eggtrail-egg-5";

        /// <summary>The Decor picture of 720 x 704 pixels.</summary>
        public const string EggtrailEgg6 = "eggtrail-egg-6";

        /// <summary>The Decor picture of 720 x 704 pixels.</summary>
        public const string EggtrailEgg7 = "eggtrail-egg-7";

        /// <summary>The Decor picture of 720 x 704 pixels.</summary>
        public const string EggtrailEgg8 = "eggtrail-egg-8";

        /// <summary>The Decor picture of 720 x 704 pixels.</summary>
        public const string EggtrailEgg9 = "eggtrail-egg-9";

        /// <summary>The Decor picture of 1900 x 1692 pixels.</summary>
        public const string EggtrailGold = "eggtrail-gold";

        /// <summary>The Decor picture of 1024 x 1120 pixels.</summary>
        public const string EggtrailSmall = "eggtrail-small";

        /// <summary>The Decor picture of 640 x 384 pixels.</summary>
        public const string EggtrailSails = "eggtrail-sails";

        /// <summary>Each stop's egg; its anchor the egg's middle, as of all its parts.</summary>
        public static readonly SheetCell[] Whole =
        {
            new SheetCell(EggtrailEgg1, new Box(452f, 4f, 672f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg2, new Box(452f, 4f, 672f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg3, new Box(452f, 4f, 672f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg4, new Box(452f, 4f, 672f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg5, new Box(452f, 4f, 672f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg6, new Box(452f, 4f, 672f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg7, new Box(452f, 4f, 672f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg8, new Box(452f, 4f, 672f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg9, new Box(452f, 4f, 672f, 256f), 110f, 124.9f, 0.70968f),
        };

        /// <summary>The shell under the crack, its inside showing.</summary>
        public static readonly SheetCell[] Low =
        {
            new SheetCell(EggtrailEgg1, new Box(228f, 4f, 448f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg2, new Box(228f, 4f, 448f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg3, new Box(228f, 4f, 448f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg4, new Box(228f, 4f, 448f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg5, new Box(228f, 4f, 448f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg6, new Box(228f, 4f, 448f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg7, new Box(228f, 4f, 448f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg8, new Box(228f, 4f, 448f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg9, new Box(228f, 4f, 448f, 256f), 110f, 124.9f, 0.70968f),
        };

        /// <summary>That shell's near wall alone: what rises out of the egg is drawn between the two.</summary>
        public static readonly SheetCell[] Front =
        {
            new SheetCell(EggtrailEgg1, new Box(4f, 4f, 224f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg2, new Box(4f, 4f, 224f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg3, new Box(4f, 4f, 224f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg4, new Box(4f, 4f, 224f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg5, new Box(4f, 4f, 224f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg6, new Box(4f, 4f, 224f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg7, new Box(4f, 4f, 224f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg8, new Box(4f, 4f, 224f, 256f), 110f, 124.9f, 0.70968f),
            new SheetCell(EggtrailEgg9, new Box(4f, 4f, 224f, 256f), 110f, 124.9f, 0.70968f),
        };

        /// <summary>The top lying beside the nest, its mouth toward us; its anchor the point it turns about.</summary>
        public static readonly SheetCell[] Rest =
        {
            new SheetCell(EggtrailEgg1, new Box(4f, 260f, 170f, 444f), 57.9f, 107.1f, 0.70968f),
            new SheetCell(EggtrailEgg2, new Box(4f, 260f, 170f, 442f), 57.4f, 106.1f, 0.70968f),
            new SheetCell(EggtrailEgg3, new Box(4f, 260f, 172f, 444f), 59.4f, 106.2f, 0.70968f),
            new SheetCell(EggtrailEgg4, new Box(4f, 260f, 170f, 444f), 57.4f, 106.1f, 0.70968f),
            new SheetCell(EggtrailEgg5, new Box(4f, 260f, 172f, 444f), 59.4f, 106.1f, 0.70968f),
            new SheetCell(EggtrailEgg6, new Box(4f, 260f, 170f, 442f), 57.9f, 105.8f, 0.70968f),
            new SheetCell(EggtrailEgg7, new Box(4f, 260f, 168f, 442f), 56.1f, 105.9f, 0.70968f),
            new SheetCell(EggtrailEgg8, new Box(4f, 260f, 170f, 444f), 57.8f, 106.6f, 0.70968f),
            new SheetCell(EggtrailEgg9, new Box(4f, 260f, 170f, 444f), 58.2f, 106f, 0.70968f),
        };

        /// <summary>The top in flight, ten moments of its turn an egg.</summary>
        public static readonly SheetCell[] Fly =
        {
            new SheetCell(EggtrailEgg1, new Box(174f, 260f, 290f, 386f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(294f, 260f, 410f, 386f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(414f, 260f, 530f, 386f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(534f, 260f, 650f, 386f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(4f, 448f, 120f, 574f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(124f, 448f, 240f, 574f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(244f, 448f, 360f, 574f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(364f, 448f, 480f, 574f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(484f, 448f, 600f, 574f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg1, new Box(4f, 578f, 120f, 704f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(174f, 260f, 292f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(296f, 260f, 414f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(418f, 260f, 536f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(540f, 260f, 658f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(4f, 446f, 122f, 570f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(126f, 446f, 244f, 570f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(248f, 446f, 366f, 570f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(370f, 446f, 488f, 570f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(492f, 446f, 610f, 570f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg2, new Box(4f, 574f, 122f, 698f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(176f, 260f, 294f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(298f, 260f, 416f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(420f, 260f, 538f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(542f, 260f, 660f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(4f, 448f, 122f, 572f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(126f, 448f, 244f, 572f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(248f, 448f, 366f, 572f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(370f, 448f, 488f, 572f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(492f, 448f, 610f, 572f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg3, new Box(4f, 576f, 122f, 700f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(174f, 260f, 290f, 384f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(294f, 260f, 410f, 384f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(414f, 260f, 530f, 384f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(534f, 260f, 650f, 384f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(4f, 448f, 120f, 572f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(124f, 448f, 240f, 572f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(244f, 448f, 360f, 572f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(364f, 448f, 480f, 572f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(484f, 448f, 600f, 572f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg4, new Box(4f, 576f, 120f, 700f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(176f, 260f, 292f, 384f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(296f, 260f, 412f, 384f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(416f, 260f, 532f, 384f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(536f, 260f, 652f, 384f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(4f, 448f, 120f, 572f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(124f, 448f, 240f, 572f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(244f, 448f, 360f, 572f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(364f, 448f, 480f, 572f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(484f, 448f, 600f, 572f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg5, new Box(4f, 576f, 120f, 700f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(174f, 260f, 292f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(296f, 260f, 414f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(418f, 260f, 536f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(540f, 260f, 658f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(4f, 446f, 122f, 570f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(126f, 446f, 244f, 570f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(248f, 446f, 366f, 570f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(370f, 446f, 488f, 570f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(492f, 446f, 610f, 570f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg6, new Box(4f, 574f, 122f, 698f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(172f, 260f, 288f, 384f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(292f, 260f, 408f, 384f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(412f, 260f, 528f, 384f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(532f, 260f, 648f, 384f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(4f, 446f, 120f, 570f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(124f, 446f, 240f, 570f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(244f, 446f, 360f, 570f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(364f, 446f, 480f, 570f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(484f, 446f, 600f, 570f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(4f, 574f, 120f, 698f), 53.3f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(174f, 260f, 292f, 384f), 54.7f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(296f, 260f, 414f, 384f), 54.7f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(418f, 260f, 536f, 384f), 54.7f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(540f, 260f, 658f, 384f), 54.7f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(4f, 448f, 122f, 572f), 54.7f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(126f, 448f, 244f, 572f), 54.7f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(248f, 448f, 366f, 572f), 54.7f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(370f, 448f, 488f, 572f), 54.7f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(492f, 448f, 610f, 572f), 54.7f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(4f, 576f, 122f, 700f), 54.7f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(174f, 260f, 292f, 384f), 54.9f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(296f, 260f, 414f, 384f), 54.9f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(418f, 260f, 536f, 384f), 54.9f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(540f, 260f, 658f, 384f), 54.9f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(4f, 448f, 122f, 572f), 54.9f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(126f, 448f, 244f, 572f), 54.9f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(248f, 448f, 366f, 572f), 54.9f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(370f, 448f, 488f, 572f), 54.9f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(492f, 448f, 610f, 572f), 54.9f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(4f, 576f, 122f, 700f), 54.9f, 60.7f, 1.25714f),
        };

        /// <summary>Three bits of each shell.</summary>
        public static readonly SheetCell[] Chips =
        {
            new SheetCell(EggtrailEgg1, new Box(124f, 578f, 164f, 618f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg1, new Box(168f, 578f, 208f, 618f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg1, new Box(212f, 578f, 252f, 618f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg2, new Box(126f, 574f, 166f, 614f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg2, new Box(170f, 574f, 210f, 614f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg2, new Box(214f, 574f, 254f, 614f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg3, new Box(126f, 576f, 166f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg3, new Box(170f, 576f, 210f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg3, new Box(214f, 576f, 254f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg4, new Box(124f, 576f, 164f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg4, new Box(168f, 576f, 208f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg4, new Box(212f, 576f, 252f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg5, new Box(124f, 576f, 164f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg5, new Box(168f, 576f, 208f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg5, new Box(212f, 576f, 252f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg6, new Box(126f, 574f, 166f, 614f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg6, new Box(170f, 574f, 210f, 614f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg6, new Box(214f, 574f, 254f, 614f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg7, new Box(124f, 574f, 164f, 614f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg7, new Box(168f, 574f, 208f, 614f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg7, new Box(212f, 574f, 252f, 614f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg8, new Box(126f, 576f, 166f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg8, new Box(170f, 576f, 210f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg8, new Box(214f, 576f, 254f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg9, new Box(126f, 576f, 166f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg9, new Box(170f, 576f, 210f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg9, new Box(214f, 576f, 254f, 616f), 20f, 20f, 0.70968f),
        };

        /// <summary>The eggs in their nests as the bar shows them.</summary>
        public static readonly SheetCell[] Icons =
        {
            new SheetCell(EggtrailSmall, new Box(12f, 659f, 184f, 805f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(196f, 659f, 368f, 805f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(380f, 659f, 552f, 805f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(564f, 659f, 736f, 805f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(748f, 659f, 920f, 805f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(12f, 817f, 184f, 963f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(196f, 817f, 368f, 963f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(380f, 817f, 552f, 963f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(564f, 817f, 736f, 963f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(12f, 464f, 228f, 647f), 108f, 91.5f, 1.0f),
        };

        public static readonly SheetCell NestBack = new SheetCell(EggtrailSmall, new Box(240f, 464f, 582f, 640f), 172.3f, 18.6f, 0.67692f);

        public static readonly SheetCell NestFront = new SheetCell(EggtrailSmall, new Box(594f, 464f, 936f, 640f), 172.3f, 18.6f, 0.67692f);

        /// <summary>A hare's foot in the sand, toes up.</summary>
        public static readonly SheetCell[] Paws =
        {
            new SheetCell(EggtrailSmall, new Box(888f, 817f, 972f, 901f), 42f, 42f, 0.66667f),
            new SheetCell(EggtrailSmall, new Box(12f, 975f, 96f, 1059f), 42f, 42f, 0.66667f),
        };

        public static readonly SheetCell Glow = new SheetCell(EggtrailSmall, new Box(748f, 817f, 876f, 945f), 64f, 64f, 1.0f);

        /// <summary>The soft shade a nest casts on its stone.</summary>
        public static readonly SheetCell Shade = new SheetCell(EggtrailSmall, new Box(12f, 1071f, 108f, 1105f), 48f, 17f, 1.0f);

        public static readonly SheetCell Rays = new SheetCell(EggtrailSmall, new Box(12f, 12f, 452f, 452f), 220f, 220f, 1.0f);

        public static readonly SheetCell[] Blossoms =
        {
            new SheetCell(EggtrailSmall, new Box(732f, 975f, 778f, 1019f), 23f, 22f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(790f, 975f, 836f, 1019f), 23f, 22f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(848f, 975f, 894f, 1019f), 23f, 22f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(965f, 975f, 1012f, 1018f), 23.5f, 21.5f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(906f, 975f, 953f, 1019f), 23.5f, 22f, 1.0f),
        };

        /// <summary>Two butterflies: left wing, right wing, body.</summary>
        public static readonly SheetCell[] Butterflies =
        {
            new SheetCell(EggtrailSmall, new Box(524f, 975f, 616f, 1049f), 46f, 39.9f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(628f, 975f, 720f, 1049f), 46f, 39.9f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(420f, 975f, 512f, 1049f), 46f, 39.9f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(212f, 975f, 304f, 1049f), 46f, 39.9f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(316f, 975f, 408f, 1049f), 46f, 39.9f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(108f, 975f, 200f, 1049f), 46f, 39.9f, 1.0f),
        };

        /// <summary>The golden egg whole in its nest, as it stands on the map.</summary>
        public static readonly SheetCell GoldStanding = new SheetCell(EggtrailSmall, new Box(464f, 12f, 896f, 378f), 215.49f, 202.33f, 0.81361f);

        public static readonly SheetCell Gold = new SheetCell(EggtrailGold, new Box(4f, 4f, 458f, 656f), 227f, 389.1f, 0.42308f);

        public static readonly SheetCell GoldLow = new SheetCell(EggtrailGold, new Box(920f, 4f, 1374f, 656f), 227f, 389.1f, 0.42308f);

        public static readonly SheetCell GoldFront = new SheetCell(EggtrailGold, new Box(462f, 4f, 916f, 656f), 227f, 389.1f, 0.42308f);

        public static readonly SheetCell GoldNestBack = new SheetCell(EggtrailGold, new Box(310f, 660f, 990f, 1008f), 342.6f, 36.8f, 0.42308f);

        public static readonly SheetCell GoldNestFront = new SheetCell(EggtrailGold, new Box(994f, 660f, 1674f, 1008f), 342.6f, 36.8f, 0.42308f);

        public static readonly SheetCell[] Wings =
        {
            new SheetCell(EggtrailGold, new Box(1378f, 4f, 1680f, 504f), 240.2f, 379f, 0.42308f),
            new SheetCell(EggtrailGold, new Box(4f, 660f, 306f, 1160f), 61.8f, 379f, 0.42308f),
        };

        public static readonly SheetCell[] GoldFly =
        {
            new SheetCell(EggtrailGold, new Box(4f, 1164f, 248f, 1424f), 114.4f, 128.7f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(252f, 1164f, 496f, 1424f), 114.4f, 128.7f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(500f, 1164f, 744f, 1424f), 114.4f, 128.7f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(748f, 1164f, 992f, 1424f), 114.4f, 128.7f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(996f, 1164f, 1240f, 1424f), 114.4f, 128.7f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(1244f, 1164f, 1488f, 1424f), 114.4f, 128.7f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(1492f, 1164f, 1736f, 1424f), 114.4f, 128.7f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(4f, 1428f, 248f, 1688f), 114.4f, 128.7f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(252f, 1428f, 496f, 1688f), 114.4f, 128.7f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(500f, 1428f, 744f, 1688f), 114.4f, 128.7f, 0.84615f),
        };

        /// <summary>The mill's sails, its anchor their hub.</summary>
        public static readonly SheetCell Sails = new SheetCell(EggtrailSails, new Box(4f, 4f, 379f, 379f), 187.2f, 187.7f, 1.0f);
    }
}
