using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;

// The physics slingshot's numbers for each stage: the acorns the simple, greedy and casual bots take, what a shot breaks,
// and whether the stage stands still when it is placed. `dotnet run -c Release -- [--casual N] [--stage S]`.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
int casualRuns = 12;
int only = -1;
for (int i = 0; i < args.Length; i++)
{
    if (args[i] == "--casual") casualRuns = int.Parse(args[++i]);
    if (args[i] == "--stage") only = int.Parse(args[++i]) - 1;
}

IReadOnlyList<PhysicsStage> stages = PhysicsItems.Stages;
int set = Array.IndexOf(args, "--set");
if (set >= 0)
{
    // Stages from a text file: rows top first, a blank line between stages (the rewards stay the game's).
    var blocks = System.IO.File.ReadAllText(args[set + 1]).Replace("\r", "").Split("\n\n", StringSplitOptions.RemoveEmptyEntries);
    stages = blocks.Select((b, i) => new PhysicsStage(b.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(r => r.PadRight(PhysicsItems.TableColumns)).ToArray(), SlingshotGame.Stages[Math.Min(i, SlingshotGame.Stages.Count - 1)])).ToList();
}
int slow = Array.IndexOf(args, "--slow");
if (slow >= 0)
{
    // The casual bot's shots on every stage: what still moves 3.5 s into a shot.
    for (int ss = 0; ss < stages.Count; ss++)
    for (int seed = 1; seed <= 12; seed++)
    {
        var random = new Random(seed * 7919 + ss);
        var g = new SlingshotPhysicsGame(stages, ss);
        for (int n = 0; n < 40 && !g.StageCleared; n++)
        {
            var aim = SlingshotPhysicsBot.Casual(g, random);
            g.AddAcorns(1);
            g.FireAt(aim.X, aim.Y);
            int st = g.Steps;
            while (g.Busy)
            {
                g.Advance(SlingshotPhysicsGame.Step);
                if (g.Steps - st == 210)
                {
                    var moving = g.Items.Where(i => i.Moving && Math.Sqrt(i.Vx * i.Vx + i.Vy * i.Vy) > 0.08).ToList();
                    if (moving.Count > 0)
                        Console.WriteLine($"stage {ss + 1} seed {seed} shot {n + 1}: " + string.Join("; ", moving.Select(i => $"{i.Kind} at ({i.X:0.00},{i.Y:0.00}) v=({i.Vx:0.00},{i.Vy:0.00}) turn {i.Angle * 57.3:0}")));
                }
            }
        }
    }
    return;
}
int trace = Array.IndexOf(args, "--trace");
if (trace >= 0)
{
    // One stage shot by a bot ("simple" or "greedy"), the table after each shot.
    int ts = int.Parse(args[trace + 1]) - 1;
    string bot = args.Length > trace + 2 ? args[trace + 2] : "simple";
    var g = new SlingshotPhysicsGame(stages, ts);
    var hist = new List<(float X, float Y)>();
    void Dump()
    {
        foreach (PhysicsItem it in g.Items)
            Console.WriteLine($"    #{it.Id} {it.Kind,-6} hp{it.Hp} at ({it.X:0.00},{it.Y:0.00}) turn {it.Angle * 57.3f:0}{(it.Spec.Breakable ? "" : " (" + it.Spec.Class + ")")}");
    }
    Dump();
    for (int n = 0; n < 30 && !g.StageCleared; n++)
    {
        var aim = bot == "greedy" ? SlingshotPhysicsBot.Greedy(g, hist) : SlingshotPhysicsBot.Simple(g);
        var target = g.ItemAt(aim.X, aim.Y);
        g.AddAcorns(1);
        int st = g.Steps;
        g.FireAt(aim.X, aim.Y);
        g.RunShot();
        hist.Add(aim);
        Console.WriteLine($"shot {n + 1}: at ({aim.X:0.00},{aim.Y:0.00}) on #{target?.Id} {target?.Kind} -> {g.Steps - st} steps, hits: {string.Join(", ", g.Hits.Select(h => $"#{h.Id} {h.Kind} {h.Cause} {h.Strength:0.0} hp{h.HpAfter}"))}; thuds {g.Thuds.Count}");
        Dump();
    }
    return;
}
Console.WriteLine("stage | items | settle | simple | greedy | casual mean/p90/max (n) | broken/shot | >=3 | max | fallen | moved/shot | steps median/slowest");
int totalSimple = 0, totalGreedy = 0;
double totalCasual = 0;
for (int s = 0; s < stages.Count; s++)
{
    if (only >= 0 && s != only) continue;
    var placed = PhysicsItems.Place(stages[s].Rows);
    var game = new SlingshotPhysicsGame(stages, s);
    float moved = 0f;
    int broke = placed.Count - game.Items.Count;
    int targets = placed.Count(pl => PhysicsItems.Of(pl.Kind).Class != PhysicsClass.Moss);
    for (int i = 0; i < game.Items.Count; i++)
    {
        PhysicsItem it = game.Items[i];
        moved = Math.Max(moved, (float)Math.Sqrt(Math.Pow(it.X - placed[i].X, 2) + Math.Pow(it.Y - placed[i].Y, 2)) + Math.Abs(it.Angle));
    }

    PhysicsStageRun simple = SlingshotPhysicsBot.Play(stages, s, (g, h) => SlingshotPhysicsBot.Simple(g));
    PhysicsStageRun greedy = SlingshotPhysicsBot.Play(stages, s, (g, h) => SlingshotPhysicsBot.Greedy(g, h));
    var casual = new List<PhysicsStageRun>();
    for (int seed = 1; seed <= casualRuns; seed++)
    {
        var random = new Random(seed * 7919 + s);
        casual.Add(SlingshotPhysicsBot.Play(stages, s, (g, h) => SlingshotPhysicsBot.Casual(g, random)));
    }

    var all = casual.Append(simple).Append(greedy).ToList();
    var shots = all.SelectMany(r => r.Broken).ToList();
    var cs = casual.Select(r => r.Cleared ? r.Shots : 99).OrderBy(n => n).ToList();
    double mean = cs.Average();
    int p90 = cs[(int)Math.Min(cs.Count - 1, Math.Ceiling(cs.Count * 0.9) - 1)];
    totalSimple += simple.Shots; totalGreedy += greedy.Shots; totalCasual += mean;
    Console.WriteLine($"{s + 1,5} | {targets,2}+{placed.Count - targets,-2} | {(broke > 0 ? "BROKE " + broke : moved.ToString("0.00")),6} | {simple.Shots,2}{(simple.Cleared ? "" : "!"),-4} | {greedy.Shots,2}{(greedy.Cleared ? "" : "!"),-4} | {mean,5:0.0} / {p90,2} / {cs.Max(),2} ({casualRuns}) | {shots.Average(),11:0.00} | {shots.Count(n => n >= 3) * 100.0 / shots.Count,3:0}% | {shots.Max(),3} | {all.Sum(r => r.Fallen.Sum()) / (double)all.Count,6:0.0} | {all.SelectMany(r => r.Moved).Average(),10:0.0} | {Median(all.SelectMany(r => r.Steps)),6} / {all.SelectMany(r => r.Steps).Max(),4}");
    Console.WriteLine($"        simple per shot: {string.Join(" ", simple.Broken)}   greedy: {string.Join(" ", greedy.Broken)}");
}

Console.WriteLine($"total | simple {totalSimple} | greedy {totalGreedy} | casual mean {totalCasual:0.0}");

static int Median(IEnumerable<int> values)
{
    var sorted = values.OrderBy(v => v).ToList();
    return sorted.Count == 0 ? 0 : sorted[sorted.Count / 2];
}
