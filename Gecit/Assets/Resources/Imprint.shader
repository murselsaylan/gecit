Shader "Gecit/Imprint" {
 SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-40" "RenderType"="Transparent"}
 Pass{
 Blend One SrcAlpha
 ColorMask RGB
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
 float phase=uv.y*69+abs(uv.x)*2.3;
 float ridge=cos(phase);
 float aa=max(.12,.5*fwidth(ridge));
 float groove=smoothstep(.53-aa,.53+aa,ridge)*(1-smoothstep(.018,.061,fwidth(uv.y)));
 float arch=smoothstep(.06,.19,abs(uv.y-.39));
 float pressure=(.63+.37*arch)*(.88+.12*sin(dot(i.p.xz,float2(83,57))));
 float rim=smoothstep(.53,.95,wall)*saturate(uv.x+.28);
 float visibility=exp(-distance(i.p,_WorldSpaceCameraPos)*(.028+.46*_SnowFront.x));
 // Preserve the underlying snow grain and light falling across the tread.
 float occlusion=(.12+.22*depth+.12*groove+.075*grit)*pressure;
 // Scattered skylight keeps overlapping depressions from turning black.
 float weight=fade*visibility;
 float shade=weight*occlusion*(1-rim)*1.28;
 float3 scatter=shade*float3(.135,.186,.25)+weight*rim*.075;
 return half4(scatter,1-shade);
 }
 ENDHLSL
 }
 }
}
