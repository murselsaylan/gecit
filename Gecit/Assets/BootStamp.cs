using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 const int Rows=23;
 Material imprint;
 readonly Vector3[] treadPoints=new Vector3[Rows*5];
 Transform NewTread(){
 var mesh=new Mesh();mesh.MarkDynamic();mesh.vertices=treadPoints;
 int[] tris=new int[(Rows-1)*24];int k=0;
 for(int i=0;i<Rows-1;i++)for(int j=0;j<4;j++){
 int a=i*5+j;
 tris[k++]=a;tris[k++]=a+5;tris[k++]=a+1;
 tris[k++]=a+1;tris[k++]=a+5;tris[k++]=a+6;}
 mesh.triangles=tris;
 if(!imprint)imprint=new Material(Resources.Load<Shader>("Imprint"));
 var uv=new Vector2[Rows*5];
 for(int i=0;i<uv.Length;i++)uv[i]=new Vector2((i%5-2)*.5f,(i/5)/(Rows-1f));
 mesh.uv=uv;
 var mark=Show(transform,mesh,imprint,V(0,-300,0),"Taban");
 mark.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 return mark;}
 void Stamp(){
 var a=marks[foot++%marks.Length];
 float side=foot%2==0?1:-1;
 var turn=Quaternion.Euler(0,yaw+side*(6+5*Sin(foot*17)),0);
 var q=pos+turn*V(side*.115f,0,0);
 var toe=turn*Vector3.forward;
 bootRims[foot%8]=new Vector4(q.x,q.z,toe.x,toe.z);Shader.SetGlobalVectorArray("_BootRims",bootRims);
 LogStep();PlaceTread(a,q,turn,side);}
 void PlaceTread(Transform a,Vector3 q,Quaternion turn,float side=1){
 a.position=q;
 for(int i=0;i<Rows;i++){
 float u=i/(Rows-1f);
 float w=(.072f+.013f*Sin(5*u-2)-.019f*Bell((u-.39f)*9))*Sqrt(1-Pow(Abs(2*u-1),6));
 for(int j=0;j<5;j++){
 var p=q+turn*V((j-2)*.5f*w+side*.008f*Sin(u*6),0,(u-.5f)*.338f);
 p.y=SnowHeight(p.x,p.z)+.004f+(Abs(j-2)==2?.009f:i%3==1?.005f:0);
 treadPoints[5*i+j]=p-q;}}
 var mesh=a.GetComponent<MeshFilter>().sharedMesh;
 mesh.vertices=treadPoints;mesh.RecalculateNormals();mesh.RecalculateBounds();}
}
