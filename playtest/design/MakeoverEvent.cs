using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// A makeover's asset slots (every part the page marks, <c>AssetSlots</c>), named once from the event's prefix so a frame builds
    /// no string: the page itself, the scene's ground, layers, shadows and sketch, the logo, the bar and its chests, the currency's
    /// plaque and icon, the markers and their price pills, the tooltips, the grand chest's avatars, the finale with its Skip, glint
    /// and rewards. Rooftop Romance's are <c>ui.minigame.rooftop.*</c>, its plaque <c>.hearts</c> and icon <c>.heart</c>.
    /// </summary>
    public sealed class MakeoverSlots
    {
        public MakeoverSlots(string prefix, string plaque, string icon, string preview = "preview")
        {
            Band = prefix + ".band";
            Back = prefix + ".back";
            Magnifier = prefix + ".magnifier";
            Preview = prefix + "." + preview;
            Page = prefix;
            Ground = prefix + ".ground";
            Layer = prefix + ".layer";
            Shadow = prefix + ".shadow";
            Sketch = prefix + ".sketch";
            Logo = prefix + ".logo";
            Progress = prefix + ".progress";
            Plaque = prefix + "." + plaque;
            Icon = prefix + "." + icon;
            Marker = prefix + ".marker";
            Pill = prefix + ".pill";
            Tip = prefix + ".tip";
            Choice = prefix + ".choice";
            Finale = prefix + ".finale";
            Skip = prefix + ".skip";
            Glint = prefix + ".glint";
            Reward = prefix + ".reward";
            Chest = prefix + ".chest";
        }

        public string Page { get; }

        /// <summary>The solid header's and footer's bands, the red back, the magnifier and the sketch's card (the owner's word of 2026-12-21).</summary>
        public string Band { get; }

        public string Back { get; }

        public string Magnifier { get; }

        public string Preview { get; }

        public string Ground { get; }

        public string Layer { get; }

        public string Shadow { get; }

        public string Sketch { get; }

        public string Logo { get; }

        public string Progress { get; }

        public string Plaque { get; }

        public string Icon { get; }

        public string Marker { get; }

        /// <summary>The price pill's picture key (cached by it; not a slot of its own).</summary>
        public string Pill { get; }

        public string Tip { get; }

        public string Choice { get; }

        public string Finale { get; }

        public string Skip { get; }

        public string Glint { get; }

        public string Reward { get; }

        public string Chest { get; }
    }

    /// <summary>
    /// A makeover's colours, each a design token (Rooftop Romance's <c>minigame.rooftop.*</c>): the outline of "Event Complete!"
    /// (the logo's), the spent price's letters in the currency's three tones, the marker's navy edge, blue ring and soft shade, the
    /// tooltip's face and ink, the finale's black, and the bar's tint.
    /// </summary>
    public sealed class MakeoverColors
    {
        public MakeoverColors(Rgba titleOutline, Rgba currencyTop, Rgba currency, Rgba currencyDeep, Rgba markerEdge, Rgba markerRing,
            Rgba markerShade, Rgba tipFace, Rgba tipInk, Rgba finaleBlack, ProgressTint tint)
        {
            TitleOutline = titleOutline;
            CurrencyTop = currencyTop;
            Currency = currency;
            CurrencyDeep = currencyDeep;
            MarkerEdge = markerEdge;
            MarkerRing = markerRing;
            MarkerShade = markerShade;
            TipFace = tipFace;
            TipInk = tipInk;
            FinaleBlack = finaleBlack;
            Tint = tint;
        }

        public Rgba TitleOutline { get; }

        public Rgba CurrencyTop { get; }

        public Rgba Currency { get; }

        public Rgba CurrencyDeep { get; }

        public Rgba MarkerEdge { get; }

        public Rgba MarkerRing { get; }

        public Rgba MarkerShade { get; }

        public Rgba TipFace { get; }

        public Rgba TipInk { get; }

        public Rgba FinaleBlack { get; }

        public ProgressTint Tint { get; }
    }

    /// <summary>
    /// A makeover event (the plan's Bloom Makeover, catalogue game 23: Rooftop Romance's terrace, <see cref="RooftopEvent"/>; the
    /// Earth Day pond next) as the generic page (<see cref="MakeoverScreen"/>) and session (<see cref="MakeoverSession"/>) play it:
    /// its data (the plan with its currency and optional cleanup, the data folder's file, the finale's video and sound, the scene's
    /// size, the slots' and the player texts' prefixes, the colours, the finale's still and blurred pictures, the hand) and its
    /// hooks (the scene's drawing and its own taps, the markers' anchors, how long each step appears, the logo, the currency's icon,
    /// the chests, the time left, extra header buttons, an overlay over the page, the first entry, the explainer). One instance
    /// a session: it may keep the scene's own state (an overlay shown, a hint), reset with the session (<see cref="Reset"/>).
    /// The player texts it asks for are its prefix and the kit's <see cref="MakeoverText"/> names (Strings_en.csv): its
    /// <see cref="MakeoverText.Names"/>, and with avatars in the grand chest <c>pick</c>, <c>one_of_two</c> (two or more) and
    /// <c>avatar.&lt;picture&gt;</c>; <c>MakeoverGameTests</c> checks them for every event (add a new event's prefix and plan there).
    /// </summary>
    public abstract class MakeoverEvent
    {
        private readonly Dictionary<string, string> _keys = new Dictionary<string, string>();

        // ---- The data --------------------------------------------------------------------------------------------------------

        /// <summary>The plan: steps, prices, dependencies, chapters, the grand chest, the currency, the cleanup.</summary>
        public abstract MakeoverPlan Plan { get; }

        /// <summary>The file in the app's data folder (written whole with a <c>.bak</c>), e.g. <c>rooftop-romance.txt</c>.</summary>
        public abstract string FileName { get; }

        /// <summary>The finale video's sound (<c>playtest/audio/&lt;name&gt;.m4a</c>).</summary>
        public abstract string TrackName { get; }

        /// <summary>The finale video's frames (<c>playtest/herovideo/&lt;prefix&gt;NNN.webp</c>), their count and rate.</summary>
        public abstract MakeoverVideo Video { get; }

        /// <summary>The scene's size in its own pixels, scaled as a whole on the page.</summary>
        public abstract float SceneWidth { get; }

        public abstract float SceneHeight { get; }

        /// <summary>The slots the page marks (<see cref="MakeoverSlots"/>), every one registered in <c>AssetSlots</c>.</summary>
        public abstract MakeoverSlots Slots { get; }

        /// <summary>The player texts' prefix in Strings_en.csv (<c>minigame.rooftop</c>).</summary>
        public abstract string TextPrefix { get; }

        /// <summary>The colours (design tokens).</summary>
        public abstract MakeoverColors Colors { get; }

        /// <summary>The finale's still (the video's last frame) and its blurred copy, by the painter's names.</summary>
        public abstract string Still { get; }

        public abstract string Blurred { get; }

        /// <summary>The marker's pointing glove by the painter's name (the drawn glove while it is missing).</summary>
        public abstract string HandPicture { get; }

        // ---- The texts -------------------------------------------------------------------------------------------------------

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

        /// <summary>A finale video frame by the painter's name (drawn as the heroes' takes, decoded on demand).</summary>
        public string FramePicture(int index) => PainterBase.HeroMotionPrefix + Video.FrameName(index);

        /// <summary>A video frame's blurred backdrop (<see cref="MakeoverVideo.BackdropName"/>).</summary>
        public string BackdropPicture(int index) => PainterBase.HeroMotionPrefix + Video.BackdropName(index);

        // ---- The hooks -------------------------------------------------------------------------------------------------------

        /// <summary>
        /// The page's regions on <paramref name="screen"/> (<see cref="MakeoverLook.Page"/>: the header, the bar and the plaque over
        /// the scene's top); Earth Day's puts the scene between a solid header and a footer (<see cref="EarthDayLook.Page"/>).
        /// </summary>
        public virtual MakeoverRegions Layout(Box screen, Box safe, float u)
        {
            MakeoverRegions r = MakeoverLook.Page(screen, safe, u, SceneWidth, SceneHeight);
            return HasFooter ? MakeoverLook.WithFooter(r) : r;
        }

        /// <summary>
        /// Whether the page's buttons stand in a footer at its foot (the owner's word of 2026-12-21: the red back at the left, the time
        /// in the middle, (i) and the magnifier at the right; <see cref="MakeoverLook.Footer"/>), on a solid band.
        /// </summary>
        public virtual bool HasFooter => false;

        /// <summary>Whether a solid band stands behind the header too (Earth Day's: its bar and plaque only).</summary>
        public virtual bool HeaderBand => false;

        /// <summary>The bands' colour and the line along their edge over the scene.</summary>
        public virtual Rgba BandColor => DesignTokens.Colors.EarthDayBand;

        public virtual Rgba BandEdgeColor => DesignTokens.Colors.EarthDayBandEdge;

        /// <summary>
        /// The owner's sketch of the finished scene by the painter's name (none: no magnifier): shown on the first entry once and from
        /// the magnifier, in a card over the darkened page (<see cref="MakeoverLook.SketchCard"/>), its caption the event's
        /// <c>sketch_note</c> and the magnifier's explainer <c>explain.magnifier</c>.
        /// </summary>
        public virtual string? SketchPicture => null;

        /// <summary>The page's close in <paramref name="box"/> (the red round close; Earth Day's red back since 2026-12-21), a tap on it <paramref name="onTap"/> (none: drawn only).</summary>
        public virtual void DrawClose(IPainter p, Box box, Action? onTap)
        {
            if (HasFooter)
            {
                MakeoverScreen.BackButton(p, this, box, onTap);
            }
            else
            {
                Kit.RoundButton(p, box.CenterX, box.CenterY, box.Width, "ui.close", onTap);
            }
        }

        /// <summary>At most this many hands at once (the first pieces that can be built, in the steps' order); all by default.</summary>
        public virtual int MaxHands => int.MaxValue;

        /// <summary>Whether the page shows the title as a logo in its header (Earth Day's does not since 2026-12-21).</summary>
        public virtual bool ShowsLogo => true;

        /// <summary>The cleanup items one tap on <paramref name="item"/> clears together (Earth Day's: its pile, swept into the bin); the item alone by default.</summary>
        public virtual IReadOnlyList<string> CleanupGroup(MakeoverSession s, string item) => new[] { item };

        /// <summary>Whether the cleanup is still showing its last tap (no new one, and no hand, meanwhile); never by default.</summary>
        public virtual bool CleanupBusy(MakeoverSession s, float now) => false;

        /// <summary>How long step <paramref name="step"/>'s appearance takes (the purchase waits meanwhile; a chapter's caption after it).</summary>
        public virtual float Seconds(int step) => MakeoverLook.AppearSeconds;

        /// <summary>
        /// The scene at <paramref name="now"/>: everything under the header, the bar and the markers (the backdrop round it, every
        /// layer the game's pieces show, the piece just built appearing, the sketch of what can be built, the cleanup items).
        /// </summary>
        public abstract void DrawScene(IPainter p, MakeoverRegions r, MakeoverSession s, float now);

        /// <summary>The scene's own taps (the cleanup items), registered under the markers' while the page is live and uncovered.</summary>
        public virtual void SceneTaps(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, float now)
        {
        }

        /// <summary>Where step <paramref name="step"/>'s marker stands in the scene (scene pixels); for the cleanup step, on <see cref="CleanupTarget"/>.</summary>
        public abstract (float X, float Y) Anchor(MakeoverSession s, int step);

        /// <summary>
        /// The cleanup item under the page point (<paramref name="x"/>, <paramref name="y"/>), if any: a tap on the cleanup's hand
        /// where it covers another item clears that one rather than the hand's (none by default).
        /// </summary>
        public virtual string? CleanupAt(MakeoverRegions r, MakeoverSession s, float x, float y) => null;

        /// <summary>The cleanup item the cleanup step's marker points at and its tap clears: the first one remaining (null: none).</summary>
        public virtual string? CleanupTarget(MakeoverSession s)
        {
            IReadOnlyList<string> remaining = s.Game.Remaining;
            return remaining.Count > 0 ? remaining[0] : null;
        }

        /// <summary>The title as the event's logo in <paramref name="box"/> (the header's, the explainer's).</summary>
        public abstract void DrawLogo(IPainter p, Box box);

        /// <summary>The currency's icon fitted to <paramref name="box"/> (the plaque, the price pills, the bubbles' token).</summary>
        public abstract void DrawCurrency(IPainter p, Box box);

        /// <summary>
        /// Chapter <paramref name="chapter"/>'s chest in <paramref name="box"/> (the bar's checkpoint, the finale's grand chest):
        /// <paramref name="grand"/> the last chapter's, <paramref name="open"/> once its chapter is done.
        /// </summary>
        public abstract void DrawChest(IPainter p, Box box, int chapter, bool grand, bool open);

        /// <summary>Chapter <paramref name="chapter"/>'s chest's prizes in its tooltip (<see cref="MakeoverLook.Prizes"/>).</summary>
        public virtual IReadOnlyList<HeartWeekPrize> Prizes(int chapter) => MakeoverLook.Prizes(Plan, chapter);

        /// <summary>The event's time left at <paramref name="app"/>'s now (the timer under the bar).</summary>
        public abstract TimeSpan TimeLeft(DesignApp app);

        /// <summary>Extra header buttons (a magnifier), drawn after the logo; <paramref name="taps"/> when they may take taps.</summary>
        public virtual void HeaderExtras(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, bool taps)
        {
        }

        /// <summary>
        /// An overlay of the event's own over the live page (a sketch to compare), drawn last with its own taps; true while it shows
        /// (the page's tooltip then stays shut).
        /// </summary>
        public virtual bool DrawOverlay(IPainter p, DesignApp app, MakeoverRegions r, MakeoverSession s, float now) => false;

        /// <summary>The system back while the page is open: true when the event's overlay took it (it closes).</summary>
        public virtual bool Back(MakeoverSession s, float now) => s.CloseSketch(now);

        /// <summary>The page opened from its bubble (the first entry's own show).</summary>
        public virtual void Entered(MakeoverSession s, float now)
        {
            if (SketchPicture != null && !s.Game.HasFlag(MakeoverLook.SketchSeen))
            {
                s.OpenSketch(now);
                s.Mark(MakeoverLook.SketchSeen);
            }
        }

        /// <summary>The session's jump or start over: the event's own state of the page forgotten.</summary>
        public virtual void Reset(MakeoverSession s, float now)
        {
        }

        /// <summary>The (i)'s explainer over the page (<see cref="MakeoverScreen.Guide"/>: the bar, the plaque, the hand).</summary>
        public virtual Explainer Guide(IPainter p, DesignApp app, MakeoverSession s) => MakeoverScreen.Guide(p, app, s);
    }
}
