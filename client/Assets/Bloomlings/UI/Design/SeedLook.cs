using System;
using System.Collections.Generic;
using System.Globalization;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Variants;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>What a <see cref="SeedItem"/> shows: a picture of <see cref="SeedLook.Picture"/>, or one of the host's own things (a cube with its number, Bloom).</summary>
    public enum SeedPiece
    {
        /// <summary>The green bed behind a column the new pod may be planted in, two leaves at its top.</summary>
        Bed,

        /// <summary>The same bed's light while the player chooses.</summary>
        BedLight,

        /// <summary>The sprout's stem and leaf on the pod it grows on.</summary>
        Stem,

        /// <summary>The white rim and soft shadow under the new pod while it is no column's.</summary>
        Rim,

        /// <summary>The dashed outline of the new pod where it may stand.</summary>
        Dashes,

        /// <summary>The ring of the tap that plants it.</summary>
        Ring,

        /// <summary>A dot of light as it has grown.</summary>
        Spark,

        /// <summary>A leaf thrown up as it lands.</summary>
        Leaf,

        /// <summary>The new pod's cube with its number, small on its stem or held (the host's place cube).</summary>
        Cube,

        /// <summary>The new pod where it may stand: a waiting pod's cube with its number (the host's).</summary>
        Ghost,

        /// <summary>The new pod on top of its column (the host's top pod).</summary>
        Pod,

        /// <summary>Bloom in her stock look (the host's).</summary>
        Hero,

        /// <summary>Bloom again inside the round windows of her hands (<see cref="RoundLook.HeroHands"/>), over the pod she holds.</summary>
        Hands,
    }

    /// <summary>The tray's layers a seed is drawn in.</summary>
    public enum SeedLayer
    {
        /// <summary>Behind the places' panel: Bloom.</summary>
        Behind,

        /// <summary>Under the columns' pods: the beds.</summary>
        Under,

        /// <summary>Over the tray: the new pod in her hands, where it may stand, and its way there.</summary>
        Over,
    }

    /// <summary>One thing to draw of a seed now: <see cref="Piece"/> stretched to <see cref="Box"/>, turned by <see cref="Turn"/> degrees clockwise about its middle, at <see cref="Alpha"/>.</summary>
    public readonly struct SeedItem
    {
        public SeedItem(SeedPiece piece, Box box, float alpha = 1f, float turn = 0f)
        {
            Piece = piece;
            Box = box;
            Alpha = alpha;
            Turn = turn;
        }

        public SeedPiece Piece { get; }

        public Box Box { get; }

        public float Alpha { get; }

        public float Turn { get; }
    }

    /// <summary>Where a seed is in its story: seconds since each of its moments, negative before them.</summary>
    public readonly struct SeedMoment
    {
        public SeedMoment(float freed, float choice, float planted, int side, Box? from, float aside, float rise)
        {
            Freed = freed;
            Choice = choice;
            Planted = planted;
            Side = side;
            From = from;
            Aside = aside;
            Rise = rise;
        }

        /// <summary>Since the sprout left its pod for Bloom's hands.</summary>
        public float Freed { get; }

        /// <summary>Since the player may plant it.</summary>
        public float Choice { get; }

        /// <summary>Since it was planted.</summary>
        public float Planted { get; }

        /// <summary>The column it was planted in: 0 the left of its two, 1 the right.</summary>
        public int Side { get; }

        /// <summary>The cube of the pod it left, or null: then it comes up with Bloom.</summary>
        public Box? From { get; }

        /// <summary>1 while it waits beside Bloom, whose hands hold another, 0 in her hands.</summary>
        public float Aside { get; }

        /// <summary>How far Bloom stands up from behind the places, 0–1.</summary>
        public float Rise { get; }
    }

    /// <summary>
    /// Bloom's seed in the tray (rules 17 §8 «Bloom Семечко», spec 006 FR-074; the owner's look A of 2026-12-28, «Берём росток и
    /// грядки»): the pod it grows on carries a sprout, a small cube of the new pod's colour with its number on a stem, and the
    /// two columns it may be planted in stand on green beds from the level's start. When that pod leaves its place the sprout hops into
    /// the hands of Bloom, who comes up behind the places; when all its work is done the game waits, the new pod grows, the two
    /// columns make room and show it pale in a dashed outline where it may stand. A tap plants it: it flies over in an arc and settles
    /// with a few leaves, the other column closes up and Bloom goes down.
    /// <para>Everything is a list of <see cref="SeedItem"/>s made each frame, the same for both builds: small still pictures made
    /// once at their rest size (<see cref="Picture"/>, <see cref="RestOf"/>), only moved, turned, scaled and faded, and the host's cubes
    /// and Bloom.</para>
    /// </summary>
    public sealed class SeedLook
    {
        /// <summary>The asset slot, and the pictures' key prefix.</summary>
        public const string Slot = "pod.seed";

        public const float HopSeconds = RoundAnimator.SeedHopUs / 1_000_000f;

        public const float FlySeconds = RoundAnimator.SeedFlyUs / 1_000_000f;

        public const float SettleSeconds = RoundAnimator.SeedSettleUs / 1_000_000f;

        /// <summary>How long the new pod takes to grow in Bloom's hands as the planting opens.</summary>
        public const float GrowSeconds = 0.45f;

        /// <summary>How long Bloom takes to come up, and to go down again.</summary>
        public const float RiseSeconds = 0.4f, SinkSeconds = 0.35f;

        // The new pod's side in pod cubes: on its stem, in Bloom's hands while its pod still works, and grown.
        private const float OnStem = 0.54f, InHands = 0.62f, Grown = 0.8f;

        private const int Sparks = 10, Leaves = 6;

        private readonly Box[] _tops = new Box[2];
        private readonly Box[] _beds = new Box[2];
        private readonly Box _cell;
        private readonly Box _aside;
        private readonly float _full;
        private readonly string _geometry;
        private readonly Dictionary<SeedPiece, (string, Func<int, int, byte[]>)> _made = new Dictionary<SeedPiece, (string, Func<int, int, byte[]>)>();

        /// <summary>
        /// The seed whose new pod of <paramref name="material"/> with <paramref name="count"/> may stand on the pod places
        /// <paramref name="left"/> and <paramref name="right"/> (its columns' top rows), their beds reaching down to
        /// <paramref name="bottom"/>; Bloom's cell is <paramref name="cell"/> when she stands up, and nothing of her shows below
        /// <paramref name="floor"/>.
        /// </summary>
        public SeedLook(int index, int material, int count, Box left, Box right, float bottom, Box cell, float floor, Box? aside = null)
        {
            Index = index;
            Material = material;
            Count = count;
            Floor = floor;
            Box[] places = { left, right };
            for (int i = 0; i < 2; i++)
            {
                float w = places[i].Width;
                _tops[i] = PodChip.Cube(places[i]).Frame;
                _beds[i] = new Box(places[i].Left - (w * 0.15f), places[i].Top - (w * 0.13f), places[i].Right + (w * 0.15f), bottom + (w * 0.13f));
            }

            _full = _tops[0].Width;
            _cell = cell;
            _aside = aside ?? Held(1f);
            _geometry = _full.ToString("0.#", CultureInfo.InvariantCulture) + "x" + _beds[0].Height.ToString("0.#", CultureInfo.InvariantCulture);
        }

        /// <summary>The seed's index in <see cref="RoundLevel.Seeds"/>.</summary>
        public int Index { get; }

        /// <summary>The new pod's material (<see cref="RoundMaterial.Index"/>) and number.</summary>
        public int Material { get; }

        public int Count { get; }

        /// <summary>The line nothing of Bloom shows below (the places' panel stands before her).</summary>
        public float Floor { get; }

        /// <summary>The bed of its left (0) or right (1) column: all of it takes the tap that plants.</summary>
        public Box Bed(int side) => _beds[side];

        /// <summary>The seeds of <paramref name="level"/> laid out in <paramref name="r"/>.</summary>
        public static List<SeedLook> For(ReferenceGameplayRegions r, RoundLevel level)
        {
            var looks = new List<SeedLook>();
            for (int i = 0; i < level.Seeds.Count; i++)
            {
                RoundSeed seed = level.Seeds[i];
                RoundPod child = level.Pods[seed.Child];
                Box slot = r.Slots[0], last = r.Slots[r.Slots.Count - 1];
                float size = slot.Height * 1.72f;
                Box panel = GameplaySkin.SlotPanel(r);
                Box cell = RoundLook.HeroCell(Box.FromCenter(last.CenterX - (slot.Width * 0.1f), slot.Top - (size * 0.2f), size, size));
                Box left = r.Pod(seed.Columns[0], 0), right = r.Pod(seed.Columns[1], 0);
                float cube = PodChip.Cube(left).Frame.Width, waits = cube * InHands;
                var aside = Box.FromCenter(cell.CenterX - (cube * 1.15f), panel.Top - (waits * 0.5f), waits, waits);
                looks.Add(new SeedLook(i, RoundMaterial.IndexOf(child.Code), child.Count, left, right, r.Pod(seed.Columns[0], r.PodRows - 1).Bottom, cell, panel.CenterY, aside));
            }

            return looks;
        }

        // ---- The seed's times ----

        /// <summary>Where seed <see cref="Index"/> is in its story as <paramref name="a"/> shows it, its pod having stood in one of <paramref name="places"/>.</summary>
        public SeedMoment Moment(RoundAnimator a, IReadOnlyList<Box> places)
        {
            int place = a.SeedPlace(Index), column = a.SeedColumn(Index);
            Box? from = place >= 0 && place < places.Count ? ReferenceGameplayRegions.SlotTile(places[place]) : (Box?)null;
            float choice = a.SeedWaits(Index) ? a.SecondsSince(a.SeedChoiceAt(Index)) : -1f;
            return new SeedMoment(a.SecondsSince(a.SeedFreedAt(Index)), choice, a.SecondsSince(a.SeedPlantedAt(Index)),
                column >= 0 && column == a.Level.Seeds[Index].Columns[1] ? 1 : 0, from, Aside(a, Index), Rise(a));
        }

        /// <summary>1 while <paramref name="seed"/>'s new pod waits beside Bloom for the one in her hands to be planted, then down to 0 as it comes into them.</summary>
        private static float Aside(RoundAnimator a, int seed)
        {
            long freed = a.SeedFreedAt(seed);
            for (int i = 0; i < a.SeedCount; i++)
            {
                long other = a.SeedFreedAt(i), planted = a.SeedPlantedAt(i);
                if (i != seed && planted > freed && (other < freed || (other == freed && i < seed)))
                {
                    return planted >= RoundAnimator.NotYet ? 1f : 1f - Motion.Glide(a.SecondsSince(planted), FlySeconds, SettleSeconds * 0.9f);
                }
            }

            return 0f;
        }

        /// <summary>
        /// How far Bloom stands up from behind the places: she comes up as a sprout leaves its pod, with a small spring, stays while
        /// there is one to plant, and goes down once the last one has landed.
        /// </summary>
        public static float Rise(RoundAnimator a)
        {
            float rise = 0f;
            for (int k = 0; k < a.SeedCount; k++)
            {
                long from = a.SeedFreedAt(k), planted = a.SeedPlantedAt(k);
                if (from > a.Now)
                {
                    continue;
                }

                // Up already for one that came before and was still there.
                for (int again = 0; again < a.SeedCount; again++)
                {
                    for (int i = 0; i < a.SeedCount; i++)
                    {
                        if (a.SeedFreedAt(i) < from && a.SeedPlantedAt(i) >= from)
                        {
                            from = a.SeedFreedAt(i);
                        }
                    }
                }

                float up = Motion.Back(Motion.Clamp01(a.SecondsSince(from) / RiseSeconds), 1.2f);
                float down = planted >= RoundAnimator.NotYet ? 0f : Motion.Glide(a.SecondsSince(planted), FlySeconds + 0.1f, SinkSeconds);
                rise = Math.Max(rise, up * (1f - down));
            }

            return rise;
        }

        // ---- What is drawn ----

        /// <summary>The sprout on the pod it still grows on, whose cube is drawn in <paramref name="cube"/> (in its column, on its way, in its place).</summary>
        public void OnPod(Box cube, List<SeedItem> into)
        {
            float w = cube.Width;
            into.Add(new SeedItem(SeedPiece.Stem, Box.FromCenter(cube.CenterX, cube.Top, w * StemSide, w * StemSide)));
            Token(into, StemToken(cube), 1f);
        }

        /// <summary>
        /// The beds under the columns of <paramref name="looks"/>, one a column whichever seeds it waits for: marked from the
        /// level's start until the capsule stands, brighter while the player chooses.
        /// </summary>
        public static void Beds(IReadOnlyList<SeedLook> looks, IReadOnlyList<SeedMoment> moments, List<SeedItem> into)
        {
            for (int i = 0; i < looks.Count; i++)
            {
                for (int side = 0; side < 2; side++)
                {
                    Box bed = looks[i]._beds[side];
                    float alpha = 0f, light = 0f;
                    bool drawn = false;
                    for (int k = 0; k < looks.Count; k++)
                    {
                        for (int s = 0; s < 2; s++)
                        {
                            if (Math.Abs(looks[k]._beds[s].Left - bed.Left) < 0.5f)
                            {
                                drawn |= k < i || (k == i && s < side);
                                SeedMoment m = moments[k];
                                alpha = Math.Max(alpha, m.Planted < 0f ? 1f : 1f - Motion.Clamp01((m.Planted - FlySeconds) / SettleSeconds));
                                light = Math.Max(light, m.Choice < 0f ? 0f : Motion.Clamp01(m.Choice / 0.3f) * (0.55f + (0.45f * Beat(m.Choice))));
                            }
                        }
                    }

                    if (drawn || alpha <= 0f)
                    {
                        continue;
                    }

                    (float w, float h) = looks[i].RestOf(SeedPiece.Bed);
                    Box box = Box.FromCenter(bed.CenterX, bed.CenterY, w, h);
                    into.Add(new SeedItem(SeedPiece.Bed, box, alpha));
                    if (light > 0f)
                    {
                        into.Add(new SeedItem(SeedPiece.BedLight, box, light * alpha));
                    }
                }
            }
        }

        /// <summary>Bloom behind the places: her whole cell, to be cut at <see cref="Floor"/>.</summary>
        public void Hero(in SeedMoment m, List<SeedItem> into)
        {
            if (m.Rise > 0.001f)
            {
                into.Add(new SeedItem(SeedPiece.Hero, Cell(m)));
            }
        }

        /// <summary>Everything of this seed over the tray at <paramref name="m"/>, in drawing order.</summary>
        public void Over(in SeedMoment m, List<SeedItem> into)
        {
            if (m.Freed < 0f || m.Planted >= FlySeconds + SettleSeconds)
            {
                return;
            }

            if (m.Choice >= 0f || m.Planted >= 0f)
            {
                Ghosts(m, into);
            }

            if (m.Planted < 0f)
            {
                Waiting(m, into);
            }
            else
            {
                Planting(m, into);
            }
        }

        /// <summary>The two places it may stand in: pale, in a dashed outline, breathing; the one not chosen goes at the tap, the other as it lands.</summary>
        private void Ghosts(in SeedMoment m, List<SeedItem> into)
        {
            for (int side = 0; side < 2; side++)
            {
                float alpha = m.Planted < 0f
                    ? Motion.Glide(m.Choice, 0.25f, 0.3f)
                    : 1f - Motion.Clamp01((m.Planted - (side == m.Side ? FlySeconds * 0.75f : 0f)) / 0.2f);
                if (alpha <= 0f)
                {
                    continue;
                }

                float beat = m.Planted < 0f ? Beat(m.Choice) : 0.5f;
                Box top = _tops[side];
                into.Add(new SeedItem(SeedPiece.Ghost, top, alpha * (0.72f + (0.2f * beat))));
                (float w, float h) = RestOf(SeedPiece.Dashes);
                float k = 1f + (0.03f * beat);
                into.Add(new SeedItem(SeedPiece.Dashes, Box.FromCenter(top.CenterX, top.CenterY, w * k, h * k), alpha));
            }
        }

        /// <summary>From its pod into Bloom's hands, small there, and grown once it may be planted.</summary>
        private void Waiting(in SeedMoment m, List<SeedItem> into)
        {
            float hop = Motion.Clamp01(m.Freed / HopSeconds), grown = m.Choice < 0f ? 0f : Motion.Clamp01(m.Choice / GrowSeconds);
            Box hands = Mix(Held(m.Rise), _aside, m.Aside);
            Box at = hands;
            if (m.From is { } from && hop < 1f)
            {
                // To where she will hold it, not after her while she comes up.
                at = Mix(StemToken(from), Mix(Held(1f), _aside, m.Aside), Motion.Smooth(hop)).Offset(0f, -(float)Math.Sin(hop * Math.PI) * _full * 0.6f);
            }

            if (grown > 0f)
            {
                float size = Motion.Mix(InHands, Grown, Motion.Back(grown)) * _full;
                at = Box.FromCenter(at.CenterX, at.Bottom - (at.Height * 0.5f) - (grown * _full * 0.1f), size, size);
            }

            if (grown > 0f && grown < 1f)
            {
                for (int i = 0; i < Sparks; i++)
                {
                    double angle = (i * Math.PI * 2.0 / Sparks) + 0.2;
                    float far = at.Width * (0.5f + (0.55f * Motion.Smooth(grown)));
                    Put(into, SeedPiece.Spark, at.CenterX + ((float)Math.Cos(angle) * far), at.CenterY + ((float)Math.Sin(angle) * far), 1f - grown, 1f - (grown * 0.5f));
                }
            }

            Token(into, at, 1f);
            if (m.Aside <= 0.001f && hop >= 1f)
            {
                into.Add(new SeedItem(SeedPiece.Hands, Cell(m)));
            }
        }

        /// <summary>From Bloom's hands to its column's top in an arc, then a soft landing with a few leaves.</summary>
        private void Planting(in SeedMoment m, List<SeedItem> into)
        {
            Box top = _tops[m.Side];
            float ring = m.Planted / 0.4f;
            if (ring < 1f)
            {
                Put(into, SeedPiece.Ring, top.CenterX, top.CenterY, 0.22f + (0.78f * Motion.Smooth(ring)), 0.9f * (1f - ring));
            }

            float fly = Motion.Clamp01(m.Planted / FlySeconds);
            if (fly < 1f)
            {
                Box hands = Mix(Held(1f), _aside, m.Aside);
                float size = Grown * _full;
                Box from = Box.FromCenter(hands.CenterX, hands.CenterY - (_full * 0.1f), size, size);
                Token(into, Mix(from, top, Motion.Smooth(fly)).Offset(0f, -(float)Math.Sin(fly * Math.PI) * _full * 1.25f), 1f);
                return;
            }

            float land = Motion.Clamp01((m.Planted - FlySeconds) / SettleSeconds);
            float wide = 1f + (0.14f * (float)Math.Sin(land * Math.PI * 2f) * (1f - land)), w = top.Width * wide, h = top.Height / wide;
            into.Add(new SeedItem(SeedPiece.Pod, new Box(top.CenterX - (w * 0.5f), top.Bottom - h, top.CenterX + (w * 0.5f), top.Bottom)));
            for (int i = 0; i < Leaves && land < 1f; i++)
            {
                double angle = Math.PI + (Math.PI * (i + 0.5) / Leaves);
                float far = _full * (0.45f + (0.5f * Motion.Smooth(land)));
                Put(into, SeedPiece.Leaf, top.CenterX + ((float)Math.Cos(angle) * far), top.CenterY + ((float)Math.Sin(angle) * far) + (land * land * _full * 0.3f),
                    1f - (0.4f * land), 1f - (land * land), ((float)(angle * 180.0 / Math.PI)) + 90f + (land * 40f * (i < Leaves / 2 ? -1f : 1f)));
            }
        }

        private static float Beat(float seconds) => 0.5f + (0.5f * (float)Math.Sin(seconds * 4.2f));

        private void Token(List<SeedItem> into, Box cube, float alpha)
        {
            (float w, float h) = RestOf(SeedPiece.Rim);
            float k = cube.Width / _full;
            into.Add(new SeedItem(SeedPiece.Rim, Box.FromCenter(cube.CenterX, cube.CenterY, w * k, h * k), alpha));
            into.Add(new SeedItem(SeedPiece.Cube, cube, alpha));
        }

        private void Put(List<SeedItem> into, SeedPiece piece, float x, float y, float scale, float alpha, float turn = 0f)
        {
            (float w, float h) = RestOf(piece);
            into.Add(new SeedItem(piece, Box.FromCenter(x, y, w * scale, h * scale), alpha, turn));
        }

        /// <summary>The small cube on its stem: over the pod's top right corner.</summary>
        private static Box StemToken(Box cube)
        {
            float t = cube.Width * OnStem;
            return Box.FromCenter(cube.Right + (cube.Width * 0.02f), cube.Top + (cube.Height * 0.04f), t, t);
        }

        /// <summary>Bloom's cell now: under the places' edge while she is down, a small jump as she throws the pod.</summary>
        private Box Cell(in SeedMoment m)
        {
            float jump = m.Planted >= 0f && m.Aside <= 0f ? Motion.Bump(m.Planted, 0f, FlySeconds) : 0f;
            return _cell.Offset(0f, ((1f - m.Rise) * _cell.Height * 0.93f) - (jump * _full * 0.14f));
        }

        /// <summary>The pod in her hands before it has grown, when she stands up by <paramref name="rise"/>.</summary>
        private Box Held(float rise)
        {
            Box belly = RoundLook.HeroLock(_cell, Family.Bloom);
            float size = _full * InHands;
            return Box.FromCenter(belly.CenterX, belly.CenterY + (_cell.Height * 0.055f) + (belly.Height * 0.08f) + ((1f - rise) * _cell.Height * 0.93f), size, size);
        }

        private static Box Mix(Box a, Box b, float k) =>
            new Box(Motion.Mix(a.Left, b.Left, k), Motion.Mix(a.Top, b.Top, k), Motion.Mix(a.Right, b.Right, k), Motion.Mix(a.Bottom, b.Bottom, k));

        // ---- The pictures ----

        // The stem's square about the middle of the pod's top edge, and the margins round the rim, in pod cubes.
        private const float StemSide = 1.1f, RimSide = 1.3f, DashSide = 1.14f, RingSide = 1.9f, SparkSide = 0.14f, LeafSide = 0.34f;

        /// <summary>The pictures of a seed, all asked for with the tray.</summary>
        public static readonly SeedPiece[] Pictures =
        {
            SeedPiece.Bed, SeedPiece.Stem, SeedPiece.Rim, SeedPiece.BedLight, SeedPiece.Dashes, SeedPiece.Ring, SeedPiece.Spark, SeedPiece.Leaf,
        };

        /// <summary>How many of <see cref="Pictures"/>, from the first, show from the level's start.</summary>
        public const int Resting = 3;

        /// <summary>The size a picture is made at; the host's cubes at a pod's size.</summary>
        public (float Width, float Height) RestOf(SeedPiece piece)
        {
            float u = _full;
            switch (piece)
            {
                case SeedPiece.Bed:
                case SeedPiece.BedLight:
                    return (_beds[0].Width + (u * 0.08f), _beds[0].Height + (u * 0.4f));
                case SeedPiece.Stem:
                    return (u * StemSide, u * StemSide);
                case SeedPiece.Rim:
                    return (u * RimSide, u * RimSide);
                case SeedPiece.Dashes:
                    return (u * DashSide, u * DashSide);
                case SeedPiece.Ring:
                    return (u * RingSide, u * RingSide);
                case SeedPiece.Spark:
                    return (u * SparkSide, u * SparkSide);
                case SeedPiece.Leaf:
                    return (u * LeafSide, u * LeafSide);
                default:
                    return (u, u);
            }
        }

        /// <summary>A picture's cache key and renderer (straight RGBA of the size the painter asks for, at <see cref="RestOf"/> or near it).</summary>
        public (string Key, Func<int, int, byte[]> Render) Picture(SeedPiece piece)
        {
            if (!_made.TryGetValue(piece, out (string, Func<int, int, byte[]>) made))
            {
                (float w, float h) = RestOf(piece);
                Box at = Box.FromCenter(0f, 0f, w, h);
                float u = _full, bw = _beds[0].Width, bh = _beds[0].Height;
                Action<IVectorCanvas> draw = piece switch
                {
                    SeedPiece.Bed => cv => SeedArt.DrawBed(cv, bw, bh, u),
                    SeedPiece.BedLight => cv => SeedArt.DrawBedLight(cv, bw, bh, u),
                    SeedPiece.Stem => cv => SeedArt.DrawStem(cv, u),
                    SeedPiece.Rim => cv => SeedArt.DrawRim(cv, u),
                    SeedPiece.Dashes => cv => SeedArt.DrawDashes(cv, u),
                    SeedPiece.Ring => cv => cv.DrawCircle(0f, 0f, u * 0.9f, VPaint.Line(Rgba.White, u * 0.07f)),
                    SeedPiece.Spark => cv => cv.DrawCircle(0f, 0f, u * 0.06f, VPaint.Fill(SeedArt.Light)),
                    SeedPiece.Leaf => cv => SeedArt.DrawLeaf(cv, u),
                    _ => throw new ArgumentOutOfRangeException(nameof(piece), piece, "the host's own piece"),
                };
                made = (Slot + "/" + piece.ToString().ToLowerInvariant() + "/" + _geometry, (pw, ph) => WellLook.Raster(at, pw, ph, draw));
                _made[piece] = made;
            }

            return made;
        }
    }

    /// <summary>The drawing of the seed's still pictures (<see cref="SeedLook"/>), each about (0, 0), <c>u</c> a pod cube's side; lit from the upper left.</summary>
    public static class SeedArt
    {
        public static readonly Rgba Light = new Rgba(255, 238, 150);

        private static readonly Rgba Soil = new Rgba(150, 214, 96);
        private static readonly Rgba Edge = new Rgba(214, 246, 150);
        private static readonly Rgba StemDark = new Rgba(44, 104, 40);
        private static readonly Rgba StemLight = new Rgba(124, 196, 72);
        private static readonly Rgba Night = new Rgba(20, 30, 30);

        /// <summary>A soft green strip <paramref name="w"/> × <paramref name="h"/> with a light edge, two leaves at the middle of its top.</summary>
        public static void DrawBed(IVectorCanvas cv, float w, float h, float u)
        {
            cv.DrawPath(Strip(w, h, u), VPaint.Fill(Soil.WithAlpha(0.44f)));
            cv.DrawPath(Strip(w, h, u), VPaint.Line(Edge.WithAlpha(0.88f), u * 0.035f));
            float y = (h * -0.5f) + (u * 0.02f);
            BudArt.OneLeaf(cv, new VPoint(0f, y), new VPoint(-u * 0.25f, y - (u * 0.13f)), u * 0.075f, 0.12f, u * 0.12f);
            BudArt.OneLeaf(cv, new VPoint(0f, y), new VPoint(u * 0.25f, y - (u * 0.13f)), u * 0.075f, -0.12f, u * 0.12f);
        }

        /// <summary>The bed's light: laid over it by its beat.</summary>
        public static void DrawBedLight(IVectorCanvas cv, float w, float h, float u)
        {
            cv.DrawPath(Strip(w, h, u), VPaint.Fill(Edge.WithAlpha(0.22f)));
            cv.DrawPath(Strip(w, h, u), VPaint.Line(Rgba.White.WithAlpha(0.95f), u * 0.05f));
        }

        /// <summary>The stem from the middle of the pod's top edge to the small cube at its corner, with a leaf to the other side.</summary>
        public static void DrawStem(IVectorCanvas cv, float u)
        {
            float x = -u * 0.1f, y = u * 0.05f;
            VPath Stem() => new VPath().MoveTo(x, y).CubicTo(x + (u * 0.02f), y - (u * 0.2f), x + (u * 0.16f), y - (u * 0.24f), u * 0.33f, -u * 0.02f);
            cv.DrawPath(Stem(), VPaint.Line(StemDark, u * 0.1f));
            cv.DrawPath(Stem(), VPaint.Line(StemLight, u * 0.055f));
            BudArt.OneLeaf(cv, new VPoint(x + (u * 0.01f), y - (u * 0.03f)), new VPoint(x - (u * 0.34f), y - (u * 0.17f)), u * 0.1f, 0.14f, u * 0.14f);
        }

        /// <summary>The white rim round a cube and its soft shadow.</summary>
        public static void DrawRim(IVectorCanvas cv, float u)
        {
            float half = u * 0.54f, r = u * 0.24f;
            cv.DrawPath(new VPath().AddRoundRect(-half, -half + (u * 0.07f), half, half + (u * 0.07f), r, r), VPaint.Fill(Night.WithAlpha(0.34f)).Blurred(VBlur.Normal, u * 0.03f));
            cv.DrawPath(new VPath().AddRoundRect(-half, -half, half, half, r, r), VPaint.Fill(Rgba.White));
        }

        /// <summary>A dashed white outline round a cube.</summary>
        public static void DrawDashes(IVectorCanvas cv, float u)
        {
            float half = u * 0.53f, r = u * 0.2f, straight = 2f * (half - r), arc = (float)Math.PI * 0.5f * r, side = straight + arc, whole = 4f * side;
            const int Dashes = 20;
            VPaint line = VPaint.Line(Rgba.White, u * 0.04f);
            for (int i = 0; i < Dashes; i++)
            {
                var dash = new VPath();
                for (int k = 0; k <= 4; k++)
                {
                    VPoint p = Around((whole * (i + (0.13f * k)) / Dashes) % whole);
                    dash = k == 0 ? dash.MoveTo(p) : dash.LineTo(p);
                }

                cv.DrawPath(dash, line);
            }

            // The point the given way round, from the top edge's left end clockwise.
            VPoint Around(float way)
            {
                int turn = (int)(way / side);
                float d = way - (turn * side), x, y;
                if (d <= straight)
                {
                    (x, y) = (-half + r + d, -half);
                }
                else
                {
                    double a = (d - straight) / r;
                    (x, y) = (half - r + ((float)Math.Sin(a) * r), -half + r - ((float)Math.Cos(a) * r));
                }

                for (int i = 0; i < turn; i++)
                {
                    (x, y) = (-y, x);
                }

                return new VPoint(x, y);
            }
        }

        /// <summary>A leaf standing up, thrown as the pod lands.</summary>
        public static void DrawLeaf(IVectorCanvas cv, float u) =>
            BudArt.OneLeaf(cv, new VPoint(0f, u * 0.1f), new VPoint(0f, -u * 0.1f), u * 0.055f, 0.1f, u * 0.09f);

        private static VPath Strip(float w, float h, float u) => new VPath().AddRoundRect(w * -0.5f, h * -0.5f, w * 0.5f, h * 0.5f, u * 0.24f, u * 0.24f);
    }
}
