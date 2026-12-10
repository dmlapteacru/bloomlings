using System;
using System.Collections.Generic;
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
    /// The splash of frame 1 (spec 002 FR-016 as amended by spec 005 FR-039, contracts/look.md §6.13): the lotus loader.
    /// The logo and the lotus stand over the Home courtyard while the ring of petals round the lotus fills, "Loading..." under
    /// it; once it is full the first screen comes up under it and the lotus iris opens on it (<see cref="DesignApp"/>). It
    /// shows while the game starts and never waits for a tap.
    /// </summary>
    public static class SplashScreen
    {
        public static void Draw(IPainter p, DesignApp app)
        {
            float progress = LotusIris.SplashProgress(app.Now, app.SplashLoaded);
            LotusPainter.Draw(p, LotusIris.Splash(app.Now, progress), PlaytestText.T("splash.loading"), splash: true);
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
            PlaytestMeta meta = app.Meta;
            int level = meta.CurrentLevel;
            (int Level, Client.App.Progression.MilestoneCadence Cadence, int WinsToGo)? next = meta.Milestones.Next(meta.Progression.HighestCompletedLevel);
            HomeLook look = Look(app);
            ReferenceHomeRegions r = ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, DevReserve(p));
            DesignApp.DrawBackdrop(p, BackdropScene.Home, level);

            // The diorama (no logo since the owner's tuning of 2026-10-05, spec 005 FR-036; the splash keeps its wordmark).
            // Over the owner's layered Home: the fountain and the four animated heroes around the lotus (a tap makes one
            // react; the buttons drawn after keep their taps), and the drifting petals when Settings switched them on.
            // Else the drawn stand-in's four still heroes around the lotus fountain (none over the owner's garden picture
            // alone) and a few drawn petals drifting through the garden. The heroes always show their stock look (the 3D
            // Wardrobe was removed by the owner on 2026-12-09).
            bool heroes;
            app.HomeMoving = false;
            if (StageOf(p, BackdropScene.Home) == HomeStageKind.Layered)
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
            // with its flowered corners, its "+" to the Store once unlocked; the profile avatar at the right.
            Kit.RoundButton(p, r.Settings.CenterX, r.Settings.CenterY, r.Settings.Width, "ui.settings", () => app.OpenOverlay(Overlay.Settings));
            PetalsPillParts petals = Kit.PetalsPill(p, r.Petals, app.ShownPetals, look.Store ? app.OpenStore : (Action?)null, align: 0.5f);
            Kit.SparkleBurst(p, petals.Lotus.CenterX, petals.Lotus.CenterY, petals.Pill.Height, app.SinceRewardBurst);
            ProfileLook profile = meta.Wardrobe.Profile;
            AvatarItem avatar = meta.Profile.Avatar;
            Kit.Avatar(p,r.Avatar,avatar,profile.Frame,null,null,sceneFrame:true);
            if(profile.Badge!=null)ProfileGamePainter.Badge(p,AvatarLook.Badge(r.Avatar),profile.Badge);
            p.Hit(GameNavigationDesign.ProfileBounds(r.Avatar),app.OpenProfile);

            // The promo scenes under the header (spec 005 FR-032, FR-036): No Ads at the left, the Daily Reward at the right,
            // each on its cream plate. They idle all the time, so Home keeps redrawing under a card too.
            if (Promos(p, r, app))
            {
                app.HomeMoving = true;
            }

            SideButtons(p, r, look, app);

            // The level on its wooden plaque, Play, the milestone teaser.
            Kit.WoodSign(p, r.Plaque, PlaytestText.F("common.level", NumberText.Group(level)), T.LevelHome);
            bool available = app.CanStartLevel;
            TypeStyle play = T.ButtonLarge with { Size = Math.Max(T.ButtonLarge.Size, r.Play.Height * ReferenceHomeRegions.PlayLabelShare / p.Scale) };
            Kit.PrimaryButton(p, r.Play, PlaytestText.T("common.play"), available ? app.StartLevel : (Action?)null, play, decorate: true, playArrow: false, breathe: app.Overlays.Count == 0,hero:true);
            if (look.Teaser && next.HasValue)
            {
                string teaser = next.Value.WinsToGo == 1 ? PlaytestText.T("home.level_to_reward") : PlaytestText.F("home.levels_to_reward", next.Value.WinsToGo);
                Teaser(p, r.Teaser, teaser,PrimaryActionDesign.FilledLeaves(meta.Milestones.Table,next.Value.Level,next.Value.WinsToGo));
            }

            // The bottom menu, Home in its medallion, the locked places with their padlocks (FR-030).
            Kit.BottomNav(p, Nav(p, NavPlace.Home), look, app.Navigate);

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
        }

        /// <summary>
        /// Whether Home shows a promo scene (spec 005 FR-032): No Ads from level 1 while Remove Ads is not owned (never
        /// bought in the playtest); the Daily Reward from its unlock (L7,
        /// <see cref="Client.Meta.DailyReward.DailyRewardService.IsUnlocked"/>), idling once today's reward is claimed.
        /// </summary>
        public static bool ShowsPromo(DesignApp app, PromoScene scene) =>
            scene == PromoScene.NoAds ? !app.Meta.Save.Purchases.RemoveAds : app.Meta.DailyReward.IsUnlocked;

        /// <summary>
        /// Home's promo scenes in their boxes (<see cref="ReferenceHomeRegions.Promo"/>), each a touch target that presses
        /// as a whole: No Ads opens the Remove Ads card at every level (<see cref="Overlay.RemoveAds"/>; the Store keeps its
        /// own row), the Daily Reward its card (<see cref="DesignApp.OpenDailyReward"/>). No Ads always calls for attention, the
        /// Daily Reward while a step can be claimed, and wears the "!" until its card is opened that day (spec 005 FR-050).
        /// Returns whether a scene moves (its pictures are embedded, or the "!" pulses).
        /// </summary>
        private static bool Promos(IPainter p, ReferenceHomeRegions r, DesignApp app)
        {
            bool moving = false;
            foreach (PromoScene scene in new[] { PromoScene.NoAds, PromoScene.Daily })
            {
                if (!ShowsPromo(app, scene))
                {
                    continue;
                }

                Box box = r.Promo(scene);
                bool calling = scene == PromoScene.NoAds || app.Meta.DailyReward.CanClaim;
                Action open = scene == PromoScene.NoAds ? () => app.OpenOverlay(Overlay.RemoveAds) : app.OpenDailyReward;
                float press = HomePromo.PressScale(p.Pressed(box), p.Released(box));
                Box disc = HomePromo.BadgeDisc(box);
                p.PushSquash(press, press, disc.CenterX, disc.CenterY);
                moving |= PromoBadge(p, scene, box, app.PromoSeconds, calling);

                if (scene == PromoScene.Daily && (app.Meta.DailyReward.ShowsBadge || !app.Meta.DailyReward.CanClaim))
                {
                    PromoSeal(p, HomePromo.BadgeSeal(disc), !app.Meta.DailyReward.CanClaim);
                }

                p.PopTransform();
                p.Hit(Kit.Touch(p, box), open);
            }

            return moving;
        }

        /// <summary>
        /// Home's floating button for a promo scene (the owner, 2026-10-31, as the reference game's): the one-colour round badge
        /// in its gentle outline (<see cref="HomePromo.BadgeDisc"/>), the scene's props on it, a little out over the outline
        /// (<see cref="HomePromo.BadgeLayers"/>), and the label on the pill over its bottom edge. Returns whether it moves.
        /// </summary>
        public static bool PromoBadge(IPainter p, PromoScene scene, Box box, float seconds, bool calling)
        {
            p.Mark(HomePromo.Slot(scene));
            Box disc = HomePromo.BadgeDisc(box);
            BadgeDisc(p, disc);
            bool moving = false;
            if (HasPromoPictures(p, scene))
            {
                foreach (PromoLayer layer in HomePromo.BadgeLayers(scene, box, seconds, calling))
                {
                    if (layer.Alpha <= 0f)
                    {
                        continue;
                    }

                    p.PushAlpha(layer.Alpha);
                    p.PushRotate(layer.Rotation, layer.X, layer.Y);
                    p.PushSquash(layer.ScaleX, layer.ScaleY, layer.X, layer.Y);
                    p.Sprite(PainterBase.DecorPrefix + layer.Picture, layer.Box);
                    p.PopTransform();
                    p.PopTransform();
                    p.PopAlpha();
                }

                moving = true;
            }

            BadgeLabel(p, disc, PlaytestText.T(HomePromo.LabelKey(scene)));
            return moving;
        }

        /// <summary>A floating button's round badge (<c>ui.promo.badge</c>, <see cref="UiRaster.PromoBadge"/>).</summary>
        private static void BadgeDisc(IPainter p, Box disc)
        {
            p.Mark("ui.promo.badge");
            p.Picture("ui.promo.badge", disc, (w, h) => UiRaster.PromoBadge(Math.Min(w, h), C.PromoBadge, HomePromo.BadgeRingShare));
        }

        /// <summary>A floating button's label on its pill (<c>ui.promo.badge_label</c>), in white.</summary>
        private static void BadgeLabel(IPainter p, Box disc, string label)
        {
            p.Mark("ui.promo.badge_label");
            Box pill = HomePromo.BadgePill(disc);
            float ring = Math.Max(1f, disc.Width * HomePromo.BadgeRingShare);
            p.Picture("ui.promo.badge_label/" + (int)Math.Round(ring), pill, (w, h) => UiRaster.PromoBadgePill(w, h, C.PromoBadgeLabel, ring));
            float scale = pill.Height * HomePromo.BadgeLabelShare / p.U(HomePromo.LabelStyle.Size);
            p.Text(label, pill.CenterX, pill.CenterY, HomePromo.LabelStyle, Rgba.White, pill.Width * 0.86f, scale, TextLook.Plain(Rgba.White));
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
            // The Scene Album (spec 007): open from L27; its "!" while a reveal or a reward is new.
            return look with { Collection = look.Collection || meta.CurrentLevel >= BottomNav.CollectionLevel, AlbumNews = meta.Album.HasNews };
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
                Kit.Touch(p, r.Teaser),
                new Box(r.Safe.Left, r.NavTop, r.Safe.Right, r.Safe.Bottom),
            };
            if (look.DailyChallenge)
            {
                boxes.Add(Kit.Touch(p, r.Daily));
            }

            foreach (PromoScene scene in new[] { PromoScene.NoAds, PromoScene.Daily })
            {
                if (ShowsPromo(app, scene))
                {
                    boxes.Add(Kit.Touch(p, r.Promo(scene)));
                }
            }

            return boxes;
        }

        /// <summary>
        /// The largest part of <paramref name="box"/> clear of every obstacle: for each one it overlaps, the larger of the
        /// parts left of, right of, above and below it.
        /// </summary>
        private static Box Clear(Box box, IReadOnlyList<Box> obstacles)
        {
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
                    if (part.Width * part.Height > best.Width * best.Height)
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
        /// The cream side button of the unlocked Daily Challenge (§6.4), the right column's first: the sun. The Store,
        /// the Wardrobe, the Collection and the rank are the bottom menu's places since the owner's request of 2026-10-04
        /// (FR-030).
        /// </summary>
        private static void SideButtons(IPainter p, ReferenceHomeRegions r, HomeLook look, DesignApp app)
        {
            for (int i = 0; i < app.Events.Count; i++)
            {
                // The event bubbles (the owner, 2026-12-09 / 2026-12-10): empty round badges as the Daily Challenge's, one a
                // sheet of the owner's pictures, in a row across the sky; a tap opens the set's first level, browsed with ‹ ›.
                EventPack pack = app.Events[i];
                Box box = EventBubble(r, i, app.Events.Count);
                float depth = Kit.Press(p, box, true);
                Kit.Squash(p, box, depth);
                Box disc = HomePromo.ChallengeDisc(box);
                BadgeDisc(p, disc);
                BadgeLabel(p, disc, PlaytestText.T(pack.TitleKey));
                p.PopTransform();
                p.Hit(Kit.Touch(p, box), () => app.OpenEvent(pack, 1));
            }

            if (look.DailyChallenge)
            {
                // A floating button as the promo scenes' (the owner, 2026-10-31): the board on the round badge, its label on the pill.
                float depth = Kit.Press(p, r.Daily, true);
                Kit.Squash(p, r.Daily, depth);
                Box disc = HomePromo.ChallengeDisc(r.Daily);
                BadgeDisc(p, disc);
                p.Mark("ui.sun");
                if (p.HasSprite(PainterBase.DecorPrefix + HomePromo.ChallengePicture))
                {
                    p.Sprite(PainterBase.DecorPrefix + HomePromo.ChallengePicture, HomePromo.BadgeChallenge(disc));
                }
                else
                {
                    Kit.RaisedGlyph(p, "ui.sun", disc.Inset(disc.Width * 0.2f), C.GardenFlowerCenter);
                }

                BadgeLabel(p, disc, PlaytestText.T("daily.short"));
                p.PopTransform();
                p.Hit(Kit.Touch(p, r.Daily), () => app.OpenOverlay(Overlay.DailyChallenge));
            }
        }

        /// <summary>
        /// Event bubble <paramref name="index"/> of <paramref name="count"/>: a side button's size, in one row across the sky
        /// between the header and the promo scenes, centred, 0.2 W apart (the owner's packs, 2026-12-10).
        /// </summary>
        public static Box EventBubble(ReferenceHomeRegions r, int index, int count)
        {
            float size = r.W * ReferenceHomeRegions.SideButtonShare;
            float bottom = Math.Min(r.NoAds.Top, r.DailyReward.Top);
            float band = bottom - r.Header.Bottom;
            float cy = ((r.Header.Bottom + bottom) / 2f) - (0.1f * size);
            if (band < 1.4f * size)
            {
                // A short screen (16:9): the row shrinks into the sky between the header and the promo scenes.
                size = Math.Max(band * 0.8f, 0.6f * size);
                cy = r.Header.Bottom + (band / 2f);
            }
            float cx = r.Safe.CenterX + ((index - ((count - 1) / 2f)) * r.W * 0.2f);
            return Box.FromCenter(cx, cy, size, size);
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
