namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One picture on a sheet written by <c>tools/artkit/sheet.py</c>: the Decor picture it lies on, its place there (whole pixels), the point of it
    /// that is placed (a thing's foot, a wheel's hub) from its own top left corner, and how many of the page's units one of its pixels is.
    /// </summary>
    public readonly struct SheetCell
    {
        public SheetCell(string sheet, Box source, float anchorX, float anchorY, float scale)
        {
            Sheet = sheet;
            Source = source;
            AnchorX = anchorX;
            AnchorY = anchorY;
            Scale = scale;
        }

        public string Sheet { get; }

        public Box Source { get; }

        public float AnchorX { get; }

        public float AnchorY { get; }

        public float Scale { get; }

        /// <summary>Where it lies with its anchor at (<paramref name="x"/>, <paramref name="y"/>), <paramref name="unit"/> screen pixels a unit.</summary>
        public Box At(float x, float y, float unit)
        {
            float k = Scale * unit, left = x - (AnchorX * k), top = y - (AnchorY * k);
            return new Box(left, top, left + (Source.Width * k), top + (Source.Height * k));
        }
    }
}
