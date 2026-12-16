using System;

namespace Bloomlings.Client.UI.Design
{
    /// <summary>Approved illustrated controls; original pixels are runtime-cropped identically on every platform.</summary>
    public static class GameNavigationDesign
    {
        public const string Wallet="navigation/game-wallet",NameRibbon="navigation/game-name",Plus="navigation/game-plus";
        public const string StoneWall="navigation/game-wall";
        public const string Console="navigation/game-console",Selected="navigation/game-nav-selected";
        // No colour behind the red plate (the owner, 2026-12-13): the backing only shields taps and drags.
        public static readonly Rgba ConsoleFill=Rgba.Transparent;
        public static readonly TypeStyle Caption=new TypeStyle("type.shop.nav_caption",34,true,false,0,12);
        public static readonly TypeStyle ProfileName=new TypeStyle("type.shop.home_name",32,true,false,0,9);
        public static readonly Box[] Controls={new Box(48,109,460,516),new Box(561,109,974,516),new Box(1074,109,1487,516),new Box(36,565,431,946),new Box(466,611,999,914),new Box(1012,611,1515,915)};
        public static readonly Box[] Places={new Box(59,29,401,364),new Box(439,29,782,364),new Box(819,29,1165,364),new Box(1200,28,1544,364),new Box(1582,28,1924,364),new Box(51,378,406,753),new Box(433,378,788,753),new Box(815,379,1169,752),new Box(1195,379,1550,752),new Box(1577,378,1932,753)};
        public static readonly Box[] Header={new Box(29,200,973,477),new Box(1004,247,1716,434),new Box(1748,149,2136,537)};
        public static readonly Box[] Frames={new Box(67,59,679,648),new Box(762,47,1388,653),new Box(1474,42,2088,684)};
        public static bool Owns(string name)=>name.StartsWith("navigation/game-",StringComparison.Ordinal);
        // The pause card's Restart and Home (the owner, 2026-12-16: "apply the new buttons"); Restart is the Leaderboard's Refresh too.
        public const string Restart="navigation/game-restart",HomeButton="navigation/game-home";
        /// <summary>The Scene Album's header buttons in the same look (the owner's mockup of 2026-12-16): All Scenes and back to the page.</summary>
        public const string Scenes="navigation/game-scenes",Book="navigation/game-book";
        public static string? Control(string shape)=>shape switch {"ui.back"=>"navigation/game-control-0","ui.settings"=>"navigation/game-control-1","ui.pause"=>"navigation/game-control-2","ui.close"=>"navigation/game-control-3","ui.restart"=>Restart,"ui.home"=>HomeButton,"ui.album.scenes"=>Scenes,"ui.album.book"=>Book,_=>null};
        public static string Speed(bool on)=>"navigation/game-control-"+(on ? "4" : "5");
        public static string Nav(NavPlace place,bool selected)=>"navigation/game-nav-"+(BottomNav.Order.IndexOfPlace(place)+(selected ? 5 : 0));
        public static string NameKey(NavPlace place)=>place switch {NavPlace.Shop=>"store.title",NavPlace.Home=>"pause.home",_=>BottomNav.Key(place)+".title"};
        public static string? Frame(string? id)=>id switch {null or "frame.wood_ring"=>"navigation/game-frame-0","frame.leaf_ring"=>"navigation/game-frame-1","frame.golden_ribbon"=>"navigation/game-frame-2",_=>null};
        // The owner's buttons of 2026-12-14 ("change the buttons"): back, Settings and the Coins' plus, each its own picture; Pause,
        // fast forward off and on, Restart and Home in their look since the owner's word of 2026-12-16 ("the pause, restart, the
        // popup's settings and fast forward are still the old ones"; tools/navigation/controls_2026_12_16.py).
        public static string? OwnControl(string name)=>name switch {"navigation/game-control-0"=>"control-back-v4","navigation/game-control-1"=>"control-settings-v4","navigation/game-control-2"=>"control-pause-v4","navigation/game-control-4"=>"speed-on-v4","navigation/game-control-5"=>"speed-off-v4",Restart=>"control-restart-v4",HomeButton=>"control-home-v4",Scenes=>"control-scenes-v4",Book=>"control-book-v4",_=>null};
        public static bool OwnPicture(string name)=>name==Console||name==Selected||name==Plus||OwnControl(name)!=null;
        public static string Resource(string name)=>"navigation/"+(name==Console ? "wood-bar-v2" : name==Plus ? "plus-v3" : OwnControl(name)!=null ? OwnControl(name) : name==Selected ? "green-tile-v1" : name==PrimaryActionDesign.Play ? "play-reference-v4" : name==PrimaryActionDesign.Reward ? "reward-progress-v2" : name.StartsWith("navigation/game-primary",StringComparison.Ordinal) ? "primary-buttons-v1" : name==StoneWall ? "stone-wall-v1" : name.StartsWith("navigation/game-control-",StringComparison.Ordinal) ? "controls-v3" : name.StartsWith("navigation/game-nav-",StringComparison.Ordinal) ? "primary-nav-v3" : name.StartsWith("navigation/game-frame-",StringComparison.Ordinal) ? "profile-rims-v3" : "header-parts-v3")+".png";
        // The owner's Home mockup of 2026-12-14: the wooden pill (its round ends whole) and the green tile with leaves.
        public static (float X,float Y) NavBorders(string name)=>name==Console ? (.085f,.499f) : name==Selected ? (.25f,.36f) : (0,0);
        public static (int Left,int Top,int Width,int Height) Crop(string name,int w,int h)
        {
            Box b;float sw,sh;
            // The mockup's plate and tile and the owner's buttons (2026-12-14) are cut to their pictures already.
            if(OwnPicture(name))return (0,0,w,h);
            if(PrimaryActionDesign.IsPlay(name)){b=new Box(18,79,1942,715);sw=1961;sh=802;}
            else if(name==PrimaryActionDesign.Reward){b=new Box(65,175,1959,609);sw=2030;sh=775;}
            else if(name==PrimaryActionDesign.Decorated){b=new Box(74,14,1701,444);sw=1774;sh=887;}
            else if(name==PrimaryActionDesign.Plain){b=new Box(223,481,1551,865);sw=1774;sh=887;}
            else if(name==StoneWall){b=new Box(0,282,2182,520);sw=2182;sh=721;}
            else if(name.StartsWith("navigation/game-control-",StringComparison.Ordinal)){b=Controls[int.Parse(name.Substring(24))];sw=1536;sh=1024;}
            else if(name.StartsWith("navigation/game-nav-",StringComparison.Ordinal)){b=Places[int.Parse(name.Substring(20))];sw=1983;sh=793;}
            else if(name.StartsWith("navigation/game-frame-",StringComparison.Ordinal)){b=Frames[int.Parse(name.Substring(22))];sw=2172;sh=724;}
            else {b=Header[name==Wallet ? 0 : name==NameRibbon ? 1 : 2];sw=2172;sh=724;}
            return ((int)(b.Left*w/sw),(int)(b.Top*h/sh),(int)(b.Width*w/sw),(int)(b.Height*h/sh));
        }
        /// <summary>
        /// How far the menu sits below its reserved band (the owner, 2026-12-13: "lower it and attach it to the phone's bottom,
        /// so there is no gap"): the plate's bottom on the screen's bottom, the places moved down with it into the bottom inset.
        /// </summary>
        public static float Drop(BottomNavRegions r)=>Math.Max(0f,r.Bar.Bottom-(r.Safe.Bottom+r.W*.012f));
        public static Box NavButton(BottomNavRegions r,int index)
        {
            Box slot=r.PlaceBoxes[index];float d=Drop(r);
            // The owner, 2026-12-14 (the mockup): the selected tile wider than its place and rising over the plate, never squeezed;
            // a little wider again since the owner's later word of that day ("the active button a little wider"), 1.28 of its place.
            if(index==r.ActiveIndex)return new Box(slot.CenterX-slot.Width*.64f,r.Top-r.W*.045f+d,slot.CenterX+slot.Width*.64f,r.Safe.Bottom+r.W*.004f+d);
            return new Box(slot.Left+slot.Width*.035f,r.Top+r.W*.018f+d,slot.Right-slot.Width*.035f,r.Safe.Bottom-r.W*.014f+d);
        }
        public static Box NavIcon(Box button,bool selected)
        {
            // Original sprites have transparent gutters; their visible subjects fill the segment at this scale.
            // Smaller since the owner's word of 2026-12-14 ("the menu icons a little smaller"), square.
            float side=selected?Math.Min(button.Width*.62f,button.Height*.6f):Math.Min(button.Width*.8f,button.Height*.86f);
            return Box.FromCenter(button.CenterX,selected?button.Top+button.Height*.4f:button.CenterY,side,side);
        }
        public static Box NavCaption(Box button)=>ProfileGameDesign.In(button,.06f,.71f,.94f,.9f);
        /// <summary>The entire console is opaque, including gaps, side edges and the bottom safe-area inset.</summary>
        public static Box NavBacking(BottomNavRegions r,float width)=>new Box(0,r.Top,width,r.Bar.Bottom);
        // The red plate (the owner, 2026-12-13: "don't make it so tall") hugs the places: a little above their top and a little
        // below the safe bottom, then dropped onto the screen's bottom (Drop).
        // Since the owner's mockup of 2026-12-14 ("the menu plate must run off the screen") its round ends and bottom lie past the
        // screen's edges, only its straight top edge showing.
        public static Box NavSurface(BottomNavRegions r,float width)=>new Box(-r.W*.09f,r.Top-r.W*.03f+Drop(r),width+r.W*.09f,Math.Max(r.Safe.Bottom+r.W*.012f+Drop(r),r.Bar.Bottom)+r.W*.09f);
        public static Box NavDivider(BottomNavRegions r,int index)
        {
            return new Box(r.PlaceBoxes[index].Left-r.W*.001f,r.Top+r.W*.035f,r.PlaceBoxes[index].Left+r.W*.001f,r.Safe.Bottom-r.W*.025f).Offset(0f,Drop(r));
        }
        public static Box NavTouch(BottomNavRegions r,int index){Box slot=r.PlaceBoxes[index];return new Box(slot.Left,index==r.ActiveIndex?NavButton(r,index).Top:r.Top+r.W*.012f+Drop(r),slot.Right,r.Safe.Bottom);}
        public static Box ProfileRibbon(Box avatar)=>Box.FromCenter(avatar.CenterX,avatar.Bottom+avatar.Width*.042f,avatar.Width,avatar.Width*.264f);
        public static Box ProfileNameBox(Box ribbon,bool badge)=>ProfileGameDesign.In(ribbon,badge ? .30f : .13f,.14f,.87f,.86f);
        public static string FitName(string value,float width,Func<string,float> measure)
        {
            if(measure(value)<=width)return value;string prefix=value;
            while(prefix.Length>1&&measure(prefix.TrimEnd()+"…")>width)prefix=prefix.Substring(0,prefix.Length-1);
            return prefix.TrimEnd()+"…";
        }
        public static Box ProfileBounds(Box avatar)=>avatar;
        // A little to the left, so the 2x label stands close to the chevrons (the owner, 2026-12-16: they were far apart).
        public static Box SpeedLabel(Box button)=>ProfileGameDesign.In(button,.45f,.16f,.88f,.81f);
        private static int IndexOfPlace(this System.Collections.Generic.IReadOnlyList<NavPlace> places,NavPlace place){for(int i=0;i<places.Count;i++)if(places[i]==place)return i;return 2;}
    }
}
