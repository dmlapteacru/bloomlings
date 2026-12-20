using System;
using System.Collections.Generic;
using System.IO;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Which of Home's bubbles the player switched off in Settings (the owner's word of 2026-12-19: "many bubbles, I'd like
    /// to control what to switch on, which bubble; in Settings a list with a switch"): a bubble's key (<see cref="HomeScreen.Bubble.Key"/>)
    /// a line in the data folder's <c>home-bubbles.txt</c>, every bubble on until switched off. A bubble hidden from the start
    /// (<see cref="HiddenByDefault(string)"/>: the Looks bubble since the owner's word of 2026-12-20, "do what the Looks bubble does on
    /// the menu's Wardrobe button and hide the bubble, but keep a way in Settings to bring it back") is off until switched on,
    /// its line then "+" and its key. Written whole on each switch.
    /// </summary>
    public sealed class HomeBubbleSwitches
    {
        private const string FileName = "home-bubbles.txt";
        private readonly string? _folder;
        private readonly HashSet<string> _off = new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<string> _on = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>The bubbles off until the player switches them on: the Looks bubble (the menu's Wardrobe opens "My Glade").</summary>
        private static readonly HashSet<string> s_hidden = new HashSet<string>(StringComparer.Ordinal) { "looks" };

        /// <summary>Whether the bubble <paramref name="key"/> is off until the player switches it on.</summary>
        public static bool HiddenByDefault(string key) => s_hidden.Contains(key);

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
                        if (key.StartsWith("+", StringComparison.Ordinal))
                        {
                            if (key.Length > 1)
                            {
                                _on.Add(key.Substring(1));
                            }
                        }
                        else if (key.Length > 0)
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
        public bool IsOn(string key) => HiddenByDefault(key) ? _on.Contains(key) : !_off.Contains(key);

        /// <summary>How many bubbles the player switched away from their start (off, or on for one hidden from the start).</summary>
        public int ChangedCount => _off.Count + _on.Count;

        /// <summary>Switches the bubble <paramref name="key"/> on or off and writes the list.</summary>
        public void Toggle(string key)
        {
            HashSet<string> set = HiddenByDefault(key) ? _on : _off;
            if (!set.Remove(key))
            {
                set.Add(key);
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
                foreach (string key in _on)
                {
                    keys.Add("+" + key);
                }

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
