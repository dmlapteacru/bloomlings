using System;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// One of the owner's tables of Slingshot+ (2026-12-14) as fitted to the physics table by
    /// <c>tools/slingshot-skins/prepare_scene.py</c> (its record <c>tools/slingshot-skins/scene.json</c>): the picture's name
    /// (<see cref="OwnerPictures.SlingshotTable"/>), the row of its canvas where only its legs go on (above it the top with
    /// its cloth and apron, the top slice), and its front legs' feet across the table (view-plane U, cells), where the page
    /// stands their order proxies.
    /// </summary>
    public sealed class SlingshotTablePicture
    {
        public SlingshotTablePicture(string cloth, int legsTop, float leftLegFrom, float leftLegTo, float rightLegFrom, float rightLegTo)
        {
            Picture = OwnerPictures.SlingshotTable(cloth);
            LegsTop = legsTop;
            LeftLeg = (leftLegFrom, leftLegTo);
            RightLeg = (rightLegFrom, rightLegTo);
        }

        /// <summary>The picture in the Decor folder (<c>slingshot-table-yellow</c>, …).</summary>
        public string Picture { get; }

        /// <summary>The canvas row (master px from its top) where the legs' slices start.</summary>
        public int LegsTop { get; }

        /// <summary>The front-left leg's foot across the table (U, cells; the physics top runs from 0 to its width).</summary>
        public (float From, float To) LeftLeg { get; }

        /// <summary>The front-right leg's foot across the table.</summary>
        public (float From, float To) RightLeg { get; }
    }

    /// <summary>
    /// The owner's scene of Slingshot+'s page (the owner's pictures of 2026-12-14; plan slingshot-skins §3): the spring-fair
    /// background behind everything, still when the world shakes; one of four tables with tablecloths drawn in three slices
    /// at the physics table's place (the top with its cloth and apron, the left legs, the right legs), each at its piece's
    /// turn in the volumes' far-to-near order; and the "Twig's Slingshot" logo in the header's title place. Engine-free: the
    /// numbers here are the fitting tool's (<c>tools/slingshot-skins/prepare_scene.py</c>), the page draws them.
    /// <para>Every table lies on one canvas of <see cref="CanvasWidth"/> × <see cref="CanvasHeight"/> px at
    /// <see cref="CanvasCell"/> px a cell whose top-left corner is the view-plane point (<see cref="CanvasU"/>,
    /// <see cref="CanvasV"/>): its top face is the physics top's projected rectangle (U from 0 to 5.4 with a small overhang,
    /// V from +0.30 to −0.30), and its front legs' feet are on the floor (y −2.15) at z −1.0.</para>
    /// </summary>
    public static class SlingshotScenePictures
    {
        /// <summary>The fitted tables' canvas (master px) and its scale.</summary>
        public const int CanvasWidth = 1190, CanvasHeight = 539;

        public const float CanvasCell = 192f;

        /// <summary>The canvas's left edge on the view plane (U, cells): 0.4 cell left of the physics top's left end.</summary>
        public const float CanvasU = -0.4f;

        /// <summary>
        /// The view the pictures were fitted to (16° from above) and the ground their feet are on: the table as an object of 2026-12-22
        /// stands lower and is seen from 10°, so the pictures, kept to compare, stand a little off it.
        /// </summary>
        public const float MadePitch = 0.28f, MadeFloorY = -2.15f;

        /// <summary>The canvas's top edge on the view plane (V, cells): 0.1 cell over the top's back edge.</summary>
        public static readonly float CanvasV = (PhysicsView.TableDepth / 2f * (float)Math.Sin(MadePitch)) + 0.1f;

        /// <summary>Where the front legs' front faces stand (z): a little inside the top's front edge (−1.1); their feet are on the floor there.</summary>
        public const float LegFrontZ = -1.0f;

        /// <summary>How deep a leg proxy is (z, cells), from <see cref="LegFrontZ"/> back.</summary>
        public const float LegDepth = 0.3f;

        /// <summary>The four tables (the fitting tool's numbers).</summary>
        public static readonly SlingshotTablePicture Yellow = new SlingshotTablePicture("yellow", 372, 0.370f, 0.938f, 4.450f, 5.023f);

        public static readonly SlingshotTablePicture Red = new SlingshotTablePicture("red", 316, 0.271f, 0.796f, 4.586f, 5.121f);

        public static readonly SlingshotTablePicture Pink = new SlingshotTablePicture("pink", 329, 0.306f, 0.804f, 4.570f, 5.073f);

        public static readonly SlingshotTablePicture Blue = new SlingshotTablePicture("blue", 328, 0.301f, 0.827f, 4.560f, 5.091f);

        /// <summary>Every table picture.</summary>
        public static readonly SlingshotTablePicture[] Tables = { Yellow, Red, Pink, Blue };

        /// <summary>
        /// The tables the stages take in turn, the one place to change it: stage 1 yellow, 2 red, 3 pink, 4 blue, then round
        /// again (5 yellow, 6 red).
        /// </summary>
        public static readonly SlingshotTablePicture[] StageTables = { Yellow, Red, Pink, Blue };

        /// <summary>The table of a stage (from 0).</summary>
        public static SlingshotTablePicture TableFor(int stage) => StageTables[((stage % StageTables.Length) + StageTables.Length) % StageTables.Length];

        /// <summary>The background's size as made (px; the build may store it smaller, the aspect is what counts).</summary>
        public const int BackgroundWidth = 897, BackgroundHeight = 1752;

        /// <summary>
        /// The background's lawn row where things land, as a share of its height (row 1320 of the owner's second picture's
        /// 1752, measured by eye): on a page that leaves room it is put on the floor line under the table's front edge; on
        /// phones the picture covers the page's height and it lands near it.
        /// </summary>
        public const float BackgroundGround = 1320f / BackgroundHeight;

        /// <summary>Where the background's open lawn starts in front of the fair's tents and target (row 940 of 1752), as a share of its height.</summary>
        public const float BackgroundLawn = 940f / BackgroundHeight;

        /// <summary>The whole table canvas on the page, its master px scaled to the page's cells.</summary>
        public static Box TableBox(VolumeViewport view)
        {
            float k = view.Scale / CanvasCell;
            float left = view.X(CanvasU), top = view.Y(CanvasV);
            return new Box(left, top, left + (CanvasWidth * k), top + (CanvasHeight * k));
        }

        /// <summary>The slices of a table: the top with its cloth and apron, the left legs, the right legs (split at the canvas's middle).</summary>
        public enum Slice
        {
            Top,
            LeftLegs,
            RightLegs,
        }

        /// <summary>A slice's part of the canvas, in master px (scale it to the stored picture's size before drawing).</summary>
        public static Box Source(SlingshotTablePicture table, Slice slice) => slice switch
        {
            Slice.Top => new Box(0f, 0f, CanvasWidth, table.LegsTop),
            Slice.LeftLegs => new Box(0f, table.LegsTop, CanvasWidth / 2f, CanvasHeight),
            _ => new Box(CanvasWidth / 2f, table.LegsTop, CanvasWidth, CanvasHeight),
        };

        /// <summary>Where a slice goes on the page (the same part of <see cref="TableBox"/>).</summary>
        public static Box Place(SlingshotTablePicture table, Slice slice, VolumeViewport view)
        {
            Box whole = TableBox(view);
            float k = whole.Width / CanvasWidth;
            Box s = Source(table, slice);
            return new Box(whole.Left + (s.Left * k), whole.Top + (s.Top * k), whole.Left + (s.Right * k), whole.Top + (s.Bottom * k));
        }

        /// <summary>A master-px box scaled to a stored picture of <paramref name="width"/> × <paramref name="height"/> (the APK may keep it smaller).</summary>
        public static Box Scaled(Box master, int width, int height)
        {
            float sx = width / (float)CanvasWidth, sy = height / (float)CanvasHeight;
            return new Box(master.Left * sx, master.Top * sy, master.Right * sx, master.Bottom * sy);
        }

        /// <summary>The view-plane V of a canvas row (master px from its top).</summary>
        public static float RowV(float row) => CanvasV - (row / CanvasCell);

        /// <summary>The view-plane U of a canvas column.</summary>
        public static float ColumnU(float column) => CanvasU + (column / CanvasCell);

        /// <summary>
        /// The background on the page (the whole screen, <paramref name="page"/>): cover-fitted and centred across, as low or
        /// high as puts its lawn row (<see cref="BackgroundGround"/>) on <paramref name="floorY"/> (the floor line under the
        /// table's front edge) while it still covers the page; a picture of <paramref name="width"/> × <paramref name="height"/>.
        /// </summary>
        public static Box Backdrop(Box page, float floorY, int width, int height)
        {
            float w = Math.Max(1, width), h = Math.Max(1, height);
            float scale = Math.Max(page.Width / w, page.Height / h);
            float drawnH = h * scale, drawnW = w * scale;
            float top = floorY - (BackgroundGround * drawnH);
            top = Math.Min(page.Top, Math.Max(page.Bottom - drawnH, top));
            float left = page.CenterX - (drawnW / 2f);
            return new Box(left, top, left + drawnW, top + drawnH);
        }

        /// <summary>The owner's logo picture's aspect (<see cref="OwnerPictures.SlingshotLogo"/>, 768 × 317): its header place is laid out to it.</summary>
        public const float LogoAspect = 768f / 317f;

        /// <summary>
        /// The logo's box in the header (<see cref="SlingshotPhysicsLook.Page"/>): the title's place between the info button and
        /// the close, the timer's pill under it; the logo is fitted inside, its aspect kept.
        /// </summary>
        public static Box LogoBox(SlingshotRegions r, float u) => r.Title;
    }
}
