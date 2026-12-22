using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The flat 2D drawing round Twig's Slingshot+'s volumes (the items, the table and the acorn are
    /// <see cref="SlingshotPhysicsVolumeArt"/>'s): the scene's backdrop (the owner's spring-fair background, or while it is
    /// missing the drawn garden: a sky, soft hills, the lawn and the patch of earth round the table's feet where what falls
    /// lands, after the owner's storyboard of 2026-12-14), and an item's end
    /// in its material's colours (<see cref="SlingshotPhysicsDebris"/>: what breaks pops in place, what never breaks lands on
    /// the ground) and a hard landing's dust puff.
    /// </summary>
    public static class SlingshotPhysicsArt
    {
        /// <summary>The pieces of the debris being drawn (one list, reused: a frame's debris builds nothing new).</summary>
        [ThreadStatic]
        private static List<DebrisPiece>? s_piecesList;

        private static List<DebrisPiece> s_pieces => s_piecesList ??= new List<DebrisPiece>(32);

        /// <summary>The outline being drawn (a wavy ellipse), U then V, reused.</summary>
        [ThreadStatic]
        private static float[]? s_ringPoints;

        private static float[] s_ring => s_ringPoints ??= new float[2 * RingPoints];

        private const int RingPoints = 44;

        /// <summary>The painter's name of the owner's spring-fair background (a JPEG in the Decor folder).</summary>
        public static readonly string Background = PainterBase.DecorPrefix + OwnerPictures.SlingshotBackgroundFile;

        /// <summary>Whether the build carries the owner's background (else the drawn garden stands in).</summary>
        public static bool HasBackground(IPainter p) => p.HasSprite(Background);

        /// <summary>
        /// The scene's backdrop, the page's whole height, drawn before the shaking world (it stays still): the owner's
        /// spring-fair background (<see cref="SlingshotScenePictures.Backdrop"/>: covering the page, its lawn under and round
        /// the table, the floor line where things land on it), or while it is missing the drawn garden: the sky from the top
        /// down to the horizon behind the table (<see cref="SlingshotPhysicsLook.Ground"/>), soft far and near hills on it,
        /// then the lawn down to the page's bottom with a few tufts of grass.
        /// </summary>
        public static void Garden(IPainter p, SlingshotRegions r, float width, float height)
        {
            p.Mark("ui.minigame.ground");
            if (HasBackground(p))
            {
                (_, float floor) = SlingshotPhysicsLook.Project(r, PhysicsView.Mid, SlingshotPhysicsLook.FloorY, PhysicsView.Front);
                p.Sprite(Background, SlingshotScenePictures.Backdrop(new Box(0f, 0f, width, height), floor, SlingshotScenePictures.BackgroundWidth, SlingshotScenePictures.BackgroundHeight));
                return;
            }

            (float horizon, float cx, float cy, float rx, float ry) = SlingshotPhysicsLook.Ground(r);
            float cell = r.Cell;
            p.FillRoundGradient(new Box(0f, 0f, width, horizon + cell), 0f, C.BackdropSkyTop, C.BackdropSkyBottom);

            // Far hills, then nearer ones, their tops over the horizon.
            for (int i = 0; i < 4; i++)
            {
                float radius = width * (0.34f + (0.06f * (i % 2)));
                float x = width * (-0.08f + (0.38f * i));
                p.FillCircle(x, horizon + radius - (cell * (0.95f + (0.3f * (i % 2)))), radius, C.BackdropHillFar);
            }

            for (int i = 0; i < 5; i++)
            {
                float radius = width * (0.16f + (0.04f * ((i + 1) % 2)));
                float x = width * (0.02f + (0.25f * i));
                p.FillCircle(x, horizon + radius - (cell * (0.42f + (0.14f * (i % 3)))), radius, C.BackdropHillNear);
            }

            // The lawn: hazier far off, greener near.
            p.FillRoundGradient(new Box(0f, horizon, width, height), 0f, C.LawnLight.Mix(C.BackdropHillNear, 0.55f), C.LawnLight.Mix(C.LawnDark, 0.12f));

            // A few tufts of grass on the lawn, away from the patch of earth and from what stands on the page's bottom.
            float bottom = Math.Min(r.Hero.Top, r.Reward.Top);
            for (int i = 0; i < Tufts.Length; i += 2)
            {
                float x = Tufts[i] * width, y = horizon + (Tufts[i + 1] * (bottom - horizon));
                float dx = (x - cx) / (rx * 1.1f), dy = (y - cy) / (ry * 1.25f);
                if ((dx * dx) + (dy * dy) < 1f)
                {
                    continue;
                }

                float s = cell * (0.1f + (0.08f * Tufts[i + 1]));
                float line = Math.Max(1.5f, s * 0.2f);
                Rgba grass = C.LawnDark.WithAlpha(0.45f);
                p.Line(x - (s * 0.12f), y, x - (s * 0.5f), y - (s * 0.62f), line, grass);
                p.Line(x, y, x + (s * 0.06f), y - s, line, grass);
                p.Line(x + (s * 0.12f), y, x + (s * 0.46f), y - (s * 0.7f), line, grass);
            }
        }

        /// <summary>
        /// The patch of earth round the table's feet (the owner's storyboard's dirt patch), an ellipse with a soft wavy edge in a
        /// darker lawn rim, lighter toward its back, a few pebbles (only with the drawn garden, <paramref name="earth"/>: the
        /// owner's background has its own lawn); and the table's soft shadow on the ground. Drawn with the shaking world,
        /// under the table.
        /// </summary>
        public static void Patch(IPainter p, SlingshotRegions r, bool earth = true)
        {
            (_, float cx, float cy, float rx, float ry) = SlingshotPhysicsLook.Ground(r);
            float cell = r.Cell;
            if (earth)
            {
                Earth(p, cell, cx, cy, rx, ry);
            }

            // The table's shadow on the ground under it: a soft oval, darker in its middle.
            (float sx, float sy) = SlingshotPhysicsLook.Project(r, SlingshotPhysicsLook.TableWidth / 2f, SlingshotPhysicsLook.FloorY, 0f);
            float half = SlingshotPhysicsLook.TableWidth * cell / 2f;
            Ellipse(p, sx, sy, half * 1.02f, cell * 0.42f, 0f, C.GardenShadow.WithAlpha(0.08f));
            Ellipse(p, sx, sy, half * 0.9f, cell * 0.3f, 0f, C.GardenShadow.WithAlpha(0.1f));
        }

        /// <summary>The drawn patch of earth: its ellipse (middle and half axes) in a darker lawn rim, its lighter back and its pebbles.</summary>
        private static void Earth(IPainter p, float cell, float cx, float cy, float rx, float ry)
        {
            Ellipse(p, cx, cy, rx + (cell * 0.09f), ry + (cell * 0.08f), 0.03f, C.LawnDark.WithAlpha(0.55f));
            Ellipse(p, cx, cy, rx, ry, 0.03f, Soil);
            Ellipse(p, cx, cy - (ry * 0.16f), rx * 0.84f, ry * 0.7f, 0.02f, SoilLight);
            for (int i = 0; i < Pebbles.Length; i += 3)
            {
                float x = cx + (Pebbles[i] * rx), y = cy + (Pebbles[i + 1] * ry), s = Pebbles[i + 2] * cell;
                p.FillRound(Box.FromCenter(x, y + (s * 0.18f), s * 1.5f, s), s * 0.5f, SoilEdge.WithAlpha(0.55f));
                p.FillRound(Box.FromCenter(x, y, s * 1.4f, s * 0.86f), s * 0.43f, C.StoneFace.Mix(SoilLight, 0.3f));
            }
        }

        /// <summary>A filled ellipse with a soft wave round its edge (<paramref name="wave"/> of its radii), as one polygon.</summary>
        private static void Ellipse(IPainter p, float cx, float cy, float rx, float ry, float wave, Rgba color)
        {
            float[] ring = s_ring;
            for (int i = 0; i < RingPoints; i++)
            {
                double a = 2.0 * Math.PI * i / RingPoints;
                float w = 1f + (wave * (float)(Math.Sin(a * 9.0) + (0.6 * Math.Sin((a * 23.0) + 1.3))));
                ring[2 * i] = cx + ((float)Math.Cos(a) * rx * w);
                ring[(2 * i) + 1] = cy + ((float)Math.Sin(a) * ry * w);
            }

            p.FillPolygon(ring, 0, RingPoints, color);
        }

        /// <summary>The tufts of grass: x as a share of the page's width, y as a share of the lawn's height (fixed, so they never move).</summary>
        private static readonly float[] Tufts =
        {
            0.06f, 0.12f, 0.94f, 0.1f, 0.13f, 0.42f, 0.88f, 0.38f, 0.04f, 0.7f, 0.96f, 0.66f,
            0.3f, 0.9f, 0.7f, 0.92f, 0.22f, 0.62f, 0.8f, 0.58f, 0.5f, 0.97f, 0.12f, 0.95f,
        };

        /// <summary>The pebbles on the earth: x and y as shares of its half axes from its middle, and their size in cells.</summary>
        private static readonly float[] Pebbles =
        {
            -0.72f, 0.35f, 0.09f, -0.55f, 0.62f, 0.06f, 0.62f, 0.48f, 0.08f, 0.78f, 0.2f, 0.06f, -0.2f, 0.74f, 0.07f, 0.3f, 0.8f, 0.05f,
        };

        /// <summary>
        /// A <paramref name="kind"/>'s end at the page point (<paramref name="x"/>, <paramref name="y"/>) <paramref name="since"/>
        /// seconds after it: the pieces of <see cref="SlingshotPhysicsDebris.Pieces"/> (its velocity then, cells a second with y
        /// down, is <paramref name="vx"/>, <paramref name="vy"/>; its size its 3D box's, <see cref="PhysicsVolumes.Size"/>) in the
        /// material's colours, fading out. For a break the point is the item's middle and it pops in place; for what never
        /// breaks (<see cref="SlingshotPhysicsDebris.IsLanding"/>) it is the ground under its middle, where it lands with its
        /// material's landing (a tin can's clank rings round its middle, so a struck can rings where it stands too). Without
        /// <paramref name="shards"/> its shards are left out (a pictured jar's are cut from it, <see cref="SlingshotPhysicsBreaks"/>).
        /// </summary>
        public static void Debris(IPainter p, PhysicsItemKind kind, float x, float y, float vx, float vy, float since, float cell, int seed, bool shards = true)
        {
            if (since < 0f || since > SlingshotPhysicsDebris.DebrisSeconds)
            {
                return;
            }

            p.Mark("ui.minigame.debris");
            PhysicsItemSpec spec = PhysicsItems.Of(kind);
            (float width, float height, _) = PhysicsVolumes.Size(kind);
            SlingshotPhysicsDebris.Fill(s_pieces, spec.Break, seed, since, vx, vy, width, height);
            (Rgba body, Rgba accent, Rgba light) = DebrisColors(kind);
            float line = Math.Max(1.5f, cell * 0.03f);
            for (int i = 0; i < s_pieces.Count; i++)
            {
                DebrisPiece piece = s_pieces[i];
                // What is cut from the thing itself (shards: false) brings its own pieces and what was in it: only dust, sparkles and a ring here.
                if (piece.Alpha <= 0.01f || (!shards && piece.Shape is (DebrisShape.Chunk or DebrisShape.Splinter or DebrisShape.Droplet)))
                {
                    continue;
                }

                Rgba color = piece.Tone == 0 ? body : piece.Tone == 1 ? accent : light;
                float px = x + (piece.X * cell), py = y + (piece.Y * cell);
                float pw = Math.Max(2f, piece.Width * cell), ph = Math.Max(1.5f, piece.Height * cell);
                switch (piece.Shape)
                {
                    case DebrisShape.Shard:
                        if (!shards)
                        {
                            break;
                        }

                        p.PushAlpha(piece.Alpha);
                        p.PushRotate(piece.Turn, px, py);
                        Box shard = Box.FromCenter(px, py, pw, ph).Scale(ShapeRaster.Margin, ShapeRaster.Margin);
                        p.ShapeOf("ui.minigame.debris/shard", ShardSdf, shard, Outline(kind, color));
                        p.ShapeOf("ui.minigame.debris/shard_face", ShardFaceSdf, shard, color);

                        // Lighter toward its lit corner (a two-stop face), and a thin white glint along one edge.
                        Box lit = Box.FromCenter(px - (pw * 0.12f), py - (ph * 0.12f), pw * 0.6f, ph * 0.6f).Scale(ShapeRaster.Margin, ShapeRaster.Margin);
                        p.ShapeOf("ui.minigame.debris/shard_face", ShardFaceSdf, lit, color.Lighten(0.3f).WithAlpha(0.6f));
                        p.Line(px - (pw * 0.32f), py - (ph * 0.18f), px + (pw * 0.05f), py - (ph * 0.4f), Math.Max(1f, line * 0.6f), Rgba.White.WithAlpha(0.75f));
                        if (piece.Glint > 0.05f)
                        {
                            p.ShapeOf("ui.minigame.debris/shard_face", ShardFaceSdf, shard, Rgba.White.WithAlpha(0.9f * piece.Glint));
                        }

                        p.PopTransform();
                        p.PopAlpha();
                        break;
                    case DebrisShape.Chunk:
                        p.PushAlpha(piece.Alpha);
                        p.PushRotate(piece.Turn, px, py);
                        if (kind == PhysicsItemKind.Keg && piece.Tone == 1)
                        {
                            // The keg's acorns tumble out with its staves.
                            float acorn = Math.Max(pw, ph) * 1.6f;
                            SlingshotScreen.Acorn(p, Box.FromCenter(px, py, acorn, acorn));
                        }
                        else
                        {
                            Box chunk = Box.FromCenter(px, py, pw, ph).Scale(ShapeRaster.Margin, ShapeRaster.Margin);
                            p.ShapeOf("ui.minigame.debris/chunk", ChunkSdf, chunk, Outline(kind, color));
                            p.ShapeOf("ui.minigame.debris/chunk_face", ChunkFaceSdf, chunk, color);
                        }

                        p.PopTransform();
                        p.PopAlpha();
                        break;
                    case DebrisShape.Splinter:
                        p.PushAlpha(piece.Alpha);
                        p.PushRotate(piece.Turn, px, py);
                        Box stick = Box.FromCenter(px, py, pw, Math.Max(3f, ph)).Scale(ShapeRaster.Margin, ShapeRaster.Margin);
                        p.ShapeOf("ui.minigame.debris/splinter", SplinterSdf, stick, Outline(kind, color));
                        p.ShapeOf("ui.minigame.debris/splinter_face", SplinterFaceSdf, stick, color);
                        p.PopTransform();
                        p.PopAlpha();
                        break;
                    case DebrisShape.Droplet:
                        p.PushRotate(piece.Turn, px, py);
                        p.FillRound(Box.FromCenter(px, py, pw, ph), ph / 2f, Outline(kind, color).WithAlpha(piece.Alpha));
                        p.FillRound(Box.FromCenter(px, py, pw - (line * 0.8f), Math.Max(1f, ph - (line * 0.8f))), ph / 2f, color.WithAlpha(piece.Alpha));
                        p.FillCircle(px + (pw * 0.12f), py - (ph * 0.18f), ph * 0.18f, Rgba.White.WithAlpha(0.7f * piece.Alpha));
                        p.PopTransform();
                        break;
                    case DebrisShape.Ring:
                        float ring = Math.Max(1.5f, piece.Height * cell);
                        p.StrokeCircle(px, py, pw / 2f, ring + line, Outline(kind, color).WithAlpha(0.55f * piece.Alpha));
                        p.StrokeCircle(px, py, pw / 2f, ring, color.WithAlpha(piece.Alpha));
                        break;
                    case DebrisShape.Spark:
                        Spark(p, px, py, piece.Width * cell, piece.Height * cell, piece.Turn, line, color.WithAlpha(piece.Alpha), Outline(kind, color).WithAlpha(0.35f * piece.Alpha));
                        break;
                    case DebrisShape.Curl:
                        Curl(p, px, py, pw, Math.Max(1.5f, ph), piece.Turn, color.WithAlpha(piece.Alpha), Outline(kind, color).WithAlpha(0.6f * piece.Alpha));
                        break;
                    default:
                        // A puff: soft overlapping clouds fading at their edges (never a hard disc), flattened along the ground.
                        SoftBlob(p, px, py + (ph * 0.06f), pw * 0.62f, ph * 0.62f, Outline(kind, color), 0.4f * piece.Alpha);
                        SoftBlob(p, px - (pw * 0.18f), py, pw * 0.42f, ph * 0.5f, color, 0.8f * piece.Alpha);
                        SoftBlob(p, px + (pw * 0.2f), py + (ph * 0.04f), pw * 0.4f, ph * 0.46f, color, 0.75f * piece.Alpha);
                        SoftBlob(p, px - (pw * 0.08f), py - (ph * 0.16f), pw * 0.3f, ph * 0.32f, Rgba.White, 0.45f * piece.Alpha);
                        break;
                }
            }
        }

        /// <summary>
        /// A hard landing's dust puff at the screen point (<paramref name="x"/>, <paramref name="y"/>) where the item touched down:
        /// three soft cream clouds spreading along the ground and fading over <see cref="SlingshotPhysicsDebris.PuffSeconds"/>,
        /// bigger for a harder landing (<paramref name="strength"/> 0–1).
        /// </summary>
        public static void Puff(IPainter p, float x, float y, float strength, float since, float cell) =>
            Puff(p, x, y, strength, since, cell, C.CreamTop);

        private static void Puff(IPainter p, float x, float y, float strength, float since, float cell, Rgba dust)
        {
            if (since < 0f || since > SlingshotPhysicsDebris.PuffSeconds || strength <= 0f)
            {
                return;
            }

            p.Mark("ui.minigame.puff");
            float s = Math.Min(1f, strength);
            float u = since / SlingshotPhysicsDebris.PuffSeconds;
            float ease = 1f - ((1f - u) * (1f - u));
            float r0 = cell * (0.07f + (0.08f * s));
            float spread = cell * (0.2f + (0.3f * s));
            float alpha = 0.75f * (0.45f + (0.55f * s)) * (1f - (u * u));
            for (int side = -1; side <= 1; side++)
            {
                float cx = x + (side * spread * ease);
                float cy = y - (cell * 0.03f) - (side == 0 ? cell * 0.1f * ease : cell * 0.03f * ease);
                float r = r0 * (1f + (1.5f * ease)) * (side == 0 ? 0.85f : 1f);

                // Soft dust (the shadow blob's soft picture in cream, overlapping), never a hard disc.
                SoftBlob(p, cx, cy + (r * 0.1f), r * 1.35f, r * 1.2f, dust.Mix(C.CreamLip, 0.5f), alpha * 0.55f);
                SoftBlob(p, cx - (r * 0.1f), cy - (r * 0.12f), r * 1.1f, r, dust, alpha);
            }
        }

        /// <summary>
        /// The blow where the acorn struck (<paramref name="t"/> 0–1 of its time): a thin ring in the light of what was struck and
        /// a few little rays leaping off it in its colours, all no bigger than the acorn (<paramref name="acorn"/>, the page's pixels).
        /// </summary>
        public static void Blow(IPainter p, SlingshotPhysicsGame game, float x, float y, float acorn, float t)
        {
            PhysicsItemKind? kind = null;
            for (int i = 0; i < game.Items.Count && kind == null; i++)
            {
                kind = game.Items[i].Id == game.StruckId ? game.Items[i].Kind : kind;
            }

            for (int i = 0; i < game.Hits.Count && kind == null; i++)
            {
                kind = game.Hits[i].Id == game.StruckId ? game.Hits[i].Kind : kind;
            }

            (Rgba body, Rgba accent, Rgba light) = DebrisColors(kind ?? PhysicsItemKind.Crate);
            float ease = 1f - ((1f - t) * (1f - t)), fade = 1f - t;
            SoftBlob(p, x, y, acorn * (0.5f + (0.35f * ease)), acorn * (0.5f + (0.35f * ease)), light.Mix(C.MedalGold, 0.2f), 0.3f * fade);
            p.StrokeCircle(x, y, acorn * (0.42f + (0.3f * ease)), Math.Max(1f, acorn * 0.055f * fade), light.Mix(Rgba.White, 0.4f).WithAlpha(0.8f * fade));
            const int Rays = 7;
            for (int i = 0; i < Rays; i++)
            {
                float turn = ((i + (0.35f * (i % 3))) * 2f * (float)Math.PI / Rays) + 0.4f, c = (float)Math.Cos(turn), s = (float)Math.Sin(turn);
                float from = acorn * (0.46f + (0.34f * ease)), to = from + (acorn * (i % 2 == 0 ? 0.2f : 0.13f) * fade);
                p.Line(x + (c * from), y + (s * from), x + (c * to), y + (s * to), Math.Max(1.5f, acorn * 0.07f * fade), (i % 2 == 0 ? C.CreamTop : i % 3 == 0 ? body.Lighten(0.25f) : accent.Lighten(0.15f)).WithAlpha(fade));
            }
        }

        /// <summary>
        /// Where the acorn touched a thing (<see cref="PhysicsTouch"/>), at the page point (<paramref name="x"/>,
        /// <paramref name="y"/>): a breath of dust just under it (the acorn itself stays plain to see), the harder the knock the bigger, and off stone and tin a few bright sparks
        /// (<see cref="SlingshotPhysicsDebris.FillGlint"/>). What pops shows its own pieces instead.
        /// </summary>
        public static void Touch(IPainter p, PhysicsItemKind? kind, float x, float y, float strength, float since, float cell, int seed)
        {
            PhysicsMaterial? material = kind is { } k ? PhysicsItems.Of(k).Material : null;
            if (material is PhysicsMaterial.Glass or PhysicsMaterial.Porcelain or PhysicsMaterial.Fruit)
            {
                return;
            }

            // In what was struck's own colour, and small: a pale dust of wood, of brick, of stone.
            float s = Math.Min(1f, strength / 14f);
            Puff(p, x, y + (cell * 0.12f), 0.22f * s, since, cell * 0.8f, kind is { } of ? DebrisColors(of).Light.Mix(C.CreamTop, 0.35f).WithAlpha(0.6f) : C.CreamTop.WithAlpha(0.6f));
            if (material is not (PhysicsMaterial.Moss or PhysicsMaterial.Stone or PhysicsMaterial.Tin) || since > SlingshotPhysicsDebris.GlintSeconds)
            {
                return;
            }

            p.Mark("ui.minigame.debris");
            SlingshotPhysicsDebris.FillGlint(s_pieces, seed, since, s);
            float line = Math.Max(1.5f, cell * 0.03f);
            for (int i = 0; i < s_pieces.Count; i++)
            {
                DebrisPiece piece = s_pieces[i];
                Spark(p, x + (piece.X * cell), y + (piece.Y * cell), piece.Width * cell, piece.Height * cell, piece.Turn, line, C.CreamTop.WithAlpha(piece.Alpha), C.MedalGold.WithAlpha(0.6f * piece.Alpha));
            }
        }

        /// <summary>The crumbs' shape, which a heavy landing asks for in the middle of a shot (<see cref="SlingshotPhysicsVolumeArt.Warm"/>), in the sizes it comes in.</summary>
        internal static void WarmCrumbs(IPainter p)
        {
            foreach (float size in new[] { 12f, 20f, 40f })
            {
                p.ShapeOf("ui.minigame.debris/chunk", ChunkSdf, new Box(0f, 0f, size, size), C.StoneLip);
                p.ShapeOf("ui.minigame.debris/chunk_face", ChunkFaceSdf, new Box(0f, 0f, size, size), C.StoneLip);
            }
        }

        private const int BlobEdge = 16;

        [ThreadStatic]
        private static float[]? s_blobPoints, s_blobTexels;

        [ThreadStatic]
        private static uint[]? s_blobTints;

        private static readonly ushort[] BlobIndices = BlobFan();

        private static ushort[] BlobFan()
        {
            var fan = new ushort[BlobEdge * 3];
            for (int k = 0; k < BlobEdge; k++)
            {
                (fan[(k * 3) + 1], fan[(k * 3) + 2]) = ((ushort)(k + 1), (ushort)(((k + 1) % BlobEdge) + 1));
            }

            return fan;
        }

        /// <summary>
        /// The shadow on the lawn of a picture that stands on the page's bottom (Twig, his sack), <paramref name="half"/> wide each way about
        /// its foot: dark under it, and a longer, softer one away from the scene's one sun, to the right and into the scene, as the tables' fall.
        /// </summary>
        internal static void SunShadow(IPainter p, float x, float y, float half)
        {
            Rgba shade = C.LawnDark.Mix(C.MinigameShadow, 0.62f).Darken(0.55f);
            SoftBlob(p, x + (half * 0.75f), y - (half * 0.2f), half * 1.55f, half * 0.34f, shade, 0.5f);
            SoftBlob(p, x, y - (half * 0.04f), half * 1.12f, half * 0.2f, shade, 0.6f);
        }

        /// <summary>
        /// The shadow blob's soft picture, an ellipse in a colour (dust, a glow). The one white picture, made before the first shot
        /// (<see cref="SlingshotPhysicsVolumeArt.Warm"/>), its colour in its vertices: a picture of its own for each shade of a trail or of a
        /// thing's dust would hold a phone's frame at the very moment of the shot until each is made.
        /// </summary>
        internal static void SoftBlob(IPainter p, float cx, float cy, float rx, float ry, Rgba color, float alpha)
        {
            if (alpha <= 0.004f || rx < 0.5f || ry < 0.5f)
            {
                return;
            }

            float[] points = s_blobPoints ??= new float[(BlobEdge + 1) * 2], texels = s_blobTexels ??= new float[(BlobEdge + 1) * 2];
            uint[] tints = s_blobTints ??= new uint[BlobEdge + 1];
            uint tint = ((uint)Math.Round(Math.Min(1f, alpha * color.A / 255f) * 255f) << 24) | ((uint)color.R << 16) | ((uint)color.G << 8) | color.B;
            (points[0], points[1], texels[0], texels[1], tints[0]) = (cx, cy, 0.5f, 0.5f, tint);
            for (int k = 1; k <= BlobEdge; k++)
            {
                double a = (k - 1) * 2.0 * Math.PI / BlobEdge;
                float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
                (points[k * 2], points[(k * 2) + 1]) = (cx + (rx * c), cy + (ry * s));
                (texels[k * 2], texels[(k * 2) + 1], tints[k]) = (0.5f + (0.5f * c), 0.5f + (0.5f * s), tint);
            }

            VolumeTexture blob = SlingshotPhysicsMatcaps.Get(SlingshotPhysicsMatcaps.Blob(Rgba.White));
            p.Triangles(MeshTexture.Made(blob.Key, blob.Width, blob.Height, blob.Render!), points, texels, BlobIndices, 0, BlobEdge + 1, 0, BlobIndices.Length, 1f, null, tints);
            p.Mark(SlingshotPhysicsVolumeArt.ShadowSlot);
        }

        // ---- The colours ----

        private static readonly Rgba Soil = C.GardenWellEdge.Mix(C.StoneLip, 0.35f);
        private static readonly Rgba SoilLight = C.StoneLip.Mix(C.GardenWell, 0.25f);
        private static readonly Rgba SoilEdge = C.GardenPlateDepth.Darken(0.15f);
        private static readonly Rgba Porcelain = Rgba.White.Mix(C.CreamTop, 0.25f);
        private static readonly Rgba Jam = C.LotusFill.Mix(C.BadgeHard, 0.3f);
        private static readonly Rgba Clay = C.ButtonOrange.Mix(C.BadgeHard, 0.45f).Mix(C.WoodMid, 0.2f);
        private static readonly Rgba Amber = C.ButtonOrange.Mix(C.WoodDarkTop, 0.35f);
        private static readonly Rgba Honey = C.MedalGold.Lighten(0.3f);
        private static readonly Rgba Tin = C.MedalSilver;
        private static readonly Rgba CanBlue = C.ButtonBlue;
        private static readonly Rgba YarnPink = C.LotusFill.Lighten(0.12f);
        private static readonly Rgba BootYellow = C.MedalGold;
        private static readonly Rgba BoulderStone = C.TileStone.Mix(C.StoneMoss, 0.2f);
        private static readonly Rgba RiverStone = C.TileStone;
        private static readonly Rgba BrickRed = C.BadgeHard.Mix(C.WoodDark, 0.42f);

        // ---- Debris ----

        /// <summary>A material's debris colours: its body, its accent and its light (dust, a clank's ring, a puff).</summary>
        private static (Rgba Body, Rgba Accent, Rgba Light) DebrisColors(PhysicsItemKind kind) => kind switch
        {
            PhysicsItemKind.Jar => (C.MinigameShardLilac.Mix(C.MinigameShardBlue, 0.4f), Jam, C.MinigameShardPink.Mix(Rgba.White, 0.4f)),
            PhysicsItemKind.Bottle => (C.MinigameShardBlue, C.ButtonBlue, C.MinigameShardLilac.Mix(Rgba.White, 0.4f)),
            PhysicsItemKind.Cup or PhysicsItemKind.Vase => (Porcelain, C.LotusFill, Rgba.White),
            PhysicsItemKind.Plate => (Porcelain, C.GardenLeaf1, Rgba.White),
            PhysicsItemKind.Apple => (C.BadgeHard, C.CreamTop, Rgba.White),
            PhysicsItemKind.Pot => (Clay, C.WoodDark.Darken(0.2f), C.CreamFace.Mix(Clay, 0.3f)),
            PhysicsItemKind.HoneyPot => (Amber, Honey, C.CreamFace.Mix(Amber, 0.3f)),
            PhysicsItemKind.Keg => (C.WoodMid, C.WoodDarkTop, C.WoodLight),
            PhysicsItemKind.Crate or PhysicsItemKind.Plank or PhysicsItemKind.Birdhouse => (C.WoodMid, C.WoodDarkTop, C.WoodLight),
            PhysicsItemKind.Can => (Tin, C.MedalGold.Mix(C.CreamTop, 0.2f), Rgba.White),
            PhysicsItemKind.WateringCan => (CanBlue, C.MedalGold.Mix(C.CreamTop, 0.2f), Rgba.White),
            PhysicsItemKind.Ball => (C.ButtonBlue, C.MedalGold, C.CreamTop),
            PhysicsItemKind.Yarn => (YarnPink, C.LotusLine, C.LotusTip),
            PhysicsItemKind.Boot => (BootYellow, C.WoodDark, C.CreamTop),
            PhysicsItemKind.Boulder => (BoulderStone, SlingshotPhysicsMatcaps.Deepen(BoulderStone, 0.8f, 0.1f), C.CreamFace.Mix(C.TileStone, 0.35f)),
            PhysicsItemKind.Stone => (RiverStone, C.TileStoneEdge, C.CreamFace.Mix(C.TileStone, 0.35f)),
            PhysicsItemKind.Preserve => (C.MinigameShardLilac.Mix(C.MinigameShardBlue, 0.4f), Jam, C.MinigameShardPink.Mix(Rgba.White, 0.4f)),
            PhysicsItemKind.Planter or PhysicsItemKind.Gable => (Clay, C.WoodDark.Darken(0.2f), C.CreamFace.Mix(Clay, 0.3f)),
            PhysicsItemKind.Churn => (CanBlue, C.CreamTop, Rgba.White),
            PhysicsItemKind.Beam => (C.CreamFace.Mix(C.TileStone, 0.3f), C.TileStoneEdge, C.CreamTop),
            PhysicsItemKind.Toadstool => (C.CreamTop, C.BadgeHard, Rgba.White),
            PhysicsItemKind.Block or PhysicsItemKind.Barrel => (C.WoodMid, C.WoodDarkTop, C.WoodLight),
            PhysicsItemKind.Brick => (BrickRed, C.CreamLip.Mix(C.StoneTop, 0.5f), C.CreamFace.Mix(BrickRed, 0.3f)),
            _ => (C.StoneFace, C.StoneLip, C.CreamFace),
        };

        /// <summary>
        /// A piece's rim (the owner's request of 2026-12-15: no dark outline): glass a lit, lighter rim of its own pastel; every
        /// other piece its own hue a little darker and more saturated, never ink.
        /// </summary>
        private static Rgba Outline(PhysicsItemKind kind, Rgba color) => kind switch
        {
            PhysicsItemKind.Jar or PhysicsItemKind.Bottle when !color.Equals(Jam) => SlingshotPhysicsMatcaps.Tone(color, 1.12f, -0.15f),
            _ => SlingshotPhysicsMatcaps.Deepen(color, 0.82f, 0.10f),
        };

        /// <summary>A twinkle (two crossed lines) or, with no height, one ray along <paramref name="turn"/>.</summary>
        [ThreadStatic]
        private static float[]? s_star;

        /// <summary>A sparkle: a soft glow and a thin four-point star over it (long along its turn, shorter across).</summary>
        private static void Spark(IPainter p, float x, float y, float length, float across, float turn, float line, Rgba color, Rgba rim)
        {
            if (length < 1f)
            {
                return;
            }

            double a = turn * Math.PI / 180.0;
            float ux = (float)Math.Cos(a), uy = (float)Math.Sin(a);
            float half = length / 2f, side = Math.Max(half * 0.55f, across / 2f), waist = Math.Max(0.8f, Math.Min(half, side) * 0.14f);
            SoftBlob(p, x, y, half * 0.75f, half * 0.75f, Rgba.White, 0.45f * color.A / 255f);
            float[] star = s_star ??= new float[16];
            float wx = (ux + uy) * 0.7071f * waist, wy = (uy - ux) * 0.7071f * waist;
            (star[0], star[1]) = (x + (ux * half), y + (uy * half));
            (star[2], star[3]) = (x + wx, y + wy);
            (star[4], star[5]) = (x - (uy * side), y + (ux * side));
            (star[6], star[7]) = (x - wy, y + wx);
            (star[8], star[9]) = (x - (ux * half), y - (uy * half));
            (star[10], star[11]) = (x - wx, y - wy);
            (star[12], star[13]) = (x + (uy * side), y - (ux * side));
            (star[14], star[15]) = (x + wy, y - wx);
            p.FillPolygon(star, 0, 8, color);
        }

        /// <summary>A loose thread <paramref name="size"/> long lying on the ground: a soft wave ending in a small loop.</summary>
        private static void Curl(IPainter p, float x, float y, float size, float thick, float turn, Rgba color, Rgba rim)
        {
            const int Wave = 10, Loop = 12;
            var points = new (float X, float Y)[Wave + Loop + 1];
            for (int i = 0; i <= Wave; i++)
            {
                float f = i / (float)Wave;
                points[i] = (x - (size * 0.5f) + (size * 0.72f * f), y - (float)(Math.Sin(f * Math.PI * 2.0) * size * 0.08f));
            }

            float lr = size * 0.13f, lx = points[Wave].X + (lr * 0.2f), ly = points[Wave].Y - lr;
            for (int i = 1; i <= Loop; i++)
            {
                double a = (Math.PI / 2.0) - (i / (double)Loop * Math.PI * 2.2);
                points[Wave + i] = (lx + (float)(Math.Cos(a) * lr), ly + (float)(Math.Sin(a) * lr));
            }

            p.PushRotate(turn, x, y);
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 1; i < points.Length; i++)
                {
                    p.Line(points[i - 1].X, points[i - 1].Y, points[i].X, points[i].Y, pass == 0 ? thick * 1.9f : thick, pass == 0 ? rim : color);
                }
            }

            p.PopTransform();
        }

        // ---- Debris outlines for IPainter.ShapeOf: x and y in −1…1 of the box, y up, negative inside ----

        private static readonly float[] ShardPoints = { -1f, -0.75f, 1f, -0.25f, -0.25f, 1f };
        private static readonly float[] ChunkPoints = { -0.8f, -1f, 0.7f, -0.9f, 1f, 0.2f, 0.1f, 1f, -1f, 0.3f };
        private static readonly float[] SplinterPoints = { -1f, 0f, -0.6f, -0.9f, 0.7f, -1f, 1f, 0.1f, 0.6f, 0.9f, -0.5f, 1f };

        private static readonly Func<float, float, float> ShardSdf = (x, y) => Convex(x, y, ShardPoints);
        private static readonly Func<float, float, float> ShardFaceSdf = (x, y) => Convex(x, y, ShardPoints) + 0.22f;
        private static readonly Func<float, float, float> ChunkSdf = (x, y) => Convex(x, y, ChunkPoints);
        private static readonly Func<float, float, float> ChunkFaceSdf = (x, y) => Convex(x, y, ChunkPoints) + 0.22f;
        private static readonly Func<float, float, float> SplinterSdf = (x, y) => Convex(x, y, SplinterPoints);
        private static readonly Func<float, float, float> SplinterFaceSdf = (x, y) => Convex(x, y, SplinterPoints) + 0.3f;

        /// <summary>The distance outside a convex polygon (counter-clockwise points x0, y0, x1, y1, ...): the farthest of its edges' half-planes.</summary>
        private static float Convex(float x, float y, float[] points)
        {
            float d = float.MinValue;
            int n = points.Length;
            for (int i = 0; i < n; i += 2)
            {
                float ax = points[i], ay = points[i + 1];
                float ex = points[(i + 2) % n] - ax, ey = points[(i + 3) % n] - ay;
                float length = (float)Math.Sqrt((ex * ex) + (ey * ey));
                d = Math.Max(d, (((x - ax) * ey) - ((y - ay) * ex)) / length);
            }

            return d;
        }
    }
}

