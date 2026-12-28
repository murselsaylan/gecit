using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 float hushUntil,anotherLure;
 int answered,turned;
 bool Lure(Bird b,Hunter h,float dt,float d,float dot){
 if(closeHunter!=null||d<Spacing+1||day==9||h.mode==Intent.Intimidate||h.mode==Intent.Rush||voiceMimicking){
 h.rite=-1;return false;}
 if(h.rite<0){
 if(beat>=0&&sequence>=4)return false;
 if(h.mode==Intent.Observe&&h.age<10.8f)return false;
 if(h.mode==Intent.Observe&&GroundRange(b.root.position,ledges[b].edge)>.19f)return false;
 if(clock<Max(anotherLure,h.again)||!b.los||dot<.94f||d>78||h.departed||h.age<2.8f||
 (h.mode!=Intent.Observe&&h.mode!=Intent.Stalk&&h.mode!=Intent.Approach))return false;
 h.rite=clock;h.reaction=0;h.again=clock+41;anotherLure=clock+18;
 hushUntil=clock+5;incidentUntil=Max(incidentUntil,clock+8);
 Voice(15,b.face.position,.41f,.85f,0,false);
 Voice(12,b.face.position,.46f,.63f,.25f,false);
 var wrong=pos-cam.transform.forward*3+cam.transform.right*(turned%2==0?-2:2);
 Voice(3,wrong,.33f,.87f,1.82f,false);
 Voice(10,wrong,.21f,.62f,2.12f,false);
 }
 float t=clock-h.rite;
 b.state=1;b.goal=h.last;
 if(t>1.65f&&h.reaction==0){
 if(clock-h.heard<.3f&&(micLevel>=2||ptt>0||running)){
 h.reaction=1;answered++;
 h.anger=Min(8,h.anger+1.75f+Min(2,answered*.38f));
 shared.heard=clock;shared.noise=h.source;
 Voice(5,b.face.position,.49f,.68f,0,false);
 }else if(dot<.14f){
 h.reaction=2;turned++;
 h.target=h.last+Vector3.Cross(Vector3.up,(h.last-b.root.position).normalized)*h.side*12;
 Voice(1,b.root.position,.57f,.59f,.22f,false);
 }else if(t>4.5f){
 h.reaction=3;h.anger=Max(0,h.anger-2);
 Voice(10,b.face.position,.37f,.64f,0,false);}
 }
 if(h.reaction==2&&dot<.5f&&d>Spacing+3){
 var q=b.root.position;
 if(Dist(q.x,q.z)>6)Advance(b,h,4.17f,.2f,dt);}
 if(t<(h.reaction==1?2.7f:5.24f))return true;
 h.rite=-1;
 if(h.reaction==1){
 if(day>2){h.Set(Intent.Investigate,h.source);return true;}
 h.Set(Intent.Listen,h.source);return true;}
 if(h.reaction==2){h.Set(Intent.Stalk,h.last);return true;}
 h.departed=true;h.Set(Intent.Retreat,b.home);
 return true;
 }
}
