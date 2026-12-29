using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Tests.Golden;

namespace Bloomlings.Core.Tests.Rounds
{
    /// <summary>
    /// Round levels for the tests: the placed levels of <c>content/rounds/levels/</c> (their <c>definition</c> is the
    /// reference engine's input), the reference fixture, and small hand-made boards.
    /// </summary>
    internal static class RoundTestLevels
    {
        public static string RepoRoot => Path.GetFullPath(Path.Combine(GoldenReplayTests.GoldenFolder, "..", "..", ".."));

        public static string FixturePath => Path.Combine(RepoRoot, "core", "tests", "Bloomlings.Core.Tests", "Rounds", "Fixtures", "reference-rounds.json");

        private static JsonDocument? _reference;

        /// <summary>The reference fixture written by <c>Fixtures/export-reference.cjs</c>.</summary>
        public static JsonElement Reference => (_reference ??= JsonDocument.Parse(File.ReadAllText(FixturePath))).RootElement;

        public static IEnumerable<JsonElement> ReferenceLevels => Reference.GetProperty("levels").EnumerateArray();

        public static JsonElement ReferenceLevel(int number) => ReferenceLevels.First(l => l.GetProperty("number").GetInt32() == number);

        /// <summary>The fixture's hidden-cell cases (17 §8 «Скрытые клетки»): a small level and placed levels given hidden cells.</summary>
        public static IEnumerable<JsonElement> ReferenceCellCases => Reference.GetProperty("cells").EnumerateArray();

        public static JsonElement ReferenceCellCase(string name) => ReferenceCellCases.First(c => c.GetProperty("name").GetString() == name);

        /// <summary>The fixture's latch cases (17 §8 «Засов и жёлудь-ключ»): small levels and placed levels given latches.</summary>
        public static IEnumerable<JsonElement> ReferenceLatchCases => Reference.GetProperty("latches").EnumerateArray();

        public static JsonElement ReferenceLatchCase(string name) => ReferenceLatchCases.First(c => c.GetProperty("name").GetString() == name);

        /// <summary>The fixture's channel cases (17 §8 «Drop Водный канал»): small levels and placed levels given a channel.</summary>
        public static IEnumerable<JsonElement> ReferenceChannelCases => Reference.GetProperty("channels").EnumerateArray();

        public static JsonElement ReferenceChannelCase(string name) => ReferenceChannelCases.First(c => c.GetProperty("name").GetString() == name);

        /// <summary>The fixture's shutter cases (17 §8 «Twig Деревянные створки»): a small level and placed levels given a shutter.</summary>
        public static IEnumerable<JsonElement> ReferenceShutterCases => Reference.GetProperty("shutters").EnumerateArray();

        public static JsonElement ReferenceShutterCase(string name) => ReferenceShutterCases.First(c => c.GetProperty("name").GetString() == name);

        /// <summary>The fixture's repair cases (17 §8 «Twig Ремонт пятого места»): a small level and placed levels given a repair.</summary>
        public static IEnumerable<JsonElement> ReferenceRepairCases => Reference.GetProperty("repairs").EnumerateArray();

        public static JsonElement ReferenceRepairCase(string name) => ReferenceRepairCases.First(c => c.GetProperty("name").GetString() == name);

        /// <summary>The fixture's bud cases (17 §8 «Bloom Закрытый бутон»): the hand-made toy levels and placed levels given a bud.</summary>
        public static IEnumerable<JsonElement> ReferenceBudCases => Reference.GetProperty("buds").EnumerateArray();

        public static JsonElement ReferenceBudCase(string name) => ReferenceBudCases.First(c => c.GetProperty("name").GetString() == name);

        /// <summary>The fixture's well cases (17 §8 «Drop Колодец»): the hand-made toy levels and placed levels given a well.</summary>
        public static IEnumerable<JsonElement> ReferenceWellCases => Reference.GetProperty("wells").EnumerateArray();

        public static JsonElement ReferenceWellCase(string name) => ReferenceWellCases.First(c => c.GetProperty("name").GetString() == name);

        /// <summary>The fixture's seed cases (17 §8 «Bloom Семечко»): the hand-made toy levels and placed levels given a seed.</summary>
        public static IEnumerable<JsonElement> ReferenceSeedCases => Reference.GetProperty("seeds").EnumerateArray();

        public static JsonElement ReferenceSeedCase(string name) => ReferenceSeedCases.First(c => c.GetProperty("name").GetString() == name);

        /// <summary>A placed level from <c>content/rounds/levels/L####.json</c>, with its class, introduction and mechanics.</summary>
        public static RoundLevel Content(int number)
        {
            string path = Path.Combine(RepoRoot, "content", "rounds", "levels", "L" + number.ToString("0000") + ".json");
            using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(path));
            JsonElement root = doc.RootElement;
            string cls = root.GetProperty("cls").GetString()!;
            string? intro = root.TryGetProperty("intro", out JsonElement i) && i.ValueKind == JsonValueKind.String ? i.GetString() : null;
            RoundException? exception = null;
            if (root.TryGetProperty("exception", out JsonElement e) && e.ValueKind == JsonValueKind.String)
            {
                exception = new RoundException(RoundLevelValidator.BridgeDecides, e.GetString()!, "owner", "2026-10-27");
            }
            else if (root.TryGetProperty("exception", out e) && e.ValueKind == JsonValueKind.Object)
            {
                // from wave L21–L50 the level file keeps the owner's decision itself (L30's calm rule, 2026-10-31)
                exception = new RoundException(e.GetProperty("rule").GetString()!, e.GetProperty("reason").GetString()!, e.GetProperty("decidedBy").GetString()!,
                    e.GetProperty("decidedAt").GetString()!);
            }

            return FromDefinition(number, root.GetProperty("definition"), cls, intro, exception);
        }

        /// <summary>A level from a reference fixture entry.</summary>
        public static RoundLevel FromReference(JsonElement level)
        {
            string? intro = level.GetProperty("intro").ValueKind == JsonValueKind.String ? level.GetProperty("intro").GetString() : null;
            return FromDefinition(level.GetProperty("number").GetInt32(), level.GetProperty("definition"), level.GetProperty("cls").GetString()!, intro, null);
        }

        /// <summary>A level from a reference engine definition (<c>color</c> or <c>code</c> per pod; <c>hero.choices</c>).</summary>
        public static RoundLevel FromDefinition(int number, JsonElement d, string cls = "Normal", string? intro = null, RoundException? exception = null)
        {
            var rows = d.GetProperty("rowsBottomFirst").EnumerateArray().Select(r => r.GetString()!).ToArray();
            var pods = new List<RoundPod>();
            foreach (JsonElement p in d.GetProperty("pods").EnumerateArray())
            {
                string code = p.TryGetProperty("color", out JsonElement c) ? c.GetString()! : p.GetProperty("code").GetString()!;
                RoundMystery mystery = RoundMystery.None;
                if (p.TryGetProperty("mystery", out JsonElement m))
                {
                    mystery = m.ValueKind == JsonValueKind.String && m.GetString() == "sealed" ? RoundMystery.Sealed : RoundMystery.Depth;
                }

                string? group = p.TryGetProperty("group", out JsonElement g) ? g.GetString() : null;
                pods.Add(new RoundPod(code[0], p.GetProperty("count").GetInt32(), mystery, group));
            }

            var tray = d.GetProperty("tray").EnumerateArray().Select(col => (IReadOnlyList<int>)col.EnumerateArray().Select(x => x.GetInt32()).ToArray()).ToArray();
            int[]? entries = d.TryGetProperty("entries", out JsonElement en) ? en.EnumerateArray().Select(x => x.GetInt32()).ToArray() : null;
            RoundBridgeChoice[]? bridge = null;
            if (d.TryGetProperty("hero", out JsonElement hero))
            {
                bridge = hero.GetProperty("choices").EnumerateArray()
                    .Select(ch => new RoundBridgeChoice(ch.GetProperty("cell").GetInt32(), ch.GetProperty("anchor").GetInt32(), ch.TryGetProperty("label", out JsonElement l) ? l.GetString()! : ""))
                    .ToArray();
            }

            var mechanics = new List<string>();
            if (pods.Any(p => p.Mystery != RoundMystery.None))
            {
                mechanics.Add("hidden");
            }

            if (pods.Any(p => p.Group != null))
            {
                mechanics.Add("links");
            }

            if (bridge != null)
            {
                mechanics.Add("bridge");
            }

            int[]? hiddenCells = d.TryGetProperty("hiddenCells", out JsonElement hc) ? hc.EnumerateArray().Select(x => x.GetInt32()).ToArray() : null;
            if (hiddenCells != null && hiddenCells.Length > 0)
            {
                mechanics.Add("cells");
            }

            RoundLatch[]? latches = d.TryGetProperty("latches", out JsonElement lt)
                ? lt.EnumerateArray().Select(l => new RoundLatch(l.GetProperty("column").GetInt32(), l.GetProperty("depth").GetInt32(), l.GetProperty("key").GetInt32())).ToArray()
                : null;
            if (latches != null && latches.Length > 0)
            {
                mechanics.Add("latch");
            }

            RoundChannel? channel = null;
            if (d.TryGetProperty("channel", out JsonElement ch))
            {
                channel = new RoundChannel(ch.GetProperty("spring").GetInt32(), ch.GetProperty("exits").EnumerateArray()
                    .Select(e => new RoundChannelExit(e.GetProperty("cell").GetInt32(), e.GetProperty("route").EnumerateArray().Select(x => x.GetInt32()).ToArray(), e.GetProperty("rideUs").GetInt64()))
                    .ToArray());
                mechanics.Add("canal");
            }

            RoundShutter[]? shutters = d.TryGetProperty("shutters", out JsonElement sh)
                ? sh.EnumerateArray().Select(x => new RoundShutter(x.GetProperty("cells").EnumerateArray().Select(c => c.GetInt32()).ToArray(),
                    (x.TryGetProperty("material", out JsonElement mat) ? mat : x.GetProperty("code")).GetString()![0], x.GetProperty("count").GetInt32())).ToArray()
                : null;
            if (shutters != null && shutters.Length > 0)
            {
                mechanics.Add("shutters");
            }

            RoundRepair? repair = d.TryGetProperty("repair", out JsonElement rp)
                ? new RoundRepair((rp.TryGetProperty("material", out JsonElement rm) ? rm : rp.GetProperty("code")).GetString()![0], rp.GetProperty("count").GetInt32())
                : null;
            if (repair != null)
            {
                mechanics.Add("repair");
            }

            RoundBud[]? buds = d.TryGetProperty("buds", out JsonElement bd)
                ? bd.EnumerateArray().Select(x => new RoundBud(x.GetProperty("cells").EnumerateArray().Select(c => c.GetInt32()).ToArray(), x.GetProperty("count").GetInt32())).ToArray()
                : null;
            if (buds != null && buds.Length > 0)
            {
                mechanics.Add("bud");
            }

            RoundWell[]? wells = d.TryGetProperty("wells", out JsonElement wl)
                ? wl.EnumerateArray().Select(x => new RoundWell(x.GetProperty("cells").EnumerateArray().Select(c => c.GetInt32()).ToArray(),
                    (x.TryGetProperty("material", out JsonElement mat) ? mat : x.GetProperty("code")).GetString()![0], x.GetProperty("count").GetInt32())).ToArray()
                : null;
            if (wells != null && wells.Length > 0)
            {
                mechanics.Add("well");
            }

            RoundSeed[]? seeds = d.TryGetProperty("seeds", out JsonElement sd)
                ? sd.EnumerateArray().Select(x => new RoundSeed(x.GetProperty("parent").GetInt32(), x.GetProperty("child").GetInt32(),
                    x.GetProperty("columns").EnumerateArray().Select(c => c.GetInt32()).ToArray())).ToArray()
                : null;
            if (seeds != null && seeds.Length > 0)
            {
                mechanics.Add("seed");
            }

            RoundIntroduction? introduction = null;
            if (intro != null)
            {
                var row = RoundLevelValidator.IntroductionTable.First(t => t.Mechanic == intro);
                introduction = new RoundIntroduction(intro, number == row.Second);
            }

            int capacity = d.TryGetProperty("capacity", out JsonElement cap) ? cap.GetInt32() : 5;
            return new RoundLevel(number, d.GetProperty("w").GetInt32(), d.GetProperty("h").GetInt32(), rows, pods, tray, entries, bridge, capacity,
                ClassOf(cls), introduction: introduction, mechanics: mechanics, exception: exception, hiddenCells: hiddenCells, latches: latches,
                channel: channel, shutters: shutters, repair: repair, buds: buds, wells: wells, seeds: seeds);
        }

        public static RoundClass ClassOf(string cls) => cls switch
        {
            "Hard" => RoundClass.Hard,
            "Super Hard" => RoundClass.SuperHard,
            _ => RoundClass.Normal,
        };

        public static RoundAction Action(JsonElement a) => a.GetProperty("type").GetString() switch
        {
            "tap" => RoundAction.Tap(a.GetProperty("pod").GetInt32()),
            "channel" => RoundAction.ChooseExit(a.GetProperty("exit").GetInt32()),
            "plant" => RoundAction.Plant(a.GetProperty("seed").GetInt32(), a.GetProperty("column").GetInt32()),
            _ => RoundAction.BuildBridge(a.GetProperty("choice").GetInt32()),
        };

        /// <summary>
        /// A hand-made board from rows written top first (easier to read), with the frame implied: the rows are used as
        /// given, the entry is the bottom row's cell at <paramref name="entryX"/>.
        /// </summary>
        public static RoundLevel Board(string[] rowsTopFirst, RoundPod[] pods, int[][] tray, int entryX, RoundBridgeChoice[]? bridge = null, int number = 1)
        {
            string[] rows = rowsTopFirst.Reverse().ToArray();
            int w = rows[0].Length;
            return new RoundLevel(number, w, rows.Length, rows, pods, tray.Select(c => (IReadOnlyList<int>)c).ToArray(), new[] { entryX }, bridge);
        }

        /// <summary>The same level with <paramref name="latches"/> (and "latch" among its mechanics).</summary>
        public static RoundLevel WithLatchesForTests(this RoundLevel level, IReadOnlyList<RoundLatch> latches) =>
            new RoundLevel(level.Number, level.Width, level.Height, level.RowsBottomFirst, level.Pods, level.Tray, level.Entries, level.Bridge,
                mechanics: level.Mechanics.Where(m => m != "latch").Concat(latches.Count > 0 ? new[] { "latch" } : Array.Empty<string>()).ToArray(),
                hiddenCells: level.HiddenCells, latches: latches);

        /// <summary>The cell index of (x, y), y counted from the bottom row.</summary>
        public static int Cell(RoundLevel level, int x, int y) => y * level.Width + x;
    }
}
