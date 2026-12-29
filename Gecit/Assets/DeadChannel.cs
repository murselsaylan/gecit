using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 readonly AudioClip[] rxClips=new AudioClip[10];
 static readonly string[] rxText={"Sesimi alıyor musun?","Cevap verme.","Bir kişi daha var.","Sen durdun. O hâlâ yürüyor.","Beni duyuyorsan iki kere bas.","Şimdi de senin sesinle.","Sakın dönme.","Bana bakıyor.","Bir daha.","Duydum."};
 AudioSource receiver,farReply;
 int exchange=-1,rxStage,presses,turns,rxDay,lastRx=-1,words;
 float rxAt,dueRx=-1,burstAt=-100,nextBurst,runLength;
 Bird runner;
 Vector3 runGoal,returnPoint;
 bool response;
 void SetupChannel(){
 SetupCry();
 receiver=Node("Alıcı",transform,Vector3.zero).gameObject.AddComponent<AudioSource>();
 farReply=Node("Yamaç",transform,Vector3.zero).gameObject.AddComponent<AudioSource>();
 farReply.spatialBlend=1;farReply.minDistance=9;farReply.dopplerLevel=0;
 farReply.gameObject.AddComponent<AudioLowPassFilter>().cutoffFrequency=1760;
 farReply.gameObject.AddComponent<AudioEchoFilter>().delay=267;
 for(int i=0;i<10;i++)rxClips[i]=Resources.Load<AudioClip>("RX"+i);}
 void SpeakRx(int id,bool outside=false){
 var s=outside?farReply:receiver;
 if(outside)s.transform.position=pos+Quaternion.Euler(0,yaw+159,0)*V(0,1.6f,7);
 s.clip=rxClips[id];s.pitch=outside?.79f:1+.026f*Sin(clock*1.7f);
 s.volume=outside?.52f:tool==4&&up?.69f:.51f;
 s.panStereo=outside?0:.32f;
 s.Play();words++;
 if(subs&&notice<=0)Say((outside?"":"Telsiz • ")+rxText[id],2);}
 float replyDue,followDue,endRx;
 void PressChannel(){
 radio=clock;
 if(exchange>=0){presses++;replyDue=Max(replyDue,clock+Between(.7f,2.4f));}
 else dueRx=clock+Between(3,12);}
 void Dispatch(int kind){
 exchange=lastRx=kind;rxStage=presses=0;rxAt=clock;
 turns++;replyDue=clock+Between(3.4f,7.6f);
 followDue=Between(2.7f,6.8f);endRx=clock+Between(15,23);
 incidentUntil=Max(incidentUntil,endRx+Between(2,10));
 SpeakRx(kind==0?0:kind==1?4:2);}
 void ChannelTick(){
 if(day==9||!collected||jump>0||fade>0||rxDay!=day||voiceMimicking){
 if(exchange>=0||rxDay!=day){receiver.Stop();farReply.Stop();exchange=-1;dueRx=-1;}
 if(jump>0||fade>0||!collected||rxDay!=day)runner=null;
 rxDay=day;return;}
 if(dueRx<0)dueRx=clock+Between(8,23);
 if(exchange<0){
 if(clock<dueRx||beat>=0||HintActive||clock<incidentUntil||ptt>0||quiet<.46f||runner!=null)return;
 int kind=avoidRadio>2?1:incidents.Next(3);
 if(kind==lastRx)kind=(kind+incidents.Next(1,3))%3;
 Dispatch(kind);return;}
 if(clock>endRx){
 exchange=-1;dueRx=clock+Between(33,78)+stress*20;return;}
 if(clock<replyDue||ptt>0||rxStage>1)return;
 if(rxStage++==0){
 response=presses>0;replyDue=clock+followDue;
 if(exchange==0){
 if(response)SpeakRx(9);
 else if(incidents.Next(3)>0)Voice(10,pos-cam.transform.forward*3,.19f,.89f,0,false);}
 if(exchange==1){
 for(int j=0;j<Clamp(presses,1,4);j++)Voice(4,pos-cam.transform.right*6,.18f,.82f,j*strideTime,false);
 if(presses==1)SpeakRx(8,true);}
 if(exchange==2){
 if(stoppedFor>1.2f)SpeakRx(3,true);
 else if(response)SpeakRx(7,true);}
 return;}
 if(exchange==0&&response&&day>=3&&stress<.73f&&incidents.Next(5)==0)StartRun();
 else if(exchange==1&&presses>=2)SpeakRx(9,true);
 else if(exchange==2&&foot>=10&&turnsBack>1)TwinTrail();
 else if(!response&&day>=2&&incidents.Next(3)==0)SpeakRx(0,true);
 }
  void StartRun(){
 if(clock<nextBurst||runner!=null||closeHunter!=null)return;
 float best=59;
 foreach(var b in birds){
 float d=GroundRange(pos,b.root.position);
 if(d<19||d>=best||!b.los||Vector3.Dot(cam.transform.forward,(b.face.position-cam.transform.position).normalized)<.77f)continue;
 runner=b;best=d;}
 if(runner==null)return;
 burstAt=clock;nextBurst=clock+72;runLength=0;
 returnPoint=runner.root.position;runGoal=pos;
 Brain(runner).departed=false;}
 bool Feint(Bird b,Hunter h,float dt){
 if(b!=runner)return false;
 float t=clock-burstAt;
 b.goal=runGoal;b.state=1;b.tilt=0;
 if(t<.64f)return true;
 if(t<1.77f){
 if(t>=.89f&&t-dt<.89f)Cry(0,b.face.position,b);
 float sprint=SmoothStep(0,1,(t-.64f)/.29f);
 var p=b.root.position;
 h.target=Vector3.Lerp(runGoal,returnPoint,.52f*Clamp01(1-(t-.64f)/.77f));
 h.target.x=runGoal.x;
 Advance(b,h,(response?19:15)*sprint,13.6f,dt);
 runLength+=GroundRange(p,b.root.position);
 return true;}
 if(t<2.73f){b.tilt=SmoothStep(0,43,(t-2.04f)/.21f);return true;}
 if(t<8.3f){
 h.target=returnPoint;
 if(!Advance(b,h,4.55f,.25f,dt)&&h.blocked<.75f)return true;}
 runner=null;h.departed=true;h.Set(Intent.Retreat,b.home);return false;}
}
