using System.Collections.Concurrent;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The pictures of a sheet written by <c>tools/artkit/sheet.py</c> (<see cref="SheetCell"/>), drawn: every page that moves such parts draws them with
    /// <see cref="Cell"/> (skill <c>bloomlings-motion</c> §1).
    /// </summary>
    public static partial class Kit
    {
        private static readonly ConcurrentDictionary<string, string> SheetNames = new ConcurrentDictionary<string, string>();

        /// <summary>The painter's name of the Decor picture <paramref name="cell"/> lies on, joined once: for asking ahead and for <see cref="IPainter.HasSprite"/>.</summary>
        public static string SheetPicture(in SheetCell cell) => SheetNames.GetOrAdd(cell.Sheet, static name => PainterBase.DecorPrefix + name);

        /// <summary>
        /// A cell with its anchor at (<paramref name="x"/>, <paramref name="y"/>), <paramref name="unit"/> screen pixels one of the page's units (as the cell's scale has them), turned
        /// <paramref name="turn"/> degrees clockwise about the anchor. Nothing while its sheet is not in the game, or faded out.
        /// </summary>
        public static void Cell(IPainter p, in SheetCell cell, float x, float y, float unit, float turn = 0f, float alpha = 1f)
        {
            string sheet = SheetPicture(cell);
            if (alpha <= 0.004f || !p.HasSprite(sheet))
            {
                return;
            }

            if (alpha < 1f)
            {
                p.PushAlpha(alpha);
            }

            if (turn != 0f)
            {
                p.PushRotate(turn, x, y);
            }

            p.SpritePart(sheet, cell.Source, cell.At(x, y, unit));
            if (turn != 0f)
            {
                p.PopTransform();
            }

            if (alpha < 1f)
            {
                p.PopAlpha();
            }
        }
    }
}
