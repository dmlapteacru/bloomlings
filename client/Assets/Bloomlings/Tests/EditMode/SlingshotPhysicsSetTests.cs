// The building set's drafts are held to stand by the physics itself (Jitter2, only in client/DotnetCheck; Unity compiles this to nothing).
#if BLOOMLINGS_PHYSICS3D
using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Tools.SlingshotPhysics;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Slingshot+'s building set (the owner's word of 2026-12-22: "stacked more logically, so it looks organic"): every piece is
    /// whole units, so any mix of them stands touching with level tops, and the eight draft tables of it (<see cref="PhysicsSetTables"/>)
    /// leave no gap but the ones meant, wear one palette, and stand still, knocked and on a tilt as the game's own tables must.
    /// </summary>
    public class SlingshotPhysicsSetTests
    {
        private const float U = PhysicsSet.Unit, Close = 1e-3f;

        private static readonly PhysicsItemKind[] Kinds = ((PhysicsItemKind[])Enum.GetValues(typeof(PhysicsItemKind))).Where(PhysicsSet.Has).ToArray();

        [Test]
        public void EveryPiece_IsWholeUnits_InEveryPose()
        {
            Assert.That(Kinds.Length, Is.EqualTo(8));
            foreach (PhysicsItemKind kind in Kinds)
            {
                foreach (PhysicsPose pose in (PhysicsPose[])Enum.GetValues(typeof(PhysicsPose)))
                {
                    (float w, float h, float d) = PhysicsVolumes.Posed(kind, pose);
                    foreach (float side in new[] { w, h, d })
                    {
                        Assert.That(side, Is.EqualTo(U).Within(1e-5f).Or.EqualTo(3f * U).Within(1e-5f), kind + " " + pose);
                    }
                }
            }
        }

        [Test]
        public void AnyMix_StandsLevel_SoALintelLiesOnWhateverCarries()
        {
            foreach (PhysicsItemKind left in Kinds.Where(PhysicsVolumes.Carries))
            {
                foreach (PhysicsItemKind right in Kinds.Where(PhysicsVolumes.Carries))
                {
                    var pieces = new List<PhysicsPiece>();
                    foreach ((PhysicsItemKind kind, float x) in new[] { (left, -1f), (right, 1f) })
                    {
                        int high = (int)Math.Round(PhysicsVolumes.Size(kind).Height / U);
                        for (int i = 0; i < 3 / high; i++)
                        {
                            pieces.Add(new PhysicsPiece(kind, PhysicsView.Mid + (x * U), 0f));
                        }
                    }

                    pieces.Add(new PhysicsPiece(PhysicsItemKind.Beam, PhysicsView.Mid, 0f, PhysicsPose.LyingX));
                    List<PhysicsPlacement> placed = PhysicsItems.Place(pieces);
                    Assert.That(placed[placed.Count - 1].Y, Is.EqualTo(3.5f * U).Within(Close), left + " and " + right);
                    Assert.That(PhysicsItems.Lifted(placed), Is.Empty);
                }
            }
        }

        [Test]
        public void TheDrafts_StandOnTheUnitGrid_EveryCellTouchingWhatIsUnderIt()
        {
            Assert.That(PhysicsSetTables.Drafts.Count, Is.EqualTo(PhysicsSetTables.Names.Count));
            for (int t = 0; t < PhysicsSetTables.Drafts.Count; t++)
            {
                PhysicsStage stage = PhysicsSetTables.Drafts[t];
                string name = PhysicsSetTables.Names[t];
                IReadOnlyList<PhysicsPlacement> placed = stage.Placements;
                Assert.That(placed.Count, Is.InRange(20, 60), name);
                Assert.That(placed.Select(p => p.Kind).Distinct().Count(), Is.InRange(3, 7), name + ": few kinds");
                Assert.That(PhysicsItems.Lifted(placed), Is.Empty, name + ": nothing hangs");
                foreach (PhysicsPlacement p in placed)
                {
                    // Its foot at a whole unit; under it, all of it stands on something (but for a door's lintel, on two of three).
                    float foot = (p.Y - (p.Height / 2f)) / U;
                    Assert.That(foot, Is.EqualTo((float)Math.Round(foot)).Within(0.01f), name + ": " + p.Kind + " on a level");
                    Assert.That(p.Top, Is.LessThanOrEqualTo(3.9f), name);
                    Assert.That(Math.Abs(p.Z) + (p.Depth / 2f), Is.LessThanOrEqualTo(PhysicsView.Back + 1e-3f), name + ": within the table's depth");
                    float under = 0f;
                    foreach (PhysicsPlacement q in placed)
                    {
                        if (Math.Abs(q.Top - (p.Y - (p.Height / 2f))) < Close)
                        {
                            under += Math.Max(0f, Math.Min(p.X + (p.Width / 2f), q.X + (q.Width / 2f)) - Math.Max(p.X - (p.Width / 2f), q.X - (q.Width / 2f)))
                                * Math.Max(0f, Math.Min(p.Z + (p.Depth / 2f), q.Z + (q.Depth / 2f)) - Math.Max(p.Z - (p.Depth / 2f), q.Z - (q.Depth / 2f)));
                        }
                    }

                    Assert.That(foot < 0.5f || under >= 0.6f * p.Width * p.Depth, Is.True, name + ": " + p.Kind + " at " + p.X + ", " + p.Y + " stands on " + (under / (p.Width * p.Depth)));
                    if (foot < 0.5f)
                    {
                        Assert.That(stage.Boards.Any(b => b.Over(p.X - (p.Width / 2f), p.Z - (p.Depth / 2f), -Close) && b.Over(p.X + (p.Width / 2f), p.Z + (p.Depth / 2f), -Close)), Is.True, name + ": " + p.Kind + " at " + p.X + " stands wholly on one table");
                    }
                }

                // One palette a table.
                Assert.That(placed.Where(p => p.Kind != PhysicsItemKind.Preserve).Select(p => p.Kind == PhysicsItemKind.Block ? (p.Look - 1) / PhysicsSet.Emblems : p.Look - 1).Distinct().Count(), Is.EqualTo(1), name);
                for (int i = 0; i < placed.Count; i++)
                {
                    for (int j = 0; j < i; j++)
                    {
                        PhysicsPlacement p = placed[i], q = placed[j];
                        bool apart = Math.Abs(p.X - q.X) > ((p.Width + q.Width) / 2f) - Close || Math.Abs(p.Y - q.Y) > ((p.Height + q.Height) / 2f) - Close || Math.Abs(p.Z - q.Z) > ((p.Depth + q.Depth) / 2f) - Close;
                        Assert.That(apart, Is.True, name + ": " + p.Kind + " and " + q.Kind + " share no cell");
                    }
                }
            }

            Assert.That(PhysicsSetTables.Drafts.Count(d => d.Boards.Count == 2), Is.EqualTo(2), "two stand on two tables");
        }

        [Test]
        public void TheDrafts_StandStill_Knocked_AndOnATilt([Range(0, 7)] int draft)
        {
            string name = PhysicsSetTables.Names[draft];
            using (var game = new SlingshotPhysicsGame(PhysicsSetTables.Drafts, draft))
            {
                Assert.That(game.Items.Count, Is.EqualTo(PhysicsSetTables.Drafts[draft].Placements.Count));
                game.DropWhenWoken(4f);
                Assert.That(Strayed(game), Is.LessThan(0.02f), name + ": strayed in four seconds");
                game.Nudge(0.3f, 0f, 1.5f);
                game.Nudge(0f, 0.3f, 1.5f);
                Assert.That(Strayed(game), Is.LessThan(0.08f), name + ": the table knocked");
            }

            foreach ((float x, float z) in new[] { (1f, 0f), (-1f, 0f), (0f, 1f), (0f, -1f) })
            {
                using var game = new SlingshotPhysicsGame(PhysicsSetTables.Drafts, draft);
                game.Lean(5f, x, z);
                Assert.That(Strayed(game), Is.LessThan(0.1f), name + ": tilted toward (" + x + ", " + z + ")");
                Assert.That(game.Items.Max(i => SlingshotPhysicsBot.Turned(i.Placed.Rotation, i.Rotation)), Is.LessThan(0.15f), name + ": nothing topples");
            }
        }

        private static float Strayed(SlingshotPhysicsGame game) => game.Items.Max(i =>
            (float)Math.Sqrt(((i.X - i.Placed.X) * (i.X - i.Placed.X)) + ((i.Y - i.Placed.Y) * (i.Y - i.Placed.Y)) + ((i.Z - i.Placed.Z) * (i.Z - i.Placed.Z))));
    }
}
#endif
