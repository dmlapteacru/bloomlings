using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Variants;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The round levels' pieces (spec 006 contracts/presentation.md), drawn from the kit as cached <see cref="UiRaster"/>
    /// pictures: the board's fixed stone frame and solid neutral surface, material tiles without a variant icon (the
    /// material's symbol only in the symbols mode), the stream's water, the built bridge's plank and the link tube. Each marks its asset slots; the level screen only calls them.
    /// </summary>
    public static partial class Kit
    {
        private static readonly Dictionary<(TileStyle Style, TileState State, int Material, bool Symbol, string Tag), (string, Func<int, int, byte[]>)> MaterialTiles =
            new Dictionary<(TileStyle, TileState, int, bool, string), (string, Func<int, int, byte[]>)>();

        private static readonly string[] WaterKeys = MakeWater(k => RoundBoardLayout.WaterSlot + "/" + k);

        private static readonly Func<int, int, byte[]>[] WaterPictures = MakeWater<Func<int, int, byte[]>>(k => (w, h) => UiRaster.Water(w, h, k));

        private static readonly string[] WallKeys = MakeWall(k => RoundBoardLayout.WallSlot + "/" + k);

        private static readonly Func<int, int, byte[]>[] WallPictures = MakeWall<Func<int, int, byte[]>>(k => (w, h) => UiRaster.WallStone(w, h, k));

        /// <summary>
        /// A round material's tile filling the square in <paramref name="box"/> (spec 006 FR-040, FR-041, FR-047): a board
        /// cube (<see cref="RoundLook.CubeStyle"/>) or a pod's or place's tile (<see cref="RoundLook.PodStyle"/>) in the
        /// material's colour, with no variant icon, and its symbol when <paramref name="symbolsMode"/> is on.
        /// </summary>
        public static void MaterialTile(IPainter p, Box box, RoundMaterial material, TileStyle style, bool symbolsMode, TileState state = TileState.Normal)
        {
            bool symbol = symbolsMode && state != TileState.Mystery;
            p.Mark(style == TileStyle.Sticker ? "tile.candy.sticker" : "tile.candy");
            if (symbol)
            {
                p.Mark(RoundLook.SymbolOf(material));
            }

            (string key, Func<int, int, byte[]> render) = Recipe(MaterialTiles, (Style: style, State: state, Material: material.Index, Symbol: symbol, Tag: RoundLook.PaletteTag), k =>
            {
                RoundMaterial m = RoundMaterial.All[k.Material];
                Rgba color = RoundLook.ColorOf(m);
                string? mark = k.Symbol ? RoundLook.SymbolOf(m) : null;
                return ("tile.round/" + k.Style + "/" + k.State + "/" + m.Code + (k.Symbol ? "/symbol" : string.Empty) + k.Tag,
                    (w, h) => UiRaster.MaterialTile(Math.Min(w, h), color, mark, k.Style, k.State));
            });
            float s = Math.Min(box.Width, box.Height);
            if (s >= 1f)
            {
                p.Picture(key, Box.FromCenter(box.CenterX, box.CenterY, s, s), render);
            }
        }

        /// <summary>A stream cell filling <paramref name="full"/> (<c>board.water</c>), its picture by its column (<see cref="UiRaster.WaterSeed"/>).</summary>
        public static void Water(IPainter p, Box full, int x)
        {
            p.Mark(RoundBoardLayout.WaterSlot);
            int k = UiRaster.WaterSeed(x);
            p.Picture(WaterKeys[k], full, WaterPictures[k]);
        }

        /// <summary>
        /// A cell of a wall laid over the picture filling <paramref name="full"/> (<c>board.wall</c>, 17 §8 as amended on
        /// 2026-10-28), its picture by its place (<see cref="UiRaster.WallSeed"/>).
        /// </summary>
        public static void Wall(IPainter p, Box full, int x, int y)
        {
            p.Mark(RoundBoardLayout.WallSlot);
            int k = UiRaster.WallSeed(x, y);
            p.Picture(WallKeys[k], full, WallPictures[k]);
        }

        /// <summary>
        /// A bridge (<c>board.bridge</c>, <see cref="UiRaster.FootBridge"/>): a wooden footbridge with rails across its site,
        /// turned to its crossing (up, down, left or right), scaled by <paramref name="scale"/> about its middle.
        /// </summary>
        public static void BridgePlank(IPainter p, RoundBridgeSite site, float scale = 1f)
        {
            p.Mark(RoundBoardLayout.BridgeSlot);
            bool turned = Math.Abs(site.PlankDegrees) > 0.5f;
            Box plank = site.Plank;
            if (turned)
            {
                p.PushRotate(site.PlankDegrees, plank.CenterX, plank.CenterY);
            }

            Box box = Box.FromCenter(plank.CenterX, plank.CenterY, plank.Width * scale, plank.Height * scale);
            int seed = ((site.Cell % 5) + 5) % 5;
            p.Picture(BridgeKeys[seed], box, BridgePictures[seed]);
            if (turned)
            {
                p.PopTransform();
            }
        }

        /// <summary>
        /// The stone banks along the stream (<see cref="RoundBoardLayout.Banks"/>, the owner, 2026-10-31): each band in the
        /// frame's cream stone with its dark line on the water side. Draw them after the water and before the cubes.
        /// </summary>
        public static void Banks(IPainter p, RoundBoardLayout board)
        {
            if (board.Banks.Count == 0)
            {
                return;
            }

            p.Mark(RoundBoardLayout.WaterSlot);
            foreach (RoundBank bank in board.Banks)
            {
                p.FillRect(bank.Band, C.StoneTop);
            }

            foreach (RoundBank bank in board.Banks)
            {
                p.FillRect(bank.Line, C.StoneLine);
            }
        }

        private static readonly string[] BridgeKeys = { "board.bridge/0", "board.bridge/1", "board.bridge/2", "board.bridge/3", "board.bridge/4" };

        private static readonly Func<int, int, byte[]>[] BridgePictures =
        {
            (w, h) => UiRaster.FootBridge(w, h, 0), (w, h) => UiRaster.FootBridge(w, h, 1), (w, h) => UiRaster.FootBridge(w, h, 2),
            (w, h) => UiRaster.FootBridge(w, h, 3), (w, h) => UiRaster.FootBridge(w, h, 4),
        };

        /// <summary>
        /// A link tube (<c>pod.link.tube</c>, spec 006 FR-043): its picture upright in its box, turned about its middle. Draw
        /// every tube before the pods and places it joins, so it never lies over a pod.
        /// </summary>
        public static void LinkTubePicture(IPainter p, LinkTubeShape tube)
        {
            p.Mark(LinkTube.Slot);
            if (tube.Length < 1f)
            {
                return;
            }

            bool turned = Math.Abs(tube.Degrees) > 0.5f;
            Box box = tube.Box;
            if (turned)
            {
                p.PushRotate(tube.Degrees, box.CenterX, box.CenterY);
            }

            p.Picture(tube.PictureKey, box, tube.Picture);
            if (turned)
            {
                p.PopTransform();
            }
        }

        private static readonly Dictionary<(int Material, RoundPodLook Look, bool Symbol, bool Grey, string Tag), (string, Func<int, int, byte[]>)> RoundPods =
            new Dictionary<(int, RoundPodLook, bool, bool, string), (string, Func<int, int, byte[]>)>();

        private static readonly Dictionary<(int Material, bool Symbol, string Look, string Tag), (string, Func<int, int, byte[]>)> BoardCubes =
            new Dictionary<(int, bool, string, string), (string, Func<int, int, byte[]>)>();

        private static readonly Dictionary<string, BoardCubeLook> CubeLooks = new Dictionary<string, BoardCubeLook>();

        /// <summary>
        /// A round board's cube (spec 006 FR-064, the owner's "like Colony Flow" of 2026-10-28) in its picture box
        /// <paramref name="box"/> (<see cref="RoundBoardLayout.CubeBox"/>: a column wide, a row's pitch and the front face
        /// tall): the oblique cube in the material's colour (<see cref="UiRaster.BoardCube"/>), its symbol on its top in the
        /// symbols mode. Draw the far rows first: a nearer cube hides the front of the one behind it.
        /// </summary>
        public static void BoardCube(IPainter p, Box box, RoundMaterial material, bool symbolsMode) => BoardCube(p, box, material, symbolsMode, BoardCubeLook.Default);

        /// <summary><see cref="BoardCube(IPainter, Box, RoundMaterial, bool)"/> in the board's cube look (<see cref="RoundBoardLayout.Look"/>).</summary>
        public static void BoardCube(IPainter p, Box box, RoundMaterial material, bool symbolsMode, BoardCubeLook look)
        {
            p.Mark("tile.candy");
            if (symbolsMode)
            {
                p.Mark(RoundLook.SymbolOf(material));
            }

            CubeLooks[look.Key] = look;
            (string key, Func<int, int, byte[]> render) = Recipe(BoardCubes, (Material: material.Index, Symbol: symbolsMode, Look: look.Key, Tag: RoundLook.PaletteTag), k =>
            {
                RoundMaterial m = RoundMaterial.All[k.Material];
                Rgba color = RoundLook.ColorOf(m);
                string? mark = k.Symbol ? RoundLook.SymbolOf(m) : null;
                BoardCubeLook shown = CubeLooks[k.Look];
                return (UiRaster.BoardCubeKey(m.Code, k.Symbol, shown) + k.Tag, (w, h) => UiRaster.BoardCube(w, h, color, mark, shown));
            });
            p.Picture(key, box, render);
        }

        /// <summary>
        /// A hidden cell's cube (17 §8 «Скрытые клетки», spec 006 FR-066) in its picture box <paramref name="box"/>
        /// (<see cref="RoundBoardLayout.CubeBox"/>): the board's oblique cube in the hidden pod's neutral grey with its white
        /// "?" marks (<see cref="UiRaster.HiddenBoardCube"/>), never a symbol.
        /// </summary>
        public static void HiddenCube(IPainter p, Box box) => HiddenCube(p, box, BoardCubeLook.Default);

        /// <summary><see cref="HiddenCube(IPainter, Box)"/> in the board's cube look (<see cref="RoundBoardLayout.Look"/>).</summary>
        public static void HiddenCube(IPainter p, Box box, BoardCubeLook look)
        {
            p.Mark(RoundLook.HiddenCellSlot);
            p.Mark("tile.mystery");
            if (look.Key.Length == 0)
            {
                p.Picture(UiRaster.HiddenBoardCubeKey, box, (w, h) => UiRaster.HiddenBoardCube(w, h));
            }
            else
            {
                p.Picture(UiRaster.HiddenBoardCubeKeyOf(look), box, (w, h) => UiRaster.HiddenBoardCube(w, h, look));
            }
        }

        /// <summary>A hidden cell's side face in <paramref name="box"/>, in the hidden pod's grey (<see cref="UiRaster.SideFace"/>).</summary>
        public static void HiddenSideFace(IPainter p, Box box, bool left, float topShare)
        {
            if (box.Width < 0.5f)
            {
                return;
            }

            p.Mark(RoundLook.SideSlot);
            float share = (float)Math.Round(topShare * 100f) / 100f;
            p.Picture(UiRaster.HiddenSideFaceKey(left, share), box, (w, h) => UiRaster.SideFace(w, h, RoundLook.HiddenPodColor, left, share));
        }

        private static readonly Dictionary<(char Code, bool Left, int Top, bool Grey, string Tag), (string, Func<int, int, byte[]>)> SideFaces =
            new Dictionary<(char, bool, int, bool, string), (string, Func<int, int, byte[]>)>();

        /// <summary>
        /// A cube's side face in <paramref name="box"/> (<c>pod.cube.side</c>, constitution 1.2.0 VII, <see cref="UiRaster.SideFace"/>):
        /// <paramref name="material"/> null is a hidden pod's; <paramref name="topShare"/> of it stands beside the top face.
        /// Draw it before its cube.
        /// </summary>
        public static void SideFace(IPainter p, Box box, RoundMaterial? material, bool left, float topShare, bool grey = false)
        {
            if (box.Width < 0.5f)
            {
                return;
            }

            p.Mark(RoundLook.SideSlot);
            int top = (int)Math.Round(topShare * 100f);
            (string key, Func<int, int, byte[]> render) = Recipe(SideFaces, (Code: material?.Code ?? '?', Left: left, Top: top, Grey: grey, Tag: RoundLook.PaletteTag), k =>
            {
                Rgba color = k.Code == '?' ? DesignTokens.Colors.TileMystery : RoundLook.ColorOf(k.Code);
                if (k.Grey)
                {
                    color = color.Grey();
                }

                float share = k.Top / 100f;
                return (UiRaster.SideFaceKey(k.Code, k.Left, share, k.Grey) + k.Tag, (w, h) => UiRaster.SideFace(w, h, color, k.Left, share));
            });
            p.Picture(key, box, render);
        }

        /// <summary>
        /// A round pod's cube picture filling the square in <paramref name="box"/> (<see cref="UiRaster.PodCube"/>,
        /// <c>pod.cube</c>): <paramref name="material"/> null is the hidden "?" cube; <paramref name="grey"/> greys it. Pods have
        /// no side face (the owner, 2026-10-31; the board's cubes keep theirs).
        /// </summary>
        public static void PodCubePicture(IPainter p, Box box, RoundMaterial? material, RoundPodLook look, bool symbolsMode, bool grey = false)
        {
            p.Mark(RoundLook.PodCubeSlot);
            bool hidden = material == null;
            bool symbol = symbolsMode && !hidden;
            if (hidden)
            {
                p.Mark("pod.state.mystery");
            }
            else if (symbol)
            {
                p.Mark(RoundLook.SymbolOf(material!));
            }

            (string key, Func<int, int, byte[]> render) = Recipe(RoundPods, (Material: material?.Index ?? -1, Look: look, Symbol: symbol, Grey: grey, Tag: RoundLook.PaletteTag), k =>
            {
                RoundMaterial m = RoundMaterial.All[Math.Max(0, k.Material)];
                Rgba color = k.Grey ? RoundLook.ColorOf(m).Grey() : RoundLook.ColorOf(m);
                string? mark = k.Symbol ? RoundLook.SymbolOf(m) : null;
                bool none = k.Material < 0;
                return (UiRaster.PodCubeKey(m.Code, none, k.Look, k.Symbol, k.Grey) + k.Tag, (w, h) => UiRaster.PodCube(Math.Min(w, h), color, mark, none, k.Look));
            });
            float s = Math.Min(box.Width, box.Height);
            p.Picture(key, Box.FromCenter(box.CenterX, box.CenterY, s, s), render);
        }

        /// <summary>
        /// A round pod's cube in a place, in flight or on a card (spec 006 FR-064): the top row's cube without its outline
        /// filling the square in <paramref name="box"/>, its number big in the middle of its top when <paramref name="count"/>
        /// is given (no corner count). While it waits (<paramref name="stuck"/>: work left, none in reach) it keeps its colour,
        /// paler with its number half clear, as the columns' waiting pods (the owner, 2026-10-31: no neutral grey).
        /// </summary>
        public static void PlacedCube(IPainter p, Box box, RoundMaterial material, int? count, bool stuck, bool symbolsMode)
        {
            PodCubePicture(p, box, material, stuck ? RoundPodLook.Waiting : RoundPodLook.Placed, symbolsMode);
            if (count.HasValue)
            {
                CubeCount(p, PodChip.Cube(box, stuck).Count, count.Value, stuck);
            }
        }

        /// <summary>
        /// A round board's solid neutral surface filling <paramref name="box"/> (<c>board.surface</c>, the owner's board of
        /// 2026-10-28): one cached picture a size (<see cref="UiRaster.BoardSurface"/>), corners rounded by
        /// <paramref name="radius"/> pixels. Nothing is drawn per cell under the picture.
        /// </summary>
        public static void BoardSurface(IPainter p, Box box, float radius)
        {
            p.Mark(RoundBoardLayout.SurfaceSlot);
            float share = (float)Math.Round(radius / Math.Max(1f, Math.Min(box.Width, box.Height)), 4);
            p.Picture(RoundBoardLayout.SurfaceSlot + "/" + share.ToString(System.Globalization.CultureInfo.InvariantCulture), box, (w, h) => UiRaster.BoardSurface(w, h, share));
        }

        /// <summary>
        /// A round level's fixed board (the owner's board of 2026-10-28): the stone frame round <see cref="RoundBoardLayout.Surface"/>
        /// at the frame's unit, so it is the same thickness on every level, then the neutral surface inside it.
        /// </summary>
        public static void RoundBoardFrame(IPainter p, RoundBoardLayout board)
        {
            StoneBorder(p, board.Surface, board.Unit);
            BoardSurface(p, board.Surface, board.Unit * RoundBoardLayout.SurfaceRadius);
        }

        /// <summary>
        /// A round level's pod in <paramref name="chip"/> (spec 006 FR-064, contracts/presentation.md; the owner's pods of
        /// 2026-10-28, as Colony Flow's): no frame or box round it, one oblique cube (<see cref="UiRaster.PodCube"/>,
        /// <c>pod.cube</c>) in the material's colour, the top row's in a white outline, a waiting pod's
        /// (<paramref name="waiting"/>, rows 2 and 3) barely lighter on a flatter base with its number half clear, the
        /// material's symbol small on its top in the symbols mode, and its number big in the middle of its top
        /// (<see cref="PodChip.Cube"/>, <see cref="PodChip.CubeCountLook"/>); a hidden pod (<paramref name="material"/> null)
        /// is the neutral "?" cube with no number until it reveals (FR-007). A pressed pod sinks a little. Returns its box.
        /// </summary>
        public static Box RoundPod(IPainter p, PodChip chip, RoundMaterial? material, int count, PodLook look, bool waiting, bool symbolsMode)
        {
            float sink = look == PodLook.Pressed ? chip.Frame.Height * 0.04f : 0f;
            Box cube = chip.Frame.Offset(0f, sink);
            PodCubePicture(p, cube, material, waiting ? RoundPodLook.Waiting : RoundPodLook.Top, symbolsMode);
            if (material != null)
            {
                CubeCount(p, chip.Count.Offset(0f, sink), count, waiting);
            }

            return cube;
        }

        /// <summary>
        /// A pod cube's count (<c>pod.count</c>, FR-064): the pods' count look of before (<see cref="PodChip.CubeCountLook"/>),
        /// filling <paramref name="area"/>'s height; <paramref name="stuck"/> a stuck place's dimmed count, as before.
        /// </summary>
        public static void CubeCount(IPainter p, Box area, int count, bool waiting, bool stuck = false)
        {
            p.Mark("pod.count");
            p.Mark("font.shop");
            TextLook look = stuck ? PodChip.CountLook(true) : PodChip.CubeCountLook(waiting);
            p.Text(count.ToString(System.Globalization.CultureInfo.InvariantCulture), area.CenterX, area.CenterY, GameplaySkin.PodCount, look.FillTop, area.Width, area.Height / p.U(GameplaySkin.PodCount.Size), look);
        }

        /// <summary>
        /// A link tube (<see cref="LinkTubePicture"/>) whose length is rounded up to whole steps of 8 px about its middle, so
        /// a tube between sliding pods reuses its cached picture instead of rendering a new length every frame (its ends tuck
        /// under the pods, which hide the step).
        /// </summary>
        public static void LinkTubeStepped(IPainter p, LinkTubeShape tube)
        {
            float length = tube.Length;
            if (length < 1f)
            {
                p.Mark(LinkTube.Slot);
                return;
            }

            float stepped = (float)Math.Ceiling(length / 8f) * 8f;
            float k = stepped / length / 2f;
            (float mx, float my) = tube.Middle;
            float dx = (tube.End.X - tube.Start.X) * k;
            float dy = (tube.End.Y - tube.Start.Y) * k;
            LinkTubePicture(p, new LinkTubeShape((mx - dx, my - dy), tube.StartColor, (mx + dx, my + dy), tube.EndColor, (float)Math.Round(tube.Thickness), tube.StartCollar, tube.EndCollar, tube.Coupling));
        }

        /// <summary>
        /// The glow round a pod that has just revealed (<c>pod.reveal.glow</c>, spec 006 FR-045): soft rings of the garden's
        /// glow round <paramref name="frame"/> at <paramref name="strength"/> (<see cref="RoundLook.RevealGlow"/>).
        /// </summary>
        public static void RevealGlow(IPainter p, Box frame, float strength)
        {
            if (strength <= 0f)
            {
                return;
            }

            p.Mark(RoundLook.RevealGlowSlot);
            float s = Math.Min(frame.Width, frame.Height);
            float radius = s * 0.22f;
            for (int ring = 3; ring >= 1; ring--)
            {
                float grow = s * 0.14f * ring / 3f;
                p.FillRound(frame.Inset(-grow), radius + grow, DesignTokens.Colors.GardenGlow.WithAlpha(0.3f * strength));
            }

            p.StrokeRound(frame.Inset(-s * 0.03f), radius + (s * 0.03f), s * 0.035f, DesignTokens.Colors.GardenGlow.WithAlpha(strength));
        }

        /// <summary>
        /// A closed latch's hero (17 §8, spec 006 FR-068; the owner's look of 2026-11-02, <c>pod.round.padlock</c>) in the pod's
        /// place <paramref name="place"/>, where the pod it holds is not drawn: the hero of that pod's colour
        /// <paramref name="family"/> (<see cref="RoundLook.LatchFamily"/>; Twig for a hidden pod) in his stock look (the
        /// owner's modular V2 frame, <see cref="Visuals.Hero"/>)
        /// standing on a soft contact shadow (<see cref="RoundLook.HeroCell"/>, <see cref="RoundLook.HeroShadow"/>), holding the
        /// padlock in front of his belly (<see cref="RoundLook.HeroLock"/>, its body <paramref name="body"/>, <paramref name="pips"/>),
        /// his hands drawn again over its sides (<see cref="RoundLook.HeroHands"/>); in rows 2 and 3 (<paramref name="waiting"/>)
        /// lightened as the waiting pods. While it opens (<paramref name="since"/> ≥ 0) the shackle springs open and the padlock
        /// drops (<see cref="RoundLook.PadlockOpen"/>) and he steps aside toward <paramref name="side"/> and fades
        /// (<see cref="RoundLook.HeroStep"/>), the pod behind him.
        /// </summary>
        public static void LatchHero(IPainter p, Box place, Family family, Rgba body, int pips, float since, int side, bool waiting)
        {
            p.Mark(RoundLook.PadlockSlot);
            Box cell = RoundLook.HeroCell(place);
            (float hx, float hy, float ha) = RoundLook.HeroStep(since, side);
            Box hero = cell.Offset(hx * place.Width, -hy * place.Height);
            float veil = waiting ? RoundLook.HeroWaitingVeil : 0f;
            if (ha > 0f)
            {
                p.PushAlpha(ha);
                p.Picture(UiRaster.SoftOvalKey, RoundLook.HeroShadow(hero), (w, h) => UiRaster.SoftOval(w, h));
                LatchFigure(p, hero, family, veil);
                p.PopAlpha();
            }

            Box padlock = RoundLook.HeroLock(cell, family);
            float s = padlock.Width;
            (bool open, float drop, float scale, float alpha) = RoundLook.PadlockOpen(since);
            if (alpha > 0f)
            {
                Rgba face = waiting ? RoundLook.WaitingColor(body) : body;
                p.PushAlpha(alpha);
                p.PushTransform(0f, drop * s, scale, padlock.CenterX, padlock.CenterY);
                p.Picture(UiRaster.PadlockKey(face, pips, open), padlock, (w, h) => UiRaster.Padlock(Math.Min(w, h), face, pips, open));
                p.PopTransform();
                p.PopAlpha();
            }

            if (ha > 0f && since < RoundLook.PadlockDropAt)
            {
                // his hands over the padlock's sides: the hero again, clipped to a disc round each hand
                (Box left, Box right) = RoundLook.HeroHands(hero, family);
                p.PushAlpha(ha);
                foreach (Box hand in new[] { left, right })
                {
                    p.PushClipRound(hand, hand.Width / 2f);
                    LatchFigure(p, hero, family, veil);
                    p.PopClip();
                }

                p.PopAlpha();
            }
        }

        /// <summary>
        /// <paramref name="family"/>'s hero in his cell <paramref name="cell"/> (<see cref="Visuals.Hero"/>),
        /// then <paramref name="veil"/> of white over his base layer (the waiting rows' lightening).
        /// </summary>
        private static void LatchFigure(IPainter p, Box cell, Family family, float veil)
        {
            Visuals.Hero(p, cell, family);
            HeroFrame layer = StockHeroArt.Front(family);
            if (veil > 0f)
            {
                string name = PainterBase.HeroMotionPrefix + layer.Name;
                if (p.HasSprite(name))
                {
                    p.SpriteTint(name, HeroMotion.PictureBox(cell, layer), Rgba.White.WithAlpha(veil));
                }
            }
        }

        /// <summary>
        /// A latch's key (<c>board.round.key</c>) standing upright in its picture box <paramref name="box"/>
        /// (<see cref="RoundLook.KeyBox"/>), in <paramref name="metal"/> with <paramref name="pips"/>, turned to
        /// <paramref name="scaleX"/> (<see cref="RoundLook.KeySpin"/>: squashed about its upright axis, mirrored on its back half,
        /// which is drawn in the darker <see cref="RoundLook.KeyBack"/>).
        /// </summary>
        public static void UprightKey(IPainter p, Box box, Rgba metal, int pips, float scaleX, bool back)
        {
            p.Mark(RoundLook.KeySlot);
            Rgba m = back ? RoundLook.KeyBack(metal) : metal;
            p.PushSquash(scaleX, 1f, box.CenterX, box.CenterY);
            p.Picture(UiRaster.UprightKeyKey(m, pips), box, (w, h) => UiRaster.UprightKey(w, h, m, pips));
            p.PopTransform();
        }

        /// <summary>
        /// A closed latch's key over its cell <paramref name="cell"/> on the board surface <paramref name="surface"/> at
        /// <paramref name="seconds"/> of display time: its soft shadow on the cell, the key upright over it hovering, bobbing
        /// (<see cref="RoundLook.KeyBob"/>) and turning (<see cref="RoundLook.KeyTurns"/>).
        /// </summary>
        public static void WaitingKey(IPainter p, Box cell, Box? surface, Rgba metal, int pips, float seconds)
        {
            float rise = RoundLook.KeyBob(seconds);
            Box shadow = RoundLook.KeyShadow(cell, surface);
            p.PushTransform(0f, 0f, RoundLook.KeyShadowScale(rise), shadow.CenterX, shadow.CenterY);
            p.Picture(UiRaster.SoftOvalKey, shadow, (w, h) => UiRaster.SoftOval(w, h));
            p.PopTransform();
            (float sx, bool back) = RoundLook.KeySpin(RoundLook.KeyTurns(seconds));
            UprightKey(p, RoundLook.KeyBox(cell, surface).Offset(0f, -rise * cell.Width), metal, pips, sx, back);
        }

        /// <summary>
        /// An opening latch's key <paramref name="since"/> seconds after its <c>latchOpen</c> (<see cref="RoundLook.KeyFlight"/>):
        /// from its rest box on the board <paramref name="from"/> into the keyhole of the padlock <paramref name="padlock"/>
        /// (its turn <paramref name="turns"/> when the opening began), then its quarter turn and the click's ring
        /// (<see cref="RoundLook.KeyClick"/>). The picture keeps <paramref name="from"/>'s size, moved and scaled.
        /// </summary>
        public static void FlyingKey(IPainter p, Box from, Box padlock, Rgba metal, int pips, float since, float turns)
        {
            Box to = RoundLook.KeyInHole(padlock, pips);
            (Box box, float sx, bool back, float alpha) = RoundLook.KeyFlight(since, from, to, turns);
            if (alpha > 0f)
            {
                p.PushAlpha(alpha);
                p.PushTransform(box.CenterX - from.CenterX, box.CenterY - from.CenterY, box.Height / Math.Max(1f, from.Height), from.CenterX, from.CenterY);
                UprightKey(p, from, metal, pips, sx, back);
                p.PopTransform();
                p.PopAlpha();
            }

            (float ring, float ringAlpha) = RoundLook.KeyClick(since);
            if (ringAlpha > 0f)
            {
                (float kx, float ky) = RoundLook.Keyhole(padlock, pips);
                p.StrokeCircle(kx, ky, ring * padlock.Width, Math.Max(1.5f, padlock.Width * 0.05f), C.GardenGlow.WithAlpha(ringAlpha));
            }
        }

        private static T[] MakeWall<T>(Func<int, T> make)
        {
            var items = new T[UiRaster.WallVariants];
            for (int k = 0; k < items.Length; k++)
            {
                items[k] = make(k);
            }

            return items;
        }

        private static T[] MakeWater<T>(Func<int, T> make)
        {
            var items = new T[UiRaster.WaterVariants];
            for (int k = 0; k < items.Length; k++)
            {
                items[k] = make(k);
            }

            return items;
        }
    }
}
