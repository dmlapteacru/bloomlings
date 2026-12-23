using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The pause card of frame 11 and the Settings card (spec 002 FR-018, FR-007) in the reference look of spec 005
    /// (contracts/look.md §3.5, §4.3, §6.19): the popups' wooden frame with the title on a wooden sign and the close, the
    /// green Resume and the cream secondaries raised on their plates, and the Settings rows raised with their icons and the
    /// garden toggles.
    /// </summary>
    public static class MenuCards
    {
        /// <summary>
        /// The pause card: Resume (primary), Restart, Settings and Home (secondary, each with its glyph), and the close
        /// button. Leaving or restarting costs nothing (spec 001 FR-030).
        /// </summary>
        public static void Pause(IPainter p, DesignApp app, float since)
        {
            CardRegions r=Kit.Card(p,PopupDesign.PauseContent,PlaytestText.T("pause.title"),app.CardClose,Kit.Pop(since));
            Kit.PrimaryButton(p,PopupDesign.PauseResume(r.Body,p.Scale),PlaytestText.T("pause.resume"),app.CloseOverlay);
            Box tray=PopupDesign.PauseTray(r.Body,p.Scale);
            Box[] cells=ScreenLayout.Row(tray,3,0,float.MaxValue,false);
            string[] labels={PlaytestText.T("common.restart"),PlaytestText.T("pause.settings"),PlaytestText.T("pause.home")};
            string[] icons={"ui.restart","ui.settings","ui.home"};
            Action[] actions={()=>{app.CloseOverlay();app.Level?.Restart();app.Round?.Restart();},()=>app.OpenOverlay(Overlay.Settings),()=>{if(app.Round!=null)app.LeaveRound();else app.GoHome();}};
            // The owner's blue buttons (2026-12-16: "apply the new buttons"), each over its name; the cream tray with the old
            // glyphs stays the stand-in while a picture is missing.
            bool blue=true;foreach(string icon in icons)blue&=p.HasSprite(GameNavigationDesign.Control(icon)!);
            if(!blue)Kit.NavigationBar(p,tray,3);
            for(int i=0;i<cells.Length;i++)
            {
                Box cell=cells[i];
                p.Hit(cell,actions[i]);
                if(blue)
                {
                    Box icon=PopupDesign.ControlIcon(cell);Kit.RoundButton(p,icon.CenterX,icon.CenterY,icon.Width,icons[i],actions[i]);
                    Box name=PopupDesign.ControlLabel(cell);p.Text(labels[i],name.CenterX,name.CenterY,PopupDesign.Label,C.InkBrown,name.Width,look:TextLook.Plain(C.InkBrown));
                    continue;
                }
                Box old=PopupDesign.CellIcon(cell);
                if(i==2) Kit.OwnerPicture(p,PainterBase.IconPrefix+"nav-home",old);else Kit.RaisedGlyph(p,icons[i],old,C.InkBrown);
                Box label=PopupDesign.CellLabel(cell);p.Text(labels[i],label.CenterX,label.CenterY,PopupDesign.Label,C.InkBrown,label.Width,look:TextLook.Plain(C.InkBrown));
            }
            Kit.EndCard(p);
        }

        /// <summary>The Settings card's content above Home's bubbles: the card's rows and buttons without its bottom margin.</summary>
        private const float SettingsTopUnits = PopupDesign.SettingsContent - SettingsBottomUnits;

        /// <summary>The bubbles' section: the gap over it, its heading, a row a bubble (as tall as Sound's) and the card's bottom margin.</summary>
        private const float BubblesGapUnits = 30f, BubblesHeadingUnits = 96f, BubbleRowUnits = 126f, BubbleRowGapUnits = 12f, SettingsBottomUnits = 30f;

        /// <summary>The Settings card's content height in units: its rows, its buttons and a row for each of Home's bubbles (<see cref="BubbleChoices"/>).</summary>
        public static float SettingsUnits(DesignApp app) => SettingsUnits(BubbleChoices(app).Count);

        private static float SettingsUnits(int bubbles) => SettingsTopUnits + SettingsBottomUnits
            + (bubbles == 0 ? 0f : BubblesGapUnits + BubblesHeadingUnits + (bubbles * BubbleRowUnits) + ((bubbles - 1) * BubbleRowGapUnits));

        /// <summary>
        /// Home's bubbles as Settings lists them (the owner's word of 2026-12-19): every bubble Home would show now, switched off
        /// or not, the left column from the top, then the right one.
        /// </summary>
        public static IReadOnlyList<HomeScreen.Bubble> BubbleChoices(DesignApp app)
        {
            IReadOnlyList<HomeScreen.Bubble> all = HomeScreen.AllBubbles(app, HomeScreen.Look(app));
            var list = new List<HomeScreen.Bubble>();
            foreach (bool right in new[] { false, true })
            {
                var column = new List<HomeScreen.Bubble>();
                foreach (HomeScreen.Bubble b in all)
                {
                    if (b.Right == right) column.Add(b);
                }

                column.Sort((a, b) => a.Row.CompareTo(b.Row));
                list.AddRange(column);
            }

            return list;
        }

        /// <summary>The row of the bubble <paramref name="index"/> of <see cref="BubbleChoices"/> in a Settings card's body scrolled by <paramref name="scroll"/> pixels.</summary>
        public static Box BubbleRow(Box body, float unit, int index, float scroll = 0f)
        {
            float top = body.Top - scroll + (unit * (SettingsTopUnits + BubblesGapUnits + BubblesHeadingUnits + (index * (BubbleRowUnits + BubbleRowGapUnits))));
            return new Box(body.Left, top, body.Right, top + (unit * BubbleRowUnits));
        }

        /// <summary>
        /// Settings: sound and haptics, each a cream row with a garden toggle (the symbols mode of spec 006 FR-047 went on
        /// 2026-12-19, the owner); the
        /// playtest's dev row under them wherever the card opens (not the product; it lay at Home's bottom before the bottom
        /// menu, spec 005 FR-030; the owner, 2026-10-04: "put the dev level up in Settings"). Under the buttons Home's bubbles,
        /// each its own row with its picture, its name and a switch (the owner's word of 2026-12-19: "a list with a switch, not
        /// in small letters; Settings may scroll"): the card grows to the screen and its body scrolls.
        /// </summary>
        public static void Settings(IPainter p, DesignApp app, float since)
        {
            IReadOnlyList<HomeScreen.Bubble> bubbles = BubbleChoices(app);
            float units = SettingsUnits(bubbles.Count);
            CardRegions card = Kit.Card(p, units, PlaytestText.T("settings.title"), app.CardClose, Kit.Pop(since), T.Title);
            Box view = card.Body;
            float max = Math.Max(0f, p.U(units) - view.Height);
            float scroll = app.SettingsScroll = Math.Max(0f, Math.Min(max, app.SettingsScroll));
            // The content scrolls up under the title: its body moved by the scroll, clipped to the card's body.
            var r = new CardRegions(card.Card, card.Title, card.Close, view.Offset(0f, -scroll));
            p.PushClip(new Box(card.Card.Left, view.Top, card.Card.Right, view.Bottom));
            var save = app.Meta.Save.Settings;
            (string Key, bool On, Action Toggle)[] items =
            {
                ("settings.sound", app.Sound.Enabled, () =>
                {
                    app.Sound.Enabled = !app.Sound.Enabled;
                    save.Sfx = app.Sound.Enabled;
                    app.Meta.Persist();
                }),
                ("settings.haptics", save.Haptics, () =>
                {
                    save.Haptics = !save.Haptics;
                    app.Meta.Persist();
                }),
            };
            Box[] lines = ScreenLayout.Column(new Box(r.Body.Left, r.Body.Top + p.U(12f), r.Body.Right, r.Body.Bottom), PopupDesign.SettingsRows, p.U(126f), p.U(12f));
            // What lies wholly out of the body is not drawn (nor its texts, nor its targets).
            bool InView(Box b) => b.Bottom > view.Top && b.Top < view.Bottom;
            for (int i = 0; i < items.Length; i++)
            {
                (string key, bool on, Action toggle) = items[i];
                Box line = lines[i];
                if (!InView(line)) continue;
                if(i>0)p.Line(line.Left+line.Width*.04f,line.Top-p.U(6),line.Right-line.Width*.04f,line.Top-p.U(6),p.U(2),C.ParchmentEdge.WithAlpha(.35f));
                DrawSettingsIcon(p, CardLook.SettingsIconOf(key), CardLook.SettingsIconBox(line, p.U(1f)));
                string value = PlaytestText.T(on ? "common.on" : "common.off");
                float left = CardLook.SettingsLabelLeft(line, p.U(1f));
                p.TextLeft(PlaytestText.T(key + "_label"), left, line.CenterY, PopupDesign.Label, C.InkBrown, CardLook.SettingsLabelRight(line, p.U(1f)) - left, CardLook.SettingsLabelScale, TextLook.Plain(C.InkBrown));
                Kit.Toggle(p, CardLook.SettingsToggleBox(line, p.U(1f)), on, toggle);
            }

            float top = lines[lines.Length - 1].Bottom + p.U(20f);
            Box dev = new Box(r.Body.Left, top, r.Body.Right, top + p.U(DesignTokens.Size.TouchMin));
            if (InView(dev)) DevRow(p, app, dev);
            float petalTop=top+p.U(DesignTokens.Size.TouchMin+12);
            Box petals = new Box(r.Body.Left,petalTop,r.Body.Right,petalTop+p.U(DesignTokens.Size.TouchMin));
            if (InView(petals)) PetalRow(p,app,petals);
            Box account=ScreenLayout.CardButton(r.Body,petalTop+p.U(DesignTokens.Size.TouchMin+24),false,p.Scale);
            if (InView(account)) Kit.SecondaryButton(p,account,PlaytestText.T("account.panel.title"),()=>app.OpenOverlay(Overlay.Account),style:PopupDesign.Label);
            Box policy=ScreenLayout.CardButton(r.Body,account.Bottom+p.U(18),false,p.Scale);
            if (InView(policy))
            {
                // The privacy policy and, beside it, the playtest's round statistics (the owner's word of 2026-12-18; opened over a
                // level without leaving it, so the attempt goes on) and the APK's performance meter (the lag of 2026-12-19: the
                // frames, the drawing time, the waits for pictures; green while it shows).
                float gap=p.U(16),room=policy.Width-2f*gap,wide=room*.4f,narrow=room*.3f;
                Kit.SecondaryButton(p,new Box(policy.Left,policy.Top,policy.Left+wide,policy.Bottom),PlaytestText.T("settings.privacy_policy"),()=>app.OpenOverlay(Overlay.PrivacyPolicy),style:PopupDesign.Label);
                Kit.SecondaryButton(p,new Box(policy.Left+wide+gap,policy.Top,policy.Left+wide+gap+narrow,policy.Bottom),PlaytestText.T("dev.stats"),()=>{app.StatsPage=0;app.OpenOverlay(Overlay.RoundStats);},style:PopupDesign.Label);
                Box meter=new Box(policy.Right-narrow,policy.Top,policy.Right,policy.Bottom);
                if(app.PerfMeter)Kit.PrimaryButton(p,meter,PlaytestText.T("dev.fps"),()=>app.PerfMeter=false);
                else Kit.SecondaryButton(p,meter,PlaytestText.T("dev.fps"),()=>app.PerfMeter=true,style:PopupDesign.Label);
            }

            BubbleSwitches(p, app, r.Body, view, bubbles);
            p.PopClip();
            if (max > 0f)
            {
                // The body's scroll bar in the margin at its right: the track and the part in view.
                p.Mark("ui.scrollbar");
                float lane = p.U(10f);
                var track = new Box(view.Right + p.U(9f), view.Top + p.U(10f), view.Right + p.U(9f) + lane, view.Bottom - p.U(10f));
                float thumb = Math.Max(track.Height * 0.12f, track.Height * view.Height / (view.Height + max));
                float at = track.Top + ((track.Height - thumb) * (scroll / max));
                p.FillRound(track, lane / 2f, ShopBodyDesign.ScrollTrack);
                p.FillRound(new Box(track.Left, at, track.Right, at + thumb), lane / 2f, ShopBodyDesign.ScrollThumb);
            }

            // What scrolled out of the body takes no tap (the title's band and under the body; targets doing nothing, so they
            // cover what lies under them), the close stays on top.
            p.Hit(new Box(-p.Width, -p.Height, 2f * p.Width, view.Top), () => { });
            p.Hit(new Box(-p.Width, view.Bottom, 2f * p.Width, 2f * p.Height), () => { });
            float shift = card.Close.Width * 0.3f;
            p.Hit(Kit.Touch(p, Box.FromCenter(card.Close.CenterX + shift, card.Close.CenterY - shift, card.Close.Width, card.Close.Width)), app.CardClose);
            p.VerticalScroll(view, dy => app.SettingsScroll = Math.Max(0f, Math.Min(max, app.SettingsScroll - dy)));
            Kit.EndCard(p);
        }

        /// <summary>
        /// Home's bubbles under the Settings card's buttons (the owner's word of 2026-12-19): the heading, then each bubble a
        /// row as big as Sound's, its picture on the bubbles' disc, its name and its switch (on: Home shows it); a tap anywhere
        /// on the row switches it.
        /// </summary>
        private static void BubbleSwitches(IPainter p, DesignApp app, Box body, Box view, IReadOnlyList<HomeScreen.Bubble> bubbles)
        {
            if (bubbles.Count == 0)
            {
                return;
            }

            float unit = p.U(1f);
            float top = body.Top + p.U(SettingsTopUnits + BubblesGapUnits);
            var heading = new Box(body.Left, top, body.Right, top + p.U(BubblesHeadingUnits));
            if (heading.Bottom >= view.Top && heading.Top <= view.Bottom)
            {
                p.Line(heading.Left + (heading.Width * 0.04f), heading.Top, heading.Right - (heading.Width * 0.04f), heading.Top, p.U(2), C.ParchmentEdge.WithAlpha(0.35f));
                p.Text(PlaytestText.T("settings.bubbles"), heading.CenterX, heading.CenterY + p.U(6f), PopupDesign.Label, C.InkBrown, heading.Width * 0.9f, look: TextLook.Plain(C.InkBrown));
            }

            for (int i = 0; i < bubbles.Count; i++)
            {
                Box line = BubbleRow(body, unit, i);
                if (line.Bottom < view.Top || line.Top > view.Bottom)
                {
                    continue;
                }

                HomeScreen.Bubble b = bubbles[i];
                string key = b.Key;
                bool on = app.BubbleSwitches.IsOn(key);
                Action toggle = () => app.BubbleSwitches.Toggle(key);
                if (i > 0) p.Line(line.Left + (line.Width * 0.04f), line.Top - p.U(6), line.Right - (line.Width * 0.04f), line.Top - p.U(6), p.U(2), C.ParchmentEdge.WithAlpha(0.35f));
                // The whole row takes the tap, grown round the switch's touch so the two nest.
                Box switchBox = CardLook.SettingsToggleBox(line, unit), touch = Kit.Touch(p, switchBox);
                p.Hit(new Box(Math.Min(line.Left, touch.Left), Math.Min(line.Top, touch.Top), Math.Max(line.Right, touch.Right), Math.Max(line.Bottom, touch.Bottom)), toggle);
                BubbleIcon(p, b, Box.FromCenter(line.Left + (74f * unit), line.CenterY, line.Height * 0.86f, line.Height * 0.86f));
                float left = CardLook.SettingsLabelLeft(line, unit);
                p.TextLeft(b.Label, left, line.CenterY, PopupDesign.Label, on ? C.InkBrown : C.InkBrownSoft, CardLook.SettingsLabelRight(line, unit) - left, CardLook.SettingsLabelScale, TextLook.Plain(on ? C.InkBrown : C.InkBrownSoft));
                Kit.Toggle(p, switchBox, on, toggle);
            }
        }

        /// <summary>A bubble's picture in its Settings row: the bubbles' blue disc with the bubble's picture (or its drawn stand-in) standing in it.</summary>
        private static void BubbleIcon(IPainter p, HomeScreen.Bubble b, Box box)
        {
            p.Mark("ui.settings.bubble");
            string disc = PainterBase.DecorPrefix + "bubble-disc";
            if (p.HasSprite(disc))
            {
                p.Sprite(disc, box.Inset(box.Width * 0.1f));
            }

            // The pictures of Home's bubbles are already up in their one sheet (BubbleIdles); a picture without parts is its own.
            BubbleRig? rig = p.HasSprite(BubbleIdles.Sheet) ? BubbleIdle.Rig(b.Picture) : null;
            string picture = PainterBase.DecorPrefix + b.Picture;
            if (rig == null && b.Alternate != null && !p.HasSprite(picture))
            {
                picture = PainterBase.DecorPrefix + b.Alternate;
            }

            (float Width, float Height)? size = rig != null ? (rig.Width, rig.Height)
                : b.Picture != null && p.HasSprite(picture) && p.SpriteSize(picture) is (int Width, int Height) own ? (own.Width, own.Height) : null;
            if (size is { } shape)
            {
                float aspect = shape.Width / Math.Max(1f, shape.Height), w = box.Width, h = w / Math.Max(0.1f, aspect);
                if (h > box.Height)
                {
                    h = box.Height;
                    w = h * aspect;
                }

                Box at = Box.FromCenter(box.CenterX, box.CenterY, w, h);
                if (rig != null)
                {
                    BubbleIdles.Draw(p, b.Picture!, at, 0f);
                }
                else
                {
                    p.Sprite(picture, at);
                }
            }
            else
            {
                b.Prop?.Invoke(p, box.Inset(box.Width * 0.12f));
            }
        }

        /// <summary>A Settings row's icon (the owner's mockup of 2026-10-08): the owner's picture, its drawn stand-in, or the raised glyph.</summary>
        private static void DrawSettingsIcon(IPainter p, SettingsIcon icon, Box box)
        {
            p.Mark("ui.settings.icon");
            if(icon.Picture!=null && PopupDesign.SettingsIcon(icon.Picture)){p.Sprite(icon.Picture,box);return;}
            if (icon.Glyph != null)
            {
                Kit.RaisedGlyph(p, icon.Glyph, box.Inset(box.Width * 0.06f), C.MedalGold);
            }
            else if (icon.Picture == null || !Kit.OwnerPicture(p, PainterBase.IconPrefix + icon.Picture, box))
            {
                p.Shape(icon.StandIn, box, C.InkBrown);
            }
        }

        /// <summary>
        /// The playtest's own controls (not the product), in the Settings card: step back, skip one or ten levels, jump to
        /// any level (spec 006 FR-063: past the last round level too, for the meta of later levels), start a new profile,
        /// after "dev L<i>n</i>" (the current level, so a skip shows at once). Used from a level's pause, a
        /// control also returns Home, where the new level waits. Each pill is half the row tall; the whole cell takes the tap.
        /// </summary>
        public static void PrivacyPolicy(IPainter p,DesignApp app,float since)
        {
            CardRegions r=Kit.Card(p,180,PlaytestText.T("settings.privacy_policy"),app.CardClose,Kit.Pop(since),sign:SignDecor.None);
            var lines=EndCards.Lines(p,PlaytestText.T("settings.privacy_mock"),T.Body,r.Body.Width,2);
            float line=p.U(60),y=r.Body.CenterY-(lines.Count-1)*line/2;
            foreach(string text in lines){p.Text(text,r.Body.CenterX,y,T.Body,C.InkBrown,r.Body.Width);y+=line;}Kit.EndCard(p);
        }
        private static void PetalRow(IPainter p, DesignApp app, Box row)
        {
            string[] labels={"−100","+100","+1000","Reset"};
            int[] deltas={-100,100,1000,0};
            string caption=PlaytestText.T("settings.petals_label")+" "+NumberText.Group(app.Meta.Economy.Petals);
            float label=row.Width*.30f;
            p.TextLeft(caption,row.Left,row.CenterY,T.Caption,C.InkBrownSoft,label);
            Box[] cells=ScreenLayout.Row(new Box(row.Left+label,row.Top,row.Right,row.Bottom),4,row.Height*.1f,float.MaxValue,square:false);
            for(int i=0;i<cells.Length;i++)
            {
                Box pill=Box.FromCenter(cells[i].CenterX,cells[i].CenterY,cells[i].Width,cells[i].Height*.78f);
                Kit.RaisedRow(p,pill,pill.Height/2f);
                p.Text(labels[i],pill.CenterX,pill.CenterY-pill.Height*.03f,T.ButtonSecondary,C.InkBrown,pill.Width*.86f,.8f,TextLook.Plain(C.InkBrown));
                int delta=deltas[i];
                p.Hit(cells[i],()=>app.Meta.Economy.AdjustPetalsForTesting(delta==0?-app.Meta.Economy.Petals:delta));
            }
        }
        private static void DevRow(IPainter p, DesignApp app, Box row)
        {
            string[] labels = { "−1", "+1", "+10", PlaytestText.T("round.jump.dev"), "Reset", PlaytestText.T("dev.bubbles") };
            Action[] actions =
            {
                () => app.Meta.StepBack(),
                () => app.Meta.SkipTo(app.Meta.Progression.HighestCompletedLevel + 1),
                () => app.Meta.SkipTo(app.Meta.Progression.HighestCompletedLevel + 10),
                app.AskJumpToLevel,
                app.ResetProfile,
                () => { app.BubbleTuner = true; BubbleTuner.Folded = false; app.GoHome(); },
            };
            string caption = "Level " + app.Meta.CurrentLevel.ToString(System.Globalization.CultureInfo.InvariantCulture);
            float label = p.MeasureText(caption, T.Caption) + (row.Height * 0.2f);
            p.TextLeft(caption, row.Left, row.CenterY, T.Caption, C.InkBrownSoft);
            Box[] cells = ScreenLayout.Row(new Box(row.Left + label, row.Top, row.Right, row.Bottom), labels.Length, row.Height * 0.1f, float.MaxValue, square: false);
            for (int i = 0; i < cells.Length; i++)
            {
                // Raised cream pills, as the popups' rows (spec 005 FR-045).
                Box pill = Box.FromCenter(cells[i].CenterX, cells[i].CenterY, cells[i].Width, cells[i].Height * 0.78f);
                Kit.RaisedRow(p, pill, pill.Height / 2f);
                p.Text(labels[i], pill.CenterX, pill.CenterY - (pill.Height * 0.03f), T.ButtonSecondary, C.InkBrown, pill.Width * 0.86f, 0.8f, TextLook.Plain(C.InkBrown));
                Action action = actions[i];
                p.Hit(cells[i], () =>
                {
                    action();
                    if (app.Screen == Screen.Level || app.Screen == Screen.RoundLevel)
                    {
                        app.GoHome();
                    }
                });
            }
        }
    }
}
