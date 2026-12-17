using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Meta.Wardrobe;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Core.Variants;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>Real menu layouts, with one more resource released per draw, using the APK's publication gate.</summary>
    public static class NavigationLoadingChecks
    {
        public static IEnumerable<string> Run(ContentSet content)
        {
            var failures = new List<string>();
            string folder = Path.Combine(Path.GetTempPath(), "bloomlings-navigation-" + Guid.NewGuid().ToString("N"));
            try
            {
                using var painter = new SkiaPainter(540, 1170, new Insets(55, 32), draw: false);
                using var frames = new ReadyFrame<string>(_ => { });
                IPainter proxy = DispatchProxy.Create<IPainter, DelayedPictures>();
                var probe = (DelayedPictures)(object)proxy;
                probe.Painter = painter; probe.Frames = frames;
                var app = new DesignApp(folder, content, new Silence(), false);
                app.Meta.SkipTo(87); app.Meta.Collection.Add(content.GetLevel(11), 11); app.GoHome();
                bool Draw(string label)
                {
                    frames.Begin(); painter.BeginFrame(); app.Draw(proxy, 0f);
                    return frames.Publish(label);
                }
                probe.ReleaseAll = true;
                Draw("home");
                probe.ReleaseAll = false;
                var steps = new (string Name, Action Open)[]
                {
                    ("shop", () => app.Navigate(NavPlace.Shop)),
                    ("shop-packs-scroll", () => app.ShopScrollOffset = 900f),
                    ("wardrobe", () => app.Navigate(NavPlace.Wardrobe)),
                    ("animations", () => { app.Navigate(NavPlace.Shop); app.StoreTab = 1; app.ShopScrollOffset = 0; }),
                    ("leaderboard", () => app.Navigate(NavPlace.Leaderboard)),
                    ("album", () => app.Navigate(NavPlace.Album)),
                    ("profile", app.OpenProfile),
                    ("settings", () => app.OpenOverlay(Overlay.Settings)),
                };
                int delayed = 0, draws = 0;
                foreach (var step in steps)
                {
                    string? previous = frames.Current;
                    step.Open();
                    bool ready = Draw(step.Name); draws++;
                    if (!ready) delayed++;
                    for (int i = 0; !ready && i < 250; i++)
                    {
                        if (frames.Current != previous) failures.Add("navigation loading: partial " + step.Name + " replaced the previous page");
                        if (probe.Pending.Count == 0) { failures.Add("navigation loading: no pending dependency for " + step.Name); break; }
                        string key = probe.Pending.First(); probe.Pending.Remove(key); probe.Loaded.Add(key);
                        ready = Draw(step.Name); draws++;
                    }
                    if (!ready || frames.Current != step.Name) failures.Add("navigation loading: " + step.Name + " never becomes complete");
                }
                if (delayed != steps.Length) failures.Add("navigation loading: every cold destination must exercise a delayed dependency");
                Console.WriteLine($"navigation loading: {steps.Length} cold destinations, {draws} staged frames, {probe.Loaded.Count} resources; previous page retained until complete");
                app.OpenStore(); app.StoreTab = 1;
                probe.HoldOnlyTransient = true;
                for (int i = 0; i < 100; i++)
                {
                    frames.Begin(); painter.Now += .05f; painter.BeginFrame(); app.Draw(proxy, .05f);
                    if (!frames.Publish("live-preview")) failures.Add("navigation loading: transient particles paused a complete animation preview");
                }
                if (probe.TransientMisses == 0) failures.Add("navigation loading: live preview never exercised a delayed particle");
                Console.WriteLine($"transient loading: 100 live-preview frames continued with {probe.TransientMisses} delayed effect draws");
                failures.AddRange(TwigShot(app, painter, frames, probe));
            }
            finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
            return failures;
        }

        /// <summary>
        /// Slingshot+'s Twig on a phone (the owner's video of 2026-12-17: a loading ring in the middle of the page and the shot
        /// in slow motion): every picture is ready at once but Twig's frames, each one draw late as a phone decodes them; a
        /// shot from the tap until Twig is back at rest must never hold the page's frame (the phone's painter would keep the
        /// last one, show its ring and stop the page's clock), the acorn must leave on time and Twig's frames must play on.
        /// </summary>
        private static IEnumerable<string> TwigShot(DesignApp app, SkiaPainter painter, ReadyFrame<string> frames, DelayedPictures probe)
        {
            var failures = new List<string>();
            if (SlingshotPhysicsSession.TwigSling is not { Still: false } twig)
            {
                return failures;
            }

            const float Step = 1f / 30f;
            bool Draw()
            {
                frames.Begin(); painter.Now += Step; painter.BeginFrame(); app.Draw(probe.Self, Step);
                bool published = frames.Publish("slingshot");
                // A decode takes one draw: what was asked for in this draw is ready in the next.
                probe.Loaded.UnionWith(probe.Pending); probe.Pending.Clear();
                return published;
            }

            probe.HoldOnlyTransient = false; probe.ReleaseAll = true;
            app.OpenSlingshotPhysics();
            for (int i = 0; i < 4; i++) Draw();
            probe.ReleaseAll = false;
            // Twig's frames but the one at rest come late from here on.
            string prefix = PainterBase.DecorPrefix + OwnerPictures.TwigSling + ".";
            probe.Lagging = name => name.StartsWith(prefix, StringComparison.Ordinal);
            probe.Loaded.RemoveWhere(key => key.StartsWith("sprite/" + prefix, StringComparison.Ordinal) && key != "sprite/" + SlingshotPhysicsSession.TwigSlingFrame(0));
            int misses = probe.TransientMisses;
            SlingshotPhysicsSession s = app.SlingshotPhysics;
            int acorns = s.Game.Acorns;
            Box safe = ScreenLayout.SafeArea(painter.Width, painter.Height, painter.Insets);
            SlingshotRegions r = SlingshotPhysicsLook.Page(safe, painter.U(1f));
            (float u, float v) = SlingshotPhysicsBot.Simple(s.Game);
            (float x, float y) = SlingshotPhysicsLook.ToScreen(r, u, v);
            painter.Dispatch(x, y);
            float tapped = painter.Now, released = float.NaN;
            int held = 0, highest = 0;
            for (int i = 0; i < 300 && (i * Step < twig.Seconds + 0.2f || s.Game.Busy); i++)
            {
                if (!Draw()) held++;
                highest = Math.Max(highest, s.TwigShown);
                if (float.IsNaN(released) && s.Game.Acorns < acorns) released = painter.Now - tapped;
            }

            if (held > 0) failures.Add("twig loading: " + held + " frames of a shot held the page for Twig's frames");
            if (float.IsNaN(released) || Math.Abs(released - twig.ReleaseSeconds) > 2.5f * Step) failures.Add("twig loading: the acorn left " + released + " s after the tap, not at " + twig.ReleaseSeconds);
            if (highest < twig.ReleaseFrame) failures.Add("twig loading: Twig's frames stopped at " + highest);
            if (probe.TransientMisses == misses) failures.Add("twig loading: no Twig frame came late, nothing was exercised");
            Console.WriteLine($"twig loading: a shot with Twig's frames one draw late, {probe.TransientMisses - misses} late frames, released after {released:0.00} s, never held");
            probe.Lagging = null;
            return failures;
        }

        public class DelayedPictures : DispatchProxy, ITransientPictures
        {
            public IPainter Painter = null!;
            public ReadyFrame<string> Frames = null!;
            public bool ReleaseAll;
            public bool HoldOnlyTransient;
            /// <summary>When set: the pictures it names come late (pending until the host loads them), every other one at once.</summary>
            public Func<string, bool>? Lagging;
            /// <summary>This proxy as the painter the screens draw on.</summary>
            public IPainter Self => (IPainter)(object)this;
            public int TransientMisses;
            private bool _transient;
            private readonly Dictionary<string, bool> _synchronousHeroes = new(StringComparer.Ordinal);
            private bool SynchronousHero(string name)
            {
                if (!PainterBase.IsHeroFrame(name)) return false;
                if (!_synchronousHeroes.TryGetValue(name, out bool indexed))
                {
                    using Stream? stream = PlaytestFiles.Open(PainterBase.SpriteResource(name));
                    indexed = stream != null && PalettePng.Decode(stream) != null;
                    _synchronousHeroes[name] = indexed;
                }
                return indexed;
            }
            public void Transient(Action draw)
            {
                bool previous = _transient; _transient = true;
                try { draw(); } finally { _transient = previous; }
            }
            public readonly HashSet<string> Loaded = new HashSet<string>(StringComparer.Ordinal);
            public readonly HashSet<string> Pending = new HashSet<string>(StringComparer.Ordinal);
            protected override object? Invoke(MethodInfo? method, object?[]? args)
            {
                string name = method!.Name;
                bool sprite = name == nameof(IPainter.HasSprite) || name == nameof(IPainter.SpriteSize)
                    || name == nameof(IPainter.SpriteAlpha) || name == nameof(IPainter.Sprite)
                    || name == nameof(IPainter.SpriteTint) || name == nameof(IPainter.SpriteSkin);
                bool picture = name == nameof(IPainter.Picture) || name == nameof(IPainter.Shape) || name == nameof(IPainter.ShapeOf);
                if (sprite || picture)
                {
                    string key = (sprite ? "sprite/" : "picture/") + (string)args![0]!;
                    // Indexed clips decode synchronously; full-color outfit sprites use the staged bitmap loader.
                    bool exists = !sprite || !SynchronousHero((string)args![0]!) && Painter.HasSprite((string)args[0]!);
                    if (exists)
                    {
                        if (Lagging != null && !Lagging((string)args![0]!)) Loaded.Add(key);
                        else if (ReleaseAll || HoldOnlyTransient && !_transient) Loaded.Add(key);
                        else if (HoldOnlyTransient && _transient || !Loaded.Contains(key))
                        {
                            Pending.Add(key);
                            if (!_transient) Frames.Missing();
                            else TransientMisses++;
                            return name == nameof(IPainter.HasSprite) ? true : null;
                        }
                    }
                }
                return method.Invoke(Painter, args);
            }
        }
    }
}
