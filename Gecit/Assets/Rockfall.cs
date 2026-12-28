using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass {
 class Fragment{
 public Transform model;public Vector3 speed;public float size;public int hits;
 }
 readonly Fragment[] pieces=new Fragment[17];
 Vector3 fallFace,fallDir;
 int impacts;
 float lastTumble,clatter;
 void StartTumble(){
 impacts=0;lastTumble=-1;clatter=0;
 fallDir=origin-wallSound;fallDir.y=0;fallDir.Normalize();
 var eye=wallSound+fallDir*6+Vector3.up*1.14f;
 fallFace=wallSound+Vector3.up;
 if(Physics.Raycast(eye,-fallDir,out var hit,11)){
 fallFace=hit.point;fallDir=Vector3.Lerp(fallDir,hit.normal,.52f).normalized;}
 else fallFace.y=SnowHeight(fallFace.x,fallFace.z)+.45f;
 for(int j=0;j<pieces.Length;j++){
 var f=pieces[j]??=new Fragment{model=Show(transform,crags[1+2*(j%4)],stone,Vector3.zero,"Döküntü")};
 f.model.gameObject.SetActive(false);
 f.size=.047f+.067f*(1+Sin(j*21.6f));
 f.model.localScale=V(f.size,f.size*.75f,f.size*.81f);f.hits=0;
 }
 }
 void Tumble(float t){
 if(lastTumble<0)lastTumble=t;
 float dt=Min(.075f,t-lastTumble);lastTumble=t;
 for(int j=0;j<pieces.Length;j++){
 var f=pieces[j];float a=t-1.88f-j*.052f;
 if(a<0||f.hits>3)continue;
 if(!f.model.gameObject.activeSelf){
 var lateral=Vector3.Cross(fallDir,Vector3.up);
 var point=fallFace+lateral*(.35f*Sin(j*2.7f))+fallDir*f.size;
 point.y=Max(point.y,SnowHeight(point.x,point.z)+f.size);
 f.model.position=point;
 f.model.gameObject.SetActive(true);
 f.speed=fallDir*(1.8f+1.12f*Cos(j*3.6f))+lateral*Sin(j*11)*1.4f+Vector3.up*(.56f*Cos(j));}
 f.speed.y-=9.81f*dt;
 var p=f.model.position+f.speed*dt;
 float floor=SnowHeight(p.x,p.z)+.62f*f.size;
 if(p.y<=floor&&f.speed.y<0){
 p.y=floor;
 if(f.hits==0){
 impacts++;Kick(p,.27f+f.size,-fallDir);
 if(t>clatter){Voice(1,p,.29f,.86f+.5f*Sin(j),0,false);clatter=t+.105f;}}
 f.hits++;f.speed=V(f.speed.x*.61f,-f.speed.y*.35f,f.speed.z*.61f);}
 f.model.position=p;
 f.model.Rotate(V(217,63+j*8,121)*dt*f.speed.magnitude);
 }}
 void BreathingWall(float t){
 if(beat==0&&t>.7f){Voice(10,wallSound,.37f,.74f,0,false);beat++;}
 if(beat==1&&t>2.2f){
 var side=Vector3.Cross(axis,Vector3.up);
 Voice(17,origin+side*6+Vector3.up,.48f,.71f,0,false);
 Voice(17,origin-side*8+Vector3.up,.28f,.97f,.29f,false);beat++;}
 if(beat==2&&t>4.83f){hushUntil=clock+2;beat++;}
 if(beat==3&&t>6.34f){
 var back=faced?wrongSound:wallSound;
 Voice(called?5:12,back,.53f,called?.71f:.57f,0,false);
 Voice(10,origin-axis*.8f+Vector3.up,.3f,.87f,.23f,false);beat++;
 stress=Clamp01(stress+.12f);}
 }
}
