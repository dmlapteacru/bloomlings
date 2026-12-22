using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Design
{
    /// <summary>What the building set (<see cref="SlingshotFormsSet"/>) takes from the page's other files: the owner's fruit pictures, and which pots of a stage stand open.</summary>
    internal static partial class SlingshotFormsSet
    {
        /// <summary>The design a stage's piece keeps: the look its stage gives it (a jar without one: a fruit by its place) and whether it stands open.</summary>
        public static int Design(in PhysicsPlacement piece, IReadOnlyList<PhysicsPlacement> stage)
        {
            int look = piece.Look > 0 ? piece.Look - 1 : piece.Kind == PhysicsItemKind.Preserve ? (int)(PhysicsSet.Fruits * SlingshotFormsTable.Spread((int)MathF.Round((piece.X * 3f) + (piece.Y * 7f) + (piece.Z * 11f)), 0.2f)) : 0;
            return SlingshotFormsYard.DesignOf(look, piece.Kind == PhysicsItemKind.Planter && SlingshotFormsTable.IsOpen(piece, stage));
        }

        /// <summary>The owner's fruit picture a jar of the set wears (<see cref="SlingshotPhysicsMatcaps.Picture"/>'s number).</summary>
        public static int PictureOf(in VolumeItem item) => LidOf(Look(item)).Picture;

        /// <summary>A fruit's jam (<see cref="SlingshotPhysicsSkins"/>: peach, blackberry, raspberry, strawberry).</summary>
        private static Rgba JamOf(int fruit) => SlingshotPhysicsMatcaps.Tone(SlingshotPhysicsSkins.Jam(SlingshotPhysicsSkins.Design(SlingshotTheme.Spring, fruit, false)), 1.1f, 0.1f);

        /// <summary>The owner's lid picture of a fruit, the share of it its disc takes, and the colour of its rim.</summary>
        private static (int Picture, float Share, Rgba Rim) LidOf(int fruit)
        {
            int design = SlingshotPhysicsSkins.Design(SlingshotTheme.Spring, fruit, false);
            return (SlingshotPhysicsSkins.JarPictures(design, 1).Top, SlingshotPhysicsSkins.LidShare, SlingshotPhysicsSkins.Rim(design));
        }
    }
}
