using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Content.Json;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Content.Schemas;
using Bloomlings.Core.Rounds;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Bloomlings.Content.Tests.Rounds
{
    /// <summary>
    /// The round formats of spec 006 (T010): each sample round-trips byte for byte, the hand-written readers and the
    /// embedded schemas (evaluated with JsonSchema.Net) refuse the same broken documents, and the published packs read back.
    /// </summary>
    [TestFixture]
    public class RoundJsonTests
    {
        private static readonly string LevelSample = ContractSchemas.Sample("round-level.json");
        private static readonly string PictureSample = ContractSchemas.Sample("round-picture.json");
        private static readonly string ProofSample = ContractSchemas.Sample("round-proof.json");

        [Test]
        public void Samples_AreValidAgainstTheEmbeddedSchemas()
        {
            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundLevel(LevelSample), Is.True);
                Assert.That(ContractSchemas.IsValidRoundPicture(PictureSample), Is.True);
                Assert.That(ContractSchemas.IsValidRoundProof(ProofSample), Is.True);
            });
        }

        [Test]
        public void Level_RoundTripsByteForByte() =>
            Assert.That(RoundJson.WriteLevel(RoundJson.ReadLevel(LevelSample)), Is.EqualTo(LevelSample));

        [Test]
        public void Picture_RoundTripsByteForByte() =>
            Assert.That(RoundJson.WritePicture(RoundJson.ReadPicture(PictureSample)), Is.EqualTo(PictureSample));

        [Test]
        public void Proof_RoundTripsByteForByte() =>
            Assert.That(RoundJson.WriteProof(RoundJson.ReadProof(ProofSample)), Is.EqualTo(ProofSample));

        [Test]
        public void Level_MapsToTheCoreModel()
        {
            RoundLevel level = RoundJson.ReadLevel(LevelSample);
            RoundPrepared prepared = level.Prepare();

            Assert.Multiple(() =>
            {
                Assert.That(level.Number, Is.EqualTo(1));
                Assert.That(level.Class, Is.EqualTo(RoundClass.Normal));
                Assert.That((level.Width, level.Height), Is.EqualTo((7, 8)));
                Assert.That(level.Pods.Select(p => (p.Code, p.Count)), Is.EqualTo(new[] { ('G', 4), ('P', 4) }));
                Assert.That(level.Tray.Select(c => c.ToArray()), Is.EqualTo(new[] { new[] { 0 }, new[] { 1 } }));
                Assert.That(level.Entries, Is.EqualTo(new[] { 3 }));
                Assert.That(level.Bridge, Is.Null);
                Assert.That(level.PictureId, Is.EqualTo("P9001"));
                Assert.That(level.Engine!.Rules, Is.EqualTo(new string('1', 64)));
                Assert.That(prepared.Board[3], Is.EqualTo(RoundLevel.Open), "the gate");
                Assert.That(prepared.Board[(3 * 7) + 2], Is.EqualTo((sbyte)RoundMaterial.IndexOf('P')));
            });
        }

        [Test]
        public void PictureBoard_IsTheLevelsBoard()
        {
            RoundBoardShape board = RoundPictureBoard.Of(RoundJson.ReadPicture(PictureSample));
            RoundLevel level = RoundJson.ReadLevel(LevelSample);

            Assert.Multiple(() =>
            {
                Assert.That((board.Width, board.Height), Is.EqualTo((level.Width, level.Height)));
                Assert.That(board.RowsBottomFirst, Is.EqualTo(level.RowsBottomFirst));
                Assert.That(board.Entries, Is.EqualTo(level.Entries));
                Assert.That(board.Bridge, Is.Null);
            });
        }

        [Test]
        public void PictureBoard_TurnsBridgeSitesIntoWallsWithAnchorsBelow()
        {
            var picture = new RoundPicture("P9002", 1, "River", 5, 4, new[] { "GGGGG", "#b#b#", "PPPPP", "....." }, "2026-10-27");
            RoundBoardShape board = RoundPictureBoard.Of(picture);

            int w = board.Width;
            Assert.Multiple(() =>
            {
                Assert.That(board.Bridge, Has.Count.EqualTo(2));
                Assert.That(board.RowsBottomFirst[4], Is.EqualTo(new string('#', 9)), "the stream row closes the ring");
                foreach (RoundBridgeChoice choice in board.Bridge!)
                {
                    Assert.That(board.RowsBottomFirst[choice.Cell / w][choice.Cell % w], Is.EqualTo('#'));
                    Assert.That(choice.Anchor, Is.EqualTo(choice.Cell - w));
                }

                Assert.That(board.Bridge![0].Label, Is.EqualTo("Мостик вверх слева"));
                Assert.That(board.Bridge![1].Label, Is.EqualTo("Мостик вверх справа"));
            });
        }

        [Test]
        public void Level_WithEveryOptionalPart_RoundTrips()
        {
            RoundLevel sample = RoundJson.ReadLevel(LevelSample);
            var level = new RoundLevel(
                18,
                sample.Width,
                sample.Height,
                sample.RowsBottomFirst,
                new[] { new RoundPod('G', 2, RoundMystery.Depth), new RoundPod('G', 2, group: "A"), new RoundPod('P', 4, group: "A") },
                new IReadOnlyList<int>[] { new[] { 0, 1 }, new[] { 2 } },
                new[] { 3 },
                new[] { new RoundBridgeChoice(40, 33, "Левый мостик"), new RoundBridgeChoice(44, 37, "Правый мостик") },
                5,
                RoundClass.SuperHard,
                2,
                new RoundIntroduction("bridge", true),
                "P9001",
                1,
                new[] { "hidden", "links", "bridge" },
                new RoundException("one deciding bridge from the second introduction", "owner kept both winning bridges", "owner", "2026-10-27"),
                sample.Engine);

            string json = RoundJson.WriteLevel(level);
            RoundLevel back = RoundJson.ReadLevel(json);

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundLevel(json), Is.True);
                Assert.That(RoundJson.WriteLevel(back), Is.EqualTo(json));
                Assert.That(back.Class, Is.EqualTo(RoundClass.SuperHard));
                Assert.That(back.Pods[0].Mystery, Is.EqualTo(RoundMystery.Depth));
                Assert.That(back.Pods[2].Group, Is.EqualTo("A"));
                Assert.That(back.Bridge!.Select(c => (c.Cell, c.Anchor)), Is.EqualTo(new[] { (40, 33), (44, 37) }));
                Assert.That(back.Introduction!.Second, Is.True);
                Assert.That(back.Exception!.Rule, Is.EqualTo("one deciding bridge from the second introduction"));
                Assert.That(json, Does.Contain("\"Super Hard\""));
            });
        }

        [Test]
        public void Level_WithAnOverlay_RoundTrips()
        {
            // 17 §8 as amended on 2026-10-28: board.overlay lays walls and sites over the picture, in picture coordinates.
            JObject root = JObject.Parse(LevelSample);
            root["board"]!["overlay"] = new JObject
            {
                ["walls"] = new JArray(new JArray(0, 1), new JArray(1, 1), new JArray(2, 1)),
                ["sites"] = new JArray(new JArray(0, 1), new JArray(2, 1)),
            };
            string json = root.ToString();

            RoundLevel level = RoundJson.ReadLevel(json);
            string written = RoundJson.WriteLevel(level);

            Assert.Multiple(() =>
            {
                Assert.That(level.Overlay!.Walls, Is.EqualTo(new[] { (0, 1), (1, 1), (2, 1) }));
                Assert.That(level.Overlay.Sites, Is.EqualTo(new[] { (0, 1), (2, 1) }));
                Assert.That(level.PictureCell(1, 1), Is.EqualTo(((level.Height - 4) * level.Width) + 3), "picture (1, 1) is board column 3, row 3 from the top");
                Assert.That(RoundJson.WriteLevel(RoundJson.ReadLevel(written)), Is.EqualTo(written));
                Assert.That(JObject.Parse(written)["board"]!["overlay"]!.ToString(Newtonsoft.Json.Formatting.None), Is.EqualTo("{\"sites\":[[0,1],[2,1]],\"walls\":[[0,1],[1,1],[2,1]]}"));
                if (SchemaResources.Read(SchemaResources.RoundLevel).Contains("\"overlay\""))
                {
                    // The schema gains board.overlay with the JS side's change of the same day.
                    Assert.That(ContractSchemas.IsValidRoundLevel(written), Is.True);
                }
            });
        }

        [Test]
        public void Level_WithOverlayWater_RoundTrips_AndItsWaterIsNoStone()
        {
            // 17 §8 «Остров за водой» (2026-11-07): board.overlay.water rings a water channel's island; the rows hold it as
            // '#', the stone cells of the presentation leave it out.
            JObject root = JObject.Parse(LevelSample);
            root["board"]!["overlay"] = new JObject
            {
                ["walls"] = JArray.Parse("[[0,1]]"),
                ["sites"] = new JArray(),
                ["water"] = JArray.Parse("[[1,1],[2,1]]"),
            };
            RoundLevel level = RoundJson.ReadLevel(root.ToString());
            string written = RoundJson.WriteLevel(level);

            Assert.Multiple(() =>
            {
                Assert.That(level.Overlay!.Water, Is.EqualTo(new[] { (1, 1), (2, 1) }));
                Assert.That(level.OverlayCells(), Does.Contain(level.PictureCell(0, 1)));
                Assert.That(level.OverlayCells(), Does.Not.Contain(level.PictureCell(1, 1)).And.Not.Contain(level.PictureCell(2, 1)));
                Assert.That(JObject.Parse(written)["board"]!["overlay"]!["water"]!.ToString(Newtonsoft.Json.Formatting.None), Is.EqualTo("[[1,1],[2,1]]"));
                Assert.That(RoundJson.WriteLevel(RoundJson.ReadLevel(written)), Is.EqualTo(written));
                Assert.That(ContractSchemas.IsValidRoundLevel(written), Is.True);
            });
        }

        [TestCase("[[3,0]]", "board.overlay.walls[0][0]", TestName = "OverlayWallRightOfThePicture_IsRejected")]
        [TestCase("[[0,4]]", "board.overlay.walls[0][1]", TestName = "OverlayWallBelowThePicture_IsRejected")]
        [TestCase("[[-1,0]]", "board.overlay.walls[0][0]", TestName = "OverlayWallLeftOfThePicture_IsRejected")]
        [TestCase("[[0,1,2]]", "board.overlay.walls[0]", TestName = "OverlayCellOfThreeNumbers_IsRejected")]
        public void Level_OverlayCellOutsideThePicture_IsRejected(string walls, string path)
        {
            // The sample's board is 7 × 8: its picture is 3 × 4.
            JObject root = JObject.Parse(LevelSample);
            root["board"]!["overlay"] = new JObject { ["walls"] = JArray.Parse(walls), ["sites"] = new JArray(new JArray(0, 0), new JArray(1, 0)) };

            var ex = Assert.Throws<ContentFormatException>(() => RoundJson.ReadLevel(root.ToString()));

            Assert.That(ex!.Path, Is.EqualTo(path));
        }

        [Test]
        public void Level_WithARecolouring_RoundTrips()
        {
            // Rules 17 §3 and §6 (the owner, 2026-11-01): board.recolor paints picture cells another material for this level.
            JObject root = JObject.Parse(LevelSample);
            root["board"]!["recolor"] = new JArray(new JArray(1, 1, "F"), new JArray(2, 3, "Y"));
            string json = root.ToString();

            RoundLevel level = RoundJson.ReadLevel(json);
            string written = RoundJson.WriteLevel(level);

            Assert.Multiple(() =>
            {
                Assert.That(level.Recolor, Is.EqualTo(new[] { (1, 1, 'F'), (2, 3, 'Y') }));
                Assert.That(RoundJson.WriteLevel(RoundJson.ReadLevel(written)), Is.EqualTo(written));
                Assert.That(JObject.Parse(written)["board"]!["recolor"]!.ToString(Newtonsoft.Json.Formatting.None), Is.EqualTo("[[1,1,\"F\"],[2,3,\"Y\"]]"));
                Assert.That(ContractSchemas.IsValidRoundLevel(written), Is.True);
                Assert.That(RoundJson.ReadLevel(LevelSample).Recolor, Is.Empty, "absent means none");
                Assert.That(RoundJson.WriteLevel(RoundJson.ReadLevel(LevelSample)), Does.Not.Contain("recolor"), "a level without one is written as before");
            });
        }

        [TestCase("[[3,0,\"F\"]]", "board.recolor[0][0]", TestName = "RecolourRightOfThePicture_IsRejected")]
        [TestCase("[[0,4,\"F\"]]", "board.recolor[0][1]", TestName = "RecolourBelowThePicture_IsRejected")]
        [TestCase("[[0,0,\"q\"]]", "board.recolor[0][2]", TestName = "RecolourToNoMaterial_IsRejected")]
        [TestCase("[[0,0,\"FF\"]]", "board.recolor[0][2]", TestName = "RecolourToTwoLetters_IsRejected")]
        [TestCase("[[0,0]]", "board.recolor[0]", TestName = "RecolourOfTwoItems_IsRejected")]
        [TestCase("[[0,0,\"F\"],[0,0,\"Y\"]]", "board.recolor[1]", TestName = "RecolourOfOneCellTwice_IsRejected")]
        [TestCase("[]", "board.recolor", TestName = "RecolourEmpty_IsRejected")]
        public void Level_BadRecolouring_IsRejected(string recolor, string path)
        {
            // The sample's board is 7 × 8: its picture is 3 × 4.
            JObject root = JObject.Parse(LevelSample);
            root["board"]!["recolor"] = JArray.Parse(recolor);

            var ex = Assert.Throws<ContentFormatException>(() => RoundJson.ReadLevel(root.ToString()));

            Assert.That(ex!.Path, Is.EqualTo(path));
        }

        [TestCase("[[0,1]]", TestName = "OverlayWithOneSite_IsRejected")]
        [TestCase("[[0,1],[1,1],[2,1]]", TestName = "OverlayWithThreeSites_IsRejected")]
        public void Level_OverlayWithoutTwoSites_IsRejected(string sites)
        {
            JObject root = JObject.Parse(LevelSample);
            root["board"]!["overlay"] = new JObject { ["walls"] = new JArray(), ["sites"] = JArray.Parse(sites) };

            var ex = Assert.Throws<ContentFormatException>(() => RoundJson.ReadLevel(root.ToString()));

            Assert.That(ex!.Path, Is.EqualTo("board.overlay.sites"));
        }

        [Test]
        public void Level_OverlayWithoutSites_IsRejected()
        {
            JObject root = JObject.Parse(LevelSample);
            root["board"]!["overlay"] = new JObject { ["walls"] = new JArray() };

            var ex = Assert.Throws<ContentFormatException>(() => RoundJson.ReadLevel(root.ToString()));

            Assert.That(ex!.Path, Is.EqualTo("board.overlay.sites"));
        }

        [Test]
        public void Level_WithSealedMystery_IsNotWritable()
        {
            RoundLevel sample = RoundJson.ReadLevel(LevelSample);
            var level = new RoundLevel(1, sample.Width, sample.Height, sample.RowsBottomFirst, new[] { new RoundPod('G', 4, RoundMystery.Sealed), new RoundPod('P', 4) }, sample.Tray, pictureId: "P9001", engine: sample.Engine);

            Assert.Throws<ArgumentException>(() => RoundJson.WriteLevel(level));
        }

        [Test]
        public void Proof_ReadsBridgeCommandsAndMicroseconds()
        {
            JObject proof = JObject.Parse(ProofSample);
            ((JArray)proof["solution"]!["commands"]!).Add(new JObject { ["type"] = "bridge", ["choice"] = 1, ["atUs"] = 5_000_000_000L });
            string json = proof.ToString();

            RoundProof read = RoundJson.ReadProof(json);

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundProof(json), Is.True);
                Assert.That(read.Solution.Commands[2], Is.EqualTo(new RoundCommand(RoundCommandType.Bridge, 1, 5_000_000_000L)));
                Assert.That(read.RandomTest.Runs, Is.EqualTo(100));
                Assert.That(read.RandomTest.WilsonLow, Is.EqualTo(0.963m));
                Assert.That(read.HasCheck("pressure"), Is.True);
                Assert.That(read.Audit.Notes, Is.EqualTo(new[] { "layer B: none" }));
            });
        }

        // ------------------------------------------------------------ schema rejections (the reader and the schema agree)

        [TestCase("pods[0].code", "Q", TestName = "BadCode_InAPod_IsRejected")]
        [TestCase("board.rowsBottomFirst[3]", "#.QP..#", TestName = "BadCode_InARow_IsRejected")]
        [TestCase("board.w", 65, TestName = "SixtyFiveWideBoard_IsRejected")]
        [TestCase("board.h", 7, TestName = "SevenHighBoard_IsRejected")]
        [TestCase("capacity", 4, TestName = "CapacityFour_IsRejected")]
        [TestCase("pods[1].count", 61, TestName = "CountSixtyOne_IsRejected")]
        [TestCase("pods[1].count", 0, TestName = "CountZero_IsRejected")]
        [TestCase("picture.id", "P12", TestName = "BadPictureCode_IsRejected")]
        [TestCase("class", "Easy", TestName = "UnknownClass_IsRejected")]
        [TestCase("format", "round-level.v2", TestName = "OtherFormat_IsRejected")]
        [TestCase("engine.rules", "abc", TestName = "ShortFingerprint_IsRejected")]
        public void Level_SchemaViolation_IsRejectedByBoth(string path, object value)
        {
            JObject level = JObject.Parse(LevelSample);
            level.SelectToken(path)!.Replace(JToken.FromObject(value));
            string json = level.ToString();

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundLevel(json), Is.False, "schema");
                Assert.Throws<ContentFormatException>(() => RoundJson.ReadLevel(json), "reader");
            });
        }

        [Test]
        public void Level_SixtyFiveWideBoard_NamesThePath()
        {
            JObject level = JObject.Parse(LevelSample);
            level["board"]!["w"] = 65;

            var ex = Assert.Throws<ContentFormatException>(() => RoundJson.ReadLevel(level.ToString()));

            Assert.That(ex!.Path, Is.EqualTo("board.w"));
        }

        [TestCase("hero")]
        [TestCase("unknown")]
        public void Level_UnknownProperty_IsRejectedByBoth(string name)
        {
            JObject level = JObject.Parse(LevelSample);
            level[name] = 1;
            string json = level.ToString();

            Assert.That(ContractSchemas.IsValidRoundLevel(json), Is.False);
            Assert.Throws<ContentFormatException>(() => RoundJson.ReadLevel(json));
        }

        [TestCase("format")]
        [TestCase("number")]
        [TestCase("definitionVersion")]
        [TestCase("class")]
        [TestCase("picture")]
        [TestCase("board")]
        [TestCase("capacity")]
        [TestCase("pods")]
        [TestCase("tray")]
        [TestCase("mechanics")]
        [TestCase("engine")]
        public void Level_MissingRequiredField_IsRejectedByBoth(string name)
        {
            JObject level = JObject.Parse(LevelSample);
            level.Remove(name);
            string json = level.ToString();

            Assert.That(ContractSchemas.IsValidRoundLevel(json), Is.False);
            var ex = Assert.Throws<ContentFormatException>(() => RoundJson.ReadLevel(json));
            Assert.That(ex!.Path, Is.EqualTo(name));
        }

        [Test]
        public void Level_RowsNotOfTheDeclaredSize_AreRejectedByTheReader()
        {
            JObject level = JObject.Parse(LevelSample);
            level["board"]!["rowsBottomFirst"]![2] = "#....#";

            var ex = Assert.Throws<ContentFormatException>(() => RoundJson.ReadLevel(level.ToString()));

            Assert.That(ex!.Path, Is.EqualTo("board.rowsBottomFirst[2]"));
        }

        [Test]
        public void Level_TrayWithOneColumn_IsRejectedByBoth()
        {
            JObject level = JObject.Parse(LevelSample);
            level["tray"] = new JArray(new JArray(0, 1));
            string json = level.ToString();

            Assert.That(ContractSchemas.IsValidRoundLevel(json), Is.False);
            Assert.Throws<ContentFormatException>(() => RoundJson.ReadLevel(json));
        }

        [Test]
        public void Level_ABridgeSiteHiddenAtTheStart_RoundTrips_AndAShownOneIsNotWritten()
        {
            // 17 §8 as amended on 2026-10-31: which sites a level shows over the cubes from its start (presentation).
            RoundLevel sample = RoundJson.ReadLevel(LevelSample);
            var level = new RoundLevel(
                18,
                sample.Width,
                sample.Height,
                sample.RowsBottomFirst,
                new[] { new RoundPod('G', 2), new RoundPod('P', 4) },
                new IReadOnlyList<int>[] { new[] { 0 }, new[] { 1 } },
                new[] { 3 },
                new[] { new RoundBridgeChoice(40, 33, "Левый мостик"), new RoundBridgeChoice(44, 37, "Правый мостик", shown: false) },
                5,
                RoundClass.SuperHard,
                1,
                null,
                "P9001",
                1,
                new[] { "bridge" },
                null,
                sample.Engine);

            string json = RoundJson.WriteLevel(level);
            RoundLevel back = RoundJson.ReadLevel(json);

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundLevel(json), Is.True);
                Assert.That(back.Bridge!.Select(c => c.Shown), Is.EqualTo(new[] { true, false }));
                Assert.That(RoundJson.WriteLevel(back), Is.EqualTo(json));
                Assert.That(JObject.Parse(json)["board"]!["hero"]!["choices"]![0]!["shown"], Is.Null, "a shown site is not written");
                Assert.That((bool)JObject.Parse(json)["board"]!["hero"]!["choices"]![1]!["shown"]!, Is.False);
            });
        }

        [Test]
        public void Level_WithHiddenCells_RoundTrips()
        {
            // 17 §8 «Скрытые клетки» (2026-11-01): board.hiddenCells, sorted cell indices of the rows; mechanics "cells".
            JObject root = JObject.Parse(LevelSample);
            root["board"]!["hiddenCells"] = new JArray(31, 38);
            root["mechanics"] = new JArray("cells");
            string json = root.ToString();

            RoundLevel level = RoundJson.ReadLevel(json);
            string written = RoundJson.WriteLevel(level);

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundLevel(written), Is.True);
                Assert.That(level.HiddenCells, Is.EqualTo(new[] { 31, 38 }));
                Assert.That(level.Mechanics, Is.EqualTo(new[] { "cells" }));
                Assert.That(RoundValidatorErrors(level), Is.Empty);
                Assert.That(RoundJson.WriteLevel(RoundJson.ReadLevel(written)), Is.EqualTo(written));
                Assert.That(JObject.Parse(written)["board"]!["hiddenCells"]!.ToString(Newtonsoft.Json.Formatting.None), Is.EqualTo("[31,38]"));
                Assert.That(JObject.Parse(RoundJson.WriteLevel(RoundJson.ReadLevel(LevelSample)))["board"]!["hiddenCells"], Is.Null, "absent means none");
            });
        }

        private static List<string> RoundValidatorErrors(RoundLevel level) => RoundLevelValidator.ValidateDefinition(level);

        [TestCase("[]", true, TestName = "HiddenCellsEmpty_IsRejectedByBoth")]
        [TestCase("[31,31]", true, TestName = "HiddenCellsTwice_IsRejectedByBoth")]
        [TestCase("[-1]", true, TestName = "HiddenCellNegative_IsRejectedByBoth")]
        [TestCase("[38,31]", false, TestName = "HiddenCellsUnsorted_IsRejectedByTheReader")]
        [TestCase("[56]", false, TestName = "HiddenCellOffTheBoard_IsRejectedByTheReader")]
        public void Level_BadHiddenCells_AreRejected(string cells, bool bySchema)
        {
            JObject root = JObject.Parse(LevelSample);
            root["board"]!["hiddenCells"] = JArray.Parse(cells);
            root["mechanics"] = new JArray("cells");
            string text = root.ToString();

            Assert.Multiple(() =>
            {
                if (bySchema)
                {
                    Assert.That(ContractSchemas.IsValidRoundLevel(text), Is.False, "schema");
                }

                Assert.Throws<ContentFormatException>(() => RoundJson.ReadLevel(text), "reader");
            });
        }

        [Test]
        public void Level_WithLatches_RoundTrips()
        {
            // 17 §8 «Засов и жёлудь-ключ» (2026-11-01): the top-level latches [{column, depth, key}]; mechanics "latch".
            JObject root = JObject.Parse(LevelSample);
            root["latches"] = JArray.Parse("[{\"column\": 1, \"depth\": 0, \"key\": 8}]");
            root["mechanics"] = new JArray("latch");
            string json = root.ToString();

            RoundLevel level = RoundJson.ReadLevel(json);
            string written = RoundJson.WriteLevel(level);

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundLevel(json), Is.True);
                Assert.That(ContractSchemas.IsValidRoundLevel(written), Is.True);
                Assert.That(level.Latches.Select(l => (l.Column, l.Depth, l.Key)), Is.EqualTo(new[] { (1, 0, 8) }));
                Assert.That(level.Mechanics, Is.EqualTo(new[] { "latch" }));
                Assert.That(RoundValidatorErrors(level), Is.Empty);
                Assert.That(RoundJson.WriteLevel(RoundJson.ReadLevel(written)), Is.EqualTo(written));
                Assert.That(JObject.Parse(written)["latches"]!.ToString(Newtonsoft.Json.Formatting.None), Is.EqualTo("[{\"column\":1,\"depth\":0,\"key\":8}]"));
                Assert.That(JObject.Parse(RoundJson.WriteLevel(RoundJson.ReadLevel(LevelSample)))["latches"], Is.Null, "absent means none");
            });
        }

        [TestCase("[]", true, TestName = "LatchesEmpty_IsRejectedByBoth")]
        [TestCase("[{\"column\": 1, \"depth\": 0}]", true, TestName = "LatchWithoutKey_IsRejectedByBoth")]
        [TestCase("[{\"column\": 1, \"depth\": -1, \"key\": 8}]", true, TestName = "LatchNegativeDepth_IsRejectedByBoth")]
        [TestCase("[{\"column\": 1, \"depth\": 0, \"key\": 8, \"tag\": 1}]", true, TestName = "LatchExtraProperty_IsRejectedByBoth")]
        [TestCase("[{\"column\": 1, \"depth\": 0, \"key\": 56}]", false, TestName = "LatchKeyOffTheBoard_IsRejectedByTheReader")]
        public void Level_BadLatches_AreRejected(string latches, bool bySchema)
        {
            JObject root = JObject.Parse(LevelSample);
            root["latches"] = JArray.Parse(latches);
            root["mechanics"] = new JArray("latch");
            string text = root.ToString();

            Assert.Multiple(() =>
            {
                if (bySchema)
                {
                    Assert.That(ContractSchemas.IsValidRoundLevel(text), Is.False, "schema");
                }

                Assert.Throws<ContentFormatException>(() => RoundJson.ReadLevel(text), "reader");
            });
        }

        // The sample board (rows bottom first): row 1 is open (cells 8–12), row 6 too (43–47); G at 30, 31, 37, 38; P at 23,
        // 24, 32, 39. The spring at 8, exits at 12 and 47 (spring and exits are reached from the start: allowed, the channel
        // is then ready at once); the shutter over the G square counts 2 P.
        private const string ChannelJson = "{\"spring\": 8, \"exits\": [{\"cell\": 12, \"route\": [8, 9, 10, 11, 12], \"rideUs\": 400000}, "
            + "{\"cell\": 47, \"route\": [8, 15, 22, 29, 36, 43, 44, 45, 46, 47], \"rideUs\": 600000}]}";

        private const string ShuttersJson = "[{\"cells\": [30, 31, 37, 38], \"code\": \"P\", \"count\": 2}]";

        [Test]
        public void Level_WithChannelAndShutters_RoundTrips()
        {
            // 17 §8 «Drop Водный канал», «Twig Деревянные створки» (2026-11-05): board.channel and board.shutters; mechanics
            // "canal" and "shutters".
            JObject root = JObject.Parse(LevelSample);
            root["board"]!["channel"] = JObject.Parse(ChannelJson);
            root["board"]!["shutters"] = JArray.Parse(ShuttersJson);
            root["mechanics"] = new JArray("canal", "shutters");
            string json = root.ToString();

            RoundLevel level = RoundJson.ReadLevel(json);
            string written = RoundJson.WriteLevel(level);

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundLevel(json), Is.True);
                Assert.That(ContractSchemas.IsValidRoundLevel(written), Is.True);
                Assert.That(level.Channel!.Spring, Is.EqualTo(8));
                Assert.That(level.Channel.Exits.Select(e => (e.Cell, e.Route.Count, e.RideUs)), Is.EqualTo(new[] { (12, 5, 400000L), (47, 10, 600000L) }));
                Assert.That(level.Shutters.Select(x => (x.Cells.Count, x.Code, x.Count)), Is.EqualTo(new[] { (4, 'P', 2) }));
                Assert.That(level.Mechanics, Is.EqualTo(new[] { "canal", "shutters" }));
                Assert.That(RoundValidatorErrors(level), Is.Empty);
                Assert.That(RoundJson.WriteLevel(RoundJson.ReadLevel(written)), Is.EqualTo(written));
                Assert.That(JObject.Parse(written)["board"]!["shutters"]!.ToString(Newtonsoft.Json.Formatting.None), Is.EqualTo("[{\"cells\":[30,31,37,38],\"code\":\"P\",\"count\":2}]"));
                JObject plain = JObject.Parse(RoundJson.WriteLevel(RoundJson.ReadLevel(LevelSample)));
                Assert.That(plain["board"]!["channel"], Is.Null, "absent means none");
                Assert.That(plain["board"]!["shutters"], Is.Null, "absent means none");
            });
        }

        [TestCase("channel", "{\"spring\": 8, \"exits\": [{\"cell\": 12, \"route\": [8, 9, 10, 11, 12], \"rideUs\": 400000}]}", true, TestName = "ChannelOneExit_IsRejectedByBoth")]
        [TestCase("channel", "{\"spring\": 8, \"exits\": [{\"cell\": 12, \"route\": [8, 9, 10, 11, 12], \"rideUs\": 0}, {\"cell\": 47, \"route\": [8, 47], \"rideUs\": 1000}]}", true, TestName = "ChannelRideZero_IsRejectedByBoth")]
        [TestCase("channel", "{\"spring\": 8, \"exits\": [{\"cell\": 12, \"route\": [8, 12], \"rideUs\": 1000, \"x\": 1}, {\"cell\": 47, \"route\": [8, 47], \"rideUs\": 1000}]}", true, TestName = "ChannelExtraProperty_IsRejectedByBoth")]
        [TestCase("channel", "{\"spring\": 99, \"exits\": [{\"cell\": 12, \"route\": [8, 12], \"rideUs\": 1000}, {\"cell\": 47, \"route\": [8, 47], \"rideUs\": 1000}]}", false, TestName = "ChannelSpringOffTheBoard_IsRejectedByTheReader")]
        [TestCase("shutters", "[{\"cells\": [30, 31], \"code\": \"x\", \"count\": 2}]", true, TestName = "ShutterBadCode_IsRejectedByBoth")]
        [TestCase("shutters", "[{\"cells\": [30, 31], \"code\": \"P\", \"count\": 0}]", true, TestName = "ShutterCountZero_IsRejectedByBoth")]
        [TestCase("shutters", "[]", true, TestName = "ShuttersEmpty_IsRejectedByBoth")]
        [TestCase("shutters", "[{\"cells\": [31, 30], \"code\": \"P\", \"count\": 1}]", false, TestName = "ShutterCellsUnsorted_IsRejectedByTheReader")]
        public void Level_BadChannelOrShutters_AreRejected(string key, string value, bool bySchema)
        {
            JObject root = JObject.Parse(LevelSample);
            root["board"]![key] = JToken.Parse(value);
            root["mechanics"] = new JArray(key == "channel" ? "canal" : "shutters");
            string text = root.ToString();

            Assert.Multiple(() =>
            {
                if (bySchema)
                {
                    Assert.That(ContractSchemas.IsValidRoundLevel(text), Is.False, "schema");
                }

                Assert.Throws<ContentFormatException>(() => RoundJson.ReadLevel(text), "reader");
            });
        }

        // Bloom's closed bud over the G square (30, 31, 37, 38), counting 3 units of any work (the sample's P cells).
        private const string BudsJson = "[{\"cells\": [30, 31, 37, 38], \"count\": 3}]";

        [Test]
        public void Level_WithABud_RoundTrips()
        {
            // 17 §8 «Bloom Закрытый бутон» (the owner, 2026-12-24; spec 006 FR-072): board.buds; mechanic "bud".
            JObject root = JObject.Parse(LevelSample);
            root["board"]!["buds"] = JArray.Parse(BudsJson);
            root["mechanics"] = new JArray("bud");
            string json = root.ToString();

            RoundLevel level = RoundJson.ReadLevel(json);
            string written = RoundJson.WriteLevel(level);

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundLevel(json), Is.True);
                Assert.That(ContractSchemas.IsValidRoundLevel(written), Is.True);
                Assert.That(level.Buds.Select(x => (string.Join(",", x.Cells), x.Count)), Is.EqualTo(new[] { ("30,31,37,38", 3) }));
                Assert.That(level.Mechanics, Is.EqualTo(new[] { "bud" }));
                Assert.That(RoundValidatorErrors(level), Is.Empty);
                Assert.That(RoundJson.WriteLevel(RoundJson.ReadLevel(written)), Is.EqualTo(written));
                Assert.That(JObject.Parse(written)["board"]!["buds"]!.ToString(Newtonsoft.Json.Formatting.None), Is.EqualTo("[{\"cells\":[30,31,37,38],\"count\":3}]"));
                Assert.That(RoundJson.ReadLevel(LevelSample).Buds, Is.Empty);
                Assert.That(JObject.Parse(RoundJson.WriteLevel(RoundJson.ReadLevel(LevelSample)))["board"]!["buds"], Is.Null, "absent means none");
            });
        }

        [Test]
        public void Level_ABudIntroduction_IsRead()
        {
            JObject root = JObject.Parse(LevelSample);
            root["board"]!["buds"] = JArray.Parse(BudsJson);
            root["mechanics"] = new JArray("bud");
            root["introduction"] = JObject.Parse("{\"mechanic\": \"bud\", \"second\": false}");
            string json = root.ToString();

            Assert.That(ContractSchemas.IsValidRoundLevel(json), Is.True);
            Assert.That(RoundJson.ReadLevel(json).Introduction!.Mechanic, Is.EqualTo("bud"));
        }

        // Drop's well on the empty square (18, 19, 25, 26) right of the lower P cells, taking five P (its pod then carries nine).
        private const string WellsJson = "[{\"cells\": [18, 19, 25, 26], \"code\": \"P\", \"count\": 5}]";

        private static JObject WithWell(string wells)
        {
            JObject root = JObject.Parse(LevelSample);
            root["board"]!["wells"] = JToken.Parse(wells);
            root["pods"]![1]!["count"] = 9;
            root["mechanics"] = new JArray("well");
            return root;
        }

        [Test]
        public void Level_WithAWell_RoundTrips()
        {
            // 17 §8 «Drop Колодец» (the owner, 2026-12-27; spec 006 FR-073): board.wells; mechanic "well".
            string json = WithWell(WellsJson).ToString();
            RoundLevel level = RoundJson.ReadLevel(json);
            string written = RoundJson.WriteLevel(level);

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundLevel(json), Is.True);
                Assert.That(ContractSchemas.IsValidRoundLevel(written), Is.True);
                Assert.That(level.Wells.Select(x => (string.Join(",", x.Cells), x.Code, x.Count)), Is.EqualTo(new[] { ("18,19,25,26", 'P', 5) }));
                Assert.That(level.WellWork(), Is.EqualTo(5));
                Assert.That(level.WellWork('G'), Is.EqualTo(0));
                Assert.That(level.Mechanics, Is.EqualTo(new[] { "well" }));
                Assert.That(RoundValidatorErrors(level), Is.Empty);
                Assert.That(RoundJson.WriteLevel(RoundJson.ReadLevel(written)), Is.EqualTo(written));
                Assert.That(JObject.Parse(written)["board"]!["wells"]!.ToString(Newtonsoft.Json.Formatting.None), Is.EqualTo("[{\"cells\":[18,19,25,26],\"code\":\"P\",\"count\":5}]"));
                Assert.That(RoundJson.ReadLevel(LevelSample).Wells, Is.Empty);
                Assert.That(JObject.Parse(RoundJson.WriteLevel(RoundJson.ReadLevel(LevelSample)))["board"]!["wells"], Is.Null, "absent means none");
            });
        }

        [Test]
        public void Level_AWellIntroduction_IsRead()
        {
            JObject root = WithWell(WellsJson);
            root["introduction"] = JObject.Parse("{\"mechanic\": \"well\", \"second\": false}");
            string json = root.ToString();

            Assert.That(ContractSchemas.IsValidRoundLevel(json), Is.True);
            Assert.That(RoundJson.ReadLevel(json).Introduction!.Mechanic, Is.EqualTo("well"));
        }

        [TestCase("[{\"cells\": [18, 19], \"code\": \"P\", \"count\": 0}]", true, TestName = "WellCountZero_IsRejectedByBoth")]
        [TestCase("[{\"cells\": [18, 19], \"code\": \"P\"}]", true, TestName = "WellWithoutCount_IsRejectedByBoth")]
        [TestCase("[{\"cells\": [18, 19], \"count\": 5}]", true, TestName = "WellWithoutAMaterial_IsRejectedByBoth")]
        [TestCase("[{\"cells\": [18, 19], \"code\": \"q\", \"count\": 5}]", true, TestName = "WellOfAnUnknownMaterial_IsRejectedByBoth")]
        [TestCase("[{\"cells\": [], \"code\": \"P\", \"count\": 5}]", true, TestName = "WellWithoutCells_IsRejectedByBoth")]
        [TestCase("[]", true, TestName = "WellsEmpty_IsRejectedByBoth")]
        [TestCase("[{\"cells\": [19, 18], \"code\": \"P\", \"count\": 5}]", false, TestName = "WellCellsUnsorted_IsRejectedByTheReader")]
        [TestCase("[{\"cells\": [18, 999], \"code\": \"P\", \"count\": 5}]", false, TestName = "WellCellOffTheBoard_IsRejectedByTheReader")]
        public void Level_BadWells_AreRejected(string value, bool bySchema)
        {
            string text = WithWell(value).ToString();

            Assert.Multiple(() =>
            {
                if (bySchema)
                {
                    Assert.That(ContractSchemas.IsValidRoundLevel(text), Is.False, "schema");
                }

                Assert.Throws<ContentFormatException>(() => RoundJson.ReadLevel(text), "reader");
            });
        }

        // Bloom's seed: one unit of the sample's first pod as a capsule of its own, a pod that stands in no column.
        private static JObject WithSeed(string seeds)
        {
            JObject root = JObject.Parse(LevelSample);
            var pods = (JArray)root["pods"]!;
            int child = pods.Count;
            pods[0]["count"] = pods[0].Value<int>("count") - 1;
            pods.Add(new JObject { ["code"] = pods[0].Value<string>("code"), ["count"] = 1 });
            root["seeds"] = JToken.Parse(seeds.Replace("CHILD", child.ToString(System.Globalization.CultureInfo.InvariantCulture)));
            root["mechanics"] = new JArray("seed");
            return root;
        }

        [Test]
        public void Level_WithASeed_RoundTrips()
        {
            // 17 §8 «Bloom Семечко» (the owner, 2026-12-28; spec 006 FR-074): root seeds; mechanic "seed".
            JObject root = WithSeed("[{\"parent\": 0, \"child\": CHILD, \"columns\": [0, 1]}]");
            root["introduction"] = JObject.Parse("{\"mechanic\": \"seed\", \"second\": false}");
            string json = root.ToString();
            RoundLevel level = RoundJson.ReadLevel(json);
            string written = RoundJson.WriteLevel(level);

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundLevel(json), Is.True);
                Assert.That(ContractSchemas.IsValidRoundLevel(written), Is.True);
                Assert.That(level.Seeds.Select(x => (x.Parent, x.Child, string.Join(",", x.Columns))), Is.EqualTo(new[] { (0, level.Pods.Count - 1, "0,1") }));
                Assert.That(level.Mechanics, Is.EqualTo(new[] { "seed" }));
                Assert.That(level.Introduction!.Mechanic, Is.EqualTo("seed"));
                Assert.That(RoundValidatorErrors(level), Is.Empty);
                Assert.That(RoundJson.WriteLevel(RoundJson.ReadLevel(written)), Is.EqualTo(written));
                Assert.That(JToken.DeepEquals(JObject.Parse(written)["seeds"], root["seeds"]), Is.True);
                Assert.That(RoundJson.ReadLevel(LevelSample).Seeds, Is.Empty);
                Assert.That(JObject.Parse(RoundJson.WriteLevel(RoundJson.ReadLevel(LevelSample)))["seeds"], Is.Null, "absent means none");
            });
        }

        [TestCase("[]", true, TestName = "SeedsEmpty_IsRejectedByBoth")]
        [TestCase("[{\"parent\": 0, \"child\": CHILD}]", true, TestName = "SeedWithoutColumns_IsRejectedByBoth")]
        [TestCase("[{\"parent\": 0, \"child\": CHILD, \"columns\": [0]}]", true, TestName = "SeedOfOneColumn_IsRejectedByBoth")]
        [TestCase("[{\"parent\": 0, \"child\": CHILD, \"columns\": [0, 1], \"count\": 5}]", true, TestName = "SeedWithACount_IsRejectedByBoth")]
        [TestCase("[{\"child\": CHILD, \"columns\": [0, 1]}]", true, TestName = "SeedWithoutAParent_IsRejectedByBoth")]
        [TestCase("[{\"parent\": 0, \"child\": 99, \"columns\": [0, 1]}]", false, TestName = "SeedOfNoPod_IsRejectedByTheReader")]
        [TestCase("[{\"parent\": 0, \"child\": CHILD, \"columns\": [0, 9]}]", false, TestName = "SeedOfNoColumn_IsRejectedByTheReader")]
        public void Level_BadSeeds_AreRejected(string value, bool bySchema)
        {
            string text = WithSeed(value).ToString();

            Assert.Multiple(() =>
            {
                if (bySchema)
                {
                    Assert.That(ContractSchemas.IsValidRoundLevel(text), Is.False, "schema");
                }

                Assert.Throws<ContentFormatException>(() => RoundJson.ReadLevel(text), "reader");
            });
        }

        [TestCase("[{\"cells\": [30, 31], \"count\": 0}]", true, TestName = "BudCountZero_IsRejectedByBoth")]
        [TestCase("[{\"cells\": [30, 31]}]", true, TestName = "BudWithoutCount_IsRejectedByBoth")]
        [TestCase("[{\"cells\": [30, 31], \"count\": 1, \"code\": \"P\"}]", true, TestName = "BudWithAMaterial_IsRejectedByBoth")]
        [TestCase("[{\"cells\": [], \"count\": 1}]", true, TestName = "BudWithoutCells_IsRejectedByBoth")]
        [TestCase("[]", true, TestName = "BudsEmpty_IsRejectedByBoth")]
        [TestCase("[{\"cells\": [31, 30], \"count\": 1}]", false, TestName = "BudCellsUnsorted_IsRejectedByTheReader")]
        [TestCase("[{\"cells\": [30, 999], \"count\": 1}]", false, TestName = "BudCellOffTheBoard_IsRejectedByTheReader")]
        public void Level_BadBuds_AreRejected(string value, bool bySchema)
        {
            JObject root = JObject.Parse(LevelSample);
            root["board"]!["buds"] = JToken.Parse(value);
            root["mechanics"] = new JArray("bud");
            string text = root.ToString();

            Assert.Multiple(() =>
            {
                if (bySchema)
                {
                    Assert.That(ContractSchemas.IsValidRoundLevel(text), Is.False, "schema");
                }

                Assert.Throws<ContentFormatException>(() => RoundJson.ReadLevel(text), "reader");
            });
        }

        [TestCase("{\"atUs\":99000000,\"exit\":1,\"type\":\"channel\"}", "channel exit=1 at=99000000", RoundCommandType.Channel, 1, -1, TestName = "Proof_WithAChannelCommand_RoundTrips")]
        [TestCase("{\"atUs\":99000000,\"column\":2,\"seed\":1,\"type\":\"plant\"}", "plant seed=1 column=2 at=99000000", RoundCommandType.Plant, 2, 1, TestName = "Proof_WithAPlantingCommand_RoundTrips")]
        public void Proof_WithACommand_RoundTrips(string command, string text, RoundCommandType type, int index, int seed)
        {
            JObject root = JObject.Parse(ProofSample);
            var commands = (JArray)root["solution"]!["commands"]!;
            commands.Add(JObject.Parse(command));
            string json = root.ToString();
            RoundProof proof = RoundJson.ReadProof(json);
            RoundCommand last = proof.Solution.Commands[proof.Solution.Commands.Count - 1];

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundProof(json), Is.True);
                Assert.That((last.Type, last.Index, last.Seed, last.AtUs), Is.EqualTo((type, index, seed, 99000000L)));
                Assert.That(last.Input.ToString(), Is.EqualTo(text));
                Assert.That(last.Action, Is.EqualTo(RoundInput.Parse(text).Action));
                Assert.That(RoundJson.WriteProof(RoundJson.ReadProof(RoundJson.WriteProof(proof))), Is.EqualTo(RoundJson.WriteProof(proof)));
                Assert.That(JObject.Parse(RoundJson.WriteProof(proof))["solution"]!["commands"]!.Last!.ToString(Newtonsoft.Json.Formatting.None),
                    Is.EqualTo(command));
            });
        }

        [Test]
        public void Level_ALatchKeyOnAWall_IsTheValidatorsJob()
        {
            JObject root = JObject.Parse(LevelSample);
            root["latches"] = JArray.Parse("[{\"column\": 1, \"depth\": 0, \"key\": 0}]");
            root["mechanics"] = new JArray("latch");

            RoundLevel level = RoundJson.ReadLevel(root.ToString());

            Assert.That(RoundLevelValidator.ValidateDefinition(level), Does.Contain(RoundLevelValidator.LatchKey));
        }

        [Test]
        public void Picture_TheOwnersRights_RoundTrip()
        {
            // A franchise or meme picture the owner took in by his own decision (pictures.mjs rights --owner, 2026-11-01).
            JObject picture = JObject.Parse(PictureSample);
            picture["rights"] = "owner";
            string json = picture.ToString();

            RoundPicture read = RoundJson.ReadPicture(json);
            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundPicture(json), Is.True);
                Assert.That(read.Rights, Is.EqualTo(RoundPicture.OwnerRights));
                Assert.That(JObject.Parse(RoundJson.WritePicture(read))["rights"]!.ToString(), Is.EqualTo("owner"));
                Assert.That(read.Recolored(new[] { (0, 0, read.RowsTopFirst[0][0] == 'G' ? 'P' : 'G') }).Rights, Is.EqualTo(RoundPicture.OwnerRights));
                Assert.That(RoundJson.ReadPicture(PictureSample).Rights, Is.EqualTo(RoundPicture.OwnRights));
            });
        }

        [Test]
        public void Level_AHiddenCellOnAWall_IsTheValidatorsJob()
        {
            JObject root = JObject.Parse(LevelSample);
            root["board"]!["hiddenCells"] = new JArray(0);
            root["mechanics"] = new JArray("cells");

            RoundLevel level = RoundJson.ReadLevel(root.ToString());

            Assert.That(RoundLevelValidator.ValidateDefinition(level), Does.Contain(RoundLevelValidator.HiddenCellMaterial));
        }

        [TestCase(true)]
        [TestCase("no")]
        public void Level_ABadBridgeShown_IsRejectedByBoth(object value)
        {
            RoundLevel sample = RoundJson.ReadLevel(LevelSample);
            var level = new RoundLevel(
                18, sample.Width, sample.Height, sample.RowsBottomFirst,
                new[] { new RoundPod('G', 2), new RoundPod('P', 4) },
                new IReadOnlyList<int>[] { new[] { 0 }, new[] { 1 } },
                new[] { 3 },
                new[] { new RoundBridgeChoice(40, 33, "Левый мостик"), new RoundBridgeChoice(44, 37, "Правый мостик") },
                5, RoundClass.Normal, 1, null, "P9001", 1, new[] { "bridge" }, null, sample.Engine);
            JObject json = JObject.Parse(RoundJson.WriteLevel(level));
            json["board"]!["hero"]!["choices"]![0]!["shown"] = JToken.FromObject(value);
            string text = json.ToString();

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundLevel(text), Is.False, "schema");
                Assert.Throws<ContentFormatException>(() => RoundJson.ReadLevel(text), "reader");
            });
        }

        [Test]
        public void Proof_ABridgeLevelsRandomTestNamesItsBridge_AndRoundTrips()
        {
            JObject proof = JObject.Parse(ProofSample);
            proof["randomTest"]!["bridge"] = 1;
            string json = proof.ToString();

            RoundProof read = RoundJson.ReadProof(json);

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundProof(json), Is.True);
                Assert.That(read.RandomTest.Bridge, Is.EqualTo(1));
                Assert.That(RoundJson.ReadProof(RoundJson.WriteProof(read)).RandomTest.Bridge, Is.EqualTo(1));
                Assert.That(RoundJson.ReadProof(ProofSample).RandomTest.Bridge, Is.Null, "absent: every bridge may be built");
            });
        }

        [TestCase(-1)]
        [TestCase("left")]
        public void Proof_ABadRandomTestBridge_IsRejectedByBoth(object value)
        {
            JObject proof = JObject.Parse(ProofSample);
            proof["randomTest"]!["bridge"] = JToken.FromObject(value);
            string json = proof.ToString();

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundProof(json), Is.False, "schema");
                Assert.Throws<ContentFormatException>(() => RoundJson.ReadProof(json), "reader");
            });
        }

        [Test]
        public void Proof_ADecidingChannelLevelsRandomTestNamesItsExit_AndRoundTrips()
        {
            // rules 17 §5, the owner, 2026-11-05: a Super Hard where exactly one exit wins is measured with that exit
            JObject proof = JObject.Parse(ProofSample);
            proof["randomTest"]!["exit"] = 1;
            string json = proof.ToString();

            RoundProof read = RoundJson.ReadProof(json);
            string written = RoundJson.WriteProof(read);

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundProof(json), Is.True);
                Assert.That(read.RandomTest.Exit, Is.EqualTo(1));
                Assert.That(read.RandomTest.Bridge, Is.Null);
                Assert.That(JObject.Parse(written)["randomTest"]!["exit"]!.Value<int>(), Is.EqualTo(1));
                Assert.That(RoundJson.ReadProof(written).RandomTest.Exit, Is.EqualTo(1));
                Assert.That(RoundJson.ReadProof(ProofSample).RandomTest.Exit, Is.Null, "absent: every exit may be chosen");
                Assert.That(JObject.Parse(RoundJson.WriteProof(RoundJson.ReadProof(ProofSample)))["randomTest"]!["exit"], Is.Null, "absent stays absent");
            });
        }

        [TestCase(-1)]
        [TestCase("left")]
        public void Proof_ABadRandomTestExit_IsRejectedByBoth(object value)
        {
            JObject proof = JObject.Parse(ProofSample);
            proof["randomTest"]!["exit"] = JToken.FromObject(value);
            string json = proof.ToString();

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundProof(json), Is.False, "schema");
                Assert.Throws<ContentFormatException>(() => RoundJson.ReadProof(json), "reader");
            });
        }

        [TestCase("format")]
        [TestCase("number")]
        [TestCase("definitionVersion")]
        [TestCase("solution")]
        [TestCase("randomTest")]
        [TestCase("checks")]
        [TestCase("audit")]
        [TestCase("engine")]
        public void Proof_MissingRequiredField_IsRejectedByBoth(string name)
        {
            JObject proof = JObject.Parse(ProofSample);
            proof.Remove(name);
            string json = proof.ToString();

            Assert.That(ContractSchemas.IsValidRoundProof(json), Is.False);
            var ex = Assert.Throws<ContentFormatException>(() => RoundJson.ReadProof(json));
            Assert.That(ex!.Path, Is.EqualTo(name));
        }

        [TestCase("solution", "endUs")]
        [TestCase("randomTest", "wilson95")]
        [TestCase("randomTest", "policy")]
        [TestCase("audit", "report")]
        [TestCase("engine", "clock")]
        public void Proof_MissingNestedField_IsRejectedByBoth(string parent, string name)
        {
            JObject proof = JObject.Parse(ProofSample);
            ((JObject)proof[parent]!).Remove(name);
            string json = proof.ToString();

            Assert.That(ContractSchemas.IsValidRoundProof(json), Is.False);
            var ex = Assert.Throws<ContentFormatException>(() => RoundJson.ReadProof(json));
            Assert.That(ex!.Path, Is.EqualTo(parent + "." + name));
        }

        [TestCase("randomTest.runs", 200)]
        [TestCase("randomTest.share", 1.5)]
        [TestCase("solution.outcome", "Jammed")]
        [TestCase("solution.commands[0].type", "shuffle")]
        [TestCase("audit.result", "NO")]
        public void Proof_SchemaViolation_IsRejectedByBoth(string path, object value)
        {
            JObject proof = JObject.Parse(ProofSample);
            proof.SelectToken(path)!.Replace(JToken.FromObject(value));
            string json = proof.ToString();

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundProof(json), Is.False, "schema");
                Assert.Throws<ContentFormatException>(() => RoundJson.ReadProof(json), "reader");
            });
        }

        [Test]
        public void Proof_TapWithAChoice_IsRejectedByBoth()
        {
            JObject proof = JObject.Parse(ProofSample);
            proof["solution"]!["commands"]![0]!["choice"] = 1;
            string json = proof.ToString();

            Assert.That(ContractSchemas.IsValidRoundProof(json), Is.False);
            Assert.Throws<ContentFormatException>(() => RoundJson.ReadProof(json));
        }

        [TestCase("id", "P9")]
        [TestCase("w", 61)]
        [TestCase("rights", "franchise")]
        [TestCase("approval.status", "draft")]
        [TestCase("rows[0]", "GQP")]
        public void Picture_SchemaViolation_IsRejectedByBoth(string path, object value)
        {
            JObject picture = JObject.Parse(PictureSample);
            picture.SelectToken(path)!.Replace(JToken.FromObject(value));
            string json = picture.ToString();

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundPicture(json), Is.False, "schema");
                Assert.Throws<ContentFormatException>(() => RoundJson.ReadPicture(json), "reader");
            });
        }

        [Test]
        public void Picture_NotRectangular_IsRejectedByTheReader()
        {
            JObject picture = JObject.Parse(PictureSample);
            picture["rows"]![1] = "GG";

            Assert.Throws<ContentFormatException>(() => RoundJson.ReadPicture(picture.ToString()));
        }

        [Test]
        public void DefinitionRules_AreTheValidatorsJob()
        {
            // The schema and the reader accept a level whose accounting is wrong (5 G cells, pods count 4 + 4 …): the
            // definition rules are RoundLevelValidator's (T008).
            JObject level = JObject.Parse(LevelSample);
            level["pods"]![0]!["count"] = 9;
            string json = level.ToString();

            Assert.That(ContractSchemas.IsValidRoundLevel(json), Is.True);
            Assert.DoesNotThrow(() => RoundJson.ReadLevel(json));
        }

        // ------------------------------------------------------------ T008 seam
        // TODO(T008, after the merge): assert RoundLevelValidator's errors on levels read by RoundJson here:
        //   "board 7–64 wide, 8–64 high"; row length and characters; "tray is a partition of the pods", 2–6 columns,
        //   capacity 5; pod count 1–60; "exact accounting: cells of each code equal the sum of counts" (the level of
        //   DefinitionRules_AreTheValidatorsJob); "groups are pairs in different columns at equal start depth"; "hidden pods
        //   are at most 6, never in a group"; "bridge sites are walls with an orthogonal neighbour as anchor"; mechanics match pods
        //   and hero; an exception accepted only for the rule it names.
        [Test]
        [Ignore("T008: RoundLevelValidator is written in parallel; assert its errors here after the merge.")]
        public void Validator_Errors_OnLevelsReadFromJson()
        {
        }

        // ------------------------------------------------------------ fixtures, manifest and packs

        [Test]
        public void Fixture_ReadsTheContractShape()
        {
            string json = @"{
  ""format"": ""round-conformance.v1"", ""number"": 1, ""definitionVersion"": 1,
  ""engine"": " + JObject.Parse(LevelSample)["engine"] + @",
  ""solution"": {
    ""windows"": [{""command"": {""type"": ""tap"", ""pod"": 0, ""atUs"": 0}, ""events"": ""sha256:aa"", ""signature"": ""sha256:bb""}],
    ""outcome"": ""Won"", ""endUs"": 6600000, ""finalSignature"": ""sha256:cc""
  },
  ""random"": {""policy"": ""17§5 extended"", ""seedBase"": 1, ""runs"": 1,
    ""games"": [{""seed"": 7920, ""outcome"": ""Won"", ""endUs"": 61250000, ""finalSignature"": ""sha256:dd""}], ""wins"": 1},
  ""owner"": [{""source"": ""results.json"", ""attempt"": ""a1"", ""commands"": [{""type"": ""tap"", ""pod"": 1, ""atUs"": 787200}],
    ""outcome"": ""won"", ""endUs"": 90514000, ""finalSignature"": ""sha256:ee""}],
  ""extra"": true
}";

            RoundConformanceFixture fixture = RoundJson.ReadFixture(json);

            Assert.Multiple(() =>
            {
                Assert.That(fixture.Number, Is.EqualTo(1));
                Assert.That(fixture.Windows.Single().Command, Is.EqualTo(new RoundCommand(RoundCommandType.Tap, 0, 0)));
                Assert.That(fixture.SolutionEndUs, Is.EqualTo(6_600_000));
                Assert.That(fixture.Games.Single().Seed, Is.EqualTo(7920));
                Assert.That(fixture.RandomWins, Is.EqualTo(1));
                Assert.That(fixture.Owner.Single().Commands.Single().AtUs, Is.EqualTo(787_200));
                Assert.That(fixture.Document["extra"]!.Value<bool>(), Is.True);
            });
        }

        [Test]
        public void Packs_ReadBackWhatWasPublished()
        {
            RoundLevel level = RoundJson.ReadLevel(LevelSample);
            RoundPicture picture = RoundJson.ReadPicture(PictureSample);

            RoundContentManifest manifest = RoundPacks.Build(3, new[] { level }, new[] { picture }, out IReadOnlyList<RoundPackFile> files);
            string manifestJson = manifest.Write();
            RoundContentManifest read = RoundContentManifest.Read(manifestJson);
            RoundPackFile levelPack = files.Single(f => f.Entry.Kind == RoundPackKind.Levels);
            RoundPackFile picturePack = files.Single(f => f.Entry.Kind == RoundPackKind.Pictures);

            Assert.Multiple(() =>
            {
                Assert.That(ContractSchemas.IsValidRoundManifest(manifestJson), Is.True);
                Assert.That(read.Write(), Is.EqualTo(manifestJson));
                Assert.That(read.ContentVersion, Is.EqualTo(3));
                Assert.That(read.Levels.Single().PictureId, Is.EqualTo("P9001"));
                Assert.That(levelPack.Entry.Path, Is.EqualTo("levels/round_levels_0001_0001.jsonl.gz"));
                Assert.That(picturePack.Entry.Path, Is.EqualTo("pictures/round_pictures.jsonl.gz"));
                Assert.That(RoundJson.WriteLevel(RoundPacks.ReadLevels(read.Packs[0], levelPack.Bytes).Single()), Is.EqualTo(LevelSample));
                Assert.That(RoundJson.WritePicture(RoundPacks.ReadPictures(read.Packs[1], picturePack.Bytes).Single()), Is.EqualTo(PictureSample));
            });
        }

        [Test]
        public void Packs_AreTheSameBytesOnEveryRun()
        {
            RoundLevel level = RoundJson.ReadLevel(LevelSample);
            RoundPicture picture = RoundJson.ReadPicture(PictureSample);

            RoundPacks.Build(1, new[] { level }, new[] { picture }, out IReadOnlyList<RoundPackFile> first);
            RoundPacks.Build(1, new[] { level }, new[] { picture }, out IReadOnlyList<RoundPackFile> second);

            Assert.That(first.Select(f => f.Entry.Sha256), Is.EqualTo(second.Select(f => f.Entry.Sha256)));
        }

        [Test]
        public void Packs_ATamperedPack_IsRefused()
        {
            RoundPacks.Build(1, new[] { RoundJson.ReadLevel(LevelSample) }, new[] { RoundJson.ReadPicture(PictureSample) }, out IReadOnlyList<RoundPackFile> files);
            byte[] bytes = (byte[])files[0].Bytes.Clone();
            bytes[bytes.Length - 1] ^= 1;

            Assert.Throws<ContentIntegrityException>(() => RoundPacks.ReadLevels(files[0].Entry, bytes));
        }

        [TestCase("round-level.schema.json")]
        [TestCase("round-picture.schema.json")]
        [TestCase("round-proof.schema.json")]
        [TestCase("round-content-manifest.schema.json")]
        public void TheEmbeddedRoundSchemas_AreTheContractsUnchanged(string file)
        {
            DirectoryInfo? dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "core", "Bloomlings.sln")))
            {
                dir = dir.Parent;
            }

            string contract = File.ReadAllText(Path.Combine(dir!.FullName, "specs", "006-round-levels-in-game", "contracts", file));

            Assert.That(SchemaResources.Read(file), Is.EqualTo(contract));
        }
    }
}
