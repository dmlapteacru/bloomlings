using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The draft's film (<c>--memory-film &lt;dir&gt;</c>, 30 frames a second): Earth Day's Collect, the scene turning into a photo that
    /// flies into Home's avatar, the guide's three taps, the open photo and its close, then the new achievements seen and gone.
    /// </summary>
    public static partial class Fixtures
    {
        public static void MemoryFilm(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            string data = Path.Combine(Path.GetTempPath(), "memory-film-" + Guid.NewGuid().ToString("N")), other = data + "-b";
            Directory.CreateDirectory(data);
            Directory.CreateDirectory(other);
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));

            // The event at its rewards, and the Home the player comes back to.
            DesignApp ended = Progressed(new DesignApp(data, content, new Silence(), false), content, 29);
            CloseAll(ended);
            RunTo(ended, p, 1.5f);
            ended.OpenEarthDay();
            Run(ended, p, 0.2f);
            ended.EarthDay.Set(EarthDayPlan.LastStep, 5, ended.Now, MakeoverFinale.Opened);
            Run(ended, p, 0.6f);
            DesignApp home = Progressed(new DesignApp(other, content, new Silence(), false), content, 29);
            CloseAll(home);
            home.Meta.Save.LocalPlayerId = MemoryPlayer;
            RunTo(home, p, 1.5f);

            int only = int.TryParse(Environment.GetEnvironmentVariable("BLOOMLINGS_FRAME_EVERY"), out int every) ? Math.Max(1, every) : 1;
            // A part of it (first frame, frame after the last), so several processes can share the work.
            int from = int.TryParse(Environment.GetEnvironmentVariable("BLOOMLINGS_FRAME_FROM"), out int first) ? first : 0;
            int until = int.TryParse(Environment.GetEnvironmentVariable("BLOOMLINGS_FRAME_UNTIL"), out int last) ? last : int.MaxValue;
            int n = 0;
            for (float t = 0f; t < MemoryLab.FilmSeconds; t += 1f / 30f, n++)
            {
                p.Now += 1f / 30f;
                p.BeginFrame();
                MemoryLab.Film(p, ended, home, t);
                if (n % only == 0 && n >= from && n < until)
                {
                    File.WriteAllBytes(Path.Combine(folder, n.ToString("0000") + ".png"), p.Png());
                }
            }

            Directory.Delete(data, true);
            Directory.Delete(other, true);
        }
    }

    internal static partial class MemoryLab
    {
        internal const float FilmSeconds = 24.6f;

        // The moments, in seconds.
        private const float Collect = 1.1f, Sharp = 1.5f, Shrink = 2.15f, Shrunk = 2.75f, Fly = 4.0f, Land = 5.0f, GuideHome = 5.5f, TapAvatar = 7.1f,
            GuidePlaque = 8.3f, TapPlaque = 10.0f, GuideView = 11.0f, TapView = 12.7f, Open = 13.3f, TapClose = 15.9f, Closed = 16.45f, TapLaneBack = 17.4f, BackToProfile = 17.55f,
            TapAwards = 19.1f, AwardsAt = 19.25f, TapBack = 21.5f, Return = 21.65f;

        private static float In(float t, float from, float seconds) => Math.Max(0f, Math.Min(1f, (t - from) / seconds));

        private static float Lerp(float a, float b, float k) => a + ((b - a) * k);

        internal static void Film(IPainter p, DesignApp ended, DesignApp home, float t)
        {
            const float dt = 1f / 30f;
            float w = W(p);
            var one = new[] { Earth };
            if (t < Shrunk)
            {
                Ending(p, ended, t, dt);
            }

            if (t >= Shrink && t < TapAvatar + 0.12f)
            {
                AtHome(p, home, t, dt);
                return;
            }

            if (t < Shrink)
            {
                return;
            }

            if (t < TapPlaque + 0.12f)
            {
                // The profile opens: the plaques rise, the photo drops onto its place, then the guide.
                float since = t - TapAvatar - 0.12f;
                Page(home);
                Profile(p, home, ThreeNew, one, true, t, new Moment(In(since, 0.05f, 0.45f), In(since, 0.4f, 0.55f), 1f));
                if (t >= GuidePlaque)
                {
                    Guide(p, PlaqueStep(p), t - GuidePlaque);
                    Alert(p, Plaques(p).Memories, w);
                    Tapped(p, PlaqueStep(p).HandX!.Value, PlaqueStep(p).HandY!.Value, t - TapPlaque);
                }

                return;
            }

            if (t < BackToProfile)
            {
                Lane(p, t, one);
                return;
            }

            if (t < AwardsAt || t >= Return)
            {
                // Back on the profile: the new achievements, then their page; after it they are gone from the plaque.
                Page(home);
                bool after = t >= Return;
                Profile(p, home, after ? Seen : ThreeNew, one, false, t, new Moment(1f, 1f, after ? In(t, Return + 0.35f, 1.0f) : 1f), ThreeNew);
                if (!after)
                {
                    Box plaque = Plaques(p).Awards;
                    Touch(p, t, TapAwards, plaque.CenterX, plaque.CenterY);
                }

                return;
            }

            AwardsPage(p, home, Kit.Ease(In(t, AwardsAt + 1.2f, 0.7f)) * w * 0.30f, t);
            Box back = ProfilePageLook.Page(p.Width, p.Height, p.Insets).Header.Back;
            Touch(p, t, TapBack, back.CenterX, back.CenterY);
        }

        // The player's own tap: the fingertip comes, presses, its ring spreads.
        private static void Touch(IPainter p, float t, float at, float x, float y)
        {
            Tapped(p, x, y, t - at);
            Finger(p, x, y, In(t, at - 0.12f, 0.12f), Math.Min(In(t, at - 0.55f, 0.25f), 1f - In(t, at + 0.05f, 0.1f)));
        }

        /// <summary>The "!" over the avatar's top right corner.</summary>
        internal static Box AvatarAlert(IPainter p, Box avatar)
        {
            float w = W(p);
            return Box.FromCenter(avatar.Right - (w * 0.010f), avatar.Top + (w * 0.012f), w * 0.060f, w * 0.060f);
        }

        private static void Page(DesignApp app)
        {
            if (app.Screen != Screen.Profile)
            {
                app.OpenProfile();
            }
        }

        // Collect: the rewards go, the picture stands sharp, a soft flash.
        private static void Ending(IPainter p, DesignApp ended, float t, float dt)
        {
            ended.Draw(p, dt);
            MakeoverFinaleRegions f = MakeoverScreen.FinaleRegions(p, EarthDayPlan.Grand);
            if (t < Collect + 0.3f)
            {
                Touch(p, t, Collect, f.Collect.CenterX, f.Collect.CenterY);
            }

            float sharp = Kit.Ease(In(t, Collect + 0.1f, Sharp - Collect - 0.1f));
            if (sharp > 0f)
            {
                Scene(p, Earth, sharp);
            }
        }

        // The final picture over the whole screen: its blurred copy covering it, the picture at the screen's width.
        private static void Scene(IPainter p, Memory m, float alpha, bool sharp = true)
        {
            p.PushAlpha(alpha);
            string blur = PainterBase.DecorPrefix + m.Picture.Replace("still", "blur") + ".jpg";
            if (p.SpriteSize(blur) is (int bw, int bh) && bw > 0)
            {
                float k = Math.Max(p.Width / bw, p.Height / bh);
                p.Sprite(blur, Box.FromCenter(p.Width / 2f, p.Height / 2f, bw * k, bh * k));
            }

            if (sharp)
            {
                Part(p, m.Picture, m.Big, Box.FromCenter(p.Width / 2f, p.Height / 2f, p.Width, p.Width * PhotoAspect));
            }

            p.PopAlpha();
        }

        private const float PhotoAspect = 1.774f;

        /// <summary>The whole picture as an instant photo, <paramref name="wide"/> px wide: from the bare picture (<paramref name="paper"/> 0) to the card with its foot and its name (1).</summary>
        private static void Flying(IPainter p, Memory m, float cx, float cy, float wide, float turn, float paper, float alpha = 1f)
        {
            float rim = wide * 0.055f * paper, foot = wide * 0.19f * paper, picW = wide - (2f * rim), picH = picW * PhotoAspect;
            Box card = Box.FromCenter(cx, cy, wide, picH + rim + foot);
            p.PushAlpha(alpha);
            p.PushRotate(turn, cx, cy);
            if (paper > 0.02f)
            {
                Shadow(p, card, wide * 0.03f, wide * 0.05f, wide * 0.025f, 0.45f * paper);
                p.FillRoundGradient(card, wide * 0.035f * paper, Paper, PaperLow);
                p.StrokeRound(card, wide * 0.035f * paper, Math.Max(1f, wide * 0.005f), PaperEdge.WithAlpha(0.8f));
            }

            var picture = new Box(card.Left + rim, card.Top + rim, card.Right - rim, card.Top + rim + picH);
            Part(p, m.Picture, m.Big, picture);
            if (paper > 0.6f)
            {
                p.PushAlpha((paper - 0.6f) / 0.4f);
                Label(p, new Box(card.Left + rim, picture.Bottom, card.Right - rim, card.Bottom), m.Name, White(m.Deep), share: 0.62f);
                p.PopAlpha();
            }

            p.PopTransform();
            p.PopAlpha();
        }

        // Home comes in behind the photo, which drifts, flies into the avatar and stays on its corner; then the guide.
        private static void AtHome(IPainter p, DesignApp home, float t, float dt)
        {
            float w = W(p);
            var screen = new Box(0f, 0f, p.Width, p.Height);
            float shown = Kit.Ease(In(t, Shrink + 0.1f, Shrunk - Shrink - 0.1f));
            if (shown >= 1f)
            {
                home.Draw(p, dt);
            }
            else
            {
                Scene(p, Earth, 1f, sharp: false);
                p.PushAlpha(shown);
                home.Draw(p, dt);
                p.PopAlpha();
            }

            float veil = 0.42f * shown * (1f - In(t, Land, 0.25f));
            p.FillRect(screen, C.SketchVeil.WithAlpha(veil));
            Box avatar = HomeScreen.AvatarBox(p, ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)));
            float k = Kit.Ease(In(t, Shrink, Shrunk - Shrink)), drift = In(t, Shrunk, Fly - Shrunk), f = In(t, Fly, Land - Fly), e = f * f * (3f - (2f * f));
            float cx = p.Width / 2f, cy = Lerp(p.Height / 2f, (p.Height * 0.46f) - (drift * w * 0.02f), k), wide = Lerp(p.Width, w * 0.58f, k), turn = Lerp(0f, -4f + (drift * 2f), k);
            float ax = avatar.CenterX, ay = avatar.CenterY, small = w * 0.075f;
            if (f > 0f)
            {
                // An arc up and to the left.
                float mx = p.Width * 0.62f, my = p.Height * 0.16f, a = (1f - e) * (1f - e), b = 2f * e * (1f - e), c = e * e;
                cx = (a * cx) + (b * mx) + (c * ax);
                cy = (a * cy) + (b * my) + (c * ay);
                wide = Lerp(wide, small, e);
                turn = Lerp(turn, 10f, e);
            }

            if (t >= Land)
            {
                // Into the avatar: a warm ring and the sparkles, then the mark.
                float ring = In(t, Land, 0.45f);
                if (ring < 1f)
                {
                    p.StrokeRound(avatar.Inset(-w * 0.05f * Kit.Ease(ring)), w * 0.05f, w * 0.014f * (1f - ring), C.GardenGlow.WithAlpha(0.95f * (1f - ring)));
                }

                Kit.SparkleBurst(p, avatar.CenterX, avatar.CenterY, avatar.Width * 0.62f, t - Land);
                if (t > Land + 0.15f)
                {
                    float badge = Kit.Pop(t - Land - 0.15f);
                    Box mark = AvatarAlert(p, avatar);
                    Kit.AlertBadge(p, Box.FromCenter(mark.CenterX, mark.CenterY, mark.Width * badge, mark.Height * badge));
                }
            }
            else
            {
                // A few petals behind it.
                for (int i = 0; i < 6 && f > 0.05f; i++)
                {
                    float q = Math.Max(0f, e - (0.05f * (i + 1))), qa = (1f - q) * (1f - q), qb = 2f * q * (1f - q), qc = q * q;
                    float px = (qa * p.Width / 2f) + (qb * p.Width * 0.62f) + (qc * ax), py = (qa * p.Height * 0.45f) + (qb * p.Height * 0.16f) + (qc * ay);
                    float s = w * (0.030f - (0.003f * i));
                    p.Shape("fx.sparkle", Box.FromCenter(px + ((float)Math.Sin((i * 2.1f) + (t * 9f)) * w * 0.03f), py + ((float)Math.Cos((i * 1.7f) + (t * 8f)) * w * 0.03f), s, s), i % 2 == 0 ? C.PetalCenter : Rgba.White);
                }

                Flying(p, Earth, cx, cy, wide, turn, Kit.Ease(In(t, Shrink + 0.05f, 0.35f)), 1f - In(t, Land - 0.10f, 0.10f));
            }

            // The flash as the picture becomes a photo.
            float flash = 1f - (Math.Abs(t - Shrink - 0.02f) / 0.12f);
            if (flash > 0f)
            {
                p.FillRect(screen, Rgba.White.WithAlpha(0.75f * flash));
            }

            if (t >= GuideHome)
            {
                Guide(p, AvatarStep(p, avatar), t - GuideHome);
                Kit.AlertBadge(p, AvatarAlert(p, avatar));
                Tapped(p, avatar.CenterX, avatar.Bottom - (avatar.Height * 0.2f), t - TapAvatar);
            }
        }

        // Memory Lane: its first card with the guide on View, the photo growing out of the card, open, closed.
        private static void Lane(IPainter p, float t, IReadOnlyList<Memory> one)
        {
            float open = Kit.Ease(In(t, TapView + 0.08f, Open - TapView - 0.08f)), shut = Kit.Ease(In(t, TapClose + 0.05f, Closed - TapClose - 0.05f));
            bool viewed = t >= TapView + 0.08f, up = viewed && shut < 1f;
            if (!(open >= 1f && shut <= 0f))
            {
                MemoriesPage(p, one, viewed ? -1 : 0, t, hidden: up ? 0 : -1);
            }

            if (!viewed || t < TapView + 0.4f)
            {
                // The guide's dark goes over into the photo's own background.
                Box view = MemoryCard(p, 0).View;
                if (t >= GuideView)
                {
                    Guide(p, ViewStep(p), t - GuideView, 1f - In(t, TapView + 0.08f, 0.3f));
                }

                Tapped(p, view.CenterX, view.Bottom - (view.Height * 0.26f), t - TapView);
            }

            if (!viewed)
            {
                return;
            }

            if (!up)
            {
                Box back = ProfilePageLook.Page(p.Width, p.Height, p.Insets).Header.Back;
                Touch(p, t, TapLaneBack, back.CenterX, back.CenterY);
                return;
            }

            if (open >= 1f && shut <= 0f)
            {
                Photo(p, one[0], PhotoLook.Instant, t - Open + 0.1f);
                Box close = PhotoBoxes(p, PhotoLook.Instant).Close;
                Touch(p, t, TapClose, close.CenterX, close.CenterY);
                return;
            }

            // Between the small photo on the card and the big one.
            float k = shut > 0f ? 1f - shut : open;
            PhotoBackdrop(p, one[0], k);
            PhotoGrowing(p, one[0], 0, k);
        }
    }
}
