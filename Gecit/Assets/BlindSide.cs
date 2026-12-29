using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass {
 readonly AudioClip[] calls=new AudioClip[3];
 readonly Transform[] future=new Transform[15];
 readonly Transform[] signs=new Transform[2];
 AudioSource slopeVoice,secondReply;
 readonly Vector4[] bootRims=new Vector4[8];
 float breathReserve=1,needleBias,witnessDue,stillAt,focusHeld;
 int witnessDay=-1,warningCount,forecastMarks;
 bool holdingBreath,exhausted,signsPlaced;
 Vector3 escapeVector,listenPoint;
 Bird magnetic;
 void SetupBlind(){
 for(int i=0;i<3;i++)calls[i]=Resources.Load<AudioClip>("Slope"+i);
 for(int i=0;i<future.Length;i++)future[i]=NewTread();
 for(int i=0;i<2;i++){
 signs[i]=Show(transform,closeCrag[2],stone,V(0,-400,0),"İkiz");
 signs[i].localScale=V(1.2f,1.83f,1.35f);
 signs[i].localRotation=Quaternion.Euler(-9,36,18);}
 slopeVoice=Node("Sırt",transform,Vector3.zero).gameObject.AddComponent<AudioSource>();
 slopeVoice.spatialBlend=1;slopeVoice.minDistance=8;slopeVoice.maxDistance=97;slopeVoice.dopplerLevel=0;
 slopeVoice.gameObject.AddComponent<AudioLowPassFilter>().cutoffFrequency=1400;
 BuildHiker();}
 bool Outside(Vector3 q)=>Vector3.Dot(cam.transform.forward,(q-cam.transform.position).normalized)<-.05f;
 void LeaveSigns(){
 var side=Vector3.Cross(Vector3.up,heading);
 int placed=0;
 for(int i=0;i<2;i++){
 var q=pos-heading*(10+i*15)+side*(i==0?4:-5);
 for(int j=0;j<9;j++){
 var p=P(q.x+side.x*(i==0?j:-j),q.z+side.z*(i==0?j:-j));
 if(!Outside(p)||Dist(p.x,p.z)<3||!Clear(p)||!Standable(p))continue;
 if(signs[i].position.y>-300&&!Outside(signs[i].position))break;
 if(signs[i].position.y>-300)blocks.Remove(V(signs[i].position.x,1.55f,signs[i].position.z));
 blocks.Add(V(p.x,1.55f,p.z));signs[i].position=p+Vector3.up*.23f;placed++;break;}}
 signsPlaced=placed==2;}
 void FutureSteps(){
 forecastMarks=0;
 var dir=-heading;
 for(int i=0;i<future.Length;i++){
 float side=i%2==0?1:-1;
 var q=pos+dir*(3+i*.72f)+Vector3.Cross(Vector3.up,dir)*(.115f*side+.37f*Sin(i*.26f));
 if(!Outside(q)||!Clear(q)||!Standable(q))continue;
 if(future[i].position.y>-200&&!Outside(future[i].position))continue;
 q.y=SnowHeight(q.x,q.z);PlaceTread(future[i],q,Quaternion.LookRotation(dir)*Quaternion.Euler(0,side*7,0),side);forecastMarks++;}}
 void BeginBlind(){
 slopeVoice.Stop();focusHeld=0;
 if(hint==Hint.Shelter&&sentinel!=null){
 var b=sentinel;escapeVector=b.root.position-pos;escapeVector.y=0;escapeVector.Normalize();
 hintSpot=pos-heading*16+Vector3.up*2;
 untilHint=clock+13;witnessDue=clock+95;hushUntil=clock+8;magnetic=b;}
 if(hint==Hint.Twins)LeaveSigns();
 if(hint==Hint.Ahead)FutureSteps();
 if(hint==Hint.Double)ShowHiker();
 if(hint==Hint.Murmur||hint==Hint.Call||hint==Hint.Howl){
 bool scream=hint==Hint.Howl;
 listenPoint=pos-heading*(scream?49:10)+cam.transform.right*4;
 slopeVoice.transform.position=listenPoint+Vector3.up;
 slopeVoice.clip=scream?cries[1]:calls[hint==Hint.Murmur?2:1];
 slopeVoice.volume=scream?cryVolume*.64f:hint==Hint.Murmur?.15f:.37f;
 slopeVoice.pitch=scream?.86f:.92f;
 slopeVoice.Play();}}
 void Warning(){
 if(receiver.isPlaying||voiceMimicking)return;
 receiver.clip=calls[0];receiver.pitch=.94f;receiver.volume=.48f;receiver.panStereo=.23f;
 receiver.Play();gate=Max(gate,clock+receiver.clip.length/.94f+.4f);warningCount++;hintStage=2;}
 void BlindTick(float dt){
 if(witnessDay!=day){witnessDay=day;witnessDue=clock+2;magnetic=null;}
 if(!survey&&zoomed&&clock>witnessDue&&exchange<0&&beat<0&&runner==null&&!voiceMimicking&&(!HintActive||hint!=Hint.Shelter)){
 var b=Observer();
 if(b!=null&&Vector3.Dot(cam.transform.forward,(b.face.position-cam.transform.position).normalized)>.96f){
 focusHeld+=dt;if(focusHeld>.56f)BeginHint(Hint.Shelter);}
 else focusHeld=0;}
 if(speed>.18f)stillAt=clock;
 if(!survey&&holdingBreath&&clock-stillAt>1&&clock>nextHint&&!HintActive&&exchange<0&&beat<0)BeginHint(Hint.Breath);
 float age=clock-hintAt;
 if(HintActive&&hint==Hint.Shelter&&sentinel!=null){
 if(age>5.1f&&hintStage==0)hintStage=1;
 if(hintStage==1&&((age>5.4f&&Vector3.Dot(cam.transform.forward,heading)<-.36f)||age>9))Warning();}
 if(HintActive&&hint==Hint.Howl&&slopeVoice.isPlaying){
 float t=slopeVoice.time/slopeVoice.clip.length;
 slopeVoice.transform.position=Vector3.Lerp(listenPoint,pos-heading*2.8f,t*t*1.4f)+Vector3.up*1.7f;
 if(t>.84f)slopeVoice.Stop();}
 if(hiker.gameObject.activeSelf)MoveHiker(dt);
 float target=0;
 if(magnetic!=null&&clock<witnessDue-47){
 var v=magnetic.root.position-pos;target=Atan2(v.x,v.z)*Rad2Deg;}
 needleBias=MoveTowardsAngle(needleBias,target,dt*66);
 }
 void Regulate(float dt){
 HoldInput(dt,!survey&&collected&&Key(KeyCode.B)&&!running);}
 void HoldInput(float dt,bool pressed){
 if(!pressed&&breathReserve>.42f)exhausted=false;
 holdingBreath=pressed&&!exhausted;
 breathReserve=Clamp01(breathReserve+dt*(holdingBreath?-.142f:.078f));
 if(breathReserve<=0)exhausted=true;
 if(holdingBreath)lungs.volume=0;else if(exhausted)lungs.volume=Max(lungs.volume,.34f);}
 void BlindChecks(System.Action<bool,string> verify){
 for(int i=0;i<60;i++)HoldInput(.1f,true);
 verify(holdingBreath&&lungs.volume==0,"breath held six seconds");
 for(int i=0;i<20;i++)HoldInput(.1f,true);
 verify(!holdingBreath&&exhausted&&lungs.volume>.3f,"automatic breath recovery");
 for(int i=0;i<145;i++)HoldInput(.1f,false);
 verify(!exhausted&&breathReserve>.99f,"breath reserve restored");
 verify(calls[0]&&calls[1]&&calls[2]&&slopeVoice.spatialBlend==1,"three calls and spatial source");
 bool oldUp=up;int oldTool=tool,oldIndex=imitation;
 up=false;tool=1;imitation=1;fragment=new float[24000];Replay(16000,1);
 verify(secondReply&&secondReply.clip==echoSource.clip,"two directions one RAM clip");
 SilenceMic();verify(!secondReply&&!echoSource,"both directions purged");
 imitation=oldIndex;tool=oldTool;up=oldUp;}
 void ClearBlind(){
 slopeVoice.Stop();magnetic=null;needleBias=0;hiker.gameObject.SetActive(false);
 foreach(var t in signs){blocks.Remove(V(t.position.x,1.55f,t.position.z));t.position=V(0,-400,0);}
 foreach(var t in future)t.position=V(0,-400,0);}
}
