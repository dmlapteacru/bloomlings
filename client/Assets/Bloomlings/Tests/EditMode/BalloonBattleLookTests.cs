using System.IO;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>Balloon Battle's page (the owner's mockup of 2026-12-21): its layout on phones and a tablet, the entry's curves, its pictures.</summary>
    public class BalloonBattleLookTests
    {
        private static readonly (float W, float H, float Top, float Bottom)[] Screens =
        {
            (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1080f, 2520f, 120f, 70f), (1536f, 2048f, 48f, 32f),
        };

        [Test]
        public void ThePage_HasTheHeaderAndFootInTheSafeArea_AndTheFivePlacesInTheField()
        {
            foreach ((float w, float h, float top, float bottom) in Screens)
            {
                var screen = new Box(0f, 0f, w, h);
                var safe = new Box(0f, top, w, h - bottom);
                BalloonRegions r = BalloonBattleLook.Page(screen, safe, w / BalloonBattleLook.MockWidth);
                foreach (Box b in new[] { r.Back, r.Logo, r.Timer, r.Info, r.Streak, r.Play })
                {
                    Assert.That(b.Within(safe), Is.True, w + "×" + h + " " + b);
                }

                Assert.That(r.Back.Overlaps(r.Logo) || r.Info.Overlaps(r.Logo), Is.False, "the buttons beside the logo");
                Assert.That(r.Timer.Top, Is.GreaterThan(r.Logo.Top), "the timer under the logo");
                Assert.That(r.Streak.Bottom, Is.LessThan(r.Play.Top), "the streak over the level");
                Assert.That(r.Slots.Length, Is.EqualTo(5));
                for (int i = 0; i < 5; i++)
                {
                    Assert.That(r.Slots[i].Top, Is.GreaterThanOrEqualTo(r.Field.Top - 0.5f), "place " + (i + 1) + " under the header");
                    Assert.That(r.Slots[i].Bottom, Is.LessThanOrEqualTo(r.Field.Bottom + 0.5f), "place " + (i + 1) + " over the streak");
                    Assert.That(r.Slots[i].Left, Is.GreaterThanOrEqualTo(-0.5f).And.LessThan(w), "place " + (i + 1) + " on the screen");
                }

                Assert.That(r.Slots[0].CenterY, Is.LessThan(r.Slots[1].CenterY), "the first highest");
                Assert.That(r.Slots[1].CenterY, Is.LessThan(r.Slots[3].CenterY), "the second over the fourth");
                Assert.That(r.Slots[2].CenterY, Is.LessThan(r.Slots[4].CenterY), "the third over the fifth");
            }
        }

        [Test]
        public void TheEntry_SlowsDown_ThenClimbsAndSwaps_AndSettles()
        {
            Assert.That(BalloonBattleLook.Pace(0f), Is.EqualTo(1f));
            Assert.That(BalloonBattleLook.Pace(BalloonBattleLook.WhooshAt), Is.EqualTo(BalloonBattleLook.SlowestPace).Within(1e-4f), "almost stopped before the whoosh");
            Assert.That(BalloonBattleLook.Pace(BalloonBattleLook.EntrySeconds), Is.EqualTo(1f));
            Assert.That(BalloonBattleLook.DipAt(BalloonBattleLook.WhooshAt - 0.01f), Is.GreaterThan(0f), "dipping before it");
            Assert.That(BalloonBattleLook.Climb(BalloonBattleLook.WhooshAt), Is.EqualTo(0f));
            Assert.That(BalloonBattleLook.Climb(BalloonBattleLook.SettleAt), Is.EqualTo(1f));
            Assert.That(BalloonBattleLook.Speed((BalloonBattleLook.WhooshAt + BalloonBattleLook.SettleAt) / 2f), Is.EqualTo(1f).Within(1e-3f), "fastest in the middle");
            Assert.That(BalloonBattleLook.Swap(0f), Is.EqualTo(0f));
            Assert.That(BalloonBattleLook.Swap(BalloonBattleLook.EntrySeconds), Is.EqualTo(1f));
            Assert.That(BalloonBattleLook.Swap(BalloonBattleLook.SettleAt - 0.05f), Is.GreaterThan(1f), "a small overshoot");
            Assert.That(BalloonBattleLook.Meadow(0f).Alpha, Is.EqualTo(1f), "on the meadow at first");
            Assert.That(BalloonBattleLook.Meadow(BalloonBattleLook.SettleAt).Alpha, Is.EqualTo(0f), "in the sky after");
            Assert.That(BalloonBattleLook.ChestFlight(BalloonBattleLook.EntrySeconds).Along, Is.EqualTo(1f), "the chests with their new holders");

            float last = -1f, lastClock = -1f;
            int lastCount = 30;
            for (float t = 0f; t <= BalloonBattleLook.EntrySeconds + 0.5f; t += 0.01f)
            {
                float climb = BalloonBattleLook.Climb(t), clock = BalloonBattleLook.BobClock(t);
                int count = BalloonBattleLook.Count(30, 74, t);
                Assert.That(climb, Is.GreaterThanOrEqualTo(last), "the climb never goes back at " + t);
                Assert.That(clock, Is.GreaterThan(lastClock), "the bob's clock runs on at " + t);
                Assert.That(count, Is.GreaterThanOrEqualTo(lastCount).And.LessThanOrEqualTo(74), "the score counts up at " + t);
                Assert.That(BalloonBattleLook.SwapLift(t, 2), Is.LessThanOrEqualTo(0f), "a gainer rises");
                Assert.That(BalloonBattleLook.SwapLift(t, -1), Is.GreaterThanOrEqualTo(0f), "a loser sags");
                last = climb;
                lastClock = clock;
                lastCount = count;
            }

            Assert.That(lastCount, Is.EqualTo(74));
            Assert.That(BalloonBattleLook.Glide(BalloonBattleLook.GlideSeconds), Is.EqualTo(1f), "a glide ends in place");
        }

        [Test]
        public void ARiseWithoutAChangeOfPlaces_LiftsALittleAndSettles_CountingUp()
        {
            Assert.That(BalloonBattleLook.Rise(0f), Is.EqualTo(0f));
            Assert.That(BalloonBattleLook.Rise(BalloonBattleLook.RiseSeconds), Is.EqualTo(0f), "back in its place");
            Assert.That(BalloonBattleLook.Rise(BalloonBattleLook.RiseSeconds / 2f), Is.EqualTo(-BalloonBattleLook.RiseLift).Within(1e-4f), "a little up in the middle");
            Assert.That(BalloonBattleLook.RiseLift, Is.LessThan(BalloonBattleLook.GainLift), "gentler than a swap");
            Assert.That(BalloonBattleLook.RiseCount(0f), Is.EqualTo(0f));
            Assert.That(BalloonBattleLook.RiseCount(BalloonBattleLook.RiseSeconds), Is.EqualTo(1f), "the scores counted");
            Assert.That(BalloonBattleLook.RiseTravel(BalloonBattleLook.RiseSeconds), Is.EqualTo(BalloonBattleLook.RiseClouds).Within(1e-5f), "the clouds a little down");
        }

        [Test]
        public void TheOwnersPictures_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            var pictures = new System.Collections.Generic.List<(string, string)>
            {
                (OwnerPictures.BalloonBattle("sky"), OwnerPictures.BalloonBattleSkyFile),
                (OwnerPictures.BalloonBattleMeadow, OwnerPictures.BalloonBattleMeadow + ".png"),
                (OwnerPictures.BalloonBattle("logo"), OwnerPictures.BalloonBattle("logo") + ".png"),
                (OwnerPictures.BalloonBattle("cloud-tall"), OwnerPictures.BalloonBattle("cloud-tall") + ".png"),
                (OwnerPictures.BalloonBattle("cloud-wide"), OwnerPictures.BalloonBattle("cloud-wide") + ".png"),
                (OwnerPictures.BalloonBattleBubble, OwnerPictures.BalloonBattleBubble + ".png"),
            };
            foreach (string colour in OwnerPictures.BalloonColours)
            {
                pictures.Add((OwnerPictures.BalloonBattle("balloon-" + colour), OwnerPictures.BalloonBattle("balloon-" + colour) + ".png"));
            }

            for (int i = 1; i <= 3; i++)
            {
                pictures.Add((OwnerPictures.BalloonBattle("chest-" + i), OwnerPictures.BalloonBattle("chest-" + i) + ".png"));
            }

            foreach ((string picture, string file) in pictures)
            {
                Assert.That(File.Exists(Path.Combine(folder, file)), Is.True, file);
                Assert.That(notices, Does.Contain("| `client/Assets/Bloomlings/Art/Decor/Resources/Decor/" + file + "` |"), file);
                Assert.That(source, Does.Contain("`" + file + "`"), file);
                Assert.That(AssetSlots.Has(OwnerPictures.SlotOf(picture)), Is.True, picture);
            }
        }
    }
}
