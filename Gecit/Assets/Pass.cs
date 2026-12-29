using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using R=UnityEngine.Random;
public partial class Pass:MonoBehaviour {
 [System.Serializable] public class Profile{public float[] weights;}
 [System.Serializable] public class Settings{public float walk,run,inspect,memory,sway,lens; public Profile[] profiles;}
 Settings cfg;
 static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
 static float N(float x,float z)=>PerlinNoise(x+123.52f,z+72.2f)-.5f;
 static float Split(float z)=>Pow(Max(0,Sin(PI*Clamp01((z-115)/600))),1.45f);
 public static float PathX(float z,bool left)=>Split(z)*(left?-43:86+18*Sin(z*.038f))+14*Sin(z*.015f)*Split(z);
 static float Dist(float x,float z)=>Min(Abs(x-PathX(z,true)),Abs(x-PathX(z,false)));
 public static float H(float x,float z){
 float d=Dist(x,z),s=Split(z);
 float baseH=.084f*z+1.65f*Sin(z*.043f)+1.2f*Sin(x*.16f+z*.025f)+.54f*N(x*.22f,z*.22f)+.14f*N(x*.72f,z*.72f);
 float flank=Max(0,d-11+3.4f*Sin(.083f*z)+1.3f*Sin(.27f*z));
 baseH+=.18f*N(x*.58f,z*.37f);
 // Cornice above the western drop.
 if(z>378&&z<463)baseH-=3.2f*SmoothStep(0,1,(-x+PathX(z,true)-7)*.75f)*Sin((z-378)*PI/85);
 baseH=Lerp(.069f*z-.76f*Sin(PI*z/52)+.32f*Sin(x*.19f)+.19f*N(x*.25f,z*.25f),baseH,SmoothStep(0,1,(z-55)/64));
 baseH+=.44f*N(x*.13f,z*.09f)+.17f*N(x*.25f,z*.45f)+.44f*Sin(z*.29f+x*.14f)*SmoothStep(0,1,(d-3)/9);
 baseH+=SmoothStep(0,1,(d-2)/7)*(.9f*N(x*.081f,z*.065f)+.27f*Sin(x*.65f+z*.218f));
 baseH+=.31f*N(x*.34f+z*.11f,z*.17f)+.14f*N(x*.4f,z*.76f)*SmoothStep(0,1,d/4);
 if(z>578&&z<622)baseH=Lerp(baseH,50.4f+.015f*N(x,z),SmoothStep(0,1,Min(z-578,622-z)/10));
 float flankSlope=x>PathX(z,false)+11?.53f:x<PathX(z,true)-11?-1.65f:-.53f;
 // Ease the abrupt sign change under the first outcrop across several snow cells.
 if(z>0&&z<34&&Abs(x-11)<2.5f){
 float transition=SmoothStep(0,1,z/5)*SmoothStep(0,1,(34-z)/10);
 float u=(x-11+.35f*N(z*.63f,x*.47f))/4+.5f;
 flankSlope=Lerp(flankSlope,SmoothStep(-.53f,.53f,u),transition);
 }
 return baseH+Cut(x,z)+(Lerp(26,4,SmoothStep(0,1,(x+30)/60))*s*s)+flank*(N(x*.022f,z*.022f)*.37f+.10f*N(x*.059f,z*.059f)+flankSlope);
 }
 // Same diagonal and barycentric weights as the rendered snow triangles.
 static float SnowHeight(float x,float z){
 if(x>-15&&x<18&&z>0&&z<200)return FirnPoint(x,z);
 return BaseSnow(x,z);}
 static float BaseSnow(float x,float z){
 int i=FloorToInt(x),j=FloorToInt(z);float u=x-i,v=z-j;
 float east=H(i+1,j),north=H(i,j+1);
 return u+v<=1?H(i,j)*(1-u-v)+east*u+north*v:
 H(i+1,j+1)*(u+v-1)+north*(1-u)+east*(1-v);}
 static Vector3 P(float x,float z,float up=0)=>V(x,H(x,z)+up,z);
 static bool Deep(Vector3 p)=>p.x>0&&Split(p.z)>.13f;
 static bool Ice(Vector3 p)=>Lake(p)||p.z>235&&p.z<279&&p.x<0;
 Material snow,stone,fur,skin,black,bone,cloth,leather,red,sky,traceMat,metal;
 Material Mat(string hex,float mode=0){
 ColorUtility.TryParseHtmlString("#"+hex,out var c);var m=new Material(Resources.Load<Shader>("Alpine"));m.SetColor("_BaseColor",c);m.SetFloat("_Mode",mode);return m;}
 class Geo{
 public List<Vector3> v=new();public List<int> t=new();public List<Vector2> uv=new();
 public void Add(Vector3 p,float a=0,float b=0){v.Add(p);uv.Add(new Vector2(a,b));}
 public void Quad(int a,int b,int c,int d){t.Add(a);t.Add(b);t.Add(c);t.Add(c);t.Add(b);t.Add(d);}
 public Mesh Mesh(bool flat=false){
 var m=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
 if(flat){var g=new Geo();foreach(int i in t){g.Add(v[i],uv[i].x,uv[i].y);g.t.Add(g.t.Count);}return g.Mesh();}
 m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(t,0);m.RecalculateNormals();m.RecalculateBounds();return m;}
 }
 static Transform Node(string name,Transform par,Vector3 p){var a=new GameObject(name).transform;a.SetParent(par,false);a.localPosition=p;return a;}
 static Transform Show(Transform par,Mesh mesh,Material m,Vector3 p,string name="Form"){
 var a=Node(name,par,p);a.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;a.gameObject.AddComponent<MeshRenderer>().sharedMaterial=m;return a;}
 static Geo Loft(Vector3[] rings,int sides=20,float rough=0){
 var g=new Geo();foreach(var r in rings){
 int start=g.v.Count;
 for(int j=0;j<sides;j++){float a=2*PI*j/sides,k=1+rough*R.Range(-1f,1f);
 g.Add(V(r.x*Cos(a)*k,r.y+rough*r.x*R.Range(-.25f,.25f),r.z*Sin(a)*k));
 int i=start+j,h=start+(j+1)%sides;if(start>0)g.Quad(i-sides,i,h-sides,h);}
 }return g;}
 static Transform Oval(Transform parent,Material m,Vector3 pos,float x,float y,float z,int n=16){
 var rings=new Vector3[11];for(int j=0;j<=10;j++){float a=j*PI/10;rings[j]=V(x*Sin(a),-y*Cos(a),z*Sin(a));}
 return Show(parent,Loft(rings,n).Mesh(),m,pos);}
 List<Vector3> blocks=new();
 void World(){
 snow=Landscape(1);stone=Landscape(2);fur=Mat("fff9e8",3);skin=Mat("e6dfcc");black=Mat("171118",5);bone=Mat("baa99b",6);cloth=Mat("273645");leather=Mat("352e2b");red=Mat("d45b24");metal=Mat("85939a");traceMat=Mat("92acc4");sky=Landscape(4);
 for(int tile=-1;tile<12;tile++){
 var g=new Geo();for(int j=0;j<=100;j++)for(int i=-160;i<=200;i++){
 float z=tile*100+j;int k=g.v.Count;g.Add(P(i,z),Ice(V(i,0,z))?1:0);
 if(tile>=0&&tile<=1&&i>-15&&i<=18)continue;
 if(i>-160&&j>0)g.Quad(k-362,k-1,k-361,k);}
 Show(transform,g.Mesh(),snow,Vector3.zero,"Firn");}
 DenseSnow();
 ReadGranite(); MountainRange(); Rock(-10,57,4.25f,4.3f,16);Rock(-6.85f,55.8f,2.26f,2.03f,13);Rock(11,89,4,5);
 for(int i=0;i<570;i++){float z=R.Range(-20,1140);bool left=i%3==0;float x=PathX(z,left)+(R.value<.5f?-1:1)*R.Range(left?12:9,46);float w=R.Range(.35f,5.7f);if(Dist(x,z)>w*1.6f+4&&Abs(x)>w+4)Rock(x,z,w,w*R.Range(.6f,2.8f),R.Range(-18,18));}
 for(int i=-1;i<=1;i+=2)Rock(i*12,820,7,32,i*10);
 NaturalSpan();
 var savedStones=R.state;
 for(int j=0;j<124;j++){
  float z=R.Range(4,1110),side=j%2==0?1:-1;
  float x=PathX(z,j%3==0)+side*(6+R.Range(0,4));
  if(Dist(x,z)<5||Abs(z-820)<20||Abs(z-57)<8)continue;
  float w=R.Range(.36f,1.45f);
  Rock(x,z,w,w*R.Range(.51f,1.23f),R.Range(-17,17));
 }
 R.state=savedStones;
 Rock(PathX(416,true)-4,416,1.8f,4);Rock(8,1078,4,8);
 Outcrops();Narrows();SurfaceDetail();
 var dome=Oval(cam.transform,sky,Vector3.zero,7000,7000,7000,64);skyShell=dome;dome.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 var sun=Node("Güneş",transform,Vector3.zero).gameObject.AddComponent<Light>();sun.type=LightType.Directional;sun.transform.eulerAngles=V(26,-53,0);keyDirection=-sun.transform.forward;sun.intensity=1.19f;sun.color=new Color(1,.94f,.83f);sun.shadows=LightShadows.Soft;sun.shadowBias=.061f;sun.shadowNormalBias=.135f;
 }
}
