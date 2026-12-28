Shader "Gecit/ColdAir"{
 SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+12" "RenderType"="Transparent"}
 Pass{
 ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct O {float4 p:SV_POSITION;float2 uv:TEXCOORD0;float4 phase:TEXCOORD1;};
 O vert(float3 p:POSITION,float2 uv:TEXCOORD0,float4 c:COLOR){
 O o;o.p=TransformObjectToHClip(p);o.uv=uv;o.phase=c;return o;}
 half4 frag(O i):SV_Target{
 float2 q=i.uv;
 float a=i.phase.x*19+i.phase.y*4;
 q+=.094*sin(q.yx*6+a)+.043*sin(q.yx*13-a);
 float density=saturate(1-dot(q,q));
 return half4(.89,.94,.99,i.phase.a*density*density*(.76+.19*sin(q.x*9+sin(q.y*7)+a)));
 }
 ENDHLSL
 }
 }
}
