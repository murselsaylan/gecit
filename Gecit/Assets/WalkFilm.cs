using UnityEngine;
using Unity.Collections;
using System.IO;
using System.Collections;
using static UnityEngine.Mathf;
public partial class Pass{
 IEnumerator WalkFilm(){
 staging=true;subs=false;notice=0;Time.captureFramerate=30;
 Application.runInBackground=true;AudioListener.pause=false;
 string path=Path.GetFullPath(Application.dataPath+"/../../Gorge150");
 Directory.CreateDirectory(path);
 var buffer=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
 var rect=new Rect(0,0,Screen.width,Screen.height);
 pos=P(0,0);yaw=lag=0;pitch=15;day=1;collected=true;tool=1;up=false;
 const float dt=1f/30;
 clock=0;gust=.58f;quiet=1;nextIncident=nextFracture=pulseDue=100;
 using var stream=new BinaryWriter(File.Create(Path.Combine(path,"mix.raw")));
 bool audio=AudioRenderer.Start();
 Debug.Log("FIELD "+audio+" "+AudioSettings.outputSampleRate+" "+AudioSettings.speakerMode);
 float peak=0,low=1,high=-1;float travel=0;
 foreach(var b in birds)b.root.gameObject.SetActive(false);
 pos=P(0,12);yaw=lag=-8;pitch=23;
 for(int frame=0;frame<1800;frame++){
 clock=frame*dt;float a=Min(clock,29.99f);
 float look=-8+9*Sin(a*.84f)-SmoothStep(0,46,(a-4.1f)/1.35f)+SmoothStep(0,56,(a-6.4f)/1.22f)
 +SmoothStep(0,44,(a-11.3f)/1.31f)-SmoothStep(0,53,(a-14.1f)/.87f)
 -SmoothStep(0,72,(a-20.3f)/1.14f)+SmoothStep(0,81,(a-22.9f)/1.2f);
 pitch=19-21*SmoothStep(0,1,a/2.9f)+4*Sin(a*1.65f)+SmoothStep(0,17,(a-7)/1.15f)-SmoothStep(0,24,(a-9.7f)/1.9f)
 +SmoothStep(0,28,(a-15)/1.05f)-SmoothStep(0,24,(a-17.7f)/1.6f)+SmoothStep(0,11,(a-24)/1.7f)-SmoothStep(0,16,(a-27)/1.75f);
 if(clock>=30){
 float t=clock-30;
 look+=16*Sin(t*.91f)+SmoothStep(0,53,(t-3)/1.36f)-SmoothStep(0,55,(t-5.5f)/1.6f)
 -SmoothStep(0,71,(t-12)/1.3f)+SmoothStep(0,72,(t-15)/1.61f)+SmoothStep(0,38,(t-22)/1.3f)-SmoothStep(0,44,(t-24)/1.9f);
 pitch+=9*Sin(t*.82f)+SmoothStep(0,19,(t-10)/2)-SmoothStep(0,21,(t-15)/2);}
 yaw=0;
 float old=stride;
 if(travel<150)Move(dt,true,true,false);else{speed=0;vel=Vector3.zero;}travel+=speed*dt;
 if(Floor(old/PI)!=Floor(stride/PI)){Stamp();Voice(1,pos,.32f,.96f+.06f*Sin(foot*38),0,true);}
 yaw=look;
 View(dt);Weather(dt);MountainTick(dt);Mix(dt);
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
 Debug.Log((audio&&peak>.01f&&travel>=150&&foot>48&&readings>20&&puffCursor>0?"PASS ":"FAIL ")+"walk stereo "+peak+" distance "+travel+" steps "+foot+" puffs "+puffCursor+" EV "+low+" to "+high);
 Destroy(buffer);Time.captureFramerate=0;Application.Quit();
 }
}
