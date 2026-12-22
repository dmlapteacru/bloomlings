using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;
using SkiaSharp;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The check of Slingshot+'s forms (<c>--slingshot-check</c>), for their artists: each form in many turns against a true depth
    /// picture of itself. It tells how much of it is drawn in a wrong order (a part behind over the one before it), where the page
    /// shows through what covers it, whether a turn looks into a surface with no other side (a lid with no underside), how soft its
    /// silhouette is, and how much its picture jumps between two frames nearly alike; and it writes the turns to look at:
    /// <c>&lt;kind&gt;-turns.png</c>, the worst orders with their wrong places marked (<c>-order.png</c>) and the greatest jumps
    /// (<c>-jumps.png</c>).
    /// </summary>
    internal static class SlingshotFormCheck
    {
        /// <summary>A picture's side and the pixels of a cell on it (the game's size).</summary>
        private const int Side = 300;

        private const float Cell = 150f;

        /// <summary>The vertices a form should keep under: a table holds over forty.</summary>
        private const int Rich = 2000;

        /// <summary>The share of a form that may show a surface's wrong side (the edge of a label seen from behind through glass).</summary>
        private const float Open = 0.01f;

        private static readonly Rgba Green = new Rgba(0, 255, 0);

        // The piece asked for: its id (its look; a table's thing has its design instead), its damage, its name on the files.
        private static int s_id = 1, s_damage, s_design;
        private static string s_name = string.Empty;

        public static int Run(IVolumeLook? samples, string folder, string? only)
        {
            IVolumeLook look = samples ?? SlingshotPhysicsVolumeArt.Look;
            Directory.CreateDirectory(folder);
            foreach (string asked in only?.Split(',') ?? Enum.GetNames(typeof(PhysicsItemKind)))
            {
                // Kind[:look[:damage[:span]]], or Acorn.
                string[] told = asked.Split(':');
                PhysicsItemKind kind = told[0] == "Acorn" ? VolumeItem.NoKind : Enum.Parse<PhysicsItemKind>(told[0], true);
                bool table = SlingshotFormsTable.Draws(kind);
                s_design = kind == VolumeItem.NoKind ? SlingshotFormsYard.Acorn : table && told.Length > 1 ? int.Parse(told[1]) : 0;
                s_id = !table && told.Length > 1 ? SlingshotLooksReview.IdOf(kind, int.Parse(told[1])) : 1;
                s_damage = told.Length > 2 ? int.Parse(told[2]) : 0;
                float span = told.Length > 3 ? float.Parse(told[3], System.Globalization.CultureInfo.InvariantCulture) : kind != VolumeItem.NoKind && PhysicsVolumes.Spans(kind) ? 1.4f : 0f;
                s_name = asked.Replace(':', '-');
                var item = new VolumeItem(kind, 0f, 0f, 0f, PhysicsRotation.Identity, span, s_damage, s_damage, design: s_design, id: s_id);
                if (VolumeForms.Of(look, item) is not { } model)
                {
                    continue;
                }

                Console.WriteLine($"{asked}: {model.VertexCount} vertices, {model.Parts} pieces{Warnings(model)}");
                Orders(look, kind, span, folder);
                Holes(look, kind, span);
                Jumps(look, kind, span, folder);
                Turns(look, kind, span, folder);
            }

            return 0;
        }

        /// <summary>What an artist should mend, or nothing.</summary>
        public static string Warnings(VolumeModel m)
        {
            string told = m.VertexCount > Rich ? $"; HEAVY: over {Rich} vertices" : string.Empty;
            if (m.FlatOnSheet > 0)
            {
                told += $"; {m.FlatOnSheet} triangles with no size on the sheet";
            }

            // From forty sides: how much of what is seen is the wrong side of a surface.
            float most = 0f;
            int pieces = 0, worst = -1;
            var random = new Random(3);
            for (int k = 0; k < 40; k++)
            {
                (float share, int piece) = Inside(m, Turn(random));
                pieces += share > Open ? 1 : 0;
                if (share > most)
                {
                    most = share;
                    worst = piece;
                }
            }

            return most > Open ? told + $"; OPEN: {pieces} of 40 turns look into a surface with no other side (at worst {most * 100f:0.0}% of the form, mostly its piece {worst})" : told;
        }

        private static PhysicsRotation Turn(Random r)
        {
            double a = r.NextDouble(), b = r.NextDouble() * 2.0 * Math.PI, c = r.NextDouble() * 2.0 * Math.PI;
            return new PhysicsRotation((float)(Math.Sqrt(1 - a) * Math.Sin(b)), (float)(Math.Sqrt(1 - a) * Math.Cos(b)), (float)(Math.Sqrt(a) * Math.Sin(c)), (float)(Math.Sqrt(a) * Math.Cos(c)));
        }

        // ---- The true depth picture ----

        /// <summary>A form's vertices on the check's picture (pixels) and how near the viewer each is (cells).</summary>
        private static void Place(VolumeModel m, PhysicsRotation turn, out float[] u, out float[] v, out float[] near)
        {
            u = new float[m.VertexCount];
            v = new float[m.VertexCount];
            near = new float[m.VertexCount];
            for (int i = 0; i < m.VertexCount; i++)
            {
                (float x, float y, float z) = m.Vertex(i);
                (x, y, z) = turn.Rotate(x, y, z);
                u[i] = (Side / 2f) + (x * Cell);
                v[i] = (Side / 2f) - (((y * SlingshotPhysicsVolume.Cos) + (z * SlingshotPhysicsVolume.Sin)) * Cell);
                near[i] = (y * SlingshotPhysicsVolume.Sin) - (z * SlingshotPhysicsVolume.Cos);
            }
        }

        private static void Fill(float[] u, float[] v, int a, int b, int c, Action<int, float, float> pixel)
        {
            float bu = u[b] - u[a], bv = v[b] - v[a], cu = u[c] - u[a], cv = v[c] - v[a], det = (bu * cv) - (cu * bv);
            if (Math.Abs(det) < 1e-5f)
            {
                return;
            }

            int x0 = Math.Max(0, (int)Math.Min(u[a], Math.Min(u[b], u[c]))), x1 = Math.Min(Side - 1, (int)Math.Max(u[a], Math.Max(u[b], u[c])) + 1);
            int y0 = Math.Max(0, (int)Math.Min(v[a], Math.Min(v[b], v[c]))), y1 = Math.Min(Side - 1, (int)Math.Max(v[a], Math.Max(v[b], v[c])) + 1);
            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float qu = x + 0.5f - u[a], qv = y + 0.5f - v[a], wb = ((qu * cv) - (cu * qv)) / det, wc = ((bu * qv) - (qu * bv)) / det;
                    if (wb >= 0f && wc >= 0f && wb + wc <= 1f)
                    {
                        pixel((y * Side) + x, wb, wc);
                    }
                }
            }
        }

        private static int[] PieceOf(VolumeModel m)
        {
            var of = new int[m.TriangleCount];
            for (int p = 0; p < m.Parts; p++)
            {
                Array.Fill(of, p, m.Pieces[p].First, m.Pieces[p].Count);
            }

            return of;
        }

        /// <summary>The share of a turned form that shows a surface's wrong side (glass left out: it shows what is behind it), and the piece it is of.</summary>
        private static (float Share, int Piece) Inside(VolumeModel m, PhysicsRotation turn)
        {
            Place(m, turn, out float[] u, out float[] v, out float[] near);
            int[] pieceOf = PieceOf(m);
            var depth = new float[Side * Side];
            var seen = new int[Side * Side];
            Array.Fill(depth, float.MinValue);
            for (int t = 0; t < m.TriangleCount; t++)
            {
                (int a, int b, int c) = m.Triangle(t);
                if (m.Pieces[pieceOf[t]].Clear)
                {
                    continue;
                }

                (float fx, float fy, float fz) = m.Face(t);
                (_, float y, float z) = turn.Rotate(fx, fy, fz);
                bool front = (y * SlingshotPhysicsVolume.Sin) - (z * SlingshotPhysicsVolume.Cos) > 0f;
                Fill(u, v, a, b, c, (s, wb, wc) =>
                {
                    // Where two surfaces touch the right side wins.
                    float d = near[a] + (wb * (near[b] - near[a])) + (wc * (near[c] - near[a])) + (front ? 0.008f : 0f);
                    if (d > depth[s])
                    {
                        depth[s] = d;
                        seen[s] = front ? 1 : -1 - pieceOf[t];
                    }
                });
            }

            int all = 0, wrong = 0;
            var by = new int[m.Parts];
            foreach (int s in seen)
            {
                all += s != 0 ? 1 : 0;
                if (s < 0)
                {
                    wrong++;
                    by[-1 - s]++;
                }
            }

            return (wrong / (float)Math.Max(1, all), Array.IndexOf(by, by.Max()));
        }

        // ---- What is drawn against it ----

        private static VolumeFormEntry Draw(VolumeRenderer r, PhysicsItemKind kind, float span, PhysicsRotation turn)
        {
            r.Begin();
            if (kind == VolumeItem.NoKind)
            {
                SlingshotPhysicsVolumeArt.AddAcorn(r, 0f, 0f, 0f, 1f, turn);
            }
            else
            {
                r.Add(new VolumeItem(kind, 0f, 0f, 0f, turn, span, s_damage, s_damage, design: s_design, id: s_id, moving: true));
            }

            r.Build();
            return r.FormAt(0)!;
        }

        /// <summary>The places where the drawing shows a surface clearly behind the nearest one (red) in a turn, their count and the form's.</summary>
        private static (int Wrong, int All, bool[] Marks) Order(VolumeFormEntry e, PhysicsRotation turn)
        {
            VolumeModel m = e.Model!;
            Place(m, turn, out float[] u, out float[] v, out float[] near);
            var depth = new float[Side * Side];
            var drawn = new float[Side * Side];
            Array.Fill(depth, float.MinValue);
            Array.Fill(drawn, float.MinValue);
            for (int k = 0; k < e.MeshCount; k++)
            {
                VolumeFormEntry.Mesh mesh = e.Meshes[k];
                for (int i = mesh.IndexFirst; i < mesh.IndexFirst + mesh.IndexCount && !mesh.Glint; i += 3)
                {
                    int p = mesh.First + e.Indices[i], q = mesh.First + e.Indices[i + 1], w = mesh.First + e.Indices[i + 2];
                    if (e.Alpha[p] == 0 || e.Alpha[q] == 0 || e.Alpha[w] == 0 || e.Source[p] < 0)
                    {
                        continue;
                    }

                    int a = e.Source[p], b = e.Source[q], c = e.Source[w];
                    Fill(u, v, a, b, c, (s, wb, wc) =>
                    {
                        drawn[s] = near[a] + (wb * (near[b] - near[a])) + (wc * (near[c] - near[a]));
                        depth[s] = Math.Max(depth[s], drawn[s]);
                    });
                }
            }

            int wrong = 0, all = 0;
            var marks = new bool[Side * Side];
            for (int s = 0; s < marks.Length; s++)
            {
                all += depth[s] > float.MinValue ? 1 : 0;
                marks[s] = depth[s] - drawn[s] > 0.012f;
                wrong += marks[s] ? 1 : 0;
            }

            return (wrong, all, marks);
        }

        private static void Orders(IVolumeLook look, PhysicsItemKind kind, float span, string folder)
        {
            const int Tries = 400, Shown = 6;
            var random = new Random(5);
            var renderer = new VolumeRenderer(look) { Caches = false };
            var found = new List<(int Wrong, int All, PhysicsRotation Turn)>();
            for (int k = 0; k < Tries; k++)
            {
                PhysicsRotation turn = Turn(random);
                (int wrong, int all, _) = Order(Draw(renderer, kind, span, turn), turn);
                found.Add((wrong, all, turn));
            }

            found.Sort((a, b) => b.Wrong.CompareTo(a.Wrong));
            Console.WriteLine($"  order: wrong on {100.0 * found.Sum(f => (long)f.Wrong) / found.Sum(f => (long)f.All):0.00}% of it over {Tries} turns; {found.Count(f => f.Wrong > 0.02 * f.All)} turns with more than 2%, the worst {100.0 * found[0].Wrong / found[0].All:0.0}%");
            using var p = new SkiaPainter(Side * Shown, Side * 2, new Insets(0, 0));
            p.BeginFrame();
            p.FillRect(new Box(0f, 0f, p.Width, p.Height), C.CreamTop);
            for (int k = 0; k < Shown; k++)
            {
                VolumeFormEntry e = Draw(renderer, kind, span, found[k].Turn);
                for (int row = 0; row < 2; row++)
                {
                    SlingshotPhysicsVolumeArt.Paint(p, renderer.List, new VolumeViewport((k + 0.5f) * Side, (row + 0.5f) * Side, Cell));
                }

                bool[] marks = Order(e, found[k].Turn).Marks;
                for (int s = 0; s < marks.Length; s++)
                {
                    if (marks[s])
                    {
                        p.FillRect(new Box((k * Side) + (s % Side), Side + (s / Side), (k * Side) + (s % Side) + 1f, Side + (s / Side) + 1f), new Rgba(255, 0, 255));
                    }
                }
            }

            File.WriteAllBytes(Path.Combine(folder, s_name + "-order.png"), p.Png());
        }

        /// <summary>The painter's own picture over pure green: where the page shows through the form's triangles, and how soft its outline is.</summary>
        private static void Holes(IVolumeLook look, PhysicsItemKind kind, float span)
        {
            var random = new Random(7);
            var renderer = new VolumeRenderer(look) { Caches = false };
            long holes = 0, all = 0, steps = 0, soft = 0;
            using var p = new SkiaPainter(Side, Side, new Insets(0, 0));
            for (int k = 0; k < 40; k++)
            {
                PhysicsRotation turn = k == 0 ? PhysicsRotation.Identity : Turn(random);
                VolumeFormEntry e = Draw(renderer, kind, span, turn);
                var covered = new bool[Side * Side];
                Place(e.Model!, turn, out float[] u, out float[] v, out _);

                // What its own picture cuts out (a daisy's petals on a clear leaf) covers nothing.
                var clear = new HashSet<int>();
                for (int i = 0; i < e.Model!.PieceCount; i++)
                {
                    VolumeModel.Piece piece = e.Model.Pieces[i];
                    clear.UnionWith(piece.Clear ? e.Model.Tri.Skip(piece.First * 3).Take(piece.Count * 3) : Array.Empty<int>());
                }

                for (int i = 0; i < e.MeshCount; i++)
                {
                    VolumeFormEntry.Mesh mesh = e.Meshes[i];
                    for (int t = mesh.IndexFirst; t < mesh.IndexFirst + mesh.IndexCount && !mesh.Glint; t += 3)
                    {
                        int a = mesh.First + e.Indices[t], b = mesh.First + e.Indices[t + 1], c = mesh.First + e.Indices[t + 2];
                        if (e.Source[a] >= 0 && !clear.Contains(e.Source[a]) && e.Alpha[a] >= 230 && e.Alpha[b] >= 230 && e.Alpha[c] >= 230)
                        {
                            Fill(u, v, e.Source[a], e.Source[b], e.Source[c], (s, _, _) => covered[s] = true);
                        }
                    }
                }

                p.BeginFrame();
                p.FillRect(new Box(0f, 0f, Side, Side), Green);
                SlingshotPhysicsVolumeArt.Paint(p, renderer.List, new VolumeViewport(Side / 2f, Side / 2f, Cell));
                using SKBitmap page = Picture(p);
                bool Page(int x, int y) => page.GetPixel(x, y) is { Red: < 3, Green: > 252, Blue: < 3 };
                for (int y = 2; y < Side - 2; y++)
                {
                    for (int x = 2; x < Side - 3; x++)
                    {
                        bool green = Page(x, y);
                        all += covered[(y * Side) + x] ? 1 : 0;
                        holes += green && covered[(y * Side) + x] ? 1 : 0;
                        if (green && !Page(x + 1, y))
                        {
                            steps++;

                            // Between the page's green and what stands next to it.
                            soft += Away(page.GetPixel(x + 1, y)) < Away(page.GetPixel(x + 2, y)) - 25 ? 1 : 0;
                        }
                    }
                }
            }

            Console.WriteLine($"  page: seen through {100.0 * holes / Math.Max(1, all):0.00}% of what covers it; {100.0 * soft / Math.Max(1, steps):0}% of the outline's steps are soft");
        }

        private static int Away(SKColor c) => c.Red + c.Blue + 255 - c.Green;

        private static SKBitmap Picture(SkiaPainter p)
        {
            using SKImage image = p.Snapshot();
            return SKBitmap.FromImage(image);
        }

        /// <summary>The form turned 0.4° a frame about three axes: how many pixels change clearly between two frames, and the greatest jumps.</summary>
        private static void Jumps(IVolumeLook look, PhysicsItemKind kind, float span, string folder)
        {
            const int Frames = 900, Shown = 3;
            using var p = new SkiaPainter(Side, Side, new Insets(0, 0));
            var renderer = new VolumeRenderer(look);
            var changes = new List<(int Pixels, int Axis, int Frame)>();
            PhysicsRotation At(int axis, int frame) => PhysicsRotation.About(axis == 0 ? 1f : 0.3f, axis == 1 ? 1f : 0.2f, axis == 2 ? 1f : 0.1f, frame * 0.4f * MathF.PI / 180f);
            for (int axis = 0; axis < 3; axis++)
            {
                byte[]? before = null;
                for (int f = 0; f < Frames; f++)
                {
                    Draw(renderer, kind, span, At(axis, f));
                    p.BeginFrame();
                    p.FillRect(new Box(0f, 0f, Side, Side), C.CreamTop);
                    SlingshotPhysicsVolumeArt.Paint(p, renderer.List, new VolumeViewport(Side / 2f, Side / 2f, Cell));
                    using SKBitmap page = Picture(p);
                    byte[] now = page.Bytes;
                    if (before != null)
                    {
                        int n = 0;
                        for (int i = 0; i < now.Length; i += 4)
                        {
                            n += Math.Max(Math.Abs(now[i] - before[i]), Math.Max(Math.Abs(now[i + 1] - before[i + 1]), Math.Abs(now[i + 2] - before[i + 2]))) > 45 ? 1 : 0;
                        }

                        changes.Add((n, axis, f));
                    }

                    before = now;
                }
            }

            changes.Sort((a, b) => b.Pixels.CompareTo(a.Pixels));
            Console.WriteLine($"  jumps: {changes[changes.Count / 2].Pixels} pixels change between two frames 0.4° apart (median), {changes[changes.Count / 100].Pixels} in one of a hundred, at most {changes[0].Pixels} (axis {changes[0].Axis}, frame {changes[0].Frame})");
            using var sheet = new SkiaPainter(Side * 2 * Shown, Side, new Insets(0, 0));
            sheet.BeginFrame();
            sheet.FillRect(new Box(0f, 0f, sheet.Width, sheet.Height), C.CreamTop);
            for (int k = 0; k < Shown * 2; k++)
            {
                (_, int axis, int frame) = changes[k / 2];
                Draw(renderer, kind, span, At(axis, frame - 1 + (k & 1)));
                SlingshotPhysicsVolumeArt.Paint(sheet, renderer.List, new VolumeViewport((k + 0.5f) * Side, Side / 2f, Cell));
            }

            File.WriteAllBytes(Path.Combine(folder, s_name + "-jumps.png"), sheet.Png());
        }

        /// <summary>Forty turns on a sheet: round each axis, and round two axes tipped.</summary>
        private static void Turns(IVolumeLook look, PhysicsItemKind kind, float span, string folder)
        {
            const int Wide = 270, Columns = 8, Rows = 5;
            using var p = new SkiaPainter(Wide * Columns, Wide * Rows, new Insets(0, 0));
            p.BeginFrame();
            p.FillRect(new Box(0f, 0f, p.Width, p.Height), C.CreamTop);
            var renderer = new VolumeRenderer(look) { Caches = false };
            for (int k = 0; k < Rows * Columns; k++)
            {
                float a = ((k % Columns) * MathF.PI / 4f) + 0.12f;
                PhysicsRotation turn = (k / Columns) switch
                {
                    0 => PhysicsRotation.About(0f, 1f, 0f, a),
                    1 => PhysicsRotation.About(1f, 0f, 0f, a),
                    2 => PhysicsRotation.About(0f, 0f, 1f, a).After(PhysicsRotation.About(0f, 1f, 0f, 0.6f)),
                    3 => PhysicsRotation.About(0f, 1f, 0f, a).After(PhysicsRotation.About(1f, 0f, 0f, 1.1f)),
                    _ => PhysicsRotation.About(1f, 0f, 0f, a).After(PhysicsRotation.About(0f, 0f, 1f, 1.2f)),
                };
                Draw(renderer, kind, span, turn);
                SlingshotPhysicsVolumeArt.Paint(p, renderer.List, new VolumeViewport(((k % Columns) + 0.5f) * Wide, ((k / Columns) + 0.5f) * Wide, Cell));
            }

            File.WriteAllBytes(Path.Combine(folder, s_name + "-turns.png"), p.Png());
        }
    }
}
