using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The parts of Slingshot+'s progress bar on the page (<see cref="SlingshotPhysicsLook.Progress"/>): its channel, the
    /// fill's well inside it, the chest at its right end, a booster checkpoint's size, and where its places run (<see cref="X"/>).
    /// </summary>
    public readonly struct SlingshotProgressParts
    {
        public SlingshotProgressParts(Box channel, Box well, Box chest, float checkpoint, float start, float end)
        {
            Channel = channel;
            Well = well;
            Chest = chest;
            Checkpoint = checkpoint;
            Start = start;
            End = end;
        }

        public Box Channel { get; }

        public Box Well { get; }

        public Box Chest { get; }

        /// <summary>A booster checkpoint's size (its icon's side).</summary>
        public float Checkpoint { get; }

        /// <summary>Where the places run on the page: 0 at the well's start, 1 at the chest's middle.</summary>
        public float Start { get; }

        public float End { get; }

        /// <summary>A place along the bar (<see cref="SlingshotPhysicsCheckpoints.At"/>, <see cref="SlingshotPhysicsCheckpoints.Fill"/>) on the page.</summary>
        public float X(float place) => Start + (place * (End - Start));
    }

    /// <summary>
    /// The physics slingshot's page (the owner's comparison prototype of 2026-12-13; laid out like the owner's storyboard since
    /// the 3D rework of 2026-12-14), engine-free: its own header and the checkpoints' progress bar (<see cref="Header"/>,
    /// <see cref="Progress"/>; the owner's word of 2026-12-14), the test button and the precomputed version's hint
    /// (<see cref="SlingshotLook.Page"/>) over one scene seen from the one fixed viewpoint of <see cref="PhysicsView"/> (no
    /// perspective): the table across the page's width in its upper middle with room over it for the tallest stage and a
    /// little sky, the garden's ground in front of and under it where what falls lands, and on the page's bottom Twig with
    /// the slingshot in the middle and the acorns' stack at its right (<see cref="AcornStack"/>). One <see cref="VolumeViewport"/> (<see cref="View"/>)
    /// maps the view plane (U along the table, V up; cells) to the page; a tap on a thing aims at a point of it, and Twig's
    /// wind-up shoots there (the owner's word of 2026-12-14: no pull, only a tap; <see cref="SlingshotWindUp"/>). It also
    /// holds the wind-up's band (<see cref="Draw"/>) and where the owner's frames of Twig with his slingshot stand
    /// (<see cref="TwigFrameBox"/>, <see cref="TwigSlingAnimation"/>), the acorn's flight into the scene and its drop after
    /// the strike, what falls behind the table fading out of sight, the page's shake and the combo's pop. It knows nothing of
    /// the physics library (the game, <c>SlingshotPhysicsGame</c>, does).
    /// </summary>
    public static class SlingshotPhysicsLook
    {
        /// <summary>
        /// The wind-up of a shot while the owner's frames of Twig are missing (the owner's word of 2026-12-14: the player only
        /// taps a thing, Twig pulls the slingshot and the acorn flies out): the seconds from the tap to the release, when the
        /// acorn leaves the pouch, and the band's snap forward after it, past the fork and back to rest. With the owner's frames
        /// their own times rule (<see cref="TwigSlingAnimation"/>).
        /// </summary>
        public const float WindUpSeconds = 0.32f, SnapSeconds = 0.18f;

        /// <summary>
        /// From one shot's tap to the next one's wind-up at the soonest (seconds; the owner's word of 2026-12-22: "about a second, and the
        /// second one can be shot"): as long as the owner's frames of Twig take to come back to rest, so his next draw begins where the last one
        /// ended. Whatever still falls, nothing else is waited for.
        /// </summary>
        public const float ReloadSeconds = 0.9f;

        /// <summary>
        /// A second tap this soon after a shot's first one and this near it (seconds; cells) is the same tap, a finger that knocked twice: it
        /// costs no second acorn.
        /// </summary>
        public const float SameTapSeconds = 0.3f, SameTapReach = 0.5f;

        /// <summary>
        /// How far the drawn pouch goes back by the release (cells on the page): down toward the viewer and a little across
        /// toward Twig at the left, as the owner's template pulls it (product/previews/slingshot-skins-2026-12-14/templates).
        /// </summary>
        public const float DrawDown = 1.05f * PageScale, DrawAcross = 0.15f * PageScale;

        /// <summary>The share of the wind-up the band takes to reach its full draw; it holds still there until the release.</summary>
        public const float DrawShare = 0.85f;

        /// <summary>The ring on the tapped point while Twig winds up: its radius at the tap and at the release (cells), and how fast it fades in (seconds).</summary>
        public const float AimRingFrom = 0.34f, AimRingTo = 0.22f, AimRingFadeIn = 0.08f;

        /// <summary>The acorn's pop where it hit, and the wait after the last break before the passage's first motion (<see cref="SlingshotPassage"/>), or the last chest (<see cref="ChestOpening"/>).</summary>
        public const float PopSeconds = 0.2f, ClearedDelay = 0.7f;

        /// <summary>The world's table and floor (<see cref="PhysicsView"/>): the table's length and thickness, the floor's height.</summary>
        public const float TableWidth = PhysicsView.TableWidth, TableThickness = PhysicsView.TableThickness, FloorY = PhysicsView.FloorY;

        /// <summary>
        /// How wide the widest table shows, a share of the page's width: the table as an object has no cloth hanging past its
        /// top, so it takes a little more than the owner's 80 % of 2026-12-14, and every thing on it with it.
        /// </summary>
        public const float TableShare = 0.86f;

        /// <summary>
        /// The size of what stands on the page's bottom (Twig, the slingshot, the acorns in the pouch), a share of what it was in
        /// cells while the table was 7 of them wide and took 80 % of the page: the things on the table have grown since, Twig is as
        /// big as ever.
        /// </summary>
        public const float PageScale = 0.8f / 7f * TableWidth / TableShare;

        /// <summary>
        /// The view plane's top kept clear over the table, in cells: the tallest stage (seven units of 0.64: 4.5; its back row
        /// shows a little higher, <see cref="PhysicsView.Back"/> · sin of the pitch) and a breath of sky over it.
        /// </summary>
        public const float SkyTop = 4.95f;

        /// <summary>
        /// The least of the page under the table's top line, in cells: the table's leg down to its foot on the ground (about 2),
        /// and under the foot the ground where things land, Twig's fork standing before it.
        /// </summary>
        public const float MinBelow = 2f + (2.75f * PageScale);

        /// <summary>
        /// The share of the page's spare height (on a taller phone) the sky takes, and at most how much (cells); the ground takes
        /// the rest. Most of it goes over the table, so the table stands low, near the player (the owner's word of 2026-12-14:
        /// "the table closer to the user's screen").
        /// </summary>
        public const float SkyShare = 0.8f, MaxExtraSky = 3f * PageScale;

        /// <summary>The slingshot's height and Twig's, in cells, standing on the page's bottom.</summary>
        public const float SlingCells = 1.9f * PageScale, HeroCells = 2.3f * PageScale;

        /// <summary>
        /// The acorns on the page's bottom line at the slingshot's right (the owner's sack, <see cref="AcornSack"/>, else the
        /// drawn <see cref="AcornStack"/>; the owner's words of 2026-12-15): their box's width (cells) and how far its left is
        /// from the pouch's middle (cells: past the fork's right tip).
        /// </summary>
        public const float StackCells = 1.7f * PageScale, StackFromPouch = 0.9f * PageScale;

        /// <summary>The garden's horizon behind the table (the far edge of its lawn), as a height of the view plane.</summary>
        public const float HorizonV = 1.5f;

        /// <summary>The pouch under the table's middle (the game's <c>PouchX</c>): the slingshot stands under the table's middle on every phone.</summary>
        public const float PouchX = PhysicsView.Mid;

        /// <summary>The page's shake: the knocks that move it, how long one shakes, how far a hard one moves it (cells), how fast it trembles.</summary>
        public const float ShakeFrom = 4f, ShakeSeconds = 0.32f, ShakeCells = 0.09f, ShakeHertz = 26f;

        /// <summary>The combo: the things gone one after another that make it, and how long its pop shows after the last: as long as the next one still counts (<c>SlingshotPhysicsGame.ComboKeep</c>).</summary>
        public const int ComboFrom = 3;

        public const float ComboSeconds = 1.4f;

        /// <summary>
        /// The acorn's size as it leaves the pouch (cells) and its size where it strikes, as a share of it: the game's acorn, 0.48 across
        /// (<c>SlingshotPhysicsGame.AcornRadius</c>, three quarters of a building thing), a little larger while it is nearer.
        /// </summary>
        public const float AcornCells = 0.55f, AcornFar = 0.48f / AcornCells;

        private static readonly float PitchCos = (float)Math.Cos(PhysicsView.Pitch), PitchSin = (float)Math.Sin(PhysicsView.Pitch);

        /// <summary>
        /// The page's regions: the header, the progress bar and the test button (<see cref="Header"/>), the precomputed
        /// version's hint;
        /// <see cref="SlingshotRegions.Shelves"/> the view plane over the table (its left and right the table's ends, its bottom
        /// the view plane's V = 0, its top the sky kept clear), <see cref="SlingshotRegions.Planks"/> the table's front band (its
        /// top on V = 0), <see cref="SlingshotRegions.Cell"/> the pixels a cell; and on the page's bottom line
        /// (<see cref="Floor"/>) Twig at the left (the drawn stand-in's; the owner's picture stands round the slingshot), the
        /// slingshot in the middle under the table's middle and the acorns' stack at its right
        /// (<see cref="SlingshotRegions.Acorns"/>; no reward card, the bar shows the rewards). The table fills <see cref="TableShare"/> of the width (fit by width) unless the page is too short for the scene
        /// (clamped by height); a taller phone's spare height goes to the sky (<see cref="SkyShare"/>, at most
        /// <see cref="MaxExtraSky"/> cells) and the ground.
        /// </summary>
        public static SlingshotRegions Page(Box safe, float u)
        {
            SlingshotRegions r = Header(SlingshotLook.Page(safe, u), safe, u);
            float areaTop = r.Test.Bottom + (18f * u);
            float stand = r.Hint.Top - (4f * u);
            float room = Math.Max(1f, stand - areaTop);
            float cell = Math.Min(safe.Width * TableShare / TableWidth, room / (SkyTop + MinBelow));
            float spare = Math.Max(0f, room - (cell * (SkyTop + MinBelow)));
            float sky = Math.Min(spare * SkyShare, MaxExtraSky * cell);
            float zero = areaTop + (SkyTop * cell) + sky;
            float left = safe.CenterX - (TableWidth * cell / 2f);
            float right = left + (TableWidth * cell);
            Box shelves = new Box(left, zero - (SkyTop * cell), right, zero);

            // The table's front band on the page: from the view plane's V = 0 down past its top's front face.
            float front = -(PhysicsView.Front * PitchSin) + TableThickness;
            Box planks = new Box(left, zero, right, zero + (front * cell));

            // On the page's bottom line: Twig at the left, the slingshot under the table's middle, the acorns' stack at its
            // right (the owner's word of 2026-12-15: no reward card, the bar says it; the acorns a stack by the slingshot).
            float heroH = HeroCells * cell;
            Box hero = new Box(safe.Left + (24f * u), stand - heroH, safe.Left + (24f * u) + (heroH * 0.8f), stand);
            float slingH = SlingCells * cell, slingW = slingH * 0.62f;
            float pouch = left + (PouchX * cell);
            Box sling = new Box(pouch - (slingW / 2f), stand - slingH, pouch + (slingW / 2f), stand);
            float stackW = StackCells * cell, stackH = stackW * AcornSack.Aspect;
            float stackLeft = Math.Min(pouch + (StackFromPouch * cell), safe.Right - (24f * u) - stackW);
            Box stack = new Box(stackLeft, stand - stackH, stackLeft + stackW, stand);
            return r with { Shelves = shelves, Planks = new[] { planks }, Cell = cell, Hero = hero, Acorns = stack, Reward = default, Sling = sling };
        }

        /// <summary>
        /// The header's sizes in reference units (the owner's word of 2026-12-14: "instead of the back button, info and close;
        /// the logo bigger; the progress bar at the top"): the side margin, the gap over it, the round buttons, the logo's height
        /// (about 1.5 times the old title place's logo on a 1080 px page) and its gap to the buttons, the timer pill, how much
        /// of the logo's height the bar's plaque rises over the logo's foot, the bar's side margin, height (40% taller since the
        /// owner's word of 2026-12-15) and gaps, and the row under it that holds the timer and the test button.
        /// </summary>
        public const float HeaderSide = 24f, HeaderTop = 12f, ButtonSize = 112f, LogoHeight = 210f, LogoGap = 16f,
            TimerWidth = 210f, TimerHeight = 56f, TimerOverLogo = 0.1f, BarSide = 12f, BarHeight = 184f, BarGap = 8f,
            AcornsGap = 6f, AcornsHeight = 84f;

        /// <summary>
        /// Slingshot+'s header over the precomputed page's regions: the info button at the top left (<see cref="SlingshotRegions.Info"/>),
        /// the close at the top right (<see cref="SlingshotRegions.Back"/>, which does what back did), the owner's logo between
        /// them (<see cref="SlingshotRegions.Title"/>, its aspect <see cref="SlingshotScenePictures.LogoAspect"/>, as tall as
        /// <see cref="LogoHeight"/> unless the room between the buttons is narrower), the checkpoints' progress bar under it, its
        /// stage plaque a little over the logo's foot (<see cref="SlingshotRegions.Bar"/>, <see cref="Progress"/>), and under
        /// the bar the timer's pill in the middle and the test button at the right.
        /// </summary>
        private static SlingshotRegions Header(SlingshotRegions r, Box safe, float u)
        {
            float top = safe.Top + (HeaderTop * u), side = HeaderSide * u, button = ButtonSize * u;
            Box info = new Box(safe.Left + side, top, safe.Left + side + button, top + button);
            Box close = new Box(safe.Right - side - button, top, safe.Right - side, top + button);
            float room = close.Left - info.Right - (2f * LogoGap * u);
            float logoH = Math.Min(LogoHeight * u, room / SlingshotScenePictures.LogoAspect);
            float logoW = logoH * SlingshotScenePictures.LogoAspect;
            float logoTop = safe.Top + (Math.Max(0f, HeaderTop - 6f) * u);
            Box logo = new Box(safe.CenterX - (logoW / 2f), logoTop, safe.CenterX + (logoW / 2f), logoTop + logoH);
            // The bar's stage plaque rises over the logo's foot as the timer did; the timer stands under the bar in the test
            // button's row (the owner's word of 2026-12-16: the plaque "Stage n/y" on every bar).
            float barTop = logo.Bottom - (logoH * TimerOverLogo) + (BarGap * u) + (ProgressBarLook.PlaqueRise * BarHeight * u);
            Box bar = new Box(safe.Left + (BarSide * u), barTop, safe.Right - (BarSide * u), barTop + (BarHeight * u));
            float w = safe.Width, acornsTop = bar.Bottom + (AcornsGap * u);
            Box test = new Box(safe.Right - side - (w * 0.36f), acornsTop + (6f * u), safe.Right - side, acornsTop + ((AcornsHeight - 6f) * u));
            Box timer = Box.FromCenter(safe.CenterX, test.CenterY, TimerWidth * u, TimerHeight * u);
            return r with { Back = close, Info = info, Title = logo, Timer = timer, Bar = bar, Test = test };
        }

        /// <summary>The progress bar's channel height, a booster checkpoint's size and the check on a reached one, as shares of the bar's height (the chest fills it).</summary>
        public const float ChannelShare = 0.52f, CheckpointShare = 0.74f, CheckShare = 0.4f;

        /// <summary>
        /// The parts of the progress bar <paramref name="bar"/>: the chest filling its height at its right end, the channel from
        /// the bar's start to under the chest's middle, the fill's well inside it, and the places along the bar from the well's
        /// start (0) to the chest's middle (1) (<see cref="SlingshotPhysicsCheckpoints.At"/>).
        /// </summary>
        public static SlingshotProgressParts Progress(Box bar)
        {
            float h = bar.Height, channelH = h * ChannelShare;
            Box chest = new Box(bar.Right - h, bar.Top, bar.Right, bar.Bottom);
            Box channel = new Box(bar.Left, bar.CenterY - (channelH / 2f), chest.CenterX + (h * 0.2f), bar.CenterY + (channelH / 2f));
            Box well = UiRaster.ProgressWell(channel);
            return new SlingshotProgressParts(channel, well, chest, h * CheckpointShare, well.Left, chest.CenterX);
        }

        /// <summary>The viewport of the scene: the view plane's origin (the table's left end on V = 0) and the pixels a cell.</summary>
        public static VolumeViewport View(SlingshotRegions r) => new VolumeViewport(r.Shelves.Left, r.Shelves.Bottom, r.Cell);

        /// <summary>The page's bottom line, where Twig, the slingshot and the acorns' stack stand.</summary>
        public static float Floor(SlingshotRegions r) => r.Sling.Bottom;

        /// <summary>A view-plane point (cells) on the page.</summary>
        public static (float X, float Y) ToScreen(SlingshotRegions r, float u, float v) =>
            (r.Shelves.Left + (u * r.Cell), r.Shelves.Bottom - (v * r.Cell));

        /// <summary>The view-plane point (cells) under a page point.</summary>
        public static (float X, float Y) ToWorld(SlingshotRegions r, float sx, float sy) =>
            ((sx - r.Shelves.Left) / r.Cell, (r.Shelves.Bottom - sy) / r.Cell);

        /// <summary>A world point (<see cref="PhysicsView"/>) on the page.</summary>
        public static (float X, float Y) Project(SlingshotRegions r, float x, float y, float z)
        {
            (float pu, float pv, _) = PhysicsView.Project(x, y, z);
            return ToScreen(r, pu, pv);
        }

        /// <summary>The camera's horizon on the page (y), where the background's goes (<see cref="SlingshotScenePictures.Backdrop"/>).</summary>
        public static float HorizonY(SlingshotRegions r) => ToScreen(r, 0f, PhysicsView.HorizonV).Y;

        /// <summary>The pouch at rest on the page, as a view-plane point (the drawn stand-in's band is drawn back from it).</summary>
        public static (float X, float Y) Pouch(SlingshotRegions r)
        {
            (float px, float py) = SlingshotLook.Pouch(r.Sling, 0f);
            return ToWorld(r, px, py);
        }

        /// <summary>
        /// The drawn stand-in's band <paramref name="since"/> seconds after the tap, as its draw: 0 at rest, easing in to 1 by
        /// <see cref="DrawShare"/> of <see cref="WindUpSeconds"/> and held there until the release; then it snaps forward past
        /// the fork (below 0, a damped swing) and settles back to rest by <see cref="SnapSeconds"/> after the release. 0 before a
        /// tap (a negative time) and after the snap.
        /// </summary>
        public static float Draw(float since)
        {
            if (!(since > 0f) || since >= WindUpSeconds + SnapSeconds)
            {
                return 0f;
            }

            if (since < WindUpSeconds)
            {
                float t = Math.Min(1f, since / (WindUpSeconds * DrawShare));
                return t * t * (3f - (2f * t));
            }

            float s = (since - WindUpSeconds) / SnapSeconds;
            float k = 1f - s;
            return k * k * k * (float)Math.Cos(2.5 * Math.PI * s);
        }

        /// <summary>The drawn pouch at a draw (<see cref="Draw"/>) on the page, in pixels: from rest, down and a little toward Twig.</summary>
        public static (float X, float Y) DrawnPouch(SlingshotRegions r, float draw)
        {
            (float x, float y) = SlingshotLook.Pouch(r.Sling, 0f);
            return (x - (DrawAcross * draw * r.Cell), y + (DrawDown * draw * r.Cell));
        }

        /// <summary>
        /// Where the owner's frames of Twig with his slingshot stand on the page (<see cref="TwigSlingAnimation"/>): their whole
        /// canvas at the template's scale (<see cref="TwigSlingAnimation.CanvasCell"/> px a cell), its feet line on the page's
        /// bottom line (<see cref="Floor"/>) and the release frame's pouch over the slingshot's place, under the table's middle
        /// (where the game's acorn way starts).
        /// </summary>
        public static Box TwigFrameBox(SlingshotRegions r, TwigSlingAnimation twig, float draw = 0f)
        {
            float k = r.Cell * PageScale / TwigSlingAnimation.CanvasCell;
            float kx = k, ky = k;
            if (twig.Still)
            {
                // The still picture pulled back (squat and a little wider about its feet under the pouch), springing past at the snap.
                ky *= 1f - (StillSquash * draw);
                kx *= 1f + (StillWiden * draw);
            }

            float left = r.Sling.CenterX - (twig.PouchX * kx), top = Floor(r) - (twig.FeetY * ky);
            return new Box(left, top, left + (TwigSlingAnimation.CanvasWidth * kx), top + (TwigSlingAnimation.CanvasHeight * ky));
        }

        /// <summary>
        /// The owner's still picture's pull at the full draw (<see cref="TwigSlingAnimation.Still"/>): how much shorter it gets
        /// (a share of its height, about its feet) and how much wider (about the pouch), as if Twig leant back on the band;
        /// the snap after the release swings it past and back (<see cref="Draw"/> below 0).
        /// </summary>
        public const float StillSquash = 0.045f, StillWiden = 0.02f;

        /// <summary>
        /// Where the acorn leaves the pouch at the release, on the page (pixels): the pouch point of the owner's release frame
        /// when there are frames, else the drawn stand-in's pouch at its full draw.
        /// </summary>
        public static (float X, float Y) ReleasePouch(SlingshotRegions r, TwigSlingAnimation? twig)
        {
            if (twig == null)
            {
                return DrawnPouch(r, 1f);
            }

            Box box = TwigFrameBox(r, twig, twig.Still ? 1f : 0f);
            return (box.Left + (twig.PouchX * box.Width / TwigSlingAnimation.CanvasWidth), box.Top + (twig.PouchY * box.Height / TwigSlingAnimation.CanvasHeight));
        }

        /// <summary>The ring on the tapped point at a share (0–1) of the wind-up, <paramref name="since"/> seconds after the tap: its radius (cells) and alpha.</summary>
        public static (float Radius, float Alpha) AimRing(float share, float since)
        {
            share = Math.Max(0f, Math.Min(1f, share));
            return (AimRingFrom + ((AimRingTo - AimRingFrom) * share), Math.Max(0f, Math.Min(1f, since / AimRingFadeIn)));
        }

        /// <summary>
        /// The acorn's flight into the scene at <paramref name="t"/> (0–1), as a world point: on the page it runs from the pouch
        /// (the view-plane point (u0, v0)) to the point it strikes (x1, y1, z1), nearly straight (it is there in a fifth of a second),
        /// while it goes into the scene from <paramref name="depth0"/> (the game's pouch's depth, in front of everything) to the
        /// strike's depth; and its size as a share of its size in the pouch (on the page it shrinks a little as it goes in).
        /// </summary>
        public static (float X, float Y, float Z, float Scale) Flight(float u0, float v0, float depth0, float x1, float y1, float z1, float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            (float u1, float v1, float depth1) = PhysicsView.Project(x1, y1, z1);
            float rise = Rise(v0, v1);
            float u = u0 + ((u1 - u0) * t);
            float v = v0 + ((v1 - v0) * t) + (rise * 4f * t * (1f - t));
            float depth = depth0 + ((depth1 - depth0) * t);
            (float x, float y, float z) = PhysicsView.Unproject(u, v, depth);
            // Its size on the page goes evenly from the pouch's to the struck place's; what the camera adds to it at its depth is taken out.
            float near = PhysicsView.ScaleAt(depth), shown = 1f + (((AcornFar * PhysicsView.ScaleAt(depth1)) - 1f) * t);
            return (x, y, z, shown / near);
        }

        /// <summary>How far the flight's arc rises over its straight line on the page, from the pouch's height to the point's.</summary>
        private static float Rise(float v0, float v1) => Math.Abs(v1 - v0) * 0.03f;

        /// <summary>
        /// The acorn's trail in flight: how many soft puffs follow it, how far apart (seconds of its flight), and the first one's
        /// width and alpha (shares of the acorn's); each smaller and fainter than the one before.
        /// </summary>
        public const int TrailPuffs = 20;

        public const float TrailGap = 0.0066f, TrailWidth = 0.74f, TrailAlpha = 0.19f;

        /// <summary>The width (a share of the acorn's) and the alpha of the trail's puff <paramref name="i"/>, counted from 1 behind the acorn.</summary>
        public static (float Width, float Alpha) Trail(int i)
        {
            float k = 1f - (i / (TrailPuffs + 1f));
            return (TrailWidth * (0.35f + (0.65f * k)), TrailAlpha * k);
        }

        /// <summary>
        /// How much of the acorn shows once it is a body: as an item does behind the table (<see cref="Shown"/>), and what flies on
        /// past everything fades into the distance from <see cref="FarFrom"/> cells into the scene on, gone where the game lets it go.
        /// </summary>
        public static float AcornShown(float x, float y, float z, float gone)
        {
            return Far(z, gone) * Shown(AcornParts, x, y, z, PhysicsRotation.Identity);
        }

        /// <summary>How much of an acorn that flies on past everything shows (z cells into the scene; gone at <paramref name="gone"/>).</summary>
        public static float Far(float z, float gone) => Math.Max(0f, Math.Min(1f, 1f - ((z - FarFrom) / (gone - FarFrom))));

        /// <summary>From how far into the scene (z) a stray acorn starts to fade.</summary>
        public const float FarFrom = 2.4f;

        private static readonly PhysicsPart[] AcornParts = { new PhysicsPart(PhysicsPartShape.Sphere, 0f, 0f, 0f, AcornCells * AcornFar, AcornCells * AcornFar, AcornCells * AcornFar) };

        /// <summary>
        /// How much of an item shows (its alpha), decided on the page: what has gone behind the table (its middle past the table's
        /// back edge, nothing of it over the top's plane, all of it within the table's length) shows whole while any of it still
        /// shows over the table's back edge on the page (<see cref="BackV"/>), however low it has sunk, and fades out once the
        /// table's top hides all of it, over <see cref="BehindFade"/> cells more of its fall, gone before it could show under the
        /// table between its legs; everything else shows whole. Its solids are <paramref name="parts"/>
        /// (<see cref="PhysicsVolumes.Parts"/>) turned by <paramref name="rotation"/> round its box's middle (x, y, z).
        /// </summary>
        public static float Shown(IReadOnlyList<PhysicsPart> parts, float x, float y, float z, PhysicsRotation rotation)
        {
            if (z <= PhysicsView.Back)
            {
                return 1f;
            }

            // Some of it at or over the top's plane stands on the table (or goes over its edge): it shows.
            VolumeRenderer.Extent(parts, x, y, z, rotation, 0f, 1f, 0f, out _, out float top);
            if (top >= 0f)
            {
                return 1f;
            }

            // Past either end of the table it shows beside it.
            VolumeRenderer.Extent(parts, x, y, z, rotation, 1f, 0f, 0f, out float left, out float right);
            if (left < 0f || right > TableWidth)
            {
                return 1f;
            }

            // Its highest point on the page: over the table's back edge it shows; under it, the table's top hides it all.
            VolumeRenderer.Extent(parts, x, y, z, rotation, 0f, PitchCos, PitchSin, out _, out float topV);
            return Math.Max(0f, Math.Min(1f, 1f - ((BackV - topV) / BehindFade)));
        }

        /// <summary>
        /// The table's back edge on the page (the view plane's V of its top's back edge): what lies behind the table under it is
        /// hidden by the table's top. And how far (cells of the page) what is hidden sinks under it while it fades out.
        /// </summary>
        public static readonly float BackV = PhysicsView.Back * PitchSin;

        public const float BehindFade = 0.25f;

        /// <summary>
        /// Whether a world point is behind the owner's table picture on the page (past its back edge, under its top's plane, in its
        /// length, and under its back edge there): its picture hides all of it, down to the ground. Of a table as an object
        /// <see cref="Hidden"/> tells.
        /// </summary>
        public static bool BehindTable(float x, float y, float z) =>
            z > PhysicsView.Back && y < 0f && x >= -0.05f && x <= TableWidth + 0.05f && (y * PitchCos) + (z * PitchSin) < BackV;

        /// <summary>
        /// Whether a world point is hidden behind a table's top on the page: the viewer's line to it goes through one of the
        /// <paramref name="boards"/> on its way (a break or a knock there shows no debris; under a top, beside its leg, it shows).
        /// </summary>
        public static bool Hidden(IReadOnlyList<PhysicsBoard> boards, float x, float y, float z)
        {
            (float dx, float dy, float dz) = PhysicsView.Toward(x, y, z);
            for (int i = 0; i < boards.Count; i++)
            {
                PhysicsBoard b = boards[i];
                if (y > b.Y - OnTop && b.Over(x, z))
                {
                    // On the top itself: a knock on it is found a hair inside it.
                    continue;
                }

                // Where the line on toward the viewer crosses the levels of the top and of its foot side, and its length between them.
                float t0 = (b.Y - TableThickness - y) / dy, t1 = (b.Y - y) / dy;
                for (int k = 0; k <= 4; k++)
                {
                    float t = t0 + ((t1 - t0) * k / 4f);
                    if (t > 1e-3f && b.Over(x + (dx * t), z + (dz * t)))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>How far under a table's top (cells) a place still counts as on it: things land a little into it.</summary>
        private const float OnTop = 0.06f;

        /// <summary>How far from an item's outline (cells) a tap still aims at it.</summary>
        public const float TapReach = 0.3f;

        /// <summary>The scene's touch target: the view plane over the table and a little past its ends, down to under its front edge.</summary>
        public static Box ShelvesArea(SlingshotRegions r)
        {
            Box s = r.Shelves;
            return new Box(s.Left - (r.Cell * 0.4f), s.Top, s.Right + (r.Cell * 0.4f), s.Bottom + (r.Cell * 1.1f));
        }

        /// <summary>
        /// The garden's ground on the page (the owner's storyboard's patch of earth in front of the table): its lawn's top (the
        /// horizon behind the table, <see cref="HorizonV"/>), and the patch of soil round the table's feet where what falls
        /// lands, an ellipse (its middle and half axes) from under the table to well in front of it, a little wider than the
        /// table, reaching most of the way to the slingshot's fork.
        /// </summary>
        public static (float Horizon, float Cx, float Cy, float Rx, float Ry) Ground(SlingshotRegions r)
        {
            (_, float horizon) = ToScreen(r, 0f, HorizonV);
            (_, float back) = ToScreen(r, 0f, -1.6f);
            (_, float feet) = Project(r, 0f, FloorY, PhysicsView.Front);
            float near = feet + Math.Max(r.Cell * 0.9f, (Floor(r) - (SlingCells * r.Cell * 0.5f) - feet) * 0.6f);
            float rx = (TableWidth + 1.2f) * r.Cell / 2f;
            return (horizon, r.Shelves.CenterX, (back + near) / 2f, rx, (near - back) / 2f);
        }

        /// <summary>
        /// The page's shake at <paramref name="now"/> (the game's clock), in cells: each knock harder than
        /// <see cref="ShakeFrom"/> (its strength in cells a second, times its weight share 0–1) trembles the page for
        /// <see cref="ShakeSeconds"/>, dying away; the strongest one at a moment wins.
        /// </summary>
        public static (float Dx, float Dy) Shake(IEnumerable<(float At, float Strength, float Weight)> knocks, float now)
        {
            float amount = 0f, phase = 0f;
            foreach ((float at, float strength, float weight) in knocks)
            {
                Knock(ref amount, ref phase, at, strength, weight, now);
            }

            return Tremble(amount, phase);
        }

        /// <summary>One knock of the shake (the page adds every knock without building a list): the strongest so far and its age.</summary>
        public static void Knock(ref float amount, ref float phase, float at, float strength, float weight, float now)
        {
            float since = now - at;
            if (since < 0f || since > ShakeSeconds || strength < ShakeFrom)
            {
                return;
            }

            float power = Math.Min(1f, (strength - ShakeFrom) / 10f) * Math.Max(0f, Math.Min(1f, weight));
            float fade = 1f - (since / ShakeSeconds);
            float a = power * fade * fade;
            if (a > amount)
            {
                amount = a;
                phase = since;
            }
        }

        /// <summary>The page's offset (cells) for the strongest knock's amount and age.</summary>
        public static (float Dx, float Dy) Tremble(float amount, float phase)
        {
            if (amount <= 0f)
            {
                return (0f, 0f);
            }

            double w = 2.0 * Math.PI * ShakeHertz * phase;
            return ((float)(Math.Sin(w) * amount * ShakeCells), (float)(Math.Cos(w * 1.3) * amount * ShakeCells * 0.6));
        }

        /// <summary>
        /// The combo's caption <paramref name="up"/> seconds after the third thing went, <paramref name="since"/> after the last one: its scale (it
        /// pops up once, then swells a little with each thing more, never starting over: ten may go in a second; at its end it shrinks
        /// away, its layers never seen through each other) and its alpha, whole until the last moment.
        /// </summary>
        public static (float Scale, float Alpha) Combo(float up, float since)
        {
            if (up < 0f || since < 0f || since > ComboSeconds)
            {
                return (0f, 0f);
            }

            float grown = Math.Min(1f, up / 0.14f), swell = 0.16f * (float)Math.Exp(-since * 11f);
            float left = Math.Min(1f, (ComboSeconds - since) / 0.22f), gone = left * (2f - left);
            return ((0.4f + (0.6f * grown * (2f - grown))) * (1f + swell) * gone, left > 0.02f ? 1f : 0f);
        }

        /// <summary>How high over the tables the caption stands (V): in the sky, over what is built and what comes down.</summary>
        public const float ComboV = SkyTop - 0.62f;
    }

    /// <summary>
    /// Slingshot+'s acorns as the owner's sack by the slingshot (the owner's word of 2026-12-15: "use this instead of the stack
    /// of acorns"; <see cref="OwnerPictures.SlingshotAcornSack"/>), engine-free: the picture fills the acorns' box
    /// (<see cref="SlingshotRegions.Acorns"/>, <see cref="Aspect"/> as tall as it is wide) and the count is written big over
    /// the acorn on its front (<see cref="Number"/>). While the picture is missing the drawn <see cref="AcornStack"/> stands
    /// on the box's foot (<see cref="Stand"/>).
    /// </summary>
    public static class AcornSack
    {
        /// <summary>The picture's height as a share of its width (512 × 493, <c>tools/slingshot-skins/prepare_sack.py</c>).</summary>
        public const float Aspect = 493f / 512f;

        /// <summary>The middle of the acorn on the sack's front, as shares of the picture's width and height, and the count's height as a share of the picture's height.</summary>
        public const float NumberX = 0.6f, NumberY = 0.71f, NumberShare = 0.44f;

        /// <summary>Where the count is written in the sack's box: over the acorn on its front.</summary>
        public static Box Number(Box sack)
        {
            float h = sack.Height * NumberShare;
            float cx = sack.Left + (sack.Width * NumberX), cy = sack.Top + (sack.Height * NumberY);
            return new Box(cx - (sack.Width * 0.4f), cy - (h / 2f), cx + (sack.Width * 0.4f), cy + (h / 2f));
        }

        /// <summary>The drawn stack's box standing on the sack box's foot, as wide (while the owner's picture is missing).</summary>
        public static Box Stand(Box sack) => new Box(sack.Left, sack.Bottom - (sack.Width * AcornStack.Aspect), sack.Right, sack.Bottom);
    }

    /// <summary>
    /// Slingshot+'s acorns as a stack by the slingshot (the owner's word of 2026-12-15: "remove the acorns' plaque; put a stack
    /// of acorns by the slingshot and write on the stack how many there are"), engine-free: a little pyramid of
    /// <see cref="Most"/> acorns (three, two and one) while any is left, the stack as a picture of the acorns (the count says
    /// how many), its bottom row on the page's bottom line, and the count written big over its lower middle
    /// (<see cref="Number"/>); none left, one faint acorn. It stands in for the owner's sack (<see cref="AcornSack"/>) while
    /// that picture is missing, in a box <see cref="Aspect"/> as tall as it is wide (<see cref="AcornSack.Stand"/>).
    /// </summary>
    public static class AcornStack
    {
        /// <summary>The most acorns the stack shows (three rows: three, two, one).</summary>
        public const int Most = 6;

        /// <summary>
        /// An acorn's side as a share of the stack's width (three in the bottom row, each <see cref="Step"/> of an acorn from
        /// the one before, so they overlap a little), and how much higher a row stands than the one under it (acorns).
        /// </summary>
        public const float Step = 0.82f, Rise = 0.72f;

        /// <summary>An acorn's side as a share of the stack's width: three in a row, <see cref="Step"/> apart.</summary>
        public const float Size = 1f / (1f + (2f * Step));

        /// <summary>The stack's height as a share of its width: the full pyramid of three rows.</summary>
        public const float Aspect = Size * (1f + (2f * Rise));

        /// <summary>The count's height as a share of the stack's width, and how high its middle stands over the stack's bottom (acorns).</summary>
        public const float NumberShare = 0.5f, NumberAt = 0.5f;

        /// <summary>The acorns a row holds for <paramref name="acorns"/> left, from the bottom row up: the full pyramid while any is left, one (drawn faint) when none is.</summary>
        public static int[] Rows(int acorns) => acorns > 0 ? new[] { 3, 2, 1 } : new[] { 1 };

        /// <summary>
        /// Each acorn's box in the stack <paramref name="stack"/> for <paramref name="acorns"/> left, in drawing order: the top
        /// row first, the bottom row last, so the lower ones overlap the feet of those resting on them; every row centred.
        /// </summary>
        public static IReadOnlyList<Box> Acorns(Box stack, int acorns)
        {
            int[] rows = Rows(acorns);
            float a = stack.Width * Size;
            var boxes = new List<Box>(Most);
            for (int row = rows.Length - 1; row >= 0; row--)
            {
                int n = rows[row];
                float width = a + ((n - 1) * Step * a);
                float left = stack.CenterX - (width / 2f);
                float bottom = stack.Bottom - (row * Rise * a);
                for (int i = 0; i < n; i++)
                {
                    float x = left + (i * Step * a);
                    boxes.Add(new Box(x, bottom - a, x + a, bottom));
                }
            }

            return boxes;
        }

        /// <summary>Where the count is written: centred over the stack's lower middle, <see cref="NumberShare"/> of its width high.</summary>
        public static Box Number(Box stack)
        {
            float h = stack.Width * NumberShare;
            float cy = stack.Bottom - (stack.Width * Size * NumberAt);
            return new Box(stack.Left, cy - (h / 2f), stack.Right, cy + (h / 2f));
        }
    }

    /// <summary>What a tap at the slingshot's scene did (<see cref="SlingshotWindUp.Tap"/>).</summary>
    public enum SlingshotTap
    {
        /// <summary>Nothing: no point, or the same tap twice.</summary>
        None,

        /// <summary>Twig winds up for it.</summary>
        WindsUp,

        /// <summary>It is the next one, shot as soon as Twig is ready.</summary>
        Next,
    }

    /// <summary>
    /// The shots' wind-ups on the page's clock (Slingshot+ since the owner's word of 2026-12-14: the player taps a thing on the
    /// table, Twig winds up and the acorn flies to it; nobody pulls the band): a tap picks the view-plane point and starts the
    /// wind-up, and the shot is due at the release (<see cref="ReleaseSeconds"/> after the tap: the owner's release frame,
    /// else <see cref="SlingshotPhysicsLook.WindUpSeconds"/>), when the host fires it. Twig is ready for the next one
    /// <see cref="ReloadSeconds"/> after the tap, whatever still falls (the owner's word of 2026-12-22). A tap before that is not lost: the last
    /// one is kept as the <see cref="Next"/>, one at the most, and winds up by itself the moment he is ready (<see cref="NextDue"/>), so it is never older than
    /// the reload. Twig's frame and the drawn band at a moment come from here too (<see cref="Frame"/>, <see cref="Draw"/>). Engine-free.
    /// </summary>
    public sealed class SlingshotWindUp
    {
        private float _startedAt = float.NaN, _tappedAt, _nextAt, _loweredAt = float.NaN;
        private (float U, float V) _last;

        /// <param name="animation">The owner's frames of Twig with his slingshot, or null for the drawn stand-in.</param>
        public SlingshotWindUp(TwigSlingAnimation? animation = null)
        {
            Animation = animation;
        }

        /// <summary>The owner's frames of Twig with his slingshot (null: the drawn stand-in, Twig's stock frame and a drawn band).</summary>
        public TwigSlingAnimation? Animation { get; }

        /// <summary>From the tap to the release, when the acorn leaves the pouch (seconds): the owner's release frame, or the drawn wind-up (the drawn stand-in and the owner's still picture).</summary>
        public float ReleaseSeconds => Animation is { Still: false } frames ? frames.ReleaseSeconds : SlingshotPhysicsLook.WindUpSeconds;

        /// <summary>From the tap to the end of Twig's motion: the owner's last frame, or the drawn wind-up's snap back to rest (the stand-in and the still).</summary>
        public float Seconds => Animation is { Still: false } frames ? frames.Seconds : SlingshotPhysicsLook.WindUpSeconds + SlingshotPhysicsLook.SnapSeconds;

        /// <summary>From one wind-up's start to the next one's at the soonest: the reload, or the release when frames take longer to it.</summary>
        public float ReloadSeconds => Math.Max(SlingshotPhysicsLook.ReloadSeconds, ReleaseSeconds);

        /// <summary>The tapped view-plane point while the wind-up runs (null: none, or it has been released).</summary>
        public (float U, float V)? Target { get; private set; }

        /// <summary>The point tapped for the shot after it, waiting for Twig to be ready (null: none).</summary>
        public (float U, float V)? Next { get; private set; }

        /// <summary>Whether a wind-up runs: tapped, not yet released.</summary>
        public bool Winding => Target != null;

        /// <summary>The page's clock at the release of the wind-up that runs or ran last (NaN before the first tap).</summary>
        public float ReleaseAt => _startedAt + ReleaseSeconds;

        /// <summary>The page's clock when Twig is ready to wind up again (long ago before the first tap).</summary>
        public float ReadyAt => float.IsNaN(_startedAt) ? float.MinValue : float.IsNaN(_loweredAt) ? _startedAt + ReloadSeconds : (2f * _loweredAt) - _startedAt;

        /// <summary>Seconds since the last wind-up started, at the page's clock <paramref name="now"/> (−1 before the first).</summary>
        public float Since(float now) => float.IsNaN(_startedAt) ? -1f : now - _startedAt;

        /// <summary>Seconds since the finger tapped the point wound up for, and the one that waits (their rings' coming on).</summary>
        public float SinceTap(float now) => now - _tappedAt;

        public float SinceNext(float now) => now - _nextAt;

        /// <summary>Whether a wind-up or Twig's motion after its release still plays at <paramref name="now"/>, or a tap waits for him.</summary>
        public bool Playing(float now)
        {
            float shown = Moment(now);
            return Winding || Next != null || (shown >= 0f && !TwigSlingAnimation.Reached(shown, Seconds));
        }

        /// <summary>
        /// A tap on the view-plane point (<paramref name="u"/>, <paramref name="v"/>) at the page's clock
        /// <paramref name="now"/>: starts the wind-up when Twig is ready, else waits as the <see cref="Next"/> one in place of any that did.
        /// </summary>
        public SlingshotTap Tap(float u, float v, float now)
        {
            if (!float.IsFinite(u) || !float.IsFinite(v) || !float.IsFinite(now))
            {
                return SlingshotTap.None;
            }

            float du = u - _last.U, dv = v - _last.V;
            if (!float.IsNaN(_startedAt) && now >= _startedAt && now - _startedAt < SlingshotPhysicsLook.SameTapSeconds && (du * du) + (dv * dv) < SlingshotPhysicsLook.SameTapReach * SlingshotPhysicsLook.SameTapReach)
            {
                return SlingshotTap.None;
            }

            if (Winding || !TwigSlingAnimation.Reached(now, ReadyAt))
            {
                Next = (u, v);
                _nextAt = now;
                return SlingshotTap.Next;
            }

            Start(u, v, now, now);
            return SlingshotTap.WindsUp;
        }

        /// <summary>Whether a tap waits and Twig is ready for it at <paramref name="now"/>.</summary>
        public bool NextDue(float now) => Next != null && !Winding && TwigSlingAnimation.Reached(now, ReadyAt);

        /// <summary>The waiting tap's wind-up starts at <paramref name="now"/>, at the point where its thing shows by then; the tap is no longer the next one.</summary>
        public void StartNext(float u, float v, float now)
        {
            Start(u, v, now, _nextAt);
            Next = null;
        }

        /// <summary>Forgets the waiting tap.</summary>
        public void DropNext() => Next = null;

        private void Start(float u, float v, float now, float tappedAt)
        {
            _startedAt = now;
            _tappedAt = tappedAt;
            _loweredAt = float.NaN;
            _last = (u, v);
            Target = (u, v);
        }

        /// <summary>Whether the wind-up's release has come at <paramref name="now"/>: the shot is due.</summary>
        public bool Due(float now) => Winding && TwigSlingAnimation.Reached(Since(now), ReleaseSeconds);

        /// <summary>The release: the tapped point, which the host fires at, once the shot is due (else null); the wind-up then ends and Twig's motion plays on.</summary>
        public (float U, float V)? Release(float now)
        {
            if (!Due(now))
            {
                return null;
            }

            (float U, float V)? target = Target;
            Target = null;
            return target;
        }

        /// <summary>There is nothing left to shoot at: Twig lets the band back down the way he drew it, and the acorn stays with him.</summary>
        public void Lower(float now)
        {
            if (Winding)
            {
                Target = null;
                _loweredAt = Math.Min(now, ReleaseAt - TwigSlingAnimation.Slack - TwigSlingAnimation.Slack);
            }
        }

        /// <summary>The page stood still for <paramref name="seconds"/> (closed, or a frame that took too long): so did Twig.</summary>
        public void Hold(float seconds)
        {
            _startedAt += seconds;
            _tappedAt += seconds;
            _nextAt += seconds;
            _loweredAt += seconds;
        }

        /// <summary>Forgets the wind-up and the waiting tap (a new table, a restart): no point, Twig at rest.</summary>
        public void Reset()
        {
            _startedAt = float.NaN;
            _loweredAt = float.NaN;
            Target = null;
            Next = null;
        }

        /// <summary>The moment of Twig's motion shown at <paramref name="now"/> (seconds from its start; −1 at rest): backwards once he lets the band down.</summary>
        private float Moment(float now)
        {
            float since = Since(now);
            if (float.IsNaN(_loweredAt) || since < 0f || now < _loweredAt)
            {
                return since;
            }

            float back = (2f * _loweredAt) - now - _startedAt;
            return back > 0f ? back : -1f;
        }

        /// <summary>The owner's frame to show at <paramref name="now"/>: the frames from the first after a tap, frame 0 at rest (always 0 without the owner's frames).</summary>
        public int Frame(float now) => Animation?.FrameAt(Moment(now)) ?? 0;

        /// <summary>The drawn stand-in's band, or the owner's still picture's pull, at <paramref name="now"/> (<see cref="SlingshotPhysicsLook.Draw"/>).</summary>
        public float Draw(float now) => SlingshotPhysicsLook.Draw(Moment(now));
    }

    /// <summary>
    /// The owner's animation of Twig shooting his slingshot (the owner's word of 2026-12-14: "later I can make a separate
    /// animation of Twig pulling the slingshot"), a drop-in for the page's drawn stand-in: PNG frames
    /// <c>twig-sling.00.png</c>, <c>twig-sling.01.png</c>, … (<see cref="OwnerPictures.TwigSlingFrame"/>, in the Decor folder)
    /// on one canvas of <see cref="CanvasWidth"/> × <see cref="CanvasHeight"/> px (the template's, <see cref="CanvasCell"/> px a
    /// cell of the page; a PNG may be smaller in the same aspect, fitted to the canvas's box: the owner's video of 2026-12-16 is
    /// written at half size) with Twig's feet on one line, and beside them <c>twig-sling.json</c>
    /// (<see cref="OwnerPictures.TwigSlingData"/>, read by <see cref="Parse"/>): the frame count, the frames a second, the
    /// release frame and its pouch point, and the feet line. Frame 0 is Twig at rest, shown between shots; a tap plays the
    /// frames from the first, and at the release frame the game's own acorn leaves its pouch point for the tapped thing (the
    /// later frames show an empty pouch). The frames may draw the band, the pouch and the acorn themselves: the game draws
    /// none of them over the frames. product/previews/slingshot-skins-2026-12-14/templates/README.md. Engine-free.
    /// </summary>
    public sealed class TwigSlingAnimation
    {
        /// <summary>The frames' canvas (px) and its scale: <see cref="CanvasCell"/> px of it are one cell of the page.</summary>
        public const float CanvasWidth = 1120f, CanvasHeight = 1200f, CanvasCell = 359f;

        /// <summary>The most frames an animation has (two digits in their names), and the most frames a second.</summary>
        public const int MaxFrames = 100, MaxFps = 60;

        /// <summary>The slack of a moment on the page's clock (seconds): a time read back from a later clock reading counts as reached within it.</summary>
        public const float Slack = 1e-4f;

        private static readonly Regex Field = new Regex("\"(\\w+)\"\\s*:\\s*(-?[0-9]+(?:\\.[0-9]+)?)", RegexOptions.CultureInvariant);

        /// <exception cref="ArgumentException">A value out of its range (<see cref="Parse"/> gives null instead).</exception>
        public TwigSlingAnimation(int frames, float fps, int releaseFrame, float pouchX, float pouchY, float feetY, int entryFrame = 0, int holdFrom = 0, int holdTo = 0)
        {
            if (entryFrame < 0 || entryFrame > releaseFrame || (holdTo != holdFrom && (holdFrom < entryFrame || holdTo < holdFrom || holdTo > releaseFrame)))
            {
                throw new ArgumentException("Not a wind-up: from frame " + entryFrame + ", over " + holdFrom + " to " + holdTo + ", release " + releaseFrame + ".");
            }

            if (frames < 1 || frames > MaxFrames || !(fps > 0f) || fps > MaxFps || releaseFrame < 0 || releaseFrame >= frames
                || !(pouchX >= 0f) || pouchX > CanvasWidth || !(pouchY >= 0f) || pouchY > CanvasHeight
                || !(feetY > 0f) || feetY > CanvasHeight || pouchY > feetY)
            {
                throw new ArgumentException("Not an animation of Twig with his slingshot: " + frames + " frames at " + fps + " fps, release " + releaseFrame + ", pouch (" + pouchX + ", " + pouchY + "), feet " + feetY + ".");
            }

            Frames = frames;
            Fps = fps;
            ReleaseFrame = releaseFrame;
            PouchX = pouchX;
            PouchY = pouchY;
            FeetY = feetY;
            EntryFrame = entryFrame;
            HoldFrom = holdFrom;
            HoldTo = holdTo;
        }

        /// <summary>
        /// The frame a tap starts at, and the frames the wind-up leaves out (from <see cref="HoldFrom"/> to before <see cref="HoldTo"/>;
        /// equal: none): since the owner's word of 2026-12-22 a shot answers at once, so Twig draws the band back and lets go, without
        /// the pause he aims in. The frames themselves are the owner's, and the release frame stays the release.
        /// </summary>
        public int EntryFrame { get; }

        public int HoldFrom { get; }

        public int HoldTo { get; }

        /// <summary>How many frames of the wind-up are played before the release frame.</summary>
        private int WindUpFrames => ReleaseFrame - EntryFrame - (HoldTo - HoldFrom);

        /// <summary>How many frames, from <c>twig-sling.00</c>.</summary>
        public int Frames { get; }

        /// <summary>
        /// Whether it is one still picture (the owner's picture of 2026-12-15, "for now only a picture, later I will make the
        /// animation from it"): the game then plays the drawn wind-up's times (<see cref="SlingshotPhysicsLook.WindUpSeconds"/>,
        /// <see cref="SlingshotPhysicsLook.SnapSeconds"/>) and pulls the picture back a little and lets it spring
        /// (<see cref="SlingshotPhysicsLook.TwigFrameBox"/>); its pouch point is where the acorn leaves at the full pull.
        /// </summary>
        public bool Still => Frames == 1;

        /// <summary>The frames a second.</summary>
        public float Fps { get; }

        /// <summary>The frame at which the acorn leaves the pouch (from 0).</summary>
        public int ReleaseFrame { get; }

        /// <summary>The pouch's middle on the release frame, in the canvas's px from its top-left: where the game's acorn starts.</summary>
        public float PouchX { get; }

        public float PouchY { get; }

        /// <summary>The feet line on the canvas (px from its top), the same on every frame: it stands on the page's bottom line.</summary>
        public float FeetY { get; }

        /// <summary>From the tap to the release frame's start (seconds): the wind-up.</summary>
        public float ReleaseSeconds => WindUpFrames / Fps;

        /// <summary>The whole animation (seconds); after it Twig rests on frame 0.</summary>
        public float Seconds => (WindUpFrames + Frames - ReleaseFrame) / Fps;

        /// <summary>The frame <paramref name="since"/> seconds after the tap: each for 1 / <see cref="Fps"/> from <see cref="EntryFrame"/> on, frame 0 before the tap and after the last.</summary>
        public int FrameAt(float since)
        {
            if (!(since >= 0f) || Reached(since, Seconds))
            {
                return 0;
            }

            // With the clock's slack, so the release frame's own time shows the release frame.
            int frame = EntryFrame + (int)Math.Floor((since + Slack) * Fps);
            return Math.Min(Frames - 1, frame < HoldFrom || HoldTo == HoldFrom ? frame : frame + HoldTo - HoldFrom);
        }

        /// <summary>
        /// The <paramref name="next"/>th frame (from 1) after the one <paramref name="since"/> seconds after the tap (at rest, and once the last one is in sight,
        /// of a shot about to be): what to have ready.
        /// </summary>
        public int Ahead(float since, int next)
        {
            float at = since + (next / Fps);
            return since < 0f || Reached(since, Seconds) ? FrameAt((next - 1) / Fps) : FrameAt(Reached(at, Seconds) ? at - Seconds : at);
        }

        /// <summary>Whether <paramref name="since"/> has reached the moment <paramref name="at"/>, within <see cref="Slack"/>.</summary>
        public static bool Reached(float since, float at) => since + Slack >= at;

        /// <summary>
        /// The animation from its <c>twig-sling.json</c>: one object with the numbers <c>frames</c>, <c>fps</c>,
        /// <c>releaseFrame</c>, <c>pouchX</c>, <c>pouchY</c> and <c>feetY</c> (px on the canvas), and, when the wind-up is shortened,
        /// <c>entryFrame</c>, <c>holdFrom</c> and <c>holdTo</c>; other fields are ignored.
        /// Null when the text is missing, a field is missing or out of range: the page then keeps its drawn stand-in.
        /// </summary>
        public static TwigSlingAnimation? Parse(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            var values = new Dictionary<string, float>(StringComparer.Ordinal);
            foreach (Match m in Field.Matches(json))
            {
                values[m.Groups[1].Value] = float.Parse(m.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture);
            }

            if (!values.TryGetValue("frames", out float frames) || !values.TryGetValue("fps", out float fps)
                || !values.TryGetValue("releaseFrame", out float release) || !values.TryGetValue("pouchX", out float pouchX)
                || !values.TryGetValue("pouchY", out float pouchY) || !values.TryGetValue("feetY", out float feetY)
                || frames != Math.Floor(frames) || release != Math.Floor(release))
            {
                return null;
            }

            float Or(string name) => values.TryGetValue(name, out float value) ? value : 0f;
            try
            {
                return new TwigSlingAnimation((int)frames, fps, (int)release, pouchX, pouchY, feetY, (int)Or("entryFrame"), (int)Or("holdFrom"), (int)Or("holdTo"));
            }
            catch (ArgumentException)
            {
                return null;
            }
        }
    }
}
