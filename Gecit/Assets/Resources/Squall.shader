Shader "Gecit/Squall" {
 Properties{_Travel("Wind",Float)=0}
 SubShader{
 Tags{"Queue"="Transparent+8" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent"}
 Pass {
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma target 3.5
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_WindMap);SAMPLER(sampler_WindMap);float3 _Flow;
 float _Veil,_Travel,_SnowLoad;float4 _Disturbance;
 struct O{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float alpha:TEXCOORD1;half skyMix:TEXCOORD2;};
 O vert(float3 seed:POSITION,float2 uv:TEXCOORD0,uint id:SV_VertexID){
 O o;
 float3 box=float3(42,15,42);
 float time=_Time.y;
 float s=frac(seed.y*347.8);
 float wisp=step(64400.0,(float)id);
 float swirl=time*2.5+seed.x*37;
 float3 center=seed*box+float3(_Travel*(.66+.41*s),-time*(.93+1.72*s)+.4*sin(swirl),.92*cos(swirl*.48)+.164*_Travel);
 center.y+=_Disturbance.z*(_Disturbance.w*1.34+.39*sin(swirl));
 float3 rel=(frac((center-_WorldSpaceCameraPos)/box+.5)-.5)*box;
 float3 field=SAMPLE_TEXTURE2D_LOD(_WindMap,sampler_WindMap,(rel.xz+_WorldSpaceCameraPos.xz+float2(160.5,100.5))/float2(360,1300),0).rgb;
 float wake=lerp(field.g,field.r,saturate(.5+.5*_Flow.x))*(1-smoothstep(1,6,rel.y));
 rel.y+=field.b*.96*sin(swirl);
 rel.z+=field.b*.86*cos(swirl);
 float d=length(rel);
 float3 drift=normalize(float3(_Flow.x,-.14-.14*s+.085*cos(swirl)+.63*field.b,.1));
 float3 wide=normalize(cross(drift,rel)+.000001);
 float closeFlake=(1-smoothstep(.22,1.9,d))*(1-wisp);
 float scale=lerp(.44,1.1,s)*(1+closeFlake*1.67);
 float3 p=_WorldSpaceCameraPos+rel+scale*(drift*uv.x*lerp(.019+.039*s,4.6,wisp)+wide*uv.y*lerp(.005+.005*s,1.52,wisp));
 o.p=TransformWorldToHClip(p);o.uv=uv;
 o.alpha=lerp(.63,.105,wisp)*_SnowLoad*smoothstep(.19,1.94,d)*(1-.72*closeFlake)*(1-smoothstep(12,21,d))*(1-smoothstep(5.8,7.45,abs(rel.y)));
 // Large snow sheets crossing the lens can brighten the entire frame in a few ticks.
 // Keep the full sheet beyond its own half-length and retain close individual flakes.
 // Elevated drifting powder is backlit against the overcast sky.
 o.skyMix=wisp*smoothstep(.02,.34,rel.y/max(d,.001));
 o.alpha*=lerp(1,smoothstep(.55,1.28,d/(4.6*scale)),wisp);
 o.alpha*=(1-.82*wake)*(1+_Veil*1.5);
 o.alpha*=.82+.68*pow(saturate(dot(normalize(rel),float3(.71,.438,-.54))),5);
 return o;
 }
 half4 frag(O i):SV_Target{
 float a=saturate(1-dot(i.uv,i.uv));
 half3 tint=lerp(half3(.91,.96,1),half3(.735,.788,.835),i.skyMix);
 return half4(tint,i.alpha*a*a);
 }
 ENDHLSL
 }
 }
}
