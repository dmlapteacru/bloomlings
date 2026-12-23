using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>Lucky Mushrooms' page (the owner's pictures and preview of 2026-12-18): its layout for every glade on phones and a tablet, a mushroom's motion, the coins' flight, the rock walls between glades, its pictures.</summary>
    public class LuckyMushroomsLookTests
    {
        private static IEnumerable<(LuckyRegions R, Box Safe, float U, int Count)> Pages()
        {
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1080f, 2520f, 120f, 70f), (1536f, 2048f, 48f, 32f) })
            {
                var safe = new Box(0f, top, w, h - bottom);
                float u = DesignTokens.ScaleFor(w, h);
                foreach (LuckyGlade glade in LuckyGlades.All)
                {
                    yield return (LuckyMushroomsLook.Page(safe, u, glade.Columns, glade.Rows), safe, u, glade.Mushrooms);
                }
            }
        }

        [Test]
        public void ThePage_StacksThePreviewsRows_AndFitsEveryGlade_InTheSafeArea()
        {
            foreach ((LuckyRegions r, Box safe, float u, int count) in Pages())
            {
                string at = safe + " " + count;
                foreach (Box b in new[] { r.Info, r.Close, r.Logo, r.Saved, r.Baskets, r.Title, r.Risk, r.Finds, r.Board, r.Basket, r.Twig, r.Plate, r.Action })
                {
                    Assert.That(b.Within(safe), Is.True, at + " " + b);
                }

                Assert.That(r.Info.Right < r.Logo.Left && r.Logo.Right < r.Close.Left, Is.True, at + ": info, the logo, close");
                Assert.That(r.Logo.Bottom <= r.Saved.Top + 0.5f && r.Saved.Right < r.Baskets.Left, Is.True, at + ": the saved coins and the baskets under the logo, side by side");
                Assert.That(r.Saved.Bottom < r.Title.Top && r.Title.Bottom <= r.Risk.Top + 0.5f && r.Risk.Bottom < r.Finds.Top && r.Finds.Bottom < r.Board.Top, Is.True, at + ": the title, the snails, the finds, then the mushrooms");
                Assert.That(r.Board.Bottom < r.Twig.Top && r.Twig.Bottom < r.Basket.Bottom && r.Basket.Bottom < r.Action.Top, Is.True, at + ": Twig over the basket, the button under it");
                Assert.That(r.Plate.Right > r.Basket.CenterX && r.Plate.Bottom <= r.Basket.Bottom, Is.True, at + ": the plate over the basket's right");
                Assert.That(r.Cell, Is.LessThanOrEqualTo((LuckyMushroomsLook.MaxCell * u) + 0.01f), at);
                Assert.That(r.Cell, Is.GreaterThan(100f * u), at + ": a mushroom big enough to tap");
                for (int i = 0; i < count; i++)
                {
                    Box cell = LuckyMushroomsLook.Cell(r, i, count);
                    Assert.That(cell.Within(r.Board.Inset(-1f)), Is.True, at + " cell " + i);
                    Assert.That(LuckyMushroomsLook.CellAt(r, count, cell.CenterX, cell.CenterY), Is.EqualTo(i));
                    Assert.That(LuckyMushroomsLook.Stone(cell).Bottom, Is.EqualTo(cell.Bottom).Within(0.01f));
                    Assert.That(LuckyMushroomsLook.Standing(cell).Within(cell), Is.True);
                }
            }
        }

        [Test]
        public void AMushroom_LiftsOffItsFind_WhichPopsIn_AndASnailShakesTheBasket()
        {
            Assert.That(LuckyMushroomsLook.Lift(0f), Is.EqualTo((0f, 1f, 1f)));
            (float rise, float alpha, _) = LuckyMushroomsLook.Lift(LuckyMushroomsLook.LiftSeconds);
            Assert.That(rise > 0f && alpha == 0f, Is.True, "lifted off and gone");
            Assert.That(LuckyMushroomsLook.Pop(0f), Is.EqualTo(0f), "the find comes as the mushroom lifts");
            Assert.That(Enumerable.Range(0, 30).Select(i => LuckyMushroomsLook.Pop(i * 0.02f)).Max(), Is.GreaterThan(1f), "a little past full");
            Assert.That(LuckyMushroomsLook.Pop(1f), Is.EqualTo(1f));
            Assert.That(Enumerable.Range(0, 60).Select(i => System.Math.Abs(LuckyMushroomsLook.Shake(i * 0.02f))).Max(), Is.GreaterThan(0.005f), "the basket shakes");
            Assert.That(LuckyMushroomsLook.Shake(2f), Is.EqualTo(0f));
        }

        [Test]
        public void TheSavedCoins_FlyFromThePlate_AndCountUpAsTheyLand()
        {
            var from = new Box(400f, 1800f, 1000f, 1960f);
            var to = new Box(240f, 360f, 320f, 440f);
            Assert.That(LuckyMushroomsLook.Flight(0, -0.01f, from, to), Is.Null);
            (float x, float y, _) = LuckyMushroomsLook.Flight(0, LuckyMushroomsLook.FlightSeconds * 0.5f, from, to)!.Value;
            Assert.That(y < from.CenterY && y > to.CenterY - 400f, Is.True, "on its way up");
            Assert.That(LuckyMushroomsLook.Flight(LuckyMushroomsLook.FlightCoins - 1, LuckyMushroomsLook.FlightTotal, from, to), Is.Null, "every coin landed");
            Assert.That(LuckyMushroomsLook.Shown(10, 70, 0f), Is.EqualTo(10), "before the first lands");
            Assert.That(LuckyMushroomsLook.Shown(10, 70, LuckyMushroomsLook.FlightTotal), Is.EqualTo(70));
            int mid = LuckyMushroomsLook.Shown(10, 70, (LuckyMushroomsLook.FlightSeconds + LuckyMushroomsLook.FlightTotal) / 2f);
            Assert.That(mid > 10 && mid < 70, Is.True, "counting up as they land");
            _ = x;
        }

        [Test]
        public void TheRockWalls_CloseOverThePage_ShowTheNextGladesSign_AndOpenOnIt()
        {
            Assert.That(LuckyMushroomsLook.CloseSeconds, Is.EqualTo(0.70f), "slower than the owner's preview (0.55 s) since his word of 2026-12-23 from the phone");
            Assert.That(LuckyMushroomsLook.Walls(0f), Is.EqualTo(0f));
            Assert.That(LuckyMushroomsLook.Walls(LuckyMushroomsLook.ClosedAt), Is.EqualTo(1f));
            Assert.That(LuckyMushroomsLook.Walls(LuckyMushroomsLook.OpenAt - 0.01f), Is.EqualTo(1f));
            Assert.That(LuckyMushroomsLook.Walls(LuckyMushroomsLook.PassageSeconds), Is.EqualTo(0f));
            Assert.That(LuckyMushroomsLook.PassageSeconds, Is.InRange(2.5f, 3f));
            Assert.That(MiniGameDoors.EaseInOut(0.5f), Is.EqualTo(0.5f).Within(0.01f), "ease-in-out's middle");
            Assert.That(LuckyMushroomsLook.Sign(LuckyMushroomsLook.ClosedAt - 0.01f).Alpha, Is.EqualTo(0f), "the sign only on the closed walls");
            Assert.That(LuckyMushroomsLook.Sign(LuckyMushroomsLook.ClosedAt + 0.5f), Is.EqualTo((1f, 1f)));
            Assert.That(LuckyMushroomsLook.Sign(LuckyMushroomsLook.OpenAt).Alpha, Is.EqualTo(0f));
            foreach ((LuckyRegions _, Box safe, float u, int _) in Pages())
            {
                for (int n = 1; n <= 6; n++)
                {
                    (Box plate, Box snail, Box[] rewards) = LuckyMushroomsLook.SignCard(safe, u, n);
                    string at = safe + " " + n;
                    Assert.That(plate.Within(safe), Is.True, at + ": the sign in the safe area");
                    Assert.That(rewards.Length, Is.EqualTo(n));
                    Assert.That(snail.Within(plate) && rewards.All(b => b.Within(plate)), Is.True, at + ": on the plate");
                    Assert.That(rewards.All(b => b.Top > snail.Bottom), Is.True, at + ": the snail alone at the top");
                    Assert.That(snail.CenterX, Is.EqualTo(plate.CenterX).Within(0.5f), at);
                    Assert.That(rewards.Select(b => b.Top).Distinct().Count(), Is.EqualTo((n + LuckyMushroomsLook.SignColumns - 1) / LuckyMushroomsLook.SignColumns), at + ": rows of three");
                    for (int i = 0; i < n; i++)
                    {
                        for (int j = i + 1; j < n; j++)
                        {
                            Assert.That(rewards[i].Right <= rewards[j].Left + 0.5f || rewards[j].Right <= rewards[i].Left + 0.5f || rewards[i].Bottom <= rewards[j].Top + 0.5f || rewards[j].Bottom <= rewards[i].Top + 0.5f, Is.True, at + ": apart");
                        }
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
            var pictures = new List<(string, string)>
            {
                (OwnerPictures.LuckyBackground, OwnerPictures.LuckyBackgroundFile),
                (OwnerPictures.LuckyWallLeft, OwnerPictures.LuckyWallLeftFile),
                (OwnerPictures.LuckyWallRight, OwnerPictures.LuckyWallRightFile),
            };
            foreach (string picture in new[]
            {
                OwnerPictures.LuckyLogo, OwnerPictures.LuckyBase, OwnerPictures.LuckyMushroom, OwnerPictures.LuckyCoins, OwnerPictures.LuckyCoin,
                OwnerPictures.LuckySnail, OwnerPictures.LuckyCrystals, OwnerPictures.LuckyBasket, OwnerPictures.LuckyTicket, OwnerPictures.LuckyPlate,
                OwnerPictures.LuckyTwigIdle, OwnerPictures.LuckyTwigJoy, OwnerPictures.LuckyTwigSad, OwnerPictures.LuckyBubble,
            })
            {
                pictures.Add((picture, picture + ".png"));
            }

            Assert.That(pictures.Count, Is.EqualTo(17), "the owner's 17 pictures");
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
