using UnityEngine;
using System.Collections;
using static UnityEngine.Mathf;
public partial class Pass{
 IEnumerator EncounterReel(Bird b){
 float start=clock;
 var initialMemory=shared;
 shared=new Memory();hunters.Clear();learned=false;
 pos=P(0,0);yaw=lag=0;pitch=-6;
 int shot=0;
 float nearest=999,offTrail=999,maxStep=0,maxGap=0;bool continuous=true;
 var prior=b.root.position;
 for(int i=0;i<1160;i++){
 clock+=.05f;
 speed=i<72||i>=228?cfg.walk:0;pos=P(0,pos.z+.05f*speed);
 yaw=lag=i>=130&&i<164?161:0;
 View(.05f);Hunt(b,Vector3.Distance(pos,b.root.position),.05f,i%2==0);
 var root=b.root.position;
 continuous&=b.root.gameObject.activeInHierarchy&&phantom.root.position==summit;
 maxStep=Max(maxStep,GroundRange(prior,root));
 maxGap=Max(maxGap,Abs(root.y-SnowHeight(root.x,root.z)));prior=root;
 var h=Brain(b);offTrail=Min(offTrail,Dist(b.root.position.x,b.root.position.z));nearest=Min(nearest,GroundRange(pos,b.root.position));
 if(i==88||i==151||i==176||i==340||i==195){
 Debug.Log("SHOT "+shot+" "+h.mode+" "+(clock-start)+" "+b.root.position);
 yield return Capture("Ridge"+shot++);}
 }
 Debug.Log((offTrail>=4.95f&&nearest>16&&Brain(b).meetings==0&&pos.z>80?"PASS ":"FAIL ")+"walking past observer m "+nearest+" off trail m "+offTrail);
 Debug.Log((continuous&&maxStep<=.226f&&maxGap<.001f?"PASS ":"FAIL ")+"continuous actor max horizontal step (50 ms) "+maxStep+" snow gap "+maxGap);
 replies=0;incidentUntil=0;lullAt=-100;speed=0;shared=initialMemory;clock=start;learned=false;hunters.Clear();lastMeeting=-100;
 b.warnings=b.state=end=0;b.seen=b.heat=b.rest=stress=0;b.los=false;b.tilt=0;b.sit=1;
 }
 void SpacingTests(System.Action<bool,string> verify){
 var a=birds[0];var b=birds[1];var pa=a.root.position;var pb=b.root.position;
 a.root.position=P(-5,31);b.root.position=P(5,31);pos=P(0,-12);
 var ha=Brain(a);var hb=Brain(b);ha.target=hb.target=P(0,31);
 float nearest=100;
 for(int i=0;i<100;i++){
 Advance(a,ha,26,.1f,.075f);Advance(b,hb,26,.1f,.075f);
 nearest=Min(nearest,GroundRange(a.root.position,b.root.position));}
 verify(nearest>=Space-.001f&&nearest<9,"simultaneous rush spacing m "+nearest);
 verify(!SweepFree(P(-7,31),P(7,31),P(0,31),Space),"swept crossing rejected");
 day=6;nextClose=0;ha.anger=hb.anger=7;a.seen=b.seen=6;a.los=b.los=true;
 verify(CloseAllowed(a,ha)&&!CloseAllowed(b,hb),"only one close encounter");
 ReleaseClose(a);verify(!CloseAllowed(b,hb),"recovery after close");
 day=1;nextClose=0;verify(!CloseAllowed(a,ha),"first day protected");
 a.root.position=pa;b.root.position=pb;
 incidentUntil=0;replies=0;speed=0;fade=jump=0;traceStart=-100;
 BeginReply(pos+V(20,0,30));var before=shared.heard;
 for(int j=0;j<100;j++){clock+=.1f;AnswerTick();}
 verify(replies==0&&traceStart>clock-10&&before==shared.heard,"unseen reply leaves tracks without alerting predators");
 }
}
