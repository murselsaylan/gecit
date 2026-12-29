using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass {
 Transform hiker,parka;
 readonly Transform[] limbs=new Transform[4];
 float ghostStride,ghostSpeed;
 void BuildHiker(){
 var seed=UnityEngine.Random.state;
 hiker=Node("Uzak",transform,Vector3.zero);
 Transform Sew(Transform p,Vector3 anchor,params Vector3[] profile)=>Show(p,Loft(profile,16,.059f).Mesh(),cloth,anchor);
 parka=Sew(hiker,V(0,.86f,0),V(.21f,-.09f,.145f),V(.24f,.02f,.17f),V(.195f,.16f,.155f),V(.232f,.32f,.17f),V(.25f,.51f,.155f),V(.21f,.58f,.14f),V(.1f,.63f,.11f));
 Sew(parka,V(0,.59f,0),V(.105f,-.04f,.14f),V(.145f,.08f,.17f),V(.13f,.25f,.142f),V(.094f,.302f,.11f),V(0,.334f,0));
 Sew(parka,V(0,.07f,-.155f),V(.12f,0,.065f),V(.191f,.09f,.12f),V(.175f,.5f,.131f),V(.14f,.61f,.092f),V(0,.626f,0));
 for(int i=0;i<2;i++){
 float s=i*2-1;
 limbs[i]=Sew(hiker,V(s*.111f,.87f,0),V(.084f,-.81f,.09f),V(.093f,-.61f,.097f),V(.081f,-.43f,.091f),V(.104f,-.37f,.117f),V(.115f,-.11f,.12f),V(.094f,.03f,.101f));
 Oval(limbs[i],leather,V(0,-.792f,.048f),.095f,.081f,.174f);
 limbs[2+i]=Sew(parka,V(s*.243f,.49f,0),V(.036f,-.69f,.032f),V(.067f,-.62f,.075f),V(.063f,-.51f,.069f),V(.089f,-.34f,.093f),V(.083f,-.23f,.081f),V(.103f,-.022f,.107f),V(.039f,.071f,.061f));}
 UnityEngine.Random.state=seed;hiker.gameObject.SetActive(false);}
 void ShowHiker(){
 if(hiker.gameObject.activeSelf)return;
 for(int i=0;i<16;i++){
 var q=pos-heading*(32+i)+cam.transform.right*(i%2==0?5:-5);
 if(!Outside(q)||!Standable(q)||!Clear(q))continue;
 hiker.position=P(q.x,q.z);hiker.rotation=Quaternion.LookRotation(heading);
 hiker.gameObject.SetActive(true);break;}}
 void MoveHiker(float dt){
 var q=hiker.position;
 if((!HintActive||hint!=Hint.Double||GroundRange(q,pos)<23)&&Outside(q)){hiker.gameObject.SetActive(false);return;}
 ghostSpeed=Lerp(ghostSpeed,speed,dt*3);
 var dest=q+hiker.forward*(dt*ghostSpeed*.67f);
 if(Standable(dest)&&Clear(dest)&&GroundRange(dest,pos)>21&&Abs(H(dest.x,dest.z)-q.y)<.24f){
 hiker.position=P(dest.x,dest.z);ghostStride+=dt*ghostSpeed*2.8f;}
 float swing=Sin(ghostStride)*Min(1,ghostSpeed)*26;
 for(int i=0;i<4;i++)limbs[i].localRotation=Quaternion.Euler((i==0||i==3?1:-1)*swing,0,i<2?0:i==2?-8:8);
 parka.localRotation=Quaternion.Euler(6+ghostSpeed*2+duckEcho*28,swing*.31f,0);
 parka.localPosition=V(0,.86f+.026f*Abs(Sin(ghostStride))-(copiedDuck?.19f:0),0);}
}
