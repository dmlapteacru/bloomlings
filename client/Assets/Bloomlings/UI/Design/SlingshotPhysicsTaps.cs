// Slingshot+'s taps: like its game, they need Jitter2 (BLOOMLINGS_PHYSICS3D); Unity compiles them to nothing.
#if BLOOMLINGS_PHYSICS3D
using System;
using Bloomlings.Client.Meta.MiniGames;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>
    /// The player's taps on Slingshot+'s scene and the shots they become on the page's clock, one about every
    /// <see cref="SlingshotPhysicsLook.ReloadSeconds"/> whatever still falls (the owner's word of 2026-12-22): a tap picks what shows under it now, though
    /// it moves; Twig winds up for it, or keeps it as the next one while he is not ready (<see cref="SlingshotWindUp"/>); and what it
    /// meant is looked at again as he starts and as he lets go (<see cref="SlingshotPhysicsGame.Renew"/>): the thing itself wherever it
    /// has got to, else what is left at the point, and with nothing there the acorn stays. Engine-free.
    /// </summary>
    public sealed class SlingshotPhysicsTaps
    {
        private PhysicsAim _aim, _next;
        private float _last = -1f;

        public SlingshotPhysicsTaps(SlingshotWindUp windUp)
        {
            WindUp = windUp;
        }

        public SlingshotWindUp WindUp { get; }

        /// <summary>Where the thing Twig winds up for shows now (null: he does not), and the one tapped for the shot after it.</summary>
        public (float U, float V)? Aimed(SlingshotPhysicsGame game) => WindUp.Winding ? game.Where(_aim) : ((float, float)?)null;

        public (float U, float V)? NextAimed(SlingshotPhysicsGame game) => WindUp.Next != null ? game.Where(_next) : ((float, float)?)null;

        /// <summary>
        /// A tap at the view-plane point (u, v): on what shows there, else on the nearest thing within
        /// <see cref="SlingshotPhysicsLook.TapReach"/>; Twig winds up, or shoots it next. Whether it was taken;
        /// <paramref name="empty"/> when it was not for want of an acorn (the one he is about to shoot is spent already).
        /// </summary>
        public bool Tap(SlingshotPhysicsGame game, float u, float v, float now, out bool empty)
        {
            empty = false;
            if (game.StageCleared || game.Finished)
            {
                return false;
            }

            PhysicsAim aim = game.Aim(u, v);
            if (aim.Id < 0)
            {
                if (game.Near(u, v, SlingshotPhysicsLook.TapReach) is not (float nu, float nv))
                {
                    return false;
                }

                aim = game.Aim(nu, nv);
            }

            if (game.Acorns <= (WindUp.Winding ? 1 : 0))
            {
                empty = true;
                return false;
            }

            switch (WindUp.Tap(aim.U, aim.V, now))
            {
                case SlingshotTap.WindsUp:
                    _aim = aim;
                    return true;
                case SlingshotTap.Next:
                    _next = aim;
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Moves the game on to the page's clock <paramref name="now"/>: the world takes its fixed steps for the time passed (a frame
        /// longer than a tenth of a second counts as one, so a pause never makes a jump, and Twig waits with the world). A release that
        /// falls in the frame fires there: the game's clock goes to the release, the acorn leaves the pouch for the thing tapped, and the
        /// rest of the frame is the shot's. A tap that waits winds up at the very moment he is ready. Whether an acorn left.
        /// </summary>
        public bool Update(SlingshotPhysicsGame game, float now)
        {
            if (_last < 0f || now < _last)
            {
                _last = now;
            }

            float step = Math.Min(0.1f, now - _last), at = now - step;
            if (now - _last > step)
            {
                WindUp.Hold(now - _last - step);
            }

            _last = now;
            bool fired = false;
            while (true)
            {
                bool release = WindUp.Due(now), next = !release && WindUp.NextDue(now);
                float until = Math.Max(at, Math.Min(now, release ? WindUp.ReleaseAt : next ? WindUp.ReadyAt : now));
                game.Advance(until - at);
                at = until;
                if (game.Items.Count == 0 && (WindUp.Winding || WindUp.Next != null))
                {
                    // The table is empty: he lets the band down, and the waiting tap is off.
                    WindUp.Lower(at);
                    WindUp.DropNext();
                    continue;
                }

                if (release)
                {
                    if (game.Renew(_aim, SlingshotPhysicsGame.FlightSeconds, SlingshotPhysicsLook.TapReach) is { } aim)
                    {
                        WindUp.Release(now);
                        fired |= game.FireAt(aim);
                    }
                    else
                    {
                        WindUp.Lower(at);
                    }
                }
                else if (next)
                {
                    if (game.Renew(_next, WindUp.ReleaseSeconds + SlingshotPhysicsGame.FlightSeconds, SlingshotPhysicsLook.TapReach) is { } aim)
                    {
                        _aim = aim;
                        (float u, float v) = game.Where(aim);
                        WindUp.StartNext(u, v, at);
                    }
                    else
                    {
                        WindUp.DropNext();
                    }
                }
                else
                {
                    return fired;
                }
            }
        }
    }
}
#endif
