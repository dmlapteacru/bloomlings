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
    /// clock it last moved the game to, the finger pulling the band, the hits already heard, and the volumes' renderer the page
    /// reuses every frame. In memory only.
    /// </summary>
    public sealed class SlingshotPhysicsSession
    {
        private float _last = -1f;

        public SlingshotPhysicsGame Game { get; private set; } = new SlingshotPhysicsGame();

        /// <summary>The renderer of the scene's volumes, kept for the page (its lists are reused frame to frame).</summary>
        public VolumeRenderer Renderer { get; } = SlingshotPhysicsVolumeArt.NewRenderer();

        /// <summary>The pictured jars' breaks being shown, cut from the jars as drawn (reused frame to frame).</summary>
        public SlingshotPhysicsBreaks Breaks { get; } = new SlingshotPhysicsBreaks();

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

        public bool FireAt(float u, float v)
        {
            if (!Game.FireAt(u, v))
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
            Game.Dispose();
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
                IReadOnlyList<PhysicsHit> hits = Game.Hits;
                for (int i = 0; i < hits.Count; i++)
                {
                    if (hits[i].Broke)
                    {
                        at = Math.Max(at, hits[i].At);
                    }
                }

                return at;
            }
        }
    }

    /// <summary>
    /// The physics slingshot's page (<see cref="SlingshotPhysicsLook"/>, <see cref="SlingshotPhysicsGame"/>; the owner's ask
    /// of 2026-12-13 to play the same mini-game with physics beside the precomputed one, in 3D since the owner's word of
    /// 2026-12-14): the same header, bar, acorns, reward and cleared card as <see cref="SlingshotScreen"/>, and under them the
    /// scene as the owner's storyboard lays it out: one table across the page's width with a big structure of the owner's
    /// twenty kinds of things on it (plan §4.6: what pops, what cracks, what never breaks, mossy stone), real 3D rigid bodies
    /// drawn as shaded volumes from the one fixed viewpoint (<see cref="SlingshotPhysicsVolumeArt"/>: no perspective), the
    /// garden's ground in front of and under the table where what falls lands, and on the page's bottom Twig, his slingshot
    /// and the reward. The acorn flies into the scene as a small volume and strikes where it is aimed: tap a point on an item,
    /// or pull the band back and let go (the dotted arc ends in a ring on the point, bold over an item). The goal is an empty
    /// table. A break pops in place, what never breaks rings when struck and lands on the ground with its material's sound,
    /// what falls behind the table drops out of sight, hard knocks raise dust and shake the page, and three or more gone in
    /// one shot pop a combo. Damage shows on the items, never as a number. Rewards are shown, not credited.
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
            p.Hit(screen, () => { });
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            SlingshotRegions r = SlingshotPhysicsLook.Page(safe, p.U(1f));
            bool open = !game.Busy && !game.StageCleared;

            SlingshotPhysicsArt.Garden(p, r, p.Width, p.Height);
            SlingshotScreen.Header(p, app, r, "minigame.slingshot_physics.title");
            SlingshotScreen.Bar(p, r, game.Stage, game.StageCleared, game.StageCount, table: true);

            // The world shakes on a hard knock; the page's controls stand still.
            (float dx, float dy) = Shake(game);
            p.PushTransform(dx * r.Cell, dy * r.Cell, 1f, 0f, 0f);
            SlingshotPhysicsArt.Patch(p, r);
            Scene(p, r, s);
            Puffs(p, r, game);
            Debris(p, r, game);
            Pop(p, r, game);
            p.PopTransform();
            if (open && s.Aim == null && game.Items.Count > 0)
            {
                // Between shots the scene is one touch target: a tap strikes the first item on the viewer's line through the
                // finger, or the nearest within reach.
                p.Hit(SlingshotPhysicsLook.ShelvesArea(r), () => Tap(app, r, p.TapPoint.X, p.TapPoint.Y));
            }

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

        /// <summary>
        /// The scene's volumes, built and painted in one go: the table, every item on it as its body is (turned, its damage, a
        /// white flash after a hit, fading out of sight once it has fallen behind the table), and the acorn: flying from the
        /// pouch into the scene to the point it strikes, then bouncing off and dropping to the ground in front of the table.
        /// The draw list it painted.
        /// </summary>
        internal static VolumeDrawList Scene(IPainter p, SlingshotRegions r, SlingshotPhysicsSession s)
        {
            SlingshotPhysicsGame game = s.Game;
            VolumeRenderer renderer = s.Renderer;
            renderer.Begin();
            SlingshotPhysicsVolumeArt.AddTable(renderer);
            IReadOnlyList<PhysicsItem> items = game.Items;
            for (int i = 0; i < items.Count; i++)
            {
                PhysicsItem item = items[i];
                float alpha = SlingshotPhysicsLook.Shown(item.Parts, item.X, item.Y, item.Z, item.Rotation);
                if (alpha <= 0.01f)
                {
                    continue;
                }

                float flash = item.HitAt >= 0f ? Math.Max(0f, 1f - ((game.Time - item.HitAt) / SlingshotLook.FlashSeconds)) : 0f;
                int damage = item.Spec.Breakable ? item.Spec.Hits - item.Hp : 0;
                int design = SlingshotPhysicsSkins.Design(item.Kind, item.Id);
                renderer.Add(new VolumeItem(item.Kind, item.X, item.Y, item.Z, item.Rotation, item.Span, damage, item.Struck, flash, alpha, design));
            }

            AddAcorn(renderer, r, game);

            // A jar's break: its pieces, cut from the jar as drawn, where it stood in the order.
            s.Breaks.Add(renderer, game);
            VolumeDrawList list = renderer.Build();
            VolumeViewport view = SlingshotPhysicsLook.View(r);
            s.Breaks.Begin(p, view, game.Time);
            SlingshotPhysicsVolumeArt.Paint(p, list, view, s.Breaks.Anchor);
            return list;
        }

        /// <summary>
        /// The acorn of the current shot as a volume: in flight from the pouch to the strike, then spent, dropping to the ground;
        /// a miss flies on past the point it was aimed at into the scene and fades away.
        /// </summary>
        private static void AddAcorn(VolumeRenderer renderer, SlingshotRegions r, SlingshotPhysicsGame game)
        {
            if (game.Strike is not { } strike)
            {
                return;
            }

            const float Size = SlingshotPhysicsLook.AcornCells;
            float since = game.Time - strike.FiredAt;
            (float u0, float v0) = SlingshotPhysicsLook.Pouch(r);
            float depth0 = PhysicsView.Project(SlingshotPhysicsGame.PouchX, SlingshotPhysicsGame.PouchY, SlingshotPhysicsGame.PouchZ).Depth;
            if (!strike.Struck)
            {
                (float x, float y, float z, float scale) = SlingshotPhysicsLook.Flight(u0, v0, depth0, strike.X, strike.Y, strike.Z, since / SlingshotPhysicsGame.FlightSeconds);
                SlingshotPhysicsVolumeArt.AddAcorn(renderer, x, y, z, Size * scale, Tumble(since * 14f));
                return;
            }

            if (game.StruckId < 0)
            {
                // Nothing stood where it was aimed: it carries on into the scene, never bouncing off thin air.
                float flights = 1f + ((game.Time - strike.StrikeAt) / SlingshotPhysicsGame.FlightSeconds);
                (float mx, float my, float mz, float mscale, float malpha) = SlingshotPhysicsLook.FlightOn(u0, v0, depth0, strike.X, strike.Y, strike.Z, flights);
                if (malpha > 0f)
                {
                    SlingshotPhysicsVolumeArt.AddAcorn(renderer, mx, my, mz, Size * mscale, Tumble(since * 14f), malpha);
                }

                return;
            }

            (float sx, float sy, float sz, float alpha, float spin) = SlingshotPhysicsLook.Spent(strike.X, strike.Y, strike.Z, game.Time - strike.StrikeAt);
            if (alpha > 0f)
            {
                SlingshotPhysicsVolumeArt.AddAcorn(renderer, sx, sy, sz, Size * SlingshotPhysicsLook.AcornFar, Tumble(spin), alpha);
            }
        }

        /// <summary>The acorn's turn as it spins: mostly round the viewer's line, tumbling a little over.</summary>
        private static PhysicsRotation Tumble(float angle) =>
            PhysicsRotation.About(0f, 0f, 1f, -angle).After(PhysicsRotation.About(1f, 0f, 0f, 0.35f * (float)Math.Sin(angle * 0.5f)));

        /// <summary>
        /// A tap on the scene at the page point (x, y): a shot at the view-plane point under it when that is on an item, else at
        /// the nearest point on an item within <see cref="SlingshotPhysicsLook.TapReach"/>; a tap on nothing does nothing.
        /// </summary>
        private static void Tap(DesignApp app, SlingshotRegions r, float x, float y)
        {
            (float u, float v) = SlingshotPhysicsLook.View(r).View(x, y);
            SlingshotPhysicsGame game = app.SlingshotPhysics.Game;
            if (game.ItemAt(u, v) != null)
            {
                Shoot(app, u, v);
            }
            else if (Nearest(game, u, v) is (float nu, float nv))
            {
                Shoot(app, nu, nv);
            }
        }

        /// <summary>
        /// The nearest view-plane point on an item to (u, v), within <see cref="SlingshotPhysicsLook.TapReach"/> cells: the
        /// first of rings of points round it, nearest ring first, that the strike's line finds an item through (null: none).
        /// </summary>
        internal static (float U, float V)? Nearest(SlingshotPhysicsGame game, float u, float v)
        {
            const int Rings = 3, Around = 12;
            for (int ring = 1; ring <= Rings; ring++)
            {
                float reach = SlingshotPhysicsLook.TapReach * ring / Rings;
                for (int k = 0; k < Around; k++)
                {
                    double a = 2.0 * Math.PI * k / Around;
                    float su = u + (reach * (float)Math.Cos(a)), sv = v + (reach * (float)Math.Sin(a));
                    if (game.ItemAt(su, sv) != null)
                    {
                        return (su, sv);
                    }
                }
            }

            return null;
        }

        /// <summary>A shot at the view-plane point (u, v): the acorn flies into the scene and strikes the first item on its line.</summary>
        private static void Shoot(DesignApp app, float u, float v)
        {
            SlingshotPhysicsSession s = app.SlingshotPhysics;
            if (s.Game.Acorns <= 0)
            {
                app.Sound.Play(SoundCue.Refused);
                return;
            }

            if (s.FireAt(u, v))
            {
                app.Sound.Play(SoundCue.Tap);
            }
        }

        /// <summary>
        /// The page's shake now: the shot's hits weighed by the mass of what took them and its thuds by the mass behind them
        /// (<see cref="SlingshotPhysicsLook.Knock"/>; nothing is built for it).
        /// </summary>
        private static (float Dx, float Dy) Shake(SlingshotPhysicsGame game)
        {
            float amount = 0f, phase = 0f, now = game.Time;
            IReadOnlyList<PhysicsHit> hits = game.Hits;
            for (int i = 0; i < hits.Count; i++)
            {
                PhysicsHit hit = hits[i];
                PhysicsItemSpec spec = PhysicsItems.Of(hit.Kind);
                (float w, float h, float d) = PhysicsVolumes.Size(hit.Kind);
                float mass = spec.Density * w * h * d * 0.6f;
                SlingshotPhysicsLook.Knock(ref amount, ref phase, hit.At, hit.Strength, mass / 2.5f, now);
            }

            IReadOnlyList<PhysicsThud> thuds = game.Thuds;
            for (int i = 0; i < thuds.Count; i++)
            {
                PhysicsThud thud = thuds[i];
                SlingshotPhysicsLook.Knock(ref amount, ref phase, thud.At, thud.Strength, thud.Mass / 2.5f, now);
            }

            return SlingshotPhysicsLook.Tremble(amount, phase);
        }

        /// <summary>
        /// The debris of what ended in this shot, where it ended on the page: a break on the table pops in place over the item's
        /// middle; what fell lands on the ground under it in front of or beside the table with its material's end (glass
        /// shatters, tin clanks, rubber bounces, stone thuds), and what fell behind the table is hidden by it, only a small puff
        /// of dust rising over its back edge; a strike on tin rings round the can.
        /// </summary>
        private static void Debris(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game)
        {
            float cell = r.Cell;
            IReadOnlyList<PhysicsHit> hits = game.Hits;
            for (int i = 0; i < hits.Count; i++)
            {
                PhysicsHit hit = hits[i];
                float since = game.Time - hit.At;
                if (since < 0f || since > SlingshotPhysicsDebris.DebrisSeconds)
                {
                    continue;
                }

                PhysicsItemSpec spec = PhysicsItems.Of(hit.Kind);
                bool landing = SlingshotPhysicsDebris.IsLanding(spec.Break);
                if (!hit.Broke && !(spec.Material == PhysicsMaterial.Tin && hit.Cause == PhysicsBreakCause.Acorn))
                {
                    continue;
                }

                // Its velocity on the page: cells a second, y down.
                float vu = hit.Vx, vv = -((hit.Vy * PitchCos) + (hit.Vz * PitchSin));
                if (hit.Cause == PhysicsBreakCause.Fall)
                {
                    if (SlingshotPhysicsLook.BehindTable(hit.X, hit.Y, hit.Z))
                    {
                        // Out of sight behind the table: a breath of dust over its back edge.
                        (float bx, float by) = SlingshotPhysicsLook.Project(r, hit.X, 0f, PhysicsView.Back);
                        SlingshotPhysicsArt.Puff(p, bx, by, 0.35f, since, cell);
                        continue;
                    }

                    (float gx, float gy) = SlingshotPhysicsLook.Project(r, hit.X, SlingshotPhysicsLook.FloorY, hit.Z);
                    SlingshotPhysicsArt.Debris(p, hit.Kind, gx, landing ? gy : gy - (cell * 0.3f), vu, Math.Min(0f, vv), since, cell, hit.Id, shards: !SlingshotPhysicsBreaks.Cuts(hit));
                    continue;
                }

                if (SlingshotPhysicsLook.BehindTable(hit.X, hit.Y, hit.Z))
                {
                    continue;
                }

                (float x, float y) = SlingshotPhysicsLook.Project(r, hit.X, hit.Y, hit.Z);
                if (landing)
                {
                    // A struck can rings round its middle: the landing's pieces are placed from the ground under it.
                    y += PhysicsVolumes.Size(hit.Kind).Height * cell / 2f;
                }

                // A pictured jar's pieces are cut from it in the scene (SlingshotPhysicsBreaks): only its sparkles here.
                SlingshotPhysicsArt.Debris(p, hit.Kind, x, y, vu, vv, since, cell, hit.Id, shards: !SlingshotPhysicsBreaks.Cuts(hit));
            }
        }

        private static readonly float PitchCos = (float)Math.Cos(PhysicsView.Pitch), PitchSin = (float)Math.Sin(PhysicsView.Pitch);

        /// <summary>A little dust where something knocked hard without breaking (none where the table hides it).</summary>
        private static void Puffs(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game)
        {
            IReadOnlyList<PhysicsThud> thuds = game.Thuds;
            for (int i = 0; i < thuds.Count; i++)
            {
                PhysicsThud thud = thuds[i];
                float since = game.Time - thud.At;
                if (since < 0f || since > SlingshotPhysicsDebris.PuffSeconds || SlingshotPhysicsLook.BehindTable(thud.X, thud.Y, thud.Z))
                {
                    continue;
                }

                (float x, float y) = SlingshotPhysicsLook.Project(r, thud.X, thud.Y, thud.Z);
                SlingshotPhysicsArt.Puff(p, x, y, Math.Min(1f, (thud.Strength - SlingshotPhysicsGame.ThudSpeed) / 6f), since, r.Cell);
            }
        }

        /// <summary>A cream flash and a white ring where the acorn struck (the view-plane point it was aimed at, on the struck surface); none for a miss.</summary>
        private static void Pop(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game)
        {
            if (game.Strike is not { Struck: true } strike || game.StruckId < 0)
            {
                return;
            }

            float after = game.Time - strike.StrikeAt;
            if (after < 0f || after >= SlingshotPhysicsLook.PopSeconds)
            {
                return;
            }

            (float x, float y) = SlingshotPhysicsLook.ToScreen(r, strike.U, strike.V);
            float acorn = SlingshotScreen.AcornSize(r);
            float t = after / SlingshotPhysicsLook.PopSeconds;
            p.Mark("ui.minigame.acorn_pop");
            p.FillCircle(x, y, acorn * (0.6f + (1.4f * t)), C.CreamTop.WithAlpha(0.75f * (1f - t)));
            p.StrokeCircle(x, y, acorn * (0.8f + (1.8f * t)), Math.Max(1.5f, acorn * 0.14f * (1f - t)), Rgba.White.WithAlpha(0.85f * (1f - t)));
        }

        /// <summary>Three or more breaks in one shot: "Combo ×N" pops over the table where the last one broke, growing with each.</summary>
        private static void Combo(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game)
        {
            int broken = 0;
            PhysicsHit last = default;
            IReadOnlyList<PhysicsHit> hits = game.Hits;
            for (int i = 0; i < hits.Count; i++)
            {
                if (hits[i].Broke)
                {
                    broken++;
                    last = hits[i];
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
            (float lu, float lv, _) = PhysicsView.Project(last.X, Math.Max(0f, last.Y), last.Z);
            (float x, float y) = SlingshotPhysicsLook.ToScreen(r, Math.Max(1.4f, Math.Min(SlingshotPhysicsLook.TableWidth - 1.4f, lu)), Math.Min(SlingshotPhysicsLook.SkyTop - 0.6f, Math.Max(lv + 1.2f, 1.6f) + rise));
            p.PushAlpha(alpha);
            p.Text(PlaytestText.F("minigame.slingshot_physics.combo", broken), x, y, T.Reward, C.InkBrown, r.Shelves.Width * 0.8f, scale * (1f + (0.06f * Math.Min(6, broken - SlingshotPhysicsLook.ComboFrom))), TextLook.Headline);
            p.PopAlpha();
        }

        /// <summary>
        /// Twig and his slingshot on the page's bottom: the band follows the finger (held at the longest pull) with the acorn in
        /// the pouch and, once the pull is long enough to shoot, the dotted arc to the point it aims at with a ring there. A
        /// finger that goes down round the slingshot pulls it. (The acorn in flight and spent is a volume of the scene.)
        /// </summary>
        private static void Sling(IPainter p, DesignApp app, SlingshotRegions r, SlingshotPhysicsSession s, bool open)
        {
            SlingshotPhysicsGame game = s.Game;
            (float px, float py) = SlingshotLook.Pouch(r.Sling, 0f);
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
        /// The aim's dotted arc from the pulled pouch (px, py) on the page into the scene to the view-plane point (tx, ty): the
        /// acorn's arc, its dots shrinking as they go in as the acorn does, stronger with a longer pull, and a ring with a cross
        /// on the point, bolder when it is on an item.
        /// </summary>
        private static void Trajectory(IPainter p, SlingshotRegions r, SlingshotPhysicsGame game, float px, float py, float tx, float ty, float strength)
        {
            p.Mark("ui.minigame.aim");
            (float x1, float y1) = SlingshotPhysicsLook.ToScreen(r, tx, ty);
            float dot = r.Cell * 0.09f;
            float rise = Math.Max(r.Cell * 0.5f, Math.Abs(y1 - py) * 0.1f);
            int count = SlingshotPhysicsLook.AimDots;
            for (int i = 1; i < count; i++)
            {
                float t = i / (float)count;
                float x = px + ((x1 - px) * t), y = py + ((y1 - py) * t) - (rise * 4f * t * (1f - t));
                float size = dot * (1f - ((1f - SlingshotPhysicsLook.AcornFar) * t));
                p.FillCircle(x, y, size * 1.35f, C.InkBrown.WithAlpha(0.35f * (0.5f + (0.5f * strength))));
                p.FillCircle(x, y, size, C.CreamTop.WithAlpha(0.95f));
            }

            bool on = game.ItemAt(tx, ty) != null;
            float ring = dot * (on ? 2.9f : 2.6f), width = Math.Max(1.5f, dot * (on ? 0.6f : 0.35f));
            p.StrokeCircle(x1, y1, ring, width, C.CreamTop.WithAlpha(on ? 1f : 0.7f));
            p.StrokeCircle(x1, y1, ring + width, Math.Max(1f, dot * (on ? 0.3f : 0.2f)), C.InkBrown.WithAlpha(on ? 0.7f : 0.3f));
            float cross = Math.Max(1f, dot * (on ? 0.36f : 0.25f));
            p.Line(x1 - (ring * 0.45f), y1, x1 + (ring * 0.45f), y1, cross, C.InkBrown.WithAlpha(on ? 0.75f : 0.35f));
            p.Line(x1, y1 - (ring * 0.45f), x1, y1 + (ring * 0.45f), cross, C.InkBrown.WithAlpha(on ? 0.75f : 0.35f));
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
