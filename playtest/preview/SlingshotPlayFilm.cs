using System;
using System.Globalization;
using System.IO;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// A new player's whole run on one of Slingshot+'s tables, on film (<c>--slingshot-play &lt;table&gt; &lt;seed&gt; &lt;out dir&gt; [shots] [shape]</c>):
    /// the casual bot's shots one after another as the page draws them, sixteen moments of each on a sheet of its own (counted from the
    /// strike), so what a shot looks like on a half fallen table is seen too, and not only on one as set.
    /// </summary>
    internal static class SlingshotPlayFilm
    {
        private static readonly float[] Moments = { -0.06f, 0.03f, 0.1f, 0.18f, 0.27f, 0.37f, 0.48f, 0.6f, 0.75f, 0.92f, 1.12f, 1.4f, 1.75f, 2.2f, 2.8f, 3.6f };

        public static int Run(string table, int seed, string folder, int shots, string shape)
        {
            const int Columns = 8, Wide = 300;
            Directory.CreateDirectory(folder);
            int dash = table.IndexOf('-');
            var stages = SlingshotReview.Named(dash > 0 ? table.Substring(0, dash) : string.Empty);
            int stage = int.Parse(table.AsSpan(dash + 1), provider: CultureInfo.InvariantCulture) - 1;
            string[] sides = shape.Split('x');
            int tall = (int)(1080 * float.Parse(sides[0], CultureInfo.InvariantCulture) / float.Parse(sides[1], CultureInfo.InvariantCulture));
            using var p = new SkiaPainter(1080, tall, new Insets(tall > 2000 ? 110 : 60, tall > 2000 ? 63 : 0));
            SlingshotRegions r = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
            VolumeViewport view = SlingshotPhysicsLook.View(r);
            var session = new SlingshotPhysicsSession();
            session.Show(stage, stages);
            var random = new Random((seed * 7919) + stage);
            float now = 0f;
            session.Update(now);
            int top = Math.Max(0, (int)view.Y(5.2f)), height = Math.Min(tall, (int)view.Y(-3f)) - top, high = height * Wide / 1080;
            using var ink = new SKPaint { Color = SKColors.Black, IsAntialias = true };
            using var font = new SKFont(SKTypeface.Default, 17f);
            for (int shot = 1; shot <= shots && !session.Game.StageCleared; shot++)
            {
                SlingshotPhysicsGame game = session.Game;
                (float u, float v) = SlingshotPhysicsBot.Casual(game, random);
                string at = game.ItemAt(u, v)?.Item.Kind.ToString() ?? "nothing";
                int before = game.Items.Count;
                game.AddAcorns(1);
                float fired = now;
                session.FireAt(u, v);
                using SKSurface sheet = SKSurface.Create(new SKImageInfo((Wide * Columns) + 8, ((high + 24) * (Moments.Length / Columns)) + 8));
                sheet.Canvas.Clear(SKColors.White);
                for (int k = 0; k < Moments.Length; k++)
                {
                    float until = fired + SlingshotPhysicsGame.FlightSeconds + Moments[k];
                    while (now + 1e-4f < until)
                    {
                        session.Update(now += Math.Min(1f / 60f, until - now));
                    }

                    p.BeginFrame();
                    SlingshotPhysicsScreen.Moment(p, r, session);
                    using SKImage image = p.Snapshot();
                    int x = 4 + (k % Columns * Wide), y = 4 + (k / Columns * (high + 24));
                    sheet.Canvas.DrawImage(image, new SKRect(0, top, 1080, top + height), new SKRect(x, y, x + Wide - 4, y + high), new SKSamplingOptions(SKCubicResampler.Mitchell));
                    sheet.Canvas.DrawText($"{Moments[k]:0.00} s, {game.Items.Count} left of {before}{(game.Busy ? string.Empty : ", over")}", x + 6, y + high + 18, font, ink);
                }

                while (session.Game.Busy)
                {
                    session.Update(now += 1f / 60f);
                }

                string file = Path.Combine(folder, $"{table}-{seed}-{shot:00}.png");
                using SKImage film = sheet.Snapshot();
                using SKData data = film.Encode(SKEncodedImageFormat.Png, 90);
                File.WriteAllBytes(file, data.ToArray());
                Console.WriteLine($"{file}: at {at} ({u:0.00}, {v:0.00}), {before} to {session.Game.Items.Count}, {now - fired - SlingshotPhysicsGame.FlightSeconds:0.0} s");
            }

            return 0;
        }

        /// <summary>
        /// A player in a hurry on film (<c>quick</c> after the rest): a tap about every second at a thing seen, one in three of them too early, and ten
        /// moments of each second as the page draws them, a row a second, with the rings, Twig and the sack: how shots over each other look.
        /// </summary>
        public static int Quick(string table, int seed, string folder, int taps, string shape)
        {
            const int Columns = 10, Rows = 4, Wide = 270;
            Directory.CreateDirectory(folder);
            int dash = table.IndexOf('-');
            string[] sides = shape.Split('x');
            int tall = (int)(1080 * float.Parse(sides[0], CultureInfo.InvariantCulture) / float.Parse(sides[1], CultureInfo.InvariantCulture));
            using var p = new SkiaPainter(1080, tall, new Insets(tall > 2000 ? 110 : 60, tall > 2000 ? 63 : 0));
            SlingshotRegions r = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
            VolumeViewport view = SlingshotPhysicsLook.View(r);
            var session = new SlingshotPhysicsSession();
            session.Show(int.Parse(table.AsSpan(dash + 1), provider: CultureInfo.InvariantCulture) - 1, SlingshotReview.Named(dash > 0 ? table.Substring(0, dash) : string.Empty));
            SlingshotPhysicsGame game = session.Game;
            game.AddAcorns(taps);
            var random = new Random(seed);
            float now = 0f, next = 0.1f;
            session.Update(now);
            int top = Math.Max(0, (int)view.Y(5.2f)), high = (tall - top) * Wide / 1080, line = high + 22;
            using var ink = new SKPaint { Color = SKColors.Black, IsAntialias = true };
            using var font = new SKFont(SKTypeface.Default, 15f);
            for (int sheetAt = 1; (taps > 0 || game.Busy || session.WindUp.Playing(now)) && sheetAt <= 20; sheetAt++)
            {
                using SKSurface sheet = SKSurface.Create(new SKImageInfo((Wide * Columns) + 8, (line * Rows) + 8));
                sheet.Canvas.Clear(SKColors.White);
                for (int k = 0; k < Columns * Rows; k++)
                {
                    string did = string.Empty;
                    for (int f = 0; f < 6; f++)
                    {
                        session.Update(now += 1f / 60f);
                        if (taps > 0 && now >= next && game.Items.Count > 0)
                        {
                            taps--;
                            (float u, float v) = SlingshotPhysicsBot.Casual(game, random);
                            bool early = session.WindUp.Playing(now), taken = session.Taps.Tap(game, u, v, now, out _);
                            did = $" tap{(taken ? early ? ", next" : string.Empty : " lost")} at {game.ItemAt(u, v)?.Item.Kind.ToString() ?? "nothing"}";
                            next = now + (random.Next(3) == 0 ? 0.65f : 1.05f);
                        }
                    }

                    p.BeginFrame();
                    SlingshotPhysicsScreen.Moment(p, r, session);
                    SlingshotPhysicsScreen.AtTheBottom(p, r, session, now);
                    using SKImage image = p.Snapshot();
                    int x = 4 + (k % Columns * Wide), y = 4 + (k / Columns * line);
                    sheet.Canvas.DrawImage(image, new SKRect(0, top, 1080, tall), new SKRect(x, y, x + Wide - 3, y + high), new SKSamplingOptions(SKCubicResampler.Mitchell));
                    sheet.Canvas.DrawText($"{now:0.0} s, {game.Items.Count} left{(game.Busy ? string.Empty : ", still")}{did}", x + 4, y + high + 16, font, ink);
                }

                string file = Path.Combine(folder, $"{table}-{seed}-quick-{sheetAt:00}.png");
                using SKImage film = sheet.Snapshot();
                using SKData data = film.Encode(SKEncodedImageFormat.Png, 90);
                File.WriteAllBytes(file, data.ToArray());
                Console.WriteLine($"{file}: to {now:0.0} s, {game.Items.Count} left, {game.Shots.Count} shots over each other, combo {game.Combo.Count}");
            }

            return 0;
        }
    }
}
