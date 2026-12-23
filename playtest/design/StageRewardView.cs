using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using DigCells = Bloomlings.Client.UI.Design.SprigGardenDigSheet;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// What a mini-game's stage gave, shown at its bar before the passage (<see cref="StageReward"/>, the owner's word of 2026-12-23): the kit
    /// says where the copies are, this lays the rewards' own pictures there with their counts, over the page and its header. Every mini-game with
    /// the checkpoints' bar draws it and lets the bar follow it (<see cref="OnBar"/>).
    /// </summary>
    public static class StageRewardView
    {
        /// <summary>The soft light behind a copy: its size beside the copy's own.</summary>
        private const float LightShare = 2.1f;

        /// <summary>The checkpoint of stage <paramref name="stage"/> on the bar <paramref name="bar"/>, where the bar rests while that stage is on.</summary>
        public static Box Spot(Box bar, SlingshotPhysicsCheckpoints checkpoints, int stage)
        {
            ProgressBarParts parts = ProgressBarLook.Parts(bar);
            return Box.FromCenter(parts.X(checkpoints.Track.At(stage, checkpoints.First(stage))), bar.CenterY, parts.Checkpoint, parts.Checkpoint);
        }

        /// <summary>Draws the copies of <paramref name="won"/> off their checkpoint <paramref name="spot"/>, <paramref name="t"/> seconds after the stage was done; <paramref name="picture"/> draws a reward's picture.</summary>
        public static void Draw(IPainter p, IReadOnlyList<SlingshotStage> won, float t, Box spot, Action<IPainter, SlingshotStage, Box> picture)
        {
            if (t < StageReward.OutAt || t >= StageReward.Gone(won.Count))
            {
                return;
            }

            p.Mark("ui.minigame.stage_reward");
            float full = StageReward.Full(won.Count, spot.Width, p.Width);
            for (int pass = 0; pass < 2; pass++)
            {
                // Every light under every copy, so that none lies over a neighbour.
                for (int i = 0; i < won.Count; i++)
                {
                    StageRewardPose at = StageReward.Copy(t, i, won.Count, spot.CenterX, spot.CenterY, spot.Width, p.Width);
                    if (!at.Shows)
                    {
                        continue;
                    }

                    if (pass == 0)
                    {
                        float light = spot.Width * at.Size * LightShare;
                        p.PushAlpha(0.8f * at.Light);
                        p.SpritePart(SprigGardenScreen.DigSheet, DigCells.Light, Box.FromCenter(at.X, at.Y, light, light));
                        p.PopAlpha();
                        continue;
                    }

                    // Its picture and its letters are made once at its full size and grow with the painter's own scale.
                    Box box = Box.FromCenter(at.X, at.Y, spot.Width * full, spot.Height * full);
                    p.PushTransform(0f, 0f, at.Size / full, at.X, at.Y);
                    picture(p, won[i], box);
                    if (won[i].Reward != SlingshotRewardKind.Chest)
                    {
                        SlingshotPhysicsScreen.Count(p, box, SlingshotPhysicsScreen.CountText(won[i]));
                    }

                    p.PopTransform();
                }
            }
        }

        /// <summary>Asks for its pictures ahead, so that none is read from the disk as the copies come off the bar.</summary>
        public static void Warm(IPainter p, IReadOnlyList<SlingshotStage> won, Box spot, Action<IPainter, SlingshotStage, Box> picture)
        {
            p.HasSprite(SprigGardenScreen.DigSheet);
            float side = spot.Width * StageReward.Full(won.Count, spot.Width, p.Width);
            foreach (SlingshotStage reward in won)
            {
                picture(p, reward, Box.FromCenter(spot.CenterX, spot.CenterY, side, side));
            }
        }

        /// <summary>
        /// What the bar shows <paramref name="t"/> seconds after stage <paramref name="stage"/> was done (less than none before it) with
        /// <paramref name="count"/> rewards: its checkpoint is reached as the fill gets there and the first copy comes off it, whatever the
        /// page did meanwhile, and its check waits until the last copy has gone.
        /// </summary>
        public static ProgressBarState OnBar(ProgressBarState state, int stage, float t, int count)
        {
            bool reached = t >= StageReward.OutAt;
            state.Progress = reached ? Math.Max(state.Progress, stage + 1f) : Math.Min(state.Progress, stage + 0.999f);
            state.SinceReached = reached ? t - StageReward.OutAt : -1f;
            state.CheckScale = reached ? StageReward.Check(t, count) : 1f;
            return state;
        }
    }
}
