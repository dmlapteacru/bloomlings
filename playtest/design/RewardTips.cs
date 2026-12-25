using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>Which card's (or bar chest's) tooltip is open, and the one just let go, shrinking away.</summary>
    public sealed class RewardTip
    {
        /// <summary>The card whose tooltip is open (−1: none) and when it was tapped.</summary>
        public int Shown { get; private set; } = -1;

        public float At { get; private set; }

        /// <summary>The card whose tooltip is going (−1: none) and since when.</summary>
        public int Gone { get; private set; } = -1;

        public float GoneAt { get; private set; }

        /// <summary>The cards tapped within the last <see cref="RewardTipLook.SwaySeconds"/>: when, and how far their padlock was turned then.</summary>
        private readonly List<(int Index, float At, float From)> _sways = new List<(int, float, float)>();

        /// <summary>
        /// The padlocks drawn over the popup this frame, over a bubble and the well's rim, which would cut their swing (<see cref="RewardCards.Tip"/>):
        /// those swaying and the one of the card whose tooltip is open.
        /// </summary>
        internal List<(Box Box, float Turn, float Scale)> Padlocks { get; } = new List<(Box, float, float)>();

        /// <summary>How card <paramref name="index"/>'s padlock hangs now (<see cref="RewardTipLook.Sway"/>), or null where it hangs still with no tooltip open.</summary>
        internal (float Turn, float Scale)? Sway(int index, float now)
        {
            foreach ((int tapped, float at, float from) in _sways)
            {
                if (tapped == index && now - at < RewardTipLook.SwaySeconds)
                {
                    return RewardTipLook.Sway(now - at, from);
                }
            }

            return Shown == index ? (0f, 1f) : ((float, float)?)null;
        }

        /// <summary>A tap on card <paramref name="index"/>: its tooltip opens in place of another's, or closes, and its padlock sways.</summary>
        public void Tap(int index, float now)
        {
            float from = Sway(index, now)?.Turn ?? 0f;
            _sways.RemoveAll(s => s.Index == index || now - s.At >= RewardTipLook.SwaySeconds);
            _sways.Add((index, now, from));
            bool open = Shown != index;
            Close(now);
            if (open)
            {
                (Shown, At, _drawnAt) = (index, now, -1f);
                if (Gone == index)
                {
                    Gone = -1;
                }
            }
        }

        /// <summary>Lets the open one go (a tap elsewhere, a drag over the cards).</summary>
        public void Close(float now)
        {
            if (Shown >= 0)
            {
                (Gone, GoneAt, Shown) = (Shown, now, -1);
            }
        }

        /// <summary>Forgets both at once (the popup opens, the page is on something else).</summary>
        public void Reset()
        {
            (Shown, Gone, _drawnAt) = (-1, -1, -1f);
            _sways.Clear();
        }

        private Box _bubble;

        private float _drawnAt = -1f;

        /// <summary>Where its bubble stood when it was last drawn, and when.</summary>
        internal void Drew(Box bubble, float now) => (_bubble, _drawnAt) = (bubble, now);

        /// <summary>The open bubble as last drawn.</summary>
        internal Box? Open => Shown >= 0 && _drawnAt >= 0f ? _bubble : (Box?)null;

        /// <summary>The bubble a finger may have touched instead of what lies under it: the open one, or one just let go.</summary>
        internal Box? Covers(float now) => _drawnAt >= 0f && now - _drawnAt < 0.3f ? _bubble : (Box?)null;
    }

    /// <summary>The chests of a mini-game's own bar as its page drew them this frame, and their tooltip (<see cref="MiniGameStagesCard.BarTip"/>).</summary>
    public sealed class BarChests
    {
        public RewardTip Tip { get; } = new RewardTip();

        internal MiniGameKind Kind { get; set; }

        /// <summary>Each chest's box and its row in the stages popup.</summary>
        internal List<(Box Box, int Row)> Boxes { get; } = new List<(Box, int)>();

        /// <summary>Since when the page shows them without a break (<see cref="RewardTips.Warm"/> asks for what they hold at its start).</summary>
        internal float Since { get; set; } = -1f;

        /// <summary>The chests' boxes as the last frame's page had them, for the review frames.</summary>
        internal Box[] Drawn { get; set; } = Array.Empty<Box>();
    }

    /// <summary>
    /// The reward cards' press and tooltip (the kit's <see cref="RewardTipLook"/>; the owner's word and recording of 2026-12-25), shared by the
    /// mini-games' stages popup, Bloom Rewards and the chests on the mini-games' bars.
    /// </summary>
    internal static class RewardTips
    {
        /// <summary>What of a card takes a finger (<see cref="RewardTipLook.Touch"/>): none of a card that shows less than a finger needs.</summary>
        public static Box? Touch(IPainter p, Box row, Box view, RewardTip tip) => RewardTipLook.Touch(row, view, tip.Open, p.U(DesignTokens.Size.TouchMin));

        /// <summary>
        /// A card's size under the finger (<see cref="HomePromo.PressScale"/>), <paramref name="since"/> seconds after its popup opened: a finger
        /// that lifted before that pressed something else. Nothing under a tooltip's bubble looks pressed.
        /// </summary>
        public static float Press(IPainter p, Box touch, float since, RewardTip tip, float now)
        {
            float lifted = p.Released(touch);
            if (tip.Covers(now) is Box over && (p.Pressed(over) || p.Released(over) >= 0f))
            {
                return 1f;
            }

            return HomePromo.PressScale(p.Pressed(touch), lifted < since ? lifted : -1f);
        }

        /// <summary>
        /// The open tooltip of <paramref name="tip"/> and the one going, each laid out by <paramref name="layout"/> and filled by
        /// <paramref name="content"/> for its card; the open one takes the taps on it and goes.
        /// </summary>
        public static void Draw(IPainter p, RewardTip tip, float now, Func<int, RewardTipRegions> layout, Action<int, RewardTipRegions> content)
        {
            if (tip.Gone >= 0 && now - tip.GoneAt < RewardTipLook.CloseSeconds)
            {
                (float scale, float alpha) = RewardTipLook.Close(now - tip.GoneAt);
                Bubble(p, layout(tip.Gone), scale, alpha, tip.Gone, content);
            }

            if (tip.Shown >= 0)
            {
                RewardTipRegions t = layout(tip.Shown);
                tip.Drew(t.Bubble, now);
                Bubble(p, t, RewardTipLook.Open(now - tip.At), 1f, tip.Shown, content);
                p.Hit(t.Bubble, () => tip.Close(now));
            }
        }

        /// <summary>
        /// Asks ahead for the pictures of what a chest holds, so that its first tooltip never waits for one: idle work for the first
        /// <see cref="WarmSeconds"/> of the page or the popup that shows the chest (<paramref name="since"/>).
        /// </summary>
        public static void Warm(IPainter p, float since, Func<IEnumerable<IReadOnlyList<RewardCards.Item>?>> chests)
        {
            if (since < WarmSeconds && p is IPictureWarmer warmer && warmer.WarmsPictures)
            {
                float side = p.U(RewardTipLook.Icon);
                warmer.Warm(() =>
                {
                    foreach (IReadOnlyList<RewardCards.Item>? held in chests())
                    {
                        foreach (RewardCards.Item item in held ?? Array.Empty<RewardCards.Item>())
                        {
                            item.Draw(p, new Box(0f, 0f, side, side));
                        }
                    }
                });
            }
        }

        private const float WarmSeconds = 2f;

        private static void Bubble(IPainter p, RewardTipRegions t, float scale, float alpha, int index, Action<int, RewardTipRegions> content)
        {
            float u = t.Tail / RewardTipLook.Tail, radius = RewardTipLook.Radius * u, stroke = RewardTipLook.Stroke * u;
            Box b = t.Bubble;
            p.Mark("ui.reward.tip");
            p.PushAlpha(alpha);
            p.PushTransform(0f, 0f, scale, t.TailX, t.TipY);
            // The tail is a turned square: in the line under the bubble, its face over the seam. Its corner stands out by the tail's length.
            float side = t.Tail * 1.42f, inner = side - (2f * stroke);
            float edge = t.TailEdge, face = t.Below ? edge + (stroke * 0.42f) : edge - (stroke * 0.42f);
            p.FillRound(b.Offset(0f, RewardTipLook.Shadow * u), radius, C.GardenShadow.WithAlpha(0.28f));
            p.PushRotate(45f, t.TailX, edge);
            p.FillRound(Box.FromCenter(t.TailX, edge, side, side), 5f * u, C.RewardTipLine);
            p.PopTransform();
            p.FillRound(b, radius, C.RewardTipLine);
            p.FillRound(b.Inset(stroke), radius - stroke, C.RewardTipFace);
            p.PushRotate(45f, t.TailX, face);
            p.FillRound(Box.FromCenter(t.TailX, face, inner, inner), 3f * u, C.RewardTipFace);
            p.PopTransform();
            content(index, t);
            p.PopTransform();
            p.PopAlpha();
        }

        private static float LetterScale(IPainter p) => p.U(RewardTipLook.Line) * RewardTipLook.Letters / p.U(NavigationSkin.Balance.Size);

        /// <summary>The layout of <paramref name="words"/> (its lines parted by "|") on a card at <paramref name="card"/>.</summary>
        public static RewardTipRegions Words(IPainter p, string words, Box card, Box room, bool onCard = true)
        {
            string[] lines = words.Split('|');
            float wide = 0f;
            foreach (string line in lines)
            {
                wide = Math.Max(wide, p.MeasureText(line, NavigationSkin.Balance, LetterScale(p)));
            }

            return RewardTipLook.Words(card, room, p.U(1f), wide, lines.Length, onCard);
        }

        /// <summary>The words on their bubble, in the game's letters in the line's ink.</summary>
        public static void WordsOn(IPainter p, string words, RewardTipRegions t)
        {
            string[] lines = words.Split('|');
            p.Mark("font.shop");
            TextLook ink = TextLook.Plain(C.RewardTipInk);
            for (int i = 0; i < lines.Length && i < t.Lines.Length; i++)
            {
                p.Text(lines[i], t.Lines[i].CenterX, t.Lines[i].CenterY, NavigationSkin.Balance, C.RewardTipInk, t.Lines[i].Width * 1.02f, LetterScale(p), ink);
            }
        }

        /// <summary>A chest's rewards on their bubble: each its picture with its count over its foot, a "+" between two in a row.</summary>
        public static void RewardsOn(IPainter p, IReadOnlyList<RewardCards.Item> rewards, RewardTipRegions t)
        {
            for (int i = 0; i < rewards.Count && i < t.Icons.Length; i++)
            {
                rewards[i].Draw(p, t.Icons[i]);
                RewardCards.Count(p, rewards[i].Count, t.Counts[i]);
            }

            TextLook letters = NavigationSkin.TitleLetters;
            foreach (Box plus in t.Pluses)
            {
                p.Text("+", plus.CenterX, plus.CenterY, OfferLook.CountType, letters.FillTop, plus.Width * 1.5f, plus.Height * 1.1f / p.U(OfferLook.CountType.Size), letters);
            }
        }

        /// <summary>What a card's tooltip says: what wins it (<paramref name="what"/> "stage" or "level", its <paramref name="number"/>), or that it is taken.</summary>
        public static string Said(string what, int number, int rewards, bool taken) =>
            taken ? PlaytestText.T("rewardtip.claimed") : PlaytestText.F("rewardtip." + what + (rewards > 1 ? "_many" : string.Empty), NumberText.Group(number));
    }
}
