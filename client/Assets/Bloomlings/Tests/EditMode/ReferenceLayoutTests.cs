using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Boards;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Progression;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The reference layouts (spec 005 FR-020 to FR-025, contracts/look.md §6) across phone shapes: every region in its
    /// screen order inside the safe area, nothing a finger presses overlapping, and the measured fractions kept on a
    /// 19.5:9 phone.
    /// </summary>
    public class ReferenceLayoutTests
    {
        /// <summary>16:9 to 21:9 phones, with typical status and navigation bar insets, and the reference's own shape.</summary>
        private static IEnumerable<(float W, float H, Insets Insets)> Phones()
        {
            foreach (float ratio in new[] { 16f / 9f, 2f, 19.5f / 9f, 20f / 9f, 21f / 9f })
            {
                yield return (1080f, 1080f * ratio, new Insets(ratio > 2f ? 110f : 60f, ratio > 2f ? 60f : 0f));
                yield return (720f, 720f * ratio, Insets.None);
            }

            yield return (1080f, 1080f * ScreenLayout.ReferenceAspect, Insets.None);
        }

        private static float Touch(float w, float h) => DesignTokens.Size.TouchMin * DesignTokens.ScaleFor(w, h);

        [Test]
        public void ProfileGame_KeepsFixedEditorControlsAndAchievementsInsidePhoneSafeAreas()
        {
            foreach(var phone in Phones())
            {
                var r=ProfileGameDesign.Edit(phone.W,phone.H,phone.Insets);
                foreach(Box b in new[]{r.Tabs,r.Summary,r.Grid,r.Button,r.NameCard,r.NameField,r.NameHint})Assert.That(b.Within(r.Safe),Is.True,phone+": "+b);
                foreach(Box b in new[]{r.Preview,r.PreviewName,r.Level})Assert.That(b.Within(r.Summary),Is.True,"all editor tabs use this fixed summary");
                Assert.That(r.Tabs.Bottom,Is.LessThan(r.Summary.Top));
                Assert.That(r.Summary.Bottom,Is.LessThan(r.Grid.Top));
                Assert.That(r.Grid.Bottom,Is.LessThan(r.Button.Top));
                Assert.That(r.Button.Height,Is.GreaterThanOrEqualTo(Touch(phone.W,phone.H)*.95f));
                var page=ScreenLayout.ReferenceProfile(phone.W,phone.H,phone.Insets);
                foreach(Box b in page.Achievements)Assert.That(b.Within(page.Safe),Is.True,"achievement pagination stays in the safe area");
                Assert.That(page.AchievementsNote.Within(page.Safe),Is.True);
            }
        }

        /// <summary>A button's touch box as the kit grows it (<c>Kit.Touch</c>, <c>UiKit</c>): at least the touch minimum.</summary>
        private static Box TouchBox(Box box, float min) => Box.FromCenter(box.CenterX, box.CenterY, Math.Max(box.Width, min), Math.Max(box.Height, min));

        [Test]
        public void Gameplay_KeepsTheReferenceOrder_InsideTheSafeArea()
        {
            foreach ((float w, float h, Insets insets) in Phones())
            {
                foreach (bool boosters in new[] { true, false })
                {
                    foreach (bool badge in new[] { false, true })
                    {
                        foreach (int stacks in new[] { 2, 3, 4, 5 })
                        {
                            ReferenceGameplayRegions r = ScreenLayout.ReferenceGameplay(w, h, insets, stacks, 5, boosters, badge);
                            string at = w + "x" + h + " boosters=" + boosters + " badge=" + badge + " stacks=" + stacks;
                            AssertOrdered(r.Ordered, r.Safe, at);
                            Assert.That(r.K, Is.InRange(0.8f, 1f), at);
                            Assert.That(r.TopBar.Top, Is.GreaterThanOrEqualTo(r.Safe.Top), at + ": the top bar sits under the top inset");
                            Assert.That(r.Board.Width, Is.LessThanOrEqualTo((r.W * ReferenceGameplayRegions.MaxBoardShare) + 0.5f), at);
                            // The tray keeps the reference's size on 19.5:9 and shrinks by k on shorter phones (k = 0.86 at
                            // 16:9), so the board keeps at least a third of the height even with four rows of pods and a badge.
                            Assert.That(r.Board.Height, Is.GreaterThan(r.Safe.Height * 0.33f), at + ": the board keeps its room");
                            Assert.That(r.Tray.Bottom, Is.EqualTo(h).Within(0.5f), at + ": the tray runs to the screen's bottom");
                            Assert.That(r.Tray.Left, Is.EqualTo(0f).Within(0.5f), at);
                            Assert.That(r.Tray.Right, Is.EqualTo(w).Within(0.5f), at);
                            Assert.That(r.TrayContent.Bottom, Is.LessThanOrEqualTo(r.Safe.Bottom), at + ": the tray's content stays above the bottom inset");
                            Assert.That(r.SlotRow.Top, Is.GreaterThan(r.Tray.Top), at);
                            Assert.That(r.EntryStrip.Bottom, Is.EqualTo(r.Tray.Top).Within(0.5f), at);
                            Assert.That(r.EntryStrip.Height, Is.EqualTo(ReferenceGameplayRegions.EntryStripShare * r.W * r.K).Within(0.5f), at + ": a thin strip of lawn, no arch's room");

                            Assert.That(r.Slots.Count, Is.EqualTo(5), at);
                            AssertRow(r.Slots, r.SlotRow, at + " slots");
                            AssertRow(r.Columns, r.PodRow, at + " columns");
                            Assert.That(r.Columns.Count, Is.EqualTo(stacks), at);
                            bool tall = r.Safe.Height / r.W >= ReferenceGameplayRegions.FourRowsAspect;
                            Assert.That(r.PodRows, Is.EqualTo(tall ? 4 : 3), at + ": four rows of pods on tall phones, three on short ones");
                            AssertGrid(r, at);
                            if (boosters)
                            {
                                Assert.That(r.Boosters.Count, Is.EqualTo(4), at);
                                AssertRow(r.Boosters, r.BoosterRow, at + " boosters");
                                Assert.That(r.SeparatorTop.Bottom, Is.LessThanOrEqualTo(r.BoosterRow.Top), at);
                                Assert.That(r.SeparatorTop.Top, Is.GreaterThanOrEqualTo(r.SlotRow.Bottom), at);
                                Assert.That(r.SeparatorBottom.Bottom, Is.LessThanOrEqualTo(r.PodRow.Top), at);
                                Assert.That(r.SeparatorBottom.Top, Is.GreaterThanOrEqualTo(r.BoosterRow.Bottom), at);
                                for (int i = 0; i < 4; i++)
                                {
                                    Assert.That(r.BoosterBadge(i).Overlaps(r.Boosters[i]), Is.True, at + ": the badge sits on its box");
                                }
                            }
                            else
                            {
                                Assert.That(r.Boosters.Count, Is.EqualTo(0), at);
                                Assert.That(r.BoosterRow.IsEmpty, Is.True, at);
                                Assert.That(r.SeparatorBottom.IsEmpty, Is.True, at);
                            }

                            Assert.That(r.Badge.IsEmpty, Is.EqualTo(!badge), at);

                            // Pause, the speed pill, the booster boxes and the exposed pods are pressed: their touch boxes
                            // stay inside the safe area and never overlap (an exposed pod's grows to the touch minimum,
                            // over the waiting pod under it, which takes no taps).
                            float touch = Touch(w, h) * 0.95f;
                            var targets = new List<Box> { TouchBox(r.Pause, touch), TouchBox(r.Speed, touch) };
                            targets.AddRange(r.Boosters);
                            for (int s = 0; s < stacks; s++)
                            {
                                targets.Add(TouchBox(r.Pod(s, 0), touch));
                            }

                            AssertTargets(targets, r.Safe, touch, at);
                        }
                    }
                }
            }
        }

        [Test]
        public void Gameplay_MatchesTheMeasuredFractions_OnTheReferenceShape()
        {
            float w = 1080f;
            float h = w * ScreenLayout.ReferenceAspect;
            ReferenceGameplayRegions r = ScreenLayout.ReferenceGameplay(w, h, Insets.None, 4, 5);
            Assert.That(r.K, Is.EqualTo(1f).Within(0.001f));
            Assert.That(r.Pause.Left, Is.EqualTo(0.04f * w).Within(1f));
            Assert.That(r.Pause.Width, Is.EqualTo(0.13f * w).Within(1f));
            Assert.That(r.Sign.Width, Is.EqualTo(0.42f * w).Within(1f));
            Assert.That(r.Speed.Right, Is.EqualTo(0.96f * w).Within(1f));
            Assert.That(r.Board.Top, Is.EqualTo(0.162f * w).Within(1f));
            Assert.That(r.EntryStrip.Height, Is.EqualTo(0.04f * w).Within(1f), "the plain strip: the Garden Entries have no arch");
            Assert.That(r.Board.Bottom, Is.EqualTo(r.Tray.Top - (0.04f * w)).Within(1f), "the board's region reaches down to it");
            Assert.That(r.SlotRow.Height, Is.EqualTo(0.14f * w).Within(1f));
            Assert.That(r.BoosterRow.Height, Is.EqualTo(0.18f * w).Within(1f));
            Assert.That(r.PodRows, Is.EqualTo(4));
            Assert.That(r.PodRow.Height, Is.EqualTo(0.42f * w).Within(1f), "the exposed pod 0.18 W and three 0.16 W pods covered halfway");
            Assert.That(r.Slots[0].Width, Is.EqualTo(0.14f * w).Within(1f));
            Assert.That(r.Slots[0].Left, Is.EqualTo(0.126f * w).Within(1f), "compact centered waiting plates");
            Assert.That(r.Slots[4].Right, Is.EqualTo(0.874f * w).Within(1f));
            Assert.That(r.Boosters[0].Width, Is.EqualTo(0.18f * w).Within(1f));
            Assert.That(r.Boosters[0].Left, Is.EqualTo(0.07f * w).Within(1f), "the default booster row spans 0.86 W");
            Assert.That(r.Boosters[3].Right, Is.EqualTo(0.93f * w).Within(1f));
            Assert.That(r.Columns[0].Width, Is.EqualTo(0.228f * w).Within(1f));
            Assert.That(r.Columns[0].Left, Is.EqualTo(0.02f * w).Within(1f), "four columns span 0.96 W");
            Assert.That(r.Columns[3].Right, Is.EqualTo(0.98f * w).Within(1f));
            Assert.That(r.Pod(0, 0).Height, Is.EqualTo(0.18f * w).Within(1f));
            Assert.That(r.Pod(0, 1).Height, Is.EqualTo(0.16f * w).Within(1f));
            Assert.That(r.Tray.Top, Is.EqualTo(h - (0.845f * w)).Within(2f), "the compact rows and padding fit below the board");
        }

        [Test]
        public void Gameplay_ExtraSlotNarrowsThePlates_AndSixStacksFit()
        {
            foreach ((float w, float h, Insets insets) in Phones())
            {
                string at = w + "x" + h;
                ReferenceGameplayRegions six = ScreenLayout.ReferenceGameplay(w, h, insets, 4, 6);
                Assert.That(six.Slots.Count, Is.EqualTo(6), at);
                AssertRow(six.Slots, six.SlotRow, at + " six slots");
                // The most stacks a level has (SourceTray.MaxStacks) still make one row of columns.
                ReferenceGameplayRegions many = ScreenLayout.ReferenceGameplay(w, h, insets, 6, 5);
                Assert.That(many.Columns.Count, Is.EqualTo(6), at);
                AssertRow(many.Columns, many.PodRow, at + " six columns");
                AssertGrid(many, at + " six stacks");
            }
        }

        [Test]
        public void Gameplay_TheBoardTakesItsWholeRoom_AndTheEntriesNone()
        {
            foreach ((float w, float h, Insets insets) in Phones())
            {
                // The regular boards from L11 (14×16 to 16×18) and the biggest, 22×28 (spec 001 FR-008 as amended on 2026-10-06).
                foreach ((int bw, int bh) in new[] { (9, 12), (6, 6), (12, 16), (10, 8), (14, 16), (16, 18), (22, 28) })
                {
                    string at = w + "x" + h + " " + bw + "x" + bh;
                    ReferenceGameplayRegions r = ScreenLayout.ReferenceGameplay(w, h, insets, 4, 5);
                    BoardLayout layout = r.FitBoard(bw, bh);
                    float max = r.W * ReferenceGameplayRegions.MaxBoardShare;
                    Assert.That(layout.Outer.Width, Is.LessThanOrEqualTo(max + 1f), at);
                    Assert.That(layout.Outer.Top, Is.GreaterThanOrEqualTo(r.Board.Top - 1f), at);
                    Assert.That(layout.Outer.Bottom, Is.LessThanOrEqualTo(r.Tray.Top + 1f), at + ": the border stays on the lawn");
                    Assert.That(layout.Outer.CenterX, Is.EqualTo(r.Safe.CenterX).Within(1f), at);

                    // No arch takes room any more: the border reaches the width cap or the whole height of the board's lawn.
                    bool full = Math.Abs(layout.Outer.Width - max) <= 1f || Math.Abs(layout.Outer.Height - r.BoardArea.Height) <= 1f;
                    Assert.That(full, Is.True, at + ": the board fills its room");
                }
            }
        }

        [TestCase(18, 20)]
        [TestCase(21, 26)]
        [TestCase(24, 24)]
        public void VisibleStackCountersFitTheirCellsAndKeepReadableDigits(int width, int height)
        {
            foreach ((float w, float h, Insets insets) in Phones())
            {
                BoardLayout layout = ScreenLayout.ReferenceGameplay(w, h, insets, 6, 5).FitBoard(width, height);
                Box tile = layout.CellBox(width / 2, height / 2).Inset(layout.Cell * 0.008f);
                Box counter = StackTileLook.Counter(tile);
                Assert.That(counter.Within(tile), Is.True);
                Assert.That(counter.Height * 0.92f * 360f / w, Is.GreaterThanOrEqualTo(8f),
                    $"{width}x{height} on {w}x{h}: single-digit counters need at least 8 dp");
            }
        }

        [TestCase(14, 16)] [TestCase(18, 20)] [TestCase(21, 26)] [TestCase(24, 24)]
        [TestCase(22, 28)] [TestCase(28, 28)] [TestCase(30, 32)] [TestCase(36, 36)]
        public void SpecialObjectCountersKeepReadableDigitsAcrossPhoneShapes(int width, int height)
        {
            foreach ((float w, float h, Insets insets) in Phones())
            {
                BoardLayout layout = ScreenLayout.ReferenceGameplay(w, h, insets, 6, 5).FitBoard(width, height);
                int side = BoardMechanicReadability.ObjectSide(width, height);
                float font = side * layout.Cell * SpecialObjectLook.CounterFontShare * 360f / w;
                Assert.That(font, Is.GreaterThanOrEqualTo(8f), $"{width}x{height} on {w}x{h}");
            }
        }

        [TestCase(22, 28)]
        [TestCase(24, 24)]
        [TestCase(30, 32)]
        [TestCase(36, 36)]
        public void LargeBoardsFitWithoutScrollingAndTheirTripsAreNotSqueezed(int boardWidth, int boardHeight)
        {
            // FR-008: every cell fits on screen, through the extended 36×36 limit.
            foreach ((float w, float h, Insets insets) in Phones())
            {
                ReferenceGameplayRegions r = ScreenLayout.ReferenceGameplay(w, h, insets, 6, 5);
                BoardLayout layout = r.FitBoard(boardWidth, boardHeight);
                string at = w + "x" + h;
                Assert.That(layout.Outer.Left, Is.GreaterThanOrEqualTo(r.Safe.Left - 1f), at);
                Assert.That(layout.Outer.Right, Is.LessThanOrEqualTo(r.Safe.Right + 1f), at);
                Assert.That(layout.Outer.Bottom, Is.LessThanOrEqualTo(r.Tray.Top + 1f), at);
                Assert.That(layout.Cell, Is.GreaterThanOrEqualTo(r.W * 0.028f * 22f / boardWidth), at + ": cells scale with grid density");
                Box corner = layout.CellBox(boardWidth - 1, boardHeight - 1);
                Assert.That(corner.Top, Is.EqualTo(layout.Grid.Top).Within(0.01f), at);
                Assert.That(corner.Right, Is.EqualTo(layout.Grid.Right).Within(0.01f), at);
            }

            // The longest unobstructed corner-to-corner route keeps the owner's calm pace in both builds.
            float trip = ClearStyles.TripSeconds(boardWidth + boardHeight - 1);
            Assert.That(Bloomlings.Client.Gameplay.Timeline.TimelinePlayer.MaxWaveSeconds, Is.GreaterThanOrEqualTo(trip + Bloomlings.Client.Gameplay.Timeline.TimelinePlayer.RestoreSeconds));
        }

        [Test]
        public void TheEntries_SetOffFromTheStoneBorder_BesideTheirCells()
        {
            BoardLayout layout = BoardLayout.Fit(new Box(0f, 0f, 1000f, 1400f), 9, 12);
            var entries = new[]
            {
                new EntryDef(new CellPos(4, 0), EntrySide.Bottom),
                new EntryDef(new CellPos(0, 6), EntrySide.Left),
                new EntryDef(new CellPos(8, 3), EntrySide.Right),
                new EntryDef(new CellPos(2, 11), EntrySide.Top),
            };
            foreach (EntryDef entry in entries)
            {
                Box cell = layout.CellBox(entry.Cell.X, entry.Cell.Y);
                (float x, float y) = layout.Door(entry);
                string at = entry.Side.ToString();
                Assert.That(Inside(layout.Outer, x, y), Is.True, at + ": on the stone border");
                Assert.That(Inside(layout.Grid, x, y), Is.False, at + ": outside the cells");
                bool across = entry.Side == EntrySide.Left || entry.Side == EntrySide.Right;
                Assert.That(across ? y : x, Is.EqualTo(across ? cell.CenterY : cell.CenterX).Within(0.01f), at + ": beside its cell");
            }

            (float bx, float by) = layout.Door(entries[0]);
            Assert.That(by - layout.Grid.Bottom, Is.EqualTo(layout.Cell * (BoardLayout.Gap + (BoardLayout.Stone / 2f))).Within(0.01f), "the middle of the border");
            Assert.That(bx, Is.EqualTo(layout.CellBox(4, 0).CenterX).Within(0.01f));
        }

        [Test]
        public void Gameplay_ControlsFollowTheActualFence_OnDifferentBoardShapes()
        {
            foreach ((float w, float h, Insets insets) in Phones())
            foreach (var size in new[] { (14, 16), (22, 28), (22, 14) })
            {
                ReferenceGameplayRegions r = ScreenLayout.ReferenceGameplay(w, h, insets, 6, 6);
                BoardLayout board = r.FitBoard(size.Item1, size.Item2);
                r = r.AlignControls(board);
                Assert.That(r.Boosters[0].Left, Is.EqualTo(board.Outer.Left).Within(0.01f));
                Assert.That(r.Boosters[3].Right, Is.EqualTo(board.Outer.Right).Within(0.01f));
                AssertRow(r.Boosters, r.BoosterRow, "boosters within their row");
                for (int i = 1; i < r.Slots.Count; i++)
                    Assert.That(r.Slots[i].Left - r.Slots[i - 1].Right, Is.EqualTo(w * 0.012f).Within(0.01f), "small equal gaps between waiting pods");
                Assert.That(r.Slots[0].Height, Is.EqualTo(r.Slots[0].Width).Within(0.01f), "square selected-pod boxes");
                var entry = new EntryDef(new CellPos(size.Item1 / 2, 0), EntrySide.Bottom);
                Box arch = board.Arch(entry).Box;
                float stoneFoot = arch.Top + arch.Height * (0.84f / 0.86f);
                Assert.That(stoneFoot, Is.GreaterThanOrEqualTo(GameplaySkin.SlotPanel(r).Top), "arch pillars meet the slot panel");
            }
        }

        private static bool Inside(Box box, float x, float y) => x > box.Left && x < box.Right && y > box.Top && y < box.Bottom;

        [Test]
        public void ThePods_OverlapHalfway_KeepingIconsAndLowerBadgesVisible()
        {
            ReferenceGameplayRegions r = ScreenLayout.ReferenceGameplay(1080f, 2340f, Insets.None, 4, 5);
            for (int depth = 1; depth < r.PodRows; depth++)
            {
                Assert.That(r.Pod(0, depth).Top, Is.EqualTo(r.Pod(0, depth - 1).Bottom + r.PodGap).Within(0.5f), "depth " + depth + " under the one before");
                Assert.That(r.Pod(0, depth).Left, Is.EqualTo(r.Pod(0, 0).Left).Within(0.01f), "one column");
            }

            Assert.That(r.Pod(0, r.PodRows - 1).Bottom, Is.EqualTo(r.PodRow.Bottom).Within(0.5f), "the last row ends the pod row");
            Assert.That(r.Shows(r.PodRows - 1), Is.True);
            Assert.That(r.Shows(r.PodRows), Is.False, "deeper pods are counted on the badge, not drawn");

            PodChip chip = r.Chip(0, 1);
            Box place = r.Pod(0, 1);
            Assert.That(chip.Frame.Within(place.Inset(-0.01f)), Is.True, "the frame stays in its place");
            Assert.That(chip.Frame.Width, Is.EqualTo(chip.Frame.Height * PodChip.Aspect).Within(0.01f), "a frame a little wider than tall");
            Assert.That(chip.Frame.CenterX, Is.EqualTo(place.CenterX).Within(0.01f), "centered in its column");
            Assert.That(chip.Tile.Width, Is.EqualTo(chip.Tile.Height).Within(0.01f), "a square tile");
            Assert.That(chip.Tile.CenterX, Is.EqualTo(chip.Inner.CenterX).Within(0.01f), "the icon first: over the panel's middle");
            Assert.That(chip.Tile.CenterY, Is.GreaterThan(chip.Inner.CenterY), "the icon moves into the visible lower half");
            Assert.That(chip.Icon.Top, Is.GreaterThanOrEqualTo(r.Pod(0, 0).Bottom), "the upper card does not cover the next icon");
            Assert.That(chip.Icon.Height, Is.GreaterThanOrEqualTo(place.Height * 0.46f), "the icon uses almost all of the visible half's height");
            Assert.That(chip.Tile.Within(chip.Frame), Is.True, "the tile stays inside the frame");
            Assert.That(chip.Tile.Within(chip.Icon), Is.True, "the owner's icon reaches a little beyond the tile");
            Assert.That(chip.Count.Height, Is.EqualTo(chip.Frame.Height * PodChip.CountShare).Within(0.01f), "small digits");
            Assert.That(chip.Count.CenterX, Is.GreaterThan(chip.Inner.CenterX), "the count at the right");
            Assert.That(chip.Count.CenterY, Is.GreaterThan(chip.Inner.CenterY), "the count at the bottom");
            Assert.That(chip.Inner.Contains(chip.Count.CenterX, chip.Count.CenterY), Is.True, "the count's middle on the panel");
            Assert.That(chip.Badge.Overlaps(chip.Frame), Is.True, "the +N disc sits on the frame's corner");
            Assert.That(chip.Badge.CenterX, Is.LessThan(chip.Inner.CenterX), "the +N disc at the bottom left, away from the count");
            Assert.That(chip.Badge.CenterY, Is.GreaterThan(chip.Inner.CenterY));
            Assert.That(chip.Badge.Top, Is.GreaterThan(r.Pod(0, 0).Bottom), "the front pod does not cover the next pod's badge");
        }

        [Test]
        public void AFramePlace_NarrowerThanItsAspect_KeepsItsWidth()
        {
            var place = new Box(10f, 20f, 80f, 100f);
            PodChip chip = PodChip.In(place);
            Assert.That(chip.Frame.Left, Is.EqualTo(place.Left).Within(0.01f));
            Assert.That(chip.Frame.Right, Is.EqualTo(place.Right).Within(0.01f));
            Assert.That(chip.Frame.Height, Is.EqualTo(place.Height).Within(0.01f));
        }

        [Test]
        public void ThePodCount_IsWhiteInADarkOutline_SofterWhenDimmed()
        {
            TextLook bright = PodChip.CountLook(dim: false);
            TextLook dim = PodChip.CountLook(dim: true);
            Assert.That(bright.FillTop, Is.EqualTo(Rgba.White));
            Assert.That(bright.Outline, Is.EqualTo(DesignTokens.Colors.InkBrown));
            Assert.That(bright.OutlineEm, Is.EqualTo(PodChip.CountOutlineEm));
            Assert.That(dim.FillTop, Is.Not.EqualTo(bright.FillTop));
            Assert.That(dim.Outline, Is.Not.EqualTo(bright.Outline));
        }

        [Test]
        public void TheJamCard_IsCentered_AndHoldsItsChoices()
        {
            foreach ((float w, float h, Insets insets) in Phones())
            {
                foreach (int choices in new[] { 0, 1, 2, 3, 4, 5 })
                {
                    foreach (bool close in new[] { true, false })
                    {
                        JamCardRegions r = ScreenLayout.JamCard(w, h, insets, choices, close);
                        string at = w + "x" + h + " choices=" + choices + " close=" + close;
                        Assert.That(r.Card.Within(r.Safe), Is.True, at + ": the card " + r.Card + " stays on screen");
                        Assert.That(r.Card.Width, Is.EqualTo(0.92f * r.W).Within(0.5f), at);
                        Assert.That(r.Card.CenterX, Is.EqualTo(r.Safe.CenterX).Within(0.5f), at);
                        Assert.That(r.Scale, Is.InRange(0.5f, 1f), at);
                        if (r.Scale >= 1f)
                        {
                            Assert.That(r.Card.CenterY, Is.EqualTo(r.Safe.Top + (r.Safe.Height * 0.51f)).Within(1f), at + ": centered at 51% of the height");
                        }

                        AssertOrdered(r.Ordered, r.Card, at);
                        Assert.That(r.Choices.Count, Is.EqualTo(choices), at);
                        for (int i = 0; i < choices; i++)
                        {
                            Assert.That(r.Choices[i].Within(r.Card), Is.True, at + " choice " + i);
                            Assert.That(r.CostPills[i].Within(r.Card), Is.True, at + " pill " + i);
                            Assert.That(r.CostPills[i].Top, Is.LessThan(r.Choices[i].Bottom), at + ": the pill overlaps its button's bottom edge");
                            Assert.That(r.CostPills[i].Within(r.Choices[i]), Is.True, at + ": the price remains inside its action tap area");
                            Assert.That(r.CostPills[i].CenterX, Is.EqualTo(r.Choices[i].CenterX).Within(0.5f), at);
                            for (int j = 0; j < i; j++)
                            {
                                Assert.That(r.Choices[i].Overlaps(r.Choices[j]), Is.False, at + " choices " + j + " and " + i);
                                Assert.That(r.Choices[i].Overlaps(r.CostPills[j]), Is.False, at + " choice " + i + " and pill " + j);
                            }
                        }

                        if (choices % 2 == 1)
                        {
                            Assert.That(r.Choices[choices - 1].CenterX, Is.EqualTo(r.Safe.CenterX).Within(0.5f), at + ": an odd last choice is centered");
                        }

                        Assert.That(r.Close.IsEmpty, Is.EqualTo(!close), at);
                        if (close)
                        {
                            Assert.That(r.Close.Within(r.Safe), Is.True, at);
                            Assert.That(r.Close.Overlaps(r.Card), Is.True, at + ": the close button sits over the card's corner");
                            Assert.That(r.Close.Overlaps(r.Title), Is.False, at);
                        }

                        for (int i = 0; i < 5; i++)
                        {
                            (Box tile, Box count) = r.WellCell(i, 5);
                            Assert.That(tile.Within(r.Well), Is.True, at + " well tile " + i);
                            Assert.That(count.Within(r.Well), Is.True, at + " well count " + i);
                        }
                    }
                }
            }
        }

        [Test]
        public void TheWinScreen_StacksSignPictureHeroRewardAndNext()
        {
            foreach ((float w, float h, Insets insets) in Phones())
            {
                WinRegions r = ScreenLayout.WinScreen(w, h, insets);
                string at = w + "x" + h;
                foreach (Box box in new[] { r.Sign, r.Picture, r.Hero, r.Pedestal, r.Reward, r.Double, r.Drop, r.Next })
                {
                    Assert.That(box.Within(r.Safe), Is.True, at + ": " + box + " leaves the safe area");
                    Assert.That(box.IsEmpty, Is.False, at);
                }

                Assert.That(r.Sign.Bottom, Is.LessThanOrEqualTo(r.Picture.Top), at);
                Assert.That(r.Hero.Top, Is.LessThan(r.Picture.Bottom), at + ": the hero overlaps the picture's foot");
                Assert.That(r.Hero.Bottom, Is.GreaterThan(r.Pedestal.Top), at + ": the hero stands on the pedestal");
                Assert.That(r.Reward.Overlaps(r.Pedestal), Is.True, at + ": the reward pill sits on the pedestal's front");
                Assert.That(r.Next.Top, Is.GreaterThanOrEqualTo(r.Reward.Bottom), at);
                Assert.That(r.Double.Overlaps(r.Reward), Is.False, at);
                Assert.That(r.Drop.Overlaps(r.Reward), Is.False, at);
                Assert.That(r.Picture.Width, Is.LessThanOrEqualTo(0.8f * r.W + 0.5f), at);
                Assert.That(r.RaysX, Is.EqualTo(r.Hero.CenterX).Within(0.5f), at);
                float touch = Touch(w, h) * 0.95f;
                AssertTargets(new List<Box> { TouchBox(r.Pause, touch), TouchBox(r.Double, touch), r.Next }, r.Safe, touch, at);
                Assert.That(r.Pause.Overlaps(r.Sign), Is.False, at + ": Pause stays clear of the sign");

                // The hero's feet stand on the middle of the pedestal's top (not its back rim).
                (float topY, float ry) = HomeStage.PedestalTop(r.Pedestal);
                float feet = r.Hero.Top + (r.Hero.Height * HomeStage.FeetShare);
                Assert.That(feet, Is.InRange(topY - (ry * 0.5f), topY + (ry * 0.5f)), at + ": the feet on the pedestal's middle");

                // The owner's win picture, drawn from the top, puts its own stone disc under the pedestal's top.
                var screen = new Box(0f, 0f, w, h);
                Box picture = OwnerPictures.TopAnchored(screen, 852, 1846, topY, OwnerPictures.WinStageShare);
                Assert.That(picture.Top, Is.EqualTo(0f).Within(0.01f), at);
                Assert.That(picture.Width, Is.GreaterThanOrEqualTo(w - 0.5f), at + ": it covers the screen's width");
                Assert.That(picture.Bottom, Is.GreaterThanOrEqualTo(h - 0.5f), at + ": and its height");
                Assert.That(picture.Top + (picture.Height * OwnerPictures.WinStageShare), Is.EqualTo(topY).Within(1f), at + ": its disc under the pedestal's top");
                Assert.That(picture.CenterX, Is.EqualTo(screen.CenterX).Within(0.5f), at);
            }
        }

        [Test]
        public void TheSlotTile_AndCornerCountOverlapInsideTheCompactPlate()
        {
            ReferenceGameplayRegions r = ScreenLayout.ReferenceGameplay(1080f, 2160f, Insets.None, 4, 5);
            Box plate = r.Slots[0];
            Box tile = ReferenceGameplayRegions.SlotTile(plate);
            float lip = Math.Min(plate.Width, plate.Height) * ReferenceGameplayRegions.SlotLipShare;
            float face = plate.Height - lip;
            Assert.That(tile.Width, Is.EqualTo(tile.Height).Within(0.01f));
            Assert.That(tile.Width, Is.EqualTo(Math.Min(plate.Width, face) * 0.78f).Within(0.5f));
            Assert.That(tile.CenterY, Is.EqualTo(plate.Top + face * 0.5f).Within(0.5f));
            Assert.That(tile.CenterX, Is.EqualTo(plate.CenterX).Within(0.5f));
            Box count = ReferenceGameplayRegions.SlotCount(plate);
            Assert.That(count.CenterX, Is.GreaterThan(plate.CenterX));
            Assert.That(count.CenterY, Is.GreaterThan(plate.CenterY));
            Assert.That(count.Top, Is.LessThan(tile.Bottom), "count overlaps the icon's lower corner");
            Assert.That(count.Within(plate), Is.True);
            Assert.That(tile.Width, Is.GreaterThan(0.09f * r.W), "about 0.1 W (the slots shrank so the tray shows its pods' rows)");
        }

        [Test]
        public void TwoOrThreeColumns_StayTogether_AtTheirWidest()
        {
            foreach (int stacks in new[] { 2, 3 })
            {
                ReferenceGameplayRegions r = ScreenLayout.ReferenceGameplay(1080f, 1080f * ScreenLayout.ReferenceAspect, Insets.None, stacks, 5);
                for (int i = 0; i < stacks; i++)
                {
                    Assert.That(r.Columns[i].Width, Is.EqualTo(ReferenceGameplayRegions.PodMaxShare * r.W).Within(1f), stacks + " columns");
                }

                for (int i = 1; i < stacks; i++)
                {
                    Assert.That(r.Columns[i].Left - r.Columns[i - 1].Right, Is.LessThanOrEqualTo((0.04f * r.W) + 0.5f), stacks + " columns sit together");
                }

                Assert.That((r.Columns[0].Left + r.Columns[stacks - 1].Right) / 2f, Is.EqualTo(r.Safe.CenterX).Within(0.5f), stacks + " columns centered");
            }
        }

        [Test]
        public void ThePetalsPill_FitsItsAmount_TheLotusInside_TheAmountRightAfterIt()
        {
            // Home's pill box (0.38 W × 0.095 W at 1080) and amounts from "0" to "12 345" (about 0.3 to 1.8 of its height).
            var box = new Box(650f, 40f, 1060f, 142.6f);
            float h = box.Height;
            foreach (bool plus in new[] { false, true })
            {
                float reach = plus ? h * PetalsPillParts.PlusOut : 0f;
                PetalsPillParts zero = PetalsPillParts.Fit(box, h * 0.3f, plus);
                PetalsPillParts large = PetalsPillParts.Fit(box, h * 1.8f, plus);
                foreach (PetalsPillParts parts in new[] { zero, large })
                {
                    string at = "plus=" + plus + " width=" + parts.Pill.Width;
                    Assert.That(parts.Pill.Height, Is.EqualTo(h).Within(0.01f), at);
                    Assert.That(parts.Pill.Right + reach, Is.EqualTo(box.Right).Within(0.01f), at + ": the pill (and the \"+\") ends at the box's right end");

                    // The lotus inside the pill's left end: the picture's visible part (94% × 73% of its box) within the pill.
                    Box lotus = parts.Lotus;
                    Assert.That(lotus.Left + (lotus.Width * 0.03f), Is.GreaterThan(parts.Pill.Left + (h * 0.05f)), at + ": not over the left edge");
                    Assert.That(lotus.CenterY - (lotus.Height * 0.365f), Is.GreaterThan(parts.Pill.Top), at);
                    Assert.That(lotus.CenterY + (lotus.Height * 0.365f), Is.LessThan(parts.Face.Bottom), at);

                    // The amount starts right after the lotus whatever its length, never in the pill's middle.
                    Assert.That(parts.Amount.Left, Is.EqualTo(lotus.Right + (h * PetalsPillParts.AmountGap)).Within(0.01f), at);
                    Assert.That(parts.AmountSize, Is.EqualTo(h * PetalsPillParts.AmountShare).Within(0.01f), at);
                    if (plus)
                    {
                        Assert.That(parts.Plus.Left, Is.GreaterThan(parts.Amount.Right), at + ": the \"+\" after the amount");
                        Assert.That(parts.Plus.Right, Is.EqualTo(box.Right).Within(0.01f), at);
                    }
                    else
                    {
                        Assert.That(parts.Plus.IsEmpty, Is.True, at);
                    }
                }

                Assert.That(large.Amount.Left - large.Pill.Left, Is.EqualTo(zero.Amount.Left - zero.Pill.Left).Within(0.01f), "the same place after the lotus");
                Assert.That(zero.Amount.Width, Is.EqualTo(h * 0.3f).Within(0.01f), "a short amount gets a short pill");
                Assert.That(large.Amount.Width, Is.EqualTo(h * 1.8f).Within(0.01f));
                Assert.That(zero.Pill.Width, Is.LessThan(large.Pill.Width));
            }

            // A text engine that cannot measure yet: the whole box, the amount still after the lotus.
            PetalsPillParts unknown = PetalsPillParts.Fit(box, 0f, false);
            Assert.That(unknown.Pill.Left, Is.EqualTo(box.Left).Within(0.01f));
            Assert.That(unknown.Pill.Right, Is.EqualTo(box.Right).Within(0.01f));
            Assert.That(unknown.Amount.Left, Is.EqualTo(unknown.Lotus.Right + (h * PetalsPillParts.AmountGap)).Within(0.01f));

            // Longer than the box: the pill takes the whole box (the "+" reaching beyond it, as the reference's) before
            // its digits shrink. Centered (align 0.5): the pill and its "+" around the box's middle.
            PetalsPillParts huge = PetalsPillParts.Fit(box, h * 9f, true);
            Assert.That(huge.Pill.Left, Is.EqualTo(box.Left).Within(0.01f));
            Assert.That(huge.Pill.Right, Is.EqualTo(box.Right).Within(0.01f));
            Assert.That(huge.Amount.Right, Is.LessThan(huge.Plus.Left), "the amount still ends before the \"+\"");
            PetalsPillParts centered = PetalsPillParts.Fit(box, h * 0.6f, true, 0.5f);
            Assert.That((centered.Pill.Left + centered.Plus.Right) / 2f, Is.EqualTo(box.CenterX).Within(0.01f));

            Assert.That(PetalsPillParts.WidthText(NumberText.Group(1240)), Is.EqualTo("0" + NumberText.Separator + "000"), "measured on zeros, so a count-up keeps its pill");
        }

        /// <summary>
        /// Home (spec 005 FR-024, FR-030): its regions in order inside the safe area; the header row (the owner's
        /// request of 2026-10-04) with Settings, the Petals pill's box and the Avatar on one middle line, the Avatar
        /// Settings' mirror, the pill's box 0.44 W × 0.105 W centered on the safe area at least 0.03 W clear of both, its
        /// flowers between them and the logo picture's letters under the row; the plaque, Play and the teaser row above
        /// the bottom menu (Play's bottom and the free booster's touch box end a gap over its top, less the reserve);
        /// Play 0.15 H tall unless the plaque would rise above 58% of H, then shorter (never under 0.11 H nor the touch
        /// minimum); the Daily Challenge the right column's first side button; and every button, the bottom menu's places
        /// included, reachable and clear of the others.
        /// </summary>
        [Test]
        public void Home_FollowsTheReference_AndKeepsEveryButtonReachable()
        {
            foreach ((float w, float h, Insets insets) in Phones())
            {
                foreach (float reserve in new[] { 0f, 132f * DesignTokens.ScaleFor(w, h) })
                {
                    ReferenceHomeRegions r = ScreenLayout.ReferenceHome(w, h, insets, reserve);
                    string at = w + "x" + h + " reserve=" + reserve;
                    float touch = Touch(w, h);
                    // The teaser row's touch boxes end at the menu's top (the medallion's) less the reserve: the owner lowered
                    // Home's bottom group by about the menu's gap (2026-10-05, spec 005 FR-036).
                    float limit = r.NavTop - reserve;
                    AssertOrdered(r.Ordered, r.Safe, at);

                    // The header row: [Settings]  [ Petals + ]  [Avatar] on Settings' middle line.
                    float sw = r.W;
                    Assert.That(r.Settings.Left, Is.EqualTo(r.Safe.Left + (0.04f * sw)).Within(0.5f), at);
                    Assert.That(r.Avatar.Right, Is.EqualTo(r.Safe.Right - (0.04f * sw)).Within(0.5f), at + ": the Avatar mirrors Settings");
                    Assert.That(r.Avatar.Width, Is.EqualTo(r.Settings.Width).Within(0.01f), at);
                    Assert.That(r.Avatar.Height, Is.EqualTo(r.Settings.Height).Within(0.01f), at);
                    Assert.That(r.Avatar.Top, Is.EqualTo(r.Settings.Top).Within(0.01f), at);
                    Assert.That(r.Settings.Width, Is.EqualTo(ReferenceHomeRegions.SideButtonShare * sw).Within(0.5f), at);
                    Assert.That(r.Petals.CenterY, Is.EqualTo(r.Settings.CenterY).Within(0.5f), at + ": the pill on Settings' middle line");
                    Assert.That(r.Petals.CenterX, Is.EqualTo(r.Safe.CenterX).Within(0.5f), at + ": the pill centered");
                    Assert.That(r.Petals.Width, Is.EqualTo(ReferenceHomeRegions.PetalsWidthShare * sw).Within(0.5f), at);
                    Assert.That(r.Petals.Height, Is.EqualTo(ReferenceHomeRegions.PetalsHeightShare * sw).Within(0.5f), at);
                    Assert.That(r.Petals.Left - r.Settings.Right, Is.GreaterThanOrEqualTo(0.03f * sw), at + ": the pill clear of Settings");
                    Assert.That(r.Avatar.Left - r.Petals.Right, Is.GreaterThanOrEqualTo(0.03f * sw), at + ": the pill clear of the Avatar");

                    Box logo = r.LogoPicture();
                    Assert.That(logo.Top + (0.1f * logo.Height), Is.GreaterThanOrEqualTo(r.Header.Bottom - 0.5f), at + ": the logo's letters under the header row");
                    Assert.That(r.Daily.Top, Is.GreaterThan(r.Avatar.Bottom), at + ": the Daily Challenge under the Avatar");

                    Assert.That(r.NavTop, Is.EqualTo(ScreenLayout.BottomNavTop(w, h, insets)).Within(0.01f), at);
                    Assert.That(r.Teaser.Bottom, Is.LessThanOrEqualTo(limit + 0.5f), at + ": the teaser above the bottom menu and the reserve");
                    Assert.That(TouchBox(r.FreeBooster, touch).Bottom, Is.LessThanOrEqualTo(limit + 0.5f), at + ": the free booster's touch box above them");
                    Assert.That(r.Play.Bottom, Is.LessThan(limit - (touch / 2f)), at + ": Play ends above the medallion's top with a gap");
                    if (HomeLook.ShowsTeaser)
                    {
                        Assert.That(r.Play.Bottom, Is.LessThanOrEqualTo(TouchBox(r.FreeBooster, touch).Top + 0.5f), at + ": Play clear of the free booster's touch box");
                    }
                    else
                    {
                        Assert.That(TouchBox(r.FreeBooster, touch).Bottom, Is.LessThanOrEqualTo(r.Play.Top + 0.5f), at + ": the free booster beside the plaque, clear of Play");
                    }
                    Assert.That(r.Diorama.Top, Is.GreaterThanOrEqualTo(r.Logo.Bottom), at);
                    Assert.That(r.Plaque.Top, Is.LessThan(r.Diorama.Bottom), at + ": the plaque stands at the diorama's foot");
                    Assert.That(r.Play.Width, Is.EqualTo(ReferenceHomeRegions.PlayWidthShare * r.W).Within(0.5f), at);
                    Assert.That(r.Plaque.Width, Is.EqualTo(ReferenceHomeRegions.PlaqueWidthShare * r.W).Within(0.5f), at);
                    float sh = r.Safe.Height;
                    Assert.That(r.Play.Height, Is.InRange(Math.Max(ReferenceHomeRegions.PlayMinShare * sh, touch) - 0.5f, (ReferenceHomeRegions.PlayShare * sh) + 0.5f), at);
                    if (r.Play.Height < (ReferenceHomeRegions.PlayShare * sh) - 0.5f && r.Play.Height > Math.Max(ReferenceHomeRegions.PlayMinShare * sh, touch) + 0.5f)
                    {
                        Assert.That(r.Plaque.Top, Is.EqualTo(r.Safe.Top + (ReferenceHomeRegions.PlaqueFloorShare * sh)).Within(0.5f), at + ": Play shrinks only to keep the plaque at 58% of H");
                    }

                    Assert.That(r.SideButton(true, 0), Is.EqualTo(r.Daily), at);
                    Assert.That(r.Daily.Top, Is.GreaterThan(r.DailyReward.Bottom), at + ": the Daily Challenge under the Daily Reward's promo scene");
                    Assert.That(r.NoAds.Top, Is.EqualTo(r.DailyReward.Top).Within(0.01f), at + ": the promo scenes on one line");
                    Assert.That(r.NoAds.Width, Is.EqualTo(HomePromo.WidthShare * ReferenceHomeRegions.PromoScale * r.W).Within(0.5f), at);
                    Assert.That(r.NoAds.Top, Is.EqualTo(Math.Max(r.Safe.Top + (ReferenceHomeRegions.PromoTopShare * sh), r.Settings.Bottom + (0.02f * r.W))).Within(0.5f), at + ": the promo scenes in the logo's place");
                    Assert.That(HomePromo.PlateBox(r.NoAds).Top, Is.GreaterThan(r.Header.Bottom), at + ": No Ads' plate under the header");
                    Assert.That(r.Daily.Top - r.DailyReward.Bottom, Is.EqualTo(ReferenceHomeRegions.DailyGapShare * r.W).Within(0.5f), at);
                    Assert.That(r.Daily.Overlaps(r.Logo), Is.False, at + ": the Daily Challenge under the logo");
                    Assert.That(r.Daily.Bottom, Is.LessThan(r.Plaque.Top), at + ": the Daily Challenge above the plaque");

                    var targets = new List<Box>();
                    foreach ((string _, Box box) in r.Buttons)
                    {
                        targets.Add(TouchBox(box, touch * 0.95f));
                    }

                    BottomNavRegions nav = ScreenLayout.BottomNav(w, h, insets, BottomNav.Order, NavPlace.Home);
                    foreach ((string _, Box box) in nav.Buttons)
                    {
                        targets.Add(box);
                    }

                    AssertTargets(targets, r.Safe, touch * 0.95f, at);
                }
            }

            // On the reference's 19.5:9 phone (the preview's insets) Play keeps its full height.
            ReferenceHomeRegions reference = ScreenLayout.ReferenceHome(1080f, 2340f, new Insets(110f, 63f));
            Assert.That(reference.Play.Height, Is.EqualTo(ReferenceHomeRegions.PlayShare * reference.Safe.Height).Within(0.5f));
        }

        /// <summary>
        /// The bottom menu (spec 005 FR-030, the owner's wooden variant): on every phone and for one to five shown places,
        /// the bar across the screen to its bottom; the plank 0.14 W tall on the safe bottom; the places in their order,
        /// sharing the span evenly and centered; the medallion 0.2 W over the active place, rising 0.03 W above the plank,
        /// its disc staying on the screen; the icons in their places (the active one in the disc); every place but the
        /// active one a touch target of at least the touch minimum inside the safe area, clear of the others; and the
        /// menu's top the same whatever its places.
        /// </summary>
        [Test]
        public void TheBottomMenu_SpreadsItsPlacesInOrder_AndRaisesTheActiveOne()
        {
            NavPlace[][] sets =
            {
                new[] { NavPlace.Home },
                new[] { NavPlace.Home, NavPlace.Leaderboard },
                new[] { NavPlace.Shop, NavPlace.Home, NavPlace.Leaderboard },
                new[] { NavPlace.Shop, NavPlace.Home, NavPlace.Leaderboard, NavPlace.Album },
                new[] { NavPlace.Shop, NavPlace.Wardrobe, NavPlace.Home, NavPlace.Leaderboard },
                new[] { NavPlace.Shop, NavPlace.Wardrobe, NavPlace.Home, NavPlace.Leaderboard, NavPlace.Album },
            };
            foreach ((float w, float h, Insets insets) in Phones())
            {
                float touch = Touch(w, h);
                foreach (NavPlace[] places in sets)
                {
                    foreach (NavPlace active in places)
                    {
                        // Every place is a page or Home (the owner's request of 2026-10-04), so each can be the active one.
                        BottomNavRegions r = ScreenLayout.BottomNav(w, h, insets, places, active);
                        string at = w + "x" + h + " " + string.Join(",", places) + " active=" + active;
                        float sw = r.Safe.Width;
                        Assert.That(r.Places, Is.EqualTo(places), at + ": the places in their order");
                        Assert.That(r.Bar.Left, Is.EqualTo(0f).Within(0.01f), at);
                        Assert.That(r.Bar.Right, Is.EqualTo(w).Within(0.01f), at);
                        Assert.That(r.Bar.Bottom, Is.EqualTo(h).Within(0.01f), at + ": the wood runs to the screen's bottom");
                        Assert.That(r.Plank.Height, Is.EqualTo(BottomNav.PlankShare * sw).Within(0.5f), at);
                        Assert.That(r.Plank.Bottom, Is.EqualTo(r.Safe.Bottom).Within(0.01f), at + ": the plank sits on the safe bottom");
                        Assert.That(r.Plank.Within(r.Safe), Is.True, at);
                        Assert.That(r.Bar.Top, Is.EqualTo(r.Plank.Top).Within(0.01f), at + ": the bar's picture starts at the plank's top (no vines over it)");
                        Assert.That(r.Top, Is.EqualTo(ScreenLayout.BottomNavTop(w, h, insets)).Within(0.01f), at + ": the top whatever the places");
                        Assert.That(r.Top, Is.LessThanOrEqualTo(Math.Min(r.Bar.Top, r.Medallion.Top) + 0.01f), at);

                        // The places: one column each across the span, equal, touching, centered.
                        Assert.That(r.PlaceBoxes.Count, Is.EqualTo(places.Length), at);
                        Assert.That(r.PlaceBoxes[0].Left, Is.EqualTo(r.Safe.Left + (BottomNav.SpanStart * sw)).Within(0.5f), at);
                        Assert.That(r.PlaceBoxes[places.Length - 1].Right, Is.EqualTo(r.Safe.Left + (BottomNav.SpanEnd * sw)).Within(0.5f), at);
                        Assert.That(r.PlaceBoxes[0].Left - r.Safe.Left, Is.EqualTo(r.Safe.Right - r.PlaceBoxes[places.Length - 1].Right).Within(0.5f), at + ": centered");
                        for (int i = 0; i < places.Length; i++)
                        {
                            Box place = r.PlaceBoxes[i];
                            Assert.That(place.Within(r.Plank), Is.True, at + ": place " + i + " on the plank");
                            Assert.That(place.Width, Is.EqualTo(r.PlaceBoxes[0].Width).Within(0.01f), at + ": evenly spread");
                            if (i > 0)
                            {
                                Assert.That(place.Left, Is.EqualTo(r.PlaceBoxes[i - 1].Right).Within(0.01f), at);
                            }

                            Box icon = r.Icon(i);
                            if (i == r.ActiveIndex)
                            {
                                Assert.That(icon.Within(r.Disc), Is.True, at + ": the active icon in the disc");
                            }
                            else
                            {
                                Assert.That(icon.Within(r.Plank), Is.True, at + ": icon " + i + " on the plank");
                                Assert.That(icon.Left, Is.GreaterThanOrEqualTo(place.Left - 0.5f), at);
                                Assert.That(icon.Right, Is.LessThanOrEqualTo(place.Right + 0.5f), at);
                                Assert.That(icon.Overlaps(r.Disc), Is.False, at + ": icon " + i + " clear of the medallion");
                            }
                        }

                        // The medallion over the active place, raised, on screen.
                        Box active0 = r.PlaceBoxes[r.ActiveIndex];
                        Assert.That(r.Places[r.ActiveIndex], Is.EqualTo(active), at);
                        Assert.That(r.Medallion.Width, Is.EqualTo(Math.Min(BottomNav.MedallionShare * sw, (h - r.Medallion.Top) / (0.5f + (BottomNav.DiscShare / 2f)))).Within(0.5f), at + ": 0.2 W, less when its disc would leave the screen");
                        Assert.That(r.Medallion.Width, Is.GreaterThan(0.16f * sw), at);
                        Assert.That(r.Medallion.Height, Is.EqualTo(r.Medallion.Width).Within(0.01f), at);
                        Assert.That(r.Medallion.CenterX, Is.EqualTo(active0.CenterX).Within(0.01f), at + ": the medallion over the active place");
                        Assert.That(r.Medallion.Top, Is.EqualTo(r.Plank.Top - (BottomNav.RiseFor(r.Safe) * sw)).Within(0.5f), at + ": responsive selected-button reserve");
                        Assert.That(r.Disc.Bottom, Is.LessThanOrEqualTo(h + 0.5f), at + ": its disc stays on the screen");
                        Assert.That(r.Top, Is.EqualTo(r.Safe.Bottom - ((BottomNav.PlankShare+BottomNav.RiseFor(r.Safe)) * sw)).Within(0.5f), at + ": content stays above the selected button");
                        Assert.That(r.Medallion.Left, Is.GreaterThanOrEqualTo(-0.5f), at);
                        Assert.That(r.Medallion.Right, Is.LessThanOrEqualTo(w + 0.5f), at);

                        // The taps: every place but the active one, each in its column.
                        var targets = new List<Box>();
                        foreach ((string name, Box box) in r.Buttons)
                        {
                            Assert.That(name, Is.Not.EqualTo(BottomNav.Key(active)), at + ": the active place takes no tap");
                            targets.Add(box);
                        }

                        Assert.That(targets.Count, Is.EqualTo(places.Length - 1), at);
                        for (int i = 0; i < places.Length; i++)
                        {
                            Box t = r.Touch(i);
                            Assert.That(t.Left, Is.GreaterThanOrEqualTo(r.PlaceBoxes[i].Left - 0.5f), at);
                            Assert.That(t.Right, Is.LessThanOrEqualTo(r.PlaceBoxes[i].Right + 0.5f), at);
                            Assert.That(t.Bottom, Is.EqualTo(r.Safe.Bottom).Within(0.01f), at);
                        }

                        AssertTargets(targets, r.Safe, touch * 0.95f, at);

                        // The bar's picture: its plank and band inside the box, a groove between two places.
                        NavBarShape shape = r.Shape;
                        Assert.That(shape.Grooves.Count, Is.EqualTo(places.Length - 1), at);
                        Assert.That(shape.PlankTop, Is.InRange(0f, 1f), at);
                        Assert.That(shape.BandBottom, Is.InRange(shape.PlankTop, 1f), at);
                        for (int i = 0; i < shape.Grooves.Count; i++)
                        {
                            Assert.That(shape.Grooves[i], Is.InRange(shape.PlankLeft, shape.PlankRight), at);
                            Assert.That(shape.Grooves[i] * r.Bar.Width, Is.EqualTo(r.PlaceBoxes[i + 1].Left).Within(0.5f), at + ": groove " + i + " between two places");
                        }
                    }
                }
            }
        }

        /// <summary>
        /// The places a player sees (spec 005 FR-030; the owner's request of 2026-10-04: "the menu's places must always be
        /// visible"): all five always, in their order; Home always open and each other place once its feature unlocks
        /// (<see cref="BottomNav.IsOpen"/>); a locked place's level from the build's roadmap (the Shop 12, the Wardrobe 44,
        /// the Leaderboard 10, the Scene Album 27 in <see cref="UnlockRoadmap.Default"/>; the switched-off Collection's 2); and
        /// on every phone each place's
        /// padlock badge (0.34 of its icon) on its icon's lower right, inside the plank's band and clear of the medallion.
        /// </summary>
        [Test]
        public void TheBottomMenu_ShowsEveryPlaceAlways_AndKnowsWhichAreOpenAndFromWhichLevel()
        {
            Assert.That(BottomNav.Order, Is.EqualTo(new[] { NavPlace.Shop, NavPlace.Wardrobe, NavPlace.Home, NavPlace.Leaderboard, NavPlace.Album }));

            // Which places are open: Home and the Wardrobe's coming-soon page always; each other with its feature.
            foreach (NavPlace place in BottomNav.Order)
            {
                Assert.That(BottomNav.IsOpen(place, HomeLook.Early), Is.EqualTo(place == NavPlace.Home || place == NavPlace.Wardrobe), place + " on an early Home");
                Assert.That(BottomNav.IsOpen(place, HomeLook.All), Is.True, place + " once everything is unlocked");
            }

            Assert.That(BottomNav.IsOpen(NavPlace.Shop, HomeLook.Early with { Store = true }), Is.True);
            Assert.That(BottomNav.IsOpen(NavPlace.Leaderboard, HomeLook.Early with { Rank = true }), Is.True);
            Assert.That(BottomNav.IsOpen(NavPlace.Collection, HomeLook.Early with { Collection = true }), Is.True);
            Assert.That(BottomNav.IsOpen(NavPlace.Album, HomeLook.Early with { Album = true }), Is.True);
            Assert.That(BottomNav.IsOpen(NavPlace.Album, HomeLook.Early with { Collection = true }), Is.False, "the album opens with its own unlock");
            Assert.That(BottomNav.IsOpen(NavPlace.Shop, HomeLook.Early with { Rank = true, Collection = true }), Is.False, "one unlock opens its own place only");

            // From which level a locked place is available: the roadmap's unlocks, the Collection's first picture, Home's 1.
            Func<string, int?> roadmap = UnlockRoadmap.Default.LevelOf;
            Assert.That(BottomNav.UnlockLevel(NavPlace.Shop, roadmap), Is.EqualTo(12));
            Assert.That(BottomNav.UnlockLevel(NavPlace.Wardrobe, roadmap), Is.EqualTo(1), "the coming-soon page opens from Level 1");
            Assert.That(BottomNav.UnlockLevel(NavPlace.Leaderboard, roadmap), Is.EqualTo(10));
            Assert.That(BottomNav.UnlockLevel(NavPlace.Collection, roadmap), Is.EqualTo(2).And.EqualTo(BottomNav.CollectionLevel));
            Assert.That(BottomNav.UnlockLevel(NavPlace.Album, roadmap), Is.EqualTo(27));
            Assert.That(BottomNav.UnlockLevel(NavPlace.Home, roadmap), Is.EqualTo(1));
            Assert.That(BottomNav.UnlockLevel(NavPlace.Shop, id => id == HomeLook.StoreUnlock ? 15 : (int?)null), Is.EqualTo(15), "the build's own roadmap decides");
            Assert.That(BottomNav.UnlockLevel(NavPlace.Shop, _ => null), Is.EqualTo(1), "an unlock the roadmap does not list counts from Level 1");

            // The screens lay the five places out whatever the look; each locked place's badge stays on its icon.
            foreach ((float w, float h, Insets insets) in Phones())
            {
                foreach (NavPlace active in BottomNav.Order)
                {
                    BottomNavRegions r = ScreenLayout.BottomNav(w, h, insets, BottomNav.Order, active);
                    string at = w + "x" + h + " active=" + active;
                    Assert.That(r.Places, Is.EqualTo(BottomNav.Order), at + ": all five places");
                    for (int i = 0; i < r.Places.Count; i++)
                    {
                        if (i == r.ActiveIndex)
                        {
                            continue; // the raised place is never locked: its page shows the notice instead
                        }

                        Box icon = r.Icon(i);
                        Box badge = BottomNav.LockBox(icon);
                        Assert.That(badge.Width, Is.EqualTo(BottomNav.LockShare * icon.Width).Within(0.01f), at + ": the badge 0.34 of the icon");
                        Assert.That(badge.Height, Is.EqualTo(badge.Width).Within(0.01f), at);
                        Assert.That(badge.Within(icon), Is.True, at + ": badge " + i + " on its icon");
                        Assert.That(badge.Within(r.Plank), Is.True, at + ": badge " + i + " inside the plank's band");
                        Assert.That(badge.Left, Is.GreaterThan(icon.CenterX), at + ": at the icon's right");
                        Assert.That(badge.Top, Is.GreaterThan(icon.CenterY), at + ": at the icon's bottom");
                        Assert.That(badge.Overlaps(r.Disc), Is.False, at + ": badge " + i + " clear of the medallion");
                        Assert.That(BottomNav.LockDisc(badge) * 1.16f, Is.EqualTo(badge.Width).Within(0.01f), at + ": the disc and its ring fill the badge");
                    }
                }
            }

            // The active place shows even when the list leaves it out.
            BottomNavRegions single = ScreenLayout.BottomNav(1080f, 2340f, new Insets(110f, 63f), new[] { NavPlace.Home }, NavPlace.Shop);
            Assert.That(single.Places, Is.EqualTo(new[] { NavPlace.Shop, NavPlace.Home }));
            Assert.That(single.Active, Is.EqualTo(NavPlace.Shop));

            // Each place's icon is the owner's picture with its slot.
            foreach (NavPlace place in BottomNav.Order)
            {
                Assert.That(OwnerPictures.NavIcon(place), Is.EqualTo("nav-" + BottomNav.Key(place)));
                Assert.That(OwnerPictures.SlotOf(OwnerPictures.NavIcon(place)), Is.EqualTo(BottomNav.Slot(place)));
                Assert.That(AssetSlots.Has(BottomNav.Slot(place)), Is.True, place.ToString());
                Assert.That(ShapeLibrary.Has(BottomNav.Fallback(place).ShapeId), Is.True, place + "'s stand-in glyph");
            }

            Assert.That(AssetSlots.Has("ui.nav.bar") && AssetSlots.Has("ui.nav.medallion"), Is.True);
            Assert.That(AssetSlots.Has("ui.nav.lock") && AssetSlots.Has("ui.locked.notice") && ShapeLibrary.Has("ui.lock"), Is.True);
        }

        /// <summary>
        /// The locked notice (spec 005 FR-030, contracts/look.md §6.7) on every phone, in a locked page's notice area (the
        /// same for the four pages: the Leaderboard's and the Collection's areas are the Store page's list box too): the
        /// icon, the message and the hint top to bottom, inside the area and centered in it, at their sizes (the icon 0.4 of
        /// the area's width, the lines 0.94 of it, 0.1 and 0.07 tall), the padlock badge on the icon's lower right; the
        /// locked page's panel under its header and the notice's area inside it above the bottom menu; and on a short area
        /// everything still inside, the icon smaller.
        /// </summary>
        [Test]
        public void TheLockedNotice_KeepsItsPartsInOrder_InsideItsArea_OnEveryPhone()
        {
            foreach ((float w, float h, Insets insets) in Phones())
            {
                string phone = w + "x" + h;
                LockedPageRegions page = ScreenLayout.LockedPage(w, h, insets);
                Assert.That(page.Panel.Top, Is.GreaterThan(page.Header.Row.Bottom), phone + ": the panel under the header");
                Assert.That(page.Panel.Bottom, Is.EqualTo(h).Within(0.01f), phone + ": the panel to the screen's bottom");
                Assert.That(page.Notice.Top, Is.GreaterThan(page.Panel.Top), phone);
                Assert.That(page.Notice.Left, Is.GreaterThanOrEqualTo(page.Panel.Left), phone);
                Assert.That(page.Notice.Right, Is.LessThanOrEqualTo(page.Panel.Right), phone);
                Assert.That(page.Notice.Bottom, Is.LessThanOrEqualTo(page.NavTop + 0.01f), phone + ": the notice above the bottom menu");
                Assert.That(page.NavTop, Is.EqualTo(ScreenLayout.BottomNavTop(w, h, insets)).Within(0.01f), phone);
                Assert.That(page.Notice, Is.EqualTo(ScreenLayout.ReferenceStore(w, h, insets, false, false).List), phone + ": where the Store page's list would be");

                Assert.That(ScreenLayout.ReferenceLeaderboard(w, h, insets).Area, Is.EqualTo(page.Notice), phone + ": the Leaderboard page's area");
                Assert.That(ScreenLayout.ReferenceCollection(w, h, insets).Area, Is.EqualTo(page.Notice), phone + ": the Collection page's area");
                foreach ((string name, Box area) in new[] { ("page", page.Notice) })
                {
                    string at = phone + " " + name;
                    LockedNoticeRegions r = ScreenLayout.LockedNotice(area);
                    float a = area.Width;
                    IReadOnlyList<(string Name, Box Box)> parts = r.Ordered;
                    for (int i = 0; i < parts.Count; i++)
                    {
                        Assert.That(parts[i].Box.Within(area), Is.True, at + ": " + parts[i].Name + " inside the area");
                        Assert.That(parts[i].Box.CenterX, Is.EqualTo(area.CenterX).Within(0.5f), at + ": " + parts[i].Name + " centered");
                        if (i > 0)
                        {
                            Assert.That(parts[i].Box.Top, Is.GreaterThanOrEqualTo(parts[i - 1].Box.Bottom - 0.01f), at + ": " + parts[i].Name + " under " + parts[i - 1].Name);
                        }
                    }

                    Assert.That(r.Icon.Width, Is.EqualTo(LockedNoticeRegions.IconShare * a).Within(0.5f), at + ": the icon 0.4 of the area's width");
                    Assert.That(r.Icon.Height, Is.EqualTo(r.Icon.Width).Within(0.01f), at);
                    Assert.That(r.Message.Width, Is.EqualTo(LockedNoticeRegions.TextWidthShare * a).Within(0.5f), at);
                    Assert.That(r.Message.Height, Is.EqualTo(LockedNoticeRegions.MessageShare * a).Within(0.5f), at);
                    Assert.That(r.Hint.Width, Is.EqualTo(LockedNoticeRegions.TextWidthShare * a).Within(0.5f), at);
                    Assert.That(r.Hint.Height, Is.EqualTo(LockedNoticeRegions.HintShare * a).Within(0.5f), at);
                    Assert.That(r.Badge, Is.EqualTo(BottomNav.LockBox(r.Icon)), at + ": the menu's badge recipe");
                    Assert.That(r.Badge.Within(r.Icon), Is.True, at);
                    Assert.That(r.Badge.Left, Is.GreaterThan(r.Icon.CenterX), at + ": at the icon's right");
                    Assert.That(r.Badge.Top, Is.GreaterThan(r.Icon.CenterY), at + ": at the icon's bottom");
                    Assert.That(r.Bounds.Within(area), Is.True, at);
                    Assert.That(r.Icon.Top - area.Top, Is.EqualTo(area.Bottom - r.Hint.Bottom).Within(0.5f), at + ": the stack centered");
                }
            }

            // A short area: the icon shrinks first, then the whole stack; nothing leaves the area.
            foreach (float height in new[] { 420f, 300f, 160f, 60f })
            {
                var area = new Box(40f, 100f, 940f, 100f + height);
                LockedNoticeRegions r = ScreenLayout.LockedNotice(area);
                string at = "a 900 x " + height + " area";
                foreach ((string name, Box box) in r.Ordered)
                {
                    Assert.That(box.Within(area.Inset(-0.01f)), Is.True, at + ": " + name + " inside the area");
                }

                Assert.That(r.Icon.Width, Is.LessThan(LockedNoticeRegions.IconShare * area.Width), at + ": a smaller icon");
                Assert.That(r.Badge.Within(r.Icon), Is.True, at);
            }
        }

        [Test]
        public void TheWardrobe_FollowsTheReference_AndKeepsEveryButtonReachable()
        {
            foreach ((float w, float h, Insets insets) in Phones())
            {
                foreach (bool chips in new[] { false, true })
                {
                    ReferenceWardrobeRegions r = ScreenLayout.ReferenceWardrobe(w, h, insets, chips);
                    string at = w + "x" + h + " chips=" + chips;
                    AssertOrdered(r.Ordered, r.Safe, at);
                    Assert.That(r.Chips.IsEmpty, Is.EqualTo(!chips), at);
                    Assert.That(r.Hero.Bottom, Is.GreaterThan(r.Pedestal.Top), at + ": the hero stands on the pedestal");
                    Assert.That(r.NameTab.Within(r.NameCard), Is.True, at);
                    Assert.That(r.Grid.Within(r.Panel), Is.True, at);
                    Assert.That(r.Panel.Bottom, Is.EqualTo(h).Within(0.5f), at + ": the panel runs to the screen's bottom");
                    Assert.That(r.Banner.Overlaps(r.Back), Is.False, at);

                    // Everything above the bottom menu (FR-030): the cards, the footer and the page arrows' touch boxes.
                    Assert.That(r.NavTop, Is.EqualTo(ScreenLayout.BottomNavTop(w, h, insets)).Within(0.01f), at);
                    Assert.That(r.Grid.Bottom, Is.LessThanOrEqualTo(r.NavTop), at + ": the cards above the bottom menu");
                    Assert.That(r.Footer.Bottom, Is.LessThanOrEqualTo(r.NavTop), at + ": the footer above the bottom menu");
                    Assert.That(TouchBox(r.PageNext, Touch(w, h)).Bottom, Is.LessThanOrEqualTo(r.NavTop + 0.5f), at + ": the page arrows' touch boxes above it");
                    foreach (int count in new[] { 4, 5 })
                    {
                        for (int i = 0; i < count; i++)
                        {
                            Assert.That(r.Tab(i, count).Within(r.Tabs), Is.True, at + " tab " + i + " of " + count);
                            if (i > 0)
                            {
                                Assert.That(r.Tab(i, count).Overlaps(r.Tab(i - 1, count)), Is.False, at);
                            }
                        }
                    }

                    for (int i = 0; i < ReferenceWardrobeRegions.Columns; i++)
                    {
                        Assert.That(r.Card(i).Within(r.Grid), Is.True, at + " card " + i);
                        if (i > 0)
                        {
                            Assert.That(r.Card(i).Overlaps(r.Card(i - 1)), Is.False, at);
                        }
                    }

                    float touch = Touch(w, h) * 0.95f;
                    var targets = new List<Box>();
                    foreach ((string _, Box box) in r.Buttons)
                    {
                        targets.Add(TouchBox(box, touch));
                    }

                    foreach ((string _, Box box) in ScreenLayout.BottomNav(w, h, insets, BottomNav.Order, NavPlace.Wardrobe).Buttons)
                    {
                        targets.Add(box);
                    }

                    AssertTargets(targets, r.Safe, touch, at);
                }
            }
        }

        /// <summary>
        /// The page header (the owner's note of 2026-10-04: the Wardrobe's header "not on one line"): the back button, the
        /// banner and the Petals pill share one middle line, the back button's, on every phone; the banner with its ivy
        /// clusters (<see cref="PageHeader.BannerExtent"/>) touches neither the back button nor the Petals pill's box, nor
        /// their touch boxes; the banner's letters keep room for "Wardrobe"; and the Wardrobe and the Store page share it.
        /// </summary>
        [Test]
        public void ThePageHeader_PutsBackBannerAndPetalsOnOneLine_AndTheBannersLeavesTouchNeither()
        {
            foreach ((float w, float h, Insets insets) in Phones())
            {
                string at = w + "x" + h;
                Box safe = ScreenLayout.SafeArea(w, h, insets);
                PageHeader header = ScreenLayout.PageHeader(safe);
                float sw = safe.Width;
                Assert.That(header.Back.CenterY, Is.EqualTo(safe.Top + (safe.Height * PageHeader.TopShare) + (PageHeader.BackShare * sw / 2f)).Within(0.5f), at + ": the back button keeps its place");
                Assert.That(header.Banner.CenterY, Is.EqualTo(header.CenterY).Within(0.5f), at + ": the banner on the back button's line");
                Assert.That(header.Petals.CenterY, Is.EqualTo(header.CenterY).Within(0.5f), at + ": the Petals pill on the back button's line");
                Assert.That(header.Back.Width, Is.EqualTo(PageHeader.BackShare * sw).Within(0.5f), at);
                Assert.That(header.Banner.Height, Is.EqualTo(PageHeader.BannerShare * sw).Within(0.5f), at);
                Assert.That(header.BannerExtent.Height, Is.EqualTo(header.Banner.Height).Within(0.5f), at + ": asset decorations stay inside the banner");
                Assert.That(header.Petals.Width, Is.EqualTo(PageHeader.PetalsWidthShare * sw).Within(0.5f), at);
                Assert.That(header.Petals.Height, Is.EqualTo(PageHeader.PetalsHeightShare * sw).Within(0.5f), at);
                Assert.That(header.Petals.Right, Is.EqualTo(safe.Right - (0.02f * sw)).Within(0.5f), at);
                Assert.That(header.Row.Within(safe), Is.True, at + ": the header row inside the safe area");

                // The leaves (the plank's ivy clusters) clear the back button and the Petals pill's box, with their touch
                // boxes, by the gap.
                Box extent = header.BannerExtent;
                float touch = Touch(w, h);
                foreach ((string name, Box box) in new[] { ("Back", header.Back), ("Petals", header.Petals), ("Back touch", TouchBox(header.Back, touch)), ("Petals touch", TouchBox(header.Petals, touch)) })
                {
                    Assert.That(extent.Overlaps(box), Is.False, at + ": the banner's leaves " + extent + " overlap " + name + " " + box);
                }

                // The title in the middle of the screen (the owner's note of 2026-10-04): the banner centered on the safe
                // area, as wide as the Petals pill's side leaves it; the back button's side keeps more.
                Assert.That(header.Banner.CenterX, Is.EqualTo(safe.CenterX).Within(0.5f), at + ": the banner in the middle");
                Assert.That(header.Petals.Left - extent.Right, Is.EqualTo(PageHeader.GapShare * sw).Within(0.5f), at);
                Assert.That(extent.Left - header.Back.Right, Is.GreaterThanOrEqualTo((PageHeader.GapShare * sw) - 0.5f), at);

                // "Wardrobe" needs about 0.27 W at type.title; the room between the smaller ivy clusters (the plank less
                // 1.25 × 0.8 of its height) keeps it at 95% or more.
                Assert.That(NavigationSkin.SignRoom(header.Banner), Is.GreaterThanOrEqualTo(0.26f * sw), at + ": the title keeps its room");

                ReferenceWardrobeRegions wardrobe = ScreenLayout.ReferenceWardrobe(w, h, insets);
                ReferenceStoreRegions store = ScreenLayout.ReferenceStore(w, h, insets);
                Assert.That(wardrobe.Header, Is.EqualTo(header), at + ": the Wardrobe's header");
                Assert.That(store.Header, Is.EqualTo(header), at + ": the Store page's header");
                Assert.That(ScreenLayout.ReferenceLeaderboard(w, h, insets).Header, Is.EqualTo(header), at + ": the Leaderboard page's header");
                Assert.That(ScreenLayout.ReferenceCollection(w, h, insets).Header, Is.EqualTo(header), at + ": the Collection page's header");
                Assert.That(ScreenLayout.LockedPage(w, h, insets).Header, Is.EqualTo(header), at + ": a locked page's header");
                Assert.That(wardrobe.Hero.Top, Is.GreaterThanOrEqualTo(header.Row.Bottom - 0.5f), at + ": the hero under the header");
            }
        }

        /// <summary>
        /// The Store page (the owner's note of 2026-10-04: "a separate page, not a popup"): inside the safe area, the header
        /// row, the tabs, the offline line, the list and the footer in order; the panel from under the header to the
        /// screen's bottom; the Shop's rows inside the list, above the footer when they take more than a page, never
        /// overlapping, at least the touch minimum tall; the outfit cards inside the lighter panel, at least two rows of
        /// three; and every button reachable.
        /// </summary>
        [Test]
        public void TheStorePage_KeepsItsRegionsInOrder_AndEveryTargetReachable()
        {
            foreach ((float w, float h, Insets insets) in Phones())
            {
                foreach (bool cosmetics in new[] { false, true })
                {
                    foreach (bool status in new[] { false, true })
                    {
                        ReferenceStoreRegions r = ScreenLayout.ReferenceStore(w, h, insets, cosmetics, status);
                        string at = w + "x" + h + " cosmetics=" + cosmetics + " status=" + status;
                        AssertOrdered(r.Ordered, r.Safe, at);
                        Assert.That(r.Tabs.IsEmpty, Is.EqualTo(!cosmetics), at);
                        Assert.That(r.Status.IsEmpty, Is.EqualTo(!status), at);
                        Assert.That(r.Panel.Top, Is.GreaterThan(r.Header.Row.Bottom), at + ": the panel under the header");
                        Assert.That(r.Panel.Bottom, Is.EqualTo(h).Within(0.5f), at + ": the panel runs to the screen's bottom");
                        Assert.That(r.List.Within(r.Panel), Is.True, at);
                        Assert.That(r.NavTop, Is.EqualTo(ScreenLayout.BottomNavTop(w, h, insets)).Within(0.01f), at);
                        Assert.That(r.List.Bottom, Is.EqualTo(r.NavTop - (0.02f * r.W)).Within(0.5f), at + ": the list ends 0.02 W over the bottom menu");
                        Assert.That(r.Footer.Within(r.List), Is.True, at);
                        if (cosmetics)
                        {
                            Assert.That(r.Tabs.Within(r.Panel), Is.True, at);
                        }

                        float touch = Touch(w, h) * 0.95f;
                        foreach (int count in new[] { 1, 4, 7, 9, 12, 20 })
                        {
                            int perPage = r.RowsPerPage(count);
                            bool paged = count > perPage;
                            Assert.That(perPage, Is.InRange(1, count), at + " rows " + count);
                            Assert.That(r.RowHeight(count), Is.InRange((ReferenceStoreRegions.RowShare * r.W) - 0.5f, (ReferenceStoreRegions.RowMaxShare * r.W) + 0.5f), at + " rows " + count);
                            for (int i = 0; i < perPage; i++)
                            {
                                Box row = r.Row(i, count);
                                Assert.That(row.Within(r.List), Is.True, at + " rows " + count + ": row " + i + " " + row + " inside the list");
                                Assert.That(row.Height, Is.GreaterThanOrEqualTo(touch), at + ": a row is a full touch target");
                                if (paged)
                                {
                                    Assert.That(row.Bottom, Is.LessThanOrEqualTo(r.Footer.Top + 0.5f), at + " rows " + count + ": row " + i + " above the footer");
                                }

                                if (i > 0)
                                {
                                    Assert.That(row.Overlaps(r.Row(i - 1, count)), Is.False, at);
                                }
                            }
                        }

                        // The seven rows of the Shop (four boosters, three real-money rows) fit one page on every phone.
                        Assert.That(r.RowsPerPage(7), Is.EqualTo(7), at + ": the Shop's seven rows on one page");

                        Assert.That(r.FamilyTabs.Within(r.List), Is.True, at);
                        Assert.That(r.OutfitPanel.Top, Is.EqualTo(r.FamilyTabs.Bottom).Within(0.5f), at);
                        Assert.That(r.OutfitRows, Is.GreaterThanOrEqualTo(2), at + ": at least two rows of outfit cards");
                        Assert.That(r.OutfitsPerPage, Is.EqualTo(r.OutfitRows * ReferenceStoreRegions.OutfitColumns), at);
                        for (int i = 0; i < r.OutfitsPerPage; i++)
                        {
                            Box card = r.OutfitCard(i);
                            Assert.That(card.Within(r.OutfitGrid), Is.True, at + ": card " + i + " " + card + " inside the grid " + r.OutfitGrid);
                            Assert.That(card.Height, Is.LessThanOrEqualTo((card.Width * ReferenceStoreRegions.OutfitMaxAspect) + 0.5f), at);
                            for (int j = 0; j < i; j++)
                            {
                                Assert.That(card.Overlaps(r.OutfitCard(j)), Is.False, at + ": cards " + j + " and " + i);
                            }
                        }

                        Assert.That(r.OutfitGrid.Bottom, Is.LessThanOrEqualTo(r.Footer.Top + 0.5f), at + ": the cards above the footer");

                        // The Animations tab's cards (spec 005 FR-038): from the list's top, at least two rows of them a page,
                        // laid as the outfit cards, above the footer; since Blossom joined the bought styles (2026-10-11) the
                        // seventh card may turn to a second page, as the outfits do.
                        Assert.That(r.ClearingGrid.Top, Is.EqualTo(r.List.Top).Within(0.5f), at + ": the clearing cards from the list's top");
                        Assert.That(r.ClearingsPerPage, Is.GreaterThanOrEqualTo(2 * ReferenceStoreRegions.OutfitColumns), at + ": two rows of styles a page");
                        for (int i = 0; i < r.ClearingsPerPage; i++)
                        {
                            Box card = r.ClearingCard(i);
                            Assert.That(card.Within(r.ClearingGrid), Is.True, at + ": clearing card " + i + " " + card);
                            Assert.That(card.Bottom, Is.LessThanOrEqualTo(r.Footer.Top + 0.5f), at + ": clearing card " + i + " above the footer");
                            Assert.That(card.Width, Is.EqualTo(r.OutfitCard(0).Width).Within(0.5f), at + ": as wide as an outfit card");
                            for (int j = 0; j < i; j++)
                            {
                                Assert.That(card.Overlaps(r.ClearingCard(j)), Is.False, at + ": clearing cards " + j + " and " + i);
                            }
                        }

                        var targets = new List<Box>();
                        foreach ((string _, Box box) in r.Buttons)
                        {
                            targets.Add(TouchBox(box, touch));
                        }

                        BottomNavRegions nav = ScreenLayout.BottomNav(w, h, insets, BottomNav.Order, NavPlace.Shop);
                        foreach ((string _, Box box) in nav.Buttons)
                        {
                            targets.Add(box);
                            Assert.That(box.Overlaps(r.Row(r.RowsPerPage(7) - 1, 7)), Is.False, at + ": the last row clear of the menu's " + box);
                            Assert.That(box.Overlaps(r.OutfitCard(r.OutfitsPerPage - 1)), Is.False, at + ": the last outfit card clear of the menu's " + box);
                            Assert.That(box.Overlaps(r.ClearingCard(r.ClearingsPerPage - 1)), Is.False, at + ": the last clearing card clear of the menu's " + box);
                        }

                        AssertTargets(targets, r.Safe, touch, at);
                    }
                }
            }
        }

        /// <summary>
        /// The Leaderboard page (the owner's request of 2026-10-04: "All the menu's places must be a separate page. Not
        /// popups."; contracts/look.md §6.8): on every phone, the header row, the rows, the status line and Refresh in order
        /// inside the safe area; the page's frame the Store page's (its panel and area); everything above the bottom menu's
        /// top; at least <see cref="ReferenceLeaderboardRegions.MinLines"/> lines fitting, every shown line inside the rows'
        /// box, 0.11 W to 0.13 W tall, never overlapping the next, more lines than fit keeping the player's own row in view;
        /// each row's parts in order inside it; the empty line inside the rows; and every button reachable, clear of the
        /// menu's places.
        /// </summary>
        [Test]
        public void TheLeaderboardPage_KeepsItsRegionsInOrder_AndEveryTargetReachable()
        {
            foreach ((float w, float h, Insets insets) in Phones())
            {
                ReferenceLeaderboardRegions r = ScreenLayout.ReferenceLeaderboard(w, h, insets);
                LockedPageRegions frame = ScreenLayout.LockedPage(w, h, insets);
                string at = w + "x" + h;
                AssertOrdered(r.Ordered, r.Safe, at);
                Assert.That(r.Panel, Is.EqualTo(frame.Panel), at + ": the Store page's panel");
                Assert.That(r.Area, Is.EqualTo(frame.Notice), at + ": the Store page's list box");
                Assert.That(r.NavTop, Is.EqualTo(ScreenLayout.BottomNavTop(w, h, insets)).Within(0.01f), at);
                Assert.That(r.Rows.Within(r.Area) && r.Status.Within(r.Area) && r.Refresh.Within(r.Area), Is.True, at + ": the rows, the status and Refresh inside the area");
                Assert.That(r.Refresh.Bottom, Is.LessThanOrEqualTo(r.NavTop - (0.02f * r.W) + 0.5f), at + ": Refresh above the bottom menu");
                Assert.That(r.Refresh.CenterX, Is.EqualTo(r.Safe.CenterX).Within(0.5f), at + ": Refresh centered");
                Assert.That(r.Empty.Within(r.Rows), Is.True, at + ": the empty line inside the rows");
                Assert.That(r.LinesFitting, Is.GreaterThanOrEqualTo(ReferenceLeaderboardRegions.MinLines), at + ": eight lines fit");

                float touch = Touch(w, h) * 0.95f;
                foreach (int lines in new[] { 1, 3, 7, 8, 9, 12 })
                {
                    int shown = r.LinesShown(lines);
                    Assert.That(shown, Is.EqualTo(Math.Min(lines, r.LinesFitting)), at + " lines " + lines);
                    Assert.That(r.RowHeight(lines), Is.InRange((ReferenceLeaderboardRegions.RowShare * r.W) - 0.5f, (ReferenceLeaderboardRegions.RowMaxShare * r.W) + 0.5f), at + " lines " + lines);
                    for (int i = 0; i < shown; i++)
                    {
                        Box row = r.Row(i, lines);
                        Assert.That(row.Within(r.Rows), Is.True, at + " lines " + lines + ": row " + i + " " + row + " inside the rows " + r.Rows);
                        Assert.That(row.Height, Is.GreaterThanOrEqualTo((ReferenceLeaderboardRegions.RowShare * r.W) - 0.5f), at + ": a row at least 0.11 W tall");
                        if (i > 0)
                        {
                            Assert.That(row.Overlaps(r.Row(i - 1, lines)), Is.False, at);
                        }

                        LeaderboardRowParts parts = ReferenceLeaderboardRegions.Parts(row);
                        IReadOnlyList<(string Name, Box Box)> ordered = parts.Ordered;
                        for (int k = 0; k < ordered.Count; k++)
                        {
                            Assert.That(ordered[k].Box.Within(row), Is.True, at + ": the " + ordered[k].Name + " inside its row");
                            if (k > 0)
                            {
                                Assert.That(ordered[k].Box.Left, Is.GreaterThanOrEqualTo(ordered[k - 1].Box.Right - 0.5f), at + ": the " + ordered[k].Name + " after the " + ordered[k - 1].Name);
                            }
                        }

                        Assert.That(parts.Medal.Within(parts.Rank), Is.True, at + ": the medal in the rank's place");
                    }

                    // More lines than fit: a window that keeps the player's line (here the last) in view.
                    int first = ReferenceLeaderboardRegions.FirstLine(lines, shown, lines - 1);
                    Assert.That(first, Is.InRange(0, Math.Max(0, lines - shown)), at + " lines " + lines);
                    Assert.That(lines - 1, Is.InRange(first, first + shown - 1), at + " lines " + lines + ": the player's line shows");
                }

                Assert.That(ReferenceLeaderboardRegions.FirstLine(5, 8, 2), Is.EqualTo(0), "all lines fit: from the first");
                Assert.That(ReferenceLeaderboardRegions.FirstLine(12, 8, 6), Is.EqualTo(2), "the player's line near the window's middle");

                var targets = new List<Box>();
                foreach ((string _, Box box) in r.Buttons)
                {
                    targets.Add(TouchBox(box, touch));
                }

                foreach ((string _, Box box) in ScreenLayout.BottomNav(w, h, insets, BottomNav.Order, NavPlace.Leaderboard).Buttons)
                {
                    targets.Add(box);
                    Assert.That(box.Overlaps(r.Refresh), Is.False, at + ": Refresh clear of the menu's " + box);
                }

                AssertTargets(targets, r.Safe, touch, at);
            }
        }

        /// <summary>
        /// The Collection page (the owner's request of 2026-10-04; contracts/look.md §6.9): on every phone, the header row,
        /// the count, the grid and the footer in order inside the safe area; the page's frame the Store page's; three square
        /// frames to a row as large as fit (a little smaller when one more row then fits, the owner's choice of 2026-10-04),
        /// the footer right under a page's last row, at least two rows a page, every frame inside the grid and above the footer when
        /// the pictures take more than a page, never overlapping; the paging (all pictures on one page when they fit, else
        /// full pages); the detail's picture, name and level in order inside the area, the picture at most 0.8 W; and every
        /// button reachable, clear of the menu's places.
        /// </summary>
        [Test]
        public void TheCollectionPage_KeepsItsRegionsInOrder_AndEveryTargetReachable()
        {
            foreach ((float w, float h, Insets insets) in Phones())
            {
                ReferenceCollectionRegions r = ScreenLayout.ReferenceCollection(w, h, insets);
                LockedPageRegions frame = ScreenLayout.LockedPage(w, h, insets);
                string at = w + "x" + h;
                AssertOrdered(r.Ordered, r.Safe, at);
                AssertOrdered(r.DetailOrdered, r.Area, at + " detail");
                Assert.That(r.Panel, Is.EqualTo(frame.Panel), at + ": the Store page's panel");
                Assert.That(r.Area, Is.EqualTo(frame.Notice), at + ": the Store page's list box");
                Assert.That(r.NavTop, Is.EqualTo(ScreenLayout.BottomNavTop(w, h, insets)).Within(0.01f), at);
                Assert.That(r.Count.Within(r.Area) && r.Grid.Within(r.Area) && r.Footer.Within(r.Area), Is.True, at);
                Box storeFooter = ScreenLayout.ReferenceStore(w, h, insets, false, false).Footer;
                Assert.That(r.Footer.Left, Is.EqualTo(storeFooter.Left).Within(0.01f), at + ": the Store page's footer line");
                Assert.That(r.Footer.Right, Is.EqualTo(storeFooter.Right).Within(0.01f), at);
                Assert.That(r.Footer.Height, Is.EqualTo(storeFooter.Height).Within(0.01f), at);
                Assert.That(r.Footer.Bottom, Is.LessThanOrEqualTo(storeFooter.Bottom + 0.01f), at + ": never lower than the Store page's");

                // The frames: three to a row across the grid, square, as large as fit, or a little smaller for one more row.
                float gap = ReferenceCollectionRegions.CellGapShare * r.W;
                float full = (r.Grid.Width - (gap * (ReferenceCollectionRegions.Columns - 1))) / ReferenceCollectionRegions.Columns;
                Assert.That(r.CellSize, Is.LessThanOrEqualTo(full + 0.01f), at + ": the frames inside the grid's width");
                Assert.That(r.CellSize, Is.GreaterThanOrEqualTo((full * ReferenceCollectionRegions.MinSideShare) - 0.01f), at + ": a little smaller at most");
                Assert.That(r.Cell(0).Left - r.Grid.Left, Is.EqualTo(r.Grid.Right - r.Cell(ReferenceCollectionRegions.Columns - 1).Right).Within(0.5f), at + ": centered across the grid");
                Assert.That(r.RowsFitting(true), Is.GreaterThanOrEqualTo(2), at + ": at least two rows a page");
                Box lastRow = r.Cell((r.RowsFitting(true) * ReferenceCollectionRegions.Columns) - 1);
                Assert.That(r.Footer.Top, Is.EqualTo(lastRow.Bottom + gap).Within(0.5f), at + ": the page arrows right under a page's last row");
                Assert.That(r.RowsFitting(false), Is.GreaterThanOrEqualTo(r.RowsFitting(true)), at);
                foreach (int count in new[] { 0, 1, 6, 12, 15, 40, 87 })
                {
                    int perPage = r.PerPage(count);
                    int pages = r.Pages(count);
                    bool paged = pages > 1;
                    Assert.That(perPage % ReferenceCollectionRegions.Columns == 0 || !paged, Is.True, at + " count " + count + ": full rows a page");
                    Assert.That(pages, Is.EqualTo(Math.Max(1, (count + perPage - 1) / perPage)), at + " count " + count);
                    Assert.That(paged, Is.EqualTo(count > r.RowsFitting(false) * ReferenceCollectionRegions.Columns), at + " count " + count + ": pages only when they do not fit");
                    for (int slot = 0; slot < Math.Min(count, perPage); slot++)
                    {
                        Box cell = r.Cell(slot);
                        Assert.That(cell.Width, Is.EqualTo(cell.Height).Within(0.01f), at + ": square");
                        Assert.That(cell.Within(r.Grid), Is.True, at + " count " + count + ": frame " + slot + " " + cell + " inside the grid " + r.Grid);
                        Assert.That(cell.Bottom, Is.LessThanOrEqualTo(r.NavTop), at + ": frame " + slot + " above the bottom menu");
                        if (paged)
                        {
                            Assert.That(cell.Bottom, Is.LessThanOrEqualTo(r.Footer.Top + 0.5f), at + " count " + count + ": frame " + slot + " above the footer");
                        }

                        for (int j = 0; j < slot; j++)
                        {
                            Assert.That(cell.Overlaps(r.Cell(j)), Is.False, at + ": frames " + j + " and " + slot);
                        }
                    }
                }

                // The detail: the picture square and large, its name and level under it, centered.
                Assert.That(r.Picture.Width, Is.EqualTo(r.Picture.Height).Within(0.01f), at);
                Assert.That(r.Picture.Width, Is.LessThanOrEqualTo((ReferenceCollectionRegions.PictureShare * r.W) + 0.5f), at);
                Assert.That(r.Picture.Width, Is.GreaterThan(0.6f * r.W), at + ": the picture large");
                Assert.That(r.Picture.CenterX, Is.EqualTo(r.Area.CenterX).Within(0.5f), at);
                Assert.That(r.Picture.Top - r.Area.Top, Is.EqualTo(r.Area.Bottom - r.Level.Bottom).Within(0.5f), at + ": the detail centered");

                float touch = Touch(w, h) * 0.95f;
                var targets = new List<Box>();
                foreach ((string _, Box box) in r.Buttons)
                {
                    targets.Add(TouchBox(box, touch));
                }

                foreach ((string _, Box box) in ScreenLayout.BottomNav(w, h, insets, BottomNav.Order, NavPlace.Album).Buttons)
                {
                    targets.Add(box);
                    Assert.That(box.Overlaps(r.Cell((r.RowsFitting(false) * ReferenceCollectionRegions.Columns) - 1)), Is.False, at + ": the last frame clear of the menu's " + box);
                }

                AssertTargets(targets, r.Safe, touch, at);
            }
        }

        /// <summary>
        /// The tray's pods: each column's shown pods inside the pod row, one under the other without overlapping, the
        /// exposed one at least as tall as the others, every pod's place at least <see cref="PodChip.MinAspect"/> times as
        /// wide as tall (its frame then has its whole width).
        /// </summary>
        private static void AssertGrid(ReferenceGameplayRegions r, string at)
        {
            for (int s = 0; s < r.Columns.Count; s++)
            {
                for (int d = 0; d < r.PodRows; d++)
                {
                    Box pod = r.Pod(s, d);
                    Assert.That(pod.Within(r.PodRow.Inset(-0.5f)), Is.True, at + ": pod " + s + "/" + d + " inside the pod row");
                    Assert.That(pod.Width, Is.GreaterThanOrEqualTo((pod.Height * PodChip.MinAspect) - 0.5f), at + ": pod " + s + "/" + d + " wide enough for its frame");
                    if (d > 0)
                    {
                        float overlap = r.Pod(s, d - 1).Bottom - pod.Top;
                        Assert.That(overlap, Is.GreaterThan(0), at + ": the pods overlap");
                        Assert.That(overlap, Is.EqualTo(pod.Height * 0.50f).Within(0.01f), at + ": exactly half the next pod remains visible");
                        Assert.That(r.Chip(s, d).Icon.Top, Is.GreaterThanOrEqualTo(r.Pod(s, d - 1).Bottom), at + ": the smaller icon is not covered");
                        Assert.That(r.Chip(s, d).Count.Top, Is.GreaterThan(r.Pod(s, d - 1).Bottom), at + ": counts stay visible below the overlap");
                        Assert.That(r.Pod(s, 0).Height, Is.GreaterThanOrEqualTo(pod.Height - 0.01f), at);
                    }
                }
            }
        }

        private static void AssertRow(IReadOnlyList<Box> cells, Box row, string at)
        {
            for (int i = 0; i < cells.Count; i++)
            {
                Assert.That(cells[i].Within(row), Is.True, at + ": cell " + i + " " + cells[i] + " leaves its row " + row);
                if (i > 0)
                {
                    Assert.That(cells[i].Left, Is.GreaterThanOrEqualTo(cells[i - 1].Right), at + ": cells " + (i - 1) + " and " + i + " overlap");
                    Assert.That(cells[i].Width, Is.EqualTo(cells[0].Width).Within(0.01f), at);
                }
            }

            if (cells.Count > 0)
            {
                Assert.That(cells[0].Left - row.Left, Is.EqualTo(row.Right - cells[cells.Count - 1].Right).Within(0.5f), at + ": centered");
            }
        }

        private static void AssertTargets(IReadOnlyList<Box> targets, Box safe, float min, string at)
        {
            for (int i = 0; i < targets.Count; i++)
            {
                Assert.That(Math.Min(targets[i].Width, targets[i].Height), Is.GreaterThanOrEqualTo(min - 0.5f), at + ": target " + targets[i] + " is too small");
                Assert.That(targets[i].Within(safe), Is.True, at + ": target " + targets[i] + " leaves the safe area " + safe);
                for (int j = 0; j < i; j++)
                {
                    Assert.That(targets[i].Overlaps(targets[j]), Is.False, at + ": targets " + targets[j] + " and " + targets[i] + " overlap");
                }
            }
        }

        private static void AssertOrdered(IReadOnlyList<(string Name, Box Box)> regions, Box within, string at)
        {
            (string Name, Box Box)? previous = null;
            foreach ((string name, Box box) in regions)
            {
                if (box.IsEmpty)
                {
                    continue;
                }

                Assert.That(box.Within(within), Is.True, at + ": " + name + " " + box + " leaves " + within);
                if (previous.HasValue)
                {
                    Assert.That(box.Overlaps(previous.Value.Box), Is.False, at + ": " + name + " " + box + " overlaps " + previous.Value.Name + " " + previous.Value.Box);
                    Assert.That(box.Top, Is.GreaterThanOrEqualTo(previous.Value.Box.Bottom - 0.5f), at + ": " + name + " is above " + previous.Value.Name);
                }

                previous = (name, box);
            }
        }
    }
}
