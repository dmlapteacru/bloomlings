using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The level's finale on a phone (<see cref="WinLooks"/>, 2026-12-23): from the moment the rules are won every picture not
    /// seen before comes some draws after it was asked for, as the phone's workers bring it. The finale must never hold the
    /// page (the phone would keep its last frame, stop the clock and drop taps), and the hero's Joy must play on.
    /// </summary>
    public static class WinLoadingCheck
    {
        private const float Step = 1f / 30f;

        public static IEnumerable<string> Run(string root)
        {
            var failures = new List<string>();
            string rounds = Path.Combine(root, "content", "game", "rounds");
            if (!File.Exists(Path.Combine(rounds, "published", "manifest.json")))
            {
                return failures;
            }

            RoundContentSet set = RoundContentSet.Read(path =>
            {
                string file = Path.Combine(rounds, "published", path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            });
            foreach (int level in new[] { 31, 50 })
            {
                string folder = Path.Combine(Path.GetTempPath(), "bloomlings-win-loading-" + Guid.NewGuid().ToString("N"));
                try
                {
                    failures.AddRange(Finale(rounds, set, folder, level));
                }
                finally
                {
                    if (Directory.Exists(folder))
                    {
                        Directory.Delete(folder, true);
                    }
                }
            }

            return failures;
        }

        private static IEnumerable<string> Finale(string rounds, RoundContentSet set, string folder, int level)
        {
            var failures = new List<string>();
            using var painter = new SkiaPainter(540, 1170, new Insets(55, 32), draw: false);
            IPainter proxy = DispatchProxy.Create<IPainter, PhonePictures>();
            var phone = (PhonePictures)(object)proxy;
            phone.Painter = painter;
            var app = new DesignApp(folder, new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>()), new Silence(), false, rounds: set);
            app.Meta.Save.Progression.HighestCompletedLevel = level - 1;
            while (app.Overlays.Count > 0)
            {
                app.CloseOverlay();
            }

            float dt = Step;
            bool Draw()
            {
                painter.Now += dt;
                painter.BeginFrame();
                phone.Begin();
                app.Draw(proxy, dt);
                // A held frame stops the page's clock, as the phone's view does.
                dt = phone.Held.Count > 0 ? 0f : Step;
                return phone.Held.Count == 0;
            }

            void Play(float seconds, Func<bool>? until)
            {
                for (float t = 0f; t < seconds && (until == null || !until()); t += Step)
                {
                    Draw();
                }
            }

            app.GoHome();
            Play(0.3f, null);
            app.LoadLevel(level);
            RoundLevelScreen s = app.Round!;
            s.SkipGuide();
            s.CloseIntro();
            RoundPlayPreview.PlayUntil(s, RoundJson.ReadProof(File.ReadAllText(Path.Combine(rounds, "proofs", $"L{level:0000}.json"))), Play, () => s.Won);
            phone.Late = true;
            for (int i = 0; i < 3000 && s.EndShownAt < 0f; i++)
            {
                Draw();
            }

            int held = 0, frames = 0, still = 0, longest = 0;
            var names = new SortedSet<string>(StringComparer.Ordinal);
            string? last = null;
            for (; frames < 150; frames++)
            {
                if (!Draw())
                {
                    held++;
                    names.UnionWith(phone.Held);
                }

                // The Joy runs from 0.3 s on: a frame of the hero staying longer than a few draws is a hero standing still.
                bool joy = s.UiNow - s.EndShownAt > 0.5f && s.UiNow - s.EndShownAt < 2f;
                still = joy && phone.Hero == last ? still + 1 : 0;
                longest = Math.Max(longest, still);
                last = phone.Hero;
            }

            if (s.EndShownAt < 0f)
            {
                failures.Add($"win loading: L{level}'s finale never came on");
            }

            if (last == null)
            {
                failures.Add($"win loading: L{level}'s finale shows no hero");
            }

            if (held > 0)
            {
                failures.Add($"win loading: L{level}'s finale held the page for {held} of {frames} draws, for {string.Join(", ", names.Take(6))}");
            }

            if (longest > 6)
            {
                failures.Add($"win loading: L{level}'s hero stood still for {longest} draws of its Joy");
            }

            Console.WriteLine($"win loading: L{level}'s finale, {frames} draws with new pictures {PhonePictures.SpriteDraws} to {PhonePictures.PictureDraws} draws late, {phone.Waited} of them late, {held} held, the hero's longest still {longest}");
            return failures;
        }

        /// <summary>
        /// The APK's painter in short: a picture is asked for by drawing it or asking its size (a hero's frame not by
        /// <c>HasSprite</c>, which only says that it exists), comes some draws later, and holds the frame unless it was asked for in passing or while warming.
        /// </summary>
        public class PhonePictures : DispatchProxy, ITransientPictures, IPictureWarmer, IPictureReady
        {
            public const int SpriteDraws = 2, PictureDraws = 5;

            /// <summary>How late a made picture comes here (a slow phone's first launch: more).</summary>
            public int PicturesLate = PictureDraws;

            /// <summary>How late a picture of the game's files comes here.</summary>
            public int SpritesLate = SpriteDraws;

            public IPainter Painter = null!;

            /// <summary>False: everything comes at once (the level's own play); true: what is new comes late.</summary>
            public bool Late;

            /// <summary>What comes late whatever <see cref="Late"/> says: keys starting with this (null: none).</summary>
            public string? LateAlways;

            /// <summary>Whether the workers make something else all the time.</summary>
            public bool Busy;

            private readonly Dictionary<string, int> _due = new Dictionary<string, int>(StringComparer.Ordinal);
            private int _draw;
            private bool _passing;
            private bool _warming;

            /// <summary>The pictures (their keys) shown this draw, without those only warmed.</summary>
            public HashSet<string> Shown { get; } = new HashSet<string>(StringComparer.Ordinal);

            /// <summary>What held the draw.</summary>
            public HashSet<string> Held { get; } = new HashSet<string>(StringComparer.Ordinal);

            /// <summary>What the draw showed the page without: drawn in passing (not only asked for) before it was there.</summary>
            public HashSet<string> Missed { get; } = new HashSet<string>(StringComparer.Ordinal);

            /// <summary>The hero's frame drawn last.</summary>
            public string? Hero { get; private set; }

            /// <summary>How many pictures came late.</summary>
            public int Waited { get; private set; }

            public bool WarmsPictures => true;

            public float WarmProgress => Busy || _due.Values.Any(due => due > _draw) ? 0.5f : 1f;

            /// <summary>Whether the picture has come (<see cref="IPictureReady"/>), without asking for it.</summary>
            public bool PictureReady(string key, Box box) => _due.TryGetValue(Sized(key, box), out int due) && due <= _draw;

            /// <summary>A made picture belongs to its size: another size of it is made anew.</summary>
            private static string Sized(string key, Box box) => "picture/" + key + "@" + (int)Math.Round(box.Width) + "x" + (int)Math.Round(box.Height);

            private readonly Dictionary<string, List<(float Width, float Height, string Sized)>> _sizes = new Dictionary<string, List<(float, float, string)>>(StringComparer.Ordinal);

            /// <summary>Whether a made size near <paramref name="box"/>'s stands in for it, as the APK's painter lets a box growing frame by frame show its nearest one (at most 1.6 times larger or smaller).</summary>
            private bool StandsIn(string key, Box box)
            {
                if (!_sizes.TryGetValue(key, out List<(float Width, float Height, string Sized)>? sizes))
                {
                    return false;
                }

                foreach ((float w, float h, string sized) in sizes)
                {
                    if (Math.Max(w / box.Width, box.Width / w) <= 1.6f && Math.Max(h / box.Height, box.Height / h) <= 1.6f && _due[sized] <= _draw)
                    {
                        return true;
                    }
                }

                return false;
            }

            public void Begin()
            {
                _draw++;
                Held.Clear();
                Missed.Clear();
                Shown.Clear();
            }

            public void Warm(Action draw)
            {
                bool before = _warming;
                _warming = true;
                try
                {
                    Transient(() => ((IPictureWarmer)Painter).Warm(draw));
                }
                finally
                {
                    _warming = before;
                }
            }

            public void Transient(Action draw)
            {
                bool before = _passing;
                _passing = true;
                try
                {
                    draw();
                }
                finally
                {
                    _passing = before;
                }
            }

            protected override object? Invoke(MethodInfo? method, object?[]? args)
            {
                string name = method!.Name;
                bool sprite = name is nameof(IPainter.SpriteSize) or nameof(IPainter.SpriteAlpha) or nameof(IPainter.Sprite)
                    or nameof(IPainter.SpritePart) or nameof(IPainter.SpriteTint) or nameof(IPainter.SpriteSkin);
                bool exists = name == nameof(IPainter.HasSprite);
                if (exists && PainterBase.IsHeroFrame((string)args![0]!))
                {
                    return method.Invoke(Painter, args);
                }

                sprite |= exists;
                if (sprite || name == nameof(IPainter.Picture))
                {
                    string asked = (string)args![0]!;
                    Box box = sprite ? default : (Box)args[1]!;
                    if (!sprite && (box.Width <= 0f || box.Height <= 0f))
                    {
                        return null;
                    }

                    string key = sprite ? "sprite/" + asked : Sized(asked, box);
                    if (!sprite || Painter.HasSprite(asked))
                    {
                        if (!_due.TryGetValue(key, out int due))
                        {
                            bool late = Late || (LateAlways != null && asked.StartsWith(LateAlways, StringComparison.Ordinal));
                            due = _draw + (!late ? 0 : sprite ? SpritesLate : PicturesLate);
                            Waited += late ? 1 : 0;
                            _due.Add(key, due);
                            if (!sprite)
                            {
                                if (!_sizes.TryGetValue(asked, out List<(float, float, string)>? sizes))
                                {
                                    _sizes.Add(asked, sizes = new List<(float, float, string)>());
                                }

                                sizes.Add((box.Width, box.Height, key));
                            }
                        }

                        if (due > _draw && (sprite || _warming || !StandsIn(asked, box)))
                        {
                            if (!_passing)
                            {
                                Held.Add(key);
                            }
                            else if (!_warming && (name is nameof(IPainter.Sprite) or nameof(IPainter.SpritePart) or nameof(IPainter.SpriteTint) or nameof(IPainter.SpriteSkin) or nameof(IPainter.Picture)))
                            {
                                Missed.Add(key);
                            }

                            return exists ? true : null;
                        }

                        if (!sprite && !_warming)
                        {
                            Shown.Add(asked);
                        }

                        if (name is nameof(IPainter.Sprite) or nameof(IPainter.SpritePart) && !_passing && PainterBase.IsHeroFrame(asked))
                        {
                            Hero = asked;
                        }
                    }
                }

                return method.Invoke(Painter, args);
            }
        }
    }
}
