Shader "Gecit/LooseSnow"{
 SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+1" "RenderType"="Transparent"}
 Pass{
 ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct O {float4 p:SV_POSITION;float2 uv:TEXCOORD0;float alpha:TEXCOORD1;};
 O vert(float3 p:POSITION,uint index:SV_VertexID){
 O o;float3 world=TransformObjectToWorld(p);float d=distance(_WorldSpaceCameraPos,world);
 float vapour=1-smoothstep(1,1.5,d);
 uint k=index%3;
 o.uv=k==0?float2(-1,-.6):k==1?float2(0,1.2):float2(1,-.6);
 o.p=TransformWorldToHClip(world);
 o.p.xy+=vapour*float2(.062,.094)*o.uv*o.p.w;
 o.alpha=lerp(.56,.011,vapour)*smoothstep(.31,.47,d)*(1-smoothstep(17,26,d))*lerp(1,1-smoothstep(.63,.98,d),vapour);
 return o;}
 half4 frag(O i):SV_Target{
 return half4(.92,.97,1,exp(-dot(i.uv,i.uv)*6)*i.alpha);}
 ENDHLSL
 }
 }
}

