using System;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>A glade as it stood when the player went on: drawn under the closing walls (<see cref="LuckyMushroomsSession"/>).</summary>
    public sealed class LuckyGladeView
    {
        public LuckyGladeView(LuckyMushroomsGame game)
        {
            Number = game.Number;
            Finds = game.Finds.ToArray();
            Opened = game.Opened.ToArray();
            State = game.State;
            SnailAt = game.SnailAt;
            Outcome = game.Outcome;
        }

        public int Number { get; }

        public LuckyFind[] Finds { get; }

        public bool[] Opened { get; }

        public LuckyState State { get; }

        public int SnailAt { get; }

        public int Outcome { get; }
    }

    /// <summary>
    /// Lucky Mushrooms' game in the app's memory (<see cref="LuckyMushroomsGame"/>) with what its page needs beside it: when each
    /// mushroom opened, the snail came out, the basket was saved (and the saved coins before it), the button was nudged, a tap
    /// found no basket, and the passage to the next glade with the glade left behind. Leaving the page keeps all of it (the
    /// addendum: the hidden finds, the open mushrooms and the basket stay when the player leaves mid-glade).
    /// </summary>
    public sealed class LuckyMushroomsSession
    {
        private float[] _pickedAt = Array.Empty<float>();

        public LuckyMushroomsSession()
        {
            Fresh();
        }

        public LuckyMushroomsGame Game { get; private set; } = new LuckyMushroomsGame();

        public float LostAt { get; private set; } = -1f;

        public float SavedAt { get; private set; } = -1f;

        public int SavedBefore { get; private set; }

        public float NudgeAt { get; private set; } = -1f;

        public float EmptyAt { get; set; } = -1f;

        public float PassageAt { get; private set; } = -1f;

        /// <summary>The glade left behind, drawn until the walls close over it.</summary>
        public LuckyGladeView? PassageFrom { get; private set; }

        /// <summary>When mushroom <paramref name="i"/> was opened (−∞ never).</summary>
        public float PickedAt(int i) => i < _pickedAt.Length ? _pickedAt[i] : float.NegativeInfinity;

        /// <summary>The passage's time at <paramref name="now"/>, or −1 when none plays.</summary>
        public float Passage(float now)
        {
            if (PassageAt < 0f)
            {
                return -1f;
            }

            float t = now - PassageAt;
            return t < LuckyMushroomsLook.PassageSeconds ? t : -1f;
        }

        /// <summary>Whether taps wait: the walls are over the page.</summary>
        public bool Busy(float now) => Passage(now) >= 0f;

        /// <summary>A tap on mushroom <paramref name="i"/>: before the basket the button is nudged, else the mushroom opens.</summary>
        public LuckyPick Tap(int i, float now)
        {
            if (Game.State == LuckyState.Ready)
            {
                NudgeAt = now;
                return LuckyPick.Refused;
            }

            int before = Game.SavedCoins;
            LuckyPick pick = Game.Pick(i);
            if (pick == LuckyPick.Refused)
            {
                return pick;
            }

            _pickedAt[i] = now;
            if (pick == LuckyPick.Snail)
            {
                LostAt = now;
            }
            else if (pick == LuckyPick.Cleared)
            {
                SavedBefore = before;
                SavedAt = now + LuckyMushroomsLook.LiftSeconds;
            }

            return pick;
        }

        /// <summary>The button: open the glade with a basket, take the basket, or go on to the next glade.</summary>
        public void Action(float now)
        {
            switch (Game.State)
            {
                case LuckyState.Ready:
                    if (!Game.Open())
                    {
                        EmptyAt = now;
                    }

                    break;
                case LuckyState.Open:
                    int before = Game.SavedCoins;
                    if (Game.Take())
                    {
                        SavedBefore = before;
                        SavedAt = now;
                    }

                    break;
                default:
                    PassageFrom = new LuckyGladeView(Game);
                    Game.Next();
                    PassageAt = now;
                    LostAt = -1f;
                    SavedAt = -1f;
                    NudgeAt = -1f;
                    Fresh();
                    break;
            }
        }

        /// <summary>Starts over (the prototype's).</summary>
        public void Restart()
        {
            Game = new LuckyMushroomsGame();
            LostAt = SavedAt = NudgeAt = EmptyAt = PassageAt = -1f;
            PassageFrom = null;
            Fresh();
        }

        private void Fresh()
        {
            _pickedAt = new float[Game.Finds.Count];
            for (int i = 0; i < _pickedAt.Length; i++)
            {
                _pickedAt[i] = float.NegativeInfinity;
            }
        }
    }

    /// <summary>
    /// Lucky Mushrooms' page (the owner's pictures and preview of 2026-12-18; the plan's addendum 02 §3, game 09): the owner's
    /// cave behind it; the header (the blue info button opening the explainer, the owner's logo, the red round close); the saved
    /// coins (and booster charges) and the baskets left on two dark pills; "Glade N" and the snails among the closed mushrooms on
    /// the purple pill; before the glade's basket its possible finds; the mushrooms on their mossy stones; the owner's long basket
    /// with Twig's head over it (calm, laughing once saved, sad once lost) and the plate of what it holds; and the button: Open
    /// the glade for a basket, Pick a mushroom, Take N, Next glade. A tap on a mushroom lifts it off its find; a snail shakes the
    /// basket and loses it; Take (or the last safe mushroom) sends the coins flying into the saved coins. Next glade closes the
    /// owner's rock walls over the page with the next glade's sign and opens them on it. Rewards are shown, not credited.
    /// </summary>
    public static class LuckyMushroomsScreen
    {
        /// <summary>The owner's pictures by the painter's names (the Decor folder).</summary>
        public static readonly string Background = PainterBase.DecorPrefix + OwnerPictures.LuckyBackgroundFile;

        public static readonly string WallLeft = PainterBase.DecorPrefix + OwnerPictures.LuckyWallLeftFile;

        public static readonly string WallRight = PainterBase.DecorPrefix + OwnerPictures.LuckyWallRightFile;

        public static readonly string Logo = PainterBase.DecorPrefix + OwnerPictures.LuckyLogo;

        public static readonly string Base = PainterBase.DecorPrefix + OwnerPictures.LuckyBase;

        public static readonly string Mushroom = PainterBase.DecorPrefix + OwnerPictures.LuckyMushroom;

        public static readonly string Coins = PainterBase.DecorPrefix + OwnerPictures.LuckyCoins;

        public static readonly string Coin = PainterBase.DecorPrefix + OwnerPictures.LuckyCoin;

        public static readonly string Snail = PainterBase.DecorPrefix + OwnerPictures.LuckySnail;

        public static readonly string Crystals = PainterBase.DecorPrefix + OwnerPictures.LuckyCrystals;

        public static readonly string Basket = PainterBase.DecorPrefix + OwnerPictures.LuckyBasket;

        public static readonly string Ticket = PainterBase.DecorPrefix + OwnerPictures.LuckyTicket;

        public static readonly string Plate = PainterBase.DecorPrefix + OwnerPictures.LuckyPlate;

        public static readonly string TwigIdle = PainterBase.DecorPrefix + OwnerPictures.LuckyTwigIdle;

        public static readonly string TwigJoy = PainterBase.DecorPrefix + OwnerPictures.LuckyTwigJoy;

        public static readonly string TwigSad = PainterBase.DecorPrefix + OwnerPictures.LuckyTwigSad;

        /// <summary>The page's regions for the glade on.</summary>
        public static LuckyRegions Regions(IPainter p, LuckyGlade glade) =>
            LuckyMushroomsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f), glade.Columns, glade.Rows);

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            LuckyMushroomsSession s = app.Lucky;
            LuckyMushroomsGame game = s.Game;
            float now = app.Now;
            p.Mark("ui.minigame.lucky");
            var screen = new Box(0f, 0f, p.Width, p.Height);
            p.Hit(screen, () => { });
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            float t = s.Passage(now);
            // The glade left behind shows until the walls are closed over it.
            LuckyGladeView? old = t >= 0f && t < LuckyMushroomsLook.ClosedAt ? s.PassageFrom : null;
            LuckyGlade glade = old != null ? LuckyGlades.Of(old.Number) : game.Glade;
            LuckyRegions r = Regions(p, glade);

            Backdrop(p, screen);
            Header(p, app, r);
            SavedPill(p, r, s, now);
            BasketsPill(p, app, r, s, now);
            Letters(p, r.Title, PlaytestText.F("minigame.lucky.glade", (old?.Number ?? game.Number) + 1), r.Title.Height * 0.74f);
            RiskPill(p, r, old, game);
            if (old == null && game.State == LuckyState.Ready)
            {
                FindsRow(p, r.Finds, game.Glade);
            }

            if (old != null)
            {
                Board(p, r, old.Finds, old.Opened, old.State, i => float.NegativeInfinity);
            }
            else
            {
                Board(p, r, game.Finds.ToArray(), game.Opened.ToArray(), game.State, s.PickedAt);
                if (game.State == LuckyState.Open && !s.Busy(now))
                {
                    p.Hit(r.Board.Inset(-r.Gap), () => Tap(app, r, p.TapPoint.X, p.TapPoint.Y));
                }
                else if (game.State == LuckyState.Ready && !s.Busy(now))
                {
                    p.Hit(r.Board.Inset(-r.Gap), () => s.Tap(0, app.Now));
                }
            }

            BasketArea(p, r, s, old, now);
            ActionButton(p, app, r, s, now);
            if (old == null && game.State == LuckyState.Ready && game.Baskets <= 0)
            {
                var line = new Box(safe.Left, r.Action.Top - p.U(70f), safe.Right, r.Action.Top - p.U(12f));
                Letters(p, line, PlaytestText.T("minigame.lucky.empty"), p.U(40f));
            }

            Flight(p, r, s, now);
            if (t >= 0f)
            {
                Walls(p, safe, s, t);
            }
        }

        /// <summary>The owner's cave behind the page, covering it (a drawn teal glow while it is missing).</summary>
        private static void Backdrop(IPainter p, Box screen)
        {
            p.Mark("ui.minigame.lucky.ground");
            if (p.SpriteSize(Background) is (int Width, int Height) size && size.Width > 0 && size.Height > 0)
            {
                float scale = Math.Max(screen.Width / size.Width, screen.Height / size.Height);
                p.Sprite(Background, Box.FromCenter(screen.CenterX, screen.CenterY, size.Width * scale, size.Height * scale));
                return;
            }

            p.FillRoundGradient(screen, 0f, C.ProgressBlueDeep, C.BubblePurple.Darken(0.4f));
        }

        /// <summary>The header: the blue info button (the explainer), the owner's logo, the red round close.</summary>
        private static void Header(IPainter p, DesignApp app, LuckyRegions r)
        {
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, app.DrawingCovered ? (Action?)null : () => app.OpenExplainer(pp => Guide(pp, app)));
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", app.CardClose);
            DrawLogo(p, r.Logo);
        }

        private static void DrawLogo(IPainter p, Box box)
        {
            if (p.HasSprite(Logo))
            {
                p.Mark("ui.minigame.lucky.logo");
                p.Sprite(Logo, box);
                return;
            }

            Kit.WoodSign(p, Box.FromCenter(box.CenterX, box.CenterY, box.Width, box.Height * 0.62f), PlaytestText.T("minigame.lucky.title"), DesignTokens.Type.Title, SignDecor.Ivy);
        }

        /// <summary>White Lilita One letters in a dark outline (the mini-games' captions).</summary>
        private static void Letters(IPainter p, Box line, string text, float height)
        {
            p.Mark("font.shop");
            p.Text(text, line.CenterX, line.CenterY, NavigationSkin.Balance, C.TextOnColor, line.Width * 0.94f, height / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
        }

        /// <summary>A dark pill (Home's coins pill) with an icon over its left end and a count; returns the icon's box.</summary>
        private static Box Pill(IPainter p, Box pill, string slot, string text, Action<IPainter, Box> icon)
        {
            p.Mark(slot);
            p.Picture("ui.minigame.lucky.pill", pill, (w, h) => UiRaster.HeaderPill(w, h, C.HeaderPill));
            float h = pill.Height;
            Box iconBox = Box.FromCenter(pill.Left + (h * 0.18f), pill.CenterY, h * 1.3f, h * 1.3f);
            icon(p, iconBox);
            p.Mark("font.shop");
            var look = new TextLook(C.TextOnColor, C.CreamFace, C.HeaderPill.Darken(0.55f), 0.06f, 0.02f, 0.12f);
            var amount = new Box(iconBox.Right + (h * 0.15f), pill.Top, pill.Right - (h * 0.3f), pill.Bottom);
            p.TextLeft(text, amount.Left, amount.CenterY, NavigationSkin.Balance, look.FillTop, amount.Width, h * 0.58f / p.U(NavigationSkin.Balance.Size), look);
            return iconBox;
        }

        /// <summary>The saved coins (running up as the flying coins land) and, once any is saved, the booster charges.</summary>
        private static void SavedPill(IPainter p, LuckyRegions r, LuckyMushroomsSession s, float now)
        {
            LuckyMushroomsGame game = s.Game;
            int shown = s.SavedAt >= 0f ? LuckyMushroomsLook.Shown(s.SavedBefore, game.SavedCoins, now - s.SavedAt) : game.SavedCoins;
            string text = NumberText.Group(shown);
            if (game.SavedBoosters > 0)
            {
                text += "   " + PlaytestText.F("offer.times", game.SavedBoosters);
            }

            Box icon = Pill(p, r.Saved, "ui.minigame.lucky.saved", text, CoinIcon);
            if (game.SavedBoosters > 0)
            {
                float h = r.Saved.Height * 0.8f;
                Kit.BoosterIcon(p, "shuffle", Box.FromCenter(r.Saved.Right - (r.Saved.Height * 1.25f), r.Saved.CenterY, h, h));
            }

            _ = icon;
        }

        /// <summary>The baskets left; with none, the green "+" over its icon gives ten (the prototype's test).</summary>
        private static void BasketsPill(IPainter p, DesignApp app, LuckyRegions r, LuckyMushroomsSession s, float now)
        {
            LuckyMushroomsGame game = s.Game;
            Box pill = r.Baskets;
            if (s.EmptyAt >= 0f && now - s.EmptyAt < 0.4f)
            {
                float k = (now - s.EmptyAt) / 0.4f;
                pill = pill.Offset((float)Math.Sin(k * Math.PI * 6) * (1f - k) * pill.Width * 0.05f, 0f);
            }

            Box icon = Pill(p, pill, "ui.minigame.lucky.ticket", NumberText.Group(game.Baskets), TicketIcon);
            if (game.Baskets <= 0)
            {
                Box plus = Box.FromCenter(icon.Right - (icon.Width * 0.12f), icon.Bottom - (icon.Height * 0.12f), icon.Width * 0.46f, icon.Width * 0.46f);
                if (p.HasSprite(GameNavigationDesign.Plus))
                {
                    p.Sprite(GameNavigationDesign.Plus, plus);
                }
                else
                {
                    p.FillCircle(plus.CenterX, plus.CenterY, plus.Width / 2f, C.ButtonPrimary);
                }

                p.Hit(Kit.Touch(p, pill), () =>
                {
                    s.Game.AddBaskets(LuckyMushroomsGame.TestBaskets);
                    app.Sound.Play(SoundCue.Click);
                });
            }
        }

        /// <summary>The snails among the closed mushrooms ("1 in 9") on the purple pill; "Snail!" once lost, "Saved" once taken.</summary>
        private static void RiskPill(IPainter p, LuckyRegions r, LuckyGladeView? old, LuckyMushroomsGame game)
        {
            p.Mark("ui.minigame.lucky.risk");
            LuckyState state = old?.State ?? game.State;
            string text = state switch
            {
                LuckyState.Lost => PlaytestText.T("minigame.lucky.snail"),
                LuckyState.Saved => PlaytestText.T("minigame.lucky.safe"),
                _ => PlaytestText.F("minigame.lucky.risk", game.SnailsLeft, game.Closed),
            };
            Box pill = r.Risk;
            Box textBox = Kit.HasSkin(p, SkinSlices.PillPurple) ? Kit.Skin(p, SkinSlices.PillPurple, pill) : pill;
            if (!Kit.HasSkin(p, SkinSlices.PillPurple))
            {
                p.FillRound(pill, pill.Height / 2f, C.BubblePurple);
            }

            float h = pill.Height;
            Box icon = Box.FromCenter(pill.Left + (h * 0.55f), pill.CenterY - (h * 0.04f), h * 0.95f, h * 0.95f);
            SnailIcon(p, icon);
            var line = new Box(icon.Right, textBox.Top, pill.Right - (h * 0.35f), textBox.Bottom);
            Letters(p, line, text, h * 0.5f);
        }

        /// <summary>Before its basket, the glade's possible finds: coins, its boosters and its crystals' factors.</summary>
        private static void FindsRow(IPainter p, Box row, LuckyGlade glade)
        {
            p.Mark("ui.minigame.lucky.finds");
            float h = row.Height, gap = h * 0.35f;
            int icons = 1 + (glade.Boosters.Count > 0 ? 1 : 0) + 1;
            string factors = string.Join(" ", glade.Multipliers.Select(m => PlaytestText.F("offer.times", m)));
            float textW = h * 0.42f * factors.Length;
            float total = (icons * h) + ((icons - 1) * gap) + (h * 0.15f) + textW;
            float x = row.CenterX - (total / 2f);
            Fit(p, Coins, new Box(x, row.Top, x + h, row.Bottom), C.MedalGold);
            x += h + gap;
            if (glade.Boosters.Count > 0)
            {
                Kit.BoosterIcon(p, glade.Boosters[0], new Box(x, row.Top, x + h, row.Bottom).Inset(h * 0.05f));
                x += h + gap;
            }

            Fit(p, Crystals, new Box(x, row.Top, x + h, row.Bottom), C.ProgressBlueTop);
            x += h + (h * 0.15f);
            Letters(p, new Box(x, row.Top, x + textW, row.Bottom), factors, h * 0.6f);
        }

        /// <summary>
        /// The mushrooms on their mossy stones: a closed one standing; an open one lifting off its find, which pops in (coins with
        /// their amount, a booster with "×1", crystals with their factor, the snail); once the glade is lost the rest fade.
        /// </summary>
        private static void Board(IPainter p, LuckyRegions r, LuckyFind[] finds, bool[] opened, LuckyState state, Func<int, float> pickedAt)
        {
            p.Mark("ui.minigame.lucky.mushroom");
            float now = p.Now;
            for (int i = 0; i < finds.Length; i++)
            {
                Box cell = LuckyMushroomsLook.Cell(r, i, finds.Length);
                Fit(p, Base, LuckyMushroomsLook.Stone(cell), C.ProgressBlueDeep);
                Box stand = LuckyMushroomsLook.Standing(cell);
                float since = opened[i] ? now - pickedAt(i) : -1f;
                if (opened[i])
                {
                    float pop = float.IsInfinity(since) ? 1f : LuckyMushroomsLook.Pop(since);
                    if (pop > 0f)
                    {
                        Find(p, Box.FromCenter(stand.CenterX, stand.CenterY, stand.Width * pop, stand.Height * pop), finds[i], pop);
                    }
                }

                if (!opened[i] || (!float.IsInfinity(since) && since < LuckyMushroomsLook.LiftSeconds))
                {
                    (float rise, float alpha, float scale) = opened[i] ? LuckyMushroomsLook.Lift(since) : (0f, 1f, 1f);
                    float fade = !opened[i] && state == LuckyState.Lost ? 0.55f : 1f;
                    p.PushAlpha(alpha * fade);
                    Fit(p, Mushroom, Box.FromCenter(stand.CenterX, stand.CenterY - (rise * cell.Height), stand.Width * scale, stand.Height * scale), C.BubbleRed);
                    p.PopAlpha();
                }
            }
        }

        /// <summary>A find standing on its stone, with its amount at its foot.</summary>
        private static void Find(IPainter p, Box box, LuckyFind find, float pop)
        {
            p.Mark("ui.minigame.lucky.find");
            switch (find.Kind)
            {
                case LuckyFindKind.Coins:
                    Fit(p, Coins, box.Inset(box.Width * 0.06f), C.MedalGold);
                    Count(p, box, PlaytestText.F("minigame.lucky.plus", find.Amount));
                    break;
                case LuckyFindKind.Booster:
                    Kit.BoosterIcon(p, find.Booster ?? "shuffle", box.Inset(box.Width * 0.12f));
                    Count(p, box, PlaytestText.F("offer.times", find.Amount));
                    break;
                case LuckyFindKind.Multiplier:
                    Fit(p, Crystals, box.Inset(box.Width * 0.04f), C.ProgressBlueTop);
                    Count(p, box, PlaytestText.F("offer.times", find.Amount));
                    break;
                default:
                    Fit(p, Snail, box, C.BubblePurple);
                    break;
            }
        }

        /// <summary>A find's amount over its foot: the game's counts, white Lilita One letters in a dark outline.</summary>
        private static void Count(IPainter p, Box box, string text)
        {
            p.Mark("font.shop");
            TextLook look = NavigationSkin.TitleLetters;
            float h = box.Height * 0.3f;
            p.Text(text, box.CenterX, box.Bottom - (box.Height * 0.08f), OfferLook.CountType, look.FillTop, box.Width * 1.3f, h / p.U(OfferLook.CountType.Size), look);
        }

        /// <summary>
        /// The owner's long basket with Twig's head over it (calm, laughing once saved, sad once lost), its coins and boosters in
        /// it, and the plate of what it holds: "In the basket · N", "Saved +N", "Lost N". It shakes when the snail comes out.
        /// </summary>
        private static void BasketArea(IPainter p, LuckyRegions r, LuckyMushroomsSession s, LuckyGladeView? old, float now)
        {
            LuckyMushroomsGame game = s.Game;
            LuckyState state = old?.State ?? game.State;
            p.Mark("ui.minigame.lucky.basket");
            float shake = s.LostAt >= 0f ? LuckyMushroomsLook.Shake(now - s.LostAt) * r.Basket.Width : 0f;
            Box basket = r.Basket.Offset(shake, 0f);
            Fit(p, Basket, basket, C.WoodLight);

            // What the basket holds: a stack of coins and its boosters at its middle.
            if (old == null && state == LuckyState.Open)
            {
                float h = basket.Height * 0.9f;
                float x = basket.Left + (basket.Width * 0.4f);
                if (game.BasketCoins > 0)
                {
                    Fit(p, Coins, Box.FromCenter(x, basket.Top + (h * 0.3f), h, h), C.MedalGold);
                    x += h * 0.8f;
                }

                foreach (string booster in game.BasketBoosters.Take(3))
                {
                    Kit.BoosterIcon(p, booster, Box.FromCenter(x, basket.Top + (h * 0.32f), h * 0.7f, h * 0.7f));
                    x += h * 0.6f;
                }
            }

            p.Mark("ui.minigame.lucky.twig");
            string twig = state == LuckyState.Saved ? TwigJoy : state == LuckyState.Lost ? TwigSad : TwigIdle;
            Fit(p, twig, r.Twig.Offset(shake, 0f), C.ButtonOrange);

            Fit(p, Plate, r.Plate, C.CreamFace);
            int outcome = old?.Outcome ?? game.Outcome;
            string text = state switch
            {
                LuckyState.Saved => PlaytestText.F("minigame.lucky.saved", outcome),
                LuckyState.Lost => PlaytestText.F("minigame.lucky.lost", outcome),
                _ => PlaytestText.F("minigame.lucky.in_basket", game.BasketCoins),
            };
            p.Mark("font.shop");
            p.Text(text, r.Plate.CenterX, r.Plate.CenterY, NavigationSkin.Balance, C.InkTitle, r.Plate.Width * 0.84f, r.Plate.Height * 0.36f / p.U(NavigationSkin.Balance.Size));
        }

        /// <summary>The button under the basket: Open the glade (a basket), Pick a mushroom (waiting), Take N, Next glade.</summary>
        private static void ActionButton(IPainter p, DesignApp app, LuckyRegions r, LuckyMushroomsSession s, float now)
        {
            LuckyMushroomsGame game = s.Game;
            float nudge = s.NudgeAt >= 0f && now - s.NudgeAt < 0.4f ? (float)Math.Sin((now - s.NudgeAt) / 0.4f * Math.PI * 6) * (1f - ((now - s.NudgeAt) / 0.4f)) : 0f;
            Box box = r.Action.Offset(nudge * r.Action.Width * 0.03f, 0f);
            Action go = () =>
            {
                s.Action(app.Now);
                app.Sound.Play(SoundCue.Click);
            };
            bool busy = s.Busy(now);
            switch (game.State)
            {
                case LuckyState.Ready:
                    Kit.PrimaryButton(p, box, PlaytestText.T("minigame.lucky.open"), busy || game.Baskets <= 0 ? null : go);
                    float h = box.Height * 0.78f;
                    TicketIcon(p, Box.FromCenter(box.Right - (box.Height * 0.6f), box.CenterY - (box.Height * 0.04f), h, h));
                    break;
                case LuckyState.Open:
                    string label = game.BasketCoins > 0 ? PlaytestText.F("minigame.lucky.take", game.BasketCoins)
                        : game.HasLoot ? PlaytestText.T("minigame.lucky.take_basket") : PlaytestText.T("minigame.lucky.pick");
                    Kit.PrimaryButton(p, box, label, busy || !game.HasLoot ? null : go);
                    break;
                default:
                    Kit.PrimaryButton(p, box, PlaytestText.T("minigame.lucky.next"), busy ? null : go);
                    break;
            }
        }

        /// <summary>The coins flying from the plate into the saved coins once the basket is taken.</summary>
        private static void Flight(IPainter p, LuckyRegions r, LuckyMushroomsSession s, float now)
        {
            if (s.SavedAt < 0f || now - s.SavedAt >= LuckyMushroomsLook.FlightTotal || s.Game.Outcome <= 0)
            {
                return;
            }

            p.Mark("ui.minigame.lucky.saved");
            Box target = Box.FromCenter(r.Saved.Left + (r.Saved.Height * 0.18f), r.Saved.CenterY, r.Saved.Height, r.Saved.Height);
            float size = r.Saved.Height * 1.1f;
            for (int k = 0; k < LuckyMushroomsLook.FlightCoins; k++)
            {
                if (LuckyMushroomsLook.Flight(k, now - s.SavedAt, r.Plate, target) is (float x, float y, float scale))
                {
                    CoinIcon(p, Box.FromCenter(x, y, size * scale, size * scale));
                }
            }
        }

        /// <summary>
        /// The passage to the next glade (the owner's preview): the owner's two rock walls close over the whole page from its
        /// sides; closed, they show the next glade's sign; they open on it. Taps wait under them.
        /// </summary>
        private static void Walls(IPainter p, Box safe, LuckyMushroomsSession s, float t)
        {
            float closed = LuckyMushroomsLook.Walls(t);
            if (closed > 0f)
            {
                p.Mark("ui.minigame.lucky.passage");
                p.Mark("ui.minigame.lucky.wall");
                var screen = new Box(0f, 0f, p.Width, p.Height);
                (Box left, Box right) = MiniGameDoors.Boxes(screen, closed);
                Door(p, WallLeft, left);
                Door(p, WallRight, right);
                p.Hit(screen, () => { });
            }

            (float alpha, float scale) = LuckyMushroomsLook.Sign(t);
            if (alpha > 0f)
            {
                SignCard(p, safe, s.Game, alpha, scale);
            }
        }

        private static void Door(IPainter p, string picture, Box box)
        {
            if (p.SpriteSize(picture) is (int Width, int Height) size && size.Width > 0 && size.Height > 0)
            {
                p.SpritePart(picture, new Box(0f, 0f, size.Width, size.Height), box);
                return;
            }

            p.FillRoundGradient(box, 0f, C.BubblePurple.Darken(0.2f), C.BubblePurple.Darken(0.5f));
        }

        /// <summary>
        /// The next glade's sign on the closed walls (the addendum: "the sign of the next glade with its mushrooms, snails and
        /// possible multiplier"): the owner's plate stretched by its middle, "Glade N", its mushrooms and its snails, its possible
        /// finds, and its entry, one basket.
        /// </summary>
        private static void SignCard(IPainter p, Box safe, LuckyMushroomsGame game, float alpha, float scale)
        {
            (Box plate, Box title, Box counts, Box finds, Box entry) = LuckyMushroomsLook.SignCard(safe, p.U(1f));
            LuckyGlade glade = game.Glade;
            p.PushAlpha(alpha);
            p.PushTransform(0f, 0f, scale, plate.CenterX, plate.CenterY);
            p.Mark("ui.minigame.lucky.passage");
            p.FillRound(plate.Offset(0f, plate.Height * 0.025f), plate.Height * 0.12f, C.GardenShadow.WithAlpha(0.35f));
            PlateSlices(p, plate);
            p.Mark("font.shop");
            p.Text(PlaytestText.F("minigame.lucky.glade", game.Number + 1), title.CenterX, title.CenterY, NavigationSkin.Balance, C.InkTitle, title.Width, title.Height * 0.7f / p.U(NavigationSkin.Balance.Size));

            // Its mushrooms and its snails, each after its picture.
            float h = counts.Height;
            string mushrooms = PlaytestText.F("minigame.lucky.mushrooms", glade.Mushrooms);
            string snails = glade.Snails == 1 ? PlaytestText.T("minigame.lucky.snails_one") : PlaytestText.F("minigame.lucky.snails", glade.Snails);
            float half = counts.Width / 2f;
            Fit(p, Mushroom, new Box(counts.Left, counts.Top, counts.Left + h, counts.Bottom), C.BubbleRed);
            p.TextLeft(mushrooms, counts.Left + (h * 1.1f), counts.CenterY, NavigationSkin.Balance, C.InkBrown, half - (h * 1.2f), h * 0.48f / p.U(NavigationSkin.Balance.Size));
            SnailIcon(p, new Box(counts.Left + half, counts.Top, counts.Left + half + h, counts.Bottom));
            p.TextLeft(snails, counts.Left + half + (h * 1.1f), counts.CenterY, NavigationSkin.Balance, C.InkBrown, half - (h * 1.2f), h * 0.48f / p.U(NavigationSkin.Balance.Size));

            FindsSign(p, finds, glade);

            // Its entry: one basket.
            float eh = entry.Height;
            string label = PlaytestText.T("minigame.lucky.entry");
            p.TextLeft(label, entry.CenterX - (eh * 2.6f), entry.CenterY, NavigationSkin.Balance, C.InkBrown, eh * 2.6f, eh * 0.5f / p.U(NavigationSkin.Balance.Size));
            TicketIcon(p, new Box(entry.CenterX + (eh * 0.1f), entry.Top, entry.CenterX + (eh * 1.1f), entry.Bottom));
            p.TextLeft(PlaytestText.F("offer.times", 1), entry.CenterX + (eh * 1.2f), entry.CenterY, NavigationSkin.Balance, C.InkBrown, eh * 1.6f, eh * 0.5f / p.U(NavigationSkin.Balance.Size));
            p.PopTransform();
            p.PopAlpha();
        }

        /// <summary>The possible finds on the sign: coins, the boosters, the crystals with their factors.</summary>
        private static void FindsSign(IPainter p, Box row, LuckyGlade glade)
        {
            float h = row.Height, gap = h * 0.25f;
            string factors = string.Join(" ", glade.Multipliers.Select(m => PlaytestText.F("offer.times", m)));
            int icons = 2 + (glade.Boosters.Count > 0 ? 1 : 0);
            float textW = h * 0.36f * factors.Length;
            float x = row.CenterX - (((icons * h) + ((icons - 1) * gap) + textW) / 2f);
            Fit(p, Coins, new Box(x, row.Top, x + h, row.Bottom), C.MedalGold);
            x += h + gap;
            if (glade.Boosters.Count > 0)
            {
                Kit.BoosterIcon(p, glade.Boosters[0], new Box(x, row.Top, x + h, row.Bottom).Inset(h * 0.06f));
                x += h + gap;
            }

            Fit(p, Crystals, new Box(x, row.Top, x + h, row.Bottom), C.ProgressBlueTop);
            x += h + (gap * 0.4f);
            p.TextLeft(factors, x, row.CenterY, NavigationSkin.Balance, C.InkTitle, textW + h, h * 0.42f / p.U(NavigationSkin.Balance.Size));
        }

        /// <summary>The owner's plate stretched to <paramref name="box"/> by its middle (its rounded ends and gold rim kept).</summary>
        private static void PlateSlices(IPainter p, Box box)
        {
            if (p.SpriteSize(Plate) is not (int Width, int Height) size || size.Width <= 0)
            {
                p.FillRound(box, box.Height * 0.1f, C.MedalGold);
                p.FillRound(box.Inset(box.Height * 0.02f), box.Height * 0.09f, C.CreamFace);
                return;
            }

            // Halves of the plate's height as the corners (no stretched middle row, so no seams), its middle column stretched.
            float b = size.Height / 2f, d = Math.Min(box.Height / 2f, box.Width / 2.5f);
            float sw = size.Width, sh = size.Height;
            float[] sx = { 0f, b, sw - b, sw }, sy = { 0f, b, sh - b, sh };
            float[] dx = { box.Left, box.Left + d, box.Right - d, box.Right }, dy = { box.Top, box.Top + (box.Height / 2f), box.Bottom - (box.Height / 2f), box.Bottom };
            for (int yy = 0; yy < 3; yy += 2)
            {
                for (int xx = 0; xx < 3; xx++)
                {
                    p.SpritePart(Plate, new Box(sx[xx], sy[yy], sx[xx + 1], sy[yy + 1]), new Box(dx[xx], dy[yy], dx[xx + 1], dy[yy + 1]));
                }
            }
        }

        /// <summary>An owner's picture fitted into <paramref name="box"/>, or a soft disc of <paramref name="standIn"/> while it is missing.</summary>
        private static void Fit(IPainter p, string picture, Box box, Rgba standIn)
        {
            if (p.HasSprite(picture))
            {
                p.Sprite(picture, box);
                return;
            }

            p.FillCircle(box.CenterX, box.CenterY, Math.Min(box.Width, box.Height) * 0.36f, standIn);
        }

        /// <summary>The owner's coin (the saved coins).</summary>
        internal static void CoinIcon(IPainter p, Box box) => Fit(p, Coin, box, C.MedalGold);

        /// <summary>The owner's basket with a handle (the entry; the bubbles' token).</summary>
        internal static void TicketIcon(IPainter p, Box box)
        {
            p.Mark("ui.minigame.lucky.ticket");
            Fit(p, Ticket, box, C.WoodLight);
        }

        private static void SnailIcon(IPainter p, Box box) => Fit(p, Snail, box, C.BubblePurple);

        /// <summary>A tap on the mushrooms: the one under the finger opens.</summary>
        private static void Tap(DesignApp app, LuckyRegions r, float x, float y)
        {
            LuckyMushroomsSession s = app.Lucky;
            int i = LuckyMushroomsLook.CellAt(r, s.Game.Finds.Count, x, y);
            if (i < 0)
            {
                return;
            }

            switch (s.Tap(i, app.Now))
            {
                case LuckyPick.Found:
                    app.Sound.Play(SoundCue.Clear);
                    break;
                case LuckyPick.Cleared:
                    app.Sound.Play(SoundCue.Win);
                    break;
                case LuckyPick.Snail:
                    app.Sound.Play(SoundCue.Refused);
                    break;
            }
        }

        /// <summary>
        /// Lucky Mushrooms' explainer (its (i)): the snails' pill lit (snails hide among the mushrooms, one loses the basket), the
        /// crystals' picture (a crystal multiplies the basket's coins), the basket and its plate lit (Take keeps the finds safe),
        /// and the baskets' pill lit (one basket opens a glade, its mushrooms are free).
        /// </summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            LuckyMushroomsGame game = app.Lucky.Game;
            float u = p.U(1f);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            LuckyRegions r = Regions(p, game.Glade);
            var ex = new Explainer { Logo = DrawLogo, LogoBox = r.Logo };

            var risk = new ExplainItem(PlaytestText.T("minigame.lucky.explain.risk")) { CaptionUnits = 44f };
            (_, float riskLine, _) = Explainers.Caption(p, risk);
            float band1 = r.Risk.Bottom + p.U(130f) + riskLine;
            risk.At(safe.CenterX, band1)
                .Spot(r.Risk, 8f, (r.Risk.Height / 2f / u) + 8f)
                .ArrowTo(r.Risk, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f);
            ex.Items.Add(risk);

            var baskets = new ExplainItem(PlaytestText.T("minigame.lucky.explain.baskets")) { CaptionUnits = 44f };
            (_, float basketsLine, _) = Explainers.Caption(p, baskets);
            baskets.At(safe.CenterX, band1 + p.U(90f) + (2f * basketsLine))
                .Spot(r.Baskets, 8f, (r.Baskets.Height / 2f / u) + 8f)
                .ArrowTo(r.Baskets, ExplainerEdge.Right, ExplainerEdge.Right, 0.5f, -0.45f);
            ex.Items.Add(baskets);

            float art = p.U(190f);
            var crystal = new ExplainItem(PlaytestText.T("minigame.lucky.explain.crystal")) { CaptionUnits = 44f };
            crystal.Art(Box.FromCenter(safe.CenterX, r.Board.Bottom - (art * 0.9f), art, art), (pp, box) => Find(pp, box, new LuckyFind(LuckyFindKind.Multiplier, 3), 1f));
            ex.Items.Add(crystal);

            var take = new ExplainItem(PlaytestText.T("minigame.lucky.explain.take")) { CaptionUnits = 44f };
            (_, float takeLine, _) = Explainers.Caption(p, take);
            take.At(safe.CenterX, r.Twig.Top + p.U(40f))
                .Spot(r.Plate, 8f, (r.Plate.Height / 2f / u) + 8f)
                .ArrowTo(r.Plate, ExplainerEdge.Top, ExplainerEdge.Bottom, 0.6f);
            ex.Items.Add(take);
            _ = takeLine;
            ex.TapY = r.Action.CenterY;
            return ex;
        }
    }
}
