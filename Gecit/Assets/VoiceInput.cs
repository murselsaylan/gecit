using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 bool micEnabled,mimicEnabled,voiceMimicking,privacy;
 Vector3 voiceOrigin;
 AudioClip inputClip;
 AudioSource echoSource;
 float[] frame,fragment;
 int cursor,micLevel,captured,calibration,continuous;
 float floorDB,previousDB,gate,started;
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
 Bird caller;
 float mimicAt=-100;
 Bird FindCaller(){
 Bird nearest=null;float best=97;
 foreach(var bird in birds){
 float d=GroundRange(pos,bird.root.position);
 if(d<6||d>94)continue;
 float score=d-(bird.los?11:0)-(GroundRange(bird.root.position,bird.home)<5?7:0);
 if(score<best){nearest=bird;best=score;}}
 return nearest;}
 void ClearEcho(){
 if(secondReply){secondReply.Stop();secondReply.clip=null;Destroy(secondReply.gameObject);secondReply=null;}
 caller=null;mimicAt=-100;
 if(echoSource){echoSource.Stop();if(echoSource.clip)Destroy(echoSource.clip);Destroy(echoSource.gameObject);echoSource=null;}
 voiceMimicking=false;}
 void SilenceMic(){
 radioArmed=false;ClearEcho();FlushParts();captured=0;
 if(fragment!=null)System.Array.Clear(fragment,0,fragment.Length);
 if(inputClip){Microphone.End(null);Destroy(inputClip);inputClip=null;}
 if(frame!=null)System.Array.Clear(frame,0,frame.Length);
 frame=fragment=null;cursor=continuous=calibration=micLevel=voicePeak=0;floorDB=0;previousDB=-95;}
 void OnApplicationFocus(bool focus){if(!focus&&!survey){SilenceMic();if(cam){paused=true;Lock();}}}
 void OnApplicationPause(bool stop){if(stop)SilenceMic();}
 void OnDestroy(){ReleaseSensor();SilenceMic();}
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
 if(clock<gate||radioArmed&&receiver.isPlaying||slopeVoice.isPlaying){cursor=n;micLevel=voicePeak=0;return;}
 int size=frame.Length/inputClip.channels;
 while((n-cursor+inputClip.samples)%inputClip.samples>=size){
 if(!inputClip.GetData(frame,cursor)){Denied();return;}
 cursor=(cursor+size)%inputClip.samples;
 float db=Decibels(frame);
 if(calibration<100){floorDB+=db*.01f;if(++calibration==100){floorDB=Clamp(floorDB,-78,-26);inputStatus="Kalibrasyon tamamlandı";}continue;}
 continuous=db>floorDB+5?continuous+1:0;
 micLevel=Classify(db,floorDB,previousDB,continuous);previousDB=db;
 voicePeak=Max(voicePeak,micLevel);
 if(!mimicEnabled||clock<listenAfter||parts.Count>=4)continue;
 if(captured==0&&micLevel<2)continue;
 fragment??=new float[75*frame.Length];
 System.Array.Copy(frame,0,fragment,captured,frame.Length);captured+=frame.Length;
 if(captured==fragment.Length)EnqueuePart();
 }
 if(mimicEnabled&&Ready()&&day!=9)RadioAnswer(inputClip.frequency,inputClip.channels);
 }catch(System.Exception){Denied();}
 }
 void Replay(int rate,int channelsCount){
 var data=new float[rate*2];int length=fragment.Length/channelsCount;
 float low=0;int variant=imitation++%3;
 for(int i=0;i<length;i++){
 int j=i+(i>length/3?rate/(variant==1?4:7):0)+(i>length*2/3?rate/(variant==1?9:5):0);
 low+=.56f*(fragment[channelsCount*i]-low);
 data[j]=low*.83f+(i>rate/14?fragment[(i-rate/14)*channelsCount]*.22f:0);}
 float peak=.001f;foreach(var v in data)peak=Max(peak,Abs(v));
 float boost=Min(4,.68f/peak);for(int i=0;i<data.Length;i++)data[i]*=boost;
 var clip=AudioClip.Create("Yansıma",data.Length,1,rate,false);clip.SetData(data,0);
 System.Array.Clear(data,0,data.Length);System.Array.Clear(fragment,0,fragment.Length);
 voiceOrigin=pos+Quaternion.Euler(0,yaw+(variant==0?122:variant==1?-81:163),0)*V(0,2,variant==2?6:12);
 bool handset=radioArmed||tool==4&&up;answeredOverAir=handset;
 bool behind=!handset&&clock<rearWhisperUntil;
 caller=handset||behind?null:FindCaller();
 if(behind){voiceOrigin=pos+Quaternion.Euler(0,yaw+165,0)*V(0,1.55f,4);rearWhisperUntil=-50;}
 mimicAt=clock;
 if(caller!=null){
 voiceOrigin=caller.face.position;
 chorus=clock;hushUntil=clock+3.4f;}
 if(handset)voiceOrigin=hand.position;
 var go=Node("Yankı",transform,voiceOrigin).gameObject;
 echoSource=go.AddComponent<AudioSource>();echoSource.clip=clip;echoSource.spatialBlend=1;echoSource.minDistance=9;
 if(caller!=null){
 echoSource.rolloffMode=AudioRolloffMode.Linear;echoSource.maxDistance=154;echoSource.minDistance=23;
 var cutoff=go.AddComponent<AudioLowPassFilter>();cutoff.cutoffFrequency=caller.los?5200:2360;}
 echoSource.dopplerLevel=0;echoSource.pitch=variant==0?.91f:variant==1?.82f:1.045f;
 if(handset){
 echoSource.spatialBlend=.1f;
 go.AddComponent<AudioHighPassFilter>().cutoffFrequency=390;
 go.AddComponent<AudioLowPassFilter>().cutoffFrequency=2350;
 Voice(4,pos,.27f,.87f,0,true);}
 go.AddComponent<AudioEchoFilter>().delay=238;go.AddComponent<AudioReverbFilter>().reverbPreset=AudioReverbPreset.Mountains;
 if(!handset&&variant==1){
 secondReply=Node("Karşı yamaç",transform,pos-(voiceOrigin-pos).normalized*11+Vector3.up).gameObject.AddComponent<AudioSource>();
 secondReply.spatialBlend=1;secondReply.minDistance=8;secondReply.clip=clip;
 secondReply.pitch=.97f;secondReply.volume=.55f;
 secondReply.gameObject.AddComponent<AudioLowPassFilter>().cutoffFrequency=1830;
 secondReply.PlayDelayed(1.65f);}
 echoSource.Play();voiceMimicking=true;gate=clock+5;micLevel=voicePeak=0;}
 void VoicePanel(){
 GUI.Label(new Rect(0,57,530,85),"Ses düzeyi yalnızca cihazında ölçülür.\nKonuşma tanıma yapılmaz. Ses dosyaya kaydedilmez.\nDuraklatınca ve odağı kaybedince bellek temizlenir.",label);
 micEnabled=GUI.Toggle(new Rect(43,155,460,30),micEnabled," Mikrofonumu oyun içinde kullanmaya izin veriyorum");
 GUI.enabled=micEnabled;
 mimicEnabled=GUI.Toggle(new Rect(43,195,470,65),mimicEnabled," En çok dört adet 1,5 sn ses parçamı geçici olarak\n bellekte tutup 1–3 dakika sonra sesimi taklit edebilir.")&&micEnabled;
 GUI.enabled=true;
 GUI.Label(new Rect(0,260,530,32),inputStatus,label);}
}
