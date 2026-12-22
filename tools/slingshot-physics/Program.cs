using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Tools.SlingshotPhysics;

// The physics slingshot's numbers for each stage: the acorns the simple, greedy, casual and good bots take, what a shot breaks,
// and whether the stage stands still when it is placed. `dotnet run -c Release -- [--casual N] [--good N] [--stage S]`; README.md.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
int casualRuns = 12;
int only = -1;
int goodRuns = 6;
bool noGreedy = false;
for (int i = 0; i < args.Length; i++)
{
    if (args[i] == "--casual") casualRuns = int.Parse(args[++i]);
    if (args[i] == "--good") goodRuns = int.Parse(args[++i]);
    if (args[i] == "--stage") only = int.Parse(args[++i]) - 1;
    if (args[i] == "--no-greedy") noGreedy = true;
}

// `--trials`: the packed trial tables (TrialPacks) in place of the game's; `--fair`: the village fair's six of 2026-12-21
// (PhysicsTables); `--drafts`: the building set's eight drafts (PhysicsSetTables).
IReadOnlyList<PhysicsStage> stages = args.Contains("--trials") ? TrialPacks.Stages : args.Contains("--fair") ? PhysicsTables.Stages : args.Contains("--drafts") ? PhysicsSetTables.Drafts : PhysicsItems.Stages;

int play = Array.IndexOf(args, "--play");
if (play >= 0)
{
    // How the tables play for a new player, `--play [seeds] [stage]`: the casual bot's runs, several at once.
    PlayReport.Print(stages, args.Length > play + 1 && int.TryParse(args[play + 1], out int seeds) ? seeds : 40, only, goodRuns);
    return;
}

int quick = Array.IndexOf(args, "--quick");
if (quick >= 0)
{
    // A player in a hurry beside one who waits, `--quick [seeds] [--every 1.0]`.
    int every = Array.IndexOf(args, "--every");
    PlayReport.Quick(stages, args.Length > quick + 1 && int.TryParse(args[quick + 1], out int seeds) ? seeds : 40, only, every >= 0 ? float.Parse(args[every + 1]) : 1f);
    return;
}

if (args.Contains("--quick-perf"))
{
    PlayReport.QuickPerf(stages, only >= 0 ? only : stages.Count - 1);
    return;
}

if (args.Contains("--knock"))
{
    PlayReport.Knock(stages);
    return;
}

int traced = Array.IndexOf(args, "--trace-seed");
if (traced >= 0)
{
    PlayReport.Trace(stages, only, int.Parse(args[traced + 1]));
    return;
}

int spots = Array.IndexOf(args, "--spots");
if (spots >= 0)
{
    PlayReport.Spots(stages, int.Parse(args[spots + 1]) - 1, 6);
    return;
}

int perf = Array.IndexOf(args, "--perf");
if (perf >= 0)
{
    // The milliseconds a fixed step of the world takes on each stage over the casual bot's shots (the acorn's flight, when
    // the world waits, left out), its mean and its slowest, after a warm-up pass.
    for (int pass = 0; pass < 2; pass++)
    {
        for (int s = 0; s < stages.Count; s++)
        {
            var random = new Random(7 + s);
            using var g = new SlingshotPhysicsGame(stages, s);
            double total = 0, slowest = 0;
            int steps = 0;
            for (int n = 0; n < 12 && !g.StageCleared; n++)
            {
                var aim = SlingshotPhysicsBot.Casual(g, random);
                g.AddAcorns(1);
                g.FireAt(aim.U, aim.V);
                while (g.Busy)
                {
                    bool flying = g.Strike is { Struck: false };
                    long t0 = Stopwatch.GetTimestamp();
                    g.Advance(SlingshotPhysicsGame.Step);
                    double ms = (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency;
                    if (!flying)
                    {
                        total += ms;
                        slowest = Math.Max(slowest, ms);
                        steps++;
                    }
                }
            }

            if (pass == 1)
            {
                var sw = Stopwatch.StartNew();
                using (new SlingshotPhysicsGame(stages, s)) { }
                Console.WriteLine($"stage {s + 1} ({stages[s].Pieces.Count} items): {steps} world steps, {total / steps:0.000} ms a step, slowest {slowest:0.000} ms; loading and settling {sw.Elapsed.TotalMilliseconds:0.0} ms");
            }
        }
    }

    return;
}

int dump = Array.IndexOf(args, "--dump");
if (dump >= 0)
{
    // The stage after a bot's shots as JSON for tools/slingshot-physics/render.py: `--dump S [bot] [shots] [file]`.
    int ds = int.Parse(args[dump + 1]) - 1;
    string bot = args.Length > dump + 2 ? args[dump + 2] : "none";
    int shotsWanted = args.Length > dump + 3 ? int.Parse(args[dump + 3]) : 0;
    string file = args.Length > dump + 4 ? args[dump + 4] : "stage.json";
    using var g = new SlingshotPhysicsGame(stages, ds);
    var hist = new List<(float U, float V)>();
    var random = new Random(3);
    var frames = new List<string> { Frame(g, "placed") };
    for (int n = 0; n < shotsWanted && !g.StageCleared && bot != "none"; n++)
    {
        var aim = bot == "greedy" ? SlingshotPhysicsBot.Greedy(g, hist) : bot == "casual" ? SlingshotPhysicsBot.Casual(g, random) : SlingshotPhysicsBot.Simple(g, hist);
        g.AddAcorns(1);
        g.FireAt(aim.U, aim.V);
        int k = 0;
        while (g.Busy)
        {
            g.Advance(SlingshotPhysicsGame.Step);
            if (++k % 30 == 0) frames.Add(Frame(g, $"shot {n + 1} +{k / 60f:0.0}s"));
        }

        hist.Add(aim);
        frames.Add(Frame(g, $"after shot {n + 1} at ({aim.U:0.00},{aim.V:0.00})"));
    }

    File.WriteAllText(file, "[" + string.Join(",\n", frames) + "]");
    Console.WriteLine($"{frames.Count} frames to {file}");
    return;
}

int first = Array.IndexOf(args, "--first");
if (first >= 0)
{
    // What a first shot at each item does on a stage as placed (its middle, high and low on its face): the items it takes.
    int fs = int.Parse(args[first + 1]) - 1;
    int one = args.Length > first + 2 && int.TryParse(args[first + 2], out int id) ? id : -1;
    using var placed = new SlingshotPhysicsGame(stages, fs);
    foreach (PhysicsItem it in placed.Items)
    {
        if (one >= 0)
        {
            if (it.Id != one || SlingshotPhysicsBot.Visible(placed, it, 0f, 0f) is not { } mid)
            {
                continue;
            }

            // One item's strike in its middle: the hits, and what is left where.
            using var g1 = new SlingshotPhysicsGame(stages, fs);
            g1.FireAt(mid.U, mid.V);
            g1.RunShot();
            Console.WriteLine($"#{it.Id} {it.Kind}: {string.Join(", ", g1.Hits.Select(h => $"#{h.Id} {h.Kind} {h.Cause} {h.Strength:0.0} hp{h.HpAfter}"))}");
            foreach (PhysicsItem left in g1.Items)
            {
                Console.WriteLine($"    #{left.Id} {left.Kind,-11} hp{left.Hp} at ({left.X:0.00},{left.Y:0.00},{left.Z:0.00}) tilt {Tilt(left):0}");
            }

            continue;
        }

        PhysicsPlacement put = it.Placed;
        float settled = (float)Math.Sqrt(Math.Pow(it.X - put.X, 2) + Math.Pow(it.Y - put.Y, 2) + Math.Pow(it.Z - put.Z, 2)) + SlingshotPhysicsBot.Turned(put.Rotation, it.Rotation);
        var line = new StringBuilder($"#{it.Id} {it.Kind,-11} {it.Span,4:0.00} at ({it.X:0.00},{it.Y:0.00},{it.Z:0.00}) settled {settled:0.000}:");
        foreach (float fv in new[] { 0.3f, 0f, -0.3f })
        {
            if (SlingshotPhysicsBot.Visible(placed, it, 0f, fv) is not { } aim)
            {
                line.Append("   -");
                continue;
            }

            using var g = new SlingshotPhysicsGame(stages, fs);
            g.FireAt(aim.U, aim.V);
            g.RunShot();
            line.Append($" {g.Broken,3}");
        }

        Console.WriteLine(line);
    }

    return;
}

int freeze = Array.IndexOf(args, "--freeze");
if (freeze >= 0)
{
    // The freeze test's check (SlingshotPhysicsGameTests.NoShot_FreezesAThing_OnItsWayOffTheTable): after one, two or three
    // shots of the casual bot on every stage, everything is woken and run on; how far the farthest thing drops (under 1).
    for (int fz = 0; fz < stages.Count; fz++)
    {
        if (only >= 0 && fz != only) continue;
        var line = new StringBuilder($"stage {fz + 1}:");
        for (int seed = 0; seed < 3; seed++)
        {
            var random = new Random((7 * 31) + seed);
            using var g = new SlingshotPhysicsGame(stages, fz);
            for (int shot = 0; shot <= seed && !g.StageCleared; shot++)
            {
                var aim = SlingshotPhysicsBot.Casual(g, random);
                g.AddAcorns(1);
                g.FireAt(aim.U, aim.V);
                g.RunShot();
            }

            float drop = g.DropWhenWoken(1.5f);
            line.Append($" {drop:0.00}{(drop >= 1f ? "!" : "")}");
        }

        Console.WriteLine(line);
    }

    return;
}

int trace = Array.IndexOf(args, "--trace");
if (trace >= 0)
{
    // One stage shot by a bot ("simple", "greedy" or "casual"), the table after each shot.
    int ts = int.Parse(args[trace + 1]) - 1;
    string bot = args.Length > trace + 2 ? args[trace + 2] : "simple";
    using var g = new SlingshotPhysicsGame(stages, ts);
    var hist = new List<(float U, float V)>();
    var random = new Random(3);
    void Dump()
    {
        foreach (PhysicsItem it in g.Items)
        {
            Console.WriteLine($"    #{it.Id} {it.Kind,-11} hp{it.Hp} at ({it.X:0.00},{it.Y:0.00},{it.Z:0.00}) tilt {Tilt(it):0}{(it.Spec.Breakable ? "" : " (" + it.Spec.Class + ")")}");
        }
    }

    Dump();
    for (int n = 0; n < 30 && !g.StageCleared; n++)
    {
        var aim = bot == "greedy" ? SlingshotPhysicsBot.Greedy(g, hist) : bot == "casual" ? SlingshotPhysicsBot.Casual(g, random) : SlingshotPhysicsBot.Simple(g, hist);
        var target = g.ItemAt(aim.U, aim.V);
        g.AddAcorns(1);
        int st = g.Steps;
        g.FireAt(aim.U, aim.V);
        g.RunShot();
        hist.Add(aim);
        Console.WriteLine($"shot {n + 1}: at ({aim.U:0.00},{aim.V:0.00}) on #{target?.Item.Id} {target?.Item.Kind} at ({target?.X:0.00},{target?.Y:0.00},{target?.Z:0.00}) -> {g.Steps - st} steps, hits: {string.Join(", ", g.Hits.Select(h => $"#{h.Id} {h.Kind} {h.Cause} {h.Strength:0.0} hp{h.HpAfter} z{h.Z:0.0}"))}; thuds {g.Thuds.Count}");
        Dump();
    }

    return;
}

Console.WriteLine("stage | items | settle | simple | greedy | casual mean/p90/max (n) | good mean | broken/shot | >=3 | max | fallen | moved/shot | steps median/slowest");
int totalSimple = 0, totalGreedy = 0;
double totalCasual = 0, totalGood = 0;
for (int s = 0; s < stages.Count; s++)
{
    if (only >= 0 && s != only) continue;
    var placed = PhysicsItems.Place(stages[s].Pieces);
    float moved = 0f, height = 0f;
    int broke;
    int targets = placed.Count(pl => PhysicsItems.Of(pl.Kind).Material != PhysicsMaterial.Moss);
    using (var game = new SlingshotPhysicsGame(stages, s))
    {
        broke = placed.Count - game.Items.Count;
        foreach (PhysicsItem it in game.Items)
        {
            PhysicsPlacement at = it.Placed;
            moved = Math.Max(moved, (float)Math.Sqrt(Math.Pow(it.X - at.X, 2) + Math.Pow(it.Y - at.Y, 2) + Math.Pow(it.Z - at.Z, 2)) + SlingshotPhysicsBot.Turned(at.Rotation, it.Rotation));
        }

        height = placed.Max(p => p.Top);
    }

    PhysicsStageRun simple = SlingshotPhysicsBot.Play(stages, s, (g, h) => SlingshotPhysicsBot.Simple(g, h));
    PhysicsStageRun greedy = noGreedy ? simple : SlingshotPhysicsBot.Play(stages, s, (g, h) => SlingshotPhysicsBot.Greedy(g, h));
    var casual = new List<PhysicsStageRun>();
    for (int seed = 1; seed <= casualRuns; seed++)
    {
        var random = new Random((seed * 7919) + s);
        casual.Add(SlingshotPhysicsBot.Play(stages, s, (g, h) => SlingshotPhysicsBot.Casual(g, random)));
    }

    double good = 0;
    for (int seed = 1; seed <= goodRuns; seed++)
    {
        var random = new Random((seed * 7919) + s);
        good += SlingshotPhysicsBot.Play(stages, s, (g, h) => SlingshotPhysicsBot.Good(g, h, random)).Shots / (double)goodRuns;
    }

    totalGood += good;
    var all = casual.Append(simple).Append(greedy).ToList();
    var shots = all.SelectMany(r => r.Broken).ToList();
    var cs = casual.Select(r => r.Cleared ? r.Shots : 99).OrderBy(n => n).ToList();
    double mean = cs.Average();
    int p90 = cs[(int)Math.Min(cs.Count - 1, Math.Ceiling(cs.Count * 0.9) - 1)];
    totalSimple += simple.Shots;
    totalGreedy += greedy.Shots;
    totalCasual += mean;
    Console.WriteLine($"{s + 1,5} | {targets,2}+{placed.Count - targets,-2} | {(broke > 0 ? "BROKE " + broke : moved.ToString("0.000")),6} | {simple.Shots,2}{(simple.Cleared ? "" : "!"),-4} | {greedy.Shots,2}{(greedy.Cleared ? "" : "!"),-4} | {mean,5:0.0} / {p90,2} / {cs.Max(),2} ({casualRuns}) | {good,9:0.0} | {shots.Average(),11:0.00} | {shots.Count(n => n >= 3) * 100.0 / shots.Count,3:0}% | {shots.Max(),3} | {all.Sum(r => r.Fallen.Sum()) / (double)all.Count,6:0.0} | {all.SelectMany(r => r.Moved).Average(),10:0.0} | {Median(all.SelectMany(r => r.Steps)),6} / {all.SelectMany(r => r.Steps).Max(),4}");
    foreach (int i in PhysicsItems.Lifted(placed))
    {
        Console.WriteLine($"        LIFTED #{i} {placed[i].Kind} at ({placed[i].X:0.00}, {placed[i].Y:0.00}, {placed[i].Z:0.00}): it stands on the edge of a neighbour, above what should carry it");
    }

    Console.WriteLine($"        height {height:0.00}; simple per shot: {string.Join(" ", simple.Broken)}   greedy: {string.Join(" ", greedy.Broken)}");
}

Console.WriteLine($"total | simple {totalSimple} | greedy {totalGreedy} | casual mean {totalCasual:0.0} | good mean {totalGood:0.0}");

static int Median(IEnumerable<int> values)
{
    var sorted = values.OrderBy(v => v).ToList();
    return sorted.Count == 0 ? 0 : sorted[sorted.Count / 2];
}

// How far an item leans from upright (degrees): its own up axis against the world's.
static float Tilt(PhysicsItem item)
{
    (_, float y, _) = item.Rotation.Rotate(0f, 1f, 0f);
    return (float)(Math.Acos(Math.Clamp(y, -1f, 1f)) * 180.0 / Math.PI);
}

// The table as JSON: each item's solids as points on their surfaces (world cells), for render.py.
static string Frame(SlingshotPhysicsGame g, string label)
{
    var sb = new StringBuilder();
    sb.Append("{\"label\":\"").Append(label).Append("\",\"items\":[");
    bool firstItem = true;
    foreach (PhysicsItem it in g.Items)
    {
        if (!firstItem) sb.Append(',');
        firstItem = false;
        sb.Append("{\"kind\":\"").Append(it.Kind).Append("\",\"material\":\"").Append(it.Spec.Material).Append("\",\"hp\":").Append(it.Hp).Append(",\"parts\":[");
        bool firstPart = true;
        foreach (PhysicsPart part in PhysicsVolumes.Parts(it.Kind, it.Span))
        {
            if (!firstPart) sb.Append(',');
            firstPart = false;
            sb.Append('[');
            bool firstPoint = true;
            foreach ((float px, float py, float pz) in Samples(part))
            {
                // The part's tilt about z, then its place in the item, then the item's turn and middle.
                float c = (float)Math.Cos(part.Tilt), sn = (float)Math.Sin(part.Tilt);
                float lx = (px * c) - (py * sn) + part.X, ly = (px * sn) + (py * c) + part.Y, lz = pz + part.Z;
                (float wx, float wy, float wz) = it.Rotation.Rotate(lx, ly, lz);
                if (!firstPoint) sb.Append(',');
                firstPoint = false;
                sb.Append(FormattableString.Invariant($"[{it.X + wx:0.###},{it.Y + wy:0.###},{it.Z + wz:0.###}]"));
            }

            sb.Append(']');
        }

        sb.Append("]}");
    }

    sb.Append("]}");
    return sb.ToString();
}

static IEnumerable<(float, float, float)> Samples(PhysicsPart part)
{
    float w = part.Width / 2f, h = part.Height / 2f, d = part.Depth / 2f;
    switch (part.Shape)
    {
        case PhysicsPartShape.Box:
            for (int i = 0; i < 8; i++) yield return ((i & 1) == 0 ? -w : w, (i & 2) == 0 ? -h : h, (i & 4) == 0 ? -d : d);
            break;
        case PhysicsPartShape.Roof:
            foreach (float z in new[] { -d, d })
            {
                yield return (-w, -h, z);
                yield return (w, -h, z);
                yield return (0f, h, z);
            }

            break;
        case PhysicsPartShape.Sphere:
        case PhysicsPartShape.Ellipsoid:
            for (int a = 0; a < 12; a++)
            for (int b = 1; b < 6; b++)
            {
                double t = a * Math.PI / 6, p = b * Math.PI / 6;
                yield return ((float)(Math.Sin(p) * Math.Cos(t)) * w, (float)Math.Cos(p) * h, (float)(Math.Sin(p) * Math.Sin(t)) * d);
            }

            yield return (0f, h, 0f);
            yield return (0f, -h, 0f);
            break;
        case PhysicsPartShape.Turned:
            // Its half outline's rings.
            for (int i = 0; i < part.Profile!.Count; i++)
            for (int a = 0; a < 16; a++)
            {
                double t = a * Math.PI / 8;
                float r = w * part.Profile.Radius(i);
                yield return ((float)Math.Cos(t) * r, h * part.Profile.Y(i), (float)Math.Sin(t) * r);
            }

            break;
        default:
            // Cylinder and frustum: two rings.
            float foot = part.Shape == PhysicsPartShape.Frustum ? part.Foot : 1f;
            for (int a = 0; a < 16; a++)
            {
                double t = a * Math.PI / 8;
                yield return ((float)Math.Cos(t) * w, h, (float)Math.Sin(t) * d);
                yield return ((float)Math.Cos(t) * w * foot, -h, (float)Math.Sin(t) * d * foot);
            }

            break;
    }
}
