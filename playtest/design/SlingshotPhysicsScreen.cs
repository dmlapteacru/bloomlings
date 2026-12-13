using System;
using System.Collections.Generic;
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

        /// <summary>The hits of the shot whose sound has played, and whether the table's tune has.</summary>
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
    /// of 2026-12-13 to play the same mini-game with physics beside the precomputed one, one table since the owner's word of
    /// the same day): the same header, bar, acorns, reward and cleared card as <see cref="SlingshotScreen"/>, one table with
    /// jars, bottles, cups, plates, pots, jugs, crates, planks, wedges, barrels, cans, stones and apples stacked on it as rigid
    /// bodies that topple, roll, slide and knock each other off, and under the table Twig, his slingshot and the reward. Pull
    /// the band back from the pouch and let go (the dotted arc shows the flight up to where the acorn would hit), or tap an
    /// item to shoot at it. Breaks throw their debris, hard knocks raise dust and shake the page, and three or more breaks in
    /// one shot pop a combo. Rewards are shown, not credited.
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

            // The world shakes on a hard knock; the page's controls stand still.
            (float dx, float dy) = SlingshotPhysicsLook.Shake(Knocks(game), game.Time);
            p.PushTransform(dx * r.Cell, dy * r.Cell, 1f, 0f, 0f);
            SlingshotPhysicsArt.Table(p, r.Planks[0], SlingshotPhysicsLook.Floor(r), r.Cell);
            Items(p, app, r, s, open);
            Puffs(p, r, game);
            Debris(p, r, game);
            p.PopTransform();
            Sling(p, app, r, s, open);
            Combo(p, r, game);
            SlingshotScreen.Acorns(p, r, game.Acorns);
            SlingshotScreen.Reward(p, r, game.Current.Reward);
            Kit.SecondaryButton(p, r.Test, PlaytestText.F("minigame.slingshot.test", SlingshotGame.TestAcorns), () => game.AddAcorns(SlingshotGame.TestAcorns));
            if (s.Aim == null)
            {
                // The hint steps aside while a finger pulls the band down over it.
                p.Text(PlaytestText.T(game.Acorns > 0 ? "minigame.slingshot_physics.hint" : "minigame.slingshot.empty"), r.Hint.CenterX, r.Hint.CenterY, T.Caption, C.InkBrown, r.Hint.Width * 0.92f);
            }

            Sounds(app, s);

            if (game.StageCleared && !game.Busy && game.Time - s.LastBreakAt >= SlingshotPhysicsLook.ClearedDelay)
            {
                bool last = game.Stage + 1 >= game.StageCount;
                SlingshotScreen.ClearedCard(p, game.Current.Reward, last, () =>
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

        /// <summary>The shot's knocks that may shake the page: its hits on heavy things and its thuds, each weighed by the mass behind it.</summary>
        private static IEnumerable<(float At, float Strength, float Weight)> Knocks(SlingshotPhysicsGame game)
        {
            foreach (PhysicsHit hit in game.Hits)
            {
                PhysicsItemSpec spec = PhysicsItems.Of(hit.Kind);
                float mass = spec.Density * spec.Width * spec.Height;
                yield return (hit.At, hit.Strength, mass / 2.5f);
            }

            foreach (PhysicsThud thud in game.Thuds)
            {
                yield return (thud.At, thud.Strength, thud.Mass / 2.5f);
            }
        }

        /// <summary>
        /// Each item turned as its body is, flashing white after a hit. Between shots the table is one touch target: a tap
        /// shoots at the item under the finger, or the nearest within <see cref="SlingshotPhysicsLook.TapReach"/> of it.
        /// </summary>
        private static void Items(IPainter p, DesignApp app, SlingshotRegions r, SlingshotPhysicsSession s, bool open)
        {
            SlingshotPhysicsGame game = s.Game;
            foreach (PhysicsItem item in game.Items)
            {
                Box box = SlingshotPhysicsLook.ItemBox(r, item.X, item.Y, item.Width, item.Height);
                float flash = item.HitAt >= 0f ? Math.Max(0f, 1f - ((game.Time - item.HitAt) / SlingshotLook.FlashSeconds)) : 0f;
                p.PushRotate(SlingshotPhysicsLook.Degrees(item.Angle), box.CenterX, box.CenterY);
                SlingshotPhysicsArt.Item(p, item.Kind, item.Hp, box, flash);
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

        /// <summary>The item under a world point, else the nearest within <see cref="SlingshotPhysicsLook.TapReach"/> cells of its outline (null: none).</summary>
        internal static PhysicsItem? Nearest(SlingshotPhysicsGame game, float x, float y)
        {
            PhysicsItem? best = null;
            float bestDistance = SlingshotPhysicsLook.TapReach;
            foreach (PhysicsItem item in game.Items)
            {
                float d = SlingshotPhysicsLook.DistanceToItem(x, y, item.X, item.Y, item.Width, item.Height, item.Angle);
                if (d <= bestDistance)
                {
                    bestDistance = d;
                    best = item;
                }
            }

            return best;
        }

        /// <summary>A tap on an item: the acorn flies at it along the strongest arc that reaches it first.</summary>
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

        /// <summary>The debris of what broke in this shot, where it broke, flying on the way the item moved; a fall breaks on the floor.</summary>
        private static void Debris(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game)
        {
            foreach (PhysicsHit hit in game.Hits)
            {
                float since = game.Time - hit.At;
                if (!hit.Broke && hit.Kind != PhysicsItemKind.Can)
                {
                    continue;
                }

                if (since < 0f || since > SlingshotPhysicsDebris.DebrisSeconds)
                {
                    continue;
                }

                (float x, float y) = SlingshotPhysicsLook.ToScreen(r, hit.X, hit.Y);
                if (hit.Broke || hit.Cause == PhysicsBreakCause.Acorn)
                {
                    // Cells a second as the page's y runs down.
                    SlingshotPhysicsArt.Debris(p, hit.Kind, x, y, hit.Vx, -hit.Vy, since, r.Cell, hit.Id);
                }
            }
        }

        /// <summary>A little dust where something landed hard without breaking.</summary>
        private static void Puffs(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game)
        {
            foreach (PhysicsThud thud in game.Thuds)
            {
                float since = game.Time - thud.At;
                if (since < 0f || since > SlingshotPhysicsDebris.PuffSeconds)
                {
                    continue;
                }

                (float x, float y) = SlingshotPhysicsLook.ToScreen(r, thud.X, thud.Y);
                SlingshotPhysicsArt.Puff(p, x, y, Math.Min(1f, (thud.Strength - SlingshotPhysicsGame.ThudSpeed) / 6f), since, r.Cell);
            }
        }

        /// <summary>Three or more breaks in one shot: "Combo ×N" pops over the table where the last one broke, growing with each.</summary>
        private static void Combo(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game)
        {
            int broken = 0;
            PhysicsHit last = default;
            foreach (PhysicsHit hit in game.Hits)
            {
                if (hit.Broke)
                {
                    broken++;
                    last = hit;
                }
            }

            if (broken < SlingshotPhysicsLook.ComboFrom)
            {
                return;
            }

            (float scale, float alpha, float rise) = SlingshotPhysicsLook.Combo(game.Time - last.At);
            if (alpha <= 0f)
            {
                return;
            }

            p.Mark("ui.minigame.combo");
            (float x, float y) = SlingshotPhysicsLook.ToScreen(r, Math.Max(1.4f, Math.Min(SlingshotPhysicsLook.TableWidth - 1.4f, last.X)), Math.Max(last.Y + 1.2f, 1.6f) + rise);
            p.PushAlpha(alpha);
            p.Text(PlaytestText.F("minigame.slingshot_physics.combo", broken), x, y, T.Reward, C.InkBrown, r.Shelves.Width * 0.8f, scale * (1f + (0.06f * Math.Min(6, broken - SlingshotPhysicsLook.ComboFrom))), TextLook.Headline);
            p.PopAlpha();
        }

        /// <summary>
        /// Twig and his slingshot: the band follows the finger (held at the longest pull) with the acorn in the pouch and, once
        /// the pull is long enough to shoot, the dotted arc up to where the acorn would hit; the acorn in flight, and its pop
        /// where it first hit. A finger that goes down round the slingshot pulls it.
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
                Trajectory(p, r, game, aim.Vx, aim.Vy, aim.Strength);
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
                // A cream flash where the acorn first struck.
                float t = (game.Time - at) / SlingshotPhysicsLook.PopSeconds;
                (float sx, float sy) = SlingshotPhysicsLook.ToScreen(r, hx, hy);
                p.Mark("ui.minigame.acorn_pop");
                p.FillCircle(sx, sy, acorn * (0.5f + (1.1f * t)), C.CreamTop.WithAlpha(0.7f * (1f - t)));
                p.StrokeCircle(sx, sy, acorn * (0.7f + (1.4f * t)), Math.Max(1.5f, acorn * 0.12f * (1f - t)), Rgba.White.WithAlpha(0.8f * (1f - t)));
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

        /// <summary>
        /// The aim's dotted arc: the acorn's flight up to where it would first hit (at most <see cref="SlingshotPhysicsLook.TrajectorySeconds"/>),
        /// dots shrinking and fading along it, stronger with a longer pull, and a ring on the item it would hit.
        /// </summary>
        private static void Trajectory(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game, float vx, float vy, float strength)
        {
            p.Mark("ui.minigame.aim");
            (float ox, float oy) = SlingshotPhysicsLook.Pouch(r);
            var hit = game.PathHit(ox, oy, vx, vy);
            float until = hit is { } h ? Math.Min(h.T, SlingshotPhysicsLook.TrajectorySeconds) : SlingshotPhysicsLook.TrajectorySeconds;
            int count = (int)Math.Round(SlingshotPhysicsLook.TrajectorySeconds / SlingshotPhysicsLook.DotEvery);
            int i = 0;
            float dot = r.Cell * 0.09f;
            foreach ((float x, float y, float t) in SlingshotPhysicsGame.Trajectory(ox, oy, vx, vy, count, SlingshotPhysicsLook.DotEvery))
            {
                if (t > until)
                {
                    break;
                }

                float fade = 1f - (i / (float)count);
                (float sx, float sy) = SlingshotPhysicsLook.ToScreen(r, x, y);
                float size = dot * (0.6f + (0.4f * fade));
                p.FillCircle(sx, sy, size * 1.35f, C.InkBrown.WithAlpha(0.35f * fade * (0.5f + (0.5f * strength))));
                p.FillCircle(sx, sy, size, C.CreamTop.WithAlpha(0.95f * fade));
                i++;
            }

            if (hit is { } target && target.T <= SlingshotPhysicsLook.TrajectorySeconds)
            {
                (float sx, float sy) = SlingshotPhysicsLook.ToScreen(r, target.X, target.Y);
                p.StrokeCircle(sx, sy, dot * 2.2f, Math.Max(1.5f, dot * 0.45f), C.CreamTop.WithAlpha(0.95f));
                p.StrokeCircle(sx, sy, dot * 2.2f + Math.Max(1.5f, dot * 0.45f), Math.Max(1f, dot * 0.2f), C.InkBrown.WithAlpha(0.4f));
            }
        }

        /// <summary>The shot's hits as they happen: a break's clink, a knock's thud (one of each a frame), the table's tune when it empties.</summary>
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
