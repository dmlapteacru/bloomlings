using System;
using Android.Content;
using Android.Graphics;
using Android.OS;
using Android.Views;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Droid
{
    /// <summary>
    /// The full playtest's view (spec 002 FR-003): it hosts the engine-free <see cref="DesignApp"/> on an Android canvas
    /// through <see cref="AndroidPainter"/>. It passes the safe-area insets, the finger (for pressed looks) and taps,
    /// draws frames while something animates, and plays the sound cues and haptics (<see cref="PlaytestSound"/>). The
    /// level tester keeps its own minimal <see cref="TesterView"/>.
    /// </summary>
    public sealed class DesignView : View
    {
        private readonly AndroidPainter _painter = new AndroidPainter();
        private readonly DesignApp _app;
        private long _lastFrame;
        private long _preparingSince;

        /// <summary>The workers' finished pictures and the time when the screens were last drawn while a frame waited.</summary>
        private int _triedAtWork = -1;
        private long _triedAt;

        /// <summary>How long a waiting frame goes without the screens being drawn again when no picture has finished.</summary>
        private const long RetryMs = 250;

        private readonly PerfMeter _meter = new PerfMeter();
        private readonly long _clockOrigin = SystemClock.UptimeMillis();
        private int _insetTop;
        private int _insetBottom;

        public DesignView(Context context)
            : base(context)
        {
            Bloomlings.Client.UI.Design.UiRaster.ParallelRows = false;
            var sound = new PlaytestSound(context);
            var output = new SoundOut(sound);
            // The round levels are the game's only levels (spec 006 FR-060): the APK carries no legacy level, so the legacy
            // set is empty and only the round packs are played.
            _app = new DesignApp(context.FilesDir!.AbsolutePath, PlaytestContent.Load(), output, rounds: PlaytestContent.LoadRounds(), events: EventPack.Read(PlaytestContent.ReadEventFile), heartWeek: EventPack.ReadSet("heartweek", "heartweek.title", PlaytestContent.ReadSeasonFile));
            output.App = _app;
            _app.OfferLookSwitch = true;
            long checkedNetworkAt = -1000;
            bool networkAvailable = false;
            _app.PurchaseNetworkAvailable = () =>
            {
                long now = SystemClock.UptimeMillis();
                if (now - checkedNetworkAt >= 250) { networkAvailable = NetworkAvailable(context); checkedNetworkAt = now; }
                return networkAvailable;
            };
            _app.TextPrompt = new TextPrompt(context, this);
            _app.ShareText = new ShareText(context);
            sound.Enabled = _app.Meta.Save.Settings.Sfx;
            // A lawn rendered on a worker thread asks for the frame that shows it.
            _painter.Redraw = PostInvalidate;

            // The made pictures stay on disk for the next launches of this build (spec 005 FR-044 to FR-048 made most of a
            // screen pictures): a screen seen before opens without making them again.
            string? build = BuildFingerprint(context);
            _app.Stats.Build = build ?? string.Empty;
            if (build != null && context.CacheDir != null)
            {
                AndroidPainter.OpenStore(context.CacheDir.AbsolutePath, build);
            }

            // The screen's density turns touch.slop and touch.swipe (dp) into pixels (160 dp to the inch).
            _painter.Dpi = (context.Resources?.DisplayMetrics?.Density ?? 0f) * 160f;
            AndroidPainter.LogBudgets();
        }

        private static bool NetworkAvailable(Context context)
        {
            try
            {
                var manager = context.GetSystemService(Context.ConnectivityService) as Android.Net.ConnectivityManager;
                var capabilities = manager?.GetNetworkCapabilities(manager.ActiveNetwork);
                return capabilities?.HasCapability(Android.Net.NetCapability.Internet) == true
                    && capabilities.HasCapability(Android.Net.NetCapability.Validated);
            }
            catch { return false; }
        }

        public override WindowInsets OnApplyWindowInsets(WindowInsets? insets)
        {
            if (insets != null)
            {
                if (OperatingSystem.IsAndroidVersionAtLeast(30))
                {
                    Insets bars = insets.GetInsets(WindowInsets.Type.SystemBars());
                    _insetTop = bars.Top;
                    _insetBottom = bars.Bottom;
                }
                else
                {
#pragma warning disable CA1422, CS0618 // The pre-Android 11 inset API.
                    _insetTop = insets.SystemWindowInsetTop;
                    _insetBottom = insets.SystemWindowInsetBottom;
#pragma warning restore CA1422, CS0618
                }

                Retry();
                Invalidate();
            }

            return base.OnApplyWindowInsets(insets)!;
        }

        protected override void OnDraw(Canvas canvas)
        {
            base.OnDraw(canvas);
            long now = SystemClock.UptimeMillis();
            if (_painter.PreparingFrame && AndroidPainter.WorkDone == _triedAtWork && now - _triedAt < RetryMs)
            {
                // Nothing was made since the screens were last drawn: the same pictures would still be missing. Show the
                // kept frame and the waiting sign only, and leave the cores to the picture workers.
                _lastFrame = now;
                _painter.DrawRetained(canvas);
                if (_app.PerfMeter) _meter.Draw(canvas, now, 0, waited: true, _insetTop, Width);
                PostInvalidateDelayed(33);
                return;
            }

            _triedAtWork = AndroidPainter.WorkDone;
            _triedAt = now;
            float dt = _lastFrame == 0 ? 0f : Math.Min(0.1f, (now - _lastFrame) / 1000f);
            _lastFrame = now;
            // Freeze animation/scroll clocks while retaining an old frame: no skipped promo or hero phases on reveal.
            if (_painter.PreparingFrame) dt = 0f;
            _painter.Now = _app.Now + dt;
            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            PaintStats.Counts before = PaintStats.Snapshot();
            _painter.Begin(canvas, Width, Height, new Client.UI.Design.Insets(_insetTop, _insetBottom));
            _app.Draw(_painter, dt);
            _painter.End();
            if (_painter.PreparingFrame)
            {
                if (_preparingSince == 0) _preparingSince = now;
            }
            else if (_preparingSince != 0)
            {
                Android.Util.Log.Info("Bloomlings", $"ready frame on {_app.Screen}: {now - _preparingSince} ms preparing behind retained page");
                _preparingSince = 0;
            }
            LogSlowFrame(start, before);
            if (_app.PerfMeter)
            {
                _meter.Draw(canvas, now, PaintStats.Ms(System.Diagnostics.Stopwatch.GetTimestamp() - start), _painter.PreparingFrame, _insetTop, Width);
            }

            if (_painter.PreparingFrame)
            {
                PostInvalidateDelayed(33);
            }
            else if (_app.NeedsFrames || _painter.Springing || _painter.Finger.HasValue || _painter.Scrolling)
            {
                if (_app.Calm && !_painter.Springing && !_painter.Finger.HasValue && !_painter.Scrolling)
                {
                    // Only slow motion is left (the win card's, or Home's 24 fps heroes under a card): about 30 frames a
                    // second is enough.
                    PostInvalidateDelayed(33);
                }
                else
                {
                    PostInvalidateOnAnimation();
                }
            }
            else
            {
                _lastFrame = 0;
            }
        }

        /// <summary>
        /// This install of this build (its version and install time; every new APK has another), naming the folder of the
        /// pictures it made: pictures made by other code are never shown. Null (logged) when the package cannot say.
        /// </summary>
        private static string? BuildFingerprint(Context context)
        {
            try
            {
#pragma warning disable CA1422, CS0618 // GetPackageInfo(string, int) and VersionCode, for Android 8 and later alike.
                Android.Content.PM.PackageInfo? info = context.PackageManager?.GetPackageInfo(context.PackageName!, 0);
                return info == null ? null : info.VersionCode + "-" + info.LastUpdateTime;
#pragma warning restore CA1422, CS0618
            }
            catch (Exception e)
            {
                Android.Util.Log.Warn("Bloomlings", "No build fingerprint, pictures are not kept: " + e.Message);
                return null;
            }
        }

        /// <summary>How long a frame's drawing may take on the UI thread before it is logged (two display frames).</summary>
        private const double SlowFrameMs = 34.0;

        /// <summary>
        /// Logs a frame whose drawing took longer than <see cref="SlowFrameMs"/> (<c>adb logcat -s Bloomlings</c>): its time,
        /// and how much of it went to making pictures, masks and backdrops (<see cref="PaintStats"/>), so a stutter on a
        /// phone says whether pictures caused it.
        /// </summary>
        private void LogSlowFrame(long start, PaintStats.Counts before)
        {
            double ms = PaintStats.Ms(System.Diagnostics.Stopwatch.GetTimestamp() - start);
            if (ms < SlowFrameMs)
            {
                return;
            }

            PaintStats.Counts spent = PaintStats.Snapshot() - before;
            Android.Util.Log.Info(
                "Bloomlings",
                $"slow frame on {_app.Screen}: {ms:0} ms, {spent.Rasters} pictures made in {spent.RasterMilliseconds:0} ms ({spent.RasterBytes / 1024} KiB), {spent.Loads} read back in {spent.LoadMilliseconds:0} ms, {spent.Masks} masks, {spent.Backdrops} backdrops, {spent.Milliseconds:0} ms on pictures in all");
        }

        /// <summary>The activity paused (the app in the background): the round statistics' clock stops.</summary>
        public void AppPaused() => _app.Suspend();

        /// <summary>The activity resumed: the round statistics' clock runs on, and the view draws.</summary>
        public void AppResumed()
        {
            _app.Resume();
            Retry();
            Invalidate();
        }

        /// <summary>
        /// The app's state changed by something other than a finished picture (back, a resume, the insets, a finger lifted):
        /// a waiting frame draws the screens again at once instead of within <see cref="RetryMs"/>.
        /// </summary>
        private void Retry() => _triedAtWork = -1;

        protected override void OnSizeChanged(int w, int h, int oldw, int oldh)
        {
            base.OnSizeChanged(w, h, oldw, oldh);
            Retry();
        }

        /// <summary>
        /// The system back: closes the top card as its close does, else a page as its back button does
        /// (<see cref="DesignApp.Back"/>); false when there is nothing to close, so the activity does what the system does.
        /// </summary>
        public bool Back()
        {
            _painter.TouchCancel();
            bool handled = _app.Back();
            if (handled)
            {
                Retry();
                Invalidate();
            }

            return handled;
        }

        public override bool OnTouchEvent(MotionEvent? e)
        {
            if (e == null)
            {
                return false;
            }
            _painter.InputTime = (SystemClock.UptimeMillis() - _clockOrigin) / 1000f;
            if (_painter.PreparingFrame)
            {
                // Finish an existing swipe without dispatching any hidden page's tap. Coasting resumes after reveal.
                if (e.ActionMasked == MotionEventActions.Up && _painter.Dragging)
                    _painter.TouchUp(e.GetX(), e.GetY());
                else if (e.ActionMasked == MotionEventActions.Up || e.ActionMasked == MotionEventActions.Cancel)
                    _painter.TouchCancel();
                if (e.ActionMasked == MotionEventActions.Up || e.ActionMasked == MotionEventActions.Cancel)
                {
                    Retry();
                    Invalidate();
                }

                return true;
            }

            // Tap or scroll (spec 005 FR-041, TouchGesture): on a page that scrolls a finger moving past touch.slop drags it
            // and never taps, a long drag turns the page; anywhere else a tap fires where the finger lifts, as before.
            _painter.Now = _app.Now;
            switch (e.ActionMasked)
            {
                case MotionEventActions.Down:
                    _painter.TouchDown(e.GetX(), e.GetY());
                    break;
                case MotionEventActions.Move:
                    _painter.TouchMove(e.GetX(), e.GetY());
                    break;
                case MotionEventActions.Up:
                    _painter.TouchUp(e.GetX(), e.GetY());
                    break;
                case MotionEventActions.Cancel:
                    _painter.TouchCancel();
                    break;
            }

            Invalidate();
            return true;
        }

        /// <summary>The screens' sounds, with the Settings haptics toggle.</summary>
        private sealed class SoundOut : ISoundOut
        {
            private readonly PlaytestSound _sound;

            public SoundOut(PlaytestSound sound) => _sound = sound;

            public DesignApp? App { get; set; }

            public bool Enabled
            {
                get => _sound.Enabled;
                set => _sound.Enabled = value;
            }

            public void Play(SoundCue cue)
            {
                _sound.Haptics = App?.Meta.Save.Settings.Haptics ?? true;
                _sound.Play(cue);
            }

            public void PlayClear(ClearSound sound, int index) => _sound.PlayClear(sound, index);

            public void Collect(Bloomlings.Client.UI.Design.ClearStyle style, int step)
            {
                _sound.Haptics = App?.Meta.Save.Settings.Haptics ?? true;
                _sound.Collect(style, step);
            }

            public void Track(string? name) => _sound.Track(name);

            public float? TrackSeconds => _sound.TrackSeconds;
        }
    }
}
