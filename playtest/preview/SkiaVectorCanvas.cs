using System;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Variants;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The kit's vector canvas (<see cref="IVectorCanvas"/>) on a Skia canvas: each call is the Skia call of the same meaning
    /// with the paint the look was drawn with before it moved into the kit (anti-aliased, round caps and joins), so a look
    /// drawn through it (<see cref="BudArt"/>) is pixel for pixel what it was as Skia code. A union path is built with Skia's
    /// path op, part after part, and kept in the path (<see cref="VPath.HostCache"/>).
    /// </summary>
    public sealed class SkiaVectorCanvas : IVectorCanvas
    {
        public SkiaVectorCanvas(SKCanvas canvas)
        {
            Canvas = canvas;
        }

        public SKCanvas Canvas { get; }

        public void Save() => Canvas.Save();

        public void SaveLayer() => Canvas.SaveLayer();

        public void SaveLayer(float alpha)
        {
            using var paint = new SKPaint { Color = new SKColor(255, 255, 255, (byte)(255 * Math.Max(0f, Math.Min(1f, alpha)))) };
            Canvas.SaveLayer(paint);
        }

        public void Restore() => Canvas.Restore();

        public void Translate(float dx, float dy) => Canvas.Translate(dx, dy);

        public void Rotate(float degrees) => Canvas.RotateDegrees(degrees);

        public void Rotate(float degrees, float px, float py) => Canvas.RotateDegrees(degrees, px, py);

        public void Scale(float sx, float sy) => Canvas.Scale(sx, sy);

        public void Scale(float sx, float sy, float px, float py) => Canvas.Scale(sx, sy, px, py);

        public void ClipPath(VPath path) => Canvas.ClipPath(Path(path), SKClipOperation.Intersect, true);

        public void DrawPath(VPath path, VPaint paint)
        {
            using SKPaint p = Paint(paint);
            Canvas.DrawPath(Path(path), p);
        }

        public void DrawCircle(float x, float y, float r, VPaint paint)
        {
            using SKPaint p = Paint(paint);
            Canvas.DrawCircle(x, y, r, p);
        }

        public void DrawOval(float l, float t, float r, float b, VPaint paint)
        {
            using SKPaint p = Paint(paint);
            Canvas.DrawOval(new SKRect(l, t, r, b), p);
        }

        public void DrawRect(float l, float t, float r, float b, VPaint paint)
        {
            using SKPaint p = Paint(paint);
            Canvas.DrawRect(new SKRect(l, t, r, b), p);
        }

        public void DrawLine(float x0, float y0, float x1, float y1, VPaint paint)
        {
            using SKPaint p = Paint(paint);
            Canvas.DrawLine(x0, y0, x1, y1, p);
        }

        public void DrawArc(float l, float t, float r, float b, float start, float sweep, VPaint paint)
        {
            using SKPaint p = Paint(paint);
            Canvas.DrawArc(new SKRect(l, t, r, b), start, sweep, false, p);
        }

        public void DrawImage(RgbaImage image, float l, float t, float r, float b, float alpha, bool mipmaps)
        {
            var info = new SKImageInfo(image.Width, image.Height, SKColorType.Rgba8888, image.Premultiplied ? SKAlphaType.Premul : SKAlphaType.Unpremul);
            using SKImage img = SKImage.FromPixelCopy(info, image.Pixels);
            using var p = new SKPaint { IsAntialias = true, Color = new SKColor(255, 255, 255, (byte)Math.Round(255 * Math.Max(0f, Math.Min(1f, alpha)))) };
            Canvas.DrawImage(img, new SKRect(l, t, r, b), mipmaps ? new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear) : new SKSamplingOptions(SKFilterMode.Linear), p);
        }

        /// <summary>The Skia paint of a kit paint: what the look's own <c>Fill</c>, <c>Stroke</c> and gradient paints were.</summary>
        private static SKPaint Paint(VPaint v)
        {
            Rgba c = v.Color;
            var p = new SKPaint { IsAntialias = true, Color = new SKColor(c.R, c.G, c.B, c.A) };
            if (v.Stroke)
            {
                p.Style = SKPaintStyle.Stroke;
                p.StrokeWidth = v.Width;
                p.StrokeCap = SKStrokeCap.Round;
                p.StrokeJoin = SKStrokeJoin.Round;
            }
            else
            {
                p.Style = SKPaintStyle.Fill;
            }

            if (v.Shader != null)
            {
                p.Shader = Shader(v.Shader);
            }

            if (v.Blur != VBlur.None)
            {
                p.MaskFilter = SKMaskFilter.CreateBlur(v.Blur == VBlur.Outer ? SKBlurStyle.Outer : SKBlurStyle.Normal, v.Sigma);
            }

            switch (v.Blend)
            {
                case VBlend.Screen:
                    p.BlendMode = SKBlendMode.Screen;
                    break;
                case VBlend.SrcATop:
                    p.BlendMode = SKBlendMode.SrcATop;
                    break;
                case VBlend.DstOut:
                    p.BlendMode = SKBlendMode.DstOut;
                    break;
            }

            return p;
        }

        private static SKShader Shader(VGradient g)
        {
            var colors = new SKColor[g.Colors.Length];
            for (int i = 0; i < colors.Length; i++)
            {
                Rgba c = g.Colors[i];
                colors[i] = new SKColor(c.R, c.G, c.B, c.A);
            }

            return g.Radial
                ? SKShader.CreateRadialGradient(new SKPoint(g.A.X, g.A.Y), g.Radius, colors, g.Stops, SKShaderTileMode.Clamp)
                : SKShader.CreateLinearGradient(new SKPoint(g.A.X, g.A.Y), new SKPoint(g.B.X, g.B.Y), colors, g.Stops, SKShaderTileMode.Clamp);
        }

        /// <summary>The Skia path of a kit path, built with the same calls (a union: Skia's path op Union, part after part).</summary>
        private static SKPath Path(VPath v)
        {
            if (v.HostCache is SKPath known)
            {
                return known;
            }

            SKPath path;
            if (v.Parts != null)
            {
                path = Plain(v.Parts[0]);
                for (int i = 1; i < v.Parts.Count; i++)
                {
                    using SKPath part = Plain(v.Parts[i]);
                    using SKPath? u = path.Op(part, SKPathOp.Union);
                    if (u != null)
                    {
                        path.Reset();
                        path.AddPath(u);
                    }
                }
            }
            else
            {
                path = Plain(v);
            }

            v.HostCache = path;
            return path;
        }

        private static SKPath Plain(VPath v)
        {
            var path = new SKPath();
            int k = 0;
            var d = v.Data;
            foreach (var verb in v.Verbs)
            {
                switch (verb)
                {
                    case VPath.Verb.Move:
                        path.MoveTo(d[k], d[k + 1]);
                        k += 2;
                        break;
                    case VPath.Verb.Line:
                        path.LineTo(d[k], d[k + 1]);
                        k += 2;
                        break;
                    case VPath.Verb.Quad:
                        path.QuadTo(d[k], d[k + 1], d[k + 2], d[k + 3]);
                        k += 4;
                        break;
                    case VPath.Verb.Cubic:
                        path.CubicTo(d[k], d[k + 1], d[k + 2], d[k + 3], d[k + 4], d[k + 5]);
                        k += 6;
                        break;
                    case VPath.Verb.Close:
                        path.Close();
                        break;
                    case VPath.Verb.Oval:
                        path.AddOval(new SKRect(d[k], d[k + 1], d[k + 2], d[k + 3]));
                        k += 4;
                        break;
                    case VPath.Verb.Circle:
                        path.AddCircle(d[k], d[k + 1], d[k + 2]);
                        k += 3;
                        break;

                    case VPath.Verb.RoundRect:
                        path.AddRoundRect(new SKRect(d[k], d[k + 1], d[k + 2], d[k + 3]), d[k + 4], d[k + 5]);
                        k += 6;
                        break;
                }
            }

            return path;
        }
    }

    /// <summary>
    /// The bud's host in the preview (<see cref="IBudOverlay"/>): the number in the pods' cube count look and Bloom's stock
    /// frame, both through the painter, as the look drew them before it moved into the kit.
    /// </summary>
    public sealed class PainterBudOverlay : IBudOverlay
    {
        private readonly IPainter _p;

        public PainterBudOverlay(IPainter p)
        {
            _p = p;
        }

        public void Number(Box box, int left, float alpha)
        {
            _p.PushAlpha(alpha);
            Kit.CubeCount(_p, box, left, false);
            _p.PopAlpha();
        }

        public void Hero(Box shadow, Box hero, float alpha)
        {
            _p.PushAlpha(alpha);
            _p.Picture(UiRaster.SoftOvalKey, shadow, (ww, hh) => UiRaster.SoftOval(ww, hh));
            Visuals.Hero(_p, hero, Family.Bloom);
            _p.PopAlpha();
        }
    }
}
