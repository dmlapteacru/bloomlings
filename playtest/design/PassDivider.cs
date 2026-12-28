using System;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using Parts = Bloomlings.Client.UI.Design.BloomPassDividerSheet;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The Bloom Pass' divider under the last reached tier: the thick gold line across the well with the gold coin on the track, the owner's padlock on its
    /// face (<see cref="BloomPassDividerSheet"/>); at rest, and in the page's opening (<see cref="BloomPassOpening"/>; the owner's word and recording of
    /// 2026-12-28): the line running back into its coin, the padlock springing off it open and tumbling away, the light the rows go up through, the new coin
    /// with its padlock and the line growing out of it.
    /// </summary>
    public static class PassDivider
    {
        /// <summary>The painter's name of the coin and the padlock's parts.</summary>
        public const string Sheet = PainterBase.DecorPrefix + OwnerPictures.BloomPassDivider;

        private const string Slot = "ui.bloompass.divider", Fx = "ui.bloompass.fx";

        /// <summary>The light's height over the boundary (units), its stars, how long each of them lives (s), and the stars the padlock throws as it clicks open.</summary>
        private const float LightHeight = 130f, StarSeconds = 0.6f, ClickSeconds = 0.4f;

        private const int Stars = 12, ClickStars = 9;

        /// <summary>The divider standing at <paramref name="y"/>.</summary>
        public static void Rest(IPainter p, BloomPassRegions r, float y)
        {
            (Box line, Box coin) = BloomPassLook.Divider(r, y, 1f);
            Line(p, line, r.K);
            Coin(p, coin, new BloomPassCoinPose(1f, 1f, 1f));
        }

        /// <summary>The soft light over the boundary at <paramref name="y"/>, under the cards.</summary>
        public static void Light(IPainter p, BloomPassRegions r, float y, float light, float t)
        {
            if (light <= 0.01f)
            {
                return;
            }

            p.Mark(Fx);
            float k = r.K;
            var glow = new Box(r.Well.Left, y - (LightHeight * k), r.Well.Right, y);

            // Upside down: a gradient's first colour also fades the whole of it, so it begins at its strong end.
            p.PushSquash(1f, -1f, glow.CenterX, glow.CenterY);
            p.FillRoundGradient(glow, 0f, C.ProgressPinkTop.WithAlpha(0.8f * light), C.ProgressPinkTop.WithAlpha(0f));
            p.PopTransform();
            p.FillRect(new Box(glow.Left, y - (4f * k), glow.Right, y), C.BloomPassGlow.WithAlpha(0.9f * light));
            for (int i = 0; i < Stars; i++)
            {
                // Each star's place is new every time it comes.
                float at = (t / StarSeconds) + Motion.Vary(11, i);
                int round = (int)Math.Floor(at);
                float u = at - round;
                float x = glow.Left + (glow.Width * Motion.Vary(12, i, round)), up = 46f * k * Motion.Vary(13, i, round);
                p.PushAlpha(light * (float)Math.Sin(Math.PI * u));
                RewardShowView.Glint(p, x, y - (4f * k) - up - (14f * k * u), (16f + (18f * Motion.Vary(14, i, round))) * k);
                p.PopAlpha();
            }
        }

        /// <summary>The opening's divider at <paramref name="t"/>, the boundary at <paramref name="y"/>, over the rows.</summary>
        public static void Opening(IPainter p, BloomPassRegions r, BloomPassOpening o, float y, float t)
        {
            float k = r.K;
            (Box line, Box coin) = BloomPassLook.Divider(r, y, o.LineGrowth(t));
            Line(p, line, k);
            Coin(p, coin, o.Coin(t));
            if (!(o.Padlock(t, (r.View.Bottom - y) / k) is BloomPassLockPose lockPose))
            {
                return;
            }

            float x = coin.CenterX + (lockPose.X * k), top = y + (lockPose.Y * k);
            Padlock(p, x, top, lockPose.Height * k, lockPose.Turn, lockPose.Open);
            float since = t - o.TopAt;
            if (since < 0f || since >= ClickSeconds)
            {
                return;
            }

            p.Mark(Fx);
            p.PushAlpha(1f - Motion.Smooth(since / ClickSeconds));
            for (int i = 0; i < ClickStars; i++)
            {
                double angle = (2d * Math.PI * (i + (0.5f * Motion.Vary(15, i)))) / ClickStars;
                float far = Motion.Mix(34f, 84f + (34f * Motion.Vary(16, i)), Motion.Out(since / ClickSeconds)) * k;
                RewardShowView.Glint(p, coin.CenterX + ((float)Math.Cos(angle) * far), y - (BloomPassOpening.LeapHeight * k) + ((float)Math.Sin(angle) * far), (18f + (16f * Motion.Vary(17, i))) * k);
            }

            p.PopAlpha();
        }

        private static void Line(IPainter p, Box line, float k)
        {
            if (line.Width <= line.Height)
            {
                return;
            }

            p.Mark(Slot);
            float rim = 2.5f * k;
            p.FillRound(line.Offset(0f, 3f * k), line.Height / 2f, C.GardenShadow.WithAlpha(0.3f));
            p.FillRound(line.Inset(-rim), (line.Height / 2f) + rim, C.BloomPassDiscRim);
            p.FillRoundGradient(line, line.Height / 2f, C.BloomPassGlow, C.BloomPassLine);
        }

        private static void Coin(IPainter p, Box place, BloomPassCoinPose pose)
        {
            if (pose.Scale <= 0.01f)
            {
                return;
            }

            p.Mark(Slot);
            float side = place.Width * pose.Scale;
            p.PushSquash(Math.Max(0.06f, pose.Turn), 1f, place.CenterX, place.CenterY);
            p.FillCircle(place.CenterX, place.CenterY + (side * 0.045f), side / 2f, C.GardenShadow.WithAlpha(0.35f));
            Kit.Cell(p, Parts.Coin, place.CenterX, place.CenterY, side);
            if (pose.Padlock > 0.01f)
            {
                Padlock(p, place.CenterX, place.CenterY - (side * 0.02f), side * BloomPassLook.LockOnDisc * pose.Padlock, 0f, 0f);
            }

            p.PopTransform();
        }

        /// <summary>The owner's gold padlock <paramref name="height"/> pixels high about its middle, turned, its shackle lifted out and swung over by <paramref name="open"/> (0 shut, 1 open).</summary>
        public static void Padlock(IPainter p, float x, float y, float height, float turn, float open)
        {
            p.Mark("ui.album.padlock");
            if (turn != 0f)
            {
                p.PushRotate(turn, x, y);
            }

            Kit.Cell(p, Parts.Shackle, x + (Parts.HingeX * height), y + ((Parts.HingeY - (0.13f * open)) * height), height, 26f * open);
            Kit.Cell(p, Parts.Body, x, y, height);
            if (turn != 0f)
            {
                p.PopTransform();
            }
        }
    }
}
