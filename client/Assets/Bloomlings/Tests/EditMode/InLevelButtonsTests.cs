using Bloomlings.Client.UI.Design;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The in-level buttons in the owner's blue look (the owner, 2026-12-16: "pause, restart, the popup's settings and fast
    /// forward are still the old ones; apply the new buttons"): each control takes its own whole picture (the Scene Album's
    /// All Scenes and book buttons too, the owner's mockup of 2026-12-16), and the pause card's buttons stand over their names
    /// inside their cells.
    /// </summary>
    public class InLevelButtonsTests
    {
        [TestCase("ui.back", "navigation/control-back-v4.png")]
        [TestCase("ui.settings", "navigation/control-settings-v4.png")]
        [TestCase("ui.pause", "navigation/control-pause-v4.png")]
        [TestCase("ui.restart", "navigation/control-restart-v4.png")]
        [TestCase("ui.home", "navigation/control-home-v4.png")]
        [TestCase("ui.album.scenes", "navigation/control-scenes-v4.png")]
        [TestCase("ui.album.book", "navigation/control-book-v4.png")]
        public void EveryControl_TakesItsOwnPicture_Whole(string shape, string resource)
        {
            string? name = GameNavigationDesign.Control(shape);
            Assert.That(name, Is.Not.Null);
            Assert.That(GameNavigationDesign.Owns(name!), Is.True);
            Assert.That(GameNavigationDesign.OwnPicture(name!), Is.True);
            Assert.That(GameNavigationDesign.Resource(name!), Is.EqualTo(resource));
            Assert.That(GameNavigationDesign.Crop(name!, 512, 512), Is.EqualTo((0, 0, 512, 512)));
        }

        [Test]
        public void FastForward_IsTheBluePill_AndTheGreenOneWhenOn()
        {
            Assert.That(GameNavigationDesign.Resource(GameNavigationDesign.Speed(false)), Is.EqualTo("navigation/speed-off-v4.png"));
            Assert.That(GameNavigationDesign.Resource(GameNavigationDesign.Speed(true)), Is.EqualTo("navigation/speed-on-v4.png"));
            Assert.That(GameNavigationDesign.Crop(GameNavigationDesign.Speed(true), 901, 512), Is.EqualTo((0, 0, 901, 512)));
        }

        [Test]
        public void TheCloseKeepsTheOldAtlas_AndAnUnknownShapeHasNoPicture()
        {
            Assert.That(GameNavigationDesign.Resource(GameNavigationDesign.Control("ui.close")!), Is.EqualTo("navigation/controls-v3.png"));
            Assert.That(GameNavigationDesign.Control("ui.star"), Is.Null);
        }

        [Test]
        public void ThePauseCardsButtons_StandOverTheirNames_InsideTheirCells()
        {
            Box cell = new Box(100f, 500f, 380f, 710f);
            Box icon = PopupDesign.ControlIcon(cell);
            Box label = PopupDesign.ControlLabel(cell);
            Assert.That(icon.Width, Is.EqualTo(icon.Height).Within(.01f));
            Assert.That(icon.Left, Is.GreaterThanOrEqualTo(cell.Left));
            Assert.That(icon.Right, Is.LessThanOrEqualTo(cell.Right));
            Assert.That(icon.Top, Is.GreaterThanOrEqualTo(cell.Top));
            Assert.That(icon.CenterX, Is.EqualTo(cell.CenterX).Within(.01f));
            Assert.That(label.Top, Is.GreaterThanOrEqualTo(icon.Bottom));
            Assert.That(label.Bottom, Is.LessThanOrEqualTo(cell.Bottom));
            Assert.That(label.Left, Is.GreaterThanOrEqualTo(cell.Left));
            Assert.That(label.Right, Is.LessThanOrEqualTo(cell.Right));
        }
    }
}
