using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A text style of the board (contracts/design-tokens.md, "Type"). Sizes are reference units (1080-wide).</summary>
    public sealed record TypeStyle(string Name, float Size, bool Bold, bool Upper, float Outline, float Min);

    /// <summary>A soft motion of the board (contracts/design-tokens.md, "Motion").</summary>
    public sealed record MotionToken(string Name, float Seconds, float Scale);

    /// <summary>The backdrop colors of one level band's theme (research R8).</summary>
    public sealed record BackdropColors(Rgba SkyTop, Rgba SkyBottom, Rgba HillFar, Rgba HillNear, Rgba Bush, Rgba Blossom, Rgba Ruin);

    /// <summary>
    /// The named values of the design board's visual language (FR-005, research R6), implemented once for the Unity
    /// client and the full playtest. The values are sampled from <c>specs/002-ux-design-board/ux-design-board.webp</c>
    /// and documented in <c>contracts/design-tokens.md</c>; screens use these names, never literal colors or sizes.
    /// Spec 005 adds the reference look's materials (wood, stone, parchment, cream, lotus, lawn, ivy) from
    /// <c>specs/005-reference-look/contracts/look.md</c> §1.2. Engine-free.
    /// </summary>
    public static class DesignTokens
    {
        /// <summary>The reference screen width: sizes are in pixels of a 1080-px-wide portrait screen.</summary>
        public const float ReferenceWidth = 1080f;

        /// <summary>Pixels per reference unit for a screen, capped so tablets do not blow the UI up.</summary>
        public static float ScaleFor(float width, float height) => Math.Min(width / ReferenceWidth, height / 1700f);

        public static class Colors
        {
            public static readonly Rgba SurfacePanel = Rgba.FromHex("#FFF9EE");
            public static readonly Rgba SurfacePanelEdge = Rgba.FromHex("#E8DCC4");
            public static readonly Rgba SurfaceSunk = Rgba.FromHex("#F1E8D6");
            public static readonly Rgba SurfaceRowHighlight = Rgba.FromHex("#DDF2CF");
            public static readonly Rgba SurfaceScrim = Rgba.FromHex("#2A1708").WithAlpha(0.5f);
            public static readonly Rgba TextPrimary = Rgba.FromHex("#2E3440");
            public static readonly Rgba TextSecondary = Rgba.FromHex("#6B7280");
            public static readonly Rgba TextOnColor = Rgba.FromHex("#FFFFFF");
            public static readonly Rgba TextOutline = Rgba.FromHex("#2E3440").WithAlpha(0.35f);
            public static readonly Rgba ButtonPrimary = Rgba.FromHex("#62B83A");
            public static readonly Rgba ButtonPrimaryTop = Rgba.FromHex("#ADE162");
            public static readonly Rgba ButtonPrimaryEdge = Rgba.FromHex("#378F24");
            public static readonly Rgba ButtonSecondary = Rgba.FromHex("#F4EAD5");
            public static readonly Rgba ButtonSecondaryEdge = Rgba.FromHex("#D9C9A6");
            public static readonly Rgba ButtonIcon = Rgba.FromHex("#FFFFFF");
            public static readonly Rgba ButtonIconEdge = Rgba.FromHex("#C9CED8");
            public static readonly Rgba ButtonIconGlyph = Rgba.FromHex("#3A4050");
            public static readonly Rgba ButtonDark = Rgba.FromHex("#3A4050");
            public static readonly Rgba PillLevel = Rgba.FromHex("#8FC6F0");
            public static readonly Rgba PillLevelEdge = Rgba.FromHex("#5E9FD3");
            public static readonly Rgba PillLevelSuperHard = Rgba.FromHex("#B59AF0");
            public static readonly Rgba PillPetals = Rgba.FromHex("#FFFFFF").WithAlpha(0.88f);
            public static readonly Rgba PillPetalsEdge = Rgba.FromHex("#E3DCEF");
            public static readonly Rgba BadgeHard = Rgba.FromHex("#E5484D");
            public static readonly Rgba BadgeSuperHard = Rgba.FromHex("#8E4FD8");
            public static readonly Rgba BadgeCount = Rgba.FromHex("#2F3A4A");
            public static readonly Rgba AccentPlus = Rgba.FromHex("#5DBB46");
            public static readonly Rgba PetalFill = Rgba.FromHex("#F58DB8");
            public static readonly Rgba PetalCenter = Rgba.FromHex("#FFD35C");
            public static readonly Rgba PetalEdge = Rgba.FromHex("#D8639A");
            public static readonly Rgba StateDanger = Rgba.FromHex("#E5484D");
            public static readonly Rgba StateLock = Rgba.FromHex("#8C8F99");
            public static readonly Rgba StateLockBg = Rgba.FromHex("#C4C7CF");
            public static readonly Rgba StateStuck = Rgba.FromHex("#9AA0AA");
            public static readonly Rgba StateLink = Rgba.FromHex("#6CC4B8");
            public static readonly Rgba StateLink2 = Rgba.FromHex("#6FB6E8");
            public static readonly Rgba StateLink3 = Rgba.FromHex("#E67FB0");
            public static readonly Rgba MedalGold = Rgba.FromHex("#F5C542");
            public static readonly Rgba MedalSilver = Rgba.FromHex("#C9D1DC");
            public static readonly Rgba MedalBronze = Rgba.FromHex("#DA9A62");
            public static readonly Rgba BoosterExtraSlot = Rgba.FromHex("#4CAF50");
            public static readonly Rgba BoosterShuffle = Rgba.FromHex("#5B6CE0");
            public static readonly Rgba BoosterReturn = Rgba.FromHex("#3A8EDB");
            public static readonly Rgba BoosterBloomBurst = Rgba.FromHex("#F2622E");
            public static readonly Rgba BackdropSkyTop = Rgba.FromHex("#BFE3F8");
            public static readonly Rgba BackdropSkyBottom = Rgba.FromHex("#EAF6F2");
            public static readonly Rgba BackdropHillFar = Rgba.FromHex("#CFE6C0");
            public static readonly Rgba BackdropHillNear = Rgba.FromHex("#A9D68C");
            public static readonly Rgba BackdropBush = Rgba.FromHex("#86C470");
            public static readonly Rgba BackdropBlossom = Rgba.FromHex("#F9B8D0");
            public static readonly Rgba BackdropRuin = Rgba.FromHex("#DCD6E8");
            public static readonly Rgba WordmarkFill = Rgba.FromHex("#7CCB52");
            public static readonly Rgba WordmarkOutline = Rgba.FromHex("#2F7A2A");
            public static readonly Rgba TileGround = Rgba.FromHex("#EFE6D2");
            public static readonly Rgba TileStone = Rgba.FromHex("#A3A6AE");
            public static readonly Rgba TileStoneEdge = Rgba.FromHex("#7D818B");
            public static readonly Rgba TileMystery = Rgba.FromHex("#B8AFCB");
            public static readonly Rgba PodMystery = Rgba.FromHex("#F7D6E6");
            public static readonly Rgba PodMysteryMark = Rgba.FromHex("#C0508A");
            public static readonly Rgba SpecialGate = Rgba.FromHex("#6E9A5B");
            public static readonly Rgba SpecialFountain = Rgba.FromHex("#8FB4D6");
            public static readonly Rgba SpecialChest = Rgba.FromHex("#C08A57");
            public static readonly Rgba SpecialStatue = Rgba.FromHex("#A7A9BA");
            public static readonly Rgba SpecialBridge = Rgba.FromHex("#A57C58");
            public static readonly Rgba RewardBasket = Rgba.FromHex("#B87B4B");

            // ---- The Garden look (spec 003 contracts/garden-tokens.md) ----
            public static readonly Rgba GardenPlateTop = Rgba.FromHex("#FCF5E4");
            public static readonly Rgba GardenPlateBottom = Rgba.FromHex("#EBDDBE");
            public static readonly Rgba GardenPlateDepth = Rgba.FromHex("#A88A5C");
            public static readonly Rgba GardenOutline = Rgba.FromHex("#8C6B45");
            public static readonly Rgba GardenWood = Rgba.FromHex("#8C6B45");
            public static readonly Rgba GardenWoodDepth = Rgba.FromHex("#A88A5C");
            public static readonly Rgba GardenPaperTop = Rgba.FromHex("#FFF9EC");
            public static readonly Rgba GardenPaperBottom = Rgba.FromHex("#F6EBD3");
            public static readonly Rgba GardenWell = Rgba.FromHex("#E6D6B3");
            public static readonly Rgba GardenWellEdge = Rgba.FromHex("#B39668");
            public static readonly Rgba GardenTabSunk = Rgba.FromHex("#E9D9B7");
            public static readonly Rgba GardenBadge = Rgba.FromHex("#3B2A1A");
            public static readonly Rgba GardenBadgeRing = Rgba.FromHex("#FBF3E1");
            public static readonly Rgba GardenShadow = Rgba.FromHex("#3C2814");

            /// <summary>
            /// Slingshot+'s volumes' light (the owner's request of 2026-12-15, measured from the owner's reference): the sky an
            /// up-facing surface takes a little of, the warm soft shadows on the table and under things resting on others, the
            /// grey stones' warm lit side and cool shade, the porcelain's lilac shade, and a broken glass's three pastels.
            /// </summary>
            public static readonly Rgba MinigameSky = Rgba.FromHex("#D6E4FF");
            public static readonly Rgba MinigameShadow = Rgba.FromHex("#6E3410");
            public static readonly Rgba MinigameStoneWarm = Rgba.FromHex("#E8D2B0");
            public static readonly Rgba MinigameStoneCool = Rgba.FromHex("#5A6A9A");
            public static readonly Rgba MinigamePorcelainCool = Rgba.FromHex("#8A7EB4");
            public static readonly Rgba MinigameShardBlue = Rgba.FromHex("#8FD0FF");
            public static readonly Rgba MinigameShardLilac = Rgba.FromHex("#C8A8FF");
            public static readonly Rgba MinigameShardPink = Rgba.FromHex("#FF9AD8");

            /// <summary>The dusk over Slingshot+'s table while the next one's target hangs before it (the owner's word of 2026-12-23, <see cref="SlingshotPassage"/>): <c>minigame.slingshot.veil</c>.</summary>
            public static readonly Rgba SlingshotVeil = Rgba.FromHex("#111A42");

            /// <summary>
            /// Sprig's Garden's gems, one hue a tetromino (the owner's mockup of 2026-12-15: the L pink, the T blue, the O
            /// yellow, the S purple), the crystals of <c>garden-gems.png</c> cut in them (<c>tools/sprig-garden/gem_sheet.py</c>; run it
            /// again after a change): <c>minigame.garden.gem.*</c>.
            /// </summary>
            public static readonly Rgba GardenGemI = Rgba.FromHex("#3FD3E8");
            public static readonly Rgba GardenGemO = Rgba.FromHex("#FFC21F");
            public static readonly Rgba GardenGemT = Rgba.FromHex("#2F8BF2");
            public static readonly Rgba GardenGemL = Rgba.FromHex("#F25BB8");
            public static readonly Rgba GardenGemJ = Rgba.FromHex("#FF8A2B");
            public static readonly Rgba GardenGemS = Rgba.FromHex("#9B5BEA");
            public static readonly Rgba GardenGemZ = Rgba.FromHex("#4CC94A");

            /// <summary>
            /// The words of a mini-game's chest opening (the owner's word of 2026-12-23, <see cref="ChestOpening"/>): the sign's cream letters,
            /// the warm feet of "Tap to open" and of a reward's count, and the brown round them all: <c>minigame.chest.*</c>.
            /// </summary>
            public static readonly Rgba ChestTitleTop = Rgba.FromHex("#FFFCF0");
            public static readonly Rgba ChestTitleBottom = Rgba.FromHex("#FFE8BE");
            public static readonly Rgba ChestWordsBottom = Rgba.FromHex("#FFF6D6");
            public static readonly Rgba ChestCountBottom = Rgba.FromHex("#FFEEC8");
            public static readonly Rgba ChestOutline = Rgba.FromHex("#5C2C10");

            /// <summary>
            /// The passage between Sprig's gardens (the owner's word of 2026-12-23, <see cref="SprigGardenPassage"/>): the shapes to find
            /// carved in the sign's plank (the shade in the hollow, its cream floor, the light on its lower edge), and the plain earth while its
            /// pictures are missing: <c>minigame.garden.carve*</c>, <c>minigame.garden.earth</c>.
            /// </summary>
            public static readonly Rgba GardenCarveDeep = Rgba.FromHex("#5C260D");
            public static readonly Rgba GardenCarve = Rgba.FromHex("#FFE9C6");
            public static readonly Rgba GardenCarveLight = Rgba.FromHex("#FFC778");
            public static readonly Rgba GardenEarth = Rgba.FromHex("#CC6B2E");

            /// <summary>
            /// The passage between Droplet Drop's milestones (the owner's word of 2026-12-23, <see cref="DropletPassage"/>): what the misted
            /// glass darkens to at the page's edges and its plain colour while its picture is missing; the shade things throw on it; the gold
            /// of the rewards' light; in the clear window its light, the garden's deeper tone at its edge and its rim's shaded side:
            /// <c>minigame.droplet.*</c>.
            /// </summary>
            public static readonly Rgba DropletMistEdge = Rgba.FromHex("#A3C2CC");
            public static readonly Rgba DropletMist = Rgba.FromHex("#BFE9E4");
            public static readonly Rgba DropletShade = Rgba.FromHex("#05293A");
            public static readonly Rgba DropletGlow = Rgba.FromHex("#FFF2B3");
            public static readonly Rgba DropletLight = Rgba.FromHex("#FFFCE6");
            public static readonly Rgba DropletClear = Rgba.FromHex("#B3F5FF");
            public static readonly Rgba DropletRim = Rgba.FromHex("#CCEBF7");

            /// <summary>
            /// Bloom's Nectar's places (the owner's mockup of 2026-12-16, as Wordle's): green, the ingredient in its place;
            /// yellow, in the recipe elsewhere; grey, not in it; the empty place's cream well, and the jar's pink glow:
            /// <c>minigame.nectar.*</c>.
            /// </summary>
            public static readonly Rgba NectarRight = Rgba.FromHex("#6CC93A");
            public static readonly Rgba NectarElsewhere = Rgba.FromHex("#FFC928");
            public static readonly Rgba NectarAbsent = Rgba.FromHex("#C8C2BA");
            public static readonly Rgba NectarWell = Rgba.FromHex("#F2DEC2");
            public static readonly Rgba NectarGlow = Rgba.FromHex("#FF8ED4");

            /// <summary>
            /// The passage between the recipes (the owner's word of 2026-12-23, <see cref="BloomNectarPassage"/>): the dark line round the
            /// sign's title on its berry ribbon, "Next reward" on its cream, and the plain nectar while its picture is missing:
            /// <c>minigame.nectar.sign_ink</c>, <c>.sign_words</c>, <c>.flood</c>.
            /// </summary>
            public static readonly Rgba NectarSignInk = Rgba.FromHex("#3A145C");
            public static readonly Rgba NectarSignWords = Rgba.FromHex("#66300E");
            public static readonly Rgba NectarFlood = Rgba.FromHex("#F0468E");

            /// <summary>
            /// Rooftop Romance (the owner's scene of 2026-12-18): the plum round the scene on a wider screen (his demo's), the logo's
            /// second line pink (lighter at the top) and its deep wine outline, the hearts' glossy red and its deep line, and the
            /// pointing hand's circle where the next piece goes (its navy edge, blue ring and the face's soft shade; the owner's
            /// example of 2026-12-18), and a chest's tooltip's cream face and blue letters (in the ring's blue line; the owner's
            /// screenshot of that day): <c>minigame.rooftop.*</c>.
            /// </summary>
            public static readonly Rgba RooftopBackdrop = Rgba.FromHex("#201530");
            public static readonly Rgba RooftopLogoPinkTop = Rgba.FromHex("#FFD6E8");
            public static readonly Rgba RooftopLogoPink = Rgba.FromHex("#FF4F93");
            public static readonly Rgba RooftopLogoOutline = Rgba.FromHex("#55102E");
            public static readonly Rgba RooftopHeart = Rgba.FromHex("#F23A5E");
            public static readonly Rgba RooftopHeartTop = Rgba.FromHex("#FF8FA6");
            public static readonly Rgba RooftopHeartDeep = Rgba.FromHex("#8E1230");
            public static readonly Rgba RooftopMarkerEdge = Rgba.FromHex("#1C2B5E");
            public static readonly Rgba RooftopMarkerRing = Rgba.FromHex("#3D9BEB");
            public static readonly Rgba RooftopMarkerShade = Rgba.FromHex("#D5E1F0");
            public static readonly Rgba RooftopTipFace = Rgba.FromHex("#FFF5DE");
            public static readonly Rgba RooftopTipInk = Rgba.FromHex("#2E7DD1");

            /// <summary>Rooftop Romance's finale: the black it fades through and darkens the chest's background with (60 %).</summary>
            public static readonly Rgba RooftopFinaleBlack = Rgba.FromHex("#0A0508");

            /// <summary>
            /// Earth Day (the owner's park of 2026-12-20): the deep green round the scene on a wider screen (his demo's page), the
            /// logo's first word in leaf green and its second in sky blue (lighter at their tops) in a deep forest outline, the shovels'
            /// spent price in warm wood tones, the pointing hand's circle (a forest edge, a leaf green ring, a soft green shade), a
            /// chest's tooltip's pale face and green letters, the finale's black, the hint ring's cream line in its orange glow
            /// (his Preview.html's), and the paper round his sketch: <c>minigame.earthday.*</c>.
            /// </summary>
            public static readonly Rgba EarthDayBackdrop = Rgba.FromHex("#0C2825");
            public static readonly Rgba EarthDayLogoGreenTop = Rgba.FromHex("#E2FAA8");
            public static readonly Rgba EarthDayLogoGreen = Rgba.FromHex("#62BE2C");
            public static readonly Rgba EarthDayLogoBlueTop = Rgba.FromHex("#D2F1FF");
            public static readonly Rgba EarthDayLogoBlue = Rgba.FromHex("#2F9DE2");
            public static readonly Rgba EarthDayLogoOutline = Rgba.FromHex("#173021");
            public static readonly Rgba EarthDayShovel = Rgba.FromHex("#D8963A");
            public static readonly Rgba EarthDayShovelTop = Rgba.FromHex("#FFE3A6");
            public static readonly Rgba EarthDayShovelDeep = Rgba.FromHex("#663F16");
            public static readonly Rgba EarthDayMarkerEdge = Rgba.FromHex("#173021");
            public static readonly Rgba EarthDayMarkerRing = Rgba.FromHex("#58B42E");
            public static readonly Rgba EarthDayMarkerShade = Rgba.FromHex("#DCEFD0");
            public static readonly Rgba EarthDayTipFace = Rgba.FromHex("#F7FFEE");
            public static readonly Rgba EarthDayTipInk = Rgba.FromHex("#2E7A2F");
            public static readonly Rgba EarthDayFinaleBlack = Rgba.FromHex("#050A07");
            public static readonly Rgba EarthDayHint = Rgba.FromHex("#FFF7AE");
            public static readonly Rgba EarthDayHintGlow = Rgba.FromHex("#FFA000");
            public static readonly Rgba EarthDaySketchPaper = Rgba.FromHex("#F3EEE2");
            public static readonly Rgba EarthDayBand = Rgba.FromHex("#1E4A2C");
            public static readonly Rgba EarthDayBandEdge = Rgba.FromHex("#6DBE45");
            public static readonly Rgba EarthDayDust = Rgba.FromHex("#EADFC5");
            public static readonly Rgba RooftopBand = Rgba.FromHex("#3A1530");
            public static readonly Rgba RooftopBandEdge = Rgba.FromHex("#F27BA8");
            /// The makeovers' sketch card (the owner's example of 2026-12-21): the veil over the page, the light wooden frame, its
            /// edge and top, the cream mat, the red pin and its light and shade, and the note's outline.
            public static readonly Rgba SketchVeil = Rgba.FromHex("#0E0A10");
            public static readonly Rgba SketchFrame = Rgba.FromHex("#E9A458");
            public static readonly Rgba SketchFrameTop = Rgba.FromHex("#F6C886");
            public static readonly Rgba SketchFrameEdge = Rgba.FromHex("#A9632A");
            public static readonly Rgba SketchMat = Rgba.FromHex("#FCEBDD");
            public static readonly Rgba SketchPin = Rgba.FromHex("#D9374B");
            public static readonly Rgba SketchPinDeep = Rgba.FromHex("#8E1C2B");
            public static readonly Rgba SketchPinLight = Rgba.FromHex("#FFA3A8");
            public static readonly Rgba SketchInk = Rgba.FromHex("#4E2410");

            /// <summary>
            /// Butterfly Catch (the owner's demo of 2026-12-19): the night's stand-in while his meadow loads, the insects' shadows,
            /// the aim's rings (a butterfly lit green, a bee red), the title's gold, the plaques' plum letters and the letters'
            /// outline (his demo's #56214C and #512443), the current net's mint glow (his #83FFBC), the plaques' stand-in and the
            /// end's veil.
            /// </summary>
            public static readonly Rgba ButterflyNightTop = Rgba.FromHex("#3A2A78");
            public static readonly Rgba ButterflyNightBottom = Rgba.FromHex("#211945");
            public static readonly Rgba ButterflyShadow = Rgba.FromHex("#201040");
            public static readonly Rgba ButterflyAimHit = Rgba.FromHex("#7DFFB8");
            public static readonly Rgba ButterflyAimBee = Rgba.FromHex("#FF4D5E");
            public static readonly Rgba ButterflyTitle = Rgba.FromHex("#FFF4D2");
            public static readonly Rgba ButterflyPlaqueInk = Rgba.FromHex("#56214C");
            public static readonly Rgba ButterflyOutline = Rgba.FromHex("#512443");
            public static readonly Rgba ButterflyNetGlow = Rgba.FromHex("#83FFBC");
            public static readonly Rgba ButterflyPlaque = Rgba.FromHex("#FFF1D6");
            public static readonly Rgba ButterflyVeil = Rgba.FromHex("#140B2E");

            /// <summary>
            /// Butterfly Catch's nets, the game's own since the owner's word of 2026-12-19 ("our own interpretation of the nets"):
            /// each net's hoop colour (<c>ButterflyNetArt</c>), the circle's, the oval's, the triangle's, the square's and the
            /// diamond's his (<c>shapes.json</c>), the other seven the game's: <c>minigame.butterfly.net.&lt;shape&gt;</c>.
            /// </summary>
            public static readonly Rgba ButterflyNetCircle = Rgba.FromHex("#297CFF");
            public static readonly Rgba ButterflyNetOval = Rgba.FromHex("#04E7A0");
            public static readonly Rgba ButterflyNetTriangle = Rgba.FromHex("#AC58FF");
            public static readonly Rgba ButterflyNetSquare = Rgba.FromHex("#FFBB10");
            public static readonly Rgba ButterflyNetDiamond = Rgba.FromHex("#FF418F");
            public static readonly Rgba ButterflyNetHexagon = Rgba.FromHex("#FF8A3D");
            public static readonly Rgba ButterflyNetCapsule = Rgba.FromHex("#29C8E8");
            public static readonly Rgba ButterflyNetCorner = Rgba.FromHex("#7BD23C");
            public static readonly Rgba ButterflyNetCross = Rgba.FromHex("#FF5A5A");
            public static readonly Rgba ButterflyNetHeart = Rgba.FromHex("#FF5FB8");
            public static readonly Rgba ButterflyNetStar = Rgba.FromHex("#FFD43B");
            public static readonly Rgba ButterflyNetFlower = Rgba.FromHex("#C77DFF");

            /// <summary>
            /// Flower Pop (the owner's Flower_Pop.zip of 2026-12-19): the pond's stand-in while his picture loads, the title's
            /// cream and its brown outline (his demo's #fff6d3 and #742e19), the plaques' plum letters (his #4b2135) and the cut
            /// between the stage and the count (#ce8548), the numbers on the cores (#4d1f21 in #ffe690), the sakura wave's foam
            /// from its leading edge to its tail (his #96fff8, #6affed, #fefedf, #42e4da), the pads' and the flowers' soft
            /// shadows (his #0a092e), the drop's ripple, and the end's veil.
            /// </summary>
            public static readonly Rgba FlowerPopWater = Rgba.FromHex("#0E6A6E");
            public static readonly Rgba FlowerPopWaterDeep = Rgba.FromHex("#063239");
            public static readonly Rgba FlowerPopTitle = Rgba.FromHex("#FFF6D3");
            public static readonly Rgba FlowerPopOutline = Rgba.FromHex("#742E19");
            public static readonly Rgba FlowerPopInk = Rgba.FromHex("#4B2135");
            public static readonly Rgba FlowerPopCut = Rgba.FromHex("#CE8548");
            public static readonly Rgba FlowerPopDigit = Rgba.FromHex("#4D1F21");
            public static readonly Rgba FlowerPopDigitOutline = Rgba.FromHex("#FFE690");
            public static readonly Rgba FlowerPopFoamEdge = Rgba.FromHex("#96FFF8");
            public static readonly Rgba FlowerPopFoam = Rgba.FromHex("#6AFFED");
            public static readonly Rgba FlowerPopFoamCrest = Rgba.FromHex("#FEFEDF");
            public static readonly Rgba FlowerPopFoamTail = Rgba.FromHex("#42E4DA");
            public static readonly Rgba FlowerPopShadow = Rgba.FromHex("#0A092E");
            public static readonly Rgba FlowerPopRipple = Rgba.FromHex("#D8FFF6");
            /// <summary>
            /// Bloom Rewards, the popup of Home's bar (the owner's mockup of 2026-12-19): his well's green (its stand-in), his lime
            /// green (the track's fill and a granted node's stand-in) and the track's pale green ahead; then the mini-games' neutral
            /// sand well (its stand-in) and its track ahead (his word of 2026-12-22).
            /// </summary>
            public static readonly Rgba BloomRewardsWell = Rgba.FromHex("#125B42");
            public static readonly Rgba BloomRewardsTrack = Rgba.FromHex("#A9E502");
            public static readonly Rgba BloomRewardsTrackPale = Rgba.FromHex("#9FD3A2");
            public static readonly Rgba PopupFace = Rgba.FromHex("#FDEBCF");
            public static readonly Rgba RewardsSandWell = Rgba.FromHex("#CBAC7E");
            public static readonly Rgba RewardsSandTrack = Rgba.FromHex("#AF8E60");

            /// <summary>A reward card's tooltip (<see cref="RewardTipLook"/>, the owner's word of 2026-12-25): its cream face, its thick caramel line and its words.</summary>
            public static readonly Rgba RewardTipFace = Rgba.FromHex("#FFF3DC");
            public static readonly Rgba RewardTipLine = Rgba.FromHex("#B8601F");
            public static readonly Rgba RewardTipInk = Rgba.FromHex("#8A3F12");

            /// <summary>
            /// The Bloom Pass page (the owner's mockup of 2026-12-20): the cream panel under the scene and its warm rim, his well's
            /// deep red (its stand-in), the track's pale rose ahead and its gold over the reached tiers, the gold line under the last
            /// reached tier, and the soft gold glow round a reward that can be claimed.
            /// </summary>
            public static readonly Rgba BloomPassPanel = Rgba.FromHex("#FFF3DE");
            public static readonly Rgba BloomPassPanelRim = Rgba.FromHex("#E9C892");
            public static readonly Rgba BloomPassWell = Rgba.FromHex("#7B0325");
            public static readonly Rgba BloomPassTrack = Rgba.FromHex("#E79AA8");
            public static readonly Rgba BloomPassTrackFill = Rgba.FromHex("#F7C548");
            public static readonly Rgba BloomPassLine = Rgba.FromHex("#F9B931");
            public static readonly Rgba BloomPassGlow = Rgba.FromHex("#FFE27A");

            /// <summary>
            /// The pass' divider (the owner's word of 2026-12-21): the deep gold rim of its line and of the padlock disc on the track
            /// (the padlock drawn in it), and the dim laid over the rows not reached yet.
            /// </summary>
            public static readonly Rgba BloomPassDiscRim = Rgba.FromHex("#B8680E");
            public static readonly Rgba BloomPassDim = Rgba.FromHex("#2E0010");

            /// <summary>
            /// Garden Race (the owner's pack of 2026-12-20, his demo's colours): the grass under his scene (its stand-in), the green
            /// outline of "You", the cream circle and its rim of places 4 and 5, the player's chest's yellow glow, the racers' brown
            /// contact shadow and the done multipliers' green.
            /// </summary>
            public static readonly Rgba GardenRaceGrass = Rgba.FromHex("#7CB342");
            public static readonly Rgba GardenRaceYouOutline = Rgba.FromHex("#2E6C05");
            public static readonly Rgba GardenRaceMedal = Rgba.FromHex("#FFDF9E");
            public static readonly Rgba GardenRaceMedalRim = Rgba.FromHex("#FFF5D6");
            public static readonly Rgba GardenRaceGlow = Rgba.FromHex("#FFFB02");
            public static readonly Rgba GardenRaceShadow = Rgba.FromHex("#55260B");
            public static readonly Rgba GardenRaceDone = Rgba.FromHex("#24650E");
            public static readonly Rgba GardenRaceFinishDark = Rgba.FromHex("#3A2A20");
            public static readonly Rgba GardenRaceFinishLight = Rgba.FromHex("#FFF8E6");
            public static readonly Rgba BalloonBattleSky = Rgba.FromHex("#8FD0F5");
            public static readonly Rgba BalloonBattleOutline = Rgba.FromHex("#6B3A1E");
            public static readonly Rgba BalloonBattleGlow = Rgba.FromHex("#FFF06A");
            public static readonly Rgba BalloonBattleYou = Rgba.FromHex("#46A21F");
            public static readonly Rgba BalloonBattleYouDeep = Rgba.FromHex("#2A6C10");
            public static readonly Rgba BalloonBattleRing = Rgba.FromHex("#FFF3D6");
            public static readonly Rgba BalloonBattleRingLine = Rgba.FromHex("#C78B4E");
            public static readonly Rgba BalloonBattleTimer = Rgba.FromHex("#FFF1D2");
            public static readonly Rgba BalloonBattleTimerRim = Rgba.FromHex("#C98E4E");
            public static readonly Rgba BalloonBattleSpeed = Rgba.FromHex("#F4FBFF");

            /// <summary>The lives (the owner's word of 2026-12-20): the deep red outline of the count on his heart and of "−1".</summary>
            public static readonly Rgba LivesHeartInk = Rgba.FromHex("#8E0F1D");
            /// Treasure Trail (the owner's pack "V5 Light" of 2026-12-19): the sea's and the night's stand-ins while his pictures load,
            /// the board's soft shadows, the warm light behind a chest and over the current island on the map, a fork's glow, the
            /// fog's stand-in, the wood's and the die's stand-ins, the dark brown of the map's dashed route (his demo's #703315) and
            /// its letters, the board's shade under the map, and the parchment's stand-in.
            /// </summary>
            public static readonly Rgba TreasureSeaTop = Rgba.FromHex("#5FD3F0");
            public static readonly Rgba TreasureSeaBottom = Rgba.FromHex("#0E8FC0");
            public static readonly Rgba TreasureNightTop = Rgba.FromHex("#2B2F86");
            public static readonly Rgba TreasureNightBottom = Rgba.FromHex("#0F1A55");
            public static readonly Rgba TreasureShadow = Rgba.FromHex("#00374B");
            public static readonly Rgba TreasureLight = Rgba.FromHex("#FFE88D");
            public static readonly Rgba TreasureChoice = Rgba.FromHex("#FFF27A");
            public static readonly Rgba TreasureFog = Rgba.FromHex("#E9F7FB");
            public static readonly Rgba TreasureWood = Rgba.FromHex("#C98A4B");
            public static readonly Rgba TreasureDie = Rgba.FromHex("#E8D9F7");
            public static readonly Rgba TreasureRoute = Rgba.FromHex("#703315");
            public static readonly Rgba TreasureInk = Rgba.FromHex("#542208");
            public static readonly Rgba TreasureShade = Rgba.FromHex("#020E1F");
            public static readonly Rgba TreasureParchment = Rgba.FromHex("#F3D9A2");

            /// <summary>
            /// Home's team and its editor, "My Glade" (the owner's mockup of 2026-12-17): each hero's colour and its pale end (the
            /// badge's face), a badge's rim (gold when selected, tan else) and its ring, the grey face of a hero off Home, the badge
            /// row's blue glass, the hint's and the toast's dark pills, the title's blue outline, the panel's orange rim, its cream
            /// face and line, its ink, the skin card's cream and green faces and lines, the selected hero's glow, ring and stars, and
            /// the soft shadow under a hero, and the hero card's looks to choose from (the mockup's cream card in its brown line and
            /// ink, the deep glass): <c>ui.team.*</c>.
            /// </summary>
            public static readonly Rgba TeamSprig = Rgba.FromHex("#97DB37");
            public static readonly Rgba TeamSprigPale = Rgba.FromHex("#DDF6AD");
            public static readonly Rgba TeamBloom = Rgba.FromHex("#FF7886");
            public static readonly Rgba TeamBloomPale = Rgba.FromHex("#FFE3E6");
            public static readonly Rgba TeamTwig = Rgba.FromHex("#FFA331");
            public static readonly Rgba TeamTwigPale = Rgba.FromHex("#FFE5A0");
            public static readonly Rgba TeamDrop = Rgba.FromHex("#56C2FF");
            public static readonly Rgba TeamDropPale = Rgba.FromHex("#B9EAFF");
            public static readonly Rgba TeamRimGold = Rgba.FromHex("#FFB118");
            public static readonly Rgba TeamRimTan = Rgba.FromHex("#E7AD64");
            public static readonly Rgba TeamRing = Rgba.FromHex("#FFFDE8");
            public static readonly Rgba TeamOffTop = Rgba.FromHex("#ACC3CC");
            public static readonly Rgba TeamOffBottom = Rgba.FromHex("#8196A8");
            public static readonly Rgba TeamGlass = Rgba.FromHex("#13529565");
            public static readonly Rgba TeamHint = Rgba.FromHex("#0A487AA9");
            public static readonly Rgba TeamToast = Rgba.FromHex("#134736DE");
            public static readonly Rgba TeamTitleLine = Rgba.FromHex("#205099");
            public static readonly Rgba TeamPanelRim = Rgba.FromHex("#AD5D25");
            public static readonly Rgba TeamPanelTop = Rgba.FromHex("#FFF5CC");
            public static readonly Rgba TeamPanelBottom = Rgba.FromHex("#FAAD55");
            public static readonly Rgba TeamPanelFaceTop = Rgba.FromHex("#FFF9DF");
            public static readonly Rgba TeamPanelFaceBottom = Rgba.FromHex("#FFDD9E");
            public static readonly Rgba TeamPanelLine = Rgba.FromHex("#EDA651");
            public static readonly Rgba TeamInk = Rgba.FromHex("#763912");
            public static readonly Rgba TeamCardTop = Rgba.FromHex("#FFFCDE");
            public static readonly Rgba TeamCardBottom = Rgba.FromHex("#F5D79A");
            public static readonly Rgba TeamCardLine = Rgba.FromHex("#EAB565");
            public static readonly Rgba TeamCardChosenTop = Rgba.FromHex("#D7FF81");
            public static readonly Rgba TeamCardChosenBottom = Rgba.FromHex("#A3E844");
            public static readonly Rgba TeamCardChosenLine = Rgba.FromHex("#53980D");
            public static readonly Rgba TeamCardShade = Rgba.FromHex("#CF924C");
            public static readonly Rgba TeamGlow = Rgba.FromHex("#FFFDA7B8");
            public static readonly Rgba TeamGlowFloor = Rgba.FromHex("#FFD3259D");
            public static readonly Rgba TeamRingFill = Rgba.FromHex("#FFEE4F7F");
            public static readonly Rgba TeamRingLine = Rgba.FromHex("#FAAB22");
            public static readonly Rgba TeamStar = Rgba.FromHex("#FFFBD0");
            public static readonly Rgba TeamShadow = Rgba.FromHex("#5C361A80");
            public static readonly Rgba TeamShadowCore = Rgba.FromHex("#642F1488");
            public static readonly Rgba TeamTipFace = Rgba.FromHex("#FFF0C5");
            public static readonly Rgba TeamTipLine = Rgba.FromHex("#BC6827");
            public static readonly Rgba TeamTipInk = Rgba.FromHex("#603317");
            public static readonly Rgba TeamGlassDeep = Rgba.FromHex("#0A3C66E6");
            /// <summary>The owner's animated profile frames of 2026-12-18 (ProfileFrameMotion): Royal Hearts' shine, its ruby's glow and its sparkles; Egg Trail's paw prints.</summary>
            public static readonly Rgba FrameShine = Rgba.FromHex("#FFFCD2");
            public static readonly Rgba FrameGlowCenter = Rgba.FromHex("#FFB8A8");
            public static readonly Rgba FrameGlowEdge = Rgba.FromHex("#FF5670");
            public static readonly Rgba FrameSparkle = Rgba.FromHex("#FFFDE5");
            public static readonly Rgba FrameSparkleGlow = Rgba.FromHex("#FFDE89");
            public static readonly Rgba FramePaw = Rgba.FromHex("#FFF8CF");
            public static readonly Rgba FramePawShadow = Rgba.FromHex("#A3440C");

            /// <summary>The owner's frames' particles (2026-12-18 notes): the radial gradient's light middle, then Morning Dew's drop and Spring Breeze's petal at 62 % and at their edge.</summary>
            public static readonly Rgba FrameParticleLight = Rgba.FromHex("#FFF9EE");
            public static readonly Rgba FrameDew = Rgba.FromHex("#53CBF4");
            public static readonly Rgba FrameDewDeep = Rgba.FromHex("#1693CA");
            public static readonly Rgba FramePetal = Rgba.FromHex("#FF75A6");
            public static readonly Rgba FramePetalDeep = Rgba.FromHex("#DF3976");

            /// <summary>
            /// Home's floating buttons (the owner, 2026-10-31, as the reference game's): the round badge's one colour, a quiet
            /// sage of the garden's leaves, so the badge belongs to the scene as the reference's do ("too contrasting, more
            /// neutral", then the owner's choice 2 of five; it was #3F86D8).
            /// </summary>
            public static readonly Rgba PromoBadge = Rgba.FromHex("#A9C0A1");

            /// <summary>
            /// Home's round bubbles (the owner's screenshots of 2026-12-14, as the reference game's): each bubble's colour, its
            /// disc's face and ring and its label (<see cref="HomeBubbles.ColorOf"/>).
            /// </summary>
            public static readonly Rgba BubbleBlue = Rgba.FromHex("#2F8CE8");
            public static readonly Rgba BubbleRed = Rgba.FromHex("#E5383B");
            public static readonly Rgba BubblePurple = Rgba.FromHex("#8B3FD9");
            public static readonly Rgba BubbleTeal = Rgba.FromHex("#14A99A");
            public static readonly Rgba BubbleOrange = Rgba.FromHex("#F2891C");
            public static readonly Rgba BubbleGreen = Rgba.FromHex("#45B530");
            public static readonly Rgba BubblePink = Rgba.FromHex("#E8508F");

            /// <summary>Home's dark header pill behind the Coins (the owner's Home mockup of 2026-12-14), drawn at 85% opacity.</summary>
            public static readonly Rgba HeaderPill = Rgba.FromHex("#1F3A6A");

            /// <summary>Home's progress bar (the owner's word of 2026-12-14, "like a channel"): the channel pressed in, dark.</summary>
            public static readonly Rgba ProgressChannel = Rgba.FromHex("#4A3020");

            /// <summary>Home's progress bar: the volumetric fill's middle green.</summary>
            public static readonly Rgba ProgressFill = Rgba.FromHex("#6CD020");

            /// <summary>Home's progress bar: the fill's lime top.</summary>
            public static readonly Rgba ProgressFillTop = Rgba.FromHex("#C2F23C");

            /// <summary>Home's progress bar: the fill's deep bottom.</summary>
            public static readonly Rgba ProgressFillDeep = Rgba.FromHex("#2E9412");

            /// <summary>A progress bar's blue fill (<see cref="ProgressTints"/>, the owner's word of 2026-12-15: "bars of different colours"): its top, middle and deep bottom.</summary>
            public static readonly Rgba ProgressBlueTop = Rgba.FromHex("#8FE3FF");
            public static readonly Rgba ProgressBlue = Rgba.FromHex("#2FA6F0");
            public static readonly Rgba ProgressBlueDeep = Rgba.FromHex("#1663B8");

            /// <summary>A progress bar's orange fill (<see cref="ProgressTints"/>, the owner's word of 2026-12-15: "bars of different colours"): its top, middle and deep bottom.</summary>
            public static readonly Rgba ProgressOrangeTop = Rgba.FromHex("#FFD36A");
            public static readonly Rgba ProgressOrange = Rgba.FromHex("#FF9A1F");
            public static readonly Rgba ProgressOrangeDeep = Rgba.FromHex("#D2600E");

            /// <summary>A progress bar's pink fill (<see cref="ProgressTints"/>, the owner's word of 2026-12-15: "bars of different colours"): its top, middle and deep bottom.</summary>
            public static readonly Rgba ProgressPinkTop = Rgba.FromHex("#FFB8D9");
            public static readonly Rgba ProgressPink = Rgba.FromHex("#F25C9E");
            public static readonly Rgba ProgressPinkDeep = Rgba.FromHex("#B82A6A");

            /// <summary>A progress bar's purple fill (<see cref="ProgressTints"/>, the owner's word of 2026-12-15: "bars of different colours"): its top, middle and deep bottom.</summary>
            public static readonly Rgba ProgressPurpleTop = Rgba.FromHex("#DDB0FF");
            public static readonly Rgba ProgressPurple = Rgba.FromHex("#9B4FE0");
            public static readonly Rgba ProgressPurpleDeep = Rgba.FromHex("#5E25A0");

            /// <summary>A progress bar's gold fill (<see cref="ProgressTints"/>, the owner's word of 2026-12-15: "bars of different colours"): its top, middle and deep bottom.</summary>
            public static readonly Rgba ProgressGoldTop = Rgba.FromHex("#FFF29A");
            public static readonly Rgba ProgressGold = Rgba.FromHex("#F7C21C");
            public static readonly Rgba ProgressGoldDeep = Rgba.FromHex("#C98A0A");

            /// <summary>A progress bar's red fill (<see cref="ProgressTints"/>, the owner's word of 2026-12-15: "bars of different colours"): its top, middle and deep bottom.</summary>
            public static readonly Rgba ProgressRedTop = Rgba.FromHex("#FF9F8F");
            public static readonly Rgba ProgressRed = Rgba.FromHex("#EE3B32");
            public static readonly Rgba ProgressRedDeep = Rgba.FromHex("#A81E1E");

            /// <summary>
            /// The explainer's veil over the whole page (<see cref="ExplainerLook"/>, the owner's word of 2026-12-15 after
            /// Squeeze Pop's (i)): a deep plum-navy, most of the way opaque.
            /// </summary>
            public static readonly Rgba ExplainerVeil = Rgba.FromHex("#080216D8");

            /// <summary>The explainer's captions: white letters, a touch bluer at the bottom, in a dark navy outline.</summary>
            public static readonly Rgba ExplainerCaptionTop = Rgba.FromHex("#FFFFFF");
            public static readonly Rgba ExplainerCaptionBottom = Rgba.FromHex("#EAF0FF");
            public static readonly Rgba ExplainerOutline = Rgba.FromHex("#08306C");

            /// <summary>A caption's key words (<c>*word*</c>): sky blue, lighter at the top.</summary>
            public static readonly Rgba ExplainerKeyTop = Rgba.FromHex("#B2F4FF");
            public static readonly Rgba ExplainerKey = Rgba.FromHex("#60D2FC");

            /// <summary>A caption's prizes (<c>^word^</c>): gold, lighter at the top.</summary>
            public static readonly Rgba ExplainerPrizeTop = Rgba.FromHex("#FFF080");
            public static readonly Rgba ExplainerPrize = Rgba.FromHex("#FFC424");

            /// <summary>
            /// The explainer's thick 3D arrow: its yellow face (lighter on its upper half), the light rim along its upper
            /// edges, its orange side, its dark edge and its shadow.
            /// </summary>
            public static readonly Rgba ExplainerArrow = Rgba.FromHex("#FFDA2E");
            public static readonly Rgba ExplainerArrowLight = Rgba.FromHex("#FFEE60");
            public static readonly Rgba ExplainerArrowRim = Rgba.FromHex("#FFFAC4");
            public static readonly Rgba ExplainerArrowSide = Rgba.FromHex("#E27008");
            public static readonly Rgba ExplainerArrowEdge = Rgba.FromHex("#964202");
            public static readonly Rgba ExplainerShadow = Rgba.FromHex("#0C001A");

            /// <summary>The ring round a part lit through the veil, the arrows' yellow (caption, arrow and part read as one).</summary>
            public static readonly Rgba ExplainerSpot = Rgba.FromHex("#FFE66E");

            /// <summary>The warning band: dark red, brighter in the middle, darker to the screen's edges; its lines' maroon outline.</summary>
            public static readonly Rgba ExplainerBand = Rgba.FromHex("#CC141E");
            public static readonly Rgba ExplainerBandEdge = Rgba.FromHex("#5C040C");
            public static readonly Rgba ExplainerBandOutline = Rgba.FromHex("#540008");

            /// <summary>"Tap to continue": lilac grey letters in a navy outline.</summary>
            public static readonly Rgba ExplainerTapTop = Rgba.FromHex("#E2E0F4");
            public static readonly Rgba ExplainerTapBottom = Rgba.FromHex("#B2B2CE");
            public static readonly Rgba ExplainerTapOutline = Rgba.FromHex("#0E3474");

            /// <summary>
            /// Heart Week's chest tooltip (the owner's word of 2026-12-15: "the tooltip's outline is quite thick; softer, none at
            /// all or thinner and another colour"): a warm cream face going a touch pink at its foot, a thin soft rose line and a
            /// faint rose shadow under it, no wooden frame.
            /// </summary>
            public static readonly Rgba EggTrailSky = Rgba.FromHex("#4FB9F7");
            public static readonly Rgba EggTrailSand = Rgba.FromHex("#FFF0C4");
            public static readonly Rgba EggTrailCrack = Rgba.FromHex("#6B3A12");
            public static readonly Rgba EggTrailInk = Rgba.FromHex("#A35A12");
            public static readonly Rgba EggTrailDusk = Rgba.FromHex("#16280F");

            // Summer Bingo's cards (2026-12-26): the paper of a picture not played yet, a won one's tile and its ring, the dark behind a picture in front.
            public static readonly Rgba BingoPaper = Rgba.FromHex("#F3E6C6");
            public static readonly Rgba BingoWon = Rgba.FromHex("#FFFCF1");
            public static readonly Rgba BingoRing = Rgba.FromHex("#58BC38");
            public static readonly Rgba BingoRingDeep = Rgba.FromHex("#3C8F25");
            public static readonly Rgba BingoDusk = Rgba.FromHex("#0E2745");

            /// <summary>The gold ring of a picture lit up by "Pick for me!".</summary>
            public static readonly Rgba BingoLit = Rgba.FromHex("#FFC62E");
            public static readonly Rgba HeartWeekTipTop = Rgba.FromHex("#FFFCF6");
            public static readonly Rgba HeartWeekTipBottom = Rgba.FromHex("#FFEEEA");
            public static readonly Rgba HeartWeekTipLine = Rgba.FromHex("#F5B8D0");
            public static readonly Rgba HeartWeekTipShadow = Rgba.FromHex("#7C2450");

            /// <summary>
            /// The profile's two plaques and the achievements' page (the owner's word of 2026-12-24): a plaque's count on its pill, the
            /// soft brown of what is not earned yet and of "Next goals", the warm light behind a new achievement, the progress pill
            /// (its track, line and light green fill) and the green one of a step reached.
            /// </summary>
            public static readonly Rgba ProfileCount = Rgba.FromHex("#F3D7A6");
            public static readonly Rgba ProfileCountLine = Rgba.FromHex("#D9A866");
            public static readonly Rgba ProfileSoft = Rgba.FromHex("#8A5A34");
            public static readonly Rgba ProfileGoals = Rgba.FromHex("#A87443");
            public static readonly Rgba ProfileGlow = Rgba.FromHex("#FFE27A");
            public static readonly Rgba ProfileBar = Rgba.FromHex("#F1D6A4");
            public static readonly Rgba ProfileBarLine = Rgba.FromHex("#C08A4E");
            public static readonly Rgba ProfileBarTop = Rgba.FromHex("#B9EE6B");
            public static readonly Rgba ProfileBarFill = Rgba.FromHex("#79CB35");
            public static readonly Rgba ProfileDoneTop = Rgba.FromHex("#9BE83A");
            public static readonly Rgba ProfileDone = Rgba.FromHex("#46A814");

            /// <summary>
            /// The profile's Memory Lane (the owner's choice of 2026-12-24: the white photo card): a photo's paper, its foot and edge,
            /// the shadow under it, the next one's dashed place, the round stamp, the section icon's two little photos, and each event's
            /// colour (the tape) with the deep one round its name and in its stamp.
            /// </summary>
            public static readonly Rgba MemoryPaper = Rgba.FromHex("#FFFDF8");
            public static readonly Rgba MemoryPaperLow = Rgba.FromHex("#F4ECDD");
            public static readonly Rgba MemoryPaperEdge = Rgba.FromHex("#D9C9AC");
            public static readonly Rgba MemoryShadow = Rgba.FromHex("#331B0C");
            public static readonly Rgba MemoryPlace = Rgba.FromHex("#FBE3B8");
            public static readonly Rgba MemoryPlaceLine = Rgba.FromHex("#C08A4E");
            public static readonly Rgba MemoryStamp = Rgba.FromHex("#FFF6DD");
            public static readonly Rgba MemorySky = Rgba.FromHex("#8FD9FF");
            public static readonly Rgba MemorySkyDeep = Rgba.FromHex("#4BA7F0");
            public static readonly Rgba MemorySun = Rgba.FromHex("#FFD9A0");
            public static readonly Rgba MemoryRose = Rgba.FromHex("#FF9EB8");
            public static readonly Rgba MemoryRooftop = Rgba.FromHex("#F0457C");
            public static readonly Rgba MemoryRooftopDeep = Rgba.FromHex("#8E1444");
            public static readonly Rgba MemoryEarthDay = Rgba.FromHex("#4CB648");
            public static readonly Rgba MemoryEarthDayDeep = Rgba.FromHex("#1C6630");

            /// <summary>
            /// The Scene Album's All Scenes (the owner's mockup of 2026-12-16): a card's count on a light lime pill in a darker
            /// lime line, and the bright green line round a scene that is collected and seen.
            /// </summary>
            public static readonly Rgba AlbumPill = Rgba.FromHex("#D6EA84");
            public static readonly Rgba AlbumPillLine = Rgba.FromHex("#A9C25E");
            public static readonly Rgba AlbumDone = Rgba.FromHex("#4BCB1C");

            /// <summary>
            /// The Scene Album's page turn (the owner's word of 2026-12-16): the turning page's back (a touch deeper than the
            /// notebook's paper), the light along its fold and its thin edge.
            /// </summary>
            public static readonly Rgba AlbumPageBack = Rgba.FromHex("#F2D8AE");
            public static readonly Rgba AlbumPageFold = Rgba.FromHex("#FFF5DF");
            public static readonly Rgba AlbumPageEdge = Rgba.FromHex("#D2AC7A");

            /// <summary>
            /// The Leaderboard page (the owner's word and mockup of 2026-12-16): the page's colour under the owner's blue
            /// picture with rows of sprouts (its middle); the places' tabs, a deeper cream, and gold, silver and bronze for the
            /// first three; the player's green tab and light green slab; the timer's pill; the level's caption.
            /// </summary>
            public static readonly Rgba LeaderboardBackground = Rgba.FromHex("#26439B");
            public static readonly Rgba LeaderboardTab = Rgba.FromHex("#FBDFAA");
            public static readonly Rgba LeaderboardTabGold = Rgba.FromHex("#FECF30");
            public static readonly Rgba LeaderboardTabSilver = Rgba.FromHex("#C8CCD5");
            public static readonly Rgba LeaderboardTabBronze = Rgba.FromHex("#FAAB4D");
            public static readonly Rgba LeaderboardTabYou = Rgba.FromHex("#92BE24");
            public static readonly Rgba LeaderboardRowYou = Rgba.FromHex("#DDF0A0");
            public static readonly Rgba LeaderboardTimer = Rgba.FromHex("#434788");
            public static readonly Rgba LeaderboardCaption = Rgba.FromHex("#744D59");

            /// <summary>
            /// The Shop's and the profile's tabs and plaques after the owner's mockups of 2026-12-18: a navy track in a light blue
            /// rim with the chosen tab a glossy yellow pill (its label brown, the others white); the profile's Level pill in the
            /// same yellow; the navy pill of the achievements' page note; the green rim round the badge worn; the round blue
            /// buttons of the achievements' pages.
            /// </summary>
            public static readonly Rgba TabsTrack = Rgba.FromHex("#3D5BD1");
            public static readonly Rgba TabsTrackDeep = Rgba.FromHex("#1331B3");
            public static readonly Rgba TabsTrackRim = Rgba.FromHex("#FFFFFF");
            public static readonly Rgba TabsTrackRimLow = Rgba.FromHex("#ABBFF0");
            /// <summary>Edit profile's raised track (no rim): light at the top, deep at the bottom, in a thin navy line.</summary>
            public static readonly Rgba TabsRaised = Rgba.FromHex("#3E5ABA");
            public static readonly Rgba TabsRaisedDeep = Rgba.FromHex("#1A318B");
            public static readonly Rgba TabsRaisedLine = Rgba.FromHex("#172975");
            public static readonly Rgba TabsPill = Rgba.FromHex("#FFD33D");
            public static readonly Rgba TabsPillTop = Rgba.FromHex("#FFF09A");
            public static readonly Rgba TabsPillLip = Rgba.FromHex("#E9A617");
            public static readonly Rgba TabsPillLine = Rgba.FromHex("#B5770C");
            public static readonly Rgba TabsLabelOn = Rgba.FromHex("#3A0000");

            /// <summary>
            /// The offers' half-transparent panels over a whole-picture popup (<see cref="OfferStyleLook"/>, the owner's word of
            /// 2026-12-15): a deep navy glass, a light sheen fading down from its top, in a soft white line.
            /// </summary>
            public static readonly Rgba OfferGlassTop = Rgba.FromHex("#8FA6E070");
            public static readonly Rgba OfferGlass = Rgba.FromHex("#16204E94");
            public static readonly Rgba OfferGlassLine = Rgba.FromHex("#FFFFFFA0");

            /// <summary>The thin cream rim of a whole-picture popup (<see cref="OfferStyle.FullArtLight"/>): its face, its inner shade and its dark edge.</summary>
            public static readonly Rgba OfferRimLight = Rgba.FromHex("#FFF3DC");
            public static readonly Rgba OfferRimShade = Rgba.FromHex("#E2BC86");
            public static readonly Rgba OfferRimEdge = Rgba.FromHex("#9A6A32");

            /// <summary>An offer's logo: its first line gold, its second sky blue (each lighter at the top), in a deep navy outline.</summary>
            public static readonly Rgba OfferLogoGoldTop = Rgba.FromHex("#FFF27A");
            public static readonly Rgba OfferLogoGold = Rgba.FromHex("#FFB31E");
            public static readonly Rgba OfferLogoBlueTop = Rgba.FromHex("#C8F6FF");
            public static readonly Rgba OfferLogoBlue = Rgba.FromHex("#38A4F0");
            public static readonly Rgba OfferLogoOutline = Rgba.FromHex("#1F2160");

            /// <summary>The floating buttons' label pill under the badge, a deeper sage that keeps its white letters legible.</summary>
            public static readonly Rgba PromoBadgeLabel = Rgba.FromHex("#6C8A62");
            public static readonly Rgba GardenLabelFillTop = Rgba.FromHex("#FFFFFF");
            public static readonly Rgba GardenLabelFillBottom = Rgba.FromHex("#EEF2DA");
            public static readonly Rgba GardenLabelPlain = Rgba.FromHex("#5A3F24");
            public static readonly Rgba GardenLeaf1 = Rgba.FromHex("#6DBE45");
            public static readonly Rgba GardenLeaf2 = Rgba.FromHex("#8BD35A");
            public static readonly Rgba GardenLeaf3 = Rgba.FromHex("#5BAA3A");
            public static readonly Rgba GardenLeafLine = Rgba.FromHex("#2F6B22");
            public static readonly Rgba GardenFlower = Rgba.FromHex("#FFFFFF");
            public static readonly Rgba GardenFlowerLine = Rgba.FromHex("#B9B09A");
            public static readonly Rgba GardenFlowerCenter = Rgba.FromHex("#FFD35C");
            public static readonly Rgba GardenFlowerCenterLine = Rgba.FromHex("#D29B2E");
            public static readonly Rgba GardenGlow = Rgba.FromHex("#FFD54A");

            // ---- The clearing styles (spec 005 FR-038, contracts/look.md §6.12) ----

            /// <summary>A soap bubble's glass (Bubbles), at a low alpha.</summary>
            public static readonly Rgba FxGlass = Rgba.FromHex("#DDF4FF");

            /// <summary>A soap bubble's pink rainbow rim.</summary>
            public static readonly Rgba FxGlassRim = Rgba.FromHex("#F7B6E4");

            /// <summary>A firefly's golden core (Fireflies).</summary>
            public static readonly Rgba FxFirefly = Rgba.FromHex("#FFC23A");

            /// <summary>A firefly's soft glow, and a glowing tile.</summary>
            public static readonly Rgba FxFireflyGlow = Rgba.FromHex("#FFF3A6");

            /// <summary>The pink confetti (Confetti Parade).</summary>
            public static readonly Rgba FxConfettiPink = Rgba.FromHex("#FF7FB0");

            /// <summary>The flying saucer's hull (UFO), its lit upper side, its outline, its pilot and its beam.</summary>
            public static readonly Rgba FxUfoHull = Rgba.FromHex("#9C8CF5");

            /// <inheritdoc cref="FxUfoHull"/>
            public static readonly Rgba FxUfoShine = Rgba.FromHex("#D6CEFF");

            /// <inheritdoc cref="FxUfoHull"/>
            public static readonly Rgba FxUfoLine = Rgba.FromHex("#40327F");

            /// <inheritdoc cref="FxUfoHull"/>
            public static readonly Rgba FxUfoPilot = Rgba.FromHex("#8FE86A");

            /// <inheritdoc cref="FxUfoHull"/>
            public static readonly Rgba FxUfoBeam = Rgba.FromHex("#FFF6A8");

            /// <summary>The ninja's headband and its dark outline and sheath (Ninja).</summary>
            public static readonly Rgba FxNinjaBand = Rgba.FromHex("#E5324B");

            /// <inheritdoc cref="FxNinjaBand"/>
            public static readonly Rgba FxNinjaLine = Rgba.FromHex("#33234A");

            // ---- The reference look (spec 005 contracts/look.md §1.2) ----

            /// <summary>Sign / rim face top.</summary>
            public static readonly Rgba WoodLight = Rgba.FromHex("#FBE2BC");

            /// <summary>Sign / rim face bottom.</summary>
            public static readonly Rgba WoodMid = Rgba.FromHex("#F1CD98");

            /// <summary>Grain lines (alpha 0.25–0.45).</summary>
            public static readonly Rgba WoodGrain = Rgba.FromHex("#C99863");

            /// <summary>Sign lower lip.</summary>
            public static readonly Rgba WoodEdge = Rgba.FromHex("#DDB27C");

            /// <summary>Sign / rim outline.</summary>
            public static readonly Rgba WoodLine = Rgba.FromHex("#8B5A2B");

            /// <summary>Pod frame face.</summary>
            public static readonly Rgba WoodDark = Rgba.FromHex("#8A5634");

            /// <summary>Pod frame top light.</summary>
            public static readonly Rgba WoodDarkTop = Rgba.FromHex("#A86F45");

            /// <summary>Pod frame outline.</summary>
            public static readonly Rgba WoodDarkLine = Rgba.FromHex("#4A2A14");

            /// <summary>Stone block top light.</summary>
            public static readonly Rgba StoneTop = Rgba.FromHex("#FCE8C6");

            /// <summary>Stone block face.</summary>
            public static readonly Rgba StoneFace = Rgba.FromHex("#F1D5A8");

            /// <summary>Stone block lower edge.</summary>
            public static readonly Rgba StoneLip = Rgba.FromHex("#D9B585");

            /// <summary>Stone outline and joints.</summary>
            public static readonly Rgba StoneLine = Rgba.FromHex("#7E6844");

            /// <summary>Moss patches.</summary>
            public static readonly Rgba StoneMoss = Rgba.FromHex("#7DB24A");

            /// <summary>Card / tray top.</summary>
            public static readonly Rgba ParchmentTop = Rgba.FromHex("#FFF8E8");

            /// <summary>Card / tray bottom.</summary>
            public static readonly Rgba ParchmentBottom = Rgba.FromHex("#F5E4C3");

            /// <summary>Inner border line, plate depth.</summary>
            public static readonly Rgba ParchmentEdge = Rgba.FromHex("#EBCB9A");

            /// <summary>Card outline.</summary>
            public static readonly Rgba ParchmentLine = Rgba.FromHex("#B48552");

            /// <summary>Inset wells (jam row, sunk tabs).</summary>
            public static readonly Rgba ParchmentWell = Rgba.FromHex("#F3D7AB");

            /// <summary>Cream button / slot / booster face.</summary>
            public static readonly Rgba CreamFace = Rgba.FromHex("#FCE7C8");

            /// <summary>Cream face top.</summary>
            public static readonly Rgba CreamTop = Rgba.FromHex("#FFF6E6");

            /// <summary>Cream lower lip.</summary>
            public static readonly Rgba CreamLip = Rgba.FromHex("#E6C69B");

            /// <summary>Cream outline.</summary>
            public static readonly Rgba CreamLine = Rgba.FromHex("#C79F6F");

            /// <summary>Sign letters, counts, glyphs on cream, row labels: a near-black warm brown.</summary>
            public static readonly Rgba InkBrown = Rgba.FromHex("#3A2416");

            /// <summary>Big card and sheet titles and the win and milestone signs: a warmer red-brown.</summary>
            public static readonly Rgba InkTitle = Rgba.FromHex("#6E3416");

            /// <summary>Body text on parchment.</summary>
            public static readonly Rgba InkBrownSoft = Rgba.FromHex("#7B5A3A");

            /// <summary>The round close's red face (after Squeeze Pop's round close; the owner, 2026-12-12).</summary>
            public static readonly Rgba CloseFace = Rgba.FromHex("#F63456");

            /// <summary>The round close's cream rim.</summary>
            public static readonly Rgba CloseRim = Rgba.FromHex("#FFFBF5");

            /// <summary>The round close's rim edge and lower wall.</summary>
            public static readonly Rgba CloseRimEdge = Rgba.FromHex("#C8888E");

            /// <summary>The bevel on the round close's cream cross.</summary>
            public static readonly Rgba CloseMarkBevel = Rgba.FromHex("#D47C80");

            /// <summary>Lotus petals.</summary>
            public static readonly Rgba LotusFill = Rgba.FromHex("#F7739F");

            /// <summary>Lotus petal light.</summary>
            public static readonly Rgba LotusTip = Rgba.FromHex("#FFE4EE");

            /// <summary>Lotus outline.</summary>
            public static readonly Rgba LotusLine = Rgba.FromHex("#D14F7A");

            /// <summary>Count badge disc.</summary>
            public static readonly Rgba BadgeGreen = Rgba.FromHex("#245C34");

            /// <summary>Gameplay lawn.</summary>
            public static readonly Rgba LawnLight = Rgba.FromHex("#9CC842");

            /// <summary>Lawn shade, grass strokes.</summary>
            public static readonly Rgba LawnDark = Rgba.FromHex("#64982D");

            /// <summary>The gameplay garden's deepest foliage: the hedge and the bushes' shade (spec 005 FR-020, §4.2).</summary>
            public static readonly Rgba FoliageDeep = Rgba.FromHex("#1F4D17");

            /// <summary>The gameplay garden's foliage.</summary>
            public static readonly Rgba Foliage = Rgba.FromHex("#3A8526");

            /// <summary>The gameplay garden's sunlit leaves.</summary>
            public static readonly Rgba FoliageLight = Rgba.FromHex("#7DC443");

            /// <summary>Ivy / clover leaves on signs.</summary>
            public static readonly Rgba IvyLeaf = Rgba.FromHex("#96D03C");

            /// <summary>Ivy outline.</summary>
            public static readonly Rgba IvyLine = Rgba.FromHex("#2F6A18");

            /// <summary>Jam Return / Bloom Burst buttons.</summary>
            public static readonly Rgba ButtonBlue = Rgba.FromHex("#45A3EE");

            /// <summary>Orange buttons ("Next" in the strip).</summary>
            public static readonly Rgba ButtonOrange = Rgba.FromHex("#F6B021");

            /// <summary>Win light rays (alpha).</summary>
            public static readonly Rgba RayLight = Rgba.FromHex("#FFF4C8");

            // ---- Round levels (spec 006 contracts/presentation.md): a stream inside the frame is water ----

            /// <summary>The stream's lighter water, a little of it in the channel's tone.</summary>
            public static readonly Rgba WaterTop = Rgba.FromHex("#3C9CBF");

            /// <summary>
            /// The stream's deep water (the owner, 2026-10-31: the water round the pictures blended with the blue cubes; it was
            /// #3B98BC, a light #7ED0E4 by the banks): deeper than the Water and Sky cubes, bluer-green than the Deep one.
            /// </summary>
            public static readonly Rgba WaterDeep = Rgba.FromHex("#1F6688");

            /// <summary>The stream's ripples.</summary>
            public static readonly Rgba WaterFoam = Rgba.FromHex("#E8F9FC");

            // ---- Round levels: the board's solid neutral surface (the owner's board of 2026-10-28, "like the reference game") ----

            /// <summary>The round board's neutral surface inside the stone frame: a calm warm stone grey the cubes stand out on.</summary>
            public static readonly Rgba BoardSurface = Rgba.FromHex("#DCD3C4");

            /// <summary>The surface's soft shade along the frame's top and left edges.</summary>
            public static readonly Rgba BoardSurfaceShade = Rgba.FromHex("#BFB3A0");

            /// <summary>Every color token by its contract name (tests and docs).</summary>
            public static IReadOnlyDictionary<string, Rgba> All { get; } = new Dictionary<string, Rgba>(StringComparer.Ordinal)
            {
                ["surface.panel"] = SurfacePanel,
                ["surface.panel_edge"] = SurfacePanelEdge,
                ["surface.sunk"] = SurfaceSunk,
                ["surface.row_highlight"] = SurfaceRowHighlight,
                ["surface.scrim"] = SurfaceScrim,
                ["text.primary"] = TextPrimary,
                ["text.secondary"] = TextSecondary,
                ["text.on_color"] = TextOnColor,
                ["text.outline"] = TextOutline,
                ["button.primary"] = ButtonPrimary,
                ["button.primary_top"] = ButtonPrimaryTop,
                ["button.primary_edge"] = ButtonPrimaryEdge,
                ["button.secondary"] = ButtonSecondary,
                ["button.secondary_edge"] = ButtonSecondaryEdge,
                ["button.icon"] = ButtonIcon,
                ["button.icon_edge"] = ButtonIconEdge,
                ["button.icon_glyph"] = ButtonIconGlyph,
                ["button.dark"] = ButtonDark,
                ["pill.level"] = PillLevel,
                ["pill.level_edge"] = PillLevelEdge,
                ["pill.level_super_hard"] = PillLevelSuperHard,
                ["pill.petals"] = PillPetals,
                ["pill.petals_edge"] = PillPetalsEdge,
                ["badge.hard"] = BadgeHard,
                ["badge.super_hard"] = BadgeSuperHard,
                ["badge.count"] = BadgeCount,
                ["accent.plus"] = AccentPlus,
                ["petal.fill"] = PetalFill,
                ["petal.center"] = PetalCenter,
                ["petal.edge"] = PetalEdge,
                ["state.danger"] = StateDanger,
                ["state.lock"] = StateLock,
                ["state.lock_bg"] = StateLockBg,
                ["state.stuck"] = StateStuck,
                ["state.link"] = StateLink,
                ["state.link_2"] = StateLink2,
                ["state.link_3"] = StateLink3,
                ["medal.gold"] = MedalGold,
                ["medal.silver"] = MedalSilver,
                ["medal.bronze"] = MedalBronze,
                ["booster.extra_slot"] = BoosterExtraSlot,
                ["booster.shuffle"] = BoosterShuffle,
                ["booster.return"] = BoosterReturn,
                ["booster.bloom_burst"] = BoosterBloomBurst,
                ["backdrop.sky_top"] = BackdropSkyTop,
                ["backdrop.sky_bottom"] = BackdropSkyBottom,
                ["backdrop.hill_far"] = BackdropHillFar,
                ["backdrop.hill_near"] = BackdropHillNear,
                ["backdrop.bush"] = BackdropBush,
                ["backdrop.blossom"] = BackdropBlossom,
                ["backdrop.ruin"] = BackdropRuin,
                ["wordmark.fill"] = WordmarkFill,
                ["wordmark.outline"] = WordmarkOutline,
                ["tile.ground"] = TileGround,
                ["tile.stone"] = TileStone,
                ["tile.stone_edge"] = TileStoneEdge,
                ["tile.mystery"] = TileMystery,
                ["ui.promo.badge"] = PromoBadge,
                ["ui.promo.badge_label"] = PromoBadgeLabel,
                ["ui.bubble.blue"] = BubbleBlue,
                ["ui.bubble.red"] = BubbleRed,
                ["ui.bubble.purple"] = BubblePurple,
                ["ui.bubble.teal"] = BubbleTeal,
                ["ui.bubble.orange"] = BubbleOrange,
                ["ui.bubble.green"] = BubbleGreen,
                ["ui.bubble.pink"] = BubblePink,
                ["ui.header.pill"] = HeaderPill,
                ["ui.progress.channel"] = ProgressChannel,
                ["ui.progress.fill"] = ProgressFill,
                ["ui.progress.fill_top"] = ProgressFillTop,
                ["ui.progress.fill_deep"] = ProgressFillDeep,
                ["ui.progress.blue.top"] = ProgressBlueTop,
                ["ui.progress.blue.fill"] = ProgressBlue,
                ["ui.progress.blue.deep"] = ProgressBlueDeep,
                ["ui.progress.orange.top"] = ProgressOrangeTop,
                ["ui.progress.orange.fill"] = ProgressOrange,
                ["ui.progress.orange.deep"] = ProgressOrangeDeep,
                ["ui.progress.pink.top"] = ProgressPinkTop,
                ["ui.progress.pink.fill"] = ProgressPink,
                ["ui.progress.pink.deep"] = ProgressPinkDeep,
                ["ui.progress.purple.top"] = ProgressPurpleTop,
                ["ui.progress.purple.fill"] = ProgressPurple,
                ["ui.progress.purple.deep"] = ProgressPurpleDeep,
                ["ui.progress.gold.top"] = ProgressGoldTop,
                ["ui.progress.gold.fill"] = ProgressGold,
                ["ui.progress.gold.deep"] = ProgressGoldDeep,
                ["ui.progress.red.top"] = ProgressRedTop,
                ["ui.progress.red.fill"] = ProgressRed,
                ["ui.progress.red.deep"] = ProgressRedDeep,
                ["ui.explainer.veil"] = ExplainerVeil,
                ["ui.explainer.caption_top"] = ExplainerCaptionTop,
                ["ui.explainer.caption_bottom"] = ExplainerCaptionBottom,
                ["ui.explainer.outline"] = ExplainerOutline,
                ["ui.explainer.key_top"] = ExplainerKeyTop,
                ["ui.explainer.key"] = ExplainerKey,
                ["ui.explainer.prize_top"] = ExplainerPrizeTop,
                ["ui.explainer.prize"] = ExplainerPrize,
                ["ui.explainer.arrow"] = ExplainerArrow,
                ["ui.explainer.arrow_light"] = ExplainerArrowLight,
                ["ui.explainer.arrow_rim"] = ExplainerArrowRim,
                ["ui.explainer.arrow_side"] = ExplainerArrowSide,
                ["ui.explainer.arrow_edge"] = ExplainerArrowEdge,
                ["ui.explainer.shadow"] = ExplainerShadow,
                ["ui.explainer.spot"] = ExplainerSpot,
                ["ui.explainer.band"] = ExplainerBand,
                ["ui.explainer.band_edge"] = ExplainerBandEdge,
                ["ui.explainer.band_outline"] = ExplainerBandOutline,
                ["ui.explainer.tap_top"] = ExplainerTapTop,
                ["ui.explainer.tap_bottom"] = ExplainerTapBottom,
                ["ui.explainer.tap_outline"] = ExplainerTapOutline,
                ["ui.eggtrail.sky"] = EggTrailSky,
                ["ui.eggtrail.sand"] = EggTrailSand,
                ["ui.eggtrail.crack"] = EggTrailCrack,
                ["ui.eggtrail.ink"] = EggTrailInk,
                ["ui.eggtrail.dusk"] = EggTrailDusk,
                ["ui.bingo.paper"] = BingoPaper,
                ["ui.bingo.won"] = BingoWon,
                ["ui.bingo.ring"] = BingoRing,
                ["ui.bingo.ring_deep"] = BingoRingDeep,
                ["ui.bingo.dusk"] = BingoDusk,
                ["ui.bingo.lit"] = BingoLit,
                ["ui.heartweek.tip_top"] = HeartWeekTipTop,
                ["ui.heartweek.tip_bottom"] = HeartWeekTipBottom,
                ["ui.heartweek.tip_line"] = HeartWeekTipLine,
                ["ui.heartweek.tip_shadow"] = HeartWeekTipShadow,
                ["ui.profile.count"] = ProfileCount,
                ["ui.profile.count_line"] = ProfileCountLine,
                ["ui.profile.soft"] = ProfileSoft,
                ["ui.profile.goals"] = ProfileGoals,
                ["ui.profile.glow"] = ProfileGlow,
                ["ui.profile.bar"] = ProfileBar,
                ["ui.profile.bar_line"] = ProfileBarLine,
                ["ui.profile.bar_top"] = ProfileBarTop,
                ["ui.profile.bar_fill"] = ProfileBarFill,
                ["ui.profile.done_top"] = ProfileDoneTop,
                ["ui.profile.done"] = ProfileDone,
                ["ui.memory.paper"] = MemoryPaper,
                ["ui.memory.paper_low"] = MemoryPaperLow,
                ["ui.memory.paper_edge"] = MemoryPaperEdge,
                ["ui.memory.shadow"] = MemoryShadow,
                ["ui.memory.place"] = MemoryPlace,
                ["ui.memory.place_line"] = MemoryPlaceLine,
                ["ui.memory.stamp"] = MemoryStamp,
                ["ui.memory.sky"] = MemorySky,
                ["ui.memory.sky_deep"] = MemorySkyDeep,
                ["ui.memory.sun"] = MemorySun,
                ["ui.memory.rose"] = MemoryRose,
                ["ui.memory.rooftop"] = MemoryRooftop,
                ["ui.memory.rooftop_deep"] = MemoryRooftopDeep,
                ["ui.memory.earthday"] = MemoryEarthDay,
                ["ui.memory.earthday_deep"] = MemoryEarthDayDeep,
                ["ui.album.pill"] = AlbumPill,
                ["ui.album.pill_line"] = AlbumPillLine,
                ["ui.album.done"] = AlbumDone,
                ["ui.album.page_back"] = AlbumPageBack,
                ["ui.album.page_fold"] = AlbumPageFold,
                ["ui.album.page_edge"] = AlbumPageEdge,
                ["ui.leaderboard.bg"] = LeaderboardBackground,
                ["ui.leaderboard.tab"] = LeaderboardTab,
                ["ui.leaderboard.tab_gold"] = LeaderboardTabGold,
                ["ui.leaderboard.tab_silver"] = LeaderboardTabSilver,
                ["ui.leaderboard.tab_bronze"] = LeaderboardTabBronze,
                ["ui.leaderboard.tab_you"] = LeaderboardTabYou,
                ["ui.leaderboard.row_you"] = LeaderboardRowYou,
                ["ui.leaderboard.timer"] = LeaderboardTimer,
                ["ui.leaderboard.caption"] = LeaderboardCaption,
                ["ui.tabs.track"] = TabsTrack,
                ["ui.tabs.track_deep"] = TabsTrackDeep,
                ["ui.tabs.track_rim"] = TabsTrackRim,
                ["ui.tabs.track_rim_low"] = TabsTrackRimLow,
                ["ui.tabs.raised"] = TabsRaised,
                ["ui.tabs.raised_deep"] = TabsRaisedDeep,
                ["ui.tabs.raised_line"] = TabsRaisedLine,
                ["ui.tabs.pill"] = TabsPill,
                ["ui.tabs.pill_top"] = TabsPillTop,
                ["ui.tabs.pill_lip"] = TabsPillLip,
                ["ui.tabs.pill_line"] = TabsPillLine,
                ["ui.tabs.label_on"] = TabsLabelOn,
                ["ui.offer.glass_top"] = OfferGlassTop,
                ["ui.offer.glass"] = OfferGlass,
                ["ui.offer.glass_line"] = OfferGlassLine,
                ["ui.offer.rim_light"] = OfferRimLight,
                ["ui.offer.rim_shade"] = OfferRimShade,
                ["ui.offer.rim_edge"] = OfferRimEdge,
                ["ui.offer.logo_gold_top"] = OfferLogoGoldTop,
                ["ui.offer.logo_gold"] = OfferLogoGold,
                ["ui.offer.logo_blue_top"] = OfferLogoBlueTop,
                ["ui.offer.logo_blue"] = OfferLogoBlue,
                ["ui.offer.logo_outline"] = OfferLogoOutline,
                ["pod.mystery"] = PodMystery,
                ["pod.mystery_mark"] = PodMysteryMark,
                ["special.gate"] = SpecialGate,
                ["special.fountain"] = SpecialFountain,
                ["special.chest"] = SpecialChest,
                ["special.statue"] = SpecialStatue,
                ["special.bridge"] = SpecialBridge,
                ["currency.reward_basket"] = RewardBasket,
                ["garden.plate_top"] = GardenPlateTop,
                ["garden.plate_bottom"] = GardenPlateBottom,
                ["garden.plate_depth_color"] = GardenPlateDepth,
                ["garden.outline"] = GardenOutline,
                ["garden.wood"] = GardenWood,
                ["garden.wood_depth"] = GardenWoodDepth,
                ["garden.paper_top"] = GardenPaperTop,
                ["garden.paper_bottom"] = GardenPaperBottom,
                ["garden.well"] = GardenWell,
                ["garden.well_edge"] = GardenWellEdge,
                ["garden.tab_sunk"] = GardenTabSunk,
                ["garden.badge"] = GardenBadge,
                ["garden.badge_ring"] = GardenBadgeRing,
                ["garden.shadow"] = GardenShadow,
                ["minigame.volume.sky"] = MinigameSky,
                ["minigame.volume.shadow"] = MinigameShadow,
                ["minigame.volume.stone_warm"] = MinigameStoneWarm,
                ["minigame.volume.stone_cool"] = MinigameStoneCool,
                ["minigame.volume.porcelain_cool"] = MinigamePorcelainCool,
                ["minigame.volume.shard_blue"] = MinigameShardBlue,
                ["minigame.volume.shard_lilac"] = MinigameShardLilac,
                ["minigame.volume.shard_pink"] = MinigameShardPink,
                ["minigame.slingshot.veil"] = SlingshotVeil,
                ["minigame.garden.gem.i"] = GardenGemI,
                ["minigame.garden.gem.o"] = GardenGemO,
                ["minigame.garden.gem.t"] = GardenGemT,
                ["minigame.garden.gem.l"] = GardenGemL,
                ["minigame.garden.gem.j"] = GardenGemJ,
                ["minigame.garden.gem.s"] = GardenGemS,
                ["minigame.garden.gem.z"] = GardenGemZ,
                ["minigame.chest.title_top"] = ChestTitleTop,
                ["minigame.chest.title_bottom"] = ChestTitleBottom,
                ["minigame.chest.words_bottom"] = ChestWordsBottom,
                ["minigame.chest.count_bottom"] = ChestCountBottom,
                ["minigame.chest.outline"] = ChestOutline,
                ["minigame.garden.carve_deep"] = GardenCarveDeep,
                ["minigame.garden.carve"] = GardenCarve,
                ["minigame.garden.carve_light"] = GardenCarveLight,
                ["minigame.garden.earth"] = GardenEarth,
                ["minigame.droplet.mist_edge"] = DropletMistEdge,
                ["minigame.droplet.mist"] = DropletMist,
                ["minigame.droplet.shade"] = DropletShade,
                ["minigame.droplet.glow"] = DropletGlow,
                ["minigame.droplet.light"] = DropletLight,
                ["minigame.droplet.clear"] = DropletClear,
                ["minigame.droplet.rim"] = DropletRim,
                ["minigame.nectar.right"] = NectarRight,
                ["minigame.nectar.elsewhere"] = NectarElsewhere,
                ["minigame.nectar.absent"] = NectarAbsent,
                ["minigame.nectar.well"] = NectarWell,
                ["minigame.nectar.glow"] = NectarGlow,
                ["minigame.nectar.sign_ink"] = NectarSignInk,
                ["minigame.nectar.sign_words"] = NectarSignWords,
                ["minigame.nectar.flood"] = NectarFlood,
                ["minigame.rooftop.backdrop"] = RooftopBackdrop,
                ["minigame.rooftop.logo_pink_top"] = RooftopLogoPinkTop,
                ["minigame.rooftop.logo_pink"] = RooftopLogoPink,
                ["minigame.rooftop.logo_outline"] = RooftopLogoOutline,
                ["minigame.rooftop.heart"] = RooftopHeart,
                ["minigame.rooftop.heart_top"] = RooftopHeartTop,
                ["minigame.rooftop.heart_deep"] = RooftopHeartDeep,
                ["minigame.rooftop.marker_edge"] = RooftopMarkerEdge,
                ["minigame.rooftop.marker_ring"] = RooftopMarkerRing,
                ["minigame.rooftop.marker_shade"] = RooftopMarkerShade,
                ["minigame.rooftop.tip_face"] = RooftopTipFace,
                ["minigame.rooftop.tip_ink"] = RooftopTipInk,
                ["minigame.rooftop.finale_black"] = RooftopFinaleBlack,
                ["minigame.earthday.backdrop"] = EarthDayBackdrop,
                ["minigame.earthday.logo_green_top"] = EarthDayLogoGreenTop,
                ["minigame.earthday.logo_green"] = EarthDayLogoGreen,
                ["minigame.earthday.logo_blue_top"] = EarthDayLogoBlueTop,
                ["minigame.earthday.logo_blue"] = EarthDayLogoBlue,
                ["minigame.earthday.logo_outline"] = EarthDayLogoOutline,
                ["minigame.earthday.shovel"] = EarthDayShovel,
                ["minigame.earthday.shovel_top"] = EarthDayShovelTop,
                ["minigame.earthday.shovel_deep"] = EarthDayShovelDeep,
                ["minigame.earthday.marker_edge"] = EarthDayMarkerEdge,
                ["minigame.earthday.marker_ring"] = EarthDayMarkerRing,
                ["minigame.earthday.marker_shade"] = EarthDayMarkerShade,
                ["minigame.earthday.tip_face"] = EarthDayTipFace,
                ["minigame.earthday.tip_ink"] = EarthDayTipInk,
                ["minigame.earthday.finale_black"] = EarthDayFinaleBlack,
                ["minigame.earthday.hint"] = EarthDayHint,
                ["minigame.earthday.hint_glow"] = EarthDayHintGlow,
                ["minigame.earthday.sketch_paper"] = EarthDaySketchPaper,
                ["minigame.earthday.band"] = EarthDayBand,
                ["minigame.earthday.band_edge"] = EarthDayBandEdge,
                ["minigame.earthday.dust"] = EarthDayDust,
                ["minigame.rooftop.band"] = RooftopBand,
                ["minigame.rooftop.band_edge"] = RooftopBandEdge,
                ["ui.sketch.veil"] = SketchVeil,
                ["ui.sketch.frame"] = SketchFrame,
                ["ui.sketch.frame_top"] = SketchFrameTop,
                ["ui.sketch.frame_edge"] = SketchFrameEdge,
                ["ui.sketch.mat"] = SketchMat,
                ["ui.sketch.pin"] = SketchPin,
                ["ui.sketch.pin_deep"] = SketchPinDeep,
                ["ui.sketch.pin_light"] = SketchPinLight,
                ["ui.sketch.ink"] = SketchInk,
                ["minigame.butterfly.night_top"] = ButterflyNightTop,
                ["minigame.butterfly.night_bottom"] = ButterflyNightBottom,
                ["minigame.butterfly.shadow"] = ButterflyShadow,
                ["minigame.butterfly.aim_hit"] = ButterflyAimHit,
                ["minigame.butterfly.aim_bee"] = ButterflyAimBee,
                ["minigame.butterfly.title"] = ButterflyTitle,
                ["minigame.butterfly.plaque_ink"] = ButterflyPlaqueInk,
                ["minigame.butterfly.outline"] = ButterflyOutline,
                ["minigame.butterfly.net_glow"] = ButterflyNetGlow,
                ["minigame.butterfly.plaque"] = ButterflyPlaque,
                ["minigame.butterfly.veil"] = ButterflyVeil,
                ["minigame.butterfly.net.circle"] = ButterflyNetCircle,
                ["minigame.butterfly.net.oval"] = ButterflyNetOval,
                ["minigame.butterfly.net.triangle"] = ButterflyNetTriangle,
                ["minigame.butterfly.net.square"] = ButterflyNetSquare,
                ["minigame.butterfly.net.diamond"] = ButterflyNetDiamond,
                ["minigame.butterfly.net.hexagon"] = ButterflyNetHexagon,
                ["minigame.butterfly.net.capsule"] = ButterflyNetCapsule,
                ["minigame.butterfly.net.corner"] = ButterflyNetCorner,
                ["minigame.butterfly.net.cross"] = ButterflyNetCross,
                ["minigame.butterfly.net.heart"] = ButterflyNetHeart,
                ["minigame.butterfly.net.star"] = ButterflyNetStar,
                ["minigame.butterfly.net.flower"] = ButterflyNetFlower,
                ["minigame.flowerpop.water"] = FlowerPopWater,
                ["minigame.flowerpop.water_deep"] = FlowerPopWaterDeep,
                ["minigame.flowerpop.title"] = FlowerPopTitle,
                ["minigame.flowerpop.outline"] = FlowerPopOutline,
                ["minigame.flowerpop.ink"] = FlowerPopInk,
                ["minigame.flowerpop.cut"] = FlowerPopCut,
                ["minigame.flowerpop.digit"] = FlowerPopDigit,
                ["minigame.flowerpop.digit_outline"] = FlowerPopDigitOutline,
                ["minigame.flowerpop.foam_edge"] = FlowerPopFoamEdge,
                ["minigame.flowerpop.foam"] = FlowerPopFoam,
                ["minigame.flowerpop.foam_crest"] = FlowerPopFoamCrest,
                ["minigame.flowerpop.foam_tail"] = FlowerPopFoamTail,
                ["minigame.flowerpop.shadow"] = FlowerPopShadow,
                ["minigame.flowerpop.ripple"] = FlowerPopRipple,
                ["ui.bloomrewards.well"] = BloomRewardsWell,
                ["ui.bloomrewards.track"] = BloomRewardsTrack,
                ["ui.bloomrewards.track_pale"] = BloomRewardsTrackPale,
                ["ui.popup.face"] = PopupFace,
                ["ui.bloomrewards.sand_well"] = RewardsSandWell,
                ["ui.bloomrewards.sand_track"] = RewardsSandTrack,
                ["ui.reward.tip_face"] = RewardTipFace,
                ["ui.reward.tip_line"] = RewardTipLine,
                ["ui.reward.tip_ink"] = RewardTipInk,
                ["ui.bloompass.panel"] = BloomPassPanel,
                ["ui.bloompass.panel_rim"] = BloomPassPanelRim,
                ["ui.bloompass.well"] = BloomPassWell,
                ["ui.bloompass.track"] = BloomPassTrack,
                ["ui.bloompass.track_fill"] = BloomPassTrackFill,
                ["ui.bloompass.line"] = BloomPassLine,
                ["ui.bloompass.glow"] = BloomPassGlow,
                ["ui.bloompass.disc_rim"] = BloomPassDiscRim,
                ["ui.bloompass.dim"] = BloomPassDim,
                ["ui.gardenrace.grass"] = GardenRaceGrass,
                ["ui.gardenrace.you_outline"] = GardenRaceYouOutline,
                ["ui.gardenrace.medal"] = GardenRaceMedal,
                ["ui.gardenrace.medal_rim"] = GardenRaceMedalRim,
                ["ui.gardenrace.glow"] = GardenRaceGlow,
                ["ui.gardenrace.shadow"] = GardenRaceShadow,
                ["ui.gardenrace.done"] = GardenRaceDone,
                ["ui.gardenrace.finish_dark"] = GardenRaceFinishDark,
                ["ui.gardenrace.finish_light"] = GardenRaceFinishLight,
                ["ui.balloonbattle.sky"] = BalloonBattleSky,
                ["ui.balloonbattle.outline"] = BalloonBattleOutline,
                ["ui.balloonbattle.glow"] = BalloonBattleGlow,
                ["ui.balloonbattle.you"] = BalloonBattleYou,
                ["ui.balloonbattle.you_deep"] = BalloonBattleYouDeep,
                ["ui.balloonbattle.ring"] = BalloonBattleRing,
                ["ui.balloonbattle.ring_line"] = BalloonBattleRingLine,
                ["ui.balloonbattle.timer"] = BalloonBattleTimer,
                ["ui.balloonbattle.timer_rim"] = BalloonBattleTimerRim,
                ["ui.balloonbattle.speed"] = BalloonBattleSpeed,
                ["ui.lives.heart_ink"] = LivesHeartInk,
                ["minigame.treasure.sea_top"] = TreasureSeaTop,
                ["minigame.treasure.sea_bottom"] = TreasureSeaBottom,
                ["minigame.treasure.night_top"] = TreasureNightTop,
                ["minigame.treasure.night_bottom"] = TreasureNightBottom,
                ["minigame.treasure.shadow"] = TreasureShadow,
                ["minigame.treasure.light"] = TreasureLight,
                ["minigame.treasure.choice"] = TreasureChoice,
                ["minigame.treasure.fog"] = TreasureFog,
                ["minigame.treasure.wood"] = TreasureWood,
                ["minigame.treasure.die"] = TreasureDie,
                ["minigame.treasure.route"] = TreasureRoute,
                ["minigame.treasure.ink"] = TreasureInk,
                ["minigame.treasure.shade"] = TreasureShade,
                ["minigame.treasure.parchment"] = TreasureParchment,
                ["ui.team.sprig"] = TeamSprig,
                ["ui.team.sprig_pale"] = TeamSprigPale,
                ["ui.team.bloom"] = TeamBloom,
                ["ui.team.bloom_pale"] = TeamBloomPale,
                ["ui.team.twig"] = TeamTwig,
                ["ui.team.twig_pale"] = TeamTwigPale,
                ["ui.team.drop"] = TeamDrop,
                ["ui.team.drop_pale"] = TeamDropPale,
                ["ui.team.rim_gold"] = TeamRimGold,
                ["ui.team.rim_tan"] = TeamRimTan,
                ["ui.team.ring"] = TeamRing,
                ["ui.team.off_top"] = TeamOffTop,
                ["ui.team.off_bottom"] = TeamOffBottom,
                ["ui.team.glass"] = TeamGlass,
                ["ui.team.hint"] = TeamHint,
                ["ui.team.toast"] = TeamToast,
                ["ui.team.title_line"] = TeamTitleLine,
                ["ui.team.panel_rim"] = TeamPanelRim,
                ["ui.team.panel_top"] = TeamPanelTop,
                ["ui.team.panel_bottom"] = TeamPanelBottom,
                ["ui.team.panel_face_top"] = TeamPanelFaceTop,
                ["ui.team.panel_face_bottom"] = TeamPanelFaceBottom,
                ["ui.team.panel_line"] = TeamPanelLine,
                ["ui.team.ink"] = TeamInk,
                ["ui.team.card_top"] = TeamCardTop,
                ["ui.team.card_bottom"] = TeamCardBottom,
                ["ui.team.card_line"] = TeamCardLine,
                ["ui.team.card_chosen_top"] = TeamCardChosenTop,
                ["ui.team.card_chosen_bottom"] = TeamCardChosenBottom,
                ["ui.team.card_chosen_line"] = TeamCardChosenLine,
                ["ui.team.card_shade"] = TeamCardShade,
                ["ui.team.glow"] = TeamGlow,
                ["ui.team.glow_floor"] = TeamGlowFloor,
                ["ui.team.ring_fill"] = TeamRingFill,
                ["ui.team.ring_line"] = TeamRingLine,
                ["ui.team.star"] = TeamStar,
                ["ui.team.shadow"] = TeamShadow,
                ["ui.team.shadow_core"] = TeamShadowCore,
                ["ui.team.tip_face"] = TeamTipFace,
                ["ui.team.tip_line"] = TeamTipLine,
                ["ui.team.tip_ink"] = TeamTipInk,
                ["ui.team.glass_deep"] = TeamGlassDeep,
                ["ui.frame.shine"] = FrameShine,
                ["ui.frame.glow_center"] = FrameGlowCenter,
                ["ui.frame.glow_edge"] = FrameGlowEdge,
                ["ui.frame.sparkle"] = FrameSparkle,
                ["ui.frame.sparkle_glow"] = FrameSparkleGlow,
                ["ui.frame.paw"] = FramePaw,
                ["ui.frame.paw_shadow"] = FramePawShadow,
                ["ui.frame.particle_light"] = FrameParticleLight,
                ["ui.frame.dew"] = FrameDew,
                ["ui.frame.dew_deep"] = FrameDewDeep,
                ["ui.frame.petal"] = FramePetal,
                ["ui.frame.petal_deep"] = FramePetalDeep,
                ["garden.label_fill_top"] = GardenLabelFillTop,
                ["garden.label_fill_bottom"] = GardenLabelFillBottom,
                ["garden.label_plain"] = GardenLabelPlain,
                ["garden.leaf_1"] = GardenLeaf1,
                ["garden.leaf_2"] = GardenLeaf2,
                ["garden.leaf_3"] = GardenLeaf3,
                ["garden.leaf_line"] = GardenLeafLine,
                ["garden.flower"] = GardenFlower,
                ["garden.flower_line"] = GardenFlowerLine,
                ["garden.flower_center"] = GardenFlowerCenter,
                ["garden.flower_center_line"] = GardenFlowerCenterLine,
                ["garden.glow"] = GardenGlow,
                ["fx.glass"] = FxGlass,
                ["fx.glass_rim"] = FxGlassRim,
                ["fx.firefly"] = FxFirefly,
                ["fx.firefly_glow"] = FxFireflyGlow,
                ["fx.confetti_pink"] = FxConfettiPink,
                ["fx.ufo.hull"] = FxUfoHull,
                ["fx.ufo.shine"] = FxUfoShine,
                ["fx.ufo.line"] = FxUfoLine,
                ["fx.ufo.pilot"] = FxUfoPilot,
                ["fx.ufo.beam"] = FxUfoBeam,
                ["fx.ninja.band"] = FxNinjaBand,
                ["fx.ninja.line"] = FxNinjaLine,
                ["wood.light"] = WoodLight,
                ["wood.mid"] = WoodMid,
                ["wood.grain"] = WoodGrain,
                ["wood.edge"] = WoodEdge,
                ["wood.line"] = WoodLine,
                ["wood.dark"] = WoodDark,
                ["wood.dark_top"] = WoodDarkTop,
                ["wood.dark_line"] = WoodDarkLine,
                ["stone.top"] = StoneTop,
                ["stone.face"] = StoneFace,
                ["stone.lip"] = StoneLip,
                ["stone.line"] = StoneLine,
                ["stone.moss"] = StoneMoss,
                ["parchment.top"] = ParchmentTop,
                ["parchment.bottom"] = ParchmentBottom,
                ["parchment.edge"] = ParchmentEdge,
                ["parchment.line"] = ParchmentLine,
                ["parchment.well"] = ParchmentWell,
                ["cream.face"] = CreamFace,
                ["cream.top"] = CreamTop,
                ["cream.lip"] = CreamLip,
                ["cream.line"] = CreamLine,
                ["ink.brown"] = InkBrown,
                ["ink.title"] = InkTitle,
                ["ink.brown_soft"] = InkBrownSoft,
                ["close.face"] = CloseFace,
                ["close.rim"] = CloseRim,
                ["close.rim_edge"] = CloseRimEdge,
                ["close.mark_bevel"] = CloseMarkBevel,
                ["lotus.fill"] = LotusFill,
                ["lotus.tip"] = LotusTip,
                ["lotus.line"] = LotusLine,
                ["badge.green"] = BadgeGreen,
                ["lawn.light"] = LawnLight,
                ["lawn.dark"] = LawnDark,
                ["foliage.deep"] = FoliageDeep,
                ["foliage.mid"] = Foliage,
                ["foliage.light"] = FoliageLight,
                ["ivy.leaf"] = IvyLeaf,
                ["ivy.line"] = IvyLine,
                ["button.blue"] = ButtonBlue,
                ["button.orange"] = ButtonOrange,
                ["ray.light"] = RayLight,
                ["water.top"] = WaterTop,
                ["water.deep"] = WaterDeep,
                ["water.foam"] = WaterFoam,
                ["board.surface"] = BoardSurface,
                ["board.surface_shade"] = BoardSurfaceShade,
            };

            /// <summary>The medal color of ranks 1–3, or null for other ranks.</summary>
            public static Rgba? Medal(int rank) => rank switch
            {
                1 => MedalGold,
                2 => MedalSilver,
                3 => MedalBronze,
                _ => null,
            };
        }

        /// <summary>Corner radii as a fraction of the shape's shorter side.</summary>
        public static class Radius
        {
            public const float Pill = 0.5f;
            public const float Card = 0.08f;
            public const float CardMin = 40f;
            public const float Tile = 0.22f;
            public const float Pod = 0.2f;
            public const float Slot = 0.22f;
            public const float Row = 0.25f;
        }

        /// <summary>
        /// The board's text styles. Since spec 003 (Clarifications, 2A) every label is sentence case ("Play"); only
        /// <see cref="Badge"/> (HARD, SUPER HARD) stays uppercase. Bold styles use Nunito ExtraBold, the others Nunito
        /// SemiBold (spec 003 contracts/fonts.md).
        /// </summary>
        public static class Type
        {
            public static readonly TypeStyle Wordmark = new TypeStyle("type.wordmark", 170f, true, false, 12f, 110f);
            public static readonly TypeStyle Title = new TypeStyle("type.title", 64f, true, false, 0f, 44f);
            public static readonly TypeStyle TitleCaps = new TypeStyle("type.title_caps", 60f, true, false, 0f, 42f);
            public static readonly TypeStyle LevelHome = new TypeStyle("type.level_home", 84f, true, false, 0f, 60f);
            public static readonly TypeStyle LevelPill = new TypeStyle("type.level_pill", 52f, true, false, 3f, 38f);
            public static readonly TypeStyle ButtonLarge = new TypeStyle("type.button_large", 92f, true, false, 4f, 60f);
            public static readonly TypeStyle Button = new TypeStyle("type.button", 60f, true, false, 3f, 40f);
            public static readonly TypeStyle ButtonSecondary = new TypeStyle("type.button_secondary", 48f, true, false, 0f, 34f);
            public static readonly TypeStyle Body = new TypeStyle("type.body", 40f, false, false, 0f, 30f);
            public static readonly TypeStyle Caption = new TypeStyle("type.caption", 32f, false, false, 0f, 26f);
            public static readonly TypeStyle Count = new TypeStyle("type.count", 40f, true, false, 3f, 30f);
            public static readonly TypeStyle Badge = new TypeStyle("type.badge", 28f, true, true, 0f, 22f);
            public static readonly TypeStyle Reward = new TypeStyle("type.reward", 72f, true, false, 3f, 48f);

            public static IReadOnlyList<TypeStyle> All { get; } = new[]
            {
                Wordmark, Title, TitleCaps, LevelHome, LevelPill, ButtonLarge, Button, ButtonSecondary, Body, Caption, Count, Badge, Reward,
            };
        }

        public static class Space
        {
            public const float Xs = 8f;
            public const float S = 16f;
            public const float M = 28f;
            public const float L = 44f;
            public const float Xl = 72f;
        }

        public static class Size
        {
            public const float TouchMin = 132f;
            public const float IconButton = 132f;
            public const float BoosterButton = 150f;
            public const float PrimaryHeight = 150f;
            public const float PrimaryHeightSmall = 126f;
            public const float SecondaryHeight = 110f;
            public const float Margin = 44f;

            /// <summary>PLAY on Home: shorter and taller than spec 002, about 2.6 : 1 (spec 003 FR-011).</summary>
            public const float PlayWidth = 540f;

            public const float PlayHeight = 204f;

            /// <summary>The main button of a card (NEXT, RESUME, CLAIM, CONTINUE), narrower and centered.</summary>
            public const float CardPrimaryWidth = 620f;

            /// <summary>Its height (the owner, 2026-10-06: the pause card's buttons felt thin; it was 140).</summary>
            public const float CardPrimaryHeight = 160f;

            /// <summary>The height of a card's secondary buttons (it was <see cref="SecondaryHeight"/>, 110).</summary>
            public const float CardSecondaryHeight = 136f;

            /// <summary>The secondary buttons of a card (HOME, RESTART, SETTINGS).</summary>
            public const float CardSecondaryWidth = 580f;

            /// <summary>A booster tile of the booster bar (spec 003 FR-031, contracts/booster-tile.md).</summary>
            public const float BoosterTileWidth = 152f;

            public const float BoosterTileHeight = 156f;

            /// <summary>The wooden sign over the win and milestone cards (spec 005 contracts/look.md §4.4).</summary>
            public const float WinSignHeight = 146f;

            /// <summary>The finished picture on the win card (spec 005 §4.4).</summary>
            public const float WinPictureHeight = 520f;

            /// <summary>The reward pill of the win and milestone cards (spec 005 §4.4).</summary>
            public const float RewardPillHeight = 104f;
        }

        /// <summary>
        /// The finger on a page that scrolls (spec 005 FR-041, the owner's request of 2026-10-06; <see cref="TouchGesture"/>),
        /// in density-independent pixels (dp: 160 to the inch), so a finger moves as far on every phone: each host turns them
        /// into its pixels with its screen's density (<see cref="Pixels"/>).
        /// </summary>
        public static class Touch
        {
            /// <summary>
            /// <c>touch.slop</c>: a finger that moves farther than this from where it went down on a page that scrolls drags
            /// it and never taps (Android's own touch slop is 8 dp; Unity's <c>EventSystem.pixelDragThreshold</c>).
            /// </summary>
            public const float SlopDp = 10f;

            /// <summary><c>touch.swipe</c>: a drag at least this long along its main direction turns a paged list's page.</summary>
            public const float SwipeDp = 40f;

            /// <summary>The dp of a phone 360 dp wide, for a host that cannot tell its screen's density (<see cref="Pixels"/>).</summary>
            public const float FallbackWidthDp = 360f;

            /// <summary>
            /// <paramref name="dp"/> in a host's pixels: with its screen's <paramref name="dpi"/> (dots per inch), else (0 or
            /// less: unknown) as on a phone <see cref="FallbackWidthDp"/> wide over <paramref name="screenWidth"/> pixels.
            /// </summary>
            public static float Pixels(float dp, float dpi, float screenWidth) =>
                dpi > 0f ? dp * dpi / 160f : dp * Math.Max(1f, screenWidth) / FallbackWidthDp;
        }

        public static class Elevation
        {
            /// <summary>The darker lower edge of raised elements (buttons, pills, tiles, pods), in reference units.</summary>
            public const float RaisedEdge = 8f;

            public const float CardShadowOffset = 10f;
            public const float CardShadowAlpha = 0.18f;
        }

        public static class Motion
        {
            /// <summary>The press: down within a frame, then a 0.36 s spring back with one overshoot (spec 003 FR-017).</summary>
            public static readonly MotionToken Press = new MotionToken("motion.press", 0.36f, 0.95f);

            /// <summary>The idle breath of the one waiting button (spec 003 FR-019): at most 4%, at least 1.2 s.</summary>
            public static readonly MotionToken Breathe = new MotionToken("motion.breathe", 1.6f, 1.03f);

            /// <summary>Earned Petals count up to their value (spec 003 FR-020).</summary>
            public static readonly MotionToken CountUp = new MotionToken("motion.count_up", 0.8f, 1f);
            public static readonly MotionToken Pop = new MotionToken("motion.pop", 0.22f, 0.85f);
            public static readonly MotionToken Sheet = new MotionToken("motion.sheet", 0.26f, 1f);
            public static readonly MotionToken Reward = new MotionToken("motion.reward", 0.3f, 1f);

            /// <summary>The pulse of a selected booster's glow (spec 003 FR-031).</summary>
            public static readonly MotionToken Glow = new MotionToken("motion.glow", 1.2f, 1f);
        }

        /// <summary>
        /// The Garden recipe's geometry in reference units (spec 003 FR-006 to FR-008, FR-022, FR-023, FR-028;
        /// contracts/garden-tokens.md). The colors are in <see cref="Colors"/> (<c>garden.*</c>) and the color sets in
        /// <see cref="GardenLook"/>.
        /// </summary>
        public static class Garden
        {
            /// <summary>The outline of plates and buttons; small elements use <see cref="OutlineWidthSmall"/>.</summary>
            public const float OutlineWidth = 3f;

            public const float OutlineWidthSmall = 2f;

            /// <summary>How far the button sits inside its plate, by element size.</summary>
            public const float PlateInsetLarge = 11f;

            public const float PlateInsetMedium = 8f;

            public const float PlateInsetSmall = 5f;

            /// <summary>The plate's visible thickness below it.</summary>
            public const float PlateDepth = 6f;

            public const float PlateDepthSmall = 3f;

            /// <summary>The darker band along a button's bottom edge, by element size.</summary>
            public const float LipLarge = 13f;

            public const float LipMedium = 10f;

            public const float LipSmall = 6f;

            /// <summary>The white highlight band across a button's upper part.</summary>
            public const float HighlightAlpha = 0.5f;

            public const float HighlightHeight = 0.36f;

            /// <summary>The wooden frame of cards and the board, and of the slot row.</summary>
            public const float FrameWidth = 6f;

            public const float FrameWidthSlots = 5f;

            public const float FrameDepthCard = 12f;

            public const float FrameDepthBoard = 10f;

            public const float FrameDepthSlots = 8f;

            /// <summary>The volumetric board cells (FR-023).</summary>
            public const float CellLip = 14f;

            public const float CellHighlightAlpha = 0.4f;

            /// <summary>The volumetric pods (FR-022).</summary>
            public const float PodLip = 20f;

            /// <summary>The soft drop shadow under plates and frames.</summary>
            public const float ShadowAlpha = 0.28f;

            /// <summary>The leaves and flowers on the main buttons (FR-011a), as a fraction of the button height.</summary>
            public const float DecorationSize = 0.75f;

            /// <summary>Whether main buttons carry the leaves and flowers (one switch, FR-011a).</summary>
            public static bool Decorations { get; set; } = true;

            /// <summary>The label look (FR-009): outline, extrusion and shadow, as fractions of the font size.</summary>
            public const float LabelOutlineEm = 0.036f;

            public const float LabelExtrudeEm = 0.09f;

            public const float LabelShadowAlpha = 0.3f;

            /// <summary>The plate inset of an element of this height (large ≥ 140, medium ≥ 90, small below).</summary>
            public static float PlateInset(float heightUnits) => heightUnits >= 140f ? PlateInsetLarge : heightUnits >= 90f ? PlateInsetMedium : PlateInsetSmall;

            /// <summary>The lip of an element of this height.</summary>
            public static float Lip(float heightUnits) => heightUnits >= 140f ? LipLarge : heightUnits >= 90f ? LipMedium : LipSmall;

            /// <summary>The outline width of an element of this height.</summary>
            public static float Outline(float heightUnits) => heightUnits >= 90f ? OutlineWidth : OutlineWidthSmall;

            /// <summary>The plate thickness of an element of this height.</summary>
            public static float Depth(float heightUnits) => heightUnits >= 90f ? PlateDepth : PlateDepthSmall;
        }

        /// <summary>The backdrop of a level band, mixed 35% toward its theme (FR-008, FR-066); null theme colors keep the defaults.</summary>
        public static BackdropColors Backdrop(string? themeBackgroundHex, string? themeAccentHex)
        {
            Rgba background = themeBackgroundHex != null ? Rgba.FromHex(themeBackgroundHex) : Colors.BackdropSkyBottom;
            Rgba accent = themeAccentHex != null ? Rgba.FromHex(themeAccentHex) : Colors.BackdropHillFar;
            const float t = 0.35f;
            return new BackdropColors(
                Colors.BackdropSkyTop.Mix(accent, t),
                Colors.BackdropSkyBottom.Mix(background, t),
                Colors.BackdropHillFar.Mix(accent, t),
                Colors.BackdropHillNear.Mix(accent, t * 0.6f),
                Colors.BackdropBush.Mix(accent, t * 0.5f),
                Colors.BackdropBlossom,
                Colors.BackdropRuin.Mix(background, t));
        }

        /// <summary>The lighter top half of a raised tile in a variant color (research R7).</summary>
        public static Rgba TileTop(Rgba variant) => variant.Lighten(0.1f);

        /// <summary>The darker lower edge of a raised tile in a variant color.</summary>
        public static Rgba TileEdge(Rgba variant) => variant.Darken(0.28f);

        /// <summary>The pod card: the variant color mixed 70% toward white (frame 12).</summary>
        public static Rgba PodCard(Rgba variant) => variant.Lighten(0.7f);

        /// <summary>The lower edge of a pod card.</summary>
        public static Rgba PodCardEdge(Rgba variant) => variant.Lighten(0.35f);

        /// <summary>
        /// A pod still waiting in its stack (spec 003 FR-022a): its variant color muted toward grey, so the player can read
        /// what comes next while the exposed pods stay the bright, tappable ones.
        /// </summary>
        public static Rgba PodQueued(Rgba variant) => variant.Mix(Colors.StateStuck, 0.38f);

        /// <summary>
        /// How far a board tile's face is lightened toward <c>garden.paper_top</c> under its character (spec 004 FR-012,
        /// FR-013): 0 is the full variant color, 1 a plain cream tile as in the owner's reference.
        /// </summary>
        public const float CharacterTileMix = 0.7f;

        /// <summary>A target tile's face under its character: the variant color lightened toward the paper (spec 004 R6).</summary>
        public static Rgba CharacterTile(Rgba variant) => variant.Mix(Colors.GardenPaperTop, CharacterTileMix);

        /// <summary>The theme color of a booster's round button.</summary>
        public static Rgba BoosterColor(string boosterId) => boosterId switch
        {
            "extra_slot" => Colors.BoosterExtraSlot,
            "shuffle" => Colors.BoosterShuffle,
            "return" => Colors.BoosterReturn,
            _ => Colors.BoosterBloomBurst,
        };
    }
}
