using System;
using Bloomlings.Client.Art;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Client.Gameplay.Board
{
    /// <summary>
    /// The pictures of a closed bud's opening in the Unity client (spec 006 FR-072; the kit's <see cref="BudLook.OpenFrame"/>),
    /// made ahead on the workers of <see cref="PicturesAhead{T}"/>: asked for once the bud is near its count
    /// (<see cref="Ask"/>), then as it opens the newest made one up to the one due (<see cref="Show"/>), those behind it let go
    /// as the opening passes them, so its memory only falls; all let go once it is over (<see cref="Release"/>). One that plays in
    /// a loop (an introduction card's) keeps its frames from turn to turn. Never waits for a picture. Main thread; engine-free over the picture type.
    /// </summary>
    public sealed class BudFrames<T>
        where T : class
    {
        private readonly BudLook _look;
        private readonly PicturesAhead<T> _pictures;
        private readonly string?[] _held;
        private readonly bool _loops;
        private bool _all;
        private bool _playing;
        private int _shown = -1;

        /// <param name="loops">The opening plays again and again: every frame is kept until the pictures' owner goes.</param>
        public BudFrames(BudLook look, PicturesAhead<T> pictures, bool loops = false)
        {
            _loops = loops;
            _look = look;
            _pictures = pictures;
            _held = new string?[look.Frames];
        }

        /// <summary>The frame shown last in this opening (-1: none yet).</summary>
        public int Shown => _shown;

        /// <summary>Asks for the whole opening ahead, in its order (while the bud is closed; nothing once asked).</summary>
        public void Ask()
        {
            _shown = -1;
            if (!_all || _playing)
            {
                // Those an opening cut short by a restart let go are asked for again.
                _all = true;
                _playing = false;
                Hold(0);
            }
        }

        /// <summary>
        /// The frame to show <paramref name="since"/> seconds into the opening: the newest made one from the last shown up to the
        /// one due, or -1 while none is made (the closed bud stands in). Asks for what was not asked for yet (a burst that took
        /// the count from far to zero), and lets go what will not be shown any more: everything before the shown frame, and what
        /// no worker has begun before the due one.
        /// </summary>
        public int Show(float since)
        {
            int due = _look.FrameAt(since);
            if (due < 0)
            {
                return -1;
            }

            _playing = true;
            if (!_all)
            {
                _all = true;
                Hold(due);
            }

            int frame = -1;
            for (int f = due; f >= Math.Max(0, _shown); f--)
            {
                if (_held[f] is string id && _pictures.Ready(id))
                {
                    frame = f;
                    break;
                }
            }

            if (frame >= 0)
            {
                _shown = frame;
            }

            for (int f = 0; f < due && !_loops; f++)
            {
                if (_held[f] is string id && (f < _shown || _pictures.Waiting(id)))
                {
                    LetGo(f, id);
                }
            }

            return frame;
        }

        /// <summary>The picture of a frame <see cref="Show"/> gave.</summary>
        public T? Picture(int frame) => frame >= 0 && frame < _held.Length && _held[frame] is string id ? _pictures.Get(id) : null;

        /// <summary>Lets every frame go (the opening is over, or the board is laid out anew).</summary>
        public void Release()
        {
            _shown = -1;
            if (!_all || _loops)
            {
                return;
            }

            _all = false;
            _playing = false;
            for (int f = 0; f < _held.Length; f++)
            {
                if (_held[f] is string id)
                {
                    LetGo(f, id);
                }
            }
        }

        private void Hold(int from)
        {
            for (int f = from; f < _held.Length; f++)
            {
                if (_held[f] == null)
                {
                    (Box box, string key, Func<int, int, byte[]> render) = _look.OpenFrame(f);
                    _held[f] = _pictures.Hold(key, UiRaster.Quantize(box.Width), UiRaster.Quantize(box.Height), render);
                }
            }
        }

        private void LetGo(int frame, string id)
        {
            _held[frame] = null;
            _pictures.Release(id);
        }
    }
}
