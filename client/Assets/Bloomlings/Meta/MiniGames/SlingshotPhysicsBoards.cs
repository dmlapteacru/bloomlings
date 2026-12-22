#nullable enable
using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// A table of the physics slingshot as an object of its world (the owner's word of 2026-12-22: "now it is a picture, better to
    /// make it an object"; "we can make two tables, so the player works on two in a level"): a thick top on one turned leg. The
    /// middle of its top's surface (cells, <see cref="PhysicsView"/>'s axes; <see cref="Y"/> up from the page's usual table
    /// height), the top's length and depth, and its turn about the upright axis (radians).
    /// </summary>
    public readonly struct PhysicsBoard
    {
        public PhysicsBoard(float x, float y, float z, float width, float depth, float turn = 0f)
        {
            X = x;
            Y = y;
            Z = z;
            Width = width;
            Depth = depth;
            Turn = turn;
        }

        public float X { get; }

        public float Y { get; }

        public float Z { get; }

        public float Width { get; }

        public float Depth { get; }

        public float Turn { get; }

        /// <summary>
        /// Its one leg and the round foot it stands on, under the top's middle (cells): the foot's and the leg's radius and the
        /// foot's height, a smaller top's a little slimmer. The page draws them inside these, and what lands on the ground may
        /// lean on them.
        /// </summary>
        public float FootRadius => 0.74f * Girth;

        public float LegRadius => 0.25f * Girth;

        public const float FootHeight = 0.34f;

        /// <summary>How stout the leg is, a share of the widest table's.</summary>
        public float Girth => 0.8f + (0.2f * Math.Max(0f, Math.Min(1f, (Width - 2.4f) / 3f)));

        /// <summary>The one table every stage had until now.</summary>
        public static readonly PhysicsBoard Usual = new PhysicsBoard(PhysicsView.Mid, 0f, 0f, PhysicsView.TableWidth, PhysicsView.TableDepth);

        public static readonly IReadOnlyList<PhysicsBoard> One = new[] { Usual };

        /// <summary>Whether a point (x, z) lies over the top, by more than <paramref name="inside"/> cells from its edges.</summary>
        public bool Over(float x, float z, float inside = 0f)
        {
            float cos = (float)Math.Cos(Turn), sin = (float)Math.Sin(Turn), dx = x - X, dz = z - Z;
            return Math.Abs((dx * cos) - (dz * sin)) <= (Width / 2f) - inside && Math.Abs((dx * sin) + (dz * cos)) <= (Depth / 2f) - inside;
        }
    }
}
