using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>What a physics item is made of: its class, its knock threshold and how it breaks (or lands) follow from it.</summary>
    public enum PhysicsMaterial
    {
        Glass,
        Porcelain,
        Fruit,
        Clay,
        Wood,
        Tin,
        Rubber,
        Wool,

        /// <summary>The garden wall's mossy stone: scaffolding and the boulder, which nothing breaks.</summary>
        Moss,
    }

    /// <summary>
    /// The four classes the player reads from an item's material (the owner's decision of 2026-12-14, plan §4.6): it pops at one
    /// hit (glass, porcelain, fruit), cracks first and breaks at the second (clay, wood), never breaks and must be shoved off the
    /// table (tin, rubber, wool), or is mossy stone (the scaffolding and the boulder: never breaks, heavy, shoved off too). A stage
    /// is clear when nothing at all is left on the table.
    /// </summary>
    public enum PhysicsClass
    {
        Pops,
        Cracks,
        Shoves,
        Moss,
    }

    /// <summary>
    /// How an item falls: stands firm, tips over (tall or top-heavy), rolls (round), slides (flat), bridges two towers (a plank
    /// or a slab), bounces (rubber), or crushes what it lands on (the boulder).
    /// </summary>
    public enum PhysicsFall
    {
        Stable,
        Tippy,
        Roller,
        Slider,
        Beam,
        Bouncer,
        Crusher,
    }

    /// <summary>
    /// How an item ends, for its debris and sound: glass and porcelain shatter, fruit splats, clay crumbles, wood splinters; what
    /// never breaks only lands on the floor in front of the table: tin clanks, rubber bounces, wool flops, stone thuds.
    /// </summary>
    public enum PhysicsBreak
    {
        Shatter,
        Splat,
        Crumble,
        Splinter,
        Clank,
        Bounce,
        Flop,
        Thud,
    }

    /// <summary>
    /// An item's collider, around its box's middle (the body's origin): a box, a box with cut corners, a trapezoid standing on its
    /// narrow foot, a circle, a bottle (a body with a narrow neck), a house (a body under a wider roof), a watering can (a body
    /// with a spout rising to one side), a boot (a shaft over a long sole).
    /// </summary>
    public enum PhysicsShape
    {
        Box,
        Chamfer,
        Trapezoid,
        Circle,
        Bottle,
        House,
        Spout,
        Boot,
    }

    /// <summary>The twenty things the owner approved on 2026-12-14 (plan §4.6), grouped by class.</summary>
    public enum PhysicsItemKind
    {
        Jar,
        Bottle,
        Cup,
        Plate,
        Vase,
        Apple,
        Pot,
        HoneyPot,
        Crate,
        Plank,
        Birdhouse,
        Keg,
        Can,
        WateringCan,
        Ball,
        Yarn,
        Boot,
        Slab,
        Post,
        Boulder,
    }

    /// <summary>
    /// One kind of item: its code in a stage's rows, material, collider, size and the numbers its body uses. Sizes are in cells
    /// (a table column is one cell), the box the drawing fills; a plank's and a slab's width come from their row.
    /// </summary>
    public sealed class PhysicsItemSpec
    {
        public PhysicsItemSpec(PhysicsItemKind kind, char code, PhysicsMaterial material, PhysicsShape shape, PhysicsFall fall,
            float width, float height, float detail, float density, float friction, float restitution, float angularDamping)
        {
            Kind = kind;
            Code = code;
            Material = material;
            Shape = shape;
            Fall = fall;
            Width = width;
            Height = height;
            Detail = detail;
            Density = density;
            Friction = friction;
            Restitution = restitution;
            AngularDamping = angularDamping;
        }

        public PhysicsItemKind Kind { get; }

        /// <summary>The character that stands for it in a stage's rows.</summary>
        public char Code { get; }

        public PhysicsMaterial Material { get; }

        public PhysicsShape Shape { get; }

        public PhysicsFall Fall { get; }

        /// <summary>The item's box, in cells: its widest extent and its height (a circle's diameter both).</summary>
        public float Width { get; }

        public float Height { get; }

        /// <summary>
        /// The shape's one more number: a trapezoid's foot width, a chamfer's cut, a bottle's neck width (its neck is
        /// <see cref="PhysicsItems.NeckShare"/> of its height), a house's body width (its roof <see cref="PhysicsItems.RoofShare"/>
        /// of its height), a watering can's body width, a boot's shaft width (its sole <see cref="PhysicsItems.SoleShare"/> of its
        /// height); 0 for the others.
        /// </summary>
        public float Detail { get; }

        public float Density { get; }

        public float Friction { get; }

        public float Restitution { get; }

        /// <summary>
        /// How fast its spin dies away: a round item's speed halves in about 2 / this seconds as it rolls (its spin's damping
        /// reaches its roll through friction), so it rolls off an end or stops within a second or two, never for ever.
        /// </summary>
        public float AngularDamping { get; }

        public PhysicsClass Class => PhysicsItems.ClassOf(Material);

        /// <summary>The hits it takes to break: one for what pops, two for what cracks; 0: it never breaks (shove it off).</summary>
        public int Hits => Class switch
        {
            PhysicsClass.Pops => 1,
            PhysicsClass.Cracks => 2,
            _ => 0,
        };

        public bool Breakable => Hits > 0;

        public PhysicsBreak Break => PhysicsItems.BreakOf(Material);

        /// <summary>The knock (the speed an impact takes away from it, cells a second) that costs it one hit; infinity: knocks never do.</summary>
        public float Threshold => PhysicsItems.ThresholdOf(Material);

        /// <summary>Whether a run of its code in a row is one item over those columns (a plank, a slab).</summary>
        public bool Spans => Kind == PhysicsItemKind.Plank || Kind == PhysicsItemKind.Slab;
    }

    /// <summary>One item where a stage puts it: its kind, middle (cells; x along the table, y up from its top) and width (a plank's comes from its row).</summary>
    public readonly struct PhysicsPlacement
    {
        public PhysicsPlacement(PhysicsItemKind kind, float x, float y, float width, float height)
        {
            Kind = kind;
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public PhysicsItemKind Kind { get; }

        public float X { get; }

        public float Y { get; }

        public float Width { get; }

        public float Height { get; }

        public float Top => Y + (Height / 2f);
    }

    /// <summary>
    /// One stage of the physics slingshot: its rows on the table, top row first, one character a column
    /// (<see cref="PhysicsItems.ByCode"/>; a dot or a space is empty, a run of <c>=</c> one plank over its columns), and its reward, the
    /// same as the precomputed version's stage of the same number.
    /// </summary>
    public sealed class PhysicsStage
    {
        public PhysicsStage(string[] rows, SlingshotStage reward)
        {
            Rows = rows;
            Reward = reward;
        }

        public string[] Rows { get; }

        /// <summary>The reward (the precomputed version's stage of the same number: its reward, amount and booster).</summary>
        public SlingshotStage Reward { get; }
    }

    /// <summary>
    /// The physics slingshot's items and stages (the owner's decisions of 2026-12-13 and 2026-12-14, plan §4.5–4.6: twenty
    /// objects in four classes read from their material, no hit counters, the goal an empty table), engine-free: the game
    /// builds its bodies from them, the page draws them.
    /// </summary>
    public static class PhysicsItems
    {
        /// <summary>The table's columns: a stage's row has this many characters.</summary>
        public const int TableColumns = 7;

        /// <summary>A bottle's neck, a house's roof and a boot's sole, as shares of their height.</summary>
        public const float NeckShare = 0.38f, RoofShare = 0.38f, SoleShare = 0.31f;

        /// <summary>A watering can's body, as a share of its height (its spout rises to the top).</summary>
        public const float SpoutBodyShare = 0.74f;

        /// <summary>A plank's and a slab's height, and the gap at each end of a run (so runs side by side do not touch).</summary>
        public const float PlankHeight = 0.18f, SlabHeight = 0.42f, PlankInset = 0.04f;

        /// <summary>The gap left between stacked items when a stage is placed (they settle onto each other before the first shot).</summary>
        public const float StackGap = 0.004f;

        private static readonly PhysicsItemSpec[] Specs =
        {
            // kind, code, material, shape, fall, width, height, detail, density, friction, restitution, angular damping
            // (plan §4.6's table: mass = density x the collider's area in cells squared; the mossy stone's angular damping is 3,
            // not the table's 0.4-0.5, so a struck slab or boulder tilts and slides like heavy stone rather than cartwheeling).
            new PhysicsItemSpec(PhysicsItemKind.Jar, 'g', PhysicsMaterial.Glass, PhysicsShape.Chamfer, PhysicsFall.Stable, 0.64f, 0.78f, 0.08f, 1.2f, 0.45f, 0.05f, 0.3f),
            new PhysicsItemSpec(PhysicsItemKind.Bottle, 'b', PhysicsMaterial.Glass, PhysicsShape.Bottle, PhysicsFall.Tippy, 0.38f, 1.14f, 0.17f, 1.5f, 0.35f, 0.05f, 0.2f),
            new PhysicsItemSpec(PhysicsItemKind.Cup, 'u', PhysicsMaterial.Porcelain, PhysicsShape.Trapezoid, PhysicsFall.Stable, 0.56f, 0.44f, 0.36f, 1.7f, 0.4f, 0.05f, 0.3f),
            new PhysicsItemSpec(PhysicsItemKind.Plate, 'p', PhysicsMaterial.Porcelain, PhysicsShape.Box, PhysicsFall.Slider, 0.96f, 0.14f, 0f, 1.8f, 0.25f, 0.05f, 0.3f),
            new PhysicsItemSpec(PhysicsItemKind.Vase, 'v', PhysicsMaterial.Porcelain, PhysicsShape.Trapezoid, PhysicsFall.Tippy, 0.46f, 0.86f, 0.26f, 1.1f, 0.4f, 0.05f, 0.25f),
            new PhysicsItemSpec(PhysicsItemKind.Apple, 'a', PhysicsMaterial.Fruit, PhysicsShape.Circle, PhysicsFall.Roller, 0.46f, 0.46f, 0f, 2f, 0.5f, 0.2f, 2f),
            new PhysicsItemSpec(PhysicsItemKind.Pot, 'c', PhysicsMaterial.Clay, PhysicsShape.Trapezoid, PhysicsFall.Stable, 0.74f, 0.72f, 0.46f, 1.6f, 0.7f, 0.02f, 0.3f),
            new PhysicsItemSpec(PhysicsItemKind.HoneyPot, 'h', PhysicsMaterial.Clay, PhysicsShape.Circle, PhysicsFall.Roller, 0.72f, 0.72f, 0f, 1.7f, 0.6f, 0.03f, 1.8f),
            new PhysicsItemSpec(PhysicsItemKind.Crate, 'w', PhysicsMaterial.Wood, PhysicsShape.Box, PhysicsFall.Stable, 0.84f, 0.76f, 0f, 1.2f, 0.75f, 0.05f, 0.3f),
            new PhysicsItemSpec(PhysicsItemKind.Plank, '=', PhysicsMaterial.Wood, PhysicsShape.Box, PhysicsFall.Beam, 1f, PlankHeight, 0f, 1f, 0.6f, 0.05f, 0.3f),
            new PhysicsItemSpec(PhysicsItemKind.Birdhouse, 'n', PhysicsMaterial.Wood, PhysicsShape.House, PhysicsFall.Tippy, 0.82f, 0.9f, 0.64f, 1f, 0.65f, 0.05f, 0.3f),
            new PhysicsItemSpec(PhysicsItemKind.Keg, 'r', PhysicsMaterial.Wood, PhysicsShape.Circle, PhysicsFall.Roller, 0.8f, 0.8f, 0f, 1.6f, 0.6f, 0.05f, 2f),
            new PhysicsItemSpec(PhysicsItemKind.Can, 't', PhysicsMaterial.Tin, PhysicsShape.Chamfer, PhysicsFall.Bouncer, 0.44f, 0.58f, 0.05f, 1.4f, 0.3f, 0.3f, 0.3f),
            new PhysicsItemSpec(PhysicsItemKind.WateringCan, 'l', PhysicsMaterial.Tin, PhysicsShape.Spout, PhysicsFall.Tippy, 0.96f, 0.7f, 0.58f, 1.2f, 0.4f, 0.15f, 0.4f),
            new PhysicsItemSpec(PhysicsItemKind.Ball, 'm', PhysicsMaterial.Rubber, PhysicsShape.Circle, PhysicsFall.Bouncer, 0.48f, 0.48f, 0f, 1.4f, 0.8f, 0.45f, 1f),
            new PhysicsItemSpec(PhysicsItemKind.Yarn, 'y', PhysicsMaterial.Wool, PhysicsShape.Circle, PhysicsFall.Roller, 0.52f, 0.52f, 0f, 1f, 1f, 0f, 1.6f),
            new PhysicsItemSpec(PhysicsItemKind.Boot, 's', PhysicsMaterial.Rubber, PhysicsShape.Boot, PhysicsFall.Tippy, 0.66f, 0.84f, 0.38f, 1.2f, 1f, 0.25f, 0.4f),
            new PhysicsItemSpec(PhysicsItemKind.Slab, '#', PhysicsMaterial.Moss, PhysicsShape.Chamfer, PhysicsFall.Beam, 1f, SlabHeight, 0.06f, 3f, 0.9f, 0f, 3f),
            new PhysicsItemSpec(PhysicsItemKind.Post, '|', PhysicsMaterial.Moss, PhysicsShape.Chamfer, PhysicsFall.Tippy, 0.42f, 1.26f, 0.06f, 3f, 0.9f, 0f, 3f),
            new PhysicsItemSpec(PhysicsItemKind.Boulder, 'o', PhysicsMaterial.Moss, PhysicsShape.Chamfer, PhysicsFall.Crusher, 0.86f, 0.6f, 0.12f, 3.2f, 0.9f, 0f, 3f),
        };

        /// <summary>Every kind, in the enum's order.</summary>
        public static IReadOnlyList<PhysicsItemSpec> All => Specs;

        public static PhysicsItemSpec Of(PhysicsItemKind kind) => Specs[(int)kind];

        /// <summary>The kind a stage's character stands for (null: a space or a dot, nothing there).</summary>
        public static PhysicsItemSpec? ByCode(char code)
        {
            if (code == ' ' || code == '.')
            {
                return null;
            }

            foreach (PhysicsItemSpec spec in Specs)
            {
                if (spec.Code == code)
                {
                    return spec;
                }
            }

            throw new ArgumentException("no physics item has the code '" + code + "'");
        }

        public static PhysicsClass ClassOf(PhysicsMaterial material) => material switch
        {
            PhysicsMaterial.Glass => PhysicsClass.Pops,
            PhysicsMaterial.Porcelain => PhysicsClass.Pops,
            PhysicsMaterial.Fruit => PhysicsClass.Pops,
            PhysicsMaterial.Clay => PhysicsClass.Cracks,
            PhysicsMaterial.Wood => PhysicsClass.Cracks,
            PhysicsMaterial.Moss => PhysicsClass.Moss,
            _ => PhysicsClass.Shoves,
        };

        public static PhysicsBreak BreakOf(PhysicsMaterial material) => material switch
        {
            PhysicsMaterial.Glass => PhysicsBreak.Shatter,
            PhysicsMaterial.Porcelain => PhysicsBreak.Shatter,
            PhysicsMaterial.Fruit => PhysicsBreak.Splat,
            PhysicsMaterial.Clay => PhysicsBreak.Crumble,
            PhysicsMaterial.Wood => PhysicsBreak.Splinter,
            PhysicsMaterial.Tin => PhysicsBreak.Clank,
            PhysicsMaterial.Rubber => PhysicsBreak.Bounce,
            PhysicsMaterial.Wool => PhysicsBreak.Flop,
            _ => PhysicsBreak.Thud,
        };

        /// <summary>
        /// The knock that costs an item of <paramref name="material"/> one hit (see <see cref="PhysicsItemSpec.Threshold"/>; at
        /// gravity 6 a fall of h cells lands at about √(12h)): glass and porcelain at a fall of a third of a cell or a topple,
        /// fruit a little more, clay at a fall off a shelf (about a cell), wood only at a heavy landing; never what does not break.
        /// </summary>
        public static float ThresholdOf(PhysicsMaterial material) => material switch
        {
            PhysicsMaterial.Glass => 2f,
            PhysicsMaterial.Porcelain => 2f,
            PhysicsMaterial.Fruit => 2.4f,
            PhysicsMaterial.Clay => 3.4f,
            PhysicsMaterial.Wood => 5.5f,
            _ => float.PositiveInfinity,
        };

        /// <summary>
        /// Where a stage puts its items: the rows read bottom first, each item in the middle of its column (a run of <c>=</c>
        /// one plank, of <c>#</c> one slab, over its columns), standing on the highest thing already placed under it, or on the
        /// table (y = 0).
        /// </summary>
        public static List<PhysicsPlacement> Place(string[] rows)
        {
            var placed = new List<PhysicsPlacement>();
            for (int r = rows.Length - 1; r >= 0; r--)
            {
                string row = rows[r];
                if (row.Length > TableColumns)
                {
                    throw new ArgumentException("a row is wider than the table: \"" + row + "\"");
                }

                int c = 0;
                while (c < row.Length)
                {
                    PhysicsItemSpec? spec = ByCode(row[c]);
                    if (spec == null)
                    {
                        c++;
                        continue;
                    }

                    float left, right;
                    if (spec.Spans)
                    {
                        int end = c;
                        while (end + 1 < row.Length && row[end + 1] == spec.Code)
                        {
                            end++;
                        }

                        left = c + PlankInset;
                        right = end + 1 - PlankInset;
                        c = end + 1;
                    }
                    else
                    {
                        float middle = c + 0.5f;
                        left = middle - (spec.Width / 2f);
                        right = middle + (spec.Width / 2f);
                        c++;
                    }

                    float floor = 0f;
                    foreach (PhysicsPlacement under in placed)
                    {
                        if (under.X + (under.Width / 2f) > left + 0.02f && under.X - (under.Width / 2f) < right - 0.02f)
                        {
                            floor = Math.Max(floor, under.Top + StackGap);
                        }
                    }

                    float width = right - left;
                    placed.Add(new PhysicsPlacement(spec.Kind, (left + right) / 2f, floor + (spec.Height / 2f), width, spec.Height));
                }
            }

            return placed;
        }

        /// <summary>
        /// The six stages (the "edges" design of 2026-12-14): everything stands near an end of the table, so a strike sends it
        /// outwards and off (the acorn comes from under the table's middle); the middle stays clear or low. Each stage is a stack
        /// on each end column, a mossy post or the boulder at its foot (the rollers and the boot of stages 4 and 5 wait low on the
        /// table by them), so a strike on the foot knocks the whole stack over the end or out from under its load, and glass and
        /// porcelain over it shatter where they land; what never breaks (and the cracked) lands near the end, where one more
        /// strike knocks it off. One new class a stage (plan §4.6): glass and mossy stone, then porcelain and clay, the first tin
        /// can, crate and plank, everything that rolls, the boulder, birdhouse, watering can and boot, and all of them together.
        /// Rows top first, a dot an empty cell; no stack is over five items, so nothing leans when placed.
        /// </summary>
        public static readonly IReadOnlyList<PhysicsStage> Stages = new[]
        {
            // 1. Two garden posts: two jars under a mossy slab on the left one (when the post goes, the slab crushes the jars and
            // lands by the end, where a last strike pushes it off); a slab, a second post and a jar on the right one.
            new PhysicsStage(new[] { "#.....g", "g.....|", "g.....#", "|.....|" }, SlingshotGame.Stages[0]),

            // 2. A jar, a cup and a flower pot on a slab on a post; a jar, a plate and a bottle on a slab on a post.
            new PhysicsStage(new[] { "c.....b", "u.....p", "g.....g", "#.....#", "|.....|" }, SlingshotGame.Stages[1]),

            // 3. A plank shelf on a post with a tin can, a plate and a vase on it; a crate on a slab with a jar and a cup on it.
            new PhysicsStage(new[] { "v.....u", "p.....g", "t.....w", "=.....#", "|.....|" }, SlingshotGame.Stages[2]),

            // 4. A ball and a ball of yarn on the posts at the ends, a keg and a honey pot on the table by them, an apple on a jar.
            new PhysicsStage(new[] { "m.a...y", "|rg..h|" }, SlingshotGame.Stages[3]),

            // 5. A birdhouse on a jar and a plate over the boulder, a watering can on a slab on a post, a boot on the table.
            new PhysicsStage(new[] { "n......", "p.....l", "g.....#", "o...s.|" }, SlingshotGame.Stages[4]),

            // 6. Everything: a post, a flower pot, a crate, a jar and a ball of yarn; the boulder, a tin can, a plate, a cup and an apple.
            new PhysicsStage(new[] { "y.....a", "g.....u", "w.....p", "c.....t", "|.....o" }, SlingshotGame.Stages[5]),
        };
    }
}
