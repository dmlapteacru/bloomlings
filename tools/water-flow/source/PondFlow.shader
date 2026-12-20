Shader "Bloomlings/UI/PondFlowV5"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Flow ("Stream and foam", Range(0,1.5)) = 1
        _Ripples ("Pond ripples", Range(0,1.5)) = 0.85
        _Phase ("Loop phase", Range(0,1)) = 0
        _StencilComp ("Stencil comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil operation", Float) = 0
        _StencilWriteMask ("Stencil write mask", Float) = 255
        _StencilReadMask ("Stencil read mask", Float) = 255
        _ColorMask ("Color mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Alpha clip", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "CanUseSpriteAtlas"="False" }
        Stencil {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Cull Off
        Lighting Off
        ZTest [unity_GUIZTestMode]
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            struct InputPond {float4 vertex:POSITION; float4 color:COLOR; float2 uv:TEXCOORD0;};
            struct OutputPond {float4 vertex:SV_POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; float2 local:TEXCOORD1;};
            float4 _ClipRect, _Color, _TextureSampleAdd;
            float _Phase, _Flow, _Ripples;
            sampler2D _MainTex;
            OutputPond vert(InputPond a)
            {
                OutputPond o;
                o.local=a.vertex.xy;
                o.vertex=UnityObjectToClipPos(a.vertex);
                o.color=a.color*_Color;
                o.uv=a.uv;
                return o;
            }

// p is native pond.png pixel space. Y increases downward.
// The clock runs through one turn in six seconds.
float sqr(float a){return a*a;}
float3 wet(float2 p,float3 c,float t,float streamPower,float wavePower){
 float aqua=smoothstep(0.015,0.125,min(c.g-c.r,c.b-c.r));
 float x=p.x;
 float y=p.y;
 if(y<288.0 || y>738.0 || x<191.0 || x>1510.0) return c;
 float value=0.0;
 // Bend the streamlines over the lip. The stream accelerates downwards.
 if(x>374.0 && x<610.0 && y<482.0){
   float v=(y-320.0+(x-457.0)*.154)/151.0;
   float u=(x-454.0-54.0*(1.0-exp(-3.35*max(v,0.0))))/74.0;
   float edge=(1.0-smoothstep(.80,1.02,abs(u)))*smoothstep(-.07,.13,v)*(1.0-smoothstep(.88,1.055,v));
   float travel=1.48*v-.48*v*v;
   float a=travel*11.7-t*12.0;
   float f=u*19.0+sin(2.0*a+u*5.0)*.44+sin(a+u*8.5)*.78;
   float stripe=.5+.5*cos(f);
   float glint=.5+.5*sin(a+2.1*sin(8.0*u)+.44*sin(f));
   float fine=.5+.5*cos(2.05*f+3.0*u+sin(1.6*travel*11.7-t*19.0));
   float shimmer=.5+.5*sin(18.8*travel-t*17.0+2.3*sin(u*14.6));
   value+=streamPower*edge*(.47*sqr(stripe)*sqr(glint)+.24*sqr(fine)*sqr(shimmer)+.092*glint-.095);
 }
 if(y>365.0){
   float dx=x-508.0;
   float dy=y-461.0+.128*dx;
   float impact=1.0-smoothstep(.12,1.15,sqr(dx/115.0)+sqr(dy/24.0));
   if(impact>0.0){
     float bubbles=sin(x*.237+t*9.0+sin(y*.47-t*17.0))*cos(y*.41+t*12.0+sin(x*.12+t*6.0));
     value+=streamPower*impact*(.16+.22*bubbles);
   }
   if(aqua>0.0){
     float r=length(float2(dx,(y-458.0+.078*dx)*4.8));
     float ripple=cos(.075*r-6.0*t+.37*sin(.05*dx+t*2.0));
     float band=smoothstep(80.0,122.0,r)*(1.0-smoothstep(122.0,414.0,r))*smoothstep(442.0,477.0,y);
     float lobe=.70+.30*sin(.029*x+t*3.0);
     value+=wavePower*band*lobe*(.23*smoothstep(.79,1.0,ripple)-.048*smoothstep(.26,1.0,-ripple));
     float s=sin(y*.129+sin(x*.026+t*2.0)*1.36-t*3.0);
     float q=sin(y*.062-x*.018+t*2.0+sin(.023*x-3.0*t));
     float pool=smoothstep(394.0,515.0,y)*(1.0-smoothstep(664.0,730.0,y));
     value+=wavePower*pool*(.087*smoothstep(1.58,2.0,s+q)+.012*q);
   }
 }
 // Shade only water. The original silhouette and UVs remain unchanged.
 value*=aqua;
 float3 bright=lerp(c,float3(.86,1.0,1.0),max(0.0,value));
 return bright*(1.0+min(0.0,value));
}


            float4 frag(OutputPond i):SV_Target
            {
                float4 c=tex2D(_MainTex,i.uv)+_TextureSampleAdd;
                float2 p=float2(i.uv.x,1.0-i.uv.y)*float2(1678.0,839.0);
                if(c.a>0.01 && p.y>=288.0 && p.y<=738.0 && p.x>=191.0 && p.x<=1510.0)
                {
                    float3 original=c.rgb;
                    #ifndef UNITY_COLORSPACE_GAMMA
                    original=LinearToGammaSpace(original);
                    #endif
                    if(min(original.g,original.b)>original.r+0.015)
                    {
                        float3 water=wet(p,original,_Phase*6.28318530718,_Flow,_Ripples);
                        #ifndef UNITY_COLORSPACE_GAMMA
                        water=GammaToLinearSpace(water);
                        #endif
                        c.rgb=water;
                    }
                }
                c*=i.color;
                #ifdef UNITY_UI_CLIP_RECT
                c.a*=UnityGet2DClipping(i.local,_ClipRect);
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                clip(c.a-0.001);
                #endif
                return c;
            }
            ENDCG
        }
    }
}
