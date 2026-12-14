using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Variants;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The playtest's state of Twig's Slingshot (the owner's prototype of 2026-12-13): the game, the shot being played back
    /// and when it was fired. In memory only: the prototype starts over with the app.
    /// </summary>
    public sealed class SlingshotSession
    {
        public SlingshotGame Game { get; private set; } = new SlingshotGame();

        public SlingshotShot? Shot { get; private set; }

        public float ShotAt { get; private set; }

        /// <summary>The steps of the shot whose sound has played.</summary>
        public int Sounded { get; set; }

        public bool Busy(float now) => Shot != null && now - ShotAt < SlingshotLook.Duration(Shot);

        public void Fire(SlingshotShot shot, float now)
        {
            Shot = shot;
            ShotAt = now;
            Sounded = 0;
        }

        public void Restart()
        {
            Game = new SlingshotGame();
            Shot = null;
        }

        public void Next()
        {
            Game.NextStage();
            Shot = null;
        }
    }

    /// <summary>
    /// Twig's Slingshot's page (<see cref="SlingshotLook"/>; the owner's prototype of 2026-12-13, "precomputed falls"): a tap
    /// on a jar, a pot or a crate pulls the band and fires an acorn along an arc; the hit item cracks or breaks, the items over
    /// a broken one fall (speeding up), glass breaks when it lands, clay cracks, crates hold, and what breaks lets the items
    /// over it fall again. An empty pair of shelves shows its reward on the popup card and the next shelf. The rewards are
    /// shown, not credited (a prototype), and "+10 acorns" stands in for the wins that will give them.
    /// </summary>
    public static class SlingshotScreen
    {
        public static void Draw(IPainter p, DesignApp app, float since)
        {
            SlingshotSession s = app.Slingshot;
            SlingshotGame game = s.Game;
            float now = app.Now;
            bool busy = s.Busy(now);
            p.Mark("ui.minigame.slingshot");
            Box screen = new Box(0f, 0f, p.Width, p.Height);
            p.FillRoundGradient(screen, 0f, C.RayLight.Mix(C.CreamTop, 0.5f), C.WoodLight.Mix(C.CreamFace, 0.45f));
            p.Hit(screen, () => { });
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            SlingshotRegions r = SlingshotLook.Page(safe, p.U(1f));

            Header(p, app, r, "minigame.slingshot.title");
            Bar(p, r, game.Stage, game.StageCleared, SlingshotGame.Stages.Count);
            Shelves(p, app, r, s, now, busy);
            Sling(p, r, s, now, busy);
            Acorns(p, r, game.Acorns);
            Reward(p, r, game.Current);
            Kit.SecondaryButton(p, r.Test, PlaytestText.F("minigame.slingshot.test", SlingshotGame.TestAcorns), () => game.AddAcorns(SlingshotGame.TestAcorns));
            p.Text(PlaytestText.T(game.Acorns > 0 ? "minigame.slingshot.hint" : "minigame.slingshot.empty"), r.Hint.CenterX, r.Hint.CenterY, T.Caption, C.InkBrown, r.Hint.Width * 0.92f);
            Sounds(p, app, s, now);

            if (game.StageCleared && !busy)
            {
                Cleared(p, app, s);
            }
        }

        /// <summary>The page's header: back, the title (<paramref name="titleKey"/>) on the wooden sign or the owner's <paramref name="logo"/> picture when the build carries it, the time left to Friday's end.</summary>
        internal static void Header(IPainter p, DesignApp app, SlingshotRegions r, string titleKey, string? logo = null)
        {
            Kit.RoundButton(p, r.Back.CenterX, r.Back.CenterY, r.Back.Width, "ui.back", app.CardClose);
            if (logo != null && p.HasSprite(logo))
            {
                // The owner's logo in the title's place (Slingshot+), fitted between the back button, the timer and the bar.
                p.Mark("ui.minigame.logo");
                p.Sprite(logo, SlingshotScenePictures.LogoBox(r, p.U(1f)));
            }
            else
            {
                Kit.WoodSign(p, r.Title, PlaytestText.T(titleKey), T.Title, SignDecor.Ivy);
            }

            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(UntilFriday(app.LocalNow)), prefix: false);
        }

        /// <summary>The mini-game runs Tuesday to Friday (the owner, 2026-12-13): the time to Friday's end, or a full week's run when it is the weekend.</summary>
        private static TimeSpan UntilFriday(DateTime local)
        {
            int days = ((int)DayOfWeek.Friday - (int)local.DayOfWeek + 7) % 7;
            DateTime end = local.Date.AddDays(days + 1);
            return end - local;
        }

        /// <summary>The shelf bar: a groove filling green with the shelves done, "Shelf n / N" on it ("Table n / N" on the physics page's one table).</summary>
        internal static void Bar(IPainter p, SlingshotRegions r, int stage, bool cleared, int count, bool table = false)
        {
            p.Mark("ui.minigame.bar");
            p.Picture("ui.groove", r.Bar, UiRaster.Groove);
            int done = stage + (cleared ? 1 : 0);
            float share = done / (float)count;
            if (share > 0f)
            {
                Box fill = new Box(r.Bar.Left, r.Bar.Top, r.Bar.Left + Math.Max(r.Bar.Height, r.Bar.Width * share), r.Bar.Bottom);
                p.Picture("ui.minigame.bar.fill", fill, (w, h) => UiRaster.ButtonFace(w, h, GardenLook.Green, .5f, true));
            }

            p.Text(PlaytestText.F(table ? "minigame.slingshot_physics.table" : "minigame.slingshot.shelf", Math.Min(stage + 1, count), count),
                r.Bar.CenterX, r.Bar.CenterY, T.Count, C.CreamTop, r.Bar.Width, r.Bar.Height * 0.62f / p.U(T.Count.Size), NavigationSkin.TitleLetters);
        }

        private static void Shelves(IPainter p, DesignApp app, SlingshotRegions r, SlingshotSession s, float now, bool busy)
        {
            Planks(p, r);
            SlingshotGame game = s.Game;
            SlingshotShot? shot = busy ? s.Shot : null;
            bool open = !busy && !game.StageCleared;
            for (int shelf = 0; shelf < SlingshotGame.Shelves; shelf++)
            {
                for (int column = 0; column < SlingshotGame.Columns; column++)
                {
                    if (shot != null && shot.Shelf == shelf && shot.Column == column)
                    {
                        (List<ShelfItemPose> items, List<ShelfBreak> breaks) = SlingshotLook.Pose(shot, now - s.ShotAt);
                        foreach (ShelfItemPose item in items)
                        {
                            if (item.Shown)
                            {
                                Item(p, item.Kind, item.Hp, SlingshotLook.Item(SlingshotLook.Cell(r, shelf, column, item.Level)), item.Flash);
                            }
                        }

                        foreach (ShelfBreak b in breaks)
                        {
                            Shards(p, b, SlingshotLook.Cell(r, shelf, column, b.Level), r.Cell);
                        }

                        continue;
                    }

                    IReadOnlyList<ShelfItem> stack = game.Column(shelf, column);
                    for (int level = 0; level < stack.Count; level++)
                    {
                        ShelfItem item = stack[level];
                        Box box = SlingshotLook.Item(SlingshotLook.Cell(r, shelf, column, level));
                        Item(p, item.Kind, item.Hp, box, 0f);
                        if (open)
                        {
                            int sh = shelf, c = column, l = level;
                            p.Hit(SlingshotLook.Cell(r, shelf, column, level), () => Fire(app, sh, c, l));
                        }
                    }
                }
            }
        }

        /// <summary>The two shelf planks on their brackets, lit from above.</summary>
        internal static void Planks(IPainter p, SlingshotRegions r)
        {
            p.Mark("ui.minigame.shelf");
            foreach (Box plank in r.Planks)
            {
                // The shelf's brackets under its ends, then the plank lit from above.
                float bw = r.Cell * 0.16f;
                p.FillRound(new Box(plank.Left + (r.Cell * 0.3f), plank.Bottom - 1f, plank.Left + (r.Cell * 0.3f) + bw, plank.Bottom + (r.Cell * 0.42f)), bw * 0.3f, C.WoodDark);
                p.FillRound(new Box(plank.Right - (r.Cell * 0.3f) - bw, plank.Bottom - 1f, plank.Right - (r.Cell * 0.3f), plank.Bottom + (r.Cell * 0.42f)), bw * 0.3f, C.WoodDark);
                p.FillRound(plank.Offset(0f, plank.Height * 0.35f), plank.Height * 0.3f, C.GardenShadow.WithAlpha(0.25f));
                p.FillRoundGradient(plank, plank.Height * 0.3f, C.WoodLight, C.WoodMid);
                p.Line(plank.Left + (plank.Height * 0.3f), plank.Bottom - 1.5f, plank.Right - (plank.Height * 0.3f), plank.Bottom - 1.5f, Math.Max(1.5f, plank.Height * 0.12f), C.WoodEdge);
            }
        }

        private static void Fire(DesignApp app, int shelf, int column, int level)
        {
            SlingshotSession s = app.Slingshot;
            if (s.Game.Acorns <= 0)
            {
                app.Sound.Play(SoundCue.Refused);
                return;
            }

            SlingshotShot? shot = s.Game.Shoot(shelf, column, level);
            if (shot != null)
            {
                s.Fire(shot, app.Now);
                app.Sound.Play(SoundCue.Tap);
            }
        }

        /// <summary>The hit's and each landing's sound as its moment passes, and the shelf's tune when it empties.</summary>
        private static void Sounds(IPainter p, DesignApp app, SlingshotSession s, float now)
        {
            if (s.Shot == null)
            {
                return;
            }

            float[] times = SlingshotLook.StepTimes(s.Shot);
            while (s.Sounded < times.Length && now - s.ShotAt >= times[s.Sounded])
            {
                bool breaks = false;
                foreach (ShelfDamage d in s.Shot.Steps[s.Sounded].Damage)
                {
                    breaks |= d.HpAfter == 0;
                }

                app.Sound.Play(breaks ? SoundCue.Clear : SoundCue.Refused);
                s.Sounded++;
                if (s.Sounded == times.Length && s.Shot.Cleared)
                {
                    app.Sound.Play(SoundCue.PodDone);
                }
            }
        }

        /// <summary>
        /// One item in its box: a glass jar (the board's glass, a lid and a shine), a clay pot (terracotta, a rim) or a wooden
        /// crate (planks and a brace); a pot or a crate shows its hits left on a cream dot and cracks as it takes them; a hit
        /// flashes it white.
        /// </summary>
        public static void Item(IPainter p, ShelfItemKind kind, int hp, Box box, float flash)
        {
            float w = box.Width, h = box.Height;
            p.FillRound(new Box(box.Left + (w * 0.08f), box.Bottom - (h * 0.06f), box.Right - (w * 0.08f), box.Bottom + (h * 0.03f)), h * 0.05f, C.GardenShadow.WithAlpha(0.25f));
            switch (kind)
            {
                case ShelfItemKind.Glass:
                {
                    p.Mark("ui.minigame.glass");
                    Box body = new Box(box.Left + (w * 0.1f), box.Top + (h * 0.14f), box.Right - (w * 0.1f), box.Bottom);
                    p.FillRoundGradient(body, w * 0.2f, C.FxGlass.WithAlpha(0.75f), C.WaterTop.WithAlpha(0.85f));
                    p.StrokeRound(body, w * 0.2f, Math.Max(1.5f, w * 0.035f), C.WaterTop.Darken(0.25f));
                    p.FillRound(new Box(body.Left + (w * 0.14f), body.Top + (h * 0.12f), body.Left + (w * 0.26f), body.Bottom - (h * 0.16f)), w * 0.06f, Rgba.White.WithAlpha(0.55f));
                    p.FillRound(new Box(box.Left + (w * 0.18f), box.Top + (h * 0.02f), box.Right - (w * 0.18f), box.Top + (h * 0.2f)), h * 0.06f, C.WoodMid);
                    break;
                }

                case ShelfItemKind.Clay:
                {
                    p.Mark("ui.minigame.clay");
                    Rgba clay = C.ButtonOrange.Mix(C.BadgeHard, 0.45f).Mix(C.WoodMid, 0.2f);
                    p.ShapeOf("ui.minigame.clay", SlingshotLook.PotSdf, box, clay.Darken(0.3f));
                    p.ShapeOf("ui.minigame.clay/face", (x, y) => SlingshotLook.PotSdf(x, y) + 0.07f, box, clay);
                    p.FillRound(new Box(box.Left + (w * 0.12f), box.Top + (h * 0.3f), box.Left + (w * 0.24f), box.Bottom - (h * 0.2f)), w * 0.05f, Rgba.White.WithAlpha(0.2f));
                    if (hp < SlingshotGame.HitsOf(kind))
                    {
                        Crack(p, box, C.WoodDark);
                    }

                    break;
                }

                default:
                {
                    p.Mark("ui.minigame.crate");
                    Box crate = new Box(box.Left + (w * 0.04f), box.Top + (h * 0.08f), box.Right - (w * 0.04f), box.Bottom);
                    p.FillRoundGradient(crate, w * 0.06f, C.WoodMid, C.WoodMid.Mix(C.WoodEdge, 0.45f));
                    p.StrokeRound(crate, w * 0.06f, Math.Max(1.5f, w * 0.05f), C.WoodDark);
                    float third = crate.Height / 3f;
                    for (int i = 1; i < 3; i++)
                    {
                        p.Line(crate.Left + (w * 0.05f), crate.Top + (third * i), crate.Right - (w * 0.05f), crate.Top + (third * i), Math.Max(1f, w * 0.025f), C.WoodLine);
                    }

                    p.Line(crate.Left + (w * 0.1f), crate.Bottom - (h * 0.06f), crate.Right - (w * 0.1f), crate.Top + (h * 0.06f), Math.Max(1.5f, w * 0.06f), C.WoodEdge);
                    if (hp < SlingshotGame.HitsOf(kind))
                    {
                        Crack(p, crate, C.WoodDark);
                    }

                    if (hp < SlingshotGame.HitsOf(kind) - 1)
                    {
                        Crack(p, crate.Inset(w * 0.12f, 0f).Offset(w * 0.12f, h * 0.15f), C.WoodDark);
                    }

                    break;
                }
            }

            if (kind != ShelfItemKind.Glass)
            {
                // Hits left on a cream dot at the top right.
                float d = w * 0.36f;
                Box dot = Box.FromCenter(box.Right - (d * 0.3f), box.Top + (d * 0.4f), d, d);
                p.FillCircle(dot.CenterX, dot.CenterY, d / 2f, C.CreamTop);
                p.StrokeCircle(dot.CenterX, dot.CenterY, d / 2f, Math.Max(1.5f, d * 0.08f), C.InkBrown);
                p.Text(hp.ToString(System.Globalization.CultureInfo.InvariantCulture), dot.CenterX, dot.CenterY, T.Count, C.InkBrown, d, d * 0.7f / p.U(T.Count.Size), TextLook.Plain(C.InkBrown));
            }

            if (flash > 0f)
            {
                p.FillRound(box, w * 0.15f, Rgba.White.WithAlpha(0.6f * flash));
            }
        }

        private static void Crack(IPainter p, Box box, Rgba color)
        {
            float w = box.Width, h = box.Height, t = Math.Max(1.5f, w * 0.035f);
            float x0 = box.Left + (w * 0.55f), y0 = box.Top + (h * 0.22f);
            p.Line(x0, y0, x0 - (w * 0.12f), y0 + (h * 0.18f), t, color);
            p.Line(x0 - (w * 0.12f), y0 + (h * 0.18f), x0 + (w * 0.04f), y0 + (h * 0.34f), t, color);
            p.Line(x0 + (w * 0.04f), y0 + (h * 0.34f), x0 - (w * 0.06f), y0 + (h * 0.5f), t, color);
            p.Line(x0 - (w * 0.12f), y0 + (h * 0.18f), x0 - (w * 0.26f), y0 + (h * 0.26f), t * 0.8f, color);
        }

        /// <summary>A break: the item's shards flung up and out and falling, fading, and a puff of dust.</summary>
        internal static void Shards(IPainter p, ShelfBreak b, Box cell, float size)
        {
            if (b.Since > SlingshotLook.ShardSeconds)
            {
                return;
            }

            p.Mark("ui.minigame.shards");
            float fade = 1f - (b.Since / SlingshotLook.ShardSeconds);
            Rgba color = b.Kind switch
            {
                ShelfItemKind.Glass => C.FxGlass,
                ShelfItemKind.Clay => C.ButtonOrange.Mix(C.WoodMid, 0.35f),
                _ => C.WoodMid,
            };
            p.FillCircle(cell.CenterX, cell.Bottom - (size * 0.3f), size * (0.3f + (0.5f * b.Since / SlingshotLook.ShardSeconds)), C.CreamTop.WithAlpha(0.45f * fade));
            p.PushAlpha(fade);
            foreach ((float dx, float dy, float piece, float turn) in SlingshotLook.Shards(b.Id, b.Since))
            {
                float x = cell.CenterX + (dx * size), y = cell.CenterY + (dy * size), half = piece * size / 2f;
                p.PushRotate(turn, x, y);
                p.FillRound(Box.FromCenter(x, y, half * 2f, half * 1.3f), half * 0.3f, color);
                p.PopTransform();
            }

            p.PopAlpha();
        }

        /// <summary>Twig beside his slingshot: the band pulled back before a shot, the acorn flying along its arc to the item.</summary>
        private static void Sling(IPainter p, SlingshotRegions r, SlingshotSession s, float now, bool busy)
        {
            float since = busy && s.Shot != null ? now - s.ShotAt : 99f;
            float pull = since < SlingshotLook.PullSeconds ? since / SlingshotLook.PullSeconds : since < SlingshotLook.HitAt ? 0f : 0f;
            (float px, float py) = SlingshotLook.Pouch(r.Sling, pull);
            SlingFrame(p, r, px, py);
            float acorn = AcornSize(r);
            bool flying = busy && since >= SlingshotLook.PullSeconds && since < SlingshotLook.HitAt && s.Shot != null;
            if (flying && s.Shot != null)
            {
                float t = (since - SlingshotLook.PullSeconds) / SlingshotLook.FlightSeconds;
                ShelfItem target = default;
                foreach (ShelfItem item in s.Shot.Before)
                {
                    if (item.Id == s.Shot.TargetId) target = item;
                }

                Box cell = SlingshotLook.Cell(r, s.Shot.Shelf, s.Shot.Column, target.Level);
                (float ax, float ay) = SlingshotLook.Arc(px, py, cell.CenterX, cell.CenterY, t);
                float scale = 1f - (0.35f * t);
                p.PushRotate(t * 540f, ax, ay);
                Acorn(p, Box.FromCenter(ax, ay, acorn * scale, acorn * scale));
                p.PopTransform();
            }
            else if (s.Game.Acorns > 0 && !s.Game.StageCleared)
            {
                Acorn(p, Box.FromCenter(px, py, acorn, acorn));
            }

            PouchLeather(p, r, px, py);
        }

        /// <summary>The acorn's size on the page.</summary>
        internal static float AcornSize(SlingshotRegions r) => r.Cell * 0.42f;

        private static Rgba Band => C.BadgeHard.Darken(0.15f);

        /// <summary>Twig, the slingshot's Y fork and its band running from the two tips to the pouch at (px, py).</summary>
        internal static void SlingFrame(IPainter p, SlingshotRegions r, float px, float py)
        {
            p.Mark("ui.minigame.twig");
            Visuals.Hero(p, r.Hero, Family.Twig);
            p.Mark("ui.minigame.sling");
            Box sling = r.Sling;
            (float lx, float rx, float tipY, _, _) = SlingshotLook.Fork(sling);
            float wood = sling.Width * 0.16f;
            float forkY = sling.Top + (sling.Height * 0.55f);
            p.Line(sling.CenterX, sling.Bottom, sling.CenterX, forkY, wood * 1.2f, C.WoodDark);
            p.Line(sling.CenterX, forkY, lx, tipY, wood, C.WoodDark);
            p.Line(sling.CenterX, forkY, rx, tipY, wood, C.WoodDark);
            p.Line(sling.CenterX - (wood * 0.2f), sling.Bottom, sling.CenterX - (wood * 0.2f), forkY, wood * 0.35f, C.WoodMid);
            p.Line(lx, tipY, px, py, wood * 0.35f, Band);
            p.Line(rx, tipY, px, py, wood * 0.35f, Band);
        }

        /// <summary>The pouch's leather at (px, py), over the acorn it holds.</summary>
        internal static void PouchLeather(IPainter p, SlingshotRegions r, float px, float py)
        {
            float acorn = AcornSize(r);
            p.FillRound(Box.FromCenter(px, py + (acorn * 0.1f), acorn * 0.9f, acorn * 0.4f), acorn * 0.15f, Band.Darken(0.2f));
        }

        internal static void Acorn(IPainter p, Box box)
        {
            string name = PainterBase.IconPrefix + "field-acorn";
            if (p.HasSprite(name))
            {
                p.Sprite(name, box);
                return;
            }

            p.FillCircle(box.CenterX, box.CenterY + (box.Height * 0.1f), box.Width * 0.38f, C.WoodMid);
            p.FillRound(new Box(box.Left + (box.Width * 0.1f), box.Top, box.Right - (box.Width * 0.1f), box.Top + (box.Height * 0.35f)), box.Height * 0.15f, C.WoodDark);
        }

        /// <summary>The acorns left, on a raised cream slab: the acorn and "× n".</summary>
        internal static void Acorns(IPainter p, SlingshotRegions r, int acorns)
        {
            p.Mark("ui.minigame.acorns");
            Kit.RaisedRow(p, r.Acorns, r.Acorns.Height / 2f);
            float icon = r.Acorns.Height * 0.72f;
            Acorn(p, Box.FromCenter(r.Acorns.Left + (r.Acorns.Height * 0.55f), r.Acorns.CenterY, icon, icon));
            Box text = new Box(r.Acorns.Left + r.Acorns.Height, r.Acorns.Top, r.Acorns.Right - (r.Acorns.Height * 0.2f), r.Acorns.Bottom);
            p.Text(PlaytestText.F("minigame.count", acorns), text.CenterX, text.CenterY, T.Count, C.InkBrown, text.Width, r.Acorns.Height * 0.5f / p.U(T.Count.Size), TextLook.Plain(C.InkBrown));
        }

        /// <summary>The shelf's reward on a raised cream slab: its icon over its amount, "shelf reward" (or "table reward") under.</summary>
        internal static void Reward(IPainter p, SlingshotRegions r, SlingshotStage stage, bool table = false)
        {
            p.Mark("ui.minigame.reward");
            Kit.RaisedRow(p, r.Reward, r.Reward.Width * 0.18f);
            float icon = Math.Min(r.Reward.Width * 0.5f, r.Reward.Height * 0.45f);
            Box iconBox = Box.FromCenter(r.Reward.CenterX, r.Reward.Top + (r.Reward.Height * 0.32f), icon, icon);
            RewardIcon(p, stage, iconBox);
            // The amount fits the chip: its height's size, smaller for a long one ("300 + boosters" on the last shelf).
            string amount = RewardText(stage);
            float scale = r.Reward.Height * 0.17f / p.U(T.Count.Size);
            float wide = p.MeasureText(amount, T.Count, scale);
            if (wide > r.Reward.Width * 0.86f)
            {
                scale *= r.Reward.Width * 0.86f / wide;
            }

            p.Text(amount, r.Reward.CenterX, r.Reward.Top + (r.Reward.Height * 0.66f), T.Count, C.InkBrown, r.Reward.Width * 0.9f,
                scale, TextLook.Plain(C.InkBrown));
            p.Text(PlaytestText.T(table ? "minigame.slingshot_physics.reward" : "minigame.slingshot.reward"), r.Reward.CenterX, r.Reward.Top + (r.Reward.Height * 0.85f), T.Caption, C.InkBrownSoft, r.Reward.Width * 0.92f,
                r.Reward.Height * 0.12f / p.U(T.Caption.Size));
        }

        private static void RewardIcon(IPainter p, SlingshotStage stage, Box box)
        {
            switch (stage.Reward)
            {
                case SlingshotRewardKind.Booster:
                    Kit.BoosterIcon(p, stage.Booster ?? "shuffle", box);
                    break;
                case SlingshotRewardKind.Chest:
                    if (!Kit.OwnerPicture(p, PainterBase.AlbumPrefix + Bloomlings.Client.Meta.Album.AlbumCatalog.ChestPicture, box))
                    {
                        Kit.Petal(p, box);
                    }

                    break;
                default:
                    Kit.Petal(p, box);
                    break;
            }
        }

        private static string RewardText(SlingshotStage stage) => stage.Reward switch
        {
            SlingshotRewardKind.Coins => PlaytestText.F(SlingshotLook.RewardKey(stage), stage.Amount),
            SlingshotRewardKind.Booster => PlaytestText.F(SlingshotLook.RewardKey(stage), stage.Amount),
            SlingshotRewardKind.CoinRush => PlaytestText.F(SlingshotLook.RewardKey(stage), stage.Amount),
            _ => PlaytestText.F(SlingshotLook.RewardKey(stage), stage.Amount),
        };

        /// <summary>The shelves are empty: the popup card with the shelf's reward and the next shelf (or, after the last, the chest and a new round).</summary>
        private static void Cleared(IPainter p, DesignApp app, SlingshotSession s)
        {
            SlingshotGame game = s.Game;
            bool last = game.Stage + 1 >= SlingshotGame.Stages.Count;
            ClearedCard(p, game.Current, last, () =>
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

        /// <summary>The popup card of a cleared shelf: its reward (shown, not credited) and Next shelf, or after the last one Play again.</summary>
        internal static void ClearedCard(IPainter p, SlingshotStage stage, bool last, Action next, bool table = false)
        {
            string title = table
                ? PlaytestText.T(last ? "minigame.slingshot_physics.all_done" : "minigame.slingshot_physics.cleared")
                : PlaytestText.T(last ? "minigame.slingshot.all_done" : "minigame.slingshot.cleared");
            string button = table
                ? PlaytestText.T(last ? "minigame.slingshot.again" : "minigame.slingshot_physics.next")
                : PlaytestText.T(last ? "minigame.slingshot.again" : "minigame.slingshot.next");
            CardRegions card = Kit.Card(p, 560f, title, null);
            Box body = card.Body;
            float icon = p.U(190f);
            Box iconBox = Box.FromCenter(body.CenterX, body.Top + p.U(40f) + (icon / 2f), icon, icon);
            RewardIcon(p, stage, iconBox);
            p.Text(RewardText(stage), body.CenterX, iconBox.Bottom + p.U(50f), T.Reward, C.InkBrown, body.Width * 0.9f, 0.8f, TextLook.Plain(C.InkBrown));
            p.Text(PlaytestText.T("minigame.prototype_note"), body.CenterX, iconBox.Bottom + p.U(120f), T.Caption, C.InkBrownSoft, body.Width * 0.9f);
            Box buttonBox = ScreenLayout.CardButton(body, body.Bottom - p.U(30f) - p.U(DesignTokens.Size.CardPrimaryHeight), true, p.U(1f));
            Kit.PrimaryButton(p, buttonBox, button, next);
            Kit.EndCard(p);
        }
    }
}
