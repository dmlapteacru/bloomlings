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
    /// <summary>Rooftop Romance's page (the owner's scene and README of 2026-12-18): his layers and their rule, the scene scaled as a whole, the appearance, the night, the page's parts, the pictures.</summary>
    public class RooftopRomanceLookTests
    {
        private static IEnumerable<(RooftopRegions R, Box Screen, Box Safe, float U)> Pages()
        {
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1080f, 2520f, 120f, 70f), (1536f, 2048f, 48f, 32f) })
            {
                var screen = new Box(0f, 0f, w, h);
                var safe = new Box(0f, top, w, h - bottom);
                float u = DesignTokens.ScaleFor(w, h);
                yield return (RooftopRomanceLook.Page(screen, safe, u), screen, safe, u);
            }
        }

        private static RooftopLayer Layer(string id) => RooftopScene.Layers.Single(l => l.Id == id);

        [Test]
        public void TheScene_IsTheOwners_InZOrder_WithHisSteps()
        {
            Assert.That(RooftopScene.Width == 862f && RooftopScene.Height == 1825f, Is.True, "the owner's 862 x 1825");
            Assert.That(RooftopScene.Steps, Is.EqualTo(RooftopPlan.LastStep + 1), "his 20 steps are the rules'");
            Assert.That(RooftopScene.Layers.Length, Is.EqualTo(33));
            Assert.That(RooftopScene.Layers[0].Id == "day_0" && RooftopScene.Layers[1].Id == "night_1", Is.True, "the day, then the night under every object");
            Assert.That(RooftopScene.Layers.Take(2).All(l => l.Background) && RooftopScene.Layers.Skip(2).All(l => !l.Background), Is.True);
            for (int step = 1; step <= RooftopPlan.LastStep; step++)
            {
                Assert.That(RooftopScene.Of(step).Any(), Is.True, "every step brings something: " + step);
            }

            Assert.That(RooftopScene.Of(1).Count(), Is.EqualTo(3), "three lanterns at once");
            Assert.That(RooftopScene.Of(16).Count(), Is.EqualTo(7), "seven petals at once");
            Assert.That(Layer("table_14").Until, Is.EqualTo(RooftopScene.LinenStep));
            Assert.That(Layer("night_1").Step, Is.EqualTo(RooftopScene.NightStep));
            Assert.That(Layer("chair_13").Flip && !Layer("chair_12").Flip, Is.True, "the second chair mirrored");
            Assert.That(RooftopScene.Leaving(RooftopScene.LinenStep).Single().Id, Is.EqualTo("table_14"));
            foreach (RooftopLayer l in RooftopScene.Layers)
            {
                Assert.That(l.Shadow == 0 == (l.ShadowPicture == null), Is.True, l.Id + ": a shadow picture for every radius");
            }
        }

        [Test]
        public void ALayer_ShowsByTheOwnersRule_TheTableUnderTheLinenWhileItAppears()
        {
            RooftopLayer table = Layer("table_14"), linen = Layer("linen_15"), night = Layer("night_1"), day = Layer("day_0");
            Assert.That(day.Visible(0) && day.Visible(19), Is.True);
            Assert.That(!table.Visible(8) && table.Visible(9) && !table.Visible(10) && !table.Visible(19), Is.True, "the table from step 9 until 10");
            Assert.That(!linen.Visible(9) && linen.Visible(10) && linen.Visible(19), Is.True);
            Assert.That(!night.Visible(16) && night.Visible(17), Is.True);
            Assert.That(RooftopRomanceLook.Shown(table, 10, 0.1f), Is.True, "kept while the linen appears");
            Assert.That(RooftopRomanceLook.Shown(table, 10, RooftopRomanceLook.AppearSeconds + 0.01f), Is.False, "hidden once it has");
            Assert.That(RooftopRomanceLook.Shown(table, 10, -1f), Is.False, "at once on loading");
            Assert.That(RooftopRomanceLook.Shown(table, 11, 0.1f), Is.False);
        }

        [Test]
        public void AnObject_Appears_InTheOwners480ms_FromHisKeys()
        {
            Assert.That(RooftopRomanceLook.AppearSeconds == 0.48f && RooftopRomanceLook.NightSeconds == 0.95f, Is.True);
            (float a0, float s0, float up0) = RooftopRomanceLook.Appear(0f);
            Assert.That(a0 == 0f && s0 == 0.8f && up0 == 16f, Is.True, "from nothing, 0.80, 16 px up");
            Assert.That(RooftopRomanceLook.Appear(RooftopRomanceLook.AppearSeconds), Is.EqualTo((1f, 1f, 0f)), "settled");
            float peak = Enumerable.Range(0, 49).Select(i => RooftopRomanceLook.Appear(i * 0.01f).Scale).Max();
            Assert.That(peak, Is.EqualTo(1.04f).Within(0.005f), "over to 1.04 on the way");
            Assert.That(RooftopRomanceLook.EaseOut(0.5f), Is.GreaterThan(0.5f), "eased out");
            (float px, float py) = RooftopRomanceLook.Pivot(new Box(100f, 200f, 300f, 400f));
            Assert.That(px == 200f && py == 392f, Is.True, "about (0.5, 0.96) of its box");
            Assert.That(RooftopRomanceLook.Busy(3, 0.3f) && !RooftopRomanceLook.Busy(3, 0.5f), Is.True, "the purchase waits 0.48 s");
            Assert.That(RooftopRomanceLook.Busy(RooftopScene.NightStep, 0.9f) && !RooftopRomanceLook.Busy(RooftopScene.NightStep, 1f), Is.True, "the night's 0.95 s");
            Assert.That(RooftopRomanceLook.Fade(0f, 1f) == 0f && RooftopRomanceLook.Fade(1f, 1f) == 1f, Is.True);
            float low = Enumerable.Range(0, 40).Select(i => RooftopRomanceLook.Sketch(i * 0.05f)).Min();
            float high = Enumerable.Range(0, 40).Select(i => RooftopRomanceLook.Sketch(i * 0.05f)).Max();
            Assert.That(low >= RooftopRomanceLook.SketchLow - 1e-4f && high <= RooftopRomanceLook.SketchHigh + 1e-4f && high - low > 0.1f, Is.True, "the sketch breathing");
        }

        [Test]
        public void TheScene_IsScaledAsAWhole_FullWidthOnAPhone_AndThePagesPartsFitTheSafeArea()
        {
            foreach ((RooftopRegions r, Box screen, Box safe, float u) in Pages())
            {
                string at = screen.ToString();
                Assert.That(r.Scene.Width / r.Scene.Height, Is.EqualTo(RooftopScene.Width / RooftopScene.Height).Within(1e-4f), at + ": never stretched");
                Assert.That(r.Scene.Bottom, Is.EqualTo(screen.Bottom).Within(0.5f), at + ": on the screen's bottom");
                Assert.That(r.Scene.Within(screen.Inset(-0.5f)), Is.True, at + ": never cropped");
                if (screen.Height / screen.Width >= RooftopScene.Height / RooftopScene.Width)
                {
                    Assert.That(r.Scene.Width, Is.EqualTo(screen.Width).Within(0.5f), at + ": the full width on a narrow screen");
                }
                else
                {
                    Assert.That(r.Scene.Height, Is.EqualTo(screen.Height).Within(0.5f), at + ": whole on a wider one");
                }

                foreach (Box b in new[] { r.Info, r.Close, r.Logo, r.Bar, r.Hearts, r.Timer, r.Caption, r.Again })
                {
                    Assert.That(b.Within(safe), Is.True, at + " " + b);
                }

                Assert.That(r.Info.Right < r.Logo.Left && r.Logo.Right < r.Close.Left && r.Logo.Bottom < r.Bar.Top && r.Bar.Bottom < r.Timer.Top, Is.True, at + ": the header, the bar, the time");
                Assert.That(r.Hearts.Left > r.Bar.Right && System.Math.Abs(r.Hearts.CenterY - r.Bar.CenterY) < 0.5f, Is.True, at + ": the hearts' plaque beside the bar (the owner's)");
                Assert.That(r.Caption.Bottom < r.Again.Top, Is.True, at + ": the caption over the start over");

                // The hand where each step's piece goes: in the safe area, under the bar's row, over the caption.
                for (int step = 1; step <= RooftopPlan.LastStep; step++)
                {
                    (Box circle, Box pill, bool left, Box touch) = RooftopRomanceLook.Marker(r, step);
                    Assert.That(touch.Within(safe), Is.True, at + " step " + step + ": " + touch);
                    Assert.That(circle.Top > System.Math.Max(r.Timer.Bottom, r.Hearts.Bottom) && circle.Bottom <= r.Caption.Top + 0.5f, Is.True, at + " step " + step);
                    Assert.That(circle.Width, Is.EqualTo(RooftopRomanceLook.MarkerSize * u).Within(0.01f));
                    Assert.That(left ? pill.Right <= circle.CenterX + 0.5f : pill.Left >= circle.CenterX - 0.5f, Is.True, at + ": the price beside it");
                    (Box heart, Box count) = RooftopRomanceLook.PillParts(circle, pill, left);
                    Assert.That(heart.Within(pill.Inset(-1f)) && count.Left >= heart.Right, Is.True, at + " step " + step + ": the heart, then the price");
                }

                RooftopLayer lantern = Layer("lantern_2");
                Box box = RooftopRomanceLook.Layer(r, lantern);
                Assert.That(box.Left, Is.EqualTo(r.Scene.Left + (lantern.X * r.Scale)).Within(0.01f));
                Assert.That(box.Height, Is.EqualTo(lantern.H * r.Scale).Within(0.01f));
                Box shadow = RooftopRomanceLook.Shadow(r, lantern);
                Assert.That(shadow.Left < box.Left && shadow.Right > box.Right && shadow.CenterY > box.CenterY, Is.True, at + ": the shadow round it, moved down");
                Assert.That(shadow.CenterY - box.CenterY, Is.EqualTo(lantern.Shadow * r.Scale).Within(0.5f), at + ": down by its radius");
            }
        }

        [Test]
        public void TheHand_StandsOnTheNextPiece_PopsIn_AndTaps()
        {
            (float lx, float ly) = RooftopRomanceLook.Anchor(1);
            RooftopLayer middle = Layer("lantern_3");
            Assert.That(lx == middle.X + (middle.W / 2f) && ly == middle.Y + (middle.H / 2f), Is.True, "the lanterns spread along the balustrade: the middle one");
            (float tx, float ty) = RooftopRomanceLook.Anchor(9);
            RooftopLayer table = Layer("table_14");
            Assert.That(tx == table.X + (table.W / 2f) && ty == table.Y + (table.H / 2f), Is.True, "the table's middle");
            Assert.That(RooftopRomanceLook.Anchor(RooftopScene.NightStep), Is.EqualTo(RooftopRomanceLook.NightAnchor), "the night over the town");
            Assert.That(RooftopRomanceLook.MarkerPop(-0.1f), Is.EqualTo(0f));
            Assert.That(Enumerable.Range(0, 32).Select(i => RooftopRomanceLook.MarkerPop(i * 0.01f)).Max(), Is.GreaterThan(1f), "a little past full");
            Assert.That(RooftopRomanceLook.MarkerPop(1f), Is.EqualTo(1f));
            Assert.That(Enumerable.Range(0, 120).Select(i => RooftopRomanceLook.FingerTap(i * 0.01f)).Max(), Is.GreaterThan(0.03f), "the finger taps");
            (Box icon, Box count, Box plus) = RooftopRomanceLook.Hearts(new Box(800f, 400f, 1014f, 486f));
            Assert.That(icon.CenterX < count.Left && plus.Right > count.Right, Is.True, "the plaque: the heart, the count, the plus at its end");
        }

        [Test]
        public void TheBar_HoldsOnlyChests_AndAChestsTooltip_HangsUnderIt_WithItsPrizesInARow()
        {
            foreach ((RooftopRegions r, Box screen, Box safe, float u) in Pages())
            {
                CheckpointTrack track = RooftopRomanceLook.Track();
                ProgressBarParts parts = ProgressBarLook.Parts(r.Bar);
                var chests = RooftopRomanceLook.Chests(parts, track, track.Offset(0, 10f));
                Assert.That(chests.Select(c => c.Chapter), Is.EqualTo(new[] { 0, 3 }), screen + ": the next chapter's chest alone and the grand chest (the owner's one in view)");
                Assert.That(chests[0].Box.CenterX, Is.EqualTo(parts.X(0.5f)).Within(0.5f), screen + ": in the middle of the bar");
                Assert.That(RooftopRomanceLook.Chests(parts, track, track.Offset(1, 10f)).Select(c => c.Chapter), Is.EqualTo(new[] { 1, 3 }), screen + ": the opened one gone left, the next in its place");
                Assert.That(RooftopRomanceLook.Chests(parts, track, track.Offset(3, 10f)).Select(c => c.Chapter), Is.EqualTo(new[] { 2, 3 }), screen + ": the last chapter's chest stays by the grand one");
                Assert.That(chests.Last().Box.Right, Is.EqualTo(parts.Final.Right).Within(0.01f));
                for (int chapter = 0; chapter < RooftopPlan.Chapters.Count; chapter++)
                {
                    int prizes = RooftopRomanceLook.Prizes(chapter).Count;
                    Assert.That(prizes, Is.GreaterThan(0));
                    Box chest = chests.Last().Box;
                    RooftopTipRegions t = RooftopRomanceLook.Tip(r, chest, prizes, chapter == 3 ? 2 : 1, 500f * u);
                    string at = screen + " chest " + chapter;
                    Assert.That(t.Bubble.Within(safe), Is.True, at + ": in the safe area");
                    Assert.That(t.Bubble.Top > chest.CenterY && t.TailX >= t.Bubble.Left && t.TailX <= t.Bubble.Right, Is.True, at + ": under the chest, its tail on it");
                    Assert.That(t.Icons.Length == prizes && t.Pluses.Length == prizes - 1, Is.True, at + ": the prizes joined by +");
                    Assert.That(t.Icons.All(b => b.Within(t.Bubble)) && t.Title.Bottom <= t.Icons[0].Top, Is.True, at + ": the title over the prizes");
                    for (int i = 0; i + 1 < prizes; i++)
                    {
                        Assert.That(t.Icons[i].Right < t.Pluses[i].Left && t.Pluses[i].Right < t.Icons[i + 1].Left, Is.True, at + ": icon, +, icon");
                    }
                }
            }

            Assert.That(RooftopRomanceLook.Prizes(3).Count, Is.GreaterThan(RooftopRomanceLook.Prizes(0).Count), "the grand chest holds the most");
        }

        [Test]
        public void TheHands_OfEveryBuildablePiece_StandApart_InTheSafeArea()
        {
            var random = new System.Random(11);
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1536f, 2048f, 48f, 32f) })
            {
                var screen = new Box(0f, 0f, w, h);
                Box safe = ScreenLayout.SafeArea(w, h, new Insets(top, bottom));
                RooftopRegions r = RooftopRomanceLook.Page(screen, safe, DesignTokens.ScaleFor(w, h));
                for (int run = 0; run < 30; run++)
                {
                    var game = new RooftopRomanceGame(0, RooftopPlan.Total);
                    while (!game.Finished)
                    {
                        var markers = RooftopRomanceLook.Markers(r, game.Available);
                        Assert.That(markers.Select(m => m.Step), Is.EqualTo(game.Available), "one hand a buildable piece");
                        for (int i = 0; i < markers.Count; i++)
                        {
                            Assert.That(markers[i].Touch.Within(safe.Inset(-1f)), Is.True, w + "x" + h + ": hand " + markers[i].Step + " in the safe area");
                            for (int j = i + 1; j < markers.Count; j++)
                            {
                                Box a = markers[i].Touch, b = markers[j].Touch;
                                Assert.That(a.Left < b.Right && b.Left < a.Right && a.Top < b.Bottom && b.Top < a.Bottom, Is.False,
                                    w + "x" + h + ": hands " + markers[i].Step + " and " + markers[j].Step + " apart: " + a + " " + b);
                            }
                        }

                        IReadOnlyList<int> open = game.Available;
                        game.Buy(open[random.Next(open.Count)]);
                    }
                }
            }
        }

        [Test]
        public void TheFinale_FollowsTheOwnersTable()
        {
            Assert.That(RooftopFinaleLook.Fill(0.9f) == 0f && RooftopFinaleLook.Fill(2.5f) == 1f, Is.True, "the bar fills between 1 and 2.5 s");
            Assert.That(RooftopFinaleLook.Glint(1f) < 0f && RooftopFinaleLook.Glint(1.8f) >= 0f && RooftopFinaleLook.Glint(2.4f) < 0f, Is.True, "the glint sweeps once");
            float top = Enumerable.Range(0, 60).Select(i => RooftopFinaleLook.Pulse(1.9f + (i * 0.01f))).Max();
            Assert.That(top, Is.EqualTo(1.2f).Within(0.01f), "the chest grows to 120 %");
            Assert.That(RooftopFinaleLook.Pulse(1f) == 1f && RooftopFinaleLook.Pulse(2.6f) == 1f, Is.True, "and back");
            Assert.That(RooftopFinaleLook.UiAlpha(2.5f) == 1f && RooftopFinaleLook.UiAlpha(3.2f) == 0f, Is.True, "the interface fades from 2.5 s");
            Assert.That(RooftopFinaleLook.ZoomAt(2.5f), Is.EqualTo(1f));
            Assert.That(RooftopFinaleLook.ZoomAt(4f), Is.EqualTo(1.04f).Within(1e-4f), "a 4 % zoom by 4 s");
            Assert.That(RooftopFinaleLook.Black(4f) == 0f && RooftopFinaleLook.Black(4.4f) == 1f && RooftopFinaleLook.Black(4.55f) == 1f && RooftopFinaleLook.Black(5f) == 0f, Is.True,
                "black in 0.4 s, held 0.2 s, the first frame in 0.4 s");
            Assert.That(RooftopFinaleLook.VideoUp(4.55f) == false && RooftopFinaleLook.VideoUp(4.65f), Is.True, "the first frame under the black's end");
            Assert.That(RooftopFinaleLook.VideoSeconds, Is.EqualTo(RooftopScene.FinaleFrames / RooftopScene.FinaleFps).Within(1e-4f));
            Assert.That(RooftopScene.FinaleFrames == 241 && RooftopScene.FinaleFps == 24f, Is.True, "the owner's 10 s at 24 frames a second");
            Assert.That(RooftopFinaleLook.Frame(-1f) == 0 && RooftopFinaleLook.Frame(1f) == 24 && RooftopFinaleLook.Frame(99f) == RooftopScene.FinaleFrames - 1, Is.True);
            Assert.That(RooftopFinaleLook.FrameName(0) == "rooftop-finale-001" && RooftopFinaleLook.FrameName(240) == "rooftop-finale-241", Is.True);
            Assert.That(RooftopFinaleLook.Blur(0.5f) == 0f && RooftopFinaleLook.Blur(0.9f) == 1f, Is.True, "the last frame held 0.5 s, then blurred");
            Assert.That(RooftopFinaleLook.Enter(RooftopFinaleLook.EnterAt).Alpha == 0f && RooftopFinaleLook.Enter(RooftopFinaleLook.ReadyAt).Scale == 1f
                && RooftopFinaleLook.ReadyAt - RooftopFinaleLook.EnterAt == 1f, Is.True, "the chest comes on in 1 s");
            Assert.That(RooftopFinaleLook.Burst(RooftopFinaleLook.BurstAt + RooftopFinaleLook.BurstSeconds).Alpha, Is.EqualTo(0f).Within(1e-3f), "gone in its light");
            float opened = RooftopFinaleLook.RewardAt(0);
            float open = RooftopFinaleLook.BurstAt + RooftopFinaleLook.BurstSeconds;
            Assert.That(open >= 1.5f && open <= 2f && opened <= open, Is.True, "the chest shaken and opened in 1.5–2 s of the tap, its rewards coming out as it bursts");
            Assert.That(RooftopFinaleLook.RewardAt(1) - opened, Is.EqualTo(0.2f).Within(1e-5f), "the rewards 0.2 s apart");
            IReadOnlyList<HeartWeekPrize> rewards = RooftopFinaleLook.Rewards(RooftopPlan.Grand);
            Assert.That(rewards.Count == 5 && rewards[0].Coins && rewards.Skip(1).All(x => !x.Coins) && rewards.Last().Booster == "bloom_burst", Is.True,
                "by value: the coins, the boosters, Bloom Burst the dearest");
            Assert.That(RooftopFinaleLook.Count(RooftopPlan.Grand), Is.EqualTo(6), "the avatars last, the most valuable");
            Assert.That(RooftopFinaleLook.CollectAt(6), Is.GreaterThan(RooftopFinaleLook.RewardAt(5)), "Collect after them");
        }

        [Test]
        public void TheChestScreen_FitsTheTitleTheRewardsTheAvatarsAndCollect()
        {
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1536f, 2048f, 48f, 32f), (720f, 1280f, 48f, 0f) })
            {
                var screen = new Box(0f, 0f, w, h);
                Box safe = ScreenLayout.SafeArea(w, h, new Insets(top, bottom));
                float u = DesignTokens.ScaleFor(w, h);
                RooftopFinaleRegions f = RooftopFinaleLook.Layout(screen, safe, u, 5, 2);
                string at = w + "x" + h;
                var all = f.Rewards.Concat(f.Avatars).Concat(f.Names).Append(f.Title).Append(f.Pick).Append(f.Collect).Append(f.Chest).Append(f.Hint).Append(f.Skip).ToList();
                Assert.That(all.All(b => b.Within(safe.Inset(-1f))), Is.True, at + ": in the safe area");
                Assert.That(f.Title.Bottom <= f.Rewards[0].Top && f.Rewards[4].Bottom <= f.Pick.Top && f.Pick.Bottom <= f.Avatars[0].Top
                    && f.Names[0].Bottom <= f.Collect.Top, Is.True, at + ": the title, the rewards, the line, the avatars and Collect in a column");
                Assert.That(f.Rewards[0].Top == f.Rewards[2].Top && f.Rewards[3].Top > f.Rewards[0].Bottom, Is.True, at + ": three a row");
                Assert.That(f.Avatars[0].Right < f.Avatars[1].Left && f.Avatars[0].Width > 150f * u, Is.True, at + ": the two side by side, big enough to tap");
                Assert.That(f.Title.Bottom <= f.Chest.Top && f.Chest.Bottom <= f.Hint.Top, Is.True, at + ": the title over the closed chest, the hint under it");
                Assert.That(f.Skip.Right <= safe.Right && f.Skip.Top <= safe.Top + (40f * u), Is.True, at + ": Skip at the top right");
            }

            (Box back, Box front) = RooftopRomanceLook.AvatarPair(new Box(0f, 0f, 100f, 100f));
            Assert.That(back.Left == 0f && back.Top == 0f && front.Right == 100f && front.Bottom == 100f && front.Left < back.Right, Is.True, "one over the other's corner");
            Assert.That(RooftopFinaleLook.Cover(new Box(0f, 0f, 1080f, 2340f), 432, 912).Within(new Box(-60f, -1f, 1140f, 2341f)), Is.True, "the video covers a phone, a sliver lost at its sides");
        }

        [Test]
        public void TheOwnersPictures_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            var pictures = RooftopScene.Layers.Select(l => l.Picture)
                .Concat(RooftopScene.Layers.Where(l => l.ShadowPicture != null).Select(l => l.ShadowPicture!))
                .Append(OwnerPictures.RooftopBubble)
                .Concat(new[] { OwnerPictures.RooftopHand, OwnerPictures.RooftopHeart, OwnerPictures.RooftopChest, OwnerPictures.RooftopGrandChest })
                .Concat(new[] { OwnerPictures.RooftopFinaleStill, OwnerPictures.RooftopFinaleBlur })
                .Distinct()
                .ToList();
            Assert.That(pictures.Count, Is.EqualTo(19 + 18 + 1 + 4 + 2), "the day, the night, 17 objects, 18 shadows, the bubble, the glove, the heart, the two chests and the finale's still and blur");
            foreach (string picture in pictures)
            {
                string file = OwnerPictures.RooftopFile(picture);
                file += file.EndsWith(".jpg", StringComparison.Ordinal) ? string.Empty : ".png";
                Assert.That(File.Exists(Path.Combine(folder, file)), Is.True, file);
                Assert.That(notices, Does.Contain("| `client/Assets/Bloomlings/Art/Decor/Resources/Decor/" + file + "` |"), file);
                Assert.That(source, Does.Contain("`" + file + "`"), file);
                Assert.That(AssetSlots.Has(OwnerPictures.SlotOf(picture)), Is.True, picture);
            }
        }
    }
}
