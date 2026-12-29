using UnityEngine;
using System.IO;
using static UnityEngine.Mathf;
public partial class Pass{
 readonly Mesh[] granite=new Mesh[5];
 static float Gorge(float z)=>SmoothStep(0,1,(z-6)/16)*SmoothStep(0,1,(168-z)/34);
 static float Lip(float z)=>Min(PathX(z,true)-3.6f,-5.9f+1.55f*Sin(z*.146f)+.86f*Sin(z*.34f)+1.1f*N(.12f*z,56));
 static float Wall(float z)=>Max(PathX(z,false)+4.85f,7.4f+2.1f*Sin(z*.136f)+1.1f*Sin(z*.307f)+4*Bell((z-48)/8));
 static float Cut(float x,float z){
 if(z<6||z>168)return 0;
 float bank=Max(0,x-Wall(z)+1.25f);
 float edge=Max(0,Lip(z)-x);
 float cliff=Min(edge*.28f,1)*Min(76,edge*4.8f)*(1+.21f*N(x*.17f,z*.18f));
 float buttress=Min(24,bank*1.32f)*(1+.55f*N(x*.11f,z*.14f));
 float cornice=.78f*Bell((x-Lip(z)-.65f)/1.34f)+.39f*Bell((x-Wall(z)+1.5f)/1.63f);
 return Gorge(z)*(buttress-cliff+cornice)*SmoothStep(0,1,(Dist(x,z)-1.7f)/2);
 }
 static float FirnPoint(float x,float z){
 float edge=Min(Min(x+15,18-x),Min(z,200-z));
 float amount=SmoothStep(0,1,edge*.6f);
 float floor=BaseSnow(x,z);
 float curl=N(x*.47f,z*.42f);
 float flute=Abs(N(x*.83f,z*2.76f+.73f*curl));
 float lip=.088f*flute+.17f*curl+.037f*N(x*2.4f,z*3.4f);
 return Lerp(floor,H(x,z)+lip*SmoothStep(0,1,Dist(x,z)/2),amount);
 }
 Texture2D passFloor;
 float[] passElevations;
 float SurfaceAt(float x,float z){
  float u=(x+15)*4,v=z*4;
  int i=FloorToInt(u),j=FloorToInt(v);
  if(i<0||j<0||i>=132||j>=800)return SnowHeight(x,z);
  int k=i+133*j;u-=i;v-=j;
  var h=passElevations;
  return u+v<=1?h[k]*(1-u-v)+u*h[k+1]+v*h[k+133]:
   h[k+134]*(u+v-1)+(1-u)*h[k+133]+(1-v)*h[k+1];
 }
 void DenseSnow(){
 passElevations=new float[133*801];
 const int width=133;
 for(int tile=0;tile<8;tile++){
 var face=new Geo();
 for(int j=0;j<=100;j++)for(int i=0;i<width;i++){
 float x=-15+i*.25f,z=tile*25+j*.25f;
 int k=face.v.Count;
 float y=FirnPoint(x,z);
 passElevations[(100*tile+j)*width+i]=y;
 face.Add(V(x,y,z));
 if(i*j>0)face.Quad(k-width-1,k-1,k-width,k);}
 Show(transform,face.Mesh(),snow,Vector3.zero,"Rüzgâr kabuğu");}
 passFloor=new Texture2D(width,801,TextureFormat.RFloat,false,true){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
 passFloor.SetPixelData(passElevations,0);passFloor.Apply(false,true);
 stone.SetTexture("_PassFloor",passFloor);
 }
 void ReadGranite(){
 using var reader=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Granite").bytes));
 Vector3 Point()=>V(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
 for(int i=0;i<granite.Length;i++){
 int n=reader.ReadInt32(),count=reader.ReadInt32();
 var vs=new Vector3[n];var normals=new Vector3[n];var triangles=new int[count];
 for(int j=0;j<n;j++)vs[j]=Point();
 for(int j=0;j<n;j++)normals[j]=Point();
 for(int j=0;j<count;j++)triangles[j]=reader.ReadUInt16();
 if(i<2)for(int j=0;j<n;j++){
 var pt=vs[j];
 pt.y*=1+.15f*Sin(8*pt.x+.9f*i)+.14f*N(pt.x*9,pt.z*3);
 pt.z+=.084f*Sin(pt.x*6+pt.y*3);
 vs[j]=pt;}
 granite[i]=new Mesh{name="Granit "+i,vertices=vs,normals=normals,triangles=triangles};}
 }
 Transform Slab(int index,Vector3 p,Vector3 size,float angle,bool solid=false){
 var s=Show(transform,granite[index],stone,p,"Geçit");
 s.localScale=size;s.localEulerAngles=V(0,angle,0);
 if(solid)s.gameObject.AddComponent<MeshCollider>().sharedMesh=granite[index];
 return s;
 }
 void Narrows(){
 // Overlapped buttresses on the uphill side, with breaks above the scree.
 for(int j=0;j<13;j++){
 float z=14+j*12.2f;
 float w=Wall(z),h=13+6*Sin(1.82f*j)+6*Gorge(z);
 Slab(j%2,P(0,z)+V(w+5,-3.9f,0),V(20+3*Sin(j),h,9.4f),-90+8*Sin(j*4),true);
 Slab(1-j%2,P(0,z)+V(w+14,1,0),V(30,h*1.59f,16),-90+9*Cos(j),true);
 }
 // Broken talus benches below the first overhang, seated into the bank.
 for(int layer=0;layer<6;layer++){
 float z=5.6f+layer*1.83f;
 float x=Wall(z)+1.28f+.57f*Sin(layer*4.8f);
 float h=5.15f+1.02f*Cos(layer*2.7f)+2.45f*Bell((z-8.3f)*.59f);
 var foot=V(x,Min(SurfaceAt(x-2.1f,z),SurfaceAt(x,z))-h*.38f,z);
 Slab(2+layer%3,foot,V(4.2f+.71f*Cos(layer),h,3.85f),layer*73+17,true);
 }
 // Continuous bedrock across the void. Both ends taper into the distant terrain.
 var bed=new Geo();
 var relief=Resources.Load<TextAsset>("Relief").bytes;
 for(int i=0;i<=224;i++){
 float z=i*1.2f-54;
 int sample=4*(625+1280*(675+i));
 float altitude=(short)(relief[sample]+relief[sample+1]*256)/16f;
 float peak=26+altitude*.118f+6*N(z*.091f,55);
 float ledge=-46+8*Sin(.104f*z)+13*N(z*.045f,73);
 for(int k=0;k<=94;k++){
 float u=k/94f;
 float y=Lerp(-123,peak,u);
 float line=z+.23f*y;
 float cut=10*N(.083f*line,.021f*y)+4*N(.23f*line,.13f*y)+1.6f*N(z*.66f,y*.86f);
 float retreats=19*SmoothStep(0,1,(u-.81f)*5);
 int t=bed.v.Count;
 bed.Add(V(ledge+cut-retreats,y,z));
 if(i>0&&k>0)bed.Quad(t-96,t-95,t-1,t);
 }}
 Show(transform,bed.Mesh(),stone,Vector3.zero,"Karşı sırt");
 var rng=new System.Random(77);
 float Unit()=>(float)rng.NextDouble();
 for(int i=0;i<51;i++){
 float z=12+Unit()*148;
 float x=i%4==0?Lip(z)+1.15f:Wall(z)-1.42f;
 if(z>38&&z<60||Dist(x,z)<3.1f||z>126&&x<0)continue;
 float size=.62f+Unit()*2.37f;
 Slab(2+i%3,P(x,z,-size*.41f),V(size,size*(.53f+Unit()*.57f),size*1.21f),360*Unit(),true);
 blocks.Add(V(x,size*.52f+.22f,z));}
 IceShelves();
 Debug.Log("Granite loaded "+granite.Length+" sections 150m");
 }
}
