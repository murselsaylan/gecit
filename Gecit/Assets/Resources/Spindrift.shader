Shader "Gecit/Spindrift" {
Properties { _PassFloor("Snow surface",2D)="black"{} _Noise("Powder",2D)="gray"{} _Gust("Wind",Float)=.5 }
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
 TEXTURE2D(_PassFloor);SAMPLER(sampler_PassFloor);
 TEXTURE2D(_Noise);SAMPLER(sampler_Noise);
 TEXTURE2D(_WindMap);SAMPLER(sampler_WindMap);float3 _Flow;float4 _Backdrift;
 float _Gust,_DriftTime;
 float4 _SnowFront;
 struct V{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float2 uv:TEXCOORD1;};
 V vert(float3 p:POSITION,float2 uv:TEXCOORD0){
 V o;o.p=TransformObjectToWorld(p);o.uv=uv;
 float3 field=SAMPLE_TEXTURE2D_LOD(_WindMap,sampler_WindMap,(p.xz+float2(160.5,100.5))/float2(360,1300),0).rgb;
 float wake=lerp(field.g,field.r,saturate(.5+.5*_Flow.x));
 float swirl=sin(p.z*1.82+p.x*1.17-_DriftTime*3.4);
 o.p.x+=uv.y*field.b*.54*swirl;
 o.p.y+=uv.y*field.b*.34*cos(p.z*1.82+p.x*1.17-_DriftTime*3.4);
 o.p.z+=field.b*uv.y*.7*sin(_Time.y*2+p.x);
 o.p.y+=uv.y*(field.b*(.87+.54*sin(_Time.y*3+p.z))-.34*wake);
 o.p.y+=uv.y*.1*sin(_Time.y*.78+p.x*1.5);
 o.clip=TransformWorldToHClip(o.p);return o;}
 half4 frag(V i):SV_Target{
 float d=distance(_WorldSpaceCameraPos,i.p);
 float2 q=float2((i.p.x-_DriftTime*3.8)*.053,i.p.z*.19+i.uv.y*.038);
 float eddy=(1-smoothstep(2,6,length(i.p.xz-_Backdrift.xy)))*_Backdrift.w;
 q.x+=eddy*_Backdrift.z*.38;
 float a=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,q).r;
 float b=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,q*3.7-float2(.24*_DriftTime,0)).r;
 float ribbon=saturate(.52+.48*sin(q.y*4.2+1.9*a+q.x*1.7));
 // Hide the paper-thin ribbon when it turns edge-on to the lens.
 float3 plane=cross(ddy(i.p),ddx(i.p));
 float facing=abs(dot(plane,_WorldSpaceCameraPos-i.p))/max(1e-9,length(plane)*d);
 float feather=smoothstep(.075,.31,facing)*smoothstep(0,.18,i.uv.y);
 // Fade against the actual wind-sculpted snow after the gust displaces the veil.
 float2 margin=min(i.p.xz-float2(-15,0),float2(18,200)-i.p.xz);
 float inside=smoothstep(0,1,min(margin.x,margin.y));
 if(inside>0){
 float2 texel=(i.p.xz+float2(15,0))*4+.5;
 float ground=SAMPLE_TEXTURE2D_LOD(_PassFloor,sampler_PassFloor,texel/float2(133,801),0).r;
 feather*=lerp(1,smoothstep(0,.065+.135*b,i.p.y-ground),inside);
 }
 float w=feather*sin(i.uv.x*3.14159)*pow(saturate(1-i.uv.y),2);
 float bank=saturate(.44+.36*sin(q.x*6+i.p.z)+.24*sin(q.x*8.6));
 float alpha=saturate((a+b-.986)*4.3)*bank*w*smoothstep(1,5,d)*(1-smoothstep(32,73,d));
 float3 field=SAMPLE_TEXTURE2D(_WindMap,sampler_WindMap,(i.p.xz+float2(160.5,100.5))/float2(360,1300)).rgb;
 float wake=lerp(field.g,field.r,saturate(.5+.5*_Flow.x));
 // Ground spray behind the whiteout must lose contrast with optical depth.
 alpha*=exp(-max(0,d-1.16)*_SnowFront.x*.4);
 return half4(.90,.95,1,alpha*(.32+_Gust)*(.53+.8*ribbon)*(.86+field.b)*(1-.91*wake));}
 ENDHLSL
 }
}}
