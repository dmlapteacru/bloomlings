using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Simulation;
using Bloomlings.Core.Variants;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Draws a round level (spec 006 T049, contracts/presentation.md) in the game's look, from <see cref="RoundAnimator"/>
    /// and <see cref="RoundBoardLayout"/>; it holds no rules.
    /// <list type="bullet">
    /// <item><description>The board (the owner's board of 2026-10-28): one fixed box on every level, its stone frame the
    /// same thickness whatever the picture, the entry arch in the frame; inside it one solid neutral surface (no grid, no
    /// grass); water on the stream (carried on to the frame), a stone wall where the level's overlay laid one, the built
    /// bridge's plank turned to its crossing (a buildable site glows toward its near bank and takes the tap), the cubes in
    /// the round palette without icons or symbols at the largest size the picture fits the
    /// surface with, and nothing where a cube was eaten; the clearing style's walkers follow their couriers on the live
    /// timeline, the family hero tinted in the material's colour (FR-042, FR-048), scaled with the cubes.</description></item>
    /// <item><description>The tray (FR-064, the owner's pods of 2026-10-28): the places' cream plates with the material's
    /// cube and the count, the columns of pods as soft cubes with no frame (exactly three rows, one after another with a
    /// small gap, no "+N"; the rows under the top one only a little lighter), a hidden pod's "?" cube until it reveals and
    /// its glow then (FR-045), and the link tubes on the cubes' front faces, under the pods, in the columns and in the
    /// places (FR-043).</description></item>
    /// <item><description>The HUD (top bar, tray, boosters) fades away under Auto, leaving the board (FR-044).</description></item>
    /// </list>
    /// </summary>
    public static class RoundPainter
    {
        /// <summary>The cached layout of one screen size (the board's layout allocates its cell tables).</summary>
        public sealed class LayoutCache
        {
            public (float W, float H, Insets Insets, int Places, bool Boosters, bool Badge) Key;
            public ReferenceGameplayRegions Regions = null!;
            public RoundBoardLayout Board = null!;
            public bool[] Held = Array.Empty<bool>();
            public readonly List<int> HeldCells = new List<int>();
            public readonly Dictionary<int, List<(float X, float Y)>> Points = new Dictionary<int, List<(float X, float Y)>>();
            public readonly List<int> Gone = new List<int>();
            public readonly List<(int Pod, int Column, int Depth, Box Layout, Box Drawn, float Fade)> Pods = new List<(int, int, int, Box, Box, float)>();

            // Latch + key (17 §8): a column's queue items and the latch blocks to draw this frame.
            public readonly List<RoundQueueItem> Items = new List<RoundQueueItem>();
            public readonly List<(int Latch, int Column, bool Holds, int Row, Box Drawn)> Latches = new List<(int, int, bool, int, Box)>();

            /// <summary>The pods a closed latch hides this frame (its hero stands in their place, FR-068).</summary>
            public readonly HashSet<int> Locked = new HashSet<int>();

            /// <summary>Each shown latch's padlock box this frame (the opening key flies to its keyhole).</summary>
            public readonly Dictionary<int, Box> LatchLocks = new Dictionary<int, Box>();
            public Box?[] FrameOf = Array.Empty<Box?>();

            /// <summary>The linked pairs whose partner waits deeper than the rows show, this frame (RoundAnimator.LinkMarks): their straight tubes.</summary>
            public readonly List<RoundLinkMark> Marks = new List<RoundLinkMark>();
            public readonly bool[] Reachable = new bool[RoundMaterial.Codes.Length];

            /// <summary>The water channel's look on this board (17 §8, FR-069), or null.</summary>
            public ChannelLook? Channel;

            /// <summary>The wooden shutters' looks on this board (17 §8, FR-070).</summary>
            public List<ShutterLook> Shutters = new List<ShutterLook>();

            /// <summary>Bloom's closed buds' looks on this board (17 §8, FR-072), and the opening frame each showed last (-1: none).</summary>
            public List<BudLook> Buds = new List<BudLook>();

            public int[] BudFrames = Array.Empty<int>();

            /// <summary>Bloom's seeds' looks in this tray (17 §8 «Bloom Семечко», FR-074).</summary>
            public List<SeedLook> Seeds = new List<SeedLook>();

            /// <summary>Drop's wells' looks on this board (17 §8, FR-073), and this frame's Bloomlings jumping into one.</summary>
            public List<WellLook> Wells = new List<WellLook>();

            public readonly List<WellJumper> Jumpers = new List<WellJumper>();

            /// <summary>This frame's counted cubes flying to a bud's counter.</summary>
            public readonly List<(Box From, float Since, Rgba Color)> BudSparks = new List<(Box, float, Rgba)>();
        }

        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<RoundLevelScreen, LayoutCache> Caches =
            new System.Runtime.CompilerServices.ConditionalWeakTable<RoundLevelScreen, LayoutCache>();

        /// <summary>
        /// Look mocks only (the preview's review stills, never set by the game): drawn on the board after the stream's banks,
        /// under the cubes. Null in both APKs, so the game draws nothing more.
        /// </summary>
        public static Action<IPainter, RoundLevelScreen, RoundBoardLayout>? MockUnderCubes { get; set; }

        /// <summary>Look mocks only: drawn on the board over the cubes, keys and bridges, under the entry arches and the walkers. Null in the game.</summary>
        public static Action<IPainter, RoundLevelScreen, RoundBoardLayout>? MockOverCubes { get; set; }

        /// <summary>
        /// Look mocks only: draws pod place <c>k</c> (its plate box) instead of the game when it returns true. Null in the game.
        /// </summary>
        public static Func<IPainter, RoundLevelScreen, int, Box, bool>? MockPlace { get; set; }

        /// <summary>Look mocks only: the shutters' lids and tags are not drawn (a mock draws its own patch over them). False in the game.</summary>
        public static bool MockHideShutters { get; set; }

        /// <summary>Look mocks only: drawn over the pod places (their plate boxes), under the columns. Null in the game.</summary>
        public static Action<IPainter, RoundLevelScreen, IReadOnlyList<Box>>? MockOverPlaces { get; set; }


        /// <summary>The variant a round material's family is drawn with by hosts that know only variants.</summary>
        public static VariantId FamilyVariant(int material) => RoundLook.WalkerVariant(RoundMaterial.All[material].Family);

        /// <summary>This frame's regions and board layout for <paramref name="s"/> (cached by screen size and tray).</summary>
        public static LayoutCache Layout(IPainter p, RoundLevelScreen s, bool hasBoosters, bool hasBadge)
        {
            LayoutCache cache = Caches.GetValue(s, _ => new LayoutCache());
            var key = (p.Width, p.Height, p.Insets, s.Animator.RowPlaces, hasBoosters, hasBadge);
            if (cache.Regions == null || !cache.Key.Equals(key))
            {
                ReferenceGameplayRegions r = ScreenLayout.RoundGameplay(p.Width, p.Height, p.Insets, Math.Max(1, s.Round.Tray.Count), s.Animator.RowPlaces, hasBoosters, hasBadge);
                RoundBoardLayout board = RoundBoardLayout.In(r, s.Round);
                cache.Key = key;
                cache.Regions = ScreenLayout.AlignRound(r, board.Outer);
                cache.Board = board;
                cache.Held = new bool[s.Round.CellCount];
                cache.HeldCells.Clear();
                cache.Points.Clear();
                cache.FrameOf = new Box?[s.Round.Pods.Count];
                cache.Channel = ChannelLook.For(board, s.Round.Channel);
                cache.Shutters = ShutterLook.For(board, s.Round, ShutterLook.TagMin(p.Width));
                cache.Buds = BudLook.For(board, s.Round);
                cache.BudFrames = new int[cache.Buds.Count];
                cache.Wells = WellLook.For(board, s.Round);
                cache.Seeds = SeedLook.For(cache.Regions, s.Round);
                Array.Fill(cache.BudFrames, -1);
            }

            return cache;
        }

        public static bool HasBoosters(RoundLevelScreen s)
        {
            foreach ((BoosterKind kind, Recovery _, string _) in LevelScreen.Boosters)
            {
                if (s.Meta.Economy.IsUnlocked(kind))
                {
                    return true;
                }
            }

            return false;
        }

        public static (string Text, Rgba Color, string Slot)? Badge(RoundLevelScreen s)
        {
            (string Text, Rgba Color, string Slot)? badge = Visuals.DifficultyBadge(s.Difficulty);
            if (badge.HasValue && !s.Meta.Progression.IsUnlocked(s.Difficulty == DifficultyClass.Hard ? "profile.hard" : "profile.super_hard"))
            {
                return null;
            }

            return badge;
        }

        /// <summary>The plaque's colour: the class once its badge would show (the owner, 2026-12-13: the plaque is recoloured
        /// instead of the HARD / SUPER HARD label).</summary>
        public static LevelTone Tone(DifficultyClass difficulty, bool shown) => !shown ? LevelTone.Normal : difficulty == DifficultyClass.SuperHard ? LevelTone.SuperHard : difficulty == DifficultyClass.Hard ? LevelTone.Hard : LevelTone.Normal;

        public static void Draw(IPainter p, RoundLevelScreen s)
        {
            if (s.Guide != null && (s.Won || s.Blocked))
            {
                s.SkipGuide();
            }

            if (DrawEndScreen(p, s))
            {
                return;
            }

            bool boosters = HasBoosters(s);
            (string Text, Rgba Color, string Slot)? badge = Badge(s);
            LayoutCache cache = Layout(p, s, boosters, false);
            ReferenceGameplayRegions r = cache.Regions;
            RoundBoardLayout board = cache.Board;
            DesignApp.DrawBackdrop(p, BackdropScene.Gameplay, s.Level);

            float hud = s.HudAlpha;
            Action openPause = () => s.App.OpenOverlay(Overlay.Pause);
            if (hud > 0.001f)
            {
                // The top bar (spec 005 §6.1): Pause, the level's sign, the speed pill; gone under Auto (FR-044).
                p.PushAlpha(hud);
                bool live = hud >= 1f;
                if (s.Browse is RoundBrowse browse)
                {
                    BrowseBar(p, s, r, browse, live);
                }
                else
                {
                    Kit.RoundButton(p, r.Pause.CenterX, r.Pause.CenterY, r.Pause.Height, "ui.pause", live ? openPause : null);
                    p.Mark("ui.pause");
                    Kit.LevelPill(p, r.Sign, PlaytestText.F("common.level", NumberText.Group(s.Level)), Tone(s.Difficulty, badge.HasValue));
                    Kit.SpeedPill(p, r.Speed, s.Meta.Save.Settings.Speed2x, live ? s.ToggleSpeed : (Action?)null);
                }


                p.PopAlpha();
            }

            Board(p, s, cache);

            if (hud > 0.001f)
            {
                p.PushAlpha(hud);
                Kit.Seeds(p, cache.Seeds, s.Animator, r.Slots, SeedLayer.Behind);
                LevelScreen.TrayPanel(p, r);
                Places(p, s, cache);
                RepairOver(p, s, cache);
                MockOverPlaces?.Invoke(p, s, cache.Regions.Slots);
                if (boosters)
                {
                    BoosterBar(p, s, r.Boosters);
                }

                Columns(p, s, cache);
                Flights(p, s, cache);
                KeyFlights(p, s, cache);
                Seeds(p, s, cache);
                p.PopAlpha();
            }

            // The clearing style's items over the tray (fireflies, bubbles and sparkles flying to the places).
            ClearPainter.DrawItems(p, s.Fx.Items, FxLayer.Over, board.Grid.Left, board.Grid.Top, board.Cell, cubes: board.Look);

            string? toast = s.ToastText;
            if (toast != null)
            {
                Kit.Toast(p, board.Outer, toast);
            }

            if (s.Guide != null && s.Intro == null)
            {
                GuidePainter.Draw(p, s, board, r);
            }

            if (s.Won && s.EndShownAt < 0f && WinLooks.Minimal)
            {
                // The rules are won, the board still clears: the finale's hero is asked for ahead.
                HomeTeamScreen.WarmWin(p, s.App, s.Level);
            }

            if (s.Play.Settled && (s.Won || (s.Blocked && !s.JamHidden)) && s.Intro == null)
            {
                if (s.EndShownAt < 0f)
                {
                    s.EndShownAt = s.UiNow;
                }

                float since = s.UiNow - s.EndShownAt;
                if (s.Won && s.ShowingMilestone)
                {
                    EndCards.Milestone(p, s, since);
                }
                else if (s.Won)
                {
                    EndCards.Win(p, s, since);
                }
                else if (s.App.Overlays.Count == 0)
                {
                    EndCards.Jam(p, s, since);
                }

                if (s.Won && !WinLooks.Minimal)
                {
                    p.Hit(Kit.Touch(p, r.Pause), openPause);
                }
            }

            if (s.Intro != null)
            {
                Intro(p, s, s.UiNow - s.IntroOpenedAt);
            }
        }

        /// <summary>
        /// The top bar of an event bubble's level (the owner, 2026-12-09): back to Home in Pause's place (a life lost in the round's middle, as by
        /// the system's back), ‹ and › round the
        /// set's sign ("Summer Fest 3 / 20"), a narrower sign so both fit between back and the speed pill. The speed pill is
        /// there as on a main level (the owner, 2026-12-18: an event level ran at ×2 with no button, the saved speed-up being
        /// on from the main run).
        /// </summary>
        private static void BrowseBar(IPainter p, RoundLevelScreen s, ReferenceGameplayRegions r, RoundBrowse browse, bool live)
        {
            if (browse.Page is IEventPage page)
            {
                // A level of an event's page: back to it, its place there on the sign, no browsing.
                Kit.RoundButton(p, r.Pause.CenterX, r.Pause.CenterY, r.Pause.Height, "ui.back", live ? s.App.LeaveRound : null);
                Kit.LevelPill(p, r.Sign, page.Sign(browse.Index));
                Kit.SpeedPill(p, r.Speed, s.Meta.Save.Settings.Speed2x, live ? s.ToggleSpeed : (Action?)null);
                return;
            }

            Kit.RoundButton(p, r.Pause.CenterX, r.Pause.CenterY, r.Pause.Height, "ui.back", live ? s.App.LeaveRound : null);
            float w = r.Sign.Width / 0.42f;
            float size = 0.105f * w, gap = 0.012f * w;
            float centre = (r.Pause.Right + r.Speed.Left) / 2f;
            float signWidth = r.Speed.Left - r.Pause.Right - (2f * size) - (4f * gap);
            Box sign = Box.FromCenter(centre, r.Sign.CenterY, signWidth, r.Sign.Height);
            Kit.LevelPill(p, sign, PlaytestText.F("event.level", PlaytestText.T(browse.Pack.TitleKey), browse.Index, browse.Count));
            float arrow = (signWidth / 2f) + gap + (size / 2f);
            Kit.ArrowButton(p, centre - arrow, r.Sign.CenterY, size, false, live && browse.Index > 1 ? () => s.App.OpenEvent(browse.Pack, browse.Index - 1) : null);
            Kit.ArrowButton(p, centre + arrow, r.Sign.CenterY, size, true, live && browse.Index < browse.Count ? () => s.App.OpenEvent(browse.Pack, browse.Index + 1) : null);
            Kit.SpeedPill(p, r.Speed, s.Meta.Save.Settings.Speed2x, live ? s.ToggleSpeed : (Action?)null);
        }

        /// <summary>The full-screen win and milestone, once the win has faded in over the level (as <see cref="LevelScreen"/>).</summary>
        private static bool DrawEndScreen(IPainter p, RoundLevelScreen s)
        {
            if (!s.Won || !s.Play.Settled || s.EndShownAt < 0f || (!s.ShowingMilestone && s.UiNow - s.EndShownAt < WinLooks.FadeSeconds))
            {
                return false;
            }

            float since = s.UiNow - s.EndShownAt;
            if (s.ShowingMilestone)
            {
                EndCards.Milestone(p, s, since);
            }
            else
            {
                EndCards.Win(p, s, since);
            }

            return true;
        }

        // ---- The board ----

        /// <summary>
        /// The board (FR-040 to FR-042, the owner's board of 2026-10-28): the fixed stone frame and the neutral surface, the
        /// strips carried on to the frame, each strip cell as water or stone and each standing cube (an eaten one leaves the
        /// surface bare), the bridge and its sites, the entry arches, then the clearing style's walkers over the cubes.
        /// </summary>
        public static void Board(IPainter p, RoundLevelScreen s, LayoutCache cache)
        {
            RoundBoardLayout board = cache.Board;
            RoundAnimator a = s.Animator;
            Kit.RoundBoardFrame(p, board);
            foreach (RoundStripPiece piece in board.StripPieces)
            {
                if (board.IsStone(piece.Cell))
                {
                    Kit.Wall(p, piece.Box, piece.X, piece.Y);
                }
                else
                {
                    Kit.Water(p, piece.Box, piece.X);
                }
            }

            BuildFx(s, cache);
            bool[] held = cache.Held;
            long now = s.Play.ClockUs;
            bool bursting = s.Targeting == Recovery.BloomBurst;
            int w = board.Width;
            for (int y = 1; y < board.Height - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    int cell = (y * w) + x;
                    Box full = board.CellBox(cell);
                    switch (board.KindOf(cell))
                    {
                        case RoundCellKind.Stream:
                            Kit.Water(p, board.GroundBox(cell), x);
                            break;
                        case RoundCellKind.Wall:
                            Kit.Wall(p, board.GroundBox(cell), x, y);
                            break;
                        case RoundCellKind.BridgeSite:
                            if (board.IsStone(cell))
                            {
                                Kit.Wall(p, board.GroundBox(cell), x, y);
                            }
                            else
                            {
                                Kit.Water(p, board.GroundBox(cell), x);
                            }

                            break;
                        default:
                            // The walkway ring, the picture's background and the cubes' cells: the surface shows through.
                            break;
                    }
                }
            }

            // The stone banks along the water, under the cubes (the owner, 2026-10-31).
            Kit.Banks(p, board);
            MockUnderCubes?.Invoke(p, s, board);

            // The cubes, the far (top) row first: each nearer cube hides the front face of the one behind it, so a front shows
            // only on the picture's bottom edge, at its steps and where a cube was eaten (the owner's oblique cubes, FR-064).
            for (int y = board.Height - 2; y >= 1; y--)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    int cell = (y * w) + x;
                    if (board.KindOf(cell) != RoundCellKind.Material)
                    {
                        continue;
                    }

                    int m = a.MaterialAt(cell);
                    if (m >= 0 && !held[cell] && !a.UnderClosedBud(cell))
                    {
                        // Its side face where the neighbour on the side it faces is empty (constitution 1.2.0 VII).
                        int beside = board.SideNeighbour(cell);
                        bool veiled = a.Veiled(cell);
                        if (beside >= 0 && (board.KindOf(beside) != RoundCellKind.Material || a.MaterialAt(beside) < 0 || held[beside]))
                        {
                            if (veiled)
                            {
                                Kit.HiddenSideFace(p, board.SideBox(cell), board.SideStepOf(cell) < 0, board.SideTopShare);
                            }
                            else
                            {
                                Kit.SideFace(p, board.SideBox(cell), RoundMaterial.All[m], board.SideStepOf(cell) < 0, board.SideTopShare);
                            }
                        }

                        if (veiled)
                        {
                            // A hidden cell (17 §8 «Скрытые клетки»): the neutral "?" cube until its cellReveal plays.
                            Kit.HiddenCube(p, board.CubeBox(cell), board.Look);
                        }
                        else
                        {
                            float since = a.CellRevealSince(cell);
                            if (since >= 0f)
                            {
                                // Its reveal: the material's cube pops in, the "?" fading over it.
                                Box cube = board.CubeBox(cell);
                                float scale = RoundLook.CellRevealScale(since);
                                p.PushTransform(0f, 0f, scale, cube.CenterX, cube.CenterY);
                                Kit.BoardCube(p, cube, RoundMaterial.All[m], board.Look);
                                float veil = RoundLook.CellRevealVeil(since);
                                if (veil > 0f)
                                {
                                    p.PushAlpha(veil);
                                    Kit.HiddenCube(p, cube, board.Look);
                                    p.PopAlpha();
                                }

                                p.PopTransform();
                            }
                            else
                            {
                                Kit.BoardCube(p, board.CubeBox(cell), RoundMaterial.All[m], board.Look);
                            }
                        }
                    }
                    else if (m < 0 && a.Burst(cell))
                    {
                        // An eaten cube leaves the neutral surface bare: no imprint (the owner, 2026-10-28).
                        BurstPuff(p, board, cell, a.BurstVeiled(cell) ? -2 : a.OriginalMaterial(cell), now - a.ClearedAt(cell));
                    }
                }

                // A shutter's crate lid after the cubes of its bottom row, so the nearer rows stand in front of its edge (FR-070).
                foreach (ShutterLook lid in cache.Shutters)
                {
                    if (lid.BottomRow == y && !MockHideShutters && a.ShutterShown(lid.Index))
                    {
                        Kit.ShutterLid(p, lid, ShutterLook.OpenShare(a.ShutterOpenSince(lid.Index)));
                    }
                }
            }

            if (bursting)
            {
                // Bloom Burst's targets glow on their tops, over every cube.
                float pulse = 0.5f + (0.5f * (float)Math.Sin(p.Now * 6f));
                for (int cell = 0; cell < board.Width * board.Height; cell++)
                {
                    int m = board.KindOf(cell) == RoundCellKind.Material && !a.Veiled(cell) && !a.UnderClosedBud(cell) ? a.MaterialAt(cell) : -1;
                    if (m >= 0 && !held[cell] && RoundBoosters.CanBloomBurst(s.Play.Timeline, RoundMaterial.All[m].Code) == RoundRefusal.None)
                    {
                        p.Mark("fx.burst");
                        p.StrokeRound(board.CellBox(cell).Inset(board.Cell * 0.06f), board.Cell * 0.16f, Math.Max(1f, board.Cell * 0.08f), C.GardenGlow.WithAlpha(0.5f + (0.5f * pulse)));
                    }
                }
            }

            // The keys (17 §8, FR-068; the owner's look of 2026-11-02): each closed latch's big key in its held pod's colour
            // standing upright over its empty cell, hovering over its soft shadow, bobbing and turning, over the cubes round it.
            // An opening latch's key flies to its padlock over the tray (KeyFlights).
            for (int latch = 0; latch < a.LatchCount; latch++)
            {
                if (a.LatchClosed(latch))
                {
                    Kit.WaitingKey(p, board.CellBox(a.Level.Latches[latch].Key), board.Surface, RoundLook.KeyMetal(a.KeyMaterial(latch)), a.LatchPips(latch), KeySeconds(s.ShowSeconds, latch));
                }
            }

            // The bridges over the cubes (17 §8 as amended on 2026-10-31): the built one; a site that can be built, whole,
            // breathing and ringed in the glow, taking the tap (FR-009); a site shown from the start (RoundBridgeSite.Shown)
            // faint until its approach opens; a site not shown stays unseen until then.
            List<int> buildable = s.BuildableBridges();
            foreach (RoundBridgeSite site in board.Bridges)
            {
                if (a.Bridge == site.Index)
                {
                    Kit.BridgePlank(p, site);
                }
                else if (a.Bridge < 0 && buildable.Contains(site.Index))
                {
                    p.Mark(RoundBoardLayout.BridgeSlot);
                    float pulse = RoundBoardLayout.BridgePulse(p.Now);
                    Box ring = board.BridgeOutline(site, pulse);
                    p.StrokeRound(ring, Math.Min(ring.Width, ring.Height) * 0.3f, Math.Max(2f, board.Cell * RoundBoardLayout.BridgeRingStroke), C.GardenGlow.WithAlpha(RoundBoardLayout.BridgeRingAlpha(pulse)));
                    Kit.BridgePlank(p, site, 1f + (RoundBoardLayout.BridgeBreath * pulse));
                    int choice = site.Index;
                    if (s.HudAlpha >= 1f)
                    {
                        p.Hit(board.Inside(Kit.Touch(p, board.BridgeOutline(site, 1f))), () => s.BuildBridge(choice));
                    }
                }
                else if (a.Bridge < 0 && site.Shown)
                {
                    p.PushAlpha(RoundBoardLayout.ShownBridgeAlpha);
                    Kit.BridgePlank(p, site);
                    p.PopAlpha();
                }
            }

            // The water channel over the cubes (17 §8, FR-069; the owner's look A of 2026-11-05): dotted routes, the spring and the
            // exits; once the spring is reached both exits call and take the tap (the game keeps running); the chosen route's
            // stream, and the walkers riding it in their bubbles.
            float shown = a.Now / 1_000_000f;
            ChannelLook? channel = cache.Channel;
            if (channel != null)
            {
                ChannelPose pose = ChannelLook.Pose(a);
                Kit.Channel(p, channel, pose, shown);
                Kit.ChannelRiders(p, channel, a.ShownWalkers, a.Now);
                if (pose.Calling && s.HudAlpha >= 1f)
                {
                    float min = p.U(DesignTokens.Size.TouchMin);
                    foreach (int exit in s.ChannelChoices())
                    {
                        int choice = exit;
                        p.Hit(channel.Touch(exit, min), () => s.ChooseExit(choice));
                    }
                }
            }

            // The shutters' tags, sparks and opening bits over the cubes and the lids (FR-070; the owner's look B).
            foreach (ShutterLook lid in cache.Shutters)
            {
                if (!MockHideShutters && a.ShutterShown(lid.Index))
                {
                    long counted = a.ShutterCountedAt(lid.Index);
                    float sinceCount = counted == RoundAnimator.Before ? -1f : (a.Now - counted) / 1_000_000f;
                    Kit.ShutterOver(p, lid, board, a, a.ShutterLeft(lid.Index), sinceCount, ShutterLook.OpenShare(a.ShutterOpenSince(lid.Index)), shown);
                }
            }

            Buds(p, s, cache);

            // Drop's wells (17 §8, FR-073; the owner's look B1 of 2026-12-27), with the Bloomlings jumping into them.
            foreach (WellLook well in cache.Wells)
            {
                if (a.WellShown(well.Index))
                {
                    well.Jumpers(a, board, cache.Jumpers);
                    Kit.Well(p, well, a, WellLook.IdleSeconds(s.ShowSeconds, well.Index), cache.Jumpers);
                }
            }

            MockOverCubes?.Invoke(p, s, board);
            foreach (RoundGate gate in board.Gates)
            {
                Kit.EntryArch(p, gate.Arch);
            }

            ClearPainter.DrawItems(p, s.Fx.Items, FxLayer.Board, board.Grid.Left, board.Grid.Top, board.Cell, cubes: board.Look);

            if (bursting)
            {
                // Bloom Burst's target: the cube under the finger picks the material (cells are smaller than a touch target).
                p.Hit(board.Grid, () =>
                {
                    (float tx, float ty) = p.TapPoint;
                    int cell = board.CellAt(tx, ty);
                    if (cell >= 0)
                    {
                        s.BurstCell(cell);
                    }
                });
            }
        }

        /// <summary>
        /// Bloom's closed buds over the cubes (17 §8, FR-072; the owner's look A of 2026-12-24): closed, the leaf cushion, the bud
        /// and the counter with the work of any material still to do, every counted cube flying to it as a spark of its colour;
        /// near its count the opening's frames are made ahead; at its <c>budOpen</c> Bloom hops in and it opens as a lotus.
        /// </summary>
        private static void Buds(IPainter p, RoundLevelScreen s, LayoutCache cache)
        {
            RoundAnimator a = s.Animator;
            List<BudLook> buds = cache.Buds;
            if (buds.Count == 0)
            {
                return;
            }

            RoundBoardLayout board = cache.Board;
            List<(Box From, float Since, Rgba Color)> sparks = cache.BudSparks;
            BudLook.Sparks(a, board, sparks);
            float sinceCount = BudLook.SinceCount(a);
            foreach (BudLook look in buds)
            {
                int i = look.Index;
                if (a.BudClosed(i))
                {
                    cache.BudFrames[i] = -1;
                    int left = a.BudLeft(i);
                    Kit.BudClosed(p, look, left, sinceCount, BudLook.IdleSeconds(s.ShowSeconds, i), sparks);
                    Kit.WarmBudCubes(p, look, board);
                    if (look.Near(left))
                    {
                        Kit.WarmBudOpening(p, look);
                    }
                }
                else if (a.BudOpenSince(i) >= 0f)
                {
                    Kit.BudOpening(p, look, a.BudOpenSince(i), BudLook.IdleSeconds(s.ShowSeconds, i), ref cache.BudFrames[i]);
                }
            }
        }

        /// <summary>
        /// A cube cleared by Bloom Burst: it swells and fades in a ring of sparkles (<c>fx.burst</c>); <paramref name="material"/>
        /// -2 is a hidden cell taken while still veiled (its "?" cube puffs).
        /// </summary>
        private static void BurstPuff(IPainter p, RoundBoardLayout board, int cell, int material, long sinceUs)
        {
            if ((material < 0 && material != -2) || sinceUs < 0 || sinceUs >= RoundAnimator.BurstUs)
            {
                return;
            }

            float k = sinceUs / (float)RoundAnimator.BurstUs;
            p.Mark("fx.burst");
            Box cube = board.CubeBox(cell);
            p.PushAlpha(1f - k);
            p.PushTransform(0f, 0f, 1f + (0.35f * k), cube.CenterX, cube.CenterY);
            if (material == -2)
            {
                Kit.HiddenCube(p, cube, board.Look);
            }
            else
            {
                Kit.BoardCube(p, cube, RoundMaterial.All[material], board.Look);
            }

            p.PopTransform();
            p.StrokeCircle(cube.CenterX, cube.CenterY, cube.Width * (0.4f + (0.5f * k)), Math.Max(1f, cube.Width * 0.08f), Rgba.White);
            p.PopAlpha();
        }

        /// <summary>
        /// This frame's clearing-style items (spec 006 T044): each walker as a live walk of the timeline (its depart, arrive,
        /// clear and return), from the gate's door along its route, its tiles going to its pod's place; each cube cleared
        /// within <see cref="ClearStyles.RestoreSeconds"/> plays the style's restore.
        /// </summary>
        // A walker's way in the board's cell units: its route's walker points (made once a walker).
        private static List<(float X, float Y)> PointsOf(LayoutCache cache, RoundWalk walk)
        {
            if (!cache.Points.TryGetValue(walk.Id, out List<(float X, float Y)>? points))
            {
                RoundBoardLayout board = cache.Board;
                points = new List<(float X, float Y)>(walk.Route.Count);
                if (walk.Well >= 0)
                {
                    WellLook.Way(board, cache.Wells[walk.Well].Well, walk, points);
                }
                else
                {
                    foreach (int cell in walk.Route)
                    {
                        (float px, float py) = board.Point(cell);
                        points.Add(((px - board.Grid.Left) / board.Cell, (py - board.Grid.Top) / board.Cell));
                    }
                }

                cache.Points[walk.Id] = points;
            }

            return points;
        }

        private static void BuildFx(RoundLevelScreen s, LayoutCache cache)
        {
            FxList list = s.Fx;
            list.Clear();
            foreach (int cell in cache.HeldCells)
            {
                cache.Held[cell] = false;
            }

            cache.HeldCells.Clear();
            RoundAnimator a = s.Animator;
            RoundBoardLayout board = cache.Board;
            ClearStyle style = s.Style;
            float now = s.ShowSeconds;
            float cubesAcross = board.Surface.Width / Math.Max(1f, board.Cell);

            foreach (RoundWalk walk in a.ShownWalkers)
            {
                if (walk.Route.Count == 0)
                {
                    continue;
                }

                List<(float X, float Y)> points = PointsOf(cache, walk);
                if (walk.Well >= 0)
                {
                    // One sent to Drop's well: the plain walk to its edge; the jump is the well's (17 §8, FR-073).
                    WellLook.Approach(list, points, walk, FamilyVariant(walk.Material), now, cubesAcross);
                    continue;
                }

                ClearWalk live = ClearWalk.Live(points, walk.Material, FamilyVariant(walk.Material), walk.Start / 1_000_000f, walk.Arrive / 1_000_000f, walk.Clear / 1_000_000f, walk.Done / 1_000_000f, Seat(s, cache, walk.Pod),
                    cubesAcross);
                if (ClearLook.Holds(style, live, now) && !cache.Held[walk.Cell])
                {
                    cache.Held[walk.Cell] = true;
                    cache.HeldCells.Add(walk.Cell);
                }

                ClearLook.Walker(list, style, live, now);
            }

            // Forget the routes of walkers that are home.
            if (cache.Points.Count > a.ShownWalkers.Count + 64)
            {
                cache.Gone.Clear();
                foreach (int id in cache.Points.Keys)
                {
                    bool walking = false;
                    foreach (RoundWalk walk in a.ShownWalkers)
                    {
                        walking |= walk.Id == id;
                    }

                    if (!walking)
                    {
                        cache.Gone.Add(id);
                    }
                }

                foreach (int id in cache.Gone)
                {
                    cache.Points.Remove(id);
                }
            }

            long restore = (long)(ClearStyles.RestoreSeconds * 1_000_000f);
            long clock = s.Play.ClockUs;
            if (clock - a.LastEventAt >= restore + 1)
            {
                return;
            }

            for (int cell = 0; cell < board.Width * board.Height; cell++)
            {
                long at = a.ClearedAt(cell);
                if (at < 0 || clock - at >= restore || a.Burst(cell))
                {
                    continue;
                }

                (float px, float py) = board.Point(cell);
                int material = a.OriginalMaterial(cell);
                ClearLook.Restore(list, style, new ClearFade(((px - board.Grid.Left) / board.Cell, (py - board.Grid.Top) / board.Cell), FamilyVariant(material), at / 1_000_000f, null, material), now);
            }
        }

        /// <summary>Where a pod's tiles go in its place (the plate's tile), in cell units of the grid; null when in none.</summary>
        private static Box? Seat(RoundLevelScreen s, LayoutCache cache, int pod)
        {
            int place = s.Animator.PlaceOf(pod);
            if (place < 0 || place >= cache.Regions.Slots.Count)
            {
                return null;
            }

            RoundBoardLayout board = cache.Board;
            Box tile = ReferenceGameplayRegions.SlotTile(cache.Regions.Slots[place]);
            float ox = board.Grid.Left;
            float oy = board.Grid.Top;
            float cell = board.Cell;
            return new Box((tile.Left - ox) / cell, (tile.Top - oy) / cell, (tile.Right - ox) / cell, (tile.Bottom - oy) / cell);
        }

        // ---- The places ----

        /// <summary>
        /// The places (spec 005 §3.7 plates): empty, the last free one in danger, a working pod's material tile and count, a
        /// waiting pod (work left, none in reach) greyed with the hourglass; a pod flying in fades in as it lands and a
        /// finished one puffs away; Return's targets glow; the link tubes between linked places last, from cube to cube.
        /// </summary>
        private static void Places(IPainter p, RoundLevelScreen s, LayoutCache cache)
        {
            ReferenceGameplayRegions r = cache.Regions;
            RoundAnimator a = s.Animator;
            RoundTimeline t = s.Play.Timeline;
            s.PlaceBoxes.Clear();
            int count = Math.Min(a.PlaceCount, r.Slots.Count);
            for (int k = 0; k < count; k++)
            {
                s.PlaceBoxes.Add(r.Slots[k]);
            }

            ReachableMaterials(t, cache.Reachable);
            int free = 0;
            for (int k = 0; k < count; k++)
            {
                free += a.PodIn(k) < 0 ? 1 : 0;
            }

            long now = s.Play.ClockUs;
            int repair = a.RepairPlace;
            if (repair >= count && repair < r.Slots.Count)
            {
                // The broken fifth place the rules do not hold yet (17 §8, FR-071), at the row's right.
                Kit.RepairPlace(p, r.Slots[repair], -1f);
            }

            for (int k = 0; k < count; k++)
            {
                Box plate = r.Slots[k];
                if (MockPlace != null && MockPlace(p, s, k, plate))
                {
                    continue;
                }

                if (k == repair)
                {
                    // Repaired by the rules, its repair still playing: the planks pop off before it takes a pod.
                    float q = RepairLook.Progress(a.RepairSince());
                    if (q >= 0f && a.PodIn(k) < 0)
                    {
                        Kit.RepairPlace(p, plate, q);
                        continue;
                    }
                }

                bool extra = k >= RoundRules.Capacity;
                int pod = a.PodIn(k);
                if (pod < 0)
                {
                    bool danger = free == 1 && s.Play.Status == RoundStatus.Playing && !s.Auto;
                    Kit.SlotPlate(p, plate, danger ? SlotPlateState.Danger : SlotPlateState.Empty, extra: extra);
                    (int left, long leftAt) = a.Leaving(k);
                    if (left >= 0 && now - leftAt < RoundAnimator.ExitUs && now >= leftAt)
                    {
                        float q = (now - leftAt) / (float)RoundAnimator.ExitUs;
                        p.Mark("fx.puff");
                        Box tile = ReferenceGameplayRegions.SlotTile(plate);
                        p.PushAlpha(1f - q);
                        p.PushTransform(0f, 0f, 1f + (0.3f * q), tile.CenterX, tile.CenterY);
                        Kit.PlacedCube(p, tile, RoundMaterial.All[a.MaterialOf(left)], null, false);
                        p.PopTransform();
                        p.PopAlpha();
                    }

                    continue;
                }

                RoundMaterial material = RoundMaterial.All[a.MaterialOf(pod)];
                bool working = t.InFlight[pod] > 0 || (a.Remaining(pod) > 0 && cache.Reachable[material.Index]);
                float arrival = Visuals.Clamp01((now - a.CommittedAt(pod)) / (float)RoundAnimator.FlightUs);
                bool target = s.Targeting == Recovery.Return && RoundBoosters.CanReturn(t, pod) == RoundRefusal.None;
                if (target)
                {
                    SlotPainter.TargetGlow(p, plate);
                }

                if (arrival < 1f)
                {
                    Kit.SlotPlate(p, plate, SlotPlateState.Empty, extra: extra);
                    p.PushAlpha(0.25f + (0.75f * arrival * arrival));
                }

                Kit.SlotPlate(p, plate, working ? SlotPlateState.Working : SlotPlateState.Stuck, null, a.Remaining(pod), extra, tile: (box, stuck) =>
                    Kit.PlacedCube(p, box, material, a.Remaining(pod), stuck));
                if (arrival < 1f)
                {
                    p.PopAlpha();
                }
                else
                {
                    Kit.SeedOnPod(p, cache.Seeds, a, pod, ReferenceGameplayRegions.SlotTile(plate));
                }

                if (target)
                {
                    int chosen = pod;
                    p.Hit(Kit.Touch(p, plate), () => s.ReturnPod(chosen));
                }
            }

            PlaceTubes(p, s, r, count);
        }

        private static readonly List<LinkPair> LinkPairs = new List<LinkPair>();

        /// <summary>The cubes of each of <see cref="LinkPairs"/>, the left pod's and the right one's.</summary>
        private static readonly List<(Box Left, Box Right)> LinkCubes = new List<(Box, Box)>();

        private static readonly float[] LinkLine = new float[2 * LinkRoutes.MostPoints];

        /// <summary>The link tubes in the columns, straight between neighbours, else through the free lanes between the rows (<see cref="LinkRoutes"/>).</summary>
        private static void TrayTubes(IPainter p, RoundLevelScreen s, LayoutCache cache)
        {
            ReferenceGameplayRegions r = cache.Regions;
            RoundAnimator a = s.Animator;
            LinkPairs.Clear();
            LinkCubes.Clear();
            foreach (RoundTube tube in a.Tubes(r.PodRows))
            {
                if (tube.Place == RoundTubePlace.Columns && cache.FrameOf[tube.First].HasValue && cache.FrameOf[tube.Second].HasValue)
                {
                    var pair = new LinkPair(tube.First, a.ColumnOf(tube.First), a.RowOf(tube.First), tube.Second, a.ColumnOf(tube.Second), a.RowOf(tube.Second));
                    LinkPairs.Add(pair);
                    LinkCubes.Add((cache.FrameOf[pair.Left]!.Value, cache.FrameOf[pair.Right]!.Value));
                }
            }

            Box upper = LinkTube.CubeOf(r, 0, 0), under = LinkTube.CubeOf(r, 0, 1), end = LinkTube.CubeOf(r, 0, r.PodRows - 1);
            float gap = under.Top - upper.Bottom, strip = r.Columns.Count > 1 ? LinkTube.CubeOf(r, 1, 0).Left - upper.Right : upper.Width;
            float floor = r.Boosters.Count > 0 ? r.Boosters[0].Top : p.Height - p.Insets.Bottom;
            s.TrayLinks.Lead(LinkPairs, r.PodRows, end.Bottom + gap <= floor, p.Now);
            Tubes(p, a, s.TrayLinks, gap, strip, upper.Height * LinkTube.TuckShare * 2f);
        }

        /// <summary>The link tubes in the places, from cube to cube over the plates: straight between neighbours, else along the plates' foot or top.</summary>
        private static void PlaceTubes(IPainter p, RoundLevelScreen s, ReferenceGameplayRegions r, int count)
        {
            RoundAnimator a = s.Animator;
            LinkPairs.Clear();
            LinkCubes.Clear();
            foreach (RoundTube tube in a.Tubes(r.PodRows))
            {
                int pa = a.PlaceOf(tube.First), pb = a.PlaceOf(tube.Second);
                if (tube.Place == RoundTubePlace.Places && pa < count && pb < count)
                {
                    var pair = new LinkPair(tube.First, pa, 0, tube.Second, pb, 0);
                    LinkPairs.Add(pair);
                    LinkCubes.Add((ReferenceGameplayRegions.SlotTile(r.Slots[pair.LeftColumn]), ReferenceGameplayRegions.SlotTile(r.Slots[pair.RightColumn])));
                }
            }

            s.PlaceLinks.Lead(LinkPairs, 1, true, p.Now);
            if (LinkPairs.Count > 0)
            {
                Box plate = r.Slots[0], tile = ReferenceGameplayRegions.SlotTile(plate);
                Tubes(p, a, s.PlaceLinks, tile.Top - plate.Top, plate.Width - tile.Width, 0f);
            }
        }

        /// <summary>The tubes of <see cref="LinkPairs"/> the way <paramref name="routes"/> leads them: the straight ones first, those in the lanes over them.</summary>
        private static void Tubes(IPainter p, RoundAnimator a, LinkRoutes routes, float gap, float strip, float tuck)
        {
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < LinkPairs.Count; i++)
                {
                    LinkPair pair = LinkPairs[i];
                    (Box left, Box right) = LinkCubes[i];
                    (int lane, int before, float share) = routes.At(pair.Left, pair.Right, p.Now);
                    if (share < 1f && before != int.MinValue && (before == LinkRoutes.Straight) == (pass == 0))
                    {
                        p.PushAlpha(1f - share);
                        Tube(p, a, pair, before, left, right, gap, strip, tuck);
                        p.PopAlpha();
                    }

                    if ((lane == LinkRoutes.Straight) == (pass == 0))
                    {
                        if (share < 1f)
                        {
                            p.PushAlpha(share);
                        }

                        Tube(p, a, pair, lane, left, right, gap, strip, tuck);
                        if (share < 1f)
                        {
                            p.PopAlpha();
                        }
                    }
                }
            }
        }

        private static void Tube(IPainter p, RoundAnimator a, LinkPair pair, int lane, Box left, Box right, float gap, float strip, float tuck)
        {
            Rgba first = RoundLook.ColorOf(a.MaterialOf(pair.Left)), second = RoundLook.ColorOf(a.MaterialOf(pair.Right));
            if (lane == LinkRoutes.Straight)
            {
                Kit.LinkTubeStepped(p, LinkTube.BetweenCubes(left, first, right, second));
                return;
            }

            float thickness = LinkRoutes.Thickness(left.Width, gap);
            (int count, int middle) = LinkRoutes.Line(pair, lane, left, right, gap, strip, tuck, thickness * 0.9f, LinkLine);
            Kit.LinkWay(p, LinkLine, count, middle, first, second, thickness);
        }

        /// <summary>The side face's step of a pod or place at <paramref name="box"/>, by its distance from the screen's middle (constitution 1.2.0 VII).</summary>

        private static readonly List<Box> RepairSparkBoxes = new List<Box>();

        /// <summary>Twig's repair over the places (17 §8, FR-071): the tag, the counted cubes' sparks, and Twig with his hammer while it plays.</summary>
        private static void RepairOver(IPainter p, RoundLevelScreen s, LayoutCache cache)
        {
            RoundAnimator a = s.Animator;
            int place = a.RepairPlace;
            if (place < 0 || place >= cache.Regions.Slots.Count)
            {
                return;
            }

            Box plate = cache.Regions.Slots[place];
            RoundMaterial material = RoundMaterial.Of(a.Level.Repair!.Code);
            RepairLook.Sparks(a, plate, cache.Board, RepairSparkBoxes);
            Kit.RepairSparks(p, material, RepairSparkBoxes);
            Kit.RepairOver(p, plate, material, a.RepairLeft, RepairLook.SinceCount(a), RepairLook.Progress(a.RepairSince()));
        }

        /// <summary>The materials with a cube or a well in reach now (a place whose material has none waits, greyed).</summary>
        private static void ReachableMaterials(RoundTimeline t, bool[] into)
        {
            Array.Clear(into, 0, into.Length);
            RoundState state = t.State;
            foreach (int target in state.Reach().Targets)
            {
                int material = RoundRules.TargetColour(state, target);
                if (material >= 0)
                {
                    into[material] = true;
                }
            }
        }

        /// <summary>A committed pod's tile flying from its column to its place (presentation only).</summary>
        private static void Flights(IPainter p, RoundLevelScreen s, LayoutCache cache)
        {
            RoundAnimator a = s.Animator;
            long now = s.Play.ClockUs;
            for (int k = 0; k < Math.Min(a.PlaceCount, cache.Regions.Slots.Count); k++)
            {
                int pod = a.PodIn(k);
                if (pod < 0 || !s.LaunchBoxes[pod].HasValue)
                {
                    continue;
                }

                float q = (now - a.CommittedAt(pod)) / (float)RoundAnimator.FlightUs;
                if (q < 0f || q >= 1f)
                {
                    continue;
                }

                Box from = s.LaunchBoxes[pod]!.Value;
                Box to = ReferenceGameplayRegions.SlotTile(cache.Regions.Slots[k]);
                float lift = (float)Math.Sin(q * Math.PI);
                float e = Kit.Ease(q);
                float x = from.CenterX + ((to.CenterX - from.CenterX) * e);
                float y = from.CenterY + ((to.CenterY - from.CenterY) * e) - (lift * to.Height * 0.5f);
                float size = (from.Width + ((to.Width - from.Width) * e)) * (1f + (0.12f * lift));
                Box box = Box.FromCenter(x, y, size, size);
                Kit.SoftShadow(p, box.Offset(0f, size * (0.06f + (0.12f * lift))), size * 0.2f, 0.25f * (1f - (0.5f * lift)));
                float rest = to.Width;
                p.PushTransform(0f, 0f, size / Math.Max(1f, rest), x, y);
                Kit.PlacedCube(p, Box.FromCenter(x, y, rest, rest), RoundMaterial.All[a.MaterialOf(pod)], null, false);
                Kit.SeedOnPod(p, cache.Seeds, a, pod, Box.FromCenter(x, y, rest, rest));
                p.PopTransform();
            }
        }

        // ---- The columns ----

        /// <summary>
        /// The columns of pods (spec 006 FR-064, the owner's pods of 2026-10-28, as in Colony Flow): one column per stack, its
        /// first <see cref="ReferenceGameplayRegions.PodRows"/> pods as cubes one after another, the top one taking the tap,
        /// nothing for the rest (no "+N"): every shown pod's box first (sliding up a row as the top one leaves, the next one
        /// rising into the last row, <see cref="TrayMotion"/>), then the link tubes between linked cubes' front faces, then
        /// the pods over them, a reveal glow behind a pod that has just revealed, and the pulse round a partner a refused tap
        /// waits for.
        /// </summary>
        private static void Columns(IPainter p, RoundLevelScreen s, LayoutCache cache)
        {
            ReferenceGameplayRegions r = cache.Regions;
            RoundAnimator a = s.Animator;
            float now = s.ShowSeconds;
            int columns = Math.Min(a.ColumnCount, r.Columns.Count);
            TrayMotion motion = s.TrayMotion;
            motion.BeginFrame();
            List<(int Pod, int Column, int Depth, Box Layout, Box Drawn, float Fade)> pods = cache.Pods;
            pods.Clear();
            for (int pod = 0; pod < cache.FrameOf.Length; pod++)
            {
                cache.FrameOf[pod] = null;
                s.PodBoxes[pod] = null;
            }

            bool swirl = s.LastBooster.HasValue && s.LastBooster.Value.Kind == BoosterKind.Shuffle && s.Play.ClockUs - s.LastBooster.Value.At < 450_000;
            List<(int Latch, int Column, bool Holds, int Row, Box Drawn)> latches = cache.Latches;
            latches.Clear();
            cache.Locked.Clear();
            cache.LatchLocks.Clear();
            Kit.Seeds(p, cache.Seeds, a, r.Slots, SeedLayer.Under);
            for (int st = 0; st < columns; st++)
            {
                int waiting = a.Waiting(st);
                if (waiting == 0)
                {
                    continue;
                }

                // The column's queue with its latches at their places (17 §8, FR-068): a latch shares the row of the pod it
                // holds, drawn on that pod.
                a.ColumnItems(st, r.PodRows + 1, cache.Items);
                for (int k = cache.Items.Count - 1; k >= 0; k--)
                {
                    RoundQueueItem item = cache.Items[k];
                    int row = item.Row;
                    if (!item.IsLatch && a.SeedOfCapsule(item.Id) is int seed && seed >= 0 && a.SeedFlies(seed))
                    {
                        // A capsule on its way from Bloom's hands: the seed's look draws it until it has settled (17 §8, FR-074).
                        continue;
                    }

                    bool shown = r.Shows(row);
                    Box layout = shown ? r.Pod(st, row) : r.Pod(st, r.PodRows - 1);
                    Box target = shown ? layout : new Box(layout.Left, layout.Bottom, layout.Right, layout.Bottom);
                    TrayMotion.Slide slide = motion.Track(item.IsLatch ? LatchKey(item.Id) : s.KeyOf(item.Id), st, row, target, now, snap: swirl);
                    if (item.IsLatch)
                    {
                        if (shown)
                        {
                            latches.Add((item.Id, st, item.Holds, row, slide.Box));
                        }

                        continue;
                    }

                    // A pod behind a closed latch is no top pod and takes no tap: the one the latch holds is not drawn at all (the
                    // latch's hero stands in its place, FR-068; its tubes still end there), the ones behind it as waiting ones.
                    int pod = item.Id;
                    bool held = a.HeldBehind(cache.Items, k);
                    bool locked = held && k > 0 && cache.Items[k - 1].IsLatch && cache.Items[k - 1].Holds && a.LatchClosed(cache.Items[k - 1].Id);
                    int depth = held && !locked ? item.Depth + 1 : item.Depth;
                    if (locked)
                    {
                        cache.Locked.Add(pod);
                        if (shown)
                        {
                            cache.FrameOf[pod] = PodChip.Cube(slide.Box).Frame;
                        }

                        continue;
                    }
                    bool entering = slide.Moving && !r.Shows(slide.FromDepth);
                    if (!shown && !slide.Moving)
                    {
                        continue;
                    }

                    float fade = entering ? Kit.Ease(slide.Progress) : shown ? 1f : 1f - slide.Progress;
                    pods.Add((pod, st, depth, layout, slide.Box, fade));
                    if (shown)
                    {
                        PodChip chip = PodChip.Cube(slide.Box, depth > 0);
                        cache.FrameOf[pod] = chip.Frame;
                        s.PodBoxes[pod] = chip.Tile;
                    }
                }
            }

            // A partner deeper than the rows show (the owner's reviews of 2026-11-02): one straight tube from the shown pod to the
            // bottom edge of the partner column's last shown row, under the pods and the other tubes.
            a.LinkMarks(r.PodRows, cache.Marks);
            foreach (RoundLinkMark mark in cache.Marks)
            {
                if (cache.FrameOf[mark.Pod].HasValue && mark.Column < r.Columns.Count)
                {
                    p.Mark(LinkTube.MarkSlot);
                    Kit.LinkTubePicture(p, LinkTube.HiddenTube(r, mark, cache.FrameOf[mark.Pod]!.Value));
                }
            }

            // The tubes before the pods, so their ends lie under them (FR-043).
            TrayTubes(p, s, cache);

            for (int st = 0; st < columns; st++)
            {
                if (a.Waiting(st) == 0)
                {
                    PodPainter.EmptyColumn(p, r.Pod(st, 0));
                }
                else
                {
                    p.Mark("pod.deck");
                }
            }

            bool interactive = s.HudAlpha >= 1f;
            foreach ((int pod, int st, int depth, Box layout, Box drawn, float fade) in pods)
            {
                bool exposed = depth == 0;
                Box touch = Kit.Touch(p, layout);
                if (exposed && interactive && a.RoomIn(st) == 0)
                {
                    int tapped = pod;
                    p.Hit(touch, () => s.Tap(tapped));
                }

                if (fade < 1f)
                {
                    p.PushAlpha(fade);
                }

                PodChip chip = PodChip.Cube(layout, depth > 0);
                float glow = s.RevealGlow(pod);
                if (glow > 0f)
                {
                    Kit.RevealGlow(p, PodChip.Cube(drawn).Frame, glow);
                }

                float press = exposed && interactive ? Kit.Press(p, touch, true) : 0f;
                PodLook look = exposed && interactive && p.Pressed(touch) ? PodLook.Pressed : PodLook.Exposed;
                p.PushTransform(drawn.Left - layout.Left, drawn.Top - layout.Top, 1f, 0f, 0f);
                p.PushSquash(drawn.Width / Math.Max(1f, layout.Width), drawn.Height / Math.Max(1f, layout.Height), layout.Left, layout.Top);
                Kit.Squash(p, layout, press, tile: true);
                RoundMaterial? material = a.Revealed(pod) ? RoundMaterial.All[a.MaterialOf(pod)] : null;
                Box cube = Kit.RoundPod(p, chip, material, a.Remaining(pod), look, depth > 0);
                Kit.SeedOnPod(p, cache.Seeds, a, pod, cube);
                p.PopTransform();
                p.PopTransform();
                p.PopTransform();
                if (fade < 1f)
                {
                    p.PopAlpha();
                }
            }

            // The latches (FR-068; the owner's look of 2026-11-02): in the place of the pod each holds (not drawn while it is
            // closed), the hero of that pod's colour (Twig for a hidden pod) in his stock look, holding a
            // padlock in that colour (Twig with a brass one when the latch holds no pod of its own); lightened in rows 2 and 3.
            // Opening, the padlock springs open and drops and he steps aside from the pod, drawn behind him.
            foreach ((int latch, int st, bool holds, int row, Box drawn) in latches)
            {
                int material = a.KeyMaterial(latch);
                Family family = RoundLook.LatchFamily(material, holds);
                Rgba body = holds ? RoundLook.KeyMetal(material) : RoundLook.KeyBrass;
                Kit.LatchHero(p, drawn, family, body, a.LatchPips(latch), a.LatchOpenSince(latch), RoundLook.HeroSide(st, columns), row > 0);
                cache.LatchLocks[latch] = RoundLook.HeroLock(RoundLook.HeroCell(drawn), family);
            }

            Hint(p, s, cache);
        }

        /// <summary>
        /// The opening latches' keys (FR-068; the owner's look of 2026-11-02), over the tray: each flies from its cell on the board
        /// to its padlock's keyhole in the hero's hands, turns there and the shackle springs open (<see cref="Kit.FlyingKey"/>).
        /// </summary>
        private static void KeyFlights(IPainter p, RoundLevelScreen s, LayoutCache cache)
        {
            RoundAnimator a = s.Animator;
            RoundBoardLayout board = cache.Board;
            for (int latch = 0; latch < a.LatchCount; latch++)
            {
                float since = a.LatchOpenSince(latch);
                if (since < 0f)
                {
                    continue;
                }

                RoundLatch l = a.Level.Latches[latch];
                Box padlock = cache.LatchLocks.TryGetValue(latch, out Box shown) ? shown : RoundLook.HeroLock(RoundLook.HeroCell(cache.Regions.Pod(Math.Min(l.Column, cache.Regions.Columns.Count - 1), 0)), RoundLook.LatchFamily(a.KeyMaterial(latch)));
                Box cell = board.CellBox(l.Key);
                float turns = RoundLook.KeyTurns(KeySeconds(s.ShowSeconds - since, latch));
                Kit.FlyingKey(p, RoundLook.KeyBox(cell, board.Surface), padlock, RoundLook.KeyMetal(a.KeyMaterial(latch)), a.LatchPips(latch), since, turns);
            }
        }

        private static (IPainter Painter, RoundAnimator Animator, LayoutCache Cache) s_covered;

        /// <summary>The first pods of the columns a new pod may be planted in, as they look once it stands before them: asked for ahead.</summary>
        private static readonly Action WarmCovered = () =>
        {
            (IPainter p, RoundAnimator a, LayoutCache cache) = s_covered;
            foreach ((int pod, int column, int depth, Box layout, _, _) in cache.Pods)
            {
                foreach (SeedLook look in cache.Seeds)
                {
                    IReadOnlyList<int> columns = a.Level.Seeds[look.Index].Columns;
                    if (depth == 0 && (columns[0] == column || columns[1] == column) && a.SeedPlantedAt(look.Index) >= RoundAnimator.NotYet)
                    {
                        Kit.RoundPod(p, PodChip.Cube(layout, true), a.Revealed(pod) ? RoundMaterial.All[a.MaterialOf(pod)] : null, a.Remaining(pod), PodLook.Exposed, true);
                    }
                }
            }
        };

        /// <summary>The bed of <paramref name="seed"/>'s left (0) or right (1) column on the screen last drawn.</summary>
        public static Box SeedBed(RoundLevelScreen s, int seed, int side) => Caches.GetValue(s, _ => new LayoutCache()).Seeds[seed].Bed(side);

        /// <summary>
        /// Bloom's seeds over the tray (17 §8 «Bloom Семечко», FR-074; the owner's look A of 2026-12-28): the new pod in her hands and,
        /// while the player chooses, its two columns, each whole bed taking the tap that plants it there.
        /// </summary>
        private static void Seeds(IPainter p, RoundLevelScreen s, LayoutCache cache)
        {
            RoundAnimator a = s.Animator;
            Kit.Seeds(p, cache.Seeds, a, cache.Regions.Slots, SeedLayer.Over);
            if (cache.Seeds.Count > 0 && p is IPictureWarmer warmer && warmer.WarmsPictures)
            {
                s_covered = (p, a, cache);
                warmer.Warm(WarmCovered);
            }

            int seed = a.ChoosingSeed;
            for (int side = 0; seed >= 0 && s.HudAlpha >= 1f && side < 2; side++)
            {
                int column = a.Level.Seeds[seed].Columns[side];
                p.Hit(Kit.Touch(p, cache.Seeds[seed].Bed(side)), () => s.Plant(seed, column));
            }
        }

        /// <summary>A latch's key's own clock (its bob and turn), a little apart from the others'.</summary>
        private static float KeySeconds(float seconds, int latch) => seconds + (latch * 0.4f);

        /// <summary>The tray motion's key of a latch block (pods use <see cref="RoundLevelScreen.KeyOf"/>).</summary>
        private static string LatchKey(int latch) => "latch:" + latch.ToString(System.Globalization.CultureInfo.InvariantCulture);

        /// <summary>
        /// The pulse round the link partner a refused tap waits for, or, while it waits deeper than the rows show, along the
        /// straight tube towards it (<see cref="LinkTube.HiddenTube"/>) with a ring at the tube's open end.
        /// </summary>
        private static void Hint(IPainter p, RoundLevelScreen s, LayoutCache cache)
        {
            if (!s.LinkHint.HasValue)
            {
                return;
            }

            (int pod, float at) = s.LinkHint.Value;
            float k = PodLinks.Hint(s.UiNow - at);
            if (k <= 0f)
            {
                return;
            }

            RoundAnimator a = s.Animator;
            ReferenceGameplayRegions r = cache.Regions;
            foreach (int member in a.GroupOf(pod))
            {
                if (member == pod)
                {
                    continue;
                }

                Box ring;
                Rgba color = RoundLook.ColorOf(a.MaterialOf(member));
                if (cache.FrameOf[member].HasValue)
                {
                    ring = cache.FrameOf[member]!.Value;
                }
                else if (RouteTo(cache.Marks, member) is RoundLinkMark mark && cache.FrameOf[mark.Pod].HasValue && mark.Column < r.Columns.Count)
                {
                    // Hidden deeper than the rows show: its tube glows along its length and a ring pulses at its open end.
                    LinkTubeShape tube = LinkTube.HiddenTube(r, mark, cache.FrameOf[mark.Pod]!.Value);
                    color = RoundLook.ColorOf(mark.Material);
                    Rgba glowColor = color.WithAlpha(0.35f + (0.65f * k));
                    float width = p.U(4f) * (0.6f + (0.4f * k));
                    float g = tube.Thickness * (0.1f + (0.3f * k));
                    Box glow = tube.Box.Inset(-g);
                    p.PushRotate(tube.Degrees, glow.CenterX, glow.CenterY);
                    p.StrokeRound(glow, glow.Height / 2f, width, glowColor);
                    p.PopTransform();
                    (float ex, float ey) = LinkTube.OpenEnd(tube);
                    p.StrokeCircle(ex, ey, tube.Thickness * (0.7f + (0.6f * k)), width, glowColor);
                    continue;
                }
                else if (a.ColumnOf(member) >= 0 && a.ColumnOf(member) < r.Columns.Count)
                {
                    ring = r.Pod(a.ColumnOf(member), r.PodRows - 1);
                }
                else
                {
                    continue;
                }

                float grow = ring.Height * (0.06f + (0.1f * k));
                p.StrokeRound(ring.Inset(-grow), (ring.Height * 0.22f) + grow, p.U(5f) * (0.6f + (0.4f * k)), color.WithAlpha(0.35f + (0.65f * k)));
            }
        }

        /// <summary>The hidden tube's mark that leads to hidden pod <paramref name="pod"/> this frame, or null.</summary>
        private static RoundLinkMark? RouteTo(List<RoundLinkMark> marks, int pod)
        {
            foreach (RoundLinkMark mark in marks)
            {
                if (mark.Partner == pod)
                {
                    return mark;
                }
            }

            return null;
        }

        // ---- The boosters ----

        /// <summary>The booster bar (spec 005 §3.7) on the round rules: a booster the rules would not take now is greyed.</summary>
        private static void BoosterBar(IPainter p, RoundLevelScreen s, IReadOnlyList<Box> places)
        {
            s.BoosterBoxes.Clear();
            int i = 0;
            bool interactive = s.HudAlpha >= 1f;
            foreach ((BoosterKind kind, Recovery recovery, string id) in LevelScreen.Boosters)
            {
                if (!s.Meta.Economy.IsUnlocked(kind) || i >= places.Count)
                {
                    continue;
                }

                Box box = places[i++];
                s.BoosterBoxes[kind] = box;
                int charges = s.Meta.Economy.Charges(kind);
                var state = new BoosterTileState(
                    charges,
                    s.Meta.Economy.Price(kind),
                    selected: s.Targeting == recovery,
                    usable: (charges == 0 || s.Applicable(kind)) && !s.Won,
                    affordable: charges > 0 || s.Meta.Economy.CanAfford(kind));
                BoosterKind pressed = kind;
                Kit.BoosterTile(p, box, id, state, state.Disabled || !interactive ? (Action?)null : () =>
                {
                    if (s.Meta.Economy.Charges(pressed) == 0 && s.Guide == null) s.BuyBooster(pressed);
                    else s.PressBooster(pressed);
                });
            }
        }

        // ---- Cards ----

        /// <summary>The jam card's well: each place's material tile and count, an empty place as its plate.</summary>
        public static void JamWell(IPainter p, JamCardRegions r, RoundLevelScreen s)
        {
            p.Mark("ui.jam.slots");
            Kit.Well(p, r.Well, r.Well.Height * 0.2f);
            RoundAnimator a = s.Animator;
            for (int n = 0; n < a.PlaceCount; n++)
            {
                (Box tile, _) = r.WellCell(n, a.PlaceCount);
                int pod = a.PodIn(n);
                if (pod < 0)
                {
                    Kit.SlotPlate(p, tile, SlotPlateState.Empty);
                }
                else
                {
                    Kit.PlacedCube(p, tile, RoundMaterial.All[a.MaterialOf(pod)], a.Remaining(pod), false);
                }
            }
        }

        /// <summary>
        /// A round level's introduction card (spec 006 FR-045, <see cref="RoundIntroCards"/>): the mechanic's picture (a
        /// hidden pod beside the same pod revealed and glowing, two pods joined by the tube, or the stream with a plank), its
        /// title on the card's sign, its lines (three for the explanation, one for the reminder) and "Got it".
        /// </summary>
        public static void Intro(IPainter p, RoundLevelScreen s, float since)
        {
            RoundIntroCard card = s.Intro!;
            float width = ScreenLayout.Card(p.Width, p.Height, p.Insets, 0f).Body.Width * 0.94f;
            var lines = new List<(string Text, bool First)>();
            for (int i = 0; i < card.LineKeys.Count; i++)
            {
                foreach (string line in EndCards.Lines(p, PlaytestText.T(card.LineKeys[i]), i == 0 ? T.ButtonSecondary : T.Body, width, 3))
                {
                    lines.Add((line, i == 0));
                }
            }

            const float lineUnits = 58f;
            const float pictureUnits = 230f;
            const float buttonUnits = 150f;
            float content = pictureUnits + (lines.Count * lineUnits) + buttonUnits + 40f;
            CardRegions r = Kit.Card(p, content, PlaytestText.T(card.TitleKey), null, Kit.Pop(since));
            float y = r.Body.Top + p.U(10f);
            IntroPicture(p, card.Picture, new Box(r.Body.Left, y, r.Body.Right, y + p.U(pictureUnits - 20f)), since);
            y += p.U(pictureUnits);
            foreach ((string text, bool first) in lines)
            {
                Rgba ink = first ? C.InkBrown : C.InkBrownSoft;
                p.Text(text, r.Body.CenterX, y + p.U(lineUnits / 2f), first ? T.ButtonSecondary : T.Body, ink, r.Body.Width, look: TextLook.Plain(ink));
                y += p.U(lineUnits);
            }

            float bw = Math.Min(r.Body.Width * 0.7f, p.U(520f));
            var button = new Box(r.Body.CenterX - (bw / 2f), y + p.U(24f), r.Body.CenterX + (bw / 2f), y + p.U(24f + 110f));
            Kit.PrimaryButton(p, button, PlaytestText.T(card.ButtonKey), s.CloseIntro, T.Button);
            p.PopTransform();
        }

        private static RoundIntroWell? s_introWell;

        /// <summary>The well card's picture for <paramref name="area"/>, kept while the card's area stays.</summary>
        private static RoundIntroWell IntroWell(Box area)
        {
            if (s_introWell == null || !SameBox(s_introWell.Area, area))
            {
                s_introWell = RoundIntroWell.In(area);
            }

            return s_introWell;
        }

        private static int s_introBudShown = -1;
        private static RoundIntroBud? s_introBud;
        private static readonly List<(Box From, float Since, Rgba Color)> IntroBudSparks = new List<(Box, float, Rgba)>();

        /// <summary>The bud card's picture for <paramref name="area"/>, kept while the card's area stays (its pictures and frames are made once).</summary>
        private static RoundIntroBud IntroBud(Box area)
        {
            if (s_introBud == null || !SameBox(s_introBud.Area, area))
            {
                s_introBud = RoundIntroBud.In(area);
                s_introBudShown = -1;
            }

            return s_introBud;
        }

        private static bool SameBox(Box a, Box b) => Math.Abs(a.Left - b.Left) < 0.01f && Math.Abs(a.Top - b.Top) < 0.01f && Math.Abs(a.Right - b.Right) < 0.01f && Math.Abs(a.Bottom - b.Bottom) < 0.01f;

        private static readonly SeedLook[] IntroSeedLook = new SeedLook[1];
        private static readonly SeedMoment[] IntroSeedMoment = new SeedMoment[1];
        private static readonly List<RoundIntroPod> IntroSeedPods = new List<RoundIntroPod>();

        /// <summary>
        /// The introduction card's picture, made of the level's own pieces (pods, tube, water, plank, cubes; the latch's hero
        /// <see cref="RoundIntroLatch.Hero"/>).
        /// </summary>
        private static void IntroPicture(IPainter p, RoundIntroPicture picture, Box area, float since)
        {
            float h = area.Height;
            float podW = h * 0.62f;
            float gap = h * 0.5f;
            switch (picture)
            {
                case RoundIntroPicture.HiddenPod:
                {
                    var left = Box.FromCenter(area.CenterX - ((podW + gap) / 2f), area.CenterY, podW, h * 0.62f);
                    var right = Box.FromCenter(area.CenterX + ((podW + gap) / 2f), area.CenterY, podW, h * 0.62f);
                    Kit.RoundPod(p, PodChip.Cube(left), null, 0, PodLook.Exposed, false);
                    p.Shape("ui.chevron", Box.FromCenter(area.CenterX, area.CenterY, h * 0.28f, h * 0.28f), C.InkBrownSoft);
                    PodChip revealed = PodChip.Cube(right);
                    Kit.RevealGlow(p, revealed.Frame, 0.4f + (0.6f * GardenLook.Glow(p.Now)));
                    Kit.RoundPod(p, revealed, RoundMaterial.All[1], 12, PodLook.Exposed, false);
                    break;
                }

                case RoundIntroPicture.Latch:
                {
                    // The hero of the pod's colour holding the padlock in that colour in the pod's place, and the key upright and
                    // turning over its cell on a patch of the board between cubes (17 §8, FR-068; the owner's look of 2026-11-02):
                    // in a loop the key flies to the keyhole, the padlock opens and the hero steps aside from the pod.
                    float t = RoundIntroLatch.Since(since);
                    RoundIntroLatch look = RoundIntroLatch.In(area);
                    RoundMaterial material = RoundMaterial.All[RoundIntroLatch.Material];
                    Rgba metal = RoundLook.KeyMetal(RoundIntroLatch.Material);
                    Kit.BoardSurface(p, look.Patch, look.Cell * 0.3f);
                    foreach ((Box cube, int m) in look.Cubes)
                    {
                        Kit.BoardCube(p, cube, RoundMaterial.All[m]);
                    }

                    if (t < 0f)
                    {
                        Kit.WaitingKey(p, look.KeyCell, null, metal, 0, since);
                    }
                    else
                    {
                        Kit.RoundPod(p, PodChip.Cube(look.Pod), material, RoundIntroLatch.Count, PodLook.Exposed, false);
                    }

                    if (t < RoundLook.LatchOpenSeconds)
                    {
                        Kit.LatchHero(p, look.Pod, RoundIntroLatch.Hero, metal, 0, t, -1, false);
                    }

                    if (t >= 0f)
                    {
                        Kit.FlyingKey(p, look.KeyBox, look.Lock, metal, 0, t, RoundLook.KeyTurns(since - t));
                    }

                    break;
                }

                case RoundIntroPicture.Channel:
                {
                    // The water channel (17 §8, FR-069; the owner's look A): the exits call, the straight one is chosen, the water
                    // runs to it and a walker's bubble rides it, in a loop.
                    RoundIntroChannel look = RoundIntroChannel.In(area);
                    IntroCubes(p, look.Board, cell => false);
                    Kit.Channel(p, look.Look, RoundIntroChannel.Pose(since), since);
                    if (look.Bubble(since, out Box bubble))
                    {
                        Kit.ChannelBubble(p, bubble, RoundIntroChannel.BubbleMaterial);
                    }

                    break;
                }

                case RoundIntroPicture.Shutters:
                {
                    // The wooden shutters (17 §8, FR-070; the owner's look B): the tag counts the green cubes as they go, then the
                    // crate's slats pop off, in a loop.
                    RoundIntroShutters look = RoundIntroShutters.In(area, ShutterLook.TagMin(p.Width));
                    int gone = RoundIntroShutters.Gone(since);
                    float open = RoundIntroShutters.Open(since);
                    IntroCubes(p, look.Board, cell => Gone(look.Counted, cell, gone), look.Look, open);
                    Kit.ShutterOver(p, look.Look, look.Board, null, RoundIntroShutters.Count - gone, RoundIntroShutters.SinceCount(since), open, since);
                    break;
                }

                case RoundIntroPicture.Repair:
                {
                    // Twig's repair of the fifth place (17 §8, FR-071; the owner's look B of 2026-12-13): the tag counts the amber
                    // cubes as they go, then Twig hammers and the planks pop off, in a loop.
                    RoundIntroRepair look = RoundIntroRepair.In(area);
                    int gone = RoundIntroRepair.Gone(since);
                    float q = RoundIntroRepair.Progress(since);
                    IntroCubes(p, look.Board, cell => Gone(look.Counted, cell, gone));
                    for (int k = 0; k < look.Plates.Count - 1; k++)
                    {
                        Kit.SlotPlate(p, look.Plates[k], SlotPlateState.Empty);
                    }

                    if (q >= 1f)
                    {
                        Kit.SlotPlate(p, look.Broken, SlotPlateState.Empty);
                        break;
                    }

                    Kit.RepairPlace(p, look.Broken, q);
                    look.Sparks(since, RepairSparkBoxes);
                    Kit.RepairSparks(p, RoundIntroRepair.Material, RepairSparkBoxes);
                    Kit.RepairOver(p, look.Broken, RoundIntroRepair.Material, RoundIntroRepair.Count - gone, RoundIntroRepair.SinceCount(since), q);
                    break;
                }

                case RoundIntroPicture.Bud:
                {
                    // Bloom's closed bud (17 §8, FR-072; the owner's look A of 2026-12-24): the ring's cubes go, whatever their colour,
                    // each spark flying to the counter, which counts down; at zero Bloom opens the bud, in a loop.
                    RoundIntroBud look = IntroBud(area);
                    int gone = RoundIntroBud.Gone(since);
                    float open = RoundIntroBud.OpenSince(since);
                    IntroCubes(p, look.Board, cell => Gone(look.Counted, cell, gone) || (open < 0f && look.Look.Covers(cell)));
                    p.PushClip(area);
                    if (open < 0f)
                    {
                        s_introBudShown = -1;
                        look.Sparks(since, IntroBudSparks);
                        Kit.BudClosed(p, look.Look, RoundIntroBud.Count - gone, RoundIntroBud.SinceCount(since), since, IntroBudSparks);
                        Kit.WarmBudOpening(p, look.Look);
                    }
                    else
                    {
                        Kit.BudOpening(p, look.Look, open, since, ref s_introBudShown);
                    }

                    p.PopClip();
                    break;
                }

                case RoundIntroPicture.Well:
                {
                    // Drop's well (17 §8, FR-073; the owner's look B1 of 2026-12-27): Bloomlings of its colour jump in one after
                    // another, at zero Drop bobs up and the stones hop off, in a loop.
                    RoundIntroWell look = IntroWell(area);
                    IntroCubes(p, look.Board, _ => false);
                    p.PushClip(area);
                    Kit.Well(p, look, since);
                    p.PopClip();
                    break;
                }

                case RoundIntroPicture.Seed:
                {
                    // Bloom's seed (17 §8, FR-074; the owner's look A of 2026-12-28): the pod with the sprout does its work, the sprout
                    // hops into Bloom's hands, both columns show where the new pod may stand and it is planted, in a loop.
                    RoundIntroSeed look = RoundIntroSeed.In(area);
                    IntroSeedLook[0] = look.Look;
                    IntroSeedMoment[0] = look.Moment(since);
                    int left = RoundIntroSeed.Left(since);
                    Kit.Seeds(p, IntroSeedLook, IntroSeedMoment, SeedLayer.Behind);
                    Kit.SlotPlate(p, look.Plate, left > 0 ? SlotPlateState.Working : SlotPlateState.Empty, null, left, tile: (box, stuck) =>
                        Kit.PlacedCube(p, box, RoundMaterial.All[RoundIntroSeed.Material], left, stuck));
                    if (left > 0)
                    {
                        Kit.SeedOnPod(p, look.Look, ReferenceGameplayRegions.SlotTile(look.Plate));
                    }

                    Kit.Seeds(p, IntroSeedLook, IntroSeedMoment, SeedLayer.Under);
                    look.Pods(since, IntroSeedPods);
                    foreach (RoundIntroPod pod in IntroSeedPods)
                    {
                        p.PushAlpha(pod.Alpha);
                        Kit.RoundPod(p, PodChip.Cube(pod.Place, pod.Waiting), RoundMaterial.All[pod.Material], pod.Count, PodLook.Exposed, pod.Waiting);
                        p.PopAlpha();
                    }

                    Kit.Seeds(p, IntroSeedLook, IntroSeedMoment, SeedLayer.Over);
                    break;
                }

                case RoundIntroPicture.LinkedPair:
                {
                    PodChip a = PodChip.Cube(Box.FromCenter(area.CenterX - ((podW + gap) / 2f), area.CenterY, podW, h * 0.62f));
                    PodChip b = PodChip.Cube(Box.FromCenter(area.CenterX + ((podW + gap) / 2f), area.CenterY, podW, h * 0.62f));
                    Kit.LinkTubeStepped(p, LinkTube.BetweenCubes(a.Frame, RoundLook.ColorOf(0), b.Frame, RoundLook.ColorOf(8)));
                    Kit.RoundPod(p, a, RoundMaterial.All[0], 20, PodLook.Exposed, false);
                    Kit.RoundPod(p, b, RoundMaterial.All[8], 14, PodLook.Exposed, false);
                    break;
                }

                default:
                {
                    float cell = h * 0.34f;
                    int cells = 6;
                    float left = area.CenterX - (cell * cells / 2f);
                    var banks = new Box(left, area.CenterY - (cell * 1.5f), left + (cell * cells), area.CenterY + (cell * 1.5f));
                    Kit.BoardSurface(p, banks, cell * 0.12f);
                    for (int x = 0; x < cells; x++)
                    {
                        Kit.Water(p, new Box(left + (x * cell), area.CenterY - (cell * 0.5f), left + ((x + 1) * cell), area.CenterY + (cell * 0.5f)), x);
                    }

                    // The stream's stone banks, as on the board.
                    float band = cell * RoundBoardLayout.BankShare;
                    float rule = Math.Max(1f, cell * RoundBoardLayout.BankLineShare);
                    p.FillRect(new Box(left, area.CenterY - (cell * 0.5f), left + (cell * cells), area.CenterY - (cell * 0.5f) + band), C.StoneTop);
                    p.FillRect(new Box(left, area.CenterY + (cell * 0.5f) - band, left + (cell * cells), area.CenterY + (cell * 0.5f)), C.StoneTop);
                    p.FillRect(new Box(left, area.CenterY - (cell * 0.5f) + band - rule, left + (cell * cells), area.CenterY - (cell * 0.5f) + band), C.StoneLine);
                    p.FillRect(new Box(left, area.CenterY + (cell * 0.5f) - band, left + (cell * cells), area.CenterY + (cell * 0.5f) - band + rule), C.StoneLine);

                    Box site = Box.FromCenter(area.CenterX + (cell * 0.5f), area.CenterY, cell, cell);
                    float plank = Kit.Ease(Visuals.Clamp01((since - 0.2f) / 0.4f));
                    p.PushAlpha(plank);
                    p.Mark(RoundBoardLayout.BridgeSlot);
                    p.PushRotate(90f, site.CenterX, site.CenterY);
                    p.Picture("board.bridge/3", Box.FromCenter(site.CenterX, site.CenterY, cell * (1f + (2f * RoundBoardLayout.PlankReach)), cell * RoundBoardLayout.PlankWidth), (w, hh) => UiRaster.FootBridge(w, hh, 3));
                    p.PopTransform();
                    p.PopAlpha();
                    break;
                }
            }
        }

        // Whether cell is among the first gone of counted.
        private static bool Gone(IReadOnlyList<int> counted, int cell, int gone)
        {
            for (int k = 0; k < gone && k < counted.Count; k++)
            {
                if (counted[k] == cell)
                {
                    return true;
                }
            }

            return false;
        }

        // An introduction picture's small board: its surface and its cubes far to near (but those <paramref name="gone"/>), and
        // a shutter's lid after its bottom row.
        private static void IntroCubes(IPainter p, RoundBoardLayout board, Func<int, bool> gone, ShutterLook? lid = null, float open = 0f)
        {
            Kit.BoardSurface(p, board.Outer, board.Cell * 0.3f);
            for (int y = board.Height - 2; y >= 1; y--)
            {
                for (int x = 1; x < board.Width - 1; x++)
                {
                    int cell = (y * board.Width) + x;
                    int m = board.MaterialOf(cell);
                    if (board.KindOf(cell) == RoundCellKind.Material && m >= 0 && !gone(cell))
                    {
                        Kit.BoardCube(p, board.CubeBox(cell), RoundMaterial.All[m], board.Look);
                    }
                }

                if (lid != null && lid.BottomRow == y && open < 1f)
                {
                    Kit.ShutterLid(p, lid, open);
                }
            }
        }

        /// <summary>
        /// The finished picture on the win (FR-046): the approved picture's cells as the board's cubes in a thin stone frame
        /// on the board's neutral surface (empty cells show the surface, the stream as water), as large as fits in
        /// <paramref name="box"/>.
        /// </summary>
        public static void FinishedPicture(IPainter p, Box box, RoundLevelScreen s)
        {
            p.Mark("tile.picture");
            (int w, int h) = s.PictureSize;
            w = Math.Max(1, w);
            h = Math.Max(1, h);
            const float thin = 0.3f;
            float rim = BoardLayout.Gap + thin;
            float cell = Math.Min(box.Width / (w + (2f * rim)), box.Height / (h + (2f * rim)));
            float ox = box.CenterX - (cell * w / 2f);
            float oy = box.CenterY - (cell * h / 2f);
            var grid = new Box(ox, oy, ox + (cell * w), oy + (cell * h));
            Kit.StoneBorder(p, grid, cell, thin);
            Kit.BoardSurface(p, grid, cell * BoardLayout.Gap * 2f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    char c = CellOf(s, x, y);
                    var full = new Box(ox + (x * cell), oy + (y * cell), ox + ((x + 1) * cell), oy + ((y + 1) * cell));
                    int material = RoundMaterial.IndexOf(c);
                    if (material >= 0)
                    {
                        Kit.MaterialTile(p, full.Inset(cell * RoundBoardLayout.CubeInset), RoundMaterial.All[material], RoundLook.CubeStyle);
                    }
                    else if (c == '#' || c == 'b')
                    {
                        Kit.Water(p, full, x);
                    }
                }
            }
        }

        // The picture's cell at (x, y), the top row first: the approved picture's, else the level's rows inside the ring.
        private static char CellOf(RoundLevelScreen s, int x, int y)
        {
            if (s.Picture != null)
            {
                return s.Picture.RowsTopFirst[y][x];
            }

            RoundLevel level = s.Round;
            return level.RowsBottomFirst[level.Height - 2 - y][x + 1];
        }
    }
}
