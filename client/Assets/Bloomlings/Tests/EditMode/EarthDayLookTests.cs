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
    /// <summary>
    /// Earth Day's page (the owner's park of 2026-12-20 and his Preview.html): his scene and steps, the appearance of a step's
    /// objects, the park's light and the wet pond fading in, the litter's tap ellipse and removal, the hint ring, the water's loop,
    /// the sketch and the magnifier, the event's week, the hands' places and the pictures with their slots and records.
    /// </summary>
    public class EarthDayLookTests
    {
        private static IEnumerable<(MakeoverRegions R, Box Screen, Box Safe)> Pages()
        {
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1080f, 2520f, 120f, 70f), (1536f, 2048f, 48f, 32f) })
            {
                var screen = new Box(0f, 0f, w, h);
                var safe = new Box(0f, top, w, h - bottom);
                yield return (MakeoverLook.Page(screen, safe, DesignTokens.ScaleFor(w, h), EarthDayScene.Width, EarthDayScene.Height), screen, safe);
            }
        }

        private static MakeoverLayer Layer(string id) => EarthDayLook.Layer(id) ?? throw new InvalidOperationException(id);

        [Test]
        public void TheScene_IsTheOwners_EveryStepBringingSomething()
        {
            Assert.That(EarthDayScene.Width == 887f && EarthDayScene.Height == 1774f, Is.True, "the owner's 887 x 1774");
            Assert.That(EarthDayScene.StepMs.Length, Is.EqualTo(EarthDayPlan.LastStep + 1), "a length for every step");
            Assert.That(EarthDayScene.Layers.Take(3).All(l => l.Group == EarthDayLook.ParkGroup), Is.True, "the park's three lights under everything");
            for (int step = 2; step <= EarthDayPlan.LastStep; step++)
            {
                Assert.That(EarthDayScene.Layers.Any(l => l.Step == step), Is.True, "every step brings something: " + step);
            }

            foreach (string id in EarthDayScene.Cleanup)
            {
                MakeoverLayer item = Layer(id);
                Assert.That(item.Step == 0 && item.Until == EarthDayPlan.CleanupStep && item.Group == id, Is.True, id + ": on the start, gone with step 1");
                Assert.That(EarthDayScene.Layers.Any(l => l.Group == id && l.Shadow), Is.True, id + ": with its shadow");
            }

            Assert.That(Layer("old_wood").Until, Is.EqualTo(EarthDayLook.FenceStep), "the old fence until the new one");
            Assert.That(Layer("lotus_bud").Until, Is.EqualTo(EarthDayLook.LotusStep), "the bud until the lotus");
            Assert.That(Layer("pool_dry").Until == 4 && Layer(EarthDayScene.WaterLayer).Step == 4, Is.True, "the water on step 4");
        }

        [Test]
        public void AStepsObjects_GrowFromTheirPivots_AfterTheirDelays()
        {
            MakeoverLayer bench = Layer("bench");
            Assert.That(EarthDayLook.Appear(bench, 0f).Alpha, Is.EqualTo(0f));
            EarthDayPose mid = EarthDayLook.Appear(bench, 0.25f);
            float t = 0.5f, a = 1f - ((1f - t) * (1f - t) * (1f - t));
            Assert.That(mid.Alpha, Is.EqualTo(1f).Within(1e-5f), "fully in after a third");
            Assert.That(mid.ScaleX, Is.EqualTo(a + 0.09f).Within(1e-4f), "a + 0.09 sin²(πt)");
            Assert.That(mid.ScaleY, Is.EqualTo(mid.ScaleX));
            Assert.That(EarthDayLook.Appear(bench, 0.05f).Alpha, Is.EqualTo(0.3f).Within(1e-4f), "3t");
            Assert.That(EarthDayLook.Appear(bench, 0.6f).Still, Is.True);

            MakeoverLayer board = Layer("board_3"), rail = Layer("rail_1");
            Assert.That(EarthDayLook.Appear(board, 0.43f).Alpha, Is.EqualTo(0f), "a board waits its 440 ms");
            EarthDayPose drop = EarthDayLook.Appear(board, 0.44f + (0.36f * 0.5f));
            Assert.That(drop.ScaleX == 1f && drop.ScaleY < 1.2f && drop.Up > 0f && drop.Up < EarthDayLook.BoardDrop, Is.True, "a board down its height, falling into place");
            EarthDayPose stretch = EarthDayLook.Appear(rail, 0.09f + 0.1f);
            Assert.That(stretch.ScaleY == 1f && stretch.ScaleX < 1f && stretch.Up == 0f, Is.True, "a rail along it");

            MakeoverLayer day = Layer("day"), pond = Layer(EarthDayScene.WaterLayer);
            Assert.That(EarthDayLook.Appear(day, 0.25f).CrossFade && Math.Abs(EarthDayLook.Appear(day, 0.25f).Alpha - 0.5f) < 1e-4f, Is.True, "the day fading in over its 0.5 s");
            Assert.That(EarthDayLook.Replaced(day)!.Id, Is.EqualTo("morning"));
            Assert.That(EarthDayLook.Replaced(pond)!.Id, Is.EqualTo("pool_dry"));
            Assert.That(EarthDayLook.Replaced(bench), Is.Null);
            Assert.That(EarthDayLook.Bud(0f) == 1f && EarthDayLook.Bud(EarthDayLook.BudSeconds) == 0f, Is.True, "the bud gone in 390 ms");
        }

        [Test]
        public void AStepsLength_IsTheOwnersOrItsLastObjects()
        {
            Assert.That(EarthDayLook.Seconds(2), Is.EqualTo(Math.Max(1.1f, 0.61f + 0.36f)).Within(1e-4f), "the fence's 1.1 s");
            Assert.That(EarthDayLook.Seconds(19), Is.EqualTo(0.96f).Within(1e-4f), "the lotus's");
            Assert.That(EarthDayLook.Seconds(1), Is.GreaterThanOrEqualTo(EarthDayLook.RemovalSeconds), "the last item's removal");
            for (int step = 2; step <= EarthDayPlan.LastStep; step++)
            {
                foreach (MakeoverLayer l in EarthDayScene.Layers.Where(l => l.Step == step))
                {
                    Assert.That(EarthDayLook.Appear(l, EarthDayLook.Seconds(step)).Alpha, Is.EqualTo(1f), l.Id + " in before its step ends");
                }
            }
        }

        [Test]
        public void ATapOnTheLitter_TakesTheNearestItemInItsEllipse_ThenItLiftsAway()
        {
            Func<string, bool> all = id => true;
            foreach (string id in EarthDayScene.Cleanup)
            {
                (float x, float y) = EarthDayLook.ItemCentre(id);
                Assert.That(EarthDayLook.HitItem(x, y, all), Is.EqualTo(id), id + " at its middle");
            }

            MakeoverLayer cup = Layer(EarthDayScene.Cleanup[0]);
            (float cx, float cy) = EarthDayLook.ItemCentre(cup.Id);
            float rx = Math.Max(EarthDayLook.HitRadiusX, cup.W * EarthDayLook.HitShareX);
            Assert.That(EarthDayLook.HitItem(cx + (rx * 0.9f), cy, id => id == cup.Id), Is.EqualTo(cup.Id), "inside the ellipse");
            Assert.That(EarthDayLook.HitItem(cx + (rx * 1.1f), cy, id => id == cup.Id), Is.Null, "outside it");
            Assert.That(EarthDayLook.HitItem(cx, cy, id => id != cup.Id), Is.Not.EqualTo(cup.Id), "a cleared item takes no tap");
            Assert.That(EarthDayLook.HitItem(EarthDayScene.Width / 2f, 10f, all), Is.Null, "the sky");

            var start = EarthDayLook.Removal(0f, false)!.Value;
            Assert.That(start.Alpha == 1f && start.Up == 0f && start.Scale == 1f, Is.True);
            var half = EarthDayLook.Removal(EarthDayLook.RemovalSeconds / 2f, false)!.Value;
            Assert.That(half.Alpha, Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(half.Up, Is.EqualTo(78f * 0.25f).Within(1e-3f), "78 u²");
            Assert.That(half.Scale, Is.EqualTo(1f - (0.85f * 0.5f)).Within(1e-4f));
            Assert.That(EarthDayLook.Removal(EarthDayLook.RemovalSeconds / 2f, true)!.Value.Up, Is.EqualTo(0f), "a shadow stays on the ground");
            Assert.That(EarthDayLook.Removal(EarthDayLook.RemovalSeconds, false), Is.Null, "gone");

            (float hx, float hy) = EarthDayLook.HandAt(cup.Id);
            Assert.That(hx == cx && hy < cup.Y, Is.True, "the hand just over its item");
        }

        [Test]
        public void TheCleanupHand_StartsOnThePath_AndGoesOnToARemainingPiece()
        {
            var remaining = EarthDayPlan.CleanupItems.ToList();
            Assert.That(EarthDayLook.CleanupHand(remaining), Is.EqualTo("clean_seven"), "the curled leaf on the path");
            var seen = new HashSet<string>();
            while (remaining.Count > 0)
            {
                string? hand = EarthDayLook.CleanupHand(remaining);
                Assert.That(hand != null && remaining.Contains(hand) && seen.Add(hand), Is.True);
                remaining.Remove(hand!);
            }

            Assert.That(EarthDayLook.CleanupHand(remaining), Is.Null);
        }

        [Test]
        public void TheHintRing_BreathesAfterAQuietMoment()
        {
            Assert.That(EarthDayLook.Hint(0f), Is.EqualTo(-1f));
            Assert.That(EarthDayLook.Hint(EarthDayLook.HintAfter - 0.01f), Is.EqualTo(-1f));
            Assert.That(EarthDayLook.Hint(EarthDayLook.HintAfter + 0.625f), Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(EarthDayLook.Hint(EarthDayLook.HintAfter + EarthDayLook.HintSeconds + 0.1f), Is.EqualTo(-1f), "a pause between two");
            Assert.That(EarthDayLook.Hint(EarthDayLook.HintAfter + EarthDayLook.HintEvery + 0.1f), Is.GreaterThanOrEqualTo(0f), "again");
            (float radius, float alpha) = EarthDayLook.HintRing(0.5f);
            Assert.That(radius, Is.EqualTo(69f + (5f * (float)Math.Sin(4.5))).Within(1e-3f));
            Assert.That(alpha, Is.EqualTo(1f).Within(1e-5f));
            Assert.That(EarthDayLook.HintRing(0f).Alpha, Is.EqualTo(0f).Within(1e-5f));
        }

        [Test]
        public void TheWater_LoopsItsFramesInSixSeconds_CrossFaded_OverTheWetPond()
        {
            Assert.That(EarthDayLook.Water(0d), Is.EqualTo((0, 1, 0f)));
            (int first, int second, float mix) = EarthDayLook.Water(3d);
            Assert.That(first == 48 && second == 49 && mix < 1e-4f, Is.True, "half way at 3 s");
            (first, second, mix) = EarthDayLook.Water(6d - (EarthDayScene.WaterSeconds / EarthDayScene.WaterFrames / 2d));
            Assert.That(first == 95 && second == 0 && Math.Abs(mix - 0.5f) < 1e-3f, Is.True, "the last frame fading into the first");
            Assert.That(EarthDayLook.Water(6.5d), Is.EqualTo(EarthDayLook.Water(0.5d)), "a loop");
            Assert.That(EarthDayLook.Water(-0.5d).First, Is.EqualTo(EarthDayLook.Water(5.5d).First));
            Assert.That(EarthDayLook.WaterName(0), Is.EqualTo("earthday-water-001"));
            Assert.That(EarthDayLook.WaterName(95), Is.EqualTo("earthday-water-096"));
            Assert.That(ReferenceEquals(EarthDayLook.WaterName(7), EarthDayLook.WaterName(7)), Is.True, "made once");

            MakeoverLayer pond = Layer(EarthDayScene.WaterLayer);
            Box water = EarthDayLook.WaterBox(pond);
            Assert.That(water.Left, Is.EqualTo(pond.X + (218f * pond.W / 1678f)).Within(1e-3f));
            Assert.That(water.Top, Is.EqualTo(pond.Y + (302f * pond.H / 839f)).Within(1e-3f));
            Assert.That(water.Width, Is.EqualTo(1280f * pond.W / 1678f).Within(1e-3f));
            Assert.That(water.Height, Is.EqualTo(420f * pond.H / 839f).Within(1e-3f));
            Assert.That(water.Right <= pond.X + pond.W && water.Bottom <= pond.Y + pond.H, Is.True, "inside the pond");
            Box mirrored = EarthDayLook.WaterBox(pond with { Flip = !pond.Flip });
            Assert.That(mirrored.Right - pond.X, Is.EqualTo(pond.X + pond.W - water.Left).Within(1e-3f), "a flipped pond: the crop mirrored in its box");
            Assert.That(mirrored.Top == water.Top && Math.Abs(mirrored.Width - water.Width) < 1e-3f, Is.True);

            string frames = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "playtest", "herovideo"));
            if (Directory.Exists(frames))
            {
                for (int i = 0; i < EarthDayScene.WaterFrames; i++)
                {
                    Assert.That(File.Exists(Path.Combine(frames, EarthDayLook.WaterName(i) + ".webp")), Is.True, EarthDayLook.WaterName(i));
                }
            }
        }

        [Test]
        public void TheSketch_FadesInAndOut_OverTheScene_AndTheMagnifierStandsBesideInfo()
        {
            Assert.That(EarthDayLook.SketchAlpha(0f, -1f), Is.EqualTo(0f));
            Assert.That(EarthDayLook.SketchAlpha(0.15f, -1f), Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(EarthDayLook.SketchAlpha(1f, -1f), Is.EqualTo(1f));
            Assert.That(EarthDayLook.SketchAlpha(5f, 0.15f), Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(EarthDayLook.SketchAlpha(5f, 0.3f), Is.EqualTo(0f));
            foreach ((MakeoverRegions r, Box screen, Box safe) in Pages())
            {
                Box magnifier = EarthDayLook.Magnifier(r);
                Assert.That(EarthDayLook.SketchBox(r), Is.EqualTo(r.Scene), "the sketch aligned with the scene");
                Assert.That(magnifier.Width == r.Info.Width && magnifier.Left > r.Info.Right && magnifier.Right < r.Logo.Left + (r.Logo.Width * 0.25f), Is.True, "beside info");
                Assert.That(magnifier.Within(safe), Is.True, "in the safe area");
                Assert.That(EarthDayLook.SketchCaption(r).Within(safe), Is.True);
            }
        }

        [Test]
        public void TheEvent_RunsTheEarthDayWeek()
        {
            Assert.That(EarthDayLook.EndsAt(new DateTime(2027, 4, 20, 12, 0, 0)), Is.EqualTo(new DateTime(2027, 4, 24)), "the week's end while it runs");
            Assert.That(EarthDayLook.EndsAt(new DateTime(2027, 4, 24, 0, 0, 1)), Is.GreaterThan(new DateTime(2027, 4, 24, 0, 0, 1)), "never in the past");
            Assert.That(EarthDayLook.EndsAt(new DateTime(2026, 12, 21, 9, 0, 0)), Is.GreaterThan(new DateTime(2026, 12, 21, 9, 0, 0)));
        }

        [Test]
        public void TheHands_StandOnTheirPieces_InTheScene()
        {
            for (int step = 2; step <= EarthDayPlan.LastStep; step++)
            {
                (float x, float y) = EarthDayLook.Anchor(step);
                Assert.That(x >= 0f && x <= EarthDayScene.Width && y >= 0f && y <= EarthDayScene.Height, Is.True, "step " + step + " in the scene");
            }

            Assert.That(EarthDayLook.Anchor(3), Is.EqualTo(EarthDayLook.LawnAnchor), "the lawn's on the grass");
            (float bx, float by) = EarthDayLook.Anchor(5);
            MakeoverLayer bench = Layer("bench");
            Assert.That(bx > bench.X && bx < bench.X + bench.W && by > bench.Y && by < bench.Y + bench.H, Is.True, "the bench's on the bench");
            foreach ((MakeoverRegions r, Box screen, Box safe) in Pages())
            {
                var markers = MakeoverLook.Markers(r, new[] { 5, 6, 7, 10, 15 }, EarthDayLook.Anchor);
                for (int i = 0; i < markers.Count; i++)
                {
                    for (int j = i + 1; j < markers.Count; j++)
                    {
                        Box a = markers[i].Touch, b = markers[j].Touch;
                        Assert.That(a.Right <= b.Left || b.Right <= a.Left || a.Bottom <= b.Top || b.Bottom <= a.Top, Is.True, "hands apart");
                    }
                }
            }
        }

        [Test]
        public void TheOwnersPictures_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            var pictures = EarthDayScene.Layers.Select(l => l.Picture)
                .Concat(new[] { OwnerPictures.EarthDayBubble, OwnerPictures.EarthDayShovel, OwnerPictures.EarthDayZoom, OwnerPictures.EarthDaySketch })
                .Concat(new[] { OwnerPictures.EarthDayFinaleStill, OwnerPictures.EarthDayFinaleBlur })
                .Concat(EarthDayPlan.ChestNames.SelectMany(name => new[] { OwnerPictures.EarthDayChest(name, false), OwnerPictures.EarthDayChest(name, true) }))
                .Distinct()
                .ToList();
            foreach (string picture in pictures)
            {
                string file = OwnerPictures.EarthDayFile(picture);
                file += file.EndsWith(".jpg", StringComparison.Ordinal) ? string.Empty : ".png";
                Assert.That(File.Exists(Path.Combine(folder, file)), Is.True, file);
                Assert.That(notices, Does.Contain("client/Assets/Bloomlings/Art/Decor/Resources/Decor/" + file), file);
                Assert.That(source, Does.Contain("`" + file + "`"), file);
                Assert.That(AssetSlots.Has(OwnerPictures.SlotOf(picture)), Is.True, picture);
                Assert.That(OwnerPictures.SlotOf(picture), Does.StartWith(picture == OwnerPictures.EarthDayBubble ? "ui.home.bubble.earthday" : "ui.minigame.earthday."), picture);
            }

            Assert.That(OwnerPictures.SlotOf("earthday-shadow-bench"), Is.EqualTo("ui.minigame.earthday.shadow"));
            Assert.That(OwnerPictures.SlotOf(OwnerPictures.EarthDayChest("earth", true)), Is.EqualTo("ui.minigame.earthday.chest"));
        }
    }
}
