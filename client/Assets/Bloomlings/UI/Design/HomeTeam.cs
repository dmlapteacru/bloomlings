using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Bloomlings.Core.Variants;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// A skin a hero wears on Home (product/design/Bloomlings-home-heroes-and-animations-v3.md): its name, its Wardrobe V3
    /// picture (the hero from the front, eyes on the player: the editor's badge and skin card, in the Decor folder) and its take
    /// (<see cref="HomeTeamTakes"/>: the Home Pose and the actions 01 Idle, 02 Special and 03 Joy), and its Special's name. A
    /// skin with no Wardrobe picture yet (null) shows its take's Home Pose on its badge and card. <see cref="WaveKey"/> names a
    /// third action on the hero's card, <see cref="HeroVideoAction.Wave"/>, for a take that has one.
    /// </summary>
    public sealed record TeamSkin(string NameKey, string? Wardrobe, string Take, string SpecialKey, string? WaveKey = null);

    /// <summary>
    /// A hero of Home's team: its family, its name, its colour and the colour's pale end (the editor's badge face), its skins,
    /// how tall it stands against the others (the mockup's ratios), how far its badge portrait zooms in, and its release
    /// number (the doc's §9: the four base heroes 0, the four coin heroes 1, an event's hero the event's turn), which makes a
    /// fresher hero come out on the win screen more often.
    /// </summary>
    public sealed record TeamHero(Family Family, string NameKey, Rgba Color, Rgba Pale, IReadOnlyList<TeamSkin> Skins, float Height, float BadgeZoom, int Release = 0);

    /// <summary>The owner's skin takes (<c>tools/home-team/takes.json</c>, generated into <c>HomeTeamTakeData.cs</c>).</summary>
    public static partial class HomeTeamTakes
    {
        /// <summary>Every take.</summary>
        public static IReadOnlyList<HeroVideoLook> Looks => All;

        /// <summary>The take of that id, or null.</summary>
        public static HeroVideoLook? Find(string id) => Array.Find(All, l => l.Id == id);

        /// <summary>
        /// The videos' takes and the 3D model's (<c>HomeTeamModelData.cs</c>, written by <c>tools/home-team/model3d/</c>). Made on
        /// first use: the two tables are static fields of two files, whose order the compiler leaves open.
        /// </summary>
        private static HeroVideoLook[] All => _all ??= Join();

        private static HeroVideoLook[]? _all;

        private static HeroVideoLook[] Join()
        {
            var all = new HeroVideoLook[Data.Length + ModelData.Length];
            Data.CopyTo(all, 0);
            ModelData.CopyTo(all, Data.Length);
            return all;
        }
    }

    /// <summary>
    /// The takes' large cut for the level's dark finale (the owner's choice of 2026-12-23), where the hero stands about twice
    /// as tall as on Home: each skin's Home Pose and its 03 Joy only, their edge smoothed (<c>HomeTeamWinData.cs</c>, written by
    /// the same importer with <c>--win</c>; frames <c>playtest/herovideo/win-*.webp</c>).
    /// </summary>
    public static partial class HomeTeamWinTakes
    {
        /// <summary>Every large take.</summary>
        public static IReadOnlyList<HeroVideoLook> Looks => Data;

        /// <summary>The large cut of the take <paramref name="take"/> ("team-..."), or null (the 3D model's has none).</summary>
        public static HeroVideoLook? Find(string take) =>
            Array.Find(Data, l => take.StartsWith("team-", StringComparison.Ordinal) && l.Id == "win-" + take.Substring("team-".Length));
    }

    /// <summary>
    /// Home's heroes and their skins (the owner's mockup of 2026-12-17, <c>tools/home-team/source/mockup/</c>, and his takes of
    /// that day): Sprig, Bloom, Twig and Drop, in the mockup's order, each with its everyday skin, its Valentine's (the mockup's
    /// front pictures) and its Easter's, then the owner's takes of 2026-12-18 (Sprig's planet and surfer, Bloom's mimosa, tulips
    /// and sun hat, Twig's beach, Drop's flamingo; cut through tools/home-team/preprocess.py), all owned in the prototype; a skin
    /// without a front picture shows its Home Pose on its badge and card. The fifth is the owner's 3D model of Sprig, for the
    /// owner's comparison of 2026-12-22 ("put it on Home as the fifth"): its clips rendered offline to flat frames
    /// (<c>tools/home-team/model3d/</c>), so it stands, rests and plays as the video heroes do.
    /// </summary>
    public static class HomeTeamCatalog
    {
        public static readonly IReadOnlyList<TeamHero> Heroes = new[]
        {
            new TeamHero(Family.Sprig, "family.sprig", C.TeamSprig, C.TeamSprigPale, new[]
            {
                new TeamSkin("team.skin.sprig.bag", "team-sprig-bag", "team-sprig-bag", "team.act.sprig.bag"),
                new TeamSkin("team.skin.sprig.serenade", "team-sprig-serenade", "team-sprig-serenade", "team.act.sprig.serenade"),
                new TeamSkin("team.skin.sprig.carrot", null, "team-sprig-carrot", "team.act.sprig.carrot"),
                new TeamSkin("team.skin.sprig.planet", null, "team-sprig-planet", "team.act.sprig.planet"),
                new TeamSkin("team.skin.sprig.surfer", null, "team-sprig-surfer", "team.act.sprig.surfer"),
            }, 1f, 1.02f),
            new TeamHero(Family.Bloom, "family.bloom", C.TeamBloom, C.TeamBloomPale, new[]
            {
                new TeamSkin("team.skin.bloom.bow", "team-bloom-bow", "team-bloom-bow", "team.act.bloom.bow"),
                new TeamSkin("team.skin.bloom.bouquet", "team-bloom-bouquet", "team-bloom-bouquet", "team.act.bloom.bouquet"),
                new TeamSkin("team.skin.bloom.bunny", null, "team-bloom-bunny", "team.act.bloom.bunny"),
                new TeamSkin("team.skin.bloom.mimosa", null, "team-bloom-mimosa", "team.act.bloom.mimosa"),
                new TeamSkin("team.skin.bloom.tulips", null, "team-bloom-tulips", "team.act.bloom.tulips"),
                new TeamSkin("team.skin.bloom.sunhat", null, "team-bloom-sunhat", "team.act.bloom.sunhat"),
            }, 0.94f, 1.1f),
            new TeamHero(Family.Twig, "family.twig", C.TeamTwig, C.TeamTwigPale, new[]
            {
                new TeamSkin("team.skin.twig.scarf", "team-twig-scarf", "team-twig-scarf", "team.act.twig.scarf"),
                new TeamSkin("team.skin.twig.postman", "team-twig-postman", "team-twig-postman", "team.act.twig.postman"),
                new TeamSkin("team.skin.twig.painter", null, "team-twig-painter", "team.act.twig.painter"),
                new TeamSkin("team.skin.twig.beach", null, "team-twig-beach", "team.act.twig.beach"),
            }, 1f, 0.98f),
            new TeamHero(Family.Drop, "family.drop", C.TeamDrop, C.TeamDropPale, new[]
            {
                new TeamSkin("team.skin.drop.sport", "team-drop-sport", "team-drop-sport", "team.act.drop.sport"),
                new TeamSkin("team.skin.drop.cupid", "team-drop-cupid", "team-drop-cupid", "team.act.drop.cupid"),
                new TeamSkin("team.skin.drop.egg", null, "team-drop-egg", "team.act.drop.egg"),
                new TeamSkin("team.skin.drop.flamingo", null, "team-drop-flamingo", "team.act.drop.flamingo"),
            }, 0.91f, 0.95f),
            new TeamHero(Family.Sprig, "team.hero.sprig3d", C.TeamSprig, C.TeamSprigPale, new[]
            {
                new TeamSkin("team.skin.sprig3d", null, "team-sprig-3d", "team.act.sprig.bag", "team.act.wave"),
            }, 1f, 1.02f),
        };

        /// <summary>The heroes a team line held before the fifth came (2026-12-22); such a line gets the later heroes, on, at the end.</summary>
        public const int FirstCount = 4;

        /// <summary>How many heroes the team has.</summary>
        public static int Count => Heroes.Count;

        /// <summary>The skin <paramref name="hero"/> wears in <paramref name="team"/>.</summary>
        public static TeamSkin Skin(HomeTeam team, int hero) => Heroes[hero].Skins[team.SkinOf(hero)];

        /// <summary>Every Wardrobe picture of the catalog (the editor's badges and cards).</summary>
        public static IEnumerable<string> WardrobePictures()
        {
            foreach (TeamHero hero in Heroes)
            {
                foreach (TeamSkin skin in hero.Skins)
                {
                    if (skin.Wardrobe != null)
                    {
                        yield return skin.Wardrobe;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Who stands on Home, where and in which skin: each hero on or off (at least one on), its place in the diamond
    /// (front, behind, right, left, then the fifth's beside the front one; the owner's word of 2026-12-17: "the heroes must swap
    /// places") and its skin. Kept as one line, <c>on=11111;skin=0,0,0,0,0;order=01234</c> (<see cref="Format"/>, <see cref="Parse"/>; <c>order</c> the hero at each
    /// place). The mockup's start: everyone on, in the mockup's places.
    /// </summary>
    public sealed class HomeTeam : IEquatable<HomeTeam>
    {
        private readonly bool[] _on;
        private readonly int[] _skin;
        private readonly int[] _order;

        private HomeTeam(bool[] on, int[] skin, int[] order)
        {
            _on = on;
            _skin = skin;
            _order = order;
        }

        /// <summary>Everyone on Home, each in its first skin, in the mockup's places.</summary>
        public static HomeTeam Default()
        {
            int n = HomeTeamCatalog.Count;
            var on = new bool[n];
            Array.Fill(on, true);
            var order = new int[n];
            for (int i = 0; i < n; i++)
            {
                order[i] = i;
            }

            return new HomeTeam(on, new int[n], order);
        }

        /// <summary>The place of <paramref name="hero"/> (0 front, 1 behind, 2 right, 3 left, 4 beside the front one).</summary>
        public int PlaceOf(int hero) => Array.IndexOf(_order, hero);

        /// <summary>Swaps the places of two heroes.</summary>
        public void Swap(int a, int b)
        {
            int pa = PlaceOf(a), pb = PlaceOf(b);
            _order[pa] = b;
            _order[pb] = a;
        }

        public bool IsOn(int hero) => _on[hero];

        public int SkinOf(int hero) => _skin[hero];

        /// <summary>The heroes on Home, in the catalog's order.</summary>
        public IReadOnlyList<int> Active
        {
            get
            {
                var list = new List<int>();
                for (int i = 0; i < _on.Length; i++)
                {
                    if (_on[i])
                    {
                        list.Add(i);
                    }
                }

                return list;
            }
        }

        /// <summary>Puts a hero on Home or takes it off; the last one stays (false then).</summary>
        public bool Set(int hero, bool on)
        {
            if (!on && _on[hero] && Active.Count <= 1)
            {
                return false;
            }

            _on[hero] = on;
            return true;
        }

        /// <summary>Dresses a hero in one of its skins.</summary>
        public void Wear(int hero, int skin)
        {
            if (skin < 0 || skin >= HomeTeamCatalog.Heroes[hero].Skins.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(skin));
            }

            _skin[hero] = skin;
        }

        public HomeTeam Copy() => new HomeTeam((bool[])_on.Clone(), (int[])_skin.Clone(), (int[])_order.Clone());

        /// <summary>The team as one line: <c>on=11011;skin=0,1,0,0,0;order=01234</c>.</summary>
        public string Format()
        {
            var text = new StringBuilder("on=");
            foreach (bool on in _on)
            {
                text.Append(on ? '1' : '0');
            }

            text.Append(";skin=");
            for (int i = 0; i < _skin.Length; i++)
            {
                text.Append(i == 0 ? string.Empty : ",").Append(_skin[i].ToString(CultureInfo.InvariantCulture));
            }

            text.Append(";order=");
            foreach (int hero in _order)
            {
                text.Append(hero.ToString(CultureInfo.InvariantCulture));
            }

            return text.ToString();
        }

        /// <summary>A team from <see cref="Format"/>'s line; the default for anything else (a missing, broken or empty team).</summary>
        public static HomeTeam Parse(string? line)
        {
            HomeTeam team = Default();
            if (string.IsNullOrWhiteSpace(line))
            {
                return team;
            }

            int n = HomeTeamCatalog.Count;
            bool[]? on = null;
            int[]? skin = null;
            int[]? order = null;
            foreach (string part in line.Trim().Split(';'))
            {
                string[] pair = part.Split('=');
                if (pair.Length != 2)
                {
                    return team;
                }

                if (pair[0] == "on" && pair[1].Length >= HomeTeamCatalog.FirstCount && pair[1].Length <= n)
                {
                    if (pair[1].IndexOf('1') < 0)
                    {
                        return team;
                    }

                    on = new bool[n];
                    Array.Fill(on, true);
                    for (int i = 0; i < pair[1].Length; i++)
                    {
                        if (pair[1][i] != '0' && pair[1][i] != '1')
                        {
                            return team;
                        }

                        on[i] = pair[1][i] == '1';
                    }
                }
                else if (pair[0] == "order" && pair[1].Length >= HomeTeamCatalog.FirstCount && pair[1].Length <= n)
                {
                    order = new int[n];
                    for (int i = 0; i < n; i++)
                    {
                        order[i] = -1;
                    }

                    for (int i = 0; i < n; i++)
                    {
                        order[i] = i < pair[1].Length ? pair[1][i] - '0' : i;
                        if (order[i] < 0 || order[i] >= n || Array.IndexOf(order, order[i]) != i)
                        {
                            return team;
                        }
                    }
                }
                else if (pair[0] == "skin")
                {
                    string[] values = pair[1].Split(',');
                    if (values.Length < HomeTeamCatalog.FirstCount || values.Length > n)
                    {
                        return team;
                    }

                    skin = new int[n];
                    for (int i = 0; i < values.Length; i++)
                    {
                        if (!int.TryParse(values[i], NumberStyles.None, CultureInfo.InvariantCulture, out skin[i]) || skin[i] >= HomeTeamCatalog.Heroes[i].Skins.Count)
                        {
                            return team;
                        }
                    }
                }
            }

            if (on == null || skin == null || Array.IndexOf(on, true) < 0)
            {
                return team;
            }

            if (order == null)
            {
                order = new int[n];
                for (int i = 0; i < n; i++)
                {
                    order[i] = i;
                }
            }

            return new HomeTeam(on, skin, order);
        }

        public bool Equals(HomeTeam? other) => other != null && Format() == other.Format();

        public override bool Equals(object? obj) => Equals(obj as HomeTeam);

        public override int GetHashCode() => Format().GetHashCode();
    }

    /// <summary>
    /// Who comes out on the win screen (the owner's rule of 2026-12-17, the doc's §9): one hero of the team on Home, drawn at
    /// random, each newer release weighing <see cref="NewerWeighs"/> times the one before (<see cref="TeamHero.Release"/>; three
    /// base heroes and one event hero: 40 % and 20 % each), none more than <see cref="MaxRun"/> wins running. Both numbers are
    /// starting values. Engine-free and deterministic in its seed.
    /// </summary>
    public static class HomeTeamWin
    {
        public const float NewerWeighs = 2f;

        public const int MaxRun = 2;

        /// <summary>The hero of a win: from <paramref name="team"/>'s heroes, after the last winners <paramref name="recent"/>, by <paramref name="seed"/>.</summary>
        public static int Pick(HomeTeam team, IReadOnlyList<int> recent, int seed)
        {
            var pool = new List<int>(team.Active);
            if (pool.Count > 1 && recent.Count >= MaxRun)
            {
                int last = recent[recent.Count - 1];
                bool run = true;
                for (int i = 1; i <= MaxRun; i++)
                {
                    run &= recent[recent.Count - i] == last;
                }

                if (run)
                {
                    pool.Remove(last);
                }
            }

            int newest = 0;
            foreach (int hero in pool)
            {
                newest = Math.Max(newest, HomeTeamCatalog.Heroes[hero].Release);
            }

            var weights = new float[pool.Count];
            float total = 0f;
            for (int i = 0; i < pool.Count; i++)
            {
                weights[i] = (float)Math.Pow(NewerWeighs, HomeTeamCatalog.Heroes[pool[i]].Release - newest);
                total += weights[i];
            }

            float r = Unit(seed) * total;
            for (int i = 0; i < pool.Count; i++)
            {
                r -= weights[i];
                if (r < 0f)
                {
                    return pool[i];
                }
            }

            return pool[pool.Count - 1];
        }

        /// <summary>A number in [0, 1) from a seed (a 32-bit mix).</summary>
        private static float Unit(int seed)
        {
            uint x = unchecked(((uint)seed * 2654435761u) ^ 0x9E3779B9u);
            x ^= x >> 16;
            x = unchecked(x * 0x7FEB352Du);
            x ^= x >> 15;
            x = unchecked(x * 0x846CA68Bu);
            x ^= x >> 16;
            return (x & 0xFFFFFFu) / 16777216f;
        }
    }

    /// <summary>Where a hero stands in the mockup's page (684 × 1536): its feet's middle and its height there.</summary>
    public readonly struct TeamSpot
    {
        public TeamSpot(int hero, float x, float y, float height)
        {
            Hero = hero;
            X = x;
            Y = y;
            Height = height;
        }

        public int Hero { get; }

        public float X { get; }

        public float Y { get; }

        public float Height { get; }
    }

    /// <summary>
    /// The team's places (the owner's mockup of 2026-12-17; the doc's schemes: solo, diagonal, triangle, diamond): one to
    /// four heroes on Home and, larger, in the editor, in the mockup's page units; the first is the front one (drawn last). Five
    /// (the owner's comparison of 2026-12-22) stand in two rows: the two Sprigs side by side in front, the same size on the same
    /// line, the others behind them.
    /// </summary>
    public static class HomeTeamLineup
    {
        /// <summary>The mockup's page width (its height is 1536).</summary>
        public const float PageWidth = 684f;

        private static readonly float[][][] HomeSpots =
        {
            new float[0][],
            new[] { new[] { 342f, 1090f, 366f } },
            new[] { new[] { 249f, 1088f, 280f }, new[] { 454f, 1022f, 265f } },
            new[] { new[] { 342f, 1130f, 270f }, new[] { 224f, 934f, 223f }, new[] { 466f, 953f, 226f } },
            new[] { new[] { 335f, 1130f, 247f }, new[] { 303f, 865f, 215f }, new[] { 499f, 1024f, 222f }, new[] { 203f, 987f, 203f } },
            new[] { new[] { 252f, 1130f, 232f }, new[] { 342f, 862f, 200f }, new[] { 505f, 948f, 200f }, new[] { 187f, 940f, 190f }, new[] { 432f, 1130f, 232f } },
        };

        private static readonly float[][][] EditSpots =
        {
            new float[0][],
            new[] { new[] { 342f, 1014f, 472f } },
            new[] { new[] { 211f, 1018f, 388f }, new[] { 473f, 933f, 352f } },
            new[] { new[] { 338f, 1038f, 348f }, new[] { 158f, 843f, 295f }, new[] { 522f, 845f, 288f } },
            new[] { new[] { 335f, 1038f, 309f }, new[] { 328f, 716f, 275f }, new[] { 537f, 902f, 278f }, new[] { 145f, 891f, 261f } },
            new[] { new[] { 230f, 1038f, 300f }, new[] { 342f, 716f, 250f }, new[] { 556f, 850f, 255f }, new[] { 126f, 840f, 240f }, new[] { 456f, 1038f, 300f } },
        };

        /// <summary>Where the fifth belongs when fewer than five stand: beside the front one, at its right (on Home, in the editor).</summary>
        private static readonly float[][] FifthHome = { new[] { 432f, 1130f }, new[] { 456f, 1038f } };

        /// <summary>The widest a hero may stand (page units): in the editor, on Home with four or five, on Home with fewer.</summary>
        public const float EditMaxWidth = 314f, FourMaxWidth = 193f, MaxWidth = 266f, SideMargin = 18f;

        /// <summary>
        /// The team's spots: with four, each hero at its place in the diamond (<see cref="HomeTeam.PlaceOf"/>; the mockup's:
        /// Sprig in front, Bloom behind, Twig at the right, Drop at the left); with fewer, the scheme's spots given so each hero
        /// stands nearest its own place in the diamond (the least distance in all; the mockup's: Drop kept at the left, the
        /// front one in front), so a swap of places swaps them on any scheme. With five, and with
        /// three or four while both front places are taken, each stands at its own place of the two rows, so the two Sprigs being
        /// compared stay side by side in front. The first spot is the front one.
        /// </summary>
        public static IReadOnlyList<TeamSpot> Spots(HomeTeam team, bool edit)
        {
            IReadOnlyList<int> cast = team.Active;
            int n = cast.Count;
            float[][] table = (edit ? EditSpots : HomeSpots)[n];
            var byPlace = new int[HomeTeamCatalog.Count];
            Array.Fill(byPlace, -1);
            foreach (int hero in cast)
            {
                byPlace[team.PlaceOf(hero)] = hero;
            }

            if (n >= 3 && byPlace[0] >= 0 && byPlace[4] >= 0)
            {
                float[][] rows = (edit ? EditSpots : HomeSpots)[5];
                var standing = new List<TeamSpot>(n);
                for (int k = 0; k < byPlace.Length; k++)
                {
                    if (byPlace[k] >= 0)
                    {
                        standing.Add(new TeamSpot(byPlace[k], rows[k][0], rows[k][1], rows[k][2]));
                    }
                }

                return standing;
            }

            float[][] diamond = (edit ? EditSpots : HomeSpots)[4];
            int[] best = new int[n];
            float bestCost = float.MaxValue;
            var used = new bool[n];
            var current = new int[n];

            // Every way to give the cast the scheme's spots (at most 24): current[k] = the hero on spot k.
            void Try(int k, float cost)
            {
                if (cost >= bestCost)
                {
                    return;
                }

                if (k == n)
                {
                    bestCost = cost;
                    Array.Copy(current, best, n);
                    return;
                }

                for (int i = 0; i < n; i++)
                {
                    if (used[i])
                    {
                        continue;
                    }

                    int place = team.PlaceOf(cast[i]);
                    float[] home = place < diamond.Length ? diamond[place] : FifthHome[edit ? 1 : 0];
                    float dx = home[0] - table[k][0], dy = home[1] - table[k][1];
                    used[i] = true;
                    current[k] = cast[i];
                    Try(k + 1, cost + (float)Math.Sqrt((dx * dx) + (dy * dy)));
                    used[i] = false;
                }
            }

            Try(0, 0f);
            var list = new List<TeamSpot>(n);
            for (int k = 0; k < n; k++)
            {
                list.Add(new TeamSpot(best[k], table[k][0], table[k][1], table[k][2]));
            }

            return list;
        }

        /// <summary>
        /// A hero's standing box in page units at a spot: its height (the hero's ratio), its width by the picture's aspect,
        /// shrunk to the widest allowed, kept clear of the page's sides. Returns (x middle, feet y, width, height).
        /// </summary>
        public static (float X, float Y, float Width, float Height) Stand(TeamSpot spot, float aspect, bool edit, int count)
        {
            float h = spot.Height * HomeTeamCatalog.Heroes[spot.Hero].Height;
            float w = aspect * h;
            float max = edit ? EditMaxWidth : count >= 4 ? FourMaxWidth : MaxWidth;
            if (w > max)
            {
                h *= max / w;
                w = max;
            }

            float x = Math.Max((w / 2f) + SideMargin, Math.Min(PageWidth - SideMargin - (w / 2f), spot.X));
            return (x, spot.Y, w, h);
        }
    }

    /// <summary>
    /// The editor of Home's team (the mockup's "My Glade"): it works on a copy of the saved team; a tap on a hero's badge
    /// selects it (and brings it back when it was off), a skin card dresses the selected hero, Remove takes it off (never the
    /// last one), Done keeps the copy, Cancel drops it. Engine-free.
    /// </summary>
    public sealed class HomeTeamEditor
    {
        public HomeTeamEditor(HomeTeam saved)
        {
            Saved = saved.Copy();
            Team = saved.Copy();
            Selected = Team.Active[0];
        }

        /// <summary>The team as it was saved.</summary>
        public HomeTeam Saved { get; private set; }

        /// <summary>The team being edited.</summary>
        public HomeTeam Team { get; private set; }

        /// <summary>The hero the panel shows.</summary>
        public int Selected { get; private set; }

        /// <summary>Whether Remove may take the selected hero off (another one stays).</summary>
        public bool CanRemove => Team.Active.Count > 1;

        /// <summary>Whether Swap may start (another hero stands on Home).</summary>
        public bool CanSwap => Team.Active.Count > 1;

        /// <summary>Whether Swap was tapped and the next hero tapped takes the selected one's place.</summary>
        public bool Swapping { get; private set; }

        /// <summary>Swap: starts waiting for the hero to swap places with, or stops waiting.</summary>
        public void ToggleSwap() => Swapping = CanSwap && !Swapping;

        /// <summary>
        /// The hero tapped while waiting: it and the selected hero swap places (true); the selected hero itself or one off Home
        /// stops the waiting (false).
        /// </summary>
        public bool SwapWith(int hero)
        {
            bool swaps = Swapping && hero != Selected && Team.IsOn(hero);
            if (swaps)
            {
                Team.Swap(Selected, hero);
            }

            Swapping = false;
            return swaps;
        }

        /// <summary>Starts editing on <paramref name="hero"/> (a hero tapped on Home), or the first one on Home.</summary>
        public void Open(int? hero)
        {
            Team = Saved.Copy();
            Selected = hero is int h && Team.IsOn(h) ? h : Team.Active[0];
            Swapping = false;
        }

        /// <summary>A tap on a hero (its badge or itself): it is selected, and put back on Home when it was off.</summary>
        public void Choose(int hero)
        {
            Team.Set(hero, true);
            Selected = hero;
            Swapping = false;
        }

        /// <summary>Dresses the selected hero in <paramref name="skin"/>.</summary>
        public void Pick(int skin) => Team.Wear(Selected, skin);

        /// <summary>Takes the selected hero off Home; the first one left is selected. Returns the hero taken off, or -1.</summary>
        public int Remove()
        {
            int hero = Selected;
            Swapping = false;
            if (!Team.Set(hero, false))
            {
                return -1;
            }

            Selected = Team.Active[0];
            return hero;
        }

        /// <summary>Keeps the edited team; returns it.</summary>
        public HomeTeam Commit()
        {
            Saved = Team.Copy();
            return Saved.Copy();
        }

        /// <summary>Drops the edits.</summary>
        public void Cancel() => Team = Saved.Copy();
    }

    /// <summary>
    /// Plays a hero's skin take on Home (the owner's rule of 2026-12-17): the hero rests on its Home Pose; now and then (every
    /// <see cref="IdleEvery"/> seconds or so, drawn from its seed) it plays 01 Idle once; a pick plays 02 Special or 03 Joy once;
    /// each clip starts from the pose and goes back to it, and a busy hero takes no new pick. A switch fades for the clip's own
    /// fade (where its end is not the pose) or <see cref="HeroVideo.FadeSeconds"/>. The host calls <see cref="Update"/> then
    /// <see cref="Pose"/> each frame. Engine-free.
    /// </summary>
    public sealed class TeamHeroPlayer
    {
        /// <summary>The idle's spacing, seconds: from <see cref="IdleEvery"/> to <see cref="IdleEvery"/> + <see cref="IdleSpread"/>.</summary>
        public const float IdleEvery = 6f, IdleSpread = 5f, FirstIdle = 2.5f;

        private readonly HeroVideoFrame _pose;
        private HeroVideoClip? _clip;
        private float _clipStart;
        private HeroVideoFrame? _from;
        private float _switchAt = float.NegativeInfinity;
        private float _fade = HeroVideo.FadeSeconds;
        private float _nextIdle;
        private uint _seed;

        public TeamHeroPlayer(HeroVideoLook look, float start, int seed, bool autoIdle = true)
        {
            Look = look;
            _pose = look.Pose ?? look.Clip(HeroVideoAction.Idle).Frames[0];
            _seed = (uint)(seed * 2654435761u) | 1u;
            AutoIdle = autoIdle;
            _nextIdle = start + FirstIdle + (Next() * IdleSpread);
        }

        public HeroVideoLook Look { get; }

        /// <summary>Whether the idle plays by itself now and then (Home); off on the win screen.</summary>
        public bool AutoIdle { get; set; }

        /// <summary>The clip playing now, or null while the hero rests on its pose.</summary>
        public HeroVideoAction? Playing => _clip?.Action;

        /// <summary>Whether a clip plays (a pick waits for the pose).</summary>
        public bool Busy => _clip != null;

        /// <summary>When the clip playing now ends (the pose comes back), or the time given when it rests.</summary>
        public float EndsAt(float now) => _clip == null ? now : _clipStart + (_clip.Frames.Count / (float)Look.Fps);

        /// <summary>Starts <paramref name="action"/> now from the pose; false (nothing starts) while another clip plays.</summary>
        public bool Play(HeroVideoAction action, float now)
        {
            Update(now);
            if (_clip != null)
            {
                return false;
            }

            Start(Look.Clip(action), now);
            return true;
        }

        /// <summary>Ends a finished clip (back to the pose) and starts the idle when its time comes.</summary>
        public void Update(float now)
        {
            if (_clip != null)
            {
                float end = EndsAt(now);
                if (now < end)
                {
                    return;
                }

                _from = _clip.Frames[_clip.Frames.Count - 1];
                _switchAt = end;
                _fade = _clip.FadeOut > 0f ? _clip.FadeOut : HeroVideo.FadeSeconds;
                _clip = null;
                _nextIdle = end + IdleEvery + (Next() * IdleSpread);
            }

            if (AutoIdle && now >= _nextIdle)
            {
                Start(Look.Clip(HeroVideoAction.Idle), now);
            }
        }

        /// <summary>The frame at <paramref name="now"/> (after <see cref="Update"/>), with the one it fades from.</summary>
        public HeroVideoPose Pose(float now)
        {
            HeroVideoFrame frame = FrameAt(now);
            float since = now - _switchAt;
            return _from.HasValue && since >= 0f && since < _fade
                ? new HeroVideoPose(frame, _from, 1f - (since / _fade))
                : new HeroVideoPose(frame, null, 0f);
        }

        private void Start(HeroVideoClip clip, float now)
        {
            _from = FrameAt(now);
            _switchAt = now;
            _fade = clip.FadeIn > 0f ? clip.FadeIn : HeroVideo.FadeSeconds;
            _clip = clip;
            _clipStart = now;
            _nextIdle = float.PositiveInfinity;
        }

        private HeroVideoFrame FrameAt(float now)
        {
            if (_clip == null)
            {
                return _pose;
            }

            int i = (int)Math.Floor(Math.Max(0f, now - _clipStart) * Look.Fps);
            return _clip.Frames[Math.Min(_clip.Frames.Count - 1, i)];
        }

        /// <summary>The next of the seed's numbers in [0, 1) (xorshift).</summary>
        private float Next()
        {
            _seed ^= _seed << 13;
            _seed ^= _seed >> 17;
            _seed ^= _seed << 5;
            return (_seed % 10000u) / 10000f;
        }
    }
}
