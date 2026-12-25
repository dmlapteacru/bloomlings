using System;
using System.Collections.Generic;
using System.Threading;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Client.Art
{
    /// <summary>
    /// Pictures of the kit made ahead on worker threads (spec 006 FR-072: Bloom's opening of a closed bud is a run of whole
    /// pictures, far too slow to render in a frame). A view asks for the pictures it will need (<see cref="Hold"/>); workers of
    /// low priority render them in the order asked, each on one thread, and get them ready for the texture; the main thread only
    /// uploads the made ones, a few a frame (<see cref="Pump"/>) or as they are shown (<see cref="Get"/>), and nothing it calls
    /// waits for a render but <see cref="Wait"/>, for a level's loading. Every hold is counted: a picture goes (its texture, or
    /// its place in the queue) once its last holder releases it (<see cref="Release"/>), so what a show takes is bounded by what
    /// it holds. Main thread only but for the workers; engine-free over the loaded picture <typeparamref name="T"/>
    /// (<see cref="ProceduralSprites.Ahead"/> makes Unity's sprites).
    /// </summary>
    public sealed class PicturesAhead<T> : IDisposable
        where T : class
    {
        /// <summary>The workers on a phone: two, fewer when it has few cores (the main and the render threads keep theirs).</summary>
        public static int PhoneWorkers => Math.Max(1, Math.Min(2, Environment.ProcessorCount - 2));

        private readonly object _gate = new object();
        private readonly Queue<Job> _queue = new Queue<Job>();
        private readonly Queue<Job> _made = new Queue<Job>();
        private readonly Dictionary<string, Entry> _entries = new Dictionary<string, Entry>(StringComparer.Ordinal);
        private readonly Func<string, int, int, byte[], T> _load;
        private readonly Action<T> _unload;
        private readonly int _workers;
        private int _running;
        private bool _closed;

        private enum State
        {
            Queued,
            Making,
            Made,
            Failed,
        }

        private sealed class Job
        {
            public string Key = string.Empty;
            public int Width;
            public int Height;
            public Func<int, int, byte[]> Render = null!;

            // Guarded by the gate.
            public State State;
            public bool Dropped;
            public byte[]? Rows;
        }

        private sealed class Entry
        {
            public Job Job = null!;
            public T? Picture;
            public int Holders;
        }

        /// <param name="load">Uploads a made picture: its key, width, height and rows (<see cref="PicturePixels.ForTexture"/>).</param>
        /// <param name="unload">Destroys an uploaded picture.</param>
        /// <param name="workers">How many threads render side by side; they run only while pictures wait. With none, <see cref="MakeNext"/> renders.</param>
        public PicturesAhead(Func<string, int, int, byte[], T> load, Action<T> unload, int workers)
        {
            _load = load;
            _unload = unload;
            _workers = Math.Max(0, workers);
        }

        /// <summary>
        /// Asks for the picture of <paramref name="key"/> at <paramref name="width"/> × <paramref name="height"/> pixels
        /// (<paramref name="render"/>: straight RGBA from the top, run on a worker) and holds it. Returns the key every other call
        /// takes; each hold needs its <see cref="Release"/>.
        /// </summary>
        public string Hold(string key, int width, int height, Func<int, int, byte[]> render)
        {
            string id = UiRaster.CacheKey(key, width, height);
            if (_entries.TryGetValue(id, out Entry? held))
            {
                held.Holders++;
                return id;
            }

            var job = new Job { Key = id, Width = width, Height = height, Render = render };
            _entries[id] = new Entry { Job = job, Holders = 1 };
            bool start = false;
            lock (_gate)
            {
                if (_closed)
                {
                    return id;
                }

                _queue.Enqueue(job);
                if (_running < _workers)
                {
                    _running++;
                    start = true;
                }
            }

            if (start)
            {
                new Thread(Work) { IsBackground = true, Name = "PicturesAhead", Priority = System.Threading.ThreadPriority.BelowNormal }.Start();
            }

            return id;
        }

        /// <summary>One holder less; the last one lets the picture go.</summary>
        public void Release(string id)
        {
            if (!_entries.TryGetValue(id, out Entry? entry) || --entry.Holders > 0)
            {
                return;
            }

            _entries.Remove(id);
            Drop(entry);
        }

        /// <summary>Whether the picture can be shown now (<see cref="Get"/>).</summary>
        public bool Ready(string id)
        {
            if (!_entries.TryGetValue(id, out Entry? entry))
            {
                return false;
            }

            if (entry.Picture != null)
            {
                return true;
            }

            lock (_gate)
            {
                return entry.Job.State == State.Made;
            }
        }

        /// <summary>Whether nobody has begun the picture yet: it still waits in the queue.</summary>
        public bool Waiting(string id)
        {
            if (!_entries.TryGetValue(id, out Entry? entry))
            {
                return false;
            }

            lock (_gate)
            {
                return entry.Job.State == State.Queued;
            }
        }

        /// <summary>The picture, uploaded now when it is made and was not yet; null while it is not made. Never waits.</summary>
        public T? Get(string id) => _entries.TryGetValue(id, out Entry? entry) ? Load(entry) : null;

        /// <summary>
        /// The picture, made here now if no worker has begun it, or waited for if one has: for what must stand from a level's
        /// first frame, while it loads. Null only when its render failed.
        /// </summary>
        public T? Wait(string id)
        {
            if (!_entries.TryGetValue(id, out Entry? entry))
            {
                return null;
            }

            Job job = entry.Job;
            bool mine;
            lock (_gate)
            {
                mine = job.State == State.Queued;
                if (mine)
                {
                    job.State = State.Making;
                }
            }

            if (mine)
            {
                Make(job, oneThread: false);
            }

            lock (_gate)
            {
                while (job.State == State.Making)
                {
                    Monitor.Wait(_gate);
                }
            }

            return Load(entry);
        }

        /// <summary>Uploads up to <paramref name="most"/> of the pictures made since, in the order they were made; returns how many.</summary>
        public int Pump(int most)
        {
            int n = 0;
            while (n < most)
            {
                Job job;
                lock (_gate)
                {
                    if (_made.Count == 0)
                    {
                        break;
                    }

                    job = _made.Dequeue();
                }

                if (_entries.TryGetValue(job.Key, out Entry? entry) && ReferenceEquals(entry.Job, job) && entry.Picture == null && Load(entry) != null)
                {
                    n++;
                }
            }

            return n;
        }

        /// <summary>Renders the next waiting picture on this thread; false when none waits (the tests' worker).</summary>
        public bool MakeNext()
        {
            Job? job = Next();
            if (job == null)
            {
                return false;
            }

            Make(job, oneThread: true);
            return true;
        }

        /// <summary>The pictures held now.</summary>
        public int Count => _entries.Count;

        /// <summary>The bytes of the uploaded pictures held now.</summary>
        public long LoadedBytes
        {
            get
            {
                long bytes = 0;
                foreach (Entry entry in _entries.Values)
                {
                    bytes += entry.Picture != null ? (long)entry.Job.Width * entry.Job.Height * 4 : 0;
                }

                return bytes;
            }
        }

        /// <summary>Lets every picture go and stops the workers after the one they are at.</summary>
        public void Dispose()
        {
            lock (_gate)
            {
                _closed = true;
                _queue.Clear();
                _made.Clear();
            }

            foreach (Entry entry in _entries.Values)
            {
                Drop(entry);
            }

            _entries.Clear();
        }

        private T? Load(Entry entry)
        {
            if (entry.Picture != null)
            {
                return entry.Picture;
            }

            Job job = entry.Job;
            byte[]? rows;
            lock (_gate)
            {
                rows = job.State == State.Made ? job.Rows : null;
                if (rows != null)
                {
                    job.Rows = null;
                }
            }

            if (rows != null)
            {
                entry.Picture = _load(job.Key, job.Width, job.Height, rows);
            }

            return entry.Picture;
        }

        private void Drop(Entry entry)
        {
            lock (_gate)
            {
                entry.Job.Dropped = true;
                entry.Job.Rows = null;
            }

            if (entry.Picture != null)
            {
                _unload(entry.Picture);
                entry.Picture = null;
            }
        }

        // The next picture somebody still holds, marked as being made; null when none waits.
        private Job? Next()
        {
            lock (_gate)
            {
                while (_queue.Count > 0)
                {
                    Job job = _queue.Dequeue();
                    if (!job.Dropped && job.State == State.Queued)
                    {
                        job.State = State.Making;
                        return job;
                    }
                }

                return null;
            }
        }

        private void Work()
        {
            while (true)
            {
                Job? job = Next();
                if (job == null)
                {
                    lock (_gate)
                    {
                        // One asked for in between is this worker's still.
                        if (_queue.Count > 0)
                        {
                            continue;
                        }

                        _running--;
                        return;
                    }
                }

                Make(job, oneThread: true);
            }
        }

        private void Make(Job job, bool oneThread)
        {
            byte[]? rows = null;
            try
            {
                Func<byte[]> make = () => PicturePixels.ForTexture(job.Render(job.Width, job.Height), job.Width, job.Height);
                rows = oneThread ? UiRaster.OnOneThread(make) : make();
            }
            catch (Exception e)
            {
                // The view shows its stand-in; a worker's exception must not end the game.
                UnityEngine.Debug.LogException(e);
            }

            lock (_gate)
            {
                job.State = rows != null ? State.Made : State.Failed;
                if (rows != null && !job.Dropped && !_closed)
                {
                    job.Rows = rows;
                    _made.Enqueue(job);
                }

                Monitor.PulseAll(_gate);
            }
        }
    }
}
