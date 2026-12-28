using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using Dig = Bloomlings.Client.UI.Design.SprigGardenDigSheet;
using Sheet = Bloomlings.Client.UI.Design.ChestOpeningSheet;

namespace Bloomlings.Playtest.Design
{
    /// <summary>One thing of a claimed reward: how it is drawn, its count ("" for none), the place it goes to and the coins it is (0: none).</summary>
    public sealed class RewardShowItem
    {
        public RewardShowItem(Action<IPainter, Box> draw, string count, RewardShowPlace place, int coins = 0, SlingshotStage? held = null)
        {
            Draw = draw;
            Count = count;
            Place = place;
            Coins = coins;
            Held = held;
        }

        public Action<IPainter, Box> Draw { get; }

        public string Count { get; }

        public RewardShowPlace Place { get; }

        public int Coins { get; }

        /// <summary>The same as a chest's reward (<see cref="ChestOpeningView"/>), for what a gift holds.</summary>
        public SlingshotStage? Held { get; }
    }

    /// <summary>
    /// A claimed reward's show on a page (<see cref="RewardShowLook"/>): what was claimed (already credited), when, and the taps so far; and the
    /// places as they were before it, so that the number runs up and the avatar changes only as the reward lands.
    /// </summary>
    public sealed class RewardShow
    {
        /// <summary>How early a sound sets out (a phone takes longer to sound than to show), and how late it may still be played.</summary>
        private const float Early = 0.04f, Late = 0.25f;

        private readonly List<(float At, SoundCue Cue)> _cues = new List<(float, SoundCue)>();
        private int _played;

        /// <summary><paramref name="items"/>: a lone reward, or what the gift chest (<paramref name="chest"/>) holds, its coins first; <paramref name="coins"/> the coins before the claim, <paramref name="avatar"/> the avatar shown before it.</summary>
        public RewardShow(IReadOnlyList<RewardShowItem> items, ChestPlan? chest, float at, long coins, AvatarItem avatar)
        {
            Items = items;
            Chest = chest;
            At = at;
            CoinsBefore = coins;
            AvatarBefore = avatar;
            var held = new List<SlingshotStage>();
            foreach (RewardShowItem item in items)
            {
                if (item.Held != null)
                {
                    held.Add(item.Held);
                }
            }

            Held = held;
            LastLands = RewardShowLook.LastLands(items.Count, items[0].Coins > 0);
            _cues.Add((at + (chest == null ? RewardShowLook.BurstAt : RewardShowLook.LandAt), chest == null ? SoundCue.Win : SoundCue.Dig));
        }

        public IReadOnlyList<RewardShowItem> Items { get; }

        public ChestPlan? Chest { get; }

        public IReadOnlyList<SlingshotStage> Held { get; }

        /// <summary>When it was claimed, on the app's clock.</summary>
        public float At { get; }

        /// <summary>When the gift chest was tapped open, and when the rewards were taken (NaN: not yet).</summary>
        public float OpenedAt { get; private set; } = float.NaN;

        public float TakenAt { get; private set; } = float.NaN;

        public long CoinsBefore { get; }

        public AvatarItem AvatarBefore { get; }

        /// <summary>The seconds from the taking tap to the last landing.</summary>
        public float LastLands { get; }

        public float T(float now) => now - At;

        public float Tau(float now) => float.IsNaN(OpenedAt) || now < OpenedAt ? ChestOpening.Waiting : now - OpenedAt;

        /// <summary>The seconds since the rewards were taken, below 0 before.</summary>
        public float S(float now) => float.IsNaN(TakenAt) ? -1f : now - TakenAt;

        /// <summary>Whether it still covers the page (its taps are the show's), and whether it is over.</summary>
        public bool Covers(float now) => S(now) < RewardShowLook.LiftsAt(LastLands);

        public bool Over(float now) => S(now) >= RewardShowLook.Over(LastLands);

        /// <summary>
        /// A tap anywhere (or the system back): it opens the chest (one that still flies opens as it lands), then takes the rewards once they
        /// can be seen; an earlier one and any after it do nothing.
        /// </summary>
        public void Tap(float now)
        {
            if (Chest != null && float.IsNaN(OpenedAt))
            {
                if (T(now) >= RewardShowLook.FlyAt)
                {
                    OpenedAt = Math.Max(now, At + RewardShowLook.OpenFrom);
                    _cues.Add((OpenedAt + ChestOpening.OpenAt, SoundCue.Key));
                    _cues.Add((OpenedAt + ChestOpening.CountAt, SoundCue.Win));
                }

                return;
            }

            if (float.IsNaN(TakenAt) && now >= (Chest != null ? OpenedAt + RewardShowLook.HeldTakeFrom(Items.Count) : At + RewardShowLook.TakeFrom))
            {
                TakenAt = now;
                for (int i = 0; i < Items.Count; i++)
                {
                    _cues.Add((now + RewardShowLook.Leaves(i) + RewardShowLook.FlightFor, SoundCue.Clear));
                }

                if (Items[0].Coins > 0)
                {
                    _cues.Add((now + RewardShowLook.Lands(0, true), SoundCue.Clear));
                }

                _cues.Sort(_played, _cues.Count - _played, Comparer<(float At, SoundCue Cue)>.Create((a, b) => a.At.CompareTo(b.At)));
            }
        }

        /// <summary>The next sound due, each once; those long past (the page was away) are passed over.</summary>
        internal bool Sound(float now, out SoundCue cue)
        {
            for (; _played < _cues.Count && now + Early >= _cues[_played].At; _played++)
            {
                if (now - _cues[_played].At < Late)
                {
                    cue = _cues[_played++].Cue;
                    return true;
                }
            }

            cue = default;
            return false;
        }
    }

    /// <summary>
    /// Draws a claimed reward's show over its page (<see cref="RewardShowLook"/>; the owner's word and recording of 2026-12-28), last of all, and
    /// takes every tap while it covers the page. Its light is the chests' (<see cref="ChestOpeningSheet"/>), one mesh a layer.
    /// </summary>
    public static class RewardShowView
    {
        public const string Slot = "ui.reward.show";

        private const string DigSheet = PainterBase.DecorPrefix + OwnerPictures.GardenDig;

        /// <summary>The sparkles' golds (0xRRGGBB), a pale one, a warm one and a deep one in turn.</summary>
        private static readonly uint[] Golds = { 0xFFF3B0u, 0xFFD85Au, 0xFFB52Eu };

        private static readonly ChestMesh Light = new ChestMesh(), Sparks = new ChestMesh(Dig.Width, Dig.Height);

        /// <summary>
        /// One white four-pointed star <paramref name="side"/> pixels wide, a cell of the sheet the show draws its sparkles from: at any size, with nothing made for it
        /// (the pass' stars of 2026-12-21 were made anew at every size they passed through, and held a slow phone's page for them).
        /// </summary>
        public static void Glint(IPainter p, float x, float y, float side) => p.SpritePart(DigSheet, Dig.Glint, Box.FromCenter(x, y, side, side * 1.3f));

        public static RewardShowLayout Layout(IPainter p) =>
            RewardShowLook.Layout(new Box(0f, 0f, p.Width, p.Height), ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));

        /// <summary>
        /// Asks ahead for what a show of <paramref name="claims"/> will need (the light, the chest where one is a gift, the rewards at the show's size, the places), as idle work:
        /// while the page that has a Claim comes on. Without a painter that can, nothing.
        /// </summary>
        public static void Warm(IPainter p, DesignApp app, IReadOnlyList<RewardShow> claims)
        {
            if (!(p is IPictureWarmer warmer && warmer.WarmsPictures))
            {
                return;
            }

            RewardShowLayout l = Layout(p);
            warmer.Warm(() =>
            {
                p.HasSprite(ChestOpeningView.Fx);
                p.HasSprite(DigSheet);
                foreach (RewardShow claim in claims)
                {
                    foreach (RewardShowItem item in claim.Items)
                    {
                        item.Draw(p, Box.FromCenter(0f, 0f, l.Side, l.Side));
                        Place(p, app, claim, item.Place, 1f, -1f);
                    }
                }
            });
            foreach (RewardShow claim in claims)
            {
                if (claim.Chest != null)
                {
                    ChestOpeningView.Warm(p, claim.Chest, claim.Held);
                }
            }
        }

        /// <summary>The show now; false once it is over.</summary>
        public static bool Draw(IPainter p, DesignApp app, RewardShow show)
        {
            float now = app.Now;
            if (show.Over(now))
            {
                return false;
            }

            while (show.Sound(now, out SoundCue cue))
            {
                app.Sound.Play(cue);
            }

            // Whatever is not there yet comes in when it is: the page is never held for it.
            if (p is ITransientPictures transient)
            {
                transient.Transient(() => Layers(p, app, show, now));
            }
            else
            {
                Layers(p, app, show, now);
            }

            if (show.Covers(now))
            {
                p.Hit(new Box(0f, 0f, p.Width, p.Height), () => show.Tap(app.Now));
            }

            return true;
        }

        private static void Layers(IPainter p, DesignApp app, RewardShow show, float now)
        {
            RewardShowLayout l = Layout(p);
            float t = show.T(now), s = show.S(now);
            p.Mark(Slot);
            float dark = RewardShowLook.Darkness(t, s, show.LastLands);
            if (dark > 0f)
            {
                p.FillRect(l.Screen, C.RewardShowDark.WithAlpha(dark));
            }

            if (show.Chest != null)
            {
                Gift(p, show, show.Chest, l, t, show.Tau(now), s);
            }
            else
            {
                Lone(p, show.Items[0], l, t, s);
            }

            float since = show.Chest == null ? t - RewardShowLook.WordsAt : show.Tau(now) - RewardShowLook.HeldWordsAt(show.Items.Count);
            float words = RewardShowLook.Words(since, s);
            if (words > 0f)
            {
                p.PushTransform(l.X, show.Chest == null ? l.WordsY : l.Chest.ButtonY, words, 0f, 0f);
                ChestOpeningView.Letters(p, PlaytestText.T("reward.tap_claim"), 0f, 0f, RewardShowLook.WordLetters * l.U, l.Screen.Width * 0.8f, ChestOpening.WordsLook);
                p.PopTransform();
            }

            if (s > 0f)
            {
                Places(p, app, show, s);
                Flights(p, show, l, now, s);
            }
        }

        // ---- A lone reward ------------------------------------------------------------------------------------------------

        private static void Lone(IPainter p, RewardShowItem item, in RewardShowLayout l, float t, float s)
        {
            Light.Clear();
            Light.Add(Sheet.Glow, RewardShowLook.Glow(l, t, s));
            for (int i = 0; i < RewardShowLook.Halo; i++)
            {
                Light.Add(Sheet.Ray, RewardShowLook.HaloRay(l, i, t, s), 0.5f, 1f);
            }

            for (int i = 0; i < RewardShowLook.Rays; i++)
            {
                Light.Add(Sheet.Ray, RewardShowLook.Ray(l, i, t), 0.5f, 1f);
            }

            ChestPose flash = RewardShowLook.Flash(l, t);
            Light.Add(Sheet.Flash, flash);
            Flush(p, Light, ChestOpeningView.Fx);

            RewardShowLayout layout = l;
            Trail(p, 11, t - RewardShowLook.FlyAt, RewardShowLook.FlyFor, 0.55f * l.Side, l.U * 1.5f, w => RewardShowLook.LonePath(layout, w));
            ChestPose pose = RewardShowLook.Lone(l, t);
            if (pose.Shown && s < RewardShowLook.LeaveAt)
            {
                Thing(p, item, l.Side, pose);
                if (flash.Shown)
                {
                    // The light over the reward too, for a blink.
                    Light.Clear();
                    Light.Add(Sheet.Flash, new ChestPose(pose.X, pose.Y, flash.ScaleX * 0.8f, flash.ScaleY * 0.8f, 0.0, 0.5f * flash.Alpha));
                    Flush(p, Light, ChestOpeningView.Fx);
                }
            }

            (int amount, float count, _) = ChestOpening.Count(0, item.Coins, ChestOpening.CountAt + (t - RewardShowLook.CountAt));
            count *= s < 0f ? 1f : 1f - Motion.In(Motion.Span(s, 0f, RewardShowLook.WordsGo));
            if (item.Count.Length > 0 && count > 0f)
            {
                string text = item.Coins > 9 ? PlaytestText.F("bloompass.plus", NumberText.Group(amount)) : item.Count;
                p.PushTransform(pose.X, pose.Y + (0.5f * l.Side) + (34f * l.U), count, 0f, 0f);
                ChestOpeningView.Letters(p, text, 0f, 0f, RewardShowLook.CountLetters * l.U, l.Screen.Width * 0.8f, ChestOpening.CountLook);
                p.PopTransform();
            }

            Sparks.Clear();
            for (int i = 0; i < RewardShowLook.Stars; i++)
            {
                Sparks.Add(Dig.Glint, RewardShowLook.Star(l, i, t), 0.5f, 0.5f, Golds[i % Golds.Length]);
            }

            Flush(p, Sparks, DigSheet);
        }

        /// <summary>A thing at one size, moved, turned and scaled there, so its picture is asked for at no other size.</summary>
        private static void Thing(IPainter p, RewardShowItem item, float side, in ChestPose pose)
        {
            p.Mark(Slot);
            p.PushTransform(pose.X, pose.Y, 1f, 0f, 0f);
            p.PushRotate(pose.Turn, 0f, 0f);
            p.PushSquash(pose.ScaleX, pose.ScaleY, 0f, 0f);
            item.Draw(p, Box.FromCenter(0f, 0f, side, side));
            p.PopTransform();
            p.PopTransform();
            p.PopTransform();
        }

        // ---- A gift -------------------------------------------------------------------------------------------------------

        private static void Gift(IPainter p, RewardShow show, ChestPlan plan, in RewardShowLayout l, float t, float tau, float s)
        {
            RewardShowLayout layout = l;
            ChestOpeningLayout c = l.Chest;
            Trail(p, 12, t - RewardShowLook.FlyAt, RewardShowLook.FlyFor, 300f * c.V, l.U * 1.5f, w =>
            {
                (float x, float y) = RewardShowLook.ChestPath(layout, w);
                return (x, y - (190f * layout.Chest.V));
            });

            ChestPose chest = RewardShowLook.Chest(l, plan.Rig, t, tau);
            if (!chest.Shown)
            {
                return;
            }

            var opening = new ChestShow(plan, c, RewardShowLook.ChestTime(t), tau);

            // Once its rewards are taken the chest goes, down into its own foot.
            float left = s < 0f ? 1f : 1f - Motion.In(Motion.Span(s, 0.04f, 0.30f));
            if (left > 0f)
            {
                p.PushTransform(0f, 0f, left, c.X, c.Ground);
                ChestOpeningView.Alone(p, opening, chest, show.Held);
                p.PopTransform();
            }

            if (s < 0f)
            {
                ChestOpeningView.Held(p, opening, show.Held);
            }
        }

        // ---- The places and the flights -----------------------------------------------------------------------------------

        private static ReferenceHomeRegions Home(IPainter p) => ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));

        /// <summary>Where the things of a place land: the coin of the coins' pill, the avatar's middle, "Level N".</summary>
        public static (float X, float Y) Target(IPainter p, RewardShowPlace place)
        {
            ReferenceHomeRegions r = Home(p);
            Box box = place == RewardShowPlace.Coins ? HomeScreen.CoinPillBox(r) : place == RewardShowPlace.Avatar ? HomeScreen.MockAvatar(r) : HomeScreen.MockPlay(r);
            return place == RewardShowPlace.Coins ? (box.Left + (box.Height * 0.1f), box.CenterY) : (box.CenterX, box.CenterY);
        }

        private static void Places(IPainter p, DesignApp app, RewardShow show, float s)
        {
            float there = RewardShowLook.Place(s, show.LastLands);
            for (int k = 0; k < 3; k++)
            {
                var place = (RewardShowPlace)k;
                foreach (RewardShowItem item in show.Items)
                {
                    if (item.Place == place)
                    {
                        Place(p, app, show, place, there, s);
                        break;
                    }
                }
            }
        }

        /// <summary>A place at the share <paramref name="there"/> of its way in, as it is <paramref name="s"/> seconds after the taking tap.</summary>
        private static void Place(IPainter p, DesignApp app, RewardShow show, RewardShowPlace place, float there, float s)
        {
            ReferenceHomeRegions r = Home(p);
            float swell = 1f + Swell(show, place, s);
            (float x, float y) = Target(p, place);
            if (place == RewardShowPlace.Level)
            {
                Box play = HomeScreen.MockPlay(r);
                p.PushTransform(0f, (1f - there) * (p.Height - play.Top + (play.Height * 0.3f)), 1f, 0f, 0f);
                p.PushTransform(0f, 0f, swell, x, y);
                TypeStyle type = DesignTokens.Type.ButtonLarge with { Size = Math.Max(DesignTokens.Type.ButtonLarge.Size, r.Play.Height * ReferenceHomeRegions.PlayLabelShare / p.Scale) * 0.82f };
                Kit.PrimaryButton(p, play, PlaytestText.F("common.level", NumberText.Group(app.Meta.CurrentLevel)), s_covered, type, decorate: true, playArrow: false, hero: true,
                    heroArt: PainterBase.DecorPrefix + SkinSlices.PlayFlowers.Picture, letters: PrimaryActionDesign.MockPlayLetters);
            }
            else
            {
                Box box = place == RewardShowPlace.Coins ? HomeScreen.CoinPillBox(r) : HomeScreen.MockAvatar(r);
                p.PushTransform(0f, (there - 1f) * (box.Bottom + (box.Height * 0.6f)), 1f, 0f, 0f);
                p.PushTransform(0f, 0f, swell, x, y);
                if (place == RewardShowPlace.Coins)
                {
                    HomeScreen.CoinPill(p, r, show.CoinsBefore + Counted(show, s), null);
                }
                else
                {
                    Kit.Avatar(p, box, Landed(show, place, s) < 0f ? show.AvatarBefore : app.Meta.Profile.Avatar, app.Meta.Wardrobe.Profile.Frame, null, null, sceneFrame: true);
                }
            }

            p.PopTransform();
            p.PopTransform();
        }

        private static readonly Action s_covered = () => { };

        private static int Counted(RewardShow show, float s)
        {
            int sum = 0;
            for (int i = 0; i < show.Items.Count; i++)
            {
                sum += show.Items[i].Coins > 0 ? RewardShowLook.Counted(s, RewardShowLook.Leaves(i), show.Items[i].Coins) : 0;
            }

            return sum;
        }

        /// <summary>The seconds since the last thing landed in <paramref name="place"/>, below 0 before the first.</summary>
        private static float Landed(RewardShow show, RewardShowPlace place, float s)
        {
            float last = -1f;
            for (int i = 0; i < show.Items.Count; i++)
            {
                RewardShowItem item = show.Items[i];
                for (int j = 0; item.Place == place && j < (item.Coins > 0 ? RewardShowLook.Coins : 1); j++)
                {
                    float since = s - RewardShowLook.Leaves(i) - RewardShowLook.FlightFor - (RewardShowLook.CoinApart * j);
                    last = since >= 0f && (last < 0f || since < last) ? since : last;
                }
            }

            return last;
        }

        /// <summary>How much a place has swollen: every thing that lands adds its bump, up to one and a half.</summary>
        private static float Swell(RewardShow show, RewardShowPlace place, float s)
        {
            float sum = 0f;
            for (int i = 0; i < show.Items.Count; i++)
            {
                RewardShowItem item = show.Items[i];
                int parts = item.Coins > 0 ? RewardShowLook.Coins : 1;
                for (int j = 0; item.Place == place && j < parts; j++)
                {
                    sum += RewardShowLook.Landed(s - RewardShowLook.Leaves(i) - RewardShowLook.FlightFor - (RewardShowLook.CoinApart * j)) * (parts > 1 ? 0.45f : 1f);
                }
            }

            return Math.Min(0.16f, sum);
        }

        private static void Flights(IPainter p, RewardShow show, in RewardShowLayout l, float now, float s)
        {
            int count = show.Items.Count;
            for (int i = count - 1; i >= 0; i--)
            {
                RewardShowItem item = show.Items[i];
                float leaves = RewardShowLook.Leaves(i), side, x0, y0;
                if (show.Chest == null)
                {
                    ChestPose at = RewardShowLook.Lone(l, show.T(now));
                    (x0, y0, side) = (at.X, at.Y, l.Side);
                }
                else
                {
                    ChestPose at = ChestOpening.Reward(i, count, l.Chest, show.Tau(now));
                    (x0, y0, side) = (at.X, at.Y, ChestOpening.IconSize * at.ScaleX);
                }

                (float x1, float y1) = Target(p, item.Place);
                float lean = item.Place == RewardShowPlace.Level ? (i % 2 == 0 ? 1f : -1f) : 1f;
                if (item.Coins > 0)
                {
                    CoinsAway(p, item, l, s, leaves, x0, y0, x1, y1, side, i, show.Chest == null);
                    continue;
                }

                ChestPose pose = RewardShowLook.Flight(s, leaves, x0, y0, x1, y1, lean, item.Place == RewardShowPlace.Avatar ? HomeScreen.MockAvatar(Home(p)).Width / side : 0.34f * l.Side / side);
                Trail(p, 20 + i, s - leaves, RewardShowLook.FlightFor, 0.4f * side, l.U, w => RewardShowLook.FlightPath(w, x0, y0, x1, y1, lean));
                if (pose.Shown && (show.Chest != null || s >= RewardShowLook.LeaveAt))
                {
                    Thing(p, item, side, pose);
                }

                Landing(p, 40 + i, s - leaves - RewardShowLook.FlightFor, x1, y1, 420f * l.U, l.U);
            }
        }

        /// <summary>A sum of coins: the heap shrinks as its coins fly out of it one by one, each with a glow, into the pill's coin.</summary>
        private static void CoinsAway(IPainter p, RewardShowItem item, in RewardShowLayout l, float s, float leaves, float x0, float y0, float x1, float y1, float side, int seed, bool lone)
        {
            float heap = RewardShowLook.Heap(s, leaves);
            if (heap > 0f && (!lone || s >= RewardShowLook.LeaveAt))
            {
                Thing(p, item, side, new ChestPose(x0, y0, heap, heap));
            }

            float coin = Math.Min(170f * l.U, side * 0.6f);
            for (int j = RewardShowLook.Coins - 1; j >= 0; j--)
            {
                float leave = leaves + (RewardShowLook.CoinApart * j), lean = 0.35f + (0.75f * Motion.Vary(seed, j, 7));
                float from = (Motion.Vary(seed, j, 8) - 0.5f) * side * 0.5f, up = (Motion.Vary(seed, j, 9) - 0.6f) * side * 0.35f, sx = x0 + from, sy = y0 + up;
                Trail(p, 60 + j, s - leave, RewardShowLook.FlightFor, coin * 0.6f, l.U * 0.8f, w => RewardShowLook.FlightPath(w, sx, sy, x1, y1, lean), 10);
                ChestPose pose = RewardShowLook.Flight(s, leave, sx, sy, x1, y1, lean, 0.62f);
                if (pose.Shown && s > leave)
                {
                    int phases = Sheet.Spin.Length, cell = (int)(((s - leave) * 14f) + j) % phases;
                    Light.Clear();
                    float z = coin / Sheet.Spin[cell].Height * pose.ScaleX;
                    Light.Add(Sheet.Glow, new ChestPose(pose.X, pose.Y, coin / 120f * pose.ScaleX, coin / 120f * pose.ScaleX, 0.0, 0.7));
                    Light.Add(Sheet.Spin[cell], new ChestPose(pose.X, pose.Y, z, z, pose.Turn));
                    Flush(p, Light, ChestOpeningView.Fx);
                }

                if (j == 0 || j == RewardShowLook.Coins - 1)
                {
                    Landing(p, 80 + j, s - leave - RewardShowLook.FlightFor, x1, y1, 330f * l.U, l.U);
                }
            }
        }

        private static void Landing(IPainter p, int seed, float since, float x, float y, float size, float u)
        {
            ChestPose flash = RewardShowLook.LandFlash(since, x, y, size);
            if (!flash.Shown)
            {
                return;
            }

            Light.Clear();
            Light.Add(Sheet.Glow, new ChestPose(x, y, flash.ScaleX * 1.5f, flash.ScaleY * 1.5f, 0.0, flash.Alpha));
            Light.Add(Sheet.Flash, new ChestPose(x, y, flash.ScaleX * 0.75f, flash.ScaleY * 0.75f, 0.0, flash.Alpha));
            Flush(p, Light, ChestOpeningView.Fx);
            Sparks.Clear();
            for (int i = 0; i < RewardShowLook.LandStars; i++)
            {
                Sparks.Add(Dig.Glint, RewardShowLook.LandStar(seed, i, since, x, y, size * 0.55f, u), 0.5f, 0.5f, Golds[i % Golds.Length]);
            }

            Flush(p, Sparks, DigSheet);
        }

        /// <summary>The golden sparkles left along a way (<paramref name="path"/> by the share of its time), each second one a soft mote; <paramref name="every"/> of them.</summary>
        private static void Trail(IPainter p, int seed, float since, float length, float spread, float u, Func<float, (float X, float Y)> path, int every = RewardShowLook.Trail)
        {
            if (since <= 0f || since >= length + RewardShowLook.TrailFor)
            {
                return;
            }

            Light.Clear();
            Sparks.Clear();
            for (int i = 0; i < RewardShowLook.Trail; i += Math.Max(1, RewardShowLook.Trail / every))
            {
                (float at, ChestPose glow) = RewardShowLook.Sparkle(seed, i, since, length, spread, u);
                if (!glow.Shown)
                {
                    continue;
                }

                (float x, float y) = path(at);
                float z = glow.ScaleX;
                Light.Add(Sheet.Glow, new ChestPose(x + glow.X, y + glow.Y, z * 0.42f, z * 0.42f, 0.0, glow.Alpha));
                Sparks.Add(Dig.Glint, new ChestPose(x + glow.X, y + glow.Y, z, z, glow.Turn, glow.Alpha), 0.5f, 0.5f, Golds[i % Golds.Length]);
            }

            Flush(p, Light, ChestOpeningView.Fx);
            Flush(p, Sparks, DigSheet);
        }

        private static void Flush(IPainter p, ChestMesh mesh, string sheet)
        {
            if (mesh.IndexCount > 0)
            {
                p.Mark(Slot);
                p.Triangles(MeshTexture.Sprite(sheet), mesh.Positions, mesh.Uvs, mesh.Indices, 0, mesh.VertexCount, 0, mesh.IndexCount, 1f, null, mesh.Tints);
            }

            mesh.Clear();
        }
    }
}
