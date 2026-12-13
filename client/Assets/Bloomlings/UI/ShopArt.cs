using System;
using System.Collections.Generic;
using Bloomlings.Client.UI.Design;
using UnityEngine;

namespace Bloomlings.Client.UI
{
    /// <summary>The store's illustrated atlas; sprites are sliced at runtime, with no baked labels or prices.</summary>
    public static class ShopArt
    {
        private static readonly Dictionary<string, Sprite?> Sprites = new Dictionary<string, Sprite?>();
        public static Sprite? Get(string name)
        {
            if (Sprites.TryGetValue(name, out Sprite? cached)) return cached;
            string key = name.StartsWith("shop/", StringComparison.Ordinal) ? name.Substring(5) : name;
            Texture2D? texture = Resources.Load<Texture2D>("Shop/" + ShopBodyDesign.ResourceName(key));
            if (texture == null) return Sprites[name] = null;
            Rect rect;
            if(MetaScreenArt.Is("shop/"+key))
            {
                var c=MetaScreenArt.Crop("shop/"+key,texture.width,texture.height);rect=new Rect(c.Left,texture.height-c.Top-c.Height,c.Width,c.Height);
            }
            else if(key.StartsWith("profile-frame-",StringComparison.Ordinal))
            {
                var c=ProfileGameDesign.FrameCrop(name,texture.width,texture.height);rect=new Rect(c.Left,texture.height-c.Top-c.Height,c.Width,c.Height);
            }
            else if(key=="profile-gold-v1")
            {
                var c=ProfileGameDesign.GoldCrop(texture.width,texture.height);
                rect=new Rect(c.Left,texture.height-c.Top-c.Height,c.Width,c.Height);
            }
            else if(key.StartsWith("accessory-",StringComparison.Ordinal))
            {
                var crop=ShopCatalogDesign.AccessoryCrop("shop/"+key,texture.width,texture.height);
                rect=new Rect(crop.Left,texture.height-crop.Top-crop.Height,crop.Width,crop.Height);
            }
            else if (key.StartsWith("catalog-", StringComparison.Ordinal))
            {
                var crop=ShopCatalogDesign.FrameCrop("shop/"+key,texture.width,texture.height);
                rect=new Rect(crop.Left,texture.height-crop.Top-crop.Height,crop.Width,crop.Height);
            }
            else if (key == "background" || key == "hero-card-v2" || key == "noads-basket-v2" || key == "profile-showcase-v1" || key == "profile-leaf-v1") rect = new Rect(0, 0, texture.width, texture.height);
            else if (key.StartsWith("price-button", StringComparison.Ordinal)) rect = new Rect(109, texture.height - 605, 1985, 505);
            else if (key.StartsWith("boost-", StringComparison.Ordinal))
            {
                var cell = ShopBodyDesign.BoosterCell(key);
                if (!cell.HasValue) return Sprites[name] = null;
                int w = texture.width / 2, h = texture.height / 2;
                var crop = ShopBodyDesign.BoosterCrop(key, w, h);
                rect = new Rect(cell.Value.Column * w + crop.Left, texture.height - (cell.Value.Row * h + crop.Top + crop.Height), crop.Width, crop.Height);
            }
            else
            {
                (int Column, int Row)? cell = ShopBodyDesign.AtlasCell(key);
                if (!cell.HasValue) return Sprites[name] = null;
                int w = texture.width / 3, h = texture.height / 2;
                var crop = ShopBodyDesign.AtlasCrop(key, w, h);
                rect = new Rect(cell.Value.Column * w + crop.Left, texture.height - (cell.Value.Row * h + crop.Top + crop.Height), crop.Width, crop.Height);
            }
            Vector4 border = key.StartsWith("price-button", StringComparison.Ordinal) ? new Vector4(350, 190, 350, 190) : Vector4.zero;
            if(MetaScreenArt.Is("shop/"+key)){var b=MetaScreenArt.Borders("shop/"+key);border=new Vector4(rect.width*b.X,rect.height*b.Y,rect.width*b.X,rect.height*b.Y);}
            if(key.StartsWith("catalog-",StringComparison.Ordinal))
            {
                var b=ShopCatalogDesign.Borders("shop/"+key);
                border=new Vector4(rect.width*b.X,rect.height*b.Y,rect.width*b.X,rect.height*b.Y);
            }
            if(key=="profile-gold-v1")border=new Vector4(rect.width*.16f,rect.height*.16f,rect.width*.16f,rect.height*.16f);
            return Sprites[name] = Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
        }
    }
}
