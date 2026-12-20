using System;
using System.IO;
using Bloomlings.Client.Meta.Lives;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The player's lives in the playtest (the owner's word of 2026-12-20): the kit's <see cref="Lives"/>, kept in the data folder
    /// (<c>lives.txt</c>), a life spent when the player leaves a round in its middle (Home from the pause card, or the system
    /// back, after a tap and before the round ended; a lost round costs none), and the moment it was lost for Home's broken heart.
    /// </summary>
    public sealed class LivesSession
    {
        /// <summary>The state's file in the data folder.</summary>
        public const string FileName = "lives.txt";

        /// <summary>No time yet.</summary>
        public const float Never = float.MinValue;

        private readonly string? _folder;
        private int _shownSeconds = -1;
        private string _shownText = string.Empty;

        public LivesSession(string? folder)
        {
            _folder = folder;
            State = new Lives();
            try
            {
                string? path = folder == null ? null : Path.Combine(folder, FileName);
                if (path != null && File.Exists(path))
                {
                    State = Lives.Parse(File.ReadAllLines(path));
                }
            }
            catch (IOException)
            {
                // Unreadable: every life there.
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        /// <summary>The lives.</summary>
        public Lives State { get; private set; }

        /// <summary>When a life was last lost on the app's clock (Home's broken heart), or <see cref="Never"/>.</summary>
        public float LostAt { get; private set; } = Never;

        /// <summary>The lives now.</summary>
        public int Count(DateTime localNow) => State.Count(localNow.ToUniversalTime());

        /// <summary>Spends a life (a round left in its middle) at <paramref name="now"/> on the app's clock; false with none left.</summary>
        public bool Lose(DateTime localNow, float now)
        {
            if (!State.Spend(localNow.ToUniversalTime()))
            {
                return false;
            }

            LostAt = now;
            Save();
            return true;
        }

        /// <summary>Every life back (the prototype's test: a tap on the empty pill).</summary>
        public void Refill()
        {
            State.Refill();
            Save();
        }

        /// <summary>The preview's state: <paramref name="count"/> lives, the next one coming back <paramref name="since"/> ago.</summary>
        public void Set(DateTime localNow, int count, TimeSpan since)
        {
            State.Set(count, localNow.ToUniversalTime() - since);
            Save();
        }

        /// <summary>The pill's text: the time to the next life (m:ss), or "Full"; made again only once a second.</summary>
        public string PillText(DateTime localNow)
        {
            TimeSpan? next = State.NextIn(localNow.ToUniversalTime());
            int seconds = next is TimeSpan left ? (int)Math.Ceiling(left.TotalSeconds) : -2;
            if (seconds != _shownSeconds)
            {
                _shownSeconds = seconds;
                _shownText = next is TimeSpan t ? Lives.Clock(t) : PlaytestText.T("lives.full");
            }

            return _shownText;
        }

        private void Save()
        {
            if (_folder == null)
            {
                return;
            }

            try
            {
                Directory.CreateDirectory(_folder);
                string path = Path.Combine(_folder, FileName), part = path + ".part";
                File.WriteAllLines(part, State.Format());
                if (File.Exists(path))
                {
                    File.Replace(part, path, null);
                }
                else
                {
                    File.Move(part, path);
                }
            }
            catch (IOException)
            {
                // Not written: the lives stay right in memory for this launch.
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }

    /// <summary>
    /// The lives on screen (the owner's word and hearts of 2026-12-20): Home's pill beside the coins' (the same dark pill, his heart
    /// over its left end with the count on it, the time to the next life or "Full"), his broken heart popping over it and falling
    /// away with "−1" when a life was lost, and the "Out of lives" card (his broken heart, the time to the next life) when Play is
    /// tapped with none.
    /// </summary>
    public static class LivesUi
    {
        public static readonly string Heart = PainterBase.DecorPrefix + OwnerPictures.LifeHeart;

        public static readonly string Broken = PainterBase.DecorPrefix + OwnerPictures.LifeHeartBroken;

        /// <summary>The broken heart's show after a life was lost (s).</summary>
        public const float LostSeconds = 1.6f;

        /// <summary>The lives' pill in Home's header: the dark pill, his heart with the count over its left end, the time or "Full".</summary>
        public static Box Pill(IPainter p, DesignApp app, Box pill)
        {
            p.Mark("ui.home.lives");
            LivesSession s = app.Lives;
            int count = s.Count(app.LocalNow);
            float h = pill.Height;
            p.Picture("ui.home.coins.pill", pill, (w, hh) => UiRaster.HeaderPill(w, hh, C.HeaderPill));
            Box heart = Box.FromCenter(pill.Left + (h * 0.12f), pill.CenterY, h * 1.4f, h * 1.4f);
            Fit(p, Heart, heart);
            var digits = new TextLook(C.CreamTop, C.CreamTop, C.LivesHeartInk, 0.14f, 0f, 0f);
            p.Mark("font.shop");
            p.Text(NumberText.Group(count), heart.CenterX, heart.CenterY - (heart.Height * 0.02f), NavigationSkin.Balance, C.CreamTop, heart.Width * 0.6f,
                heart.Height * 0.42f / p.U(NavigationSkin.Balance.Size), digits);
            var look = new TextLook(C.TextOnColor, C.CreamFace, C.HeaderPill.Darken(0.55f), 0.06f, 0.02f, 0.12f);
            Box text = new Box(heart.Right + (h * 0.08f), pill.Top, pill.Right - (h * 0.3f), pill.Bottom);
            p.Text(s.PillText(app.LocalNow), text.CenterX, text.CenterY, NavigationSkin.Balance, look.FillTop, text.Width, h * 0.5f / p.U(NavigationSkin.Balance.Size), look);
            if (count == 0)
            {
                // The prototype's test: a tap on the empty pill gives every life back.
                p.Hit(Kit.Touch(p, pill), s.Refill);
            }

            Lost(p, app, heart);
            return heart;
        }

        /// <summary>His broken heart over the pill's heart after a life was lost: popping up, then falling away and fading, "−1" beside it.</summary>
        private static void Lost(IPainter p, DesignApp app, Box heart)
        {
            float t = app.Now - app.Lives.LostAt;
            if (app.Lives.LostAt == LivesSession.Never || t < 0f || t >= LostSeconds)
            {
                return;
            }

            p.Mark("ui.lives.lost");
            float pop = t < 0.3f ? 0.6f + (0.8f * (t / 0.3f)) : 1.4f - (0.2f * Math.Min(1f, (t - 0.3f) / 0.3f));
            float fall = t < 0.8f ? 0f : (t - 0.8f) / (LostSeconds - 0.8f);
            float alpha = 1f - (fall * fall);
            float size = heart.Width * pop;
            float y = heart.CenterY + (heart.Height * 1.6f * fall * fall) + (heart.Height * 0.9f);
            p.PushAlpha(alpha);
            Fit(p, Broken, Box.FromCenter(heart.CenterX, y, size, size));
            var red = new TextLook(C.CreamTop, C.CreamTop, C.LivesHeartInk, 0.16f, 0f, 0f);
            p.Text(PlaytestText.T("lives.lost"), heart.CenterX + (size * 0.72f), y - (size * 0.2f), NavigationSkin.Balance, C.CreamTop, size, size * 0.42f / p.U(NavigationSkin.Balance.Size), red);
            p.PopAlpha();
        }

        /// <summary>Whether Home's broken heart is still showing (Home keeps drawing meanwhile).</summary>
        public static bool Moving(DesignApp app) => app.Lives.LostAt != LivesSession.Never && app.Now - app.Lives.LostAt < LostSeconds;

        private const float CardUnits = 40f + 300f + 30f + 70f + 50f + 60f + DesignTokens.Size.CardPrimaryHeight + 20f;

        /// <summary>The "Out of lives" card: his broken heart, the time to the next life, a note, and OK.</summary>
        public static void OutOfLives(IPainter p, DesignApp app, float since)
        {
            p.Mark("ui.lives.none");
            CardRegions c = Kit.Card(p, CardUnits, PlaytestText.T("lives.none.title"), app.CardClose, Kit.Pop(since));
            float y = c.Body.Top + p.U(40f);
            float art = p.U(300f);
            Box heart = Box.FromCenter(c.Body.CenterX, y + (art / 2f), art, art);
            float wobble = (float)Math.Sin(app.Now * Math.PI * 2 / 1.4) * 0.03f;
            p.PushRotate(wobble * 30f, heart.CenterX, heart.CenterY);
            Fit(p, Broken, heart);
            p.PopTransform();
            y += art + p.U(30f);
            TimeSpan left = app.Lives.State.NextIn(app.LocalNow.ToUniversalTime()) ?? TimeSpan.Zero;
            p.Mark("font.shop");
            p.Text(PlaytestText.F("lives.none.next", Lives.Clock(left)), c.Body.CenterX, y + p.U(35f), NavigationSkin.Balance, C.InkBrown, c.Body.Width * 0.9f,
                p.U(56f) / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.InkBrown));
            y += p.U(70f) + p.U(20f);
            p.Text(PlaytestText.F("lives.none.note", Lives.RegenMinutes), c.Body.CenterX, y + p.U(25f), T.Caption, C.InkBrownSoft, c.Body.Width * 0.9f, 1.2f);
            y += p.U(60f) + p.U(30f);
            Box ok = ScreenLayout.CardButton(c.Body, y, true, p.Scale);
            Kit.PrimaryButton(p, ok, PlaytestText.T("common.ok"), app.CardClose);
            Kit.EndCard(p);
        }

        private static void Fit(IPainter p, string picture, Box box)
        {
            p.Mark("ui.lives.heart");
            if (p.SpriteSize(picture) is (int Width, int Height) size && size.Width > 0)
            {
                float k = Math.Min(box.Width / size.Width, box.Height / size.Height);
                p.Sprite(picture, Box.FromCenter(box.CenterX, box.CenterY, size.Width * k, size.Height * k));
                return;
            }

            RooftopRomanceScreen.Heart(p, box.Scale(0.8f, 0.8f));
        }
    }
}
