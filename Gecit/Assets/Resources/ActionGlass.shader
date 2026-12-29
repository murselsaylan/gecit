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
 float4 _Mount;
 float _ExposureEV,_NarrowView;
 float4 _LensState,_WeatherLens,_Readout;
 float hashCam(float2 uv){
 return frac(52.982*.999*frac(dot(uv,float2(.06711056,.00583715))));
 }
 // Continuous frost on the cover glass, independent of the image remap.
 float frostGrain(float2 p){
 float2 cell=floor(p),f=frac(p);
 f=f*f*(3-2*f);
 float4 x=cell.x+float4(0,1,0,1),y=cell.y+float4(0,0,1,1);
 float4 h=frac(x*.1031+y*.11369);
 h*=h+33.33;
 h=frac(h*(h+19.19));
 return lerp(lerp(h.x,h.y,f.x),lerp(h.z,h.w,f.x),f.y);
 }
 half3 readGlass(float2 uv){return SAMPLE_TEXTURE2D_X_LOD(_BlitTexture,sampler_LinearClamp,uv,0).rgb;}
 half4 capture(Varyings i):SV_Target{
 float2 uv=i.texcoord;
 // Retain rectilinear optics while metering through the second lens.
 [branch] if(_NarrowView>.5)
 return half4(readGlass(uv)*exp2((_ExposureEV-.15)/2.2),1);
 float2 p=2*uv-1;
 float k=_LensState.x;
 // Inverse radial projection with an additional lateral squeeze outside the central region.
 float2 q=p*p;
 float r=.65*q.x+.35*q.y;
 // Inverse equidistant mapping, easing to rectilinear at the sensor boundary.
 float aspect=_ScreenParams.x/_ScreenParams.y;
 float rho=max(.0001,length(p*float2(aspect,1)));
 float full=sqrt(1+aspect*aspect);
 float theta=rho*atan(full*1.0176)/full;
 float2 lens=p*(tan(theta)/(1.0176*rho));
 // Keep the vertical projection more uniform while panning past the lateral edge.
 lens=lerp(lens,p,.44);
 float sideX=p.x*(.75+.25*q.x);
 lens.x=lerp(lens.x,sideX,.84*q.x);
 p=lerp(p,lens,k);
 // Project the small residual rotation of each sensor row onto its view ray.
 float rowTime=(uv.y-.5)*.0036;
 float2 tangent=float2(aspect,1)*1.0176;
 float2 ray=p*tangent;
 float2 sweep=radians(float2(_Readout.x,-_Readout.y))*rowTime;
 float2 delta=(sweep+ray*dot(sweep,ray))/tangent;
 p+=delta*(1-smoothstep(.89,1,abs(p)))*k;
 p.x+=_Mount.z*rowTime*.29*k;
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
 // A snow grain sticks on impact, then shrinks to a sliding water bead.
 float2 grid=uv*float2(5,3);
 float seed2=hashCam(floor(grid)+42);
 float age=frac(t*(.108+.066*seed2)+seed2*17);
 float melt=smoothstep(.18,.8,age);
 // Adhesion, intermittent sliding and a thin trail behind thawing grains.
 float phase=seed2*39;
 float slide=.25*smoothstep(.28,.52,age)+.75*smoothstep(.56,.95,age);
 float2 fleck=frac(grid)-float2(.23+.54*frac(seed2*41),.69-.45*slide);
 fleck.x+=.018*sin((frac(grid.y)-.69)*18+phase)*melt+.009*slide*_Mount.w;
 float radius=(.043+.079*frac(seed2*26))*(1-.48*melt);
 float2 bead=fleck*float2(aspect*.6,1-.29*melt)/radius;
 float irregular=.14*sin(4.8*bead.x+phase)*cos(3.3*bead.y-phase)+.085*sin(dot(bead,float2(7.2,5.7))+phase);
 float wetEdge=length(bead)*(1+irregular*(1-.85*melt)+.11*clamp(bead.y,-1,1)*melt);
 float strength=smoothstep(.73,.92,seed2)*smoothstep(0,.035,age)*(1-smoothstep(.76,1,age))*saturate(wet+.44*_Mount.x);
 float stuck=(1-smoothstep(.08,1.24,wetEdge))*strength;
 float meniscus=(1-smoothstep(.0,.36,abs(wetEdge-.69)))*strength*melt;
 float film=(1-smoothstep(.0,.38,abs(bead.x)))*smoothstep(.45,1.2,bead.y)*(1-smoothstep(1.2,4.1,bead.y))*slide*strength;
 p+=k*fleck*melt*(stuck*.24+meniscus*.12);
 dew+=stuck*.55+film*.4;
 // Defocused dust stays fixed on the cover glass. Keep the footprint within its cell.
 float2 dustUV=uv*float2(aspect,1)*36.0;
 float2 cell=floor(dustUV);
 float3 key=frac(cell.xyx*float3(.1031,.1030,.0973));
 key+=dot(key,key.yzx+33.33);
 float3 dust=frac((key.xxy+key.yzz)*key.zyx);
 float2 centre=.26+.48*dust.xy;
 float2 offset=frac(dustUV)-centre;
 offset.x+=offset.y*(dust.x-.5)*.32;
 float radiusDust=lerp(.105,.216,dust.y);
 float featherDust=1-smoothstep(0,radiusDust,length(offset));
 float dustAmount=featherDust*smoothstep(.971,1,dust.z)*(.027+.027*dust.x)*k;
 dew*=1+.25*sin(t*.46+uv.y*8);
 float fog=_WeatherLens.z*smoothstep(.27,1,-p.y)*(1-.81*q.x);
 // Patchy deposits stay on the cover glass as the rolling shutter skews the scene.
 float frost=0;
 float2 glass=i.texcoord*float2(aspect,1);
 if(r>.64 && wet>0){
 float edgeField=.66*frostGrain(glass*13.7)+.34*frostGrain(glass*39.2+7.1);
 frost=smoothstep(.71,1.07,r+.136*(edgeField-.5))*wet;
 }
 uv=.5+.5*p;
 float2 px=_BlitTexture_TexelSize.xy;
 half3 rgb=readGlass(uv);
 half3 east=readGlass(uv+float2(px.x,0)),west=readGlass(uv-float2(px.x,0));
 half3 north=readGlass(uv+float2(0,px.y)),south=readGlass(uv-float2(0,px.y));
 half3 neigh=(east+west+north+south)*.25;
 // Resolve stair steps along high-contrast contours before sensor sharpening.
 const float3 weights=float3(.213,.715,.072);
 float2 grad=float2(dot(east-west,weights),dot(north-south,weights));
 float edgeStrength=length(grad);
 if(edgeStrength>.105){
 float2 along=float2(-grad.y,grad.x)*px*(1.24/edgeStrength);
 half3 edgePair=.5*(readGlass(uv-along)+readGlass(uv+along));
 rgb=lerp(rgb,edgePair,.51*smoothstep(.105,.31,edgeStrength));
 }
 // Centre the shutter on the rolling readout. Short exposures in bright snow
 // prevent separate images of high-contrast objects during fast head turns.
 // Integrate along the same projected rotation as the rolling sensor.
 float2 angular=radians(float2(_Readout.x,-_Readout.y+_Readout.w*13));
 float2 rate=(angular+ray*dot(angular,ray))/tangent;
 float shutter=.0028*exp2(clamp(_LensState.y,-.38,.38));
 float2 span=rate*(.25*shutter)*_Readout.z;
 float motionPixels=length(span/px);
 if(motionPixels>.16){
 float limit=min(3.25,2.55*_ScreenParams.y/720);
 float2 tap=span*min(1,limit/motionPixels);
 half3 integrated=rgb*.28+.23*(readGlass(uv-tap*.5)+readGlass(uv+tap*.5))
                       +.13*(readGlass(uv-tap)+readGlass(uv+tap));
 if(motionPixels>1.85){
 half3 outer=.5*(readGlass(uv-tap*.76)+readGlass(uv+tap*.76));
 integrated=lerp(integrated,outer,.22*smoothstep(1.85,2.65,motionPixels));}
 rgb=lerp(rgb,integrated,smoothstep(.16,.74,motionPixels));
 }
 if(stuck+meniscus+film>.002 && k>.001){
 float2 aperture=px*(3.5+6.5*(1-melt))*(_ScreenParams.y/720);
 float2 crossAxis=float2(-aperture.y/aspect,aperture.x*aspect);
 float3 scattered=.25*(readGlass(uv+aperture)+readGlass(uv-aperture)+readGlass(uv+crossAxis)+readGlass(uv-crossAxis));
 rgb=lerp(rgb,scattered,k*saturate(.77*stuck+.32*meniscus+.33*film));
 float light=saturate(.45+.48*_LensState.z+.31*dot(scattered,float3(.213,.715,.072)));
 rgb+=k*(float3(.76,.89,1)-rgb)*stuck*(1-melt)*light*.69;
 rgb+=k*meniscus*(.041*clamp(bead.y,-1,1)+.012)*light;
 }
 float lum=dot(rgb,float3(.213,.715,.072));
 // Preserve grain contrast without adding a halo to snow silhouettes before SMAA.
 float boundary=smoothstep(.014,.069,abs(dot(neigh,float3(.213,.715,.072))-lum));
 float sharpen=.38*smoothstep(.1,.52,lum)*(1-boundary)-.56*r*r;
 rgb+=clamp(rgb-neigh,-.065,.065)*sharpen*k;
 float mist=pow(saturate(_LensState.z),9)*(.035+.038*r);
 rgb+=mist*float3(1,.938,.814)*k;
 // Apply after local sharpening to avoid a dark outline around bright snow.
 rgb*=1-dustAmount*(.4+.6*smoothstep(.2,.87,lum));
 rgb*=1-.105*k*r*r;
 float3 soft=readGlass(uv+px*float2(3,-2))+readGlass(uv-px*float2(3,-2));
 rgb+=max(0,soft*.5-.81)*.081*k;
 float scatter=smoothstep(.35,1.,r)*k;
 rgb.r=lerp(rgb.r,readGlass(uv+p*px*.76).r,scatter*.54);
 rgb.b=lerp(rgb.b,readGlass(uv-p*px*.7).b,scatter*.47);
 rgb=lerp(rgb,soft*.5,k*saturate(dew+fog*.41+frost*.7));
 float grain=hashCam(floor((i.texcoord*_ScreenParams.xy))+floor(t*30)*float2(17,41))-.5;
 float codec=hashCam(floor((i.texcoord*_ScreenParams.xy)/8)+floor(t*10))-.5;
 float2 blockUV=(floor(uv*_ScreenParams.xy/8)+.5)*8*px;
 float3 block=readGlass(blockUV);
 float3 diff=block-rgb;
 rgb+=k*(.019+.083*_LensState.w)*(diff-dot(diff,float3(.213,.715,.072)));
 float ice=.5;
 if(frost>.001){
 ice=.62*frostGrain(glass*247)+.38*frostGrain(float2(glass.x+.47*glass.y,glass.y-.47*glass.x)*86);
 }
 rgb+=k*(grain*(.006+.007*abs(_Mount.y)+.020*saturate(1-lum*1.4))+codec*(.003+.014*_LensState.w));
 rgb=lerp(rgb,float3(.85,.89,.91),k*saturate(.21*fog+frost*(.15+.27*ice)+.09*dew));
 rgb+=k*((rgb-.49)*.083+.009);
 // Compress the blue cast in reflected daylight while retaining cool occluded snow.
 float neutral=dot(rgb,float3(.22,.71,.07));
 float snowLight=smoothstep(.17,.77,neutral);
 float cast=saturate((rgb.b-rgb.r)*5+.12);
 rgb=lerp(rgb,neutral.xxx,cast*(.22+.33*snowLight));
 rgb*=lerp(float3(.966,.992,1),float3(1.029,1.008,.98),snowLight);
 rgb=max(0,(rgb-.47)*1.074+.47);
 // Apply gain before the highlight shoulder in the gamma-space player.
 rgb*=exp2(_ExposureEV/2.2);
 float3 high=max(rgb-.82,0);
 rgb=min(.82,rgb)+.18*(1-exp(-high*6.25));
 return half4(rgb,1);
 }
 ENDHLSL
 }
 }
}
