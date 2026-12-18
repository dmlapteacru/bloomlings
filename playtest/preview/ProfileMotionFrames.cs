using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Playtest.Design;
using SkiaSharp;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The owner's animated avatars and animated profile frames of 2026-12-18 (frames 571–575): the edit card's avatars with
    /// the four animated ones after the free defaults, Sprig the heart king in Royal Hearts on the profile page at a sparkle,
    /// Royal Hearts' shine crossing on Home's avatar, Twig the egg detective in Bunny Trail with the paw prints on the top
    /// edge, and the Frame tab with both frames; <c>--profile-motion</c> writes a video of both frames' loops.
    /// </summary>
    public static partial class Fixtures
    {
        public static IEnumerable<Fixture> ProfileMotion(ContentSet content)
        {
            DesignApp App(string data, string avatar, string? frame)
            {
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 44);
                CloseAll(app);
                app.Meta.Profile.Choose(avatar);
                if (frame != null)
                {
                    app.Meta.Wardrobe.Show(frame);
                }

                return app;
            }

            // Runs until the frame's loop is at <paramref name="at"/> seconds.
            void RunToLoop(DesignApp app, SkiaPainter p, float loop, float at)
            {
                float wait = ((at - (p.Now % loop)) + (2f * loop)) % loop;
                Run(app, p, wait < 0.05f ? loop : wait);
            }

            // Runs until the frame's loop is at <paramref name="at"/> seconds and <paramref name="also"/> holds then.
            void RunToLoopWith(DesignApp app, SkiaPainter p, float loop, float at, Func<float, bool> also)
            {
                float wait = ((at - (p.Now % loop)) + (2f * loop)) % loop;
                for (int k = 0; k < 12; k++)
                {
                    float t = p.Now + Math.Max(wait, 0.05f) + (k * loop);
                    if (also(t))
                    {
                        Run(app, p, t - p.Now);
                        return;
                    }
                }

                throw new InvalidOperationException("no such moment");
            }

            // Where an animated avatar is in its turn (a play, then a rest on its still).
            float Turn(AvatarItem avatar, float now) => (((now + avatar.MotionPhase) % avatar.MotionCycleSeconds) + avatar.MotionCycleSeconds) % avatar.MotionCycleSeconds;

            // Runs until an animated avatar is at <paramref name="at"/> seconds of its turn.
            void RunToTurn(DesignApp app, SkiaPainter p, AvatarItem avatar, float at)
            {
                float wait = ((at - Turn(avatar, p.Now)) + (2f * avatar.MotionCycleSeconds)) % avatar.MotionCycleSeconds;
                Run(app, p, wait < 0.05f ? avatar.MotionCycleSeconds : wait);
            }

            bool Playing(AvatarItem avatar, float now) => Turn(avatar, now) is > 0.4f and < 2.6f;

            string Frame(AvatarItem avatar, SkiaPainter p) => PainterBase.HeroMotionPrefix + avatar.MotionFrame(p.Now);

            yield return new Fixture(571, "profile-motion-avatars", "The edit card's avatars: the free four, then the owner's four animated ones (Bloom's golden egg, Twig the egg detective, Bloom the heart princess, Sprig the heart king), each playing its 3 s loop in its own turn every 5 s; Bloom's golden egg picked, mid-play", (p, data) =>
            {
                DesignApp app = App(data, AvatarCatalog.DefaultId, null);
                Run(app, p, 0.1f);
                app.OpenProfile();
                Run(app, p, 0.2f);
                Tap(p, ScreenLayout.ReferenceProfile(p.Width, p.Height, p.Insets).Avatar);
                Run(app, p, 0.4f);
                Expect(app.IsOpen(Overlay.ProfileEdit) && app.ProfileEditor!.Tab == ProfileTab.Avatar, "the card on Avatar");
                PickProfileCell(app, p, 4);
                Run(app, p, 0.6f);
                Expect(app.ProfileEditor!.Avatar.Id == "avatar.bloom_golden_egg_motion", "the golden egg picked, free");
                List<AvatarItem> animated = AvatarCatalog.All.Where(a => a.Animated).ToList();
                RunToTurn(app, p, animated[0], 1.5f);
                Expect(p.DrawnSprites.Contains(Frame(animated[0], p)), "the golden egg plays on the interface's clock");
                Expect(animated.Select(a => a.MotionPhase).Distinct().Count() == animated.Count, "each in its own turn, not all at once");
                Expect(app.NeedsFrames && app.Calm, "the card keeps drawing, at the calm rate, with no tap");
            });

            yield return new Fixture(572, "profile-motion-royal", "The profile page: Sprig the heart king in Royal Hearts at 1.46 s of its loop, the sparkle on the crown's ruby and the ruby's glow rising; the portrait clipped to the frame's own opening", (p, data) =>
            {
                DesignApp app = App(data, "avatar.sprig_heart_king_motion", "frame.royal_hearts");
                Run(app, p, 0.1f);
                app.OpenProfile();
                AvatarItem king = AvatarCatalog.Get("avatar.sprig_heart_king_motion")!;
                RunToLoopWith(app, p, 6f, 1.46f, t => Playing(king, t));
                Expect(p.Slots.Contains("cosmetic.frame.royal_hearts") && p.DrawnSprites.Contains(PainterBase.DecorPrefix + "frame-royal-hearts"), "the owner's frame");
                Expect(app.NeedsFrames && app.Calm, "the profile page keeps drawing, at the calm rate, with no tap");
                Expect(ProfileFrameMotion.Sparkles(ProfileFrameMotion.Time(ProfileFrameMotion.RoyalHearts, p.Now)).Any(s => s.X == 604f && s.Strength > 0.9f), "the crown's sparkle at its peak");
                Expect(p.DrawnSprites.Any(n => n.StartsWith(PainterBase.HeroMotionPrefix + "avatar-sprig_heart_king_motion-", StringComparison.Ordinal)), "the king's loop in it");
            });

            yield return new Fixture(573, "profile-motion-shine", "Home's avatar in Royal Hearts at 0.65 s: the shine crossing the frame's middle, the face under it unchanged", (p, data) =>
            {
                DesignApp app = App(data, "avatar.bloom_heart_princess_motion", "frame.royal_hearts");
                RunToLoop(app, p, 6f, 0.65f);
                Expect(ProfileFrameMotion.ShineStep(ProfileFrameMotion.Time(ProfileFrameMotion.RoyalHearts, p.Now)) >= 0, "the shine on its way");
                Expect(p.Slots.Contains("cosmetic.frame.royal_hearts"), "the frame on Home's avatar");
            });

            yield return new Fixture(574, "profile-motion-egg", "The profile page: Twig the egg detective in Bunny Trail at 2.43 s of its loop, paw prints running along the top edge (the ears twitched at the loop's start)", (p, data) =>
            {
                DesignApp app = App(data, "avatar.twig_egg_detective_motion", "frame.egg_trail");
                Run(app, p, 0.1f);
                app.OpenProfile();
                RunToLoop(app, p, 8f, 2.43f);
                float t = ProfileFrameMotion.Time(ProfileFrameMotion.EggTrail, p.Now);
                Expect(ProfileFrameMotion.Paws(t).Count() >= 2 && ProfileFrameMotion.Paws(t).All(w => w.Y < 260f), "several prints on the top edge");
                Expect(p.Slots.Contains("cosmetic.frame.egg_trail") && p.DrawnSprites.Contains(PainterBase.DecorPrefix + "frame-egg-trail"), "the owner's frame");
            });

            yield return new Fixture(575, "profile-motion-frames", "The edit card's Frame tab: the owner's four standard frames, then Royal Hearts and Bunny Trail, each moving on the avatar; Royal Hearts picked", (p, data) =>
            {
                DesignApp app = App(data, "avatar.bloom_heart_princess_motion", null);
                Run(app, p, 0.1f);
                app.OpenProfile();
                Run(app, p, 0.1f);
                app.OpenProfileEdit(ProfileTab.Frame);
                Run(app, p, 0.3f);
                int royal = app.ProfileEditor!.Owned(Client.Meta.Wardrobe.CosmeticKind.Frame).ToList().FindIndex(i => i.Id == "frame.royal_hearts");
                Expect(royal == 4, "after the owner's four standard frames");
                PickProfileCell(app, p, royal, frames: true);
                RunToLoop(app, p, 6f, 1.46f);
                Expect(app.ProfileEditor.FrameId == "frame.royal_hearts", "Royal Hearts picked");
                Expect(p.Slots.Contains("cosmetic.frame.royal_hearts") && app.ProfileEditor.Owned(Client.Meta.Wardrobe.CosmeticKind.Frame).Any(i => i.Id == "frame.egg_trail"), "Royal Hearts on its card and on the preview, Bunny Trail next");
            });

            yield return new Fixture(576, "profile-motion-rest", "The profile page between two plays: Bloom's golden egg rests on its still (the loop's first frame) for 2 s, the page still drawing, then plays again by itself", (p, data) =>
            {
                AvatarItem egg = AvatarCatalog.Get("avatar.bloom_golden_egg_motion")!;
                DesignApp app = App(data, egg.Id, null);
                Run(app, p, 0.1f);
                app.OpenProfile();
                RunToTurn(app, p, egg, 2.6f);
                Expect(p.DrawnSprites.Any(n => n.StartsWith(PainterBase.HeroMotionPrefix + "avatar-" + egg.Picture + "-", StringComparison.Ordinal)), "near the end of its play");
                RunToTurn(app, p, egg, egg.MotionLoopSeconds + 1f);
                p.DrawnSprites.Clear();
                Run(app, p, 1f / 30f);
                Expect(egg.MotionFrame(p.Now) == null && !p.DrawnSprites.Any(n => n.StartsWith(PainterBase.HeroMotionPrefix + "avatar-", StringComparison.Ordinal)), "resting on its still");
                Expect(app.NeedsFrames, "the page keeps drawing through the rest");
                RunToTurn(app, p, egg, 0.8f);
                Expect(p.DrawnSprites.Contains(Frame(egg, p)), "playing again by itself, 5 s after the last start");
            });

            yield return new Fixture(577, "profile-motion-dew", "The profile page: Drop with his sprout in Morning Dew at 2.35 s of its loop, the dew drop at the top left leaf's tip, about to fall to the vine", (p, data) =>
            {
                DesignApp app = App(data, "avatar.drop_earth_sprout_motion", "frame.earth_day");
                Run(app, p, 0.1f);
                app.OpenProfile();
                RunToLoop(app, p, 8f, 2.35f);
                Expect(p.Slots.Contains("cosmetic.frame.earth_day") && p.DrawnSprites.Contains(PainterBase.DecorPrefix + "frame-earth-day"), "the owner's frame");
                Expect(ProfileFrameMotion.ParticleAt(ProfileFrameMotion.Dew, ProfileFrameMotion.Time(ProfileFrameMotion.MorningDew, p.Now)) is FrameParticleState d && d.X < 140f && d.Opacity > 0.9f, "the drop at the leaf's tip");
                Expect(app.NeedsFrames && app.Calm, "the page keeps drawing, at the calm rate, with no tap");
            });

            yield return new Fixture(578, "profile-motion-petal", "The profile page: Sprig with his bouquet in Spring Breeze at 2.8 s of its loop, the petal spinning along the top edge", (p, data) =>
            {
                DesignApp app = App(data, "avatar.sprig_bouquet_motion", "frame.march_8");
                Run(app, p, 0.1f);
                app.OpenProfile();
                RunToLoop(app, p, 8f, 2.8f);
                Expect(p.Slots.Contains("cosmetic.frame.march_8") && p.DrawnSprites.Contains(PainterBase.DecorPrefix + "frame-march-8"), "the owner's frame");
                Expect(ProfileFrameMotion.ParticleAt(ProfileFrameMotion.Petal, ProfileFrameMotion.Time(ProfileFrameMotion.SpringBreeze, p.Now)) is FrameParticleState s && s.Y < 234f && s.Opacity > 0.8f, "the petal on the top edge");
            });

            yield return new Fixture(579, "profile-motion-frames-2", "The edit card's Frame tab scrolled to its end: Royal Hearts, Bunny Trail, Morning Dew and Spring Breeze, each moving on the avatar; Spring Breeze picked", (p, data) =>
            {
                DesignApp app = App(data, "avatar.drop_earth_sprout_motion", null);
                Run(app, p, 0.1f);
                app.OpenProfile();
                Run(app, p, 0.1f);
                app.OpenProfileEdit(ProfileTab.Frame);
                Run(app, p, 0.3f);
                List<string> owned = app.ProfileEditor!.Owned(Client.Meta.Wardrobe.CosmeticKind.Frame).Select(i => i.Id).ToList();
                int breeze = owned.IndexOf("frame.march_8");
                Expect(owned.IndexOf("frame.earth_day") == 6 && breeze == 7, "after the four standard frames and the first two animated ones");
                PickProfileCell(app, p, breeze, frames: true);
                RunToLoop(app, p, 8f, 1.5f);
                Expect(app.ProfileEditor.FrameId == "frame.march_8", "Spring Breeze picked");
                Expect(p.Slots.Contains("cosmetic.frame.march_8") && p.Slots.Contains("cosmetic.frame.earth_day"), "both on their cards and Spring Breeze on the preview");
            });

        }

        /// <summary>
        /// A check sheet of the owner's frames at 600 px (<c>--frame-sheet</c>), each at the moments his notes list to compare
        /// (Royal Hearts 0, 0.65, 1.46, 3.42, 4.5, 5.32 s; Bunny Trail 0.53, 0.8, 1.32, 2.43, 3.3, 4.82 s; Morning Dew 0.3, 1.5,
        /// 2, 2.35, 2.85, 2.97 s; Spring Breeze 0.9, 1.5, 2.8, 3.4, 4, 4.6 s), with an avatar.
        /// </summary>
        public static void FrameSheet(string path)
        {
            const int Cell = 600;
            var rows = new (OwnerFrame Frame, string Avatar, float[] Times)[]
            {
                (ProfileFrameMotion.RoyalHearts, "avatar.sprig_heart_king_motion", new[] { 0f, 0.65f, 1.46f, 3.42f, 4.5f, 5.32f }),
                (ProfileFrameMotion.EggTrail, "avatar.twig_egg_detective_motion", new[] { 0.53f, 0.8f, 1.32f, 2.43f, 3.3f, 4.82f }),
                (ProfileFrameMotion.MorningDew, "avatar.drop_earth_sprout_motion", new[] { 0.3f, 1.5f, 2f, 2.35f, 2.85f, 2.97f }),
                (ProfileFrameMotion.SpringBreeze, "avatar.sprig_bouquet_motion", new[] { 0.9f, 1.5f, 2.8f, 3.4f, 4f, 4.6f }),
            };
            int height = (Cell * rows.Length) + 120;
            using var p = new SkiaPainter(Cell * 6, height, new Insets(0, 0));
            p.BeginFrame();
            p.FillRect(new Box(0f, 0f, Cell * 6, height), global::Bloomlings.Client.UI.Design.DesignTokens.Colors.CreamTop);
            for (int row = 0; row < rows.Length; row++)
            {
                OwnerFrame frame = rows[row].Frame;
                AvatarItem avatar = AvatarCatalog.Get(rows[row].Avatar)!;
                float[] times = rows[row].Times;
                for (int i = 0; i < times.Length; i++)
                {
                    var canvas = new Box(i * Cell, 60f + (row * Cell), (i + 1) * Cell, 60f + ((row + 1) * Cell));
                    var (clip, radius) = ProfileFrameMotion.Clip(frame, canvas);
                    p.Now = times[i];
                    Kit.AvatarPicture(p, ProfileFrameMotion.Portrait(frame, canvas), avatar, ring: false, radius: radius);
                    Kit.OwnerFrameMotion(p, frame, canvas, times[i]);
                }
            }

            using SKImage image = p.Snapshot();
            using SKData png = image.Encode(SKEncodedImageFormat.Png, 90);
            File.WriteAllBytes(path, png.ToArray());
        }

        /// <summary>
        /// The profile page on video (<c>--profile-motion</c>, 19.5×9 at 30 frames a second, written at half size): Sprig the
        /// heart king in Royal Hearts for its 6 s loop, Twig the egg detective in Bunny Trail for its 8 s, Drop with his sprout in
        /// Morning Dew and Sprig with his bouquet in Spring Breeze for 8 s each.
        /// </summary>
        public static void ProfileMotionVideo(ContentSet content, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png"))
            {
                File.Delete(old);
            }

            int n = 0;
            foreach ((string avatar, string frame, float seconds) in new[] { ("avatar.sprig_heart_king_motion", "frame.royal_hearts", 6f), ("avatar.twig_egg_detective_motion", "frame.egg_trail", 8f), ("avatar.drop_earth_sprout_motion", "frame.earth_day", 8f), ("avatar.sprig_bouquet_motion", "frame.march_8", 8f) })
            {
                string data = Path.Combine(Path.GetTempPath(), "bloomlings-preview", "profile-motion");
                if (Directory.Exists(data))
                {
                    Directory.Delete(data, recursive: true);
                }

                Directory.CreateDirectory(data);
                using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
                DesignApp app = Progressed(new DesignApp(data, content, new Silence(), false), content, 44);
                CloseAll(app);
                app.Meta.Profile.Choose(avatar);
                app.Meta.Wardrobe.Show(frame);
                app.OpenProfile();
                float wait = (seconds - (p.Now % seconds)) % seconds;
                Run(app, p, Math.Max(Frame, wait));
                for (int i = 0; i < (int)Math.Round(seconds / Frame); i++)
                {
                    Run(app, p, Frame);
                    using SKImage image = p.Snapshot();
                    using SKBitmap full = SKBitmap.FromImage(image);
                    using SKBitmap half = full.Resize(new SKImageInfo(540, 1170), new SKSamplingOptions(SKCubicResampler.Mitchell));
                    using SKData png = half.Encode(SKEncodedImageFormat.Png, 90);
                    File.WriteAllBytes(Path.Combine(folder, (n++).ToString("0000") + ".png"), png.ToArray());
                }
            }
        }
    }
}
