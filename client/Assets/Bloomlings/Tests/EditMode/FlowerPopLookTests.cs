using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>Flower Pop's page (the owner's Flower_Pop.zip of 2026-12-19): its layout on phones and a tablet, his sizes and curves, the bar, the wave, its pictures.</summary>
    public class FlowerPopLookTests
    {
        private static IEnumerable<(FlowerPopRegions R, Box Safe)> Pages()
        {
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 1920f, 63f, 0f), (1080f, 2340f, 110f, 63f), (1080f, 2400f, 120f, 70f), (1536f, 2048f, 40f, 30f) })
            {
                var screen = new Box(0f, 0f, w, h);
                var safe = new Box(0f, top, w, h - bottom);
                yield return (FlowerPopLook.Page(screen, safe), safe);
            }
        }

        [Test]
        public void ThePage_KeepsHisUnits_AndEveryPartOnTheSafeArea()
        {
            foreach ((FlowerPopRegions r, Box safe) in Pages())
            {
                string at = safe.Right + "x" + safe.Bottom;
                Assert.That(r.K, Is.EqualTo(Math.Min(safe.Width / 900f, safe.Height / 1800f)).Within(1e-4f), at + ": even scale");
                foreach (Box b in new[] { r.Title, r.Info, r.Close, r.Track, r.Pill, r.Can, r.CanPill })
                {
                    Assert.That(b.Within(safe.Inset(-1f)), Is.True, at + ": " + b);
                }

                for (int i = 0; i < FlowerPopRules.Cells; i++)
                {
                    Assert.That(r.Pad(i).Within(safe.Inset(-1f)), Is.True, at + ": pad " + i);
                    Assert.That(r.Hit(i).Within(r.Pond), Is.True, at + ": its touch square in the pond");
                }

                Assert.That(r.Pad(0).Top, Is.GreaterThan(r.Pill.Bottom), at + ": the pond under the plaque");
                Assert.That(r.Pad(24).Bottom, Is.LessThan(r.Can.Top + (40f * r.K)), at + ": the pond over the can");
                Assert.That(Overlap(r.Hit(0), r.Hit(1)), Is.False, at + ": the pads' squares never overlap");
                Assert.That(Overlap(r.Info, r.Title), Is.False, at + ": (i) clear of the plank");
                Assert.That(Overlap(r.Close, r.Title), Is.False, at + ": the close clear of the plank");
            }
        }

        private static bool Overlap(Box a, Box b) => a.Left < b.Right && b.Left < a.Right && a.Top < b.Bottom && b.Top < a.Bottom;

        [Test]
        public void HisCells_AndHisCurves()
        {
            Assert.That(FlowerPopLook.CellX(0), Is.EqualTo(102f));
            Assert.That(FlowerPopLook.CellX(4), Is.EqualTo(798f));
            Assert.That(FlowerPopLook.CellY(0), Is.EqualTo(567f));
            Assert.That(FlowerPopLook.CellY(4), Is.EqualTo(1263f));
            Assert.That(FlowerPopLook.PopScale(0f), Is.EqualTo(1f));
            Assert.That(FlowerPopLook.PopScale(0.25f), Is.GreaterThan(0.95f), "it swells first");
            Assert.That(FlowerPopLook.PopScale(1f), Is.EqualTo(0f), "then it is gone");
            Assert.That(FlowerPopLook.ArrowDegrees(2), Is.EqualTo(90f));
            Assert.That(FlowerPopLook.PetalDegrees(1), Is.EqualTo(0f), "his petal points up-right");
            (float x0, float y0) = FlowerPopLook.Drop(100f, 900f, 500f, 300f, 0f, 1f);
            (float x1, float y1) = FlowerPopLook.Drop(100f, 900f, 500f, 300f, 1f, 1f);
            (float _, float ym) = FlowerPopLook.Drop(100f, 900f, 500f, 300f, 0.5f, 1f);
            Assert.That((x0, y0), Is.EqualTo((100f, 900f)));
            Assert.That(x1, Is.EqualTo(500f).Within(1e-3f));
            Assert.That(y1, Is.EqualTo(300f).Within(1e-3f));
            Assert.That(ym, Is.EqualTo(600f - FlowerPopLook.DropArc).Within(1e-2f), "his arc lifts the drop 270 units at its middle");
        }

        [Test]
        public void TheBar_ReachesHisChests_AtTheirStages()
        {
            int stages = FlowerPopPlanData.Stages;
            float[] at = FlowerPopLook.CheckpointShares(stages);
            Assert.That(at.Count(a => a >= 0f), Is.EqualTo(3), "two chests and the royal");
            Assert.That(at[1], Is.EqualTo((303f - 170f) / 560f).Within(1e-4f), "his first chest");
            Assert.That(at[3], Is.EqualTo((488f - 170f) / 560f).Within(1e-4f), "his second chest");
            Assert.That(at[5], Is.EqualTo(1f));
            Assert.That(FlowerPopLook.Progress(0, stages), Is.EqualTo(0f));
            Assert.That(FlowerPopLook.Progress(2, stages), Is.EqualTo(at[1]).Within(1e-4f));
            Assert.That(FlowerPopLook.Progress(4, stages), Is.EqualTo(at[3]).Within(1e-4f));
            Assert.That(FlowerPopLook.Progress(6, stages), Is.EqualTo(1f));
            Assert.That(Enumerable.Range(0, 7).Select(n => FlowerPopLook.Progress(n, stages)), Is.Ordered, "it only grows");
            Assert.That(FlowerPopLook.ChestPlace(1f), Is.EqualTo((704f - 170f) / 560f).Within(1e-4f), "the royal a little in from the end");
        }

        [Test]
        public void TheWave_RunsTopDown_SlowingInTheMiddle_AndTheBudsOpenBehindIt()
        {
            const float Middle = 1000f, Span = 1400f;
            Assert.That(FlowerPopLook.WaveY(0f, Middle, Span), Is.EqualTo(Middle - Span), "from above the screen");
            Assert.That(FlowerPopLook.WaveY(1f, Middle, Span), Is.EqualTo(Middle + Span), "to below it");
            Assert.That(FlowerPopLook.WaveY(0.5f, Middle, Span), Is.EqualTo(Middle), "the middle at half way");
            float slow = FlowerPopLook.WaveY(0.55f, Middle, Span) - FlowerPopLook.WaveY(0.45f, Middle, Span);
            float fast = FlowerPopLook.WaveY(0.1f, Middle, Span) - FlowerPopLook.WaveY(0f, Middle, Span);
            Assert.That(slow, Is.LessThan(fast / 10f), "it slows in the middle");
            foreach (float q in new[] { 0.1f, 0.3f, 0.5f, 0.7f, 0.95f })
            {
                Assert.That(FlowerPopLook.WaveAt(FlowerPopLook.WaveY(q, Middle, Span), Middle, Span), Is.EqualTo(q).Within(1e-3f));
            }

            Assert.That(FlowerPopLook.Bloom(0f), Is.EqualTo(0f));
            Assert.That(FlowerPopLook.Bloom(FlowerPopLook.BloomSeconds), Is.EqualTo(1f));
            Assert.That(Enumerable.Range(1, 20).Max(k => FlowerPopLook.Bloom(FlowerPopLook.BloomSeconds * k / 21f)), Is.GreaterThan(1f), "a small overshoot");
            Assert.That(FlowerPopLook.PassageDelay, Is.EqualTo(0.42f), "his 0.42 s after the last ray");
            Assert.That(FlowerPopLook.PassageSeconds, Is.EqualTo(3.2f), "his 2.1 s pass, slower since his word of 2026-12-23 from the phone");
            (float px, float _, float _) = FlowerPopLook.WavePetal(3, 0.5f);
            Assert.That(px, Is.InRange(-39f, 936f));
        }

        [Test]
        public void TheKoi_GlideUnderThePond()
        {
            for (int which = 0; which < 2; which++)
            {
                for (float t = 0f; t < 60f; t += 0.5f)
                {
                    (float x, float y, float _) = FlowerPopLook.Koi(which, t);
                    Assert.That(x, Is.InRange(100f, 800f));
                    Assert.That(y, Is.InRange(480f, 1450f));
                }
            }
        }

        [Test]
        public void TheOwnersPictures_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            var pictures = new List<(string, string)> { (OwnerPictures.FlowerPopPond, OwnerPictures.FlowerPopPondFile), (OwnerPictures.FlowerPopBubble, OwnerPictures.FlowerPopBubble + ".png") };
            foreach (string piece in new[] { "pad", "ring", "arrow", "drop", "can", "petal", "pill", "title", "track", "fill", "koi-a", "koi-b" })
            {
                pictures.Add((OwnerPictures.FlowerPopUi(piece), OwnerPictures.FlowerPopUi(piece) + ".png"));
            }

            foreach (char letter in FlowerPopData.Letters)
            {
                pictures.Add((OwnerPictures.FlowerPopFlower(letter), OwnerPictures.FlowerPopFlower(letter) + ".png"));
            }

            Assert.That(pictures.Count, Is.EqualTo(22));
            foreach ((string picture, string file) in pictures)
            {
                Assert.That(File.Exists(Path.Combine(folder, file)), Is.True, file);
                Assert.That(notices, Does.Contain("| `client/Assets/Bloomlings/Art/Decor/Resources/Decor/" + file + "` |"), file);
                Assert.That(source, Does.Contain("| `" + file + "` |"), file);
                Assert.That(AssetSlots.Has(OwnerPictures.SlotOf(picture)), Is.True, picture);
            }

            foreach (string kept in new[] { "back", "info", "chest", "royal" })
            {
                Assert.That(File.Exists(Path.Combine(folder, "flowerpop-" + kept + ".png")), Is.False, "his " + kept + " is not shipped: the game's own stands in its place");
                Assert.That(File.Exists(Path.Combine(Application.dataPath, "..", "..", "tools", "flower-pop", "source", kept + ".png")), Is.True, "kept as his source");
            }
        }
    }
}
