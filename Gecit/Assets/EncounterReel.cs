using UnityEngine;
using System.Collections;
public partial class Pass{
 IEnumerator EncounterReel(Bird b){
 float start=clock;
 var initialMemory=shared;
 shared=new Memory();hunters.Clear();learned=false;
 pos=P(0,0);yaw=lag=0;pitch=-7;
 int shot=0;
 for(int i=0;i<700&&shot<4;i++){
 clock+=.05f;
 speed=pos.z<16?1.68f:0;pos=P(0,pos.z+.05f*speed);
 View(.05f);Hunt(b,Vector3.Distance(pos,b.root.position),.05f,i%2==0);
 var h=Brain(b);
 if(shot==0&&h.startled&&h.mode==Intent.Approach||
 shot==1&&h.mode==Intent.Inspect&&h.age>.54f||
 shot==2&&h.mode==Intent.FakeAttack&&h.age>.15f||
 shot==3&&h.mode==Intent.Retreat&&h.age>2.1f){
 Debug.Log("SHOT "+shot+" "+h.mode+" "+(clock-start)+" "+b.root.position);
 yield return Capture("Hunt"+shot++);}
 }
 Debug.Log((shot==4?"PASS ":"FAIL ")+"live approach inspection feint withdrawal "+shot);
 speed=0;shared=initialMemory;clock=start;learned=false;hunters.Clear();lastMeeting=-100;
 b.warnings=b.state=end=0;b.seen=b.heat=b.rest=stress=0;b.los=false;b.tilt=0;b.sit=1;
 }
}
