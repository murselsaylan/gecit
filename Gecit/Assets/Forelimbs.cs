using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 // Flexible forelimbs extend beneath the mantle only in the fast part of a charge.
 sealed class Reach {
 public Mesh mesh;
 public Renderer surface;
 public const int tufts=440;
 public Vector3[] centers=new Vector3[17];
 public Transform root;
 public Vector3[] vertices=new Vector3[12*17+tufts*12];
 public Vector3 pivot;
 public float weight;
 public bool planted;
 }
 Reach NewReach(Bird b){
 var limb=new Reach();
 var g=new Geo();
 for(int k=0;k<=16;k++)for(int j=0;j<12;j++){
 int a=k*12+j,h=k*12+(j+1)%12;
 g.Add(Vector3.zero,.15f,.53f);
 if(k>0)g.Quad(a-12,a,h-12,h);}
 for(int n=0;n<Reach.tufts;n++)for(int i=0;i<=5;i++){
 int a=g.v.Count;float u=i/5f,seed=Repeat(n*.618034f,1);
 g.Add(Vector3.zero,u,seed);g.Add(Vector3.zero,u,seed);
 if(i>0)g.Quad(a-2,a-1,a,a+1);}
 limb.mesh=g.Mesh();limb.mesh.MarkDynamic();
 limb.root=Show(b.root,limb.mesh,fur,Vector3.zero,"Ön uzuv");
 limb.surface=limb.root.GetComponent<Renderer>();return limb;
 }
 void ReachSnow(Bird b,Motion motion,float dt,float flight){
 for(int j=0;j<2;j++){
 var arm=motion.fore[j];
 if(arm==null&&flight<=0)continue;
 if(arm==null)arm=motion.fore[j]=NewReach(b);
 float side=j*2-1;
 arm.weight=MoveTowards(arm.weight,b.state==4?flight:0,dt*7);
 bool moving=arm.weight>.01f;
 if(arm.root.gameObject.activeSelf!=moving)arm.root.gameObject.SetActive(moving);
 if(!moving){arm.planted=false;continue;}
 var root=b.root;
 float u=Repeat((motion.cycle+j)*.5f,1);
 var start=root.InverseTransformPoint(b.arms.TransformPoint(V(.406f*side,-.33f,0)));
 var handPoint=root.TransformPoint(V(side*.69f,0,.74f+1.17f*Sin(u*2*PI)));
 handPoint.y=SnowHeight(handPoint.x,handPoint.z)+.055f;
 if(u<.19f){
 if(!arm.planted){arm.pivot=handPoint;Kick(handPoint,.77f,root.forward);arm.planted=true;}
 handPoint=arm.pivot;}
 else{arm.planted=false;handPoint.y+=.58f*Sin(PI*(u-.19f)/.81f);}
 var end=Vector3.Lerp(start-Vector3.up*.23f,root.InverseTransformPoint(handPoint),arm.weight);
 var elbow=(start+end)*.5f+V(.55f*side,.05f,-.68f)*arm.weight;
 for(int k=0;k<=16;k++){
 float a=k/16f;
 var point=Vector3.Lerp(Vector3.Lerp(start,elbow,a),Vector3.Lerp(elbow,end,a),a);
 arm.centers[k]=point;
 var dir=Vector3.Lerp(elbow-start,end-elbow,a).normalized;
 var tangent=Vector3.Cross(dir,Vector3.right).normalized;
 var cross=Vector3.Cross(dir,tangent);
 float radius=(.113f-.072f*a+.026f*Bell((a-.5f)*10)+.027f*Bell((a-.88f)*15))*Min(1,(1-a)*10)*arm.weight;
 for(int n=0;n<12;n++){
 float angle=n*PI/6;
 arm.vertices[12*k+n]=point+radius*(tangent*Cos(angle)+cross*Sin(angle));}}
 for(int n=0;n<Reach.tufts;n++){
 int row=n%16;float seed=Repeat(n*.618034f,1);
 int ring=(n/16+row*7)%12;
 var a=arm.vertices[row*12+ring];
 var normal=(a-arm.centers[row]).normalized;
 var right=Vector3.Cross(normal,Vector3.up).normalized;
 for(int k=0;k<=5;k++){
 float tip=k/5f;
 int index=204+n*12+k*2;
 var v=a+arm.weight*tip*(normal*(.087f+.05f*seed)-Vector3.up*(.25f+.52f*seed)+right*(.12f*seed-.06f));
 var w=arm.weight*right*(1-tip*tip)*(.012f+.017f*seed);
 arm.vertices[index]=v-w;arm.vertices[index+1]=v+w;}}
 arm.mesh.vertices=arm.vertices;arm.mesh.RecalculateBounds();arm.mesh.RecalculateNormals();
 }}
}
