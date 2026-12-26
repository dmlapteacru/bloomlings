using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using DigCells = Bloomlings.Client.UI.Design.SprigGardenDigSheet;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Summer Bingo's page (<see cref="BingoLook"/>, <see cref="BingoSession"/>; the owner's word of 2026-12-26 on the four drafts for the summer: "делаем лото"): four cards of sixteen level
    /// pictures, one in view. A tap on a picture brings it forward with its Play button; its win colours it and closes its row and its column, each with a prize at its
    /// end; a full card opens its chest, all four the grand prize with an avatar to choose. As the trail pages it never makes the phone wait: held back
    /// once, when it opens, then everything is drawn in passing and what it may show next is made ahead.
    /// </summary>
    public static class BingoScreen
    {
        private static BingoRegions? s_regions;

        /// <summary>The page's regions on this screen, laid out once a size.</summary>
        public static BingoRegions Regions(IPainter p)
        {
            Box screen = new Box(0f, 0f, p.Width, p.Height), safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            if (s_regions == null || !Same(s_regions.Screen, screen) || !Same(s_regions.Safe, safe) || s_regions.Unit != p.U(1f))
            {
                s_regions = BingoLook.Page(screen, safe, p.U(1f));
            }

            return s_regions;
        }

        private static bool Same(Box a, Box b) => a.Left == b.Left && a.Top == b.Top && a.Right == b.Right && a.Bottom == b.Bottom;

        /// <summary>The page over Home.</summary>
        public static void Draw(IPainter p, DesignApp app)
        {
            if (app.Bingo is not BingoSession s)
            {
                return;
            }

            BingoRegions r = Regions(p);
            float now = app.Now;
            bool uncovered = !app.DrawingCovered;
            s.Tick(now);
            if (!uncovered)
            {
                s.Chest.Hold(s.Show(now));
            }

            Sounds(app, s, now);
            if (s.Whole)
            {
                Transient(p, () => Paint(p, app, r, s, now, uncovered));
            }
            else
            {
                Paint(p, app, r, s, now, uncovered);
            }

            Transient(p, () => Ask(p));
            if (s.Whole && s.Warmed < Parts(s) && p is IPictureWarmer { WarmsPictures: true } warmer)
            {
                // Once the page stands: what a tap, the next win or another card brings is made meanwhile, a part of it a frame.
                int step = s.Warmed++;
                warmer.Warm(() => Warm(p, app, r, s, now, step));
            }
        }

        private static void Transient(IPainter p, Action draw)
        {
            if (p is ITransientPictures passing)
            {
                passing.Transient(draw);
            }
            else
            {
                draw();
            }
        }

        /// <summary>The page as the player will come back to it, asked for on every frame of a won level, and once drawn unseen (<paramref name="warmer"/>).</summary>
        public static void Ahead(IPainter p, DesignApp app, BingoSession s, IPictureWarmer? warmer = null)
        {
            Transient(p, () => Ask(p));
            warmer?.Warm(() =>
            {
                BingoRegions r = Regions(p);
                int cell = s.Game.FirstUnseen;
                if (cell >= 0)
                {
                    BingoPicture won = s.PictureOf(cell);
                    Picture(p, won, BingoLook.Picture(r.Big, won.Width, won.Height), true);
                    Picture(p, won, BingoLook.Picture(r.Big, won.Width, won.Height), false);

                    Cells(p, r, s, cell / BingoPlan.Cells, app.Now);
                }

                Page(p, app, r, s, app.Now, true);
            });
        }

        private static readonly string s_check = PainterBase.DecorPrefix + OwnerPictures.CheckRound;

        /// <summary>Asks for the pictures the page may show next, without waiting for one.</summary>
        private static void Ask(IPainter p)
        {
            p.HasSprite(s_check);
            p.HasSprite(SprigGardenScreen.DigSheet);
            foreach (string background in BingoEvent.Backgrounds)
            {
                p.HasSprite(background);
            }
        }

        // ---- What is made ahead ----------------------------------------------------------------------------------------------

        /// <summary>The moments of the grand prize's show drawn unseen: closed, the lid flying, the rewards up, everything out.</summary>
        private static readonly float[] s_grandMoments = { -1f, 0.6f, 1.2f, 3f };

        /// <summary>Each card's pictures in both looks, the tips and the picture in front, then, once the last card is all that is left, the grand prize's show.</summary>
        private static int Parts(BingoSession s) => BingoLook.CardCount + 1 + (s.Game.Grand.Waiting || s.Game.Wins >= s.Plan.Total - 2 ? s_grandMoments.Length : 0);

        private static void Warm(IPainter p, DesignApp app, BingoRegions r, BingoSession s, float now, int step)
        {
            if (step == 0)
            {
                ChestOpeningView.Warm(p, s.Chest.Plan, s.Prizes[BingoPlan.PrizeOf(s.View, BingoPlan.Lines)]);
                foreach (SlingshotRewardKind kind in new[] { SlingshotRewardKind.Coins, SlingshotRewardKind.Booster })
                {
                    for (int line = 0; line < BingoPlan.Lines; line++)
                    {
                        SlingshotStage reward = s.Prizes[BingoPlan.PrizeOf(s.View, line)][0];
                        if (reward.Reward == kind)
                        {
                            // As it hangs over the card: its picture is made at that size.
                            float side = BingoLook.Grown * r.Prizes[line].Width * PrizeIcon;
                            SlingshotScreen.RewardIcon(p, reward, new Box(0f, 0f, side, side));
                        }
                    }
                }

                TipIcons(p, s, BingoPlan.PrizeOf(s.View, BingoPlan.Lines));
                TipIcons(p, s, -1);
                Kit.PrimaryButton(p, r.Start, PlaytestText.T("summerbingo.play"), null);
                Finished(p, r);
                return;
            }

            if (step <= BingoLook.CardCount)
            {
                Cells(p, r, s, (s.View + step - 1) % BingoLook.CardCount, now);
                return;
            }

            Kit.EveryMoment = true;
            try
            {
                Grand(p, app, r, s.Rehearsal(now, s_grandMoments[step - BingoLook.CardCount - 1]), now, true);
            }
            finally
            {
                Kit.EveryMoment = false;
            }
        }

        /// <summary>A card's pictures, each in both looks.</summary>
        private static void Cells(IPainter p, BingoRegions r, BingoSession s, int card, float now)
        {
            for (int i = 0; i < BingoPlan.Cells; i++)
            {
                BingoPicture picture = s.PictureOf((card * BingoPlan.Cells) + i);
                Tile(p, picture, r.Cells[i], true);
                Tile(p, picture, r.Cells[i], false);
            }
        }

        // ---- The page --------------------------------------------------------------------------------------------------------

        private static void Paint(IPainter p, DesignApp app, BingoRegions r, BingoSession s, float now, bool uncovered)
        {
            p.Mark("ui.bingo");
            float back = s.Leaving(now);
            if (s.GrandOn(now) && (s.CollectedAt == BingoSession.Never || back <= 0f))
            {
                Grand(p, app, r, s, now, uncovered);
                return;
            }

            bool live = uncovered && back >= 1f;
            Page(p, app, r, s, now, live, BingoLook.Rise(back) * (r.Screen.Bottom - r.Tabs[0].Top));
            float show = BingoLook.Fade(back);
            if (show > 0f)
            {
                // After Collect the show goes, and the page's things come up from the foot again.
                p.PushAlpha(show);
                Grand(p, app, r, s, now, false);
                p.PopAlpha();
            }
        }

        private static void Page(IPainter p, DesignApp app, BingoRegions r, BingoSession s, float now, bool live, float low = 0f)
        {
            float t = s.Since(now);
            bool free = live && s.Free(now) && s.Picked < 0;
            p.Hit(r.Screen, s.CloseTip);
            Ground(p, r.Screen, s, now);
            // (i) once a win's show is over: under the explainer it would play unseen.
            Header(p, app, r, s, live, free);
            // A tooltip open: a tap anywhere lets it go, nothing under it is tapped.
            bool taps = free && s.Tip.Shown < 0;
            if (low > 0f)
            {
                p.PushTransform(0f, low, 1f, 0f, 0f);
            }

            Tabs(p, r, s, now, taps);
            (float going, float coming) = BingoLook.Slide(s.SlideFrom < 0 ? BingoLook.SlideFor : now - s.SlideAt, s.SlideForward);
            float way = r.Screen.Width * 1.04f;
            if (s.SlideFrom >= 0 && coming != 0f)
            {
                Shifted(p, going * way, () => Card(p, app, r, s, s.SlideFrom, now, false));
            }

            Shifted(p, coming * way, () => Card(p, app, r, s, s.View, now, taps && coming == 0f));
            Buttons(p, app, r, s, now, taps);
            if (low > 0f)
            {
                p.PopTransform();
            }

            if (free)
            {
                // A swipe over the card brings its neighbour, as the pages of a list.
                p.Scroll(r.Card, s.View > 0 ? () => s.Go(s.View - 1, app.Now) : (Action?)null, s.View < BingoLook.CardCount - 1 ? () => s.Go(s.View + 1, app.Now) : (Action?)null);
                Tips(p, r, s, now);
            }

            Prizes(p, r, s, t);
            Fetched(p, r, s, now, t);
            WonPicture(p, r, s, t);
            Forward(p, app, r, s, now, live);
            Drawing(p, r, s, now);
        }

        /// <summary>"Pick for me!" running: the page darkened, the pictures left lighting up one after another in a gold ring, the last one flashing twice before its level starts.</summary>
        private static void Drawing(IPainter p, BingoRegions r, BingoSession s, float now)
        {
            int steps = s.Drawn.Count;
            float t = now - s.DrawnAt;
            if (steps == 0 || t < 0f)
            {
                return;
            }

            p.Mark("ui.bingo.draw");
            p.FillRect(r.Screen, C.BingoDusk.WithAlpha(BingoLook.DrawDusk * Motion.Smooth(t / 0.15f)));
            float flash = BingoLook.Flash(t, steps);
            for (int i = 0; i < steps; i++)
            {
                float lit = BingoLook.Lit(t, i, steps);
                if (lit <= 0f)
                {
                    continue;
                }

                Box box = r.Cells[s.Drawn[i] % BingoPlan.Cells];
                float bright = i == steps - 1 ? flash : 0f, light = (1.7f + (0.9f * bright)) * box.Width;
                p.PushAlpha(lit);
                p.SpritePart(SprigGardenScreen.DigSheet, DigCells.Light, Box.FromCenter(box.CenterX, box.CenterY, light, light));
                p.PushTransform(0f, 0f, 1f + (0.08f * lit) + (0.15f * bright), box.CenterX, box.CenterY);
                p.FillRound(box.Inset(-0.06f * box.Width), 0.20f * box.Width, C.BingoLit);
                Tile(p, s.PictureOf(s.Drawn[i]), box, true);
                if (bright > 0f)
                {
                    p.PushAlpha(0.5f * bright);
                    p.FillRound(box, 0.15f * box.Width, C.BingoWon);
                    p.PopAlpha();
                }

                p.PopTransform();
                p.PopAlpha();
            }
        }

        private static void Shifted(IPainter p, float dx, Action draw)
        {
            if (dx == 0f)
            {
                draw();
                return;
            }

            p.PushTransform(dx, 0f, 1f, 0f, 0f);
            draw();
            p.PopTransform();
        }

        /// <summary>The scene behind card <paramref name="card"/>: the shore for the first two, the meadow for the others.</summary>
        private static int Scene(int card) => card < 2 ? 0 : 1;

        /// <summary>The scene behind the card in view, the one before it fading out over it as a card of the other scene comes in.</summary>
        private static void Ground(IPainter p, Box screen, BingoSession s, float now)
        {
            p.Mark("ui.bingo.ground");
            int scene = Scene(s.View), before = s.SlideFrom < 0 ? scene : Scene(s.SlideFrom);
            Backdrop(p, screen, scene);
            float left = 1f - Motion.Glide(now, s.SlideAt, BingoLook.SlideFor);
            if (before != scene && left > 0f)
            {
                p.PushAlpha(left);
                Backdrop(p, screen, before);
                p.PopAlpha();
            }
        }

        private static void Backdrop(IPainter p, Box screen, int scene)
        {
            string name = BingoEvent.Backgrounds[scene];
            if (p.HasSprite(name) && p.SpriteSize(name) is (int w, int h) && w > 0 && h > 0)
            {
                float k = Math.Max(screen.Width / w, screen.Height / h);
                p.Sprite(name, Box.FromCenter(screen.CenterX, screen.CenterY, w * k, h * k));
            }
            else
            {
                p.FillRoundGradient(screen, 0f, C.ProgressBlueTop, C.CreamFace);
            }
        }

        /// <summary>The info button opening the explainer, the wooden sign with the title, the time left under it, the close.</summary>
        private static void Header(IPainter p, DesignApp app, BingoRegions r, BingoSession s, bool live, bool info)
        {
            Corners(p, app, r, s, live, info);
            Title(p, app, r, s);
        }

        private static void Corners(IPainter p, DesignApp app, BingoRegions r, BingoSession s, bool live, bool info)
        {
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, info ? () => app.OpenExplainer(pp => Guide(pp, s)) : (Action?)null);
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", live ? app.CardClose : null);
        }

        private static void Title(IPainter p, DesignApp app, BingoRegions r, BingoSession s)
        {
            Kit.WoodSign(p, r.Sign, PlaytestText.T("summerbingo.title"), T.Title, SignDecor.Ivy);
            OfferCards.Timer(p, r.Timer, s.TimerText(app.LocalNow), prefix: false);
        }

        private static readonly CachedText[] s_tabCounts = { new CachedText("summerbingo.count"), new CachedText("summerbingo.count"), new CachedText("summerbingo.count"), new CachedText("summerbingo.count") };

        private static readonly CachedText s_barCount = new CachedText("summerbingo.count");

        /// <summary>The four cards' tabs, each its picture over how many of its pictures are won (the check once all are), the one in view in a green ring; the grand chest after them.</summary>
        private static void Tabs(IPainter p, BingoRegions r, BingoSession s, float now, bool free)
        {
            for (int i = 0; i < BingoLook.CardCount; i++)
            {
                Tab(p, r, s, i, now, free);
            }

            GrandChest(p, r, s, now, free);
        }

        private static void Tab(IPainter p, BingoRegions r, BingoSession s, int card, float now, bool free)
        {
            Box tab = r.Tabs[card];
            int won = s.Counted(card, now);
            float press = free ? HomePromo.PressScale(p.Pressed(tab), p.Released(tab)) : 1f;
            p.Mark("ui.bingo.tab");
            p.PushTransform(0f, 0f, press, tab.CenterX, tab.CenterY);
            Plate(p, tab, 0.18f * tab.Height, card == s.View, r.Unit);
            float side = 0.62f * tab.Height;
            Picture(p, s.PictureOf(s.Plan.CellOf(BingoEvent.Emblems[card])), Box.FromCenter(tab.CenterX, tab.Top + (0.40f * tab.Height), side, side), false);
            if (won == BingoPlan.Cells)
            {
                Kit.CheckBadge(p, tab.CenterX, tab.Bottom - (0.15f * tab.Height), 0.40f * tab.Height);
            }
            else
            {
                Label(p, s_tabCounts[card].For(won, BingoPlan.Cells), tab.CenterX, tab.Bottom - (0.16f * tab.Height), 0.21f * tab.Height, tab.Width * 0.9f, C.InkBrown);
            }

            p.PopTransform();
            if (free)
            {
                p.Hit(tab, s.GoTo(card));
            }
        }

        /// <summary>The grand prize's red chest after the tabs: shut, open with its check once collected; its place is empty while it stands in front.</summary>
        private static void GrandChest(IPainter p, BingoRegions r, BingoSession s, float now, bool free)
        {
            Box box = r.Grand;
            if (s.Game.Grand.State == MakeoverFinale.Completed)
            {
                ChestOpeningView.Taken(p, s.Chest.Plan.Rig, box);
                return;
            }

            float press = free ? RewardTips.Press(p, box, now - s.OpenedAt, s.Tip, now) : 1f;
            p.PushTransform(0f, 0f, press, box.CenterX, box.CenterY);
            ChestOpeningView.Rest(p, s.Chest.Plan.Rig, box);
            p.PopTransform();
            if (free)
            {
                p.Hit(box, s.TapPrize(BingoSession.GrandTip));
            }
        }

        /// <summary>A cream plate raised a little off the page; the chosen one in a green ring.</summary>
        private static void Plate(IPainter p, Box box, float radius, bool chosen, float u)
        {
            if (chosen)
            {
                Box ring = box.Inset(-6f * u);
                p.FillRound(ring.Offset(0f, 5f * u), radius + (6f * u), C.BingoRingDeep);
                p.FillRound(ring, radius + (6f * u), C.BingoRing);
            }

            Kit.RaisedRow(p, box, radius);
        }

        /// <summary>One of the four cards: its frame and name, the pictures, the prizes at its lines' ends, the light over a line just closed, its bar.</summary>
        private static void Card(IPainter p, DesignApp app, BingoRegions r, BingoSession s, int card, float now, bool free)
        {
            p.Mark("ui.bingo.card");
            Kit.PopupFrame(p, r.Card);
            Box name = Kit.Skin(p, SkinSlices.PillPurple, r.Name);
            Letters(p, BingoEvent.CardName(card), name.CenterX, r.Name.CenterY - (0.02f * r.Name.Height), 0.54f * r.Name.Height, name.Width);
            float t = s.WonCell >= 0 && s.WonCell / BingoPlan.Cells == card ? s.Since(now) : -1f;
            for (int i = 0; i < BingoPlan.Cells; i++)
            {
                int cell = (card * BingoPlan.Cells) + i;
                BingoPicture picture = s.PictureOf(cell);
                Box box = r.Cells[i];
                bool won = s.Shown(cell, now), lands = t >= 0f && cell == s.WonCell;
                float hops = HopsAt(s, cell), hop = hops < 0f ? 1f : BingoLook.Hop(t, hops);
                float scale = lands ? BingoLook.Knock(t) * hop : hop != 1f ? hop : free ? RewardTips.Press(p, box, now - s.OpenedAt, s.Tip, now) : 1f;
                bool scaled = scale != 1f;
                if (scaled)
                {
                    p.PushTransform(0f, 0f, scale, box.CenterX, box.CenterY);
                }

                if (cell != s.Picked)
                {
                    Tile(p, picture, box, !won);
                }
                else
                {
                    // Its picture is in front: its place in the card is empty.
                    Place(p, box);
                }

                if (scaled)
                {
                    p.PopTransform();
                }

                if (lands)
                {
                    Kit.SparkleBurst(p, box.CenterX, box.CenterY, 0.55f * box.Width, t - BingoLook.Land);
                }
                else if (hops >= 0f)
                {
                    Kit.SparkleBurst(p, box.CenterX, box.CenterY, 0.5f * box.Width, t - BingoLook.HopAt(hops));
                }

                if (free)
                {
                    p.Hit(box, s.PickCell(cell));
                }
            }

            for (int line = 0; line < BingoPlan.Lines; line++)
            {
                PrizePlace(p, r, s, card, line, now, t, free);
            }

            Lights(p, r, s, t);
            Bar(p, r, s, card, now, free);
        }

        /// <summary>A picture's tile: a pencil drawing on a cream slab with "Hard" on a hard one, or, won, in its colours on white in a green ring.</summary>
        private static void Tile(IPainter p, BingoPicture picture, Box box, bool pale, bool marked = true)
        {
            p.Mark("ui.bingo.tile");
            float radius = 0.15f * box.Width;
            if (pale)
            {
                Kit.RaisedRow(p, box, radius);
                Box inner = box.Inset(0.055f * box.Width);
                p.FillRound(inner, 0.7f * radius, C.BingoPaper);
            }
            else
            {
                Won(p, box);
            }

            Picture(p, picture, BingoLook.Picture(box, picture.Width, picture.Height), pale);
            if (pale && marked && picture.Hard)
            {
                HardMark(p, box);
            }
        }

        /// <summary>An empty place in the card.</summary>
        private static void Place(IPainter p, Box box) => p.FillRound(box.Inset(0.03f * box.Width), 0.14f * box.Width, C.BingoPaper);

        /// <summary>The picture itself, its cubes flat (<see cref="UiRaster.CubePicture"/>).</summary>
        private static void Picture(IPainter p, BingoPicture picture, Box box, bool pale)
        {
            p.Mark("ui.bingo.picture");
            p.Picture(pale ? picture.PaleKey : picture.Key, box, pale ? picture.RenderPale : picture.Render);
        }

        /// <summary>"Hard" on the game's red pill over a tile's upper edge.</summary>
        private static void HardMark(IPainter p, Box tile)
        {
            Box pill = Box.FromCenter(tile.CenterX, tile.Top + (0.05f * tile.Height), 0.60f * tile.Width, 0.225f * tile.Height);
            Kit.Skin(p, SkinSlices.PillRed, pill);
            Letters(p, PlaytestText.T("summerbingo.hard"), pill.CenterX, pill.CenterY - (0.03f * pill.Height), 0.58f * pill.Height, 0.8f * pill.Width);
        }

        // ---- The lines and their prizes ----------------------------------------------------------------------------------------

        /// <summary>An icon in a prize's place, a share of the place.</summary>
        private const float PrizeIcon = 0.74f;

        /// <summary>A line's prize in its place at the line's end; once won, the check on light green.</summary>
        private static void PrizePlace(IPainter p, BingoRegions r, BingoSession s, int card, int line, float now, float t, bool free)
        {
            Box box = r.Prizes[line];
            int prize = BingoPlan.PrizeOf(card, line);
            bool taken = s.Taken(prize, now);
            p.Mark("ui.bingo.prize");
            float press = free && !taken ? RewardTips.Press(p, box, now - s.OpenedAt, s.Tip, now) : 1f;
            p.PushTransform(0f, 0f, press, box.CenterX, box.CenterY);
            Kit.RaisedRow(p, box, 0.2f * box.Width, taken ? GardenLook.RowYou : null);
            if (!taken)
            {
                Reward(p, s.Prizes[prize][0], box.CenterX, box.CenterY - (0.03f * box.Height), PrizeIcon * box.Width);
            }
            else
            {
                float check = t >= 0f && Contains(s.ClosedLines, prize) ? BingoLook.Check(t) : 1f;
                if (check > 0f)
                {
                    p.PushTransform(0f, 0f, check, box.CenterX, box.CenterY);
                    Kit.CheckBadge(p, box.CenterX, box.CenterY, 0.66f * box.Width);
                    p.PopTransform();
                }
            }

            p.PopTransform();
            if (free && !taken)
            {
                p.Hit(box, s.TapPrize(line));
            }
        }

        private static bool Contains(IReadOnlyList<int> list, int value)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == value)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>A reward's icon with its count over its foot.</summary>
        private static void Reward(IPainter p, SlingshotStage reward, float x, float y, float side)
        {
            Box icon = Box.FromCenter(x, y, side, side);
            SlingshotScreen.RewardIcon(p, reward, icon);
            SlingshotPhysicsScreen.Count(p, icon, SlingshotPhysicsScreen.CountText(reward));
        }

        /// <summary>The place of picture <paramref name="cell"/> in a line the win shown now closed (0 its first, −1 in none), the earlier where it is in two.</summary>
        private static float HopsAt(BingoSession s, int cell)
        {
            int first = -1;
            for (int k = 0; k < s.ClosedLines.Count; k++)
            {
                for (int i = 0; i < BingoPlan.Side && s.ClosedLines[k] / BingoPlan.CardPrizes == cell / BingoPlan.Cells; i++)
                {
                    if (BingoPlan.LineCell(s.ClosedLines[k] % BingoPlan.CardPrizes, i) == cell % BingoPlan.Cells && (first < 0 || i < first))
                    {
                        first = i;
                    }
                }
            }

            return first;
        }

        /// <summary>The light running along each line a win just closed, from its first picture to its prize.</summary>
        private static void Lights(IPainter p, BingoRegions r, BingoSession s, float t)
        {
            float head = t < 0f ? -1f : BingoLook.Sweep(t);
            if (head < 0f)
            {
                return;
            }

            p.Mark("ui.bingo.light");
            foreach (int prize in s.ClosedLines)
            {
                int line = prize % BingoPlan.CardPrizes;
                Box from = r.Cells[BingoPlan.LineCell(line, 0)], to = r.Prizes[line];
                for (int i = 0; i < 7; i++)
                {
                    float k = (head * 1.3f) - (0.045f * i);
                    if (k < 0f || k > 1f)
                    {
                        continue;
                    }

                    float size = 1.25f * r.Cell * (1f - (0.05f * i));
                    p.PushAlpha(0.55f * (1f - (i / 7f)));
                    p.SpritePart(SprigGardenScreen.DigSheet, DigCells.Light, Box.FromCenter(Motion.Mix(from.CenterX, to.CenterX, k), Motion.Mix(from.CenterY, to.CenterY, k), size, size));
                    p.PopAlpha();
                }
            }
        }

        /// <summary>The prizes of the lines a win closed on their way: out of their places, over the card, up and away.</summary>
        private static void Prizes(IPainter p, BingoRegions r, BingoSession s, float t)
        {
            if (t < BingoLook.PrizeAt || t > BingoLook.PrizeGone + 0.5f)
            {
                return;
            }

            int count = s.ClosedLines.Count;
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < count; i++)
                {
                    int prize = s.ClosedLines[i];
                    Box from = r.Prizes[prize % BingoPlan.CardPrizes];
                    BingoPose pose = BingoLook.Prize(t, i, count, from, r.Card, r.Screen.Top);
                    if (pose.Alpha <= 0f)
                    {
                        continue;
                    }

                    if (pass == 0)
                    {
                        // Every light under every prize.
                        float light = 2.3f * from.Width * pose.Scale;
                        p.Mark("ui.bingo.light");
                        p.PushAlpha(0.85f * pose.Light);
                        p.SpritePart(SprigGardenScreen.DigSheet, DigCells.Light, Box.FromCenter(pose.X, pose.Y, light, light));
                        p.PopAlpha();
                        continue;
                    }

                    // Made once at the size it hangs with, moved and scaled there.
                    float full = BingoLook.Grown * from.Width * PrizeIcon;
                    p.Mark("ui.bingo.prize");
                    p.PushTransform(0f, 0f, pose.Scale / BingoLook.Grown, pose.X, pose.Y);
                    Reward(p, s.Prizes[prize][0], pose.X, pose.Y, full);
                    p.PopTransform();
                }
            }
        }

        // ---- The card's bar and chest --------------------------------------------------------------------------------------------

        /// <summary>The purple chest's box at the bar's end.</summary>
        private static Box ChestBox(BingoRegions r) => BingoLook.CardChest(r.Bar);

        /// <summary>The card's pictures won on the game's bar, its chest at the end; the chest away while it opens over the card, back open with its check.</summary>
        private static void Bar(IPainter p, BingoRegions r, BingoSession s, int card, float now, bool free)
        {
            int won = s.Counted(card, now), prize = BingoPlan.PrizeOf(card, BingoPlan.Lines);
            float t = s.WonCell >= 0 && s.WonCell / BingoPlan.Cells == card ? s.Since(now) : -1f;
            float shown = t >= BingoLook.Land ? won - 1f + Motion.Glide(t, BingoLook.Land, 0.6f) : won;
            Box chest = ChestBox(r), bar = new Box(r.Bar.Left, r.Bar.CenterY - (0.30f * r.Bar.Height), chest.CenterX, r.Bar.CenterY + (0.30f * r.Bar.Height));
            p.Mark("ui.progress.bar");
            Box channel = HomeBubbles.Channel(bar), well = UiRaster.ProgressWell(channel);
            (float end, float middle) = BingoLook.CardBar(channel, well, chest, shown);
            ProgressBars.ChannelAndFill(p, channel, end, ProgressTints.Green, "ui.bingo.bar");
            ProgressBars.OnBar(p, channel, middle, well.Width, s_barCount.For(won, BingoPlan.Cells));

            bool full = s.Taken(prize, now), opens = t >= BingoLook.ChestAt && s.ClosedCard;
            float press = free && !full ? RewardTips.Press(p, chest, now - s.OpenedAt, s.Tip, now) : 1f;
            p.PushTransform(0f, 0f, press, chest.CenterX, chest.CenterY);
            ChestOpeningView.OnBar(p, s.Chest, chest, false, full && !opens, now, opens ? t - BingoLook.ChestAt : -1f, s.Prizes[prize].Count);
            p.PopTransform();
        }

        /// <summary>A full card's chest over the card: off the bar, opening by itself, its rewards over it, then gone; the page darker behind it.</summary>
        private static void Fetched(IPainter p, BingoRegions r, BingoSession s, float now, float t)
        {
            float at = t - BingoLook.ChestAt;
            if (!s.ClosedCard || at < 0f || at > BingoLook.ChestStays)
            {
                return;
            }

            float dark = Motion.Glide(at, 0f, 0.35f) * (1f - Motion.Glide(at, BingoLook.ChestStays - 0.4f, 0.4f));
            p.FillRect(r.Screen, C.BingoDusk.WithAlpha(BingoLook.Dusk * dark));
            float side = 0.52f * r.Card.Width;
            Letters(p, PlaytestText.T("summerbingo.card_done"), r.Screen.CenterX, r.Card.Top + (0.13f * r.Card.Height), 0.075f * r.Card.Width, 0.9f * r.Safe.Width, Motion.Back((at - 0.35f) / 0.35f) * (at > 0.35f ? 1f : 0f) * dark);
            ChestOpeningView.Fetched(p, s.Chest.Plan, ChestBox(r), Box.FromCenter(r.Screen.CenterX, r.Card.Top + (0.60f * r.Card.Height), side, side), at, BingoLook.ChestStays,
                s.Prizes[BingoPlan.PrizeOf(s.WonCell / BingoPlan.Cells, BingoPlan.Lines)]);
        }

        // ---- The buttons -------------------------------------------------------------------------------------------------------

        /// <summary>The green button that picks for the player, "Completed!" greyed once every picture is won, and the prototype's test button.</summary>
        private static void Buttons(IPainter p, DesignApp app, BingoRegions r, BingoSession s, float now, bool free)
        {
            p.Mark("ui.bingo.pick");
            bool done = s.Game.Done;
            if (done)
            {
                Finished(p, r);
            }
            else
            {
                Kit.PrimaryButton(p, r.Play, PlaytestText.T("summerbingo.pick"), free ? app.DrawBingo : s.Tip.Shown >= 0 ? s.CloseTip : s_none);
            }

            Kit.SecondaryButton(p, r.Test, PlaytestText.T(done ? "summerbingo.reset" : "summerbingo.test"), free && s.WonCell < 0 && !s.Game.Grand.Waiting ? () => s.Test(app.Now) : (Action?)null);
        }

        /// <summary>Every picture won: no button any more, the words on the card names' purple pill in its place.</summary>
        private static void Finished(IPainter p, BingoRegions r)
        {
            Box pill = Kit.Skin(p, SkinSlices.PillPurple, Box.FromCenter(r.Play.CenterX, r.Play.CenterY, 0.86f * r.Play.Width, 0.68f * r.Play.Height));
            Letters(p, PlaytestText.T("summerbingo.done"), pill.CenterX, pill.CenterY, 0.60f * pill.Height, pill.Width * 0.92f);
        }

        private static readonly Action s_none = () => { };

        // ---- A picture in front --------------------------------------------------------------------------------------------------

        /// <summary>The picture tapped, out of its cell over the darkened page: what it is, Play; a tap anywhere else puts it back. A won one is only looked at.</summary>
        private static void Forward(IPainter p, DesignApp app, BingoRegions r, BingoSession s, float now, bool live)
        {
            if (s.Picked < 0)
            {
                return;
            }

            float opened = now - s.PickedAt, closed = s.LetGoAt == BingoSession.Never ? -1f : now - s.LetGoAt, k = BingoLook.Forward(opened, closed);
            int cell = s.Picked;
            BingoPicture picture = s.PictureOf(cell);
            bool won = s.Game.Won(cell);
            p.Mark("ui.bingo.front");
            p.FillRect(r.Screen, C.BingoDusk.WithAlpha(BingoLook.Dusk * k));
            if (live && closed < 0f)
            {
                p.Hit(r.Screen, () => s.LetGo(app.Now));
            }

            Big(p, r, picture, r.Cells[cell % BingoPlan.Cells], BingoLook.Between(r.Cells[cell % BingoPlan.Cells], r.Big, k), won ? 1f : 0f);
            float after = closed >= 0f ? k : Motion.Clamp01((opened - BingoLook.StartAt) / 0.12f);
            if (after <= 0f)
            {
                return;
            }

            p.PushAlpha(after);
            Marks(p, r, picture, won);
            if (!won)
            {
                float pop = closed >= 0f ? 1f : Motion.Back((opened - BingoLook.StartAt) / 0.30f);
                p.PushTransform(0f, 0f, pop, r.Start.CenterX, r.Start.CenterY);
                Kit.PrimaryButton(p, r.Start, PlaytestText.T("summerbingo.play"), live && closed < 0f && after >= 1f ? () => app.PlayBingo(cell) : s_none);
                p.PopTransform();
            }

            p.PopAlpha();
        }

        /// <summary>
        /// A picture's tile at <paramref name="at"/>, drawn at the front's size and scaled: its pictures are made once. <paramref name="coloured"/>: how far its colours have risen.
        /// Until its big picture is made, the cell's (<paramref name="cell"/>) stands in for it, larger, so that no tile comes forward empty.
        /// </summary>
        private static void Big(IPainter p, BingoRegions r, BingoPicture picture, Box cell, Box at, float coloured)
        {
            p.PushTransform(at.CenterX - r.Big.CenterX, at.CenterY - r.Big.CenterY, at.Width / r.Big.Width, r.Big.CenterX, r.Big.CenterY);
            if (coloured < 1f)
            {
                Front(p, picture, r.Big, cell, true);
            }

            if (coloured > 0f)
            {
                if (coloured < 1f)
                {
                    float rim = 0.1f * r.Big.Height;
                    p.PushClip(new Box(r.Big.Left - rim, r.Big.Bottom + rim - (coloured * (r.Big.Height + (2f * rim))), r.Big.Right + rim, r.Big.Bottom + rim));
                }

                Front(p, picture, r.Big, cell, false);
                if (coloured < 1f)
                {
                    p.PopClip();
                }
            }

            p.PopTransform();
        }

        private static void Front(IPainter p, BingoPicture picture, Box box, Box cell, bool pale)
        {
            float radius = 0.15f * box.Width;
            p.Mark("ui.bingo.tile");
            if (pale)
            {
                // A cream slab of plain shapes: nothing of it has to be made first.
                p.FillRound(box.Offset(0f, 0.035f * box.Width), radius, C.CreamLip);
                p.FillRound(box, radius, C.CreamTop);
                p.FillRound(box.Inset(0.055f * box.Width), 0.7f * radius, C.BingoPaper);
            }
            else
            {
                Won(p, box);
            }

            Box big = BingoLook.Picture(box, picture.Width, picture.Height), small = BingoLook.Picture(cell, picture.Width, picture.Height);
            string key = pale ? picture.PaleKey : picture.Key;
            if (p is IPictureReady made && !made.PictureReady(key, big))
            {
                p.PushTransform(big.CenterX - small.CenterX, big.CenterY - small.CenterY, big.Width / small.Width, small.CenterX, small.CenterY);
                Picture(p, picture, small, pale);
                p.PopTransform();
                (p as IPictureWarmer)?.Warm(() => Picture(p, picture, big, pale));
                return;
            }

            Picture(p, picture, big, pale);
        }

        /// <summary>A won picture's place: white in a green ring with a deeper foot.</summary>
        private static void Won(IPainter p, Box box)
        {
            float radius = 0.15f * box.Width, ring = 0.045f * box.Width;
            p.FillRound(box.Offset(0f, 0.035f * box.Width), radius, C.BingoRingDeep);
            p.FillRound(box, radius, C.BingoRing);
            p.FillRound(box.Inset(ring), radius - (0.7f * ring), C.BingoWon);
        }

        /// <summary>What the player should know before playing: how long the level is, and that it is Hard; a won picture says so.</summary>
        private static void Marks(IPainter p, BingoRegions r, BingoPicture picture, bool won)
        {
            Box row = r.Marks;
            if (won)
            {
                Letters(p, PlaytestText.T("summerbingo.solved"), row.CenterX, row.CenterY, 0.8f * row.Height, r.Safe.Width * 0.9f);
                return;
            }

            string length = PlaytestText.T(picture.Length == BingoLength.Short ? "summerbingo.short" : picture.Length == BingoLength.Medium ? "summerbingo.medium" : "summerbingo.long");
            float wide = 0.40f * row.Width, gap = 0.04f * row.Width, x = picture.Hard ? row.CenterX - ((wide + gap) / 2f) : row.CenterX;
            Box first = Box.FromCenter(x, row.CenterY, wide, row.Height);
            Kit.Skin(p, SkinSlices.PillCream, first);
            Label(p, length, first.CenterX, first.CenterY, 0.50f * first.Height, 0.84f * first.Width, C.InkBrown);
            if (picture.Hard)
            {
                Box second = Box.FromCenter(row.CenterX + ((wide + gap) / 2f), row.CenterY, wide, row.Height);
                Kit.Skin(p, SkinSlices.PillRed, second);
                Letters(p, PlaytestText.T("summerbingo.hard"), second.CenterX, second.CenterY - (0.03f * second.Height), 0.54f * second.Height, 0.8f * second.Width);
            }
        }

        /// <summary>The picture won: in front as the page comes back, its colours rising through it, then into its cell.</summary>
        private static void WonPicture(IPainter p, BingoRegions r, BingoSession s, float t)
        {
            if (t < 0f || t >= BingoLook.Land)
            {
                return;
            }

            float k = BingoLook.InFront(t);
            p.Mark("ui.bingo.front");
            p.FillRect(r.Screen, C.BingoDusk.WithAlpha(BingoLook.Dusk * k));
            Box at = BingoLook.Between(r.Cells[s.WonCell % BingoPlan.Cells], r.Big, k);
            float breath = 1f + (0.018f * k * (float)Math.Sin(3.1f * t));
            float light = 2.2f * at.Width;
            p.PushAlpha(0.8f * k * BingoLook.Coloured(t));
            p.SpritePart(SprigGardenScreen.DigSheet, DigCells.Light, Box.FromCenter(at.CenterX, at.CenterY, light, light));
            p.PopAlpha();
            Box place = r.Cells[s.WonCell % BingoPlan.Cells];
            if (!s.Whole)
            {
                // The page waits, as it opens, for the colours that will rise.
                Front(p, s.PictureOf(s.WonCell), r.Big, place, false);
            }

            Big(p, r, s.PictureOf(s.WonCell), place, at.Scale(breath, breath), BingoLook.Coloured(t));
            float words = Motion.Back((t - BingoLook.SolvedAt) / 0.35f) * (t > BingoLook.SolvedAt ? 1f : 0f) * k;
            Letters(p, PlaytestText.T("summerbingo.solved"), r.Words.CenterX, r.Words.CenterY, 0.66f * r.Words.Height, r.Words.Width, words);
        }

        // ---- The tooltips ----------------------------------------------------------------------------------------------------------

        /// <summary>What the card's chest and the grand one hold, over a tap on them (<see cref="RewardTips"/>).</summary>
        private static void Tips(IPainter p, BingoRegions r, BingoSession s, float now)
        {
            int prize = BingoPlan.PrizeOf(s.View, BingoPlan.Lines);
            if (!s.Game.Reached(prize) && s.Tip.Shown < 0)
            {
                Box chest = ChestBox(r);
                p.Hit(new Box(chest.Left, Math.Max(chest.Top, r.Prizes[BingoPlan.Side].Bottom + 1f), chest.Right, chest.Bottom), s.TapPrize(BingoPlan.Lines));
            }

            if (s.Tip.Shown < 0 && s.Tip.Gone < 0)
            {
                return;
            }

            var room = new Box(r.Safe.Left + (14f * r.Unit), r.Timer.Bottom, r.Safe.Right - (14f * r.Unit), r.Play.Top);
            RewardTips.Draw(p, s.Tip, now,
                k => k < BingoPlan.Lines ? RewardTips.Words(p, Said(k), r.Prizes[k], room, onCard: false) : RewardTipLook.Rewards(k == BingoSession.GrandTip ? r.Grand : ChestBox(r), room, p.U(1f), Held(p, s, k == BingoSession.GrandTip ? -1 : prize).Count),
                (k, tip) =>
                {
                    if (k < BingoPlan.Lines)
                    {
                        RewardTips.WordsOn(p, Said(k), tip);
                    }
                    else
                    {
                        RewardTips.RewardsOn(p, Held(p, s, k == BingoSession.GrandTip ? -1 : prize), tip);
                    }
                });
        }

        /// <summary>What wins the prize of line <paramref name="line"/>.</summary>
        private static string Said(int line) => PlaytestText.T(line < BingoPlan.Side ? "summerbingo.tip_row" : "summerbingo.tip_column");

        private static void TipIcons(IPainter p, BingoSession s, int prize)
        {
            float side = p.U(RewardTipLook.Icon);
            foreach (RewardCards.Item item in Held(p, s, prize))
            {
                item.Draw(p, new Box(0f, 0f, side, side));
            }
        }

        private static readonly Dictionary<MakeoverChest, List<RewardCards.Item>> s_held = new Dictionary<MakeoverChest, List<RewardCards.Item>>();

        /// <summary>What prize <paramref name="prize"/> holds as pictures with their counts (−1: the grand one, its avatars one reward, "1 of 2").</summary>
        private static List<RewardCards.Item> Held(IPainter p, BingoSession s, int prize)
        {
            MakeoverChest chest = prize < 0 ? s.Game.Grand.Chest ?? s.Plan.Grand : s.Plan.Prizes[prize];
            if (!s_held.TryGetValue(chest, out List<RewardCards.Item>? items))
            {
                items = new List<RewardCards.Item>();
                if (chest.Coins > 0)
                {
                    items.Add(RewardCards.CoinsItem(p, chest.Coins));
                }

                items.AddRange(RewardCards.BoosterItems(chest.Boosters));
                if (chest.Frame is string frame)
                {
                    items.Add(RewardCards.FrameReward(frame));
                }

                if (chest.Avatars.Count > 1 && AvatarCatalog.Get(chest.Avatars[0]) is AvatarItem first && AvatarCatalog.Get(chest.Avatars[1]) is AvatarItem second)
                {
                    items.Add(RewardCards.AvatarChoice(first, second, PlaytestText.F("summerbingo.one_of", chest.Avatars.Count)));
                }

                s_held[chest] = items;
            }

            return items;
        }

        // ---- The grand prize ----------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Every card full: the page's things drop away, the red chest leaps from its place, waits for the tap, opens; its coins and boosters come up over it, then the avatars over
        /// them, one to choose, and Collect (the game's chest show, <see cref="ChestOpeningView"/>, with the choice in it).
        /// </summary>
        private static void Grand(IPainter p, DesignApp app, BingoRegions r, BingoSession s, float now, bool live)
        {
            p.Mark("ui.bingo.grand");
            float clock = s.Show(now);
            MakeoverChest chest = s.Game.Grand.Chest ?? s.Plan.Grand;
            ChestShow show = ChestOpeningView.Begin(p, app, s.Chest, clock, r.Screen, r.Safe, r.Grand, GrandSign(r), (pp, box) => Backdrop(pp, box, Scene(s.View)), r.Safe.Bottom);
            for (int i = 0; i < BingoLook.CardCount; i++)
            {
                if (ChestOpeningView.PushDrop(p, show, r.Tabs[i], 0.05f * i, i % 2 == 0 ? -7f : 8f))
                {
                    Tab(p, r, s, i, now, false);
                    ChestOpeningView.PopDrop(p);
                }
            }

            if (ChestOpeningView.PushDrop(p, show, r.Card, 0.08f, 5f))
            {
                Card(p, app, r, s, s.View, now, false);
                ChestOpeningView.PopDrop(p);
            }

            if (ChestOpeningView.PushDrop(p, show, r.Play, 0f, -5f))
            {
                Finished(p, r);
                ChestOpeningView.PopDrop(p);
            }

            if (live && s.Game.Grand.State == MakeoverFinale.Closed)
            {
                p.Hit(r.Screen, () =>
                {
                    if (!s.OpenGrand(app.Now) && s.FailedAt == app.Now)
                    {
                        app.Sound.Play(SoundCue.Refused);
                    }
                });
            }

            Corners(p, app, r, s, live, false);
            if (ChestOpeningView.PushDrop(p, show, new Box(r.Sign.Left, r.Sign.Top, r.Sign.Right, r.Timer.Bottom), 0.12f, 4f))
            {
                Title(p, app, r, s);
                ChestOpeningView.PopDrop(p);
            }

            ChestOpeningView.Dim(p, show);
            ChestOpeningView.Draw(p, show, BingoLook.Rewards(chest), null, ends: false);
            Choice(p, app, r, s, chest, show, now, live);
        }

        /// <summary>Where the show's own sign comes down: under the corners' buttons, the page's sign gone from between them.</summary>
        private static Box GrandSign(BingoRegions r) => ChestOpening.SignPlace(new Box(r.Sign.Left, r.Sign.Top, r.Sign.Right, r.Info.Bottom - (8f * r.Unit)), r.Unit);

        /// <summary>The grand prize's show on the page, and the place of avatar <paramref name="i"/> of <paramref name="count"/> in it.</summary>
        internal static ChestOpeningLayout GrandLayout(BingoRegions r) => ChestOpening.Layout(r.Screen, r.Safe, r.Grand, GrandSign(r), r.Unit, r.Safe.Bottom);

        internal static Box AvatarBox(BingoRegions r, in ChestOpeningLayout l, int i, int count) =>
            BingoLook.Avatar(r.Safe, l, r.Unit, i, count);

        /// <summary>The avatars to pick one of, and under the chest the words that ask for it, then Collect in their place.</summary>
        private static void Choice(IPainter p, DesignApp app, BingoRegions r, BingoSession s, MakeoverChest chest, in ChestShow show, float now, bool live)
        {
            ChestOpeningLayout l = show.Layout;
            float tau = show.Tau, u = r.Unit;
            int count = chest.Avatars.Count;
            for (int i = 0; i < count && tau >= 0f; i++)
            {
                float a = tau - BingoLook.AvatarsAt - (BingoLook.AvatarEvery * i);
                if (a <= 0f || AvatarCatalog.Get(chest.Avatars[i]) is not AvatarItem avatar)
                {
                    continue;
                }

                Box place = AvatarBox(r, l, i, count);
                float k = Motion.Smooth(a / BingoLook.AvatarFor), size = place.Width;
                (float x, float y) = Motion.Hop(l.X, l.RewardY, place.CenterX, place.CenterY, 0.25f * size, k);
                Box tile = Box.FromCenter(x, y, size, size);
                bool picked = s.Game.Grand.Picked == i;
                p.Mark("ui.bingo.avatar");
                p.PushAlpha(Motion.Clamp01(a / 0.1f));
                p.PushTransform(0f, 0f, 0.15f + (0.85f * Motion.Back(a / 0.6f, 1.4f)), x, y);
                p.PushAlpha(0.9f);
                p.SpritePart(SprigGardenScreen.DigSheet, DigCells.Light, Box.FromCenter(x, y, 1.8f * size, 1.8f * size));
                p.PopAlpha();
                Box ring = tile.Inset(-0.10f * size);
                if (picked)
                {
                    p.FillRound(ring, 0.20f * size, C.BingoRing);
                }

                Kit.Avatar(p, tile, avatar, Frame(chest.Frame), null, null);
                p.PopTransform();
                if (picked)
                {
                    Kit.CheckBadge(p, tile.Right, tile.Bottom, 0.38f * size);
                }

                p.PopAlpha();
                if (live && k >= 1f)
                {
                    int index = i;
                    p.Hit(ring, () => app.Sound.Play(s.PickAvatar(index) ? SoundCue.Click : SoundCue.Refused));
                }
            }

            bool chosen = count == 0 || s.Game.Grand.Picked >= 0;
            float words = chosen || tau < BingoLook.PickAt ? 0f : Motion.Back((tau - BingoLook.PickAt) / 0.4f);
            Letters(p, PlaytestText.T("summerbingo.choose"), l.X, l.Button.CenterY, 66f * l.V, r.Safe.Width * 0.9f, words);
            float since = Math.Min(tau - BingoLook.CollectAt, s.ChosenAt == BingoSession.Never ? tau : now - s.ChosenAt);
            float button = !chosen || since <= 0f ? 0f : Motion.Back(since / 0.4f);
            if (button > 0f)
            {
                Action? take = s.CollectedAt != BingoSession.Never ? s_none : !live || !s.CanCollect(now) ? null : () =>
                {
                    EventCredit? credit = s.Collect(app.Now);
                    app.Sound.Play(credit == EventCredit.Credited || credit == EventCredit.Already ? SoundCue.Win : SoundCue.Refused);
                };
                p.PushTransform(0f, 0f, button, l.Button.CenterX, l.Button.CenterY);
                Kit.PrimaryButton(p, l.Button, PlaytestText.T("summerbingo.collect"), take);
                p.PopTransform();
            }

            if (s.FailedAt != BingoSession.Never && now - s.FailedAt < 3f)
            {
                Letters(p, PlaytestText.T(s.CanCollect(now) ? "summerbingo.retry" : "summerbingo.retry_tap"), l.X, l.Button.Bottom + (0.45f * (r.Safe.Bottom - l.Button.Bottom)), 40f * u, r.Safe.Width * 0.92f);
            }
        }

        private static CosmeticItem? s_frame;

        /// <summary>The grand prize's frame as the avatar draws it.</summary>
        private static CosmeticItem? Frame(string? id) =>
            id == null ? null : s_frame ??= new CosmeticItem(id, CosmeticKind.Frame, id, id.Substring(id.IndexOf('.') + 1), "#FFFFFF");

        // ---- The letters ------------------------------------------------------------------------------------------------------------------

        /// <summary>The game's white letters in their dark outline, <paramref name="size"/> pixels tall, popping by <paramref name="scale"/>.</summary>
        private static void Letters(IPainter p, string text, float x, float y, float size, float room, float scale = 1f)
        {
            if (scale <= 0.01f)
            {
                return;
            }

            p.Mark("font.shop");
            TextLook look = NavigationSkin.TitleLetters;
            p.PushTransform(0f, 0f, scale, x, y);
            p.Text(text, x, y, NavigationSkin.Balance, look.FillTop, room, size / p.U(NavigationSkin.Balance.Size), look);
            p.PopTransform();
        }

        /// <summary>Plain letters on cream.</summary>
        private static void Label(IPainter p, string text, float x, float y, float size, float room, Rgba ink)
        {
            p.Mark("font.shop");
            p.Text(text, x, y, NavigationSkin.Balance, ink, room, size / p.U(NavigationSkin.Balance.Size), TextLook.Plain(ink));
        }

        // ---- What is heard ------------------------------------------------------------------------------------------------------------------

        private static float s_heard = BingoSession.Never;

        /// <summary>A win's sounds, each once: the picture landing in its cell, a line's prize leaving its place; the chests' own.</summary>
        private static void Sounds(DesignApp app, BingoSession s, float now)
        {
            int steps = s.Drawn.Count;
            for (int i = 0; i < steps; i++)
            {
                Once(app, s.DrawnAt + BingoLook.DrawAt(i, steps), now, SoundCue.Click);
            }

            if (steps > 0)
            {
                Once(app, s.DrawnAt + BingoLook.FlashAt(steps), now, SoundCue.Clear);
            }

            if (s.WonCell >= 0)
            {
                Once(app, s.WonAt + BingoLook.Land, now, SoundCue.Clear);
                if (s.ClosedLines.Count > 0)
                {
                    Once(app, s.WonAt + BingoLook.PrizeAt, now, SoundCue.Special);
                }

                if (s.ClosedCard)
                {
                    ChestOpeningView.Sounds(app, s.Chest, s.Show(now));
                }
            }
        }

        private static void Once(DesignApp app, float at, float now, SoundCue cue)
        {
            if (now >= at && now < at + 0.4f && s_heard < at)
            {
                s_heard = at;
                app.Sound.Play(cue);
            }
        }

        // ---- The explainer --------------------------------------------------------------------------------------------------------------------

        /// <summary>The (i)'s explainer: a picture to play, a row's prize, the card's chest, the grand prize for all four cards.</summary>
        public static Explainer Guide(IPainter p, BingoSession s)
        {
            BingoRegions r = Regions(p);
            var ex = new Explainer { Logo = (pp, box) => Kit.WoodSign(pp, box, PlaytestText.T("summerbingo.title"), T.Title, SignDecor.Ivy), LogoBox = r.Sign };
            float cell = r.Cell;
            // A picture not won yet in one of the middle rows, the prize of the other.
            int row = s.Game.Won((s.View * BingoPlan.Cells) + 4) && !s.Game.Won((s.View * BingoPlan.Cells) + 8) ? 2 : 1, other = 3 - row;
            Box picture = r.Cells[row * BingoPlan.Side], prize = r.Prizes[other], beside = r.Cells[other * BingoPlan.Side], chest = ChestBox(r), bar = new Box(r.Bar.Left, r.Bar.Top, chest.Right, r.Bar.Bottom);
            var tabs = new Box(r.Tabs[0].Left, r.Tabs[0].Top, r.Grand.Right, r.Tabs[0].Bottom);
            ex.Items.Add(new ExplainItem(PlaytestText.T("summerbingo.explain.grand")) { CaptionUnits = 46f }.At(r.Safe.CenterX, r.Cells[0].Top + (0.42f * cell))
                .Spot(tabs, 6f, 30f).ArrowTo(r.Grand, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.8f, 0.2f));
            ex.Items.Add(new ExplainItem(PlaytestText.T("summerbingo.explain.picture")) { CaptionUnits = 46f }.At(picture.Right + (1.55f * cell), picture.CenterY)
                .Spot(picture, 8f, 30f).ArrowTo(picture, ExplainerEdge.Right, ExplainerEdge.Left, 0.5f, 0f));
            ex.Items.Add(new ExplainItem(PlaytestText.T("summerbingo.explain.line")) { CaptionUnits = 46f }.At(beside.Left + (1.55f * cell), beside.CenterY)
                .Spot(prize, 8f, 30f).ArrowTo(prize, ExplainerEdge.Left, ExplainerEdge.Right, 0.5f, 0f));
            ex.Items.Add(new ExplainItem(PlaytestText.T("summerbingo.explain.card")) { CaptionUnits = 46f }.At(r.Safe.CenterX, r.Cells[12].CenterY + (0.55f * cell))
                .Spot(bar, 6f, 30f).ArrowTo(bar, ExplainerEdge.Top, ExplainerEdge.Bottom, 0.8f, 0.2f));
            ex.TapY = (r.Bar.Bottom + r.Safe.Bottom) / 2f;
            return ex;
        }
    }
}
