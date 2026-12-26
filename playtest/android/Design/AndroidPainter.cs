using System;
using System.Collections.Generic;
using System.Threading;
using Android.Graphics;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;
using Color = Android.Graphics.Color;

namespace Bloomlings.Playtest.Droid
{
    /// <summary>
    /// <see cref="IPainter"/> over <see cref="Canvas"/> (spec 002 research R3): the full playtest APK's drawing of the
    /// designed screens. Shape masks become cached ALPHA_8 bitmaps tinted by the paint color. The garden backdrop
    /// becomes a cached bitmap scaled with filtering. Text uses the bundled Nunito faces (spec 003 contracts/fonts.md),
    /// falling back to the system typeface, and labels with a look get their shadow, extrusion, outline and gradient
    /// fill (contracts/painter-text.md). The generated character pictures (spec 004) are embedded PNG files, decoded once
    /// with <see cref="BitmapFactory"/>. The kit's material pictures (spec 005 <c>UiRaster</c>) become premultiplied
    /// ARGB_8888 bitmaps drawn with filtering, in a cache bounded by bytes (<see cref="PictureCache{T}"/>). The animated
    /// heroes' frames (spec 005 FR-028) are decoded when first drawn into palette pictures kept in a cache bounded by bytes
    /// (<see cref="HeroFrameStore"/>), and the frames on screen are expanded into a few reused bitmaps
    /// (<see cref="HeroBitmaps"/>), never all 576 at once. The gameplay lawn renders on a worker thread; until it is ready
    /// the lawn's flat gradient shows, then the view redraws.
    /// </summary>
    public sealed class AndroidPainter : PainterBase, IPictureWarmer, ICachedIllustration, ITransientPictures, IRetainedDrawings, IPictureReady
    {
        /// <summary>How many vertical gradients are kept before they are all made again.</summary>
        private const int GradientCacheLimit = 256;

        private const long MiB = 1024L * 1024;

        /// <summary>
        /// The phone's memory (<c>ActivityManager.MemoryInfo.TotalMem</c>), 0 on a low-memory phone or when it cannot say: the
        /// caches below grow with it. A page of the owner's pictures is 20 to 60 MiB decoded now (a 1536 px decor picture alone
        /// is up to 9 MiB), so the old fixed 64 MiB of sprites dropped every page on the way to the next one and made it again
        /// on the way back, behind the waiting ring. Must come before the caches (fields start in their order).
        /// </summary>
        private static readonly long s_ram = TotalRam();

        /// <summary>A cache's budget: its share of the phone's memory, between its floor (the old fixed budget) and its ceiling.</summary>
        private static long Budget(long floor, int share, long ceiling) => Math.Max(floor, Math.Min(ceiling, s_ram / share));

        private static long TotalRam()
        {
            try
            {
                if (Android.App.Application.Context.GetSystemService(Android.Content.Context.ActivityService) is not Android.App.ActivityManager manager || manager.IsLowRamDevice)
                {
                    return 0;
                }

                using var info = new Android.App.ActivityManager.MemoryInfo();
                manager.GetMemoryInfo(info);
                return info.TotalMem;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        private static readonly Dictionary<(MaskKind Kind, string Key, int Size), MaskMade> Masks = new Dictionary<(MaskKind, string, int), MaskMade>();

        /// <summary>The sizes made of each mask, for a stand-in while a new size is made (<see cref="DrawMask"/>).</summary>
        private static readonly Dictionary<(MaskKind Kind, string Key), List<MaskMade>> MaskSizes = new Dictionary<(MaskKind, string), List<MaskMade>>();

        /// <summary>A made mask, its size and the last published frame that drew it.</summary>
        private sealed class MaskMade
        {
            public MaskMade(Bitmap bitmap, int size)
            {
                Bitmap = bitmap;
                Size = size;
            }

            public Bitmap Bitmap { get; }

            public int Size { get; }

            public long Drawn { get; set; }
        }

        /// <summary>How many frames have been published (the masks' clock of <see cref="MaskMade.Drawn"/>).</summary>
        private static long s_published;

        // The one new size of a picture or a mask being made while its stand-in shows: a bar's fill running asks for a new size
        // every frame, and making each in turn would fill the workers and the ready results with sizes nobody draws.
        private static readonly Dictionary<string, (int Width, int Height)> StandIns = new Dictionary<string, (int, int)>(StringComparer.Ordinal);
        private static readonly Dictionary<(MaskKind Kind, string Key), int> MaskStandIns = new Dictionary<(MaskKind, string), int>();
        private static readonly Dictionary<string, Bitmap> Backdrops = new Dictionary<string, Bitmap>(StringComparer.Ordinal);
        private static readonly PictureCache<Bitmap> Pictures = new PictureCache<Bitmap>(Budget(PictureCacheBytes, 64, 128 * MiB), bitmap => bitmap.Dispose());
        private static readonly Dictionary<(int Top, int Bottom, float Height), LinearGradient> Gradients = new Dictionary<(int, int, float), LinearGradient>();
        private static readonly PictureCache<Bitmap> Sprites = new PictureCache<Bitmap>(Budget(64 * MiB, 24, 256 * MiB), bitmap => bitmap.Dispose());
        private static readonly PictureCache<Bitmap> Illustrations = new PictureCache<Bitmap>(16L * 1024 * 1024, bitmap => bitmap.Dispose());
        private static readonly Dictionary<string, (byte[], int, int)?> Alphas = new Dictionary<string, (byte[], int, int)?>(StringComparer.Ordinal);
        private static readonly HeroFrameStore HeroFrames = new HeroFrameStore(HeroFrameCacheBytes);
        private static readonly HeroBitmaps HeroDraws = new HeroBitmaps(HeroDrawCacheBytes);

        /// <summary>
        /// The hero frames that are not palette PNGs (Home's team, lossy WebP in full colour), decoded as any picture but held
        /// apart from <see cref="Sprites"/>, so four heroes playing never push the pages' pictures out.
        /// </summary>
        private static readonly PictureCache<Bitmap> HeroSprites = new PictureCache<Bitmap>(Budget(HeroFrameCacheBytes, 96, 96 * MiB), bitmap => bitmap.Dispose());

        /// <summary>How close in size a cached picture or mask must be to stand in for one being made (each side, as a ratio).</summary>
        private const float NearRatio = 1.6f;

        // The Java enum constants, fetched once (each read of Paint.Style.Fill and the like is a call into Java).
        private static readonly Paint.Style s_fillStyle = Paint.Style.Fill!;
        private static readonly Paint.Style s_strokeStyle = Paint.Style.Stroke!;
        private static readonly Paint.Style s_fillAndStroke = Paint.Style.FillAndStroke!;
        private static readonly Paint.Cap s_roundCap = Paint.Cap.Round!;
        private static readonly Paint.Cap s_buttCap = Paint.Cap.Butt!;
        private static readonly Paint.Join s_roundJoin = Paint.Join.Round!;
        private static readonly Paint.Join s_miterJoin = Paint.Join.Miter!;
        private static readonly Shader.TileMode s_clamp = Shader.TileMode.Clamp!;
        private static readonly Shader.TileMode s_repeat = Shader.TileMode.Repeat!;

        // The paint's state as last written, so a draw writes only what changed: every write is a call into Java, and a
        // screen draws hundreds to thousands of shapes and pictures a frame (the Reset and four setters each draw made
        // before were most of a frame's calls). Only Fill, Stroke, Shade and Effect write the paint.
        private int _paintColor = unchecked((int)0xFF000000);
        private bool _paintStroke;
        private float _paintWidth;
        private Paint.Cap _paintCap = Paint.Cap.Butt!;
        private Paint.Join _paintJoin = Paint.Join.Miter!;
        private Shader? _paintShader;
        private PathEffect? _paintEffect;
        private int _sourceLeft, _sourceTop, _sourceRight, _sourceBottom;

        private readonly Paint _paint = new Paint(PaintFlags.AntiAlias | PaintFlags.FilterBitmap);
        private readonly Paint _text = new Paint(PaintFlags.AntiAlias);
        private static Typeface? s_bold;
        private static Typeface? s_regular;
        private static Typeface? s_shop;
        private readonly Typeface _bold = s_bold ??= LoadFont(true) ?? Typeface.Create(Typeface.Default, TypefaceStyle.Bold)!;
        private readonly Typeface _regular = s_regular ??= LoadFont(false) ?? Typeface.Default!;
        private readonly Typeface _shop = s_shop ??= LoadFontResource("fonts/LilitaOne-Regular.ttf") ?? Typeface.Default!;
        private readonly RectF _rect = new RectF();
        private readonly Android.Graphics.Path _polygon = new Android.Graphics.Path();
        private readonly Rect _source = new Rect();
        private Canvas _canvas = null!;
        private Canvas _output = null!;
        private Android.Graphics.Picture? _candidate;
        private readonly ReadyFrame<Android.Graphics.Picture> _frames = new ReadyFrame<Android.Graphics.Picture>(picture => picture.Dispose());
        private float _width;
        private float _height;

        public bool PreparingFrame => _frames.Waiting;
        private bool _transient;

        public void Transient(Action draw)
        {
            bool previous = _transient;
            _transient = true;
            try { draw(); }
            finally { _transient = previous; }
        }

        /// <summary>The <see cref="Redraw"/> of the painter that drew last: a lawn finished on a worker thread asks it for a frame.</summary>
        private static Action? s_redraw;

        public override float Width => _width;

        public override float Height => _height;

        /// <summary>
        /// Asks the host view for another frame, from any thread (<c>View.PostInvalidate</c>): a lawn rendered on a worker
        /// thread is ready.
        /// </summary>
        public Action? Redraw { get; set; }

        /// <summary>Called on the UI thread when Android needs memory; visible and recent images stay valid.</summary>
        public static void ReleaseUnused()
        {
            Pictures.TrimUnused();
            Sprites.TrimUnused();
            Illustrations.TrimUnused();
            HeroFrames.TrimUnused();
            HeroSprites.TrimUnused();
            SweepKept(2);
        }

        /// <summary>What a cached mask was made from.</summary>
        private enum MaskKind
        {
            Shape,
            Composite,
            Skin,
        }

        /// <summary>Starts a frame on a view's canvas.</summary>
        public void Begin(Canvas canvas, float width, float height, Client.UI.Design.Insets insets)
        {
            if (_width != width || _height != height) _frames.Dispose();
            _output = canvas;
            _width = width;
            _height = height;
            Insets = insets;
            Volatile.Write(ref s_redraw, Redraw);
            _frames.Begin();
            _candidate = new Android.Graphics.Picture();
            _canvas = _candidate.BeginRecording((int)width, (int)height)!;
            BeginFrame();
        }

        /// <summary>Retains the previous display list until every visible resource of this frame is ready.</summary>
        public void End()
        {
            _candidate!.EndRecording();
            bool published = _frames.Publish(_candidate);
            _candidate = null;
            _canvas = _output;
            if (_frames.Current != null) _canvas.DrawPicture(_frames.Current);
            else _canvas.DrawColor(new Color(236, 244, 222));
            if (published)
            {
                // A retained display list still references its bitmaps. Do not evict/reuse them while it is displayed.
                s_published++;
                Pictures.NextFrame(); Sprites.NextFrame(); Illustrations.NextFrame();
                HeroFrames.NextFrame(); HeroDraws.NextFrame(); HeroSprites.NextFrame();
            }
            else
            {
                Waiting(Android.OS.SystemClock.UptimeMillis());
            }

            if (published)
            {
                _waitingSince = 0;
            }
        }

        /// <summary>When the frame started waiting for its pictures (uptime ms), 0 while frames publish.</summary>
        private long _waitingSince;

        /// <summary>How long a frame waits for its pictures before the waiting sign shows (most waits end sooner, unseen).</summary>
        private const long WaitingSignDelayMs = 350;

        /// <summary>
        /// The waiting sign over the kept frame, once it has waited <see cref="WaitingSignDelayMs"/>: the game's lotus petals in
        /// a ring on a parchment disc, lit one after another (the splash's petals, not a system spinner). Drawn with plain
        /// shapes: it has no pictures of its own and cannot wait for the picture workers itself.
        /// </summary>
        private void Waiting(long now)
        {
            if (_waitingSince == 0)
            {
                _waitingSince = now;
            }

            long waited = now - _waitingSince;
            if (waited < WaitingSignDelayMs)
            {
                return;
            }

            float show = Math.Min(1f, (waited - WaitingSignDelayMs) / 200f);
            float radius = Math.Max(14f, _width * .032f), x = _width * .5f, y = _height * .45f;
            _canvas.DrawCircle(x, y, radius * 1.75f, Fill(DesignTokens.Colors.ParchmentTop.WithAlpha(0.94f * show)));
            _canvas.DrawCircle(x, y, radius * 1.75f, Stroke(DesignTokens.Colors.ParchmentEdge.WithAlpha(show), radius * .12f, s_buttCap, s_miterJoin));
            const int petals = 8;
            float head = (now % 960) / 960f * petals;
            for (int i = 0; i < petals; i++)
            {
                // The petal just lit is the brightest; the ones before it fade behind it.
                float behind = (head - i + petals) % petals;
                float lit = 0.25f + (0.75f * Math.Max(0f, 1f - (behind / 5f)));
                _canvas.Save();
                _canvas.Rotate(i * (360f / petals), x, y);
                _rect.Set(x - (radius * .22f), y - (radius * 1.05f), x + (radius * .22f), y - (radius * .35f));
                _canvas.DrawOval(_rect, Fill(DesignTokens.Colors.LotusFill.WithAlpha(show * lit)));
                _canvas.Restore();
            }
        }

        private void Missing(string key)
        {
            if (!_recording && !_transient && !s_pictureWork.Failed(key)) _frames.Missing();
        }

        protected override void ApplyTransform(float dx, float dy, float sx, float sy, float cx, float cy)
        {
            _canvas.Save();
            _canvas.Translate(dx, dy);
            _canvas.Scale(sx, sy, cx, cy);
        }

        protected override void ApplyRotation(float degrees, float cx, float cy)
        {
            _canvas.Save();
            _canvas.Rotate(degrees, cx, cy);
        }

        /// <summary>
        /// A bundled Nunito face: the embedded file is written to the cache folder once, then loaded from there. Null
        /// (logged once) keeps the system typeface, so text never disappears.
        /// </summary>
        private static Typeface? LoadFont(bool bold) => LoadFontResource(FontResource(bold));
        private static Typeface? LoadFontResource(string resource)
        {
            try
            {
                string folder = Android.App.Application.Context.CacheDir!.AbsolutePath;
                string path = System.IO.Path.Combine(folder, System.IO.Path.GetFileName(resource));
                using (System.IO.Stream? stream = typeof(AndroidPainter).Assembly.GetManifestResourceStream(resource))
                {
                    if (stream == null)
                    {
                        Android.Util.Log.Warn("Bloomlings", resource + " is not embedded; using the system font");
                        return null;
                    }

                    if (!System.IO.File.Exists(path) || new System.IO.FileInfo(path).Length != stream.Length)
                    {
                        using System.IO.FileStream file = System.IO.File.Create(path);
                        stream.CopyTo(file);
                    }
                }

                return Typeface.CreateFromFile(path);
            }
            catch (Exception e)
            {
                Android.Util.Log.Warn("Bloomlings", "Could not load " + resource + ": " + e.Message);
                return null;
            }
        }

        protected override void RestoreTransform() => _canvas.Restore();

        /// <summary>The paint filling in <paramref name="color"/> (faded by the painter's alpha), with no shader or path effect.</summary>
        private Paint Fill(Rgba color)
        {
            Plain();
            if (_paintStroke)
            {
                _paint.SetStyle(s_fillStyle);
                _paintStroke = false;
            }

            Ink(color);
            return _paint;
        }

        /// <summary>The paint stroking in <paramref name="color"/>, <paramref name="width"/> wide, with that cap and join.</summary>
        private Paint Stroke(Rgba color, float width, Paint.Cap cap, Paint.Join join)
        {
            Plain();
            if (!_paintStroke)
            {
                _paint.SetStyle(s_strokeStyle);
                _paintStroke = true;
            }

            if (width != _paintWidth)
            {
                _paint.StrokeWidth = width;
                _paintWidth = width;
            }

            if (!ReferenceEquals(cap, _paintCap))
            {
                _paint.StrokeCap = cap;
                _paintCap = cap;
            }

            if (!ReferenceEquals(join, _paintJoin))
            {
                _paint.StrokeJoin = join;
                _paintJoin = join;
            }

            Ink(color);
            return _paint;
        }

        /// <summary>No shader and no path effect on the paint (both written only when one was set).</summary>
        private void Plain()
        {
            Shade(null);
            Effect(null);
        }

        private void Shade(Shader? shader)
        {
            if (!ReferenceEquals(shader, _paintShader))
            {
                _paint.SetShader(shader);
                _paintShader = shader;
            }
        }

        private void Effect(PathEffect? effect)
        {
            if (!ReferenceEquals(effect, _paintEffect))
            {
                _paint.SetPathEffect(effect);
                _paintEffect = effect;
            }
        }

        private void Ink(Rgba color)
        {
            Rgba c = Faded(color, Alpha);
            int argb = (c.A << 24) | (c.R << 16) | (c.G << 8) | c.B;
            if (argb != _paintColor)
            {
                _paint.Color = new Color(argb);
                _paintColor = argb;
            }
        }

        /// <summary>The source rectangle of a bitmap draw, written only when it changed.</summary>
        private Rect Source(int left, int top, int right, int bottom)
        {
            if (left != _sourceLeft || top != _sourceTop || right != _sourceRight || bottom != _sourceBottom)
            {
                _source.Set(left, top, right, bottom);
                _sourceLeft = left;
                _sourceTop = top;
                _sourceRight = right;
                _sourceBottom = bottom;
            }

            return _source;
        }

        private static Color ToColor(Rgba c) => Color.Argb(c.A, c.R, c.G, c.B);

        private RectF R(Box b)
        {
            _rect.Set(b.Left, b.Top, b.Right, b.Bottom);
            return _rect;
        }

        public override void FillRect(Box box, Rgba color) => _canvas.DrawRect(box.Left, box.Top, box.Right, box.Bottom, Fill(color));

        public override void FillRound(Box box, float radius, Rgba color)
        {
            float r = Math.Min(radius, box.Height / 2f);
            _canvas.DrawRoundRect(box.Left, box.Top, box.Right, box.Bottom, r, r, Fill(color));
        }

        public override void FillRoundGradient(Box box, float radius, Rgba top, Rgba bottom)
        {
            if (box.Height <= 0f)
            {
                return;
            }

            Paint paint = Fill(top);
            // One gradient per pair of colors and height, from 0 down to the height; the box is drawn moved up to 0.
            Color from = ToColor(Faded(top, Alpha));
            Color to = ToColor(Faded(bottom, Alpha));
            (int, int, float) key = (from.ToArgb(), to.ToArgb(), box.Height);
            if (!Gradients.TryGetValue(key, out LinearGradient? shader))
            {
                if (Gradients.Count >= GradientCacheLimit)
                {
                    Shade(null);
                    foreach (LinearGradient old in Gradients.Values)
                    {
                        old.Dispose();
                    }

                    Gradients.Clear();
                }

                shader = new LinearGradient(0f, 0f, 0f, box.Height, from, to, s_clamp);
                Gradients[key] = shader;
            }

            Shade(shader);
            float r = Math.Min(radius, box.Height / 2f);
            _canvas.Save();
            _canvas.Translate(0f, box.Top);
            _canvas.DrawRoundRect(box.Left, 0f, box.Right, box.Height, r, r, paint);
            _canvas.Restore();
        }

        public override void StrokeRound(Box box, float radius, float width, Rgba color, float dashOn = 0f, float dashOff = 0f)
        {
            Paint paint = Stroke(color, width, s_buttCap, s_miterJoin);
            float r = Math.Min(radius, box.Height / 2f);
            if (dashOn > 0f)
            {
                using var dash = new DashPathEffect(new[] { dashOn, dashOff }, 0f);
                Effect(dash);
                _canvas.DrawRoundRect(box.Left, box.Top, box.Right, box.Bottom, r, r, paint);
                Effect(null);
                return;
            }

            _canvas.DrawRoundRect(box.Left, box.Top, box.Right, box.Bottom, r, r, paint);
        }

        public override void FillCircle(float cx, float cy, float r, Rgba color) => _canvas.DrawCircle(cx, cy, r, Fill(color));

        public override void StrokeCircle(float cx, float cy, float r, float width, Rgba color) =>
            _canvas.DrawCircle(cx, cy, r, Stroke(color, width, s_buttCap, s_miterJoin));

        public override void Line(float x0, float y0, float x1, float y1, float width, Rgba color) =>
            _canvas.DrawLine(x0, y0, x1, y1, Stroke(color, width, s_roundCap, s_miterJoin));

        public override void FillPolygon(float[] points, int first, int count, Rgba color)
        {
            if (count < 3)
            {
                return;
            }

            Polygon(points, first, count, close: true);
            _canvas.DrawPath(_polygon, Fill(color));
        }

        public override void StrokePolygon(float[] points, int first, int count, float width, Rgba color, bool closed = true)
        {
            if (count < 2)
            {
                return;
            }

            Polygon(points, first, count, closed);
            _canvas.DrawPath(_polygon, Stroke(color, width, s_roundCap, s_roundJoin));
        }

        // ---- Triangles of a picture (Slingshot+'s skins) ----

        /// <summary>The vertex mode, fetched once (a Java enum constant).</summary>
        private static Canvas.VertexMode? s_triangles;

        /// <summary>
        /// The picture shaders by the picture's key, each with the bitmap it samples: made again when the cache hands out a new
        /// bitmap for the key (the old one was dropped and made again), never one a mesh.
        /// </summary>
        private static readonly Dictionary<string, (Bitmap Bitmap, BitmapShader Shader)> MeshShaders = new Dictionary<string, (Bitmap, BitmapShader)>(StringComparer.Ordinal);

        // The vertex arrays by their length: the binding copies a whole managed array across to Java for each call, so each
        // mesh gets one of exactly its length, kept for the next frame's (a frame's meshes come in a few lengths).
        private readonly Dictionary<int, float[]> _meshVertices = new Dictionary<int, float[]>();
        private readonly Dictionary<int, float[]> _meshTexels = new Dictionary<int, float[]>();

        /// <summary>
        /// Draws the triangles with <c>Canvas.drawVertices</c> (TRIANGLES, a <see cref="BitmapShader"/> of the picture; the
        /// texture coordinates are the bitmap's pixels): one call a mesh, its two arrays crossing to Java once each. Hardware
        /// canvases draw vertices from Android 10 (API 29), the playtest's minimum; the full playtest records its frames into an
        /// <c>android.graphics.Picture</c>, which keeps them as any other draw. While the picture is still being made or decoded
        /// the frame waits for it (<see cref="Missing"/>), as for the other pictures.
        /// </summary>
        public override void Triangles(MeshTexture texture, float[] positions, float[] uvs, int first, int count, float alpha)
        {
            count -= count % 3;
            if (count < 3)
            {
                return;
            }

            Bitmap? bitmap = MeshBitmap(texture, out string key);
            if (bitmap == null || _recording)
            {
                return;
            }

            if (!MeshShaders.TryGetValue(key, out (Bitmap Bitmap, BitmapShader Shader) entry) || !ReferenceEquals(entry.Bitmap, bitmap))
            {
                if (entry.Shader != null)
                {
                    Shade(null);
                    entry.Shader.Dispose();
                }

                entry = (bitmap, new BitmapShader(bitmap, s_clamp, s_clamp));
                MeshShaders[key] = entry;
            }

            MeshShaderUsed[key] = s_meshFrame;

            int floats = count * 2;
            float[] vertices = Room(_meshVertices, floats), texels = Room(_meshTexels, floats);
            float w = bitmap.Width, h = bitmap.Height;
            int from = first * 2;
            for (int i = 0; i < floats; i += 2)
            {
                vertices[i] = positions[from + i];
                vertices[i + 1] = positions[from + i + 1];
                texels[i] = uvs[from + i] * w;
                texels[i + 1] = uvs[from + i + 1] * h;
            }

            Paint paint = Fill(Rgba.White.WithAlpha(Math.Max(0f, Math.Min(1f, alpha))));
            Shade(entry.Shader);
            s_triangles ??= Canvas.VertexMode.Triangles;

            // vertexCount counts the floats of the vertices array (two a vertex), as does the texels'.
            _canvas.DrawVertices(s_triangles!, floats, vertices, 0, texels, 0, null, 0, null, 0, 0, paint);
        }

        /// <summary>
        /// The picture shaders of indexed meshes by the picture's key and whether it repeats (<see cref="MeshTexture.Repeat"/>),
        /// each with the bitmap it samples: made again when the cache hands out a new bitmap for the key.
        /// </summary>
        private static readonly Dictionary<(string Key, bool Repeat), (Bitmap Bitmap, BitmapShader Shader)> IndexedShaders = new Dictionary<(string, bool), (Bitmap, BitmapShader)>();

        // The frame each mesh shader was last drawn in: one unused for ShaderIdleFrames goes (with it the bitmap it holds,
        // which the picture cache may have evicted already; a page left behind keeps nothing pinned past its budget).
        private static readonly Dictionary<(string Key, bool Repeat), int> IndexedShaderUsed = new Dictionary<(string, bool), int>();
        private static readonly Dictionary<string, int> MeshShaderUsed = new Dictionary<string, int>(StringComparer.Ordinal);
        private static readonly List<(string Key, bool Repeat)> s_idleIndexed = new List<(string, bool)>();
        private static readonly List<string> s_idleMesh = new List<string>();
        private static int s_meshFrame;

        /// <summary>How many frames a mesh shader may go undrawn before it and its bitmap are let go (about 10 s).</summary>
        private const int ShaderIdleFrames = 600;

        /// <summary>The most mesh arrays of distinct lengths kept a kind (more: they are all let go and made again as needed).</summary>
        private const int ArraysKept = 64;

        public override void BeginFrame()
        {
            base.BeginFrame();
            s_meshFrame++;
            if (s_meshFrame % 120 == 0)
            {
                SweepMeshShaders();
                SweepKept(ShaderIdleFrames);
            }
        }

        /// <summary>Lets go of the mesh shaders not drawn for <see cref="ShaderIdleFrames"/> frames (disposing them).</summary>
        private static void SweepMeshShaders()
        {
            s_idleIndexed.Clear();
            foreach (KeyValuePair<(string Key, bool Repeat), int> used in IndexedShaderUsed)
            {
                if (s_meshFrame - used.Value > ShaderIdleFrames)
                {
                    s_idleIndexed.Add(used.Key);
                }
            }

            foreach ((string Key, bool Repeat) key in s_idleIndexed)
            {
                if (IndexedShaders.TryGetValue(key, out (Bitmap Bitmap, BitmapShader Shader) entry))
                {
                    entry.Shader.Dispose();
                    IndexedShaders.Remove(key);
                }

                IndexedShaderUsed.Remove(key);
            }

            s_idleMesh.Clear();
            foreach (KeyValuePair<string, int> used in MeshShaderUsed)
            {
                if (s_meshFrame - used.Value > ShaderIdleFrames)
                {
                    s_idleMesh.Add(used.Key);
                }
            }

            foreach (string key in s_idleMesh)
            {
                if (MeshShaders.TryGetValue(key, out (Bitmap Bitmap, BitmapShader Shader) entry))
                {
                    entry.Shader.Dispose();
                    MeshShaders.Remove(key);
                }

                MeshShaderUsed.Remove(key);
            }
        }

        // The indexed meshes' arrays by their lengths (ArrayLength: the binding copies each whole managed array across to Java on
        // every call, so a mesh never takes a much bigger one; the canvas is told how many numbers count): vertices, texels,
        // colours and indices.
        private readonly Dictionary<int, float[]> _indexedVertices = new Dictionary<int, float[]>();
        private readonly Dictionary<int, float[]> _indexedTexels = new Dictionary<int, float[]>();
        private readonly Dictionary<int, int[]> _indexedColors = new Dictionary<int, int[]>();
        private readonly Dictionary<int, short[]> _indexedIndices = new Dictionary<int, short[]>();

        /// <summary>
        /// Draws indexed triangles with <c>Canvas.drawVertices</c> (TRIANGLES; a <see cref="BitmapShader"/> of the picture,
        /// CLAMP or REPEAT; the texture coordinates in the bitmap's pixels; with <paramref name="vertexAlpha"/> a colour a vertex,
        /// white at its alpha, which the canvas combines with the shader by MODULATE, so a feathered skirt fades): one call a mesh,
        /// its four arrays crossing to Java once each. The paint filters the bitmap (set explicitly: <c>Fill</c> resets it), and a
        /// made bitmap of 256 pixels or more keeps mipmaps (a repeating detail picture drawn small). Hardware canvases draw vertices
        /// from Android 10 (API 29), the playtest's minimum.
        /// </summary>
        public override void Triangles(MeshTexture texture, float[] positions, float[] uvs, ushort[] indices, int firstVertex, int vertexCount, int firstIndex, int indexCount, float alpha, byte[]? vertexAlpha = null, uint[]? vertexTints = null)
        {
            indexCount -= indexCount % 3;
            if (indexCount < 3 || vertexCount < 3)
            {
                return;
            }

            Bitmap? bitmap = MeshBitmap(texture, out string key);
            if (bitmap == null || _recording)
            {
                return;
            }

            (string, bool) shaderKey = (key, texture.Repeat);
            if (!IndexedShaders.TryGetValue(shaderKey, out (Bitmap Bitmap, BitmapShader Shader) entry) || !ReferenceEquals(entry.Bitmap, bitmap))
            {
                if (entry.Shader != null)
                {
                    Shade(null);
                    entry.Shader.Dispose();
                }

                Shader.TileMode mode = texture.Repeat ? s_repeat : s_clamp;
                if (texture.SpriteName == null && Math.Max(bitmap.Width, bitmap.Height) >= 256 && !bitmap.HasMipMap)
                {
                    bitmap.HasMipMap = true;
                }

                entry = (bitmap, new BitmapShader(bitmap, mode, mode));
                IndexedShaders[shaderKey] = entry;
            }

            IndexedShaderUsed[shaderKey] = s_meshFrame;

            int floats = vertexCount * 2;
            float[] vertices = Room(_indexedVertices, floats), texels = Room(_indexedTexels, floats);
            int[]? colors = vertexAlpha != null || vertexTints != null ? Room(_indexedColors, vertexCount) : null;
            short[] order = Room(_indexedIndices, indexCount);
            float w = bitmap.Width, h = bitmap.Height;
            int from = firstVertex * 2;
            for (int i = 0; i < floats; i += 2)
            {
                vertices[i] = positions[from + i];
                vertices[i + 1] = positions[from + i + 1];
                texels[i] = uvs[from + i] * w;
                texels[i + 1] = uvs[from + i + 1] * h;
            }

            if (vertexTints != null)
            {
                for (int i = 0; i < vertexCount; i++)
                {
                    colors![i] = unchecked((int)vertexTints[firstVertex + i]);
                }
            }
            else if (colors != null)
            {
                for (int i = 0; i < vertexCount; i++)
                {
                    colors[i] = (vertexAlpha![firstVertex + i] << 24) | 0xFFFFFF;
                }
            }

            for (int i = 0; i < indexCount; i++)
            {
                // Java's shorts carry the unsigned vertex numbers bit for bit (the canvas reads them as uint16).
                order[i] = unchecked((short)indices[firstIndex + i]);
            }

            // The paint filters its bitmaps from the start (its flags) and nothing turns that off.
            Paint paint = Fill(Rgba.White.WithAlpha(Math.Max(0f, Math.Min(1f, alpha))));
            Shade(entry.Shader);
            s_triangles ??= Canvas.VertexMode.Triangles;

            // vertexCount counts the floats of the vertices array (two a vertex), as does the texels'.
            _canvas.DrawVertices(s_triangles!, floats, vertices, 0, texels, 0, colors, 0, order, 0, indexCount, paint);
        }

        // The drawings kept (IRetainedDrawings): the canvas's own recordings, each with the mesh pictures and the sprites it samples.
        // Static, as the picture caches: ReleaseUnused lets go of them too.
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<object, Kept> KeptDrawings = new System.Runtime.CompilerServices.ConditionalWeakTable<object, Kept>();
        private HashSet<MeshTexture>? _keeping;
        private HashSet<string>? _keepingSprites;

        private sealed class Kept
        {
            public long Version = long.MinValue;
            public float Alpha;
            public Android.Graphics.Picture? Picture;
            public readonly List<(MeshTexture Texture, Bitmap Bitmap)> Used = new List<(MeshTexture, Bitmap)>();
            public readonly List<(string Name, Bitmap Bitmap)> Sprites = new List<(string, Bitmap)>();

            /// <summary>The frame it was last drawn in.</summary>
            public int Drawn;
        }

        /// <summary>
        /// Lets go of the recordings not drawn for some frames: a page left behind would hold every bitmap they sample, past the
        /// picture caches' budgets, for as long as the app lives.
        /// </summary>
        private static void SweepKept(int idle)
        {
            foreach (KeyValuePair<object, Kept> kept in KeptDrawings)
            {
                if (s_meshFrame - kept.Value.Drawn > idle)
                {
                    Drop(kept.Value);
                }
            }
        }

        /// <summary>
        /// Draws a scene again from the recording of its last drawing (<see cref="IRetainedDrawings"/>): one call for thousands.
        /// Every frame it still asks the cache for each picture the recording samples, so none is let go while it shows, and
        /// draws anew when one was made again.
        /// </summary>
        public void Retained(object owner, long version, Action draw)
        {
            if (_recording)
            {
                draw();
                return;
            }

            Kept kept = KeptDrawings.GetOrCreateValue(owner);
            kept.Drawn = s_meshFrame;
            if (kept.Version != version || kept.Alpha != Alpha)
            {
                kept.Version = version;
                kept.Alpha = Alpha;
                Drop(kept);
                draw();
                return;
            }

            if (kept.Picture != null)
            {
                bool whole = true;
                foreach ((MeshTexture texture, Bitmap bitmap) in kept.Used)
                {
                    Bitmap? now = MeshBitmap(texture, out string key);
                    whole &= ReferenceEquals(now, bitmap);
                    IndexedShaderUsed[(key, texture.Repeat)] = s_meshFrame;
                }

                foreach ((string name, Bitmap bitmap) in kept.Sprites)
                {
                    whole &= ReferenceEquals(LoadSprite(name), bitmap);
                }

                if (!whole)
                {
                    Drop(kept);
                    draw();
                    return;
                }

                _canvas.DrawPicture(kept.Picture);
                return;
            }

            // The second frame of a version: its commands go into a recording of their own, drawn at once.
            int missing = _frames.MissingCount;
            Canvas canvas = _canvas;
            var picture = new Android.Graphics.Picture();
            var used = new HashSet<MeshTexture>();
            var sprites = new HashSet<string>(StringComparer.Ordinal);
            bool done = false;
            try
            {
                _canvas = picture.BeginRecording((int)_width, (int)_height)!;
                _keeping = used;
                _keepingSprites = sprites;
                draw();
                done = true;
            }
            finally
            {
                _keeping = null;
                _keepingSprites = null;
                _canvas = canvas;
                picture.EndRecording();
                if (!done)
                {
                    picture.Dispose();
                }
            }

            _canvas.DrawPicture(picture);
            if (_frames.MissingCount != missing)
            {
                // Something it needs is still being made: this frame waits, and the next records again.
                picture.Dispose();
                return;
            }

            kept.Picture = picture;
            foreach (MeshTexture texture in used)
            {
                if (MeshBitmap(texture, out _) is { } bitmap)
                {
                    kept.Used.Add((texture, bitmap));
                }
            }

            foreach (string name in sprites)
            {
                if (LoadSprite(name) is { } bitmap)
                {
                    kept.Sprites.Add((name, bitmap));
                }
            }
        }

        private static void Drop(Kept kept)
        {
            kept.Picture?.Dispose();
            kept.Picture = null;
            kept.Used.Clear();
            kept.Sprites.Clear();
        }

        /// <summary>An array with room for so many numbers (what is past them is left from before: never read).</summary>
        private static T[] Room<T>(Dictionary<int, T[]> arrays, int count)
        {
            int length = ArrayLength(count);
            if (!arrays.TryGetValue(length, out T[]? array))
            {
                if (arrays.Count >= ArraysKept)
                {
                    arrays.Clear();
                }

                array = new T[length];
                arrays[length] = array;
            }

            return array;
        }

        /// <summary>
        /// A mesh's picture and its key: the owner's, decoded on the picture worker (<see cref="LoadSprite"/>), or a made one at
        /// its size, made on the worker and kept with the pictures; null (the frame waits) while it is on its way.
        /// </summary>
        private Bitmap? MeshBitmap(MeshTexture texture, out string key)
        {
            // The shaders' key: the sprite's name or the made picture's key (a made picture has one size), no string built a frame.
            _keeping?.Add(texture);
            if (texture.SpriteName != null)
            {
                key = texture.SpriteName;
                return LoadSprite(texture.SpriteName);
            }

            key = string.Empty;
            if (texture.Key == null || texture.Render == null || texture.Width <= 0 || texture.Height <= 0)
            {
                return null;
            }

            int w = texture.Width, h = texture.Height;
            key = texture.Key;
            if (Pictures.TryGet(texture.Key, w, h, out Bitmap bitmap))
            {
                return bitmap;
            }

            string work = UiRaster.CacheKey(texture.Key, w, h);
            if (s_pictureWork.TryTake(work, out Bitmap ready))
            {
                Pictures.Add(texture.Key, w, h, ready, w * h * 4);
                return ready;
            }

            Missing(work);
            QueuePicture(texture.Key, w, h, texture.Render, urgent: !_recording);
            return null;
        }

        /// <summary>The reused path through the points (a recorded picture keeps its own copy of each path drawn).</summary>
        private void Polygon(float[] points, int first, int count, bool close)
        {
            _polygon.Reset();
            int at = first * 2;
            _polygon.MoveTo(points[at], points[at + 1]);
            for (int i = 1; i < count; i++)
            {
                _polygon.LineTo(points[at + (i * 2)], points[at + (i * 2) + 1]);
            }

            if (close)
            {
                _polygon.Close();
            }
        }

        public override void Shape(string id, Box box, Rgba color) => DrawMask(MaskKind.Shape, id, null, box, color);

        public override void ShapeOf(string key, Func<float, float, float> sdf, Box box, Rgba color) => DrawMask(MaskKind.Composite, key, sdf, box, color);

        private void DrawMask(MaskKind kind, string key, Func<float, float, float>? sdf, Box box, Rgba color)
        {
            int size = ShapeRaster.Quantize(Math.Max(box.Width, box.Height));
            if (!Masks.TryGetValue((kind, key, size), out MaskMade? mask))
            {
                string workKey = "mask/" + kind + "/" + key + "/" + size;
                if (s_pictureWork.TryTake(workKey, out Bitmap ready))
                {
                    mask = Adopt(kind, key, size, ready);
                }
                else
                {
                    MaskMade? near = _recording ? null : NearMask(kind, key, size);
                    if (near == null)
                    {
                        Missing(workKey);
                        RequestMask(kind, key, sdf, size, urgent: !_recording);
                        return;
                    }

                    // A shape growing or shrinking frame by frame shows its nearest made mask while its own is made, one new
                    // size at a time (as the pictures' stand-ins).
                    if (MaskStandIns.TryGetValue((kind, key), out int flying))
                    {
                        string flyingKey = "mask/" + kind + "/" + key + "/" + flying;
                        if (s_pictureWork.TryTake(flyingKey, out Bitmap landed))
                        {
                            Adopt(kind, key, flying, landed).Drawn = s_published;
                            MaskStandIns.Remove((kind, key));
                            near = NearMask(kind, key, size) ?? near;
                        }
                        else if (!s_pictureWork.Contains(flyingKey) || s_pictureWork.Failed(flyingKey))
                        {
                            MaskStandIns.Remove((kind, key));
                        }
                    }

                    if (!MaskStandIns.ContainsKey((kind, key)))
                    {
                        MaskStandIns[(kind, key)] = size;
                        RequestMask(kind, key, sdf, size, urgent: true);
                    }

                    mask = near;
                }
            }

            mask.Drawn = s_published;
            if (_recording) return;

            _canvas.DrawBitmap(mask.Bitmap, Source(0, 0, mask.Size, mask.Size), R(box), Fill(color));
        }

        /// <summary>Keeps a made mask and lists its size among its shape's.</summary>
        private static MaskMade Adopt(MaskKind kind, string key, int size, Bitmap bitmap)
        {
            var made = new MaskMade(bitmap, size);
            Masks[(kind, key, size)] = made;
            if (!MaskSizes.TryGetValue((kind, key), out List<MaskMade>? sizes))
            {
                sizes = new List<MaskMade>(1);
                MaskSizes[(kind, key)] = sizes;
            }

            sizes.Add(made);
            return made;
        }

        /// <summary>Asks the workers for a mask of a shape at a size.</summary>
        private static void RequestMask(MaskKind kind, string key, Func<float, float, float>? sdf, int size, bool urgent)
        {
            Func<float, float, float> shape = kind switch
            {
                MaskKind.Shape => ShapeLibrary.Get(key),
                MaskKind.Skin => ShapeLibrary.SkinPattern(key),
                _ => sdf!,
            };
            s_pictureWork.Request("mask/" + kind + "/" + key + "/" + size, size * size, () =>
                WarmBitmap(ShapeRaster.Mask(shape, size, topDown: true), size * size, size, size, Bitmap.Config.Alpha8!), urgent);
        }

        /// <summary>
        /// The made mask of a shape nearest <paramref name="size"/> within <see cref="NearRatio"/> and drawn in one of the last
        /// two published frames (a shape changing size on screen, not one first shown), or null.
        /// </summary>
        private static MaskMade? NearMask(MaskKind kind, string key, int size)
        {
            if (!MaskSizes.TryGetValue((kind, key), out List<MaskMade>? sizes))
            {
                return null;
            }

            MaskMade? best = null;
            foreach (MaskMade made in sizes)
            {
                if (made.Drawn >= s_published - 2 && Math.Max(made.Size, size) <= NearRatio * Math.Min(made.Size, size)
                    && (best == null || Math.Abs(made.Size - size) < Math.Abs(best.Size - size)))
                {
                    best = made;
                }
            }

            return best;
        }

        private float MeasureAt(string text, TypeStyle style, float size)
        {
            _text.SetTypeface(ShopBodyDesign.IsShopFont(style)?_shop:style.Bold ? _bold : _regular);
            _text.TextSize = size;
            return _text.MeasureText(text);
        }

        public override float MeasureText(string text, TypeStyle style, float sizeScale = 1f) =>
            MeasureAt(Cased(text, style), style, style.Size * Scale * sizeScale);

        public override void Text(string text, float cx, float cy, TypeStyle style, Rgba color, float maxWidth = 0f, float sizeScale = 1f, TextLook? look = null) =>
            DrawText(text, cx, cy, style, color, maxWidth, sizeScale, centered: true, look);

        public override void TextLeft(string text, float x, float cy, TypeStyle style, Rgba color, float maxWidth = 0f, float sizeScale = 1f, TextLook? look = null) =>
            DrawText(text, x, cy, style, color, maxWidth, sizeScale, centered: false, look);

        private void DrawText(string text, float x, float cy, TypeStyle style, Rgba color, float maxWidth, float sizeScale, bool centered, TextLook? look)
        {
            if (_recording || text.Length == 0)
            {
                return;
            }

            string shown = Cased(text, style);
            float size = FitSize(shown, style, maxWidth, sizeScale, (t, s) => MeasureAt(t, style, s));
            _text.Reset();
            _text.AntiAlias = true;
            _text.SetTypeface(ShopBodyDesign.IsShopFont(style)?_shop:style.Bold ? _bold : _regular);
            _text.TextSize = size;
            float width = _text.MeasureText(shown);
            float left = centered ? x - (width / 2f) : x;
            float baseline = cy - ((_text.Descent() + _text.Ascent()) / 2f);
            if (FadesWhole(style, look))
            {
                _fading.Alpha = (int)Math.Round(255f * Alpha);
                int layer = _canvas.SaveLayer(R(FadeBox(left, baseline, width, size)), _fading);
                PushWhole();
                DrawPasses(shown, left, baseline, size, style, color, look);
                PopAlpha();
                _canvas.RestoreToCount(layer);
                return;
            }

            DrawPasses(shown, left, baseline, size, style, color, look);
        }

        /// <summary>The paint a fading label's layer is laid down with.</summary>
        private readonly Paint _fading = new Paint();

        /// <summary>A label's passes: its look's, or its outline and its letters.</summary>
        private void DrawPasses(string shown, float left, float baseline, float size, TypeStyle style, Rgba color, TextLook? look)
        {
            if (look != null)
            {
                DrawLook(shown, left, baseline, size, look);
                return;
            }

            if (style.Outline > 0f)
            {
                _text.SetStyle(s_strokeStyle);
                _text.StrokeWidth = style.Outline * Scale * (size / (style.Size * Scale));
                _text.StrokeJoin = s_roundJoin;
                _text.Color = ToColor(Faded(DesignTokens.Colors.TextOutline, Alpha));
                _canvas.DrawText(shown, left, baseline, _text);
            }

            _text.SetStyle(s_fillStyle);
            _text.Color = ToColor(Faded(color, Alpha));
            _canvas.DrawText(shown, left, baseline, _text);
        }

        /// <summary>A label with volume (contracts/painter-text.md): shadow, extrusion, outline, gradient fill.</summary>
        private void DrawLook(string shown, float left, float baseline, float size, TextLook look)
        {
            float stroke = look.OutlineEm * size * 2f;
            (int count, float step) = Extrusion(look, size);
            _text.StrokeJoin = s_roundJoin;
            if (look.ShadowAlpha > 0f)
            {
                _text.SetStyle(s_fillAndStroke);
                _text.StrokeWidth = stroke;
                _text.Color = ToColor(Faded(DesignTokens.Colors.GardenShadow.WithAlpha(look.ShadowAlpha), Alpha));
                _text.SetMaskFilter(Blur(Math.Max(1f, 0.06f * size)));
                _canvas.DrawText(shown, left, baseline + ((look.ExtrudeEm + 0.05f) * size), _text);
                _text.SetMaskFilter(null);
            }

            if (look.Emboss.HasValue)
            {
                _text.SetStyle(s_fillStyle);
                _text.Color = ToColor(Faded(look.Emboss.Value, Alpha));
                _canvas.DrawText(shown, left, baseline + (0.05f * size), _text);
            }

            if (stroke > 0f)
            {
                _text.SetStyle(s_fillAndStroke);
                _text.StrokeWidth = stroke;
                _text.Color = ToColor(Faded(look.Outline, Alpha));
                for (int k = count; k >= 0; k--)
                {
                    _canvas.DrawText(shown, left, baseline + (k * step), _text);
                }
            }

            _text.SetStyle(s_fillStyle);
            _text.Color = ToColor(Faded(look.FillTop, Alpha));

            // The fill's gradient runs from 0 down to the letters' height, kept per colors and height (as the rounded
            // boxes' gradients), and the letters are drawn moved up by its top: no shader is made for every label.
            float top = baseline - (size * 0.7f);
            _text.SetShader(TextGradient(ToColor(Faded(look.FillTop, Alpha)).ToArgb(), ToColor(Faded(look.FillBottom, Alpha)).ToArgb(), baseline - top));
            _canvas.Save();
            _canvas.Translate(0f, top);
            _canvas.DrawText(shown, left, baseline - top, _text);
            _canvas.Restore();
            _text.SetShader(null);
        }

        private static readonly Dictionary<(int Top, int Bottom, float Height), LinearGradient> TextGradients = new Dictionary<(int, int, float), LinearGradient>();
        private static readonly Dictionary<float, BlurMaskFilter> Blurs = new Dictionary<float, BlurMaskFilter>();

        /// <summary>A label fill's gradient from 0 to <paramref name="height"/> (30% of it in the top color), kept; all are made again past the limit.</summary>
        private static LinearGradient TextGradient(int top, int bottom, float height)
        {
            if (!TextGradients.TryGetValue((top, bottom, height), out LinearGradient? shader))
            {
                if (TextGradients.Count >= GradientCacheLimit)
                {
                    foreach (LinearGradient old in TextGradients.Values)
                    {
                        old.Dispose();
                    }

                    TextGradients.Clear();
                }

                shader = new LinearGradient(0f, 0f, 0f, height, new[] { top, bottom }, new[] { 0.3f, 1f }, s_clamp);
                TextGradients[(top, bottom, height)] = shader;
            }

            return shader;
        }

        /// <summary>A label shadow's blur of <paramref name="radius"/> px, kept per radius (a few type sizes).</summary>
        private static BlurMaskFilter Blur(float radius)
        {
            if (!Blurs.TryGetValue(radius, out BlurMaskFilter? blur))
            {
                if (Blurs.Count >= GradientCacheLimit)
                {
                    foreach (BlurMaskFilter old in Blurs.Values)
                    {
                        old.Dispose();
                    }

                    Blurs.Clear();
                }

                blur = new BlurMaskFilter(radius, BlurMaskFilter.Blur.Normal!);
                Blurs[radius] = blur;
            }

            return blur;
        }

        /// <summary>Fallback garden scenes use the same producer as other graphics, including their bitmap upload.</summary>
        public override void Backdrop(Box box, BackdropColors colors, BackdropScene scene, string cacheKey)
        {
            float step = BackdropRaster.Downscale(scene);
            int w = Math.Max(32, (int)(box.Width / step));
            int h = Math.Max(32, (int)(box.Height / step));
            string key = cacheKey + "@" + w + "x" + h;
            if (!Backdrops.TryGetValue(key, out Bitmap? bitmap))
            {
                string workKey = "backdrop/" + key;
                if (s_pictureWork.TryTake(workKey, out Bitmap ready))
                {
                    bitmap = ready;
                    Backdrops[key] = bitmap;
                }
                else
                {
                    Missing(workKey);
                    s_pictureWork.Request(workKey, w * h * 4, () => WarmBitmap(BackdropRaster.Render(w, h, colors, scene), w * h * 4, w, h), urgent: !_recording);
                    if (!_recording)
                        FillRoundGradient(box, 0f, BackdropRaster.IsLawn(scene) ? DesignTokens.Colors.LawnLight : colors.SkyTop,
                            BackdropRaster.IsLawn(scene) ? DesignTokens.Colors.LawnDark : colors.SkyBottom);
                    return;
                }
            }
            if (_recording) return;
            _canvas.DrawBitmap(bitmap, Source(0, 0, w, h), R(box), Fill(Rgba.White));
        }

        public override void Picture(string key, Box box, Func<int, int, byte[]> render)
        {
            if (box.Width <= 0f || box.Height <= 0f)
            {
                return;
            }

            int w = PictureSize(box.Width);
            int h = PictureSize(box.Height);
            if (!Pictures.TryGet(key, w, h, out Bitmap bitmap))
            {
                string cacheKey = UiRaster.CacheKey(key, w, h);
                int bytes = w * h * 4;
                if (s_pictureWork.TryTake(cacheKey, out Bitmap ready))
                {
                    bitmap = ready;
                    Pictures.Add(key, w, h, bitmap, bytes);
                }
                else if (!_recording && Pictures.TryGetNear(key, w, h, NearRatio, out Bitmap near, out int nw, out int nh))
                {
                    // A box growing or shrinking frame by frame (a bar's fill, a popping card) shows its nearest made size
                    // stretched while its own is made, instead of holding the whole frame back every few pixels. One new size
                    // is made at a time: once it lands it joins the cache (a nearer stand-in) and the size of that moment is next.
                    if (StandIns.TryGetValue(key, out (int Width, int Height) flying))
                    {
                        string flyingKey = UiRaster.CacheKey(key, flying.Width, flying.Height);
                        if (s_pictureWork.TryTake(flyingKey, out Bitmap landed))
                        {
                            Pictures.Add(key, flying.Width, flying.Height, landed, flying.Width * flying.Height * 4);
                            StandIns.Remove(key);
                            if (Pictures.TryGetNear(key, w, h, NearRatio, out Bitmap nearer, out int rw, out int rh))
                            {
                                (near, nw, nh) = (nearer, rw, rh);
                            }
                        }
                        else if (!s_pictureWork.Contains(flyingKey) || s_pictureWork.Failed(flyingKey))
                        {
                            StandIns.Remove(key);
                        }
                    }

                    if (!StandIns.ContainsKey(key))
                    {
                        StandIns[key] = (w, h);
                        QueuePicture(key, w, h, render, urgent: true);
                    }

                    _canvas.DrawBitmap(near, Source(0, 0, nw, nh), R(box), Fill(Rgba.White));
                    return;
                }
                else
                {
                    Missing(cacheKey);
                    QueuePicture(key, w, h, render, urgent: !_recording);
                    return;
                }
            }
            if (_recording) return;

            _canvas.DrawBitmap(bitmap, Source(0, 0, w, h), R(box), Fill(Rgba.White));
        }

        public bool PictureReady(string key, Box box)
        {
            if (box.Width <= 0f || box.Height <= 0f)
            {
                return false;
            }

            int w = PictureSize(box.Width);
            int h = PictureSize(box.Height);
            if (Pictures.TryGet(key, w, h, out Bitmap _))
            {
                return true;
            }

            // Made on a worker and waiting to be taken: taken into the cache now, as Picture would.
            if (s_pictureWork.TryTake(UiRaster.CacheKey(key, w, h), out Bitmap ready))
            {
                Pictures.Add(key, w, h, ready, w * h * 4);
                return true;
            }

            return false;
        }

        public void Illustration(string key, Box bounds, Action draw)
        {
            if (_recording) { draw(); return; }
            int w = PictureSize(bounds.Width), h = PictureSize(bounds.Height);
            if (!Illustrations.TryGet(key, w, h, out Bitmap bitmap))
            {
                string workKey = "illustration/" + UiRaster.CacheKey(key, w, h);
                if (s_pictureWork.TryTake(workKey, out Bitmap ready))
                {
                    bitmap = ready;
                    Illustrations.Add(key, w, h, bitmap, bitmap.AllocationByteCount);
                }
                else
                {
                    if (s_pictureWork.Contains(workKey)) { draw(); return; }
                    // Record once for this frame; the same commands can be flattened off the UI thread when complete.
                    int requested = s_pictureWork.Requested;
                    var recording = new Android.Graphics.Picture();
                    Canvas original = _canvas;
                    var marks = FrameMarks();
                    bool complete = false;
                    try
                    {
                        _canvas = recording.BeginRecording(w, h)!;
                        _canvas.Scale(w / bounds.Width, h / bounds.Height);
                        _canvas.Translate(-bounds.Left, -bounds.Top);
                        draw();
                        complete = true;
                    }
                    finally
                    {
                        _canvas = original; recording.EndRecording(); ForgetSince(marks);
                        if (!complete) recording.Dispose();
                    }
                    _canvas.DrawPicture(recording, R(bounds));
                    // Newly requested components were absent in the recording, even if their jobs already finished.
                    if (s_pictureWork.Requested != requested || s_pictureWork.Progress < 1f) { recording.Dispose(); return; }
                    if (!s_pictureWork.Request(workKey, w * h * 4, () =>
                    {
                        try
                        {
                            Bitmap snapshot = Bitmap.CreateBitmap(w, h, Bitmap.Config.Argb8888!)!;
                            using (var canvas = new Canvas(snapshot)) canvas.DrawPicture(recording);
                            snapshot.PrepareToDraw();
                            return snapshot;
                        }
                        finally { recording.Dispose(); }
                    })) recording.Dispose();
                    return;
                }
            }
            _canvas.DrawBitmap(bitmap, Source(0, 0, w, h), R(bounds), Fill(Rgba.White));
        }

        // ---- Warming (IPictureWarmer) ----

        /// <summary>
        /// The picture workers: as many as half the phone's cores, two to four (one before: a page's 20 to 40 pictures were
        /// decoded and made one after another, so the Shop waited seconds behind the ring on its first opening). Speculative
        /// warming never takes the last one (<see cref="PictureWorkQueue{T}"/>).
        /// </summary>
        private static readonly int s_workers = Math.Max(2, Math.Min(4, Environment.ProcessorCount / 2));

        private static readonly PictureWorkQueue<Bitmap> s_pictureWork = new PictureWorkQueue<Bitmap>(
            Budget(32 * MiB, 128, 64 * MiB), bitmap => bitmap.Dispose(),
            () => { Interlocked.Increment(ref s_workDone); Volatile.Read(ref s_redraw)?.Invoke(); },
            error => Android.Util.Log.Warn("Bloomlings", "Picture preparation failed: " + error.Message),
            bitmap => bitmap.AllocationByteCount,
            s_workers);

        private static int s_workDone;

        /// <summary>How many pictures the workers have finished so far: a waiting frame is tried again only once it grew.</summary>
        public static int WorkDone => Volatile.Read(ref s_workDone);

        /// <summary>The pictures queued or being made.</summary>
        public static int WorkPending => s_pictureWork.Pending;

        /// <summary>The caches' bytes and budgets (MiB), for the performance meter.</summary>
        public static (long Sprites, long SpriteBudget, long Made, long MadeBudget, long Heroes) CacheMiB =>
            (Sprites.Bytes / MiB, Sprites.BudgetBytes / MiB, Pictures.Bytes / MiB, Pictures.BudgetBytes / MiB, HeroSprites.Bytes / MiB);

        /// <summary>
        /// Draws the kept frame and the waiting sign again without running the screens (<see cref="DesignView"/> while no
        /// picture has finished since the last try): the screens' drawing is skipped while nothing can have changed, so the
        /// workers have the cores.
        /// </summary>
        public void DrawRetained(Canvas canvas)
        {
            Canvas saved = _canvas;
            _canvas = canvas;
            try
            {
                if (_frames.Current != null) canvas.DrawPicture(_frames.Current);
                else canvas.DrawColor(new Color(236, 244, 222));
                Waiting(Android.OS.SystemClock.UptimeMillis());
            }
            finally
            {
                _canvas = saved;
            }
        }

        /// <summary>Says once (<c>adb logcat -s Bloomlings</c>) what the caches and the workers were given on this phone.</summary>
        public static void LogBudgets() =>
            Android.Util.Log.Info("Bloomlings", $"pictures: {s_ram / MiB} MiB of memory, {s_workers} workers, sprites {Sprites.BudgetBytes / MiB} MiB, made {Pictures.BudgetBytes / MiB} MiB, hero frames {HeroSprites.BudgetBytes / MiB} MiB");

        // Each worker's own direct upload buffer (several workers make pictures at once); one larger than
        // UploadKeptBytes is let go after its picture.
        [ThreadStatic] private static Java.Nio.ByteBuffer? s_warmUpload;
        [ThreadStatic] private static IntPtr s_warmUploadAddress;
        [ThreadStatic] private static int s_warmUploadBytes;
        private const int UploadKeptBytes = 4 * 1024 * 1024;
        private static Bitmap? s_sinkBitmap;
        private static Canvas? s_sink;
        private bool _recording;
        public bool WarmsPictures => true;
        public float WarmProgress => s_pictureWork.Progress;

        private static void QueuePicture(string key, int w, int h, Func<int, int, byte[]> render, bool urgent)
        {
            int bytes = checked(w * h * 4);

            // A bud's opening is dozens of large frames shown once: on the disk they would push out what every launch needs.
            PictureStore? store = key.StartsWith(BudLook.OpenKeys, StringComparison.Ordinal) ? null : s_store;
            s_pictureWork.Request(UiRaster.CacheKey(key, w, h), bytes, () =>
            {
                // Disk reads, rasterization, premultiplication and upload all belong to the producer.
                byte[] rgba = store != null && store.Has(key, w, h) ? new byte[bytes] : Array.Empty<byte>();
                bool stored = rgba.Length == bytes && store!.TryRead(key, w, h, 4, rgba);
                if (!stored)
                {
                    rgba = render(w, h);
                    if (rgba.Length != bytes) throw new ArgumentException("Invalid picture size: " + key);
                    Premultiply(rgba);
                    store?.Write(key, w, h, rgba, bytes);
                }
                return WarmBitmap(rgba, bytes, w, h);
            }, urgent);
        }

        public void Warm(Action draw)
        {
            if (_recording) { draw(); return; }
            Canvas real = _canvas;
            var marks = FrameMarks();
            s_sink ??= new Canvas(s_sinkBitmap = Bitmap.CreateBitmap(1, 1, Bitmap.Config.Argb8888!)!);
            int save = s_sink.Save();
            _canvas = s_sink; _recording = true;
            try { draw(); }
            finally
            {
                _recording = false; s_sink.RestoreToCount(save); _canvas = real; ForgetSince(marks);
            }
        }

        /// <summary>A picture or mask bitmap, made on the producer through its reused direct upload buffer.</summary>
        private static Bitmap WarmBitmap(byte[] pixels, int bytes, int width, int height, Bitmap.Config? config = null)
        {
            Bitmap bitmap = Bitmap.CreateBitmap(width, height, config ?? Bitmap.Config.Argb8888!)!;
            if (s_warmUpload == null || s_warmUploadBytes < bytes)
            {
                s_warmUpload?.Dispose();
                s_warmUpload = Java.Nio.ByteBuffer.AllocateDirect(bytes)!;
                s_warmUploadAddress = Android.Runtime.JNIEnv.GetDirectBufferAddress(s_warmUpload.Handle);
                s_warmUploadBytes = bytes;
            }

            System.Runtime.InteropServices.Marshal.Copy(pixels, 0, s_warmUploadAddress, bytes);
            s_warmUpload.Rewind();
            bitmap.CopyPixelsFromBuffer(s_warmUpload);
            if (s_warmUploadBytes > UploadKeptBytes)
            {
                s_warmUpload.Dispose();
                s_warmUpload = null;
                s_warmUploadAddress = IntPtr.Zero;
                s_warmUploadBytes = 0;
            }

            // Asks the render thread to upload it to the GPU ahead too (from any thread, Android 7 and later).
            bitmap.PrepareToDraw();
            return bitmap;
        }

        /// <summary>
        /// How many bytes of made pictures the APK keeps on disk between launches (<see cref="PictureStore"/>): a few
        /// journeys through the screens and their level sizes.
        /// </summary>
        private const long StoreBytes = 160L * 1024 * 1024;

        private static PictureStore? s_store;

        /// <summary>
        /// Keeps the made pictures on disk between launches (<see cref="PictureStore"/>) in <paramref name="cacheFolder"/>'s
        /// <c>pictures</c> folder, one folder per build (<paramref name="fingerprint"/>): a screen seen in an earlier launch
        /// opens without making its pictures again. Called once by the view; without it pictures are only made.
        /// </summary>
        public static void OpenStore(string cacheFolder, string fingerprint)
        {
            if (s_store != null)
            {
                return;
            }

            s_store = new PictureStore(System.IO.Path.Combine(cacheFolder, "pictures"), fingerprint, StoreBytes)
            {
                Failed = message => Android.Util.Log.Warn("Bloomlings", message),
            };
        }

        /// <summary>Straight to premultiplied alpha, in place.</summary>
        private static void Premultiply(byte[] rgba)
        {
            for (int i = 0; i < rgba.Length; i += 4)
            {
                int a = rgba[i + 3];
                if (a == 255)
                {
                    continue;
                }

                rgba[i] = (byte)(((rgba[i] * a) + 127) / 255);
                rgba[i + 1] = (byte)(((rgba[i + 1] * a) + 127) / 255);
                rgba[i + 2] = (byte)(((rgba[i + 2] * a) + 127) / 255);
            }
        }

        public override bool HasSprite(string name)
        {
            if (IsHeroFrame(name)) return HeroFrames.Has(name);
            if (!SpriteExists(name) || s_pictureWork.Failed("sprite/" + name)) return false;
            LoadSprite(name);
            return true;
        }

        private static bool SpriteExists(string name)
        {
            string? grey = GreySource(name);
            return grey != null ? SpriteExists(grey) : PlaytestFiles.Has(SpriteResource(name));
        }

        public override (int Width, int Height)? SpriteSize(string name)
        {
            if (IsHeroFrame(name))
            {
                PalettePicture? frame = HeroFrames.Get(name);
                if (frame != null) return (frame.Width, frame.Height);
                if (!HeroFrames.Has(name)) return null;
            }

            Bitmap? bitmap = LoadSprite(name);
            return bitmap == null ? null : (bitmap.Width, bitmap.Height);
        }

        public override (byte[] Alpha, int Width, int Height)? SpriteAlpha(string name)
        {
            if (!Alphas.TryGetValue(name, out (byte[], int, int)? alpha))
            {
                Bitmap? bitmap = LoadSprite(name);
                alpha = null;
                if (bitmap != null)
                {
                    int w = bitmap.Width;
                    int h = bitmap.Height;
                    var colors = new int[w * h];
                    bitmap.GetPixels(colors, 0, w, 0, 0, w, h);
                    var bytes = new byte[colors.Length];
                    for (int i = 0; i < colors.Length; i++)
                    {
                        bytes[i] = (byte)(colors[i] >> 24);
                    }

                    alpha = (bytes, w, h);
                }

                // A pending sprite has no alpha yet; do not cache that temporary absence.
                if (bitmap != null || !SpriteExists(name) || s_pictureWork.Failed("sprite/" + name)) Alphas[name] = alpha;
            }

            return alpha;
        }

        public override void SpritePart(string name, Box source, Box box)
        {
            (Bitmap Bitmap, int Width, int Height)? picture = Drawable(name);
            if (picture == null)
            {
                return;
            }

            _canvas.DrawBitmap(picture.Value.Bitmap, Source((int)Math.Round(source.Left), (int)Math.Round(source.Top), (int)Math.Round(source.Right), (int)Math.Round(source.Bottom)), R(box), Fill(Rgba.White));
        }

        public override void Sprite(string name, Box box)
        {
            (Bitmap Bitmap, int Width, int Height)? picture = Drawable(name);
            if (picture == null)
            {
                return;
            }

            (Bitmap bitmap, int w, int h) = picture.Value;
            _canvas.DrawBitmap(bitmap, Source(0, 0, w, h), R(Fit(box, w, h)), Fill(Rgba.White));
        }

        public override void SpriteSkin(string name, Box box, string skinShape, Rgba tint)
        {
            (Bitmap Bitmap, int Width, int Height)? picture = Drawable(name);
            if (picture == null)
            {
                return;
            }

            // A layer: the pattern, then the picture with DST_IN, so the pattern stays only on the picture.
            (Bitmap bitmap, int w, int h) = picture.Value;
            Box fitted = Fit(box, w, h);
            int layer = _canvas.SaveLayer(R(fitted), null);
            DrawMask(MaskKind.Skin, skinShape, null, fitted, tint);
            using var mask = new Paint(PaintFlags.AntiAlias | PaintFlags.FilterBitmap);
            using var mode = new PorterDuffXfermode(PorterDuff.Mode.DstIn!);
            mask.SetXfermode(mode);
            _canvas.DrawBitmap(bitmap, Source(0, 0, w, h), R(fitted), mask);
            _canvas.RestoreToCount(layer);
        }

        public override void SpriteTint(string name,Box box,Rgba tint)
        {
            var picture=Drawable(name);
            if(!picture.HasValue) return;
            var (bitmap,w,h)=picture.Value;
            using var filter=new PorterDuffColorFilter(new Color(tint.R,tint.G,tint.B),PorterDuff.Mode.SrcIn!);
            using var paint=new Paint(PaintFlags.AntiAlias|PaintFlags.FilterBitmap);
            paint.SetColorFilter(filter);
            paint.Alpha=(int)(tint.A*Alpha);
            _canvas.DrawBitmap(bitmap,Source(0,0,w,h),R(Fit(box,w,h)),paint);
        }

        /// <summary>
        /// A picture to draw and the size of its part of the bitmap (from the top-left): an embedded picture decoded once,
        /// or an animated hero's frame from its palette picture in a reused bitmap (<see cref="HeroBitmaps"/>); a frame
        /// that is not a palette PNG decodes as any picture. Null when the picture is missing.
        /// </summary>
        private (Bitmap Bitmap, int Width, int Height)? Drawable(string name)
        {
            if (IsHeroFrame(name))
            {
                PalettePicture? frame = HeroFrames.Get(name);
                if (frame != null)
                {
                    return (HeroDraws.Get(name, frame), frame.Width, frame.Height);
                }

                if (!HeroFrames.Has(name))
                {
                    return null;
                }
            }

            Bitmap? bitmap = LoadSprite(name);
            return bitmap == null ? null : (bitmap, bitmap.Width, bitmap.Height);
        }

        /// <summary>A picture the APK carries (a character or an owner picture, <see cref="PlaytestFiles"/>), decoded once; null (logged once) when it is missing.</summary>
        private Bitmap? LoadSprite(string name)
        {
            _keepingSprites?.Add(name);
            PictureCache<Bitmap> cache = IsHeroFrame(name) || IsMotionFrame(name) ? HeroSprites : Sprites;
            if (cache.TryGet(name, 0, 0, out Bitmap cached)) return cached;
            if (!SpriteExists(name) || s_pictureWork.Failed("sprite/" + name)) return null;
            if (s_pictureWork.TryTake("sprite/" + name, out Bitmap ready))
            {
                cache.Add(name, 0, 0, ready, ready.AllocationByteCount);
                return ready;
            }
            Missing("sprite/" + name);
            s_pictureWork.Request("sprite/" + name, 0, () =>
            {
                Bitmap bitmap = DecodeSprite(name) ?? throw new InvalidOperationException("Could not decode " + name);
                bitmap.PrepareToDraw();
                return bitmap;
            }, urgent: !_recording);
            return null;
        }

        /// <summary>
        /// Twig's slingshot frames (<c>decor/twig-sling.NN</c>, 74 of them at about 1.3 MiB decoded): kept with the hero frames,
        /// so a shot never pushes the page's pictures out of <see cref="Sprites"/>.
        /// </summary>
        private static bool IsMotionFrame(string name) => name.StartsWith("decor/twig-sling.", StringComparison.Ordinal);

        private static Bitmap? DecodeSprite(string name)
        {
            Bitmap? bitmap = null;
            {
                string? grey = GreySource(name);
                if (grey != null)
                {
                    // A grey copy (a stuck slot's tile icon), made once from its picture.
                    using Bitmap? source = DecodeSprite(grey);
                    bitmap = source != null ? Greyed(source) : null;
                }
                else if (name.StartsWith("gameplay/pod-", StringComparison.Ordinal))
                {
                    using Bitmap? atlas = DecodeSprite("gameplay/atlas");
                    var cell = GameplaySkin.PodCell(name.Substring(13));
                    if (atlas != null && cell.HasValue)
                    {
                        int w = atlas.Width / 4, h = atlas.Height / 3;
                        var crop = GameplaySkin.PodCrop(name.Substring(13), w, h);
                        bitmap = Bitmap.CreateBitmap(atlas, cell.Value.Column * w + crop.Left, cell.Value.Row * h + crop.Top, crop.Width, crop.Height);
                    }
                }
                else
                {
                    using System.IO.Stream? stream = PlaytestFiles.Open(SpriteResource(name));
                    bitmap = stream != null ? BitmapFactory.DecodeStream(stream) : null;
                    if(bitmap!=null&&(name==NavigationSkin.CreamBar||name==NavigationSkin.CreamSelected))
                    {
                        var c=NavigationSkin.CreamCrop(name,bitmap.Width,bitmap.Height);
                        Bitmap? cropped=Bitmap.CreateBitmap(bitmap,c.Left,c.Top,c.Width,c.Height);
                        if(!ReferenceEquals(cropped,bitmap))bitmap.Dispose();bitmap=cropped;
                    }
                    if(bitmap!=null&&(name.StartsWith("navigation/button-",StringComparison.Ordinal)||name=="navigation/plus-v2"))
                    {
                        var c=name=="navigation/plus-v2" ? NavigationSkin.PlusCrop(bitmap.Width,bitmap.Height) : NavigationSkin.ButtonCrop(name,bitmap.Width,bitmap.Height);
                        Bitmap? cropped=Bitmap.CreateBitmap(bitmap,c.Left,c.Top,c.Width,c.Height);
                        if(!ReferenceEquals(cropped,bitmap))bitmap.Dispose();bitmap=cropped;
                    }
                    if(bitmap!=null&&PopupDesign.SettingsIcon(name))
                    { var c=PopupDesign.SettingsCrop(name,bitmap.Width,bitmap.Height);var cropped=Bitmap.CreateBitmap(bitmap,c.Left,c.Top,c.Width,c.Height);if(!ReferenceEquals(cropped,bitmap))bitmap.Dispose();bitmap=cropped; }
                    if(bitmap!=null&&name==PopupDesign.Header)
                    { var c=PopupDesign.HeaderCrop(bitmap.Width,bitmap.Height);var cropped=Bitmap.CreateBitmap(bitmap,c.Left,c.Top,c.Width,c.Height);if(!ReferenceEquals(cropped,bitmap))bitmap.Dispose();bitmap=cropped; }
                    if(bitmap!=null&&name==PopupDesign.Frame)
                    {
                        var c=PopupDesign.Crop(bitmap.Width,bitmap.Height);var cropped=Bitmap.CreateBitmap(bitmap,c.Left,c.Top,c.Width,c.Height);
                        if(!ReferenceEquals(cropped,bitmap))bitmap.Dispose();bitmap=cropped;
                    }
                    if(bitmap!=null&&GameNavigationDesign.Owns(name))
                    {
                        var c=GameNavigationDesign.Crop(name,bitmap.Width,bitmap.Height);Bitmap cropped=Bitmap.CreateBitmap(bitmap,c.Left,c.Top,c.Width,c.Height);if(!ReferenceEquals(cropped,bitmap))bitmap.Dispose();bitmap=cropped;
                    }
                    if(bitmap!=null&&name.StartsWith("navigation/icon-",StringComparison.Ordinal))
                    {
                        var c=NavigationSkin.IconCrop(name,bitmap.Width,bitmap.Height);
                        Bitmap? cropped=Bitmap.CreateBitmap(bitmap,c.Left,c.Top,c.Width,c.Height);
                        if(!ReferenceEquals(cropped,bitmap))bitmap.Dispose(); bitmap=cropped;
                    }
                    if(bitmap!=null&&name.StartsWith("shop/",StringComparison.Ordinal)&&name!="shop/background")
                    {
                        if(MetaScreenArt.Is(name))
                        {
                            var c=MetaScreenArt.Crop(name,bitmap.Width,bitmap.Height);
                            Bitmap cropped=Bitmap.CreateBitmap(bitmap,c.Left,c.Top,c.Width,c.Height);
                            if(!ReferenceEquals(cropped,bitmap))bitmap.Dispose();bitmap=cropped;
                        }
                        if(name.StartsWith("shop/profile-frame-",StringComparison.Ordinal))
                        {
                            var c=ProfileGameDesign.FrameCrop(name,bitmap.Width,bitmap.Height);
                            Bitmap cropped=Bitmap.CreateBitmap(bitmap,c.Left,c.Top,c.Width,c.Height);
                            if(!ReferenceEquals(cropped,bitmap))bitmap.Dispose();bitmap=cropped;
                        }
                        if(name==ProfileGameDesign.Gold)
                        {
                            var c=ProfileGameDesign.GoldCrop(bitmap.Width,bitmap.Height);
                            Bitmap cropped=Bitmap.CreateBitmap(bitmap,c.Left,c.Top,c.Width,c.Height);
                            if(!ReferenceEquals(cropped,bitmap))bitmap.Dispose();bitmap=cropped;
                        }
                        if(name.StartsWith("shop/accessory-",StringComparison.Ordinal))
                        {
                            var c=ShopCatalogDesign.AccessoryCrop(name,bitmap.Width,bitmap.Height);
                            Bitmap? cropped=Bitmap.CreateBitmap(bitmap,c.Left,c.Top,c.Width,c.Height);
                            if(!ReferenceEquals(cropped,bitmap))bitmap.Dispose();bitmap=cropped;
                        }
                        if(name.StartsWith("shop/catalog-",StringComparison.Ordinal))
                        {
                            var c=ShopCatalogDesign.FrameCrop(name,bitmap.Width,bitmap.Height);
                            Bitmap? cropped=Bitmap.CreateBitmap(bitmap,c.Left,c.Top,c.Width,c.Height);
                            if(!ReferenceEquals(cropped,bitmap))bitmap.Dispose();bitmap=cropped;
                        }
                        if(ShopBodyDesign.IsPrice(name))
                        {
                            var c=ShopBodyDesign.PriceCrop(bitmap.Width,bitmap.Height);
                            Bitmap? cropped=Bitmap.CreateBitmap(bitmap,c.Left,c.Top,c.Width,c.Height);
                            if(!ReferenceEquals(cropped,bitmap))bitmap.Dispose();
                            bitmap=cropped;
                        }
                        var booster=ShopBodyDesign.BoosterCell(name.Substring(5));
                        if(bitmap!=null&&booster.HasValue)
                        {
                            int w=bitmap.Width/2,h=bitmap.Height/2;
                            var crop=ShopBodyDesign.BoosterCrop(name.Substring(5),w,h);
                            Bitmap? cropped=Bitmap.CreateBitmap(bitmap,booster.Value.Column*w+crop.Left,booster.Value.Row*h+crop.Top,crop.Width,crop.Height);
                            if(!ReferenceEquals(cropped,bitmap))bitmap.Dispose();
                            bitmap=cropped;
                        }
                        var cell=ShopBodyDesign.AtlasCell(name.Substring(5));
                        if(bitmap!=null&&cell.HasValue)
                        {
                            int w=bitmap.Width/3,h=bitmap.Height/2;
                            var crop=ShopBodyDesign.AtlasCrop(name.Substring(5),w,h);
                            Bitmap? cropped=Bitmap.CreateBitmap(bitmap,cell.Value.Column*w+crop.Left,cell.Value.Row*h+crop.Top,crop.Width,crop.Height);
                            if(!ReferenceEquals(cropped,bitmap))bitmap.Dispose();
                            bitmap=cropped;
                        }
                    }
                    if (bitmap == null)
                    {
                        Android.Util.Log.Warn("Bloomlings", SpriteResource(name) + " is not in the APK; drawing the stand-in");
                    }
                    else if (name.StartsWith(IconPrefix, StringComparison.Ordinal) || name.StartsWith(AvatarPrefix, StringComparison.Ordinal) || name.StartsWith(SlingshotPrefix, StringComparison.Ordinal)
                        || name == SprigGardenScreen.DigSheet || name == SprigGardenScreen.Gems || name == SprigGardenScreen.PassageSheet || name == BloomNectarScreen.PassageSheet || name == BloomNectarScreen.PassageSign || name == SprigGardenScreen.ShovelPicture || name == SprigGardenScreen.Tile
                        || name == DropletDropScreen.PassageSheet || name == DropletDropScreen.PassageLeaf || name.StartsWith("shop/boost-", StringComparison.Ordinal)
                        || name.StartsWith(DecorPrefix + OwnerPictures.SlingshotPassagePrefix, StringComparison.Ordinal) || name == SlingshotPhysicsScreen.PassageChest || ChestOpeningView.Shrinks(name)
                        || name == BubbleIdles.Sheet || MemoryLane.Shrinks(name) || EggTrailEvent.Shrinks(name))
                    {
                        // The owner's icons are drawn far below their size (a 512 px icon on a 60 px tile), and so are
                        // the avatars in the edit card's grid, the jar's labels and lids on Slingshot+'s volumes and
                        // Sprig's Garden's trowel, clods and crumbs, turning as they fly (its passage's edges never: they are drawn a little larger than they are), what floats in Bloom's Nectar's passage, Droplet Drop's beads and big leaf, the pieces of Slingshot+'s target and the chest on it, the parts of Home's bubbles in their idle acts, an event's final picture flying into the avatar, its little photos and its stamp, Egg Trail's eggs, balloon and logo, the boosters' icons on the bars and in
                        // flight, and the last chests, small on their bars, with the coins and the little things flying out of them: mipmaps keep them smooth. (Never the level's walkers: CharacterArt.WalkerSize2D.)
                        bitmap.HasMipMap = true;
                    }
                }


            }

            return bitmap;
        }

        /// <summary>A grey copy of a picture (<see cref="OwnerPictures.GreyPixels"/>), with mipmaps as its picture.</summary>
        private static Bitmap Greyed(Bitmap source)
        {
            int w = source.Width;
            int h = source.Height;
            var colors = new int[w * h];

            // GetPixels gives straight-alpha ARGB colors; CreateBitmap takes them the same way.
            source.GetPixels(colors, 0, w, 0, 0, w, h);
            var rgba = new byte[colors.Length * 4];
            for (int i = 0; i < colors.Length; i++)
            {
                int c = colors[i];
                rgba[(i * 4) + 0] = (byte)(c >> 16);
                rgba[(i * 4) + 1] = (byte)(c >> 8);
                rgba[(i * 4) + 2] = (byte)c;
                rgba[(i * 4) + 3] = (byte)(c >> 24);
            }

            OwnerPictures.GreyPixels(rgba);
            for (int i = 0; i < colors.Length; i++)
            {
                colors[i] = (rgba[(i * 4) + 3] << 24) | (rgba[i * 4] << 16) | (rgba[(i * 4) + 1] << 8) | rgba[(i * 4) + 2];
            }

            Bitmap grey = Bitmap.CreateBitmap(colors, w, h, Bitmap.Config.Argb8888!)!;
            grey.HasMipMap = source.HasMipMap;
            return grey;
        }

        public override void PushClip(Box box)
        {
            _canvas.Save();
            _canvas.ClipRect(R(box));
        }

        public override void PushClipRound(Box box, float radius)
        {
            _canvas.Save();
            using var path = new Android.Graphics.Path();
            path.AddRoundRect(R(box), radius, radius, Android.Graphics.Path.Direction.Cw!);
            _canvas.ClipPath(path);
        }

        public override void PushClipOutsideCircle(float cx, float cy, float radius)
        {
            _canvas.Save();
            using var path = new Android.Graphics.Path();
            path.AddCircle(cx, cy, radius, Android.Graphics.Path.Direction.Cw!);
            _canvas.ClipOutPath(path);
        }

        public override void PopClip() => _canvas.Restore();
    }
}
