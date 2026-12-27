using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Bloomlings.Content.Rounds;
using Bloomlings.Core.Rounds;

namespace Bloomlings.Pipeline.Rounds
{
    /// <summary>
    /// The levels this computer has already replayed without a difference, so that a transfer replays a level once and not at
    /// every step (<c>rounds validate</c>, <c>rounds publish</c> and the test of every level; the owner, 2026-12-27). What is
    /// remembered is a SHA-256 of all a replay depends on: the texts of the level, its proof and its fixture, the build of the
    /// rules, of the reader and of the replay itself, and the runtime. Any change of them gives another key, and the level is
    /// replayed. Only a replay without a difference is remembered; the file is this computer's own (<c>core/artifacts/</c>,
    /// never committed), so a fresh clone replays everything.
    /// </summary>
    public sealed class RoundReplayMemory
    {
        /// <summary>Set to 1, every level is replayed whatever is remembered (<c>tools/checks/run.mjs --fresh</c>).</summary>
        public const string FreshVariable = "BLOOMLINGS_REPLAY_ALL";

        private readonly HashSet<string> _keys;
        private readonly string? _file;

        /// <summary>A memory kept in <paramref name="file"/> (none: only as long as this object lives).</summary>
        public RoundReplayMemory(string? file, bool fresh = false)
        {
            _file = file;
            Fresh = fresh;
            _keys = new HashSet<string>(file != null && File.Exists(file) ? File.ReadLines(file) : Array.Empty<string>(), StringComparer.Ordinal);
        }

        /// <summary>Replay every level again, and remember those that pass.</summary>
        public bool Fresh { get; }

        /// <summary>This checkout's memory, <c>core/artifacts/replayed-rounds.txt</c>.</summary>
        public static RoundReplayMemory OfThisComputer(bool fresh = false)
        {
            DirectoryInfo? dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "core", "Bloomlings.sln")))
            {
                dir = dir.Parent;
            }

            string? file = dir == null ? null : Path.Combine(dir.FullName, "core", "artifacts", "replayed-rounds.txt");
            return new RoundReplayMemory(file, fresh || Environment.GetEnvironmentVariable(FreshVariable) == "1");
        }

        /// <summary>
        /// The level's replay, or none of it when this very level was replayed by these very rules before
        /// (<paramref name="replayed"/> tells which).
        /// </summary>
        public IReadOnlyList<string> Check(
            IRoundConformance conformance, RoundFile<RoundLevel> level, RoundFile<RoundProof> proof, RoundFile<RoundConformanceFixture> fixture, out bool replayed)
        {
            string? key = Key(conformance, level.Text, proof.Text, fixture.Text);
            replayed = Fresh || key == null || !Knows(key);
            if (!replayed)
            {
                return Array.Empty<string>();
            }

            IReadOnlyList<string> errors = conformance.Check(level.Value!, proof.Value!, fixture.Value!);
            if (errors.Count == 0 && key != null)
            {
                Remember(key);
            }

            return errors;
        }

        /// <summary>What a replay depends on, as one hash; none for a changed timing profile, which is never remembered.</summary>
        public static string? Key(IRoundConformance conformance, string level, string proof, string fixture)
        {
            if (conformance is RoundReplayConformance { Profile: not null })
            {
                return null;
            }

            // A library's version id is a hash of what it was compiled from (Deterministic, core/Directory.Build.props).
            IEnumerable<string> builds = new[] { typeof(RoundTimeline), typeof(RoundJson), typeof(RoundReplayMemory), typeof(Newtonsoft.Json.Linq.JObject), conformance.GetType() }
                .Select(type => type.Module.ModuleVersionId.ToString("N"));
            var parts = new List<string> { Environment.Version.ToString(), conformance.GetType().FullName! };
            parts.AddRange(builds);
            parts.AddRange(new[] { level, proof, fixture });

            // Each part with its length before it, so that no two sets of parts run together into the same text.
            using IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            foreach (string part in parts)
            {
                byte[] bytes = Encoding.UTF8.GetBytes(part);
                hash.AppendData(BitConverter.GetBytes((long)bytes.Length));
                hash.AppendData(bytes);
            }

            return Convert.ToHexString(hash.GetHashAndReset());
        }

        private bool Knows(string key)
        {
            lock (_keys)
            {
                return _keys.Contains(key);
            }
        }

        private void Remember(string key)
        {
            lock (_keys)
            {
                if (_keys.Add(key) && _file != null)
                {
                    // At once, so that a run broken off half way goes on where it stopped. A line two runs garble is no key: replayed again.
                    Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
                    using var stream = new FileStream(_file, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
                    stream.Write(Encoding.ASCII.GetBytes(key + "\n"));
                }
            }
        }
    }
}
