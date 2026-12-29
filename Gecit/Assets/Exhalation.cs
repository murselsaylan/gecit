using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 const int VaporCount=88;
 struct Puff{public Vector3 center,speed;public float age,life,seed;}
 readonly Puff[] condensation=new Puff[VaporCount];
 readonly Vector3[] cloudPoints=new Vector3[4*VaporCount];
 readonly Color[] cloudColor=new Color[4*VaporCount];
 Mesh vapor;
 int puffCursor;
 float toNext;
 Vector3 priorMouth;
 bool mouthTracked;
 Vector3 Mouth=>cam.transform.TransformPoint(V(0,-.166f,-.047f));
 void SetupExhale(){
 var g=new Geo();
 for(int i=0;i<VaporCount;i++){
 int k=g.v.Count;
 g.Add(Vector3.zero,-1,-1);g.Add(Vector3.zero,-1,1);
 g.Add(Vector3.zero,1,-1);g.Add(Vector3.zero,1,1);
 g.Quad(k,k+1,k+2,k+3);}
 vapor=g.Mesh();vapor.MarkDynamic();
 var mat=new Material(Resources.Load<Shader>("ColdAir"));
 var r=Show(transform,vapor,mat,Vector3.zero,"Soluk").GetComponent<Renderer>();
 r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 }
 void Exhale(float dt){

 var eye=cam.transform;
 float phase=lungs.time/4.5f;
 float effort=Clamp01(stress+.65f*(1-stamina)+.32f*Clamp01(speed/5));
 float flow=Bell((phase-.649f)*7.4f);
 float emitted=dt*(35+effort*26)*flow;
 var origin=Mouth;
 if(!mouthTracked||(origin-priorMouth).sqrMagnitude>.25f)priorMouth=origin;
 toNext+=emitted;
 if(zoomed||flying||holdingBreath){toNext=0;System.Array.Clear(condensation,0,VaporCount);}
 while(toNext>=1){
 toNext--;
 int idx=puffCursor++%VaporCount;
 float seed=Repeat(puffCursor*.618034f,1);
 // Distribute particles along the mouth trajectory rather than in frame-sized clumps.
 float fraction=Clamp01(toNext/Max(.00001f,emitted));
 condensation[idx]=new Puff{center=Vector3.Lerp(origin,priorMouth,fraction),age=-dt*(1-fraction),life=.69f+.29f*seed,seed=seed,
 speed=eye.TransformDirection(V(.098f*Sin(idx*5),-.15f+.12f*Cos(idx*37),1.33f+effort*.55f+seed*.28f))+vel*.93f};}
 priorMouth=origin;mouthTracked=!zoomed&&!flying&&!holdingBreath;
 for(int i=0;i<VaporCount;i++){
 ref var c=ref condensation[i];
 int k=i*4;
 if(c.age>=c.life){
 for(int j=0;j<4;j++)cloudPoints[k+j]=eye.position;
 continue;}
float step=Max(0,dt+Min(0,c.age));
 c.age=Max(0,c.age)+step;float u=Clamp01(c.age/c.life);
 var breeze=AirDirection*localWind*(.91f+gust*1.73f);
 // A coherent jet clears the face before entrainment by the crosswind.
 float entrain=SmoothStep(0,1,c.age/.24f);
 var previous=c.speed;
 c.speed=Vector3.Lerp(c.speed,breeze+V(.18f*Sin(9*u+11*i),.39f,.08f),Ease(step,Lerp(.97f,.29f,entrain)));
 c.center+=(previous+c.speed)*(.5f*step);
 float size=(.024f+.224f*u)*(.8f+.48f*c.seed);
 float angle=u*1.7f+c.seed*6.28f;
 var side=(eye.right*Cos(angle)+eye.up*Sin(angle))*size;
 var up=(eye.up*Cos(angle)-eye.right*Sin(angle))*size*.76f;
 float distance=Vector3.Distance(c.center,eye.position);
 float opacity=SmoothStep(0,1,u*5)*(1-SmoothStep(0,1,(u-.26f)/.74f))*(.089f+.065f*effort)*SmoothStep(0,1,(distance-.1f)*7);
 cloudPoints[k]=c.center-side-up;cloudPoints[k+1]=c.center-side+up;
 cloudPoints[k+2]=c.center+side-up;cloudPoints[k+3]=c.center+side+up;
 for(int j=0;j<4;j++)cloudColor[k+j]=new Color(c.seed,u,0,opacity);
 }
 vapor.vertices=cloudPoints;vapor.colors=cloudColor;vapor.bounds=new Bounds(eye.position,Vector3.one*12);
 }
}
