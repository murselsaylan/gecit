using UnityEngine;
using System.Collections;
using static UnityEngine.Mathf;
public partial class Pass{
 bool staging;
 IEnumerator Capture(string file){
 yield return null;yield return new WaitForEndOfFrame();
 ScreenCapture.CaptureScreenshot(Application.dataPath+"/../../"+file+".png");
 yield return new WaitForSeconds(.24f);}
 IEnumerator Trial(){
 staging=true;var b=birds[0];var p=b.root.position;
 cabin.gameObject.SetActive(true);flying=true;Fly(12,0);yield return Capture("Cabin");
 Fly(72,.02f);wake=0;stress=0;notice=0;kit.gameObject.SetActive(true);
 collected=false;pos=P(3,9);yaw=lag=213;pitch=8;View(.1f);yield return Capture("Wreck");
 kit.gameObject.SetActive(false);collected=true;
 pos=P(0,892);yaw=lag=0;pitch=-7;View(.1f);yield return Capture("Cave");
 pos=P(PathX(588,true),588);yaw=lag=8;pitch=11;View(.1f);yield return Capture("Lake");
 pos=P(-4,53);yaw=lag=-32;pitch=21;View(.1f);yield return Capture("Surface");
 pos=P(0,7);yaw=lag=0;pitch=-4;View(.1f);
 foreach(int distance in new[]{100,20,3,2}){
 b.root.position=P(distance<=3?.1f:0,pos.z+distance);b.goal=pos;b.state=distance<=3?5:1;
 b.root.position=V(b.root.position.x,SnowHeight(b.root.position.x,b.root.position.z),b.root.position.z);
 for(int j=0;j<100;j++)Locomotion(b,.025f,distance);
 SurfaceMotion();
 cam.transform.LookAt(b.face);yield return Capture("Watch"+distance);}
 b.root.position=P(-2.4f,12);b.goal=pos;b.state=1;b.tilt=34;
 for(int j=0;j<70;j++)Locomotion(b,.025f,5);
 cam.transform.LookAt(b.face);yield return Capture("Listen");b.tilt=0;
 b.root.position=p;b.state=0;
 yield return EncounterReel(b);
 pos=P(0,8);yaw=lag=0;pitch=9;speed=0;running=false;quiet=1;
 StartStrange(0);
 for(int j=0;j<74;j++){clock+=.04f;PressureTick(.04f);Blow(.04f);}
 View(.04f);yield return Capture("Crossing");EndStrange();stress=0;series=0;
 b.root.position=p;b.state=0;
 pos=P(PathX(416,true),416);yaw=lag=-24;pitch=11;tool=6;Use();View(.1f);yield return Capture("Rope");
 rope=up=false;pos=P(0,0);tool=1;yaw=lag=0;pitch=-7;View(.1f);
 staging=false;
 double start=Time.realtimeSinceStartupAsDouble;for(int i=0;i<120;i++)yield return null;
 Debug.Log($"PASS benchmark {Screen.width}x{Screen.height} {SystemInfo.graphicsDeviceName} fps {120/(Time.realtimeSinceStartupAsDouble-start):F1} allocated MiB {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576} reserved MiB {UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong()/1048576}");}
 void IntegrationTests(System.Action<bool,string> verify){
 var b=birds[0];hunters.Clear();shared=new Memory();fade=0;end=0;learned=false;day=1;collected=true;
 speed=0;pos=P(0,0);yaw=lag=0;pitch=-6;ptt=0;running=ducked=up=false;voicePeak=0;
 b.root.position=b.home;b.state=0;b.rest=0;b.warnings=0;ResetLedge(b);
 float nearest=999;for(int i=0;i<820&&fade==0;i++){
 clock+=.05f;
 speed=pos.z<16?cfg.walk:0;nearest=Min(nearest,GroundRange(pos,b.root.position));pos=P(0,pos.z+.05f*speed);
 View(.05f);Hunt(b,Vector3.Distance(pos,b.root.position),.05f,i%2==0);}
 verify(nearest>29&&end==0&&Brain(b).meetings==0,"quiet first watch minimum m "+nearest);
 var observer=birds[1];day=5;observer.root.position=P(4,75);var peer=Brain(observer);
 shared.noise=P(1,42);shared.heard=clock;shared.seen=clock-2;speed=0;
 cam.transform.rotation=Quaternion.Euler(0,180,0);Hunt(observer,60,.05f,true);verify(peer.mode==Intent.Coordinate&&peer.last==shared.noise,"shared acoustic position");
 observer.root.position=observer.home;day=1;UneaseTests(verify);
 var trialClock=clock;var oldPos=pos;var oldDay=day;day=1;closeHunter=null;
 pos=P(0,0);b.root.position=ledges[b].edge;
 for(int choice=1;choice<=3;choice++){
 var hunt=new Hunter{side=1,last=pos,source=pos,rite=clock-2,heard=clock};
 hunt.Set(Intent.Observe,b.root.position);
 ptt=choice==1?1:0;running=false;micLevel=0;
 if(choice==3)hunt.rite=clock-4.6f;
 Lure(b,hunt,.04f,52,choice==2?-.5f:1);
 verify(hunt.reaction==choice,"lure response "+choice);}
 ptt=0;clock=trialClock;pos=oldPos;day=oldDay;
 fragment=new float[24000];
 for(int i=0;i<fragment.Length;i++)fragment[i]=.001f*Sin(i*.13f);
 Replay(16000,1);verify(voiceMimicking&&echoSource.clip.samples==32000&&gate>clock&&fragment[22]==0,"synthetic RAM mimic and loop gate");
 SilenceMic();verify(fragment==null&&!voiceMimicking&&!echoSource,"purge on pause");QueueTests(verify);BlindChecks(verify);PressureChecks(verify);
 pos=P(PathX(416,true),416);hurt=true;
 for(tool=1;tool<=6;tool++){up=false;Use();verify(up&&(tool!=4||ptt>0)&&(tool!=5||!hurt)&&(tool!=6||rope),"tool "+tool);}
 tool=1;rope=up=false;ptt=0;
 }
 void TrialChecks(System.Action<bool,string> verify){
 verify(!flying&&!cabin.gameObject.activeSelf,"crash transition");
 verify(!micEnabled&&!mimicEnabled&&inputClip==null,"mic off");
 Denied();verify(!micEnabled,"denial fallback");
 int i=0;foreach(float db in new float[]{-60,-54,-47,-31,-18,-6}){
 var data=new float[320];System.Array.Fill(data,Pow(10,db/20));
 verify(Classify(Decibels(data),-60,db,4)==i,"synthetic level "+i);i++;}
 var b=birds[0];day=5;learned=true;closeHunter=b;var h=Brain(b);pos=P(0,12);b.root.position=P(0,25);voicePeak=5;Hear(b,h,13,true);
 verify(h.mode==Intent.Intimidate&&h.target==pos,"scream warning");
 pos=P(4,11);voicePeak=0;Hunt(b,14,.5f,false);
 verify(h.mode==Intent.Rush&&h.target==P(0,12),"fixed last sound");
 b.root.position=P(0,12);Hunt(b,4,.05f,false);verify(h.mode==Intent.SearchLastHeardPosition,"search stale source");
 h.Set(Intent.Inspect,pos);h.passes=1;b.los=true;clock+=5;h.quiet=10;speed=0;Hunt(b,4,.05f,false);
 verify(learned&&h.mode==Intent.Retreat,"safe inspect to retreat");
 for(i=0;i<300;i++){clock+=.05f;Hunt(b,GroundRange(pos,b.root.position),.05f,false);}
 verify(h.mode==Intent.Ignore&&closeHunter==null,"withdrawal yields to distant watch");
 closeHunter=null;pos=P(0,0);day=1;learned=false;objective=false;arch=false;
 for(i=1;i<=10;i++){pos=P(PathX(rules.north[i-1],true),rules.north[i-1]);objective=false;ducked=i==2;speed=i==2?.7f:0;ptt=i==3?1:0;
 tool=i==7?3:1;up=i==5||i==7;initialYaw=yaw-28;taskTime=i==4||i==9?4:0;
 if(i==8)Route(ref arch,pos);ProgressDay(.1f);
 verify(day==Min(i+1,10)&&(i!=10||done)&&ResumeDay()&&pos.z==rules.north[i-1],"checkpoint "+i);}
 System.IO.File.Delete(SavePath);done=false;Lock();IntegrationTests(verify);}
}
