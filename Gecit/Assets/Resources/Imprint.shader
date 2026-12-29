Shader "Gecit/Imprint" {
 SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-40" "RenderType"="Transparent"}
 Pass{
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off
 Offset -1,-1
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float4 _SnowFront;
 struct O{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float2 uv:TEXCOORD1;};
 O vert(float3 p:POSITION,float2 uv:TEXCOORD0){
 O o;o.p=TransformObjectToWorld(p);o.clip=TransformWorldToHClip(o.p);o.uv=uv;return o;}
 half4 frag(O i):SV_Target{
 float2 uv=i.uv;
 float grit=frac(52.982*frac(dot(floor(i.p.xz*280),float2(.06711,.00584))));
 float wall=abs(uv.x)+.096*(grit-.5);
 float fade=(1-smoothstep(.71,1,wall))*smoothstep(0,.085,min(uv.y,1-uv.y));
 float depth=1-smoothstep(.67,.91,wall);
 float groove=smoothstep(.41,.65,cos(uv.y*69+abs(uv.x)*2.3))*(1-smoothstep(.02,.074,fwidth(uv.y)));
 float rim=smoothstep(.53,.95,wall)*saturate(uv.x+.28);
 float visibility=exp(-distance(i.p,_WorldSpaceCameraPos)*(.028+.57*_SnowFront.x));
 return half4(lerp(float3(.153,.235,.31),float3(.88,.926,1),rim),fade*visibility*(.19+.17*depth+.085*groove+.083*grit));
 }
 ENDHLSL
 }
 }
}
