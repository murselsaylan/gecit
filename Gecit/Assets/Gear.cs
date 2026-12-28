using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass {
 Transform[] bootsPivot=new Transform[2];
 Transform needle, mitten;
 Mesh dust;
 Vector3[] flakes=new Vector3[600*3];
 static Transform Pack(Transform p,Material m,Vector3 center,float w,float h,float l,float square=.26f){
 var g=Loft(new[]{V(0,-h,0),V(.88f*w,-h,.88f*l),V(w,-.89f*h,l),V(w,.89f*h,l),V(.88f*w,h,.88f*l),V(0,h,0)},28);
 for(int i=0;i<g.v.Count;i++){
 var a=g.v[i];g.v[i]=V(w*Sign(a.x)*Pow(Abs(a.x/w),square),a.y,l*Sign(a.z)*Pow(Abs(a.z/l),square));}
 return Show(p,g.Mesh(),m,center);
 }
 static Transform Hoop(Transform p,Material m,Vector3 center,float w,float h,float tube){
 var g=new Geo();
 for(int a=0;a<=48;a++)for(int j=0;j<=8;j++){
 float u=a*PI/24,v=j*PI/4;
 int k=g.v.Count;g.Add(V(Cos(u)*(w+tube*Cos(v)),Sin(u)*(h+tube*Cos(v)),tube*Sin(v)));if(a*j>0)g.Quad(k-10,k-1,k-9,k);}
 return Show(p,g.Mesh(),m,center);}
 void Gear(){
 Material sand=Mat("a57243"),teal=Mat("36595a"),ivory=Mat("efe7ce"),glove=Mat("48464a");
 torso=Node("Parka",transform,Vector3.zero);
 Oval(torso,cloth,V(0,.076f,0),.244f,.394f,.193f);
 Pack(torso,black,V(0,-.09f,.004f),.23f,.05f,.168f);
 Pack(torso,metal,V(0,-.09f,.17f),.05f,.036f,.013f);
 for(int i=0;i<2;i++){
 float s=i*2-1;
 var leg=bootsPivot[i]=Node("Tozluk",torso,V(.124f*s,-.1f,0));
 Oval(leg,cloth,V(0,-.34f,.044f),.109f,.424f,.123f);
 Pack(leg,leather,V(0,-.79f,.092f),.09f,.091f,.174f,.59f);
 Pack(leg,black,V(0,-.868f,.092f),.095f,.026f,.178f,.59f);
 for(int j=0;j<4;j++)Pack(leg,sand,V(0,-.701f,.129f+j*.024f),.048f,.005f,.004f);
 }
 hand=Node("Eldiven",cam.transform,V(.26f,-.285f,.39f));
 mitten=Node("Sağ el",hand,V(.042f,-.037f,-.018f));
 var sleeve=Show(mitten,Loft(new[]{V(.1f,-.36f,.092f),V(.103f,-.25f,.093f),V(.085f,-.16f,.085f),V(.094f,-.13f,.095f),V(.065f,-.07f,.072f),V(.066f,-.02f,.064f),V(.012f,0,.012f)},24,.068f).Mesh(),sand,Vector3.zero);
 sleeve.localEulerAngles=V(48,0,26);
 Pack(sleeve,cloth,V(0,-.048f,0),.071f,.019f,.069f,.86f);
 Pack(sleeve,black,V(0,-.022f,0),.063f,.009f,.065f,.84f);
 Oval(mitten,glove,V(.009f,.033f,0),.044f,.067f,.049f);
 for(int i=0;i<4;i++){
 var f=Oval(mitten,glove,V(-.012f,.068f-.024f*i,.031f),.054f,.015f,.018f);
 f.localEulerAngles=V(0,-12,5);Oval(f,leather,V(-.045f,0,-.014f),.014f,.014f,.029f);}
 Oval(mitten,leather,V(-.031f,.046f,-.04f),.025f,.052f,.019f).localEulerAngles=V(0,0,48);
 for(int i=1;i<=6;i++)items[i]=Node("Araç "+i,hand,V(-.036f,.02f,0));
 var b=items[1];b.localEulerAngles=V(-24,-15,8);
 Pack(b,black,Vector3.zero,.063f,.017f,.027f);
 for(int i=-1;i<=1;i+=2){
 var tube=Pack(b,teal,V(.048f*i,0,0),.039f,.083f,.039f,1);
 tube.localEulerAngles=V(90,0,0);
 for(int j=0;j<4;j++)Pack(tube,j==2?sand:black,V(0,-.066f+j*.04f,0),.04f,.005f,.04f,1);
 Pack(tube,black,V(0,-.092f,0),.029f,.019f,.029f,1);
 Oval(tube,teal,V(0,-.111f,0),.021f,.004f,.021f);
 Hoop(tube,metal,V(0,-.111f,0),.022f,.022f,.001f).localEulerAngles=V(90,0,0);}
 var c=items[2];c.localEulerAngles=V(-24,0,0);
 Pack(c,sand,Vector3.zero,.065f,.066f,.016f,1);
 Oval(c,ivory,V(0,0,-.016f),.059f,.059f,.004f);
 Hoop(c,black,V(0,0,-.018f),.061f,.061f,.003f);
 for(int j=0;j<32;j++)Pack(c,black,V(.051f*Sin(j*PI/16),.051f*Cos(j*PI/16),-.02f),.0009f,j%4==0?.006f:.002f,.001f).localEulerAngles=V(0,0,-j*11.25f);
 needle=Node("Kuzey",c,V(0,0,-.023f));Oval(needle,red,V(0,.021f,0),.006f,.025f,.002f);Oval(needle,black,V(0,-.021f,0),.006f,.025f,.002f);
 var map=items[3];map.localEulerAngles=V(-26,0,6);
 for(int i=0;i<3;i++)Pack(map,i==1?bone:ivory,V(-i*.072f,.018f,0),.037f,.115f,.001f).localEulerAngles=V(0,(i%2==0?1:-1)*10,0);
 var radioBody=items[4];Pack(radioBody,black,Vector3.zero,.047f,.098f,.029f);
 Pack(radioBody,teal,V(0,.049f,-.029f),.036f,.018f,.003f);
 for(int i=0;i<7;i++)Pack(radioBody,glove,V(0,.016f-i*.007f,-.03f),.035f,.002f,.002f);
 Pack(radioBody,black,V(-.029f,.163f,0),.006f,.073f,.006f,1);
 Pack(radioBody,red,V(.024f,.101f,0),.013f,.012f,.013f,1);
 var kit=items[5];Pack(kit,red,Vector3.zero,.089f,.07f,.034f);
 Pack(kit,ivory,V(0,0,-.035f),.012f,.038f,.002f);Pack(kit,ivory,V(0,0,-.035f),.038f,.012f,.002f);
 var rig=items[6];for(int i=0;i<9;i++)Hoop(rig,i%3==0?sand:red,V(-.028f,.01f,.011f*i),.062f+.003f*Sin(i),.138f,.006f).localEulerAngles=V(0,0,2*i);
 Hoop(rig,metal,V(0,.086f,-.012f),.032f,.059f,.007f).localEulerAngles=V(0,0,-30);
 var g=new Geo();for(int i=0;i<flakes.Length;i++){g.Add(Vector3.zero);g.t.Add(i);}
 dust=g.Mesh();dust.MarkDynamic();
 var r=Show(transform,dust,ivory,Vector3.zero,"Savruntu").GetComponent<Renderer>();r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 }
 void Weather(float dt){
 needle.localEulerAngles=V(0,0,lag);
 for(int i=0;i<2;i++)bootsPivot[i].localEulerAngles=V(-Sin(stride+i*PI)*Min(speed*10,27)-(ducked?26:0),0,0);
 hand.localEulerAngles=V(1.4f*Sin(clock*2),.6f*Sin(stride),1.7f*Sin(stride*.5f));
 float exhale=lungs.time/4.5f;
 for(int i=0;i<600;i++){
 Vector3 center,w,h;
 if(i<490){
 float x=Repeat(i*21.413f+driftDistance*(.31f+.075f*Sin(i)),42)-21+pos.x,z=Repeat(i*11.326f,40)-20+pos.z;
 var wakeCell=WakeAt(x,z);float lift=wakeCell.b/255f;
 float breeze=1-(AirDirection.x>0?wakeCell.r:wakeCell.g)/255f;
 z+=lift*.52f*Sin(clock*3+i);
 center=P(x,z,.057f+(.48f*breeze+lift)*Abs(Sin(i*73+clock)));w=V(.048f*breeze,.022f*lift,0);h=V(0,.012f,.008f);
 }else{
 float f=Repeat(exhale-.53f+(i-490)*.0014f,1)*2.8f,k=Sin(PI*f)*.00125f;
 center=cam.transform.TransformPoint(V(-.064f+f*(AirDirection.x*.42f*localWind+.22f*Cos(i*31)),.11f-.14f*Sin(f*PI)+Sin(i*76)*f*.16f,.39f+f*.63f+(f>1||zoomed? -4:0)));
 w=cam.transform.right*k;h=cam.transform.up*k;
 }
 flakes[i*3]=center-w;flakes[i*3+1]=center+h;flakes[i*3+2]=center+w;
 }
 dust.vertices=flakes;dust.RecalculateBounds();dust.RecalculateNormals();
 }
}
