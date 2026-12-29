using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The opening of a mini-game's last chest (the owner's words of 2026-12-23): its phases in order, its motion without a jump, everything
    /// at rest at its end, its layout on phones and a tablet for one to five rewards, its taps and sounds, every game's plan, and its sheets.
    /// </summary>
    public class ChestOpeningTests
    {
        private const float Tapped = 2.4f, End = Tapped + 5f;

        private static readonly ChestRig Rig = ChestRig.Sprout;

        /// <summary>Sprig's Garden's page with its last garden on the screens it must fit.</summary>
        private static IEnumerable<(ChestOpeningLayout L, Box Safe, SprigGardenRegions R, string Name)> Pages()
        {
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1080f, 2520f, 120f, 70f), (1536f, 2048f, 48f, 32f) })
            {
                var safe = new Box(0f, top, w, h - bottom);
                float u = DesignTokens.ScaleFor(w, h);
                GardenStage last = GardenStages.All[GardenStages.All.Count - 1];
                var game = new SprigGardenGame();
                SprigGardenRegions r = SprigGardenLook.Page(safe, u, last.Width, last.Height, game.FitColumns, game.FitRows);
                yield return (ChestOpening.Layout(new Box(0f, 0f, w, h), safe, ProgressBarLook.Parts(r.Bar).Final, r.Find, u), safe, r, w + "×" + h);
            }
        }

        private static ChestOpeningLayout Phone() => Pages().First().L;

        /// <summary>The seconds since the tap <paramref name="t"/> seconds after the landing, the chest tapped at <see cref="Tapped"/>.</summary>
        private static float Tau(float t) => t < Tapped ? ChestOpening.Waiting : t - Tapped;

        [Test]
        public void ThePhases_ComeInOrder()
        {
            float[] before = { 0f, ChestOpening.SwellAt, ChestOpening.CrouchAt, ChestOpening.DropAt, ChestOpening.JumpAt, ChestOpening.FlipAt, ChestOpening.LandAt, ChestOpening.WordsAt, ChestOpening.ReadyAt };
            float[] after = { 0f, ChestOpening.OpenAt, ChestOpening.RewardAt, ChestOpening.SwapAt, ChestOpening.CountAt, ChestOpening.SettledAt, ChestOpening.CountAt + ChestOpening.CountSeconds, ChestOpening.BarBackAt, ChestOpening.CheckAt, ChestOpening.ButtonAt, ChestOpening.DoneAt };
            Assert.That(before, Is.Ordered.And.Unique, "from the show's beginning");
            Assert.That(after, Is.Ordered.And.Unique, "from the tap");
            Assert.That(ChestOpening.FlipAt + ChestOpening.FlipSeconds, Is.LessThan(ChestOpening.WordsAt), "the sign stands before \"Tap to open\" comes");
            Assert.That(ChestOpening.JumpAt, Is.LessThan(ProgressMotion.Seconds), "the chest leaps as the bar's fill comes to it");
            Assert.That(ChestOpening.WordsAt, Is.EqualTo(1.2f).Within(0.05f), "no long wait before it can be opened");
            Assert.That(ChestOpening.OpenAt, Is.EqualTo(0.35f).Within(0.02f), "one crouch, then the lid");
            Assert.That(ChestOpening.CountAt + ChestOpening.CountSeconds, Is.EqualTo(1.25f).Within(0.02f), "the first reward out and counted");
            Assert.That(ChestOpening.LastDown, Is.LessThan(ChestOpening.ButtonAt), "\"Play again\" comes once the last piece lies");
        }

        [Test]
        public void MoreRewards_StretchTheEndALittle_NeverPastTwoAndAHalfSeconds()
        {
            Assert.That(ChestOpening.MaxRewards, Is.EqualTo(5));
            Assert.That(ChestOpening.Later(1), Is.EqualTo(0f), "one reward: the times as they are");
            for (int count = 1; count <= ChestOpening.MaxRewards; count++)
            {
                float later = ChestOpening.Later(count), end = ChestOpening.DoneAt + later;
                Assert.That(count == 1 || later > ChestOpening.Later(count - 1), Is.True, count + " rewards take a little longer");
                Assert.That(end, Is.LessThan(2.5f), count + " rewards: from the tap to \"Play again\"");
                for (int i = 0; i < count; i++)
                {
                    Assert.That(ChestOpening.RewardOut(i, ChestOpening.SettledAt + later).Shown && ChestOpening.Count(i, 1000, ChestOpening.DoneAt + later).Popped > 0.15f, Is.True, "reward " + i + " of " + count + " is up and counted by the end");
                }

                Assert.That(ChestOpening.BarBack(ChestOpening.BarBackAt + later - 0.001f, count).Chest, Is.Zero);
                Assert.That(ChestOpening.Again(ChestOpening.ButtonAt + later - 0.001f, count).Scale, Is.Zero);
                Assert.That(ChestOpening.Again(end, count).Scale, Is.EqualTo(1f).Within(0.021f));
            }

            Assert.That((ChestOpening.Later(0), ChestOpening.Later(9)), Is.EqualTo((ChestOpening.Later(1), ChestOpening.Later(5))), "none and too many are taken as one and five");
        }

        [Test]
        public void ThePageLeaves_ThePanelTurnsOver_TheDuskStays()
        {
            Assert.That(ChestOpening.Drop(0f, 0f, 2f).Y, Is.Zero);
            Assert.That(ChestOpening.Drop(ChestOpening.JumpAt + 0.4f, 0f, 2f).Y, Is.GreaterThan(1500f), "the beds are off the page before the chest lands");
            Assert.That(ChestOpening.Panel(0f), Is.EqualTo((1f, 1f, 0f, 0f)), "the panel's face");
            (float height, float near, float lift, float rock) = ChestOpening.Panel(End);
            Assert.That(height, Is.EqualTo(-1f).Within(1e-3f), "the sign");
            Assert.That((near - 1f, lift, rock), Is.EqualTo((0f, 0f, 0f)).Within(1e-2f), "at rest");
            Assert.That(ChestOpening.DropIn(0f).Alpha, Is.Zero, "a page without a panel: no sign yet");
            (float over, float swing, float clear) = ChestOpening.DropIn(End);
            Assert.That((over, swing, clear), Is.EqualTo((0f, 0f, 1f)).Within(1e-2f), "then dropped in and still");
            Assert.That(ChestOpening.Dusk(0f, ChestOpening.Waiting), Is.Zero);
            Assert.That(ChestOpening.Dusk(3f, ChestOpening.Waiting), Is.EqualTo(1f));
            Assert.That(ChestOpening.Dusk(End, End - Tapped), Is.EqualTo(0.78f).Within(1e-3f), "a little lighter round the open chest");
            Assert.That(ChestOpening.Shake(ChestOpening.LandAt + 0.01f, ChestOpening.Waiting).Y, Is.GreaterThan(5f), "the landing shakes the page");
            Assert.That(ChestOpening.Shake(ChestOpening.LandAt + 0.6f, ChestOpening.Waiting), Is.EqualTo((0f, 0f)));
        }

        /// <summary>
        /// Everything that moves, looked at every thousandth of a second: no value may jump by more than a frame's fast motion allows in
        /// that time, so nothing pops in or out but at the moments made for it (the lid's picture changing under its flash).
        /// </summary>
        [Test]
        public void NothingJumps()
        {
            foreach ((ChestOpeningLayout l, _, _, string name) in Pages())
            {
                float v = l.V;
                var tracks = new (string What, float Most, Func<float, float> At)[]
                {
                    ("the chest across", 8f * v, t => ChestOpening.Chest(l, Rig, t, Tau(t)).X),
                    ("the chest down", 14f * v, t => ChestOpening.Chest(l, Rig, t, Tau(t)).Y),
                    ("its width", 0.03f * v, t => ChestOpening.Chest(l, Rig, t, Tau(t)).ScaleX),
                    ("its height", 0.03f * v, t => ChestOpening.Chest(l, Rig, t, Tau(t)).ScaleY),
                    ("its turn", 0.8f, t => ChestOpening.Chest(l, Rig, t, Tau(t)).Turn),
                    ("its shade", 0.02f, t => ChestOpening.Shade(l, t).Alpha),
                    ("the beds", 14f, t => Math.Min(3000f, ChestOpening.Drop(t, 0f, 2.2f).Y)),
                    ("the panel", 0.03f, t => ChestOpening.Panel(t).Height),
                    ("the sign's rock", 0.1f, t => ChestOpening.Panel(t).Rock),
                    ("the dusk", 0.01f, t => ChestOpening.Dusk(t, Tau(t))),
                    ("the lid's turn", 3f, t => t < Tapped ? 0f : ChestOpening.LidTurn(Tau(t))),
                    ("the coins in the box", 0.02f, t => ChestOpening.Coins(Tau(t))),
                    ("the light in the box", 0.02f, t => ChestOpening.Light(Tau(t))),
                    ("the clasp's light", 0.03f, t => ChestOpening.Clasp(Tau(t))),
                    ("the sign dropping in", 8f, t => ChestOpening.DropIn(t).Over),
                    ("the words' size", 0.03f, t => ChestOpening.Words(t, Tau(t))),
                    ("the reward down", 5f * v, t => ChestOpening.Reward(0, 1, l, Math.Max(ChestOpening.RewardAt, Tau(t))).Y),
                    ("the fifth reward across", 5f * v, t => ChestOpening.Reward(4, 5, l, Math.Max(ChestOpening.RewardAt, Tau(t))).X),
                    ("the button", 0.04f, t => ChestOpening.Again(Tau(t), 5).Scale),
                };
                foreach ((string what, float most, Func<float, float> at) in tracks)
                {
                    float last = at(0f);
                    for (int i = 1; i <= End * 1000f; i++)
                    {
                        float now = at(i / 1000f);
                        Assert.That(Math.Abs(now - last), Is.LessThanOrEqualTo(most), name + ": " + what + " at " + (i / 1000f) + " s");
                        last = now;
                    }
                }
            }
        }

        [Test]
        public void ThePieces_FlyWithoutAJump_AndLieStillAtTheEnd()
        {
            ChestOpeningLayout l = Phone();
            for (int i = 0; i < ChestOpening.PieceCount; i++)
            {
                bool was = false;
                ChestPose last = default;
                for (int k = 0; k <= 5000; k++)
                {
                    float tau = ChestOpening.OpenAt + (k / 1000f);
                    bool inside = ChestOpening.Piece(i, l, tau, true, out ChestPiece a), outside = ChestOpening.Piece(i, l, tau, false, out ChestPiece b);
                    Assert.That(inside && outside, Is.False, "a piece is behind the front wall or before it, never both");
                    ChestPose pose = inside ? a.Pose : b.Pose;
                    if (was && (inside || outside))
                    {
                        Assert.That(Math.Abs(pose.X - last.X) + Math.Abs(pose.Y - last.Y), Is.LessThan(8f), "piece " + i + " at tap+" + tau);
                    }
                    else if (was)
                    {
                        Assert.That(last.X < 0f || last.X > l.Screen.Width, Is.True, "piece " + i + " goes off the page, at tap+" + tau);
                    }

                    was = inside || outside;
                    last = pose;
                }
            }

            List<ChestPiece> end = Lying(l, ChestOpening.LastDown + 0.01f), later = Lying(l, 30f);
            Assert.That(ChestOpening.PieceCount, Is.EqualTo(14));
            Assert.That(later.Count, Is.EqualTo(8), "eight pieces stay on the ground");
            Assert.That(later.Select(q => (q.Pose.X, q.Pose.Y)), Is.EqualTo(end.Select(q => (q.Pose.X, q.Pose.Y))), "where they came to rest");
        }

        private static List<ChestPiece> Lying(ChestOpeningLayout l, float tau)
        {
            var pieces = new List<ChestPiece>();
            for (int i = 0; i < ChestOpening.PieceCount; i++)
            {
                if (ChestOpening.Piece(i, l, tau, false, out ChestPiece piece))
                {
                    pieces.Add(piece);
                }
            }

            return pieces;
        }

        [Test]
        public void AtTheEnd_AllRests_ButTheSoftBreath()
        {
            ChestOpeningLayout l = Phone();
            float tau = ChestOpening.DoneAt + ChestOpening.Later(ChestOpening.MaxRewards) + 1f;
            ChestPose chest = ChestOpening.Chest(l, Rig, Tapped + tau, tau);
            Assert.That((chest.X, chest.Y, chest.Turn), Is.EqualTo((l.X, l.Ground, 0f)));
            Assert.That(chest.ScaleY / l.Scale(Rig), Is.EqualTo(1f).Within(0.01f));
            Assert.That(ChestOpening.LidTurn(tau), Is.EqualTo(ChestRig.OpenTurn).Within(0.05f), "the lid as the open picture has it");
            Assert.That(ChestOpening.Coins(tau), Is.EqualTo(1f).Within(1e-3f));
            Assert.That(ChestOpening.Clasp(tau), Is.Zero);
            Assert.That(ChestOpening.Words(Tapped + tau, tau), Is.Zero, "no \"Tap to open\" any more");
            Assert.That(ChestOpening.BarBack(tau, 5), Is.EqualTo((1f, 1f, 0f)).Within(1e-3f), "the open chest with its check on the bar");
            Assert.That(ChestOpening.Again(tau, 5).Scale, Is.EqualTo(1f).Within(0.021f));
            Assert.That(ChestOpening.Again(tau, 5).Down, Is.Zero);
            for (int count = 1; count <= ChestOpening.MaxRewards; count++)
            {
                for (int i = 0; i < count; i++)
                {
                    ChestPose reward = ChestOpening.Reward(i, count, l, tau);
                    (float x, float y, float size) = l.Slot(i, count);
                    Assert.That((reward.X, reward.Y), Is.EqualTo((x, y)).Within(6.1f * l.V), "the reward in its place, hanging softly");
                    Assert.That(reward.ScaleX, Is.EqualTo(size * l.V).Within(0.01f));
                    Assert.That((ChestOpening.Count(i, 300, tau).Shown, ChestOpening.Count(i, 2, tau).Shown), Is.EqualTo((300, 2)));
                    Assert.That(ChestOpening.CoinTurn(i, tau), Is.Zero, "the coin faces the player");
                }
            }
        }

        [Test]
        public void TheShow_FitsTheSafeArea_ForOneToFiveRewards()
        {
            float half = ChestOpening.IconSize / 2f;
            foreach ((ChestOpeningLayout l, Box safe, SprigGardenRegions r, string name) in Pages())
            {
                Assert.That(l.Sign.Within(safe) && l.Button.Within(safe), Is.True, name + ": the sign and the button");
                Assert.That(l.Sign.Top, Is.GreaterThan(r.Bar.Bottom), name + ": the sign under the bar, where the panel was");
                Assert.That(l.TapY + (ChestOpening.TapLetters * 0.7f * l.V), Is.LessThan(safe.Bottom), name + ": \"Tap to open\"");
                Assert.That(l.V, Is.InRange(l.U * 0.72f, l.U), name + ": never small beside the page");
                float lid = l.Ground - ((Rig.FootY - Rig.TopOpen) * l.Scale(Rig)), wide = ChestOpening.ChestWidth * l.V;
                Assert.That(l.X - (wide / 2f), Is.GreaterThan(safe.Left), name);
                for (int count = 1; count <= ChestOpening.MaxRewards; count++)
                {
                    float left = float.MaxValue, worded = float.MaxValue;
                    foreach (int i in Enumerable.Range(0, count).OrderBy(i => l.Slot(i, count).X))
                    {
                        (float x, float y, float size) = l.Slot(i, count);
                        float s = half * size * l.V;
                        string which = name + ", reward " + i + " of " + count;
                        Assert.That(new Box(x - s, y - s, x + s, y + s).Within(safe), Is.True, which);
                        Assert.That(y - s, Is.GreaterThan(l.Sign.Bottom - (26f * l.U)), which + ": under the sign's board (its leaves hang a little lower)");
                        float count1 = y + ((ChestOpening.CountDown + (0.42f * ChestOpening.CountLetters)) * size * l.V);
                        Assert.That(count1, Is.LessThan(lid + (22f * l.V)), which + ": its count over the open lid");
                        Assert.That(left == float.MaxValue || x - s > left, Is.True, which + ": clear of the one beside it");
                        left = x + s;

                        // The count's room: the longest one is shrunk to it, so it may never reach the next one's or the screen's edge.
                        float room = ChestOpening.CountRoom(count) * l.V / 2f;
                        Assert.That(x - room >= safe.Left && x + room <= safe.Right && (worded == float.MaxValue || x - room >= worded), Is.True, which + ": room for a long count");
                        Assert.That(room / s, Is.GreaterThan(0.9f), which + ": about as wide as its icon at least");
                        worded = x + room;
                    }
                }

                foreach (ChestPiece piece in Lying(l, 30f))
                {
                    float s = 46f * piece.Pose.ScaleY;
                    var at = new Box(piece.Pose.X - s, piece.Pose.Y - s, piece.Pose.X + s, piece.Pose.Y + s);
                    Assert.That(at.Within(new Box(safe.Left, l.Ground - (60f * l.V), safe.Right, safe.Bottom)), Is.True, name + ": the treasure on the grass, clear of every reward");
                    Assert.That(at.Right < l.Button.Left + (0.12f * l.Button.Width) || at.Left > l.Button.Right - (0.12f * l.Button.Width) || at.Bottom < l.Button.Top + (0.1f * l.Button.Height), Is.True, name + ": and of the button");
                }
            }
        }

        [Test]
        public void TheChest_StartsInItsPlaceOnTheBar_AndComesBackThere()
        {
            foreach ((ChestOpeningLayout l, _, SprigGardenRegions r, string name) in Pages())
            {
                Box bar = ProgressBarLook.Parts(r.Bar).Final;
                foreach (ChestRig rig in ChestRig.All)
                {
                    ChestPose rest = ChestOpening.AtRest(rig, bar), start = ChestOpening.Chest(l, rig, 0f, ChestOpening.Waiting);
                    Assert.That((start.X, start.Y, start.ScaleX, start.ScaleY, start.Turn), Is.EqualTo((rest.X, rest.Y, rest.ScaleX, rest.ScaleY, 0f)).Within(1e-3f), name + " " + rig.Picture);
                    Assert.That((l.BarX, l.BarFoot, l.BarScale(rig)), Is.EqualTo((rest.X, rest.Y, rest.ScaleX)).Within(1e-3f), name + " " + rig.Picture);
                    Assert.That(rest.Y - ((rig.FootY - rig.TopShut) * rest.ScaleY), Is.GreaterThan(bar.Top), name + " " + rig.Picture + ": inside its box");
                }
            }
        }

        [Test]
        public void TheLid_MeetsBothPictures_OfEveryChest()
        {
            foreach (ChestRig rig in ChestRig.All)
            {
                (float lip, float top) = ChestOpening.LidRows(rig, 0f);
                Assert.That((lip, top), Is.EqualTo((rig.Seam, rig.TopShut)).Within(0.01f), rig.Picture + ", shut: at the seam");
                Box shut = ChestOpening.ShutLid(rig, 0f).At;
                Assert.That((shut.Left, shut.Top, shut.Right, shut.Bottom), Is.EqualTo((rig.Lid.At.Left, rig.Lid.At.Top, rig.Lid.At.Right, rig.Lid.At.Bottom)).Within(0.01f), rig.Picture + ": the lid's picture as it is");
                (lip, top) = ChestOpening.LidRows(rig, ChestRig.OpenTurn);
                Assert.That((lip, top), Is.EqualTo((rig.Lip, rig.TopOpen)).Within(0.01f), rig.Picture + ", open: at the open picture's lip and top");
                ChestPart whole = rig.LidOpen.Rows(0f, rig.FootY, 0f, rig.FootY);
                Assert.That((whole.Cell.Top, whole.Cell.Bottom, whole.At.Top, whole.At.Bottom), Is.EqualTo((rig.LidOpen.Cell.Top, rig.LidOpen.Cell.Bottom, rig.LidOpen.At.Top, rig.LidOpen.At.Bottom)).Within(0.6f), rig.Picture + ": a part between rows beyond it is all of it");
                Assert.That(rig.Clasped, Is.EqualTo(rig.Lid.At.Bottom > rig.Seam + 20f), rig.Picture + ": a clasped lid hangs over the front");
                float last = float.MaxValue;
                for (float turn = 34f; turn <= 118f; turn += 2f)
                {
                    lip = ChestOpening.LidRows(rig, turn).Lip;
                    Assert.That(lip, Is.LessThan(last), rig.Picture + ": the lip goes up as the lid turns, " + turn);
                    last = lip;
                }
            }
        }

        [Test]
        public void TheQuickOpening_TakesUnderASecond_WithoutAJump_AndRestsOpen()
        {
            Assert.That(ChestOpening.QuickSeconds(1), Is.InRange(0.8f, 1f), "one reward");
            Assert.That(ChestOpening.QuickSeconds(3), Is.InRange(ChestOpening.QuickSeconds(1), 1.3f), "a few more");
            foreach (ChestRig rig in ChestRig.All)
            {
                foreach (float width in new[] { 200f, 300f })
                {
                    var box = new Box(400f, 900f, 400f + width, 900f + width);
                    ChestOpeningLayout l = ChestOpening.QuickLayout(box);
                    ChestPose rest = ChestOpening.AtRest(rig, box), start = ChestOpening.QuickChest(l, rig, 0f), end = ChestOpening.QuickChest(l, rig, 2f);
                    Assert.That((start.X, start.Y, start.ScaleX, start.ScaleY), Is.EqualTo((rest.X, rest.Y, rest.ScaleX, rest.ScaleY)).Within(1e-3f), rig.Picture + ": it starts as the page showed it");
                    Assert.That((end.X, end.Y, end.ScaleY / rest.ScaleY), Is.EqualTo((rest.X, rest.Y, 1f)).Within(0.01f), rig.Picture + ": and stands there open");
                    var tracks = new (string What, float Most, Func<float, float> At)[]
                    {
                        ("the chest down", 14f * l.V, t => ChestOpening.QuickChest(l, rig, t).Y),
                        ("its height", 0.03f * l.V, t => ChestOpening.QuickChest(l, rig, t).ScaleY),
                        ("the lid", 3f, t => ChestOpening.LidTurn(ChestOpening.QuickTau(t)) * ChestOpening.QuickCrouch(t)),
                        ("the light", 0.03f, t => ChestOpening.Light(ChestOpening.QuickTau(t)) * ChestOpening.QuickCrouch(t)),
                        ("the clasp's light", 0.03f, t => ChestOpening.Clasp(ChestOpening.QuickTau(t)) * ChestOpening.QuickCrouch(t)),
                        ("the reward", 6f * l.V, t => ChestOpening.Reward(0, 1, l, Math.Max(ChestOpening.RewardAt, ChestOpening.QuickRewardTau(t))).Y),
                    };
                    foreach ((string what, float most, Func<float, float> at) in tracks)
                    {
                        float last = at(0f);
                        for (int i = 1; i <= 2000; i++)
                        {
                            float now = at(i / 1000f);
                            Assert.That(Math.Abs(now - last), Is.LessThanOrEqualTo(most), rig.Picture + ": " + what + " at " + (i / 1000f) + " s");
                            last = now;
                        }
                    }

                    (float x, float y, float size) = l.Slot(0, 1);
                    float lid = l.Ground - ((rig.FootY - rig.TopOpen) * l.Scale(rig));
                    Assert.That(x, Is.EqualTo(box.CenterX).Within(0.01f));
                    Assert.That(y + ((ChestOpening.CountDown + (0.42f * ChestOpening.CountLetters)) * size * l.V), Is.LessThan(lid + (22f * l.V)), rig.Picture + ": the reward over the open lid");
                }
            }

            float whole = ChestOpening.QuickSeconds(1);
            ChestOpeningLayout at300 = ChestOpening.QuickLayout(new Box(0f, 0f, 300f, 300f));
            for (int i = 0; i < ChestOpening.QuickPieceCount; i++)
            {
                int seen = 0;
                ChestPose last = default;
                for (int k = 0; k <= 1500; k++)
                {
                    bool inside = ChestOpening.QuickPiece(i, at300, k / 1000f, true, out ChestPiece a), outside = ChestOpening.QuickPiece(i, at300, k / 1000f, false, out ChestPiece b);
                    Assert.That(inside && outside, Is.False);
                    if (inside || outside)
                    {
                        ChestPose pose = inside ? a.Pose : b.Pose;
                        Assert.That(k / 1000f, Is.LessThan(whole + 0.03f), "piece " + i + " is gone by the end");
                        Assert.That(seen == 0 || Math.Abs(pose.X - last.X) + Math.Abs(pose.Y - last.Y) < 8f, Is.True, "piece " + i + " flies without a jump");
                        last = pose;
                        seen++;
                    }
                }

                Assert.That(seen, Is.GreaterThan(400), "piece " + i);
                Assert.That(last.ScaleY, Is.LessThan(0.01f), "piece " + i + " shrinks away, it never pops out");
            }

            Assert.That(ChestOpening.Count(0, 300, ChestOpening.QuickRewardTau(whole)).Shown, Is.EqualTo(300), "counted by the end");
        }

        [Test]
        public void EveryGamesPlan_HasItsTitleAndItsThings()
        {
            Assert.That(ChestPlan.All.Select(q => q.Rig), Is.EqualTo(new[] { ChestRig.Sprout, ChestRig.Purple, ChestRig.Purple, ChestRig.Purple, ChestRig.Purple, ChestRig.Red, ChestRig.Red, ChestRig.Red, ChestRig.Purple, ChestRig.Red, ChestRig.Red, ChestRig.Purple }), "the garden's, Slingshot+'s, the nectar's, the drip's, Ladybug Match's, Butterfly Catch's, Flower Pop's, Summer Bingo's, the pass' gift, Lucky Catch's (its last and its first), Movie Night's");
            Assert.That((ChestPlan.Butterfly.Small, ChestPlan.FlowerPop.Small, ChestPlan.Bingo.Small), Is.EqualTo((ChestRig.Purple, ChestRig.Purple, ChestRig.Purple)), "purple chests on the way to the red one");
            Assert.That((ChestPlan.LuckyCatchFirst.Small, ChestPlan.LuckyCatch.Small), Is.EqualTo((ChestRig.Wood, ChestRig.Purple)), "Lucky Catch's wooden one, then its purple one");
            Assert.That(ChestPlan.Garden.Turns && ChestPlan.Garden.Earth && !ChestPlan.Droplet.Turns && !ChestPlan.Droplet.Earth, Is.True, "the garden's panel turns over and its chest lands in earth");
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder), strings = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "UI", "Localization", "Resources", "Strings_en.csv"));
            foreach (ChestPlan plan in ChestPlan.All)
            {
                Assert.That(plan.TitleKey == null || strings.Contains("\n" + plan.TitleKey + ","), Is.True, plan.TitleKey);
                Assert.That(plan.Things, Is.Not.Empty, plan.TitleKey);
                Assert.That(plan.Pad == null || File.Exists(Path.Combine(folder, plan.Pad + ".png")), Is.True, plan.TitleKey);
                foreach (ChestThing thing in plan.Things)
                {
                    Assert.That(File.Exists(Path.Combine(folder, thing.Picture + ".png")), Is.True, thing.Picture);
                    Assert.That(thing.Size, Is.InRange(80f, 130f), thing.Picture + ": about a coin's size");
                }
            }
        }

        [Test]
        public void AFloor_BringsTheChestNearer_WithRoomLeftUnderIt()
        {
            foreach ((ChestOpeningLayout l, Box safe, SprigGardenRegions r, string name) in Pages())
            {
                foreach (float floor in new[] { 0f, l.Ground - 100f, l.Ground + 90f, safe.Bottom })
                {
                    ChestOpeningLayout at = ChestOpening.Layout(l.Screen, safe, l.Bar, r.Find, l.U, floor);
                    Assert.That(at.Ground, Is.InRange(l.Ground - 0.01f, Math.Max(l.Ground, floor) + 0.01f), name);
                    Assert.That(at.Button.Within(safe) && at.Button.Top >= at.Ground + (150f * at.V), Is.True, name + ": the button under the treasure");
                    float lid = at.Ground - ((Rig.FootY - Rig.TopOpen) * at.Scale(Rig));
                    Assert.That(at.RewardY + ((ChestOpening.CountDown + (0.42f * ChestOpening.CountLetters)) * at.V), Is.LessThan(lid + (22f * at.V)), name + ": the count over the lid");
                    Assert.That(at.RewardY - (ChestOpening.IconSize / 2f * at.V), Is.GreaterThan(at.Sign.Bottom - (26f * at.U)), name + ": the reward under the sign");
                }
            }
        }

        [Test]
        public void TheMesh_HoldsEveryLayer()
        {
            var mesh = new ChestMesh();
            int room = mesh.Positions.Length / 2, most = 0;
            foreach ((ChestOpeningLayout l, _, _, string name) in Pages())
            {
                for (int i = 0; i <= End * 60f; i++)
                {
                    float t = i / 60f, tau = Tau(t);
                    ChestPose chest = ChestOpening.Chest(l, Rig, t, tau);
                    mesh.Clear();
                    ChestOpening.AddLight(mesh, l, chest, t, tau);
                    ChestOpening.AddGround(mesh, l, t, tau, earth: true);
                    ChestOpening.AddDust(mesh, l, t);
                    ChestOpening.AddLeak(mesh, l, Rig, chest, t, tau);
                    ChestOpening.AddBeam(mesh, l, Rig, chest, tau);
                    ChestOpening.AddTapRing(mesh, l, tau);
                    most = Math.Max(most, mesh.VertexCount);
                    Assert.That(mesh.IndexCount, Is.EqualTo(mesh.VertexCount / 4 * 6));
                    Assert.That(Enumerable.Range(0, mesh.IndexCount).All(k => mesh.Indices[k] < mesh.VertexCount), Is.True, name + " at " + t);
                    Assert.That(Enumerable.Range(0, mesh.VertexCount * 2).All(k => !float.IsNaN(mesh.Positions[k]) && mesh.Uvs[k] >= 0f && mesh.Uvs[k] <= 1f), Is.True, name + " at " + t);
                }
            }

            Assert.That(most, Is.InRange(40, room * 9 / 10), "every layer at once, with room left (a layer that found none would be dropped)");
        }

        [Test]
        public void ATap_OpensOnceTheWordsAreDue_AndEverySoundPlaysOnce()
        {
            var end = new ChestEnd(ChestPlan.Garden);
            const float start = 10f;
            var heard = new List<SoundCue>();
            void Listen(float now)
            {
                while (end.Sound(now, out SoundCue cue))
                {
                    heard.Add(cue);
                }
            }

            Listen(start);
            Assert.That(!end.Runs(start) && !end.Tap(start) && heard.Count == 0, Is.True, "nothing before the last stage is won");
            end.Start(start);
            end.Start(start + 3f);
            Assert.That(end.StartedAt, Is.EqualTo(start), "it begins once");
            Assert.That(!end.Runs(start - 0.1f) && end.Runs(start) && end.Tau(start) == ChestOpening.Waiting, Is.True);
            Assert.That(end.Tap(start + ChestOpening.TapFrom - 0.05f), Is.False, "too early");
            for (float now = start; now < start + 5f; now += 1f / 60f)
            {
                Listen(now);
            }

            Assert.That(heard, Is.EqualTo(new[] { SoundCue.Dig }), "the landing, then it waits");
            Assert.That(end.Tap(start + 5f) && end.TappedAt == start + 5f, Is.True);
            Assert.That(end.Tap(start + 5.2f) || end.TappedAt != start + 5f, Is.False, "once");
            for (float now = start + 5f; now < start + 9f; now += 1f / 60f)
            {
                Listen(now);
            }

            Assert.That(heard, Is.EqualTo(new[] { SoundCue.Dig, SoundCue.Key, SoundCue.Win, SoundCue.Clear, SoundCue.Clear, SoundCue.Clear }));
            end.Reset();
            heard.Clear();
            Assert.That((end.StartedAt, end.TappedAt, end.Runs(start + 9f)), Is.EqualTo((-1f, -1f, false)), "a new game");
            end.Start(start);
            Listen(start + 60f);
            Assert.That(end.Tap(start + 60f), Is.True);
            Listen(start + 90f);
            Assert.That(heard, Is.Empty, "a page opened again long after stays silent");
        }

        [Test]
        public void AStagesChest_SoundsItsLidAndItsCount_OnceAPassage_AndStaysSilentWhenLate()
        {
            var end = new ChestEnd(ChestPlan.FlowerPop);
            var heard = new List<(SoundCue Cue, float At)>();
            void Listen(float from, float to, float step = 1f / 60f)
            {
                for (float now = from; now < to; now += step)
                {
                    while (end.Sound(now, out SoundCue cue))
                    {
                        heard.Add((cue, now - from));
                    }
                }
            }

            Listen(0f, 3f);
            Assert.That(heard, Is.Empty, "no chest yet");
            for (int passage = 0; passage < 2; passage++)
            {
                heard.Clear();
                float from = 10f + (20f * passage);
                end.Leaves(from);
                Listen(from, from + 5f);
                Assert.That(heard.Select(h => h.Cue), Is.EqualTo(new[] { SoundCue.Key, SoundCue.Clear }), "the lid, then the first reward's count, each once: passage " + (passage + 1));
                Assert.That(heard[0].At, Is.EqualTo(ChestOpening.FetchSeconds + ChestOpening.QuickOpenAt).Within(0.06f));
                Assert.That(heard[1].At, Is.EqualTo(ChestOpening.FetchSeconds + ChestOpening.QuickCountAt).Within(0.06f));
                Assert.That(heard[1].At, Is.LessThan(ChestOpening.FetchSeconds + ChestOpening.QuickSeconds(1)), "before the show is over");
            }

            heard.Clear();
            end.Leaves(100f);
            Listen(103f, 104f);
            Assert.That(heard, Is.Empty, "the page came back long after: silence");
            end.Leaves(200f);
            end.Reset();
            Listen(200f, 205f);
            Assert.That(heard, Is.Empty, "a new game");

            // The last chest's own sounds are not touched by a stage's.
            end.Leaves(300f);
            end.Start(310f);
            Listen(310f, 312f);
            Assert.That(heard.Select(h => h.Cue), Is.EqualTo(new[] { SoundCue.Dig }));
        }

        [Test]
        public void AStagesChest_FliesOffTheBar_OpensInsideThePassage_AndIsBackOnItOpen()
        {
            Box bar = Box.FromCenter(300f, 220f, 110f, 110f), to = Box.FromCenter(540f, 1000f, 340f, 340f);
            Assert.That((ChestOpening.Fetched(bar, to, 0f), ChestOpening.Fetched(bar, to, ChestOpening.FetchSeconds)), Is.EqualTo((bar, to)));
            Box before = bar;
            for (float t = 0f; t <= ChestOpening.FetchSeconds; t += 1f / 60f)
            {
                Box now = ChestOpening.Fetched(bar, to, t);
                Assert.That(now.Width, Is.GreaterThanOrEqualTo(before.Width - 0.01f), "it grows on its way");
                Assert.That(Math.Abs(now.CenterX - before.CenterX) + Math.Abs(now.CenterY - before.CenterY), Is.LessThan(110f), "without a jump");
                before = now;
            }

            for (int rewards = 1; rewards <= ChestOpening.MaxRewards; rewards++)
            {
                // Its longest list is up, counted and seen before the passages take it away, and only then is it back on the bar.
                float open = ChestOpening.FetchSeconds + ChestOpening.QuickSeconds(rewards);
                Assert.That(ButterflyCatchLook.ChestAt + open + ChestOpening.LeaveSeconds, Is.LessThan(ButterflyCatchLook.ChestGone), rewards + " in Butterfly Catch");
                Assert.That(FlowerPopLook.ChestAt + open + ChestOpening.LeaveSeconds, Is.LessThan(FlowerPopLook.ChestGone), rewards + " in Flower Pop");
                Assert.That(ChestOpening.FetchedBackAt(rewards), Is.GreaterThan(open));
            }

            float seen = ChestOpening.FetchSeconds + ChestOpening.QuickCountAt;
            Assert.That(ButterflyCatchLook.PanFrom - ButterflyCatchLook.ChestAt - seen, Is.GreaterThan(0.6f), "what a meadow's chest gave is seen before the page pans on (the owner's word of 2026-12-23 from the phone)");
            Assert.That(FlowerPopLook.ChestGone - FlowerPopLook.ChestAt - seen, Is.GreaterThan(1f), "and a pond's while the wave passes");
            Assert.That(ButterflyCatchLook.PanTo - ButterflyCatchLook.PanFrom, Is.GreaterThanOrEqualTo(1.5f), "the page pans slowly");
            Assert.That(ButterflyCatchLook.ChestGone, Is.LessThan(ButterflyCatchLook.PassageSeconds));
            Assert.That(FlowerPopLook.ChestGone, Is.LessThan(FlowerPopLook.PassageSeconds));
            Assert.That((ChestOpening.Leaving(1f), ChestOpening.Leaving(0f), ChestOpening.FetchedBack(0f).Chest), Is.EqualTo((1f, 0f, 0f)));
            Assert.That(ChestOpening.FetchedBack(1f), Is.EqualTo((1f, 1f)), "back open with its check");
        }

        [Test]
        public void TheLilyPads_CarryTheChestAndTheTreasure()
        {
            foreach ((ChestOpeningLayout l, Box safe, _, string name) in Pages())
            {
                for (int i = 0; i < ChestOpening.Pads; i++)
                {
                    Assert.That(ChestOpening.Pad(i, l, ChestOpening.JumpAt - 0.1f).Shown, Is.False, "none before the chest leaps");
                    ChestPose pad = ChestOpening.Pad(i, l, 10f);
                    float wide = ChestOpening.PadWidth * Math.Abs(pad.ScaleX);
                    Assert.That(wide, i == 0 ? Is.GreaterThan(ChestOpening.ChestWidth * l.V) : Is.GreaterThan(200f * l.V), name);
                    Assert.That(pad.X - (wide / 2f) > l.Screen.Left - (60f * l.V) && pad.X + (wide / 2f) < l.Screen.Right + (60f * l.V), Is.True, name + ": pad " + i);
                }

                Assert.That(ChestOpening.Pad(0, l, ChestOpening.LandAt).Alpha, Is.EqualTo(1f), "the big one lies open before the chest lands on it");
                float wider = 0f, down = l.Ground;
                for (float t = ChestOpening.JumpAt; t < ChestOpening.LandAt + 1.5f; t += 1f / 60f)
                {
                    ChestPose pad = ChestOpening.Pad(0, l, t);
                    Assert.That(pad.ScaleX, Is.GreaterThanOrEqualTo(wider - 1e-5f), "it only grows: nothing round draws together under the chest (the owner's word of 2026-12-23)");
                    Assert.That(!pad.Shown || Math.Abs(pad.Y - down) < 7f * l.V, Is.True, "and dips without a jump at " + t);
                    (wider, down) = (pad.ScaleX, pad.Shown ? pad.Y : down);
                }

                Assert.That(ChestOpening.FlatShade(l, ChestOpening.LandAt - 0.13f, pad: true).Shown, Is.False, "no dark spot in its middle while it lies open");
            }
        }

        [Test]
        public void TheTheatresStage_LiesUnderTheChest_DownToTheScreensBottom()
        {
            var stage = new LadybugMatchStage();
            foreach ((float w, float h) in new[] { (1080f, 2340f), (1080f, 1920f), (1080f, 2520f), (1536f, 2048f) })
            {
                var screen = new Box(0f, 0f, w, h);
                stage.Lay(screen, h * 0.7f, h * 0.83f);
                float[] xs = Enumerable.Range(0, stage.VertexCount).Select(i => stage.Positions[i * 2]).ToArray(), ys = Enumerable.Range(0, stage.VertexCount).Select(i => stage.Positions[(i * 2) + 1]).ToArray();
                Assert.That(xs.Min() <= 0.01f && xs.Max() >= w - 0.01f && ys.Max() >= h, Is.True, "over the screen's whole width and down to its bottom");
                Assert.That(stage.Uvs.All(q => q >= 0f && q <= 1f), Is.True);
                for (int c = 0; c < stage.VertexCount / 6; c++)
                {
                    Assert.That(Enumerable.Range(0, 5).All(r => ys[(c * 6) + r + 1] > ys[(c * 6) + r]), Is.True, "each column from the back down");
                }
            }
        }

        [Test]
        public void UnderAPopup_AShowNotBegunWaits_AndOneThatIsOnGoesOn()
        {
            var end = new ChestEnd(ChestPlan.Nectar);
            end.Hold(5f);
            Assert.That(end.StartedAt, Is.EqualTo(-1f), "nothing to hold before the last stage is won");
            end.Start(10f);
            end.Hold(9f);
            Assert.That(end.StartedAt, Is.EqualTo(10f), "one still to come is never brought forward");
            for (float now = 9.5f; now < 14f; now += 1f / 60f)
            {
                end.Hold(now);
                Assert.That(end.Runs(now), Is.False, "the popup is open at " + now);
            }

            Assert.That(end.StartedAt, Is.InRange(14f, 14.15f), "it begins just after the popup is gone");
            float began = end.StartedAt;
            end.Hold(began + 0.2f);
            Assert.That(end.StartedAt, Is.EqualTo(began), "a show the player has seen begin goes on");
        }

        [Test]
        public void PlayAgain_TakesNoTapAtFirst()
        {
            for (int rewards = 1; rewards <= ChestOpening.MaxRewards; rewards++)
            {
                float from = ChestOpening.AgainFrom(rewards);
                Assert.That(ChestOpening.Again(from - 0.55f, rewards).Scale, Is.GreaterThan(0f), "it shows");
                Assert.That(from - (ChestOpening.ButtonAt + ChestOpening.Later(rewards)), Is.EqualTo(0.6f).Within(1e-3f), "and answers a moment later: it comes where \"Tap to open\" was tapped");
            }
        }

        [Test]
        public void TheBar_LeavesTheChestToTheShow()
        {
            var end = new ChestEnd(ChestPlan.Droplet);
            var bar = new SlingshotPhysicsCheckpoints(DropletBoard.Rewards);
            ProgressBarState At(float progress, float now) => end.OnBar(new ProgressBarState { Track = bar.Track, Progress = progress, SinceReached = 0.1f }, now);
            ProgressBarState before = At(bar.Count - 1.5f, 5f);
            Assert.That((before.Progress, before.SinceReached, before.Past), Is.EqualTo((bar.Count - 1.5f, 0.1f, 0f)), "on the way there the bar is as it was");
            ProgressBarState won = At(bar.Count, 5f);
            Assert.That(won.Reached, Is.EqualTo(bar.Count - 1), "no check and no pop on the chest");
            Assert.That(won.SinceReached, Is.LessThan(0f));
            end.Start(5f);
            Assert.That(At(bar.Count, 5f).Past, Is.Zero);
            Assert.That(At(bar.Count, 5f + ProgressMotion.Seconds).Past, Is.EqualTo(1f), "the fill runs on to the end of the channel the chest left");
        }

        [Test]
        public void TheSheets_HoldTheirCells_Apart()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            Box[] Parts(ChestRig rig) => new[] { rig.Front.Cell, rig.Lid.Cell, rig.LidOpen.Cell, rig.Back.Cell, rig.Pile.Cell, rig.Halo.Cell };
            foreach ((string picture, int width, int height, Box[] cells) in new[]
            {
                (OwnerPictures.ChestSprout, ChestSproutSheet.Width, ChestSproutSheet.Height, Parts(ChestRig.Sprout)),
                (OwnerPictures.ChestPurple, ChestPurpleSheet.Width, ChestPurpleSheet.Height, Parts(ChestRig.Purple)),
                (OwnerPictures.ChestRed, ChestRedSheet.Width, ChestRedSheet.Height, Parts(ChestRig.Red)),
                (OwnerPictures.ChestOpening, ChestOpeningSheet.Width, ChestOpeningSheet.Height, new[]
                {
                    ChestOpeningSheet.Soil, ChestOpeningSheet.Glow, ChestOpeningSheet.Flash, ChestOpeningSheet.Ray, ChestOpeningSheet.Ring, ChestOpeningSheet.Veil, ChestOpeningSheet.Disc, ChestOpeningSheet.CoinFlat,
                }.Concat(ChestOpeningSheet.Spin).Concat(ChestOpeningSheet.Puffs).ToArray()),
            })
            {
                byte[] png = File.ReadAllBytes(Path.Combine(folder, picture + ".png"));
                Assert.That(((png[16] << 24) | (png[17] << 16) | (png[18] << 8) | png[19], (png[20] << 24) | (png[21] << 16) | (png[22] << 8) | png[23]), Is.EqualTo((width, height)), picture);
                float gap = picture != OwnerPictures.ChestOpening ? 10f : 5f;
                for (int i = 0; i < cells.Length; i++)
                {
                    Assert.That(cells[i].Within(new Box(0f, 0f, width, height)) && cells[i].Width > 0f && cells[i].Height > 0f, Is.True, picture + ": cell " + i);
                    for (int j = i + 1; j < cells.Length; j++)
                    {
                        Box a = cells[i], b = cells[j];
                        Assert.That(a.Right + gap <= b.Left || b.Right + gap <= a.Left || a.Bottom + gap <= b.Top || b.Bottom + gap <= a.Top, Is.True, picture + ": cells " + i + " and " + j + " apart, so a small chest's mipmaps take nothing from the next");
                    }
                }
            }
        }

        [Test]
        public void TheSheets_HaveTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor"), repo = Path.GetFullPath(Path.Combine(Application.dataPath, "..", ".."));
            string source = File.ReadAllText(Path.Combine(folder, "SOURCE.md")), notices = File.ReadAllText(Path.Combine(repo, "client", "THIRD_PARTY_NOTICES.md")), pictures = File.ReadAllText(Path.Combine(repo, "specs", "005-reference-look", "pictures.md"));
            string phone = File.ReadAllText(Path.Combine(repo, "tools", "assetpack", "PhoneTextureProfile.cs")), painter = File.ReadAllText(Path.Combine(repo, "playtest", "android", "Design", "AndroidPainter.cs"));
            foreach (string picture in new[] { OwnerPictures.ChestSprout, OwnerPictures.ChestPurple, OwnerPictures.ChestRed, OwnerPictures.ChestOpening })
            {
                string file = picture + ".png";
                using SHA256 sha = SHA256.Create();
                string hash = string.Concat(sha.ComputeHash(File.ReadAllBytes(Path.Combine(folder, "Resources", OwnerPictures.DecorFolder, file))).Select(b => b.ToString("x2")));
                Assert.That(source, Does.Contain("`" + file + "`").And.Contain(hash), file + ": recorded as it is (run tools/mini-chests/gen_chest.py, then SOURCE.md)");
                Assert.That(notices, Does.Contain(file));
                Assert.That(pictures, Does.Contain("`" + file + "`"));
                Assert.That(phone, Does.Contain("Assets/decor/" + file), file + ": its cells are read in their own pixels, never resized for the phone");
                Assert.That(AssetSlots.All.Any(s => s.Id == OwnerPictures.SlotOf(picture)), Is.True, file);
            }

            Assert.That(painter, Does.Contain("ChestOpeningView.Shrinks("), "mipmaps on the phone for the sheets and every plan's things: the chest is small on the bar, and the things that fly out of it are small");
        }
    }
}
