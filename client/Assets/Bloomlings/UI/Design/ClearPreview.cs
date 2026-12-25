using System;
using System.Collections.Generic;
using Bloomlings.Core.Rounds;
using Bloomlings.Core.Variants;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The Store card's live preview of a clearing style (spec 005 FR-038, contracts/look.md §6.12): a small board of
    /// <see cref="Columns"/> × <see cref="Rows"/> tiles of one variant with an arch under its middle column and one
    /// slot below, cleared by a line of Bloomlings in the style and scheduled as the board is (the same trip time, the
    /// line gap, each walker waiting for its way), then laid again, in a loop of <see cref="Period"/> seconds. In cell
    /// units with y down: the tiles fill x 0–5, y 0–3, the arch's door is at (2.5, 3) and the slot's seat at
    /// <see cref="Seat"/>. Engine-free; the hosts draw the tiles, the ground, the arch and the slot, then the look.
    /// </summary>
    public sealed class ClearPreview
    {
        public const int Columns = 5;
        public const int Rows = 3;

        /// <summary>
        /// The walkers' size in the Shop's scenes, in cubes: a little over a cube, so both the walker and what it does to its cube
        /// are seen (a level's 1.4 and more, <see cref="ClearStyles.WalkerCubes"/>, hides the act on a board of five cubes). They are
        /// the level's own walkers, the flat leaf, flower and drop with a face, happy, each in its cube's colour, never the 3D
        /// heroes (the owner's word of 2026-12-24: "in the Shop's animations the heroes themselves take part, but in the game not
        /// they but their classic counterparts; show the real classics").
        /// </summary>
        public const float WalkerCubes = 1.15f;

        /// <summary>The pause after the last clear before the board is laid again.</summary>
        public const float Rest = 1.8f;

        private static readonly Dictionary<ClearStyle, ClearPreview> Made = new Dictionary<ClearStyle, ClearPreview>();
        private static readonly Dictionary<ClearStyle, ClearPreview> CatalogMade = new Dictionary<ClearStyle, ClearPreview>();

        private readonly List<Trip> _trips = new List<Trip>();

        /// <param name="cubes">The level's cubes the scene is laid of (<see cref="Cubes"/>); null: the variants' own tiles.</param>
        public ClearPreview(ClearStyle style, bool colorful = false, int columns = Columns, int rows = Rows, BoardCubeLook? cubes = null)
        {
            Cubes = cubes;
            Style = style;
            Variant = VariantOf(style);
            Colorful = colorful;
            BoardColumns = columns;
            BoardRows = rows;
            Schedule();
            float end = 0f;
            foreach (Trip trip in _trips)
            {
                end = Math.Max(end, trip.Start + trip.Arrival);
            }

            Period = end + (Colorful ? .5f : Rest);
        }

        public ClearStyle Style { get; }

        /// <summary>The tiles' variant (a different one for each style, so the cards differ).</summary>
        public VariantId Variant { get; }
        public bool Colorful { get; }

        /// <summary>
        /// The level's oblique cubes the scene is laid of, smooth and in the level's own colours (the owner's word of 2026-12-24 on the
        /// Shop's previews: "make them smooth", as on the levels), or null for the variants' tiles with their icons (the older cards).
        /// </summary>
        public BoardCubeLook? Cubes { get; }

        /// <summary>A row's height in cells: a level's rows stand closer than its columns, so the last row's front fits the scene too.</summary>
        public float RowPitch => Cubes?.RowShare ?? 1f;

        /// <summary>The cubes' own height in cells: the rows and, under the last one, its front.</summary>
        public float BoardHeight => (BoardRows * RowPitch) + (Cubes?.Overhang ?? 0f);

        /// <summary>The round material of the cube at (column, row) in a scene of the level's cubes, else -1: the leaf's green, the petal's pink and the water's blue.</summary>
        public int MaterialAt(int column, int row) => Cubes == null ? -1 : MaterialOf(VariantAt(column, row));

        private static int MaterialOf(VariantId variant) => RoundMaterial.IndexOf(variant.Equals(VariantId.Flower) ? 'P' : variant.Equals(VariantId.Water) ? 'B' : 'G');
        public int BoardColumns { get; }
        public int BoardRows { get; }
        public int DoorColumn => BoardColumns / 2;
        public (float X,float Y) DoorAt => (DoorColumn+.5f,BoardRows);
        public Box SlotAt => Slot.Offset(0,BoardRows-Rows);
        public Box SeatAt => Seat.Offset(0,BoardRows-Rows);
        public Box ViewBounds => Colorful ? new Box(-.24f,-.24f,BoardColumns+.24f,BoardRows+.50f) : Bounds;
        public VariantId VariantAt(int column,int row) => !Colorful ? Variant : (column+row*2)%3==0 ? VariantId.Flower : (column+row*2)%3==1 ? VariantId.Leaf : VariantId.Water;

        /// <summary>The loop's length, in seconds.</summary>
        public float Period { get; }

        /// <summary>The entry cell's column (the bottom row's middle); the arch stands below it.</summary>
        public static int EntryColumn => Columns / 2;

        /// <summary>The arch's door, where the walkers come out.</summary>
        public static (float X, float Y) Door => (EntryColumn + 0.5f, Rows);

        /// <summary>The slot's plate (below the board, left of the arch, clear of a card's badge) and the seat of its tile.</summary>
        public static Box Slot => Box.FromCenter(0.95f, Rows + 1.15f, 1.1f, 1.1f);

        public static Box Seat => ReferenceGameplayRegions.SlotTile(Slot);

        /// <summary>The whole picture's box: the tiles, the arch and the slot below them.</summary>
        public static Box Bounds => new Box(0f, 0f, Columns, Rows + 1.8f);

        /// <summary>A cell's center (column, row from the top).</summary>
        public static (float X, float Y) Center(int column, int row) => (column + 0.5f, row + 0.5f);

        /// <summary>The middle of the cell at (column, row) in this scene (<see cref="RowPitch"/>).</summary>
        public (float X, float Y) CenterOf(int column, int row) => (column + 0.5f, (row + 0.5f) * RowPitch);

        /// <summary>The time in the loop at <paramref name="now"/> (any clock).</summary>
        public float Local(float now) => Period <= 0f ? 0f : now - ((float)Math.Floor(now / Period) * Period);
        public const float PlaybackSpeed = .5f;
        public float PreviewTime(float now) => Local(now * PlaybackSpeed + (Colorful ? (int)Style*.41f : 0));

        /// <summary>A style's scene, made once and shared by the cards.</summary>
        public static ClearPreview Of(ClearStyle style)
        {
            lock (Made)
            {
                if (!Made.TryGetValue(style, out ClearPreview? scene))
                {
                    scene = new ClearPreview(style);
                    Made[style] = scene;
                }

                return scene;
            }
        }

        /// <summary>The scene a card shows at <paramref name="now"/> (any clock) and its loop time: the style's own loop.</summary>
        public static (ClearPreview Scene, float T) At(ClearStyle style, float now)
        {
            ClearPreview scene = Of(style);
            return (scene, scene.Local(now));
        }
        public static ClearPreview Catalog(ClearStyle style)
        {
            lock(CatalogMade)
            {
                if(!CatalogMade.TryGetValue(style,out ClearPreview? scene))
                {
                    scene=new ClearPreview(style,true,style==ClearStyle.Parade ? 9 : Columns,style==ClearStyle.Parade ? 2 : Rows);
                    CatalogMade.Add(style,scene);
                }
                return scene;
            }
        }

        /// <summary>The scene of a card in the Shop's look (the owner's word of 2026-12-18): the colourful board of
        /// <see cref="Columns"/> × <see cref="Rows"/> for every style, the Parade too, drawn in its box without the wall, and since his word
        /// of 2026-12-24 laid of the level's own smooth cubes (<see cref="BoxCubes"/>).</summary>
        public static ClearPreview Boxed(ClearStyle style)
        {
            lock(BoxedMade)
            {
                if(!BoxedMade.TryGetValue(style,out ClearPreview? scene))
                {
                    scene=new ClearPreview(style,true,Columns,Rows,BoxCubes);
                    BoxedMade.Add(style,scene);
                }
                return scene;
            }
        }

        /// <summary>
        /// The box's cubes: the level's look with its rows as far apart as lets the three of them and the last one's front fill the same
        /// room as three square cells (within a level's own <see cref="RoundScreenLook.BoardRowShare"/> to <see cref="RoundScreenLook.BoardRowMax"/>).
        /// </summary>
        public static readonly BoardCubeLook BoxCubes = BoardCubeLook.Default.WithRow(Math.Max(RoundScreenLook.BoardRowShare,
            Math.Min(RoundScreenLook.BoardRowMax, (float)Math.Floor((Rows - BoardCubeLook.Default.Overhang) / Rows * 100f) / 100f)));

        private static readonly Dictionary<ClearStyle, ClearPreview> BoxedMade = new Dictionary<ClearStyle, ClearPreview>();

        /// <summary>Whether the tile at (column, row) is cleared at loop time <paramref name="t"/>.</summary>
        public bool Cleared(int column, int row, float t)
        {
            if(Colorful&&t>=Period-.5f)return false;
            foreach (Trip trip in _trips)
            {
                if (trip.Column == column && trip.Row == row)
                {
                    return t >= trip.Start + trip.Arrival;
                }
            }

            return false;
        }

        /// <summary>Whether the look holds the tile at (column, row) at loop time <paramref name="t"/> (the host leaves it off).</summary>
        public bool Held(int column, int row, float t)
        {
            if(Colorful&&t>=Period-.5f)return false;
            foreach (Trip trip in _trips)
            {
                if (trip.Column == column && trip.Row == row)
                {
                    return ClearLook.Holds(Style, Walk(trip), t);
                }
            }

            return false;
        }

        /// <summary>The tiles still to clear, as the slot's count shows.</summary>
        public int Count(float t)
        {
            int left = _trips.Count;
            foreach (Trip trip in _trips)
            {
                left -= t >= trip.Start + trip.Arrival ? 1 : 0;
            }

            return left;
        }

        /// <summary>The look's items at loop time <paramref name="t"/>: every walker, then every just-cleared tile.</summary>
        public void Draw(FxList list, float t)
        {
            if(Colorful&&t>=Period-.5f)
            {
                list.Slot=ClearLook.SlotOf(Style);
                list.Layer=FxLayer.Over;
                list.Material=Cubes==null ? -1 : MaterialOf(VariantId.Leaf);
                list.Character(Box.FromCenter(DoorAt.X,BoardRows-(WalkerCubes*.5f),WalkerCubes,WalkerCubes),VariantId.Leaf);
                list.Material=-1;
            }
            foreach (Trip trip in _trips)
            {
                ClearLook.Walker(list, Style, Walk(trip), t);
            }

            foreach (Trip trip in _trips)
            {
                ClearLook.Restore(list, Style, new ClearFade(CenterOf(trip.Column, trip.Row), VariantAt(trip.Column,trip.Row), trip.Start + trip.Arrival, SeatAt, MaterialAt(trip.Column, trip.Row)), t);
            }
        }

        /// <summary>The tiles near a just-opened flower sway (Blossom); a level's cubes stand still, there and here.</summary>
        public float Sway(int column, int row, float t)
        {
            if (Cubes != null)
            {
                return 0f;
            }

            var fades = new List<ClearFade>();
            foreach (Trip trip in _trips)
            {
                fades.Add(new ClearFade(Center(trip.Column, trip.Row), VariantAt(trip.Column,trip.Row), trip.Start + trip.Arrival, SeatAt));
            }

            return ClearLook.Sway(Style, fades, Center(column, row), t);
        }

        /// <summary>The preview's tiles: a variant each style shows well on (the fireflies' gold on violet, the bubbles on dew, …).</summary>
        public static VariantId VariantOf(ClearStyle style) => style switch
        {
            ClearStyle.Blossom => VariantId.Flower,
            ClearStyle.Munchers => VariantId.Leaf,
            ClearStyle.Fireflies => VariantId.VioletBud,
            ClearStyle.Bubbles => VariantId.Dew,
            ClearStyle.Pushers => VariantId.Acorn,
            ClearStyle.Fireworks => VariantId.Water,
            ClearStyle.Bonk => VariantId.Moss,
            ClearStyle.Ufo => VariantId.Mist,
            ClearStyle.Ninja => VariantId.Moss,
            ClearStyle.Plane => VariantId.Dew,
            _ => VariantId.Acorn,
        };

        private ClearWalk Walk(Trip trip) => Cubes != null
            ? ClearWalk.Scene(trip.Points, MaterialAt(trip.Column, trip.Row), VariantAt(trip.Column, trip.Row), trip.Start, trip.Arrival, SeatAt, WalkerCubes / ClearLook.WalkerSize)
            : new ClearWalk(trip.Points, VariantAt(trip.Column,trip.Row), trip.Start, trip.Arrival, SeatAt, Colorful ? WalkerCubes / ClearLook.WalkerSize : 1f);

        // Nearer tiles first; each walker leaves a line gap after the one before, and late enough that it reaches each
        // cell of its way after that cell's tile is gone (as the boards' timelines schedule them).
        private void Schedule()
        {
            var distance = new int[BoardColumns, BoardRows];
            var from = new (int X, int Y)[BoardColumns, BoardRows];
            for (int x = 0; x < BoardColumns; x++)
            {
                for (int y = 0; y < BoardRows; y++)
                {
                    distance[x, y] = -1;
                }
            }

            var queue = new Queue<(int X, int Y)>();
            distance[DoorColumn, BoardRows - 1] = 1;
            queue.Enqueue((DoorColumn, BoardRows - 1));
            var order = new List<(int X, int Y)>();
            while (queue.Count > 0)
            {
                (int x, int y) = queue.Dequeue();
                order.Add((x, y));
                foreach ((int dx, int dy) in new[] { (0, -1), (-1, 0), (1, 0), (0, 1) })
                {
                    int nx = x + dx;
                    int ny = y + dy;
                    if (nx >= 0 && ny >= 0 && nx < BoardColumns && ny < BoardRows && distance[nx, ny] < 0)
                    {
                        distance[nx, ny] = distance[x, y] + 1;
                        from[nx, ny] = (x, y);
                        queue.Enqueue((nx, ny));
                    }
                }
            }

            var gone = new Dictionary<(int, int), float>();
            float last = -ClearStyles.LineGap;
            foreach ((int X, int Y) cell in order)
            {
                var route = new List<(int X, int Y)> { cell };
                while (route[0] != (DoorColumn, BoardRows - 1))
                {
                    route.Insert(0, from[route[0].X, route[0].Y]);
                }

                int n = route.Count;
                ClearLegs legs = ClearStyles.LegsOf(Style, n);
                float go = last + ClearStyles.LineGap;
                for (int j = 0; j < n - 1; j++)
                {
                    float reach = legs.Out * (j + 1) / n;
                    if (gone.TryGetValue(route[j], out float free))
                    {
                        go = Math.Max(go, free + 0.05f - reach);
                    }
                }

                var points = new List<(float X, float Y)> { DoorAt };
                foreach ((int x, int y) in route)
                {
                    points.Add(CenterOf(x, y));
                }

                _trips.Add(new Trip(cell.X, cell.Y, points, go, legs.Total));
                gone[cell] = go + legs.Out + legs.Act;
                last = go;
            }
        }

        private sealed class Trip
        {
            public Trip(int column, int row, IReadOnlyList<(float X, float Y)> points, float start, float arrival)
            {
                Column = column;
                Row = row;
                Points = points;
                Start = start;
                Arrival = arrival;
            }

            public int Column { get; }

            public int Row { get; }

            public IReadOnlyList<(float X, float Y)> Points { get; }

            public float Start { get; }

            public float Arrival { get; }
        }
    }
}
