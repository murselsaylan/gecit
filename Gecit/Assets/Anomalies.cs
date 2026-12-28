using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 // Environmental events have no access to damage, chase states or shared perception.
 float nextIncident=19,traceStart=-60,reverseUntil,windTime;
 int lastEvent=-1,traceIndex;
 Vector3 trailStart,trailDir;
 readonly System.Random incidents=new System.Random();
 static readonly int printData=Shader.PropertyToID("_PrintData"),printAge=Shader.PropertyToID("_PrintAge");
 void Trace(Vector3 origin,Vector3 dir){
  trailStart=origin;trailDir=dir;traceIndex=0;traceStart=clock;
  snow.SetVector(printData,new Vector4(origin.x,origin.z,dir.x,dir.z));
 }
 void Uncanny(float dt){
  float age=clock-traceStart;
  snow.SetFloat(printAge,age);
  if(age<6&&age>=traceIndex*.59f&&traceIndex<9){
   var p=trailStart+trailDir*(traceIndex*.83f);
   Voice(1,P(p.x,p.z,.08f),.21f,.69f+.065f*(traceIndex%2),0,false);
   if(traceIndex==0&&subs&&notice<=0)Say("Yakında kar eziliyor",1.9f);
   traceIndex++;
  }
  float reverse=Clamp01(reverseUntil-clock);
  windTime+=dt*(1-1.95f*reverse);
  spindrift.SetFloat("_DriftTime",windTime);
  AnswerTick();EchoTick();if(clock<nextIncident||!CanUnsettle())return;

  int id=SelectEvent();previousEvent=lastEvent;incidentUntil=clock+9;
  lastEvent=id;nextIncident=clock+incidents.Next(12,23)/Max(.86f,rules.pressure[day-1])+Psyche*.67f;
  float side=incidents.Next(2)==1?1:-1;
  var forward=Quaternion.Euler(0,yaw,0)*Vector3.forward;
  var right=Vector3.Cross(Vector3.up,forward)*side;
  switch(id){
   case 0:
    Play(9,pos+right*18+forward*9+Vector3.up*5,.56f);
    break;
   case 1:
    var origin=pos+forward*10+right*3;
    Trace(origin,(-forward-.31f*right).normalized);
    break;
   case 2:
    Play(10,pos-forward*4+right*1.8f+Vector3.up*1.36f,.42f);
    break;
   case 3:
    reverseUntil=clock+5.8f;
    Play(11,pos+right*13+Vector3.up*2,.39f);
    break;
   case 4:
    Strange(pos+right*12-forward*4+Vector3.up*2,incidents.Next(3));break;
   case 6:StartEcho(right,forward);break;
   case 7:lullAt=clock;lullLength=incidents.Next(6,10);break;
   default:
    // The same vowel arrives twice from opposite sides, with no radio response required.
    Play(3,pos+right*28+forward*2,.37f);
    Voice(3,pos-right*12-forward*5,.16f,.92f,2.85f,false);
    break;
  }
 }
}
