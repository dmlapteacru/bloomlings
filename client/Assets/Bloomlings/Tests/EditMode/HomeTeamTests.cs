using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.UI.Design;
using NUnit.Framework;
using UnityEngine;

namespace Bloomlings.Client.Tests
{
    /// <summary>
    /// Home's team (the owner's mockup and skin takes of 2026-12-17): the team's line, the mockup's schemes, the editor, a hero's
    /// take player, who comes out on the win (the doc's §9), the takes' frames and the pictures' records.
    /// </summary>
    public class HomeTeamTests
    {
        /// <summary>The mockup's four: the team without the fifth, the owner's 3D model of Sprig (2026-12-22).</summary>
        private static HomeTeam Four()
        {
            HomeTeam team = HomeTeam.Default();
            team.Set(4, false);
            return team;
        }

        [Test]
        public void TheFifth_ComesToAnOlderTeam_AndStandsBesideTheVideoSprig()
        {
            HomeTeam old = HomeTeam.Parse("on=1011;skin=2,0,1,0;order=2103");
            Assert.That(old.Active, Is.EqualTo(new[] { 0, 2, 3, 4 }), "an older line keeps its heroes and gets the fifth");
            Assert.That(old.SkinOf(0) == 2 && old.SkinOf(2) == 1 && old.SkinOf(4) == 0 && old.PlaceOf(2) == 0 && old.PlaceOf(4) == 4, Is.True);
            Assert.That(HomeTeam.Parse(old.Format()), Is.EqualTo(old));
            HomeTeam gone = HomeTeam.Default();
            gone.Set(4, false);
            Assert.That(HomeTeam.Parse(gone.Format()).IsOn(4), Is.False, "taken off, it stays off");

            foreach (bool edit in new[] { false, true })
            {
                IReadOnlyList<TeamSpot> five = HomeTeamLineup.Spots(HomeTeam.Default(), edit);
                Assert.That(five.Select(s => s.Hero), Is.EqualTo(new[] { 0, 1, 2, 3, 4 }));
                Assert.That(five[4].Y == five[0].Y && five[4].Height == five[0].Height && five[4].X > five[0].X, Is.True, "side by side, the same size");
                Assert.That(five.Skip(1).Take(3).All(s => s.Y < five[0].Y), Is.True, "the others behind");
            }

            HomeTeam pair = HomeTeam.Default();
            pair.Set(1, false);
            IReadOnlyList<TeamSpot> without = HomeTeamLineup.Spots(pair, false);
            Assert.That(without.Select(s => s.Hero), Is.EqualTo(new[] { 0, 2, 3, 4 }));
            Assert.That(without[0].Y == without[3].Y && without[0].Height == without[3].Height, Is.True, "with Bloom gone the two stay side by side");
            pair.Set(2, false);
            pair.Set(3, false);
            Assert.That(HomeTeamLineup.Spots(pair, false).Select(s => s.Hero), Is.EqualTo(new[] { 0, 4 }), "the two Sprigs alone: the video one at the left");
            HomeTeam swapped = HomeTeam.Default();
            swapped.Swap(0, 4);
            Assert.That(HomeTeamLineup.Spots(swapped, false).Select(s => s.Hero), Is.EqualTo(new[] { 4, 1, 2, 3, 0 }));

            HeroVideoLook model = HomeTeamTakes.Find("team-sprig-3d")!;
            Assert.That(model.Actions, Is.EqualTo(new[] { HeroVideoAction.Special, HeroVideoAction.Joy, HeroVideoAction.Wave }));
            Assert.That(HomeTeamCatalog.Heroes[4].Skins.Single().WaveKey, Is.Not.Null, "its card offers the wave");
        }

        [Test]
        public void TheTeam_StartsWithEveryone_AndKeepsItsLine()
        {
            HomeTeam team = HomeTeam.Default();
            Assert.That(team.Active, Is.EqualTo(new[] { 0, 1, 2, 3, 4 }));
            Assert.That(team.Format(), Is.EqualTo("on=11111;skin=0,0,0,0,0;order=01234"));
            Assert.That(HomeTeam.Parse("on=1111;skin=0,0,0,0"), Is.EqualTo(team), "an older line keeps the mockup's places");
            Assert.That(HomeTeam.Parse("on=1111;skin=0,0,0,0;order=0113"), Is.EqualTo(HomeTeam.Default()), "places are a permutation");
            Assert.That(team.Set(1, false), Is.True);
            Assert.That(HomeTeam.Parse(team.Format()), Is.EqualTo(team));
            Assert.That(HomeTeam.Parse("on=0000;skin=0,0,0,0"), Is.EqualTo(HomeTeam.Default()), "never an empty team");
            Assert.That(HomeTeam.Parse("on=1111;skin=0,9,0,0"), Is.EqualTo(HomeTeam.Default()), "no skin it does not have");
            Assert.That(HomeTeam.Parse("on=1111;skin=0,2,1,0").SkinOf(1), Is.EqualTo(2), "a skin it has");
            Assert.That(HomeTeam.Parse("on=1111;skin=4,5,3,3").SkinOf(1), Is.EqualTo(5), "Bloom's sixth");
            Assert.That(HomeTeam.Parse("on=1111;skin=5,0,0,0"), Is.EqualTo(HomeTeam.Default()), "Sprig has five");
            Assert.That(HomeTeam.Parse("junk"), Is.EqualTo(HomeTeam.Default()));
            Assert.That(HomeTeam.Parse(null), Is.EqualTo(HomeTeam.Default()));
        }

        [Test]
        public void TheLastHero_StaysOnHome()
        {
            HomeTeam team = Four();
            Assert.That(team.Set(0, false) && team.Set(1, false) && team.Set(2, false), Is.True);
            Assert.That(team.Set(3, false), Is.False);
            Assert.That(team.Active, Is.EqualTo(new[] { 3 }));
        }

        [Test]
        public void TheLineup_FollowsTheMockupsSchemes()
        {
            HomeTeam team = Four();
            foreach (bool edit in new[] { false, true })
            {
                IReadOnlyList<TeamSpot> four = HomeTeamLineup.Spots(team, edit);
                Assert.That(four.Select(s => s.Hero), Is.EqualTo(new[] { 0, 1, 2, 3 }), "the diamond: Sprig in front, Bloom behind, Twig right, Drop left");
                Assert.That(four[0].Y, Is.GreaterThan(four.Skip(1).Max(s => s.Y)), "the front one nearest");
                Assert.That(four[2].X > four[0].X && four[3].X < four[0].X, Is.True);
            }

            HomeTeam three = Four();
            three.Set(1, false);
            Assert.That(HomeTeamLineup.Spots(three, false).Select(s => s.Hero), Is.EqualTo(new[] { 0, 3, 2 }), "the triangle keeps Drop at the left, as the mockup's");
            HomeTeam two = Four();
            two.Set(0, false);
            two.Set(1, false);
            Assert.That(HomeTeamLineup.Spots(two, false).Select(s => s.Hero), Is.EqualTo(new[] { 3, 2 }), "Drop before Twig");
            HomeTeam solo = Four();
            solo.Set(0, false);
            solo.Set(1, false);
            solo.Set(2, false);
            Assert.That(HomeTeamLineup.Spots(solo, false).Single().X, Is.EqualTo(HomeTeamLineup.PageWidth / 2f), "alone in the middle");
        }

        [Test]
        public void ASwap_ExchangesTwoHeroesPlaces_OnEveryScheme()
        {
            HomeTeam team = Four();
            team.Swap(0, 2);
            Assert.That(team.PlaceOf(2), Is.EqualTo(0));
            Assert.That(HomeTeamLineup.Spots(team, false).Select(s => s.Hero), Is.EqualTo(new[] { 2, 1, 0, 3 }), "Twig in front, Sprig at the right");
            Assert.That(HomeTeam.Parse(team.Format()), Is.EqualTo(team), "kept in the line");
            team.Set(1, false);
            Assert.That(HomeTeamLineup.Spots(team, false).Select(s => s.Hero), Is.EqualTo(new[] { 2, 3, 0 }), "with three too");
            team.Set(3, false);
            IReadOnlyList<TeamSpot> two = HomeTeamLineup.Spots(team, false);
            Assert.That(two.Single(s => s.Hero == 0).X, Is.GreaterThan(two.Single(s => s.Hero == 2).X), "and with two: Sprig at the right");

            var editor = new HomeTeamEditor(HomeTeam.Default());
            editor.Open(0);
            Assert.That(editor.SwapWith(3), Is.False, "only after Swap");
            editor.ToggleSwap();
            Assert.That(editor.Swapping, Is.True);
            Assert.That(editor.SwapWith(3), Is.True);
            Assert.That(editor.Team.PlaceOf(3) == 0 && editor.Team.PlaceOf(0) == 3 && !editor.Swapping, Is.True, "Drop in front, Sprig at the left");
            editor.ToggleSwap();
            Assert.That(editor.SwapWith(0), Is.False, "the selected hero itself stops the waiting");
            Assert.That(editor.Swapping, Is.False);
        }

        [Test]
        public void ThePlaces_StandBetweenTheBarAndPlay_AndTheEditorsFieldOverThePanel()
        {
            HomeTeam team = HomeTeam.Default();
            IReadOnlyList<TeamPlace> home = HomeTeamLook.Home(team, 1080f, 420f, 1720f, _ => 0.7f);
            Assert.That(home.All(p => p.Y <= 1720f + 0.5f && p.Box.Top > 420f && p.Box.Left >= 0f && p.Box.Right <= 1080f), Is.True);
            foreach ((float w, float h, float top, float bottom) in new[] { (1080f, 2340f, 110f, 63f), (1080f, 1920f, 72f, 0f), (1080f, 2520f, 120f, 70f) })
            {
                var screen = new Box(0f, 0f, w, h);
                TeamEditorRegions g = HomeTeamLook.Regions(screen, new Box(0f, top, w, h - bottom));
                Assert.That(g.Title.Top >= top && g.Glass.Bottom < g.HintY && g.Field.Bottom <= g.Panel.Top + 0.5f, Is.True);
                Assert.That(g.Done.Bottom <= h - bottom && g.Cancel.Right < g.Done.Left && g.Cards.Bottom < g.Done.Top, Is.True);
                IReadOnlyList<TeamPlace> edit = HomeTeamLook.Editor(team, g, w, _ => 0.7f);
                Assert.That(edit.All(p => p.Box.Top >= g.Field.Top - 0.5f && p.Y <= g.Field.Bottom + 0.5f), Is.True, "in the field " + h);
            }

            IReadOnlyList<TeamPlace> order = HomeTeamLook.FarToNear(home);
            Assert.That(order.Last().Hero, Is.EqualTo(0), "the front hero drawn last");
            Assert.That(HomeTeamLook.Glide(0f), Is.EqualTo(0f));
            Assert.That(HomeTeamLook.Glide(HomeTeamLook.GlideSeconds), Is.EqualTo(1f));
        }

        [Test]
        public void TheEditor_WorksOnACopy_UntilDone()
        {
            HomeTeam saved = Four();
            var editor = new HomeTeamEditor(saved);
            editor.Open(2);
            Assert.That(editor.Selected, Is.EqualTo(2));
            Assert.That(editor.Remove(), Is.EqualTo(2));
            Assert.That(editor.Selected, Is.EqualTo(0), "the first one left is selected");
            Assert.That(saved.IsOn(2), Is.True, "the saved team is untouched");
            editor.Cancel();
            Assert.That(editor.Team.IsOn(2), Is.True, "Cancel drops the edits");
            Assert.That(editor.Remove(), Is.EqualTo(0), "the selected hero comes off");
            HomeTeam kept = editor.Commit();
            Assert.That(kept.Active, Is.EqualTo(new[] { 1, 2, 3 }));
            editor.Choose(0);
            Assert.That(editor.Team.IsOn(0) && editor.Selected == 0, Is.True, "a badge's plus brings a hero back");
            foreach (int hero in new[] { 0, 1, 2 })
            {
                editor.Choose(hero);
                editor.Remove();
            }

            Assert.That(editor.CanRemove, Is.False);
            Assert.That(editor.Remove(), Is.EqualTo(-1), "the last one stays");
        }

        [Test]
        public void EveryHero_HasItsTake_WithThePoseAndTheThreeActions()
        {
            Assert.That(HomeTeamCatalog.Heroes.Select(h => h.Family), Is.EqualTo(new[] { Core.Variants.Family.Sprig, Core.Variants.Family.Bloom, Core.Variants.Family.Twig, Core.Variants.Family.Drop, Core.Variants.Family.Sprig }));
            string frames = Path.Combine(Application.dataPath, "..", "..", "playtest", "herovideo");
            Assert.That(HomeTeamCatalog.Heroes.Select(h => h.Skins.Count), Is.EqualTo(new[] { 5, 6, 4, 4, 1 }),
                "each hero's everyday skin, its Valentine's and its Easter's (2026-12-17), then the takes of 2026-12-18; the 3D model has the one");
            foreach (TeamHero hero in HomeTeamCatalog.Heroes)
            {
                Assert.That(hero.Skins.Select(s => s.Take).Distinct().Count(), Is.EqualTo(hero.Skins.Count), "a take a skin");
                foreach (TeamSkin skin in hero.Skins)
                {
                    HeroVideoLook look = HomeTeamTakes.Find(skin.Take)!;
                    Assert.That(look, Is.Not.Null, skin.Take);
                    Assert.That(look.Family, Is.EqualTo(hero.Family));
                    Assert.That(look.Pose.HasValue, Is.True, "the Home Pose");
                    Assert.That(look.Actions, Is.EqualTo(skin.WaveKey == null ? new[] { HeroVideoAction.Special, HeroVideoAction.Joy } : new[] { HeroVideoAction.Special, HeroVideoAction.Joy, HeroVideoAction.Wave }), "Special and Joy to pick, in the take's order");
                    Assert.That(look.Clip(HeroVideoAction.Idle).Frames.Count, Is.GreaterThan(look.Fps / 4), "an idle (Twig at the beach only blinks, 0.3 s)");
                    foreach (HeroVideoFrame frame in look.AllFrames().Append(look.Pose!.Value))
                    {
                        Assert.That(File.Exists(Path.Combine(frames, frame.Name + ".webp")), Is.True, frame.Name + " (lossy WebP, the owner's choice of 2026-12-17)");
                    }
                }
            }
        }

        [Test]
        public void APlayer_RestsOnThePose_PlaysOnePickAtATime_AndComesBack()
        {
            HeroVideoLook look = HomeTeamTakes.Find("team-twig-scarf")!;
            var player = new TeamHeroPlayer(look, 0f, 3, autoIdle: false);
            Assert.That(player.Pose(1f).Frame.Name, Is.EqualTo(look.Pose!.Value.Name), "on the pose");
            Assert.That(player.Play(HeroVideoAction.Joy, 1f), Is.True);
            Assert.That(player.Play(HeroVideoAction.Special, 1.1f), Is.False, "busy");
            float end = player.EndsAt(1.1f);
            Assert.That(end, Is.EqualTo(1f + (look.Clip(HeroVideoAction.Joy).Frames.Count / (float)look.Fps)).Within(1e-3f));
            player.Update(end + 1f);
            Assert.That(player.Busy, Is.False);
            Assert.That(player.Pose(end + 1f).Frame.Name, Is.EqualTo(look.Pose!.Value.Name), "back on the pose");

            var home = new TeamHeroPlayer(look, 0f, 1);
            home.Update(TeamHeroPlayer.FirstIdle + TeamHeroPlayer.IdleSpread + 0.01f);
            Assert.That(home.Playing, Is.EqualTo(HeroVideoAction.Idle), "the idle by itself now and then");
        }

        [Test]
        public void TheWin_TakesAHeroOfTheTeam_NeverThreeRunning()
        {
            HomeTeam team = Four();
            team.Set(1, false);
            var recent = new List<int>();
            for (int level = 1; level <= 300; level++)
            {
                int hero = HomeTeamWin.Pick(team, recent, level);
                Assert.That(team.IsOn(hero), Is.True);
                recent.Add(hero);
                if (recent.Count >= 3)
                {
                    Assert.That(recent[^1] == recent[^2] && recent[^2] == recent[^3], Is.False);
                }
            }

            Assert.That(new[] { 0, 2, 3 }.All(h => recent.Count(x => x == h) > 60), Is.True, "the same release about as often");
            HomeTeam solo = Four();
            solo.Set(0, false);
            solo.Set(1, false);
            solo.Set(2, false);
            Assert.That(HomeTeamWin.Pick(solo, new[] { 3, 3 }, 7), Is.EqualTo(3), "alone, it comes out every time");
        }

        [Test]
        public void ThePictures_AreInTheDecorFolder_WithTheirSlotsAndRecords()
        {
            string folder = Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "Resources", OwnerPictures.DecorFolder);
            string notices = File.ReadAllText(Path.Combine(Application.dataPath, "..", "THIRD_PARTY_NOTICES.md"));
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Bloomlings", "Art", "Decor", "SOURCE.md"));
            foreach (string picture in HomeTeamCatalog.WardrobePictures().Append(OwnerPictures.LooksBubble).Append(SkinSlices.PillBlue.Picture).Append(SkinSlices.PillRed.Picture))
            {
                string file = picture + ".png";
                Assert.That(File.Exists(Path.Combine(folder, file)), Is.True, file);
                Assert.That(notices, Does.Contain("| `client/Assets/Bloomlings/Art/Decor/Resources/Decor/" + file + "` |"), file);
                Assert.That(source, Does.Contain("`" + file + "`"), file);
                Assert.That(picture.StartsWith("ui9-", System.StringComparison.Ordinal) || AssetSlots.Has(OwnerPictures.SlotOf(picture)), Is.True, picture);
            }

            foreach (HeroVideoLook look in HomeTeamTakes.Looks.Concat(HomeTeamWinTakes.Looks))
            {
                Assert.That(notices, Does.Contain("| `playtest/herovideo/" + look.Id + "-*.webp` |"), look.Id);
            }
        }

        [Test]
        public void TheWinsLargeCut_IsEachTakesPoseAndJoy_TheSameFramesLarger()
        {
            string frames = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "playtest", "herovideo"));
            foreach (HeroVideoLook look in HomeTeamTakes.Looks.Where(l => l.Id != "team-sprig-3d"))
            {
                HeroVideoLook large = HomeTeamWinTakes.Find(look.Id)!;
                Assert.That(large, Is.Not.Null, look.Id);
                Assert.That(large.Clip(HeroVideoAction.Joy).Frames.Count, Is.EqualTo(look.Clip(HeroVideoAction.Joy).Frames.Count), look.Id);
                Assert.That(large.Fps, Is.EqualTo(look.Fps), look.Id);
                Assert.That(large.Height, Is.GreaterThan(look.Height * 1.2f), look.Id);
                foreach (HeroVideoFrame frame in large.AllFrames().Append(large.Pose!.Value))
                {
                    Assert.That(File.Exists(Path.Combine(frames, frame.Name + ".webp")), Is.True, frame.Name);
                }
            }

            Assert.That(HomeTeamWinTakes.Find("team-sprig-3d"), Is.Null, "the 3D model keeps its own frames");
        }
    }
}
