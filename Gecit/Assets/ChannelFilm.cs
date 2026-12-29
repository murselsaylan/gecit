using UnityEngine;
using Unity.Collections;
using System.IO;
using System.Collections;
using static UnityEngine.Mathf;
public partial class Pass{
 IEnumerator ChannelFilm(){
 staging=true;subs=false;notice=0;Time.captureFramerate=30;
 Application.runInBackground=true;AudioListener.pause=false;
 string path=Path.GetFullPath(Application.dataPath+"/../../Band");
 Directory.CreateDirectory(path);
 var buffer=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
 var rect=new Rect(0,0,Screen.width,Screen.height);
 pos=P(0,0);yaw=lag=0;pitch=15;day=1;collected=true;tool=1;up=false;
 const float dt=1f/30;
 clock=0;gust=.58f;quiet=1;nextIncident=nextFracture=pulseDue=100;
 using var stream=new BinaryWriter(File.Create(Path.Combine(path,"mix.raw")));
 bool audio=AudioRenderer.Start();
 Debug.Log("FIELD "+audio+" "+AudioSettings.outputSampleRate+" "+AudioSettings.speakerMode);
 float peak=0,low=1,high=-1;float nearest=100;
 pos=P(0,7);yaw=lag=7;pitch=-5;rxDay=day;
 for(int frame=0;frame<1080;frame++){
 float a=clock=frame*dt;
 if(frame==12)Dispatch(0);
 if(frame==397)Dispatch(1);
 if(frame==751)Dispatch(2);
 if(frame==77||frame==423||frame==437){PressChannel();Play(4,pos,.34f);}
 tool=frame<105||frame>=370&&frame<545?4:1;
 up=frame<300||tool==4;
 zoom=6.45f-SmoothStep(0,2.25f,(a-8.6f)/1.12f);
 yaw=7.25f+.35f*Sin(a)+SmoothStep(0,141,(a-10.5f)/1.32f)-SmoothStep(0,144,(a-13.4f)/1.41f);
 pitch=-5+SmoothStep(0,19,(a-10)/1.35f)-SmoothStep(0,14,(a-13)/1.4f)+SmoothStep(0,19,(a-26)/2);
 if(a>7&&a<10){
 var delta=birds[0].root.position+Vector3.up*2.39f-pos-Vector3.up*1.71f;
 float aim=SmoothStep(0,1,(a-7)/.9f);
 yaw=Lerp(yaw,Atan2(delta.x,delta.z)*Rad2Deg,aim);
 pitch=Lerp(pitch,-Asin(delta.normalized.y)*Rad2Deg,aim);}
 View(dt);Weather(dt);MountainTick(dt);ChannelTick();
 foreach(var b in birds)if(GroundRange(pos,b.root.position)<110){
 Hunt(b,Vector3.Distance(pos,b.root.position),dt,frame%4==0);
 nearest=Min(nearest,GroundRange(pos,b.root.position));}
 if(frame%30==0&&frame<360)Debug.Log("RUN "+frame+" "+birds[0].root.position+" "+birds[0].los+" "+runLength);
 Mix(dt);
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
 Debug.Log((audio&&peak>.01f&&words>=9&&turns==3?"PASS ":"FAIL ")+"radio exchanges "+turns+" lines "+words+" peak "+peak);
 Debug.Log((cryCount>=2&&peak<1?"PASS ":"FAIL ")+"directional cries "+cryCount+" peak "+peak);
 Debug.Log((runLength>8&&nearest>13?"PASS ":"FAIL ")+"grounded sprint travel "+runLength+" nearest "+nearest);
 Destroy(buffer);Time.captureFramerate=0;Application.Quit();
 }
}
