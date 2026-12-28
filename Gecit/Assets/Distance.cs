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
 return self==phantom||!phantom.root.gameObject.activeSelf||SweepFree(from,to,phantom.root.position,radius);}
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
 if(closeHunter==b&&(!b.los&&clock-Max(h.seen,h.heard)>3||d>60))ReleaseClose(b);
 if(closeHunter==b)return false;
 if(!h.departed&&h.mode==Intent.Observe&&d>Spacing+2){
 b.state=1;b.goal=h.last;
 if(h.age<1.4f)b.tilt=0;
 else {
 var dest=h.vanished?r.position:ledge.edge;
 if(!h.vanished&&GroundRange(r.position,b.home)<4){
 h.target=dest;Advance(b,h,1.45f,.025f,dt);}
 b.tilt=SmoothStep(0,28,Clamp01((h.age-2)/1.45f))*h.side;}
 if(b.los&&dot>.94f&&h.age>1.5f)h.witness+=dt;
 if(h.witness>.7f&&!h.vanished&&dot<.22f)h.blind+=dt;else h.blind=0;
 if(h.blind>.43f&&TrySwitch(b,h))return true;
 if(h.age>10||h.witness>5.2f){h.departed=true;h.Set(Intent.Retreat,h.vanished?Shoulder(b,h):b.home);}
 return true;}
 if(h.mode==Intent.Intimidate&&day>2&&d>Spacing+2)return false;
 if((d<Spacing+2&&b.los||d<Spacing*.78f||h.departed)&&h.mode!=Intent.Ignore){
 if(!h.departed||h.mode!=Intent.Retreat){
 if(!h.vanished&&h.witness>.3f)BeginReply(r.position);
 h.departed=true;h.Set(Intent.Retreat,Shoulder(b,h));}
 b.state=6;b.goal=h.last;
 if(h.age<1.2f&&GroundRange(r.position,b.home)<4&&!h.vanished)h.target=b.home;
 else if(h.age<1.3f||GroundRange(r.position,h.target)<1||h.blocked>.45f)h.target=Shoulder(b,h);
 Advance(b,h,d<Spacing?5.4f:3.2f,.25f,dt);
 if(h.age>12||Dist(r.position.x,r.position.z)>26&&d>Spacing){
 h.Set(Intent.Ignore,h.last);h.release=12+h.patience;}
 return true;}
 return false;}
 bool TrySwitch(Bird b,Hunter h){
 // Both silhouettes must be outside the field of view. No sound follows the listener.
 var old=b.root.position;
 if(Vector3.Dot(cam.transform.forward,(old-cam.transform.position).normalized)>.16f)return false;
 for(int k=0;k<10;k++){
 float z=pos.z+43+k*3;
 var p=P(PathX(z,pos.x<0)+Sign(pos.x-old.x)*(8+k%4),z);
 if(!Standable(p)||!Unoccupied(b,p,p,Space+6)||!Visible(cam.transform.position,p+Vector3.up*2.6f))continue;
 if(Vector3.Dot(cam.transform.forward,(p-cam.transform.position).normalized)>.12f)continue;
 b.root.position=p;h.vanished=true;h.witness=h.age=0;b.los=false;
 BeginReply(old);Voice(14,old,.21f,.59f,.36f,false);return true;}
 return false;}

}
