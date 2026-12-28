using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 bool micEnabled,mimicEnabled,voiceMimicking,privacy;
 Vector3 voiceOrigin;
 AudioClip inputClip;
 AudioSource echoSource;
 float[] frame,fragment;
 int cursor,micLevel,captured,calibration,continuous;
 float floorDB,previousDB,playAt,gate,started;
 string inputStatus="";
 static float Decibels(float[] data){
 double sum=0;foreach(float sample in data)sum+=sample*sample;
 return 10*Log10(Max(1e-10f,(float)(sum/data.Length)));}
 static int Classify(float db,float floor,float prev,int duration){
 float above=db-floor;
 if(above<5||db< -72)return 0;
 if(db> -9||above>28&&db> -17&&db-prev>15)return 5;
 if(db> -21&&above>18)return 4;
 if(db> -36&&above>12&&duration>=2)return 3;
 return above>9&&duration>=2?2:1;}
 void ClearEcho(){
 if(echoSource){echoSource.Stop();if(echoSource.clip)Destroy(echoSource.clip);Destroy(echoSource.gameObject);echoSource=null;}
 if(fragment!=null)System.Array.Clear(fragment,0,fragment.Length);
 captured=0;playAt=0;voiceMimicking=false;}
 void SilenceMic(){
 ClearEcho();
 if(inputClip){Microphone.End(null);Destroy(inputClip);inputClip=null;}
 if(frame!=null)System.Array.Clear(frame,0,frame.Length);
 frame=fragment=null;cursor=continuous=calibration=micLevel=voicePeak=0;floorDB=0;previousDB=-95;}
 void OnApplicationFocus(bool focus){if(!focus&&!survey){SilenceMic();if(cam){paused=true;Lock();}}}
 void OnApplicationPause(bool stop){if(stop)SilenceMic();}
 void OnDestroy(){SilenceMic();}
 void OnApplicationQuit(){SilenceMic();}
 void Denied(){SilenceMic();micEnabled=mimicEnabled=false;inputStatus="Giriş kullanılamıyor. Oyun mikrofon olmadan devam ediyor.";}
 void VoiceTick(){
 if(!micEnabled||survey||!Application.isFocused)return;
 try{
 if(!inputClip){
 if(Microphone.devices.Length==0){Denied();return;}
 inputClip=Microphone.Start(null,true,2,16000);started=clock;
 if(!inputClip){Denied();return;}
 frame=new float[inputClip.frequency/50*inputClip.channels];inputStatus="Kalibrasyon • 2 saniye sessiz kal";Say(inputStatus);return;}
 int n=Microphone.GetPosition(null);
 if(clock-started>3&&(!Microphone.IsRecording(null)||calibration==0)){Denied();return;}
 if(n<0)return;
 if(voiceMimicking&&clock>=gate){ClearEcho();cursor=n;return;}
 if(clock<gate){cursor=n;micLevel=0;return;}
 int size=frame.Length/inputClip.channels;
 while((n-cursor+inputClip.samples)%inputClip.samples>=size){
 if(!inputClip.GetData(frame,cursor)){Denied();return;}
 cursor=(cursor+size)%inputClip.samples;
 float db=Decibels(frame);
 if(calibration<100){floorDB+=db*.01f;if(++calibration==100){floorDB=Clamp(floorDB,-78,-26);inputStatus="Kalibrasyon tamamlandı";}continue;}
 continuous=db>floorDB+5?continuous+1:0;
 micLevel=Classify(db,floorDB,previousDB,continuous);previousDB=db;
 voicePeak=Max(voicePeak,micLevel);
 if(!mimicEnabled||playAt>0)continue;
 if(captured==0&&micLevel<2)continue;
 fragment??=new float[75*frame.Length];
 System.Array.Copy(frame,0,fragment,captured,frame.Length);captured+=frame.Length;
 if(captured==fragment.Length)playAt=clock+incidents.Next(60,157);
 }
 if(mimicEnabled&&playAt>0&&clock>=playAt&&(quiet>.45f||clock>playAt+20))Replay(inputClip.frequency,inputClip.channels);
 }catch(System.Exception){Denied();}
 }
 void Replay(int rate,int channelsCount){
 var data=new float[rate*2];int length=fragment.Length/channelsCount;
 float low=0;
 for(int i=0;i<length;i++){
 int j=i+(i>length/3?rate/7:0)+(i>length*2/3?rate/5:0);
 low+=.56f*(fragment[channelsCount*i]-low);
 data[j]=low*.83f+(i>rate/14?fragment[(i-rate/14)*channelsCount]*.22f:0);}
 var clip=AudioClip.Create("Yansıma",data.Length,1,rate,false);clip.SetData(data,0);
 System.Array.Clear(data,0,data.Length);System.Array.Clear(fragment,0,fragment.Length);
 voiceOrigin=pos+Quaternion.Euler(0,yaw+115,0)*V(0,3,14);
 var go=Node("Yankı",transform,voiceOrigin).gameObject;
 echoSource=go.AddComponent<AudioSource>();echoSource.clip=clip;echoSource.spatialBlend=1;echoSource.minDistance=9;
 echoSource.pitch=.84f+.075f*Sin(clock);
 go.AddComponent<AudioEchoFilter>().delay=238;go.AddComponent<AudioReverbFilter>().reverbPreset=AudioReverbPreset.Mountains;
 echoSource.Play();voiceMimicking=true;gate=clock+5;playAt=0;micLevel=voicePeak=0;}
 void VoicePanel(){
 GUI.Label(new Rect(0,57,530,85),"Ses düzeyi yalnızca cihazında ölçülür.\nKonuşma tanıma yapılmaz. Ses dosyaya kaydedilmez.\nDuraklatınca ve odağı kaybedince bellek temizlenir.",label);
 micEnabled=GUI.Toggle(new Rect(43,155,460,30),micEnabled," Mikrofonumu oyun içinde kullanmaya izin veriyorum");
 GUI.enabled=micEnabled;
 mimicEnabled=GUI.Toggle(new Rect(43,195,470,65),mimicEnabled," Yaratıklar 1,5 saniyelik ses parçalarımı geçici olarak\n bellekte tutup 1–3 dakika sonra sesimi taklit edebilir.")&&micEnabled;
 GUI.enabled=true;
 GUI.Label(new Rect(0,260,530,32),inputStatus,label);}
}
