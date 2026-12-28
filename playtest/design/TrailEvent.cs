using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>The trail events of this build: the only place a new one is registered.</summary>
    public static class TrailEvents
    {
        /// <summary>
        /// Each event by the <c>"page"</c> its series names in <c>content/events/events.json</c>: ONE LINE HERE gives that series its map page
        /// instead of the browsed bubble (a series whose page is not here is browsed).
        /// </summary>
        private static readonly (string Page, Func<TrailEvent> Make)[] Pages =
        {
            ("heartweek", () => new HeartWeekEvent()),
            ("egg_trail", () => new EggTrailEvent()),
        };

        /// <summary>A new event of page <paramref name="page"/>, or null when the build has none.</summary>
        public static TrailEvent? Make(string? page)
        {
            foreach ((string name, Func<TrailEvent> make) in Pages)
            {
                if (name == page)
                {
                    return make();
                }
            }

            return null;
        }

        private static Dictionary<string, string>? s_statsKeys;

        /// <summary>The text of a level of the round statistics' set <paramref name="set"/> ("Heart Week {0}"), or null when no event here has it.</summary>
        public static string? StatsKey(string set)
        {
            if (s_statsKeys == null)
            {
                s_statsKeys = new Dictionary<string, string>();
                foreach ((_, Func<TrailEvent> make) in Pages)
                {
                    string name = make().StatsSet;
                    s_statsKeys[name] = TrailText.StatsPrefix + name;
                }
            }

            return s_statsKeys.TryGetValue(set, out string? key) ? key : null;
        }
    }

    /// <summary>How a stop stands on the trail now.</summary>
    public enum TrailStopState
    {
        /// <summary>Further on.</summary>
        Ahead,

        /// <summary>The one the wins go to.</summary>
        Next,

        /// <summary>Reached, its reward not taken yet: a grand stop that waits (<see cref="TrailPlan.GrandWaits"/>).</summary>
        Waiting,

        /// <summary>Reached, its reward the player's.</summary>
        Reached,
    }

    /// <summary>A stop as the page draws it now (<see cref="TrailEvent.DrawStop"/>).</summary>
    public readonly struct TrailStop
    {
        /// <summary><see cref="Since"/> of a stop reached before this page's win: everything about it is long over.</summary>
        public const float Settled = 1000f;

        public TrailStop(int index, bool grand, Box box, TrailStopState state, float since, float clock, float press)
        {
            Index = index;
            Grand = grand;
            Box = box;
            State = state;
            Since = since;
            Clock = clock;
            Press = press;
        }

        public int Index { get; }

        public bool Grand { get; }

        /// <summary>Its place on the screen (not mirrored: the map's spot says when it is, <see cref="TrailSpot.Flip"/>).</summary>
        public Box Box { get; }

        public TrailStopState State { get; }

        /// <summary>The seconds since the win shown now reached it (its opening runs from there), −1 while it is not reached, <see cref="Settled"/> when it was reached before.</summary>
        public float Since { get; }

        /// <summary>The seconds since the page opened (idle motion).</summary>
        public float Clock { get; }

        /// <summary>Its size under the finger (<see cref="HomePromo.PressScale"/>; 1 untouched): an event with the cards' press draws it so.</summary>
        public float Press { get; }
    }

    /// <summary>The page's camera over its map: how much closer it stands and about which point of the screen (1: where it always is).</summary>
    public readonly struct TrailCamera
    {
        public TrailCamera(float zoom, float x, float y)
        {
            Zoom = zoom;
            X = x;
            Y = y;
        }

        /// <summary>The camera at rest.</summary>
        public static readonly TrailCamera Still = new TrailCamera(1f, 0f, 0f);

        public float Zoom { get; }

        public float X { get; }

        public float Y { get; }

        /// <summary>Where the camera shows what the page has in <paramref name="box"/>.</summary>
        public Box Seen(Box box) => new Box(X + ((box.Left - X) * Zoom), Y + ((box.Top - Y) * Zoom), X + ((box.Right - X) * Zoom), Y + ((box.Bottom - Y) * Zoom));

        /// <summary>
        /// A camera coming nearer to a thing at (<paramref name="x"/>, <paramref name="y"/>): about a point of the screen always, so no edge of the page comes
        /// into sight, and not at all once the player has scrolled the thing out of it.
        /// </summary>
        public static TrailCamera On(Box screen, float x, float y, float zoom)
        {
            float outside = Math.Max(Math.Max(screen.Top - y, y - screen.Bottom), 0f) / (0.18f * screen.Height);
            return new TrailCamera(1f + ((zoom - 1f) * (1f - Motion.Smooth(outside))), Math.Clamp(x, screen.Left, screen.Right), Math.Clamp(y, screen.Top, screen.Bottom));
        }
    }

    /// <summary>The slots every trail page marks (<c>AssetSlots</c>), named once from the event's prefix: the page, its map, its Level button.</summary>
    public sealed class TrailSlots
    {
        public TrailSlots(string prefix)
        {
            Page = prefix;
            Map = prefix + ".map";
            Level = prefix + ".level";
        }

        public string Page { get; }

        public string Map { get; }

        public string Level { get; }
    }

    /// <summary>
    /// A trail event (Heart Week, <see cref="HeartWeekEvent"/>, first; Easter's Egg Trail next): a map of stops over a series of levels, as
    /// the shared page (<see cref="TrailScreen"/>) and session (<see cref="TrailSession"/>) play it. Here is what is an event's own: its data
    /// (the plan, the file, the map, the texts' and slots' prefixes, Home's bubble, the colours, the round statistics' set), its times, the
    /// pictures the page may show, and its drawing. One instance a session: it may keep its page's own state, forgotten in <see cref="Reset"/>.
    /// Everything it draws is a function of the page's clock and the session's moments, so nothing jumps after a slow frame. The player texts
    /// it asks for are its prefix and the kit's <see cref="TrailText"/> names; a new event adds its line to <c>TrailTextTests</c>.
    /// </summary>
    public abstract class TrailEvent
    {
        // ---- The data --------------------------------------------------------------------------------------------------------

        /// <summary>The plan: the launch, what the stops hold, whether the grand one waits, the window (<see cref="TrailPlans"/>).</summary>
        public abstract TrailPlan Plan { get; }

        /// <summary>The file in the app's data folder, e.g. <c>heart-week.txt</c>.</summary>
        public abstract string FileName { get; }

        /// <summary>The map: its tiles, the logo's size and the stops' places, as many as the plan's.</summary>
        public abstract TrailMap Map { get; }

        /// <summary>The player texts' prefix in Strings_en.csv (<c>heartweek</c>).</summary>
        public abstract string TextPrefix { get; }

        public abstract TrailSlots Slots { get; }

        /// <summary>Home's bubble: its key (the Settings switch remembers it), its Decor picture, and whether it stands in the right column.</summary>
        public abstract string BubbleKey { get; }

        public abstract string BubblePicture { get; }

        public virtual bool BubbleRight => false;

        /// <summary>Whether the bubble calls: a grand stop waits to be collected.</summary>
        public virtual bool Calling(TrailSession s) => s.Game.GrandWaiting;

        /// <summary>The bar's tint and the Level button's colours.</summary>
        public abstract ProgressTint Tint { get; }

        public abstract ColorSet LevelSet { get; }

        /// <summary>The colour behind the map while a tile is missing.</summary>
        public virtual Rgba Sky => C.ProgressBlueTop;

        /// <summary>The round statistics' set of its levels; their name there is <c>stats.level_&lt;set&gt;</c>.</summary>
        public abstract string StatsSet { get; }

        // ---- The times (seconds) ---------------------------------------------------------------------------------------------

        /// <summary>After a win the bar's fill waits this long as the page comes back, and grows this long; at its end a stop counts as reached.</summary>
        public virtual float FillDelay => TrailLook.FillDelay;

        public virtual float FillSeconds => TrailLook.FillSeconds;

        /// <summary>
        /// When the map glides on after a win reached stop <paramref name="stop"/>, from the page's coming back: after everything the event
        /// shows there.
        /// </summary>
        public virtual float GlideDelay(int stop) => TrailLook.GlideDelay;

        public virtual float GlideSeconds => TrailLook.GlideSeconds;

        /// <summary>A waiting grand stop: from the end of the last win's fill until it comes forward (<see cref="DrawFinale"/> runs from there).</summary>
        public virtual float GrandDelay => 0.5f;

        /// <summary>Its coming forward: a tap opens it only after this.</summary>
        public virtual float GrandEnterSeconds => 1f;

        /// <summary>Its opening: Collect takes a tap only after this. A page opened again on an open one starts here, everything out.</summary>
        public virtual float GrandOpenSeconds => 3f;

        /// <summary>Its going back after Collect: <see cref="DrawFinale"/> is still called this long.</summary>
        public virtual float GrandBackSeconds => 0.5f;

        // ---- The pictures the page asks for ahead ----------------------------------------------------------------------------

        /// <summary>
        /// The pictures the page may show at any moment (the logo, what moves over the map, the bar's icons), by the painter's names, made
        /// once (<see cref="Decor"/>). The page asks for them, its tiles and the lists below on every frame without waiting for one, so
        /// nothing is asked for first when it is due: from its first whole frame on the page is never held, and a picture that is late is
        /// left out until it is there. The preview's loading check (<c>TrailLoadingCheck</c>) fails on one that was not asked for in time.
        /// </summary>
        public abstract IReadOnlyList<string> Pictures { get; }

        /// <summary>Stop <paramref name="stop"/>'s own pictures, asked for while it is about a screen away or nearer (an egg's shell in its parts).</summary>
        public virtual IReadOnlyList<string> StopPictures(int stop) => Array.Empty<string>();

        /// <summary>The waiting grand stop's own pictures, asked for once the last stretch is walked.</summary>
        public virtual IReadOnlyList<string> GrandPictures => Array.Empty<string>();

        /// <summary>
        /// Draws, never shown, what the page may show later that is not in the lists above (a tooltip's icons, the rewards at the size they fly out
        /// with), so that a worker makes it once the page stands (<see cref="IPictureWarmer.Warm"/>). The default tooltips' pictures by default. The
        /// grand stop's show needs nothing here: it is drawn unseen by itself once the last stretch is walked.
        /// </summary>
        public virtual void WarmPictures(IPainter p, TrailRegions r, TrailSession s) => TrailScreen.WarmTips(p, s);

        /// <summary>A Decor picture's name for the painter: made once, kept by the event.</summary>
        protected static string Decor(string name) => PainterBase.DecorPrefix + name;

        private string[]? _tiles;
        private string? _barKey;

        /// <summary>The map's tiles by the painter's names, from the top.</summary>
        internal string[] TileNames
        {
            get
            {
                if (_tiles == null)
                {
                    _tiles = new string[Map.Tiles.Count];
                    for (int i = 0; i < _tiles.Length; i++)
                    {
                        _tiles[i] = Decor(Map.Tiles[i]);
                    }
                }

                return _tiles;
            }
        }

        /// <summary>The key of the bar's pictures.</summary>
        internal string BarKey => _barKey ??= TextPrefix + ".bar";

        // ---- The page's drawing, in its order --------------------------------------------------------------------------------

        /// <summary>The camera over the map, the trail, the stops and what flies over them (an egg opening closer); the header and the buttons stay.</summary>
        public virtual TrailCamera Camera(TrailRegions r, TrailSession s, float now) => TrailCamera.Still;

        /// <summary>
        /// What lies on the map's ground: the prints along the trail, up to <see cref="TrailSession.WinsBefore"/> there already and those of the
        /// win shown now coming since <see cref="TrailSession.WonAt"/>. None by default.
        /// </summary>
        public virtual void DrawTrail(IPainter p, TrailRegions r, TrailSession s, float now)
        {
        }

        /// <summary>What moves over the map behind the stops, <paramref name="clock"/> seconds into the page (clouds, balloons, butterflies).</summary>
        public virtual void DrawBehind(IPainter p, TrailRegions r, TrailSession s, float clock)
        {
        }

        /// <summary>How far a stop's drawing reaches out of its box, a share of the box's height (a stop only this much on the screen is still drawn).</summary>
        public virtual float StopReach => 0f;

        /// <summary>
        /// A stop, on the screen at least in part. A <see cref="TrailStopState.Waiting"/> one stands here until it comes forward
        /// (<see cref="TrailSession.GrandAt"/>), then <see cref="DrawFinale"/> shows it: the event leaves it out here meanwhile.
        /// </summary>
        public abstract void DrawStop(IPainter p, TrailRegions r, TrailSession s, in TrailStop stop);

        /// <summary>What flies over every stop, still under the camera (the rewards out of an open egg).</summary>
        public virtual void DrawAbove(IPainter p, TrailRegions r, TrailSession s, float now)
        {
        }

        /// <summary>The logo in <paramref name="box"/> (the header's, the explainer's).</summary>
        public abstract void DrawLogo(IPainter p, Box box);

        /// <summary>Stop <paramref name="stop"/> as the bar's checkpoint.</summary>
        public abstract void DrawStopIcon(IPainter p, int stop, Box box, bool grand);

        /// <summary>The next level's number on the Level button, in the event's own shape, and that shape's width for its height.</summary>
        public abstract void DrawNumber(IPainter p, Box box, string number);

        public virtual float NumberAspect => 1f;

        /// <summary>The Level button (<see cref="TrailScreen.LevelButton"/> in <see cref="LevelSet"/> with <see cref="DrawNumber"/>).</summary>
        public virtual void DrawLevel(IPainter p, DesignApp app, TrailRegions r, TrailSession s, bool live) => TrailScreen.LevelButton(p, app, r, s, live);

        /// <summary>
        /// The tooltip of the tapped stop and one just let go (<see cref="TrailSession.Tip"/>), called on every frame the page takes taps: the
        /// game's own (<see cref="RewardTips"/>) by default. Its bubble, and a tap anywhere else, close it.
        /// </summary>
        public virtual void DrawTip(IPainter p, TrailRegions r, TrailSession s, float now) => TrailScreen.Tip(p, r, s, now);

        /// <summary>How far the header and the buttons have left the page, up and down (0 there, 1 gone), as the grand stop comes forward.</summary>
        public virtual float Away(TrailSession s, float now) => 0f;

        /// <summary>
        /// A waiting grand stop's own show over the whole page (also drawn unseen for its pictures with a session of its own, so it changes nothing
        /// but by its taps), from its coming forward (<see cref="TrailSession.GrandAt"/>) until it is
        /// collected and back: with its taps, <see cref="TrailSession.OpenGrand"/>, <see cref="TrailSession.Pick"/>,
        /// <see cref="TrailSession.Collect"/> (the page's own take none meanwhile). <paramref name="live"/>: it may take them.
        /// </summary>
        public virtual void DrawFinale(IPainter p, DesignApp app, TrailRegions r, TrailSession s, float now, bool live)
        {
        }

        /// <summary>Once a frame before the drawing, for what happens once (a crack's sound).</summary>
        public virtual void Tick(DesignApp app, TrailSession s, float now)
        {
        }

        /// <summary>The (i)'s "How to play?" (<see cref="HowToPlay.Trail"/>): the event's levels, its way up, its stops and the grand one.</summary>
        public virtual Explainer Guide() => HowToPlay.Trail(this);

        /// <summary>The way up as a picture for it, in <paramref name="box"/> (<see cref="HowToPlay.MapPiece"/>).</summary>
        public void DrawWay(IPainter p, Box box) => HowToPlay.MapPiece(p, box, TileNames[Way.Tile], Way.Piece);

        /// <summary>The piece of the map that shows the way best: its tile and the square of it, in the picture's pixels.</summary>
        protected abstract (int Tile, Box Piece) Way { get; }

        /// <summary>The page's own state forgotten: it opens, comes back from a level, or starts over.</summary>
        public virtual void Reset(TrailSession s, float now)
        {
        }

        // ---- The texts -------------------------------------------------------------------------------------------------------

        private readonly Dictionary<string, string> _keys = new Dictionary<string, string>();

        /// <summary>The player text <paramref name="name"/> under the event's prefix.</summary>
        public string T(string name) => PlaytestText.T(Key(name));

        /// <summary>The player text <paramref name="name"/> under the event's prefix with its values.</summary>
        public string F(string name, params object[] values) => PlaytestText.F(Key(name), values);

        private string Key(string name)
        {
            if (!_keys.TryGetValue(name, out string? key))
            {
                key = TextPrefix + "." + name;
                _keys[name] = key;
            }

            return key;
        }

        // ---- What a stop holds -----------------------------------------------------------------------------------------------

        private (MakeoverChest? Of, IReadOnlyList<RewardCards.Item> Items)[]? _held, _told;

        /// <summary>
        /// What stop <paramref name="stop"/> gives: the plan's, but the grand one once reached what was written down for the player with it, so
        /// what the page shows is what Collect pays, whatever an update made of the plan meanwhile.
        /// </summary>
        public MakeoverChest ChestOf(TrailSession s, int stop) => (stop == Plan.Stops - 1 ? s.Game.Chest : null) ?? Plan.Chests[stop];

        /// <summary>
        /// What stop <paramref name="stop"/> gives as pictures with their counts, made once: the coins and the charges, then a frame, without the avatars
        /// to pick one of. An event may fly them out of the stop.
        /// </summary>
        internal IReadOnlyList<RewardCards.Item> Held(IPainter p, TrailSession s, int stop) => Kept(ref _held, p, ChestOf(s, stop), stop, told: false);

        /// <summary>The same for its tooltip: with avatars to pick from they are one reward, "1 of 2", as the player gets one.</summary>
        internal IReadOnlyList<RewardCards.Item> Told(IPainter p, TrailSession s, int stop) => Kept(ref _told, p, ChestOf(s, stop), stop, told: true);

        private IReadOnlyList<RewardCards.Item> Kept(ref (MakeoverChest? Of, IReadOnlyList<RewardCards.Item> Items)[]? kept, IPainter p, MakeoverChest chest, int stop, bool told)
        {
            kept ??= new (MakeoverChest?, IReadOnlyList<RewardCards.Item>)[Plan.Stops];
            if (!ReferenceEquals(kept[stop].Of, chest))
            {
                kept[stop] = (chest, Items(p, chest, told));
            }

            return kept[stop].Items;
        }

        private List<RewardCards.Item> Items(IPainter p, MakeoverChest chest, bool told)
        {
            var items = new List<RewardCards.Item>();
            foreach (HeartWeekPrize prize in TrailLook.Prizes(chest))
            {
                items.Add(prize.Coins ? RewardCards.CoinsItem(p, prize.Amount) : RewardCards.BoosterItem(prize.Booster!, prize.Amount));
            }

            if (chest.Frame is string frame)
            {
                items.Add(RewardCards.FrameReward(frame));
            }

            if (told && chest.Avatars.Count > 0 && AvatarCatalog.Get(chest.Avatars[0]) is AvatarItem first)
            {
                items.Add(chest.Avatars.Count > 1 && AvatarCatalog.Get(chest.Avatars[1]) is AvatarItem second
                    ? RewardCards.AvatarChoice(first, second, F(TrailText.ChoiceName, chest.Avatars.Count)) : RewardCards.AvatarReward(first));
            }

            return items;
        }
    }
}
