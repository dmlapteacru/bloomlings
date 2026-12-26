using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>The profile's pieces (spec 005 FR-037): the rounded-square avatar in its wood rim or its frame, and its badge.</summary>
    public static partial class Kit
    {
        /// <summary>
        /// The profile avatar (Home's header, the profile page, the edit card; Unity's <c>ProfileAvatar</c>) on
        /// <see cref="AvatarLook"/> (the owner, 2026-10-06: the picture fills the avatar, a rounded square, and its border is
        /// one: the light wood rim by default, or the chosen frame in its place): with no <paramref name="frame"/>, the wood
        /// plate (<see cref="RaisedPlate"/>, spec 005 FR-044) round the picture filling the rounded square inside it; with one, the picture a little
        /// larger and the frame over its edge (one of the owner's frames, <see cref="ProfileFrameMotion"/>, or the plain tinted
        /// band); a thin <c>wood.line</c> ring on the picture's edge, and the profile badge at the lower left (0.36 of the side).
        /// On a page (<paramref name="sceneFrame"/>: Home, the profile, a leaderboard row) an avatar with no frame wears the
        /// standard one (<see cref="ProfileFrameMotion.Default"/>; the owner's standard frames of 2026-12-18 replaced the old
        /// free ones and the illustrated wooden frame). With <paramref name="action"/> it presses like an icon button and a tap
        /// runs it. With <paramref name="badgeCorner"/> the badge sits at the frame's lower right instead (Edit profile's preview).
        /// </summary>
        public static void Avatar(IPainter p, Box box, AvatarItem avatar, CosmeticItem? frame, CosmeticItem? badge, Action? action, bool sceneFrame=false, bool badgeCorner=false)
        {
            OwnerFrame? owner = frame != null ? ProfileFrameMotion.Of(frame.Shape) : sceneFrame ? ProfileFrameMotion.Default : null;
            if (owner != null && p.HasSprite(PainterBase.DecorPrefix + owner.Picture))
            {
                OwnerFramedAvatar(p, box, avatar, owner, badge, action, badgeCorner);
                return;
            }

            p.Mark("ui.button.round");
            float depth = Press(p, box, action != null);
            Squash(p, box, depth);
            float dark = 0.08f * Math.Max(0f, Math.Min(1f, depth));
            bool framed = frame != null || sceneFrame;
            if (!framed)
            {
                RaisedPlate(p, AvatarLook.Rim(box));
            }

            Box disc = AvatarLook.Disc(box, framed);
            float radius = AvatarLook.DiscRadius(box, framed);
            float ring = AvatarLook.Ring(disc, p.U(2f));
            p.FillRound(disc, radius, C.WoodLine);
            AvatarPicture(p, AvatarLook.Picture(disc, ring), avatar, ring: false, radius: radius - ring);
            if (dark > 0f)
            {
                // Pressed, the picture darkens as the icon buttons' faces do.
                p.FillRound(disc, radius, C.GardenShadow.WithAlpha(dark));
            }

            if (frame != null)
            {
                Frame(p, box, frame);
            }

            if (badge != null)
            {
                ProfileGamePainter.Badge(p, badgeCorner ? AvatarLook.BadgeCorner(box) : AvatarLook.Badge(box), badge);
            }

            p.PopTransform();
            if (action != null)
            {
                p.Hit(Touch(p, box), action);
            }
        }

        /// <summary>
        /// A profile frame in place of an avatar's wood rim that is not one of the owner's (a milestone frame): its picture
        /// where the shop has one, else the plain <c>cosmetic.frame</c> rounded-square band in its tint
        /// (<see cref="AvatarLook.ShapeFrame"/>).
        /// </summary>
        public static void Frame(IPainter p, Box avatar, CosmeticItem frame)
        {
            string? asset=ProfileGameDesign.FrameAsset(frame.Id)??ShopCatalogDesign.Accessory(frame.Id);
            if(asset!=null&&p.HasSprite(asset)){p.Mark("cosmetic.frame");p.Sprite(asset,AvatarLook.Frame(avatar));return;}
            p.Shape("cosmetic.frame", AvatarLook.ShapeFrame(avatar), Visuals.Tint(frame));
        }

        /// <summary>
        /// An avatar's picture filling the rounded square <paramref name="picture"/> (its corners <paramref name="radius"/>,
        /// by default <see cref="AvatarLook.Radius"/>; the owner's <c>Avatars/{picture}.jpg</c>, clipped to it), or, while it is
        /// missing, the avatar's family hero on the soft green middle Home's avatar had
        /// before; with <paramref name="ring"/>, a thin <c>cream.line</c> ring over its edge (the leaderboard's portrait,
        /// whose disc has no ring of its own).
        /// </summary>
        public static void AvatarPicture(IPainter p, Box picture, AvatarItem avatar, bool ring = true, float? radius = null)
        {
            p.Mark(OwnerPictures.AvatarSlot);
            string name = PainterBase.AvatarPrefix + avatar.Picture;
            float r = radius ?? AvatarLook.Radius(picture);
            if (p.HasSprite(name))
            {
                p.PushClipRound(picture, r);
                AvatarArt(p, picture, avatar);
                p.PopClip();
            }
            else
            {
                p.FillRoundGradient(picture, r, GardenLook.Green.Top.Mix(C.CreamTop, 0.6f), GardenLook.Green.Face.Mix(C.CreamTop, 0.45f));
                Visuals.Hero(p, AvatarLook.Hero(picture), avatar.Family);
            }

            if (ring)
            {
                p.StrokeRound(picture, r, Math.Max(1f, p.U(DesignTokens.Garden.OutlineWidth)), C.CreamLine);
            }
        }

        /// <summary>The last frame each animated avatar showed, kept on the page while the next one decodes.</summary>
        private static readonly Dictionary<string, string> s_avatarShown = new Dictionary<string, string>(StringComparer.Ordinal);

        /// <summary>
        /// Whether the frame being drawn shows something that moves on its own clock: an animated avatar (resting or
        /// playing) or one of the owner's moving frames. <see cref="DesignApp.Draw"/> clears it before each frame, and the
        /// host keeps drawing while it is set (<see cref="DesignApp.NeedsFrames"/>), at the calm rate, so the motion runs
        /// on every page that shows it without a tap (the owner's word of 2026-12-17: "they stall, as if I had to tap").
        /// </summary>
        public static bool MotionDrawn { get; set; }

        /// <summary>
        /// Set while a page draws itself unseen for its pictures (<see cref="IPictureWarmer.Warm"/>): a moving frame then draws every moment of its
        /// loop, so a picture it shows only now and then (a paw print, a drop) is made with the rest.
        /// </summary>
        public static bool EveryMoment { get; set; }

        /// <summary>How many frames ahead an animated avatar asks for while it plays or is about to.</summary>
        private const int AvatarFramesAhead = 4;

        /// <summary>
        /// An avatar's picture in <paramref name="picture"/> (no clip): its still (<c>Avatars/{picture}.jpg</c>) and, for an
        /// animated one (the owner's loops of 2026-12-18), over it the loop's frame of the interface's clock
        /// (<see cref="AvatarItem.MotionFrame"/>: a play, then a rest on the still), the frames due and the next few asked
        /// for without holding the phone's frame; a frame not decoded yet leaves the last one shown, or the still.
        /// </summary>
        private static void AvatarArt(IPainter p, Box picture, AvatarItem avatar)
        {
            p.Sprite(PainterBase.AvatarPrefix + avatar.Picture, picture);
            if (!avatar.Animated)
            {
                return;
            }

            MotionDrawn = true;
            for (int ahead = 1; ahead <= AvatarFramesAhead; ahead++)
            {
                string? next = avatar.MotionFrame(p.Now + (ahead / (float)AvatarItem.MotionFps));
                if (next != null)
                {
                    string name = PainterBase.HeroMotionPrefix + next;
                    Transient(p, () => p.SpriteSize(name));
                }
            }

            string? frame = avatar.MotionFrame(p.Now);
            if (frame == null)
            {
                // Resting: the still is the loop's first frame.
                s_avatarShown.Remove(avatar.Id);
                return;
            }

            string want = PainterBase.HeroMotionPrefix + frame;
            bool ready = false;
            Transient(p, () => ready = p.SpriteSize(want) != null);
            if (ready)
            {
                s_avatarShown[avatar.Id] = want;
                p.Sprite(want, picture);
            }
            else if (s_avatarShown.TryGetValue(avatar.Id, out string? shown))
            {
                bool kept = false;
                Transient(p, () => kept = p.SpriteSize(shown) != null);
                if (kept)
                {
                    p.Sprite(shown, picture);
                }
            }
        }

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

        /// <summary>
        /// The avatar in one of the owner's frame pictures (2026-12-18, <see cref="ProfileFrameMotion"/>): the picture laid so
        /// its portrait square is the framed avatar's disc (<see cref="AvatarLook.Disc"/>), the avatar filling that square
        /// clipped to the frame's own rounded rectangle, the frame over it (never clipped) with its motion on the interface's
        /// clock, the badge at the lower left; it presses and taps as <see cref="Avatar"/>.
        /// </summary>
        private static void OwnerFramedAvatar(IPainter p, Box box, AvatarItem avatar, OwnerFrame frame, CosmeticItem? badge, Action? action, bool badgeCorner = false)
        {
            p.Mark("ui.button.round");
            float depth = Press(p, box, action != null);
            Squash(p, box, depth);
            Box canvas = ProfileFrameMotion.CanvasBox(frame, AvatarLook.Disc(box, framed: true));
            Box portrait = ProfileFrameMotion.Portrait(frame, canvas);
            var (clip, radius) = ProfileFrameMotion.Clip(frame, canvas);
            p.Mark(OwnerPictures.AvatarSlot);
            p.PushClipRound(clip, radius);
            if (p.HasSprite(PainterBase.AvatarPrefix + avatar.Picture))
            {
                AvatarArt(p, portrait, avatar);
            }
            else
            {
                p.FillRoundGradient(clip, radius, GardenLook.Green.Top.Mix(C.CreamTop, 0.6f), GardenLook.Green.Face.Mix(C.CreamTop, 0.45f));
                Visuals.Hero(p, AvatarLook.Hero(portrait), avatar.Family);
            }

            float dark = 0.08f * Math.Max(0f, Math.Min(1f, depth));
            if (dark > 0f)
            {
                p.FillRect(clip, C.GardenShadow.WithAlpha(dark));
            }

            p.PopClip();
            for (float t = 0f; EveryMoment && t < frame.LoopSeconds; t += 0.2f)
            {
                OwnerFrameMotion(p, frame, canvas, t);
            }

            OwnerFrameMotion(p, frame, canvas, ProfileFrameMotion.Time(frame, p.Now));
            if (badge != null)
            {
                ProfileGamePainter.Badge(p, badgeCorner ? AvatarLook.BadgeCorner(box) : AvatarLook.Badge(box), badge);
            }

            p.PopTransform();
            if (action != null)
            {
                p.Hit(Touch(p, box), action);
            }
        }

        /// <summary>
        /// One of the owner's frames at loop time <paramref name="t"/> in <paramref name="canvas"/> (his notes of 2026-12-18):
        /// Royal Hearts with its shine (made at half the size, one picture a step of its sweep), its ruby's glow (one picture,
        /// faded by the pulse) and its sparkles (one star picture, scaled and faded); Egg Trail with its ears bent sideways in
        /// thin rows of the picture and its paw prints (one print and one shadow picture, turned, scaled and faded); Morning Dew
        /// and Spring Breeze with their one keyed particle, a dew drop or a petal (one picture each, turned, scaled and faded).
        /// </summary>
        public static void OwnerFrameMotion(IPainter p, OwnerFrame frame, Box canvas, float t)
        {
            string sprite = PainterBase.DecorPrefix + frame.Picture;
            p.Mark(ProfileFrameMotion.Slot(frame));
            if (frame.Still)
            {
                p.Sprite(sprite, canvas);
                return;
            }

            MotionDrawn = true;
            float k = canvas.Width / ProfileFrameMotion.Canvas;
            if (frame == ProfileFrameMotion.RoyalHearts)
            {
                p.Sprite(sprite, canvas);
                (byte[] Alpha, int Width, int Height)? alpha = p.SpriteAlpha(sprite);
                int step = ProfileFrameMotion.ShineStep(t);
                if (step >= 0 && alpha is (byte[] a, int aw, int ah))
                {
                    var half = new Box(canvas.Left, canvas.Top, canvas.Left + (canvas.Width / 2f), canvas.Top + (canvas.Height / 2f));
                    float x = ProfileFrameMotion.ShineXOfStep(step);
                    p.PushTransform(0f, 0f, 2f, canvas.Left, canvas.Top);
                    p.Picture("frame.royal.shine." + step, half, (w, h) => ProfileFrameMotion.ShineOverlay(a, aw, ah, w, h, x));
                    p.PopTransform();
                }

                float pulse = ProfileFrameMotion.GlowPulse(t);
                if (pulse > 0.02f && alpha is (byte[] ga, int gw, int gh))
                {
                    var g = ProfileFrameMotion.GlowBox;
                    p.PushAlpha(pulse);
                    p.Picture("frame.royal.glow", ProfileFrameMotion.Map(canvas, g.X, g.Y, g.W, g.H), (w, h) => ProfileFrameMotion.GlowOverlay(ga, gw, gh, w, h));
                    p.PopAlpha();
                }

                var (hw, hh) = ProfileFrameMotion.StarHalf;
                foreach (FrameSparkle sparkle in ProfileFrameMotion.Sparkles(t))
                {
                    Box star = ProfileFrameMotion.Map(canvas, sparkle.X - hw, sparkle.Y - hh, 2f * hw, 2f * hh);
                    p.PushAlpha(sparkle.Strength);
                    p.PushTransform(0f, 0f, sparkle.Strength, star.CenterX, star.CenterY);
                    p.Picture("frame.sparkle", star, (w, h) => ProfileFrameMotion.Star(w, h));
                    p.PopTransform();
                    p.PopAlpha();
                }

                return;
            }

            if (frame.Particle != null)
            {
                p.Sprite(sprite, canvas);
                FrameParticle particle = frame.Particle;
                if (ProfileFrameMotion.ParticleAt(particle, t) is FrameParticleState at && at.Opacity > 0.004f && at.Scale > 0.004f)
                {
                    Box box = ProfileFrameMotion.Map(canvas, at.X - particle.HalfWidth, at.Y - particle.HalfHeight, 2f * particle.HalfWidth, 2f * particle.HalfHeight);
                    p.PushAlpha(at.Opacity);
                    p.PushTransform(0f, 0f, at.Scale, box.CenterX, box.CenterY);
                    p.PushRotate(at.Angle, box.CenterX, box.CenterY);
                    p.Picture(particle.PictureKey, box, (w, h) => ProfileFrameMotion.ParticlePicture(particle, w, h));
                    p.PopTransform();
                    p.PopTransform();
                    p.PopAlpha();
                }

                return;
            }

            float d = ProfileFrameMotion.EarOffset(t);
            if (Math.Abs(d) < 0.3f || !(p.SpriteSize(sprite) is (int sw, int sh)))
            {
                p.Sprite(sprite, canvas);
            }
            else
            {
                // The picture below the ears' box and right of it as it is, the ears' box in rows, each moved by its share.
                float s = sw / ProfileFrameMotion.Canvas, ew = ProfileFrameMotion.EarsWidth, eh = ProfileFrameMotion.EarsHeight;
                p.SpritePart(sprite, new Box(0f, eh * s, sw, sh), ProfileFrameMotion.Map(canvas, 0f, eh, ProfileFrameMotion.Canvas, ProfileFrameMotion.Canvas - eh));
                p.SpritePart(sprite, new Box(ew * s, 0f, sw, eh * s), ProfileFrameMotion.Map(canvas, ew, 0f, ProfileFrameMotion.Canvas - ew, eh));
                const int Rows = 33;
                float row = eh / Rows;
                for (int i = 0; i < Rows; i++)
                {
                    float y = i * row;
                    float dx = d * ProfileFrameMotion.EarWeight(y + (row / 2f));
                    float rowEnd = Math.Min(eh, y + row + 0.75f);
                    p.SpritePart(sprite, new Box(0f, y * s, ew * s, rowEnd * s), ProfileFrameMotion.Map(canvas, dx, y, ew, rowEnd - y));
                }
            }

            float half2 = ProfileFrameMotion.PawHalf;
            foreach (FramePaw paw in ProfileFrameMotion.Paws(t))
            {
                Box print = ProfileFrameMotion.Map(canvas, paw.X - half2, paw.Y - half2, 2f * half2, 2f * half2);
                float drop = ProfileFrameMotion.PawShadowDrop * paw.Scale * k;
                p.PushAlpha(paw.Opacity);
                p.PushTransform(0f, drop, paw.Scale, print.CenterX, print.CenterY);
                p.PushRotate(paw.Angle, print.CenterX, print.CenterY);
                p.Picture("frame.paw.shadow", print, (w, h) => ProfileFrameMotion.Paw(Math.Min(w, h), C.FramePawShadow));
                p.PopTransform();
                p.PopTransform();
                p.PushTransform(0f, 0f, paw.Scale, print.CenterX, print.CenterY);
                p.PushRotate(paw.Angle, print.CenterX, print.CenterY);
                p.Picture("frame.paw", print, (w, h) => ProfileFrameMotion.Paw(Math.Min(w, h), C.FramePaw));
                p.PopTransform();
                p.PopTransform();
                p.PopAlpha();
            }
        }
    }
}
