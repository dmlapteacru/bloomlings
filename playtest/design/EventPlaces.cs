using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The level each event pack was left on (the owner, 2026-12-21: Easter's 52 and the summer's 64 levels behind Home's event
    /// bubbles), so its bubble opens there again: a line "id=number" in the data folder's <c>event-places.txt</c>. A place to
    /// come back to only: an event level still counts no progress.
    /// </summary>
    public sealed class EventPlaces
    {
        private const string FileName = "event-places.txt";
        private readonly string? _folder;
        private readonly SortedDictionary<string, int> _places = new SortedDictionary<string, int>(StringComparer.Ordinal);

        public EventPlaces(string? folder)
        {
            _folder = folder;
            try
            {
                if (folder != null && File.Exists(Path.Combine(folder, FileName)))
                {
                    foreach (string line in File.ReadAllLines(Path.Combine(folder, FileName)))
                    {
                        int at = line.IndexOf('=');
                        if (at > 0 && int.TryParse(line.Substring(at + 1), NumberStyles.None, CultureInfo.InvariantCulture, out int number) && number > 0)
                        {
                            _places[line.Substring(0, at)] = number;
                        }
                    }
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        /// <summary>The level (1-based) the pack was left on, its first when it was never opened.</summary>
        public int Of(string packId) => _places.TryGetValue(packId, out int number) ? number : 1;

        public void Set(string packId, int number)
        {
            if (Of(packId) == number)
            {
                return;
            }

            _places[packId] = number;
            if (_folder == null)
            {
                return;
            }

            try
            {
                Directory.CreateDirectory(_folder);
                var lines = new List<string>();
                foreach (KeyValuePair<string, int> place in _places)
                {
                    lines.Add(place.Key + "=" + place.Value.ToString(CultureInfo.InvariantCulture));
                }

                string path = Path.Combine(_folder, FileName), temp = path + ".tmp";
                File.WriteAllLines(temp, lines);
                File.Move(temp, path, true);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
