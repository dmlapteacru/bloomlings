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

        /// <summary>The Decor picture of 720 x 708 pixels.</summary>
        public const string EggtrailEgg7 = "eggtrail-egg-7";

        /// <summary>The Decor picture of 720 x 704 pixels.</summary>
        public const string EggtrailEgg8 = "eggtrail-egg-8";

        /// <summary>The Decor picture of 720 x 704 pixels.</summary>
        public const string EggtrailEgg9 = "eggtrail-egg-9";

        /// <summary>The Decor picture of 1900 x 1108 pixels.</summary>
        public const string EggtrailGold = "eggtrail-gold";

        /// <summary>The Decor picture of 1024 x 1112 pixels.</summary>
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
            new SheetCell(EggtrailEgg8, new Box(4f, 260f, 170f, 442f), 57.8f, 106.2f, 0.70968f),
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
            new SheetCell(EggtrailEgg7, new Box(172f, 260f, 288f, 386f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(292f, 260f, 408f, 386f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(412f, 260f, 528f, 386f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(532f, 260f, 648f, 386f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(4f, 446f, 120f, 572f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(124f, 446f, 240f, 572f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(244f, 446f, 360f, 572f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(364f, 446f, 480f, 572f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(484f, 446f, 600f, 572f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg7, new Box(4f, 576f, 120f, 702f), 53.2f, 61.8f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(174f, 260f, 292f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(296f, 260f, 414f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(418f, 260f, 536f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(540f, 260f, 658f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(4f, 446f, 122f, 570f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(126f, 446f, 244f, 570f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(248f, 446f, 366f, 570f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(370f, 446f, 488f, 570f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(492f, 446f, 610f, 570f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg8, new Box(4f, 574f, 122f, 698f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(174f, 260f, 292f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(296f, 260f, 414f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(418f, 260f, 536f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(540f, 260f, 658f, 384f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(4f, 448f, 122f, 572f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(126f, 448f, 244f, 572f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(248f, 448f, 366f, 572f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(370f, 448f, 488f, 572f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(492f, 448f, 610f, 572f), 55f, 60.7f, 1.25714f),
            new SheetCell(EggtrailEgg9, new Box(4f, 576f, 122f, 700f), 55f, 60.7f, 1.25714f),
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
            new SheetCell(EggtrailEgg7, new Box(124f, 576f, 164f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg7, new Box(168f, 576f, 208f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg7, new Box(212f, 576f, 252f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg8, new Box(126f, 574f, 166f, 614f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg8, new Box(170f, 574f, 210f, 614f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg8, new Box(214f, 574f, 254f, 614f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg9, new Box(126f, 576f, 166f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg9, new Box(170f, 576f, 210f, 616f), 20f, 20f, 0.70968f),
            new SheetCell(EggtrailEgg9, new Box(214f, 576f, 254f, 616f), 20f, 20f, 0.70968f),
        };

        /// <summary>The eggs in their nests as the bar shows them.</summary>
        public static readonly SheetCell[] Icons =
        {
            new SheetCell(EggtrailSmall, new Box(12f, 652f, 184f, 798f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(196f, 652f, 368f, 798f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(380f, 652f, 552f, 798f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(564f, 652f, 736f, 798f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(748f, 652f, 920f, 798f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(12f, 810f, 184f, 956f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(196f, 810f, 368f, 956f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(380f, 810f, 552f, 956f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(564f, 810f, 736f, 956f), 86f, 73f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(720f, 464f, 919f, 622f), 99.5f, 79f, 1.0f),
        };

        public static readonly SheetCell NestBack = new SheetCell(EggtrailSmall, new Box(12f, 464f, 354f, 640f), 172.3f, 18.6f, 0.67692f);

        public static readonly SheetCell NestFront = new SheetCell(EggtrailSmall, new Box(366f, 464f, 708f, 640f), 172.3f, 18.6f, 0.67692f);

        /// <summary>A hare's foot in the sand, toes up.</summary>
        public static readonly SheetCell[] Paws =
        {
            new SheetCell(EggtrailSmall, new Box(888f, 810f, 972f, 894f), 42f, 42f, 0.66667f),
            new SheetCell(EggtrailSmall, new Box(12f, 968f, 96f, 1052f), 42f, 42f, 0.66667f),
        };

        public static readonly SheetCell Glow = new SheetCell(EggtrailSmall, new Box(748f, 810f, 876f, 938f), 64f, 64f, 1.0f);

        /// <summary>The soft shade a nest casts on its stone.</summary>
        public static readonly SheetCell Shade = new SheetCell(EggtrailSmall, new Box(12f, 1064f, 108f, 1098f), 48f, 17f, 1.0f);

        public static readonly SheetCell Rays = new SheetCell(EggtrailSmall, new Box(12f, 12f, 452f, 452f), 220f, 220f, 1.0f);

        public static readonly SheetCell[] Blossoms =
        {
            new SheetCell(EggtrailSmall, new Box(732f, 968f, 778f, 1012f), 23f, 22f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(790f, 968f, 836f, 1012f), 23f, 22f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(848f, 968f, 894f, 1012f), 23f, 22f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(965f, 968f, 1012f, 1011f), 23.5f, 21.5f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(906f, 968f, 953f, 1012f), 23.5f, 22f, 1.0f),
        };

        /// <summary>Two butterflies: left wing, right wing, body.</summary>
        public static readonly SheetCell[] Butterflies =
        {
            new SheetCell(EggtrailSmall, new Box(524f, 968f, 616f, 1042f), 46f, 39.9f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(628f, 968f, 720f, 1042f), 46f, 39.9f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(420f, 968f, 512f, 1042f), 46f, 39.9f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(212f, 968f, 304f, 1042f), 46f, 39.9f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(316f, 968f, 408f, 1042f), 46f, 39.9f, 1.0f),
            new SheetCell(EggtrailSmall, new Box(108f, 968f, 200f, 1042f), 46f, 39.9f, 1.0f),
        };

        /// <summary>The golden egg whole in its nest, as it stands on the map.</summary>
        public static readonly SheetCell GoldStanding = new SheetCell(EggtrailSmall, new Box(464f, 12f, 863f, 329f), 198.85f, 175.03f, 0.81361f);

        public static readonly SheetCell Gold = new SheetCell(EggtrailGold, new Box(4f, 4f, 398f, 568f), 197f, 336.6f, 0.42308f);

        public static readonly SheetCell GoldLow = new SheetCell(EggtrailGold, new Box(800f, 4f, 1194f, 568f), 197f, 336.6f, 0.42308f);

        public static readonly SheetCell GoldFront = new SheetCell(EggtrailGold, new Box(402f, 4f, 796f, 568f), 197f, 336.6f, 0.42308f);

        public static readonly SheetCell GoldNestBack = new SheetCell(EggtrailGold, new Box(4f, 572f, 592f, 874f), 296.2f, 32.3f, 0.42308f);

        public static readonly SheetCell GoldNestFront = new SheetCell(EggtrailGold, new Box(596f, 572f, 1184f, 874f), 296.2f, 32.3f, 0.42308f);

        public static readonly SheetCell[] Wings =
        {
            new SheetCell(EggtrailGold, new Box(1198f, 4f, 1460f, 436f), 208.2f, 327.7f, 0.42308f),
            new SheetCell(EggtrailGold, new Box(1464f, 4f, 1726f, 436f), 53.8f, 327.7f, 0.42308f),
        };

        public static readonly SheetCell[] GoldFly =
        {
            new SheetCell(EggtrailGold, new Box(1188f, 572f, 1398f, 798f), 98.5f, 111.9f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(1402f, 572f, 1612f, 798f), 98.5f, 111.9f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(1616f, 572f, 1826f, 798f), 98.5f, 111.9f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(4f, 878f, 214f, 1104f), 98.5f, 111.9f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(218f, 878f, 428f, 1104f), 98.5f, 111.9f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(432f, 878f, 642f, 1104f), 98.5f, 111.9f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(646f, 878f, 856f, 1104f), 98.5f, 111.9f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(860f, 878f, 1070f, 1104f), 98.5f, 111.9f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(1074f, 878f, 1284f, 1104f), 98.5f, 111.9f, 0.84615f),
            new SheetCell(EggtrailGold, new Box(1288f, 878f, 1498f, 1104f), 98.5f, 111.9f, 0.84615f),
        };

        /// <summary>The mill's sails, its anchor their hub.</summary>
        public static readonly SheetCell Sails = new SheetCell(EggtrailSails, new Box(4f, 4f, 379f, 379f), 187.2f, 176.49f, 1.0f);
    }
}
