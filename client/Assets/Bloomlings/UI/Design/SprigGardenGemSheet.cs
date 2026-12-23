// Written by tools/sprig-garden/gem_sheet.py from the cells of Decor/garden-gems.png; do not edit by hand.
namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// Sprig's Garden's gems as pictures (<c>Decor/garden-gems.png</c>): each shape's cell in the sheet's own pixels, and the
    /// token colour (<c>minigame.garden.gem.*</c>) it was cut in; run the script again after changing one.
    /// </summary>
    public static class SprigGardenGemSheet
    {
        public const int Width = 1288, Height = 184;

        public static readonly Box I = new Box(4f, 4f, 180f, 180f);
        public static readonly Box O = new Box(188f, 4f, 364f, 180f);
        public static readonly Box T = new Box(372f, 4f, 548f, 180f);
        public static readonly Box L = new Box(556f, 4f, 732f, 180f);
        public static readonly Box J = new Box(740f, 4f, 916f, 180f);
        public static readonly Box S = new Box(924f, 4f, 1100f, 180f);
        public static readonly Box Z = new Box(1108f, 4f, 1284f, 180f);

        /// <summary>The colours the gems were cut in, in the cells' order (I, O, T, L, J, S, Z).</summary>
        public static readonly string[] Colours = { "#3FD3E8", "#FFC21F", "#2F8BF2", "#F25BB8", "#FF8A2B", "#9B5BEA", "#4CC94A" };
    }
}
