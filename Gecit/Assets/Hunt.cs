using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 enum Intent{Idle,Observe,Listen,Investigate,Stalk,Mimic,Approach,Inspect,Intimidate,FakeAttack,Rush,SearchLastHeardPosition,CirclePlayer,Retreat,Reposition,Coordinate,Ignore,LoseInterest}
 class Hunter{
  public Intent mode;public float age,heard=-100,seen=-100,confidence,range,anger,quiet,blocked,respond,side,patience,sensitivity,reach;
  public float rite=-1,again;public int reaction;public bool departed;public float witness,blind;
  public float release,hesitate,still;public int meetings;
  public Vector3 target,last,direction,source;public int level,passes;public bool active;
  public void Set(Intent next,Vector3 q){if(next==Intent.Inspect&&mode!=Intent.FakeAttack){
   meetings++;quiet=0;passes=0;
   hesitate=1.18f+1.92f*Repeat(meetings*.618f+sensitivity*2.16f,1);}
   if(next==Intent.Retreat)release=2+patience*.42f;
   mode=next;target=q;age=blocked=0;active=true;}
 }
 readonly System.Collections.Generic.Dictionary<Bird,Hunter> hunters=new();
 float gearNoise,lastMeeting=-100;int voicePeak;bool learned;
 Hunter Brain(Bird b){
 if(!hunters.TryGetValue(b,out var h)){
 int i=System.Array.IndexOf(birds,b);
 hunters[b]=h=new Hunter{side=i%2==0?-1:1,patience=3.8f+.84f*i,sensitivity=.91f+.09f*i,reach=Halt-.055f*i};}
 return h;}
 static float Earshot(int n)=>n switch{1=>6,2=>19,3=>47,4=>78,5=>113,_=>0};
 void Hear(Bird b,Hunter h,float d,bool los){
 int level=voicePeak;
 float radius=Earshot(level)*(day>=7&&habits[3]>5?1.15f:1);
 float movement=ptt>0?96:gearNoise>clock?18:speed<.2f?0:(running?57:ducked?3:16)*(Ice(pos)?1.5f:Deep(pos)?1.22f:1);
 if(movement>radius){radius=movement;level=ptt>0||running?3:ducked?1:2;}
 radius*=h.sensitivity*rules.hearing[day-1];
 b.heard=Hears(d,!los,radius);
 if(!b.heard)return;
 h.confidence=Clamp01(1-d/(radius*(los?1:.34f)));
 h.range=d;h.direction=(pos-b.root.position).normalized;
 h.source=pos+V(Sin(clock),0,Cos(clock))*(los?0:2*(1-h.confidence));
 h.heard=shared.heard=clock;h.last=shared.noise=h.source;
 if(h.departed&&level<4)return;
 if(h.mode==Intent.Intimidate||h.mode==Intent.Inspect||h.mode==Intent.FakeAttack||h.mode==Intent.Rush||clock<h.respond)return;
 if((h.mode==Intent.Retreat||h.mode==Intent.Ignore)&&level<4)return;
 if(level<=2&&h.active&&h.mode!=Intent.Observe&&h.mode!=Intent.SearchLastHeardPosition&&voicePeak<2)return;
 if(h.mode==Intent.Investigate&&level<=h.level)return;
 if(day<3&&level>2)level=2;
 if(level==3&&ptt>0&&clock-radio<4)h.anger=Max(h.anger,3);
 h.level=level;h.respond=clock+(level>=4?2.4f:1.7f);
 h.Set(level>=4?Intent.Intimidate:level<=2?Intent.Listen:Intent.Investigate,h.source);
 }
 Vector3 Flank(Hunter h,float ahead){
 float z=h.last.z+ahead;
 float x=PathX(z,h.last.x<0);
 for(int i=0;i<9;i++){var p=P(x+h.side*(10-i),z);if(Clear(p))return p;}
 return P(x,z);}
 bool Advance(Bird b,Hunter h,float pace,float stop,float dt){
 var p=b.root.position;var v=h.target-p;v.y=0;
 if(v.magnitude<=stop+.035f)return true;
 float step=Min(pace*dt,v.magnitude-stop);
 for(int i=0;i<9;i++){
 var q=p+Quaternion.Euler(0,h.side*((i+1)/2)*(i%2==1?24:-24),0)*v.normalized*step;
 float limit=runner==b?13.6f:closeHunter==b?2.74f:Spacing;
 if(h.departed&&Dist(p.x,p.z)>5&&Dist(q.x,q.z)<5)continue;
 if(!SweepFree(p,q,pos,limit)||!Unoccupied(b,p,q,Space)||!Standable(q)||Physics.Linecast(p+Vector3.up,q+Vector3.up))continue;
 float y=SnowHeight(q.x,q.z);
 if(Abs(y-p.y)>step*1.14f+.012f)continue;
 b.root.position=V(q.x,y,q.z);h.blocked=i==0?0:h.blocked+dt;return false;}
 h.blocked+=dt;return false;}
 void Hunt(Bird b,float d,float dt,bool tick){
 var h=Brain(b);var r=b.root;h.age+=dt;
 h.still=speed<.18f&&micLevel<2&&ptt<=0?h.still+dt:0;

 float dot=Vector3.Dot(cam.transform.forward,(b.face.position-cam.transform.position).normalized);
 if(tick){
 bool open=Visible(cam.transform.position,b.face.position);
 bool concealed=ducked&&speed<1.05f&&d>8&&clock-h.seen>.6f&&dot<.985f;
 b.los=open&&!concealed&&(d<52||dot>.91f||h.active&&d<78);
 if(b.los){
 if(zoomed&&dot>.9992f&&b.seen>1)first=true;
 h.seen=shared.seen=clock;h.last=shared.sight=pos;
 b.seen=Gaze(true,dot,zoomed)>0?b.seen+.12f:0;
 b.back=dot<-.6f&&d<37?b.back+.12f:0;
 if(!ducked||h.age>1)b.mimic=ducked;
 }else b.seen=b.back=0;
 if(!(b==sentinel&&HintActive&&hint==Hint.Shelter))Hear(b,h,d,open);
 if(!h.active&&day>=5&&shared.Age(clock)<2&&shared.Recall(clock,2,out var cue)&&(cue-r.position).magnitude<100){
 h.last=cue;h.side=habits[5]>35?-1:h.side;h.Set(Intent.Coordinate,Flank(h,12));}
 if(b!=caller&&voiceMimicking&&d<55&&(h.mode==Intent.Observe||h.mode==Intent.Listen||h.mode==Intent.Idle||h.mode==Intent.SearchLastHeardPosition))h.Set(Intent.Mimic,voiceOrigin);
 }
 if(b==sentinel&&HintActive&&h.mode==Intent.Observe&&d>18){
 float time=clock-hintAt;
 b.goal=time<2.2f?h.last:hintSpot;b.state=1;
 if(time<2.65f&&ledges.TryGetValue(b,out var cover)){
 var peek=cover.edge+(cover.edge-b.home).normalized*.61f;
 if(Dist(peek.x,peek.z)<5.02f)peek=cover.edge;
 h.target=peek;Advance(b,h,1.48f,.055f,dt);}
 if(time>2.75f&&time<4.55f){h.target=b.home;Advance(b,h,1.16f,.08f,dt);}
 if(time>=4.55f){
 h.target=b.home+escapeVector*23+Vector3.Cross(Vector3.up,escapeVector)*h.side*6;
 b.goal=h.target;Advance(b,h,SmoothStep(1,8.4f,(time-4.55f)/.69f),.25f,dt);}
 Locomotion(b,dt,d);return;}
 if(Feint(b,h,dt)){Locomotion(b,dt,d);return;}
 if(!h.active){
 if(d<65&&clock>=b.rest&&clock>=ledges[b].next||b.los&&b.seen>.85f){
 h.last=b.los?pos:ledges[b].eye;h.Set(Intent.Observe,ledges[b].edge);}
 else {Locomotion(b,dt,d);return;}
 }
 bool danger=b.los&&(b.seen>(zoomed?(day>=7&&habits[1]>6?.55f:.9f):2.3f)||d<2||b.back>(day>=7&&habits[6]>8?3:4)||running&&d<32)||clock-h.heard<.38f&&(h.level>=3||micLevel>=3);
 if(h.mode!=Intent.Listen&&h.mode!=Intent.Inspect)b.tilt=MoveTowards(b.tilt,0,dt*28);
 h.anger=Clamp(h.anger+dt*(danger?rules.pressure[day-1]*(1+.18f*b.id+.2f*cfg.profiles[b.id].weights[zoomed?4:2]):-1.05f),0,9);
 b.heat=h.anger;b.goal=h.last;b.state=1;

 if(h.mode!=Intent.Retreat&&h.mode!=Intent.LoseInterest&&h.mode!=Intent.Intimidate&&h.mode!=Intent.Inspect&&h.mode!=Intent.FakeAttack&&h.mode!=Intent.Rush&&closeHunter!=b&&CloseAllowed(b,h)){
 h.departed=false;h.level=3;h.Set(Intent.Intimidate,h.last);}
 if(Lure(b,h,dt,d,dot)||Remote(b,h,dt,d,dot)){Locomotion(b,dt,d);return;}
 if(h.blocked>1.3f){h.side*=-1;h.Set(Intent.Reposition,Flank(h,Spacing));}
 float age=h.age;
 switch(h.mode){
 case Intent.Observe:
 if((r.position-b.home).magnitude<3)Advance(b,h,1.65f,.1f,dt);
 if(!b.los&&clock-Max(h.heard,h.seen)>h.patience)h.Set(Intent.LoseInterest,Flank(h,-7));
 else if(age>h.patience||h.anger>1.5f)h.Set(Intent.Stalk,h.last);break;
 case Intent.Listen:
 b.goal=h.target;b.tilt=h.side*33*SmoothStep(0,1,age/.37f);
 if(age>.64f+h.confidence*.91f)h.Set(Intent.Investigate,h.target);break;
 case Intent.Mimic:
 b.state=2;b.goal=h.target;if(age>2.4f)h.Set(Intent.Stalk,h.last);break;
 case Intent.Investigate:
 case Intent.Rush:
 b.goal=h.target;
 if(h.mode==Intent.Rush){b.state=4;b.timer=age+.58f;}
 float rushPace=age<.42f?21:age<.79f?0:29;
 if(b.state==4&&age>=.42f&&age-dt<.42f)Voice(14,b.face.position,.49f,.71f,0,false);
 if(b.state==4&&age>=.79f&&age-dt<.79f)Cry(1,b.face.position,b);
 if(b.state==4&&rushPace==0)break;
 if(Advance(b,h,b.state==4?rushPace:4.6f,b.los&&GroundRange(h.target,pos)<2?h.reach:.52f,dt)||age>10){
 if(closeHunter==b&&b.los&&d<4){h.quiet=0;h.Set(Intent.Inspect,pos);}else h.Set(Intent.SearchLastHeardPosition,h.target);}
 break;
 case Intent.SearchLastHeardPosition:
 b.goal=h.target+V(4*Sin(age*1.86f),0,4*Cos(age*1.86f));
 if(b.los&&(!ducked||d<7))h.Set(Intent.Stalk,pos);
 else if(age>h.patience)h.Set(Intent.LoseInterest,Flank(h,-7));break;
 case Intent.Stalk:
 if(b.los)h.target=pos;
 if(clock-Max(h.heard,h.seen)>4){h.Set(Intent.SearchLastHeardPosition,h.last);break;}
 // Catching it mid-step buys a moment. Prolonged eye contact still escalates.
 if(b.los&&dot>.949f&&h.anger<1.25f&&age<4.6f&&d>8){
 b.tilt=h.side*16*SmoothStep(0,1,age/.85f);break;}
 if(b.mimic&&age>1&&age<3)b.state=2;
 if(Advance(b,h,b.los&&dot<.18f?4.35f:2.08f,9,dt)||age>7||h.anger>2)h.Set(Intent.Approach,h.last);break;
 case Intent.Approach:
 if(b.los)h.target=pos;
 if(Advance(b,h,3.8f,b.los?h.reach:.1f,dt)){
 if(closeHunter==b&&b.los&&d<4.5f){h.Set(Intent.Inspect,pos);h.quiet=0;Play(10,b.face.position,.49f);}
 else h.Set(Intent.SearchLastHeardPosition,h.target);}
 else if(closeHunter==b&&h.anger>3&&d>6){h.level=3;h.Set(Intent.Intimidate,h.last);}
 break;
 case Intent.Intimidate:
 b.state=3;
 if(age<=dt*1.1f){Play(5,b.face.position,.76f);b.warnings++;Say("Çift çağrı   •   Dur, sessiz kal ve bakışını yana kaydır",3);}
 if(age>(h.level==5?.35f:1.45f)){
 if(d<4&&learned&&b.los&&danger&&h.anger>4){Outcome(b,b.warnings>=2&&h.anger>6?5:4);h.Set(Intent.Retreat,Flank(h,9));}
 else if(d<4)h.Set(Intent.Retreat,Flank(h,10));
 else h.Set(Intent.Rush,h.target);}
 break;
 case Intent.Inspect:
 case Intent.FakeAttack:
 b.state=5;b.timer=age;lastMeeting=clock;
 h.quiet=danger||speed>.32f||micLevel>1?0:h.quiet+dt;
 b.tilt=21*Sin(age*1.47f)+micLevel*3+7*Sin(clock*2);
 if(b.los){b.goal=h.target=pos;if(d>3.3f)Advance(b,h,2.85f,h.reach,dt);}
 if(h.mode==Intent.FakeAttack){
 if(age>.65f){h.Set(Intent.Inspect,h.last);h.passes++;}break;}
 bool flinch=b.los&&(speed>.62f||d<2.35f||b.seen>1.05f)||clock-h.heard<.4f;
 if(h.passes==0&&age>(flinch?.82f:h.hesitate)&&(flinch||h.meetings%3==0)){Play(14,b.face.position,.44f);h.Set(Intent.FakeAttack,h.last);break;}
 if(h.anger>3.5f&&danger){h.level=3;h.Set(Intent.Intimidate,h.last);break;}
 if(h.quiet>h.patience+(day>=7&&habits[2]>5?1.6f:0)||age>8||d>6||!b.los&&age>1){
 ReleaseClose(b);
 Outcome(b,h.anger>2?1:3);h.side*=-1;h.Set(Intent.Retreat,Flank(h,12));}
 break;
 case Intent.Retreat:case Intent.LoseInterest:
 b.state=6;
 if(Advance(b,h,2.82f,.4f,dt)||age>6){
 if(h.mode==Intent.LoseInterest)h.release=0;
 h.Set(Intent.Ignore,h.last);h.passes=0;}break;
 case Intent.Ignore:
 if(!b.los&&clock-Max(h.seen,h.heard)>h.patience){
 b.state=0;h.anger=0;b.warnings=0;b.goal=h.target;break;}
 if(b.los&&age>h.release&&d>Spacing+5&&!h.departed){
 if(h.still>2&&d>9&&h.anger<1&&age<h.release+h.patience){b.state=2;b.mimic=true;break;}
 h.side*=-1;h.Set(Intent.CirclePlayer,Flank(h,habits[0]>5||habits[4]>5?16:9));}
 break;
 case Intent.Coordinate:case Intent.Reposition:case Intent.CirclePlayer:
 if(Advance(b,h,4.2f,.4f,dt)||age>6)h.Set(b.los?Intent.Observe:Intent.SearchLastHeardPosition,h.last);break;
 }
 Locomotion(b,dt,d);
 if(h.mode==Intent.FakeAttack)b.body.localPosition+=Vector3.forward*.37f*Bell((age-.19f)/.125f);
 }
}
