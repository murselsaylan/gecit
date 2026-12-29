using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 readonly AudioClip[] cries=new AudioClip[3];
 AudioSource throat,reflection;
 Bird vocal;
 float cryAt=-99,cryVolume=.78f,cryGain,shock;
 int cryCount;
 void SetupCry(){
 cryVolume=PlayerPrefs.GetFloat("Gecit.Shrieks",.78f);
 for(int i=0;i<3;i++)cries[i]=Resources.Load<AudioClip>("Cry"+i);
 AudioSource Source(string n){
 var s=Node(n,transform,Vector3.zero).gameObject.AddComponent<AudioSource>();
 s.spatialBlend=1;s.dopplerLevel=0;s.rolloffMode=AudioRolloffMode.Linear;
 s.minDistance=12;s.maxDistance=120;s.priority=12;return s;}
 throat=Source("Çığlık");reflection=Source("Yankı");
 reflection.gameObject.AddComponent<AudioLowPassFilter>().cutoffFrequency=2100;}
 void Cry(int variant,Vector3 p,Bird source=null){
 if(clock-cryAt<105||voiceMimicking||day==9)return;
 vocal=source;cryAt=clock;cryCount++;
 throat.transform.position=p;
 reflection.transform.position=pos-(p-pos).normalized*19+Vector3.up*6;
 throat.clip=reflection.clip=cries[variant];
 throat.pitch=1+.045f*Sin(clock*3);reflection.pitch=throat.pitch*.91f;
 cryGain=variant==0?.87f:.69f;
 throat.volume=cryVolume*cryGain;reflection.volume=throat.volume*.26f;
 throat.Play();reflection.PlayDelayed(.33f);
 if(subs&&notice<=0)Say("Keskin bir çığlık",1.4f);
 stress=Clamp01(stress+.12f);}
 void CryMix(){
 if(!throat)return;
 float age=clock-cryAt;
 if(vocal!=null&&age<2.1f)throat.transform.position=vocal.face.position;
 shock=age>=0?Exp(-age*6.7f)*cryVolume:0;
 float choke=Clamp01(1-Abs(age-.49f)*.87f);
 if(runner!=null&&clock-burstAt<.89f)choke=Max(choke,SmoothStep(0,1,(clock-burstAt)/.49f));
 float duck=1-.81f*choke;
 wind.volume*=duck;ridgeWind.volume*=duck;buffeting.volume*=duck;drone.volume*=duck;
 throat.volume=cryVolume*cryGain;reflection.volume=throat.volume*.26f;}
}
