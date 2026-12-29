using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A part of a chest: its cell in the chest's sheet (the sheet's pixels) and where it lies in the chest's picture (rig units).</summary>
    public readonly struct ChestPart
    {
        public ChestPart(Box cell, Box at)
        {
            Cell = cell;
            At = at;
        }

        public Box Cell { get; }

        public Box At { get; }

        /// <summary>
        /// Only what lies between two rows of the picture, moved and stretched there: row <paramref name="a"/> comes to
        /// <paramref name="toA"/> and row <paramref name="b"/> to <paramref name="toB"/>. Empty when nothing of the part lies between them.
        /// </summary>
        public ChestPart Rows(float a, float b, float toA, float toB)
        {
            float k = Cell.Height / Math.Max(0.001f, At.Height), stretch = (toB - toA) / Math.Max(0.001f, b - a);
            float from = (float)Math.Round((Math.Max(a, At.Top) - At.Top) * k), to = Math.Min(Cell.Height, (float)Math.Round((Math.Min(b, At.Bottom) - At.Top) * k));
            float top = toA + ((At.Top + (from / k) - a) * stretch), bottom = toA + ((At.Top + (to / k) - a) * stretch);
            return new ChestPart(new Box(Cell.Left, Cell.Top + from, Cell.Right, Cell.Top + to), new Box(At.Left, top, At.Right, bottom));
        }
    }

    /// <summary>
    /// A mini-game's chest as its opening moves it (<see cref="ChestOpening"/>), whatever the game: the parts cut from the owner's
    /// closed and open pictures of it (<c>tools/mini-chests/gen_chest.py</c>, which writes them and the lines below), the foot's middle, the
    /// front wall's upper edge, the shut lid's lower edge, the hinge the lid turns on, the open lid's lip and the lids' tops, all in rig
    /// units. A new chest is added to the script and gets one instance here.
    /// </summary>
    public sealed class ChestRig
    {
        /// <summary>The turn at which the open picture was drawn (degrees).</summary>
        public const float OpenTurn = 100f;

        public ChestRig(string picture, ChestPart front, ChestPart lid, ChestPart lidOpen, ChestPart back, ChestPart pile, ChestPart halo,
            float footX, float footY, float rim, float seam, float hinge, float lip, float topShut, float topOpen, float halfWidth, bool clasped)
        {
            Picture = picture;
            Front = front;
            Lid = lid;
            LidOpen = lidOpen;
            Back = back;
            Pile = pile;
            Halo = halo;
            FootX = footX;
            FootY = footY;
            Rim = rim;
            Seam = seam;
            Hinge = hinge;
            Lip = lip;
            TopShut = topShut;
            TopOpen = topOpen;
            Width = (2f * halfWidth) - 4f;
            Clasped = clasped;

            // The view's tilt and the lid's depth that put its lip where both pictures have it: shut at the seam, open at its lip.
            double open = OpenTurn * Math.PI / 180.0, ratio = (hinge - lip) / (seam - hinge), tilt = Math.Atan2(Math.Sin(open), ratio + Math.Cos(open));
            Tilt = (float)(tilt * 180.0 / Math.PI);
            Arm = (float)((seam - hinge) / Math.Sin(tilt));
        }

        /// <summary>The chest's sheet, by its picture's name (<see cref="OwnerPictures"/>).</summary>
        public string Picture { get; }

        /// <summary>The front, the shut lid, the open lid (its outside over the lip, its inside under it), the box behind the coins, the coins and the light round the clasp.</summary>
        public ChestPart Front { get; }

        public ChestPart Lid { get; }

        public ChestPart LidOpen { get; }

        public ChestPart Back { get; }

        public ChestPart Pile { get; }

        public ChestPart Halo { get; }

        public float FootX { get; }

        public float FootY { get; }

        public float Rim { get; }

        public float Seam { get; }

        public float Hinge { get; }

        public float Lip { get; }

        public float TopShut { get; }

        public float TopOpen { get; }

        /// <summary>The chest's width (rig units).</summary>
        public float Width { get; }

        /// <summary>Whether the clasp hangs from the lid, over the front (else it stands on the front, over the lid).</summary>
        public bool Clasped { get; }

        /// <summary>The view's tilt (degrees) and the lid's depth from its hinge to its lip (rig units).</summary>
        public float Tilt { get; }

        public float Arm { get; }

        /// <summary>The owner's sprout chest (wood, green straps, a sprout for its clasp): Sprig's Garden's.</summary>
        public static readonly ChestRig Sprout = new ChestRig(OwnerPictures.ChestSprout,
            ChestSproutSheet.Front, ChestSproutSheet.Lid, ChestSproutSheet.LidOpen, ChestSproutSheet.Back, ChestSproutSheet.Pile, ChestSproutSheet.Halo,
            ChestSproutSheet.FootX, ChestSproutSheet.FootY, ChestSproutSheet.Rim, ChestSproutSheet.Seam, ChestSproutSheet.Hinge, ChestSproutSheet.Lip, ChestSproutSheet.TopShut, ChestSproutSheet.TopOpen, ChestSproutSheet.HalfWidth, ChestSproutSheet.Clasped);

        /// <summary>The owner's purple chest with gold bands and a purple gem hanging from its lid: Slingshot+'s, Bloom's Nectar's, Droplet Drop's and Ladybug Match's, and the chests on the way in Butterfly Catch and Flower Pop.</summary>
        public static readonly ChestRig Purple = new ChestRig(OwnerPictures.ChestPurple,
            ChestPurpleSheet.Front, ChestPurpleSheet.Lid, ChestPurpleSheet.LidOpen, ChestPurpleSheet.Back, ChestPurpleSheet.Pile, ChestPurpleSheet.Halo,
            ChestPurpleSheet.FootX, ChestPurpleSheet.FootY, ChestPurpleSheet.Rim, ChestPurpleSheet.Seam, ChestPurpleSheet.Hinge, ChestPurpleSheet.Lip, ChestPurpleSheet.TopShut, ChestPurpleSheet.TopOpen, ChestPurpleSheet.HalfWidth, ChestPurpleSheet.Clasped);

        /// <summary>The same in red with a red gem: the last one of Butterfly Catch and Flower Pop.</summary>
        public static readonly ChestRig Red = new ChestRig(OwnerPictures.ChestRed,
            ChestRedSheet.Front, ChestRedSheet.Lid, ChestRedSheet.LidOpen, ChestRedSheet.Back, ChestRedSheet.Pile, ChestRedSheet.Halo,
            ChestRedSheet.FootX, ChestRedSheet.FootY, ChestRedSheet.Rim, ChestRedSheet.Seam, ChestRedSheet.Hinge, ChestRedSheet.Lip, ChestRedSheet.TopShut, ChestRedSheet.TopOpen, ChestRedSheet.HalfWidth, ChestRedSheet.Clasped);

        /// <summary>The purple one in wood (<c>tools/challenges/pictures.py</c>): Lucky Catch's first chest.</summary>
        public static readonly ChestRig Wood = new ChestRig(OwnerPictures.ChestWood,
            ChestPurpleSheet.Front, ChestPurpleSheet.Lid, ChestPurpleSheet.LidOpen, ChestPurpleSheet.Back, ChestPurpleSheet.Pile, ChestPurpleSheet.Halo,
            ChestPurpleSheet.FootX, ChestPurpleSheet.FootY, ChestPurpleSheet.Rim, ChestPurpleSheet.Seam, ChestPurpleSheet.Hinge, ChestPurpleSheet.Lip, ChestPurpleSheet.TopShut, ChestPurpleSheet.TopOpen, ChestPurpleSheet.HalfWidth, ChestPurpleSheet.Clasped);

        public static IReadOnlyList<ChestRig> All { get; } = new[] { Sprout, Purple, Red, Wood };
    }

    /// <summary>A little thing of a game that flies out of its chest among the coins: its picture (<see cref="OwnerPictures"/>), its cell in it (none: all of it) and its longer side (show units).</summary>
    public readonly struct ChestThing
    {
        public ChestThing(string picture, float size, Box? cell = null)
        {
            Picture = picture;
            Size = size;
            Cell = cell;
        }

        public string Picture { get; }

        public float Size { get; }

        public Box? Cell { get; }
    }

    /// <summary>
    /// What a game's chest opening is made of, as data (<see cref="ChestOpening"/>; the owner's word of 2026-12-23, "the same chest everywhere"): the
    /// chest, the ground it stands on (the garden's turned earth, a big lily pad on the pond, else only its shade), the game's little things
    /// among the coins, the title, whether the sign with it turns over out of a panel of the page or drops in, and the chest its stages on the
    /// way give, opening by itself (<see cref="ChestOpening.QuickSeconds"/>), where the game has them. The rewards come from the game's session
    /// (<see cref="ChestEnd.Rewards"/>), the place from its page (<see cref="ChestOpening.Layout"/>).
    /// </summary>
    public sealed class ChestPlan
    {
        public ChestPlan(ChestRig rig, string? titleKey, IReadOnlyList<ChestThing> things, bool earth = false, bool turns = false, string? pad = null, ChestRig? small = null)
        {
            Rig = rig;
            TitleKey = titleKey;
            Things = things;
            Earth = earth;
            Turns = turns;
            Pad = pad;
            Small = small ?? rig;
        }

        public ChestRig Rig { get; }

        /// <summary>The chest of a stage on the way.</summary>
        public ChestRig Small { get; }

        /// <summary>The words on the sign over the rewards; none on a page that needs no sign (the owner's word of 2026-12-29 on Movie Night: "just the rewards and that is all").</summary>
        public string? TitleKey { get; }

        public IReadOnlyList<ChestThing> Things { get; }

        /// <summary>Whether the chest lands in the garden's patch of turned earth.</summary>
        public bool Earth { get; }

        /// <summary>The lily pad (its picture, <see cref="OwnerPictures"/>) the chest lands on where the ground is water: rings spread from under it, no dust. None on land.</summary>
        public string? Pad { get; }

        /// <summary>Whether the page has a panel that turns over into the sign.</summary>
        public bool Turns { get; }

        /// <summary>Sprig's Garden's: the sprout chest in the earth, its seven gems, the sign the back of the "Find:" panel.</summary>
        public static readonly ChestPlan Garden = new ChestPlan(ChestRig.Sprout, "minigame.garden.all_done", new[]
        {
            Gem(SprigGardenGemSheet.L), Gem(SprigGardenGemSheet.Z), Gem(SprigGardenGemSheet.J), Gem(SprigGardenGemSheet.S), Gem(SprigGardenGemSheet.I), Gem(SprigGardenGemSheet.O), Gem(SprigGardenGemSheet.T),
        }, earth: true, turns: true);

        /// <summary>Slingshot+'s: acorns.</summary>
        public static readonly ChestPlan Slingshot = new ChestPlan(ChestRig.Purple, "minigame.slingshot_physics.all_done", new[] { new ChestThing(OwnerPictures.LadybugItemPicture(Meta.MiniGames.LadybugItem.Acorn), 112f) });

        /// <summary>Bloom's Nectar's: a few of its ingredients.</summary>
        public static readonly ChestPlan Nectar = new ChestPlan(ChestRig.Purple, "minigame.nectar.all_done", new[]
        {
            Ingredient(Meta.MiniGames.NectarIngredient.Hibiscus), Ingredient(Meta.MiniGames.NectarIngredient.Lemon), Ingredient(Meta.MiniGames.NectarIngredient.Raspberry), Ingredient(Meta.MiniGames.NectarIngredient.Blueberries), Ingredient(Meta.MiniGames.NectarIngredient.Daisy),
        });

        /// <summary>Droplet Drop's: drops of water.</summary>
        public static readonly ChestPlan Droplet = new ChestPlan(ChestRig.Purple, "minigame.droplet.all_done", new[] { new ChestThing(OwnerPictures.DropletDrop, 104f) });

        /// <summary>Ladybug Match's: a few of its cards' pictures.</summary>
        public static readonly ChestPlan Ladybug = new ChestPlan(ChestRig.Purple, "minigame.ladybug.all_done", new[]
        {
            Card(Meta.MiniGames.LadybugItem.Star), Card(Meta.MiniGames.LadybugItem.Cherries), Card(Meta.MiniGames.LadybugItem.Mushroom), Card(Meta.MiniGames.LadybugItem.Strawberry), Card(Meta.MiniGames.LadybugItem.Lemon),
        });

        /// <summary>Butterfly Catch's: the meadow's flowers; a purple chest a meadow on the way.</summary>
        public static readonly ChestPlan Butterfly = new ChestPlan(ChestRig.Red, "minigame.butterfly.all", new[]
        {
            Card(Meta.MiniGames.LadybugItem.Daisy), Card(Meta.MiniGames.LadybugItem.Tulip), Card(Meta.MiniGames.LadybugItem.Sunflower),
        }, small: ChestRig.Purple);

        /// <summary>Flower Pop's: its flowers, on a lily pad; a purple chest at the ponds on the way that have one.</summary>
        public static readonly ChestPlan FlowerPop = new ChestPlan(ChestRig.Red, "minigame.flowerpop.done", new[] { Flower('P'), Flower('B'), Flower('Y'), Flower('V') }, pad: OwnerPictures.FlowerPopUi("pad"), small: ChestRig.Purple);

        /// <summary>Summer Bingo's (the owner's word of 2026-12-26): shells, starfish and beach balls among the coins; a purple chest a full card.</summary>
        public static readonly ChestPlan Bingo = new ChestPlan(ChestRig.Red, "summerbingo.complete", new[]
        {
            Beach(0), Beach(1), Beach(2),
        }, small: ChestRig.Purple);

        /// <summary>The Bloom Pass' gift (the owner's word of 2026-12-28), opened over the darkened page: hearts of its season among the coins.</summary>
        public static readonly ChestPlan Pass = new ChestPlan(ChestRig.Purple, "bloompass.title", new[] { new ChestThing(OwnerPictures.RooftopHeart, 104f) });

        /// <summary>Lucky Catch's (the owner's word of 2026-12-29): his fish among the coins, on a lily pad of the pond; the purple chest on the way, and the wooden one before it.</summary>
        public static readonly ChestPlan LuckyCatch = new ChestPlan(ChestRig.Red, null, new[] { new ChestThing(OwnerPictures.ChallengeFish, 128f) }, pad: OwnerPictures.FlowerPopUi("pad"), small: ChestRig.Purple);

        public static readonly ChestPlan LuckyCatchFirst = new ChestPlan(ChestRig.Red, null, new[] { new ChestThing(OwnerPictures.ChallengeFish, 128f) }, small: ChestRig.Wood);

        /// <summary>Movie Night's (the owner's word of 2026-12-29): the popcorn and the tickets among the coins.</summary>
        public static readonly ChestPlan MovieNight = new ChestPlan(ChestRig.Purple, null, new[]
        {
            new ChestThing(OwnerPictures.MovieThing(Meta.MiniGames.MovieThing.Popcorn), 124f), new ChestThing(OwnerPictures.MovieThing(Meta.MiniGames.MovieThing.Tickets), 120f),
        });

        public static IReadOnlyList<ChestPlan> All { get; } = new[] { Garden, Slingshot, Nectar, Droplet, Ladybug, Butterfly, FlowerPop, Bingo, Pass, LuckyCatch, LuckyCatchFirst, MovieNight };

        /// <summary>A thing of the beach (<c>Decor/summerbingo-things.png</c>, tools/summer-bingo): a shell, a starfish, a ball, three square cells beside each other.</summary>
        private static ChestThing Beach(int i) => new ChestThing(OwnerPictures.BingoThings, 116f, new Box(i * 200f, 0f, (i + 1) * 200f, 200f));

        private static ChestThing Gem(Box cell) => new ChestThing(OwnerPictures.GardenGems, 88f, cell);

        private static ChestThing Card(Meta.MiniGames.LadybugItem item) => new ChestThing(OwnerPictures.LadybugItemPicture(item), 112f);

        private static ChestThing Flower(char letter) => new ChestThing(OwnerPictures.FlowerPopFlower(letter), 116f);

        private static ChestThing Ingredient(Meta.MiniGames.NectarIngredient kind) => new ChestThing(OwnerPictures.NectarIngredientPicture(kind), 108f);
    }
}
