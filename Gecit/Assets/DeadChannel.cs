using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 readonly AudioClip[] rxClips=new AudioClip[10];
 static readonly string[] rxText={"Sesimi alıyor musun?","Cevap verme.","Bir kişi daha var.","Sen durdun. O hâlâ yürüyor.","Beni duyuyorsan iki kere bas.","Şimdi de senin sesinle.","Sakın dönme.","Bana bakıyor.","Bir daha.","Duydum."};
 AudioSource receiver,farReply;
 int exchange=-1,rxStage,presses,turns,rxDay,lastRx=-1,words;
 float rxAt,dueRx=-1,stillRx,burstAt=-100,nextBurst,runLength;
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
 void PressChannel(){
 radio=clock;
 if(exchange>=0&&clock-rxAt<6)presses++;
 else if(exchange<0)dueRx=Min(dueRx<0?clock+1.7f:dueRx,clock+1.7f);}
 void Dispatch(int kind){
 exchange=lastRx=kind;rxStage=presses=0;stillRx=0;rxAt=clock;
 turns++;incidentUntil=Max(incidentUntil,clock+10);
 lullAt=clock+.4f;lullLength=8;
 SpeakRx(kind==0?0:kind==1?4:2);}
 void ChannelTick(){
 if(day==9||!collected||jump>0||fade>0||rxDay!=day||voiceMimicking){
 if(exchange>=0||rxDay!=day){receiver.Stop();farReply.Stop();exchange=-1;dueRx=-1;}
 if(jump>0||fade>0||!collected||rxDay!=day)runner=null;
 rxDay=day;return;}
 if(dueRx<0)dueRx=clock+1.05f;
 if(exchange<0){
 if(clock<dueRx||beat>=0||clock<incidentUntil||ptt>0||quiet<.46f)return;
 int kind=turns==0?0:(lastRx+1+(turns>3?incidents.Next(0,2):0))%3;
 Dispatch(kind);return;}
 float t=clock-rxAt;
 stillRx=speed<.24f?stillRx+Time.deltaTime:0;
 if(rxStage==0&&t>3.25f){
 rxStage++;
 if(exchange==0)SpeakRx(presses>0?9:1);
 if(exchange==1)SpeakRx(presses>=2?9:8,true);
 if(exchange==2)SpeakRx(7,true);}
 if(rxStage==1&&t>5.42f){
 rxStage++;response=presses>0;
 stress=Clamp01(stress+(response?.13f:.067f));
 if(exchange==0){
 if(response)SpeakRx(0,true);
 else Voice(10,pos-cam.transform.forward*2,.46f,.79f,0,false);
 StartRun();}
 if(exchange==1){
 int taps=Clamp(presses,2,5);
 for(int j=0;j<taps;j++)Voice(4,pos-cam.transform.right*5,.3f,.72f,j*.47f,false);
 SpeakRx(presses>=2?5:6);}
 if(exchange==2){
 var f=Quaternion.Euler(0,yaw,0)*Vector3.forward;
 Trace(pos+f*8,-f);SpeakRx(stillRx>.48f?3:6);
 chorus=clock;}}
 if(exchange==0&&rxStage==2&&runner==null&&t<8.6f)StartRun();
 if(exchange==0&&rxStage==2&&runner==null&&t>=8.6f)Cry(1,pos-cam.transform.right*9+Vector3.up*2);
 if(rxStage==3&&exchange==2&&t>10.4f){Cry(2,pos-cam.transform.forward*2+Vector3.up);rxStage=4;}
 if(rxStage==2&&t>8.65f){
 rxStage++;if(exchange==2)Voice(10,pos-cam.transform.forward,.49f,.88f,0,false);
 else if(exchange==1)SpeakRx(9,true);
 else Voice(4,pos,.24f,.89f,0,true);}
 if(t>11.6f){exchange=-1;dueRx=clock+incidents.Next(18,33);}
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
