using System;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Home's bubbles after the owner's mockup of 2026-12-11: no round badge any more, each bubble is its picture standing
    /// free (the owner's bubble pictures of 2026-12-12: No Ads' Sprig with the sign, the Daily gift basket; an event's own picture) over the pages' title sign (the
    /// owner's wooden plank, <c>navigation/page-sign-v1</c>; the owner's word of 2026-12-12: the game's plank, no new one),
    /// its label in the title's cream letters with a dark brown outline. The bubbles stand in two columns under the header row,
    /// one under another, the events first, then No Ads at the left and the Daily Challenge and the Daily Reward at the
    /// right. Engine-free: both builds place their bubbles with it.
    /// </summary>
    public static class HomeBubbles
    {
        /// <summary>
        /// The owner's bubble pictures of 2026-12-12 in the Decor folder: the Daily Reward's gift basket, No Ads' Sprig
        /// pushing the crossed sign and the Starter Pack's Twig with his backpack (kept for the Starter offer). While one is
        /// missing the bubble shows its scene's old prop (<see cref="HomePromo.DailyBook"/>, <see cref="HomePromo.NoAdsSign"/>).
        /// </summary>
        public const string DailyPicture = "bubble-daily";

        public const string NoAdsPicture = "bubble-noads";

        public const string StarterPicture = "bubble-starter";

        /// <summary>One bubble's height (its prop over its plank, and the gap to the next), as a share of W.</summary>
        public const float PitchShare = 0.30f;

        /// <summary>The plank's width and height, as shares of W.</summary>
        public const float PlankWidthShare = 0.27f;

        public const float PlankHeightShare = 0.067f;

        /// <summary>The prop's square box, as a share of W, and how far the plank covers its bottom (share of the prop).</summary>
        public const float PropShare = 0.22f;

        /// <summary>The owner, 2026-12-13: the plank sat too high over the pictures; now the picture stands on it.</summary>
        public const float PropOverlap = 0f;

        /// <summary>How much wider than the plank a wide picture may stand (a share of the plank's width).</summary>
        public const float PictureWideShare = 1.25f;

        /// <summary>The columns' middles, from the safe area's nearest edge, as a share of W.</summary>
        public const float ColumnCenterShare = 0.14f;

        /// <summary>The first bubble's top under the header row, and the lowest the columns reach, as shares of W and of the safe height.</summary>
        public const float TopGapShare = 0.015f;

        public const float FloorShare = 0.50f;

        /// <summary>
        /// How much bigger than the fitted size the bubbles are drawn (<see cref="Scale"/> fits the longer column; the owner's
        /// constructor values of 2026-12-13: size 1.35, picture 0.22, picture width 1.25, plank over picture 0, plank 0.27 by
        /// 0.067, row spacing 0.30, column 0.14 from the edge, top gap 0.015, lowest edge 0.50).
        /// </summary>
        public const float SizeShare = 1.35f;

        /// <summary>
        /// The live values (the playtest's bubble constructor, the owner's ask of 2026-12-13: "give me a constructor to
        /// play with the sizes"): every layout below reads them; they start at the constants above.
        /// </summary>
        public sealed class Tuning
        {
            public float Size = SizeShare;
            public float Picture = PropShare;
            public float Overlap = PropOverlap;
            public float Wide = PictureWideShare;
            public float Pitch = PitchShare;
            public float Plank = PlankWidthShare;
            public float PlankHigh = PlankHeightShare;
            public float Column = ColumnCenterShare;
            public float Top = TopGapShare;
            public float Floor = FloorShare;

            /// <summary>The look (<see cref="BubbleStyle"/>) and how far the palette is turned (<see cref="ColorOf"/>).</summary>
            public float Style = (float)DefaultStyle;
            public float Hue;
        }

        /// <summary>
        /// How a bubble looks: the picture over its wooden plank (2026-12-12), or since the owner's screenshots of 2026-12-14
        /// the reference game's round bubble (a coloured disc with the picture in it, a drawn label under it) in its drawn ring
        /// or the bottom menu's gold rim ("try both"); since the owner's next screenshot of that day, "more neutral", one cream
        /// rim for all round a deep, muted face (<see cref="BubbleRing.Cream"/>), the default.
        /// </summary>
        public enum BubbleStyle
        {
            Plank,
            Round,
            RoundGold,
            RoundCream,
            Mock,
        }

        /// <summary>Since the owner's Home mockup of 2026-12-14 (<see cref="BubbleStyle.Mock"/>): the mockup's blue disc and pills.</summary>
        public const BubbleStyle DefaultStyle = BubbleStyle.Mock;

        /// <summary>The ring a round look draws (<see cref="BubbleRing"/>).</summary>
        public static BubbleRing RingOf(BubbleStyle style) => style switch
        {
            BubbleStyle.RoundGold => BubbleRing.MenuGold,
            BubbleStyle.RoundCream => BubbleRing.Cream,
            _ => BubbleRing.Drawn,
        };

        /// <summary>The look now (<see cref="Tuning.Style"/>).</summary>
        public static BubbleStyle Style => (BubbleStyle)Math.Max(0, Math.Min(4, (int)Math.Round(Tune.Style)));

        /// <summary>The round bubbles' colours, in the order a turn of <see cref="Tuning.Hue"/> walks them.</summary>
        public static readonly Rgba[] Palette = { C.BubbleBlue, C.BubbleRed, C.BubblePurple, C.BubbleTeal, C.BubbleOrange, C.BubbleGreen, C.BubblePink };

        /// <summary>
        /// A bubble's colour by its key: No Ads red, the Daily Reward purple, the Daily Challenge blue, the offer pink, the
        /// slingshot orange, the events in turn by their index; all turned by <see cref="Tuning.Hue"/>.
        /// </summary>
        public static Rgba ColorOf(string key, int index)
        {
            int slot = key switch
            {
                "challenge" => 0,
                "noads" => 1,
                "daily" => 2,
                "minigame:slingshot" => 4,
                "minigame:garden" => 5,
                "minigame:nectar" => 6,
                "minigame:droplet" => 3,
                "offer" => 6,
                _ => new[] { 0, 5, 3, 6, 2, 4 }[index % 6],
            };
            int turn = (int)Math.Round(Tune.Hue);
            return Palette[(((slot + turn) % Palette.Length) + Palette.Length) % Palette.Length];
        }

        /// <summary>A round bubble's disc: the picture's size (<see cref="Tuning.Picture"/>) at the bubble's top, centered.</summary>
        public static Box Disc(Box bubble)
        {
            Box plank = Plank(bubble);
            float size = plank.Width * Tune.Picture / Tune.Plank;
            return new Box(bubble.CenterX - (size / 2f), bubble.Top, bubble.CenterX + (size / 2f), bubble.Top + size);
        }

        /// <summary>A round bubble's label: the plank's size, over the disc's bottom by <see cref="LabelOverDisc"/> of its height.</summary>
        public static Box Label(Box bubble)
        {
            Box plank = Plank(bubble), disc = Disc(bubble);
            float top = disc.Bottom - (plank.Height * LabelOverDisc);
            return new Box(plank.Left, top, plank.Right, top + plank.Height);
        }

        public const float LabelOverDisc = 0.42f;

        /// <summary>
        /// A picture of <paramref name="aspect"/> in a round bubble: as big as fits a square of the disc's inner width times
        /// <see cref="Tuning.Wide"/>, its bottom a little above the disc's bottom, free to stand out over the ring.
        /// </summary>
        public static Box RoundPicture(Box bubble, float aspect)
        {
            Box disc = Disc(bubble);
            float side = disc.Width * 0.8f * Tune.Wide;
            float h = side, w = h * Math.Max(0.1f, aspect);
            if (w > side)
            {
                w = side;
                h = w / Math.Max(0.1f, aspect);
            }

            float bottom = disc.Bottom - (disc.Height * 0.16f);
            return new Box(disc.CenterX - (w / 2f), bottom - h, disc.CenterX + (w / 2f), bottom);
        }

        /// <summary>The values the layout uses now (<see cref="Tuning"/>).</summary>
        public static Tuning Tune = new Tuning();

        /// <summary>
        /// How much the bubbles shrink so the longer column (<paramref name="rows"/> bubbles) ends above
        /// <see cref="FloorShare"/> of the safe height: 1 on a tall screen, less on a short one (16:9).
        /// </summary>
        public static float Scale(ReferenceHomeRegions r, int rows)
        {
            if (rows <= 0)
            {
                return 1f;
            }

            float top = r.Header.Bottom + (r.W * Tune.Top);
            float floor = r.Safe.Top + (r.Safe.Height * Tune.Floor);
            float need = rows * r.W * Tune.Pitch;
            return Math.Max(0.6f, Math.Min(1f, (floor - top) / need));
        }

        /// <summary>
        /// Bubble <paramref name="index"/> (0 at the top) of the left or the right column, its whole touch box (the prop and
        /// the plank), the longer column holding <paramref name="rows"/> bubbles (<see cref="Scale"/>).
        /// </summary>
        public static Box Bubble(ReferenceHomeRegions r, bool right, int index, int rows)
        {
            // The owner's size over the fitted one, but never so wide that a plank leaves the safe area, nor so tall that the
            // longer column reaches Play.
            float s = Math.Min(Scale(r, rows) * Tune.Size, 2f * Tune.Column / (Tune.Plank * 1.06f));
            float first = r.Header.Bottom + (r.W * Tune.Top);
            if (rows > 0 && r.Play.Top > first)
            {
                s = Math.Min(s, (r.Play.Top - first) / (rows * r.W * Tune.Pitch));
            }

            float pitch = r.W * Tune.Pitch * s;
            float width = r.W * Tune.Plank * s * 1.06f;
            float cx = right ? r.Safe.Right - (r.W * Tune.Column) : r.Safe.Left + (r.W * Tune.Column);
            float top = r.Header.Bottom + (r.W * Tune.Top) + (index * pitch);
            return new Box(cx - (width / 2f), top, cx + (width / 2f), top + (pitch * 0.94f));
        }

        /// <summary>The plank's box, at the bottom of the bubble.</summary>
        public static Box Plank(Box bubble)
        {
            float w = bubble.Width / 1.06f;
            float h = w * Tune.PlankHigh / Tune.Plank;
            return new Box(bubble.CenterX - (w / 2f), bubble.Bottom - h, bubble.CenterX + (w / 2f), bubble.Bottom);
        }

        /// <summary>The prop's square box, standing on the plank, its bottom <see cref="PropOverlap"/> behind it.</summary>
        public static Box Prop(Box bubble)
        {
            Box plank = Plank(bubble);
            float size = plank.Width * Tune.Picture / Tune.Plank;
            float bottom = plank.Top + (size * Tune.Overlap);
            return new Box(bubble.CenterX - (size / 2f), bottom - size, bubble.CenterX + (size / 2f), bottom);
        }

        /// <summary>
        /// A picture of <paramref name="aspect"/> (width / height) standing on the plank: as big as fits the prop's height
        /// and the plank's width, its bottom on the prop's bottom (a wide picture, such as the owner's 3:2 ones, takes the
        /// plank's width rather than the square prop's).
        /// </summary>
        public static Box Picture(Box bubble, float aspect)
        {
            Box prop = Prop(bubble), plank = Plank(bubble);
            float h = prop.Height, w = h * Math.Max(0.1f, aspect);
            if (w > plank.Width * Tune.Wide)
            {
                w = plank.Width * Tune.Wide;
                h = w / Math.Max(0.1f, aspect);
            }

            return new Box(prop.CenterX - (w / 2f), prop.Bottom - h, prop.CenterX + (w / 2f), prop.Bottom);
        }

        /// <summary>The "!" or check seal on a bubble: over its prop's top right.</summary>
        public static Box Seal(Box prop) => Box.FromCenter(prop.Right - (prop.Width * 0.08f), prop.Top + (prop.Height * 0.14f), prop.Width * 0.34f, prop.Width * 0.34f);

        /// <summary>
        /// The prop's gentle life at <paramref name="seconds"/>: a slow bob (each bubble on its own <paramref name="phase"/>),
        /// and while <paramref name="calling"/> a hop with a little wiggle every <see cref="CallEvery"/> seconds. Returns the
        /// lift (share of the prop's height, up is positive), the squash about its feet and the turn in degrees.
        /// </summary>
        public static (float Lift, float ScaleX, float ScaleY, float Turn) Motion(float seconds, float phase, bool calling)
        {
            float bob = 0.015f * (float)Math.Sin((seconds + phase) * Math.PI * 2 / 3.2);
            if (!calling)
            {
                return (bob, 1f, 1f, 0f);
            }

            float t = (seconds + (phase * 1.7f)) % CallEvery;
            if (t > CallLength)
            {
                return (bob, 1f, 1f, 0f);
            }

            float u = t / CallLength;
            float hop = (float)Math.Sin(u * Math.PI);
            float squash = u < 0.15f ? (float)Math.Sin(u / 0.15f * Math.PI) : 0f;
            float turn = 7f * (float)Math.Sin(u * Math.PI * 3) * (1f - u);
            return (bob + (0.10f * hop), 1f + (0.06f * squash), 1f - (0.08f * squash), turn);
        }

        // ---- The owner's Home mockup of 2026-12-14 ("bring Home to the mockup, use all these elements") ----

        /// <summary>
        /// The mockup's bubble, in shares of W: the owner's blue disc in its cream rim (<c>Decor/bubble-disc.png</c>), its
        /// column's middle from the safe edge, one bubble's pitch, the label pill under the disc (cream at the left, purple at
        /// the right) over the disc's bottom by <see cref="MockLabelOverDisc"/> of the disc, and a timer's cream pill under it.
        /// </summary>
        public const float MockDiscShare = 0.18f;

        public const float MockColumnShare = 0.108f;

        public const float MockPitchShare = 0.235f;

        public const float MockLabelWidthShare = 0.2f;

        public const float MockLabelHeightShare = 0.052f;

        public const float MockLabelOverDisc = 0.2f;

        public const float MockTimerWidthShare = 0.14f;

        public const float MockTimerHeightShare = 0.044f;

        /// <summary>The progress bar under the header (since the owner's word of 2026-12-14 a channel, no longer the wooden pill): its width and height, and its gap under the header, as shares of W.</summary>
        public const float BarWidthShare = 0.84f;

        public const float BarHeightShare = 0.105f;

        public const float BarGapShare = 0.045f;

        /// <summary>The first bubble's gap under the progress bar, as a share of W.</summary>
        public const float MockTopGapShare = 0.05f;

        /// <summary>The progress bar's box: centered under the header row.</summary>
        public static Box Bar(ReferenceHomeRegions r)
        {
            float h = r.W * BarHeightShare;
            float top = r.Header.Bottom + (r.W * BarGapShare);
            return new Box(r.Safe.CenterX - (r.W * BarWidthShare / 2f), top, r.Safe.CenterX + (r.W * BarWidthShare / 2f), top + h);
        }

        /// <summary>
        /// The pictures at the progress bar's two ends (the owner's word of 2026-12-14: "booster icons for now, placeholders we
        /// can change for each bar"): booster ids drawn by the hosts' booster icon, or <see cref="ProgressCoin"/>. Change them when a bar gets its own.
        /// </summary>
        public static string ProgressLeftIcon { get; set; } = "extra_slot";

        /// <summary>The coin as a picture at the bar's end.</summary>
        public const string ProgressCoin = "coin";

        /// <summary>The picture at the progress bar's right end: what the milestone gives, coins (only coins since the owner's word of 2026-12-27).</summary>
        public static string ProgressRightIcon { get; set; } = ProgressCoin;

        /// <summary>The channel's height, a share of the bar's.</summary>
        public const float ChannelHeightShare = 0.82f;

        /// <summary>The end pictures' size, a share of the bar's height.</summary>
        public const float EndIconShare = 1.25f;

        /// <summary>The progress bar's channel (the owner's word of 2026-12-14): between its two end pictures, which overlap its ends.</summary>
        public static Box Channel(Box bar)
        {
            float h = bar.Height * ChannelHeightShare, icon = bar.Height * EndIconShare;
            return new Box(bar.Left + (icon * 0.42f), bar.CenterY - (h / 2f), bar.Right - (icon * 0.42f), bar.CenterY + (h / 2f));
        }

        /// <summary>The picture at the bar's left (<paramref name="right"/> false) or right end, centered on the channel's end.</summary>
        public static Box BarEnd(Box bar, bool right)
        {
            float icon = bar.Height * EndIconShare;
            float cx = right ? bar.Right - (icon / 2f) : bar.Left + (icon / 2f);
            return Box.FromCenter(cx, bar.CenterY, icon, icon);
        }

        /// <summary>The first mockup bubble's top: under the progress bar.</summary>
        public static float MockFirst(ReferenceHomeRegions r) => Bar(r).Bottom + (r.W * MockTopGapShare);

        /// <summary>How much the mockup bubbles shrink so the longer column (<paramref name="rows"/>) ends above Play (1 on a tall screen) and their scale in the constructor (<see cref="Tuning.Size"/>).</summary>
        public static float MockScale(ReferenceHomeRegions r, int rows)
        {
            float s = Tune.Size / SizeShare;
            rows = Math.Min(rows, MockFit(r));
            if (rows > 0)
            {
                float room = r.Play.Top - MockFirst(r) - (r.W * 0.02f);
                s = Math.Min(s, room / (rows * r.W * MockPitchShare));
            }

            return Math.Max(MockLeast, s);
        }

        /// <summary>The smallest the mockup bubbles shrink to (half their size): below it a bubble's touch box would no longer fit its pitch.</summary>
        public const float MockLeast = 0.5f;

        /// <summary>
        /// How many bubbles a column holds above Play at the smallest size (<see cref="MockLeast"/>); a longer column goes on in a
        /// second column inside it (the mini-games of 2026-12-19 made seven a side, more than a 16:9 phone holds in one).
        /// </summary>
        public static int MockFit(ReferenceHomeRegions r)
        {
            float room = r.Play.Top - MockFirst(r) - (r.W * 0.02f);
            return Math.Max(1, (int)Math.Floor(room / (r.W * MockPitchShare * MockLeast)));
        }

        /// <summary>Mockup bubble <paramref name="index"/> of a column: its whole touch box (the disc, the label and a timer's pill under it).</summary>
        public static Box MockBubble(ReferenceHomeRegions r, bool right, int index, int rows)
        {
            float s = MockScale(r, rows);
            float pitch = r.W * MockPitchShare * s;
            float width = r.W * MockLabelWidthShare * s;
            float cx = right ? r.Safe.Right - (r.W * MockColumnShare) : r.Safe.Left + (r.W * MockColumnShare);
            int fit = MockFit(r);
            if (index >= fit)
            {
                // Past what the column holds: on in a second column inside it, from the top.
                cx += (right ? -1f : 1f) * width * 1.32f;
                index -= fit;
            }

            float top = MockFirst(r) + (index * pitch);
            return new Box(cx - (width / 2f), top, cx + (width / 2f), top + (pitch * 0.95f));
        }

        /// <summary>A mockup bubble's disc: <see cref="MockDiscShare"/> of the bubble's scale, at its top, centered.</summary>
        public static Box MockDisc(Box bubble)
        {
            float d = bubble.Width * MockDiscShare / MockLabelWidthShare;
            return new Box(bubble.CenterX - (d / 2f), bubble.Top, bubble.CenterX + (d / 2f), bubble.Top + d);
        }

        /// <summary>A mockup bubble's label pill over its disc's bottom.</summary>
        public static Box MockLabel(Box bubble)
        {
            Box disc = MockDisc(bubble);
            float h = bubble.Width * MockLabelHeightShare / MockLabelWidthShare;
            float top = disc.Bottom - (disc.Height * MockLabelOverDisc);
            return new Box(bubble.Left, top, bubble.Right, top + h);
        }

        /// <summary>A mockup bubble's timer pill, just under its label.</summary>
        public static Box MockTimer(Box bubble)
        {
            Box label = MockLabel(bubble);
            float k = bubble.Width / MockLabelWidthShare;
            float w = k * MockTimerWidthShare, h = k * MockTimerHeightShare;
            return new Box(bubble.CenterX - (w / 2f), label.Bottom - (h * 0.12f), bubble.CenterX + (w / 2f), label.Bottom + (h * 0.88f));
        }

        /// <summary>A picture of <paramref name="aspect"/> in a mockup disc: about the disc's size, standing a little over its bottom rim, free to stand out over the top.</summary>
        public static Box MockPicture(Box bubble, float aspect)
        {
            Box disc = MockDisc(bubble);
            float side = disc.Width * 1.02f * (Tune.Wide / PictureWideShare);
            float h = side, w = h * Math.Max(0.1f, aspect);
            if (w > side)
            {
                w = side;
                h = w / Math.Max(0.1f, aspect);
            }

            float bottom = disc.Bottom - (disc.Height * 0.12f);
            return new Box(disc.CenterX - (w / 2f), bottom - h, disc.CenterX + (w / 2f), bottom);
        }

        /// <summary>How often a calling bubble hops, and how long a hop lasts, in seconds.</summary>
        public const float CallEvery = 6f;

        public const float CallLength = 0.7f;
    }
}
