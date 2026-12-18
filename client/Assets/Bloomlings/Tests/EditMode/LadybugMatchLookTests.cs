using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>Ladybug Match's page (the owner's pictures and preview of 2026-12-18): its layout for every layout on phones and a tablet, a card's turn, the passage between layouts, its pictures.</summary>
    public class LadybugMatchLookTests
    {
        private static IEnumerable<(LadybugRegions R, Box Safe, float U)> Pages()
        {
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1080f, 2520f, 120f, 70f), (1536f, 2048f, 48f, 32f) })
            {
                var safe = new Box(0f, top, w, h - bottom);
                float u = DesignTokens.ScaleFor(w, h);
                foreach (LadybugStage stage in LadybugStages.All)
                {
                    yield return (LadybugMatchLook.Page(safe, u, stage.Columns, stage.Rows), safe, u);
                }
            }
        }

        [Test]
        public void ThePage_StacksItsRows_AndFitsEveryLayout_InTheSafeArea()
        {
            foreach ((LadybugRegions r, Box safe, float u) in Pages())
            {
                string at = safe + " " + r.Columns + "x" + r.Rows;
                foreach (Box b in new[] { r.Info, r.Close, r.Logo, r.Bar, r.Timer, r.Caption, r.Board, r.Leaves })
                {
                    Assert.That(b.Within(safe), Is.True, at + " " + b);
                }

                Assert.That(r.Info.Right < r.Logo.Left && r.Logo.Right < r.Close.Left, Is.True, at + ": info, the logo, close");
                Assert.That(r.Bar.Top - (ProgressBarLook.PlaqueRise * r.Bar.Height), Is.GreaterThanOrEqualTo(r.Logo.Bottom - 1f), at + ": the bar's plaque under the logo");
                Assert.That(r.Timer.Top >= r.Bar.Bottom && r.Caption.Top >= r.Timer.Bottom, Is.True, at + ": the time left, then the caption");
                Assert.That(r.Board.Top > r.Caption.Bottom && r.Leaves.Top > r.Board.Bottom, Is.True, at + ": the cards between the caption and the leaves' card");
                Assert.That(r.Card, Is.LessThanOrEqualTo((LadybugMatchLook.MaxCard * u) + 0.01f), at);
                Assert.That(r.Card, Is.GreaterThan(90f * u), at + ": a card big enough to tap");
                Assert.That(r.Board.CenterX, Is.EqualTo(safe.CenterX).Within(1f), at);
                Assert.That(LadybugMatchLook.Card(r, (r.Columns * r.Rows) - 1).Within(r.Board.Inset(-1f)), Is.True, at + ": the last card on the board");
            }
        }

        [Test]
        public void ATap_FindsItsCard_AndTheGapsBelongToNone()
        {
            foreach ((LadybugRegions r, _, _) in Pages())
            {
                for (int i = 0; i < r.Columns * r.Rows; i++)
                {
                    Box card = LadybugMatchLook.Card(r, i);
                    Assert.That(LadybugMatchLook.CardAt(r, card.CenterX, card.CenterY), Is.EqualTo(i));
                    Assert.That(LadybugMatchLook.Picture(card).Within(card), Is.True);
                }

                Assert.That(LadybugMatchLook.CardAt(r, r.Board.Left - r.Card, r.Board.Top), Is.EqualTo(-1), "off the board");
            }
        }

        [Test]
        public void ACard_TurnsOver_NarrowingToItsEdge_ThenShowsItsNewFace()
        {
            Assert.That(LadybugMatchLook.Turn(-0.1f), Is.EqualTo((1f, false, 1f)), "before the turn, the old face");
            (float w, bool face, float lift) = LadybugMatchLook.Turn(LadybugMatchLook.TurnSeconds * 0.25f);
            Assert.That(w > 0f && w < 1f && !face && lift > 1f, Is.True, "narrowing on the old face, lifted");
            (w, face, _) = LadybugMatchLook.Turn(LadybugMatchLook.TurnSeconds * 0.75f);
            Assert.That(w > 0f && w < 1f && face, Is.True, "widening on the new face");
            Assert.That(LadybugMatchLook.Turn(LadybugMatchLook.TurnSeconds), Is.EqualTo((1f, true, 1f)), "turned");
            Assert.That(LadybugMatchLook.Shake(0f), Is.EqualTo(0f));
            Assert.That(Enumerable.Range(0, 40).Select(i => System.Math.Abs(LadybugMatchLook.Shake(i * 0.02f))).Max(), Is.GreaterThan(0.01f), "a miss shakes while held");
            Assert.That(LadybugMatchLook.Shake(LadybugMatchLook.MissHold), Is.EqualTo(0f), "and is still when it turns back");
            Assert.That(LadybugMatchLook.Pop(LadybugMatchLook.PopSeconds * 0.5f).Scale, Is.GreaterThan(1f));
            Assert.That(LadybugMatchLook.Pop(LadybugMatchLook.PopSeconds), Is.EqualTo((1f, 1f)), "a found pair rests with its check");
            Assert.That(LadybugMatchLook.Revealing(1.9f) && !LadybugMatchLook.Revealing(LadybugMatchLook.RevealSeconds), Is.True, "the golden pair's two seconds");
        }

        [Test]
        public void ThePassage_RunsTheLadybugToTheDew_TurnsTheLeaf_AndDealsTheRowsInTurn()
        {
            var board = new Box(100f, 600f, 900f, 1400f);
            Assert.That(LadybugMatchLook.Runner(board, 200f, LadybugMatchLook.HoldSeconds - 0.01f), Is.Null, "the last pair's pop first");
            float x0 = LadybugMatchLook.Runner(board, 200f, LadybugMatchLook.HoldSeconds)!.Value.X;
            float x1 = LadybugMatchLook.Runner(board, 200f, LadybugMatchLook.HoldSeconds + LadybugMatchLook.RunSeconds)!.Value.X;
            Box dew = LadybugMatchLook.Dew(board, 200f);
            Assert.That(x0 < x1 && x1 < dew.CenterX && dew.Bottom < board.Top + 100f, Is.True, "along the top edge to the dew drop over its right");
            Assert.That(LadybugMatchLook.DewScale(LadybugMatchLook.HoldSeconds + 0.3f), Is.GreaterThan(0.9f), "the drop with the next reward");
            Assert.That(LadybugMatchLook.Cover(LadybugMatchLook.CoverAt - 0.01f), Is.EqualTo(0f));
            Assert.That(LadybugMatchLook.Cover(LadybugMatchLook.SwapAt - 0.001f), Is.GreaterThan(0.99f), "the leaf covers the board at the swap");
            Assert.That(LadybugMatchLook.Cover(LadybugMatchLook.SwapAt + LadybugMatchLook.CoverSeconds), Is.EqualTo(0f), "and turns away");
            Assert.That(LadybugMatchLook.Deal(0, LadybugMatchLook.SwapAt).Alpha, Is.EqualTo(0f), "nothing dealt under the leaf");
            float half = LadybugMatchLook.SwapAt + (LadybugMatchLook.DealSeconds / 2f);
            Assert.That(LadybugMatchLook.Deal(0, half).Alpha, Is.GreaterThan(LadybugMatchLook.Deal(2, half).Alpha), "row by row");
            float end = LadybugMatchLook.PassageSeconds(6);
            Assert.That(LadybugMatchLook.Deal(5, end), Is.EqualTo((1f, 0f, 1f)), "every row lies at the end");
            Assert.That(LadybugMatchLook.PassageSeconds(3) >= 1.5f && end <= 2.5f, Is.True, "the addendum's 1.5–2.5 s for a new map");
        }

        [Test]
        public void TheOwnersPictures_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            var pictures = new List<(string, string)>
            {
                (OwnerPictures.LadybugBackground, OwnerPictures.LadybugBackgroundFile),
                (OwnerPictures.LadybugLogo, OwnerPictures.LadybugLogo + ".png"),
                (OwnerPictures.LadybugCardBack, OwnerPictures.LadybugCardBack + ".png"),
                (OwnerPictures.LadybugCardFront, OwnerPictures.LadybugCardFront + ".png"),
                (OwnerPictures.LadybugCardGold, OwnerPictures.LadybugCardGold + ".png"),
                (OwnerPictures.LadybugLeaf, OwnerPictures.LadybugLeaf + ".png"),
                (OwnerPictures.LadybugCheck, OwnerPictures.LadybugCheck + ".png"),
                (OwnerPictures.LadybugRunner, OwnerPictures.LadybugRunner + ".png"),
                (OwnerPictures.LadybugBubble, OwnerPictures.LadybugBubble + ".png"),
            };
            foreach (LadybugItem item in System.Enum.GetValues(typeof(LadybugItem)))
            {
                string picture = OwnerPictures.LadybugItemPicture(item);
                pictures.Add((picture, picture + ".png"));
            }

            Assert.That(pictures.Count, Is.EqualTo(25), "the owner's 25 pictures");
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
