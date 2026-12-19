using System;
using System.Collections.Generic;
using System.Threading;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The picture producers: deduplicated requests, bounded ready results, renderers never run on the caller. Visible
    /// (urgent) requests go first; speculative (idle) ones fill the time between. With several workers (the APK's, by the
    /// phone's cores) pictures are made side by side, and the idle ones never take every worker, so a visible request
    /// starts at once.
    /// </summary>
    public sealed class PictureWorkQueue<T> : IDisposable where T : class
    {
        private readonly object _gate = new object();
        private readonly LinkedList<Job> _urgent = new LinkedList<Job>();
        private readonly LinkedList<Job> _idle = new LinkedList<Job>();
        private readonly Dictionary<string, LinkedListNode<Job>> _queued = new Dictionary<string, LinkedListNode<Job>>(StringComparer.Ordinal);
        private readonly HashSet<string> _pending = new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<string> _failed = new HashSet<string>(StringComparer.Ordinal);
        private readonly Dictionary<string, (T Value, long Bytes, LinkedListNode<string> Node)> _ready = new Dictionary<string, (T, long, LinkedListNode<string>)>(StringComparer.Ordinal);
        private readonly LinkedList<string> _order = new LinkedList<string>();
        private readonly Action<T> _dispose;
        private readonly Action? _completed;
        private readonly Action<Exception>? _error;
        private readonly long _budget;
        private readonly Func<T, long>? _measure;
        private readonly int _workers;
        private readonly List<Thread> _threads = new List<Thread>();
        private bool _closed;
        private long _bytes;
        private int _total, _done, _idleRunning;

        /// <param name="budget">The bytes of made results kept until the caller takes them (the oldest go first past it).</param>
        /// <param name="workers">How many threads make pictures side by side (at least one).</param>
        public PictureWorkQueue(long budget, Action<T> dispose, Action? completed = null, Action<Exception>? error = null, Func<T, long>? measure = null, int workers = 1)
        { _budget = budget; _dispose = dispose; _completed = completed; _error = error; _measure = measure; _workers = Math.Max(1, workers); }

        /// <summary>How many threads make pictures.</summary>
        public int Workers => _workers;

        /// <summary>How many speculative jobs may run at once: all workers but one, so a visible request never waits behind them.</summary>
        private int IdleLimit => Math.Max(1, _workers - 1);

        public int Pending { get { lock (_gate) return _pending.Count; } }
        public int Requested { get { lock (_gate) return _total; } }
        public bool Contains(string key) { lock (_gate) return _pending.Contains(key) || _ready.ContainsKey(key) || _failed.Contains(key); }
        public long ReadyBytes { get { lock (_gate) return _bytes; } }
        public float Progress { get { lock (_gate) return _total == 0 ? 1f : (float)_done / _total; } }
        public bool Failed(string key) { lock (_gate) return _failed.Contains(key); }
        public bool TryTake(string key, out T value)
        {
            lock (_gate)
            {
                if (_ready.TryGetValue(key, out var entry))
                {
                    _ready.Remove(key); _order.Remove(entry.Node); _bytes -= entry.Bytes; value = entry.Value; return true;
                }
                value = null!; return false;
            }
        }
        public bool Request(string key, long bytes, Func<T> make, bool urgent = false)
        {
            lock (_gate)
            {
                if (_closed || _ready.ContainsKey(key) || _failed.Contains(key)) return false;
                if (!_pending.Add(key))
                {
                    // A visible request overtakes idle preloading, including when that key was already queued.
                    if (urgent && _queued.TryGetValue(key, out var node) && node.List == _idle)
                    { _idle.Remove(node); _urgent.AddLast(node); Monitor.PulseAll(_gate); }
                    return false;
                }
                _total++;
                _queued[key] = (urgent ? _urgent : _idle).AddLast(new Job(key, bytes, make));
                Monitor.PulseAll(_gate);
                if (_threads.Count == 0)
                {
                    for (int i = 0; i < _workers; i++)
                    {
                        var thread = new Thread(Work) { IsBackground = true, Name = "GamePictures" + (i + 1), Priority = ThreadPriority.BelowNormal };
                        _threads.Add(thread);
                        thread.Start();
                    }
                }
                return true;
            }
        }
        private void Work()
        {
            while (true)
            {
                Job job;
                bool idle;
                lock (_gate)
                {
                    while (true)
                    {
                        if (_closed) return;
                        if (_urgent.Count != 0) { job = _urgent.First!.Value; _urgent.RemoveFirst(); idle = false; break; }
                        if (_idle.Count != 0 && _idleRunning < IdleLimit) { job = _idle.First!.Value; _idle.RemoveFirst(); idle = true; _idleRunning++; break; }
                        Monitor.Wait(_gate);
                    }
                    _queued.Remove(job.Key);
                }
                T? made = null;
                try
                {
                    made = job.Make();
                    long bytes = _measure?.Invoke(made) ?? job.Bytes;
                    lock (_gate)
                    {
                        if (!_closed)
                        {
                            // A single large image may exceed the budget; other ready results make way for it.
                            while (_order.First != null && _bytes + bytes > _budget)
                            {
                                string oldest = _order.First.Value; var old = _ready[oldest];
                                _ready.Remove(oldest); _order.RemoveFirst(); _bytes -= old.Bytes; _dispose(old.Value);
                            }
                            _ready[job.Key] = (made, bytes, _order.AddLast(job.Key)); _bytes += bytes; made = null;
                        }
                    }
                }
                catch (Exception e) { lock (_gate) _failed.Add(job.Key); _error?.Invoke(e); }
                finally
                {
                    if (made != null) _dispose(made);
                    lock (_gate)
                    {
                        _pending.Remove(job.Key); _done++;
                        if (idle) _idleRunning--;
                        Monitor.PulseAll(_gate);
                    }
                    _completed?.Invoke();
                }
            }
        }
        public void Dispose()
        {
            lock (_gate)
            {
                if (_closed) return;
                _closed = true; _urgent.Clear(); _idle.Clear(); _queued.Clear(); Monitor.PulseAll(_gate);
                foreach (var entry in _ready.Values) _dispose(entry.Value);
                _ready.Clear(); _order.Clear(); _bytes = 0;
            }
        }
        private sealed class Job
        {
            public readonly string Key;
            public readonly long Bytes;
            public readonly Func<T> Make;
            public Job(string key, long bytes, Func<T> make) { Key = key; Bytes = bytes; Make = make; }
        }
    }
}
