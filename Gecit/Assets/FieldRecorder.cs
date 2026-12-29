using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 AudioSource buffeting,jacket,buckle;
 AudioLowPassFilter maskFilter;
 float limiter,clothPhase;
 void FieldSetup(){
 AudioSource Track(int channel,float seconds){
 const int rate=32000;
 var buffer=new float[(int)(rate*seconds)];
 var rng=new System.Random(4301+channel);
 float body=0,rumble=0,slow=0,fast=0;
 for(int i=0;i<buffer.Length;i++){
 float t=i/(float)rate;
 float w=(float)rng.NextDouble()*2-1;
 slow+=.012f*(w-slow);fast+=.28f*(w-fast);
 body+=.019f*(slow-body);rumble+=.005f*(body-rumble);
 float sample=0;
 if(channel==0){
 float blast=.22f+.56f*Bell((t-1.49f)*2)+.73f*Bell((t-3.8f)*4)+.46f*Bell((t-6.6f)*1.8f);
 sample=(body-rumble)*18*blast;}
 else if(channel==1){
 float fold=.36f*Bell((t-.06f)*32)+.55f*Bell((t-.179f)*16);
 sample=(fast-slow)*fold*(.62f+.28f*Sin(t*210+3*Sin(t*117)));}
 else{
 for(int j=0;j<2;j++){
 float u=t-.031f*j;
 if(u>=0)sample+=(.26f*w+.075f*Sin(u*(13351+300*j))+.19f*Sin(u*2781))*Exp(-u*106);}}
 buffer[i]=(float)System.Math.Tanh(sample)*Clamp01((seconds-t)*41)*Clamp01(t*560);}
 var clip=AudioClip.Create("Kask "+channel,buffer.Length,1,rate,false);clip.SetData(buffer,0);
 var src=Node(clip.name,transform,Vector3.zero).gameObject.AddComponent<AudioSource>();
 src.clip=clip;src.volume=0;return src;}
 buffeting=Track(0,8.4f);buffeting.loop=true;buffeting.Play();
 jacket=Track(1,.35f);buckle=Track(2,.14f);
 maskFilter=lungs.gameObject.AddComponent<AudioLowPassFilter>();
 }
 void FieldMix(float dt){
 float headwind=Abs(Vector3.Dot(cam.transform.forward,AirDirection));
 float pressure=Clamp01(audibleWind*(.37f+.58f*gust+.18f*headwind)+turnShock*.25f);
 limiter=Lerp(limiter,1/(1+.52f*pressure*pressure),Ease(dt,.23f));
 buffeting.volume=.24f*pressure*pressure*limiter*windLevel;
 buffeting.pitch=.81f+.23f*pressure;
 wind.volume*=limiter;
 lungs.volume=(lungs.volume+.035f+.035f*Clamp01(speed/3))*limiter;
 maskFilter.cutoffFrequency=1360+670*Sin(lungs.time*1.396f)+250*stress;
 if(speed>.1f&&Floor(stride/PI)!=Floor(clothPhase/PI)){
 jacket.pitch=.95f+.17f*Sin(stride*1.4f);
 jacket.volume=(running?.34f:.22f)*limiter;jacket.panStereo=.34f*Cos(stride);jacket.Play();
 if(Cos(stride*1.61f)>.53f){buckle.volume=.18f*limiter;buckle.pitch=.88f+.13f*Sin(stride);buckle.panStereo=.47f;buckle.Play();}}
 clothPhase=stride;
 }
}
