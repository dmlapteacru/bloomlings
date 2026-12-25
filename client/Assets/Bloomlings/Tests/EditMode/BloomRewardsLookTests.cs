using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.App.Progression;
using Bloomlings.Client.Services.Economy;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>The popup of Home's progress bar (the owner's mockup "Bloom Rewards" of 2026-12-19): its rows, the milestones' preview, its layout, its pictures.</summary>
    public class BloomRewardsLookTests
    {
        private PlayerSave _save = null!;
        private EconomyService _economy = null!;
        private MilestoneService _milestones = null!;

        [SetUp]
        public void SetUp()
        {
            _save = PlayerSave.CreateNew("p1", new DateTime(2026, 12, 19, 0, 0, 0, DateTimeKind.Utc));
            _economy = new EconomyService(_save, EconomyConfig.Bundled, () => { });
            foreach ((string unlockId, BoosterKind _) in EconomyService.BoosterUnlocks)
            {
                _save.Unlocks.Flags[unlockId] = true;
            }

            _milestones = new MilestoneService(_save, MilestoneTable.Default, _economy, () => { });
        }

        [Test]
        public void Upcoming_ListsTheNextMilestones_InOrder_EachItemOnce_AndGrantsNothing()
        {
            int petals = _economy.Petals, owned = _save.Cosmetics.Owned.Count;
            IReadOnlyList<MilestoneGrant> ahead = _milestones.Upcoming(29, 8);
            Assert.That(ahead.Select(g => g.Level), Is.EqualTo(new[] { 50, 75, 100, 125, 150, 175, 200, 225 }));
            Assert.That(ahead[0].Item, Is.EqualTo("frame.daisy"), "Level 50 the cosmetic cadence's first item");
            Assert.That(ahead[4].Item, Is.EqualTo("badge.sprout"), "Level 150 its second: the first is taken by Level 50");
            Assert.That(ahead[2].Item, Is.EqualTo("frame.ivy"), "Level 100 the major cadence's");
            Assert.That(ahead[6].Item, Is.Not.EqualTo("frame.ivy"), "Level 200 not Level 100's item again");
            var items = ahead.Where(g => g.Item != null).Select(g => g.Item).ToList();
            Assert.That(items.Distinct().Count(), Is.EqualTo(items.Count), "no item twice");
            Assert.That(_economy.Petals, Is.EqualTo(petals), "nothing granted");
            Assert.That(_save.Cosmetics.Owned.Count, Is.EqualTo(owned));
            Assert.That(_save.Milestones.Claimed, Is.Empty);
        }

        [Test]
        public void Steps_KeepTwoGranted_UnderTheNext_AndEightAhead()
        {
            IReadOnlyList<BloomStep> fresh = BloomRewardsLook.Steps(_milestones, 3);
            Assert.That(fresh.Count, Is.EqualTo(BloomRewardsLook.AheadShown));
            Assert.That(fresh[0].Level, Is.EqualTo(25));
            Assert.That(fresh[0].State, Is.EqualTo(BloomRowState.Current));
            Assert.That(fresh.Skip(1).All(s => s.State == BloomRowState.Later && s.Grant != null), Is.True);
            Assert.That(BloomRewardsLook.CurrentIndex(fresh), Is.EqualTo(0));

            IReadOnlyList<BloomStep> deep = BloomRewardsLook.Steps(_milestones, 160);
            Assert.That(deep.Select(s => s.Level).Take(3), Is.EqualTo(new[] { 125, 150, 175 }));
            Assert.That(deep[0].State, Is.EqualTo(BloomRowState.Claimed));
            Assert.That(deep[0].Grant, Is.Null, "a granted milestone shows only its check");
            Assert.That(deep[2].State, Is.EqualTo(BloomRowState.Current));
            Assert.That(BloomRewardsLook.CurrentIndex(deep), Is.EqualTo(2));
            Assert.That(deep.Count, Is.EqualTo(BloomRewardsLook.ClaimedShown + BloomRewardsLook.AheadShown));

            IReadOnlyList<BloomStep> onMilestone = BloomRewardsLook.Steps(_milestones, 50);
            Assert.That(onMilestone.Where(s => s.State == BloomRowState.Claimed).Select(s => s.Level), Is.EqualTo(new[] { 25, 50 }), "a milestone just won is granted");
            Assert.That(onMilestone[BloomRewardsLook.CurrentIndex(onMilestone)].Level, Is.EqualTo(75));
        }

        [Test]
        public void Span_CountsAsHomesBar()
        {
            Assert.That(BloomRewardsLook.Span(MilestoneTable.Default, 50, 21), Is.EqualTo((4, 25)));
            Assert.That(BloomRewardsLook.Span(MilestoneTable.Default, 25, 22), Is.EqualTo((3, 25)));
            Assert.That(BloomRewardsLook.Span(MilestoneTable.Default, 175, 15), Is.EqualTo((10, 25)));
        }

        private static IEnumerable<(BloomRewardsRegions R, Box Area, float W)> Popups(int count)
        {
            foreach ((float w, float top, float bottom) in new[] { (1080f, 300f, 1700f), (1080f, 330f, 2120f), (1080f, 330f, 2200f), (1536f, 260f, 1850f), (1080f, 300f, 900f) })
            {
                var area = new Box(0f, top, w, bottom);
                yield return (BloomRewardsLook.Layout(w, area, count), area, w);
            }
        }

        [Test]
        public void TheLayout_KeepsTheCardInTheArea_AndTheRowsInTheWell()
        {
            foreach ((BloomRewardsRegions r, Box area, float w) in Popups(10))
            {
                string at = w + "x" + area.Height;
                Assert.That(r.Card.Width, Is.LessThanOrEqualTo((w * BloomRewardsLook.WidthShare) + 0.5f), at);
                Assert.That(r.Sign.Top, Is.GreaterThanOrEqualTo(area.Top - 0.5f), at + ": the sign under the header");
                Assert.That(r.Card.Bottom, Is.LessThanOrEqualTo(area.Bottom + 0.5f), at + ": the card above the menu");
                Assert.That(r.Sign.Top, Is.LessThan(r.Card.Top), at + ": the sign over the card's top edge");
                foreach (Box b in new[] { r.Bar, r.Pill, r.Well })
                {
                    Assert.That(b.Within(r.Card.Inset(-1f)), Is.True, at + ": " + b);
                }

                Assert.That(r.Bar.Bottom, Is.LessThanOrEqualTo(r.Pill.Top + 1f), at + ": the pill under the bar");
                Assert.That(r.Pill.Bottom, Is.LessThanOrEqualTo(r.Well.Top + 1f), at + ": the well under the pill");
                Assert.That(r.Info.CenterX, Is.LessThan(r.Sign.Left + (r.Sign.Width * 0.2f)), at + ": the (i) at the sign's left");
                Assert.That(r.Close.CenterX, Is.GreaterThan(r.Sign.Right - (r.Sign.Width * 0.2f)), at + ": the close at its right");
                Assert.That(r.MaxScroll, Is.GreaterThan(0f), at + ": ten rows scroll");
                for (int i = 0; i < 10; i++)
                {
                    Assert.That(r.Rows[i].Left, Is.GreaterThan(r.Nodes[i].Right - (r.Nodes[i].Width * 0.15f)), at + ": the card right of its node");
                    Assert.That(r.Rows[i].Right, Is.LessThan(r.Well.Right), at);
                    Assert.That(r.Nodes[i].CenterX, Is.EqualTo(r.Track.CenterX).Within(0.5f), at + ": the node on the track");
                    if (i > 0)
                    {
                        Assert.That(r.Rows[i].Bottom, Is.LessThan(r.Rows[i - 1].Top), at + ": the newer row above, with a gap");
                    }
                }

                Assert.That(r.Rows[0].Bottom, Is.LessThan(r.Well.Bottom), at + ": the oldest row at the well's foot");
                BloomRewardsRegions top = BloomRewardsLook.Layout(w, area, 10, float.MaxValue);
                Assert.That(top.Rows[9].Top, Is.GreaterThan(top.Well.Top), at + ": scrolled to the top, the last row in");
            }
        }

        [Test]
        public void Focus_ShowsTheNextRow_WithTwoGrantedUnderIt()
        {
            foreach ((BloomRewardsRegions unscrolled, Box area, float w) in Popups(10))
            {
                for (int current = 0; current < 10; current++)
                {
                    BloomRewardsRegions r = BloomRewardsLook.Layout(w, area, 10, BloomRewardsLook.Focus(unscrolled, current));
                    Assert.That(r.Rows[current].Top, Is.GreaterThanOrEqualTo(r.View.Top - 0.5f), w + "x" + area.Height + ": row " + current + " in view");
                    Assert.That(r.Rows[current].Bottom, Is.LessThanOrEqualTo(r.View.Bottom + 0.5f), w + "x" + area.Height + ": row " + current + " in view");
                }

                if (unscrolled.Rows[2].Top >= unscrolled.View.Top)
                {
                    Assert.That(BloomRewardsLook.Focus(unscrolled, 2), Is.EqualTo(0f), "the next above two granted: the list's bottom, as his");
                }
            }
        }

        [Test]
        public void ARowsRewards_StayOnTheCard_EachCountRightUnderItsIcon_ClearOfThePadlockOverTheCorner()
        {
            var row = new Box(100f, 100f, 100f + BloomRewardsLook.RowWidth, 100f + BloomRewardsLook.RowHeight);
            for (int n = 0; n <= 6; n++)
            {
                BloomRowParts parts = BloomRewardsLook.Row(row, n);
                Assert.That(parts.Slots.Count, Is.EqualTo(n));
                Assert.That(parts.Padlock.Contains(row.Right - 1f, row.Bottom - 1f), Is.True, "over the card's bottom right corner, as the pass'");
                Assert.That((parts.Check.CenterX, parts.Check.CenterY), Is.EqualTo((row.CenterX, row.CenterY)), "a claimed card's check in its middle");
                Assert.That(parts.Check.Within(row), Is.True);

                for (int a = 0; a < parts.Slots.Count; a++)
                {
                    for (int b = a + 1; b < parts.Slots.Count; b++)
                    {
                        Assert.That(parts.Slots[a].Icon.Overlaps(parts.Slots[b].Icon), Is.False, n + ": icons " + a + " and " + b + " apart");
                    }
                }

                Assert.That(parts.Slots.Select(sl => Math.Round(sl.Icon.CenterY)).Distinct().Count(), Is.EqualTo(n >= 4 ? 2 : Math.Min(n, 1)), n + ": two rows from four rewards");
                foreach ((Box icon, Box count) in parts.Slots)
                {
                    Assert.That(icon.Within(row.Inset(-0.5f)), Is.True, n + ": icon " + icon);
                    Assert.That(count.Within(row), Is.True, n + ": count " + count);
                    Assert.That(icon.Right, Is.LessThan(parts.Padlock.Left + 1f), n + ": clear of the padlock");
                    Assert.That(icon.Height, Is.GreaterThanOrEqualTo(row.Height * 0.3f), n + ": a big enough icon");
                    Assert.That(count.CenterX, Is.EqualTo(icon.CenterX).Within(0.5f), n + ": its count under it");
                    Assert.That(count.Top, Is.LessThanOrEqualTo(icon.Bottom + 1f), n + ": touching it");
                    Assert.That(count.CenterY, Is.GreaterThan(icon.Bottom - (icon.Height * 0.1f)), n + ": below it");
                }
            }

            BloomPassCardParts pass = BloomPassLook.Card(row, true);
            Assert.That(BloomRewardsLook.Row(row, 1).Slots[0], Is.EqualTo((pass.Icon, pass.Count)), "one reward laid out as on the pass' card");
        }

        [Test]
        public void TheFill_ClimbsOverTheGrantedNodesInTurn_AndAsFarTowardTheNextAsIsDone()
        {
            (BloomRewardsRegions r, _, _) = Popups(10).First();
            Assert.That(BloomRewardsLook.Fill(r, 2, 0.4f, 0f), Is.Null);
            Assert.That(BloomRewardsLook.Fill(r, 0, 0f, 5f), Is.Null, "none while nothing is done");
            Assert.That(BloomRewardsLook.Fill(r, 0, 0.5f, 5f)!.Value.Top, Is.LessThan(r.Track.Bottom).And.GreaterThan(r.Nodes[0].CenterY), "some of the way to the first");
            Assert.That(BloomRewardsLook.Fill(r, 2, 0f, BloomRewardsLook.ClimbSeconds)!.Value.Top, Is.EqualTo(r.Nodes[1].CenterY).Within(0.5f), "no further than the last granted one");
            float last = r.Nodes[1].CenterY;
            foreach (float part in new[] { 0.04f, 0.4f, 0.96f, 1f })
            {
                float top = BloomRewardsLook.Fill(r, 2, part, BloomRewardsLook.ClimbSeconds)!.Value.Top;
                Assert.That(top, Is.LessThan(last), part + ": every win shows");
                Assert.That(top, Is.GreaterThan(r.Nodes[2].CenterY + 1f), part + ": the next one's node not reached");
                last = top;
            }

            Assert.That(BloomRewardsLook.PassedAt(r, 0, 2, 0.4f), Is.LessThan(BloomRewardsLook.PassedAt(r, 1, 2, 0.4f)));
            Assert.That(BloomRewardsLook.PassedAt(r, 1, 2, 0.4f), Is.LessThanOrEqualTo(BloomRewardsLook.ClimbSeconds));
            Box at = BloomRewardsLook.Fill(r, 2, 0.4f, BloomRewardsLook.PassedAt(r, 1, 2, 0.4f))!.Value;
            Assert.That(at.Top, Is.EqualTo(r.Nodes[1].CenterY).Within(1f), "the fill at node 1 when its pop starts");
        }

        [Test]
        public void TheNextCard_SwellsOnceAsTheFillGetsThere_ThenStaysStill()
        {
            Assert.That(BloomRewardsLook.Arrive(0f), Is.EqualTo(1f));
            Assert.That(Enumerable.Range(0, 60).Max(i => BloomRewardsLook.Arrive(i / 50f)), Is.InRange(1.03f, 1.05f));
            for (float t = 1.1f; t < 12f; t += 0.13f)
            {
                Assert.That(BloomRewardsLook.Arrive(t), Is.EqualTo(1f), "no endless pulse (the owner's word of 2026-12-25)");
            }
        }

        [Test]
        public void SettledRewards_HaveTheirCountsOverTheirFeet_OnOneLine_InTheCardsMiddle()
        {
            var card = new Box(0f, 0f, BloomRewardsLook.RowWidth, BloomRewardsLook.RowHeight);
            var seen = new (float Head, float Foot)[] { (0.1f, 0.88f), (0.18f, 0.82f), (0.02f, 0.98f) };
            for (int n = 1; n <= 3; n++)
            {
                IReadOnlyList<(Box Icon, Box Count)> slots = BloomRewardsLook.Settle(card, BloomRewardsLook.Row(card, n).Slots, seen.Take(n).ToList());
                Assert.That(slots.Count, Is.EqualTo(n));
                float top = float.MaxValue, bottom = float.MinValue;
                for (int i = 0; i < n; i++)
                {
                    (Box icon, Box count) = slots[i];
                    float foot = icon.Top + (seen[i].Foot * icon.Height);
                    float letters = count.CenterY - (BloomRewardsLook.CountHead * count.Height);
                    Assert.That(foot - letters, Is.EqualTo(BloomRewardsLook.CountOverlap * count.Height).Within(0.01f), n + ": the count over the picture's foot a little");
                    Assert.That(count.CenterY, Is.EqualTo(slots[0].Count.CenterY).Within(0.01f), n + ": the counts on one line");
                    top = Math.Min(top, icon.Top + (seen[i].Head * icon.Height));
                    bottom = Math.Max(bottom, count.CenterY + (BloomRewardsLook.CountFoot * count.Height));
                }

                Assert.That((top + bottom) / 2f, Is.EqualTo(card.CenterY).Within(0.01f), n + ": in the card's middle");
                Assert.That(top, Is.GreaterThan(card.Top));
                Assert.That(bottom, Is.LessThan(card.Bottom));
            }

            Assert.That(BloomRewardsLook.Settle(card, new List<(Box, Box)>(), new List<(float, float)>()), Is.Empty);
        }

        [Test]
        public void TheOwnersPictures_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            var pictures = new List<(string, string)> { (OwnerPictures.BloomRewardsCard, OwnerPictures.BloomRewardsCard + ".png"), (OwnerPictures.BloomRewardsWellFile, OwnerPictures.BloomRewardsWellFile) };
            foreach (BloomRowState state in new[] { BloomRowState.Claimed, BloomRowState.Current, BloomRowState.Later })
            {
                pictures.Add((OwnerPictures.BloomRewardsChip(state), OwnerPictures.BloomRewardsChip(state) + ".png"));
            }

            pictures.Add((OwnerPictures.RewardCard(false), OwnerPictures.RewardCard(false) + ".png"));
            pictures.Add((OwnerPictures.RewardCard(true), OwnerPictures.RewardCard(true) + ".png"));
            pictures.Add((OwnerPictures.RewardWell(RewardTheme.Sand), OwnerPictures.RewardWell(RewardTheme.Sand)));
            Assert.That(OwnerPictures.RewardWell(RewardTheme.Leaf), Is.EqualTo(OwnerPictures.BloomRewardsWellFile));
            Assert.That(pictures.Count, Is.EqualTo(8));
            foreach ((string picture, string file) in pictures)
            {
                Assert.That(File.Exists(Path.Combine(folder, file)), Is.True, file);
                Assert.That(notices, Does.Contain("| `client/Assets/Bloomlings/Art/Decor/Resources/Decor/" + file + "` |"), file);
                Assert.That(source, Does.Contain("| `" + file + "` |"), file);
                Assert.That(AssetSlots.Has(OwnerPictures.SlotOf(picture)), Is.True, picture);
            }
        }
    }
}
