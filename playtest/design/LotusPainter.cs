using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// What is left of the lotus iris (spec 005 FR-039) in the playtest: the teal cover with its round hole and pink rim and
    /// the ring of petals, for the library finale <see cref="WinLook.Circle"/>. The loadings are the four hero screens since
    /// the owner's word of 2026-12-23 (<see cref="HeroLoadingPainter"/>); Unity keeps the lotus until it is ported.
    /// </summary>
    public static class LotusPainter
    {
        /// <summary>The cover, <paramref name="open"/> of it open (0–1): plain where the hole picture does not reach, the hole picture round the hole, the pink rim. It takes every tap.</summary>
        public static void Cover(IPainter p, float open)
        {
            if (open >= 1f)
            {
                return;
            }

            p.Mark("ui.lotus_iris");
            p.Hit(new Box(0f, 0f, p.Width, p.Height), () => { });
            LotusIrisLayout l = LotusIris.Layout(p.Width, p.Height, p.Insets);
            float radius = l.HoleRadius(LotusPose.Bare(open));
            if (radius < 0.5f)
            {
                p.FillRect(new Box(0f, 0f, p.Width, p.Height), LotusIris.Cover);
                return;
            }

            Box hole = LotusIris.HoleBox(l.CenterX, l.CenterY, radius);
            foreach (Box panel in LotusIris.CoverPanels(p.Width, p.Height, hole))
            {
                p.FillRect(panel, LotusIris.Cover);
            }

            // The picture is rendered once at its own size and scaled to the hole.
            float k = hole.Width / LotusIris.HoleRaster;
            p.PushTransform(hole.Left, hole.Top, k, 0f, 0f);
            p.Picture(LotusIris.HoleKey, new Box(0f, 0f, LotusIris.HoleRaster, LotusIris.HoleRaster), (w, h) => UiRaster.IrisHole(w, h));
            p.PopTransform();
            p.StrokeCircle(l.CenterX, l.CenterY, radius + p.U(LotusIris.RimUnits / 2f), p.U(LotusIris.RimUnits), LotusIris.Rim);
            p.StrokeCircle(l.CenterX, l.CenterY, radius + p.U(LotusIris.RimUnits + (LotusIris.RimLineUnits / 2f)), p.U(LotusIris.RimLineUnits), LotusIris.RimLine);
        }

        /// <summary>The ring on <paramref name="l"/> (<see cref="LotusIrisLayout.PetalAt"/>), <paramref name="ringLit"/> of it lit.</summary>
        public static void Petals(IPainter p, LotusIrisLayout l, float alpha, float ringLit, float spin)
        {
            p.Mark(LotusIris.PetalShape);
            p.PushAlpha(alpha);
            for (int i = 0; i < LotusIris.PetalCount; i++)
            {
                (float x, float y, float turn) = l.PetalAt(i, spin);
                (float lit, float scale) = LotusIris.PetalState(i, ringLit);
                float side = l.Petal;
                p.PushRotate(turn, x, y);
                p.PushTransform(0, 0, scale, x, y);
                p.Shape(LotusIris.PetalShape, Box.FromCenter(x, y, side * LotusIris.PetalLineScale, side * LotusIris.PetalLineScale), LotusIris.PetalLine(lit));
                p.Shape(LotusIris.PetalShape, Box.FromCenter(x, y, side, side), LotusIris.PetalFill(lit));
                p.PopTransform();
                p.PopTransform();
            }

            p.PopAlpha();
        }
    }
}
