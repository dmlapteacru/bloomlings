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
    /// Droplet Drop's game in the app's memory (<see cref="DropletDropGame"/>) with what its page needs beside it: the bar's
    /// checkpoints, when each drop was let fall on the page's clock (its fall plays from there, its points show once it sank),
    /// and the milestones whose cards were closed.
    /// </summary>
    public sealed class DropletDropSession
    {
        private readonly List<float> _runAt = new List<float>();

        public DropletDropGame Game { get; private set; } = new DropletDropGame();

        /// <summary>The bar's checkpoints: one a milestone, each its own reward, the chest at the end.</summary>
        public SlingshotPhysicsCheckpoints Checkpoints { get; } = new SlingshotPhysicsCheckpoints(DropletBoard.Rewards);

        /// <summary>The milestones whose cards were closed; when the bar's window last moved; when a tap found no drop (−1 never).</summary>
        public int Acknowledged { get; private set; }

        public float StageAt { get; private set; }

        public float EmptyAt { get; set; } = -1f;

        /// <summary>When drop <paramref name="n"/> was let fall, and when it sank into its pot.</summary>
        public float RunAt(int n) => n < _runAt.Count ? _runAt[n] : float.MaxValue;

        public float LandedAt(int n) => RunAt(n) + DropletDropLook.FallTotal;

        /// <summary>Stamps the game's new drops with the page's clock <paramref name="now"/>.</summary>
        public void Sync(float now)
        {
            while (_runAt.Count < Game.Runs.Count)
            {
                _runAt.Add(now);
            }
        }

        /// <summary>The points of the drops that sank by <paramref name="now"/>.</summary>
        public int ShownPoints(float now)
        {
            int points = 0;
            for (int i = 0; i < Game.Runs.Count; i++)
            {
                points += LandedAt(i) <= now ? Game.Runs[i].Points : 0;
            }

            return points;
        }

        /// <summary>The milestones the shown points reach.</summary>
        public int ShownStage(float now)
        {
            int points = ShownPoints(now), n = 0;
            while (n < DropletBoard.Milestones.Count && points >= DropletBoard.Milestones[n])
            {
                n++;
            }

            return n;
        }

        /// <summary>When milestone <paramref name="k"/> was reached: the moment the drop that brought its points sank (MaxValue before).</summary>
        public float ReachedAt(int k)
        {
            if (k < 0 || k >= DropletBoard.Milestones.Count)
            {
                return float.MaxValue;
            }

            int points = 0;
            for (int i = 0; i < Game.Runs.Count; i++)
            {
                points += Game.Runs[i].Points;
                if (points >= DropletBoard.Milestones[k])
                {
                    return LandedAt(i);
                }
            }

            return float.MaxValue;
        }

        /// <summary>Whether a milestone's card is due: reached, its drop sunk a moment ago, its card not yet closed.</summary>
        public bool CardDue(float now) => Acknowledged < ShownStage(now) && now - ReachedAt(Acknowledged) >= DropletDropLook.ReachedDelay;

        /// <summary>Closes the milestone's card: the bar moves on to the next.</summary>
        public void Continue(float now)
        {
            Acknowledged++;
            StageAt = now;
        }

        /// <summary>Starts over (after the last milestone).</summary>
        public void Restart(float now)
        {
            Game = new DropletDropGame();
            _runAt.Clear();
            Acknowledged = 0;
            StageAt = now;
            EmptyAt = -1f;
        }
    }

    /// <summary>
    /// Droplet Drop's page (the owner's mockup and pictures of 2026-12-16; plan §1.6): the owner's greenhouse behind it, the
    /// header (the blue info button opening the explainer, the owner's logo, the red round close), the checkpoints' bar with
    /// each milestone's reward and the chest, the time left and the points to the next milestone, the owner's branch with a
    /// drop over each of six lanes, seven rows of leaves, the pots of 5, 10, 20, 50, 20 and 10 on the plank, and the drops'
    /// card. A tap on a lane lets its drop fall for one drop: onto the first leaf, hopping from leaf to leaf (each struck leaf
    /// wiggles), over the pots' rim into a pot, which pulses with its "+N". A milestone reached, its card shows the reward.
    /// Rewards are shown, not credited.
    /// </summary>
    public static class DropletDropScreen
    {
        /// <summary>The owner's pictures by the painter's names (the Decor folder).</summary>
        public static readonly string Background = PainterBase.DecorPrefix + OwnerPictures.DropletBackgroundFile;

        public static readonly string Logo = PainterBase.DecorPrefix + OwnerPictures.DropletLogo;

        public static readonly string Branch = PainterBase.DecorPrefix + OwnerPictures.DropletBranch;

        public static readonly string Drop = PainterBase.DecorPrefix + OwnerPictures.DropletDrop;

        public static readonly string Leaf = PainterBase.DecorPrefix + OwnerPictures.DropletLeaf;

        public static readonly string Pot = PainterBase.DecorPrefix + OwnerPictures.DropletPot;

        public static readonly string Plank = PainterBase.DecorPrefix + OwnerPictures.DropletPlank;

        /// <summary>The pot with the most points (the 50), gilded.</summary>
        public static int BestPot
        {
            get
            {
                int best = 0;
                for (int i = 1; i < DropletBoard.PotPoints.Count; i++)
                {
                    best = DropletBoard.PotPoints[i] > DropletBoard.PotPoints[best] ? i : best;
                }

                return best;
            }
        }

        /// <summary>The page's regions on this painter.</summary>
        public static DropletDropRegions Regions(IPainter p) => DropletDropLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));

        public static void Draw(IPainter p, DesignApp app, float since)
        {
            DropletDropSession s = app.Droplet;
            DropletDropGame game = s.Game;
            s.Sync(app.Now);
            float now = app.Now;
            p.Mark("ui.minigame.droplet");
            Box screen = new Box(0f, 0f, p.Width, p.Height);
            p.Hit(screen, () => { });
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            DropletDropRegions r = Regions(p);

            Backdrop(p, screen);
            Header(p, app, r);
            Progress(p, r, s, now);
            OfferCards.Timer(p, r.Timer, OfferCatalog.TimeLeft(SlingshotScreen.UntilFriday(app.LocalNow)), prefix: false);
            Points(p, r, s, now);
            DrawBranch(p, r, s, now);
            Leaves(p, r, s, now);
            Falling(p, r, s, now);
            Pots(p, r, s, now);
            bool open = !game.Finished && !s.CardDue(now) && s.Acknowledged >= s.ShownStage(now);
            for (int lane = 0; lane < DropletBoard.Lanes; lane++)
            {
                int start = lane;
                if (open)
                {
                    p.Hit(r.StartHits[lane], () => Tap(app, start));
                }
            }

            DropsCard(p, app, r, s, now);
            if (game.Drops <= 0 && !game.Finished)
            {
                // On the plank's free part under the pots, as a sign on the shelf.
                float cy = r.Plank.Top + (r.Plank.Height * 0.66f);
                Box line = new Box(r.Plank.Left + (r.Plank.Height * 0.8f), cy - p.U(26f), r.Plank.Right - (r.Plank.Height * 0.8f), cy + p.U(26f));
                p.Mark("font.shop");
                p.Text(PlaytestText.T("minigame.droplet.empty"), line.CenterX, line.CenterY, NavigationSkin.Balance, C.TextOnColor, line.Width * 0.94f, Math.Min(p.U(40f), r.Plank.Height * 0.5f) / p.U(NavigationSkin.Balance.Size), NavigationSkin.TitleLetters);
            }

            if (s.CardDue(now))
            {
                bool last = s.Acknowledged + 1 >= DropletBoard.Milestones.Count;
                ReachedCard(p, DropletBoard.Rewards[s.Acknowledged], last, () =>
                {
                    if (last)
                    {
                        s.Restart(app.Now);
                    }
                    else
                    {
                        s.Continue(app.Now);
                    }
                });
            }
        }

        /// <summary>The owner's greenhouse behind the page, covering it (the drawn sky and lawn while it is missing).</summary>
        private static void Backdrop(IPainter p, Box screen)
        {
            p.Mark("ui.minigame.droplet.ground");
            if (p.SpriteSize(Background) is (int Width, int Height) size && size.Width > 0 && size.Height > 0)
            {
                float scale = Math.Max(screen.Width / size.Width, screen.Height / size.Height);
                p.Sprite(Background, Box.FromCenter(screen.CenterX, screen.CenterY, size.Width * scale, size.Height * scale));
                return;
            }

            p.FillRoundGradient(new Box(0f, 0f, screen.Width, screen.Height * 0.4f), 0f, C.BackdropSkyTop, C.BackdropSkyBottom);
            p.FillRoundGradient(new Box(0f, screen.Height * 0.4f, screen.Width, screen.Height), 0f, C.BackdropHillFar, C.BackdropHillFar.Darken(0.15f));
        }

        /// <summary>The header: the blue info button (the explainer), the owner's logo, the red round close.</summary>
        private static void Header(IPainter p, DesignApp app, DropletDropRegions r)
        {
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, app.DrawingCovered ? (Action?)null : () => app.OpenExplainer(pp => Guide(pp, app)));
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", app.CardClose);
            DrawLogo(p, r.Logo);
        }

        private static void DrawLogo(IPainter p, Box box)
        {
            if (p.SpriteSize(Logo) is (int Width, int Height) size)
            {
                p.Mark("ui.minigame.droplet.logo");
                float scale = Math.Min(box.Width / Math.Max(1, size.Width), box.Height / Math.Max(1, size.Height));
                p.Sprite(Logo, Box.FromCenter(box.CenterX, box.CenterY, size.Width * scale, size.Height * scale));
                return;
            }

            Kit.WoodSign(p, Box.FromCenter(box.CenterX, box.CenterY, box.Width, box.Height * 0.62f), PlaytestText.T("minigame.droplet.title"), T.Title, SignDecor.Ivy);
        }

        /// <summary>The checkpoints' bar (the game's, <see cref="ProgressBars"/>): a milestone a checkpoint with its reward and count, the chest at the end; the fill grows with the points shown.</summary>
        private static void Progress(IPainter p, DropletDropRegions r, DropletDropSession s, float now)
        {
            SlingshotPhysicsCheckpoints bar = s.Checkpoints;
            int count = DropletBoard.Milestones.Count;
            int k = Math.Min(s.Acknowledged, count - 1);
            int shownStage = s.ShownStage(now);
            bool reached = shownStage > s.Acknowledged;
            float progress;
            if (reached || s.Acknowledged >= count)
            {
                progress = Math.Min(count, k + 1);
            }
            else
            {
                int prev = k == 0 ? 0 : DropletBoard.Milestones[k - 1], next = DropletBoard.Milestones[k];
                progress = k + Math.Max(0f, Math.Min(1f, (s.ShownPoints(now) - prev) / (float)Math.Max(1, next - prev)));
            }

            var state = new ProgressBarState
            {
                Track = bar.Track,
                Label = ProgressLabel.None,
                Progress = progress,
                Offset = bar.Offset(k, now - s.StageAt),
                SinceReached = reached ? now - s.ReachedAt(s.Acknowledged) : -1f,
            };
            p.Mark("ui.minigame.droplet.progress");
            ProgressBars.Draw(p, r.Bar, state, "ui.minigame.droplet.progress", (pp, cp, box) => SlingshotPhysicsScreen.Checkpoint(pp, bar.All[cp], box, SlingshotPhysicsCheckpoints.Reached(cp, k, reached)));
        }

        /// <summary>The points so far and the next milestone ("132 / 200", the mockup's) on the cream pill with the owner's drop.</summary>
        private static void Points(IPainter p, DropletDropRegions r, DropletDropSession s, float now)
        {
            Box pill = r.Points;
            Box text = Kit.HasSkin(p, SkinSlices.PillCream) ? Kit.Skin(p, SkinSlices.PillCream, pill) : pill;
            if (!Kit.HasSkin(p, SkinSlices.PillCream))
            {
                Kit.RaisedRow(p, pill, pill.Height / 2f);
            }

            int k = Math.Min(s.Acknowledged, DropletBoard.Milestones.Count - 1);
            float icon = pill.Height * 1.05f;
            DrawDrop(p, Box.FromCenter(pill.Left + (icon * 0.36f), pill.CenterY, icon * DropletDropLook.DropAspect, icon), 0f);
            p.Mark("font.shop");
            string label = PlaytestText.F("minigame.droplet.points", s.ShownPoints(now), DropletBoard.Milestones[k]);
            p.Text(label, pill.CenterX + (icon * 0.22f), pill.CenterY, NavigationSkin.Balance, C.InkBrown, (text.Width - (icon * 0.5f)) * 0.9f, pill.Height * 0.5f / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.InkBrown));
        }

        /// <summary>The owner's branch with a drop hanging over each lane, swaying gently; a lane's drop regrows after it fell.</summary>
        private static void DrawBranch(IPainter p, DropletDropRegions r, DropletDropSession s, float now)
        {
            p.Mark("ui.minigame.droplet.branch");
            if (p.HasSprite(Branch))
            {
                p.Sprite(Branch, r.Branch);
            }
            else
            {
                float rod = r.Branch.Top + (r.Branch.Height * DropletDropLook.RodShare);
                p.FillRound(new Box(r.Branch.Left, rod - (r.Branch.Height * 0.12f), r.Branch.Right, rod + (r.Branch.Height * 0.12f)), r.Branch.Height * 0.12f, C.WoodDark);
            }

            var lastAt = new float[DropletBoard.Lanes];
            for (int i = 0; i < lastAt.Length; i++)
            {
                lastAt[i] = float.MinValue;
            }

            for (int i = 0; i < s.Game.Runs.Count; i++)
            {
                lastAt[s.Game.Runs[i].Start] = Math.Max(lastAt[s.Game.Runs[i].Start], s.RunAt(i));
            }

            for (int lane = 0; lane < DropletBoard.Lanes; lane++)
            {
                float since = now - lastAt[lane];
                float grow = lastAt[lane] == float.MinValue ? 1f : Math.Max(0f, Math.Min(1f, (since - 0.15f) / 0.35f));
                if (grow <= 0f)
                {
                    continue;
                }

                Box hang = DropletDropLook.Hanging(r, lane, grow);
                float top = r.HangY - (r.DropHeight * 0.5f);
                hang = new Box(hang.Left, top, hang.Right, top + hang.Height);
                DrawDrop(p, hang, DropletDropLook.Sway(lane, now), hang.CenterX, top);
            }
        }

        /// <summary>A drop: the owner's, or a drawn one while it is missing; turned by <paramref name="degrees"/> round its top.</summary>
        private static void DrawDrop(IPainter p, Box box, float degrees, float pivotX = float.NaN, float pivotY = float.NaN)
        {
            p.Mark("ui.minigame.droplet.drop");
            bool turn = Math.Abs(degrees) > 0.01f;
            if (turn)
            {
                p.PushRotate(degrees, float.IsNaN(pivotX) ? box.CenterX : pivotX, float.IsNaN(pivotY) ? box.Top : pivotY);
            }

            if (p.HasSprite(Drop))
            {
                p.Sprite(Drop, box);
            }
            else
            {
                float w = box.Width;
                float[] tip = { box.CenterX, box.Top, box.CenterX + (w * 0.42f), box.Top + (box.Height * 0.58f), box.CenterX - (w * 0.42f), box.Top + (box.Height * 0.58f) };
                p.FillPolygon(tip, 0, 3, C.ButtonBlue);
                p.FillCircle(box.CenterX, box.Bottom - (w * 0.5f), w * 0.5f, C.ButtonBlue);
                p.FillCircle(box.CenterX - (w * 0.16f), box.Bottom - (w * 0.62f), w * 0.12f, C.CreamTop.WithAlpha(0.8f));
            }

            if (turn)
            {
                p.PopTransform();
            }
        }

        /// <summary>The leaves: seven rows, six on the lanes' middles and five between them in turn; a struck leaf wiggles.</summary>
        private static void Leaves(IPainter p, DropletDropRegions r, DropletDropSession s, float now)
        {
            p.Mark("ui.minigame.droplet.leaf");
            var wiggle = new Dictionary<(int Row, int Half), float>();
            for (int i = 0; i < s.Game.Runs.Count; i++)
            {
                float since = now - s.RunAt(i);
                if (since < 0f || since > DropletDropLook.FallTotal + DropletDropLook.WiggleSeconds)
                {
                    continue;
                }

                IReadOnlyList<float> path = s.Game.Runs[i].Path;
                for (int row = 0; row < DropletBoard.LeafRows; row++)
                {
                    float w = DropletDropLook.Wiggle(since - DropletDropLook.HitAt(row));
                    if (w != 0f)
                    {
                        var key = (row, (int)Math.Round(path[row] * 2f));
                        wiggle[key] = wiggle.TryGetValue(key, out float had) && Math.Abs(had) > Math.Abs(w) ? had : w;
                    }
                }
            }

            for (int row = 0; row < DropletBoard.LeafRows; row++)
            {
                for (int half = 0; half <= (DropletBoard.Lanes - 1) * 2; half++)
                {
                    float x = half * 0.5f;
                    if (!DropletBoard.HasLeaf(row, x))
                    {
                        continue;
                    }

                    Box leaf = DropletDropLook.Leaf(r, row, x);
                    // The leaves lean in turn, as the mockup's.
                    float lean = ((row + half) % 2 == 0 ? -12f : 10f) + (wiggle.TryGetValue((row, half), out float w) ? w : 0f);
                    p.PushRotate(lean, leaf.CenterX, leaf.CenterY);
                    if (p.HasSprite(Leaf))
                    {
                        p.Sprite(Leaf, leaf);
                    }
                    else
                    {
                        p.FillRound(leaf, leaf.Height * 0.5f, C.GardenGemZ);
                        p.Line(leaf.Left + (leaf.Width * 0.12f), leaf.CenterY, leaf.Right - (leaf.Width * 0.12f), leaf.CenterY, leaf.Height * 0.08f, C.GardenGemZ.Darken(0.25f));
                    }

                    p.PopTransform();
                }
            }
        }

        /// <summary>The drops in the air: each on its way from its tap (<see cref="DropletDropLook.DropAt"/>).</summary>
        private static void Falling(IPainter p, DropletDropRegions r, DropletDropSession s, float now)
        {
            float h = r.DropHeight * DropletDropLook.FallingShare;
            for (int i = 0; i < s.Game.Runs.Count; i++)
            {
                if (DropletDropLook.DropAt(r, s.Game.Runs[i].Path, now - s.RunAt(i)) is not (float x, float y, float alpha))
                {
                    continue;
                }

                if (alpha < 1f)
                {
                    p.PushAlpha(Math.Max(0f, alpha));
                }

                DrawDrop(p, Box.FromCenter(x, y, h * DropletDropLook.DropAspect, h), 0f);
                if (alpha < 1f)
                {
                    p.PopAlpha();
                }
            }
        }

        /// <summary>The plank and the pots on it with their points; the 50's gilded in a glow; a pot pulses with its "+N" rising when a drop sinks into it.</summary>
        private static void Pots(IPainter p, DropletDropRegions r, DropletDropSession s, float now)
        {
            p.Mark("ui.minigame.droplet.plank");
            if (p.HasSprite(Plank))
            {
                p.Sprite(Plank, r.Plank);
            }
            else
            {
                p.FillRound(r.Plank, r.Plank.Height * 0.4f, C.WoodMid);
            }

            p.Mark("ui.minigame.droplet.pot");
            var pulse = new float[DropletBoard.Lanes];
            var gains = new List<(int Pot, int Points, float Rise, float Alpha)>();
            for (int i = 0; i < pulse.Length; i++)
            {
                pulse[i] = 1f;
            }

            for (int i = 0; i < s.Game.Runs.Count; i++)
            {
                DropletRun run = s.Game.Runs[i];
                (float scale, float rise, float alpha) = DropletDropLook.Gain(now - s.LandedAt(i));
                pulse[run.Pot] = Math.Max(pulse[run.Pot], scale);
                if (alpha > 0f)
                {
                    gains.Add((run.Pot, run.Points, rise, alpha));
                }
            }

            int best = BestPot;
            for (int i = 0; i < r.Pots.Count; i++)
            {
                Box pot = r.Pots[i];
                Box drawn = Box.FromCenter(pot.CenterX, pot.Bottom - (pot.Height * pulse[i] / 2f), pot.Width * pulse[i], pot.Height * pulse[i]);
                if (i == best)
                {
                    p.FillCircle(pot.CenterX, pot.CenterY, pot.Width * 0.7f, C.GardenGemO.WithAlpha(0.28f));
                    p.FillCircle(pot.CenterX, pot.CenterY, pot.Width * 0.5f, C.CreamTop.WithAlpha(0.3f));
                }

                if (p.HasSprite(Pot))
                {
                    p.Sprite(Pot, drawn);
                    if (i == best)
                    {
                        p.SpriteTint(Pot, drawn, C.GardenGemO.WithAlpha(0.55f));
                    }
                }
                else
                {
                    float[] body = { drawn.Left + (drawn.Width * 0.08f), drawn.Top + (drawn.Height * 0.2f), drawn.Right - (drawn.Width * 0.08f), drawn.Top + (drawn.Height * 0.2f), drawn.Right - (drawn.Width * 0.2f), drawn.Bottom, drawn.Left + (drawn.Width * 0.2f), drawn.Bottom };
                    p.FillPolygon(body, 0, 4, i == best ? C.GardenGemO : C.ButtonOrange);
                    p.FillRound(new Box(drawn.Left, drawn.Top + (drawn.Height * 0.06f), drawn.Right, drawn.Top + (drawn.Height * 0.3f)), drawn.Height * 0.08f, (i == best ? C.GardenGemO : C.ButtonOrange).Lighten(0.12f));
                }

                p.Mark("font.shop");
                TextLook look = NavigationSkin.TitleLetters;
                Box value = new Box(drawn.Left, drawn.Top + (drawn.Height * 0.42f), drawn.Right, drawn.Bottom - (drawn.Height * 0.1f));
                p.Text(PlaytestText.F("minigame.droplet.value", DropletBoard.PotPoints[i]), value.CenterX, value.CenterY, OfferLook.CountType, look.FillTop, value.Width * 0.8f, value.Height * 0.7f / p.U(OfferLook.CountType.Size), look);
            }

            foreach ((int pot, int points, float rise, float alpha) in gains)
            {
                Box box = r.Pots[pot];
                p.PushAlpha(alpha);
                p.Mark("font.shop");
                TextLook look = NavigationSkin.TitleLetters;
                float y = box.Top - (box.Height * rise);
                p.Text(PlaytestText.F("minigame.droplet.gain", points), box.CenterX, y, OfferLook.CountType, look.FillTop, box.Width * 1.2f, box.Height * 0.42f / p.U(OfferLook.CountType.Size), look);
                p.PopAlpha();
            }
        }

        /// <summary>
        /// The drops' card at the bottom (the garden's card): the owner's drop with the count, the green "+" once none is left (a
        /// tap then gets more: the prototype's test); it shakes when a tap found no drop.
        /// </summary>
        private static void DropsCard(IPainter p, DesignApp app, DropletDropRegions r, DropletDropSession s, float now)
        {
            DropletDropGame game = s.Game;
            p.Mark("ui.minigame.droplet.drops");
            Box tile = r.Drops;
            if (s.EmptyAt >= 0f)
            {
                tile = tile.Offset(DropletDropLook.Shake(now - s.EmptyAt) * tile.Width, 0f);
            }

            SprigGardenScreen.Card(p, tile);
            (_, Box icon, Box plus, Box countBox) = SprigGardenLook.Tool(tile);
            if (game.Drops <= 0)
            {
                p.PushAlpha(0.5f);
            }

            float h = icon.Height * 0.86f;
            DrawDrop(p, Box.FromCenter(icon.CenterX, icon.CenterY, h * DropletDropLook.DropAspect, h), 0f);
            if (game.Drops <= 0)
            {
                p.PopAlpha();
            }

            p.Mark("font.shop");
            TextLook look = NavigationSkin.TitleLetters;
            p.Text(PlaytestText.F("minigame.droplet.count", game.Drops), countBox.CenterX, countBox.CenterY, OfferLook.CountType, look.FillTop, countBox.Width * 1.2f, countBox.Height * 0.92f / p.U(OfferLook.CountType.Size), look);
            if (p.HasSprite(GameNavigationDesign.Plus))
            {
                p.Sprite(GameNavigationDesign.Plus, plus);
            }
            else
            {
                p.FillCircle(plus.CenterX, plus.CenterY, plus.Width / 2f, C.ButtonPrimary);
                p.Line(plus.CenterX - (plus.Width * 0.22f), plus.CenterY, plus.CenterX + (plus.Width * 0.22f), plus.CenterY, plus.Width * 0.12f, C.TextOnColor);
                p.Line(plus.CenterX, plus.CenterY - (plus.Width * 0.22f), plus.CenterX, plus.CenterY + (plus.Width * 0.22f), plus.Width * 0.12f, C.TextOnColor);
            }

            p.Hit(r.Drops, () =>
            {
                if (s.Game.Drops <= 0)
                {
                    s.Game.AddDrops(DropletDropGame.TestDrops);
                }

                app.Sound.Play(SoundCue.Click);
            });
        }

        /// <summary>A tap on a lane: its drop falls for one drop; with none left the drops' card shakes.</summary>
        private static void Tap(DesignApp app, int lane)
        {
            DropletDropSession s = app.Droplet;
            if (s.Game.Drip(lane) != null)
            {
                app.Sound.Play(SoundCue.Tap);
            }
            else if (s.Game.Drops <= 0)
            {
                s.EmptyAt = app.Now;
                app.Sound.Play(SoundCue.Refused);
            }
        }

        /// <summary>A milestone's card: "Reward reached!" (or every reward reached) with its reward and "Keep dropping" (or again).</summary>
        private static void ReachedCard(IPainter p, SlingshotStage reward, bool last, Action next)
        {
            p.Mark("ui.minigame.reward");
            string title = PlaytestText.T(last ? "minigame.droplet.all_done" : "minigame.droplet.cleared");
            string button = PlaytestText.T(last ? "minigame.slingshot.again" : "minigame.droplet.next");
            CardRegions card = Kit.Card(p, 560f, title, null);
            Box body = card.Body;
            float icon = p.U(190f);
            Box iconBox = Box.FromCenter(body.CenterX, body.Top + p.U(40f) + (icon / 2f), icon, icon);
            SlingshotScreen.RewardIcon(p, reward, iconBox);
            p.Text(SlingshotScreen.RewardText(reward), body.CenterX, iconBox.Bottom + p.U(50f), T.Reward, C.InkBrown, body.Width * 0.9f, 0.8f, TextLook.Plain(C.InkBrown));
            p.Text(PlaytestText.T("minigame.prototype_note"), body.CenterX, iconBox.Bottom + p.U(120f), T.Caption, C.InkBrownSoft, body.Width * 0.9f);
            Box buttonBox = ScreenLayout.CardButton(body, body.Bottom - p.U(30f) - p.U(DesignTokens.Size.CardPrimaryHeight), true, p.U(1f));
            Kit.PrimaryButton(p, buttonBox, button, next);
            Kit.EndCard(p);
        }

        /// <summary>
        /// Droplet Drop's explainer (<see cref="Explainers"/>, as the other mini-games'): the logo bright; the bar and the points lit,
        /// their caption under them (points fill the bar for the rewards); the branch lit, its caption under it (tap a drop: it
        /// bounces down the leaves for one drop); the pots lit, their caption over them (each pot its points, 50 in the middle).
        /// </summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            float u = p.U(1f);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            DropletDropRegions r = Regions(p);
            var ex = new Explainer { Logo = DrawLogo, LogoBox = r.Logo };

            // The bar and the points lit, their caption just under the hanging drops (no arrow: the branch lies between).
            Box hanging = new Box(r.Branch.Left, r.Branch.Top, r.Branch.Right, r.HangY + (r.DropHeight * 0.6f));
            var points = new ExplainItem(PlaytestText.T("minigame.droplet.explain.points")) { CaptionUnits = 46f };
            (_, float pointsLine, _) = Explainers.Caption(p, points);
            points.At(safe.CenterX, hanging.Bottom + p.U(70f) + pointsLine)
                .Spot(r.Bar, 8f, (r.Bar.Height / 2f / u) + 8f)
                .Spot(r.Points, 6f, (r.Points.Height / 2f / u) + 6f);
            ex.Items.Add(points);

            // The drops lit, their caption over the leaves' middle, its arrow from its right side up past the first caption.
            var drop = new ExplainItem(PlaytestText.T("minigame.droplet.explain.drop")) { CaptionUnits = 44f };
            (_, float dropLine, _) = Explainers.Caption(p, drop);
            float middle = (r.RowYs[0] + r.RowYs[r.RowYs.Count - 1]) / 2f;
            drop.At(safe.CenterX, middle + dropLine)
                .Spot(hanging, 6f, 30f)
                .ArrowTo(hanging, ExplainerEdge.Bottom, ExplainerEdge.Right, 0.9f);
            ex.Items.Add(drop);

            Box pots = new Box(r.Plank.Left, r.Pots[0].Top, r.Plank.Right, r.Plank.Bottom);
            var gain = new ExplainItem(PlaytestText.T("minigame.droplet.explain.pots")) { CaptionUnits = 44f };
            (_, float gainLine, _) = Explainers.Caption(p, gain);
            gain.At(safe.CenterX, pots.Top - p.U(90f) - gainLine)
                .Spot(pots, 6f, 30f)
                .ArrowTo(r.Pots[BestPot], ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
            ex.Items.Add(gain);
            ex.TapY = r.Drops.CenterY;
            return ex;
        }
    }
}
