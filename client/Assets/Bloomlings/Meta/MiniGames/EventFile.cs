using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// An event's state as lines in a file of the app's data folder: written whole beside the old one, flushed to the disk and swapped in,
    /// the last state kept as <c>.bak</c>, so a crash or a full disk leaves the old state and a lost or broken file has its backup. A
    /// folder of null keeps nothing (a session in memory).
    /// </summary>
    public static class EventFile
    {
        /// <summary>
        /// The lines of <paramref name="name"/> in <paramref name="folder"/>, or its backup's where the file is missing, unreadable or
        /// holds no state (<paramref name="valid"/>); null when neither does.
        /// </summary>
        public static string[]? Read(string? folder, string name, Func<string[], bool> valid)
        {
            if (folder == null)
            {
                return null;
            }

            string path = Path.Combine(folder, name);
            return Lines(path, valid) ?? Lines(path + ".bak", valid);
        }

        private static string[]? Lines(string path, Func<string[], bool> valid)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return null;
                }

                string[] lines = File.ReadAllLines(path);
                return valid(lines) ? lines : null;
            }
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
        }

        /// <summary>
        /// Writes <paramref name="lines"/> as <paramref name="name"/> in <paramref name="folder"/>; false when it could not be written, the old
        /// state then still there. <paramref name="fail"/>: the preview's broken disk.
        /// </summary>
        public static bool Write(string? folder, string name, IEnumerable<string> lines, bool fail = false)
        {
            if (folder == null)
            {
                return true;
            }

            try
            {
                if (fail)
                {
                    throw new IOException("the preview's broken disk");
                }

                Directory.CreateDirectory(folder);
                string path = Path.Combine(folder, name), part = path + ".part";
                using (var stream = new FileStream(part, FileMode.Create, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(stream, new UTF8Encoding(false)))
                {
                    foreach (string line in lines)
                    {
                        writer.WriteLine(line);
                    }

                    writer.Flush();
                    stream.Flush(true);
                }

                // Swapped in with the last state kept beside it (read back when the main file is lost).
                if (File.Exists(path))
                {
                    File.Replace(part, path, path + ".bak");
                }
                else
                {
                    File.Move(part, path);
                }

                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
