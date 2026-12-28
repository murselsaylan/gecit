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
 float flank=Max(0,d-11);
 // Cornice above the western drop.
 if(z>378&&z<463)baseH-=3.2f*SmoothStep(0,1,(-x+PathX(z,true)-7)*.75f)*Sin((z-378)*PI/85);
 baseH=Lerp(.069f*z-.76f*Sin(PI*z/52)+.32f*Sin(x*.19f)+.19f*N(x*.25f,z*.25f),baseH,SmoothStep(0,1,(z-55)/64));
 return baseH+(Lerp(26,4,SmoothStep(0,1,(x+30)/60))*s*s)+flank*(N(x*.052f,z*.052f)*.62f+.26f*N(x*.15f,z*.15f)+(x>PathX(z,false)+11?.68f:x<PathX(z,true)-11?-1.65f:-.53f));
 }
 static Vector3 P(float x,float z,float up=0)=>V(x,H(x,z)+up,z);
 static bool Deep(Vector3 p)=>p.x>0&&Split(p.z)>.13f;
 static bool Ice(Vector3 p)=>p.z>235&&p.z<279&&p.x<0;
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
 void Rock(float x,float z,float w,float h,float lean=0,bool block=true){
 var g=Loft(new[]{V(w,-h*.55f,w*.84f),V(w,0,w*.77f),V(w*.81f,h*.65f,w*.68f),V(w*.53f,h,w*.6f),V(.01f,h*1.07f,.01f)},10,.29f);
 // Split each face into contiguous weathered strata, preserving edge positions.
 var detail=new Geo();int cuts=w>2?5:2;
 Vector3 Erode(Vector3 p){
 float seam=p.y+.37f*p.x-.19f*p.z;
 float f=N(p.x*1.4f+z,p.z+seam*.58f);
 float k=1+.20f*f+.09f*N(p.z*4+seam*2,p.x*4)+.04f*Sin(seam*7);
 return V(p.x*k,p.y+.19f*f*w,p.z*k);}
 for(int j=0;j<g.t.Count;j+=3){
 var u=g.v[g.t[j]];var v=g.v[g.t[j+1]];var c=g.v[g.t[j+2]];
 for(int a1=0;a1<=cuts;a1++)for(int a2=0;a2<=cuts-a1;a2++){
 int index=detail.v.Count;detail.Add(Erode(u+(v-u)*((float)a1/cuts)+(c-u)*((float)a2/cuts)));
 if(a1==0)continue;int old=index-(cuts-a1+2);
 detail.t.Add(old);detail.t.Add(index);detail.t.Add(old+1);
 if(a2>0){detail.t.Add(old);detail.t.Add(index-1);detail.t.Add(index);}
 }}
 var a=Show(transform,detail.Mesh(),stone,P(x,z),"Gnays");a.localEulerAngles=V(0,R.Range(-10,10),lean);
 if(block){blocks.Add(V(x,w*1.18f+.45f,z));a.gameObject.AddComponent<MeshCollider>();}}
 static float Ridge(float x,float z){
 float sum=0;for(float f=1;f<100;f*=2.13f)sum+=(.32f-Abs(N(x*f/660,z*f/660)))*720/f;
 return sum;}
 void World(){
 snow=Mat("fffaf0",1);stone=Mat("494750",2);fur=Mat("fff9e8",3);skin=Mat("e6dfcc");black=Mat("171118",5);bone=Mat("baa99b",6);cloth=Mat("273645");leather=Mat("352e2b");red=Mat("d45b24");metal=Mat("85939a");traceMat=Mat("92acc4");sky=Mat("ffffff",4);
 for(int tile=-1;tile<12;tile++){
 var g=new Geo();for(int j=0;j<=100;j++)for(int i=-160;i<=200;i++){
 float z=tile*100+j;int k=g.v.Count;g.Add(P(i,z),Ice(V(i,0,z))?1:0);
 if(i>-160&&j>0)g.Quad(k-362,k-1,k-361,k);}
 Show(transform,g.Mesh(),snow,Vector3.zero,"Firn");}
 for(int band=0;band<3;band++){
 var g=new Geo();for(int j=0;j<=76;j++)for(int i=0;i<=680;i++){
 float a=i*PI/340,r=320+band*1120+j*15,x=r*Cos(a),z=r*Sin(a)*1.95f+520;
 float y=-450+Min(1,j/28f)*(330+band*233+Ridge(x,z)*(1+band*.48f)+140*Sin(a*13+band));
 int k=g.v.Count;g.Add(V(x,y,z));if(i>0&&j>0)g.Quad(k-682,k-681,k-1,k);}
 Show(transform,g.Mesh(),Mat("fffaf4",7),Vector3.zero,"Masif").GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;}
 Rock(-9,57,3,11,13);Rock(-6,57,2,10,-9);Rock(11,89,4,5);
 for(int i=0;i<570;i++){float z=R.Range(-20,1140);bool left=i%3==0;float x=PathX(z,left)+(R.value<.5f?-1:1)*R.Range(left?12:9,46);float w=R.Range(.35f,5.7f);if(Dist(x,z)>w*1.6f+4&&Abs(x)>w+4)Rock(x,z,w,w*R.Range(.6f,2.8f),R.Range(-18,18));}
 for(int i=-1;i<=1;i+=2)Rock(i*12,820,7,32,i*10);
 for(int i=-6;i<=6;i++){float a=i*.225f;var b=Show(transform,Loft(new[]{V(.1f,-4,.1f),V(4.1f,-3,4),V(5.5f,0,5),V(5,3,5),V(.2f,4,.2f)},19,.22f).Mesh(true),stone,P(0,820,17)+V(13*Sin(a),14*Cos(a),0));b.localEulerAngles=V(12,19,-a*Rad2Deg);}
 Rock(PathX(416,true)-4,416,1.8f,4);Rock(8,1078,4,8);
 var dome=Oval(cam.transform,sky,Vector3.zero,7000,7000,7000,64);dome.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 var sun=Node("Güneş",transform,Vector3.zero).gameObject.AddComponent<Light>();sun.type=LightType.Directional;sun.transform.eulerAngles=V(39,58,0);sun.intensity=1.21f;sun.color=new Color(1,.94f,.83f);sun.shadows=LightShadows.Hard;sun.shadowBias=.15f;
 }
}




