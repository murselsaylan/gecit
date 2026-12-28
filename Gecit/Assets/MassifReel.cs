using UnityEngine;
using Unity.Collections;
using System.IO;
using System.Collections;
using static UnityEngine.Mathf;
public partial class Pass{
 IEnumerator MassifReel(){
 staging=true;subs=false;notice=0;Time.captureFramerate=24;
 Application.runInBackground=true;AudioListener.pause=false;
 string path=Path.GetFullPath(Application.dataPath+"/../../Kayit");
 Directory.CreateDirectory(path);
 var buffer=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
 var rect=new Rect(0,0,Screen.width,Screen.height);
 var b=birds[0];pos=P(0,0);yaw=lag=0;pitch=-4;
 var edge=ledges[b].edge;
 day=1;collected=true;tool=1;up=true;zoom=8;
 const float dt=1f/24;
 clock=0;gust=.58f;
 using var stream=new BinaryWriter(File.Create(Path.Combine(path,"mix.raw")));
 bool audio=AudioRenderer.Start();
 Debug.Log("RENDER "+audio+" "+AudioSettings.outputSampleRate+" "+AudioSettings.speakerMode);
 float peak=0,contortion=0;bool locked=false;float minD=100;
 for(int frame=0;frame<1104;frame++){
 float t=clock=frame*dt;gust=.56f+.34f*Sin(clock*.89f);
 if(frame==240){up=false;pitch=15;yaw=lag=0;}
 if(frame>=240&&frame<520){
 float a=t-10;
 pitch=15+SmoothStep(0,23,a/2)-SmoothStep(0,44,(a-3)/3);
 yaw=SmoothStep(0,19,a/2)-SmoothStep(0,34,(a-3)/4);
 if(frame>331){
 yaw=0;float old=stride;
 Move(dt,true,true,frame>378);
 if(Floor(old/PI)!=Floor(stride/PI))Voice(1,pos,running?.41f:.27f,1,0,true);
 yaw=8*Sin(a*1.32f);}
 }
 if(frame==520){
 speed=0;running=false;vel=Vector3.zero;pitch=-5;pos=P(0,edge.z-38);yaw=lag=10;
 day=2;tool=1;up=false;
 var watch=Brain(b);watch.departed=false;watch.again=0;anotherLure=0;
 b.root.position=V(5.43f,SnowHeight(5.43f,edge.z),edge.z);
 watch.Set(Intent.Stalk,pos);watch.last=pos;watch.age=3;watch.anger=0;
 b.state=1;b.goal=pos;b.sit=0;
 for(int i=0;i<34;i++)Locomotion(b,dt,33);}
 if(frame>=520&&frame<816){
 ducked=frame>525&&frame<573;
 if(frame==583){ptt=1.1f;Voice(4,pos,.4f,1,0,true);}
 ptt=Max(0,ptt-dt);}
 if(frame==816){ptt=0;pos=P(0,34);tool=4;up=true;yaw=lag=0;pitch=9;}
 if(frame==840){
 var sample=Path.Combine(path,"../Ornek.raw");
 var data=File.Exists(sample)?File.ReadAllBytes(sample):new byte[0];
 fragment=new float[24000];
 if(data.Length==96000)System.Buffer.BlockCopy(data,0,fragment,0,96000);
 else sounds[3].GetData(fragment,0);
 Replay(16000,1);}
 if(frame==928){
 ducked=false;
 ClearEcho();up=false;day=6;pos=P(0,edge.z-24);
 b.root.position=P(4.95f,edge.z);b.sit=0;b.goal=pos;
 b.root.position=V(4.95f,SnowHeight(4.95f,edge.z),edge.z);
 tool=1;for(int i=0;i<38;i++)Locomotion(b,dt,24);
 var hunter=Brain(b);hunter.seen=clock;hunter.departed=false;hunter.last=pos;hunter.level=4;hunter.anger=6;closeHunter=b;
 hunter.Set(Intent.Intimidate,pos);}
 View(dt);Weather(dt);
 if(frame<240){
 cam.transform.LookAt(edge+V(-.3f,2.36f,0));
 cam.fieldOfView=9.1f;
 if(frame==214){up=false;Play(3,pos+V(-15,3,6),.6f);}
 if(frame>214)cam.fieldOfView=SmoothStep(9.1f,34,(t-8.91f)/1.1f);
 }else if(frame>=520&&frame<816){
 cam.transform.LookAt(b.root.position+V(0,2.66f,0));
 cam.fieldOfView=8.5f+SmoothStep(0,28,(t-29)/4);
 }else if(frame>=928){
 cam.transform.LookAt(Vector3.Lerp(b.root.position+V(0,2.38f,0),b.face.position,SmoothStep(0,1,(t-40)/1.4f)));
 cam.fieldOfView=35+SmoothStep(0,34,(t-40)/1.4f);}
 MountainTick(dt);nextIncident=clock+50;Uncanny(dt);
 if(frame<240||frame>=520&&frame<816||frame>=928){
 var d=Vector3.Distance(b.root.position,pos);
 Hunt(b,d,dt,frame%3==0);
 locked|=tracks[b].locked>.99f;
 minD=Min(minD,d);}
 if(Brain(b).rite>=0)contortion=Max(contortion,clock-Brain(b).rite);
 wind.volume=.29f*(1-.85f*mountainMute);lungs.volume=.18f;Blow(dt);
 WindTick(dt);ridgeWind.volume*=1-.89f*mountainMute;
 yield return new WaitForEndOfFrame();
 int count=AudioRenderer.GetSampleCountForCaptureFrame()*2;
 if(count>0){
 var samples=new NativeArray<float>(count,Allocator.Temp);
 AudioRenderer.Render(samples);
 var raw=new byte[count*4];var values=samples.ToArray();samples.Dispose();
 foreach(float s in values)peak=Max(peak,Abs(s));
 System.Buffer.BlockCopy(values,0,raw,0,raw.Length);stream.Write(raw);}
 buffer.ReadPixels(rect,0,0,false);
 File.WriteAllBytes(Path.Combine(path,frame.ToString("D4")+".jpg"),buffer.EncodeToJPG(95));
 if(frame%120==0)Debug.Log("FRAME "+frame+" "+b.face.position+" "+Brain(b).mode+" "+peak);
 }
 AudioRenderer.Stop();stream.Flush();
 Debug.Log((audio&&peak>.01f&&locked&&contortion>2&&minD<4&&minD>=2.7f?"PASS ":"FAIL ")+"Massif peak "+peak+" lock "+locked+" ritual "+contortion+" nearest "+minD);
 Destroy(buffer);Time.captureFramerate=0;Application.Quit();
 }
}
