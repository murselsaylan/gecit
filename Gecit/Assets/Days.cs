using UnityEngine;
using static UnityEngine.Mathf;
using System.IO;
public partial class Pass{
 ExpeditionRules rules;
 int day=1,quality=2;
 float jump,taskTime,initialYaw,heart,nextMetal;
 bool collected,objective,loading;
 float[] habits=new float[7];
 [System.Serializable]class Checkpoint{
 public int day;public Vector3 location;public bool learned,objective,arch;public float[] habits;}
 string SavePath=>Path.Combine(Application.persistentDataPath,survey?"survey-only.json":"sefer.json");
 bool SaveDay(){
 try{
 var data=new Checkpoint{day=day,location=pos,learned=learned,objective=objective,arch=arch,habits=(float[])habits.Clone()};data.habits[3]=0;
 var path=SavePath;File.WriteAllText(path+".tmp",JsonUtility.ToJson(data));
 if(File.Exists(path))File.Replace(path+".tmp",path,null);else File.Move(path+".tmp",path);
 safe=pos;return true;
 }catch(System.Exception){Say("Kayıt yazılamadı",5);return false;}}
 bool ResumeDay(){
 try{
 var s=JsonUtility.FromJson<Checkpoint>(File.ReadAllText(SavePath));
 if(s.day<1||s.day>10||!Clear(s.location)||s.habits?.Length!=7)return false;
 FinishCrash();wake=0;collected=true;kit.gameObject.SetActive(false);
 learned=s.learned;day=s.day;arch=s.arch;objective=s.objective;habits=s.habits;
 pos=safe=P(s.location.x,s.location.z);pulseDue=clock+3;yaw=pitch=lag=0;loading=paused=false;Lock();Say(Goal(),7);return true;
 }catch(System.Exception){return false;}}
 string Goal()=>!collected?"Turuncu çanta   •   Yaklaş ve E ile ekipmanını al":$"{day}. GÜN    /    Kuzey  {Max(0,CeilToInt(rules.north[day-1]-pos.z))} m    •    "+(objective?"Kuzeye devam et":rules.objectives[day-1]);
 int Psyche=>Min(5,(int)(stress*6));
 void ProgressDay(float dt){
 if(Hit(KeyCode.J))Say(Goal(),6);
 if(!collected||free)return;
 if(running&&quiet<.82f)habits[0]+=dt;
 if(zoomed)habits[1]+=dt;
 if(ducked&&speed<.5f)habits[2]+=dt;
 if(micLevel>=2)habits[3]+=dt;
 if(Abs(DeltaAngle(0,yaw))>125)habits[4]+=dt;
 if(pos.x<0)habits[5]+=dt;
 if(quiet<.8f&&speed<.1f)habits[6]+=dt;
 if(speed<.1f&&ptt<=0&&micLevel<2)taskTime+=dt;else taskTime=0;
 if(!objective){
 objective=day switch{
 1=>collected,2=>pos.z>=117&&ducked&&speed>.25f,3=>ptt>0,4=>taskTime>=3,
 5=>zoomed&&Abs(DeltaAngle(initialYaw,yaw))>12,
 6=>pos.z>=585&&!running,7=>up&&tool==3,8=>arch,9=>pos.z>=905&&taskTime>=4,_=>true};
 if(!zoomed)initialYaw=yaw;
 if(objective&&day!=10)Say(Goal(),4);}
 if(!objective||pos.z<rules.north[day-1])return;
 if(day==10){done=true;SaveDay();Lock();return;}
 learned=true;day++;taskTime=0;jump=2;objective=false;stamina=1;stress*=.54f;up=false;
 nextIncident=clock+(day==9?32:day==4?3:6);lastEvent=-1;
 if(SaveDay())Say(Goal(),8);}
 void PressureAudio(){
 if(Psyche>1&&clock>heart){
 heart=clock+1.08f-.105f*Psyche;
 pulse.volume=.085f*Psyche;pulse.pitch=.92f+Psyche*.067f;pulse.Play();}
 if(pos.z<28&&clock>nextMetal){Voice(14,P(-3,-2,2),.24f,.79f,0,false);nextMetal=clock+13;}
 if(day==9)wind.volume*=.24f;
 }
 void QualityPreset(int index){
 quality=index;SetEdgeQuality(index);var pipe=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
 if(pipe){pipe.shadowDistance=new float[]{44,72,115,160}[index];pipe.renderScale=new float[]{.65f,.82f,1,1.1f}[index];pipe.msaaSampleCount=index<2?1:index==2?2:4;}
 QualitySettings.lodBias=.65f+index*.29f;}
}
