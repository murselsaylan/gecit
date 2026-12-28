Shader "Pass/Alpine" {
Properties { _BaseColor("Color",Color)=(1,1,1,1) _Mode("Style",Float)=0 _Cull("Cull",Float)=0 }
SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass{
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 float4 _BaseColor;
 float _Mode;
 struct O{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;};
 O vert(float3 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0){
 O o;o.p=TransformObjectToWorld(p);o.n=TransformObjectToWorldNormal(n);o.uv=uv;
 if(_Mode==3)o.p.x+=uv.x*uv.x*(.085+.06*sin(_Time.y*3+p.y*4+uv.y*27)+.055*sin(7*_Time.y+uv.y*63))*(uv.y<.08?-1:1);
 o.clip=TransformWorldToHClip(o.p);return o;}
 float hash(float2 p){float3 t=frac(p.xyx*.1031);t+=dot(t,t.yzx+33.33);return frac((t.x+t.y)*t.z);}
 float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
 half4 frag(O i):SV_Target{
 float3 n=normalize(i.n),v=_WorldSpaceCameraPos-i.p;float d=length(v);v/=d;
 float3 col=_BaseColor.rgb;float2 q=i.p.xz+i.p.y*float2(.67,1.24);
 float3 haze=float3(.56,.718,.89);
 if(_Mode==4){
 float t=saturate(-v.y);float3 c=lerp(haze,float3(.034,.19,.43),pow(t,.45));
 float2 s=v.xz/(t+.04);float cloud=noise(s*4)*.6+noise(s*12)*.26+noise(s*33)*.14;
 return half4(lerp(c,1,smoothstep(.59,.86,cloud)*saturate(5*t)*.58),1);}
 float grain=noise(q*5)*.22+noise(q*.75)*.38+noise(q*.17)*.4;
 if(_Mode==1||_Mode==7){
 float snow=smoothstep(.32,.64,n.y+.48*(grain-.5));
 float rip=noise(q*float2(1,9)+grain*4);
 col=lerp(float3(.064,.072,.09)*(.4+grain),col*(.727+.164*grain+.082*rip+.026*hash(floor(q*220))),snow);
 n.xz+=(rip-.5)*.073;
 if(i.uv.x>.5)col*=float3(.54,.75,.94);}
 if(_Mode==2){
 float strata=noise(float2(q.x*.7,i.p.y*4+i.p.z*.92+grain*3));
 float fault=noise(q*14+strata)+.44*noise(q*41);
 float sediment=abs(frac(i.p.y*2.1+i.p.x*.45+grain*2.3+fault*.12)-.5);
 col=lerp(col*(.18+grain*grain*1.6+strata*.5)*(.46+.67*fault)*(.4+.6*smoothstep(0,.095,sediment)),float3(.82,.86,.9),smoothstep(.66,.98,n.y+grain*.25+.14*fault));}
 Light l=GetMainLight(TransformWorldToShadowCoord(i.p));
 float nd=saturate(dot(n,l.direction));float3 amb=float3(.286,.39,.54)*(.68+.32*n.y);
 if(_Mode==3){nd=.45+.49*abs(dot(n,l.direction));col*=.69+.22*i.uv.x+.19*i.uv.y;}
 if(_Mode==6)col*=lerp(float3(1,1,1),float3(.21,.04,.04),i.uv.x);
 float3 c=col*(amb+l.color*nd*l.shadowAttenuation*.79);
 if(_Mode==5||i.uv.x>.5&&_Mode==1)c+=pow(saturate(dot(normalize(l.direction+v),n)),75)*.65;
 return half4(lerp(c,haze,1-exp(-d*.00047)),1);}
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
}}



