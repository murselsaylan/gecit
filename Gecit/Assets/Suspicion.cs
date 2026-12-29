using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 enum Hint{Breath,Tracks,Forecast,Recorder,Shelter,Crosswind,Twins,Ahead,Double,Murmur,Call,Howl}
 Hint hint,priorHint=(Hint)(-1);
 float hintAt=-100,untilHint,nextHint,flinchScore,hesitation,avoidRadio,gearAt,stampAt=-10;
 float strideTime=.47f,previousYaw,stoppedFor,lastTurn,glassDrop,duckEcho,chartEcho,turnsBack,stormPhase;
 float lastToolAt=-50,recallDelay;
 int hintStage,lastTool,stampsMade,hintDay,heardGear,forecastCount;
 bool hadMap,wasMoving,radioArmed,answeredOverAir;
 Vector3 hintSpot,heading;
 Bird sentinel;
 AudioSource otherAir,recordPlayer;
 float windCeiling=20500;
 readonly Transform[] doubles=new Transform[10];
 struct NoiseMark{public float time,pitch;public AudioClip clip;}
 readonly NoiseMark[] diary=new NoiseMark[96];
 int noteCount,playIndex,playLimit;
 static readonly int eddyID=Shader.PropertyToID("_Backdrift");
 bool HintActive=>clock<untilHint;
 void SuspicionSetup(){
 otherAir=Loop(7);otherAir.spatialBlend=1;otherAir.minDistance=2.4f;otherAir.dopplerLevel=0;
 otherAir.gameObject.AddComponent<AudioLowPassFilter>().cutoffFrequency=1350;
 recordPlayer=Node("Bant",transform,Vector3.zero).gameObject.AddComponent<AudioSource>();
 recordPlayer.panStereo=.39f;
 recordPlayer.gameObject.AddComponent<AudioHighPassFilter>().cutoffFrequency=440;
 recordPlayer.gameObject.AddComponent<AudioLowPassFilter>().cutoffFrequency=2090;

 windCeiling=20500;
 for(int i=0;i<doubles.Length;i++)doubles[i]=NewTread();}
 float Between(float a,float b)=>Lerp(a,b,(float)incidents.NextDouble());
 void RememberFoley(AudioClip clip,float pitch){
 // Store only timing and references to game effects. Never use input audio.
 diary[noteCount++%diary.Length]=new NoiseMark{time=clock,clip=clip,pitch=pitch};}
 void FollowHabits(float dt){
 float delta=Abs(DeltaAngle(previousYaw,yaw));previousYaw=yaw;
 if(delta>dt*118&&clock-lastTurn>1.2f){
 lastTurn=clock;turnsBack+=1;
 if(HintActive&&clock-hintAt<5)flinchScore+=1;}
 turnsBack*=Exp(-dt/57);flinchScore*=Exp(-dt/100);
 if(speed<.19f)stoppedFor+=dt;else stoppedFor=0;
 if(wasMoving&&speed<.19f&&HintActive)hesitation=Min(6,hesitation+1);
 wasMoving=speed>=.19f;
 if(lastTool!=tool||lastToolAt<gearNoise){
 if(clock-gearAt>.45f){RememberFoley(buckle.clip,buckle.pitch);gearAt=clock;}
 lastToolAt=Max(clock,gearNoise);lastTool=tool;}
 bool mapOpen=tool==3&&up;
 if(hadMap!=mapOpen){hadMap=mapOpen;chartEcho=clock+Between(.8f,1.65f);}
 if(clock>=chartEcho)duckEcho=MoveTowards(duckEcho,hadMap?1:0,dt*1.7f);
 if(glassHeld&&!zoomed&&clock-lastGlass<1.5f)glassDrop=Min(6,glassDrop+1);
 if(exchange>=0&&ptt<=0)avoidRadio=Min(6,avoidRadio+dt*.055f);
 if(ptt>0)avoidRadio=Max(0,avoidRadio-dt);
 }
 void LogStep(){
 float gap=clock-stampAt;
 if(gap>.18f&&gap<1.25f)strideTime=Lerp(strideTime,gap,.42f);
 stampAt=clock;
 RememberFoley(sounds[1],running?1.11f:Deep(pos)?.78f:1);
 if(foot%4==1)RememberFoley(jacket.clip,jacket.pitch);}
 Hint DecideHint(){
 float best=-1;Hint selected=Hint.Breath;
 for(int i=0;i<=(int)Hint.Howl;i++){
 var k=(Hint)i;if(k==priorHint||k==Hint.Howl&&(day<2||cryVolume<=0)||k==Hint.Call&&tool==4&&up||k==Hint.Shelter&&clock<witnessDue)continue;
 if(k==Hint.Tracks&&foot<10||k==Hint.Recorder&&noteCount<6||k==Hint.Shelter&&Observer()==null)continue;
 float w=k switch{
 Hint.Double=>1+turnsBack*.46f,
 Hint.Ahead=>1+turnsBack*.37f,
 Hint.Call=>1+avoidRadio*.39f,
 Hint.Howl=>.88f,
 Hint.Twins=>1.33f,
 Hint.Murmur=>1.5f,
 Hint.Tracks=>1+turnsBack*.39f,
 Hint.Forecast=>1+hesitation*.52f+(stoppedFor>.6f?2:0),
 Hint.Recorder=>1+avoidRadio*.62f,
 Hint.Shelter=>2+glassDrop+Min(4,habits[1]*.12f),
 Hint.Crosswind=>1+Min(3,habits[5]*.035f),
 _=>1+flinchScore+.25f*Min(4,habits[2])};
 float score=w*Between(.12f,1);if(score>best){best=score;selected=k;}}
 return selected;}
 Bird Observer(){
 foreach(var b in birds)if(b.los&&b.state==1&&GroundRange(pos,b.root.position)>20&&GroundRange(pos,b.root.position)<86&&Brain(b).mode==Intent.Observe)return b;
 return null;}
 void BeginHint(Hint next){
 sentinel=null;priorHint=hint=next;hintAt=clock;hintStage=0;
 untilHint=clock+(hint==Hint.Breath?15:Between(8,12));
 nextHint=untilHint+Between(15,36)+stress*12;
 incidentUntil=Max(incidentUntil,untilHint+Between(3,8));
 heading=Quaternion.Euler(0,yaw,0)*Vector3.forward;
 hintSpot=pos+Vector3.Cross(Vector3.up,heading)*(turnsBack>1?3:-3)-heading*2;
 if(hint==Hint.Shelter){sentinel=Observer();hintSpot=pos+heading*42+cam.transform.right*26;}
 if(hint==Hint.Crosswind)hintSpot=pos+heading*6;
 BeginBlind();if(hint==Hint.Tracks)TwinTrail();
 if(hint==Hint.Recorder){
 playLimit=noteCount;playIndex=Max(0,noteCount-diary.Length);
 while(playIndex<playLimit-6&&diary[playIndex%diary.Length].time<clock-36)playIndex++;
 playLimit=Min(playLimit,playIndex+9);
 if(playIndex<playLimit)recallDelay=clock+1-diary[playIndex%diary.Length].time;
 Voice(4,pos,.14f,.73f,0,true);}
 }
 void TwinTrail(){
 stampsMade=0;
 for(int i=0;i<10;i++){
 var old=marks[(foot-10+i+marks.Length)%marks.Length];
 var q=old.position+Vector3.Cross(Vector3.up,(marks[(foot-1+marks.Length)%marks.Length].position-marks[(foot-10+marks.Length)%marks.Length].position).normalized)*(.74f*(1-SmoothStep(0,1,(i-4)/5f)));
 if(!Clear(q)||Vector3.Dot(cam.transform.forward,(q-cam.transform.position).normalized)>.36f)continue;
 q.y=SnowHeight(q.x,q.z);PlaceTread(doubles[i],q,Quaternion.LookRotation((marks[(foot-1+marks.Length)%marks.Length].position-marks[(foot-10+marks.Length)%marks.Length].position).normalized+Vector3.forward*.0001f));stampsMade++;}}
 void ClearHint(){
 sentinel=null;untilHint=0;otherAir.volume=0;recordPlayer.Stop();
 Shader.SetGlobalVector(eddyID,Vector4.zero);}
 void SuspicionTick(float dt){
 if(day!=hintDay||!collected||jump>0||fade>0||day==9){
 if(hintDay!=day||HintActive){
 windCeiling=20500;
 ClearHint();ClearBlind();foreach(var a in doubles)a.position=V(0,-300,0);
 noteCount=0;hintDay=day;nextHint=clock+Between(10,21);}
 return;}
 FollowHabits(dt);BlindTick(dt);
 if(!HintActive){
 if(sentinel!=null)sentinel=null;
 if(!survey&&clock>=nextHint&&exchange<0&&runner==null&&beat<0&&CanUnsettle())BeginHint(DecideHint());}
 float age=clock-hintAt;
 float amount=HintActive&&!voiceMimicking?SmoothStep(0,1,age/1.4f)*SmoothStep(0,1,(untilHint-clock)/2):0;
 windCeiling=Lerp(20500,960,amount);
 otherAir.volume=0;
 if(amount>0&&hint==Hint.Breath){
 if(speed>1&&age<5)hintSpot=Vector3.Lerp(hintSpot,pos-heading*2+cam.transform.right,dt*3);
 float offset=Lerp(-.43f,.31f,SmoothStep(0,1,(age-4)/7));
 float phase=Repeat(lungs.time+offset,otherAir.clip.length);
 if(Abs(otherAir.time-phase)>.14f)otherAir.time=phase;
 otherAir.pitch=lungs.pitch+(age>4&&age<11?.1f:0);
 otherAir.transform.position=hintSpot+Vector3.up*1.57f;
 otherAir.volume=.185f*amount*(!holdingBreath&&stoppedFor>1&&age<6?0:1);}
 if(amount>0&&hint==Hint.Recorder){
 while(playIndex<playLimit){
 var mark=diary[playIndex%diary.Length];if(clock<mark.time+recallDelay)break;
 recordPlayer.pitch=mark.pitch*.92f;recordPlayer.PlayOneShot(mark.clip,.42f);heardGear++;playIndex++;}
 if(hintStage==0&&age>2){hintStage++;recordPlayer.PlayOneShot(sounds[7],.17f);}}
 if(amount>0&&hint==Hint.Forecast&&hintStage<5&&age>.74f+hintStage*strideTime){
 float ahead=day>3||stoppedFor>.5f?1:-1;
 var q=pos+heading*ahead*(3.5f+hintStage*.76f);
 Voice(1,P(q.x,q.z,.2f),.27f,.94f,hintStage==0?.06f:0,false);
 forecastCount++;hintStage++;}
 if(hint==Hint.Crosswind)stormPhase+=dt*AirDirection.x*amount;
 Shader.SetGlobalVector(eddyID,hint==Hint.Crosswind?new Vector4(hintSpot.x,hintSpot.z,stormPhase,amount):Vector4.zero);
 }
}
