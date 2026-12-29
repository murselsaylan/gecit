Shader "Pass/Alpine" {
Properties { _BaseColor("Color",Color)=(1,1,1,1) _Mode("Style",Float)=0 _Cull("Cull",Float)=0 }
SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 HLSLINCLUDE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 float4 _BaseColor,_Spine,_FloorPlane;float3 _Air,_Trailing;float _Mode,_SnowLoad,_Veil;float4 _SnowFront;
 float3 deform(float3 p,float2 uv){
  float3 w=TransformObjectToWorld(p);
  if(_Mode==3){
   float t=_Time.y, phase=t*5.2-w.y*3.7+uv.y*9.1-uv.x*1.23;
   float gust=.88+.18*sin(phase)+.09*sin(2.6*phase+uv.y*66);
   float tip=uv.x*uv.x;
 gust+=.14*tip*sin(phase*1.84-uv.x*3.7+uv.y*19);
   float3 bend=_Air*(.34*gust+.093*sin(phase*.6)) + _Trailing*(1+.23*sin(phase));
   float volume=lerp(.4,1,smoothstep(0,1.2,_Spine.y+3.56-w.y));
   float floorY=_Spine.y+dot(w.xz-_FloorPlane.xy,_FloorPlane.zw);
   float freedom=smoothstep(.025,.67,w.y-floorY);
   volume*=lerp(.08,1,freedom);
   w.xz+=bend.xz*tip*volume;
   w.y+=tip*volume*(.32*dot(bend,bend)+.038*sin(phase+3*uv.y)*length(_Air));
   if(_Spine.w>.5){
    floorY=_Spine.y+dot(w.xz-_FloorPlane.xy,_FloorPlane.zw);
    w.y=max(w.y,floorY-.054-.031*uv.y);
   }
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
  float height=i.p.y-_Spine.y-dot(i.p.xz-_FloorPlane.xy,_FloorPlane.zw);
  float occlusion=lerp(.36,1,smoothstep(-.06,.69,height));
  float3 bounce=float3(.214,.269,.361)*(.93+.13*n.y);
  float3 key=float3(1,.926,.834)*visibility;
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
   float softness=smoothstep(.35,.99,i.uv.x);
   float scatter=pow(saturate(dot(-tuft,L)),2)*softness;
   lit+=float3(.102,.136,.173)*edge*(.21+.69*visibility);
   lit+=float3(.19,.151,.096)*visibility*scatter*edge;
   lit*=lerp(float3(.81,.84,.87),float3(1,.989,.975),smoothstep(.03,.83,height));
  }
  if(_Mode==6){
   float groove=sin(i.local.x*730+i.local.y*20+sin(i.local.z*65)*2)*.034+sin(i.local.x*460+i.local.y*12)*.039;
   float ridge=abs(i.local.x)+.001;
   float scuff=sin(360*i.local.z+i.local.x*143+sin(i.local.x*114))*.021;
   lit*=.82+(groove+scuff)*saturate(1-d*.12);
   lit*=1-.23*smoothstep(.07,.105,ridge);
   lit+=float3(.09,.072,.043)*exp(-ridge*58)*saturate(n.y+.21)*visibility;
   lit+=.08*pow(saturate(dot(n,h)),23)*visibility;
  }
  if(_Mode==0&&col.r>.65){
   float fleck=sin(i.local.x*620+sin(52*i.local.y)+sin(112*i.local.z))*.062;
   lit*=.79+fleck*saturate(1-d*.1)+.09*sin(i.local.x*520+sin(52*i.local.y)+i.local.z*420);
  }
  if(_Mode==5){
   float fresnel=pow(1-saturate(dot(n,v)),4);
   lit+=float3(.38,.51,.63)*(.36*fresnel+.24*pow(saturate(reflect(-v,n).y),7))+pow(saturate(dot(n,h)),130)*.75;
  }
  lit*=occlusion;
  if(_Mode==3){
   float clump=sin(i.local.x*42+sin(i.local.y*6)*1.4+i.local.z*31);
   lit*=lerp(.74,1.,smoothstep(.01,.63,i.uv.x))*(.98+.02*sin(i.uv.y*526+i.uv.x*5));
     lit*=.93+.085*clump+.055*sin(i.uv.y*246.);
   lit*=lerp(float3(.86,.82,.77),float3(1.,1.,1.),smoothstep(.12,.77,i.uv.x));
  }
  if(_Mode==6){
   float seam=abs(i.local.z+.014+.006*sin(i.local.y*6));
   lit*=1-.53*(1-smoothstep(.001,.005,seam));
   lit*=1-.58*exp(-pow(abs(i.local.y-.13)*30,2)-pow(abs(i.local.z-.023)*111,2));
  }
  float haze=1-exp(-d*(.0009+.00148*_SnowLoad)-max(0,d-21)*.00154);

  float watch=smoothstep(13,37,d)*(1-smoothstep(70,110,d));
  float squall=.5+.5*sin(_Time.y*1.23+i.p.x*.24+i.p.y*.58+i.p.z*.23);
  float density=_Veil*lerp(1,.46+.24*squall,watch);
  if(_Mode==3)lit*=1-.18*watch;
  lit*=1-.17*watch;
  lit=lerp(lit,float3(.57,.657,.748),1-exp(-max(0,d-3)*.074*density));
  lit=lerp(lit,float3(.536,.65,.753),haze);
  c=sqrt(min(.79,lit)+.21*(1-exp(-max(0,lit-.79)*4.76)));
 }
 if(_Spine.w<=.5 && d>3){
 float billow=.5+.5*sin(i.p.z*.084+sin(i.p.x*.28+_Time.y*.37)+_Time.y*.63);
 float falloff=1-exp(-max(0,d-3)*_Veil*(.049+.023*billow));
 c=lerp(c,float3(.755,.811,.858),falloff);
 }
 c=lerp(c,float3(.755,.811,.858),1-exp(-max(0,d-1.16)*.46*_SnowFront.x));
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
