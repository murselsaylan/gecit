using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass {
 float chorus=-100,lastGlass=-100,lastDuck=-100;
 bool glassHeld,crouchHeld,copiedDuck;
 float mountainMute;
 readonly Vector3[] shadowPath=new Vector3[64];
 int shadowIndex;
 float sampleShadow;
 void MountainTick(float dt){
 if(caller!=null&&echoSource){
 voiceOrigin=caller.face.position;
 echoSource.transform.position=voiceOrigin;}
 if(ducked!=crouchHeld){lastDuck=clock;crouchHeld=ducked;}
 if(clock-lastDuck>.84f)copiedDuck=crouchHeld;
 if(zoomed&&!glassHeld)lastGlass=clock;
 if(!zoomed&&glassHeld&&clock-lastGlass>.5f&&!HintActive&&exchange<0&&day!=9&&incidents.Next(5)==0){
 chorus=clock;
 if(clock-traceStart>17&&beat<0&&day!=9){
 var right=cam.transform.right;right.y=0;right.Normalize();
 var walk=cam.transform.forward;walk.y=0;walk.Normalize();
 var p=pos+walk*7+right*1.4f;
 Trace(P(p.x,p.z),-walk);
 Voice(1,pos-right*5,.31f,.73f,.39f,false);
 Voice(1,pos+right*3,.19f,.69f,1.05f,false);
 }
 }
 glassHeld=zoomed;
 mountainMute=MoveTowards(mountainMute,clock<hushUntil?1:0,dt*1.6f);
 float phase=clock-chorus;
 Shader.SetGlobalVector("_Massif",new Vector4((phase-3)*115,0,0,1));
 if(clock>=sampleShadow){
 sampleShadow=clock+.03f;shadowPath[shadowIndex++%64]=pos;}
 var old=shadowIndex<24?pos:shadowPath[(shadowIndex+40)%64];
 Shader.SetGlobalVector("_After",new Vector4(old.x,old.z,HintActive&&hint==Hint.Crosswind?Sin(PI*Clamp01((clock-hintAt)/(untilHint-hintAt))):0,old.y));
 }
 void EchoPose(Bird b,Motion m,float dt,float d,ref Vector3 basePos,ref Quaternion neck,ref Quaternion head){
 var h=Brain(b);
 bool watcher=d<112&&b.state==1&&h.active;
 float peek=watcher&&h.mode==Intent.Observe?SmoothStep(0,1,(h.age-1)/.85f)*(1-SmoothStep(0,1,(h.age-3.3f)/1.2f)):0;
 float unison=SmoothStep(0,1,(clock-chorus)/.27f)*(1-SmoothStep(0,1,(clock-chorus-2.4f)/1.3f));
 m.copy=MoveTowards(m.copy,watcher&&b.los&&copiedDuck?1:0,dt*1.7f);
 m.locked=MoveTowards(m.locked,watcher&&b.los&&zoomed&&b.seen>.42f?1:0,dt*4);
 basePos.y-=.69f*m.copy;
 if(watcher&&b!=sentinel){basePos.x+=peek*h.side*.18f;neck*=Quaternion.Euler(4*peek,0,14*h.side*peek);}
 neck*=Quaternion.Euler(14*m.copy,0,39*peek*h.side);
 if(b==caller&&voiceMimicking&&b.state!=4&&b.state!=5){
 float a=clock-mimicAt;
 float twist=SmoothStep(0,1,a/.6f)*(1-SmoothStep(0,1,(a-2.1f)/1.2f));
 neck*=Quaternion.Euler(-18*twist,7*twist,19*twist*h.side);
 head*=Quaternion.Euler(12*twist,0,-54*twist*h.side);}
 if(watcher){
 head*=Quaternion.Euler(-9*m.copy,-16*peek*h.side,unison*41-28*peek*h.side);
 if(m.locked>.99f&&!m.frozen){m.freeze=m.head;m.frozen=true;}
 if(m.locked<.02f)m.frozen=false;
 if(m.frozen&&h.rite<0)head=Quaternion.Slerp(head,m.freeze,m.locked);
 if(h.rite>=0){
 float age=clock-h.rite;
 float cant=SmoothStep(0,1,age/1.85f)-SmoothStep(0,1,(age-4.3f)/.44f);
 float snap=SmoothStep(0,1,(age-2.05f)/.15f)-SmoothStep(0,1,(age-3.92f)/.31f);
 neck*=Quaternion.Euler(22*cant,-32*h.side*cant,31*h.side*cant);
 head=Quaternion.Euler(-33*cant,h.side*(63*cant-58*snap),h.side*(17*cant+54*snap));
 basePos.y-=.18f*snap;
 }
 if(b.los)neck*=Quaternion.Euler(32*duckEcho,0,0);
 if(b==sentinel&&HintActive){
 float a=clock-hintAt;
 float shift=SmoothStep(0,1,(a-.52f)/1.4f);
 float bow=SmoothStep(0,1,(a-2.46f)/1.22f)-SmoothStep(0,1,(a-4.35f)/.54f);
 shift*=1-SmoothStep(0,1,(a-3.92f)/.76f);
 basePos.y-=bow*.32f;
 neck*=Quaternion.Euler(-12*shift+37*bow,28*shift,12*shift);
 head=Quaternion.Slerp(head,Quaternion.Euler(9+bow*19,-23,-14),shift);}
 b.eyes.localRotation=Quaternion.Euler(0,m.locked*9*Sign(Sin(clock*2.27f)),0);}
 }
}
