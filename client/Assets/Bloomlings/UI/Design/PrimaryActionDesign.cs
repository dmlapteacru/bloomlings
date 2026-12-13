using System;
using Bloomlings.Client.App.Progression;

namespace Bloomlings.Client.UI.Design
{
    public static class PrimaryActionDesign
    {
        public const string Plain="navigation/game-primary",Decorated="navigation/game-primary-floral",Reward="navigation/game-reward";
        public const string Play="navigation/game-play";
        /// <summary>Home's Play for a Hard and a Super Hard next level, red and purple (the owner, 2026-12-13;
        /// tools/navigation/compose_play.py): the same canvas, crop and nine-slice as <see cref="Play"/>.</summary>
        public const string PlayHard="navigation/game-play-hard",PlaySuperHard="navigation/game-play-superhard";
        public static string PlayFor(LevelTone tone)=>tone switch {LevelTone.Hard=>PlayHard,LevelTone.SuperHard=>PlaySuperHard,_=>Play};
        public static bool IsPlay(string name)=>name==Play||name==PlayHard||name==PlaySuperHard;
        public static Box PlayArt(Box b)=>b;
        public const float BorderY=.30f;
        public static float BorderX(bool decorate)=>decorate ? .25f : .20f;
        public static TypeStyle Type(TypeStyle original)=>original with {Name="type.shop.primary",Bold=true,Outline=0};
        public static readonly TextLook Letters=new TextLook(Rgba.FromHex("#FFF9E8"),Rgba.FromHex("#FFF4DA"),Rgba.FromHex("#592C16"),.055f,.015f,.04f);
        /// <summary>
        /// Home's Play label, more volumetric since the owner's word of 2026-12-13 ("play with the volume"): the looks tried,
        /// each an optional under pass (a thick dark outline with the extrusion, drawn first by the playtest) and the
        /// letters over it; <see cref="PlayVolume"/> picks the one shown. Unity draws <see cref="PlayLetters"/> alone.
        /// </summary>
        public static readonly (TextLook? Under, TextLook Over)[] PlayVolumes=
        {
            // 0 deep: one pass, a deep brown extrusion and a golden foot to the cream
            (null,new TextLook(Rgba.FromHex("#FFFDF0"),Rgba.FromHex("#FFD27A"),Rgba.FromHex("#4E2410"),.052f,.085f,.32f)),
            // 1 candy: a thick dark brown outline and extrusion, an orange inner line, white to gold
            (new TextLook(Rgba.FromHex("#4E2410"),Rgba.FromHex("#4E2410"),Rgba.FromHex("#4E2410"),.085f,.10f,.35f),
             new TextLook(Rgba.FromHex("#FFFFFF"),Rgba.FromHex("#FFDF85"),Rgba.FromHex("#C9681E"),.036f,0f,0f)),
            // 2 chunky: one pass, a heavy outline and a tall extrusion
            (null,new TextLook(Rgba.FromHex("#FFFFFF"),Rgba.FromHex("#FFE6A3"),Rgba.FromHex("#3E1C0A"),.075f,.13f,.42f)),
            // 3 green inner line: the button's dark green just inside the brown, white to pale lime
            (new TextLook(Rgba.FromHex("#4E2410"),Rgba.FromHex("#4E2410"),Rgba.FromHex("#4E2410"),.085f,.10f,.35f),
             new TextLook(Rgba.FromHex("#FFFFFF"),Rgba.FromHex("#F1FFC8"),Rgba.FromHex("#2C7A10"),.036f,0f,0f)),
        };
        public const int PlayVolume=0;
        public static TextLook? PlayUnder=>PlayVolumes[PlayVolume].Under;
        public static TextLook PlayLetters=>PlayVolumes[PlayVolume].Over;
        /// <summary>The chosen look in one pass (Unity's single label): the under pass's outline, extrusion and shadow round
        /// the letters' fill.</summary>
        public static TextLook PlaySingle=>PlayUnder is TextLook u ? PlayLetters with {Outline=u.Outline,OutlineEm=u.OutlineEm,ExtrudeEm=u.ExtrudeEm,ShadowAlpha=u.ShadowAlpha} : PlayLetters;
        public static readonly TypeStyle Status=new TypeStyle("type.shop.reward_progress",30,true,false,0,10);
        public static Box Content(Box b,bool decorate,bool hero=false)=>hero ? ProfileGameDesign.In(PlayArt(b),.17f,.18f,.83f,.82f) : ProfileGameDesign.In(b,decorate ? .17f : .08f,.13f,decorate ? .83f : .92f,.83f);
        public static Box RewardLabel(Box b)=>ProfileGameDesign.In(b,.18f,.25f,.71f,.51f);
        public static Box RewardLeaf(Box b,int index)
        {
            float step=b.Width*.071f,side=Math.Min(b.Height*.26f,step*.86f);
            return Box.FromCenter(b.Left+b.Width*.205f+index*step,b.Top+b.Height*.69f,side,side);
        }
        /// <summary>Decorative progress between real configured milestones; never grants or changes a reward.</summary>
        public static int FilledLeaves(MilestoneTable table,int next,int remaining)
        {
            int previous=0;
            foreach(var cadence in table.Cadences)previous=Math.Max(previous,((Math.Max(1,next)-1)/cadence.Every)*cadence.Every);
            int span=Math.Max(1,next-previous),done=Math.Max(0,Math.Min(span,span-remaining));
            return Math.Min(7,done*7/span);
        }
    }
}
