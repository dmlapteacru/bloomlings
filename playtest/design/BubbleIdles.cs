using System;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// Draws a Home bubble's picture with its idle act (the kit's <see cref="BubbleIdle"/>, the owner's word of 2026-12-23): the picture's
    /// parts from one sheet (<c>Decor/bubble-idle.png</c>), each at its pose, and the act's little lights. A picture without parts is
    /// drawn whole. Nothing is made or loaded for an act once Home is up.
    /// </summary>
    public static class BubbleIdles
    {
        /// <summary>The sheet's sprite name.</summary>
        public const string Sheet = PainterBase.DecorPrefix + "bubble-idle";

        private const int GlintColumns = 12, GlintRows = 8;

        private static readonly float[] s_positions = new float[(GlintColumns + 1) * (GlintRows + 1) * 2];
        private static readonly float[] s_texels = new float[(GlintColumns + 1) * (GlintRows + 1) * 2];
        private static readonly byte[] s_alphas = new byte[(GlintColumns + 1) * (GlintRows + 1)];
        private static readonly ushort[] s_indices = Indices();

        /// <summary>
        /// Draws <paramref name="picture"/> (a Decor picture's name) in <paramref name="box"/>, <paramref name="t"/> seconds into its act
        /// (at rest before it and after it). Returns false when it has no parts in the sheet and no picture either.
        /// </summary>
        public static bool Draw(IPainter p, string picture, Box box, float t)
        {
            BubbleAct act = BubbleIdle.Of(picture);
            BubbleRig? rig = BubbleIdle.Rig(picture);
            if (rig != null && !p.HasSprite(Sheet))
            {
                rig = null;
            }

            string whole = PainterBase.DecorPrefix + picture;
            if (rig == null && !p.HasSprite(whole))
            {
                return false;
            }

            bool acting = t > 0f && t < act.Seconds;
            BubblePose all = BubbleIdle.Pose(act, null, t);
            bool moved = !all.AtRest;
            if (moved)
            {
                Push(p, all, box.Left + (act.PivotX / 10f * box.Width), box.Top + (act.PivotY / 10f * box.Height), 0f, box.Width, box.Height);
            }

            if (rig == null)
            {
                p.Sprite(whole, box);
            }
            else
            {
                float s = box.Width / rig.Width;
                Parts(p, act, rig, box, s, t, BubbleLayer.Behind);
                p.SpritePart(Sheet, rig.Cell, At(box, s, rig.At));
                Parts(p, act, rig, box, s, t, BubbleLayer.Over);
            }

            if (acting)
            {
                p.Mark("ui.home.bubble.idle");
                for (int i = 0; i < act.Lights.Count; i++)
                {
                    BubbleLight light = act.Lights[i];
                    float u = BubbleIdle.Course(light, t);
                    if (u >= 0f)
                    {
                        Light(p, act, rig, box, light, u, t);
                    }
                }
            }

            if (moved)
            {
                Pop(p);
            }

            return true;
        }

        private static void Parts(IPainter p, BubbleAct act, BubbleRig rig, Box box, float s, float t, BubbleLayer layer)
        {
            for (int i = 0; i < rig.Parts.Count; i++)
            {
                BubblePart part = rig.Parts[i];
                if (part.Layer != layer)
                {
                    continue;
                }

                BubblePose pose = BubbleIdle.Pose(act, part.Name, t);
                bool moved = !pose.AtRest;
                if (moved)
                {
                    Push(p, pose, box.Left + (part.PivotX * s), box.Top + (part.PivotY * s), part.Axis, box.Width, box.Height);
                }

                p.SpritePart(Sheet, part.Cell, At(box, s, part.At));
                if (moved)
                {
                    Pop(p);
                }
            }
        }

        private static void Light(IPainter p, BubbleAct act, BubbleRig? rig, Box box, BubbleLight light, float u, float t)
        {
            float bright = BubbleIdle.Brightness(light, u);
            if (light.Kind == BubbleLightKind.Glint)
            {
                int index = rig == null || light.Part == null ? -1 : rig.IndexOf(light.Part);
                if (index >= 0)
                {
                    Glint(p, act, rig!, box, rig!.Parts[index], light.With, u, t);
                }

                return;
            }

            // The sheet holds the lights; a picture drawn whole asks for it in passing.
            if (rig == null && p.SpriteSize(Sheet) == null)
            {
                return;
            }

            float side = light.Size * box.Width;
            float fall = light.Kind == BubbleLightKind.Drop ? u * u : u;
            float x = box.Left + (light.X / 10f * box.Width);
            float y = box.Top + ((light.Y + ((light.ToY - light.Y) * fall)) / 10f * box.Height);
            Box cell;
            switch (light.Kind)
            {
                case BubbleLightKind.Star:
                    side *= 0.45f + (0.55f * bright);
                    cell = BubbleIdleSheet.Star;
                    break;
                case BubbleLightKind.Glow:
                    cell = BubbleIdleSheet.Glow;
                    break;
                case BubbleLightKind.Bead:
                    cell = BubbleIdleSheet.Bead;
                    break;
                default:
                    cell = DropCell;
                    break;
            }

            p.PushAlpha(bright);
            p.SpritePart(Sheet, cell, Box.FromCenter(x, y, side, side * cell.Height / cell.Width));
            p.PopAlpha();
        }

        /// <summary>The falling drop: Droplet Drop's own.</summary>
        private static readonly Box DropCell = Drop();

        private static Box Drop()
        {
            BubbleRig rig = BubbleIdle.Rig(OwnerPictures.DropletBubble)!;
            return rig.Parts[rig.IndexOf("drop")].Cell;
        }

        /// <summary>A slanted band of light over a part's white mask: a grid whose corners carry the band's brightness.</summary>
        private static void Glint(IPainter p, BubbleAct act, BubbleRig rig, Box box, BubblePart mask, string? with, float u, float t)
        {
            float s = box.Width / rig.Width;
            Box at = At(box, s, mask.At);
            for (int row = 0, v = 0; row <= GlintRows; row++)
            {
                float y = row / (float)GlintRows;
                for (int column = 0; column <= GlintColumns; column++, v++)
                {
                    float x = column / (float)GlintColumns;
                    s_positions[v * 2] = at.Left + (x * at.Width);
                    s_positions[(v * 2) + 1] = at.Top + (y * at.Height);
                    s_texels[v * 2] = (mask.Cell.Left + (x * mask.Cell.Width)) / BubbleIdleSheet.Width;
                    s_texels[(v * 2) + 1] = (mask.Cell.Top + (y * mask.Cell.Height)) / BubbleIdleSheet.Height;
                    s_alphas[v] = (byte)Math.Round(255f * BubbleIdle.GlintAt(x, y, u));
                }
            }

            BubblePose pose = BubblePose.Rest;
            int carrier = with == null ? -1 : rig.IndexOf(with);
            if (carrier >= 0)
            {
                pose = BubbleIdle.Pose(act, with, t);
            }

            bool moved = !pose.AtRest;
            if (moved)
            {
                BubblePart part = rig.Parts[carrier];
                Push(p, pose, box.Left + (part.PivotX * s), box.Top + (part.PivotY * s), part.Axis, box.Width, box.Height);
            }

            p.Triangles(MeshTexture.Sprite(Sheet), s_positions, s_texels, s_indices, 0, s_alphas.Length, 0, s_indices.Length, 1f, s_alphas);
            if (moved)
            {
                Pop(p);
            }
        }

        private static ushort[] Indices()
        {
            var order = new ushort[GlintColumns * GlintRows * 6];
            int n = 0;
            for (int row = 0; row < GlintRows; row++)
            {
                for (int column = 0; column < GlintColumns; column++)
                {
                    int a = (row * (GlintColumns + 1)) + column, b = a + GlintColumns + 1;
                    order[n++] = (ushort)a;
                    order[n++] = (ushort)(a + 1);
                    order[n++] = (ushort)b;
                    order[n++] = (ushort)(a + 1);
                    order[n++] = (ushort)(b + 1);
                    order[n++] = (ushort)b;
                }
            }

            return order;
        }

        /// <summary>A place of the picture on the screen.</summary>
        private static Box At(Box box, float s, Box place) =>
            new Box(box.Left + (place.Left * s), box.Top + (place.Top * s), box.Left + (place.Right * s), box.Top + (place.Bottom * s));

        /// <summary>Moves, turns and grows what is drawn next about (x, y), the growth across a line leaning by <paramref name="axis"/>. Undone by <see cref="Pop"/>.</summary>
        private static void Push(IPainter p, BubblePose pose, float x, float y, float axis, float width, float height)
        {
            p.PushTransform(pose.Right * width, pose.Down * height, 1f, x, y);
            p.PushRotate(pose.Turn + axis, x, y);
            p.PushSquash(pose.ScaleX, pose.ScaleY, x, y);
            p.PushRotate(-axis, x, y);
        }

        private static void Pop(IPainter p)
        {
            p.PopTransform();
            p.PopTransform();
            p.PopTransform();
            p.PopTransform();
        }
    }
}
