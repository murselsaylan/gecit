using UnityEngine;
using static UnityEngine.Mathf;
using R=UnityEngine.Random;
public partial class Pass{
 class Bird{
 public Transform root,body,neck,face,eyes,arms;public Transform[] knees=new Transform[2];public GameObject[] fine=new GameObject[4];
 public float tilt,sit=1,heat,gaze,back,timer,last,alarm,seen,step,echo,attention,rest;
 public bool mimic;public int id,trigger,warnings,state,result;public bool los,heard;public Vector3 home,goal;
 }
 Transform Coat(Transform par,int count,float w,float h,float depth,float len,bool thin=false){
 var g=new Geo();
 for(int j=0;j<count;j++){
 float a=R.value*PI*2,f=R.Range(-.8f,.96f),r=Sqrt(1-f*f),seed=R.value;
 Vector3 outwards=V(Cos(a),0,Sin(a)),side=V(-Sin(a),0,Cos(a)),start=V(w*r*Cos(a),h*f,depth*r*Sin(a));
 float length=len*R.Range(.45f,1.14f),width=(thin?.004f:.021f)*R.Range(.45f,1.35f),tw=R.Range(-2f,2f);
 for(int k=0;k<=10;k++){
 float u=k*.1f;
 float radius=Sqrt(Max(0,1-Pow(Max(0,f-length*u/h),2)));
 Vector3 p=start+V(w*Cos(a),0,depth*Sin(a))*(radius-r)+outwards*(u*.085f+.013f*Sin(10*u+seed*7)+u*u*seed*.12f)+side*(.032f*Sin(8*u+a*6)+u*tw*.048f)-Vector3.up*length*u;
 var edge=(side*Cos(u*tw)+outwards*Sin(u*tw))*width*(1-u*u);
 int i=g.v.Count;g.Add(p-edge,u,seed);g.Add(p+edge,u,seed);if(k>0)g.Quad(i-2,i-1,i,i+1);}
 }return Show(par,g.Mesh(),fur,Vector3.zero,"Lif");}
 Bird Make(int id,float x,float z,float scale){
 var b=new Bird{id=id,home=P(x,z),goal=P(x,z)};b.root=Node("Alba",transform,b.home);b.root.localScale=V(scale*(1+.04f*id),scale,scale);
 b.body=Node("Omurga",b.root,V(0,2.45f,0));
 Oval(b.body,skin,Vector3.zero,.41f,1.26f,.37f);
 Coat(b.body,1300,.423f,1.27f,.39f,1.65f+id*.08f);b.fine[0]=Coat(b.body,2200,.445f,1.28f,.405f,1.88f,true).gameObject;
 b.neck=Node("Boyun",b.body,V(0,.83f,0));var n=Oval(b.neck,skin,V(0,.22f,.06f),.227f,.51f,.26f);Coat(n,440,.24f,.54f,.27f,.54f);
 b.face=Node("Baş",b.neck,V(0,.52f,.18f));Oval(b.face,skin,Vector3.zero,.204f,.225f,.269f);
 var before=R.state;
 var crown=Node("Alın tüyleri",b.face,V(0,.139f,.035f));
 Coat(crown,650,.167f,.108f,.16f,.107f,true);
 for(int j=-1;j<=1;j+=2){
 var cheek=Node("Yanak tüyleri",b.face,V(.139f*j,-.038f,.058f));
 Coat(cheek,380,.071f,.137f,.106f,.36f,true);}
 R.state=before;
 var cap=Node("Tepe",b.face,V(0,.075f,-.087f));Coat(cap,405,.218f,.186f,.227f,.38f);b.fine[1]=Coat(cap,570,.238f,.2f,.24f,.41f,true).gameObject;
 b.eyes=Node("Bakış",b.face,Vector3.zero);
 var bill=Loft(new[]{V(.115f,0,.115f),V(.104f,.14f,.098f),V(.047f,.51f,.048f),V(.014f,.735f,.022f),V(.002f,.79f,.002f)},18);
 for(int i=0;i<bill.v.Count;i++){var p=bill.v[i];bill.uv[i]=new Vector2(SmoothStep(0,1,p.y*2-.6f),0);bill.v[i]=p+Vector3.forward*.15f*Pow(p.y/.79f,5);}
 Show(b.face,bill.Mesh(),bone,V(0,-.033f,.187f),"Gaga").localEulerAngles=V(118,0,0);
 b.arms=Node("Omuz",b.body,V(0,.47f,0));
 for(int i=0;i<2;i++){float s=2*i-1;
 Oval(b.face,leather,V(s*.116f,.004f,.208f),.044f,.041f,.037f);
 Oval(b.eyes,black,V(s*.116f,.006f,.231f),.030f,.027f,.027f);
 Oval(b.eyes,skin,V(s*.114f,.018f,.255f),.003f,.003f,.002f,8);
 var brow=Oval(b.face,skin,V(s*.121f,.049f,.195f),.051f,.009f,.041f);brow.localEulerAngles=V(0,0,s*8);
 var arm=Oval(b.arms,skin,V(.408f*s,-.46f,0),.147f,.71f,.22f);Coat(arm,320,.184f,.77f,.258f,1.45f);
 var knee=b.knees[i]=Oval(b.root,skin,V(.26f*s,1,0),.225f,.49f,.25f);
 Coat(knee,390,.238f,.52f,.26f,1.18f);b.fine[i+2]=Coat(knee,490,.25f,.54f,.27f,1.3f,true).gameObject;}
 return b;}
 void Pose(Bird b,float dt,float d){
 float t=Time.time,s=b.sit=Mathf.MoveTowards(b.sit,b.state==5?.89f:b.state==2?(b.mimic?1:0):b.state==0?1:0,dt*.66f);
 foreach(var g in b.fine)if(g.activeSelf!=(d<30||zoomed))g.SetActive(d<30||zoomed);
 float a=b.attention=MoveTowards(b.attention,b.seen>1||b.state>0?1:0,dt*.75f);
 var look=b.goal-b.root.position;look.y=0;
 if(look.sqrMagnitude>.01f)b.root.rotation=Quaternion.RotateTowards(b.root.rotation,Quaternion.LookRotation(look),dt*180);
 b.body.localPosition=V(.038f*Sin(b.step),2.43f-s*1.16f+.019f*Sin(t*1.7f),-.23f*s);
 b.body.localEulerAngles=V(s*9,0,b.state==3?29:2*Sin(t*.46f+b.id));
 b.arms.localEulerAngles=V(-s*57-b.heat*2,0,0);
 for(int i=0;i<2;i++)b.knees[i].localPosition=V((2*i-1)*(.19f+.32f*s),.9f+s*.17f+.085f*Sin(b.step+i*PI),s*.75f+.16f*Cos(b.step+i*PI));
 b.neck.localEulerAngles=V((b.state==5?38:9+11*s)+5*Sin(t*.63f),0,0);
 b.face.localEulerAngles=V((b.state==5?-9:-16*s)+4*Sin(t*.72f),74*(1-a),b.tilt+4*Sin(t*.8f));b.eyes.localEulerAngles=V(0,-11*Sin(PI*a),0);
 }
}
