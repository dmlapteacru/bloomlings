using System;
using System.Collections.Generic;
using System.IO;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Home's team in the app (the owner's mockup and takes of 2026-12-17): the saved team (a line in the data folder's
    /// <c>home-team.txt</c>, with whether the editor was opened once), the editor while "My Glade" is open, each hero's take
    /// player, where each hero was drawn last (a change glides from there), the hero whose card is open on Home, the editor's
    /// toast, and who came out on each win.
    /// </summary>
    public sealed class HomeTeamSession
    {
        private const string FileName = "home-team.txt";
        private readonly string? _folder;
        private readonly Dictionary<string, TeamHeroPlayer> _players = new Dictionary<string, TeamHeroPlayer>();
        private readonly Dictionary<int, HeroVideoFrame> _shown = new Dictionary<int, HeroVideoFrame>();

        /// <summary>Whether the heroes keep still: Home is drawn under a loading screen (<see cref="DesignApp.DrawingAhead"/>).</summary>
        internal bool Still { get; set; }

        public HomeTeamSession(string? folder)
        {
            _folder = folder;
            string[] lines = Array.Empty<string>();
            try
            {
                if (folder != null && File.Exists(Path.Combine(folder, FileName)))
                {
                    lines = File.ReadAllLines(Path.Combine(folder, FileName));
                }
            }
            catch (IOException)
            {
            }

            Saved = HomeTeam.Parse(lines.Length > 0 ? lines[0] : null);
            TipSeen = lines.Length > 1 && lines[1].Trim() == "tip=1";
        }

        /// <summary>The team Home shows.</summary>
        public HomeTeam Saved { get; private set; }

        /// <summary>Whether the editor was opened once (the Looks bubble calls until then, the mockup's first-time tip).</summary>
        public bool TipSeen { get; private set; }

        /// <summary>The editor while "My Glade" is open, else null.</summary>
        public HomeTeamEditor? Editor { get; private set; }

        /// <summary>The team drawn now: the edited one while the editor is open.</summary>
        public HomeTeam Shown => Editor?.Team ?? Saved;

        /// <summary>Where each hero was drawn last, and where a change glides from.</summary>
        public Dictionary<int, TeamPlace> Drawn { get; private set; } = new Dictionary<int, TeamPlace>();

        public Dictionary<int, TeamPlace> From { get; private set; } = new Dictionary<int, TeamPlace>();

        /// <summary>When the team last changed (on the app's clock).</summary>
        public float ChangedAt { get; private set; } = -10f;

        /// <summary>The hero whose card is open on Home (-1: none) and when it opened.</summary>
        public int Menu { get; set; } = -1;

        public float MenuAt { get; set; }

        /// <summary>Each hero's touch target on Home, drawn last.</summary>
        public Dictionary<int, Box> Parts { get; } = new Dictionary<int, Box>();

        /// <summary>The editor's toast and until when it shows.</summary>
        public string? Toast { get; private set; }

        public float ToastUntil { get; private set; }

        /// <summary>The player of <paramref name="hero"/>'s skin take (made on first use, its idle seeded by the hero).</summary>
        public TeamHeroPlayer? Player(int hero, float now)
        {
            TeamSkin skin = HomeTeamCatalog.Skin(Shown, hero);
            if (_players.TryGetValue(skin.Take, out TeamHeroPlayer? player))
            {
                return player;
            }

            HeroVideoLook? look = HomeTeamTakes.Find(skin.Take);
            if (look == null)
            {
                return null;
            }

            player = new TeamHeroPlayer(look, now, hero + 1);
            _players[skin.Take] = player;
            return player;
        }

        private readonly Dictionary<int, int> _winners = new Dictionary<int, int>();
        private readonly List<int> _recentWinners = new List<int>();

        /// <summary>
        /// The hero who comes out on <paramref name="level"/>'s win (the doc's §9, <see cref="HomeTeamWin.Pick"/>): drawn once a
        /// level from the team on Home and remembered, so the card keeps it while it shows.
        /// </summary>
        public int WinHero(int level)
        {
            if (!_winners.TryGetValue(level, out int hero) || !Saved.IsOn(hero))
            {
                hero = HomeTeamWin.Pick(Saved, _recentWinners, level);
                _winners[level] = hero;
                _recentWinners.Add(hero);
            }

            return hero;
        }

        /// <summary>The frame drawn last for <paramref name="hero"/> (kept while the next one decodes).</summary>
        public HeroVideoFrame? ShownFrame(int hero) => _shown.TryGetValue(hero, out HeroVideoFrame f) ? f : (HeroVideoFrame?)null;

        public void SetShown(int hero, HeroVideoFrame frame) => _shown[hero] = frame;

        /// <summary>Where the win's hero was drawn last (<see cref="HomeTeamScreen.WinHero"/>), or null.</summary>
        public TeamPlace? WinPlace { get; set; }

        /// <summary>Home comes in under a win standing in its garden: the win's hero glides from there to its own place.</summary>
        public void ArriveFromWin(float now)
        {
            if (WinPlace is TeamPlace place)
            {
                From = new Dictionary<int, TeamPlace> { [place.Hero] = place };
                ChangedAt = now;
            }
        }

        /// <summary>The team is about to change: the heroes glide from where they were drawn.</summary>
        public void Changing(float now)
        {
            From = new Dictionary<int, TeamPlace>(Drawn);
            ChangedAt = now;
        }

        /// <summary>Opens the editor on <paramref name="hero"/> (or the first hero on Home).</summary>
        public void Open(int? hero, float now)
        {
            Changing(now);
            Editor = new HomeTeamEditor(Saved);
            Editor.Open(hero);
            Menu = -1;
            Toast = null;
            if (!TipSeen)
            {
                TipSeen = true;
                Save();
            }
        }

        /// <summary>Closes the editor, keeping the edited team (<paramref name="keep"/>) or not.</summary>
        public void Close(bool keep, float now)
        {
            if (Editor == null)
            {
                return;
            }

            Changing(now);
            if (keep)
            {
                Saved = Editor.Commit();
                Save();
            }

            Editor = null;
            Toast = null;
        }

        /// <summary>A toast in the editor for <see cref="HomeTeamLook.ToastSeconds"/>.</summary>
        public void ShowToast(string text, float now)
        {
            Toast = text;
            ToastUntil = now + HomeTeamLook.ToastSeconds;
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
                File.WriteAllLines(Path.Combine(_folder, FileName), new[] { Saved.Format(), TipSeen ? "tip=1" : "tip=0" });
            }
            catch (IOException)
            {
            }
        }
    }

    /// <summary>
    /// Home's team and its editor "My Glade" (the owner's mockup and takes of 2026-12-17; the rule of
    /// product/design/Bloomlings-home-heroes-and-animations-v3.md). On Home the heroes on the team stand by the mockup's schemes
    /// on Play's top, each resting on its Home Pose and playing 01 Idle now and then; a tap opens its card (its name, its
    /// Special and its Joy); only the Looks bubble at the right's bottom (calling until the editor was opened once) opens the
    /// editor (the owner's word of 2026-12-17: "remove Change look, changes only through the bubble"). The win screen's hero comes from the team
    /// (<see cref="WinHero"/>). The editor takes everything off Home but the garden: the title, a badge a hero in its blue
    /// glass (a tap selects the hero, the plus brings one back), the hint, the heroes larger with the selected one in its glow
    /// and ring, and the panel with the hero's name, Remove (never the last one), its skins, Cancel and Done.
    /// </summary>
    public static class HomeTeamScreen
    {
        /// <summary>How many frames ahead a playing hero asks for (decoded before they are due).</summary>
        private const int FramesAhead = 3;

        /// <summary>The win's heroes keep their last frame under their own keys, apart from Home's.</summary>
        private const int WinKey = 100;

        /// <summary>Whether the takes are in (every hero's pose frame), so Home shows the team instead of the four heroes' picture.</summary>
        public static bool Ready(IPainter p)
        {
            foreach (HeroVideoLook look in HomeTeamTakes.Looks)
            {
                if (look.Pose is not HeroVideoFrame pose || !p.HasSprite(PainterBase.HeroMotionPrefix + pose.Name))
                {
                    return false;
                }
            }

            return HomeTeamTakes.Looks.Count > 0;
        }

        /// <summary>A hero's picture's width to its height (its pose's), for the lineup.</summary>
        private static Func<int, float> Aspect(HomeTeam team) => hero =>
        {
            HeroVideoLook? look = HomeTeamTakes.Find(HomeTeamCatalog.Skin(team, hero).Take);
            return look?.Pose is HeroVideoFrame pose ? pose.Width / (float)Math.Max(1, look.Height) : 0.7f;
        };

        // ---- Home ----

        /// <summary>
        /// The team on Home: its places from the bar's bottom to Play's top, gliding after a change, far to near; each hero's
        /// tap on its free part (clear of Home's buttons, <paramref name="taken"/>) opens its card.
        /// </summary>
        public static void Home(IPainter p, ReferenceHomeRegions r, DesignApp app, IReadOnlyList<Box> taken)
        {
            HomeTeamSession s = app.Team;
            if (s.Editor != null)
            {
                return;
            }

            p.Mark("ui.home.team");
            IReadOnlyList<TeamPlace> targets = HomeTeamLook.Home(s.Saved, p.Width, HomeBubbles.Bar(r).Bottom, HomeScreen.MockPlay(r).Top, Aspect(s.Saved));
            IReadOnlyList<TeamPlace> places = Heroes(p, app, targets, -1);
            if (app.Overlays.Count > 0)
            {
                return;
            }

            // The touch targets cut clear of Home's buttons.
            IReadOnlyList<(int Hero, Box Part)> parts = Parts(p, places, taken);
            s.Parts.Clear();
            foreach ((int hero, Box part) in parts)
            {
                s.Parts[hero] = part;
                p.Hit(part, () => TapHero(app, hero));
            }

        }

        /// <summary>
        /// The heroes' touch targets: near to far, each hero's box (a little narrower, grown to the touch size) cut clear of <paramref name="obstacles"/>
        /// and of the nearer heroes' parts, so no two overlap; a part smaller than the touch minimum takes none.
        /// </summary>
        private static IReadOnlyList<(int Hero, Box Part)> Parts(IPainter p, IReadOnlyList<TeamPlace> farToNear, IReadOnlyList<Box> obstacles)
        {
            var parts = new List<(int Hero, Box Part)>();
            var covered = new List<Box>(obstacles);
            float min = p.U(DesignTokens.Size.TouchMin);
            for (int i = farToNear.Count - 1; i >= 0; i--)
            {
                TeamPlace place = farToNear[i];
                Box box = place.Box;
                Box part = HomeScreen.Clear(Kit.Touch(p, new Box(box.Left + (box.Width * 0.08f), box.Top + (box.Height * 0.04f), box.Right - (box.Width * 0.08f), box.Bottom)), covered, min);
                if (part.Width < min || part.Height < min)
                {
                    continue;
                }

                parts.Add((place.Hero, part));
                covered.Add(part);
            }

            return parts;
        }

        private static void TapHero(DesignApp app, int hero)
        {
            HomeTeamSession s = app.Team;
            s.Menu = s.Menu == hero ? -1 : hero;
            s.MenuAt = app.Now;
        }

        /// <summary>
        /// The hero card's looks to choose from (the owner's word of 2026-12-17: "use another popup look, show me and I'll pick,
        /// and of the buttons"): A the wooden card frame, B the popups' cream card, C the mockup's cream card in a brown line,
        /// D the hero's own colour, E the editor's dark glass.
        /// </summary>
        public static readonly string[] CardLooks = { "A", "B", "C", "D", "E" };

        /// <summary>The card's button looks: 1 two blue pills, 2 a blue and a green pill, 3 picture tiles of the actions, 4 cream buttons.</summary>
        public static readonly string[] ButtonLooks = { "1", "2", "3", "4" };

        /// <summary>The owner's choice of 2026-12-17 ("E1 is my choice"): the dark glass with two blue pills.</summary>
        public const int ChosenCardLook = 4, ChosenButtonLook = 0;

        /// <summary>The card's look shown now (an index of <see cref="CardLooks"/>; the others are kept as a library).</summary>
        public static int CardLook { get; set; } = ChosenCardLook;

        /// <summary>The card's buttons shown now (an index of <see cref="ButtonLooks"/>).</summary>
        public static int ButtonLook { get; set; } = ChosenButtonLook;

        /// <summary>
        /// The tapped hero's card over its head, its tail toward the hero, popping in, in the look chosen
        /// (<see cref="CardLook"/>, <see cref="ButtonLook"/>): its name, its Special and its Joy, and its Wave where its take has
        /// one (each plays once from the pose; a busy hero takes none); a tap anywhere else closes it.
        /// </summary>
        public static void HeroCard(IPainter p, ReferenceHomeRegions r, DesignApp app)
        {
            HomeTeamSession s = app.Team;
            int hero = s.Menu;
            if (hero < 0 || s.Editor != null || app.Overlays.Count > 0 || !s.Saved.IsOn(hero) || !s.Drawn.TryGetValue(hero, out TeamPlace place))
            {
                return;
            }

            p.Mark("ui.home.team.menu");
            p.Hit(new Box(0f, 0f, p.Width, p.Height), () => s.Menu = -1);
            TeamHero info = HomeTeamCatalog.Heroes[hero];
            TeamSkin skin = HomeTeamCatalog.Skin(s.Saved, hero);
            TeamHeroPlayer? player = s.Player(hero, p.Now);
            bool busy = player?.Busy ?? true;
            int look = Math.Clamp(CardLook, 0, CardLooks.Length - 1), buttons = Math.Clamp(ButtonLook, 0, ButtonLooks.Length - 1);
            float k = r.W / HomeTeamLineup.PageWidth;
            float pad = p.U(look == 1 ? 34f : 20f), gap = p.U(12f), tail = p.U(26f);
            float buttonH = Math.Max(p.U(DesignTokens.Size.TouchMin), p.U(64f));
            float rowH = buttons == 2 ? buttonH * 2.3f : buttonH;
            float titleH = p.U(60f);
            bool waves = skin.WaveKey != null;
            float width = Math.Min(r.Safe.Width * (waves ? 0.94f : 0.86f), p.U((buttons == 2 ? 600f : 640f) * (waves ? 1.42f : 1f)));
            float height = (pad * 2f) + titleH + rowH + gap;
            float tailX = Math.Clamp(place.X, r.Safe.Left + (width * 0.2f), r.Safe.Right - (width * 0.2f));
            float left = Math.Clamp(place.X - (width / 2f), r.Safe.Left, r.Safe.Right - width);
            float bottom = Math.Max(HomeBubbles.Bar(r).Bottom + height + p.U(8f), place.Box.Top + (place.Height * 0.06f) - tail);
            var card = new Box(left, bottom - height, left + width, bottom);
            float pop = AlbumLook.TipPop(p.Now - s.MenuAt);
            p.PushTransform(0f, 0f, pop, tailX, card.Bottom + (tail / 2f));
            Rgba ink = CardBack(p, card, look, info, tailX, tail, k);
            p.Hit(card, () => { });
            float y = card.Top + pad;
            TextLook? title = look == 3 ? new TextLook(Rgba.White, info.Pale, info.Color.Darken(0.45f), 0.12f, 0.06f, 0.25f) : null;
            p.Text(PlaytestText.T(info.NameKey), card.CenterX, y + (titleH / 2f), T.Title, ink, card.Width - (pad * 2f), Fit(p, T.Title, 40f * k), title);
            y += titleH + gap;
            int count = waves ? 3 : 2;
            float half = (card.Width - (pad * 2f) - (gap * (count - 1))) / count;
            var special = new Box(card.Left + pad, y, card.Left + pad + half, y + rowH);
            var joy = new Box(special.Right + gap, y, special.Right + gap + half, y + rowH);
            var wave = new Box(joy.Right + gap, y, joy.Right + gap + half, y + rowH);
            Action? doSpecial = busy ? null : () => Act(app, hero, HeroVideoAction.Special);
            Action? doJoy = busy ? null : () => Act(app, hero, HeroVideoAction.Joy);
            Action? doWave = busy ? null : () => Act(app, hero, HeroVideoAction.Wave);
            string specialText = PlaytestText.T(skin.SpecialKey), joyText = PlaytestText.T("team.act.joy"), waveText = waves ? PlaytestText.T(skin.WaveKey!) : string.Empty;
            switch (buttons)
            {
                case 1:
                    Pill(p, special, specialText, doSpecial, SkinSlices.PillBlue, T.ButtonSecondary);
                    Pill(p, joy, joyText, doJoy, SkinSlices.PillGreen, T.ButtonSecondary);
                    break;
                case 2:
                    ActionTile(p, special, specialText, doSpecial, player?.Look, HeroVideoAction.Special, k);
                    ActionTile(p, joy, joyText, doJoy, player?.Look, HeroVideoAction.Joy, k);
                    break;
                case 3:
                    Kit.SecondaryButton(p, special, specialText, doSpecial, style: T.ButtonSecondary);
                    Kit.SecondaryButton(p, joy, joyText, doJoy, style: T.ButtonSecondary);
                    break;
                default:
                    Pill(p, special, specialText, doSpecial, SkinSlices.PillBlue, T.ButtonSecondary);
                    Pill(p, joy, joyText, doJoy, SkinSlices.PillBlue, T.ButtonSecondary);
                    break;
            }

            if (waves)
            {
                switch (buttons)
                {
                    case 2:
                        ActionTile(p, wave, waveText, doWave, player?.Look, HeroVideoAction.Wave, k);
                        break;
                    case 3:
                        Kit.SecondaryButton(p, wave, waveText, doWave, style: T.ButtonSecondary);
                        break;
                    default:
                        Pill(p, wave, waveText, doWave, SkinSlices.PillBlue, T.ButtonSecondary);
                        break;
                }
            }

            p.PopTransform();
        }

        /// <summary>The card's back in its look with its tail toward the hero; returns the name's colour.</summary>
        private static Rgba CardBack(IPainter p, Box card, int look, TeamHero info, float tailX, float tail, float k)
        {
            float r = Math.Min(card.Height * 0.3f, 42f * k);
            float[] Tail(float inset) => new[] { tailX - (tail * 0.8f) + inset, card.Bottom - (2f * k), tailX + (tail * 0.8f) - inset, card.Bottom - (2f * k), tailX, card.Bottom + tail - (inset * 1.6f) };
            switch (look)
            {
                case 1:
                    // The popups' cream card.
                    p.FillPolygon(Tail(0f), 3, C.ButtonOrange.Darken(0.15f));
                    p.FillPolygon(Tail(5f * k), 3, C.ButtonOrange);
                    Kit.PopupFrame(p, card);
                    return C.TeamInk;
                case 2:
                    // The mockup's own card: cream in a brown line.
                    p.FillRound(card.Offset(0f, 5f * k), r, C.TeamShadow);
                    p.FillPolygon(Tail(0f), 3, C.TeamTipLine);
                    p.FillRound(card, r, C.TeamTipLine);
                    p.FillRound(card.Inset(6f * k), r - (6f * k), C.TeamTipFace);
                    p.FillPolygon(Tail(7f * k), 3, C.TeamTipFace);
                    return C.TeamTipInk;
                case 3:
                    // The hero's colour: its pale face in a rim of its colour.
                    p.FillRound(card.Offset(0f, 5f * k), r, C.TeamShadow);
                    p.FillPolygon(Tail(0f), 3, info.Color.Darken(0.2f));
                    p.FillRound(card, r, info.Color.Darken(0.2f));
                    p.FillRoundGradient(card.Inset(5f * k), r - (5f * k), info.Color, info.Color.Darken(0.08f));
                    p.FillRoundGradient(card.Inset(11f * k), r - (11f * k), info.Pale.Mix(Rgba.White, 0.6f), info.Pale);
                    p.FillPolygon(Tail(9f * k), 3, info.Color);
                    return Rgba.White;
                case 4:
                    // The editor's dark glass, its name in white.
                    p.FillPolygon(Tail(0f), 3, C.TeamGlassDeep);
                    p.FillRound(card, r, C.TeamGlassDeep);
                    p.StrokeRound(card, r, 3f * k, Rgba.White.WithAlpha(0.45f));
                    return Rgba.White;
                default:
                    // The wooden card frame round a cream panel, its tail a parchment diamond.
                    p.PushRotate(45f, tailX, card.Bottom);
                    Box diamond = Box.FromCenter(tailX, card.Bottom, tail * 1.1f, tail * 1.1f);
                    p.FillRound(diamond, p.U(6f), C.ParchmentBottom);
                    p.StrokeRound(diamond, p.U(6f), p.U(DesignTokens.Garden.OutlineWidth) * .8f, C.ParchmentLine);
                    p.PopTransform();
                    Kit.CardFrame(p, card);
                    return C.TeamInk;
            }
        }

        /// <summary>
        /// An action as a picture tile (the card's buttons 3): a cream tile as the skin cards with the hero in its clip's middle
        /// frame, the action's name under it, pressed as the game's buttons.
        /// </summary>
        private static void ActionTile(IPainter p, Box box, string label, Action? action, HeroVideoLook? look, HeroVideoAction act, float k)
        {
            p.Mark("ui.team.card");
            bool enabled = action != null;
            float depth = Kit.Press(p, box, enabled);
            Kit.Squash(p, box, depth);
            if (!enabled)
            {
                p.PushAlpha(0.55f);
            }

            float r = 20f * k;
            p.FillRound(box.Offset(0f, 5f * k), r, C.TeamCardShade);
            p.FillRoundGradient(box, r, C.TeamCardTop, C.TeamCardBottom);
            p.StrokeRound(box, r, 4f * k, C.TeamCardLine);
            float caption = box.Height * 0.26f;
            var picture = new Box(box.Left + (8f * k), box.Top + (6f * k), box.Right - (8f * k), box.Bottom - caption);
            if (look != null)
            {
                IReadOnlyList<HeroVideoFrame> frames = look.Clip(act).Frames;
                HeroVideoFrame frame = frames[(int)(frames.Count * (act == HeroVideoAction.Joy ? 0.4f : 0.5f))];
                float scale = Math.Min(picture.Width / frame.Width, picture.Height / frame.Height);
                float w = frame.Width * scale, h = frame.Height * scale;
                p.Sprite(PainterBase.HeroMotionPrefix + frame.Name, Box.FromCenter(picture.CenterX, picture.CenterY, w, h));
            }

            p.Text(label, box.CenterX, box.Bottom - (caption * 0.52f), T.Count, C.TeamInk, box.Width - (12f * k), Fit(p, T.Count, 22f * k));
            if (!enabled)
            {
                p.PopAlpha();
            }

            p.PopTransform();
            if (enabled)
            {
                p.Hit(Kit.Touch(p, box), action!);
            }
        }

        private static void Act(DesignApp app, int hero, HeroVideoAction action)
        {
            HomeTeamSession s = app.Team;
            s.Player(hero, app.Now)?.Play(action, app.Now);
            s.Menu = -1;
        }

        // ---- The editor ----

        /// <summary>"My Glade": the editor over the whole screen (the system back cancels it).</summary>
        public static void Draw(IPainter p, DesignApp app, float since)
        {
            HomeTeamSession s = app.Team;
            HomeTeamEditor? editor = s.Editor;
            if (editor == null)
            {
                return;
            }

            p.Mark("ui.team.editor");
            var screen = new Box(0f, 0f, p.Width, p.Height);
            p.BlockInput(screen);
            p.Hit(screen, () => { });

            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            TeamEditorRegions g = HomeTeamLook.Regions(screen, safe);
            float k = g.K;
            float rise = Kit.Ease(Math.Min(1f, since / HomeTeamLook.GlideSeconds));
            DesignApp.DrawBackdrop(p, BackdropScene.Home, app.Meta.CurrentLevel, DesignApp.HasBackground(p)(OwnerPictures.HomeGarden) ? OwnerPictures.HomeGarden : null);

            HomeTeam team = editor.Team;
            IReadOnlyList<TeamPlace> places = Heroes(p, app, HomeTeamLook.Editor(team, g, p.Width, Aspect(team)), editor.Selected, editor.Swapping);
            foreach ((int hero, Box part) in Parts(p, places, new[] { g.Panel, new Box(0f, 0f, p.Width, g.HintY + (g.HintHeight / 2f)) }))
            {
                int chosen = hero;
                p.Hit(part, () => Choose(app, chosen));
            }

            p.PushAlpha(rise);
            Title(p, g);
            Badges(p, app, g, editor);
            Hint(p, g, editor.Swapping
                ? PlaytestText.F("team.hint.swap", PlaytestText.T(HomeTeamCatalog.Heroes[editor.Selected].NameKey))
                : PlaytestText.T(team.Active.Count < HomeTeamCatalog.Count ? "team.hint.plus" : "team.hint.tap"));
            p.PopAlpha();
            p.PushTransform(0f, (1f - rise) * (screen.Bottom - g.Panel.Top), 1f, 0f, 0f);
            Panel(p, app, g, editor);
            p.PopTransform();
            if (s.Toast != null && p.Now < s.ToastUntil)
            {
                p.Mark("ui.team.toast");
                float h = 64f * k;
                Box pill = Box.FromCenter(screen.CenterX, g.ToastY, Math.Min(screen.Width - (32f * k), p.MeasureText(s.Toast, T.Count, Fit(p, T.Count, 27f * k)) + (60f * k)), h);
                p.FillRound(pill, h / 2f, C.TeamToast);
                p.Text(s.Toast, pill.CenterX, pill.CenterY, T.Count, C.TeamPanelFaceTop, pill.Width - (24f * k), Fit(p, T.Count, 27f * k));
            }
        }

        private static void Choose(DesignApp app, int hero)
        {
            HomeTeamSession s = app.Team;
            HomeTeamEditor editor = s.Editor!;
            if (editor.Swapping && editor.Team.IsOn(hero))
            {
                // The hero to swap with: the two glide to each other's places.
                int selected = editor.Selected;
                s.Changing(app.Now);
                if (editor.SwapWith(hero))
                {
                    s.ShowToast(PlaytestText.F("team.swapped", PlaytestText.T(HomeTeamCatalog.Heroes[selected].NameKey), PlaytestText.T(HomeTeamCatalog.Heroes[hero].NameKey)), app.Now);
                }

                return;
            }

            bool comes = !editor.Team.IsOn(hero);
            if (comes)
            {
                s.Changing(app.Now);
            }

            editor.Choose(hero);
        }

        private static void Title(IPainter p, TeamEditorRegions g)
        {
            float px = 58f * g.K;
            var look = new TextLook(Rgba.FromHex("#FFFDF1"), C.TeamPanelFaceTop, C.TeamTitleLine, 0.16f, 0.1f, 0.3f);
            p.Text(PlaytestText.T("team.title"), g.Title.CenterX, g.Title.CenterY, T.Title, C.TeamPanelFaceTop, g.Title.Width * 0.9f, Fit(p, T.Title, px), look);
        }

        /// <summary>The row of badges in its blue glass: each hero's current skin in a round portrait, gold when selected, grey with a plus when off.</summary>
        private static void Badges(IPainter p, DesignApp app, TeamEditorRegions g, HomeTeamEditor editor)
        {
            float k = g.K;
            p.Mark("ui.team.badge");
            p.FillRound(g.Glass, g.Glass.Height / 2f, C.TeamGlass);
            p.StrokeRound(g.Glass, g.Glass.Height / 2f, 3f * k, Rgba.White.WithAlpha(0.4f));
            for (int i = 0; i < g.Badges.Count; i++)
            {
                int hero = i;
                TeamHero info = HomeTeamCatalog.Heroes[i];
                bool on = editor.Team.IsOn(i), selected = editor.Selected == i;
                Box badge = HomeTeamLook.Badge(g.Badges[i], selected);
                float rr = badge.Width / 2f;
                p.FillCircle(badge.CenterX, badge.CenterY + (6f * k), rr + (5f * k), C.TeamGlass);
                p.FillCircle(badge.CenterX, badge.CenterY, rr + (3f * k), selected ? C.TeamRimGold : C.TeamRimTan);
                p.StrokeCircle(badge.CenterX, badge.CenterY, rr + (3f * k), 5f * k, C.TeamRing);
                Box face = badge.Inset(3f * k);
                p.FillRoundGradient(face, face.Width / 2f, on ? info.Pale : C.TeamOffTop, on ? info.Color : C.TeamOffBottom);
                if (SkinArt(p, HomeTeamCatalog.Skin(editor.Team, i)) is (string wardrobe, int Width, int Height) size)
                {
                    Box clip = badge.Inset(6f * k);
                    float ww = (rr - (4f * k)) * 2f * info.BadgeZoom;
                    float hh = ww * size.Height / Math.Max(1, size.Width);
                    p.PushClipRound(clip, clip.Width / 2f);
                    if (!on)
                    {
                        p.PushAlpha(0.43f);
                    }

                    p.Sprite(wardrobe, new Box(badge.CenterX - (ww / 2f), badge.Top + (8f * k), badge.CenterX + (ww / 2f), badge.Top + (8f * k) + hh));
                    if (!on)
                    {
                        p.PopAlpha();
                    }

                    p.PopClip();
                }

                p.StrokeCircle(badge.CenterX, badge.CenterY, rr - (3f * k), 5f * k, selected ? Rgba.FromHex("#FFE863") : Rgba.FromHex("#F9EDCA"));
                if (!on && p.HasSprite(GameNavigationDesign.Plus))
                {
                    p.Sprite(GameNavigationDesign.Plus, Box.FromCenter(badge.CenterX + (rr * 0.71f), badge.CenterY + (rr * 0.68f), rr * 0.96f, rr * 0.96f));
                }

                if (selected)
                {
                    p.FillPolygon(new[] { badge.CenterX - (15f * k), badge.Bottom + (1f * k), badge.CenterX + (15f * k), badge.Bottom + (1f * k), badge.CenterX, badge.Bottom + (17f * k) }, 3, Rgba.FromHex("#FFF7C2"));
                    Star(p, badge.CenterX - (rr * 0.71f), badge.CenterY - (rr * 0.69f), 15f * k);
                }

                float apart = g.Badges.Count > 1 ? g.Badges[1].CenterX - g.Badges[0].CenterX : 150f * k;
                p.Hit(Box.FromCenter(g.Badges[i].CenterX, g.Badges[i].CenterY, Math.Min(138f * k, apart - (4f * k)), 150f * k), () => Choose(app, hero));
            }
        }

        private static void Hint(IPainter p, TeamEditorRegions g, string text)
        {
            float k = g.K;
            float size = Fit(p, T.Count, 27f * k);
            float w = Math.Min(p.Width - (32f * k), p.MeasureText(text, T.Count, size) + (60f * k));
            Box pill = Box.FromCenter(p.Width / 2f, g.HintY, w, g.HintHeight);
            p.FillRound(pill, pill.Height / 2f, C.TeamHint);
            p.Text(text, pill.CenterX, pill.CenterY, T.Count, Rgba.White, pill.Width - (20f * k), size);
        }

        /// <summary>The bottom panel: the selected hero's name and Remove, its skins as cards, Cancel and Done.</summary>
        private static void Panel(IPainter p, DesignApp app, TeamEditorRegions g, HomeTeamEditor editor)
        {
            float k = g.K;
            HomeTeamSession s = app.Team;
            Box panel = g.Panel;
            p.Mark("ui.team.panel");
            var rim = new Box(panel.Left - (5f * k), panel.Top - (6f * k), panel.Right + (5f * k), panel.Bottom + (60f * k));
            p.FillRound(rim, 61f * k, C.TeamPanelRim);
            var body = new Box(panel.Left - (2f * k), panel.Top, panel.Right + (2f * k), panel.Bottom + (60f * k));
            p.FillRoundGradient(body, 60f * k, C.TeamPanelTop, C.TeamPanelBottom);
            p.StrokeRound(body, 60f * k, 8f * k, Rgba.FromHex("#FFF7D6"));
            var face = new Box(panel.Left + (10f * k), panel.Top + (13f * k), panel.Right - (10f * k), panel.Bottom + (40f * k));
            p.FillRoundGradient(face, 49f * k, C.TeamPanelFaceTop, C.TeamPanelFaceBottom);
            p.StrokeRound(face, 49f * k, 3f * k, C.TeamPanelLine);
            p.BlockInput(rim);

            int hero = editor.Selected;
            TeamHero info = HomeTeamCatalog.Heroes[hero];
            p.TextLeft(PlaytestText.T(info.NameKey), g.Name.Left, g.Name.CenterY, T.Title, C.TeamInk, g.Name.Width, Fit(p, T.Title, 45f * k));
            if (editor.CanSwap)
            {
                // Swap (the owner's word of 2026-12-17: "a swap button, then a tap on the hero to swap with"): breathing while
                // it waits for the hero.
                Pill(p, g.Swap, PlaytestText.T("team.swap"), () => editor.ToggleSwap(), SkinSlices.PillBlue, T.ButtonSecondary, editor.Swapping);
            }

            if (editor.CanRemove)
            {
                Pill(p, g.Remove, "\u2212  " + PlaytestText.T("team.remove"), () => Remove(app), SkinSlices.PillRed, T.ButtonSecondary);
            }
            else
            {
                float size = Fit(p, T.Count, 24f * k);
                string keep = PlaytestText.T("team.keep_one");
                float w = p.MeasureText(keep, T.Count, size);
                p.TextLeft(keep, g.Remove.Right - Math.Min(w, 316f * k), g.Name.CenterY, T.Count, Rgba.FromHex("#95552C"), 316f * k, size);
            }

            IReadOnlyList<TeamSkin> skins = info.Skins;
            IReadOnlyList<Box> cards = HomeTeamLook.Cards(g.Cards, skins.Count, k);
            for (int i = 0; i < skins.Count; i++)
            {
                int skin = i;
                Card(p, g, cards[i], skins[i], editor.Team.SkinOf(hero) == i, () => editor.Pick(skin));
            }

            Pill(p, g.Cancel, PlaytestText.T("common.cancel"), () => app.CloseTeam(false), SkinSlices.PillBlue, T.Button);
            Kit.PrimaryButton(p, g.Done, PlaytestText.T("team.done"), () => app.CloseTeam(true), T.Button);
        }

        private static void Remove(DesignApp app)
        {
            HomeTeamSession s = app.Team;
            HomeTeamEditor editor = s.Editor!;
            if (!editor.CanRemove)
            {
                return;
            }

            s.Changing(app.Now);
            int hero = editor.Remove();
            if (hero >= 0)
            {
                s.ShowToast(PlaytestText.F("team.removed", PlaytestText.T(HomeTeamCatalog.Heroes[hero].NameKey)), app.Now);
            }
        }

        /// <summary>A skin card: the skin's Wardrobe picture standing over a soft shadow, its name under it; green with the check when worn.</summary>
        private static void Card(IPainter p, TeamEditorRegions g, Box card, TeamSkin skin, bool chosen, Action pick)
        {
            float k = g.K;
            p.Mark("ui.team.card");
            float r = 22f * k;
            p.FillRound(card.Offset(0f, 6f * k), r, C.TeamCardShade);
            p.FillRoundGradient(card, r, chosen ? C.TeamCardChosenTop : C.TeamCardTop, chosen ? C.TeamCardChosenBottom : C.TeamCardBottom);
            p.StrokeRound(card, r, 5f * k, chosen ? C.TeamCardChosenLine : C.TeamCardLine);
            Box inner = card.Inset(5f * k);
            p.FillRoundGradient(inner, r - (4f * k), chosen ? Rgba.FromHex("#F5FFCF") : Rgba.FromHex("#FFFEF6"), chosen ? Rgba.FromHex("#C6F777") : Rgba.FromHex("#FFE6B0"));
            p.StrokeRound(inner, r - (4f * k), 3f * k, chosen ? Rgba.FromHex("#EAFFAD") : Rgba.FromHex("#FFF9E1"));
            float floor = card.Bottom - (43f * k);
            Light(p, "ui.team.shadow", Box.FromCenter(card.CenterX, floor, card.Width * 0.86f, 24f * k), Rgba.FromHex("#8251385E"));
            if (SkinArt(p, skin) is (string wardrobe, int Width, int Height) size)
            {
                float mw = card.Width - (15f * k), mh = card.Height - (51f * k);
                float scale = Math.Min(mw / size.Width, mh / size.Height);
                float bw = size.Width * scale, bh = size.Height * scale;
                p.Sprite(wardrobe, new Box(card.CenterX - (bw / 2f), floor - bh, card.CenterX + (bw / 2f), floor));
            }

            if (chosen)
            {
                Kit.CheckBadge(p, card.Right - (13f * k), card.Top + (12f * k), 30f * k);
            }

            p.Text(PlaytestText.T(skin.NameKey), card.CenterX, card.Bottom - (20f * k), T.Count, chosen ? Rgba.FromHex("#395D0F") : Rgba.FromHex("#703919"), card.Width - (7f * k), Fit(p, T.Count, 23f * k));
            p.Hit(new Box(card.Left - (4f * k), card.Top - (7f * k), card.Right + (4f * k), card.Bottom + (8f * k)), pick);
        }

        // ---- The heroes ----

        /// <summary>
        /// The heroes at <paramref name="targets"/>, gliding there from where they were drawn after a change, far to near: each
        /// its contact shadow, the selected one (<paramref name="selected"/>; -1 on Home) its glow, ring and stars, then its take's
        /// frame of the moment (resting on its pose, breathing gently). Returns the places drawn, far to near; with
        /// <paramref name="tap"/> each hero's box taps it.
        /// </summary>
        private static IReadOnlyList<TeamPlace> Heroes(IPainter p, DesignApp app, IReadOnlyList<TeamPlace> targets, int selected, bool swapping = false)
        {
            HomeTeamSession s = app.Team;
            float now = p.Now;
            float t = HomeTeamLook.Glide(now - s.ChangedAt);
            var places = new List<TeamPlace>(targets.Count);
            foreach (TeamPlace target in targets)
            {
                places.Add(t < 1f && s.From.TryGetValue(target.Hero, out TeamPlace from) ? from.Toward(target, t) : target);
            }

            var drawn = new Dictionary<int, TeamPlace>();
            foreach (TeamPlace place in places)
            {
                drawn[place.Hero] = place;
            }

            s.Drawn.Clear();
            foreach (KeyValuePair<int, TeamPlace> pair in drawn)
            {
                s.Drawn[pair.Key] = pair.Value;
            }

            IReadOnlyList<TeamPlace> order = HomeTeamLook.FarToNear(places);
            foreach (TeamPlace place in order)
            {
                Hero(p, s, place, place.Hero == selected, swapping && place.Hero != selected, now);
            }

            return order;
        }

        private static void Hero(IPainter p, HomeTeamSession s, TeamPlace place, bool selected, bool target, float now)
        {
            TeamHeroPlayer? player = s.Player(place.Hero, now);
            if (player == null)
            {
                return;
            }

            HeroVideoLook look = player.Look;
            if (!s.Still)
            {
                player.Update(now);
            }

            HeroVideoPose pose = player.Pose(now);
            float x = place.X, y = place.Y, w = place.Width, h = place.Height;
            p.Mark("ui.team.shadow");
            Light(p, "ui.team.shadow", Box.FromCenter(x, y - (h * 0.005f), w * 1.1f, h * 0.138f), C.TeamShadow);
            Light(p, "ui.team.shadow", Box.FromCenter(x, y - (h * 0.005f), w * 0.74f, h * 0.064f), C.TeamShadowCore);
            float k = p.Width / HomeTeamLineup.PageWidth;
            if (target)
            {
                // A hero to swap with: its ring pulsing at its feet.
                p.Mark("ui.team.selected");
                p.PushAlpha(0.45f + (0.35f * (float)Math.Sin(now * Math.PI * 2 / 1.1)));
                p.Picture("ui.team.ring", Box.FromCenter(x, y - (3f * k), (w * 1.228f) + (10f * k), (46f + 10f) * k), (pw, ph) => UiRaster.TeamRing(pw, ph, 10f / 56f));
                p.PopAlpha();
            }

            if (selected)
            {
                p.Mark("ui.team.selected");
                Light(p, "ui.team.selected", Box.FromCenter(x, y - (h * 0.48f), w * 1.88f, h * 1.64f), C.TeamGlow);
                Light(p, "ui.team.selected", Box.FromCenter(x, y - (3f * k), w * 1.58f, 84f * k), C.TeamGlowFloor);
                p.Picture("ui.team.ring", Box.FromCenter(x, y - (3f * k), (w * 1.228f) + (10f * k), (46f + 10f) * k), (pw, ph) => UiRaster.TeamRing(pw, ph, 10f / 56f));
                Star(p, x - (w * 0.51f), y - (15f * k), 15f * k);
                Star(p, x + (w * 0.56f), y - (13f * k), 11f * k);
            }

            Take(p, s, place.Hero, player, pose, x, y, h, now);
            if (selected)
            {
                Star(p, x + (w * 0.55f), y - (h * 0.62f), 16f * k);
                Star(p, x - (w * 0.57f), y - (h * 0.34f), 12f * k);
            }
        }

        /// <summary>
        /// A take's frame of the moment standing at (<paramref name="x"/>, <paramref name="y"/>), <paramref name="h"/> tall in its
        /// pose: the frame due, or the last one drawn (under <paramref name="key"/>) while it decodes, asked for without holding the
        /// page; the frame a switch fades from under it; breathing gently at rest; the next frames asked for ahead while it plays.
        /// </summary>
        private static void Take(IPainter p, HomeTeamSession s, int key, TeamHeroPlayer player, HeroVideoPose pose, float x, float y, float h, float now)
        {
            HeroVideoLook look = player.Look;
            HeroVideoFrame frame = pose.Frame;
            HeroVideoFrame? shown = s.ShownFrame(key);
            if (shown.HasValue && !frame.Equals(shown.Value) && !IsPose(look, frame) && shown.Value.Name.StartsWith(look.Id + "-", StringComparison.Ordinal))
            {
                bool ready = true;
                Transient(p, () => ready = p.SpriteSize(PainterBase.HeroMotionPrefix + frame.Name) != null);
                if (!ready)
                {
                    frame = shown.Value;
                }
            }

            s.SetShown(key, frame);
            float scale = h / Math.Max(1, look.Height);
            float breath = player.Busy ? 1f : 1f + (0.012f * (float)Math.Sin((now + (key * 0.9f)) * Math.PI * 2 / 3.4));
            p.PushSquash(1f / breath, breath, x, y);
            if (pose.From is HeroVideoFrame fading && pose.FromAlpha > 0f)
            {
                // The new frame over the one it fades from.
                bool ready = true;
                Transient(p, () => ready = p.SpriteSize(PainterBase.HeroMotionPrefix + fading.Name) != null);
                if (ready)
                {
                    Frame(p, look, fading, x, y, scale);
                }

                p.PushAlpha(1f - pose.FromAlpha);
                Frame(p, look, frame, x, y, scale);
                p.PopAlpha();
            }
            else
            {
                Frame(p, look, frame, x, y, scale);
            }

            p.PopTransform();
            if (player.Playing is HeroVideoAction action)
            {
                HeroVideoClip clip = look.Clip(action);
                int at = Math.Min(clip.Frames.Count - 1, (int)Math.Floor((now - (player.EndsAt(now) - (clip.Frames.Count / (float)look.Fps))) * look.Fps));
                Transient(p, () =>
                {
                    // SpriteSize asks for the frame (HasSprite only says that it exists). The Home Pose, where the act ends, stays.
                    if (look.Pose is HeroVideoFrame rest)
                    {
                        p.SpriteSize(PainterBase.HeroMotionPrefix + rest.Name);
                    }

                    for (int ahead = 1; ahead <= FramesAhead && at + ahead < clip.Frames.Count; ahead++)
                    {
                        p.SpriteSize(PainterBase.HeroMotionPrefix + clip.Frames[at + ahead].Name);
                    }
                });
            }
        }

        /// <summary>
        /// The win screen's hero (the owner's rule of 2026-12-17, the doc's §9): one hero of the team on Home
        /// (<see cref="HomeTeamSession.WinHero"/>), in the skin set on Home, standing in <paramref name="picture"/> (the stock
        /// hero's box, its feet at <see cref="HomeStage.FeetShare"/>), playing its 03 Joy once from its Home Pose
        /// <paramref name="since"/> seconds after it came on, then resting on the pose, no wider than
        /// <paramref name="maxWidth"/> (0: as it comes), over its shadow unless the ground draws its own. False when its take is missing.
        /// </summary>
        public static bool WinHero(IPainter p, DesignApp app, Box picture, int level, float since, float maxWidth = 0f, bool shadow = true)
        {
            HomeTeamSession s = app.Team;
            int hero = s.WinHero(level);
            HeroVideoLook? look = WinTake(p, s, hero);
            if (look == null)
            {
                return false;
            }

            p.Mark("ui.win.team");
            float t = Math.Max(0f, since);
            var player = new TeamHeroPlayer(look, 0f, hero + 1, autoIdle: false);
            player.Play(HeroVideoAction.Joy, 0f);
            player.Update(t);
            HeroVideoPose pose = player.Pose(t);
            float feet = picture.Top + (picture.Height * HomeStage.FeetShare);
            float h = picture.Height * HomeStage.FeetShare * 0.8f * HomeTeamCatalog.Heroes[hero].Height;
            float w = h * (look.Pose is HeroVideoFrame f ? f.Width / (float)Math.Max(1, look.Height) : 0.7f);
            if (maxWidth > 0f && w > maxWidth)
            {
                h *= maxWidth / w;
                w = maxWidth;
            }

            s.WinPlace = new TeamPlace(hero, 0, picture.CenterX, feet, w, h);
            if (shadow)
            {
                Light(p, "ui.team.shadow", Box.FromCenter(picture.CenterX, feet, w * 1.1f, h * 0.138f), C.TeamShadow);
                Light(p, "ui.team.shadow", Box.FromCenter(picture.CenterX, feet, w * 0.74f, h * 0.064f), C.TeamShadowCore);
            }

            Take(p, s, WinKey + hero, player, pose, picture.CenterX, feet, h, t);
            return true;
        }

        /// <summary>
        /// The take the win shows: its large cut where there is one (<see cref="HomeTeamWinTakes"/>: the hero stands there about
        /// twice as tall as on Home), else the take of Home.
        /// </summary>
        private static HeroVideoLook? WinTake(IPainter p, HomeTeamSession s, int hero)
        {
            string take = HomeTeamCatalog.Skin(s.Saved, hero).Take;
            HeroVideoLook? large = HomeTeamWinTakes.Find(take);
            return large?.Pose is HeroVideoFrame pose && p.HasSprite(PainterBase.HeroMotionPrefix + pose.Name) ? large : HomeTeamTakes.Find(take);
        }

        /// <summary>Asks for the win hero's pose and first frames ahead, while the won board still clears.</summary>
        public static void WarmWin(IPainter p, DesignApp app, int level) => Transient(p, () =>
        {
            int hero = app.Team.WinHero(level);
            if (!Ready(p) || WinTake(p, app.Team, hero) is not HeroVideoLook look || look.Pose is not HeroVideoFrame pose)
            {
                return;
            }

            if (p.SpriteSize(PainterBase.HeroMotionPrefix + pose.Name) != null)
            {
                // The Joy starts from the Home Pose: it stands there while a first frame is still being decoded.
                app.Team.SetShown(WinKey + hero, pose);
            }

            IReadOnlyList<HeroVideoFrame> joy = look.Clip(HeroVideoAction.Joy).Frames;
            for (int i = 0; i < Math.Min(FramesAhead, joy.Count); i++)
            {
                p.SpriteSize(PainterBase.HeroMotionPrefix + joy[i].Name);
            }
        });

        /// <summary>How long the Joy of <paramref name="level"/>'s win hero plays, seconds (0 while its take is missing).</summary>
        public static float WinJoySeconds(DesignApp app, int level)
        {
            HeroVideoLook? look = HomeTeamTakes.Find(HomeTeamCatalog.Skin(app.Team.Saved, app.Team.WinHero(level)).Take);
            return look == null ? 0f : look.Clip(HeroVideoAction.Joy).Frames.Count / (float)look.Fps;
        }

        /// <summary>The win's hero once more where Home just drew it, over the win fading off Home (<see cref="WinLooks.Leave"/>).</summary>
        public static void Arriving(IPainter p, DesignApp app)
        {
            if (app.Team.WinPlace is TeamPlace win && app.Team.Drawn.TryGetValue(win.Hero, out TeamPlace place))
            {
                Hero(p, app.Team, place, false, false, p.Now);
            }
        }

        private static bool IsPose(HeroVideoLook look, HeroVideoFrame frame) => look.Pose is HeroVideoFrame pose && pose.Name == frame.Name;

        private static void Frame(IPainter p, HeroVideoLook look, HeroVideoFrame frame, float x, float y, float scale)
        {
            float left = x + ((frame.X - look.Center) * scale);
            float top = y + ((frame.Y - look.Feet) * scale);
            p.Sprite(PainterBase.HeroMotionPrefix + frame.Name, new Box(left, top, left + (frame.Width * scale), top + (frame.Height * scale)));
        }

        // ---- Small parts ----

        /// <summary>
        /// A skin's picture for its badge and card: its Wardrobe V3 picture (the front) when it has one, else its take's Home Pose
        /// (the Easter skins of 2026-12-17 came without a front picture); null while neither is in.
        /// </summary>
        private static (string Name, int Width, int Height)? SkinArt(IPainter p, TeamSkin skin)
        {
            if (skin.Wardrobe != null && p.SpriteSize(PainterBase.DecorPrefix + skin.Wardrobe) is (int w, int h))
            {
                p.Mark("ui.team.wardrobe");
                return (PainterBase.DecorPrefix + skin.Wardrobe, w, h);
            }

            if (HomeTeamTakes.Find(skin.Take)?.Pose is HeroVideoFrame pose && p.SpriteSize(PainterBase.HeroMotionPrefix + pose.Name) is (int pw, int ph))
            {
                p.Mark("ui.home.team");
                return (PainterBase.HeroMotionPrefix + pose.Name, pw, ph);
            }

            return null;
        }

        /// <summary>
        /// A button in Done's shape (the owner's word of 2026-12-17: "the same buttons as save, only other colours"): the owner's
        /// pill in its cream rim in <paramref name="slice"/>'s colour, pressed and sprung back as the game's buttons, its label in
        /// the green buttons' letters, faded when it takes no tap, breathing while <paramref name="breathe"/>.
        /// </summary>
        /// <param name="hit">Off: it looks ready but takes no tap yet, or no more.</param>
        internal static void Pill(IPainter p, Box box, string label, Action? action, SkinSlice slice, TypeStyle style, bool breathe = false, bool hit = true)
        {
            p.Mark("ui.team.button");
            bool enabled = action != null;
            float depth = Kit.Press(p, box, enabled);
            bool breathing = breathe && enabled && depth == 0f;
            if (breathing)
            {
                p.PushTransform(0f, 0f, 1f + (0.05f * (float)Math.Sin(p.Now * Math.PI * 2 / 0.9)), box.CenterX, box.CenterY);
            }

            Kit.Squash(p, box, depth);
            if (!enabled)
            {
                p.PushAlpha(0.55f);
            }

            Box face = Kit.Skin(p, slice, box);
            p.Mark("font.shop");
            p.Text(label, face.CenterX, face.CenterY, PrimaryActionDesign.Type(style), C.TextOnColor, face.Width - (face.Height * 0.3f), look: PrimaryActionDesign.Letters);
            if (!enabled)
            {
                p.PopAlpha();
            }

            p.PopTransform();
            if (breathing)
            {
                p.PopTransform();
            }

            if (enabled && hit)
            {
                p.Hit(Kit.Touch(p, box), action!);
            }
        }

        /// <summary>A soft oval light or shadow filling <paramref name="box"/> (<see cref="UiRaster.TeamLight"/>).</summary>
        private static void Light(IPainter p, string slot, Box box, Rgba color)
        {
            p.Mark(slot);
            p.Picture(slot + "/" + color.ToString(), box, (w, h) => UiRaster.TeamLight(w, h, color));
        }

        /// <summary>The mockup's four-pointed shine of half-size <paramref name="r"/>.</summary>
        private static void Star(IPainter p, float cx, float cy, float r)
        {
            const int n = 6;
            var points = new float[4 * n * 2];
            int i = 0;
            (float X, float Y)[] tips = { (0f, -1f), (0.79f, 0f), (0f, 1f), (-0.79f, 0f) };
            (float X, float Y)[] bends = { (0.1f, -0.1f), (0.1f, 0.1f), (-0.1f, 0.1f), (-0.1f, -0.1f) };
            for (int q = 0; q < 4; q++)
            {
                (float ax, float ay) = tips[q];
                (float bx, float by) = tips[(q + 1) % 4];
                (float mx, float my) = bends[q];
                for (int j = 0; j < n; j++)
                {
                    float u = j / (float)n;
                    float px = ((1 - u) * (1 - u) * ax) + (2 * (1 - u) * u * mx) + (u * u * bx);
                    float py = ((1 - u) * (1 - u) * ay) + (2 * (1 - u) * u * my) + (u * u * by);
                    points[i++] = cx + (px * r);
                    points[i++] = cy + (py * r);
                }
            }

            p.FillPolygon(points, 4 * n, C.TeamStar);
        }

        /// <summary>The size scale that draws <paramref name="style"/> at <paramref name="px"/> screen pixels.</summary>
        private static float Fit(IPainter p, TypeStyle style, float px) => px / Math.Max(1e-3f, style.Size * p.Scale);

        private static void Transient(IPainter p, Action draw)
        {
            if (p is ITransientPictures transient)
            {
                transient.Transient(draw);
            }
            else
            {
                draw();
            }
        }
    }
}
