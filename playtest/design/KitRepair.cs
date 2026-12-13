using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Variants;
using Bloomlings.Core.Rounds;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Twig's repair of the fifth place (17 §8, spec 006 FR-071; the owner's look B of 2026-12-13), drawn from the kit's
    /// <see cref="RepairLook"/> (the Unity client's <c>RepairView</c> draws the same): the boarded-up plate with the places,
    /// then over them the tag, the counted cubes' sparks and Twig with his hammer.
    /// </summary>
    public static partial class Kit
    {
        private static readonly List<ShutterBit> RepairBits = new List<ShutterBit>();
        private static readonly List<(float X, float Y, float R)> RepairChips = new List<(float X, float Y, float R)>();

        /// <summary>The broken (or repairing) place's plate at <paramref name="plate"/>: the empty plate, the veil, the planks, the dust and the glow.</summary>
        public static void RepairPlace(IPainter p, Box plate, float q)
        {
            p.Mark(RepairLook.Slot);
            SlotPlate(p, plate, SlotPlateState.Empty);
            float radius = RepairLook.Radius(plate);
            float veil = RepairLook.Veil(q);
            if (veil > 0f)
            {
                p.FillRound(plate, radius, C.WoodDarkLine.WithAlpha(veil));
            }

            float off = RepairLook.PlanksOff(q);
            float nail = RepairLook.PlankNail(plate);
            for (int k = 0; k < 2; k++)
            {
                RepairPlank plank = RepairLook.Plank(plate, k, off);
                if (plank.Alpha <= 0f)
                {
                    continue;
                }

                int seed = plank.Seed;
                p.PushAlpha(plank.Alpha);
                p.PushRotate(plank.Degrees, plank.Box.CenterX, plank.Box.CenterY);
                p.Picture(RepairLook.PlankKey(seed), plank.Box, (w, h) => RepairLook.PlankPicture(w, h, seed));
                foreach (float u in RepairLook.NailsAlong)
                {
                    float x = plank.Box.CenterX + (u * plank.Box.Width);
                    p.FillCircle(x, plank.Box.CenterY, nail, new Rgba(205, 200, 190));
                    p.FillCircle(x, plank.Box.CenterY, nail * 0.5f, C.WoodDarkLine.WithAlpha(0.7f));
                }

                p.PopTransform();
                p.PopAlpha();
            }

            RepairLook.Dust(plate, off, RepairBits);
            foreach (ShutterBit bit in RepairBits)
            {
                p.PushAlpha(bit.Alpha);
                p.Picture(UiRaster.ShutterDustKey, bit.Box, (w, h) => UiRaster.ShutterDust(Math.Min(w, h)));
                p.PopAlpha();
            }

            float g = RepairLook.Glow(q);
            if (g > 0f)
            {
                float sz = Math.Min(plate.Width, plate.Height);
                p.StrokeRound(plate.Inset(-sz * 0.04f * g), radius * 1.2f, sz * 0.06f * g, C.CreamTop.WithAlpha(0.9f * g));
                p.FillRound(plate, radius, Rgba.White.WithAlpha(0.35f * g));
            }
        }

        /// <summary>The counted cubes' sparks of <paramref name="material"/> (<see cref="RepairLook.Sparks"/>) flying to the tag.</summary>
        public static void RepairSparks(IPainter p, RoundMaterial material, IReadOnlyList<Box> sparks)
        {
            Rgba color = RoundLook.ColorOf(material);
            foreach (Box spark in sparks)
            {
                p.Picture(RepairLook.SparkKey(material.Code), spark, (w, h) => UiRaster.ShutterSpark(Math.Min(w, h), color));
            }
        }

        /// <summary>
        /// Over the places: the tag on its nail with the count still to go (<paramref name="left"/>, popping
        /// <paramref name="sinceCount"/> seconds after a counted cube), and during the repair (<paramref name="q"/> 0–1) Twig with
        /// his hammer.
        /// </summary>
        public static void RepairOver(IPainter p, Box plate, RoundMaterial material, int left, float sinceCount, float q, bool symbols)
        {
            float fade = RepairLook.TagAlpha(q);
            if (fade > 0f)
            {
                float scale = RepairLook.TagScale(sinceCount);
                Box rest = RepairLook.Tag(plate);
                Box tag = Box.FromCenter(rest.CenterX, rest.CenterY - RepairLook.TagLift(plate, q), rest.Width * scale, rest.Height * scale);
                (float nx, float ny) = RepairLook.Nail(plate);
                float sw = RepairLook.StringWidth(plate);
                p.PushAlpha(fade);
                p.PushRotate(RepairLook.Sway(p.Now), nx, ny);
                p.Line(nx, ny, tag.Left + (tag.Width * 0.3f), tag.Top + (tag.Height * 0.12f), sw, C.WoodDarkLine);
                p.Line(nx, ny, tag.Right - (tag.Width * 0.3f), tag.Top + (tag.Height * 0.12f), sw, C.WoodDarkLine);
                PlacedCube(p, tag, material, left, false, symbols);
                p.PopTransform();
                float n = RepairLook.NailSize(plate);
                p.FillCircle(nx, ny, n * 1.2f, C.WoodDarkLine);
                p.FillCircle(nx, ny, n * 0.8f, C.StoneTop.Mix(C.StoneLine, 0.4f));
                p.PopAlpha();
            }

            (Box hero, float alpha) = RepairLook.Hero(plate, q);
            if (alpha <= 0f)
            {
                return;
            }

            p.PushAlpha(alpha);
            p.Picture(UiRaster.SoftOvalKey, RoundLook.HeroShadow(hero), (w, h) => UiRaster.SoftOval(w, h));
            Visuals.Hero(p, hero, Family.Twig);
            p.PopAlpha();
            (float degrees, float shown, float strike) = RepairLook.Hammer(q);
            if (shown <= 0f)
            {
                return;
            }

            (Box _, Box hand) = RoundLook.HeroHands(hero, Family.Twig);
            float size = RepairLook.HammerSize(plate);
            (Box handle, Box head) = RepairLook.HammerParts(hand.CenterX, hand.CenterY, size);
            p.PushAlpha(alpha * shown);
            p.PushRotate(degrees, hand.CenterX, hand.CenterY);
            p.FillRound(handle, handle.Width / 2f, C.WoodDarkLine);
            p.FillRound(handle.Inset(handle.Width * 0.18f), handle.Width / 2f, C.WoodDark);
            p.FillRound(head, size * 0.06f, C.WoodDarkLine);
            Box face = head.Inset(size * 0.03f);
            p.FillRound(face, size * 0.05f, C.StoneFace.Mix(C.StoneLine, 0.35f));
            p.FillRound(new Box(face.Left + (size * 0.03f), face.Top + (size * 0.02f), face.Right - (size * 0.03f), face.Top + (face.Height * 0.4f)), size * 0.04f, C.StoneTop.WithAlpha(0.7f));
            p.PopTransform();
            p.PopAlpha();
            (float tx, float ty) = RepairLook.HammerTip(hand.CenterX, hand.CenterY, size, degrees);
            RepairLook.Chips(tx, ty, plate, strike, RepairChips);
            foreach ((float x, float y, float r) in RepairChips)
            {
                p.FillCircle(x, y, r, C.StoneTop.Mix(C.StoneFace, 0.5f).WithAlpha(0.8f));
            }
        }
    }
}
