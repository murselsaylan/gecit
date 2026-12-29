using UnityEngine;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;
public partial class Pass{
 ColorAdjustments cameraColour;
 float exposureEV;
 ChromaticAberration dispersion;
 FilmGrain sensor;
 float iris,meterAt,targetEV,shoulder,settle,oldSpeed,roll,cameraYaw;
 Vector3 keyDirection;
 float wetGlass,fogGlass,stepLoad,previousStride,blinkEV;
 float bracePitch,braceRoll,gustLean,impactStab,stepTilt,fatigueAngle,meterLag;
 float spineHeading,neckRoll,lastPitch,turnShock;
 Vector2 mountAngles,filteredAngles;
 float rawHeadY,smoothedHeadY,forwardLean,rawLean,appliedLean;
 bool heightTracking;
 void HeadView(float dt){
 float lead=Clamp(DeltaAngle(spineHeading,lag),-53,53);
 spineHeading=lag-lead*Exp(-dt*(speed>1?9:5.4f));
 float intensity=Clamp01(cfg.lens/.35f);
 float move=Clamp01(speed/4);
 float shake=cfg.sway*(zoomed?.045f:1);
 float yawSpeed=Clamp(DeltaAngle(cameraYaw,lag)/Max(dt,.001f),-220,220);
 cameraYaw=lag;
 roll=Lerp(roll,yawSpeed*.006f,Ease(dt,.113f));
 shoulder=Lerp(shoulder,Sin(stride-.31f)*move,Ease(dt,.066f));
 float force=Clamp((speed-oldSpeed)/Max(.001f,dt),-13,13);oldSpeed=speed;
 settle=Lerp(settle,force*.108f,Ease(dt,.116f));
 var rig=cam.transform;
 var horizontal=Quaternion.Euler(0,spineHeading,0);
 var pivot=rig.position-Vector3.up*.166f;
 Vector3 offset=rig.rotation*V(0,.166f,.126f);
 if(Physics.Linecast(pivot,pivot+offset,out var contact))offset=offset.normalized*Max(.02f,contact.distance-.054f);
 rig.position=pivot+offset;
 // Let the mount settle after braking instead of removing the full lean in one frame.
 rawLean=.041f*move*shake;
 if(zoomed||flying||rope||fall>0||shake<=0)forwardLean=rawLean;
 else forwardLean=Lerp(forwardLean,rawLean,Ease(dt,rawLean<forwardLean?.11f:.064f));
 appliedLean=forwardLean;
 rig.position+=horizontal*V(.019f*shoulder*shake,-.014f*move*Abs(Cos(stride))*shake,appliedLean);
 rig.rotation*=Quaternion.Euler(shake*(settle*.49f+.18f*Sin(2*stride+.7f)*move+.19f*Sin(clock*2.17f)),shake*.38f*shoulder,shake*(-roll*.64f+.54f*shoulder));
 // Ground impulse and recovery depend on the planted side and the actual grade.
 if(Floor(stride/PI)!=Floor(previousStride/PI))
 stepLoad=Clamp((Cos(stride)>0?1.16f:.86f)+.48f*N(pos.x,pos.z)+Abs(slant)*.63f,.53f,1.57f);
 previousStride=stride;
 rig.rotation*=Quaternion.Euler(-3.1f*shock*shake,1.4f*shock*shake,2.3f*shock*shake);
 float energy=cfg.sway*move;
 float windHit=localWind*gust*(N(clock*1.5f,31)+.42f*N(clock*3.91f,12));
 float flinch=stress*stress*N(clock*3.6f,18);
 float plant=Repeat(stride,PI);
 float strike=stepLoad*(Bell((plant-.36f)*3.6f)-.52f*Bell((plant-1.24f)*2.5f));
 rig.position+=horizontal*V(.022f*shoulder,-.031f*strike*move,-.014f*settle)*shake;
 rig.rotation*=Quaternion.Euler(shake*V(.76f*strike*move-.59f*settle+windHit*.8f,flinch*2.6f+.51f*windHit,windHit*1.8f+.59f*shoulder));
 var travel=rig.position-pivot;
 if(Physics.Raycast(pivot,travel.normalized,out var obstruction,travel.magnitude+.054f))
 rig.position=pivot+travel.normalized*Max(0,obstruction.distance-.054f);
 // Absorb vertical impact without changing foot placement or delaying stance changes.
 rawHeadY=rig.position.y;
 if(zoomed||fall>0||rope||flying||!heightTracking||Abs(rawHeadY-smoothedHeadY)>.19f){
 smoothedHeadY=rawHeadY;
 }else{
 smoothedHeadY=Lerp(smoothedHeadY,rawHeadY,Ease(dt,.066f));
 float correctionY=Clamp(smoothedHeadY-rawHeadY,-.042f,.042f)*Clamp01(shake)*intensity;
 if(Abs(correctionY)>.0001f&&!Physics.Raycast(rig.position,Vector3.up*Sign(correctionY),Abs(correctionY)+.055f))
 rig.position+=Vector3.up*correctionY;
 }
 heightTracking=!zoomed&&!flying&&fall<=0&&!rope;
 float impulse=Pow(Max(0,Cos(2*stride-.4f)),6);
 shakePitch=Lerp(shakePitch,impulse,Ease(dt,.062f));
 pitchFollow=LerpAngle(pitchFollow,pitch,Ease(dt,.035f));
 float turn=Clamp01((Abs(yawSpeed)+Abs(DeltaAngle(lastPitch,pitch))/Max(.001f,dt))/221);
 float pitchRate=Clamp(DeltaAngle(lastPitch,pitch)/Max(.001f,dt),-220,220);
 lastPitch=pitch;turnShock=Lerp(turnShock,turn,Ease(dt,.088f));
 neckRoll=Lerp(neckRoll,-lead*.042f,Ease(dt,.11f));
 if(zoomed)filteredAngles=Vector2.zero;
 if(!zoomed){
 float residual=Clamp(DeltaAngle(pitch,pitchFollow),-6,6)*.46f;
 rig.rotation*=Quaternion.Euler(cfg.sway*residual+energy*(shakePitch-.29f)*.81f,-roll*.34f*cfg.sway+neckRoll*cfg.sway,energy*(.46f*Sin(.5f*stride+.62f)+.22f*Sin(clock*4.5f)));
 // The residual motion of a damped head mount depends on foot load and lateral grade.
 var sideAxis=horizontal*Vector3.right;
 var edgeA=pos+sideAxis*.24f;var edgeB=pos-sideAxis*.24f;
 float bank=Clamp((H(edgeA.x,edgeA.z)-H(edgeB.x,edgeB.z))/.48f,-.65f,.65f);
 stepTilt=Lerp(stepTilt,bank*move,Ease(dt,.24f));
 gustLean=Lerp(gustLean,Vector3.Dot(AirDirection,sideAxis)*localWind*(.27f*gust+1.25f*whiteFront+.46f*N(clock*2.1f,6)),Ease(dt,.17f));
 impactStab=Lerp(impactStab,strike*move,Ease(dt,.069f));
 fatigueAngle=Lerp(fatigueAngle,Pow(Clamp01(1-stamina),1.4f)*4.5f,Ease(dt,.93f));
 bracePitch=Lerp(bracePitch,fatigueAngle+.46f*impactStab+.21f*gustLean,Ease(dt,.125f));
 braceRoll=Lerp(braceRoll,stepTilt*2.7f-gustLean*1.6f-.34f*shoulder,Ease(dt,.154f));
 rig.rotation*=Quaternion.Euler(shake*(bracePitch-.66f*(strike*move-impactStab)),0,shake*braceRoll);
 // Stabilize only mount residuals. Keep the player's aim and yaw response intact.
 var aim=Quaternion.Euler(pitch,lag,0);
 var relative=(Quaternion.Inverse(aim)*rig.rotation).eulerAngles;
 mountAngles=new Vector2(DeltaAngle(0,relative.x),DeltaAngle(0,relative.z));
 filteredAngles=Vector2.Lerp(filteredAngles,mountAngles,Ease(dt,.092f));
 float weight=intensity*Clamp01(shake)*(1-.74f*turnShock);
 var correction=Vector2.ClampMagnitude(filteredAngles-mountAngles,1.25f)*weight;
 relative.x+=correction.x*.69f;
 relative.z+=correction.y*.86f;
 rig.rotation=aim*Quaternion.Euler(relative);
 cam.fieldOfView=Lerp(72,91,intensity);
 optical.glass.SetVector("_Mount",new Vector4(whiteFront,meterLag,impactStab*shake,localWind));
 float moist=holdingBreath?0:Bell((lungs.time/4.5f-.779f)*10);
 fogGlass=Lerp(fogGlass,moist,Ease(dt,moist>fogGlass?.12f:.53f));
 wetGlass=Lerp(wetGlass,Clamp01(localWind*stormDensity+.21f*gust),Ease(dt,2.3f));
 optical.glass.SetVector("_WeatherLens",new Vector4(clock,wetGlass,fogGlass,stormDensity));
 optical.glass.SetVector("_Readout",new Vector4(yawSpeed,pitchRate,blur?1:0,strike*move)*intensity);
 optical.glass.SetVector("_LensState",new Vector4(intensity,iris,Vector3.Dot(rig.forward,keyDirection),turnShock*cfg.sway*intensity));}
 lens.intensity.Override(zoomed?-.035f*intensity:0);
 lens.scale.Override(zoomed?1:1.015f);
 if(clock>=meterAt||meterAt>clock+.2f){
 meterAt=clock+.105f;ReadLight();
 // Weight the centre and lower frame. Shadow probes run independently of the frame rate.
 float shade=0;
 for(int j=-1;j<=1;j++){
 var ray=cam.ViewportPointToRay(new Vector3(.5f+j*.21f,.435f,0));
 var p=ray.GetPoint(6);
 if(Physics.Raycast(ray,out var hit,12))p=hit.point;
 p.y=Max(p.y,H(p.x,p.z)+.15f);
 if(Physics.Raycast(p+keyDirection*.08f,keyDirection,65))shade+=j==0?.5f:.25f;}
 float glare=Pow(Clamp01(Vector3.Dot(rig.forward,keyDirection)),6);
 targetEV=Clamp(.12f+.37f*shade-.27f*glare-.13f*Max(0,-rig.forward.y),-.38f,.38f);
 }
 // Meter the actual narrow view too. Nearby shadow probes miss bright airborne snow at range.
 if(readings>0)targetEV=Clamp(measuredEV+.04f*Max(0,-rig.forward.y),-.38f,.38f);
 float echoAge=clock-mimicAt;
 float lost=Bell((clock-hideAt-.32f)*4);
 blinkEV=Lerp(blinkEV,lost*.61f+(caller!=null?.39f*Bell((echoAge-.23f)*6):0),Ease(dt,.115f));
 iris=Lerp(iris,targetEV,Ease(dt,(targetEV>iris?.46f:.26f)*(1+.48f*Exp(-9*Abs(iris-targetEV)))));
 meterLag=Lerp(meterLag,Clamp(targetEV-iris,-.29f,.29f),Ease(dt,.069f));
 exposureEV=iris-.12f*meterLag*intensity-(blinkEV+.077f)*intensity;
 bool useSensor=optical!=null&&optical.glass&&optical.glass.shader.isSupported;
 if(useSensor)optical.glass.SetFloat("_ExposureEV",exposureEV);
 cameraColour.postExposure.Override(useSensor?0:exposureEV);
 dispersion.intensity.Override(zoomed?.016f:intensity*.079f);
 sensor.intensity.Override(intensity*(.028f+.072f*Max(0,iris)));
 }
}
