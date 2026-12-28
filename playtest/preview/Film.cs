using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The one way to film a page of the app, or a draft that is no page of it, at its true speed (the films of 2026-12-25 first came out twice as fast: <see cref="Fixtures"/>' own
    /// run steps at least 1/30 s, whatever it is asked). A film is played from its start: <see cref="Until"/> plays on without keeping, <see cref="Shoot"/>
    /// keeps every frame, frame n at n / <see cref="Fps"/> seconds, <see cref="Still"/> one picture at the phone's own size. When it is done it
    /// prints the ffmpeg command with the right rate.
    /// <code>
    /// using var film = new Film(content, dir, "egg-trail", wins: 60);
    /// film.App.OpenTrail(...);  film.Until(0.5f);  film.Shoot(3f);  film.Tap(box);  film.Shoot(2f);
    ///
    /// using var draft = new Film(dir, (p, now) => Draw(p, now), shape: "16x9");
    /// draft.Shoot(4f);
    /// </code>
    /// Strips of its consecutive frames: <c>tools/artkit/strip.py</c>. A long film is shared between processes, each writing its own frames into the
    /// one folder: <c>BLOOMLINGS_FRAME_FROM</c> (the first one written) and <c>BLOOMLINGS_FRAME_UNTIL</c> (the first one not); empty the folder before.
    /// </summary>
    internal sealed class Film : IDisposable
    {
        private static readonly int From = int.TryParse(Environment.GetEnvironmentVariable("BLOOMLINGS_FRAME_FROM"), out int from) ? from : 0;

        private static readonly int UntilFrame = int.TryParse(Environment.GetEnvironmentVariable("BLOOMLINGS_FRAME_UNTIL"), out int until) ? until : int.MaxValue;

        private readonly string _folder;

        private readonly DesignApp? _app;

        private readonly Action<SkiaPainter, float>? _scene;

        private readonly int _width, _height;

        private readonly List<(string Name, int From)> _parts = new List<(string, int)>();

        /// <summary>A film in <paramref name="folder"/> of the app <paramref name="app"/> makes in its own empty data folder, at <paramref name="fps"/> frames a second, its frames <paramref name="width"/> pixels wide; <paramref name="shape"/> another phone's (16x9, 19.5x9, 21x9) or a tablet's (4x3) screen.</summary>
        public Film(string folder, string name, Func<string, SkiaPainter, DesignApp> app, int fps = 60, int width = 720, string? shape = null)
            : this(folder, fps, width, shape)
        {
            string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "film-" + name);
            if (Directory.Exists(data))
            {
                Directory.Delete(data, recursive: true);
            }

            Directory.CreateDirectory(data);
            _app = app(data, P);
        }

        /// <summary>A film of a scene that is no page of the app (a draft for the owner, a prop's own show): <paramref name="scene"/> draws the whole screen at the film's clock, which starts at 0.</summary>
        public Film(string folder, Action<SkiaPainter, float> scene, int fps = 60, int width = 720, string? shape = null)
            : this(folder, fps, width, shape)
        {
            _scene = scene;
        }

        private Film(string folder, int fps, int width, string? shape)
        {
            _folder = folder;
            Fps = fps;
            Directory.CreateDirectory(folder);
            bool shared = From > 0 || UntilFrame < int.MaxValue;
            foreach (string old in shared ? Array.Empty<string>() : Directory.GetFiles(folder, "*.jpg"))
            {
                File.Delete(old);
            }

            (int w, int h, Insets insets) = shape switch { "16x9" => (1080, 1920, new Insets(63, 0)), "21x9" => (1080, 2520, new Insets(120, 70)), "4x3" => (1536, 2048, new Insets(48, 32)), _ => (1080, 2340, new Insets(110, 63)) };
            P = new SkiaPainter(w, h, insets);
            (_width, _height) = (width, (int)Math.Round(width * h / (float)w / 2f) * 2);
        }

        /// <summary>A film of a fresh app with <paramref name="wins"/> levels won, Home shown and at rest.</summary>
        public Film(ContentSet content, string folder, string name, int wins = 57, int fps = 60, int width = 720, string? shape = null)
            : this(folder, name, (data, p) => Fixtures.FilmApp(data, content, wins, p), fps, width, shape)
        {
        }

        public SkiaPainter P { get; }

        public DesignApp App => _app ?? throw new InvalidOperationException("This film is of a scene, not of the app.");

        /// <summary>The app's clock, or the scene's.</summary>
        public float Now => _app?.Now ?? P.Now;

        public int Fps { get; }

        /// <summary>The frames kept so far.</summary>
        public int Frames { get; private set; }

        /// <summary>Plays <paramref name="seconds"/> on without keeping a frame.</summary>
        public void Skip(float seconds) => Until(Now + seconds);

        /// <summary>Plays on until the clock stands at <paramref name="clock"/>, exactly.</summary>
        public void Until(float clock)
        {
            for (float left = clock - Now; left > 0.0005f; left = clock - Now)
            {
                Step(Math.Min(1f / 60f, left));
            }
        }

        /// <summary>Plays on until <paramref name="done"/>, at most <paramref name="atMost"/> seconds; says so when it never was.</summary>
        public void Until(Func<bool> done, float atMost = 20f)
        {
            for (float end = Now + atMost; !done();)
            {
                if (Now > end)
                {
                    throw new InvalidOperationException("The film waited " + atMost.ToString(CultureInfo.InvariantCulture) + " s for a moment that did not come.");
                }

                Step(1f / 60f);
            }
        }

        /// <summary>Films the next <paramref name="seconds"/>; <paramref name="part"/> names them in the report.</summary>
        public void Shoot(float seconds, string? part = null) => During(seconds, null, part);

        /// <summary>Films the next <paramref name="seconds"/>, doing <paramref name="each"/> before every frame (a finger that scrolls, a view that glides).</summary>
        public void During(float seconds, Action? each, string? part = null)
        {
            if (part != null)
            {
                _parts.Add((part, Frames));
            }

            float start = Now;
            int count = (int)Math.Round(seconds * Fps);
            for (int i = 1; i <= count; i++)
            {
                each?.Invoke();
                Until(start + (i / (float)Fps));
                if (Frames >= From && Frames < UntilFrame)
                {
                    Keep(Path.Combine(_folder, Frames.ToString("00000", CultureInfo.InvariantCulture) + ".jpg"), _width, _height);
                }

                Frames++;
            }
        }

        /// <summary>A finger's tap in the middle of <paramref name="box"/>.</summary>
        public void Tap(Box box)
        {
            P.Dispatch(box.CenterX, box.CenterY);
            Step(1f / 60f);
        }

        /// <summary>The page as it stands, at the phone's own size.</summary>
        public void Still(string file) => File.WriteAllBytes(file, P.Png());

        private void Step(float seconds)
        {
            P.Now += seconds;
            P.BeginFrame();
            if (_app != null)
            {
                _app.Draw(P, seconds);
            }
            else
            {
                _scene!(P, P.Now);
            }
        }

        private void Keep(string file, int width, int height)
        {
            using SKImage frame = P.Snapshot();
            using SKBitmap full = SKBitmap.FromImage(frame);
            using SKBitmap small = full.Resize(new SKImageInfo(width, height), new SKSamplingOptions(SKCubicResampler.Mitchell));
            using SKData jpg = small.Encode(SKEncodedImageFormat.Jpeg, 95);
            using FileStream f = File.Create(file);
            jpg.SaveTo(f);
        }

        public void Dispose()
        {
            for (int i = 0; i < _parts.Count; i++)
            {
                int to = i + 1 < _parts.Count ? _parts[i + 1].From : Frames;
                Console.WriteLine($"  {_parts[i].Name}: {_parts[i].From / (float)Fps:0.0}-{to / (float)Fps:0.0} s");
            }

            Console.WriteLine($"{Frames} frames, {Frames / (float)Fps:0.0} s: ffmpeg -framerate {Fps} -i {_folder}/%05d.jpg -c:v libx264 -crf 20 -pix_fmt yuv420p -movflags +faststart film.mp4");
            P.Dispose();
        }
    }

    public static partial class Fixtures
    {
        /// <summary>A fresh app for a <see cref="Film"/>: <paramref name="wins"/> levels won, every card closed, Home shown and at rest.</summary>
        internal static DesignApp FilmApp(string data, ContentSet content, int wins, SkiaPainter p)
        {
            DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, wins);
            CloseAll(app);
            RunTo(app, p, 1.5f);
            return app;
        }
    }
}
