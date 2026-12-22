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
            public float At, Vu, Vv;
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

        private readonly Dictionary<int, int> _designs = new Dictionary<int, int>();

        /// <summary>Whether a hit's break is drawn as pieces cut from the item (what breaks, in sight), not as the debris' shards.</summary>
        public static bool Cuts(in PhysicsHit hit) =>
            hit.Broke && !SlingshotPhysicsDebris.IsLanding(PhysicsItems.Of(hit.Kind).Break) && !SlingshotPhysicsLook.BehindTable(hit.X, hit.Y, hit.Z);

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

            IReadOnlyList<PhysicsHit> hits = game.Hits;
            for (int h = 0; h < hits.Count; h++)
            {
                PhysicsHit hit = hits[h];
                float since = game.Time - hit.At;
                if (!Cuts(hit) || since < 0f || since > VolumeShards.Seconds)
                {
                    continue;
                }

                int at = Find(hit.Id, hit.At);
                if (at < 0)
                {
                    int design = _designs.TryGetValue(hit.Id, out int worn) ? worn : SlingshotPhysicsSkins.Design(hit.Kind, hit.Id), damage = PhysicsItems.Of(hit.Kind).Hits - 1;
                    var item = new VolumeItem(hit.Kind, hit.X, hit.Y, hit.Z, hit.Rotation, hit.Span, damage, damage, design: design, id: hit.Id);
                    VolumeShards shards = _spare.Count > 0 ? _spare.Pop() : new VolumeShards(SlingshotPhysicsVolumeArt.Look);
                    shards.Cut(item, hit.Id);
                    float vv = (hit.Vy * PitchCos) + (hit.Vz * PitchSin);
                    _shown.Add(new Shown { Id = hit.Id, At = hit.At, Vu = hit.Vx, Vv = vv, Item = item, Shards = shards });
                    at = _shown.Count - 1;
                }

                Shown entry = _shown[at];
                entry.Seen = true;
                _shown[at] = entry;
            }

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
            VolumeDrawList pieces = shown.Shards.At(_now - shown.At, shown.Vu, shown.Vv);
            if (pieces.Count > 0)
            {
                _painter.Mark("ui.minigame.debris");
                SlingshotPhysicsVolumeArt.Paint(_painter, pieces, _view);
            }
        }

        private static readonly float PitchCos = (float)Math.Cos(PhysicsView.Pitch), PitchSin = (float)Math.Sin(PhysicsView.Pitch);
    }
}
