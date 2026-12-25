using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The bookkeeping shared by the Android and the Skia painters:
    /// <list type="bullet">
    /// <item><description>the touch targets of the frame;</description></item>
    /// <item><description>the finger's position, for pressed looks;</description></item>
    /// <item><description>the alpha stack;</description></item>
    /// <item><description>the transform stack, which hit boxes follow;</description></item>
    /// <item><description>hooks the preview uses to record what was drawn.</description></item>
    /// </list>
    /// A frame starts with <see cref="BeginFrame"/>; the host's touches go to <see cref="TouchDown"/>,
    /// <see cref="TouchMove"/> and <see cref="TouchUp"/> (tap or scroll, spec 005 FR-041), and a tap to
    /// <see cref="Dispatch"/>. Engine-free.
    /// </summary>
    public abstract class PainterBase : IPainter
    {
        private readonly List<(Box Box, Action Action)> _hits = new List<(Box, Action)>();
        private readonly List<(Box Box, Action? Previous, Action? Next, int After, Action<float>? Delta)> _scrolls = new List<(Box, Action?, Action?, int, Action<float>?)>();
        private readonly List<(Box Box, int After, Action<DragPhase, float, float> Action)> _drags = new List<(Box, int, Action<DragPhase, float, float>)>();
        private Action<DragPhase, float, float>? _freeDrag;
        private int _dragsAtMark;
        private readonly List<float> _alpha = new List<float>();
        private readonly List<(float Dx, float Dy, float Sx, float Sy, float Cx, float Cy, float Degrees)> _transforms = new List<(float, float, float, float, float, float, float)>();
        private (float X, float Y, float At)? _release;

        // The last full-screen target (a card's scrim): the scroll areas registered before it are covered.
        private int _coverAt = -1;
        private TouchGesture? _gesture;
        private (Action? Previous, Action? Next) _dragTurns;
        private Action<float>? _verticalDrag;
        private float _dragY;
        private readonly ScrollMotion _scrollMotion = new ScrollMotion();
        private Action<float>? _coast;
        private float _scrollAt;
        private float _scrollMaximumSpeed;
        public bool Scrolling => _coast != null && _scrollMotion.Moving;

        public abstract float Width { get; }

        public abstract float Height { get; }

        public float Scale => DesignTokens.ScaleFor(Width, Height);

        public Insets Insets { get; set; }

        /// <summary>Where a finger is down, or null.</summary>
        public (float X, float Y)? Finger { get; set; }

        /// <summary>The host's clock in seconds; set before each frame and each touch.</summary>
        public float Now { get; set; }

        /// <summary>Optional wall-clock input time. Gesture velocity stays accurate while the scene clock is paused.</summary>
        public float? InputTime { get; set; }

        /// <summary>Whether a press is still springing back (the host keeps drawing frames).</summary>
        public bool Springing => _release.HasValue && Now - _release.Value.At < DesignTokens.Motion.Press.Seconds;

        public IReadOnlyList<(Box Box, Action Action)> Hits => _hits;

        public (float X, float Y) TapPoint => _release.HasValue ? (_release.Value.X, _release.Value.Y) : (0f, 0f);

        /// <summary>The alpha everything is multiplied by now.</summary>
        protected float Alpha => _alpha.Count == 0 ? 1f : _alpha[_alpha.Count - 1];

        /// <summary>The screen's density in dots per inch (0: unknown), which turns <c>touch.slop</c> and <c>touch.swipe</c> into pixels.</summary>
        public float Dpi { get; set; }

        /// <summary>Whether the finger down now drags a page that scrolls (it then taps nothing and nothing looks pressed).</summary>
        public bool Dragging => _gesture != null && _gesture.Dragging;

        public virtual void BeginFrame()
        {
            if (Scrolling)
            {
                _coast!(_scrollMotion.Advance(Math.Max(0f, Now - _scrollAt), DesignTokens.Touch.Pixels(12f, Dpi, Width)));
                _scrollAt = Now;
            }
            _hits.Clear();
            _scrolls.Clear();
            _drags.Clear();
            _coverAt = -1;
            _alpha.Clear();
            _transforms.Clear();
        }

        /// <summary>Where this frame's touch areas, alphas and transforms stand now (<see cref="ForgetSince"/>).</summary>
        protected (int Hits, int Scrolls, int CoverAt, int Alphas, int Transforms) FrameMarks()
        {
            _dragsAtMark = _drags.Count;
            return (_hits.Count, _scrolls.Count, _coverAt, _alpha.Count, _transforms.Count);
        }

        /// <summary>
        /// Forgets what was registered since <paramref name="marks"/> (a draw made only for its pictures, <see cref="IPictureWarmer"/>):
        /// its touch areas never take a tap, and an unbalanced alpha or transform never outlives it.
        /// </summary>
        protected void ForgetSince((int Hits, int Scrolls, int CoverAt, int Alphas, int Transforms) marks)
        {
            Trim(_hits, marks.Hits);
            Trim(_scrolls, marks.Scrolls);
            Trim(_drags, Math.Min(_dragsAtMark, _drags.Count));
            _coverAt = marks.CoverAt;
            Trim(_alpha, marks.Alphas);
            Trim(_transforms, marks.Transforms);
        }

        private static void Trim<T>(List<T> list, int count)
        {
            if (list.Count > count)
            {
                list.RemoveRange(count, list.Count - count);
            }
        }

        /// <summary>
        /// A finger goes down (spec 005 FR-041): on a page that scrolls (an uncovered <see cref="Scroll"/> area of the
        /// last frame under it) the touch may become a drag. A tap only reaches a control containing both down and up.
        /// </summary>
        public void TouchDown(float x, float y)
        {
            _freeDrag = null;
            int drag = DragAt(x, y);
            if (drag >= 0)
            {
                // A free drag takes the whole touch: no tap, no scroll.
                _coast = null;
                _gesture = null;
                _freeDrag = _drags[drag].Action;
                Finger = (x, y);
                _freeDrag(DragPhase.Down, x, y);
                return;
            }

            _coast = null;
            _scrollMotion.Press(y, InputTime ?? Now);
            _gesture = TouchGesture.For(Dpi, Width);
            int area = ScrollAt(x, y);
            _dragTurns = area >= 0 ? (_scrolls[area].Previous, _scrolls[area].Next) : (null, null);
            _verticalDrag = area >= 0 ? _scrolls[area].Delta : null;
            _scrollMaximumSpeed = area >= 0 ? _scrolls[area].Box.Height * 2f : Height * 2f;
            _dragY = y;
            _gesture.Press(x, y, area >= 0);
            Finger = (x, y);
        }

        /// <summary>The finger moves: once it drags a page, nothing looks pressed any more.</summary>
        public void TouchMove(float x, float y)
        {
            if (_freeDrag != null)
            {
                Finger = (x, y);
                _freeDrag(DragPhase.Move, x, y);
                return;
            }

            if (_gesture == null || !_gesture.Down)
            {
                return;
            }

            _gesture.Move(x, y);
            _scrollMotion.Record(y, InputTime ?? Now);
            if (_gesture.Dragging && _verticalDrag != null)
            {
                _verticalDrag(y - _dragY);
                _dragY = y;
            }
            Finger = _gesture.Dragging ? ((float, float)?)null : (x, y);
        }

        /// <summary>
        /// The finger lifts: a tap dispatches where it lifted (<see cref="Dispatch"/>); a drag never taps, and a long enough
        /// one turns its page. True when something was tapped or turned.
        /// </summary>
        public bool TouchUp(float x, float y)
        {
            Finger = null;
            if (_freeDrag != null)
            {
                Action<DragPhase, float, float> drag = _freeDrag;
                _freeDrag = null;
                drag(DragPhase.Up, x, y);
                return true;
            }

            if (_gesture == null)
            {
                return false;
            }

            TouchMove(x, y);
            Finger = null;
            GestureEnd end = _gesture.Lift(x, y);
            switch (end.Kind)
            {
                case GestureKind.Tap:
                    // Fixed controls are outside scroll areas, but moving off a menu/filter must not click
                    // another control on release (especially a price below it). Match Unity's captured tap.
                    for (int i = _hits.Count - 1; i >= 0; i--)
                    {
                        if (!_hits[i].Box.Contains(x, y)) continue;
                        if (!_hits[i].Box.Contains(_gesture.Start.X, _gesture.Start.Y)) return false;
                        break;
                    }
                    return Dispatch(x, y);
                case GestureKind.Drag:
                    if (_verticalDrag != null)
                    {
                        _scrollMotion.Release(y, InputTime ?? Now, _scrollMaximumSpeed);
                        _scrollAt = Now;
                        _coast = _verticalDrag;
                        return true;
                    }
                    Action? turn = end.Page > 0 ? _dragTurns.Next : end.Page < 0 ? _dragTurns.Previous : null;
                    turn?.Invoke();
                    return turn != null;
                default:
                    return false;
            }
        }

        /// <summary>The system took the touch: nothing taps.</summary>
        public void TouchCancel()
        {
            if (_freeDrag != null)
            {
                Action<DragPhase, float, float> drag = _freeDrag;
                _freeDrag = null;
                drag(DragPhase.Cancel, 0f, 0f);
            }

            _coast = null;
            _scrollMotion.Stop();
            _gesture?.Cancel();
            Finger = null;
        }

        public void Scroll(Box area, Action? previous = null, Action? next = null) => _scrolls.Add((ToScreen(area), previous, next, _hits.Count, null));
        public void VerticalScroll(Box area, Action<float> delta) => _scrolls.Add((ToScreen(area), null, null, _hits.Count, delta));

        public void Drag(Box area, Action<DragPhase, float, float> drag) => _drags.Add((ToScreen(area), _hits.Count, drag));

        /// <summary>The topmost free-drag area of the last frame under (x, y) that no later target covers, or −1.</summary>
        private int DragAt(float x, float y)
        {
            for (int i = _drags.Count - 1; i >= 0; i--)
            {
                if (_drags[i].After > _coverAt && _drags[i].Box.Contains(x, y))
                {
                    bool covered = false;
                    for (int j = _drags[i].After; j < _hits.Count && !covered; j++)
                    {
                        covered = _hits[j].Box.Contains(x, y);
                    }

                    if (!covered)
                    {
                        return i;
                    }
                }
            }

            return -1;
        }

        /// <summary>The topmost scroll area of the last frame under (x, y) that no later full-screen target covers, or −1.</summary>
        public int ScrollAt(float x, float y)
        {
            for (int i = _scrolls.Count - 1; i >= 0; i--)
            {
                if (_scrolls[i].After > _coverAt && _scrolls[i].Box.Contains(x, y))
                {
                    bool covered=false;
                    for(int j=_scrolls[i].After;j<_hits.Count&&!covered;j++)covered=_hits[j].Box.Contains(x,y);
                    if(!covered)return i;
                }
            }

            return -1;
        }

        /// <summary>Runs the topmost target under a tap; false when none was hit. The lift starts the spring-back.</summary>
        public bool Dispatch(float x, float y)
        {
            _coast = null;
            _scrollMotion.Stop();
            _release = (x, y, Now);
            for (int i = _hits.Count - 1; i >= 0; i--)
            {
                if (_hits[i].Box.Contains(x, y))
                {
                    _hits[i].Action();
                    return true;
                }
            }

            return false;
        }

        public void Hit(Box box, Action action)
        {
            Box screen = ToScreen(box);
            if (screen.Left <= 0f && screen.Top <= 0f && screen.Right >= Width && screen.Bottom >= Height)
            {
                // A card's scrim: the pages' scroll areas under it take no drag.
                _coverAt = _hits.Count;
            }

            _hits.Add((screen, action));
            OnHit(screen);
        }
        public void BlockInput(Box box) => _hits.Add((ToScreen(box), () => { }));

        public bool Pressed(Box box) => Finger.HasValue && ToScreen(box).Contains(Finger.Value.X, Finger.Value.Y);

        public float Released(Box box)
        {
            if (!_release.HasValue || Finger.HasValue)
            {
                return -1f;
            }

            (float x, float y, float at) = _release.Value;
            return ToScreen(box).Contains(x, y) ? Math.Max(0f, Now - at) : -1f;
        }

        public bool Fading => Alpha < 0.996f;

        public void PushAlpha(float alpha) => _alpha.Add(Alpha * Math.Max(0f, Math.Min(1f, alpha)));

        /// <summary>
        /// Whether a label fading now needs a layer of its own: one of several passes (an outline or a look's shadow, extrusion and fill), which
        /// would show each other through when each fades by itself, the outline turning the letters brown.
        /// </summary>
        protected bool FadesWhole(TypeStyle style, TextLook? look) => Fading && (look != null || style.Outline > 0f);

        /// <summary>The box a label's passes stay in, for its layer: the letters with their outline, extrusion and soft shadow round them.</summary>
        protected static Box FadeBox(float left, float baseline, float width, float size)
        {
            float pad = 0.45f * size;
            return new Box(left - pad, baseline - (1.1f * size) - pad, left + width + pad, baseline + (0.3f * size) + pad);
        }

        /// <summary>Whole again inside a layer that carries the alpha itself (closed by <see cref="PopAlpha"/>).</summary>
        protected void PushWhole() => _alpha.Add(1f);

        public void PopAlpha()
        {
            if (_alpha.Count > 0)
            {
                _alpha.RemoveAt(_alpha.Count - 1);
            }
        }

        public void PushTransform(float dx, float dy, float scale, float cx, float cy)
        {
            _transforms.Add((dx, dy, scale, scale, cx, cy, 0f));
            ApplyTransform(dx, dy, scale, scale, cx, cy);
        }

        public void PushSquash(float sx, float sy, float cx, float cy)
        {
            _transforms.Add((0f, 0f, sx, sy, cx, cy, 0f));
            ApplyTransform(0f, 0f, sx, sy, cx, cy);
        }

        public void PushRotate(float degrees, float cx, float cy)
        {
            _transforms.Add((0f, 0f, 1f, 1f, cx, cy, degrees));
            ApplyRotation(degrees, cx, cy);
        }

        public void PopTransform()
        {
            if (_transforms.Count > 0)
            {
                _transforms.RemoveAt(_transforms.Count - 1);
                RestoreTransform();
            }
        }

        public virtual void Mark(string slotId)
        {
        }

        public abstract void Sprite(string name, Box box);
        public abstract void SpritePart(string name, Box source, Box box);
        public abstract void SpriteTint(string name, Box box, Rgba tint);

        public abstract bool HasSprite(string name);

        public abstract (int Width, int Height)? SpriteSize(string name);

        public abstract (byte[] Alpha, int Width, int Height)? SpriteAlpha(string name);

        public abstract void SpriteSkin(string name, Box box, string skinShape, Rgba tint);

        /// <summary>
        /// The embedded resource name of a picture: <c>bg/{name}</c> is an owner background (embedded without its extension,
        /// so a PNG or a JPEG works), <c>brand/{name}</c> the
        /// logo, <c>icon/{name}</c> a booster icon, a variant icon or the lotus and <c>decor/{name}</c> a leaf decoration
        /// (spec 005 pictures.md B, C, D and G, <see cref="OwnerPictures"/>), <c>heromotion/{frame}</c> an animated hero's
        /// frame (spec 005 FR-028, embedded without its extension), <c>avatar/{name}</c> a profile avatar (spec 005 FR-037, a JPEG
        /// embedded without its extension); every other name is a character picture (spec 004
        /// contracts/art-files.md "Loading"). A grey copy (<see cref="GreySuffix"/>) comes from its picture's resource.
        /// </summary>
        public static string SpriteResource(string name)
        {
            if (name.StartsWith("navigation/", StringComparison.Ordinal)) return NavigationSkin.Resource(name);
            if (name.StartsWith("shop/", StringComparison.Ordinal)) return "shop/" + ShopBodyDesign.ResourceName(name.Substring(5)) + ".png";
            if (name == "gameplay/atlas" || name.StartsWith("gameplay/pod-", StringComparison.Ordinal)) return "gameplay/" + GameplaySkin.Atlas + ".png";
            string? grey = GreySource(name);
            if (grey != null)
            {
                // A grey copy is made from its picture's resource.
                return SpriteResource(grey);
            }

            if (name.StartsWith(BackgroundPrefix, StringComparison.Ordinal))
            {
                return "backgrounds/" + name.Substring(BackgroundPrefix.Length);
            }

            if (name.StartsWith(BrandPrefix, StringComparison.Ordinal))
            {
                return "brand/" + name.Substring(BrandPrefix.Length) + ".png";
            }

            if (name.StartsWith(IconPrefix, StringComparison.Ordinal))
            {
                return "icons/" + name.Substring(IconPrefix.Length) + ".png";
            }

            if (name.StartsWith(DecorPrefix, StringComparison.Ordinal))
            {
                // A PNG by its name alone; a JPEG (Slingshot+'s opaque background) by its name with the extension.
                string file = name.Substring(DecorPrefix.Length);
                return "decor/" + file + (file.EndsWith(".jpg", StringComparison.Ordinal) ? string.Empty : ".png");
            }

            if (name.StartsWith(HeroMotionPrefix, StringComparison.Ordinal))
            {
                // Embedded without the extension, as the backgrounds.
                return name;
            }

            if (name.StartsWith(AvatarPrefix, StringComparison.Ordinal))
            {
                // The profile's avatar pictures (JPEG), embedded without the extension.
                return "avatars/" + name.Substring(AvatarPrefix.Length);
            }

            if (name.StartsWith(BadgePrefix, StringComparison.Ordinal))
                return "badges/" + name.Substring(BadgePrefix.Length) + ".png";

            if (name.StartsWith(SlingshotPrefix, StringComparison.Ordinal))
            {
                // The owner's pictures on Slingshot+'s items (OwnerPictures.SlingshotFolder).
                return "slingshot/" + name.Substring(SlingshotPrefix.Length) + ".png";
            }

            if (name.StartsWith(AlbumPrefix, StringComparison.Ordinal))
            {
                // The Scene Album's layers (spec 007), embedded without the extension as the backgrounds (a JPEG or a PNG).
                return name;
            }

            return "characters/" + name + ".png";
        }

        /// <summary>The name prefix of the profile's avatar pictures (<c>avatar/drop_default</c>, spec 005 pictures.md I).</summary>
        public const string AvatarPrefix = "avatar/";
        public const string BadgePrefix = "badge/";

        /// <summary>The name prefix of the owner's pictures on Slingshot+'s items (<c>slingshot/jar-lid-peach</c>, <see cref="OwnerPictures.SlingshotFolder"/>).</summary>
        public const string SlingshotPrefix = "slingshot/";

        /// <summary>The name prefix of the Scene Album's pictures (<c>album/forest-owl</c>, spec 007; <see cref="Bloomlings.Client.Meta.Album.AlbumCatalog"/>).</summary>
        public const string AlbumPrefix = "album/";

        /// <summary>The name prefix of the owner's backgrounds (<c>bg/home</c>).</summary>
        public const string BackgroundPrefix = "bg/";

        /// <summary>The name prefix of the owner's logo pictures (<c>brand/logo</c>).</summary>
        public const string BrandPrefix = "brand/";

        /// <summary>The name prefix of the owner's icon pictures (<c>icon/booster-shuffle</c>, spec 005 pictures.md D).</summary>
        public const string IconPrefix = "icon/";

        /// <summary>The name prefix of the owner's leaf pictures (<c>decor/ivy</c>, spec 005 pictures.md D).</summary>
        public const string DecorPrefix = "decor/";

        /// <summary>
        /// The name prefix of the animated heroes' frames (<c>heromotion/sprig-idle-07</c>, spec 005 FR-028: the
        /// <see cref="HeroMotion.Folder"/> folder, lower case). The painters decode a frame when it is first drawn and keep
        /// it in a cache bounded by bytes (<see cref="HeroFrameStore"/>), never the whole set.
        /// </summary>
        public const string HeroMotionPrefix = "heromotion/";

        /// <summary>Whether a picture name is an animated hero's frame (<see cref="HeroMotionPrefix"/>).</summary>
        public static bool IsHeroFrame(string name) => name.StartsWith(HeroMotionPrefix, StringComparison.Ordinal);

        /// <summary>
        /// The suffix of a picture's grey copy (<c>icon/variant-leaf#grey</c>: a stuck slot's tile icon, spec 005
        /// pictures.md G): the painter makes it once from the picture (<see cref="OwnerPictures.GreyPixels"/>) and caches it.
        /// </summary>
        public const string GreySuffix = "#grey";

        /// <summary>The picture a grey copy is made from (<see cref="GreySuffix"/>), or null for any other name.</summary>
        public static string? GreySource(string name) =>
            name.EndsWith(GreySuffix, StringComparison.Ordinal) ? name.Substring(0, name.Length - GreySuffix.Length) : null;

        /// <summary>A picture of <paramref name="width"/> × <paramref name="height"/> fitted into a box: aspect kept, centered.</summary>
        public static Box Fit(Box box, float width, float height) => CharacterArt.FitBox(box, width, height);

        /// <summary>A box in the current transform, in screen pixels.</summary>
        protected Box ToScreen(Box box)
        {
            float l = box.Left;
            float t = box.Top;
            float r = box.Right;
            float b = box.Bottom;
            for (int i = _transforms.Count - 1; i >= 0; i--)
            {
                (float dx, float dy, float sx, float sy, float cx, float cy, float degrees) = _transforms[i];
                if (degrees != 0f)
                {
                    // A turn: the bounds of the turned corners (clockwise on screen, y down).
                    double a = degrees * Math.PI / 180.0;
                    float cos = (float)Math.Cos(a);
                    float sin = (float)Math.Sin(a);
                    float minX = float.MaxValue;
                    float minY = float.MaxValue;
                    float maxX = float.MinValue;
                    float maxY = float.MinValue;
                    foreach ((float x, float y) in new[] { (l, t), (r, t), (l, b), (r, b) })
                    {
                        float rx = cx + ((x - cx) * cos) - ((y - cy) * sin);
                        float ry = cy + ((x - cx) * sin) + ((y - cy) * cos);
                        minX = Math.Min(minX, rx);
                        minY = Math.Min(minY, ry);
                        maxX = Math.Max(maxX, rx);
                        maxY = Math.Max(maxY, ry);
                    }

                    l = minX;
                    t = minY;
                    r = maxX;
                    b = maxY;
                    continue;
                }

                float l2 = ((l - cx) * sx) + cx + dx;
                float r2 = ((r - cx) * sx) + cx + dx;
                float t2 = ((t - cy) * sy) + cy + dy;
                float b2 = ((b - cy) * sy) + cy + dy;

                // A mirroring transform (a negative scale, PushSquash(-1, 1, …)) swaps the edges.
                l = Math.Min(l2, r2);
                r = Math.Max(l2, r2);
                t = Math.Min(t2, b2);
                b = Math.Max(t2, b2);
            }

            return new Box(l, t, r, b);
        }

        /// <summary>Called for each touch target (the preview checks sizes and overlaps).</summary>
        protected virtual void OnHit(Box screenBox)
        {
        }

        protected abstract void ApplyTransform(float dx, float dy, float sx, float sy, float cx, float cy);

        /// <summary>Turns the canvas by <paramref name="degrees"/> clockwise about (cx, cy) after saving it (<see cref="RestoreTransform"/> undoes it).</summary>
        protected abstract void ApplyRotation(float degrees, float cx, float cy);

        protected abstract void RestoreTransform();

        protected static Rgba Faded(Rgba color, float alpha) => alpha >= 1f ? color : color.WithAlpha(color.A / 255f * alpha);

        public abstract void FillRect(Box box, Rgba color);

        public abstract void FillRound(Box box, float radius, Rgba color);

        public abstract void FillRoundGradient(Box box, float radius, Rgba top, Rgba bottom);

        public abstract void StrokeRound(Box box, float radius, float width, Rgba color, float dashOn = 0f, float dashOff = 0f);

        public abstract void FillCircle(float cx, float cy, float r, Rgba color);

        public abstract void StrokeCircle(float cx, float cy, float r, float width, Rgba color);

        public abstract void Line(float x0, float y0, float x1, float y1, float width, Rgba color);

        public abstract void FillPolygon(float[] points, int first, int count, Rgba color);

        public abstract void StrokePolygon(float[] points, int first, int count, float width, Rgba color, bool closed = true);

        public abstract void Triangles(MeshTexture texture, float[] positions, float[] uvs, int first, int count, float alpha);

        /// <summary>
        /// The length of the array a mesh of so many numbers is copied into: the next eighth of a power of two. Turning meshes ask
        /// for another length nearly every frame; so they share a few dozen arrays, each at most an eighth longer than asked for.
        /// </summary>
        protected static int ArrayLength(int count)
        {
            int step = 8;
            while (step * 16 < count)
            {
                step *= 2;
            }

            return (count + step - 1) / step * step;
        }

        public abstract void Triangles(MeshTexture texture, float[] positions, float[] uvs, ushort[] indices, int firstVertex, int vertexCount, int firstIndex, int indexCount, float alpha, byte[]? vertexAlpha = null, uint[]? vertexTints = null);

        public abstract void Shape(string id, Box box, Rgba color);

        public abstract void ShapeOf(string key, Func<float, float, float> sdf, Box box, Rgba color);

        public abstract void Text(string text, float cx, float cy, TypeStyle style, Rgba color, float maxWidth = 0f, float sizeScale = 1f, TextLook? look = null);

        public abstract void TextLeft(string text, float x, float cy, TypeStyle style, Rgba color, float maxWidth = 0f, float sizeScale = 1f, TextLook? look = null);

        public abstract float MeasureText(string text, TypeStyle style, float sizeScale = 1f);

        public abstract void Backdrop(Box box, BackdropColors colors, BackdropScene scene, string cacheKey);

        public abstract void Picture(string key, Box box, Func<int, int, byte[]> render);

        /// <summary>The cache size of a picture's side (<see cref="UiRaster.Quantize"/>).</summary>
        protected static int PictureSize(float pixels) => UiRaster.Quantize(pixels);

        /// <summary>
        /// How many bytes of pictures a painter keeps (<see cref="PictureCache{T}"/>): past it, the least recently used
        /// pictures not drawn in the last two frames are dropped and render again on demand. Since the volume look (spec 005
        /// FR-044 to FR-048) a screen is mostly pictures: a page's wooden frame alone is about 8.5 MiB on a 1080 × 2340 phone,
        /// a screen's pictures 6 to 20 MiB, and a journey through every screen (<c>playtest/preview -- --perf</c>) about
        /// 56 MiB. The budget holds that, so going back to a screen draws it from the cache instead of rendering it again
        /// (12 MiB, the budget before, dropped Home's pictures on every page and rendered them again on the way back). The
        /// bitmaps live in native memory, beside the hero frames' (<see cref="HeroFrameCacheBytes"/>).
        /// </summary>
        protected const long PictureCacheBytes = 64L * 1024 * 1024;

        /// <summary>
        /// How many bytes of decoded hero frames a painter keeps (<see cref="HeroFrameStore"/>): a frame is held as its
        /// palette picture, one byte a pixel, so the 576 frames (24 fps) would take about 70 MiB and Home's four idle loops
        /// take 47 MiB. The budget holds those loops and the last reaction or two (about 6 MiB each), never the whole set:
        /// past it the least recently drawn frames (an earlier hero's reaction first, as the idle loops come round every
        /// 4 s) are dropped and decode again when drawn next. It must stay above the idle loops, or Home would decode every
        /// frame it draws.
        /// </summary>
        protected const long HeroFrameCacheBytes = 60L * 1024 * 1024;

        /// <summary>
        /// How many bytes of hero frames a painter keeps expanded to RGBA for drawing (the frames on screen and the few
        /// before them): with <see cref="HeroFrameCacheBytes"/>, at most about 68 MiB of decoded frames.
        /// </summary>
        protected const long HeroDrawCacheBytes = 8L * 1024 * 1024;

        public abstract void PushClip(Box box);

        public abstract void PushClipRound(Box box, float radius);

        public abstract void PushClipOutsideCircle(float cx, float cy, float radius);

        public abstract void PopClip();

        /// <summary>The text size in pixels, shrunk to fit <paramref name="maxWidth"/> down to the style's minimum.</summary>
        protected float FitSize(string text, TypeStyle style, float maxWidth, float sizeScale, Func<string, float, float> measureAt)
        {
            float size = style.Size * Scale * sizeScale;
            if (maxWidth <= 0f || text.Length == 0)
            {
                return size;
            }

            float width = measureAt(text, size);
            if (width <= maxWidth)
            {
                return size;
            }

            float min = style.Min * Scale * sizeScale;
            return Math.Max(min, size * maxWidth / width);
        }

        /// <summary>The text as drawn: uppercase when the style says so.</summary>
        protected static string Cased(string text, TypeStyle style) => style.Upper ? text.ToUpperInvariant() : text;

        /// <summary>The bundled font file of a style (spec 003 contracts/fonts.md): ExtraBold for bold styles, else SemiBold.</summary>
        public static string FontResource(bool bold) => bold ? "fonts/Nunito-ExtraBold.ttf" : "fonts/Nunito-SemiBold.ttf";

        /// <summary>The steps of a label's extrusion (contracts/painter-text.md): 4 copies, each at least one pixel apart.</summary>
        protected static (int Count, float Step) Extrusion(TextLook look, float size)
        {
            if (look.ExtrudeEm <= 0f)
            {
                return (0, 0f);
            }

            const int count = 4;
            return (count, Math.Max(1f, look.ExtrudeEm * size / count));
        }
    }
}
