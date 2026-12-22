using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The check of Slingshot+'s whole scene (<c>--slingshot-scene [degrees]</c>): the tables with things on, before, behind, beside and
    /// under them, the stages of the game in mid-collapse, each moment drawn in the renderer's order against a true depth picture of the
    /// same forms. It tells how many places show a farther thing over a nearer one, and between which two,
    /// and how many taps on a thing's picture would strike another.
    /// </summary>
    internal static class SlingshotSceneCheck
    {
        private const int W = 560, H = 700;

        private const float Cell = 80f, Left = -0.8f, Up = 5.6f;

        /// <summary>How much nearer the hidden thing is before a place counts (cells): forms bulge a little out of their colliders.</summary>
        private const float Slack = 0.06f;

        private static readonly int[] Drawn = new int[W * H], True = new int[W * H];
        private static readonly float[] Depth = new float[W * H];
        private static readonly Dictionary<string, int> Wrong = new Dictionary<string, int>();
        private static readonly Dictionary<int, string> Names = new Dictionary<int, string>();
        private static readonly Dictionary<int, float[]> Depths = new Dictionary<int, float[]>();

        public static int Run(float degrees)
        {
            PhysicsView.CameraDegrees = degrees;
            long all = 0, wrong = 0;
            var random = new Random(5);
            VolumeRenderer still = SlingshotPhysicsVolumeArt.NewRenderer();
            for (int k = 0; k < 160; k++)
            {
                IReadOnlyList<PhysicsBoard> boards = (k % 4) switch { 0 => PhysicsBoard.One, 1 => SlingshotStageReview.Narrow, _ => SlingshotStageReview.Pair };
                List<VolumeItem> things = Strewn(random, boards);
                still.Begin();
                SlingshotPhysicsScreen.AddTables(still, boards, k);
                things.ForEach(t => still.Add(t));
                still.Build();
                (long a, long w) = Compare(still);
                all += a;
                wrong += w;
            }

            Tell($"{160} strewn scenes", all, wrong);
            all = wrong = 0;
            int moments = 0, taps = 0, missed = 0;
            for (int stage = 0; stage < PhysicsItems.Stages.Count; stage++)
            {
                var session = new SlingshotPhysicsSession();
                session.Show(stage);
                float now = 0f;
                for (int shot = 0; shot < 2; shot++)
                {
                    PhysicsView.CameraDegrees = PhysicsView.GentleCamera;
                    for (int i = 0; i < 40; i++)
                    {
                        session.Update(now += 1f / 60f);
                    }

                    session.FireAt(shot == 0 ? 1.3f : 3.6f, shot == 0 ? 1.1f : 0.5f);
                    for (int i = 0; i < 150; i++)
                    {
                        PhysicsView.CameraDegrees = PhysicsView.GentleCamera;
                        session.Update(now += 1f / 60f);
                        if (i % 6 == 0)
                        {
                            PhysicsView.CameraDegrees = degrees;
                            still.Begin();
                            SlingshotPhysicsScreen.AddTables(still, session.Game.Stages[session.Game.Stage].Boards, stage);
                            foreach (PhysicsItem item in session.Game.Items)
                            {
                                still.Add(new VolumeItem(item.Kind, item.X, item.Y, item.Z, item.Rotation, item.Span, id: item.Id));
                            }

                            still.Build();
                            (long a, long w) = Compare(still);
                            all += a;
                            wrong += w;
                            moments++;

                            // A tap on a thing's picture strikes that thing.
                            int first = still.ItemCount - session.Game.Items.Count;
                            for (int y = 6; y < H; y += 12)
                            {
                                for (int x = 6; x < W; x += 12)
                                {
                                    int shown = Drawn[(y * W) + x] - first;
                                    if (shown < 0 || shown >= session.Game.Items.Count || Edge(x, y))
                                    {
                                        continue;
                                    }

                                    taps++;
                                    missed += session.Game.ItemAt(Left + ((x + 0.5f) / Cell), Up - ((y + 0.5f) / Cell)) is { } hit && hit.Item.Id == session.Game.Items[shown].Id ? 0 : 1;
                                }
                            }
                        }
                    }
                }
            }

            PhysicsView.CameraDegrees = PhysicsView.GentleCamera;
            Tell($"{moments} moments of the six stages", all, wrong);
            Console.WriteLine($"{missed} of {taps} taps well inside a thing's picture strike another ({100.0 * missed / Math.Max(1, taps):0.00} %)");
            return 0;
        }

        /// <summary>Whether another thing shows within two pixels: a form and its colliders part by about that.</summary>
        private static bool Edge(int x, int y)
        {
            int own = Drawn[(y * W) + x];
            for (int dy = -2; dy <= 2; dy++)
            {
                for (int dx = -2; dx <= 2; dx++)
                {
                    int px = x + dx, py = y + dy;
                    if (px < 0 || py < 0 || px >= W || py >= H || Drawn[(py * W) + px] != own)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static void Tell(string what, long all, long wrong)
        {
            Console.WriteLine($"{what}: {wrong} of {all} places in a wrong order ({100.0 * wrong / Math.Max(1, all):0.000} %)");
            foreach (KeyValuePair<string, int> pair in Wrong.OrderByDescending(p => p.Value).Take(12))
            {
                Console.WriteLine($"    {pair.Value,7}  {pair.Key}");
            }

            Wrong.Clear();
        }

        /// <summary>Things that touch nothing: on the ground all round the tables, falling past their edges, on their tops.</summary>
        private static List<VolumeItem> Strewn(Random random, IReadOnlyList<PhysicsBoard> boards)
        {
            PhysicsItemKind[] kinds = { PhysicsItemKind.Can, PhysicsItemKind.Ball, PhysicsItemKind.Crate, PhysicsItemKind.Brick, PhysicsItemKind.Keg, PhysicsItemKind.Slab, PhysicsItemKind.Jar, PhysicsItemKind.Stone };
            var things = new List<VolumeItem>();
            float R() => (float)random.NextDouble();
            for (int tries = 0; tries < 400 && things.Count < 14; tries++)
            {
                PhysicsItemKind kind = kinds[random.Next(kinds.Length)];
                float span = PhysicsVolumes.Spans(kind) ? 0.5f + (0.3f * R()) : 0f, x = -0.6f + (6.6f * R()), z = -2.6f + (5.2f * R());
                VolumeItem item;
                if (tries % 3 == 0)
                {
                    float turn = 6.3f * R();
                    item = VolumeItem.Resting(kind, (PhysicsPose)random.Next(2), x, z, PhysicsView.FloorY, span, id: 50 + things.Count);
                    item = new VolumeItem(kind, item.X, item.Y, item.Z, PhysicsRotation.About(0f, 1f, 0f, turn).After(item.Rotation), item.Span, id: item.Id);
                }
                else
                {
                    PhysicsRotation turn = PhysicsRotation.About(R() - 0.5f, R() - 0.5f, R() - 0.5f, 6.3f * R());
                    item = new VolumeItem(kind, x, PhysicsView.FloorY + 0.4f + (3.4f * R()), z, turn, span, id: 50 + things.Count);
                }

                float reach = 0f;
                foreach (PhysicsPart part in PhysicsVolumes.Parts(kind, item.Span))
                {
                    reach = Math.Max(reach, MathF.Sqrt((part.X * part.X) + (part.Y * part.Y) + (part.Z * part.Z)) + (0.5f * MathF.Sqrt((part.Width * part.Width) + (part.Height * part.Height) + (part.Depth * part.Depth))));
                }

                if (things.Any(t => Sq(t.X - item.X) + Sq(t.Y - item.Y) + Sq(t.Z - item.Z) < Sq(reach + 0.5f)) || boards.Any(b => Near(b, item, reach * 0.85f)))
                {
                    continue;
                }

                things.Add(item);
            }

            return things;
        }

        private static float Sq(float x) => x * x;

        private static bool Near(in PhysicsBoard b, in VolumeItem item, float reach)
        {
            float c = MathF.Cos(b.Turn), s = MathF.Sin(b.Turn), dx = item.X - b.X, dz = item.Z - b.Z, p = (dx * c) - (dz * s), q = (dx * s) + (dz * c), away = MathF.Sqrt((dx * dx) + (dz * dz));
            float top = b.Y - (PhysicsView.TableThickness / 2f);
            float outX = Math.Max(0f, Math.Abs(p) - (b.Width / 2f)), outZ = Math.Max(0f, Math.Abs(q) - (b.Depth / 2f)), outY = Math.Max(0f, Math.Abs(item.Y - top) - (PhysicsView.TableThickness / 2f));
            return Sq(outX) + Sq(outY) + Sq(outZ) < reach * reach || away < b.LegRadius + reach || (item.Y - reach < PhysicsView.FloorY + PhysicsBoard.FootHeight && away < b.FootRadius + reach);
        }

        /// <summary>The places drawn, and those where the renderer's order shows a thing that lies behind another there.</summary>
        private static (long All, long Wrong) Compare(VolumeRenderer r)
        {
            Array.Fill(Drawn, -1);
            Array.Fill(True, -1);
            Array.Fill(Depth, float.MaxValue);
            Names.Clear();
            VolumeDrawList list = r.List;

            // What the page shows: every form's triangles in the list's order.
            for (int c = 0; c < list.Count; c++)
            {
                VolumeCommand command = list[c];
                if (command.Role != VolumeRole.Form || command.Part == VolumeRenderer.GroundTag)
                {
                    continue;
                }

                int id = command.Item >= 0 ? command.Item : 1000 + command.Part;
                for (int i = command.IndexFirst; i < command.IndexFirst + command.IndexCount; i += 3)
                {
                    int a = command.First + list.Indices[i], b = command.First + list.Indices[i + 1], d = command.First + list.Indices[i + 2];
                    Fill(Px(list.Points[a * 2]), Py(list.Points[(a * 2) + 1]), Px(list.Points[b * 2]), Py(list.Points[(b * 2) + 1]), Px(list.Points[d * 2]), Py(list.Points[(d * 2) + 1]), (at, _, _) => Drawn[at] = id);
                }
            }

            // What is nearest there: the same forms' triangles by their depth; every form's own nearest is kept to tell by how much.
            Depths.Clear();
            for (int item = 0; item < r.ItemCount; item++)
            {
                if (r.FormAt(item) is not { Model: { } m } e)
                {
                    continue;
                }

                VolumeItem thing = r.ItemAt(item);
                int id = thing.Kind == VolumeItem.NoKind ? 1000 + (SlingshotFormsBoards.IsTop(thing) ? SlingshotFormsBoards.TopTag : SlingshotFormsBoards.LegTag) : item;
                Names[id] = id >= 1000 ? (id == 1000 + SlingshotFormsBoards.TopTag ? "top" : "leg or foot") : thing.Kind.ToString();
                if (!Depths.TryGetValue(id, out float[]? own))
                {
                    Depths[id] = own = new float[W * H];
                    Array.Fill(own, float.MaxValue);
                }

                var u = new float[m.VertexCount];
                var v = new float[m.VertexCount];
                var far = new float[m.VertexCount];
                for (int i = 0; i < m.VertexCount; i++)
                {
                    (float x, float y, float z) = m.Vertex(i);
                    (float pu, float pv, float pd) = PhysicsView.Project(e.Cx + (((x * e.Ax) + (y * e.Bx) + (z * e.Wx)) * e.Size), e.Cy + (((x * e.Ay) + (y * e.By) + (z * e.Wy)) * e.Size), e.Cz + (((x * e.Az) + (y * e.Bz) + (z * e.Wz)) * e.Size));
                    (u[i], v[i], far[i]) = (Px(pu), Py(pv), pd);
                }

                for (int t = 0; t < m.TriangleCount; t++)
                {
                    (int a, int b, int c) = m.Triangle(t);
                    Fill(u[a], v[a], u[b], v[b], u[c], v[c], (at, wb, wc) =>
                    {
                        float d = far[a] + (wb * (far[b] - far[a])) + (wc * (far[c] - far[a]));
                        own[at] = Math.Min(own[at], d);
                        if (d < Depth[at])
                        {
                            Depth[at] = d;
                            True[at] = id;
                        }
                    });
                }
            }

            long all = 0, wrong = 0;
            for (int at = 0; at < Drawn.Length; at++)
            {
                int shown = Drawn[at], near = True[at];
                all += shown >= 0 ? 1 : 0;
                if (shown < 0 || near < 0 || shown == near || !Depths.TryGetValue(shown, out float[]? own) || own[at] - Depth[at] < Slack || own[at] == float.MaxValue)
                {
                    continue;
                }

                wrong++;
                string pair = $"{Names[shown]} over a nearer {Names[near]}";
                Wrong[pair] = Wrong.GetValueOrDefault(pair) + 1;
            }

            return (all, wrong);
        }

        private static float Px(float u) => (u - Left) * Cell;

        private static float Py(float v) => (Up - v) * Cell;

        private static void Fill(float au, float av, float bu, float bv, float cu, float cv, Action<int, float, float> pixel)
        {
            float pu = bu - au, pv = bv - av, qu = cu - au, qv = cv - av, det = (pu * qv) - (qu * pv);
            if (Math.Abs(det) < 1e-5f)
            {
                return;
            }

            int x0 = Math.Max(0, (int)Math.Min(au, Math.Min(bu, cu))), x1 = Math.Min(W - 1, (int)Math.Max(au, Math.Max(bu, cu)) + 1);
            int y0 = Math.Max(0, (int)Math.Min(av, Math.Min(bv, cv))), y1 = Math.Min(H - 1, (int)Math.Max(av, Math.Max(bv, cv)) + 1);
            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float du = x + 0.5f - au, dv = y + 0.5f - av, wb = ((du * qv) - (qu * dv)) / det, wc = ((pu * dv) - (du * pv)) / det;
                    if (wb >= 0f && wc >= 0f && wb + wc <= 1f)
                    {
                        pixel((y * W) + x, wb, wc);
                    }
                }
            }
        }
    }
}
