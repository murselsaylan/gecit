using UnityEngine;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;
public partial class Pass{
 ColorAdjustments cameraColour;
 ChromaticAberration dispersion;
 FilmGrain sensor;
 float iris,meterAt,targetEV,shoulder,settle,oldSpeed,roll,cameraYaw;
 Vector3 keyDirection;
 float spineHeading,neckRoll,lastPitch,turnShock;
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
 rig.position+=horizontal*V(.019f*shoulder,-.014f*move*Abs(Cos(stride)),.041f*move)*shake;
 rig.rotation*=Quaternion.Euler(shake*(settle*.49f+.18f*Sin(2*stride+.7f)*move+.19f*Sin(clock*2.17f)),shake*.38f*shoulder,shake*(-roll*.64f+.54f*shoulder));
 float energy=cfg.sway*move;
 float impulse=Pow(Max(0,Cos(2*stride-.4f)),6);
 shakePitch=Lerp(shakePitch,impulse,Ease(dt,.062f));
 pitchFollow=LerpAngle(pitchFollow,pitch,Ease(dt,.035f));
 float turn=Clamp01((Abs(yawSpeed)+Abs(DeltaAngle(lastPitch,pitch))/Max(.001f,dt))/221);
 lastPitch=pitch;turnShock=Lerp(turnShock,turn,Ease(dt,.088f));
 neckRoll=Lerp(neckRoll,-lead*.042f,Ease(dt,.11f));
 if(!zoomed){
 float residual=Clamp(DeltaAngle(pitch,pitchFollow),-6,6)*.46f;
 rig.rotation*=Quaternion.Euler(cfg.sway*residual+energy*(shakePitch-.29f)*.81f,-roll*.34f*cfg.sway+neckRoll*cfg.sway,energy*(.46f*Sin(.5f*stride+.62f)+.22f*Sin(clock*4.5f)));
 cam.fieldOfView=Lerp(72,96,intensity)+1.3f*move;
 optical.glass.SetVector("_LensState",new Vector4(intensity,Clamp(yawSpeed*.000056f,-.012f,.012f)*cfg.sway,Vector3.Dot(rig.forward,keyDirection),turnShock*cfg.sway*intensity));}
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
 targetEV=Clamp(.12f+.37f*shade-.27f*glare-.13f*Max(0,-rig.forward.y),-.25f,.48f);
 }
 if(readings>0&&!zoomed)targetEV=Clamp(measuredEV+.085f*Max(0,-rig.forward.y),-.25f,.48f);
 iris=Lerp(iris,targetEV,Ease(dt,targetEV>iris?.67f:.19f));
 cameraColour.postExposure.Override(iris);
 dispersion.intensity.Override(zoomed?.016f:intensity*.079f);
 sensor.intensity.Override(intensity*(.047f+.095f*Max(0,iris)));
 }
}
