using UnityEngine;
using static UnityEngine.Mathf;
using System.Collections;
using System.Collections.Generic;
public partial class Pass {
 static bool Sprint(bool wants,float energy,bool active)=>wants&&energy>(active?.07f:.27f);
 const float Halt=3.04f;
 // Two weight transfers, separated by a held stare. Brake before the near-field inspection.
 static float RushRate(float t,float d){
  float brake=Sqrt(2*76*Max(0,d-Halt));
  if(t<.61f)return 0;
  if(t<1.02f)return Min(brake,18*SmoothStep(0,1,(t-.61f)/.12f)*SmoothStep(0,1,(1.02f-t)/.115f)*Clamp01((d-6)/2));
  if(t<1.34f)return 0;
  return Min(brake,29*SmoothStep(0,1,(t-1.34f)/.155f));
 }
 sealed class Motion{
  public Vector3 prior,shaft,velocity,flow,air,brace;public float shelter,sampleAt;
  public Vector3[] knees=new Vector3[2];
  public Reach[] fore=new Reach[2];
  public float copy,locked;public bool frozen;public Quaternion freeze;
  public Quaternion body,neck,head,arms;
  public float cycle,weight,brake,previousSpeed,hold,impulse,lastTouch,studyTime;
  public int previousState=-1;
  public Renderer[] surfaces;
  public MaterialPropertyBlock props=new MaterialPropertyBlock();
 }
 readonly Dictionary<Bird,Motion> tracks=new();
 static readonly int flowId=Shader.PropertyToID("_Trailing"),centerId=Shader.PropertyToID("_Spine");
 static float Ease(float dt,float tau)=>1-Exp(-dt/tau);
 int strikes;
 void Locomotion(Bird b,float dt,float d){
  if(!tracks.TryGetValue(b,out var m)){
   m=new Motion{prior=b.root.position,surfaces=b.root.GetComponentsInChildren<Renderer>(true)};
   tracks.Add(b,m);
  }
  var step=b.root.position-m.prior;step.y=0;
  bool reset=m.previousState<0||step.sqrMagnitude>9;
  if(reset){step=Vector3.zero;m.velocity=m.flow=Vector3.zero;m.previousSpeed=m.weight=m.brake=m.cycle=0;}
  var velocity=step/Max(dt,.0001f);
  float rate=velocity.magnitude;
  bool charge=b.state==4,study=b.state==5;
  float t=b.timer;
  float previous=m.cycle;
  // Stance duration scales with speed. Motion continues at the shoulder after each plant.
  m.cycle+=step.magnitude/Lerp(.79f,3.92f,SmoothStep(0,1,rate/21));
  m.weight=Lerp(m.weight,Clamp01(rate/.94f),Ease(dt,rate>.1f?.052f:.115f));
  m.brake=Max(m.brake*Exp(-dt*8),Clamp01((m.previousSpeed-rate)/Max(.001f,dt*92)));
  bool plant=Floor(m.cycle)>Floor(previous);
  bool stopped=m.previousSpeed>1.8f&&rate<=1.8f;
  if((plant||stopped)&&clock-m.lastTouch>.103f&&d<48){
   float side=FloorToInt(m.cycle)%2==0?-1:1;
   var contact=b.root.position+b.root.right*(.217f*side);
   contact.y=SnowHeight(contact.x,contact.z);
   float force=Clamp01(Max(rate,m.previousSpeed)*.054f+.18f);
   if(stopped)force=Max(force,m.brake);
   Kick(contact,force,b.root.forward);
   Play(1,contact,.24f+.44f*force);
   m.impulse=force;m.lastTouch=clock;strikes++;
  }
  m.impulse*=Exp(-dt*11);
  m.flow=Vector3.Lerp(m.flow,Vector3.ClampMagnitude(-velocity*.033f,.54f),Ease(dt,.109f));
  m.prior=b.root.position;m.previousSpeed=rate;

  Pose(b,dt,d);
  float load=charge?SmoothStep(0,1,(t-.29f)/.32f):0;
  float hold=charge?SmoothStep(0,1,(t-.91f)/.18f)*(1-SmoothStep(0,1,(t-1.31f)/.16f)):0;
  float flight=Clamp01(rate/15);
  float phase=m.cycle*PI;
  float swing=Sin(phase)*m.weight;
  float depth=study?1:load;
  if(charge)b.sit=load*.67f;
  m.hold=MoveTowards(m.hold,study?1:0,dt*(study?2.5f:1.9f));
  float a=m.hold*m.hold*(3-2*m.hold);
  m.studyTime=study?m.studyTime+dt:0;
  // The gaze changes first. The neck follows; only then does the weight shift.
  float eyeTime=m.studyTime;
  float focus=SmoothStep(0,1,(eyeTime-.41f)/.12f)-SmoothStep(0,1,(eyeTime-1.33f)/.21f);
  float follow=SmoothStep(0,1,(eyeTime-.54f)/.33f)-SmoothStep(0,1,(eyeTime-1.54f)/.42f);
  float lean=SmoothStep(0,1,(eyeTime-.68f)/.53f)-SmoothStep(0,1,(eyeTime-1.86f)/.48f);
  float sign=b.id==1?-1:1;
  float scanWeight=SmoothStep(0,1,(eyeTime-2.06f)/.54f);
  float examine=scanWeight*Sin(eyeTime*1.24f+b.id)*(.45f+.55f*Sin(eyeTime*.43f));
  var basePos=b.body.localPosition;
  if(charge||study){
   basePos=V(.042f*load,2.43f-.78f*depth,-.14f*depth);
   basePos.y-=.13f*flight+.102f*hold;
  }
  basePos+=V(.019f*swing,-.083f*m.impulse-.105f*m.brake+.061f*Abs(swing),.089f*m.brake);
  basePos=Vector3.Lerp(basePos,V(.034f+sign*.118f*lean,.124f*-lean+1.31f+.016f*Sin(clock*1.96f),-.055f+.13f*lean),a);
  var bodyRot=b.body.localRotation;
  var neckRot=b.neck.localRotation;
  var armRot=b.arms.localRotation;
  if(charge||study){
   bodyRot=Quaternion.Euler(Lerp(29*depth+8*flight+5*m.brake,19,a),3.4f*swing,-3*depth);
   neckRot=Quaternion.Euler(Lerp(10-15*load-6*flight,19+7*follow+2*Sin(clock*.98f),a),-2.7f*swing+sign*8*follow,2*depth-7*sign*follow);
   armRot=Quaternion.Euler(-24*depth+19*flight-19*m.brake-8*a,0,3*swing);
  }else{
   bodyRot*=Quaternion.Euler(m.weight*6,2*swing,0);
   neckRot*=Quaternion.Euler(-m.weight*4,-2*swing,0);
  }
  // The neck counterbalances the shoulder. The eyes settle before the torso.
  float attention=b.state==1||b.state==6?SmoothStep(0,1,Abs(b.tilt)/24):0;
  neckRot*=Quaternion.Euler(-5*attention,0,-.29f*b.tilt*attention);
  bodyRot*=Quaternion.Euler(3.5f*attention,0,-.08f*b.tilt*attention);

  var ground=b.root.position;
  var across=b.root.right*.52f;
  float crossSlope=SnowHeight(ground.x+across.x,ground.z+across.z)-SnowHeight(ground.x-across.x,ground.z-across.z);
  bodyRot*=Quaternion.Euler(0,0,Clamp(-crossSlope*16,-8,8));
  neckRot*=Quaternion.Euler(0,0,Clamp(crossSlope*13,-7,7));
  var baseHead=b.face.localRotation;
  if(!survey||staging){
   EchoPose(b,m,dt,d,ref basePos,ref neckRot,ref baseHead);
   if(charge){
    float stretch=flight*load;
    basePos.y-=.31f*stretch;
    bodyRot*=Quaternion.Euler(27*stretch,0,5*swing*stretch);
    armRot=Quaternion.Slerp(armRot,Quaternion.Euler(-75+28*Cos(phase*2),17*swing,11*swing),stretch);
    neckRot*=Quaternion.Euler(-31*stretch,0,0);
   }
  }
  if(b==runner||charge){
   float effort=b==runner?SmoothStep(0,1,(clock-burstAt-.16f)/.57f)*(1-SmoothStep(0,1,(clock-burstAt-1.76f)/.32f)):flight;
   float drive=effort*flight;
   basePos.y-=.42f*effort+.103f*drive*Cos(phase*2);
   basePos.z+=.26f*effort;
   bodyRot=Quaternion.Slerp(bodyRot,Quaternion.Euler(38+4*Cos(phase*2),6*swing,-5*swing),effort);
   neckRot=Quaternion.Slerp(neckRot,Quaternion.Euler(-31,-6*swing,5*swing),effort);
   armRot=Quaternion.Slerp(armRot,Quaternion.Euler(-37+17*Sin(phase*2),24*swing,9*swing),effort);
  }
  float blend=reset?1:Ease(dt,.081f);
  if(reset)m.shaft=basePos;
  m.shaft=Vector3.SmoothDamp(m.shaft,basePos,ref m.velocity,.096f,7,dt);
  m.body=Quaternion.Slerp(m.body,bodyRot,blend);
  m.neck=Quaternion.Slerp(m.neck,neckRot,reset?1:Ease(dt,.065f));
  m.arms=Quaternion.Slerp(m.arms,armRot,reset?1:Ease(dt,.132f));
  b.body.localPosition=m.shaft;b.body.localRotation=m.body;b.neck.localRotation=m.neck;b.arms.localRotation=m.arms;

  Vector3 localDir=b.root.InverseTransformDirection(velocity.normalized);
  for(int j=0;j<2;j++){
   float side=2*j-1;
   float u=Repeat((m.cycle+j)*.5f,1);
   // Keep one leg planted while the trailing leg clears the snow.
   float arc=u<.5f?0:Sin((u-.5f)*2*PI);
   float stride=u<.5f?1-4*u:SmoothStep(-1,1,(u-.5f)*2);
   var knee=b.knees[j].localPosition;
   if(charge||study)knee=V(side*(.19f+.13f*a),.88f-.087f*load,.17f*load+.42f*a);
   else knee.z-=.16f*Cos(b.step+j*PI);
   var offset=localDir*(stride*Lerp(.32f,.55f,flight)*m.weight);
   var foot=b.root.TransformPoint(knee+offset);
   float slope=Clamp((SnowHeight(foot.x,foot.z)-b.root.position.y)/b.root.localScale.y,-.47f,.47f);
   knee+=offset+Vector3.up*(arc*m.weight*(.17f+.11f*flight)+slope);
   m.knees[j]=Vector3.Lerp(m.knees[j],knee,reset?1:Ease(dt,.038f));
   b.knees[j].localPosition=m.knees[j];
  }
  var aim=b.goal+Vector3.up*(study&&b.los?cam.transform.position.y-pos.y:1.49f)-b.face.position;
  if((charge||study||b==runner)&&aim.sqrMagnitude>.01f){
   var look=Quaternion.LookRotation(aim)*Quaternion.Euler(-17+3*a,0,6+23*hold+a*(9+6*Sin(clock*.72f)+.64f*b.tilt));
   baseHead=Quaternion.Inverse(b.face.parent.rotation)*look;
  }
  m.head=Quaternion.Slerp(m.head,baseHead,reset?1:Ease(dt,charge?.032f:.106f));
  b.face.localRotation=m.head;
  WindResponse(b,m,dt);
  ReachSnow(b,m,dt,flight);
  var p=b.root.position;
  float dx=SnowHeight(p.x+.5f,p.z)-SnowHeight(p.x-.5f,p.z);
  float dz=SnowHeight(p.x,p.z+.5f)-SnowHeight(p.x,p.z-.5f);
  m.props.SetVector("_FloorPlane",new Vector4(p.x,p.z,dx,dz));
  m.props.SetVector(flowId,m.flow);
  m.props.SetVector(centerId,new Vector4(b.body.position.x,b.root.position.y,b.body.position.z,1));
  foreach(var limb in m.fore)if(limb!=null&&limb.weight>.01f)limb.surface.SetPropertyBlock(m.props);
  foreach(var r in m.surfaces)if(r.gameObject.activeInHierarchy)r.SetPropertyBlock(m.props);
  m.previousState=b.state;
 }


 IEnumerator RushCheck(){
  var b=birds[0];var l=ledges[b];
  pos=P(0,l.edge.z-22);yaw=Atan2(l.edge.x,22)*Rad2Deg;pitch=-8;
  b.root.position=l.edge;b.goal=pos;b.sit=0;b.state=1;
  yield return new WaitForSeconds(.65f);
  b.state=4;b.los=true;b.timer=0;b.step=0;b.trigger=0;
  bool record=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-rushclip")>=0;
  string folder=Application.dataPath+"/../../Gecit/Logs/Flight/";
  if(record)System.IO.Directory.CreateDirectory(folder);
  Time.captureFramerate=30;float maxJump=0;var prevHead=b.face.position;float maxBend=0;
  Vector3 hold=Vector3.zero;bool stopped=false,closed=false;
  for(int i=0;i<146;i++){
   yield return new WaitForEndOfFrame();
   if(i>4)maxJump=Max(maxJump,Abs(b.face.position.y-prevHead.y));prevHead=b.face.position;maxBend=Max(maxBend,tracks[b].brace.magnitude);
   if(i==32)hold=b.root.position;
   if(i==37)stopped=(hold-b.root.position).sqrMagnitude<.0001f&&b.body.localPosition.y<1.94f;
   if(i==69)closed=(hold-b.root.position).magnitude>6;
   if(record)ScreenCapture.CaptureScreenshot(folder+i.ToString("D3")+".png");
   else if(i==32||i==52)ScreenCapture.CaptureScreenshot(Application.dataPath+"/../../Rush"+(i==32?0:1)+".png");
  }
  Time.captureFramerate=0;
  Debug.Log((maxJump<.47f&&maxBend>.12f?"PASS ":"FAIL ")+"head vertical delta "+maxJump+" wind response "+maxBend);
  Debug.Log(stopped&&closed?"PASS fixed pause and second rush":"FAIL fixed pause and second rush");
  b.state=0;b.root.position=b.home;b.los=false;pos=P(0,0);yaw=0;
  Trace(pos+V(2,0,9),V(-.23f,0,-1).normalized);
  yield return new WaitForSeconds(4.98f);
  yield return new WaitForEndOfFrame();
  ScreenCapture.CaptureScreenshot(Application.dataPath+"/../../Trace.png");
  yield return new WaitForSeconds(.44f);
 }
}
