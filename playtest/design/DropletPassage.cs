using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using Cells = Bloomlings.Client.UI.Design.DropletPassageSheet;
using Way = Bloomlings.Client.UI.Design.DropletPassage;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The session's part in the passage between two milestones (<see cref="Way"/>, the owner's word of 2026-12-23): as the points
    /// counted on the bar reach the milestone it shows what that gave (<see cref="StageReward"/>), then the passage plays, and the bar goes on to the next one under the shut mist, whatever the clock says when the
    /// page is drawn again (closed meanwhile, it comes back to the milestone the clock says). Drops in the air fall and count on behind it;
    /// a milestone they reach meanwhile has its own passage after this one. After the last milestone none plays.
    /// </summary>
    public sealed partial class DropletDropSession
    {
        private readonly Dictionary<int, (int Coming, DropletPassageTimes At)> _passageTimes = new Dictionary<int, (int, DropletPassageTimes)>();
        private int _passageCue;

        /// <summary>When the milestone left (or the last one) was reached, −1 for none: the bar shows its rewards from then on, and the passage follows; and which milestone that is.</summary>
        public float PassageAt { get; private set; } = -1f;

        public int PassageFrom { get; private set; } = -1;

        /// <summary>The rewards milestone <paramref name="k"/> gives: what comes off the bar once it is reached, and what the window before it shows
        /// (the owner's word of 2026-12-23: rewards and how many a stage gives can be changed freely, 1 to <see cref="RewardRow.Most"/>): its checkpoint's.</summary>
        public IReadOnlyList<SlingshotStage> RewardsOf(int k) => Checkpoints.Next(k).Reward.All;

        /// <summary>What the drop writes in the passage out of milestone <paramref name="from"/>: the next stage.</summary>
        public static string PassageWords(int from) => PlaytestText.F("minigame.droplet.written", from + 2);

        /// <summary>The moments of the passage out of milestone <paramref name="from"/>, in seconds of its own clock.</summary>
        public DropletPassageTimes PassageTimes(int from)
        {
            int coming = RewardsOf(from + 1).Count;
            if (!_passageTimes.TryGetValue(from, out (int Coming, DropletPassageTimes At) known) || known.Coming != coming)
            {
                known = (coming, new DropletPassageTimes(coming, DropletPassageWriting.Of(PassageWords(from)) ?? DropletPassageWriting.Of("Stage 2")!));
                _passageTimes[from] = known;
            }

            return known.At;
        }

        /// <summary>
        /// The passage's own time at <paramref name="now"/> (<see cref="DropletPassageTimes.Pace"/>), or −1 when none plays: nought, nothing of it moving yet,
        /// while the bar shows what the milestone gave.
        /// </summary>
        public float Passage(float now)
        {
            if (PassageAt < 0f || now < PassageAt)
            {
                return -1f;
            }

            DropletPassageTimes at = PassageTimes(PassageFrom);
            float t = Math.Max(0f, at.Pace.Own(now - PassageAt - StageReward.Seconds(RewardsOf(PassageFrom).Count)));
            return t >= at.Seconds ? -1f : t;
        }

        /// <summary>When the clock of the passage out of milestone <paramref name="from"/> stands at <paramref name="t"/>, in seconds after that was reached (<see cref="PassageAt"/>).</summary>
        public float AfterReached(int from, float t) => StageReward.Seconds(RewardsOf(from).Count) + PassageTimes(from).Pace.Real(t);

        /// <summary>Whether a passage waits: a drop already let fall brings its milestone.</summary>
        public bool PassageComing => Acknowledged + 1 < DropletBoard.Milestones.Count && ReachedAt(Acknowledged) < float.MaxValue;

        /// <summary>Whether the page is the passage's at <paramref name="now"/>: from the milestone reached until the next drop may fall.</summary>
        public bool PassageHolds(float now)
        {
            float t = Passage(now);
            return t >= 0f ? t < PassageTimes(PassageFrom).Taps : Acknowledged + 1 < DropletBoard.Milestones.Count && ShownStage(now) > Acknowledged;
        }

        /// <summary>
        /// Whether the milestone on stands reached on the bar: between milestones as the first of its rewards comes off its checkpoint, the last one
        /// as the count crosses it. Drops that count on past it reach nothing before its passage has played.
        /// </summary>
        public bool ReachedOnBar(float now) =>
            ShownStage(now) > Acknowledged && (Acknowledged + 1 >= DropletBoard.Milestones.Count || (PassageFrom == Acknowledged && now - PassageAt >= StageReward.OutAt));

        /// <summary>How long the bar's window needs to scroll on (<see cref="SlingshotPhysicsCheckpoints.Offset"/>), and more: it has, out of sight, once the glass is wiped.</summary>
        private const float ScrolledBy = 3f;

        /// <summary>Begins the passage once a milestone with another after it is reached (and the one before it is over), and brings the next milestone on once the page is covered (the page's clock).
        /// While something lies over the page (<paramref name="covered"/>: a popup, the explainer) one that has not begun waits, as the last chest does (<see cref="ChestEnd.Hold"/>), so
        /// that the reward won and the next one are seen; one that is on goes on.</summary>
        public void Pass(float now, bool covered = false)
        {
            while (true)
            {
                if (PassageFrom == Acknowledged && PassageAt >= 0f)
                {
                    float on = PassageAt + AfterReached(PassageFrom, PassageTimes(PassageFrom).Covered);
                    if (now < on)
                    {
                        return;
                    }

                    Acknowledged++;
                    StageAt = on - ScrolledBy;
                    continue;
                }

                float free = Math.Max(_heldTo, PassageFrom < 0 ? 0f : PassageAt + AfterReached(PassageFrom, PassageTimes(PassageFrom).Seconds));
                if (!PassageComing || now < free || now < ReachedAt(Acknowledged))
                {
                    return;
                }

                if (covered)
                {
                    _heldTo = now + HeldFor;
                    return;
                }

                PassageAt = Math.Max(free, ReachedAt(Acknowledged));
                PassageFrom = Acknowledged;
                _passageCue = 0;
            }
        }

        /// <summary>Until when a passage under a popup waits, and how long after the popup has gone it begins.</summary>
        private float _heldTo;

        private const float HeldFor = 0.1f;

        private void EndPassage()
        {
            PassageAt = -1f;
            PassageFrom = -1;
            _heldTo = 0f;
        }

        /// <summary>
        /// The passage's sounds, each once as the clock comes to it; one longer than <paramref name="late"/> past stays silent: what the milestone gave
        /// coming off the bar, the drop touching the glass, the window opening.
        /// </summary>
        public void PassageSounds(float now, float late, Action<SoundCue> play)
        {
            if (PassageAt < 0f)
            {
                return;
            }

            DropletPassageTimes at = PassageTimes(PassageFrom);
            for (float t = now - PassageAt; _passageCue < 3; _passageCue++)
            {
                (float when, SoundCue cue) = _passageCue switch { 0 => (StageReward.OutAt, SoundCue.Key), 1 => (AfterReached(PassageFrom, at.Write), SoundCue.Tap), _ => (AfterReached(PassageFrom, at.Burst), SoundCue.Clear) };
                if (t < when)
                {
                    return;
                }

                if (t < when + late)
                {
                    play(cue);
                }
            }
        }
    }

    /// <summary>
    /// The passage between Droplet Drop's milestones drawn over the page (<see cref="Way"/>, the owner's word of 2026-12-23): the kit says where
    /// everything is, this lays its pictures there. The page draws its own things under it (the bar with its plaque
    /// turning over, the six new drops, the field's leaves); while the glass is misted over only the header's buttons, which work all the time.
    /// </summary>
    public static partial class DropletDropScreen
    {
        /// <summary>The passage's pictures (<see cref="Cells"/>): the misted glass, the sheet, the leaf that wipes it.</summary>
        public static readonly string PassageMist = PainterBase.DecorPrefix + OwnerPictures.DropletPassageMistFile;

        public static readonly string PassageSheet = PainterBase.DecorPrefix + OwnerPictures.DropletPassage;

        public static readonly string PassageLeaf = PainterBase.DecorPrefix + OwnerPictures.DropletPassageLeaf;

        /// <summary>The passage's lettering: the game's titles, a little heavier.</summary>
        private static readonly TextLook PassageLetters = NavigationSkin.TitleLetters with { OutlineEm = 0.080f, ExtrudeEm = 0.05f };

        private static readonly MeshTexture MistPicture = MeshTexture.Sprite(PassageMist), SheetPicture = MeshTexture.Sprite(PassageSheet), LeafPicture = MeshTexture.Sprite(PassageLeaf), GardenPicture = MeshTexture.Sprite(Background);

        /// <summary>The one mesh every layer is laid into.</summary>
        private static readonly DropletPassageMesh Layer = new DropletPassageMesh();

        private static PassageShow? s_show;

        /// <summary>What one passage shows, worked out once: its scene, the rewards with their counts' words, its own words.</summary>
        private sealed class PassageShow
        {
            public PassageShow(IPainter p, DropletDropSession s, DropletDropRegions r, int from)
            {
                float u = p.U(1f);
                (From, Width, Height, Unit, BarTop) = (from, p.Width, p.Height, u, r.Bar.Top);
                Won = s.RewardsOf(from);
                Next = s.RewardsOf(from + 1);
                WonSpot = StageRewardView.Spot(r.Bar, s.Checkpoints, from);
                NextCounts = Counts(Next);
                Written = DropletDropSession.PassageWords(from);
                Words = PlaytestText.T(Next.Count > 1 ? "minigame.passage.next_rewards" : "minigame.next_reward");

                CheckpointTrack track = s.Checkpoints.Track;
                ProgressBarParts parts = ProgressBarLook.Parts(r.Bar, final: true);
                Box Spot(int k, float first) => k >= track.Final ? parts.Final : Box.FromCenter(parts.X(track.At(k, first)), r.Bar.CenterY, parts.Checkpoint, parts.Checkpoint);
                string plaque = SlingshotPhysicsScreen.StageText(from, DropletBoard.Milestones.Count);
                Box label = ProgressBarLook.Plaque(parts, p.MeasureText(plaque, NavigationSkin.Balance, r.Bar.Height * ProgressBarLook.PlaqueShare * ProgressBarLook.PlaqueText / p.U(NavigationSkin.Balance.Size)));
                var lanes = new float[DropletBoard.Lanes];
                for (int i = 0; i < lanes.Length; i++)
                {
                    lanes[i] = DropletDropLook.X(r, i);
                }

                (int Width, int Height) garden = p.SpriteSize(Background) ?? (1440, 2559);
                float cover = Math.Max(p.Width / garden.Width, p.Height / garden.Height);
                var anchors = new DropletPassageAnchors(p.Width, p.Height, u, Box.FromCenter(p.Width / 2f, p.Height / 2f, garden.Width * cover, garden.Height * cover),
                    Spot(from, track.First(from)), Spot(from + 1, track.First(from + 1)), label, lanes, r.HangY - (r.DropHeight * 0.5f), r.DropHeight, r.Timer.Bottom, parts.X(0.5f));
                Scene = new DropletPassageScene(anchors, DropletPassageWriting.Of(Written), Next.Count);
            }

            public int From { get; }

            public float Width { get; }

            public float Height { get; }

            public float Unit { get; }

            public float BarTop { get; }

            public DropletPassageScene Scene { get; }

            /// <summary>The checkpoint reached on the bar (px): what the milestone gave comes off it.</summary>
            public Box WonSpot { get; }

            /// <summary>The rewards won and the next milestone's, those with their counts' words (none for a chest).</summary>
            public IReadOnlyList<SlingshotStage> Won { get; }

            public IReadOnlyList<SlingshotStage> Next { get; }

            public string[] NextCounts { get; }

            /// <summary>"Stage 2", which a drop writes, and "Next reward" ("Next rewards" where there are more).</summary>
            public string Written { get; }

            public string Words { get; }

            private static string[] Counts(IReadOnlyList<SlingshotStage> rewards) =>
                rewards.Select(r => r.Reward == SlingshotRewardKind.Chest ? string.Empty : SlingshotPhysicsScreen.CountText(r)).ToArray();
        }

        /// <summary>The passage's show for the milestone left (made again when the screen's shape or the rewards changed).</summary>
        private static PassageShow Show(IPainter p, DropletDropSession s, DropletDropRegions r, int from)
        {
            PassageShow? show = s_show;
            if (show == null || show.From != from || show.Width != p.Width || show.Height != p.Height || show.Unit != p.U(1f) || show.BarTop != r.Bar.Top
                || show.Won != s.RewardsOf(from) || show.Next != s.RewardsOf(from + 1))
            {
                show = new PassageShow(p, s, r, from);
                s_show = show;
            }

            return show;
        }

        /// <summary>
        /// Asks for the passage's pictures ahead, so that none is read from the disk in the middle of it: once a drop has been let fall toward a
        /// milestone with another after it, on a painter that warms as idle work, which never holds the page's frame; and works the show out
        /// while the drop that brings the milestone is still in the air.
        /// </summary>
        private static void AskForPassage(IPainter p, DropletDropSession s, DropletDropRegions r, float now)
        {
            bool plays = s.Passage(now) >= 0f;
            if (!plays && (s.Game.Runs.Count == 0 || s.Acknowledged + 1 >= DropletBoard.Milestones.Count))
            {
                return;
            }

            int from = plays ? s.PassageFrom : s.Acknowledged;
            if (!plays && p is IPictureWarmer warmer && warmer.WarmsPictures)
            {
                s_warmed = (p, s, from);
                warmer.Warm(s_warm);
            }
            else
            {
                Pictures(p, s, from, icons: false);
            }

            if (plays || s.PassageComing)
            {
                Show(p, s, r, from);
            }
        }

        /// <summary>What the pictures are warmed for, and the asking itself, made once and not every frame.</summary>
        private static (IPainter Painter, DropletDropSession Session, int From) s_warmed;

        private static readonly Action s_warm = () => Pictures(s_warmed.Painter, s_warmed.Session, s_warmed.From, icons: true);

        /// <summary>The passage's own pictures, and with <paramref name="icons"/> (drawn for the warmer, never shown) the rewards' too.</summary>
        private static void Pictures(IPainter p, DropletDropSession s, int from, bool icons)
        {
            p.HasSprite(PassageMist);
            p.HasSprite(PassageSheet);
            p.HasSprite(PassageLeaf);
            p.HasSprite(PainterBase.DecorPrefix + OwnerPictures.CheckRound);
            p.HasSprite(SprigGardenScreen.DigSheet);
            for (int k = from; icons && k <= from + 1; k++)
            {
                foreach (SlingshotStage reward in s.RewardsOf(k))
                {
                    RewardPicture(p, reward, new Box(0f, 0f, p.U(200f), p.U(200f)));
                }
            }
        }

        /// <summary>
        /// The bar's pictures for the moment the leaf uncovers it, asked for while the glass covers it: its fill then has a length it never had,
        /// and nobody draws it under the glass.
        /// </summary>
        private static void WarmBar(IPainter p, DropletDropRegions r, DropletDropSession s, float now)
        {
            if (p is IPictureWarmer warmer && warmer.WarmsPictures)
            {
                s_bar = (p, r, s, now);
                warmer.Warm(s_warmBar);
            }
        }

        private static (IPainter Painter, DropletDropRegions Page, DropletDropSession Session, float Now) s_bar;

        private static readonly Action s_warmBar = () => Progress(s_bar.Painter, s_bar.Page, s_bar.Session, s_bar.Now);

        // ---- The page's own things while a passage plays --------------------------------------------------------------------

        /// <summary>How big checkpoint <paramref name="checkpoint"/>'s count still is as what it gave comes off it (less than none: as the bar has it).</summary>
        private static float PassageCount(DropletDropSession s, float now, int checkpoint) =>
            s.Passage(now) < 0f || checkpoint != s.PassageFrom || s.Acknowledged != checkpoint ? -1f : StageReward.Count(now - s.PassageAt);

        /// <summary>How big the points left stand on the bar: they go with the checkpoint's old count, and are there again, counting up, as the leaf has passed them.</summary>
        private static float PassagePoints(DropletDropSession s, float now)
        {
            float t = s.Passage(now);
            return t < 0f ? 1f : s.Acknowledged == s.PassageFrom ? StageReward.Count(now - s.PassageAt) : s_show == null || s_show.From != s.PassageFrom || t >= s_show.Scene.CountsAt ? 1f : 0f;
        }

        /// <summary>How much of the points left stands on the bar: none from the milestone reached on, then all as they count up behind the leaf.</summary>
        private static float PassageCounted(DropletDropSession s, float now)
        {
            float t = s.Passage(now);
            return t < 0f || s.Acknowledged == s.PassageFrom || s_show == null || s_show.From != s.PassageFrom ? 1f : s_show.Scene.Counted(t);
        }

        /// <summary>How big lane <paramref name="lane"/>'s hanging drop is: gone while it writes, swelling anew as the leaf uncovers the branch.</summary>
        private static float PassageDrop(DropletDropSession s, float now, int lane)
        {
            float t = s.Passage(now);
            return t < 0f || s_show == null || s_show.From != s.PassageFrom ? 1f : s_show.Scene.Hanging(lane, t);
        }

        /// <summary>A leaf of the field shaking the wet off (degrees).</summary>
        private static float PassageShake(DropletDropSession s, float now, Box leaf)
        {
            float t = s.Passage(now);
            return t < 0f || s_show == null || s_show.From != s.PassageFrom ? 0f : s_show.Scene.Shake(leaf.CenterX, leaf.CenterY, t);
        }

        /// <summary>The next checkpoint answering the reward the window showed: a soft light behind it, and its box a little larger.</summary>
        private static Box PassageAnswer(IPainter p, DropletDropSession s, float now, int checkpoint, Box box)
        {
            float t = s.Passage(now);
            if (t < 0f || s_show == null || s_show.From != s.PassageFrom || checkpoint != s.PassageFrom + 1 || s.Acknowledged != checkpoint)
            {
                return box;
            }

            (float light, float scale) = s_show.Scene.Answer(t);
            if (light > 0.004f && p.HasSprite(PassageSheet))
            {
                Layer.Begin(Cells.Width, Cells.Height);
                Layer.Cell(Cells.Soft, box.CenterX, box.CenterY, box.Width * 2.15f, box.Width * 2.15f, 0f, DropletPassageMesh.Tint(C.DropletGlow, 0.90f * light));
                Layer.Cell(Cells.Soft, box.CenterX, box.CenterY, box.Width * 1.5f, box.Width * 1.5f, 0f, DropletPassageMesh.Tint(C.DropletLight, 0.70f * light));
                Lay(p, SheetPicture);
            }

            return Box.FromCenter(box.CenterX, box.CenterY, box.Width * scale, box.Height * scale);
        }

        // ---- The passage itself ---------------------------------------------------------------------------------------------

        /// <summary>The passage over the page at <paramref name="t"/> of its own time.</summary>
        private static void Passage(IPainter p, DropletDropSession s, DropletDropRegions r, float t, float now)
        {
            PassageShow show = Show(p, s, r, s.PassageFrom);
            if (t > 0f)
            {
                p.Mark("ui.minigame.droplet.passage");
                Glass(p, show, t, now);
            }

            StageRewardView.Draw(p, show.Won, now - s.PassageAt, show.WonSpot, RewardPicture);
        }

        /// <summary>The misted glass over the page, what is written and shown on it, and the leaf that wipes it, from the first breath on.</summary>
        private static void Glass(IPainter p, PassageShow show, float t, float now)
        {
            DropletPassageScene scene = show.Scene;
            DropletPassageTimes at = scene.At;
            if (!p.HasSprite(PassageMist) || !p.HasSprite(PassageSheet) || !p.HasSprite(PassageLeaf))
            {
                Plain(p, show, t);
                return;
            }

            if (t >= at.Breath && t < at.Over2)
            {
                scene.Mist(Layer, t);
                Lay(p, MistPicture);
                scene.Water(Layer, t);
                if (t >= at.Write && scene.Written)
                {
                    p.Mark("ui.minigame.droplet.passage.writing");
                }

                Lay(p, SheetPicture);
                if (!scene.Written)
                {
                    float there = Way.Back(Span(t, at.Write, 0.2f), 1.5f) * (1f - Span(t, at.Come, 0.12f));
                    Say(p, show.Written, NavigationSkin.Balance, show.Width / 2f, scene.Places.LineY - (scene.Places.Em * 0.36f), scene.Places.Em * 1.1f, there, show.Width * 0.86f);
                }

                NextRewards(p, show, t);
            }

            // The drop that writes, still swaying as it swells on its branch; and the one that opens the window.
            if (scene.Pen(t, DropletDropLook.Sway(DropletPassageScene.PenLane, now)) is DropletPassageScene.Blob pen)
            {
                scene.PenShade(Layer, t);
                Lay(p, SheetPicture);
                Blob(p, pen);
            }

            if (scene.Falling(t) is DropletPassageScene.Blob falling)
            {
                Blob(p, falling);
            }

            if (t >= at.Come)
            {
                scene.UnderLeaf(Layer, t);
                Lay(p, SheetPicture);
                scene.LeafBlade(Layer, t);
                if (Layer.Count > 0)
                {
                    p.Mark("ui.minigame.droplet.passage.leaf");
                    Lay(p, LeafPicture);
                }

                scene.OverLeaf(Layer, t);
                Lay(p, SheetPicture);
            }
        }

        /// <summary>The next rewards in their clear window, live: the garden through it, its rim, "Next reward", each icon with its count. The leaf wipes them away: the words with its first bow, the window with its second, each cut straight down under it.</summary>
        private static void NextRewards(IPainter p, PassageShow show, float t)
        {
            DropletPassageScene scene = show.Scene;
            float to = scene.WindowTo(t), from = scene.WordsFrom(t);
            if (t < scene.At.Burst - 0.02f || to <= 0f)
            {
                return;
            }

            p.Mark("ui.minigame.droplet.passage.window");
            if (to < show.Width)
            {
                p.PushClip(new Box(0f, 0f, to, show.Height));
            }

            scene.Window(Layer, t);
            Lay(p, GardenPicture);
            scene.Rim(Layer, t);
            Lay(p, SheetPicture);
            for (int i = 0; i < show.Next.Count; i++)
            {
                if (scene.Next(i, t) is not DropletPassageScene.Shown next)
                {
                    continue;
                }

                p.PushRotate(next.Turn, next.X, next.Y);
                float side = next.Side * next.Scale;
                Box box = Box.FromCenter(next.X, next.Y, side, side);
                RewardPicture(p, show.Next[i], box);
                p.PopTransform();
                RewardPlace slot = scene.Slots[i];
                Say(p, show.NextCounts[i], OfferLook.CountType, next.X, next.Y + ((slot.Count.CenterY - slot.Icon.CenterY) * next.Scale), slot.Count.Height, next.Count, slot.Count.Width);
            }

            scene.Shine(Layer, t);
            Lay(p, SheetPicture);
            if (to < show.Width)
            {
                p.PopClip();
            }

            (float y, float scale, float alpha) = scene.Words(t);
            if (from >= show.Width || scale <= 0f)
            {
                return;
            }

            if (from > 0f)
            {
                p.PushClip(new Box(from, 0f, show.Width, show.Height));
            }

            if (alpha < 1f)
            {
                p.PushAlpha(alpha);
            }

            Say(p, show.Words, NavigationSkin.Balance, scene.Places.WindowX, y, DropletPassagePlaces.WordsSize * show.Unit, scale, show.Width * 0.8f);
            if (alpha < 1f)
            {
                p.PopAlpha();
            }

            if (from > 0f)
            {
                p.PopClip();
            }
        }

        /// <summary>A reward as the bar's checkpoint shows it: its icon, or the bar's own chest, shut.</summary>
        private static void RewardPicture(IPainter p, SlingshotStage reward, Box box)
        {
            if (reward.Reward == SlingshotRewardKind.Chest)
            {
                ChestOpeningView.Rest(p, ChestPlan.Droplet.Rig, box);
            }
            else
            {
                SlingshotScreen.RewardIcon(p, reward, box);
            }
        }

        /// <summary>While a picture is missing: a plain pale glass over the page with the passage's words and rewards, and no writing drop and no leaf.</summary>
        private static void Plain(IPainter p, PassageShow show, float t)
        {
            DropletPassageScene scene = show.Scene;
            DropletPassageTimes at = scene.At;
            float there = Span(t, at.Breath, 0.3f) * (1f - Span(t, at.Come, at.Over2 - at.Come));
            if (there <= 0f)
            {
                return;
            }

            p.PushAlpha(there);
            p.FillRect(new Box(0f, 0f, show.Width, show.Height), C.DropletMist);
            p.Mark("ui.minigame.droplet.passage.writing");
            Say(p, show.Written, NavigationSkin.Balance, show.Width / 2f, scene.Places.LineY - (scene.Places.Em * 0.36f), scene.Places.Em * 1.1f, 1f, show.Width * 0.86f);
            Say(p, show.Words, NavigationSkin.Balance, scene.Places.WindowX, scene.Places.WordsY, DropletPassagePlaces.WordsSize * show.Unit, 1f, show.Width * 0.8f);
            for (int i = 0; i < show.Next.Count; i++)
            {
                RewardPlace slot = scene.Slots[i];
                RewardPicture(p, show.Next[i], slot.Icon);
                Say(p, show.NextCounts[i], OfferLook.CountType, slot.Count.CenterX, slot.Count.CenterY, slot.Count.Height, 1f, slot.Count.Width);
            }

            p.PopAlpha();
        }

        private static float Span(float t, float from, float time) => Math.Max(0f, Math.Min(1f, (t - from) / time));

        /// <summary>The layer just made, drawn in one call.</summary>
        private static void Lay(IPainter p, MeshTexture picture)
        {
            if (Layer.Count > 0)
            {
                p.Triangles(picture, Layer.Positions, Layer.Places, Layer.Indices, 0, Layer.Points, 0, Layer.Count, 1f, null, Layer.Tints);
            }
        }

        /// <summary>One of the passage's drops: the owner's, about its anchor.</summary>
        private static void Blob(IPainter p, DropletPassageScene.Blob drop)
        {
            if (drop.Alpha <= 0.004f)
            {
                return;
            }

            float w = drop.Height * DropletDropLook.DropAspect, h = drop.Height;
            if (drop.Alpha < 1f)
            {
                p.PushAlpha(drop.Alpha);
            }

            // Stretched by the painter: a picture keeps its own shape in any box.
            p.PushSquash(drop.Wide, drop.Tall, drop.X, drop.Y);
            DrawDrop(p, new Box(drop.X - (w / 2f), drop.Y - (h * drop.Anchor), drop.X + (w / 2f), drop.Y + (h * (1f - drop.Anchor))), drop.Turn, drop.X, drop.Y);
            p.PopTransform();
            if (drop.Alpha < 1f)
            {
                p.PopAlpha();
            }
        }

        /// <summary>Live words with letters <paramref name="size"/> pixels high about (x, y), one size of them under the scale, smaller where they are wider than <paramref name="widest"/>.</summary>
        private static void Say(IPainter p, string words, TypeStyle type, float x, float y, float size, float scale, float widest)
        {
            if (words.Length == 0 || scale <= 0.01f)
            {
                return;
            }

            p.Mark("font.shop");
            p.PushSquash(scale, scale, x, y);
            p.Text(words, x, y, type, PassageLetters.FillTop, widest, size / p.U(type.Size), PassageLetters);
            p.PopTransform();
        }
    }
}
