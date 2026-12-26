// Worked example, the drawing of an opening and its film as a draft (skill bloomlings-motion §1, §5, §7).
// What it shows: the order of layers of a thing that opens (Present), Kit.Cell, a Film that is no page of the app, the poses checked before it films (Checks).
// To see it move: render the props, run sheets.py and snowfield.py, lay their two pictures into Decor and the three .cs files into playtest/preview, and give Program.cs
//     else if (args[i] == "--winter-present-motion" && i + 1 < args.Length) { return WinterPresentFilm.Run(Path.GetFullPath(args[i + 1])); }
// In no build as it lies here.
using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The winter present on a snowy ground (<c>--winter-present-motion &lt;dir&gt;</c>): checks its poses, writes stills and films the opening
    /// (<see cref="WinterPresentLook"/>). A draft for the owner: the game does not carry it.
    /// </summary>
    internal static class WinterPresentFilm
    {
        private const string Ground = PainterBase.DecorPrefix + "winterpresent-ground.jpg";

        /// <summary>It waits this long in the film before it opens, and rests that long after.</summary>
        private const float Waits = 0.8f, Rests = 0.5f;

        public static int Run(string folder)
        {
            string[] wrong = Checks().ToArray();
            foreach (string line in wrong)
            {
                Console.WriteLine("FAIL " + line);
            }

            if (wrong.Length > 0)
            {
                return 1;
            }

            using var film = new Film(folder, (p, now) => Draw(p, now - Waits), shape: "16x9");
            film.Until(0.02f);
            film.Still(Path.Combine(folder, "still-shut.png"));
            using (var still = new Film(Path.Combine(folder, "stills"), (p, now) => Draw(p, now - Waits), shape: "16x9"))
            {
                foreach ((float at, string name) in new[] { (0.60f, "rocking"), (1.05f, "lid-up"), (1.38f, "lid-over"), (2.35f, "star"), (4.3f, "open") })
                {
                    still.Until(at + Waits);
                    still.Still(Path.Combine(folder, "still-" + name + ".png"));
                }
            }

            film.Shoot(Waits - 0.02f, "it waits");
            film.Shoot(WinterPresentLook.Opens, "it rocks");
            film.Shoot(WinterPresentLook.StarLeaves, "the lid, the light, the star");
            film.Shoot(WinterPresentLook.Seconds - WinterPresentLook.Opens - WinterPresentLook.StarLeaves + Rests, "it flies away");
            return 0;
        }

        // ------------------------------------------------------------------ the drawing

        private static void Draw(SkiaPainter p, float s)
        {
            p.Sprite(Ground, new Box(0f, 0f, p.Width, p.Width * 1920f / 1080f));
            Present(p, 0.40f * p.Width, 0.700f * p.Height, 0.170f * p.Width, s);
        }

        /// <summary>The whole stop <paramref name="s"/> seconds after it began to open; (x, y) the ground under its middle, <paramref name="u"/> screen pixels a unit.</summary>
        private static void Present(IPainter p, float x, float y, float u, float s)
        {
            float open = s - WinterPresentLook.Opens;
            bool off = open >= 0f;
            var box = WinterPresentLook.Box(s);
            var lid = WinterPresentLook.Lid(Math.Max(0f, open));
            var light = WinterPresentLook.Light(s);
            var star = WinterPresentLook.Star(Math.Max(0f, open));
            float lx = x + (lid.X * u), ly = y - (lid.Y * u), landing = y - (WinterPresentLook.LidGround * u);

            // The ground's shadows, the light behind it all, the snow it stands in.
            float on = 1f - Motion.Smooth(open / 0.35f);
            Kit.Cell(p, WinterPresentSheet.CastLow, x, y, u, alpha: 1f - on);
            Kit.Cell(p, WinterPresentSheet.CastWhole, x, y, u, alpha: on);
            if (off)
            {
                Kit.Cell(p, WinterPresentSheet.Shade, lx, landing - (0.10f * u), 2.3f * u, alpha: 0.55f * Motion.Smooth(open / 0.3f) * (0.35f + (0.65f * lid.Near)));
                Kit.Cell(p, WinterPresentSheet.CastLid, x + (WinterPresentLook.LidX * u), landing - (0.17f * u), u, alpha: 0.62f * lid.Near);
                float glow = light.Alpha * Motion.Smooth(open / 0.25f);
                Kit.Cell(p, WinterPresentSheet.Rays, x, y - (1.25f * u), 6.6f * light.Size * u, -12f + (open * 8f), 0.95f * glow);
                Kit.Cell(p, WinterPresentSheet.Rays, x, y - (1.25f * u), 5.0f * light.Size * u, 16f - (open * 9f), 0.60f * glow);
                Kit.Cell(p, WinterPresentSheet.Glow, x, y - (1.25f * u), 5.0f * light.Size * u, alpha: 0.85f * glow);
            }

            Kit.Cell(p, WinterPresentSheet.DriftBack, x, y, u);
            Flakes(p, x, y, u, open, false);

            // The box, about the corner it leans on; pressed down it stays on its foot.
            float foot = y + (0.12f * u);
            p.PushRotate(box.Turn, x + (box.Pivot * u), foot);
            p.PushSquash(1f + ((1f - box.Tall) * 0.6f), box.Tall, x, foot);
            float parts = Motion.Smooth(s / 0.12f);
            if (parts > 0f)
            {
                Kit.Cell(p, WinterPresentSheet.Low, x, y, u);
                Kit.Cell(p, WinterPresentSheet.Glow, x, y - (0.98f * u), 2.5f * u, alpha: light.Alpha);
                Flakes(p, x, y, u, open, true);
                if (off && star.Y - (0.62f * star.Size) < WinterPresentLook.Rim)
                {
                    Star(p, x, y, u, open, star);
                }

                Kit.Cell(p, WinterPresentSheet.Front, x, y, u);
                if (!off)
                {
                    Kit.Cell(p, WinterPresentSheet.LidShut, x, y - ((WinterPresentSheet.LidUp + WinterPresentLook.LidHop(s)) * u), u);
                }
            }

            // Shut, it is one picture; it gives way to its parts as it begins to rock (the same places, so only the lid's own shade goes).
            Kit.Cell(p, WinterPresentSheet.Whole, x, y, u, alpha: 1f - parts);
            p.PopTransform();
            p.PopTransform();

            Kit.Cell(p, WinterPresentSheet.DriftFront, x, y, u);
            p.PushRotate(WinterPresentLook.Sprig(s), x - (0.50f * u), y + (0.19f * u));
            Kit.Cell(p, WinterPresentSheet.Sprig, x, y, u);
            p.PopTransform();
            Kit.Cell(p, WinterPresentSheet.Lap, x, y, u);
            if (!off)
            {
                Heap(p, x, landing, u);
                return;
            }

            // The lid turns about the point it touches the snow with once it lies there.
            float after = open - WinterPresentLook.LidSeconds;
            p.PushRotate(lid.Turn, lx, after > 0f ? landing : ly);
            Kit.Cell(p, after >= 0f ? WinterPresentSheet.LidRest : WinterPresentSheet.Lid[lid.Moment], lx, ly, u);
            p.PopTransform();
            Heap(p, x, landing, u);
            for (int i = 0; i < WinterPresentLook.Puffs; i++)
            {
                var q = WinterPresentLook.Puff(i, after);
                Kit.Cell(p, WinterPresentSheet.Puff, lx + (q.X * u), landing - (q.Y * u), q.Size * u, alpha: q.Alpha);
            }

            if (star.Y - (0.62f * star.Size) >= WinterPresentLook.Rim)
            {
                Star(p, x, y, u, open, star);
            }
        }

        private static void Flakes(IPainter p, float x, float y, float u, float open, bool inside)
        {
            for (int i = 0; open > 0f && i < WinterPresentLook.Flakes; i++)
            {
                var f = WinterPresentLook.Flake(i, open);
                if (f.Inside == inside)
                {
                    Kit.Cell(p, WinterPresentSheet.Flakes[i % 2], x + (f.X * u), y - (f.Y * u), f.Size * u, f.Turn, f.Alpha);
                }
            }
        }

        /// <summary>The little heap the lid comes down behind.</summary>
        private static void Heap(IPainter p, float x, float landing, float u) => Kit.Cell(p, WinterPresentSheet.Heap, x + ((WinterPresentLook.LidX - 0.10f) * u), landing + (0.04f * u), u);

        private static void Star(IPainter p, float x, float y, float u, float open, (float X, float Y, float Turn, float Size, float Away) star)
        {
            if (star.Away > 0f && star.Away < 1f)
            {
                // What it leaves behind on its way: lights where it was a moment ago.
                for (int i = 5; i >= 1; i--)
                {
                    var then = WinterPresentLook.Star(open - (0.035f * i));
                    Kit.Cell(p, WinterPresentSheet.Glow, x + ((then.X + (0.16f * (float)Math.Sin(i * 2.3f))) * u), y - ((then.Y - 0.35f) * u), (1.0f - (0.12f * i)) * u, alpha: 0.75f * Motion.Smooth(star.Away * 12f) * (1f - (0.13f * i)));
                }
            }

            Kit.Cell(p, WinterPresentSheet.Glow, x + (star.X * u), y - (star.Y * u), 2.5f * star.Size * u, alpha: 0.55f * Motion.Smooth((star.Y - 1.2f) / 0.9f));
            Kit.Cell(p, WinterPresentSheet.Star, x + (star.X * u), y - (star.Y * u), star.Size * u, star.Turn);
        }

        // ------------------------------------------------------------------ the checks (skill bloomlings-motion §6)

        private static List<string> Checks()
        {
            var bad = new List<string>();
            const float Step = 1f / 120f;
            void Steady(string name, Func<float, float> f, float most, float from = -1f, float to = 9f, bool still = true)
            {
                float was = f(from), jump = 0f, when = 0f;
                for (float t = from + Step; t <= to; t += Step)
                {
                    float v = f(t);
                    if (float.IsNaN(v) || float.IsInfinity(v))
                    {
                        bad.Add($"{name} is not a number at {t:0.00} s");
                        return;
                    }

                    if (Math.Abs(v - was) > jump)
                    {
                        (jump, when) = (Math.Abs(v - was), t);
                    }

                    was = v;
                }

                Console.WriteLine($"  {name}: its largest step in 1/120 s is {jump:0.0000} at {when:0.00} s");
                if (jump > most)
                {
                    bad.Add($"{name} jumps by {jump:0.000} at {when:0.00} s");
                }

                if (still && Math.Abs(f(to) - f(to - 1f)) > 0.001f)
                {
                    bad.Add($"{name} does not come to rest");
                }
            }

            Steady("the box's turn", s => WinterPresentLook.Box(s).Turn, 1.0f);
            Steady("the box's height", s => WinterPresentLook.Box(s).Tall, 0.012f);
            Steady("the lid's hop", WinterPresentLook.LidHop, 0.035f);
            Steady("the lid's x", s => WinterPresentLook.Lid(s).X, 0.03f);
            Steady("the lid's height", s => WinterPresentLook.Lid(s).Y, 0.10f);
            Steady("the lid's whole turn", s => WinterPresentLook.Lid(s).Turn + (WinterPresentSheet.LidTurn * WinterPresentLook.Lid(s).Moment / (WinterPresentSheet.Lid.Length - 1f)), 1.6f);
            Steady("the light", s => WinterPresentLook.Light(s).Alpha, 0.12f);
            Steady("the star's x", s => WinterPresentLook.Star(s).X, 0.01f, to: 3f, still: false);
            Steady("the star's height", s => WinterPresentLook.Star(s).Y, 0.32f, to: 3f, still: false);
            Steady("the star's turn", s => WinterPresentLook.Star(s).Turn, 0.9f, to: 3f, still: false);
            Steady("the star's size", s => WinterPresentLook.Star(s).Size, 0.05f);
            Steady("the sprig's turn", WinterPresentLook.Sprig, 1.2f);
            for (int i = 0; i < WinterPresentLook.Flakes; i++)
            {
                int k = i;
                Steady("flake " + k + "'s opacity", s => WinterPresentLook.Flake(k, s).Alpha, 0.12f);
            }

            foreach (SheetCell cell in new List<SheetCell>(WinterPresentSheet.Lid) { WinterPresentSheet.Whole, WinterPresentSheet.Low, WinterPresentSheet.Front, WinterPresentSheet.Star })
            {
                if (cell.Source.Left < 0f || cell.Source.Top < 0f)
                {
                    bad.Add("a cell lies outside its sheet");
                }
            }

            return bad;
        }
    }
}
