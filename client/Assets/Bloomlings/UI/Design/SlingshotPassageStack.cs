using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>One load of the next table's things (<see cref="SlingshotPassageStack"/>): which of the three, on which table, where its foot is and how far it reaches on the page (px), and when it lands.</summary>
    public readonly struct SlingshotPassageLoad
    {
        public SlingshotPassageLoad(int beat, int table, float left, float right, float foot, float landsAt)
        {
            Beat = beat;
            Table = table;
            Left = left;
            Right = right;
            Foot = foot;
            LandsAt = landsAt;
        }

        public int Beat { get; }

        public int Table { get; }

        public float Left { get; }

        public float Right { get; }

        public float Foot { get; }

        public float LandsAt { get; }
    }

    /// <summary>
    /// The next table's things as they fall in at the end of the passage (<see cref="SlingshotPassage"/>), engine-free: cut into three loads by how high
    /// they stand, whatever the table (<see cref="Split"/>), each falling as one, squashing as it lands, and what is under it giving a little.
    /// Two tables get loads of their own, the second a breath later, unless something lies across both.
    /// </summary>
    public sealed class SlingshotPassageStack
    {
        /// <summary>The loads of a table.</summary>
        public const int Beats = 3;

        /// <summary>How much later the second table's loads land.</summary>
        public const float SecondLate = 0.022f;

        private readonly SlingshotPassageLoad[] _loads;
        private readonly float[] _ground;
        private readonly float _high;

        /// <summary><paramref name="loads"/> as they fall; <paramref name="ground"/> each table's foot on the page (y, px), and <paramref name="high"/> how far over the page's top a load starts (px).</summary>
        public SlingshotPassageStack(SlingshotPassageLoad[] loads, float[] ground, float high)
        {
            _loads = loads;
            _ground = ground;
            _high = high;
        }

        public IReadOnlyList<SlingshotPassageLoad> Loads => _loads;

        /// <summary>
        /// Which load each thing falls with: <paramref name="heights"/> how high each stands over its table, <paramref name="tables"/> which table (all
        /// one when something lies across two). What carries stands lower than what it carries, so it never comes later.
        /// </summary>
        public static int[] Split(IReadOnlyList<float> heights, IReadOnlyList<int> tables)
        {
            var beats = new int[heights.Count];
            for (int i = 0; i < beats.Length; i++)
            {
                float most = 0f;
                for (int j = 0; j < beats.Length; j++)
                {
                    if (tables[j] == tables[i])
                    {
                        most = Math.Max(most, heights[j]);
                    }
                }

                beats[i] = Math.Min(Beats - 1, (int)(Beats * Math.Max(0f, heights[i]) / (most + 0.02f)));
            }

            return beats;
        }

        /// <summary>
        /// The drawing order cut into as few pictures as it takes, each of one load: <paramref name="keys"/> whose each drawing is, <paramref name="boxes"/>
        /// its box (four numbers each: left, low, right, high). A drawing joins the earliest picture of its load that nothing drawn before it and
        /// lying over it stands behind, so the pictures one after another draw the very same scene. The pictures: their load, and their drawings in order.
        /// </summary>
        public static List<(int Key, int[] Drawings)> Pictures(IReadOnlyList<int> keys, IReadOnlyList<float> boxes)
        {
            var parts = new List<(int Key, List<int> List)>();
            for (int i = 0; i < keys.Count; i++)
            {
                int at = -1;
                for (int k = parts.Count - 1; k >= 0; k--)
                {
                    if (parts[k].Key == keys[i])
                    {
                        at = k;
                    }

                    if (Over(boxes, parts[k].List, i))
                    {
                        break;
                    }
                }

                if (at < 0)
                {
                    at = parts.Count;
                    parts.Add((keys[i], new List<int>()));
                }

                parts[at].List.Add(i);
            }

            var pictures = new List<(int, int[])>(parts.Count);
            foreach ((int key, List<int> list) in parts)
            {
                pictures.Add((key, list.ToArray()));
            }

            return pictures;
        }

        private static bool Over(IReadOnlyList<float> boxes, List<int> list, int i)
        {
            float l = boxes[i * 4], b = boxes[(i * 4) + 1], r = boxes[(i * 4) + 2], t = boxes[(i * 4) + 3];
            for (int n = 0; n < list.Count; n++)
            {
                int o = list[n] * 4;
                if (boxes[o] < r && boxes[o + 2] > l && boxes[o + 1] < t && boxes[o + 3] > b)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>How the load <paramref name="i"/> lies at <paramref name="p"/>: how far from its place (px down), and how much it is squashed about its foot (0 not at all); false before it falls.</summary>
        public bool Load(int i, float p, out float down, out float squash)
        {
            SlingshotPassageLoad o = _loads[i];
            float t = p - o.LandsAt, u = SlingshotPassage.Span(p, o.LandsAt - SlingshotPassage.LoadFor, SlingshotPassage.LoadFor);
            down = 0f;
            squash = Own(t, o.Beat);
            if (u <= 0f)
            {
                return false;
            }

            if (t < 0f)
            {
                down = -(o.Foot + _high) * (1f - ((0.22f * u) + (0.78f * u * u)));
                return true;
            }

            squash += Give(p, o.Table, o.Beat);
            down = Table(o.Table, p) * (_ground[o.Table] - o.Foot);
            for (int k = 0; k < _loads.Length; k++)
            {
                SlingshotPassageLoad under = _loads[k];
                if (under.Table == o.Table && under.Beat < o.Beat)
                {
                    down += (Own(p - under.LandsAt, under.Beat) + Give(p, o.Table, under.Beat)) * (under.Foot - Over(under));
                }
            }

            return true;
        }

        /// <summary>When the first load of table <paramref name="table"/> lands (the first of all where one load lies across both).</summary>
        public float FirstLandsAt(int table)
        {
            float own = float.MaxValue, any = float.MaxValue;
            for (int k = 0; k < _loads.Length; k++)
            {
                any = Math.Min(any, _loads[k].LandsAt);
                own = _loads[k].Table == table ? Math.Min(own, _loads[k].LandsAt) : own;
            }

            return own < float.MaxValue ? own : any;
        }

        /// <summary>How much table <paramref name="table"/> gives under its loads at <paramref name="p"/>: a share of its height, about its foot.</summary>
        public float Table(int table, float p) => Give(p, table, -1) * 0.4f;

        /// <summary>The foot of what stands on a load.</summary>
        private float Over(in SlingshotPassageLoad under)
        {
            float foot = float.MinValue;
            int beat = int.MaxValue;
            for (int k = 0; k < _loads.Length; k++)
            {
                if (_loads[k].Table == under.Table && _loads[k].Beat > under.Beat && _loads[k].Beat < beat)
                {
                    (foot, beat) = (_loads[k].Foot, _loads[k].Beat);
                }
            }

            return beat == int.MaxValue ? under.Foot : foot;
        }

        /// <summary>A load's own squash <paramref name="t"/> seconds after it landed; a little stretch before.</summary>
        private static float Own(float t, int beat) => t < 0f
            ? -0.05f * SlingshotPassage.Clamp((t + 0.16f) / 0.12f)
            : SlingshotPassage.Ring(t, 0.095f - (0.012f * beat), 12f, 36f) - (0.05f * (float)Math.Exp(-32f * t));

        /// <summary>What a table's loads over <paramref name="beat"/> press into what is under them.</summary>
        private float Give(float p, int table, int beat)
        {
            float e = 0f;
            for (int k = 0; k < _loads.Length; k++)
            {
                if (_loads[k].Table == table && _loads[k].Beat > beat)
                {
                    e += SlingshotPassage.Ring(p - _loads[k].LandsAt, 0.045f - (0.008f * _loads[k].Beat), 12f, 36f);
                }
            }

            return e;
        }
    }
}
