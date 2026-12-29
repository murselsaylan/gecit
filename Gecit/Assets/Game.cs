using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using System.Collections;
using System;
public partial class Pass{
 static bool surveyReset;Camera cam;Bird[] birds;Bird phantom;Vector3 pos,safe,vel,anchor;
 bool zoomed=>tool==1&&up;
 bool up,ducked,running,paused,done,free,arch,hurt,rope,subs=true,dev,first,survey,blur=true;
 int tool=1,end,foot;float yaw,pitch=-7,lag,zoom=9,stamina=1,stress,clock,stride,speed,fade,notice,fall,ptt,radio=-90,nextSignal=12,delusion,quiet=1,breath,slant;
 string message="",soundEvent="";Transform torso,hand,line;Transform[] marks=new Transform[64],items=new Transform[7];
 static bool Key(KeyCode k)=>Input.GetKey(k);
 static bool Hit(KeyCode k)=>Input.GetKeyDown(k);
 void Start(){
 cfg=JsonUtility.FromJson<Settings>(Resources.Load<TextAsset>("Ayar").text);
 UnityEngine.Random.InitState(8598);Application.targetFrameRate=75;QualitySettings.vSyncCount=0;
 cam=Node("Alın kamerası",transform,Vector3.zero).gameObject.AddComponent<Camera>();cam.nearClipPlane=.032f;cam.farClipPlane=8200;cam.gameObject.AddComponent<AudioListener>();
 World();pos=safe=P(0,0);birds=new[]{Ambush(0,0,1.08f),Ambush(1,1,1.18f),Ambush(2,2,.94f),Ambush(3,2,1.1f)};
 phantom=Make(0,0,0,.9f);phantom.root.gameObject.SetActive(false);
 foreach(var b in birds){b.root.eulerAngles=V(0,180,0);Pose(b,.01f,100);}
 for(int i=0;i<marks.Length;i++)marks[i]=NewTread();
 line=Oval(transform,red,Vector3.zero,.014f,.5f,.014f);
 Gear();
 foreach(var part in hand.GetComponentsInChildren<Renderer>(true))part.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 SetupExhale();Optics();SoundSetup();SetupChannel();SuspicionSetup();SetupBlind();survey=Array.IndexOf(Environment.GetCommandLineArgs(),"-survey")>=0;
 StartDay();Lock();SetupSurveySurface();
 if(survey&&Array.IndexOf(Environment.GetCommandLineArgs(),"-receiver")>=0){StartCoroutine(ChannelFilm());return;}
 if(survey&&Array.IndexOf(Environment.GetCommandLineArgs(),"-walk")>=0){StartCoroutine(WalkFilm());return;}
 if(survey&&Array.IndexOf(Environment.GetCommandLineArgs(),"-helmet")>=0){StartCoroutine(HeadFilm());return;}
 if(survey&&Array.IndexOf(Environment.GetCommandLineArgs(),"-field")>=0){StartCoroutine(FieldFilm());return;}
 if(survey&&Array.IndexOf(Environment.GetCommandLineArgs(),"-massif")>=0){StartCoroutine(MassifReel());return;}
 if(survey&&surveyReset){Debug.Log(!arch&&clock==0&&stress==0&&end==0&&shared.Age(clock)>155&&birds[0].warnings==0?"PASS restart":"FAIL restart");Application.Quit();return;}if(survey)Application.runInBackground=true;if(survey&&Array.IndexOf(Environment.GetCommandLineArgs(),"-showcase")>=0){StartCoroutine(Showcase());return;}if(survey)StartCoroutine(Array.IndexOf(Environment.GetCommandLineArgs(),"-take")>=0?Take():Survey());
 }
 IEnumerator Survey(){
 subs=false;notice=0;yield return Trial();for(int i=0;i<6;i++){
 if(i==1){up=true;zoom=11;birds[0].goal=pos;var edge=ledges[birds[0]].edge;birds[0].root.position=edge;var angle=Quaternion.LookRotation(edge+Vector3.up*2.35f-cam.transform.position).eulerAngles;yaw=angle.y;pitch=Mathf.DeltaAngle(0,angle.x);birds[0].seen=5;}
 if(i==2){up=false;birds[0].root.position=P(.1f,2.65f);birds[0].goal=pos;birds[0].state=5;birds[0].timer=50;pitch=-29;yaw=0;}
 if(i==3){tool=3;up=true;birds[0].root.position=birds[0].home;pitch=5;}
 if(i==4){pos=P(0,733);tool=2;up=true;pitch=-11;birds[0].root.position=birds[0].home;}
 if(i==5){var c=ledges[birds[0]];pos=P(0,c.edge.z-10);tool=4;up=false;pitch=-10;yaw=19;birds[0].state=1;birds[0].root.position=c.edge;birds[0].goal=pos;birds[0].last=-99;birds[0].seen=4;}
 yield return new WaitForSeconds(i==5?2.7f:1.7f);yield return new WaitForEndOfFrame();
 SurveyStill(Application.dataPath+"/../../View"+i+".png");yield return new WaitForSeconds(.42f);}
 pos=P(0,0);yaw=0;pitch=-9;yield return new WaitForSeconds(.5f);yield return RushCheck();RuntimeChecks();surveyReset=true;Restart();}
 void Lock(){AudioListener.pause=paused||done;if(paused||done)SilenceMic();Cursor.lockState=paused||done?CursorLockMode.None:CursorLockMode.Locked;Cursor.visible=paused||done;Time.timeScale=paused||done?0:1;}
 void Say(string s,float t=3){message=s;notice=t;}
 void Restart(){SilenceMic();AudioListener.pause=false;Time.timeScale=1;SceneManager.LoadScene(0);}
 static bool Route(ref bool passed,Vector3 p){if(Abs(p.z-820)<3&&Abs(p.x)<7)passed=true;return passed&&p.z>=1080;}
 static bool Allowed(Vector3 p)=>!(Gorge(p.z)>.12f&&(p.x<Lip(p.z)+.68f||p.x>Wall(p.z)+.75f))&&p.z>=-24&&p.z<=1150&&Dist(p.x,p.z)<(Abs(p.z-820)<9?6.7f:13.8f);
 bool Clear(Vector3 p){if(!Allowed(p))return false;foreach(var q in blocks)if((q.x-p.x)*(q.x-p.x)+(q.z-p.z)*(q.z-p.z)<q.y*q.y)return false;return true;}
 void Update(){
 if(loading||staging)return;
 if(Hit(KeyCode.Escape)&&!done){paused=!paused;Lock();}
 if(paused||done)return;
 float dt=Min(Time.deltaTime,.075f);clock+=dt;notice-=dt;ptt-=dt;
 if(flying){
 yaw=Clamp(yaw+Input.GetAxisRaw("Mouse X")*2,-69,203);pitch=Clamp(pitch-Input.GetAxisRaw("Mouse Y")*2,-76,76);
 skip=Key(KeyCode.Space)?skip+dt:0;if(skip>1)FinishCrash();else Fly(flight+dt,dt);return;}
 wake=Max(0,wake-dt);jump=Max(0,jump-dt);
 if(fade>0){if(HintActive||magnetic!=null||hiker.gameObject.activeSelf)ClearBlind();ClearHint();runner=null;exchange=-1;receiver.Stop();farReply.Stop();if(beat>=0)EndStrange();if(inputClip||voiceMimicking)SilenceMic();fade-=dt;if(fade<=0)Recover();return;}
 if(!survey){
 VoiceTick();
 if(!collected){
 if((kit.position-pos).magnitude<3.6f&&Hit(KeyCode.E)){collected=true;kit.gameObject.SetActive(false);pulseDue=clock+2;nextFracture=clock+24;nextIncident=clock+13;nextMetal=clock+6;Play(1,pos,.6f);SaveDay();Say(Goal(),8);}
 else if(notice<=0)Say(Goal(),4);}
 else{
 bool old=zoomed;if(Hit(KeyCode.F8))dev=!dev;
 for(int i=1;i<=6;i++)if(Hit((KeyCode)((int)KeyCode.Alpha0+i))){tool=i;up=false;gearNoise=clock+.42f;}
 if(dev)for(int i=1;i<=5;i++)if(Hit((KeyCode)((int)KeyCode.F1+i))){var b=birds[0];if(i==2){var p=pos+Quaternion.Euler(0,yaw,0)*Vector3.forward*2.62f;b.root.position=P(p.x,p.z);b.goal=pos;}Outcome(b,i);}
 if(Input.GetMouseButtonDown(1))up=!up;
 if(old&&!zoomed&&first){Play(3,pos+V(-15,3,6),.97f);first=false;}
 if(zoomed)zoom=Clamp(zoom+Input.mouseScrollDelta.y,3,17);
 if(Input.GetMouseButtonDown(0)||Hit(KeyCode.E))Use();
 if(tool==4&&up&&clock>nextSignal){Play(4,pos,.19f);nextSignal=clock+11;}

 }
 float sens=2.05f/(zoomed?zoom*.77f:1);yaw+=Input.GetAxisRaw("Mouse X")*sens;pitch=Clamp(pitch-Input.GetAxisRaw("Mouse Y")*sens,-81,84);
 if(tool==4&&up&&Input.GetMouseButton(0))ptt=Max(ptt,.2f);Move(dt);}
 View(dt);Weather(dt);if(!survey){SuspicionTick(dt);if(collected){MountainTick(dt);ChannelTick();}}if(collected)Think(dt);if(!survey&&collected)PressureTick(dt);Mix(dt);if(!survey){Route(ref arch,pos);ProgressDay(dt);PressureAudio();return;}
 bool oldArch=arch;if(!free&&Route(ref arch,pos)){done=true;Lock();}if(arch&&!oldArch)Say("Kemer geçildi • Kuzey sırtına ilerle");
 }
 void Use(){gearNoise=clock+.4f;Voice(1,pos,.12f,1.7f,0,true);
 if(tool==1){up=!up;if(!up&&first){Play(3,pos+V(-14,3,3),1);first=false;}}
 if(tool==2||tool==3)up=!up;
 if(tool==4){up=true;ptt=1.4f;PressChannel();Play(4,pos,.43f);}
 if(tool==5){up=true;Say(hurt?"Bandaj uygulandı":"Yaralanma yok");hurt=false;}
 if(tool==6){up=true;if(rope)rope=false;else{foreach(var q in blocks)if(Vector2.Distance(new Vector2(q.x,q.z),new Vector2(pos.x,pos.z))<q.y+3){anchor=P(q.x,q.z,1);rope=true;break;}Say(rope?"İp bağlı • E ile çöz":"Kayaya yaklaş");}}
 }
 void Move(float dt, bool test=false,bool left=false,bool sprintTest=false){
 ducked=Key(KeyCode.LeftControl)||Key(KeyCode.RightControl);
 Vector3 input=V((Key(KeyCode.D)?1:0)-(Key(KeyCode.A)?1:0),0,(Key(KeyCode.W)?1:0)-(Key(KeyCode.S)?1:0)).normalized;
 if(test)input=V(PathX(pos.z+1,left)-pos.x,0,1).normalized;var dir=Quaternion.Euler(0,yaw,0)*input;
 bool wantsRun=test?sprintTest:Key(KeyCode.LeftShift);
 if(wantsRun&&!ducked&&input.sqrMagnitude>0&&ptt<=0)up=false;
 running=Sprint(wantsRun&&!ducked&&!up&&input.sqrMagnitude>0,stamina,running);
 bool deep=Deep(pos);float slope=H(pos.x+dir.x,pos.z+dir.z)-H(pos.x,pos.z);
 stamina=Clamp01(stamina+dt*(input.sqrMagnitude==0?.22f:running?-.052f-Max(0,slope)*.026f-(deep?.009f:0):.095f-Max(0,slope)*.04f-(deep?.02f:0)));
 float rate=(1-wake*.18f)*(running?cfg.run:cfg.walk)*(ducked?.47f:1)*(hurt?.56f:1)*(deep?.94f:1)*(rope?.83f:1)*Clamp(1-slope*.59f,.61f,1.14f)*(.92f+.08f*stamina);
 vel=Vector3.MoveTowards(vel,dir*rate,dt*(Ice(pos)&&!rope?4.1f:running?15.5f:20.5f));
 var p=pos+vel*dt;
 if(!test&&!collected&&p.z>5){p.z=pos.z;if(notice<=0)Say(Goal());}
 if(!Clear(p)){p.x=pos.x;if(!Clear(p)){p.x=pos.x+vel.x*dt;p.z=pos.z;if(!Clear(p))p=pos;}}
 if(rope&&(p-anchor).sqrMagnitude>900&&(p-anchor).sqrMagnitude>(pos-anchor).sqrMagnitude)p=pos;
 float y=H(p.x,p.z);if(y>pos.y+.42f&&!rope){p=pos;y=pos.y;}
 if(y<pos.y-.14f&&!rope){fall+=dt*10;p.y=Max(y,pos.y-fall*dt);}else{if(fall>5){hurt=true;Say("Bileğin incindi • 5");}fall=0;p.y=y;}
 if(!test&&!Unoccupied(null,pos,p,2.65f))p=pos;
 speed=Vector2.Distance(new Vector2(p.x,p.z),new Vector2(pos.x,pos.z))/dt;
 pos=p;float prev=stride;stride+=speed*dt*(running?(deep?2.23f:2.02f):(deep?3.54f:3.14f));slant=Lerp(slant,slope,dt*4);
 if(!test&&Floor(prev/PI)!=Floor(stride/PI)){
 recentFoot=PI/Max(.1f,speed*(running?(deep?2.23f:2.02f):(deep?3.54f:3.14f)));
 ReplyStep();Play(1,pos,(running?.67f:.34f)*(ducked?.33f:1));Stamp();}
 if((Abs(pos.z-180)<2||Abs(pos.z-618)<2||Abs(pos.z-855)<2||Abs(pos.z-990)<2)&&quiet>.85f)safe=P(PathX(pos.z,pos.x<0),pos.z);
 }
 void View(float dt){
 lag=LerpAngle(lag,yaw,1-Exp(-dt*32));float amount=cfg.sway*(zoomed?.09f:1);
 float bob=amount*(Sin(stride*2-.45f)*Min(speed,2)*.009f+(hurt?.034f*Cos(stride*.5f):0)+Sin(clock*34)*stress*.009f);
 cam.transform.position=pos+V(0,(ducked?1.17f:1.715f)-wake*.235f-Min(fall*.035f,.18f)+bob+.008f*Sin(clock*2),0);
 cam.transform.rotation=Quaternion.Euler(pitch+amount*(slant*2.1f+stress*.39f*Sin(clock*27)),lag,amount*(bob*23+Clamp(DeltaAngle(lag,yaw)*-.18f,-4,4)));
 cam.fieldOfView=zoomed?67/zoom:69+cfg.lens*Clamp01((stress-.78f)*5)*3*Sin(clock*.83f);
 HeadView(dt);
 torso.position=pos+Quaternion.Euler(0,spineHeading,0)*V(0,ducked?.68f:1,-.215f);torso.eulerAngles=V(0,spineHeading,0);
 hand.localPosition=Vector3.Lerp(hand.localPosition,up?V(.185f,-.15f,.42f):V(.245f,-.464f-.057f*Clamp01(speed*.25f)-.1f*Clamp01((gearNoise-clock)*3)+stress*.004f*Sin(clock*37),.39f),dt*10);
 hand.gameObject.SetActive(!zoomed);for(int i=1;i<=6;i++)items[i].gameObject.SetActive(collected&&tool==i);
 line.gameObject.SetActive(rope);if(rope){var v=anchor-hand.position;line.position=hand.position+v*.5f;line.up=v.normalized;line.localScale=V(1,v.magnitude,1);}
 }
}
