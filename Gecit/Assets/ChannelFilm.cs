using UnityEngine;
using Unity.Collections;
using System.IO;
using System.Collections;
using static UnityEngine.Mathf;
public partial class Pass{
 IEnumerator ChannelFilm(){
 staging=true;subs=false;notice=0;Time.captureFramerate=30;
 Application.runInBackground=true;AudioListener.pause=false;
 string path=Path.GetFullPath(Application.dataPath+"/../../Quiet");
 Directory.CreateDirectory(path);
 var buffer=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
 var rect=new Rect(0,0,Screen.width,Screen.height);
 pos=P(0,0);yaw=lag=0;pitch=15;day=1;collected=true;tool=1;up=false;
 const float dt=1f/30;
 clock=0;gust=.58f;quiet=1;nextIncident=nextFracture=pulseDue=100;
 using var stream=new BinaryWriter(File.Create(Path.Combine(path,"mix.raw")));
 bool audio=AudioRenderer.Start();
 Debug.Log("FIELD "+audio+" "+AudioSettings.outputSampleRate+" "+AudioSettings.speakerMode);
 float rawJump=0,mixedJump=0;
 float peak=0,low=1,high=-1;float nearest=100;
 pos=P(0,7);yaw=lag=7;pitch=-5;rxDay=hintDay=day;
 Bird filmed=null;Vector3 perch=Vector3.zero;float fled=0,deflection=0;bool mirrored=false;
 bool watch=false,filtered=false,shifted=false,looked=false;
 float maxAir=0,maxFront=0,maxGap=0;
 for(int frame=0;frame<1440;frame++){
 float a=clock=frame*dt;
 tool=a<9?1:a>34?4:3;up=a>3.1f&&a<7.6f||a>35&&a<41;
 zoom=8;
 if(!watch&&frame>=72&&frame<=149&&Observer()!=null){BeginHint(Hint.Shelter);watch=sentinel!=null;filmed=sentinel;perch=filmed.root.position;}
 if(frame==360)BeginHint(Hint.Breath);
 if(frame==470){BeginHint(Hint.Double);TwinTrail();LeaveSigns();}
 if(frame==610){BeginHint(Hint.Murmur);FutureSteps();}
 if(frame==658)BeginHint(Hint.Forecast);
 if(frame==828)BeginHint(Hint.Recorder);
 if(frame==1030){ClearHint();
 fragment=new float[24000];
 var sample=File.ReadAllBytes(Path.Combine(path,"../Ornek.raw"));
 System.Buffer.BlockCopy(sample,0,fragment,0,96000);
 parts.Enqueue(new EchoPart{samples=fragment,due=clock,expires=clock+90});fragment=null;
 RadioAnswer(16000,1);}
 if(radioArmed&&Ready())RadioAnswer(16000,1);
 if(voiceMimicking&&clock>=gate)ClearEcho();
 if(frame==1200)BeginHint(Hint.Crosswind);
 if(a>9&&a<15.5f||a>28&&a<32||a>41){
 yaw=0;float old=stride;Move(dt,true,true,false);
 if(Floor(old/PI)!=Floor(stride/PI)){Stamp();Voice(1,pos,.29f,1,0,true);}
 }else{speed=0;vel=Vector3.zero;}
 yaw=7+SmoothStep(0,168,(a-7.7f)/1.14f)-SmoothStep(0,168,(a-10.3f)/1.45f)+.77f*Sin(a)+SmoothStep(0,174,(a-16)/1.83f)-SmoothStep(0,185,(a-21)/1.57f)+SmoothStep(0,39,(a-29)/2)-SmoothStep(0,52,(a-33)/1.5f);
 pitch=-5+SmoothStep(0,12,(a-9)/2)+SmoothStep(0,23,(a-16)/2)-SmoothStep(0,21,(a-21)/2)-SmoothStep(0,12,(a-28)/2)+SmoothStep(0,19,(a-35)/2);
 if(a>2.95f&&a<7.65f&&filmed!=null){
 var dir=filmed.face.position-cam.transform.position;
 float blend=SmoothStep(0,1,(a-2.95f)/.64f)*(1-SmoothStep(0,1,(a-7)/.65f));
 yaw=LerpAngle(yaw,Atan2(dir.x,dir.z)*Rad2Deg,blend);
 pitch=LerpAngle(pitch,-Asin(Clamp(dir.normalized.y,-1,1))*Rad2Deg,blend);}
 View(dt);Weather(dt);SuspicionTick(dt);MountainTick(dt);
 foreach(var b in birds)if(GroundRange(pos,b.root.position)<110){
 Hunt(b,Vector3.Distance(pos,b.root.position),dt,frame%4==0);
 nearest=Min(nearest,GroundRange(pos,b.root.position));}
 if(frame<360&&filmed!=null)fled=Max(fled,GroundRange(perch,filmed.root.position));
 deflection=Max(deflection,Abs(needleBias));mirrored|=hiker.gameObject.activeSelf;
 if(sentinel!=null&&sentinel.goal==hintSpot)looked=true;
 float prevRaw=localWind,prevMix=audibleWind;
 Mix(dt);rawJump=Max(rawJump,Abs(localWind-prevRaw));mixedJump=Max(mixedJump,Abs(audibleWind-prevMix));
 if(Abs(frame-465)<=16||Abs(frame-960)<=16)
 Debug.Log($"BRAKE {frame} {rawLean:F6} {appliedLean:F6} {shoulder:F5} {speed:F3}");
 if(frame>=270&&frame<=450){
 var angles=(Quaternion.Inverse(Quaternion.Euler(pitch,lag,0))*cam.transform.rotation).eulerAngles;
 Debug.Log($"HEIGHT {frame} {rawHeadY:F5} {cam.transform.position.y:F5} {pos.y:F5}");
 Debug.Log($"MOUNT {frame} {mountAngles.x:F4} {mountAngles.y:F4} {DeltaAngle(0,angles.x):F4} {DeltaAngle(0,angles.z):F4}");
 }
 if(frame>=240&&frame<=360&&frame%15==0)Debug.Log($"PAN {frame} {-Vector3.Dot(cam.transform.right,AirDirection):F3} {ridgeWind.panStereo:F3} {wind.panStereo:F3}");
 if(((frame>=240&&frame<=360)||(frame>=1140&&frame<1290))&&frame%15==0)Debug.Log($"WIND {frame} {wind.volume:F4} {ridgeWind.volume:F4} {buffeting.volume:F4} {windFilter.cutoffFrequency:F0}");
 maxFront=Max(maxFront,whiteFront);maxGap=Max(maxGap,blueGap);maxAir=Max(maxAir,otherAir.volume);filtered|=windCeiling<2000&&windFilter.cutoffFrequency<2000;shifted|=Abs(stormPhase)>.3f;
 low=Min(iris,low);high=Max(iris,high);
 yield return new WaitForEndOfFrame();
 int count=AudioRenderer.GetSampleCountForCaptureFrame()*2;
 if(count>0){
 var samples=new NativeArray<float>(count,Allocator.Temp);
 AudioRenderer.Render(samples);
 var raw=new byte[count*4];var values=samples.ToArray();samples.Dispose();
 foreach(float s in values)peak=Max(peak,Abs(s));
 System.Buffer.BlockCopy(values,0,raw,0,raw.Length);stream.Write(raw);}
 ReadFrame(buffer,rect);
 File.WriteAllBytes(Path.Combine(path,frame.ToString("D4")+".jpg"),buffer.EncodeToJPG(96));
 if(filmed!=null&&frame<240&&frame%30==0)Debug.Log("LOOK "+frame+" "+filmed.root.position+" "+cam.WorldToViewportPoint(filmed.face.position)+" "+filmed.los);
 if(frame>=1175&&frame<=1225)Debug.Log($"LIGHT {frame} {cameraColour.postExposure.value:F4} {stormDensity:F4} {whiteFront:F4} {cam.transform.forward.y:F4}");
 if(frame%150==0)Debug.Log("FRAME "+frame+" "+pos+" stage "+beat+" exposure "+iris);
 }
 AudioRenderer.Stop();stream.Flush();
 Debug.Log($"Wind max step raw {rawJump:F5} audible {mixedJump:F5}");
 void CheckHint(bool ok,string name)=>Debug.Log((ok?"PASS ":"FAIL ")+name);
 CheckHint(maxFront>.8f&&maxGap>.95f,"whiteout and clearing "+maxFront+" "+maxGap);
 foreach(string tex in new[]{"Firn_Base","Firn_Normal","Firn_Occlusion","Firn_Rough","Slate_Base","Slate_Normal","Slate_Occlusion","Slate_Rough","Ice_Base","Ice_Normal","Ice_Rough"}){
 var map=snow.GetTexture("_"+tex);CheckHint(map&&map.width==4096&&map.height==4096,"4K "+tex);}
 CheckHint(audio&&peak>.01f&&peak<1&&cryCount==0,"quiet stereo peak "+peak+" no shrieks");
 CheckHint(fled>4,"observer moves away m "+fled);
 CheckHint(mirrored,"distant hiker active");
 CheckHint(deflection>1,"compass drift degrees "+deflection);
 CheckHint(warningCount==1,"behind warning "+warningCount);
 CheckHint(forecastMarks>=6,"forward tracks "+forecastMarks);
 CheckHint(watch&&looked,"watcher turns toward empty terrain");
 CheckHint(maxAir>.1f&&filtered,"second breathing and wind filtering");
 CheckHint(stampsMade>=6,"parallel converging trail "+stampsMade);
 CheckHint(forecastCount>=4,"predictive footfalls "+forecastCount);
 CheckHint(heardGear>=5,"receiver foley "+heardGear);
 CheckHint(answeredOverAir&&!voiceMimicking&&parts.Count==0,"synthetic local answer through radio and purge");
 CheckHint(shifted,"crosswind patch and delayed shadow");
 Destroy(buffer);Time.captureFramerate=0;Application.Quit();
 }
}
