using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// A painter that makes its pictures on workers (the APK's) and can say whether one is made, without asking for it: a run of
    /// frames made ahead (Bloom's opening bud, <see cref="BudLook"/>) shows the nearest one that is made instead of waiting. A
    /// painter without it (the preview's) makes every picture as it is drawn, so each is made. Engine-free.
    /// </summary>
    public interface IPictureReady
    {
        /// <summary>Whether <see cref="IPainter.Picture"/> with <paramref name="key"/> into <paramref name="box"/> would draw now.</summary>
        bool PictureReady(string key, Box box);
    }
}
