using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using Cells = Bloomlings.Client.UI.Design.SprigGardenPassageSheet;
using DigCells = Bloomlings.Client.UI.Design.SprigGardenDigSheet;
using Way = Bloomlings.Client.UI.Design.SprigGardenPassage;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The session's part in the passage between two gardens (<see cref="Way"/>, the owner's word of 2026-12-23): it begins as the last
    /// gem lands on "Find:", and the game goes on to the next garden once, as the earth covers the page, whatever the clock says
    /// when the page is drawn again (closed meanwhile, it comes back to the garden the clock says). After the last garden no passage
    /// plays.
    /// </summary>
    public sealed partial class SprigGardenSession
    {
        private int _passageCue;
        private int _arrived;

        /// <summary>When the passage on (or the last one) began, −1 for none; and the garden it leaves.</summary>
        public float PassageAt { get; private set; } = -1f;

        public int PassageFrom { get; private set; } = -1;

        /// <summary>
        /// The rewards garden <paramref name="stage"/> gives, from its data (<see cref="SlingshotStage.All"/>; the owner's word of 2026-12-23: the
        /// rewards and how many a stage gives can be changed freely, 1 to <see cref="RewardRow.Most"/>): what springs out of its beds once it is
        /// done, and what the sign before it shows.
        /// </summary>
        public IReadOnlyList<SlingshotStage> RewardsOf(int stage) => Checkpoints.Next(stage).Reward.All;

        /// <summary>How many rewards the garden left has won, and how many the sign shows.</summary>
        public int WonRewards => PassageFrom < 0 ? 1 : RewardsOf(PassageFrom).Count;

        private int NextRewards => PassageFrom < 0 ? 1 : RewardsOf(PassageFrom + 1).Count;

        /// <summary>The passage's own time at <paramref name="now"/> (<see cref="Way.Tale"/>), or −1 when none plays.</summary>
        public float Passage(float now)
        {
            float t = PassageAt < 0f || now < PassageAt ? -1f : Way.Tale(now - PassageAt, WonRewards, NextRewards);
            return t >= Way.Seconds ? -1f : t;
        }

        /// <summary>The time on the clock of the last won reward (it lands at <see cref="Way.LandAt"/>, and the check with it): behind the page's by what it comes later than a lone one.</summary>
        public float LastReward(float now) => now - PassageAt - Way.Late(WonRewards);

        /// <summary>How long after what lay over the page is gone a passage it held up begins.</summary>
        private const float HeldFor = 0.1f;

        /// <summary>
        /// Begins the passage once a garden with another after it is done, and brings the next garden on once the earth covers the page (the
        /// page's clock). While something lies over the page (<paramref name="covered"/>: a popup, the explainer) one that has not begun waits, as
        /// the last chest does (<see cref="ChestEnd.Hold"/>), so that the reward won and the next one are seen; the garden's end waits with it, or
        /// the bar would take its check twice. One that is on goes on.
        /// </summary>
        public void Pass(float now, bool covered = false)
        {
            if (Game.StageCleared && ClearedAt >= 0f && Game.Stage + 1 < Game.StageCount && PassageFrom != Game.Stage)
            {
                PassageAt = ClearedAt;
                PassageFrom = Game.Stage;
                _passageCue = 0;
                _arrived = 0;
            }

            if (PassageAt < 0f || PassageFrom != Game.Stage)
            {
                return;
            }

            if (covered && now - PassageAt < HeldFor)
            {
                PassageAt = Math.Max(PassageAt, now + HeldFor);
                ClearedAt = PassageAt;
            }

            if (Way.Tale(now - PassageAt, WonRewards, NextRewards) >= Way.ShutAt)
            {
                float on = PassageAt + Way.Late(WonRewards) + Way.Rest(NextRewards) + Way.StageOnAt;
                Game.NextStage();
                Reset(on);
            }
        }

        private void EndPassage()
        {
            PassageAt = -1f;
            PassageFrom = -1;
        }

        /// <summary>
        /// The passage's sounds in its own time: the last won reward landing on the bar (each before it a small pluck), the earth coming down, a low
        /// rumble from where it is in view that swells to the sign's landing, that landing, which is the blow that is felt, and the
        /// blade's two stabs.
        /// </summary>
        private static readonly (float At, SoundCue Cue)[] PassageCues =
        {
            (Way.LandAt, SoundCue.Key), (Way.SignHitAt - (float)ToneSynth.SlideSeconds, SoundCue.Slide), (Way.SignHitAt, SoundCue.Dig), (Way.StabAt, SoundCue.Dig), (Way.Stab2At, SoundCue.Dig),
        };

        /// <summary>Plays each once as the clock comes to it; one longer than <paramref name="late"/> past stays silent.</summary>
        private void PassageSounds(float now, float late, Action<SoundCue> play)
        {
            if (PassageAt < 0f || now < PassageAt)
            {
                return;
            }

            float since = now - PassageAt;
            for (; _arrived < WonRewards - 1 && since >= Way.LandsAt(_arrived, WonRewards); _arrived++)
            {
                if (since < Way.LandsAt(_arrived, WonRewards) + late)
                {
                    play(SoundCue.Clear);
                }
            }

            float t = Way.Tale(since, WonRewards, NextRewards);
            for (; _passageCue < PassageCues.Length; _passageCue++)
            {
                float past = (_passageCue == 0 ? LastReward(now) : t) - PassageCues[_passageCue].At;
                if (past < 0f)
                {
                    break;
                }

                if (past < late)
                {
                    play(PassageCues[_passageCue].Cue);
                }
            }
        }
    }

    /// <summary>
    /// The passage between Sprig's gardens drawn over the page (<see cref="Way"/>, the owner's word of 2026-12-23): the kit says where
    /// everything is, this lays its pictures there. The page draws the garden the session is on, its bar, its plaque turning over and
    /// its shapes hopping into "Find:"; under the earth only its header, whose buttons work all the time.
    /// </summary>
    public static partial class SprigGardenScreen
    {
        /// <summary>The passage's pictures (<see cref="Cells"/>): the face of the earth, its broken edges (the slide's tongues, the trench's sides), the sheet.</summary>
        public static readonly string PassageEarth = PainterBase.DecorPrefix + OwnerPictures.GardenPassageEarthFile;

        public static readonly string PassageEdges = PainterBase.DecorPrefix + OwnerPictures.GardenPassageEdges;

        public static readonly string PassageSheet = PainterBase.DecorPrefix + OwnerPictures.GardenPassage;

        private static readonly string SignPicture = PainterBase.DecorPrefix + SkinSlices.SignFlowers.Picture;

        private static readonly string DaisyPicture = PainterBase.DecorPrefix + Way.DaisyPicture;

        private static readonly string LeafPicture = PainterBase.DecorPrefix + OwnerPictures.DropletLeaf;

        /// <summary>The sign's lettering: the garden's number and the reward's count as the game's titles, a little heavier; "Next reward" as if burnt into the board.</summary>
        private static readonly TextLook SignLetters = NavigationSkin.TitleLetters with { OutlineEm = 0.085f, ExtrudeEm = 0.07f };

        private static readonly TextLook BoardLetters = new TextLook(C.GardenCarveDeep, C.GardenCarveDeep, C.CreamTop, 0.05f, 0f, 0f);

        private static readonly Box[] PassageBoxes = new Box[4];

        private static readonly PassagePiece[] Pieces = new PassagePiece[Math.Max(4, Way.LipPieces)];

        private static PassageShow? s_show;

        /// <summary>What one passage shows, worked out once: its places, its words, and the next garden's shapes for the plank.</summary>
        private sealed class PassageShow
        {
            public PassageShow(IPainter p, SprigGardenSession s, Box safe, int from)
            {
                float u = p.U(1f);
                (From, Width, Height, Safe, Unit) = (from, p.Width, p.Height, safe, u);
                Stages = s.Game.Stages;
                GardenStage done = s.Game.Stages[from], next = s.Game.Stages[from + 1];
                SprigGardenRegions a = SprigGardenLook.Page(safe, u, done.Width, done.Height, s.Game.FitColumns, s.Game.FitRows);
                SprigGardenRegions b = SprigGardenLook.Page(safe, u, next.Width, next.Height, s.Game.FitColumns, s.Game.FitRows);
                ProgressBarParts bar = ProgressBarLook.Parts(a.Bar);
                float spot = bar.X(s.Checkpoints.Track.At(from, s.Checkpoints.First(from)));
                Scene = new PassageScene(p.Width / u, p.Height / u, Units(b.Board, u), Units(a.Board, u), spot / u, a.Bar.CenterY / u, bar.Checkpoint / u, Units(b.Shovel, u), Units(SprigGardenLook.Tool(b.Shovel).Icon, u));
                Won = s.RewardsOf(from);
                Next = s.RewardsOf(from + 1);
                WonCounts = Counts(Won);
                NextCounts = Counts(Next);
                Number = PlaytestText.F("minigame.garden.number", from + 2);
                Words = PlaytestText.T(Next.Count > 1 ? "minigame.passage.next_rewards" : "minigame.next_reward");
                float words = NextCounts[0].Length == 0 ? 0f : p.MeasureText(NextCounts[0], OfferLook.CountType, RewardRow.LoneLetters(Way.RewardPanel) / OfferLook.CountType.Size) / u;
                Places = RewardRow.Places(Next.Count, Way.RewardPanel, words);
                Blocks = Way.CarvedBlocks(new SprigGardenGame(s.Game.Stages, from + 1).Shapes, out float w, out float h);
                (CarveWidth, CarveHeight) = (w, h);
                Find = PlaytestText.T("minigame.garden.find");
                (FindX, CarveX) = Way.PlankRow(p.MeasureText(Find, NavigationSkin.Balance, Way.FindLetters / NavigationSkin.Balance.Size) / u, w);
                CarveKey = "ui.minigame.garden.passage.carving/" + next.Width + "x" + next.Height + "/" + next.Seed + "/" + string.Join("-", next.Shapes);
                Carve = (pw, ph) => Way.Carved(pw, ph, Blocks, CarveWidth, C.GardenCarveDeep, C.GardenCarve, C.GardenCarveLight);
            }

            public int From { get; }

            public float Width { get; }

            public float Height { get; }

            public Box Safe { get; }

            public float Unit { get; }

            public IReadOnlyList<GardenStage> Stages { get; }

            public PassageScene Scene { get; }

            /// <summary>The rewards won and the next garden's, each with its count's words (none for a chest).</summary>
            public IReadOnlyList<SlingshotStage> Won { get; }

            public IReadOnlyList<SlingshotStage> Next { get; }

            public string[] WonCounts { get; }

            public string[] NextCounts { get; }

            /// <summary>The next rewards' places on the board, from its middle.</summary>
            public RewardPlace[] Places { get; }

            /// <summary>"Garden 2", and "Next reward" or "Next rewards".</summary>
            public string Number { get; }

            public string Words { get; }

            /// <summary>The page's own "Find:", before the shapes on the small plank, and where the two are from its middle.</summary>
            public string Find { get; }

            public float FindX { get; }

            public float CarveX { get; }

            public Box[] Blocks { get; }

            public float CarveWidth { get; }

            public float CarveHeight { get; }

            public string CarveKey { get; }

            public Func<int, int, byte[]> Carve { get; }

            private static string[] Counts(IReadOnlyList<SlingshotStage> rewards) =>
                rewards.Select(r => r.Reward == SlingshotRewardKind.Chest ? string.Empty : SlingshotPhysicsScreen.CountText(r)).ToArray();

            private static Box Units(Box b, float u) => new Box(b.Left / u, b.Top / u, b.Right / u, b.Bottom / u);
        }

        /// <summary>The passage's show for the garden left (made again when the screen's shape, the gardens or their rewards changed), its carving and its rewards' pictures asked for ahead.</summary>
        private static PassageShow Show(IPainter p, SprigGardenSession s, Box safe)
        {
            PassageShow? show = s_show;
            if (show == null || show.From != s.PassageFrom || show.Width != p.Width || show.Height != p.Height || show.Unit != p.U(1f) || show.Safe.Top != safe.Top || show.Safe.Bottom != safe.Bottom
                || show.Stages != s.Game.Stages || show.Won != s.RewardsOf(s.PassageFrom) || show.Next != s.RewardsOf(s.PassageFrom + 1))
            {
                show = new PassageShow(p, s, safe, s.PassageFrom);
                s_show = show;
                WarmShow(p, show);
            }

            return show;
        }

        /// <summary>The places of the passage out of garden <paramref name="from"/> on this screen, for the preview's measures.</summary>
        public static PassageScene PassagePlaces(IPainter p, SprigGardenSession s, int from) => new PassageShow(p, s, ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), from).Scene;

        private static void WarmShow(IPainter p, PassageShow show)
        {
            if (p is IPictureWarmer warmer && warmer.WarmsPictures)
            {
                warmer.Warm(() =>
                {
                    p.Picture(show.CarveKey, CarveBox(show), show.Carve);
                    Box box = Box.FromCenter(0f, 0f, show.Scene.SpotSize * show.Unit, show.Scene.SpotSize * show.Unit);
                    foreach (SlingshotStage reward in show.Won.Concat(show.Next))
                    {
                        RewardPicture(p, reward, box);
                    }
                });
            }
        }

        /// <summary>
        /// Asks for the passage's pictures ahead, so that none is read from the disk in the middle of it: once the garden's first shape is
        /// found, as idle work the page never waits for; from the last dig on as its own, the show worked out while the last gems fly.
        /// Before that, and in the last garden, which has no passage, they take no memory.
        /// </summary>
        private static void AskForPassage(IPainter p, SprigGardenSession s, Box safe, float now)
        {
            bool plays = s.PassageAt >= 0f && (now < s.PassageAt || s.Passage(now) >= 0f);
            if (plays)
            {
                PassagePictures(p);
                Show(p, s, safe);
            }
            else if (s.Game.FoundOrder.Count > 0 && s.Game.Stage + 1 < s.Game.StageCount)
            {
                if (p is IPictureWarmer warmer && warmer.WarmsPictures)
                {
                    s_warmed = p;
                    warmer.Warm(s_warm);
                }
                else
                {
                    PassagePictures(p);
                }
            }
        }

        /// <summary>The painter the pictures are warmed on, and the asking itself, made once and not every frame.</summary>
        private static IPainter? s_warmed;

        private static readonly Action s_warm = () => PassagePictures(s_warmed!);

        /// <summary>
        /// While the earth covers the page nobody draws it, but its pictures stay asked for, and the next garden's are: neither a small phone's
        /// budget nor a call to free memory may drop one, for the first bite would wait for it, and the trench never stands still.
        /// </summary>
        private static void AskForPage(IPainter p, DesignApp app)
        {
            if (p is IPictureWarmer warmer && warmer.WarmsPictures)
            {
                (s_warmed, s_page) = (p, app);
                warmer.Warm(s_warmPage);
            }
        }

        private static DesignApp? s_page;

        private static readonly Action s_warmPage = () => Page(s_warmed!, s_page!);

        private static void PassagePictures(IPainter p)
        {
            p.HasSprite(PassageEarth);
            p.HasSprite(PassageEdges);
            p.HasSprite(PassageSheet);
            p.HasSprite(SignPicture);
            p.HasSprite(DaisyPicture);
            p.HasSprite(LeafPicture);
        }

        /// <summary>The passage over the page at <paramref name="t"/> of its own time.</summary>
        private static void Passage(IPainter p, SprigGardenSession s, Box safe, float t, float now)
        {
            PassageShow show = Show(p, s, safe);
            PassageScene scene = show.Scene;
            float u = show.Unit, since = now - s.PassageAt;
            int won = show.Won.Count;
            p.Mark("ui.minigame.garden.passage");
            bool shut = Way.Shut(t), before = t < Way.BiteAt;
            if (before)
            {
                if (t >= Way.SlideAt)
                {
                    Face(p, scene, null, t, u);
                    if (shut)
                    {
                        for (int i = 0; i < Way.CrystalLights; i++)
                        {
                            LayDig(p, DigCells.Glint, Way.CrystalLight(scene, i, t), u);
                        }
                    }

                    Slide(p, scene, t, u);
                    LayDig(p, DigCells.Cracks, Way.Cracks(scene, t), u);
                }

                Sign(p, show, t);
                Beetle(p, scene, t, u);
                Lay(p, Cells.Heap, Way.Heap(scene, t), u);
                Sprouts(p, scene, t, u, onTheBulge: false);
            }
            else if (Way.Hole(scene, t) is Box hole)
            {
                Face(p, scene, hole, t, u);
                LayPieces(p, PassageSheet, Way.HeapLeft(scene, hole, t, Pieces), u);
                LayPieces(p, PassageEdges, Way.Lips(scene, hole, t, Pieces), u);
                for (int i = 0; i < Way.JointClods; i++)
                {
                    Lay(p, Cells.Turves[Way.JointKind(i)], Way.Joint(scene, i, t), u);
                }

                Lay(p, Cells.Heap, Way.HeapBursts(scene, t), u);
                Beetle(p, scene, t, u);
                for (int i = 0; i < Way.LooseClods; i++)
                {
                    Lay(p, Cells.Turves[Way.LooseKind(i)], Way.Loose(scene, i, t), u);
                }
            }

            for (int i = 0; i < scene.Puffs.Length; i++)
            {
                Lay(p, Cells.Puff, Way.Puff(scene, i, t), u);
            }

            if (!before)
            {
                Sprouts(p, scene, t, u, onTheBulge: false);
                Sign(p, show, t);
            }

            Digger(p, scene, t, u);
            if (Way.OverCard(scene, t))
            {
                ShovelCount(p, new Box(scene.Card.Left * u, scene.Card.Top * u, scene.Card.Right * u, scene.Card.Bottom * u), s.Game);
            }

            Sprouts(p, scene, t, u, onTheBulge: true);
            for (int i = 0; i < Way.ThrownClods; i++)
            {
                Lay(p, Cells.Turves[Way.ThrownKind(i)], Way.ThrownClod(scene, i, t), u);
            }

            for (int i = 0; i < scene.Leaves.Length; i++)
            {
                LayPicture(p, LeafPicture, 256f, 180f, 128f, 90f, Way.Leaf(scene, i, t), u);
            }

            for (int i = 0; i < scene.Crumbs.Length; i++)
            {
                LayDig(p, DigCells.Crumbs[scene.Crumbs[i].Kind], Way.Crumb(scene, i, t), u);
            }

            // The stars behind the rewards: none lies over a count.
            for (int i = 0; i < Way.Stars; i++)
            {
                LayDig(p, DigCells.Glint, Way.Star(scene, i, since, won), u);
            }

            for (int i = 0; i < won; i++)
            {
                WonReward(p, show, i, since);
            }

            for (int i = 0; i < Way.CardStars; i++)
            {
                LayDig(p, DigCells.Glint, Way.CardStar(scene, i, t), u);
            }
        }

        /// <summary>
        /// The face of the earth, all over the screen or round the trench, cut at its picture's whole pixels (each box a pixel over its
        /// neighbours, one earth over the same earth), so no seam shows between them. While the slide comes down it ends at its foot.
        /// </summary>
        private static void Face(IPainter p, PassageScene scene, Box? hole, float t, float u)
        {
            int n = Way.FaceBoxes(scene, hole, PassageBoxes);
            (float left, float top, float k) = Way.Face(scene, t);
            bool picture = p.HasSprite(PassageEarth);
            for (int i = 0; i < n; i++)
            {
                Box b = PassageBoxes[i];
                float l = Math.Max(0f, (float)Math.Floor((b.Left - left) / k)), r = Math.Min(Cells.EarthWidth, (float)Math.Ceiling((b.Right - left) / k));
                float a = Math.Max(0f, (float)Math.Floor((b.Top - top) / k)), z = Math.Min(Cells.EarthHeight, (float)Math.Ceiling((b.Bottom - top) / k));
                if (r <= l || z <= a)
                {
                    continue;
                }

                var to = new Box((left + (l * k)) * u, (top + (a * k)) * u, (left + (r * k)) * u, (top + (z * k)) * u);
                if (picture)
                {
                    p.SpritePart(PassageEarth, new Box(l, a, r, z), to);
                }
                else
                {
                    p.FillRect(to, C.GardenEarth);
                }
            }
        }

        /// <summary>The slide's front over its face: the two ragged tongues, what rolls down over them, and the clods tumbling on ahead over the page.</summary>
        private static void Slide(IPainter p, PassageScene scene, float t, float u)
        {
            if (p.HasSprite(PassageEdges))
            {
                Lay(p, Cells.SlideRight, Way.Tongue(scene, true, t), u, 0f, PassageEdges);
                Lay(p, Cells.SlideLeft, Way.Tongue(scene, false, t), u, 0f, PassageEdges);
            }

            for (int i = 0; i < scene.Rolls.Length; i++)
            {
                Lay(p, Cells.Turves[scene.Rolls[i].Kind], Way.Roll(scene, i, t), u);
            }

            for (int i = 0; i < scene.Ahead.Length; i++)
            {
                (PassagePose clod, PassagePose shade) = Way.Ahead(scene, i, t);
                LayDig(p, DigCells.Shade, shade, u);
                Lay(p, Cells.Turves[scene.Ahead[i].Kind], clod, u);
            }
        }

        /// <summary>The green beetle: its far legs, its body, its near ones.</summary>
        private static void Beetle(IPainter p, PassageScene scene, float t, float u)
        {
            for (int leg = 0; leg < Way.BeetleLegs; leg++)
            {
                if (leg == Way.BeetleLegs / 2)
                {
                    Lay(p, Cells.Beetle, Way.Beetle(scene, -1, t), u);
                }

                Lay(p, Cells.Leg, Way.Beetle(scene, leg, t), u);
            }
        }

        /// <summary>The sprouts and the owner's daisy on the fresh earth; the one by the blade in front of it and of the earth it pushes up.</summary>
        private static void Sprouts(IPainter p, PassageScene scene, float t, float u, bool onTheBulge)
        {
            for (int i = 0; i < Way.Sprouts; i++)
            {
                if ((i == Way.OnTheBulge) != onTheBulge)
                {
                    continue;
                }

                LayDig(p, DigCells.Shade, Way.SproutShade(scene, i, t), u);
                PassagePose at = Way.Sprout(scene, i, t);
                if (i == Way.Daisy)
                {
                    LayPicture(p, DaisyPicture, 267f, 378f, 133.5f, 372f, at, u);
                }
                else
                {
                    Lay(p, i == 0 ? Cells.Sprout1 : Cells.Sprout2, at, u);
                }
            }
        }

        /// <summary>
        /// The trowel and its shade. In the earth only the part of it above the ground is drawn (its picture stands upright, so that is
        /// the picture's top, cut straight), and the welt of earth it pushes up lies over the cut.
        /// </summary>
        private static void Digger(IPainter p, PassageScene scene, float t, float u)
        {
            PassageTrowel blade = Way.Trowel(scene, t);
            if (blade.Shows)
            {
                p.Mark("ui.minigame.garden.passage.trowel");
                (float jx, float jy) = Way.Jolt(t);
                float cut = blade.Depth / blade.Size, high = blade.Height;
                Lay(p, Cells.TrowelShade, new PassagePose(blade.X + jx + ((20f + (high * 0.5f)) * Math.Min(1f, blade.Size * 1.4f)), blade.Y + jy + ((24f + high) * Math.Min(1f, blade.Size * 1.6f)), blade.Size, blade.Size, blade.Lean, 0.85f),
                    u, cut > 0f ? Cells.TrowelShade.Source.Height - Cells.TrowelShade.AnchorY + (cut / Cells.TrowelShade.Scale) : 0f);
                Lay(p, Cells.Trowel, new PassagePose(blade.X + jx, blade.Y + jy, blade.Size, blade.Size, blade.Lean), u, cut);
            }

            Lay(p, Cells.Welt, Way.Welt(scene, false, t), u);
            Lay(p, Cells.Welt, Way.Welt(scene, true, t), u);
        }

        /// <summary>
        /// The sign: its post, the small plank with "Find:" and the next garden's shapes carved in it, the board with "Next reward", the reward and its
        /// count (the wooden sprout chest for the last garden), and the owner's flowered plank with the garden's number, its flowers swaying.
        /// </summary>
        private static void Sign(IPainter p, PassageShow show, float t)
        {
            PassageScene scene = show.Scene;
            PassageSign sign = Way.Sign(scene, t);
            if (!sign.Shows)
            {
                return;
            }

            float u = show.Unit, drop = sign.Drop;
            p.Mark("ui.minigame.garden.passage.sign");
            LayDig(p, DigCells.Shade, Way.SignShade(scene, t), u);
            Lay(p, Cells.SignPost, sign.Part(0f, Way.PostY, 0f), u);
            Lay(p, Cells.SignPlank, sign.SmallPlank, u);
            LayWords(p, show.Find, NavigationSkin.Balance, BoardLetters, Way.FindLetters, sign.OnPlank(show.FindX, 2f), u, Way.FindWidest);
            PassagePose carved = sign.OnPlank(show.CarveX, 4f);
            p.Mark("ui.minigame.garden.passage.carving");
            Begin(p, carved, u);
            p.Picture(show.CarveKey, CarveBox(show).Offset(carved.X * u, carved.Y * u), show.Carve);
            End(p, carved);
            Lay(p, Cells.SignBoard, sign.On(0f, 0f), u);
            LayWords(p, show.Words, NavigationSkin.Balance, BoardLetters, 66f, sign.On(0f, Way.NextY), u);
            float light = Math.Min(1f, Way.Reward(t, 0f, chest: false).Scale);
            if (light > 0f && t >= Way.SignHitAt && t < Way.BiteAt)
            {
                LayDig(p, DigCells.Light, sign.On(0f, Way.RewardPanel.CenterY, 0f, 5.4f * light, 3.1f * light, 0.34f), u);
            }

            for (int i = 0; i < show.Next.Count; i++)
            {
                NextReward(p, show, sign, i, t);
            }

            PassagePose title = sign.Part(0f, Way.TitleY + (drop * 0.3f), sign.Title);
            if (p.HasSprite(SignPicture))
            {
                LayPicture(p, SignPicture, Way.TitleWidth, Way.TitleHeight, Way.TitleWidth / 2f, Way.TitleHeight / 2f, Sized(title, Way.TitleScale), u);
            }

            LayWords(p, show.Number, NavigationSkin.Balance, SignLetters, 122f, sign.Part(0f, Way.TitleY - 4f + (drop * 0.3f), sign.Title), u, 640f);
            float flowers = Way.TitleY + ((Way.FlowerY - (Way.TitleHeight / 2f)) * Way.TitleScale) + (drop * 0.3f);
            Lay(p, Cells.FlowerLeft, sign.Part((Way.FlowerLeftX - (Way.TitleWidth / 2f)) * Way.TitleScale, flowers, sign.FlowerLeft, 0f, Way.TitleScale * 1.05f), u);
            Lay(p, Cells.FlowerRight, sign.Part((Way.FlowerRightX - (Way.TitleWidth / 2f)) * Way.TitleScale, flowers, sign.FlowerRight, 0f, Way.TitleScale * 1.05f), u);
        }

        /// <summary>A reward's picture in <paramref name="box"/>, won or on the sign: a chest the page's, the others the game's icons.</summary>
        private static void RewardPicture(IPainter p, SlingshotStage reward, Box box)
        {
            if (reward.Reward == SlingshotRewardKind.Chest)
            {
                ChestPicture(p, box);
            }
            else
            {
                SlingshotScreen.RewardIcon(p, reward, box);
            }
        }

        /// <summary>The page's chest, closed, as big as <paramref name="box"/> lets it be: the owner's wooden sprout chest in the passage's sheet.</summary>
        private static void ChestPicture(IPainter p, Box box)
        {
            Box cell = Cells.Chest.Source;
            float k = Math.Min(box.Width / cell.Width, box.Height / cell.Height);
            p.SpritePart(PassageSheet, cell, Box.FromCenter(box.CenterX, box.CenterY, cell.Width * k, cell.Height * k));
        }

        /// <summary>Next reward <paramref name="i"/> in its place on the board: a chest the page's chest, whatever garden gives it, the others the game's icons with their counts, all drawn live.</summary>
        private static void NextReward(IPainter p, PassageShow show, PassageSign sign, int i, float t)
        {
            float u = show.Unit, late = Way.RewardLate(i, show.Next.Count);
            bool chest = show.Next[i].Reward == SlingshotRewardKind.Chest;
            (float size, float turn) = Way.Reward(t, late, chest);
            if (size <= 0f)
            {
                return;
            }

            Box icon = show.Places[i].Icon, count = show.Places[i].Count;
            float share = icon.Height / Way.RewardPanel.Height, full = Math.Min(1f, size) * share, foot = icon.CenterY + (icon.Height * (chest ? 0.5f : 0.47f));
            LayDig(p, DigCells.Shade, sign.On(icon.CenterX + (4f * share), foot, 0f, 3.1f * full, 0.42f * full, 0.42f), u);
            // A chest has no count under it: its picture, with its own shade, a little over its box.
            float over = chest ? 1.02f : 1f;
            PassagePose at = sign.On(icon.CenterX, icon.CenterY, turn, size);
            Begin(p, at, u);
            RewardPicture(p, show.Next[i], Box.FromCenter(at.X * u, at.Y * u, icon.Width * over * u, icon.Height * over * u));
            End(p, at);
            if (chest)
            {
                return;
            }

            (float pop, float own) = Way.Reward(t, late, chest, count: true);
            LayWords(p, show.NextCounts[i], OfferLook.CountType, SignLetters, count.Height, sign.On(count.CenterX, count.CenterY, own, pop), u, count.Width);
        }

        /// <summary>Won reward <paramref name="i"/>, out of the beds and into the garden's checkpoint, its count over its foot as on the bar; <paramref name="t"/> in seconds after the last gem.</summary>
        private static void WonReward(IPainter p, PassageShow show, int i, float t)
        {
            PassagePose at = Way.Won(show.Scene, t, i, show.Won.Count);
            if (!at.Shows)
            {
                return;
            }

            p.Mark("ui.minigame.garden.passage.reward");
            float u = show.Unit, side = show.Scene.SpotSize * u;
            (PassagePose shade, PassagePose light) = Way.WonGround(show.Scene, t, i, show.Won.Count);
            LayDig(p, DigCells.Shade, shade, u);
            LayDig(p, DigCells.Light, light, u);
            Begin(p, at, u);
            RewardPicture(p, show.Won[i], Box.FromCenter(at.X * u, at.Y * u, side, side));
            float count = Way.WonCount(t, i, show.Won.Count);
            if (count > 0f && show.WonCounts[i].Length > 0)
            {
                float y = (at.Y * u) + (side * 0.4f);
                p.PushSquash(count, count, at.X * u, y);
                p.Mark("font.shop");
                p.Text(show.WonCounts[i], at.X * u, y, OfferLook.CountType, SignLetters.FillTop, side * (show.Won.Count > 1 ? 1f : 1.5f), side * 0.46f / p.U(OfferLook.CountType.Size), SignLetters);
                p.PopTransform();
            }

            End(p, at);
        }

        /// <summary>The glow behind the garden's checkpoint as its rewards land in it, <paramref name="t"/> seconds after the last gem: under the icon the bar draws next.</summary>
        private static void LandingGlow(IPainter p, float t)
        {
            if (s_show is PassageShow show)
            {
                for (int i = 0; i < show.Won.Count; i++)
                {
                    PassagePose glow = Way.Flash(show.Scene, t, i, show.Won.Count);
                    LayDig(p, DigCells.Light, glow, show.Unit);
                    LayDig(p, DigCells.Light, Sized(glow, 0.7f), show.Unit);
                }
            }
        }

        /// <summary>
        /// Draws shape <paramref name="i"/>'s silhouette hopping into "Find:" as the next garden shows (nothing before it comes); false once it
        /// stands, and when no passage plays: the panel draws it then.
        /// </summary>
        private static bool Hopping(IPainter p, SprigGardenSession s, float now, int i, int count, Box[] blocks)
        {
            float t = s.Passage(now);
            if (t < 0f || s.PassageFrom == s.Game.Stage || t >= Way.ShapeAt(i, count) + Way.ShapeFor)
            {
                return false;
            }

            (float rise, float across, float down, float turn) = Way.Shape(t, i, count);
            if (across <= 0f)
            {
                return true;
            }

            float left = float.MaxValue, right = 0f, foot = 0f;
            foreach (Box b in blocks)
            {
                left = Math.Min(left, b.Left);
                right = Math.Max(right, b.Right);
                foot = Math.Max(foot, b.Bottom);
            }

            float cx = (left + right) / 2f;
            p.PushTransform(0f, -p.U(rise), 1f, 0f, 0f);
            p.PushRotate(turn, cx, foot);
            p.PushSquash(across, down, cx, foot);
            Silhouette(p, blocks);
            p.PopTransform();
            p.PopTransform();
            p.PopTransform();
            return true;
        }

        // ---- Laying a picture at its pose -----------------------------------------------------------------------------------

        private static Box CarveBox(PassageShow show) => Box.FromCenter(0f, 0f, show.CarveWidth * show.Unit, show.CarveHeight * show.Unit);

        private static PassagePose Sized(PassagePose at, float k) => new PassagePose(at.X, at.Y, at.ScaleX * k, at.ScaleY * k, at.Turn, at.Alpha);

        /// <summary>A cell of the passage's sheet (or of <paramref name="picture"/>), its anchor at the pose's place; <paramref name="cut"/> of its own pixels at its foot left out (whole ones), and nothing of it off the screen.</summary>
        private static void Lay(IPainter p, PassageCell cell, PassagePose at, float u, float cut = 0f, string? picture = null)
        {
            float rows = cell.Source.Height - (float)Math.Round(Math.Max(0f, cut));
            if (!at.Shows || rows < 1f)
            {
                return;
            }

            float kx = at.ScaleX * cell.Scale * u, ky = at.ScaleY * cell.Scale * u, x = at.X * u, y = at.Y * u;
            Box s = cell.Source;
            float reach = Math.Max(s.Width * Math.Abs(kx), s.Height * Math.Abs(ky)) * 1.5f;
            if (x + reach < 0f || y + reach < 0f || x - reach > p.Width || y - reach > p.Height)
            {
                return;
            }

            // A picture turned the other way (the beetle runs back) is flipped by the painter's own scale: its box never has its right before its left.
            bool flip = kx < 0f;
            kx = Math.Abs(kx);
            Turn(p, at, x, y);
            if (flip)
            {
                p.PushSquash(-1f, 1f, x, y);
            }

            p.SpritePart(picture ?? PassageSheet, new Box(s.Left, s.Top, s.Right, s.Top + rows), new Box(x - (cell.AnchorX * kx), y - (cell.AnchorY * ky), x + ((s.Width - cell.AnchorX) * kx), y + ((rows - cell.AnchorY) * ky)));
            if (flip)
            {
                p.PopTransform();
            }

            Unturn(p, at);
        }

        /// <summary>The first <paramref name="count"/> of <see cref="Pieces"/>, straight pieces of <paramref name="picture"/>.</summary>
        private static void LayPieces(IPainter p, string picture, int count, float u)
        {
            if (!p.HasSprite(picture))
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Box to = Pieces[i].To;
                p.SpritePart(picture, Pieces[i].Source, new Box(to.Left * u, to.Top * u, to.Right * u, to.Bottom * u));
            }
        }

        /// <summary>A cell of the digging's sheet (a glint, a shade, a light, the cracks, a crumb), its middle at the pose's place.</summary>
        private static void LayDig(IPainter p, Box cell, PassagePose at, float u)
        {
            if (!at.Shows)
            {
                return;
            }

            float x = at.X * u, y = at.Y * u;
            Turn(p, at, x, y);
            p.SpritePart(DigSheet, cell, Box.FromCenter(x, y, cell.Width * at.ScaleX * u, cell.Height * at.ScaleY * u));
            Unturn(p, at);
        }

        /// <summary>A whole picture of <paramref name="width"/> × <paramref name="height"/> units at scale 1, its anchor at the pose's place.</summary>
        private static void LayPicture(IPainter p, string name, float width, float height, float anchorX, float anchorY, PassagePose at, float u)
        {
            if (!at.Shows)
            {
                return;
            }

            float x = at.X * u, y = at.Y * u;
            Begin(p, at, u);
            p.Sprite(name, new Box(x - (anchorX * u), y - (anchorY * u), x + ((width - anchorX) * u), y + ((height - anchorY) * u)));
            End(p, at);
        }

        /// <summary>Words of <paramref name="size"/> units' letters, their middle at the pose's place, shrunk to <paramref name="widest"/> units where they are longer (0: any): one size of them under the pose's scale.</summary>
        private static void LayWords(IPainter p, string words, TypeStyle type, TextLook look, float size, PassagePose at, float u, float widest = 0f)
        {
            if (!at.Shows)
            {
                return;
            }

            p.Mark("font.shop");
            Begin(p, at, u);
            p.Text(words, at.X * u, at.Y * u, type, look.FillTop, widest * u, size / type.Size, look);
            End(p, at);
        }

        /// <summary>The pose's alpha, turn and scale about its place on the painter, until <see cref="End(IPainter, PassagePose)"/>.</summary>
        private static void Begin(IPainter p, PassagePose at, float u)
        {
            Turn(p, at, at.X * u, at.Y * u);
            p.PushSquash(at.ScaleX, at.ScaleY, at.X * u, at.Y * u);
        }

        private static void End(IPainter p, PassagePose at)
        {
            p.PopTransform();
            Unturn(p, at);
        }

        private static void Turn(IPainter p, PassagePose at, float x, float y)
        {
            if (at.Alpha < 1f)
            {
                p.PushAlpha(at.Alpha);
            }

            if (at.Turn != 0f)
            {
                p.PushRotate(at.Turn, x, y);
            }
        }

        private static void Unturn(IPainter p, PassagePose at)
        {
            if (at.Turn != 0f)
            {
                p.PopTransform();
            }

            if (at.Alpha < 1f)
            {
                p.PopAlpha();
            }
        }
    }
}
