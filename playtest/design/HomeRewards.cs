using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The rewards of the last win, handed out on Home (the owner's word and video of 2026-12-18): the level it was won on, the
    /// level Play goes to now, and the tokens each mini-game got (already credited; <see cref="MiniGameTokens"/>). Its clock
    /// starts once Home is fully shown after the win (<see cref="StartAt"/>).
    /// </summary>
    public sealed class HomeReward
    {
        public HomeReward(int fromLevel, int toLevel, int tokens, IReadOnlyList<MiniGameToken> games, IReadOnlyList<int>? amounts = null)
        {
            FromLevel = fromLevel;
            ToLevel = toLevel;
            Tokens = tokens;
            Games = games;
            Amounts = amounts;
        }

        public int FromLevel { get; }
        public int ToLevel { get; }

        /// <summary>The tokens each of <see cref="Games"/> got.</summary>
        public int Tokens { get; }

        public IReadOnlyList<MiniGameToken> Games { get; }

        /// <summary>What each of <see cref="Games"/> got, as credited (the pass' hearts three a token, the race's snails times its multiplier), or null.</summary>
        public IReadOnlyList<int>? Amounts { get; }

        /// <summary>What game <paramref name="index"/> got: as credited, else <see cref="MiniGameTokens.Amount"/>.</summary>
        public int AmountOf(int index) => Amounts != null && index < Amounts.Count ? Amounts[index] : MiniGameTokens.Amount(Games[index], Tokens);

        /// <summary>When the hand-out starts on the app's clock (Home fully shown), or below 0 while it waits for Home.</summary>
        public float StartAt { get; set; } = -1f;

        /// <summary>How long it lasts (<see cref="HomeRewardFlight.Duration"/>).</summary>
        public float Duration => HomeRewardFlight.Duration(Games.Count);
    }

    /// <summary>
    /// The playtest's drawing of a win's rewards on Home (the kit's <see cref="HomeRewardFlight"/> times them): Play's level
    /// turning with a burst, the bar's token flying into the bar's picture (the bar filling once it lands), each mini-game's
    /// tokens flying into its bubble, the bubble popping in a burst and a "+k" pill beside it.
    /// </summary>
    public static class HomeRewards
    {
        /// <summary>The asset slot of the hand-out's fliers, bursts and pills.</summary>
        public const string Slot = "ui.home.reward";

        /// <summary>The Home bubble a mini-game's tokens fly into.</summary>
        public static string BubbleKey(MiniGameToken token) => token switch
        {
            MiniGameToken.Acorn => "minigame:slingshot",
            MiniGameToken.Shovel => "minigame:garden",
            MiniGameToken.Nectar => "minigame:nectar",
            MiniGameToken.Leaf => "minigame:ladybug",
            MiniGameToken.Basket => "minigame:lucky",
            MiniGameToken.Heart => "minigame:rooftop",
            MiniGameToken.Net => "minigame:butterfly",
            MiniGameToken.Can => "minigame:flowerpop",
            MiniGameToken.Die => "minigame:treasure",
            MiniGameToken.PassHeart => BloomPassScreen.BubbleKey,
            MiniGameToken.Snail => GardenRaceScreen.BubbleKey,
            MiniGameToken.EarthShovel => EarthDayScreen.BubbleKey,
            MiniGameToken.Balloon => BalloonBattleScreen.BubbleKey,
            _ => "minigame:droplet",
        };

        /// <summary>Gives a mini-game its tokens (the playtest's in-memory games); returns what it got (the race's snails with its multiplier, none once it is over).</summary>
        public static int Credit(DesignApp app, MiniGameToken token, int count)
        {
            if (token == MiniGameToken.Snail)
            {
                return app.Race.Win(count, app.LocalNow);
            }

            if (token == MiniGameToken.Balloon)
            {
                return app.Balloon.Race.Win(count, app.LocalNow);
            }

            switch (token)
            {
                case MiniGameToken.Acorn:
                    app.SlingshotPhysics.Game.AddAcorns(count);
                    break;
                case MiniGameToken.Shovel:
                    app.Garden.Game.AddShovels(count);
                    break;
                case MiniGameToken.Nectar:
                    app.Nectar.Game.AddDrops(count);
                    break;
                case MiniGameToken.Leaf:
                    app.Ladybug.Game.AddLeaves(count);
                    break;
                case MiniGameToken.Basket:
                    app.Lucky.Game.AddBaskets(count);
                    break;
                case MiniGameToken.Heart:
                    app.Rooftop.AddCurrency(count);
                    break;
                case MiniGameToken.Net:
                    app.Butterfly.Game.AddNets(count);
                    break;
                case MiniGameToken.Can:
                    app.FlowerPop.AddCans(count);
                    break;
                case MiniGameToken.Die:
                    app.Treasure.AddDice(count);
                    break;
                case MiniGameToken.PassHeart:
                    app.Pass.AddHearts(count);
                    break;
                case MiniGameToken.EarthShovel:
                    app.EarthDay.AddCurrency(count);
                    break;
                default:
                    app.Droplet.Game.AddDrops(count);
                    break;
            }

            return count;
        }

        /// <summary>The hand-out's time now on the app's clock, or null when none plays (none pending, not started, or over).</summary>
        public static float? Time(DesignApp app)
        {
            HomeReward? reward = app.HomeReward;
            if (reward == null || reward.StartAt < 0f)
            {
                return null;
            }

            float t = app.Now - reward.StartAt;
            return t >= 0f && t < reward.Duration ? t : (float?)null;
        }

        /// <summary>The level Play shows: the won one until the burst, then the next.</summary>
        public static int ShownLevel(DesignApp app, int level)
        {
            HomeReward? reward = app.HomeReward;
            if (reward == null || reward.ToLevel != level)
            {
                return level;
            }

            if (reward.StartAt < 0f)
            {
                return reward.FromLevel;
            }

            return app.Now - reward.StartAt < HomeRewardFlight.LevelBurstAt ? reward.FromLevel : level;
        }

        /// <summary>Play's scale now (its pop at the level's turn).</summary>
        public static float PlayScale(DesignApp app) => Time(app) is float t ? HomeRewardFlight.LevelPop(t) : 1f;

        /// <summary>How long Home's bar waits before its fill runs: until the bar's token lands, else <paramref name="normal"/>.</summary>
        public static float BarDelay(DesignApp app, float normal)
        {
            HomeReward? reward = app.HomeReward;
            if (reward == null)
            {
                return normal;
            }

            float landAt = (reward.StartAt < 0f ? app.Now + LotusIris.TransitionSeconds : reward.StartAt) + HomeRewardFlight.BarLandAt;
            return Math.Max(normal, landAt - app.Now);
        }

        /// <summary>A bubble's scale now (its pop when its tokens land).</summary>
        public static float BubbleScale(DesignApp app, string key)
        {
            if (!(Time(app) is float t) || app.HomeReward is not HomeReward reward)
            {
                return 1f;
            }

            for (int i = 0; i < reward.Games.Count; i++)
            {
                if (BubbleKey(reward.Games[i]) == key)
                {
                    return HomeRewardFlight.BubblePop(t - HomeRewardFlight.LandAt(i, reward.Games.Count));
                }
            }

            return 1f;
        }

        /// <summary>Play's burst at the level's turn.</summary>
        public static void PlayBurst(IPainter p, DesignApp app, Box play)
        {
            if (Time(app) is float t)
            {
                Burst(p, play.CenterX, play.CenterY, play.Width * 0.62f, play.Height * 0.55f, t - HomeRewardFlight.LevelBurstAt, 12);
            }
        }

        /// <summary>
        /// The fliers over Home: the bar's token from over Play into the bar's picture <paramref name="barIcon"/>, and each
        /// mini-game's tokens from over Play into its bubble (<paramref name="bubbleOf"/>, empty when Home does not show it: its
        /// tokens are credited all the same), the bubbles' bursts and "+k" pills.
        /// </summary>
        public static void Draw(IPainter p, DesignApp app, Box play, Box barIcon, Box safe, Func<string, Box> bubbleOf)
        {
            if (!(Time(app) is float t) || app.HomeReward is not HomeReward reward)
            {
                return;
            }

            p.Mark(Slot);
            float unit = safe.Width, size = unit * 0.13f;
            (float X, float Y) from = (play.CenterX, play.Top);

            // The bar's token, "+1".
            if (HomeRewardFlight.BarToken(t, from, (barIcon.CenterX, barIcon.CenterY), unit * 0.12f) is FlightPose bar)
            {
                Flier(p, bar, size * 0.95f, box => Kit.BoosterIcon(p, HomeBubbles.ProgressLeftIcon, box), "+1");
            }

            Burst(p, barIcon.CenterX, barIcon.CenterY, barIcon.Width * 0.9f, barIcon.Height * 0.9f, t - HomeRewardFlight.BarLandAt, 8);

            // The mini-games' tokens and their bubbles.
            int n = reward.Games.Count;
            for (int i = 0; i < n; i++)
            {
                MiniGameToken token = reward.Games[i];
                Box bubble = bubbleOf(BubbleKey(token));
                if (bubble.Width <= 0f)
                {
                    continue;
                }

                (float X, float Y) hover = HomeRewardFlight.FanPlace(i, n, from, unit);
                (float X, float Y) to = (bubble.CenterX, bubble.Top + (bubble.Height * 0.38f));
                string label = "+" + reward.AmountOf(i);
                if (HomeRewardFlight.Token(i, n, t, from, hover, to) is FlightPose pose)
                {
                    Flier(p, pose, size, box => TokenArt(p, token, box), label);
                }

                float age = t - HomeRewardFlight.LandAt(i, n);
                Burst(p, to.X, to.Y, bubble.Width * 0.62f, bubble.Width * 0.62f, age, 10, i * 0.07f);
                float alpha = HomeRewardFlight.PillAlpha(age);
                if (alpha > 0f)
                {
                    Pill(p, bubble, label, alpha, left: bubble.CenterX > safe.CenterX);
                }
            }
        }

        /// <summary>A mini-game's token: the acorn, the owner's shovel, the nectar bottle, the owner's drop, the owner's leaf, the basket, the heart.</summary>
        public static void TokenArt(IPainter p, MiniGameToken token, Box box)
        {
            switch (token)
            {
                case MiniGameToken.Acorn:
                    SlingshotScreen.Acorn(p, box);
                    break;
                case MiniGameToken.Shovel:
                    Picture(p, PainterBase.DecorPrefix + OwnerPictures.GardenShovel, box, C.WoodMid);
                    break;
                case MiniGameToken.Nectar:
                    Picture(p, BloomNectarScreen.Bottle, box, C.NectarGlow);
                    break;
                case MiniGameToken.Leaf:
                    LadybugMatchScreen.LeafIcon(p, box);
                    break;
                case MiniGameToken.Basket:
                    LuckyMushroomsScreen.TicketIcon(p, box);
                    break;
                case MiniGameToken.Heart:
                    RooftopRomanceScreen.Heart(p, box.Inset(box.Width * 0.08f, box.Height * 0.1f));
                    break;
                case MiniGameToken.Net:
                    Picture(p, ButterflyCatchScreen.Ui("stock"), box, C.ButterflyNetGlow);
                    break;
                case MiniGameToken.Can:
                    Picture(p, FlowerPopScreen.Art("can"), box, C.FlowerPopFoam);
                    break;
                case MiniGameToken.Die:
                    Picture(p, TreasureTrailScreen.Die, box, C.TreasureDie);
                    break;
                case MiniGameToken.PassHeart:
                    RooftopRomanceScreen.Heart(p, box.Inset(box.Width * 0.08f, box.Height * 0.1f));
                    break;
                case MiniGameToken.Snail:
                    Picture(p, GardenRaceScreen.Snail, box, C.MedalGold);
                    break;
                case MiniGameToken.EarthShovel:
                    EarthDayScreen.Shovel(p, box);
                    break;
                case MiniGameToken.Balloon:
                    Picture(p, BalloonBattleScreen.PlayerBalloon, box, C.BalloonBattleYou);
                    break;
                default:
                    Picture(p, PainterBase.DecorPrefix + OwnerPictures.DropletDrop, box, C.ProgressBlue);
                    break;
            }
        }

        private static void Picture(IPainter p, string sprite, Box box, Rgba standIn)
        {
            if (p.SpriteSize(sprite) is (int w, int h) && w > 0 && h > 0)
            {
                float k = Math.Min(box.Width / w, box.Height / h);
                p.Sprite(sprite, Box.FromCenter(box.CenterX, box.CenterY, w * k, h * k));
            }
            else
            {
                p.FillCircle(box.CenterX, box.CenterY, box.Width * 0.38f, standIn);
            }
        }

        private static void Flier(IPainter p, FlightPose pose, float size, Action<Box> art, string label)
        {
            Box box = Box.FromCenter(pose.X, pose.Y, size, size);
            p.PushAlpha(pose.Alpha);
            p.PushTransform(0f, 0f, pose.Scale, pose.X, pose.Y);
            art(box);
            if (pose.LabelAlpha > 0f)
            {
                p.PushAlpha(pose.LabelAlpha);
                Label(p, new Box(box.Left - (size * 0.3f), box.Bottom - (size * 0.12f), box.Right + (size * 0.3f), box.Bottom + (size * 0.42f)), label);
                p.PopAlpha();
            }

            p.PopTransform();
            p.PopAlpha();
        }

        /// <summary>White letters in a dark purple outline, as the bubbles' labels on the right.</summary>
        private static void Label(IPainter p, Box box, string text)
        {
            p.Mark("font.shop");
            var look = new TextLook(C.TextOnColor, C.CreamFace, C.BubblePurple.Darken(0.6f), 0.08f, 0.03f, 0.15f);
            float scale = box.Height * 0.98f / p.U(NavigationSkin.Title.Size);
            p.Text(text, box.CenterX, box.CenterY, NavigationSkin.Title, look.FillTop, box.Width * 1.6f, scale, look);
        }

        /// <summary>The "+k" pill beside a bubble: on the bubble's inner side (the right of a left bubble, the left of a right one).</summary>
        private static void Pill(IPainter p, Box bubble, string text, float alpha, bool left)
        {
            float h = bubble.Width * 0.26f, w = h * 1.9f;
            float y = bubble.Top + (bubble.Height * 0.2f);
            Box box = left
                ? new Box(bubble.Left - (w * 0.55f), y, bubble.Left + (w * 0.45f), y + h)
                : new Box(bubble.Right - (w * 0.45f), y, bubble.Right + (w * 0.55f), y + h);
            p.PushAlpha(alpha);
            Box content = Kit.Skin(p, SkinSlices.PillPurple, box);
            Label(p, content, text);
            p.PopAlpha();
        }

        /// <summary>A burst of the profile frames' four-pointed sparkles round (cx, cy), <paramref name="age"/> s after it went off.</summary>
        private static void Burst(IPainter p, float cx, float cy, float rx, float ry, float age, int count, float turn = 0f)
        {
            foreach (BurstSparkle s in HomeRewardFlight.Burst(age, count, turn))
            {
                float side = Math.Min(rx, ry) * 0.42f * s.Scale;
                if (side <= 0.5f)
                {
                    continue;
                }

                Box star = Box.FromCenter(cx + (s.Dx * rx), cy + (s.Dy * ry), side, side * 1.3f);
                p.PushAlpha(s.Alpha);
                p.Picture("frame.sparkle", star, (w, h) => ProfileFrameMotion.Star(w, h));
                p.PopAlpha();
            }
        }
    }
}
