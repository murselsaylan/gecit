using UnityEngine;
using System.IO;
using static UnityEngine.Mathf;
using R=UnityEngine.Random;
public partial class Pass {
 readonly Mesh[] crags=new Mesh[8];
 Vector3 summit;
 void MountainRange(){
  using(var input=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Crags").bytes))){
   for(int j=0;j<crags.Length;j++){
    var points=new Vector3[input.ReadInt32()];var tris=new int[input.ReadInt32()];
    for(int i=0;i<points.Length;i++)points[i]=V(input.ReadSingle(),input.ReadSingle(),input.ReadSingle());
    for(int i=0;i<tris.Length;i++)tris[i]=input.ReadInt32();
    // Same spatial field for both LODs, to break the straight edges of the scan bounds.
    for(int i=0;i<points.Length;i++){
     var a=points[i];float f=j/2;
     float band=N(a.x*1.43f+a.y*.91f+f*7,a.z*1.57f+a.y*.63f);
     float chip=N(4*a.z+2*a.x+f,5*a.y-a.x);
     float rim=1-.31f*SmoothStep(0,1,(a.y+.21f)/1.24f)+band*.34f+chip*.114f;
     points[i]=V(a.x*rim+.113f*a.y,a.y+.094f*band+.046f*chip,a.z*rim);
    }
    Mesh m=crags[j]=new Mesh{name="Granit "+j,vertices=points,triangles=tris};
    m.RecalculateNormals();m.RecalculateBounds();
    if(j%2==0)closeCrag[j/2]=SplitCrag(m,j/2);
   }
  }
  var relief=Resources.Load<TextAsset>("Relief").bytes;
  var material=Landscape(7);
  const int side=1280;
  float Height(int i,int j){
   int k=4*(Clamp(i,0,side-1)+side*Clamp(j,0,side-1));return (short)(relief[k]+256*relief[k+1])/16f;
  }
  // Shared central differences across the patch boundaries preserve continuous ridge lighting.
  for(int z=0;z<side-1;z+=160)for(int x=0;x<side-1;x+=160){
   int w=Min(161,side-x),h=Min(161,side-z);
   var pts=new Vector3[w*h];var normals=new Vector3[w*h];var uv=new Vector2[w*h];var tri=new int[6*(w-1)*(h-1)];
   int index=0;
   for(int j=0;j<h;j++)for(int i=0;i<w;i++){
    int u=x+i,v=z+j,k=j*w+i,t=4*(u+v*side);
    pts[k]=V((u-804)*8,Height(u,v),(780-v)*8+510);

    if(u==625&&v==879)summit=pts[k];
    normals[k]=V(Height(u-1,v)-Height(u+1,v),16,Height(u,v+1)-Height(u,v-1)).normalized;
    uv[k]=new Vector2(relief[t+2]/255f,relief[t+3]/255f);
    if(i*j==0)continue;
    tri[index++]=k-w-1;tri[index++]=k-w;tri[index++]=k-1;
    tri[index++]=k-1;tri[index++]=k-w;tri[index++]=k;
   }
   var m=new Mesh{vertices=pts,normals=normals,uv=uv,triangles=tri};
   var part=Show(transform,m,material,Vector3.zero,"Alp masifi");
   part.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  }
 }
 void Rock(float x,float z,float w,float h,float lean=0,bool block=true){
  int shape=R.Range(0,4)*2;
  var parent=Node("Gnays",transform,P(x,z));
  parent.localEulerAngles=V(R.Range(-7,7),R.Range(-38,38),lean);
  // Pin the base below the local surface even on scree slopes.
  parent.localScale=V(w*1.02f,h*.755f,w*R.Range(.81f,1.04f));
  if(z>10&&z<162&&(x<Lip(z)+w*.9f||x>Wall(z)+1.5f&&Abs(z-47)>1)){Destroy(parent.gameObject);return;}
  if(z>10&&z<162&&Abs(z-47)>1&&Abs(x)<26){
   parent.localEulerAngles=V(0,parent.localEulerAngles.y,0);
   parent.localScale=V(w*2.06f,h*1.28f,w*2.06f);
   if(x<0 && h<w){
    float height=parent.localScale.y;
    float top=SurfaceAt(x,z);
    float edge=SurfaceAt(x-.7f*w,z);
    parent.localPosition+=Vector3.down*(.16f*height+Clamp(.45f*(top-edge),0,.22f*height));
   }
   var form=Show(parent,granite[2+shape/2%3],stone,V(0,-.34f,0));
   if(block){blocks.Add(V(x,w*1.18f+.45f,z));form.gameObject.AddComponent<MeshCollider>().sharedMesh=granite[2+shape/2%3];}
   return;}
  var center=V(0,.33f,0);
  var near=Show(parent,closeCrag[shape/2],stone,center);
  var fine=Show(parent,crags[shape],stone,center);
  var coarse=Show(parent,crags[shape+1],stone,center);
  var lod=parent.gameObject.AddComponent<LODGroup>();
  lod.SetLODs(new[]{new LOD(.24f,new Renderer[]{near.GetComponent<Renderer>()}),new LOD(.073f,new Renderer[]{fine.GetComponent<Renderer>()}),new LOD(.002f,new Renderer[]{coarse.GetComponent<Renderer>()})});
  lod.RecalculateBounds();
  if(block){blocks.Add(V(x,w*1.18f+.45f,z));coarse.gameObject.AddComponent<MeshCollider>().sharedMesh=crags[shape+1];}
 }
}
