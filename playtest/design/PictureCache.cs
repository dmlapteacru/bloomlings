using System;
using System.Collections.Generic;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The painters' cache of rendered <see cref="IPainter.Picture"/> bitmaps, keyed by (key, width, height) without building
    /// a string per draw. It is bounded by bytes, least recently used first: at the start of each frame
    /// (<see cref="NextFrame"/>), while the cache holds more than its budget, the pictures that were not drawn in the last two
    /// frames are dropped, the oldest first, and handed to the dispose action. A picture drawn in this frame or the two
    /// before it is never dropped, so nothing on screen renders again mid-animation. Engine-free; one thread.
    /// </summary>
    public sealed class PictureCache<T>
        where T : class
    {
        private readonly Dictionary<(string Key, int Width, int Height), Entry> _entries = new Dictionary<(string, int, int), Entry>();
        private readonly List<KeyValuePair<(string Key, int Width, int Height), Entry>> _old = new List<KeyValuePair<(string, int, int), Entry>>();
        private readonly Dictionary<string, List<(int Width, int Height)>> _sizes = new Dictionary<string, List<(int, int)>>(StringComparer.Ordinal);
        private readonly Action<T> _dispose;
        private long _frame;

        public PictureCache(long budgetBytes, Action<T> dispose)
        {
            BudgetBytes = budgetBytes;
            _dispose = dispose;
        }

        /// <summary>How many bytes of pictures the cache keeps across frames (the APK sets it from the phone's memory).</summary>
        public long BudgetBytes { get; set; }

        /// <summary>The bytes of all cached pictures.</summary>
        public long Bytes { get; private set; }

        public int Count => _entries.Count;

        /// <summary>How many draws found their picture cached (the harness's report).</summary>
        public long Hits { get; private set; }

        /// <summary>How many draws did not (the picture then renders and is added).</summary>
        public long Misses { get; private set; }

        /// <summary>How many pictures were dropped over budget, and their bytes.</summary>
        public long Evictions { get; private set; }

        public long EvictedBytes { get; private set; }

        /// <summary>Starts a frame: drops the least recently used pictures not drawn in the last two frames while over budget.</summary>
        public void NextFrame()
        {
            _frame++;
            TrimUnused(BudgetBytes);
        }

        /// <summary>Releases older screens under memory pressure, retaining images used in the last two frames.</summary>
        public void TrimUnused(long targetBytes = 0)
        {
            if (Bytes <= targetBytes)
            {
                return;
            }

            _old.Clear();
            foreach (KeyValuePair<(string Key, int Width, int Height), Entry> entry in _entries)
            {
                if (entry.Value.LastFrame < _frame - 2)
                {
                    _old.Add(entry);
                }
            }

            _old.Sort((a, b) => a.Value.LastFrame.CompareTo(b.Value.LastFrame));
            foreach (KeyValuePair<(string Key, int Width, int Height), Entry> entry in _old)
            {
                if (Bytes <= targetBytes)
                {
                    break;
                }

                _entries.Remove(entry.Key);
                Forget(entry.Key);
                Bytes -= entry.Value.Bytes;
                Evictions++;
                EvictedBytes += entry.Value.Bytes;
                _dispose(entry.Value.Picture);
            }

            _old.Clear();
        }

        /// <summary>A cached picture, marked as drawn in this frame.</summary>
        public bool TryGet(string key, int width, int height, out T picture)
        {
            if (_entries.TryGetValue((key, width, height), out Entry? entry))
            {
                entry.LastFrame = _frame;
                picture = entry.Picture;
                Hits++;
                return true;
            }

            picture = null!;
            Misses++;
            return false;
        }

        /// <summary>How much a stand-in's proportions may differ from the box's (width over height, as a ratio).</summary>
        public const float NearAspect = 1.25f;

        /// <summary>
        /// The cached picture of <paramref name="key"/> nearest in size to <paramref name="width"/> × <paramref name="height"/>,
        /// drawn in this frame or the two before it (a box growing or shrinking on screen, not a page opening), no side more
        /// than <paramref name="ratio"/> times larger or smaller and its proportions within <see cref="NearAspect"/>, marked as
        /// drawn in this frame: a stand-in while the exact size is made (a box that grows or shrinks frame by frame, a bar's
        /// fill, would otherwise wait for a new picture every few pixels). False when no size is close enough.
        /// </summary>
        public bool TryGetNear(string key, int width, int height, float ratio, out T picture, out int pictureWidth, out int pictureHeight)
        {
            picture = null!;
            pictureWidth = pictureHeight = 0;
            if (!_sizes.TryGetValue(key, out List<(int Width, int Height)>? sizes))
            {
                return false;
            }

            float aspect = width / (float)Math.Max(1, height);
            float best = float.MaxValue;
            foreach ((int w, int h) in sizes)
            {
                float rw = Math.Max(w, width) / (float)Math.Max(1, Math.Min(w, width));
                float rh = Math.Max(h, height) / (float)Math.Max(1, Math.Min(h, height));
                float made = w / (float)Math.Max(1, h);
                if (rw > ratio || rh > ratio || Math.Max(made, aspect) > NearAspect * Math.Min(made, aspect)
                    || _entries[(key, w, h)].LastFrame < _frame - 2)
                {
                    continue;
                }

                float off = Math.Abs(w - width) + Math.Abs(h - height);
                if (off < best)
                {
                    best = off;
                    pictureWidth = w;
                    pictureHeight = h;
                }
            }

            if (best == float.MaxValue)
            {
                return false;
            }

            Entry entry = _entries[(key, pictureWidth, pictureHeight)];
            entry.LastFrame = _frame;
            picture = entry.Picture;
            return true;
        }

        /// <summary>Caches a picture of <paramref name="bytes"/> bytes, drawn in this frame.</summary>
        public void Add(string key, int width, int height, T picture, long bytes)
        {
            if (_entries.TryGetValue((key, width, height), out Entry? old))
            {
                Bytes -= old.Bytes;
                _dispose(old.Picture);
            }
            else
            {
                if (!_sizes.TryGetValue(key, out List<(int Width, int Height)>? sizes))
                {
                    sizes = new List<(int, int)>(1);
                    _sizes[key] = sizes;
                }

                sizes.Add((width, height));
            }

            _entries[(key, width, height)] = new Entry(picture, bytes, _frame);
            Bytes += bytes;
        }

        /// <summary>Drops a size from its key's list of cached sizes.</summary>
        private void Forget((string Key, int Width, int Height) entry)
        {
            if (_sizes.TryGetValue(entry.Key, out List<(int Width, int Height)>? sizes))
            {
                sizes.Remove((entry.Width, entry.Height));
                if (sizes.Count == 0)
                {
                    _sizes.Remove(entry.Key);
                }
            }
        }

        private sealed class Entry
        {
            public Entry(T picture, long bytes, long frame)
            {
                Picture = picture;
                Bytes = bytes;
                LastFrame = frame;
            }

            public T Picture { get; }

            public long Bytes { get; }

            public long LastFrame { get; set; }
        }
    }
}
