using UnityEngine;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;
public partial class Pass{
 ColorAdjustments cameraColour;
 ChromaticAberration dispersion;
 FilmGrain sensor;
 float iris,meterAt,targetEV,shoulder,settle,oldSpeed,roll,cameraYaw;
 Vector3 keyDirection;
 void ChestView(float dt){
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
 var horizontal=Quaternion.Euler(0,lag,0);
 rig.position+=horizontal*V(.029f*shoulder,-.023f*move*Abs(Cos(stride)),.041f*move)*shake;
 rig.rotation*=Quaternion.Euler(shake*(settle+.28f*Sin(2*stride+.7f)*move+.19f*Sin(clock*2.17f)),shake*.67f*shoulder,shake*(-roll+.91f*shoulder));
 if(!zoomed)cam.fieldOfView=72+5*intensity+1.3f*move;
 lens.intensity.Override(zoomed?-.035f*intensity:-cfg.lens*.79f);
 lens.scale.Override(zoomed?1:1.015f);
 if(clock>=meterAt){
 meterAt=clock+.105f;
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
 iris=Lerp(iris,targetEV,Ease(dt,targetEV>iris?.67f:.19f));
 cameraColour.postExposure.Override(iris);
 dispersion.intensity.Override(zoomed?.016f:intensity*.079f);
 sensor.intensity.Override(intensity*(.073f+.095f*Max(0,iris)));
 }
}
