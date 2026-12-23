using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;
using Sheet = Bloomlings.Client.UI.Design.DropletPassageSheet;
using Way = Bloomlings.Client.UI.Design.DropletPassage;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Droplet Drop's passage between milestones (the owner's words of 2026-12-23, his choice for the drops "the misted glass"): its moments in
    /// order, time to read it, the next drop soon, its writing, its window with one to five rewards, the glass whole until it is wiped and
    /// clean after it, nothing left at its end, on phones and a tablet, for any stage's number.
    /// </summary>
    public class DropletPassageTests
    {
        private const float Frame = 1f / 60f;

        /// <summary>One passage on one screen.</summary>
        private sealed class Case
        {
            public Case(string name, DropletPassageScene scene, DropletDropRegions page, Box safe, int from)
            {
                (Name, Scene, Page, Safe, From) = (name, scene, page, safe, from);
            }

            public string Name { get; }

            public DropletPassageScene Scene { get; }

            public DropletDropRegions Page { get; }

            public Box Safe { get; }

            public int From { get; }
        }

        private static readonly Lazy<Case[]> s_cases = new Lazy<Case[]>(() => Build().ToArray());

        private static Case[] Cases => s_cases.Value;

        private static DropletPassageWriting Written(int stage) => DropletPassageWriting.Of("Stage " + stage)!;

        /// <summary>The passages out of the first five milestones on the smallest phone's shape, two tall phones and a tablet, their boxes as the page has them, with one to five rewards.</summary>
        private static IEnumerable<Case> Build()
        {
            var bar = new SlingshotPhysicsCheckpoints(DropletBoard.Rewards);
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1080f, 2520f, 120f, 70f), (1536f, 2048f, 48f, 32f) })
            {
                var safe = new Box(0f, top, w, h - bottom);
                float u = DesignTokens.ScaleFor(w, h), cover = Math.Max(w / 1440f, h / 2559f);
                DropletDropRegions r = DropletDropLook.Page(safe, u);
                ProgressBarParts parts = ProgressBarLook.Parts(r.Bar, final: true);
                Box Spot(int k, float first) => k >= bar.Track.Final ? parts.Final : Box.FromCenter(parts.X(bar.Track.At(k, first)), r.Bar.CenterY, parts.Checkpoint, parts.Checkpoint);
                float[] lanes = Enumerable.Range(0, DropletBoard.Lanes).Select(i => DropletDropLook.X(r, i)).ToArray();
                for (int from = 0; from < 5; from++)
                {
                    foreach ((int won, int coming) in new[] { (1, 1), (3, 5), (5, 2), (2, 3), (4, 4) })
                    {
                        var page = new DropletPassageAnchors(w, h, u, Box.FromCenter(w / 2f, h / 2f, 1440f * cover, 2559f * cover), Spot(from, bar.Track.First(from)), Spot(from + 1, bar.Track.First(from + 1)),
                            ProgressBarLook.Plaque(parts, 190f * u), r.Pots[from], lanes, r.HangY - (r.DropHeight * 0.5f), r.DropHeight, r.Timer.Bottom, parts.X(0.5f));
                        yield return new Case(w + "x" + h + ", out of milestone " + (from + 1) + ", " + won + " won, " + coming + " next", new DropletPassageScene(page, Written(from + 2), won, coming), r, safe, from);
                    }
                }
            }
        }

        /// <summary>The passages with one reward: a screen and a milestone each.</summary>
        private static IEnumerable<Case> Plain => Cases.Where(c => c.Scene.At.Won == 1);

        private static bool Inside(Box inner, Box outer, float by = 0.5f) => inner.Left >= outer.Left - by && inner.Right <= outer.Right + by && inner.Top >= outer.Top - by && inner.Bottom <= outer.Bottom + by;

        private static bool Apart(Box a, Box b) => a.Right <= b.Left + 0.5f || b.Right <= a.Left + 0.5f || a.Bottom <= b.Top + 0.5f || b.Bottom <= a.Top + 0.5f;

        // ---- Its moments ------------------------------------------------------------------------------------------------

        [Test]
        public void TheMoments_ComeInOrder_AndTheNextDropMayFallSoon_WhateverTheRewards()
        {
            foreach (int stage in new[] { 2, 6, 10, 12, 250 })
            {
                for (int won = 1; won <= RewardRow.Most; won++)
                {
                    for (int coming = 1; coming <= RewardRow.Most; coming++)
                    {
                        var at = new DropletPassageTimes(won, coming, Written(stage));
                        string what = "into stage " + stage + ", " + won + " won, " + coming + " next";
                        float more = DropletPassageTimes.RestMore * Math.Max(0, coming - 2), seen = won == 1 ? 0f : DropletPassageTimes.Hang + ((DropletPassageTimes.FanGap + DropletPassageTimes.Gap) * (won - 1));
                        Assert.That(at.Taps - DropletPassageTimes.Hold, Is.InRange(1.8f, 2.5f + more + seen), what + ": the next drop at most 2.5 s after the first motion, later only by the time more rewards take to be seen and read");
                        float risen = at.Burst + 0.15f;
                        Assert.That(at.Come - at.Written, Is.GreaterThan(0.85f + more), what + ": the words stand still long enough to be read");
                        Assert.That(at.Come - risen, Is.GreaterThan(0.63f + more), what + ": and so do all the rewards with them");
                        Assert.That(at.Bow2 - risen, Is.GreaterThan(0.88f + more), what + ": the rewards stand on while the leaf wipes the words away");
                        float[] order = { DropletPassageTimes.Hold, at.Out, at.Out + at.Rise, at.First, at.Land + 0.001f, at.Turn, at.Zone, at.Covered, at.Come, at.Over1, at.Bow2, at.Over2, at.Seconds };
                        Assert.That(order.Zip(order.Skip(1), (a, b) => b - a).All(d => d > 0f), Is.True, what + ": in order");
                        Assert.That(at.Breath, Is.InRange(at.Land - 0.051f, at.Land), what + ": the breath as the last reward is all but there");
                        Assert.That(won == 1 || at.Leave - (at.Out + at.Rise + at.Fly + (DropletPassageTimes.FanGap * (won - 1))) >= 0.269f, Is.True, what + ": several hang together before the first leaves");
                        Assert.That(at.Rise, Is.GreaterThanOrEqualTo((3f * Frame) - 1e-4f), what + ": a reward is seen coming out of the pot for three frames");
                        Assert.That(at.Go >= at.Breath && at.Go < at.Write && at.Written - 0.01f <= at.Drop && at.Drop < at.Burst, Is.True, what + ": the writing");
                        Assert.That(at.Burst - at.Written, Is.InRange(0.085f, 0.11f), what + ": the window opens a moment after the number is written");
                        Assert.That(at.Covered, Is.LessThan(at.Burst), what + ": the glass shut while the next milestone comes on");
                        Assert.That(Way.Check(at, at.Land - 0.001f), Is.EqualTo(0f), what + ": no check before the last reward lands");
                        Assert.That(Way.Check(at, at.Zone), Is.EqualTo(1f).Within(0.001f), what + ": whole before its clear place mists over");
                        Assert.That(at.Turn + DropletPassageTimes.TurnFor, Is.LessThan(at.Zone), what + ": and the plaque turned");
                        Assert.That(Way.Count(at, at.First), Is.EqualTo(1f), what + ": the checkpoint's old count until the first reward lands");
                        Assert.That(Way.Count(at, at.First + 0.08f), Is.EqualTo(0f), what + ": gone with it");
                        Assert.That(Enumerable.Range(0, 90).Select(i => Way.Count(at, at.First + (i * 0.001f))).All(k => k == 0f || k >= 0.59f), Is.True, what + ": never a speck");
                        Assert.That(Enumerable.Range(0, won).All(i => Way.Landed(at, at.First + (DropletPassageTimes.Gap * i) + 0.001f) == i + 1 && Way.Landed(at, at.First + (DropletPassageTimes.Gap * i) - 0.001f) == i), Is.True, what + ": counted in one by one");
                        Assert.That(Enumerable.Range(0, won - 1).All(i => Way.Bump(at, at.First + (DropletPassageTimes.Gap * i) + 0.035f) > 1.15f), Is.True, what + ": the checkpoint bumps for each");
                        Assert.That(Way.Bump(at, at.First), Is.EqualTo(1f).Within(0.001f));
                    }
                }
            }
        }

        [Test]
        public void ThePageItself_BeginsAndEndsAsItStands()
        {
            foreach (Case c in Cases)
            {
                DropletPassageScene s = c.Scene;
                float end = s.At.Seconds;
                Assert.That(Way.Pot(s.At, 0f), Is.EqualTo((1f, 1f)));
                Assert.That(Way.Turn(s.At, 0f), Is.EqualTo((1f, false)));
                Assert.That(Way.Pot(s.At, end), Is.EqualTo((1f, 1f)), c.Name);
                (float tall, bool next) = Way.Turn(s.At, end);
                Assert.That(next, Is.True);
                Assert.That(tall, Is.EqualTo(1f).Within(0.001f));
                (float light, float scale) = s.Answer(end);
                Assert.That((light, Math.Round(scale, 3)), Is.EqualTo((0f, 1d)), c.Name + ": the next checkpoint at rest");
                Assert.That(s.AnswersAt, Is.InRange(s.At.Come, s.At.Bow2), c.Name + ": it answers as the leaf uncovers it, the window still standing");
                Assert.That(s.Counted(s.CountsAt), Is.EqualTo(0f));
                Assert.That(s.Counted(s.At.Seconds), Is.EqualTo(1f), c.Name + ": the next milestone's points all on the bar");
                Assert.That(DropletPassageLeaf.Side(s.Leaf.Pose(s.CountsAt + Frame)!.Value, s.Page.Count, s.Page.Next.CenterY), Is.LessThan(0f), c.Name + ": they count up behind the leaf");
                float pot = 0f;
                for (float t = 0f; t < end; t += Frame)
                {
                    float y = Way.Pot(s.At, t).Y;
                    Assert.That(Math.Abs(y - Way.Pot(s.At, t - Frame).Y), Is.LessThan(0.115f), c.Name + ": the pot gives over some frames, at " + t);
                    pot = Math.Max(pot, 1f - y);
                    Assert.That(s.PotLight(t), Is.InRange(0f, 1f));
                }

                Assert.That(pot, Is.GreaterThan(0.12f), c.Name + ": but it gives");
                Assert.That(s.PotLight(0f) + s.PotLight(end), Is.EqualTo(0f), c.Name);
                for (int lane = 0; lane < DropletBoard.Lanes; lane++)
                {
                    Assert.That(s.Hanging(lane, 0f), Is.EqualTo(1f));
                    Assert.That(s.Hanging(lane, s.At.Come), Is.LessThan(0.01f), c.Name + ": lane " + lane + " bare as the leaf uncovers it");
                    Assert.That(s.Hanging(lane, s.At.Taps + 0.0001f), Is.EqualTo(1f).Within(0.01f), c.Name + ": and its new drop whole once it may fall");
                    Assert.That(s.Hanging(lane, end), Is.EqualTo(1f).Within(0.001f));
                }

                Assert.That(s.Hanging(DropletPassageScene.PenLane, s.At.Write), Is.EqualTo(0f), c.Name + ": the drop that writes is off its branch");
                Assert.That(s.Shake(c.Page.StartHits[0].CenterX, c.Page.RowYs[0], end), Is.EqualTo(0f));
            }
        }

        // ---- Its places -------------------------------------------------------------------------------------------------

        [Test]
        public void TheWords_TheWindow_AndAnyRewards_FitEveryScreen_ForAnyStage()
        {
            foreach (Case c in Cases)
            {
                foreach (int stage in Enumerable.Range(2, 19).Concat(new[] { 250 }))
                {
                    DropletPassageWriting writing = Written(stage);
                    var s = new DropletPassagePlaces(c.Scene.Page, writing, c.Scene.Places.Rewards);
                    float u = s.Unit;
                    string what = c.Name + ", \"Stage " + stage + "\"";
                    var line = new Box(s.LineLeft, s.LineY - s.Em, s.LineLeft + (writing.Width * s.Em), s.LineY + (0.32f * s.Em));
                    Assert.That(line.CenterX, Is.EqualTo(s.Width / 2f).Within(0.5f), what);
                    Assert.That(line.Left >= 60f * u && line.Right <= s.Width - (60f * u), Is.True, what + ": the letters clear of the screen's edges");
                    Assert.That(s.Em, Is.GreaterThan(120f * u), what + ": and big");
                    Assert.That(line.Top, Is.GreaterThan(c.Page.Bar.Bottom), what + ": under the bar");
                    var window = Box.FromCenter(s.WindowX, s.WindowY, s.WindowAcross * 2f, s.WindowDown * 2f);
                    var words = Box.FromCenter(s.WindowX, s.WordsY, s.Width * 0.8f, DropletPassagePlaces.WordsSize * u);
                    Assert.That(words.Top, Is.GreaterThan(s.LineY), what + ": \"Next reward\" under the letters' line");
                    Assert.That(words.Bottom, Is.LessThanOrEqualTo(window.Top + (4f * u)), what + ": and over the window");
                    Assert.That(Inside(window, new Box(20f * u, c.Safe.Top, s.Width - (20f * u), c.Safe.Bottom)), Is.True, what + ": the window on the screen: " + window);
                    RewardPlace[] slots = s.Slots();
                    Assert.That(slots.Length, Is.EqualTo(s.Rewards));
                    for (int i = 0; i < slots.Length; i++)
                    {
                        Assert.That(Inside(slots[i].Icon, window, 0f), Is.True, what + ": reward " + i + " in the window");
                        Assert.That(InWindow(s, slots[i].Icon.CenterX, slots[i].Icon.Top) && InWindow(s, slots[i].Count.CenterX - (0.3f * slots[i].Icon.Width), slots[i].Count.Bottom) && InWindow(s, slots[i].Count.CenterX + (0.3f * slots[i].Icon.Width), slots[i].Count.Bottom), Is.True, what + ": reward " + i + " and its count inside its round");
                        for (int j = i + 1; j < slots.Length; j++)
                        {
                            Assert.That(Apart(slots[i].Icon, slots[j].Icon) && Apart(slots[i].Count, slots[j].Count), Is.True, what + ": " + i + " and " + j + " apart");
                        }
                    }

                    Assert.That(s.Bow(s.Width / 2f), Is.GreaterThan(s.LineY + (0.3f * s.Em)), what + ": the first bow wipes the letters");
                }
            }
        }

        private static bool InWindow(DropletPassagePlaces s, float x, float y) =>
            Math.Pow(Math.Abs((x - s.WindowX) / s.WindowAcross), s.WindowPower) + Math.Pow(Math.Abs((y - s.WindowY) / s.WindowDown), s.WindowPower) < 1d;

        [Test]
        public void TheRewards_ComeUpInTheWindow_StandWhereTheyBelong_AndGoWithIt()
        {
            foreach (Case c in Cases)
            {
                DropletPassageScene s = c.Scene;
                for (int i = 0; i < s.Slots.Length; i++)
                {
                    Assert.That(s.Next(i, s.At.Burst - 0.001f), Is.Null, c.Name + ": none before the drop opens the glass");
                    Assert.That(s.Next(i, s.At.Burst)!.Value.Scale, Is.EqualTo(0.5f).Within(0.02f), c.Name + ": in the window from its first frame, at half its size as the window is");
                    Assert.That(s.Next(i, s.At.Over2), Is.Null, c.Name);
                    for (float t = s.At.Come - DropletPassageTimes.Rest + 0.05f; t < s.At.Bow2; t += Frame)
                    {
                        DropletPassageScene.Shown shown = s.Next(i, t)!.Value;
                        Assert.That(Math.Abs(shown.X - s.Slots[i].Icon.CenterX) + Math.Abs(shown.Y - s.Slots[i].Icon.CenterY), Is.LessThan(1f), c.Name + ": still while it is read");
                        Assert.That(shown.Scale, Is.EqualTo(1f).Within(0.03f));
                        Assert.That(Math.Abs(shown.Turn), Is.LessThan(3f));
                        Assert.That(shown.Count, Is.EqualTo(1f).Within(0.03f));
                        Assert.That(s.WindowTo(t), Is.EqualTo(s.Page.Width), c.Name + ": all of the window there, the leaf's first bow over the words");
                        if (t < s.At.Over1)
                        {
                            Assert.That(s.Words(t), Is.EqualTo((s.Places.WordsY, 1f, 1f)), c.Name + ": \"Next reward\" stands too");
                        }
                    }
                }

                float before = 0f;
                int frames = 0;
                for (float t = s.At.Burst - 0.02f; t < s.At.Over1; t += Frame)
                {
                    (float _, float scale, float alpha) = s.Words(t);
                    Assert.That(scale == 0f || scale >= 0.7f, Is.True, c.Name + ": the words never as a speck, " + scale + " at " + t);
                    Assert.That(alpha - before, Is.InRange(0f, 0.45f), c.Name + ": and never there at once, " + alpha + " at " + t);
                    frames += alpha > 0f && alpha < 1f ? 1 : 0;
                    before = alpha;
                }

                Assert.That(frames, Is.InRange(4, 5), c.Name + ": they come in over a few frames");
            }
        }

        [Test]
        public void TheLeaf_WipesTheWordsAndTheWindowAway_ItsStraightCutsUnseenUnderIt()
        {
            foreach (Case c in Cases)
            {
                DropletPassageScene s = c.Scene;
                DropletPassagePlaces p = s.Places;
                float before = s.WordsFrom(s.At.Come - Frame), half = 0.42f * DropletPassagePlaces.WordsSize * p.Unit;
                Assert.That(before, Is.EqualTo(0f), c.Name + ": all of the words until it comes");
                for (float t = s.At.Come; t < s.At.Over1; t += Frame)
                {
                    float cut = s.WordsFrom(t);
                    Assert.That(cut, Is.GreaterThanOrEqualTo(before), c.Name + ": the words go from the left to the right");
                    Hidden(s, t, cut, p.WordsY - half, p.WordsY + half, (0.16f * p.Width, 0.84f * p.Width), c.Name + ": the words' cut");
                    before = cut;
                }

                Assert.That(s.WordsFrom(s.At.Over1), Is.EqualTo(p.Width), c.Name + ": none of them left by the end of the first bow");
                before = p.Width;
                for (float t = s.At.Bow2; t < s.At.Over2; t += Frame)
                {
                    float cut = s.WindowTo(t);
                    Assert.That(cut, Is.LessThanOrEqualTo(before), c.Name + ": the window goes from the right to the left");
                    Hidden(s, t, cut, p.WindowY - (0.8f * p.WindowDown), p.WindowY + (0.8f * p.WindowDown), (p.WindowX - p.WindowAcross, p.WindowX + p.WindowAcross), c.Name + ": the window's cut");
                    before = cut;
                }

                Assert.That(s.WindowTo(s.At.Over2), Is.EqualTo(0f), c.Name + ": nothing of it left");
            }
        }

        /// <summary>A straight cut at <paramref name="x"/> lies between the leaf's two edges over a height, where it is within <paramref name="across"/> at all.</summary>
        private static void Hidden(DropletPassageScene s, float t, float x, float top, float bottom, (float Left, float Right) across, string what)
        {
            if (x <= across.Left || x >= across.Right || s.Leaf.Pose(t) is not DropletLeafPose pose)
            {
                return;
            }

            for (int i = 0; i <= 8; i++)
            {
                float y = Way.Mix(top, bottom, i / 8f);
                Assert.That(EdgeAt(pose, y, false) <= x + (6f * s.Page.Unit) && EdgeAt(pose, y, true) >= x - (6f * s.Page.Unit), Is.True, what + " under the leaf at " + t + ", height " + y + ": " + EdgeAt(pose, y, false) + " < " + x + " < " + EdgeAt(pose, y, true));
            }
        }

        /// <summary>Where the leaf's left or right edge crosses a height.</summary>
        private static float EdgeAt(in DropletLeafPose pose, float y, bool right)
        {
            (float x0, float y0) = DropletPassageLeaf.Place(pose, 0f, DropletPassageLeaf.Edge(0f, right));
            for (int i = 1; i <= 64; i++)
            {
                (float x1, float y1) = DropletPassageLeaf.Place(pose, i / 64f * DropletPassageLeaf.Length, DropletPassageLeaf.Edge(i / 64f, right));
                if ((y0 - y) * (y1 - y) <= 0f)
                {
                    return Math.Abs(y1 - y0) < 1e-4f ? x1 : Way.Mix(x0, x1, (y - y0) / (y1 - y0));
                }

                (x0, y0) = (x1, y1);
            }

            return right ? float.MinValue : float.MaxValue;
        }

        [Test]
        public void TheRewardsWon_LeapOutOfTheirPot_AndLandOnTheirCheckpoint()
        {
            foreach (Case c in Cases)
            {
                DropletPassageScene s = c.Scene;
                for (int i = 0; i < s.At.Won; i++)
                {
                    float from = s.At.Out + (DropletPassageTimes.FanGap * i), up = from + s.At.Rise, to = s.At.First + (DropletPassageTimes.Gap * i);
                    Assert.That(s.Won(i, from - 0.001f, coin: true), Is.Null);
                    Assert.That(s.Won(i, to + DropletPassageTimes.Meet + 0.001f, coin: true), Is.Null, c.Name + ": the checkpoint's own from then on");
                    DropletPassageScene.Flying first = s.Won(i, from + 0.002f, coin: true)!.Value, last = s.Won(i, to - 0.0005f, coin: true)!.Value, met = s.Won(i, to + 0.02f, coin: true)!.Value;
                    float mouth = s.Page.Pot.Top + (DropletDropLook.MouthY * s.Page.Pot.Height);
                    Assert.That(first.Inside && first.Y - (first.Side * 0.5f) > mouth - (0.1f * s.Page.Pot.Height), Is.True, c.Name + ": hidden in the pot at first");
                    Assert.That(first.Side, Is.LessThan(2.1f * DropletDropLook.MouthRx * s.Page.Pot.Width), c.Name + ": and not wider than its mouth");
                    Assert.That(s.Won(i, up - 0.001f, coin: true)!.Value.Inside && !s.Won(i, up + 0.001f, coin: true)!.Value.Inside, Is.True, c.Name + ": behind its lip until it flies");
                    Assert.That((met.X, met.Y), Is.EqualTo((s.Page.Won.CenterX, s.Page.Won.CenterY)), c.Name + ": seen on the checkpoint, going into it");
                    Assert.That(Math.Abs(first.X - s.Page.Pot.CenterX), Is.LessThan(40f * s.Page.Unit), c.Name + ": out of the pot's middle");
                    Assert.That(first.Y, Is.InRange(s.Page.Pot.Top - (20f * s.Page.Unit), s.Page.Pot.Bottom), c.Name + ": and its inside");
                    Assert.That(Math.Abs(last.X - s.Page.Won.CenterX) + Math.Abs(last.Y - s.Page.Won.CenterY), Is.LessThan(20f * s.Page.Unit), c.Name + ": onto its checkpoint");
                    Assert.That(last.Side * last.Wide, Is.EqualTo(s.Page.Won.Width).Within(s.Page.Won.Width * 0.12f), c.Name + ": at the size of the bar's icon");
                    float most = 0f;
                    DropletPassageScene.Flying b = first;
                    for (float t = from + 0.002f; t < to; t += Frame)
                    {
                        DropletPassageScene.Flying w = s.Won(i, t, coin: false)!.Value, coin = s.Won(i, t, coin: true)!.Value;
                        most = Math.Max(most, w.Count);
                        Assert.That(w.Count == 0f || w.Count >= 0.5f, Is.True, c.Name + ": its count never a speck");
                        Assert.That(coin.Wide / w.Wide, Is.GreaterThan(0.35f), c.Name + ": a coin never edge on");
                        Assert.That(Math.Sqrt(((w.X - b.X) * (w.X - b.X)) + ((w.Y - b.Y) * (w.Y - b.Y))), Is.LessThan(230f * s.Page.Unit), c.Name + ": it flies, never jumps, at " + t);
                        b = w;
                        Assert.That(w.X - (w.Side * 0.5f) > 0f && w.X + (w.Side * 0.5f) < s.Page.Width, Is.True, c.Name + ": reward " + i + " on the screen all the way, at " + t);
                    }

                    Assert.That(most, Is.GreaterThan(0.9f), c.Name + ": its count seen in the air");
                }

                // Several hang together in their fan, all with their counts, before the first of them leaves for the bar.
                for (float t = s.At.Leave - DropletPassageTimes.Hang + 0.001f; s.At.Won > 1 && t < s.At.Leave; t += Frame)
                {
                    DropletPassageScene.Flying[] all = Enumerable.Range(0, s.At.Won).Select(i => s.Won(i, t, coin: false)!.Value).ToArray();
                    for (int i = 0; i < all.Length; i++)
                    {
                        (float x, float y) = s.Fanned(i);
                        Assert.That(Math.Abs(all[i].X - x) + Math.Abs(all[i].Y - y), Is.LessThan(24f * s.Page.Unit), c.Name + ": reward " + i + " in its place at " + t);
                        Assert.That(all[i].Count, Is.EqualTo(1f).Within(0.16f), c.Name + ": with its count");
                        Assert.That(all[i].X - (all[i].Side * 0.63f) > 0f && all[i].X + (all[i].Side * 0.63f) < s.Page.Width, Is.True, c.Name + ": on the screen with it");
                        Assert.That(i == 0 || all[i].X - all[i - 1].X > (all[i].Side + all[i - 1].Side) * 0.5f, Is.True, c.Name + ": and clear of the one before it");
                    }
                }
            }
        }

        /// <summary>The leaf's turn wipes a strip whose edge is round where it leaves the bow, and never farther down than the leaf has come.</summary>
        [Test]
        public void TheTurn_LeavesARoundEdge_AndNeverRunsAheadOfTheLeaf()
        {
            foreach (Case c in Plain)
            {
                DropletPassageScene s = c.Scene;
                float u = s.Page.Unit, w = s.Page.Width;
                for (float t = s.At.Over1 - 0.03f; t < s.At.Bow2; t += 0.004f)
                {
                    for (float x = w - (90f * u); x < w; x += 15f * u)
                    {
                        Assert.That(s.Edge(x, t), Is.LessThan(Math.Max(DropletPassageLeaf.Under(s.Leaf.Pose(t)!.Value, x), s.Places.Bow(x) + (41f * u))), c.Name + ": hidden by the leaf at " + t + ", " + x);
                    }
                }

                float before = 0f, last = 0f;
                int steeper = 0;
                for (float x = w * 0.5f; x < w; x += 8f * u)
                {
                    float y = s.Edge(x, s.At.Bow2), step = y - last;
                    if (last > 0f && y < s.Places.Bow(x) + (300f * u))
                    {
                        Assert.That(step, Is.GreaterThan(before - (1f * u)), c.Name + ": bending down more and more at " + x);
                        Assert.That(step, Is.LessThan(150f * u), c.Name + ": with no corner at " + x);
                        steeper += step > before + (0.5f * u) ? 1 : 0;
                        before = step;
                    }

                    last = y;
                }

                Assert.That(steeper, Is.GreaterThan(6), c.Name + ": round");
            }

            foreach (Case c in Cases)
            {
                DropletPassagePlaces p = c.Scene.Places;
                for (float x = p.WindowX; x < p.WindowX + p.WindowAcross; x += 4f * p.Unit)
                {
                    float top = p.WindowY - (p.WindowDown * (float)Math.Pow(1d - Math.Pow((x - p.WindowX) / p.WindowAcross, p.WindowPower), 1d / p.WindowPower));
                    Assert.That(top - c.Scene.Edge(x, c.Scene.At.Bow2 + 0.05f), Is.GreaterThan(30f * p.Unit), c.Name + ": clear of the window, which stands whole, at " + x);
                }
            }
        }

        // ---- The writing ------------------------------------------------------------------------------------------------

        [Test]
        public void ADrop_WritesAnyStagesNumber_AndLeavesOtherLettersToThePage()
        {
            for (int stage = 1; stage <= 120; stage++)
            {
                DropletPassageWriting w = Written(stage);
                Assert.That(w.Glyphs.Length, Is.EqualTo(5 + stage.ToString(System.Globalization.CultureInfo.InvariantCulture).Length));
                Assert.That(w.TailShare, Is.InRange(0.3f, 0.75f), "the drop that opens the window falls while the rest is written");
                Assert.That(w.DoneShares.Zip(w.DoneShares.Skip(1), (a, b) => b - a).All(d => d > 0f), Is.True, "letter after letter");
                (float x, float y, _) = w.Pen(0f);
                for (float share = 0f; share <= 1f; share += 1f / 40f)
                {
                    (float px, float py, _) = w.Pen(share);
                    Assert.That(Math.Sqrt(((px - x) * (px - x)) + ((py - y) * (py - y))), Is.LessThan(1.7f), "stage " + stage + ": the drop never jumps, at " + share);
                    Assert.That(px, Is.InRange(-0.05f, w.Width + 0.05f));
                    (x, y) = (px, py);
                }
            }

            Assert.That(DropletPassageWriting.Of("Stufe 2"), Is.Null, "letters nobody drew");
            Assert.That(DropletPassageWriting.Of("Этап 2"), Is.Null);
            Assert.That(DropletPassageWriting.Of(""), Is.Null);
            Assert.That(DropletPassageWriting.Of(" "), Is.Null);
            Case c = Cases[0];
            var plain = new DropletPassageScene(c.Scene.Page, null, 1, 1);
            Assert.That(plain.Written, Is.False);
            Assert.That(plain.Pen(plain.At.Write + 0.2f), Is.Null, "no drop writes them");
            Assert.That(plain.At.Taps, Is.EqualTo(c.Scene.At.Taps).Within(0.05f), "the same time");
        }

        [Test]
        public void TheDrops_ComeAndGoWithoutAJump()
        {
            foreach (Case c in Plain)
            {
                DropletPassageScene s = c.Scene;
                foreach ((string name, Func<float, DropletPassageScene.Blob?> at) in new (string, Func<float, DropletPassageScene.Blob?>)[] { ("the one that writes", t => s.Pen(t)), ("the one that opens the window", s.Falling) })
                {
                    DropletPassageScene.Blob? before = null;
                    int seen = 0;
                    for (float t = 0f; t < s.At.Seconds; t += Frame)
                    {
                        DropletPassageScene.Blob? now = at(t);
                        if (now is DropletPassageScene.Blob a && before is DropletPassageScene.Blob b)
                        {
                            Assert.That(Math.Sqrt(((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y))), Is.LessThan(260f * s.Page.Unit), c.Name + ": " + name + " at " + t);
                        }

                        seen += now.HasValue ? 1 : 0;
                        before = now;
                    }

                    Assert.That(seen, Is.GreaterThan(3), c.Name + ": " + name);
                    Assert.That(at(s.At.Seconds), Is.Null, c.Name + ": " + name + " gone at the end");
                }

                DropletPassageScene.Blob hanging = s.Pen(s.At.Go)!.Value;
                Assert.That(hanging.X, Is.EqualTo(s.Page.Lanes[DropletPassageScene.PenLane]).Within(2f), c.Name + ": from its place on the branch");
            }
        }

        // ---- What is drawn ----------------------------------------------------------------------------------------------

        private static IEnumerable<(string Name, Action<DropletPassageMesh, float> Lay, float Width, float Height)> Layers(DropletPassageScene s)
        {
            // Past the screen's side the misted glass runs on over its picture's edge: nobody sees it.
            yield return ("the misted glass", s.Mist, Sheet.MistWidth, Sheet.MistHeight);
            yield return ("the water", s.Water, Sheet.Width, Sheet.Height);
            yield return ("the window", s.Window, 1440f, 2559f);
            yield return ("the window's rim", s.Rim, Sheet.Width, Sheet.Height);
            yield return ("the glints on the rewards", s.Shine, Sheet.Width, Sheet.Height);
            yield return ("the drop's shade", s.PenShade, Sheet.Width, Sheet.Height);
            yield return ("under the leaf", s.UnderLeaf, Sheet.Width, Sheet.Height);
            yield return ("the leaf", s.LeafBlade, Sheet.LeafWidth, Sheet.LeafHeight);
            yield return ("over the leaf", s.OverLeaf, Sheet.Width, Sheet.Height);
            yield return ("the won rewards' light", s.WonLight, Sheet.Width, Sheet.Height);
        }

        [Test]
        public void EveryLayer_HoldsWhatADrawTakes_InOneMeshThatNeverGrows()
        {
            var mesh = new DropletPassageMesh();
            float[] kept = mesh.Positions;
            foreach (Case c in Cases.Where(c => c.From == 0 || c.From == 4))
            {
                foreach ((string name, Action<DropletPassageMesh, float> lay, float width, float height) in Layers(c.Scene))
                {
                    for (float t = 0f; t <= c.Scene.At.Seconds; t += Frame)
                    {
                        lay(mesh, t);
                        string what = c.Name + ": " + name + " at " + t;
                        Assert.That(mesh.Points, Is.LessThanOrEqualTo(ushort.MaxValue), what);
                        Assert.That(mesh.Count % 3, Is.EqualTo(0), what);
                        float past = name == "the misted glass" ? 0.9f : 0.0005f;
                        bool good = true;
                        for (int i = 0; i < mesh.Points * 2 && good; i++)
                        {
                            good = !float.IsNaN(mesh.Positions[i]) && Math.Abs(mesh.Positions[i]) < 9000f && mesh.Places[i] >= -past && mesh.Places[i] <= 1f + past;
                        }

                        Assert.That(good, Is.True, what + ": on the surface and in its picture");
                        for (int i = 0; i < mesh.Count && good; i += 3)
                        {
                            (int a, int b, int d) = (mesh.Indices[i], mesh.Indices[i + 1], mesh.Indices[i + 2]);
                            good = a < mesh.Points && b < mesh.Points && d < mesh.Points
                                && (Area(mesh.Positions, a, b, d, 1f, 1f) < 0.5f || Area(mesh.Places, a, b, d, width, height) > 1e-5f);
                        }

                        Assert.That(good, Is.True, what + ": no triangle taking one single place of its picture (a painter leaves such out)");
                    }

                    lay(mesh, c.Scene.At.Seconds);
                    Assert.That(mesh.Count, Is.EqualTo(0), c.Name + ": " + name + " gone at the end");
                }
            }

            Assert.That(mesh.Positions, Is.SameAs(kept), "a frame makes nothing new");
        }

        private static float Area(float[] v, int a, int b, int c, float x, float y) =>
            Math.Abs((((v[b * 2] - v[a * 2]) * (v[(c * 2) + 1] - v[(a * 2) + 1])) - ((v[c * 2] - v[a * 2]) * (v[(b * 2) + 1] - v[(a * 2) + 1]))) * x * y) / 2f;

        [Test]
        public void TheGlass_CoversThePageWholly_UntilTheLeafWipesIt_WithoutACrack()
        {
            var mesh = new DropletPassageMesh();
            foreach (Case c in Plain)
            {
                DropletPassageScene s = c.Scene;
                for (float t = s.At.Covered; t < s.At.Come; t += 0.05f)
                {
                    s.Mist(mesh, t);
                    Assert.That(mesh.Tints.Take(mesh.Points).All(k => k >> 24 == 255u), Is.True, c.Name + ": shut at " + t);
                    Assert.That(Grid(s).All(p => Covered(mesh, p.X, p.Y)), Is.True, c.Name + ": all of the page at " + t);
                }

                foreach (float v in new[] { 0.3f, 0.5f, 0.7f })
                {
                    float t = Way.Mix(s.At.Come, s.At.Over1, v);
                    DropletLeafPose pose = s.Leaf.Pose(t)!.Value;
                    s.Mist(mesh, t);
                    float clear = 40f * s.Page.Unit;
                    foreach ((float x, float y) in Grid(s).Concat(Enumerable.Range(1, 48).SelectMany(i => new[] { -2f, -1f, -0.5f, 0f, 0.5f, 1f, 2f }.Select(d => (s.Page.Width * i / 49f, s.Places.Bow(s.Page.Width * i / 49f) + d)))))
                    {
                        float side = DropletPassageLeaf.Side(pose, x, y);
                        if (y >= s.Places.Bow(x) + 0.5f || side > clear)
                        {
                            Assert.That(Covered(mesh, x, y), Is.True, c.Name + ": still misted at (" + x + ", " + y + "), " + t);
                        }
                        else if (y < s.Places.Bow(x) - (4f * s.Page.Unit) && side < -clear)
                        {
                            Assert.That(Covered(mesh, x, y), Is.False, c.Name + ": wiped at (" + x + ", " + y + "), " + t);
                        }
                    }
                }

                float turn = (s.At.Over1 + s.At.Bow2) / 2f;
                s.Mist(mesh, turn);
                Assert.That(Grid(s).All(p => Covered(mesh, p.X, p.Y) == (p.Y >= s.Edge(p.X, turn)) || Math.Abs(p.Y - s.Edge(p.X, turn)) < 8f), Is.True, c.Name + ": the lower part alone between the two bows");
                Assert.That(s.ShownTo(s.At.Come), Is.GreaterThanOrEqualTo(Enumerable.Range(0, 21).Max(i => s.Places.Bow(s.Page.Width * i / 20f))), c.Name + ": the page drawn as far down as it shows");
            }
        }

        /// <summary>
        /// The owner's word of 2026-12-23 on a covering that drew together, halted for a split second and opened again: here the mist only spreads until
        /// it is whole, and the clear glass only grows from the leaf's coming until all of it is clean, on every frame.
        /// </summary>
        [Test]
        public void TheMistOnlySpreads_AndTheClearGlassOnlyGrows_WithNoFrameStandingStill()
        {
            var mesh = new DropletPassageMesh();
            foreach (Case c in Cases.Where(c => c.From == 0 || c.From == 4))
            {
                DropletPassageScene s = c.Scene;
                foreach (float late in new[] { 0f, 0.4f, 0.8f })
                {
                    // Whatever moment of a frame the passage began at.
                    float before = Misted(s, mesh, s.At.Breath);
                    Assert.That(before, Is.EqualTo(0f).Within(0.001f), c.Name + ": clear until the last reward is all but there");
                    for (float t = s.At.Breath + (2f * Frame) + (late * Frame); t < s.At.Come; t += Frame)
                    {
                        float now = Misted(s, mesh, t);
                        Assert.That(now, before >= 0.9995f ? Is.EqualTo(1f).Within(0.001f) : Is.GreaterThan(before + 0.0002f), c.Name + ": the mist spreads at " + t + " (" + before + ")");
                        before = now;
                    }

                    Assert.That(before, Is.EqualTo(1f).Within(0.001f), c.Name + ": whole as the leaf comes");
                    float reached = 0f;
                    for (float t = s.At.Come + (late * Frame) + (0.5f * Frame); t < s.At.Over2; t += Frame)
                    {
                        // The leaf's line, where the glass turns clear, is still off the page for its first frames: its fore edge comes over the mist then.
                        float now = Misted(s, mesh, t), fore = Enumerable.Range(0, 33).Max(i => DropletPassageLeaf.Place(s.Leaf.Pose(t)!.Value, i / 32f * DropletPassageLeaf.Length, DropletPassageLeaf.Edge(i / 32f, true)).X);
                        bool grows = now < before - 0.001f || before < 0.002f, comes = before > 0.999f && fore > reached + (0.03f * s.Page.Width);
                        Assert.That(grows || comes, Is.True, c.Name + ": the clear glass grows at " + t + " (" + before + " to " + now + ", the leaf at " + fore + ")");
                        (before, reached) = (now, fore);
                    }

                    Assert.That(before, Is.LessThan(0.06f), c.Name + ": all but clean on the last frame");
                    Assert.That(Misted(s, mesh, s.At.Over2), Is.EqualTo(0f), c.Name + ": and clean");
                }
            }
        }

        /// <summary>The share of the page under the mist: the mesh's triangles cut to the page, each by its alpha.</summary>
        private static float Misted(DropletPassageScene s, DropletPassageMesh mesh, float t)
        {
            s.Mist(mesh, t);
            double all = 0d;
            var part = new List<(float X, float Y)>(8);
            var next = new List<(float X, float Y)>(8);
            for (int i = 0; i < mesh.Count; i += 3)
            {
                (int a, int b, int c) = (mesh.Indices[i], mesh.Indices[i + 1], mesh.Indices[i + 2]);
                float alpha = ((mesh.Tints[a] >> 24) + (mesh.Tints[b] >> 24) + (mesh.Tints[c] >> 24)) / 765f;
                if (alpha <= 0f)
                {
                    continue;
                }

                part.Clear();
                foreach (int k in new[] { a, b, c })
                {
                    part.Add((mesh.Positions[k * 2], mesh.Positions[(k * 2) + 1]));
                }

                for (int side = 0; side < 4 && part.Count > 0; side++)
                {
                    next.Clear();
                    for (int k = 0; k < part.Count; k++)
                    {
                        (float X, float Y) p = part[k], q = part[(k + 1) % part.Count];
                        float dp = side == 0 ? p.X : side == 1 ? s.Page.Width - p.X : side == 2 ? p.Y : s.Page.Height - p.Y, dq = side == 0 ? q.X : side == 1 ? s.Page.Width - q.X : side == 2 ? q.Y : s.Page.Height - q.Y;
                        if (dp >= 0f)
                        {
                            next.Add(p);
                        }

                        if ((dp >= 0f) != (dq >= 0f))
                        {
                            float v = dp / (dp - dq);
                            next.Add((Way.Mix(p.X, q.X, v), Way.Mix(p.Y, q.Y, v)));
                        }
                    }

                    (part, next) = (next, part);
                }

                double area = 0d;
                for (int k = 0; k < part.Count; k++)
                {
                    (float X, float Y) p = part[k], q = part[(k + 1) % part.Count];
                    area += ((double)p.X * q.Y) - ((double)q.X * p.Y);
                }

                all += Math.Abs(area) / 2d * alpha;
            }

            return (float)(all / ((double)s.Page.Width * s.Page.Height));
        }

        [Test]
        public void TheGlassIsMisted_WhereverTheDropWrites()
        {
            var mesh = new DropletPassageMesh();
            foreach (Case c in Cases.Where(c => c.From == 0))
            {
                DropletPassageScene s = c.Scene;
                for (float t = s.At.Write; t < s.At.Written; t += Frame)
                {
                    (float x, float y, bool down) = s.Writing.Pen((t - s.At.Write) / (s.At.Written - s.At.Write));
                    if (down)
                    {
                        (float px, float py) = (s.Places.LineLeft + (x * s.Places.Em), s.Places.LineY + (y * s.Places.Em));
                        s.Mist(mesh, t);
                        int near = Enumerable.Range(0, mesh.Points).OrderBy(i => ((mesh.Positions[i * 2] - px) * (mesh.Positions[i * 2] - px)) + ((mesh.Positions[(i * 2) + 1] - py) * (mesh.Positions[(i * 2) + 1] - py))).First();
                        Assert.That(mesh.Tints[near] >> 24, Is.GreaterThan(215u), c.Name + ": the glass under the drop has misted over at " + t);
                    }
                }
            }
        }

        private static IEnumerable<(float X, float Y)> Grid(DropletPassageScene s)
        {
            for (int i = 0; i <= 12; i++)
            {
                for (int j = 0; j <= 24; j++)
                {
                    yield return (Math.Min(s.Page.Width - 0.5f, Math.Max(0.5f, s.Page.Width * i / 12f)), Math.Min(s.Page.Height - 0.5f, Math.Max(0.5f, s.Page.Height * j / 24f)));
                }
            }
        }

        private static bool Covered(DropletPassageMesh mesh, float x, float y)
        {
            for (int i = 0; i < mesh.Count; i += 3)
            {
                (int a, int b, int c) = (mesh.Indices[i] * 2, mesh.Indices[i + 1] * 2, mesh.Indices[i + 2] * 2);
                float[] p = mesh.Positions;
                float ab = Cross(p[a], p[a + 1], p[b], p[b + 1], x, y), bc = Cross(p[b], p[b + 1], p[c], p[c + 1], x, y), ca = Cross(p[c], p[c + 1], p[a], p[a + 1], x, y);
                if ((ab >= -0.01f && bc >= -0.01f && ca >= -0.01f) || (ab <= 0.01f && bc <= 0.01f && ca <= 0.01f))
                {
                    return true;
                }
            }

            return false;
        }

        private static float Cross(float ax, float ay, float bx, float by, float x, float y) => ((bx - ax) * (y - ay)) - ((by - ay) * (x - ax));

        [Test]
        public void TheLeaf_ComesFromOutside_SweepsBothBows_AndLeaves()
        {
            foreach (Case c in Plain)
            {
                DropletPassageScene s = c.Scene;
                Assert.That(s.Leaf.Pose(s.At.Come - 0.01f), Is.Null, c.Name);
                Assert.That(s.Leaf.Pose(s.At.Seconds), Is.Null, c.Name);
                DropletLeafPose first = s.Leaf.Pose(s.At.Come)!.Value;
                float reach = Enumerable.Range(0, 41).Max(i => DropletPassageLeaf.Place(first, i / 40f * DropletPassageLeaf.Length, DropletPassageLeaf.Edge(i / 40f, true)).X);
                Assert.That(reach, Is.LessThan(s.Places.LineLeft), c.Name + ": the words stand clear of it until they are read");

                // One go from outside the page to past its other edge: never slower than a third of its fastest.
                float slow = float.MaxValue, fast = 0f;
                for (float t = s.At.Come; t + Frame < s.At.Over1; t += 0.004f)
                {
                    DropletLeafPose a = s.Leaf.Pose(t)!.Value, b = s.Leaf.Pose(t + Frame)!.Value;
                    float gone = Math.Abs(b.Angle - a.Angle);
                    (slow, fast) = (Math.Min(slow, gone), Math.Max(fast, gone));
                }

                Assert.That(slow, Is.GreaterThan(fast / 3f), c.Name + ": no halt as it is pressed on (" + slow + " of " + fast + ")");

                // Behind its middle line everything is wiped: both upper corners by the first bow's end, both lower ones by the second's.
                Assert.That(DropletPassageLeaf.Side(s.Leaf.Pose(s.At.Over1)!.Value, s.Page.Width, 0f), Is.LessThan(0f), c.Name + ": past the upper right corner");
                DropletLeafPose last = s.Leaf.Pose(s.At.Over2 - 0.001f)!.Value;
                Assert.That(DropletPassageLeaf.Side(last, 0f, s.Page.Height), Is.GreaterThan(0f), c.Name + ": past the lower left corner");
                DropletLeafPose? before = null;
                for (float t = s.At.Come; t < s.At.Over2; t += Frame)
                {
                    DropletLeafPose? now = s.Leaf.Pose(t);
                    if (now is DropletLeafPose a && before is DropletLeafPose b)
                    {
                        (float ax, float ay) = DropletPassageLeaf.Place(a, 0f, 0f);
                        (float bx, float by) = DropletPassageLeaf.Place(b, 0f, 0f);
                        Assert.That(Math.Sqrt(((ax - bx) * (ax - bx)) + ((ay - by) * (ay - by))), Is.LessThan(0.72f * s.Page.Width), c.Name + ": no jump at " + t);
                    }

                    before = now;
                }
            }
        }

        // ---- Its pictures -----------------------------------------------------------------------------------------------

        [Test]
        public void ThePictures_AreAsTheSheetSays()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            Assert.That(PngSize(Path.Combine(folder, OwnerPictures.DropletPassage + ".png")), Is.EqualTo((Sheet.Width, Sheet.Height)));
            Assert.That(PngSize(Path.Combine(folder, OwnerPictures.DropletPassageLeaf + ".png")), Is.EqualTo((Sheet.LeafWidth, Sheet.LeafHeight)));
            byte[] mist = File.ReadAllBytes(Path.Combine(folder, OwnerPictures.DropletPassageMistFile));
            int at = Enumerable.Range(2, mist.Length - 12).First(i => mist[i] == 0xFF && mist[i + 1] >= 0xC0 && mist[i + 1] <= 0xC2);
            Assert.That(mist[at + 1], Is.EqualTo(0xC0), "a baseline JPEG: a phone reads it in one pass");
            Assert.That(((mist[at + 7] << 8) | mist[at + 8], (mist[at + 5] << 8) | mist[at + 6]), Is.EqualTo((Sheet.MistWidth, Sheet.MistHeight)));

            var all = new Box(0f, 0f, Sheet.Width, Sheet.Height);
            Box[] cells = new[] { Sheet.Glint, Sheet.LeafShade, Sheet.Rim, Sheet.Ring, Sheet.Soft, Sheet.Trail }.Concat(Sheet.Beads).Concat(Sheet.SmallBeads).Concat(Sheet.Glyphs.Select(g => g.Cell)).ToArray();
            for (int i = 0; i < cells.Length; i++)
            {
                Assert.That(Inside(cells[i], all, 0f), Is.True, "cell " + i);
                for (int j = i + 1; j < cells.Length; j++)
                {
                    Assert.That(Apart(cells[i], cells[j]), Is.True, "cells " + i + " and " + j);
                }
            }

            Assert.That(new string(Sheet.Glyphs.Select(g => g.Letter).OrderBy(l => l).ToArray()), Is.EqualTo("0123456789Saegt"));
        }

        private static (int, int) PngSize(string file)
        {
            byte[] b = File.ReadAllBytes(file);
            return ((b[16] << 24) | (b[17] << 16) | (b[18] << 8) | b[19], (b[20] << 24) | (b[21] << 16) | (b[22] << 8) | b[23]);
        }
    }
}
