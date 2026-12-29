using UnityEngine;
using static UnityEngine.Mathf;
using R=UnityEngine.Random;
public partial class Pass {
 float gust;
 Material spindrift;
 Material Landscape(int mode){
  var m=new Material(Resources.Load<Shader>("PassTerrain"));
  m.SetFloat("_Mode",mode);
  foreach(string id in new[]{"Clouds","Firn_Rough","Slate_Rough","Ice_Base","Ice_Normal","Ice_Rough","Firn_Base","Firn_Normal","Firn_Occlusion","Slate_Base","Slate_Normal","Slate_Occlusion"}){
   var asset=Resources.Load<Texture2D>("AlpineData/"+id);
   if(!asset)Debug.LogError("Missing surface "+id);
   m.SetTexture("_"+id,asset);
  }
  return m;
 }
 int contactSamples,scanFragments,snowCrests;
 void SurfaceDetail(){
  // Distance field around rock feet, sampled in world metres on the snow.
  const int w=720,h=2600;
  var occlusion=new Texture2D(w,h,TextureFormat.R8,true,true){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
  var values=new byte[w*h];System.Array.Fill(values,(byte)255);
  // 8 samples per metre across the pass. Keep sub-texel fragments out of the coarse field.
  const int nw=288,nh=1440;
  var detail=new Texture2D(nw,nh,TextureFormat.R8,true,true){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
  var near=new byte[nw*nh];System.Array.Fill(near,(byte)255);
  void Shade(float x,float z,float width,float weight=1){
   if(width<=0)return;
   if(z>-4&&z<184&&Abs(x)<26){
    float px=(x+18)*8-.5f,pz=(z+4)*8-.5f;
    float radius=Max(1.2f,width*8);
    int reach=CeilToInt(radius*1.55f);
    for(int j=Max(0,FloorToInt(pz)-reach);j<=Min(nh-1,CeilToInt(pz)+reach);j++)
    for(int i=Max(0,FloorToInt(px)-reach);i<=Min(nw-1,CeilToInt(px)+reach);i++){
     float r=Sqrt((i-px)*(i-px)+(j-pz)*(j-pz))/radius;
     float visibility=Lerp(1,SmoothStep(.42f,1,(r-.34f)/1.12f),Clamp01(width*5)*weight);
     near[j*nw+i]=(byte)Min(near[j*nw+i],RoundToInt(visibility*255));}
   }
   if(width<.28f)return;
   int cx=RoundToInt((x+160)*2),cy=RoundToInt((z+100)*2),lim=CeilToInt(width*3.9f);
   for(int y=Max(0,cy-lim);y<=Min(h-1,cy+lim);y++)for(int u=Max(0,cx-lim);u<=Min(w-1,cx+lim);u++){
    float d=Sqrt((y-cy)*(y-cy)+(u-cx)*(u-cx))/(2*width);
    float shade=SmoothStep(.39f,1,(d-.44f)/1.32f);int idx=u+y*w;
    values[idx]=(byte)Min(values[idx],RoundToInt(255*shade));
   }
  }
  var saved=R.state;R.InitState(892);
  var chips=new Geo();
  // Reuse the four decimated scans. Choose a variant by position without advancing the world RNG.
  var shapes=new Vector3[4][];var indices=new int[4][];
  for(int j=0;j<4;j++){shapes[j]=crags[2*j+1].vertices;indices[j]=crags[2*j+1].triangles;}
  var beds=new Geo[6];for(int j=0;j<beds.Length;j++)beds[j]=new Geo();
  bool Deposit(float x,float z,float radius,float thickness,Quaternion turn){
   if(radius<.032f||(radius<.115f&&Dist(x,z)>5)||z<5||z>=155||x< -14||x>16)return false;
   var group=beds[FloorToInt((z-5)/25)];
   int first=group.v.Count,id=Abs(RoundToInt(193*x+137*z))%4;
   float ground=SurfaceAt(x,z);
   // Small chips settle into powder and follow the local slope.
   float settling=1-SmoothStep(0,1,(radius-.04f)/.075f);
   float baseY=ground-(.075f+.032f*settling)*radius;
   float slopeX=(SurfaceAt(x+radius,z)-SurfaceAt(x-radius,z))/(2*radius);
   float slopeZ=(SurfaceAt(x,z+radius)-SurfaceAt(x,z-radius))/(2*radius);
   float contactWeight=0;var centroid=Vector3.zero;
   var scale=V(radius,Clamp(thickness*.63f,(.34f+.19f*settling)*radius,.78f*radius),radius*.76f);
   float drift=.62f+.33f*Sin(1.83f*x+z*.79f);
   foreach(var p in shapes[id]){
    var delta=turn*Vector3.Scale(p,scale);
    float cap=SmoothStep(0,1,(delta.y/scale.y+.12f)*1.24f)*drift;
    delta.y+=radius*.072f*cap+settling*Clamp(delta.x*slopeX+delta.z*slopeZ,-.44f*radius,.44f*radius);
    float above=baseY+delta.y-ground-delta.x*slopeX-delta.z*slopeZ;
    float sampleWeight=Clamp01(1-Abs(above)/(radius*.31f));
    centroid+=delta*sampleWeight;contactWeight+=sampleWeight;
    group.Add(V(x,baseY,z)+delta,cap,1);
    if(cap>.52f)snowCrests++;
   }
   foreach(int idx in indices[id])group.t.Add(first+idx);
   if(contactWeight>0){
    centroid/=contactWeight;
    Shade(x+centroid.x,z+centroid.z,radius*.89f,.68f);
   }
   scanFragments++;return true;
  }
  foreach(var b in blocks){
   float size=(b.y-.45f)/1.18f;Shade(b.x,b.z,size);
   if(Dist(b.x,b.z)>26)continue;
   int count=CeilToInt(4*size);
   for(int j=0;j<count;j++){
    float a=R.value*PI*2,d=size*R.Range(.8f,2.35f);
    float x=b.x+Cos(a)*d,z=b.z+Sin(a)*d;
    float r=R.Range(.06f,.54f)*Min(1,size);
    if(Dist(x,z)<4)r*=.23f;
    var core=V(x,SurfaceAt(x,z)-.19f*r,z);
    var g=Loft(new[]{V(r,-r,r),V(r,0,.81f*r),V(.67f*r,.55f*r,.45f*r),V(.01f,.74f*r,.01f)},7,.37f);
    int start=chips.v.Count;
    var rot=Quaternion.Euler(R.Range(-21,21),R.Range(0,360),R.Range(-22,22));
    if(Deposit(x,z,r,r,rot))continue;
    for(int m=0;m<g.v.Count;m++){
     var q=core+rot*g.v[m];
     if(m<7&&z>0&&z<200)q.y=Min(q.y,SurfaceAt(q.x,q.z)-.04f);
     chips.Add(q);}
    foreach(int idx in g.t)chips.t.Add(start+idx);
    Shade(x,z,r*1.3f);
   }
  }
  Show(transform,chips.Mesh(true),stone,Vector3.zero,"Moren");
  // Layered fragments exposed on the shoulders. Preserve the world random sequence.
  var savedScree=R.state;R.InitState(198103);
  for(int section=0;section<6;section++){
   var flakes=new Geo();
   for(int group=0;group<9;group++){
    float center=8+section*25+R.value*24;
    float sign=group%3==0?-1:1;
    float bank=sign<0?Lip(center)+R.Range(.35f,2f):Wall(center)-R.Range(.7f,4f);
    float az=R.Range(-29,29);
    for(int k=0;k<13;k++){
     float x=bank+R.Range(-1.4f,1.4f),z=center+R.Range(-2.1f,2.1f);
     if(x<Lip(z)+.16f||Dist(x,z)<1.38f)continue;
     float r=R.Range(.05f,.56f)/(1+.27f*k);
     if(Dist(x,z)<3.5f)r*=.39f;
     float depth=r*R.Range(.42f,1.2f);
     float y=SurfaceAt(x,z);
     var turn=Quaternion.Euler(R.Range(-18,23),az+R.Range(-14,14),R.Range(-23,11));
     int start=flakes.v.Count;
     for(int j=0;j<9;j++){
      float a=j*(2*PI/9),width=r*R.Range(.7f,1.15f);
      var v=V(Cos(a)*width,0,Sin(a)*width*.68f);
      var cap=turn*(v*.58f+V(.09f*r,depth*.53f,0));
      var footPoint=V(x,y-depth,z)+turn*v;
      footPoint.y=Min(footPoint.y,SurfaceAt(footPoint.x,footPoint.z)-.025f);
      flakes.Add(footPoint);
      flakes.Add(V(x,y,z)+turn*(v+Vector3.up*depth*R.Range(.04f,.35f)));
      flakes.Add(V(x,y,z)+cap);
     }
     if(Deposit(x,z,r,depth,turn)){
      // Keep the original draw sequence for neighbouring fragments.
      flakes.v.RemoveRange(start,27);flakes.uv.RemoveRange(start,27);
      continue;
     }
     for(int j=0;j<9;j++){
      int a=start+j*3,b=start+((j+1)%9)*3;
      flakes.Quad(a,a+1,b,b+1);flakes.Quad(a+1,a+2,b+1,b+2);
      if(j>0&&j<8){flakes.t.Add(start+2);flakes.t.Add(b+2);flakes.t.Add(a+2);}
     }
     Shade(x,z,r*1.09f);
    }
   }
   if(flakes.v.Count>0)Show(transform,flakes.Mesh(true),stone,Vector3.zero,"Şist");
  }
  foreach(var bed in beds)if(bed.v.Count>0)Show(transform,bed.Mesh(),stone,Vector3.zero,"Ayrışmış moren");
  R.state=savedScree;
  occlusion.SetPixelData(values,0);occlusion.Apply(true,true);
  snow.SetTexture("_Shelter",occlusion);
  // Only shade snow inside the projected edge of a solid rock or just beside it.
  Physics.SyncTransforms();
  contactSamples=0;
  foreach(var rock in GetComponentsInChildren<MeshCollider>()){
   var bounds=rock.bounds;
   if(bounds.max.z<4||bounds.min.z>166||bounds.size.x>13||bounds.size.z>13)continue;
   for(int j=Max(1,FloorToInt((bounds.min.z+4)*8));j<=Min(nh-2,CeilToInt((bounds.max.z+4)*8));j++)
   for(int i=Max(1,FloorToInt((bounds.min.x+18)*8));i<=Min(nw-2,CeilToInt((bounds.max.x+18)*8));i++){
    float x=(i+.5f)/8-18,z=(j+.5f)/8-4;
    float y=SurfaceAt(x,z);
    if(y<bounds.min.y-.08f||y>bounds.max.y)continue;
    var origin=V(x,bounds.max.y+.1f,z);
    if(!rock.Raycast(new Ray(origin,Vector3.down),out var hit,origin.y-y))continue;
    if(!rock.Raycast(new Ray(V(x,bounds.min.y-.1f,z),Vector3.up),out var bottom,y-bounds.min.y+.18f))continue;
    contactSamples++;
    int k=j*nw+i;
    // Tall faces block more skylight near the snow than loose stones do.
    int reach=1+Clamp(FloorToInt((hit.point.y-y)*1.5f),0,5);
    for(int dz=Max(-j,-reach);dz<=Min(nh-1-j,reach);dz++)
    for(int dx=Max(-i,-reach);dx<=Min(nw-1-i,reach);dx++){
     int at=k+dz*nw+dx;
     // A flat footprint projects too far down steep snow banks.
     float rise=8*(SurfaceAt(x+dx*.125f,z+dz*.125f)-y);
     float r2=dx*dx+dz*dz+rise*rise;
     float visibility=reach==1?Min(255,105+55*r2):96+159*SmoothStep(0,1,Sqrt(r2)/(reach+.5f));
     near[at]=(byte)Min(near[at],visibility);
    }
   }
  }
  detail.SetPixelData(near,0);detail.Apply(true,true);
  snow.SetTexture("_NearShelter",detail);
  // Low wind-blown veils follow the terrain. No camera dependency.
  spindrift=new Material(Resources.Load<Shader>("Spindrift"));
  spindrift.SetTexture("_PassFloor",passFloor);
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
