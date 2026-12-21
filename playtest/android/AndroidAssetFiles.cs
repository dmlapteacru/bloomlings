using System;
using System.Collections.Generic;
using System.IO;
using Android.Content.Res;

namespace Bloomlings.Playtest
{
    /// <summary>
    /// The APK's assets as the build's files (<see cref="IBundledFiles"/>): one copy of every picture and round pack
    /// (spec 006: the published round content under <c>rounds/</c>), whatever processors the APK carries code for. The
    /// folders are listed once; a picture is found by its name with its extension or without it (the backgrounds, the hero
    /// frames and the avatars go by their names alone, as when they were embedded, so a PNG or a JPEG works).
    /// </summary>
    public sealed class AndroidAssetFiles : IBundledFiles
    {
        /// <summary>The asset folders (the csproj's <c>AndroidAsset</c> links).</summary>
        private static readonly string[] Folders =
        {
            "backgrounds", "brand", "icons", "badges", "decor", "album", "avatars", "heromotion", "characters/2d", "characters/3d",
            "rounds", "rounds/levels", "rounds/pictures", "shop", "navigation", "gameplay", "slingshot", "audio",
        };

        private readonly AssetManager _assets;
        private readonly Dictionary<string, string> _paths = new Dictionary<string, string>(StringComparer.Ordinal);
        private readonly Dictionary<string, List<string>> _folders = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        public AndroidAssetFiles(AssetManager assets)
        {
            _assets = assets;
            foreach (string folder in Folders)
            {
                var files = new List<string>();
                foreach (string file in assets.List(folder) ?? Array.Empty<string>())
                {
                    string path = folder + "/" + file;
                    files.Add(path);
                    _paths[path] = path;
                    int dot = file.LastIndexOf('.');
                    if (dot > 0)
                    {
                        _paths.TryAdd(folder + "/" + file.Substring(0, dot), path);
                    }
                }

                _folders[folder + "/"] = files;
            }

            // Home's event packs (playtest/Catalog.props): events/events.json and events/<id>/{game/palette.json, published/…},
            // listed folder by folder down the tree, since their folders come from content/events/events.json.
            Walk(EventsRoot);

            // Heart Week's season set (playtest/Catalog.props): season/palette.json and season/published/…
            Walk(SeasonRoot);
        }

        /// <summary>The root of Heart Week's season set (<see cref="PlaytestContent.SeasonPrefix"/>), listed recursively.</summary>
        private const string SeasonRoot = "season";

        /// <summary>The root of the event packs' tree of assets, listed recursively (<see cref="Walk"/>).</summary>
        private const string EventsRoot = "events";

        /// <summary>Records every file under <paramref name="folder"/>: an entry that lists entries of its own is a folder.</summary>
        private void Walk(string folder)
        {
            foreach (string entry in _assets.List(folder) ?? Array.Empty<string>())
            {
                string path = folder + "/" + entry;
                string[]? inner = _assets.List(path);
                if (inner != null && inner.Length > 0)
                {
                    Walk(path);
                }
                else
                {
                    _paths[path] = path;
                }
            }
        }

        public bool Has(string name) => _paths.ContainsKey(name);

        public Stream? Open(string name) => _paths.TryGetValue(name, out string? path) ? _assets.Open(path) : null;

        public IEnumerable<string> Names(string folder) =>
            _folders.TryGetValue(folder, out List<string>? files) ? files : (IEnumerable<string>)Array.Empty<string>();
    }
}
