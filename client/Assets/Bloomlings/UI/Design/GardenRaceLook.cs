using System;
using System.Collections.Generic;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>The race page's boxes (screen pixels): see <see cref="GardenRaceLook.Layout"/>.</summary>
    public sealed class GardenRaceRegions
    {
        /// <summary>Screen pixels a unit of his 941-wide layout.</summary>
        public float K { get; init; }

        /// <summary>Where his layout's y = 0 falls on the screen (the extra height split between the meadow and the panel).</summary>
        public float Top { get; init; }

        /// <summary>His backdrop (the meadow and the sky), from the screen's top down to the lanes.</summary>
        public Box Backdrop { get; init; }

        /// <summary>His five lanes.</summary>
        public Box Lanes { get; init; }

        /// <summary>His grass under the lanes, down to the screen's bottom.</summary>
        public Box Grass { get; init; }

        public Box Info { get; init; }

        public Box Close { get; init; }

        public Box Logo { get; init; }

        /// <summary>His Sprig riding the snail in the header, standing on its line.</summary>
        public Box Hero { get; init; }

        public Box Timer { get; init; }

        public Box Goal { get; init; }

        /// <summary>The lanes' foot lines (his Y of each lane), the top lane first.</summary>
        public IReadOnlyList<float> Rows { get; init; } = Array.Empty<float>();

        /// <summary>The footer panel (anchored to the screen's bottom).</summary>
        public Box Footer { get; init; }

        public Box Fire { get; init; }

        /// <summary>"Win Streak"'s line.</summary>
        public Box StreakTitle { get; init; }

        /// <summary>The streak's four slots (×1, ×2, ×5, ×10).</summary>
        public IReadOnlyList<Box> Streak { get; init; } = Array.Empty<Box>();

        public Box Play { get; init; }
    }

    /// <summary>
    /// Garden Race's page (the owner's GardenRace_Unity_Assets.zip of 2026-12-20, his README's "Layers and anchors", in his
    /// 941 × 1672 layout, y from the top): his backdrop, five lanes and grass laid one under the other, the extra height of a tall
    /// phone given to the top meadow and to the footer (which hangs from the screen's bottom); the header (the game's blue (i) and
    /// red round close, his logo, his Sprig on the snail, the timer pill, the goal plaque with the snail), the five rows (the name
    /// plaque, the place's medal, the racer at 268 + 355 × score / leader's, the chests of places 1 to 3), and the footer with
    /// "Win Streak", the four multipliers' slots and Play.
    /// </summary>
    public static class GardenRaceLook
    {
        /// <summary>His layout's size.</summary>
        public const float Units = 941f, LayoutHeight = 1672f;

        /// <summary>His three scene parts' heights (Backdrop 506, Lanes 806, Grass 360).</summary>
        public const float BackdropHeight = 506f, LanesHeight = 806f, GrassHeight = 360f;

        /// <summary>The share of a tall phone's extra height given to the top meadow (the rest to the footer).</summary>
        public const float TopShare = 0.55f;

        /// <summary>The rows' foot lines in his layout.</summary>
        public static IReadOnlyList<float> RowYs { get; } = new[] { 644f, 791f, 956f, 1120f, 1268f };

        /// <summary>The racer's x: 268 + 355 × score / the leader's (his demo's formula).</summary>
        public const float RacerStart = 300f, RacerSpan = 330f, RacerSize = 141f, RacerLift = 68f;

        /// <summary>The name plaque, the medal and the chest of a row, relative to its foot line.</summary>
        public const float PlaqueX = 132f, PlaqueLift = 60f, PlaqueWidth = 234f, PlaqueHeight = 145f, MedalSize = 74f,
            ChestX = 838f, ChestLift = 54f, ChestWidth = 181f, ChestHeight = 139f;

        /// <summary>The pointer over the player's racer, from its foot.</summary>
        public const float PointerX = -31f, PointerLift = 151f, PointerWidth = 34f, PointerHeight = 24f;

        /// <summary>The streak's slots: centres 157 + 209 i at 1463, 236 × 112, the current one ×1.12.</summary>
        public const float StreakX = 157f, StreakPitch = 209f, StreakY = 1463f, StreakWidth = 236f, StreakHeight = 112f, CurrentScale = 1.12f;

        /// <summary>A place change: the racers glide to their new rows and places (s), the player drawn over the others.</summary>
        public const float MoveSeconds = 0.6f;

        /// <summary>The page laid out on a <paramref name="width"/> × <paramref name="height"/> screen.</summary>
        public static GardenRaceRegions Layout(float width, float height, Insets insets)
        {
            float k = width / Units;
            float extra = Math.Max(0f, height - (LayoutHeight * k));
            // The header's buttons stay under the safe area's top: his layout puts their top at 28.
            float top = Math.Max(extra * TopShare, insets.Top - (20f * k));
            top = Math.Min(top, Math.Max(0f, extra));
            float bottom = height - insets.Bottom + (12f * k);
            Box At(float x, float y, float w, float h) => Box.FromCenter(x * k, top + (y * k), w * k, h * k);
            Box Foot(float x, float y, float w, float h) => Box.FromCenter(x * k, bottom - ((LayoutHeight - y) * k), w * k, h * k);

            float lanesTop = top + (BackdropHeight * k), lanesBottom = lanesTop + (LanesHeight * k);
            // The buttons' touch boxes (a little larger than the buttons) stay inside the safe area on a short phone.
            float buttonY = Math.Max(top + (73f * k), insets.Top + (60f * k));
            var rows = new float[RowYs.Count];
            for (int i = 0; i < rows.Length; i++)
            {
                rows[i] = top + (RowYs[i] * k);
            }

            var streak = new Box[4];
            for (int i = 0; i < streak.Length; i++)
            {
                streak[i] = Foot(StreakX + (StreakPitch * i), StreakY, StreakWidth, StreakHeight);
            }

            return new GardenRaceRegions
            {
                K = k,
                Top = top,
                Backdrop = new Box(0f, 0f, width, lanesTop),
                Lanes = new Box(0f, lanesTop, width, lanesBottom),
                Grass = new Box(0f, lanesBottom, width, Math.Max(lanesBottom + 1f, height)),
                Info = Box.FromCenter(72f * k, buttonY, 92f * k, 92f * k),
                Close = Box.FromCenter(869f * k, buttonY, 92f * k, 92f * k),
                Logo = At(277f, 196f, 365f, 365f * 692f / 1024f),
                Hero = At(663f, 207f, 365f, 365f),
                Timer = At(285f, 350f, 256f, 82f),
                Goal = At(470f, 441f, 670f, 109f),
                Rows = rows,
                Footer = Foot(470f, 1543f, 1090f, 436f),
                Fire = Foot(327f, 1371f, 44f, 55f),
                StreakTitle = Foot(501f, 1376f, 360f, 54f),
                Streak = streak,
                Play = Foot(470f, 1592f, 490f, 126f),
            };
        }

        /// <summary>The racer's centre x for <paramref name="score"/> against the leader's (his demo's 268 + 355 × score / max(1, leader)).</summary>
        public static float RacerX(GardenRaceRegions r, int score, int leader) => (RacerStart + (RacerSpan * score / Math.Max(1f, leader))) * r.K;

        /// <summary>A row's name plaque.</summary>
        public static Box Plaque(GardenRaceRegions r, float foot) => Box.FromCenter(PlaqueX * r.K, foot - (PlaqueLift * r.K), PlaqueWidth * r.K, PlaqueHeight * r.K);

        /// <summary>A row's place medal over the plaque's top left corner.</summary>
        public static Box Medal(GardenRaceRegions r, float foot)
        {
            Box plaque = Plaque(r, foot);
            return Box.FromCenter(plaque.Left + (plaque.Width * 0.12f), plaque.Top + (plaque.Height * 0.11f), MedalSize * r.K, MedalSize * r.K);
        }

        /// <summary>The finish line's x (its middle) and width: before the chests, the leader's snail reaching it.</summary>
        public const float FinishX = 722f, FinishWidth = 26f;

        /// <summary>The finish band across the lanes (from the top lane's grass to the bottom one's).</summary>
        public static Box Finish(GardenRaceRegions r) => new Box((FinishX - (FinishWidth / 2f)) * r.K, r.Rows[0] - (118f * r.K), (FinishX + (FinishWidth / 2f)) * r.K, r.Rows[r.Rows.Count - 1] + (12f * r.K));

        /// <summary>The chest at the end of the lane whose foot line is <paramref name="foot"/> (the lane of a racer at places 1 to 3).</summary>
        public static Box ChestAt(GardenRaceRegions r, float foot) => Box.FromCenter(ChestX * r.K, foot - (ChestLift * r.K), ChestWidth * r.K, ChestHeight * r.K);

        /// <summary>The chest at the end of lane <paramref name="lane"/>.</summary>
        public static Box Chest(GardenRaceRegions r, int lane) => ChestAt(r, r.Rows[lane]);

        /// <summary>A racer standing on <paramref name="foot"/> at <paramref name="x"/> (his pivot: 6 px of 448 over the picture's bottom).</summary>
        public static Box Racer(GardenRaceRegions r, float x, float foot)
        {
            float size = RacerSize * r.K;
            float bottom = foot + (size * 6f / 448f) - (size * 0.02f);
            return new Box(x - (size / 2f), bottom - size, x + (size / 2f), bottom);
        }

        /// <summary>The pointer over the player's racer.</summary>
        public static Box Pointer(GardenRaceRegions r, float x, float foot) => Box.FromCenter(x + (PointerX * r.K), foot - (PointerLift * r.K), PointerWidth * r.K, PointerHeight * r.K);

        /// <summary>A move's eased share (smoothstep over <see cref="MoveSeconds"/>).</summary>
        public static float Move(float since)
        {
            float u = Math.Max(0f, Math.Min(1f, since / MoveSeconds));
            return u * u * (3f - (2f * u));
        }

        /// <summary>The timer's text: HH:MM:SS.</summary>
        public static string Clock(TimeSpan left)
        {
            int s = (int)Math.Max(0d, Math.Min(359999d, Math.Floor(left.TotalSeconds)));
            return (s / 3600).ToString("00", System.Globalization.CultureInfo.InvariantCulture) + ":" + (s / 60 % 60).ToString("00", System.Globalization.CultureInfo.InvariantCulture) + ":" + (s % 60).ToString("00", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
