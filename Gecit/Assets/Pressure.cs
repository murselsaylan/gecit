using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 float travelled,restTime,runTime,pulseDue,beatTime;
 int beat=-1,sequence=-1,series;
 Vector3 axis,across,origin;
 readonly Vector4[] dents=new Vector4[16];
 static readonly int dentsId=Shader.PropertyToID("_Crossing");
 static readonly int anomalyId=Shader.PropertyToID("_Disturbance");
 void EndStrange(){
 ClearHollow();beat=-1;Shader.SetGlobalVector(anomalyId,Vector4.zero);
 System.Array.Clear(dents,0,dents.Length);snow.SetVectorArray(dentsId,dents);}
 void StartStrange(int kind){
 sequence=kind;series++;beat=0;beatTime=clock;origin=pos;
 axis=Quaternion.Euler(0,yaw,0)*Vector3.forward;
 across=Vector3.Cross(Vector3.up,axis)*(series%2==0?1:-1);
 lullAt=clock;lullLength=kind==0?8:6;incidentUntil=clock+11;
 runTime=restTime=travelled=0;stress=Clamp01(stress+.11f);
 pulseDue=clock+incidents.Next(21,33);
 if(kind>=4)OpenHollow();
 if(kind==0){
 // The chase crosses the projected path. Its world-space course is fixed at the first sound.
 origin+=axis*(running?19:8)-across*8;
 Voice(14,origin,.49f,.57f,0,false);}
 if(kind==1){
 Voice(4,pos,.22f,.73f,0,true);
 Voice(12,origin-axis*13+across*4,.5f,.67f,.49f,false);}
 if(kind==2){origin+=axis*6;Voice(8,origin+across*23,.6f,.58f,0,false);}
 if(kind==3){Voice(10,origin-axis*3,.41f,.78f,0,false);}
 }
 void PressureTick(float dt){
 if(jump>0||day==9||voiceMimicking||fade>0){
 if(beat>=0)EndStrange();return;}
 travelled+=speed*dt;runTime=running?runTime+dt:0;restTime=speed<.15f?restTime+dt:0;
 if(exchange<0&&runner==null&&beat<0&&clock>=pulseDue&&clock-lastMeeting>7&&quiet>.36f&&replies==0){
 bool firstEvent=series==0;
 if((firstEvent||clock>=incidentUntil)&&(travelled>(firstEvent?9:28)||runTime>2.1f||restTime>3.5f||clock>pulseDue+7)){
 int next=firstEvent?4:series==1?6:series==2?5:running?0:restTime>2?(series%2==0?6:3):tool==4||up?1:day%2==0?5:2;
 if(next==sequence)next=(next+incidents.Next(1,7))%7;
 StartStrange(next);}}
 if(beat<0)return;
 float age=clock-beatTime;
 if(age>10){EndStrange();return;}
 if(sequence>=4){Hollow(age);return;}
 if(sequence==0){
 if(beat<16&&age>=.92f+beat*.244f-.0063f*beat*beat){
 var p=origin+across*(beat*1.14f)+axis*(.22f*(beat%2==0?1:-1)+Sin(beat*.37f)*.85f);
 p.y=SnowHeight(p.x,p.z);
 dents[beat]=new Vector4(p.x,p.z,1,clock);
 snow.SetVectorArray(dentsId,dents);
 Kick(p,.94f+.16f*Sin(beat),across);
 Voice(1,p,.47f+.16f*Sin(beat*1.6f),.83f+.085f*Cos(beat),0,false);
 beat++;}
 if(beat==16&&age>4.1f){
 bool turned=Vector3.Dot(cam.transform.forward,across)>.42f;
 if(!turned)Cry(1,origin+across*12+Vector3.up);
 Voice(turned?10:13,turned?origin:origin+across*17,.42f,.64f,0,false);
 beat++;}}
 if(sequence==1){
 if(beat==0&&age>2.1f){
 bool reply=ptt>0||micLevel>=2;
 Voice(reply?5:3,reply?origin+across*7:origin+axis*20,.49f,reply?.64f:.85f,0,false);
 radio=clock;beat++;}
 if(beat==1&&age>4.65f){Voice(4,pos,.23f,.52f,0,true);beat++;}}
 if(sequence==2){
 float power=SmoothStep(0,1,age/1.5f)*SmoothStep(0,1,(7-age)/2.4f);
 var at=origin+across*(age-3.5f)*12;
 Shader.SetGlobalVector(anomalyId,new Vector4(at.x,at.z,power,age));
 if(age>3.4f&&beat==0){Voice(13,origin+Vector3.up*20,.55f,.47f,0,false);beat++;}}
 if(sequence==3){
 if(beat==0&&(age>3||Vector3.Dot(cam.transform.forward,axis)<.25f||speed>1)){
 var q=origin+(speed>1?-axis:axis)*6+across*2;
 Trace(q,(origin-q).normalized);Voice(12,q,.32f,.68f,1.12f,false);beat++;}}
 }
 void PressureChecks(System.Action<bool,string> verify){
 int previous=end;var memory=shared;day=2;quiet=1;replies=0;fade=jump=0;
 for(int k=0;k<7;k++){
 StartStrange(k);
 for(int j=0;j<190;j++){clock+=.04f;PressureTick(.04f);}
 verify(beat==(k==0?17:k==1?2:k==4?3:k>=5?4:1)&&end==previous&&memory==shared,"nonlethal sequence "+k);
 EndStrange();}
 }
}
