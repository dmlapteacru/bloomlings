// A trial of 2026-12-28 (product/plans/minigame-stages-year-2026-12-28.md): can a program put Slingshot+'s tables together? Rows of columns, the same left and right, a silhouette,
// arches over equal columns, a crown on each top, one table or two; a table is kept when it stands by itself, knocked and on a tilt, every bot run clears it, and few first shots are dull.
//     dotnet run -c Release --project tools/stage-pools/trial -- <tables to try> <bot runs a table> <minutes at most>      -> good.json, good.txt in the folder it runs in
using System.Diagnostics; using System.IO.Compression; using System.Text; using System.Text.Json;
using Bloomlings.Client.Meta.MiniGames;
using K = Bloomlings.Client.Meta.MiniGames.PhysicsItemKind;
const float U = PhysicsVolumes.Unit;
static string Json(PhysicsStage s) => JsonSerializer.Serialize(new { b = s.Boards.Select(b => new[] { R(b.X), R(b.Y), R(b.Z), R(b.Width), R(b.Depth), R(b.Turn) }), p = s.Pieces.Select(p => new object[] { (int)p.Kind, R(p.X), R(p.Z), (int)p.Pose, p.Look, R(p.Turn) }) });
static double R(float v) => Math.Round(v, 3);
static int Gz(string t) { using var m = new MemoryStream(); using (var g = new BrotliStream(m, CompressionLevel.SmallestSize, true)) g.Write(Encoding.UTF8.GetBytes(t)); return (int)m.Length; }
foreach (var s in PhysicsItems.Stages) Console.WriteLine($"game table: {s.Pieces.Count} things, {Json(s).Length} bytes, packed alone {Gz(Json(s))}");
int count = int.Parse(args[0]), seeds = int.Parse(args[1]); double minutes = double.Parse(args[2]);
var clock = Stopwatch.StartNew(); var good = new List<(PhysicsStage Stage, double Mean, int Worst, double Seen, double Dull, string Name)>(); int tried = 0, stands = 0, clears = 0, dull = 0; var gate = new object(); long steadyMs = 0, playMs = 0;
var why = new Dictionary<string, int>(); void Why(string w) { lock (gate) why[w] = why.GetValueOrDefault(w) + 1; }
var names = new HashSet<string>();
Parallel.For(0, count, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i => {
  if (clock.Elapsed.TotalMinutes > minutes) return;
  var (stage, name) = Gen.Table(new Random(i * 7 + 1)); Interlocked.Increment(ref tried);
  lock (gate) if (!names.Add(name)) { Why("the same as another"); return; }
  var t = Stopwatch.StartNew(); string? bad = Steady(stage); Interlocked.Add(ref steadyMs, t.ElapsedMilliseconds);
  if (bad != null) { Why(bad); return; }
  Interlocked.Increment(ref stands); t.Restart();
  var one = new[] { stage }; var runs = Enumerable.Range(0, seeds).Select(seed => { var random = new Random((seed + 1) * 7919); return SlingshotPhysicsBot.Play(one, 0, (g, h) => SlingshotPhysicsBot.Casual(g, random)); }).ToList();
  Interlocked.Add(ref playMs, t.ElapsedMilliseconds);
  if (runs.Any(r => !r.Cleared)) { Why("a bot run did not clear it"); return; }
  Interlocked.Increment(ref clears);
  var first = runs.SelectMany(r => r.Moved.Take(3)).ToList(); double mean = runs.Average(r => r.Shots), seen = first.Count(n => n >= 3) * 100.0 / first.Count, low = first.Count(n => n <= 1) * 100.0 / first.Count;
  if (seen < 74 || low > 12) { Why("dull shots"); return; }
  lock (gate) good.Add((stage, mean, runs.Max(r => r.Shots), seen, low, name));
});
Console.WriteLine($"tried {tried} in {clock.Elapsed.TotalSeconds:0} s: stand {stands}, cleared {clears}, good {good.Count} ({good.Count * 100.0 / Math.Max(1, tried):0}%)");
Console.WriteLine("refused: " + string.Join("; ", why.OrderByDescending(w => w.Value).Select(w => w.Key + " " + w.Value)));
Console.WriteLine($"cpu: steadiness {steadyMs / Math.Max(1.0, tried):0} ms a table, {seeds} bot runs {playMs / Math.Max(1.0, stands):0} ms a table");
if (good.Count > 0) {
  Console.WriteLine($"things {good.Min(g => g.Stage.Pieces.Count)}-{good.Max(g => g.Stage.Pieces.Count)}; acorns mean {good.Min(g => g.Mean):0.0}-{good.Max(g => g.Mean):0.0}");
  foreach (var b in good.GroupBy(g => (int)Math.Floor(g.Mean / 2) * 2).OrderBy(b => b.Key)) Console.WriteLine($"  acorns {b.Key}-{b.Key + 2}: {b.Count()} tables, {b.Average(g => g.Stage.Pieces.Count):0} things");
  Console.WriteLine($"two tables: {good.Count(g => g.Stage.Boards.Count == 2)}");
  string all = "[" + string.Join(",", good.Select(g => Json(g.Stage))) + "]"; Console.WriteLine($"{good.Count} tables: {all.Length / 1024.0:0} KB as JSON, {Gz(all) / 1024.0:0.0} KB packed: {all.Length / good.Count} and {Gz(all) / good.Count} bytes a table");
  File.WriteAllText("good.json", all);
  File.WriteAllLines("good.txt", good.OrderBy(g => g.Mean).Select(g => $"{g.Mean:0.0} worst {g.Worst} seen {g.Seen:0} dull {g.Dull:0} things {g.Stage.Pieces.Count} {g.Name}"));
}
static string? Steady(PhysicsStage stage) {
  IReadOnlyList<PhysicsPlacement> placed; try { placed = stage.Placements; } catch (Exception e) { return "does not lay: " + e.GetType().Name; }
  if (PhysicsItems.Lifted(placed, stage.Boards).Count > 0) return "hangs on a neighbour";
  if (placed.Any(p => p.Top > 3.9f)) return "too high";
  foreach (var p in placed) { var b = stage.Boards.OrderBy(q => Math.Abs(q.X - p.X)).First(); float c = (p.Y - p.Height / 2f - b.Y) / U; if (Math.Abs(c - MathF.Round(c)) > .02f) return "between two courses"; }
  var one = new[] { stage };
  using (var g = new SlingshotPhysicsGame(one, 0)) { if (g.Items.Count != placed.Count) return "falls while it settles"; g.DropWhenWoken(3f); if (Stray(g) > .05f) return "creeps"; g.Nudge(.3f, 0f, 1.2f); g.Nudge(0f, .3f, 1.2f); if (Stray(g) > .08f) return "falls when knocked"; }
  foreach (var (x, z) in new[] { (1f, 0f), (-1f, 0f), (0f, 1f), (0f, -1f) }) { using var g = new SlingshotPhysicsGame(one, 0); g.Lean(5f, x, z); if (Stray(g) > .12f) return "falls on a tilt"; }
  return null;
}
static float Stray(SlingshotPhysicsGame g) => g.Items.Max(i => MathF.Sqrt(MathF.Pow(i.X - i.Placed.X, 2) + MathF.Pow(i.Y - i.Placed.Y, 2) + MathF.Pow(i.Z - i.Placed.Z, 2)));

static class Gen {
  const float U = PhysicsVolumes.Unit;
  sealed record Cell(K Kind, PhysicsPose Pose, float X, float Z, int Course);
  public static (PhysicsStage, string) Table(Random r) {
    var palette = (PhysicsSetPalette)r.Next(6); var emblem = r.Next(4); var pieces = new List<PhysicsPiece>(); var name = new StringBuilder(); var boards = new List<PhysicsBoard>();
    if (r.Next(3) == 0) {   // two stands, one higher and turned
      int a = r.Next(2, 4), b = r.Next(3, 5); bool flip = r.Next(2) == 0; float wa = (a + .45f) * U, wb = (b + .45f) * U, gap = .75f * U, off = (wa + wb + gap) / 2f, turn = (float)(r.NextDouble() * .5) * (flip ? -1 : 1);
      float xa = (flip ? 1 : -1) * (off - wa / 2f), xb = (flip ? -1 : 1) * (off - wb / 2f);
      var A = new PhysicsBoard(PhysicsView.Mid + xa, r.Next(3) * .21f, 0f, wa, 2.8f * U, turn); var B = new PhysicsBoard(PhysicsView.Mid + xb, r.Next(2) * -.3f, 0f, wb, 2.8f * U, 0f);
      boards.Add(A); boards.Add(B); name.Append("two "); Fill(r, A, a, palette, emblem, pieces, name, 5); name.Append(" + "); Fill(r, B, b, palette, emblem, pieces, name, 5);
    } else { int w = new[] { 4, 5, 5, 6, 7, 7 }[r.Next(6)]; int deep = r.Next(5) == 0 ? 3 : 2; var A = new PhysicsBoard(PhysicsView.Mid, 0f, 0f, (w + .6f) * U, (deep == 3 ? 3.6f : 2.7f) * U); boards.Add(A); Fill(r, A, w, palette, emblem, pieces, name, 6, deep); }
    return (new PhysicsStage(pieces, SlingshotGame.Stages[0], boards), name.ToString());
  }
  static void Fill(Random r, PhysicsBoard board, int w, PhysicsSetPalette palette, int emblem, List<PhysicsPiece> pieces, StringBuilder name, int high, int deep = 2) {
    float[] zs = deep == 3 ? new[] { 1.15f, -.12f, -1.2f } : new[] { .68f, -.72f }; var cells = new List<Cell>();
    for (int row = 0; row < deep; row++) { int top = row == 0 ? r.Next(2, 4) : r.Next(3, high); Row(r, w, zs[row], top, cells, name); name.Append('/'); }
    float cos = MathF.Cos(board.Turn), sin = MathF.Sin(board.Turn); int jars = 0;
    foreach (var c in cells.OrderBy(c => c.Course).ThenBy(c => c.X)) { float dx = c.X * U, dz = (c.Z - .04f * c.Course) * U; if (c.Kind == K.Preserve) jars++; pieces.Add(new PhysicsPiece(c.Kind, board.X + dx * cos + dz * sin, board.Z + dz * cos - dx * sin, c.Pose, 0f, PhysicsSet.Wear(c.Kind, palette, c.Kind == K.Block ? emblem : jars), board.Turn)); }
  }
  // one row: columns a unit apart, the same left and right; a silhouette, arches over equal columns, a crown on each top
  static void Row(Random r, int w, float z, int top, List<Cell> cells, StringBuilder name) {
    float half = (w - 1) / 2f; int shape = r.Next(4); var height = new Dictionary<float, int>(); name.Append("fptv"[shape]);
    for (float a = half; a > -.01f; a -= 1f) { float k = half < .1f ? 0f : a / half; int h = shape switch { 0 => top, 1 => (int)MathF.Round(top * (1f - .6f * k)), 2 => (int)MathF.Round(top * (.45f + .55f * k)), _ => (int)(a % 2f) == 0 ? top : Math.Max(1, top - 1) }; height[a] = Math.Max(1, h); }
    bool arch = w % 2 == 1 && w >= 3 && r.Next(5) < 3; float span = w >= 7 && r.Next(2) == 0 ? 2f : 0f; int spring = 0;
    if (arch) { spring = 2; }
    foreach (float a in height.Keys.ToList()) {
      foreach (float s in a < .01f ? new[] { 1f } : new[] { -1f, 1f }) { }
      int h = height[a]; bool pier = arch && Math.Abs(Math.Abs(a - span) - 1f) < .01f, under = arch && Math.Abs(a - span) < .01f; var col = new List<(K, int, PhysicsPose)>(); int c = 0;
      if (pier) { col.Add((r.Next(3) == 0 ? K.Churn : K.Beam, 0, PhysicsPose.Upright)); c = 2; }
      else if (under) { int n = r.Next(3); col.Add((n == 0 ? K.Barrel : K.Block, 0, PhysicsPose.Upright)); col.Add((n == 1 ? K.Preserve : n == 2 ? K.Barrel : K.Preserve, 1, PhysicsPose.Upright)); col.Add((K.Beam, 2, PhysicsPose.LyingX)); c = 3; int more = r.Next(3); if (more > 0) col.Add((more == 1 ? K.Barrel : K.Preserve, c++, PhysicsPose.Upright)); }
      while (!pier && !under && c < h) { if (h - c >= 3 && r.Next(4) == 0) { col.Add((K.Churn, c, PhysicsPose.Upright)); c += 2; continue; } bool last = c == h - 1; int k = r.Next(10); col.Add((last && c > 0 ? k < 4 ? K.Preserve : k < 7 ? K.Barrel : K.Block : k < 5 ? K.Block : k < 8 ? K.Barrel : c == 0 ? K.Block : K.Preserve, c, PhysicsPose.Upright)); c++; }
      if (pier) continue;
      int crown = r.Next(6); if (c <= 5 && crown < 4) col.Add((crown == 0 ? K.Planter : crown == 1 ? K.Toadstool : crown == 2 ? K.Preserve : under ? K.Gable : K.Planter, c, PhysicsPose.Upright));
      foreach (float s in a < .01f ? new[] { 1f } : new[] { -1f, 1f }) foreach (var (k, at, pose) in col) cells.Add(new Cell(k, pose, s * a, z, at));
      foreach (var (k, _, _) in col) name.Append((int)k - (int)K.Block); name.Append('.');
    }
    if (arch) foreach (float a in new[] { span - 1f, span + 1f }.Select(Math.Abs).Distinct()) { K k = r.Next(3) == 0 ? K.Churn : K.Beam; cells.RemoveAll(c => Math.Abs(Math.Abs(c.X) - a) < .01f && c.Z == z); foreach (float s in a < .01f ? new[] { 1f } : new[] { -1f, 1f }) cells.Add(new Cell(k, PhysicsPose.Upright, s * a, z, 0)); name.Append(k == K.Churn ? 'T' : 'I'); }
  }
}
