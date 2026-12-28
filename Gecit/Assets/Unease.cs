using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 float lullAt=-100,lullLength,echoAt=-1,echoDeadline,incidentUntil,recentFoot,echoStride;
 int echoes;
 Vector3 echoPoint,echoForward;
 float WindDip(){
 float age=clock-lullAt;
 if(age<0||age>=lullLength)return 0;
 return SmoothStep(0,1,age/1.6f)*SmoothStep(0,1,(lullLength-age)/2.15f);}
 void StartEcho(Vector3 right,Vector3 forward){
 // Keep the sound in world space when the listener turns around.
 echoPoint=pos+right*6.8f-forward*4;
 echoForward=forward;echoes=3;echoDeadline=clock+6;
 echoStride=Clamp(recentFoot,.31f,.83f);
 echoAt=clock+echoStride*.61f;}
 void EchoTick(){
 if(echoAt<0)return;
 if(clock>echoDeadline||quiet<.64f||clock-lastMeeting<7||voiceMimicking){
 echoAt=-1;return;}
 if(clock<echoAt)return;
 Vector3 ear=cam.transform.position;
 if(Vector3.Dot((echoPoint-ear).normalized,cam.transform.forward)>.82f){echoAt=-1;return;}
 Voice(1,P(echoPoint.x,echoPoint.z,.1f),.23f,.76f+.056f*echoes,0,false);
 echoPoint+=echoForward*.72f;
 echoAt=--echoes<=0||speed<.18f?-1:clock+echoStride;
 }
 bool CanUnsettle()=>!survey&&collected&&!voiceMimicking&&clock>incidentUntil&&clock-lastMeeting>8&&quiet>.73f&&fade<=0&&jump<=0;
 int previousEvent=-1;
 int SelectEvent(){
 if(lastEvent<0)return day switch{1=>0,2=>6,3=>2,4=>5,5=>4,6=>3,7=>1,8=>6,9=>7,_=>3};
 int id=incidents.Next(8);
 for(int i=0;i<8;i++,id=(id+1)%8){
 if(id==lastEvent||id==previousEvent)continue;
 if(id==6&&speed<.33f||id==2&&running)continue;
 return id;}
 return 7;}
 void UneaseTests(System.Action<bool,string> verify){
 int a=lastEvent,c=previousEvent;
 bool unique=true;
 for(int i=0;i<120;i++){
 int id=SelectEvent();unique&=id!=lastEvent&&id!=previousEvent;
 previousEvent=lastEvent;lastEvent=id;}
 verify(unique,"director avoids previous two events");
 lastEvent=a;previousEvent=c;
 lullAt=clock-3;lullLength=7;verify(WindDip()>.98f,"wind falls gradually");
 lullAt=clock-9;verify(WindDip()==0,"wind returns");
 var b=birds[0];var h=Brain(b);var saved=b.root.position;
 learned=true;h.Set(Intent.Ignore,saved);h.heard=h.seen=clock-18;b.los=false;
 h.age=12;Hunt(b,19,.04f,false);
 verify(b.state==0&&h.mode==Intent.Ignore,"lost trail stays cold");
 h.departed=false;b.root.position=P(0,42);pos=P(0,2);yaw=lag=pitch=0;View(.05f);
 h.Set(Intent.Stalk,pos);b.los=true;h.seen=clock;h.anger=0;
 Locomotion(b,.05f,16);cam.transform.LookAt(b.face);var from=b.root.position;Hunt(b,40,.05f,false);
 verify(b.root.position==from,"stalker freezes in peripheral gaze");
 cam.transform.rotation=Quaternion.Euler(0,180,0);Hunt(b,40,.05f,false);
 verify((b.root.position-from).magnitude>.15f,"stalker closes behind back");
 h.Set(Intent.Inspect,pos);float delay=h.hesitate;h.Set(Intent.Retreat,saved);h.Set(Intent.Inspect,pos);
 verify(Abs(delay-h.hesitate)>.4f,"variable feint timing");
 b.root.position=saved;SpacingTests(verify);}
}
