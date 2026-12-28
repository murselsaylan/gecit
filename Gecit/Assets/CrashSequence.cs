using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 Transform cabin,kit,wreck,loose;
 float flight,wake,skip;
 bool flying;
 AudioSource motor;
 Light lamp;
 void SetupCrash(){
 cabin=Node("Kabin",transform,Vector3.zero);wreck=Node("Gövde",transform,P(-4,1,1.04f));
 var trim=Mat("c8c3b5");var navy=Mat("263749");var paint=Mat("b8bfc0");
 Pack(cabin,navy,V(0,-1,0),1.54f,.08f,5);
 Pack(cabin,trim,V(0,1.25f,0),1.54f,.09f,5);
 for(int side=-1;side<=1;side+=2){
 Pack(cabin,trim,V(side*1.5f,-.66f,0),.09f,.45f,5);
 Pack(cabin,trim,V(side*1.5f,.85f,0),.09f,.46f,5);
 Pack(cabin,navy,V(side*1.37f,-.3f,0),.07f,.026f,5);
 Pack(cabin,metal,V(side*1.28f,.83f,0),.32f,.18f,5);
 Pack(cabin,bone,V(side*.96f,.8f,0),.023f,.014f,5);
 for(int j=-4;j<=4;j++){
 float z=j*1.12f;
 Pack(cabin,trim,V(side*1.49f,.09f,z+.56f),.09f,.39f,.224f);
 for(int k=0;k<3;k++)Hoop(cabin,k==1?black:metal,V(side*(1.399f-k*.019f),.09f,z),.353f-k*.014f,.34f-k*.014f,.025f).localEulerAngles=V(0,90,0);
 var seat=Node("Koltuk",cabin,V(side*.94f,-.48f,z));
 Pack(seat,navy,Vector3.zero,.32f,.08f,.36f);
 var back=Pack(seat,navy,V(0,.31f,-.36f),.32f,.49f,.074f);
 back.localEulerAngles=V(-8,0,0);
 Pack(seat,leather,V(0,.73f,-.37f),.28f,.125f,.093f);
 Pack(seat,metal,V(-side*.34f,.18f,0),.04f,.035f,.29f);
 Pack(seat,trim,V(0,.33f,-.476f),.242f,.148f,.014f);
 Pack(seat,metal,V(0,.49f,-.501f),.042f,.018f,.014f);
 }}
 for(int s=-1;s<=1;s+=2)Pack(cabin,trim,V(0,0,s*5),1.55f,1.26f,.12f);
 lamp=Node("Tavan",cabin,V(0,.89f,.22f)).gameObject.AddComponent<Light>();lamp.range=4;lamp.color=new Color(1,.86f,.63f);
 loose=Pack(cabin,red,V(-.44f,-.83f,1),.13f,.12f,.19f);
 // Fixed to an actual summit vertex in the elevation mesh.
 phantom.root.position=summit;phantom.root.rotation=Quaternion.Euler(0,86,0);
 phantom.state=1;phantom.goal=V(0,320,-272);Pose(phantom,1,1400);phantom.root.gameObject.SetActive(true);
 motor=Loop(6);motor.Stop();motor.clip=CabinTone(0,2);motor.volume=.29f;motor.Play();
 ringing=gameObject.AddComponent<AudioSource>();ringing.clip=CabinTone(1,8);
 pulse=gameObject.AddComponent<AudioSource>();pulse.clip=CabinTone(2,1);
 wreck.localEulerAngles=V(-9,54,15);
 for(int j=0;j<7;j++){
 float z=j-4;
 Hoop(wreck,metal,V(0,0,z),1.72f,1.79f,.062f);
 for(int k=0;k<32;k++){
 float a=k*PI/16;
 if(j>2&&k>6+j&&k<14||j>4&&k<j*2)continue;
 var plate=Pack(wreck,k==3||k==14?red:paint,V(1.72f*Cos(a),1.79f*Sin(a),z),.064f,.183f,.53f);
 plate.localEulerAngles=V(j==6?k%4*9:0,0,k*11.25f);
 if(k==2||k==15)Oval(plate,black,V(.064f,0,0),.039f,.124f,.2f);}}
 for(int j=0;j<17;j++){
 var rib=Pack(wreck,j%3==0?leather:metal,V(1.66f*Cos(j*.37f),1.72f*Sin(j*.37f),2.11f),.024f,.024f,.38f+.23f*Sin(j*3));
 rib.localEulerAngles=V(j*37,42*Sin(j),17);}
 var wing=Pack(transform,paint,P(5,5,.57f),3.41f,.14f,1.08f,.59f);wing.localEulerAngles=V(5,27,13);
 Pack(wing,red,V(2.96f,0,0),.38f,.154f,1.04f);
 Hoop(wing,metal,V(.37f,.55f,0),.65f,.65f,.125f);
 Oval(wing,black,V(.37f,.53f,-.12f),.61f,.6f,.15f);
 for(int i=0;i<19;i++){
 var blade=Pack(wing,metal,V(.37f+.27f*Cos(i*.331f),.53f+.27f*Sin(i*.331f),.06f),.29f,.04f,.029f);
 blade.localEulerAngles=V(31,0,i*18.95f+19);}
 for(int i=0;i<35;i++){var shard=Pack(transform,i%5==0?red:metal,P(Sin(i*21)*6,-7+i*.41f,.026f),.08f+.13f*Abs(Sin(i)),.028f,.26f);shard.eulerAngles=V(i%3*8,i*73,i%4*6);}
 for(int i=-1;i<=1;i+=2)for(int j=0;j<15;j++)Oval(transform,traceMat,P(i*.48f+.08f*Sin(j*.39f),-j*.64f,.012f),.11f,.021f,.64f);
 kit=Node("Acil durum",transform,P(0,2.5f,.18f));
 Pack(kit,red,Vector3.zero,.55f,.17f,.32f);
 Pack(kit,black,V(0,.16f,0),.5f,.022f,.26f);
 Pack(kit,red,V(0,.4f,.31f),.54f,.28f,.04f);
 for(int i=1;i<=6;i++){var t=Instantiate(items[i],kit);t.localPosition=V((i%3-1)*.3f,.22f,i%2*.21f-.12f);t.localRotation=Quaternion.Euler(90,0,0);t.localScale*=.7f;t.gameObject.SetActive(true);}
 hand.gameObject.SetActive(false);line.gameObject.SetActive(false);flying=true;Fly(0,0);}

 void Fly(float t,float dt){
 if(cam.farClipPlane<1000||t==0)StormView(true);
 hand.gameObject.SetActive(false);flight=t;float dive=SmoothStep(0,1,(t-39)/24),hit=Bell((t-61)/.37f)+Bell((t-64)/.32f)+Bell((t-66)/.47f);
 float shake=(.18f+.82f*dive+hit*4)*cfg.sway;
 cabin.position=V(0,312*(1-dive)+8+hit*1.2f,-480+8*t);
 cabin.eulerAngles=V(dive*17+shake*Sin(t*22),0,Sin(t*.19f)*3+dive*23*Sin(t*.8f)+hit*11);
 torso.position=cabin.TransformPoint(V(-.94f,-.44f,-.11f));torso.rotation=cabin.rotation;
 cam.transform.position=cabin.TransformPoint(V(-.94f,.08f+.008f*shake*Sin(t*48),0));
 cam.transform.rotation=cabin.rotation*Quaternion.Euler(pitch+shake*Sin(31*t),-77+yaw,shake*Cos(t*19));
 SlideCase(dt,hit);
 if(t-dt<66&&t>=66)ringing.Play();

 lamp.intensity=t>51||t>24&&Sin(t*8)>.72f?0:2.6f;
 motor.pitch=.88f+.022f*Sin(t*3)+dive*.31f*Sin(t*6);
 motor.volume=t>66?0:.37f+.18f*dive;
 if(t-dt<26&&t>=26)Voice(4,pos,.5f,.67f,0,true);
 if(t-dt<35&&t>=35)Voice(13,pos,.4f,.39f,0,true);
 if(t-dt<61&&t>=61||t-dt<64&&t>=64||t-dt<66&&t>=66){Voice(9,pos,1,.74f,0,true);Voice(14,pos,1,.5f,.1f,true);}
 if(t>=72)FinishCrash();}
 void FinishCrash(){
 motor.Stop();cabin.gameObject.SetActive(false);flying=false;StormView(false);
 wake=4;stress=.48f;pitch=32;yaw=lag=0;nextIncident=clock+21;Say(Goal(),10);}
 void StartDay(){
 rules=Resources.Load<ExpeditionRules>("Sefer");
 SetupCrash();IceTunnel();
 if(survey){FinishCrash();wake=stress=0;pitch=-7;collected=true;kit.gameObject.SetActive(false);return;}
 if(System.IO.File.Exists(SavePath)){loading=paused=true;}
 }
 void CrashGUI(float w,float h){
 float alpha=flying?SmoothStep(0,1,(flight-65)/1.3f):Max(wake/4,Clamp01(jump));
 if(alpha>0){GUI.color=new Color(.016f,.022f,.04f,alpha);GUI.DrawTexture(new Rect(0,0,w,h),Texture2D.whiteTexture);GUI.color=Color.white;}
 if(jump>0)GUI.Label(new Rect(0,h*.48f,w,45),day+". GÜN",title);
 if(flying&&flight<7&&!survey)GUI.Label(new Rect(0,h-72,w,35),"Fare  /  Etrafına bak       Boşluk  /  Basılı tutarak geç",label);}
}
