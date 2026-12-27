using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Services.Feedback;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// What a mini-game's session keeps of its last chest (<see cref="ChestOpening"/>): its plan, when its show began and when the chest was
    /// tapped, both on the page's own clock, and the sounds played so far. All the rest follows from the clock, so a page
    /// left and opened again shows where the opening is by then.
    /// </summary>
    public sealed class ChestEnd
    {
        /// <summary>How early a sound sets out (a phone takes longer to sound than to show), and how late it may still be played.</summary>
        private const float Early = 0.04f, Late = 0.25f;

        /// <summary>How long after the page is seen again a held show begins (<see cref="Hold"/>).</summary>
        private const float HoldSeconds = 0.1f;

        /// <summary>
        /// The sounds in their order, each from the show's beginning or from the tap: the landing, the lid, the first reward's count, and the
        /// first three coins on the ground.
        /// </summary>
        private static readonly (bool FromTap, float At, SoundCue Cue)[] Cues =
        {
            (false, ChestOpening.LandAt, SoundCue.Dig), (true, ChestOpening.OpenAt, SoundCue.Key), (true, ChestOpening.CountAt, SoundCue.Win),
            (true, ChestOpening.CoinDown(0), SoundCue.Clear), (true, ChestOpening.CoinDown(1), SoundCue.Clear), (true, ChestOpening.CoinDown(2), SoundCue.Clear),
        };

        /// <summary>
        /// The two of a stage's chest that opens by itself in the page's passage, from the moment it leaves the bar (<see cref="Leaves"/>): the lid,
        /// and the first reward's count, softer than the end's.
        /// </summary>
        private static readonly (float At, SoundCue Cue)[] QuickCues =
        {
            (ChestOpening.FetchSeconds + ChestOpening.QuickOpenAt, SoundCue.Key), (ChestOpening.FetchSeconds + ChestOpening.QuickCountAt, SoundCue.Clear),
        };

        private int _played, _quick = QuickCues.Length;
        private float _leftAt;

        public ChestEnd(ChestPlan plan)
        {
            Plan = plan;
        }

        public ChestPlan Plan { get; }

        /// <summary>When the show began and when the chest was tapped (−1 before).</summary>
        public float StartedAt { get; private set; } = -1f;

        public float TappedAt { get; private set; } = -1f;

        /// <summary>
        /// What the chest gives: what the last stage's data say it holds (<paramref name="last"/>, <see cref="SlingshotStage.Contents"/>), one to
        /// <see cref="ChestOpening.MaxRewards"/> rewards of any kind and amount (shown, not credited).
        /// </summary>
        public static IReadOnlyList<SlingshotStage> Rewards(SlingshotStage last) => last.Contents;

        /// <summary>The show begins at <paramref name="at"/> (once: a later call changes nothing until <see cref="Reset"/>).</summary>
        public void Start(float at)
        {
            if (StartedAt < 0f)
            {
                StartedAt = Math.Max(0f, at);
            }
        }

        /// <summary>A chest opened before the page was left: it stands open, its show long over at <paramref name="now"/>, no sound of it played again.</summary>
        public void Resume(float now)
        {
            StartedAt = Math.Max(0f, now - 60f);
            TappedAt = Math.Max(0f, now - 50f);
            _played = Cues.Length;
        }

        /// <summary>
        /// While something lies over the page at <paramref name="now"/> (a popup, the explainer) a show that has not begun waits, so its leap is
        /// not missed and an explainer does not change under the player; one that is on goes on.
        /// </summary>
        public void Hold(float now)
        {
            if (StartedAt >= 0f && Since(now) < HoldSeconds)
            {
                StartedAt = Math.Max(StartedAt, now + HoldSeconds);
            }
        }

        /// <summary>Whether the show is on at <paramref name="now"/>: the chest leaping, waiting, opening or lying open.</summary>
        public bool Runs(float now) => StartedAt >= 0f && now >= StartedAt;

        /// <summary>The seconds since the show began, and since the tap (<see cref="ChestOpening.Waiting"/> before it).</summary>
        public float Since(float now) => now - StartedAt;

        public float Tau(float now) => TappedAt < 0f ? ChestOpening.Waiting : Math.Max(0f, now - TappedAt);

        /// <summary>
        /// A tap on the page: it opens the chest once "Tap to open" is due (<see cref="ChestOpening.TapFrom"/>); an earlier one and any after it
        /// do nothing.
        /// </summary>
        public bool Tap(float now)
        {
            if (!Runs(now) || TappedAt >= 0f || Since(now) < ChestOpening.TapFrom)
            {
                return false;
            }

            TappedAt = now;
            return true;
        }

        /// <summary>A stage's chest leaves the bar at <paramref name="at"/> to open by itself in the passage (<see cref="ChestOpening.FetchSeconds"/>): its two sounds are due after it.</summary>
        public void Leaves(float at)
        {
            _leftAt = at;
            _quick = 0;
        }

        /// <summary>
        /// The next sound due at <paramref name="now"/>, a stage's chest's and the last one's, each once (ask again until there is none); those
        /// long past, as when the page was closed meanwhile, are passed over in silence.
        /// </summary>
        public bool Sound(float now, out SoundCue cue)
        {
            for (; _quick < QuickCues.Length; _quick++)
            {
                (float at, SoundCue next) = QuickCues[_quick];
                float since = now + Early - (_leftAt + at);
                if (since < 0f)
                {
                    break;
                }

                if (since < Early + Late)
                {
                    _quick++;
                    cue = next;
                    return true;
                }
            }

            for (; StartedAt >= 0f && _played < Cues.Length; _played++)
            {
                (bool fromTap, float at, SoundCue next) = Cues[_played];
                float since = fromTap && TappedAt < 0f ? -1f : now + Early - ((fromTap ? TappedAt : StartedAt) + at);
                if (since < 0f)
                {
                    break;
                }

                if (since < Early + Late)
                {
                    _played++;
                    cue = next;
                    return true;
                }
            }

            cue = default;
            return false;
        }

        /// <summary>
        /// The progress bar's state on the way to and during the show: the chest at its end takes no pop and no check from the bar
        /// (<see cref="ChestOpening.BarBack"/> brings it back with both), and while it is away the fill runs on to the channel's end.
        /// </summary>
        public ProgressBarState OnBar(ProgressBarState state, float now)
        {
            if (state.Track != null && state.Progress > state.Track.Final + 0.999f)
            {
                state.Progress = state.Track.Final + 0.999f;
                state.SinceReached = -1f;
            }

            state.Past = Runs(now) ? ProgressMotion.Eased(Since(now)) : 0f;
            return state;
        }

        /// <summary>Before the show: a new game.</summary>
        public void Reset()
        {
            StartedAt = -1f;
            TappedAt = -1f;
            _played = 0;
            _quick = QuickCues.Length;
        }
    }
}
