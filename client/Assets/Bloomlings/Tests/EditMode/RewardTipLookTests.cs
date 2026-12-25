using System.Linq;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The tooltip of a reward card and of a chest on a bar (the owner's word and recording of 2026-12-25): the words over a card, a chest's
    /// rewards under it, each on the other side where it has no room, inside the room, the tail on what was tapped; how it pops out and goes;
    /// what of a card takes a finger; and the shut chest in a card's middle.
    /// </summary>
    public class RewardTipLookTests
    {
        private static readonly Box Room = new Box(60f, 500f, 1020f, 2050f);

        private static Box Card(float top) => new Box(340f, top, 930f, top + 250f);

        [Test]
        public void ACardsWords_StandOverIt_WithTheTailOnIt()
        {
            Box card = Card(1200f);
            RewardTipRegions t = RewardTipLook.Words(card, Room, 1f, 320f, 2);
            Assert.That(t.Below, Is.False);
            Assert.That(t.Bubble.Bottom, Is.InRange(card.Top, card.Top + 20f));
            Assert.That(t.TipY, Is.GreaterThan(card.Top).And.LessThan(card.CenterY));
            Assert.That(t.TailX, Is.EqualTo(card.CenterX).Within(0.5f));
            Assert.That(t.Lines.Length, Is.EqualTo(2));
            Assert.That(t.Lines.All(line => line.Within(t.Bubble) && line.Width >= 320f), Is.True);
            Assert.That(t.Lines[1].Top, Is.GreaterThanOrEqualTo(t.Lines[0].Bottom - 0.5f));
        }

        [Test]
        public void ACardAtTheRoomsTop_HasItsWordsUnderIt()
        {
            RewardTipRegions t = RewardTipLook.Words(Card(Room.Top + 10f), Room, 1f, 320f, 2);
            Assert.That(t.Below, Is.True);
            Assert.That(t.Bubble.Within(Room), Is.True);
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        public void AChestsRewards_HangUnderIt_JoinedByPluses(int n)
        {
            Box card = Card(1000f);
            RewardTipRegions t = RewardTipLook.Rewards(card, Room, 1f, n);
            Assert.That(t.Below, Is.True);
            Assert.That(t.TipY, Is.LessThan(card.Bottom).And.GreaterThan(card.CenterY));
            Assert.That(t.Bubble.Top, Is.GreaterThan(card.Bottom), "the card's padlock at its corner clear of it");
            Assert.That(t.Bubble.Within(Room), Is.True);
            Assert.That(t.Icons.Length, Is.EqualTo(n));
            Assert.That(t.Counts.Length, Is.EqualTo(n));
            int rows = t.Icons.Select(i => i.Top).Distinct().Count();
            Assert.That(rows, Is.EqualTo(n <= 3 ? 1 : 2));
            Assert.That(t.Pluses.Length, Is.EqualTo(n - rows), "a plus between two in a row, none at a row's end");
            Assert.That(t.Icons.Concat(t.Pluses).All(b => b.Within(t.Bubble)), Is.True);
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    Assert.That(t.Icons[i].Overlaps(t.Icons[j]), Is.False);
                }
            }
        }

        [Test]
        public void AChestAtTheRoomsFoot_HasItsRewardsOverIt()
        {
            RewardTipRegions t = RewardTipLook.Rewards(Card(Room.Bottom - 260f), Room, 1f, 3);
            Assert.That(t.Below, Is.False);
            Assert.That(t.Bubble.Within(Room), Is.True);
        }

        [Test]
        public void AChestOnABar_StaysClearOfItsBubble_AtTheRoomsEdgeToo()
        {
            var chest = new Box(850f, 520f, 1000f, 660f);
            foreach (RewardTipRegions t in new[] { RewardTipLook.Rewards(chest, Room, 1f, 3), RewardTipLook.Words(chest, Room, 1f, 320f, 1, card: false) })
            {
                Assert.That(t.Below, Is.True);
                Assert.That(t.Bubble.Top, Is.GreaterThan(chest.Bottom));
                Assert.That(t.Bubble.Within(Room), Is.True);
                Assert.That(t.TailX, Is.InRange(chest.Left, chest.Right));
                Assert.That(t.TailX, Is.LessThan(t.Bubble.Right - RewardTipLook.Radius), "the tail clear of the corner");
            }
        }

        [Test]
        public void ItPopsOutOfItsTail_ALittleTooBig_ThenItself_AndShrinksAway()
        {
            Assert.That(RewardTipLook.Open(0f), Is.LessThan(0.5f));
            Assert.That(Enumerable.Range(0, 30).Max(i => RewardTipLook.Open(i / 100f)), Is.InRange(1.05f, 1.1f));
            Assert.That(RewardTipLook.Open(RewardTipLook.OpenSeconds), Is.EqualTo(1f));
            Assert.That(RewardTipLook.Close(0f), Is.EqualTo((1f, 1f)));
            Assert.That(RewardTipLook.Close(RewardTipLook.CloseSeconds).Alpha, Is.EqualTo(0f).Within(0.001f));
            float last = 1f;
            for (int i = 1; i <= 12; i++)
            {
                float scale = RewardTipLook.Close(i / 100f).Scale;
                Assert.That(scale, Is.LessThan(last));
                last = scale;
            }
        }

        [Test]
        public void ATappedCardsPadlock_SwaysSoftly_AndDiesAway()
        {
            Assert.That(RewardTipLook.Sway(0f), Is.EqualTo((0f, 1f)));
            Assert.That(RewardTipLook.Sway(RewardTipLook.SwaySeconds), Is.EqualTo((0f, 1f)));
            const float frame = 1f / 60f;
            float[] turns = Enumerable.Range(0, 73).Select(i => RewardTipLook.Sway(i * frame).Turn).ToArray();
            Assert.That(turns.Max(), Is.GreaterThan(9f), "it can be seen");
            Assert.That(turns.Min(), Is.LessThan(-5f), "to the other side too");
            Assert.That(turns.Skip(54).Max(t => System.Math.Abs(t)), Is.LessThan(1.2f), "dying away");
            Assert.That(Enumerable.Range(1, turns.Length - 1).Max(i => System.Math.Abs(turns[i] - turns[i - 1])), Is.LessThan(3.4f), "softly: a few degrees a frame at most");
            Assert.That(Enumerable.Range(1, turns.Length - 1).Count(i => turns[i - 1] * turns[i] < 0f), Is.InRange(3, 4), "two swings and a half in more than a second");
        }

        [Test]
        public void TappedAgain_ThePadlockSwaysOn_FromWhereItWas()
        {
            float was = RewardTipLook.Sway(0.1f).Turn;
            Assert.That(RewardTipLook.Sway(0f, was).Turn, Is.EqualTo(was).Within(0.01f));
            Assert.That(RewardTipLook.Sway(0.35f, was).Turn, Is.EqualTo(RewardTipLook.Sway(0.35f).Turn).Within(0.01f));
        }

        [Test]
        public void OnlyWhatShowsOfACard_ClearOfTheBubble_TakesAFinger()
        {
            var view = new Box(100f, 600f, 1000f, 2000f);
            Assert.That(RewardTipLook.Touch(Card(1000f), view, null, 132f), Is.EqualTo((Box?)Card(1000f)));
            Assert.That(RewardTipLook.Touch(Card(1950f), view, null, 132f), Is.Null, "a sliver takes none");
            Box? cut = RewardTipLook.Touch(Card(1000f), view, new Box(400f, 940f, 800f, 1060f), 132f);
            Assert.That(cut, Is.EqualTo((Box?)new Box(340f, 1060f, 930f, 1250f)));
            Assert.That(RewardTipLook.Touch(Card(1000f), view, new Box(400f, 1240f, 800f, 1400f), 132f), Is.EqualTo((Box?)new Box(340f, 1000f, 930f, 1240f)));
            Assert.That(RewardTipLook.Touch(Card(1000f), view, new Box(400f, 1080f, 800f, 1190f), 132f), Is.Null);
        }

        [Test]
        public void AChestsTouch_KeepsItsSize_InsideTheBarsRoom()
        {
            var bar = new Box(110f, 295f, 970f, 500f);
            Assert.That(RewardTipLook.Inside(new Box(835f, 270f, 985f, 405f), bar), Is.EqualTo(new Box(820f, 295f, 970f, 430f)));
            Assert.That(RewardTipLook.Inside(new Box(300f, 310f, 440f, 445f), bar), Is.EqualTo(new Box(300f, 310f, 440f, 445f)));
            Assert.That(RewardTipLook.Inside(new Box(300f, 200f, 440f, 600f), bar).Height, Is.EqualTo(bar.Height), "no bigger than the room");
        }

        [Test]
        public void AShutChest_StandsInItsCardsMiddle()
        {
            Box card = Card(1000f);
            foreach (ChestRig rig in ChestRig.All)
            {
                Box box = ChestOpening.RestIn(rig, card, 0.74f);
                (float head, float foot) = ChestOpening.RestSpan(rig);
                float top = box.Top + (head * box.Height), bottom = box.Top + (foot * box.Height);
                Assert.That((top + bottom) / 2f, Is.EqualTo(card.CenterY).Within(0.5f));
                Assert.That(bottom - top, Is.EqualTo(0.74f * card.Height).Within(0.5f));
                Assert.That(ChestOpening.AtRest(rig, box).Y, Is.EqualTo(bottom).Within(0.5f), "its foot where the page's chest stands");
            }
        }
    }
}
