using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>A point of a vector drawing (<see cref="IVectorCanvas"/>), in the drawing's units, y down.</summary>
    public readonly struct VPoint
    {
        public VPoint(float x, float y)
        {
            X = x;
            Y = y;
        }

        public float X { get; }

        public float Y { get; }
    }

    /// <summary>How a draw of <see cref="IVectorCanvas"/> mixes with what is under it (premultiplied, as Skia's modes of the same names).</summary>
    public enum VBlend
    {
        /// <summary>Over what is there.</summary>
        SrcOver,

        /// <summary>Lightening: 1 − (1 − s)(1 − d).</summary>
        Screen,

        /// <summary>Only where something is drawn already, over it; the alpha stays.</summary>
        SrcATop,

        /// <summary>Cutting away what is there by the draw's alpha.</summary>
        DstOut,
    }

    /// <summary>A soft Gaussian edge of a draw (Skia's blur mask filter): none, the whole shape blurred, or only its outside.</summary>
    public enum VBlur
    {
        None,

        /// <summary>The shape's coverage blurred by the sigma.</summary>
        Normal,

        /// <summary>The blurred coverage outside the shape only.</summary>
        Outer,
    }

    /// <summary>
    /// A linear or radial gradient of a <see cref="VPaint"/>, in the drawing's units at the moment of the draw (the canvas's
    /// transform applies), clamped at its ends, interpolated in straight (unpremultiplied) colour as Skia's gradients are.
    /// </summary>
    public sealed class VGradient
    {
        private VGradient(bool radial, VPoint a, VPoint b, float radius, Rgba[] colors, float[]? stops)
        {
            if (colors == null || colors.Length < 1)
            {
                throw new ArgumentException("A gradient needs a colour.", nameof(colors));
            }

            if (stops != null && stops.Length != colors.Length)
            {
                throw new ArgumentException("A gradient needs one stop a colour.", nameof(stops));
            }

            Radial = radial;
            A = a;
            B = b;
            Radius = radius;
            Colors = colors;
            Stops = stops;
        }

        /// <summary>Whether it is radial (from <see cref="A"/> out to <see cref="Radius"/>), else linear from <see cref="A"/> to <see cref="B"/>.</summary>
        public bool Radial { get; }

        public VPoint A { get; }

        public VPoint B { get; }

        public float Radius { get; }

        public Rgba[] Colors { get; }

        /// <summary>Each colour's place (0–1, rising), or null for evenly spaced.</summary>
        public float[]? Stops { get; }

        public static VGradient Linear(VPoint from, VPoint to, Rgba[] colors, float[]? stops = null) =>
            new VGradient(false, from, to, 0f, colors, stops);

        public static VGradient RadialOf(VPoint center, float radius, Rgba[] colors, float[]? stops = null) =>
            new VGradient(true, center, center, radius, colors, stops);
    }

    /// <summary>How a shape of <see cref="IVectorCanvas"/> is drawn: filled or stroked (round caps and joins), in a colour or a gradient, maybe blurred, in a blend mode.</summary>
    public sealed class VPaint
    {
        /// <summary>The colour (a gradient's alpha is multiplied by its alpha). Black by default, as a new Skia paint.</summary>
        public Rgba Color { get; set; } = Rgba.Black;

        /// <summary>Whether the outline is stroked (round caps, round joins) instead of the inside filled.</summary>
        public bool Stroke { get; set; }

        /// <summary>The stroke's width in the drawing's units.</summary>
        public float Width { get; set; }

        public VGradient? Shader { get; set; }

        public VBlur Blur { get; set; }

        /// <summary>The blur's sigma in the drawing's units (scaled by the transform, as Skia's).</summary>
        public float Sigma { get; set; }

        public VBlend Blend { get; set; }

        public static VPaint Fill(Rgba color) => new VPaint { Color = color };

        public static VPaint Line(Rgba color, float width) => new VPaint { Color = color, Stroke = true, Width = width };

        public static VPaint Gradient(VGradient shader) => new VPaint { Shader = shader };

        /// <summary>This paint with a blur.</summary>
        public VPaint Blurred(VBlur blur, float sigma)
        {
            Blur = blur;
            Sigma = sigma;
            return this;
        }

        /// <summary>This paint in a blend mode.</summary>
        public VPaint In(VBlend blend)
        {
            Blend = blend;
            return this;
        }
    }

    /// <summary>
    /// A path of a vector drawing: contours of lines, quadratic and cubic Béziers, ovals and rounded rectangles (filled with
    /// the non-zero rule), or the union of several paths (<see cref="Union"/>). It records what it is given, so a host draws it
    /// with its own path type exactly as it was built (the preview's Skia adapter), and the kit's raster flattens it.
    /// </summary>
    public sealed class VPath
    {
        internal enum Verb : byte
        {
            Move,
            Line,
            Quad,
            Cubic,
            Close,

            // An oval (l, t, r, b): a closed contour of its own.
            Oval,

            // A rounded rectangle (l, t, r, b, rx, ry): a closed contour of its own.
            RoundRect,

            // A circle (x, y, r): a closed contour of its own.
            Circle,
        }

        internal readonly List<Verb> Verbs = new List<Verb>();
        internal readonly List<float> Data = new List<float>();
        private List<VPath>? _parts;

        /// <summary>The paths a union is made of (in order), or null for a plain path.</summary>
        public IReadOnlyList<VPath>? Parts => _parts;

        /// <summary>Whatever a host keeps for this path (its own converted path); set by the host only.</summary>
        public object? HostCache { get; set; }

        /// <summary>The raster's flattened outlines of this path, by tolerance (<see cref="VectorRaster"/>); guarded by itself.</summary>
        internal readonly Dictionary<int, object> Flattened = new Dictionary<int, object>();

        public bool IsEmpty => Verbs.Count == 0 && (_parts == null || _parts.Count == 0);

        public VPath MoveTo(float x, float y) => Add(Verb.Move, x, y);

        public VPath MoveTo(VPoint p) => Add(Verb.Move, p.X, p.Y);

        public VPath LineTo(float x, float y) => Add(Verb.Line, x, y);

        public VPath LineTo(VPoint p) => Add(Verb.Line, p.X, p.Y);

        public VPath QuadTo(float x1, float y1, float x2, float y2) => Add(Verb.Quad, x1, y1, x2, y2);

        public VPath QuadTo(VPoint c, VPoint p) => Add(Verb.Quad, c.X, c.Y, p.X, p.Y);

        public VPath CubicTo(float x1, float y1, float x2, float y2, float x3, float y3) => Add(Verb.Cubic, x1, y1, x2, y2, x3, y3);

        public VPath CubicTo(VPoint c1, VPoint c2, VPoint p) => Add(Verb.Cubic, c1.X, c1.Y, c2.X, c2.Y, p.X, p.Y);

        public VPath Close() => Add(Verb.Close);

        /// <summary>A circle as a contour of its own (Skia's <c>AddCircle</c>).</summary>
        public VPath AddCircle(float x, float y, float r) => Add(Verb.Circle, x, y, r);

        /// <summary>An oval in the rectangle (l, t, r, b) as a contour of its own.</summary>
        public VPath AddOval(float l, float t, float r, float b) => Add(Verb.Oval, l, t, r, b);

        /// <summary>A rounded rectangle as a contour of its own (Skia's <c>AddRoundRect</c>).</summary>
        public VPath AddRoundRect(float l, float t, float r, float b, float rx, float ry) => Add(Verb.RoundRect, l, t, r, b, rx, ry);

        /// <summary>
        /// The union of <paramref name="a"/> and <paramref name="b"/> (Skia's path op Union, applied part after part): its fill
        /// is everything either covers, its stroke runs along the outline of the whole only.
        /// </summary>
        public static VPath Union(VPath a, VPath b)
        {
            var u = new VPath { _parts = new List<VPath>() };
            u._parts.AddRange(a._parts ?? new List<VPath> { a });
            u._parts.AddRange(b._parts ?? new List<VPath> { b });
            return u;
        }

        private VPath Add(Verb verb, params float[] data)
        {
            if (_parts != null)
            {
                throw new InvalidOperationException("A union takes no more verbs.");
            }

            Verbs.Add(verb);
            Data.AddRange(data);
            return this;
        }
    }

    /// <summary>
    /// A picture's pixels for <see cref="IVectorCanvas.DrawImage"/>: RGBA bytes, row by row from the top, straight or
    /// premultiplied alpha. The raster keeps its premultiplied levels of detail in it (made once, on first use).
    /// </summary>
    public sealed class RgbaImage
    {
        public RgbaImage(int width, int height, byte[] pixels, bool premultiplied)
        {
            if (width < 1 || height < 1 || pixels == null || pixels.Length != width * height * 4)
            {
                throw new ArgumentException("An image needs width × height × 4 bytes.", nameof(pixels));
            }

            Width = width;
            Height = height;
            Pixels = pixels;
            Premultiplied = premultiplied;
        }

        public int Width { get; }

        public int Height { get; }

        public byte[] Pixels { get; }

        public bool Premultiplied { get; }

        /// <summary>The raster's premultiplied float levels (0 the picture, each next one half as big); guarded by itself.</summary>
        internal readonly List<float[]> Levels = new List<float[]>();
    }

    /// <summary>
    /// A small vector canvas: the subset of Skia's canvas a drawn look needs (paths, circles, ovals, rectangles, lines and arcs
    /// filled or stroked with round caps and joins; linear and radial gradients; Gaussian blur; the blend modes of
    /// <see cref="VBlend"/>; save, layers with an alpha, restore; clipping to a path; translation, rotation and scaling about
    /// a point). The kit draws through it so one drawing runs on the kit's own engine-free raster (<see cref="VectorRaster"/>:
    /// the phone and Unity) and, in the preview, on Skia (its adapter), pixel for pixel as the look was approved.
    /// </summary>
    public interface IVectorCanvas
    {
        void Save();

        /// <summary>A layer (transparent) drawn over what is under it at restore.</summary>
        void SaveLayer();

        /// <summary>A layer drawn over what is under it at restore with <paramref name="alpha"/> (0–1, as Skia's paint alpha byte).</summary>
        void SaveLayer(float alpha);

        void Restore();

        void Translate(float dx, float dy);

        /// <summary>Turns by degrees (clockwise on the screen) about the origin.</summary>
        void Rotate(float degrees);

        /// <summary>Turns by degrees (clockwise on the screen) about (px, py).</summary>
        void Rotate(float degrees, float px, float py);

        void Scale(float sx, float sy);

        void Scale(float sx, float sy, float px, float py);

        /// <summary>Intersects the clip with the path (anti-aliased).</summary>
        void ClipPath(VPath path);

        void DrawPath(VPath path, VPaint paint);

        void DrawCircle(float x, float y, float r, VPaint paint);

        /// <summary>An oval in the rectangle (l, t, r, b).</summary>
        void DrawOval(float l, float t, float r, float b, VPaint paint);

        void DrawRect(float l, float t, float r, float b, VPaint paint);

        void DrawLine(float x0, float y0, float x1, float y1, VPaint paint);

        /// <summary>An open arc of the oval in (l, t, r, b), from <paramref name="start"/> degrees through <paramref name="sweep"/> (clockwise), stroked.</summary>
        void DrawArc(float l, float t, float r, float b, float start, float sweep, VPaint paint);

        /// <summary>
        /// An image stretched over the rectangle (l, t, r, b) at <paramref name="alpha"/>, sampled bilinearly (with
        /// <paramref name="mipmaps"/>, between the two nearest levels of detail when it is drawn smaller).
        /// </summary>
        void DrawImage(RgbaImage image, float l, float t, float r, float b, float alpha, bool mipmaps);
    }

    /// <summary>The shorthand forms of <see cref="IVectorCanvas"/>'s draws (Skia's overloads of the same meaning).</summary>
    public static class VectorCanvasForms
    {
        public static void DrawCircle(this IVectorCanvas cv, VPoint c, float r, VPaint paint) => cv.DrawCircle(c.X, c.Y, r, paint);

        /// <summary>An oval by its middle and radii (Skia's <c>DrawOval(cx, cy, rx, ry)</c>).</summary>
        public static void DrawOvalAt(this IVectorCanvas cv, float cx, float cy, float rx, float ry, VPaint paint) =>
            cv.DrawOval(cx - rx, cy - ry, cx + rx, cy + ry, paint);

        public static void DrawOval(this IVectorCanvas cv, Box b, VPaint paint) => cv.DrawOval(b.Left, b.Top, b.Right, b.Bottom, paint);

        public static void DrawRect(this IVectorCanvas cv, Box b, VPaint paint) => cv.DrawRect(b.Left, b.Top, b.Right, b.Bottom, paint);

        /// <summary>An open stroked arc of the oval in <paramref name="b"/> (never with its centre: <paramref name="useCenter"/> must be false).</summary>
        public static void DrawArc(this IVectorCanvas cv, Box b, float start, float sweep, bool useCenter, VPaint paint)
        {
            if (useCenter)
            {
                throw new NotSupportedException("A wedge is not drawn by the vector canvas.");
            }

            cv.DrawArc(b.Left, b.Top, b.Right, b.Bottom, start, sweep, paint);
        }

        public static VPath AddRoundRect(this VPath path, Box b, float rx, float ry) => path.AddRoundRect(b.Left, b.Top, b.Right, b.Bottom, rx, ry);
    }
}
