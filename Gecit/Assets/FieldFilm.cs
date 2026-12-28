using UnityEngine;
using Unity.Collections;
using System.IO;
using System.Collections;
using static UnityEngine.Mathf;
public partial class Pass{
 IEnumerator FieldFilm(){
 staging=true;subs=false;notice=0;Time.captureFramerate=30;
 Application.runInBackground=true;AudioListener.pause=false;
 string path=Path.GetFullPath(Application.dataPath+"/../../Cliff");
 Directory.CreateDirectory(path);
 var buffer=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
 var rect=new Rect(0,0,Screen.width,Screen.height);
 pos=P(0,0);yaw=lag=0;pitch=15;day=1;collected=true;tool=1;up=false;
 const float dt=1f/30;
 clock=0;gust=.58f;quiet=1;nextIncident=nextFracture=pulseDue=100;
 using var stream=new BinaryWriter(File.Create(Path.Combine(path,"mix.raw")));
 bool audio=AudioRenderer.Start();
 Debug.Log("FIELD "+audio+" "+AudioSettings.outputSampleRate+" "+AudioSettings.speakerMode);
 float peak=0,low=1,high=-1;int fallStage=-1,replyStage=-1;
 for(int frame=0;frame<1080;frame++){
 float a=clock=frame*dt;
 if(a<11.67f){
 pitch=15+SmoothStep(0,23,a/2)-SmoothStep(0,44,(a-3)/3);
 yaw=SmoothStep(0,19,a/2)-SmoothStep(0,34,(a-3)/4);
 if(a>3.8f){
 yaw=0;float old=stride;
 Move(dt,true,true,a>5.75f);
 if(Floor(old/PI)!=Floor(stride/PI))Voice(1,pos,running?.41f:.27f,1,0,true);
 yaw=8*Sin(a*1.32f);}
 }else{
 running=false;speed=0;vel=Vector3.zero;
 yaw=1+SmoothStep(0,55,(a-12)/1.22f)+SmoothStep(0,24,(a-16)/2)
 -SmoothStep(0,133,(a-20)/1.24f)+SmoothStep(0,91,(a-22)/1.8f)
 -SmoothStep(0,146,(a-27)/1.4f)+SmoothStep(0,117,(a-30)/1.25f);
 pitch=-6+SmoothStep(0,23,(a-13.5f)/2)-SmoothStep(0,29,(a-16)/2)
 +SmoothStep(0,12,(a-19)/1.4f);
 float near=SmoothStep(0,1,(a-12.1f)/3.87f);
 var close=P(4.93f*near,40.59f+6.3f*near);
 if(Clear(close)){
 speed=GroundRange(close,pos)/dt;
 float before=stride;stride+=speed*3.14f*dt;
 if(Floor(before/PI)!=Floor(stride/PI))Play(1,pos,.34f);
 pos=close;}
 }
 if(frame==360)StartStrange(4);
 if(frame==610)fallStage=beat;
 if(frame==732)StartStrange(6);
 if(frame==967)replyStage=beat;
 View(dt);Weather(dt);MountainTick(dt);
 foreach(var b in birds)if(GroundRange(pos,b.root.position)<110)Hunt(b,Vector3.Distance(pos,b.root.position),dt,frame%4==0);
 PressureTick(dt);Mix(dt);
 low=Min(iris,low);high=Max(iris,high);
 yield return new WaitForEndOfFrame();
 int count=AudioRenderer.GetSampleCountForCaptureFrame()*2;
 if(count>0){
 var samples=new NativeArray<float>(count,Allocator.Temp);
 AudioRenderer.Render(samples);
 var raw=new byte[count*4];var values=samples.ToArray();samples.Dispose();
 foreach(float s in values)peak=Max(peak,Abs(s));
 System.Buffer.BlockCopy(values,0,raw,0,raw.Length);stream.Write(raw);}
 buffer.ReadPixels(rect,0,0,false);
 File.WriteAllBytes(Path.Combine(path,frame.ToString("D4")+".jpg"),buffer.EncodeToJPG(96));
 if(frame%150==0)Debug.Log("FRAME "+frame+" "+pos+" stage "+beat+" exposure "+iris);
 }
 AudioRenderer.Stop();stream.Flush();
 Debug.Log((audio&&peak>.01f&&fallStage==3&&impacts>=10&&replyStage==4&&high-low>.035f&&readings>45?"PASS ":"FAIL ")+"field stereo "+peak+" fallStage "+fallStage+" reply "+replyStage+" impacts "+impacts+" EV "+low+" to "+high+" meter "+readings);
 Destroy(buffer);Time.captureFramerate=0;Application.Quit();
 }
}
