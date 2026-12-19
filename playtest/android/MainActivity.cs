using System;
using Android.App;
using Android.Content.PM;
using Android.OS;

// Short vibration pulses with the sound cues (PlaytestSound).
[assembly: UsesPermission(Android.Manifest.Permission.Vibrate)]
[assembly: UsesPermission(Android.Manifest.Permission.Internet)]
[assembly: UsesPermission(Android.Manifest.Permission.AccessNetworkState)]

// The owner's app icon (spec 005 pictures.md C3; playtest/icon, written by tools/appicon).
[assembly: Application(Icon = "@mipmap/ic_launcher", RoundIcon = "@mipmap/ic_launcher_round")]

namespace Bloomlings.Playtest
{
    /// <summary>
    /// The single activity of the playtest APKs: the full playtest shows the design board's screens
    /// (<see cref="Droid.DesignView"/>), the level tester its minimal view (<see cref="TesterView"/>). In the full
    /// playtest the system back closes the top card, else the Store page, the Wardrobe, the Leaderboard or the Collection
    /// (<see cref="Droid.DesignView.Back"/>), and does what the system does anywhere else.
    /// </summary>
    [Activity(
        Label = PlaytestFlavor.Title,
        Icon = "@mipmap/ic_launcher",
        RoundIcon = "@mipmap/ic_launcher_round",
        MainLauncher = true,
        ScreenOrientation = ScreenOrientation.Portrait,
        Theme = "@android:style/Theme.Material.Light.NoActionBar",
        ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.KeyboardHidden)]
    public sealed class MainActivity : Activity
    {
#if !PLAYTEST_TESTER
        private Droid.DesignView? _view;
#endif

        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // The pictures, levels and picture library are the APK's assets, kept once (PlaytestFiles), before anything loads.
            PlaytestFiles.Source = new AndroidAssetFiles(Assets!);

            // At most about 60 frames a second: the screens' motion is made for 60, and a phone at 90 or 120 Hz would draw
            // every animated screen half as often again or twice as often (the heat the owner felt in his hand).
            Android.Views.WindowManagerLayoutParams? attributes = Window?.Attributes;
            if (attributes != null)
            {
                attributes.PreferredRefreshRate = 60f;
                Window!.Attributes = attributes;
            }
#if ASSET_VERIFY
            if (Intent?.GetBooleanExtra("verify-assets", false) == true)
                Droid.AssetVerification.Run(PlaytestFiles.Source, CacheDir!.AbsolutePath);
#endif
#if PLAYTEST_TESTER
            SetContentView(new TesterView(this));
#else
            _view = new Droid.DesignView(this);
            SetContentView(_view);
            if (OperatingSystem.IsAndroidVersionAtLeast(33))
            {
                // From Android 13, once the system routes the back gesture to callbacks (every phone from Android 16 for
                // this target), it calls this one instead of OnBackPressed.
                OnBackInvokedDispatcher.RegisterOnBackInvokedCallback(0, new BackCallback(this));
            }
#endif
        }

#if !PLAYTEST_TESTER
#pragma warning disable CS0618, CS0672, CA1422
        public override void OnTrimMemory(Android.Content.TrimMemory level)
        {
            base.OnTrimMemory(level);
            Droid.AndroidPainter.ReleaseUnused();
        }
#pragma warning restore CS0618, CS0672, CA1422

        /// <summary>The app goes to the background: the round statistics' clock stops and the attempt in play is kept.</summary>
        protected override void OnPause()
        {
            base.OnPause();
            _view?.AppPaused();
        }

        /// <summary>The app is back in front: the round statistics' clock runs on.</summary>
        protected override void OnResume()
        {
            base.OnResume();
            _view?.AppResumed();
        }

#pragma warning disable CS0618, CS0672, CA1422 // The older back key path, still used while the system does not route back to callbacks.
        public override void OnBackPressed()
        {
            if (_view == null || !_view.Back())
            {
                base.OnBackPressed();
            }
        }
#pragma warning restore CS0618, CS0672, CA1422

        /// <summary>The back callback (Android 13 and later): an open page closes, else the app goes to the background as the system's back would.</summary>
        private sealed class BackCallback : Java.Lang.Object, Android.Window.IOnBackInvokedCallback
        {
            private readonly MainActivity _activity;

            public BackCallback(MainActivity activity) => _activity = activity;

            public void OnBackInvoked()
            {
                if (_activity._view == null || !_activity._view.Back())
                {
                    _activity.MoveTaskToBack(true);
                }
            }
        }
#endif
    }
}
