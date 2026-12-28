using UnityEngine;
using System.Collections;
using System.IO;
using static UnityEngine.Mathf;
public partial class Pass{
 // Survey only. No microphone input. Use the prepared synthetic test signal.
 StreamWriter cueSheet;
 int reelFrame;
 void Cue(int id,Vector3 at,float vol,float tone,float delay,bool local){
 if(cueSheet==null)return;
 var offset=at-cam.transform.position;
 float pan=local?0:Vector3.Dot(offset.normalized,cam.transform.right);
 cueSheet.WriteLine(System.FormattableString.Invariant($"{reelFrame} {id} {vol} {tone} {delay} {pan}"));}
 IEnumerator Showcase(){
 staging=true;subs=false;notice=0;Time.captureFramerate=24;AudioListener.volume=0;
 string path=Path.GetFullPath(Application.dataPath+"/../../Showcase");
 Directory.CreateDirectory(path);
 var src=File.ReadAllBytes(Path.Combine(path,"../Ornek.raw"));
 var buffer=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
 var rect=new Rect(0,0,Screen.width,Screen.height);
 void Export(AudioClip c,int id){
 var f=new float[c.samples*c.channels];c.GetData(f,0);
 var raw=new byte[f.Length*4];System.Buffer.BlockCopy(f,0,raw,0,raw.Length);
 File.WriteAllBytes(Path.Combine(path,id+".pcm"),raw);}
 for(int i=0;i<sounds.Length;i++)Export(sounds[i],i);
 cueSheet=new StreamWriter(Path.Combine(path,"timeline.txt"));
 const float dt=1f/24;
 for(int scene=0;scene<7;scene++){
  EndStrange();SilenceMic();ptt=0;traceStart=-100;echoAt=-1;replies=0;
  speed=stride=stress=0;up=running=false;quiet=1;day=2;stamina=1;vel=Vector3.zero;
  float z=new float[]{15,62,62,729,37,12,887}[scene];
  pos=P(PathX(z,true),z);yaw=lag=0;pitch=scene==0?10:scene==4?16:-5;
  tool=scene==1||scene==2?4:scene==6?2:1;
  View(1);pulseDue=clock+50;incidentUntil=clock+50;gust=.52f;
  int total=(scene<5?7:scene==5?8:12)*24;
  for(int frame=0;frame<total;frame++){
   clock+=dt;float t=frame*dt;
   if(scene<5&&frame==12)StartStrange(scene==0?0:scene<=2?1:scene-1);
   if(scene==0){pitch=10+SmoothStep(0,13,(t-2)/3);yaw=12*Sin(t*1.23f);}
   if(scene==1||scene==2){
    up=t>.4f&&t<5.8f;
    if(scene==2&&frame==53)Use();
    ptt=Max(0,ptt-dt);yaw=(scene==1?-1:1)*SmoothStep(0,71,(t-3)/2);
    pitch=4*Sin(t*1.06f);}
   if(scene==3){pitch=-3-12*Sin(t*.5f);yaw=SmoothStep(-10,8,t/7);}
   if(scene==4){pitch=12+SmoothStep(0,38,(t-3)/3);yaw=SmoothStep(0,-18,(t-3)/2);}
   if(scene==5){
    if(t<6.7f){
     float old=stride;Move(dt,true,true,t>2.4f);
     if(Floor(old/PI)!=Floor(stride/PI))Voice(1,pos,running?.39f:.24f,1,0,true);}
    else speed=0;
    if(frame==162)Voice(1,pos+V(-2,0,-5),.38f,.72f,.49f,false);}
   if(scene==6){
    yaw=SmoothStep(0,68,(t-2)/3)-SmoothStep(0,109,(t-5)/3)+SmoothStep(0,74,(t-8)/3);
    if(frame==48||frame==125||frame==202){
     ClearEcho();fragment=new float[24000];System.Buffer.BlockCopy(src,0,fragment,0,96000);
     Replay(16000,1);int id=15+imitation;Export(echoSource.clip,id);
     Cue(id,voiceOrigin,.86f,echoSource.pitch,0,false);}
   }
   View(dt);Weather(dt);if(scene<5)PressureTick(dt);Uncanny(dt);Blow(dt);
   yield return new WaitForEndOfFrame();
   buffer.ReadPixels(rect,0,0,false);File.WriteAllBytes(Path.Combine(path,reelFrame.ToString("D4")+".jpg"),buffer.EncodeToJPG(93));reelFrame++;
  }
  cueSheet.Flush();Debug.Log("REEL scene "+scene+" frames "+reelFrame+" beat "+beat);
 }
 cueSheet.Dispose();cueSheet=null;SilenceMic();Destroy(buffer);Time.captureFramerate=0;Application.Quit();
 }
}
