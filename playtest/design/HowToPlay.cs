using System;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Rounds;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using Dig = Bloomlings.Client.UI.Design.SprigGardenDigSheet;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Every page's "How to play?" (<see cref="Explainer"/>; the owner's word and screenshot of 2026-12-28), in one place: win levels, collect what the
    /// game is played with, what one does there, and what for, each a picture put together from the game's own art. None looks at its page: the same
    /// steps in the same places whatever stands, scrolls or plays there. The texts are <c>explainer.*</c> and the games' own <c>*.howto.*</c>.
    /// </summary>
    public static class HowToPlay
    {
        // ---- The mini-games -----------------------------------------------------------------------------------------------------

        public static Explainer Slingshot(DesignApp app) => Game("minigame.slingshot_physics", MiniGameToken.Acorn, (p, box) =>
        {
            // The things of a table with an acorn on its way into them.
            SlingshotPhysicsScreen.Pile(p, app, new Box(box.Left + (0.22f * box.Width), box.Top, box.Right + (0.04f * box.Width), box.Bottom));
            for (int i = 4; i >= 1; i--)
            {
                p.FillCircle(box.Left + ((0.20f - (0.062f * i)) * box.Width), box.Top + ((0.44f + (0.052f * i)) * box.Height), (0.050f - (0.007f * i)) * box.Width, C.ExplainerArrowLight.WithAlpha(0.85f - (0.17f * i)));
            }

            Turned(p, -34f, Part(box, 0.20f, 0.38f, 0.36f), b => SlingshotScreen.Acorn(p, b));
        }, ChestPlan.Slingshot).WithNote(T("minigame.slingshot_physics.howto.note"));

        public static Explainer Garden() => Game("minigame.garden", MiniGameToken.Shovel, (p, box) =>
        {
            // Nine beds, four of them dug: a whole shape of gems.
            Plot(p, box, out Box inner);
            float bed = inner.Width / 3f;
            for (int i = 0; i < 9; i++)
            {
                int x = i % 3, y = i / 3;
                Box at = new Box(inner.Left + (x * bed), inner.Top + (y * bed), inner.Left + ((x + 1) * bed), inner.Top + ((y + 1) * bed)).Inset(0.01f * bed);
                if (Array.IndexOf(s_dug, i) < 0)
                {
                    Fit(p, OwnerPictures.GardenTile, at);
                    continue;
                }

                p.SpritePart(Decor(OwnerPictures.GardenDig), Dig.Pits[i % Dig.Pits.Length], at);
                SprigGardenScreen.Gem(p, at.Inset(0.15f * bed), GardenShapeKind.L, 0f);
            }
        }, ChestPlan.Garden).WithNote(T("minigame.garden.howto.note"));

        public static Explainer Nectar() => Game("minigame.nectar", MiniGameToken.Nectar, (p, box) =>
        {
            // The jar over a row that was mixed: in its place, elsewhere, not in the recipe.
            Fit(p, OwnerPictures.NectarJar, Part(box, 0.5f, 0.29f, 0.64f));
            float w = 0.32f * box.Width, h = w * BloomNectarLook.CellAspect;
            for (int i = 0; i < 3; i++)
            {
                BloomNectarScreen.Place(p, Box.FromCenter(box.Left + ((0.5f + ((i - 1) * 0.345f)) * box.Width), box.Bottom - (h / 2f), w, h), s_marks[i], s_mixed[i], 1f);
            }
        }, ChestPlan.Nectar).WithNote(T("minigame.nectar.howto.note"));

        public static Explainer Droplet() => Game("minigame.droplet", MiniGameToken.Drop, (p, box) =>
        {
            // A drop hopping off the leaves into its pot.
            Turned(p, 8f, Part(box, 0.20f, 0.36f, 0.36f), b => Fit(p, OwnerPictures.DropletLeaf, b));
            Turned(p, -64f, Part(box, 0.83f, 0.33f, 0.36f), b => Fit(p, OwnerPictures.DropletLeaf, b));
            Dots(p, box, (0.27f, 0.17f), (0.40f, 0.10f), (0.49f, 0.14f));
            Fit(p, OwnerPictures.DropletDrop, Part(box, 0.52f, 0.33f, 0.28f));
            Box pot = Part(box, 0.52f, 0.76f, 0.52f);
            Fit(p, OwnerPictures.DropletPot, pot);
            Letters(p, "50", pot.CenterX, pot.CenterY + (0.10f * pot.Height), 0.30f * pot.Height, pot.Width);
        }, ChestPlan.Droplet).WithNote(T("minigame.droplet.howto.note"));

        public static Explainer Ladybug() => Game("minigame.ladybug", MiniGameToken.Leaf, (p, box) =>
        {
            // Two of a kind face up over a third card's back.
            LadybugMatchScreen.DrawCard(p, Part(box, 0.5f, 0.27f, 0.46f), LadybugItem.Cherries, false, 1f, 0f);
            Turned(p, -9f, Part(box, 0.27f, 0.67f, 0.52f), b => LadybugMatchScreen.DrawCard(p, b, LadybugItem.Ladybug, true, 1f, 0f));
            Turned(p, 9f, Part(box, 0.73f, 0.67f, 0.52f), b => LadybugMatchScreen.DrawCard(p, b, LadybugItem.Ladybug, true, 1f, 1f));
        }, ChestPlan.Ladybug).WithNote(T("minigame.ladybug.howto.note"));

        public static Explainer Lucky() => Collect("minigame.lucky", MiniGameToken.Basket)
            .Step((p, box) =>
            {
                // A mushroom lifted off its find.
                Fit(p, OwnerPictures.LuckyBase, new Box(box.Left, box.Top + (0.62f * box.Height), box.Right, box.Bottom));
                Fit(p, OwnerPictures.LuckyCoins, Part(box, 0.56f, 0.70f, 0.50f));
                Turned(p, -16f, Part(box, 0.40f, 0.31f, 0.62f), b => Fit(p, OwnerPictures.LuckyMushroom, b));
            }, T("minigame.lucky.howto.act"))
            .Prize((p, box) =>
            {
                Fit(p, OwnerPictures.LuckyTwigJoy, new Box(box.Left + (0.16f * box.Width), box.Top, box.Left + (0.56f * box.Width), box.Top + (0.78f * box.Height)));
                Fit(p, OwnerPictures.LuckyCoins, Around(box, 0.21f, 0.62f, 0.42f));
                Fit(p, OwnerPictures.LuckyCrystals, Around(box, 0.52f, 0.60f, 0.42f));
                Fit(p, OwnerPictures.LuckyBasket, new Box(box.Left + (0.02f * box.Width), box.Top + (0.60f * box.Height), box.Left + (0.70f * box.Width), box.Bottom));
                Fit(p, OwnerPictures.LuckySnail, Around(box, 0.86f, 0.70f, 0.56f));
            }, T("minigame.lucky.howto.prize"))
            .WithNote(T("minigame.lucky.howto.note"));

        public static Explainer Butterfly() => Game("minigame.butterfly", MiniGameToken.Net, (p, box) =>
        {
            Fit(p, OwnerPictures.ButterflyBubble, box.Inset(0.02f * box.Width));
        }, ChestPlan.Butterfly).WithNote(T("minigame.butterfly.howto.note"));

        public static Explainer FlowerPop() => Game("minigame.flowerpop", MiniGameToken.Can, (p, box) =>
        {
            // The middle flower popped: its petals on their way to the four round it.
            foreach ((float x, float y) in s_cross)
            {
                Fit(p, OwnerPictures.FlowerPopUi("pad"), Part(box, 0.5f + (0.355f * x), 0.5f + (0.355f * y), 0.31f));
                Fit(p, OwnerPictures.FlowerPopFlower(x != 0f ? 'B' : 'Y'), Part(box, 0.5f + (0.355f * x), 0.5f + (0.355f * y), 0.25f));
            }

            Fit(p, OwnerPictures.FlowerPopUi("pad"), Part(box, 0.5f, 0.5f, 0.42f));
            Fit(p, OwnerPictures.FlowerPopFlower('P'), Part(box, 0.5f, 0.5f, 0.40f));
            for (int i = 0; i < s_cross.Length; i++)
            {
                (float x, float y) = s_cross[i];
                Turned(p, i * 90f, Part(box, 0.5f + (0.205f * x), 0.5f + (0.205f * y), 0.13f), b => Fit(p, OwnerPictures.FlowerPopUi("arrow"), b));
            }

            Fit(p, OwnerPictures.FlowerPopUi("can"), Part(box, 0.82f, 0.17f, 0.36f));
        }, ChestPlan.FlowerPop).WithNote(T("minigame.flowerpop.howto.note"));

        public static Explainer Treasure() => Collect("minigame.treasure", MiniGameToken.Die)
            .Step((p, box) =>
            {
                // Twig hopping on over the platforms.
                foreach ((float x, float y, float w) in s_platforms)
                {
                    Fit(p, OwnerPictures.TreasurePlatform, Part(box, x, y, w));
                }

                Fit(p, OwnerPictures.TreasureTwig("jump"), Part(box, 0.42f, 0.40f, 0.66f));
                Kit.Petal(p, Part(box, 0.84f, 0.30f, 0.22f));
            }, T("minigame.treasure.howto.act"))
            .Prize((p, box) => Treasures(p, box, b => Fit(p, OwnerPictures.TreasureChest(TreasureChestTier.Grand, false), b)), T("minigame.treasure.howto.prize"))
            .WithNote(T("minigame.treasure.howto.note"));

        // ---- The makeovers ------------------------------------------------------------------------------------------------------

        public static Explainer Rooftop() => Collect("minigame.rooftop", MiniGameToken.Heart)
            .Step((p, box) =>
            {
                Fit(p, OwnerPictures.RooftopFile("rooftop-arch"), new Box(box.Left + (0.02f * box.Width), box.Top, box.Right - (0.02f * box.Width), box.Top + (0.94f * box.Height)));
                Fit(p, OwnerPictures.RooftopBubble, Part(box, 0.5f, 0.70f, 0.72f));
                Fit(p, OwnerPictures.RooftopHand, Part(box, 0.86f, 0.84f, 0.34f));
            }, T("minigame.rooftop.howto.act"))
            .Prize((p, box) => Treasures(p, box, b => Fit(p, OwnerPictures.RooftopGrandChest, b)), T("minigame.rooftop.howto.prize"))
            .WithNote(T("minigame.rooftop.howto.note"));

        public static Explainer EarthDay() => Collect("minigame.earthday", MiniGameToken.EarthShovel)
            .Step((p, box) =>
            {
                Fit(p, OwnerPictures.EarthDayFile("earthday-bush"), Part(box, 0.72f, 0.42f, 0.56f));
                Fit(p, OwnerPictures.EarthDayFile("earthday-tulip"), Part(box, 0.24f, 0.36f, 0.56f));
                Fit(p, OwnerPictures.EarthDayFile("earthday-planter"), Part(box, 0.52f, 0.50f, 0.62f));
                Fit(p, OwnerPictures.EarthDayFile("earthday-lotus"), Part(box, 0.26f, 0.80f, 0.40f));
                Fit(p, OwnerPictures.RooftopHand, Part(box, 0.84f, 0.84f, 0.34f));
            }, T("minigame.earthday.howto.act"))
            .Prize((p, box) => Treasures(p, box, b => Fit(p, OwnerPictures.EarthDayFile("earthday-chest-earth"), b)), T("minigame.earthday.howto.prize"))
            .WithNote(T("minigame.earthday.howto.note"));

        // ---- The pass and Home's bar --------------------------------------------------------------------------------------------

        public static Explainer Pass() => Collect("bloompass", MiniGameToken.PassHeart)
            .Step((p, box) =>
            {
                Box card = new Box(box.Left, box.Top + (0.16f * box.Height), box.Right, box.Top + (0.80f * box.Height));
                RewardCards.Face(p, card, Decor(OwnerPictures.BloomPassFreeCard), false, -1f);
                RewardCards.Coins(p, Box.FromCenter(card.CenterX, card.CenterY - (0.04f * card.Height), 0.72f * card.Height, 0.72f * card.Height), 50);
                Kit.CheckBadge(p, card.Right - (0.07f * card.Width), card.Bottom - (0.06f * card.Height), 0.46f * card.Height);
            }, T("bloompass.howto.act"))
            .Prize((p, box) =>
            {
                Box card = new Box(box.Left + (0.05f * box.Width), box.Top + (0.10f * box.Height), box.Right - (0.05f * box.Width), box.Top + (0.92f * box.Height));
                RewardCards.Face(p, card, RewardCards.Gold, true, -1f);
                float side = 0.66f * card.Height;
                ChestOpeningView.Rest(p, ChestPlan.Pass.Rig, ChestOpening.RestIn(ChestPlan.Pass.Rig, card, 0.80f));
                Kit.BoosterIcon(p, BloomPassPlan.Shuffle, Box.FromCenter(card.Left + (0.17f * card.Width), card.CenterY, 0.86f * side, 0.86f * side));
                RewardCards.Coins(p, Box.FromCenter(card.Right - (0.17f * card.Width), card.CenterY, side, side), 200);
            }, T("bloompass.howto.prize"))
            .WithNote(T("bloompass.howto.note"));

        public static Explainer BloomRewards() => new Explainer().Step(Board, T("explainer.win"))
            .Step((p, box) =>
            {
                float middle = box.Top + (0.62f * box.Height);
                Box channel = new Box(box.Left - (0.04f * box.Width), middle - (0.15f * box.Height), box.Right - (0.08f * box.Width), middle + (0.15f * box.Height)), well = UiRaster.ProgressWell(channel);
                ProgressBars.ChannelAndFill(p, channel, well.Left + (0.72f * well.Width), ProgressTints.Green, "ui.home.progress");
                Kit.Petal(p, Part(box, 0.90f, 0.62f, 0.46f));
            }, T("bloomrewards.howto.act"))
            .Prize((p, box) =>
            {
                Glow(p, box);
                Fit(p, "shop-coins-5", Around(box, 0.5f, 0.52f, 0.98f));
            }, T("bloomrewards.howto.prize"))
            .WithNote(T("bloomrewards.howto.note"));

        // ---- The races ----------------------------------------------------------------------------------------------------------

        public static Explainer GardenRace() => Collect("gardenrace", MiniGameToken.Snail)
            .Step((p, box) =>
            {
                Fit(p, OwnerPictures.GardenRace("racer-drop"), Part(box, 0.24f, 0.28f, 0.44f));
                Fit(p, OwnerPictures.GardenRace("racer-sprig"), Part(box, 0.60f, 0.62f, 0.76f));
            }, T("gardenrace.howto.act"))
            .Prize((p, box) => Podium(p, box, OwnerPictures.GardenRace("chest-gold"), OwnerPictures.GardenRace("chest-silver"), OwnerPictures.GardenRace("chest-bronze")), T("gardenrace.howto.prize"))
            .WithNote(T("gardenrace.howto.note"));

        public static Explainer Balloon() => Collect("balloonbattle", MiniGameToken.Balloon)
            .Step((p, box) =>
            {
                Fit(p, OwnerPictures.BalloonBattle("cloud-wide"), Part(box, 0.70f, 0.86f, 0.62f));
                Fit(p, OwnerPictures.BalloonBattle("balloon-coral"), Part(box, 0.20f, 0.68f, 0.46f));
                Fit(p, OwnerPictures.BalloonBattle("balloon-blue"), Part(box, 0.86f, 0.62f, 0.40f));
                Fit(p, OwnerPictures.BalloonBattle("balloon-lime"), Part(box, 0.52f, 0.40f, 0.80f));
            }, T("balloonbattle.howto.act"))
            .Prize((p, box) => Podium(p, box, OwnerPictures.BalloonBattle("chest-1"), OwnerPictures.BalloonBattle("chest-2"), OwnerPictures.BalloonBattle("chest-3")), T("balloonbattle.howto.prize"))
            .WithNote(T("balloonbattle.howto.note"));

        // ---- The events ---------------------------------------------------------------------------------------------------------

        /// <summary>An event with a trail: its levels, the way up, its stops and the grand one.</summary>
        public static Explainer Trail(TrailEvent e) => new Explainer().Step(Board, e.T("howto.win"))
            .Step((p, box) => e.DrawWay(p, box), e.T("howto.way"))
            .Step((p, box) => e.DrawStopIcon(p, 0, box.Inset(0.06f * box.Width), false), e.T("howto.stop"))
            .Prize((p, box) => Treasures(p, box, b => e.DrawStopIcon(p, 0, Box.FromCenter(b.CenterX, b.CenterY, b.Height, b.Height), true)), e.T("howto.prize"));

        public static Explainer Bingo(BingoSession s) => new Explainer()
            .Step((p, box) =>
            {
                Framed(p, box, inner => BingoScreen.Sample(p, s, 0, inner, true));
                Fit(p, OwnerPictures.RooftopHand, Part(box, 0.84f, 0.80f, 0.40f));
            }, T("summerbingo.howto.pick"))
            .Step(Board, T("summerbingo.howto.win"))
            .Step((p, box) =>
            {
                // A full row and its prize.
                float cell = 0.255f * box.Width;
                for (int i = 0; i < 9; i++)
                {
                    int x = i % 3, y = i / 3;
                    Box at = new Box(box.Left + (x * cell * 1.04f), box.Top + (y * cell * 1.04f) + (0.10f * box.Height), box.Left + (x * cell * 1.04f) + cell, box.Top + (y * cell * 1.04f) + (0.10f * box.Height) + cell);
                    p.FillRound(at, 0.14f * cell, C.BingoPaper);
                    BingoScreen.Sample(p, s, i, at.Inset(0.05f * cell), y != 1);
                }

                Kit.Petal(p, Part(box, 0.89f, 0.10f + (1.54f * 0.265f), 0.24f));
            }, T("summerbingo.howto.line"))
            .Prize((p, box) => Treasures(p, box, b => ChestOpeningView.Rest(p, ChestPlan.Bingo.Rig, ChestOpening.RestIn(ChestPlan.Bingo.Rig, b, 1f))), T("summerbingo.howto.prize"));

        // ---- The challenges -----------------------------------------------------------------------------------------------------

        public static Explainer LuckyCatch() => new Explainer()
            .Step((p, box) =>
            {
                // A picked challenge among three.
                for (int i = 0; i < 3; i++)
                {
                    Box card = Box.FromCenter(box.Left + ((0.18f + (0.32f * i)) * box.Width), box.Top + ((i == 1 ? 0.48f : 0.42f) * box.Height), (i == 1 ? 0.40f : 0.30f) * box.Width, (i == 1 ? 0.74f : 0.58f) * box.Height);
                    Kit.RaisedRow(p, card, 0.07f * box.Width, i == 1 ? GardenLook.RowYou : null);
                    float side = 0.80f * card.Width;
                    ChallengePages.Icon(p, s_challenges[i], Box.FromCenter(card.CenterX, card.Top + (0.10f * card.Height) + (side / 2f), side, side));
                    Box own = new Box(card.Left + (0.10f * card.Width), card.Top + (0.68f * card.Height), card.Right - (0.10f * card.Width), card.Top + (0.84f * card.Height));
                    ProgressBars.ChannelAndFill(p, own, own.Left + ((i == 1 ? 0.6f : 0f) * own.Width), ProgressTints.Green, "ui.challenge.bar");
                }

                Fit(p, OwnerPictures.RooftopHand, Part(box, 0.74f, 0.84f, 0.36f));
            }, T("luckycatch.howto.pick"))
            .Step((p, box) =>
            {
                Board(p, new Box(box.Left + (0.12f * box.Width), box.Top, box.Right - (0.12f * box.Width), box.Top + (0.76f * box.Height)));
                Box bar = new Box(box.Left, box.Top + (0.80f * box.Height), box.Right, box.Bottom);
                ChallengePages.Bar(p, bar, 0.7f, "7/10");
            }, T("luckycatch.howto.fill"))
            .Step((p, box) =>
            {
                Glow(p, box);
                Fit(p, OwnerPictures.ChallengeFish, box.Inset(0.06f * box.Width));
            }, T("luckycatch.howto.fish"))
            .Prize((p, box) => Treasures(p, box, b => Fit(p, OwnerPictures.ChallengeChests[2], b)), T("luckycatch.howto.prize"))
            .WithNote(T("luckycatch.howto.note"));

        public static Explainer MovieNight() => new Explainer()
            .Step((p, box) =>
            {
                for (int i = 0; i < 3; i++)
                {
                    Box row = new Box(box.Left, box.Top + (((0.07f + (0.30f * i))) * box.Height), box.Right, box.Top + ((0.33f + (0.30f * i)) * box.Height));
                    Kit.RaisedRow(p, row, 0.07f * box.Width, i == 0 ? GardenLook.RowYou : null);
                    float side = 0.84f * row.Height;
                    ChallengePages.Icon(p, s_challenges[i], Box.FromCenter(row.Left + (0.62f * row.Height), row.CenterY, side, side));
                    if (i == 0)
                    {
                        Kit.CheckBadge(p, row.Right - (0.60f * row.Height), row.CenterY, 0.70f * row.Height);
                    }

                    Box bar = new Box(row.Left + (1.25f * row.Height), row.CenterY - (0.20f * row.Height), row.Right - ((i == 0 ? 1.20f : 0.30f) * row.Height), row.CenterY + (0.20f * row.Height));
                    ProgressBars.ChannelAndFill(p, bar, bar.Left + ((i == 0 ? 1f : i == 1 ? 0.6f : 0.35f) * bar.Width), ProgressTints.Green, "ui.challenge.bar");
                }
            }, T("movienight.howto.list"))
            .Step((p, box) =>
            {
                Glow(p, box);
                Fit(p, OwnerPictures.MovieThing(MovieThing.Popcorn), Part(box, 0.30f, 0.34f, 0.56f));
                Fit(p, OwnerPictures.MovieThing(MovieThing.Drinks), Part(box, 0.74f, 0.36f, 0.50f));
                Fit(p, OwnerPictures.MovieThing(MovieThing.Reel), Part(box, 0.30f, 0.78f, 0.52f));
                Fit(p, OwnerPictures.MovieThing(MovieThing.Tickets), Part(box, 0.76f, 0.78f, 0.48f));
            }, T("movienight.howto.things"))
            .Prize((p, box) => Treasures(p, box, b => Fit(p, OwnerPictures.ChallengeChests[1], b)), T("movienight.howto.prize"))
            .WithNote(T("movienight.howto.note"));

        private static readonly ChallengeKind[] s_challenges = { ChallengeKind.Flowers, ChallengeKind.SlingshotTables, ChallengeKind.TreasureRolls };

        // ---- What they share ----------------------------------------------------------------------------------------------------

        private static string T(string key) => PlaytestText.T(key);

        private static string Decor(string picture) => PainterBase.DecorPrefix + picture;

        /// <summary>The first two steps of nearly every game: win levels, collect what it is played with.</summary>
        private static Explainer Collect(string prefix, MiniGameToken token) => new Explainer()
            .Step(Board, T("explainer.win"))
            .Step((p, box) =>
            {
                Glow(p, box);
                HomeRewards.TokenArt(p, token, box.Inset(0.08f * box.Width));
            }, T(prefix + ".howto.collect"));

        /// <summary>A mini-game with stages: levels, tokens, what one does (<paramref name="act"/>), and the chest at the end of its bar.</summary>
        private static Explainer Game(string prefix, MiniGameToken token, Action<IPainter, Box> act, ChestPlan chest) => Collect(prefix, token)
            .Step(act, T(prefix + ".howto.act"))
            .Prize((p, box) => Treasures(p, box, b => ChestOpeningView.Rest(p, chest.Rig, ChestOpening.RestIn(chest.Rig, b, 1f))), T(prefix + ".howto.prize"));

        private static void Board(IPainter p, Box box) => Board(p, box, check: true);

        /// <summary>A won level: nine cubes of its board in the cream frame, the green check over the corner (<paramref name="check"/> off: a level to play).</summary>
        internal static void Board(IPainter p, Box box, bool check)
        {
            Framed(p, box, inner =>
            {
                BoardCubeLook look = ClearPreview.BoxCubes;
                float cell = inner.Width / 3f;
                for (int i = 0; i < 9; i++)
                {
                    int x = i % 3, y = i / 3;
                    Box cube = ClearPainter.CubeAt(inner.Left + ((x + 0.5f) * cell), inner.Top + ((y + 0.5f) * cell), cell, look);
                    Kit.BoardCube(p, cube, RoundMaterial.All[s_cubes[i]], look);
                }
            });
            if (check)
            {
                Kit.CheckBadge(p, box.Right - (0.12f * box.Width), box.Bottom - (0.12f * box.Height), 0.50f * box.Width);
            }
        }

        /// <summary>A cream frame with a thin wooden line round it and what stands in it.</summary>
        private static void Framed(IPainter p, Box box, Action<Box> inside)
        {
            Box frame = box.Inset(0.03f * box.Width);
            float r = 0.10f * box.Width;
            p.FillRound(frame.Offset(0f, 0.018f * box.Height), r, C.ExplainerArrowEdge);
            p.FillRound(frame, r, C.ExplainerArrowSide.Mix(C.CreamFace, 0.35f));
            p.FillRound(frame.Inset(0.012f * box.Width), r - (0.012f * box.Width), C.CreamFace);
            p.FillRound(frame.Inset(0.045f * box.Width), r - (0.04f * box.Width), C.BingoPaper);
            inside(frame.Inset(0.06f * box.Width));
        }

        /// <summary>A piece of an event's map (<paramref name="source"/>, in the picture's own pixels) in the frame.</summary>
        internal static void MapPiece(IPainter p, Box box, string map, Box source) => Framed(p, box, inner =>
        {
            p.PushClipRound(inner, 0.05f * inner.Width);
            p.SpritePart(map, source, inner);
            p.PopClip();
        });

        /// <summary>The garden's beds in a wooden rim.</summary>
        private static void Plot(IPainter p, Box box, out Box inner)
        {
            Box frame = box.Inset(0.02f * box.Width);
            float r = 0.09f * box.Width;
            p.FillRound(frame.Offset(0f, 0.015f * box.Height), r, C.WoodDark);
            p.FillRound(frame, r, C.WoodMid);
            p.FillRound(frame.Inset(0.012f * box.Width), r - (0.01f * box.Width), C.WoodLight);
            p.FillRound(frame.Inset(0.035f * box.Width), r - (0.03f * box.Width), C.WoodDark);
            inner = frame.Inset(0.045f * box.Width);
        }

        /// <summary>The prize: the game's chest in the middle, coins and boosters heaped round it, in a soft light.</summary>
        private static void Treasures(IPainter p, Box box, Action<Box> chest)
        {
            Glow(p, box);
            Kit.BoosterIcon(p, BloomPassPlan.Shuffle, Around(box, 0.13f, 0.33f, 0.48f));
            Kit.BoosterIcon(p, BloomPassPlan.BloomBurst, Around(box, 0.87f, 0.33f, 0.50f));
            chest(Around(box, 0.5f, 0.47f, 0.94f));
            Fit(p, "shop-coins-3", Around(box, 0.15f, 0.74f, 0.54f));
            Fit(p, "shop-coins-2", Around(box, 0.86f, 0.77f, 0.48f));
        }

        /// <summary>The three places' chests, the first in the middle and before the others, each with its medal.</summary>
        private static void Podium(IPainter p, Box box, string first, string second, string third)
        {
            Glow(p, box);
            Fit(p, second, Around(box, 0.18f, 0.60f, 0.66f));
            Fit(p, third, Around(box, 0.82f, 0.62f, 0.62f));
            Fit(p, first, Around(box, 0.5f, 0.46f, 0.92f));
        }

        private static void Glow(IPainter p, Box box) =>
            p.SpritePart(ChestOpeningView.Fx, ChestOpeningSheet.Glow, Box.FromCenter(box.CenterX, box.CenterY, 1.32f * box.Width, Math.Max(1.32f * box.Height, 0.9f * box.Width)));

        /// <summary>The dots of a way something has come.</summary>
        private static void Dots(IPainter p, Box box, params (float X, float Y)[] dots)
        {
            for (int i = 0; i < dots.Length; i++)
            {
                p.FillCircle(box.Left + (dots[i].X * box.Width), box.Top + (dots[i].Y * box.Height), (0.014f + (0.005f * i)) * box.Width, C.TextOnColor.WithAlpha(0.45f + (0.2f * i)));
            }
        }

        private static void Letters(IPainter p, string text, float x, float y, float size, float room) => ChestOpeningView.Letters(p, text, x, y, size, room, ChestOpening.CountLook);

        /// <summary>A square of a picture: its middle and its side, shares of the picture's width and height.</summary>
        private static Box Part(Box box, float x, float y, float side) =>
            Box.FromCenter(box.Left + (x * box.Width), box.Top + (y * box.Height), side * box.Width, side * box.Width);

        /// <summary>The same of a wide picture, its side a share of the height.</summary>
        private static Box Around(Box box, float x, float y, float side) =>
            Box.FromCenter(box.Left + (x * box.Width), box.Top + (y * box.Height), side * box.Height * 1.2f, side * box.Height);

        /// <summary>A Decor picture fitted in <paramref name="box"/> with its proportions.</summary>
        internal static void Fit(IPainter p, string picture, Box box)
        {
            string name = Decor(picture);
            if (p.SpriteSize(name) is (int Width, int Height) size && size.Width > 0)
            {
                float k = Math.Min(box.Width / size.Width, box.Height / size.Height);
                p.Sprite(name, Box.FromCenter(box.CenterX, box.CenterY, size.Width * k, size.Height * k));
            }
        }

        private static void Turned(IPainter p, float degrees, Box box, Action<Box> draw)
        {
            p.PushRotate(degrees, box.CenterX, box.CenterY);
            draw(box);
            p.PopTransform();
        }

        /// <summary>The cubes of the won board (material numbers): leaf, water, sun and berry.</summary>
        private static readonly int[] s_cubes = { 2, 0, 0, 2, 0, 7, 7, 11, 11 };

        /// <summary>The dug beds of the garden's picture: an L.</summary>
        private static readonly int[] s_dug = { 1, 4, 7, 8 };

        private static readonly NectarMark[] s_marks = { NectarMark.Right, NectarMark.Elsewhere, NectarMark.Absent };

        private static readonly NectarIngredient[] s_mixed = { NectarIngredient.Hibiscus, NectarIngredient.Lemon, NectarIngredient.Mint };

        private static readonly (float X, float Y)[] s_cross = { (0f, -1f), (1f, 0f), (0f, 1f), (-1f, 0f) };

        private static readonly (float X, float Y, float W)[] s_platforms = { (0.84f, 0.50f, 0.34f), (0.62f, 0.68f, 0.40f), (0.26f, 0.86f, 0.50f) };
    }
}
