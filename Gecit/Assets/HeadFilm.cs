using UnityEngine;
using Unity.Collections;
using System.IO;
using System.Collections;
using static UnityEngine.Mathf;
public partial class Pass{
 IEnumerator HeadFilm(){
 staging=true;subs=false;notice=0;Time.captureFramerate=30;
 Application.runInBackground=true;AudioListener.pause=false;
 string path=Path.GetFullPath(Application.dataPath+"/../../Helmet");
 Directory.CreateDirectory(path);
 var buffer=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
 var rect=new Rect(0,0,Screen.width,Screen.height);
 pos=P(0,0);yaw=lag=0;pitch=15;day=1;collected=true;tool=1;up=false;
 const float dt=1f/30;
 clock=0;gust=.58f;quiet=1;nextIncident=nextFracture=pulseDue=100;
 using var stream=new BinaryWriter(File.Create(Path.Combine(path,"mix.raw")));
 bool audio=AudioRenderer.Start();
 Debug.Log("FIELD "+audio+" "+AudioSettings.outputSampleRate+" "+AudioSettings.speakerMode);
 float peak=0,low=1,high=-1;bool spoke=false;
 pos=P(0,7);yaw=lag=7;pitch=-5;
 for(int frame=0;frame<960;frame++){
 float a=clock=frame*dt;
 up=a>4&&a<14;zoom=6;
 yaw=7.3f+.8f*Sin(a*.55f)+SmoothStep(0,62,(a-15)/1.1f)-SmoothStep(0,102,(a-18)/1.3f)+SmoothStep(0,49,(a-21)/1.5f);
 pitch=-5+SmoothStep(0,24,(a-15)/1.8f)-SmoothStep(0,23,(a-19)/2);
 if(a>21&&a<26){
 float old=stride;Move(dt,true,false,false);
 if(Floor(old/PI)!=Floor(stride/PI))Voice(1,pos,.29f,1,0,true);
 }else{speed=0;vel=Vector3.zero;}
 if(frame==325||frame==807){
 var data=File.ReadAllBytes(Path.Combine(path,"../Ornek.raw"));
 fragment=new float[24000];System.Buffer.BlockCopy(data,0,fragment,0,96000);
 Replay(16000,1);spoke|=caller!=null;}
 if(voiceMimicking&&clock>=gate)ClearEcho();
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
 Debug.Log((audio&&peak>.01f&&spoke&&puffCursor>0?"PASS ":"FAIL ")+"helmet stereo "+peak+" speaker "+spoke+" puffs "+puffCursor+" EV "+low+" to "+high);
 Destroy(buffer);Time.captureFramerate=0;Application.Quit();
 }
}
