using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The two challenge pages' look (<see cref="ChallengeLook"/>, <see cref="ChallengeReel"/>; the owner's word of 2026-12-29): everything in its place on every
    /// screen, the video's clips following one another without a jump, the fish's leap from the scene into the bar, the order of what a page shows.
    /// </summary>
    public sealed class ChallengeLookTests
    {
        private const float Step = 1f / 120f;

        private static readonly (float W, float H, float Top, float Bottom)[] Screens = { (1080, 1920, 63, 0), (1080, 2340, 110, 64), (1080, 2520, 120, 70), (1536, 2048, 40, 40), (720, 1280, 40, 0) };

        [Test]
        public void EveryScreen_HoldsBothPages()
        {
            foreach ((float w, float h, float top, float bottom) in Screens)
            {
                var screen = new Box(0f, 0f, w, h);
                var safe = new Box(0f, top, w, h - bottom);
                string on = w + "x" + h;
                LuckyCatchRegions l = ChallengeLook.LuckyCatch(screen, safe);
                Assert.That(new[] { l.Info, l.Close, l.Logo, l.Bar, l.Timer, l.Title, l.Foot }.All(b => b.Within(safe)), on + ": Lucky Catch's header and panel");
                Assert.That(l.Cards.All(c => c.Card.Within(safe) && new[] { c.Icon, c.Text, c.Bar, c.Prize, c.Button }.All(b => b.Within(c.Card))), on + ": its cards");
                Assert.That(l.Cards.All(c => c.Icon.Width > 60f * l.V && c.Icon.Bottom <= c.Text.Top + 1f && c.Text.Bottom <= c.Prize.Top && c.Prize.Bottom <= c.Bar.Top && c.Bar.Bottom <= c.Button.Top), on + ": nothing on a card lies on another thing");
                Assert.That(l.Cards[0].Card.Right < l.Cards[1].Card.Left && l.Cards[1].Card.Right < l.Cards[2].Card.Left, on + ": three beside each other");
                Assert.That(l.Scene.Bottom, Is.GreaterThanOrEqualTo(l.Panel.Top + (40f * l.V)), on + ": the pond reaches under the panel");
                Assert.That(ChallengeLook.ChestPlace(l).Bottom, Is.LessThan(l.Panel.Top + (20f * l.V)), on + ": a chest opens over the pond");
                MovieNightRegions m = ChallengeLook.MovieNight(screen, safe);
                Assert.That(new[] { m.Info, m.Close, m.Logo, m.Timer, m.Title, m.Counter, m.Line }.All(b => b.Within(safe)), on + ": Movie Night's header and panel");
                Assert.That(m.Things.Count == MovieNightGame.Things && m.Things.All(b => b.Within(m.Strip)), on + ": the things on the strip");
                Assert.That(m.Rows.All(c => c.Row.Within(safe) && new[] { c.Icon, c.Text, c.Bar, c.Mark }.All(b => b.Within(c.Row))), on + ": its rows");
                Assert.That(m.Rows.Zip(m.Rows.Skip(1), (a, b) => a.Row.Bottom < b.Row.Top).All(x => x), on + ": one under another");
                Assert.That(m.Scene.Bottom, Is.GreaterThanOrEqualTo(m.Strip.Bottom - (60f * m.V)), on + ": the garden reaches under the strip");
                foreach ((Box scene, float v) in new[] { (l.Scene, l.V), (m.Scene, m.V) })
                {
                    Assert.That(scene.Bottom + (ChallengeLook.FootRows * scene.Width / ChallengeReelData.Width), Is.GreaterThanOrEqualTo(h), on + ": the ground reaches the screen's end once the panel is gone");
                    Assert.That(scene.Left - (scene.Width), Is.LessThanOrEqualTo(0f), on + ": its mirrored sides reach the screen's");
                }
            }
        }

        [Test]
        public void EveryFrameOfBothReels_IsAPictureOfTheApk()
        {
            string? root = TestContext.CurrentContext.TestDirectory;
            while (root != null && !Directory.Exists(Path.Combine(root, "playtest", "herovideo")))
            {
                root = Path.GetDirectoryName(root);
            }

            if (root == null)
            {
                Assert.Ignore("not in the repository");
            }

            foreach (ChallengeReel reel in new[] { ChallengeReelData.LuckyCatch, ChallengeReelData.MovieNight })
            {
                int at = 0;
                foreach (ReelClip clip in reel.Clips)
                {
                    Assert.That(clip.From, Is.EqualTo(at), clip.Name + " follows the one before it");
                    at += clip.Count;
                    Assert.That(clip.Top >= 0 && clip.Bottom <= ChallengeReelData.Height && clip.Top < clip.Bottom, clip.Name);
                    Assert.That(clip.Plate, Is.EqualTo(clip.Top > 0 || clip.Bottom < ChallengeReelData.Height), clip.Name + ": what its frames leave out is on a picture of its own");
                    Assert.That(reel.Plate(clip) == null || File.Exists(Path.Combine(root!, "playtest", "herovideo", reel.Plate(clip) + ".webp")), clip.Name + "'s plate");
                }

                Assert.That(at, Is.EqualTo(reel.Frames));
                Assert.That(Enumerable.Range(0, reel.Frames).All(i => File.Exists(Path.Combine(root!, "playtest", "herovideo", reel.Name(i) + ".webp"))), "every frame's file");
            }
        }

        /// <summary>Plays a scene and checks that within a clip its frames follow one another, and that a clip begins where the one before it ended.</summary>
        private static void Follows(string what, Func<float, ReelPose> at, float seconds, int most, params string[] order)
        {
            var seen = new List<string>();
            ReelPose last = at(0f);
            seen.Add(last.Clip.Name);
            for (float t = Step; t < seconds; t += Step)
            {
                ReelPose now = at(t);
                Assert.That(now.Frame, Is.InRange(0, now.Clip.Count - 1), what);
                if (now.Clip == last.Clip)
                {
                    Assert.That(Math.Abs(now.Frame - last.Frame), Is.LessThanOrEqualTo(most), what + " jumps at " + t);
                }
                else
                {
                    seen.Add(now.Clip.Name);
                    Assert.That(now.Frame, Is.EqualTo(0), now.Clip.Name + " begins with its first frame");
                }

                last = now;
            }

            Assert.That(seen, Is.EqualTo(order), what);
        }

        [Test]
        public void Twig_FishesForEver_AndACatchGoesOnFromWhereverHeIs()
        {
            for (float rest = 0f; rest < 30f; rest += 0.05f)
            {
                (ReelPose pose, ReelPose? over, _) = ChallengeLook.Fishing(-1f, rest);
                Assert.That(pose.Clip.Name == "Rest" && over == null);
            }

            foreach (float rest in new[] { 0f, 0.4f, 1.1f, 1.9f, 2.2f, 2.35f, 7f })
            {
                Assert.That(ChallengeLook.Fishing(0f, rest).Pose.Frame, Is.EqualTo(ChallengeLook.Fishing(-1f, rest).Pose.Frame), "no jump as it begins");
                Follows("the catch after " + rest, t => ChallengeLook.Fishing(t, rest).Pose, ChallengeLook.CalmAt + ChallengeLook.FadeSeconds - 0.01f, 3, "Rest", "Catch", "After");
                Assert.That(ChallengeLook.Fishing(ChallengeLook.RunUp - 0.001f, rest).Pose.Frame, Is.EqualTo(48), "the frame before the catch in his video");
            }

            (_, ReelPose? calm, float almost) = ChallengeLook.Fishing(ChallengeLook.CalmAt + ChallengeLook.FadeSeconds - 0.001f, 0f);
            Assert.That(calm!.Value.Clip.Name == "Rest" && almost > 0.95f, "and he fishes on");
            Assert.That(ChallengeLook.Fishing(ChallengeLook.CalmAt + 1f, 0f).Pose.Frame, Is.EqualTo(ChallengeLook.Fishing(-1f, 1f + ChallengeLook.CalmPhase).Pose.Frame), "his rest counts on from there");
        }

        [Test]
        public void EachThing_ComesOnceFromWhereverTheHeroesAre_AndStays()
        {
            string[] comes = { "Popcorn", "Drinks", "Reel", "Tickets" };
            for (int thing = 0; thing < MovieNightGame.Things; thing++)
            {
                foreach (float rest in new[] { 0f, 0.9f, 2.3f, 3.6f, 9f })
                {
                    int got = thing + 1;
                    Assert.That(ChallengeLook.Film(got, 0f, rest).Frame, Is.EqualTo(ChallengeLook.Film(thing, -1f, rest).Frame), "no jump as it begins");
                    Follows(comes[thing], t => ChallengeLook.Film(got, t, rest), ChallengeLook.ThingAt + ChallengeLook.ComesFor(thing) + 8f, 5, "Rest" + thing, comes[thing], "Rest" + got);
                }
            }

            var film = new HashSet<int>();
            for (float t = 20f; t < 60f; t += 0.05f)
            {
                film.Add(ChallengeLook.Film(MovieNightGame.Things, t, 0f).Frame);
            }

            Assert.That(film.Count, Is.GreaterThan(4), "watching, they are never still");
        }

        [Test]
        public void TheFish_LeapsFromTheSceneIntoTheBar_AndTurnsBlueOnce()
        {
            Box from = new Box(560f, 420f, 950f, 700f), to = new Box(0f, 330f, 150f, 440f);
            Assert.That(ChallengeLook.Fish(ChallengeLook.FishAt - 0.01f, from, to), Is.Null);
            Assert.That(ChallengeLook.Fish(ChallengeLook.LandAt + 0.01f, from, to), Is.Null);
            (Box Box, float Turn, float Wide, bool Blue)? last = null;
            for (float t = ChallengeLook.FishAt + 0.0001f; t < ChallengeLook.LandAt; t += Step)
            {
                (Box Box, float Turn, float Wide, bool Blue) now = ChallengeLook.Fish(t, from, to)!.Value;
                Assert.That(now.Wide, Is.InRange(0.03f, 1f));
                if (last == null)
                {
                    Assert.That(Math.Abs(now.Box.CenterX - from.CenterX) + Math.Abs(now.Box.CenterY - from.CenterY), Is.LessThan(2f), "it sets out where the video leaves it");
                    Assert.That(now.Wide > 0.99f && !now.Blue && Math.Abs(now.Box.Width - from.Width) < 2f);
                }
                else
                {
                    Assert.That(Math.Abs(now.Box.CenterX - last.Value.Box.CenterX) + Math.Abs(now.Box.CenterY - last.Value.Box.CenterY), Is.LessThan(24f), "no jump at " + t);
                    Assert.That(now.Box.Width, Is.LessThanOrEqualTo(last.Value.Box.Width + 0.01f), "smaller all the way");
                    Assert.That(now.Blue || !last.Value.Blue, "blue once, it stays blue");
                    Assert.That(now.Blue == last.Value.Blue || now.Wide < 0.15f, "it changes its side edge on");
                }

                last = now;
            }

            Assert.That(last!.Value.Blue && last.Value.Wide > 0.99f && Math.Abs(last.Value.Box.CenterX - to.CenterX) < 6f && Math.Abs(last.Value.Box.Width - to.Width) < 6f, "it arrives as the bar's fish");
            for (int i = 0; i < ChallengeLook.Drops; i++)
            {
                for (float t = -1f; t < ChallengeLook.LandAt + 3f; t += 0.02f)
                {
                    (float x, float y, float radius, float alpha) = ChallengeLook.Drop(t, i, from, to);
                    Assert.That(alpha, Is.InRange(0f, 1f));
                    Assert.That(!float.IsNaN(x + y + radius) && !float.IsInfinity(x + y + radius));
                    Assert.That(alpha == 0f || t >= ChallengeLook.FishAt, "no water before the fish");
                }
            }
        }

        [Test]
        public void WhatAPageShows_ComesInItsOrder()
        {
            Assert.That(ChallengeLook.ChestAt, Is.GreaterThanOrEqualTo(ChallengeLook.LandAt + ProgressMotion.Seconds), "the bar is full before its chest leaves it");
            Assert.That(ChallengeLook.NewAt(0), Is.GreaterThan(ChallengeLook.LandAt));
            foreach (int rewards in new[] { 1, 2, 5 })
            {
                Assert.That(ChallengeLook.ChestStays(rewards), Is.GreaterThan(ChestOpening.FetchedBackAt(rewards) + 1f), "a chest's rewards hang a second");
                Assert.That(ChallengeLook.NewAt(rewards), Is.GreaterThan(ChallengeLook.ChestAt + ChestOpening.FetchedBackAt(rewards)), "then the new challenges");
                Assert.That(ChallengeLook.PickFrom(rewards), Is.GreaterThan(ChallengeLook.NewAt(rewards) + ChallengeLook.TurnSeconds));
            }

            for (int card = 0; card < 4; card++)
            {
                Assert.That(ChallengeLook.Turn(-1f, card), Is.EqualTo((1f, false)));
                Assert.That(ChallengeLook.Turn(3f, card).New && ChallengeLook.Turn(3f, card).Wide > 0.999f);
                bool fresh = false;
                for (float t = 0f; t < 1.2f; t += Step)
                {
                    (float wide, bool isNew) = ChallengeLook.Turn(t, card);
                    Assert.That(isNew || !fresh, "turned once");
                    Assert.That(isNew == fresh || wide < 0.12f, "edge on as it changes");
                    fresh = isNew;
                }
            }

            for (int thing = 0; thing < MovieNightGame.Things; thing++)
            {
                Assert.That(ChallengeLook.NextListAt(thing), Is.LessThanOrEqualTo(ChallengeLook.ThingAt + ChallengeLook.ComesFor(thing) + 0.01f), "the next list waits no longer than the thing takes");
                Assert.That(ChallengeLook.ClaimFrom(thing), Is.GreaterThan(ChallengeLook.NextListAt(thing) + ChallengeLook.TurnSeconds));
            }

            Assert.That(ChallengeLook.ThingAt + ChallengeLook.ComesFor((int)MovieThing.Tickets) < ChallengeLook.TwoAt && ChallengeLook.TwoAt < ChallengeLook.OneAt && ChallengeLook.OneAt < ChallengeLook.StartAt, "3, 2, 1, the film");
            Assert.That(ChallengeLook.Countdown(0f), Is.EqualTo((0f, 0f, 0f)));
            Assert.That(ChallengeLook.Countdown(ChallengeLook.StartAt - 0.2f), Is.EqualTo((1f, 1f, 0f)));
        }
    }
}
