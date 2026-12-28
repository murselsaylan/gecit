using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 static readonly int airId=Shader.PropertyToID("_Air");
 readonly Vector4[] puffs=new Vector4[12],launch=new Vector4[12],feet=new Vector4[4];
 int puffIndex;Material powder;
 Vector3 AirDirection=>V(1-2*SmoothStep(0,1,reverseUntil-clock),0,.14f+.085f*Sin(clock*.61f));
 float Exposure(Vector3 center,Vector3 dir){
  Vector3 ray=-dir.normalized*11;
  float clear=0;
  for(int j=0;j<3;j++){
   var start=center+Vector3.up*(.67f+j*.98f);
   if(Visible(start,start+ray))clear+=1/3f;
  }
  return Lerp(.14f,1,clear);
 }
 void WindResponse(Bird b,Motion m,float dt){
  var air=AirDirection;
  if(clock>=m.sampleAt){
   m.shelter=Exposure(b.root.position,air);
   m.sampleAt=clock+.17f;
  }
  float ripple=Sin(clock*3.46f-b.root.position.x*.37f+b.root.position.z*.22f);
  var force=air*(.33f+.75f*gust)*m.shelter*(1+.17f*ripple);
  m.air=Vector3.Lerp(m.air,force,Ease(dt,.14f));
  m.brace=Vector3.Lerp(m.brace,m.air,Ease(dt,.46f));
  var local=b.root.InverseTransformDirection(m.brace);
  var flick=b.root.InverseTransformDirection(m.air-m.brace);
  float lean=local.x*7.6f-flick.x*10;
  float pitch=-local.z*6+flick.z*9;
  b.body.localRotation*=Quaternion.Euler(pitch,0,lean);
  b.body.localPosition+=V(-.083f*local.x+.09f*flick.x,-.078f*m.brace.sqrMagnitude,-.083f*local.z);
  b.arms.localRotation*=Quaternion.Euler(5*local.z,0,-lean*1.36f);
  b.neck.localRotation*=Quaternion.Euler(-.74f*pitch,0,-.72f*lean);
  b.face.localRotation*=Quaternion.Euler(-.22f*pitch,0,-.22f*lean);
  m.props.SetVector(airId,m.air);
 }
 void PowderSetup(){
  powder=new Material(Resources.Load<Shader>("Wake"));
  var g=new Geo();var rng=new System.Random(540);
  for(int j=0;j<12*96;j++){
   int k=g.v.Count;var p=V((float)rng.NextDouble(),(float)rng.NextDouble(),(float)rng.NextDouble());
   g.Add(p,-1,-1);g.Add(p,-1,1);g.Add(p,1,-1);g.Add(p,1,1);g.Quad(k,k+1,k+2,k+3);
  }
  var mesh=g.Mesh();mesh.bounds=new Bounds(V(0,0,530),V(550,600,1700));
  Show(transform,mesh,powder,Vector3.zero,"Toz kar").GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  for(int j=0;j<12;j++)puffs[j].w=-20;
 }
 void Kick(Vector3 point,float force,Vector3 facing){
  int i=puffIndex++%12;
  puffs[i]=new Vector4(point.x,point.y+.043f,point.z,clock);
  var dir=AirDirection*1.7f-facing*force*2;
  launch[i]=new Vector4(dir.x,force,dir.z,0);
 }
 void SurfaceMotion(){
  for(int j=0;j<4;j++){
   var p=birds[j].root.position;feet[j]=new Vector4(p.x,p.z,1+birds[j].sit*.32f,p.y);
  }
  snow.SetVectorArray("_Feet",feet);
  powder.SetFloat("_Now",clock);powder.SetVectorArray("_Puff",puffs);powder.SetVectorArray("_Launch",launch);
 }
}
