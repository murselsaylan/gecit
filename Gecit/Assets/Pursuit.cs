using UnityEngine;
using static UnityEngine.Mathf;
using System.Collections;
public partial class Pass {
 static bool Sprint(bool wants,float energy,bool active)=>wants&&energy>(active?.07f:.27f);
 // No step cycle. A held gaze, a single drop, interrupted travel, hard stop.
 static float RushRate(float t,float d){
  if(t<.61f)return 0;
  if(t<.96f)return SmoothStep(0,1,(t-.61f)/.067f)*Min(17,Max(0,(d-5.7f)*6));
  if(t<1.34f)return 0;
  return SmoothStep(0,1,(t-1.34f)/.054f)*Min(34,16+1.17f*d);
 }
 void Locomotion(Bird b,float dt,float d){
  Pose(b,dt,d);
  if(b.state!=4)return;
  float t=b.timer,lockIn=SmoothStep(0,1,t/.18f);
  float fall=SmoothStep(0,1,(t-.41f)/.165f);
  float still=SmoothStep(0,1,(t-.96f)/.081f)*(1-SmoothStep(0,1,(t-1.34f)/.12f));
  b.sit=.61f*fall;
  b.body.localPosition=Vector3.Lerp(b.body.localPosition,V(.046f*fall,2.43f-.73f*fall,-.16f*fall),lockIn);
  b.body.localRotation=Quaternion.Slerp(b.body.localRotation,Quaternion.Euler(34*fall,0,-4*fall),lockIn);
  b.neck.localRotation=Quaternion.Slerp(b.neck.localRotation,Quaternion.Euler(12-27*fall,0,4*fall),lockIn);
  b.arms.localRotation=Quaternion.Slerp(b.arms.localRotation,Quaternion.Euler(-20*fall,0,0),lockIn);
  for(int j=0;j<2;j++){
   float s=2*j-1;
   b.knees[j].localPosition=Vector3.Lerp(b.knees[j].localPosition,V(s*.205f,.88f-fall*.11f,fall*(.09f+s*.13f)),lockIn);
  }
  Vector3 aim=b.goal+Vector3.up*1.48f-b.face.position;
  if(aim.sqrMagnitude>.01f){
   var rotation=Quaternion.LookRotation(aim)*Quaternion.Euler(-18,0,7+29*still);
   b.face.rotation=Quaternion.Slerp(b.face.rotation,rotation,lockIn);
  }
 }
 IEnumerator RushCheck(){
  var b=birds[0];var l=ledges[b];
  pos=P(0,l.edge.z-22);yaw=Atan2(l.edge.x,22)*Rad2Deg;pitch=-8;
  b.root.position=l.edge;b.goal=pos;b.sit=0;b.state=1;
  yield return new WaitForSeconds(.65f);
  b.state=4;b.los=true;b.timer=0;b.step=0;b.trigger=0;
  bool record=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-rushclip")>=0;
  string folder=Application.dataPath+"/../../Gecit/Logs/StillRush/";
  if(record)System.IO.Directory.CreateDirectory(folder);
  Time.captureFramerate=30;
  Vector3 hold=Vector3.zero;bool stopped=false,closed=false;
  for(int i=0;i<84;i++){
   yield return new WaitForEndOfFrame();
   if(i==30)hold=b.root.position;
   if(i==37)stopped=(hold-b.root.position).sqrMagnitude<.0001f&&b.body.localPosition.y<1.82f;
   if(i==57)closed=(hold-b.root.position).magnitude>6;
   if(record)ScreenCapture.CaptureScreenshot(folder+i.ToString("D3")+".png");
   else if(i==32||i==52)ScreenCapture.CaptureScreenshot(Application.dataPath+"/../../Rush"+(i==32?0:1)+".png");
  }
  Time.captureFramerate=0;
  Debug.Log(stopped&&closed?"PASS fixed pause and second rush":"FAIL fixed pause and second rush");
  b.state=0;b.root.position=b.home;b.los=false;pos=P(0,0);yaw=0;
  Trace(pos+V(2,0,9),V(-.23f,0,-1).normalized);
  yield return new WaitForSeconds(4.98f);
  yield return new WaitForEndOfFrame();
  ScreenCapture.CaptureScreenshot(Application.dataPath+"/../../Trace.png");
  yield return new WaitForSeconds(.44f);
 }
}
