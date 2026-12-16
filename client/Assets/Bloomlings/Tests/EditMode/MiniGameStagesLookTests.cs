using System;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The mini-games' stages popup (the owner's word of 2026-12-16: a tap on the progress bar shows every stage of the game):
    /// the stages up the well from the first at the bottom to the chest at the top, each node on its row, the states, the
    /// green climbing the groove to the stage being played, and a row's parts.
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
            body = ScreenLayout.Card(width, height, insets, MiniGameStagesLook.ContentUnits(count)).Body;
            return MiniGameStagesLook.Layout(body, DesignTokens.ScaleFor(width, height), count);
        }

        [Test]
        public void TheStages_RunUpTheWell_FromTheFirst_ToTheChestAtTheTop()
        {
            foreach ((float width, float height, Insets insets) in Phones)
            {
                MiniGameStagesRegions r = Layout(width, height, insets, 6, out Box body);
                Assert.That(r.Rows.Length, Is.EqualTo(6));
                Assert.That(r.Timer.Top, Is.GreaterThanOrEqualTo(body.Top), "the time left at the body's top");
                Assert.That(r.Timer.Bottom, Is.LessThan(r.Well.Top), "the time left over the well");
                Assert.That(r.Well.Bottom, Is.LessThanOrEqualTo(body.Bottom + 0.5f), "the well fits the card on " + width + "×" + height);
                for (int i = 0; i < 6; i++)
                {
                    Assert.That(r.Rows[i].Top, Is.GreaterThan(r.Well.Top).And.LessThan(r.Well.Bottom), "row " + i + " in the well");
                    Assert.That(r.Rows[i].Bottom, Is.LessThan(r.Well.Bottom));
                    Assert.That(r.Rows[i].Left, Is.GreaterThan(r.Nodes[i].Right), "the row at the track's right");
                    Assert.That(r.Nodes[i].CenterY, Is.EqualTo(r.Rows[i].CenterY).Within(0.01f), "the node at its row's middle");
                    if (i > 0)
                    {
                        Assert.That(r.Rows[i].Bottom, Is.LessThan(r.Rows[i - 1].Top), "stage " + (i + 1) + " above stage " + i);
                    }
                }

                Assert.That(r.Rows[5].Height, Is.GreaterThan(r.Rows[0].Height), "the chest's row is taller");
                Assert.That(r.Track.Top, Is.EqualTo(r.Nodes[5].CenterY).Within(0.01f), "the groove from the last node");
                Assert.That(r.Track.Bottom, Is.EqualTo(r.Nodes[0].CenterY).Within(0.01f), "down to the first");
            }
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
        public void ARow_KeepsItsAmountClearOfTheBadge_AndAGoalUnderIt()
        {
            var row = new Box(200f, 1000f, 900f, 1128f);
            StageRowParts plain = MiniGameStagesLook.Row(row, last: false);
            Assert.That(plain.Icon.Left, Is.GreaterThan(row.Left));
            Assert.That(plain.Amount.Left, Is.GreaterThan(plain.Icon.Right));
            Assert.That(plain.Amount.Right, Is.LessThan(plain.Badge.Left), "the amount clear of the badge");
            Assert.That(plain.Badge.Right, Is.LessThan(row.Right));
            Assert.That(plain.Amount.CenterY, Is.EqualTo(row.CenterY).Within(0.01f));

            StageRowParts goal = MiniGameStagesLook.Row(row, last: false, goal: true);
            Assert.That(goal.Amount.CenterY, Is.LessThan(row.CenterY), "the amount moves up");
            Assert.That(goal.Goal.Top, Is.GreaterThanOrEqualTo(goal.Amount.Bottom - 3f), "the goal under it");
            Assert.That(goal.Goal.Bottom, Is.LessThan(row.Bottom));
            Assert.That(goal.Goal.Height, Is.LessThan(goal.Amount.Height), "on a smaller line");

            var chest = new Box(200f, 1000f, 900f, 1000f + (128f * MiniGameStagesLook.LastRowUnits / MiniGameStagesLook.RowUnits));
            StageRowParts last = MiniGameStagesLook.Row(chest, last: true);
            Assert.That(last.Badge.Width, Is.EqualTo(plain.Badge.Width).Within(0.01f), "the badge a stage row's size on the chest's row");
            Assert.That(last.Icon.Height, Is.GreaterThan(plain.Icon.Height), "the chest bigger");
        }
    }
}
