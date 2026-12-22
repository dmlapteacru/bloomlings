using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The review of the laid table's things (<c>--slingshot-table &lt;out.png&gt;</c>): every look of every kind of
    /// <see cref="SlingshotFormsTable"/> upright (plain, with what only an open one holds, hit), and three trial tables packed with
    /// them over the owner's fair, at the game's size and twice it (<c>&lt;out&gt;-1.png</c>…); with a kind's looks checked against
    /// its colliders (what stands out of them, what falls short of them).
    /// </summary>
    internal static class SlingshotFormsGallery
    {
        private static readonly PhysicsItemKind[] Kinds =
        {
            PhysicsItemKind.Jar, PhysicsItemKind.Bottle, PhysicsItemKind.Cup, PhysicsItemKind.Plate, PhysicsItemKind.Vase, PhysicsItemKind.Apple, PhysicsItemKind.Pot, PhysicsItemKind.HoneyPot, PhysicsItemKind.WateringCan, PhysicsItemKind.Can,
        };

        public static int Run(string output)
        {
            Looks(output);
            string stem = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(output))!, Path.GetFileNameWithoutExtension(output));
            PhysicsPiece[][] tables = Tables();
            for (int t = 0; t < tables.Length; t++)
            {
                Table(tables[t], t * 2, stem + "-" + (t + 1) + ".png");
            }

            Breaks(stem + "-breaks.png");
            return Bounds() ? 0 : 1;
        }

        // ---- Every look ----

        private static void Looks(string output)
        {
            const float Cell = 260f, Wide = 1.3f * Cell;
            const int Columns = 12;
            using var p = new SkiaPainter((int)(Columns * Wide) + 20, (int)(Kinds.Length * 1.72f * Cell) + 60, new Insets(0, 0));
            p.BeginFrame();
            p.FillRoundGradient(new Box(0f, 0f, p.Width, p.Height), 0f, C.CreamTop, C.WoodLight.Mix(C.CreamFace, 0.5f));
            VolumeRenderer r = SlingshotPhysicsVolumeArt.NewRenderer();
            float y = 0f;
            foreach (PhysicsItemKind kind in Kinds)
            {
                y += 1.72f * Cell;
                List<VolumeItem> items = Every(kind).Take(Columns).ToList();
                for (int i = 0; i < items.Count; i++)
                {
                    r.Begin();
                    r.Add(items[i]);
                    SlingshotPhysicsVolumeArt.Paint(p, r.Build(), new VolumeViewport(10f + ((i + 0.5f) * Wide), y, Cell));
                }
            }

            File.WriteAllBytes(output, p.Png());
            Console.WriteLine(output);
        }

        /// <summary>A kind in all its looks, its foot at height 0.</summary>
        private static IEnumerable<VolumeItem> Every(PhysicsItemKind kind)
        {
            VolumeItem On(int design, float span = 0f) => VolumeItem.Resting(kind, PhysicsPose.Upright, 0f, 0f, 0f, span, design);
            if (kind == PhysicsItemKind.Jar)
            {
                for (int d = 0; d < 8; d++)
                {
                    yield return On(SlingshotPhysicsSkins.Design(d < 4 ? SlingshotTheme.Spring : SlingshotTheme.Valentine, d % 4, d % 2 == 1), d % 4 == 0 ? PhysicsVolumes.LargeJar : d % 4 == 3 ? PhysicsVolumes.SmallJar : 0f);
                }

                yield return On(0);
                yield break;
            }

            foreach (bool open in new[] { false, true })
            {
                for (int look = 0; look < SlingshotFormsTable.Looks(kind) && (!open || kind == PhysicsItemKind.Cup || kind == PhysicsItemKind.Vase || kind == PhysicsItemKind.Pot || kind == PhysicsItemKind.HoneyPot); look++)
                {
                    yield return On(SlingshotFormsTable.DesignOf(look, open));
                    if (kind == PhysicsItemKind.Pot || kind == PhysicsItemKind.HoneyPot)
                    {
                        yield return On(SlingshotFormsTable.DesignOf(look, open)).With(1, 1, 0f);
                    }
                }
            }
        }

        /// <summary>Each kind that breaks at seven moments after it did, at twice the game's size.</summary>
        private static void Breaks(string output) =>
            Breaks(output, Kinds.Where(k => PhysicsItems.Of(k).Breakable).Select(k => (k, 0, true)).ToArray(), 294f);

        /// <summary>
        /// Breaks at eight moments (<c>--slingshot-breaks &lt;out.png&gt; [Kind:look[:shut],..]</c>; every look of what is made of wood and
        /// brick, turned a little, when none is named), at twice the game's size and, in a file beside it, at the game's.
        /// </summary>
        public static int Breaks(string output, string? named)
        {
            (PhysicsItemKind, int, bool)[] what = named != null
                ? named.Split(',').Select(n => n.Split(':')).Select(n => (Enum.Parse<PhysicsItemKind>(n[0], true), n.Length > 1 ? int.Parse(n[1], System.Globalization.CultureInfo.InvariantCulture) : 0, n.Length < 3)).ToArray()
                : new[] { (PhysicsItemKind.Crate, 0, true), (PhysicsItemKind.Crate, 1, true), (PhysicsItemKind.Crate, 2, false), (PhysicsItemKind.Crate, 7, false), (PhysicsItemKind.Keg, 0, true), (PhysicsItemKind.Birdhouse, 1, true), (PhysicsItemKind.Plank, 0, true), (PhysicsItemKind.Brick, 0, true) };
            Breaks(output, what, 294f);
            Breaks(Path.ChangeExtension(output, null) + "-game.png", what, 147f);
            return 0;
        }

        private static void Breaks(string output, (PhysicsItemKind Kind, int Look, bool Open)[] what, float cell)
        {
            float[] moments = { 0f, 0.04f, 0.09f, 0.16f, 0.24f, 0.34f, 0.46f, 0.6f };
            float tall = 1.9f * cell;
            float Wide(int k) => (what[k].Kind == PhysicsItemKind.Plank ? 2.6f : 1.75f) * cell;
            using var p = new SkiaPainter((int)(moments.Length * Enumerable.Range(0, what.Length).Max(Wide)), (int)(what.Length * tall), new Insets(0, 0));
            p.BeginFrame();
            p.FillRoundGradient(new Box(0f, 0f, p.Width, p.Height), 0f, C.LawnLight.Lighten(0.35f), C.LawnLight);
            for (int k = 0; k < what.Length; k++)
            {
                (PhysicsItemKind kind, int look, bool open) = what[k];
                int damage = PhysicsItems.Of(kind).Hits - 1;
                var item = new VolumeItem(kind, 0f, 0f, 0f, PhysicsRotation.About(0f, 1f, 0f, 0.2f), kind == PhysicsItemKind.Plank ? 2.2f : 0f, damage, damage, design: kind == PhysicsItemKind.Jar ? SlingshotPhysicsSkins.Design(SlingshotTheme.Spring, 3, false) : SlingshotFormsTable.DesignOf(look, open), id: 1);
                var shards = new VolumeShards(SlingshotPhysicsVolumeArt.Look);
                shards.Cut(item, 11 + k);
                var clock = System.Diagnostics.Stopwatch.StartNew();
                shards.Cut(item, 11 + k);
                double cut = clock.Elapsed.TotalMilliseconds;
                for (int i = 0; i < moments.Length; i++)
                {
                    float x = (i + 0.5f) * Wide(k), y = (k + 0.42f) * tall;
                    SlingshotPhysicsVolumeArt.Paint(p, shards.At(moments[i]), new VolumeViewport(x, y, cell));
                }

                Console.WriteLine($"  {kind}: {shards.Count} pieces, cut in {cut:0.0} ms, {shards.At(0.1f).PointCount} points a frame");
            }

            File.WriteAllBytes(output, p.Png());
            Console.WriteLine(output);
        }

        // ---- Trial tables ----

        private static PhysicsPiece[][] Tables()
        {
            const float M = PhysicsView.Mid;
            PhysicsPiece[] Join(params IEnumerable<PhysicsPiece>[] parts) => parts.SelectMany(q => q).ToArray();
            PhysicsPiece One(PhysicsItemKind kind, float x, float z, float span = 0f, PhysicsPose pose = PhysicsPose.Upright) => new PhysicsPiece(kind, x, z, pose, span);
            return new[]
            {
                // A jam stall: small jars and tins under a shelf of planks, jars on it, bottles, vases and cups on top.
                Join(
                    PhysicsItems.Block(PhysicsItemKind.Jar, M - 1.35f, 0f, 3, 3, 1, size: PhysicsVolumes.SmallJar),
                    PhysicsItems.Block(PhysicsItemKind.Can, M + 1.35f, 0f, 3, 3, 1),
                    PhysicsItems.Shelf(M, 0f, 4.6f),
                    PhysicsItems.Block(PhysicsItemKind.Jar, M - 1f, 0f, 3, 2, 1),
                    PhysicsItems.Block(PhysicsItemKind.Cup, M + 1.3f, 0f, 2, 3, 1),
                    PhysicsItems.Shelf(M - 1f, 0f, 2.5f),
                    new[] { One(PhysicsItemKind.Bottle, M - 2f, -0.4f), One(PhysicsItemKind.Bottle, M - 1.45f, -0.4f), One(PhysicsItemKind.Vase, M - 0.75f, -0.4f), One(PhysicsItemKind.Bottle, M - 0.1f, -0.4f), One(PhysicsItemKind.Apple, M - 2.9f, -0.5f), One(PhysicsItemKind.Apple, M + 2.75f, -0.5f) }),

                // A laid table: piles of plates with cups on them, honey pots, cups upside down in a pyramid.
                Join(
                    PhysicsItems.Block(PhysicsItemKind.Plate, M - 2.2f, 0f, 1, 2, 9),
                    PhysicsItems.Block(PhysicsItemKind.Plate, M + 2.2f, 0f, 1, 2, 6),
                    PhysicsItems.Block(PhysicsItemKind.HoneyPot, M - 0.75f, 0f, 2, 2, 1),
                    PhysicsItems.Block(PhysicsItemKind.Cup, M + 1f, -0.3f, 2, 2, 1, PhysicsPose.Inverted),
                    PhysicsItems.Block(PhysicsItemKind.Cup, M + 1f, -0.3f, 1, 2, 1, PhysicsPose.Inverted),
                    PhysicsItems.Block(PhysicsItemKind.HoneyPot, M - 0.75f, 0f, 1, 1, 1),
                    new[] { One(PhysicsItemKind.Cup, M - 2.15f, -0.5f), One(PhysicsItemKind.Cup, M + 2.25f, -0.5f), One(PhysicsItemKind.Vase, M + 1f, -0.3f) }),

                // A gardener's stall: pots upright and upside down, watering cans, a can wall behind.
                Join(
                    PhysicsItems.Block(PhysicsItemKind.Can, M, 0.6f, 8, 1, 4),
                    PhysicsItems.Block(PhysicsItemKind.Pot, M - 1.5f, -0.5f, 2, 1, 1),
                    PhysicsItems.Block(PhysicsItemKind.Pot, M + 1.45f, -0.5f, 2, 1, 1, PhysicsPose.Inverted),
                    PhysicsItems.Block(PhysicsItemKind.Pot, M + 1.45f, -0.5f, 1, 1, 1),
                    new[]
                    {
                        One(PhysicsItemKind.WateringCan, M - 0.05f, -0.6f), One(PhysicsItemKind.WateringCan, M - 1.3f, -0.5f), One(PhysicsItemKind.Apple, M + 2.85f, -0.6f), One(PhysicsItemKind.Apple, M + 2.65f, 0.1f), One(PhysicsItemKind.WateringCan, M - 0.5f, 0.6f),
                        One(PhysicsItemKind.Pot, M + 0.7f, 0.55f), One(PhysicsItemKind.HoneyPot, M - 1.65f, 0.55f), One(PhysicsItemKind.Bottle, M + 1.6f, 0.6f),
                    }),
            };
        }

        private static void Table(PhysicsPiece[] pieces, int stage, string output)
        {
            IReadOnlyList<PhysicsPlacement> placed = PhysicsItems.Place(pieces);
            using var p = new SkiaPainter(2160, 4680, new Insets(220, 126));
            SlingshotRegions r = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
            VolumeViewport view = SlingshotPhysicsLook.View(r);
            p.BeginFrame();
            SlingshotPhysicsArt.Garden(p, r, p.Width, p.Height);
            VolumeRenderer renderer = SlingshotPhysicsVolumeArt.NewRenderer();
            renderer.Begin();
            SlingshotPhysicsVolumeArt.TablePicture? table = SlingshotPhysicsScreen.TablePicture(p, stage);
            if (table is { } picture)
            {
                SlingshotPhysicsVolumeArt.AddTablePicture(renderer, picture.Table);
            }
            else
            {
                SlingshotPhysicsVolumeArt.AddTable(renderer);
            }

            for (int i = 0; i < placed.Count; i++)
            {
                PhysicsPlacement q = placed[i];
                int design = SlingshotPhysicsBreaks.Design(q, i, placed);
                renderer.Add(new VolumeItem(q.Kind, q.X, q.Y, q.Z, q.Rotation, q.Span, design: design, id: i));
            }

            SlingshotPhysicsVolumeArt.Paint(p, renderer.Build(), view, table: table);
            File.WriteAllBytes(output, p.Png());
            int touching = 0, same = 0;
            for (int i = 0; i < placed.Count; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    PhysicsPlacement a = placed[i], b = placed[j];
                    float x = 2f * Math.Abs(a.X - b.X) / (a.Width + b.Width), up = 2f * Math.Abs(a.Y - b.Y) / (a.Height + b.Height), z = 2f * Math.Abs(a.Z - b.Z) / (a.Depth + b.Depth);
                    if (a.Kind == b.Kind && SlingshotFormsTable.Draws(a.Kind) && x + up + z < 1.15f)
                    {
                        touching++;
                        same += SlingshotFormsTable.Look(a, placed) == SlingshotFormsTable.Look(b, placed) ? 1 : 0;
                    }
                }
            }

            Console.WriteLine($"{output}: {placed.Count} pieces, {same} of {touching} touching pairs of a kind in the same look");
        }

        // ---- The forms against their colliders ----

        /// <summary>
        /// Every look's form against the physics' solids: how far its body stands out of them (handles, leaves, stalks and
        /// flowers may, <see cref="Free"/>), and how much of the box it fills on each axis (a form smaller than it collides leaves
        /// gaps). False, and the look named, when one breaks it: the forms' twin of the tests that bind the solids' bodies.
        /// </summary>
        private static bool Bounds()
        {
            bool kept = true;

            // The laid table's forms, the yard's and what tumbles out of a crate are kept in one store: no two may share a key.
            var keys = new Dictionary<long, string>();
            for (int design = 1; SlingshotFormsYard.Key(new VolumeItem(VolumeItem.NoKind, 0f, 0f, 0f, PhysicsRotation.Identity, design: design)) is long own and >= 0L; design++)
            {
                keys.Add(own, "thing " + design);
            }

            foreach (PhysicsItemKind kind in Enum.GetValues<PhysicsItemKind>().Where(k => SlingshotFormsYard.Looks(k) > 1))
            {
                for (int design = 1; design <= 2 * SlingshotFormsYard.Looks(kind); design++)
                {
                    keys.TryAdd(SlingshotFormsYard.Key(new VolumeItem(kind, 0f, 0f, 0f, PhysicsRotation.Identity, design: design)), kind + " design " + design);
                }
            }

            foreach (PhysicsItemKind kind in Kinds)
            {
                foreach (VolumeItem item in Every(kind))
                {
                    if (!keys.TryAdd(SlingshotFormsTable.Key(item), kind + " design " + item.Design))
                    {
                        kept = false;
                        Console.WriteLine($"  WRONG: {kind} design {item.Design} has the key of {keys[SlingshotFormsTable.Key(item)]}");
                    }

                    if (VolumeForms.Of(SlingshotPhysicsVolumeArt.Look, item) is not { } form)
                    {
                        continue;
                    }

                    IReadOnlyList<PhysicsPart> parts = PhysicsVolumes.Parts(kind, item.Span);
                    (float w, float h, float d) = PhysicsVolumes.Size(kind, item.Span);
                    float past = 0f, x = 0f, up = 0f, down = 0f, z = 0f, at = 0f;
                    int outside = 0, wrong = 0;
                    for (int i = 0; i < form.VertexCount; i++)
                    {
                        (float vx, float vy, float vz) = form.Vertex(i);
                        float o = parts.Min(q => Past(q, vx, vy, vz));
                        outside += o > 0.012f ? 1 : 0;
                        wrong += o > 0.012f && !Free(kind, item.Design > 0 && (item.Design & 1) == 0, vy, o, h) ? 1 : 0;
                        (past, at) = o > past ? (o, vy) : (past, at);
                        if (o <= 0.012f)
                        {
                            (x, up, down, z) = (Math.Max(x, Math.Abs(vx)), Math.Max(up, vy), Math.Min(down, vy), Math.Max(z, Math.Abs(vz)));
                        }
                    }

                    // A plate's rim stands over its collider, so plates lie in one another.
                    bool full = 2f * x > 0.95f * w && 2f * z > 0.95f * d && up - down > (kind == PhysicsItemKind.Plate ? 0.75f : 0.95f) * h;
                    kept &= wrong == 0 && full;
                    Console.WriteLine($"  {(wrong > 0 || !full ? "WRONG: " : "")}{kind} design {item.Design}{(item.Damage > 0 ? " hit" : "")}: {form.VertexCount} vertices, {outside} of them out of its colliders, by {past:0.000} at most (at height {at:0.00}); fills {200f * x / w:0}% x {100f * (up - down) / h:0}% x {200f * z / d:0}%{SlingshotFormCheck.Warnings(form)}");
                }
            }

            return kept;
        }

        /// <summary>What may stand out of a kind's solids: a cup's round handle, a plate's rim, an apple's stalk and leaf, a can's bent spout and handle, what stands in an open thing.</summary>
        private static bool Free(PhysicsItemKind kind, bool open, float y, float past, float h) => kind switch
        {
            PhysicsItemKind.Cup => past < 0.04f,
            PhysicsItemKind.Plate => y > (-h / 2f) + PhysicsVolumes.PlatePitch && past < 0.03f,
            PhysicsItemKind.Apple => y > 0.18f,
            PhysicsItemKind.WateringCan => past < 0.12f,
            PhysicsItemKind.Vase or PhysicsItemKind.Pot or PhysicsItemKind.HoneyPot => open && y > h * 0.4f,
            _ => false,
        };

        /// <summary>How far a point of an item is out of one of its solids (cells; 0 inside).</summary>
        private static float Past(in PhysicsPart q, float x, float y, float z)
        {
            (x, y, z) = (x - q.X, y - q.Y, z - q.Z);
            float c = MathF.Cos(q.Tilt), s = MathF.Sin(q.Tilt), hx = q.Width / 2f, hy = q.Height / 2f, hz = q.Depth / 2f;
            (x, y) = ((x * c) + (y * s), (y * c) - (x * s));
            float over = Math.Max(0f, Math.Abs(y) - hy), at = Math.Clamp(y, -hy, hy), round = MathF.Sqrt((x * x) + (z * z)), aside;
            switch (q.Shape)
            {
                case PhysicsPartShape.Cylinder:
                    aside = round - hx;
                    break;
                case PhysicsPartShape.Frustum:
                    aside = round - (hx * (q.Foot + ((1f - q.Foot) * ((at / q.Height) + 0.5f))));
                    break;
                case PhysicsPartShape.Turned:
                {
                    float t = at / hy, r = q.Profile!.Radius(q.Profile.Count - 1);
                    for (int i = 0; i + 1 < q.Profile.Count; i++)
                    {
                        if (t <= q.Profile.Y(i + 1))
                        {
                            float k = (t - q.Profile.Y(i)) / Math.Max(1e-5f, q.Profile.Y(i + 1) - q.Profile.Y(i));
                            r = q.Profile.Radius(i) + ((q.Profile.Radius(i + 1) - q.Profile.Radius(i)) * Math.Clamp(k, 0f, 1f));
                            break;
                        }
                    }

                    aside = round - (hx * r);
                    break;
                }

                case PhysicsPartShape.Ellipsoid:
                {
                    float whole = hy / q.Foot, n = MathF.Sqrt((x * x / (hx * hx)) + (y * y / (whole * whole)) + (z * z / (hz * hz)));
                    aside = (n - 1f) * hx;
                    break;
                }

                default:
                    aside = Math.Max(Math.Abs(x) - hx, Math.Abs(z) - hz);
                    break;
            }

            aside = Math.Max(0f, aside);
            return MathF.Sqrt((aside * aside) + (over * over));
        }
    }
}
