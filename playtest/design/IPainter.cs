using System;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// What the full playtest's designed screens draw with (spec 002 research R3, contracts/painter.md).
    /// <list type="bullet">
    /// <item><description>The APK implements it over <c>Android.Graphics.Canvas</c> (<c>AndroidPainter</c>).</description></item>
    /// <item><description>The preview tool implements it over SkiaSharp (<c>SkiaPainter</c>), so the same screen code
    /// renders to PNG files and is checked without a device.</description></item>
    /// </list>
    /// Coordinates are surface pixels, y down. Colors are design tokens. Screens never touch Android or Skia types.
    /// </summary>
    public interface IPainter
    {
        float Width { get; }

        float Height { get; }

        /// <summary>Pixels per reference unit (<see cref="DesignTokens.ScaleFor"/>).</summary>
        float Scale { get; }

        /// <summary>The safe-area insets (status bar, navigation bar, cut-outs).</summary>
        Insets Insets { get; }

        void FillRect(Box box, Rgba color);

        void FillRound(Box box, float radius, Rgba color);

        /// <summary>A rounded rectangle with a vertical gradient.</summary>
        void FillRoundGradient(Box box, float radius, Rgba top, Rgba bottom);

        /// <summary>An outline; a positive <paramref name="dashOn"/> draws it dashed (the danger slot).</summary>
        void StrokeRound(Box box, float radius, float width, Rgba color, float dashOn = 0f, float dashOff = 0f);

        void FillCircle(float cx, float cy, float r, Rgba color);

        void StrokeCircle(float cx, float cy, float r, float width, Rgba color);

        /// <summary>A line with round caps.</summary>
        void Line(float x0, float y0, float x1, float y1, float width, Rgba color);

        /// <summary>
        /// A filled polygon, anti-aliased: <paramref name="count"/> points of <paramref name="points"/> (x, y pairs in surface
        /// pixels) from point <paramref name="first"/> (Slingshot+'s volumes, <c>SlingshotPhysicsVolumeArt</c>). It follows the
        /// alpha, clip and transform stacks.
        /// </summary>
        void FillPolygon(float[] points, int first, int count, Rgba color);

        /// <summary>
        /// The outline of a polygon (<paramref name="closed"/>) or a polyline through the same points as
        /// <see cref="FillPolygon"/>, <paramref name="width"/> pixels wide with round joins and caps.
        /// </summary>
        void StrokePolygon(float[] points, int first, int count, float width, Rgba color, bool closed = true);

        /// <summary>
        /// Triangles of a picture (Slingshot+'s skins, the owner's pictures on the volumes), one call a mesh:
        /// <paramref name="count"/> vertices (every three a triangle) from vertex <paramref name="first"/>, their positions as x, y
        /// pairs in surface pixels in <paramref name="positions"/> and their picture coordinates as u, v pairs (0–1 across the
        /// picture, v down from its top) at the same indices of <paramref name="uvs"/>, sampled with linear filtering and drawn
        /// at <paramref name="alpha"/> times the alpha stack. The edges are not smoothed (Slingshot+ strokes its edges over them).
        /// It follows the clip and transform stacks. A picture still loading draws nothing (the frame waits for it on a device).
        /// </summary>
        void Triangles(MeshTexture texture, float[] positions, float[] uvs, int first, int count, float alpha);

        /// <summary>
        /// Indexed triangles of a picture (Slingshot+'s volumes: their light pictures, detail pictures and the owner's
        /// pictures), one call a mesh: <paramref name="indexCount"/> indices of <paramref name="indices"/> from
        /// <paramref name="firstIndex"/>, every three a triangle, each a vertex number counted from
        /// <paramref name="firstVertex"/>; the <paramref name="vertexCount"/> vertices' positions (x, y pairs in surface pixels)
        /// and picture coordinates (u, v pairs, 0–1 across the picture and on past it where the picture repeats,
        /// <see cref="MeshTexture.Repeat"/>) at their own indices of <paramref name="positions"/> and <paramref name="uvs"/>,
        /// sampled with linear filtering and drawn at <paramref name="alpha"/> times the alpha stack, and with
        /// <paramref name="vertexAlpha"/> each vertex's own alpha (0–255 at its index; a mesh's feathered skirt fades to 0)
        /// multiplying the picture's, or with <paramref name="vertexTints"/> each vertex's own colour (alpha, red, green and blue
        /// from the high byte, at its index), which the picture's colour and alpha are multiplied with (a form's light). The mesh's own edges are not smoothed. It follows the clip and transform stacks. A
        /// picture still being made draws nothing (the frame waits for it on a device).
        /// </summary>
        void Triangles(MeshTexture texture, float[] positions, float[] uvs, ushort[] indices, int firstVertex, int vertexCount, int firstIndex, int indexCount, float alpha, byte[]? vertexAlpha = null, uint[]? vertexTints = null);

        /// <summary>A <see cref="ShapeLibrary"/> shape fitted into <paramref name="box"/> and tinted.</summary>
        void Shape(string id, Box box, Rgba color);

        /// <summary>A composite shape (a skin on a family body): its own cache key and distance function.</summary>
        void ShapeOf(string key, Func<float, float, float> sdf, Box box, Rgba color);

        /// <summary>
        /// Centered text in a board type style: bold, uppercase and outlined as the style says. It is
        /// <paramref name="sizeScale"/> times the style size, and shrinks to <paramref name="maxWidth"/> down to the
        /// style's minimum. With a <paramref name="look"/>, <paramref name="color"/> is ignored and the label is drawn
        /// with volume: shadow, extrusion, outline, then a gradient fill (spec 003 contracts/painter-text.md).
        /// </summary>
        void Text(string text, float cx, float cy, TypeStyle style, Rgba color, float maxWidth = 0f, float sizeScale = 1f, TextLook? look = null);

        /// <summary>Left-aligned text, vertically centered on <paramref name="cy"/>.</summary>
        void TextLeft(string text, float x, float cy, TypeStyle style, Rgba color, float maxWidth = 0f, float sizeScale = 1f, TextLook? look = null);

        /// <summary>The width of a text at the style's size times <paramref name="sizeScale"/>.</summary>
        float MeasureText(string text, TypeStyle style, float sizeScale = 1f);

        /// <summary>
        /// A generated character picture (spec 004 contracts/hosts.md), by its name in the art set (<c>2d/leaf-happy</c>,
        /// <c>3d/group</c>), fitted into <paramref name="box"/> with its aspect kept and centered. It follows the alpha
        /// and transform stacks. Pictures are decoded once and cached.
        /// </summary>
        void Sprite(string name, Box box);

        /// <summary>
        /// A part of a picture (<paramref name="source"/> in the picture's pixels) stretched into <paramref name="box"/>, its
        /// aspect not kept: one piece of a 9-slice, drawn straight from its own pixels (no clip, no second scaling).
        /// </summary>
        void SpritePart(string name, Box source, Box box);
        /// <summary>A flat tint clipped to the sprite's alpha silhouette, for glows behind illustrated UI.</summary>
        void SpriteTint(string name, Box box, Rgba tint);

        /// <summary>Whether the picture is embedded and decodes (else callers draw the spec 002 fallback, FR-021).</summary>
        bool HasSprite(string name);

        /// <summary>
        /// The pixel size of an embedded picture, or null when it is missing (a background is cover-fitted with it, spec 005
        /// <c>Visuals.Background</c>). Names follow <see cref="Sprite"/>: <c>bg/home</c> and <c>brand/logo</c> are the owner's
        /// pictures (<see cref="OwnerPictures"/>), every other name a character picture.
        /// </summary>
        (int Width, int Height)? SpriteSize(string name);

        /// <summary>
        /// The alpha of an embedded picture (one byte a pixel, rows from the top) with its size, or null when it is missing:
        /// the silhouette the promo scenes' soft shadows are made from (<see cref="HomePromo.Shadow"/>). Read once and cached.
        /// </summary>
        (byte[] Alpha, int Width, int Height)? SpriteAlpha(string name);

        /// <summary>
        /// A cosmetic skin pattern (<see cref="ShapeLibrary.SkinPattern"/>) in <paramref name="tint"/>, drawn only where the
        /// picture <paramref name="name"/>, fitted as by <see cref="Sprite"/>, is opaque: the picture masks the pattern.
        /// </summary>
        void SpriteSkin(string name, Box box, string skinShape, Rgba tint);

        /// <summary>The garden backdrop of a theme over a box (<see cref="BackdropRaster"/>, cached by the painter).</summary>
        void Backdrop(Box box, BackdropColors colors, BackdropScene scene, string cacheKey);

        /// <summary>
        /// An engine-free RGBA picture (<see cref="UiRaster"/>: wood, stone, candy tiles; spec 005 contracts/look.md §2.1)
        /// stretched into <paramref name="box"/> with linear filtering. <paramref name="render"/> gets the pixel size (the
        /// box's, each side rounded up to a multiple of 8) and returns straight-alpha RGBA bytes, rows from the top. The
        /// painter caches the result by (key, W, H), so the same key must always render the same picture. It follows the
        /// alpha, clip and transform stacks. Pictures count as asset slots: callers <see cref="Mark"/> the slot they draw.
        /// </summary>
        void Picture(string key, Box box, Func<int, int, byte[]> render);

        void PushClip(Box box);

        /// <summary>
        /// Clips to a rounded box (a circle when <paramref name="radius"/> is half its side: the profile's round avatar
        /// pictures, spec 005 FR-037), anti-aliased; ended by <see cref="PopClip"/>.
        /// </summary>
        void PushClipRound(Box box, float radius);

        /// <summary>Excludes the iris opening so its garden cover never paints over the incoming screen.</summary>
        void PushClipOutsideCircle(float cx, float cy, float radius);

        void PopClip();

        /// <summary>Whether what is drawn now fades (<see cref="PushAlpha"/>): pieces that overlap would then show where they do.</summary>
        bool Fading { get; }

        /// <summary>Multiplies the alpha of everything drawn until <see cref="PopAlpha"/>.</summary>
        void PushAlpha(float alpha);

        void PopAlpha();

        /// <summary>Translates by (dx, dy), then scales by <paramref name="scale"/> about (cx, cy), until <see cref="PopTransform"/>.</summary>
        void PushTransform(float dx, float dy, float scale, float cx, float cy);

        /// <summary>
        /// Scales by (<paramref name="sx"/>, <paramref name="sy"/>) about (cx, cy) until <see cref="PopTransform"/> (the
        /// press squash). A negative factor mirrors: <c>PushSquash(-1, 1, cx, cy)</c> flips what follows left to right about
        /// x = cx (the owner's leaf pictures on the right end of a sign, spec 005 pictures.md D), <c>(-1, -1)</c> turns it
        /// half way; touch targets drawn under it keep their screen boxes.
        /// </summary>
        void PushSquash(float sx, float sy, float cx, float cy);

        /// <summary>
        /// Turns what follows by <paramref name="degrees"/> clockwise about (cx, cy) until <see cref="PopTransform"/> (a
        /// worn hat tilting with an animated hero's head, <see cref="HeroMotion.Hat"/>); touch targets drawn under it take
        /// the turned box's bounds.
        /// </summary>
        void PushRotate(float degrees, float cx, float cy);

        void PopTransform();

        /// <summary>A touch target; the topmost target under the finger gets the tap (FR-027: at least <c>size.touch_min</c>).</summary>
        void Hit(Box box, Action action);
        /// <summary>A decorative foreground surface consumes taps and drags; it is not an actionable button.</summary>
        void BlockInput(Box box);

        /// <summary>
        /// A page that scrolls (spec 005 FR-041, <see cref="TouchGesture"/>): a finger that goes down inside
        /// <paramref name="area"/> taps only when it lifts within <c>touch.slop</c>; past it the touch is a drag, which never
        /// taps and, long enough, turns the page with <paramref name="previous"/> or <paramref name="next"/> (null: no page
        /// that way). The topmost area under the finger takes the drag; a full-screen target drawn after an area (a card's
        /// scrim) covers it. Pages register their areas after their content, cards after theirs.
        /// </summary>
        void Scroll(Box area, Action? previous = null, Action? next = null);

        /// <summary>Continuous vertical content drag, in screen pixels (positive when the finger moves down).</summary>
        void VerticalScroll(Box area, Action<float> delta);

        /// <summary>
        /// A free drag (the physics slingshot's pull): a finger that goes down inside <paramref name="area"/>, uncovered as a
        /// <see cref="Scroll"/> area is, gives <paramref name="drag"/> its every point in screen pixels with the phase (down,
        /// move, up, or cancel when the system takes the touch) wherever it then moves; it never taps.
        /// </summary>
        void Drag(Box area, Action<DragPhase, float, float> drag);

        /// <summary>Where the tap being dispatched now is, in screen pixels (a target spanning a grid of cells picks one).</summary>
        (float X, float Y) TapPoint { get; }

        /// <summary>Whether a finger is down inside <paramref name="box"/> (the pressed look of buttons and pods).</summary>
        bool Pressed(Box box);

        /// <summary>Seconds since a finger lifted inside <paramref name="box"/>, or −1 (the spring-back, spec 003 FR-017).</summary>
        float Released(Box box);

        /// <summary>The host's clock in seconds (presses, breathing, glows).</summary>
        float Now { get; }

        /// <summary>Records that an asset slot is drawn procedurally here (the preview's inventory check; a no-op on a device).</summary>
        void Mark(string slotId);
    }

    /// <summary>
    /// The picture <see cref="IPainter.Triangles"/> samples: an owner picture the build carries, by its sprite name
    /// (<see cref="IPainter.Sprite"/>), or an engine-free RGBA picture made once at a fixed size and cached by its key (a drawn
    /// stand-in, as <see cref="IPainter.Picture"/> makes them: straight alpha, rows from the top).
    /// </summary>
    public readonly struct MeshTexture
    {
        private MeshTexture(string? sprite, string? key, int width, int height, Func<int, int, byte[]>? render, bool repeat)
        {
            SpriteName = sprite;
            Key = key;
            Width = width;
            Height = height;
            Render = render;
            Repeat = repeat;
        }

        /// <summary>The owner picture's sprite name, or null for a made picture.</summary>
        public string? SpriteName { get; }

        /// <summary>A made picture's cache key, size and renderer (the same key always renders the same picture).</summary>
        public string? Key { get; }

        public int Width { get; }

        public int Height { get; }

        public Func<int, int, byte[]>? Render { get; }

        /// <summary>
        /// Whether the picture repeats past its edges (a detail picture laid over a surface in its own cells) rather than
        /// holding its edge texels: part of a painter's shader key, so one picture may be drawn both ways.
        /// </summary>
        public bool Repeat { get; }

        public static MeshTexture Sprite(string name) => new MeshTexture(name, null, 0, 0, null, false);

        public static MeshTexture Made(string key, int width, int height, Func<int, int, byte[]> render, bool repeat = false) => new MeshTexture(null, key, width, height, render, repeat);
    }

    /// <summary>The polygons of <see cref="IPainter"/> from the first point of the array.</summary>
    public static class PainterPolygons
    {
        /// <summary>A filled polygon through the first <paramref name="count"/> points (x, y pairs) of <paramref name="points"/>.</summary>
        public static void FillPolygon(this IPainter p, float[] points, int count, Rgba color) => p.FillPolygon(points, 0, count, color);

        /// <summary>A closed outline through the first <paramref name="count"/> points (x, y pairs) of <paramref name="points"/>, round joins.</summary>
        public static void StrokePolygon(this IPainter p, float[] points, int count, float width, Rgba color) => p.StrokePolygon(points, 0, count, width, color);
    }

    /// <summary>A free drag's moments (<see cref="IPainter.Drag"/>).</summary>
    public enum DragPhase
    {
        Down,
        Move,
        Up,
        Cancel,
    }

    /// <summary>The sounds and haptics the designed screens trigger (the APK plays <c>PlaytestSound</c>; the preview is silent).</summary>
    public interface ISoundOut
    {
        bool Enabled { get; set; }

        void Play(Bloomlings.Client.Services.Feedback.SoundCue cue);

        /// <summary>A clearing sound: a texture of a walker's act, or a collect on ladder step <paramref name="index"/> (spec 005 FR-042).</summary>
        void PlayClear(Bloomlings.Client.Services.Feedback.ClearSound sound, int index);

        /// <summary>A tile's clear in the level's style: its collect on the pod's ladder step and its micro haptic.</summary>
        void Collect(Bloomlings.Client.UI.Design.ClearStyle style, int step);

        /// <summary>
        /// Plays the track <paramref name="name"/> (an audio file the APK carries, <c>audio/name.m4a</c>: a video's sound) from its
        /// start, stopping the one playing; null stops it. Under the sound effects' toggle; the preview records it.
        /// </summary>
        void Track(string? name);

        /// <summary>The seconds into the track now playing, null while none plays (not started yet, stopped, or none): a video's clock.</summary>
        float? TrackSeconds { get; }
    }
}
