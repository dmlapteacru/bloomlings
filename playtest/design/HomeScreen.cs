using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Variants;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Design
{
    /// <summary>How Home and the splash stand their heroes (<see cref="HomeScreen.StageOf"/>).</summary>
    public enum HomeStageKind
    {
        /// <summary>Over the owner's garden picture without its layers: no heroes.</summary>
        None,

        /// <summary>The owner's layered Home with the animated heroes (<see cref="HomeScreen.LayeredStage"/>).</summary>
        Layered,

        /// <summary>The drawn stand-in with the still heroes (<see cref="HomeScreen.Stage"/>).</summary>
        Diorama,
    }

    /// <summary>
    /// The splash of frame 1 (spec 002 FR-016; the owner's word of 2026-12-23, contracts/look.md §6.28): one of the four
    /// loading screens with the logo over its hero and a bar of what is made under "Loading"; once it is full the first
    /// screen comes up under it and it fades out (<see cref="DesignApp"/>). It never waits for a tap.
    /// </summary>
    public static class SplashScreen
    {
        public static void Draw(IPainter p, DesignApp app)
        {
            HeroLoadingPainter.Draw(p, app, 1f, HeroLoading.SplashProgress(app.Now, app.SplashLoaded));
        }
    }

    /// <summary>
    /// Home of frames 2 and 3 (spec 002 FR-017, spec 001 FR-058) in the reference layout (spec 005 FR-024,
    /// contracts/look.md §6.4, <see cref="ScreenLayout.ReferenceHome"/>):
    /// <list type="bullet">
    /// <item><description>Always shown: the header row (the owner's request of 2026-10-04): Settings at the top left,
    /// the large Petals pill in the middle with the Play button's leaves and flower on its top-left and bottom-right
    /// corners, and the profile avatar at the top right (a tap says "Profile coming soon" until the profile page
    /// comes); the wooden logo across the top, the diorama (the owner's layered Home with the four animated heroes
    /// around the lotus fountain, spec 005 FR-028, <see cref="LayeredStage"/>; or the drawn stand-in's four still
    /// heroes around the lotus fountain on the stone, always in their stock look), the level on a wooden plaque and the big Play button in its
    /// wooden rim. A tap on an animated hero makes it react (<see cref="HomeMotion.Tap"/>).</description></item>
    /// <item><description>The promo scenes under the logo (spec 005 FR-032, <see cref="Promo"/>): No Ads at the left from
    /// level 1 while Remove Ads is not owned (a tap opens the Remove Ads card), the Daily Reward at the right from its
    /// unlock (a tap opens its card), each idling and in turn playing its attention sequence while it calls.</description></item>
    /// <item><description>Shown once unlocked: the Daily Challenge as a cream round button at the right, under the Daily
    /// Reward's scene; "N levels to reward" with the gift as a parchment pill under Play.</description></item>
    /// <item><description>The bottom menu (spec 005 FR-030, <see cref="Kit.BottomNav"/>): the wooden bar with its five
    /// places always shown (Shop, Wardrobe, Home, Leaderboard, Collection, each a page; a locked one with a padlock badge,
    /// its page saying from which level it is available), Home in the raised medallion; it replaced Home's Store, Wardrobe
    /// and Collection side buttons and the rank pill (<see cref="DesignApp.Navigate"/>).</description></item>
    /// </list>
    /// Play always continues Level N, and there is no level map. The playtest's skip and reset controls, not part of the
    /// product, moved from Home's bottom into the Settings card opened from Home (<see cref="MenuCards.Settings"/>) when the
    /// bottom menu took that band, so Home stands as the Unity client's.
    /// </summary>
    public static class HomeScreen
    {
        /// <summary>
        /// The height the playtest's dev row keeps out of Home's layout (<see cref="ScreenLayout.ReferenceHome"/>'s
        /// <c>bottomReserve</c>): none. Since the bottom menu (FR-030) took the band under the teaser, the row lives in the
        /// Settings card opened from Home (<see cref="MenuCards.Settings"/>), so the plaque, Play and the teaser stand where
        /// the Unity client has them.
        /// </summary>
        public static float DevReserve(IPainter p) => 0f;

        public static void Draw(IPainter p, DesignApp app)
        {
            if (app.IsOpen(Overlay.HomeTeam))
            {
                // "My Glade" covers the whole screen with its own garden (the mockup: everything leaves Home).
                app.HomeMoving = false;
                return;
            }

            PlaytestMeta meta = app.Meta;
            int level = meta.CurrentLevel;
            (int Level, Client.App.Progression.MilestoneCadence Cadence, int WinsToGo)? next = meta.Milestones.Next(meta.Progression.HighestCompletedLevel);
            HomeLook look = Look(app);
            ReferenceHomeRegions r = ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, DevReserve(p));
            // The owner's mockup of 2026-12-14 brings its own garden; the terrace stays for the other looks.
            bool garden = Mock(p) && DesignApp.HasBackground(p)(OwnerPictures.HomeGarden);
            DesignApp.DrawBackdrop(p, BackdropScene.Home, level, garden ? OwnerPictures.HomeGarden : null);

            // The diorama (no logo since the owner's tuning of 2026-10-05, spec 005 FR-036; the splash keeps its wordmark).
            // Over the owner's layered Home: the fountain and the four animated heroes around the lotus (a tap makes one
            // react; the buttons drawn after keep their taps), and the drifting petals when Settings switched them on.
            // Else the drawn stand-in's four still heroes around the lotus fountain (none over the owner's garden picture
            // alone) and a few drawn petals drifting through the garden. The heroes always show their stock look (the 3D
            // Wardrobe was removed by the owner on 2026-12-09).
            bool heroes;
            app.HomeMoving = false;
            // A bubble drawn from the sheet never asks for its own picture, so the phone does not keep it.
            s_hasDecor = name => (BubbleIdle.Rig(name) != null && p.HasSprite(BubbleIdles.Sheet)) || p.HasSprite(PainterBase.DecorPrefix + name);
            if (Mock(p) && HomeTeamScreen.Ready(p))
            {
                // Home's team (the owner's mockup and skin takes of 2026-12-17): the heroes the player set, each resting on its
                // Home Pose and playing its idle now and then; a tap opens its card (the menu's Wardrobe opens the editor, and the
                // Looks bubble once switched on in Settings).
                HomeTeamScreen.Home(p, r, app, MockUiBoxes(p, r, app));
                app.HomeMoving = true;
                heroes = true;
            }
            else if (Mock(p))
            {
                // The owner's Home mockup of 2026-12-14: the four heroes together in one picture, breathing gently.
                MockHeroes(p, r, app);
                app.HomeMoving = true;
                heroes = true;
            }
            else if (StageOf(p, BackdropScene.Home) == HomeStageKind.Layered)
            {
                app.HomeMoving = LayeredStage(p, app);
                HeroTaps(p, r, look, app);
                heroes = true;
            }
            else
            {
                heroes = Stage(p, r, BackdropScene.Home);
            }

            if (heroes)
            {
                p.Mark("char.hero.home");
            }

            // The header row (the owner's request of 2026-10-04): Settings at the left; the large Petals pill in the middle
            // with its flowered corners, its "+" to the Store once unlocked; the profile avatar at the right. Since the owner's
            // Home mockup of 2026-12-14 the avatar at the left, the Coins on a dark pill and Settings at the right; since the
            // owner's word of 2026-12-20 Settings a little smaller and the avatar a little bigger (MockSettings, MockAvatar).
            bool mock = Mock(p);
            Box settingsBox = mock ? MockSettings(r) : r.Settings, avatarBox = mock ? MockAvatar(r) : r.Avatar;
            Kit.RoundButton(p, settingsBox.CenterX, settingsBox.CenterY, settingsBox.Width, "ui.settings", () => app.OpenOverlay(Overlay.Settings));
            if (mock)
            {
                Box coin = CoinPill(p, r, app.ShownPetals, look.Store ? app.OpenStore : (Action?)null);
                Kit.SparkleBurst(p, coin.CenterX, coin.CenterY, coin.Height, app.SinceRewardBurst);

                // The lives (the owner's word of 2026-12-20): a pill like the coins' beside it, at its left.
                LivesUi.Pill(p, app, LivesPillBox(r));
            }
            else
            {
                PetalsPillParts petals = Kit.PetalsPill(p, r.Petals, app.ShownPetals, look.Store ? app.OpenStore : (Action?)null, align: 0.5f);
                Kit.SparkleBurst(p, petals.Lotus.CenterX, petals.Lotus.CenterY, petals.Pill.Height, app.SinceRewardBurst);
            }

            ProfileLook profile = meta.Wardrobe.Profile;
            AvatarItem avatar = meta.Profile.Avatar;
            Kit.Avatar(p,avatarBox,avatar,profile.Frame,null,null,sceneFrame:true);
            if(profile.Badge!=null)ProfileGamePainter.Badge(p,AvatarLook.Badge(avatarBox),profile.Badge);
            if (app.Memory.News)
            {
                // Something new waits on the profile's plaques: an achievement, an event's picture (the owner's word of 2026-12-24).
                Kit.AlertBadge(p, MemoryLaneLook.AvatarAlert(avatarBox, r.Safe.Width));
            }

            p.Hit(GameNavigationDesign.ProfileBounds(avatarBox),app.OpenProfile);

            if (mock && next.HasValue)
            {
                ProgressBar(p, r, meta, next.Value.Level, next.Value.WinsToGo, app.DrawingAhead ? -1f : HomeRewards.BarDelay(app, HomeFillDelay));
                // A tap on the bar opens its rewards (the owner's mockup "Bloom Rewards" of 2026-12-19).
                p.Hit(Kit.Touch(p, HomeBubbles.Bar(r)), app.OpenBloomRewards);
            }

            // The bubbles under the header (the owner's mockup of 2026-12-11, HomeBubbles): the events, No Ads, the Daily
            // Challenge and the Daily Reward, each its picture over a wooden plank, in two columns. They idle all the time,
            // so Home keeps redrawing under a card too.
            if (Bubbles(p, r, look, app))
            {
                app.HomeMoving = true;
            }

            // The level on its wooden plaque, Play, the milestone teaser. Since the owner's Home mockup of 2026-12-14 one
            // button, "Level N" on the flowered green pill, and no plaque.
            bool available = app.CanStartLevel;
            // After a win the won level shows until the hand-out turns it with a burst (HomeRewards, the owner's 2026-12-18).
            int shownLevel = HomeRewards.ShownLevel(app, level);
            TypeStyle play = T.ButtonLarge with { Size = Math.Max(T.ButtonLarge.Size, r.Play.Height * ReferenceHomeRegions.PlayLabelShare / p.Scale) };
            if (mock)
            {
                p.Mark("ui.skin.pill");
                TypeStyle levelStyle = play with { Size = play.Size * 0.82f };
                Box mockPlay = MockPlay(r);
                float pop = HomeRewards.PlayScale(app);
                p.PushTransform(0f, 0f, pop, mockPlay.CenterX, mockPlay.CenterY);
                Kit.PrimaryButton(p, mockPlay, PlaytestText.F("common.level", NumberText.Group(shownLevel)), available ? app.StartLevel : (Action?)null, levelStyle, decorate: true, playArrow: false,
                    breathe: app.Overlays.Count == 0, hero: true, heroArt: PainterBase.DecorPrefix + SkinSlices.PlayFlowers.Picture, letters: PrimaryActionDesign.MockPlayLetters);
                p.PopTransform();
                HomeRewards.PlayBurst(p, app, mockPlay);
            }
            else
            {
                Kit.WoodSign(p, r.Plaque, PlaytestText.F("common.level", NumberText.Group(shownLevel)), T.LevelHome, signAsset: NavigationSkin.LevelSign(app.ToneOf(shownLevel)));
                Kit.PrimaryButton(p, r.Play, PlaytestText.T("common.play"), available ? app.StartLevel : (Action?)null, play, decorate: true, playArrow: false, breathe: app.Overlays.Count == 0,hero:true);
            }
            if (look.Teaser && next.HasValue)
            {
                string teaser = next.Value.WinsToGo == 1 ? PlaytestText.T("home.level_to_reward") : PlaytestText.F("home.levels_to_reward", next.Value.WinsToGo);
                Teaser(p, r.Teaser, teaser,PrimaryActionDesign.FilledLeaves(meta.Milestones.Table,next.Value.Level,next.Value.WinsToGo));
            }

            // The bottom menu, Home in its medallion, the locked places with their padlocks (FR-030).
            Kit.BottomNav(p, Nav(p, NavPlace.Home), look, app.Navigate);

            // A win's rewards flying from Play into the bar and the mini-games' bubbles (the owner's word of 2026-12-18).
            if (mock && app.Overlays.Count == 0)
            {
                HomeRewards.Draw(p, app, MockPlay(r), HomeBubbles.BarEnd(HomeBubbles.Bar(r), false), r.Safe, key => BubbleBox(r, app, key));
            }

            // The Remove Ads card shows its own toasts over the scrim (MetaCards.RemoveAds).
            string? toast = app.HomeToastText;
            if (toast != null && !app.IsOpen(Overlay.RemoveAds))
            {
                Kit.Toast(p, new Box(r.Safe.Left, r.Diorama.Top, r.Safe.Right, r.Plaque.Top), toast);
            }

            if (app.HeroMenu is Family menu && app.Overlays.Count == 0)
            {
                HeroMenu(p, r, app, menu);
            }

            // Home's team: the tapped hero's card over everything.
            if (mock && HomeTeamScreen.Ready(p))
            {
                HomeTeamScreen.HeroCard(p, r, app);
            }

            // The playtest's bubble constructor (the owner, 2026-12-13), over everything but the cards.
            if (app.BubbleTuner && app.Overlays.Count == 0)
            {
                BubbleTuner.Draw(p, r, app);
            }
        }

        /// <summary>
        /// Whether Home shows a promo scene (spec 005 FR-032): No Ads from level 1 while Remove Ads is not owned (never
        /// bought in the playtest); the Daily Reward from its unlock (L7,
        /// <see cref="Client.Meta.DailyReward.DailyRewardService.IsUnlocked"/>), idling once today's reward is claimed.
        /// </summary>
        public static bool ShowsPromo(DesignApp app, PromoScene scene) =>
            scene == PromoScene.NoAds ? !app.Meta.Save.Purchases.RemoveAds : app.Meta.DailyReward.IsUnlocked;

        /// <summary>A floating button's round badge (<c>ui.promo.badge</c>, <see cref="UiRaster.PromoBadge"/>).</summary>
        private static void BadgeDisc(IPainter p, Box disc)
        {
            p.Mark("ui.promo.badge");
            p.Picture("ui.promo.badge", disc, (w, h) => UiRaster.PromoBadge(Math.Min(w, h), C.PromoBadge, HomePromo.BadgeRingShare));
        }

        /// <summary>
        /// A promo scene in <paramref name="box"/> (<see cref="HomePromo.SceneBox"/>) at <paramref name="seconds"/> since Home
        /// opened (spec 005 FR-032, <see cref="HomePromo.Layers"/>): the owner's layers back to front, each its whole canvas
        /// in its box, scaled and turned about its pivot, at its alpha, with the label on the stand's plaque right after the
        /// stand. While the scene's pictures are missing, the label on a wooden sign in the box instead. Also the Remove Ads
        /// card's scene (<paramref name="calling"/> false: idling). On Home (<paramref name="shadowW"/>, the safe width W)
        /// every picture's soft shadow lies under all of them (<see cref="HomePromo.ShadowOf"/>). Returns whether it moves
        /// (the pictures are drawn).
        /// </summary>
        public static bool Promo(IPainter p, PromoScene scene, Box box, float seconds, bool calling, float shadowW = 0f)
        {
            p.Mark(HomePromo.Slot(scene));
            string label = PlaytestText.T(HomePromo.LabelKey(scene));
            if (!HasPromoPictures(p, scene))
            {
                Kit.WoodSign(p, Box.FromCenter(box.CenterX, box.CenterY, box.Width * 0.9f, box.Height * 0.42f), label, T.LevelPill);
                return false;
            }

            IReadOnlyList<PromoLayer> layers = HomePromo.Layers(scene, box, seconds, calling);
            if (shadowW > 0f)
            {
                foreach (PromoLayer layer in layers)
                {
                    if (HomePromo.CastsShadow(layer.Picture)) PromoShadow(p, layer, shadowW);
                }
            }

            for (int i = 0; i < layers.Count; i++)
            {
                PromoLayer layer = layers[i];
                if (layer.Alpha > 0f)
                {
                    p.PushAlpha(layer.Alpha);
                    p.PushRotate(layer.Rotation, layer.X, layer.Y);
                    p.PushSquash(layer.ScaleX, layer.ScaleY, layer.X, layer.Y);
                    p.Sprite(PainterBase.DecorPrefix + layer.Picture, layer.Box);
                    p.PopTransform();
                    p.PopTransform();
                    p.PopAlpha();
                }

                if (i == 0)
                {
                    // The label on the stand's wooden plaque, in the wooden sign's embossed brown letters.
                    Box plaque = HomePromo.Plaque(box, scene);
                    float scale = plaque.Height * HomePromo.LabelShare / p.U(HomePromo.LabelStyle.Size);
                    p.Text(label, plaque.CenterX, plaque.CenterY, HomePromo.LabelStyle, C.InkBrown, plaque.Width * 0.92f, scale, GardenLook.SignLetters(C.InkBrown));
                }
            }

            return true;
        }

        /// <summary>
        /// A promo picture's soft shadow (spec 005 FR-036): its silhouette blurred (<see cref="HomePromo.Shadow"/>), posed as
        /// the picture and dropped a little.
        /// </summary>
        private static void PromoShadow(IPainter p, PromoLayer layer, float w)
        {
            string name = PainterBase.DecorPrefix + layer.Picture;
            (byte[] Alpha, int Width, int Height)? mask = layer.Alpha > 0f ? p.SpriteAlpha(name) : null;
            if (mask == null)
            {
                return;
            }

            (PromoLayer shadow, float pad, float blur) = HomePromo.ShadowOf(layer, w);
            (byte[] alpha, int mw, int mh) = mask.Value;
            p.PushAlpha(shadow.Alpha);
            p.PushRotate(shadow.Rotation, shadow.X, shadow.Y);
            p.PushSquash(shadow.ScaleX, shadow.ScaleY, shadow.X, shadow.Y);
            p.Picture(HomePromo.ShadowKey(layer.Picture), shadow.Box, (pw, ph) => HomePromo.Shadow(alpha, mw, mh, pw, ph, shadow.Width, shadow.Height, pad, blur));
            p.PopTransform();
            p.PopTransform();
            p.PopAlpha();
        }

        private static bool HasPromoPictures(IPainter p, PromoScene scene)
        {
            string slot = HomePromo.Slot(scene);
            foreach (string picture in HomePromo.Pictures)
            {
                if (OwnerPictures.SlotOf(picture) == slot && !p.HasSprite(PainterBase.DecorPrefix + picture))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// The Bloomlings wordmark of Home and the splash: the owner's logo picture when it is embedded (spec 005
        /// pictures.md C1), sized by width (<see cref="ReferenceHomeRegions.LogoPicture"/>) so its letters span 0.8 W as
        /// the reference's; else the wooden letters with leaves and flowers in the logo box (<see cref="Kit.WoodLogo"/>).
        /// </summary>
        public static void Wordmark(IPainter p, ReferenceHomeRegions r)
        {
            string name = PlaytestText.T("home.logo");
            Visuals.Logo(p, LogoBox(p, r), () => Kit.WoodLogo(p, r.Logo, name));
        }

        /// <summary>Where the wordmark goes: the owner's logo picture's box when it is embedded, else the logo box.</summary>
        public static Box LogoBox(IPainter p, ReferenceHomeRegions r)
        {
            string logo = PainterBase.BrandPrefix + OwnerPictures.Logo;
            (int Width, int Height)? size = p.HasSprite(logo) ? p.SpriteSize(logo) : null;
            return size.HasValue && size.Value.Width > 0 && size.Value.Height > 0 ? r.LogoPicture(size.Value.Width, size.Value.Height) : r.Logo;
        }

        /// <summary>
        /// Home's look now: what is unlocked (spec 001 FR-058). The Collection also counts as open from its level
        /// (<see cref="BottomNav.CollectionLevel"/>) while it is still empty: a player reaches it with level 1's picture, but
        /// the dev row's skips collect none, and its page would otherwise say "Available from level 2" at any level.
        /// </summary>
        public static HomeLook Look(DesignApp app)
        {
            PlaytestMeta meta = app.Meta;
            bool hasNext = meta.Milestones.Next(meta.Progression.HighestCompletedLevel).HasValue;
            // The Daily Challenge stays off with round content (spec 006 FR-063) until it has round levels of its own.
            HomeLook look = HomeLook.From(meta.Progression.IsUnlocked, meta.Collection.Count, hasNext, dailyChallengeAvailable: app.DailyChallengeAvailable, freeBoosterOffer: false);
            // The Scene Album (spec 007): open from L27; its "!" while a reveal or a reward is new. The Wardrobe's "!" until
            // "My Glade" was opened once from it (the owner's word of 2026-12-20).
            return look with
            {
                Collection = look.Collection || meta.CurrentLevel >= BottomNav.CollectionLevel,
                AlbumNews = meta.Album.HasNews,
                WardrobeNews = app.TeamReady && !app.Team.TipSeen,
            };
        }

        /// <summary>The bottom menu's regions with its five places (<see cref="BottomNav.Order"/>) and <paramref name="active"/> in the medallion.</summary>
        public static BottomNavRegions Nav(IPainter p, NavPlace active) =>
            ScreenLayout.BottomNav(p.Width, p.Height, p.Insets, BottomNav.Order, active);

        /// <summary>
        /// How Home and the splash of <paramref name="scene"/> stand their heroes (<see cref="HomeStage.ShowsHeroes"/>):
        /// over the owner's layered Home when the scene shows the owner's Home garden (pictures.md B1; the splash takes it
        /// until its own, B6, exists) and the fountain's back, the lotus and the fountain's front are embedded
        /// (<see cref="HomeLayers.IsLayered"/>; the shadow and the petals are drawn when present); on the drawn stand-in without an
        /// owner picture; else none.
        /// </summary>
        public static HomeStageKind StageOf(IPainter p, BackdropScene scene)
        {
            string name = OwnerPictures.Resolve(scene, string.Empty, DesignApp.HasBackground(p));
            (int Width, int Height)? size = p.HasSprite(PainterBase.BackgroundPrefix + name) ? p.SpriteSize(PainterBase.BackgroundPrefix + name) : null;
            bool owner = size.HasValue && size.Value.Width > 0 && size.Value.Height > 0;
            bool layered = owner && HomeLayers.IsLayered(name, picture => p.HasSprite(PainterBase.BackgroundPrefix + picture));

            return !HomeStage.ShowsHeroes(owner, layered) ? HomeStageKind.None : layered ? HomeStageKind.Layered : HomeStageKind.Diorama;
        }

        /// <summary>
        /// The owner's layered Home over the backdrop's terrace (spec 005 FR-028, <see cref="HomeLayers"/>; no fountain since
        /// 2026-10-31): the heroes far to near, each on its soft shadow, at their depth on the terrace. Each hero shows its pose of <see cref="DesignApp.HomeMotion"/> (<see cref="Visuals.MotionHero"/>), or its
        /// still picture while its frames are missing, in the stock look; the heroes and their shadows
        /// fade in with <paramref name="heroAlpha"/> and the heroes rise by <paramref name="heroRise"/> (the splash).
        /// Returns whether a hero moves.
        /// </summary>
        public static bool LayeredStage(IPainter p, DesignApp app, float heroAlpha = 1f, float heroRise = 0f)
        {
            Box picture = HomeLayers.Stage(new Box(0f, 0f, p.Width, p.Height));
            HomeMotion motion = app.HomeMotion;
            bool moving = false;
            foreach (Family family in HomeLayers.DrawOrder)
            {
                p.PushAlpha(heroAlpha);
                LayerShadow(p, picture, family);
                p.PushTransform(0f, heroRise, 1f, 0f, 0f);
                Box cell = HomeLayers.HeroCell(picture, family);
                HeroVideoPlayer? video = motion.Video(family);
                if (video != null && HasVideo(p, video.Look))
                {
                    VideoHero(p, cell, video.Look, video.Pose(app.Now));
                    moving = true;
                }
                else if (Visuals.HasMotion(p, family))
                {
                    Visuals.MotionHero(p, cell, family, motion.Player(family).Pose(app.Now), towardLotus: true);
                    moving = true;
                }
                else
                {
                    Visuals.Hero(p, cell, family);
                }

                p.PopTransform();
                p.PopAlpha();
            }

            return moving;
        }

        /// <summary>Whether the build carries a video look's frames (the pilot's, <see cref="HeroVideo"/>).</summary>
        private static bool HasVideo(IPainter p, HeroVideoLook look) =>
            p.HasSprite(PainterBase.HeroMotionPrefix + look.Clip(HeroVideoAction.Idle).Frames[0].Name);

        /// <summary>A video hero's pose in its cell: the frame, and the frame it fades from just after a switch.</summary>
        private static void VideoHero(IPainter p, Box cell, HeroVideoLook look, HeroVideoPose pose)
        {
            p.Mark(HeroMotion.Slot(look.Family));
            p.Sprite(PainterBase.HeroMotionPrefix + pose.Frame.Name, HeroVideo.PictureBox(cell, look, pose.Frame));
            if (pose.From.HasValue)
            {
                p.PushAlpha(pose.FromAlpha);
                p.Sprite(PainterBase.HeroMotionPrefix + pose.From.Value.Name, HeroVideo.PictureBox(cell, look, pose.From.Value));
                p.PopAlpha();
            }
        }

        /// <summary>
        /// The video hero's choice bubble (the pilot of 2026-12-09: the owner's look on Home, no purchase): the guides'
        /// parchment bubble over the hero's head, its tail toward the head, one green button per action of the look; a
        /// choice plays it, a tap anywhere outside closes the bubble.
        /// </summary>
        private static void HeroMenu(IPainter p, ReferenceHomeRegions r, DesignApp app, Family family)
        {
            HeroVideoPlayer? video = app.HomeMotion.Video(family);
            if (video == null || !HasVideo(p, video.Look))
            {
                return;
            }

            p.Mark("ui.home.hero.menu");
            p.Hit(new Box(0f, 0f, p.Width, p.Height), app.CloseHeroMenu);
            Box picture = HomeLayers.Stage(new Box(0f, 0f, p.Width, p.Height));
            Box figure = HeroVideo.FigureBox(HomeLayers.HeroCell(picture, family), video.Look);
            IReadOnlyList<HeroVideoAction> actions = video.Look.Actions;
            float pad = p.U(14f), gap = p.U(10f), tail = p.U(22f);
            float buttonH = Math.Max(p.U(DesignTokens.Size.TouchMin), p.U(52f));
            float width = Math.Min(r.Safe.Width * 0.84f, p.U(360f));
            float height = (pad * 2f) + (actions.Count * buttonH) + ((actions.Count - 1) * gap);
            float tailX = Math.Clamp(figure.CenterX, r.Safe.Left + (width * 0.2f), r.Safe.Right - (width * 0.2f));
            float left = Math.Clamp(figure.CenterX - (width / 2f), r.Safe.Left, r.Safe.Right - width);
            float bottom = Math.Max(r.Safe.Top + height, figure.Top + (figure.Height * 0.08f) - tail);
            var bubble = new Box(left, bottom - height, left + width, bottom);
            float pop = AlbumLook.TipPop(app.HeroMenuSince);
            p.PushTransform(0f, 0f, pop, tailX, bubble.Bottom + (tail / 2f));
            p.PushRotate(45f, tailX, bubble.Bottom);
            Box diamond = Box.FromCenter(tailX, bubble.Bottom, tail * 1.1f, tail * 1.1f);
            p.FillRound(diamond, p.U(6f), C.ParchmentBottom);
            p.StrokeRound(diamond, p.U(6f), p.U(DesignTokens.Garden.OutlineWidth) * .8f, C.ParchmentLine);
            p.PopTransform();
            Kit.CardFrame(p, bubble);
            p.Hit(bubble, () => { });
            for (int i = 0; i < actions.Count; i++)
            {
                HeroVideoAction action = actions[i];
                float top = bubble.Top + pad + (i * (buttonH + gap));
                var button = new Box(bubble.Left + pad, top, bubble.Right - pad, top + buttonH);
                Kit.PrimaryButton(p, button, PlaytestText.T(ActionKey(action)), () => app.PlayHeroAction(family, action));
            }

            p.PopTransform();
        }

        /// <summary>The label of a video look's action (Strings_en.csv).</summary>
        public static string ActionKey(HeroVideoAction action) => action switch
        {
            HeroVideoAction.Jump => "home.hero.jump",
            HeroVideoAction.Heart => "home.hero.heart",
            _ => "home.hero.idle",
        };

        /// <summary>The soft shadow under a hero's feet (<see cref="HomeLayers.ShadowBox"/>), when the picture is embedded.</summary>
        private static void LayerShadow(IPainter p, Box picture, Family family)
        {
            string name = PainterBase.BackgroundPrefix + HomeLayers.Shadow.Name;
            if (!p.HasSprite(name))
            {
                return;
            }

            p.Mark(HomeLayers.SlotOf(HomeLayers.Shadow));
            p.PushAlpha(HomeLayers.ShadowAlpha);
            p.Sprite(name, HomeLayers.ShadowBox(picture, family));
            p.PopAlpha();
        }

        /// <summary>
        /// The touch targets of the animated heroes (each its seam pose's picture box, inside the safe area): a tap makes the
        /// hero react at once (<see cref="HomeMotion.Tap"/>). They are cut clear of every button, pill and plaque of Home
        /// (<see cref="UiBoxes"/>) and of the heroes in front of them, so a hero never takes a tap from them; a part smaller
        /// than the touch minimum takes none.
        /// </summary>
        private static void HeroTaps(IPainter p, ReferenceHomeRegions r, HomeLook look, DesignApp app)
        {
            Box picture = HomeLayers.Stage(new Box(0f, 0f, p.Width, p.Height));
            List<Box> taken = UiBoxes(p, r, look, app);
            float min = p.U(DesignTokens.Size.TouchMin);
            for (int i = HomeLayers.DrawOrder.Count - 1; i >= 0; i--)
            {
                Family family = HomeLayers.DrawOrder[i];
                HeroVideoPlayer? video = app.HomeMotion.Video(family);
                if (video != null && HasVideo(p, video.Look))
                {
                    Box figure = HeroVideo.FigureBox(HomeLayers.HeroCell(picture, family), video.Look);
                    Box tap = Clear(new Box(Math.Max(figure.Left, r.Safe.Left), Math.Max(figure.Top, r.Safe.Top), Math.Min(figure.Right, r.Safe.Right), Math.Min(figure.Bottom, r.Safe.Bottom)), taken);
                    if (tap.Width >= min && tap.Height >= min)
                    {
                        taken.Add(tap);
                        p.Hit(tap, () => app.ToggleHeroMenu(family));
                    }

                    continue;
                }

                if (!Visuals.HasMotion(p, family))
                {
                    continue;
                }

                Box seam = HeroMotion.PictureBox(HomeLayers.HeroCell(picture, family), StockHeroArt.Home(family));
                Box target = Clear(new Box(Math.Max(seam.Left, r.Safe.Left), Math.Max(seam.Top, r.Safe.Top), Math.Min(seam.Right, r.Safe.Right), Math.Min(seam.Bottom, r.Safe.Bottom)), taken);
                if (target.Width < min || target.Height < min)
                {
                    continue;
                }

                taken.Add(target);
                p.Hit(target, () => app.HomeMotion.Tap(family, app.Now));
            }
        }

        /// <summary>
        /// The touch boxes of Home's buttons, pills, plaque and promo scenes, and the bottom menu from its top down (what the
        /// heroes' taps keep clear of).
        /// </summary>
        private static List<Box> UiBoxes(IPainter p, ReferenceHomeRegions r, HomeLook look, DesignApp app)
        {
            var boxes = new List<Box>
            {
                Kit.Touch(p, r.Settings),
                Kit.Touch(p, r.Petals),
                Kit.Touch(p, r.Avatar),
                Kit.Touch(p, r.Plaque),
                Kit.Touch(p, r.Play),
                new Box(r.Safe.Left, r.NavTop, r.Safe.Right, r.Safe.Bottom),
            };
            IReadOnlyList<Bubble> bubbles = Bubbles(app, look);
            int rows = Rows(bubbles);
            foreach (Bubble b in bubbles)
            {
                boxes.Add(Kit.Touch(p, HomeBubbles.Bubble(r, b.Right, b.Row, rows)));
            }

            return boxes;
        }

        /// <summary>
        /// The largest part of <paramref name="box"/> clear of every obstacle: for each one it overlaps, the larger of the
        /// parts left of, right of, above and below it; one at least <paramref name="min"/> wide and tall before one that is not.
        /// </summary>
        internal static Box Clear(Box box, IReadOnlyList<Box> obstacles, float min = 0f)
        {
            bool Fits(Box part) => part.Width >= min && part.Height >= min;
            foreach (Box o in obstacles)
            {
                if (!box.Overlaps(o))
                {
                    continue;
                }

                Box[] parts =
                {
                    new Box(box.Left, box.Top, Math.Min(box.Right, o.Left), box.Bottom),
                    new Box(Math.Max(box.Left, o.Right), box.Top, box.Right, box.Bottom),
                    new Box(box.Left, box.Top, box.Right, Math.Min(box.Bottom, o.Top)),
                    new Box(box.Left, Math.Max(box.Top, o.Bottom), box.Right, box.Bottom),
                };
                Box best = parts[0];
                foreach (Box part in parts)
                {
                    if (Fits(part) == Fits(best) ? part.Width * part.Height > best.Width * best.Height : Fits(part))
                    {
                        best = part;
                    }
                }

                box = best;
            }

            return box;
        }

        /// <summary>
        /// The drawn stand-in's heroes on Home and the splash (spec 005 FR-024, §4.5, §6.4), in their stock look, when <see cref="StageOf"/> is <see cref="HomeStageKind.Diorama"/> (no owner
        /// picture): the drawn stage (<see cref="HomeStage.ReferenceDiorama"/>) in the diorama box, the stone ring, Bloom,
        /// Drop and Sprig behind the lotus fountain, Twig in front. Over the owner's layered Home the heroes stand by
        /// <see cref="LayeredStage"/> instead, and over the owner's garden picture alone there are none. Returns whether
        /// heroes were drawn.
        /// </summary>
        public static bool Stage(IPainter p, ReferenceHomeRegions r, BackdropScene scene)
        {
            if (StageOf(p, scene) != HomeStageKind.Diorama)
            {
                return false;
            }

            HomeDiorama diorama = HomeStage.ReferenceDiorama(r.Diorama);
            Kit.StonePedestal(p, diorama.Pedestal);
            for (int i = 0; i < diorama.Heroes.Count; i++)
            {
                // The fountain stands between the back row (Bloom, Drop, Sprig) and Twig in front.
                if (i == 3)
                {
                    Kit.LotusFountain(p, diorama.Fountain);
                }

                (Family family, Box box) = diorama.Heroes[i];
                Visuals.Hero(p, box, family);
            }

            return true;
        }

        /// <summary>
        /// One bubble of Home (<see cref="HomeBubbles"/>): its key (<c>event:&lt;id&gt;</c>, <c>noads</c>, <c>challenge</c>,
        /// <c>daily</c>), its label, its prop picture in the Decor folder (null for none yet), its asset slot, what a tap does,
        /// whether it calls for attention, and its column and row.
        /// </summary>
        public sealed record Bubble(string Key, string Label, string? Picture, string Slot, Action Open, bool Calling, bool Right, int Row, string? Timer = null, string? Alternate = null, Action<IPainter, Box>? Prop = null);

        /// <summary>
        /// Home's bubbles in their columns (the owner's mockup of 2026-12-11): the events split between the columns, the
        /// first half at the left, then No Ads at the left's bottom (while Remove Ads is not owned) and the Daily Challenge
        /// (once unlocked) and the Daily Reward (from its unlock) at the right's. An event shows its own picture
        /// <c>Decor/bubble-&lt;id&gt;.png</c> once the owner's file is in. Only the bubbles switched on in Settings
        /// (<see cref="HomeBubbleSwitches"/>, the owner's word of 2026-12-19), each column closing up over a switched-off one;
        /// the Looks bubble only once switched on there (the menu's Wardrobe opens "My Glade", the owner's word of 2026-12-20).
        /// </summary>
        public static IReadOnlyList<Bubble> Bubbles(DesignApp app, HomeLook look)
        {
            IReadOnlyList<Bubble> all = AllBubbles(app, look);
            var shown = new List<Bubble>();
            int left = 0, right = 0;
            foreach (Bubble b in all)
            {
                if (!app.BubbleSwitches.IsOn(b.Key))
                {
                    continue;
                }

                // The Looks bubble keeps its place at the right column's bottom (it is the list's last).
                int row = b.Key == "looks" ? Math.Max(right, left - 1) : b.Right ? right++ : left++;
                shown.Add(b with { Row = row });
            }

            return shown;
        }

        /// <summary>
        /// Every bubble Home would show now, switched off in Settings or not (Settings lists them, <see cref="Bubbles(DesignApp, HomeLook)"/>
        /// leaves out the ones switched off).
        /// </summary>
        public static IReadOnlyList<Bubble> AllBubbles(DesignApp app, HomeLook look)
        {
            var list = new List<Bubble>();
            bool looksRow = false;
            bool mock = HomeBubbles.Style == HomeBubbles.BubbleStyle.Mock;

            // The owner, 2026-12-14: "remove the bubbles without a picture or animation" — an event's bubble shows once its
            // own picture is in.
            var events = new List<EventPack>();
            foreach (EventPack pack in app.Events)
            {
                if (s_hasDecor == null || s_hasDecor("bubble-" + pack.Id))
                {
                    events.Add(pack);
                }
            }

            int n = events.Count, half = (n + 1) / 2, left = 0, right = 0;
            for (int i = 0; i < n; i++)
            {
                EventPack pack = events[i];
                bool onRight = i >= half;
                list.Add(new Bubble("event:" + pack.Id, PlaytestText.T(pack.TitleKey), "bubble-" + pack.Id, "ui.home.bubble.event",
                    () => app.OpenEvent(pack, app.EventPlaces.Of(pack.Id)), false, onRight, onRight ? right++ : left++));
            }

            // The trail events (Heart Week, the owner's word of 2026-12-15: "the winged chest is the bubble icon"): each its map page, at
            // its column's top, the time left to its window's end on it.
            foreach (TrailSession trail in app.Trails)
            {
                TrailEvent e = trail.Event;
                if (s_hasDecor == null || s_hasDecor(e.BubblePicture))
                {
                    list.Add(new Bubble(e.BubbleKey, e.T("bubble"), e.BubblePicture, "ui.home.bubble.event",
                        () => app.OpenTrail(trail), e.Calling(trail), e.BubbleRight, e.BubbleRight ? right++ : left++, trail.TimerText(app.LocalNow)));
                }
            }

            // Summer Bingo (the owner's word of 2026-12-26): the summer series on its cards, under the trail events, where its browsed bubble stood.
            if (app.Bingo is BingoSession bingo && (s_hasDecor == null || s_hasDecor(BingoEvent.BubblePicture)))
            {
                list.Add(new Bubble("event:" + bingo.Pack.Id, PlaytestText.T(bingo.Pack.TitleKey), BingoEvent.BubblePicture, "ui.home.bubble.event",
                    app.OpenBingo, bingo.Calling, false, left++, bingo.TimerText(app.LocalNow)));
            }

            // Twig's Slingshot, the mini-game prototype (the owner, 2026-12-13: "a bubble, I'll go in and try the slingshot"):
            // always on in the playtest, at the left, the owner's slingshot picture (Twig with an acorn while it is missing).
            // One bubble since the owner's word of 2026-12-14, opening Slingshot+ (the precomputed page stays in the code).
            list.Add(new Bubble("minigame:slingshot", PlaytestText.T("minigame.slingshot.bubble"), "bubble-slingshot", "ui.home.bubble.minigame",
                app.OpenSlingshotPhysics, false, false, left++, Prop: SlingshotBubble));

            // Sprig's Garden (the owner's mockup and pictures of 2026-12-15): under the slingshot, the owner's garden bed.
            list.Add(new Bubble("minigame:garden", PlaytestText.T("minigame.garden.bubble"), OwnerPictures.GardenBubble, "ui.home.bubble.garden",
                app.OpenGarden, false, false, left++));

            // Bloom's Nectar (the owner's mockup and pictures of 2026-12-16): under the garden, the owner's bottle of nectar.
            list.Add(new Bubble("minigame:nectar", PlaytestText.T("minigame.nectar.bubble"), OwnerPictures.NectarBubble, "ui.home.bubble.nectar",
                app.OpenNectar, false, false, left++));

            // Droplet Drop (the owner's mockup and pictures of 2026-12-16): under the nectar, the owner's drop over a pot.
            list.Add(new Bubble("minigame:droplet", PlaytestText.T("minigame.droplet.bubble"), OwnerPictures.DropletBubble, "ui.home.bubble.droplet",
                app.OpenDroplet, false, false, left++));

            // Ladybug Match (the owner's pictures of 2026-12-18): under the drip, the owner's ladybug with two leaf cards.
            list.Add(new Bubble("minigame:ladybug", PlaytestText.T("minigame.ladybug.bubble"), OwnerPictures.LadybugBubble, "ui.home.bubble.ladybug",
                app.OpenLadybug, false, false, left++));

            // Butterfly Catch (the owner's demo of 2026-12-19): at the left under Ladybug Match (the right column holds six, as
            // many as a 16:9 phone has room for), his butterflies by a net.
            list.Add(new Bubble("minigame:butterfly", PlaytestText.T("minigame.butterfly.bubble"), OwnerPictures.ButterflyBubble, "ui.home.bubble.butterfly",
                app.OpenButterfly, false, false, left++));

            // Flower Pop (the owner's Flower_Pop.zip of 2026-12-19): at the left under Butterfly Catch, his pond's flowers.
            list.Add(new Bubble("minigame:flowerpop", PlaytestText.T("minigame.flowerpop.bubble"), OwnerPictures.FlowerPopBubble, "ui.home.bubble.flowerpop",
                app.OpenFlowerPop, false, false, left++));

            // The mockup of 2026-12-14: the Daily Challenge under the slingshot at the left, No Ads at the right's top.
            if (mock && look.DailyChallenge)
            {
                list.Add(new Bubble("challenge", PlaytestText.T("daily.short"), HomePromo.ChallengePicture, "ui.sun",
                    () => app.OpenOverlay(Overlay.DailyChallenge), false, false, left++));
            }

            if (ShowsPromo(app, PromoScene.NoAds))
            {
                list.Add(new Bubble("noads", PlaytestText.T(HomePromo.LabelKey(PromoScene.NoAds)), HomeBubbles.NoAdsPicture, HomePromo.Slot(PromoScene.NoAds),
                    () => app.OpenOverlay(Overlay.RemoveAds), true, mock, mock ? right++ : left++, Alternate: HomePromo.NoAdsSign));
            }

            if (!mock && look.DailyChallenge)
            {
                list.Add(new Bubble("challenge", PlaytestText.T("daily.short"), HomePromo.ChallengePicture, "ui.sun",
                    () => app.OpenOverlay(Overlay.DailyChallenge), false, true, right++));
            }

            if (ShowsPromo(app, PromoScene.Daily))
            {
                list.Add(new Bubble("daily", PlaytestText.T(HomePromo.LabelKey(PromoScene.Daily)), HomeBubbles.DailyPicture, HomePromo.Slot(PromoScene.Daily),
                    app.OpenDailyReward, app.Meta.DailyReward.CanClaim, true, right++, Alternate: HomePromo.DailyBook));
            }

            // Lucky Mushrooms (the owner's pictures of 2026-12-18): at the right under the Daily Reward (the left column is full),
            // the owner's mushroom with a snail and coins.
            list.Add(new Bubble("minigame:lucky", PlaytestText.T("minigame.lucky.bubble"), OwnerPictures.LuckyBubble, "ui.home.bubble.lucky",
                app.OpenLucky, false, true, right++));

            // Rooftop Romance (the owner's scene of 2026-12-18), the Valentine's event: at the right under Lucky Mushrooms, the
            // owner's dinner for two, the time left to the season's end on it.
            list.Add(new Bubble("minigame:rooftop", PlaytestText.T("minigame.rooftop.bubble"), OwnerPictures.RooftopBubble, "ui.home.bubble.rooftop",
                app.OpenRooftop, false, true, right++, OfferCatalog.TimeLeft(HeartWeekLook.EndsAt(app.LocalNow) - app.LocalNow)));

            // Treasure Trail (the owner's pack "V5 Light" of 2026-12-19): at the right under Rooftop Romance, his Twig the pirate by
            // an open chest, the run's time left on it; hidden once the expedition is over, until the next launch.
            app.Treasure.Ensure(app.LocalNow);
            if (app.Treasure.ShowsBubble)
            {
                list.Add(new Bubble("minigame:treasure", PlaytestText.T("minigame.treasure.bubble"), OwnerPictures.TreasureBubble, "ui.home.bubble.treasure",
                    app.OpenTreasure, false, true, right++, app.Treasure.TimerText(app.LocalNow)));
            }

            // The Bloom Pass (the owner's mockup of 2026-12-20, "through a bubble, the bubble opens the pass's full page"): at the
            // right under Treasure Trail, his golden ticket, the season's time left on it and the "!" while a reward waits.
            app.Pass.Ensure(app.LocalNow);
            list.Add(new Bubble(BloomPassScreen.BubbleKey, PlaytestText.T("bloompass.bubble"), OwnerPictures.BloomPassBubble, "ui.home.bubble.bloompass",
                app.OpenPass, app.Pass.Game.Claimable > 0, true, right++, app.Pass.TimerText(app.LocalNow)));

            // Garden Race (the owner's pack of 2026-12-20): at the right under the Bloom Pass, his Sprig on the snail, the race's time
            // left on it, calling once its result waits.
            app.Race.Ensure(app.LocalNow);
            list.Add(new Bubble(GardenRaceScreen.BubbleKey, PlaytestText.T("gardenrace.bubble"), OwnerPictures.GardenRaceBubble, "ui.home.bubble.gardenrace",
                app.OpenRace, app.Race.ResultWaits(app.LocalNow), true, right++, app.Race.BubbleText(app.LocalNow)));

            // Balloon Battle (the owner's pack of 2026-12-21): at the right under Garden Race, his lime balloon, the race's time left
            // on it, calling once its result waits.
            app.Balloon.Race.Ensure(app.LocalNow);
            list.Add(new Bubble(BalloonBattleScreen.BubbleKey, PlaytestText.T("balloonbattle.bubble"), OwnerPictures.BalloonBattleBubble, "ui.home.bubble.balloonbattle",
                app.OpenBalloon, app.Balloon.Race.ResultWaits(app.LocalNow), true, right++, app.Balloon.Race.BubbleText(app.LocalNow)));

            // Home's team (the owner's mockup of 2026-12-17: "a button on the screen at the bottom right over the menu, a brush, in a
            // bubble"): the Looks bubble at the right column's bottom opens "My Glade", calling (hopping) until it was opened once
            // (the mockup's first-time tip). It is added last, at the bottom row. Since the owner's word of 2026-12-20 the menu's
            // Wardrobe opens "My Glade" and the bubble is hidden until switched on in Settings (HomeBubbleSwitches).
            if (mock && app.TeamReady)
            {
                looksRow = true;
            }

            // The offer (liveops plan §4.6, the owner's mockups of 2026-12-12): the window open now, its time left on the
            // bubble, a tap opens its popup. Its own bubble picture when the owner gives one, else the popup's.
            // Before the calendar's first window the playtest shows its stand-in (OfferCatalog.Demo).
            OfferEntry entry = app.OfferNow;
            if (OfferCatalog.Get(entry.Variant) is OfferPack offer)
            {
                // In the column with fewer bubbles (the right one on a tie), so the columns stay even; at the right's bottom
                // in the mockup.
                bool onRight = mock || right <= left;
                list.Add(new Bubble("offer", PlaytestText.T(offer.TitleKey), offer.BubblePicture, "ui.home.bubble.offer",
                    () => app.OpenOffer(offer, entry.Ends), true, onRight, onRight ? right++ : left++,
                    OfferCatalog.TimeLeft(entry.Ends - app.LocalNow), offer.Picture));
            }

            // Earth Day (the owner's park of 2026-12-20: "for the bubble use the planet in leaves"): at the left column's bottom, under
            // Flower Pop, the time left to the week's end on it, calling while the shovels in hand build a piece. Listed after the
            // others, so their places in the list (and their bobbing's phases) stay as they were.
            MakeoverGame earth = app.EarthDay.Game;
            list.Add(new Bubble(EarthDayScreen.BubbleKey, PlaytestText.T("minigame.earthday.bubble"), OwnerPictures.EarthDayBubble, "ui.home.bubble.earthday",
                app.OpenEarthDay, earth.CanBuy && !earth.Finished, false, left++, OfferCatalog.TimeLeft(EarthDayLook.EndsAt(app.LocalNow) - app.LocalNow)));

            // The two challenge events (the owner's word of 2026-12-29: "for the bubbles, in one just the fish, jumping, and in the other the film reel,
            // turning"): in the game one at a time, in the playtest both, at the right column's bottom, calling while something done waits there.
            app.Fishing.Ensure();
            list.Add(new Bubble(LuckyCatchScreen.BubbleKey, PlaytestText.T("luckycatch.bubble"), OwnerPictures.LuckyCatchBubble, "ui.home.bubble.luckycatch",
                app.OpenLuckyCatch, app.Fishing.Calling, true, right++, app.Fishing.TimerText(app.LocalNow)));
            app.Film.Ensure();
            list.Add(new Bubble(MovieNightScreen.BubbleKey, PlaytestText.T("movienight.bubble"), OwnerPictures.MovieNightBubble, "ui.home.bubble.movienight",
                app.OpenMovieNight, app.Film.Calling, true, right++, app.Film.TimerText(app.LocalNow)));

            if (looksRow)
            {
                list.Add(new Bubble("looks", PlaytestText.T("team.bubble"), OwnerPictures.LooksBubble, "ui.home.bubble.looks",
                    () => app.OpenTeam(null), !app.Team.TipSeen, true, Math.Max(right, left - 1)));
            }

            return list;
        }


        /// <summary>
        /// Home's buttons in the mockup's look (the header, the bar, the bubbles, Play and the bottom menu), grown to the touch
        /// size: what a hero's touch target keeps clear of.
        /// </summary>
        internal static List<Box> MockUiBoxes(IPainter p, ReferenceHomeRegions r, DesignApp app)
        {
            var boxes = new List<Box>
            {
                Kit.Touch(p, MockAvatar(r)),
                Kit.Touch(p, CoinPillBox(r)),
                Kit.Touch(p, LivesPillBox(r)),
                Kit.Touch(p, MockSettings(r)),
                Kit.Touch(p, HomeBubbles.Bar(r)),
                Kit.Touch(p, MockPlay(r)),
                new Box(0f, r.NavTop, p.Width, p.Height),
            };
            IReadOnlyList<Bubble> bubbles = Bubbles(app, Look(app));
            int rows = Rows(bubbles);
            foreach (Bubble b in bubbles)
            {
                boxes.Add(MockTouch(p, HomeBubbles.MockBubble(r, b.Right, b.Row, rows)));
            }

            return boxes;
        }

        /// <summary>The slingshot bubble's drawn stand-in while the owner's picture (<c>Decor/bubble-slingshot.png</c>, 2026-12-14) is missing: Twig with an acorn at his feet.</summary>
        private static void SlingshotBubble(IPainter p, Box prop)
        {
            Visuals.Hero(p, prop.Inset(-prop.Width * 0.08f), Bloomlings.Core.Variants.Family.Twig);
            float a = prop.Width * 0.36f;
            string acorn = PainterBase.IconPrefix + "field-acorn";
            if (p.HasSprite(acorn))
            {
                p.Sprite(acorn, Box.FromCenter(prop.Right - (a * 0.35f), prop.Bottom - (a * 0.5f), a, a));
            }
        }

        /// <summary>The rows of the longer column.</summary>
        private static int Rows(IReadOnlyList<Bubble> list)
        {
            int left = 0, right = 0;
            foreach (Bubble b in list)
            {
                if (b.Right) right++; else left++;
            }

            return Math.Max(left, right);
        }

        /// <summary>The touch box of the bubble <paramref name="key"/> on Home now (empty when Home does not show it).</summary>
        public static Box BubbleBox(ReferenceHomeRegions r, DesignApp app, string key)
        {
            IReadOnlyList<Bubble> list = Bubbles(app, Look(app));
            foreach (Bubble b in list)
            {
                if (b.Key == key) return HomeBubbles.Style == HomeBubbles.BubbleStyle.Mock ? HomeBubbles.MockBubble(r, b.Right, b.Row, Rows(list)) : HomeBubbles.Bubble(r, b.Right, b.Row, Rows(list));
            }

            return new Box(0f, 0f, 0f, 0f);
        }

        /// <summary>
        /// Home's bubbles (<see cref="Bubbles(DesignApp, HomeLook)"/>), each a touch target that presses as a whole: its
        /// picture standing over its wooden plank with the label (<see cref="HomeBubbles"/>), bobbing gently and hopping now
        /// and then while it calls (No Ads always, the Daily Reward while a step waits). The Daily Reward wears its seal: the
        /// leaf until its card is opened that day, the check once every step is claimed (spec 005 FR-050). Returns whether a
        /// bubble moves.
        /// </summary>
        private static bool Bubbles(IPainter p, ReferenceHomeRegions r, HomeLook look, DesignApp app)
        {
            IReadOnlyList<Bubble> list = Bubbles(app, look);
            int rows = Rows(list);
            bool moving = false;
            for (int i = 0; i < list.Count; i++)
            {
                Bubble b = list[i];
                if (HomeBubbles.Style == HomeBubbles.BubbleStyle.Mock)
                {
                    moving |= MockBubble(p, app, b, HomeBubbles.MockBubble(r, b.Right, b.Row, rows), i, list.Count);
                    continue;
                }

                Box box = HomeBubbles.Bubble(r, b.Right, b.Row, rows);
                if (HomeBubbles.Style != HomeBubbles.BubbleStyle.Plank)
                {
                    moving |= RoundBubble(p, app, b, box, i);
                    continue;
                }

                Box plank = HomeBubbles.Plank(box), prop = HomeBubbles.Prop(box);
                float press = HomePromo.PressScale(p.Pressed(box), p.Released(box));
                p.PushSquash(press, press, box.CenterX, box.CenterY);
                p.Mark(b.Slot);
                string picture = PainterBase.DecorPrefix + b.Picture;
                if (b.Alternate != null && !p.HasSprite(picture))
                {
                    picture = PainterBase.DecorPrefix + b.Alternate;
                }
                if (b.Picture != null && p.SpriteSize(picture) is (int Width, int Height) size)
                {
                    (float lift, float sx, float sy, float turn) = HomeBubbles.Motion(app.PromoSeconds, i * 0.37f, b.Calling);
                    p.PushRotate(turn, prop.CenterX, prop.Bottom);
                    p.PushSquash(sx, sy, prop.CenterX, prop.Bottom);
                    p.Sprite(picture, HomeBubbles.Picture(box, size.Width / (float)Math.Max(1, size.Height)).Offset(0f, -lift * prop.Height));
                    p.PopTransform();
                    p.PopTransform();
                    moving = true;
                }
                else if (b.Prop != null)
                {
                    (float lift, float sx, float sy, float turn) = HomeBubbles.Motion(app.PromoSeconds, i * 0.37f, b.Calling);
                    p.PushRotate(turn, prop.CenterX, prop.Bottom);
                    p.PushSquash(sx, sy, prop.CenterX, prop.Bottom);
                    b.Prop(p, prop.Offset(0f, -lift * prop.Height));
                    p.PopTransform();
                    p.PopTransform();
                    moving = true;
                }
                else
                {
                    // Until the owner's picture is in: the old round badge as a stand-in.
                    BadgeDisc(p, prop.Inset(prop.Width * 0.14f));
                }

                // The owner, 2026-12-13: a bubble with a timer shows only the timer on its plank, the others their title.
                BubbleSign(p, plank, b.Timer ?? b.Label, b.Timer != null);

                if (b.Key == "daily" && (app.Meta.DailyReward.ShowsBadge || !app.Meta.DailyReward.CanClaim))
                {
                    PromoSeal(p, HomeBubbles.Seal(prop), !app.Meta.DailyReward.CanClaim);
                }

                p.PopTransform();
                p.Hit(Kit.Touch(p, box), b.Open);
            }

            return moving;
        }

        /// <summary>Home's avatar box: at the left in the owner's mockup of 2026-12-14 (<see cref="MockAvatar"/>), else at the right.</summary>
        public static Box AvatarBox(IPainter p, ReferenceHomeRegions r) => Mock(p) ? MockAvatar(r) : r.Avatar;

        /// <summary>The mockup's avatar to the header's side button (the owner's word of 2026-12-20: "the avatar a little bigger").</summary>
        public const float MockAvatarScale = 1.18f;

        /// <summary>The mockup's Settings to the header's side button (the owner's word of 2026-12-20: "Settings a little smaller").</summary>
        public const float MockSettingsScale = 0.84f;

        /// <summary>
        /// The mockup's avatar (2026-12-14, at the left in Settings' old place): <see cref="MockAvatarScale"/> of the side button,
        /// its left edge on the button's, on the header's middle line.
        /// </summary>
        public static Box MockAvatar(ReferenceHomeRegions r)
        {
            float side = r.Settings.Width * MockAvatarScale;
            return new Box(r.Settings.Left, r.Settings.CenterY - (side / 2f), r.Settings.Left + side, r.Settings.CenterY + (side / 2f));
        }

        /// <summary>
        /// The mockup's Settings (2026-12-14, at the right in the avatar's old place): <see cref="MockSettingsScale"/> of the side
        /// button, its right edge on the button's, on the header's middle line.
        /// </summary>
        public static Box MockSettings(ReferenceHomeRegions r)
        {
            float side = r.Avatar.Width * MockSettingsScale;
            return new Box(r.Avatar.Right - side, r.Avatar.CenterY - (side / 2f), r.Avatar.Right, r.Avatar.CenterY + (side / 2f));
        }

        /// <summary>Whether a Decor picture is in this build: set by <see cref="Draw"/>, read by <see cref="Bubbles(DesignApp, HomeLook)"/>.</summary>
        private static Func<string, bool>? s_hasDecor;

        /// <summary>Whether Home takes the owner's mockup of 2026-12-14: the mockup's bubbles chosen and its pictures in.</summary>
        public static bool Mock(IPainter p) =>
            HomeBubbles.Style == HomeBubbles.BubbleStyle.Mock && p.HasSprite(PainterBase.DecorPrefix + SkinSlices.PlayFlowers.Picture);

        /// <summary>The mockup's Play: the flowered pill at its own shape (about 3:1), on Play's bottom, centered.</summary>
        public static Box MockPlay(ReferenceHomeRegions r)
        {
            float w = r.W * 0.68f, h = Math.Min(r.Play.Height, w / 3.1f);
            return new Box(r.Safe.CenterX - (w / 2f), r.Play.Bottom - h, r.Safe.CenterX + (w / 2f), r.Play.Bottom);
        }

        /// <summary>
        /// The four heroes together (the owner's picture of 2026-12-14, <c>Decor/home-heroes.png</c>): standing on Play's
        /// top, as wide as the room between the bubble columns allows, breathing gently; the terrace's heroes while it is missing.
        /// </summary>
        private static void MockHeroes(IPainter p, ReferenceHomeRegions r, DesignApp app)
        {
            const string name = "home-heroes";
            if (p.SpriteSize(PainterBase.DecorPrefix + name) is not (int Width, int Height) size)
            {
                return;
            }

            p.Mark("ui.home.team");
            float aspect = size.Width / (float)Math.Max(1, size.Height);
            Box play = MockPlay(r);
            float bottom = play.Top + (r.W * 0.02f);
            float top = HomeBubbles.Bar(r).Bottom + (r.W * 0.14f);
            float h = Math.Min(bottom - top, r.W * 0.7f / aspect), w = h * aspect;
            float breath = 1f + (0.012f * (float)Math.Sin(app.PromoSeconds * Math.PI * 2 / 3.4));
            var box = new Box(r.Safe.CenterX - (w / 2f), bottom - h, r.Safe.CenterX + (w / 2f), bottom);
            p.PushSquash(1f / breath, breath, box.CenterX, box.Bottom);
            p.Sprite(PainterBase.DecorPrefix + name, box);
            p.PopTransform();
        }

        /// <summary>The header's pills (the owner's word of 2026-12-20, the lives beside the coins): each this share of the width, this far apart.</summary>
        public const float HeaderPillShare = 0.25f, HeaderPillGap = 0.075f;

        /// <summary>The coins' pill in the mockup's header: the right of the two pills.</summary>
        public static Box CoinPillBox(ReferenceHomeRegions r)
        {
            float h = r.W * 0.078f;
            return Box.FromCenter(r.Petals.CenterX + (r.W * (HeaderPillShare + HeaderPillGap) / 2f) + (h * 0.3f), r.Petals.CenterY, r.W * HeaderPillShare, h);
        }

        /// <summary>The lives' pill in the mockup's header: the left of the two pills.</summary>
        public static Box LivesPillBox(ReferenceHomeRegions r)
        {
            float h = r.W * 0.078f;
            return Box.FromCenter(r.Petals.CenterX - (r.W * (HeaderPillShare + HeaderPillGap) / 2f) + (h * 0.3f), r.Petals.CenterY, r.W * HeaderPillShare, h);
        }

        /// <summary>
        /// The mockup's Coins in the header (2026-12-14): a dark pill (<see cref="UiRaster.HeaderPill"/>) with the coin over its
        /// left end, the "+" badge on the coin while the Store is open, the amount in white. Returns the coin's box.
        /// </summary>
        internal static Box CoinPill(IPainter p, ReferenceHomeRegions r, long coins, Action? onPlus)
        {
            p.Mark("ui.pill.petals");
            p.Mark("ui.home.coins");
            float h = r.W * 0.078f;
            Box pill = CoinPillBox(r);
            p.Picture("ui.home.coins.pill", pill, (w, hh) => UiRaster.HeaderPill(w, hh, C.HeaderPill));
            Box coin = Box.FromCenter(pill.Left + (h * 0.1f), pill.CenterY, h * 1.45f, h * 1.45f);
            Kit.Petal(p, coin);
            if (onPlus != null && p.HasSprite(GameNavigationDesign.Plus))
            {
                p.Sprite(GameNavigationDesign.Plus, Box.FromCenter(coin.Right - (coin.Width * 0.14f), coin.Bottom - (coin.Height * 0.14f), coin.Width * 0.46f, coin.Width * 0.46f));
            }

            p.Mark("font.shop");
            var look = new TextLook(C.TextOnColor, C.CreamFace, C.HeaderPill.Darken(0.55f), 0.06f, 0.02f, 0.12f);
            Box amount = new Box(coin.Right + (h * 0.2f), pill.Top, pill.Right - (h * 0.4f), pill.Bottom);
            float scale = h * 0.6f / p.U(NavigationSkin.Balance.Size);
            p.TextLeft(NumberText.Group(coins), amount.Left, amount.CenterY, NavigationSkin.Balance, look.FillTop, amount.Width, scale, look);
            if (onPlus != null)
            {
                p.Hit(Kit.Touch(p, new Box(coin.Left, pill.Top, pill.Right, pill.Bottom)), onPlus);
            }

            return coin;
        }

        /// <summary>
        /// The mockup's progress bar under the header (2026-12-14): the owner's wooden pill, the green fill of the wins
        /// toward the next milestone reward (<see cref="PrimaryActionDesign"/>'s span between milestones, "3/10"), the lotus
        /// over its left end and the chest over its right one.
        /// </summary>
        private static void ProgressBar(IPainter p, ReferenceHomeRegions r, PlaytestMeta meta, int nextLevel, int winsToGo, float delay)
        {
            int previous = 0;
            foreach (var cadence in meta.Milestones.Table.Cadences)
            {
                previous = Math.Max(previous, ((Math.Max(1, nextLevel) - 1) / cadence.Every) * cadence.Every);
            }

            int span = Math.Max(1, nextLevel - previous), done = Math.Max(0, Math.Min(span, span - winsToGo));

            // The fill runs to the wins brought back once Home shows, its count following it (the owner's word of 2026-12-16,
            // "the bar's filling animated everywhere"; the kit's ProgressMotion). It counts wins in all, so a milestone passed
            // starts the new span from its start.
            // After a win it waits for the bar's token to land (HomeRewards.BarDelay).
            ProgressMotion motion = s_homeFill.GetValue(meta, _ => new ProgressMotion { Delay = HomeFillDelay });
            // Drawn only for its pictures (a negative delay) it must not start.
            motion.Delay = delay;
            float shown = delay < 0f ? done : Math.Max(0f, Math.Min(span, motion.Shown(previous + done, p.Now) - previous));
            Box bar = HomeBubbles.Bar(r);
            p.Mark("ui.home.progress");
            // The owner's word of 2026-12-14: a channel in a thick outline (no wooden plank), the fill a volumetric tube, and
            // a picture at each end (HomeBubbles.ProgressLeftIcon, a booster icon as a placeholder, and ProgressRightIcon, the coin).
            Box channel = HomeBubbles.Channel(bar);
            Box well = UiRaster.ProgressWell(channel);
            p.Mark("ui.progress.bar");
            ProgressBars.ChannelAndFill(p, channel, shown > 1e-3f ? well.Left + Math.Max(well.Height * Math.Min(1f, shown), well.Width * shown / span) : well.Left, ProgressTints.Green, "ui.home.progress");
            p.Mark("ui.home.progress.end");
            Kit.BarEnd(p, HomeBubbles.ProgressLeftIcon, HomeBubbles.BarEnd(bar, false));
            Kit.BarEnd(p, HomeBubbles.ProgressRightIcon, HomeBubbles.BarEnd(bar, true));
            ProgressBars.OnBar(p, channel, channel.CenterX, well.Width, (int)Math.Floor(shown + 1e-3f) + "/" + span);
        }

        /// <summary>Home's bar's fill in motion, one a player's meta (<see cref="ProgressBar"/>).</summary>
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<PlaytestMeta, ProgressMotion> s_homeFill =
            new System.Runtime.CompilerServices.ConditionalWeakTable<PlaytestMeta, ProgressMotion>();

        /// <summary>How long Home's bar waits after the page shows before its fill runs to the wins brought back.</summary>
        private const float HomeFillDelay = 0.35f;

        /// <summary>
        /// A bubble of the owner's mockup of 2026-12-14: the owner's blue disc (<c>Decor/bubble-disc.png</c>) with the picture
        /// standing in it, free to stand out over its rim; under it the label pill, cream at the left with brown letters and
        /// purple at the right with white ones; a timer on a cream pill under the label. It rests, and in its turn plays its own small
        /// act (<see cref="BubbleIdle"/>, the owner's word of 2026-12-23), with a small hop while it calls. Returns whether it moves.
        /// </summary>
        private static bool MockBubble(IPainter p, DesignApp app, Bubble b, Box box, int i, int count)
        {
            Box disc = HomeBubbles.MockDisc(box), label = HomeBubbles.MockLabel(box);
            // A win's tokens landing in it pop it (HomeRewards).
            float press = HomePromo.PressScale(p.Pressed(box), p.Released(box)) * HomeRewards.BubbleScale(app, b.Key);
            p.PushSquash(press, press, box.CenterX, box.CenterY);
            p.Mark(b.Slot);
            p.Mark("ui.home.bubble.mock");
            p.Sprite(PainterBase.DecorPrefix + "bubble-disc", disc);
            bool moving = false;
            string? name = b.Picture;
            BubbleRig? rig = BubbleIdle.Rig(name);
            if (rig == null && b.Alternate != null && !p.HasSprite(PainterBase.DecorPrefix + name))
            {
                name = b.Alternate;
            }

            // A bubble that always calls for attention (No Ads, the offer) takes its turn as the others; one with a reward waiting plays more often.
            bool calls = b.Calling && b.Key != "noads" && b.Key != "offer";
            float t = BubbleIdle.Since(app.PromoSeconds, i, count, calls);
            Box? art = null;
            if (rig != null)
            {
                art = HomeBubbles.MockPicture(box, rig.Width / rig.Height);
            }
            else if (name != null && p.SpriteSize(PainterBase.DecorPrefix + name) is (int Width, int Height) size)
            {
                art = b.Key == EarthDayScreen.BubbleKey ? EarthDayLook.GlobeBox(disc) : HomeBubbles.MockPicture(box, size.Width / (float)Math.Max(1, size.Height));
            }
            else if (b.Prop != null)
            {
                art = HomeBubbles.MockPicture(box, 1f);
            }

            if (art is Box a)
            {
                if (calls)
                {
                    a = a.Offset(0f, -BubbleIdle.Hop(t) * a.Height);
                }

                if (b.Key == EarthDayScreen.BubbleKey)
                {
                    // Earth Day's globe bounces and turns once round (the owner's word of 2026-12-21).
                    (float lift, float sx, float sy, float spin) = EarthDayLook.Globe(t);
                    Box lifted = a.Offset(0f, -lift * a.Height);
                    p.PushSquash(sx, sy, a.CenterX, a.Bottom);
                    p.PushRotate(spin, lifted.CenterX, lifted.CenterY);
                    p.Sprite(PainterBase.DecorPrefix + name, lifted);
                    p.PopTransform();
                    p.PopTransform();
                }
                else if (name == null || !BubbleIdles.Draw(p, name, a, t))
                {
                    b.Prop?.Invoke(p, a);
                }

                moving = true;
            }

            p.Mark("ui.skin.pill");
            Box text = Kit.Skin(p, b.Right ? SkinSlices.PillPurple : SkinSlices.PillCream, label);
            MockText(p, text, b.Label, b.Right);
            if (b.Timer != null)
            {
                Box timer = HomeBubbles.MockTimer(box);
                Box ttext = Kit.Skin(p, SkinSlices.PillCream, timer);
                MockText(p, ttext, b.Timer, false);
            }

            if (b.Key == "daily" && (app.Meta.DailyReward.ShowsBadge || !app.Meta.DailyReward.CanClaim))
            {
                PromoSeal(p, HomeBubbles.Seal(disc), !app.Meta.DailyReward.CanClaim);
            }

            p.PopTransform();
            p.Hit(MockTouch(p, box), b.Open);
            return moving;
        }

        /// <summary>
        /// A mockup bubble's touch: the game's touch size, but never past half the way to the bubble above or below it, so a
        /// column of seven on a short phone keeps its targets apart (their pitch then a little under the touch size).
        /// </summary>
        internal static Box MockTouch(IPainter p, Box box)
        {
            Box touch = Kit.Touch(p, box);
            float half = (box.Height / 0.95f / 2f) - 0.5f;
            return new Box(touch.Left, Math.Max(touch.Top, box.CenterY - half), touch.Right, Math.Min(touch.Bottom, box.CenterY + half));
        }

        /// <summary>A mockup pill's text: brown on cream, white in a deep purple outline on purple; fitted to the pill.</summary>
        private static void MockText(IPainter p, Box content, string text, bool onPurple)
        {
            p.Mark("font.shop");
            TextLook look = onPurple
                ? new TextLook(C.TextOnColor, C.CreamFace, C.BubblePurple.Darken(0.6f), 0.08f, 0.03f, 0.15f)
                : new TextLook(C.InkBrown, C.InkBrown, C.CreamFace, 0.02f, 0f, 0f);
            float scale = content.Height * 0.98f / p.U(NavigationSkin.Title.Size);
            p.Text(text, content.CenterX, content.CenterY, NavigationSkin.Title, look.FillTop, content.Width, scale, look);
        }

        /// <summary>
        /// A round bubble (the owner's screenshots of 2026-12-14, as the reference game's): the disc of the bubble's colour
        /// (<see cref="HomeBubbles.ColorOf"/>) in its ring (<see cref="HomeBubbles.Style"/>), its picture standing in it and free to
        /// stand out over the ring, the drawn label over the disc's bottom with the title or the timer. Returns whether it moves.
        /// </summary>
        private static bool RoundBubble(IPainter p, DesignApp app, Bubble b, Box box, int i)
        {
            BubbleRing ring = HomeBubbles.RingOf(HomeBubbles.Style);
            Rgba color = HomeBubbles.ColorOf(b.Key, i);
            Box disc = HomeBubbles.Disc(box), label = HomeBubbles.Label(box);
            float press = HomePromo.PressScale(p.Pressed(box), p.Released(box));
            p.PushSquash(press, press, box.CenterX, box.CenterY);
            p.Mark(b.Slot);
            p.Mark("ui.home.bubble.disc");
            string tag = ring + "." + color.R + "." + color.G + "." + color.B;
            p.Picture("ui.home.bubble.disc." + tag, disc, (w, h) => UiRaster.BubbleDisc(Math.Min(w, h), color, ring));
            bool moving = false;
            string picture = PainterBase.DecorPrefix + b.Picture;
            if (b.Alternate != null && !p.HasSprite(picture))
            {
                picture = PainterBase.DecorPrefix + b.Alternate;
            }

            (float lift, float sx, float sy, float turn) = HomeBubbles.Motion(app.PromoSeconds, i * 0.37f, b.Calling);
            if (b.Picture != null && p.SpriteSize(picture) is (int Width, int Height) size)
            {
                Box art = HomeBubbles.RoundPicture(box, size.Width / (float)Math.Max(1, size.Height));
                p.PushRotate(turn, art.CenterX, art.Bottom);
                p.PushSquash(sx, sy, art.CenterX, art.Bottom);
                p.Sprite(picture, art.Offset(0f, -lift * art.Height));
                p.PopTransform();
                p.PopTransform();
                moving = true;
            }
            else if (b.Prop != null)
            {
                Box art = HomeBubbles.RoundPicture(box, 1f);
                p.PushRotate(turn, art.CenterX, art.Bottom);
                p.PushSquash(sx, sy, art.CenterX, art.Bottom);
                b.Prop(p, art.Offset(0f, -lift * art.Height));
                p.PopTransform();
                p.PopTransform();
                moving = true;
            }

            p.Mark("ui.home.bubble.label");
            p.Picture("ui.home.bubble.label." + tag, label, (w, h) => UiRaster.BubbleLabel(w, h, color, ring));
            RoundLabelText(p, label, b.Timer ?? b.Label, b.Timer != null, color, ring);

            if (b.Key == "daily" && (app.Meta.DailyReward.ShowsBadge || !app.Meta.DailyReward.CanClaim))
            {
                PromoSeal(p, HomeBubbles.Seal(disc), !app.Meta.DailyReward.CanClaim);
            }

            p.PopTransform();
            p.Hit(Kit.Touch(p, box), b.Open);
            return moving;
        }

        /// <summary>A round bubble's label text: cream letters in an outline of the bubble's deep colour; a timer after a stopwatch.</summary>
        private static void RoundLabelText(IPainter p, Box label, string text, bool timer, Rgba color, BubbleRing ring)
        {
            Box content = label.Inset(label.Height * (ring == BubbleRing.MenuGold ? 0.2f : 0.16f));
            Rgba outline = ring == BubbleRing.Cream ? UiRaster.BubbleInk(color) : UiRaster.Vivid(color.Darken(0.62f), 1.2f);
            var look = new TextLook(C.TextOnColor, C.CreamFace, outline, 0.09f, 0.035f, 0.2f);
            float scale = content.Height * .86f / p.U(NavigationSkin.Title.Size);
            if (timer)
            {
                float icon = content.Height * 0.95f;
                float width = p.MeasureText(text, NavigationSkin.Title) * scale;
                float total = Math.Min(content.Width, icon + (icon * 0.12f) + width);
                Box watch = Box.FromCenter(content.CenterX - (total / 2f) + (icon / 2f), content.CenterY, icon, icon);
                p.Mark("ui.offer.timer");
                p.Picture("ui.offer.stopwatch", watch, (w, h) => UiRaster.Stopwatch(Math.Max(w, h), C.MedalGold, C.CreamFace, C.InkBrown));
                Box rest = new Box(watch.Right + (icon * 0.12f), content.Top, content.CenterX + (total / 2f), content.Bottom);
                p.Text(text, rest.CenterX, rest.CenterY, NavigationSkin.Title, look.FillTop, rest.Width, scale, look);
                return;
            }

            p.Text(text, content.CenterX, content.CenterY, NavigationSkin.Title, look.FillTop, content.Width, scale, look);
        }

        /// <summary>
        /// A bubble's plank: the pages' title sign (<see cref="Kit.WoodSign"/>), its label in the title's letters; a timer's
        /// time left after a small stopwatch (<paramref name="timer"/>).
        /// </summary>
        private static void BubbleSign(IPainter p, Box plank, string label, bool timer = false)
        {
            Box content;
            if (Kit.HasSkin(p, SkinSlices.Plank))
            {
                // The owner's smooth plank (the 9-slice experiment of 2026-12-13), a little taller than the sign's box.
                p.Mark("ui.skin.plank");
                Box board = Box.FromCenter(plank.CenterX, plank.CenterY - (plank.Height * 0.08f), plank.Width * 0.95f, plank.Height * 1.15f);
                content = Kit.Skin(p, SkinSlices.Plank, board);
            }
            else if (!timer)
            {
                Kit.WoodSign(p, plank, label, T.Title);
                return;
            }
            else
            {
                Kit.WoodSign(p, plank, string.Empty, T.Title);
                content = plank.Inset(plank.Height * 0.2f);
            }

            TextLook look = NavigationSkin.TitleLetters;
            if (timer)
            {
                float icon = content.Height * 0.86f;
                float width = p.MeasureText(label, NavigationSkin.Title) * (content.Height * .74f / p.U(NavigationSkin.Title.Size));
                float total = Math.Min(content.Width, icon + (icon * 0.15f) + width);
                Box watch = Box.FromCenter(content.CenterX - (total / 2f) + (icon / 2f), content.CenterY, icon, icon);
                p.Mark("ui.offer.timer");
                p.Picture("ui.offer.stopwatch", watch, (w, h) => UiRaster.Stopwatch(Math.Max(w, h), C.MedalGold, C.CreamFace, C.InkBrown));
                Box text = new Box(watch.Right + (icon * 0.15f), content.Top, content.CenterX + (total / 2f), content.Bottom);
                p.Text(label, text.CenterX, text.CenterY, NavigationSkin.Title, look.FillTop, text.Width, content.Height * .74f / p.U(NavigationSkin.Title.Size), look);
                return;
            }

            p.Text(label, content.CenterX, content.CenterY, NavigationSkin.Title, look.FillTop, content.Width, content.Height * .78f / p.U(NavigationSkin.Title.Size), look);
        }

        private static void PromoSeal(IPainter p, Box box, bool completed)
        {
            p.Mark("ui.promo.daily.seal");
            Box face = Kit.RimmedIconFace(p, box, GardenLook.Green, 0f);
            p.Shape(completed ? "ui.check" : "symbol.leaf", face.Inset(face.Width * .14f),
                completed ? Rgba.White : C.GardenFlowerCenter);
        }

        public static void ChallengePicture(IPainter p, Box box)
        {
            p.Mark("ui.sun");
            if (p.HasSprite(PainterBase.DecorPrefix + HomePromo.ChallengePicture))
                p.Sprite(PainterBase.DecorPrefix + HomePromo.ChallengePicture, box);
            else Kit.RaisedGlyph(p, "ui.sun", box, C.GardenFlowerCenter);
            Box label = HomePromo.ChallengeLabel(box);
            p.Text(PlaytestText.T("daily.short"), label.CenterX, label.CenterY, HomePromo.LabelStyle,
                C.InkBrown, label.Width, label.Height * .95f / p.U(HomePromo.LabelStyle.Size), TextLook.Plain(C.InkBrown));
        }

        /// <summary>
        /// A cream side button with a colored glyph (§3.3's rounded square in its wood rim, as <see cref="Kit.RoundButton"/>):
        /// <paramref name="glyph"/> draws into the face's content box, which moves with the press.
        /// </summary>
        private static void RoundSide(IPainter p, Box box, Action action, Action<Box> glyph)
        {
            p.Mark("ui.button.round");
            float depth = Kit.Press(p, box, true);
            Kit.Squash(p, box, depth);
            Box face = Kit.RimmedIconFace(p, box, GardenLook.White, depth);
            glyph(face);
            p.PopTransform();
            p.Hit(Kit.Touch(p, box), action);
        }

        /// <summary>The milestone teaser: a parchment pill with "N levels to reward" and the pink gift.</summary>
        private static void Teaser(IPainter p, Box box, string text,int filled)
        {
            p.Mark("ui.gift");
            Kit.SlicedSprite(p,PrimaryActionDesign.Reward,box,.28f,.30f);
            ProfileGamePainter.Label(p,PrimaryActionDesign.RewardLabel(box),text,PrimaryActionDesign.Status,TextLook.Plain(ShopBodyDesign.Ink),heightShare:.9f);
            for(int i=0;i<7;i++){Box leaf=PrimaryActionDesign.RewardLeaf(box,i);if(i<filled)p.Sprite("gameplay/pod-leaf",leaf);else p.Shape("symbol.leaf",leaf,Rgba.FromHex("#B9AB8C"));}
        }

        /// <summary>A glyph in a saturated color over its darker outline (the gift, the trophy), as the reference's icons.</summary>
        private static void OutlinedShape(IPainter p, string shapeId, Box box, Rgba fill, Rgba line)
        {
            Func<float, float, float> sdf = ShapeLibrary.Get(shapeId);
            p.ShapeOf(shapeId + "/line/0.07", (x, y) => sdf(x, y) - 0.07f, box, line);
            p.Shape(shapeId, box, fill);
        }
    }
}
