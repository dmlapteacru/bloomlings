using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One reconstruction event's memory as the profile shows it: its launch (<c>MakeoverPlan.EventId</c>, the id it is kept under), its
    /// name's text key, its pictures (<see cref="MemoryCatalog.Photo"/>, <see cref="MemoryCatalog.Small"/>, <see cref="MemoryCatalog.Blur"/>),
    /// the small photo's part of the big one (as <c>tools/event-memories/prepare_memories.py</c> printed it), the picture in its stamp
    /// with its share of the stamp, its colour (the tape) and the deep one round its name, and the day shown when nobody knows the real one.
    /// </summary>
    public sealed record MemoryDef(string Id, string NameKey, string Picture, Box SmallPart, string Stamp, float StampShare, Rgba Accent, Rgba Deep, DateTime EventDay);

    /// <summary>
    /// The events whose final pictures the profile keeps (the owner's word of 2026-12-24). A new makeover event, or an event's next launch,
    /// adds its line here; the pages need nothing else. Its three pictures come from its finale video
    /// (<c>tools/event-memories/prepare_memories.py</c>) and stay in the game after the event is over.
    /// </summary>
    public static class MemoryCatalog
    {
        public static readonly MemoryDef Rooftop = new MemoryDef("rooftop_romance_2027", "minigame.rooftop.title", "memory-rooftop", new Box(0.1235f, 0.3908f, 0.8765f, 0.8562f),
            "bubble-rooftop", 0.66f, DesignTokens.Colors.MemoryRooftop, DesignTokens.Colors.MemoryRooftopDeep, new DateTime(2027, 2, 14, 0, 0, 0, DateTimeKind.Utc));

        public static readonly MemoryDef EarthDay = new MemoryDef("earth_day_2027", "minigame.earthday.title", "memory-earthday", new Box(0.0667f, 0.4201f, 0.9333f, 0.9551f),
            "bubble-earthday", 0.50f, DesignTokens.Colors.MemoryEarthDay, DesignTokens.Colors.MemoryEarthDayDeep, new DateTime(2027, 4, 22, 0, 0, 0, DateTimeKind.Utc));

        /// <summary>In the order the events come.</summary>
        public static IReadOnlyList<MemoryDef> All { get; } = new[] { Rooftop, EarthDay };

        /// <summary>The launches of <see cref="All"/>.</summary>
        public static IReadOnlyList<string> Ids { get; } = Launches();

        public static MemoryDef? ById(string id)
        {
            foreach (MemoryDef def in All)
            {
                if (def.Id == id)
                {
                    return def;
                }
            }

            return null;
        }

        /// <summary>The photo card's picture, the small photo's and the blurred background's in the Decor folder (opaque JPEG files, found with their extension).</summary>
        public static string Photo(MemoryDef def) => def.Picture + ".jpg";

        public static string Small(MemoryDef def) => def.Picture + "-small.jpg";

        public static string Blur(MemoryDef def) => def.Picture + "-blur.jpg";

        private static string[] Launches()
        {
            var ids = new string[All.Count];
            for (int i = 0; i < ids.Length; i++)
            {
                ids[i] = All[i].Id;
            }

            return ids;
        }
    }

    /// <summary>A photo's place: its middle, its paper's width and its tilt in degrees.</summary>
    public readonly struct PhotoPlace
    {
        public PhotoPlace(float x, float y, float wide, float turn)
        {
            X = x;
            Y = y;
            Wide = wide;
            Turn = turn;
        }

        public float X { get; }
        public float Y { get; }
        public float Wide { get; }
        public float Turn { get; }

        /// <summary>The small photo's paper, upright.</summary>
        public Box Paper => Box.FromCenter(X, Y, Wide, Wide * MemoryLaneLook.SmallPaperAspect);
    }

    /// <summary>A white photo at any size between the small one and the big one: its paper, its picture's window, the part of the big picture in it, its tilt and corners.</summary>
    public readonly struct PhotoShape
    {
        public PhotoShape(Box paper, Box picture, Box part, float turn, float radius)
        {
            Paper = paper;
            Picture = picture;
            Part = part;
            Turn = turn;
            Radius = radius;
        }

        public Box Paper { get; }
        public Box Picture { get; }
        public Box Part { get; }
        public float Turn { get; }
        public float Radius { get; }
    }

    /// <summary>One of the profile's two plaques: the slab, its icon, title, count's pill, arrow, and the well with its three places. <see cref="Unit"/> is what its parts are measured in (W, less where the plaque is low).</summary>
    public sealed record PlaqueRegions(Box Slab, Box Icon, Box Title, Box Count, Box Arrow, Box Well, Box Alert, float Unit)
    {
        /// <summary>The middle of place <paramref name="index"/> (0 to 2) across the well.</summary>
        public float PlaceX(int index) => Well.CenterX + ((index - 1) * Well.Width / 3f);
    }

    /// <summary>One medal's place on the Achievements plaque: the medal, its name, its pill, its NEW ribbon's left top and height.</summary>
    public readonly struct MedalPlace
    {
        public MedalPlace(Box art, Box name, Box pill, float ribbonX, float ribbonY, float ribbonHeight)
        {
            Art = art;
            Name = name;
            Pill = pill;
            RibbonX = ribbonX;
            RibbonY = ribbonY;
            RibbonHeight = ribbonHeight;
        }

        public Box Art { get; }
        public Box Name { get; }
        public Box Pill { get; }
        public float RibbonX { get; }
        public float RibbonY { get; }
        public float RibbonHeight { get; }
    }

    /// <summary>A memory's card on its page: the slab, the small photo, the name's room (<see cref="Name"/>, one or two lines and the day), View.</summary>
    public sealed record MemoryCardRegions(Box Card, PhotoPlace Photo, Box Name, Box View);

    /// <summary>The open photo card: its paper, the picture, the foot under it, the round stamp and the close.</summary>
    public sealed record PhotoCardRegions(Box Card, Box Picture, Box Name, Box Day, Box Stamp, Box Close);

    /// <summary>The achievements' page: the header, the count's slab with its bar, the list's window, a card's size, the note.</summary>
    public sealed record AwardsPageRegions(Box Safe, float W, PageHeader Header, Box Strip, Box Count, Box Bar, Box List, float First, float TileWidth, float TileHeight, float Gap, Box Note)
    {
        /// <summary>Card <paramref name="index"/>, three to a row, scrolled up by <paramref name="scroll"/>.</summary>
        public Box Tile(int index, float scroll)
        {
            float x = Strip.Left + ((index % 3) * (TileWidth + Gap)), y = First + ((index / 3) * (TileHeight + Gap)) - scroll;
            return new Box(x, y, x + TileWidth, y + TileHeight);
        }

        /// <summary>How far a list of <paramref name="count"/> cards scrolls: the last row clear of the note.</summary>
        public float MaxScroll(int count) => Math.Max(0f, Tile(count - 1, 0f).Bottom - (Note.Top - (W * 0.03f)));
    }

    /// <summary>
    /// A forced step of the guide: what stays lit, what the ring and the glove mark in it (the only place that takes a tap is
    /// <see cref="Lit"/> or <see cref="Ring"/>, as the step says), how dark the rest is, the bubble with its tail, the fingertip.
    /// </summary>
    public sealed record MemoryStep(string Key, Box Lit, Box Ring, float RadiusUnits, float Dark, Box Bubble, bool TailDown, float TailX, float HandX, float HandY);

    /// <summary>The photo on its way from the finished scene into the avatar, at one moment (<see cref="MemoryLaneLook.Flight"/>).</summary>
    public readonly struct MemoryFlightPose
    {
        public MemoryFlightPose(float x, float y, float wide, float turn, float paper, float alpha, float home, float veil, float flash, float travel)
        {
            X = x;
            Y = y;
            Wide = wide;
            Turn = turn;
            Paper = paper;
            Alpha = alpha;
            Home = home;
            Veil = veil;
            Flash = flash;
            Travel = travel;
        }

        public float X { get; }
        public float Y { get; }
        public float Wide { get; }
        public float Turn { get; }

        /// <summary>How much of the white paper is there: 0 the bare picture, 1 the photo with its foot.</summary>
        public float Paper { get; }
        public float Alpha { get; }

        /// <summary>How far Home has come in behind it, and how dark it still is.</summary>
        public float Home { get; }
        public float Veil { get; }

        /// <summary>The soft flash as the picture is taken.</summary>
        public float Flash { get; }

        /// <summary>The flight itself, 0 to 1.</summary>
        public float Travel { get; }
    }

    /// <summary>
    /// Memory Lane in the profile (the owner's word and choice of 2026-12-24: the final pictures of the reconstruction events kept in
    /// the profile, the white photo card, cream plaques; the plan is <c>product/plans/event-memories-2026-12-24.md</c>): the profile's two
    /// plaques (Achievements over Memory Lane), their pages, the photo card, the photo's flight from Collect into Home's avatar and the
    /// guide's three steps. Everything in shares of the safe width W, laid under the profile's own card
    /// (<see cref="ProfilePageLook"/>). Engine-free; the playtest draws it, Unity keeps its profile until it is ported.
    /// </summary>
    public static class MemoryLaneLook
    {
        /// <summary>The slot the photo's flight into the avatar is registered under.</summary>
        public const string FlightSlot = "ui.memory.flight";

        /// <summary>The big picture's height over its width, the small photo's window's, and the small photo's paper's.</summary>
        public const float PhotoAspect = 1.774f, SmallAspect = 1.0955f, SmallPaperAspect = 1.18f;

        /// <summary>The small photo's rim and foot, in shares of its width.</summary>
        public const float SmallRim = 0.055f, SmallFoot = 0.15f;

        /// <summary>A plaque's height in W where there is room, and the height its parts are measured for (lower plaques shrink them).</summary>
        public const float PlaqueShare = 0.60f, PlaqueUnitShare = 0.47f;

        /// <summary>The plaques' and the pages' lettering: every label is fitted into its box, so one style serves them.</summary>
        public static readonly TypeStyle Letters = ProfilePageLook.TitleType;

        private static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;

        private static float Mix(float a, float b, float k) => a + ((b - a) * k);

        private static float Smooth(float t)
        {
            t = Clamp01(t);
            return t * t * (3f - (2f * t));
        }

        /// <summary>The part of a motion from <paramref name="from"/> lasting <paramref name="seconds"/>, 0 to 1.</summary>
        public static float In(float t, float from, float seconds) => Clamp01((t - from) / seconds);

        // ---- The profile's plaques ----

        /// <summary>
        /// The two plaques under the player's card: 0.60 W tall each, 0.05 W apart; on a shorter screen closer together and as tall as
        /// it allows, the achievements (with their names and pills) the larger, their parts smaller only once a plaque is under 0.47 W.
        /// </summary>
        public static (PlaqueRegions Awards, PlaqueRegions Memories) Plaques(ProfilePageRegions r, float countWidth, float memoriesWidth)
        {
            float w = r.W, top = r.Card.Bottom + (w * 0.055f), gap = w * 0.05f, bottom = r.Safe.Bottom - (w * 0.03f), tall = w * PlaqueShare;
            float first = tall, second = tall;
            if ((tall * 2f) + gap > bottom - top)
            {
                top -= w * 0.008f;
                gap = w * 0.034f;
                float both = Math.Max(w * 0.2f, bottom - top - gap);
                first = Math.Min(tall, both * 0.535f);
                second = both - first;
            }

            var awards = new Box(r.Card.Left, top, r.Card.Right, top + first);
            return (Plaque(awards, w, countWidth), Plaque(new Box(r.Card.Left, awards.Bottom + gap, r.Card.Right, awards.Bottom + gap + second), w, memoriesWidth));
        }

        /// <summary>A plaque's parts: the icon and the title at the left, the count's pill (<paramref name="countWidth"/> of W for its text) and the round arrow at the right, the well under them.</summary>
        public static PlaqueRegions Plaque(Box slab, float w, float countWidth)
        {
            float u = Math.Min(w, slab.Height / PlaqueUnitShare), row = slab.Top + (u * 0.075f), arrow = u * 0.098f;
            Box go = Box.FromCenter(slab.Right - (u * 0.045f) - (arrow / 2f), row, arrow, arrow);
            float pillHeight = u * 0.066f, pillWidth = Math.Max(pillHeight * 1.5f, (countWidth * u) + (pillHeight * 0.9f));
            var pill = new Box(go.Left - (u * 0.022f) - pillWidth, row - (pillHeight / 2f), go.Left - (u * 0.022f), row + (pillHeight / 2f));
            Box icon = Box.FromCenter(slab.Left + (u * 0.096f), row, u * 0.112f, u * 0.112f);
            var title = new Box(icon.Right + (u * 0.016f), row - (u * 0.05f), pill.Left - (u * 0.02f), row + (u * 0.05f));
            var well = new Box(slab.Left + (u * 0.032f), slab.Top + (u * 0.148f), slab.Right - (u * 0.032f), slab.Bottom - (u * 0.034f));
            Box alert = Box.FromCenter(slab.Right - (u * 0.024f), slab.Top + (u * 0.016f), u * 0.066f, u * 0.066f);
            return new PlaqueRegions(slab, icon, title, pill, go, well, alert, u);
        }

        /// <summary>The count's text height in its pill, a share of the pill's.</summary>
        public const float CountShare = 0.62f;

        /// <summary>"Next goals" over the well's three places once nothing is new.</summary>
        public static Box GoalsLine(PlaqueRegions p) => Box.FromCenter(p.Well.CenterX, p.Well.Top + (p.Unit * 0.034f), p.Well.Width * 0.6f, p.Unit * 0.050f);

        /// <summary>Medal <paramref name="index"/>'s place: under the "Next goals" line when <paramref name="goals"/>, else from the well's top; clear of the well's edges on every screen.</summary>
        public static MedalPlace Medal(PlaqueRegions p, int index, bool goals)
        {
            float u = p.Unit, cell = p.Well.Width / 3f, name = u * 0.052f, foot = u * 0.060f, head = goals ? u * 0.052f : 0f;
            float side = Math.Max(u * 0.04f, Math.Min(Math.Min(cell * 0.92f, u * 0.27f), p.Well.Height - head - name - foot - (u * (goals ? 0.030f : 0.044f))));
            float free = Math.Max(0f, p.Well.Height - head - side - name - foot), top = p.Well.Top + head + (free * (goals ? 0.55f : 0.40f)), x = p.PlaceX(index);
            Box art = Box.FromCenter(x, top + (side / 2f), side, side);
            float ribbon = side * 0.20f;
            return new MedalPlace(art, Box.FromCenter(x, art.Bottom + (name / 2f), cell, name),
                Box.FromCenter(x, art.Bottom + name + (foot * 0.5f), Math.Min(cell * 0.74f, u * 0.23f), u * 0.044f),
                Math.Max(p.Well.Left + (u * 0.006f), x - (side * 0.54f)), art.Top - (u * 0.002f), ribbon);
        }

        /// <summary>Photo <paramref name="index"/>'s place in Memory Lane's well.</summary>
        public static PhotoPlace PlaquePhoto(PlaqueRegions p, int index)
        {
            float wide = Math.Min(p.Unit * 0.244f, p.Well.Height * 0.70f);
            return new PhotoPlace(p.PlaceX(index), p.Well.CenterY, wide, index == 0 ? -5f : index == 1 ? 3f : -3f);
        }

        /// <summary>How long the plaques take to come up when the page opens, when the newest photo drops onto its place and for how long, and the step of a seen medal giving its place to the next goal.</summary>
        public const float RiseSeconds = 0.45f, DropAt = 0.40f, DropSeconds = 0.55f, SwapAt = 0.35f, SwapSeconds = 1.0f;

        /// <summary>How far plaque <paramref name="index"/> has come up <paramref name="since"/> seconds after the page opened.</summary>
        public static float Rise(float since, int index) => Smooth((In(since, 0f, RiseSeconds) * 1.35f) - (0.35f * index));

        /// <summary>
        /// Place <paramref name="index"/> while the seen medals give way to the next goals, one after another, so the well is never empty:
        /// the seen one shrinking away (<c>Goal</c> false) or the goal popping in (true), at its scale.
        /// </summary>
        public static (bool Goal, float Scale) Swap(float since, int index)
        {
            float k = Clamp01((In(since, SwapAt, SwapSeconds) * 1.9f) - (0.45f * index));
            return k < 0.5f ? (false, 1f - Smooth(k * 2f)) : (true, Smooth((k - 0.5f) * 2f));
        }

        // ---- The achievements' page ----

        /// <summary>The page: the count with its bar on a slab where the profile's card stands, three cards to a row under it, the note over the screen's bottom.</summary>
        public static AwardsPageRegions Awards(float width, float height, Insets insets)
        {
            ProfilePageRegions r = ProfilePageLook.Page(width, height, insets);
            float w = r.W;
            var strip = new Box(r.Card.Left, r.Card.Top, r.Card.Right, r.Card.Top + (w * 0.13f));
            float gap = w * 0.0141f, tile = (strip.Width - (2f * gap)) / 3f, bar = w * 0.05f;
            var list = new Box(0f, strip.CenterY, width, height);
            return new AwardsPageRegions(r.Safe, w, r.Header, strip,
                new Box(strip.Left + (w * 0.045f), strip.Top, strip.Left + (w * 0.25f), strip.Bottom),
                new Box(strip.Left + (w * 0.26f), strip.CenterY - (bar / 2f), strip.Right - (w * 0.045f), strip.CenterY + (bar / 2f)),
                list, strip.Bottom + (w * 0.05f), tile, tile * ProfilePageLook.TileAspect, gap,
                Box.FromCenter(r.Safe.CenterX, r.Safe.Bottom - (w * 0.045f), w * 0.62f, w * 0.078f));
        }

        /// <summary>The check or the padlock at an achievement card's top right corner.</summary>
        public static Box TileMark(Box tile, float w) => Box.FromCenter(tile.Right - (w * 0.036f), tile.Top + (w * 0.038f), w * 0.066f, w * 0.066f);

        // ---- Memory Lane's page ----

        /// <summary>A card's height and the room between two, in W.</summary>
        public const float CardShare = 0.54f, CardGapShare = 0.05f;

        /// <summary>Card <paramref name="index"/> of the list, scrolled up by <paramref name="scroll"/>: the photo at the left, the name with its day over View at the right.</summary>
        public static MemoryCardRegions Card(ProfilePageRegions r, int index, float scroll)
        {
            float w = r.W, tall = w * CardShare, top = r.Card.Top + (index * (tall + (w * CardGapShare))) - scroll;
            var card = new Box(r.Card.Left, top, r.Card.Right, top + tall);
            float x = card.Left + (w * 0.667f), high = w * 0.135f;
            Box view = Box.FromCenter(x, card.Bottom - (w * 0.045f) - (high / 2f), w * 0.40f, high);
            var photo = new PhotoPlace(card.Left + (w * 0.218f), card.CenterY - (w * 0.002f), w * 0.342f, index % 2 == 0 ? -4f : 3f);
            return new MemoryCardRegions(card, photo, new Box(x - (w * 0.235f), card.Top, x + (w * 0.235f), view.Top), view);
        }

        /// <summary>How far a list of <paramref name="cards"/> (the empty last one among them) scrolls.</summary>
        public static float MaxScroll(ProfilePageRegions r, int cards) =>
            Math.Max(0f, Card(r, Math.Max(0, cards - 1), 0f).Card.Bottom + (r.W * 0.05f) - r.Safe.Bottom);

        /// <summary>The name's line height and the day's in W, and where a block of <paramref name="lines"/> name lines with its day starts in the name's room.</summary>
        public const float NameShare = 0.088f, DayShare = 0.062f;

        public static float NameTop(MemoryCardRegions c, float w, int lines) => c.Name.Top + ((c.Name.Height - (lines * w * NameShare) - (w * DayShare)) * 0.55f);

        // ---- The photo card ----

        /// <summary>The white photo card in the middle of the safe area: a rim of 0.042 W, a foot of 0.185 W with the name, the day and the stamp, the close over its top right corner; on a short screen as tall as fits.</summary>
        public static PhotoCardRegions Photo(float width, float height, Insets insets)
        {
            Box safe = ScreenLayout.SafeArea(width, height, insets);
            float w = Math.Min(safe.Width, safe.Height * 0.75f), close = w * 0.125f, rim = w * 0.042f, foot = w * 0.185f, over = w * 0.055f;
            float room = safe.Height - (w * 0.05f) - over, wide = w * 0.90f, tall = ((wide - (2f * rim)) * PhotoAspect) + rim + foot;
            if (tall > room)
            {
                tall = room;
                wide = ((room - rim - foot) / PhotoAspect) + (2f * rim);
            }

            Box card = Box.FromCenter(safe.CenterX, safe.Top + over + ((safe.Height - over) / 2f) - (w * 0.01f), wide, tall);
            var picture = new Box(card.Left + rim, card.Top + rim, card.Right - rim, card.Bottom - foot);
            float left = card.Left + (w * 0.05f), right = card.Right - (w * 0.22f), stamp = w * 0.158f;
            return new PhotoCardRegions(card, picture,
                new Box(left, picture.Bottom + (foot * 0.12f), right, picture.Bottom + (foot * 0.62f)),
                new Box(left + (w * 0.004f), picture.Bottom + (foot * 0.62f), right, picture.Bottom + (foot * 0.89f)),
                Box.FromCenter(card.Right - (w * 0.118f), picture.Bottom + (foot / 2f), stamp, stamp),
                Box.FromCenter(card.Right - (close * 0.24f), card.Top + (close * 0.20f), close, close));
        }

        /// <summary>The small photo at <paramref name="place"/>.</summary>
        public static PhotoShape SmallPhoto(PhotoPlace place, MemoryDef memory)
        {
            Box paper = place.Paper;
            float rim = place.Wide * SmallRim, foot = place.Wide * SmallFoot;
            return new PhotoShape(paper, new Box(paper.Left + rim, paper.Top + rim, paper.Right - rim, paper.Bottom - foot), memory.SmallPart, place.Turn, place.Wide * 0.035f);
        }

        /// <summary>
        /// The photo between the small one at <paramref name="from"/> (<paramref name="k"/> 0) and the open card (1): its paper, the picture's
        /// window and cut, and its tilt go together, so it never jumps from one shape to the other.
        /// </summary>
        public static PhotoShape Growing(PhotoPlace from, PhotoCardRegions to, MemoryDef memory, float k)
        {
            PhotoShape small = SmallPhoto(from, memory);
            Box Between(Box a, Box b) => new Box(Mix(a.Left, b.Left, k), Mix(a.Top, b.Top, k), Mix(a.Right, b.Right, k), Mix(a.Bottom, b.Bottom, k));
            Box window = Between(small.Picture, to.Picture), part = Between(small.Part, new Box(0f, 0f, 1f, 1f));
            if (k > 0f && k < 1f)
            {
                // The cut follows the window's proportions, so nothing in the picture stretches on the way.
                float wide = part.Height * PhotoAspect * window.Width / window.Height;
                part = wide < part.Width
                    ? Box.FromCenter(part.CenterX, part.CenterY, wide, part.Height)
                    : Box.FromCenter(part.CenterX, part.CenterY, part.Width, part.Width * window.Height / (window.Width * PhotoAspect));
            }

            return new PhotoShape(Between(small.Paper, to.Card), window, part, Mix(from.Turn, 0f, k), Mix(small.Radius, to.Card.Width * 0.0245f, k));
        }

        /// <summary>The photo opening and closing, in seconds; the close coming on, and the shine over the picture.</summary>
        public const float OpenSeconds = 0.52f, CloseSeconds = 0.46f, CloseShows = 0.60f, ShineAt = 0.75f, ShineSeconds = 0.7f;

        /// <summary>How open the photo is <paramref name="since"/> seconds after View, <paramref name="closing"/> seconds after its close (below 0: open).</summary>
        public static float Opened(float since, float closing) => closing >= 0f ? 1f - Smooth(In(closing, 0f, CloseSeconds)) : Smooth(In(since, 0f, OpenSeconds));

        /// <summary>The name, the day, the stamp and the tape come in over the last part of the growing.</summary>
        public static float Written(float k) => Clamp01((k - 0.55f) / 0.45f);

        // ---- The photo's flight ----

        /// <summary>After Collect: the rewards gone and the finished scene sharp over the screen, how long it holds at least, and at most (Home's pictures being made meanwhile).</summary>
        public const float SharpSeconds = 0.40f, HoldSeconds = 1.05f, LongestHold = 2.8f;

        /// <summary>From the picture's taking: it is a photo over Home, it flies, it lands in the avatar, the "!" pops, the guide may begin.</summary>
        public const float ShrunkAt = 0.60f, FlyAt = 1.85f, LandAt = 2.85f, MarkAt = 3.0f, FlightSeconds = 3.35f;

        /// <summary>The scene's slow swell while it holds, so nothing stands still: its scale after <paramref name="since"/> seconds.</summary>
        public static float Swell(float since) => 1f + (0.018f * Math.Max(0f, since));

        private const float DriftFrom = ShrunkAt * 0.7f;

        /// <summary>How far the hanging photo has drifted, 0 to 1 as it flies off.</summary>
        public static float Drift(float t) => In(t, DriftFrom, FlyAt - DriftFrom);

        /// <summary>
        /// The flight <paramref name="t"/> seconds after the picture was taken, from the scene at the screen's width (at
        /// <paramref name="swell"/>) to the avatar: a soft flash, the picture growing its white paper as it shrinks over Home, a slow drift
        /// of about a second, then an arc up into the avatar, where it is gone. A tap that sent it off early leaves the drift where it was
        /// (<paramref name="drifted"/>, below 0: none did), and it goes on from there.
        /// </summary>
        public static MemoryFlightPose Flight(float t, float width, float height, float w, Box avatar, float swell = 1f, float drifted = -1f)
        {
            float home = Smooth(In(t, 0.10f, ShrunkAt - 0.10f)), k = Smooth(In(t, 0f, ShrunkAt)), drift = drifted < 0f ? Drift(t) : Math.Min(1f, drifted + Drift(DriftFrom + (t - FlyAt))), e = Smooth(In(t, FlyAt, LandAt - FlyAt));
            float x = width / 2f, y = Mix(height / 2f, (height * 0.46f) - (drift * w * 0.02f), k), wide = Mix(width * swell, w * 0.58f, k), turn = (-4f * k) + (2f * drift);
            if (e > 0f)
            {
                (x, y) = Arc(e, x, y, width, height, avatar);
                wide = Mix(wide, w * 0.075f, e);
                turn = Mix(turn, 10f, e);
            }

            float flash = 0.75f * Math.Max(0f, 1f - (Math.Abs(t - 0.02f) / 0.12f));
            return new MemoryFlightPose(x, y, wide, turn, Smooth(In(t, 0.05f, 0.35f)), 1f - In(t, LandAt - 0.10f, 0.10f), home, 0.42f * home * (1f - In(t, LandAt, 0.25f)), flash, e);
        }

        private static (float X, float Y) Arc(float e, float x, float y, float width, float height, Box avatar)
        {
            float a = (1f - e) * (1f - e), b = 2f * e * (1f - e), c = e * e;
            return ((a * x) + (b * width * 0.62f) + (c * avatar.CenterX), (a * y) + (b * height * 0.16f) + (c * avatar.CenterY));
        }

        /// <summary>Sparkle <paramref name="index"/> trailing the photo at travel <paramref name="e"/>: its middle and size (0: not there).</summary>
        public static (float X, float Y, float Size) Trail(int index, float e, float t, float width, float height, float w, Box avatar)
        {
            if (e <= 0.02f || e >= 1f)
            {
                return (0f, 0f, 0f);
            }

            (float x, float y) = Arc(Math.Max(0f, e - (0.05f * (index + 1))), width / 2f, height * 0.45f, width, height, avatar);
            return (x + ((float)Math.Sin((index * 2.1f) + (t * 9f)) * w * 0.03f), y + ((float)Math.Cos((index * 1.7f) + (t * 8f)) * w * 0.03f), w * (0.030f - (0.003f * index)));
        }

        /// <summary>The "!" over an avatar's top right corner.</summary>
        public static Box AvatarAlert(Box avatar, float w) => Box.FromCenter(avatar.Right - (w * 0.010f), avatar.Top + (w * 0.012f), w * 0.060f, w * 0.060f);

        // ---- The guide ----

        /// <summary>The glove's side in reference units, and its fingertip's place in its picture (shares of the side).</summary>
        public const float GloveUnits = 190f, GloveTipX = 0.19f, GloveTipY = 0.03f;

        /// <summary>How long a step waits on its page before it comes on, so the page is seen first.</summary>
        public const float PlaqueStepAt = 1.35f, ViewStepAt = 0.95f;

        /// <summary>Step 1, on Home: the avatar.</summary>
        public static MemoryStep AvatarStep(float width, float height, Insets insets, Box avatar)
        {
            Box lit = Spotlight.HoleAround(avatar, DesignTokens.ScaleFor(width, height));
            return Step("memories.guide.avatar", width, height, insets, lit, lit, 40f, Spotlight.ScrimAlpha, false, lit.CenterX, lit.Bottom - (lit.Height * 0.26f));
        }

        /// <summary>Step 2, on the profile: Memory Lane's plaque, the fingertip on the new photo's white foot.</summary>
        public static MemoryStep PlaqueStep(float width, float height, Insets insets, PlaqueRegions memories, int photoIndex = 0)
        {
            Box lit = memories.Slab.Inset(-8f * DesignTokens.ScaleFor(width, height));
            PhotoPlace photo = PlaquePhoto(memories, Math.Min(2, photoIndex));
            float x = photo.X + (photo.Wide * 0.12f), y = photo.Paper.Bottom - (photo.Wide * 0.07f);
            Box safe = ScreenLayout.SafeArea(width, height, insets);
            float u = DesignTokens.ScaleFor(width, height);
            if (y > GloveLowest(safe, u))
            {
                // No room for the glove under the photo: it points from beside it, never over it.
                x = Math.Min(photo.X + (photo.Wide * 0.60f), safe.Right - (GloveUnits * (1f - GloveTipX) * u));
            }

            return Step("memories.guide.plaque", width, height, insets, lit, lit, 62f, Spotlight.ScrimAlpha, false, x, y);
        }

        /// <summary>Step 3, on Memory Lane's page: the first memory's card lit whole, the ring and the glove on its View.</summary>
        public static MemoryStep ViewStep(float width, float height, Insets insets, MemoryCardRegions card)
        {
            float u = DesignTokens.ScaleFor(width, height);
            return Step("memories.guide.view", width, height, insets, card.Card.Inset(-8f * u), card.View.Inset(-10f * u), 62f, 0.62f, true, card.View.CenterX, card.View.Bottom - (card.View.Height * 0.26f));
        }

        /// <summary>The lowest a fingertip may point: the whole glove stays on the screen.</summary>
        private static float GloveLowest(Box safe, float u) => safe.Bottom - (236f * u);

        private static MemoryStep Step(string key, float width, float height, Insets insets, Box lit, Box ring, float radius, float dark, bool below, float handX, float handY)
        {
            float u = DesignTokens.ScaleFor(width, height);
            Box safe = ScreenLayout.SafeArea(width, height, insets);
            SpotlightLayout layout = Spotlight.Layout(width, height, insets, ring, 1, icon: false, caption: false, hand: true);
            Box bubble = layout.Bubble;
            bool down = layout.TailDown && !below;
            // Under a lit card and the glove, or the bubble would cover what the player came for; else clear of the glove's cuff.
            bubble = below ? bubble.Offset(0f, lit.Bottom + (178f * u) - bubble.Top) : bubble.Offset(0f, down ? -6f * u : 26f * u);
            if (bubble.Bottom > safe.Bottom)
            {
                bubble = bubble.Offset(0f, safe.Bottom - bubble.Bottom);
            }

            // The whole glove stays on the screen.
            return new MemoryStep(key, lit, ring, radius, dark, bubble, down, layout.TailX, handX, Math.Min(handY, GloveLowest(safe, u)));
        }
    }
}
