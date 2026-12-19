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
    /// <summary>Butterfly Catch's page (the owner's Butterfly_Catch.zip and his flight brief A+ of 2026-12-19): its layout on phones and a tablet, an insect's pictures round its logical centre, the bar, the thrown net, the passage, its pictures.</summary>
    public class ButterflyCatchLookTests
    {
        private static IEnumerable<(ButterflyRegions R, Box Safe)> Pages()
        {
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1080f, 2520f, 120f, 70f), (1536f, 2048f, 48f, 32f) })
            {
                var screen = new Box(0f, 0f, w, h);
                var safe = new Box(0f, top, w, h - bottom);
                yield return (ButterflyCatchLook.Page(screen, safe), safe);
            }
        }

        [Test]
        public void ThePage_HangsTheTopFromTheSafeTop_StandsTheTrayOnItsBottom_AndKeepsTheMeadowBetween()
        {
            foreach ((ButterflyRegions r, Box safe) in Pages())
            {
                string at = safe.ToString();
                foreach (Box b in new[] { r.Header, r.Title, r.Back, r.Info, r.Track, r.Goal, r.StockPill, r.Net, r.NextNet, r.NextLabel })
                {
                    Assert.That(b.Within(safe.Inset(-1f)), Is.True, at + " " + b);
                }

                Assert.That(r.Back.Right < r.Header.Left + (40f * r.K) && r.Header.Right - (40f * r.K) < r.Info.Left, Is.True, at + ": back, the title's plank, (i)");
                Assert.That(r.Header.Bottom < r.Track.Bottom && r.Track.Bottom < r.Goal.Top + (20f * r.K), Is.True, at + ": the plank, the bar, the goals");
                Assert.That(r.Goal.Bottom <= r.Meadow.Top + 0.5f && r.Meadow.Bottom <= r.Net.Bottom, Is.True, at + ": the meadow under the goals, over the tray");
                Assert.That(r.Tray.Bottom, Is.GreaterThanOrEqualTo(safe.Bottom - 1f), at + ": the tray on the safe area's bottom");
                (float fx, float fy) = r.ThrowFrom;
                Assert.That(r.Net.Contains(fx, fy), Is.True, at + ": a net leaves from the current one");

                // The insects' flight box, with the margin for open wings, lies in the meadow on every screen (never under the top's or the tray's controls).
                Assert.That(r.ScreenY(ButterflyField.FlightTop) >= r.Goal.Bottom - 1f, Is.True, at + ": the flight's top under the goals");
                Assert.That(r.ScreenY(ButterflyField.FlightBottom) <= r.Net.Top + (60f * r.K), Is.True, at + ": the flight's bottom over the tray's net");
                Assert.That(r.FieldX(r.ScreenX(321f)), Is.EqualTo(321f).Within(0.01f));
                Assert.That(r.FieldY(r.ScreenY(777f)), Is.EqualTo(777f).Within(0.01f));
            }
        }

        [Test]
        public void AButterflysWings_MeetAtTheHinge_UnderTheBody_AtEveryWidth()
        {
            const float scale = 0.33f;
            (Box _, Box _, Box rest) = ButterflyCatchLook.Butterfly(400f, 600f, scale, 1f, 1f);
            foreach (float lw in new[] { 1f, 0.76f, 0.76f * 0.65f, 0.3f })
            {
                foreach (float rw in new[] { 1f, 0.52f, 0.494f })
                {
                    (Box left, Box right, Box body) = ButterflyCatchLook.Butterfly(400f, 600f, scale, lw, rw);
                    Assert.That(left.Right, Is.EqualTo(right.Left).Within(0.001f), "both wings hang at the hinge");
                    Assert.That(body.Left < left.Right && left.Right < body.Right, Is.True, "the hinge lies under the body: no gap at any width");
                    Assert.That(body.Width, Is.EqualTo(rest.Width).Within(0.001f), "the body is never squeezed");
                    Assert.That(body.Contains(400f, 600f), Is.True, "the logical centre is the body's middle");
                    Assert.That(left.Width, Is.EqualTo(256f * scale * lw).Within(0.01f));
                    Assert.That(right.Width, Is.EqualTo(256f * scale * rw).Within(0.01f));
                }
            }

            Box whole = ButterflyCatchLook.Whole(400f, 600f, scale, bee: false);
            Assert.That(whole.Width, Is.EqualTo(ButterflyCatchLook.Canvas * scale).Within(0.01f));
            Assert.That(whole.Contains(rest.CenterX, rest.CenterY), Is.True);
            (Box beeBody, float hx, float hy) = ButterflyCatchLook.Bee(400f, 600f, scale);
            Assert.That(beeBody.CenterX, Is.EqualTo(400f).Within(0.01f));
            Assert.That(beeBody.CenterY, Is.EqualTo(600f).Within(0.01f));
            Box wing = ButterflyCatchLook.BeeWing(hx, hy, scale);
            Assert.That(wing.Contains(hx, hy - 1f), Is.True, "the bee's wing turns round its own hinge");
        }

        [Test]
        public void TheBar_FillsMeadowByMeadow_ToTheLastChest()
        {
            int meadows = ButterflyMeadows.All.Count;
            float last = -1f;
            for (int m = 0; m < meadows; m++)
            {
                float share = ButterflyCatchLook.CheckpointShare(m, meadows);
                Assert.That(share, Is.GreaterThan(last), "the chests left to right");
                last = share;
                int n = ButterflyMeadows.All[m].Butterflies;
                float before = ButterflyCatchLook.Progress(m, 0, n, meadows);
                for (int c = 1; c <= n; c++)
                {
                    float p = ButterflyCatchLook.Progress(m, c, n, meadows);
                    Assert.That(p, Is.GreaterThan(before), "every catch moves the fill");
                    before = p;
                }

                Assert.That(before, Is.EqualTo(m == meadows - 1 ? 1f : share).Within(0.001f), "a done meadow fills to its chest");
            }

            Assert.That(ButterflyCatchLook.Progress(0, 0, 4, meadows), Is.EqualTo(0f));
        }

        [Test]
        public void AThrownNet_ReachesItsPointQuickly_HoldsAndFades_AndThePassagePansOnce()
        {
            Assert.That(ButterflyCatchLook.ThrowAlong(0f), Is.EqualTo(0f));
            Assert.That(ButterflyCatchLook.ThrowAlong(ButterflyCatchLook.ThrowSeconds), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(ButterflyCatchLook.ThrowAlong(ButterflyCatchLook.ThrowSeconds / 2f), Is.GreaterThan(0.5f), "eased out");
            Assert.That(ButterflyCatchLook.ThrowScale(0f), Is.EqualTo(0.4f).Within(1e-5f));
            Assert.That(ButterflyCatchLook.ThrowScale(1f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(ButterflyCatchLook.ThrowAlpha(ButterflyCatchLook.ThrowHold), Is.EqualTo(1f));
            Assert.That(ButterflyCatchLook.ThrowAlpha(ButterflyCatchLook.ThrowEnd), Is.EqualTo(0f).Within(0.02f));
            float prev = 0f;
            for (int i = 0; i <= 44; i++)
            {
                float p = ButterflyCatchLook.Pan(i * 0.05f);
                Assert.That(p, Is.GreaterThanOrEqualTo(prev - 1e-6f), "the pan never goes back");
                prev = p;
            }

            Assert.That(ButterflyCatchLook.Pan(ButterflyCatchLook.PanFrom), Is.EqualTo(0f));
            Assert.That(ButterflyCatchLook.Pan(ButterflyCatchLook.PanTo), Is.EqualTo(1f));
            Assert.That(ButterflyCatchLook.PanTo, Is.LessThan(ButterflyCatchLook.PassageSeconds));
            Assert.That(ButterflyCatchLook.Pop(-0.1f), Is.EqualTo(1f));
            Assert.That(ButterflyCatchLook.Pop(0.25f), Is.GreaterThan(1.1f));
        }

        [Test]
        public void TheOwnersPictures_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            var pictures = new List<(string, string)> { (OwnerPictures.ButterflyBackground, OwnerPictures.ButterflyBackgroundFile) };
            var names = new List<string> { OwnerPictures.ButterflyBody, OwnerPictures.ButterflyBubble };
            foreach (ButterflyColor color in Enum.GetValues(typeof(ButterflyColor)))
            {
                string c = color.ToString().ToLowerInvariant();
                names.Add(OwnerPictures.ButterflyWhole(c));
                names.Add(OwnerPictures.ButterflyWing(c, left: true));
                names.Add(OwnerPictures.ButterflyWing(c, left: false));
            }

            names.AddRange(new[] { "calm", "angry", "calm-body", "angry-body", "wing" }.Select(OwnerPictures.ButterflyBee));
            names.Add(OwnerPictures.ButterflyNetHandle);
            names.AddRange(new[] { "header", "back", "info", "chest", "final", "fill", "track", "pill", "stock", "tray" }.Select(OwnerPictures.ButterflyUi));
            pictures.AddRange(names.Select(n => (n, n + ".png")));

            Assert.That(pictures.Count, Is.EqualTo(37), "the owner's 47 pictures less his 10 nets (the game draws its own since 2026-12-19)");
            Assert.That(pictures.Select(p => p.Item2).Distinct().Count(), Is.EqualTo(37));
            foreach ((string picture, string file) in pictures)
            {
                Assert.That(File.Exists(Path.Combine(folder, file)), Is.True, file);
                Assert.That(notices, Does.Contain("| `client/Assets/Bloomlings/Art/Decor/Resources/Decor/" + file + "` |"), file);
                Assert.That(source, Does.Contain("| `" + file + "` |"), file);
                Assert.That(AssetSlots.Has(OwnerPictures.SlotOf(picture)), Is.True, picture);
            }

            Assert.That(OwnerPictures.SlotOf(OwnerPictures.ButterflyNetHandle), Is.EqualTo("ui.minigame.butterfly.net"));
            string kept = Path.Combine(Application.dataPath, "..", "..", "tools", "butterfly-catch", "source", "nets");
            foreach (string shape in new[] { "circle", "oval", "triangle", "square", "diamond" })
            {
                foreach (string file in new[] { "butterfly-net-" + shape + ".png", "butterfly-net-" + shape + "-tool.png" })
                {
                    Assert.That(File.Exists(Path.Combine(folder, file)), Is.False, file + " is not shipped");
                    Assert.That(File.Exists(Path.Combine(kept, file)), Is.True, file + " is kept as his source");
                    Assert.That(notices, Does.Not.Contain(file), file);
                    Assert.That(source, Does.Not.Contain("| `" + file + "` |"), file);
                }
            }
        }
    }
}
