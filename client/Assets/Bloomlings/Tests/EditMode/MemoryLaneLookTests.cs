using System;
using System.IO;
using System.Linq;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>The profile's plaques, their pages, the photo card, its flight and the guide's steps (<see cref="MemoryLaneLook"/>) on phones and tablets.</summary>
    public sealed class MemoryLaneLookTests
    {
        /// <summary>Tall and short phones with a notch, a tablet, a small old phone.</summary>
        private static readonly (float Width, float Height, Insets Insets)[] Screens =
        {
            (1080f, 2340f, new Insets(110f, 63f)), (1080f, 1920f, new Insets(60f, 0f)), (1440f, 3200f, new Insets(140f, 80f)), (1080f, 2520f, new Insets(120f, 70f)),
            (1536f, 2048f, new Insets(48f, 40f)), (720f, 1280f, new Insets(40f, 0f)),
        };

        private static Box Safe((float Width, float Height, Insets Insets) s) => ScreenLayout.SafeArea(s.Width, s.Height, s.Insets);

        private static ProfilePageRegions Page((float Width, float Height, Insets Insets) s) => ProfilePageLook.Page(s.Width, s.Height, s.Insets);

        [Test]
        public void BothPlaques_StandUnderThePlayersCard_WithEverythingInside([Values(0, 1, 2, 3, 4, 5)] int screen, [Values(false, true)] bool goals)
        {
            var s = Screens[screen];
            ProfilePageRegions r = Page(s);
            (PlaqueRegions awards, PlaqueRegions lane) = MemoryLaneLook.Plaques(r, 0.10f, 0.03f);
            Box safe = Safe(s);
            Assert.That(r.Card.Top, Is.GreaterThan(r.Header.Row.Top));
            Assert.That(awards.Slab.Top, Is.GreaterThan(r.Card.Bottom));
            Assert.That(lane.Slab.Top, Is.GreaterThan(awards.Slab.Bottom));
            Assert.That(lane.Slab.Bottom, Is.LessThanOrEqualTo(safe.Bottom));
            foreach (PlaqueRegions p in new[] { awards, lane })
            {
                Assert.That(p.Icon.Right, Is.LessThan(p.Title.Left));
                Assert.That(p.Title.Right, Is.LessThan(p.Count.Left));
                Assert.That(p.Title.Width, Is.GreaterThan(p.Unit * 0.35f), "room for the title");
                Assert.That(p.Count.Right, Is.LessThan(p.Arrow.Left));
                Assert.That(Inside(p.Arrow, p.Slab) && Inside(p.Well, p.Slab) && Inside(p.Icon, p.Slab));
                Assert.That(p.Well.Top, Is.GreaterThan(p.Arrow.Bottom));
            }

            float line = MemoryLaneLook.GoalsLine(awards).Bottom;
            for (int i = 0; i < 3; i++)
            {
                MedalPlace place = MemoryLaneLook.Medal(awards, i, goals);
                Assert.That(Inside(place.Art, awards.Well) && Inside(place.Name, awards.Well) && Inside(place.Pill, awards.Well), "medal " + i);
                Assert.That(place.Art.Bottom <= place.Name.Top + 0.5f && place.Name.Bottom <= place.Pill.Bottom);
                Assert.That(awards.Well.Bottom - place.Pill.Bottom, Is.GreaterThan(awards.Unit * 0.012f), "the pill clear of the well's edge");
                if (goals)
                {
                    Assert.That(place.Art.Top, Is.GreaterThanOrEqualTo(line - 1f), "under the line");
                }

                Assert.That(Inside(MemoryLaneLook.PlaquePhoto(lane, i).Paper, lane.Well), "photo " + i);
            }
        }

        [Test]
        public void TheSeenMedals_GiveWay_OneAfterAnother_NeverAllAtOnce()
        {
            for (float t = 0f; t < 2f; t += 0.02f)
            {
                var places = Enumerable.Range(0, 3).Select(i => MemoryLaneLook.Swap(t, i)).ToArray();
                Assert.That(places.Max(p => p.Scale), Is.GreaterThan(0.4f), "at " + t);
            }

            Assert.That(Enumerable.Range(0, 3).All(i => MemoryLaneLook.Swap(0f, i) == (false, 1f)));
            Assert.That(Enumerable.Range(0, 3).All(i => MemoryLaneLook.Swap(MemoryLaneLook.SwapAt + MemoryLaneLook.SwapSeconds, i) == (true, 1f)));
        }

        [Test]
        public void TheAchievementsPage_ScrollsItsLastRowClearOfTheNote([Values(0, 1, 2, 3, 4, 5)] int screen)
        {
            var s = Screens[screen];
            AwardsPageRegions r = MemoryLaneLook.Awards(s.Width, s.Height, s.Insets);
            Assert.That(r.Strip.Top, Is.GreaterThan(r.Header.Row.CenterY));
            Assert.That(Inside(r.Bar, r.Strip) && Inside(r.Count, r.Strip) && r.Count.Right <= r.Bar.Left + (r.W * 0.02f));
            Assert.That(r.Tile(0, 0f).Top, Is.GreaterThan(r.Strip.Bottom));
            Assert.That(r.List.Top, Is.InRange(r.Strip.Top, r.Strip.Bottom), "a scrolled card goes under the slab, not cut off below it");
            Assert.That(r.Tile(2, 0f).Right, Is.EqualTo(r.Strip.Right).Within(1f));
            Assert.That(Inside(r.Note, Safe(s)));
            const int count = 27;
            Assert.That(r.Tile(count - 1, r.MaxScroll(count)).Bottom, Is.LessThan(r.Note.Top));
            Assert.That(Inside(ProfilePageLook.TilePill(r.Tile(0, 0f)), r.Tile(0, 0f)));
        }

        [Test]
        public void AMemorysCard_HoldsItsPhoto_ItsName_AndView([Values(0, 1, 2, 3, 4, 5)] int screen, [Values(0, 1)] int index)
        {
            ProfilePageRegions r = Page(Screens[screen]);
            MemoryCardRegions c = MemoryLaneLook.Card(r, index, 0f);
            Assert.That(Inside(c.Photo.Paper, c.Card) && Inside(c.View, c.Card) && Inside(c.Name, c.Card));
            Assert.That(c.Photo.Paper.Right, Is.LessThan(c.Name.Left + (r.W * 0.02f)));
            Assert.That(c.Card.Right - c.Name.Right, Is.GreaterThan(r.W * 0.03f), "the name clear of the card's edge");
            Assert.That(MemoryLaneLook.NameTop(c, r.W, 2), Is.GreaterThan(c.Card.Top + (r.W * 0.03f)), "two lines fit over View");
            Assert.That(MemoryLaneLook.NameTop(c, r.W, 2) + (r.W * ((2f * MemoryLaneLook.NameShare) + MemoryLaneLook.DayShare)), Is.LessThan(c.View.Top));
            Assert.That(MemoryLaneLook.Card(r, index + 1, 0f).Card.Top, Is.GreaterThan(c.Card.Bottom));
            Assert.That(MemoryLaneLook.Card(r, 6, MemoryLaneLook.MaxScroll(r, 7)).Card.Bottom, Is.LessThanOrEqualTo(r.Safe.Bottom), "the last card scrolls into view");
        }

        [Test]
        public void ThePhotoCard_ShowsTheWholePicture_InTheSafeArea([Values(0, 1, 2, 3, 4, 5)] int screen)
        {
            var s = Screens[screen];
            PhotoCardRegions r = MemoryLaneLook.Photo(s.Width, s.Height, s.Insets);
            Box safe = Safe(s);
            Assert.That(Inside(r.Card, safe) && r.Close.Top >= safe.Top - 1f && r.Close.Right <= safe.Right + 1f, "the card and its close");
            Assert.That(r.Close.CenterX, Is.GreaterThan(r.Card.CenterX), "the close at the top right");
            Assert.That(r.Close.CenterY, Is.LessThan(r.Picture.Top + (r.Card.Width * 0.1f)));
            Assert.That(r.Picture.Height / r.Picture.Width, Is.EqualTo(MemoryLaneLook.PhotoAspect).Within(0.01f), "no cut and no stretch");
            Assert.That(Inside(r.Name, r.Card) && Inside(r.Day, r.Card) && Inside(r.Stamp, r.Card));
            Assert.That(r.Name.Top, Is.GreaterThan(r.Picture.Bottom));
            Assert.That(r.Stamp.Top, Is.GreaterThan(r.Picture.Bottom), "the stamp wholly on the foot");
            Assert.That(r.Stamp.Left, Is.GreaterThan(r.Name.Right));
        }

        [Test]
        public void ThePhoto_GrowsFromItsCardIntoTheOpenOne_WithoutAJump()
        {
            var s = Screens[0];
            PhotoCardRegions to = MemoryLaneLook.Photo(s.Width, s.Height, s.Insets);
            foreach (MemoryDef def in MemoryCatalog.All)
            {
                PhotoPlace from = MemoryLaneLook.Card(Page(s), 0, 0f).Photo;
                PhotoShape small = MemoryLaneLook.SmallPhoto(from, def), first = MemoryLaneLook.Growing(from, to, def, 0f), last = MemoryLaneLook.Growing(from, to, def, 1f);
                Assert.That(first.Paper, Is.EqualTo(small.Paper));
                Assert.That(first.Part, Is.EqualTo(def.SmallPart));
                Assert.That(last.Picture, Is.EqualTo(to.Picture));
                Assert.That(last.Part, Is.EqualTo(new Box(0f, 0f, 1f, 1f)));
                Assert.That(last.Turn, Is.EqualTo(0f));
                Box before = first.Paper;
                for (int i = 1; i <= 40; i++)
                {
                    PhotoShape shape = MemoryLaneLook.Growing(from, to, def, i / 40f);
                    Assert.That(Math.Abs(shape.Paper.Width - before.Width), Is.LessThan(s.Width * 0.03f), "a step, not a jump");
                    float stretch = (shape.Picture.Height / shape.Picture.Width) / (shape.Part.Height * MemoryLaneLook.PhotoAspect / shape.Part.Width);
                    Assert.That(stretch, Is.EqualTo(1f).Within(0.005f), def.Id + ": the picture keeps its proportions at " + i);
                    before = shape.Paper;
                }

                Assert.That(small.Picture.Height / small.Picture.Width, Is.EqualTo(MemoryLaneLook.SmallAspect).Within(0.002f));
            }

            Assert.That(MemoryLaneLook.Opened(0f, -1f), Is.EqualTo(0f));
            Assert.That(MemoryLaneLook.Opened(MemoryLaneLook.OpenSeconds, -1f), Is.EqualTo(1f));
            Assert.That(MemoryLaneLook.Opened(5f, MemoryLaneLook.CloseSeconds), Is.EqualTo(0f));
        }

        [Test]
        public void TheFlight_EndsInTheAvatar_AndNeverStandsStill([Values(0, 1, 4)] int screen)
        {
            var s = Screens[screen];
            float w = Safe(s).Width;
            Box avatar = Box.FromCenter(w * 0.12f, s.Insets.Top + (w * 0.12f), w * 0.17f, w * 0.17f);
            MemoryFlightPose start = MemoryLaneLook.Flight(0f, s.Width, s.Height, w, avatar);
            Assert.That(start.Wide, Is.EqualTo(s.Width));
            Assert.That(start.Paper, Is.EqualTo(0f));
            Assert.That(start.Home, Is.EqualTo(0f));
            MemoryFlightPose end = MemoryLaneLook.Flight(MemoryLaneLook.LandAt, s.Width, s.Height, w, avatar);
            Assert.That(end.X, Is.EqualTo(avatar.CenterX).Within(1f));
            Assert.That(end.Y, Is.EqualTo(avatar.CenterY).Within(1f));
            Assert.That(end.Alpha, Is.EqualTo(0f).Within(0.001f));
            Assert.That(MemoryLaneLook.Flight(MemoryLaneLook.FlightSeconds, s.Width, s.Height, w, avatar).Veil, Is.EqualTo(0f), "Home is bright again");
            MemoryFlightPose before = start;
            for (float t = 1f / 30f; t < MemoryLaneLook.LandAt; t += 1f / 30f)
            {
                MemoryFlightPose pose = MemoryLaneLook.Flight(t, s.Width, s.Height, w, avatar);
                float moved = Math.Abs(pose.X - before.X) + Math.Abs(pose.Y - before.Y) + Math.Abs(pose.Turn - before.Turn) + Math.Abs(pose.Wide - before.Wide);
                Assert.That(moved, Is.GreaterThan(0.001f), "still at " + t);
                Assert.That(moved, Is.LessThan(s.Height * 0.2f), "a jump at " + t);
                before = pose;
            }

            // A tap sends it off early from where it hangs: no jump, no turn.
            foreach (float tap in new[] { MemoryLaneLook.ShrunkAt, 0.9f, 1.5f })
            {
                MemoryFlightPose hung = MemoryLaneLook.Flight(tap, s.Width, s.Height, w, avatar), off = MemoryLaneLook.Flight(MemoryLaneLook.FlyAt, s.Width, s.Height, w, avatar, 1f, MemoryLaneLook.Drift(tap));
                Assert.That(Math.Abs(off.X - hung.X) + Math.Abs(off.Y - hung.Y) + Math.Abs(off.Turn - hung.Turn) + Math.Abs(off.Wide - hung.Wide), Is.LessThan(0.5f), "sent off at " + tap);
            }

            Assert.That(MemoryLaneLook.LongestHold, Is.GreaterThan(MemoryLaneLook.HoldSeconds));
            Assert.That(MemoryLaneLook.Swell(1f), Is.GreaterThan(MemoryLaneLook.Swell(0.5f)), "the scene swells while it waits");
        }

        [Test]
        public void EachStep_LightsItsPlace_WithTheBubbleAndTheWholeGloveOnTheScreen([Values(0, 1, 2, 3, 4, 5)] int screen)
        {
            var s = Screens[screen];
            Box safe = Safe(s);
            float u = DesignTokens.ScaleFor(s.Width, s.Height), w = safe.Width;
            ProfilePageRegions page = Page(s);
            Box avatar = Box.FromCenter(safe.Left + (w * 0.115f), safe.Top + (w * 0.115f), w * 0.17f, w * 0.17f);
            PlaqueRegions lane = MemoryLaneLook.Plaques(page, 0.1f, 0.03f).Memories;
            MemoryCardRegions card = MemoryLaneLook.Card(page, 0, 0f);
            MemoryStep plaque = MemoryLaneLook.PlaqueStep(s.Width, s.Height, s.Insets, lane), view = MemoryLaneLook.ViewStep(s.Width, s.Height, s.Insets, card);
            foreach (MemoryStep step in new[] { MemoryLaneLook.AvatarStep(s.Width, s.Height, s.Insets, avatar), plaque, view })
            {
                Assert.That(Inside(step.Bubble, new Box(safe.Left, safe.Top, safe.Right, safe.Bottom + 1f)), step.Key + "'s bubble");
                Assert.That(step.HandY + (MemoryLaneLook.GloveUnits * 1.2f * u), Is.LessThanOrEqualTo(s.Height), step.Key + "'s glove");
                Assert.That(step.HandX, Is.InRange(step.Lit.Left, step.Lit.Right), "the fingertip on the lit place");
                Assert.That(step.HandY, Is.InRange(step.Lit.Top, step.Lit.Bottom));
                Assert.That(Overlaps(step.Bubble, step.Ring), Is.False, step.Key + ": the bubble does not cover what is tapped");
            }

            Assert.That(Inside(lane.Slab, plaque.Lit) && Inside(plaque.Lit, new Box(0f, 0f, s.Width, s.Height)));
            PhotoPlace photo = MemoryLaneLook.PlaquePhoto(lane, 0);
            Assert.That(plaque.HandY > photo.Paper.Bottom - (photo.Wide * 0.10f) || plaque.HandX > photo.X + (photo.Wide * 0.5f), "the glove under the new photo or beside it, never over it");
            Assert.That(Inside(card.Card, view.Lit) && Inside(card.View, view.Ring) && view.Ring.Width < view.Lit.Width);
        }

        [Test]
        public void EveryPicture_IsThere_CutAsTheCatalogSays_AndKeptAsMadeOnThePhone()
        {
            string? repo = TestContext.CurrentContext.TestDirectory;
            while (repo != null && !Directory.Exists(Path.Combine(repo, "client", "Assets", "Bloomlings")))
            {
                repo = Path.GetDirectoryName(repo);
            }

            Assert.That(repo, Is.Not.Null, "the repository");
            string decor = Path.Combine(repo!, "client", "Assets", "Bloomlings", "Art", "Decor", "Resources", "Decor");
            foreach (MemoryDef def in MemoryCatalog.All)
            {
                (int width, int height) = Jpeg(Path.Combine(decor, MemoryCatalog.Photo(def)));
                Assert.That(height / (float)width, Is.EqualTo(MemoryLaneLook.PhotoAspect).Within(0.002f), def.Id);
                Assert.That(width, Is.GreaterThanOrEqualTo(960), "sharp on the card of a 1080 px phone");
                Assert.That(def.SmallPart.Height * height / (def.SmallPart.Width * width), Is.EqualTo(MemoryLaneLook.SmallAspect).Within(0.004f), def.Id + "'s small part");
                (width, height) = Jpeg(Path.Combine(decor, MemoryCatalog.Small(def)));
                Assert.That(height / (float)width, Is.EqualTo(MemoryLaneLook.SmallAspect).Within(0.003f));
                Assert.That(File.Exists(Path.Combine(decor, MemoryCatalog.Blur(def))));
                Assert.That(File.Exists(Path.Combine(decor, def.Stamp + ".png")), def.Stamp);
            }

            Assert.That(File.ReadAllText(Path.Combine(repo!, "tools", "assetpack", "PhoneTextureProfile.cs")), Does.Contain("Assets/decor/memory-"));
        }

        /// <summary>A JPEG's size from its frame header.</summary>
        private static (int Width, int Height) Jpeg(string path)
        {
            byte[] b = File.ReadAllBytes(path);
            for (int i = 2; i + 9 < b.Length;)
            {
                int marker = b[i + 1];
                if (marker >= 0xC0 && marker <= 0xC3)
                {
                    return ((b[i + 7] << 8) | b[i + 8], (b[i + 5] << 8) | b[i + 6]);
                }

                i += 2 + ((b[i + 2] << 8) | b[i + 3]);
            }

            throw new InvalidDataException(path);
        }

        private static bool Inside(Box inner, Box outer) => inner.Left >= outer.Left - 0.5f && inner.Top >= outer.Top - 0.5f && inner.Right <= outer.Right + 0.5f && inner.Bottom <= outer.Bottom + 0.5f;

        private static bool Overlaps(Box a, Box b) => a.Left < b.Right && b.Left < a.Right && a.Top < b.Bottom && b.Top < a.Bottom;
    }
}
