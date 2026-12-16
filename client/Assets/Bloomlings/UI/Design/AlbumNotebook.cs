using System;
using Bloomlings.Client.Meta.Album;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The Scene Album's page in the owner's notebook (the owner's mockup and pictures of 2026-12-16), screen pixels with y
    /// down:
    /// <list type="bullet">
    /// <item><description><see cref="Header"/>: the pages' header row (back, the "Scene Album" sign) with All Scenes' blue
    /// button at the right (<see cref="Contents"/>, the back button's mirror) and its red count of new pictures
    /// (<see cref="Counter"/>).</description></item>
    /// <item><description><see cref="Notebook"/>: the owner's notebook between the header and the bottom menu, drawn at
    /// <see cref="Scale"/> of its picture (<see cref="AlbumNotebook.Frame"/>); its page (<see cref="Content"/>) holds the
    /// scene's name and "1 / 6" (<see cref="Title"/>, <see cref="TitleName"/>, <see cref="TitleIndex"/>), the scene with
    /// round corners and the medallions, the progress bar and the chest under it (<see cref="Page"/>: the album page's
    /// regions, whose <see cref="AlbumRegions.Card"/> is the page and whose ‹ › are the turn arrows).</description></item>
    /// <item><description><see cref="Previous"/>, <see cref="Next"/>: the owner's turn arrows over the notebook's left and
    /// right edges on the scene's middle, each with its red dot when new pictures lie that way (<see cref="Dot"/>).</description></item>
    /// </list>
    /// A turn folds the page over (<see cref="AlbumNotebook.Fold"/>; <see cref="Step"/> is the earlier slide's, kept for the
    /// Unity card). Engine-free.
    /// </summary>
    public sealed record AlbumNotebookRegions(
        AlbumRegions Page,
        Box Contents,
        Box Counter,
        Box Notebook,
        float Scale,
        Box Content,
        Box Title,
        Box TitleName,
        Box TitleIndex,
        Box Previous,
        Box Next,
        float Step)
    {
        public float W => Page.W;

        public Box Safe => Page.Safe;

        public PageHeader Header => Page.Header;

        /// <summary>The scene, contain-fitted (never cropped) between the title and the medallions.</summary>
        public Box Scene => Page.Scene;

        /// <summary>The red dot on a turn arrow's outer top corner (0.042 W): the top right of the ›, the top left of the ‹.</summary>
        public Box Dot(bool next)
        {
            Box arrow = next ? Next : Previous;
            float side = W * 0.042f;
            float x = next ? arrow.Right - (W * 0.03f) : arrow.Left + (W * 0.03f);
            return Box.FromCenter(x, arrow.Top + (W * 0.018f), side, side);
        }

        /// <summary>A turn arrow's touch box: the arrow, at least the touch minimum each way.</summary>
        public Box ArrowTouch(bool next)
        {
            Box arrow = next ? Next : Previous;
            return Box.FromCenter(arrow.CenterX, arrow.CenterY, Math.Max(arrow.Width, Page.TouchMin), Math.Max(arrow.Height, Page.TouchMin));
        }
    }

    /// <summary>
    /// All Scenes, the album's contents (the owner's mockup of 2026-12-16): the same header with the book at the right
    /// (<see cref="Book"/>, back to the page), the notebook, the title "All Scenes" (<see cref="Title"/>) and a list of
    /// cards two to a row that scrolls in <see cref="Viewport"/> (<see cref="Card"/>): each a raised cream card with the scene's
    /// picture (<see cref="Thumb"/>), its name (<see cref="Name"/>) and its count on a green pill (<see cref="Pill"/>); the
    /// "N NEW" ribbon over the picture's top left (<see cref="Ribbon"/>), the check or the waiting chest over its top right
    /// (<see cref="Badge"/>) and the gold padlock on a locked scene (<see cref="Padlock"/>). Engine-free.
    /// </summary>
    public sealed record AlbumContentsRegions(
        Box Safe,
        float W,
        PageHeader Header,
        Box Book,
        Box Notebook,
        float Scale,
        Box Content,
        Box Title,
        Box Viewport,
        float CardWidth,
        float CardHeight,
        float Gap,
        float RowGap,
        float TouchMin)
    {
        /// <summary>Card <paramref name="index"/> (two to a row, in album order) with the list scrolled by <paramref name="offset"/> pixels.</summary>
        public Box Card(int index, float offset = 0f)
        {
            int row = index / 2;
            int column = index % 2;
            float left = Viewport.CenterX - (CardWidth + (Gap / 2f)) + (column * (CardWidth + Gap));
            float top = Viewport.Top + (W * 0.035f) + (row * (CardHeight + RowGap)) - offset;
            return new Box(left, top, left + CardWidth, top + CardHeight);
        }

        /// <summary>How far the list of <paramref name="count"/> cards scrolls: 0 while it fits.</summary>
        public float Maximum(int count)
        {
            int rows = (count + 1) / 2;
            float height = (W * 0.06f) + (rows * CardHeight) + (Math.Max(0, rows - 1) * RowGap);
            return Math.Max(0f, height - Viewport.Height);
        }

        /// <summary>The scene's picture on <paramref name="card"/>: 0.025 W in, 1.31 times as wide as tall.</summary>
        public Box Thumb(Box card)
        {
            float inset = W * 0.022f;
            float width = card.Width - (2f * inset);
            return new Box(card.Left + inset, card.Top + inset, card.Right - inset, card.Top + inset + (width / AlbumNotebook.ThumbAspect));
        }

        /// <summary>The scene's name under the picture; a locked scene's (no pill) in the middle of the room left.</summary>
        public Box Name(Box card, bool locked)
        {
            Box thumb = Thumb(card);
            float height = W * 0.052f;
            float top = locked ? ((thumb.Bottom + card.Bottom) / 2f) - (height / 2f) : thumb.Bottom + (W * 0.008f);
            return new Box(card.Left + (W * 0.015f), top, card.Right - (W * 0.015f), top + height);
        }

        /// <summary>The count's green pill under the name: 0.56 of the card wide, 0.05 W tall.</summary>
        public Box Pill(Box card)
        {
            Box name = Name(card, false);
            float height = W * 0.05f;
            return Box.FromCenter(card.CenterX, name.Bottom + (W * 0.006f) + (height / 2f), card.Width * 0.56f, height);
        }

        /// <summary>The "N NEW" ribbon over the picture's top left: 0.054 W tall from 0.012 W left of the picture.</summary>
        public Box Ribbon(Box card, float width)
        {
            Box thumb = Thumb(card);
            float height = W * 0.054f;
            return new Box(thumb.Left - (W * 0.012f), thumb.Top - (W * 0.004f), thumb.Left - (W * 0.012f) + width, thumb.Top - (W * 0.004f) + height);
        }

        /// <summary>The check, or the waiting chest, over the picture's top right corner (0.075 W).</summary>
        public Box Badge(Box card)
        {
            Box thumb = Thumb(card);
            float side = W * 0.075f;
            return Box.FromCenter(thumb.Right - (W * 0.006f), thumb.Top + (W * 0.006f), side, side);
        }

        /// <summary>The gold padlock in the middle of a locked scene's picture, 0.48 of its height.</summary>
        public Box Padlock(Box card)
        {
            Box thumb = Thumb(card);
            float side = thumb.Height * 0.48f;
            return Box.FromCenter(thumb.CenterX, thumb.CenterY, side, side);
        }

        /// <summary>A card's touch box: the card, clipped to the viewport.</summary>
        public Box Touch(Box card) => new Box(card.Left, Math.Max(card.Top, Viewport.Top), card.Right, Math.Min(card.Bottom, Viewport.Bottom));
    }

    /// <summary>
    /// The Scene Album in the owner's notebook (the owner's mockup and pictures of 2026-12-16, «нужно поменять дизайн
    /// альбома»), both the page (<see cref="Page"/>) and All Scenes (<see cref="Contents"/>), and how the notebook's picture
    /// is drawn: the owner's notebook (<c>Album/notebook-frame.png</c>, its rings taken off by
    /// <c>tools/album/prepare_notebook.py</c>) as three bands, its top (<see cref="FrameTop"/>, the bookmark) and bottom
    /// (<see cref="FrameBottom"/>, the pages' edges) kept whole at the notebook's width and its middle stretched up or down
    /// (nothing stretches sideways), with the ring (<c>notebook-ring.png</c>) laid three times on the cover
    /// (<see cref="RingTops"/>). The turn arrows are the owner's (<c>arrow-left-green.png</c> …): green where the album turns,
    /// cream at its ends; a red dot over one says new pictures lie that way. A page's new pictures pulse in their medallions
    /// (<see cref="Pulse"/>). Engine-free.
    /// </summary>
    public static class AlbumNotebook
    {
        /// <summary>The notebook picture's size, in its pixels.</summary>
        public const float FrameWidth = 977f;

        public const float FrameHeight = 1592f;

        /// <summary>The picture's top band kept whole (the cover's top and the bookmark) and its bottom band (the pages' edges).</summary>
        public const float FrameTop = 190f;

        public const float FrameBottom = 190f;

        /// <summary>The ring picture's box on the notebook picture (the first ring with its shadow) and each ring's top.</summary>
        public const float RingWidth = 136f;

        public const float RingHeight = 128f;

        public static readonly float[] RingTops = { 155f, 488f, 839f };

        /// <summary>The page's room for the content inside the notebook picture: from the left (past the rings), the top, the right and the bottom.</summary>
        public const float PageLeft = 122f;

        public const float PageTop = 96f;

        public const float PageRight = 74f;

        public const float PageBottom = 112f;

        /// <summary>A thumbnail's width over its height in All Scenes (the mockup's cards).</summary>
        public const float ThumbAspect = 1.31f;

        /// <summary>The notebook's width as a share of W.</summary>
        public const float WidthShare = 0.955f;

        /// <summary>The scene's corner radius on the page, as a share of W.</summary>
        public const float SceneRadiusShare = 0.04f;

        /// <summary>One breath of a new picture's medallion, in seconds, and how much it grows.</summary>
        public const float PulseSeconds = 1.1f;

        public const float PulseGrowth = 0.07f;

        /// <summary>The ring's picture, the arrows' pictures and the padlock, in the album's folder.</summary>
        public const string FramePicture = "notebook-frame";

        public const string RingPicture = "notebook-ring";

        public const string PadlockPicture = "padlock";

        /// <summary>The turn arrow's picture: green where the album turns, cream at its ends (<paramref name="active"/>).</summary>
        public static string ArrowPicture(bool next, bool active) => "arrow-" + (next ? "right" : "left") + "-" + (active ? "green" : "cream");

        /// <summary>
        /// The page for a scene canvas of <paramref name="canvasWidth"/> × <paramref name="canvasHeight"/>, in shares of the safe
        /// width W: the pages' header with All Scenes' button mirroring the back button and its count (0.42 of the button)
        /// over its top right; the notebook <see cref="WidthShare"/> W wide from 0.03 W under the header to 0.025 W over the
        /// bottom menu; on its page the title row 0.09 W tall (the name between two 0.17 W margins, "1 / 6" in the right
        /// one); at the page's foot the strip 0.25 W tall (the medallions of 0.135 W on a row 0.075 W under its top, the bar
        /// 0.06 W tall 0.195 W under its top, the chest 0.235 W at its right); the scene contain-fitted between them; the
        /// arrows 0.105 W × 0.14 W, 0.042 W in from the notebook's sides, on the scene's middle.
        /// </summary>
        public static AlbumNotebookRegions Page(float width, float height, Insets insets, int canvasWidth, int canvasHeight)
        {
            ReferenceStoreRegions store = ScreenLayout.ReferenceStore(width, height, insets, hasCosmetics: false, hasStatus: false);
            Box safe = store.Safe;
            float w = store.W;
            float unit = DesignTokens.ScaleFor(width, height);
            float touch = DesignTokens.Size.TouchMin * unit;
            PageHeader header = store.Header;
            Box contents = Mirror(safe, header.Back);
            float side = contents.Width;
            Box counter = Box.FromCenter(contents.Right - (side * 0.1f), contents.Top + (side * 0.1f), side * 0.42f, side * 0.42f);
            (Box notebook, float k, Box content) = Book(safe, w, header, store.NavTop);
            var title = new Box(content.Left, content.Top, content.Right, content.Top + (0.09f * w));
            var titleName = new Box(content.Left + (0.17f * w), title.Top, content.Right - (0.17f * w), title.Bottom);
            var titleIndex = new Box(content.Right - (0.17f * w), title.Top, content.Right - (0.01f * w), title.Bottom);
            var strip = new Box(content.Left, content.Bottom - (0.25f * w), content.Right, content.Bottom);
            float barY = strip.Top + (0.195f * w);
            var chest = Box.FromCenter(strip.Right - (0.115f * w), strip.Top + (0.12f * w), 0.235f * w, 0.235f * w);
            var bar = new Box(strip.Left + (0.012f * w), barY - (0.03f * w), chest.CenterX, barY + (0.03f * w));
            float top = title.Bottom + (0.012f * w);
            float bottom = strip.Top - (0.02f * w);
            float aspect = canvasWidth / (float)Math.Max(1, canvasHeight);
            float sceneHeight = Math.Max(1f, Math.Min(bottom - top, (content.Width - (0.02f * w)) / aspect));
            float sceneWidth = sceneHeight * aspect;
            float sceneTop = top + ((bottom - top - sceneHeight) / 2f);
            var scene = new Box(content.CenterX - (sceneWidth / 2f), sceneTop, content.CenterX + (sceneWidth / 2f), sceneTop + sceneHeight);
            float step = content.Width + (0.04f * w);
            var previous = Box.FromCenter(notebook.Left + (0.042f * w), scene.CenterY, 0.105f * w, 0.14f * w);
            var next = Box.FromCenter(notebook.Right - (0.042f * w), scene.CenterY, 0.105f * w, 0.14f * w);
            var empty = new Box(content.Left, content.Top, content.Left, content.Top);
            var page = new AlbumRegions(safe, w, header, title, content, scene, step, previous, next, strip, bar, chest, empty, titleIndex, store.NavTop, touch, 0.075f, 0.135f);
            return new AlbumNotebookRegions(page, contents, counter, notebook, k, content, title, titleName, titleIndex, previous, next, step);
        }

        /// <summary>
        /// All Scenes, in shares of W: the same header with the book at the right, the same notebook; the title row 0.1 W tall;
        /// the cards two to a row, 0.035 W apart (0.022 W between rows), 0.015 W in from the page's sides, each the
        /// thumbnail (<see cref="ThumbAspect"/>) over the name and the pill; the list scrolls under the title.
        /// </summary>
        public static AlbumContentsRegions Contents(float width, float height, Insets insets)
        {
            ReferenceStoreRegions store = ScreenLayout.ReferenceStore(width, height, insets, hasCosmetics: false, hasStatus: false);
            Box safe = store.Safe;
            float w = store.W;
            float unit = DesignTokens.ScaleFor(width, height);
            float touch = DesignTokens.Size.TouchMin * unit;
            PageHeader header = store.Header;
            (Box notebook, float k, Box content) = Book(safe, w, header, store.NavTop);
            var title = new Box(content.Left, content.Top, content.Right, content.Top + (0.1f * w));
            var viewport = new Box(content.Left, title.Bottom, content.Right, content.Bottom);
            float gap = 0.035f * w;
            float cardWidth = (content.Width - (2f * 0.015f * w) - gap) / 2f;
            float thumb = (cardWidth - (2f * 0.022f * w)) / ThumbAspect;
            float cardHeight = (0.022f * w) + thumb + (0.008f * w) + (0.052f * w) + (0.006f * w) + (0.05f * w) + (0.022f * w);
            return new AlbumContentsRegions(safe, w, header, Mirror(safe, header.Back), notebook, k, content, title, viewport, cardWidth, cardHeight, gap, 0.022f * w, touch);
        }

        /// <summary>
        /// The notebook <see cref="WidthShare"/> W wide between the header and the bottom menu (never shorter than its two
        /// whole bands), its scale (the screen's pixels per picture pixel) and its page's room for the content.
        /// </summary>
        private static (Box Notebook, float Scale, Box Content) Book(Box safe, float w, PageHeader header, float navTop)
        {
            float bookWidth = WidthShare * w;
            float k = bookWidth / FrameWidth;
            float top = header.Row.Bottom + (0.03f * w);
            float bottom = Math.Max(top + ((FrameTop + FrameBottom + 40f) * k), navTop - (0.025f * w));
            var notebook = new Box(safe.CenterX - (bookWidth / 2f), top, safe.CenterX + (bookWidth / 2f), bottom);
            var content = new Box(notebook.Left + (PageLeft * k), notebook.Top + (PageTop * k), notebook.Right - (PageRight * k), notebook.Bottom - (PageBottom * k));
            return (notebook, k, content);
        }

        /// <summary>The back button mirrored to the safe area's right (All Scenes' button, the book).</summary>
        private static Box Mirror(Box safe, Box back) => Box.FromCenter(safe.Right - (back.CenterX - safe.Left), back.CenterY, back.Width, back.Height);

        /// <summary>
        /// The notebook picture's three bands on <paramref name="notebook"/> drawn at <paramref name="scale"/>: each band's
        /// rows of the picture and its box on the screen (the top and the bottom whole, the middle stretched).
        /// </summary>
        public static (Box Source, Box Target)[] Frame(Box notebook, float scale)
        {
            float top = (float)Math.Round(notebook.Top + (FrameTop * scale));
            float bottom = (float)Math.Round(notebook.Bottom - (FrameBottom * scale));
            return new[]
            {
                (new Box(0f, 0f, FrameWidth, FrameTop), new Box(notebook.Left, notebook.Top, notebook.Right, top)),
                (new Box(0f, FrameTop, FrameWidth, FrameHeight - FrameBottom), new Box(notebook.Left, top, notebook.Right, bottom)),
                (new Box(0f, FrameHeight - FrameBottom, FrameWidth, FrameHeight), new Box(notebook.Left, bottom, notebook.Right, notebook.Bottom)),
            };
        }

        /// <summary>
        /// The three rings on <paramref name="notebook"/> at <paramref name="scale"/>: each at its place on the picture, moved
        /// with the stretch of the middle band (a ring's middle keeps its share of the middle band).
        /// </summary>
        public static Box[] Rings(Box notebook, float scale)
        {
            var rings = new Box[RingTops.Length];
            float middle = FrameHeight - FrameTop - FrameBottom;
            float stretched = notebook.Height - ((FrameTop + FrameBottom) * scale);
            for (int i = 0; i < rings.Length; i++)
            {
                float centre = RingTops[i] + (RingHeight / 2f);
                float y = centre <= FrameTop
                    ? notebook.Top + (centre * scale)
                    : notebook.Top + (FrameTop * scale) + ((centre - FrameTop) / middle * stretched);
                rings[i] = new Box(notebook.Left, y - (RingHeight * scale / 2f), notebook.Left + (RingWidth * scale), y + (RingHeight * scale / 2f));
            }

            return rings;
        }

        /// <summary>
        /// Where the whole canvas of <paramref name="scene"/> is drawn so it covers <paramref name="thumb"/> (cropped, never
        /// squeezed), its objects as much in view as can be: the crop's middle on the middle of the objects' boxes, kept inside
        /// the canvas.
        /// </summary>
        public static Box ThumbScene(Box thumb, AlbumScene scene)
        {
            float k = Math.Max(thumb.Width / Math.Max(1, scene.CanvasWidth), thumb.Height / Math.Max(1, scene.CanvasHeight));
            float width = scene.CanvasWidth * k;
            float height = scene.CanvasHeight * k;
            float top = float.MaxValue;
            float bottom = float.MinValue;
            float left = float.MaxValue;
            float right = float.MinValue;
            foreach (AlbumObject item in scene.Objects)
            {
                top = Math.Min(top, item.Y);
                bottom = Math.Max(bottom, item.Y + item.Height);
                left = Math.Min(left, item.X);
                right = Math.Max(right, item.X + item.Width);
            }

            float cx = scene.Objects.Count == 0 ? scene.CanvasWidth / 2f : (left + right) / 2f;
            float cy = scene.Objects.Count == 0 ? scene.CanvasHeight / 2f : (top + bottom) / 2f;
            float x = thumb.CenterX - (cx * k);
            float y = thumb.CenterY - (cy * k);
            x = Math.Min(thumb.Left, Math.Max(thumb.Right - width, x));
            y = Math.Min(thumb.Top, Math.Max(thumb.Bottom - height, y));
            return new Box(x, y, x + width, y + height);
        }

        /// <summary>A new picture's medallion's scale <paramref name="seconds"/> after its page showed: a gentle breath (1 to 1.07).</summary>
        public static float Pulse(float seconds) => 1f + (PulseGrowth * 0.5f * (1f - (float)Math.Cos(2.0 * Math.PI * Math.Max(0f, seconds) / PulseSeconds)));

        /// <summary>
        /// The notebook picture's top sheet, the page that turns (the owner's word of 2026-12-16, «надо сделать анимацию
        /// перелистывания»), in its pixels: its left edge by the rings, its top, right and bottom edges over the sheets under
        /// it, and its corners' radius.
        /// </summary>
        public const float SheetLeft = 66f;

        public const float SheetTop = 70f;

        public const float SheetRight = 932f;

        public const float SheetBottom = 1494f;

        public const float SheetRadius = 56f;

        /// <summary>A page turn's length, in seconds, and its fold's lean at the start, in degrees (the bottom corner lifts first).</summary>
        public const float TurnSeconds = 0.62f;

        public const float TurnLean = 18f;

        /// <summary>
        /// The widest shadow the turning page casts on the page under it, the light along its fold and its edge, as shares of W.
        /// </summary>
        public const float TurnShadowShare = 0.09f;

        public const float TurnFoldLightShare = 0.1f;

        public const float TurnEdgeShare = 0.004f;

        /// <summary>The top sheet on <paramref name="notebook"/> drawn at <paramref name="scale"/> (its top and bottom in the whole bands).</summary>
        public static Box Sheet(Box notebook, float scale) => new Box(
            notebook.Left + (SheetLeft * scale),
            notebook.Top + (SheetTop * scale),
            notebook.Right - ((FrameWidth - SheetRight) * scale),
            notebook.Bottom - ((FrameHeight - SheetBottom) * scale));

        /// <summary>
        /// How far a page has turned <paramref name="seconds"/> after a turn began: 0 lying, 1 over at the rings, eased in
        /// and out (the corner lifts, the page swings over, it settles); 1 from <see cref="TurnSeconds"/> on.
        /// </summary>
        public static float Turned(float seconds)
        {
            if (!(seconds > 0f))
            {
                return 0f;
            }

            if (seconds >= TurnSeconds)
            {
                return 1f;
            }

            return 0.5f - (0.5f * (float)Math.Cos(Math.PI * seconds / TurnSeconds));
        }

        /// <summary>
        /// The fold of the page on <paramref name="sheet"/> turned <paramref name="turned"/> (0 to 1): at 0 it just touches the
        /// sheet's bottom right corner, leaning <see cref="TurnLean"/> (its bottom further left), then it sweeps left and
        /// straightens, standing on the sheet's left edge by the rings at 1. Its point is on the sheet's middle height.
        /// </summary>
        public static PageFold Fold(Box sheet, float turned)
        {
            float u = Math.Max(0f, Math.Min(1f, turned));
            float lean = TurnLean * (1f - u);
            float reach = (float)Math.Tan(TurnLean * Math.PI / 180.0) * sheet.Height / 2f;
            float x = (sheet.Right + reach) + ((sheet.Left - (sheet.Right + reach)) * u);
            return new PageFold(x, sheet.CenterY, lean);
        }

        /// <summary>The shadow's width on the page under the turning one when it has turned <paramref name="turned"/>: none lying or over, widest half way.</summary>
        public static float ShadowWidth(float turned, float w) => w * TurnShadowShare * (float)Math.Sin(Math.PI * Math.Max(0f, Math.Min(1f, turned)));
    }

    /// <summary>
    /// A page turn's fold (<see cref="AlbumNotebook.Fold"/>): the straight line the turning page is folded along, through
    /// (<see cref="X"/>, <see cref="Y"/>), its downward direction turned <see cref="Degrees"/> clockwise from straight down
    /// (so its bottom leans left). The part of the page on its turned side (<see cref="Side"/> above 0, the right) is folded
    /// over onto the page as its mirror image across the line (<see cref="Mirror"/>), showing the page's back; the rest
    /// still lies. Screen pixels with y down. Engine-free.
    /// </summary>
    public readonly struct PageFold
    {
        public PageFold(float x, float y, float degrees)
        {
            X = x;
            Y = y;
            Degrees = degrees;
        }

        public float X { get; }

        public float Y { get; }

        public float Degrees { get; }

        /// <summary>The fold's normal toward the turned side: (cos, sin) of <see cref="Degrees"/>.</summary>
        public float Nx => (float)Math.Cos(Degrees * Math.PI / 180.0);

        public float Ny => (float)Math.Sin(Degrees * Math.PI / 180.0);

        /// <summary>How far (x, y) lies from the fold on its turned side (below 0 on the lying side).</summary>
        public float Side(float x, float y) => ((x - X) * Nx) + ((y - Y) * Ny);

        /// <summary>The point (x, y) folded over: its mirror image across the fold.</summary>
        public (float X, float Y) Mirror(float x, float y)
        {
            float d = Side(x, y);
            return (x - (2f * d * Nx), y - (2f * d * Ny));
        }
    }
}
