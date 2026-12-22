using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The breaks on Slingshot+'s page (<see cref="SlingshotFormsTable"/>: jars, bottles, cups, plates, vases, apples, pots, honey
    /// pots; <see cref="SlingshotFormsYard"/>: crates, planks, birdhouses, kegs, bricks): each break in sight is cut once into pieces of the thing as it was drawn
    /// (<see cref="VolumeShards"/>, a jar's label and lid on them) and, for the breaks' time, set into the
    /// scene's drawing order where it stood (<see cref="VolumeRenderer.AddAnchor"/>), so pieces of a jar that held up a slab
    /// stay under it. The page keeps one, beside its renderer; the cuts are reused.
    /// </summary>
    public sealed class SlingshotPhysicsBreaks
    {
        /// <summary>The anchors' tags: past the free solids' (the table's and the acorn's, under 32).</summary>
        public const int FirstTag = 64;

        private readonly List<Shown> _shown = new List<Shown>();
        private readonly Stack<VolumeShards> _spare = new Stack<VolumeShards>();
        private readonly List<(VolumeShards Shards, VolumeItem Item)> _toCut = new List<(VolumeShards, VolumeItem)>();
        private IPainter? _painter;
        private VolumeViewport _view;
        private float _now;

        public SlingshotPhysicsBreaks()
        {
            Anchor = Draw;
        }

        /// <summary>What <see cref="SlingshotPhysicsVolumeArt.Paint"/> calls at an anchor: the pieces of that break.</summary>
        public Action<int> Anchor { get; }

        private struct Shown
        {
            public int Id;
            public float At, Vu, Vv, Floor;
            public VolumeItem Item;
            public VolumeShards Shards;
            public bool Seen;
        }

        /// <summary>
        /// The design a piece of the game wears (<see cref="SlingshotFormsTable.Design(in PhysicsPlacement, IReadOnlyList{PhysicsPlacement})"/>), worked out once
        /// as its table is set, so it stays the same when what stood on it is gone, and its pieces are cut from the very same look.
        /// </summary>
        public int Design(SlingshotPhysicsGame game, PhysicsItem item)
        {
            if (!ReferenceEquals(game, _designed))
            {
                // Another round counts its things from the first again.
                _designs.Clear();
                _designed = game;
            }

            if (!_designs.TryGetValue(item.Id, out int design))
            {
                if (_designs.Count > 512)
                {
                    _designs.Clear();
                }

                _designs[item.Id] = design = Design(item.Placed, item.Id, game.Stages[game.Stage].Placements);
            }

            return design;
        }

        /// <summary>The design of a stage's piece with the id it gets as the stage is set: a jar's owner pictures, another thing's look and whether it stands open.</summary>
        public static int Design(in PhysicsPlacement piece, int id, IReadOnlyList<PhysicsPlacement> stage) =>
            piece.Kind == PhysicsItemKind.Jar ? SlingshotPhysicsSkins.Design(SlingshotPhysicsSkins.Theme, SlingshotFormsTable.Look(piece, stage), SlingshotPhysicsSkins.ThemeLid(id))
            : SlingshotFormsTable.Design(piece, stage);

        /// <summary>A stage's things as they will stand on it, for what is made ahead (<see cref="SlingshotPhysicsVolumeArt.Prepare"/>), their ids from <paramref name="firstId"/> on; none past the last stage.</summary>
        public static List<VolumeItem> Things(IReadOnlyList<PhysicsStage> stages, int stage, int firstId)
        {
            var things = new List<VolumeItem>();
            for (int i = 0; stage < stages.Count && i < stages[stage].Placements.Count; i++)
            {
                PhysicsPlacement piece = stages[stage].Placements[i];
                things.Add(new VolumeItem(piece.Kind, 0f, 0f, 0f, PhysicsRotation.Identity, piece.Span, design: Design(piece, firstId + i, stages[stage].Placements), id: firstId + i));
            }

            return things;
        }

        private readonly Dictionary<int, int> _designs = new Dictionary<int, int>();
        private SlingshotPhysicsGame? _designed;

        /// <summary>Whether a hit's break is drawn as pieces cut from the item (what breaks, wherever: a table's top hides them as it does the item), not as the debris' shards.</summary>
        public static bool Cuts(in PhysicsHit hit) =>
            hit.Broke && !SlingshotPhysicsDebris.IsLanding(PhysicsItems.Of(hit.Kind).Break);

        /// <summary>
        /// The breaks of the game's shot still showing, each cut once (seeded by its item's id) and anchored in the renderer
        /// being filled; the ones over are let go.
        /// </summary>
        public void Add(VolumeRenderer renderer, SlingshotPhysicsGame game)
        {
            for (int i = 0; i < _shown.Count; i++)
            {
                Shown shown = _shown[i];
                shown.Seen = false;
                _shown[i] = shown;
            }

            // The shots' breaks on the table, then those under it on the ground, then what the shots just before these broke.
            IReadOnlyList<PhysicsHit> hits = game.Hits, ground = game.GroundHits, earlier = game.EarlierHits;
            for (int h = 0; h < hits.Count + ground.Count + earlier.Count; h++)
            {
                PhysicsHit hit = h < hits.Count ? hits[h] : h < hits.Count + ground.Count ? ground[h - hits.Count] : earlier[h - hits.Count - ground.Count];
                float since = game.Time - hit.At;
                if (!Cuts(hit) || since < 0f || since > VolumeShards.LyingSeconds)
                {
                    continue;
                }

                float floor = FloorUnder(game, hit);
                if (float.IsInfinity(floor) && since > VolumeShards.Seconds)
                {
                    continue;
                }

                int at = Find(hit.Id, hit.At);
                if (at < 0)
                {
                    int design = _designs.TryGetValue(hit.Id, out int worn) ? worn : SlingshotPhysicsSkins.Design(hit.Kind, hit.Id), damage = PhysicsItems.Of(hit.Kind).Hits - 1;
                    var item = new VolumeItem(hit.Kind, hit.X, hit.Y, hit.Z, hit.Rotation, hit.Span, damage, damage, design: design, id: hit.Id);
                    VolumeShards shards = _spare.Count > 0 ? _spare.Pop() : new VolumeShards(SlingshotPhysicsVolumeArt.Look);
                    _toCut.Add((shards, item));
                    float vv = (hit.Vy * PitchCos) + (hit.Vz * PitchSin);
                    _shown.Add(new Shown { Id = hit.Id, At = hit.At, Vu = hit.Vx, Vv = vv, Floor = floor, Item = item, Shards = shards });
                    at = _shown.Count - 1;
                }

                Shown entry = _shown[at];
                entry.Seen = true;
                _shown[at] = entry;
            }

            // A chain breaks several at once: each cut is its own work, so they go on several cores.
            if (_toCut.Count == 1)
            {
                _toCut[0].Shards.Cut(_toCut[0].Item, _toCut[0].Item.Id);
            }
            else if (_toCut.Count > 1)
            {
                System.Threading.Tasks.Parallel.ForEach(_toCut, cut => cut.Shards.Cut(cut.Item, cut.Item.Id));
            }

            _toCut.Clear();

            // The breaks over (or of an earlier shot) give their cuts back for the next ones; then each one showing takes its
            // place in the order, tagged by where it is in the list.
            for (int i = _shown.Count - 1; i >= 0; i--)
            {
                if (!_shown[i].Seen)
                {
                    _spare.Push(_shown[i].Shards);
                    _shown.RemoveAt(i);
                }
            }

            for (int i = 0; i < _shown.Count; i++)
            {
                renderer.AddAnchor(_shown[i].Item, FirstTag + i);
            }
        }

        /// <summary>
        /// How far under a broken thing's middle (V, down) its pieces come to lie: on the ground, or on the table's top when it broke low over it;
        /// infinity: what breaks high up in a building falls in among it and fades.
        /// </summary>
        private static float FloorUnder(SlingshotPhysicsGame game, in PhysicsHit hit)
        {
            float v = PhysicsView.Project(hit.X, hit.Y, hit.Z).V;
            if (hit.Cause == PhysicsBreakCause.Ground)
            {
                return v - PhysicsView.Project(hit.X, PhysicsView.FloorY, hit.Z).V;
            }

            foreach (PhysicsBoard board in game.Boards)
            {
                if (board.Over(hit.X, hit.Z) && hit.Y > board.Y && hit.Y < board.Y + LowOnTable)
                {
                    return v - PhysicsView.Project(hit.X, board.Y, hit.Z).V;
                }
            }

            return float.PositiveInfinity;
        }

        /// <summary>How high over its table a thing may break (cells) for its pieces to be followed down to the top.</summary>
        private const float LowOnTable = 0.7f;

        /// <summary>Where the pieces are painted this frame: the page's painter and view, and the game's clock.</summary>
        public void Begin(IPainter p, VolumeViewport view, float now)
        {
            _painter = p;
            _view = view;
            _now = now;
        }

        private int Find(int id, float at)
        {
            for (int i = 0; i < _shown.Count; i++)
            {
                if (_shown[i].Id == id && _shown[i].At == at)
                {
                    return i;
                }
            }

            return -1;
        }

        private void Draw(int tag)
        {
            int at = tag - FirstTag;
            if (_painter == null || at < 0 || at >= _shown.Count)
            {
                return;
            }

            Shown shown = _shown[at];
            VolumeDrawList pieces = shown.Shards.At(_now - shown.At, shown.Vu, shown.Vv, shown.Floor);
            if (pieces.Count > 0)
            {
                _painter.Mark("ui.minigame.debris");
                SlingshotPhysicsVolumeArt.Paint(_painter, pieces, _view);
            }
        }

        private static readonly float PitchCos = (float)Math.Cos(PhysicsView.Pitch), PitchSin = (float)Math.Sin(PhysicsView.Pitch);
    }
}
