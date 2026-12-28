Shader "Gecit/Wake"{
 SubShader{
 Tags{"Queue"="Transparent+6" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent"}
 Pass{
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma target 4.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float4 _Puff[12],_Launch[12]; float _Now;
 struct O{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float a:TEXCOORD1;};
 O vert(float3 s:POSITION,float2 uv:TEXCOORD0,uint id:SV_VertexID){
  O o;uint k=id/384;
  float4 center=_Puff[k],launch=_Launch[k];
  float t=max(0,_Now-center.w-.032*s.y);
  float mist=step(.61,s.z);
  float2 side=float2(cos(s.x*6.283),sin(s.x*6.283));
  float3 world=center.xyz;
  world.xz+=side*(.08+t*s.y*launch.y*1.86)+launch.xz*t*(.34+s.z*.53);
  float y=t*((1+3*s.y)*launch.y-4.9*t);
  world.y+=lerp(y,(.22+s.y)*t*launch.y,mist);
  float r=lerp(.005+.018*s.y,.05+.43*t,mist)*(.46+launch.y);
  float3 offset=mul((float3x3)UNITY_MATRIX_I_V,float3(uv*r,0));
  o.p=TransformWorldToHClip(world+offset);o.uv=uv;
  o.a=lerp(.79,.158,mist)*launch.y*saturate(t*25)*(1-smoothstep(.12,.91,t))*lerp(step(0,y),1,mist);
  return o;}
 half4 frag(O i):SV_Target{float f=saturate(1-dot(i.uv,i.uv));return half4(.85,.92,1,f*f*i.a);}
 ENDHLSL
 }
 }
}
