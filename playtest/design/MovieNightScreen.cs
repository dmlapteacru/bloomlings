using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Movie Night's page (the owner's mockup, video and words of 2026-12-29): Sprig and Drop before their screen in the garden, the film strip with the four
    /// things they still need and the chest, and the list for the next thing. A done challenge is one big button, as large as its row; with the list claimed its thing
    /// comes into the scene and stays; with the tickets the film counts down and the chest opens.
    /// </summary>
    public static class MovieNightScreen
    {
        public const string BubbleKey = "challenge:movienight";

        private static readonly string Strip = PainterBase.DecorPrefix + OwnerPictures.MovieNightStrip, Two = PainterBase.DecorPrefix + OwnerPictures.MovieNightTwo, One = PainterBase.DecorPrefix + OwnerPictures.MovieNightOne, Lawn = PainterBase.DecorPrefix + OwnerPictures.MovieNightFootFile;

        private static readonly string ShutChest = PainterBase.DecorPrefix + OwnerPictures.ChallengeChests[1];

        private static readonly string[] s_get = { "movienight.get_popcorn", "movienight.get_drinks", "movienight.get_reel", "movienight.get_tickets" };

        public static MovieNightRegions Regions(IPainter p) => ChallengeLook.MovieNight(new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets));

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            MovieNightSession s = app.Film;
            float now = app.Now;
            s.Advance(now);
            p.Mark("ui.movienight");
            MovieNightRegions r = Regions(p);
            p.Hit(r.Screen, () => s.Tip.Close(app.Now));
            Warm(p, r, s);
            if (app.DrawingCovered)
            {
                s.Chest.Hold(now);
            }

            if (s.Chest.Runs(now))
            {
                LastChest(p, app, r, s, now);
                return;
            }

            Scene(p, r, s, now);
            Header(p, app, r, s);
            Panel(p, app, r, s, now);
            Film(p, app, r, s, now);
            ChallengePages.Tips(p, s, now, new Box(r.Safe.Left + (14f * r.V), r.Safe.Top, r.Safe.Right - (14f * r.V), r.Panel.Bottom), _ => r.Chest, _ => MovieNightGame.Chest);
        }

        /// <summary>What may come next, made while the page stands: a row in its other looks, the next list's pictures, the chest and what it holds.</summary>
        private static void Warm(IPainter p, MovieNightRegions r, MovieNightSession s)
        {
            if (s.Game.Got >= MovieNightGame.Things - 1)
            {
                ChestOpeningView.Warm(p, s.Chest.Plan, MovieNightSession.Held);
            }

            ChallengePages.Ahead(p, s, 3, step =>
            {
                ChallengeRow c = r.Rows[0];
                if (step == 0)
                {
                    Kit.RaisedRow(p, c.Row, 40f * r.V);
                    Kit.RaisedRow(p, c.Row, 40f * r.V, GardenLook.RowYou);
                    Claim(p, c, null);
                    Kit.CheckBadge(p, c.Mark.CenterX, c.Mark.CenterY, c.Mark.Width);
                }
                else if (step == 1)
                {
                    ChallengePages.Icons(p, c.Icon, c.Bar);
                }
                else
                {
                    float side = p.U(RewardTipLook.Icon);
                    p.Sprite(Two, r.Chest);
                    p.Sprite(One, r.Chest);
                    p.Sprite(Lawn, r.Scene);
                    foreach (RewardCards.Item item in ChallengePages.Held(p, MovieNightGame.Chest))
                    {
                        item.Draw(p, new Box(0f, 0f, side, side));
                    }
                }
            });
        }

        /// <summary>The page once the film has begun: the strip and the panel drop away and the purple chest leaps onto the grass.</summary>
        private static void LastChest(IPainter p, DesignApp app, MovieNightRegions r, MovieNightSession s, float now)
        {
            p.Mark("ui.movienight.chest");
            ChestShow show = ChestOpeningView.Begin(p, app, s.Chest, now, r.Screen, r.Safe, r.Chest, ChestOpening.NoSignPlace(r.Logo, p.U(1f)), (pp, _) => Scene(pp, r, s, now));
            if (ChestOpeningView.PushDrop(p, show, r.Panel, 0f, 1.2f))
            {
                Panel(p, app, r, s, now);
                ChestOpeningView.PopDrop(p);
            }

            if (ChestOpeningView.PushDrop(p, show, r.Strip, 0.06f, -2.4f))
            {
                Film(p, app, r, s, now);
                ChestOpeningView.PopDrop(p);
            }

            ChestOpeningView.Taps(p, s.Chest, now, r.Screen);
            Header(p, app, r, s);
            ChestOpeningView.Dim(p, show);
            ChestOpeningView.Draw(p, show, MovieNightSession.Held, s.NextRun);
        }

        /// <summary>The garden with the heroes, and on their screen the countdown's last numbers.</summary>
        private static void Scene(IPainter p, MovieNightRegions r, MovieNightSession s, float now)
        {
            p.Mark("ui.movienight.scene");
            int got = s.Game.Got;
            float t = s.Since(now), rest = s.RestFor(t);
            p.FillRect(r.Screen, C.MovieNightDusk);
            p.FillRect(new Box(r.Screen.Left, r.Scene.Bottom - 1f, r.Screen.Right, r.Screen.Bottom), C.MovieNightGrass);
            ChallengePages.Scene(p, s, ChallengeReelData.MovieNight, r.Screen, r.Scene, k => (ChallengeLook.Film(got, t < 0f ? t : t + k, t < 0f ? rest + k : rest), null, 0f));
            if (s.Chest.Runs(now) || r.Scene.Bottom < r.Panel.Top + (30f * r.V))
            {
                ChallengePages.Foot(p, r.Screen, r.Scene, Lawn);
            }

            if (!s.Game.Finished)
            {
                return;
            }

            (float two, float one, float flash) = ChallengeLook.Countdown(t < 0f ? float.MaxValue : t);
            p.Mark("ui.movienight.count");
            Box at = ChallengeLook.At(r.Scene, ChallengeLook.CountBox);
            Number(p, Two, at, one >= 1f ? 0f : two);
            Number(p, One, at, one);
            if (flash > 0f)
            {
                p.PushAlpha(0.75f * flash);
                Box glow = at.Scale(3.1f, 2.2f);
                p.SpritePart(ChestOpeningView.Fx, ChestOpeningSheet.Glow, glow);
                p.PopAlpha();
            }
        }

        private static void Number(IPainter p, string picture, Box at, float alpha)
        {
            if (alpha > 0f)
            {
                p.PushAlpha(alpha);
                p.Sprite(picture, at);
                p.PopAlpha();
            }
        }

        private static void Header(IPainter p, DesignApp app, MovieNightRegions r, MovieNightSession s)
        {
            ChallengePages.Header(p, app, r.Info, r.Logo, r.Close, OwnerPictures.MovieNightLogo, "ui.movienight.logo", HowToPlay.MovieNight);
            ChallengePages.Timer(p, r.Timer, s.TimerText(app.LocalNow));
        }

        /// <summary>The film strip: a thing that is there with its check, the next one framed in gold, those after it dim under a padlock, and the chest at its end.</summary>
        private static void Film(IPainter p, DesignApp app, MovieNightRegions r, MovieNightSession s, float now)
        {
            p.Mark("ui.movienight.strip");
            p.Sprite(Strip, r.Strip);
            float t = s.Since(now), v = r.V;
            int got = s.Game.Got, coming = t >= 0f && (s.Game.Finished || t < ChallengeLook.NextListAt(got - 1)) ? got - 1 : -1, next = coming >= 0 ? coming : got;
            for (int i = 0; i < r.Things.Count; i++)
            {
                p.Mark("ui.movienight.thing");
                Box frame = r.Things[i];
                bool there = i < got, on = i == next && !(s.Game.Finished && t < 0f);
                float pop = i == coming ? Motion.Back(t / 0.42f) : there ? 1f : 0f, scale = i == coming ? 1f + (0.16f * Motion.Bump(t, 0.05f, 0.4f)) : 1f;
                if (on)
                {
                    p.FillRound(frame, 16f * v, C.MovieNightLit);
                    p.StrokeRound(frame, 16f * v, 7f * v, C.MedalGold);
                }

                if (!there && !on)
                {
                    p.PushAlpha(0.55f);
                }

                p.PushTransform(0f, 0f, scale, frame.CenterX, frame.CenterY);
                HowToPlay.Fit(p, OwnerPictures.MovieThing((MovieThing)i), frame.Inset(0.09f * frame.Width));
                p.PopTransform();
                if (!there && !on)
                {
                    p.PopAlpha();
                    Kit.LockBadge(p, frame.Right - (0.17f * frame.Width), frame.Bottom - (0.17f * frame.Height), 0.42f * frame.Width);
                }

                if (pop > 0f)
                {
                    float cx = frame.Right - (0.16f * frame.Width), cy = frame.Bottom - (0.16f * frame.Height);
                    p.PushTransform(0f, 0f, pop, cx, cy);
                    Kit.CheckBadge(p, cx, cy, 0.44f * frame.Width);
                    p.PopTransform();
                }
            }

            p.Mark("ui.movienight.chest");
            if (!s.Chest.Runs(now))
            {
                p.Sprite(ShutChest, Box.FromCenter(r.Chest.CenterX, r.Chest.CenterY, r.Chest.Width * 0.96f, r.Chest.Width * 0.96f * 296f / 360f));
                if (!app.DrawingCovered)
                {
                    p.Hit(r.Chest, () =>
                    {
                        app.Sound.Play(Bloomlings.Client.Services.Feedback.SoundCue.Click);
                        s.Tip.Tap(0, app.Now);
                    });
                }
            }
        }

        /// <summary>The cream panel: what the list is for, how much of it is claimed, and its challenges.</summary>
        private static void Panel(IPainter p, DesignApp app, MovieNightRegions r, MovieNightSession s, float now)
        {
            p.Mark("ui.movienight.panel");
            Kit.PopupFrame(p, r.Panel);
            float t = s.Since(now), v = r.V, turned = t < 0f ? float.MaxValue : s.Game.Finished ? -1f : t - ChallengeLook.NextListAt(s.Game.Got - 1);
            bool before = turned < ChallengeLook.TurnSeconds / 2f || s.Game.Finished;
            int thing = Math.Min(MovieNightGame.Things - 1, before ? s.Game.Got - 1 : s.Game.Got);
            Title(p, s.Game.Finished && t >= ChallengeLook.ThingAt ? PlaytestText.T("movienight.enjoy") : PlaytestText.T(s_get[thing]), r.Title, 70f * v);
            p.Mark("ui.movienight.counter");
            Kit.ParchmentPill(p, r.Counter);
            ChallengePages.Letters(p, s.Claims.For(before ? MovieNightGame.PerThing : s.Game.ClaimedCount, MovieNightGame.PerThing), r.Counter.CenterX, r.Counter.CenterY - (2f * v), 50f * v, r.Counter.Width * 0.8f, C.InkBrown);
            if (r.Line.Height > 1f)
            {
                p.Mark("font.shop");
                p.TextLeft(before ? PlaytestText.T("movienight.line_done") : PlaytestText.F("movienight.line", MovieNightGame.PerThing), r.Line.Left, r.Line.CenterY, NavigationSkin.Balance, C.InkBrownSoft, r.Line.Width, 38f * v / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.InkBrownSoft));
            }

            for (int i = 0; i < r.Rows.Count; i++)
            {
                (float tall, bool fresh) = turned == float.MaxValue ? (1f, true) : ChallengeLook.Turn(turned, i);
                Box row = r.Rows[i].Row;
                p.PushSquash(1f, tall, row.CenterX, row.CenterY);
                Row(p, app, r, s, now, i, fresh);
                p.PopTransform();
            }
        }

        private static void Title(IPainter p, string text, Box box, float size)
        {
            p.Mark("font.shop");
            p.TextLeft(text, box.Left, box.CenterY, NavigationSkin.Balance, C.InkBrown, box.Width, size / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.InkBrown));
        }

        private static void Row(IPainter p, DesignApp app, MovieNightRegions r, MovieNightSession s, float now, int i, bool fresh)
        {
            p.Mark("ui.movienight.row");
            MovieNightGame game = s.Game;
            ChallengeRow c = r.Rows[i];
            ChallengeTask task = fresh ? game.Tasks[i] : s.Before[i];
            bool claimed = !fresh || game.Claimed(i), ready = fresh && game.Ready(i);
            float v = r.V, since = claimed ? s.SinceClaim(i, now) : float.MaxValue;
            if (claimed)
            {
                (float tall, bool back) = ChallengeLook.ClaimOut(since);
                p.PushSquash(1f, tall, c.Row.CenterX, c.Row.CenterY);
                if (back)
                {
                    Kit.RaisedRow(p, c.Row, 40f * v, GardenLook.RowYou);
                    ChallengePages.Icon(p, task.Kind, c.Icon);
                    ChallengePages.Words(p, task, new Box(c.Text.Left, c.Row.Top, c.Mark.Left - (12f * v), c.Row.Bottom), 52f * v, 2, left: true);
                    float mark = Motion.Back((since - ChallengeLook.MarkFrom) / ChallengeLook.MarkSeconds);
                    p.PushTransform(0f, 0f, Math.Max(0.01f, mark), c.Mark.CenterX, c.Mark.CenterY);
                    Kit.CheckBadge(p, c.Mark.CenterX, c.Mark.CenterY, c.Mark.Width);
                    p.PopTransform();
                }
                else
                {
                    Claim(p, c, null);
                }

                p.PopTransform();
                return;
            }

            float share = s.Share(i, game.Progress(i) / (float)task.Target, now), full = ready ? s.SinceFull(i, now) : -1f;
            if (full < ChallengeLook.ClaimSeconds)
            {
                Kit.RaisedRow(p, c.Row, 40f * v);
                ChallengePages.Icon(p, task.Kind, c.Icon);
                ChallengePages.Words(p, task, c.Text, 50f * v, 1, left: true);
                ChallengePages.Bar(p, c.Bar, share, s.Counts[i].For((int)Math.Round(share * task.Target), task.Target));
            }

            if (full >= 0f)
            {
                bool free = !s.Busy(now) && !app.DrawingCovered;
                (float size, float alpha) = ChallengeLook.ClaimIn(full);
                p.PushAlpha(alpha);
                p.PushTransform(0f, 0f, size, c.Row.CenterX, c.Row.CenterY);
                Claim(p, c, free ? () => s.Claim(i, app.Now) : null);
                p.PopTransform();
                p.PopAlpha();
                return;
            }

            if (!ready && !app.DrawingCovered && fresh && !s.Busy(now))
            {
                // The prototype's test: a tap on a challenge adds a third of it.
                p.Hit(Kit.Touch(p, c.Row), () => s.Test(i));
            }
        }

        private static readonly Action s_none = () => { };

        /// <summary>The Claim's letters: larger than the pills', as its button is.</summary>
        private static readonly TypeStyle s_claim = NavigationSkin.Balance with { Size = 64 };

        /// <summary>The Claim, as large as the whole row (the owner's word of 2026-12-29).</summary>
        private static void Claim(IPainter p, ChallengeRow c, Action? action)
        {
            p.Mark("ui.movienight.claim");
            HomeTeamScreen.Pill(p, c.Row, PlaytestText.T("movienight.claim"), action ?? s_none, SkinSlices.PillGreen, s_claim, hit: action != null);
        }
    }
}
