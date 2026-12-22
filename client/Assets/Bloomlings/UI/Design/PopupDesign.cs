using System;
namespace Bloomlings.Client.UI.Design
{
    /// <summary>Calm game windows: one ivory surface, honey wood, Lilita headings, one primary action.</summary>
    public static class PopupDesign
    {
        public const string SoundIcon="navigation/settings-sound",HapticsIcon="navigation/settings-haptics";
        public static bool SettingsIcon(string name)=>name==SoundIcon || name==HapticsIcon;
        public static (int Left,int Top,int Width,int Height) SettingsCrop(string name,int w,int h)
        { Box b=name==SoundIcon?new Box(88,153,860,760):new Box(951,113,1731,772);return ((int)(b.Left*w/1774),(int)(b.Top*h/887),(int)(b.Width*w/1774),(int)(b.Height*h/887)); }
        /// <summary>
        /// The Settings card's rows, 126 units each, 12 apart: the switches Sound and Haptics. The walkers' row (Classic,
        /// Creatures, Heroes; the owner, 2026-11-04) and the symbols mode's (spec 006 FR-047) went on 2026-12-19.
        /// </summary>
        public const int SettingsRows=2;
        public const float SettingsRowsHeight=SettingsRows*126+(SettingsRows-1)*12;
        public const float SettingsContent=12+SettingsRowsHeight+20+DesignTokens.Size.TouchMin+12+DesignTokens.Size.TouchMin+24+2*DesignTokens.Size.CardSecondaryHeight+18+30;
        public const string Header="navigation/popup-title-v1";
        public static (int Left,int Top,int Width,int Height) HeaderCrop(int w,int h)=>((int)(14f*w/2172),(int)(136f*h/724),(int)(2144f*w/2172),(int)(431f*h/724));
        /// <summary>
        /// Every popup's card since the owner's word of 2026-12-22 ("change it to the cream one everywhere"): his cream card of
        /// Bloom Rewards (<see cref="OwnerPictures.BloomRewardsCard"/>, a cream slab with a raised rim), stretched by its middle
        /// (<see cref="BloomRewardsLook.CardSliceX"/>, <see cref="BloomRewardsLook.CardSliceY"/>), its corners scaled with the
        /// card's width (<see cref="BloomRewardsLook.CardUnits"/> units across). This is one unit of it on
        /// <paramref name="card"/>.
        /// </summary>
        public static float CardUnit(Box card) => card.Width / BloomRewardsLook.CardUnits;

        /// <summary>The cream card's raised rim and the corner radius of the flat panel inside it (units, <see cref="CardUnit"/>).</summary>
        public const float CardRim = 24f, CardPanelRadius = 82f;

        /// <summary>The flat panel inside the cream card's rim, where a scene or a glow may lie.</summary>
        public static Box Panel(Box card) => card.Inset(CardRim * CardUnit(card));

        /// <summary>The corner radius of <see cref="Panel"/>.</summary>
        public static float PanelRadius(Box card) => CardPanelRadius * CardUnit(card);

        /// <summary>The height the picture's corner piece is drawn at on <paramref name="card"/>, never past the card's middle.</summary>
        public static float CardCorner(Box card) => Math.Min(card.Height * 0.45f, BloomRewardsLook.CardBorderUnits * CardUnit(card));

        /// <summary>
        /// The orange frame every popup had from the owner's word of 2026-12-13 to 2026-12-22, kept for the mini-games' small
        /// cards (the garden's shovel and its like, <see cref="OwnerPictures.GardenCard"/>) and the design lab: the
        /// owner's orange frame made for the offers (<see cref="OfferLook.FramePicture"/>, 1093 × 1356, the owner's file at its own size, a thin gold inner
        /// line, flowers at its bottom corners), stretched by its middle round a cream panel drawn under it. Its corners
        /// keep <see cref="OfferLook.FrameSliceX"/> / <see cref="OfferLook.FrameSliceY"/> of the picture and scale with the
        /// card's width (at most half its height); the rim (the picture's inner edge, 43 px of a 162 px corner) and the
        /// inner corner (60 px) scale with them.
        /// </summary>
        public static PopupFrameParts OrangeFrame(Box card)
        {
            const float PictureWidth = 1093f, PictureHeight = 1356f, RimPixels = 52f, InnerRadiusPixels = 73f;
            float cornerX = OfferLook.FrameSliceX * PictureWidth, cornerY = OfferLook.FrameSliceY * PictureHeight;
            float scale = Math.Min(card.Width / PictureWidth, card.Height * 0.49f / cornerY);
            scale = Math.Min(scale, card.Width * 0.49f / cornerX);
            return new PopupFrameParts(cornerX * scale, cornerY * scale, RimPixels * scale, InnerRadiusPixels * scale);
        }

        /// <summary>The cream panel under the orange frame: a little under its rim, so no gap shows at the inner corners.</summary>
        public static Box OrangePanel(Box card, PopupFrameParts parts) => card.Inset(parts.Rim * 0.7f);

        /// <summary>The cream panel's corner radius (the frame's inner corner, grown by the part of the rim it runs under).</summary>
        public static float OrangePanelRadius(PopupFrameParts parts) => parts.InnerRadius + (parts.Rim * 0.3f);

        public const string Frame = "navigation/popup-frame-v1";
        public const float BorderX = .09f, BorderY = .13f;
        public static TypeStyle Title => PrimaryActionDesign.Type(DesignTokens.Type.Title) with { Size = 62 };
        public static TypeStyle Label => PrimaryActionDesign.Type(DesignTokens.Type.ButtonSecondary);
        /// <summary>A popup's plain text action (the confirmations' Cancel; the owner, 2026-12-18): the button letters, smaller.</summary>
        public static TypeStyle TextAction => Label with { Size = 42 };
        public const float PauseContent = 24 + DesignTokens.Size.CardPrimaryHeight + 30 + 210 + 24;
        public static Box PauseResume(Box body, float unit) => ScreenLayout.CardButton(body, body.Top + 24 * unit, true, unit);
        public static Box PauseTray(Box body, float unit) { Box resume = PauseResume(body, unit); return new Box(body.Left, resume.Bottom + 30 * unit, body.Right, resume.Bottom + 240 * unit); }
        public static Box CellIcon(Box cell) => Box.FromCenter(cell.CenterX,cell.Top + cell.Height * .29f,cell.Height * .53f,cell.Height * .53f);
        public static Box CellLabel(Box cell) => new Box(cell.Left + cell.Width * .04f,cell.Top + cell.Height * .54f,cell.Right - cell.Width * .04f,cell.Bottom - cell.Height * .18f);
        // The pause card's Restart, Settings and Home in the owner's blue look (the owner, 2026-12-16: "apply the new buttons"):
        // no cream tray behind them, each its button over its name.
        public static Box ControlIcon(Box cell) => Box.FromCenter(cell.CenterX,cell.Top + cell.Height * .37f,cell.Height * .66f,cell.Height * .66f);
        public static Box ControlLabel(Box cell) => new Box(cell.Left + cell.Width * .04f,cell.Top + cell.Height * .74f,cell.Right - cell.Width * .04f,cell.Bottom);
        public static Box RecoveryIcon(Box cell) => Box.FromCenter(cell.CenterX,cell.Top+cell.Height*.24f,cell.Height*.36f,cell.Height*.36f);
        public static Box RecoveryLabel(Box cell) => new Box(cell.Left+cell.Width*.04f,cell.Top+cell.Height*.43f,cell.Right-cell.Width*.04f,cell.Top+cell.Height*.65f);
        public static Box RecoveryTray(JamCardRegions r) => r.Choices.Count == 0 ? new Box(r.Well.Left,r.Well.Bottom,r.Well.Right,r.Well.Bottom) : new Box(r.Well.Left,r.Choices[0].Top-r.W*.025f,r.Well.Right,r.Choices[r.Choices.Count-1].Bottom+r.W*.025f);
        public static (int Left,int Top,int Width,int Height) Crop(int width,int height) => ((int)(45f*width/1489),(int)(68f*height/1056),(int)(1400f*width/1489),(int)(922f*height/1056));
    }

    /// <summary>
    /// The orange frame's sizes on one card (<see cref="PopupDesign.OrangeFrame"/>): its corners' width and height
    /// (kept whole when it stretches), its rim and its inner corner's radius.
    /// </summary>
    public sealed record PopupFrameParts(float CornerX, float CornerY, float Rim, float InnerRadius);
}
