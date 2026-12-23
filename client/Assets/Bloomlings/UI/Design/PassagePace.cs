using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// How fast a mini-game's passage plays (the owner's word of 2026-12-23, from the phone: "the passages' animations should be a bit
    /// smoother, a bit slower, or it ripples a lot, whoosh, whoosh"). A passage is drawn from its own clock, on which its motions, their
    /// springs and the bits they throw belong together; this says how many real seconds each second of that clock takes, moment by moment, changing
    /// evenly between the moments named, so that a big motion may be slowed more than a pause without anything in it jerking.
    /// </summary>
    public sealed class PassagePace
    {
        private readonly float[] _at;
        private readonly float[] _slow;
        private readonly float[] _real;

        /// <param name="moments">Moments of the passage's clock, the first at 0, each with how many real seconds one second of the clock takes there; the last pace holds on.</param>
        public PassagePace(params (float At, float Slow)[] moments)
        {
            if (moments.Length == 0 || moments[0].At != 0f)
            {
                throw new ArgumentException("A pace begins at the passage's own nought.", nameof(moments));
            }

            (_at, _slow, _real) = (new float[moments.Length], new float[moments.Length], new float[moments.Length]);
            for (int i = 0; i < moments.Length; i++)
            {
                (_at[i], _slow[i]) = moments[i];
                if (_slow[i] < 0.2f || (i > 0 && _at[i] <= _at[i - 1]))
                {
                    throw new ArgumentException("The moments come one after another, each with a pace.", nameof(moments));
                }

                _real[i] = i == 0 ? 0f : _real[i - 1] + ((_at[i] - _at[i - 1]) * (_slow[i] + _slow[i - 1]) / 2f);
            }
        }

        /// <summary>The real seconds from the passage's beginning to moment <paramref name="t"/> of its own clock (before it the two run alike).</summary>
        public float Real(float t)
        {
            if (t <= 0f)
            {
                return t;
            }

            int i = Part(_at, t);
            float d = t - _at[i];
            return _real[i] + (d * _slow[i]) + (d * d * Gain(i) / 2f);
        }

        /// <summary>The passage's own clock <paramref name="real"/> seconds after its beginning.</summary>
        public float Own(float real)
        {
            if (real <= 0f)
            {
                return real;
            }

            int i = Part(_real, real);
            float d = real - _real[i], a = Gain(i), b = _slow[i];
            return _at[i] + (Math.Abs(a) < 1e-4f ? d / b : 2f * d / (b + (float)Math.Sqrt(Math.Max(0f, (b * b) + (2f * a * d)))));
        }

        /// <summary>How many real seconds a second of the passage's clock takes at its moment <paramref name="t"/>.</summary>
        public float Slow(float t)
        {
            int i = Part(_at, Math.Max(0f, t));
            return _slow[i] + (Math.Max(0f, t - _at[i]) * Gain(i));
        }

        /// <summary>How fast the pace changes after moment <paramref name="i"/>: not at all after the last.</summary>
        private float Gain(int i) => i + 1 < _at.Length ? (_slow[i + 1] - _slow[i]) / (_at[i + 1] - _at[i]) : 0f;

        private static int Part(float[] line, float v)
        {
            int i = 0;
            while (i + 1 < line.Length && v >= line[i + 1])
            {
                i++;
            }

            return i;
        }
    }
}
