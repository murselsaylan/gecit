using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 AudioSource ringing,pulse;
 AudioClip CabinTone(int kind,int seconds){
 int rate=24000;var samples=new float[seconds*rate];
 var rng=new System.Random(735);float air=0;
 for(int i=0;i<samples.Length;i++){
 float t=i/(float)rate;
 air=Lerp(air,(float)rng.NextDouble()*2-1,.14f);
 float phase=t*PI*2*72+.46f*Sin(PI*t);
 float beat=.52f*Bell((t-.071f)/.036f)*Sin(2*PI*(79-180*t)*t)+.32f*Bell((t-.228f)/.042f)*Sin(t*2*PI*48);
 samples[i]=kind==0?.25f*Sin(phase)+.14f*Sin(phase*2)+.117f*Sin(phase*3.5f)+.34f*air:
 kind==1?.045f*Sin(t*2*PI*3030+Sin(t*4))*Exp(-t*.46f)*Clamp01(t*11):beat;}
 var clip=AudioClip.Create("Gövde "+kind,samples.Length,1,rate,false);clip.SetData(samples,0);return clip;}
 Vector3 drift;
 void SlideCase(float dt,float hit){
 if(dt<=0)return;
 var p=loose.localPosition;
 drift+=(cabin.InverseTransformDirection(Physics.gravity)+V(4*hit,11*hit,-hit*8))*dt;
 drift*=Exp(-dt*(p.y<-.78f?2.6f:.38f));p+=dt*drift;
 if(p.y<-.79f){p.y=-.79f;drift.y*=-.29f;}
 if(Abs(p.x)>.42f){p.x=Sign(p.x)*.42f;drift.x*=-.45f;}
 if(Abs(p.z)>4.4f){p.z=Sign(p.z)*4.4f;drift.z*=-.33f;}
 loose.localPosition=p;
 loose.Rotate(V(drift.y,drift.x,drift.z)*dt*22);}
}
