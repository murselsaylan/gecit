using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 static bool Lake(Vector3 p)=>p.z>=585&&p.z<615&&Dist(p.x,p.z)<13;
 void IceTunnel(){
 var g=new Geo();
 for(int j=0;j<=112;j++)for(int i=0;i<=64;i++){
 float a=i*PI/64,z=901+j*.42f;
 float r=1.4f*N(i*.1f,z*.28f)+.46f*N(i*.51f,z*.62f)+.68f*Sin(.31f*z+2*a);
 float x=Cos(a)*(14.8f+r),y=Sin(a)*(8+r*1.7f)-.58f;
 int k=g.v.Count;g.Add(P(x,z,y),1);
 if(i*j>0){g.Quad(k-66,k-65,k-1,k);}}
 Show(transform,g.Mesh(),snow,Vector3.zero,"Buz galerisi");
 var zone=Node("Buz yankısı",transform,P(0,925,3)).gameObject.AddComponent<AudioReverbZone>();
 zone.minDistance=13;zone.maxDistance=27;zone.reverbPreset=AudioReverbPreset.Cave;
 for(int i=0;i<74;i++){
 var root=g.v[(i*37%109+2)*65+16+i*13%33];
 var spike=Loft(new[]{V(.004f,-1.2f-.7f*Cos(i),.005f),V(.12f,-.29f,.13f),V(.19f,.36f,.24f)},9,.13f);
 for(int j=0;j<spike.uv.Count;j++)spike.uv[j]=Vector2.right;
 Show(transform,spike.Mesh(),snow,root);}
 }
}
