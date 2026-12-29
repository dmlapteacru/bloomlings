using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using Dig = Bloomlings.Client.UI.Design.SprigGardenDigSheet;
using Sheet = Bloomlings.Client.UI.Design.ChestOpeningSheet;

namespace Bloomlings.Playtest.Design
{
    /// <summary>A chest's opening at a moment: whose chest, where it stands on the page, the seconds since the show began and since the tap.</summary>
    public readonly struct ChestShow
    {
        public ChestShow(ChestPlan plan, in ChestOpeningLayout layout, float t, float tau)
        {
            Plan = plan;
            Layout = layout;
            T = t;
            Tau = tau;
            (float x, float y) = ChestOpening.Shake(t, tau);
            ShakeX = x * layout.V;
            ShakeY = y * layout.V;
        }

        public ChestPlan Plan { get; }

        public ChestRig Rig => Plan.Rig;

        public ChestOpeningLayout Layout { get; }

        public float T { get; }

        public float Tau { get; }

        /// <summary>The page's shake now (pixels).</summary>
        public float ShakeX { get; }

        public float ShakeY { get; }
    }

    /// <summary>
    /// Draws the opening of a mini-game's last chest (<see cref="ChestOpening"/>, the owner's choice of 2026-12-23) over any page, in this
    /// order: <see cref="Begin"/> with the page's background, the page's own things, each between <see cref="PushDrop"/> and
    /// <see cref="PopDrop"/>, <see cref="Taps"/>, the page's header and bar, <see cref="Dim"/>, the page's panel between <see cref="PushPanel"/>
    /// and <see cref="PopPanel"/> where it has one that turns into the sign, and <see cref="Draw"/> with all the rest over them. The pictures
    /// are the cells of two sheets (<see cref="ChestOpeningSheet"/>, the chest's own), the light and the dust one mesh a layer; everything
    /// that grows is drawn at one size under a transform, so a frame asks the painter for no picture or gradient of a new size.
    /// </summary>
    public static class ChestOpeningView
    {
        /// <summary>The sheet every chest's opening shares and the chests' own, by the painter's names.</summary>
        public const string Fx = PainterBase.DecorPrefix + OwnerPictures.ChestOpening, Sprout = PainterBase.DecorPrefix + OwnerPictures.ChestSprout,
            Purple = PainterBase.DecorPrefix + OwnerPictures.ChestPurple, Red = PainterBase.DecorPrefix + OwnerPictures.ChestRed;

        /// <summary>The digging sheet (a shade, glints).</summary>
        private const string DigSheet = PainterBase.DecorPrefix + OwnerPictures.GardenDig;

        /// <summary>The coin's edge as it turns, a share of an icon's 286 units, and the coin's round in its picture.</summary>
        private const float CoinEdge = 32f, CoinShare = 0.99f;

        private static readonly ChestMesh Mesh = new ChestMesh();

        /// <summary>The counts' words, made anew only when a number changes, and how far each is shrunk so its whole count fits.</summary>
        private static readonly (SlingshotRewardKind Kind, int Amount, string? Text)[] Counts = new (SlingshotRewardKind, int, string?)[ChestOpening.MaxRewards];
        private static readonly (SlingshotRewardKind Kind, int Amount, int Of, float Size, float Fit)[] Fits = new (SlingshotRewardKind, int, int, float, float)[ChestOpening.MaxRewards];

        /// <summary>The painter's names of the things' pictures, by their own.</summary>
        private static readonly Dictionary<string, string> Names = new Dictionary<string, string>(StringComparer.Ordinal);

        private static string NameOf(string picture)
        {
            if (!Names.TryGetValue(picture, out string? name))
            {
                name = PainterBase.DecorPrefix + picture;
                Names[picture] = name;
            }

            return name;
        }

        /// <summary>
        /// Whether a picture of the chests' openings is drawn far below its size (a chest on its bar, the coins and the games' little things
        /// flying, the check on an opened one, the pads' flattened leaves): a painter keeps such pictures smooth with mipmaps.
        /// </summary>
        public static bool Shrinks(string name) => Small.Contains(name);

        private static readonly HashSet<string> Small = new HashSet<string>(
            ChestPlan.All.SelectMany(plan => plan.Things.Select(thing => thing.Picture).Append(plan.Rig.Picture).Append(plan.Small.Picture).Append(plan.Pad ?? plan.Small.Picture))
                .Append(OwnerPictures.ChestOpening).Append(OwnerPictures.CheckRound).Select(picture => PainterBase.DecorPrefix + picture), StringComparer.Ordinal);

        /// <summary>
        /// Asks for all the opening's pictures ahead, "Play again" and the <paramref name="rewards"/> too, so the show never waits for one: every
        /// frame while the last stage is played (each stage that gives a chest) and through the show, as idle work the page does not wait for
        /// where the painter can.
        /// </summary>
        public static void Warm(IPainter p, ChestPlan plan, IReadOnlyList<SlingshotStage> rewards)
        {
            if (p is IPictureWarmer warmer && warmer.WarmsPictures)
            {
                (s_warmed, s_plan, s_rewards) = (p, plan, rewards);
                warmer.Warm(s_warm);
            }
            else
            {
                Pictures(p, plan);
            }
        }

        /// <summary>What the pictures are warmed for, and the asking itself, made once and not every frame.</summary>
        private static IPainter? s_warmed;

        private static ChestPlan? s_plan;

        private static IReadOnlyList<SlingshotStage>? s_rewards;

        private static readonly Action s_warm = () =>
        {
            IPainter p = s_warmed!;
            Pictures(p, s_plan!);
            if (!s_plan!.Earth)
            {
                Shade(p);
            }

            float side = p.U(ChestOpening.IconSize);
            for (int i = 0; i < s_rewards!.Count; i++)
            {
                SlingshotScreen.RewardIcon(p, s_rewards[i], new Box(0f, 0f, side, side));
            }
        };

        private static void Pictures(IPainter p, ChestPlan plan)
        {
            p.HasSprite(NameOf(plan.Rig.Picture));
            p.HasSprite(NameOf(plan.Small.Picture));
            if (plan.Pad != null)
            {
                p.HasSprite(NameOf(plan.Pad));
            }

            p.HasSprite(Fx);
            p.HasSprite(DigSheet);
            p.HasSprite(NameOf(OwnerPictures.CheckRound));
            p.HasSprite(NameOf(SkinSlices.SignFlowers.Picture));
            for (int i = 0; i < plan.Things.Count; i++)
            {
                p.HasSprite(NameOf(plan.Things[i].Picture));
            }

            // "Play again" (Kit.PrimaryButton): the button's picture, the skin it asks for and the pill it takes.
            p.HasSprite(PrimaryActionDesign.Plain);
            p.HasSprite(NameOf(SkinSlices.Green.Picture));
            p.HasSprite(NameOf(SkinSlices.PillGreen.Picture));
        }

        /// <summary>The chest shut in its box on a progress bar.</summary>
        public static void Rest(IPainter p, ChestRig rig, Box box)
        {
            p.Mark("ui.minigame.chest_opening.chest");
            Push(p, ChestOpening.AtRest(rig, box));
            Closed(p, rig, 0f, 0f, 0f, false);
            Pop(p);
        }

        /// <summary>The chest open in its box on a progress bar, its reward taken: at <paramref name="scale"/> of its size, its check at <paramref name="check"/> of its.</summary>
        public static void Taken(IPainter p, ChestRig rig, Box box, float scale = 1f, float check = 1f)
        {
            if (scale <= 0f)
            {
                return;
            }

            p.Mark("ui.minigame.chest_opening.chest");
            ChestPose rest = ChestOpening.AtRest(rig, box);
            Push(p, new ChestPose(rest.X, rest.Y, rest.ScaleX * scale, rest.ScaleY * scale));
            Inside(p, rig, ChestRig.OpenTurn, true, 1f, 0f);
            Part(p, rig, rig.Front);
            Pop(p);
            if (check > 0f)
            {
                float size = ChestOpening.CheckSize * box.Width, cx = box.Right - (ChestOpening.CheckRight * box.Width), cy = box.Bottom - (ChestOpening.CheckUp * box.Height);
                p.PushTransform(0f, 0f, check, cx, cy);
                Kit.CheckBadge(p, cx, cy, size);
                p.PopTransform();
            }
        }

        /// <summary>
        /// A chest of a page's own bar (Butterfly Catch, Flower Pop) in its place <paramref name="box"/>: shut, or open with its check once its reward is
        /// <paramref name="taken"/>; the last one's place is empty while its show runs (<paramref name="end"/> at <paramref name="now"/>); one of a stage on
        /// the way that left for the page <paramref name="fetched"/> seconds ago (<see cref="Fetched"/>; below 0: it has not) comes back open.
        /// </summary>
        public static void OnBar(IPainter p, ChestEnd end, Box box, bool last, bool taken, float now, float fetched = -1f, int rewards = 1)
        {
            if (last)
            {
                if (!end.Runs(now))
                {
                    Rest(p, end.Plan.Rig, box);
                }
            }
            else if (fetched >= 0f)
            {
                (float chest, float check) = ChestOpening.FetchedBack(fetched - ChestOpening.FetchedBackAt(rewards));
                Taken(p, end.Plan.Small, box, chest, check);
            }
            else if (taken)
            {
                Taken(p, end.Plan.Small, box);
            }
            else
            {
                Rest(p, end.Plan.Small, box);
            }
        }

        /// <summary>
        /// Plays the chests' sounds due at <paramref name="now"/> (<see cref="ChestEnd.Sound"/>): the last one's show asks by itself
        /// (<see cref="Begin"/>), a page whose stages' chests open in its passage every frame of it.
        /// </summary>
        public static void Sounds(DesignApp app, ChestEnd end, float now)
        {
            while (end.Sound(now, out SoundCue cue))
            {
                app.Sound.Play(cue);
            }
        }

        // ---- The page's own things ----------------------------------------------------------------------------------------

        /// <summary>
        /// The page's show now, its sounds played and its background drawn, moved with the page's shake (where that would bare the screen's
        /// edges, the background unmoved shows); the page's own things and its header follow, shaken too, until <see cref="Dim"/>.
        /// <paramref name="now"/> is the clock the show runs on (the page's), <paramref name="chest"/> the chest's box at the bar's end, <paramref name="sign"/> the page's panel or the sign's place (<see cref="ChestOpening.SignPlace"/>), <paramref name="floor"/>
        /// where the chest should stand (<see cref="ChestOpening.Layout"/>).
        /// </summary>
        public static ChestShow Begin(IPainter p, DesignApp app, ChestEnd end, float now, Box screen, Box safe, Box chest, Box sign, Action<IPainter, Box> background, float floor = 0f)
        {
            float t = end.Since(now);
            Sounds(app, end, now);

            // The chest's box on the bar; its idle breath there dies away as the show begins.
            float size = chest.Height * (1f + ((ProgressBarLook.Scale(0, 0, -1f, p.Now) - 1f) * Math.Max(0f, 1f - (t / 0.1f))));
            var show = new ChestShow(end.Plan, ChestOpening.Layout(screen, safe, Box.FromCenter(chest.CenterX, chest.CenterY, size, size), sign, p.U(1f), floor), t, end.Tau(now));
            float dx = show.ShakeX, dy = show.ShakeY;
            if (dx != 0f)
            {
                p.PushClip(dx > 0f ? new Box(screen.Left, screen.Top, screen.Left + dx + 1f, screen.Bottom) : new Box(screen.Right + dx - 1f, screen.Top, screen.Right, screen.Bottom));
                background(p, screen);
                p.PopClip();
            }

            if (dy != 0f)
            {
                p.PushClip(dy > 0f ? new Box(screen.Left, screen.Top, screen.Right, screen.Top + dy + 1f) : new Box(screen.Left, screen.Bottom + dy - 1f, screen.Right, screen.Bottom));
                background(p, screen);
                p.PopClip();
            }

            p.PushTransform(dx, dy, 1f, 0f, 0f);
            background(p, screen);
            return show;
        }

        /// <summary>
        /// The whole page as one touch target, over the page's things (none of them takes a tap during the show) and under the header drawn after
        /// it: a tap anywhere opens the chest once "Tap to open" is due.
        /// </summary>
        public static void Taps(IPainter p, ChestEnd end, float now, Box screen) => p.Hit(screen, () => end.Tap(now));

        /// <summary>
        /// Around a thing of the page that drops off it (its box <paramref name="box"/>, setting out <paramref name="late"/> seconds late and
        /// turning <paramref name="turn"/> degrees); false, with nothing pushed, once it is off the page.
        /// </summary>
        public static bool PushDrop(IPainter p, in ChestShow show, Box box, float late, float turn)
        {
            ChestPose drop = ChestOpening.Drop(show.T, late, turn);
            float fall = drop.Y * show.Layout.U;
            if (box.Top + fall > show.Layout.Screen.Bottom + (40f * show.Layout.U))
            {
                return false;
            }

            p.PushTransform(0f, fall, 1f, 0f, 0f);
            p.PushRotate(drop.Turn, box.CenterX, box.Bottom);
            p.PushSquash(drop.ScaleX, drop.ScaleY, box.CenterX, box.Bottom);
            return true;
        }

        public static void PopDrop(IPainter p) => Pop(p);

        /// <summary>
        /// Around the page's panel (<paramref name="panel"/>) until it has turned over, edge on: false, with nothing pushed, once it shows its
        /// back, the sign, which <see cref="Draw"/> draws.
        /// </summary>
        public static bool PushPanel(IPainter p, in ChestShow show, Box panel)
        {
            (float height, float near, float lift, _) = ChestOpening.Panel(show.T);
            if (height <= 0f)
            {
                return false;
            }

            p.PushTransform(show.ShakeX, show.ShakeY + (lift * show.Layout.U), 1f, 0f, 0f);
            p.PushSquash(near, Math.Max(0.02f, height), panel.CenterX, panel.CenterY);
            return true;
        }

        public static void PopPanel(IPainter p)
        {
            p.PopTransform();
            p.PopTransform();
        }

        /// <summary>The end of the page's own part: the dusk over it, deeper towards the page's edges.</summary>
        public static void Dim(IPainter p, in ChestShow show)
        {
            p.PopTransform();
            float dusk = ChestOpening.Dusk(show.T, show.Tau);
            if (dusk <= 0f)
            {
                return;
            }

            p.Mark("ui.minigame.chest_opening.light");
            Box s = show.Layout.Screen;
            p.PushAlpha(dusk);
            p.SpritePart(Fx, Sheet.Veil, Box.FromCenter(s.CenterX, s.CenterY, s.Width * 1.02f, s.Height * 1.02f));
            p.PopAlpha();
        }
        // ---- The show -----------------------------------------------------------------------------------------------------

        /// <summary>
        /// All that is not the page's: the sign with the title, the light, the ground, the chest, the treasure, the <paramref name="rewards"/> (up to <see cref="ChestOpening.MaxRewards"/>, any kind and amount) with their counts, "Tap to open", the open chest back on the bar, and "Play again"
        /// (<paramref name="again"/>). A page that goes on with a choice of its own takes neither of the last two: <paramref name="ends"/> off.
        /// </summary>
        public static void Draw(IPainter p, in ChestShow show, IReadOnlyList<SlingshotStage> rewards, Action? again, bool ends = true)
        {
            ChestRig rig = show.Rig;
            ChestOpeningLayout l = show.Layout;
            float t = show.T, tau = show.Tau;
            p.Mark("ui.minigame.chest_opening");
            Sign(p, show);
            ChestPose chest = ChestOpening.Chest(l, rig, t, tau);
            chest = new ChestPose(chest.X + (0.4f * show.ShakeX), chest.Y + (0.4f * show.ShakeY), chest.ScaleX, chest.ScaleY, chest.Turn);

            Mesh.Clear();
            ChestOpening.AddLight(Mesh, l, chest, t, tau);
            Flush(p, "ui.minigame.chest_opening.light");
            if (show.Plan.Pad != null)
            {
                ChestOpening.AddRings(Mesh, l, t);
                Flush(p, "ui.minigame.chest_opening.ground");
                LilyPads(p, show);
            }
            else
            {
                ChestOpening.AddGround(Mesh, l, t, tau, show.Plan.Earth);
                Flush(p, "ui.minigame.chest_opening.ground");
            }

            if (show.Plan.Earth)
            {
                Put(p, DigSheet, Dig.Shade, ChestOpening.Shade(l, t));
            }
            else
            {
                FlatShade(p, show);
            }

            bool down = t > ChestOpening.LandAt;
            if (!down)
            {
                Glints(p, show, chest);
            }

            ChestOpening.AddLeak(Mesh, l, rig, chest, t, tau);
            Flush(p, "ui.minigame.chest_opening.light");
            Chest(p, show, chest, rewards);
            if (show.Plan.Pad == null)
            {
                ChestOpening.AddDust(Mesh, l, t);
                Flush(p, "ui.minigame.chest_opening.ground");
            }

            if (tau >= 0f)
            {
                ChestOpening.AddFlash(Mesh, l, rig, chest, ChestOpening.LidTurn(tau), tau);
                Flush(p, "ui.minigame.chest_opening.light");
                Pieces(p, show, inside: false);
                Rewards(p, l, tau, rewards, inside: false);
            }

            Words(p, l, t, tau);
            ChestOpening.AddTapRing(Mesh, l, tau);
            Flush(p, "ui.minigame.chest_opening.tap");
            if (down)
            {
                Glints(p, show, chest);
            }

            if (ends)
            {
                BarBack(p, show, rewards.Count);
                Again(p, l, tau, rewards.Count, again);
            }
        }

        /// <summary>
        /// The chest alone over a darkened page (a claimed gift, <see cref="RewardShowView"/>), standing as <paramref name="chest"/> says: its light, the chest opening, its treasure,
        /// "Tap to open" and the ring of the tap, with no sign, no ground, no bar and no button; the rewards over it are the caller's to draw
        /// (<see cref="Held"/>), but for their way up inside the box.
        /// </summary>
        internal static void Alone(IPainter p, in ChestShow show, in ChestPose chest, IReadOnlyList<SlingshotStage> rewards)
        {
            ChestOpeningLayout l = show.Layout;
            float t = show.T, tau = show.Tau;
            p.Mark("ui.minigame.chest_opening");
            Mesh.Clear();
            ChestOpening.AddLight(Mesh, l, chest, t, tau);
            Flush(p, "ui.minigame.chest_opening.light");
            ChestOpening.AddLeak(Mesh, l, show.Rig, chest, t, tau);
            Flush(p, "ui.minigame.chest_opening.light");
            Chest(p, show, chest, rewards);
            if (tau >= 0f)
            {
                ChestOpening.AddFlash(Mesh, l, show.Rig, chest, ChestOpening.LidTurn(tau), tau);
                Flush(p, "ui.minigame.chest_opening.light");
                Pieces(p, show, inside: false);
            }

            Words(p, l, t, tau);
            ChestOpening.AddTapRing(Mesh, l, tau);
            Flush(p, "ui.minigame.chest_opening.tap");
            if (t > ChestOpening.LandAt)
            {
                // Before the landing they are a bar's, and there is none.
                Glints(p, show, chest);
            }
        }

        /// <summary>The rewards of a chest that are out of it, over it (<see cref="Alone"/>).</summary>
        internal static void Held(IPainter p, in ChestShow show, IReadOnlyList<SlingshotStage> rewards)
        {
            if (show.Tau >= 0f)
            {
                Mesh.Clear();
                Rewards(p, show.Layout, show.Tau, rewards, inside: false);
            }
        }

        /// <summary>The lily pads under the chest and the treasure on a pond (<see cref="ChestOpening.Pad"/>).</summary>
        private static void LilyPads(IPainter p, in ChestShow show)
        {
            string name = NameOf(show.Plan.Pad!);
            if (!(p.SpriteSize(name) is (int Width, int Height) size) || size.Width <= 0)
            {
                return;
            }

            p.Mark("ui.minigame.chest_opening.ground");
            float w = ChestOpening.PadWidth / 2f, h = w * size.Height / size.Width;
            for (int i = 0; i < ChestOpening.Pads; i++)
            {
                ChestPose pose = ChestOpening.Pad(i, show.Layout, show.T);
                if (pose.Shown)
                {
                    Push(p, pose);
                    p.Sprite(name, new Box(-w, -h, w, h));
                    Pop(p);
                }
            }
        }

        /// <summary>The chest's shade on a floor, on grass or on its lily pad (<see cref="ChestOpening.FlatShade"/>).</summary>
        private static void FlatShade(IPainter p, in ChestShow show)
        {
            ChestPose shade = ChestOpening.FlatShade(show.Layout, show.T, show.Plan.Pad != null);
            if (!shade.Shown)
            {
                return;
            }

            p.Mark("ui.minigame.chest_opening.ground");
            p.PushAlpha(shade.Alpha);
            Push(p, shade);
            Shade(p);
            Pop(p);
            p.PopAlpha();
        }

        /// <summary>The flat shade's picture round the origin: one size on every screen, so it can be made ahead (<see cref="Warm"/>).</summary>
        private static void Shade(IPainter p) =>
            p.Picture("ui.minigame.chest_opening.shade", Box.FromCenter(0f, 0f, ChestOpening.FlatShadeWidth, ChestOpening.FlatShadeHeight), (w, h) => UiRaster.RoundShadow(w, h, w * 0.08f, h * 0.3f, h * 0.2f, h * 0.24f, 1f, DesignTokens.Colors.FlowerPopShadow));

        /// <summary>
        /// The sign: the owner's flowered plank with the title; the back of the page's panel, turning up and rocking to rest, or on a page
        /// without one dropping in.
        /// </summary>
        private static void Sign(IPainter p, in ChestShow show)
        {
            if (!(show.Plan.TitleKey is string titleKey))
            {
                return;
            }

            ChestOpeningLayout l = show.Layout;
            float height = -1f, near = 1f, lift, rock, alpha = 1f;
            if (show.Plan.Turns)
            {
                (height, near, lift, rock) = ChestOpening.Panel(show.T);
            }
            else
            {
                (float over, float swing, float clear) = ChestOpening.DropIn(show.T);
                (lift, rock, alpha) = (-over, swing, clear);
            }

            if (height > 0f || alpha <= 0f)
            {
                return;
            }

            p.PushAlpha(alpha);
            p.PushTransform(l.X + show.ShakeX, l.SignY + show.ShakeY + (lift * l.U), 1f, 0f, 0f);
            p.PushRotate(rock, 0f, 0f);
            p.PushSquash(near, Math.Max(0.02f, -height), 0f, 0f);
            float w = ChestOpening.SignWidth * l.U, h = ChestOpening.SignHeight * l.U;
            Box sign = new Box(-w / 2f, -h / 2f, w / 2f, h / 2f);
            string title = PlaytestText.T(titleKey);
            if (Kit.HasSkin(p, SkinSlices.SignFlowers))
            {
                p.Mark("ui.skin.sign");
                Kit.Skin(p, SkinSlices.SignFlowers, sign);
                Letters(p, title, 0f, ChestOpening.TitleDown * l.U, ChestOpening.TitleLetters * l.U, w * ChestOpening.TitleRoom, ChestOpening.TitleLook);
            }
            else
            {
                Kit.WoodSign(p, sign, title, DesignTokens.Type.Title);
            }

            Pop(p);
            p.PopAlpha();
        }

        /// <summary>
        /// The chest under its pose: its back (<see cref="Behind"/>), what rises out of it, and over them its front (<see cref="Before"/>).
        /// </summary>
        private static void Chest(IPainter p, in ChestShow show, in ChestPose pose, IReadOnlyList<SlingshotStage> rewards)
        {
            float tau = show.Tau, turn = ChestOpening.LidTurn(tau), light = ChestOpening.Light(tau);
            bool swapped = tau > ChestOpening.SwapAt;
            Behind(p, show.Rig, pose, turn, swapped, ChestOpening.Coins(tau), light);
            Rising(p, show, pose, rewards);
            Before(p, show.Rig, pose, turn, swapped, light, ChestOpening.Clasp(tau));
        }

        /// <summary>The chest's back, once its lid is off its seam: the open lid behind the box, the box, its light and its coins (<see cref="Inside"/>).</summary>
        private static void Behind(IPainter p, ChestRig rig, in ChestPose pose, float turn, bool swapped, float coins, float light)
        {
            p.Mark("ui.minigame.chest_opening.chest");
            if (turn > 0.05f)
            {
                Push(p, pose);
                Inside(p, rig, turn, swapped, coins, light);
                Pop(p);
            }
        }

        /// <summary>The chest's front with its shut lid while that is this side of its hinge (<see cref="Closed"/>), or thrown up with its shut picture still.</summary>
        private static void Before(IPainter p, ChestRig rig, in ChestPose pose, float turn, bool swapped, float light, float clasp)
        {
            bool open = turn > 0.05f, up = ChestOpening.LidRows(rig, turn).Lip < rig.Hinge;
            Push(p, pose);
            if (up && !swapped)
            {
                ShutLid(p, rig, turn);
            }

            Closed(p, rig, turn, open ? light : 0f, clasp, up);
            Pop(p);
        }

        /// <summary>
        /// The front of a chest and its shut lid, <paramref name="up"/> once the lid is past its hinge and no longer among them: a clasp on the
        /// front lies over the lid, one that hangs from the lid over the front; the light in the crack (<paramref name="light"/>) and round
        /// the clasp (<paramref name="clasp"/>).
        /// </summary>
        private static void Closed(IPainter p, ChestRig rig, float turn, float light, float clasp, bool up)
        {
            if (!up && !rig.Clasped)
            {
                ShutLid(p, rig, turn);
            }

            Part(p, rig, rig.Front);
            if (light > 0f)
            {
                ChestOpening.AddCrack(Mesh, rig, turn, light);
                Flush(p, "ui.minigame.chest_opening.light");
            }

            if (!up && rig.Clasped)
            {
                ShutLid(p, rig, turn);
            }

            if (clasp > 0f)
            {
                p.PushAlpha(clasp);
                Part(p, rig, rig.Halo);
                p.PopAlpha();
            }
        }

        /// <summary>
        /// Behind the front, the lid off its seam: the lid's inside unfolding between its lip and the hinge, its outside over the lip once
        /// its picture is the open one's, the box, and the light behind the coins and over them.
        /// </summary>
        private static void Inside(IPainter p, ChestRig rig, float turn, bool swapped, float coins, float light)
        {
            (float lip, float top) = ChestOpening.LidRows(rig, turn);
            if (lip < rig.Hinge)
            {
                float wide = ChestOpening.LidWide(turn), over = swapped ? 0f : 9f, far = (rig.Hinge - lip) / (rig.Hinge - rig.Lip);
                Part(p, rig, rig.LidOpen.Rows(rig.Lip - over, rig.Hinge + 3f, lip - (over * far), rig.Hinge + 3f), wide);
                if (swapped)
                {
                    // Half a unit over the inside, so no seam shows between the two.
                    Part(p, rig, rig.LidOpen.Rows(rig.TopOpen - 1f, rig.Lip + 0.5f, top, lip + 0.5f), wide);
                }
            }

            Part(p, rig, rig.Back);
            if (light > 0f)
            {
                ChestOpening.AddBoxLight(Mesh, rig, turn, light, over: false);
                Flush(p, "ui.minigame.chest_opening.light");
            }

            float sunk = 86f * (1f - coins);
            p.PushTransform(0f, sunk, 1f, 0f, 0f);
            Part(p, rig, rig.Pile);
            p.PopTransform();
            if (light > 0f)
            {
                ChestOpening.AddBoxLight(Mesh, rig, turn, light, over: true);
                Flush(p, "ui.minigame.chest_opening.light");
            }
        }

        /// <summary>The shut lid's picture as it turns (<see cref="ChestOpening.ShutLid"/>).</summary>
        private static void ShutLid(IPainter p, ChestRig rig, float turn) => Part(p, rig, ChestOpening.ShutLid(rig, turn), ChestOpening.LidWide(turn));

        /// <summary>What rises out of the box, still behind its front wall: the light, the first of the treasure, a reward setting out.</summary>
        private static void Rising(IPainter p, in ChestShow show, in ChestPose pose, IReadOnlyList<SlingshotStage> rewards)
        {
            if (show.Tau <= ChestOpening.OpenAt)
            {
                return;
            }

            ChestOpening.AddBeam(Mesh, show.Layout, show.Rig, pose, show.Tau);
            Flush(p, "ui.minigame.chest_opening.light");
            Pieces(p, show, inside: true);
            Rewards(p, show.Layout, show.Tau, rewards, inside: true);
        }

        private static void Pieces(IPainter p, in ChestShow show, bool inside)
        {
            if (show.Tau <= ChestOpening.OpenAt)
            {
                return;
            }

            p.Mark("ui.minigame.chest_opening.treasure");
            for (int i = 0; i < ChestOpening.PieceCount; i++)
            {
                if (ChestOpening.Piece(i, show.Layout, show.Tau, inside, out ChestPiece piece))
                {
                    Piece(p, show.Plan, piece);
                }
            }
        }

        private static void Piece(IPainter p, ChestPlan plan, in ChestPiece piece)
        {
            Put(p, DigSheet, Dig.Shade, piece.Shade);
            if (piece.Kind == ChestPieceKind.Coin)
            {
                Put(p, Fx, Sheet.Spin[piece.Cell], piece.Pose);
                return;
            }

            if (piece.Kind == ChestPieceKind.CoinLying || plan.Things.Count == 0)
            {
                Put(p, Fx, Sheet.CoinFlat, piece.Pose);
                return;
            }

            ChestThing thing = plan.Things[piece.Cell % plan.Things.Count];
            Box box = Box.FromCenter(0f, 0f, thing.Size, thing.Size);
            p.PushAlpha(piece.Pose.Alpha);
            Push(p, piece.Pose);
            if (thing.Cell is Box cell)
            {
                p.SpritePart(NameOf(thing.Picture), cell, box);
            }
            else
            {
                p.Sprite(NameOf(thing.Picture), box);
            }

            Pop(p);
            p.PopAlpha();
        }

        /// <summary>
        /// The rewards, the first in front, whatever they are: each its soft glow, its icon (coins turning once round on their thick edge, any
        /// other leaning up) and its count, running up and popping with its glints.
        /// </summary>
        private static void Rewards(IPainter p, in ChestOpeningLayout l, float tau, IReadOnlyList<SlingshotStage> rewards, bool inside)
        {
            int count = Math.Min(rewards.Count, ChestOpening.MaxRewards);
            for (int i = count - 1; i >= 0; i--)
            {
                (bool shown, bool within) = ChestOpening.RewardOut(i, tau);
                if (!shown || within != inside)
                {
                    continue;
                }

                p.Mark("ui.minigame.chest_opening.reward");
                SlingshotStage reward = rewards[i];
                ChestPose pose = ChestOpening.Reward(i, count, l, tau);
                float k = (float)Math.Sqrt(pose.ScaleX * pose.ScaleY);
                if (!inside)
                {
                    (float glow, float alpha) = ChestOpening.RewardGlow(i, tau);
                    Mesh.Add(Sheet.Glow, new ChestPose(pose.X, pose.Y, k * glow, k * glow, 0.0, alpha));
                    Flush(p, "ui.minigame.chest_opening.reward");
                }

                if (reward.Reward == SlingshotRewardKind.Coins)
                {
                    Coin(p, l, reward, pose, k, ChestOpening.CoinTurn(i, tau));
                }
                else
                {
                    Icon(p, l, reward, pose.X, pose.Y, pose.ScaleX, pose.ScaleY, pose.Turn);
                }

                if (!inside)
                {
                    Count(p, l, reward, pose, i, count, tau);
                }
            }
        }

        /// <summary>A coin on its way round its upright axis: its face squeezed, its far side a plain disc before it by its thickness, edge on the disc alone.</summary>
        private static void Coin(IPainter p, in ChestOpeningLayout l, SlingshotStage reward, in ChestPose pose, float k, float turn)
        {
            double a = turn * Math.PI / 180.0;
            float face = Math.Abs((float)Math.Cos(a)), side = Math.Abs((float)Math.Sin(a)), wide = Math.Max(face, 0.05f), thick = CoinEdge * k * side, whole = ChestOpening.IconSize * k;
            float disc = ChestOpening.IconSize / Sheet.Disc.Width * CoinShare;
            if (face < 0.2f)
            {
                Put(p, Fx, Sheet.Disc, new ChestPose(pose.X, pose.Y, ((thick / whole) + face) * disc * pose.ScaleX, disc * pose.ScaleY));
                return;
            }

            if (side > 0.06f)
            {
                Put(p, Fx, Sheet.Disc, new ChestPose(pose.X - (thick / 2f), pose.Y, wide * disc * pose.ScaleX, disc * pose.ScaleY));
                Put(p, Fx, Sheet.Disc, new ChestPose(pose.X, pose.Y, Math.Max(wide, thick / whole) * disc * pose.ScaleX, disc * pose.ScaleY));
            }

            Icon(p, l, reward, pose.X + (thick / 2f), pose.Y, wide * pose.ScaleX, pose.ScaleY, 0f);
        }

        /// <summary>A reward's icon at one size, moved and stretched there.</summary>
        private static void Icon(IPainter p, in ChestOpeningLayout l, SlingshotStage reward, float x, float y, float sx, float sy, float turn)
        {
            float half = ChestOpening.IconSize * l.V / 2f;
            Push(p, new ChestPose(x, y, sx / l.V, sy / l.V, turn));
            SlingshotScreen.RewardIcon(p, reward, new Box(-half, -half, half, half));
            Pop(p);
        }

        private static void Count(IPainter p, in ChestOpeningLayout l, SlingshotStage reward, in ChestPose pose, int i, int count, float tau)
        {
            (int amount, float scale, float popped) = ChestOpening.Count(i, reward.Amount, tau);
            if (scale <= 0f)
            {
                return;
            }

            if (Counts[i].Text == null || Counts[i].Amount != amount || Counts[i].Kind != reward.Reward)
            {
                Counts[i] = (reward.Reward, amount, SlingshotPhysicsScreen.CountText(reward.Reward, amount));
            }

            float size = l.Slot(i, count).Size, letters = ChestOpening.CountLetters * l.V;
            if (Fits[i].Kind != reward.Reward || Fits[i].Amount != reward.Amount || Fits[i].Of != count || Fits[i].Size != letters)
            {
                // By the whole count, so the letters keep one size as the number runs up.
                float wide = p.MeasureText(SlingshotPhysicsScreen.CountText(reward.Reward, reward.Amount), NavigationSkin.Balance, letters / p.U(NavigationSkin.Balance.Size)) + (2f * ChestOpening.CountLook.OutlineEm * letters);
                Fits[i] = (reward.Reward, reward.Amount, count, letters, Math.Min(1f, ChestOpening.CountRoom(count) * l.V / size / Math.Max(1f, wide)));
            }

            p.PushTransform(pose.X, pose.Y + (ChestOpening.CountDown * size * l.V), size * scale * Fits[i].Fit, 0f, 0f);
            Letters(p, Counts[i].Text!, 0f, 0f, letters, 0f, ChestOpening.CountLook);
            p.PopTransform();
            for (int j = 0; j < ChestOpening.RewardGlints; j++)
            {
                Put(p, DigSheet, Dig.Glint, ChestOpening.RewardGlint(j, popped, pose.X, pose.Y, size * l.V));
            }
        }

        private static void Words(IPainter p, in ChestOpeningLayout l, float t, float tau)
        {
            float scale = ChestOpening.Words(t, tau);
            if (scale <= 0f)
            {
                return;
            }

            p.Mark("ui.minigame.chest_opening.tap");
            p.PushTransform(l.X, l.TapY, scale, 0f, 0f);
            Letters(p, PlaytestText.T("minigame.tap_open"), 0f, 0f, ChestOpening.TapLetters * l.V, l.Screen.Width * 0.8f, ChestOpening.WordsLook);
            p.PopTransform();
        }

        private static void Glints(IPainter p, in ChestShow show, in ChestPose chest)
        {
            for (int i = 0; i < ChestOpening.Glints; i++)
            {
                Put(p, DigSheet, Dig.Glint, ChestOpening.Glint(i, show.Layout, show.Rig, chest, show.T, show.Tau));
            }
        }

        /// <summary>The open chest popping up in its place on the bar, in a glow with a few glints, then its check.</summary>
        private static void BarBack(IPainter p, in ChestShow show, int rewards)
        {
            (float scale, float check, float glow) = ChestOpening.BarBack(show.Tau, rewards);
            if (scale <= 0f)
            {
                return;
            }

            ChestOpeningLayout l = show.Layout;
            Box bar = l.Bar;
            float light = 1.35f * l.U;
            Mesh.Add(Sheet.Glow, new ChestPose(l.BarX, l.BarFoot - (70f * l.U), light, light, 0.0, glow));
            Flush(p, "ui.minigame.chest_opening.light");
            Taken(p, show.Rig, bar, scale, check);
            for (int j = 0; j < ChestOpening.BarGlints; j++)
            {
                Put(p, DigSheet, Dig.Glint, ChestOpening.BarGlint(j, l, show.Tau, rewards));
            }
        }

        /// <summary>
        /// "Play again" on the game's green pill, popping up into its place; its first taps do nothing (<see cref="ChestOpening.AgainFrom"/>), as it
        /// comes where "Tap to open" was tapped.
        /// </summary>
        private static void Again(IPainter p, in ChestOpeningLayout l, float tau, int rewards, Action? again)
        {
            (float scale, float under) = ChestOpening.Again(tau, rewards);
            if (scale <= 0f)
            {
                return;
            }

            Box box = l.Button;
            float w = ChestOpening.ButtonWidth * l.U, h = ChestOpening.ButtonHeight * l.U;
            p.PushTransform(0f, under * l.V, scale * l.V / l.U, box.CenterX, box.CenterY);
            Kit.PrimaryButton(p, Box.FromCenter(box.CenterX, box.CenterY, w, h), PlaytestText.T("minigame.slingshot.again"), again == null || tau >= ChestOpening.AgainFrom(rewards) ? again : s_none, ChestOpening.AgainType, letters: ChestOpening.AgainLook, lift: PrimaryActionDesign.PlayTextLift);
            p.PopTransform();
        }

        private static readonly Action s_none = () => { };

        // ---- The quick opening --------------------------------------------------------------------------------------------

        /// <summary>
        /// A stage's chest inside the page's passage, <paramref name="t"/> seconds after it left its place on the bar (<paramref name="bar"/>; nothing before):
        /// it flies to <paramref name="to"/>, opens there by itself (<see cref="Quick"/>) and goes away as its stay ends at <paramref name="until"/>. The bar
        /// shows it back open (<see cref="OnBar"/>). No tap and no waiting: the passage keeps its own length.
        /// </summary>
        public static void Fetched(IPainter p, ChestPlan plan, Box bar, Box to, float t, float until, IReadOnlyList<SlingshotStage> rewards)
        {
            float scale = ChestOpening.Leaving(until - t);
            if (t < 0f || scale <= 0f)
            {
                return;
            }

            if (t < ChestOpening.FetchSeconds)
            {
                Rest(p, plan.Small, ChestOpening.Fetched(bar, to, t));
                return;
            }

            p.PushTransform(0f, 0f, scale, to.CenterX, to.Bottom);
            Quick(p, plan, to, t - ChestOpening.FetchSeconds, rewards);
            p.PopTransform();
        }

        /// <summary>
        /// A chest won in the middle of a game (<see cref="ChestPlan.Small"/>) opening by itself (<see cref="ChestOpening.QuickSeconds"/>, about 0.8 s; no tap), in
        /// <paramref name="box"/>, where the page showed it shut (<see cref="Rest"/>): <paramref name="t"/> the seconds since it began (below 0
        /// it stands shut), <paramref name="rewards"/> what comes up over it. The page keeps drawing it as long as it shows the open chest.
        /// </summary>
        public static void Quick(IPainter p, ChestPlan plan, Box box, float t, IReadOnlyList<SlingshotStage> rewards)
        {
            if (t < 0f)
            {
                Rest(p, plan.Small, box);
                return;
            }

            p.Mark("ui.minigame.chest_opening");
            ChestRig rig = plan.Small;
            ChestOpeningLayout l = ChestOpening.QuickLayout(box);
            ChestPose pose = ChestOpening.QuickChest(l, rig, t);
            float tau = ChestOpening.QuickTau(t), crouch = ChestOpening.QuickCrouch(t), turn = ChestOpening.LidTurn(tau) * crouch, light = ChestOpening.Light(tau) * crouch;
            bool swapped = tau > ChestOpening.SwapAt;
            ChestOpening.AddQuickLight(Mesh, l, t);
            Flush(p, "ui.minigame.chest_opening.light");
            Behind(p, rig, pose, turn, swapped, ChestOpening.Coins(tau), light);
            QuickPieces(p, plan, l, t, inside: true);
            Rewards(p, l, ChestOpening.QuickRewardTau(t), rewards, inside: true);
            Before(p, rig, pose, turn, swapped, light, ChestOpening.Clasp(tau) * crouch);
            ChestOpening.AddFlash(Mesh, l, rig, pose, turn, tau);
            Flush(p, "ui.minigame.chest_opening.light");
            QuickPieces(p, plan, l, t, inside: false);
            Rewards(p, l, ChestOpening.QuickRewardTau(t), rewards, inside: false);
        }

        private static void QuickPieces(IPainter p, ChestPlan plan, in ChestOpeningLayout l, float t, bool inside)
        {
            for (int i = 0; i < ChestOpening.QuickPieceCount; i++)
            {
                if (ChestOpening.QuickPiece(i, l, t, inside, out ChestPiece piece))
                {
                    p.Mark("ui.minigame.chest_opening.treasure");
                    Piece(p, plan, piece);
                }
            }
        }

        // ---- Small tools --------------------------------------------------------------------------------------------------

        /// <summary>The game's letters <paramref name="size"/> pixels big, their line's middle at (<paramref name="x"/>, <paramref name="y"/>).</summary>
        internal static void Letters(IPainter p, string text, float x, float y, float size, float room, TextLook look)
        {
            p.Mark("font.shop");
            p.Text(text, x, y, NavigationSkin.Balance, look.FillTop, room, size / p.U(NavigationSkin.Balance.Size), look);
        }

        /// <summary>From here on the pose's point is the origin: its place, then its turn, then its stretch.</summary>
        private static void Push(IPainter p, in ChestPose pose)
        {
            p.PushTransform(pose.X, pose.Y, 1f, 0f, 0f);
            p.PushRotate(pose.Turn, 0f, 0f);
            p.PushSquash(pose.ScaleX, pose.ScaleY, 0f, 0f);
        }

        private static void Pop(IPainter p)
        {
            p.PopTransform();
            p.PopTransform();
            p.PopTransform();
        }

        /// <summary>A cell of a sheet with its middle at a pose, a unit a pixel of the sheet.</summary>
        private static void Put(IPainter p, string sheet, Box cell, in ChestPose pose)
        {
            if (!pose.Shown)
            {
                return;
            }

            float w = cell.Width / 2f, h = cell.Height / 2f;
            p.PushAlpha(pose.Alpha);
            Push(p, pose);
            p.SpritePart(sheet, cell, new Box(-w, -h, w, h));
            Pop(p);
            p.PopAlpha();
        }

        /// <summary>A part of the chest in its place, in rig units from the foot's middle, <paramref name="wide"/> times as wide.</summary>
        private static void Part(IPainter p, ChestRig rig, in ChestPart part, float wide = 1f)
        {
            Box at = part.At;
            if (part.Cell.Height > 0f && at.Height > 0f)
            {
                p.SpritePart(NameOf(rig.Picture), part.Cell, new Box((at.Left - rig.FootX) * wide, at.Top - rig.FootY, (at.Right - rig.FootX) * wide, at.Bottom - rig.FootY));
            }
        }

        /// <summary>Draws what the mesh has gathered, if anything, and empties it.</summary>
        private static void Flush(IPainter p, string slot)
        {
            if (Mesh.IndexCount > 0)
            {
                p.Mark(slot);
                p.Triangles(MeshTexture.Sprite(Fx), Mesh.Positions, Mesh.Uvs, Mesh.Indices, 0, Mesh.VertexCount, 0, Mesh.IndexCount, 1f, null, Mesh.Tints);
            }

            Mesh.Clear();
        }
    }
}
