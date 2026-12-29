using Bloomlings.Client.Meta.MiniGames;
// Renders the full playtest's designed screens for each design board frame, checks them, and writes the asset inventory.
// See the project file. Usage: dotnet run --project playtest/preview [-- --out <dir>] [--inventory] [--frames 7,8,9]
// [--shape 19.5x9] (one screen shape only, for a quick look; the checks then cover that shape alone)
// [--before <sheet.png>] (also writes before-after.jpg: that sheet above the new one, spec 003 FR-029)
// [--sounds] (only writes the synthesized clips as WAV files and a listening schedule to <out>/sounds, spec 005 FR-042)
// [--perf] [--csv <file>] (only runs the frame-time harness, Perf.cs: a journey through the screens at 60 fps with the
// APK's picture cache, per screen ms a frame, C# picture rasters and cache misses; --csv also writes every frame;
// --perf-serial renders the pictures' rows on one thread, --perf-draw really draws the frames, --perf-verbose prints each,
// --perf-store <dir> keeps the made pictures there as the APK does between launches: run twice to see a later launch,
// --perf-allocs lists what the level's frames allocate by type, --perf-warm warms pictures ahead as the APK does: an idle
// Home makes the next likely screens' pictures on a worker, IPictureWarmer)
// [--rounds [<published dir>]] (only the round levels as the APKs run them, spec 006: Home, the round level placeholder,
// the dev row's jump and "new levels soon", from a published round set; RoundsPreview.cs)
// [--board-cubes <published dir> <level> <out dir>] (only the board cube look-dev sheet of 2026-11-03: the level in each
// look of BoardCubeLook.Variants; BoardCubeSheet.cs)
// [--channel-shutters <out dir>] (only the look mock of the water channel and the wooden shutters; ChannelShutterMock.cs)
// [--repair <out dir>] (only the look mock of Twig's repair of the fifth place; RepairMock.cs)
// [--bud <out dir>] (only the look mock of Bloom's closed bud; BudMock.cs)
// [--well-motion <out dir>] (Drop's well in a level as a film's frames; WellFrames.cs)
// [--seed-motion <out dir>] (Bloom's seed in a level as a film's frames; SeedFrames.cs)
// [--bud-sheet <out dir>] (only the bud's look in fixed states on one sheet; the kit's BudArt.cs)
// [--bud-parity <out dir>] (only the bud's look by Skia against the kit's raster, with the bound and the times; BudParity.cs)
// [--board-after <published dir> <out dir> <level>...] (only those levels in the game's cube look, after-*.png)
// [--board-compare <published dir> <level> <out dir> <ref close-up> <its cell px> <ref screen> <x,y,w,h>] (E, E2, reference)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest;
using Bloomlings.Playtest.Design;
using Bloomlings.Playtest.Preview;
using SkiaSharp;

string root = FindRoot();
string? mosaicPilotRoot = null;
string? artLibraryRegistry = null;
string artLibraryLevels = "1-2500";
bool mosaicGameStates = false;
string outDir = Path.Combine(root, "playtest", "preview", "out");
string? before = null;
HashSet<int>? only = null;
bool checkOnly = false; // --check: every frame drawn and checked, no picture encoded or written
bool quick = false; // --quick: the frames alone, without the loading and picture checks after them
(int Index, int Count) part = (0, 1); // --shard i/n: every n-th frame from the i-th; the checks after the frames are shard 0's
string? slotsFile = null; // --slots <file>: the slots this shard drew, for --coverage
string? timesFile = null; // --times <file>: what each frame took
bool sounds = false;
bool promoMotion = false;
bool progressMotion = false;
bool explainerMotion = false;
bool dropletMotion = false;
(string Folder, int Milestone, int Rewards)? dropletPassage = null;
bool ladybugMotion = false;
bool luckyMotion = false;
bool butterflyMotion = false;
bool flowerPopMotion = false;
bool butterflyBench = false;
bool treasureMotion = false;
bool rooftopMotion = false;
bool earthDayMotion = false;
bool passMotion = false, passTwo = false;
string? stagesMotion = null;
(string Folder, string Which)? challengeFilm = null;
(string Folder, string? Kind)? claimMotion = null;
(string Folder, bool End)? shopAnimations = null;
(string Folder, float Seconds)? clearDrafts = null;
bool memoryMotion = false, memoryLoading = false, trailLoading = false, bingoLoading = false, wellLoading = false, seedLoading = false, claimLoading = false, challengeLoading = false, howTo = false;
string? bubblesMotion = null;
bool barsMotion = false;
bool gardenMotion = false;
(string Folder, string Part)? gardenDig = null;
(string Folder, int Table, int Rewards)? slingshotPassage = null;
(string Folder, string? What, int Rewards, string Game)? chestFilm = null;
(string File, string Game)? chestPassage = null;
string? chestAhead = null;
(string Folder, int Garden, int Rewards)? gardenPassage = null;
(string Folder, int Recipe, int Rewards)? nectarPassage = null;
bool balloonMotion = false;
bool twigMotion = false, slingshotMotion = false, slingshotQuick = false, slingshotDrafts = false;
bool teamMotion = false;
bool profileMotion = false;
bool rewardMotion = false;
bool teamCards = false;
bool albumMotion = false;
bool mosaicPilot = false;
bool auditLaunch = false;
string? shape = null;
bool perf = false;
bool roundsPreview = false;
(string Rounds, string Out)? latchStills = null;
(string Levels, string Out)? islandStills = null;
string? channelShutters = null;
string? repair = null;
string? bud = null;
string? budSheet = null;
string? budParity = null;
(string Rounds, string Out, int Level, string Tag)? linkStills = null;
(int Level, float Seconds, string Out, string? Style)? clearVideo = null;
(string Rounds, int Level, string Out)? boardCubes = null;
(string Rounds, string Out, List<int> Levels)? boardAfter = null;
string[]? boardCompare = null;
string? roundsFolder = null;
string? csv = null;
float purchaseSize = ProfileGameDesign.PurchaseScale;
string? purchaseComparison = null;
for (int i = 0; i < args.Length; i++)
{
    if (args[i] == "--audit-launch")
    {
        auditLaunch = true;
    }
    else if (args[i] == "--clear-video" && i + 3 < args.Length)
    {
        // --clear-video <level> <seconds> <out dir> [style id]: review frames of a round level's walkers (ClearVideo)
        string? styleId = i + 4 < args.Length && !args[i + 4].StartsWith("--", StringComparison.Ordinal) ? args[i + 4] : null;
        clearVideo = (int.Parse(args[i + 1], System.Globalization.CultureInfo.InvariantCulture), float.Parse(args[i + 2], System.Globalization.CultureInfo.InvariantCulture), args[i + 3], styleId);
        i += styleId != null ? 4 : 3;
    }
    else if (args[i] == "--slingshot-time")
    {
        // --slingshot-time [frames] [draft|fair] [packs]: the biggest Slingshot+ table's renderer, painting and raster times (SlingshotPhysicsTiming)
        SlingshotPhysicsTiming.Stages = SlingshotReview.Named(args.Contains("draft") ? "draft" : args.Contains("fair") ? "fair" : "");
        SlingshotPhysicsTiming.Packs = args.Contains("packs");
        bool counted = i + 1 < args.Length && !args[i + 1].StartsWith("--", StringComparison.Ordinal);
        return SlingshotPhysicsTiming.Run(counted ? int.Parse(args[i + 1], System.Globalization.CultureInfo.InvariantCulture) : 200);
    }
    else if (args[i] == "--slingshot-lineup" && i + 1 < args.Length)
    {
        // --slingshot-lineup <out.png> [kind,kind…]: every Slingshot+ kind large and at the game's size, in seven turns (SlingshotReview)
        PhysicsItemKind[]? kindsAsked = i + 2 < args.Length && !args[i + 2].StartsWith("--", StringComparison.Ordinal) ? Array.ConvertAll(args[i + 2].Split(','), k => Enum.Parse<PhysicsItemKind>(k, true)) : null;
        return SlingshotReview.Lineup(args[i + 1], kindsAsked);
    }
    else if (args[i] == "--slingshot-looks" && i + 1 < args.Length)
    {
        // --slingshot-looks <out.png> [kind,kind…]: every look of the yard's kinds, whole and struck, and the acorn (SlingshotLooksReview)
        PhysicsItemKind[]? looksAsked = i + 2 < args.Length && !args[i + 2].StartsWith("--", StringComparison.Ordinal) ? Array.ConvertAll(args[i + 2].Split(','), k => k == "Acorn" ? VolumeItem.NoKind : Enum.Parse<PhysicsItemKind>(k, true)) : null;
        return SlingshotLooksReview.Looks(args[i + 1], looksAsked);
    }
    else if (args[i] == "--slingshot-pack" && i + 1 < args.Length)
    {
        // --slingshot-pack <out.png>: two packed tables of the yard's things, large and at the game's size (SlingshotLooksReview)
        return SlingshotLooksReview.Pack(args[i + 1]);
    }
    else if (args[i] == "--slingshot-check" && i + 2 < args.Length)
    {
        // --slingshot-check <samples|game> <out dir> [kind,kind…]: the forms in many turns against a true depth picture (SlingshotFormCheck)
        return SlingshotFormCheck.Run(args[i + 1] == "samples" ? new SlingshotFormsDemo() : null, args[i + 2], i + 3 < args.Length && !args[i + 3].StartsWith("--", StringComparison.Ordinal) ? args[i + 3] : null);
    }
    else if (args[i] == "--slingshot-table" && i + 1 < args.Length)
    {
        // --slingshot-table <out.png>: every look of the laid table's things, and three trial tables packed with them (SlingshotFormsGallery)
        return SlingshotFormsGallery.Run(args[i + 1]);
    }
    else if (args[i] == "--slingshot-ahead")
    {
        // --slingshot-ahead [draft|fair]: whether a shot asks for a picture not made before it, which would hold a phone's frame (SlingshotPhysicsTiming)
        SlingshotPhysicsTiming.Stages = SlingshotReview.Named(args.Contains("draft") ? "draft" : args.Contains("fair") ? "fair" : "");
        return SlingshotPhysicsTiming.Ahead();
    }
    else if (args[i] == "--slingshot-breaks" && i + 1 < args.Length)
    {
        // --slingshot-breaks <out.png> [Kind:look[:shut],..]: how things break, eight moments each, at twice the game's size and at it (SlingshotFormsGallery)
        return SlingshotFormsGallery.Breaks(args[i + 1], i + 2 < args.Length && !args[i + 2].StartsWith("--", StringComparison.Ordinal) ? args[i + 2] : null);
    }
    else if (args[i] == "--slingshot-camera" && i + 1 < args.Length)
    {
        // --slingshot-camera <degrees>, before one of Slingshot+'s review tools: its pictures through a camera of so many degrees (PhysicsView.CameraDegrees)
        PhysicsView.CameraDegrees = float.Parse(args[++i], System.Globalization.CultureInfo.InvariantCulture);
    }
    else if (args[i] == "--slingshot-film" && i + 4 < args.Length)
    {
        // --slingshot-film <table 1-6, a trial pack: stall, cans, bricks, jars, draft-1 to draft-8, the building set's drafts, or fair-1 to fair-6, the packs of 2026-12-21> <u> <v> <out.png>: twelve moments of one shot as the page draws them (SlingshotReview.Film)
        System.Globalization.CultureInfo plain = System.Globalization.CultureInfo.InvariantCulture;
        return SlingshotReview.Film(args[i + 1], float.Parse(args[i + 2], plain), float.Parse(args[i + 3], plain), args[i + 4]);
    }
    else if (args[i] == "--slingshot-play" && i + 3 < args.Length)
    {
        // --slingshot-play <table> <seed> <out dir> [shots] [shape] [quick]: the casual bot's run on a table (1-6, draft-1 …, fair-1 …), a sheet of sixteen moments for each shot, or with "quick" a tap about every second and ten moments of each second (SlingshotPlayFilm)
        if (args.Contains("quick"))
        {
            return SlingshotPlayFilm.Quick(args[i + 1], int.Parse(args[i + 2], System.Globalization.CultureInfo.InvariantCulture), args[i + 3], i + 4 < args.Length && int.TryParse(args[i + 4], out int taps) ? taps : 6, i + 5 < args.Length && args[i + 5] != "quick" ? args[i + 5] : "19.5x9");
        }

        return SlingshotPlayFilm.Run(args[i + 1], int.Parse(args[i + 2], System.Globalization.CultureInfo.InvariantCulture), args[i + 3], i + 4 < args.Length ? int.Parse(args[i + 4], System.Globalization.CultureInfo.InvariantCulture) : 60, i + 5 < args.Length ? args[i + 5] : "19.5x9");
    }
    else if (args[i] == "--slingshot-tables" && i + 1 < args.Length)
    {
        // --slingshot-tables <out dir> [name]: every Slingshot+ table as placed, on the page's scene, a picture each (<name>-1.png …) and all on one sheet; the names "draft" and "fair": the building set's drafts, the packs of 2026-12-21 (SlingshotReview.Tables)
        string tables = i + 2 < args.Length && !args[i + 2].StartsWith("--", StringComparison.Ordinal) ? args[i + 2] : "table";
        return SlingshotReview.Tables(args[i + 1], tables, tables == "draft" || tables == "fair" ? SlingshotReview.Named(tables) : null);
    }
    else if (args[i] == "--slingshot-textures" && i + 1 < args.Length)
    {
        // --slingshot-textures <out.png> [folder] [pixels]: the building set painted by the game and in flat pictures on the templates, side by side (SlingshotSetReview)
        return SlingshotSetReview.Textures(args[i + 1], i + 2 < args.Length && !args[i + 2].StartsWith("--", StringComparison.Ordinal) ? args[i + 2] : null, i + 3 < args.Length && int.TryParse(args[i + 3], out int side) ? side : 512);
    }
    else if (args[i] == "--slingshot-stage" && i + 1 < args.Length)
    {
        // --slingshot-stage <out dir> [scene,scene…|all] [degrees]: Slingshot+'s scene, its tables, ground and shadows, and through a camera of so many degrees (SlingshotStageReview)
        string? scenesAsked = i + 2 < args.Length && !args[i + 2].StartsWith("--", StringComparison.Ordinal) && args[i + 2] != "all" ? args[i + 2] : null;
        return SlingshotStageReview.Run(args[i + 1], scenesAsked, i + 3 < args.Length && float.TryParse(args[i + 3], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float degrees) ? degrees : 0f);
    }
    else if (args[i] == "--slingshot-scene")
    {
        // --slingshot-scene [degrees]: the tables and what stands, falls and lies round them, drawn in the renderer's order against a true depth picture (SlingshotSceneCheck)
        return SlingshotSceneCheck.Run(i + 1 < args.Length && float.TryParse(args[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float seen) ? seen : 0f);
    }
    else if (args[i] == "--slingshot-view" && i + 1 < args.Length)
    {
        // --slingshot-view <out.png>: three moments of Slingshot+ without perspective and through a gentle camera, for the owner (SlingshotStageReview)
        return SlingshotStageReview.Compare(args[i + 1]);
    }
    else if (args[i] == "--slingshot-forms" && i + 1 < args.Length)
    {
        // --slingshot-forms <out.png>: the forms' engine's samples in the same turns, and on a table beside it (<out>-table.png)
        return SlingshotReview.Forms(args[i + 1]);
    }
    else if (args[i] == "--board-compare" && i + 7 < args.Length)
    {
        // --board-compare <published dir> <level> <out dir> <reference close-up> <its cell px> <reference screen> <x,y,w,h>
        boardCompare = args[(i + 1)..(i + 8)];
        i += 7;
    }
    else if (args[i] == "--board-after" && i + 3 < args.Length)
    {
        // --board-after <published dir> <out dir> <level>...: levels in the game's cube look (BoardCubeSheet.After)
        var afterLevels = new List<int>();
        int first = i + 3;
        for (i = first; i < args.Length && !args[i].StartsWith("--", StringComparison.Ordinal); i++)
        {
            afterLevels.Add(int.Parse(args[i], System.Globalization.CultureInfo.InvariantCulture));
        }

        boardAfter = (Path.GetFullPath(args[first - 2]), Path.GetFullPath(args[first - 1]), afterLevels);
        i--;
    }
    else if (args[i] == "--board-cubes" && i + 3 < args.Length)
    {
        // --board-cubes <published dir> <level> <out dir>: the board cube looks side by side (BoardCubeSheet)
        boardCubes = (Path.GetFullPath(args[i + 1]), int.Parse(args[i + 2], System.Globalization.CultureInfo.InvariantCulture), Path.GetFullPath(args[i + 3]));
        i += 3;
    }
    else if (args[i] == "--channel-shutters" && i + 1 < args.Length)
    {
        // --channel-shutters <out dir>: the look mock of the water channel and the wooden shutters (ChannelShutterMock)
        channelShutters = Path.GetFullPath(args[++i]);
    }
    else if (args[i] == "--bud-parity" && i + 1 < args.Length)
    {
        // --bud-parity <out dir>: the bud's look by Skia and by the kit's raster side by side (ChannelShutterMock.WriteBudParity)
        budParity = Path.GetFullPath(args[++i]);
    }
    else if (args[i] == "--well-motion" && i + 1 < args.Length)
    {
        // --well-motion <dir>: Drop's well in the dev level as a film at its true speed, 60 frames a second, from its first Bloomlings to the way through it (Fixtures.WellFilm)
        Fixtures.WellFilm(root, Path.GetFullPath(args[i + 1]));
        return 0;
    }
    else if (args[i] == "--seed-motion" && i + 1 < args.Length)
    {
        // --seed-motion <dir>: Bloom's seed in the dev level as a film at its true speed, 60 frames a second, from its pod's tap to the new pod's landing (Fixtures.SeedFilm)
        Fixtures.SeedFilm(root, Path.GetFullPath(args[i + 1]));
        return 0;
    }
    else if (args[i] == "--bud-sheet" && i + 1 < args.Length)
    {
        // --bud-sheet <out dir>: the bud's look in fixed states on one sheet (BudMock.WriteBudSheet)
        budSheet = Path.GetFullPath(args[++i]);
    }
    else if (args[i] == "--bud" && i + 1 < args.Length)
    {
        // --bud <out dir>: the look mock of Bloom's closed bud (BudMock)
        bud = Path.GetFullPath(args[++i]);
    }
    else if (args[i] == "--repair" && i + 1 < args.Length)
    {
        // --repair <out dir>: the look mock of Twig's repair of the fifth place (RepairMock)
        repair = Path.GetFullPath(args[++i]);
    }
    else if (args[i] == "--island-stills" && i + 2 < args.Length)
    {
        // --island-stills <levels dir> <out dir>: the water channel's island on rebuilt levels for the owner (IslandStills)
        islandStills = (Path.GetFullPath(args[i + 1]), Path.GetFullPath(args[i + 2]));
        i += 2;
    }
    else if (args[i] == "--latch-stills" && i + 2 < args.Length)
    {
        // --latch-stills <rounds dir> <out dir>: the latch's look for the owner's review (LatchStills)
        latchStills = (Path.GetFullPath(args[i + 1]), Path.GetFullPath(args[i + 2]));
        i += 2;
    }
    else if (args[i] == "--link-stills" && i + 2 < args.Length)
    {
        // --link-stills <rounds dir> <out dir> [level] [tag]: the hidden link partner's marks and the walkers' size (LinkStills)
        int linkLevel = 54;
        string linkTag = "now";
        int used = 2;
        if (i + 3 < args.Length && int.TryParse(args[i + 3], System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out int parsed))
        {
            linkLevel = parsed;
            used = 3;
            if (i + 4 < args.Length && !args[i + 4].StartsWith("--", StringComparison.Ordinal))
            {
                linkTag = args[i + 4];
                used = 4;
            }
        }

        linkStills = (Path.GetFullPath(args[i + 1]), Path.GetFullPath(args[i + 2]), linkLevel, linkTag);
        i += used;
    }
    else if (args[i] == "--rounds")
    {
        roundsPreview = true;
        if (i + 1 < args.Length && !args[i + 1].StartsWith("--", StringComparison.Ordinal))
        {
            roundsFolder = Path.GetFullPath(args[++i]);
        }
    }
    else if (args[i] == "--out" && i + 1 < args.Length)
    {
        outDir = Path.GetFullPath(args[++i]);
    }
    else if (args[i] == "--egg-trail-motion" && i + 1 < args.Length)
    {
        // --egg-trail-motion <dir> [1|2]: Easter's map page as a film at its true speed, 30 frames a second: 1 the way down the map and five wins, 2 the golden egg (EggTrailFilm)
        EggTrailFilm.Run(root, Path.GetFullPath(args[i + 1]), i + 2 < args.Length ? int.Parse(args[i + 2]) : 1);
        return 0;
    }
    else if (args[i] == "--packed-assets" && i + 1 < args.Length)
    {
        PlaytestFiles.Source = new PackedAssetFiles(args[++i]);
    }
    else if (args[i] == "--check")
    {
        checkOnly = true;
    }
    else if (args[i] == "--quick")
    {
        quick = true;
    }
    else if (args[i] == "--shard" && i + 1 < args.Length)
    {
        int[] of = args[++i].Split('/').Select(int.Parse).ToArray();
        part = (of[0], of[1]);
    }
    else if (args[i] == "--slots" && i + 1 < args.Length)
    {
        slotsFile = Path.GetFullPath(args[++i]);
    }
    else if (args[i] == "--times" && i + 1 < args.Length)
    {
        timesFile = Path.GetFullPath(args[++i]);
    }
    else if (args[i] == "--coverage")
    {
        // The shards' slots together, against the registry: the check a whole run makes at its end.
        string[] unused = Coverage.Check(args.Skip(i + 1).SelectMany(File.ReadAllLines).ToHashSet(StringComparer.Ordinal), root).ToArray();
        foreach (string line in unused)
        {
            Console.WriteLine("FAIL " + line);
        }

        Console.WriteLine(unused.Length == 0 ? "checks: OK" : $"checks: {unused.Length} failed");
        return unused.Length == 0 ? 0 : 1;
    }
    else if (args[i] == "--inventory")
    {
        // The asset inventory comes from the slot registry alone: no screen is drawn for it.
        string path = Path.Combine(FindRoot(), "specs", "002-ux-design-board", "asset-inventory.md");
        File.WriteAllText(path, Inventory.Markdown());
        Console.WriteLine("wrote " + path);
        return 0;
    }
    else if (args[i] == "--before" && i + 1 < args.Length)
    {
        before = Path.GetFullPath(args[++i]);
    }
    else if (args[i] == "--frames" && i + 1 < args.Length)
    {
        only = new HashSet<int>(args[++i].Split(',').Select(int.Parse));
    }
    else if (args[i] == "--progress-motion")
    {
        progressMotion = true;
    }
    else if (args[i] == "--explainer-motion")
    {
        explainerMotion = true;
    }
    else if (args[i] == "--droplet-motion")
    {
        dropletMotion = true;
    }
    else if (args[i] == "--droplet-passage" && i + 1 < args.Length)
    {
        // --droplet-passage <out dir> [milestone [rewards]]: the passage out of a milestone (1 to 5, the first when none is named), 60 frames a second at half size, with 1 to 5 made-up rewards a milestone when asked (DropletPassageFilm)
        int Number(int at, int none) => at < args.Length && int.TryParse(args[at], out int n) ? n : none;
        int milestone = Number(i + 2, 0), rewards = milestone > 0 ? Number(i + 3, 0) : 0;
        dropletPassage = (Path.GetFullPath(args[i + 1]), Math.Max(1, milestone), rewards);
        i += rewards > 0 ? 3 : milestone > 0 ? 2 : 1;
    }
    else if (args[i] == "--ladybug-motion")
    {
        ladybugMotion = true;
    }
    else if (args[i] == "--lucky-motion")
    {
        luckyMotion = true;
    }
    else if (args[i] == "--butterfly-motion")
    {
        butterflyMotion = true;
    }
    else if (args[i] == "--flowerpop-motion")
    {
        flowerPopMotion = true;
    }
    else if (args[i] == "--treasure-motion")
    {
        treasureMotion = true;
    }
    else if (args[i] == "--butterfly-bench")
    {
        butterflyBench = true;
    }
    else if (args[i] == "--rooftop-motion")
    {
        rooftopMotion = true;
    }
    else if (args[i] == "--earthday-motion")
    {
        earthDayMotion = true;
    }
    else if (args[i] == "--bubbles-motion")
    {
        // "board" or "home" after it: only that half (they can run side by side).
        bubblesMotion = i + 1 < args.Length && (args[i + 1] == "board" || args[i + 1] == "home") ? args[++i] : "all";
    }
    else if (args[i] == "--clear-drafts-sheet" && i + 1 < args.Length)
    {
        // --clear-drafts-sheet <out dir>: one act of every draft step by step, a picture a style (ClearDraftsFilm.Sheet)
        string sheets = Path.GetFullPath(args[++i]);
        Directory.CreateDirectory(sheets);
        int color = 0;
        foreach (ClearStyle draft in ClearStyles.Drafts)
        {
            ClearDraftsFilm.Sheet(Path.Combine(sheets, ClearStyles.Id(draft) + ".png"), draft, color++, 0f, 1.2f);
        }

        return 0;
    }
    else if (args[i] == "--memory-loading")
    {
        // --memory-loading: only the check that an event's picture reaches the profile on a slow phone without holding the page (it runs with every board too)
        memoryLoading = true;
    }
    else if (args[i] == "--summer-bingo-motion" && i + 1 < args.Length)
    {
        // --summer-bingo-motion <dir> [1|2|3]: Summer Bingo's page as a film at its true speed, 30 frames a second: 1 a picture chosen and won, its lines and its card's chest, 2 the last picture and the grand prize, 3 "Pick for me!" (SummerBingoFilm)
        SummerBingoFilm.Run(root, Path.GetFullPath(args[i + 1]), i + 2 < args.Length ? int.Parse(args[i + 2]) : 1);
        return 0;
    }
    else if (args[i] == "--challenge-motion" && i + 2 < args.Length)
    {
        // --challenge-motion <dir> lucky|movie: a challenge page as a film at its true speed, 30 frames a second
        challengeFilm = (Path.GetFullPath(args[i + 1]), args[i + 2]);
        i += 2;
    }
    else if (args[i] == "--trail-loading")
    {
        // --trail-loading: only every trail event's page on a slow phone (TrailLoadingCheck)
        trailLoading = true;
    }
    else if (args[i] == "--well-loading")
    {
        // --well-loading: only Drop's well on a slow phone (WellLoadingCheck)
        wellLoading = true;
    }
    else if (args[i] == "--seed-loading")
    {
        // --seed-loading: only Bloom's seed on a slow phone (SeedLoadingCheck)
        seedLoading = true;
    }
    else if (args[i] == "--how-to")
    {
        // --how-to: only every page's "How to play?" held to every screen shape (HowToCheck)
        howTo = true;
    }
    else if (args[i] == "--claim-loading")
    {
        // --claim-loading: only the pass' claimed rewards on a slow phone (RewardShowLoadingCheck)
        claimLoading = true;
    }
    else if (args[i] == "--bingo-loading")
    {
        // --bingo-loading: only the bingo's page on a slow phone (BingoLoadingCheck)
        bingoLoading = true;
    }
    else if (args[i] == "--challenge-loading")
    {
        // --challenge-loading: only the two challenge pages on a slow phone (ChallengeLoadingCheck)
        challengeLoading = true;
    }
    else if (args[i] == "--memory-motion")
    {
        // --memory-motion: an event's picture from Collect into the profile, its guide and photo card, 30 frames a second (BLOOMLINGS_FRAME_EVERY / FROM / UNTIL to share the work)
        memoryMotion = true;
    }
    else if (args[i] == "--clear-drafts" && i + 1 < args.Length)
    {
        // --clear-drafts <out dir> [seconds]: the clearing styles waiting for the owner's choice, 30 frames a second (ClearDraftsFilm)
        float length = i + 2 < args.Length && float.TryParse(args[i + 2], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float asked) ? asked : 0f;
        clearDrafts = (Path.GetFullPath(args[i + 1]), length > 0f ? length : 6f);
        i += length > 0f ? 2 : 1;
    }
    else if (args[i] == "--shop-animations" && i + 1 < args.Length)
    {
        // --shop-animations <out dir> [end]: five seconds of the Shop's Animations tab from its top (or its list's end), every style's live preview, 30 frames a second at half size (ShopAnimationsFilm)
        bool end = i + 2 < args.Length && args[i + 2] == "end";
        shopAnimations = (Path.GetFullPath(args[i + 1]), end);
        i += end ? 2 : 1;
    }
    else if (args[i] == "--stages-motion")
    {
        // --stages-motion [garden|butterfly|pass]: the stages popup's presses and tooltips on one of two games' pages, or the Bloom Pass' (the garden's without a name)
        stagesMotion = i + 1 < args.Length && args[i + 1] is ("garden" or "butterfly" or "pass") ? args[++i] : "garden";
    }
    else if (args[i] == "--claim-motion" && i + 1 < args.Length)
    {
        // --claim-motion <out dir> [coins|booster|gift|avatar]: rewards claimed on the Bloom Pass, one kind or one after another (RewardShowView)
        string? kind = i + 2 < args.Length && args[i + 2] is ("coins" or "booster" or "gift" or "avatar") ? args[i + 2] : null;
        claimMotion = (Path.GetFullPath(args[i + 1]), kind);
        i += kind != null ? 2 : 1;
    }
    else if (args[i] == "--pass-motion")
    {
        // --pass-motion [two]: the Bloom Pass' opening over one tier, or over two at once, and a claim
        passMotion = true;
        passTwo = i + 1 < args.Length && args[i + 1] == "two";
        i += passTwo ? 1 : 0;
    }
    else if (args[i] == "--bars-motion")
    {
        barsMotion = true;
    }
    else if (args[i] == "--garden-motion")
    {
        gardenMotion = true;
    }
    else if (args[i] == "--garden-dig" && i + 2 < args.Length)
    {
        // --garden-dig <out dir> gem|plain|crowd: Sprig's Garden's digging at the phone's own pixels, 60 frames a second, and one dig close up on a sheet (GardenDigFilm)
        gardenDig = (Path.GetFullPath(args[i + 1]), args[i + 2]);
        i += 2;
    }
    else if (args[i] == "--slingshot-passage" && i + 1 < args.Length)
    {
        // --slingshot-passage <out dir> [table [rewards]]: the passage out of one of Twig's tables (1 to 5, the first when none is named), 60 frames a second at half size, with 1 to 5 made-up rewards a table when asked (SlingshotPassageFilm)
        int Whole(int at) => at < args.Length && int.TryParse(args[at], out int n) ? n : 0;
        int table = Whole(i + 2), given = table > 0 ? Whole(i + 3) : 0;
        slingshotPassage = (Path.GetFullPath(args[i + 1]), Math.Max(1, table), given);
        i += given > 0 ? 3 : table > 0 ? 2 : 1;
    }
    else if (args[i] == "--chest-quick" && i + 1 < args.Length)
    {
        // --chest-quick <out png>: a chest's quick opening without a tap, the three chests at a dozen moments (ChestFilm)
        Fixtures.ChestQuick(Path.GetFullPath(args[i + 1]));
        return 0;
    }
    else if (args[i] == "--chest-passage" && i + 2 < args.Length)
    {
        // --chest-passage <out png> butterfly|flowerpop: a stage's chest opening by itself inside a passage, ten moments on one picture (ChestFilm)
        chestPassage = (Path.GetFullPath(args[i + 1]), args[i + 2]);
        i += 2;
    }
    else if (args[i] == "--chest-ahead" && i + 1 < args.Length)
    {
        // --chest-ahead garden|slingshot|nectar|droplet|ladybug|butterfly|flowerpop: whether a game's last chest asks for a picture not made before its show, which would hold a phone's frame (ChestFilm)
        chestAhead = args[++i];
    }
    else if (args[i] == "--chest-film" && i + 1 < args.Length)
    {
        // --chest-film <out dir> [all|wait|open|<times>] [<rewards>] [garden|slingshot|nectar|droplet|ladybug|butterfly|flowerpop]: a mini-game's last chest leaping off the bar and opening, 60 frames a second at half size, or stills at moments (ChestFilm)
        string? what = i + 2 < args.Length && !args[i + 2].StartsWith("--", StringComparison.Ordinal) ? args[i + 2] : null;
        string? given = what != null && i + 3 < args.Length && !args[i + 3].StartsWith("--", StringComparison.Ordinal) ? args[i + 3] : null, played = given != null && i + 4 < args.Length && !args[i + 4].StartsWith("--", StringComparison.Ordinal) ? args[i + 4] : null;
        chestFilm = (Path.GetFullPath(args[i + 1]), what, given != null ? int.Parse(given, System.Globalization.CultureInfo.InvariantCulture) : 0, played ?? "garden");
        i += what == null ? 1 : given == null ? 2 : played == null ? 3 : 4;
    }
    else if (args[i] == "--garden-passage" && i + 1 < args.Length)
    {
        // --garden-passage <out dir> [garden [rewards]]: the passage out of a garden (1 to 5, the first when none is named), 60 frames a second at half size, with 1 to 5 made-up rewards a garden when asked (GardenPassageFilm)
        int Number(int at, int none) => at < args.Length && int.TryParse(args[at], out int n) ? n : none;
        int garden = Number(i + 2, 0), rewards = garden > 0 ? Number(i + 3, 0) : 0;
        gardenPassage = (Path.GetFullPath(args[i + 1]), Math.Max(1, garden), rewards);
        i += rewards > 0 ? 3 : garden > 0 ? 2 : 1;
    }
    else if (args[i] == "--nectar-passage" && i + 1 < args.Length)
    {
        // --nectar-passage <out dir> [recipe [rewards]]: the passage out of a recipe (1 to 5, the first when none is named), 60 frames a second at half size, with 1 to 5 made-up rewards a recipe when asked (NectarPassageFilm)
        int Whole(int at) => at < args.Length && int.TryParse(args[at], out int n) ? n : 0;
        int recipe = Whole(i + 2), rewards = recipe > 0 ? Whole(i + 3) : 0;
        nectarPassage = (Path.GetFullPath(args[i + 1]), Math.Max(1, recipe), rewards);
        i += rewards > 0 ? 3 : recipe > 0 ? 2 : 1;
    }
    else if (args[i] == "--balloon-motion")
    {
        balloonMotion = true;
    }
    else if (args[i] == "--frame-sheet")
    {
        Fixtures.FrameSheet(Path.Combine(outDir, "frame-sheet.png"));
        return 0;
    }
    else if (args[i] == "--profile-motion")
    {
        profileMotion = true;
    }
    else if (args[i] == "--win-looks" && i + 1 < args.Length)
    {
        var winLook = Enum.Parse<WinLook>(args[i + 1]);
        Fixtures.WinLookVideo(root, winLook, Path.Combine(outDir, "win-look-" + winLook));
        return 0;
    }
    else if (args[i] == "--loading-motion")
    {
        Fixtures.LoadingMotionVideo(root, Path.Combine(outDir, "loading-motion"));
        return 0;
    }
    else if (args[i] == "--reward-motion")
    {
        rewardMotion = true;
    }
    else if (args[i] == "--team-motion")
    {
        teamMotion = true;
    }
    else if (args[i] == "--team-cards")
    {
        teamCards = true;
    }
    else if (args[i] == "--twig-motion")
    {
        twigMotion = true;
    }
    else if (args[i] == "--slingshot-motion")
    {
        // --slingshot-motion [quick]: two shots at each of Slingshot+'s tables on video, or a player in a hurry at three of them (MiniGameBarsMotion)
        slingshotMotion = true;
        slingshotQuick = i + 1 < args.Length && args[i + 1] == "quick";
        i += slingshotQuick ? 1 : 0;
    }
    else if (args[i] == "--slingshot-drafts")
    {
        slingshotDrafts = true;
    }
    else if (args[i] == "--album-motion")
    {
        albumMotion = true;
    }
    else if (args[i] == "--promo-motion")
    {
        promoMotion = true;
    }
    else if (args[i] == "--art-library" && i + 1 < args.Length)
    {
        artLibraryRegistry = Path.GetFullPath(args[++i]);
    }
    else if (args[i] == "--art-levels" && i + 1 < args.Length)
    {
        artLibraryLevels = args[++i];
    }
    else if (args[i] == "--mosaic-pilot")
    {
        mosaicPilot = true;
    }
    else if (args[i] == "--mosaic-pilot-root" && i + 1 < args.Length)
    {
        mosaicPilotRoot = Path.GetFullPath(args[++i]);
    }
    else if (args[i] == "--mosaic-game-states")
    {
        mosaicGameStates = true;
    }
    else if (args[i] == "--sounds")
    {
        sounds = true;
    }
    else if (args[i] == "--shape" && i + 1 < args.Length)
    {
        shape = args[++i];
    }
    else if (args[i] == "--compare-purchases" && i + 1 < args.Length)
    {
        purchaseComparison = Path.GetFullPath(args[++i]);
    }
    else if (args[i] == "--purchase-size" && i + 1 < args.Length)
    {
        purchaseSize = float.Parse(args[++i], System.Globalization.CultureInfo.InvariantCulture);
        if (purchaseSize < .5f || purchaseSize > 1f) throw new ArgumentOutOfRangeException("purchase-size");
    }
    else if (args[i] == "--perf")
    {
        perf = true;
    }
    else if (args[i] == "--perf-verbose")
    {
        perf = true;
        Perf.Verbose = true;
    }
    else if (args[i] == "--perf-draw")
    {
        perf = true;
        Perf.Draw = true;
    }
    else if (args[i] == "--perf-store" && i + 1 < args.Length)
    {
        perf = true;
        Perf.StoreFolder = Path.GetFullPath(args[++i]);
    }
    else if (args[i] == "--perf-allocs")
    {
        perf = true;
        Perf.Allocations = true;
    }
    else if (args[i] == "--perf-warm")
    {
        // As the APK: an idle Home warms the likely next screens' pictures on a worker (IPictureWarmer).
        perf = true;
        SkiaPainter.Warms = true;
    }
    else if (args[i] == "--perf-serial")
    {
        // The pictures' rows on one thread (UiRaster.ParallelRows off): their whole work, steadier on a busy machine.
        perf = true;
        UiRaster.ParallelRows = false;
    }
    else if (args[i] == "--csv" && i + 1 < args.Length)
    {
        csv = Path.GetFullPath(args[++i]);
    }
}

if (artLibraryRegistry != null)
{
    int[] range = artLibraryLevels.Split('-').Select(int.Parse).ToArray();
    ArtLibraryPreview.Write(root, artLibraryRegistry, outDir, range[0], range.Length > 1 ? range[1] : range[0]);
    return 0;
}

if (mosaicPilot)
{
    MosaicPilotPreview.Write(root, outDir, mosaicPilotRoot, mosaicGameStates);
    return 0;
}

if (purchaseComparison != null)
{
    PurchaseComparison.Write(purchaseComparison);
    return 0;
}

if (progressMotion)
{
    ProgressDemo.Motion(Path.Combine(outDir, "progress-motion"));
    return 0;
}

if (promoMotion)
{
    PromoMotion.Write(outDir);
    return 0;
}

if (sounds)
{
    SoundExport.Write(outDir);
    return 0;
}

if (roundsPreview)
{
    return RoundsPreview.Write(root, outDir, roundsFolder);
}

if (linkStills != null)
{
    return LinkStills.Write(linkStills.Value.Rounds, linkStills.Value.Out, linkStills.Value.Level, linkStills.Value.Tag);
}

if (boardCompare != null)
{
    float[] rect = boardCompare[6].Split(',').Select(v => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
    return BoardCubeSheet.Compare(root, Path.GetFullPath(boardCompare[0]), int.Parse(boardCompare[1], System.Globalization.CultureInfo.InvariantCulture), Path.GetFullPath(boardCompare[2]),
        Path.GetFullPath(boardCompare[3]), float.Parse(boardCompare[4], System.Globalization.CultureInfo.InvariantCulture), Path.GetFullPath(boardCompare[5]), new Box(rect[0], rect[1], rect[0] + rect[2], rect[1] + rect[3]));
}

if (boardAfter != null)
{
    return BoardCubeSheet.After(boardAfter.Value.Rounds, boardAfter.Value.Out, boardAfter.Value.Levels);
}

if (boardCubes != null)
{
    return BoardCubeSheet.Write(root, boardCubes.Value.Rounds, boardCubes.Value.Level, boardCubes.Value.Out);
}

if (channelShutters != null)
{
    return ChannelShutterMock.Write(root, channelShutters);
}

if (budParity != null)
{
    return ChannelShutterMock.WriteBudParity(root, budParity);
}

if (budSheet != null)
{
    return ChannelShutterMock.WriteBudSheet(root, budSheet);
}

if (bud != null)
{
    return ChannelShutterMock.WriteBud(root, bud);
}

if (repair != null)
{
    return ChannelShutterMock.WriteRepair(root, repair);
}

if (islandStills != null)
{
    return IslandStills.Write(islandStills.Value.Levels, islandStills.Value.Out);
}

if (latchStills != null)
{
    return LatchStills.Write(latchStills.Value.Rounds, latchStills.Value.Out);
}

if (clearVideo != null)
{
    return ClearVideo.Write(root, clearVideo.Value.Level, clearVideo.Value.Seconds, Path.GetFullPath(clearVideo.Value.Out), clearVideo.Value.Style);
}

Directory.CreateDirectory(outDir);
ContentSet content = PlaytestContent.Load();
if (explainerMotion)
{
    Fixtures.ExplainerMotion(content, Path.Combine(outDir, "explainer-motion"));
    return 0;
}

if (balloonMotion)
{
    Fixtures.BalloonMotion(content, Path.Combine(outDir, "balloon-motion"));
    return 0;
}

if (chestPassage is (string passageFile, string passageGame))
{
    Fixtures.ChestPassage(content, passageFile, passageGame);
    return 0;
}

if (chestAhead != null)
{
    return Fixtures.ChestAhead(content, chestAhead);
}

if (chestFilm != null)
{
    // A mini-game's last chest, from the last stage's end to "Play again" (ChestFilm).
    Fixtures.ChestFilm(content, chestFilm.Value.Folder, chestFilm.Value.What, chestFilm.Value.Rewards, chestFilm.Value.Game);
    return 0;
}

if (nectarPassage is (string nectarFolder, int nectarRecipe, int nectarRewards))
{
    Fixtures.NectarPassageFilm(content, nectarFolder, nectarRecipe, nectarRewards);
    return 0;
}

if (gardenDig is (string digFolder, string digPart))
{
    Fixtures.GardenDig(content, digFolder, digPart);
    return 0;
}

if (slingshotPassage is (string tableFolder, int fromTable, int tableRewards))
{
    Fixtures.SlingshotPassageFilm(content, tableFolder, fromTable, tableRewards);
    return 0;
}

if (gardenPassage is (string passageFolder, int passageGarden, int passageRewards))
{
    Fixtures.GardenPassageFilm(content, passageFolder, passageGarden, passageRewards, shape);
    return 0;
}

if (gardenMotion)
{
    Fixtures.GardenMotion(content, Path.Combine(outDir, "garden-motion"));
    return 0;
}

if (teamCards)
{
    Fixtures.TeamCards(content, outDir);
    return 0;
}

if (rewardMotion)
{
    Fixtures.RewardMotionVideo(root, Path.Combine(outDir, "reward-motion"));
    return 0;
}

if (profileMotion)
{
    Fixtures.ProfileMotionVideo(content, Path.Combine(outDir, "profile-motion"));
    return 0;
}

if (teamMotion)
{
    Fixtures.TeamMotion(content, Path.Combine(outDir, "team-motion"));
    return 0;
}

if (slingshotDrafts)
{
    Fixtures.SlingshotDraftMotion(content, Path.Combine(outDir, "slingshot-drafts-" + (int)PhysicsView.CameraDegrees));
    return 0;
}

if (slingshotMotion)
{
    Fixtures.SlingshotMotion(content, Path.Combine(outDir, slingshotQuick ? "slingshot-quick" : "slingshot-motion"), slingshotQuick);
    return 0;
}

if (twigMotion)
{
    Fixtures.TwigMotion(content, Path.Combine(outDir, "twig-motion"));
    return 0;
}

if (barsMotion)
{
    Fixtures.BarsMotion(content, Path.Combine(outDir, "bars-motion"));
    return 0;
}

if (albumMotion)
{
    Fixtures.AlbumMotion(root, Path.Combine(outDir, "album-motion"));
    return 0;
}

if (luckyMotion)
{
    Fixtures.LuckyMotionVideo(content, Path.Combine(outDir, "lucky-motion"));
    return 0;
}

if (butterflyMotion)
{
    Fixtures.ButterflyMotionVideo(content, Path.Combine(outDir, "butterfly-motion"));
    return 0;
}

if (flowerPopMotion)
{
    Fixtures.FlowerPopMotionVideo(content, Path.Combine(outDir, "flowerpop-motion"));
    return 0;
}

if (treasureMotion)
{
    Fixtures.TreasureMotionVideo(content, Path.Combine(outDir, "treasure-motion"));
    return 0;
}

if (butterflyBench)
{
    return Fixtures.ButterflyBench(content, Path.Combine(outDir, "butterfly-bench")) ? 0 : 1;
}

if (rooftopMotion)
{
    Fixtures.RooftopMotionVideo(content, Path.Combine(outDir, "rooftop-motion"));
    Console.WriteLine("rooftop-motion: the finale's sound from frame " + Fixtures.RooftopMotionSoundFrame + " (30 a second)");
    return 0;
}

if (memoryLoading)
{
    string[] held = MemoryLoadingCheck.Run(content).ToArray();
    foreach (string line in held)
    {
        Console.WriteLine("FAIL " + line);
    }

    return held.Length > 0 ? 1 : 0;
}

if (trailLoading || bingoLoading || wellLoading || seedLoading || claimLoading || challengeLoading)
{
    string[] late = (claimLoading ? RewardShowLoadingCheck.Run(root) : challengeLoading ? ChallengeLoadingCheck.Run(root) : trailLoading ? TrailLoadingCheck.Run(root) : wellLoading ? WellLoadingCheck.Run(root) : seedLoading ? SeedLoadingCheck.Run(root) : BingoLoadingCheck.Run(root)).ToArray();
    foreach (string line in late)
    {
        Console.WriteLine("FAIL " + line);
    }

    return late.Length > 0 ? 1 : 0;
}

if (memoryMotion)
{
    Fixtures.MemoryMotionVideo(content, Path.Combine(outDir, "memory-motion"));
    return 0;
}

if (clearDrafts is (string draftsFolder, float draftsSeconds))
{
    ClearDraftsFilm.Write(draftsFolder, draftsSeconds);
    Console.WriteLine("clear-drafts: the drafts' live previews, 30 frames a second, in " + draftsFolder);
    return 0;
}

if (shopAnimations is (string shopFolder, bool shopEnd))
{
    Fixtures.ShopAnimationsFilm(content, shopFolder, shopEnd, 5f);
    Console.WriteLine("shop-animations: the clearing styles' live previews, 30 frames a second, in " + shopFolder);
    return 0;
}

if (claimMotion is { } claims)
{
    Fixtures.ClaimMotion(content, claims.Folder, claims.Kind);
    return 0;
}

if (challengeFilm is (string, string) filmed)
{
    ChallengeFilm.Run(content, filmed.Item1, filmed.Item2);
    return 0;
}

if (stagesMotion != null)
{
    Fixtures.StagesMotionVideo(content, Path.Combine(outDir, "stages-motion-" + stagesMotion), stagesMotion);
    Console.WriteLine("stages-motion-" + stagesMotion + ": the reward cards' presses and tooltips, 30 frames a second");
    return 0;
}

if (passMotion)
{
    Fixtures.PassMotionVideo(content, Path.Combine(outDir, "pass-motion"), passTwo);
    return 0;
}

if (bubblesMotion != null)
{
    Fixtures.BubblesMotionVideo(content, Path.Combine(outDir, "bubbles-motion"), bubblesMotion);
    Console.WriteLine("bubbles-motion: every bubble's idle act on a board and Home for a round of turns, 30 frames a second");
    return 0;
}

if (earthDayMotion)
{
    Fixtures.EarthDayMotionVideo(content, Path.Combine(outDir, "earthday-motion"));
    Console.WriteLine("earthday-motion: the finale's sound from frame " + Fixtures.EarthDayMotionSoundFrame + " (30 a second)");
    return 0;
}

if (ladybugMotion)
{
    Fixtures.LadybugMotionVideo(content, Path.Combine(outDir, "ladybug-motion"));
    return 0;
}

if (dropletMotion)
{
    Fixtures.DropletMotion(content, Path.Combine(outDir, "droplet-motion"));
    Fixtures.DropletLanding(content, Path.Combine(outDir, "droplet-landing"));
    return 0;
}

if (dropletPassage is (string dropletFolder, int dropletMilestone, int dropletRewards))
{
    Fixtures.DropletPassageFilm(content, dropletFolder, dropletMilestone, dropletRewards);
    return 0;
}

if (auditLaunch) return LaunchAudit.Run(content, root, outDir);
var shapes = new (string Name, float Width, float Height, Insets Insets)[]
{
    ("16x9", 1080, 1920, new Insets(63, 0)),
    ("19.5x9", 1080, 2340, new Insets(110, 63)),
    ("21x9", 1080, 2520, new Insets(120, 66)),
};
if (howTo)
{
    string[] wrong = HowToCheck.Run(root, shapes).ToArray();
    foreach (string line in wrong)
    {
        Console.WriteLine("FAIL " + line);
    }

    Console.WriteLine($"how to play: {wrong.Length} problems on {shapes.Length} screens");
    return wrong.Length > 0 ? 1 : 0;
}

if (shape != null)
{
    shapes = shapes.Where(s => s.Name == shape).ToArray();
}

if (perf)
{
    // The frame-time harness: one journey through the screens on one shape (19.5x9 unless --shape says another).
    return Perf.Run(content, shape != null ? shapes[0] : shapes[1], csv);
}

var usedSlots = new HashSet<string>(StringComparer.Ordinal);
var problems = new List<string>();
var sheetImages = new List<(int Number, string Title, SKImage Image)>();
var times = new List<string>();
int turn = 0;
foreach (Fixture frame in Fixtures.All(content, root).Concat(Fixtures.Extras(content)).Concat(Fixtures.Guides(content)).Concat(Fixtures.Profile(content).Concat(Fixtures.ProfileGame(content))).Concat(Fixtures.NavigationControls(content)).Concat(Fixtures.Clearing(content)).Concat(Fixtures.Purchases(content)).Concat(Fixtures.PurchaseStates(content)).Concat(Fixtures.Loading(content)).Concat(Fixtures.Accounts(content)).Concat(Fixtures.Competition(content)).Concat(Fixtures.ServerEconomyStates(content,root)).Concat(Fixtures.Album(root)).Concat(Fixtures.EventScenes(root)).Concat(Fixtures.AlbumContents(root)).Concat(Fixtures.ChannelShutters(root)).Concat(Fixtures.Repairs(root)).Concat(Fixtures.Buds(root)).Concat(Fixtures.Wells(root)).Concat(Fixtures.Seeds(root)).Concat(Fixtures.Events(root)).Concat(Fixtures.LinkCrossings(root)).Concat(Fixtures.HeartWeek(root)).Concat(Fixtures.EggTrail(root)).Concat(Fixtures.SummerBingo(root)).Concat(Fixtures.Offers(content)).Concat(Fixtures.Slingshot(content)).Concat(Fixtures.SlingshotPhysics(content)).Concat(Fixtures.SprigGarden(content)).Concat(Fixtures.ChestEnds(content)).Concat(Fixtures.BloomNectar(content)).Concat(Fixtures.DropletDrop(content)).Concat(Fixtures.DropletPassages(content)).Concat(Fixtures.LadybugMatch(content)).Concat(Fixtures.LuckyMushrooms(content)).Concat(Fixtures.RooftopRomance(content)).Concat(Fixtures.EarthDay(content)).Concat(Fixtures.ButterflyCatch(content)).Concat(Fixtures.FlowerPop(content)).Concat(Fixtures.TreasureTrail(content)).Concat(Fixtures.HomeTeam(content)).Concat(Fixtures.HomeTeamWin(content)).Concat(Fixtures.ProfileMotion(content)).Concat(Fixtures.HomeRewardFlights(root)).Concat(Fixtures.WinLookFrames(root)).Concat(Fixtures.LoadingScreens(content)).Concat(Fixtures.Bubbles(content)).Concat(ClearDraftsFilm.Frames()).Concat(Fixtures.MemoryLaneFrames(content)).Concat(Fixtures.RoundStats(root)).Concat(Fixtures.MiniGameStages(content)).Concat(Fixtures.BloomRewards(content)).Concat(Fixtures.BloomPass(content)).Concat(Fixtures.Challenges(content)).Concat(Fixtures.RewardShows(content)).Concat(Fixtures.GardenRace(content)).Concat(Fixtures.BalloonBattle(content)).Concat(Fixtures.LivesFrames(root)).Concat(Fixtures.Leaderboard(content)).Concat(Fixtures.Lab(content)).Concat(Fixtures.Lab2Bars(content)).Concat(Fixtures.Lab2Cards(content)).Concat(Fixtures.Lab2Popups(content)).Concat(Fixtures.ProgressBarDemos(content)))
{
    if (only != null && !only.Contains(frame.Number) || turn++ % part.Count != part.Index)
    {
        continue;
    }

    foreach ((string shapeName, float w, float h, Insets insets) in shapes)
    {
        using var painter = new SkiaPainter((int)w, (int)h, insets) { PurchaseSize = purchaseSize };
        string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", frame.Slug + "-" + shapeName);
        if (Directory.Exists(data))
        {
            Directory.Delete(data, recursive: true);
        }

        Directory.CreateDirectory(data);
        var watch = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            frame.Render(painter, data);
        }
        catch (Exception e)
        {
            problems.Add(frame.Slug + " " + shapeName + ": " + e.GetType().Name + ": " + e.Message + "\n" + e.StackTrace);
            continue;
        }

        long drawn = watch.ElapsedMilliseconds;
        if (checkOnly)
        {
            painter.Snapshot().Dispose();
        }
        else
        {
            string file = Path.Combine(outDir, frame.Number.ToString("00") + "-" + frame.Slug + "-" + shapeName + ".png");
            File.WriteAllBytes(file, painter.Png());
        }

        times.Add($"{drawn}\t{watch.ElapsedMilliseconds - drawn}\t{frame.Number}-{frame.Slug}-{shapeName}");
        usedSlots.UnionWith(painter.Slots);
        problems.AddRange(Checks.Run(painter, frame, shapeName));
        if (shapeName == "19.5x9" && !checkOnly)
        {
            sheetImages.Add((frame.Number, frame.Title, painter.Snapshot()));
        }
    }
}

if (sheetImages.Count > 0)
{
    byte[] sheet = Sheet.Render(sheetImages);
    File.WriteAllBytes(Path.Combine(outDir, "board-sheet.png"), sheet);
    if (before != null)
    {
        File.WriteAllBytes(Path.Combine(outDir, "before-after.jpg"), Sheet.BeforeAfter(File.ReadAllBytes(before), sheet));
    }
}

Console.WriteLine($"frames: {times.Count} drawn" + (checkOnly ? string.Empty : ", images in " + outDir));
if (timesFile != null)
{
    File.WriteAllLines(timesFile, times);
}

if (!quick && part.Index == 0)
{
    (int heroDecoded, long heroBytes) = SkiaPainter.HeroFrameStats;
    Console.WriteLine($"hero frames: {heroDecoded} decoded on first use, {heroBytes / (1024.0 * 1024.0):0.0} MB held");
    problems.AddRange(HeroFrameCheck.Run());

    // Animations draw the pictures their first frame made, and the APK's picture store gives back what it kept (PictureChecks).
    problems.AddRange(PictureChecks.Run());
    problems.AddRange(LoadingChecks.Run(content));
    problems.AddRange(NavigationLoadingChecks.Run(content));
    problems.AddRange(WinLoadingCheck.Run(root));
    problems.AddRange(BudLoadingCheck.Run(root));
    problems.AddRange(WellLoadingCheck.Run(root));
    problems.AddRange(SeedLoadingCheck.Run(root));
    problems.AddRange(LoadingScreenCheck.Run(root));
    problems.AddRange(MemoryLoadingCheck.Run(content));
    problems.AddRange(RewardShowLoadingCheck.Run(root));
    problems.AddRange(TrailEventsCheck.Run(root));
    problems.AddRange(HowToCheck.Run(root, shapes));
    problems.AddRange(TrailLoadingCheck.Run(root));
    problems.AddRange(BingoLoadingCheck.Run(root));
    problems.AddRange(ChallengeLoadingCheck.Run(root));
}

Console.WriteLine($"slots used by the playtest screens: {usedSlots.Count} of {AssetSlots.All.Count}");
if (slotsFile != null)
{
    File.WriteAllLines(slotsFile, usedSlots.OrderBy(id => id, StringComparer.Ordinal));
}
else if (only == null && part.Count == 1)
{
    problems.AddRange(Coverage.Check(usedSlots, root));
}

foreach (string problem in problems)
{
    Console.WriteLine("FAIL " + problem);
}

Console.WriteLine(problems.Count == 0 ? "checks: OK" : $"checks: {problems.Count} failed");
return problems.Count == 0 ? 0 : 1;

static string FindRoot()
{
    string? dir = AppContext.BaseDirectory;
    while (dir != null && !File.Exists(Path.Combine(dir, "CLAUDE.md")))
    {
        dir = Path.GetDirectoryName(dir);
    }

    return dir ?? Directory.GetCurrentDirectory();
}

namespace Bloomlings.Playtest.Preview
{
    /// <summary>A silent sound output for previews.</summary>
    public sealed class Silence : ISoundOut
    {
        public bool Enabled { get; set; } = true;

        public void Play(SoundCue cue) => Cues.Add(cue);

        /// <summary>The cues asked for, in order: the frames check a show's sounds.</summary>
        public List<SoundCue> Cues { get; } = new List<SoundCue>();

        public void PlayClear(ClearSound sound, int index)
        {
        }

        public void Collect(Bloomlings.Client.UI.Design.ClearStyle style, int step)
        {
        }

        /// <summary>The tracks asked for, in order (null a stop): the frames check a video's sound starts and stops.</summary>
        public List<string?> Tracks { get; } = new List<string?>();

        public void Track(string? name) => Tracks.Add(name);

        /// <summary>Silent: the video keeps the page's clock.</summary>
        public float? TrackSeconds => null;
    }
}
