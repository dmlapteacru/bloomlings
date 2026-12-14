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

        /// <summary>Where the finger went down on the band, and whether it has since moved past the touch slop: a tap there never shoots.</summary>
        public (float X, float Y) AimFrom { get; set; }

        public bool AimMoved { get; set; }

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

        public bool FireAt(float x, float y)
        {
            if (!Game.FireAt(x, y))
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
    /// the same day): the same header, bar, acorns, reward and cleared card as <see cref="SlingshotScreen"/>, one table with the
    /// owner's twenty kinds of things on it (plan §4.6: what pops, what cracks, what never breaks, mossy stone) as rigid bodies
    /// that topple, roll, slide and knock each other off, and under the table Twig, his slingshot and the reward. The acorn
    /// flies into the scene and strikes where it is aimed (the owner's videos of 2026-12-13): tap a point on an item, or pull
    /// the band back and let go (the dotted arc ends in a ring on the point). The goal is an empty table. A break pops in place,
    /// what never breaks rings when struck and lands with its material's sound, hard knocks raise dust and shake the page, and
    /// three or more gone in one shot pop a combo. Damage shows on the items, never as a number. Rewards are shown, not credited.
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
            SlingshotScreen.Bar(p, r, game.Stage, game.StageCleared, game.StageCount, table: true);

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
            SlingshotScreen.Reward(p, r, game.Current.Reward, table: true);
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
                }, table: true);
            }
        }

        /// <summary>The shot's knocks that may shake the page: its hits on heavy things and its thuds, each weighed by the mass behind it.</summary>
        private static IEnumerable<(float At, float Strength, float Weight)> Knocks(SlingshotPhysicsGame game)
        {
            foreach (PhysicsHit hit in game.Hits)
            {
                PhysicsItemSpec spec = PhysicsItems.Of(hit.Kind);
                (float w, float h, float d) = spec.Size;
                float mass = spec.Density * w * h * d * 0.6f;
                yield return (hit.At, hit.Strength, mass / 2.5f);
            }

            foreach (PhysicsThud thud in game.Thuds)
            {
                yield return (thud.At, thud.Strength, thud.Mass / 2.5f);
            }
        }

        /// <summary>
        /// Each item flashing white after a hit. Interim, until the volumetric drawing lands: the flat 2D art of each item at its
        /// box's middle projected onto the view plane (<see cref="PhysicsView.Project"/>), the farthest first, turned by its roll
        /// as the viewer sees it. Between shots the scene is one touch target: a tap strikes the first item on the viewer's line
        /// through the finger, or the middle of the nearest within <see cref="SlingshotPhysicsLook.TapReach"/>.
        /// </summary>
        private static void Items(IPainter p, DesignApp app, SlingshotRegions r, SlingshotPhysicsSession s, bool open)
        {
            SlingshotPhysicsGame game = s.Game;
            var order = new List<PhysicsItem>(game.Items);
            order.Sort((a, b) => Depth(b).CompareTo(Depth(a)));
            foreach (PhysicsItem item in order)
            {
                (float u, float v, _) = PhysicsView.Project(item.X, item.Y, item.Z);
                Box box = SlingshotPhysicsLook.ItemBox(r, u, v, item.Width, item.Height);
                float flash = item.HitAt >= 0f ? Math.Max(0f, 1f - ((game.Time - item.HitAt) / SlingshotLook.FlashSeconds)) : 0f;
                float turn = SlingshotPhysicsLook.Degrees(Roll(item));
                p.PushRotate(turn, box.CenterX, box.CenterY);
                SlingshotPhysicsArt.Item(p, item.Kind, item.Hp, box, flash, turn, item.Struck);
                p.PopTransform();
            }

            if (open && s.Aim == null && game.Items.Count > 0)
            {
                p.Hit(SlingshotPhysicsLook.ShelvesArea(r), () =>
                {
                    (float u, float v) = SlingshotPhysicsLook.ToWorld(r, p.TapPoint.X, p.TapPoint.Y);
                    if (s.Game.ItemAt(u, v) != null)
                    {
                        Shoot(app, u, v);
                    }
                    else if (Nearest(s.Game, u, v) is PhysicsItem target)
                    {
                        (float tu, float tv, _) = PhysicsView.Project(target.X, target.Y, target.Z);
                        Shoot(app, tu, tv);
                    }
                });
            }
        }

        /// <summary>How far into the scene an item's middle lies (the interim drawing paints the farthest first).</summary>
        private static float Depth(PhysicsItem item) => PhysicsView.Project(item.X, item.Y, item.Z).Depth;

        /// <summary>An item's turn about the viewer's line (radians, counter-clockwise as seen): where its up axis points on the page.</summary>
        internal static float Roll(PhysicsItem item)
        {
            (float x, float y, float z) = item.Rotation.Rotate(0f, 1f, 0f);
            (float u, float v, _) = PhysicsView.Project(x, y, z);
            return (u * u) + (v * v) < 1e-6f ? 0f : (float)Math.Atan2(-u, v);
        }

        /// <summary>The item whose projected box is nearest a view-plane point, within <see cref="SlingshotPhysicsLook.TapReach"/> cells of its outline (null: none).</summary>
        internal static PhysicsItem? Nearest(SlingshotPhysicsGame game, float u, float v)
        {
            PhysicsItem? best = null;
            float bestDistance = SlingshotPhysicsLook.TapReach;
            foreach (PhysicsItem item in game.Items)
            {
                (float cu, float cv, _) = PhysicsView.Project(item.X, item.Y, item.Z);
                float d = SlingshotPhysicsLook.DistanceToItem(u, v, cu, cv, item.Width, item.Height, Roll(item));
                if (d <= bestDistance)
                {
                    bestDistance = d;
                    best = item;
                }
            }

            return best;
        }

        /// <summary>A shot at the view-plane point (x, y): the acorn flies into the scene and strikes the first item on its line.</summary>
        private static void Shoot(DesignApp app, float x, float y)
        {
            SlingshotPhysicsSession s = app.SlingshotPhysics;
            if (s.Game.Acorns <= 0)
            {
                app.Sound.Play(SoundCue.Refused);
                return;
            }

            if (s.FireAt(x, y))
            {
                app.Sound.Play(SoundCue.Tap);
            }
        }

        /// <summary>
        /// The debris of what broke in this shot, popping where it broke; what fell lands on the floor with its material's end
        /// (glass shatters, tin clanks, rubber bounces); a strike on tin rings.
        /// </summary>
        private static void Debris(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game)
        {
            foreach (PhysicsHit hit in game.Hits)
            {
                float since = game.Time - hit.At;
                if (!hit.Broke && PhysicsItems.Of(hit.Kind).Material != PhysicsMaterial.Tin)
                {
                    continue;
                }

                if (since < 0f || since > SlingshotPhysicsDebris.DebrisSeconds)
                {
                    continue;
                }

                (float hu, float hv, _) = PhysicsView.Project(hit.X, hit.Y, hit.Z);
                (float x, float y) = SlingshotPhysicsLook.ToScreen(r, hu, hv);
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

                (float tu, float tv, _) = PhysicsView.Project(thud.X, thud.Y, thud.Z);
                (float x, float y) = SlingshotPhysicsLook.ToScreen(r, tu, tv);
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
            (float lu, float lv, _) = PhysicsView.Project(last.X, last.Y, last.Z);
            (float x, float y) = SlingshotPhysicsLook.ToScreen(r, Math.Max(1.4f, Math.Min(SlingshotPhysicsLook.TableWidth - 1.4f, lu)), Math.Max(lv + 1.2f, 1.6f) + rise);
            p.PushAlpha(alpha);
            p.Text(PlaytestText.F("minigame.slingshot_physics.combo", broken), x, y, T.Reward, C.InkBrown, r.Shelves.Width * 0.8f, scale * (1f + (0.06f * Math.Min(6, broken - SlingshotPhysicsLook.ComboFrom))), TextLook.Headline);
            p.PopAlpha();
        }

        /// <summary>
        /// Twig and his slingshot: the band follows the finger (held at the longest pull) with the acorn in the pouch and, once
        /// the pull is long enough to shoot, the dotted arc to the point it aims at with a ring there; the acorn flying into the
        /// scene, shrinking, its flash where it strikes, and the spent acorn dropping to the floor. A finger that goes down round
        /// the slingshot pulls it.
        /// </summary>
        private static void Sling(IPainter p, DesignApp app, SlingshotRegions r, SlingshotPhysicsSession s, bool open)
        {
            SlingshotPhysicsGame game = s.Game;
            (float restX, float restY) = SlingshotLook.Pouch(r.Sling, 0f);
            float px = restX, py = restY;
            var pull = ((float PouchX, float PouchY, float TargetX, float TargetY, float Strength, bool Shoots)?)null;
            if (s.Aim is (float fx, float fy) && open)
            {
                pull = SlingshotPhysicsLook.Pull(r, fx, fy);
                px = pull.Value.PouchX;
                py = pull.Value.PouchY;
            }

            SlingshotScreen.SlingFrame(p, r, px, py);
            float acorn = SlingshotScreen.AcornSize(r);
            bool flying = game.Strike is { Struck: false };
            if (!flying && !game.Busy && game.Acorns > 0 && !game.StageCleared)
            {
                SlingshotScreen.Acorn(p, Box.FromCenter(px, py, acorn, acorn));
            }

            SlingshotScreen.PouchLeather(p, r, px, py);
            if (pull is { Shoots: true } aim)
            {
                Trajectory(p, r, game, px, py, aim.TargetX, aim.TargetY, aim.Strength);
            }

            if (game.Strike is { } strike)
            {
                (float tx, float ty) = SlingshotPhysicsLook.ToScreen(r, strike.U, strike.V);
                float flight = SlingshotPhysicsGame.FlightSeconds;
                float since = game.Time - strike.FiredAt;
                if (!strike.Struck)
                {
                    (float ax, float ay, float scale) = SlingshotPhysicsLook.Flight(restX, restY, tx, ty, since / flight, r.Cell);
                    p.PushRotate(since * 720f, ax, ay);
                    SlingshotScreen.Acorn(p, Box.FromCenter(ax, ay, acorn * scale, acorn * scale));
                    p.PopTransform();
                }
                else
                {
                    float after = game.Time - strike.StrikeAt;
                    if (after < SlingshotPhysicsLook.PopSeconds)
                    {
                        // A cream flash and a white ring where the acorn struck.
                        float t = after / SlingshotPhysicsLook.PopSeconds;
                        p.Mark("ui.minigame.acorn_pop");
                        p.FillCircle(tx, ty, acorn * (0.6f + (1.4f * t)), C.CreamTop.WithAlpha(0.75f * (1f - t)));
                        p.StrokeCircle(tx, ty, acorn * (0.8f + (1.8f * t)), Math.Max(1.5f, acorn * 0.14f * (1f - t)), Rgba.White.WithAlpha(0.85f * (1f - t)));
                    }

                    (float dx, float dy, float alpha) = SlingshotPhysicsLook.Drop(tx, ty, SlingshotPhysicsLook.Floor(r), after, r.Cell);
                    if (alpha > 0f)
                    {
                        float small = acorn * 0.55f;
                        p.PushAlpha(alpha);
                        p.PushRotate(after * 540f, dx, dy);
                        SlingshotScreen.Acorn(p, Box.FromCenter(dx, dy, small, small));
                        p.PopTransform();
                        p.PopAlpha();
                    }
                }
            }

            if (open)
            {
                // A finger that moves less than the touch slop (touch.slop) only taps.
                float slop = TouchGesture.SlopPixels(p is PainterBase b ? b.Dpi : 0f, p.Width);
                p.Drag(SlingshotPhysicsLook.PullArea(r), (phase, x, y) => Pull(app, r, slop, phase, x, y));
            }
        }

        /// <summary>
        /// The finger on the band: it follows while down, and lets go to shoot. A pull too short to shoot, or a touch that never
        /// moved past the slop (a tap round the slingshot), lets go quietly.
        /// </summary>
        private static void Pull(DesignApp app, SlingshotRegions r, float slop, DragPhase phase, float x, float y)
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
                    s.AimFrom = (x, y);
                    s.AimMoved = false;
                    break;
                case DragPhase.Move:
                    if (s.Aim != null)
                    {
                        s.Aim = (x, y);
                        float dx = x - s.AimFrom.X, dy = y - s.AimFrom.Y;
                        s.AimMoved |= (dx * dx) + (dy * dy) > slop * slop;
                    }

                    break;
                case DragPhase.Up:
                    if (s.Aim == null)
                    {
                        return;
                    }

                    (_, _, float tx, float ty, _, bool shoots) = SlingshotPhysicsLook.Pull(r, x, y);
                    s.Aim = null;
                    if (shoots && s.AimMoved)
                    {
                        Shoot(app, tx, ty);
                    }

                    break;
                default:
                    s.Aim = null;
                    break;
            }
        }

        /// <summary>
        /// The aim's dotted arc from the pulled pouch (px, py) into the scene to the world point (tx, ty): dots shrinking and
        /// fading as they go in, stronger with a longer pull, and a ring on the point (bolder when it is on an item).
        /// </summary>
        private static void Trajectory(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game, float px, float py, float tx, float ty, float strength)
        {
            p.Mark("ui.minigame.aim");
            (float sx1, float sy1) = SlingshotPhysicsLook.ToScreen(r, tx, ty);
            float dot = r.Cell * 0.09f;
            int count = SlingshotPhysicsLook.AimDots;
            for (int i = 1; i < count; i++)
            {
                float t = i / (float)count;
                (float x, float y, float scale) = SlingshotPhysicsLook.Flight(px, py, sx1, sy1, t, r.Cell);
                float size = dot * scale;
                p.FillCircle(x, y, size * 1.35f, C.InkBrown.WithAlpha(0.35f * (0.5f + (0.5f * strength))));
                p.FillCircle(x, y, size, C.CreamTop.WithAlpha(0.95f));
            }

            bool on = game.ItemAt(tx, ty) != null;
            float ring = dot * 2.6f, width = Math.Max(1.5f, dot * (on ? 0.6f : 0.35f));
            p.StrokeCircle(sx1, sy1, ring, width, C.CreamTop.WithAlpha(on ? 1f : 0.7f));
            p.StrokeCircle(sx1, sy1, ring + width, Math.Max(1f, dot * 0.2f), C.InkBrown.WithAlpha(on ? 0.55f : 0.3f));
            p.Line(sx1 - (ring * 0.45f), sy1, sx1 + (ring * 0.45f), sy1, Math.Max(1f, dot * 0.25f), C.InkBrown.WithAlpha(on ? 0.6f : 0.35f));
            p.Line(sx1, sy1 - (ring * 0.45f), sx1, sy1 + (ring * 0.45f), Math.Max(1f, dot * 0.25f), C.InkBrown.WithAlpha(on ? 0.6f : 0.35f));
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
