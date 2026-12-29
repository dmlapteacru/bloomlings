namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The names of the pictures the owner makes (spec 005 <c>pictures.md</c> B, C, D and G): backgrounds, the logo, the
    /// booster icons, the leaf decorations, the bottom menu's icons, the variant icons and the currency lotus. Each build looks for the picture by
    /// its name and draws the code-drawn stand-in while it is missing (FR-019, FR-027):
    /// <list type="bullet">
    /// <item><description>Unity loads <c>Resources/Backgrounds/{name}</c>, <c>Resources/Brand/{name}</c>,
    /// <c>Resources/Icons/{name}</c> and <c>Resources/Decor/{name}</c> (<c>OwnerArt</c>).</description></item>
    /// <item><description>The playtest embeds the same folders and asks its painter for <c>bg/{name}</c>,
    /// <c>brand/{name}</c>, <c>icon/{name}</c> and <c>decor/{name}</c>.</description></item>
    /// </list>
    /// A leaf picture is drawn for the LEFT end (or the top-left corner); the right end mirrors it left to right, and a
    /// button's bottom-right corner turns it half way. Engine-free.
    /// </summary>
    public static class OwnerPictures
    {
        /// <summary>The Resources folder of the backgrounds (<c>Art/Backgrounds/Resources/Backgrounds/</c>).</summary>
        public const string BackgroundFolder = "Backgrounds";

        /// <summary>The Resources folder of the logo (<c>Art/Brand/Resources/Brand/</c>).</summary>
        public const string BrandFolder = "Brand";

        /// <summary>The Resources folder of the booster icons, the variant icons and the lotus (<c>Art/Icons/Resources/Icons/</c>).</summary>
        public const string IconFolder = "Icons";

        /// <summary>The Resources folder of the leaf decorations (<c>Art/Decor/Resources/Decor/</c>).</summary>
        public const string DecorFolder = "Decor";

        /// <summary>
        /// The Resources folder of the profile's avatar pictures (pictures.md I, spec 005 FR-037:
        /// <c>Art/Avatars/Resources/Avatars/</c>, opaque JPEG named by <c>AvatarCatalog</c>); the playtest asks its painter
        /// for <c>avatar/{name}</c>.
        /// </summary>
        public const string AvatarFolder = "Avatars";

        /// <summary>The asset slot every avatar picture fills (the whole avatar disc inside its ring: <see cref="AvatarLook.Picture"/>).</summary>
        public const string AvatarSlot = "ui.avatar";

        /// <summary>B1: the Home garden diorama, without the heroes.</summary>
        public const string Home = "home";

        /// <summary>
        /// The owner's garden of the Home mockup (2026-12-14): a lawn with a stone path, a stone cottage and an arch; the
        /// playtest's mockup Home draws it in the Home slot, the terrace (<see cref="Home"/>) stays for the other looks.
        /// </summary>
        public const string HomeGarden = "home-garden";

        /// <summary>B6: the splash garden.</summary>
        public const string Splash = "splash";

        /// <summary>The Wardrobe's shaded wooden garden pavilion.</summary>
        public const string Wardrobe = "wardrobe";

        /// <summary>The personal profile and editor's quiet pond terrace.</summary>
        public const string Profile = "profile";

        /// <summary>The leaderboard's ceremonial garden avenue.</summary>
        public const string Leaderboard = "leaderboard";

        /// <summary>The collection's shaded botanical archive.</summary>
        public const string Collection = "collection";

        /// <summary>B8: the full-screen win's garden, calm in the middle with soft light from it.</summary>
        public const string Win = "win";

        /// <summary>C1: the wooden "Bloomlings" letters with leaves and flowers.</summary>
        public const string Logo = "logo";

        /// <summary>C2: the optional tagline. Neither build shows it yet (its slot <c>brand.tagline</c> is kept for later).</summary>
        public const string Tagline = "tagline";

        /// <summary>D5: the clover/ivy cluster on the left end of a wooden sign (mirrored for the right end).</summary>
        public const string Ivy = "ivy";

        /// <summary>D6: the leaves with white flowers on the top-left of the "Level complete!" sign (mirrored for the other end).</summary>
        public const string Flowers = "flowers";

        /// <summary>D7: the sprig with a white flower on a main button's top-left corner (turned half way for the bottom right).</summary>
        public const string ButtonLeaves = "button-leaves";

        /// <summary>D8: the leaf cluster at the left end of the drawn wordmark (mirrored for the right).</summary>
        public const string LogoLeaves = "logo-leaves";

        /// <summary>The owner's red round close of every popup (2026-12-12), in the Decor folder; the drawn one stands in.</summary>
        public const string CloseRound = "close-round";

        /// <summary>The owner's green round check of 2026-12-14 (every check badge), in the Decor folder; the drawn ball stands in.</summary>
        public const string CheckRound = "check-round";

        /// <summary>
        /// The owner's blue round info button (2026-12-12), in the Decor folder: Slingshot+'s header's info button since the
        /// owner's word of 2026-12-14 (<c>Kit.InfoButton</c>); a drawn blue ball stands in while it is missing.
        /// </summary>
        public const string InfoRound = "info-round";

        /// <summary>
        /// The owner's animation of Twig shooting his slingshot on Slingshot+'s page (the owner's word of 2026-12-14;
        /// <see cref="TwigSlingAnimation"/>), in the Decor folder: the frames <see cref="TwigSlingFrame"/> (PNG, frame 0 Twig at
        /// rest) and <see cref="TwigSlingData"/> beside them. The drawn stand-in (Twig's stock frame and a drawn band) shows
        /// while the data or any frame is missing.
        /// </summary>
        public const string TwigSling = "twig-sling";

        /// <summary>The animation's numbers beside its frames (<c>twig-sling.json</c>, <see cref="TwigSlingAnimation.Parse"/>).</summary>
        public const string TwigSlingData = TwigSling + ".json";

        /// <summary>A frame of Twig's slingshot animation: <c>twig-sling.00</c>, <c>twig-sling.01</c>, … (two digits, from 0).</summary>
        public static string TwigSlingFrame(int index) => TwigSling + "." + index.ToString("00", System.Globalization.CultureInfo.InvariantCulture);

        /// <summary>
        /// The Resources folder of the owner's pictures on Twig's Slingshot+'s items (<c>Art/MiniGames/Resources/Slingshot/</c>;
        /// the skins plan's pilot on the jars, 2026-12-14); the playtest asks its painter for <c>slingshot/{name}</c>.
        /// </summary>
        public const string SlingshotFolder = "Slingshot";

        /// <summary>The jars' themes and fruits in the owner's picture names (the playtest's designs keep this order).</summary>
        public static readonly string[] JarThemes = { "spring", "valentine" };

        public static readonly string[] JarFruits = { "peach", "blackberry", "raspberry", "strawberry" };

        /// <summary>The themes' own lids: the spring flowers' and the Valentine hearts'.</summary>
        public const string JarSpring = "spring", JarHearts = "hearts";

        /// <summary>
        /// A jar's label (<c>jar-label-spring-peach</c>): the owner's front label banner (704 × 280, about 2.5 : 1, transparent
        /// round it), wrapped round the jar body's front, its middle at the front.
        /// </summary>
        public static string JarLabel(string theme, string fruit) => "jar-label-" + theme + "-" + fruit;

        /// <summary>A jar's lid (<c>jar-lid-peach</c>, <c>jar-lid-hearts</c>): the owner's lid seen from above, a disc filling 512 × 512, its top at the back.</summary>
        public static string JarLid(string name) => "jar-lid-" + name;

        /// <summary>
        /// The owner's spring-fair background of Slingshot+'s page (2026-12-14; <see cref="SlingshotScenePictures"/>), in the
        /// Decor folder as an opaque JPEG (<c>slingshot-background.jpg</c>, its extension named by
        /// <see cref="SlingshotBackgroundFile"/>): the drawn garden stands in while it is missing.
        /// </summary>
        public const string SlingshotBackground = "slingshot-background";

        /// <summary>The background's file name in the Decor folder (a JPEG, unlike the folder's other pictures).</summary>
        public const string SlingshotBackgroundFile = SlingshotBackground + ".jpg";

        /// <summary>The owner's "Twig's Slingshot" logo (2026-12-14), in the Decor folder: the page's title, the wooden sign standing in.</summary>
        public const string SlingshotLogo = "slingshot-logo";

        /// <summary>
        /// The owner's sack of acorns (2026-12-15, "use this instead of the stack of acorns"; cut out by
        /// <c>tools/slingshot-skins/prepare_sack.py</c>), in the Decor folder: Slingshot+'s acorns by the slingshot with their
        /// count on it (<see cref="AcornSack"/>); the drawn pyramid of acorns stands in while it is missing.
        /// </summary>
        public const string SlingshotAcornSack = "slingshot-acorn-sack";

        /// <summary>
        /// The pictures of Slingshot+'s passage between tables (the owner's word of 2026-12-23, "a custom passage for each mini-game", the third of
        /// the three shown; <see cref="SlingshotPassage"/>), drawn for the game by <c>tools/slingshot-skins/passage_sheets.py</c>: the target, its
        /// middle board's two sides, its broken pieces, the small things and the lights (<see cref="SlingshotPassageSheet.Pictures"/>, in the Decor folder).
        /// </summary>
        public const string SlingshotPassagePrefix = "slingshot-passage-";

        /// <summary>
        /// Sprig's Garden's pictures (the owner's of 2026-12-15, prepared by <c>tools/sprig-garden/prepare_garden.py</c>), in the
        /// Decor folder: the page's background (an opaque JPEG, its extension named by <see cref="GardenBackgroundFile"/>), the
        /// logo, the board's wooden frame round its soil (a 9-slice, <see cref="SprigGardenLook"/>), a bed's soil tile and the
        /// Home bubble's garden bed. The drawn stand-ins show while one is missing.
        /// </summary>
        public const string GardenBackground = "garden-background";

        public const string GardenBackgroundFile = GardenBackground + ".jpg";

        public const string GardenLogo = "garden-logo";

        public const string GardenFrame = "garden-frame";

        public const string GardenTile = "garden-tile";

        public const string GardenBubble = "bubble-garden";

        /// <summary>The garden's shovel (the owner's trowel of 2026-12-15) on its card at the page's bottom, and the trowel that digs the beds (<see cref="SprigGardenDig"/>); the drawn trowel stands in.</summary>
        public const string GardenShovel = "garden-shovel";

        /// <summary>
        /// The garden's digging sheet (the owner's word of 2026-12-22): the pits, the clod, the cracks and the crumbs, cut and
        /// shaded from his soil tile and his frame's soil by <c>tools/sprig-garden/dig_sheet.py</c> (its cells
        /// <c>SprigGardenDigSheet</c>); without it a dug bed is a plain shade.
        /// </summary>
        public const string GardenDig = "garden-dig";

        /// <summary>The beach things among a Summer Bingo chest's coins (<c>tools/summer-bingo</c>): a shell, a starfish, a beach ball.</summary>
        public const string BingoThings = "summerbingo-things";

        /// <summary>
        /// The garden's gems (the clear crystal the owner picked on 2026-12-23 of four cuts), the seven shapes' blocks in a row,
        /// cut in the tokens' colours by <c>tools/sprig-garden/gem_sheet.py</c> (its cells <c>SprigGardenGemSheet</c>); the drawn
        /// candy block stands in.
        /// </summary>
        public const string GardenGems = "garden-gems";

        /// <summary>
        /// The sprout chest in its parts (the owner's words of 2026-12-23, "a proper opening animation of the chest at the end",
        /// "the chest from the bar"): its front, its lid shut and thrown back, its inside with the coins, cut from his Earth Day
        /// chest by <c>tools/mini-chests/gen_chest.py</c> (its cells <c>ChestSproutSheet</c>): Sprig's Garden's last prize.
        /// </summary>
        public const string ChestSprout = "chest-sprout";

        /// <summary>
        /// The same of his purple and red chests of Treasure Trail (<c>ChestPurpleSheet</c>, <c>ChestRedSheet</c>; the owner's word of 2026-12-23,
        /// "the same chest everywhere"): the purple one Slingshot+'s, Bloom's Nectar's and Droplet Drop's last prize, the red one for the
        /// games that end in a red chest.
        /// </summary>
        public const string ChestPurple = "chest-purple";

        /// <summary>The wooden chest in its parts (tools/challenges).</summary>
        public const string ChestWood = "chest-wood";

        /// <summary>The challenge pages' pictures (the owner's of 2026-12-29, tools/challenges): the fish, his logos, Home's bubbles, the sky over the pond, the caught fish, the film strip, the pond and the lawn going on under the scenes.</summary>
        public const string ChallengeFish = "challenge-fish", LuckyCatchLogo = "luckycatch-logo", MovieNightLogo = "movienight-logo", LuckyCatchBubble = "bubble-luckycatch", MovieNightBubble = "bubble-movienight",
            LuckyCatchHat = "luckycatch-header", LuckyCatchPlate = "luckycatch-panel", MovieNightHat = "movienight-header", MovieNightPlate = "movienight-panel", MovieNightStrip = "movienight-strip", MovieNightTwo = "movienight-count-2", MovieNightOne = "movienight-count-1",
            LuckyCatchFoot = "luckycatch-foot", LuckyCatchFootFile = LuckyCatchFoot + ".jpg", MovieNightFoot = "movienight-foot", MovieNightFootFile = MovieNightFoot + ".jpg";

        /// <summary>His chests on Lucky Catch's bar, in their order, and Movie Night's on its strip (the purple one).</summary>
        public static readonly string[] ChallengeChests = { "challenge-chest-wood", "challenge-chest-purple", "challenge-chest-red" };

        private static readonly string[] MovieThings = { "movienight-popcorn", "movienight-drinks", "movienight-reel", "movienight-tickets" };

        /// <summary>One of the four things of Movie Night.</summary>
        public static string MovieThing(Meta.MiniGames.MovieThing thing) => MovieThings[(int)thing];

        public const string ChestRed = "chest-red";

        /// <summary>
        /// What a mini-game's last chest opens with (<c>ChestOpening</c>), shared by every such chest: the coins that spill, the light,
        /// the rays and the puffs, and Sprig's Garden's patch of turned earth; made by the same script (its cells
        /// <c>ChestOpeningSheet</c>).
        /// </summary>
        public const string ChestOpening = "chest-opening";

        /// <summary>
        /// The passage between the gardens (the owner's word of 2026-12-23, "a custom passage made for this mini-game", the first of three
        /// shown; <see cref="SprigGardenPassage"/>), cut and painted from his own pictures by <c>tools/sprig-garden/passage_sheets.py</c>:
        /// the face of the earth that covers the page, its broken edges (the slide's front, his choice of three coverings, and the four sides
        /// of the trench dug in it), and the sheet with the sign, the trowel, the clods and the rest (its cells
        /// <c>SprigGardenPassageSheet</c>); plain earth stands in.
        /// </summary>
        public const string GardenPassageEarthFile = "garden-passage-earth.jpg", GardenPassageEdges = "garden-passage-edges", GardenPassage = "garden-passage";

        /// <summary>
        /// The garden's cards (the shovel's and the shapes' in the "Find:" panel): the offers' orange frame without the leaves and
        /// the flower at its bottom corners (the owner's word of 2026-12-15, "remove the little flower from the plate"), rebuilt
        /// from the frame's own bars by <c>tools/sprig-garden/prepare_garden.py</c>; the offers' frame stands in while it is missing.
        /// </summary>
        public const string GardenCard = "garden-card";

        /// <summary>
        /// Bloom's Nectar's pictures (the owner's of 2026-12-16, prepared by <c>tools/bloom-nectar/prepare_nectar.py</c>), in the
        /// Decor folder: the page's background (an opaque JPEG, its extension named by <see cref="NectarBackgroundFile"/>), the
        /// logo, the jar of nectar over the board, the board's wooden frame round its cream panel (a 9-slice,
        /// <see cref="BloomNectarLook"/>), the tray's wooden plank, the Home bubble's bottle and the twelve ingredients
        /// (<see cref="NectarIngredientPicture"/>). The drawn stand-ins show while one is missing.
        /// </summary>
        public const string NectarBackground = "nectar-background";

        public const string NectarBackgroundFile = NectarBackground + ".jpg";

        public const string NectarLogo = "nectar-logo";

        public const string NectarJar = "nectar-jar";

        public const string NectarFrame = "nectar-frame";

        public const string NectarTray = "nectar-tray";

        public const string NectarBubble = "bubble-nectar";

        /// <summary>An ingredient's picture: <c>nectar-hibiscus</c>, <c>nectar-blueberries</c>, …</summary>
        public static string NectarIngredientPicture(Bloomlings.Client.Meta.MiniGames.NectarIngredient kind) =>
            NectarIngredientPrefix + kind.ToString().ToLowerInvariant();

        public const string NectarIngredientPrefix = "nectar-ingredient-";

        /// <summary>
        /// The passage between the recipes (the owner's word of 2026-12-23, "a custom passage for each mini-game", his choice "1", the nectar
        /// flood; <see cref="BloomNectarPassage"/>), painted by <c>tools/bloom-nectar/passage_sheets.py</c>: the nectar under its surface
        /// (an opaque JPEG), the round sign that floats in it with its ribbon, and the sheet with the nectar the jar throws out, the
        /// tipped jar, the surface, the foam and the rest (their cells <c>BloomNectarPassageSheet</c>); plain nectar stands in.
        /// </summary>
        public const string NectarPassageBodyFile = "nectar-passage-body.jpg", NectarPassageSign = "nectar-passage-sign", NectarPassage = "nectar-passage";

        /// <summary>
        /// Droplet Drop's pictures (the owner's of 2026-12-16, prepared by <c>tools/droplet-drop/prepare_droplet.py</c>), in the
        /// Decor folder: the page's background (an opaque JPEG, <see cref="DropletBackgroundFile"/>), the logo, the branch the drops
        /// hang from, the drop, the leaf, the pot, the plank under the pots and the Home bubble's drop over a pot. The drawn
        /// stand-ins show while one is missing.
        /// </summary>
        public const string DropletBackground = "droplet-background";

        public const string DropletBackgroundFile = DropletBackground + ".jpg";

        public const string DropletLogo = "droplet-logo";

        public const string DropletBranch = "droplet-branch";

        public const string DropletDrop = "droplet-drop";

        public const string DropletLeaf = "droplet-leaf";

        public const string DropletPot = "droplet-pot";

        public const string DropletPlank = "droplet-plank";

        public const string DropletBubble = "bubble-droplet";

        /// <summary>
        /// The passage between Droplet Drop's milestones (the owner's words of 2026-12-23, "a custom passage for each mini-game", for the drops
        /// the second of three, "the misted glass"; <c>DropletPassage</c>), made from his own pictures by
        /// <c>tools/droplet-drop/passage_sheets.py</c>: the greenhouse's glass misted over (it covers the page as the background does), the
        /// sheet with the letters, the beads and the water (its cells <c>DropletPassageSheet</c>), and the big wet leaf that wipes the
        /// glass; a plain pale glass stands in.
        /// </summary>
        public const string DropletPassageMistFile = "droplet-passage-mist.jpg", DropletPassage = "droplet-passage", DropletPassageLeaf = "droplet-passage-leaf";

        /// <summary>
        /// Ladybug Match's pictures (the owner's of 2026-12-18, prepared by <c>tools/ladybug-match/prepare_ladybug.py</c>), in the
        /// Decor folder: the page's theatre (an opaque JPEG, <see cref="LadybugBackgroundFile"/>), the logo, a card's leaf back,
        /// cream face and the golden pair's gold face, the leaf (the leaves), a found pair's check, the running ladybug, the two
        /// curtains closing between layouts (opaque JPEGs, <see cref="LadybugCurtainLeftFile"/>, <see cref="LadybugCurtainRightFile"/>),
        /// the Home bubble's ladybug with two leaf cards and the sixteen pictures under the cards (<see cref="LadybugItemPicture"/>).
        /// The drawn stand-ins show while one is missing.
        /// </summary>
        public const string LadybugBackground = "ladybug-background";

        public const string LadybugBackgroundFile = LadybugBackground + ".jpg";

        public const string LadybugLogo = "ladybug-logo";

        public const string LadybugCardBack = "ladybug-card-back";

        public const string LadybugCardFront = "ladybug-card-front";

        public const string LadybugCardGold = "ladybug-card-gold";

        public const string LadybugLeaf = "ladybug-leaf";

        public const string LadybugCheck = "ladybug-check";

        public const string LadybugRunner = "ladybug-runner";

        public const string LadybugCurtainLeft = "ladybug-curtain-left";

        public const string LadybugCurtainLeftFile = LadybugCurtainLeft + ".jpg";

        public const string LadybugCurtainRight = "ladybug-curtain-right";

        public const string LadybugCurtainRightFile = LadybugCurtainRight + ".jpg";

        public const string LadybugBubble = "bubble-ladybug";

        public const string LadybugItemPrefix = "ladybug-item-";

        /// <summary>A card's picture: <c>ladybug-item-acorn</c>, <c>ladybug-item-star</c>, …</summary>
        public static string LadybugItemPicture(Bloomlings.Client.Meta.MiniGames.LadybugItem item) =>
            LadybugItemPrefix + item.ToString().ToLowerInvariant();

        /// <summary>
        /// Lucky Mushrooms' pictures (the owner's of 2026-12-18, prepared by <c>tools/lucky-mushrooms/prepare_lucky.py</c>), in the
        /// Decor folder: the page's cave and the two rock walls closing between glades (opaque JPEGs), the logo, a mushroom's mossy
        /// stone, the closed mushroom, the finds (coins, the snail, the crystals of a multiplier), the coin of the saved coins, the
        /// long basket holding the loot, the basket of the entry, the plate of what the basket holds, Twig's head calm, laughing
        /// and sad, and Home's bubble. The drawn stand-ins show while one is missing.
        /// </summary>
        public const string LuckyBackground = "lucky-background";

        public const string LuckyBackgroundFile = LuckyBackground + ".jpg";

        public const string LuckyWallLeft = "lucky-wall-left";

        public const string LuckyWallLeftFile = LuckyWallLeft + ".jpg";

        public const string LuckyWallRight = "lucky-wall-right";

        public const string LuckyWallRightFile = LuckyWallRight + ".jpg";

        public const string LuckyLogo = "lucky-logo";

        public const string LuckyBase = "lucky-base";

        public const string LuckyMushroom = "lucky-mushroom";

        public const string LuckyCoins = "lucky-coins";

        public const string LuckyCoin = "lucky-coin";

        public const string LuckySnail = "lucky-snail";

        public const string LuckyCrystals = "lucky-crystals";

        public const string LuckyBasket = "lucky-basket";

        public const string LuckyTicket = "lucky-ticket";

        public const string LuckyPlate = "lucky-plate";

        public const string LuckyTwigIdle = "lucky-twig-idle";

        public const string LuckyTwigJoy = "lucky-twig-joy";

        public const string LuckyTwigSad = "lucky-twig-sad";

        public const string LuckyBubble = "bubble-lucky";

        // Butterfly Catch (the owner's Butterfly_Catch.zip of 2026-12-19, tools/butterfly-catch/prepare_butterfly.py): his pictures
        // as he made them (their transparent margins hold the wings' hinges and the bee's wing pivot); the nets are the game's own
        // since 2026-12-19 (ButterflyNetArt), only his handle kept.

        /// <summary>The prefix of every Butterfly Catch picture but Home's bubble.</summary>
        public const string ButterflyPrefix = "butterfly-";

        /// <summary>His night meadow (898 × 1751, an opaque JPEG): the page's ground.</summary>
        public const string ButterflyBackground = "butterfly-background";

        public const string ButterflyBackgroundFile = ButterflyBackground + ".jpg";

        /// <summary>The butterflies' shared body (drawn over the wings, 156 × 333 on the 512 canvas).</summary>
        public const string ButterflyBody = "butterfly-body";

        /// <summary>Home's Butterfly Catch bubble (his <c>ui/home.png</c>, "the main icon without the bubble").</summary>
        public const string ButterflyBubble = "bubble-butterfly";

        /// <summary>A butterfly whole (an icon: the goal's, a caught one's flight): <c>butterfly-orange</c> …</summary>
        public static string ButterflyWhole(string color) => ButterflyPrefix + color;

        /// <summary>A butterfly's left or right wing (256 × 384, hinged at its inner edge): <c>butterfly-orange-left</c> …</summary>
        public static string ButterflyWing(string color, bool left) => ButterflyPrefix + color + (left ? "-left" : "-right");

        /// <summary>A bee's picture: <c>calm</c>, <c>angry</c> (whole), <c>calm-body</c>, <c>angry-body</c>, <c>wing</c>.</summary>
        public static string ButterflyBee(string part) => ButterflyPrefix + "bee-" + part;

        /// <summary>
        /// The nets' handle (108 × 307, his orange handle with a gold ferrule): the tray's nets stand on it. The nets themselves
        /// are the game's since 2026-12-19 (<see cref="ButterflyNetArt"/>); his net pictures are kept in
        /// <c>tools/butterfly-catch/source/nets/</c>, not shipped.
        /// </summary>
        public const string ButterflyNetHandle = "butterfly-net-handle";

        /// <summary>The page's own pieces: <c>header</c>, <c>back</c>, <c>info</c>, <c>track</c>, <c>fill</c>, <c>pill</c>, <c>stock</c>, <c>tray</c>.</summary>
        public static string ButterflyUi(string piece) => ButterflyPrefix + piece;

        /// <summary>The slot of one of Butterfly Catch's interface pictures (<see cref="ButterflyUi"/>), else null.</summary>
        private static string? ButterflyUiSlot(string picture)
        {
            if (!picture.StartsWith(ButterflyPrefix, System.StringComparison.Ordinal))
            {
                return null;
            }

            switch (picture.Substring(ButterflyPrefix.Length))
            {
                case "header": return "ui.minigame.butterfly.header";
                case "back":
                case "info": return "ui.minigame.butterfly.button";
                case "track":
                case "fill": return "ui.minigame.butterfly.bar";
                case "pill": return "ui.minigame.butterfly.pill";
                case "stock": return "ui.minigame.butterfly.stock";
                case "tray": return "ui.minigame.butterfly.tray";
                default: return null;
            }
        }

        // Bloom Rewards, the popup of Home's progress bar (the owner's BloomRewards_Sprites.zip, mockup and cream card of
        // 2026-12-19, tools/bloom-rewards/prepare_bloomrewards.py): his nodes as they came, his well as a JPEG, his card cleaned of
        // specks; the rows' cards his cream and light green ones since his word of 2026-12-22, the mini-games' well his in neutral
        // sand (tools/bloom-pass/recolour_cards.py).

        /// <summary>The prefix of every Bloom Rewards picture.</summary>
        public const string BloomRewardsPrefix = "bloomrewards-";

        /// <summary>His cream card (966 × 1452, a PNG stretched by its middle).</summary>
        public const string BloomRewardsCard = "bloomrewards-card";

        /// <summary>His green well with faint leaves (1122 × 1402, an opaque JPEG).</summary>
        public const string BloomRewardsWell = "bloomrewards-well";

        public const string BloomRewardsWellFile = BloomRewardsWell + ".jpg";

        private static string BloomState(BloomRowState state) => state switch
        {
            BloomRowState.Claimed => "claimed",
            BloomRowState.Current => "active",
            _ => "locked",
        };

        /// <summary>His node of a row's state (624 × 480, the circle in the middle; the next one's with leaves): <c>bloomrewards-chip-active</c> …</summary>
        public static string BloomRewardsChip(BloomRowState state) => BloomRewardsPrefix + "chip-" + BloomState(state);

        /// <summary>A reward popup's card (1120 × 368, stretched by its middle): his light green one once claimed, else his cream one.</summary>
        public static string RewardCard(bool claimed) => BloomRewardsPrefix + (claimed ? "card-claimed" : "card-cream");

        /// <summary>A reward popup's well with faint leaves (1122 × 1402, an opaque JPEG, named with its extension): his green one, or the same in neutral sand.</summary>
        public static string RewardWell(RewardTheme theme) => theme == RewardTheme.Sand ? BloomRewardsPrefix + "well-sand.jpg" : BloomRewardsWellFile;

        // The Bloom Pass (the owner's mockup "Bloom Pass · Sweet Hearts" and his four pictures of 2026-12-20,
        // tools/bloom-pass/prepare_bloompass.py): his logo and ticket cleaned of specks, his header scene and hearts well as JPEGs.

        /// <summary>His logo: "Bloom Pass" on the wooden sign with roses and a heart, "Sweet Hearts" on the red ribbon (1024 × 516).</summary>
        public const string BloomPassLogo = "bloompass-logo";

        /// <summary>His header scene: Bloom as a cupid with a letter in the blossoming garden (1860 × 845, an opaque JPEG).</summary>
        public const string BloomPassHeader = "bloompass-header", BloomPassHeaderFile = BloomPassHeader + ".jpg";

        /// <summary>His deep red background with faint hearts (1122 × 1402, an opaque JPEG): the rows' well.</summary>
        public const string BloomPassWell = "bloompass-well", BloomPassWellFile = BloomPassWell + ".jpg";

        /// <summary>His golden ticket with the winged heart (640 × 415): the Home bubble's picture.</summary>
        public const string BloomPassBubble = "bubble-bloompass";

        /// <summary>
        /// Bloom Rewards' gold card recoloured (the owner's word of 2026-12-21, "can the Free cards be red? and the gold ones more
        /// golden", then "less orange"; tools/bloom-pass/recolour_cards.py): the free row's crimson card and the premium row's gold one.
        /// </summary>
        public const string BloomPassFreeCard = "bloompass-card-free", BloomPassPremiumCard = "bloompass-card-premium";

        /// <summary>The divider's gold coin and the owner's padlock in two parts (tools/bloom-pass/divider_sheet.py; <see cref="BloomPassDividerSheet"/>).</summary>
        public const string BloomPassDivider = "bloompass-divider";

        // The lives (the owner's two hearts of 2026-12-20, tools/lives/prepare_lives.py): cleaned of specks, 512 px at most.

        /// <summary>His whole red heart: a life (Home's lives pill).</summary>
        public const string LifeHeart = "life-heart";

        /// <summary>His broken heart: a life lost, out of lives.</summary>
        public const string LifeHeartBroken = "life-heart-broken";

        // Garden Race (the owner's GardenRace_Unity_Assets.zip of 2026-12-20, tools/garden-race/prepare_gardenrace.py): his sprites
        // as they came, his logo and Home icon fitted, his three scene parts as JPEGs.

        /// <summary>The prefix of every Garden Race picture.</summary>
        public const string GardenRacePrefix = "gardenrace-";

        /// <summary>A Garden Race picture by its name (<c>gardenrace-racer-sprig</c>, <c>gardenrace-chest-gold</c>, <c>gardenrace-snail</c>, …).</summary>
        public static string GardenRace(string name) => GardenRacePrefix + name;

        /// <summary>His logo: "Garden Race" on the wooden sign with a flower and the chequered flag (1024 × 692).</summary>
        public const string GardenRaceLogo = "gardenrace-logo";

        /// <summary>His scene in three parts laid one under the other (941 wide; 506, 806 and 360 high; opaque JPEGs).</summary>
        public const string GardenRaceBackdropFile = "gardenrace-backdrop.jpg", GardenRaceLanesFile = "gardenrace-lanes.jpg", GardenRaceGrassFile = "gardenrace-grass.jpg";

        /// <summary>His Home icon (Sprig on the snail with the chequered flag, 638 × 640): the Home bubble's picture.</summary>
        public const string GardenRaceBubble = "bubble-gardenrace";

        /// <summary>The slot of a Garden Race picture, else null.</summary>
        private static string? GardenRaceSlot(string picture)
        {
            if (!picture.StartsWith(GardenRacePrefix, System.StringComparison.Ordinal))
            {
                return null;
            }

            string rest = picture.Substring(GardenRacePrefix.Length);
            static bool S(string r, string p) => r.StartsWith(p, System.StringComparison.Ordinal);
            return S(rest, "racer-") || S(rest, "dust") || S(rest, "pointer") ? "ui.gardenrace.racer"
                : S(rest, "chest-") ? "ui.gardenrace.chest"
                : S(rest, "place") ? "ui.gardenrace.medal"
                : S(rest, "streak-") ? "ui.gardenrace.streak"
                : S(rest, "player") || S(rest, "you") || S(rest, "snail") ? "ui.gardenrace.row"
                : S(rest, "footer") || S(rest, "fire") ? "ui.gardenrace.footer"
                : S(rest, "goal") ? "ui.gardenrace.goal"
                : S(rest, "timer") ? "ui.gardenrace.timer"
                : S(rest, "tooltip") ? "ui.gardenrace.tooltip"
                : S(rest, "logo") ? "ui.gardenrace.header"
                : S(rest, "backdrop") || S(rest, "lanes") || S(rest, "grass") ? "ui.gardenrace.scene"
                : null;
        }

        // Balloon Battle (the owner's BalloonBattle_Assets.zip and mockup of 2026-12-21, tools/balloon-battle/prepare_balloonbattle.py):
        // his balloons cut to one shared box, his chests, clouds and title plank to their boxes, his sky as a JPEG and his meadow's lower part with a faded top.

        /// <summary>The prefix of every Balloon Battle picture.</summary>
        public const string BalloonBattlePrefix = "balloonbattle-";

        /// <summary>A Balloon Battle picture by its name (<c>balloonbattle-balloon-lime</c>, <c>balloonbattle-chest-1</c>, …).</summary>
        public static string BalloonBattle(string name) => BalloonBattlePrefix + name;

        /// <summary>His balloons' colours: the player's lime, the others' by their racer (gold, coral, violet, blue).</summary>
        public static readonly string[] BalloonColours = { "lime", "gold", "coral", "violet", "blue" };

        /// <summary>
        /// His sky (865 × 1819, opaque) and his meadow (the lower part of his ground picture, its top fading out, 865 × 764): the
        /// meadow is drawn over the sky's bottom at the race's start and slides away as the race climbs.
        /// </summary>
        public const string BalloonBattleMeadow = "balloonbattle-meadow", BalloonBattleSkyFile = "balloonbattle-sky.jpg";

        /// <summary>His lime balloon: the Home bubble's picture.</summary>
        public const string BalloonBattleBubble = "bubble-balloonbattle";

        /// <summary>The slot of a Balloon Battle picture, else null.</summary>
        private static string? BalloonBattleSlot(string picture)
        {
            if (!picture.StartsWith(BalloonBattlePrefix, System.StringComparison.Ordinal))
            {
                return null;
            }

            string rest = picture.Substring(BalloonBattlePrefix.Length);
            static bool S(string r, string p) => r.StartsWith(p, System.StringComparison.Ordinal);
            return S(rest, "balloon-") ? "ui.balloonbattle.balloon"
                : S(rest, "chest-") ? "ui.balloonbattle.chest"
                : S(rest, "cloud-") || S(rest, "meadow") || S(rest, "sky") ? "ui.balloonbattle.sky"
                : S(rest, "logo") ? "ui.balloonbattle.header"
                : null;
        }

        /// <summary>The slot of a Bloom Rewards picture (named without its extension), else null.</summary>
        private static string? BloomRewardsSlot(string picture)
        {
            if (!picture.StartsWith(BloomRewardsPrefix, System.StringComparison.Ordinal))
            {
                return null;
            }

            string rest = picture.Substring(BloomRewardsPrefix.Length);
            return rest == "card" ? "ui.bloomrewards.card"
                : rest.StartsWith("well", System.StringComparison.Ordinal) ? "ui.bloomrewards.well"
                : rest.StartsWith("chip-", System.StringComparison.Ordinal) ? "ui.bloomrewards.node"
                : rest.StartsWith("card-", System.StringComparison.Ordinal) ? "ui.bloomrewards.row"
                : null;
        }

        // Flower Pop (the owner's Flower_Pop.zip of 2026-12-19, tools/flower-pop/prepare_flowerpop.py): his pictures as he made
        // them, but back and info (the game's own buttons, his word of 2026-12-19) and his ready flowers (kept in source/); the
        // eight flowers composed from his parts by his compose.js, one a type.

        /// <summary>The prefix of every Flower Pop picture but Home's bubble.</summary>
        public const string FlowerPopPrefix = "flowerpop-";

        /// <summary>His pond with the bridge, lanterns and blossom (933 × 1686, an opaque JPEG): the page's ground, covering the screen.</summary>
        public const string FlowerPopPond = "flowerpop-pond";

        public const string FlowerPopPondFile = FlowerPopPond + ".jpg";

        /// <summary>Home's Flower Pop bubble (his <c>art/home.png</c>, "home for the main screen").</summary>
        public const string FlowerPopBubble = "bubble-flowerpop";

        /// <summary>A flower type composed from his parts (512 × 512, the number drawn by the game): <c>flowerpop-flower-P</c> …</summary>
        public static string FlowerPopFlower(char letter) => FlowerPopPrefix + "flower-" + letter;

        /// <summary>
        /// The page's own pieces: <c>pad</c>, <c>ring</c>, <c>arrow</c>, <c>drop</c>, <c>can</c>, <c>petal</c>, <c>pill</c>,
        /// <c>title</c>, <c>track</c>, <c>fill</c>, <c>koi-a</c>, <c>koi-b</c>.
        /// </summary>
        public static string FlowerPopUi(string piece) => FlowerPopPrefix + piece;

        /// <summary>The slot of one of Flower Pop's pictures (<see cref="FlowerPopUi"/>, <see cref="FlowerPopFlower"/>), else null.</summary>
        private static string? FlowerPopSlot(string picture)
        {
            if (!picture.StartsWith(FlowerPopPrefix, System.StringComparison.Ordinal))
            {
                return null;
            }

            string piece = picture.Substring(FlowerPopPrefix.Length);
            if (piece.StartsWith("flower-", System.StringComparison.Ordinal))
            {
                return "ui.minigame.flowerpop.flower";
            }

            switch (piece)
            {
                case "pond": return "ui.minigame.flowerpop.ground";
                case "pad": return "ui.minigame.flowerpop.pad";
                case "ring":
                case "arrow": return "ui.minigame.flowerpop.select";
                case "drop": return "ui.minigame.flowerpop.drop";
                case "petal": return "ui.minigame.flowerpop.petal";
                case "can": return "ui.minigame.flowerpop.can";
                case "pill": return "ui.minigame.flowerpop.pill";
                case "title": return "ui.minigame.flowerpop.title";
                case "track":
                case "fill": return "ui.minigame.flowerpop.bar";
                case "koi-a":
                case "koi-b": return "ui.minigame.flowerpop.koi";
                default: return null;
            }
        }

        // Treasure Trail (the owner's pack "Treasure Trail · Pirate Adventure V5 Light" of 2026-12-19,
        // tools/treasure-trail/prepare_treasure.py): his art as he made it (the logo, the fog, the parchment and the shore resized to
        // 1536 px, the seas as JPEGs); the buttons, the coin, the boosters, the check, the popups and the sparkles are the game's.

        /// <summary>The prefix of every Treasure Trail picture but Home's bubble.</summary>
        public const string TreasurePrefix = "treasure-";

        /// <summary>His Home art (HomeArt.png: Twig the pirate by an open chest), on Home's bubble.</summary>
        public const string TreasureBubble = "bubble-treasure";

        public const string TreasureLogo = "treasure-logo", TreasureShore = "treasure-shore", TreasureShip = "treasure-ship", TreasurePlatform = "treasure-platform",
            TreasureBridge = "treasure-bridge", TreasureDie = "treasure-die", TreasureFog = "treasure-fog", TreasureScroll = "treasure-scroll", TreasureUnknown = "treasure-unknown",
            TreasureParchment = "treasure-map-parchment", TreasureMarker = "treasure-map-marker", TreasureCross = "treasure-map-cross";

        /// <summary>A region's sea (an opaque JPEG, 887 × 1774): <c>treasure-sea-bay</c>, <c>-cove</c>, <c>-moon</c>; its file with <c>.jpg</c>.</summary>
        public static string TreasureSea(string regionId) => TreasurePrefix + "sea-" + regionId.ToLowerInvariant();

        public static string TreasureSeaFile(string regionId) => TreasureSea(regionId) + ".jpg";

        /// <summary>A region's reward island on the board: <c>treasure-island-bay</c> …</summary>
        public static string TreasureIsland(string regionId) => TreasurePrefix + "island-" + regionId.ToLowerInvariant();

        /// <summary>A region's mini on the map: <c>treasure-map-bay</c> …</summary>
        public static string TreasureMini(string regionId) => TreasurePrefix + "map-" + regionId.ToLowerInvariant();

        /// <summary>A chest of a tier, closed or open: <c>treasure-chest-small-closed</c> …</summary>
        public static string TreasureChest(Bloomlings.Client.Meta.MiniGames.TreasureChestTier tier, bool open) =>
            TreasurePrefix + "chest-" + tier.ToString().ToLowerInvariant() + (open ? "-open" : "-closed");

        /// <summary>The die's face 1–4 (the roll's result): <c>treasure-face-1</c> …</summary>
        public static string TreasureFace(int face) => TreasurePrefix + "face-" + face.ToString(System.Globalization.CultureInfo.InvariantCulture);

        /// <summary>Twig's pose: <c>idle</c>, <c>wave</c>, <c>jump</c>, <c>joy</c>.</summary>
        public static string TreasureTwig(string pose) => TreasurePrefix + "twig-" + pose;

        /// <summary>The slot of a Treasure Trail picture, else null.</summary>
        private static string? TreasureSlot(string picture)
        {
            if (picture == TreasureBubble)
            {
                return "ui.home.bubble.treasure";
            }

            if (!picture.StartsWith(TreasurePrefix, System.StringComparison.Ordinal))
            {
                return null;
            }

            string rest = picture.Substring(TreasurePrefix.Length);
            if (rest.StartsWith("sea-", System.StringComparison.Ordinal) || rest == "shore") return "ui.minigame.treasure.ground";
            if (rest.StartsWith("island-", System.StringComparison.Ordinal)) return "ui.minigame.treasure.island";
            if (rest.StartsWith("chest-", System.StringComparison.Ordinal)) return "ui.minigame.treasure.chest";
            if (rest.StartsWith("map-", System.StringComparison.Ordinal)) return "ui.minigame.treasure.map";
            if (rest.StartsWith("twig-", System.StringComparison.Ordinal)) return "ui.minigame.treasure.twig";
            if (rest.StartsWith("face-", System.StringComparison.Ordinal) || rest == "die") return "ui.minigame.treasure.die";
            switch (rest)
            {
                case "ship": return "ui.minigame.treasure.ship";
                case "platform":
                case "bridge": return "ui.minigame.treasure.path";
                case "fog": return "ui.minigame.treasure.fog";
                case "logo": return "ui.minigame.treasure.logo";
                case "scroll": return "ui.minigame.treasure.scroll";
                case "unknown": return "ui.minigame.treasure.prize";
                default: return null;
            }
        }

        /// <summary>
        /// Rooftop Romance's pictures (the owner's of 2026-12-18, prepared by <c>tools/rooftop-romance/prepare_rooftop.py</c>), in the
        /// Decor folder: the terrace by day and by night (opaque JPEGs, the scene's whole 862 x 1825), the seventeen objects of its
        /// steps (<c>rooftop-&lt;object&gt;</c>, each with its transparent margin, drawn stretched to its layers' boxes), their baked
        /// contact shadows (<c>rooftop-shadow-&lt;object&gt;-&lt;radius&gt;</c>), Home's bubble, the dinner for two drawn from his
        /// layers, and his pointing glove, heart and two chests. The layers' names come from <see cref="RooftopScene.Layers"/>.
        /// </summary>
        public const string RooftopDay = "rooftop-day";

        public const string RooftopNight = "rooftop-night";

        public const string RooftopPrefix = "rooftop-", RooftopShadowPrefix = "rooftop-shadow-";

        public const string RooftopBubble = "bubble-rooftop";

        /// <summary>The owner's pointing glove in the circle where the next piece goes, and his heart (the hearts' icon), sent after the first look.</summary>
        public const string RooftopHand = "rooftop-hand", RooftopHeart = "rooftop-heart";

        /// <summary>The owner's chests on the bar (sent after the first look): a chapter's blue chest with a heart, and the crowned grand chest.</summary>
        public const string RooftopChest = "rooftop-chest", RooftopGrandChest = "rooftop-grand-chest";

        /// <summary>
        /// The finale's still with the heroes (the owner's video's last frame, opaque, 432 x 912) and its blurred copy: the grand chest's
        /// background after the video, or in its place when it is skipped or missing.
        /// </summary>
        public const string RooftopFinaleStill = "rooftop-finale-still", RooftopFinaleBlur = "rooftop-finale-blur";

        /// <summary>The profile's event photos (<see cref="MemoryCatalog"/>): <c>memory-rooftop.jpg</c>, its <c>-small</c> and <c>-blur</c>, …, cut from the owner's finale videos.</summary>
        public const string MemoryPrefix = "memory-";

        /// <summary>The owner's pencil sketch of the finished terrace (2026-12-21, 862 x 1825, a JPEG), shown in the sketch's card.</summary>
        public const string RooftopSketch = "rooftop-sketch";

        /// <summary>The owner's red round back with a curved arrow (2026-12-21): the makeovers' footer back.</summary>
        public const string BackRed = "back-red";

        /// <summary>A picture's file in the Decor folder: the day, the night and the finale's still and blur are JPEGs, the objects and shadows PNGs.</summary>
        public static string RooftopFile(string picture) =>
            picture == RooftopDay || picture == RooftopNight || picture == RooftopFinaleStill || picture == RooftopFinaleBlur || picture == RooftopSketch ? picture + ".jpg" : picture;

        /// <summary>
        /// Earth Day's pictures (the owner's pack of 2026-12-20, prepared by <c>tools/earth-day/prepare_earthday.py</c>), in the Decor
        /// folder: the park in the morning, by day and at sunset (opaque JPEGs, the scene's whole 887 x 1774), its objects and the
        /// litter (<c>earthday-&lt;object&gt;</c>, drawn stretched to their layers' boxes), their soft shadows
        /// (<c>earthday-shadow-&lt;kind&gt;</c>), the chapters' chests closed and open (<c>earthday-chest-&lt;name&gt;[-open]</c>),
        /// his shovel (the event's currency), magnifier, sketch (a JPEG aligned with the scene), the finale's still and its blur, and
        /// Home's bubble, the planet in leaves. The layers' names come from <see cref="EarthDayScene.Layers"/>.
        /// </summary>
        public const string EarthDayMorning = "earthday-morning", EarthDayDay = "earthday-day", EarthDaySunset = "earthday-sunset";

        public const string EarthDayPrefix = "earthday-", EarthDayShadowPrefix = "earthday-shadow-", EarthDayChestPrefix = "earthday-chest-";

        public const string EarthDayBubble = "bubble-earthday";

        /// <summary>The owner's shovel (the event's currency), his magnifier (the sketch's button) and his sketch of the park done.</summary>
        public const string EarthDayShovel = "earthday-shovel", EarthDayZoom = "earthday-zoom", EarthDaySketch = "earthday-sketch";

        /// <summary>The owner's broom and bin of 2026-12-21: the cleanup's piles swept into the bin.</summary>
        public const string EarthDayBroom = "earthday-broom", EarthDayBin = "earthday-bin";

        /// <summary>The finale's still with the heroes (the owner's video's last frame, opaque) and its blurred copy.</summary>
        public const string EarthDayFinaleStill = "earthday-finale-still", EarthDayFinaleBlur = "earthday-finale-blur";

        /// <summary>A chapter's chest by its name (sprout, tulip, butterfly, earth), closed or open.</summary>
        public static string EarthDayChest(string name, bool open) => EarthDayChestPrefix + name + (open ? "-open" : string.Empty);

        /// <summary>A picture's file in the Decor folder: the parks, the sketch and the finale's still and blur are JPEGs, the rest PNGs.</summary>
        public static string EarthDayFile(string picture) =>
            picture == EarthDayMorning || picture == EarthDayDay || picture == EarthDaySunset || picture == EarthDaySketch
            || picture == EarthDayFinaleStill || picture == EarthDayFinaleBlur ? picture + ".jpg" : picture;

        /// <summary>
        /// Home's team (the owner's mockup of 2026-12-17, <c>tools/home-team/source/mockup/</c>), in the Decor folder: the
        /// Looks bubble's T-shirt with a brush, and each skin's Wardrobe V3 picture, <c>team-&lt;hero&gt;-&lt;skin&gt;</c>
        /// (<see cref="HomeTeamCatalog"/>: the editor's badges and skin cards).
        /// </summary>
        public const string LooksBubble = "bubble-looks";

        public const string TeamWardrobePrefix = "team-";

        /// <summary>
        /// The owner's four tables with their tablecloths (2026-12-14), fitted to the physics table by
        /// <c>tools/slingshot-skins/prepare_scene.py</c>, in the Decor folder: <c>slingshot-table-yellow</c>, <c>-red</c>,
        /// <c>-pink</c> and <c>-blue</c> (<see cref="SlingshotScenePictures.Tables"/>). The drawn table stands in while one is missing.
        /// </summary>
        public const string SlingshotTablePrefix = "slingshot-table-";

        /// <summary>A table picture by its cloth: <c>slingshot-table-yellow</c>, …</summary>
        public static string SlingshotTable(string cloth) => SlingshotTablePrefix + cloth;

        /// <summary>The booster ids with an icon picture (D1 to D4).</summary>
        public static readonly string[] Boosters = { "extra_slot", "shuffle", "return", "bloom_burst" };

        /// <summary>The leaf pictures (D5 to D8), in the Decor folder.</summary>
        public static readonly string[] Decor = { Ivy, Flowers, ButtonLeaves, LogoLeaves };

        /// <summary>D1 to D4: a booster's icon (<c>booster-extra_slot</c>, <c>booster-shuffle</c>, …), in the Icons folder.</summary>
        public static string BoosterIcon(string boosterId) => "booster-" + boosterId;

        /// <summary>
        /// The variant icon ids with icon pictures: the eight launch variants (G9–G24) and the four expansion variants (the
        /// owner's pictures of 2026-10-10, pictures.md G25–G32).
        /// </summary>
        public static readonly string[] Variants = { "leaf", "moss", "flower", "bud", "drop", "dew", "log", "acorn", "vine", "berry", "mist", "bark" };

        /// <summary>
        /// G9–G16: a variant's detailed icon (<c>variant-leaf</c>, …), in the Icons folder: the sticker tiles of the pods,
        /// the Waiting Slots, the jam row, the kit sheet and the demos.
        /// </summary>
        public static string VariantIcon(string iconId) => "variant-" + iconId;

        /// <summary>
        /// G17–G24: a variant's simplified icon (<c>field-leaf</c>, …), in the Icons folder: the small board tiles and the
        /// finished picture's flat tiles.
        /// </summary>
        public static string FieldIcon(string iconId) => "field-" + iconId;

        /// <summary>
        /// The game's lotus, in the Icons folder: the loader and the lotus behind a card's title (the stand-in is
        /// <c>GardenLook.Lotus</c>). Until 2026-12-13 it was the Petals currency's symbol too.
        /// </summary>
        public const string CurrencyLotus = "currency-lotus";

        /// <summary>
        /// The currency's symbol since the owner's switch to Coins (2026-12-13, liveops plan §2.1): the owner's gold coin with
        /// three leaves, in the Icons folder, wherever the currency shows (the pill, rewards, costs, prices; the stand-in is
        /// <c>GardenLook.Coin</c>). The code and the save still name the currency Petals.
        /// </summary>
        public const string CurrencyCoin = "currency-coin";

        /// <summary>
        /// D9–D13: the bottom menu's icon of a place (<c>nav-shop</c>, <c>nav-wardrobe</c>, <c>nav-home</c>,
        /// <c>nav-leaderboard</c>, <c>nav-collection</c>), in the Icons folder (spec 005 FR-030; the stand-in is the place's
        /// glyph, <see cref="BottomNav.Fallback"/>).
        /// </summary>
        public static string NavIcon(NavPlace place) => "nav-" + BottomNav.Key(place);

        /// <summary>
        /// The asset slot a picture of <c>pictures.md</c> B, C, D or G fills (<c>home</c> → <c>bg.home</c>,
        /// <c>gameplay-pond</c> → <c>bg.theme.pond</c>, <c>logo</c> → <c>brand.wordmark</c>, <c>booster-shuffle</c> →
        /// <c>booster.shuffle</c>, <c>ivy</c> → <c>ui.sign.ivy</c>, <c>variant-leaf</c> → <c>tile.icon.leaf</c>,
        /// <c>field-leaf</c> → <c>tile.gem.leaf</c>, <c>currency-lotus</c> → <c>currency.petal</c>, <c>nav-home</c> →
        /// <c>icon.nav.home</c>, <c>promo-noads-sprig</c> → <c>ui.promo.no_ads</c>).
        /// </summary>
        public static string SlotOf(string picture) => picture switch
        {
            Home => "bg.home",
            HomeGarden => "bg.home",
            Splash => "bg.splash",
            Wardrobe => "bg.wardrobe",
            Profile => "bg.profile",
            Leaderboard => "bg.leaderboard",
            Collection => "bg.collection",
            Win => "bg.win",
            Logo => "brand.wordmark",
            Tagline => "brand.tagline",
            Ivy => "ui.sign.ivy",
            Flowers => "ui.sign.flowers",
            ButtonLeaves => "ui.deco.garden",
            LogoLeaves => "ui.logo.wood",
            CloseRound => "ui.close.round",
            CheckRound => "ui.check.round",
            InfoRound => "ui.info.round",
            OfferLook.FramePicture => "ui.offer.card",
            OfferLook.SignPicture => "ui.offer.banner",
            OfferLook.ScenePicture => "ui.offer.ground",
            OfferLook.SealPicture => "ui.offer.seal",
            PurchaseConfirmRegions.SignPicture => "ui.card.purchase.sign",
            CurrencyLotus => "ui.card.lotus",
            CurrencyCoin => "currency.petal",
            "gameplay-daylight" => "bg.theme.daylight_garden",
            "gameplay-moonlit" => "bg.theme.moonlit_garden",
            _ when picture.StartsWith("gameplay-", System.StringComparison.Ordinal) => "bg.theme." + picture.Substring("gameplay-".Length),
            _ when picture.StartsWith("booster-", System.StringComparison.Ordinal) => "booster." + picture.Substring("booster-".Length),
            _ when picture.StartsWith("variant-", System.StringComparison.Ordinal) => IconSlot(picture.Substring("variant-".Length)),
            _ when picture.StartsWith("field-", System.StringComparison.Ordinal) => GemSlot(picture.Substring("field-".Length)),
            _ when picture.StartsWith("nav-", System.StringComparison.Ordinal) => "icon.nav." + picture.Substring("nav-".Length),
            _ when picture.StartsWith("leaderboard-badge-", System.StringComparison.Ordinal) => "ui.leaderboard.badge." + picture.Substring("leaderboard-badge-".Length),
            LeaderboardLeagueLook.BackgroundPicture => "ui.leaderboard.background",
            _ when picture.StartsWith("promo-noads-", System.StringComparison.Ordinal) => HomePromo.Slot(PromoScene.NoAds),
            _ when picture.StartsWith("promo-daily-", System.StringComparison.Ordinal) => HomePromo.Slot(PromoScene.Daily),
            _ when picture.StartsWith(TwigSling + ".", System.StringComparison.Ordinal) => "ui.minigame.twig",
            _ when picture.StartsWith("jar-label-", System.StringComparison.Ordinal) || picture.StartsWith("jar-lid-", System.StringComparison.Ordinal) => "ui.minigame.skin.jar",
            SlingshotBackground => "ui.minigame.ground",
            SlingshotLogo => "ui.minigame.logo",
            SlingshotAcornSack => "ui.minigame.acorns",
            GardenBackground => "ui.minigame.garden.ground",
            GardenLogo => "ui.minigame.garden.logo",
            GardenFrame => "ui.minigame.garden.frame",
            GardenTile => "ui.minigame.garden.bed",
            GardenBubble => "ui.home.bubble.garden",
            GardenShovel => "ui.minigame.garden.tool.shovel",
            GardenDig => "ui.minigame.garden.dig",
            GardenGems => "ui.minigame.garden.gem",
            ChestSprout or ChestPurple or ChestRed => "ui.minigame.chest_opening.chest",
            ChestOpening => "ui.minigame.chest_opening",
            GardenPassageEarthFile => "ui.minigame.garden.passage",
            GardenPassageEdges => "ui.minigame.garden.passage",
            GardenPassage => "ui.minigame.garden.passage",
            GardenCard => "ui.minigame.garden.card",
            NectarBackground => "ui.minigame.nectar.ground",
            NectarLogo => "ui.minigame.nectar.logo",
            NectarJar => "ui.minigame.nectar.jar",
            NectarFrame => "ui.minigame.nectar.frame",
            NectarTray => "ui.minigame.nectar.tray",
            NectarBubble => "ui.home.bubble.nectar",
            NectarPassageBodyFile => "ui.minigame.nectar.passage",
            NectarPassageSign => "ui.minigame.nectar.passage.sign",
            NectarPassage => "ui.minigame.nectar.passage",
            _ when picture.StartsWith(NectarIngredientPrefix, System.StringComparison.Ordinal) => "ui.minigame.nectar.ingredient",
            DropletBackground => "ui.minigame.droplet.ground",
            DropletLogo => "ui.minigame.droplet.logo",
            DropletBranch => "ui.minigame.droplet.branch",
            DropletDrop => "ui.minigame.droplet.drop",
            DropletLeaf => "ui.minigame.droplet.leaf",
            DropletPot => "ui.minigame.droplet.pot",
            DropletPlank => "ui.minigame.droplet.plank",
            DropletBubble => "ui.home.bubble.droplet",
            DropletPassageMistFile => "ui.minigame.droplet.passage",
            DropletPassage => "ui.minigame.droplet.passage",
            DropletPassageLeaf => "ui.minigame.droplet.passage.leaf",
            LadybugBackground => "ui.minigame.ladybug.ground",
            LadybugLogo => "ui.minigame.ladybug.logo",
            LadybugCardBack => "ui.minigame.ladybug.card",
            LadybugCardFront => "ui.minigame.ladybug.card",
            LadybugCardGold => "ui.minigame.ladybug.card",
            LadybugLeaf => "ui.minigame.ladybug.leaf",
            LadybugCheck => "ui.minigame.ladybug.check",
            LadybugRunner => "ui.minigame.ladybug.runner",
            LadybugCurtainLeft => "ui.minigame.ladybug.curtain",
            LadybugCurtainRight => "ui.minigame.ladybug.curtain",
            LadybugBubble => "ui.home.bubble.ladybug",
            _ when picture.StartsWith(LadybugItemPrefix, System.StringComparison.Ordinal) => "ui.minigame.ladybug.item",
            LuckyBackground => "ui.minigame.lucky.ground",
            LuckyWallLeft => "ui.minigame.lucky.wall",
            LuckyWallRight => "ui.minigame.lucky.wall",
            LuckyLogo => "ui.minigame.lucky.logo",
            LuckyBase => "ui.minigame.lucky.mushroom",
            LuckyMushroom => "ui.minigame.lucky.mushroom",
            LuckyCoins => "ui.minigame.lucky.find",
            LuckySnail => "ui.minigame.lucky.find",
            LuckyCrystals => "ui.minigame.lucky.find",
            LuckyCoin => "ui.minigame.lucky.saved",
            LuckyBasket => "ui.minigame.lucky.basket",
            LuckyPlate => "ui.minigame.lucky.basket",
            LuckyTicket => "ui.minigame.lucky.ticket",
            LuckyTwigIdle => "ui.minigame.lucky.twig",
            LuckyTwigJoy => "ui.minigame.lucky.twig",
            LuckyTwigSad => "ui.minigame.lucky.twig",
            LuckyBubble => "ui.home.bubble.lucky",
            ButterflyBackground => "ui.minigame.butterfly.ground",
            ButterflyBubble => "ui.home.bubble.butterfly",
            ButterflyNetHandle => "ui.minigame.butterfly.net",
            _ when picture.StartsWith(ButterflyPrefix + "bee-", System.StringComparison.Ordinal) => "ui.minigame.butterfly.bee",
            _ when ButterflyUiSlot(picture) is string slot => slot,
            _ when TreasureSlot(picture) is string treasure => treasure,
            _ when picture.StartsWith(ButterflyPrefix, System.StringComparison.Ordinal) => "ui.minigame.butterfly.insect",
            _ when BloomRewardsSlot(picture) is string bloom => bloom,
            _ when GardenRaceSlot(picture) is string race => race,
            _ when BalloonBattleSlot(picture) is string balloon => balloon,
            BalloonBattleBubble => "ui.home.bubble.balloonbattle",
            LifeHeart => "ui.lives.heart",
            LifeHeartBroken => "ui.lives.heart",
            GardenRaceBubble => "ui.home.bubble.gardenrace",
            BloomPassLogo => "ui.bloompass.logo",
            BloomPassHeader or BloomPassHeaderFile => "ui.bloompass.header",
            BloomPassWell or BloomPassWellFile => "ui.bloompass.well",
            BloomPassBubble => "ui.home.bubble.bloompass",
            BloomPassFreeCard or BloomPassPremiumCard => "ui.bloompass.card",
            BloomPassDivider => "ui.bloompass.divider",
            FlowerPopBubble => "ui.home.bubble.flowerpop",
            _ when FlowerPopSlot(picture) is string slot => slot,
            EarthDayMorning or EarthDayDay or EarthDaySunset => "ui.minigame.earthday.ground",
            EarthDayBubble => "ui.home.bubble.earthday",
            LuckyCatchBubble => "ui.home.bubble.luckycatch",
            MovieNightBubble => "ui.home.bubble.movienight",
            ChallengeFish => "ui.luckycatch.fish",
            LuckyCatchLogo => "ui.luckycatch.logo",
            LuckyCatchHat or MovieNightHat => "ui.challenge.header",
            LuckyCatchPlate or MovieNightPlate => "ui.challenge.panel",
            LuckyCatchFoot or LuckyCatchFootFile => "ui.luckycatch.scene",
            MovieNightFoot or MovieNightFootFile => "ui.movienight.scene",
            MovieNightLogo => "ui.movienight.logo",
            MovieNightStrip => "ui.movienight.strip",
            MovieNightTwo or MovieNightOne => "ui.movienight.count",
            _ when System.Array.IndexOf(ChallengeChests, picture) is int chest && chest >= 0 => chest == 1 ? "ui.movienight.chest" : "ui.luckycatch.chest",
            _ when System.Array.IndexOf(MovieThings, picture) >= 0 => "ui.movienight.thing",
            EarthDayShovel => "ui.minigame.earthday.shovel",
            EarthDayZoom => "ui.minigame.earthday.magnifier",
            EarthDayBroom => "ui.minigame.earthday.broom",
            EarthDayBin => "ui.minigame.earthday.bin",
            EarthDaySketch => "ui.minigame.earthday.sketch",
            EarthDayFinaleStill or EarthDayFinaleBlur => "ui.minigame.earthday.finale",
            _ when picture.StartsWith(EarthDayChestPrefix, System.StringComparison.Ordinal) => "ui.minigame.earthday.chest",
            _ when picture.StartsWith(EarthDayShadowPrefix, System.StringComparison.Ordinal) => "ui.minigame.earthday.shadow",
            _ when picture.StartsWith(EarthDayPrefix, System.StringComparison.Ordinal) => "ui.minigame.earthday.layer",
            RooftopDay => "ui.minigame.rooftop.ground",
            RooftopNight => "ui.minigame.rooftop.ground",
            RooftopBubble => "ui.home.bubble.rooftop",
            RooftopHand => "ui.minigame.rooftop.marker",
            RooftopHeart => "ui.minigame.rooftop.heart",
            RooftopChest => "ui.minigame.rooftop.chest",
            RooftopGrandChest => "ui.minigame.rooftop.chest",
            _ when picture.StartsWith(MemoryPrefix, System.StringComparison.Ordinal) => "ui.memory.photo",
            RooftopFinaleStill => "ui.minigame.rooftop.finale",
            RooftopFinaleBlur => "ui.minigame.rooftop.finale",
            RooftopSketch => "ui.minigame.rooftop.preview",
            BackRed => "ui.back.red",
            _ when picture.StartsWith(RooftopShadowPrefix, System.StringComparison.Ordinal) => "ui.minigame.rooftop.shadow",
            _ when picture.StartsWith(RooftopPrefix, System.StringComparison.Ordinal) => "ui.minigame.rooftop.layer",
            LooksBubble => "ui.home.bubble.looks",
            _ when picture.StartsWith(TeamWardrobePrefix, System.StringComparison.Ordinal) => "ui.team.wardrobe",
            _ when picture.StartsWith(SlingshotTablePrefix, System.StringComparison.Ordinal) => "ui.minigame.table",
            SlingshotPassagePrefix + "pieces" => "ui.minigame.slingshot.passage.burst",
            SlingshotPassagePrefix + "bits" => "ui.minigame.slingshot.passage",
            SlingshotPassagePrefix + "light" => "ui.minigame.slingshot.passage",
            _ when picture.StartsWith(SlingshotPassagePrefix, System.StringComparison.Ordinal) => "ui.minigame.slingshot.passage.target",
            _ => throw new System.ArgumentException("Not an owner picture of pictures.md B, C, D or G: " + picture, nameof(picture)),
        };

        /// <summary>The gameplay background of a theme (B2 to B5): <c>gameplay-daylight</c>, <c>gameplay-pond</c>, …</summary>
        public static string Gameplay(string themeId) => "gameplay-" + (themeId switch
        {
            "daylight_garden" => "daylight",
            "moonlit_garden" => "moonlit",
            _ => themeId,
        });

        /// <summary>The background picture of a backdrop scene; gameplay depends on the level's theme.</summary>
        public static string Background(BackdropScene scene, string themeId) => scene switch
        {
            BackdropScene.Home => Home,
            BackdropScene.Splash => Splash,
            BackdropScene.Win => Win,
            _ => Gameplay(themeId),
        };

        /// <summary>
        /// Where the stone disc of the owner's win picture (B8) lies: the middle of its top, as a share of the picture's
        /// height (0.615 in the mint-teal clearing of 2026-10-14). The win stands the hero on it instead of a drawn pedestal (<see cref="TopAnchored"/>).
        /// </summary>
        public const float WinStageShare = 0.615f;

        /// <summary>
        /// The box of a background picture of <paramref name="width"/> × <paramref name="height"/> drawn over
        /// <paramref name="screen"/> from its top, centered across: at least cover-sized, and as large as it takes for the
        /// point at <paramref name="share"/> of its height (the win picture's stone disc, <see cref="WinStageShare"/>) to
        /// land on <paramref name="stageY"/> (where the layout's pedestal top is). Its foot may run below the screen.
        /// </summary>
        public static Box TopAnchored(Box screen, int width, int height, float stageY, float share)
        {
            float w = System.Math.Max(1, width);
            float h = System.Math.Max(1, height);
            float cover = System.Math.Max(screen.Width / w, screen.Height / h);
            float scale = System.Math.Max(cover, (stageY - screen.Top) / System.Math.Max(1f, share * h));
            return new Box(screen.CenterX - (w * scale / 2f), screen.Top, screen.CenterX + (w * scale / 2f), screen.Top + (h * scale));
        }

        /// <summary>
        /// The picture a backdrop scene shows (<see cref="Background"/>), except that the splash shows the Home garden
        /// while its own picture (B6) is missing, so the splash turns into Home without a jump. <paramref name="exists"/>
        /// tells whether the host has a picture of that name.
        /// </summary>
        public static string Resolve(BackdropScene scene, string themeId, System.Func<string, bool> exists) =>
            scene == BackdropScene.Splash && !exists(Splash) ? Home : Background(scene, themeId);

        /// <summary>
        /// The standing point on the approved victory clearing's stone disc, as a share of image height.
        /// The full-screen win anchors and zooms the picture so this point lies under the hero's feet.
        /// </summary>
        public const float WinDiscShare = WinStageShare;

        /// <summary>
        /// The zoom over cover-fitting of the owner's win picture (<paramref name="picW"/> × <paramref name="picH"/>) drawn
        /// top-anchored and centered across <paramref name="screen"/>, so its painted disc (<see cref="WinDiscShare"/>) lies on
        /// <paramref name="stageY"/> (where the hero's feet stand): max(1, (stageY − screen top) /
        /// (<see cref="WinDiscShare"/> × picH × cover)).
        /// </summary>
        public static float WinZoom(Box screen, float stageY, int picW = 852, int picH = 1846)
        {
            float cover = System.Math.Max(screen.Width / System.Math.Max(1f, picW), screen.Height / System.Math.Max(1f, picH));
            return System.Math.Max(1f, (stageY - screen.Top) / System.Math.Max(1f, WinDiscShare * picH * cover));
        }

        // ---- Variant icons on candy tiles (pictures.md G9–G24) ----

        /// <summary>The slot of a variant's detailed icon picture (<see cref="VariantIcon"/>): <c>tile.icon.leaf</c>, …</summary>
        public static string IconSlot(string iconId) => "tile.icon." + iconId;

        /// <summary>The slot of a variant's simplified board icon picture (<see cref="FieldIcon"/>): <c>tile.gem.leaf</c>, …</summary>
        public static string GemSlot(string iconId) => "tile.gem." + iconId;

        /// <summary>
        /// The icon picture a candy tile of <paramref name="iconId"/> draws over its face (spec 005 contracts/look.md §3.1):
        /// the simplified field icon on board and flat tiles (G17–G24), the detailed icon on sticker tiles (G9–G16); null
        /// for the mystery tile, whose "?" stays drawn. Whether the file exists is the host's question: without it the tile
        /// keeps its drawn symbol.
        /// </summary>
        public static string? TileIcon(string iconId, TileStyle style, TileState state) =>
            state == TileState.Mystery || iconId == "mystery" || style == TileStyle.Mosaic || style == TileStyle.BoardColor
                ? null
                : style == TileStyle.Sticker || style == TileStyle.MosaicIcon ? VariantIcon(iconId) : FieldIcon(iconId);

        /// <summary>
        /// The share of a board or flat tile's side that its field icon picture's box takes: the pictures keep about 4% of
        /// margin, so the icon itself spans about 62% of the tile.
        /// </summary>
        public const float FieldIconBox = 0.66f;

        /// <summary>
        /// The share of a sticker tile's side that its detailed icon picture's box takes: the pictures keep about 5% of
        /// margin, so the icon itself spans about 70% of the tile.
        /// </summary>
        public const float StickerIconBox = 0.76f;

        /// <summary>
        /// Where a tile's icon picture goes on the box the tile's picture is drawn in (<paramref name="tile"/>, top-down; a
        /// square, or a pressed tile's shorter box): a square of <see cref="FieldIconBox"/> or <see cref="StickerIconBox"/>
        /// of its width, centered across and on the face's middle (the picture's top part above its lip,
        /// <see cref="UiRaster.TileLipShare"/>).
        /// </summary>
        public static Box TileIconBox(Box tile, TileStyle style)
        {
            float face = tile.Height * (1f - UiRaster.TileLipShare(style));
            float side = tile.Width * (style == TileStyle.Sticker || style == TileStyle.MosaicIcon ? StickerIconBox : FieldIconBox);
            return Box.FromCenter(tile.CenterX, tile.Top + (face / 2f), side, side);
        }

        /// <summary>
        /// How opaque a tile's icon picture is over its face: a queued pod's (<see cref="TileState.Dimmed"/>) 0.55, so it
        /// mixes with the face dimmed 45% toward <c>parchment.bottom</c> as the drawn symbol does; a stuck slot's
        /// (<see cref="TileState.Grey"/>) grey copy (<see cref="GreyPixels"/>) 0.8 over the grey face; else 1.
        /// </summary>
        public static float TileIconAlpha(TileState state) => state == TileState.Dimmed ? 0.55f : state == TileState.Grey ? 0.8f : 1f;

        /// <summary>
        /// Turns RGBA bytes (straight or premultiplied alpha: the luma is linear) grey in place, with the luma of
        /// <see cref="Rgba.Grey"/>: the stuck tile's icon picture (the hosts make the grey copy once per picture).
        /// </summary>
        public static void GreyPixels(byte[] rgba)
        {
            for (int i = 0; i + 3 < rgba.Length; i += 4)
            {
                int l = ((299 * rgba[i]) + (587 * rgba[i + 1]) + (114 * rgba[i + 2]) + 500) / 1000;
                byte g = (byte)(l > 255 ? 255 : l);
                rgba[i] = g;
                rgba[i + 1] = g;
                rgba[i + 2] = g;
            }
        }
    }
}
