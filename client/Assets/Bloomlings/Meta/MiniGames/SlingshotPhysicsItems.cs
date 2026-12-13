using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>What a physics item is made of: its strength, its weight and how it breaks follow from it.</summary>
    public enum PhysicsMaterial
    {
        Glass,
        Porcelain,
        Clay,
        Wood,
        Tin,
        Stone,
        Fruit,

        /// <summary>The garden wall's mossy stone: the table's scaffolding, which nothing breaks.</summary>
        Masonry,
    }

    /// <summary>
    /// How much an item takes: fragile breaks at the first knock, brittle cracks first, sturdy holds all but hard knocks, tough
    /// never breaks from knocks (only the acorn dents it, or it falls off), heavy is hard to break and crushes what it lands on,
    /// unbreakable is the scaffolding (it holds the targets up; the stage is clear without it).
    /// </summary>
    public enum PhysicsStrength
    {
        Fragile,
        Brittle,
        Sturdy,
        Tough,
        Heavy,
        Unbreakable,
    }

    /// <summary>How an item falls: stands firm, tips over (tall and narrow), rolls (round), slides (flat), or bridges two towers (a plank).</summary>
    public enum PhysicsFall
    {
        Stable,
        Tippy,
        Roller,
        Slider,
        Beam,
    }

    /// <summary>How an item breaks, for its debris and sound: shatters (glass, porcelain), crumbles (clay, stone), splinters (wood), dents (tin) or splats (fruit).</summary>
    public enum PhysicsBreak
    {
        Shatter,
        Crumble,
        Splinter,
        Dent,
        Splat,
    }

    /// <summary>
    /// An item's collider, around its box's middle (the body's origin): a box, a box with cut corners, a trapezoid standing on
    /// its narrow foot, a circle, a triangle on its base, or a bottle (a body with a narrow neck on top).
    /// </summary>
    public enum PhysicsShape
    {
        Box,
        Chamfer,
        Trapezoid,
        Circle,
        Triangle,
        Bottle,
    }

    /// <summary>Everything that stands on the physics slingshot's table.</summary>
    public enum PhysicsItemKind
    {
        Jar,
        Bottle,
        Cup,
        Plate,
        Pot,
        Jug,
        Crate,
        Plank,
        Wedge,
        Barrel,
        Can,
        Stone,
        Apple,

        /// <summary>A mossy stone slab over its run of columns (scaffolding).</summary>
        Slab,

        /// <summary>A mossy stone post, tall and narrow (scaffolding).</summary>
        Post,
    }

    /// <summary>
    /// One kind of item: its code in a stage's rows, material, collider, size, hits, and the numbers its body and its breaking
    /// use. Sizes are in cells (a table column is one cell), the box the drawing fills; a plank's width comes from its row.
    /// </summary>
    public sealed class PhysicsItemSpec
    {
        public PhysicsItemSpec(PhysicsItemKind kind, char code, PhysicsMaterial material, PhysicsShape shape, PhysicsFall fall,
            float width, float height, float detail, int hp, float density, float friction, float restitution, float angularDamping)
        {
            Kind = kind;
            Code = code;
            Material = material;
            Shape = shape;
            Fall = fall;
            Width = width;
            Height = height;
            Detail = detail;
            Hp = hp;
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
        /// <see cref="PhysicsItems.NeckShare"/> of its height); 0 for the others.
        /// </summary>
        public float Detail { get; }

        /// <summary>The hits it takes to break (the acorn's hit takes one; a knock over its threshold takes one).</summary>
        public int Hp { get; }

        public float Density { get; }

        public float Friction { get; }

        public float Restitution { get; }

        /// <summary>
        /// How fast its spin dies away: a round item's speed halves in about 2 / this seconds as it rolls (its spin's damping
        /// reaches its roll through friction), so it rolls off an end or stops within a second or two, never for ever.
        /// </summary>
        public float AngularDamping { get; }

        public PhysicsStrength Strength => PhysicsItems.StrengthOf(Material);

        /// <summary>Whether the stage needs it gone: every item but the scaffolding, which holds the targets up and never breaks.</summary>
        public bool Target => Strength != PhysicsStrength.Unbreakable;

        /// <summary>Whether a run of its code in a row is one item over those columns (a plank, a slab).</summary>
        public bool Spans => Kind == PhysicsItemKind.Plank || Kind == PhysicsItemKind.Slab;

        public PhysicsBreak Break => PhysicsItems.BreakOf(Material);

        /// <summary>The knock (the speed an impact takes away from it, cells a second) that costs it one hit; infinity: knocks never do.</summary>
        public float Threshold => PhysicsItems.ThresholdOf(Material);

        /// <summary>The speed its break throws its neighbours with (cells a second), away from it.</summary>
        public float Burst => PhysicsItems.BurstOf(Material);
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
    /// The physics slingshot's items and stages (the owner's ask of 2026-12-13: more items, classed by how strong they are, how
    /// they fall and how they break; one table with things stacked on it), engine-free: the game builds its bodies from them,
    /// the page draws them.
    /// </summary>
    public static class PhysicsItems
    {
        /// <summary>The table's columns: a stage's row has this many characters.</summary>
        public const int TableColumns = 7;

        /// <summary>A bottle's neck, as a share of its height.</summary>
        public const float NeckShare = 0.38f;

        /// <summary>A plank's and a slab's height, and the gap at each end of a run (so runs side by side do not touch).</summary>
        public const float PlankHeight = 0.18f, SlabHeight = 0.42f, PlankInset = 0.04f;

        /// <summary>The gap left between stacked items when a stage is placed (they settle onto each other before the first shot).</summary>
        public const float StackGap = 0.004f;

        private static readonly PhysicsItemSpec[] Specs =
        {
            // kind, code, material, shape, fall, width, height, detail, hp, density, friction, restitution, angular damping
            new PhysicsItemSpec(PhysicsItemKind.Jar, 'g', PhysicsMaterial.Glass, PhysicsShape.Chamfer, PhysicsFall.Stable, 0.66f, 0.84f, 0.1f, 1, 1f, 0.4f, 0.05f, 0.2f),
            new PhysicsItemSpec(PhysicsItemKind.Bottle, 'b', PhysicsMaterial.Glass, PhysicsShape.Bottle, PhysicsFall.Tippy, 0.4f, 1.16f, 0.18f, 1, 1f, 0.35f, 0.05f, 0.2f),
            new PhysicsItemSpec(PhysicsItemKind.Cup, 'u', PhysicsMaterial.Porcelain, PhysicsShape.Trapezoid, PhysicsFall.Stable, 0.56f, 0.46f, 0.38f, 1, 0.9f, 0.4f, 0.05f, 0.2f),
            new PhysicsItemSpec(PhysicsItemKind.Plate, 'p', PhysicsMaterial.Porcelain, PhysicsShape.Box, PhysicsFall.Slider, 0.96f, 0.14f, 0f, 1, 0.9f, 0.3f, 0.05f, 0.2f),
            new PhysicsItemSpec(PhysicsItemKind.Pot, 'c', PhysicsMaterial.Clay, PhysicsShape.Trapezoid, PhysicsFall.Stable, 0.74f, 0.84f, 0.46f, 2, 1.6f, 0.65f, 0.02f, 0.2f),
            new PhysicsItemSpec(PhysicsItemKind.Jug, 'o', PhysicsMaterial.Clay, PhysicsShape.Circle, PhysicsFall.Roller, 0.74f, 0.74f, 0f, 2, 1.6f, 0.6f, 0.04f, 2.5f),
            new PhysicsItemSpec(PhysicsItemKind.Crate, 'w', PhysicsMaterial.Wood, PhysicsShape.Box, PhysicsFall.Stable, 0.84f, 0.84f, 0f, 3, 1.6f, 0.7f, 0.06f, 0.2f),
            new PhysicsItemSpec(PhysicsItemKind.Plank, '=', PhysicsMaterial.Wood, PhysicsShape.Box, PhysicsFall.Beam, 1f, PlankHeight, 0f, 2, 1.2f, 0.6f, 0.06f, 0.2f),
            new PhysicsItemSpec(PhysicsItemKind.Wedge, '^', PhysicsMaterial.Wood, PhysicsShape.Triangle, PhysicsFall.Tippy, 0.9f, 0.6f, 0f, 2, 1.2f, 0.7f, 0.06f, 0.2f),
            new PhysicsItemSpec(PhysicsItemKind.Barrel, 'r', PhysicsMaterial.Wood, PhysicsShape.Circle, PhysicsFall.Roller, 0.8f, 0.8f, 0f, 3, 1.6f, 0.6f, 0.06f, 2.5f),
            new PhysicsItemSpec(PhysicsItemKind.Can, 't', PhysicsMaterial.Tin, PhysicsShape.Box, PhysicsFall.Tippy, 0.46f, 0.62f, 0f, 2, 0.7f, 0.3f, 0.35f, 0.2f),
            new PhysicsItemSpec(PhysicsItemKind.Stone, 's', PhysicsMaterial.Stone, PhysicsShape.Chamfer, PhysicsFall.Stable, 0.86f, 0.56f, 0.12f, 3, 4f, 0.8f, 0f, 0.2f),
            new PhysicsItemSpec(PhysicsItemKind.Apple, 'a', PhysicsMaterial.Fruit, PhysicsShape.Circle, PhysicsFall.Roller, 0.46f, 0.46f, 0f, 1, 0.9f, 0.5f, 0.25f, 2f),
            new PhysicsItemSpec(PhysicsItemKind.Slab, '#', PhysicsMaterial.Masonry, PhysicsShape.Chamfer, PhysicsFall.Beam, 1f, SlabHeight, 0.06f, 1, 2.6f, 0.8f, 0f, 0.3f),
            new PhysicsItemSpec(PhysicsItemKind.Post, '|', PhysicsMaterial.Masonry, PhysicsShape.Chamfer, PhysicsFall.Tippy, 0.42f, 1.26f, 0.06f, 1, 2.6f, 0.8f, 0f, 0.3f),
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

        public static PhysicsStrength StrengthOf(PhysicsMaterial material) => material switch
        {
            PhysicsMaterial.Glass => PhysicsStrength.Fragile,
            PhysicsMaterial.Porcelain => PhysicsStrength.Fragile,
            PhysicsMaterial.Fruit => PhysicsStrength.Fragile,
            PhysicsMaterial.Clay => PhysicsStrength.Brittle,
            PhysicsMaterial.Wood => PhysicsStrength.Sturdy,
            PhysicsMaterial.Tin => PhysicsStrength.Tough,
            PhysicsMaterial.Stone => PhysicsStrength.Heavy,
            _ => PhysicsStrength.Unbreakable,
        };

        public static PhysicsBreak BreakOf(PhysicsMaterial material) => material switch
        {
            PhysicsMaterial.Glass => PhysicsBreak.Shatter,
            PhysicsMaterial.Porcelain => PhysicsBreak.Shatter,
            PhysicsMaterial.Clay => PhysicsBreak.Crumble,
            PhysicsMaterial.Stone => PhysicsBreak.Crumble,
            PhysicsMaterial.Masonry => PhysicsBreak.Crumble,
            PhysicsMaterial.Wood => PhysicsBreak.Splinter,
            PhysicsMaterial.Tin => PhysicsBreak.Dent,
            _ => PhysicsBreak.Splat,
        };

        /// <summary>The knock that costs an item of <paramref name="material"/> one hit (see <see cref="PhysicsItemSpec.Threshold"/>).</summary>
        public static float ThresholdOf(PhysicsMaterial material) => material switch
        {
            PhysicsMaterial.Glass => 2f,
            PhysicsMaterial.Porcelain => 2.2f,
            PhysicsMaterial.Fruit => 2.6f,
            PhysicsMaterial.Clay => 3.4f,
            PhysicsMaterial.Wood => 5f,
            PhysicsMaterial.Stone => 7.5f,
            _ => float.PositiveInfinity,
        };

        /// <summary>The speed an item of <paramref name="material"/> throws its neighbours with as it breaks (see <see cref="PhysicsItemSpec.Burst"/>).</summary>
        public static float BurstOf(PhysicsMaterial material) => material switch
        {
            PhysicsMaterial.Glass => 2f,
            PhysicsMaterial.Porcelain => 1.8f,
            PhysicsMaterial.Fruit => 1f,
            PhysicsMaterial.Clay => 1.2f,
            PhysicsMaterial.Wood => 0.8f,
            PhysicsMaterial.Stone => 0.6f,
            _ => 0f,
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
        /// The six stages, one new thing on each (the owner's pacing): glass, then clay and porcelain, then planks and crates,
        /// then rollers and tin, then stone and wedges, then everything. Each is a little building that one good hit at a key
        /// support brings down, growing from 10 items to 16 (the "structures" design of 2026-12-13, chosen over a cluttered
        /// table for its chains and its steadier numbers). A dot is an empty cell. The middle column, right over the pouch, is
        /// the lobs' lane: an item there blocks every lob. Balance (tools/slingshot-physics): a new player's bot takes about
        /// 5, 5, 6, 7, 7 and 7.5 acorns, 37 in all. Rewards are the precomputed version's.
        /// </summary>
        public static readonly IReadOnlyList<PhysicsStage> Stages = new[]
        {
            // Twin glass towers, bottles on top, an empty street between them: a shot at a foot drops the tower, a lob
            // comes down on a top.
            new PhysicsStage(new[]
            {
                ".b...b.",
                ".gb.bg.",
                ".gg.gg.",
            }, SlingshotGame.Stages[0]),

            // Two pottery towers (pot, plate, pot, cup) with glass-and-cup steps: the foot pot cracks, the plate
            // shatters, the pot over it topples.
            new PhysicsStage(new[]
            {
                ".u...u.",
                ".c...c.",
                ".pu.up.",
                ".cg.gc.",
            }, SlingshotGame.Stages[1]),

            // A gate: crate pillars on glass under a plank lintel with bottles and a cup on it, a crate hut with a cup at
            // each side; break a pillar's jar and the lintel comes down.
            new PhysicsStage(new[]
            {
                "..bub..",
                ".=====.",
                "uw...wu",
                "wg.b.gw",
            }, SlingshotGame.Stages[2]),

            // A fairground stall: a pyramid of tin cans and two planks over a cup, a plate and a cup, a barrel on top, a
            // jug and an apple at its sides; a can goes after two acorn hits, or when it is knocked off the table.
            new PhysicsStage(new[]
            {
                "...r...",
                "..===..",
                "o.t.t.a",
                ".=====.",
                "gtuputc",
            }, SlingshotGame.Stages[3]),

            // A keystone: a stone with a wedge roof between two cups on a lintel resting on three cups; break a pillar and
            // the stone crashes down through them.
            new PhysicsStage(new[]
            {
                "...^...",
                "..usu..",
                ".=====.",
                "^u.u.ut",
                "ww.g.gw",
            }, SlingshotGame.Stages[4]),

            // A castle gate with everything: a stone and a wedge on a lintel between a barrel and a jug, held by two glass
            // towers; a plate, a bottle and a cup under the arch, a stone and a crate at the sides.
            new PhysicsStage(new[]
            {
                "...^...",
                "a.rso.t",
                ".=====.",
                ".g...g.",
                "scpbugw",
            }, SlingshotGame.Stages[5]),
        };
    }
}
