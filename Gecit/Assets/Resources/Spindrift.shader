Shader "Gecit/Spindrift" {
Properties { _Noise("Powder",2D)="gray"{} _Gust("Wind",Float)=.5 }
SubShader {
 Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
 Pass{
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_Noise);SAMPLER(sampler_Noise);
 float _Gust,_DriftTime;
 struct V{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float2 uv:TEXCOORD1;};
 V vert(float3 p:POSITION,float2 uv:TEXCOORD0){
 V o;o.p=TransformObjectToWorld(p);o.uv=uv;
 o.p.y+=uv.y*.1*sin(_Time.y*.78+p.x*1.5);
 o.clip=TransformWorldToHClip(o.p);return o;}
 half4 frag(V i):SV_Target{
 float d=distance(_WorldSpaceCameraPos,i.p);
 float2 q=float2((i.p.x-_DriftTime*3.8)*.053,i.p.z*.19+i.uv.y*.038);
 float a=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,q).r;
 float b=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,q*3.7-float2(.24*_DriftTime,0)).r;
 float w=sin(i.uv.x*3.14159)*pow(saturate(1-i.uv.y),2);
 float bank=saturate(.44+.36*sin(q.x*6+i.p.z)+.24*sin(q.x*8.6));
 float alpha=saturate((a+b-1.025)*5)*bank*w*smoothstep(1,5,d)*(1-smoothstep(32,73,d));
 return half4(.90,.95,1,alpha*(.15+_Gust)*.72);}
 ENDHLSL
 }
}}


