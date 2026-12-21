using System;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// A painter that can keep a drawing's own commands and draw them again without being told them once more (Slingshot+'s table
    /// at rest: tens of thousands of vertices that would cross to the device's canvas every frame). No bitmap is made or copied:
    /// the commands are kept as the canvas's own recording.
    /// </summary>
    public interface IRetainedDrawings
    {
        /// <summary>
        /// Draws <paramref name="draw"/>, or what it drew before for the same <paramref name="owner"/> while
        /// <paramref name="version"/> stays the same (it is kept from the second time it is asked for with one version, so a moving
        /// scene keeps nothing). The drawing must depend on nothing but its version, stay within the painter's clip and register
        /// no touch areas; it follows the clip, transform and alpha stacks as they are now. One drawing an owner.
        /// </summary>
        void Retained(object owner, long version, Action draw);
    }
}
