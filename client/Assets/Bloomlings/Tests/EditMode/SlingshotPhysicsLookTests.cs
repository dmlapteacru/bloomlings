using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Slingshot+'s page laid out like the owner's storyboard of 2026-12-14, engine-free: on every phone shape the whole table
    /// spans about the page's width with the tallest stage fitting under the header, the garden's ground in front of it, Twig,
    /// the slingshot and the reward standing on the page's bottom; one viewport maps the view plane to the page and back; a
    /// tap winds up a shot that is released at its time (the drawn band's, or the owner's release frame) while other taps do
    /// nothing, and the owner's frames of Twig stand on the page's bottom with their release pouch over the slingshot; the
    /// acorn's flight runs from the pouch to the strike, its drop never sinks into the table; what falls behind the table
    /// fades out of sight.
    /// </summary>
    public class SlingshotPhysicsLookTests
    {
        private const float Close = 1e-3f;

        /// <summary>The phone shapes of the preview (16:9, 19.5:9, 21:9 with their insets) and a tablet.</summary>
        private static readonly (float Width, float Height, Insets Insets)[] Shapes =
        {
            (1080f, 1920f, new Insets(63f, 0f)),
            (1080f, 2340f, new Insets(110f, 63f)),
            (1080f, 2520f, new Insets(120f, 66f)),
            (1536f, 2048f, new Insets(48f, 32f)),
        };

        /// <summary>The tallest a stage may stand (seven units of 0.64 since 2026-12-22), its back row's top at the table's back edge.</summary>
        private const float TallestStage = 7 * 0.64f;

        /// <summary>
        /// The least of a phone's width the physics table takes: the whole share on a tall phone; a 16:9 one keeps seven storeys
        /// over it, its foot and Twig under it, so it is a little narrower there.
        /// </summary>
        private const float MinPhoneShare = 0.68f;

        private static IEnumerable<(SlingshotRegions R, Box Safe, bool Phone, bool Tall)> Pages() =>
            Shapes.Select(s =>
            {
                Box safe = ScreenLayout.SafeArea(s.Width, s.Height, s.Insets);
                return (SlingshotPhysicsLook.Page(safe, DesignTokens.ScaleFor(s.Width, s.Height)), safe, s.Width < s.Height * 0.6f, s.Width < s.Height * 0.5f);
            });

        [Test]
        public void TheWholeTable_SpansThePagesWidth_OnEveryPhone()
        {
            foreach ((SlingshotRegions r, Box safe, bool phone, bool tall) in Pages())
            {
                string shape = safe.ToString();
                Assert.That(r.Shelves.Width, Is.EqualTo(r.Cell * SlingshotPhysicsLook.TableWidth).Within(Close), shape);
                Assert.That(r.Shelves.Left, Is.GreaterThanOrEqualTo(safe.Left), shape + ": the table's left end shows");
                Assert.That(r.Shelves.Right, Is.LessThanOrEqualTo(safe.Right), shape + ": its right end too");
                Assert.That(r.Shelves.CenterX, Is.EqualTo(safe.CenterX).Within(Close), shape + ": centred");
                if (tall)
                {
                    Assert.That(r.Shelves.Width / safe.Width, Is.EqualTo(SlingshotPhysicsLook.TableShare).Within(Close), shape + ": fit by width on a tall phone");
                }
                else
                {
                    Assert.That(r.Shelves.Width / safe.Width, Is.LessThanOrEqualTo(SlingshotPhysicsLook.TableShare + Close), shape + ": clamped by height when short");
                }

                if (phone)
                {
                    Assert.That(r.Shelves.Width / safe.Width, Is.GreaterThanOrEqualTo(MinPhoneShare), shape + ": about the whole width on every phone");
                }
            }
        }

        [Test]
        public void TheTallestStage_FitsUnderTheHeader_WithALittleSky()
        {
            foreach ((SlingshotRegions r, Box safe, _, _) in Pages())
            {
                (_, float top) = SlingshotPhysicsLook.Project(r, 0f, TallestStage, PhysicsView.Back);
                Assert.That(top, Is.GreaterThan(r.Test.Bottom + (r.Cell * 0.2f)), safe + ": the back row's top stays under the test button");
                Assert.That(r.Shelves.Top, Is.GreaterThanOrEqualTo(r.Test.Bottom), safe + ": the sky kept clear starts under it");
                Assert.That(r.Shelves.Bottom, Is.LessThan(safe.Top + (safe.Height * 0.69f)), safe + ": the table in the page's upper two thirds");
            }
        }

        [Test]
        public void TheGround_LiesInFrontOfAndUnderTheTable_AndTheBottomStandsOnTheLawn()
        {
            foreach ((SlingshotRegions r, Box safe, _, _) in Pages())
            {
                string shape = safe.ToString();
                (float horizon, float cx, float cy, float rx, float ry) = SlingshotPhysicsLook.Ground(r);
                (_, float feet) = SlingshotPhysicsLook.Project(r, 0f, SlingshotPhysicsLook.FloorY, PhysicsView.Front);
                Assert.That(horizon, Is.LessThan(r.Shelves.Bottom), shape + ": the lawn's horizon behind the table's top");
                Assert.That(horizon, Is.GreaterThan(r.Shelves.Top), shape + ": under the sky kept clear");
                Assert.That(cy - ry, Is.LessThan(r.Planks[0].Bottom + (r.Cell * 1.5f)), shape + ": the earth reaches under the table");
                Assert.That(cy + ry, Is.GreaterThan(feet + (r.Cell * 0.5f)), shape + ": and well in front of its feet, where what falls lands");
                Assert.That(cy + ry, Is.LessThan(SlingshotPhysicsLook.Floor(r)), shape + ": in front of the slingshot's foot");
                Assert.That(rx * 2f, Is.GreaterThan(r.Shelves.Width), shape + ": wider than the table");
                Assert.That(cx, Is.EqualTo(r.Shelves.CenterX).Within(Close), shape);

                float floor = SlingshotPhysicsLook.Floor(r);
                Assert.That((r.Hero.Bottom, r.Sling.Bottom, r.Acorns.Bottom), Is.EqualTo((floor, floor, floor)), shape + ": Twig, the slingshot and the acorns' stack stand on one line");
                Assert.That(floor, Is.LessThanOrEqualTo(r.Hint.Top), shape + ": over the hint");
                Assert.That(r.Sling.Top, Is.GreaterThan(feet), shape + ": in front of the table's feet");
                Assert.That(r.Hero.Right, Is.LessThan(r.Sling.Left), shape + ": Twig at the left");
                Assert.That(r.Acorns.Left, Is.GreaterThan(r.Sling.Right), shape + ": the acorns' stack at the right");
                Assert.That(r.Reward, Is.EqualTo(default(Box)), shape + ": no reward card (the owner's word of 2026-12-15: the bar says it)");
                Assert.That(r.Hero.Left, Is.GreaterThanOrEqualTo(safe.Left), shape);
                Assert.That(r.Acorns.Right, Is.LessThanOrEqualTo(safe.Right), shape);
                Assert.That(r.Sling.CenterX, Is.EqualTo(r.Shelves.Left + (SlingshotPhysicsLook.PouchX * r.Cell)).Within(Close), shape + ": the slingshot under the table's middle");
            }
        }

        [Test]
        public void OneViewport_MapsTheViewPlaneToThePage_AndBack()
        {
            foreach ((SlingshotRegions r, Box safe, _, _) in Pages())
            {
                VolumeViewport view = SlingshotPhysicsLook.View(r);
                foreach ((float u, float v) in new[] { (0f, 0f), (SlingshotPhysicsLook.TableWidth, 0f), (PhysicsView.Mid, TallestStage), (1.3f, -2.7f) })
                {
                    (float x, float y) = SlingshotPhysicsLook.ToScreen(r, u, v);
                    Assert.That((view.X(u), view.Y(v)), Is.EqualTo((x, y)).Using<(float, float)>(Near), safe.ToString());
                    Assert.That(view.View(x, y), Is.EqualTo((u, v)).Using<(float, float)>(Near), safe.ToString());
                    Assert.That(SlingshotPhysicsLook.ToWorld(r, x, y), Is.EqualTo((u, v)).Using<(float, float)>(Near), safe.ToString());
                }

                (float px, float py, _) = PhysicsView.Project(3f, 1f, -0.5f);
                Assert.That(SlingshotPhysicsLook.Project(r, 3f, 1f, -0.5f), Is.EqualTo(SlingshotPhysicsLook.ToScreen(r, px, py)).Using<(float, float)>(Near));
                Assert.That(r.Planks[0].Top, Is.EqualTo(view.Y(0f)).Within(Close), "the table's band starts on the view plane's V = 0");
            }
        }

        [Test]
        public void TheDrawnBand_EasesBackOverTheWindUp_ReleasesAtItsTime_AndSnapsBackToRest()
        {
            const float Wind = SlingshotPhysicsLook.WindUpSeconds, Snap = SlingshotPhysicsLook.SnapSeconds;
            Assert.That(Wind, Is.InRange(0.25f, 0.35f), "the placeholder's wind-up, as long as the owner's frames'");
            Assert.That(SlingshotPhysicsLook.Draw(-1f), Is.EqualTo(0f), "at rest before a tap");
            Assert.That(SlingshotPhysicsLook.Draw(0f), Is.EqualTo(0f), "the band starts at rest");
            float last = 0f;
            for (float t = 0.005f; t < Wind; t += 0.005f)
            {
                float draw = SlingshotPhysicsLook.Draw(t);
                Assert.That(draw, Is.GreaterThanOrEqualTo(last), "it only goes back during the wind-up (" + t + ")");
                Assert.That(draw, Is.InRange(0f, 1f));
                Assert.That(draw - last, Is.LessThan(0.1f), "smoothly, no jump (" + t + ")");
                last = draw;
            }

            Assert.That(SlingshotPhysicsLook.Draw(Wind * 0.05f), Is.LessThan(0.05f), "it eases in");
            Assert.That(SlingshotPhysicsLook.Draw(Wind * SlingshotPhysicsLook.DrawShare), Is.EqualTo(1f).Within(1e-4f), "fully drawn before the release");
            Assert.That(SlingshotPhysicsLook.Draw(Wind), Is.EqualTo(1f).Within(1e-4f), "and held to the release");

            // The snap: forward past the fork within a few frames, a small swing, then rest.
            Assert.That(SlingshotPhysicsLook.Draw(Wind + (Snap * 0.2f)), Is.LessThan(0.05f), "it snaps forward at once");
            float least = 1f;
            for (float t = Wind; t <= Wind + Snap; t += 0.002f)
            {
                least = Math.Min(least, SlingshotPhysicsLook.Draw(t));
                Assert.That(Math.Abs(SlingshotPhysicsLook.Draw(t)), Is.LessThanOrEqualTo(1f));
            }

            Assert.That(least, Is.InRange(-0.4f, -0.05f), "a little past the fork");
            Assert.That(SlingshotPhysicsLook.Draw(Wind + Snap), Is.EqualTo(0f), "then at rest");
            Assert.That(SlingshotPhysicsLook.Draw(Wind + Snap - 0.005f), Is.EqualTo(0f).Within(0.01f), "settling there without a jump");

            // The drawn pouch goes back down and a little toward Twig, and stays over the page's bottom line.
            foreach ((SlingshotRegions r, Box safe, _, _) in Pages())
            {
                (float rx, float ry) = SlingshotLook.Pouch(r.Sling, 0f);
                Assert.That(SlingshotPhysicsLook.DrawnPouch(r, 0f), Is.EqualTo((rx, ry)).Using<(float, float)>(Near), "at rest on the fork's pouch");
                (float fx, float fy) = SlingshotPhysicsLook.DrawnPouch(r, 1f);
                Assert.That(fy - ry, Is.EqualTo(SlingshotPhysicsLook.DrawDown * r.Cell).Within(Close), safe + ": down");
                Assert.That(fx, Is.LessThan(rx).And.GreaterThan(r.Hero.Right), safe + ": a little toward Twig");
                Assert.That(fy, Is.LessThan(SlingshotPhysicsLook.Floor(r)), safe + ": over the page's bottom line");
                Assert.That(SlingshotPhysicsLook.ReleasePouch(r, null), Is.EqualTo((fx, fy)).Using<(float, float)>(Near), safe + ": the acorn leaves the drawn pouch at its full draw");
            }
        }

        [Test]
        public void ATap_WindsUpAShot_DueAtTheRelease_AndTheNextOneWaitsForTwig()
        {
            var windUp = new SlingshotWindUp();
            Assert.That(windUp.ReleaseSeconds, Is.EqualTo(SlingshotPhysicsLook.WindUpSeconds));
            Assert.That(windUp.ReloadSeconds, Is.EqualTo(SlingshotPhysicsLook.ReloadSeconds).And.InRange(0.8f, 1f), "the owner's word: about a second, and the second one can be shot");
            Assert.That((windUp.Winding, windUp.Playing(5f), windUp.Since(5f), windUp.Frame(5f)), Is.EqualTo((false, false, -1f, 0)), "at rest");
            Assert.That(windUp.Tap(float.NaN, 1f, 9f), Is.EqualTo(SlingshotTap.None));

            Assert.That(windUp.Tap(1f, 2f, 10f), Is.EqualTo(SlingshotTap.WindsUp), "a tap winds up");
            Assert.That(windUp.Target, Is.EqualTo(((float, float)?)(1f, 2f)));
            Assert.That(windUp.Tap(1.1f, 2.1f, 10.15f), Is.EqualTo(SlingshotTap.None), "a finger that knocked twice is one tap");
            Assert.That(windUp.Tap(3f, 4f, 10.1f), Is.EqualTo(SlingshotTap.Next), "a tap during the wind-up is the next shot");
            Assert.That(windUp.Tap(5f, 6f, 10.2f), Is.EqualTo(SlingshotTap.Next), "the latest one");
            Assert.That((windUp.Target, windUp.Next), Is.EqualTo((((float, float)?)(1f, 2f), ((float, float)?)(5f, 6f))), "one waits, no more, and the first keeps its point");
            float release = 10f + SlingshotPhysicsLook.WindUpSeconds;
            Assert.That(windUp.ReleaseAt, Is.EqualTo(release).Within(1e-5f));
            Assert.That(windUp.Due(release - 0.001f), Is.False, "not before the release");
            Assert.That(windUp.Release(release - 0.001f), Is.Null);
            Assert.That(windUp.Draw(release - 0.001f), Is.EqualTo(1f).Within(1e-3f), "the band fully drawn");
            Assert.That(windUp.Due(release), Is.True, "the shot is due at the release");
            Assert.That(windUp.Release(release), Is.EqualTo(((float, float)?)(1f, 2f)), "at the tapped point");
            Assert.That((windUp.Winding, windUp.Release(release)), Is.EqualTo((false, ((float, float)?)null)), "once");

            // The waiting one starts once Twig is ready, and is released as long after that as any.
            float ready = 10f + SlingshotPhysicsLook.ReloadSeconds;
            Assert.That(windUp.Playing(ready - 0.01f), Is.True);
            Assert.That((windUp.NextDue(ready - 0.01f), windUp.NextDue(ready)), Is.EqualTo((false, true)));
            Assert.That((windUp.Seconds, windUp.Draw(ready)), Is.EqualTo((windUp.Seconds, 0f)), "he is back at rest by then");
            windUp.StartNext(5.5f, 6f, ready);
            Assert.That((windUp.Target, windUp.Next, windUp.Frame(ready)), Is.EqualTo((((float, float)?)(5.5f, 6f), ((float, float)?)null, 0)), "where its thing is by then");
            Assert.That(windUp.SinceTap(ready), Is.EqualTo(ready - 10.2f).Within(1e-5f), "its ring has been there since the tap");
            Assert.That(windUp.ReleaseAt, Is.EqualTo(ready + SlingshotPhysicsLook.WindUpSeconds).Within(1e-5f));

            // A page that stood still for a while takes nothing from him.
            windUp.Hold(7f);
            Assert.That(windUp.ReleaseAt, Is.EqualTo(ready + 7f + SlingshotPhysicsLook.WindUpSeconds).Within(1e-4f));
            windUp.Reset();
            Assert.That((windUp.Winding, windUp.Since(20f)), Is.EqualTo((false, -1f)), "a new table forgets it");
            Assert.That(windUp.Tap(5f, 6f, 20f), Is.EqualTo(SlingshotTap.WindsUp), "and the next tap is the first");
            Assert.That(windUp.Tap(5f, 6f, 20.01f + SlingshotPhysicsLook.SameTapSeconds), Is.EqualTo(SlingshotTap.Next), "the same thing again, meant this time");
        }

        [Test]
        public void WithNothingLeftToShootAt_TwigLetsTheBandDown_TheWayHeDrewIt()
        {
            foreach (TwigSlingAnimation? twig in new[] { null, new TwigSlingAnimation(74, 60f, 40, 600f, 700f, 1150f, 6, 22, 37) })
            {
                var windUp = new SlingshotWindUp(twig);
                windUp.Tap(1f, 1f, 10f);
                float down = 10f + (windUp.ReleaseSeconds * 0.6f);
                float drawn = windUp.Draw(down - 0.05f);
                int frame = windUp.Frame(down - 0.05f);
                windUp.Lower(down);
                Assert.That((windUp.Winding, windUp.Release(20f)), Is.EqualTo((false, ((float, float)?)null)), "no shot");
                Assert.That(windUp.Draw(down + 0.05f), Is.EqualTo(drawn).Within(1e-3f));
                Assert.That(windUp.Frame(down + 0.0499f), Is.EqualTo(frame).Within(1), "back over the same frames");
                Assert.That((windUp.Frame(down + 0.3f), windUp.Draw(down + 0.3f), windUp.Playing(down + 0.3f)), Is.EqualTo((0, 0f, false)), "to rest");
                Assert.That(windUp.Tap(2f, 2f, down + 0.35f), Is.EqualTo(SlingshotTap.WindsUp), "ready at once then");
                Assert.That(windUp.Due(down + 0.35f + windUp.ReleaseSeconds), Is.True);

                // Even at the release itself.
                windUp.Lower(windUp.ReleaseAt);
                Assert.That(twig == null || windUp.Frame(windUp.ReleaseAt) < twig.ReleaseFrame, Is.True, "the band never snaps");
            }
        }

        [Test]
        public void TheOwnersAnimation_PlaysFromTheFirstFrame_AndReleasesAtItsReleaseFrame()
        {
            TwigSlingAnimation twig = TwigSlingAnimation.Parse("{ \"frames\": 24, \"fps\": 30, \"releaseFrame\": 11, \"pouchX\": 830, \"pouchY\": 1010.5, \"feetY\": 1180, \"note\": \"Blender\" }")!;
            Assert.That(twig, Is.Not.Null);
            Assert.That((twig.Frames, twig.Fps, twig.ReleaseFrame, twig.PouchX, twig.PouchY, twig.FeetY), Is.EqualTo((24, 30f, 11, 830f, 1010.5f, 1180f)));
            Assert.That(twig.ReleaseSeconds, Is.EqualTo(11f / 30f).Within(1e-6f));
            Assert.That(twig.Seconds, Is.EqualTo(24f / 30f).Within(1e-6f));
            Assert.That(twig.FrameAt(-1f), Is.EqualTo(0), "frame 0 at rest");
            Assert.That(twig.FrameAt(0f), Is.EqualTo(0), "a tap plays from the first frame");
            int last = 0;
            for (float t = 0f; t < twig.Seconds; t += 0.004f)
            {
                int frame = twig.FrameAt(t);
                Assert.That(frame, Is.InRange(last, last + 1), "frame by frame, in order (" + t + ")");
                last = frame;
            }

            Assert.That(last, Is.EqualTo(twig.Frames - 1), "to the last frame");
            Assert.That(twig.FrameAt(twig.Seconds), Is.EqualTo(0), "then at rest again");
            for (int i = 0; i < twig.Frames; i++)
            {
                Assert.That(twig.FrameAt(i / twig.Fps), Is.EqualTo(i), "frame " + i + " at its own time");
            }

            // The wind-up's release is the release frame's time: the frame shown as the shot is due is the release frame.
            var windUp = new SlingshotWindUp(twig);
            Assert.That(windUp.ReleaseSeconds, Is.EqualTo(twig.ReleaseSeconds));
            Assert.That(windUp.Seconds, Is.EqualTo(twig.Seconds));
            Assert.That(windUp.Tap(2f, 3f, 4f), Is.EqualTo(SlingshotTap.WindsUp));
            float release = 4f + (11f / 30f);
            Assert.That(windUp.Due(release - 0.002f), Is.False);
            Assert.That(windUp.Frame(release - 0.002f), Is.EqualTo(twig.ReleaseFrame - 1), "the frame before the release");
            Assert.That(windUp.Due(release), Is.True, "due at the release frame's time");
            Assert.That(windUp.Frame(release), Is.EqualTo(twig.ReleaseFrame), "showing the release frame");
            Assert.That(windUp.Release(release), Is.EqualTo(((float, float)?)(2f, 3f)));
            Assert.That(windUp.Frame(release + 0.1f), Is.GreaterThan(twig.ReleaseFrame), "the frames after it play on");
            Assert.That(windUp.Frame(4f + twig.Seconds), Is.EqualTo(0), "then Twig rests");
            Assert.That(windUp.Tap(5f, 6f, 4f + SlingshotPhysicsLook.ReloadSeconds), Is.EqualTo(SlingshotTap.WindsUp));
        }

        [Test]
        public void AShortenedWindUp_EntersLate_LeavesOutTheHeldDraw_AndStillReleasesAtTheReleaseFrame()
        {
            // The owner's word of 2026-12-22: the shot answers at once. The frames are the owner's; a tap enters among them where Twig
            // starts to draw the band back and goes over the ones he only holds it in.
            var twig = new TwigSlingAnimation(74, 60f, 40, 600f, 700f, 1150f, 6, 22, 37);
            Assert.That(twig.ReleaseSeconds, Is.EqualTo((16f + 3f) / 60f).Within(1e-5f));
            Assert.That(twig.Seconds, Is.EqualTo((19f + 34f) / 60f).Within(1e-5f));
            var played = Enumerable.Range(0, 53).Select(i => twig.FrameAt(i / 60f)).ToList();
            Assert.That(played, Is.EqualTo(Enumerable.Range(6, 16).Concat(Enumerable.Range(37, 37))));
            Assert.That((twig.FrameAt(-1f), twig.FrameAt(twig.Seconds)), Is.EqualTo((0, 0)), "at rest frame 0");
            var windUp = new SlingshotWindUp(twig);
            windUp.Tap(1f, 1f, 10f);
            Assert.That(windUp.Frame(10f + twig.ReleaseSeconds), Is.EqualTo(40), "due on the release frame");
            Assert.That(Enumerable.Range(1, 4).Select(n => twig.Ahead(-1f, n)), Is.EqualTo(new[] { 6, 7, 8, 9 }), "at rest a shot's first frames are asked for");
            Assert.That(Enumerable.Range(1, 3).Select(n => twig.Ahead(14f / 60f, n)), Is.EqualTo(new[] { 21, 37, 38 }), "then the ones to come");
            Assert.That(Enumerable.Range(1, 4).Select(n => twig.Ahead(51f / 60f, n)), Is.EqualTo(new[] { 73, 6, 7, 8 }), "and the next shot's before this one's are over");
            Assert.That(twig.Seconds, Is.LessThanOrEqualTo(SlingshotPhysicsLook.ReloadSeconds), "he is at rest again before he may wind up: no frame of his is cut off");
            Assert.Throws<ArgumentException>(() => new TwigSlingAnimation(74, 60f, 40, 600f, 700f, 1150f, 41));
            Assert.Throws<ArgumentException>(() => new TwigSlingAnimation(74, 60f, 40, 600f, 700f, 1150f, 6, 22, 41));
            Assert.Throws<ArgumentException>(() => new TwigSlingAnimation(74, 60f, 40, 600f, 700f, 1150f, 6, 22, 20));
        }

        [Test]
        public void TheOwnersAnimation_NeedsEveryNumberInRange_ElseTheDrawnStandInShows()
        {
            const string Good = "{\"frames\":12,\"fps\":24,\"releaseFrame\":7,\"pouchX\":830,\"pouchY\":1000,\"feetY\":1180}";
            Assert.That(TwigSlingAnimation.Parse(Good), Is.Not.Null);
            foreach (string bad in new[]
            {
                null!, string.Empty, "{}", "not json",
                Good.Replace("\"fps\":24,", string.Empty),
                Good.Replace("\"releaseFrame\":7", "\"releaseFrame\":12"),
                Good.Replace("\"releaseFrame\":7", "\"releaseFrame\":-1"),
                Good.Replace("\"frames\":12", "\"frames\":0"),
                Good.Replace("\"frames\":12", "\"frames\":101"),
                Good.Replace("\"frames\":12", "\"frames\":12.5"),
                Good.Replace("\"fps\":24", "\"fps\":0"),
                Good.Replace("\"pouchX\":830", "\"pouchX\":1500"),
                Good.Replace("\"feetY\":1180", "\"feetY\":1300"),
                Good.Replace("\"pouchY\":1000", "\"pouchY\":1190"),
            })
            {
                Assert.That(TwigSlingAnimation.Parse(bad), Is.Null, bad ?? "null");
            }

            Assert.That(OwnerPictures.TwigSlingFrame(0), Is.EqualTo("twig-sling.00"));
            Assert.That(OwnerPictures.TwigSlingFrame(12), Is.EqualTo("twig-sling.12"));
            Assert.That(OwnerPictures.TwigSlingData, Is.EqualTo("twig-sling.json"));
            Assert.That(OwnerPictures.SlotOf(OwnerPictures.TwigSlingFrame(3)), Is.EqualTo("ui.minigame.twig"));
            Assert.That(AssetSlots.Has(OwnerPictures.SlotOf(OwnerPictures.TwigSlingFrame(3))), Is.True);
        }

        [Test]
        public void TheOwnersFrames_StandOnThePagesBottom_WithTheReleasePouchOverTheSlingshot()
        {
            TwigSlingAnimation twig = new TwigSlingAnimation(20, 24f, 9, 830f, 1020f, 1180f);
            foreach ((SlingshotRegions r, Box safe, _, _) in Pages())
            {
                string shape = safe.ToString();
                Box box = SlingshotPhysicsLook.TwigFrameBox(r, twig);
                float k = box.Width / TwigSlingAnimation.CanvasWidth;
                Assert.That(k, Is.EqualTo(r.Cell * SlingshotPhysicsLook.PageScale / TwigSlingAnimation.CanvasCell).Within(1e-5f), shape + ": the template's scale");
                Assert.That(box.Height / box.Width, Is.EqualTo(TwigSlingAnimation.CanvasHeight / TwigSlingAnimation.CanvasWidth).Within(1e-4f), shape + ": the whole canvas");
                Assert.That(box.Top + (twig.FeetY * k), Is.EqualTo(SlingshotPhysicsLook.Floor(r)).Within(Close), shape + ": the feet on the page's bottom line");
                (float px, float py) = SlingshotPhysicsLook.ReleasePouch(r, twig);
                Assert.That(px, Is.EqualTo(r.Sling.CenterX).Within(Close), shape + ": the acorn leaves from over the slingshot's place, under the table's middle");
                Assert.That(SlingshotPhysicsLook.Floor(r) - py, Is.EqualTo((twig.FeetY - twig.PouchY) * k).Within(Close), shape + ": as high over the feet as on the frame");
                Assert.That(box.Left, Is.GreaterThanOrEqualTo(safe.Left), shape + ": Twig on the page");
                Assert.That(box.Right, Is.LessThanOrEqualTo(safe.Right), shape);
                Assert.That(box.Top, Is.GreaterThan(r.Shelves.Bottom), shape + ": under the table's top");
            }
        }

        [Test]
        public void TheOwnersStill_PullsBackOnTheDrawnTimes_AndShootsFromItsPouch()
        {
            // The owner's still of 2026-12-15: one frame; the game pulls it back over the drawn wind-up and lets it spring.
            var still = new TwigSlingAnimation(1, 1f, 0, 640f, 660f, 1150f);
            Assert.That(still.Still, Is.True);
            Assert.That(new TwigSlingAnimation(20, 24f, 9, 830f, 1020f, 1180f).Still, Is.False);
            var windUp = new SlingshotWindUp(still);
            Assert.That(windUp.ReleaseSeconds, Is.EqualTo(SlingshotPhysicsLook.WindUpSeconds), "the drawn wind-up's release");
            Assert.That(windUp.Seconds, Is.EqualTo(SlingshotPhysicsLook.WindUpSeconds + SlingshotPhysicsLook.SnapSeconds), "and its snap");
            Assert.That(windUp.Tap(1f, 1f, 0f), Is.EqualTo(SlingshotTap.WindsUp));
            Assert.That(windUp.Frame(0.2f), Is.EqualTo(0), "always the one frame");
            Assert.That(windUp.Due(SlingshotPhysicsLook.WindUpSeconds * 0.5f), Is.False, "no shot before the release");
            Assert.That(windUp.Due(SlingshotPhysicsLook.WindUpSeconds), Is.True, "the shot at the release");
            Assert.That(windUp.Draw(SlingshotPhysicsLook.WindUpSeconds * 0.95f), Is.EqualTo(1f).Within(1e-4f), "fully pulled just before it");

            foreach ((SlingshotRegions r, Box safe, _, _) in Pages())
            {
                string shape = safe.ToString();
                float k = r.Cell * SlingshotPhysicsLook.PageScale / TwigSlingAnimation.CanvasCell, floor = SlingshotPhysicsLook.Floor(r);
                Box rest = SlingshotPhysicsLook.TwigFrameBox(r, still);
                Box pulled = SlingshotPhysicsLook.TwigFrameBox(r, still, 1f);
                Assert.That(rest.Height, Is.EqualTo(TwigSlingAnimation.CanvasHeight * k).Within(Close), shape + ": at rest the template's scale");
                Assert.That(pulled.Height / rest.Height, Is.EqualTo(1f - SlingshotPhysicsLook.StillSquash).Within(1e-4f), shape + ": pulled, a little shorter");
                Assert.That(pulled.Width / rest.Width, Is.EqualTo(1f + SlingshotPhysicsLook.StillWiden).Within(1e-4f), shape + ": and a little wider");
                foreach (Box box in new[] { rest, pulled })
                {
                    float ky = box.Height / TwigSlingAnimation.CanvasHeight, kx = box.Width / TwigSlingAnimation.CanvasWidth;
                    Assert.That(box.Top + (still.FeetY * ky), Is.EqualTo(floor).Within(Close), shape + ": the feet stay on the bottom line");
                    Assert.That(box.Left + (still.PouchX * kx), Is.EqualTo(r.Sling.CenterX).Within(Close), shape + ": the pouch stays over the slingshot's place");
                }

                (float px, float py) = SlingshotPhysicsLook.ReleasePouch(r, still);
                Assert.That(px, Is.EqualTo(r.Sling.CenterX).Within(Close), shape + ": the acorn leaves the pouch");
                Assert.That(floor - py, Is.EqualTo((still.FeetY - still.PouchY) * k * (1f - SlingshotPhysicsLook.StillSquash)).Within(Close), shape + ": at the full pull");
            }
        }

        [Test]
        public void TheAcorns_AreTheOwnersSack_OrAPyramid_WithTheCountOnThem()
        {
            Assert.That(AcornStack.Rows(2), Is.EqualTo(new[] { 3, 2, 1 }), "a full pyramid while any is left");
            Assert.That(AcornStack.Rows(75), Is.EqualTo(new[] { 3, 2, 1 }));
            Assert.That(AcornStack.Rows(0), Is.EqualTo(new[] { 1 }), "one (faint) when none is left");
            Assert.That(AcornStack.Size * (1f + (2f * AcornStack.Step)), Is.EqualTo(1f).Within(1e-5f), "three in a row fill its width");
            foreach ((SlingshotRegions r, Box safe, _, _) in Pages())
            {
                string shape = safe.ToString();
                Assert.That(r.Acorns.Height / r.Acorns.Width, Is.EqualTo(AcornSack.Aspect).Within(1e-4f), shape + ": the box holds the owner's sack");
                Box sackNumber = AcornSack.Number(r.Acorns);
                Assert.That(sackNumber.Within(r.Acorns.Inset(-r.Acorns.Width * 0.25f)) && sackNumber.CenterY > r.Acorns.CenterY, Is.True, shape + ": the count on the sack's front");
                Box stack = AcornSack.Stand(r.Acorns);
                Assert.That(stack.Bottom, Is.EqualTo(r.Acorns.Bottom).Within(Close), shape + ": the drawn stack stands in on its foot");
                Assert.That(stack.Height / stack.Width, Is.EqualTo(AcornStack.Aspect).Within(1e-4f), shape);
                IReadOnlyList<Box> acorns = AcornStack.Acorns(stack, 2);
                Assert.That(acorns.Count, Is.EqualTo(AcornStack.Most), shape);
                Assert.That(acorns.All(a => a.Inset(-0.01f).Within(stack.Inset(-0.5f))), Is.True, shape + ": inside its box");
                Assert.That(acorns.Min(a => a.Top), Is.EqualTo(stack.Top).Within(Close), shape + ": the top acorn at its top");
                Assert.That(acorns.Last().Bottom, Is.EqualTo(stack.Bottom).Within(Close), shape + ": the bottom row last, on its foot");
                Assert.That(acorns.First().Bottom, Is.LessThan(acorns.Last().Bottom), shape + ": the top row drawn first");
                Box number = AcornStack.Number(stack);
                Assert.That(number.CenterX, Is.EqualTo(stack.CenterX).Within(Close), shape + ": the count over its middle");
                Assert.That(number.CenterY, Is.InRange(stack.Top, stack.Bottom), shape + ": on the stack");
            }
        }

        [Test]
        public void TheAcornsFlight_RunsFromThePouchToTheStrike_InFrontOfTheScene()
        {
            const float U0 = SlingshotPhysicsLook.PouchX, V0 = -8f, Depth0 = -6.4f;
            (float sx, float sy, float sz) = (2.4f, 1.1f, -0.2f);
            (float x0, float y0, float z0, float scale0) = SlingshotPhysicsLook.Flight(U0, V0, Depth0, sx, sy, sz, 0f);
            (float u, float v, float depth) = PhysicsView.Project(x0, y0, z0);
            Assert.That((u, v, depth), Is.EqualTo((U0, V0, Depth0)).Using<(float, float, float)>(Near3), "it leaves the pouch");
            Assert.That(scale0 * PhysicsView.ScaleAt(Depth0), Is.EqualTo(1f).Within(Close), "its own size on the page, however near the eye");
            (float x1, float y1, float z1, float scale1) = SlingshotPhysicsLook.Flight(U0, V0, Depth0, sx, sy, sz, 1f);
            Assert.That((x1, y1, z1), Is.EqualTo((sx, sy, sz)).Using<(float, float, float)>(Near3), "and lands on the strike");
            Assert.That(scale1, Is.EqualTo(SlingshotPhysicsLook.AcornFar).Within(Close), "a little smaller, farther in");
            (float xm, float ym, float zm, _) = SlingshotPhysicsLook.Flight(U0, V0, Depth0, sx, sy, sz, 0.5f);
            (float um, float vm, float dm) = PhysicsView.Project(xm, ym, zm);
            (float u1, float v1, float d1) = PhysicsView.Project(sx, sy, sz);
            Assert.That(vm, Is.GreaterThan((V0 + v1) / 2f), "an arc over the straight line");
            Assert.That(um, Is.EqualTo((U0 + u1) / 2f).Within(Close));
            Assert.That(dm, Is.LessThan(d1), "in front of what it strikes until it gets there");
        }

#if BLOOMLINGS_PHYSICS3D
        [Test]
        public void TheFlight_EndsAsTheBodySetsOff_WithNoJumpOnThePage()
        {
            // The page's flight hands the acorn over to its body at the strike: at the same place, as big as the body, going up the
            // page still (it is there in a fifth of a second, straight, and stops at what it strikes).
            Assert.That(SlingshotPhysicsLook.AcornCells * SlingshotPhysicsLook.AcornFar, Is.EqualTo(2f * SlingshotPhysicsGame.AcornRadius).Within(0.01f), "drawn as big as it is");
            foreach ((float x, float y, float z) in new[] { (PhysicsView.Mid, 0.5f, -1f), (1f, 1.8f, 0.2f), (5.6f, 3.9f, 0.6f) })
            {
                const float Back = 0.02f;
                (float u1, float v1, float d1) = PhysicsView.Project(x, y, z);
                (float bx, float by, float bz, _) = SlingshotPhysicsLook.Flight(SlingshotPhysicsLook.PouchX, -4f, -6.4f, x, y, z, 1f - Back);
                (float u0, float v0, float d0) = PhysicsView.Project(bx, by, bz);
                float seconds = Back * SlingshotPhysicsGame.FlightSeconds;
                Assert.That((v1 - v0) / seconds, Is.InRange(10f, 45f), "up the page to the last");
                Assert.That((d1 - d0) / seconds, Is.GreaterThan(SlingshotPhysicsGame.StrikeSpeed), "into the scene no slower than the body goes on");
                Assert.That(Math.Abs(u1 - u0) / seconds, Is.LessThan(18f));
            }
        }
#endif

        [Test]
        public void TheTrail_FadesAndNarrowsBehindTheAcorn()
        {
            float width = 1f, alpha = 1f;
            for (int i = 1; i <= SlingshotPhysicsLook.TrailPuffs; i++)
            {
                (float w, float a) = SlingshotPhysicsLook.Trail(i);
                Assert.That(w, Is.InRange(0.05f, width - 1e-4f));
                Assert.That(a, Is.InRange(0.001f, alpha - 1e-4f));
                (width, alpha) = (w, a);
            }
        }

        [Test]
        public void WhatFellBehindTheTable_FadesOutOfSight_OnlyOnceTheTableHidesIt_AndShowsNoDebris()
        {
            IReadOnlyList<PhysicsPart> jar = PhysicsVolumes.Parts(PhysicsItemKind.Jar);
            PhysicsRotation upright = PhysicsRotation.Identity;
            float Shown(float x, float y, float z) => SlingshotPhysicsLook.Shown(jar, x, y, z, upright);
            Assert.That(Shown(PhysicsView.Mid, 0.5f, 0.3f), Is.EqualTo(1f), "on the table");
            Assert.That(Shown(PhysicsView.Mid, 0.3f, 1.3f), Is.EqualTo(1f), "going over the back edge, still over the top");
            Assert.That(Shown(PhysicsView.Mid, -0.8f, 1.6f), Is.InRange(0.01f, 0.99f), "sinking behind it");
            Assert.That(Shown(PhysicsView.Mid, -1.2f, 1.6f), Is.EqualTo(0f), "out of sight under its back edge");
            Assert.That(Shown(-0.6f, -1.5f, 1.6f), Is.EqualTo(1f), "beside the table it shows");
            Assert.That(Shown(0.2f, -1.5f, 1.6f), Is.EqualTo(1f), "and so does what sticks out past its end");
            Assert.That(Shown(PhysicsView.Mid, -1.5f, -1.6f), Is.EqualTo(1f), "in front of it too");

            // The review of 2026-12-14: what went over the back and lies a few cells behind the table still shows over its back
            // edge on the page (the view looks down a little), however far under the top's plane it has sunk.
            Assert.That(Shown(PhysicsView.Mid, -0.8f, 3.1f), Is.EqualTo(1f), "two cells behind the table, in plain view over it");

            // Down every fall behind the table, turned or not: never see-through while any of it shows over the back edge, and
            // gone once the table's top has hidden it by the fade's length.
            foreach (PhysicsRotation turn in new[] { upright, PhysicsRotation.Of(PhysicsPose.LyingX), PhysicsRotation.Of(PhysicsPose.LyingZ), PhysicsRotation.About(1f, 0.3f, 0.2f, 0.9f) })
            {
                foreach (float z in new[] { 1.4f, 2f, 3f, 4.2f })
                {
                    for (float y = 0.6f; y > PhysicsView.FloorY; y -= 0.02f)
                    {
                        float alpha = SlingshotPhysicsLook.Shown(jar, PhysicsView.Mid, y, z, turn);
                        VolumeRenderer.Extent(jar, PhysicsView.Mid, y, z, turn, 0f, (float)Math.Cos(PhysicsView.Pitch), (float)Math.Sin(PhysicsView.Pitch), out _, out float top);
                        string at = "(" + y + ", " + z + ") alpha " + alpha + ", top on the page " + top;
                        if (top >= SlingshotPhysicsLook.BackV)
                        {
                            Assert.That(alpha, Is.EqualTo(1f), at + ": it shows over the back edge");
                        }
                        else if (top <= SlingshotPhysicsLook.BackV - SlingshotPhysicsLook.BehindFade)
                        {
                            Assert.That(alpha, Is.EqualTo(0f), at + ": the table hides it");
                        }
                    }
                }
            }

            Assert.That(SlingshotPhysicsLook.BehindTable(3f, -2.3f, 1.8f), Is.True, "on the ground behind it");
            Assert.That(SlingshotPhysicsLook.BehindTable(3f, -2.3f, -1.8f), Is.False);
            Assert.That(SlingshotPhysicsLook.BehindTable(SlingshotPhysicsLook.TableWidth + 0.6f, -2.3f, 1.8f), Is.False);
            Assert.That(SlingshotPhysicsLook.BehindTable(3f, 0.4f, 1.8f), Is.False, "still over the top");
            Assert.That(SlingshotPhysicsLook.BehindTable(3f, -0.3f, 3.5f), Is.False, "far behind it, in plain view over its back edge");
        }

#if BLOOMLINGS_PHYSICS3D
        [Test]
        public void AStrayAcorn_FadesIntoTheDistance_AndSinksBehindTheTableAsAThingDoes()
        {
            float Shown(float y, float z) => SlingshotPhysicsLook.AcornShown(PhysicsView.Mid, y, z, SlingshotPhysicsGame.OffZ);
            Assert.That(Shown(1f, 0f), Is.EqualTo(1f), "over the table");
            Assert.That(Shown(1f, SlingshotPhysicsLook.FarFrom), Is.EqualTo(1f));
            float last = 1f;
            for (float z = SlingshotPhysicsLook.FarFrom + 0.2f; z < SlingshotPhysicsGame.OffZ; z += 0.2f)
            {
                Assert.That(Shown(3f, z), Is.LessThan(last), "fading as it goes");
                last = Shown(3f, z);
            }

            Assert.That(Shown(3f, SlingshotPhysicsGame.OffZ), Is.EqualTo(0f), "gone where the game lets it go");
            Assert.That(Shown(-1.5f, 1.4f), Is.EqualTo(0f), "hidden behind the table");
        }
#endif

        [Test]
        public void TheGlint_IsAFewSparks_MoreOfThemTheHarderTheKnock()
        {
            var pieces = new List<DebrisPiece>();
            SlingshotPhysicsDebris.FillGlint(pieces, 3, 0.05f, 0.1f);
            int soft = pieces.Count;
            SlingshotPhysicsDebris.FillGlint(pieces, 3, 0.05f, 1f);
            Assert.That(pieces.Count, Is.GreaterThan(soft));
            Assert.That(pieces.All(p => p.Shape == DebrisShape.Spark && Math.Abs(p.X) < 0.6f && Math.Abs(p.Y) < 0.6f), Is.True);
            foreach (float none in new[] { -0.1f, SlingshotPhysicsDebris.GlintSeconds + 0.01f, float.NaN })
            {
                SlingshotPhysicsDebris.FillGlint(pieces, 3, none, 1f);
                Assert.That(pieces, Is.Empty);
            }
        }

        [Test]
        public void TheShake_IsTheSameKnockByKnock()
        {
            var knocks = new[] { (1f, 12f, 1f), (1.05f, 6f, 0.5f), (0.9f, 3f, 1f) };
            foreach (float now in new[] { 1f, 1.02f, 1.1f, 1.3f, 1.5f })
            {
                float amount = 0f, phase = 0f;
                foreach ((float at, float strength, float weight) in knocks)
                {
                    SlingshotPhysicsLook.Knock(ref amount, ref phase, at, strength, weight, now);
                }

                Assert.That(SlingshotPhysicsLook.Tremble(amount, phase), Is.EqualTo(SlingshotPhysicsLook.Shake(knocks, now)));
            }
        }

        [Test]
        public void TheDebris_FillsAKeptList_WithThePiecesItWouldBuild()
        {
            var kept = new List<DebrisPiece>();
            foreach (PhysicsBreak style in Enum.GetValues(typeof(PhysicsBreak)))
            {
                foreach (float since in new[] { 0f, 0.15f, 0.4f, 0.85f, 1.2f })
                {
                    SlingshotPhysicsDebris.Fill(kept, style, 7, since, 0.4f, -0.6f, 0.8f, 0.96f);
                    Assert.That(kept, Is.EqualTo(SlingshotPhysicsDebris.Pieces(style, 7, since, 0.4f, -0.6f, 0.8f, 0.96f).ToList()), style + " at " + since);
                }
            }
        }

        private static int Near((float, float) a, (float, float) b) =>
            Math.Abs(a.Item1 - b.Item1) < Close && Math.Abs(a.Item2 - b.Item2) < Close ? 0 : 1;

        private static int Near3((float, float, float) a, (float, float, float) b) =>
            Math.Abs(a.Item1 - b.Item1) < Close && Math.Abs(a.Item2 - b.Item2) < Close && Math.Abs(a.Item3 - b.Item3) < Close ? 0 : 1;
    }
}
