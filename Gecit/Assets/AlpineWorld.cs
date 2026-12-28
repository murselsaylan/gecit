using UnityEngine;
using static UnityEngine.Mathf;
using R=UnityEngine.Random;
public partial class Pass {
 float gust;
 Material spindrift;
 Material Landscape(int mode){
  var m=new Material(Resources.Load<Shader>("PassTerrain"));
  m.SetFloat("_Mode",mode);
  foreach(string id in new[]{"Clouds","Firn_Base","Firn_Normal","Firn_Occlusion","Slate_Base","Slate_Normal","Slate_Occlusion"}){
   var asset=Resources.Load<Texture2D>("AlpineData/"+id);
   if(!asset)Debug.LogError("Missing surface "+id);
   m.SetTexture("_"+id,asset);
  }
  return m;
 }
 void SurfaceDetail(){
  // Distance field around rock feet, sampled in world metres on the snow.
  const int w=720,h=2600;
  var occlusion=new Texture2D(w,h,TextureFormat.R8,true,true){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
  var values=new byte[w*h];System.Array.Fill(values,(byte)255);
  void Shade(float x,float z,float width){
   int cx=RoundToInt((x+160)*2),cy=RoundToInt((z+100)*2),lim=CeilToInt(width*3.9f);
   for(int y=Max(0,cy-lim);y<=Min(h-1,cy+lim);y++)for(int u=Max(0,cx-lim);u<=Min(w-1,cx+lim);u++){
    float d=Sqrt((y-cy)*(y-cy)+(u-cx)*(u-cx))/(2*width);
    float shade=SmoothStep(.39f,1,(d-.44f)/1.32f);int idx=u+y*w;
    values[idx]=(byte)Min(values[idx],RoundToInt(255*shade));
   }
  }
  var saved=R.state;R.InitState(892);
  var chips=new Geo();
  foreach(var b in blocks){
   float size=(b.y-.45f)/1.18f;Shade(b.x,b.z,size);
   if(Dist(b.x,b.z)>26)continue;
   int count=CeilToInt(4*size);
   for(int j=0;j<count;j++){
    float a=R.value*PI*2,d=size*R.Range(.8f,2.35f);
    float x=b.x+Cos(a)*d,z=b.z+Sin(a)*d;
    float r=R.Range(.06f,.54f)*Min(1,size);
    if(Dist(x,z)<4)r*=.23f;
    var core=P(x,z,-.16f*r);
    var g=Loft(new[]{V(r,-r,r),V(r,0,.81f*r),V(.67f*r,.55f*r,.45f*r),V(.01f,.74f*r,.01f)},7,.37f);
    int start=chips.v.Count;
    var rot=Quaternion.Euler(R.Range(-21,21),R.Range(0,360),R.Range(-22,22));
    foreach(var p in g.v)chips.Add(core+rot*p);
    foreach(int idx in g.t)chips.t.Add(start+idx);
    Shade(x,z,r*1.3f);
   }
  }
  Show(transform,chips.Mesh(true),stone,Vector3.zero,"Moren");
  occlusion.SetPixelData(values,0);occlusion.Apply(true,true);
  snow.SetTexture("_Shelter",occlusion);
  // Low wind-blown veils follow the terrain. No camera dependency.
  spindrift=new Material(Resources.Load<Shader>("Spindrift"));
  spindrift.SetTexture("_Noise",Resources.Load<Texture2D>("AlpineData/Firn_Occlusion"));
  for(int k=0;k<12;k++){
   var veil=new Geo();
   for(int j=0;j<14;j++){
    float z0=100*k+R.Range(0,100),x0=PathX(z0,j%2==0)+R.Range(-10,10);
    float height=R.Range(.14f,.72f);
    for(int i=-18;i<=18;i++){
     float x=x0+i,z=z0+.057f*i;int t=veil.v.Count;
     veil.Add(P(x,z,-.08f),i/36f+.5f,0);
     veil.Add(P(x,z,height),i/36f+.5f,1);
     if(i>-18)veil.Quad(t-2,t-1,t,t+1);
    }
   }
   Show(transform,veil.Mesh(),spindrift,Vector3.zero,"Kar savruntusu").GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  }
  R.state=saved;
 }
}
public partial class Pass {
 void NaturalSpan(){
  var g=new Geo();
  // Continuous stone bridge, stratified along the span, with a wind-cut underside.
  const int sections=92,sides=48;
  for(int i=0;i<=sections;i++){
   float t=i/(float)sections,a=Lerp(-1.61f,1.61f,t);
   var center=V(13.2f*Sin(a),14.7f+14*Cos(a)+2.5f*Sin(2*a)+.71f*Cos(7*a),1.6f*Sin(a*3));
   var radial=V(Sin(a),Cos(a),0);
   for(int j=0;j<sides;j++){
    float b=j*2*PI/sides;
    float radius=5.2f+1.28f*Sin(3*a+.77f)+1.16f*Cos(6*a)+.63f*Sin(9*a)+1.57f*Abs(Sin(a));
    var p=center+radial*(Cos(b)*radius)+Vector3.forward*(Sin(b)*6);
    float stratum=p.y+.32f*p.x;
    float fracture=N(p.x*.25f+p.z*.14f,stratum*.64f)*1.67f+.45f*N(p.z*1.86f,p.x*.8f+stratum)+N(p.x*.36f,p.z*.35f);
    p+=(radial*Cos(b)+Vector3.forward*Sin(b))*fracture;
    int k=g.v.Count;g.Add(p);
    int next=(j+1)%sides+i*sides;if(i>0)g.Quad(k-sides,next-sides,k,next);
   }
  }
  var span=Show(transform,g.Mesh(),stone,P(0,820),"Aşınma kemeri");
  span.gameObject.AddComponent<MeshCollider>();
 }
 void AirborneSnow(){
  var field=transform.Find("Savruntu");
  if(field)field.GetComponent<Renderer>().sharedMaterial=new Material(Resources.Load<Shader>("SnowDust"));
 }
}


