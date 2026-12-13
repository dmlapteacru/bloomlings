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
    /// The review sheet of Twig's Slingshot+'s drawn items (frame 373; the owner's ask of 2026-12-13): one row a kind, each
    /// whole, after a hit, turned, flashing, and its break's debris twice; the one table with a small stack on it at the bottom.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> SlingshotPhysicsItems(ContentSet content)
        {
            yield return new Fixture(373, "slingshot-physics-items", "Twig's Slingshot+'s items: whole, hit, turned 35°, flashing, and their debris at 0.12 s and 0.35 s; the table with a stack on it", (p, data) =>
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

            // The table's stack takes the bottom four cells; the rows share the rest under a header line.
            float header = p.U(44f);
            float tableCells = 4.3f;
            float cell = (safe.Height - header) / ((kinds.Count * 1.3f) + tableCells);
            float rowH = cell * 1.3f;
            float labelW = Math.Min(safe.Width * 0.13f, cell * 1.4f);
            float itemW = cell * 1.18f;
            float debrisW = (safe.Width - labelW - (4f * itemW)) / 2f;
            float[] columns = { safe.Left + labelW, 0f, 0f, 0f, 0f, 0f };
            for (int i = 1; i < 6; i++)
            {
                columns[i] = columns[i - 1] + (i <= 4 ? itemW : debrisW);
            }

            string[] heads = { "whole", "hit", "35°", "flash", "0.12 s", "0.35 s" };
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
                float floor = rowTop + rowH - (cell * 0.1f);
                p.Line(safe.Left + (labelW * 0.9f), floor + 1f, safe.Right - p.U(8f), floor + 1f, Math.Max(1f, cell * 0.02f), C.WoodEdge.WithAlpha(0.5f));
                p.TextLeft(spec.Kind.ToString(), safe.Left + p.U(12f), rowTop + (rowH / 2f), T.Caption, C.InkBrown, labelW - p.U(16f));
                float width = spec.Kind == PhysicsItemKind.Plank ? 1f - (2f * PhysicsItems.PlankInset) : spec.Width;
                Box At(int column)
                {
                    float cx = columns[column] + (itemW / 2f);
                    return new Box(cx - (width * cell / 2f), floor - (spec.Height * cell), cx + (width * cell / 2f), floor);
                }

                SlingshotPhysicsArt.Item(p, spec.Kind, spec.Hp, At(0), 0f);
                SlingshotPhysicsArt.Item(p, spec.Kind, Math.Max(1, spec.Hp - 1), At(1), 0f);
                Box turned = At(2);
                p.PushRotate(35f, turned.CenterX, turned.CenterY);
                SlingshotPhysicsArt.Item(p, spec.Kind, spec.Hp, turned, 0f);
                p.PopTransform();
                SlingshotPhysicsArt.Item(p, spec.Kind, spec.Hp, At(3), 0.6f);
                for (int d = 0; d < 2; d++)
                {
                    Box slot = new Box(columns[4 + d], rowTop, columns[4 + d] + debrisW, rowTop + rowH);
                    p.PushClip(slot);
                    SlingshotPhysicsArt.Debris(p, spec.Kind, slot.CenterX, floor - (spec.Height * cell / 2f), 2f, -3f, d == 0 ? 0.12f : 0.35f, cell, 7 + k);
                    p.PopClip();
                }
            }

            // The one table with a small stack on it, a hard landing's puff beside it.
            string[] rows = { "  g b  ", " ===== ", "aw c st" };
            float tableCell = Math.Min(cell * 1.05f, (safe.Width * 0.86f) / PhysicsItems.TableColumns);
            float left = safe.CenterX - (tableCell * PhysicsItems.TableColumns / 2f);
            float floorY = safe.Bottom - (cell * 0.25f);
            float tableTop = floorY - (tableCell * 1.25f);
            Box board = new Box(left - (tableCell * 0.18f), tableTop, left + (tableCell * PhysicsItems.TableColumns) + (tableCell * 0.18f), tableTop + (tableCell * 0.25f));
            SlingshotPhysicsArt.Table(p, board, floorY, tableCell);
            foreach (PhysicsPlacement placed in PhysicsItems.Place(rows))
            {
                float cx = left + (placed.X * tableCell), cy = tableTop - (placed.Y * tableCell);
                SlingshotPhysicsArt.Item(p, placed.Kind, PhysicsItems.Of(placed.Kind).Hp, Box.FromCenter(cx, cy, placed.Width * tableCell, placed.Height * tableCell), 0f);
            }

            SlingshotPhysicsArt.Puff(p, board.Right + (tableCell * 0.1f), floorY, 1f, 0.12f, tableCell);
            SlingshotPhysicsArt.Puff(p, board.Left - (tableCell * 0.1f), floorY, 0.5f, 0.22f, tableCell);
        }
    }
}
