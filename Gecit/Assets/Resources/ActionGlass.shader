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
 float4 _LensState,_WeatherLens,_Readout;
 float hashCam(float2 uv){
 return frac(52.982*.999*frac(dot(uv,float2(.06711056,.00583715))));
 }
 half3 readGlass(float2 uv){return SAMPLE_TEXTURE2D_X_LOD(_BlitTexture,sampler_LinearClamp,uv,0).rgb;}
 half4 capture(Varyings i):SV_Target{
 float2 uv=i.texcoord;
 float2 p=2*uv-1;
 float k=_LensState.x;
 // Inverse radial projection with an additional lateral squeeze outside the central region.
 float2 q=p*p;
 float r=.65*q.x+.35*q.y;
 float2 lens=p*(.753+.149*r+.078*r*r);
 lens.x*=1+.134*q.x*(1-q.y);
 lens.y*=1+.023*q.y*(1-q.x);
 p=lerp(p,lens,k);
 p.x+=_LensState.y*p.y*(1-q.x);
 float t=_WeatherLens.x;
 float wet=_WeatherLens.y;
 float2 tile=uv*float2(8,5);
 float2 id=floor(tile);
 float seed=hashCam(id);
 float life=frac(t*(.069+.052*seed)+seed*21);
 float2 drop=frac(tile)-float2(.25+.51*frac(seed*47),.68-.36*life);
 drop.y*=.89-.21*life;
 float dew=(1-smoothstep(.013,.085+.063*seed,length(drop)))*smoothstep(.75,.94,seed)*wet*smoothstep(0,.08,life)*(1-smoothstep(.58,.98,life));
 p+=drop*dew*.128*k;
 p.y-=_Readout.y*.000042*p.y*(1-q.y);
 float dirtSeed=hashCam(floor(uv*float2(91,52)));
 float speck=length(frac(uv*float2(91,52))-.5);
 float glassMask=1-k*.17*smoothstep(.982,1,dirtSeed)*(1-smoothstep(.019,.15,speck));
 dew*=1+.25*sin(t*.46+uv.y*8);
 float fog=_WeatherLens.z*smoothstep(.27,1,-p.y)*(1-.81*q.x);
 float frost=smoothstep(.71,1.07,r+.055*sin(28*p.x+9*sin(p.y*12)))*wet;
 uv=.5+.5*p;
 float2 px=_BlitTexture_TexelSize.xy;
 half3 rgb=readGlass(uv)*glassMask;
 half3 neigh=(readGlass(uv+float2(px.x,0))+readGlass(uv-float2(px.x,0))+readGlass(uv+float2(0,px.y))+readGlass(uv-float2(0,px.y)))*.25;
 float2 trail=float2(_Readout.x,-_Readout.y+_Readout.w*13)*.000023*(1+.68*r)*_Readout.z;
 rgb=lerp(rgb,.5*(readGlass(uv-trail)+readGlass(uv-.46*trail)),.53*saturate(_LensState.w+abs(_Readout.w)*.26));
 float lum=dot(rgb,float3(.213,.715,.072));
 float sharpen=.38*smoothstep(.1,.52,lum)-.56*r*r;
 rgb+=clamp(rgb-neigh,-.065,.065)*sharpen*k;
 float mist=pow(saturate(_LensState.z),9)*(.035+.038*r);
 rgb+=mist*float3(1,.938,.814)*k;
 rgb*=1-.105*k*r*r;
 float3 soft=readGlass(uv+px*float2(3,-2))+readGlass(uv-px*float2(3,-2));
 rgb+=max(0,soft*.5-.81)*.081*k;
 float scatter=smoothstep(.35,1.,r)*k;
 rgb.r=lerp(rgb.r,readGlass(uv+p*px*.76).r,scatter*.54);
 rgb.b=lerp(rgb.b,readGlass(uv-p*px*.7).b,scatter*.47);
 rgb=lerp(rgb,soft*.5,k*saturate(dew+fog*.41+frost*.7));
 float grain=hashCam(floor((i.texcoord*_ScreenParams.xy))+floor(t*30)*float2(17,41))-.5;
 float codec=hashCam(floor((i.texcoord*_ScreenParams.xy)/8)+floor(t*10))-.5;
 float ice=hashCam(floor(uv*float2(530,300)));
 rgb+=k*(grain*(.006+.020*saturate(1-lum*1.4))+codec*(.003+.014*_LensState.w));
 rgb=lerp(rgb,float3(.85,.89,.91),k*saturate(.21*fog+frost*(.15+.27*ice)+.09*dew));
 rgb+=k*((rgb-.49)*.083+.009);
 // Compress the blue cast in reflected daylight while retaining cool occluded snow.
 float neutral=dot(rgb,float3(.22,.71,.07));
 float snowLight=smoothstep(.17,.77,neutral);
 float cast=saturate((rgb.b-rgb.r)*5+.12);
 rgb=lerp(rgb,neutral.xxx,cast*(.22+.33*snowLight));
 rgb*=lerp(float3(.966,.992,1),float3(1.029,1.008,.98),snowLight);
 rgb=max(0,(rgb-.47)*1.074+.47);
 float3 high=max(rgb-.82,0);
 rgb=min(.82,rgb)+.18*(1-exp(-high*6.25));
 return half4(rgb,1);
 }
 ENDHLSL
 }
 }
}
