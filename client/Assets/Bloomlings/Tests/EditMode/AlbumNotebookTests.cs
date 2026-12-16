using System;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The Scene Album's notebook page turn (the owner's word of 2026-12-16, «надо сделать анимацию перелистывания»): the top
    /// sheet's place on the notebook, the turn's easing, and the fold sweeping from the bottom right corner to the rings, the
    /// part beyond it folded over as its mirror image.
    /// </summary>
    public class AlbumNotebookTests
    {
        private static readonly (float Width, float Height, Insets Insets)[] Phones =
        {
            (1080f, 2340f, new Insets(110f, 63f)),
            (1080f, 1920f, new Insets(0f, 0f)),
            (1080f, 2520f, new Insets(120f, 60f)),
            (1440f, 3200f, new Insets(140f, 80f)),
        };

        [Test]
        public void TheSheet_LiesInTheNotebook_AndHoldsThePage()
        {
            foreach ((float width, float height, Insets insets) in Phones)
            {
                AlbumNotebookRegions n = AlbumNotebook.Page(width, height, insets, 853, 1844);
                Box sheet = AlbumNotebook.Sheet(n.Notebook, n.Scale);
                Assert.That(sheet.Left, Is.GreaterThan(n.Notebook.Left).And.LessThan(n.Content.Left), "the sheet starts by the rings");
                Assert.That(sheet.Right, Is.LessThan(n.Notebook.Right).And.GreaterThan(n.Content.Right));
                Assert.That(sheet.Top, Is.GreaterThan(n.Notebook.Top).And.LessThan(n.Content.Top));
                Assert.That(sheet.Bottom, Is.LessThan(n.Notebook.Bottom).And.GreaterThan(n.Content.Bottom), "the pages' edges show under it");
            }
        }

        [Test]
        public void TheTurn_EasesInAndOut_OverItsSeconds()
        {
            Assert.That(AlbumNotebook.Turned(0f), Is.EqualTo(0f));
            Assert.That(AlbumNotebook.Turned(-1f), Is.EqualTo(0f));
            Assert.That(AlbumNotebook.Turned(AlbumNotebook.TurnSeconds), Is.EqualTo(1f));
            Assert.That(AlbumNotebook.Turned(AlbumNotebook.TurnSeconds / 2f), Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(AlbumNotebook.Turned(AlbumNotebook.TurnSeconds * 0.1f), Is.LessThan(0.1f), "the corner lifts slowly");
            float last = -1f;
            for (int i = 0; i <= 40; i++)
            {
                float turned = AlbumNotebook.Turned(AlbumNotebook.TurnSeconds * i / 40f);
                Assert.That(turned, Is.GreaterThanOrEqualTo(last));
                last = turned;
            }
        }

        [Test]
        public void TheFold_LiftsTheBottomCornerFirst_AndSweepsToTheRings()
        {
            AlbumNotebookRegions n = AlbumNotebook.Page(1080f, 2340f, new Insets(110f, 63f), 853, 1844);
            Box sheet = AlbumNotebook.Sheet(n.Notebook, n.Scale);
            PageFold lying = AlbumNotebook.Fold(sheet, 0f);
            Assert.That(lying.Side(sheet.Right, sheet.Bottom), Is.EqualTo(0f).Within(0.5f), "lying, it just touches the bottom right corner");
            Assert.That(lying.Side(sheet.Right, sheet.Top), Is.LessThan(0f));
            Assert.That(lying.Degrees, Is.EqualTo(AlbumNotebook.TurnLean));

            PageFold lifting = AlbumNotebook.Fold(sheet, 0.12f);
            Assert.That(lifting.Side(sheet.Right, sheet.Bottom), Is.GreaterThan(0f), "the bottom corner lifts first");
            Assert.That(lifting.Side(sheet.Right, sheet.Top), Is.LessThan(0f), "the top corner still lies");

            PageFold over = AlbumNotebook.Fold(sheet, 1f);
            Assert.That(over.Degrees, Is.EqualTo(0f), "over, it stands straight");
            Assert.That(over.X, Is.EqualTo(sheet.Left).Within(0.01f), "on the sheet's edge by the rings");
            Assert.That(over.Side(sheet.Left, sheet.Top), Is.GreaterThanOrEqualTo(-0.01f));
            Assert.That(over.Side(sheet.Right, sheet.Bottom), Is.GreaterThan(0f), "the whole page has turned");

            float x = float.MaxValue;
            float lean = float.MaxValue;
            for (int i = 0; i <= 20; i++)
            {
                PageFold fold = AlbumNotebook.Fold(sheet, i / 20f);
                Assert.That(fold.X, Is.LessThan(x), "it sweeps left");
                Assert.That(fold.Degrees, Is.LessThanOrEqualTo(lean), "and straightens");
                Assert.That(fold.Y, Is.EqualTo(sheet.CenterY));
                x = fold.X;
                lean = fold.Degrees;
            }
        }

        [Test]
        public void TheTurnedPart_FoldsOver_AsItsMirrorImage()
        {
            var fold = new PageFold(500f, 1000f, 12f);
            (float x, float y) = fold.Mirror(500f, 1000f);
            Assert.That(x, Is.EqualTo(500f).Within(1e-3f), "the fold stays where it is");
            Assert.That(y, Is.EqualTo(1000f).Within(1e-3f));
            (float cx, float cy) = fold.Mirror(900f, 1600f);
            Assert.That(fold.Side(900f, 1600f), Is.GreaterThan(0f));
            Assert.That(fold.Side(cx, cy), Is.EqualTo(-fold.Side(900f, 1600f)).Within(1e-2f), "a turned corner lands as far on the lying side");
            (float bx, float by) = fold.Mirror(cx, cy);
            Assert.That(bx, Is.EqualTo(900f).Within(1e-2f), "folding twice gives it back");
            Assert.That(by, Is.EqualTo(1600f).Within(1e-2f));
        }

        [Test]
        public void TheShadow_GrowsAsThePageLifts_AndGoesAsItSettles()
        {
            Assert.That(AlbumNotebook.ShadowWidth(0f, 1000f), Is.EqualTo(0f).Within(1e-4f));
            Assert.That(AlbumNotebook.ShadowWidth(1f, 1000f), Is.EqualTo(0f).Within(1e-4f));
            Assert.That(AlbumNotebook.ShadowWidth(0.5f, 1000f), Is.EqualTo(1000f * AlbumNotebook.TurnShadowShare).Within(1e-3f));
        }
    }
}
