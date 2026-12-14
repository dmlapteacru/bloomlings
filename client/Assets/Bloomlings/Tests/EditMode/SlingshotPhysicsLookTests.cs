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
    /// pull aims at a view-plane point and the finger for a point aims at it; the acorn's flight runs from the pouch to the
    /// strike, its drop never sinks into the table; what falls behind the table fades out of sight.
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

        /// <summary>The tallest a stage may stand (the stage tests' bound), its back row's top at the table's back edge.</summary>
        private const float TallestStage = 4.6f;

        /// <summary>
        /// The least of a phone's width the table takes: on a tall phone (19.5:9, 21:9) it is fit by width, on 16:9 the scene's
        /// height clamps it a little (its things still a good deal bigger than on the eight-cell table of before, 2026-12-14).
        /// </summary>
        private const float MinPhoneShare = 0.85f;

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
                Assert.That(top, Is.GreaterThan(r.Acorns.Bottom + (r.Cell * 0.2f)), safe + ": the back row's top stays under the acorns and the test button");
                Assert.That(r.Shelves.Top, Is.GreaterThanOrEqualTo(r.Acorns.Bottom), safe + ": the sky kept clear starts under them");
                Assert.That(r.Shelves.Bottom, Is.LessThan(safe.Top + (safe.Height * 0.66f)), safe + ": the table in the page's upper middle");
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
                Assert.That((r.Hero.Bottom, r.Sling.Bottom, r.Reward.Bottom), Is.EqualTo((floor, floor, floor)), shape + ": Twig, the slingshot and the reward stand on one line");
                Assert.That(floor, Is.LessThanOrEqualTo(r.Hint.Top), shape + ": over the hint");
                Assert.That(r.Sling.Top, Is.GreaterThan(feet), shape + ": in front of the table's feet");
                Assert.That(r.Hero.Right, Is.LessThan(r.Sling.Left), shape + ": Twig at the left");
                Assert.That(r.Reward.Left, Is.GreaterThan(r.Sling.Right), shape + ": the reward at the right");
                Assert.That(r.Hero.Left, Is.GreaterThanOrEqualTo(safe.Left), shape);
                Assert.That(r.Reward.Right, Is.LessThanOrEqualTo(safe.Right), shape);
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
        public void APull_AimsAtAViewPlanePoint_AndTheFingerForAPointAimsAtIt()
        {
            foreach ((SlingshotRegions r, Box safe, _, _) in Pages())
            {
                (float ox, float oy) = SlingshotPhysicsLook.Pouch(r);
                (float sx, float sy) = SlingshotLook.Pouch(r.Sling, 0f);
                Assert.That(SlingshotPhysicsLook.ToScreen(r, ox, oy), Is.EqualTo((sx, sy)).Using<(float, float)>(Near), "the pull is measured from the pouch on the page");

                // Every point over the table and up to the tallest stage: the finger for it aims back at it, and shoots.
                for (float tu = 0.2f; tu <= SlingshotPhysicsLook.TableWidth - 0.2f; tu += 0.8f)
                {
                    for (float tv = 0f; tv <= TallestStage; tv += 0.5f)
                    {
                        (float fx, float fy) = SlingshotPhysicsLook.FingerFor(r, tu, tv);
                        var pull = SlingshotPhysicsLook.Pull(r, fx, fy);
                        Assert.That((pull.TargetX, pull.TargetY), Is.EqualTo((tu, tv)).Using<(float, float)>(Near), safe + " at " + tu + ", " + tv);
                        Assert.That(pull.Shoots, Is.True);
                        Assert.That(pull.Strength, Is.InRange(0f, 1f));
                        (float pu, float pv) = SlingshotPhysicsLook.ToWorld(r, pull.PouchX, pull.PouchY);
                        Assert.That((pu, pv), Is.EqualTo(SlingshotPhysicsLook.ToWorld(r, fx, fy)).Using<(float, float)>(Near), "the pouch follows the finger");
                    }
                }

                // Down and to the right aims up and to the left; a full pull reaches over the tallest stage; a short one does not shoot.
                (float dx, float dy) = SlingshotPhysicsLook.ToScreen(r, ox + 3f, oy - 3f);
                var full = SlingshotPhysicsLook.Pull(r, dx, dy);
                Assert.That(full.Strength, Is.EqualTo(1f).Within(1e-4f));
                Assert.That(full.TargetX, Is.LessThan(SlingshotPhysicsLook.PouchX));
                Assert.That(full.TargetY, Is.GreaterThan(0f));
                (float ux, float uy) = SlingshotPhysicsLook.ToScreen(r, ox, oy - 5f);
                Assert.That(SlingshotPhysicsLook.Pull(r, ux, uy).TargetY, Is.EqualTo(SlingshotPhysicsLook.SkyTop).Within(Close), "straight down, as far as it goes, aims at the sky's top");
                (float qx, float qy) = SlingshotPhysicsLook.ToScreen(r, ox, oy - (SlingshotPhysicsLook.MinPull * 0.5f));
                Assert.That(SlingshotPhysicsLook.Pull(r, qx, qy).Shoots, Is.False);

                // Where the band is taken: round the slingshot, clear of the scene's own touch target.
                Box pullArea = SlingshotPhysicsLook.PullArea(r);
                Assert.That(pullArea.Contains(sx, sy), Is.True);
                Assert.That(pullArea.Top, Is.GreaterThan(SlingshotPhysicsLook.ShelvesArea(r).Bottom));
                Assert.That(pullArea.Within(safe), Is.True, safe.ToString());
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
            Assert.That(scale0, Is.EqualTo(1f));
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

        [Test]
        public void TheSpentAcorn_BouncesOff_AndDropsToTheGroundInFrontOfTheTable_NeverIntoIt()
        {
            foreach ((float x, float y, float z) in new[] { (2f, 0.4f, 0.2f), (SlingshotPhysicsLook.TableWidth - 0.6f, 3.1f, 0.9f), (PhysicsView.Mid, 0.1f, -1f), (0.5f, 4f, 1.1f) })
            {
                (float x0, float y0, float z0, float alpha0, _) = SlingshotPhysicsLook.Spent(x, y, z, 0f);
                Assert.That((x0, y0, z0), Is.EqualTo((x, y, z)).Using<(float, float, float)>(Near3), "it starts where it struck");
                Assert.That(alpha0, Is.EqualTo(1f));
                float total = SlingshotPhysicsLook.SpentSeconds(y);
                for (float t = 0f; t <= total; t += 0.01f)
                {
                    (float sx, float sy, float sz, _, _) = SlingshotPhysicsLook.Spent(x, y, z, t);
                    bool overTheTable = sz > PhysicsView.Front - 0.12f && sx > -0.12f && sx < SlingshotPhysicsLook.TableWidth + 0.12f;
                    Assert.That(!overTheTable || sy >= Math.Min(y, 0.12f) - Close, Is.True, "never sinks into the table (" + t + ")");
                }

                (float ex, float ey, float ez, float ealpha, _) = SlingshotPhysicsLook.Spent(x, y, z, total - (SlingshotPhysicsLook.DropLinger / 2f));
                Assert.That(ez, Is.LessThan(PhysicsView.Front), "it lies in front of the table");
                Assert.That(ey, Is.EqualTo(SlingshotPhysicsLook.FloorY + SlingshotPhysicsLook.DropRadius).Within(Close), "on the ground");
                Assert.That(ealpha, Is.InRange(0.01f, 0.99f), "fading");
                Assert.That(SlingshotPhysicsLook.Spent(x, y, z, total + 0.01f).Alpha, Is.EqualTo(0f), "then it is gone");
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

        [Test]
        public void AMissedAcorn_FliesOnIntoTheScene_AndFadesAway_NeverBouncingOffThinAir()
        {
            const float U0 = SlingshotPhysicsLook.PouchX, V0 = -8f, Depth0 = -6.4f;
            (float sx, float sy, float sz) = (4.1f, 4.4f, 1.5f);
            (float x1, float y1, float z1, _, float alpha1) = SlingshotPhysicsLook.FlightOn(U0, V0, Depth0, sx, sy, sz, 1f);
            Assert.That((x1, y1, z1), Is.EqualTo((sx, sy, sz)).Using<(float, float, float)>(Near3), "it carries on from the point it was aimed at");
            Assert.That(alpha1, Is.EqualTo(1f));
            (float pu, _, float pd) = PhysicsView.Project(sx, sy, sz);
            float lastDepth = pd, lastU = pu, lastAlpha = 1f;
            for (float t = 1.05f; t < 1f + SlingshotPhysicsLook.MissCarry; t += 0.05f)
            {
                (float x, float y, float z, float scale, float alpha) = SlingshotPhysicsLook.FlightOn(U0, V0, Depth0, sx, sy, sz, t);
                (float u, _, float depth) = PhysicsView.Project(x, y, z);
                Assert.That(depth, Is.GreaterThan(lastDepth), "on into the scene, never back toward the viewer (" + t + ")");
                Assert.That(u, Is.GreaterThan(lastU), "on along its way across (" + t + ")");
                Assert.That(alpha, Is.LessThan(lastAlpha), "fading");
                Assert.That(scale, Is.LessThan(SlingshotPhysicsLook.AcornFar), "smaller still, farther in");
                (lastDepth, lastU, lastAlpha) = (depth, u, alpha);
            }

            Assert.That(SlingshotPhysicsLook.FlightOn(U0, V0, Depth0, sx, sy, sz, 1f + SlingshotPhysicsLook.MissCarry).Alpha, Is.EqualTo(0f), "then it is gone");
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
