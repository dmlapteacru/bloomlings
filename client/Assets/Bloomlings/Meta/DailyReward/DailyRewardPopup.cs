using System;
using System.Globalization;
using Bloomlings.Client.Art;
using Bloomlings.Client.UI;
using Bloomlings.Client.UI.Design;
using Bloomlings.Client.UI.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using C=Bloomlings.Client.UI.Design.DesignTokens.Colors;
namespace Bloomlings.Client.Meta.DailyReward
{
    /// <summary>
    /// The Daily Reward card (spec 005 FR-050 as changed by the owner on 2026-12-13; the playtest's <c>MetaCards.DailyReward</c>,
    /// laid out by <see cref="DailyRewardCard"/>): the steps as rows from top to bottom, step 1 on its own row and the others
    /// in a well along the progress track; each row has its coin, its amount and its own button: the green Claim on the next
    /// step (an ad step's with the clapperboard), the cream button greyed with the padlock badge after it ("Free" on a free
    /// step, the clapperboard and "Claim" on an ad step), the check once claimed.
    /// </summary>
    public sealed class DailyRewardPopup:MonoBehaviour
    {
        private sealed class RowView
        {
            public Image Slab=null!;
            public CanvasGroup Reward=null!;
            public TextMeshProUGUI Amount=null!,BoosterCount=null!;
            public Image Coin=null!,Booster=null!;
            public Box Box;
            public Button Claim=null!,Later=null!;
            public RectTransform Check=null!,Lock=null!;
            public RectTransform? StopCheck,StopStar,StopKnob;
        }

        private CardView _card=null!;
        private TextMeshProUGUI _caption=null!;
        private Image _fill=null!;
        private DailyRewardRegions _regions=null!;
        private Box _body;
        private readonly RowView[] _rows=new RowView[DailyRewardService.StepCount];
        private DailyRewardService? _daily;
        private Func<bool>? _adReady;
        private Action<DailyRewardStep,Action<bool>>? _claim;
        private bool _pending;
        private float _nextRefresh;
        private int _claimedStep;
        private float _claimedAt;

        public static DailyRewardPopup Create(Transform parent)
        {
            DailyRewardPopup popup=null!;
            const int steps=DailyRewardService.StepCount;
            CardView card=UiKit.Card("DailyReward",parent,Loc.T("daily_reward.title"),DailyRewardCard.ContentUnits(steps),()=>popup.Hide(),sign:SignDecor.None);
            popup=card.Root.AddComponent<DailyRewardPopup>();popup._card=card;
            Box body=card.Regions.Body;float u=DesignTokens.ScaleFor(UiKit.ScreenBox().Width,UiKit.ScreenBox().Height);
            DailyRewardRegions d=DailyRewardCard.Layout(body,u,steps);popup._regions=d;popup._body=body;
            Image well=UiKit.Well("Well",card.Body,36f);UiKit.PlaceBox(well.rectTransform,d.Well,body);
            if(d.Track.Height>0f)
            {
                Image groove=UiKit.Well("Track",card.Body,UiTheme.Of(C.ParchmentEdge));UiKit.PlaceBox(groove.rectTransform,d.Track.Inset(-3f*u,0f),body);
                popup._fill=UiKit.RoundRect("TrackFill",card.Body,UiTheme.Of(GardenLook.Green.Face),b=>b.Width/2f);UiKit.PlaceBox(popup._fill.rectTransform,d.Track,body);
            }
            for(int i=0;i<steps;i++)
            {
                // The steps' kinds are fixed (DailyRewardService.IsAdStep); the amounts come with Show.
                bool ad=DailyRewardService.IsAdStep(i+1);
                DailyRowParts parts=DailyRewardCard.Row(d.Rows[i]);
                var view=new RowView();popup._rows[i]=view;
                view.Slab=UiKit.Row("Step"+(i+1),card.Body,false);UiKit.PlaceBox(view.Slab.rectTransform,parts.Row,body);
                Transform row=view.Slab.transform;
                RectTransform reward=UiFactory.CreateRect("Reward",row);UiFactory.Stretch(reward);view.Reward=reward.gameObject.AddComponent<CanvasGroup>();view.Reward.blocksRaycasts=false;
                // The rewards are placed by Refresh: step 3's booster alone, step 5's coins and booster (the owner, 2026-12-13).
                view.Box=parts.Row;
                view.Coin=UiKit.PetalIcon("Coin",reward);
                view.Amount=UiKit.Label("Amount",reward,string.Empty,PopupDesign.Label,UiTheme.Of(C.InkBrown),TextAlignmentOptions.Left,look:TextLook.Plain(C.InkBrown));
                view.Booster=UiKit.BoosterIcon("Booster",reward,"shuffle");
                view.BoosterCount=UiKit.Label("BoosterCount",reward,string.Empty,PopupDesign.Label,UiTheme.Of(C.InkBrown),TextAlignmentOptions.Left,look:TextLook.Plain(C.InkBrown));
                int index=i;
                view.Claim=UiKit.PrimaryButton("Claim",row,Loc.T("daily_reward.claim"),()=>popup.ClaimStep(index),style:PopupDesign.Label);UiKit.PlaceBox((RectTransform)view.Claim.transform,parts.Button,parts.Row);
                view.Later=UiKit.SecondaryButton("Later",row,Loc.T(DailyRewardCard.ButtonLabelKey(ad,false)),()=>{});view.Later.interactable=false;UiKit.PlaceBox((RectTransform)view.Later.transform,parts.Button,parts.Row);
                if(ad){AdOn(view.Claim,true);AdOn(view.Later,false);}
                view.Lock=UiKit.LockBadge("Lock",row);Box lockBox=DailyRewardCard.LockBox(parts.Button);UiKit.PlaceBox(view.Lock,lockBox.Inset(-lockBox.Width*.08f),parts.Row);
                view.Check=UiFactory.CreateRect("Check",row);UiKit.CheckBadge(BoxLayout.On(view.Check),b=>b);UiKit.PlaceBox(view.Check,DailyRewardCard.Badge(parts.Button),parts.Row);
                if(i>0)
                {
                    Box stop=d.Stops[i];
                    view.StopKnob=KnobBadge(card.Body);UiKit.PlaceBox(view.StopKnob,Box.FromCenter(stop.CenterX,stop.CenterY,stop.Width*.86f,stop.Width*.86f),body);
                    view.StopStar=StarBadge(card.Body);UiKit.PlaceBox(view.StopStar,stop,body);
                    view.StopCheck=UiFactory.CreateRect("StopCheck",card.Body);UiKit.CheckBadge(BoxLayout.On(view.StopCheck),b=>b);UiKit.PlaceBox(view.StopCheck,stop,body);
                }
            }
            popup._caption=UiKit.Label("Caption",card.Body,string.Empty,DesignTokens.Type.Caption,UiTheme.Of(C.InkBrownSoft));UiKit.PlaceBox(popup._caption.rectTransform,d.Caption,body);
            card.Root.SetActive(false);return popup;
        }

        /// <summary>The clapperboard before a button's label (FR-051), laid out as the price buttons' icon.</summary>
        private static void AdOn(Button button,bool primary)
        {
            GardenButton view=button.GetComponent<GardenButton>();
            TextMeshProUGUI label=button.GetComponentInChildren<TextMeshProUGUI>();
            RectTransform mark=UiKit.AdMark("Ad",view.Content);
            BoxLayout.On(view.Content).Watch(label).Then(b=>
            {
                Box f=primary?PrimaryActionDesign.Content(b,false):b;
                TypeStyle type=primary?PrimaryActionDesign.Type(PopupDesign.Label):PopupDesign.Label;
                UiKit.PriceButtonContent(mark,label,type,f);
            });
        }

        /// <summary>The track's stop of the next step: the check badge's green ball with a white star (the playtest's <c>Kit.StarBadge</c>).</summary>
        private static RectTransform StarBadge(Transform parent)
        {
            RectTransform root=UiFactory.CreateRect("StopStar",parent);BoxLayout layout=BoxLayout.On(root);
            Box Outer(Box b)=>b.Inset(-b.Width*.1f);
            UiKit.SoftShadow(layout,Outer,b=>b.Width/2f,.25f,.06f);
            Image ring=UiKit.RoundRect("Ring",root,Color.white);
            Image ball=UiFactory.CreateImage("Ball",root,null,Color.white);ball.raycastTarget=false;
            PictureFit.On(ball,(w,h)=>ProceduralSprites.Ball(GardenLook.Green,Mathf.Min(w,h)),square:true);
            Image shade=UiKit.ShapeImage("StarShade",root,"ui.star.full",GardenLook.Green.Line);
            Image star=UiKit.ShapeImage("Star",root,"ui.star.full",Rgba.White);
            layout.Add(ring.rectTransform,Outer);layout.Add(ball.rectTransform,b=>b);
            layout.Add(shade.rectTransform,b=>Box.FromCenter(b.CenterX,b.CenterY+(b.Width*.04f),b.Width*.62f,b.Width*.62f));
            layout.Add(star.rectTransform,b=>Box.FromCenter(b.CenterX,b.CenterY,b.Width*.62f,b.Width*.62f));
            return root;
        }

        /// <summary>A later step's stop: the switches' cream knob in a <c>cream.line</c> ring (the playtest's <c>Kit.KnobBadge</c>).</summary>
        private static RectTransform KnobBadge(Transform parent)
        {
            RectTransform root=UiFactory.CreateRect("StopKnob",parent);BoxLayout layout=BoxLayout.On(root);
            Box Outer(Box b)=>b.Inset(-b.Width*.08f);
            UiKit.SoftShadow(layout,Outer,b=>b.Width/2f,.25f,.06f);
            Image ring=UiKit.RoundRect("Ring",root,UiTheme.Of(C.CreamLine));
            Image knob=UiFactory.CreateImage("Knob",root,null,Color.white);knob.raycastTarget=false;
            PictureFit.On(knob,(w,h)=>ProceduralSprites.ToggleKnob(Mathf.Min(w,h)),square:true);
            layout.Add(ring.rectTransform,Outer);layout.Add(knob.rectTransform,b=>b);
            return root;
        }

        public void Show(DailyRewardService daily,Func<bool> adReady,Action<DailyRewardStep,Action<bool>> claim)
        { _daily=daily;_adReady=adReady;_claim=claim;_pending=false;_claimedStep=0;Refresh();_card.Root.SetActive(true); }
        public void Hide()=>_card.Root.SetActive(false);
        private void Refresh()
        {
            if(_daily==null)return;
            for(int i=0;i<_rows.Length;i++)
            {
                RowView view=_rows[i];DailyRewardStep step=_daily.Steps[i];DailyStepState state=_daily.StateOf(step.Number);
                PlaceRewards(view,step);
                view.Reward.alpha=state==DailyStepState.Claimed?.6f:1f;
                view.Claim.gameObject.SetActive(state==DailyStepState.Ready);
                view.Claim.interactable=!_pending && (!step.Ad || DailyRewardService.AdStub || (_adReady?.Invoke() ?? false));
                view.Later.gameObject.SetActive(state==DailyStepState.Locked);view.Lock.gameObject.SetActive(state==DailyStepState.Locked);
                view.Check.gameObject.SetActive(state==DailyStepState.Claimed);
                view.StopCheck?.gameObject.SetActive(state==DailyStepState.Claimed);
                view.StopStar?.gameObject.SetActive(state==DailyStepState.Ready);
                view.StopKnob?.gameObject.SetActive(state==DailyStepState.Locked);
            }
            if(_fill!=null)
            {
                Box? fill=DailyRewardCard.TrackFill(_regions,_daily.ClaimedToday);
                _fill.gameObject.SetActive(fill.HasValue);
                if(fill is Box f)UiKit.PlaceBox(_fill.rectTransform,f,_body);
            }
            (string key,object[] args)=DailyRewardCard.Duration(_daily.MinutesToNextDay);
            _caption.text=Loc.F(DailyRewardCard.CaptionKey(_daily.CanClaim),Loc.F(key,args));_nextRefresh=Time.unscaledTime+1;
        }
        /// <summary>A row's rewards: the coins and amount, the booster and "×N" (step 5 both, step 3 the booster alone).</summary>
        private static void PlaceRewards(RowView view,DailyRewardStep step)
        {
            bool coins=step.Petals>0;
            DailyRowParts parts=DailyRewardCard.Row(view.Box,coins && step.Booster.HasValue);
            view.Coin.gameObject.SetActive(coins);view.Amount.gameObject.SetActive(coins);
            if(coins)
            {
                UiKit.PlaceBox(view.Coin.rectTransform,parts.Coin,parts.Row);UiKit.PlaceBox(view.Amount.rectTransform,parts.Amount,parts.Row);
                view.Amount.text=NumberText.Group(step.Petals);
            }
            bool booster=step.Booster.HasValue;
            view.Booster.gameObject.SetActive(booster);view.BoosterCount.gameObject.SetActive(booster);
            if(booster)
            {
                UiKit.SetBoosterIcon(view.Booster,BoosterUsage.IdOf(step.Booster!.Value),false);
                UiKit.PlaceBox(view.Booster.rectTransform,coins?parts.Icon2:parts.Coin,parts.Row);
                UiKit.PlaceBox(view.BoosterCount.rectTransform,coins?parts.Amount2:parts.Amount,parts.Row);
                view.BoosterCount.text=Loc.F("daily_reward.booster_count",step.Boosters);
            }
        }

        private void ClaimStep(int index)
        {
            if(_pending || _daily==null || !_daily.CanClaim || !_daily.NextStep.HasValue || _claim==null)return;
            DailyRewardStep step=_daily.NextStep.Value;if(step.Number!=index+1)return;
            _pending=true;Refresh();
            _claim(step,paid=>{_pending=false;if(!this)return;if(paid){_claimedStep=step.Number;_claimedAt=Time.unscaledTime;}Refresh();});
        }
        private void Update()
        {
            if(Time.unscaledTime>=_nextRefresh)Refresh();
            if(_claimedStep>0)
            {
                float pop=DailyRewardCard.CheckPop(Time.unscaledTime-_claimedAt);
                RowView view=_rows[_claimedStep-1];view.Check.localScale=Vector3.one*pop;
                if(view.StopCheck!=null)view.StopCheck.localScale=Vector3.one*pop;
            }
        }
    }
}
