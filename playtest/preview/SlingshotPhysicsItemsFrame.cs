using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The review sheet of Twig's Slingshot+'s twenty drawn items (frame 373; the owner's objects of 2026-12-14, plan §4.6):
    /// one row a kind, each whole, damaged (a cracking item at its last hit, tin struck twice, anything else whole again),
    /// turned 35°, flashing, and its break popping in place or its landing at 0.15 s and 0.4 s; the one table with a few
    /// things on it at the bottom.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> SlingshotPhysicsItems(ContentSet content)
        {
            yield return new Fixture(373, "slingshot-physics-items", "Twig's Slingshot+'s twenty items: whole, damaged, turned 35°, flashing, and their break or landing at 0.15 s and 0.4 s; the table with things on it", (p, data) =>
            {
                p.BeginFrame();
                ItemsSheet(p);
            });
        }

        private static void ItemsSheet(IPainter p)
        {
            Box screen = new Box(0f, 0f, p.Width, p.Height);
            p.FillRoundGradient(screen, 0f, C.RayLight.Mix(C.CreamTop, 0.5f), C.WoodLight.Mix(C.CreamFace, 0.45f));
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            IReadOnlyList<PhysicsItemSpec> kinds = PhysicsItems.All;

            // The table takes the bottom cells; the rows share the rest under a header line.
            float header = p.U(40f);
            const float RowCells = 1.32f, TableCells = 4.4f;
            float cell = (safe.Height - header) / ((kinds.Count * RowCells) + TableCells);
            float rowH = cell * RowCells;
            float labelW = Math.Min(safe.Width * 0.2f, cell * 3f);
            float itemW = cell * 1.45f;
            float debrisW = (safe.Width - labelW - (4f * itemW) - p.U(8f)) / 2f;
            float[] columns = { safe.Left + labelW, 0f, 0f, 0f, 0f, 0f };
            for (int i = 1; i < 6; i++)
            {
                columns[i] = columns[i - 1] + (i <= 4 ? itemW : debrisW);
            }

            string[] heads = { "whole", "hit", "35°", "flash", "0.15 s", "0.4 s" };
            for (int i = 0; i < heads.Length; i++)
            {
                float width = i < 4 ? itemW : debrisW;
                p.Text(heads[i], columns[i] + (width / 2f), safe.Top + (header / 2f), T.Caption, C.InkBrownSoft, width * 0.95f);
            }

            float top = safe.Top + header;
            for (int k = 0; k < kinds.Count; k++)
            {
                PhysicsItemSpec spec = kinds[k];
                float rowTop = top + (k * rowH);
                float floor = rowTop + rowH - (cell * 0.08f);
                p.Line(safe.Left + (labelW * 0.9f), floor + 1f, safe.Right - p.U(8f), floor + 1f, Math.Max(1f, cell * 0.02f), C.WoodEdge.WithAlpha(0.5f));
                p.TextLeft(spec.Kind.ToString(), safe.Left + p.U(10f), rowTop + (rowH / 2f), T.Caption, C.InkBrown, labelW - p.U(26f));
                float width = spec.Spans ? 0.92f : spec.Width;
                Box At(int column)
                {
                    float cx = columns[column] + (itemW / 2f);
                    return new Box(cx - (width * cell / 2f), floor - (spec.Height * cell), cx + (width * cell / 2f), floor);
                }

                int whole = Math.Max(1, spec.Hits);
                bool tin = spec.Material == PhysicsMaterial.Tin;
                SlingshotPhysicsArt.Item(p, spec.Kind, whole, At(0), 0f);
                SlingshotPhysicsArt.Item(p, spec.Kind, spec.Class == PhysicsClass.Cracks ? 1 : whole, At(1), 0f, 0f, tin ? 2 : 0);
                Box turned = At(2);
                p.PushRotate(35f, turned.CenterX, turned.CenterY);
                SlingshotPhysicsArt.Item(p, spec.Kind, whole, turned, 0f, 35f);
                p.PopTransform();
                SlingshotPhysicsArt.Item(p, spec.Kind, whole, At(3), 0.6f);
                for (int d = 0; d < 2; d++)
                {
                    Box slot = new Box(columns[4 + d], rowTop - (cell * 0.2f), columns[4 + d] + debrisW, rowTop + rowH);
                    p.PushClip(slot);
                    SlingshotPhysicsArt.Debris(p, spec.Kind, slot.CenterX, floor - (spec.Height * cell / 2f), 0.5f, 0.8f, d == 0 ? 0.15f : 0.4f, cell, 7 + k);
                    p.PopClip();
                }
            }

            // The one table with a few things on it (at their 3D sizes, seen from the front), a hard landing's puff beside it.
            PhysicsPiece[] pieces =
            {
                new PhysicsPiece(PhysicsItemKind.Apple, 0.45f, 0f), new PhysicsPiece(PhysicsItemKind.Post, 1.2f, 0f), new PhysicsPiece(PhysicsItemKind.Pot, 2.2f, 0f),
                new PhysicsPiece(PhysicsItemKind.Keg, 3.4f, 0f, PhysicsPose.LyingZ), new PhysicsPiece(PhysicsItemKind.HoneyPot, 4.6f, 0f),
                new PhysicsPiece(PhysicsItemKind.Post, 5.7f, 0f), new PhysicsPiece(PhysicsItemKind.Ball, 7.3f, 0f),
                new PhysicsPiece(PhysicsItemKind.Slab, 3.45f, 0f, span: 5.2f),
                new PhysicsPiece(PhysicsItemKind.Boot, 1.6f, 0f), new PhysicsPiece(PhysicsItemKind.Cup, 2.5f, 0f), new PhysicsPiece(PhysicsItemKind.Birdhouse, 3.5f, 0f),
                new PhysicsPiece(PhysicsItemKind.WateringCan, 4.75f, 0f), new PhysicsPiece(PhysicsItemKind.Yarn, 5.7f, 0f),
            };
            float tableCell = Math.Min(cell * 0.95f, (safe.Width * 0.86f) / PhysicsView.TableWidth);
            float left = safe.CenterX - (tableCell * PhysicsView.TableWidth / 2f);
            float floorY = safe.Bottom - (cell * 0.2f);
            float tableTop = floorY - (tableCell * 1.25f);
            Box board = new Box(left - (tableCell * 0.18f), tableTop, left + (tableCell * PhysicsView.TableWidth) + (tableCell * 0.18f), tableTop + (tableCell * 0.25f));
            SlingshotPhysicsArt.Table(p, board, floorY, tableCell);
            foreach (PhysicsPlacement placed in PhysicsItems.Place(pieces))
            {
                float cx = left + (placed.X * tableCell), cy = tableTop - (placed.Y * tableCell);
                SlingshotPhysicsArt.Item(p, placed.Kind, Math.Max(1, PhysicsItems.Of(placed.Kind).Hits), Box.FromCenter(cx, cy, placed.Width * tableCell, placed.Height * tableCell), 0f);
            }

            SlingshotPhysicsArt.Puff(p, board.Right + (tableCell * 0.1f), floorY, 1f, 0.12f, tableCell);
            SlingshotPhysicsArt.Puff(p, board.Left - (tableCell * 0.1f), floorY, 0.5f, 0.22f, tableCell);
        }
    }
}
