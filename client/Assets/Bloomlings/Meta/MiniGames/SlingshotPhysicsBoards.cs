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
