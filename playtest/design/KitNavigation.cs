using System;
using Bloomlings.Client.UI.Design;

namespace Bloomlings.Playtest.Design
{
    public static partial class Kit
    {
        /// <summary>
        /// A 9-slice: the picture's corners kept whole (<paramref name="sourceX"/>, <paramref name="sourceY"/> of its size), its
        /// edges and middle stretched. Each piece is drawn straight from its own pixels (<see cref="IPainter.SpritePart"/>), and the
        /// lines between the pieces fall on whole pixels, so no seam shows where two pieces meet.
        /// </summary>
        public static void SlicedSprite(IPainter p, string name, Box b, float sourceX, float sourceY, float borderHeightShare = -1)
        {
            var size = p.SpriteSize(name); if (!size.HasValue) return;
            float w = size.Value.Width, h = size.Value.Height;
            float by = b.Height * (borderHeightShare < 0 ? sourceY : borderHeightShare);
            float bx = Math.Min(b.Width * 0.49f, by * (w * sourceX) / (h * sourceY));
            float[] sx = { 0, (float)Math.Round(w * sourceX), (float)Math.Round(w * (1 - sourceX)), w };
            float[] sy = { 0, (float)Math.Round(h * sourceY), (float)Math.Round(h * (1 - sourceY)), h };
            float[] dx = { b.Left, (float)Math.Round(b.Left + bx), (float)Math.Round(b.Right - bx), b.Right };
            float[] dy = { b.Top, (float)Math.Round(b.Top + by), (float)Math.Round(b.Bottom - by), b.Bottom };
            // Inner edges overlap by under a pixel, so the pieces' smoothed edges leave no faint seams; not while the picture fades, when each
            // piece fades by itself and the overlap would show as a grid (a button with no action).
            float seam = p.Fading ? 0f : 0.75f;
            for (int y = 0; y < 3; y++)
            {
                for (int x = 0; x < 3; x++)
                {
                    if (dx[x + 1] > dx[x] && dy[y + 1] > dy[y])
                    {
                        p.SpritePart(name, new Box(sx[x], sy[y], sx[x + 1], sy[y + 1]), new Box(dx[x] - (x > 0 ? seam : 0f), dy[y] - (y > 0 ? seam : 0f), dx[x + 1] + (x < 2 ? seam : 0f), dy[y + 1] + (y < 2 ? seam : 0f)));
                    }
                }
            }
        }

        /// <summary>Whether the owner's 9-slice picture of <paramref name="slice"/> is in this build.</summary>
        public static bool HasSkin(IPainter p, SkinSlice slice) => p.HasSprite(PainterBase.DecorPrefix + slice.Picture);

        /// <summary>
        /// Draws one of the owner's 9-slice pictures (<see cref="SkinSlices"/>) over <paramref name="box"/>: its corners
        /// scaled with the box's height and kept whole, a middle of <see cref="SkinSlice.CenterShare"/> kept whole too, the
        /// rest stretched; each piece straight from its own pixels. Returns the label's box.
        /// </summary>
        public static Box Skin(IPainter p, SkinSlice slice, Box box)
        {
            string name = PainterBase.DecorPrefix + slice.Picture;
            var size = p.SpriteSize(name);
            if (!size.HasValue) return slice.Content(box);
            if (slice.CenterShare <= 0f)
            {
                SlicedSprite(p, name, box, slice.SourceX, slice.SourceY);
                return slice.Content(box);
            }

            float w = size.Value.Width, h = size.Value.Height;
            float k = box.Height / h;
            float corner = Math.Min(box.Width * 0.3f, w * slice.SourceX * k);
            float center = Math.Min(box.Width - (corner * 2f), w * slice.CenterShare * k);
            float stretch = Math.Max(0f, (box.Width - (corner * 2f) - center) / 2f);
            float c0 = (0.5f - (slice.CenterShare / 2f)) * w, c1 = (0.5f + (slice.CenterShare / 2f)) * w;
            float[] sx = { 0f, (float)Math.Round(w * slice.SourceX), (float)Math.Round(c0), (float)Math.Round(c1), (float)Math.Round(w * (1f - slice.SourceX)), w };
            float[] dx = { box.Left, 0f, 0f, 0f, 0f, box.Right };
            dx[1] = (float)Math.Round(box.Left + corner);
            dx[2] = (float)Math.Round(dx[1] + stretch);
            dx[3] = (float)Math.Round(dx[2] + center);
            dx[4] = (float)Math.Round(box.Right - corner);
            for (int x = 0; x < 5; x++)
            {
                if (dx[x + 1] > dx[x] && sx[x + 1] > sx[x])
                {
                    p.SpritePart(name, new Box(sx[x], 0f, sx[x + 1], h), new Box(dx[x], box.Top, dx[x + 1], box.Bottom));
                }
            }

            return slice.Content(box);
        }

        public static void NavigationSignArt(IPainter p, Box box, TypeStyle original, string? signAsset = null)
        {
            p.Mark("ui.sign.wood"); p.Mark("font.shop");
            string asset = signAsset != null && p.HasSprite(signAsset) ? signAsset : NavigationSkin.Sign(original);
            if (p.HasSprite(asset)) SlicedSprite(p, asset, box, NavigationSkin.SignBorderX, NavigationSkin.SignBorderY);
            else p.Picture("ui.sign.wood/laminate", box, (w, h) => UiRaster.LaminateSign(w, h, h * .28f));
        }
        public static void NavigationTab(IPainter p, Box box, string label, string icon, int index, bool selected, Action? action)
        {
            p.Mark("ui.tab"); p.Mark("font.shop");
            float depth = action != null ? Press(p, box, true) : 0;
            Squash(p, box, depth);
            if (selected)
            {
                Box face=NavigationSkin.SelectedFace(box);
                if(p.HasSprite(NavigationSkin.CreamSelected)) SlicedSprite(p,NavigationSkin.CreamSelected,face,NavigationSkin.CreamSelectedBorderX,NavigationSkin.CreamBorderY);
                else p.Picture("navigation.tab/selected",face,(w,h)=>NavigationSkin.Button(w,h,0,true));
            }
            float scale=box.Height*NavigationSkin.TabTextHeight/p.U(NavigationSkin.Tab.Size);
            var content=NavigationSkin.TabContent(box,p.MeasureText(label,NavigationSkin.Tab,scale));
            if(p.HasSprite(icon))p.Sprite(icon,content.Icon);
            Box text=content.Label; TextLook look=NavigationSkin.TabLook(selected);
            p.Text(label,text.CenterX,text.CenterY,NavigationSkin.Tab,look.FillTop,text.Width,scale,look);
            p.PopTransform(); if (action != null) p.Hit(Touch(p, box), action);
        }
        public static void NavigationBar(IPainter p, Box box, int count)
        {
            p.Mark("ui.tab");
            if(p.HasSprite(NavigationSkin.CreamBar)) SlicedSprite(p,NavigationSkin.CreamBar,box,NavigationSkin.CreamBarBorderX,NavigationSkin.CreamBorderY);
            else RaisedButton(p,box,GardenLook.Cream,.35f,0);
            for(int i=1;i<count;i++)
            {
                Box d=NavigationSkin.Divider(box,i,count);
                p.FillRound(d,d.Width*.5f,NavigationSkin.DividerInk);
                p.FillRound(new Box(d.Right,d.Top,d.Right+d.Width*.55f,d.Bottom),d.Width*.275f,NavigationSkin.DividerLight);
            }
        }
    }
}
