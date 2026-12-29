using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Variants;
using NUnit.Framework;

namespace Bloomlings.Client.Tests
{
    /// <summary>The design board's visual tokens (spec 002 FR-005, FR-026; contracts/design-tokens.md).</summary>
    public class DesignTokensTests
    {
        [Test]
        public void TokenNames_AreUnique_AndMatchTheContract()
        {
            // 63 of spec 002, 26 garden colors of spec 003 (contracts/garden-tokens.md) and 39 material, UI and foliage
            // colors of spec 005 (contracts/look.md §1.2), the 5 clearing-style colors (§6.12), and the 3 water colors of
            // the round levels' streams (spec 006 contracts/presentation.md), and the 2 colors of Home's floating buttons
            // (ui.promo.badge, ui.promo.badge_label; the owner, 2026-10-31), and the 7 colors of Home's round bubbles
            // (ui.bubble.*; the owner's screenshots of 2026-12-14), and Home's dark header pill (ui.header.pill; the owner's
            // Home mockup of 2026-12-14), and the 18 colors of the progress bars' tints (ui.progress.<tint>.top / fill / deep; the
            // owner's word of 2026-12-15), and the 8 colors of Slingshot+'s volumes' light (minigame.volume.*; the owner's
            // request of 2026-12-15), and the 11 colors of the offer looks (ui.offer.glass*, ui.offer.rim_*, ui.offer.logo_*;
            // the owner's word of 2026-12-15), and the 7 colors of Sprig's Garden's gems (minigame.garden.gem.*; the owner's
            // mockup of 2026-12-15), and the 4 colors of Heart Week's soft tooltip (ui.heartweek.tip_*; the owner's word of
            // 2026-12-15), and the 5 colors of Bloom's Nectar's marks and places (minigame.nectar.*; the owner's mockup of
            // 2026-12-16), and the 3 colors of the Scene Album's All Scenes (ui.album.pill, ui.album.pill_line, ui.album.done;
            // the owner's mockup of 2026-12-16), and the 3 colors of its page turn (ui.album.page_back, page_fold, page_edge;
            // the owner's word of 2026-12-16), and the 5 colors of the Leaderboard page (ui.leaderboard.bg, ui.leaderboard.tab,
            // tab_gold, tab_silver, tab_bronze; the owner's word of 2026-12-16), and its 4 more of the owner's mockup of that
            // day (ui.leaderboard.tab_you, row_you, timer, caption), and the 42 colors of Home's team and its editor "My Glade"
            // (ui.team.*; the owner's mockup of 2026-12-17), and the 9 colors of the Shop's and the profile's tabs (ui.tabs.*;
            // the owner's mockups of 2026-12-18; their plaques and round buttons keep ShopBodyDesign's own colors), and the 3 of
            // Edit profile's raised track (ui.tabs.raised*; the owner's request of 2026-12-18 to come closer to them), and the 12
            // of Rooftop Romance (minigame.rooftop.*: the plum round the scene, the logo's pink and outline, the hearts, the
            // pointing hand's circle, a chest's tooltip; the owner's scene, example and screenshot of 2026-12-18), and the 12 hoop
            // colours of Butterfly Catch's own nets (minigame.butterfly.net.<shape>; the owner's word of 2026-12-19), and the 15 of
            // Flower Pop (minigame.flowerpop.*: the water's stand-in, the title, the plaques' letters, the numbers, the sakura
            // wave's foam, the shadows, the ripple and the veil; the owner's pack of 2026-12-19), and the 14 of Treasure Trail
            // (minigame.treasure.*; the owner's pack "V5 Light" of 2026-12-19), and the 18 of Earth Day (minigame.earthday.*: the
            // green round the scene, the logo, the shovels' letters, the hand's circle, the tooltip, the finale's black, the hint
            // ring and the sketch's paper; the owner's park of 2026-12-20), and the 2 of the Bloom Pass' divider (ui.bloompass.disc_rim,
            // dim; the owner's word of 2026-12-21), the 5 of the mini-games' chest opening (minigame.chest.*: its letters), the 4 of
            // the passage between Sprig's gardens (minigame.garden.carve*, .earth), the 7 of Droplet Drop's (minigame.droplet.*: the
            // misted glass and its edge, a shade, the lights, the clear window and its rim) and the 3 of the one between Bloom's
            // Nectar's recipes (minigame.nectar.sign_ink, .sign_words, .flood) and the dusk of the one between Twig's tables
            // (minigame.slingshot.veil; the owner's words of 2026-12-23), and the 7 of the draft clearing styles (fx.ufo.*, fx.ninja.*;
            // the owner's word of 2026-12-24), and the 26 of the profile's plaques and Memory Lane (ui.profile.count, .count_line, .soft,
            // .goals, .glow, .bar*, .done*, ui.memory.*: the photos' paper, tape, inks, places and stamps; the owner's word of 2026-12-24), and the 3 of a reward
            // card's tooltip (ui.reward.tip_*: its face, line and letters; the owner's word of 2026-12-25), and the 5 of Egg Trail (ui.eggtrail.*:
            // its sky, sand, crack, the number's ink and the dusk round the golden egg; the owner's word of 2026-12-25), and the 6 of Summer Bingo (ui.bingo.*:
            // the drawings' paper, a won place, the green ring and its deeper edge, the dusk behind a picture in front, the gold of a picture lit up by the draw; the owner's words of 2026-12-26),
            // and the dark of a claimed reward's show (ui.reward.show.dark), and the 9 of the challenge pages (challenge.gold, luckycatch.*, movienight.*: the gold of their outlines, each page's dark ink and
            // its panel's colour, the dusk behind a chest, the fish's pill, the evening's grass and the strip's lit frame; the owner's words of 2026-12-29); without the 14 the explainer had while it pointed at its page (the owner's words of 2026-12-28).
            Assert.That(DesignTokens.Colors.All.Count, Is.EqualTo(507));
            Assert.That(DesignTokens.Colors.All.Keys, Has.Member("wood.light").And.Member("stone.face").And.Member("parchment.line").And.Member("ray.light").And.Member("foliage.deep"));
            Assert.That(DesignTokens.Type.All.Select(t => t.Name).Distinct().Count(), Is.EqualTo(DesignTokens.Type.All.Count));
            Assert.That(DesignTokens.Type.All.All(t => t.Min > 0f && t.Min <= t.Size), Is.True);
        }

        [Test]
        public void BodyText_ReachesFourAndAHalfToOne_OnPanels()
        {
            Assert.That(Rgba.Contrast(DesignTokens.Colors.TextPrimary, DesignTokens.Colors.SurfacePanel), Is.GreaterThanOrEqualTo(4.5));
            Assert.That(Rgba.Contrast(DesignTokens.Colors.TextPrimary, DesignTokens.Colors.ButtonSecondary), Is.GreaterThanOrEqualTo(4.5));
            Assert.That(Rgba.Contrast(DesignTokens.Colors.TextPrimary, DesignTokens.Colors.SurfaceRowHighlight), Is.GreaterThanOrEqualTo(4.5));
            Assert.That(Rgba.Contrast(DesignTokens.Colors.TextSecondary, DesignTokens.Colors.SurfacePanel), Is.GreaterThanOrEqualTo(4.5));
        }

        [Test]
        public void LargeTextOnColor_ReachesThreeToOne_WithItsOutline()
        {
            // White bold text with the dark outline on the colored pills, badges and buttons (large text: 3:1). The
            // outline darkens the glyph edge, so the fill is checked against the outline-mixed background.
            var backgrounds = new Dictionary<string, Rgba>
            {
                ["badge.hard"] = DesignTokens.Colors.BadgeHard,
                ["badge.super_hard"] = DesignTokens.Colors.BadgeSuperHard,
                ["badge.count"] = DesignTokens.Colors.BadgeCount,
                ["button.dark"] = DesignTokens.Colors.ButtonDark,
                ["booster.shuffle"] = DesignTokens.Colors.BoosterShuffle,
            };
            foreach (KeyValuePair<string, Rgba> background in backgrounds)
            {
                Assert.That(Rgba.Contrast(DesignTokens.Colors.TextOnColor, background.Value), Is.GreaterThanOrEqualTo(3.0), background.Key);
            }

            // The light pills and the green button carry outlined text: their outline color must reach 3:1 on white.
            Assert.That(Rgba.Contrast(DesignTokens.Colors.TextOutline.Over(DesignTokens.Colors.ButtonPrimary), DesignTokens.Colors.TextOnColor), Is.GreaterThanOrEqualTo(3.0));
        }

        [Test]
        public void VariantSymbols_ReachThreeToOne_OnTilesAndPods()
        {
            foreach (VariantInfo variant in VariantCatalog.Default.All)
            {
                Rgba color = Rgba.FromHex(variant.ColorHex);
                Assert.That(Rgba.Contrast(color.Ink, color), Is.GreaterThanOrEqualTo(3.0), variant.Id.Key + " tile");
                Assert.That(Rgba.Contrast(color.Ink, DesignTokens.TileTop(color)), Is.GreaterThanOrEqualTo(3.0), variant.Id.Key + " tile top");
            }
        }

        [Test]
        public void Backdrop_StaysLight_ForEveryTheme()
        {
            foreach ((string background, string accent) in new[] { ("#F5F2E6", "#DDEBCF"), ("#E8F1F2", "#CFE3E8"), ("#F6EDE2", "#EAD8C3"), ("#E3E3F0", "#CACBE3") })
            {
                BackdropColors colors = DesignTokens.Backdrop(background, accent);
                Assert.That(colors.SkyTop.Luminance, Is.GreaterThan(0.5), background);
                Assert.That(colors.SkyBottom.Luminance, Is.GreaterThan(0.7), background);
                Assert.That(colors.HillNear.Luminance, Is.GreaterThan(0.4), background);
            }
        }

        [Test]
        public void Hex_RoundTrips()
        {
            Assert.That(Rgba.FromHex("#5DBB46").Hex, Is.EqualTo("#5DBB46"));
            Assert.That(Rgba.FromHex("#1E24308C").A, Is.EqualTo(0x8C));
        }
    }
}
