using System;
using Bloomlings.Client.Meta.MiniGames;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.App.Progression;
using Bloomlings.Client.Meta.Album;
using Bloomlings.Client.Meta.Collection;
using Bloomlings.Client.Meta.DailyReward;
using Bloomlings.Client.Meta.Clearing;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.Services.Clock;
using Bloomlings.Client.Services.Config;
using Bloomlings.Client.Services.Economy;
using Bloomlings.Client.Services.Economy.Online;
using Bloomlings.Client.Services.Save;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Progression;

namespace Bloomlings.Playtest
{
    /// <summary>What a win paid, for the win card.</summary>
    public sealed record WinPayout(LevelReward? Reward, MilestoneGrant? Milestone, bool PendingVerification = false);

    /// <summary>
    /// The playtest's meta layer on the Unity client's engine-free services (linked, not copied):
    /// <list type="bullet">
    /// <item><description>the save file;</description></item>
    /// <item><description>linear progression with the roadmap's unlocks;</description></item>
    /// <item><description>Petals and booster charges;</description></item>
    /// <item><description>milestone rewards;</description></item>
    /// <item><description>the Daily Reward;</description></item>
    /// <item><description>the Collection (switched off in the menu since spec 007, still recording wins);</description></item>
    /// <item><description>the Scene Album (spec 007);</description></item>
    /// <item><description>the profile decorations (frames and badges; the 3D Wardrobe was removed on 2026-12-09);</description></item>
    /// <item><description>the profile (avatars, name, joining day);</description></item>
    /// <item><description>the achievements of the round levels, with the wins made before they were recorded.</description></item>
    /// </list>
    /// The playtest only calls them; their rules live in <c>client/</c>.
    /// </summary>
    public sealed class PlaytestMeta
    {
        private readonly SaveService _saves;
        private readonly GuestWinArchive _guestWins;
        private IReadOnlyList<AchievementState> _news = Array.Empty<AchievementState>();
        private long _newsVersion = -1;

        public PlaytestMeta(string dataFolder)
            : this(dataFolder, new SystemClock())
        {
        }

        /// <param name="albumLevels">
        /// The campaign level of a picture code for the Scene Album (<see cref="AlbumService.PictureLevels"/> on the build's
        /// round levels); null: the album catalog's own level hints (no round levels, the preview's legacy frames).
        /// </param>
        /// <param name="albumCatalog">
        /// The album's scenes; null: the game's (<see cref="AlbumCatalog"/>). The preview passes an event's scenes (frames
        /// 320+) to show them in the album's look.
        /// </param>
        /// <param name="rounds">The build's round levels, whose data tells the achievements of past wins; null: none are filled in.</param>
        public PlaytestMeta(string dataFolder, IClock clock, IAuthoritativeEconomy? authority = null, Func<string, int?>? albumLevels = null, AlbumCatalog? albumCatalog = null, IRoundLevelSource? rounds = null)
        {
            _saves = new SaveService(Path.Combine(dataFolder, SaveService.FolderName), clock);
            Save = _saves.Load();
            _guestWins = new GuestWinArchive(Path.Combine(dataFolder, SaveService.FolderName, "guest-wins"));
            FirstLaunch = _saves.IsFirstLaunch;
            if (Save.ServerEconomyOwnerId != null && authority == null)
                throw new InvalidOperationException("An authoritative profile requires its server economy adapter.");
            Authority = authority;
            authority?.Bind(Save, _saves.Save);
            var config = new BundledRemoteConfigService();
            Economy = new EconomyService(Save, EconomyConfig.Bundled, _saves.Save, authority);
            Milestones = new MilestoneService(Save, MilestoneTable.Default, Economy, _saves.Save);
            DailyReward = new DailyRewardService(Save, clock, config, Economy, _saves.Save);
            Collection = new CollectionService(Save, _saves.Save);
            Wardrobe = new WardrobeService(Save, Cosmetics, _saves.Save, Economy);
            Profile = new ProfileService(Save, config, clock, _saves.Save, Economy);
            Clearing = new ClearingService(Save, config, _saves.Save, Economy);
            Events = new EventRewards(Save, Economy, clock, _saves.Save);
            AlbumCatalog album = albumCatalog ?? AlbumCatalog;
            Album = new AlbumService(Save, album, albumLevels ?? AlbumService.PictureLevels(album, null), config, Economy, _saves.Save);
            Progression = new ProgressionService(Save, UnlockRoadmap.Default, _saves.Save);
            Progression.UnlockReached += entry =>
            {
                Economy.OnUnlock(entry.UnlockId);
                NewUnlocks.Add(entry);
            };
            Progression.LevelCompleted += level => Milestones.OnLevelCompleted(level);
            Progression.Initialize();
            NewUnlocks.Clear();

            // What the player had reached is no news; what the past wins add is.
            AchievementNews.Seed(Save);
            PastWins = new RoundPastWins(Save, rounds, () => TryPersist());
            PastWins.Start();
        }

        /// <summary>The cosmetic catalog the Unity client ships (embedded from <c>Meta/Wardrobe/Resources</c>).</summary>
        public static CosmeticCatalog Cosmetics { get; } = LoadCosmetics();

        /// <summary>The Scene Album's scenes (embedded from <c>Meta/Album/Resources/AlbumCatalog.json</c>, spec 007).</summary>
        public static AlbumCatalog AlbumCatalog { get; } = LoadAlbum();

        public PlayerSave Save { get; }

        /// <summary>True on the very first launch: Level 1 starts directly, with no Home (US2).</summary>
        public bool FirstLaunch { get; }

        public ProgressionService Progression { get; }

        public EconomyService Economy { get; }

        public IAuthoritativeEconomy? Authority { get; }

        public MilestoneService Milestones { get; }

        public DailyRewardService DailyReward { get; }

        public CollectionService Collection { get; }

        public WardrobeService Wardrobe { get; }

        public ProfileService Profile { get; }

        /// <summary>The Scene Album (spec 007): scenes, open objects, the one-time rewards.</summary>
        public AlbumService Album { get; }

        /// <summary>The board's clearing styles: the free one (Munchers), the bought ones (spec 005 FR-038).</summary>
        public ClearingService Clearing { get; }

        /// <summary>Events' rewards credited once under their keys (Rooftop Romance's grand chest).</summary>
        public EventRewards Events { get; }

        /// <summary>The achievements of the wins made before they were recorded, read aside; the host ticks it every frame.</summary>
        public RoundPastWins PastWins { get; }

        /// <summary>
        /// The achievements that reached a step the player has not seen (<see cref="AchievementNews.Fresh"/>), worked out again
        /// only after a save, so a page may ask every frame: whatever moves them is saved with them.
        /// </summary>
        public IReadOnlyList<AchievementState> NewAchievements
        {
            get
            {
                if (_newsVersion != _saves.WriteVersion)
                {
                    _newsVersion = _saves.WriteVersion;
                    _news = AchievementNews.Fresh(Save);
                }

                return _news;
            }
        }

        /// <summary>The player looked at the achievements' page: none of them is new any more.</summary>
        public void MarkAchievementsSeen()
        {
            if (AchievementNews.MarkSeen(Save)) _saves.Save();
        }

        /// <summary>Unlocks reached by the last win (the Home and win card mention them).</summary>
        public List<UnlockEntry> NewUnlocks { get; } = new List<UnlockEntry>();

        public int CurrentLevel => Progression.CurrentLevel;

        /// <summary>Records a win of the current level and pays it; null when the level was not the current one.</summary>
        /// <param name="definition">The level played: its finished picture joins the Collection (FR-065).</param>
        /// <param name="round">What a round level's win tells the achievements; they are saved with the win.</param>
        public WinPayout? CompleteLevel(int level, DifficultyClass difficulty, int boostersUsed, LevelDefinition? definition = null,
            BasePicture? picture = null, AchievementAttempt? achievements = null, string? evidenceJson = null, RoundWinFacts? round = null)
        {
            NewUnlocks.Clear();
            if (level != Progression.CurrentLevel) return null;
            // Preserve the accepted replay BEFORE local progression commits. Evidence alone never authorizes currency.
            if (Authority != null)
            {
                if (evidenceJson == null || WinEvidence.Read(evidenceJson).Level != level) throw new InvalidOperationException("Server-mode wins require durable replay evidence.");
                Authority.RecordWin("level:" + level.ToString(System.Globalization.CultureInfo.InvariantCulture), level, evidenceJson);
            }
            else if (evidenceJson != null && level <= 2500) _guestWins.Store(WinEvidence.Read(evidenceJson));
            using var saveBatch = _saves.Batch();
            if (definition != null && picture != null && achievements != null)
                achievements.RecordWin(Save, level, definition, picture, boostersUsed);
            if (round != null)
                RoundAchievements.Record(Save, round);
            if (!Progression.CompleteLevel(level))
            {
                return null;
            }

            if (definition != null)
            {
                Collection.Add(definition, level);
            }

            LevelReward reward = Economy.GrantLevelReward(level, difficulty, boostersUsed);
            MilestoneGrant? grant = Milestones.LastGrant != null && Milestones.LastGrant.Level == level ? Milestones.LastGrant : null;
            Authority?.Synchronize();
            return new WinPayout(Authority == null ? reward : null, grant, Authority != null);
        }

        public bool HasSeenDemo(string id) => Progression.HasSeenDemo(id);

        public void MarkDemoSeen(string id) => Progression.MarkDemoSeen(id);

        public void Persist() => _saves.Save();

        /// <summary>Goes up with every write of the save: what is read from it need not be read again before it does.</summary>
        public long SaveVersion => _saves.WriteVersion;

        /// <summary>
        /// Writes the save where a failing write must never stop the game (it runs inside a frame or at the launch): on a full disk what
        /// was changed stays in memory and goes with the next save. False when it was not written.
        /// </summary>
        public bool TryPersist()
        {
            try
            {
                _saves.Save();
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidDataException)
            {
                return false;
            }
        }

        /// <summary>
        /// Tester control: completes levels up to <paramref name="highestCompleted"/>, with their unlocks and rewards. For the
        /// achievements they are past wins, filled in from the levels' data.
        /// </summary>
        public void SkipTo(int highestCompleted)
        {
            if (Authority != null) return;
            NewUnlocks.Clear();
            Progression.FastForward(highestCompleted);
            PastWins.Start();
        }

        /// <summary>
        /// Tester control (spec 006 FR-063, T029): the save's progress jumps to <paramref name="level"/>, so it is the current
        /// level; forward with the levels' unlocks and rewards on the way (<see cref="SkipTo"/>), back as
        /// <see cref="StepBack"/> does (unlocks and Petals stay). It may pass the last round level, so meta tied to later
        /// levels (the Store's animations at L40, the milestone at L50) can be checked; the game then says "new levels soon".
        /// </summary>
        public void JumpTo(int level)
        {
            if (Authority != null) return;
            int completed = Math.Max(0, level - 1);
            if (completed >= Progression.HighestCompletedLevel)
            {
                SkipTo(completed);
                return;
            }

            NewUnlocks.Clear();
            Save.Progression.HighestCompletedLevel = completed;
            _saves.Save();
        }

        /// <summary>
        /// Whether <paramref name="level"/> lies past the last level the build carries (<paramref name="lastLevel"/>; spec 006
        /// FR-060): no level follows until the next wave, and the game shows "new levels soon" instead of starting one.
        /// </summary>
        public static bool BeyondLastLevel(int level, int lastLevel) => level > lastLevel;

        /// <summary>Tester control: one level back (unlocks and Petals stay).</summary>
        public void StepBack()
        {
            if (Authority != null) return;
            if (Save.Progression.HighestCompletedLevel > 0)
            {
                Save.Progression.HighestCompletedLevel--;
                _saves.Save();
            }
        }

        /// <summary>Tester control: deletes the save and starts a brand-new profile (Level 1, nothing unlocked).</summary>
        public static PlaytestMeta ResetProfile(string dataFolder, Func<string, int?>? albumLevels = null, AlbumCatalog? albumCatalog = null, IRoundLevelSource? rounds = null)
        {
            string folder = Path.Combine(dataFolder, SaveService.FolderName);
            if (File.Exists(Path.Combine(folder, SaveService.AuthoritySealName)))
                throw new InvalidOperationException("Account profiles require an explicit account transition, not tester reset.");
            if (Directory.Exists(folder))
            {
                var existing = new SaveService(folder, new SystemClock()).Load();
                if (existing.ServerEconomyOwnerId != null) throw new InvalidOperationException("Cannot reset a server profile as a guest.");
                Directory.Delete(folder, recursive: true);
            }

            return new PlaytestMeta(dataFolder, new SystemClock(), null, albumLevels, albumCatalog, rounds);
        }

        private static AlbumCatalog LoadAlbum()
        {
            using Stream? stream = typeof(PlaytestMeta).Assembly.GetManifestResourceStream("album/AlbumCatalog.json");
            if (stream == null)
            {
                return AlbumCatalog.Empty;
            }

            using var reader = new StreamReader(stream);
            return AlbumCatalog.Parse(reader.ReadToEnd());
        }

        private static CosmeticCatalog LoadCosmetics()
        {
            using Stream? stream = typeof(PlaytestMeta).Assembly.GetManifestResourceStream("cosmetics/CosmeticCatalog.json");
            if (stream == null)
            {
                return new CosmeticCatalog(Array.Empty<CosmeticItem>());
            }

            using var reader = new StreamReader(stream);
            return CosmeticCatalog.Parse(reader.ReadToEnd());
        }
    }
}
