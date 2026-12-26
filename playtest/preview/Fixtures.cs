using System;
using System.Collections;
using Bloomlings.Client.Services.Economy.Online;
using Bloomlings.Client.Services.Clock;
using Bloomlings.Content.Json;
using Newtonsoft.Json.Linq;
using Bloomlings.Client.Services.Backend;
using Bloomlings.Client.Meta.Wardrobe;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Bloomlings.Client.Meta.Clearing;
using Bloomlings.Client.Meta.DailyReward;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Config;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Packs;
using Bloomlings.Core.Definitions;
using Bloomlings.Core.Simulation;
using Bloomlings.Core.Tray;
using Bloomlings.Core.Variants;
using Bloomlings.Playtest.Design;
using Bloomlings.Solver;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;
using T = Bloomlings.Client.UI.Design.DesignTokens.Type;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>One design board frame, rendered from a scripted state of the real playtest screens.</summary>
    public sealed class Fixture
    {
        public Fixture(int number, string slug, string title, Action<SkiaPainter, string> render)
        {
            Number = number;
            Slug = slug;
            Title = title;
            Render = render;
        }

        public int Number { get; }

        public string Slug { get; }

        public string Title { get; }

        /// <summary>Draws the frame into the painter, with a fresh save in the given folder.</summary>
        public Action<SkiaPainter, string> Render { get; }
    }

    /// <summary>
    /// The scripted states of frames 1–17. They use real levels from the playtest's content and the core's solver for
    /// winning and jamming move lists.
    /// </summary>
    public static partial class Fixtures
    {
        private const float Frame = 1f / 30f;

        public static IEnumerable<Fixture> All(ContentSet content, string root)
        {
            DesignApp App(string data, bool splash = false) => new DesignApp(data, content, new Silence(), splash);

            DesignApp StackApp(string data)
            {
                var app = App(data);
                app.Meta.SkipTo(5003); app.LoadLevel(5004); CloseDemo(app); app.Level!.SkipGuide();
                return app;
            }
            yield return new Fixture(96, "counted-stack-start", "Visible same-variant stacks before clearing", (p, data) =>
            {
                var app = StackApp(data); Run(app, p, .1f);
                Expect(p.Slots.Contains("tile.stack_count"), "public stack counters are drawn");
            });
            yield return new Fixture(97, "counted-stack-five", "The counter reaches five at the actual worker arrival", (p, data) =>
            {
                var app = StackApp(data);
                var level = app.Level!;
                var cell = level.Session.Definition.Overlays.First(o => o.StackCount == 9).Cell;
                SolveResult win = new Solver.Solver().Solve(Session(content, 5004), new SolveOptions(200000));
                Expect(win.Status == SolveStatus.Solvable, "the counted-stack fixture is solvable");
                bool found = false;
                foreach (Command command in win.Trace)
                {
                    Expect(command is TapPod, "no booster for the stack fixture");
                    level.Tap(((TapPod)command).PodId);
                    for (int frame = 0; frame < 20000; frame++)
                    {
                        level.Advance(.02f);
                        if (level.Animator.Cell(cell).StackRemaining == 5) { found = true; break; }
                        if (level.Animator.Idle) break;
                    }
                    if (found) break;
                }
                Expect(found, "the animation displays 9 to 5 instead of reading the final rules count");
                Run(app, p, 0f);
            });
            yield return new Fixture(98, "large-gate-36x36", "A readable 3x3 gate on the dense board", (p, data) =>
            {
                var app = App(data); app.Meta.SkipTo(5004); app.LoadLevel(5005); CloseDemo(app); app.Level!.SkipGuide();
                Run(app, p, .1f);
                Expect(app.Level.Session.View.Specials.Single().Cells.Count == 9, "dense-board gate occupies 3x3 cells");
            });
            yield return new Fixture(99, "large-fountain-36x36", "A large fountain shows its exact target variant", (p, data) =>
            {
                var app = App(data); app.Meta.SkipTo(5005); app.LoadLevel(5006); CloseDemo(app); app.Level!.SkipGuide();
                Run(app, p, .1f);
                SpecialInfo fountain = app.Level.Session.View.Specials.Single();
                Expect(fountain.Cells.Count == 9 && fountain.Condition.Variant.HasValue, "large fountain has a visible exact-variant condition");
                Expect(p.Slots.Contains("special.fountain"), "the fountain glyph is drawn");
            });

            yield return new Fixture(90, "garden-backgrounds", "Distinct garden scenes remain available through the bundled asset loader", (p, data) =>
            {
                var app = Progressed(App(data), content, 87); CloseAll(app);
                void Scene(string picture, Action open)
                {
                    open(); CloseAll(app); p.Slots.Clear(); Run(app, p, .1f);
                    Expect(p.HasSprite(PainterBase.BackgroundPrefix + picture) && p.Slots.Contains(OwnerPictures.SlotOf(picture)),
                        "the page draws its bundled garden: " + picture);
                }
                Scene(OwnerPictures.Home, app.GoHome);
                Expect(!p.Slots.Contains("bg.home.fountain_back") && !p.Slots.Contains("bg.home.lotus"), "Home is the owner's terrace with no fountain (2026-10-31)");
                app.OpenWardrobe(); CloseAll(app); p.Slots.Clear(); Run(app, p, .1f);
                Expect(p.Slots.Contains("ui.leaderboard.background") && !p.Slots.Contains(OwnerPictures.SlotOf(OwnerPictures.Wardrobe)),
                    "the Wardrobe draws the owner's blue sprouts (2026-12-19)");
                app.OpenLeaderboard(); CloseAll(app); p.Slots.Clear(); Run(app, p, .1f);
                Expect(p.HasSprite(PainterBase.DecorPrefix + LeaderboardLeagueLook.BackgroundFile) && p.Slots.Contains("ui.leaderboard.background"),
                    "the Leaderboard draws the owner's blue sprouts (2026-12-16)");
                Scene(OwnerPictures.Collection, app.OpenCollection);
                app.OpenProfile(); CloseAll(app); p.Slots.Clear(); Run(app, p, .1f);
                Expect(p.HasSprite(PainterBase.DecorPrefix + LeaderboardLeagueLook.BackgroundFile) && p.Slots.Contains("ui.leaderboard.background"),
                    "the profile draws the owner's blue sprouts (the mockup of 2026-12-18)");
                app.OpenProfileEdit(ProfileTab.Avatar); p.Slots.Clear(); Run(app, p, .1f);
                Expect(p.Slots.Contains("ui.leaderboard.background"), "Edit profile pops up over the profile's page");
                foreach (string picture in new[] { "gameplay-daylight", "gameplay-pond", "gameplay-orchard", "gameplay-moonlit", "gameplay-fern", "gameplay-willow", "gameplay-pear", "gameplay-citrus", "gameplay-plum", OwnerPictures.Win })
                    Expect(p.HasSprite(PainterBase.BackgroundPrefix + picture), "theme and victory assets are bundled: " + picture);

                // The library finale's cover must reveal the incoming screen through its hole.
                p.BeginFrame();
                p.FillRect(new Box(0, 0, p.Width, p.Height), new Rgba(210, 17, 35));
                LotusPainter.Cover(p, .7f);
                using (var pixels = SkiaSharp.SKBitmap.Decode(p.Png()))
                {
                    var revealed = pixels.GetPixel((int)(p.Width * .75f), (int)(p.Height * .5f));
                    Expect(revealed.Red > 180 && revealed.Green < 50 && revealed.Blue < 70, "the opening iris preserves the screen underneath its cover");
                }
                app.GoHome(); CloseAll(app); Run(app, p, .4f);
            });

            foreach(var target in new[]{(109,"simple-heroes-home"),(117,"simple-heroes-fresh-home")})
            {
                var scene=target;
                yield return new Fixture(scene.Item1,scene.Item2,"All four heroes stand on Home in their stock look",(p,data)=>
                {
                    var app=App(data);if(scene.Item1!=117)app=Progressed(app,content,87);CloseAll(app);
                    app.GoHome();p.DrawnSprites.Clear();Run(app,p,.5f);
                    foreach(Family family in CharacterArt.Families)if(app.HomeMotion.Video(family)==null)Expect(p.DrawnSprites.Contains(PainterBase.HeroMotionPrefix+StockHeroArt.Home(family).Name),"Home draws the stock "+family+" (a hero of the video pilot plays its video instead)");
                    var videos=CharacterArt.Families.Select(f=>app.HomeMotion.Video(f)).Where(v=>v!=null).Select(v=>PainterBase.HeroMotionPrefix+v!.Look.Id+"-").ToList();
                    Expect(!p.DrawnSprites.Any(n=>n.StartsWith(PainterBase.HeroMotionPrefix,StringComparison.Ordinal)&&!videos.Any(v=>n.StartsWith(v,StringComparison.Ordinal))&&!StockHeroArt.AllFrames.Any(f=>PainterBase.HeroMotionPrefix+f.Name==n)&&!HeroMotion.AllFrames().Any(f=>PainterBase.HeroMotionPrefix+f==n)),"Home draws no outfit layer");
                    Expect(!p.DrawnSprites.Contains(PainterBase.HeroMotionPrefix+"twigv2-base-none"),"Home never draws the modeling-only bald base");
                });
            }
            foreach(var target in new[]{(111,"simple-sprig-win",12,Family.Sprig),(116,"simple-twig-win",13,Family.Twig)})
            {
                var scene=target;
                yield return new Fixture(scene.Item1,scene.Item2,"A real solved level uses the new victory hero",(p,data)=>
                {
                    var app=App(data);app.Meta.SkipTo(scene.Item3-1);app.LoadLevel(scene.Item3);CloseDemo(app);Run(app,p,.1f);
                    SolveResult win=new Solver.Solver().Solve(Session(content,scene.Item3),SolveOptions.Default);
                    Expect(win.Status==SolveStatus.Solvable,"the actual level is solvable");
                    p.DrawnSprites.Clear();Play(app,p,win.Trace,win.Trace.Count);Settle(app,p);Run(app,p,1.1f);
                    Expect(app.Level!.Won&&app.Meta.CurrentLevel==scene.Item3+1,"victory preserves progression");
                    // Since the owner's rule of 2026-12-17 (§9) a hero of Home's team comes out in its skin, playing its Joy, once the takes are in.
                    Expect(HomeTeamScreen.Ready(p)?p.DrawnSprites.Any(n=>n.StartsWith(PainterBase.HeroMotionPrefix+"team-",StringComparison.Ordinal)||n.StartsWith(PainterBase.HeroMotionPrefix+"win-",StringComparison.Ordinal)):p.DrawnSprites.Contains(PainterBase.HeroMotionPrefix+StockHeroArt.Front(scene.Item4).Name),"victory draws a hero of Home's team, else the stock "+scene.Item4);
                });
            }

            yield return new Fixture(142,"shop-without-cosmetics","Shop contains Shop and Animations only",(p,data)=>
            {
                var app=Progressed(App(data),content,87);CloseAll(app);app.OpenStore();Run(app,p,.1f);
                Expect(!Shows(p,PlaytestText.T("store.tab_cosmetics")),"Cosmetics tab is absent");
                Box tabs=ScreenLayout.ReferenceStore(p.Width,p.Height,p.Insets).Tabs;
                Tap(p,NavigationSkin.Segment(tabs,1,2));Run(app,p,.2f);
                Expect(app.StoreTab==1&&app.StoreMoving,"second tab opens animation previews");
                Expect(!Shows(p,PlaytestText.T("store.tab_cosmetics")),"Cosmetics stays absent");
            });

            yield return new Fixture(100, "hero-medals", "The four completed milestone heroes become wearable profile medals", (p, data) =>
            {
                var app = Progressed(App(data), content, 87); CloseAll(app);
                foreach (var hero in Core.Progression.HeroMilestones.All)
                    app.Meta.Save.Collection.Add(new CollectionEntry(hero.PictureId, 1, "preview", hero.Level));
                app.OpenProfile(); Run(app, p, .1f); app.OpenAchievements(); Run(app, p, .1f);
                var r = MemoryLaneLook.Awards(p.Width, p.Height, p.Insets);
                int medal = app.Memory.Page.ToList().FindIndex(s => s.Def.Id == "hero_sprig");
                Tap(p, r.Tile(medal, 0f)); Run(app, p, .1f);
                Expect(app.Meta.Wardrobe.Profile.Badge?.Id == "badge.achievement.hero_sprig", "the completed hero medal can be worn");
            });

            yield return new Fixture(107,"canonical-first-level","A fresh profile plays the actual small tutorial, never catalog L11",(p,data)=>
            {
                Expect(Enumerable.Range(1,2500).All(n=>content.LevelNumbers.Contains(n)),"every launch number, including tutorials, is bundled");
                for(int n=1;n<=10;n++)
                {
                    var canonical=Content.Json.DefinitionJson.Read(File.ReadAllText(Path.Combine(root,$"content/curated/level-{n:0000}.json")));
                    Expect(Content.Json.DefinitionJson.Write(content.GetLevel(n))==Content.Json.DefinitionJson.Write(canonical),"L"+n+" is its canonical tutorial");
                }
                var app=App(data);
                Expect(app.Meta.CurrentLevel==1&&app.Resolve(1)==1,"fresh progress resolves to L1");
                app.LoadLevel(1);
                Expect(app.Level!.Session.Definition.LevelNumber==1,"displayed and actual level numbers match");
                Expect(app.Level.Session.Picture.Width==11&&app.Level.Session.Picture.Height==12,"the real first board is 11x12");
                Expect(app.Level.Session.Definition.Pods.All(pod=>pod.Variant==VariantId.Leaf||pod.Variant==VariantId.Water),"the first board only uses leaf and water");
                Expect(Core.Progression.LevelMechanics.UnlocksUsed(app.Level.Session.Definition,app.Level.Session.Picture).Count==0,"L1 has no special mechanics");
                var one=content.GetLevel(1);var eleven=content.GetLevel(11);
                var sparse=new ContentSet(0,20000,new[]{one,eleven},new[]{content.GetPicture(one.Picture),content.GetPicture(eleven.Picture)});
                var broken=new DesignApp(Path.Combine(data,"missing-level"),sparse,new Silence());
                bool rejected=false;try{broken.Resolve(2);}catch(ContentIntegrityException){rejected=true;}
                Expect(rejected,"a missing in-range level is rejected instead of silently substituted");
                app.Level.SkipGuide();CloseAll(app);Run(app,p,.4f);
            });

            foreach (var garden in new[] { (Frame:101, Level:250, Name:"fern"), (Frame:102, Level:300, Name:"willow"), (Frame:103, Level:350, Name:"pear"), (Frame:104, Level:400, Name:"citrus"), (Frame:105, Level:450, Name:"plum") })
                yield return new Fixture(garden.Frame, "gameplay-"+garden.Name, "The quiet garden behind the real gameplay board", (p, data) =>
                {
                    var app = Progressed(App(data), content, garden.Level-1);
                    app.LoadLevel(garden.Level); app.Level!.SkipGuide(); app.Level.CloseDemo(); CloseAll(app);
                    Run(app, p, .4f);
                    Expect(p.Slots.Contains("bg.theme."+garden.Name), "the level uses its new garden");
                });

            yield return new Fixture(86, "gameplay-purchase-sizes", "Empty boosters show only their icons and refill plus", (p, data) =>
            {
                var app = Progressed(App(data), content, 87);
                app.Meta.Economy.Grant(5000, null);
                foreach (var booster in LevelScreen.Boosters)
                    while (app.Meta.Save.Boosters.TryUse(booster.Kind)) { }
                app.LoadLevel(88); app.Level!.SkipGuide(); app.Level.CloseDemo(); CloseAll(app);
                Run(app, p, .4f);
                foreach (var booster in LevelScreen.Boosters)
                    Expect(!Shows(p, NumberText.Group(app.Meta.Economy.Price(booster.Kind))), "gameplay booster tiles have no price labels");
            });

            yield return new Fixture(89, "booster-plus-purchase", "Refill confirmation opens immediately for every empty booster", (p, data) =>
            {
                var app = Progressed(App(data), content, 87); CloseAll(app);
                app.Meta.Economy.Grant(20000, null);
                foreach (var booster in LevelScreen.Boosters)
                    while (app.Meta.Save.Boosters.TryUse(booster.Kind)) { }
                app.LoadLevel(88); var level = app.Level!; level.SkipGuide(); level.CloseDemo();
                level.PressBooster(BoosterKind.Return, Recovery.Return);
                var confirm = ScreenLayout.PurchaseConfirm(p.Width, p.Height, p.Insets);
                foreach (var booster in LevelScreen.Boosters)
                {
                    Run(app, p, .1f);
                    Box plus = GameplaySkin.BoosterBuyPlus(level.BoosterBoxes[booster.Kind]);
                    int petals = app.Meta.Economy.Petals, price = app.Meta.Economy.Price(booster.Kind);
                    void Ask()
                    {
                        Tap(p, plus); Run(app, p, .3f);
                        Expect(app.IsOpen(Overlay.Purchase) && app.Purchase.Offer?.Petals == price && level.Targeting == null,
                            "the plus asks before targeting or using " + booster.Kind);
                        Expect(app.Meta.Economy.Petals == petals && app.Meta.Economy.Charges(booster.Kind) == 0,
                            "opening a refill spends nothing");
                    }
                    Ask(); Tap(p, confirm.Close); Run(app, p, .1f);
                    Expect(app.Meta.Economy.Petals == petals && app.Meta.Economy.Charges(booster.Kind) == 0, "Cancel buys nothing");
                    Ask(); app.Back(); Run(app, p, .1f);
                    Expect(app.Meta.Economy.Petals == petals && app.Meta.Economy.Charges(booster.Kind) == 0, "Back buys nothing");
                    Ask(); Tap(p, Box.FromCenter(confirm.Confirm.Left + confirm.Confirm.Width * .03f, confirm.Confirm.CenterY, 1, 1)); app.BuyConfirmed();
                    Expect(app.Meta.Economy.Petals == petals - price
                        && app.Meta.Economy.Charges(booster.Kind) == Client.Services.Economy.EconomyService.PurchaseQuantity(booster.Kind)
                        && level.Session.BoostersUsed == 0 && level.Targeting == null,
                        "confirm buys exactly one pack without using a booster");
                }
                while (app.Meta.Save.Boosters.TryUse(BoosterKind.BloomBurst)) { }
                Run(app, p, .1f); Tap(p, GameplaySkin.BoosterBuyPlus(level.BoosterBoxes[BoosterKind.BloomBurst])); Run(app, p, .5f);
            });

            yield return new Fixture(87, "collection-cached-scroll", "Cached collection thumbnails, scrolling and close control", (p, data) =>
            {
                var app = Progressed(App(data), content, 87); CloseAll(app);
                app.OpenCollection(); Run(app, p, .2f);
                long before = PaintStats.Snapshot().Draws;
                Run(app, p, .2f);
                Expect((PaintStats.Snapshot().Draws - before) / 6 < 400, "settled gallery uses cached thumbnails instead of redrawing every cube");
                var gallery = CollectionGalleryDesign.Page(p.Width, p.Height, p.Insets);
                app.CollectionScrollOffset = gallery.Maximum(app.Meta.Collection.Count) * .65f;
                float offset = app.CollectionScrollOffset;
                app.CollectionDetail = 2; Run(app, p, .2f);
                Tap(p, gallery.DetailClose);
                Expect(app.CollectionDetail == -1 && app.Screen == Design.Screen.Collection && app.CollectionScrollOffset == offset,
                    "the close cross restores the gallery's exact scroll position");
                Run(app, p, .2f);
            });

            yield return new Fixture(85, "phone-scroll", "Quick swipe, glide, interrupt and fresh Shop entry", (p, data) =>
            {
                var app = Progressed(App(data), content, 87); CloseAll(app); app.OpenStore(); Run(app, p, .1f);
                var r = ScreenLayout.ReferenceStore(p.Width, p.Height, p.Insets, hasCosmetics: true);
                Box area = ShopBodyDesign.Bounds(r);
                float x = area.CenterX, y = area.Top + p.Width * .35f;
                p.TouchDown(x, y); p.Now += .04f;
                p.TouchMove(x, y - p.Width * .14f); p.Now += .02f;
                p.TouchUp(x, y - p.Width * .22f);
                float released = app.ShopScrollOffset;
                Expect(p.Scrolling && released > 0 && app.Overlays.Count == 0, "a quick swipe starts a glide without buying");
                Run(app, p, .18f);
                Expect(app.ShopScrollOffset > released, "the shop keeps scrolling after the finger lifts");
                p.TouchDown(x, y); float stopped = app.ShopScrollOffset; Run(app, p, .15f);
                Expect(!p.Scrolling && app.ShopScrollOffset == stopped, "a new finger stops the glide immediately"); p.TouchCancel();
                // Input samples use real time even while an incomplete frame pauses the scene clock.
                app.ShopScrollOffset = 0f; Run(app, p, .1f);
                p.InputTime = 10f; p.TouchDown(x, y);
                p.InputTime = 10.04f; p.TouchMove(x, y - p.Width * .14f);
                p.InputTime = 10.06f; p.TouchUp(x, y - p.Width * .22f);
                float waitingOffset = app.ShopScrollOffset;
                Expect(p.Scrolling, "a swipe retains its physical velocity while the scene clock is paused");
                p.BeginFrame(); app.Draw(p, 0f);
                Expect(app.ShopScrollOffset == waitingOffset, "a retained page does not coast behind the loading indicator");
                p.InputTime = null; Run(app, p, .18f);
                Expect(app.ShopScrollOffset > waitingOffset, "coasting resumes after the ready page is revealed");
                p.TouchCancel();
                app.StoreTab = 1; app.CloseStore(); Run(app, p, .1f);
                Tap(p, HomeCoins(p));
                Expect(app.Screen == Design.Screen.Store && app.StoreTab == 0, "Home Petals always opens the Shop tab");
                Run(app, p, .1f);
            });
            yield return new Fixture(80,"home-promos-idle","Garden objects at rest",(p,data)=>
            {
                DesignApp app=Progressed(App(data),content,87);CloseAll(app);Run(app,p,.4f);
                Tap(p,HomeScreen.BubbleBox(ScreenLayout.ReferenceHome(p.Width,p.Height,p.Insets),app,"challenge"));
                Expect(app.IsOpen(Overlay.DailyChallenge),"the puzzle board opens Daily Challenge");
                app.Back();Run(app,p,.4f);
            });
            yield return new Fixture(81,"home-daily-complete","Quiet completed reward album",(p,data)=>
            {
                DesignApp app=Progressed(App(data),content,87);CloseAll(app);
                foreach(DailyRewardStep step in app.Meta.DailyReward.Steps)app.Meta.DailyReward.Claim(step.Number,adWatched:true);
                RunTo(app,p,HomePromo.DailyAt+1.1f);
                Expect(!app.Meta.DailyReward.CanClaim && p.Slots.Contains("ui.promo.daily.seal"),"completed day shows check seal");
                Expect(HomePromo.AttentionAt(PromoScene.Daily,app.PromoSeconds,false)<0,"completed album stays quiet");
            });
            yield return new Fixture(82,"daily-challenge-complete","Daily Challenge completed / replay",(p,data)=>
            {
                DesignApp app=Progressed(App(data),content,87);CloseAll(app);Run(app,p,.4f);
                MetaCards.DailyChallenge(p,app,1f,completed:true);
                Expect(Shows(p,PlaytestText.T("daily.play_again")) && Shows(p,PlaytestText.T("daily.reward_collected")),"replay never advertises another reward");
            });
            yield return new Fixture(83,"home-noads-hello","Sprig knocks the AD sign away",(p,data)=>
            {
                DesignApp app=Progressed(App(data),content,87);CloseAll(app);RunTo(app,p,HomePromo.NoAdsAt+1.1f);
            });
            yield return new Fixture(84,"home-daily-stamp","Album stamp and one warm glint",(p,data)=>
            {
                DesignApp app=Progressed(App(data),content,87);CloseAll(app);RunTo(app,p,HomePromo.DailyAt+2.5f);
            });

            yield return new Fixture(79,"privacy-policy-mock","Privacy policy: placeholder and return to Settings",(p,data)=>
            {
                DesignApp app=Progressed(App(data),content,14);CloseAll(app);app.OpenOverlay(Overlay.Settings);Run(app,p,.5f);
                Expect(!Shows(p,PlaytestText.T("settings.music_label")) && !Shows(p,PlaytestText.T("settings.speed_label")),"music and fast forward stay out of Settings (Sound and Haptics only)");
                Tap(p,p.Texts.First(t=>t.Text==PlaytestText.T("settings.privacy_policy")).Box);Run(app,p,.5f);
                Expect(app.IsOpen(Overlay.PrivacyPolicy) && Shows(p,PlaytestText.T("settings.privacy_mock")) && !Shows(p,PlaytestText.T("settings.title")),"policy mock replaces the visible settings card");
                Expect(app.Back() && app.IsOpen(Overlay.Settings),"back returns to retained Settings");Run(app,p,.1f);
                Tap(p,p.Texts.First(t=>t.Text==PlaytestText.T("settings.privacy_policy")).Box);Run(app,p,.5f);
            });
            yield return new Fixture(78,"settings-controls","Settings: toggles persist, level controls work",(p,data)=>
            {
                DesignApp app=Progressed(App(data),content,14);CloseAll(app);app.OpenOverlay(Overlay.Settings);Run(app,p,.5f);
                Expect(!Shows(p,PlaytestText.T("settings.restore")),"Restore Purchases is absent from Settings");
                Box body=ScreenLayout.Card(p.Width,p.Height,p.Insets,MenuCards.SettingsUnits(app)).Body;
                Box[] rows=ScreenLayout.Column(new Box(body.Left,body.Top+p.U(12),body.Right,body.Bottom),PopupDesign.SettingsRows,p.U(126),p.U(12));
                bool music=app.Meta.Save.Settings.Music,sound=app.Meta.Save.Settings.Sfx,haptics=app.Meta.Save.Settings.Haptics,speed=app.Meta.Save.Settings.Speed2x;
                for(int i=0;i<PopupDesign.SettingsRows;i++){Tap(p,CardLook.SettingsToggleBox(rows[i],p.Scale));Run(app,p,.1f);}
                DesignApp restored=App(data);
                Expect(restored.Meta.Save.Settings.Music==music && restored.Meta.Save.Settings.Sfx!=sound && restored.Meta.Save.Settings.Haptics!=haptics && restored.Meta.Save.Settings.Speed2x==speed,"sound and haptics persist; settings no longer change music or HUD speed");
                int level=app.Meta.CurrentLevel;
                Tap(p,p.Texts.First(t=>t.Text=="+10").Box);Run(app,p,.1f);Expect(app.Meta.CurrentLevel==level+10,"+10 advances the level");
                Tap(p,p.Texts.First(t=>t.Text=="−1").Box);Run(app,p,.1f);Expect(app.Meta.CurrentLevel==level+9,"minus returns one level");
                Tap(p,p.Texts.First(t=>t.Text=="+1").Box);Run(app,p,.1f);Expect(app.Meta.CurrentLevel==level+10,"plus advances one level");
                Tap(p,p.Texts.First(t=>t.Text=="Reset").Box);Run(app,p,.1f);Expect(app.Meta.CurrentLevel==1 && app.Meta.Progression.HighestCompletedLevel==0,"the retained playtest Reset starts from level one");
            });

            // Home's bubbles in Settings (the owner's word of 2026-12-19: "many bubbles, I'd like to control which to switch on;
            // in Settings a list with a switch, not in small letters; Settings may scroll"): a row a bubble under the buttons.
            Box SettingsBody(SkiaPainter p,DesignApp app)=>ScreenLayout.Card(p.Width,p.Height,p.Insets,MenuCards.SettingsUnits(app)).Body;
            void SwitchBubble(SkiaPainter p,DesignApp app,string key)
            {
                // Scrolls the bubble's row to the body's middle, then taps the row's name.
                int index=MenuCards.BubbleChoices(app).ToList().FindIndex(b=>b.Key==key);Expect(index>=0,"Settings lists "+key);
                Box body=SettingsBody(p,app),row=MenuCards.BubbleRow(body,p.Scale,index);
                app.SettingsScroll=Math.Max(0f,row.CenterY-body.CenterY);Run(app,p,.1f);
                row=MenuCards.BubbleRow(body,p.Scale,index,app.SettingsScroll);
                Expect(row.Top>=body.Top && row.Bottom<=body.Bottom,key+"'s row in view");
                bool on=app.BubbleSwitches.IsOn(key);Tap(p,row);Run(app,p,.1f);
                Expect(app.BubbleSwitches.IsOn(key)!=on,"a tap on "+key+"'s row switches it");
            }
            yield return new Fixture(740,"settings-bubbles","Settings scrolled to Home's bubbles: a big row a bubble with its picture, its name and its switch; Garden and Nectar switched off",(p,data)=>
            {
                DesignApp app=Progressed(App(data),content,14);CloseAll(app);app.OpenOverlay(Overlay.Settings);Run(app,p,.5f);
                IReadOnlyList<HomeScreen.Bubble> choices=MenuCards.BubbleChoices(app);
                Expect(choices.Count>=10 && choices.Select(b=>b.Key).Distinct().Count()==choices.Count,"every bubble once ("+choices.Count+")");
                Expect(choices.All(b=>app.BubbleSwitches.IsOn(b.Key)==(b.Key!="looks")) && choices.Any(b=>b.Key=="looks"),"every bubble on at first but the Looks bubble, listed off (the menu's Wardrobe opens My Glade, 2026-12-20)");
                Box body=SettingsBody(p,app);
                Expect(!Shows(p,PlaytestText.T("settings.bubbles")) || p.Texts.First(t=>t.Text==PlaytestText.T("settings.bubbles")).Box.Top>=body.Top,"the list under the buttons");
                // A finger moving up the body scrolls it.
                Drag(p,body.CenterX,body.Bottom-p.U(60),body.CenterX,body.Top+p.U(200));Run(app,p,.1f);
                Expect(app.SettingsScroll>0f,"a drag up scrolls Settings ("+app.SettingsScroll+")");
                Expect(app.BubbleSwitches.ChangedCount==0,"a drag switches nothing");
                SwitchBubble(p,app,"minigame:garden");SwitchBubble(p,app,"minigame:nectar");
                Expect(!new DesignApp(data,content,new Silence(),false).BubbleSwitches.IsOn("minigame:garden"),"the switches are kept for the next launch");
                // The heading near the body's top.
                Box heading=MenuCards.BubbleRow(body,p.Scale,0);
                app.SettingsScroll=Math.Max(0f,heading.Top-body.Top-p.U(140));Run(app,p,.4f);
                Expect(Shows(p,PlaytestText.T("settings.bubbles")),"the heading");
                Expect(p.Slots.Contains("ui.settings.bubble") && p.Slots.Contains("ui.scrollbar"),"the bubbles' pictures and the scroll bar");
            });
            yield return new Fixture(741,"settings-bubbles-end","Settings scrolled to its end: the last bubbles, No Ads switched off; a tap over the title switches nothing",(p,data)=>
            {
                DesignApp app=Progressed(App(data),content,14);CloseAll(app);app.OpenOverlay(Overlay.Settings);Run(app,p,.5f);
                SwitchBubble(p,app,"noads");
                Box body=SettingsBody(p,app);
                // The dev row scrolled half under the title takes no tap there.
                app.SettingsScroll=p.U(12+PopupDesign.SettingsRowsHeight+20+DesignTokens.Size.TouchMin/2+30);Run(app,p,.1f);
                Box plus=p.Texts.First(t=>t.Text=="+10").Box;
                Expect(plus.CenterY<body.Top,"the dev row half under the title");
                int level=app.Meta.CurrentLevel;Tap(p,plus);Run(app,p,.1f);
                Expect(app.Meta.CurrentLevel==level && app.IsOpen(Overlay.Settings),"a tap over the title does nothing");
                app.SettingsScroll=float.MaxValue;Run(app,p,.4f);
                IReadOnlyList<HomeScreen.Bubble> choices=MenuCards.BubbleChoices(app);
                Box last=MenuCards.BubbleRow(body,p.Scale,choices.Count-1,app.SettingsScroll);
                Expect(Math.Abs(last.Bottom+p.U(30)-body.Bottom)<2f,"the last row at the body's bottom");
            });
            yield return new Fixture(742,"home-bubbles-off","Home without the bubbles switched off in Settings: Garden, Nectar and No Ads gone, the columns closed up; the Looks bubble switched on at the right's bottom",(p,data)=>
            {
                DesignApp app=Progressed(App(data),content,14);CloseAll(app);
                IReadOnlyList<HomeScreen.Bubble> before=HomeScreen.Bubbles(app,HomeScreen.Look(app));
                foreach(string key in new[]{"minigame:garden","minigame:nectar","noads"})app.BubbleSwitches.Toggle(key);
                app.GoHome();Run(app,p,1f);
                IReadOnlyList<HomeScreen.Bubble> after=HomeScreen.Bubbles(app,HomeScreen.Look(app));
                Expect(after.Count==before.Count-3 && !after.Any(b=>b.Key=="minigame:garden"||b.Key=="minigame:nectar"||b.Key=="noads"),"the three bubbles gone");
                foreach(bool right in new[]{false,true})
                {
                    int[] rows=after.Where(b=>b.Right==right && b.Key!="looks").Select(b=>b.Row).OrderBy(r=>r).ToArray();
                    Expect(rows.SequenceEqual(Enumerable.Range(0,rows.Length)),"the "+(right?"right":"left")+" column closed up");
                }
                Expect(!Shows(p,PlaytestText.T("minigame.garden.bubble")) && Shows(p,PlaytestText.T("minigame.slingshot.bubble")),"Home shows what is on");
                // The Looks bubble, hidden from the start (2026-12-20), comes back when switched on, at the right column's bottom.
                Expect(!after.Any(b=>b.Key=="looks"),"no Looks bubble at first");
                app.BubbleSwitches.Toggle("looks");Run(app,p,.5f);
                IReadOnlyList<HomeScreen.Bubble> back=HomeScreen.Bubbles(app,HomeScreen.Look(app));
                HomeScreen.Bubble looks=back.Single(b=>b.Key=="looks");
                Expect(looks.Right && looks.Row==back.Max(b=>b.Row) && Shows(p,PlaytestText.T("team.bubble")),"the Looks bubble back at the right's bottom");
                Expect(new DesignApp(data,content,new Silence(),false).BubbleSwitches.IsOn("looks"),"kept for the next launch");
            });
            yield return new Fixture(76,"daily-challenge","Separate Daily Challenge window",(p,data)=>
            {
                DesignApp app=Progressed(App(data),content,87);CloseAll(app);Run(app,p,.1f);
                app.OpenOverlay(Overlay.DailyChallenge);Run(app,p,.5f);
                Expect(Shows(p,PlaytestText.T("daily.title")) && Shows(p,PlaytestText.T("common.play")),"daily challenge has its own title and play action");
                Expect(Shows(p,PlaytestText.F("daily.reward",50)),"challenge advertises 50 Petals");
                Expect(!p.Texts.Any(t=>t.Text.Contains("(UTC)")),"no date row in Daily Challenge");
            });
            yield return new Fixture(77,"daily-reward-complete","All five rewards claimed, no action remains",(p,data)=>
            {
                DesignApp app=Progressed(App(data),content,87);CloseAll(app);app.OpenDailyReward();Run(app,p,.5f);
                Box body=ScreenLayout.Card(p.Width,p.Height,p.Insets,DailyRewardCard.ContentUnits(5)).Body;
                DailyRewardRegions d=DailyRewardCard.Layout(body,p.Scale,5);
                var steps=app.Meta.DailyReward.Steps;
                Box Button(int i)=>DailyRewardCard.Row(d.Rows[i]).Button;
                long before=app.Meta.Economy.Petals;
                int boostersBefore=app.Meta.Economy.Charges(BoosterKind.ExtraSlot)+app.Meta.Economy.Charges(BoosterKind.Shuffle)+app.Meta.Economy.Charges(BoosterKind.Return);
                Expect(p.Slots.Contains("ui.daily.booster"),"step 3 and step 5 show their boosters");
                for(int i=0;i<5;i++){Tap(p,Button(i));Run(app,p,.15f);}
                Expect(app.Meta.Economy.Charges(BoosterKind.ExtraSlot)+app.Meta.Economy.Charges(BoosterKind.Shuffle)+app.Meta.Economy.Charges(BoosterKind.Return)==boostersBefore+2,"steps 3 and 5 each give a booster charge");
                Expect(app.Meta.DailyReward.ClaimedToday==5 && app.Meta.Economy.Petals==before+180,"all five steps pay once in order, each from its own row");
                for(int i=0;i<5;i++)Tap(p,Button(i));Run(app,p,.15f);Expect(app.Meta.Economy.Petals==before+180,"completed reward cannot pay again");
                Expect(!Shows(p,PlaytestText.T("daily_reward.claim")) && !Shows(p,PlaytestText.T("daily_reward.watch_claim")),"completed day hides the claim action");
            });
            yield return new Fixture(1, "splash", "Splash", (p, data) =>
            {
                // The first of the four loading screens (the owner's word of 2026-12-23) with the logo, its bar half full.
                DesignApp app = App(data, splash: true);
                Run(app, p, .8f);
                Expect(app.Screen == Design.Screen.Splash && !app.SplashOpening, "the splash still loads");
                Expect(Shows(p, PlaytestText.T("loading.word")), "the splash says it is loading");
                Expect(p.Slots.Contains("ui.loading") && p.Slots.Contains("brand.wordmark") && !p.Slots.Contains("ui.lotus_iris"), "the loading screen and the logo, no lotus");
                Expect(p.DrawnSprites.Contains(PainterBase.HeroMotionPrefix + HeroLoading.Screens[0].Frame), "Sprig on the first launch");
            });

            yield return new Fixture(2, "home-early", "Home (early levels)", (p, data) =>
            {
                // Level 5 with the pictures of the four won levels, as a player has them: the bottom menu shows its five
                // places (spec 005 FR-030), the Shop and the Leaderboard with their padlocks; the Wardrobe's coming-soon page is
                // open from Level 1 (the 3D Wardrobe was removed on 2026-12-09).
                DesignApp app = Early(App(data), content, 4);
                Run(app, p, 0.3f);
                Expect(Nav(p, app).Places.Count == 5, "every place shows on an early Home");
                Expect(!app.PlaceOpen(NavPlace.Shop) && app.PlaceOpen(NavPlace.Wardrobe) && !app.PlaceOpen(NavPlace.Leaderboard), "the Shop and the Leaderboard are locked at Level 5, the Wardrobe page open");
                Expect(app.PlaceOpen(NavPlace.Home) && !app.PlaceOpen(NavPlace.Album), "Home is open and the Scene Album locked at Level 5");

                // The header row (the owner's request of 2026-10-04): a tap on the avatar opens the profile page (spec 005
                // FR-037, frame 39); the system back returns, so the frame shows Home as it stands.
                Tap(p, HomeScreen.AvatarBox(p, ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p))));
                Expect(app.Screen == Design.Screen.Profile && app.Overlays.Count == 0, "a tap on the avatar opens the profile page");
                Run(app, p, 0.1f);
                Expect(Shows(p, PlaytestText.T("profile.title")), "the profile page shows its banner");
                Expect(app.Back() && app.Screen == Design.Screen.Home, "the system back returns from the profile page to Home");
                Run(app, p, 0.1f);
                Expect(p.Slots.Contains(OwnerPictures.AvatarSlot), "Home's avatar shows the avatar picture");

                // The promo scenes (spec 005 FR-032): at Level 5 only No Ads, under the logo at the left (the Daily
                // Reward's comes with its unlock at L7). The frame waits for No Ads to finish its attention sequence, so
                // it shows the scene idling: Sprig pushing the crossed AD sign.
                Expect(p.Slots.Contains(HomePromo.Slot(PromoScene.NoAds)) && !p.Slots.Contains(HomePromo.Slot(PromoScene.Daily)), "an early Home shows the No Ads scene alone");
                RunTo(app, p, HomePromo.NoAdsAt + HomePromo.NoAdsSeconds + 0.4f);
                Expect(HomePromo.AttentionAt(PromoScene.NoAds, app.PromoSeconds, true) < 0f, "the No Ads scene idles again");
            });

            yield return new Fixture(3, "home-progressed", "Home (progressed)", (p, data) =>
            {
                // Both promo scenes under the logo (spec 005 FR-032), the Daily Challenge under the Daily Reward's. Home no
                // longer opens the Daily Reward by itself: its scene wears the "!" while its steps wait and the card was not
                // opened today (spec 005 FR-050; frame 4 opens it). With today's steps waiting, the frame catches the
                // scene's attention sequence as the stamp has pressed and the petals burst out of the album.
                DesignApp app = Progressed(App(data), content, 87);
                Expect(!app.IsOpen(Overlay.DailyReward), "Home does not open the Daily Reward by itself");
                CloseAll(app);
                Run(app, p, 0.3f);
                Expect(p.Slots.Contains(HomePromo.Slot(PromoScene.NoAds)) && p.Slots.Contains(HomePromo.Slot(PromoScene.Daily)), "a progressed Home shows both promo scenes");
                Expect(p.Slots.Contains("ui.promo.daily.seal"), "the Daily Reward wears a leaf seal while its steps wait unopened today");
                RunTo(app, p, HomePromo.DailyAt - .3f);
                Expect(HomePromo.AttentionAt(PromoScene.Daily, app.PromoSeconds, app.Meta.DailyReward.CanClaim) < 0f, "the Daily album idles between attention sequences");
            });

            yield return new Fixture(4, "daily-reward", "Daily Reward (popup)", (p, data) =>
            {
                // The Daily Reward's five steps (spec 001 FR-055 as amended on 2026-10-09, spec 005 FR-050): a tap on Home's
                // Daily scene opens the card and hides the "!" for the day; the system back closes it. Claimed in order,
                // step 1 for 20 Petals and step 2 after its ad's stand-in for 30, the card staying open: the frame shows
                // them checked, step 3's ad Claim waiting and steps 4 and 5's Claims greyed.
                DesignApp app = Progressed(App(data), content, 87);
                CloseAll(app);
                Run(app, p, 0.3f);
                Box scene = HomeScreen.BubbleBox(ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)), app, "daily");
                Tap(p, scene);
                Expect(app.Overlays.Count == 1 && app.IsOpen(Overlay.DailyReward), "a tap on the Daily Reward's scene opens its card");
                Expect(!app.Meta.DailyReward.ShowsBadge, "opening the card hides the \"!\" for the day");
                Expect(app.Back() && app.Overlays.Count == 0 && app.Screen == Design.Screen.Home, "the system back closes the card");
                Run(app, p, 0.1f);
                Expect(!app.Meta.DailyReward.ShowsBadge && app.Meta.DailyReward.CanClaim, "Home without the \"!\" for the rest of the day, its steps still waiting");

                Tap(p, scene);
                Run(app, p, 0.6f);
                Expect(p.Slots.Contains("ui.daily.step"), "the card shows the steps' rows");
                DailyRewardRegions d = DailyRewardCard.Layout(ScreenLayout.Card(p.Width, p.Height, p.Insets, DailyRewardCard.ContentUnits(DailyRewardService.StepCount)).Body, p.U(1f), DailyRewardService.StepCount);
                long petals = app.Meta.Economy.Petals;
                Expect(p.Slots.Contains("ui.daily.track") && !p.Slots.Contains("ui.daily.free"), "the well has its track and no row a tag");
                Expect(Shows(p, PlaytestText.T("common.free")) && Shows(p, PlaytestText.T("daily_reward.claim")), "step 4's greyed button says Free, the next one's Claim");
                Tap(p, DailyRewardCard.Row(d.Rows[1]).Button);
                Expect(app.Meta.DailyReward.ClaimedToday == 0, "step 2's greyed Claim waits for step 1");
                Tap(p, DailyRewardCard.Row(d.Rows[0]).Button);
                Expect(app.Meta.DailyReward.ClaimedToday == 1 && app.Meta.Economy.Petals == petals + 20 && app.IsOpen(Overlay.DailyReward), "step 1's Claim pays 20 Petals and the card stays open");
                Run(app, p, 0.2f);
                Tap(p, DailyRewardCard.Row(d.Rows[1]).Button);
                Expect(app.Meta.DailyReward.ClaimedToday == 2 && app.Meta.Economy.Petals == petals + 50, "step 2 pays 30 Petals after its ad's stand-in");
                Run(app, p, 0.3f);
                Expect(app.Meta.DailyReward.StateOf(3) == DailyStepState.Ready && app.Meta.DailyReward.StateOf(4) == DailyStepState.Locked, "step 3 is next, 4 and 5 wait");
                Run(app, p, 0.9f);
            });

            yield return new Fixture(5, "leaderboard", "Leaderboard", (p, data) =>
            {
                // The Leaderboard page from the bottom menu (spec 005 FR-030; the owner's request of 2026-10-04: every
                // place a page): its back and the system back return to Home, its menu goes straight to the other pages,
                // and its Shop opens the Store page over it, whose back returns here.
                DesignApp app = Progressed(App(data), content, 87);
                CloseAll(app);
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Leaderboard));
                Expect(app.Screen == Design.Screen.Leaderboard && app.Overlays.Count == 0, "the bottom menu's Leaderboard opens the page");
                Run(app, p, 0.1f);
                Expect(Nav(p, app).Active == NavPlace.Leaderboard, "the Leaderboard page raises the Leaderboard");
                Expect(Shows(p, "You") && Shows(p, "87"), "the Leaderboard page shows the player's own row with the highest completed level");
                Tap(p, Nav(p, app).Medallion);
                Expect(app.Screen == Design.Screen.Leaderboard, "a tap on the active place does nothing");
                p.Slots.Clear(); Run(app, p, 0.1f);
                Expect(!p.Slots.Contains("ui.pill.petals"), "the Leaderboard page shows no coins (2026-12-16)");
                Tap(p, NavTouch(p, app, NavPlace.Home));
                Expect(app.Screen == Design.Screen.Home && app.Overlays.Count == 0, "the Leaderboard page has no back (2026-12-16): the bottom menu's Home returns");
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Leaderboard));
                Expect(app.Back() && app.Screen == Design.Screen.Home, "the system back closes the Leaderboard page");

                // From page to page: the Leaderboard's Scene Album, the album's Leaderboard, its Shop and Home.
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Leaderboard));
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Album));
                Expect(app.Screen == Design.Screen.Album, "the Leaderboard page's Album opens the Scene Album page");
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Leaderboard));
                Expect(app.Screen == Design.Screen.Leaderboard, "the Scene Album page's Leaderboard opens the Leaderboard page");
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Shop));
                Expect(app.Screen == Design.Screen.Store && app.StoreReturn == Design.Screen.Leaderboard, "the Leaderboard page's Shop opens the Store page over it");
                Run(app, p, 0.1f);
                Expect(app.Back() && app.Screen == Design.Screen.Leaderboard, "the Store page has no back (2026-12-16): the system back returns to the Leaderboard page");
                Run(app, p, 0.1f);
                Tap(p, LeaderboardScreen.InfoButton(p));
                Expect(app.IsOpen(Overlay.CompetitionRules), "the Leaderboard page's info button opens the Bloom League card");
                Run(app, p, 0.6f);
                Expect(app.Back() && !app.IsOpen(Overlay.CompetitionRules), "the system back closes the Bloom League card");
                Run(app, p, 0.3f);
                Tap(p, NavTouch(p, app, NavPlace.Home));
                Expect(app.Screen == Design.Screen.Home, "the Leaderboard page's Home returns to Home");
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Leaderboard));
                Run(app, p, 0.5f);
            });

            yield return new Fixture(6, "collection", "Collection", (p, data) =>
            {
                // The Collection page of a player at Level 88 with every picture won (newest first, a page at a time): its
                // page arrows turn the pages, a tap on a picture shows its detail, back (and the system back) returns to
                // the grid and a second back to Home. Switched off in the menu since spec 007 (the Scene Album took its
                // place): ballast to reuse or delete later, opened here directly so its page keeps working.
                DesignApp app = Progressed(App(data), content, 87);
                CloseAll(app);
                for (int level = 1; level <= 87; level++)
                {
                    if (content.TryGetLevel(app.Resolve(level), out LevelDefinition? definition) && definition != null)
                    {
                        app.Meta.Collection.Add(definition, level);
                    }
                }

                Run(app, p, 0.1f);
                Expect(Nav(p, app).IndexOf(NavPlace.Collection) < 0, "the Collection is not in the bottom menu (spec 007)");
                app.OpenCollection();
                Expect(app.Screen == Design.Screen.Collection && app.Overlays.Count == 0, "the switched-off Collection page still opens");
                Run(app, p, 0.1f);
                var r = CollectionGalleryDesign.Page(p.Width, p.Height, p.Insets);
                int count = app.Meta.Collection.Count;
                Expect(Shows(p, count + " pictures"), "the count line counts every picture");
                Expect(r.Maximum(count) > 0, "the gallery scrolls through all collected mosaics");
                Drag(p, r.Area.CenterX, r.Area.CenterY, r.Area.CenterX, r.Area.CenterY - p.Width * .35f);
                Expect(app.CollectionScrollOffset > 0 && app.CollectionDetail == -1, "swiping the gallery never opens a picture");
                p.TouchCancel(); app.CollectionScrollOffset = 0;
                Run(app, p, .1f);
                Tap(p, r.Cell(0));
                Expect(app.CollectionDetail == count - 1, "a tap on the first picture (the newest) shows its detail");
                Run(app, p, 0.1f);
                Expect(Shows(p, "Completed at Level " + NumberText.Group(app.Meta.Collection.Entries[count - 1].LevelNumber)), "the detail says its level");
                Tap(p, r.DetailClose);
                Expect(app.Screen == Design.Screen.Collection && app.CollectionDetail == -1, "the preview's cross returns to the gallery");
                Run(app, p, .1f);
                Run(app, p, 0.1f);
                Tap(p, r.Cell(1));
                Expect(app.CollectionDetail == count - 2 && app.Back() && app.Screen == Design.Screen.Collection && app.CollectionDetail == -1, "the system back from the detail returns to the grid");
                Expect(app.Back() && app.Screen == Design.Screen.Home, "a second back leaves the page for Home");
                Run(app, p, 0.1f);
                app.OpenCollection();
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Home));
                Expect(app.Screen == Design.Screen.Home, "the Collection page has no back (2026-12-16): the bottom menu's Home returns");
                app.OpenCollection();
                Run(app, p, 0.5f);
            });

            yield return new Fixture(7, "gameplay-normal", "Gameplay (normal)", (p, data) => Playing(App(data), p, content, 12, taps: 3));
            yield return new Fixture(8, "gameplay-hard", "Gameplay (hard)", (p, data) => Playing(App(data), p, content, 55, taps: 3));
            yield return new Fixture(9, "gameplay-super-hard", "Gameplay (super hard)", (p, data) => Playing(App(data), p, content, 82, taps: 3));

            yield return new Fixture(10, "jam", "Jam (centered card)", (p, data) =>
            {
                DesignApp app = App(data);
                app.Meta.SkipTo(27);
                app.Meta.Economy.Grant(3000, null);
                app.LoadLevel(28);
                CloseDemo(app);
                Run(app, p, 0.1f);
                SolveResult jam = new Solver.Solver().FindJam(Session(content, app.Level!.Level), SolveOptions.Default);
                Play(app, p, jam.Trace, jam.Trace.Count);
                Settle(app, p);
                Run(app, p, 0.6f);
            });

            yield return new Fixture(11, "pause", "Pause menu", (p, data) =>
            {
                DesignApp app = App(data);
                app.Meta.SkipTo(54);
                app.LoadLevel(55);
                CloseDemo(app);
                Run(app, p, 0.1f);
                app.OpenOverlay(Overlay.Pause);
                Run(app, p, 0.5f);
            });

            yield return new Fixture(12, "pod-states", "Pod states", (p, data) => PodStates(p));
            yield return new Fixture(13, "slot-states", "Waiting slot states", (p, data) => SlotStates(p));
            yield return new Fixture(14, "booster-bar", "Booster bar (progressive unlock)", (p, data) => BoosterBar(p));

            yield return new Fixture(15, "win", "Win screen", (p, data) =>
            {
                DesignApp app = App(data);
                app.Meta.SkipTo(11);
                app.LoadLevel(12);
                CloseDemo(app);
                Run(app, p, 0.1f);
                SolveResult win = new Solver.Solver().Solve(Session(content, 12), SolveOptions.Default);
                Play(app, p, win.Trace, win.Trace.Count);
                Settle(app, p);
                var archived=new GuestWinArchive(Path.Combine(data,SaveService.FolderName,"guest-wins")).Read(12);
                Expect(archived!=null,"real game archives the win before progression");
                var verified=archived!.ValidateAndReplay(app.Level!.Session.Definition,app.Level.Session.Picture,app.Level.Session.Options);
                Expect(verified.Level==12,"archived game commands replay against trusted level content");
                // Long enough for the Petals to finish counting up (spec 003 FR-020), still within the confetti.
                Run(app, p, 1.1f);
            });

            yield return new Fixture(16, "milestone", "Milestone win", (p, data) =>
            {
                DesignApp app = App(data);
                app.Meta.SkipTo(24);
                app.LoadLevel(25);
                CloseDemo(app);
                Run(app, p, 0.1f);
                SolveResult win = new Solver.Solver().Solve(Session(content, 25), SolveOptions.Default);
                Play(app, p, win.Trace, win.Trace.Count);
                Settle(app, p);
                Run(app, p, 1f);
                app.Level!.Next();
                Run(app, p, 2.5f);
            });

            yield return new Fixture(17, "store", "Store", (p, data) =>
            {
                // The Store page from Home's Petals "+"; the bottom menu's Home and the system back return to Home (no back since 2026-12-16).
                DesignApp app = Progressed(App(data), content, 49);
                CloseAll(app);
                Run(app, p, 0.1f);
                // The coins' pill: centered in the header row's box (the owner's request of 2026-10-04), right of the lives' since 2026-12-20.
                Tap(p, HomeCoins(p));
                Expect(app.Screen == Design.Screen.Store && app.StoreReturn == Design.Screen.Home, "Home's Petals \"+\" opens the Store page");
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Home));
                Expect(app.Screen == Design.Screen.Home && app.Overlays.Count == 0, "the Store page has no back (2026-12-16): the bottom menu's Home returns");
                app.OpenStore();
                Expect(app.Back() && app.Screen == Design.Screen.Home, "the system back closes the Store page");

                // The bottom menu (FR-030): its Shop opens the page, a tap on the medallion (the active place) does nothing,
                // its Home returns to Home.
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Shop));
                Expect(app.Screen == Design.Screen.Store && app.StoreReturn == Design.Screen.Home, "the bottom menu's Shop opens the Store page");
                Run(app, p, 0.1f);
                Tap(p, Nav(p, app).Medallion);
                Expect(app.Screen == Design.Screen.Store, "a tap on the active place does nothing");
                Tap(p, NavTouch(p, app, NavPlace.Home));
                Expect(app.Screen == Design.Screen.Home && app.Overlays.Count == 0, "the bottom menu's Home returns to Home");
                app.OpenStore();
                Run(app, p, 0.5f);
            });
        }

        /// <summary>
        /// Extra review images beyond the board's 17 frames: themes, Settings, a Collection picture, a demo, boosters in use,
        /// the kit, the Wardrobe's coming-soon page, Home's heroes in their stock look, the bottom menu's locked places (the
        /// Store page and the Leaderboard page before their unlock, the Wardrobe page at Level 15), and the Remove Ads card.
        /// </summary>
        public static IEnumerable<Fixture> Extras(ContentSet content)
        {
            DesignApp App(string data) => new DesignApp(data, content, new Silence(), false);

            yield return new Fixture(50, "mosaic-24x24", "Prototype: 24×24 color mosaic", (p, data) => Playing(App(data), p, content, 5001, taps: 0));
            yield return new Fixture(51, "mosaic-30x32", "Prototype: 30×32 color mosaic", (p, data) => Playing(App(data), p, content, 5002, taps: 0));
            yield return new Fixture(52, "mosaic-36x36", "Prototype: 36×36 color mosaic", (p, data) => Playing(App(data), p, content, 5003, taps: 0));

            DesignApp WonMosaic(string data)
            {
                var app = App(data);
                app.Meta.SkipTo(5002);
                app.LoadLevel(5003); CloseDemo(app); app.Level!.SkipGuide();
                SolveResult win = new Solver.Solver().Solve(Session(content, 5003), new SolveOptions(200000));
                Expect(win.Status == SolveStatus.Solvable, "36×36 has a winning line");
                foreach (Command command in win.Trace)
                {
                    Expect(command is TapPod, "the large fixture never needs a booster");
                    string id = ((TapPod)command).PodId;
                    int wait = 0;
                    while (app.Level.Animator.FreeOnScreen(app.Level.Session.View) < 1 && wait++ < 1000)
                        app.Level.Advance(.2f);
                    Expect(wait < 1000, "a large-board slot becomes available");
                    int before = app.Level.Session.CommandLog.Count;
                    app.Level.Tap(id);
                    Expect(app.Level.Session.CommandLog.Count > before, "large-board solution tap accepted");
                    app.Level.Advance(.2f);
                }
                for (int wait = 0; wait < 5000 && !app.Level.Animator.Settled; wait++) app.Level.Advance(.2f);
                Expect(app.Level.Won && app.Level.Animator.Settled, "large-board win and animations complete");
                return app;
            }

            yield return new Fixture(94, "mosaic-36-win", "36×36 completed mosaic on the real win screen", (p, data) =>
            {
                var app = WonMosaic(data); Run(app, p, 1.5f);
                Expect(p.Slots.Contains("tile.picture"), "the win shows the completed large mosaic");
            });
            yield return new Fixture(95, "mosaic-36-collection", "36×36 collection detail after a real completed level", (p, data) =>
            {
                var app = WonMosaic(data); app.GoHome(); CloseAll(app); app.OpenCollection(); Run(app, p, .2f);
                var gallery = CollectionGalleryDesign.Page(p.Width, p.Height, p.Insets);
                Tap(p, gallery.Cell(0)); Run(app, p, .4f);
                Expect(app.CollectionDetail >= 0 && p.Slots.Contains("tile.picture"), "the earned large mosaic opens in collection");
            });

            yield return new Fixture(53, "store-packs", "Extra: vertically scrolled coin packs and boosters", (p, data) =>
            {
                DesignApp app = Progressed(App(data), content, 49);
                CloseAll(app);
                app.OpenStore();
                ReferenceStoreRegions r = ScreenLayout.ReferenceStore(p.Width, p.Height, p.Insets, hasCosmetics: true);
                Box area = ShopBodyDesign.Bounds(r);
                // The Royal Bundle at the top, as the owner's mockup of 2026-12-18.
                app.ShopScrollOffset = ShopBodyDesign.Build(area, PlaytestText.T, _ => true).First(n => n.Kind == ShopVisualKind.Card && n.Group == ShopGroup.Royal).Box.Top - area.Top - p.Width * 0.013f;
                Run(app, p, 0.5f);
            });

            yield return new Fixture(54, "store-body-purchases", "Garden Store: preview offers do not charge, no booster purchases", (p, data) =>
            {
                DesignApp app = Progressed(App(data), content, 49);
                CloseAll(app);
                app.OpenStore();
                Run(app, p, 0.1f);
                ReferenceStoreRegions r = ScreenLayout.ReferenceStore(p.Width, p.Height, p.Insets, hasCosmetics: true);
                Box area = ShopBodyDesign.Bounds(r);
                List<ShopVisual> nodes = ShopBodyDesign.Build(area, PlaytestText.T, _ => true);
                Box featured = nodes.First(n => n.Kind == ShopVisualKind.Card && n.Group == ShopGroup.Popular).Box;
                Box inset = nodes.First(n => n.Kind == ShopVisualKind.RewardBox && n.Group == ShopGroup.Popular).Box;
                Expect(inset.Within(featured) && nodes.Where(n => n.Kind == ShopVisualKind.Sprite && n.Value.StartsWith("shop/boost-", StringComparison.Ordinal)).Take(4).All(n => n.Box.Within(inset)), "all featured reward icons stay inside the card's cream well");
                Box band = nodes.First(n => n.Kind == ShopVisualKind.Ribbon && n.Group == ShopGroup.Popular).Box;
                Expect(nodes.First(n => n.Id == "garden_small").Box.Within(band.Inset(-p.Width * 0.01f)), "featured price button stays on the card's orange band");
                Box Button(string id) => nodes.First(n => n.Kind == ShopVisualKind.Button && n.Id == id).Box.Offset(0, -app.ShopScrollOffset);
                int petals = app.Meta.Economy.Petals;
                Tap(p, Button("remove_ads"));
                Expect(app.Meta.Economy.Petals == petals && !app.Meta.Save.Purchases.RemoveAds && app.Overlays.Count == 0, "money previews cannot spend Petals or grant Remove Ads");
                Run(app, p, 3f);
                Box header = p.Texts.First(t => t.Text == PlaytestText.T("store.title")).Box;
                Box nav = NavTouch(p, app, NavPlace.Home);
                Box money = Button("garden_small");
                p.TouchDown(money.CenterX, money.CenterY);
                p.TouchMove(money.CenterX, money.CenterY - p.Width * 0.35f);
                p.TouchUp(money.CenterX, money.CenterY - p.Width * 0.35f);
                Run(app, p, 0.1f);
                Expect(app.ShopScrollOffset > 0 && app.Meta.Economy.Petals == petals && app.Overlays.Count == 0, "vertical dragging a price scrolls content without buying");
                Expect(p.Texts.First(t => t.Text == PlaytestText.T("store.title")).Box.Equals(header) && NavTouch(p, app, NavPlace.Home).Equals(nav), "header and bottom navigation stay fixed while content scrolls");
                float offset = app.ShopScrollOffset;
                p.TouchDown(area.CenterX, area.CenterY);
                p.TouchMove(area.CenterX + p.Width * 0.25f, area.CenterY);
                p.TouchUp(area.CenterX + p.Width * 0.25f, area.CenterY);
                Expect(app.ShopScrollOffset == offset && app.StoreRowsPage == 0, "horizontal dragging never changes the shop page or offset");
                Expect(p.ScrollAt(header.CenterX, header.CenterY) == -1 && p.ScrollAt(nav.CenterX, nav.CenterY) == -1, "fixed navigation is outside the content scroll area");
                Expect(!nodes.Any(n => n.Id.StartsWith("booster_", StringComparison.Ordinal)), "the Store sells no boosters (the owner, 2026-12-14)");
                Run(app, p, 0.1f);
                p.TouchDown(area.CenterX, area.CenterY);
                p.TouchMove(area.CenterX, area.CenterY - p.Height * 5);
                p.TouchUp(area.CenterX, area.CenterY - p.Height * 5);
                Run(app, p, 0.1f);
                float max = ShopBodyDesign.ContentHeight(nodes, area) - area.Height;
                Expect(Math.Abs(app.ShopScrollOffset - max) < 1, "scroll clamps at content bottom");
                p.TouchDown(area.CenterX, area.CenterY);
                p.TouchMove(area.CenterX, area.CenterY + p.Height * 5);
                p.TouchUp(area.CenterX, area.CenterY + p.Height * 5);
                Run(app, p, 0.1f);
                Expect(app.ShopScrollOffset == 0, "scroll clamps at content top");
                app.ShopScrollOffset = Math.Min(max, nodes.Last(n => n.Kind == ShopVisualKind.Card).Box.CenterY - area.CenterY);
                Run(app, p, 0.1f);
            });

            yield return new Fixture(18, "themes", "Extra: background themes", (p, data) =>
            {
                p.BeginFrame();
                (int Level, string Name)[] themes = { (1, "Daylight Garden"), (100, "Pond"), (150, "Orchard"), (200, "Moonlit Garden") };
                float w = p.Width / themes.Length;
                Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
                for (int i = 0; i < themes.Length; i++)
                {
                    var column = new Box(i * w, 0f, (i + 1) * w, p.Height);
                    Client.Gameplay.Themes.BackgroundTheme theme = Client.Gameplay.Themes.ThemeRotation.Default.ThemeFor(themes[i].Level);
                    p.Mark("bg.theme." + theme.Id);

                    // The theme's own gameplay picture (the owner's, pictures.md B2 to B5) as the level shows it, cover-fitted
                    // to the whole screen around the column's middle; the drawn lawn while the picture is missing.
                    var wide = new Box(column.CenterX - (p.Width / 2f), 0f, column.CenterX + (p.Width / 2f), p.Height);
                    Visuals.Background(
                        p,
                        column,
                        OwnerPictures.Gameplay(theme.Id),
                        () =>
                        {
                            p.PushClip(column);
                            p.Backdrop(wide, DesignTokens.Backdrop(theme.Background, theme.Accent), BackdropScene.Gameplay, theme.Id + "/wide");
                            p.PopClip();
                        },
                        (pw, ph) =>
                        {
                            float scale = Math.Max(wide.Width / pw, wide.Height / ph);
                            return Box.FromCenter(wide.CenterX, wide.CenterY, pw * scale, ph * scale);
                        });

                    // The theme's name on a small wooden plaque, and a corner of a board on its lawn: candy tiles in the
                    // stone border (spec 005 §4.1, §4.2).
                    Kit.WoodSign(p, Box.FromCenter(column.CenterX, safe.Top + p.U(90f), w * 0.9f, p.U(84f)), themes[i].Name, T.Caption);
                    float cell = Math.Min(w * 0.22f, p.U(64f));
                    var grid = Box.FromCenter(column.CenterX, p.Height * 0.5f, cell * 3f, cell * 3f);
                    Kit.StoneBorder(p, grid, cell);
                    for (int c = 0; c < 9; c++)
                    {
                        VariantId variant = ThemeTiles[(c + (i * 2)) % ThemeTiles.Length];
                        float x = grid.Left + ((c % 3) * cell);
                        float y = grid.Top + ((c / 3) * cell);
                        Kit.CandyTile(p, new Box(x, y, x + cell, y + cell).Inset(cell * 0.02f), variant, TileStyle.Board);
                    }
                }
            });

            yield return new Fixture(19, "settings", "Extra: Settings", (p, data) =>
            {
                DesignApp app = App(data);
                app.Meta.SkipTo(54);
                app.LoadLevel(55);
                CloseDemo(app);
                Run(app, p, 0.1f);
                app.OpenOverlay(Overlay.Pause);
                app.OpenOverlay(Overlay.Settings);
                Run(app, p, 0.5f);
            });

            yield return new Fixture(20, "collection-detail", "Extra: Collection picture", (p, data) =>
            {
                // A picture's detail on the Collection page: the fourth frame of the grid (newest first) is the third
                // picture won.
                DesignApp app = Progressed(App(data), content, 87);
                CloseAll(app);
                app.OpenCollection();
                Run(app, p, 0.1f);
                Expect(Nav(p, app).Active == NavPlace.Collection, "the Collection page raises the Collection");
                var gallery = CollectionGalleryDesign.Page(p.Width, p.Height, p.Insets);
                int slot = app.Meta.Collection.Count - 1 - 2;
                app.CollectionScrollOffset = Math.Max(0, Math.Min(gallery.Maximum(app.Meta.Collection.Count), gallery.Cell(slot).Top - gallery.Area.Top));
                Run(app, p, .1f);
                Tap(p, gallery.Cell(slot).Offset(0, -app.CollectionScrollOffset));
                Expect(app.Screen == Design.Screen.Collection && app.CollectionDetail == 2, "a tap on a picture shows its detail on the page");
                Run(app, p, 0.5f);
            });

            yield return new Fixture(21, "demo", "Extra: booster demo (the guided, forced and free first use, spec 005 FR-035)", (p, data) =>
            {
                // Level 3: Extra Slot's button lit, the screen dimmed; a tap elsewhere does nothing (forced).
                DesignApp app = App(data);
                app.Meta.SkipTo(2);
                app.LoadLevel(3);
                Run(app, p, 0.5f);
                LevelScreen level = app.Level!;
                Expect(level.Guide?.Kind == GuideKind.Booster && level.Guide.Booster == BoosterKind.ExtraSlot && level.Guide.Forced, "Level 3 opens on Extra Slot's forced demo");
                Tap(p, level.PodBoxes.Values.First());
                Expect(level.Guide?.Kind == GuideKind.Booster && level.Session.CommandLog.Count == 0, "a tap off the lit booster does nothing");
                Run(app, p, 0.5f);
            });

            yield return new Fixture(22, "shuffle", "Extra: Shuffle in use", (p, data) =>
            {
                DesignApp app = App(data);
                app.Meta.SkipTo(54);
                app.LoadLevel(55);
                CloseDemo(app);
                Run(app, p, 0.1f);
                SolveResult win = new Solver.Solver().Solve(Session(content, 55), SolveOptions.Default);
                Play(app, p, win.Trace, 2);
                Run(app, p, 0.4f);
                app.Level!.UseBooster(BoosterKind.Shuffle, new UseShuffle(), free: true);
                Run(app, p, 0.15f);
            });

            yield return new Fixture(23, "bloom-burst", "Extra: Bloom Burst in use", (p, data) =>
            {
                DesignApp app = App(data);
                app.Meta.SkipTo(54);
                app.LoadLevel(55);
                CloseDemo(app);
                Run(app, p, 0.1f);
                VariantId variant = app.Level!.Session.Definition.Pods[0].Variant;
                app.Level.UseBooster(BoosterKind.BloomBurst, new UseBloomBurst(variant), free: true);
                Run(app, p, 0.2f);
            });
            yield return new Fixture(24, "bloomlings", "Extra: Bloomlings", (p, data) => Bloomlings(p));
            yield return new Fixture(25, "kit", "Extra: reference look kit", (p, data) => KitSheet(p));
            yield return new Fixture(73, "leaderboard-customized", "Leaderboard: saved avatars, frames, badges and long names", (p,data) =>
            {
                DesignApp app=Progressed(App(data),content,87);CloseAll(app);
                var own=new LeaderboardEntry(248,"You",87,true);
                var rows=new List<LeaderboardEntry>
                {
                    new LeaderboardEntry(1,"AVeryLongGardenersNameThatMustNotCoverTheLevel",50000,false,Appearance:new LeaderboardAppearance("avatar.drop_sailor_sticker","frame.royal_hearts","badge.sprout",null)),
                    new LeaderboardEntry(2,"Rosie",49999,false,Appearance:new LeaderboardAppearance("avatar.bloom_default","frame.pink","badge.achievement.natural_talent",null)),
                    new LeaderboardEntry(3,"Sprig",49998,false,Appearance:new LeaderboardAppearance("avatar.sprig_default","frame.green","badge.achievement.key_keeper",null)),
                    own,
                };
                for(int rank=4;rank<=14;rank++)rows.Add(new LeaderboardEntry(rank,rank==4?"GardenerWithAnExtremelyLongDisplayName":"Gardener "+rank,49000-rank,false,Appearance:new LeaderboardAppearance("avatar.twig_default",rank%2==0?"frame.blue":"frame.orange",null,null)));
                app.PreviewLeaderboard=new LeaderboardPage(rows,own);app.Navigate(NavPlace.Leaderboard);Run(app,p,.1f);
                Expect(Shows(p,"You")&&Shows(p,"87"),"own row remains visible separately from the neighbour scroll");
                var r=LeaderboardLeagueLook.Page(p.Width,p.Height,p.Insets);
                Drag(p,r.List.CenterX,r.List.CenterY,r.List.CenterX,r.List.CenterY-r.W*.12f);Run(app,p,.1f);
                Expect(app.LeaderboardScrollOffset>0,"the places scroll under the fixed title and own row");
                p.Slots.Clear();Run(app,p,.1f);
                Expect(p.Slots.Contains(LeaderboardLeagueLook.BadgeSlot(LeagueBadge.Green)),"the pinned own row at 248 wears the green badge");
            });
            foreach(var sample in new[]{(230,false),(231,true)})
            {
                var scene=sample;
                yield return new Fixture(scene.Item1,"settings-petals-"+(scene.Item2?"pause":"home"),"Petal controls persist without resetting progress",(p,data)=>
                {
                    var app=Progressed(App(data),content,43);CloseAll(app);
                    if(scene.Item2){app.LoadLevel(12);CloseDemo(app);Run(app,p,.1f);app.OpenOverlay(Overlay.Pause);}
                    app.OpenOverlay(Overlay.Settings);Run(app,p,.5f);
                    int level=app.Meta.CurrentLevel,initial=app.Meta.Economy.Petals;
                    Tap(p,p.Texts.First(t=>t.Text=="+1000").Box);Run(app,p,.1f);
                    Expect(app.Meta.Economy.Petals==initial+1000,"+1000 credits the live wallet");
                    Tap(p,p.Texts.First(t=>t.Text=="+100").Box);Run(app,p,.1f);
                    Tap(p,p.Texts.First(t=>t.Text=="−100").Box);Run(app,p,.1f);
                    Expect(app.Meta.Economy.Petals==initial+1000,"plus and minus are balanced");
                    Tap(p,p.Texts.Where(t=>t.Text=="Reset").OrderBy(t=>t.Box.CenterY).Last().Box);Run(app,p,.1f);
                    Tap(p,p.Texts.First(t=>t.Text=="−100").Box);Run(app,p,.1f);
                    Expect(app.Meta.Economy.Petals==0&&app.Meta.CurrentLevel==level,"wallet reset and subtract at zero leave level intact");
                    Expect(app.IsOpen(Overlay.Settings)&&app.Screen==(scene.Item2?Design.Screen.Level:Design.Screen.Home),"wallet buttons keep the current screen and Settings open");
                    Tap(p,p.Texts.First(t=>t.Text=="+1000").Box);Run(app,p,.1f);
                    var restored=App(data);Expect(restored.Meta.Economy.Petals==1000&&restored.Meta.CurrentLevel==level,"balance persists to disk");
                    Expect(Shows(p,PlaytestText.T("settings.petals_label")+" "+NumberText.Group(1000)),"label refreshes on the same card");
                });
            }
            yield return new Fixture(27, "wardrobe", "Extra: Wardrobe's coming-soon page (the 3D Wardrobe removed on 2026-12-09), shown while Home's team is not in", (p, data) =>
            {
                // The bottom menu's Wardrobe opens "My Glade" over Home (the owner's word of 2026-12-20, frames 560–570); the "new
                // looks are coming soon" page in the locked page's look, with no padlock, is its place while Home's team is not in.
                // Its Shop opens the Store page over it (whose back returns here), its Leaderboard the Leaderboard page, whose Album
                // opens the Scene Album page.
                DesignApp app = Progressed(App(data), content, 87);
                CloseAll(app);
                Run(app, p, 0.1f);
                Expect(Nav(p, app).Places.Count == 5, "every place shows on a progressed Home");
                Tap(p, NavTouch(p, app, NavPlace.Wardrobe));
                Expect(app.TeamReady && app.Screen == Design.Screen.Home && app.IsOpen(Overlay.HomeTeam), "the bottom menu's Wardrobe opens My Glade over Home");
                Run(app, p, 0.1f);
                app.CloseTeam(keep: false);
                app.OpenWardrobe();
                Expect(app.Screen == Design.Screen.Wardrobe, "the Wardrobe page");
                Run(app, p, 0.1f);
                Expect(Shows(p, PlaytestText.T("wardrobe.soon_message")), "the Wardrobe page says new looks are coming soon");
                Tap(p, NavTouch(p, app, NavPlace.Shop));
                Expect(app.Screen == Design.Screen.Store && app.StoreReturn == Design.Screen.Wardrobe, "the Wardrobe's Shop opens the Store page over it");
                Run(app, p, 0.1f);
                Expect(app.Back() && app.Screen == Design.Screen.Wardrobe, "the Store page has no back (2026-12-16): the system back returns to the Wardrobe");
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Leaderboard));
                Expect(app.Screen == Design.Screen.Leaderboard && app.Overlays.Count == 0, "the Wardrobe's Leaderboard opens the Leaderboard page");
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Album));
                Expect(app.Screen == Design.Screen.Album && app.Overlays.Count == 0, "the Leaderboard page's Album opens the Scene Album page");
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Wardrobe));
                Expect(app.Screen == Design.Screen.Home && app.IsOpen(Overlay.HomeTeam), "the Scene Album page's Wardrobe opens My Glade over Home");
                Run(app, p, 0.1f);
                app.CloseTeam(keep: false);
                app.OpenWardrobe();
                Run(app, p, 0.5f);
            });
            yield return new Fixture(28, "home-heroes", "Extra: Home's animated heroes in their stock look (spec 005 FR-028)", (p, data) =>
            {
                // The progressed Home with the four heroes in their stock look (the 3D Wardrobe was removed on 2026-12-09).
                // A tap on Play still plays; a tap on Twig's body makes it react at once, shown mid-reaction.
                DesignApp app = Progressed(App(data), content, 87);
                CloseAll(app);
                Run(app, p, 0.5f);
                Tap(p, ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)).Play);
                Expect(app.Screen == Design.Screen.Level, "a tap on Play plays, whatever hero stands behind it");
                app.GoHome();
                CloseAll(app);
                Run(app, p, 0.5f);
                Box picture = HomeLayers.Stage(new Box(0f, 0f, p.Width, p.Height));
                Box twig = HeroMotion.PictureBox(HomeLayers.HeroCell(picture, Family.Twig), HeroMotion.Frame(Family.Twig, MotionClip.Idle, 0));
                Expect(!app.HomeMotion.Player(Family.Twig).Busy(app.Now), "Twig idles before the tap");
                p.Dispatch(twig.CenterX, twig.Top + (twig.Height * 0.7f));
                Expect(app.HomeMotion.Player(Family.Twig).Busy(app.Now), "a tap on Twig makes it react at once");
                Expect(app.Screen == Design.Screen.Home && app.Overlays.Count == 0, "a tap on a hero opens nothing");
                Run(app, p, 0.6f);
            });
            yield return new Fixture(29, "store-locked", "Extra: locked Store page (spec 005 FR-030)", (p, data) =>
            {
                // Level 5: the bottom menu's Shop, locked, still opens the Store page, which says from which level it is
                // available (the roadmap's L12), the Shop raised in the medallion; its back returns to Home.
                DesignApp app = Early(App(data), content, 4);
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Shop));
                Expect(app.Screen == Design.Screen.Store && app.StoreReturn == Design.Screen.Home, "the locked Shop opens the Store page");
                Expect(app.UnlockLevel(NavPlace.Shop) == 12, "the Store opens from the roadmap's level 12");
                Run(app, p, 0.1f);
                Expect(Shows(p, "Available from level 12"), "the locked Store page says its level");
                Expect(Nav(p, app).Active == NavPlace.Shop, "the locked Store page raises the Shop");
                Tap(p, NavTouch(p, app, NavPlace.Home));
                Expect(app.Screen == Design.Screen.Home && app.Overlays.Count == 0, "the locked Store page has no back (2026-12-16): the bottom menu's Home returns");
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Shop));
                Expect(app.Screen == Design.Screen.Store, "the locked Shop opens the Store page again");
                Run(app, p, 0.5f);
            });
            yield return new Fixture(30, "wardrobe-early", "Extra: the Wardrobe's coming-soon page at Level 15", (p, data) =>
            {
                // Level 15: the Store, the Leaderboard and the Collection are open; the Wardrobe place opens My Glade (the owner's
                // word of 2026-12-20), its coming-soon page (no padlock, no level) while Home's team is not in. Its Shop opens the
                // open Store page over it, whose back returns here, and so does its Petals "+".
                DesignApp app = Progressed(App(data), content, 14);
                CloseAll(app);
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Wardrobe));
                Expect(app.PlaceOpen(NavPlace.Wardrobe) && app.IsOpen(Overlay.HomeTeam), "the Wardrobe place is open and opens My Glade");
                Run(app, p, 0.1f);
                app.CloseTeam(keep: false);
                app.OpenWardrobe();
                Expect(app.Screen == Design.Screen.Wardrobe, "the Wardrobe page");
                Run(app, p, 0.1f);
                Expect(Shows(p, PlaytestText.T("wardrobe.soon_message")) && !Shows(p, "Available from level 44"), "the Wardrobe page says new looks are coming soon, with no level");
                Tap(p, NavTouch(p, app, NavPlace.Shop));
                Expect(app.Screen == Design.Screen.Store && app.StoreReturn == Design.Screen.Wardrobe, "the Wardrobe's Shop opens the Store page over it");
                Run(app, p, 0.1f);
                Expect(!Shows(p, "Available from level 12"), "the Store page is open at Level 15");
                Expect(app.Back() && app.Screen == Design.Screen.Wardrobe, "the Store page has no back (2026-12-16): the system back returns to the Wardrobe page");
                p.Slots.Clear();
                Run(app, p, 0.1f);
                Expect(!p.Slots.Contains("ui.pill.petals"), "the Wardrobe page shows no coins (2026-12-16)");
                Run(app, p, 0.5f);
            });
            yield return new Fixture(31, "leaderboard-locked", "Extra: locked Leaderboard page (spec 005 FR-030)", (p, data) =>
            {
                // A new profile on Home (Level 1): the menu's Scene Album (spec 007, in the Collection's place) opens its page
                // saying it is available from level 27 (the roadmap's), its back returning to Home; the Leaderboard's page
                // says level 10 (the roadmap's), the Leaderboard raised, and the system back returns to Home.
                DesignApp app = App(data);
                app.GoHome();
                CloseAll(app);
                Run(app, p, 0.1f);
                Expect(app.Meta.CurrentLevel == 1 && !app.PlaceOpen(NavPlace.Album), "a new profile's Scene Album is locked");
                Tap(p, NavTouch(p, app, NavPlace.Album));
                Expect(app.Screen == Design.Screen.Album && app.Overlays.Count == 0, "the locked Scene Album opens its page");
                Run(app, p, 0.5f);
                Expect(Shows(p, "Available from level 27"), "the locked Scene Album page says level 27");
                Expect(Nav(p, app).Active == NavPlace.Album, "the locked Scene Album page raises the Album");
                Tap(p, NavTouch(p, app, NavPlace.Home));
                Expect(app.Screen == Design.Screen.Home, "the locked Scene Album page has no back (2026-12-16): the bottom menu's Home returns");
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Leaderboard));
                Expect(app.Screen == Design.Screen.Leaderboard && app.Overlays.Count == 0, "the locked Leaderboard opens its page");
                Expect(app.UnlockLevel(NavPlace.Leaderboard) == 10, "the Leaderboard opens from the roadmap's level 10");
                Run(app, p, 0.1f);
                Expect(Shows(p, "Available from level 10"), "the locked Leaderboard page says level 10");
                Expect(app.Back() && app.Screen == Design.Screen.Home, "the system back returns from the locked Leaderboard page to Home");
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Album));
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Leaderboard));
                Expect(app.Screen == Design.Screen.Leaderboard, "the locked Scene Album page's Leaderboard opens the locked Leaderboard page");
                Run(app, p, 0.5f);
            });
            yield return new Fixture(32, "remove-ads", "Extra: Remove Ads card (spec 005 FR-033)", (p, data) =>
            {
                // Level 15, past the Store's unlock: a tap on Home's No Ads bubble still opens the Remove Ads card, not the
                // Store page (the owner: "a separate Remove Ads popup; it is always there"). Purchases are off in the
                // playtest: its button reads "Unavailable" over the offline line, and Restore says purchases are offline
                // under the card. The system back closes it; the frame shows it open again.
                DesignApp app = Progressed(App(data), content, 14);
                CloseAll(app);
                Run(app, p, 0.1f);
                Expect(app.PlaceOpen(NavPlace.Shop), "the Store is open at Level 15");
                Box noAds = HomeScreen.BubbleBox(ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)), app, "noads");
                Tap(p, noAds);
                Expect(app.Screen == Design.Screen.Home && app.Overlays.Count == 1 && app.IsOpen(Overlay.RemoveAds), "a tap on the No Ads scene opens the Remove Ads card");
                Run(app, p, 0.5f);
                string offline = PlaytestText.T("store.offline");
                Expect(Shows(p, PlaytestText.T("remove_ads.title")) && Shows(p, PlaytestText.T("store.unavailable")) && Shows(p, offline), "the card says purchases are unavailable");
                Expect(!Shows(p,PlaytestText.T("remove_ads.restore")),"Restore Purchases is absent from the No Ads window");
                Expect(app.Back() && app.Overlays.Count == 0 && app.Screen == Design.Screen.Home, "the system back closes the Remove Ads card");
                Run(app, p, 0.1f);
                Tap(p, noAds);
                Expect(app.IsOpen(Overlay.RemoveAds), "the No Ads scene opens the card again");
                Run(app, p, 0.5f);
            });
        }

        /// <summary>
        /// The profile page and its edit card (spec 005 FR-037): the page at Level 15 with a bought avatar filling its disc
        /// in a free frame picked before the Wardrobe opens (39), the card's avatars with a purchase and short Petals (40),
        /// and at Level 45 a new name and the five free frames with the owned ones (41; the owner, 2026-10-06).
        /// </summary>
        public static IEnumerable<Fixture> Profile(ContentSet content)
        {
            DesignApp App(string data) => new DesignApp(data, content, new Silence(), false) { TextPrompt = new FixedPrompt("Rosie") };
            Box HomeAvatar(SkiaPainter p) => HomeScreen.AvatarBox(p, ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p)));

            yield return new Fixture(39, "profile", "Extra: profile page (spec 005 FR-037)", (p, data) =>
            {
                // Level 15 with 1240 Petals and Drop's sailor avatar bought: Home's avatar opens the page, which shows it in
                // the card with the default name, the ID, the joining month, the Level plaque, the stats and the
                // achievements on their way to bronze. The Wardrobe is still closed, yet the card's Frame tab lists the five
                // free frames (the owner, 2026-10-06): the Wooden Frame, the buttons' wood since spec 005 FR-047, is picked and
                // saved, and the page shows it with the references' flowers over two corners.
                DesignApp app = Progressed(App(data), content, 14);
                CloseAll(app);
                Expect(app.Meta.Profile.TryBuy("avatar.drop_sailor_sticker"), "an avatar for 300 Petals");
                Run(app, p, 0.1f);
                Tap(p, HomeAvatar(p));
                Expect(app.Screen == Design.Screen.Profile, "Home's avatar opens the profile page");
                Run(app, p, 0.4f);
                Expect(p.Slots.Contains(OwnerPictures.AvatarSlot) && p.Slots.Contains("cosmetic.frame.orange") && app.Meta.Wardrobe.Profile.Frame?.Id == "frame.orange", "the avatar's picture in the standard orange frame until another is picked");
                Tap(p, ProfilePage(p).Avatar);
                Run(app, p, 0.5f);
                ProfileEditPopupRegions edit = ProfileEditPopup(p);
                Tap(p, Box.FromCenter(edit.Tabs.Left + (edit.Tabs.Width * 1.5f / ProfileEditor.Tabs.Count), edit.Tabs.CenterY, 1f, 1f));
                Run(app, p, 0.1f);
                ProfileEditor editor = app.ProfileEditor!;
                Expect(editor.Tab == ProfileTab.Frame && !editor.IsLocked(Client.Meta.Wardrobe.CosmeticKind.Frame), "the Frame tab is open at Level 15");
                PickProfileCell(app,p,4,frames:true);Run(app,p,.1f);
                Expect(editor.Owned(Client.Meta.Wardrobe.CosmeticKind.Frame).Count == 9 && ProfileFrameMotion.Standard.All(f => p.Slots.Contains(ProfileFrameMotion.Slot(f))), "the owner's four standard frames, each drawn, his four animated ones and the summer's");
                app.ProfileScrollOffset=0;Run(app,p,.1f);
                Tap(p, ProfileCell(edit, 1, true));
                Run(app, p, 0.1f);
                Expect(editor.FrameId == "frame.pink", "the Pink Frame picked");
                Tap(p, edit.Button);
                Expect(!app.IsOpen(Overlay.ProfileEdit) && app.Meta.Wardrobe.Profile.Frame?.Id == "frame.pink", "Save shows it on the profile at Level 15");
                Run(app, p, 0.4f);
                ProfileService profile = app.Meta.Profile;
                Expect(Shows(p, PlaytestText.F("profile.default_name", profile.DefaultNumber)), "the default name");
                Expect(Shows(p, PlaytestText.F("profile.id", profile.ShortId)) && Shows(p, PlaytestText.F("profile.joined", profile.JoinedMonth)), "the ID and the joining month");
                Expect(Shows(p, PlaytestText.F("common.level", 15)), "the Level plaque");
                Expect(Shows(p, PlaytestText.T("profile.achievements")) && Shows(p, PlaytestText.T("memories.title")), "the two plaques");
                Expect(p.Slots.Contains(OwnerPictures.AvatarSlot) && p.Slots.Contains("ui.profile.plaque"), "the avatar picture and the plaques");
                Expect(p.Slots.Contains("cosmetic.frame.pink"), "the page shows the picked Pink Frame");
            });
            yield return new Fixture(40, "profile-edit", "Extra: profile edit card, avatars (spec 005 FR-037)", (p, data) =>
            {
                // The avatar's tap opens the card on Avatar: the free four and the owner's six animated ones, then the ten with their prices. A 600 one is
                // bought (640 Petals left), a 1200 one is too dear: its button says "Buy for 1 200" and Petals are short.
                DesignApp app = Progressed(App(data), content, 14);
                CloseAll(app);
                Run(app, p, 0.1f);
                Tap(p, HomeAvatar(p));
                Run(app, p, 0.1f);
                Tap(p, ProfilePage(p).Avatar);
                Expect(app.IsOpen(Overlay.ProfileEdit) && app.ProfileEditor!.Tab == ProfileTab.Avatar, "the avatar opens the card on Avatar");
                Run(app, p, 0.5f);
                ProfileEditPopupRegions r = ProfileEditPopup(p);
                PickProfileCell(app,p,AvatarCatalog.All.ToList().FindIndex(a => a.Id == "avatar.sprig_flower_crown_3d"));
                Run(app, p, 0.1f);
                Expect(Shows(p, PlaytestText.F("profile.buy", NumberText.Group(600))), "a 600 avatar to buy");
                Tap(p, r.Button);
                Expect(app.IsOpen(Overlay.Purchase) && app.Meta.Economy.Petals == 1240, "Buy asks the purchase confirmation first, nothing spent (FR-040)");
                Run(app, p, 0.5f);
                Tap(p, ScreenLayout.PurchaseConfirm(p.Width, p.Height, p.Insets).Confirm);
                Expect(!app.IsOpen(Overlay.Purchase) && app.IsOpen(Overlay.ProfileEdit), "the confirmation's Buy closes it over the edit card");
                Expect(app.Meta.Economy.Petals == 640 && app.Meta.Profile.Avatar.Id == "avatar.sprig_flower_crown_3d", "bought and shown");
                Run(app, p, 0.1f);
                Expect(Shows(p, PlaytestText.T("profile.bought")) && Shows(p, PlaytestText.T("profile.save")), "the card stays, its button now Save");
                PickProfileCell(app,p,AvatarCatalog.All.ToList().FindIndex(a => a.Id == "avatar.bloom_jeweled_crown_magic"));
                Run(app, p, 0.1f);
                Tap(p, r.Button);
                Expect(app.HomeToastText == PlaytestText.T("gameplay.not_enough_petals") && app.Meta.Economy.Petals == 640, "Petals short for 1 200");
                Run(app, p, 1.8f);
                Expect(Shows(p, PlaytestText.F("profile.buy", NumberText.Group(1200))), "the button keeps the price");
            });
            yield return new Fixture(41, "profile-frames", "Extra: profile edit card, name and frames (spec 005 FR-037)", (p, data) =>
            {
                // Level 45, the Wardrobe open: the pencil opens the card on Name, "Change name" asks the host (here "Rosie")
                // and Save keeps it; the card again on Frame lists the owner's standard and animated frames, then the owned ones,
                // on the avatar; the shown one (the newest owned, Ivy) is checked until a tap picks the Pink Frame.
                DesignApp app = Progressed(App(data), content, 44);
                CloseAll(app);
                // Two frames and a badge as later milestones give them.
                foreach (string item in new[] { "frame.daisy", "frame.ivy", "badge.sprout" })
                {
                    app.Meta.Save.Cosmetics.Owned.Add(item);
                }

                Run(app, p, 0.1f);
                Tap(p, HomeAvatar(p));
                Run(app, p, 0.1f);
                ProfilePageRegions page = ProfilePage(p);
                Tap(p, page.Edit);
                Expect(app.IsOpen(Overlay.ProfileEdit) && app.ProfileEditor!.Tab == ProfileTab.Name, "the pencil opens the card on Name");
                Run(app, p, 0.5f);
                ProfileEditPopupRegions r = ProfileEditPopup(p);
                Tap(p, r.NameField);
                Run(app, p, 0.1f);
                Expect(app.Meta.Profile.Name == null && Shows(p, "Rosie"), "the typed name waits for Save");
                Tap(p, r.Button);
                Expect(!app.IsOpen(Overlay.ProfileEdit) && app.Meta.Profile.Name == "Rosie", "Save keeps the name and closes the card");
                Run(app, p, 0.1f);
                Expect(Shows(p, "Rosie"), "the page shows the name");
                Tap(p, page.Avatar);
                Run(app, p, 0.1f);
                Tap(p, Box.FromCenter(r.Tabs.Left + (r.Tabs.Width * 1.5f / ProfileEditor.Tabs.Count), r.Tabs.CenterY, 1f, 1f));
                Expect(app.ProfileEditor!.Tab == ProfileTab.Frame, "the Frame tab");
                Run(app, p, 0.5f);
                ProfileEditor editor = app.ProfileEditor;
                Expect(editor.Owned(Client.Meta.Wardrobe.CosmeticKind.Frame).Count == 11, "the owner's four standard and four animated frames, the summer's and the two owned ones at Level 45");
                Expect(editor.FrameId == "frame.ivy", "the newest owned frame is shown by default before the standard one");
                Expect(p.Slots.Contains("cosmetic.frame"), "visible frame cards and the fixed profile preview");
                Tap(p, ProfileCell(r, 1, true));
                Run(app, p, 0.2f);
                Expect(editor.FrameId == "frame.pink", "a tap picks the Pink Frame");
            });
        }

        public static IEnumerable<Fixture> ProfileGame(ContentSet content)
        {
            DesignApp Ready(string data)
            {
                var app=Progressed(new DesignApp(data,content,new Silence(),false){TextPrompt=new FixedPrompt("Rosie")},content,44);CloseAll(app);
                foreach(string id in new[]{"frame.daisy","frame.ivy","badge.sprout","badge.watering_can"})app.Meta.Save.Cosmetics.Owned.Add(id);
                app.Meta.Profile.Rename("Rosie");app.Meta.Profile.Choose(AvatarCatalog.DefaultId);app.Meta.Wardrobe.Show("frame.pink");app.Meta.Wardrobe.Show("badge.sprout");app.OpenProfile();return app;
            }
            yield return new Fixture(57,"profile-game-avatar","Game profile: Avatar, unchanged shared summary",(p,data)=>
            {
                var app=Ready(data);Run(app,p,.1f);app.OpenProfileEdit(ProfileTab.Avatar);Run(app,p,.2f);
                var editor=app.ProfileEditor!;string avatar=editor.AvatarId,frame=editor.FrameId!,badge=editor.BadgeId!,name=editor.Name!;
                foreach(var tab in ProfileEditor.Tabs){editor.Tab=tab;Run(app,p,.1f);Expect(editor.AvatarId==avatar&&editor.FrameId==frame&&editor.BadgeId==badge&&editor.Name==name,"switching tabs preserves the exact pending profile");}
                editor.Tab=ProfileTab.Avatar;Run(app,p,.1f);
                var r=ProfileEditPopup(p);int petals=app.Meta.Economy.Petals;
                Drag(p,r.Grid.CenterX,r.Grid.CenterY,r.Grid.CenterX,r.Grid.CenterY-180);Run(app,p,.1f);
                Expect(app.ProfileScrollOffset>0&&app.Overlays.Count==1&&app.Meta.Economy.Petals==petals,"drag never buys an avatar");
                Drag(p,r.Grid.CenterX,r.Grid.CenterY,r.Grid.CenterX,r.Grid.CenterY+6000);Run(app,p,.1f);Expect(app.ProfileScrollOffset==0,"catalog returns to initial viewport");
                Tap(p,PageTabs.Segment(r.Tabs,3,4));Run(app,p,.1f);Expect(app.ProfileEditor!.Tab==ProfileTab.Name,"fixed tabs still respond after a scroll");
                Tap(p,r.NameField);Run(app,p,.1f);Tap(p,PageTabs.Segment(r.Tabs,0,4));Run(app,p,.1f);
            });
            yield return new Fixture(58,"profile-game-badge","Game profile: compact owned badge selector",(p,data)=>
            {
                var app=Ready(data);Run(app,p,.1f);app.OpenProfileEdit(ProfileTab.Badge);Run(app,p,.1f);var r=ProfileEditPopup(p);
                int petals=app.Meta.Economy.Petals;Tap(p,ProfileCell(r,0));Run(app,p,.1f);Expect(app.ProfileEditor!.BadgeId==null&&app.Meta.Wardrobe.Profile.Badge!=null,"No badge is pending until Save");
                Tap(p,r.Button);Run(app,p,.1f);Expect(app.Meta.Wardrobe.Profile.Badge==null&&app.Meta.Economy.Petals==petals,"No badge saves without spending");
                app.OpenProfileEdit(ProfileTab.Badge);Run(app,p,.1f);
                int sprout=app.ProfileEditor!.Owned(Client.Meta.Wardrobe.CosmeticKind.Badge).ToList().FindIndex(i=>i.Id=="badge.sprout")+1;PickProfileCell(app,p,sprout);Run(app,p,.1f);
                Tap(p,r.Button);Run(app,p,.1f);Expect(app.Meta.Wardrobe.Profile.Badge!.Id=="badge.sprout","selected badge saved");app.OpenProfileEdit(ProfileTab.Badge);Run(app,p,.1f);
            });
            yield return new Fixture(59,"profile-game-name","Game profile: direct name field",(p,data)=>
            {
                var app=Ready(data);Run(app,p,.1f);app.OpenProfileEdit(ProfileTab.Name);Run(app,p,.1f);var r=ProfileEditPopup(p);
                Expect(!app.ProfileEditor!.EnterName(" !!! "),"invalid names remain rejected");Tap(p,r.NameField);Run(app,p,.1f);
                Expect(app.ProfileEditor.Name=="Rosie","the field opens the native host prompt");
                Tap(p,r.Button);Run(app,p,.1f);Expect(app.Meta.Profile.Name=="Rosie"&&!app.IsOpen(Overlay.ProfileEdit),"Save keeps the name and returns to Profile");app.OpenProfileEdit(ProfileTab.Name);Run(app,p,.1f);
            });
            yield return new Fixture(60,"profile-game","Game profile: approved landing composition",(p,data)=>
            {
                // As the owner's mockup of 2026-12-18: the Royal Hearts frame and the First Sprout badge worn, its achievement in the green rim.
                var app=Ready(data);
                Expect(app.Meta.Wardrobe.Show("frame.royal_hearts")&&app.Meta.Wardrobe.Show("badge.achievement.first_bloom"),"the free Royal Hearts frame and the earned First Sprout badge");
                Run(app,p,.1f);app.OpenAchievements();Run(app,p,.1f);
                Expect(p.Slots.Contains("ui.profile.worn"),"the worn badge's achievement in its green rim on their page");
                app.Back();Run(app,p,1.5f);
            });
            yield return new Fixture(61,"profile-game-avatar-buy","Game profile: purchase button and cancellation",(p,data)=>
            {
                var app=Ready(data);Run(app,p,.1f);app.OpenProfileEdit(ProfileTab.Avatar);Run(app,p,.1f);var r=ProfileEditPopup(p);
                int paid=app.Meta.Profile.Avatars.ToList().FindIndex(a=>a.Tier!=AvatarTier.Free);PickProfileCell(app,p,paid);Run(app,p,.1f);
                Expect(app.ProfileEditor!.NeedsBuying&&Shows(p,PlaytestText.F("profile.buy",NumberText.Group(app.ProfileEditor.Price))),"a picked avatar not owned turns Save into its purchase");
                int petals=app.Meta.Economy.Petals;Tap(p,r.Button);Run(app,p,.2f);
                Expect(app.IsOpen(Overlay.Purchase)&&app.Meta.Economy.Petals==petals,"Buy asks before buying");app.Back();Run(app,p,.1f);
                Expect(app.Meta.Economy.Petals==petals&&!app.Meta.Profile.Owns(app.Meta.Profile.Avatars[paid]),"Cancel buys nothing");
                Tap(p,r.Button);Run(app,p,.3f);
            });
            yield return new Fixture(62,"profile-game-badges-scroll","Game profile: all earned badges remain reachable",(p,data)=>
            {
                var app=Ready(data);app.Meta.Save.Progression.HighestCompletedLevel=5000;
                foreach(var def in Achievements.All)if(def.Kind==AchievementKind.WinFact)app.Meta.Save.Stats.Groups[Achievements.FactPrefix+def.Id]=new SortedDictionary<string,long>{{"fixture",1000}};
                Run(app,p,.1f);app.OpenProfileEdit(ProfileTab.Badge);Run(app,p,.1f);var r=ProfileEditPopup(p);int count=app.ProfileEditor!.Owned(Client.Meta.Wardrobe.CosmeticKind.Badge).Count+1;
                Expect(count>14,"more than the old fixed grid's capacity");PickProfileCell(app,p,count-1);Run(app,p,.1f);Expect(app.ProfileScrollOffset>0&&app.ProfileEditor.BadgeId!=null,"final earned badge remains selectable after scrolling");
                string shown=app.Meta.Wardrobe.Profile.Badge!.Id;Expect(app.Back()&&app.Meta.Wardrobe.Profile.Badge!.Id==shown,"back discards pending edits");
                app.OpenProfileEdit(ProfileTab.Badge);Run(app,p,.1f);PickProfileCell(app,p,count-1);Run(app,p,.1f);
            });
            yield return new Fixture(63,"profile-game-achievements-last","The achievements' page scrolled to its end",(p,data)=>
            {
                var app=Ready(data);Run(app,p,.1f);app.OpenAchievements();Run(app,p,.1f);
                app.Memory.AwardsScroll=99999f;Run(app,p,.1f);
                Expect(app.Memory.Page.Count==Achievements.All.Count&&Shows(p,PlaytestText.T(app.Memory.Page[app.Memory.Page.Count-1].Def.NameKey)),"the last achievement is reachable");
            });
            yield return new Fixture(65,"profile-game-frame","Game profile: Frame with the same summary as every other tab",(p,data)=>{var app=Ready(data);Run(app,p,.1f);app.OpenProfileEdit(ProfileTab.Frame);Run(app,p,.1f);});
            yield return new Fixture(64,"profile-game-store-return","Game profile: shopping retains the edit draft",(p,data)=>
            {
                var app=Ready(data);Run(app,p,.1f);app.OpenProfileEdit(ProfileTab.Frame);Run(app,p,.1f);var editor=app.ProfileEditor!;editor.PickFrame("frame.ivy");
                app.OpenStoreFromProfileEdit();Run(app,p,.1f);Expect(app.Screen==Design.Screen.Store,"plus opens Shop");app.CloseStore();Run(app,p,.1f);
                Expect(app.ProfileEditor==editor&&editor.FrameId=="frame.ivy"&&editor.Tab==ProfileTab.Frame,"return from Shop retains draft and tab");
            });
        }

        public static IEnumerable<Fixture> NavigationControls(ContentSet content)
        {
            DesignApp Ready(string data)
            {
                var app=Progressed(new DesignApp(data,content,new Silence(),false),content,87);CloseAll(app);
                app.Meta.Profile.Rename("Rosie");app.Meta.Profile.Choose(AvatarCatalog.DefaultId);app.Meta.Save.Cosmetics.Owned.Add("badge.watering_can");app.Meta.Save.Cosmetics.Owned.Add("badge.sprout");return app;
            }
            var examples=new[]{(Number:66,Slug:"home-controls-wood",Frame:"frame.orange",Badge:(string?)null),(Number:67,Slug:"home-controls-leaf",Frame:"frame.green",Badge:(string?)"badge.sprout"),(Number:68,Slug:"home-controls-gold",Frame:"frame.royal_hearts",Badge:(string?)"badge.watering_can")};
            foreach(var example in examples)
            {
                var item=example;
                yield return new Fixture(item.Number,item.Slug,"Illustrated navigation: live frame and badge",(p,data)=>
                {
                    var app=Ready(data);app.Meta.Wardrobe.Show(item.Frame);
                    if(item.Badge==null)app.Meta.Wardrobe.HideProfile(Client.Meta.Wardrobe.CosmeticKind.Badge);else app.Meta.Wardrobe.Show(item.Badge);
                    Run(app,p,.2f);Expect(app.Meta.Wardrobe.Profile.Frame?.Id==item.Frame&&app.Meta.Wardrobe.Profile.Badge?.Id==item.Badge,"Home uses the selected live cosmetics");
                    var r=ScreenLayout.ReferenceHome(p.Width,p.Height,p.Insets);Tap(p,GameNavigationDesign.ProfileBounds(r.Avatar));Run(app,p,.1f);
                    Expect(app.Screen==Design.Screen.Profile&&Shows(p,"Rosie"),"the full profile opens from the portrait");
                    app.Back();RunTo(app,p,HomePromo.DailyAt+1.6f);Expect(!Shows(p,"Rosie"),"Home omits the player name beneath the live portrait");
                });
            }
            yield return new Fixture(69,"shop-wallet-large","Illustrated wallet: grouped six-digit balance",(p,data)=>
            {
                var app=Ready(data);app.Meta.Save.Wallet.AddPetals(120000-app.Meta.Economy.Petals);Run(app,p,1.5f);app.OpenStore();Run(app,p,1.5f);
                Expect(Shows(p,NumberText.Group(120000)),"the small page wallet shows a large live balance");
            });
            yield return new Fixture(71,"shop-scroll-behind-menu","Shop content continues behind the opaque wooden menu",(p,data)=>
            {
                var app=Ready(data);app.OpenStore();Run(app,p,.3f);
                var r=ScreenLayout.ReferenceStore(p.Width,p.Height,p.Insets);Box area=ShopBodyDesign.Bounds(r);
                var nav=HomeScreen.Nav(p,NavPlace.Shop);Box face=GameNavigationDesign.NavButton(nav,0),wall=GameNavigationDesign.NavBacking(nav,p.Width);
                Expect(p.ScrollAt(area.CenterX,area.CenterY)>=0,"catalog receives vertical drags");
                Expect(p.ScrollAt(face.CenterX,face.CenterY)<0,"selected menu tile blocks catalog drags");
                Expect(p.ScrollAt(face.CenterX,face.Top+nav.W*.006f)<0,"raised selected inset blocks catalog drags above the console");
                var captions=p.Texts.Where(t=>t.Box.Top>=nav.Top-nav.W*.025f&&BottomNav.Order.Any(place=>t.Text==PlaytestText.T(GameNavigationDesign.NameKey(place)))).ToList();
                Expect(captions.Count==1&&captions[0].Text==PlaytestText.T(GameNavigationDesign.NameKey(NavPlace.Shop)),"only the selected destination has a caption");
                Expect(p.ScrollAt(area.CenterX,wall.Top+nav.W*.005f)<0,"console top lip blocks catalog drags");
                Box backing=GameNavigationDesign.NavBacking(nav,p.Width);
                Expect(p.ScrollAt(nav.Safe.Left+nav.W*.01f,backing.Top+nav.W*.02f)<0,"opaque console shields gaps and side edges");
                for(int i=1;i<nav.Places.Count;i++)Expect(p.ScrollAt(nav.PlaceBoxes[i].Left,backing.Top+nav.W*.06f)<0,"dividers block catalog drags");
                Expect(p.ScrollAt(backing.CenterX,backing.Bottom-nav.W*.005f)<0,"bottom inset blocks catalog drags");
                Expect(p.ScrollAt(r.Tabs.CenterX,r.Tabs.CenterY)<0,"fixed top tabs shield catalog drag starts");
                float before=app.ShopScrollOffset;Drag(p,face.CenterX,face.CenterY,face.CenterX,face.CenterY-nav.W*.1f);Run(app,p,.1f);
                Expect(app.ShopScrollOffset==before&&app.Screen==Design.Screen.Store,"dragging selected navigation does not scroll or purchase");
                Box home=GameNavigationDesign.NavTouch(nav,2);
                Drag(p,home.CenterX,home.CenterY,home.CenterX,home.CenterY-nav.W*.1f);Run(app,p,.1f);
                Expect(app.ShopScrollOffset==before&&app.Screen==Design.Screen.Store,"dragging another destination neither navigates nor scrolls");
                Drag(p,area.CenterX,area.CenterY,area.CenterX,area.CenterY-nav.W*.35f);Run(app,p,.1f);
                Expect(app.ShopScrollOffset>before,"catalog scrolls under the fixed menu");
                app.ShopScrollOffset=nav.W*.30f;Run(app,p,.1f);
            });
            yield return new Fixture(70,"gameplay-controls-fast","Illustrated gameplay controls: enabled speed",(p,data)=>
            {
                var app=Ready(data);app.Meta.Save.Settings.Speed2x=true;app.LoadLevel(12);CloseDemo(app);Run(app,p,.3f);
                Expect(app.Level!.Animator.Speed>1f&&Shows(p,"2x"),"speed material follows the actual speed state");
            });
        }
        private static void PickProfileCell(DesignApp app,SkiaPainter p,int index,bool frames=false)
        {
            var r=ProfileEditPopup(p);Box grid=r.GridOf(frames?3:4);Box cell=ProfileCell(r,index,frames).Offset(0,-app.ProfileScrollOffset);
            if(cell.Bottom>grid.Bottom)
            {
                Drag(p,grid.CenterX,grid.CenterY,grid.CenterX,grid.CenterY-(cell.Bottom-grid.Bottom)-grid.Width*.015f);Run(app,p,.1f);
            }
            cell=ProfileCell(r,index,frames).Offset(0,-app.ProfileScrollOffset);Tap(p,cell);
        }

        /// <summary>The profile page's regions (the kit's <see cref="ProfilePageLook"/>).</summary>
        internal static ProfilePageRegions ProfilePage(SkiaPainter p) => ProfilePageLook.Page(p.Width,p.Height,p.Insets);

        /// <summary>Edit profile's regions inside its popup card, once the card has popped in.</summary>
        internal static ProfileEditPopupRegions ProfileEditPopup(SkiaPainter p) =>
            ProfilePageLook.Edit(p.Width,p.Height,p.Insets);

        /// <summary>Cell <paramref name="index"/> of Edit profile's grid before any scroll: three framed avatars to a row, else four.</summary>
        internal static Box ProfileCell(ProfileEditPopupRegions r,int index,bool frames=false) => ProfilePageLook.Cell(r.GridOf(frames?3:4),index,frames?3:4);

        /// <summary>
        /// The Store's Animations tab (spec 005 FR-038): the free style's card (Munchers) and the six bought clearing styles (Blossom first), each with
        /// its live preview; at Level 45 Fireflies is bought and chosen, the others show their price; a tap buys one.
        /// </summary>
        public static IEnumerable<Fixture> Clearing(ContentSet content)
        {
            DesignApp App(string data) => new DesignApp(data, content, new Silence(), false);
            yield return new Fixture(42, "store-animations", "Extra: the Store's Animations, the clearing styles (spec 005 FR-038)", (p, data) =>
            {
                DesignApp app = Progressed(App(data), content, 44);
                app.Meta.Economy.Grant(12000, null);
                Expect(app.Meta.Clearing.Tap(ClearStyle.Fireflies, app.Meta.CurrentLevel) == ClearingTap.Bought, "Fireflies bought at Level 45");
                Expect(app.Meta.Clearing.StyleFor(46) == ClearStyle.Fireflies, "the chosen style plays on every level");
                CloseAll(app);
                app.OpenStore();
                Run(app, p, 0.1f);
                Box tabs = ScreenLayout.ReferenceStore(p.Width, p.Height, p.Insets).Tabs;
                Tap(p, Box.FromCenter(tabs.Right - (tabs.Width / 4f), tabs.CenterY, 1f, 1f));
                Expect(app.StoreTab == 1, "a tap on the Animations tab shows the clearing styles");
                Run(app, p, 6f);
                Expect(p.Slots.Contains("ui.card.clearing") && p.Slots.Contains("fx.clear.fireflies"), "the cards' live previews");
                Expect(p.Slots.Contains(CharacterArt.WalkerSlot) && "GPB".All(c => p.DrawnSprites.Contains(CharacterArt.WalkerPicture(global::Bloomlings.Core.Rounds.RoundMaterial.Of(c)))) && !p.Slots.Any(slot => slot.StartsWith("char.hero", StringComparison.Ordinal)),
                    "their walkers are the level's classic characters, not the 3D heroes (the owner's word of 2026-12-24)");
                Expect(p.Slots.Contains("tile.candy") && p.Slots.Contains(RoundLook.SideSlot) && !p.Slots.Any(slot => slot.StartsWith("tile.icon.", StringComparison.Ordinal) || slot.StartsWith("symbol.", StringComparison.Ordinal)),
                    "their cubes are the level's smooth ones, no leaf, flower or drop drawn on them (his word of the same day)");
            });

            yield return new Fixture(48, "store-animations-bonk", "Extra: the Store's Animations scrolled to its end: Head Bonk (the owner's paid style of 2026-11-04), Ninja and Paper Plane (the owner's picks of 2026-12-24) and the Parade", (p, data) =>
            {
                DesignApp app = Progressed(App(data), content, 44);
                app.Meta.Economy.Grant(12000, null);
                Expect(app.Meta.Clearing.ActionOf(ClearStyle.Bonk, app.Meta.CurrentLevel) == ClearingAction.Buy, "Head Bonk is bought from Level 40");
                Expect(app.Meta.Clearing.PriceOf(ClearStyle.Bonk) == 3500, "at the standard clearing price (economy.price.clearing)");
                CloseAll(app);
                app.OpenStore();
                Run(app, p, 0.1f);
                Box tabs = ScreenLayout.ReferenceStore(p.Width, p.Height, p.Insets).Tabs;
                Tap(p, Box.FromCenter(tabs.Right - (tabs.Width / 4f), tabs.CenterY, 1f, 1f));
                Run(app, p, 0.1f);
                app.ShopScrollOffset = 100000f;
                Run(app, p, 2.4f);
                Expect(p.Slots.Contains("fx.clear.bonk"), "the Head Bonk card's live preview");
                Expect(Shows(p, PlaytestText.T("clearing.bonk")), "its name on its card");
                Expect(new[] { ClearStyle.Ninja, ClearStyle.Plane }.All(s => p.Slots.Contains(ClearLook.SlotOf(s)) && Shows(p, PlaytestText.T("clearing." + ClearStyles.Id(s).Substring(6))) && app.Meta.Clearing.PriceOf(s) == 3500),
                    "Ninja and Paper Plane at the standard price");
                Expect(!p.Slots.Contains("fx.clear.ufo"), "a draft is in no shop");
            });

            yield return new Fixture(43, "store-animations-locked", "Extra: the Store's Animations before Level 40, the previews bright under their padlocks (spec 005 FR-038)", (p, data) =>
            {
                DesignApp app = Progressed(App(data), content, 19);
                app.Meta.Economy.Grant(12000, null);
                CloseAll(app);
                app.OpenStore();
                Run(app, p, 0.1f);

                // Free Sprig accessories add Cosmetics before L40; paid animations retain their lock.
                Box tabs = ScreenLayout.ReferenceStore(p.Width, p.Height, p.Insets).Tabs;
                Tap(p, Box.FromCenter(tabs.Right - (tabs.Width / 4f), tabs.CenterY, 1f, 1f));
                Expect(app.StoreTab == 1, "a tap on the Animations tab shows the clearing styles");
                Run(app, p, 0.1f);
                ReferenceStoreRegions r = ScreenLayout.ReferenceStore(p.Width, p.Height, p.Insets, hasCosmetics: true);
                Box bubbles = ShopCatalogDesign.ClearingCard(ShopCatalogDesign.Viewport(r,false),ClearStyles.Free.Count+ClearStyles.Bought.ToList().IndexOf(ClearStyle.Bubbles));
                int petals = app.Meta.Economy.Petals;
                Tap(p, Box.FromCenter(bubbles.CenterX, bubbles.CenterY, 1f, 1f));
                Expect(!app.Meta.Clearing.Owns(ClearStyle.Bubbles) && app.Meta.Economy.Petals == petals, "a style is not bought before Level 40");
                Run(app, p, 4f);
                Expect(p.Slots.Contains("ui.lock") && p.Slots.Contains("fx.clear.bubbles"), "the padlocks over the live previews");
            });
        }

        /// <summary>
        /// The purchase confirmation (spec 005 FR-040) and the Animations tab's buttons (FR-038 as amended on 2026-10-06):
        /// at Level 45 a booster used without charges asks first, Cancel and the system back buy nothing, Buy buys; on the
        /// Store's Animations a style's Buy asks, its Buy buys and chooses it ("Chosen"), the free style's card then reads
        /// "Choose"; the frame shows the confirmation for Pushers over the tab, its live preview in the well.
        /// </summary>
        public static IEnumerable<Fixture> Purchases(ContentSet content)
        {
            DesignApp App(string data) => new DesignApp(data, content, new Silence(), false);
            yield return new Fixture(49, "purchase-confirm", "Extra: the purchase confirmation over the Store's Animations (spec 005 FR-040)", (p, data) =>
            {
                DesignApp app = Progressed(App(data), content, 44);
                app.Meta.Economy.Grant(12000, null);
                CloseAll(app);
                PurchaseConfirmRegions confirm = ScreenLayout.PurchaseConfirm(p.Width, p.Height, p.Insets);

                // A level: Bloom Burst without charges buys one for Petals, so it asks first.
                app.LoadLevel(app.Meta.CurrentLevel);
                CloseDemo(app);
                while (app.Meta.Save.Boosters.TryUse(BoosterKind.BloomBurst))
                {
                }

                Run(app, p, 0.1f);
                LevelScreen level = app.Level!;
                VariantId variant = level.Session.Definition.Pods[0].Variant;
                int petals = app.Meta.Economy.Petals;
                int price = app.Meta.Economy.Price(BoosterKind.BloomBurst);
                level.UseBooster(BoosterKind.BloomBurst, new UseBloomBurst(variant));
                Expect(app.IsOpen(Overlay.Purchase) && app.Purchase.Offer!.Petals == price && app.Meta.Economy.Petals == petals && level.Session.BoostersUsed == 0, "a booster without charges asks before buying");
                Run(app, p, 0.5f);
                Expect(Shows(p, app.Purchase.Offer!.Name) && Shows(p,PlaytestText.T("purchase.buy")+"  "+NumberText.Group(price)), "item and actual price on the buy action are visible before spending");
                Tap(p, confirm.Close);
                Expect(app.Overlays.Count == 0 && app.Meta.Economy.Petals == petals && level.Session.BoostersUsed == 0, "Cancel buys nothing");
                Run(app, p, 0.1f);
                level.UseBooster(BoosterKind.BloomBurst, new UseBloomBurst(variant));
                Run(app, p, 0.5f);
                Tap(p, confirm.Confirm);
                Expect(app.Overlays.Count == 0 && app.Meta.Economy.Petals == petals - price && level.Session.BoostersUsed == 1 && app.Meta.Economy.Charges(BoosterKind.BloomBurst) == 0, "Buy buys the charge and uses it");

                // The Store's Animations: the cards' buttons.
                app.GoHome();
                CloseAll(app);
                app.OpenStore();
                Run(app, p, 0.1f);
                Box tabs = ScreenLayout.ReferenceStore(p.Width, p.Height, p.Insets).Tabs;
                Tap(p, Box.FromCenter(tabs.Right - (tabs.Width / 4f), tabs.CenterY, 1f, 1f));
                Expect(app.StoreTab == 1, "the Animations tab");
                Run(app, p, 0.2f);
                Expect(app.NeedsFrames && app.StoreMoving, "the live previews keep the host drawing");
                ReferenceStoreRegions r = ScreenLayout.ReferenceStore(p.Width, p.Height, p.Insets, hasCosmetics: true);
                Expect(Shows(p, PlaytestText.T("clearing.chosen")) && Shows(p, NumberText.Group(app.Meta.Clearing.PriceOf(ClearStyle.Bubbles))), "Munchers Chosen, the others their price (no Buy word)");
                petals = app.Meta.Economy.Petals;
                int bubblesCard = ClearStyles.Free.Count + ClearStyles.Bought.ToList().IndexOf(ClearStyle.Bubbles);
                Box bubblesArea = ShopCatalogDesign.Viewport(r,false);
                Box bubblesCardBox = ShopCatalogDesign.ClearingCard(bubblesArea,bubblesCard);
                Box bubbles = ShopCatalogDesign.ClearingParts(bubblesCardBox,bubblesArea.Width).Action;
                Tap(p, bubbles);
                Expect(app.IsOpen(Overlay.Purchase) && app.Purchase.Offer!.Name == PlaytestText.T("clearing.bubbles") && !app.Meta.Clearing.Owns(ClearStyle.Bubbles), "Bubbles' Buy asks first");
                Run(app, p, 0.3f);
                Tap(p, ScreenLayout.PurchaseConfirm(p.Width, p.Height, p.Insets, ShopCatalogDesign.ClearingAreaAspect).Close);
                Expect(!app.Meta.Clearing.Owns(ClearStyle.Bubbles) && app.Meta.Economy.Petals == petals, "Cancel buys nothing");
                Run(app, p, 0.1f);
                Tap(p, Box.FromCenter(bubblesCardBox.CenterX, bubblesCardBox.Top + (bubblesCardBox.Height * 0.3f), 1f, 1f));
                Expect(app.IsOpen(Overlay.Purchase), "a tap on the card's preview asks too");
                Expect(app.Back() && app.Overlays.Count == 0 && !app.Meta.Clearing.Owns(ClearStyle.Bubbles), "the system back buys nothing");
                Run(app, p, 0.1f);
                Tap(p, bubbles);
                Run(app, p, 0.5f);
                Tap(p, confirm.Confirm);
                Expect(app.Meta.Clearing.Owns(ClearStyle.Bubbles) && app.Meta.Clearing.IsChosen(ClearStyle.Bubbles) && app.Meta.Economy.Petals == petals - app.Meta.Clearing.PriceOf(ClearStyle.Bubbles), "Buy buys Bubbles and chooses it");
                Run(app, p, 0.1f);
                Expect(Shows(p, PlaytestText.T("clearing.choose")) && Shows(p, PlaytestText.T("clearing.chosen")), "Munchers now Choose, Bubbles Chosen");

                // The frame: Pushers' confirmation over the tab, its live preview in the well.
                Box animationArea = ShopCatalogDesign.Viewport(r, false);
                int pushersIndex = ClearStyles.Free.Count + ClearStyles.Bought.ToList().IndexOf(ClearStyle.Pushers);
                Box pushersCard = ShopCatalogDesign.ClearingCard(animationArea, pushersIndex);
                app.ShopScrollOffset = Math.Max(0, pushersCard.Bottom - animationArea.Bottom + animationArea.Width * .025f);
                Run(app, p, .1f);
                Tap(p, ShopCatalogDesign.ClearingParts(pushersCard.Offset(0, -app.ShopScrollOffset), animationArea.Width).Action);
                Expect(app.IsOpen(Overlay.Purchase), "Pushers' Buy asks");
                Run(app, p, 2.5f);
                Expect(p.Slots.Contains("ui.card.purchase") && p.Slots.Contains("fx.clear.pushers"), "the card with the live preview");
            });

            yield return new Fixture(55, "purchase-booster-pack", "The purchase confirmation after the owner's mockup of 2026-12-18: a pack of Returns, ×N over its picture", (p, data) =>
            {
                DesignApp app = Progressed(App(data), content, 87);
                CloseAll(app);
                app.Meta.Economy.Grant(20000, null);
                while (app.Meta.Save.Boosters.TryUse(BoosterKind.Return))
                {
                }

                app.LoadLevel(88);
                LevelScreen level = app.Level!;
                level.SkipGuide();
                level.CloseDemo();
                level.BuyBooster(BoosterKind.Return);
                Run(app, p, 0.6f);
                int count = Client.Services.Economy.EconomyService.PurchaseQuantity(BoosterKind.Return);
                Expect(app.IsOpen(Overlay.Purchase) && app.Purchase.Offer!.Count == count && count > 1, "a pack of the booster");
                Expect(Shows(p, EndCards.BoosterName(BoosterKind.Return)) && Shows(p, PlaytestText.F("purchase.count", count)), "its own name, and ×N over the picture");
                Expect(p.Slots.Contains("ui.card.purchase.sign") && p.Slots.Contains("ui.card.purchase.glow") && !Shows(p, PlaytestText.T("common.cancel")), "the owner's sign, the glow, and the close instead of Cancel");
            });
        }

        private sealed class PurchaseFixtureOperation : IPurchaseOperation
        {
            public string SessionKey => "preview:1";
            public bool IsOnline { get; set; } = true;
            public Action<PurchaseReply>? Pending;
            public int Buys;
            public string Next = "quoted";
            public int Price = 650;
            public void Refresh(Action<PurchaseReply> done)
            {
                if (Next == "loading") { Pending = done; return; }
                done(new PurchaseReply("quoted", new PurchaseQuote("v1", Price, 10000)));
            }
            public void Buy(PurchaseQuote quote, Action<PurchaseReply> done)
            {
                Buys++;
                if (Next == "reprice") { Price = 800; done(new PurchaseReply("price-changed", new PurchaseQuote("v2", Price, 10000))); }
                else done(new PurchaseReply(Next == "quoted" ? "purchased" : Next));
            }
            public void Check(Action<PurchaseReply> done) => Refresh(done);
        }
        public static IEnumerable<Fixture> PurchaseStates(ContentSet content)
        {
            foreach (var example in new[] { (250, "offline"), (251, "loading"), (252, "pending"), (253, "reprice"), (254, "failed") })
            {
                var frame = example;
                yield return new Fixture(frame.Item1, "purchase-" + frame.Item2, "In-game purchase: " + frame.Item2, (p, data) =>
                {
                    var app = Progressed(new DesignApp(data, content, new Silence(), false), content, 44); CloseAll(app); app.OpenStore();
                    var operation = new PurchaseFixtureOperation { Next = frame.Item2, IsOnline = frame.Item2 != "offline" };
                    var offer = PurchaseOffer.ForItem("Moonlight nightcap", 650, "hat.twig_nightcap");
                    app.ShowPurchase(offer, (q, well) => Kit.BoosterIcon(q, "shuffle", well.Inset(well.Width*.1f)), operation);
                    if (frame.Item2 == "pending" || frame.Item2 == "reprice" || frame.Item2 == "failed") app.BuyConfirmed();
                    Run(app, p, .6f);
                    Expect(app.IsOpen(Overlay.Purchase), "An unconfirmed purchase stays visible");
                    if (frame.Item2 == "offline" || frame.Item2 == "loading") Expect(operation.Buys == 0 && !app.Purchase.CanBuy, "Unavailable purchase cannot dispatch");
                    if (frame.Item2 == "pending") Expect(!app.Purchase.CanBuy && app.Purchase.CanCheck, "Unknown result exposes check, not buy");
                    if (frame.Item2 == "reprice") Expect(app.Purchase.Offer!.Petals == 800 && operation.Buys == 1, "New price is shown without a second dispatch");
                    Box close = MetaCards.PurchaseLayout(p, app).Close;
                    var top = p.Hits.LastOrDefault(h => h.Box.Contains(close.CenterX, close.CenterY));
                    Expect(top.Box.Width > 0f && top.Box.Width < p.Width / 2f, "Every purchase state can be dismissed: its close takes the tap");
                    Expect(!Shows(p, PlaytestText.F("purchase.balance", NumberText.Group(app.Meta.Economy.Petals))), "no balance on the card (the owner, 2026-12-18)");
                });
            }
            yield return new Fixture(255, "purchase-local-safety", "Local purchase: refusal, offline and changed price", (p, data) =>
            {
                var app = Progressed(new DesignApp(data, content, new Silence(), false), content, 44); CloseAll(app); app.OpenStore();
                app.Meta.Economy.Grant(10000, null);
                int price = 650, calls = 0; long balance = app.Meta.Economy.Petals;
                PurchaseOffer Current() => PurchaseOffer.ForItem("Nightcap", price, "hat.twig_nightcap");
                app.PurchaseNetworkAvailable = () => false;
                app.ConfirmPurchase(Current(), null, () => { calls++; return true; }); app.BuyConfirmed();
                Expect(calls == 0 && app.Meta.Economy.Petals == balance, "Airplane mode never invokes local spending"); app.Back();
                app.PurchaseNetworkAvailable = () => true;
                app.ConfirmPurchase(Current(), null, () => { calls++; return false; }, currentOffer: Current);
                price = 800; app.BuyConfirmed();
                Expect(calls == 0 && app.Purchase.Stage == PurchaseStage.Reprice && app.Purchase.Offer!.Petals == 800, "Live local price changes require a new tap");
                app.BuyConfirmed(); Expect(calls == 1 && app.Purchase.Stage == PurchaseStage.Failed, "Refused local callback is not a successful purchase");
                app.BuyConfirmed(); Expect(calls == 1, "Checking a refused result cannot invoke spending again");
                Run(app, p, .6f);
            });
        }

        /// <summary>The loading screens (the owner's word of 2026-12-23): the splash fading out on the first screen, and the way to the next level.</summary>
        public static IEnumerable<Fixture> Loading(ContentSet content)
        {
            DesignApp App(string data, bool splash = false) => new DesignApp(data, content, new Silence(), splash);
            yield return new Fixture(44, "splash-opening", "Extra: the splash fading out on Level 1", (p, data) =>
            {
                DesignApp done = App(Directory.CreateDirectory(Path.Combine(data, "done")).FullName, splash: true);
                Run(done, p, HeroLoading.SplashSeconds + HeroLoading.OpenSeconds + 0.2f);
                Expect(!done.SplashOpening && done.Screen == Design.Screen.Level, "the splash is gone once it has faded");

                // The frame: half way.
                DesignApp app = App(data, splash: true);
                Run(app, p, HeroLoading.SplashSeconds + 0.2f);
                Expect(app.SplashOpening && app.Screen == Design.Screen.Level && app.Level!.Level == 1, "the first launch opens on Level 1 under the fading splash");
            });

            DesignApp Won(string data, SkiaPainter p)
            {
                DesignApp app = App(data);
                app.Meta.SkipTo(11);
                app.LoadLevel(12);
                CloseDemo(app);
                Run(app, p, 0.1f);
                SolveResult win = new Solver.Solver().Solve(Session(content, 12), SolveOptions.Default);
                Play(app, p, win.Trace, win.Trace.Count);
                Settle(app, p);
                Run(app, p, 1.1f);
                Expect(app.Level!.Won && app.Meta.CurrentLevel == 13, "Level 12 won");
                app.Level.Next();
                Expect(app.Transitioning, "Next starts a loading");
                return app;
            }

            yield return new Fixture(45, "next-closing", "Extra: the win's Next, the loading fading in", (p, data) =>
            {
                DesignApp app = Won(data, p);
                Run(app, p, 0.1f);
                Expect(app.Level!.Level == 12, "the win stays under the loading fading in");
            });

            // The loading and its fading out need no win under them: Next's transition from Level 12's board.
            DesignApp Next(string data, SkiaPainter p)
            {
                DesignApp app = App(data);
                app.Meta.SkipTo(12);
                app.LoadLevel(12);
                CloseDemo(app);
                Run(app, p, 0.1f);
                Expect(app.Meta.CurrentLevel == 13, "Level 13 is next");
                app.NextLevel();
                return app;
            }

            yield return new Fixture(46, "next-closed", "Extra: the loading between two levels", (p, data) =>
            {
                DesignApp app = Next(data, p);
                Run(app, p, 1.05f);
                Expect(app.Level!.Level == 13, "the next level starts under the closed cover");
                Expect(Shows(p, PlaytestText.T("loading.word")) && p.Slots.Contains("ui.loading"), "the loading shows");
            });

            yield return new Fixture(47, "next-opening", "Extra: the loading fading out on Level 13", (p, data) =>
            {
                DesignApp done = Next(Directory.CreateDirectory(Path.Combine(data, "done")).FullName, p);
                Run(done, p, HeroLoading.TransitionSeconds + 0.1f);
                Expect(!done.Transitioning && done.Screen == Design.Screen.Level && done.Level!.Level == 13, "the loading is gone at its end");

                // The frame: half way.
                DesignApp app = Next(data, p);
                Run(app, p, HeroLoading.OpenAt + 0.18f);
                Expect(app.Transitioning && app.Level!.Level == 13, "the loading fades out on Level 13");
            });
        }

        /// <summary>The preview's text entry: answers every question with the same text at once.</summary>
        private sealed class FixedPrompt : ITextPrompt
        {
            private readonly string _answer;

            public FixedPrompt(string answer) => _answer = answer;

            public void Ask(string title, string text, int maxLength, Action<string> done) => done(_answer);
        }

        /// <summary>
        /// The guided spotlights of the onboarding (spec 005 FR-035): Level 1's entry and forced first tap, the blocked entry
        /// (Level 2), a booster's free use and its "kept" step (Level 3), Return's slots (Level 6) and Bloom Burst's tiles
        /// (Level 9).
        /// </summary>
        /// <summary>
        /// The Scene Album (spec 007-scene-album; frames 271–275): on the published round levels (the real picture → level
        /// binding), a player on Level 69 (as the owner's mockup: the Air Mail Garden at 1 / 4, the airship "Unlocks after
        /// Level 76", "Next level: 69"), the forest scene complete with its reward, the reward claimed, and a player on
        /// Level 21 before the album's L27.
        /// </summary>
        public static IEnumerable<Fixture> Album(string root)
        {
            global::Bloomlings.Content.Rounds.RoundContentSet? rounds = null;
            DesignApp AlbumApp(string data, int highest)
            {
                string folder = Path.Combine(root, "content", "game", "rounds", "published");
                rounds ??= global::Bloomlings.Content.Rounds.RoundContentSet.Read(path =>
                {
                    string file = Path.Combine(folder, path);
                    return File.Exists(file) ? File.ReadAllBytes(file) : null;
                });
                var empty = new ContentSet(0, 0, Array.Empty<LevelDefinition>(), Array.Empty<BasePicture>());
                var app = new DesignApp(data, empty, new Silence(), false, rounds: rounds);
                app.Meta.SkipTo(highest);
                app.Meta.Economy.Grant(1240 - app.Meta.Economy.Petals, null);
                app.GoHome();
                CloseAll(app);
                return app;
            }

            AlbumRegions Page(SkiaPainter p) => AlbumNotebook.Page(p.Width, p.Height, p.Insets, 853, 1844).Page;

            // Level 69: the forest scene (L1, L4, L7, L17) complete with its reward waiting, the Air Mail Garden at 1 / 4.
            DesignApp OnAirMail(SkiaPainter p, string data)
            {
                DesignApp app = AlbumApp(data, 68);
                Run(app, p, 0.1f);
                Expect(app.PlaceOpen(NavPlace.Album) && HomeScreen.Look(app).AlbumNews, "at Level 69 the Album is open and wears the \"!\"");
                Expect(p.Slots.Contains("ui.badge.alert"), "the bottom menu's Album shows the \"!\"");
                Tap(p, NavTouch(p, app, NavPlace.Album));
                Expect(app.Screen == Design.Screen.Album && app.AlbumIndex == 0, "the album opens on the forest scene, its reward waiting and its reveals new");
                Run(app, p, 0.1f);
                Expect(Shows(p, "Forest Glade") && Shows(p, "4 / 4") && Shows(p, "1 / 2"), "the forest scene is complete: the early wins count at once");
                AlbumRegions r = Page(p);
                Drag(p, r.Scene.CenterX + (r.W * .3f), r.Scene.CenterY, r.Scene.CenterX - (r.W * .3f), r.Scene.CenterY);
                Expect(app.AlbumIndex == 1 && app.AlbumSheet == null, "a swipe to the left turns to the next scene and opens no sheet");
                Run(app, p, 0.1f);
                Tap(p, r.Previous);
                Expect(app.AlbumIndex == 0, "the ‹ turns back");
                Run(app, p, 0.1f);
                Tap(p, r.Previous);
                Expect(app.AlbumIndex == 0, "no cycling at the first scene");
                Run(app, p, 0.5f);
                Tap(p, r.Next);
                Expect(app.AlbumIndex == 1, "the › turns to the Air Mail Garden");
                Run(app, p, 0.5f);
                Tap(p, r.Next);
                Expect(app.AlbumIndex == 1, "no cycling at the last scene");
                Run(app, p, 1.4f);
                Expect(Shows(p, "Air Mail Garden") && Shows(p, "1 / 4") && Shows(p, "2 / 2"), "the Air Mail Garden at 1 / 4 (the windmill, L54)");
                return app;
            }

            yield return new Fixture(271, "album-partial", "Scene Album: a scene at 1 / 4, its locked objects grey, the progress bar and the dimmed chest (spec 007)", (p, data) =>
            {
                DesignApp app = OnAirMail(p, data);
                p.Slots.Clear();
                Run(app, p, 0.1f);
                Expect(p.Slots.Contains("ui.album.medallion") && p.Slots.Contains("ui.album.notebook") && p.Slots.Contains("ui.album.scene") && p.Slots.Contains("ui.album.arrow"), "the notebook, the scene, the arrows and the medallions are drawn");
                Expect(!p.Slots.Contains("ui.album.dot") && !p.Slots.Contains("ui.album.counter"), "everything seen: no red dot and no count");
                Expect(p.Slots.Contains("ui.album.progress") && p.Slots.Contains("ui.album.chest") && !p.Slots.Contains("ui.album.reward"), "the progress bar and the chest replace the reward strip");
                Expect(!p.MissingSprites.Any(s => s.StartsWith(PainterBase.AlbumPrefix, StringComparison.Ordinal)), "every scene picture and the chest are embedded");
                AlbumRegions r = Page(p);
                Tap(p, r.Chest);
                Expect(app.AlbumTipOpen, "a tap on the dimmed chest opens its tooltip");
                Run(app, p, 0.3f);
                Expect(p.Slots.Contains("ui.album.chest.tip") && Shows(p, "200") && !Shows(p, "Open every object to get it") && !Shows(p, "Claim"), "the filling chest's tooltip shows the prizes and their amounts only, no Claim");
                Tap(p, r.Chest);
                Expect(!app.AlbumTipOpen, "a second tap on the chest closes the tooltip");
                Run(app, p, 0.1f);
                Tap(p, r.Chest);
                Run(app, p, 0.2f);
                p.Dispatch(r.Scene.CenterX, r.Ribbon.CenterY);
                Expect(!app.AlbumTipOpen && app.AlbumSheet == null, "a tap outside closes the tooltip and opens nothing");
                Run(app, p, 0.1f);
                Tap(p, r.Chest);
                Run(app, p, 0.2f);
                Drag(p, r.Scene.CenterX - (r.W * .3f), r.Scene.CenterY, r.Scene.CenterX + (r.W * .3f), r.Scene.CenterY);
                Expect(app.AlbumIndex == 0 && !app.AlbumTipOpen, "the tooltip does not block the swipe: the card turns and the tooltip closes");
                Run(app, p, 0.5f);
                Tap(p, r.Next);
                Run(app, p, 1.0f);
                Expect(Shows(p, "1 / 4") && Shows(p, "2 / 2"), "back on the Air Mail Garden at 1 / 4");
            });

            yield return new Fixture(272, "album-object-sheet", "Scene Album: a locked object's sheet (spec 007)", (p, data) =>
            {
                DesignApp app = OnAirMail(p, data);
                AlbumRegions r = Page(p);
                var scene = app.Meta.Album.Shown[1];
                var airship = scene.Find("airship")!;
                Box airshipBox = AlbumLook.LayerBox(r.Scene, scene.CanvasWidth, airship.X, airship.Y, airship.Width, airship.Height);
                // A tap on the scene's transparent area (the sky over the windmill, beside the airship) chooses nothing.
                p.Dispatch(r.Scene.Left + (r.Scene.Width * .08f), r.Scene.Top + (r.Scene.Height * .04f));
                Expect(app.AlbumSheet == null, "a tap where no object is opaque opens no sheet");
                Tap(p, airshipBox);
                Expect(app.AlbumSheet == "airship", "a tap on the airship opens its sheet");
                Run(app, p, 0.6f);
                Expect(Shows(p, "Airship") && Shows(p, "Unlocks after Level 76") && Shows(p, "Next level: 69") && Shows(p, "Continue playing"), "the sheet says where the airship opens and the next level");
                Expect(p.Slots.Contains("ui.album.outline") && p.Slots.Contains("ui.album.sheet"), "the golden outline and the sheet are drawn");
                AlbumSheetRegions s = AlbumLook.Sheet(p.Width, p.Height, p.Insets);
                Tap(p, s.Close);
                Expect(app.AlbumSheet == null && app.AlbumIndex == 1, "the × closes the sheet and keeps the scene");
                Run(app, p, 0.1f);
                Tap(p, r.MedallionTouch(0, 4));
                Expect(app.AlbumSheet == "mill", "the windmill's medallion opens its sheet");
                Run(app, p, 0.6f);
                Expect(Shows(p, "Windmill") && Shows(p, "Level 54 completed"), "an open object's sheet says its level is completed");
                p.Dispatch(p.Width / 2f, r.Header.Banner.CenterY);
                Expect(app.AlbumSheet == null, "a tap outside closes the sheet");
                Run(app, p, 0.1f);
                Tap(p, r.MedallionTouch(1, 4));
                Run(app, p, 0.6f);
                Drag(p, s.Panel.CenterX, s.Top + (r.W * .2f), s.Panel.CenterX, s.Top + (r.W * .6f));
                Expect(app.AlbumSheet == null && app.AlbumIndex == 1, "a swipe down closes the sheet");
                Run(app, p, 0.1f);
                Tap(p, r.MedallionTouch(1, 4));
                Run(app, p, 0.6f);
                Tap(p, s.Button);
                Expect(app.Screen == Design.Screen.RoundLevel && app.RoundLevelNumber == 69, "Continue playing starts the next level (69), not the airship's 76");
                app.GoHome();
                app.Navigate(NavPlace.Album);
                Expect(app.AlbumIndex == 0, "the album reopens on the forest scene, whose reward still waits (first priority)");
                Run(app, p, 0.2f);
                Tap(p, r.Next);
                Run(app, p, 0.8f);
                Tap(p, airshipBox);
                Run(app, p, 1.2f);
                Expect(app.AlbumSheet == "airship", "the airship's sheet for the frame");
            });

            yield return new Fixture(273, "album-complete-claim", "Scene Album: a complete scene, its chest glowing (spec 007)", (p, data) =>
            {
                DesignApp app = AlbumApp(data, 68);
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Album));
                Run(app, p, 2.2f);
                Expect(Shows(p, "4 / 4") && Shows(p, "1 / 2") && !Shows(p, "Scene complete") && !Shows(p, "Claim") && !Shows(p, "+50"), "a complete scene: the full bar, no caption, the old reward strip gone");
                Expect(p.Slots.Contains("ui.album.dot") && p.Slots.Contains("ui.album.counter") && Shows(p, "1"), "the Air Mail Garden's new windmill: a red dot on the › and the count 1 on All Scenes");
                Expect(p.Slots.Contains("ui.album.chest") && p.Slots.Contains("ui.album.progress") && !p.Slots.Contains("ui.album.reward"), "the chest at the full bar's end");
                Expect(app.AlbumMoving, "the ready chest breathes and hops (the host keeps drawing frames)");
            });

            yield return new Fixture(274, "album-claimed", "Scene Album: the chest claimed (spec 007)", (p, data) =>
            {
                DesignApp app = AlbumApp(data, 68);
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Album));
                Run(app, p, 2.2f);
                long before = app.Meta.Economy.Petals;
                int returns = app.Meta.Economy.Charges(global::Bloomlings.Client.Services.Save.BoosterKind.Return);
                int slots = app.Meta.Economy.Charges(global::Bloomlings.Client.Services.Save.BoosterKind.ExtraSlot);
                AlbumRegions r = Page(p);
                Tap(p, r.Chest);
                Run(app, p, 0.3f);
                Tap(p, AlbumLook.ChestTip(r, claim: true).Footer);
                Expect(app.Meta.Economy.Petals == before + 200, "the tooltip's Claim pays the chest's 200 Petals at once, with no purchase confirmation");
                Expect(app.Meta.Economy.Charges(global::Bloomlings.Client.Services.Save.BoosterKind.Return) == returns + 1
                    && app.Meta.Economy.Charges(global::Bloomlings.Client.Services.Save.BoosterKind.ExtraSlot) == slots + 1, "and one Return and one Extra Slot charge");
                Expect(app.Overlays.Count == 0, "no confirmation card opens for a gift");
                Expect(app.Meta.Album.Claim(app.Meta.Album.Shown[0]) == null && app.Meta.Economy.Petals == before + 200, "the chest is claimed once");
                Run(app, p, 0.3f);
                Expect(app.AlbumTipOpen && app.Meta.Album.View(app.Meta.Album.Shown[0]).RewardClaimed && !Shows(p, "Claim"), "the tooltip stays, its Claim gone");
                p.Dispatch(r.Scene.CenterX, r.Ribbon.CenterY);
                Expect(!app.AlbumTipOpen, "a tap outside closes it");
                Run(app, p, 0.2f);
                Expect(!app.AlbumMoving || app.AlbumReveals.Ids.Count > 0, "the claimed chest is still");
                app.GoHome();
                app.Navigate(NavPlace.Album);
                Expect(app.AlbumIndex == 1, "with the forest done, the album opens on the Air Mail Garden (its windmill newly opened)");
                Run(app, p, 1.6f);
                app.GoHome();
                Run(app, p, 0.1f);
                Expect(!HomeScreen.Look(app).AlbumNews, "with nothing new the Album wears no \"!\"");
                app.Navigate(NavPlace.Album);
                Expect(app.AlbumIndex == 1, "the album reopens on the last viewed incomplete scene");
                Run(app, p, 0.1f);
                Tap(p, Page(p).Previous);
                Run(app, p, 0.8f);
                Expect(Shows(p, "Forest Glade") && p.Slots.Contains("ui.check.round") && !app.AlbumMoving, "the claimed scene stays to look at, its chest still with the check");
            });

            yield return new Fixture(275, "album-locked", "Scene Album: the locked menu place before L27 (spec 007)", (p, data) =>
            {
                DesignApp app = AlbumApp(data, 20);
                Run(app, p, 0.1f);
                Expect(!app.PlaceOpen(NavPlace.Album) && app.UnlockLevel(NavPlace.Album) == 27, "at Level 21 the Album is locked until 27");
                Expect(p.Slots.Contains("icon.nav.album") && p.Slots.Contains("ui.nav.lock"), "the Album's icon wears the padlock");
                Tap(p, NavTouch(p, app, NavPlace.Album));
                Expect(app.Screen == Design.Screen.Album, "the locked Album opens its page");
                Run(app, p, 0.4f);
                Expect(Shows(p, "Available from level 27"), "the locked page says level 27");
            });

            yield return new Fixture(276, "album-chest-tip", "Scene Album: the chest's tooltip with its contents and Claim (spec 007)", (p, data) =>
            {
                DesignApp app = AlbumApp(data, 68);
                Run(app, p, 0.1f);
                Tap(p, NavTouch(p, app, NavPlace.Album));
                Run(app, p, 2.2f);
                AlbumRegions r = Page(p);
                Tap(p, r.Chest);
                Run(app, p, 0.5f);
                Expect(app.AlbumTipOpen && p.Slots.Contains("ui.album.chest.tip"), "a tap on the ready chest opens its tooltip");
                Expect(Shows(p, "200") && Shows(p, "×1") && !Shows(p, "Scene chest") && !Shows(p, "200 Petals") && Shows(p, "Claim"), "the tooltip shows the prizes as icons with only their amounts (200, ×1, ×1) and Claim, no words");
                AlbumChestTipRegions t = AlbumLook.ChestTip(r, claim: true);
                Expect(t.Bubble.Left >= r.Safe.Left && t.Bubble.Right <= r.Safe.Right && t.Bubble.Bottom <= r.Chest.Top, "the tooltip stays on the screen, above the chest");
            });
        }

        public static IEnumerable<Fixture> Guides(ContentSet content)
        {
            DesignApp App(string data) => new DesignApp(data, content, new Silence(), false);

            yield return new Fixture(33, "guide-entry", "Guide: the Garden Entry (Level 1)", (p, data) =>
            {
                DesignApp app = App(data);
                app.LoadLevel(1);
                Run(app, p, 0.5f);
                Expect(app.Level!.Guide?.Kind == GuideKind.Entry && !app.Level.Guide.Forced, "Level 1 opens on the entry's spotlight");
                Expect(Shows(p, PlaytestText.T("demo.entry")) && Shows(p, PlaytestText.T("demo.tap_continue")), "the bubble says where Bloomlings come in, and to tap");
            });

            yield return new Fixture(34, "guide-first-tap", "Guide: the forced first tap (Level 1)", (p, data) =>
            {
                DesignApp app = App(data);
                app.LoadLevel(1);
                Run(app, p, 0.3f);
                LevelScreen level = app.Level!;
                Tap(p, new Box(p.Width * 0.5f, p.Height * 0.1f, p.Width * 0.5f + 1f, p.Height * 0.1f + 1f));
                Expect(level.Guide?.Kind == GuideKind.FirstTap && app.Meta.HasSeenDemo(GuideTour.EntryId), "a tap anywhere goes on to the first tap; the entry is seen");
                Run(app, p, 0.3f);
                string other = level.PodBoxes.Keys.First(id => id != level.GuidePod);
                Tap(p, level.PodBoxes[other]);
                Expect(level.Session.CommandLog.Count == 0, "another pod takes no tap");
                Run(app, p, 0.5f);
            });

            yield return new Fixture(35, "guide-blocked", "Guide: the blocked entry (Level 2)", (p, data) =>
            {
                DesignApp app = App(data);
                app.Meta.SkipTo(1);
                app.Meta.MarkDemoSeen(GuideTour.EntryId);
                app.Meta.MarkDemoSeen(GuideTour.FirstTapId);
                app.LoadLevel(2);
                Run(app, p, 0.5f);
                Expect(app.Level!.Guide?.Kind == GuideKind.Blocked, "Level 2 starts with a pod whose tiles are out of reach: the blocked spotlight");
                Expect(Shows(p, PlaytestText.T("demo.entry_blocked.1")), "the bubble says the tiles are in the way");
            });

            yield return new Fixture(36, "guide-kept", "Guide: the free use done, the charge kept (Level 3)", (p, data) =>
            {
                DesignApp app = App(data);
                app.Meta.SkipTo(2);
                app.LoadLevel(3);
                Run(app, p, 0.3f);
                LevelScreen level = app.Level!;
                int charges = app.Meta.Economy.Charges(BoosterKind.ExtraSlot);
                Tap(p, level.BoosterBoxes[BoosterKind.ExtraSlot]);
                Expect(level.Session.BoostersUsed == 1 && level.DemoBoosterUses == 1, "the lit booster's tap uses it");
                Expect(app.Meta.Economy.Charges(BoosterKind.ExtraSlot) == charges && charges == 1, "the demo's use is free: the unlock's charge stays");
                Expect(level.Guide?.Kind == GuideKind.BoosterKept && app.Meta.HasSeenDemo("booster.extra_slot"), "then the kept step; the demo is seen at the use");
                Run(app, p, 0.6f);
                Expect(p.Texts.Any(t => PlaytestText.T("demo.booster_kept").StartsWith(t.Text, StringComparison.Ordinal) && t.Text.Length > 8), "the bubble says the free one is still there");
            });

            yield return new Fixture(37, "guide-return", "Guide: Return's slot (Level 6, after the first tap)", (p, data) =>
            {
                DesignApp app = App(data);
                app.Meta.SkipTo(5);
                foreach (string id in new[] { "booster.extra_slot", "booster.shuffle", GuideTour.BlockedId })
                {
                    app.Meta.MarkDemoSeen(id);
                }

                app.LoadLevel(6);
                CloseCards(app);
                Run(app, p, 0.2f);
                LevelScreen level = app.Level!;
                Expect(level.Guide == null, "Return's demo waits: no pod waits yet");
                level.Tap(level.Session.View.Stack(0)[0]);
                Run(app, p, 6f);
                Expect(level.Guide?.Kind == GuideKind.Booster && level.Guide.Booster == BoosterKind.Return, "once a pod waits, Return's forced demo starts");
                Tap(p, level.BoosterBoxes[BoosterKind.Return]);
                Expect(level.Guide?.Kind == GuideKind.BoosterTarget && level.Targeting == Recovery.Return, "its tap lights the slot to send back");
                Run(app, p, 0.6f);
            });

            yield return new Fixture(38, "guide-bloom-burst", "Guide: Bloom Burst's tiles (Level 9)", (p, data) =>
            {
                DesignApp app = App(data);
                app.Meta.SkipTo(8);
                foreach (string id in new[] { "booster.extra_slot", "booster.shuffle", "booster.return", GuideTour.BlockedId })
                {
                    app.Meta.MarkDemoSeen(id);
                }

                app.LoadLevel(9);
                CloseCards(app);
                Run(app, p, 0.3f);
                LevelScreen level = app.Level!;
                Expect(level.Guide?.Booster == BoosterKind.BloomBurst, "Level 9 opens on Bloom Burst's forced demo");
                Tap(p, level.BoosterBoxes[BoosterKind.BloomBurst]);
                Expect(level.Guide?.Kind == GuideKind.BoosterTarget && level.Targeting == Recovery.BloomBurst, "its tap lights the board's tiles");
                Run(app, p, 0.6f);
            });
        }

        /// <summary>Closes the mechanic and variant cards of a level, keeping its guided spotlight.</summary>
        private static void CloseCards(DesignApp app)
        {
            while (app.Level?.Demo != null)
            {
                app.Level.CloseDemo();
            }
        }

        /// <summary>Draws frames for <paramref name="seconds"/>: animations advance as on a device; the last frame stays.</summary>
        /// <summary>Scripted service states only in this PNG renderer, never a simulated SDK in the game.</summary>
        public static IEnumerable<Fixture> Accounts(ContentSet content)
        {
            foreach (var example in new[] {
                (240, "account-settings", AccountSaveState.Device),
                (241, "account-device", AccountSaveState.Device),
                (242, "account-pending", AccountSaveState.Pending),
                (243, "account-conflict", AccountSaveState.Conflict),
                (244, "account-restore", AccountSaveState.Conflict),
                (245, "account-cloud", AccountSaveState.Cloud),
                (246, "account-unavailable", AccountSaveState.Unavailable),
                (247, "account-retry", AccountSaveState.Conflict) })
            {
                var frame = example;
                yield return new Fixture(frame.Item1, frame.Item2, "Account & progress: " + frame.Item3, (p, data) =>
                {
                    bool configured = frame.Item3 != AccountSaveState.Device && frame.Item3 != AccountSaveState.Unavailable;
                    var state = new AccountPanelSnapshot("preview:A:1", "one", "Rosie", 45, 1240,
                        configured ? "account.linked_google" : "account.panel.guest", frame.Item3,
                        CanSync: configured, CanReviewCloud: frame.Item3 == AccountSaveState.Conflict);
                    IAccountPanelGateway gateway = new DelegateAccountPanelGateway(() => state,
                        (action, __, done) => done(action == AccountPanelAction.ReviewCloud ? new AccountPanelReply("account.panel.restore_detail", new AccountCloudPreview("preview-token", "Rosie", 51, 700)) : new AccountPanelReply("account.panel.retry")));
                    var app = new DesignApp(data, content, new Silence(), false, frame.Item1 == 240 || frame.Item1 == 241 ? null : gateway);
                    app.Meta.SkipTo(44); app.Meta.Save.Profile.Name = "Rosie"; app.GoHome();
                    app.OpenOverlay(Overlay.Settings);
                    if (frame.Item1 == 240)
                    {
                        Run(app, p, .6f);
                        var card = ScreenLayout.Card(p.Width, p.Height, p.Insets, MenuCards.SettingsUnits(app));
                        // The new account row is a reachable native button, including on the short phone.
                        float top = card.Body.Top + p.U(12 + PopupDesign.SettingsRowsHeight + 20 + DesignTokens.Size.TouchMin + 12 + DesignTokens.Size.TouchMin + 24);
                        Tap(p, ScreenLayout.CardButton(card.Body, top, false, p.Scale));
                        Expect(app.IsOpen(Overlay.Account), "Settings opens the real account card");
                        app.Back();
                    }
                    else
                    {
                        app.OpenOverlay(Overlay.Account);
                        if (frame.Item1 == 244) app.Account.Run(AccountPanelAction.ReviewCloud);
                        if (frame.Item1 == 247) app.Account.Run(AccountPanelAction.Sync);
                    }
                    Run(app, p, .6f);
                    Expect(Shows(p, PlaytestText.T(frame.Item1 == 240 ? "account.panel.title" : frame.Item1 == 244 ? "account.panel.restore_title" : "account.panel.title")), "Account title is localized");
                });
            }
        }

        private sealed class PendingPurchaseTransport : IEconomyTransport
        {
            private readonly JObject _catalog, _state;
            private long _next = 1;
            public bool IsAvailable => true;
            public string? PlayerId => "alice";
            public long SessionVersion => 1;
            public PendingPurchaseTransport(JObject fixture)
            {
                _catalog=(JObject)fixture["catalog"]!.DeepClone();_state=(JObject)fixture["initialState"]!.DeepClone();
                _state["highestCompletedLevel"]=44;_state["milestones"]=new JArray(25);
            }
            public IEnumerator Read(string owner,long session,string installation,Action<EconomyReply> done)
            {
                done(new EconomyReply(new JObject { ["ok"]=true,["code"]="loaded",["consumed"]=false,["retryable"]=false,
                    ["state"]=_state.DeepClone(),["catalogVersion"]=_catalog["version"]!.DeepClone(),["catalog"]=_catalog.DeepClone(),
                    ["nextSequence"]=_next,["serverUtcDate"]="2026-10-23" }));yield break;
            }
            public IEnumerator Execute(string owner,long session,string operation,Action<EconomyReply> done)
            {
                JObject op=JObject.Parse(operation);
                if ((string?)op["kind"]!="cancel_purchase") { done(EconomyReply.Unavailable);yield break; }
                _next=2;_state["revision"]=1;
                done(new EconomyReply(new JObject { ["ok"]=true,["code"]="purchase-cancelled",["consumed"]=true,["retryable"]=false,
                    ["state"]=_state.DeepClone(),["nextSequence"]=_next,["catalogVersion"]=_catalog["version"]!.DeepClone() }));
            }
        }
        private static void CompleteRoutine(IEnumerator routine)
        {
            try { while(routine.MoveNext())if(routine.Current is IEnumerator child)CompleteRoutine(child); }
            finally { (routine as IDisposable)?.Dispose(); }
        }
        public static IEnumerable<Fixture> ServerEconomyStates(ContentSet content,string root)
        {
            foreach(int number in new[]{261,262,263})
                yield return new Fixture(number,number==261?"account-pending-purchase":number==262?"purchase-cancel-request":"purchase-cancelled","Server account pending purchase",(p,data)=>
                {
                    var saves=new SaveService(Path.Combine(data,SaveService.FolderName),new SystemClock());var save=saves.Load();
                    save.CloudOwnerId="alice";save.Progression.HighestCompletedLevel=44;save.Profile.Name="Rosie";saves.Save();
                    JObject fixture=JObject.Parse(File.ReadAllText(Path.Combine(root,"backend/tests/fixtures/economy-client.json")));
                    var transport=new PendingPurchaseTransport(fixture);
                    using var journal=new EconomyJournal(Path.Combine(data,"server-economy"),"alice",new EconomyCatalog((JObject)fixture["catalog"]!));
                    using var client=new OnlineEconomyClient(journal,transport);CompleteRoutine(client.Refresh());
                    using var app=new DesignApp(data,content,new Silence(),false,serverEconomy:client,activateServerEconomy:true);
                    Run(app,p,.6f);CompleteRoutine(client.Purchase(client.Catalog.QuoteItem("hat.twig_nightcap")!));
                    Expect(client.PendingPurchase!=null,"unavailable purchase is durable");
                    app.OpenOverlay(Overlay.Account);Run(app,p,.6f);
                    Expect(Shows(p,PlaytestText.T("account.panel.pending_purchase")),"account exposes pending purchase");
                    if(number>=262)
                    {
                        // Use the actual action after its presence was checked; the purchase card itself is native.
                        Tap(p,p.Texts.First(t=>t.Text==PlaytestText.T("account.panel.pending_purchase")).Box);Run(app,p,.6f);
                        Expect(Shows(p,PlaytestText.T("purchase.cancel_pending")),"safe cancellation action is visible");
                        Expect(app.Purchase.Stage==PurchaseStage.Pending,"opening does not silently replay the purchase");
                        if(number==263)
                        {
                            Tap(p,p.Texts.First(t=>t.Text==PlaytestText.T("purchase.cancel_pending")).Box);Run(app,p,.6f);
                            Expect(!app.IsOpen(Overlay.Purchase) && client.PendingCount==0,"native cancel button obtains the terminal cancellation ACK");
                            Expect(!client.Owns("hat.twig_nightcap") && client.Confirmed!.Petals==10000,"cancelling does not buy or spend");
                        }
                    }
                    int petals=app.Meta.Economy.Petals;app.Meta.Economy.AdjustPetalsForTesting(10000);app.ResetProfile();
                    Expect(app.Meta.Economy.Petals==petals && app.Meta.Economy.IsAuthoritative,"tester controls cannot switch to local money");
                });
        }

        public static IEnumerable<Fixture> Competition(ContentSet content)
        {
            yield return new Fixture(260,"leaderboard-rules","Leaderboard: the Bloom League card behind the info button",(p,data)=>
            {
                var app = new DesignApp(data,content,new Silence(),false); app.Meta.SkipTo(44); app.GoHome(); app.OpenLeaderboard();
                Run(app,p,.6f);
                Tap(p,LeaderboardScreen.InfoButton(p));
                Expect(app.IsOpen(Overlay.CompetitionRules),"the info button opens the Bloom League card");
                Run(app,p,.6f);
                p.Slots.Clear();Run(app,p,.1f);
                Expect(Shows(p,PlaytestText.T("leaderboard.league")),"the card's title, the Bloom League");
                Expect(Shows(p,PlaytestText.F("leaderboard.tier",1,10))&&Shows(p,PlaytestText.F("leaderboard.tier",501,1000))&&Shows(p,"1000+"),"each badge with the places it holds");
                foreach(LeagueBadge badge in Enum.GetValues(typeof(LeagueBadge)))Expect(p.Slots.Contains(LeaderboardLeagueLook.BadgeSlot(badge)),"the "+badge+" badge on the card");
                Expect(!CompetitionRules.EnabledByDefault,"draft does not enable competitive submissions");
            });
        }

        private static void Run(DesignApp app, SkiaPainter p, float seconds)
        {
            int frames = Math.Max(1, (int)(seconds / Frame));
            for (int i = 0; i < frames; i++)
            {
                p.Now += Frame;
                p.BeginFrame();
                app.Draw(p, Frame);
            }
        }

        /// <summary>
        /// Draws frames until <paramref name="promoSeconds"/> after Home was last shown (<see cref="DesignApp.PromoSeconds"/>),
        /// 0.1 s apart (the app's longest step: Home's scenes and heroes follow the clock, so a long wait needs fewer frames).
        /// </summary>
        private static void RunTo(DesignApp app, SkiaPainter p, float promoSeconds)
        {
            const float step = 0.1f;
            do
            {
                p.Now += step;
                p.BeginFrame();
                app.Draw(p, step);
            }
            while (app.PromoSeconds < promoSeconds);
        }

        /// <summary>Plays the animation until it has shown the rules state (at most a minute of game time).</summary>
        private static void Settle(DesignApp app, SkiaPainter p)
        {
            for (int i = 0; i < 1800 && app.Level != null && !app.Level.Animator.Settled; i++)
            {
                p.Now += Frame;
                p.BeginFrame();
                app.Draw(p, Frame);
            }
        }

        /// <summary>The bottom menu as the app's screen draws it (its five places, the screen's place active).</summary>
        private static BottomNavRegions Nav(SkiaPainter p, DesignApp app) => HomeScreen.Nav(p, app.ActivePlace);

        /// <summary>Whether the last drawn frame shows <paramref name="text"/> as one of its texts.</summary>
        private static bool Shows(SkiaPainter p, string text) => p.Texts.Any(t => t.Text == text);

        /// <summary>Home's coins' pill as the screen draws it (the mockup's header: right of the lives' pill since 2026-12-20).</summary>
        private static Box HomeCoins(SkiaPainter p)
        {
            ReferenceHomeRegions r = ScreenLayout.ReferenceHome(p.Width, p.Height, p.Insets, HomeScreen.DevReserve(p));
            return HomeScreen.Mock(p) ? HomeScreen.CoinPillBox(r) : r.Petals;
        }

        /// <summary>The touch box of a place of the bottom menu as the app's screen draws it.</summary>
        private static Box NavTouch(SkiaPainter p, DesignApp app, NavPlace place)
        {
            BottomNavRegions nav = Nav(p, app);
            int index = nav.IndexOf(place);
            Expect(index >= 0, "the bottom menu shows " + place);
            return nav.Touch(index);
        }

        /// <summary>A tap in the middle of <paramref name="box"/> on the last drawn frame, as a finger would.</summary>
        private static void Tap(SkiaPainter p, Box box) => p.Dispatch(box.CenterX, box.CenterY);

        /// <summary>A finger going down at (x0, y0), moving in eight steps to (x1, y1) and lifting there, on the last drawn frame.</summary>
        private static void Drag(SkiaPainter p, float x0, float y0, float x1, float y1)
        {
            p.TouchDown(x0, y0);
            for (int i = 1; i <= 8; i++)
            {
                p.TouchMove(x0 + ((x1 - x0) * i / 8f), y0 + ((y1 - y0) * i / 8f));
            }

            p.TouchUp(x1, y1);
        }

        /// <summary>Fails the frame (the preview reports it) when a scripted interaction did not do what it should.</summary>
        private static void Expect(bool condition, string what)
        {
            if (!condition)
            {
                throw new InvalidOperationException("expected: " + what);
            }
        }

        private static void CloseAll(DesignApp app)
        {
            while (app.Overlays.Count > 0)
            {
                app.CloseOverlay();
            }
        }

        /// <summary>Closes a demo card and ends the guided spotlights, now and for later (their demos count as seen).</summary>
        private static void CloseDemo(DesignApp app)
        {
            if (app.Level?.Demo != null)
            {
                app.Level.CloseDemo();
            }

            foreach (string id in GuideTour.DemoIds)
            {
                app.Meta.MarkDemoSeen(id);
            }

            app.Level?.SkipGuide();
        }

        /// <summary>
        /// An early profile at Level <paramref name="highest"/>+1 with the pictures of the levels it won in its Collection, as
        /// a player has them (the skip collects none), on Home with no card open.
        /// </summary>
        private static DesignApp Early(DesignApp app, ContentSet content, int highest)
        {
            app.Meta.SkipTo(highest);
            for (int level = 1; level <= highest; level++)
            {
                if (content.TryGetLevel(app.Resolve(level), out LevelDefinition? definition) && definition != null)
                {
                    app.Meta.Collection.Add(definition, level);
                }
            }

            app.GoHome();
            CloseAll(app);
            return app;
        }

        /// <summary>A profile at Level <paramref name="highest"/>+1 with some Petals and pictures in its Collection, on Home.</summary>
        private static DesignApp Progressed(DesignApp app, ContentSet content, int highest)
        {
            app.Meta.SkipTo(highest);
            app.Meta.Economy.Grant(1240 - app.Meta.Economy.Petals, null);
            foreach (int level in new[] { 11, 12, 14, 16, 17, 18 })
            {
                if (content.TryGetLevel(app.Resolve(level), out LevelDefinition? definition) && definition != null)
                {
                    app.Meta.Collection.Add(definition, level);
                }
            }

            app.GoHome();
            return app;
        }

        private static LevelSession Session(ContentSet content, int level)
        {
            LevelDefinition definition = content.GetLevel(level);
            return LevelSession.Load(definition, content.GetPicture(definition.Picture), new SessionOptions(content.ContentVersion, content.ShuffleNodeBudget));
        }

        /// <summary>A level in play: a few moves of its solution, caught while Bloomlings walk.</summary>
        private static void Playing(DesignApp app, SkiaPainter p, ContentSet content, int level, int taps)
        {
            app.Meta.SkipTo(level - 1);
            app.Meta.Economy.Grant(2000, null);
            app.LoadLevel(level);
            CloseDemo(app);
            Run(app, p, 0.1f);
            SolveResult win = new Solver.Solver().Solve(Session(content, level), SolveOptions.Default);
            Play(app, p, win.Trace, taps);
            Run(app, p, 0.45f);
        }

        /// <summary>Plays commands as a player would: a tap, then a moment of animation.</summary>
        private static void Play(DesignApp app, SkiaPainter p, IReadOnlyList<Command> commands, int count)
        {
            for (int i = 0; i < count && i < commands.Count; i++)
            {
                LevelScreen level = app.Level!;
                switch (commands[i])
                {
                    case TapPod tap:
                        // As a player must (the owner, 2026-10-05): wait until a slot shows no pod for each pod the tap commits.
                        for (int wait = 0; wait < 600 && level.Animator.FreeOnScreen(level.Session.View) < level.Session.View.ConnectedGroup(tap.PodId).Count; wait++)
                        {
                            Run(app, p, 0.1f);
                        }

                        level.Tap(tap.PodId);
                        break;
                    case UseExtraSlot:
                        level.UseBooster(BoosterKind.ExtraSlot, commands[i], free: true);
                        break;
                    case UseShuffle:
                        level.UseBooster(BoosterKind.Shuffle, commands[i], free: true);
                        break;
                    case UseReturn:
                        level.UseBooster(BoosterKind.Return, commands[i], free: true);
                        break;
                    case UseBloomBurst:
                        level.UseBooster(BoosterKind.BloomBurst, commands[i], free: true);
                        break;
                }

                Run(app, p, i == count - 1 ? Frame : 0.35f);
            }
        }

        // ---- Component sheets (frames 12–14) ----

        private static void Sheet(SkiaPainter p, string title, out Box body)
        {
            p.BeginFrame();
            DesignApp.DrawBackdrop(p, BackdropScene.Gameplay, 1);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            p.FillRound(safe.Inset(p.U(30f)), p.U(56f), C.SurfacePanel.WithAlpha(0.93f));
            p.Text(title, safe.CenterX, safe.Top + p.U(120f), T.TitleCaps, C.TextPrimary);
            body = new Box(safe.Left + p.U(70f), safe.Top + p.U(220f), safe.Right - p.U(70f), safe.Bottom - p.U(70f));
        }

        private static Box[] Grid(Box body, IPainter p, int count, int columns, float cellHeight)
        {
            var cells = new Box[count];
            float w = body.Width / columns;
            for (int i = 0; i < count; i++)
            {
                float x = body.Left + ((i % columns) * w);
                float y = body.Top + ((i / columns) * cellHeight);
                cells[i] = new Box(x, y, x + w, y + cellHeight);
            }

            return cells;
        }

        /// <summary>
        /// A component sheet in the reference look (frames 12–14, spec 005 §4.1, §6.1): the gameplay tray's parchment panel
        /// over the lawn from under the title to the bottom of the screen, and the title in <c>ink.brown</c>. The sheet's
        /// pieces take their sizes from the reference gameplay regions (<see cref="Reference"/>), so they look as in play.
        /// </summary>
        private static void TraySheet(SkiaPainter p, string title, out Box body)
        {
            p.BeginFrame();
            DesignApp.DrawBackdrop(p, BackdropScene.Gameplay, 1);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            float w = safe.Width;
            Kit.WoodSign(p, Box.FromCenter(safe.CenterX, safe.Top + (0.08f * w), 0.56f * w, 0.115f * w), title, T.LevelPill, SignDecor.Ivy);
            var tray = new Box(0f, safe.Top + (0.17f * w), p.Width, p.Height);
            LevelScreen.TrayPanel(p, tray, 0.06f * w, w, Array.Empty<float>());
            body = new Box(safe.Left + (0.04f * w), tray.Top + (0.03f * w), safe.Right - (0.04f * w), safe.Bottom - (0.02f * w));
        }

        /// <summary>The reference gameplay regions of this frame's shape, for the sizes of decks, plates and booster boxes.</summary>
        private static ReferenceGameplayRegions Reference(IPainter p, int stacks = 4, int slots = 5) =>
            ScreenLayout.ReferenceGameplay(p.Width, p.Height, p.Insets, stacks, slots);

        /// <summary>A state's label on a component sheet: <c>ink.brown_soft</c> captions.</summary>
        private static void StateLabel(IPainter p, string label, float cx, float cy, float maxWidth) =>
            p.Text(label, cx, cy, T.Caption, C.InkBrownSoft, maxWidth);

        /// <summary>A separator line across a component sheet, as between the tray's rows.</summary>
        private static void SheetLine(IPainter p, Box body, float y) =>
            LevelScreen.Separator(p, Box.FromCenter(body.CenterX, y, body.Width, Math.Max(2f, body.Width * 0.0055f)));

        /// <summary>
        /// Frame 12: the pods of the tray's grid (spec 005 FR-021, the owner's rule of 2026-10-03) in every state at their
        /// size in play (exposed, pressed, locked, mystery; waiting under the exposed one, also as a hidden mystery and
        /// locked; "+N" more below; an emptied stack), and four columns as the tray shows them, one after another and never
        /// on each other, two exposed pods connected and a group across rows marked by rings.
        /// </summary>
        private static void PodStates(SkiaPainter p)
        {
            TraySheet(p, "Pod states", out Box body);
            ReferenceGameplayRegions g = Reference(p);
            Box exposedSize = g.Pod(0, 0);
            Box waitingSize = g.Pod(0, 1);
            (VariantId? Variant, int Count, bool Locked) Pod(VariantId? variant, int count, bool locked = false) => (variant, count, locked);
            (string Label, VariantId? Variant, int Count, PodLook Look, bool Waiting, int More, bool Empty)[] states =
            {
                ("Exposed", VariantId.Leaf, 18, PodLook.Exposed, false, 0, false),
                ("Pressed", VariantId.Leaf, 18, PodLook.Pressed, false, 0, false),
                ("Locked", VariantId.Acorn, 20, PodLook.Locked, false, 0, false),
                ("Mystery", null, 14, PodLook.Exposed, false, 0, false),
                ("Waiting", VariantId.Flower, 9, PodLook.Exposed, true, 0, false),
                ("Waiting mystery", null, 7, PodLook.Exposed, true, 0, false),
                ("Waiting, locked", VariantId.Water, 4, PodLook.Locked, true, 0, false),
                ("More below (+4)", VariantId.Dew, 10, PodLook.Exposed, true, 4, false),
                ("Emptied stack", null, 0, PodLook.Exposed, false, 0, true),
            };

            float rowHeight = exposedSize.Height + (0.085f * g.W);
            Box[] cells = Grid(body, p, states.Length, 3, rowHeight);
            for (int i = 0; i < states.Length; i++)
            {
                Box cell = cells[i];
                StateLabel(p, states[i].Label, cell.CenterX, cell.Top + (0.03f * g.W), cell.Width);
                Box size = states[i].Waiting ? waitingSize : exposedSize;
                Box box = Box.FromCenter(cell.CenterX, cell.Top + (0.065f * g.W) + (exposedSize.Height / 2f), size.Width, size.Height);
                if (states[i].Empty)
                {
                    PodPainter.EmptyColumn(p, box);
                    continue;
                }

                var chip = PodChip.In(box);
                Kit.Pod(p, chip, states[i].Variant, states[i].Count, states[i].Look, states[i].Waiting);
                if (states[i].More > 0)
                {
                    PodPainter.MoreBadge(p, chip, states[i].More);
                }
            }

            // Four columns as in play: the exposed pods on the top row, the next ones under them.
            float rowTop = cells[cells.Length - 1].Bottom + (0.01f * g.W);
            if (rowTop + (0.07f * g.W) + g.PodRow.Height > body.Bottom)
            {
                return;
            }

            SheetLine(p, body, rowTop);
            StateLabel(p, "The tray in play: each stack a column, connected pods with their link badge", body.CenterX, rowTop + (0.035f * g.W), body.Width);
            float dy = rowTop + (0.07f * g.W) - g.PodRow.Top;
            var columns = new[]
            {
                new[] { Pod(VariantId.Leaf, 12), Pod(VariantId.Moss, 5), Pod(VariantId.Wood, 9), Pod(VariantId.Flower, 6) },
                new[] { Pod(VariantId.Flower, 8), Pod(VariantId.Water, 3), Pod(VariantId.Leaf, 6), Pod(VariantId.Dew, 4) },
                new[] { Pod(VariantId.Water, 14), Pod(null, 4), Pod(VariantId.Flower, 7), Pod(VariantId.Acorn, 5, locked: true) },
                new[] { Pod(VariantId.Acorn, 6), Pod(VariantId.VioletBud, 8), Pod(VariantId.Dew, 2) },
            };
            int[] totals = { 4, 7, 4, 3 };
            var frames = new Box[Math.Min(columns.Length, g.Columns.Count)][];
            for (int i = 0; i < frames.Length; i++)
            {
                frames[i] = PodPainter.DrawColumn(p, g, i, dy, columns[i], totals[i], PodLook.Exposed);
            }

            if (frames.Length >= 4)
            {
                // A pair side by side on the top row (the bar and both badges), and a pair apart: one member shown, its
                // partner under the "+N" of the second column (FR-043).
                PodPainter.Link(p, frames[1][0], frames[2][0]);
                PodPainter.LinkBadge(p, PodLinks.BadgeBox(frames[1][0]), PodLinks.Palette[0]);
                PodPainter.LinkBadge(p, PodLinks.BadgeBox(frames[2][0]), PodLinks.Palette[0]);
                PodPainter.LinkBadge(p, PodLinks.BadgeBox(frames[3][2]), PodLinks.Palette[1]);
                PodPainter.LinkBadge(p, PodLinks.HiddenMark(PodChip.In(g.Pod(1, g.PodRows - 1).Offset(0f, dy))), PodLinks.Palette[1]);
            }
        }

        /// <summary>The variants shown on the themes frame's board corners.</summary>
        private static readonly VariantId[] ThemeTiles = { VariantId.Leaf, VariantId.Flower, VariantId.Water, VariantId.Acorn, VariantId.Moss, VariantId.VioletBud, VariantId.Dew, VariantId.Wood };

        /// <summary>
        /// Every variant (spec 005 §3.1, spec 004): its candy tile in the board and sticker styles next to its 2D character
        /// in each mood (happy, asleep, worried, blank), on parchment over the lawn, and the four 3D heroes of the meta
        /// screens below, each on its stone pedestal.
        /// </summary>
        private static void Bloomlings(SkiaPainter p)
        {
            p.BeginFrame();
            DesignApp.DrawBackdrop(p, BackdropScene.Gameplay, 1);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            Box sheet = safe.Inset(p.U(24f));
            Kit.CardFrame(p, sheet);
            Kit.WoodSign(p, Box.FromCenter(sheet.CenterX, sheet.Top + p.U(84f), p.U(470f), p.U(104f)), "Bloomlings", T.Title, SignDecor.Ivy);
            var body = new Box(sheet.Left + p.U(36f), sheet.Top + p.U(170f), sheet.Right - p.U(36f), sheet.Bottom - p.U(30f));

            VariantInfo[] variants = VariantCatalog.Default.All.ToArray();
            int columns = 2 + CharacterArt.Moods.Count;
            float w = body.Width / columns;
            float heroes = Math.Min(p.U(330f), body.Height * 0.22f);
            float row = Math.Min(p.U(126f), (body.Height - heroes - p.U(60f)) / variants.Length);
            string[] headers = { "board", "sticker", "happy", "asleep", "worried", "blank" };
            for (int c = 0; c < columns; c++)
            {
                p.Text(headers[c], body.Left + ((c + 0.5f) * w), body.Top + p.U(16f), T.Caption, C.InkBrownSoft, w);
            }

            for (int v = 0; v < variants.Length; v++)
            {
                float cy = body.Top + p.U(50f) + ((v + 0.5f) * row);
                float size = Math.Min(row * 0.86f, w * 0.8f);
                Kit.CandyTile(p, Box.FromCenter(body.Left + (0.5f * w), cy, size, size), variants[v].Id, TileStyle.Board);
                Kit.CandyTile(p, Box.FromCenter(body.Left + (1.5f * w), cy, size, size), variants[v].Id, TileStyle.Sticker);
                for (int m = 0; m < CharacterArt.Moods.Count; m++)
                {
                    Visuals.Character(p, Box.FromCenter(body.Left + ((m + 2.5f) * w), cy, size, size), variants[v].Id, CharacterArt.Moods[m]);
                }
            }

            // The four heroes, each on its stone pedestal, feet on the pedestal's top.
            float hw = body.Width / CharacterArt.Families.Count;
            for (int f = 0; f < CharacterArt.Families.Count; f++)
            {
                float cx = body.Left + ((f + 0.5f) * hw);
                var pedestal = Box.FromCenter(cx, body.Bottom - (heroes * 0.13f), hw * 0.78f, heroes * 0.26f);
                Kit.StonePedestal(p, pedestal);
                float top = HomeStage.PedestalTop(pedestal).CenterY;
                Visuals.Hero(p, HomeStage.Figure(cx, top, heroes * 0.86f), CharacterArt.Families[f]);
            }
        }

        /// <summary>
        /// The reference look's kit on parchment (spec 005 T009), like the reference's "Target Variants" and "UI Elements"
        /// strips: the candy tiles in both styles, the stone border, the pedestal with rays and petals, the wooden
        /// signs, the buttons and their pressed state, the round buttons and pills, booster tiles, pods, slots and the jam
        /// choices.
        /// </summary>
        private static void KitSheet(SkiaPainter p)
        {
            p.BeginFrame();
            DesignApp.DrawBackdrop(p, BackdropScene.Gameplay, 1);
            Box safe = ScreenLayout.SafeArea(p.Width, p.Height, p.Insets);
            Box sheet = safe.Inset(p.U(20f));
            Kit.CardFrame(p, sheet);
            Box body = sheet.Inset(p.U(44f), p.U(34f));
            float[] heights = { 70f, 150f, 330f, 150f, 170f, 140f, 220f, 230f, 250f };
            float gap = Math.Max(0f, (body.Height - p.U(heights.Sum())) / (heights.Length - 1));
            var rows = new Box[heights.Length];
            float y = body.Top;
            for (int i = 0; i < heights.Length; i++)
            {
                rows[i] = new Box(body.Left, y, body.Right, y + p.U(heights[i]));
                y = rows[i].Bottom + gap;
            }

            p.Text("Reference look kit", rows[0].CenterX, rows[0].CenterY, T.Title, C.InkBrown, rows[0].Width, look: TextLook.Plain(C.InkBrown));

            // The eight launch variants as sticker tiles (pods, slots, the jam row), with their names.
            VariantInfo[] launch = VariantCatalog.Default.All.Where(v => v.Status == VariantStatus.Launch).ToArray();
            Box[] stickers = ScreenLayout.Row(new Box(rows[1].Left, rows[1].Top, rows[1].Right, rows[1].Top + p.U(100f)), launch.Length, p.U(16f), p.U(100f), square: true);
            for (int i = 0; i < launch.Length; i++)
            {
                Kit.CandyTile(p, stickers[i], launch[i].Id, TileStyle.Sticker);
                p.Text(launch[i].Id.Key.Replace('_', ' '), stickers[i].CenterX, stickers[i].Bottom + p.U(26f), T.Caption, C.InkBrownSoft, stickers[i].Width + p.U(14f));
            }

            // The board style in a 4 × 2 grid inside the stone border, centered in its row (a Garden Entry has no picture).
            float cell = p.U(78f);
            float rim = cell * 0.48f;
            var grid = new Box(rows[2].Left + rim, rows[2].CenterY - cell, rows[2].Left + rim + (cell * 4f), rows[2].CenterY + cell);
            Kit.StoneBorder(p, grid, cell);
            for (int i = 0; i < launch.Length; i++)
            {
                float cx = grid.Left + ((i % 4) * cell);
                float cy = grid.Top + ((i / 4) * cell);
                Kit.CandyTile(p, new Box(cx, cy, cx + cell, cy + cell), launch[i].Id, TileStyle.Board);
            }

            // The expansion variants, and a hero on the stone pedestal in the win's light.
            VariantInfo[] expansion = VariantCatalog.Default.All.Where(v => v.Status == VariantStatus.Expansion).ToArray();
            float ex = grid.Right + rim + p.U(40f);
            for (int i = 0; i < expansion.Length; i++)
            {
                float sx = ex + ((i % 2) * p.U(100f));
                float sy = rows[2].Top + p.U(10f) + ((i / 2) * p.U(130f));
                var tile = new Box(sx, sy, sx + p.U(84f), sy + p.U(84f));
                Kit.CandyTile(p, tile, expansion[i].Id, TileStyle.Sticker);
                p.Text(expansion[i].Id.Key, tile.CenterX, tile.Bottom + p.U(22f), T.Caption, C.InkBrownSoft, tile.Width + p.U(14f));
            }

            var stage = new Box(ex + p.U(210f), rows[2].Top, rows[2].Right, rows[2].Bottom);
            var pedestal = Box.FromCenter(stage.CenterX, stage.Bottom - p.U(50f), Math.Min(stage.Width, p.U(230f)), p.U(100f));
            Kit.LightRays(p, pedestal.CenterX, pedestal.Top - p.U(70f), p.U(200f), p.Now);
            Box top = Kit.StonePedestal(p, pedestal);
            float hero = p.U(190f);
            Visuals.Hero(p, new Box(top.CenterX - (hero * 0.45f), top.CenterY - hero, top.CenterX + (hero * 0.45f), top.CenterY + (hero * 0.06f)), Family.Bloom);

            // The drawn Home stage's lotus fountain (ui.fountain), shown on Home only while the owner's picture is missing.
            Kit.LotusFountain(p, Box.FromCenter(pedestal.Left + (pedestal.Width * 0.08f), pedestal.Bottom - (pedestal.Height * 0.12f), pedestal.Width * 0.42f, pedestal.Width * 0.15f));
            Kit.FallingPetals(p, stage, p.Now);

            // Wooden signs: the gameplay level with ivy, the win title with flowers.
            Kit.WoodSign(p, new Box(rows[3].Left + p.U(50f), rows[3].CenterY - p.U(46f), rows[3].Left + p.U(320f), rows[3].CenterY + p.U(46f)), PlaytestText.F("common.level", 88), T.LevelPill, SignDecor.Ivy);
            Kit.WoodSign(p, new Box(rows[3].Right - p.U(530f), rows[3].CenterY - p.U(60f), rows[3].Right - p.U(30f), rows[3].CenterY + p.U(60f)), "Level complete!", T.Title, SignDecor.Flowers);

            // Buttons: Play in its wooden rim, the same pressed, the orange Next.
            Box[] buttons = Spread(rows[4], new[] { 360f, 290f, 250f }, new[] { 150f, 124f, 124f }, p);
            Kit.PrimaryButton(p, buttons[0], PlaytestText.T("common.play"), () => { }, T.ButtonLarge, decorate: true);
            p.Finger = (buttons[1].CenterX, buttons[1].CenterY);
            Kit.PrimaryButton(p, buttons[1], PlaytestText.T("common.play"), () => { });
            p.Finger = null;
            Kit.PrimaryButton(p, buttons[2], PlaytestText.T("common.next"), () => { }, set: GardenLook.Orange);

            // The icon buttons (rounded squares in their wood rims) and the speed pill.
            Box[] round = Spread(rows[5], new[] { 124f, 210f, 124f, 104f, 124f }, new[] { 124f, 112f, 124f, 104f, 124f }, p);
            Kit.RoundButton(p, round[0].CenterX, round[0].CenterY, round[0].Width, "ui.pause", () => { });
            Kit.SpeedPill(p, round[1], true, () => { });
            Kit.RoundButton(p, round[2].CenterX, round[2].CenterY, round[2].Width, "ui.settings", () => { });
            Kit.RoundButton(p, round[3].CenterX, round[3].CenterY, round[3].Width, "ui.close", () => { });
            Kit.RoundButton(p, round[4].CenterX, round[4].CenterY, round[4].Width, GardenLook.BackGlyph.ShapeId, () => { });

            // Booster tiles (charges, price, selected, disabled), the Petals pill, a cost pill and a count badge.
            Box[] tray = Spread(new Box(rows[6].Left, rows[6].Top + p.U(20f), rows[6].Right, rows[6].Top + p.U(180f)), new[] { 140f, 140f, 140f, 140f, 280f }, new[] { 146f, 146f, 146f, 146f, 160f }, p);
            Kit.BoosterTile(p, tray[0], "extra_slot", new BoosterTileState(3, 30, false, true, true), () => { });
            Kit.BoosterTile(p, tray[1], "shuffle", new BoosterTileState(0, 30, false, true, true), () => { });
            Kit.BoosterTile(p, tray[2], "return", new BoosterTileState(1, 50, true, true, true), () => { });
            Kit.BoosterTile(p, tray[3], "bloom_burst", new BoosterTileState(0, 60, false, true, false), null);
            Kit.PetalsPill(p, new Box(tray[4].Left, tray[4].Top, tray[4].Right - p.U(20f), tray[4].Top + p.U(76f)), 2450, () => { }, align: 0f);
            Kit.CostPill(p, new Box(tray[4].Left, tray[4].Bottom - p.U(60f), tray[4].Left + p.U(170f), tray[4].Bottom), Cost.Charges(2));
            Kit.CountBadge(p, tray[4].Right - p.U(40f), tray[4].Bottom - p.U(30f), p.U(56f), "3");

            // Pods of the tray's grid (the exposed one, one waiting under it) and Waiting Slots (working, empty, stuck).
            Box[] pods = Spread(new Box(rows[7].Left, rows[7].Top + p.U(24f), rows[7].Right, rows[7].Bottom), new[] { 206f, 206f, 132f, 132f, 132f }, new[] { 124f, 96f, 150f, 150f, 150f }, p);
            Kit.Pod(p, PodChip.In(pods[0]), VariantId.Leaf, 12, PodLook.Exposed, waiting: false);
            Kit.Pod(p, PodChip.In(pods[1]), VariantId.Flower, 8, PodLook.Exposed, waiting: true);
            Kit.SlotPlate(p, pods[2], SlotPlateState.Working, VariantId.Water, 3);
            Kit.SlotPlate(p, pods[3], SlotPlateState.Empty);
            Kit.SlotPlate(p, pods[4], SlotPlateState.Stuck, VariantId.Acorn, 4);

            // The jam's choices with their cost pills, and Restart.
            Box[] choices = Spread(rows[8], new[] { 300f, 300f, 270f }, new[] { 240f, 240f, 110f }, p);
            Kit.ChoiceButton(p, choices[0], GardenLook.Green, GardenLook.BoosterIcon("extra_slot"), PlaytestText.T("booster.extra_slot"), Cost.Petals(30), () => { });
            Kit.ChoiceButton(p, choices[1], GardenLook.Blue, GardenLook.BoosterIcon("return"), PlaytestText.T("booster.return"), Cost.Free, () => { });
            Kit.SecondaryButton(p, choices[2], PlaytestText.T("common.restart"), () => { }, "ui.restart");
        }

        /// <summary>Boxes of the given sizes (reference units) spread evenly across a row and centered in its height.</summary>
        private static Box[] Spread(Box row, float[] widths, float[] heights, IPainter p)
        {
            float total = p.U(widths.Sum());
            float gap = (row.Width - total) / (widths.Length + 1);
            var boxes = new Box[widths.Length];
            float x = row.Left + gap;
            for (int i = 0; i < widths.Length; i++)
            {
                boxes[i] = new Box(x, row.CenterY - (p.U(heights[i]) / 2f), x + p.U(widths[i]), row.CenterY + (p.U(heights[i]) / 2f));
                x += p.U(widths[i]) + gap;
            }

            return boxes;
        }

        /// <summary>
        /// Frame 13: every Waiting Slot state (spec 002 FR-013, spec 005 §3.7) on plates of their size in play (§6.1), and
        /// the slot row as it shows in play.
        /// </summary>
        private static void SlotStates(SkiaPainter p)
        {
            TraySheet(p, "Waiting slot states", out Box body);
            ReferenceGameplayRegions g = Reference(p);
            Box plateSize = g.Slots[0];
            (string Label, SlotLook Look, bool Locked, bool Danger, bool Extra)[] states =
            {
                ("Empty", new SlotLook(), false, false, false),
                ("Working", new SlotLook { PodId = "a", Variant = VariantId.Leaf, Count = 12, InFlight = 2 }, false, false, false),
                ("Stuck", new SlotLook { PodId = "b", Variant = VariantId.Water, Count = 9 }, false, false, false),
                ("Locked", new SlotLook(), true, false, false),
                ("Danger (4/5)", new SlotLook(), false, true, false),
                ("Extra slot", new SlotLook(), false, false, true),
                ("Mystery", new SlotLook { PodId = "c", Count = 7, InFlight = 1 }, false, false, false),
                ("Extra slot, working", new SlotLook { PodId = "d", Variant = VariantId.Acorn, Count = 5, InFlight = 1 }, false, false, true),
                ("Return target", new SlotLook { PodId = "e", Variant = VariantId.Flower, Count = 4, InFlight = 1 }, false, false, false),
            };

            // Plates a little larger than in play, so each state reads on the sheet.
            float scale = 1.25f;
            float rowHeight = (plateSize.Height * scale) + (0.11f * g.W);
            Box[] cells = Grid(body, p, states.Length, 3, rowHeight);
            for (int i = 0; i < states.Length; i++)
            {
                Box cell = cells[i];
                var plate = Box.FromCenter(cell.CenterX, cell.Top + (0.08f * g.W) + (plateSize.Height * scale / 2f), plateSize.Width * scale, plateSize.Height * scale);
                if (states[i].Label == "Return target")
                {
                    SlotPainter.TargetGlow(p, plate);
                }

                SlotPainter.Slot(p, plate, states[i].Look, states[i].Locked, states[i].Danger, states[i].Extra, 10f);
                StateLabel(p, states[i].Label, cell.CenterX, cell.Top + (0.035f * g.W), cell.Width);
            }

            // The row as it shows in play: four working pods (one stuck) and the last free slot, in the regions' plates.
            float top = cells[cells.Length - 1].Bottom + (0.02f * g.W);
            if (top + (0.08f * g.W) + plateSize.Height > body.Bottom)
            {
                return;
            }

            SheetLine(p, body, top);
            StateLabel(p, "The row in play", body.CenterX, top + (0.04f * g.W), body.Width);
            float dy = top + (0.08f * g.W) - g.Slots[0].Top;
            SlotLook[] looks =
            {
                new SlotLook { PodId = "r1", Variant = VariantId.Leaf, Count = 3, InFlight = 1 },
                new SlotLook { PodId = "r2", Variant = VariantId.Flower, Count = 2, InFlight = 1 },
                new SlotLook { PodId = "r3", Variant = VariantId.Water, Count = 1 },
                new SlotLook { PodId = "r4", Variant = VariantId.Acorn, Count = 4, InFlight = 2 },
                new SlotLook(),
            };
            for (int i = 0; i < looks.Length && i < g.Slots.Count; i++)
            {
                SlotPainter.Slot(p, g.Slots[i].Offset(0f, dy), looks[i], false, i == looks.Length - 1, false, 10f);
            }

            // With the sixth slot of Extra Slot, the row narrows its plates.
            ReferenceGameplayRegions six = Reference(p, slots: 6);
            float sixTop = top + (0.1f * g.W) + plateSize.Height;
            if (sixTop + (0.08f * g.W) + six.Slots[0].Height > body.Bottom)
            {
                return;
            }

            SheetLine(p, body, sixTop);
            StateLabel(p, "With the extra slot", body.CenterX, sixTop + (0.04f * g.W), body.Width);
            float dy6 = sixTop + (0.08f * g.W) - six.Slots[0].Top;
            for (int i = 0; i < six.Slots.Count; i++)
            {
                SlotLook look = i < looks.Length - 1 ? looks[i] : new SlotLook();
                SlotPainter.Slot(p, six.Slots[i].Offset(0f, dy6), look, false, false, i == six.Slots.Count - 1, 10f);
            }
        }

        /// <summary>
        /// Frame 14: the booster row of the tray (spec 002 FR-014, spec 005 §3.7, §6.1) as it unlocks, step by step, in the
        /// four cream boxes of their size in play, and every tile state (charges, price, selected, disabled).
        /// </summary>
        private static void BoosterBar(SkiaPainter p)
        {
            TraySheet(p, "Booster bar", out Box body);
            ReferenceGameplayRegions g = Reference(p);
            (string Label, int Shown)[] steps = { ("Level 1–2 (hidden)", 0), ("Level 3", 1), ("Level 4", 2), ("Level 6", 3), ("Level 9+", 4) };
            string[] ids = { "extra_slot", "shuffle", "return", "bloom_burst" };
            int[] charges = { 2, 2, 1, 0 };
            int[] prices = { RemoteConfigKeys.PriceExtraSlot.Default, RemoteConfigKeys.PriceShuffle.Default, RemoteConfigKeys.PriceReturn.Default, RemoteConfigKeys.PriceBloomBurst.Default };

            // The boxes at their size in play, unless the rows do not fit the sheet: then all of them a little smaller.
            float w = g.W;
            float label = 0.065f * w;
            float gap = 0.07f * w;
            float pill = 0.05f * w;
            float side = g.Boosters[0].Height;
            float needed = label + ((steps.Length - 1) * (label + side + gap)) + (label + side + pill);
            float k = Math.Min(1f, body.Height / needed);
            label *= k;
            gap *= k;
            side *= k;
            Box Place(int i, float cy) => Box.FromCenter(g.Boosters[i].CenterX, cy, g.Boosters[i].Width * k, side);

            float top = body.Top;
            for (int s = 0; s < steps.Length; s++)
            {
                if (s > 0)
                {
                    SheetLine(p, body, top - (gap / 2f));
                }

                p.TextLeft(steps[s].Label, body.Left, top + (label * 0.45f), T.Caption, C.InkBrownSoft);
                if (steps[s].Shown == 0)
                {
                    top += label + (gap / 2f);
                    continue;
                }

                float cy = top + label + (side / 2f);
                for (int i = 0; i < steps[s].Shown; i++)
                {
                    BoosterBarPainter.Tile(p, Place(i, cy), ids[i], new BoosterTileState(charges[i], prices[i], false, true, true), null);
                }

                top += label + side + gap;
            }

            // Every tile state of spec 003 FR-031: charges, price, selected (Return), disabled.
            var states = new (string Label, string Id, BoosterTileState State)[]
            {
                ("Charges", "extra_slot", new BoosterTileState(3, prices[0], false, true, true)),
                ("Price", "shuffle", new BoosterTileState(0, prices[1], false, true, true)),
                ("Selected", "return", new BoosterTileState(1, prices[2], true, true, true)),
                ("Disabled", "bloom_burst", new BoosterTileState(0, prices[3], false, true, false)),
            };
            SheetLine(p, body, top - (gap / 2f));
            float stateCy = top + label + (side / 2f);
            for (int i = 0; i < states.Length; i++)
            {
                Box place = Place(i, stateCy);
                StateLabel(p, states[i].Label, place.CenterX, top + (label * 0.45f), place.Width * 1.3f);
                BoosterBarPainter.Tile(p, place, states[i].Id, states[i].State, null);
            }
        }
    }
}
