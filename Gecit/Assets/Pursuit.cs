using UnityEngine;
using static UnityEngine.Mathf;
using System.Collections;
public partial class Pass {
 static bool Sprint(bool wants,float energy,bool active)=>wants&&energy>(active?.07f:.27f);
 // Charge starts with a visible crouch. Long strides shorten into a shuffle near the player.
 static float RushRate(float t,float distance)=>SmoothStep(0,1,(t-.22f)/.25f)*Lerp(5.2f,17,SmoothStep(0,1,(distance-4)/19));
 static float FootPhase(float distance,float pace)=>PI*distance/Max(.86f,pace/5.25f);
 void Locomotion(Bird b,float dt,float d){
  bool rushing=b.state==4;
  if(rushing)b.sit=MoveTowards(b.sit,.92f,dt*5.1f);
  Pose(b,dt,d);
  if(!rushing)return;
  float amount=SmoothStep(0,1,b.timer/.26f);
  float rocking=Sin(b.step),stride=Cos(b.step),lift=Abs(rocking);
  b.body.localPosition+=V(.175f*rocking,-.15f+.134f*lift,.19f)*amount;
  b.body.localRotation*=Quaternion.Euler(17+4*lift,8*stride,-14*rocking);
  b.neck.localRotation*=Quaternion.Euler(-14-5*lift,-8*stride,11*rocking);
  b.arms.localRotation*=Quaternion.Euler(38+8*stride,0,8*rocking);
  for(int j=0;j<2;j++){
   float s=2*j-1,swing=Max(0,-s*rocking);
   var knee=V(s*(.55f+swing*.12f),.65f+.27f*swing,.23f+s*stride*.52f);
   b.knees[j].localPosition=Vector3.Lerp(b.knees[j].localPosition,knee,amount);
  }
 }
 IEnumerator RushCheck(){
  var b=birds[0];b.root.position=P(0,23);b.state=4;b.los=true;b.timer=0;b.step=0;b.goal=pos;b.sit=0;
  float first=0,second=0;int stage=0;
  bool record=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-rushclip")>=0;
  string folder=Application.dataPath+"/../../Gecit/Logs/Charge/";
  if(record)System.IO.Directory.CreateDirectory(folder);
  Time.captureFramerate=30;
  for(int i=0;i<82;i++){
   yield return new WaitForEndOfFrame();
   if(record)ScreenCapture.CaptureScreenshot(folder+i.ToString("D3")+".png");
   if(stage==0&&b.step>14.11f){first=b.body.localPosition.x;stage=1;ScreenCapture.CaptureScreenshot(Application.dataPath+"/../../Rush0.png");}
   if(stage==1&&b.step>17.24f){second=b.body.localPosition.x;stage=2;ScreenCapture.CaptureScreenshot(Application.dataPath+"/../../Rush1.png");}
  }
  Time.captureFramerate=0;
  Debug.Log(first*second<0&&b.sit>.75f?"PASS alternating crouch pursuit":"FAIL alternating crouch pursuit");
  b.state=0;b.root.position=b.home;b.los=false;
  Trace(pos+V(2,0,9),V(-.23f,0,-1).normalized);
  yield return new WaitForSeconds(4.98f);
  yield return new WaitForEndOfFrame();
  ScreenCapture.CaptureScreenshot(Application.dataPath+"/../../Trace.png");
  yield return new WaitForSeconds(.44f);
 }
}
