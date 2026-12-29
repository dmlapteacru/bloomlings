using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Bloomlings.Content.Json;
using Bloomlings.Core.Rounds;
using Newtonsoft.Json.Linq;

namespace Bloomlings.Content.Rounds
{
    /// <summary>
    /// Reads and writes the round formats of spec 006 (<c>round-level.v1</c>, <c>round-picture.v1</c>,
    /// <c>round-proof.v1</c>; contracts in <c>specs/006-round-levels-in-game/contracts/</c>, embedded as
    /// <see cref="Schemas.SchemaResources.RoundLevel"/> and its siblings) and reads the conformance fixtures
    /// (<c>round-conformance.v1</c>). Like the legacy readers, the checks are written by hand from the schemas (no schema
    /// library in the runtime): unknown properties, missing required ones, ranges, constants and patterns are refused with
    /// the JSON path; the pipeline evaluates the embedded schemas as well. Beyond the schemas, the readers check what the
    /// model needs to be usable: rows of the declared size, entry and bridge cells on the board. The definition rules
    /// (accounting, tray partition, groups …) are <c>RoundLevelValidator</c>'s. Writing is canonical (sorted keys).
    /// </summary>
    public static class RoundJson
    {
        public const string LevelFormat = "round-level.v1";

        public const string PictureFormat = "round-picture.v1";

        public const string ProofFormat = "round-proof.v1";

        public const string HeroId = "sprig-bridge";

        private const string Codes = RoundMaterial.Codes;

        private static readonly Regex PictureId = new Regex("^P[0-9]{4}$", RegexOptions.CultureInvariant);

        private static readonly Regex LevelRow = new Regex("^[" + Codes + ".#]+$", RegexOptions.CultureInvariant);

        private static readonly Regex PictureRow = new Regex("^[" + Codes + ".#b]+$", RegexOptions.CultureInvariant);

        private static readonly Regex PodCode = new Regex("^[" + Codes + "]$", RegexOptions.CultureInvariant);

        private static readonly Regex Group = new Regex("^[A-Z][0-9]*$", RegexOptions.CultureInvariant);

        private static readonly Regex Sha256 = new Regex("^[0-9a-f]{64}$", RegexOptions.CultureInvariant);

        private static readonly Regex Date = new Regex("^[0-9]{4}-[0-9]{2}-[0-9]{2}$", RegexOptions.CultureInvariant);

        private static readonly string[] Mechanics = { "hidden", "links", "bridge", "cells", "latch", "canal", "shutters", "repair", "bud", "well", "seed" };

        // ---------------------------------------------------------------- round-level.v1

        public static RoundLevel ReadLevel(string json) => ReadLevel(JsonDoc.ParseObject(json, LevelFormat), string.Empty);

        public static RoundLevel ReadLevel(JObject root, string path)
        {
            JsonDoc.AllowOnly(root, path, "format", "number", "definitionVersion", "class", "introduction", "picture", "board", "capacity", "pods", "tray", "seeds", "latches", "repair", "mechanics", "exception", "engine");
            Const(JsonDoc.Required(root, path, "format"), JsonDoc.Join(path, "format"), LevelFormat);
            int number = JsonDoc.Int(JsonDoc.Required(root, path, "number"), JsonDoc.Join(path, "number"), min: 1);
            int definitionVersion = JsonDoc.Int(JsonDoc.Required(root, path, "definitionVersion"), JsonDoc.Join(path, "definitionVersion"), min: 1);
            RoundClass roundClass = ParseClass(JsonDoc.Required(root, path, "class"), JsonDoc.Join(path, "class"));

            RoundIntroduction? introduction = null;
            JToken? introToken = JsonDoc.Optional(root, "introduction");
            if (introToken != null)
            {
                string at = JsonDoc.Join(path, "introduction");
                JObject intro = JsonDoc.Object(introToken, at);
                JsonDoc.AllowOnly(intro, at, "mechanic", "second");
                introduction = new RoundIntroduction(
                    OneOf(JsonDoc.Required(intro, at, "mechanic"), JsonDoc.Join(at, "mechanic"), Mechanics),
                    JsonDoc.Bool(JsonDoc.Required(intro, at, "second"), JsonDoc.Join(at, "second")));
            }

            string picturePath = JsonDoc.Join(path, "picture");
            JObject picture = JsonDoc.Object(JsonDoc.Required(root, path, "picture"), picturePath);
            JsonDoc.AllowOnly(picture, picturePath, "id", "version");
            string pictureId = Match(JsonDoc.Required(picture, picturePath, "id"), JsonDoc.Join(picturePath, "id"), PictureId);
            int pictureVersion = JsonDoc.Int(JsonDoc.Required(picture, picturePath, "version"), JsonDoc.Join(picturePath, "version"), min: 1);

            string boardPath = JsonDoc.Join(path, "board");
            JObject board = JsonDoc.Object(JsonDoc.Required(root, path, "board"), boardPath);
            JsonDoc.AllowOnly(board, boardPath, "w", "h", "rowsBottomFirst", "entries", "hero", "overlay", "hiddenCells", "recolor", "channel", "shutters", "buds", "wells");
            int w = JsonDoc.Int(JsonDoc.Required(board, boardPath, "w"), JsonDoc.Join(boardPath, "w"), 7, RoundLevel.MaxSide);
            int h = JsonDoc.Int(JsonDoc.Required(board, boardPath, "h"), JsonDoc.Join(boardPath, "h"), 8, RoundLevel.MaxSide);
            string rowsPath = JsonDoc.Join(boardPath, "rowsBottomFirst");
            List<string> rows = Strings(JsonDoc.Array(JsonDoc.Required(board, boardPath, "rowsBottomFirst"), rowsPath), rowsPath, LevelRow);
            CheckShape(rows, w, h, rowsPath);
            string entriesPath = JsonDoc.Join(boardPath, "entries");
            JArray entriesArray = JsonDoc.Array(JsonDoc.Required(board, boardPath, "entries"), entriesPath, minItems: 1);
            var entries = new int[entriesArray.Count];
            for (int i = 0; i < entries.Length; i++)
            {
                entries[i] = Cell(entriesArray[i], JsonDoc.Index(entriesPath, i), w * h);
            }

            List<RoundBridgeChoice>? bridge = null;
            JToken? heroToken = JsonDoc.Optional(board, "hero");
            if (heroToken != null)
            {
                string heroPath = JsonDoc.Join(boardPath, "hero");
                JObject hero = JsonDoc.Object(heroToken, heroPath);
                JsonDoc.AllowOnly(hero, heroPath, "id", "choices");
                Const(JsonDoc.Required(hero, heroPath, "id"), JsonDoc.Join(heroPath, "id"), HeroId);
                string choicesPath = JsonDoc.Join(heroPath, "choices");
                JArray choices = JsonDoc.Array(JsonDoc.Required(hero, heroPath, "choices"), choicesPath, 2, 2);
                bridge = new List<RoundBridgeChoice>();
                for (int i = 0; i < choices.Count; i++)
                {
                    string at = JsonDoc.Index(choicesPath, i);
                    JObject choice = JsonDoc.Object(choices[i], at);
                    JsonDoc.AllowOnly(choice, at, "cell", "anchor", "label", "shown");
                    JToken? shown = JsonDoc.Optional(choice, "shown");
                    if (shown != null && JsonDoc.Bool(shown, JsonDoc.Join(at, "shown")))
                    {
                        throw new ContentFormatException(JsonDoc.Join(at, "shown"), "is written only as false (absent means shown)");
                    }

                    bridge.Add(new RoundBridgeChoice(
                        Cell(JsonDoc.Required(choice, at, "cell"), JsonDoc.Join(at, "cell"), w * h),
                        Cell(JsonDoc.Required(choice, at, "anchor"), JsonDoc.Join(at, "anchor"), w * h),
                        JsonDoc.String(JsonDoc.Required(choice, at, "label"), JsonDoc.Join(at, "label")),
                        shown == null));
                }
            }

            RoundOverlay? overlay = null;
            JToken? overlayToken = JsonDoc.Optional(board, "overlay");
            if (overlayToken != null)
            {
                string overlayPath = JsonDoc.Join(boardPath, "overlay");
                JObject overlayObject = JsonDoc.Object(overlayToken, overlayPath);
                JsonDoc.AllowOnly(overlayObject, overlayPath, "walls", "sites", "keys", "water");
                // a bridge's two sites, or none on an overlay of key spots only (the owner's amendment of 2026-11-03)
                List<(int X, int Y)> sites = PictureCells(JsonDoc.Required(overlayObject, overlayPath, "sites"), JsonDoc.Join(overlayPath, "sites"), w - 4, h - 4, 0, 2);
                if (sites.Count == 1)
                {
                    throw new ContentFormatException(JsonDoc.Join(overlayPath, "sites"), "an overlay has two bridge sites or none");
                }

                JToken? keysToken = JsonDoc.Optional(overlayObject, "keys");
                // the water ring round a water channel's island (rules 17 §8 «Остров за водой», 2026-11-07)
                JToken? waterToken = JsonDoc.Optional(overlayObject, "water");
                overlay = new RoundOverlay(
                    PictureCells(JsonDoc.Required(overlayObject, overlayPath, "walls"), JsonDoc.Join(overlayPath, "walls"), w - 4, h - 4),
                    sites,
                    keysToken == null ? null : PictureCells(keysToken, JsonDoc.Join(overlayPath, "keys"), w - 4, h - 4, 1),
                    waterToken == null ? null : PictureCells(waterToken, JsonDoc.Join(overlayPath, "water"), w - 4, h - 4, 1));
            }

            // The level's recolouring (rules 17 §3 and §6, 2026-11-01): [x, y, "C"] inside the picture, one entry per cell;
            // absent means none. That each paints a material cell of the picture another material is the picture ↔ board
            // check's (RoundPictureBoard.Of).
            List<(int X, int Y, char Code)>? recolor = null;
            JToken? recolorToken = JsonDoc.Optional(board, "recolor");
            if (recolorToken != null)
            {
                string recolorPath = JsonDoc.Join(boardPath, "recolor");
                JArray recolorArray = JsonDoc.Array(recolorToken, recolorPath, minItems: 1);
                recolor = new List<(int X, int Y, char Code)>(recolorArray.Count);
                var seen = new HashSet<(int, int)>();
                for (int i = 0; i < recolorArray.Count; i++)
                {
                    string at = JsonDoc.Index(recolorPath, i);
                    JArray entry = JsonDoc.Array(recolorArray[i], at, 3, 3);
                    int x = JsonDoc.Int(entry[0], JsonDoc.Index(at, 0), 0, w - 5);
                    int y = JsonDoc.Int(entry[1], JsonDoc.Index(at, 1), 0, h - 5);
                    string code = Match(entry[2], JsonDoc.Index(at, 2), PodCode);
                    if (!seen.Add((x, y)))
                    {
                        throw new ContentFormatException(at, $"picture cell ({x},{y}) is recoloured twice");
                    }

                    recolor.Add((x, y, code[0]));
                }
            }

            // Hidden cells (rules 17 §8 «Скрытые клетки», 2026-11-01): sorted, unique cell indices; absent means none. That
            // each is a material cell and that the level has no hidden pods is the validator's (RoundLevelValidator).
            int[]? hiddenCells = null;
            JToken? hiddenToken = JsonDoc.Optional(board, "hiddenCells");
            if (hiddenToken != null)
            {
                string hiddenPath = JsonDoc.Join(boardPath, "hiddenCells");
                JArray hiddenArray = JsonDoc.Array(hiddenToken, hiddenPath, minItems: 1);
                hiddenCells = new int[hiddenArray.Count];
                for (int i = 0; i < hiddenCells.Length; i++)
                {
                    hiddenCells[i] = Cell(hiddenArray[i], JsonDoc.Index(hiddenPath, i), w * h);
                    if (i > 0 && hiddenCells[i] <= hiddenCells[i - 1])
                    {
                        throw new ContentFormatException(JsonDoc.Index(hiddenPath, i), "hidden cells must be sorted ascending and unique");
                    }
                }
            }

            // The Drop water channel (rules 17 §8, 2026-11-05): {spring, exits: [{cell, route, rideUs} × 2]}; absent means none.
            // That the cells are empty non-entry cells, the routes orthogonal and the spring reachable is the validator's.
            RoundChannel? channel = null;
            JToken? channelToken = JsonDoc.Optional(board, "channel");
            if (channelToken != null)
            {
                string channelPath = JsonDoc.Join(boardPath, "channel");
                JObject ch = JsonDoc.Object(channelToken, channelPath);
                JsonDoc.AllowOnly(ch, channelPath, "spring", "exits");
                int spring = Cell(JsonDoc.Required(ch, channelPath, "spring"), JsonDoc.Join(channelPath, "spring"), w * h);
                string exitsPath = JsonDoc.Join(channelPath, "exits");
                JArray exitsArray = JsonDoc.Array(JsonDoc.Required(ch, channelPath, "exits"), exitsPath, 2, 2);
                var exits = new List<RoundChannelExit>(2);
                for (int i = 0; i < exitsArray.Count; i++)
                {
                    string at = JsonDoc.Index(exitsPath, i);
                    JObject exit = JsonDoc.Object(exitsArray[i], at);
                    JsonDoc.AllowOnly(exit, at, "cell", "route", "rideUs");
                    string routePath = JsonDoc.Join(at, "route");
                    JArray routeArray = JsonDoc.Array(JsonDoc.Required(exit, at, "route"), routePath, minItems: 2);
                    var route = new int[routeArray.Count];
                    for (int k = 0; k < route.Length; k++)
                    {
                        route[k] = Cell(routeArray[k], JsonDoc.Index(routePath, k), w * h);
                    }

                    exits.Add(new RoundChannelExit(
                        Cell(JsonDoc.Required(exit, at, "cell"), JsonDoc.Join(at, "cell"), w * h),
                        route,
                        Long(JsonDoc.Required(exit, at, "rideUs"), JsonDoc.Join(at, "rideUs"), 1000, 10_000_000)));
                }

                channel = new RoundChannel(spring, exits);
            }

            // The wooden shutters (rules 17 §8, 2026-11-05): [{cells, code, count}]; absent means none. That the cells form a
            // rectangle of material cells and the counts can be reached is the validator's.
            List<RoundShutter>? shutters = null;
            JToken? shuttersToken = JsonDoc.Optional(board, "shutters");
            if (shuttersToken != null)
            {
                string shuttersPath = JsonDoc.Join(boardPath, "shutters");
                JArray shutterArray = JsonDoc.Array(shuttersToken, shuttersPath, minItems: 1);
                shutters = new List<RoundShutter>(shutterArray.Count);
                for (int i = 0; i < shutterArray.Count; i++)
                {
                    string at = JsonDoc.Index(shuttersPath, i);
                    JObject shutter = JsonDoc.Object(shutterArray[i], at);
                    JsonDoc.AllowOnly(shutter, at, "cells", "code", "count");
                    string cellsPath = JsonDoc.Join(at, "cells");
                    JArray cellArray = JsonDoc.Array(JsonDoc.Required(shutter, at, "cells"), cellsPath, minItems: 1);
                    var cellList = new int[cellArray.Count];
                    for (int k = 0; k < cellList.Length; k++)
                    {
                        cellList[k] = Cell(cellArray[k], JsonDoc.Index(cellsPath, k), w * h);
                        if (k > 0 && cellList[k] <= cellList[k - 1])
                        {
                            throw new ContentFormatException(JsonDoc.Index(cellsPath, k), "shutter cells must be sorted ascending and unique");
                        }
                    }

                    string code = Match(JsonDoc.Required(shutter, at, "code"), JsonDoc.Join(at, "code"), PodCode);
                    shutters.Add(new RoundShutter(cellList, code[0], JsonDoc.Int(JsonDoc.Required(shutter, at, "count"), JsonDoc.Join(at, "count"), min: 1)));
                }
            }

            // Bloom's closed buds (rules 17 §8, 2026-12-24): [{cells, count}]; absent means none. That the cells form a rectangle
            // of material cells under no shutter or other bud and the counts can be reached is the validator's.
            List<RoundBud>? buds = null;
            JToken? budsToken = JsonDoc.Optional(board, "buds");
            if (budsToken != null)
            {
                string budsPath = JsonDoc.Join(boardPath, "buds");
                JArray budArray = JsonDoc.Array(budsToken, budsPath, minItems: 1);
                buds = new List<RoundBud>(budArray.Count);
                for (int i = 0; i < budArray.Count; i++)
                {
                    string at = JsonDoc.Index(budsPath, i);
                    JObject bud = JsonDoc.Object(budArray[i], at);
                    JsonDoc.AllowOnly(bud, at, "cells", "count");
                    string cellsPath = JsonDoc.Join(at, "cells");
                    JArray cellArray = JsonDoc.Array(JsonDoc.Required(bud, at, "cells"), cellsPath, minItems: 1);
                    var cellList = new int[cellArray.Count];
                    for (int k = 0; k < cellList.Length; k++)
                    {
                        cellList[k] = Cell(cellArray[k], JsonDoc.Index(cellsPath, k), w * h);
                        if (k > 0 && cellList[k] <= cellList[k - 1])
                        {
                            throw new ContentFormatException(JsonDoc.Index(cellsPath, k), "bud cells must be sorted ascending and unique");
                        }
                    }

                    buds.Add(new RoundBud(cellList, JsonDoc.Int(JsonDoc.Required(bud, at, "count"), JsonDoc.Join(at, "count"), min: 1)));
                }
            }

            // Drop's wells (rules 17 §8, 2026-12-27): [{cells, code, count}]; absent means none. That the cells form a rectangle of
            // empty cells free of other objects and that every well can be filled is the validator's.
            List<RoundWell>? wells = null;
            JToken? wellsToken = JsonDoc.Optional(board, "wells");
            if (wellsToken != null)
            {
                string wellsPath = JsonDoc.Join(boardPath, "wells");
                JArray wellArray = JsonDoc.Array(wellsToken, wellsPath, minItems: 1);
                wells = new List<RoundWell>(wellArray.Count);
                for (int i = 0; i < wellArray.Count; i++)
                {
                    string at = JsonDoc.Index(wellsPath, i);
                    JObject well = JsonDoc.Object(wellArray[i], at);
                    JsonDoc.AllowOnly(well, at, "cells", "code", "count");
                    string cellsPath = JsonDoc.Join(at, "cells");
                    JArray cellArray = JsonDoc.Array(JsonDoc.Required(well, at, "cells"), cellsPath, minItems: 1);
                    var cellList = new int[cellArray.Count];
                    for (int k = 0; k < cellList.Length; k++)
                    {
                        cellList[k] = Cell(cellArray[k], JsonDoc.Index(cellsPath, k), w * h);
                        if (k > 0 && cellList[k] <= cellList[k - 1])
                        {
                            throw new ContentFormatException(JsonDoc.Index(cellsPath, k), "well cells must be sorted ascending and unique");
                        }
                    }

                    string code = Match(JsonDoc.Required(well, at, "code"), JsonDoc.Join(at, "code"), PodCode);
                    wells.Add(new RoundWell(cellList, code[0], JsonDoc.Int(JsonDoc.Required(well, at, "count"), JsonDoc.Join(at, "count"), min: 1)));
                }
            }

            // Twig's repair of the fifth place (rules 17 §8, 2026-12-13): {code, count}; absent means none. That the material is
            // on the board and the count reachable is the validator's.
            RoundRepair? repair = null;
            JToken? repairToken = JsonDoc.Optional(root, "repair");
            if (repairToken != null)
            {
                string at = JsonDoc.Join(path, "repair");
                JObject r = JsonDoc.Object(repairToken, at);
                JsonDoc.AllowOnly(r, at, "code", "count");
                string code = Match(JsonDoc.Required(r, at, "code"), JsonDoc.Join(at, "code"), PodCode);
                repair = new RoundRepair(code[0], JsonDoc.Int(JsonDoc.Required(r, at, "count"), JsonDoc.Join(at, "count"), min: 1));
            }

            int capacity = JsonDoc.Int(JsonDoc.Required(root, path, "capacity"), JsonDoc.Join(path, "capacity"));
            if (capacity != 5)
            {
                throw new ContentFormatException(JsonDoc.Join(path, "capacity"), $"must be 5, got {capacity}");
            }

            string podsPath = JsonDoc.Join(path, "pods");
            JArray podsArray = JsonDoc.Array(JsonDoc.Required(root, path, "pods"), podsPath, minItems: 2);
            var pods = new List<RoundPod>(podsArray.Count);
            for (int i = 0; i < podsArray.Count; i++)
            {
                string at = JsonDoc.Index(podsPath, i);
                JObject pod = JsonDoc.Object(podsArray[i], at);
                JsonDoc.AllowOnly(pod, at, "code", "count", "mystery", "group");
                string code = Match(JsonDoc.Required(pod, at, "code"), JsonDoc.Join(at, "code"), PodCode);
                int count = JsonDoc.Int(JsonDoc.Required(pod, at, "count"), JsonDoc.Join(at, "count"), 1, 60);
                RoundMystery mystery = RoundMystery.None;
                JToken? mysteryToken = JsonDoc.Optional(pod, "mystery");
                if (mysteryToken != null)
                {
                    Const(mysteryToken, JsonDoc.Join(at, "mystery"), "depth");
                    mystery = RoundMystery.Depth;
                }

                JToken? groupToken = JsonDoc.Optional(pod, "group");
                string? group = groupToken == null ? null : Match(groupToken, JsonDoc.Join(at, "group"), Group);
                pods.Add(new RoundPod(code[0], count, mystery, group));
            }

            string trayPath = JsonDoc.Join(path, "tray");
            JArray trayArray = JsonDoc.Array(JsonDoc.Required(root, path, "tray"), trayPath, 2, 6);
            var tray = new List<IReadOnlyList<int>>(trayArray.Count);
            for (int c = 0; c < trayArray.Count; c++)
            {
                string at = JsonDoc.Index(trayPath, c);
                JArray column = JsonDoc.Array(trayArray[c], at, minItems: 1);
                var indices = new int[column.Count];
                for (int k = 0; k < indices.Length; k++)
                {
                    indices[k] = JsonDoc.Int(column[k], JsonDoc.Index(at, k), min: 0);
                }

                tray.Add(indices);
            }

            // Bloom's seeds (rules 17 §8, 2026-12-28): {parent, child, columns: [a, b]} each; absent means none. That the parent stands
            // in a column, the child in none and both are single and shown is the validator's.
            List<RoundSeed>? seeds = null;
            JToken? seedsToken = JsonDoc.Optional(root, "seeds");
            if (seedsToken != null)
            {
                string seedsPath = JsonDoc.Join(path, "seeds");
                JArray seedArray = JsonDoc.Array(seedsToken, seedsPath, minItems: 1);
                seeds = new List<RoundSeed>(seedArray.Count);
                for (int i = 0; i < seedArray.Count; i++)
                {
                    string at = JsonDoc.Index(seedsPath, i);
                    JObject seed = JsonDoc.Object(seedArray[i], at);
                    JsonDoc.AllowOnly(seed, at, "parent", "child", "columns");
                    string columnsPath = JsonDoc.Join(at, "columns");
                    JArray columns = JsonDoc.Array(JsonDoc.Required(seed, at, "columns"), columnsPath, minItems: 2, maxItems: 2);
                    seeds.Add(new RoundSeed(
                        JsonDoc.Int(JsonDoc.Required(seed, at, "parent"), JsonDoc.Join(at, "parent"), 0, pods.Count - 1),
                        JsonDoc.Int(JsonDoc.Required(seed, at, "child"), JsonDoc.Join(at, "child"), 0, pods.Count - 1),
                        new[] { JsonDoc.Int(columns[0], JsonDoc.Index(columnsPath, 0), 0, tray.Count - 1), JsonDoc.Int(columns[1], JsonDoc.Index(columnsPath, 1), 0, tray.Count - 1) }));
                }
            }

            // Latch + acorn key (rules 17 §8, 2026-11-01): {column, depth, key} each; absent means none. That each column
            // exists, a pod stands behind it, the key is an empty non-entry cell and can be reached is the validator's.
            List<RoundLatch>? latches = null;
            JToken? latchesToken = JsonDoc.Optional(root, "latches");
            if (latchesToken != null)
            {
                string latchesPath = JsonDoc.Join(path, "latches");
                JArray latchArray = JsonDoc.Array(latchesToken, latchesPath, minItems: 1);
                latches = new List<RoundLatch>(latchArray.Count);
                for (int i = 0; i < latchArray.Count; i++)
                {
                    string at = JsonDoc.Index(latchesPath, i);
                    JObject latch = JsonDoc.Object(latchArray[i], at);
                    JsonDoc.AllowOnly(latch, at, "column", "depth", "key");
                    latches.Add(new RoundLatch(
                        JsonDoc.Int(JsonDoc.Required(latch, at, "column"), JsonDoc.Join(at, "column"), min: 0),
                        JsonDoc.Int(JsonDoc.Required(latch, at, "depth"), JsonDoc.Join(at, "depth"), min: 0),
                        Cell(JsonDoc.Required(latch, at, "key"), JsonDoc.Join(at, "key"), w * h)));
                }
            }

            string mechanicsPath = JsonDoc.Join(path, "mechanics");
            JArray mechanicsArray = JsonDoc.Array(JsonDoc.Required(root, path, "mechanics"), mechanicsPath);
            var mechanics = new List<string>(mechanicsArray.Count);
            for (int i = 0; i < mechanicsArray.Count; i++)
            {
                string mechanic = OneOf(mechanicsArray[i], JsonDoc.Index(mechanicsPath, i), Mechanics);
                if (mechanics.Contains(mechanic))
                {
                    throw new ContentFormatException(JsonDoc.Index(mechanicsPath, i), $"'{mechanic}' is listed twice");
                }

                mechanics.Add(mechanic);
            }

            RoundException? exception = null;
            JToken? exceptionToken = JsonDoc.Optional(root, "exception");
            if (exceptionToken != null)
            {
                string at = JsonDoc.Join(path, "exception");
                JObject ex = JsonDoc.Object(exceptionToken, at);
                JsonDoc.AllowOnly(ex, at, "rule", "reason", "decidedBy", "decidedAt");
                exception = new RoundException(
                    JsonDoc.String(JsonDoc.Required(ex, at, "rule"), JsonDoc.Join(at, "rule")),
                    JsonDoc.String(JsonDoc.Required(ex, at, "reason"), JsonDoc.Join(at, "reason")),
                    Const(JsonDoc.Required(ex, at, "decidedBy"), JsonDoc.Join(at, "decidedBy"), "owner"),
                    Match(JsonDoc.Required(ex, at, "decidedAt"), JsonDoc.Join(at, "decidedAt"), Date));
            }

            RoundEngineVersion engine = ReadEngine(JsonDoc.Required(root, path, "engine"), JsonDoc.Join(path, "engine"));

            return new RoundLevel(
                number,
                w,
                h,
                rows,
                pods,
                tray,
                entries,
                bridge,
                capacity,
                roundClass,
                definitionVersion,
                introduction,
                pictureId,
                pictureVersion,
                mechanics,
                exception,
                engine,
                overlay,
                hiddenCells,
                recolor,
                latches,
                channel,
                shutters,
                repair,
                buds,
                wells,
                seeds);
        }

        public static string WriteLevel(RoundLevel level, bool indented = true) => CanonicalJson.Write(ToJObject(level), indented);

        public static JObject ToJObject(RoundLevel level)
        {
            if (level.PictureId == null)
            {
                throw new ArgumentException($"L{level.Number}: round-level.v1 requires a picture reference.", nameof(level));
            }

            if (level.Engine == null)
            {
                throw new ArgumentException($"L{level.Number}: round-level.v1 requires the engine fingerprints.", nameof(level));
            }

            var board = new JObject
            {
                ["w"] = level.Width,
                ["h"] = level.Height,
                ["rowsBottomFirst"] = new JArray(ToArray(level.RowsBottomFirst)),
                ["entries"] = new JArray(ToArray(level.Entries)),
            };
            if (level.Bridge != null)
            {
                var choices = new JArray();
                foreach (RoundBridgeChoice choice in level.Bridge)
                {
                    var item = new JObject { ["cell"] = choice.Cell, ["anchor"] = choice.Anchor, ["label"] = choice.Label };
                    if (!choice.Shown)
                    {
                        // Presentation (17 §8 as amended on 2026-10-31): only a site hidden at the start is written.
                        item["shown"] = false;
                    }

                    choices.Add(item);
                }

                board["hero"] = new JObject { ["id"] = HeroId, ["choices"] = choices };
            }

            if (level.Overlay != null)
            {
                var overlayJson = new JObject { ["walls"] = PictureCells(level.Overlay.Walls), ["sites"] = PictureCells(level.Overlay.Sites) };
                if (level.Overlay.Keys.Count > 0)
                {
                    overlayJson["keys"] = PictureCells(level.Overlay.Keys);
                }

                if (level.Overlay.Water.Count > 0)
                {
                    overlayJson["water"] = PictureCells(level.Overlay.Water);
                }

                board["overlay"] = overlayJson;
            }

            if (level.Recolor.Count > 0)
            {
                var recolor = new JArray();
                foreach ((int x, int y, char code) in level.Recolor)
                {
                    recolor.Add(new JArray(x, y, code.ToString()));
                }

                board["recolor"] = recolor;
            }

            if (level.HiddenCells.Count > 0)
            {
                var hidden = new List<int>(level.HiddenCells);
                hidden.Sort();
                board["hiddenCells"] = new JArray(ToArray(hidden));
            }

            if (level.Channel != null)
            {
                var exits = new JArray();
                foreach (RoundChannelExit exit in level.Channel.Exits)
                {
                    exits.Add(new JObject { ["cell"] = exit.Cell, ["route"] = new JArray(ToArray(exit.Route)), ["rideUs"] = exit.RideUs });
                }

                board["channel"] = new JObject { ["spring"] = level.Channel.Spring, ["exits"] = exits };
            }

            if (level.Shutters.Count > 0)
            {
                var shutters = new JArray();
                foreach (RoundShutter shutter in level.Shutters)
                {
                    var cells = new List<int>(shutter.Cells);
                    cells.Sort();
                    shutters.Add(new JObject { ["cells"] = new JArray(ToArray(cells)), ["code"] = shutter.Code.ToString(), ["count"] = shutter.Count });
                }

                board["shutters"] = shutters;
            }

            if (level.Buds.Count > 0)
            {
                var buds = new JArray();
                foreach (RoundBud bud in level.Buds)
                {
                    var cells = new List<int>(bud.Cells);
                    cells.Sort();
                    buds.Add(new JObject { ["cells"] = new JArray(ToArray(cells)), ["count"] = bud.Count });
                }

                board["buds"] = buds;
            }

            if (level.Wells.Count > 0)
            {
                var wells = new JArray();
                foreach (RoundWell well in level.Wells)
                {
                    var cells = new List<int>(well.Cells);
                    cells.Sort();
                    wells.Add(new JObject { ["cells"] = new JArray(ToArray(cells)), ["code"] = well.Code.ToString(), ["count"] = well.Count });
                }

                board["wells"] = wells;
            }

            var pods = new JArray();
            foreach (RoundPod pod in level.Pods)
            {
                var item = new JObject { ["code"] = pod.Code.ToString(), ["count"] = pod.Count };
                if (pod.Mystery == RoundMystery.Depth)
                {
                    item["mystery"] = "depth";
                }
                else if (pod.Mystery != RoundMystery.None)
                {
                    throw new ArgumentException($"L{level.Number}: round-level.v1 has only depth mystery pods, not {pod.Mystery}.", nameof(level));
                }

                if (pod.Group != null)
                {
                    item["group"] = pod.Group;
                }

                pods.Add(item);
            }

            var tray = new JArray();
            foreach (IReadOnlyList<int> column in level.Tray)
            {
                tray.Add(new JArray(ToArray(column)));
            }

            var root = new JObject
            {
                ["format"] = LevelFormat,
                ["number"] = level.Number,
                ["definitionVersion"] = level.DefinitionVersion,
                ["class"] = ClassName(level.Class),
                ["picture"] = new JObject { ["id"] = level.PictureId, ["version"] = level.PictureVersion },
                ["board"] = board,
                ["capacity"] = level.Capacity,
                ["pods"] = pods,
                ["tray"] = tray,
                ["mechanics"] = new JArray(ToArray(level.Mechanics)),
                ["engine"] = WriteEngine(level.Engine),
            };
            if (level.Seeds.Count > 0)
            {
                var seeds = new JArray();
                foreach (RoundSeed seed in level.Seeds)
                {
                    seeds.Add(new JObject { ["parent"] = seed.Parent, ["child"] = seed.Child, ["columns"] = new JArray(ToArray(seed.Columns)) });
                }

                root["seeds"] = seeds;
            }

            if (level.Latches.Count > 0)
            {
                var latches = new JArray();
                foreach (RoundLatch latch in level.Latches)
                {
                    latches.Add(new JObject { ["column"] = latch.Column, ["depth"] = latch.Depth, ["key"] = latch.Key });
                }

                root["latches"] = latches;
            }

            if (level.Repair != null)
            {
                root["repair"] = new JObject { ["code"] = level.Repair.Code.ToString(), ["count"] = level.Repair.Count };
            }

            if (level.Introduction != null)
            {
                root["introduction"] = new JObject { ["mechanic"] = level.Introduction.Mechanic, ["second"] = level.Introduction.Second };
            }

            if (level.Exception != null)
            {
                root["exception"] = new JObject
                {
                    ["rule"] = level.Exception.Rule,
                    ["reason"] = level.Exception.Reason,
                    ["decidedBy"] = level.Exception.DecidedBy,
                    ["decidedAt"] = level.Exception.DecidedAt,
                };
            }

            return root;
        }

        // ---------------------------------------------------------------- round-picture.v1

        public static RoundPicture ReadPicture(string json) => ReadPicture(JsonDoc.ParseObject(json, PictureFormat), string.Empty);

        public static RoundPicture ReadPicture(JObject root, string path)
        {
            JsonDoc.AllowOnly(root, path, "format", "id", "version", "title", "family", "direction", "subject", "source", "w", "h", "rows", "approval", "rights");
            Const(JsonDoc.Required(root, path, "format"), JsonDoc.Join(path, "format"), PictureFormat);
            string id = Match(JsonDoc.Required(root, path, "id"), JsonDoc.Join(path, "id"), PictureId);
            int version = JsonDoc.Int(JsonDoc.Required(root, path, "version"), JsonDoc.Join(path, "version"), min: 1);
            string title = JsonDoc.String(JsonDoc.Required(root, path, "title"), JsonDoc.Join(path, "title"));
            if (title.Length == 0)
            {
                throw new ContentFormatException(JsonDoc.Join(path, "title"), "must not be empty");
            }

            int w = JsonDoc.Int(JsonDoc.Required(root, path, "w"), JsonDoc.Join(path, "w"), 1, RoundPicture.MaxSide);
            int h = JsonDoc.Int(JsonDoc.Required(root, path, "h"), JsonDoc.Join(path, "h"), 1, RoundPicture.MaxSide);
            string rowsPath = JsonDoc.Join(path, "rows");
            List<string> rows = Strings(JsonDoc.Array(JsonDoc.Required(root, path, "rows"), rowsPath, minItems: 1), rowsPath, PictureRow);
            CheckShape(rows, w, h, rowsPath);

            string approvalPath = JsonDoc.Join(path, "approval");
            JObject approval = JsonDoc.Object(JsonDoc.Required(root, path, "approval"), approvalPath);
            JsonDoc.AllowOnly(approval, approvalPath, "status", "by", "decidedAt");
            Const(JsonDoc.Required(approval, approvalPath, "status"), JsonDoc.Join(approvalPath, "status"), "approved");
            Const(JsonDoc.Required(approval, approvalPath, "by"), JsonDoc.Join(approvalPath, "by"), "owner");
            string decidedAt = JsonDoc.String(JsonDoc.Required(approval, approvalPath, "decidedAt"), JsonDoc.Join(approvalPath, "decidedAt"));
            string rightsPath = JsonDoc.Join(path, "rights");
            string rights = JsonDoc.String(JsonDoc.Required(root, path, "rights"), rightsPath);
            if (rights != RoundPicture.OwnRights && rights != RoundPicture.OwnerRights)
            {
                throw new ContentFormatException(rightsPath, "must be \"own\" or \"owner\"");
            }

            return new RoundPicture(
                id,
                version,
                title,
                w,
                h,
                rows,
                decidedAt,
                OptionalString(root, path, "family"),
                OptionalString(root, path, "direction"),
                OptionalString(root, path, "subject"),
                OptionalString(root, path, "source"),
                rights);
        }

        public static string WritePicture(RoundPicture picture, bool indented = true) => CanonicalJson.Write(ToJObject(picture), indented);

        public static JObject ToJObject(RoundPicture picture)
        {
            var root = new JObject
            {
                ["format"] = PictureFormat,
                ["id"] = picture.Id,
                ["version"] = picture.Version,
                ["title"] = picture.Title,
                ["w"] = picture.Width,
                ["h"] = picture.Height,
                ["rows"] = new JArray(ToArray(picture.RowsTopFirst)),
                ["approval"] = new JObject { ["status"] = "approved", ["by"] = "owner", ["decidedAt"] = picture.DecidedAt },
                ["rights"] = picture.Rights,
            };
            AddOptional(root, "family", picture.Family);
            AddOptional(root, "direction", picture.Direction);
            AddOptional(root, "subject", picture.Subject);
            AddOptional(root, "source", picture.Source);
            return root;
        }

        // ---------------------------------------------------------------- round-proof.v1

        public static RoundProof ReadProof(string json) => ReadProof(JsonDoc.ParseObject(json, ProofFormat), string.Empty);

        public static RoundProof ReadProof(JObject root, string path)
        {
            JsonDoc.AllowOnly(root, path, "format", "number", "definitionVersion", "solution", "randomTest", "checks", "audit", "engine");
            Const(JsonDoc.Required(root, path, "format"), JsonDoc.Join(path, "format"), ProofFormat);
            int number = JsonDoc.Int(JsonDoc.Required(root, path, "number"), JsonDoc.Join(path, "number"), min: 1);
            int definitionVersion = JsonDoc.Int(JsonDoc.Required(root, path, "definitionVersion"), JsonDoc.Join(path, "definitionVersion"), min: 1);

            string solutionPath = JsonDoc.Join(path, "solution");
            JObject solution = JsonDoc.Object(JsonDoc.Required(root, path, "solution"), solutionPath);
            JsonDoc.AllowOnly(solution, solutionPath, "commands", "outcome", "endUs");
            string commandsPath = JsonDoc.Join(solutionPath, "commands");
            IReadOnlyList<RoundCommand> commands = ReadCommands(JsonDoc.Array(JsonDoc.Required(solution, solutionPath, "commands"), commandsPath, minItems: 1), commandsPath);
            Const(JsonDoc.Required(solution, solutionPath, "outcome"), JsonDoc.Join(solutionPath, "outcome"), "Won");
            long endUs = Long(JsonDoc.Required(solution, solutionPath, "endUs"), JsonDoc.Join(solutionPath, "endUs"), min: 0);

            string randomPath = JsonDoc.Join(path, "randomTest");
            JObject random = JsonDoc.Object(JsonDoc.Required(root, path, "randomTest"), randomPath);
            JsonDoc.AllowOnly(random, randomPath, "policy", "seedBase", "runs", "wins", "share", "wilson95", "classOfShare", "borderline", "bridge", "exit");
            Const(JsonDoc.Required(random, randomPath, "policy"), JsonDoc.Join(randomPath, "policy"), RoundRandomTest.PolicyName);
            long seedBase = Long(JsonDoc.Required(random, randomPath, "seedBase"), JsonDoc.Join(randomPath, "seedBase"));
            int runs = JsonDoc.Int(JsonDoc.Required(random, randomPath, "runs"), JsonDoc.Join(randomPath, "runs"));
            if (runs != 100 && runs != 400)
            {
                throw new ContentFormatException(JsonDoc.Join(randomPath, "runs"), $"must be 100 or 400, got {runs}");
            }

            int wins = JsonDoc.Int(JsonDoc.Required(random, randomPath, "wins"), JsonDoc.Join(randomPath, "wins"), min: 0);
            decimal share = JsonDoc.Number(JsonDoc.Required(random, randomPath, "share"), JsonDoc.Join(randomPath, "share"), 0m, 1m);
            string wilsonPath = JsonDoc.Join(randomPath, "wilson95");
            JArray wilson = JsonDoc.Array(JsonDoc.Required(random, randomPath, "wilson95"), wilsonPath, 2, 2);
            decimal low = JsonDoc.Number(wilson[0], JsonDoc.Index(wilsonPath, 0), decimal.MinValue, decimal.MaxValue);
            decimal high = JsonDoc.Number(wilson[1], JsonDoc.Index(wilsonPath, 1), decimal.MinValue, decimal.MaxValue);
            RoundClass classOfShare = ParseClass(JsonDoc.Required(random, randomPath, "classOfShare"), JsonDoc.Join(randomPath, "classOfShare"));
            JToken? borderlineToken = JsonDoc.Optional(random, "borderline");
            bool? borderline = borderlineToken == null ? (bool?)null : JsonDoc.Bool(borderlineToken, JsonDoc.Join(randomPath, "borderline"));
            JToken? bridgeToken = JsonDoc.Optional(random, "bridge");
            int? bridge = bridgeToken == null ? (int?)null : JsonDoc.Int(bridgeToken, JsonDoc.Join(randomPath, "bridge"), min: 0);
            JToken? exitToken = JsonDoc.Optional(random, "exit");
            int? exit = exitToken == null ? (int?)null : JsonDoc.Int(exitToken, JsonDoc.Join(randomPath, "exit"), min: 0);

            JObject checks = JsonDoc.Object(JsonDoc.Required(root, path, "checks"), JsonDoc.Join(path, "checks"));

            string auditPath = JsonDoc.Join(path, "audit");
            JObject audit = JsonDoc.Object(JsonDoc.Required(root, path, "audit"), auditPath);
            JsonDoc.AllowOnly(audit, auditPath, "result", "report", "notes");
            string result = OneOf(JsonDoc.Required(audit, auditPath, "result"), JsonDoc.Join(auditPath, "result"), new[] { RoundAudit.Ok, RoundAudit.OkWithException });
            string report = JsonDoc.String(JsonDoc.Required(audit, auditPath, "report"), JsonDoc.Join(auditPath, "report"));
            List<string>? notes = null;
            JToken? notesToken = JsonDoc.Optional(audit, "notes");
            if (notesToken != null)
            {
                string notesPath = JsonDoc.Join(auditPath, "notes");
                notes = Strings(JsonDoc.Array(notesToken, notesPath), notesPath, null);
            }

            RoundEngineVersion engine = ReadEngine(JsonDoc.Required(root, path, "engine"), JsonDoc.Join(path, "engine"));
            return new RoundProof(
                number,
                definitionVersion,
                new RoundSolution(commands, endUs),
                new RoundRandomTest(seedBase, runs, wins, share, low, high, classOfShare, borderline, bridge, exit),
                checks,
                new RoundAudit(result, report, notes),
                engine);
        }

        public static string WriteProof(RoundProof proof, bool indented = true) => CanonicalJson.Write(ToJObject(proof), indented);

        public static JObject ToJObject(RoundProof proof)
        {
            RoundRandomTest random = proof.RandomTest;
            var randomTest = new JObject
            {
                ["policy"] = random.Policy,
                ["seedBase"] = random.SeedBase,
                ["runs"] = random.Runs,
                ["wins"] = random.Wins,
                ["share"] = new JValue(random.Share),
                ["wilson95"] = new JArray(new JValue(random.WilsonLow), new JValue(random.WilsonHigh)),
                ["classOfShare"] = ClassName(random.ClassOfShare),
            };
            if (random.Borderline.HasValue)
            {
                randomTest["borderline"] = random.Borderline.Value;
            }

            if (random.Bridge.HasValue)
            {
                randomTest["bridge"] = random.Bridge.Value;
            }

            if (random.Exit.HasValue)
            {
                randomTest["exit"] = random.Exit.Value;
            }

            var audit = new JObject { ["result"] = proof.Audit.Result, ["report"] = proof.Audit.Report };
            if (proof.Audit.Notes != null)
            {
                audit["notes"] = new JArray(ToArray(proof.Audit.Notes));
            }

            return new JObject
            {
                ["format"] = ProofFormat,
                ["number"] = proof.Number,
                ["definitionVersion"] = proof.DefinitionVersion,
                ["solution"] = new JObject
                {
                    ["commands"] = WriteCommands(proof.Solution.Commands),
                    ["outcome"] = proof.Solution.Outcome,
                    ["endUs"] = proof.Solution.EndUs,
                },
                ["randomTest"] = randomTest,
                ["checks"] = proof.Checks,
                ["audit"] = audit,
                ["engine"] = WriteEngine(proof.Engine),
            };
        }

        // ---------------------------------------------------------------- round-conformance.v1

        /// <summary>Reads a conformance fixture; unknown properties are kept (the format has no schema contract).</summary>
        public static RoundConformanceFixture ReadFixture(string json)
        {
            const string path = "";
            JObject root = JsonDoc.ParseObject(json, RoundConformanceFixture.Format);
            Const(JsonDoc.Required(root, path, "format"), "format", RoundConformanceFixture.Format);
            int number = JsonDoc.Int(JsonDoc.Required(root, path, "number"), "number", min: 1);
            int definitionVersion = JsonDoc.Int(JsonDoc.Required(root, path, "definitionVersion"), "definitionVersion", min: 1);
            RoundEngineVersion engine = ReadEngine(JsonDoc.Required(root, path, "engine"), "engine");

            JObject solution = JsonDoc.Object(JsonDoc.Required(root, path, "solution"), "solution");
            JArray windowsArray = JsonDoc.Array(JsonDoc.Required(solution, "solution", "windows"), "solution.windows");
            var windows = new List<RoundFixtureWindow>(windowsArray.Count);
            for (int i = 0; i < windowsArray.Count; i++)
            {
                string at = JsonDoc.Index("solution.windows", i);
                JObject window = JsonDoc.Object(windowsArray[i], at);
                windows.Add(new RoundFixtureWindow(
                    ReadCommand(JsonDoc.Required(window, at, "command"), JsonDoc.Join(at, "command")),
                    JsonDoc.String(JsonDoc.Required(window, at, "events"), JsonDoc.Join(at, "events")),
                    JsonDoc.String(JsonDoc.Required(window, at, "signature"), JsonDoc.Join(at, "signature"))));
            }

            JObject random = JsonDoc.Object(JsonDoc.Required(root, path, "random"), "random");
            JArray gamesArray = JsonDoc.Array(JsonDoc.Required(random, "random", "games"), "random.games");
            var games = new List<RoundFixtureGame>(gamesArray.Count);
            for (int i = 0; i < gamesArray.Count; i++)
            {
                string at = JsonDoc.Index("random.games", i);
                JObject game = JsonDoc.Object(gamesArray[i], at);
                games.Add(new RoundFixtureGame(
                    Long(JsonDoc.Required(game, at, "seed"), JsonDoc.Join(at, "seed")),
                    JsonDoc.String(JsonDoc.Required(game, at, "outcome"), JsonDoc.Join(at, "outcome")),
                    Long(JsonDoc.Required(game, at, "endUs"), JsonDoc.Join(at, "endUs"), min: 0),
                    JsonDoc.String(JsonDoc.Required(game, at, "finalSignature"), JsonDoc.Join(at, "finalSignature"))));
            }

            var owner = new List<RoundFixtureAttempt>();
            JToken? ownerToken = JsonDoc.Optional(root, "owner");
            if (ownerToken != null)
            {
                JArray attempts = JsonDoc.Array(ownerToken, "owner");
                for (int i = 0; i < attempts.Count; i++)
                {
                    string at = JsonDoc.Index("owner", i);
                    JObject attempt = JsonDoc.Object(attempts[i], at);
                    owner.Add(new RoundFixtureAttempt(
                        JsonDoc.String(JsonDoc.Required(attempt, at, "source"), JsonDoc.Join(at, "source")),
                        JsonDoc.String(JsonDoc.Required(attempt, at, "attempt"), JsonDoc.Join(at, "attempt")),
                        ReadCommands(JsonDoc.Array(JsonDoc.Required(attempt, at, "commands"), JsonDoc.Join(at, "commands")), JsonDoc.Join(at, "commands")),
                        JsonDoc.String(JsonDoc.Required(attempt, at, "outcome"), JsonDoc.Join(at, "outcome")),
                        Long(JsonDoc.Required(attempt, at, "endUs"), JsonDoc.Join(at, "endUs"), min: 0),
                        JsonDoc.String(JsonDoc.Required(attempt, at, "finalSignature"), JsonDoc.Join(at, "finalSignature"))));
                }
            }

            return new RoundConformanceFixture(
                number,
                definitionVersion,
                engine,
                windows,
                JsonDoc.String(JsonDoc.Required(solution, "solution", "outcome"), "solution.outcome"),
                Long(JsonDoc.Required(solution, "solution", "endUs"), "solution.endUs", min: 0),
                JsonDoc.String(JsonDoc.Required(solution, "solution", "finalSignature"), "solution.finalSignature"),
                JsonDoc.String(JsonDoc.Required(random, "random", "policy"), "random.policy"),
                Long(JsonDoc.Required(random, "random", "seedBase"), "random.seedBase"),
                JsonDoc.Int(JsonDoc.Required(random, "random", "runs"), "random.runs", min: 0),
                games,
                JsonDoc.Int(JsonDoc.Required(random, "random", "wins"), "random.wins", min: 0),
                owner,
                root,
                JsonDoc.Optional(random, "bridge") is JToken bridge ? JsonDoc.Int(bridge, "random.bridge", min: 0) : (int?)null,
                JsonDoc.Optional(random, "exit") is JToken exit ? JsonDoc.Int(exit, "random.exit", min: 0) : (int?)null);
        }

        // ---------------------------------------------------------------- shared

        /// <summary>The wire name of a class: <c>Normal</c>, <c>Hard</c>, <c>Super Hard</c>.</summary>
        public static string ClassName(RoundClass roundClass) => roundClass switch
        {
            RoundClass.Normal => "Normal",
            RoundClass.Hard => "Hard",
            RoundClass.SuperHard => "Super Hard",
            _ => throw new ArgumentOutOfRangeException(nameof(roundClass)),
        };

        public static RoundEngineVersion ReadEngine(JToken token, string path)
        {
            JObject engine = JsonDoc.Object(token, path);
            JsonDoc.AllowOnly(engine, path, "rules", "timeline", "palette", "clock");
            return new RoundEngineVersion(
                Match(JsonDoc.Required(engine, path, "rules"), JsonDoc.Join(path, "rules"), Sha256),
                Match(JsonDoc.Required(engine, path, "timeline"), JsonDoc.Join(path, "timeline"), Sha256),
                Match(JsonDoc.Required(engine, path, "palette"), JsonDoc.Join(path, "palette"), Sha256),
                Match(JsonDoc.Required(engine, path, "clock"), JsonDoc.Join(path, "clock"), Sha256));
        }

        public static JObject WriteEngine(RoundEngineVersion engine) => new JObject
        {
            ["rules"] = engine.Rules,
            ["timeline"] = engine.Timeline,
            ["palette"] = engine.Palette,
            ["clock"] = engine.Clock,
        };

        /// <summary>Whether two fingerprint sets are the same engine.</summary>
        public static bool SameEngine(RoundEngineVersion? a, RoundEngineVersion? b) =>
            a != null && b != null
            && string.Equals(a.Rules, b.Rules, StringComparison.Ordinal)
            && string.Equals(a.Timeline, b.Timeline, StringComparison.Ordinal)
            && string.Equals(a.Palette, b.Palette, StringComparison.Ordinal)
            && string.Equals(a.Clock, b.Clock, StringComparison.Ordinal);

        public static JArray WriteCommands(IEnumerable<RoundCommand> commands)
        {
            var array = new JArray();
            foreach (RoundCommand command in commands)
            {
                array.Add(command.Type switch
                {
                    RoundCommandType.Tap => new JObject { ["type"] = "tap", ["pod"] = command.Index, ["atUs"] = command.AtUs },
                    RoundCommandType.Bridge => new JObject { ["type"] = "bridge", ["choice"] = command.Index, ["atUs"] = command.AtUs },
                    RoundCommandType.Channel => new JObject { ["type"] = "channel", ["exit"] = command.Index, ["atUs"] = command.AtUs },
                    _ => new JObject { ["type"] = "plant", ["seed"] = command.Seed, ["column"] = command.Index, ["atUs"] = command.AtUs },
                });
            }

            return array;
        }

        private static IReadOnlyList<RoundCommand> ReadCommands(JArray array, string path)
        {
            var commands = new List<RoundCommand>(array.Count);
            for (int i = 0; i < array.Count; i++)
            {
                commands.Add(ReadCommand(array[i], JsonDoc.Index(path, i)));
            }

            return commands;
        }

        private static RoundCommand ReadCommand(JToken token, string path)
        {
            JObject command = JsonDoc.Object(token, path);
            string type = OneOf(JsonDoc.Required(command, path, "type"), JsonDoc.Join(path, "type"), new[] { "tap", "bridge", "channel", "plant" });
            if (type == "plant")
            {
                JsonDoc.AllowOnly(command, path, "type", "seed", "column", "atUs");
                return new RoundCommand(
                    RoundCommandType.Plant,
                    JsonDoc.Int(JsonDoc.Required(command, path, "column"), JsonDoc.Join(path, "column"), min: 0),
                    Long(JsonDoc.Required(command, path, "atUs"), JsonDoc.Join(path, "atUs"), min: 0),
                    JsonDoc.Int(JsonDoc.Required(command, path, "seed"), JsonDoc.Join(path, "seed"), min: 0));
            }

            string indexName = type == "tap" ? "pod" : type == "bridge" ? "choice" : "exit";
            JsonDoc.AllowOnly(command, path, "type", indexName, "atUs");
            return new RoundCommand(
                type == "tap" ? RoundCommandType.Tap : type == "bridge" ? RoundCommandType.Bridge : RoundCommandType.Channel,
                JsonDoc.Int(JsonDoc.Required(command, path, indexName), JsonDoc.Join(path, indexName), min: 0),
                Long(JsonDoc.Required(command, path, "atUs"), JsonDoc.Join(path, "atUs"), min: 0));
        }

        private static RoundClass ParseClass(JToken token, string path) =>
            OneOf(token, path, new[] { "Normal", "Hard", "Super Hard" }) switch
            {
                "Normal" => RoundClass.Normal,
                "Hard" => RoundClass.Hard,
                _ => RoundClass.SuperHard,
            };

        private static long Long(JToken token, string path, long min = long.MinValue, long max = long.MaxValue)
        {
            if (token.Type != JTokenType.Integer)
            {
                throw new ContentFormatException(path, "expected an integer");
            }

            long value = token.Value<long>();
            if (value < min || value > max)
            {
                throw new ContentFormatException(path, $"{value} is outside {min}..{max}");
            }

            return value;
        }

        // An overlay's cells: [x, y] pairs in picture coordinates (x from the left, y from the top) inside the picture (its
        // sites are exactly two, the bridge's choice group).
        private static List<(int X, int Y)> PictureCells(JToken token, string path, int pictureWidth, int pictureHeight, int minItems = 0, int maxItems = int.MaxValue)
        {
            JArray array = JsonDoc.Array(token, path, minItems, maxItems);
            var cells = new List<(int X, int Y)>(array.Count);
            for (int i = 0; i < array.Count; i++)
            {
                string at = JsonDoc.Index(path, i);
                JArray pair = JsonDoc.Array(array[i], at, 2, 2);
                int x = JsonDoc.Int(pair[0], JsonDoc.Index(at, 0), 0, pictureWidth - 1);
                int y = JsonDoc.Int(pair[1], JsonDoc.Index(at, 1), 0, pictureHeight - 1);
                cells.Add((x, y));
            }

            return cells;
        }

        private static JArray PictureCells(IReadOnlyList<(int X, int Y)> cells)
        {
            var array = new JArray();
            foreach ((int x, int y) in cells)
            {
                array.Add(new JArray(x, y));
            }

            return array;
        }

        private static int Cell(JToken token, string path, int cells)
        {
            int cell = JsonDoc.Int(token, path, min: 0);
            if (cell >= cells)
            {
                throw new ContentFormatException(path, $"cell {cell} is off the board ({cells} cells)");
            }

            return cell;
        }

        private static string Const(JToken token, string path, string expected)
        {
            string value = JsonDoc.String(token, path);
            if (!string.Equals(value, expected, StringComparison.Ordinal))
            {
                throw new ContentFormatException(path, $"must be '{expected}', got '{value}'");
            }

            return value;
        }

        private static string OneOf(JToken token, string path, string[] allowed)
        {
            string value = JsonDoc.String(token, path);
            if (Array.IndexOf(allowed, value) < 0)
            {
                throw new ContentFormatException(path, $"'{value}' is not one of: {string.Join(", ", allowed)}");
            }

            return value;
        }

        private static string Match(JToken token, string path, Regex pattern)
        {
            string value = JsonDoc.String(token, path);
            if (!pattern.IsMatch(value))
            {
                throw new ContentFormatException(path, $"'{value}' must match {pattern}");
            }

            return value;
        }

        private static List<string> Strings(JArray array, string path, Regex? pattern)
        {
            var list = new List<string>(array.Count);
            for (int i = 0; i < array.Count; i++)
            {
                list.Add(pattern == null ? JsonDoc.String(array[i], JsonDoc.Index(path, i)) : Match(array[i], JsonDoc.Index(path, i), pattern));
            }

            return list;
        }

        private static void CheckShape(IReadOnlyList<string> rows, int w, int h, string path)
        {
            if (rows.Count != h)
            {
                throw new ContentFormatException(path, $"expected {h} rows (h), got {rows.Count}");
            }

            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i].Length != w)
                {
                    throw new ContentFormatException(JsonDoc.Index(path, i), $"expected {w} cells (w), got {rows[i].Length}");
                }
            }
        }

        private static string? OptionalString(JObject obj, string path, string name)
        {
            JToken? token = JsonDoc.Optional(obj, name);
            return token == null ? null : JsonDoc.String(token, JsonDoc.Join(path, name));
        }

        private static void AddOptional(JObject obj, string name, string? value)
        {
            if (value != null)
            {
                obj[name] = value;
            }
        }

        private static object[] ToArray<T>(IReadOnlyList<T> list)
        {
            var array = new object[list.Count];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = list[i]!;
            }

            return array;
        }
    }
}
