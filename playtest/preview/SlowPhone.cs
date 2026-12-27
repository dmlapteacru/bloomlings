using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Rounds;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// An event's page played on a slow phone: a file's picture comes half a second late, a made one a whole second, and a frame that is held stops the page's clock, as the
    /// phone's view does. A <see cref="Part"/> that holds the page, or draws it without a picture, is a failure. The trail events' pages
    /// (<see cref="TrailLoadingCheck"/>) and the bingo's (<see cref="BingoLoadingCheck"/>) are played on it.
    /// </summary>
    internal sealed class SlowPhone : IDisposable
    {
        public const float Step = 1f / 30f;

        private const int Late = 15, MadeLate = 30;

        private readonly string _what;
        private readonly string _root;
        private readonly EventPack _pack;
        private readonly List<string> _failures;
        private readonly IPainter _proxy;
        private readonly WinLoadingCheck.PhonePictures _phone;
        private readonly SortedSet<string> _names = new SortedSet<string>(StringComparer.Ordinal);
        private float _dt = Step;
        private int _held, _missed;

        /// <summary>A fresh app in <paramref name="folder"/> with the one series <paramref name="pack"/>, 30 levels won, Home shown, everything still at hand.</summary>
        public SlowPhone(string what, string root, EventPack pack, string folder, List<string> failures)
        {
            (_what, _root, _pack, _failures) = (what, root, pack, failures);
            Painter = new SkiaPainter(540, 1170, new Insets(55, 32), draw: false);
            _proxy = DispatchProxy.Create<IPainter, WinLoadingCheck.PhonePictures>();
            _phone = (WinLoadingCheck.PhonePictures)(object)_proxy;
            _phone.Painter = Painter;
            _phone.SpritesLate = Late;
            _phone.PicturesLate = MadeLate;
            RoundContentSet rounds = RoundContentSet.Read(path =>
            {
                string file = Path.Combine(root, "content", "game", "rounds", "published", path);
                return File.Exists(file) ? File.ReadAllBytes(file) : null;
            });
            App = new DesignApp(folder, new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>()), new Silence(), false, rounds: rounds, events: new[] { pack });
            App.Meta.Save.Progression.HighestCompletedLevel = 30;
            while (App.Overlays.Count > 0)
            {
                App.CloseOverlay();
            }

            App.GoHome();
        }

        public DesignApp App { get; }

        public SkiaPainter Painter { get; }

        /// <summary>How many draws the part now played has had.</summary>
        public int Draws { get; private set; }

        /// <summary>From now on what is new comes late.</summary>
        public void Slow() => _phone.Late = true;

        public void Fail(string problem) => _failures.Add($"{_what}, {problem}");

        /// <summary>The next frame.</summary>
        public void Draw()
        {
            Painter.Now += _dt;
            Painter.BeginFrame();
            _phone.Begin();
            App.Draw(_proxy, _dt);
            Draws++;
            if (_phone.Held.Count > 0)
            {
                _held++;
                _names.UnionWith(_phone.Held);
            }

            if (_phone.Missed.Count > 0)
            {
                _missed++;
                _names.UnionWith(_phone.Missed);
            }

            _dt = _phone.Held.Count > 0 ? 0f : Step;
        }

        /// <summary>
        /// What is played in <paramref name="act"/> must never hold the page nor miss a picture (<paramref name="counts"/>; else it is only told). Under a loading's cover what comes up
        /// is drawn for its pictures, so there none counts as missed (<paramref name="covered"/>).
        /// </summary>
        public void Part(string what, Action act, bool counts = true, bool covered = false)
        {
            (Draws, _held, _missed) = (0, 0, 0);
            _names.Clear();
            act();
            string names = string.Join(", ", _names.Take(6));
            Console.WriteLine($"{_what}, {what}, {Draws} draws, {_held} held, {_missed} with a picture missing" + (names.Length > 0 ? " (" + names + ")" : string.Empty));
            if (counts && _held > 0)
            {
                Fail($"{what} held the page for {_held} of {Draws} draws, for {names}");
            }

            if (counts && !covered && _missed > 0)
            {
                Fail($"{what} was drawn without a picture for {_missed} of {Draws} draws: {names}");
            }
        }

        public void For(float seconds) => Play(seconds, null);

        /// <summary>Plays on until <paramref name="there"/>, half a minute at most; a failure when it never was.</summary>
        public void Until(string what, Func<bool> there)
        {
            int most = Draws + 900;
            while (Draws < most && !there())
            {
                Draw();
            }

            if (!there())
            {
                Fail($"{what} never came");
            }
        }

        public void Tap(Box box) => Painter.Dispatch(box.CenterX, box.CenterY);

        /// <summary>The level <paramref name="play"/> opens, won by its saved solution (level <paramref name="level"/>'s), its finale up and its button ready.</summary>
        public void Win(Action play, int level)
        {
            Part("the loading into the level", () =>
            {
                play();
                Until("the level", InLevel);
            }, covered: true);
            RoundLevelScreen round = App.Round!;
            round.SkipGuide();
            round.CloseIntro();
            string proof = Path.Combine(_root, "content", "events", _pack.Id, "game", "proofs", $"L{level:0000}.json");
            RoundPlayPreview.PlayUntil(round, RoundJson.ReadProof(File.ReadAllText(proof)), Play, () => round.Won);
            Until("the finale", () => round.EndShownAt >= 0f && round.UiNow - round.EndShownAt >= WinLooks.TapAt + 0.2f);
        }

        /// <summary>Whether a level is played, the loading gone from it.</summary>
        public bool InLevel() => App.Screen == Screen.RoundLevel && App.Round != null && !App.Transitioning;

        private void Play(float seconds, Func<bool>? until)
        {
            for (float t = 0f; t < seconds && (until == null || !until()); t += Step)
            {
                Draw();
            }
        }

        public void Dispose()
        {
            App.Dispose();
            Painter.Dispose();
        }

        /// <summary>Plays <paramref name="check"/> with an empty folder of its own, gone afterwards.</summary>
        public static void InFolder(string name, Action<string> check)
        {
            string folder = Path.Combine(Path.GetTempPath(), $"bloomlings-{name}-" + Guid.NewGuid().ToString("N"));
            try
            {
                check(folder);
            }
            finally
            {
                if (Directory.Exists(folder))
                {
                    Directory.Delete(folder, true);
                }
            }
        }
    }
}
