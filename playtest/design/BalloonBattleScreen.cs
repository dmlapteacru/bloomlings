using System;
using System.Globalization;
using System.IO;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Balloon Battle in the playtest (the owner's BalloonBattle_Assets.zip and mockup of 2026-12-21: "by the principle of the snail
    /// race, only the players fly up on balloons"): Garden Race's rules (<see cref="GardenRaceGame"/>: five racers for two hours,
    /// the most points winning, a win's points times the streak's multiplier, the prizes of places 1 to 3) in its own file
    /// (<c>balloon-battle.txt</c>, <see cref="GardenRaceSession"/>), and what the player saw last (<c>balloon-battle-seen.txt</c>:
    /// each racer's score and place), so the page's entry plays the change since then: on the meadow everything slows down, then
    /// whoosh, the race shoots up into the sky, the balloons swap into their new places and the chests are dealt again
    /// (<see cref="BalloonBattleLook"/>). A change while the page is open glides without the whoosh.
    /// </summary>
    /// <summary>How a change of the standings plays on Balloon Battle's page.</summary>
    public enum BalloonShow
    {
        /// <summary>Nothing changed: the race rests in the sky.</summary>
        None,

        /// <summary>The entry with a change of places: slowing on the meadow, then the whoosh up with the swap.</summary>
        Whoosh,

        /// <summary>Only points changed: a gentle rise, the scores counting up.</summary>
        Rise,

        /// <summary>Places changed while the page is open: a quick glide.</summary>
        Glide,
    }

    public sealed class BalloonBattleSession
    {
        /// <summary>The race's file, its seen snapshot's file and the race's id prefix.</summary>
        public const string FileName = "balloon-battle.txt", SeenFileName = "balloon-battle-seen.txt", RacePrefix = "balloon-battle.";

        private const int Count = 5;

        private readonly string? _folder;
        private readonly int[] _fromScore = new int[Count], _fromPlace = new int[Count], _toScore = new int[Count], _toPlace = new int[Count];
        private string _seenRace = string.Empty;
        private readonly int[] _seenScore = new int[Count], _seenPlace = new int[Count];
        private string _timerText = string.Empty;
        private int _timerMinutes = -1;

        /// <summary>The race kept in <paramref name="folder"/> (none: in memory only).</summary>
        public BalloonBattleSession(string? folder)
        {
            _folder = folder;
            Race = new GardenRaceSession(folder, FileName, RacePrefix);
            ReadSeen();
        }

        /// <summary>The race (Garden Race's session in Balloon Battle's file).</summary>
        public GardenRaceSession Race { get; }

        /// <summary>When the shown change started (the app's clock), or below zero before the page opened.</summary>
        public float At { get; private set; } = -100f;

        /// <summary>How the shown change plays: the entry's whoosh (places changed since the last look), a gentle rise (only points changed), a glide (places changed while open), or none.</summary>
        public BalloonShow Show { get; private set; }

        /// <summary>Whether the shown change is the entry's whoosh.</summary>
        public bool Entry => Show == BalloonShow.Whoosh;

        /// <summary>When the page opened (the app's clock) and whether it opened with the whoosh (the bob's clock slows with it).</summary>
        public float EnteredAt { get; private set; }

        public bool EnteredWithWhoosh { get; private set; }

        /// <summary>How far the clouds had drifted (shares of the screen's height) before the shown change, so they never jump.</summary>
        public float CloudBase { get; private set; }

        /// <summary>How long the shown change lasts.</summary>
        public float ShowSeconds => Show switch
        {
            BalloonShow.Whoosh => BalloonBattleLook.EntrySeconds,
            BalloonShow.Rise => BalloonBattleLook.RiseSeconds,
            BalloonShow.Glide => BalloonBattleLook.GlideSeconds,
            _ => 0f,
        };

        /// <summary>How far the clouds have drifted in the shown change at <paramref name="t"/> (shares of the screen's height).</summary>
        public float ShowTravel(float t) => Show switch
        {
            BalloonShow.Whoosh => BalloonBattleLook.Climb(t) * 2.4f,
            BalloonShow.Rise => BalloonBattleLook.RiseTravel(t),
            _ => 0f,
        };

        /// <summary>The chest whose tooltip is open (0 to 2), or −1.</summary>
        public int Tip { get; private set; } = -1;

        /// <summary>Each racer's score and place (by id) the change starts from and goes to.</summary>
        public int FromScore(int id) => _fromScore[id];

        public int FromPlace(int id) => _fromPlace[id];

        public int ToScore(int id) => _toScore[id];

        public int ToPlace(int id) => _toPlace[id];

        /// <summary>
        /// The page opens: the change from what the player saw last in this race (on its first open everyone at 0, by id) to the
        /// standings now, played from <paramref name="now"/> as the entry; then what is shown becomes what was seen.
        /// </summary>
        public void Enter(DateTime localNow, float now)
        {
            GardenRaceGame g = Race.Ensure(localNow);
            GardenStanding[] standings = g.Standings(localNow.ToUniversalTime());
            bool same = _seenRace == g.RaceId;
            for (int id = 0; id < Count; id++)
            {
                _fromScore[id] = same ? _seenScore[id] : 0;
                _fromPlace[id] = same && _seenPlace[id] >= 1 ? _seenPlace[id] : id + 1;
            }

            Take(standings);
            CloudBase = 0f;
            Begin(Kind(), now);
            EnteredAt = now;
            EnteredWithWhoosh = Show == BalloonShow.Whoosh;
            Tip = -1;
            WriteSeen(g.RaceId);
        }

        /// <summary>
        /// Follows the standings while the page is open: once the shown change is over, a new one glides from the shown places to the
        /// new ones (another racer's level, a win's points).
        /// </summary>
        public void Follow(GardenStanding[] standings, string raceId, float now)
        {
            if (At < -50f || now - At < ShowSeconds)
            {
                return;
            }

            bool changed = false;
            foreach (GardenStanding st in standings)
            {
                int id = st.Racer.Id;
                changed |= _toScore[id] != st.Score || _toPlace[id] != st.Place;
            }

            if (!changed)
            {
                return;
            }

            Array.Copy(_toScore, _fromScore, Count);
            Array.Copy(_toPlace, _fromPlace, Count);
            Take(standings);
            BalloonShow kind = Kind();
            Begin(kind == BalloonShow.Whoosh ? BalloonShow.Glide : kind, now);
            WriteSeen(raceId);
        }

        /// <summary>The whoosh when a place changed, the rise when only points did, none when nothing did.</summary>
        private BalloonShow Kind()
        {
            bool points = false;
            for (int id = 0; id < Count; id++)
            {
                if (_fromPlace[id] != _toPlace[id])
                {
                    return BalloonShow.Whoosh;
                }

                points |= _fromScore[id] != _toScore[id];
            }

            return points ? BalloonShow.Rise : BalloonShow.None;
        }

        /// <summary>Starts a shown change at <paramref name="now"/>, the clouds keeping where the last one left them.</summary>
        private void Begin(BalloonShow show, float now)
        {
            if (At > -50f)
            {
                CloudBase += ShowTravel(float.MaxValue / 4f);
            }

            Show = show;
            At = now;
        }

        /// <summary>The preview's test: what the player saw last (each racer's score, places from them).</summary>
        public void SetSeen(int[] scores)
        {
            GardenRaceGame g = Race.Ensure(DateTime.Now);
            _seenRace = g.RaceId;
            for (int id = 0; id < Count; id++)
            {
                _seenScore[id] = scores[id];
                int place = 1;
                for (int other = 0; other < Count; other++)
                {
                    if (scores[other] > scores[id] || (scores[other] == scores[id] && other < id))
                    {
                        place++;
                    }
                }

                _seenPlace[id] = place;
            }
        }

        /// <summary>Opens or closes a chest's tooltip.</summary>
        public void ToggleTip(int chest) => Tip = Tip == chest ? -1 : chest;

        public void CloseTip() => Tip = -1;

        /// <summary>The time left as the mockup's "1h 24m", made again only once a minute.</summary>
        public string TimerText(DateTime localNow)
        {
            TimeSpan left = Race.Game?.Left(localNow.ToUniversalTime()) ?? GardenRacePlan.Duration;
            int minutes = (int)Math.Ceiling(Math.Max(0d, left.TotalMinutes));
            if (minutes != _timerMinutes)
            {
                _timerMinutes = minutes;
                _timerText = PlaytestText.F("balloonbattle.timer", minutes / 60, (minutes % 60).ToString("00", CultureInfo.InvariantCulture));
            }

            return _timerText;
        }

        private void Take(GardenStanding[] standings)
        {
            foreach (GardenStanding st in standings)
            {
                _toScore[st.Racer.Id] = st.Score;
                _toPlace[st.Racer.Id] = st.Place;
            }
        }

        private void ReadSeen()
        {
            if (_folder == null)
            {
                return;
            }

            try
            {
                string path = Path.Combine(_folder, SeenFileName);
                if (!File.Exists(path))
                {
                    return;
                }

                foreach (string line in File.ReadAllLines(path))
                {
                    if (line.StartsWith("race=", StringComparison.Ordinal))
                    {
                        _seenRace = line.Substring(5);
                    }
                    else if (line.StartsWith("scores=", StringComparison.Ordinal))
                    {
                        Numbers(line.Substring(7), _seenScore);
                    }
                    else if (line.StartsWith("places=", StringComparison.Ordinal))
                    {
                        Numbers(line.Substring(7), _seenPlace);
                    }
                }
            }
            catch (IOException)
            {
                _seenRace = string.Empty;
            }
            catch (UnauthorizedAccessException)
            {
                _seenRace = string.Empty;
            }
        }

        private static void Numbers(string text, int[] into)
        {
            string[] parts = text.Split(',');
            for (int i = 0; i < into.Length && i < parts.Length; i++)
            {
                int.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out into[i]);
            }
        }

        /// <summary>What is shown now becomes what the player saw (a failed write only replays the change next time).</summary>
        private void WriteSeen(string raceId)
        {
            _seenRace = raceId;
            Array.Copy(_toScore, _seenScore, Count);
            Array.Copy(_toPlace, _seenPlace, Count);
            if (_folder == null)
            {
                return;
            }

            try
            {
                Directory.CreateDirectory(_folder);
                File.WriteAllLines(Path.Combine(_folder, SeenFileName), new[]
                {
                    "race=" + raceId,
                    "scores=" + string.Join(",", Array.ConvertAll(_seenScore, x => x.ToString(CultureInfo.InvariantCulture))),
                    "places=" + string.Join(",", Array.ConvertAll(_seenPlace, x => x.ToString(CultureInfo.InvariantCulture))),
                });
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }

    /// <summary>
    /// Balloon Battle's page (the owner's mockup of 2026-12-21; the kit's <see cref="BalloonBattleLook"/>): his sky (and, while the
    /// entry starts, his meadow under it), his clouds drifting; the red back, his logo with the time left on the cream pill and the
    /// blue (i); the five balloons in their places (the player's lime in a yellow glow with "YOU", the others gold, coral, violet and
    /// blue), each its score on the envelope, the racer's face in a cream ring over the basket, the place's medal at its left and
    /// the chest of places 1 to 3 at its right (a tap shows the prize); the win streak's four multipliers on Garden Race's plates, the
    /// current one bigger with the fire, and "Level N". The entry: everything slows down and dips, then whoosh, the race shoots up (the meadow
    /// falling away, the clouds and speed lines rushing past), the balloons swap places (a gainer rising past the others), the
    /// scores count up and the chests fly to their new holders. Once the two hours are over the result's card.
    /// </summary>
    public static class BalloonBattleScreen
    {
        /// <summary>The Home bubble's key (the win's points fly into it).</summary>
        public const string BubbleKey = "minigame:balloonbattle";

        private const float ResultUnits = 70f + 250f + 24f + 120f + 36f + DesignTokens.Size.CardPrimaryHeight + 20f;

        private static string D(string name) => PainterBase.DecorPrefix + name;

        /// <summary>The player's lime balloon (the win's token on Home).</summary>
        public static readonly string PlayerBalloon = D(OwnerPictures.BalloonBattle("balloon-lime"));

        private static readonly string s_meadow = D(OwnerPictures.BalloonBattleMeadow), s_sky = D(OwnerPictures.BalloonBattleSkyFile);

        private static readonly string s_logo = D(OwnerPictures.BalloonBattle("logo"));

        private static readonly string[] s_balloons = Array.ConvertAll(OwnerPictures.BalloonColours, c => D(OwnerPictures.BalloonBattle("balloon-" + c)));

        private static readonly string[] s_chests = { D(OwnerPictures.BalloonBattle("chest-1")), D(OwnerPictures.BalloonBattle("chest-2")), D(OwnerPictures.BalloonBattle("chest-3")) };

        private static readonly string[] s_clouds = { D(OwnerPictures.BalloonBattle("cloud-tall")), D(OwnerPictures.BalloonBattle("cloud-wide")) };

        private static readonly string[] s_medals = { D(OwnerPictures.GardenRace("place1")), D(OwnerPictures.GardenRace("place2")), D(OwnerPictures.GardenRace("place3")) };

        private static readonly string s_fire = D(OwnerPictures.GardenRace("fire"));

        private static readonly string[] s_streak = { D(OwnerPictures.GardenRace("streak-done")), D(OwnerPictures.GardenRace("streak-current")), D(OwnerPictures.GardenRace("streak-next")) };

        private static readonly string[] s_numbers = { "0", "1", "2", "3", "4", "5" };

        /// <summary>The clouds: (x share, y share of a loop of 1.6 screens, picture, width share, parallax).</summary>
        private static readonly (float X, float Y, int Picture, float Width, float Parallax)[] s_cloudPlaces =
        {
            (0.08f, 0.10f, 1, 0.34f, 1f), (0.92f, 0.30f, 1, 0.30f, 0.8f), (0.20f, 0.52f, 0, 0.30f, 1.2f), (0.84f, 0.74f, 0, 0.26f, 0.9f),
            (0.50f, 0.92f, 1, 0.40f, 1.1f), (0.10f, 1.25f, 0, 0.24f, 0.85f), (0.70f, 1.42f, 1, 0.32f, 1f),
        };

        /// <summary>The speed lines' x shares and lengths.</summary>
        private static readonly (float X, float Y, float Length)[] s_lines =
        {
            (0.05f, 0.1f, 1f), (0.13f, 0.55f, 0.7f), (0.21f, 0.3f, 0.9f), (0.33f, 0.8f, 0.6f), (0.44f, 0.15f, 0.8f), (0.56f, 0.62f, 1f),
            (0.64f, 0.05f, 0.7f), (0.75f, 0.45f, 0.9f), (0.86f, 0.85f, 0.8f), (0.95f, 0.25f, 1f),
        };

        private static readonly int[] s_order = new int[5];

        private static readonly Box[] s_drawn = new Box[5];

        /// <summary>The page.</summary>
        public static void Draw(IPainter p, DesignApp app, float since)
        {
            BalloonBattleSession s = app.Balloon;
            GardenRaceGame g = s.Race.Ensure(app.LocalNow);
            DateTime utc = app.LocalNow.ToUniversalTime();
            BalloonRegions r = Regions(p);
            bool waits = s.Race.ResultWaits(app.LocalNow);
            bool live = !app.DrawingCovered && !waits;
            if (s.At < -50f)
            {
                s.Enter(app.LocalNow, app.Now);
            }

            GardenStanding[] standings = g.Standings(utc);
            s.Follow(standings, g.RaceId, app.Now);
            float t = app.Now - s.At;

            p.Mark("ui.balloonbattle");
            p.FillRect(r.Screen, C.BalloonBattleSky);
            p.Hit(r.Screen, live ? s.CloseTip : () => { });
            Sky(p, r, s, t);
            Balloons(p, app, r, s, t, live);
            if (s.Tip >= 0 && s.Tip < 3)
            {
                Tooltip(p, r, s, s.Tip);
            }

            Header(p, app, r);
            Footer(p, app, r, g, live);
            Kit.InfoButton(p, r.Info.CenterX, r.Info.CenterY, r.Info.Width, !app.DrawingCovered ? () => app.OpenExplainer(pp => Guide(pp, app)) : (Action?)null);
            if (waits)
            {
                Result(p, app, g.Place(utc), since, !app.DrawingCovered);
            }
        }

        /// <summary>The page's regions on <paramref name="p"/>'s screen.</summary>
        public static BalloonRegions Regions(IPainter p)
        {
            var screen = new Box(0f, 0f, p.Width, p.Height);
            var safe = new Box(p.Insets.Left, p.Insets.Top, p.Width - p.Insets.Right, p.Height - p.Insets.Bottom);
            return BalloonBattleLook.Page(screen, safe, p.Width / BalloonBattleLook.MockWidth);
        }

        /// <summary>Where each racer's balloon is drawn at <paramref name="t"/> into the shown change (by id).</summary>
        public static Box BalloonBox(BalloonRegions r, BalloonBattleSession s, int id, float t, float clock)
        {
            Box from = r.Slots[s.FromPlace(id) - 1], to = r.Slots[s.ToPlace(id) - 1];
            int gained = s.FromPlace(id) - s.ToPlace(id);
            float k, lift;
            if (s.Show == BalloonShow.Whoosh)
            {
                k = BalloonBattleLook.Swap(t);
                lift = BalloonBattleLook.SwapLift(t, gained) + BalloonBattleLook.DipAt(t);
            }
            else if (s.Show != BalloonShow.Glide)
            {
                k = 1f;
                lift = s.Show == BalloonShow.Rise ? BalloonBattleLook.Rise(t) : 0f;
            }
            else
            {
                k = BalloonBattleLook.Glide(t);
                lift = gained == 0 ? 0f : (gained > 0 ? -BalloonBattleLook.GainLift : BalloonBattleLook.LossSag) * 0.6f * BalloonBattleLook.GlideArc(t);
            }

            float cx = from.CenterX + ((to.CenterX - from.CenterX) * k), cy = from.CenterY + ((to.CenterY - from.CenterY) * k);
            float bob = BalloonBattleLook.Bob(clock, id * 0.23f);
            return Box.FromCenter(cx, cy + ((lift + bob) * from.Height), from.Width, from.Height);
        }

        /// <summary>His sky, the meadow falling away in the entry's climb, the clouds drifting (rushing down in it) and the speed lines.</summary>
        private static void Sky(IPainter p, BalloonRegions r, BalloonBattleSession s, float t)
        {
            p.Mark("ui.balloonbattle.sky");
            float k = Cover(p, s_sky, r.Screen, 0f);
            float climb = s.Entry ? t : BalloonBattleLook.EntrySeconds + t + 10f;
            (float drop, float alpha) = BalloonBattleLook.Meadow(climb);
            if (alpha > 0.01f && k > 0f && p.SpriteSize(s_meadow) is (int, int) meadow)
            {
                // The meadow at the sky's bottom (the same scale), sliding down as the race climbs.
                float w = meadow.Item1 * k, h = meadow.Item2 * k, down = drop * r.Screen.Height;
                p.PushAlpha(alpha);
                p.Sprite(s_meadow, new Box(r.Screen.CenterX - (w / 2f), r.Screen.Bottom - h + down, r.Screen.CenterX + (w / 2f), r.Screen.Bottom + down));
                p.PopAlpha();
            }

            float travel = s.CloudBase + s.ShowTravel(t) + (Math.Max(0f, s.At - s.EnteredAt + t) * 0.004f);
            float loop = r.Screen.Height * 1.6f;
            foreach (var c in s_cloudPlaces)
            {
                if (!(p.SpriteSize(s_clouds[c.Picture]) is (int Width, int Height) size) || size.Width <= 0)
                {
                    continue;
                }

                float w = r.Screen.Width * c.Width, h = w * size.Height / size.Width;
                float y = (c.Y * loop) + (travel * r.Screen.Height * c.Parallax);
                y = (y % loop) - (loop * 0.2f);
                p.Sprite(s_clouds[c.Picture], Box.FromCenter(r.Screen.Left + (r.Screen.Width * c.X), y, w, h));
            }

            float speed = s.Entry ? BalloonBattleLook.Speed(t) : 0f;
            if (speed > 0.02f)
            {
                p.Mark("ui.balloonbattle.speed");
                (float lineAlpha, float length) = BalloonBattleLook.Streaks(speed);
                float width = Math.Max(2f, r.Unit * 6f);
                foreach (var l in s_lines)
                {
                    float x = r.Screen.Width * l.X;
                    float len = r.Screen.Height * length * l.Length;
                    float y = ((l.Y + (t * 2.2f)) % 1.2f) * r.Screen.Height - (len * 0.5f);
                    p.Line(x, y, x, y + len, width, C.BalloonBattleSpeed.WithAlpha(lineAlpha));
                }
            }
        }

        /// <summary>A picture covering <paramref name="box"/>, standing on its bottom moved down by <paramref name="down"/>; returns its scale (0 while it is missing).</summary>
        private static float Cover(IPainter p, string picture, Box box, float down)
        {
            if (!(p.SpriteSize(picture) is (int Width, int Height) size) || size.Width <= 0)
            {
                return 0f;
            }

            float k = Math.Max(box.Width / size.Width, box.Height / size.Height);
            float w = size.Width * k, h = size.Height * k;
            p.Sprite(picture, new Box(box.CenterX - (w / 2f), box.Bottom - h + down, box.CenterX + (w / 2f), box.Bottom + down));
            return k;
        }

        /// <summary>The bob's clock at <paramref name="t"/> into the shown change: the page's time, slowed in the entry's whoosh.</summary>
        public static float Clock(BalloonBattleSession s, float t)
        {
            float since = s.At - s.EnteredAt + t;
            return s.EnteredWithWhoosh ? BalloonBattleLook.BobClock(since) : since;
        }

        /// <summary>The five balloons and the chests: the lower places first, the player last; the chests flying to their new holders.</summary>
        private static void Balloons(IPainter p, DesignApp app, BalloonRegions r, BalloonBattleSession s, float t, bool live)
        {
            float clock = Clock(s, t);
            string[] riders = s.Race.Riders(app);
            for (int id = 0; id < 5; id++)
            {
                s_drawn[id] = BalloonBox(r, s, id, t, clock);
                s_order[id] = id;
            }

            // Far (higher on the page) first; the player over everyone.
            Array.Sort(s_order, (a, b) => a == 0 ? 1 : b == 0 ? -1 : s_drawn[a].CenterY.CompareTo(s_drawn[b].CenterY));
            float swap = s.Show switch
            {
                BalloonShow.Whoosh => BalloonBattleLook.Swap(t),
                BalloonShow.Glide => BalloonBattleLook.Glide(t),
                BalloonShow.Rise => BalloonBattleLook.RiseCount(t),
                _ => 1f,
            };
            (float sx, float sy) = s.Entry ? BalloonBattleLook.Stretch(t) : (1f, 1f);
            foreach (int id in s_order)
            {
                Balloon(p, app, r, s, id, s_drawn[id], riders[id], swap, sx, sy, t);
            }

            // The chests of places 1 to 3: each from the balloon that held that place to the one that holds it now.
            p.Mark("ui.balloonbattle.chest");
            (float along, float arc) = s.Show == BalloonShow.Whoosh ? BalloonBattleLook.ChestFlight(t)
                : s.Show == BalloonShow.Glide ? (BalloonBattleLook.Glide(t), -0.3f * BalloonBattleLook.GlideArc(t)) : (1f, 0f);
            float pop = s.Entry ? BalloonBattleLook.ChestPop(t) : 1f;
            for (int place = 1; place <= 3; place++)
            {
                int from = -1, to = -1;
                for (int id = 0; id < 5; id++)
                {
                    from = s.FromPlace(id) == place ? id : from;
                    to = s.ToPlace(id) == place ? id : to;
                }

                if (from < 0 || to < 0)
                {
                    continue;
                }

                Box a = BalloonBattleLook.Chest(s_drawn[from]), b = BalloonBattleLook.Chest(s_drawn[to]);
                float cx = a.CenterX + ((b.CenterX - a.CenterX) * along), cy = a.CenterY + ((b.CenterY - a.CenterY) * along) + (arc * s_drawn[to].Height);
                float scale = from == to ? 1f : pop;
                Box chest = Box.FromCenter(cx, cy, b.Width * scale, b.Height * scale);
                if (to == 0 && along >= 1f)
                {
                    p.Mark("ui.balloonbattle.glow");
                    p.Picture("ui.balloonbattle.glow", Box.FromCenter(chest.CenterX, chest.CenterY, chest.Width * 1.7f, chest.Width * 1.7f), (w, h) => UiRaster.PurchaseGlow(Math.Max(w, h), C.BalloonBattleGlow, C.CreamTop));
                }

                Picture(p, s_chests[place - 1], chest);
                if (live && (along >= 1f || from == to))
                {
                    int tip = place - 1;
                    p.Hit(Kit.Touch(p, chest), () => s.ToggleTip(tip));
                }
            }
        }

        /// <summary>One balloon: the player's glow, the picture (stretched in the climb), the score, the face, the medal and "YOU".</summary>
        private static void Balloon(IPainter p, DesignApp app, BalloonRegions r, BalloonBattleSession s, int id, Box box, string rider, float swap, float sx, float sy, float t)
        {
            bool me = id == 0;
            p.Mark("ui.balloonbattle.balloon");
            if (me)
            {
                Box envelope = new Box(box.Left, box.Top, box.Right, box.Top + (box.Height * 0.66f));
                p.Mark("ui.balloonbattle.halo");
                p.Picture("ui.balloonbattle.halo", envelope.Scale(1.38f, 1.32f), (w, h) => UiRaster.RoundShadow(w, h, w * 0.16f, h * 0.15f, Math.Min(w, h) * 0.34f, Math.Min(w, h) * 0.07f, 0.9f, C.BalloonBattleGlow));
            }

            p.PushSquash(sx, sy, box.CenterX, box.CenterY);
            Picture(p, s_balloons[Math.Min(s_balloons.Length - 1, id)], box);
            int score = s.Entry ? BalloonBattleLook.Count(s.FromScore(id), s.ToScore(id), t) : s.FromScore(id) + (int)Math.Round((s.ToScore(id) - s.FromScore(id)) * swap);
            if (swap >= 1f)
            {
                score = s.ToScore(id);
            }

            (float nx, float ny, float nh) = BalloonBattleLook.Number(box);
            p.Mark("font.shop");
            p.Text(NumberText.Group(score), nx, ny, NavigationSkin.Balance, C.CreamTop, box.Width * 0.62f, nh / p.U(NavigationSkin.Balance.Size),
                new TextLook(C.CreamTop, C.CreamTop, C.BalloonBattleOutline, 0.16f, 0.06f, 0.25f));

            p.Mark("ui.balloonbattle.face");
            Box face = BalloonBattleLook.Face(box);
            p.FillCircle(face.CenterX, face.CenterY, face.Width / 2f, C.BalloonBattleRingLine);
            p.FillCircle(face.CenterX, face.CenterY, (face.Width / 2f) - Math.Max(1f, face.Width * 0.03f), C.BalloonBattleRing);
            Box inner = face.Scale(0.84f, 0.84f);
            AvatarItem avatar = me ? app.Meta.Profile.Avatar : AvatarCatalog.Get(AvatarCatalog.Prefix + rider + "_default") ?? AvatarCatalog.Default;
            Kit.AvatarPicture(p, inner, avatar, ring: false, radius: inner.Width / 2f);
            p.PopTransform();

            p.Mark("ui.balloonbattle.medal");
            int place = swap >= 0.5f ? s.ToPlace(id) : s.FromPlace(id);
            Box medal = BalloonBattleLook.Medal(box);
            if (place <= 3)
            {
                Picture(p, s_medals[place - 1], medal);
            }
            else
            {
                Box disc = medal.Scale(0.8f, 0.8f);
                p.FillCircle(disc.CenterX, disc.CenterY, disc.Width / 2f, C.GardenRaceMedalRim);
                p.FillCircle(disc.CenterX, disc.CenterY, (disc.Width / 2f) - (disc.Width * 0.09f), C.GardenRaceMedal);
            }

            Letters(p, s_numbers[Math.Min(s_numbers.Length - 1, place)], medal.Offset(0f, medal.Height * 0.02f), medal.Height * 0.5f, false);

            if (me)
            {
                p.Mark("ui.balloonbattle.you");
                Box pill = BalloonBattleLook.You(box);
                p.FillRound(pill.Offset(0f, pill.Height * 0.1f), pill.Height / 2f, C.BalloonBattleYouDeep);
                p.FillRound(pill, pill.Height / 2f, C.BalloonBattleYou);
                p.StrokeRound(pill, pill.Height / 2f, Math.Max(1f, pill.Height * 0.08f), C.CreamTop);
                p.Text(PlaytestText.T("balloonbattle.you"), pill.CenterX, pill.CenterY, NavigationSkin.Balance, C.CreamTop, pill.Width * 0.8f, pill.Height * 0.66f / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.CreamTop));
            }
        }

        /// <summary>The red back, his logo, the time left on the cream pill under it.</summary>
        private static void Header(IPainter p, DesignApp app, BalloonRegions r)
        {
            p.Mark("ui.balloonbattle.header");
            Picture(p, s_logo, r.Logo);
            p.Mark("ui.back.red");
            float press = !app.DrawingCovered && p.Pressed(r.Back) ? 0.92f : 1f;
            p.PushTransform(0f, 0f, press, r.Back.CenterX, r.Back.CenterY);
            bool drawn = Kit.OwnerPicture(p, MakeoverScreen.BackPicture, r.Back);
            p.PopTransform();
            if (!drawn)
            {
                Kit.RoundButton(p, r.Back.CenterX, r.Back.CenterY, r.Back.Width, "ui.close", !app.DrawingCovered ? app.CloseOverlay : (Action?)null);
            }
            else if (!app.DrawingCovered)
            {
                p.Hit(Kit.Touch(p, r.Back), app.CloseOverlay);
            }

            p.Mark("ui.balloonbattle.timer");
            Box pill = r.Timer;
            p.FillRound(pill.Offset(0f, pill.Height * 0.08f), pill.Height / 2f, C.BalloonBattleTimerRim);
            p.FillRound(pill, pill.Height / 2f, C.BalloonBattleTimer);
            p.StrokeRound(pill, pill.Height / 2f, Math.Max(1f, pill.Height * 0.05f), C.BalloonBattleTimerRim);
            float icon = pill.Height * 0.62f;
            Box watch = Box.FromCenter(pill.Left + (pill.Height * 0.62f), pill.CenterY, icon, icon);
            p.Picture("ui.offer.stopwatch", watch, (w, h) => UiRaster.Stopwatch(Math.Max(w, h), C.MedalGold, C.CreamFace, C.InkBrown));
            Letters(p, app.Balloon.TimerText(app.LocalNow), new Box(watch.Right, pill.Top, pill.Right - (pill.Height * 0.3f), pill.Bottom), pill.Height * 0.6f, false);
        }

        /// <summary>The win streak on Garden Race's plates (the current one bigger, the fire over it) and "Level N".</summary>
        private static void Footer(IPainter p, DesignApp app, BalloonRegions r, GardenRaceGame g, bool live)
        {
            p.Mark("ui.balloonbattle.streak");
            int n = GardenRacePlan.Multipliers.Count;
            int current = Math.Min(n - 1, g.Streak);
            // Garden Race's multiplier plates (his done, current and next pictures), overlapping a little as on his footer.
            float pitch = r.Streak.Width / (n - 1 + GardenRaceLook.StreakWidth / GardenRaceLook.StreakPitch);
            float plateW = pitch * GardenRaceLook.StreakWidth / GardenRaceLook.StreakPitch;
            float plateH = Math.Min(r.Streak.Height, plateW * GardenRaceLook.StreakHeight / GardenRaceLook.StreakWidth);
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < n; i++)
                {
                    if ((i == current) != (pass == 1))
                    {
                        continue;
                    }

                    bool now = i == current;
                    float scale = now ? GardenRaceLook.CurrentScale : 1f;
                    Box slot = Box.FromCenter(r.Streak.Left + (pitch * i) + (plateW / 2f), r.Streak.CenterY, plateW * scale, plateH * scale);
                    Stretch(p, s_streak[now ? 1 : i < current ? 0 : 2], slot);
                    string text = PlaytestText.F("offer.times", GardenRacePlan.Multipliers[i]);
                    Box line = slot.Offset(slot.Width * 0.012f, slot.Height * 0.02f);
                    float size = plateH * 0.49f * scale;
                    if (now)
                    {
                        p.Text(text, line.CenterX, line.CenterY, NavigationSkin.Balance, C.CreamTop, line.Width * 0.8f, size / p.U(NavigationSkin.Balance.Size), new TextLook(C.CreamTop, C.CreamTop, C.InkBrown, 0.18f, 0f, 0f));
                        Picture(p, s_fire, Box.FromCenter(slot.CenterX, slot.Top - (plateH * 0.12f), plateH * 0.62f, plateH * 0.62f));
                    }
                    else
                    {
                        Rgba ink = i < current ? C.GardenRaceDone : C.InkBrown;
                        p.Text(text, line.CenterX, line.CenterY, NavigationSkin.Balance, ink, line.Width * 0.8f, size / p.U(NavigationSkin.Balance.Size), TextLook.Plain(ink));
                    }
                }
            }

            p.Mark("ui.balloonbattle.play");
            string label = PlaytestText.F("common.level", NumberText.Group(app.Meta.CurrentLevel));
            Kit.PrimaryButton(p, r.Play, label, live && app.CanStartLevel ? () => Play(app) : (Action?)null, T.ButtonLarge with { Size = r.Play.Height * 0.42f / p.Scale });
        }

        /// <summary>A picture stretched to <paramref name="box"/>.</summary>
        private static void Stretch(IPainter p, string picture, Box box)
        {
            if (p.SpriteSize(picture) is (int Width, int Height) size && size.Width > 0)
            {
                p.SpritePart(picture, new Box(0f, 0f, size.Width, size.Height), box);
            }
        }

        /// <summary>The level: the page closes and the next level of the main run starts.</summary>
        private static void Play(DesignApp app)
        {
            app.CloseOverlay();
            app.StartLevel();
        }

        /// <summary>A chest's prize under it (the chest of place <paramref name="chest"/> + 1, at its holder's basket).</summary>
        private static void Tooltip(IPainter p, BalloonRegions r, BalloonBattleSession s, int chest)
        {
            p.Mark("ui.balloonbattle.tooltip");
            int holder = 0;
            for (int id = 0; id < 5; id++)
            {
                holder = s.ToPlace(id) == chest + 1 ? id : holder;
            }

            Box held = BalloonBattleLook.Chest(s_drawn[holder]);
            float w = r.Unit * 330f, h = r.Unit * 150f;
            float cx = Math.Max(r.Safe.Left + (w / 2f), Math.Min(r.Safe.Right - (w / 2f), held.CenterX));
            Box box = Box.FromCenter(cx, held.Bottom + (h / 2f) + (r.Unit * 14f), w, h);
            p.FillRound(box.Offset(0f, r.Unit * 6f), r.Unit * 26f, C.BalloonBattleTimerRim);
            p.FillRound(box, r.Unit * 26f, C.BalloonBattleTimer);
            p.StrokeRound(box, r.Unit * 26f, Math.Max(1f, r.Unit * 4f), C.BalloonBattleTimerRim);
            GardenRaceScreen.PrizeRow(p, GardenRacePlan.Prizes[chest], box.Inset(w * 0.08f, h * 0.18f));
        }

        /// <summary>The race's result: "Race over!", the place, its chest and prize, and Claim (Next race past the third).</summary>
        private static void Result(IPainter p, DesignApp app, int place, float since, bool interactive)
        {
            p.Mark("ui.balloonbattle.result");
            CardRegions c = Kit.Card(p, ResultUnits, PlaytestText.T("gardenrace.over"), null, Kit.Pop(Math.Min(since, 1f)), sign: SignDecor.None);
            float y = c.Body.Top + p.U(20f);
            Letters(p, PlaytestText.F("gardenrace.place", place), new Box(c.Body.Left, y, c.Body.Right, y + p.U(50f)), p.U(46f), false);
            y += p.U(70f);
            float chestH = p.U(250f);
            GardenRacePrize? prize = GardenRacePlan.Prize(place);
            Box art = Box.FromCenter(c.Body.CenterX, y + (chestH / 2f), chestH * 1.3f, chestH);
            if (prize != null)
            {
                p.Mark("ui.balloonbattle.glow");
                p.Picture("ui.balloonbattle.glow", Box.FromCenter(art.CenterX, art.CenterY, art.Width * 1.3f, art.Width * 1.3f), (w, h) => UiRaster.PurchaseGlow(Math.Max(w, h), C.BalloonBattleGlow, C.CreamTop));
                Picture(p, s_chests[place - 1], art);
            }
            else
            {
                Picture(p, PlayerBalloon, art);
            }

            y += chestH + p.U(24f);
            if (prize != null)
            {
                GardenRaceScreen.PrizeRow(p, prize, new Box(c.Body.Left + p.U(60f), y, c.Body.Right - p.U(60f), y + p.U(120f)));
            }
            else
            {
                Letters(p, PlaytestText.T("gardenrace.no_prize"), new Box(c.Body.Left, y, c.Body.Right, y + p.U(120f)), p.U(36f), false);
            }

            y += p.U(120f) + p.U(36f);
            Box button = ScreenLayout.CardButton(c.Body, y, true, p.Scale);
            Kit.PrimaryButton(p, button, PlaytestText.T(prize != null ? "gardenrace.claim" : "gardenrace.next"), interactive ? () => app.Balloon.Race.TakeResult(app.LocalNow) : (Action?)null);
            Kit.EndCard(p);
        }

        /// <summary>The page's explainer: the balloons (win levels to fly higher), the chests, the streak.</summary>
        public static Explainer Guide(IPainter p, DesignApp app)
        {
            BalloonRegions r = Regions(p);
            float u = p.U(1f);
            var ex = new Explainer { Logo = (pp, box) => Picture(pp, s_logo, box), LogoBox = r.Logo };

            Box me = BalloonBox(r, app.Balloon, 0, BalloonBattleLook.EntrySeconds + 5f, 0f);
            var goal = new ExplainItem(PlaytestText.T("balloonbattle.explain.goal")) { CaptionUnits = 42f };
            (_, float goalLine, _) = Explainers.Caption(p, goal);
            bool below = me.CenterY < r.Field.CenterY;
            goal.At(p.Width / 2f, below ? me.Bottom + p.U(120f) + goalLine : me.Top - p.U(120f) - goalLine)
                .SpotCircle(me.CenterX, me.CenterY, (me.Height * 0.55f) / u)
                .ArrowTo(me, below ? ExplainerEdge.Bottom : ExplainerEdge.Top, below ? ExplainerEdge.Top : ExplainerEdge.Bottom, 0.5f);
            ex.Items.Add(goal);

            int leader = 0;
            for (int id = 0; id < 5; id++)
            {
                leader = app.Balloon.ToPlace(id) == 1 ? id : leader;
            }

            Box chest = BalloonBattleLook.Chest(BalloonBox(r, app.Balloon, leader, BalloonBattleLook.EntrySeconds + 5f, 0f));
            var prize = new ExplainItem(PlaytestText.T("balloonbattle.explain.chests")) { CaptionUnits = 42f };
            (_, float prizeLine, _) = Explainers.Caption(p, prize);
            prize.At(p.Width / 2f, chest.Bottom + p.U(140f) + prizeLine)
                .SpotCircle(chest.CenterX, chest.CenterY, (chest.Width * 0.75f) / u)
                .ArrowTo(chest, ExplainerEdge.Bottom, ExplainerEdge.Top, 0.5f);
            ex.Items.Add(prize);

            var row = new ExplainItem(PlaytestText.T("balloonbattle.explain.streak")) { CaptionUnits = 42f };
            (_, float rowLine, _) = Explainers.Caption(p, row);
            row.At(p.Width / 2f, r.Streak.Top - p.U(110f) - rowLine)
                .Spot(r.Streak, 6f, 26f)
                .ArrowTo(r.Streak, ExplainerEdge.Top, ExplainerEdge.Bottom, 0.5f);
            ex.Items.Add(row);
            return ex;
        }

        /// <summary>A picture fitted in <paramref name="box"/> (its proportions kept).</summary>
        private static void Picture(IPainter p, string picture, Box box)
        {
            if (!(p.SpriteSize(picture) is (int Width, int Height) size) || size.Width <= 0)
            {
                return;
            }

            float k = Math.Min(box.Width / size.Width, box.Height / size.Height);
            p.Sprite(picture, Box.FromCenter(box.CenterX, box.CenterY, size.Width * k, size.Height * k));
        }

        /// <summary>Brown letters (Lilita One) fitted in <paramref name="line"/>.</summary>
        private static void Letters(IPainter p, string text, Box line, float height, bool white)
        {
            p.Mark("font.shop");
            Rgba ink = white ? C.CreamTop : C.InkBrown;
            p.Text(text, line.CenterX, line.CenterY, NavigationSkin.Balance, ink, line.Width, height / p.U(NavigationSkin.Balance.Size), TextLook.Plain(ink));
        }
    }
}
