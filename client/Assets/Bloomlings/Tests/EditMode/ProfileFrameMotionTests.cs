using System;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.Wardrobe;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// The owner's animated profile frames of 2026-12-18 (<see cref="ProfileFrameMotion"/>), against the check tables of his
    /// notes (<c>tools/profile-motion/source/notes/</c>).
    /// </summary>
    public sealed class ProfileFrameMotionTests
    {
        [Test]
        public void BothFrames_AreFreeCatalogFrames_WithTheirOwnGeometry()
        {
            Assert.That(ProfileFrameMotion.Of("royal_hearts"), Is.SameAs(ProfileFrameMotion.RoyalHearts));
            Assert.That(ProfileFrameMotion.Of("egg_trail"), Is.SameAs(ProfileFrameMotion.EggTrail));
            Assert.That(ProfileFrameMotion.Of("wood_ring"), Is.Null);
            Assert.That(CosmeticCatalog.Shapes[CosmeticKind.Frame], Does.Contain("royal_hearts").And.Contain("egg_trail"));

            // The portrait square lands on the avatar's disc; the clip is the frame's own, a little different from it.
            var disc = new Box(100f, 200f, 400f, 500f);
            Box canvas = ProfileFrameMotion.CanvasBox(ProfileFrameMotion.EggTrail, disc);
            Box portrait = ProfileFrameMotion.Portrait(ProfileFrameMotion.EggTrail, canvas);
            Assert.That(portrait.Left, Is.EqualTo(disc.Left).Within(0.01f));
            Assert.That(portrait.Top, Is.EqualTo(disc.Top).Within(0.01f));
            Assert.That(portrait.Width, Is.EqualTo(disc.Width).Within(0.01f));
            Assert.That(canvas.Width, Is.EqualTo(disc.Width * 1254f / 878f).Within(0.01f));
            var (clip, radius) = ProfileFrameMotion.Clip(ProfileFrameMotion.EggTrail, canvas);
            Assert.That(clip.Width / canvas.Width, Is.EqualTo(890f / 1254f).Within(0.0001f));
            Assert.That(clip.Height / canvas.Width, Is.EqualTo(866f / 1254f).Within(0.0001f));
            Assert.That(radius / canvas.Width, Is.EqualTo(118f / 1254f).Within(0.0001f));
        }

        /// <summary>
        /// The owner's standard frames of 2026-12-18 (they replaced the five drawn free frames): free catalog frames listed
        /// first, still, each its picture in the Decor folder with a clear opening where the portrait shows, the portrait's
        /// clip reaching just under the ring (no gap between the picture and the frame), and the orange one worn while none is
        /// chosen.
        /// </summary>
        [Test]
        public void TheStandardFrames_AreStillPictures_OverThePortrait()
        {
            Assert.That(ProfileFrameMotion.Standard, Is.EqualTo(new[] { ProfileFrameMotion.Orange, ProfileFrameMotion.Pink, ProfileFrameMotion.Blue, ProfileFrameMotion.Green }));
            Assert.That(ProfileFrameMotion.Default, Is.SameAs(ProfileFrameMotion.Orange));
            string decor = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", "Decor");
            foreach (OwnerFrame frame in ProfileFrameMotion.Standard)
            {
                Assert.That(ProfileFrameMotion.Of(frame.Shape), Is.SameAs(frame));
                Assert.That(CosmeticCatalog.Shapes[CosmeticKind.Frame], Does.Contain(frame.Shape));
                Assert.That(frame.Still && frame.Particle == null, Is.True, frame.Shape + " never moves");
                Assert.That(AssetSlots.Has(ProfileFrameMotion.Slot(frame)), Is.True, ProfileFrameMotion.Slot(frame));

                string path = Path.Combine(decor, frame.Picture + ".png");
                Assert.That(File.Exists(path), Is.True, path);
                (int w, int h, byte[] alpha) = PngAlpha(path);
                Assert.That((w, h), Is.EqualTo((512, 512)));
                float k = w / ProfileFrameMotion.Canvas;

                // The portrait's square is the clip's width, and the clip lies inside the frame's outer edge.
                Assert.That(frame.SquareSide, Is.EqualTo(frame.ClipWidth).Within(0.5f));
                int cx = (int)((frame.ClipX + (frame.ClipWidth / 2f)) * k), cy = (int)((frame.ClipY + (frame.ClipHeight / 2f)) * k);
                Assert.That(alpha[(cy * w) + cx], Is.EqualTo(0), frame.Shape + ": the portrait shows in the middle");

                // Just inside the clip's sides the ring already covers (the clip reaches under it), and the opening is clear a
                // little further in.
                foreach ((float x, float y) in new[] { (frame.ClipX + 4f, frame.ClipY + (frame.ClipHeight / 2f)), (frame.ClipX + frame.ClipWidth - 4f, frame.ClipY + (frame.ClipHeight / 2f)), (frame.ClipX + (frame.ClipWidth / 2f), frame.ClipY + 4f), (frame.ClipX + (frame.ClipWidth / 2f), frame.ClipY + frame.ClipHeight - 4f) })
                {
                    Assert.That(alpha[((int)(y * k) * w) + (int)(x * k)], Is.GreaterThan(128), frame.Shape + ": the ring over the clip's edge");
                }

                foreach ((float x, float y) in new[] { (frame.ClipX + 40f, frame.ClipY + (frame.ClipHeight / 2f)), (frame.ClipX + (frame.ClipWidth / 2f), frame.ClipY + 40f) })
                {
                    Assert.That(alpha[((int)(y * k) * w) + (int)(x * k)], Is.EqualTo(0), frame.Shape + ": the opening clear inside the ring");
                }
            }

            Assert.That(ProfileFrameMotion.Of("wood_ring"), Is.Null, "the old drawn frames are gone");
            Assert.That(CosmeticCatalog.Shapes[CosmeticKind.Frame], Does.Not.Contain("wood_ring").And.Not.Contain("golden_ribbon"));
        }

        private static (int Width, int Height, byte[] Alpha) PngAlpha(string path)
        {
            // A plain decoder for the test (RGBA 8-bit PNGs, as prepare.py writes them).
            byte[] bytes = File.ReadAllBytes(path);
            int at = 8, width = 0, height = 0;
            var data = new MemoryStream();
            while (at < bytes.Length)
            {
                int length = (bytes[at] << 24) | (bytes[at + 1] << 16) | (bytes[at + 2] << 8) | bytes[at + 3];
                string type = System.Text.Encoding.ASCII.GetString(bytes, at + 4, 4);
                if (type == "IHDR")
                {
                    width = (bytes[at + 8] << 24) | (bytes[at + 9] << 16) | (bytes[at + 10] << 8) | bytes[at + 11];
                    height = (bytes[at + 12] << 24) | (bytes[at + 13] << 16) | (bytes[at + 14] << 8) | bytes[at + 15];
                    Assert.That(bytes[at + 16], Is.EqualTo(8), "8 bits a channel");
                    Assert.That(bytes[at + 17], Is.EqualTo(6), "RGBA");
                }
                else if (type == "IDAT")
                {
                    data.Write(bytes, at + 8, length);
                }

                at += 12 + length;
            }

            data.Position = 2;
            using var inflate = new System.IO.Compression.DeflateStream(data, System.IO.Compression.CompressionMode.Decompress);
            var raw = new MemoryStream();
            inflate.CopyTo(raw);
            byte[] rows = raw.ToArray();
            int stride = (width * 4) + 1;
            var pixels = new byte[width * height * 4];
            for (int y = 0; y < height; y++)
            {
                byte filter = rows[y * stride];
                for (int x = 0; x < width * 4; x++)
                {
                    int i = (y * width * 4) + x;
                    int a = x >= 4 ? pixels[i - 4] : 0, b = y > 0 ? pixels[i - (width * 4)] : 0, c = x >= 4 && y > 0 ? pixels[i - (width * 4) - 4] : 0;
                    int v = rows[(y * stride) + 1 + x];
                    int p = a + b - c, pa = Math.Abs(p - a), pb = Math.Abs(p - b), pc = Math.Abs(p - c);
                    int predictor = filter switch { 1 => a, 2 => b, 3 => (a + b) / 2, 4 => pa <= pb && pa <= pc ? a : pb <= pc ? b : c, _ => 0 };
                    pixels[i] = (byte)(v + predictor);
                }
            }

            var alpha = new byte[width * height];
            for (int i = 0; i < alpha.Length; i++)
            {
                alpha[i] = pixels[(i * 4) + 3];
            }

            return (width, height, alpha);
        }

        [Test]
        public void MorningDew_AndSpringBreeze_AreFreeCatalogFrames_WithTheNotesGeometry()
        {
            Assert.That(ProfileFrameMotion.Of("earth_day"), Is.SameAs(ProfileFrameMotion.MorningDew));
            Assert.That(ProfileFrameMotion.Of("march_8"), Is.SameAs(ProfileFrameMotion.SpringBreeze));
            Assert.That(CosmeticCatalog.Shapes[CosmeticKind.Frame], Does.Contain("earth_day").And.Contain("march_8"));
            Assert.That(ProfileFrameMotion.All, Is.EqualTo(new[] { ProfileFrameMotion.RoyalHearts, ProfileFrameMotion.EggTrail, ProfileFrameMotion.MorningDew, ProfileFrameMotion.SpringBreeze }));

            OwnerFrame dew = ProfileFrameMotion.MorningDew, breeze = ProfileFrameMotion.SpringBreeze;
            Assert.That((dew.SquareX, dew.SquareY, dew.SquareSide), Is.EqualTo((181f, 223f, 837f)));
            Assert.That((dew.ClipWidth, dew.ClipHeight, dew.ClipRadius, dew.LoopSeconds), Is.EqualTo((837f, 837f, 147f, 8f)));
            Assert.That((breeze.SquareX, breeze.SquareY, breeze.SquareSide), Is.EqualTo((219f, 234f, 790f)));
            Assert.That((breeze.ClipWidth, breeze.ClipHeight, breeze.ClipRadius, breeze.LoopSeconds), Is.EqualTo((790f, 790f, 145f, 8f)));
            Assert.That(dew.Particle, Is.SameAs(ProfileFrameMotion.Dew));
            Assert.That(breeze.Particle, Is.SameAs(ProfileFrameMotion.Petal));
            Assert.That(ProfileFrameMotion.RoyalHearts.Particle, Is.Null);
        }

        [Test]
        public void MorningDew_SwellsRunsAndFalls_ThenRests()
        {
            FrameParticle dew = ProfileFrameMotion.Dew;
            float Loop(float seconds) => ProfileFrameMotion.Time(ProfileFrameMotion.MorningDew, seconds);

            // The notes' check table.
            Assert.That(ProfileFrameMotion.ParticleAt(dew, 0f), Is.Null, "0–0.6 s: hidden");
            Assert.That(ProfileFrameMotion.ParticleAt(dew, 0.59f), Is.Null);
            FrameParticleState onLeaf = ProfileFrameMotion.ParticleAt(dew, 1.5f)!.Value;
            AssertAt(onLeaf, 156f, 193f, 0f, 1f, 0.95f, "on the leaf");
            FrameParticleState tip = ProfileFrameMotion.ParticleAt(dew, 2.35f)!.Value;
            AssertAt(tip, 121f, 251f, 0f, 0.96f, 0.93f, "at the leaf's tip");
            FrameParticleState falling = ProfileFrameMotion.ParticleAt(dew, 2.85f)!.Value;
            AssertAt(falling, 110f, 414f, 0f, 0.78f, 0.65f, "falling");
            Assert.That(ProfileFrameMotion.ParticleAt(dew, 3f)!.Value.Opacity, Is.EqualTo(0f).Within(1e-5f), "gone at the vine");
            Assert.That(ProfileFrameMotion.ParticleAt(dew, 3.01f), Is.Null, "3–8 s: a rest");
            Assert.That(ProfileFrameMotion.ParticleAt(dew, Loop(7.99f)), Is.Null);
            Assert.That(ProfileFrameMotion.ParticleAt(dew, Loop(8.01f)), Is.Null, "no flash across 8 s: the last key never joins the first");

            // Position and turn linear, scale and opacity by smoothstep: half way from 0.6 s to 1.5 s.
            FrameParticleState half = ProfileFrameMotion.ParticleAt(dew, 1.05f)!.Value;
            Assert.That(half.X, Is.EqualTo((181f + 156f) / 2f).Within(0.01f));
            Assert.That(half.Y, Is.EqualTo((152f + 193f) / 2f).Within(0.01f));
            Assert.That(half.Scale, Is.EqualTo(0.5f).Within(0.001f));
            FrameParticleState quarter = ProfileFrameMotion.ParticleAt(dew, 0.6f + (0.9f * 0.25f))!.Value;
            Assert.That(quarter.Scale, Is.EqualTo(0.25f * 0.25f * (3f - 0.5f)).Within(0.001f), "smoothstep");
            Assert.That(quarter.X, Is.EqualTo(181f + ((156f - 181f) * 0.25f)).Within(0.01f), "linear");

            // Never rotated, never over the portrait's middle (the eyes).
            for (float t = 0.6f; t <= 3f; t += 0.01f)
            {
                FrameParticleState s = ProfileFrameMotion.ParticleAt(dew, t)!.Value;
                Assert.That(s.Angle, Is.EqualTo(0f));
                Assert.That(s.X, Is.LessThan(181f + (837f * 0.2f)), "on the frame's left side, clear of the face");
            }
        }

        [Test]
        public void SpringBreeze_SpinsAlongTheEdges_ThenRests()
        {
            FrameParticle petal = ProfileFrameMotion.Petal;
            Assert.That(ProfileFrameMotion.ParticleAt(petal, 0.44f), Is.Null, "0–0.45 s: hidden");
            FrameParticleState bow = ProfileFrameMotion.ParticleAt(petal, 0.9f)!.Value;
            AssertAt(bow, 420f, 148f, 70f, 1f, 0.95f, "right of the bow");
            FrameParticleState top = ProfileFrameMotion.ParticleAt(petal, 2.8f)!.Value;
            AssertAt(top, 855f, 162f, 278f, 0.82f, 0.87f, "on the top edge");
            FrameParticleState right = ProfileFrameMotion.ParticleAt(petal, 4f)!.Value;
            AssertAt(right, 1086f, 338f, 398f, 0.96f, 0.9f, "on the right edge, the turn not wrapped");
            Assert.That(ProfileFrameMotion.ParticleAt(petal, 5.3f)!.Value.Opacity, Is.EqualTo(0f).Within(1e-5f), "gone over the tulips");
            Assert.That(ProfileFrameMotion.ParticleAt(petal, 5.31f), Is.Null, "5.3–8 s: a rest");

            // Its turn grows linearly between keys: half way from 1.5 s (137°) to 2.1 s (215°).
            FrameParticleState mid = ProfileFrameMotion.ParticleAt(petal, 1.8f)!.Value;
            Assert.That(mid.Angle, Is.EqualTo((137f + 215f) / 2f).Within(0.01f));

            // It keeps to the frame's band: above the portrait's top or right of its right side.
            OwnerFrame breeze = ProfileFrameMotion.SpringBreeze;
            for (float t = 0.45f; t <= 5.3f; t += 0.01f)
            {
                FrameParticleState s = ProfileFrameMotion.ParticleAt(petal, t)!.Value;
                bool onTop = s.Y < breeze.SquareY + 10f, onRight = s.X > breeze.SquareX + breeze.SquareSide - 10f;
                Assert.That(onTop || onRight, Is.True, "at " + t + " s the petal is on the frame, not the face");
            }
        }

        private static void AssertAt(FrameParticleState s, float x, float y, float angle, float scale, float opacity, string what)
        {
            Assert.That(s.X, Is.EqualTo(x).Within(0.01f), what);
            Assert.That(s.Y, Is.EqualTo(y).Within(0.01f), what);
            Assert.That(s.Angle, Is.EqualTo(angle).Within(0.01f), what);
            Assert.That(s.Scale, Is.EqualTo(scale).Within(0.001f), what);
            Assert.That(s.Opacity, Is.EqualTo(opacity).Within(0.001f), what);
        }

        [Test]
        public void TheParticles_AreTheNotesShapes_InTheirGradient()
        {
            // The two-circle gradient: the light middle near (−8, −10), the colour at 62 %, the deep edge from radius 34.
            Assert.That(ProfileFrameMotion.GradientAt(-8f, -10f), Is.EqualTo(0f).Within(0.001f));
            Assert.That(ProfileFrameMotion.GradientAt(34f, 0f), Is.EqualTo(1f).Within(0.001f));
            Assert.That(ProfileFrameMotion.GradientAt(60f, 0f), Is.EqualTo(1f), "held beyond the last stop");
            float mid = ProfileFrameMotion.GradientAt(0f, 0f);
            Assert.That(mid, Is.GreaterThan(0.2f).And.LessThan(0.6f));

            FrameParticle dew = ProfileFrameMotion.Dew, petal = ProfileFrameMotion.Petal;
            Assert.That(ProfileFrameMotion.GradientColour(dew, 0f), Is.EqualTo(Rgba.FromHex("#FFF9EE")));
            Assert.That(ProfileFrameMotion.GradientColour(dew, 0.62f), Is.EqualTo(Rgba.FromHex("#53CBF4")));
            Assert.That(ProfileFrameMotion.GradientColour(dew, 1f), Is.EqualTo(Rgba.FromHex("#1693CA")));
            Assert.That(ProfileFrameMotion.GradientColour(petal, 0.62f), Is.EqualTo(Rgba.FromHex("#FF75A6")));
            Assert.That(ProfileFrameMotion.GradientColour(petal, 1f), Is.EqualTo(Rgba.FromHex("#DF3976")));

            // The dew is the ellipse 42 × 50; the petal the two cubics from (0, 39) to (0, −30).
            Assert.That(ProfileFrameMotion.InsideParticle(dew, 20f, 0f), Is.True);
            Assert.That(ProfileFrameMotion.InsideParticle(dew, 22f, 0f), Is.False);
            Assert.That(ProfileFrameMotion.InsideParticle(dew, 0f, 24f), Is.True);
            Assert.That(ProfileFrameMotion.InsideParticle(dew, 0f, 26f), Is.False);
            Assert.That(ProfileFrameMotion.InsideParticle(petal, 0f, 38f), Is.True);
            Assert.That(ProfileFrameMotion.InsideParticle(petal, 0f, 40f), Is.False);
            Assert.That(ProfileFrameMotion.InsideParticle(petal, 0f, -29f), Is.True);
            Assert.That(ProfileFrameMotion.InsideParticle(petal, 0f, -34f), Is.False, "the notch at the top between the two lobes");
            Assert.That(ProfileFrameMotion.InsideParticle(petal, -20f, -20f), Is.True);
            Assert.That(ProfileFrameMotion.InsideParticle(petal, 27f, 0f), Is.False);
            for (float y = -40f; y <= 40f; y += 1f)
            {
                for (float x = -30f; x <= 30f; x += 1f)
                {
                    if (ProfileFrameMotion.InsideParticle(petal, x, y))
                    {
                        Assert.That(Math.Abs(x) < petal.HalfWidth && Math.Abs(y) < petal.HalfHeight, Is.True, "inside its picture");
                    }
                }
            }

            // The pictures: opaque inside, clear at the corners, the light middle up and left of the deep rim.
            byte[] drop = ProfileFrameMotion.ParticlePicture(dew, 45, 53);
            Assert.That(drop[((26 * 45) + 22) * 4 + 3], Is.EqualTo(255));
            Assert.That(drop[3], Is.EqualTo(0));
            int light = ((16 * 45) + 14) * 4, rim = ((26 * 45) + 42) * 4;
            Assert.That(drop[light] + drop[light + 1] + drop[light + 2], Is.GreaterThan(drop[rim] + drop[rim + 1] + drop[rim + 2]));
            byte[] leaf = ProfileFrameMotion.ParticlePicture(petal, 54, 82);
            Assert.That(leaf[((60 * 54) + 27) * 4 + 3], Is.EqualTo(255));
            Assert.That(leaf[3], Is.EqualTo(0));
        }

        [Test]
        public void RoyalHearts_ShinesOnce_GlowsTwice_AndSparklesInTurn()
        {
            OwnerFrame royal = ProfileFrameMotion.RoyalHearts;
            Assert.That(royal.LoopSeconds, Is.EqualTo(6f));
            Assert.That(ProfileFrameMotion.Time(royal, 7.5f), Is.EqualTo(1.5f).Within(0.0001f), "the interface's clock, looped");

            // 0.00 and 6.00: as the still picture, the shine off the picture.
            Assert.That(ProfileFrameMotion.ShineX(0f), Is.EqualTo(ProfileFrameMotion.ShineX(6f - 1e-4f) - 2120f * (6f / 1.88f)).Within(1f).Or.LessThan(-500f));
            Assert.That(ProfileFrameMotion.ShineX(0f) + 232f, Is.LessThan(0f), "the band starts left of the picture");
            Assert.That(ProfileFrameMotion.GlowPulse(0f), Is.EqualTo(0f).Within(1e-5f));
            Assert.That(ProfileFrameMotion.Sparkles(0f), Is.Empty);
            Assert.That(ProfileFrameMotion.ShineStep(1.85f), Is.EqualTo(-1), "one sweep a loop");
            Assert.That(ProfileFrameMotion.ShineStep(5.9f), Is.EqualTo(-1));

            // 0.65: the shine on its way across the frame.
            Assert.That(ProfileFrameMotion.ShineStep(0.65f), Is.InRange(0, ProfileFrameMotion.ShineSteps - 1));
            Assert.That(ProfileFrameMotion.ShineX(0.65f), Is.InRange(0f, 1254f));
            Assert.That(ProfileFrameMotion.ShineAlpha(0.5f), Is.EqualTo(0.49f).Within(1e-5f));
            Assert.That(ProfileFrameMotion.ShineAlpha(-0.1f), Is.EqualTo(0f));
            Assert.That(ProfileFrameMotion.ShineAlpha(1.1f), Is.EqualTo(0f));

            // 1.46, 3.42, 5.32: a star on the crown's ruby, then the lower left heart, then the lower right one.
            AssertSparkle(1.46f, 604f, 131f);
            AssertSparkle(3.42f, 208f, 1120f);
            AssertSparkle(5.32f, 1040f, 1117f);
            Assert.That(ProfileFrameMotion.Sparkles(2.4f), Is.Empty, "between the stars");

            // 1.50 and 4.50: the ruby's glow at its peaks.
            Assert.That(ProfileFrameMotion.GlowPulse(1.5f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(ProfileFrameMotion.GlowPulse(4.5f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(ProfileFrameMotion.GlowPulse(3f), Is.EqualTo(0f).Within(1e-5f));
        }

        [Test]
        public void EggTrail_TwitchesItsEars_ThenRunsTenPrints_ThenRests()
        {
            OwnerFrame egg = ProfileFrameMotion.EggTrail;
            Assert.That(egg.LoopSeconds, Is.EqualTo(8f));
            Assert.That(ProfileFrameMotion.EarOffset(0f), Is.EqualTo(0f));
            Assert.That(ProfileFrameMotion.EarOffset(0.53f), Is.EqualTo(17f).Within(1e-4f), "0.53: right 17 px");
            Assert.That(ProfileFrameMotion.EarOffset(0.8f), Is.EqualTo(-10f).Within(1e-4f), "0.80: left 10 px");
            Assert.That(ProfileFrameMotion.EarOffset(1.32f), Is.EqualTo(0f).Within(1e-4f), "1.32: back in place");
            Assert.That(ProfileFrameMotion.EarWeight(0f), Is.EqualTo(1f), "the ears' tips take it all");
            Assert.That(ProfileFrameMotion.EarWeight(165f), Is.EqualTo(0f), "their foot none");

            Assert.That(ProfileFrameMotion.Paws(1.32f).Select(p => (p.X, p.Y)), Is.EqualTo(new[] { (364f, 207f) }), "1.32: the first print showing");
            FramePaw[] top = ProfileFrameMotion.Paws(2.43f).ToArray();
            Assert.That(top.Length, Is.GreaterThanOrEqualTo(3));
            Assert.That(top.All(p => p.Y < 260f), Is.True, "2.43: prints on the top edge");
            FramePaw right = ProfileFrameMotion.Paws(3.3f).Single(p => p.X == 1080f && p.Y == 360f);
            Assert.That(right.Opacity, Is.EqualTo(0.89f).Within(1e-4f), "3.30: the right edge's first print at its peak");
            Assert.That(ProfileFrameMotion.Paws(4.82f).Any(p => p.X == 1080f && p.Y == 894f), Is.True, "4.82: the last print over the eggs");
            for (float t = 5.94f; t <= 8f; t += 0.01f)
            {
                Assert.That(ProfileFrameMotion.Paws(t), Is.Empty, "rest to the loop's end");
                Assert.That(ProfileFrameMotion.EarOffset(t), Is.EqualTo(0f));
            }

            for (float t = 0f; t < 8f; t += 0.01f)
            {
                Assert.That(ProfileFrameMotion.Paws(t).Count(), Is.LessThanOrEqualTo(4), "at most four at once");
            }

            Assert.That(ProfileFrameMotion.Keys(ProfileFrameMotion.PawScale, 0.19f), Is.EqualTo(1.08f).Within(1e-5f), "108 % at 0.19 s");
        }

        [Test]
        public void TheRasters_KeepTheFramesAlpha_AndDrawTheirShapes()
        {
            // No shine where the frame is clear (its opening), the band's own opacity where it is opaque.
            var clear = new byte[16 * 16];
            Assert.That(ProfileFrameMotion.ShineOverlay(clear, 16, 16, 32, 32, 300f).Where((b, i) => i % 4 == 3).All(a => a == 0), Is.True);
            var solid = Enumerable.Repeat((byte)255, 16 * 16).ToArray();
            byte[] shine = ProfileFrameMotion.ShineOverlay(solid, 16, 16, 64, 64, 300f);
            Assert.That(shine.Where((b, i) => i % 4 == 3).Max(), Is.InRange(110, 126), "at most 0.49 of the frame");

            byte[] star = ProfileFrameMotion.Star(64, 80);
            Assert.That(star[(((40 * 64) + 32) * 4) + 3], Is.EqualTo(255), "the star's middle is solid");
            Assert.That(star[3], Is.LessThan(40), "its corner nearly clear");

            byte[] paw = ProfileFrameMotion.Paw(54, DesignTokens.Colors.FramePaw);
            int pad = ((int)((27f + 8f) * 54f / 54f) * 54) + 27;
            Assert.That(paw[(pad * 4) + 3], Is.EqualTo(255), "the pad");
            Assert.That(paw[3], Is.EqualTo(0), "nothing in the corner");
        }

        private static void AssertSparkle(float t, float x, float y)
        {
            FrameSparkle[] at = ProfileFrameMotion.Sparkles(t).ToArray();
            Assert.That(at.Length, Is.EqualTo(1), t + " s");
            Assert.That((at[0].X, at[0].Y), Is.EqualTo((x, y)));
            Assert.That(at[0].Strength, Is.EqualTo(1f).Within(1e-5f), "at its peak");
            Assert.That(ProfileFrameMotion.Sparkles(t - 0.48f), Is.Empty, "0.47 s before it, nothing");
        }
    }
}
