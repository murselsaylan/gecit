using UnityEngine;
using Unity.Collections;
using System.IO;
using System.Collections;
using static UnityEngine.Mathf;
public partial class Pass{
 IEnumerator FieldFilm(){
 staging=true;subs=false;notice=0;Time.captureFramerate=30;
 Application.runInBackground=true;AudioListener.pause=false;
 string path=Path.GetFullPath(Application.dataPath+"/../../Field");
 Directory.CreateDirectory(path);
 var buffer=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
 var rect=new Rect(0,0,Screen.width,Screen.height);
 pos=P(0,0);yaw=lag=0;pitch=15;day=1;collected=true;tool=1;up=false;
 const float dt=1f/30;
 clock=0;gust=.58f;quiet=1;nextIncident=nextFracture=pulseDue=100;
 using var stream=new BinaryWriter(File.Create(Path.Combine(path,"mix.raw")));
 bool audio=AudioRenderer.Start();
 Debug.Log("FIELD "+audio+" "+AudioSettings.outputSampleRate+" "+AudioSettings.speakerMode);
 float peak=0,low=1,high=-1;int cut=-1,haze=-1;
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
 yaw=1+SmoothStep(0,28,(a-12)/1.56f)-SmoothStep(0,27,(a-14.2f)/1.12f)
 -SmoothStep(0,96,(a-20)/1.25f)+SmoothStep(0,111,(a-22)/1.64f)
 +SmoothStep(0,102,(a-27.7f)/1.11f)-SmoothStep(0,118,(a-30.4f)/1.3f);
 pitch=-6+SmoothStep(0,35,(a-14)/4)-SmoothStep(0,36,(a-19)/1.35f)
 +SmoothStep(0,14,(a-30)/1.9f);
 }
 if(frame==360)StartStrange(4);
 if(frame==610)cut=beat;
 if(frame==732)StartStrange(5);
 if(frame==967)haze=beat;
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
 Debug.Log((audio&&peak>.01f&&cut==18&&haze==4&&high-low>.035f&&readings>45?"PASS ":"FAIL ")+"field stereo "+peak+" cut "+cut+" veil "+haze+" EV "+low+" to "+high+" meter "+readings);
 Destroy(buffer);Time.captureFramerate=0;Application.Quit();
 }
}
