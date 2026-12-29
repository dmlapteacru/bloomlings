namespace Bloomlings.AssetPack;

/// <summary>Shipping sizes by use, relative to the 1024 px UI quality setting. Masters are never changed.</summary>
public static class PhoneTextureProfile
{
    public static int MaxEdge(string logical, int uiEdge)
    {
        int edge = logical switch
        {
            // Atlas cells must remain large enough after cropping. Animated indexed frames are never resized.
            _ when logical.StartsWith("Assets/heromotion/", StringComparison.Ordinal) => int.MaxValue,
            "Assets/navigation/plus-v2.png" => 256,
            "Assets/navigation/wood-selected-v1.png" => 640,
            "Assets/shop/profile-leaf-v1.png" => 512,
            "Assets/shop/profile-gold-v1.png" => 768,
            "Assets/shop/noads-basket-v2.png" => 640,
            _ when logical.StartsWith("Assets/navigation/", StringComparison.Ordinal)
                || logical.StartsWith("Assets/shop/", StringComparison.Ordinal)
                || logical.StartsWith("Assets/gameplay/", StringComparison.Ordinal) => 1024,
            _ when logical.StartsWith("Assets/avatars/", StringComparison.Ordinal)
                || logical.StartsWith("Assets/badges/", StringComparison.Ordinal) => 256,
            // Slingshot+'s scene (the owner's background, four fitted tables and the logo): made at the size the page draws them; and its passage's
            // pictures, whose cells are read in their own pixels (SlingshotPassageSheet).
            _ when logical.StartsWith("Assets/decor/slingshot-", StringComparison.Ordinal) => int.MaxValue,
            // The owner's frames of Twig shooting his slingshot (twig-sling.00, .01, …: the 1120 x 1200 canvas at half size), kept as made.
            _ when logical.StartsWith("Assets/decor/twig-sling.", StringComparison.Ordinal) => int.MaxValue,
            // Home's bubbles' sheet: its cells are read in its own pixels (BubbleIdleSheet).
            "Assets/decor/bubble-idle.png" => int.MaxValue,
            // Sprig's Garden's sheets: their cells are read in their own pixels (SprigGardenDigSheet, SprigGardenGemSheet, SprigGardenPassageSheet), so they are never resized.
            "Assets/decor/garden-dig.png" or "Assets/decor/garden-gems.png" => int.MaxValue,
            // The mini-games' last chests and their opening (ChestSproutSheet, ChestPurpleSheet, ChestRedSheet, ChestOpeningSheet): cells in their own pixels too.
            "Assets/decor/chest-sprout.png" or "Assets/decor/chest-purple.png" or "Assets/decor/chest-red.png" or "Assets/decor/chest-wood.png" or "Assets/decor/chest-opening.png" => int.MaxValue,
            "Assets/decor/garden-passage.png" or "Assets/decor/garden-passage-edges.png" or "Assets/decor/garden-passage-earth.jpg" => int.MaxValue,
            // Bloom's Nectar's passage's pictures: the same (BloomNectarPassageSheet).
            "Assets/decor/nectar-passage.png" or "Assets/decor/nectar-passage-sign.png" or "Assets/decor/nectar-passage-body.jpg" => int.MaxValue,
            // Droplet Drop's passage: the sheet's cells are read in their own pixels (DropletPassageSheet), the misted glass and the leaf are at their size already.
            "Assets/decor/droplet-passage.png" or "Assets/decor/droplet-passage-leaf.png" or "Assets/decor/droplet-passage-mist.jpg" => int.MaxValue,
            // Heart Week's map (the owner's four 1080 x 2400 tiles of 2026-12-15): drawn across the screen's width, kept as made.
            _ when logical.StartsWith("Assets/decor/heartweek-map-", StringComparison.Ordinal) => int.MaxValue,
            // Egg Trail's map and sheets (Easter, tools/egg-trail): the map as Heart Week's, the sheets' cells read in their own pixels (EggTrailSheet).
            _ when logical.StartsWith("Assets/decor/eggtrail-", StringComparison.Ordinal) => int.MaxValue,
            // The event memories' photos (the profile's Memory Lane): the photo card shows them at about their own size, a 1916 px tall
            // picture squeezed to 1536 would be 866 px wide on a card of 975.
            _ when logical.StartsWith("Assets/decor/memory-", StringComparison.Ordinal) => int.MaxValue,
            // The profile frames (1254 px pictures laid over a 1254-unit canvas, so their pixel size is free) show at most about
            // 280 px on a 1080 px screen: 640 keeps them twice as sharp as drawn and takes a quarter of the memory (6 MiB each
            // decoded before, eight of them on the profile and its edit card).
            _ when logical.StartsWith("Assets/decor/frame-", StringComparison.Ordinal) => 640,
            // The owner's decor pictures are mostly big pieces of the screens now (every popup's frame, the offers' sign, scene
            // and picture, Home's heroes and bubbles, the green pills, Play's flowers): kept as made up to 1536 px, never
            // squeezed to an icon's 384 and stretched back on the phone (the owner, 2026-12-15: the frame "blurry, a soap box").
            _ when logical.StartsWith("Assets/decor/", StringComparison.Ordinal) => 1536,
            _ when logical.StartsWith("Assets/icons/", StringComparison.Ordinal) => 384,
            _ when logical.StartsWith("Assets/characters/", StringComparison.Ordinal) => logical.EndsWith("/group.png", StringComparison.Ordinal) ? 1024 : 512,
            _ when logical.StartsWith("Assets/brand/", StringComparison.Ordinal) => 768,
            // Full-screen gardens retain substantially more resolution than icons. Home's sharp courtyard stays intact.
            "Assets/backgrounds/home.jpg" => 1846,
            // The Scene Album's layers (spec 007) share one 853 x 1844 canvas and show at about that size: kept as made.
            _ when logical.StartsWith("Assets/album/", StringComparison.Ordinal) => int.MaxValue,
            _ when logical.StartsWith("Assets/backgrounds/", StringComparison.Ordinal) => 1600,
            _ => int.MaxValue,
        };
        return edge == int.MaxValue ? edge : Math.Max(1, (int)Math.Round(edge * (uiEdge / 1024.0)));
    }

    public static (int Width, int Height) Size(string logical, int width, int height, int uiEdge)
    {
        double scale = Math.Min(1, MaxEdge(logical, uiEdge) / (double)Math.Max(width, height));
        return (Math.Max(1, (int)Math.Round(width * scale)), Math.Max(1, (int)Math.Round(height * scale)));
    }
}
