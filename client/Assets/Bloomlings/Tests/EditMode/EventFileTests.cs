using System;
using System.IO;
using Bloomlings.Client.Meta.MiniGames;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The events' state files (<see cref="EventFile"/>): written whole and swapped in with the last one as the backup, which is read where
    /// the main file is lost or broken; a write that fails leaves the old state.
    /// </summary>
    public class EventFileTests
    {
        private string _folder = string.Empty;

        [SetUp]
        public void Folder() => _folder = Path.Combine(Path.GetTempPath(), "bloomlings-event-file-" + Guid.NewGuid().ToString("N"));

        [TearDown]
        public void Clear()
        {
            if (Directory.Exists(_folder))
            {
                Directory.Delete(_folder, true);
            }
        }

        private string[]? Read() => EventFile.Read(_folder, "trail.txt", lines => Array.Exists(lines, l => l.StartsWith("wins=", StringComparison.Ordinal)));

        private string At(string end) => Path.Combine(_folder, "trail.txt" + end);

        [Test]
        public void AState_IsWrittenWhole_AndTheOneBefore_IsItsBackup()
        {
            Assert.That(Read(), Is.Null, "nothing written yet");
            Assert.That(EventFile.Write(_folder, "trail.txt", new[] { "player=я", "wins=1" }), Is.True, "the folder is made");
            Assert.That(File.ReadAllBytes(At(string.Empty))[0], Is.EqualTo((byte)'p'), "UTF-8 without a mark at its start");
            Assert.That(File.Exists(At(".bak")), Is.False);
            Assert.That(EventFile.Write(_folder, "trail.txt", new[] { "player=я", "wins=2" }), Is.True);
            Assert.That(Read(), Is.EqualTo(new[] { "player=я", "wins=2" }));
            Assert.That(File.ReadAllLines(At(".bak")), Is.EqualTo(new[] { "player=я", "wins=1" }));
            Assert.That(File.Exists(At(".part")), Is.False, "nothing left beside them");
        }

        [Test]
        public void ALostOrBrokenFile_IsReadFromItsBackup()
        {
            EventFile.Write(_folder, "trail.txt", new[] { "wins=1" });
            EventFile.Write(_folder, "trail.txt", new[] { "wins=2" });
            File.WriteAllText(At(string.Empty), "wi");
            Assert.That(Read(), Is.EqualTo(new[] { "wins=1" }), "cut short");
            File.Delete(At(string.Empty));
            Assert.That(Read(), Is.EqualTo(new[] { "wins=1" }), "lost");
            File.WriteAllText(At(".bak"), "nothing");
            Assert.That(Read(), Is.Null, "neither holds a state");
        }

        [Test]
        public void AWriteThatFails_LeavesTheOldState()
        {
            EventFile.Write(_folder, "trail.txt", new[] { "wins=1" });
            Assert.That(EventFile.Write(_folder, "trail.txt", new[] { "wins=2" }, fail: true), Is.False);
            Assert.That(Read(), Is.EqualTo(new[] { "wins=1" }));

            // A real one: the part's place is taken by a folder.
            Directory.CreateDirectory(At(".part"));
            Assert.That(EventFile.Write(_folder, "trail.txt", new[] { "wins=2" }), Is.False);
            Assert.That(Read(), Is.EqualTo(new[] { "wins=1" }));
        }

        [Test]
        public void NoFolder_KeepsNothing()
        {
            Assert.That(EventFile.Write(null, "trail.txt", new[] { "wins=1" }), Is.True);
            Assert.That(EventFile.Read(null, "trail.txt", _ => true), Is.Null);
        }
    }
}
