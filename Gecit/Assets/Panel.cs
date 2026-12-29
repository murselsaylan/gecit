using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;
public partial class Pass{
 Texture2D crystal,mask;GUIStyle title,label; LensDistortion lens;MotionBlur motion;
 void Optics(){
 SetupSensor();
 cam.GetUniversalAdditionalCameraData().renderPostProcessing=true;
 var volume=gameObject.AddComponent<Volume>();volume.isGlobal=true;volume.profile=ScriptableObject.CreateInstance<VolumeProfile>();
 lens=volume.profile.Add<LensDistortion>(true);lens.intensity.Override(-cfg.lens);
 var colour=cameraColour=volume.profile.Add<ColorAdjustments>(true);
 dispersion=volume.profile.Add<ChromaticAberration>(true);
 sensor=volume.profile.Add<FilmGrain>(true);sensor.type.Override(FilmGrainLookup.Thin1);sensor.response.Override(.84f);
 colour.contrast.Override(10);colour.saturation.Override(1);
 var vignette=volume.profile.Add<Vignette>(true);
 vignette.intensity.Override(.085f);vignette.smoothness.Override(.38f);
 motion=volume.profile.Add<MotionBlur>(true);motion.intensity.Override(blur?.22f:0);
 mask=new Texture2D(1024,512,TextureFormat.RGBA32,false);
 var pix=new Color32[1024*512];for(int y=0;y<512;y++)for(int x=0;x<1024;x++){
 float r=Sqrt(Pow(Abs(x-512)-131,2)+(y-256)*(y-256));pix[y*1024+x]=new Color(0,0,0,Clamp01((r-180)/72)*.55f+.45f*Clamp01((r-248)/3));}
 crystal=new Texture2D(64,64,TextureFormat.RGBA32,false);
 for(int y=0;y<64;y++)for(int x=0;x<64;x++){
 float u=(x-32)/31f,v=(y-32)/31f,r=Sqrt(u*u+v*v)+.09f*N(x*.27f,y*.27f);
 float glow=Bell((r-.62f)*6)*(.6f+.4f*v)+.18f*Clamp01(1-r);
 crystal.SetPixel(x,y,new Color(.92f,.97f,1,glow));}
 crystal.Apply();
 mask.SetPixels32(pix);mask.Apply();MakeMap();}
 void OnGUI(){
 if(label==null){label=new GUIStyle(GUI.skin.label){fontSize=17,alignment=TextAnchor.MiddleCenter};title=new GUIStyle(label){fontSize=28,fontStyle=FontStyle.Bold};}
 float w=Screen.width,h=Screen.height;
 void Dark(Rect a,float opacity=.82f){GUI.color=new Color(.024f,.052f,.079f,opacity);GUI.DrawTexture(a,Texture2D.whiteTexture);GUI.color=Color.white;}
 if(!flying&&!zoomed&&cfg.lens>.01f){
 for(int i=0;i<5;i++){
 float life=Repeat(clock*.088f+i*.217f,1);
 float k=h*(.023f+.021f*Abs(Sin(i*4)));
 GUI.color=new Color(1,1,1,cfg.lens*(.29f+.8f*Clamp01(Vector3.Dot(cam.transform.forward,keyDirection)))*Bell((life-.18f)*7));
 GUI.DrawTexture(new Rect(w*(.5f+.43f*Cos(i*3.62f)),h*(.37f+.31f*Sin(i*1.8f)+life*.09f),k,k),crystal);}
 GUI.color=Color.white;}
 CrashGUI(w,h);
 if(zoomed){GUI.DrawTexture(new Rect(0,0,w,h),mask);GUI.Label(new Rect(w*.5f-45,h*.82f,90,34),zoom.ToString("0.#")+" ×",label);}
 if(up&&tool==3)DrawMap();
 if(up&&tool==2)GUI.Label(new Rect(w*.63f,h*.7f,120,30),RoundToInt(Repeat(lag,360))+"°",label);
 if(notice>0&&!survey){float width=Min(w,label.CalcSize(new GUIContent(message)).x+36);var a=new Rect((w-width)/2,h-76,width,36);Dark(a,.69f);GUI.Label(a,message,label);}
 if(dev){var b=birds[0];foreach(var o in birds)if((o.root.position-pos).sqrMagnitude<(b.root.position-pos).sqrMagnitude)b=o;
 Dark(new Rect(0,0,w,66));GUI.Label(new Rect(0,0,w,66),$"F1–5 sonuç • Durum {b.state} / tetik {b.trigger} / görüş {b.los} / işitti {b.heard} / {soundEvent} / hafıza {shared.Age(clock):0.0} s / sonuç {end}\n{pos}  {b.heat:0.0}  uyarı {b.warnings}  kondisyon {stamina:0.0}",label);}
 if(fade>0){Dark(new Rect(0,0,w,h),1);GUI.Label(new Rect(0,h*.5f-22,w,44),end==5?"Öldün":"",title);}
 if(!(paused||done))return;
 Dark(new Rect(0,0,w,h));GUI.BeginGroup(new Rect(w/2-265,h/2-210,530,450));
 GUI.Label(new Rect(0,0,530,50),done?"Kuzey sırtına ulaştın":"G E Ç İ T",title);
 if(!done&&privacy)VoicePanel();else if(!done){
 GUI.Label(new Rect(0,54,530,147),"WASD  Yürü     Fare  Bak     Shift  Koş     Ctrl  Çömel\n1  Dürbün      2  Pusula      3  Harita\n4  Telsiz      5  İlk yardım      6  İp\nSağ  Kaldır / indir     Sol veya E  Kullan\nB  Nefes tut   J  Hedef    Tekerlek  Büyüt    Esc  Duraklat",label);
 subs=GUI.Toggle(new Rect(78,210,176,28),subs," Ses altyazıları");
 blur=GUI.Toggle(new Rect(287,210,180,28),blur," Hareket bulanıklığı");motion.intensity.Override(blur?.22f:0);
 GUI.Label(new Rect(56,242,115,25),"Sarsıntı",label);cfg.sway=GUI.HorizontalSlider(new Rect(196,252,228,25),cfg.sway,0,1);
 GUI.Label(new Rect(56,276,115,25),"Lens",label);cfg.lens=GUI.HorizontalSlider(new Rect(196,286,228,25),cfg.lens,0,.6f);lens.intensity.Override(-cfg.lens);}
 if(!done){
 GUI.Label(new Rect(345,375,158,25),"Çığlık "+RoundToInt(cryVolume*100)+"%",label);
 float gain=GUI.HorizontalSlider(new Rect(348,405,151,21),cryVolume,0,1);
 if(gain!=cryVolume){cryVolume=gain;PlayerPrefs.SetFloat("Gecit.Shrieks",gain);}}
 if(!done&&GUI.Button(new Rect(15,296,200,25),privacy?"Kontroller":"Mikrofon ve gizlilik"))privacy=!privacy;
 if(!done&&GUI.Button(new Rect(223,296,290,25),"Grafik   /   "+new[]{"Düşük","Orta","Yüksek","Ultra"}[quality]))QualityPreset((quality+1)%4);
 if(GUI.Button(new Rect(62,324,197,44),loading?"Kaydı yükle":done?"Serbest keşif":"Devam")){if(loading){if(!ResumeDay())loading=false;}else{free|=done;done=paused=false;Lock();}}
 if(GUI.Button(new Rect(271,324,197,44),"Yeni sefer")){if(loading){loading=paused=false;Lock();}else {Restart();}}
 if(!loading&&collected&&!survey&&GUI.Button(new Rect(20,383,155,31),"Kaydet"))SaveDay();if(GUI.Button(new Rect(196,383,138,31),"Çıkış"))Application.Quit();GUI.EndGroup();}
 public static void Check(){
 void Test(bool ok,string s){if(!ok)throw new System.Exception(s);Debug.Log("PASS "+s);}
 foreach(bool left in new[]{true,false}){bool a=false,complete=false;float len=0;var prev=P(0,0);
 for(int z=0;z<=1080;z++){var p=P(PathX(z,left),z);if(!Allowed(p))throw new System.Exception("route");complete=Route(ref a,p);len+=(p-prev).magnitude;prev=p;}
 Test(complete,"route "+left+" m "+len);}
 Test(Gaze(false,1,true)==0,"blocked gaze");Test(Hears(32,false,55)&&!Hears(32,true,55),"footfall");
 var m=new Memory{seen=10,sight=P(1,20)};Test(m.Recall(45,155,out var q)&&q==m.sight&&!m.Recall(166,155,out _),"memory");
 Test(Exit(false,0,0,false)&&Result(7,2,2,true,true)==3,"escape");
 Test(Result(2,1,4,true,false)==2&&Result(3,2,1,false,false)==4&&Result(6,2,1,true,false)==5,"outcomes");
 Test(new Memory().Age(0)>155,"reset");}
}
