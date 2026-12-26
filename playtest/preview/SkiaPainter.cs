using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// <see cref="IPainter"/> over SkiaSharp, for PNG previews of the playtest's designed screens (spec 002 research R3).
    /// It also records every shape, asset slot and text drawn, and every touch target, so the preview can check them
    /// (contracts/painter.md, "Recording"). The kit's material pictures (spec 005 <c>UiRaster</c>) are cached as
    /// straight-alpha images, in a cache bounded by bytes as on the device (<see cref="PictureCache{T}"/>). The animated
    /// heroes' frames (spec 005 FR-028) take the device's path: decoded on first use into palette pictures in a cache
    /// bounded by bytes (<see cref="HeroFrameStore"/>), then expanded to premultiplied RGBA for the frames drawn.
    /// </summary>
    public sealed class SkiaPainter : PainterBase, IDisposable, IPictureWarmer, ICachedIllustration, IPurchaseSizePreview, IRetainedDrawings
    {
        public float PurchaseSize { get; set; } = ProfileGameDesign.PurchaseScale;
        private static readonly Dictionary<(MaskKind Kind, string Key, int Size), SKImage> Masks = new Dictionary<(MaskKind, string, int), SKImage>();
        private static readonly Dictionary<string, SKImage> Backdrops = new Dictionary<string, SKImage>(StringComparer.Ordinal);
        private static readonly PictureCache<SKImage> Pictures = new PictureCache<SKImage>(PictureCacheBytes, image => image.Dispose());
        private static readonly PictureCache<SKImage> Illustrations = new PictureCache<SKImage>(16L * 1024 * 1024, image => image.Dispose());
        private SKCanvas? _illustrationCanvas;
        private static readonly Dictionary<string, SKImage?> Sprites = new Dictionary<string, SKImage?>(StringComparer.Ordinal);
        private static readonly Dictionary<string, (byte[], int, int)?> Alphas = new Dictionary<string, (byte[], int, int)?>(StringComparer.Ordinal);
        private static readonly HeroFrameStore HeroFrames = new HeroFrameStore(HeroFrameCacheBytes);
        private static readonly PictureCache<SKImage> HeroImages = new PictureCache<SKImage>(HeroDrawCacheBytes, image => image.Dispose());

        /// <summary>The hero frames that are not palette PNGs (Home's team, lossy WebP), held apart and bounded as on the phone.</summary>
        private static readonly PictureCache<SKImage> HeroColor = new PictureCache<SKImage>(HeroFrameCacheBytes, image => image.Dispose());
        // Declared before the faces: static initializers run in order, and LoadFont reads it.
        private static readonly Dictionary<bool, SKTypeface?> Fonts = new Dictionary<bool, SKTypeface?>();
        private static readonly SKTypeface Bold = LoadFont(true) ?? SKTypeface.FromFamilyName("DejaVu Sans", SKFontStyle.Bold) ?? SKTypeface.Default;
        private static readonly SKTypeface Regular = LoadFont(false) ?? SKTypeface.FromFamilyName("DejaVu Sans", SKFontStyle.Normal) ?? SKTypeface.Default;
        private static readonly SKTypeface Shop = LoadShopFont() ?? Bold;

        private static SKTypeface? LoadShopFont()
        {
            using System.IO.Stream? stream = typeof(SkiaPainter).Assembly.GetManifestResourceStream("fonts/LilitaOne-Regular.ttf");
            return stream == null ? null : SKTypeface.FromStream(stream);
        }

        private readonly SKSurface? _surface;
        private readonly SKCanvas? _noDraw;
        private SKPictureRecorder? _recorder;
        private SKCanvas? _recording;
        private readonly SKPaint _paint = new SKPaint { IsAntialias = true };
        private readonly SKPath _polygon = new SKPath();
        private readonly int _width;
        private readonly int _height;

        public SkiaPainter(int width, int height, Insets insets)
            : this(width, height, insets, draw: true)
        {
        }

        /// <summary>
        /// A painter that draws into a surface of the given size, or with <paramref name="draw"/> false only does what a
        /// device's UI thread does (the frame-time harness): it runs the screens, makes and caches the pictures and records
        /// the draws on a canvas that draws nothing (a phone's GPU draws them), so a frame's time is the C# side's.
        /// </summary>
        public SkiaPainter(int width, int height, Insets insets, bool draw)
        {
            _width = width;
            _height = height;
            Insets = insets;
            if (draw)
            {
                _surface = SKSurface.Create(new SKImageInfo(width, height));
            }
            else
            {
                _noDraw = new SKNoDrawCanvas(width, height);
            }
        }

        /// <summary>Whether the bundled Nunito files were loaded (else the DejaVu fallback draws).</summary>
        public static bool BundledFonts => LoadFont(true) != null && LoadFont(false) != null;

        public override float Width => _width;

        public override float Height => _height;

        /// <summary>
        /// Where a frame draws: the warmer's sink, the harness's canvas that draws nothing, or this frame's recording. Every
        /// frame is recorded (cheap: the draw calls are kept, no pixel is touched), and only the last one is drawn onto the
        /// surface, when the frame is asked for (<see cref="Png"/>, <see cref="Snapshot"/>): a fixture plays many frames to
        /// reach its moment (a level solved to its win runs thousands), and rasterizing each at full size was most of the
        /// design board's render time. The pixels of the frame asked for are the same.
        /// </summary>
        public SKCanvas Canvas => _sink ?? _illustrationCanvas ?? _noDraw ?? _recording ?? _surface!.Canvas;

        /// <summary>Every slot id drawn or marked (shapes count as their slot).</summary>
        public HashSet<string> Slots { get; } = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>Shape ids drawn that are not in the shape library (a check failure).</summary>
        public HashSet<string> UnknownShapes { get; } = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>Character pictures asked for that are not embedded (a check failure).</summary>
        public HashSet<string> MissingSprites { get; } = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>Sprite names drawn by the screen, for routing regressions (legacy versus modular heroes).</summary>
        public HashSet<string> DrawnSprites { get; } = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>The cells of sheets drawn (<see cref="SpritePart"/>), each with its sheet's name.</summary>
        public HashSet<(string Sheet, Box Cell)> DrawnCells { get; } = new HashSet<(string Sheet, Box Cell)>();

        /// <summary>When set, every picture asked for (a made one's key and size, an owner's name, a mask's id and size) is noted in it: what a phone's frame would wait for.</summary>
        public HashSet<string>? Asked { get; set; }

        /// <summary>When set, what is asked for only as idle work (<see cref="Warm"/>) is noted in it instead: no frame waits for that.</summary>
        public HashSet<string>? Idle { get; set; }

        private HashSet<string>? Asking => _sink != null && Idle != null ? Idle : Asked;

        /// <summary>Every touch target of the frame, in screen pixels.</summary>
        public List<Box> Targets { get; } = new List<Box>();

        /// <summary>Every text drawn: its screen box and its text.</summary>
        public List<(Box Box, string Text)> Texts { get; } = new List<(Box, string)>();

        /// <summary>What a cached mask was made from.</summary>
        private enum MaskKind
        {
            Shape,
            Composite,
            Skin,
        }

        public override void BeginFrame()
        {
            Illustrations.NextFrame();
            lock (Pictures)
            {
                Pictures.NextFrame();
            }

            lock (HeroFrames)
            {
                HeroFrames.NextFrame();
                HeroImages.NextFrame();
                HeroColor.NextFrame();
            }

            base.BeginFrame();
            Targets.Clear();
            Texts.Clear();
            if (_surface != null)
            {
                // The last frame's recording is dropped undrawn: only the frame asked for is drawn (Flush).
                _recorder?.Dispose();
                _recorder = new SKPictureRecorder();
                _recording = _recorder.BeginRecording(new SKRect(0f, 0f, _width, _height));
            }

            Canvas.Clear(SKColors.White);
        }

        public byte[] Png()
        {
            Flush();
            using SKImage image = _surface!.Snapshot();
            using SKData data = image.Encode(SKEncodedImageFormat.Png, 100);
            return data.ToArray();
        }

        public SKImage Snapshot()
        {
            Flush();
            return _surface!.Snapshot();
        }

        /// <summary>Draws the last frame's recording onto the surface (once; the frames before it are never drawn).</summary>
        private void Flush()
        {
            if (_recorder == null)
            {
                return;
            }

            using (SKPicture picture = _recorder.EndRecording())
            {
                SKCanvas canvas = _surface!.Canvas;
                canvas.Clear(SKColors.White);
                canvas.DrawPicture(picture);
                canvas.Flush();
            }

            _recorder.Dispose();
            _recorder = null;
            _recording = null;
        }

        public void Dispose()
        {
            _paint.Dispose();
            _polygon.Dispose();
            _recorder?.Dispose();
            _surface?.Dispose();
            _noDraw?.Dispose();
        }

        public override void Mark(string slotId) => Slots.Add(slotId);

        protected override void OnHit(Box screenBox) => Targets.Add(screenBox);

        protected override void ApplyTransform(float dx, float dy, float sx, float sy, float cx, float cy)
        {
            Canvas.Save();
            Canvas.Translate(dx, dy);
            Canvas.Scale(sx, sy, cx, cy);
        }

        /// <summary>A bundled Nunito face from the embedded resources (contracts/fonts.md), or null.</summary>
        private static SKTypeface? LoadFont(bool bold)
        {
            lock (Fonts)
            {
                if (!Fonts.TryGetValue(bold, out SKTypeface? face))
                {
                    using System.IO.Stream? stream = typeof(SkiaPainter).Assembly.GetManifestResourceStream(FontResource(bold));
                    face = stream != null ? SKTypeface.FromStream(stream) : null;
                    if (face == null)
                    {
                        Console.Error.WriteLine("preview: " + FontResource(bold) + " not found, using DejaVu Sans");
                    }

                    Fonts[bold] = face;
                }

                return face;
            }
        }

        protected override void RestoreTransform() => Canvas.Restore();

        protected override void ApplyRotation(float degrees, float cx, float cy)
        {
            Canvas.Save();
            Canvas.RotateDegrees(degrees, cx, cy);
        }

        private SKPaint Fill(Rgba color)
        {
            // Every draw sets up its paint once (the APK's AndroidPainter too: a handful of JNI calls each).
            PaintStats.Drew();
            _paint.Reset();
            _paint.IsAntialias = true;
            _paint.Style = SKPaintStyle.Fill;
            _paint.Color = Sk(Faded(color, Alpha));
            return _paint;
        }

        private static SKColor Sk(Rgba c) => new SKColor(c.R, c.G, c.B, c.A);

        private static SKRect Rect(Box b) => new SKRect(b.Left, b.Top, b.Right, b.Bottom);

        public override void FillRect(Box box, Rgba color) => Canvas.DrawRect(Rect(box), Fill(color));

        public override void FillRound(Box box, float radius, Rgba color) =>
            Canvas.DrawRoundRect(Rect(box), Math.Min(radius, box.Height / 2f), Math.Min(radius, box.Height / 2f), Fill(color));

        public override void FillRoundGradient(Box box, float radius, Rgba top, Rgba bottom)
        {
            SKPaint paint = Fill(top);
            using SKShader shader = SKShader.CreateLinearGradient(new SKPoint(0, box.Top), new SKPoint(0, box.Bottom), new[] { Sk(Faded(top, Alpha)), Sk(Faded(bottom, Alpha)) }, new[] { 0f, 1f }, SKShaderTileMode.Clamp);
            paint.Shader = shader;
            Canvas.DrawRoundRect(Rect(box), Math.Min(radius, box.Height / 2f), Math.Min(radius, box.Height / 2f), paint);
            paint.Shader = null;
        }

        public override void StrokeRound(Box box, float radius, float width, Rgba color, float dashOn = 0f, float dashOff = 0f)
        {
            SKPaint paint = Fill(color);
            paint.Style = SKPaintStyle.Stroke;
            paint.StrokeWidth = width;
            using SKPathEffect? dash = dashOn > 0f ? SKPathEffect.CreateDash(new[] { dashOn, dashOff }, 0f) : null;
            paint.PathEffect = dash;
            Canvas.DrawRoundRect(Rect(box), Math.Min(radius, box.Height / 2f), Math.Min(radius, box.Height / 2f), paint);
            paint.PathEffect = null;
        }

        public override void FillCircle(float cx, float cy, float r, Rgba color) => Canvas.DrawCircle(cx, cy, r, Fill(color));

        public override void StrokeCircle(float cx, float cy, float r, float width, Rgba color)
        {
            SKPaint paint = Fill(color);
            paint.Style = SKPaintStyle.Stroke;
            paint.StrokeWidth = width;
            Canvas.DrawCircle(cx, cy, r, paint);
        }

        public override void Line(float x0, float y0, float x1, float y1, float width, Rgba color)
        {
            SKPaint paint = Fill(color);
            paint.Style = SKPaintStyle.Stroke;
            paint.StrokeWidth = width;
            paint.StrokeCap = SKStrokeCap.Round;
            Canvas.DrawLine(x0, y0, x1, y1, paint);
        }

        public override void FillPolygon(float[] points, int first, int count, Rgba color)
        {
            if (count < 3)
            {
                return;
            }

            Polygon(points, first, count, close: true);
            Canvas.DrawPath(_polygon, Fill(color));
        }

        public override void StrokePolygon(float[] points, int first, int count, float width, Rgba color, bool closed = true)
        {
            if (count < 2)
            {
                return;
            }

            Polygon(points, first, count, closed);
            SKPaint paint = Fill(color);
            paint.Style = SKPaintStyle.Stroke;
            paint.StrokeWidth = width;
            paint.StrokeJoin = SKStrokeJoin.Round;
            paint.StrokeCap = SKStrokeCap.Round;
            Canvas.DrawPath(_polygon, paint);
        }

        // The mesh arrays by vertex count (SKVertices takes whole arrays): a frame's meshes build nothing new.
        private readonly Dictionary<int, (SKPoint[] Positions, SKPoint[] Texels)> _meshArrays = new Dictionary<int, (SKPoint[], SKPoint[])>();

        public override void Triangles(MeshTexture texture, float[] positions, float[] uvs, int first, int count, float alpha)
        {
            count -= count % 3;
            if (count < 3 || _sink != null)
            {
                return;
            }

            SKImage? image = MeshImage(texture);
            if (image == null)
            {
                return;
            }

            if (!_meshArrays.TryGetValue(count, out (SKPoint[] Positions, SKPoint[] Texels) arrays))
            {
                arrays = (new SKPoint[count], new SKPoint[count]);
                _meshArrays[count] = arrays;
            }

            float w = image.Width, h = image.Height;
            for (int i = 0; i < count; i++)
            {
                int at = (first + i) * 2;
                arrays.Positions[i] = new SKPoint(positions[at], positions[at + 1]);
                arrays.Texels[i] = new SKPoint(uvs[at] * w, uvs[at + 1] * h);
            }

            using SKVertices vertices = SKVertices.CreateCopy(SKVertexMode.Triangles, arrays.Positions, arrays.Texels, null);
            using SKShader shader = image.ToShader(SKShaderTileMode.Clamp, SKShaderTileMode.Clamp, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.None));
            SKPaint paint = Fill(Rgba.White.WithAlpha(Math.Max(0f, Math.Min(1f, alpha))));
            paint.Shader = shader;
            Canvas.DrawVertices(vertices, SKBlendMode.Modulate, paint);
            paint.Shader = null;
        }

        // The indexed meshes' arrays by their lengths (ArrayLength; SKVertices copies whole arrays, so what is past a mesh repeats
        // its last corner): a frame's meshes build nothing new.
        private readonly Dictionary<int, SKPoint[]> _indexedPositions = new Dictionary<int, SKPoint[]>();
        private readonly Dictionary<int, SKPoint[]> _indexedTexels = new Dictionary<int, SKPoint[]>();
        private readonly Dictionary<int, SKColor[]> _indexedColors = new Dictionary<int, SKColor[]>();
        private readonly Dictionary<int, ushort[]> _indexedIndices = new Dictionary<int, ushort[]>();

        /// <summary>
        /// Draws indexed triangles with <c>DrawVertices</c> (an image shader of the picture, clamped or repeating; with
        /// <paramref name="vertexAlpha"/> white vertex colours of each vertex's alpha, combined with the picture by
        /// <see cref="SKBlendMode.Modulate"/>, so a feathered skirt fades).
        /// </summary>
        public override void Triangles(MeshTexture texture, float[] positions, float[] uvs, ushort[] indices, int firstVertex, int vertexCount, int firstIndex, int indexCount, float alpha, byte[]? vertexAlpha = null, uint[]? vertexTints = null)
        {
            indexCount -= indexCount % 3;
            if (indexCount < 3 || vertexCount < 3)
            {
                return;
            }

            if (_sink != null)
            {
                // A draw made for its pictures (Warm, as the APK's painter): note a made picture that is not made yet.
                RecordMade(texture);
                return;
            }

            SKImage? image = MeshImage(texture);
            if (image == null)
            {
                return;
            }

            SKPoint[] points = Room(_indexedPositions, vertexCount), texels = Room(_indexedTexels, vertexCount);
            SKColor[]? colors = vertexAlpha != null || vertexTints != null ? Room(_indexedColors, vertexCount) : null;
            ushort[] order = Room(_indexedIndices, indexCount);
            float w = image.Width, h = image.Height;
            for (int i = 0; i < vertexCount; i++)
            {
                int at = (firstVertex + i) * 2;
                points[i] = new SKPoint(positions[at], positions[at + 1]);
                texels[i] = new SKPoint(uvs[at] * w, uvs[at + 1] * h);
                if (colors != null)
                {
                    colors[i] = vertexTints != null ? new SKColor(vertexTints[firstVertex + i]) : new SKColor(255, 255, 255, vertexAlpha![firstVertex + i]);
                }
            }

            Array.Fill(points, points[vertexCount - 1], vertexCount, points.Length - vertexCount);
            Array.Copy(indices, firstIndex, order, 0, indexCount);
            Array.Fill(order, order[indexCount - 1], indexCount, order.Length - indexCount);
            using SKVertices vertices = SKVertices.CreateCopy(SKVertexMode.Triangles, points, texels, colors, order);
            // Bilinear without mipmaps, as a device's BitmapShader samples with the paint's filter flag (API 29–32): the preview
            // shows a small mesh as a phone does, never smoother.
            SKShaderTileMode mode = texture.Repeat ? SKShaderTileMode.Repeat : SKShaderTileMode.Clamp;
            using SKShader shader = image.ToShader(mode, mode, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.None));
            SKPaint paint = Fill(Rgba.White.WithAlpha(Math.Max(0f, Math.Min(1f, alpha))));
            paint.Shader = shader;
            Canvas.DrawVertices(vertices, SKBlendMode.Modulate, paint);
            paint.Shader = null;
        }

        // The drawings kept (IRetainedDrawings): their recordings, and the slots they mark.
        private readonly System.Runtime.CompilerServices.ConditionalWeakTable<object, Kept> _kept = new System.Runtime.CompilerServices.ConditionalWeakTable<object, Kept>();

        private sealed class Kept
        {
            public long Version = long.MinValue;
            public float Alpha;
            public SKPicture? Picture;
            public HashSet<string> Slots = new HashSet<string>(StringComparer.Ordinal);
            public HashSet<string> Sprites = new HashSet<string>(StringComparer.Ordinal);
        }

        public void Retained(object owner, long version, Action draw)
        {
            if (_sink != null || _recording == null)
            {
                draw();
                return;
            }

            Kept kept = _kept.GetOrCreateValue(owner);
            if (kept.Version != version || kept.Alpha != Alpha)
            {
                // The first frame of a version is only drawn: a moving scene keeps nothing.
                kept.Version = version;
                kept.Alpha = Alpha;
                kept.Picture?.Dispose();
                kept.Picture = null;
                draw();
                return;
            }

            if (kept.Picture == null)
            {
                SKCanvas canvas = _recording;
                HashSet<string> slots = new HashSet<string>(Slots, StringComparer.Ordinal), sprites = new HashSet<string>(DrawnSprites, StringComparer.Ordinal);
                Slots.Clear();
                DrawnSprites.Clear();
                using var recorder = new SKPictureRecorder();
                try
                {
                    _recording = recorder.BeginRecording(new SKRect(0f, 0f, _width, _height));
                    draw();
                }
                finally
                {
                    _recording = canvas;
                    kept.Picture = recorder.EndRecording();
                    kept.Slots = new HashSet<string>(Slots, StringComparer.Ordinal);
                    kept.Sprites = new HashSet<string>(DrawnSprites, StringComparer.Ordinal);
                    Slots.UnionWith(slots);
                    DrawnSprites.UnionWith(sprites);
                }
            }

            Slots.UnionWith(kept.Slots);
            DrawnSprites.UnionWith(kept.Sprites);
            PaintStats.Drew();
            _recording.DrawPicture(kept.Picture);
        }

        private void RecordMade(MeshTexture texture)
        {
            Asking?.Add(texture.Key ?? "sprite/" + texture.SpriteName);
            if (texture.Key == null || texture.Render == null || texture.Width <= 0 || texture.Height <= 0)
            {
                return;
            }

            lock (Pictures)
            {
                if (!Pictures.TryGet(texture.Key, texture.Width, texture.Height, out _) && !Warmed.ContainsKey(UiRaster.CacheKey(texture.Key, texture.Width, texture.Height)))
                {
                    _recorded.Add((texture.Key, texture.Width, texture.Height, texture.Render));
                }
            }
        }

        private static T[] Room<T>(Dictionary<int, T[]> arrays, int count)
        {
            int length = ArrayLength(count);
            if (!arrays.TryGetValue(length, out T[]? array))
            {
                if (arrays.Count >= 64)
                {
                    arrays.Clear();
                }

                array = new T[length];
                arrays[length] = array;
            }

            return array;
        }

        /// <summary>A mesh's picture: the owner's (decoded once) or a made one (made once at its size, kept with the pictures).</summary>
        private SKImage? MeshImage(MeshTexture texture)
        {
            Asking?.Add(texture.Key ?? "sprite/" + texture.SpriteName);
            if (texture.SpriteName != null)
            {
                DrawnSprites.Add(texture.SpriteName);
                SKImage? sprite = LoadSprite(texture.SpriteName);
                if (sprite == null)
                {
                    MissingSprites.Add(texture.SpriteName);
                }

                return sprite;
            }

            if (texture.Key == null || texture.Render == null || texture.Width <= 0 || texture.Height <= 0)
            {
                return null;
            }

            int w = texture.Width, h = texture.Height;
            lock (Pictures)
            {
                if (!Pictures.TryGet(texture.Key, w, h, out SKImage image) && !Warmed.IsEmpty && Warmed.TryRemove(UiRaster.CacheKey(texture.Key, w, h), out SKImage? warm))
                {
                    image = warm;
                    Pictures.Add(texture.Key, w, h, image, w * h * 4);
                }
                else if (image == null)
                {
                    long start = System.Diagnostics.Stopwatch.GetTimestamp();
                    byte[] rgba = texture.Render(w, h);
                    if (rgba.Length != w * h * 4)
                    {
                        throw new ArgumentException("Picture " + UiRaster.CacheKey(texture.Key, w, h) + " rendered " + rgba.Length + " bytes, expected " + (w * h * 4) + ".");
                    }

                    image = StraightImage(rgba, w, h);
                    Pictures.Add(texture.Key, w, h, image, w * h * 4);
                    PaintStats.Rastered(texture.Key, w, h, start);
                }

                return image;
            }
        }

        /// <summary>The reused path through the points (the recording keeps its own copy of each path drawn).</summary>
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

        public override void Shape(string id, Box box, Rgba color)
        {
            if (!ShapeLibrary.Has(id))
            {
                UnknownShapes.Add(id);
            }

            Slots.Add(id);
            DrawMask(MaskKind.Shape, id, null, box, color);
        }

        public override void ShapeOf(string key, Func<float, float, float> sdf, Box box, Rgba color) => DrawMask(MaskKind.Composite, key, sdf, box, color);

        private void DrawMask(MaskKind kind, string key, Func<float, float, float>? sdf, Box box, Rgba color)
        {
            int size = ShapeRaster.Quantize(Math.Max(box.Width, box.Height));
            Asking?.Add("mask/" + key + "/" + size);
            if (!Masks.TryGetValue((kind, key, size), out SKImage? image))
            {
                Func<float, float, float> shape = kind switch
                {
                    MaskKind.Shape => ShapeLibrary.Get(key),
                    MaskKind.Skin => ShapeLibrary.SkinPattern(key),
                    _ => sdf!,
                };
                long start = System.Diagnostics.Stopwatch.GetTimestamp();
                byte[] mask = ShapeRaster.Mask(shape, size, topDown: true);
                PaintStats.Masked(start);
                var info = new SKImageInfo(size, size, SKColorType.Alpha8, SKAlphaType.Premul);
                using var bitmap = new SKBitmap(info);
                System.Runtime.InteropServices.Marshal.Copy(mask, 0, bitmap.GetPixels(), mask.Length);
                image = SKImage.FromBitmap(bitmap);
                Masks[(kind, key, size)] = image;
            }

            SKPaint paint = Fill(color);
            Canvas.DrawImage(image, Rect(box), new SKSamplingOptions(SKFilterMode.Linear), paint);
        }

        private SKFont Font(TypeStyle style, float size) => new SKFont(ShopBodyDesign.IsShopFont(style) ? Shop : style.Bold ? Bold : Regular, size) { Subpixel = true, Edging = SKFontEdging.Antialias };

        private float MeasureAt(string text, TypeStyle style, float size)
        {
            using SKFont font = Font(style, size);
            return font.MeasureText(text);
        }

        public override float MeasureText(string text, TypeStyle style, float sizeScale = 1f) =>
            MeasureAt(Cased(text, style), style, style.Size * Scale * sizeScale);

        public override void Text(string text, float cx, float cy, TypeStyle style, Rgba color, float maxWidth = 0f, float sizeScale = 1f, TextLook? look = null) =>
            DrawText(text, cx, cy, style, color, maxWidth, sizeScale, centered: true, look);

        public override void TextLeft(string text, float x, float cy, TypeStyle style, Rgba color, float maxWidth = 0f, float sizeScale = 1f, TextLook? look = null) =>
            DrawText(text, x, cy, style, color, maxWidth, sizeScale, centered: false, look);

        private void DrawText(string text, float x, float cy, TypeStyle style, Rgba color, float maxWidth, float sizeScale, bool centered, TextLook? look)
        {
            if (text.Length == 0)
            {
                return;
            }

            string shown = Cased(text, style);
            Slots.Add(style.Bold ? "font.display" : "font.body");
            float size = FitSize(shown, style, maxWidth, sizeScale, (t, s) => MeasureAt(t, style, s));
            using SKFont font = Font(style, size);
            float width = font.MeasureText(shown);
            float left = centered ? x - (width / 2f) : x;
            SKFontMetrics metrics = font.Metrics;
            float baseline = cy - ((metrics.Ascent + metrics.Descent) / 2f);
            Texts.Add((ToScreen(new Box(left, cy - (size / 2f), left + width, cy + (size / 2f))), shown));
            if (FadesWhole(style, look))
            {
                using var layer = new SKPaint { Color = SKColors.White.WithAlpha((byte)Math.Round(255f * Alpha)) };
                Canvas.SaveLayer(Rect(FadeBox(left, baseline, width, size)), layer);
                PushWhole();
                DrawPasses(shown, left, baseline, font, size, style, color, look, metrics);
                PopAlpha();
                Canvas.Restore();
                return;
            }

            DrawPasses(shown, left, baseline, font, size, style, color, look, metrics);
        }

        /// <summary>A label's passes: its look's, or its outline and its letters.</summary>
        private void DrawPasses(string shown, float left, float baseline, SKFont font, float size, TypeStyle style, Rgba color, TextLook? look, SKFontMetrics metrics)
        {
            if (look != null)
            {
                DrawLook(shown, left, baseline, font, size, look, metrics);
                return;
            }

            if (style.Outline > 0f)
            {
                SKPaint stroke = Fill(DesignTokens.Colors.TextOutline);
                stroke.Style = SKPaintStyle.Stroke;
                stroke.StrokeWidth = style.Outline * Scale * (size / (style.Size * Scale));
                stroke.StrokeJoin = SKStrokeJoin.Round;
                Canvas.DrawText(shown, left, baseline, font, stroke);
            }

            Canvas.DrawText(shown, left, baseline, font, Fill(color));
        }

        /// <summary>A label with volume (contracts/painter-text.md): shadow, extrusion, outline, gradient fill.</summary>
        private void DrawLook(string shown, float left, float baseline, SKFont font, float size, TextLook look, SKFontMetrics metrics)
        {
            PaintStats.Looked();
            float stroke = look.OutlineEm * size * 2f;
            (int count, float step) = Extrusion(look, size);
            if (look.ShadowAlpha > 0f)
            {
                SKPaint shadow = Fill(DesignTokens.Colors.GardenShadow.WithAlpha(look.ShadowAlpha));
                shadow.Style = SKPaintStyle.StrokeAndFill;
                shadow.StrokeWidth = stroke;
                shadow.StrokeJoin = SKStrokeJoin.Round;
                using SKMaskFilter blur = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 0.06f * size);
                shadow.MaskFilter = blur;
                Canvas.DrawText(shown, left, baseline + ((look.ExtrudeEm + 0.05f) * size), font, shadow);
                shadow.MaskFilter = null;
            }

            if (look.Emboss.HasValue)
            {
                Canvas.DrawText(shown, left, baseline + (0.05f * size), font, Fill(look.Emboss.Value));
            }

            if (stroke > 0f)
            {
                SKPaint line = Fill(look.Outline);
                line.Style = SKPaintStyle.StrokeAndFill;
                line.StrokeWidth = stroke;
                line.StrokeJoin = SKStrokeJoin.Round;
                for (int k = count; k >= 0; k--)
                {
                    Canvas.DrawText(shown, left, baseline + (k * step), font, line);
                }
            }

            SKPaint fill = Fill(look.FillTop);
            float top = baseline + metrics.CapHeight * -1f;
            using SKShader shader = SKShader.CreateLinearGradient(new SKPoint(0, top), new SKPoint(0, baseline), new[] { Sk(Faded(look.FillTop, Alpha)), Sk(Faded(look.FillBottom, Alpha)) }, new[] { 0.3f, 1f }, SKShaderTileMode.Clamp);
            fill.Shader = shader;
            Canvas.DrawText(shown, left, baseline, font, fill);
            fill.Shader = null;
        }

        public override void Backdrop(Box box, BackdropColors colors, BackdropScene scene, string cacheKey)
        {
            float step = BackdropRaster.Downscale(scene);
            int w = Math.Max(32, (int)(box.Width / step));
            int h = Math.Max(32, (int)(box.Height / step));
            string key = cacheKey + "@" + w + "x" + h;
            if (!Backdrops.TryGetValue(key, out SKImage? image))
            {
                long start = System.Diagnostics.Stopwatch.GetTimestamp();
                byte[] rgba = BackdropRaster.Render(w, h, colors, scene);
                PaintStats.Backdropped(start);
                var info = new SKImageInfo(w, h, SKColorType.Rgba8888, SKAlphaType.Premul);
                using var bitmap = new SKBitmap(info);
                System.Runtime.InteropServices.Marshal.Copy(rgba, 0, bitmap.GetPixels(), rgba.Length);
                image = SKImage.FromBitmap(bitmap);
                Backdrops[key] = image;
            }

            Canvas.DrawImage(image, Rect(box), new SKSamplingOptions(SKFilterMode.Linear), Fill(Rgba.White));
        }

        public override void Picture(string key, Box box, Func<int, int, byte[]> render)
        {
            if (box.Width <= 0f || box.Height <= 0f)
            {
                return;
            }

            int w = PictureSize(box.Width);
            int h = PictureSize(box.Height);
            Asking?.Add(UiRaster.CacheKey(key, w, h));
            SKImage image;
            lock (Pictures)
            {
                if (_sink != null)
                {
                    // A draw made for its pictures (Warm, as the APK's painter): note what is not made yet.
                    if (!Pictures.TryGet(key, w, h, out _) && !Warmed.ContainsKey(UiRaster.CacheKey(key, w, h)) && (Store == null || !Store.Has(key, w, h)))
                    {
                        _recorded.Add((key, w, h, render));
                    }

                    return;
                }

                if (!Pictures.TryGet(key, w, h, out image))
                {
                    long start = System.Diagnostics.Stopwatch.GetTimestamp();
                    int bytes = w * h * 4;
                    if (!Warmed.IsEmpty && Warmed.TryRemove(UiRaster.CacheKey(key, w, h), out SKImage? warm))
                    {
                        // Made into an image ahead on the warmer's worker: only cached now.
                        image = warm;
                        Pictures.Add(key, w, h, image, bytes);
                        PaintStats.Loaded(start);
                    }
                    else if (Store != null && ReadStored(key, w, h, bytes))
                    {
                        // Made in an earlier run (the harness's second launch, --perf-store).
                        image = StraightImage(s_read, w, h);
                        Pictures.Add(key, w, h, image, bytes);
                        PaintStats.Loaded(start);
                    }
                    else
                    {
                        byte[] rgba = render(w, h);
                        if (rgba.Length != bytes)
                        {
                            throw new ArgumentException("Picture " + UiRaster.CacheKey(key, w, h) + " rendered " + rgba.Length + " bytes, expected " + bytes + ".");
                        }

                        image = StraightImage(rgba, w, h);
                        Pictures.Add(key, w, h, image, bytes);
                        PaintStats.Rastered(key, w, h, start);
                        Store?.Write(key, w, h, rgba, bytes);
                    }
                }
            }

            Canvas.DrawImage(image, Rect(box), new SKSamplingOptions(SKFilterMode.Linear), Fill(Rgba.White));
        }

        public void Illustration(string key, Box bounds, Action draw)
        {
            if (_sink != null) { draw(); return; }
            int w = PictureSize(bounds.Width), h = PictureSize(bounds.Height);
            if (!Illustrations.TryGet(key, w, h, out SKImage image))
            {
                using var surface = SKSurface.Create(new SKImageInfo(w, h));
                SKCanvas? previous = _illustrationCanvas;
                var marks = FrameMarks();
                _illustrationCanvas = surface.Canvas;
                _illustrationCanvas.Scale(w / bounds.Width, h / bounds.Height);
                _illustrationCanvas.Translate(-bounds.Left, -bounds.Top);
                try { draw(); }
                finally { _illustrationCanvas = previous; ForgetSince(marks); }
                image = surface.Snapshot();
                Illustrations.Add(key, w, h, image, w * h * 4L);
            }
            Canvas.DrawImage(image, Rect(bounds), new SKSamplingOptions(SKFilterMode.Linear), Fill(Rgba.White));
        }

        // ---- Warming (IPictureWarmer): the APK painter's, for the frame-time harness's --perf-warm ----

        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, SKImage> Warmed = new System.Collections.Concurrent.ConcurrentDictionary<string, SKImage>(StringComparer.Ordinal);
        private static System.Threading.Tasks.Task s_warmTail = System.Threading.Tasks.Task.CompletedTask;
        private static readonly HashSet<string> WarmQueued = new HashSet<string>(StringComparer.Ordinal);
        private static int s_warmTotal;
        private static int s_warmDone;
        private readonly List<(string Key, int W, int H, Func<int, int, byte[]> Render)> _recorded = new List<(string, int, int, Func<int, int, byte[]>)>();
        private SKCanvas? _sink;

        /// <summary>Whether the painter warms pictures as the APK's does (the harness's <c>--perf-warm</c>); off for the design board's renders.</summary>
        public static bool Warms { get; set; }

        public bool WarmsPictures => Warms;

        public float WarmProgress
        {
            get
            {
                int total = System.Threading.Volatile.Read(ref s_warmTotal);
                return total == 0 ? 1f : Math.Min(1f, System.Threading.Volatile.Read(ref s_warmDone) / (float)total);
            }
        }

        /// <summary>As the APK painter's <c>Warm</c>: records the draw's pictures on a canvas that draws nothing, then makes them on a worker.</summary>
        public void Warm(Action draw)
        {
            if (_sink != null) { draw(); return; }
            var marks = FrameMarks();
            using var sink = new SKNoDrawCanvas(1, 1);
            _recorded.Clear();
            _sink = sink;
            try
            {
                draw();
            }
            finally
            {
                _sink = null;
                ForgetSince(marks);
            }

            var jobs = new List<(string CacheKey, string Key, int W, int H, Func<int, int, byte[]> Render)>();
            foreach ((string key, int w, int h, Func<int, int, byte[]> render) in _recorded)
            {
                string cacheKey = UiRaster.CacheKey(key, w, h);
                if (WarmQueued.Add(cacheKey))
                {
                    jobs.Add((cacheKey, key, w, h, render));
                }
            }

            _recorded.Clear();
            if (jobs.Count == 0)
            {
                return;
            }

            System.Threading.Interlocked.Add(ref s_warmTotal, jobs.Count);
            PictureStore? store = Store;
            s_warmTail = s_warmTail.ContinueWith(_ =>
            {
                foreach ((string cacheKey, string key, int w, int h, Func<int, int, byte[]> render) in jobs)
                {
                    try
                    {
                        byte[] rgba = render(w, h);
                        SKImage image = StraightImage(rgba, w, h);
                        store?.Write(key, w, h, rgba, rgba.Length);
                        Warmed[cacheKey] = image;
                    }
                    finally
                    {
                        System.Threading.Interlocked.Increment(ref s_warmDone);
                    }
                }
            }, System.Threading.Tasks.TaskScheduler.Default);
        }

        /// <summary>
        /// Where the made pictures are kept between runs, as the APK keeps them between launches (<see cref="PictureStore"/>;
        /// the frame-time harness's <c>--perf-store</c>), or null: pictures are only made.
        /// </summary>
        public static PictureStore? Store { get; set; }

        private static byte[] s_read = Array.Empty<byte>();

        private static bool ReadStored(string key, int w, int h, int bytes)
        {
            if (s_read.Length < bytes)
            {
                s_read = new byte[bytes];
            }

            return Store!.TryRead(key, w, h, 4, s_read);
        }

        /// <summary>An image of the first w × h × 4 straight-alpha RGBA bytes of <paramref name="rgba"/>, as UiRaster renders them.</summary>
        private static SKImage StraightImage(byte[] rgba, int w, int h)
        {
            var info = new SKImageInfo(w, h, SKColorType.Rgba8888, SKAlphaType.Unpremul);
            using var bitmap = new SKBitmap(info);
            System.Runtime.InteropServices.Marshal.Copy(rgba, 0, bitmap.GetPixels(), w * h * 4);
            return SKImage.FromBitmap(bitmap);
        }

        public override bool HasSprite(string name)
        {
            Asking?.Add("sprite/" + name);
            if (IsHeroFrame(name))
            {
                lock (HeroFrames)
                {
                    return HeroFrames.Has(name);
                }
            }

            return LoadSprite(name) != null;
        }

        /// <summary>The picture cache's budget in bytes (the APK's, <see cref="PainterBase.PictureCacheBytes"/>).</summary>
        public static long PictureCacheBudget => Pictures.BudgetBytes;

        /// <summary>The picture cache's counters (the frame-time harness's report).</summary>
        public static (long Hits, long Misses, long Evictions, long EvictedBytes, long Bytes, int Count) PictureCacheStats
        {
            get
            {
                lock (Pictures)
                {
                    return (Pictures.Hits, Pictures.Misses, Pictures.Evictions, Pictures.EvictedBytes, Pictures.Bytes, Pictures.Count);
                }
            }
        }

        /// <summary>
        /// How many hero frames were decoded so far, and the bytes of those held now (the preview's report): the palette frames
        /// and the full-colour ones (Home's team, WebP) together.
        /// </summary>
        public static (int Decoded, long Bytes) HeroFrameStats
        {
            get
            {
                lock (HeroFrames)
                {
                    return (HeroFrames.Decoded + s_heroColorDecoded, HeroFrames.Bytes + HeroColor.Bytes);
                }
            }
        }

        /// <summary>How many full-colour hero frames were decoded so far (<see cref="HeroColor"/>).</summary>
        private static int s_heroColorDecoded;

        public override (int Width, int Height)? SpriteSize(string name)
        {
            Asking?.Add("sprite/" + name);
            SKImage? image = LoadSprite(name);
            return image == null ? null : (image.Width, image.Height);
        }

        public override (byte[] Alpha, int Width, int Height)? SpriteAlpha(string name)
        {
            lock (Alphas)
            {
                if (!Alphas.TryGetValue(name, out (byte[], int, int)? alpha))
                {
                    SKImage? image = LoadSprite(name);
                    alpha = null;
                    if (image != null)
                    {
                        var info = new SKImageInfo(image.Width, image.Height, SKColorType.Alpha8, SKAlphaType.Premul);
                        var bytes = new byte[image.Width * image.Height];
                        var handle = System.Runtime.InteropServices.GCHandle.Alloc(bytes, System.Runtime.InteropServices.GCHandleType.Pinned);
                        try
                        {
                            if (image.ReadPixels(info, handle.AddrOfPinnedObject(), image.Width, 0, 0))
                            {
                                alpha = (bytes, image.Width, image.Height);
                            }
                        }
                        finally
                        {
                            handle.Free();
                        }
                    }

                    Alphas[name] = alpha;
                }

                return alpha;
            }
        }

        /// <summary>How many pixels of the screen the pictures drawn since it was last set to zero cover, one over another, and how many there were (what a phone's screen pays for them).</summary>
        public (double Pixels, int Pictures) Painted { get; set; }

        private void Count(SKRect box)
        {
            SKMatrix m = Canvas.TotalMatrix;
            SKRect on = m.MapRect(box), seen = SKRect.Intersect(on, Canvas.DeviceClipBounds);
            double all = on.Width * (double)on.Height, area = Math.Abs((m.ScaleX * m.ScaleY) - (m.SkewX * m.SkewY)) * box.Width * box.Height;
            if (all > 0.0 && seen.Width > 0f && seen.Height > 0f)
            {
                Painted = (Painted.Pixels + (area * seen.Width * seen.Height / all), Painted.Pictures + 1);
            }
        }

        public override void SpritePart(string name, Box source, Box box)
        {
            Asking?.Add("sprite/" + name);
            DrawnCells.Add((name, source));
            DrawnSprites.Add(name);
            Count(Rect(box));
            SKImage? image = LoadSprite(name);
            if (image == null)
            {
                MissingSprites.Add(name);
                return;
            }

            Canvas.DrawImage(image, Rect(source), Rect(box), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear), Fill(Rgba.White));
        }

        public override void Sprite(string name, Box box)
        {
            Asking?.Add("sprite/" + name);
            DrawnSprites.Add(name);
            Count(Rect(box));
            SKImage? image = LoadSprite(name);
            if (image == null)
            {
                MissingSprites.Add(name);
                return;
            }

            // The walkers without mipmaps, as the phone draws them (CharacterArt.WalkerSize2D).
            Canvas.DrawImage(image, Rect(Fit(box, image.Width, image.Height)), new SKSamplingOptions(SKFilterMode.Linear, CharacterArt.IsWalker(name) ? SKMipmapMode.None : SKMipmapMode.Linear), Fill(Rgba.White));
        }

        public override void SpriteSkin(string name, Box box, string skinShape, Rgba tint)
        {
            SKImage? image = LoadSprite(name);
            if (image == null)
            {
                MissingSprites.Add(name);
                return;
            }

            // A layer: the pattern, then the picture with destination-in, so the pattern stays only on the picture.
            SKRect rect = Rect(Fit(box, image.Width, image.Height));
            Canvas.SaveLayer(rect, null);
            DrawMask(MaskKind.Skin, skinShape, null, new Box(rect.Left, rect.Top, rect.Right, rect.Bottom), tint);
            using var mask = new SKPaint { BlendMode = SKBlendMode.DstIn };
            Canvas.DrawImage(image, rect, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear), mask);
            Canvas.Restore();
        }

        public override void SpriteTint(string name, Box box, Rgba tint)
        {
            SKImage? sprite = LoadSprite(name);
            if (sprite == null) { MissingSprites.Add(name); return; }
            using var filter = SKColorFilter.CreateBlendMode(new SKColor(tint.R, tint.G, tint.B), SKBlendMode.SrcIn);
            using var paint = new SKPaint { IsAntialias = true, ColorFilter = filter, Color = new SKColor(255, 255, 255, (byte)(tint.A * Alpha)) };
            Canvas.DrawImage(sprite, Rect(Fit(box, sprite.Width, sprite.Height)), new SKSamplingOptions(SKFilterMode.Linear), paint);
        }

        /// <summary>
        /// A picture from the embedded resources (null when missing): an animated hero's frame from its palette picture,
        /// expanded for the frames that draw it (a frame that is not a palette PNG decodes as any picture), else decoded
        /// once.
        /// </summary>
        /// <summary>
        /// A sprite decoded from the build's resource: its bytes read whole into a copy Skia owns, then decoded to pixels
        /// at once, the encoded image freed. Handing Skia the resource's stream itself sometimes gave libpng truncated
        /// data and crashed the board's run in a native copy (2026-12-16, on any commit, in a fresh container).
        /// </summary>
        private static SKImage? DecodeSprite(System.IO.Stream stream)
        {
            using var bytes = new System.IO.MemoryStream();
            stream.CopyTo(bytes);
            using SKData data = SKData.CreateCopy(bytes.GetBuffer().AsSpan(0, (int)bytes.Length));
            using SKImage? encoded = SKImage.FromEncodedData(data);
            return encoded?.ToRasterImage(ensurePixelData: true);
        }

        /// <summary>Called with each picture's name as it is first decoded (<c>--chest-ahead</c>: what a phone would wait for).</summary>
        public static Action<string>? OnSprite { get; set; }

        /// <summary>
        /// A sprite's pixels as the painter draws them (premultiplied RGBA), for a look the kit's raster draws
        /// (<see cref="BudRasterOverlay"/>: Bloom's stock frame), or null when it is not there.
        /// </summary>
        public static RgbaImage? SpriteImage(string name)
        {
            SKImage? image = LoadSprite(name);
            if (image == null)
            {
                return null;
            }

            var info = new SKImageInfo(image.Width, image.Height, SKColorType.Rgba8888, SKAlphaType.Premul);
            var pixels = new byte[image.Width * image.Height * 4];
            var handle = System.Runtime.InteropServices.GCHandle.Alloc(pixels, System.Runtime.InteropServices.GCHandleType.Pinned);
            try
            {
                if (!image.ReadPixels(info, handle.AddrOfPinnedObject(), image.Width * 4, 0, 0))
                {
                    return null;
                }
            }
            finally
            {
                handle.Free();
            }

            return new RgbaImage(image.Width, image.Height, pixels, true);
        }

        private static SKImage? LoadSprite(string name)
        {
            if (IsHeroFrame(name))
            {
                lock (HeroFrames)
                {
                    PalettePicture? frame = HeroFrames.Get(name);
                    if (frame != null)
                    {
                        if (!HeroImages.TryGet(name, frame.Width, frame.Height, out SKImage image))
                        {
                            var rgba = new byte[frame.Width * frame.Height * 4];
                            frame.Expand(rgba, frame.Width, premultiplied: true);
                            image = SKImage.FromPixelCopy(new SKImageInfo(frame.Width, frame.Height, SKColorType.Rgba8888, SKAlphaType.Premul), rgba);
                            HeroImages.Add(name, frame.Width, frame.Height, image, rgba.Length);
                        }

                        return image;
                    }

                    if (!HeroFrames.Has(name))
                    {
                        return null;
                    }

                    if (!HeroColor.TryGet(name, 0, 0, out SKImage color))
                    {
                        using System.IO.Stream? stream = PlaytestFiles.Open(SpriteResource(name));
                        SKImage? decoded = stream != null ? DecodeSprite(stream) : null;
                        if (decoded == null)
                        {
                            return null;
                        }

                        color = decoded;
                        s_heroColorDecoded++;
                        HeroColor.Add(name, 0, 0, color, (long)color.Width * color.Height * 4);
                    }

                    return color;
                }
            }

            lock (Sprites)
            {
                if (!Sprites.TryGetValue(name, out SKImage? image))
                {
                    string? grey = GreySource(name);
                    if (grey != null)
                    {
                        // A grey copy (a stuck slot's tile icon), made once from its picture.
                        SKImage? source = LoadSprite(grey);
                        image = source != null ? Greyed(source) : null;
                    }
                    else if (name.StartsWith("gameplay/pod-", StringComparison.Ordinal))
                    {
                        // All pod sprites share one decoded atlas rather than decoding it for each variant.
                        SKImage? atlas = LoadSprite("gameplay/atlas");
                        var cell = GameplaySkin.PodCell(name.Substring(13));
                        if (atlas != null && cell.HasValue)
                        {
                            int w = atlas.Width / 4, h = atlas.Height / 3;
                            var crop = GameplaySkin.PodCrop(name.Substring(13), w, h);
                            int left = cell.Value.Column * w + crop.Left, top = cell.Value.Row * h + crop.Top;
                            image = atlas.Subset(new SKRectI(left, top, left + crop.Width, top + crop.Height));
                        }
                    }
                    else
                    {
                        using System.IO.Stream? stream = PlaytestFiles.Open(SpriteResource(name));
                        image = stream != null ? DecodeSprite(stream) : null;
                        OnSprite?.Invoke(name);
                        if (image != null && (name == NavigationSkin.CreamBar || name == NavigationSkin.CreamSelected))
                        {
                            var c = NavigationSkin.CreamCrop(name,image.Width,image.Height);
                            SKImage? cropped = image.Subset(new SKRectI(c.Left,c.Top,c.Left+c.Width,c.Top+c.Height));
                            image.Dispose(); image=cropped;
                        }
                        if(image!=null&&PopupDesign.SettingsIcon(name))
                    { var c=PopupDesign.SettingsCrop(name,image.Width,image.Height);var cropped=image.Subset(new SKRectI(c.Left,c.Top,c.Left+c.Width,c.Top+c.Height));if(!ReferenceEquals(cropped,image))image.Dispose();image=cropped; }
                    if(image!=null&&name==PopupDesign.Header)
                    { var c=PopupDesign.HeaderCrop(image.Width,image.Height);var cropped=image.Subset(new SKRectI(c.Left,c.Top,c.Left+c.Width,c.Top+c.Height));if(!ReferenceEquals(cropped,image))image.Dispose();image=cropped; }
                    if(image!=null&&name==PopupDesign.Frame)
                        {
                            var c=PopupDesign.Crop(image.Width,image.Height);var cropped=image.Subset(new SKRectI(c.Left,c.Top,c.Left+c.Width,c.Top+c.Height));
                            if(!ReferenceEquals(cropped,image))image.Dispose();image=cropped;
                        }
                        if(image!=null&&GameNavigationDesign.Owns(name))
                        {
                            var c=GameNavigationDesign.Crop(name,image.Width,image.Height);
                            if(c.Left!=0||c.Top!=0||c.Width!=image.Width||c.Height!=image.Height)
                            {
                                SKImage? cropped=image.Subset(new SKRectI(c.Left,c.Top,c.Left+c.Width,c.Top+c.Height));
                                if(!ReferenceEquals(cropped,image))image.Dispose();image=cropped;
                            }
                        }
                        if (image != null && (name.StartsWith("navigation/button-", StringComparison.Ordinal) || name == "navigation/plus-v2"))
                        {
                            var c = name == "navigation/plus-v2" ? NavigationSkin.PlusCrop(image.Width,image.Height) : NavigationSkin.ButtonCrop(name,image.Width,image.Height);
                            SKImage? cropped = image.Subset(new SKRectI(c.Left,c.Top,c.Left+c.Width,c.Top+c.Height));
                            image.Dispose(); image=cropped;
                        }
                        if (image != null && name.StartsWith("navigation/icon-", StringComparison.Ordinal))
                        {
                            var c = NavigationSkin.IconCrop(name, image.Width, image.Height);
                            SKImage? cropped = image.Subset(new SKRectI(c.Left, c.Top, c.Left + c.Width, c.Top + c.Height));
                            image.Dispose(); image = cropped;
                        }
                        if (image != null && name.StartsWith("shop/", StringComparison.Ordinal) && name != "shop/background")
                        {
                            if(MetaScreenArt.Is(name))
                            {
                                var c=MetaScreenArt.Crop(name,image.Width,image.Height);
                                if(c.Left != 0 || c.Top != 0 || c.Width != image.Width || c.Height != image.Height)
                                {
                                    SKImage? cropped=image.Subset(new SKRectI(c.Left,c.Top,c.Left+c.Width,c.Top+c.Height));
                                    if(!ReferenceEquals(cropped,image))image.Dispose();image=cropped;
                                }
                            }
                            if(name.StartsWith("shop/profile-frame-",StringComparison.Ordinal))
                            {
                                var c=ProfileGameDesign.FrameCrop(name,image.Width,image.Height);
                                SKImage? cropped=image.Subset(new SKRectI(c.Left,c.Top,c.Left+c.Width,c.Top+c.Height));
                                image.Dispose();image=cropped;
                            }
                            if(name==ProfileGameDesign.Gold)
                            {
                                var c=ProfileGameDesign.GoldCrop(image.Width,image.Height);
                                SKImage? cropped=image.Subset(new SKRectI(c.Left,c.Top,c.Left+c.Width,c.Top+c.Height));
                                image.Dispose();image=cropped;
                            }
                            if(name.StartsWith("shop/accessory-",StringComparison.Ordinal))
                            {
                                var c=ShopCatalogDesign.AccessoryCrop(name,image.Width,image.Height);
                                SKImage? cropped=image.Subset(new SKRectI(c.Left,c.Top,c.Left+c.Width,c.Top+c.Height));
                                image.Dispose();image=cropped;
                            }
                            if(name.StartsWith("shop/catalog-",StringComparison.Ordinal))
                            {
                                var c=ShopCatalogDesign.FrameCrop(name,image.Width,image.Height);
                                SKImage? cropped=image.Subset(new SKRectI(c.Left,c.Top,c.Left+c.Width,c.Top+c.Height));
                                image.Dispose();image=cropped;
                            }
                            if (ShopBodyDesign.IsPrice(name))
                            {
                                var c=ShopBodyDesign.PriceCrop(image.Width,image.Height);
                                SKImage? cropped = image.Subset(new SKRectI(c.Left,c.Top,c.Left+c.Width,c.Top+c.Height));
                                image.Dispose();
                                image = cropped;
                            }
                            var booster = ShopBodyDesign.BoosterCell(name.Substring(5));
                            if (image != null && booster.HasValue)
                            {
                                int w = image.Width / 2, h = image.Height / 2;
                                var crop = ShopBodyDesign.BoosterCrop(name.Substring(5), w, h);
                                int left = booster.Value.Column * w + crop.Left, top = booster.Value.Row * h + crop.Top;
                                SKImage? cropped = image.Subset(new SKRectI(left, top, left + crop.Width, top + crop.Height));
                                image.Dispose();
                                image = cropped;
                            }
                            var cell = ShopBodyDesign.AtlasCell(name.Substring(5));
                            if (image != null && cell.HasValue)
                            {
                                int w = image.Width / 3, h = image.Height / 2;
                                var crop = ShopBodyDesign.AtlasCrop(name.Substring(5), w, h);
                                int left = cell.Value.Column * w + crop.Left, top = cell.Value.Row * h + crop.Top;
                                SKImage? cropped = image.Subset(new SKRectI(left, top, left + crop.Width, top + crop.Height));
                                image.Dispose();
                                image = cropped;
                            }
                        }
                    }

                    Sprites[name] = image;
                }

                return image;
            }
        }

        /// <summary>A grey copy of a picture (<see cref="OwnerPictures.GreyPixels"/>; the luma works on premultiplied pixels too).</summary>
        private static SKImage? Greyed(SKImage source)
        {
            var info = new SKImageInfo(source.Width, source.Height, SKColorType.Rgba8888, SKAlphaType.Premul);
            var pixels = new byte[info.BytesSize];
            var handle = System.Runtime.InteropServices.GCHandle.Alloc(pixels, System.Runtime.InteropServices.GCHandleType.Pinned);
            try
            {
                if (!source.ReadPixels(info, handle.AddrOfPinnedObject(), info.RowBytes, 0, 0))
                {
                    return null;
                }

                OwnerPictures.GreyPixels(pixels);
                return SKImage.FromPixelCopy(info, handle.AddrOfPinnedObject(), info.RowBytes);
            }
            finally
            {
                handle.Free();
            }
        }

        public override void PushClip(Box box)
        {
            Canvas.Save();
            Canvas.ClipRect(Rect(box));
        }

        public override void PushClipRound(Box box, float radius)
        {
            Canvas.Save();
            Canvas.ClipRoundRect(new SKRoundRect(Rect(box), radius, radius), SKClipOperation.Intersect, antialias: true);
        }

        public override void PushClipOutsideCircle(float cx, float cy, float radius)
        {
            Canvas.Save();
            using var path = new SKPath();
            path.AddCircle(cx, cy, radius);
            Canvas.ClipPath(path, SKClipOperation.Difference, antialias: true);
        }

        public override void PopClip() => Canvas.Restore();
    }
}
