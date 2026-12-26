using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A bingo page's regions on a screen (<see cref="BingoLook.Page"/>).</summary>
    public sealed class BingoRegions
    {
        internal BingoRegions(Box screen, Box safe, float unit)
        {
            Screen = screen;
            Safe = safe;
            Unit = unit;
        }

        public Box Screen { get; }

        public Box Safe { get; }

        /// <summary>A reference unit in pixels.</summary>
        public float Unit { get; }

        /// <summary>The header: the info button, the title's sign, the close, the time left under the sign.</summary>
        public Box Info { get; internal set; }

        public Box Sign { get; internal set; }

        public Box Close { get; internal set; }

        public Box Timer { get; internal set; }

        /// <summary>The cards' tabs in their order, and the grand prize's chest after them.</summary>
        public Box[] Tabs { get; } = new Box[BingoLook.CardCount];

        public Box Grand { get; internal set; }

        /// <summary>The card: its frame, its name's pill on the frame's upper edge, a cell's side and its pictures row by row.</summary>
        public Box Card { get; internal set; }

        public Box Name { get; internal set; }

        public float Cell { get; internal set; }

        public Box[] Cells { get; } = new Box[BingoPlan.Cells];

        /// <summary>The lines' prizes: the rows' at their right ends, the columns' under them.</summary>
        public Box[] Prizes { get; } = new Box[BingoPlan.Lines];

        /// <summary>The card's bar with its chest at the end.</summary>
        public Box Bar { get; internal set; }

        /// <summary>The green button on the page's bottom and the prototype's test button beside it.</summary>
        public Box Play { get; internal set; }

        public Box Test { get; internal set; }

        /// <summary>A picture that has come forward: its white tile, what stands over it, the marks under it, its Play button.</summary>
        public Box Big { get; internal set; }

        public Box Words { get; internal set; }

        public Box Marks { get; internal set; }

        public Box Start { get; internal set; }
    }

    /// <summary>A thing on its way over a page: its middle, its size beside its size at rest, how much it shows, and its light.</summary>
    public readonly struct BingoPose
    {
        public BingoPose(float x, float y, float scale, float alpha, float light = 0f)
        {
            X = x;
            Y = y;
            Scale = scale;
            Alpha = alpha;
            Light = light;
        }

        public float X { get; }

        public float Y { get; }

        public float Scale { get; }

        public float Alpha { get; }

        public float Light { get; }
    }

    /// <summary>How long a level takes, as the player reads it before choosing one.</summary>
    public enum BingoLength
    {
        Short,
        Medium,
        Long,
    }

    /// <summary>
    /// A bingo event's page (Summer Bingo; the owner's choice of 2026-12-26, after the four drafts he was shown): one card at a time, its sixteen level pictures as pencil
    /// drawings that take their colours once won, a prize at the end of every row and column, the card's chest at the end of its bar, the four cards'
    /// tabs with the grand chest after them. Laid out and moved engine-free: every motion is a function of the seconds since the page came back with a win
    /// (<see cref="Land"/>, <see cref="Sweep"/>, <see cref="Prize"/>, <see cref="ChestAt"/>) or since a tap. The playtest's <c>BingoScreen</c> draws it.
    /// </summary>
    public static class BingoLook
    {
        public const int CardCount = 4;

        // ---- The layout ------------------------------------------------------------------------------------------------------

        /// <summary>Sizes in reference units: the header as the trail pages', then the tabs, the card, the buttons.</summary>
        private const float Side = 24f, Top = 12f, Button = 112f, SignHeight = 150f, SignAspect = 1061f / 255f, TimerWidth = 230f, TimerHeight = 56f, TabWidth = 168f, TabHeight = 148f,
            TabGap = 14f, GrandSide = 176f, CardWidth = 1012f, NameWidth = 330f, NameHeight = 74f, PlayWidth = 560f, PlayHeight = 150f, PlayBottom = 44f, TestWidth = 216f, TestHeight = 72f;

        /// <summary>The card in cells' sides: the gap between cells, the gap before the prizes, a prize's size, the bar's height, and the frame's inner margin (units).</summary>
        private const float Gap = 0.09f, RowGap = 0.12f, PrizeGap = 0.13f, PrizeSide = 0.70f, BarHeight = 0.62f, Margin = 46f;

        /// <summary>The card's bar with its chest: this share of the card's content (the owner, 2026-12-26: "a little shorter"), and how far the chest reaches past the bar's end, in bar heights.</summary>
        private const float BarShare = 0.74f, ChestOver = 0.124f;

        /// <summary>The purple chest at the bar's end.</summary>
        public static Box CardChest(Box bar)
        {
            float side = 1.55f * bar.Height;
            return Box.FromCenter(bar.Right - (0.42f * side), bar.CenterY - (0.06f * side), side, side);
        }

        /// <summary>
        /// What of a card's bar shows, left of its chest (<paramref name="well"/> the channel's inside): the count stands in its middle, and the fill is measured on it, going on
        /// under the chest with the last picture (<paramref name="won"/> of the card's, as far as they are counted).
        /// </summary>
        public static (float End, float Middle) CardBar(Box channel, Box well, Box chest, float won)
        {
            float shows = chest.CenterX - (0.5f * ChestOpening.BarShare * chest.Width), all = BingoPlan.Cells;
            float end = well.Left + ((shows - well.Left) * Math.Min(1f, won / all)) + ((well.Right - shows) * Motion.Clamp01(won - all + 1f));
            return (won <= 1e-3f ? well.Left : Math.Max(well.Left + (well.Height * Math.Min(1f, won)), end), (channel.Left + shows) / 2f);
        }

        /// <summary>How wide and how tall a card's content is in cells' sides.</summary>
        private const float Wide = 4f + (3f * Gap) + PrizeGap + PrizeSide, Tall = 4f + (3f * RowGap) + PrizeGap + PrizeSide + 0.14f + BarHeight;

        /// <summary>
        /// The page on <paramref name="screen"/> (its safe area <paramref name="safe"/>, <paramref name="u"/> a reference unit): the card as big as the width and the
        /// height between the tabs and the button let it be, what height is left shared out between the rows.
        /// </summary>
        public static BingoRegions Page(Box screen, Box safe, float u)
        {
            var r = new BingoRegions(screen, safe, u);
            float top = safe.Top + (Top * u), side = Side * u, button = Button * u, mid = safe.CenterX;
            r.Info = new Box(safe.Left + side, top, safe.Left + side + button, top + button);
            r.Close = new Box(safe.Right - side - button, top, safe.Right - side, top + button);
            float signH = Math.Min(SignHeight * u, (r.Close.Left - r.Info.Right - (24f * u)) / SignAspect);
            r.Sign = Box.FromCenter(mid, safe.Top + (4f * u) + (signH / 2f), signH * SignAspect, signH);
            r.Timer = new Box(mid - (TimerWidth * u / 2f), r.Sign.Bottom - (6f * u), mid + (TimerWidth * u / 2f), r.Sign.Bottom + ((TimerHeight - 6f) * u));

            float bottom = safe.Bottom - (PlayBottom * u);
            r.Play = new Box(mid - (PlayWidth * u / 2f), bottom - (PlayHeight * u), mid + (PlayWidth * u / 2f), bottom);
            float testLeft = safe.Left + side, testY = r.Play.CenterY;
            r.Test = new Box(testLeft, testY - (TestHeight * u / 2f), Math.Min(testLeft + (TestWidth * u), r.Play.Left - (12f * u)), testY + (TestHeight * u / 2f));

            // The card's width decides a cell, unless the height does; the height left over goes between the page's rows and into the card's own.
            float margin = Margin * u, width = Math.Min(CardWidth * u, safe.Width - (28f * u));
            float need = (TabHeight + 18f + (NameHeight / 2f) + 26f) * u, room = r.Play.Top - r.Timer.Bottom - need;
            float cell = Math.Min((width - (2f * margin)) / Wide, (room - (2f * margin) - (NameHeight * u * 0.35f)) / Tall);
            float slack = Math.Max(0f, room - (2f * margin) - (NameHeight * u * 0.35f) - (Tall * cell));
            float airy = Math.Min(0.16f * cell, slack * 0.09f), air = Math.Min(60f * u, (slack - (6f * airy)) / 4f);
            r.Cell = cell;
            float tabsTop = r.Timer.Bottom + (12f * u) + air, tabs = (CardCount * TabWidth) + ((CardCount - 1) * TabGap) + 22f + GrandSide;
            float k = Math.Min(1f, (safe.Width - (24f * u)) / (tabs * u)), x = mid - (tabs * u * k / 2f);
            for (int i = 0; i < CardCount; i++)
            {
                r.Tabs[i] = new Box(x, tabsTop, x + (TabWidth * u * k), tabsTop + (TabHeight * u));
                x = r.Tabs[i].Right + (TabGap * u * k);
            }

            r.Grand = Box.FromCenter(x + ((8f + (GrandSide / 2f)) * u * k), r.Tabs[0].CenterY, GrandSide * u * k, GrandSide * u * k);

            float content = Wide * cell, w = content + (2f * margin), cardTop = r.Tabs[0].Bottom + ((6f + (NameHeight / 2f)) * u) + (0.7f * air);
            r.Card = new Box(mid - (w / 2f), cardTop, mid + (w / 2f), cardTop + (Tall * cell) + (6f * airy) + (2f * margin) + (NameHeight * u * 0.35f));
            r.Name = Box.FromCenter(mid, r.Card.Top + (6f * u), NameWidth * u, NameHeight * u);
            float left = r.Card.Left + margin, y0 = r.Card.Top + margin + (NameHeight * u * 0.35f), rows = cell + (RowGap * cell) + airy;
            for (int i = 0; i < BingoPlan.Cells; i++)
            {
                float cx = left + ((i % BingoPlan.Side) * (cell + (Gap * cell))), cy = y0 + ((i / BingoPlan.Side) * rows);
                r.Cells[i] = new Box(cx, cy, cx + cell, cy + cell);
            }

            float prize = PrizeSide * cell, prizeX = r.Cells[3].Right + (PrizeGap * cell) + (prize / 2f), prizeY = r.Cells[12].Bottom + (PrizeGap * cell) + airy + (prize / 2f);
            for (int i = 0; i < BingoPlan.Side; i++)
            {
                r.Prizes[i] = Box.FromCenter(prizeX, r.Cells[i * BingoPlan.Side].CenterY, prize, prize);
                r.Prizes[BingoPlan.Side + i] = Box.FromCenter(r.Cells[i].CenterX, prizeY, prize, prize);
            }

            float barTop = r.Prizes[4].Bottom + (0.14f * cell) + airy;
            float bar = BarShare * content, over = ChestOver * BarHeight * cell;
            r.Bar = new Box(mid - ((bar + over) / 2f), barTop, mid + ((bar - over) / 2f), barTop + (BarHeight * cell));

            float big = Math.Min(660f * u, Math.Min(safe.Width * 0.66f, safe.Height * 0.42f)), bigY = Math.Max(safe.Top + (safe.Height * 0.44f), r.Name.Bottom + (0.78f * big));
            r.Big = Box.FromCenter(mid, bigY, big, big);
            r.Words = Box.FromCenter(mid, r.Big.Top - (0.16f * big), safe.Width * 0.92f, 0.20f * big);
            r.Marks = Box.FromCenter(mid, r.Big.Bottom + (0.115f * big), big, 0.125f * big);
            r.Start = Box.FromCenter(mid, r.Marks.Bottom + (0.15f * big), Math.Min(PlayWidth * u, 0.80f * big), Math.Min(PlayHeight * u, 0.23f * big));
            return r;
        }

        /// <summary>The picture in its tile: its longer side this share of the tile's.</summary>
        public const float PictureShare = 0.80f;

        /// <summary>The box of a picture of <paramref name="width"/> × <paramref name="height"/> cubes in its tile.</summary>
        public static Box Picture(Box tile, int width, int height)
        {
            float cube = PictureShare * Math.Min(tile.Width, tile.Height) / Math.Max(1, Math.Max(width, height));
            return Box.FromCenter(tile.CenterX, tile.CenterY, width * cube, height * cube);
        }

        /// <summary>How long a level of <paramref name="cubes"/> cubes takes, beside the event's others.</summary>
        public static BingoLength Length(int cubes) => cubes <= 1000 ? BingoLength.Short : cubes <= 1700 ? BingoLength.Medium : BingoLength.Long;

        /// <summary>What a prize holds as the chests' and the bars' rewards: its coins, then its charges.</summary>
        public static IReadOnlyList<SlingshotStage> Rewards(MakeoverChest chest)
        {
            var list = new List<SlingshotStage>();
            if (chest.Coins > 0)
            {
                list.Add(SlingshotStage.Of(SlingshotRewardKind.Coins, chest.Coins));
            }

            foreach ((string id, int count) in new[] { ("return", chest.Boosters.Return), ("shuffle", chest.Boosters.Shuffle), ("extra_slot", chest.Boosters.ExtraSlot), ("bloom_burst", chest.Boosters.BloomBurst) })
            {
                if (count > 0)
                {
                    list.Add(SlingshotStage.Of(SlingshotRewardKind.Booster, count, id));
                }
            }

            return list;
        }

        // ---- A tap on a picture ----------------------------------------------------------------------------------------------

        /// <summary>A tapped picture comes forward out of its cell, and goes back, in these times; Play takes its place under it as it arrives.</summary>
        public const float ForwardFor = 0.32f, BackFor = 0.24f, StartAt = 0.20f;

        /// <summary>
        /// How far a picture has come forward: <paramref name="opened"/> seconds after its tap, <paramref name="closed"/> after it was let go (less than none: it was
        /// not). It goes back from wherever it was.
        /// </summary>
        public static float Forward(float opened, float closed)
        {
            float k = Motion.Out(Motion.Span(closed >= 0f ? opened - closed : opened, 0f, ForwardFor));
            return closed < 0f ? k : k * (1f - Motion.Smooth(closed / BackFor));
        }

        /// <summary>The tile of a picture <paramref name="k"/> of the way from its cell to its place in front.</summary>
        public static Box Between(Box cell, Box big, float k)
        {
            float size = Motion.Mix(cell.Width, big.Width, k);
            return Box.FromCenter(Motion.Mix(cell.CenterX, big.CenterX, k), Motion.Mix(cell.CenterY, big.CenterY, k), size, size);
        }

        /// <summary>The dark over the page behind it.</summary>
        public const float Dusk = 0.62f;

        // ---- The draw ----------------------------------------------------------------------------------------------------------

        /// <summary>
        /// "Pick for me!" (the owner, 2026-12-26: "a short randomizer: the pictures begin to light up, then the choice falls on one, it lights up a couple of times and the game
        /// begins"): this many pictures light up one after another, quickly at first, then slower; the last one flashes twice and its level starts.
        /// </summary>
        public const int DrawSteps = 10;

        private const float DrawFirst = 0.06f, DrawQuick = 0.07f, DrawSlow = 0.24f, LightUp = 0.05f, LightOut = 0.16f, FlashAfter = 0.20f, FlashesFor = 0.56f;

        /// <summary>The dark over the page while it runs.</summary>
        public const float DrawDusk = 0.50f;

        /// <summary>When picture <paramref name="step"/> of <paramref name="steps"/> lights up, in seconds since the draw began.</summary>
        public static float DrawAt(int step, int steps)
        {
            float at = DrawFirst;
            for (int i = 1; i <= step; i++)
            {
                float k = i / (float)Math.Max(1, steps - 1);
                at += DrawQuick + ((DrawSlow - DrawQuick) * k * k);
            }

            return at;
        }

        /// <summary>How bright picture <paramref name="step"/> of the draw is (0–1): up at once, out as the next one lights up; the last one stays.</summary>
        public static float Lit(float t, int step, int steps)
        {
            float up = Motion.Smooth((t - DrawAt(step, steps)) / LightUp);
            return step >= steps - 1 ? up : up * (1f - Motion.Smooth((t - DrawAt(step + 1, steps)) / LightOut));
        }

        /// <summary>When the chosen picture begins to flash, how bright its two flashes are, and when its level starts.</summary>
        public static float FlashAt(int steps) => DrawAt(steps - 1, steps) + FlashAfter;

        public static float Flash(float t, int steps) => 0.5f - (0.5f * (float)Math.Cos(4d * Math.PI * Motion.Span(t, FlashAt(steps), FlashesFor)));

        public static float DrawEnds(int steps) => FlashAt(steps) + FlashesFor + 0.04f;

        // ---- A win's show ----------------------------------------------------------------------------------------------------

        /// <summary>The page comes back with the picture in front, grey; its colours rise through it, it flies to its cell and lands there.</summary>
        public const float ColourAt = 0.30f, ColourFor = 0.75f, SolvedAt = 0.62f, FlyAt = 1.45f, FlyFor = 0.55f, Land = FlyAt + FlyFor;

        /// <summary>A line it closes lights up from end to end, then its prize leaves the end.</summary>
        public const float SweepAt = Land + 0.10f, SweepFor = 0.60f, PrizeAt = SweepAt + 0.50f;

        /// <summary>A prize: out of its place and larger, hanging, up and off the page (the times of every game's rewards).</summary>
        public const float OutFor = 0.38f, HangFor = 0.70f, UpFor = 0.55f, PrizeGone = PrizeAt + OutFor + HangFor + UpFor, CheckAt = PrizeAt + OutFor + HangFor;

        /// <summary>How many times its own size a prize hangs, beside another when two lines close at once.</summary>
        public const float Grown = 2.3f, Beside = 1.5f;

        /// <summary>
        /// A full card's chest leaves the bar once its lines' prizes are up, opens over the card by itself, stays, and is back on the bar; then the next card that has pictures
        /// left comes in, or the grand prize.
        /// </summary>
        public const float ChestAt = CheckAt + 0.35f, ChestStays = 3.0f, NextAt = ChestAt + ChestStays + 0.25f;

        /// <summary>How long a card takes to come in from the side.</summary>
        public const float SlideFor = 0.40f;

        /// <summary>How far the colours have risen through the picture (0–1 from its foot).</summary>
        public static float Coloured(float t) => Motion.Smooth(Motion.Span(t, ColourAt, ColourFor));

        /// <summary>How far the won picture still stands in front (1), on its way to its cell (toward 0).</summary>
        public static float InFront(float t) => 1f - Motion.Smooth(Motion.Span(t, FlyAt, FlyFor));

        /// <summary>The cell the picture landed in: a small knock down and up, over in <see cref="KnockFor"/>.</summary>
        public static float Knock(float t) => 1f - Motion.Ring(t - Land, 0.10f, 3.2f, KnockFor);

        public const float KnockFor = 0.45f;

        /// <summary>Where along a closed line its light is (−1: not on it).</summary>
        public static float Sweep(float t) => t < SweepAt || t > SweepAt + SweepFor ? -1f : Motion.Smooth((t - SweepAt) / SweepFor);

        /// <summary>The pictures of the line hop one after another as the light passes, the first as it sets out: when picture <paramref name="i"/> does, and its size beside its own then.</summary>
        public static float HopAt(float i) => SweepAt + (0.10f * i);

        public static float Hop(float t, float i) => 1f + (0.13f * Motion.Bump(t, HopAt(i), 0.36f));

        /// <summary>
        /// Prize <paramref name="i"/> of the <paramref name="count"/> a win gives at once, <paramref name="t"/> seconds into its show: out of its place <paramref name="from"/>,
        /// larger, hanging over the card's middle (<paramref name="card"/>) beside the other, then up past the page's top.
        /// </summary>
        public static BingoPose Prize(float t, int i, int count, Box from, Box card, float screenTop)
        {
            float s = t - PrizeAt - (0.08f * i);
            if (s < 0f || s > OutFor + HangFor + UpFor)
            {
                return new BingoPose(from.CenterX, from.CenterY, 1f, 0f);
            }

            float grown = Grown * from.Width, x1 = card.CenterX + ((i - ((count - 1) / 2f)) * Beside * grown), y1 = card.Top + (0.36f * card.Height);
            float k = Motion.Smooth(s / OutFor), up = Motion.In(Motion.Span(s, OutFor + HangFor, UpFor)), sway = s - (OutFor * 0.6f);
            float x = Motion.Mix(from.CenterX, x1, k), y = Motion.Mix(from.CenterY, y1, k) - (0.10f * grown * Motion.Bump(s, 0f, OutFor)) + (sway > 0f ? 0.03f * grown * (float)Math.Sin(sway * 3.4f) : 0f);
            return new BingoPose(x, Motion.Mix(y, screenTop - grown, up), Motion.Mix(1f, Grown, Motion.Back(s / OutFor, 1.4f)), 1f, k * (1f - Motion.Span(s, OutFor + HangFor, UpFor * 0.6f)));
        }

        /// <summary>The check in an emptied place, popping in as its prize goes up.</summary>
        public static float Check(float t) => t < CheckAt ? 0f : Motion.Back((t - CheckAt) / 0.30f, 2.2f);

        /// <summary>When a win's show is over and the page is the player's again: with the lines and the card it closed.</summary>
        public static float ShownBy(int lines, bool card) => card ? NextAt : lines > 0 ? PrizeGone + (0.08f * (lines - 1)) : Land + 0.80f;

        /// <summary>From when a tap goes through to the card again: the picture has landed, and no chest is about to open.</summary>
        public static float FreeAt(bool card) => card ? NextAt : Land + 0.10f;

        /// <summary>Where the card stands as another takes its place, <paramref name="t"/> seconds after (in card widths and a half, 0 its own place): the one going and the one coming, to the left or the right.</summary>
        public static (float Going, float Coming) Slide(float t, bool forward)
        {
            float k = Motion.Out(Motion.Span(t, 0f, SlideFor)), way = forward ? 1f : -1f;
            return (-way * k, way * (1f - k));
        }

        // ---- The grand prize -------------------------------------------------------------------------------------------------

        /// <summary>The grand chest's avatars come up once its rewards are counted; the words and Collect after them (seconds since the tap).</summary>
        public const float AvatarsAt = 2.0f, AvatarEvery = 0.18f, AvatarFor = 0.55f, PickAt = 2.5f, CollectAt = 2.7f;

        /// <summary>
        /// Avatar <paramref name="i"/> of <paramref name="count"/>'s place in the show <paramref name="l"/>: between the sign's foot and the rewards' row, or, on a screen too
        /// low for that (a tablet's), at the open chest's sides, where it is wide.
        /// </summary>
        public static Box Avatar(Box safe, in ChestOpeningLayout l, float u, int i, int count)
        {
            Box sign = l.Sign;
            float rewards = l.RewardY - (0.5f * ChestOpening.IconSize * 0.72f * l.V), size = Math.Min(250f * u, (rewards - sign.Bottom) * 0.86f), y = (sign.Bottom + rewards) / 2f;
            if (size >= 0.12f * safe.Width)
            {
                return Box.FromCenter(sign.CenterX + ((i - ((count - 1) / 2f)) * 1.42f * size), y, size, size);
            }

            float half = 0.5f * ChestOpening.ChestWidth * l.V, side = (safe.Width / 2f) - half;
            size = Math.Min(250f * u, 0.62f * side);
            return Box.FromCenter(l.X + ((i % 2 == 0 ? -1f : 1f) * (half + (0.5f * side))), l.Ground - (230f * l.V) - (i / 2 * 1.2f * size), size, size);
        }

        /// <summary>After Collect: the show is gone in the first part of <see cref="LeaveFor"/>, the page's things come up from its foot (1: still under it) in the rest.</summary>
        public const float LeaveFor = 0.70f;

        public static float Fade(float k) => 1f - Motion.Smooth(Motion.Span(k, 0f, 0.45f));

        public static float Rise(float k) => 1f - Motion.Out(Motion.Span(k, 0.15f, 0.85f));
    }
}
