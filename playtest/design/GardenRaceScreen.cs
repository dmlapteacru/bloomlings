using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Garden Race in the playtest (the owner's GardenRace_Unity_Assets.zip of 2026-12-20): the kit's <see cref="GardenRaceGame"/>,
    /// kept in the data folder (<c>garden-race.txt</c>, written whole and swapped in with a <c>.bak</c>, as Treasure Trail's). The
    /// prototype has no server, so a race starts at the first open and the others' play is simulated from its seed; once its two
    /// hours are over the result waits (the prize of places 1 to 3 credited once through the save's grant ledger,
    /// <see cref="EventRewards"/>), then the next race starts. A won level's snails come with the win's hand-out on Home; a level
    /// of the main run ended without a win (restarted or left after a tap) ends the streak.
    /// </summary>
    public sealed class GardenRaceSession
    {
        /// <summary>The state's file in the data folder.</summary>
        public const string FileName = "garden-race.txt";

        /// <summary>The race's id prefix.</summary>
        public const string RacePrefix = "garden-race.";

        /// <summary>The prototype's test: a tap on the timer moves the race this far on.</summary>
        public static readonly TimeSpan TestSkip = TimeSpan.FromMinutes(15);

        private readonly string? _folder;
        private readonly Dictionary<int, (float FromX, float FromY, float ToX, float ToY, float At)> _moves = new Dictionary<int, (float, float, float, float, float)>();
        private DesignApp? _app;
        private int _timerSeconds = -1;
        private string _timerText = string.Empty, _bubbleText = string.Empty;
        private int[]? _lanes;
        private string? _lanesOf, _ridersOf;
        private string[]? _riders;

        private readonly string _file, _prefix;

        /// <summary>
        /// The race kept in <paramref name="folder"/>'s <paramref name="file"/>, its ids <paramref name="prefix"/> and a number
        /// (Garden Race's by default; Balloon Battle runs the same race in its own file, <see cref="BalloonBattleSession"/>).
        /// </summary>
        public GardenRaceSession(string? folder, string file = FileName, string prefix = RacePrefix)
        {
            _folder = folder;
            _file = file;
            _prefix = prefix;
            string[]? lines = folder == null ? null : Read(Path.Combine(folder, file)) ?? Read(Path.Combine(folder, file + ".bak"));
            Game = lines != null ? GardenRaceGame.Parse(lines) : null;
        }

        /// <summary>The race, or null before the first open.</summary>
        public GardenRaceGame? Game { get; private set; }

        /// <summary>The chest whose tooltip is open (0 to 2), or −1.</summary>
        public int Tip { get; private set; } = -1;

        /// <summary>When the test failed writes (the preview's broken disk).</summary>
        public bool FailWrites { get; set; }

        /// <summary>Ties the session to the app (its rewards, sound and clock).</summary>
        public void Attach(DesignApp app) => _app = app;

        /// <summary>The race at <paramref name="localNow"/>: started now when there is none, the next one once the last was closed.</summary>
        public GardenRaceGame Ensure(DateTime localNow)
        {
            if (Game == null || Game.Claimed)
            {
                NewRace(localNow);
            }

            return Game!;
        }

        /// <summary>A new race starting at <paramref name="localNow"/> (the next id, a clean state).</summary>
        public void NewRace(DateTime localNow)
        {
            int n = 0;
            if (Game != null && Game.RaceId.StartsWith(_prefix, StringComparison.Ordinal))
            {
                int.TryParse(Game.RaceId.Substring(_prefix.Length), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out n);
            }

            string id = _prefix + (n + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
            Game = new GardenRaceGame(id, TreasureTrailSession.Seed(id), localNow.ToUniversalTime().Ticks);
            _moves.Clear();
            Tip = -1;
            Save();
        }

        /// <summary>A won level's snails (<paramref name="tokens"/>: 1 Normal, 2 Hard, 3 Super Hard, times the streak's multiplier); returns them.</summary>
        public int Win(int tokens, DateTime localNow)
        {
            GardenRaceGame g = Ensure(localNow);
            int snails = g.Win(tokens, localNow.ToUniversalTime());
            if (snails > 0)
            {
                Save();
            }

            return snails;
        }

        /// <summary>A lost level: the streak ends (the snails stay).</summary>
        public void Lose()
        {
            if (Game != null && !Game.Claimed && Game.Lose())
            {
                Save();
            }
        }

        /// <summary>Whether the race's result waits (its two hours over, not closed yet).</summary>
        public bool ResultWaits(DateTime localNow) => Game != null && !Game.Claimed && Game.Over(localNow.ToUniversalTime());

        /// <summary>
        /// Takes the result: the prize of places 1 to 3 credited once under its key (a server economy pays none yet), the race closed
        /// and the next one started. False while the credit could not be written (the save keeps it; the next tap finds its entry).
        /// </summary>
        public bool TakeResult(DateTime localNow)
        {
            if (Game == null || _app == null || !ResultWaits(localNow))
            {
                return false;
            }

            int place = Game.Place(localNow.ToUniversalTime());
            if (GardenRacePlan.Prize(place) is GardenRacePrize prize)
            {
                string key = Game.PrizeKey(_app.Meta.Save.LocalPlayerId);
                try
                {
                    _app.Meta.Events.Credit(key, key, prize.Coins, prize.Boosters, null);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    _app.HomeToast(PlaytestText.T("gardenrace.not_saved"));
                    return false;
                }

                _app.Sound.Play(SoundCue.Win);
            }

            Game.Claim();
            Save();
            NewRace(localNow);
            return true;
        }

        /// <summary>The prototype's test: the race moved <see cref="TestSkip"/> on (its start set back).</summary>
        public void Skip()
        {
            if (Game == null)
            {
                return;
            }

            var lines = new List<string>(Game.Format());
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].StartsWith("start=", StringComparison.Ordinal))
                {
                    lines[i] = "start=" + (Game.StartUtcTicks - TestSkip.Ticks).ToString(System.Globalization.CultureInfo.InvariantCulture);
                }
            }

            Game = GardenRaceGame.Parse(lines) ?? Game;
            Save();
        }

        /// <summary>The preview's test: the race started <paramref name="ago"/> before <paramref name="localNow"/>, the player's score and streak set.</summary>
        public void Set(DateTime localNow, TimeSpan ago, int score, int streak)
        {
            Ensure(localNow);
            var lines = new List<string>(Game!.Format());
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].StartsWith("start=", StringComparison.Ordinal))
                {
                    lines[i] = "start=" + (localNow.ToUniversalTime().Ticks - ago.Ticks).ToString(System.Globalization.CultureInfo.InvariantCulture);
                }
            }

            Game = GardenRaceGame.Parse(lines) ?? Game;
            Game.Set(score, streak, Math.Max(0d, ago.TotalSeconds - 60d));
            _moves.Clear();
            Save();
        }

        /// <summary>Each racer's lane by id (the player's the middle one), fixed for the race.</summary>
        public int[] Lanes
        {
            get
            {
                string id = Game?.RaceId ?? string.Empty;
                if (_lanes == null || _lanesOf != id)
                {
                    _lanes = GardenRacePlan.Lanes(Game?.Seed ?? 0UL);
                    _lanesOf = id;
                }

                return _lanes;
            }
        }

        /// <summary>Each racer's hero by id: the player's the hero of their avatar, the others the game's other heroes (one twice).</summary>
        public string[] Riders(DesignApp app)
        {
            string hero = app.Meta.Profile.Avatar.Family.ToString().ToLowerInvariant();
            string key = (Game?.RaceId ?? string.Empty) + "/" + hero;
            if (_riders == null || _ridersOf != key)
            {
                _riders = GardenRacePlan.Riders(Game?.Seed ?? 0UL, hero);
                _ridersOf = key;
            }

            return _riders;
        }

        /// <summary>Opens or closes a chest's tooltip (a tap on the same one, or anywhere else, closes it).</summary>
        public void ToggleTip(int chest) => Tip = Tip == chest ? -1 : chest;

        public void CloseTip() => Tip = -1;

        /// <summary>The time left on the page's timer at <paramref name="localNow"/> (HH:MM:SS), made again only once a second.</summary>
        public string TimerText(DateTime localNow)
        {
            Refresh(localNow);
            return _timerText;
        }

        /// <summary>The time left on Home's bubble (the offers' form), made again only once a second.</summary>
        public string BubbleText(DateTime localNow)
        {
            Refresh(localNow);
            return _bubbleText;
        }

        /// <summary>
        /// Where a racer is drawn now: gliding from where it was to its new place over <see cref="GardenRaceLook.MoveSeconds"/> once
        /// its place or score changes (his "for an overtake move the name, counter, hero and pointer together").
        /// </summary>
        public (float X, float Y) Shown(int id, float x, float y, float now)
        {
            if (!_moves.TryGetValue(id, out var m))
            {
                _moves[id] = (x, y, x, y, now - GardenRaceLook.MoveSeconds);
                return (x, y);
            }

            float e = GardenRaceLook.Move(now - m.At);
            float cx = m.FromX + ((m.ToX - m.FromX) * e), cy = m.FromY + ((m.ToY - m.FromY) * e);
            if (Math.Abs(m.ToX - x) > 0.5f || Math.Abs(m.ToY - y) > 0.5f)
            {
                _moves[id] = (cx, cy, x, y, now);
                return (cx, cy);
            }

            return (cx, cy);
        }

        /// <summary>Whether a racer is still gliding.</summary>
        public bool Moving(float now)
        {
            foreach (var m in _moves.Values)
            {
                if (now - m.At < GardenRaceLook.MoveSeconds)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Forgets the racers' drawn places (the preview's layouts change shape).</summary>
        public void ForgetPlaces() => _moves.Clear();

        private void Refresh(DateTime localNow)
        {
            TimeSpan left = Game?.Left(localNow.ToUniversalTime()) ?? GardenRacePlan.Duration;
            int seconds = (int)Math.Max(0d, Math.Min(int.MaxValue, left.TotalSeconds));
            if (seconds != _timerSeconds)
            {
                _timerSeconds = seconds;
                _timerText = GardenRaceLook.Clock(TimeSpan.FromSeconds(seconds));
                _bubbleText = OfferCatalog.TimeLeft(TimeSpan.FromSeconds(seconds));
            }
        }

        /// <summary>A written state's lines, or null when the file is missing or unreadable (then the backup is read).</summary>
        private static string[]? Read(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return null;
                }

                string[] lines = File.ReadAllLines(path);
                return GardenRaceGame.Parse(lines) != null ? lines : null;
            }
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
        }

        /// <summary>Writes the state (whole, then swapped in with the last one kept beside it); false when it could not be written.</summary>
        private bool Save()
        {
            if (_folder == null || Game == null)
            {
                return true;
            }

            try
            {
                if (FailWrites)
                {
                    throw new IOException("the preview's broken disk");
                }

                Directory.CreateDirectory(_folder);
                string path = Path.Combine(_folder, _file), part = path + ".part";
                using (var stream = new FileStream(part, FileMode.Create, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(stream, new System.Text.UTF8Encoding(false)))
                {
                    foreach (string line in Game.Format())
                    {
                        writer.WriteLine(line);
                    }

                    writer.Flush();
                    stream.Flush(true);
                }

                if (File.Exists(path))
                {
                    File.Replace(part, path, path + ".bak");
                }
                else
                {
                    File.Move(part, path);
                }

                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }
    }

    /// <summary>
    /// Garden Race's page (the owner's GardenRace_Unity_Assets.zip of 2026-12-20, his README and demo; the kit's
    /// <see cref="GardenRaceLook"/>): his meadow, lanes and grass, the game's blue (i) and red round close, his logo with his Sprig
    /// riding the snail, the time left on his timer pill (a tap moves the race 15 minutes on, the prototype's test), his goal plaque
    /// "Collect the most snails!"; the five rows by place (his name plaques, "You" green, his medals 1 to 3 and the cream circle for
    /// 4 and 5, the snails' count, the racer riding toward the chests by its share of the leader's score, his dust and a soft shadow,
    /// his pointer over the player, his three chests, the player's place glowing, a tap showing its prize in his tooltip); his footer
    /// with "Win Streak" and the four multipliers (done, the current one bigger, next) and the game's green Play. A change of places
    /// glides in 0.6 s with the player over the others. Once the two hours are over the result's card: the place, its chest and its
    /// prize, Claim (or Next race past the third). Its (i) is the explainer.
    /// </summary>
    public static class GardenRaceScreen
    {
        /// <summary>The Home bubble's key (the win's snails fly into it).</summary>
        public const string BubbleKey = "minigame:gardenrace";

        private const float ResultUnits = 70f + 250f + 24f + 120f + 36f + DesignTokens.Size.CardPrimaryHeight + 20f;

        private static string D(string name) => PainterBase.DecorPrefix + name;

        public static readonly string Snail = D(OwnerPictures.GardenRace("snail"));

        private static readonly string s_backdrop = D(OwnerPictures.GardenRaceBackdropFile), s_lanes = D(OwnerPictures.GardenRaceLanesFile), s_grass = D(OwnerPictures.GardenRaceGrassFile);

        private static readonly string[] s_chests = { D(OwnerPictures.GardenRace("chest-gold")), D(OwnerPictures.GardenRace("chest-silver")), D(OwnerPictures.GardenRace("chest-bronze")) };

        private static readonly string[] s_medals = { D(OwnerPictures.GardenRace("place1")), D(OwnerPictures.GardenRace("place2")), D(OwnerPictures.GardenRace("place3")) };

        private static readonly string[] s_streak = { D(OwnerPictures.GardenRace("streak-done")), D(OwnerPictures.GardenRace("streak-current")), D(OwnerPictures.GardenRace("streak-next")) };

        private static readonly string[] s_numbers = { "0", "1", "2", "3", "4", "5" };

        /// <summary>A racer's picture (<c>gardenrace-racer-sprig</c>, …).</summary>
        public static string Racer(string rider) => D(OwnerPictures.GardenRace("racer-" + rider));

        /// <summary>The page.</summary>
        public static void Draw(IPainter p, DesignApp app, float since)
        {
            GardenRaceSession s = app.Race;
            GardenRaceGame g = s.Ensure(app.LocalNow);
            DateTime utc = app.LocalNow.ToUniversalTime();
            GardenRaceRegions r = GardenRaceLook.Layout(p.Width, p.Height, p.Insets);
            bool waits = s.ResultWaits(app.LocalNow);
            bool live = !app.DrawingCovered && !waits;
            p.Mark("ui.gardenrace");
            p.FillRect(new Box(0f, 0f, p.Width, p.Height), C.GardenRaceGrass);
            p.Hit(new Box(0f, 0f, p.Width, p.Height), live ? s.CloseTip : () => { });
            Scene(p, r);
            Header(p, app, r, live);
            GardenStanding[] standings = g.Standings(utc);
            Rows(p, app, r, standings, live);
            Footer(p, app, r, g, live);
            if (s.Tip >= 0 && s.Tip < 3)
            {
                Tooltip(p, r, s.Tip, r.Rows[s.Lanes[standings[s.Tip].Racer.Id]]);
            }

            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, !app.DrawingCovered ? () => app.OpenExplainer(pp => Guide(pp, app)) : (Action?)null);
            Kit.RoundButton(p, r.Close.CenterX, r.Close.CenterY, r.Close.Width, "ui.close", !app.DrawingCovered ? app.CloseOverlay : (Action?)null);
            if (waits)
            {
                Result(p, app, g.Place(utc), since, !app.DrawingCovered);
            }
        }

        /// <summary>His backdrop, lanes and grass one under the other: the lanes at their size, the meadow and the grass covering the rest.</summary>
        private static void Scene(IPainter p, GardenRaceRegions r)
        {
            p.Mark("ui.gardenrace.scene");
            Cover(p, s_backdrop, r.Backdrop, bottom: true);
            if (p.HasSprite(s_lanes))
            {
                p.Sprite(s_lanes, r.Lanes);
            }

            Cover(p, s_grass, r.Grass, bottom: false);
        }

        /// <summary>A picture covering <paramref name="box"/> (its width kept to the box's at least), anchored at the box's bottom or top.</summary>
        private static void Cover(IPainter p, string picture, Box box, bool bottom)
        {
            if (box.Height <= 0.5f || !(p.SpriteSize(picture) is (int Width, int Height) size))
            {
                return;
            }

            float k = Math.Max(box.Width / size.Width, box.Height / size.Height);
            float w = size.Width * k, h = size.Height * k;
            p.PushClipRound(box, 0f);
            p.Sprite(picture, bottom ? new Box(box.CenterX - (w / 2f), box.Bottom - h, box.CenterX + (w / 2f), box.Bottom) : new Box(box.CenterX - (w / 2f), box.Top, box.CenterX + (w / 2f), box.Top + h));
            p.PopClip();
        }

        /// <summary>His logo, his Sprig on the snail with a shadow and a puff of dust, the timer pill and the goal plaque.</summary>
        private static void Header(IPainter p, DesignApp app, GardenRaceRegions r, bool live)
        {
            p.Mark("ui.gardenrace.header");
            float k = r.K;
            Shadow(p, r.Hero.CenterX + (10f * k), r.Hero.Bottom - (8f * k), r.Hero.Width * 0.98f);
            Picture(p, D(OwnerPictures.GardenRace("dust")), Box.FromCenter(r.Hero.Left + (r.Hero.Width * 0.18f), r.Hero.Bottom - (24f * k), 108f * k, 55f * k));
            Picture(p, Racer("sprig"), r.Hero);
            Picture(p, D(OwnerPictures.GardenRaceLogo), r.Logo);

            p.Mark("ui.gardenrace.timer");
            Picture(p, D(OwnerPictures.GardenRace("timer")), r.Timer);
            float icon = r.Timer.Height * 0.56f;
            Box watch = Box.FromCenter(r.Timer.Left + (r.Timer.Width * 0.18f), r.Timer.CenterY, icon, icon);
            p.Picture("ui.offer.stopwatch", watch, (w, h) => UiRaster.Stopwatch(Math.Max(w, h), C.MedalGold, C.CreamFace, C.InkBrown));
            Box text = new Box(watch.Right, r.Timer.Top, r.Timer.Right - (r.Timer.Width * 0.08f), r.Timer.Bottom);
            Letters(p, app.Race.TimerText(app.LocalNow), text, 39f * k, false);
            if (live)
            {
                p.Hit(Kit.Touch(p, r.Timer), app.Race.Skip);
            }

            p.Mark("ui.gardenrace.goal");
            Picture(p, D(OwnerPictures.GardenRace("goal")), r.Goal);
            Picture(p, Snail, Box.FromCenter(233f * k, r.Goal.CenterY - (1f * k), 80f * k, 70f * k));
            Letters(p, PlaytestText.T("gardenrace.goal"), new Box(280f * k, r.Goal.Top, 750f * k, r.Goal.Bottom), 41f * k, false);
        }

        /// <summary>
        /// The five lanes: the player always on the middle one, the others on the rest in the race's own order (the owner's word of
        /// 2026-12-20), each racer riding by its share of the leader's score, its name plaque with its place's medal; the chests of
        /// places 1 to 3 at the ends of those racers' lanes (moving with an overtake), the player's glowing; the player drawn last.
        /// </summary>
        private static void Rows(IPainter p, DesignApp app, GardenRaceRegions r, GardenStanding[] standings, bool live)
        {
            GardenRaceSession s = app.Race;
            float k = r.K, now = app.Now;
            int leader = Math.Max(1, standings[0].Score);
            int[] lanes = s.Lanes;
            string[] riders = s.Riders(app);

            Finish(p, r);

            // The chests first (the racers ride over them): each at the end of the lane of the racer at its place.
            p.Mark("ui.gardenrace.chest");
            for (int place = 1; place <= 3; place++)
            {
                GardenStanding st = standings[place - 1];
                float foot = r.Rows[lanes[st.Racer.Id]];
                (_, float y) = s.Shown(100 + place, 0f, foot, now);
                Box chest = GardenRaceLook.ChestAt(r, y);
                if (st.Racer.Id == 0)
                {
                    p.Picture("ui.gardenrace.glow", Box.FromCenter(chest.CenterX, chest.CenterY, chest.Width * 1.4f, chest.Width * 1.4f), (w, h) => UiRaster.PurchaseGlow(Math.Max(w, h), C.GardenRaceGlow, C.CreamTop));
                }

                Picture(p, s_chests[place - 1], chest);
                if (live)
                {
                    int tip = place - 1;
                    p.Hit(chest, () => s.ToggleTip(tip));
                }
            }

            // The others first, the player last (over them while overtaking).
            for (int pass = 0; pass < 2; pass++)
            {
                foreach (GardenStanding st in standings)
                {
                    bool me = st.Racer.Id == 0;
                    if (me != (pass == 1))
                    {
                        continue;
                    }

                    float foot = r.Rows[lanes[st.Racer.Id]];
                    (float x, _) = s.Shown(st.Racer.Id, GardenRaceLook.RacerX(r, st.Score, leader), foot, now);
                    Row(p, r, st, riders[st.Racer.Id], x, foot, k);
                }
            }
        }

        private static void Row(IPainter p, GardenRaceRegions r, GardenStanding st, string rider, float x, float foot, float k)
        {
            bool me = st.Racer.Id == 0;
            p.Mark("ui.gardenrace.row");
            Box plaque = GardenRaceLook.Plaque(r, foot);
            Picture(p, D(OwnerPictures.GardenRace(me ? "you" : "player")), plaque);
            string name = me ? PlaytestText.T("gardenrace.you") : st.Racer.Name;
            float w = plaque.Width, h = plaque.Height;
            Box nameLine = new Box(plaque.Left + (w * 0.2f), plaque.Top + (h * 0.1f), plaque.Right - (w * 0.06f), plaque.Top + (h * 0.45f));
            float nameSize = 46f * k;
            if (me)
            {
                p.Text(name, nameLine.CenterX, nameLine.CenterY, NavigationSkin.Balance, C.CreamTop, nameLine.Width, nameSize / p.U(NavigationSkin.Balance.Size), new TextLook(C.CreamTop, C.CreamTop, C.GardenRaceYouOutline, 0.16f, 0f, 0f));
            }
            else
            {
                Letters(p, name, nameLine, nameSize * 0.93f, false);
            }

            float countY = plaque.Top + (h * 0.73f);
            Picture(p, Snail, Box.FromCenter(plaque.Left + (w * 0.36f), countY, 47f * k, 38f * k));
            Letters(p, NumberText.Group(st.Score), new Box(plaque.Left + (w * 0.46f), countY - (h * 0.17f), plaque.Right - (w * 0.1f), countY + (h * 0.17f)), 37f * k, false);

            p.Mark("ui.gardenrace.medal");
            Box medal = GardenRaceLook.Medal(r, foot);
            if (st.Place <= 3)
            {
                Picture(p, s_medals[st.Place - 1], medal);
            }
            else
            {
                Box disc = medal.Scale(51f / 62f, 51f / 62f);
                p.FillCircle(disc.CenterX, disc.CenterY, disc.Width / 2f, C.GardenRaceMedalRim);
                p.FillCircle(disc.CenterX, disc.CenterY, disc.Width / 2f - (5f * k), C.GardenRaceMedal);
            }

            Letters(p, s_numbers[Math.Min(s_numbers.Length - 1, st.Place)], medal.Offset(0f, 2f * k), 40f * k, false);

            p.Mark("ui.gardenrace.racer");
            Shadow(p, x, foot - (1f * k), 149f * k);
            Picture(p, D(OwnerPictures.GardenRace("dust")), Box.FromCenter(x - (67f * k), foot - (12f * k), 43f * k, 26f * k));
            Picture(p, Racer(rider), GardenRaceLook.Racer(r, x, foot));
            if (me)
            {
                Picture(p, D(OwnerPictures.GardenRace("pointer")), GardenRaceLook.Pointer(r, x, foot));
            }
        }

        /// <summary>His footer with the fire and "Win Streak", the four multipliers (the current one bigger, over the others) and Play.</summary>
        private static void Footer(IPainter p, DesignApp app, GardenRaceRegions r, GardenRaceGame g, bool live)
        {
            float k = r.K;
            p.Mark("ui.gardenrace.footer");
            Picture(p, D(OwnerPictures.GardenRace("footer")), r.Footer, stretch: true);
            Picture(p, D(OwnerPictures.GardenRace("fire")), r.Fire);
            Letters(p, PlaytestText.T("gardenrace.streak"), r.StreakTitle, 44f * k, false);

            p.Mark("ui.gardenrace.streak");
            int current = Math.Min(GardenRacePlan.Multipliers.Count - 1, g.Streak);
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < r.Streak.Count; i++)
                {
                    if ((i == current) != (pass == 1))
                    {
                        continue;
                    }

                    float scale = i == current ? GardenRaceLook.CurrentScale : 1f;
                    Box slot = r.Streak[i].Scale(scale, scale);
                    Picture(p, s_streak[i == current ? 1 : i < current ? 0 : 2], slot, stretch: true);
                    string text = PlaytestText.F("offer.times", GardenRacePlan.Multipliers[i]);
                    Box line = slot.Offset(3f * k, 2f * k);
                    float size = 55f * k * scale;
                    if (i == current)
                    {
                        p.Text(text, line.CenterX, line.CenterY, NavigationSkin.Balance, C.CreamTop, line.Width * 0.8f, size / p.U(NavigationSkin.Balance.Size), new TextLook(C.CreamTop, C.CreamTop, C.InkBrown, 0.18f, 0f, 0f));
                    }
                    else
                    {
                        Rgba ink = i < current ? C.GardenRaceDone : C.InkBrown;
                        p.Text(text, line.CenterX, line.CenterY, NavigationSkin.Balance, ink, line.Width * 0.8f, size / p.U(NavigationSkin.Balance.Size), TextLook.Plain(ink));
                    }
                }
            }

            Kit.PrimaryButton(p, r.Play, PlaytestText.T("common.play"), live && app.CanStartLevel ? () => Play(app) : (Action?)null);
        }

        /// <summary>Play: the page closes and the next level of the main run starts.</summary>
        private static void Play(DesignApp app)
        {
            app.CloseOverlay();
            app.StartLevel();
        }

        /// <summary>
        /// The finish line before the chests (the owner's word of 2026-12-20, "make a finish line, before the chests"; not in his pack):
        /// a chequered band across the lanes, two squares wide, in a thin white rim with a soft shadow, the racers riding up to it.
        /// </summary>
        private static void Finish(IPainter p, GardenRaceRegions r)
        {
            p.Mark("ui.gardenrace.finish");
            Box band = GardenRaceLook.Finish(r);
            p.FillRect(band.Offset(4f * r.K, 0f).Inset(0f, 2f * r.K), C.GardenRaceShadow.WithAlpha(0.22f));
            p.Picture("ui.gardenrace.finish", band, FinishRender);
        }

        /// <summary>The finish band's picture: two columns of squares, dark and light in turn, rimmed in white.</summary>
        private static byte[] FinishRender(int w, int h)
        {
            var pixels = new byte[Math.Max(1, w) * Math.Max(1, h) * 4];
            int rim = Math.Max(1, w / 12);
            float square = Math.Max(1f, (w - (2f * rim)) / 2f);
            Rgba dark = C.GardenRaceFinishDark, light = C.GardenRaceFinishLight, white = C.CreamTop;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Rgba c;
                    if (x < rim || x >= w - rim)
                    {
                        c = white;
                    }
                    else
                    {
                        int col = (int)((x - rim) / square), row = (int)(y / square);
                        c = ((col + row) & 1) == 0 ? dark : light;
                    }

                    int i = ((y * w) + x) * 4;
                    pixels[i] = c.R;
                    pixels[i + 1] = c.G;
                    pixels[i + 2] = c.B;
                    pixels[i + 3] = 255;
                }
            }

            return pixels;
        }

        /// <summary>His tooltip under a chest with its prize: the coins and each booster with ×N.</summary>
        private static void Tooltip(IPainter p, GardenRaceRegions r, int chest, float foot)
        {
            float k = r.K;
            p.Mark("ui.gardenrace.tooltip");
            Box box = Box.FromCenter(824f * k, foot + (83f * k), 222f * k, 129f * k);
            if (box.Bottom > r.Lanes.Bottom + (60f * k))
            {
                // Under the bottom lane's chest the tooltip opens over it instead.
                box = Box.FromCenter(824f * k, foot - (190f * k), 222f * k, 129f * k);
            }

            Picture(p, D(OwnerPictures.GardenRace("tooltip")), box, stretch: true);
            GardenRacePrize prize = GardenRacePlan.Prizes[chest];
            Box row = new Box(box.Left + (box.Width * 0.08f), box.Top + (box.Height * 0.22f), box.Right - (box.Width * 0.08f), box.Bottom - (box.Height * 0.12f));
            PrizeRow(p, prize, row);
        }

        /// <summary>A prize's items in a row: the game's coin with its amount, each booster's icon with ×N.</summary>
        internal static void PrizeRow(IPainter p, GardenRacePrize prize, Box row)
        {
            var items = new List<(string? Booster, string Text)> { (null, NumberText.Group(prize.Coins)) };
            foreach ((string id, int n) in new[] { ("extra_slot", prize.Boosters.ExtraSlot), ("shuffle", prize.Boosters.Shuffle), ("return", prize.Boosters.Return), ("bloom_burst", prize.Boosters.BloomBurst) })
            {
                if (n > 0)
                {
                    items.Add((id, PlaytestText.F("offer.times", n)));
                }
            }

            float cell = row.Width / items.Count;
            float icon = Math.Min(cell * 0.62f, row.Height * 0.62f);
            for (int i = 0; i < items.Count; i++)
            {
                float cx = row.Left + (cell * (i + 0.5f));
                Box iconBox = Box.FromCenter(cx, row.Top + (icon / 2f), icon, icon);
                if (items[i].Booster is string booster)
                {
                    Kit.BoosterIcon(p, booster, iconBox);
                }
                else
                {
                    Kit.Petal(p, iconBox);
                }

                Letters(p, items[i].Text, new Box(cx - (cell / 2f), iconBox.Bottom - (row.Height * 0.06f), cx + (cell / 2f), row.Bottom), row.Height * 0.3f, false);
            }
        }

        /// <summary>The race's result: "Race over!", the place, its chest and prize, and Claim (Next race past the third).</summary>
        private static void Result(IPainter p, DesignApp app, int place, float since, bool interactive)
        {
            p.Mark("ui.gardenrace.result");
            CardRegions c = Kit.Card(p, ResultUnits, PlaytestText.T("gardenrace.over"), null, Kit.Pop(Math.Min(since, 1f)), sign: SignDecor.None);
            float y = c.Body.Top + p.U(20f);
            Letters(p, PlaytestText.F("gardenrace.place", place), new Box(c.Body.Left, y, c.Body.Right, y + p.U(50f)), p.U(46f), false);
            y += p.U(70f);
            float chestH = p.U(250f);
            GardenRacePrize? prize = GardenRacePlan.Prize(place);
            Box art = Box.FromCenter(c.Body.CenterX, y + (chestH / 2f), chestH * 1.3f, chestH);
            if (prize != null)
            {
                p.Picture("ui.gardenrace.glow", Box.FromCenter(art.CenterX, art.CenterY, art.Width * 1.3f, art.Width * 1.3f), (w, h) => UiRaster.PurchaseGlow(Math.Max(w, h), C.GardenRaceGlow, C.CreamTop));
                Picture(p, s_chests[place - 1], art);
            }
            else
            {
                Picture(p, Racer(app.Race.Riders(app)[0]), art);
            }

            y += chestH + p.U(24f);
            if (prize != null)
            {
                PrizeRow(p, prize, new Box(c.Body.Left + p.U(60f), y, c.Body.Right - p.U(60f), y + p.U(120f)));
            }
            else
            {
                Letters(p, PlaytestText.T("gardenrace.no_prize"), new Box(c.Body.Left, y, c.Body.Right, y + p.U(120f)), p.U(36f), false);
            }

            y += p.U(120f) + p.U(36f);
            Box button = ScreenLayout.CardButton(c.Body, y, true, p.Scale);
            Kit.PrimaryButton(p, button, PlaytestText.T(prize != null ? "gardenrace.claim" : "gardenrace.next"), interactive ? () => app.Race.TakeResult(app.LocalNow) : (Action?)null);
            Kit.EndCard(p);
        }

        /// <summary>The page's explainer: the goal plaque, the streak, the chests.</summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            GardenRaceRegions r = GardenRaceLook.Layout(p.Width, p.Height, p.Insets);
            float u = p.U(1f);
            var ex = new Explainer { Logo = (pp, box) => Picture(pp, D(OwnerPictures.GardenRaceLogo), box), LogoBox = r.Logo };

            var goal = new ExplainItem(PlaytestText.T("gardenrace.explain.goal")) { CaptionUnits = 42f };
            (_, float goalLine, _) = Explainers.Caption(p, goal);
            goal.At(p.Width / 2f, r.Goal.Bottom + p.U(80f) + goalLine)
                .Spot(r.Goal, 6f, (r.Goal.Height / 2f / u) + 4f)
                .ArrowTo(r.Goal, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f);
            ex.Items.Add(goal);

            Box chests = GardenRaceLook.Chest(r, 0);
            chests = new Box(chests.Left, chests.Top, chests.Right, GardenRaceLook.Chest(r, r.Rows.Count - 1).Bottom);
            var prize = new ExplainItem(PlaytestText.T("gardenrace.explain.chests")) { CaptionUnits = 42f };
            (_, float prizeLine, _) = Explainers.Caption(p, prize);
            prize.At(p.Width * 0.42f, chests.CenterY)
                .Spot(chests, 6f, 30f)
                .ArrowTo(chests, ExplainerEdge.Left, ExplainerEdge.Right, 0.5f);
            ex.Items.Add(prize);

            Box streak = new Box(r.Streak[0].Left, r.Streak[0].Top, r.Streak[r.Streak.Count - 1].Right, r.Streak[0].Bottom);
            var row = new ExplainItem(PlaytestText.T("gardenrace.explain.streak")) { CaptionUnits = 42f };
            (_, float rowLine, _) = Explainers.Caption(p, row);
            row.At(p.Width / 2f, streak.Top - p.U(110f) - rowLine)
                .Spot(streak, 6f, 26f)
                .ArrowTo(streak, ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
            ex.Items.Add(row);
            return ex;
        }

        /// <summary>His picture fitted in <paramref name="box"/> (its proportions kept), or stretched to it.</summary>
        private static void Picture(IPainter p, string picture, Box box, bool stretch = false)
        {
            if (!(p.SpriteSize(picture) is (int Width, int Height) size) || size.Width <= 0)
            {
                return;
            }

            if (stretch)
            {
                p.SpritePart(picture, new Box(0f, 0f, size.Width, size.Height), box);
                return;
            }

            float k = Math.Min(box.Width / size.Width, box.Height / size.Height);
            p.Sprite(picture, Box.FromCenter(box.CenterX, box.CenterY, size.Width * k, size.Height * k));
        }

        /// <summary>A soft contact shadow under a racer.</summary>
        private static void Shadow(IPainter p, float x, float y, float width)
        {
            p.Mark("ui.gardenrace.racer");
            Box box = Box.FromCenter(x, y, width, width * 0.16f);
            p.Picture("ui.gardenrace.shadow", box, (w, h) => UiRaster.RoundShadow(w, h, w * 0.1f, h * 0.2f, h * 0.3f, h * 0.18f, 0.55f, C.GardenRaceShadow));
        }

        /// <summary>His brown letters (Lilita One) fitted in <paramref name="line"/>.</summary>
        private static void Letters(IPainter p, string text, Box line, float height, bool white)
        {
            p.Mark("font.shop");
            Rgba ink = white ? C.CreamTop : C.InkBrown;
            p.Text(text, line.CenterX, line.CenterY, NavigationSkin.Balance, ink, line.Width, height / p.U(NavigationSkin.Balance.Size), TextLook.Plain(ink));
        }
    }
}
