using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public partial class Pass {
 readonly Mesh[] closeCrag=new Mesh[4];
 // Shared edge midpoints preserve seams across adjacent triangles.
 Mesh SplitCrag(Mesh source,int seed){
 var pts=new List<Vector3>(source.vertices);
 var tris=source.triangles;
 var edges=new Dictionary<ulong,int>();
 var faces=new List<int>(tris.Length*4);
 int Mid(int i,int j){
 ulong key=((ulong)(uint)Min(i,j)<<32)|(uint)Max(i,j);
 if(edges.TryGetValue(key,out var index))return index;
 index=pts.Count;edges[key]=index;pts.Add((pts[i]+pts[j])*.5f);return index;
 }
 for(int i=0;i<tris.Length;i+=3){
 int a=tris[i],b=tris[i+1],c=tris[i+2],x=Mid(a,b),y=Mid(b,c),z=Mid(c,a);
 faces.AddRange(new[]{a,x,z,x,b,y,y,c,z,x,y,z});}
 var mesh=new Mesh{name="Gnays damar "+seed,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
 mesh.SetVertices(pts);mesh.SetTriangles(faces,0);mesh.RecalculateNormals();
 var norms=mesh.normals;
 for(int i=0;i<pts.Count;i++){
 var p=pts[i];float u=p.x+.64f*p.z+seed*3.72f;
 float bed=p.y+.31f*p.x-.2f*p.z+.032f*N(u*4,p.y*7);
 float cleft=Abs(Sin(14*bed+1.6f*N(p.z*2,p.x*2)));
 float depth=.021f*N(u*7,p.y*9)+.011f*N(p.z*26,p.x*26)-.014f*Bell(5*cleft);
 pts[i]=p+norms[i]*(depth+.051f*N(u*1.72f,p.y*2.6f)-.037f*Bell(cleft*2.2f));
 }
 mesh.SetVertices(pts);mesh.RecalculateNormals();mesh.RecalculateBounds();
 return mesh;
 }
}
