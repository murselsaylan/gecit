using UnityEngine;
public partial class Pass {
 Material squall;
 AudioSource ridgeWind;
 float driftDistance;
 Transform skyShell;
 float stormDensity,whiteFront,blueGap,leeGain=1;
 void StormView(bool air){
 cam.farClipPlane=air?8200:196;
 skyShell.localScale=Vector3.one*(air?1:184f/7000);
 whiteFront=blueGap=0;Shader.SetGlobalVector("_SnowFront",Vector4.zero);
 stormDensity=air?0:.46f;
 Shader.SetGlobalFloat(airIdVeil,stormDensity);
 Shader.SetGlobalFloat("_SnowLoad",air?.42f:.81f);
 }
 void BeginSquall(){
  PowderSetup();
  squall=new Material(Resources.Load<Shader>("Squall"));
  var geo=new Geo();var rng=new System.Random(47);
  for(int i=0;i<16500;i++){
   var p=V((float)rng.NextDouble(),(float)rng.NextDouble(),(float)rng.NextDouble());
   int k=geo.v.Count;
   geo.Add(p,-1,-1);geo.Add(p,-1,1);geo.Add(p,1,-1);geo.Add(p,1,1);geo.Quad(k,k+1,k+2,k+3);
  }
  var m=geo.Mesh();m.bounds=new Bounds(V(0,0,540),V(800,700,1800));
  var r=Show(transform,m,squall,Vector3.zero,"Tipi").GetComponent<Renderer>();
  r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  ridgeWind=Loop(0);ridgeWind.panStereo=-.5f;wind.panStereo=.34f;
 }
 void Blow(float dt){
  float strength=.73f+.27f*gust;
 float baseline=.33f+.27f*gust+.055f*Mathf.Sin(.27f*clock+.019f*pos.z);
 stormDensity=Mathf.Lerp(stormDensity,Mathf.Lerp(baseline,1,Mathf.Max(veil,.92f*Bell((Mathf.Repeat(clock+21,43)-39)*.73f)*localWind)),1-Mathf.Exp(-dt*3.4f));
 float phase=Mathf.Repeat(clock+Mathf.Max(0,day-1)*11,78);
 float band=Mathf.SmoothStep(0,1,(phase-11)/2.4f)*(1-Mathf.SmoothStep(0,1,(phase-15)/2.6f));
 float gap=Mathf.SmoothStep(0,1,(phase-22)/3)*(1-Mathf.SmoothStep(0,1,(phase-30)/4));
 whiteFront=Mathf.Lerp(whiteFront,band*(.81f+.19f*Mathf.Clamp01(localWind)),1-Mathf.Exp(-dt*6));
 blueGap=Mathf.Lerp(blueGap,gap,1-Mathf.Exp(-dt*4));
 Shader.SetGlobalVector("_SnowFront",new Vector4(whiteFront,blueGap,localWind,clock));
 Shader.SetGlobalFloat(airIdVeil,Mathf.Lerp(stormDensity,.265f,blueGap));
  SurfaceMotion();
  driftDistance+=dt*AirDirection.x*(6.3f+strength*7.4f);
  squall.SetFloat("_Travel",driftDistance);
  Shader.SetGlobalFloat("_SnowLoad",strength*(1-.43f*blueGap+.42f*whiteFront));
  spindrift.SetFloat("_Gust",strength*(1+.41f*whiteFront-.34f*blueGap));spindrift.SetFloat("_DriftTime",driftDistance*.25f);
  ridgeWind.pitch=.58f+.17f*strength;
  ridgeWind.volume=(.13f+.17f*strength)*(.72f+.28f*quiet);
 }
}
