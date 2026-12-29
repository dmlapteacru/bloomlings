using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Lucky Catch's page (the owner's mockup, video and words of 2026-12-29): Twig fishing by the pond, the fish's bar with its three chests at the top as in
    /// the other games, and on the cream panel three challenges to pick from. A picked one fills its bar; full, Twig pulls its fish out, the fish is gone
    /// and a light flies from there into the big bar and fills it, and all three cards turn over to new challenges.
    /// </summary>
    public static class LuckyCatchScreen
    {
        public const string BubbleKey = "challenge:luckycatch";

        private const string Key = "ui.luckycatch.bar";

        private static readonly CheckpointTrack Track = new CheckpointTrack(LuckyCatchGame.ChestAt.Count);

        private static readonly string Sky = PainterBase.DecorPrefix + OwnerPictures.LuckyCatchSky, Ground = PainterBase.DecorPrefix + OwnerPictures.LuckyCatchFootFile, Blue = PainterBase.DecorPrefix + OwnerPictures.ChallengeFish;

        private static readonly string[] Chests = Array.ConvertAll(OwnerPictures.ChallengeChests, name => PainterBase.DecorPrefix + name);

        public static LuckyCatchRegions Regions(IPainter p) => ChallengeLook.LuckyCatch(new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets));

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            LuckyCatchSession s = app.Fishing;
            float now = app.Now;
            s.Advance(now, app.DrawingCovered);
            p.Mark("ui.luckycatch");
            LuckyCatchRegions r = Regions(p);
            p.Hit(r.Screen, () => s.Tip.Close(app.Now));
            Warm(p, app, r, s);
            if (app.DrawingCovered)
            {
                s.Chest.Hold(now);
            }

            if (s.Chest.Runs(now))
            {
                LastChest(p, app, r, s, now);
                return;
            }

            float t = s.Since(now);
            Scene(p, r, s, now);
            Fetching(p, r, s, t);
            Header(p, app, r);
            ProgressBarParts parts = Bar(p, app, r, s, now);
            Panel(p, app, r, s, now);
            Timer(p, app, r, s);
            Light(p, r, s, parts, t);
            Fetched(p, r, s, parts, t);
            ChestOpeningView.Sounds(app, s.First, now);
            ChestOpeningView.Sounds(app, s.Chest, now);
            ChallengePages.Tips(p, s, now, new Box(r.Safe.Left + (14f * r.V), r.Safe.Top, r.Safe.Right - (14f * r.V), r.Panel.Top), k => ChestBox(parts, k), k => LuckyCatchGame.Chests[k]);
        }

        /// <summary>What may come next, made while the page stands: the chest the fish may reach and what it holds, a card in its other looks, the question before a switch.</summary>
        private static void Warm(IPainter p, DesignApp app, LuckyCatchRegions r, LuckyCatchSession s)
        {
            int next = s.ChestRewards > 0 ? s.Caught!.Chests[0] : LuckyCatchGame.Reached(s.Game.Fish);
            if (next < LuckyCatchGame.Chests.Count)
            {
                ChestOpeningView.Warm(p, s.Way(next).Plan, LuckyCatchSession.Held[next]);
            }

            ChallengePages.Ahead(p, s, 3 + LuckyCatchGame.Chests.Count, step =>
            {
                ChallengeCard c = r.Cards[0];
                if (step == 0)
                {
                    Kit.RaisedRow(p, c.Card, 40f * r.V, GardenLook.RowYou);
                    HomeTeamScreen.Pill(p, c.Button, PlaytestText.T("luckycatch.switch"), s_none, SkinSlices.PillBlue, NavigationSkin.Balance);
                    Kit.CheckBadge(p, c.Button.CenterX, c.Button.CenterY, 96f * r.V);
                    p.SpritePart(ChestOpeningView.Fx, ChestOpeningSheet.Glow, c.Card);
                    Star(p, c.Card.CenterX, c.Card.CenterY, 40f * r.S);
                }
                else if (step == 1)
                {
                    ChallengePages.Icons(p, c.Icon, c.Bar);
                }
                else if (step == 2)
                {
                    Question(p, app, s, s.Game.Tasks[0], 1);
                    p.Sprite(Ground, r.Scene);
                }
                else
                {
                    float side = p.U(RewardTipLook.Icon);
                    ProgressBarParts parts = ProgressBarLook.Parts(r.Bar);
                    ChestOpeningView.Taken(p, s.Way(step - 3).Plan.Small, ChestBox(parts, 0));
                    foreach (RewardCards.Item item in ChallengePages.Held(p, LuckyCatchGame.Chests[step - 3]))
                    {
                        item.Draw(p, new Box(0f, 0f, side, side));
                    }
                }
            });
        }

        /// <summary>The page once the last chest is reached: the panel drops away and the red chest leaps onto a lily pad of the pond.</summary>
        private static void LastChest(IPainter p, DesignApp app, LuckyCatchRegions r, LuckyCatchSession s, float now)
        {
            p.Mark("ui.luckycatch.chest");
            Box last = ProgressBarLook.Parts(r.Bar).Final;
            ChestShow show = ChestOpeningView.Begin(p, app, s.Chest, now, r.Screen, r.Safe, last, ChestOpening.NoSignPlace(r.Timer, p.U(1f)), (pp, _) => Scene(pp, r, s, now));
            if (ChestOpeningView.PushDrop(p, show, r.Panel, 0f, 1.2f))
            {
                Panel(p, app, r, s, now);
                ChestOpeningView.PopDrop(p);
            }

            ChestOpeningView.Taps(p, s.Chest, now, r.Screen);
            Header(p, app, r);
            Bar(p, app, r, s, now);
            Timer(p, app, r, s);
            ChestOpeningView.Dim(p, show);
            ChestOpeningView.Draw(p, show, LuckyCatchSession.Held[LuckyCatchGame.Chests.Count - 1], s.NextRun);
        }

        /// <summary>The pond with Twig on his planks, and over it the same sky and boughs on up to the screen's top.</summary>
        private static void Scene(IPainter p, LuckyCatchRegions r, LuckyCatchSession s, float now)
        {
            p.Mark("ui.luckycatch.scene");
            float t = s.Since(now), rest = s.RestFor(t);
            p.FillRect(r.Screen, C.LuckyCatchSky);
            ChallengePages.Scene(p, s, ChallengeReelData.LuckyCatch, r.Screen, r.Scene, k => ChallengeLook.Fishing(t < 0f ? t : t + k, t < 0f ? rest + k : rest));
            if (r.Sky.Left > r.Screen.Left + 0.5f)
            {
                p.PushSquash(-1f, 1f, r.Sky.Left, r.Sky.CenterY);
                p.Sprite(Sky, r.Sky);
                p.PopTransform();
                p.PushSquash(-1f, 1f, r.Sky.Right, r.Sky.CenterY);
                p.Sprite(Sky, r.Sky);
                p.PopTransform();
            }

            p.Sprite(Sky, r.Sky);
            if (s.Chest.Runs(now))
            {
                ChallengePages.Foot(p, r.Screen, r.Scene, Ground);
            }
        }

        private static void Timer(IPainter p, DesignApp app, LuckyCatchRegions r, LuckyCatchSession s) => ChallengePages.Timer(p, r.Timer, s.TimerText(app.LocalNow));

        private static void Header(IPainter p, DesignApp app, LuckyCatchRegions r) =>
            ChallengePages.Header(p, app, r.Info, r.Logo, r.Close, OwnerPictures.LuckyCatchLogo, "ui.luckycatch.logo", HowToPlay.LuckyCatch);

        /// <summary>The fish's bar: the owner's blue fish at its head, the chests at 10, 20 and 30, how many of the last one's fish are there on its plaque.</summary>
        internal static ProgressBarParts Bar(IPainter p, DesignApp app, LuckyCatchRegions r, LuckyCatchSession s, float now)
        {
            float shown = s.ShownFish(now), t = s.Since(now);
            int fish = (int)Math.Round(shown * LuckyCatchGame.ChestAt[0]), away = s.ChestRewards > 0 ? s.Caught!.Chests[0] : -1;
            float fetched = away >= 0 ? t - ChallengeLook.ChestAt : -1f;
            var state = new ProgressBarState
            {
                Tint = ProgressTints.Blue,
                Track = Track,
                Label = ProgressLabel.Plaque,
                Text = s.Fish.For(fish, LuckyCatchGame.Goal),
                Progress = Math.Min(LuckyCatchGame.ChestAt.Count - (s.Chest.Runs(now) ? 1f : 0.001f), shown),
                Offset = 0f,
                SinceReached = away >= 0 && fetched < 0f ? now - s.Bar.ReachedAt(away + 1) : -1f,
                CheckScale = fetched >= 0f ? ChestOpening.FetchedBack(fetched - ChestOpening.FetchedBackAt(s.ChestRewards)).Check : away >= 0 ? 0f : 1f,
            };
            if (s.Chest.Runs(now))
            {
                state = s.Chest.OnBar(state, now);
            }

            p.Mark("ui.luckycatch.bar");
            ProgressBarParts parts = ProgressBars.Draw(p, r.Bar, state, Key, (pp, k, box) => Chest(pp, s, k, box, k < state.Reached, k == away, fetched, now));
            for (int k = 0; k < s_marks.Length; k++)
            {
                // How many fish each chest takes, on a cream tag under it, as on the owner's mockup.
                Box chest = ChestBox(parts, k), tag = Box.FromCenter(chest.CenterX, parts.Final.Bottom + (4f * r.S), 84f * r.S, 42f * r.S);
                if (k >= state.Reached && !s.Chest.Runs(now))
                {
                    p.Mark("ui.luckycatch.bar");
                    Kit.ParchmentPill(p, tag);
                    ChallengePages.Letters(p, s_marks[k], tag.CenterX, tag.CenterY - (1f * r.S), 34f * r.S, tag.Width * 0.8f, C.InkBrown);
                }
            }

            Box head = Head(r);
            p.Mark("ui.luckycatch.fish");
            p.Sprite(Blue, head);
            if (!s.Chest.Runs(now) && !app.DrawingCovered)
            {
                for (int k = 0; k < LuckyCatchGame.ChestAt.Count; k++)
                {
                    int chest = k;
                    if (k >= state.Reached)
                    {
                        p.Hit(Kit.Touch(p, ChestBox(parts, k)), () =>
                        {
                            app.Sound.Play(Bloomlings.Client.Services.Feedback.SoundCue.Click);
                            s.Tip.Tap(chest, app.Now);
                        });
                    }
                }
            }

            return parts;
        }

        private static readonly string[] s_marks = { "10", "20", "30" };

        /// <summary>A chest on the bar: the owner's picture while it is shut, the game's own one of its colour once it was opened.</summary>
        private static void Chest(IPainter p, LuckyCatchSession s, int k, Box box, bool reached, bool leaves, float fetched, float now)
        {
            p.Mark("ui.luckycatch.chest");
            if (k == LuckyCatchGame.Chests.Count - 1)
            {
                if (!s.Chest.Runs(now))
                {
                    p.Sprite(Chests[k], Shut(box));
                }

                return;
            }

            if (leaves && fetched >= 0f)
            {
                ChestOpeningView.Taken(p, s.Way(k).Plan.Small, box, ChestOpening.FetchedBack(fetched - ChestOpening.FetchedBackAt(s.ChestRewards)).Chest, 0f);
            }
            else if (reached && !leaves)
            {
                ChestOpeningView.Taken(p, s.Way(k).Plan.Small, box, check: 0f);
            }
            else
            {
                p.Sprite(Chests[k], Shut(box));
            }
        }

        /// <summary>The owner's shut chest in a checkpoint's box.</summary>
        private static Box Shut(Box box) => Box.FromCenter(box.CenterX, box.CenterY, box.Width, box.Width * 0.83f);

        private static Box ChestBox(ProgressBarParts parts, int k) =>
            k == LuckyCatchGame.ChestAt.Count - 1 ? parts.Final : Box.FromCenter(parts.X(Track.At(k, 0f)), parts.Bar.CenterY, parts.Checkpoint, parts.Checkpoint);

        /// <summary>The blue fish at the bar's head.</summary>
        internal static Box Head(LuckyCatchRegions r)
        {
            float w = 152f * r.S;
            return Box.FromCenter(r.Count.CenterX - (2f * r.V), r.Bar.CenterY, w, w * 235f / 320f);
        }

        /// <summary>
        /// The light the caught fish is gone in (the owner's word of 2026-12-29): it flares where the video's fish vanishes, flies with a long tail into the end of the bar's fill, and
        /// shines there while the fill runs up.
        /// </summary>
        private static void Light(IPainter p, LuckyCatchRegions r, LuckyCatchSession s, ProgressBarParts parts, float t)
        {
            if (s.Caught == null || t < ChallengeLook.FishAt - 0.2f || t > ChallengeLook.LandAt + 1f)
            {
                return;
            }

            p.Mark("ui.luckycatch.light");
            float v = r.S;
            (float X, float Y) from = ChallengeLook.At(r.Scene, ChallengeReelData.GoneX, ChallengeReelData.GoneY), to = (parts.X(s.Caught.From / (float)LuckyCatchGame.Goal), parts.Bar.CenterY);
            float gone = ChallengeLook.Vanish(t);
            if (gone > 0f)
            {
                Shine(p, from.X, from.Y, 330f * v * Motion.Mix(0.5f, 1f, gone), gone);
                Stars(p, from.X, from.Y, 150f * v, t - ChallengeLook.FishAt + 0.04f, 7, 0.07f);
            }

            for (int i = ChallengeLook.LightBits - 1; i >= 0; i--)
            {
                (float X, float Y, float Size, float Alpha) b = ChallengeLook.Light(t, i, from, to);
                if (b.Alpha > 0f)
                {
                    p.PushAlpha(b.Alpha * 0.75f);
                    p.SpritePart(ChestOpeningView.Fx, ChestOpeningSheet.Glow, Box.FromCenter(b.X, b.Y, 190f * v * b.Size, 190f * v * b.Size));
                    p.PopAlpha();
                }
            }

            for (int i = ChallengeLook.LightBits - 1; i >= 0; i--)
            {
                (float X, float Y, float Size, float Alpha) b = ChallengeLook.Light(t, i, from, to);
                if (b.Alpha > 0f)
                {
                    p.PushAlpha(b.Alpha);
                    p.SpritePart(ChestOpeningView.Fx, ChestOpeningSheet.Flash, Box.FromCenter(b.X, b.Y, 74f * v * b.Size, 74f * v * b.Size));
                    p.PopAlpha();
                }
            }

            float fills = ChallengeLook.Fills(t);
            if (fills > 0f)
            {
                float x = parts.X(Math.Min(1f, s.ShownFish(p.Now) / LuckyCatchGame.ChestAt.Count));
                Shine(p, x, to.Y, 210f * v, fills);
                Stars(p, x, to.Y, 120f * v, t - ChallengeLook.LandAt, 8, 0f);
            }
        }

        private static void Shine(IPainter p, float x, float y, float side, float alpha)
        {
            p.PushAlpha(alpha);
            p.SpritePart(ChestOpeningView.Fx, ChestOpeningSheet.Glow, Box.FromCenter(x, y, side, side));
            p.SpritePart(ChestOpeningView.Fx, ChestOpeningSheet.Flash, Box.FromCenter(x, y, 0.42f * side, 0.42f * side));
            p.PopAlpha();
        }

        /// <summary>The game's four-pointed sparkles thrown out round a point.</summary>
        private static void Stars(IPainter p, float x, float y, float far, float age, int count, float turn)
        {
            foreach (BurstSparkle b in HomeRewardFlight.Burst(age, count, turn))
            {
                if (b.Scale > 0.05f)
                {
                    p.PushAlpha(b.Alpha);
                    Star(p, x + (b.Dx * far), y + (b.Dy * far), 0.34f * far * b.Scale);
                    p.PopAlpha();
                }
            }
        }

        /// <summary>One sparkle: a single picture, scaled (one for every size held a slow phone's page).</summary>
        private static void Star(IPainter p, float x, float y, float side)
        {
            float full = p.U(StarSide);
            p.PushTransform(0f, 0f, side / full, x, y);
            p.Picture("frame.sparkle", Box.FromCenter(x, y, full, full * 1.3f), (w, h) => ProfileFrameMotion.Star(w, h));
            p.PopTransform();
        }

        private const float StarSide = 50f;

        /// <summary>The scene grows a little darker while a chest on the way opens over it.</summary>
        private static void Fetching(IPainter p, LuckyCatchRegions r, LuckyCatchSession s, float t)
        {
            float veil = s.ChestRewards > 0 ? ChallengeLook.Veil(t - ChallengeLook.ChestAt, ChallengeLook.ChestStays(s.ChestRewards)) : 0f;
            if (veil > 0f)
            {
                p.FillRect(new Box(r.Screen.Left, r.Screen.Top, r.Screen.Right, r.Panel.CenterY), C.LuckyCatchVeil.WithAlpha(veil));
            }
        }

        /// <summary>A chest on the way, off the bar over the pond, where it opens by itself.</summary>
        private static void Fetched(IPainter p, LuckyCatchRegions r, LuckyCatchSession s, ProgressBarParts parts, float t)
        {
            if (s.ChestRewards == 0)
            {
                return;
            }

            int k = s.Caught!.Chests[0];
            ChestOpeningView.Fetched(p, s.Way(k).Plan, ChestBox(parts, k), ChallengeLook.ChestPlace(r), t - ChallengeLook.ChestAt, ChallengeLook.ChestStays(s.ChestRewards), LuckyCatchSession.Held[k]);
        }

        /// <summary>The cream panel: the title, the three challenges, and what happens once one is done.</summary>
        private static void Panel(IPainter p, DesignApp app, LuckyCatchRegions r, LuckyCatchSession s, float now)
        {
            p.Mark("ui.luckycatch.panel");
            Kit.PopupFrame(p, r.Panel);
            float t = s.Since(now), turned = s.Caught == null || t < 0f ? float.MaxValue : s.Game.Finished ? -1f : t - ChallengeLook.NewAt(s.ChestRewards);
            bool picked = turned < 0f || s.Game.Active != LuckyCatchGame.None;
            ChallengePages.Letters(p, PlaytestText.T(picked ? "luckycatch.on" : "luckycatch.pick"), r.Title.CenterX, r.Title.CenterY, 74f * r.V, r.Title.Width, C.InkBrown);
            for (int i = 0; i < r.Cards.Count; i++)
            {
                (float wide, bool fresh) = turned == float.MaxValue ? (1f, true) : ChallengeLook.Turn(turned, i);
                Box card = r.Cards[i].Card;
                p.PushSquash(wide, 1f, card.CenterX, card.CenterY);
                Card(p, app, r, s, now, i, fresh);
                p.PopTransform();
            }

            ChallengePages.Letters(p, PlaytestText.T("luckycatch.note"), r.Foot.CenterX, r.Foot.CenterY, 40f * r.V, r.Foot.Width, C.InkBrownSoft);
        }

        private static void Card(IPainter p, DesignApp app, LuckyCatchRegions r, LuckyCatchSession s, float now, int i, bool fresh)
        {
            p.Mark("ui.luckycatch.card");
            LuckyCatchGame game = s.Game;
            ChallengeCard c = r.Cards[i];
            ChallengeTask task = fresh ? game.Tasks[i] : s.Before[i];
            int active = fresh ? game.Active : s.BeforeActive;
            bool on = i == active, done = on && (!fresh || game.Done);
            float v = r.V, radius = 40f * v;
            float nod = on && s.PickedAt != ChallengeSession.Never ? 1f + (0.045f * Motion.Bump(now, s.PickedAt, 0.34f)) : 1f;
            p.PushTransform(0f, 0f, nod, c.Card.CenterX, c.Card.CenterY);
            Kit.RaisedRow(p, c.Card, radius, on ? GardenLook.RowYou : null);
            if (on)
            {
                p.StrokeRound(c.Card.Inset(2f * v), radius - (2f * v), 7f * v, C.ButtonPrimary);
            }

            ChallengePages.Icon(p, task.Kind, c.Icon);
            ChallengePages.Words(p, task, c.Text, 42f * v, 3);
            p.Mark("ui.luckycatch.prize");
            p.FillRound(c.Prize, c.Prize.Height / 2f, C.LuckyCatchPrize);
            float fishH = c.Prize.Height * 0.74f, fishW = fishH * 320f / 235f;
            Box fish = Box.FromCenter(c.Prize.Left + (0.36f * c.Prize.Width), c.Prize.CenterY, fishW, fishH);
            p.Sprite(Blue, fish);
            ChallengePages.Letters(p, s_prizes[i], c.Prize.Left + (0.72f * c.Prize.Width), c.Prize.CenterY, 46f * v, c.Prize.Width * 0.4f, C.InkBrown);
            float share = s.Share(i, !fresh ? (on ? 1f : 0f) : on ? game.Progress / (float)task.Target : 0f, now);
            int count = done ? task.Target : (int)Math.Round(share * task.Target);
            ChallengePages.Bar(p, c.Bar, share, s.Counts[i].For(count, task.Target));
            if (done && share >= 0.999f)
            {
                Kit.CheckBadge(p, c.Button.CenterX, c.Button.CenterY, 96f * v);
            }
            else if (on)
            {
                ChallengePages.Letters(p, PlaytestText.T("luckycatch.active"), c.Button.CenterX, c.Button.CenterY, 50f * v, c.Button.Width * 0.9f, C.ButtonPrimaryEdge);
            }
            else
            {
                bool free = fresh && !s.Busy(now) && !app.DrawingCovered;
                Action? tap = free ? () => s.Tap(i, app.Now) : null;
                if (active == LuckyCatchGame.None)
                {
                    HomeTeamScreen.Pill(p, c.Button, PlaytestText.T("luckycatch.pick_button"), tap ?? s_none, SkinSlices.PillGreen, NavigationSkin.Balance, hit: free);
                }
                else
                {
                    HomeTeamScreen.Pill(p, c.Button, PlaytestText.T("luckycatch.switch"), app.DrawingCovered ? s_none : tap, SkinSlices.PillBlue, NavigationSkin.Balance, hit: free);
                }
            }

            p.PopTransform();
            if (on && !done && fresh && !app.DrawingCovered)
            {
                // The prototype's test: a tap on the bar of the challenge on adds a third of it.
                p.Hit(Kit.Touch(p, c.Bar), s.Test);
            }
        }

        private static readonly Action s_none = () => { };

        private static readonly string[] s_prizes = { "+" + LuckyCatchGame.Fishes[0], "+" + LuckyCatchGame.Fishes[1], "+" + LuckyCatchGame.Fishes[2] };

        /// <summary>
        /// "Switch challenge?" over the page (the owner's word of 2026-12-29: "a small confirmation that the data of the one on will be reset"): the challenge on with
        /// what is done of it, that it starts anew, Switch and, as plain words, Keep going.
        /// </summary>
        public static void Confirm(IPainter p, DesignApp app, float since)
        {
            LuckyCatchSession s = app.Fishing;
            if (s.Game.Active != LuckyCatchGame.None)
            {
                Question(p, app, s, s.Game.Tasks[s.Game.Active], s.Game.Progress, Kit.Pop(since));
            }
        }

        private static void Question(IPainter p, DesignApp app, LuckyCatchSession s, ChallengeTask task, int progress, float pop = 1f)
        {
            p.Mark("ui.luckycatch.confirm");
            CardRegions c = Kit.Card(p, 660f, PlaytestText.T("luckycatch.switch_title"), app.CardClose, pop);
            float y = c.Body.Top + p.U(20f), side = p.U(190f);
            Box row = new Box(c.Body.Left, y, c.Body.Right, y + p.U(230f));
            Kit.RaisedRow(p, row, p.U(40f));
            ChallengePages.Icon(p, task.Kind, Box.FromCenter(row.Left + p.U(24f) + (side / 2f), row.CenterY, side, side));
            float left = row.Left + p.U(48f) + side, right = row.Right - p.U(34f);
            ChallengePages.Words(p, task, new Box(left, row.Top + p.U(24f), right, row.Top + p.U(120f)), p.U(44f), 2, left: true);
            ChallengePages.Bar(p, new Box(left, row.Bottom - p.U(92f), right, row.Bottom - p.U(34f)), progress / (float)task.Target, s.Asked.For(progress, task.Target));
            y = row.Bottom + p.U(26f);
            ChallengePages.Letters(p, PlaytestText.T("luckycatch.switch_note"), c.Body.CenterX, y + p.U(28f), p.U(44f), c.Body.Width * 0.96f, C.InkBrownSoft);
            y += p.U(84f);
            Box button = Box.FromCenter(c.Body.CenterX, y + p.U(66f), p.U(430f), p.U(132f));
            HomeTeamScreen.Pill(p, button, PlaytestText.T("luckycatch.switch"), () =>
            {
                app.CloseOverlay();
                s.Switch(app.Now);
            }, SkinSlices.PillBlue, NavigationSkin.Balance);
            Kit.TextAction(p, Box.FromCenter(c.Body.CenterX, button.Bottom + p.U(74f), p.U(430f), p.U(84f)), PlaytestText.T("luckycatch.keep"), app.CardClose);
            Kit.EndCard(p);
        }
    }
}
