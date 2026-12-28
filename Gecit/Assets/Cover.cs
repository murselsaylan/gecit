using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public partial class Pass {
 class Ledge {
  public Vector3 hidden,edge,eye,stone;
  public float start=-100,next;
  public bool alerted;
 }
 readonly Dictionary<Bird,Ledge> ledges=new();
 readonly Vector3[] screens=new Vector3[4];
 void Outcrops(){
  var saved=Random.state; Random.InitState(728);
  for(int i=0;i<4;i++){
   float z=new float[]{47,351,485,755}[i];
   float side=i%2==0?1:-1;
   float x=PathX(z,i==1);
   screens[i]=V(x+side*9.8f,side,z);
   Rock(x+side*9.8f,z,3.5f,8.8f,0);
  }
  Random.state=saved;
  Physics.SyncTransforms();
 }
 Bird Ambush(int i,int profile,float scale){
  var s=screens[i];float side=s.y;
  float eyeZ=i==0?0:s.z-26;
  var eye=P(PathX(eyeZ,i==1),eyeZ,1.715f);
  var ledge=new Ledge{eye=eye,stone=P(s.x,s.z,1.8f)};
  float best=-1000;
  // Search actual mesh silhouettes, from the trail toward the far shoulder.
  for(int j=0;j<9;j++){
   float z=s.z+4.9f+j*.38f;
   var center=PathX(z,i==1);
   Vector3 edge=Vector3.zero;
   for(int n=0;n<51;n++){
    var p=P(center+side*(5.2f+n*.155f),z);
    if(Dist(p.x,p.z)<5||!Clear(p)){edge=Vector3.zero;continue;}
    bool exposed=Visible(eye,p+Vector3.up*2.55f)&&Visible(eye,p+Vector3.up*3.85f);
    if(exposed){edge=p;continue;}
    if(edge==Vector3.zero||Physics.CheckSphere(p+Vector3.up,.68f))continue;
    float width=Abs(p.x-edge.x);
    if(width<1.05f||width>4||!Physics.Linecast(eye,p+Vector3.up*2.55f)||Visible(eye,p+Vector3.up*4.55f))continue;
    float score=-Abs(width-1.85f)-.18f*j-.13f*Abs(edge.x-center)+.45f*(Visible(eye,edge+Vector3.up)?0:1);
    if(score<=best)continue;
    best=score;ledge.hidden=p;ledge.edge=P(edge.x-side*Min(.79f,Max(.13f,Abs(edge.x-center)-5.11f)),z);
   }
  }
  if(best<-900){
   Debug.LogWarning("Cover fallback "+i);
   ledge.hidden=P(s.x+side*1.4f,s.z+5.6f);ledge.edge=P(s.x-side*3.8f,s.z+5.6f);
  }
  var b=Make(profile,ledge.hidden.x,ledge.hidden.z,scale);b.home.y=SnowHeight(b.home.x,b.home.z);b.root.position=b.home;ledges.Add(b,ledge);
  b.goal=eye;return b;
 }
 float hush;
 void WatchLedge(Bird b,float distance,float dt){
  if(survey||b.state==4||b.state==5||b.state==6||distance>100)return;
  var ledge=ledges[b];
  if(distance<54&&clock>ledge.next&&b.rest<=clock){
   ledge.start=clock;ledge.next=clock+incidents.Next(16,28);
   ledge.alerted=false;
   Strange(ledge.stone,b.id);
  }
  float age=clock-ledge.start;
  if(age>=0&&age<6)hush=Max(hush,Sin(PI*age/6)*.74f);
  bool expose=age>1.55f&&age<7.8f||b.alarm>0||b.seen>.25f||b.heat>.5f;
  var goal=expose?ledge.edge:b.home;
  var p=Vector3.MoveTowards(b.root.position,goal,dt*(expose?1.42f:2.28f));
  b.root.position=P(p.x,p.z);
  if(!ledge.alerted&&age>7.8f&&age<9){
   ledge.alerted=true;Voice(14,ledge.stone,.17f,.84f,0,false);
  }
 }
 void ResetLedge(Bird b){
  var l=ledges[b];l.start=-100;l.next=clock+8;l.alerted=false;
 }
 void Strange(Vector3 source,int index){
  int id=12+(index+incidents.Next(3))%3;
  float pitch=.8f+.035f*incidents.Next(10);
  Play(id,source,.81f);
  var opposite=pos-source;opposite.y=0;
  Voice(id,pos+opposite.normalized*18+Vector3.up*3,.135f,pitch,1.75f,false);
 }
}
