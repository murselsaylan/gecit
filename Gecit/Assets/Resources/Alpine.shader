Shader "Pass/Alpine" {
Properties { _BaseColor("Color",Color)=(1,1,1,1) _Mode("Style",Float)=0 _Cull("Cull",Float)=0 }
SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 HLSLINCLUDE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 float4 _BaseColor,_Spine;float3 _Air,_Trailing;float _Mode,_SnowLoad;
 float3 deform(float3 p,float2 uv){
  float3 w=TransformObjectToWorld(p);
  if(_Mode==3){
   float t=_Time.y, phase=t*5.2-w.y*3.7+uv.y*9.1-uv.x*1.23;
   float gust=.88+.18*sin(phase)+.09*sin(2.6*phase+uv.y*66);
   float tip=uv.x*uv.x;
   float3 bend=_Air*(.34*gust+.093*sin(phase*.6)) + _Trailing*(1+.23*sin(phase));
   float volume=lerp(.4,1,smoothstep(0,1.2,_Spine.y+3.56-w.y));
   w.xz+=bend.xz*tip*volume;
   w.y+=tip*volume*(.32*dot(bend,bend)+.038*sin(phase+3*uv.y)*length(_Air));
  }
  return w;
 }
 ENDHLSL
 Pass{
 Cull Off
 HLSLPROGRAM
 #pragma target 3.5
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 struct O{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;float3 local:TEXCOORD3;};
 O vert(float3 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0){
 O o;o.local=p;o.p=deform(p,uv);o.n=TransformObjectToWorldNormal(n);o.uv=uv;
 o.clip=TransformWorldToHClip(o.p);return o;}
 half4 frag(O i):SV_Target{
 float3 n=normalize(i.n),v=_WorldSpaceCameraPos-i.p;float d=max(.001,length(v));v/=d;
 float3 col=_BaseColor.rgb;
 Light l=GetMainLight(TransformWorldToShadowCoord(i.p));
 float3 L=l.direction;float visibility=l.shadowAttenuation;
 float3 h=normalize(L+v);
 float nd=saturate(dot(n,L));
 float3 amb=float3(.286,.39,.54)*(.68+.32*n.y);
 if(_Mode==6)col*=lerp(float3(1,1,1),float3(.21,.04,.04),i.uv.x);
 float3 c=col*(amb+l.color*nd*visibility*.79);
 if(_Mode==0){
  float wear=frac(sin(dot(floor(i.local*221),float3(12.12,79.35,6.77)))*43758.54);
  float brushing=sin(i.local.x*1711+i.local.y*891+sin(i.local.z*45));
  c*=.93+(.12*wear+.037*brushing)*saturate(1-d*.1);
  c+=.087*pow(saturate(dot(n,h)),21)*visibility+.052*pow(1-saturate(abs(dot(n,v))),4);
  c+=.048*col;
 }
 if(_Mode==5)c+=pow(saturate(dot(h,n)),75)*.5;
 if(_Spine.w>.5){
  float height=i.p.y-_Spine.y;
  float occlusion=lerp(.55,1,smoothstep(-.1,.84,height));
  float3 bounce=float3(.146,.209,.308)*(.95+.11*n.y);
  float3 key=float3(1,.902,.757)*visibility;
  float3 lit=col*col*(bounce+key*nd*.91);
  if(_Mode==3){
   float3 radial=normalize(float3(i.p.x-_Spine.x,.085,i.p.z-_Spine.z));
   float3 facing=n*(dot(n,v)<0?-1:1);
   float3 tuft=normalize(facing*.36+radial*.64);
   float wrap=saturate((dot(tuft,L)+.39)/1.39);
   float back=pow(saturate(dot(-v,L)),4);
   float edge=pow(1-abs(dot(tuft,v)),3);
   float sheen=pow(saturate(1-abs(dot(normalize(float3(.11*_Air.x,-1,.05)),h))),7);
   float fibers=(.62+.38*i.uv.y)*lerp(.61,1.09,sqrt(i.uv.x));
   float streak=sin(i.uv.y*675+12*i.uv.x+1.2*sin(i.uv.x*9+i.uv.y*122));
   float strand=.5+.5*sin(i.uv.y*1311+sin(i.uv.x*14)*3.8);
   fibers*=.94+.065*streak+.12*(strand-.5)*saturate(1-d*.09);
   bounce*=lerp(.77,1.08,smoothstep(.05,.87,i.uv.x));
   lit=col*col*fibers*(bounce+key*(wrap*.92+.27*back+.086*sheen));
   lit+=float3(.094,.128,.16)*edge*(.27+.69*visibility);
  }
  if(_Mode==6){
   float groove=sin(i.local.x*730+i.local.y*20+sin(i.local.z*65)*2)*.034+sin(i.local.x*460+i.local.y*12)*.039;
   lit*=.90+groove*saturate(1-d*.12);
   lit+=.08*pow(saturate(dot(n,h)),23)*visibility;
  }
  if(_Mode==0&&col.r>.65){
   float fleck=sin(i.local.x*620+sin(52*i.local.y)+sin(112*i.local.z))*.062;
   lit*=.87+fleck*saturate(1-d*.1);
  }
  if(_Mode==5){
   float fresnel=pow(1-saturate(dot(n,v)),4);
   lit+=float3(.38,.51,.63)*(.36*fresnel+.24*pow(saturate(reflect(-v,n).y),7))+pow(saturate(dot(n,h)),130)*.75;
  }
  lit*=occlusion;
  float haze=1-exp(-d*(.00085+.0017*_SnowLoad));
  lit=lerp(lit,float3(.536,.65,.753),haze);
  c=sqrt(min(.79,lit)+.21*(1-exp(-max(0,lit-.79)*4.76)));
 }
 return half4(c,1);}
 ENDHLSL
 }
 Pass{
 Name "ShadowCaster"
 Tags{"LightMode"="ShadowCaster"}
 Cull Off ZWrite On ColorMask 0
 HLSLPROGRAM
 #pragma vertex cast
 #pragma fragment depthOnly
 float3 _LightDirection;
 float4 cast(float3 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0):SV_POSITION{
  float3 w=deform(p,uv);
  float3 normal=TransformObjectToWorldNormal(n);
  return TransformWorldToHClip(ApplyShadowBias(w,normal,_LightDirection));
 }
 half4 depthOnly():SV_Target{return 0;}
 ENDHLSL
 }
}}
