using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 Vector3 wallSound,wrongSound;
 float veil;
 bool faced,called;
 static readonly int airIdVeil=Shader.PropertyToID("_Veil");
 void ClearHollow(){

 veil=0;
 }
 void OpenHollow(){
 faced=called=false;
 float cost=999;
 wallSound=origin+across*10+axis*7;
 foreach(var rock in blocks){
 if(rock.y<1.7f)continue;
 Vector3 off=V(rock.x-origin.x,0,rock.z-origin.z);
 float score=Abs(off.magnitude-11)+4*(1-Vector3.Dot(axis,off.normalized))+Max(0,3-rock.y);
 if(score>=cost||off.magnitude<4)continue;
 cost=score;wallSound=P(rock.x,rock.z,1.15f)-off.normalized*rock.y*.75f;}
 wrongSound=origin-axis*3.2f-across*1.7f+Vector3.up;
 lullLength=9;
 if(sequence==4)StartTumble();
 if(sequence==4)Voice(16,wallSound,.65f,.88f,0,false);
 else Voice(17,wallSound,.43f,1,0,false);
 }
 void Hollow(float t){
 var line=(wallSound-cam.transform.position).normalized;
 if(t>.52f&&t<3.35f&&Vector3.Dot(cam.transform.forward,line)>.88f)faced=true;
 if(t>1&&t<5&&(ptt>0||micLevel>=2))called=true;
 if(sequence==4){
 Tumble(t);
 if(beat==0&&t>1.7f){Voice(9,fallFace,.63f,1.08f,0,false);beat++;}
 if(beat==1&&t>3.5f){Voice(16,faced?wrongSound:wallSound,.49f,.68f,0,false);beat++;}
 if(beat==2&&t>5.82f){
 Voice(called?5:17,faced?wrongSound:wallSound,.57f,called?.74f:.83f,0,false);
 stress=Clamp01(stress+.08f);beat++;}
 }else if(sequence==6){BreathingWall(t);}else{
 veil=SmoothStep(0,1,(t-.7f)/2.6f)*(1-SmoothStep(0,1,(t-5.5f)/4));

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
