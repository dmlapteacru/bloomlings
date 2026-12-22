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
    /// Slingshot+'s scene of the owner's pictures (2026-12-14), engine-free: the stages take the four tables in turn; every
    /// fitted table's canvas puts its top face on the physics top's projected rectangle and its feet on the floor, cut into a
    /// top slice and two leg slices that tile it; the background covers every page with its lawn under the table and the
    /// floor line on it; the logo, about 1.5 times its first size, fits between the info button and the close, over the timer
    /// and the bar; the pictures are in
    /// the build's Decor folder with their slots and source records.
    /// </summary>
    public class SlingshotScenePicturesTests
    {
        private const float Close = 1e-3f;

        private static readonly (float Width, float Height, Insets Insets)[] Shapes =
        {
            (1080f, 1920f, new Insets(63f, 0f)),
            (1080f, 2340f, new Insets(110f, 63f)),
            (1080f, 2520f, new Insets(120f, 66f)),
            (1536f, 2048f, new Insets(48f, 32f)),
        };

        private static IEnumerable<(SlingshotRegions R, Box Safe, Box Page, float U)> Pages() =>
            Shapes.Select(s =>
            {
                Box safe = ScreenLayout.SafeArea(s.Width, s.Height, s.Insets);
                float u = DesignTokens.ScaleFor(s.Width, s.Height);
                return (SlingshotPhysicsLook.Page(safe, u), safe, new Box(0f, 0f, s.Width, s.Height), u);
            });

        [Test]
        public void TheStages_TakeTheFourTablesInTurn()
        {
            string[] expected = { "yellow", "red", "pink", "blue", "yellow", "red" };
            for (int stage = 0; stage < PhysicsItems.Stages.Count; stage++)
            {
                Assert.That(SlingshotScenePictures.TableFor(stage).Picture, Is.EqualTo(OwnerPictures.SlingshotTable(expected[stage])), "stage " + (stage + 1));
            }

            Assert.That(SlingshotScenePictures.Tables.Select(t => t.Picture).Distinct().Count(), Is.EqualTo(4));
            Assert.That(SlingshotScenePictures.StageTables.All(SlingshotScenePictures.Tables.Contains), Is.True);
        }

        [Test]
        public void EveryTableCanvas_PutsItsTopOnThePhysicsTop_AndItsFeetOnTheFloor()
        {
            float sin = (float)Math.Sin(SlingshotScenePictures.MadePitch), cos = (float)Math.Cos(SlingshotScenePictures.MadePitch);
            float back = PhysicsView.Back * sin, front = PhysicsView.Front * sin;
            float floor = (SlingshotScenePictures.MadeFloorY * cos) + (SlingshotScenePictures.LegFrontZ * sin);
            float cell = SlingshotScenePictures.CanvasCell;

            // The canvas holds the whole table: past both ends of the top, over its back edge, under the feet.
            Assert.That(SlingshotScenePictures.ColumnU(0f), Is.LessThan(-0.2f));
            Assert.That(SlingshotScenePictures.ColumnU(SlingshotScenePictures.CanvasWidth), Is.GreaterThan(PhysicsView.TableWidth + 0.2f));
            Assert.That(SlingshotScenePictures.RowV(0f), Is.EqualTo(back + 0.1f).Within(Close), "a breath over the top's back edge");
            float bottom = SlingshotScenePictures.RowV(SlingshotScenePictures.CanvasHeight);
            Assert.That(bottom, Is.LessThan(floor).And.GreaterThan(floor - 0.1f), "the feet a few px over the canvas's foot");

            // The top's rows (the projected 0.61-cell top) come before every table's legs.
            float frontRow = (SlingshotScenePictures.CanvasV - front) * cell;
            Assert.That((back - front) * cell, Is.EqualTo(2.2f * sin * cell).Within(0.5f));
            foreach (SlingshotTablePicture table in SlingshotScenePictures.Tables)
            {
                Assert.That(table.LegsTop, Is.GreaterThan(frontRow + (0.3f * cell)), table.Picture + ": its legs start under the cloth");
                Assert.That(table.LegsTop, Is.LessThan(SlingshotScenePictures.CanvasHeight - (0.8f * cell)), table.Picture + ": over its feet");
                foreach ((float from, float to) in new[] { table.LeftLeg, table.RightLeg })
                {
                    Assert.That(from, Is.GreaterThan(0f).And.LessThan(to), table.Picture);
                    Assert.That(to, Is.LessThan(PhysicsView.TableWidth), table.Picture + ": its legs under its top");
                    Assert.That(to - from, Is.InRange(0.4f, 0.9f), table.Picture + ": a leg's width");
                }

                Assert.That(table.LeftLeg.To, Is.LessThan(PhysicsView.Mid).And.LessThan(table.RightLeg.From), table.Picture);
            }
        }

        [Test]
        public void TheSlices_TileTheCanvas_AndStandWhereTheViewPutsTheTable()
        {
            var view = new VolumeViewport(32f, 1290f, 153.8f);
            Box whole = SlingshotScenePictures.TableBox(view);
            Assert.That(whole.Left, Is.EqualTo(view.X(SlingshotScenePictures.CanvasU)).Within(Close));
            Assert.That(whole.Top, Is.EqualTo(view.Y(SlingshotScenePictures.CanvasV)).Within(Close));
            Assert.That(whole.Width / SlingshotScenePictures.CanvasWidth, Is.EqualTo(view.Scale / SlingshotScenePictures.CanvasCell).Within(Close));
            foreach (SlingshotTablePicture table in SlingshotScenePictures.Tables)
            {
                Box top = SlingshotScenePictures.Source(table, SlingshotScenePictures.Slice.Top);
                Box left = SlingshotScenePictures.Source(table, SlingshotScenePictures.Slice.LeftLegs);
                Box right = SlingshotScenePictures.Source(table, SlingshotScenePictures.Slice.RightLegs);
                Assert.That((top.Left, top.Top, top.Right, top.Bottom), Is.EqualTo((0f, 0f, (float)SlingshotScenePictures.CanvasWidth, (float)table.LegsTop)));
                Assert.That((left.Top, left.Right, left.Bottom), Is.EqualTo((top.Bottom, right.Left, (float)SlingshotScenePictures.CanvasHeight)));
                Assert.That((left.Left, right.Right, right.Top, right.Bottom), Is.EqualTo((0f, (float)SlingshotScenePictures.CanvasWidth, top.Bottom, left.Bottom)));

                // The leg proxies' feet lie in their slices.
                Assert.That(SlingshotScenePictures.ColumnU(left.Right), Is.GreaterThan(table.LeftLeg.To));
                Assert.That(SlingshotScenePictures.ColumnU(right.Left), Is.LessThan(table.RightLeg.From));

                Box placed = SlingshotScenePictures.Place(table, SlingshotScenePictures.Slice.Top, view);
                Assert.That((placed.Left, placed.Top, placed.Right), Is.EqualTo((whole.Left, whole.Top, whole.Right)));
                Assert.That(placed.Bottom, Is.EqualTo(view.Y(SlingshotScenePictures.RowV(table.LegsTop))).Within(0.01f));
            }

            // A smaller stored picture is cut in its own pixels.
            Box half = SlingshotScenePictures.Scaled(new Box(0f, 100f, 592f, SlingshotScenePictures.CanvasHeight), SlingshotScenePictures.CanvasWidth / 2, SlingshotScenePictures.CanvasHeight);
            Assert.That((half.Left, half.Top, half.Right, half.Bottom), Is.EqualTo((0f, 100f, 296f, (float)SlingshotScenePictures.CanvasHeight)));
        }

        [Test]
        public void TheBackground_CoversEveryPage_WithTheTableAndTheFloorOnItsLawn()
        {
            foreach ((SlingshotRegions r, Box safe, Box page, _) in Pages())
            {
                string shape = page.ToString();
                (_, float floor) = SlingshotPhysicsLook.Project(r, PhysicsView.Mid, PhysicsView.FloorY, PhysicsView.Front);
                Box bg = SlingshotScenePictures.Backdrop(page, floor, SlingshotScenePictures.BackgroundWidth, SlingshotScenePictures.BackgroundHeight);
                Assert.That(bg.Left <= page.Left + Close && bg.Top <= page.Top + Close && bg.Right >= page.Right - Close && bg.Bottom >= page.Bottom - Close, Is.True, shape + ": no gap");
                Assert.That(bg.Width / bg.Height, Is.EqualTo(SlingshotScenePictures.BackgroundWidth / (float)SlingshotScenePictures.BackgroundHeight).Within(Close), shape + ": its aspect kept");
                Assert.That(bg.CenterX, Is.EqualTo(r.Shelves.CenterX).Within(Close), shape + ": centred on the table");

                // The floor line where things land, and the table's top, are on the open lawn in front of the fair.
                float floorShare = (floor - bg.Top) / bg.Height;
                Assert.That(floorShare, Is.InRange(SlingshotScenePictures.BackgroundLawn + 0.1f, 0.9f), shape + ": the floor on the lawn");
                (_, float topFront) = SlingshotPhysicsLook.Project(r, PhysicsView.Mid, 0f, PhysicsView.Front);
                Assert.That((topFront - bg.Top) / bg.Height, Is.GreaterThan(SlingshotScenePictures.BackgroundLawn), shape + ": the table stands on the lawn");

                // On a phone the picture covers the page's height exactly; with room to spare the lawn row goes on the floor line.
                if (Math.Abs(bg.Height - page.Height) > 1f)
                {
                    float spare = Math.Abs((bg.Top + (SlingshotScenePictures.BackgroundGround * bg.Height)) - floor);
                    Assert.That(spare < 1f || bg.Top >= page.Top - Close || bg.Bottom <= page.Bottom + Close, Is.True, shape + ": the lawn row on the floor line unless that leaves a gap");
                }
            }
        }

        [Test]
        public void TheLogo_FitsBetweenTheInfoButtonAndTheClose_OverTheTimerAndTheBar()
        {
            foreach ((SlingshotRegions r, Box safe, Box page, float u) in Pages())
            {
                string shape = page.ToString();
                Box logo = SlingshotScenePictures.LogoBox(r, u);
                Assert.That(logo.Within(safe), Is.True, shape);
                Assert.That(logo.Overlaps(r.Info) || logo.Overlaps(r.Back) || logo.Overlaps(r.Bar), Is.False, shape);
                Assert.That(logo.Width / logo.Height, Is.EqualTo(SlingshotScenePictures.LogoAspect).Within(1e-3f), shape + ": laid out to the picture's aspect");
                Assert.That(logo.CenterX, Is.EqualTo(safe.CenterX).Within(1e-3f), shape + ": centred");
                Assert.That(r.Timer.Top, Is.GreaterThan(logo.Top + (logo.Height * 0.85f)), shape + ": the timer under it, over its foot at most a little");
                Assert.That(r.Timer.CenterX, Is.EqualTo(logo.CenterX).Within(1e-3f), shape);
                if (page.Width == 1080f)
                {
                    // The old title place showed the 768 × 317 logo 140 px high, about 339 px wide: now about 1.5 times that.
                    Assert.That(logo.Width / 339f, Is.EqualTo(1.5f).Within(0.08f), shape + ": about 1.5 times its first width");
                }
            }
        }

        [Test]
        public void TheHeader_PutsInfoAtTheTopLeft_TheCloseAtTheTopRight_AndTheTimerUnderTheBar_InTheSafeArea()
        {
            foreach ((SlingshotRegions r, Box safe, Box page, float u) in Pages())
            {
                string shape = page.ToString();
                foreach (Box b in new[] { r.Info, r.Back, r.Title, r.Timer, r.Bar, r.Acorns, r.Test })
                {
                    Assert.That(b.Within(safe), Is.True, shape + " " + b);
                }

                Assert.That(r.Info.Left, Is.LessThan(safe.Left + (safe.Width * 0.1f)), shape + ": info at the left");
                Assert.That(r.Back.Right, Is.GreaterThan(safe.Right - (safe.Width * 0.1f)), shape + ": the close at the right");
                Assert.That(r.Info.Top, Is.EqualTo(r.Back.Top).Within(1e-3f), shape + ": one row");
                Assert.That(r.Info.Width, Is.EqualTo(r.Back.Width).Within(1e-3f), shape + ": one size");
                Assert.That(r.Timer.Overlaps(r.Info) || r.Timer.Overlaps(r.Back) || r.Timer.Overlaps(r.Bar), Is.False, shape + ": the timer clear of the buttons and the bar");
                Assert.That(r.Timer.Top, Is.GreaterThanOrEqualTo(r.Bar.Bottom), shape + ": the timer under the bar (since 2026-12-16: the bar's stage plaque over it)");
                Assert.That(r.Bar.Top - (ProgressBarLook.PlaqueRise * r.Bar.Height), Is.GreaterThanOrEqualTo(r.Title.Bottom - (r.Title.Height * SlingshotPhysicsLook.TimerOverLogo) - 1e-3f), shape + ": the plaque at most a little over the logo's foot");
                Assert.That(r.Test.Top, Is.GreaterThanOrEqualTo(r.Bar.Bottom), shape + ": the test button under the bar");
                Assert.That(r.Timer.Overlaps(r.Test), Is.False, shape + ": the timer clear of the test button");
                Assert.That(r.Bar.Height, Is.EqualTo(SlingshotPhysicsLook.BarHeight * u).Within(1e-3f), shape + ": the bar's height");
                Assert.That(r.Bar.Width, Is.GreaterThan(safe.Width * 0.85f), shape + ": the bar across the page");

                SlingshotProgressParts parts = SlingshotPhysicsLook.Progress(r.Bar);
                Assert.That(parts.Chest.Within(r.Bar), Is.True, shape + ": the chest inside the bar's box");
                Assert.That(parts.Chest.Right, Is.EqualTo(r.Bar.Right).Within(1e-3f), shape + ": at its right end");
                Assert.That(parts.Channel.Left, Is.EqualTo(r.Bar.Left).Within(1e-3f), shape);
                Assert.That(parts.X(0f), Is.EqualTo(parts.Well.Left).Within(1e-3f), shape + ": places start at the well");
                Assert.That(parts.X(1f), Is.EqualTo(parts.Chest.CenterX).Within(1e-3f), shape + ": and end on the chest");
                Assert.That(parts.Checkpoint, Is.LessThan(parts.Chest.Height), shape + ": a booster smaller than the chest");
                float step = parts.X(0.25f) - parts.X(0f);
                Assert.That(step, Is.GreaterThan(parts.Checkpoint * 1.5f), shape + ": three boosters spaced apart");
            }
        }

        [Test]
        public void ThePictures_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            var files = new List<(string Picture, string File)>
            {
                (OwnerPictures.SlingshotBackground, OwnerPictures.SlingshotBackgroundFile),
                (OwnerPictures.SlingshotLogo, OwnerPictures.SlingshotLogo + ".png"),
                (OwnerPictures.TwigSlingFrame(0), OwnerPictures.TwigSlingFrame(0) + ".png"),
                (OwnerPictures.SlingshotAcornSack, OwnerPictures.SlingshotAcornSack + ".png"),
            };
            files.AddRange(SlingshotScenePictures.Tables.Select(t => (t.Picture, t.Picture + ".png")));
            foreach ((string picture, string file) in files)
            {
                Assert.That(File.Exists(Path.Combine(folder, file)), Is.True, file);
                Assert.That(notices, Does.Contain("| `client/Assets/Bloomlings/Art/Decor/Resources/Decor/" + file + "` |"), file);
                Assert.That(source, Does.Contain("`" + file + "`"), file);
                Assert.That(AssetSlots.Has(OwnerPictures.SlotOf(picture)), Is.True, picture);
            }

            Assert.That(OwnerPictures.SlotOf(OwnerPictures.SlingshotBackground), Is.EqualTo("ui.minigame.ground"));
            Assert.That(OwnerPictures.SlotOf(OwnerPictures.SlingshotLogo), Is.EqualTo("ui.minigame.logo"));
            Assert.That(OwnerPictures.SlotOf(OwnerPictures.SlingshotAcornSack), Is.EqualTo("ui.minigame.acorns"));
            Assert.That(OwnerPictures.SlotOf(SlingshotScenePictures.Yellow.Picture), Is.EqualTo("ui.minigame.table"));

            // The owner's video of Twig shooting his slingshot (2026-12-16): its frames on the template's canvas at half size, every
            // one there and of one size, none past the last, and its numbers beside them (prepare_twig_frames.py).
            TwigSlingAnimation? twig = TwigSlingAnimation.Parse(File.ReadAllText(Path.Combine(folder, OwnerPictures.TwigSlingData)));
            Assert.That(twig, Is.Not.Null, "twig-sling.json parses");
            Assert.That(twig!.Still, Is.False, "the owner's frames, no longer the still");
            Assert.That((twig.Frames, twig.Fps, twig.ReleaseFrame), Is.EqualTo((74, 60f, 40)), "the video's frames but 1-6 and 7 back to rest, 60 a second (2026-12-22: the shot answers at once), the release at 40");
            Assert.That(twig.ReleaseSeconds, Is.LessThan(0.35f), "the acorn leaves within a third of a second of the tap (and strikes a fifth of a second later)");
            Assert.That(twig.ReleaseSeconds, Is.LessThan(twig.Seconds), "the follow-through after the release");
            for (int i = 0; i < twig.Frames; i++)
            {
                string frame = Path.Combine(folder, OwnerPictures.TwigSlingFrame(i) + ".png");
                Assert.That(File.Exists(frame), Is.True, OwnerPictures.TwigSlingFrame(i));
                Assert.That(PngSize(frame), Is.EqualTo(((int)TwigSlingAnimation.CanvasWidth / 2, (int)TwigSlingAnimation.CanvasHeight / 2)), OwnerPictures.TwigSlingFrame(i) + ": the canvas at half size");
            }

            Assert.That(File.Exists(Path.Combine(folder, OwnerPictures.TwigSlingFrame(twig.Frames) + ".png")), Is.False, "no frame past the last");
            Assert.That(notices, Does.Contain("twig-sling.73.png"), "the frames' record names the last one");
        }

        /// <summary>A PNG's width and height from its header (IHDR, big-endian at bytes 16 and 20).</summary>
        private static (int Width, int Height) PngSize(string path)
        {
            byte[] head = new byte[24];
            using (FileStream file = File.OpenRead(path))
            {
                Assert.That(file.Read(head, 0, head.Length), Is.EqualTo(head.Length), path);
            }

            int Read(int at) => (head[at] << 24) | (head[at + 1] << 16) | (head[at + 2] << 8) | head[at + 3];
            return (Read(16), Read(20));
        }
    }
}
