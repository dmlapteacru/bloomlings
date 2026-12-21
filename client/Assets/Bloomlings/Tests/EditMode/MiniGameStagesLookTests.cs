using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The mini-games' stages popup (the owner's word of 2026-12-16: a tap on the progress bar shows every stage of the game; since
    /// 2026-12-21 Bloom Rewards' cream card with the pass' rows): the stages up the well from the first at the bottom to the chest
    /// at the top, each node on its row, the states, the gold cards, and the view following the gold to the current stage.
    /// </summary>
    public class MiniGameStagesLookTests
    {
        private static readonly (float Width, float Height, Insets Insets)[] Phones =
        {
            (1080f, 2340f, new Insets(110f, 63f)),
            (1080f, 1920f, new Insets(0f, 0f)),
            (1080f, 2520f, new Insets(120f, 60f)),
            (1440f, 3200f, new Insets(140f, 80f)),
            (1536f, 2048f, new Insets(0f, 0f)),
        };

        [Test]
        public void TheStages_RunUpTheWell_FromTheFirst_ToTheChestAtTheTop_AboutFourAScreen()
        {
            foreach ((float width, float height, Insets insets) in Phones)
            {
                string at = width + "×" + height;
                BloomRewardsRegions r = MiniGameStagesLook.Layout(width, height, insets, 6);
                Assert.That(r.Card.Height, Is.EqualTo(height * MiniGameStagesLook.ScreenShare).Within(2f), at + ": the popup three quarters of the screen");
                Assert.That(r.Sign.Top, Is.GreaterThanOrEqualTo(insets.Top), at + ": the sign in the safe area");
                Assert.That(r.Card.Bottom, Is.LessThanOrEqualTo(height - insets.Bottom), at);
                Assert.That(r.Rows.Count, Is.EqualTo(6));
                Assert.That(r.Pill.Top, Is.GreaterThan(r.Sign.Bottom - 1f), at + ": the time left under the sign");
                Assert.That(r.Pill.Bottom, Is.LessThan(r.Well.Top), at + ": over the well");
                Assert.That(r.Well.Bottom, Is.LessThan(r.Card.Bottom), at);
                Assert.That(r.Rows[0].Height * 3f, Is.LessThan(r.View.Height), at + ": at least three cards a screen");
                Assert.That(r.MaxScroll, Is.GreaterThan(0f), at + ": six stages scroll");
                Assert.That(r.Rows[0].Bottom, Is.LessThan(r.View.Bottom), at + ": the first stage at the bottom, unscrolled");
                for (int i = 0; i < 6; i++)
                {
                    Assert.That(r.Rows[i].Left, Is.GreaterThan(r.Nodes[i].Right), at + ": the card clear of the dots");
                    Assert.That(r.Rows[i].Right, Is.LessThan(r.Well.Right), at + ": and of the well's side");
                    Assert.That(r.Nodes[i].CenterY, Is.EqualTo(r.Rows[i].CenterY).Within(0.01f), at + ": the node at its card's middle");
                    if (i > 0)
                    {
                        Assert.That(r.Rows[i].Bottom, Is.LessThan(r.Rows[i - 1].Top), at + ": stage " + (i + 1) + " above stage " + i);
                    }
                }

                Assert.That(r.Track.Top, Is.EqualTo(r.Nodes[5].CenterY).Within(0.01f), at + ": the track from the last node");
                Assert.That(r.Track.Bottom, Is.EqualTo(r.Nodes[0].CenterY).Within(0.01f), at + ": down to the first");
            }
        }

        [Test]
        public void ThreeStages_MakeTheCardOnlyAsTallAsTheyNeed_WithNoScroll()
        {
            foreach ((float width, float height, Insets insets) in Phones)
            {
                string at = width + "×" + height;
                BloomRewardsRegions r = MiniGameStagesLook.Layout(width, height, insets, 3);
                Assert.That(r.Card.Height, Is.LessThan((height * MiniGameStagesLook.ScreenShare) + 1f), at);
                if (height / width > 1.7f)
                {
                    Assert.That(r.MaxScroll, Is.EqualTo(0f).Within(0.01f), at + ": a phone shows all three (a squat tablet scrolls)");
                    Assert.That(r.Rows[2].Top, Is.GreaterThan(r.View.Top - 0.5f), at + ": the chest's card whole");
                }

                Assert.That(r.Rows[0].Bottom, Is.LessThan(r.View.Bottom + 0.5f), at + ": and the first");
                Assert.That(r.Sign.Top, Is.GreaterThanOrEqualTo(insets.Top), at);
                Assert.That(r.Card.Bottom, Is.LessThanOrEqualTo(height - insets.Bottom), at);
            }
        }

        [Test]
        public void AScroll_MovesTheStagesDown_UpToTheChestAtTheTop()
        {
            var insets = new Insets(110f, 63f);
            BloomRewardsRegions At(float scroll) => MiniGameStagesLook.Layout(1080f, 2340f, insets, 6, scroll);
            BloomRewardsRegions r = At(0f);
            BloomRewardsRegions top = At(r.MaxScroll);
            Assert.That(top.Rows[0].Top - r.Rows[0].Top, Is.EqualTo(r.MaxScroll).Within(0.01f), "the stages move down by the scroll");
            Assert.That(top.Rows[5].Top, Is.GreaterThanOrEqualTo(top.View.Top), "the chest's card in view at the top");
            Assert.That(At(r.MaxScroll * 3f).Rows[0].Top, Is.EqualTo(top.Rows[0].Top).Within(0.01f), "no further than the top");
            Assert.That(At(-100f).Rows[0].Top, Is.EqualTo(r.Rows[0].Top).Within(0.01f), "no further than the bottom");

            Assert.That(MiniGameStagesLook.Focus(r, 0), Is.EqualTo(0f), "the first stage: the list's bottom");
            Assert.That(MiniGameStagesLook.Focus(r, 5), Is.EqualTo(r.MaxScroll).Within(0.01f), "the chest: the list's top");
            Assert.That(MiniGameStagesLook.Focus(r, 6), Is.EqualTo(r.MaxScroll).Within(0.01f), "every stage done: the chest");
            float middle = MiniGameStagesLook.Focus(r, 3);
            Assert.That(At(middle).Rows[3].Top, Is.GreaterThanOrEqualTo(r.View.Top), "a middle stage in view");
            Assert.That(At(middle).Rows[3].Bottom, Is.LessThanOrEqualTo(r.View.Bottom));

            Assert.That(MiniGameStagesLook.Following(r, 3, 0f), Is.EqualTo(0f), "the view at the bottom on opening");
            Assert.That(MiniGameStagesLook.Following(r, 3, 5f), Is.EqualTo(middle).Within(0.01f), "then up to the current stage with the gold");
        }

        [Test]
        public void EachStage_IsDone_TheOneBeingPlayed_OrAhead_AndGoldForTheOnePlayedAndTheChest()
        {
            Assert.That(MiniGameStagesLook.State(1, 2), Is.EqualTo(BloomRowState.Claimed));
            Assert.That(MiniGameStagesLook.State(2, 2), Is.EqualTo(BloomRowState.Current));
            Assert.That(MiniGameStagesLook.State(3, 2), Is.EqualTo(BloomRowState.Later));
            Assert.That(MiniGameStagesLook.State(0, 0), Is.EqualTo(BloomRowState.Current), "nothing done: the first is played");
            Assert.That(MiniGameStagesLook.State(5, 6), Is.EqualTo(BloomRowState.Claimed), "every stage done");
            for (int i = 0; i < 6; i++)
            {
                Assert.That(MiniGameStagesLook.Gold(i, 2, 6), Is.EqualTo(i == 2 || i == 5), "stage " + (i + 1));
            }
        }

        [Test]
        public void TheGold_ClimbsToTheDivider_OrToTheChestOnceEveryStageIsDone()
        {
            BloomRewardsRegions r = MiniGameStagesLook.Layout(1080f, 2340f, new Insets(110f, 63f), 6);
            Assert.That(BloomRewardsLook.Fill(r, 0, 5f), Is.Null, "no gold while nothing is done");
            Box full = BloomRewardsLook.Fill(r, 3, 5f)!.Value;
            Assert.That(full.Top, Is.EqualTo(BloomRewardsLook.LineAt(r.Rows, 3)!.Value).Within(0.5f), "up to the divider");
            Assert.That(full.Bottom, Is.EqualTo(r.Nodes[0].CenterY).Within(0.01f), "from the first node");
            Assert.That(BloomRewardsLook.Fill(r, 6, 5f)!.Value.Top, Is.EqualTo(r.Nodes[5].CenterY).Within(0.01f), "up to the chest");
            float last = r.Track.Bottom;
            for (float t = 0.02f; t <= BloomRewardsLook.ClimbSeconds; t += 0.05f)
            {
                float top = BloomRewardsLook.Fill(r, 3, t)!.Value.Top;
                Assert.That(top, Is.LessThanOrEqualTo(last), "the gold only climbs");
                last = top;
            }
        }
    }
}
