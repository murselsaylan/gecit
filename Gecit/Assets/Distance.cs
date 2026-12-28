using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
  // A displaced footfall replies to each real step, then keeps walking.
 int replies;float replyAt,afterAt,quietStart;Vector3 answer,trailBearing;
 void BeginReply(Vector3 old){
 if(clock<incidentUntil||voiceMimicking||replies!=0)return;
 answer=old;replies=4;replyAt=-1;afterAt=clock+14;quietStart=clock;
 lullAt=clock;lullLength=8;incidentUntil=afterAt+3;
 }
 void ReplyStep(){
 if(replies<=1||replyAt>0)return;
 replyAt=clock+Clamp(recentFoot*.56f,.21f,.52f);
 }
 void AnswerTick(){
 if(replies==0)return;
 if(voiceMimicking||clock>afterAt||jump>0||fade>0){replies=0;return;}
 if(speed>.25f)quietStart=clock;
 if(replies==1){
 if(clock-quietStart<.86f&&clock+2<afterAt)return;
 if(clock-traceStart>17){
 var p=pos+trailBearing*8;
 Trace(p,-trailBearing);}
 replies=0;return;}
 if(replyAt<0&&clock-quietStart>1.4f)replyAt=clock+.48f;
 if(replyAt<0||clock<replyAt)return;
 trailBearing=answer-pos;trailBearing.y=0;trailBearing.Normalize();
 var source=pos+trailBearing*(replies*3.6f);
 answer=P(source.x,source.z,.2f);
 Voice(1,answer,.26f,.94f-(4-replies)*.11f,0,false);
 if(--replies==1)quietStart=clock;
 else if(replies==2)Voice(10,answer,.16f,.67f,.18f,false);
 replyAt=-1;
 }
 const float Space=5.8f;
 float hideAt=-50,rearWhisperUntil=-50;
 Bird closeHunter;
 float nextClose;
 static float GroundRange(Vector3 a,Vector3 b){
 a.y=b.y=0;return Vector3.Distance(a,b);}
 static bool SweepFree(Vector3 a,Vector3 b,Vector3 center,float radius){
 a.y=b.y=center.y=0;
 Vector3 line=b-a;
 float u=Clamp01(Vector3.Dot(center-a,line)/Max(.00001f,line.sqrMagnitude));
 float before=(center-a).sqrMagnitude;
 if(before<radius*radius)return Vector3.Dot(a-center,line)>=0&&(b-center).sqrMagnitude>before;
 return (center-a-u*line).sqrMagnitude>=radius*radius;}
 bool Unoccupied(Bird self,Vector3 from,Vector3 to,float radius){
 foreach(var other in birds){
 if(other==self)continue;
 if(!SweepFree(from,to,other.root.position,radius))return false;}
 return true;}
 bool Standable(Vector3 p){
 if(p.z< -25||p.z>1155||Dist(p.x,p.z)>37)return false;
 foreach(var q in blocks)if((q.x-p.x)*(q.x-p.x)+(q.z-p.z)*(q.z-p.z)<q.y*q.y)return false;
 return true;}
 float Spacing=>day==1?34:day==2?30:day==9?38:day>=7?18:24;
 bool CloseAllowed(Bird b,Hunter h){
 if(closeHunter==b)return true;
 if(day<3||day==9||closeHunter!=null||clock<nextClose||!b.los)return false;
 if(h.anger<4.5f||!(b.seen>3||running||clock-h.heard<.6f&&h.level>=4))return false;
 closeHunter=b;return true;}
 void ReleaseClose(Bird b){
 if(closeHunter!=b)return;
 closeHunter=null;nextClose=clock+85;}
 Vector3 Shoulder(Bird b,Hunter h){
 var r=b.root.position;float side=Sign(r.x-PathX(r.z,b==birds[1]));
 float z=r.z+(r.z>=h.last.z?12:-12);
 float x=PathX(z,b==birds[1]);
 return P(x+side*29,z);}
 bool Remote(Bird b,Hunter h,float dt,float d,float dot){
 var r=b.root;var ledge=ledges[b];
 if(h.mode==Intent.Retreat||h.mode==Intent.LoseInterest||h.mode==Intent.Ignore)ReleaseClose(b);
 if(closeHunter==b&&(!b.los&&clock-Max(h.seen,h.heard)>3&&h.mode!=Intent.Intimidate&&h.mode!=Intent.Rush||d>60))ReleaseClose(b);
 if(closeHunter==b)return false;
 if(h.departed&&h.mode==Intent.Ignore&&h.age>h.release&&d>Spacing+7&&d<96&&(b.los||clock-h.heard<2)){
 h.departed=false;h.witness=h.blind=0;
 float side=Sign(r.position.x-PathX(r.position.z,b==birds[1]));
 float z=h.last.z+Sign(r.position.z-h.last.z)*(Spacing+6);
 h.Set(Intent.Reposition,P(PathX(z,b==birds[1])+side*13,z));
 Voice(10,pos-cam.transform.forward*2,.21f,.76f,.42f,false);
 }
 if(!h.departed&&h.mode==Intent.Observe&&d>Spacing+2){
 b.state=1;b.goal=h.last;
 if(h.age<1.4f)b.tilt=0;
 else {
 // Slide behind the same occluder and ease back out without snapping the root.
 float tuck=SmoothStep(0,1,(h.age-6.8f)/1.35f)*(1-SmoothStep(0,1,(h.age-9.1f)/1.65f));
 if(zoomed&&b.los&&dot>.969f&&h.witness>.66f&&clock-hideAt>32){
 hideAt=clock;rearWhisperUntil=clock+6;
 if(!voiceMimicking)Voice(10,pos-cam.transform.forward*3,.24f,.74f,1.43f,false);}
 if(zoomed&&dot>.91f)tuck=Max(tuck,SmoothStep(0,1,(clock-hideAt)/1.26f)*(1-SmoothStep(0,1,(clock-hideAt-3)/2)));
 if(caller==b)tuck=0;
 var dest=Vector3.Lerp(ledge.edge,b.home,tuck*.84f);
 if(GroundRange(r.position,b.home)<4){
 h.target=dest;Advance(b,h,1.57f*SmoothStep(0,1,(h.age-.95f)/.73f),.025f,dt);}
 float lean=SmoothStep(0,1,(h.age-2.5f)/1.73f);
 b.tilt=(31*lean-11*SmoothStep(0,1,(h.age-5.1f)/.36f))*h.side;}
 if(b.los&&dot>.94f&&h.age>1.5f)h.witness+=dt;
 if(h.witness>.7f&&h.witness-dt<=.7f&&clock>hushUntil){
 Voice(10,pos-cam.transform.forward*2,.31f,.78f,.64f,false);
 Voice(10,pos+cam.transform.right*8,.16f,.67f,2.09f,false);}
 if(h.witness>.7f&&dot<.22f)h.blind+=dt;else h.blind=0;
 if(h.blind>.43f){BeginReply(r.position);h.departed=true;h.Set(Intent.Retreat,b.home);return true;}
 if(h.age>15.8f||h.witness>9.8f&&h.age>12){h.departed=true;h.Set(Intent.Retreat,b.home);}
 return true;}
 if(h.mode==Intent.Intimidate&&day>2&&d>Spacing+2)return false;
 if((d<Spacing+2&&b.los||d<Spacing*.78f||h.departed)&&h.mode!=Intent.Ignore){
 if(!h.departed||h.mode!=Intent.Retreat){
 if(h.witness>.3f)BeginReply(r.position);
 h.departed=true;h.Set(Intent.Retreat,Shoulder(b,h));}
 b.state=6;b.goal=h.last;
 if(h.age<1.8f&&GroundRange(r.position,b.home)<4)h.target=b.home;
 else if(h.age<1.92f||GroundRange(r.position,h.target)<1||h.blocked>.45f)h.target=Shoulder(b,h);
 float easeIn=SmoothStep(0,1,h.age/.85f);
 float pace=h.age<1.8f?1.91f:Lerp(2.05f,4.5f,Clamp01((Spacing+5-d)/10));
 Advance(b,h,pace*easeIn,.07f,dt);
 b.tilt=h.side*24*(1-SmoothStep(0,1,h.age/2.8f));
 if(h.age>12||Dist(r.position.x,r.position.z)>26&&d>Spacing){
 h.Set(Intent.Ignore,h.last);h.release=12+h.patience;}
 return true;}
 return false;}
}
