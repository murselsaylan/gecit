using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 class Memory{
 public Vector3 sight,noise;public float seen=-999,heard=-999;public int habit;
 public float Age(float t)=>t-Max(seen,heard);
 public bool Recall(float time,float life,out Vector3 p){p=seen>=heard?sight:noise;return Age(time)<life;}
 }
 Memory shared=new Memory();float scan,relay=-100;
 static bool Visible(Vector3 from,Vector3 to){
 if(Physics.Linecast(from,to))return false;
 int n=CeilToInt(Vector3.Distance(from,to));for(int i=1;i<n;i++){var p=Vector3.Lerp(from,to,(float)i/n);if(p.y<H(p.x,p.z)-.03f)return false;}return true;}
 static bool Hears(float d,bool blocked,float noise)=>d<noise*(blocked?.34f:1);
 static float Gaze(bool los,float angle,bool zoom)=>los&&angle>(zoom?.9992f:.989f)?1:0;
 static bool Exit(bool run,float angle,float speed,bool radio)=>!run&&!radio&&speed<1.98f&&angle>-.48f&&angle<.94f;
 static int Result(float alarm,int count,int trigger,bool visible,bool escaping){
 if(escaping)return count>1?3:1;
 if(alarm>=5&&visible&&count>=2)return 5;
 if(count>1||trigger==6)return 4;
 return trigger==4||trigger==0||trigger==1?2:3;}
 void Sense(Bird b,float d,float dt){
 var head=b.face.position;var delta=head-cam.transform.position;
 float dot=Vector3.Dot(delta.normalized,cam.transform.forward);
 bool los=b.los=Visible(cam.transform.position,head);
 bool watching=Gaze(los,dot,zoomed)>0;
 b.seen=watching?b.seen+dt:0;
 b.gaze=watching&&!zoomed?b.gaze+dt:0;
 b.back=los&&dot<-.6f&&d<42?b.back+dt:0;
 float noise=ptt>0?96:speed<.2f?0:(running?55:ducked?5:15)*(Deep(pos)?1.3f:Ice(pos)?1.6f:1);
 bool heard=b.heard=Hears(d,!los,noise);
 if(heard){shared.noise=pos+V(Sin(clock)*4,0,Cos(clock)*4);shared.heard=clock;}
 if(los){b.mimic=ducked;shared.sight=pos;shared.seen=clock;}
 if(los||heard){b.last=clock;b.goal=los?pos:shared.noise;}
 else if(shared.Recall(clock,cfg.memory,out var q)){b.goal=q;if(b.state==0&&shared.Age(clock)<3&&(q-b.root.position).sqrMagnitude<4400){b.state=1;b.last=clock;b.echo=clock+4;}}
 if(b.rest>clock||b.state>=4)return;
 if(zoomed&&watching&&b.seen>1.25f&&b.id==0)first=true;
 float peak=0;int trigger=0;
 for(int i=0;i<7;i++){
 float strength=i switch{
 0=>b.gaze>2?1:0,1=>los&&d<6&&speed>.2f?1:0,2=>running&&dot<0&&(heard||los&&d<48)?1:0,
 3=>heard?noise/48:0,4=>zoomed&&watching&&b.seen>1.45f?1:0,5=>b.back>4&&speed>.1f?1:0,6=>heard&&ptt>0&&clock-radio<4?3:0,_=>0};
 strength*=cfg.profiles[b.id].weights[i];if(strength>peak){peak=strength;trigger=i;}}
 bool exit=Exit(running,dot,speed,ptt>0);
 if(peak>.45f){b.trigger=trigger;shared.habit=trigger;}
 b.heat=Clamp(b.heat+dt*(exit||peak<.42f?-1.35f:peak),0,12);
 if(b.state==0&&(b.seen>1.1f||heard||los&&d<27)){b.state=1;b.echo=clock+2;if(shared.habit==4&&b.id!=0){b.tilt=28;b.echo=clock+7;Play(3,head,.75f);}}
 if(b.state==1&&clock-b.last>12){b.state=0;b.heat=b.alarm=0;}
 if(b.state==1&&b.alarm==0&&clock>b.echo){b.state=b.mimic||b.id==1?2:3;b.echo=clock+4;if(b.state==3)Play(3,b.root.position+V(12,2,1),.68f);}
 if((b.state==2||b.state==3)&&clock>b.echo){b.state=1;b.echo=clock+17;}
 if(b.heat>=3&&b.alarm==0){b.warnings++;b.alarm=.01f;Play(2,head,.87f);stress+=.14f;
 if(clock-relay>88){relay=clock;foreach(var other in birds)if(other!=b)other.tilt=-21;}}
 if(b.alarm>0){
 b.alarm+=dt;b.state=1;
 if(b.heat<1){Outcome(b,Result(b.alarm,b.warnings,b.trigger,los,true));return;}
 if(b.alarm>2.7f&&b.heat>5&&los){b.state=4;b.alarm=0;b.goal=pos;b.timer=0;}}
 }
 void Think(float dt){
 hush=0;float closest=1;bool tick=(scan-=dt)<=0;if(tick)scan=.12f;
 foreach(var b in birds){
 var r=b.root;float d=Vector3.Distance(r.position,pos);
 if(d>115){ReleaseClose(b);if(b.fine[0].activeSelf)foreach(var fine in b.fine)fine.SetActive(false);b.los=false;b.state=0;b.alarm=b.heat=b.seen=0;}if(d>115&&b.state==0){if(tick&&shared.Recall(clock,cfg.memory,out var past))b.goal=past;continue;}
 if(!survey){
 Hunt(b,d,dt,tick);
 if(b.state>0&&b.state!=6)closest=Min(closest,Clamp01((d-2)/36-b.heat*.096f));
 continue;}
 WatchLedge(b,d,dt);
 if(tick&&!survey&&d<116)Sense(b,d,.12f);
 if(b.los&&d<42)stress+=dt*.012f;
 if(b.state>0&&b.state!=6)closest=Min(closest,Clamp01((d-2)/36-b.heat*.096f));
 b.tilt=Lerp(b.tilt,b.state==5?23:b.heat>1?34:b.seen>1?17:0,dt*2);
 if(b.state==4){
 b.timer+=dt;
 if(b.timer-dt<.61f&&b.timer>=.61f)Voice(14,r.position,.35f,.57f,0,false);
 if(b.timer-dt<1.34f&&b.timer>=1.34f)Voice(13,r.position,.24f,.63f,0,false);
 if(b.los)b.goal=pos;else {Outcome(b,3);continue;}
 if((r.position-pos).sqrMagnitude-Pow(r.position.y-pos.y,2)<Pow(Halt+.075f,2)||b.timer>3&&d<4){
 bool front=Vector3.Dot(cam.transform.forward,(b.face.position-cam.transform.position).normalized)>.55f;
 if(b.warnings>=2&&front&&b.los){
 if(b.alarm<4){Play(5,b.face.position,.8f);Say("Keskin çift çağrı • Dur ve bakışını yana kaydır",4);b.alarm=4;}
 b.alarm+=dt;
 if(Exit(running,Vector3.Dot(cam.transform.forward,(b.face.position-cam.transform.position).normalized),speed,ptt>0))Outcome(b,3);
 else if(b.alarm>8)Outcome(b,5);}
 else Outcome(b,Result(0,b.warnings,b.trigger,false,!b.los));}}
 if(b.state==5&&b.los)b.goal=pos;
 if(b.state==5&&!survey){b.timer-=dt;if(b.timer<=0||d>6||d<1.55f)Outcome(b,3);}
 if(b.state==6&&clock>b.rest){b.state=0;b.goal=b.home;b.seen=0;}
 if(b.state==6)b.goal=b.home;
 if(b.state==6||b.state==4){
 float pace=b.state==4?RushRate(b.timer,Vector2.Distance(new Vector2(pos.x,pos.z),new Vector2(r.position.x,r.position.z))):2.1f;
 var dest=b.state==6?b.home:b.goal;
 var v=dest-r.position;v.y=0;
 if(v.magnitude>(b.state==4?Halt:b.state==6?.2f:4)){
 var p=r.position+v.normalized*Min(pace*dt,v.magnitude-(b.state==4?Halt:0));if(b.state==4&&Physics.Linecast(r.position+Vector3.up,p+Vector3.up)){Outcome(b,3);continue;}r.position=P(p.x,p.z);}}
 Locomotion(b,dt,d);
 }
 if(tick)voicePeak=0;
 quiet=MoveTowards(quiet,closest,dt*.57f);stress=Clamp01(stress+dt*(quiet<.68f?.041f:-.007f));

 if(stress>.76f&&clock>delusion&&CanUnsettle()){incidentUntil=clock+8;var p=pos+Quaternion.Euler(0,yaw+18,0)*Vector3.forward*23;if(Dist(p.x,p.z)<5)p.x=PathX(p.z,pos.x<0)+(Sin(clock)>0?8:-8);if(!Unoccupied(phantom,p,p,Space+4)){delusion=clock+7;phantom.root.gameObject.SetActive(false);return;}phantom.root.position=P(p.x,p.z,-.63f);phantom.goal=pos;Pose(phantom,1,40);delusion=clock+23;}
 phantom.root.gameObject.SetActive(delusion-clock>21.6f);
 }
 void Outcome(Bird b,int choice){
 b.result=end=choice;b.heat=b.alarm=0;b.rest=clock+3;b.state=6;stress=Clamp01(stress+.21f);
 if(choice==2){b.state=5;b.timer=cfg.inspect;}
 if(choice==4||choice==5){fade=choice==4?2.4f:3.2f;}
 }
 void Recover(){
 replies=0;echoAt=-1;lullAt=-100;incidentUntil=clock+9;fade=0;closeHunter=null;hunters.Clear();pos=safe;if(end==4)pos=P(safe.x,safe.z+9);vel=Vector3.zero;fall=0;hurt=rope=up=false;stamina=1;shared=new Memory();
 foreach(var b in birds){ResetLedge(b);b.root.position=b.home;b.state=0;b.goal=b.home;b.los=b.heard=false;b.rest=clock+18;b.alarm=b.heat=b.seen=0;b.warnings=0;}
 Say(end==4?"Bilincin geri geldi":"Son güvenli noktadasın");}
}
