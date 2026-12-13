using System;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The playtest's state of the physics slingshot (the owner's comparison prototype of 2026-12-13): the game, the screen
    /// clock it last moved the game to, the finger pulling the band, and the hits already heard. In memory only.
    /// </summary>
    public sealed class SlingshotPhysicsSession
    {
        private float _last = -1f;

        public SlingshotPhysicsGame Game { get; private set; } = new SlingshotPhysicsGame();

        /// <summary>The finger pulling the band, in screen pixels (null when none).</summary>
        public (float X, float Y)? Aim { get; set; }

        /// <summary>The hits of the shot whose sound has played, and whether the shelf's tune has.</summary>
        public int Sounded { get; set; }

        public bool Tuned { get; set; }

        /// <summary>
        /// Moves the game on to the screen's clock <paramref name="now"/>: the world takes its fixed steps for the time passed
        /// (a frame longer than a tenth of a second counts as one, so a pause never makes a jump).
        /// </summary>
        public void Update(float now)
        {
            if (_last < 0f || now < _last)
            {
                _last = now;
            }

            Game.Advance(Math.Min(0.1f, now - _last));
            _last = now;
        }

        public bool Fire(float x, float y, float vx, float vy)
        {
            if (!Game.Fire(x, y, vx, vy))
            {
                return false;
            }

            Sounded = 0;
            Tuned = false;
            Aim = null;
            return true;
        }

        public void Restart()
        {
            Game = new SlingshotPhysicsGame();
            Aim = null;
            Sounded = 0;
            Tuned = false;
        }

        public void Next()
        {
            Game.NextStage();
            Sounded = 0;
            Tuned = false;
        }

        /// <summary>When the last item of the shot broke (the game's clock), or −1.</summary>
        public float LastBreakAt
        {
            get
            {
                float at = -1f;
                foreach (PhysicsHit hit in Game.Hits)
                {
                    if (hit.Broke)
                    {
                        at = Math.Max(at, hit.At);
                    }
                }

                return at;
            }
        }
    }

    /// <summary>
    /// The physics slingshot's page (<see cref="SlingshotPhysicsLook"/>, <see cref="SlingshotPhysicsGame"/>; the owner's ask
    /// of 2026-12-13 to play the same mini-game with physics beside the precomputed one): the same header, bar, acorns, reward,
    /// shelves, items and cleared card as <see cref="SlingshotScreen"/>, but the jars, pots and crates are rigid bodies that
    /// topple, slide and knock each other off. Pull the band back from the pouch and let go (the dotted arc shows the first
    /// 0.6 s of the flight), or tap an item to shoot at it. Rewards are shown, not credited.
    /// </summary>
    public static class SlingshotPhysicsScreen
    {
        public static void Draw(IPainter p, DesignApp app, float since)
        {
            SlingshotPhysicsSession s = app.SlingshotPhysics;
            s.Update(app.Now);
            SlingshotPhysicsGame game = s.Game;
            p.Mark("ui.minigame.slingshot_physics");
            Box screen = new Box(0f, 0f, p.Width, p.Height);
            p.FillRoundGradient(screen, 0f, C.RayLight.Mix(C.CreamTop, 0.5f), C.WoodLight.Mix(C.CreamFace, 0.45f));
            p.Hit(screen, () => { });
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            SlingshotRegions r = SlingshotPhysicsLook.Page(safe, p.U(1f));
            bool open = !game.Busy && !game.StageCleared;

            SlingshotScreen.Header(p, app, r, "minigame.slingshot_physics.title");
            SlingshotScreen.Bar(p, r, game.Stage, game.StageCleared, game.StageCount);
            SlingshotScreen.Planks(p, r);
            Items(p, app, r, s, open);
            Breaks(p, r, game);
            Sling(p, app, r, s, open);
            SlingshotScreen.Acorns(p, r, game.Acorns);
            SlingshotScreen.Reward(p, r, game.Current);
            Kit.SecondaryButton(p, r.Test, PlaytestText.F("minigame.slingshot.test", SlingshotGame.TestAcorns), () => game.AddAcorns(SlingshotGame.TestAcorns));
            p.Text(PlaytestText.T(game.Acorns > 0 ? "minigame.slingshot_physics.hint" : "minigame.slingshot.empty"), r.Hint.CenterX, r.Hint.CenterY, T.Caption, C.InkBrown, r.Hint.Width * 0.92f);
            Sounds(app, s);

            if (game.StageCleared && !game.Busy && game.Time - s.LastBreakAt >= SlingshotPhysicsLook.ClearedDelay)
            {
                bool last = game.Stage + 1 >= game.StageCount;
                SlingshotScreen.ClearedCard(p, game.Current, last, () =>
                {
                    if (last)
                    {
                        s.Restart();
                    }
                    else
                    {
                        s.Next();
                    }
                });
            }
        }

        /// <summary>
        /// Each item turned as its body is, flashing white after a hit. Between shots the shelves are one touch target: a tap
        /// shoots at the item nearest the finger (bodies move and turn, so they have no grid of cells to tap).
        /// </summary>
        private static void Items(IPainter p, DesignApp app, SlingshotRegions r, SlingshotPhysicsSession s, bool open)
        {
            SlingshotPhysicsGame game = s.Game;
            foreach (PhysicsItem item in game.Items)
            {
                Box box = SlingshotPhysicsLook.ItemBox(r, item.X, item.Y);
                float flash = item.HitAt >= 0f ? Math.Max(0f, 1f - ((game.Time - item.HitAt) / SlingshotLook.FlashSeconds)) : 0f;
                p.PushRotate(SlingshotPhysicsLook.Degrees(item.Angle), box.CenterX, box.CenterY);
                SlingshotScreen.Item(p, item.Kind, item.Hp, box, flash);
                p.PopTransform();
            }

            if (open && s.Aim == null && game.Items.Count > 0)
            {
                p.Hit(SlingshotPhysicsLook.ShelvesArea(r), () =>
                {
                    (float x, float y) = SlingshotPhysicsLook.ToWorld(r, p.TapPoint.X, p.TapPoint.Y);
                    if (Nearest(s.Game, x, y) is PhysicsItem target)
                    {
                        Shoot(app, r, target);
                    }
                });
            }
        }

        /// <summary>The item nearest a world point, within <see cref="SlingshotPhysicsLook.TapReach"/> cells of its middle (null: none).</summary>
        private static PhysicsItem? Nearest(SlingshotPhysicsGame game, float x, float y)
        {
            PhysicsItem? best = null;
            float bestDistance = SlingshotPhysicsLook.TapReach * SlingshotPhysicsLook.TapReach;
            foreach (PhysicsItem item in game.Items)
            {
                float dx = item.X - x, dy = item.Y - y, d = (dx * dx) + (dy * dy);
                if (d <= bestDistance)
                {
                    bestDistance = d;
                    best = item;
                }
            }

            return best;
        }

        /// <summary>A tap on an item: the acorn flies at it along the quickest arc that reaches it first.</summary>
        private static void Shoot(DesignApp app, SlingshotRegions r, PhysicsItem item)
        {
            SlingshotPhysicsSession s = app.SlingshotPhysics;
            if (s.Game.Acorns <= 0)
            {
                app.Sound.Play(SoundCue.Refused);
                return;
            }

            (float ox, float oy) = SlingshotPhysicsLook.Pouch(r);
            (float vx, float vy) = s.Game.AimAtItem(item, ox, oy);
            if (s.Fire(ox, oy, vx, vy))
            {
                app.Sound.Play(SoundCue.Tap);
            }
        }

        /// <summary>The shards of what broke in this shot, where it broke (an item that left the screen breaks out of sight).</summary>
        private static void Breaks(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game)
        {
            foreach (PhysicsHit hit in game.Hits)
            {
                if (!hit.Broke)
                {
                    continue;
                }

                float since = game.Time - hit.At;
                if (since < 0f || since > SlingshotLook.ShardSeconds)
                {
                    continue;
                }

                (float x, float y) = SlingshotPhysicsLook.ToScreen(r, hit.X, hit.Y);
                SlingshotScreen.Shards(p, new ShelfBreak(hit.Id, hit.Kind, 0, since), Box.FromCenter(x, y, r.Cell, r.Cell), r.Cell);
            }
        }

        /// <summary>
        /// Twig and his slingshot: the band follows the finger (held at the longest pull) with the acorn in the pouch and, once
        /// the pull is long enough to shoot, the dotted arc of its first 0.6 s; the acorn in flight, and its pop where it hit.
        /// A finger that goes down round the slingshot pulls it.
        /// </summary>
        private static void Sling(IPainter p, DesignApp app, SlingshotRegions r, SlingshotPhysicsSession s, bool open)
        {
            SlingshotPhysicsGame game = s.Game;
            (float restX, float restY) = SlingshotLook.Pouch(r.Sling, 0f);
            float px = restX, py = restY;
            var pull = ((float PouchX, float PouchY, float Vx, float Vy, float Strength, bool Shoots)?)null;
            if (s.Aim is (float fx, float fy) && open)
            {
                pull = SlingshotPhysicsLook.Pull(r, fx, fy, SlingshotPhysicsGame.MaxSpeed);
                px = pull.Value.PouchX;
                py = pull.Value.PouchY;
            }

            SlingshotScreen.SlingFrame(p, r, px, py);
            float acorn = SlingshotScreen.AcornSize(r);
            if (!game.Busy && game.Acorns > 0 && !game.StageCleared)
            {
                SlingshotScreen.Acorn(p, Box.FromCenter(px, py, acorn, acorn));
            }

            SlingshotScreen.PouchLeather(p, r, px, py);
            if (pull is { Shoots: true } aim)
            {
                Trajectory(p, r, aim.Vx, aim.Vy, aim.Strength);
            }

            if (game.Acorn is (float ax, float ay, float turn))
            {
                (float sx, float sy) = SlingshotPhysicsLook.ToScreen(r, ax, ay);
                p.PushRotate(SlingshotPhysicsLook.Degrees(turn), sx, sy);
                SlingshotScreen.Acorn(p, Box.FromCenter(sx, sy, acorn, acorn));
                p.PopTransform();
            }

            if (game.AcornPop is (float hx, float hy, float at) && game.Time - at < SlingshotPhysicsLook.PopSeconds)
            {
                // The acorn bounces off what it hit, spinning and fading, with a little puff.
                float t = (game.Time - at) / SlingshotPhysicsLook.PopSeconds;
                (float sx, float sy) = SlingshotPhysicsLook.ToScreen(r, hx, hy);
                p.Mark("ui.minigame.acorn_pop");
                p.FillCircle(sx, sy, acorn * (0.4f + (0.8f * t)), C.CreamTop.WithAlpha(0.6f * (1f - t)));
                p.PushAlpha(1f - t);
                p.PushRotate(t * 400f, sx, sy + (acorn * 1.5f * t * t));
                SlingshotScreen.Acorn(p, Box.FromCenter(sx, sy + (acorn * 1.5f * t * t), acorn * (1f - (0.3f * t)), acorn * (1f - (0.3f * t))));
                p.PopTransform();
                p.PopAlpha();
            }

            if (open)
            {
                p.Drag(SlingshotPhysicsLook.PullArea(r), (phase, x, y) => Pull(app, r, phase, x, y));
            }
        }

        /// <summary>The finger on the band: it follows while down, and lets go to shoot (a pull too short to shoot lets go quietly).</summary>
        private static void Pull(DesignApp app, SlingshotRegions r, DragPhase phase, float x, float y)
        {
            SlingshotPhysicsSession s = app.SlingshotPhysics;
            switch (phase)
            {
                case DragPhase.Down:
                    if (s.Game.Acorns <= 0)
                    {
                        app.Sound.Play(SoundCue.Refused);
                        return;
                    }

                    s.Aim = (x, y);
                    break;
                case DragPhase.Move:
                    if (s.Aim != null)
                    {
                        s.Aim = (x, y);
                    }

                    break;
                case DragPhase.Up:
                    if (s.Aim == null)
                    {
                        return;
                    }

                    (_, _, float vx, float vy, _, bool shoots) = SlingshotPhysicsLook.Pull(r, x, y, SlingshotPhysicsGame.MaxSpeed);
                    s.Aim = null;
                    if (shoots)
                    {
                        (float ox, float oy) = SlingshotPhysicsLook.Pouch(r);
                        if (s.Fire(ox, oy, vx, vy))
                        {
                            app.Sound.Play(SoundCue.Tap);
                        }
                    }

                    break;
                default:
                    s.Aim = null;
                    break;
            }
        }

        /// <summary>The aim's dotted arc: the acorn's first 0.6 s, dots shrinking and fading along it, stronger with a longer pull.</summary>
        private static void Trajectory(IPainter p, SlingshotRegions r, float vx, float vy, float strength)
        {
            p.Mark("ui.minigame.aim");
            (float ox, float oy) = SlingshotPhysicsLook.Pouch(r);
            int count = (int)Math.Round(SlingshotPhysicsLook.TrajectorySeconds / SlingshotPhysicsLook.DotEvery);
            int i = 0;
            float dot = r.Cell * 0.09f;
            foreach ((float x, float y, _) in SlingshotPhysicsGame.Trajectory(ox, oy, vx, vy, count, SlingshotPhysicsLook.DotEvery))
            {
                float fade = 1f - (i / (float)count);
                (float sx, float sy) = SlingshotPhysicsLook.ToScreen(r, x, y);
                float size = dot * (0.6f + (0.4f * fade));
                p.FillCircle(sx, sy, size * 1.35f, C.InkBrown.WithAlpha(0.35f * fade * (0.5f + (0.5f * strength))));
                p.FillCircle(sx, sy, size, C.CreamTop.WithAlpha(0.95f * fade));
                i++;
            }
        }

        /// <summary>The shot's hits as they happen: a break's clink, a crack's knock (one of each a frame), the shelf's tune when it empties.</summary>
        private static void Sounds(DesignApp app, SlingshotPhysicsSession s)
        {
            SlingshotPhysicsGame game = s.Game;
            bool broke = false, cracked = false;
            while (s.Sounded < game.Hits.Count)
            {
                PhysicsHit hit = game.Hits[s.Sounded++];
                broke |= hit.Broke;
                cracked |= !hit.Broke;
            }

            if (broke)
            {
                app.Sound.Play(SoundCue.Clear);
            }
            else if (cracked)
            {
                app.Sound.Play(SoundCue.Refused);
            }

            if (!s.Tuned && game.StageCleared && !game.Busy)
            {
                s.Tuned = true;
                app.Sound.Play(SoundCue.PodDone);
            }
        }
    }
}
