using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass {
 void IceShelves(){
 var glaze=Landscape(8);var ice=new Geo();var shelf=new Geo();
 var random=new System.Random(814);
 float Unit()=>(float)random.NextDouble();
 foreach(float center in new[]{18f,32f,68f,92f,112f,141f}){
 int start=shelf.v.Count;
 for(int i=0;i<=64;i++){
 float z=center+(i-32)*.135f;
 float f=Sin(PI*i/64);
 float x=Wall(z)+1.25f;
 float h=SnowHeight(x,z);
 float ridge=N(z*1.18f,1.43f);
 float width=f*(1.69f+1.36f*ridge+.52f*N(5*z,0));
 float top=h+f*(.52f+.38f*N(z,11)+.16f*N(z*3.6f,13));
 var lip=V(x-width,top-f*(.22f+.23f*ridge),z);
 shelf.Add(V(x+1.47f,h-.26f,z));
 shelf.Add(V(x-width*.55f,top,z));
 float drip=Abs(N(z*2.6f,17))+.48f*Abs(N(z*6,8));
 float depth=f*(.085f+.43f*drip);
 shelf.Add(lip,.08f);
 var rim=lip+V(.09f,-depth,0);
 shelf.Add(rim,.32f+drip*.45f);
 // Scalloped underside recedes into the bank, with less skylight at the seam.
 var bank=V(x+.6f,h-.42f,z);
 for(int row=1;row<=5;row++){
 float u=row*.2f;
 var p=Vector3.Lerp(rim,bank,u);
 p.y+=f*Sin(PI*u)*(.11f+.36f*N(z*2.8f,u*3)+.17f*N(z*6,u*5));
 shelf.Add(p,.45f+.53f*u);
 }
 if(i>0)for(int j=0;j<8;j++){int t=start+i*9+j;shelf.Quad(t-9,t-8,t,t+1);}
 if(f<.31f||Unit()<.47f+ridge*.4f)continue;
 float radius=.016f+.073f*Unit(),length=f*(.12f+1.24f*Unit()*Unit());
 var root=rim+V(.012f,.046f,0);
 int k=ice.v.Count;
 for(int j=0;j<=12;j++){
 float u=j/12f;
 float r=radius*Pow(1-u,.74f)*(.98f+.07f*Sin(z*48+u*31))+.001f;
 for(int b=0;b<10;b++){
 float a=b*PI*.2f;
 ice.Add(root+V(r*Cos(a)-u*.065f,-length*u,r*Sin(a)+.019f*u*u),u);
 if(j>0){int t=k+10*j+b,n=k+10*j+(b+1)%10;ice.Quad(t-10,n-10,t,n);}}}
 }
 }
 Show(transform,shelf.Mesh(),Landscape(9),Vector3.zero,"Rüzgâr kornişi");
 Show(transform,ice.Mesh(),glaze,Vector3.zero,"Donmuş akış");
 // Branching seams on the frozen lake. Project onto the same triangles as the surface.
 var seams=new Geo();
 for(int i=0;i<36;i++){
 float x=Unit()*24-12,z=585+Unit()*27,a=Unit()*2*PI;
 for(int j=0;j<23;j++){
 a+=(Unit()-.5f)*1.16f;x+=Cos(a)*.28f;z+=Sin(a)*.28f;
 float w=.003f+.021f*(1-j/23f)*Unit();
 int k=seams.v.Count;
 for(int s=-1;s<=1;s+=2){
 float u=x+s*w*Sin(a),v=z-s*w*Cos(a);
 seams.Add(V(u,SnowHeight(u,v)+.006f,v));}
 if(j>0)seams.Quad(k-2,k-1,k,k+1);}
 }
 var cracks=Show(transform,seams.Mesh(),Mat("476679"),Vector3.zero,"Kılcal buz çatlakları");
 cracks.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 Debug.Log("ICE "+ice.v.Count+" shelf "+shelf.v.Count);
 }
}
