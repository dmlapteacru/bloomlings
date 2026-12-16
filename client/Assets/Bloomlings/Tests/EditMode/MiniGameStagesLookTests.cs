using System;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The mini-games' stages popup (the owner's word of 2026-12-16: a tap on the progress bar shows every stage of the game):
    /// the stages up the well from the first at the bottom to the chest at the top, each node on its row, the states, the
    /// green climbing the groove to the stage being played, and a big card's parts (the reward big in its middle).
    /// </summary>
    public class MiniGameStagesLookTests
    {
        private static readonly (float Width, float Height, Insets Insets)[] Phones =
        {
            (1080f, 2340f, new Insets(110f, 63f)),
            (1080f, 1920f, new Insets(0f, 0f)),
            (1080f, 2520f, new Insets(120f, 60f)),
            (1440f, 3200f, new Insets(140f, 80f)),
        };

        private static MiniGameStagesRegions Layout(float width, float height, Insets insets, int count, out Box body)
        {
            CardRegions card = ScreenLayout.Card(width, height, insets, MiniGameStagesLook.ContentUnits(width, height, insets));
            Assert.That(card.Card.Height, Is.EqualTo(height * MiniGameStagesLook.ScreenShare).Within(1f), "the popup three quarters of the screen");
            body = card.Body;
            return MiniGameStagesLook.Layout(body, DesignTokens.ScaleFor(width, height), count);
        }

        [Test]
        public void TheStages_RunUpTheWell_FromTheFirst_ToTheChestAtTheTop_AboutFourAScreen()
        {
            foreach ((float width, float height, Insets insets) in Phones)
            {
                MiniGameStagesRegions r = Layout(width, height, insets, 6, out Box body);
                Assert.That(r.Rows.Length, Is.EqualTo(6));
                Assert.That(r.Timer.Top, Is.GreaterThanOrEqualTo(body.Top), "the time left at the body's top");
                Assert.That(r.Timer.Bottom, Is.LessThan(r.Well.Top), "the time left over the well");
                Assert.That(r.Well.Bottom, Is.LessThanOrEqualTo(body.Bottom + 0.5f), "the well fits the card on " + width + "×" + height);
                Assert.That(r.View.Top, Is.GreaterThan(r.Well.Top).And.LessThan(r.Well.Bottom), "the view inside the well");
                Assert.That(r.Rows[0].Height * 4f, Is.LessThan(r.View.Height), "a little over four cards a screen");
                Assert.That(r.Rows[0].Height * 5f, Is.GreaterThan(r.View.Height), "not five");
                Assert.That(r.MaxScroll, Is.GreaterThan(0f), "six stages scroll");
                Assert.That(r.Rows[0].Bottom, Is.LessThan(r.View.Bottom), "the first stage at the bottom, unscrolled");
                for (int i = 0; i < 6; i++)
                {
                    Assert.That(r.Rows[i].Height, Is.EqualTo(r.Rows[0].Height).Within(0.01f), "every card one size");
                    Assert.That(r.Rows[i].Left, Is.GreaterThan(r.Nodes[i].Right + (10f * DesignTokens.ScaleFor(width, height))), "the card clear of the dots");
                    Assert.That(r.Rows[i].Right, Is.LessThan(r.Well.Right - (10f * DesignTokens.ScaleFor(width, height))), "and of the well's side");
                    Assert.That(r.Nodes[i].CenterY, Is.EqualTo(r.Rows[i].CenterY).Within(0.01f), "the node at its card's middle");
                    if (i > 0)
                    {
                        Assert.That(r.Rows[i].Bottom, Is.LessThan(r.Rows[i - 1].Top), "stage " + (i + 1) + " above stage " + i);
                    }
                }

                Assert.That(r.Track.Top, Is.EqualTo(r.Nodes[5].CenterY).Within(0.01f), "the groove from the last node");
                Assert.That(r.Track.Bottom, Is.EqualTo(r.Nodes[0].CenterY).Within(0.01f), "down to the first");
            }
        }

        [Test]
        public void AScroll_MovesTheStagesDown_UpToTheChestAtTheTop()
        {
            MiniGameStagesRegions r = Layout(1080f, 2340f, new Insets(110f, 63f), 6, out Box body);
            float unit = DesignTokens.ScaleFor(1080f, 2340f);
            MiniGameStagesRegions top = MiniGameStagesLook.Layout(body, unit, 6, r.MaxScroll);
            Assert.That(top.Rows[0].Top - r.Rows[0].Top, Is.EqualTo(r.MaxScroll).Within(0.01f), "the stages move down by the scroll");
            Assert.That(top.Rows[5].Top, Is.GreaterThanOrEqualTo(top.View.Top), "the chest's card in view at the top");
            Assert.That(MiniGameStagesLook.Layout(body, unit, 6, r.MaxScroll * 3f).Rows[0].Top, Is.EqualTo(top.Rows[0].Top).Within(0.01f), "no further than the top");
            Assert.That(MiniGameStagesLook.Layout(body, unit, 6, -100f).Rows[0].Top, Is.EqualTo(r.Rows[0].Top).Within(0.01f), "no further than the bottom");

            Assert.That(MiniGameStagesLook.Focus(r, 0), Is.EqualTo(0f), "the first stage: the list's bottom");
            Assert.That(MiniGameStagesLook.Focus(r, 5), Is.EqualTo(r.MaxScroll).Within(0.01f), "the chest: the list's top");
            float middle = MiniGameStagesLook.Focus(r, 3);
            Box card = MiniGameStagesLook.Layout(body, unit, 6, middle).Rows[3];
            Assert.That(card.CenterY, Is.EqualTo(r.View.CenterY).Within(0.5f), "a middle stage brought to the view's middle");

            Assert.That(MiniGameStagesLook.Following(r, 3, 0f), Is.EqualTo(0f), "the view at the bottom on opening");
            Assert.That(MiniGameStagesLook.Following(r, 3, 5f), Is.EqualTo(middle).Within(0.01f), "then up to the current stage with the green");
        }

        [Test]
        public void EachStage_IsDone_TheOneBeingPlayed_OrAhead()
        {
            Assert.That(MiniGameStagesLook.State(0, 2), Is.EqualTo(StageRowState.Done));
            Assert.That(MiniGameStagesLook.State(1, 2), Is.EqualTo(StageRowState.Done));
            Assert.That(MiniGameStagesLook.State(2, 2), Is.EqualTo(StageRowState.Current));
            Assert.That(MiniGameStagesLook.State(3, 2), Is.EqualTo(StageRowState.Later));
            Assert.That(MiniGameStagesLook.State(0, 0), Is.EqualTo(StageRowState.Current), "nothing done: the first is played");
            Assert.That(MiniGameStagesLook.State(5, 6), Is.EqualTo(StageRowState.Done), "every stage done");
        }

        [Test]
        public void TheGreen_ClimbsToTheStageBeingPlayed_QuickThenSettling()
        {
            MiniGameStagesRegions r = Layout(1080f, 2340f, new Insets(110f, 63f), 6, out _);
            float end = MiniGameStagesLook.FillDelay + MiniGameStagesLook.FillSeconds;
            Assert.That(MiniGameStagesLook.Fill(r, 0, end + 1f), Is.Null, "no green while nothing is done");
            Assert.That(MiniGameStagesLook.Fill(r, 3, MiniGameStagesLook.FillDelay * 0.5f), Is.Null, "none before it starts");

            Box? full = MiniGameStagesLook.Fill(r, 3, end + 1f);
            Assert.That(full, Is.Not.Null);
            Assert.That(full!.Value.Top, Is.EqualTo(r.Nodes[3].CenterY).Within(0.01f), "up to the current stage's node");
            Assert.That(full.Value.Bottom, Is.EqualTo(r.Nodes[0].CenterY).Within(0.01f), "from the first node");
            Assert.That(MiniGameStagesLook.Fill(r, 6, end + 1f)!.Value.Top, Is.EqualTo(r.Nodes[5].CenterY).Within(0.01f), "up to the chest once every stage is done");

            float last = r.Nodes[0].CenterY;
            for (float t = MiniGameStagesLook.FillDelay + 0.02f; t <= end; t += 0.05f)
            {
                float top = MiniGameStagesLook.Fill(r, 3, t)!.Value.Top;
                Assert.That(top, Is.LessThanOrEqualTo(last), "the green only climbs");
                last = top;
            }

            Assert.That(MiniGameStagesLook.FillShare(MiniGameStagesLook.FillDelay + (MiniGameStagesLook.FillSeconds / 2f)), Is.GreaterThan(0.5f), "quick first, then settling");
        }

        [Test]
        public void ADoneNode_PopsAsTheGreenPassesIt()
        {
            float previous = -1f;
            for (int k = 1; k <= 4; k++)
            {
                float at = MiniGameStagesLook.PassedAt(k, 4, 6);
                Assert.That(at, Is.GreaterThan(previous), "node " + k + " later than the one under it");
                Assert.That(MiniGameStagesLook.FillShare(at), Is.EqualTo(k / 4f).Within(1e-3f), "the green at node " + k + " then");
                previous = at;
            }

            Assert.That(MiniGameStagesLook.PassedAt(0, 4, 6), Is.EqualTo(0f), "the first node at once");
            Assert.That(MiniGameStagesLook.NodePop(-0.1f), Is.EqualTo(1f));
            Assert.That(MiniGameStagesLook.NodePop(MiniGameStagesLook.NodePopSeconds / 2f), Is.EqualTo(1f + MiniGameStagesLook.NodePopGrowth).Within(1e-4f));
            Assert.That(MiniGameStagesLook.NodePop(MiniGameStagesLook.NodePopSeconds), Is.EqualTo(1f));
            Assert.That(MiniGameStagesLook.Breath(0f), Is.EqualTo(1f).Within(1e-4f));
            Assert.That(MiniGameStagesLook.Breath(MiniGameStagesLook.BreathSeconds / 2f), Is.EqualTo(1f + MiniGameStagesLook.BreathGrowth).Within(1e-4f));
        }

        [Test]
        public void ACard_ShowsItsRewardBigInTheMiddle_ItsAmountUnder_AndTheCheckOnceClaimed()
        {
            foreach (Box row in new[] { new Box(200f, 1000f, 820f, 1236f), new Box(200f, 1000f, 800f, 1380f) })
            {
                StageRowParts plain = MiniGameStagesLook.Row(row);
                Assert.That(plain.Icon.CenterX, Is.EqualTo(row.CenterX).Within(0.01f), "the reward in the middle");
                Assert.That(plain.Icon.Height, Is.GreaterThanOrEqualTo(Math.Min(row.Height * 0.5f, row.Width * 0.33f)), "big");
                Assert.That(plain.Icon.Top, Is.GreaterThan(row.Top));
                Assert.That(plain.Amount.Top, Is.GreaterThanOrEqualTo(plain.Icon.Bottom - 2f), "the amount under it");
                Assert.That(plain.Amount.Bottom, Is.LessThan(row.Bottom));
                Assert.That(plain.Amount.CenterX, Is.EqualTo(row.CenterX).Within(0.01f));
                Assert.That(plain.Badge.Left, Is.GreaterThan(plain.Icon.Right), "the padlock clear of the reward");
                Assert.That(plain.Badge.Left, Is.GreaterThan(plain.Amount.Right), "and of the amount");
                Assert.That(plain.Badge.Contains(row.Right, row.Bottom), Is.True, "on the bottom right corner");
                Assert.That(plain.Badge.CenterX, Is.LessThan(row.Right), "mostly on the card");
                Assert.That(plain.Badge.CenterY, Is.LessThan(row.Bottom));
                Assert.That(plain.Check.CenterX, Is.EqualTo(row.CenterX).Within(0.01f), "the check in the middle");
                Assert.That(plain.Check.CenterY, Is.EqualTo(row.CenterY).Within(0.01f));
                Assert.That(plain.Check.Height, Is.LessThan(row.Height));
            }
        }
    }
}
