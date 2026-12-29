using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 struct EchoPart{public float[] samples;public float due,expires;}
 readonly System.Collections.Generic.Queue<EchoPart> parts=new();
 float listenAfter,answerAfter;
 int imitation;
 void EnqueuePart(){
 parts.Enqueue(new EchoPart{samples=fragment,due=clock+incidents.Next(60,77),expires=clock+175});
 fragment=null;captured=0;listenAfter=clock+incidents.Next(13,20);}
 void FlushParts(){
 while(parts.Count>0){var a=parts.Dequeue().samples;System.Array.Clear(a,0,a.Length);}
 listenAfter=answerAfter=gate=0;}
 bool Ready(){
 while(parts.Count>0&&clock>=parts.Peek().expires){
 var old=parts.Dequeue().samples;System.Array.Clear(old,0,old.Length);}
 return parts.Count>0&&clock>=parts.Peek().due&&clock>=answerAfter&&!voiceMimicking&&fade<=0&&jump<=0;}
 void RadioAnswer(int rate,int count){
 if(!radioArmed&&imitation%2==0&&exchange<0&&beat<0&&!HintActive&&!receiver.isPlaying&&parts.Peek().expires-clock>6){
 radioArmed=true;SpeakRx(0);answerAfter=clock+Between(2.3f,4.2f);
 incidentUntil=answerAfter+6;return;}
 try{AnswerVoice(rate,count);}finally{radioArmed=false;}}
 void AnswerVoice(int rate,int channelsCount){
 var pending=fragment;var count=captured;
 fragment=parts.Dequeue().samples;
 try{Replay(rate,channelsCount);}
 finally{System.Array.Clear(fragment,0,fragment.Length);fragment=pending;captured=count;}
 answerAfter=clock+incidents.Next(14,21);incidentUntil=clock+7;stress=Clamp01(stress+.13f);}
 void QueueTests(System.Action<bool,string> verify){
 var before=clock;fade=jump=0;SilenceMic();
 var test=new float[24000];test[17]=.018f;fragment=test;EnqueuePart();
 clock+=16;var second=fragment=new float[24000];second[124]=.025f;EnqueuePart();
 clock=before+59;verify(parts.Count==2&&!Ready(),"two local voice parts and first minute protected");
 clock=before+77;if(Ready())AnswerVoice(16000,1);
 verify(voiceMimicking&&parts.Count==1&&test[17]==0&&!Ready(),"first part consumed, feedback gate closed");
 ClearEcho();clock=before+99;verify(Ready(),"second imitation available without another minute");
 SilenceMic();verify(parts.Count==0&&second[124]==0,"purge buffered imitations");clock=before;}
}
