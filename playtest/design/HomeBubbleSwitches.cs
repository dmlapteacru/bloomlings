using System;
using System.Collections.Generic;
using System.IO;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Which of Home's bubbles the player switched off in Settings (the owner's word of 2026-12-19: "many bubbles, I'd like
    /// to control what to switch on, which bubble; in Settings a list with a switch"): a bubble's key (<see cref="HomeScreen.Bubble.Key"/>)
    /// a line in the data folder's <c>home-bubbles.txt</c>, every bubble on until switched off. Written whole on each switch.
    /// </summary>
    public sealed class HomeBubbleSwitches
    {
        private const string FileName = "home-bubbles.txt";
        private readonly string? _folder;
        private readonly HashSet<string> _off = new HashSet<string>(StringComparer.Ordinal);

        public HomeBubbleSwitches(string? folder)
        {
            _folder = folder;
            try
            {
                if (folder != null && File.Exists(Path.Combine(folder, FileName)))
                {
                    foreach (string line in File.ReadAllLines(Path.Combine(folder, FileName)))
                    {
                        string key = line.Trim();
                        if (key.Length > 0)
                        {
                            _off.Add(key);
                        }
                    }
                }
            }
            catch (IOException)
            {
            }
        }

        /// <summary>Whether Home shows the bubble <paramref name="key"/> (when it has it).</summary>
        public bool IsOn(string key) => !_off.Contains(key);

        /// <summary>How many bubbles are switched off.</summary>
        public int OffCount => _off.Count;

        /// <summary>Switches the bubble <paramref name="key"/> on or off and writes the list.</summary>
        public void Toggle(string key)
        {
            if (!_off.Remove(key))
            {
                _off.Add(key);
            }

            Save();
        }

        private void Save()
        {
            if (_folder == null)
            {
                return;
            }

            try
            {
                Directory.CreateDirectory(_folder);
                var keys = new List<string>(_off);
                keys.Sort(StringComparer.Ordinal);
                string path = Path.Combine(_folder, FileName), temp = path + ".tmp";
                File.WriteAllLines(temp, keys);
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
