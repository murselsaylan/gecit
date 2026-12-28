Shader "Gecit/ActionGlass" {
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline"}
 Pass{
 ZTest Always ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma vertex Vert
 #pragma fragment capture
 #pragma target 3.5
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
 float4 _LensState;
 half3 readGlass(float2 uv){return SAMPLE_TEXTURE2D_X_LOD(_BlitTexture,sampler_LinearClamp,uv,0).rgb;}
 half4 capture(Varyings i):SV_Target{
 float2 uv=i.texcoord;
 float2 p=2*uv-1;
 float k=_LensState.x;
 // Inverse radial projection with an additional lateral squeeze outside the central region.
 float2 q=p*p;
 float r=.65*q.x+.35*q.y;
 float2 lens=p*(.667+.195*r+.129*r*r);
 lens.x*=1+.13*q.x*(1-q.y);
 lens.y*=1+.134*q.y*(1-q.x);
 p=lerp(p,lens,k);
 p.x+=_LensState.y*p.y*(1-q.x);
 float2 drop=(p-float2(.673,-.384))*float2(1.74,1);
 float dew=1-smoothstep(.006,.031,length(drop));
 p+=drop*dew*.29*k;
 uv=.5+.5*p;
 float2 px=_BlitTexture_TexelSize.xy;
 half3 rgb=readGlass(uv);
 half3 neigh=(readGlass(uv+float2(px.x,0))+readGlass(uv-float2(px.x,0))+readGlass(uv+float2(0,px.y))+readGlass(uv-float2(0,px.y)))*.25;
 float2 trail=float2(_LensState.y*.71,px.y*1.5*_LensState.w)*(1+r);
 rgb=lerp(rgb,.5*(readGlass(uv-trail)+readGlass(uv-.46*trail)),.37*_LensState.w);
 float lum=dot(rgb,float3(.213,.715,.072));
 float sharpen=.57*smoothstep(.1,.52,lum)-.88*r*r;
 rgb+=clamp(rgb-neigh,-.065,.065)*sharpen*k;
 float mist=pow(saturate(_LensState.z),9)*(.035+.038*r);
 rgb+=mist*float3(1,.938,.814)*k;
 rgb*=1-.162*k*r*r;
 float3 soft=readGlass(uv+px*float2(3,-2))+readGlass(uv-px*float2(3,-2));
 rgb+=max(0,soft*.5-.81)*.081*k;
 float scatter=smoothstep(.35,1.,r)*k;
 rgb.r=lerp(rgb.r,readGlass(uv+p*px*.76).r,scatter*.54);
 rgb.b=lerp(rgb.b,readGlass(uv-p*px*.7).b,scatter*.47);
 float3 high=max(rgb-.82,0);
 rgb=min(.82,rgb)+.18*(1-exp(-high*6.42));
 return half4(rgb,1);
 }
 ENDHLSL
 }
 }
}
