using System;
using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{
    /// <summary>
    /// An event's grand prize that waits for its player: the right to it with its contents, written down when it is won (a later change of the plan
    /// does not change what was promised), opened by a tap, an avatar picked where there are some, completed by Collect. Used by the trail
    /// events (<see cref="TrailGame"/>) and the bingo (<see cref="BingoGame"/>); saved as lines of the event's file. Engine-free.
    /// </summary>
    public sealed class EventGrand
    {
        private const string FinaleKey = "finale=", ChestKey = "chest=", AvatarKey = "avatar=";

        private string? _finale, _picked;

        /// <summary><see cref="MakeoverFinale.None"/> until it is won.</summary>
        public MakeoverFinale State { get; private set; }

        /// <summary>What it holds, from the moment it is won, or null.</summary>
        public MakeoverChest? Chest { get; private set; }

        /// <summary>The avatar picked from it, or null.</summary>
        public string? Avatar { get; private set; }

        /// <summary>Whether it is the player's and not collected yet.</summary>
        public bool Waiting => State == MakeoverFinale.Closed || State == MakeoverFinale.Opened;

        /// <summary>Won: <paramref name="chest"/> is the player's from now on (once).</summary>
        public bool Give(MakeoverChest chest)
        {
            if (State != MakeoverFinale.None)
            {
                return false;
            }

            State = MakeoverFinale.Closed;
            Chest = chest;
            return true;
        }

        /// <summary>A tap on it: open from now on.</summary>
        public bool Open()
        {
            if (State != MakeoverFinale.Closed)
            {
                return false;
            }

            State = MakeoverFinale.Opened;
            return true;
        }

        /// <summary>Picks <paramref name="avatar"/> from the open one (another until Collect).</summary>
        public bool Choose(string avatar)
        {
            if (State != MakeoverFinale.Opened || Chest == null || !Holds(Chest, avatar))
            {
                return false;
            }

            Avatar = avatar;
            return true;
        }

        /// <summary>The avatar picked, by its place in the chest (−1: none yet).</summary>
        public int Picked
        {
            get
            {
                for (int i = 0; Chest != null && Avatar != null && i < Chest.Avatars.Count; i++)
                {
                    if (Chest.Avatars[i] == Avatar)
                    {
                        return i;
                    }
                }

                return -1;
            }
        }

        /// <summary>Whether Collect may take it: open, an avatar picked where there are some.</summary>
        public bool CanCollect => State == MakeoverFinale.Opened && Chest != null && (Chest.Avatars.Count == 0 || Avatar != null);

        /// <summary>Its rewards given.</summary>
        public bool Complete() => CanCollect && Completed();

        /// <summary>
        /// The open one's reward found credited under its key (Collect's save was written, this state was not): completed. One still closed is a new
        /// run's after a start over: it is opened again and pays nothing again.
        /// </summary>
        public bool CompleteCredited() => State == MakeoverFinale.Opened && Completed();

        private bool Completed()
        {
            State = MakeoverFinale.Completed;
            return true;
        }

        /// <summary>A start over: not won yet.</summary>
        public void Clear()
        {
            State = MakeoverFinale.None;
            Chest = null;
            Avatar = null;
        }

        private static bool Holds(MakeoverChest chest, string avatar)
        {
            for (int i = 0; i < chest.Avatars.Count; i++)
            {
                if (chest.Avatars[i] == avatar)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Its lines, none before it is won.</summary>
        public void Format(List<string> lines)
        {
            if (State == MakeoverFinale.None)
            {
                return;
            }

            lines.Add(FinaleKey + (State == MakeoverFinale.Closed ? "closed" : State == MakeoverFinale.Opened ? "opened" : "completed"));
            if (Chest != null)
            {
                lines.Add(ChestKey + Chest.Format());
            }

            if (Avatar != null)
            {
                lines.Add(AvatarKey + Avatar);
            }
        }

        /// <summary>Takes <paramref name="line"/> when it is one of its own; what it says counts once the event finds the prize won (<see cref="Settle"/>).</summary>
        public bool Read(string line)
        {
            if (EventLines.Value(line, FinaleKey) is string state)
            {
                _finale = state;
            }
            else if (EventLines.Value(line, ChestKey) is string contents)
            {
                Chest = MakeoverChest.Parse(contents);
            }
            else if (EventLines.Value(line, AvatarKey) is string picked)
            {
                _picked = picked;
            }
            else
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// After its lines were read: when the event has it won (<paramref name="won"/>) it is the player's, also when its line is lost, holding
        /// <paramref name="planned"/> where what was written down is lost; else whatever the lines say is forgotten.
        /// </summary>
        public void Settle(bool won, MakeoverChest planned)
        {
            if (!won)
            {
                Clear();
            }
            else
            {
                State = _finale == "opened" ? MakeoverFinale.Opened : _finale == "completed" ? MakeoverFinale.Completed : MakeoverFinale.Closed;
                Chest ??= planned;
                Avatar = State != MakeoverFinale.Closed && _picked != null && Holds(Chest, _picked) ? _picked : null;
            }

            (_finale, _picked) = (null, null);
        }
    }

    /// <summary>The lines of an event's file (<see cref="EventFile"/>): a key with its value each.</summary>
    internal static class EventLines
    {
        /// <summary>The value of <paramref name="line"/> under <paramref name="key"/> ("wins="), or null when it is another's.</summary>
        public static string? Value(string line, string key) => line.StartsWith(key, StringComparison.Ordinal) ? line.Substring(key.Length).Trim() : null;

        public static int? Number(string text) =>
            int.TryParse(text, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int n) ? n : (int?)null;
    }
}
