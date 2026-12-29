Shader "Gecit/Weathered" {
Properties {
 _Firn_Rough("Firn roughness",2D)="white"{}
 _Slate_Rough("Slate roughness",2D)="white"{}
 _Ice_Base("Glacier",2D)="white"{}
 _Ice_Normal("Glacier relief",2D)="gray"{}
 _Ice_Rough("Glacier roughness",2D)="white"{}
 _Clouds("Clouds",2D)="white"{}
 _Firn_Base("Snow",2D)="gray"{}
 _Firn_Normal("Snow relief",2D)="gray"{}
 _Firn_Occlusion("Snow AO",2D)="white"{}
 _Slate_Base("Stone",2D)="gray"{}
 _Slate_Normal("Stone relief",2D)="gray"{}
 _Slate_Occlusion("Stone AO",2D)="white"{}
 _PassFloor("Terrain height",2D)="black"{}
 _NearShelter("Fine contact",2D)="white"{}
 _Shelter("Contact",2D)="white"{}
  _Mode("Layer", Float)=1 _Cull("Cull",Float)=0 _BaseColor("Color",Color)=(1,1,1,1) }
SubShader {
 Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass{
 Cull Off
 HLSLPROGRAM
 #pragma target 4.0
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_Clouds); SAMPLER(sampler_Clouds);
 TEXTURE2D(_Firn_Base); SAMPLER(sampler_Firn_Base);
 TEXTURE2D(_Firn_Normal);TEXTURE2D(_Firn_Occlusion);
 TEXTURE2D(_Slate_Base);TEXTURE2D(_Slate_Normal);TEXTURE2D(_Slate_Occlusion);
 TEXTURE2D(_PassFloor); SAMPLER(sampler_PassFloor);
 TEXTURE2D(_NearShelter);
 TEXTURE2D(_Shelter); SAMPLER(sampler_Shelter);
 #define SAMPLE(t,p) SAMPLE_TEXTURE2D(t,sampler_Firn_Base,p)
 TEXTURE2D(_WindMap);SAMPLER(sampler_WindMap);float3 _Flow;
 float _Veil;float4 _SnowFront;
 TEXTURE2D(_Firn_Rough);TEXTURE2D(_Slate_Rough);
 TEXTURE2D(_Ice_Base);TEXTURE2D(_Ice_Normal);TEXTURE2D(_Ice_Rough);
 float4 _Massif,_After;
 float4 _BootRims[8];
 float4 _Disturbance,_Crossing[16];
 float4 _Feet[4];float _SnowLoad;float _Mode, _PrintAge;float4 _PrintData;
 struct O{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;};
 O vert(float3 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0){
 O o;o.p=TransformObjectToWorld(p);o.n=TransformObjectToWorldNormal(n);o.uv=uv;

 o.clip=TransformWorldToHClip(o.p);return o;}
 float rand2(float2 p){float3 t=frac(p.xyx*.1031);t+=dot(t,t.yzx+33.33);return frac((t.x+t.y)*t.z);}
 float noise2(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(rand2(i),rand2(i+float2(1,0)),f.x),lerp(rand2(i+float2(0,1)),rand2(i+1),f.x),f.y);}
 float fb(float2 p){return .56*noise2(p)+.28*noise2(p*2.1)+.16*noise2(p*5.12);}
 float3 atmosphere(float3 v, float3 sun,out float cloudLight){
 float t=saturate(v.y);
 float2 uv=float2(atan2(v.x,v.z)/6.283185+.256,asin(t)/3.141593+.589*saturate(1-t)+.50*t);
 uv.x+=.001*sin(_Time.y*.034);
 float3 field=SAMPLE_TEXTURE2D_LOD(_Clouds,sampler_Clouds,uv,0).rgb;
 float cumulus=smoothstep(.32,1.8,field.r);
 cloudLight=field.r/(field.r+.72);
 float3 sky=lerp(float3(.54,.731,.93),float3(.013,.103,.286),pow(t,.285));
 sky=lerp(sky,field/(field+.68),.32);
 sky=lerp(sky,lerp(float3(.58,.65,.74),float3(1,.96,.88),smoothstep(.32,2.25,field.r)),cumulus*.96);
 float glare=saturate(dot(v,sun));
 return sqrt(lerp(saturate(sky+.14*pow(glare,10)+.65*pow(glare,400)),float3(.58,.68,.78),.39*_SnowLoad));
 }
 // Use the same direction-dependent radiance on the shell and at the terrain cutoff.
 float3 skyRadiance(float3 ray,float3 sun){
 float horizon=1-smoothstep(.028,.44,ray.y);
 float blanket=saturate(_Veil*.83+horizon)*smoothstep(0,.21,_Veil);
 // Preserve uneven transmitted light under the cloud deck, fading to whiteout.
 float cloudLight;
 float3 openSky=atmosphere(ray,sun,cloudLight);
 float detail=smoothstep(.018,.19,ray.y)*blanket*(1-_SnowFront.x);
 float3 skyColor=lerp(openSky,float3(.755,.811,.858),lerp(blanket,1,_SnowFront.x));
 return skyColor+detail*clamp((cloudLight-.57)*.32,-.083,.048);
 }
 half4 frag(O i):SV_Target{
 float3 p=i.p, v=_WorldSpaceCameraPos-p;float d=max(.01,length(v));v/=d;
 Light l=GetMainLight(TransformWorldToShadowCoord(p));
 if(_Mode==4||(_Veil>.23&&d>=145))return half4(skyRadiance(-v,l.direction),1);
 float3 n=normalize(i.n);
 float3 facet=normalize(cross(ddy(p),ddx(p)));
 if(_Mode==2)n=normalize(lerp(n,facet*sign(dot(facet,n)),.245));
 float3 rawNormal=n;
 float2 q=p.xz+float2(.39,.76)*p.y;
 float mass=fb(q*.049);
 float mountain=_Mode==7?1:0;
 float ridges=fb(q*(mountain>.5?.092:1.88));
 float fracture=fb(float2(q.x*.85,p.y*2.1+p.z*.4+mass*4));
 float snow=smoothstep(.40,.71,n.y+(ridges-.5)*.52+mass*.24);
 if(_Mode==2)snow=smoothstep(.64,.93,n.y+.35*(ridges-.5)+.15*(fracture-.55));
 if(_Mode==2&&i.uv.y>.99){
  float crest=saturate(i.uv.x+.35*(fracture-.5));
  snow=max(snow,smoothstep(.25,.8,n.y+.43*crest-.12)*smoothstep(.09,.52,crest));
 }
 if(_Mode==7)snow=smoothstep(.57,.77,n.y+.42*(ridges-.5)+.36*(mass-.48)+.14*(fracture-.5)+clamp(p.y*.00021,-.11,.15));
 float2 windUV=p.xz+float2(.3,-.11)*mass;
 if(_Mode==1){
 windUV+=float2(.32,.83)*p.y*(1-smoothstep(.35,.85,n.y));
 snow*=smoothstep(.22,.54,n.y);
 float drift=fb(float2(q.x*.095+q.y*.04,q.y*.68+mass*.94));
 windUV+=float2(.042,.084)*(drift-.5);
 }
 float ice=_Mode==1?smoothstep(.38,.7,i.uv.x+mass*.25-.1):0;
 if(_Mode==8){ice=1;snow=1;}
 if(_Mode==9){snow=1;ice=.53*(1-smoothstep(-.54,.5,n.y));}
 float roughness=.7;
 float3 base=0;float cavity=1;
 if(snow>.001){
 float2 a=windUV*.24;float2 b=float2(.83*a.x-.54*a.y,.54*a.x+.83*a.y)*.346;
 roughness=SAMPLE(_Firn_Rough,a).r;
 float s1=SAMPLE(_Firn_Base,a).r,s2=SAMPLE(_Firn_Base,b).r;
 float2 fine=SAMPLE(_Firn_Normal,a).rg-.5;
 float2 drift=SAMPLE(_Firn_Normal,b).rg-.5;
 float shade=SAMPLE(_Firn_Occlusion,a).r;
 float wave=fb(q*float2(.22,1.38)+mass*5);
 float blend=smoothstep(.27,.72,wave+.44*(mass-.5));
 float2 alt=float2(-a.y,a.x)*.773+float2(.38,.31);
 float2 other=SAMPLE(_Firn_Normal,alt).rg-.5;
 fine=lerp(fine,float2(other.y,-other.x),blend);
 shade=lerp(shade,SAMPLE(_Firn_Occlusion,alt).r,blend);
 s1=lerp(s1,SAMPLE(_Firn_Base,alt).r,blend);
 float2 bump=fine*.91+drift*.65+float2(.06,.17)*(wave-.5);
 if(d<16){
 float detailFade=1-smoothstep(4,16,d);
 float2 sub=float2(q.x*.89+.46*q.y,q.y*.89-.46*q.x)*1.37;
 float grain=SAMPLE(_Firn_Occlusion,sub).r;
 bump+=(SAMPLE(_Firn_Normal,sub).rg-.5)*.54*detailFade;
 shade+=detailFade*(grain-.65)*.35;
 }
 // Sample wind crust across the bank in elevation space to avoid downhill streaks.
 float3 relief=float3(bump.x,0,bump.y);
 if(_Mode==1 && d<32 && n.y<.91){
 float bank=(1-smoothstep(.55,.91,n.y))*(1-smoothstep(17,32,d));
 float2 face=float2(p.z+.24*p.x,p.y+.16*p.z);
 face.y+=.26*(fracture-.5)+.09*(ridges-.5);
 float2 crustUV=face*float2(.34,.81);
 float crust=SAMPLE(_Firn_Occlusion,crustUV).r;
 float2 crustN=SAMPLE(_Firn_Normal,crustUV).rg-.5;
 float strata=fb(face*float2(.78,3.4));
 float scoured=bank*smoothstep(.24,.62,strata);
 float erosion=bank*(1-smoothstep(.22,.49,strata));
 shade=lerp(shade,crust,scoured)-.21*erosion;
 s1=lerp(s1,SAMPLE(_Firn_Base,crustUV).r,scoured)-.26*erosion;
 relief=lerp(relief,float3(0,crustN.y*1.37+.36*(strata-.5),crustN.x),scoured);
 }
 n=normalize(n+relief*snow*(1-ice*.79));
 float albedo=clamp(.77+.48*(s1-.65)+.42*(s2-.65)+.13*(mass-.5)+.09*(wave-.5),.45,.92);
 base=albedo*lerp(float3(.975,.997,1),float3(.28,.51,.68),ice);
 cavity=clamp(1+(shade-.56)*1.18,.51,1);
 }
 if(snow<.999){
 // World-space triplanar projection across vertical faces and glacial slabs.
 float3 scale=pow(abs(n),3);scale/=max(.001,dot(scale,1.0.xxx));
 float3 r=p*(_Mode==7?.026:.215);
 r+=float3(.065,-.09,.074)*(mass-.5);
 r.y+=r.x*.40+r.z*.19;
 float2 a=r.zy,b=r.xz,c=r.xy;
 float3 rock=SAMPLE(_Slate_Base,a).rgb*scale.x+SAMPLE(_Slate_Base,b).rgb*scale.y+SAMPLE(_Slate_Base,c).rgb*scale.z;
 float2 x=SAMPLE(_Slate_Normal,a).rg-.5,y=SAMPLE(_Slate_Normal,b).rg-.5,z=SAMPLE(_Slate_Normal,c).rg-.5;
 float3 delta=float3(0,x.y,x.x)*scale.x+float3(y.x,0,y.y)*scale.y+float3(z,0)*scale.z;
 n=normalize(n+delta*1.9*(1-snow));
 float ao=SAMPLE(_Slate_Occlusion,a).r*scale.x+SAMPLE(_Slate_Occlusion,b).r*scale.y+SAMPLE(_Slate_Occlusion,c).r*scale.z;
 roughness=lerp(SAMPLE(_Slate_Rough,a).r*scale.x+SAMPLE(_Slate_Rough,b).r*scale.y+SAMPLE(_Slate_Rough,c).r*scale.z,roughness,snow);
 float gray=dot(rock,float3(.28,.53,.19));
 float bedding=fb(float2(q.x*.24,p.y*2.6+p.x*.64+p.z*.32+fracture*.51));
 float band=(.50+.76*mass+.42*(fracture-.5))*(.80+.33*smoothstep(.20,.70,bedding));
 float3 slate=lerp(gray.xxx,rock,.29)*float3(.92,.944,.968);
 if(_Mode==2&&d<27){
 float detailFade=1-smoothstep(9,27,d);
 float2 detail=scale.x>scale.z?r.zy:r.xy;
 if(scale.y>max(scale.x,scale.z))detail=r.xz;
 detail=float2(dot(detail,float2(.868,.497)),dot(detail,float2(-.497,.868)))*4.86;
 float2 tangentView=scale.x>scale.z?v.zy:v.xy;
 if(scale.y>max(scale.x,scale.z))tangentView=v.xz;
 float relief=SAMPLE(_Slate_Occlusion,detail).r;
 detail+=tangentView*(relief-.6)*.015*detailFade;
 float2 flake=SAMPLE(_Slate_Normal,detail).rg-.5;
 float crystal=SAMPLE(_Slate_Base,detail).g;
 float seam=abs(sin(5.9*(p.y+.24*p.x-.17*p.z)+5.4*mass+1.12*fracture+.51*crystal+2.9*fb(q*.84)));
 float split=(1-smoothstep(.025,.13,seam))*smoothstep(.44,.72,fracture);
 float wear=smoothstep(.24,.82,crystal);
 float2 fissureUV=detail*2.41+float2(.13,.59)+flake*.043;
 float pores=SAMPLE(_Slate_Occlusion,fissureUV).r;
 float2 chips=SAMPLE(_Slate_Normal,fissureUV).rg-.5;
 float local=(1-smoothstep(2,11,d))*(1-snow);
 slate*=1+local*(pores-.69)*.38;
 n=normalize(n+local*float3(chips.x, chips.y,-chips.x*.62)*.53);
 slate*=1+detailFade*(.55*(wear-.45)-.24*split+.28*(relief-.68));
 float3 cut=float3(0,flake.y,flake.x)*scale.x+float3(flake.x,0,flake.y)*scale.y+float3(flake,0)*scale.z;
 n=normalize(n+detailFade*(1-snow)*(cut*1.6+float3(.22,1,-.18)*split*.49));
 ao*=1-.24*split*detailFade;
 }
 if(_Mode==2){
 float dust=smoothstep(.13,.63,rawNormal.y+.28*(ridges-.43)+.23*(ao-.6));
 float3 frost=lerp(float3(.31,.36,.42),float3(.83,.86,.91),mass);
 float3 gn=slate*slate*band*.78*lerp(float3(.75,.81,.92),float3(1.23,1.11,.97),smoothstep(.24,.71,mass));
 base=lerp(lerp(gn,frost,.57*dust*pow(saturate(ao),2)),base,snow);
 }else base=lerp(slate*slate*band*.75,base,snow);
 cavity*=lerp(ao,1,snow);
 }
 if(ice>.01){
 float shard=abs(noise2(q*1.13+mass*6)+.09*noise2(q*13)-.54);
 float vein=1-smoothstep(.001,.015,shard);
 base=lerp(base,lerp(float3(.11,.29,.43),float3(.37,.61,.69),fracture)+.18*vein+.13*ridges,ice*.77);
 n=normalize(lerp(n,dot(n,v)<0?-n:n,step(.5,ice)));
 }
 if(ice>.001){
 float2 glaze=_Mode>=8?float2(p.z+p.x*.65,p.y*.74):p.xz;
 glaze=glaze*.36+mass*.061;
 float3 frost=SAMPLE(_Ice_Base,glaze).rgb;
 float2 scar=SAMPLE(_Ice_Normal,glaze).rg-.5;
 roughness=lerp(roughness,SAMPLE(_Ice_Rough,glaze).r,ice);
 n=normalize(n+ice*(_Mode>=8?float3(scar.x,scar.y,scar.x):float3(scar.x,0,scar.y))*.63);
 base=lerp(base,float3(.17,.39,.58)+frost*float3(.6,.49,.37),ice*.93);
 }
 float contact=1;
 if(_Mode==1){
 float coarse=SAMPLE_TEXTURE2D(_Shelter,sampler_Shelter,(p.xz+float2(160.25,100.25))/float2(360,1300)).r;
 float2 localUV=(p.xz+float2(18,4))/float2(36,180);
 float fineAO=SAMPLE_TEXTURE2D(_NearShelter,sampler_Shelter,localUV).r;
 float2 border=min(localUV,1-localUV)*float2(36,180);
 contact=lerp(coarse,fineAO,smoothstep(0,3,min(border.x,border.y)));
 }
 if(_Mode==1 && _PrintAge>0 && _PrintAge<17 && d<27){
  float2 rel=p.xz-_PrintData.xy;float forward=dot(rel,_PrintData.zw);
  float k=clamp(round(forward/.83),0,8);
  float2 foot=float2(dot(rel,float2(-_PrintData.w,_PrintData.z))-.195*cos(k*3.14159),forward-k*.83)/float2(.119,.21);
  float f=length(foot)+.12*(fracture-.5);
  float amount=smoothstep(0,.1,_PrintAge-k*.59)*(1-smoothstep(10,17,_PrintAge));
  float depthMask=amount*(1-smoothstep(.66,1.09,f));
  base*=lerp(float3(1,1,1),float3(.37,.51,.67),depthMask);
  n=normalize(n+float3(rel.x*.02,.0,foot.y*.52)*depthMask);
 }
 if(_Mode==1&&d<116){
  [unroll]for(int j=0;j<4;j++){
   float2 offset=p.xz-_Feet[j].xy;
   float r2=dot(offset,offset)/max(.01,_Feet[j].z);
   float nearGround=1-smoothstep(.18,1.28,abs(p.y-_Feet[j].w));
   contact*=1-nearGround*(.60*exp(-r2*2.9)+.15*exp(-r2*.52));
  }
 }
 if(_Mode==1&&d<10){[unroll]for(int j=0;j<8;j++){
 float4 boot=_BootRims[j];float2 dv=p.xz-boot.xy;
 float2 shoe=float2(dot(dv,float2(boot.w,-boot.z)),dot(dv,boot.zw))*float2(11,5.4);
 // Rounded heel, narrow instep and wider toe follow the stamped mesh.
 float waist=saturate(1-abs(shoe.y+.20)*3.6);
 float across=shoe.x*(1.12-.15*shoe.y+.24*waist);
 float y2=shoe.y*shoe.y;
 float edge=across*across+y2*y2*y2;
 float bank=saturate(1-abs(edge-1.32)*1.95);
 contact*=1-.19*saturate(1-abs(edge-.79)*2.1);
 base+=.036*bank;}}
 if(_Mode==1&&d<32&&_Crossing[0].z>.5){
  [unroll]for(int k=0;k<16;k++){
   float2 delta=p.xz-_Crossing[k].xy;
   float r2=dot(delta,delta);
   float stamp=_Crossing[k].z;
   float rim=exp(-abs(r2-.047)*82);
   contact*=1-.61*stamp*exp(-r2*32);
   base+=.11*rim*stamp;
  }
 }
 float leeMist=0;
 if(_Mode==1&&d<100){
 float3 drift=SAMPLE_TEXTURE2D(_WindMap,sampler_WindMap,(p.xz+float2(160.5,100.5))/float2(360,1300)).rgb;
 float cover=lerp(drift.g,drift.r,saturate(.5+.5*_Flow.x));
 float scour=fb(float2(p.x*.32-_Time.y*_Flow.x*2,p.z*3.7+mass*2));
 leeMist=drift.b*_SnowLoad*smoothstep(.44,.73,scour)*(1-cover);
 base*=1+.064*cover-.093*drift.b;
 }
 float ndl=saturate(dot(n,l.direction));
 float2 uv=(p.xz-p.y*l.direction.xz/l.direction.y-float2(_Time.y*2.75,0))*.0075;
 float clouds=fb(uv)+.13*noise2(uv*6);
 float transmission=lerp(1,.33,smoothstep(.32,.77,clouds));
 float passing=1-smoothstep(3,23,length((p.xz-_Disturbance.xy)*float2(1,.66)));
 transmission*=1-.92*passing*_Disturbance.z;
 float umbra=abs(p.x-_Massif.x+.21*p.z+76*(fb(p.xz*.004)-.5));
 transmission*=1-.91*_Massif.y*(1-smoothstep(82,284,umbra));
 if(_Mode==1&&_After.z>0 && d<7){
 float2 axis=normalize(l.direction.xz);
 float2 trail=p.xz-_After.xy;
 float along=-dot(axis,trail);
 float width=abs(dot(trail,float2(axis.y,-axis.x)));
 float body=(1-smoothstep(.11,.29,width))*smoothstep(-.13,.14,along)*(1-smoothstep(1.75,2.17,along));
 float head=1-smoothstep(.12,.21,length(float2(width,along-2.21)));
 transmission*=1-.69*max(body,head)*_After.z*saturate(1-abs(_After.w-p.y)*.6);
 }
 if(_Mode==1&&d<50){
 float2 slip=float2(p.x*.82+p.z*.2,p.z*3.84-p.x*.86);
 // Break up straight wind ribbons where the snow rises around outcrops.
 float bankWeight=saturate((1-rawNormal.y)*5.5);
 float bend=fracture-.5;
 slip+=float2(.35,.87)*bend*(.63+1.37*bankWeight);
 float crust=fb(slip+mass*5);
 float dune=fb(slip*float2(.27,.63)+float2(mass*3,crust*.75));
 float crustEdge=smoothstep(.47,.63,dune);
 float profile=crustEdge*(1-crustEdge)*4;
 float detailWeight=(1-smoothstep(14,49,d))*snow*(1-.46*bankWeight);
 base*=1+detailWeight*(.19*(dune-.5)-.081*profile);
 n=normalize(n+detailWeight*float3(.033,0,-.17)*profile);
 float windLip=smoothstep(.46,.78,crust)*(1-smoothstep(13,50,d))*(1-.36*bankWeight);
 base*=1+.15*(crust-.5)-.16*windLip;
 n=normalize(n+float3(.032,0,-.103)*windLip);
 base*=lerp(float3(.71,.79,.91),float3(1,1,1),smoothstep(.19,.91,contact));
 }
 ndl=saturate(dot(n,l.direction));
 float shadow=l.shadowAttenuation;
 #if defined(_MAIN_LIGHT_SHADOWS) || defined(_MAIN_LIGHT_SHADOWS_CASCADE)
 if(d<46&&_Mode==1){
 float radius=.056+min(.21,.008*d);
 float3 e=float3(radius,0,radius);
 float surround=GetMainLight(TransformWorldToShadowCoord(p+e)).shadowAttenuation+
 GetMainLight(TransformWorldToShadowCoord(p-e)).shadowAttenuation+
 GetMainLight(TransformWorldToShadowCoord(p+e*float3(-1,0,1))).shadowAttenuation+
 GetMainLight(TransformWorldToShadowCoord(p-e*float3(-1,0,1))).shadowAttenuation;
 shadow=lerp(shadow,.25*surround,.56*(1-smoothstep(27,46,d)));}
 #endif
 float direct=shadow*transmission;
 direct=lerp(direct,.48*transmission,.71*smoothstep(.14,.84,_Veil));
 if(_Mode==7){direct=i.uv.x*transmission;cavity*=i.uv.y;}
 float3 ambient=lerp(float3(.068,.102,.159),float3(.129,.197,.301),saturate(.5+n.y*.5));
 float skyView=saturate(.5+.5*n.y);
 ambient+=float3(.093,.119,.15)*(1-skyView)*(.51+.49*transmission);
 ambient+=float3(.073,.089,.11)*saturate(.89-n.y)*(.56+.44*transmission);
 ambient*=lerp(.91,1.24,snow)*float3(1.06,1,.94);
 float3 c=base*cavity*(ambient*contact+ndl*direct*lerp(.38,1,contact)*float3(1,.926,.834)*1.24);
 c+=snow*direct*.067*pow(1-saturate(dot(n,v)),3);
 c=lerp(c,float3(.69,.79,.91),.29*leeMist);
 if(_Mode==9)c*=1-.48*saturate(i.uv.x)*saturate(.94+.6*mass);
 if(_Mode==8)c*=lerp(.63,1,smoothstep(0,.34,i.uv.x));
 float3 h=normalize(v+l.direction);
 if(_Mode==2){
 if(d<24 && p.x> -14.9 && p.x<17.9 && p.z>0 && p.z<200){
 float2 coords=(float2(p.x+15,p.z)*4+.5)/float2(133,801);
 float clearance=p.y-SAMPLE_TEXTURE2D_LOD(_PassFloor,sampler_PassFloor,coords,0).r;
 float seam=(1-smoothstep(.01,.17,abs(clearance)))*(1-smoothstep(13,24,d));
 float driftHeight=.07+.57*smoothstep(.24,.77,ridges+.36*(fracture-.5));
 float crustAtFoot=(1-smoothstep(.015,driftHeight,abs(clearance)))*(1-smoothstep(13,24,d));
 float catches=smoothstep(-.24,.45,rawNormal.y+.42*(fracture-.5));
 float3 packed=ambient*(.42+.19*ridges)*(.72+.45*cavity);
 c+=max(0,packed-c)*crustAtFoot*catches*(1-snow)*lerp(.29,.77,smoothstep(3,10,d));
 // Snow reflects diffuse skylight into exposed undercuts above the contact line.
 float groundView=saturate(.57-.48*rawNormal.y);
 float bounce=groundView*(1-smoothstep(.045,.38,abs(clearance)))*(1-smoothstep(7,17,d));
 c+=float3(.026,.036,.052)*bounce*(1-snow)*saturate(cavity*1.36);
 c*=1-.36*seam;
 }
 float glint=pow(saturate(dot(h,n)),42);
 c+=direct*glint*.065*(1-snow);
 float rim=pow(1-saturate(dot(rawNormal,v)),4);
 c+=float3(.034,.046,.062)*rim*cavity*(1-snow);
 }
 float spec=pow(saturate(dot(n,h)),lerp(155,23,roughness)+ice*72)*(1.38-.74*roughness);
 c+=direct*(.043+ice*.34)*spec+ice*float3(.13,.18,.23)*pow(1-saturate(dot(n,v)),3);
 float spark=rand2(floor(q*550));
 c+=snow*direct*.54*smoothstep(.989,1,spark)*saturate(1-d/7)*saturate(dot(n,h));
 float intoSun=pow(saturate(dot(-v,l.direction)),5);
 float3 air=lerp(float3(.298,.444,.64),float3(.88,.81,.715),intoSun);
 if(_Mode==7){
  float gully=smoothstep(.3,.66,fracture+.14*(ridges-.5));
  float relief=lerp(.62,1.08,gully);
  float seams=fb(float2(p.x*.016+p.z*.013,p.y*.058+p.x*.019+mass*.32));
  relief*=.81+.33*smoothstep(.25,.76,seams);
  c*=lerp(relief,1,snow*.45);
 }
 float depth=1-exp(-d*(.000157+.000128*saturate(v.y+.14)+.00011*intoSun));
 c=lerp(c,air,depth);
 float front=fb((p.xz+_WorldSpaceCameraPos.xz)*.014-float2(_Time.y*.23,0));
 float powder=1-exp(-min(d,210)*(.00081+.0031*_SnowLoad*front));
 c=lerp(c,float3(.53,.648,.752),powder);
 float valley=exp(-max(0,p.y-_WorldSpaceCameraPos.y-4)*.021);
 float sheet=fb(p.xz*.006-float2(_Time.y*.071,_Time.y*.012));
 float mist=(1-exp(-max(0,d-21)*.0036))*valley*(.23+.55*sheet)*(.53+.47*_SnowLoad);
 c=lerp(c,lerp(float3(.46,.588,.73),float3(.97,.87,.76),intoSun),saturate(mist));
 float altitude=smoothstep(2,31,p.y-_WorldSpaceCameraPos.y);
 float veilBand=fb((p.xz+_WorldSpaceCameraPos.xz)*float2(.018,.037)-float2(_Time.y*.073,0));
 float particulate=lerp(.048,.026,altitude)*lerp(.76,1.27,veilBand)*(1+.23*smoothstep(.59,.9,_Veil));
 float swell=1-exp(-max(0,d-3)*particulate*_Veil*(.38+.93*sheet));
 swell=lerp(swell,1,smoothstep(95,145,d)*smoothstep(.1,.23,_Veil));
 float3 airlight=lerp(float3(.48,.597,.736),float3(.771,.793,.79),saturate(.32+intoSun*.68));
 airlight=lerp(airlight,float3(.57,.657,.748),smoothstep(65,136,d));
 c=lerp(c,airlight,swell);
 float cloudDeck=smoothstep(14,65,p.y-_WorldSpaceCameraPos.y+sheet*21)*smoothstep(31,92,d);
 float streak=.5,sprayField=.5;
 if(_SnowFront.x>.001){
 // Sample airborne powder along the sightline, not just on the terrain behind it.
 float3 nearAir=_WorldSpaceCameraPos-v*min(3.7,d*.34);
 float3 farAir=_WorldSpaceCameraPos-v*min(9.2,d*.78);
 streak=fb(float2(nearAir.x*.19-_SnowFront.w*.75,nearAir.z*.14+nearAir.y*.65+nearAir.x*.09));
 sprayField=fb(float2((farAir.x+.22*farAir.z)*.27-_SnowFront.w*1.17,farAir.y*1.28+.14*farAir.z-.12*farAir.x));
 }
 float density=lerp(.18,.72,smoothstep(.17,.79,.64*streak+.36*sprayField));
 // At longer distances, overlapping eddies fill gaps in the dense front.
 density=lerp(density,.46,smoothstep(4,14,d)*smoothstep(.4,.95,_SnowFront.x)*.82);
 float blind=1-exp(-max(0,d-1.16)*_SnowFront.x*density);
 c=lerp(c,float3(.57,.657,.748),max(blind,.72*cloudDeck*sheet));
 // Gentle shoulder to keep sunlit ridges from clipping.
 c=min(c,.67)+.33*(1-exp(-max(0,c-.67)*3.03));
 float3 encoded=sqrt(max(.0001,c));
 if(d>74&&_Veil>.1){
 float fade=smoothstep(74,145,d)*smoothstep(.1,.23,_Veil);
 encoded=lerp(encoded,skyRadiance(-v,l.direction),fade);
 }
 return half4(encoded,1);}
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
}}
