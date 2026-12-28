using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 Vector3 wallSound,wrongSound,groove,drag;
 float veil;
 bool faced,called;
 static readonly int cutId=Shader.PropertyToID("_SnowCut");
 static readonly int airIdVeil=Shader.PropertyToID("_Veil");
 static readonly int courseId=Shader.PropertyToID("_Course");
 void ClearHollow(){
 Shader.SetGlobalFloat(airIdVeil,0);Shader.SetGlobalVector(cutId,Vector4.zero);
 veil=0;
 }
 void OpenHollow(){
 faced=called=false;
 float cost=999;
 wallSound=origin+across*10+axis*7;
 foreach(var rock in blocks){
 if(rock.y<1.7f)continue;
 Vector3 off=V(rock.x-origin.x,0,rock.z-origin.z);
 float score=Abs(off.magnitude-12)+Max(0,-Vector3.Dot(axis,off))*2;
 if(score>=cost||off.magnitude<4)continue;
 cost=score;wallSound=P(rock.x,rock.z,1.15f)-off.normalized*rock.y*.75f;}
 wrongSound=origin-axis*3.2f-across*1.7f+Vector3.up;
 groove=origin+axis*12-across*3.6f;
 drag=(origin+axis*1.3f-groove).normalized;
 Shader.SetGlobalVector(courseId,new Vector4(groove.x,groove.z,drag.x,drag.z));
 lullLength=9;
 if(sequence==4)Voice(16,wallSound,.65f,.88f,0,false);
 else Voice(17,wallSound,.43f,1,0,false);
 }
 Vector3 Furrow(float along){
 var p=groove+drag*along+V(-drag.z,0,drag.x)*(.54f*Sin(along*1.16f));
 return V(p.x,SnowHeight(p.x,p.z),p.z);}
 void Hollow(float t){
 var line=(wallSound-cam.transform.position).normalized;
 if(t>.52f&&t<3.35f&&Vector3.Dot(cam.transform.forward,line)>.88f)faced=true;
 if(t>1&&t<5&&(ptt>0||micLevel>=2))called=true;
 if(sequence==4){
 float progress=SmoothStep(0,11.17f,(t-2.18f)/4.04f);
 float opacity=1-SmoothStep(0,1,(t-8)/1.94f);
 Shader.SetGlobalVector(cutId,new Vector4(progress,opacity,0,0));
 if(beat==0&&t>1.64f){Voice(16,faced?wrongSound:wallSound,.51f,.66f,0,false);beat++;}
 if(beat==1&&t>2.36f){Voice(14,Furrow(2),.56f,.68f,0,false);beat++;}
 if(beat>=2&&beat<17&&progress>=(beat-2)*.76f){
 var q=Furrow(progress);
 Kick(q,.44f+progress*.064f,drag);
 if(beat%3==0)Voice(1,q,.18f+.018f*beat,.53f+.04f*beat,0,false);
 beat++;}
 if(beat==17&&t>6.69f){
 Voice(called?5:16,called?wallSound:origin+Vector3.up*.12f,.56f,called?.82f:.61f,0,!called);
 stress=Clamp01(stress+.09f);beat++;}
 }else{
 veil=SmoothStep(0,1,(t-.7f)/2.6f)*(1-SmoothStep(0,1,(t-5.5f)/4));
 Shader.SetGlobalFloat(airIdVeil,veil);
 if(beat==0&&t>1.38f){Voice(12,wrongSound,.41f,.79f,0,false);beat++;}
 if(beat==1&&t>2.36f){Voice(16,origin+axis*16,.4f,1.34f,0,false);beat++;}
 if(beat==2&&t>3.42f){
 hushUntil=clock+2.2f;beat++;}
 if(beat==3&&t>5.61f){
 var place=faced?wrongSound:wallSound;
 Voice(called?13:17,place,.62f,called?.68f:.82f,0,false);
 Trace(origin+axis*7+across*1.4f,-axis);beat++;}
 }
 }
}
