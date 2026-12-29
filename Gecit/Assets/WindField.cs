using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 // R and G encode wakes for the two directions of the prevailing wind. B encodes edge lift.
 Texture2D lee;
 Color32[] cells;
 const int FieldWidth=360,FieldHeight=1300;
 float localWind=1,windProbe,audibleWind=1;
 AudioLowPassFilter windFilter;
 void WindMap(){
 cells=new Color32[FieldWidth*FieldHeight];
 foreach(var b in blocks){
 float size=Max(.45f,(b.y-.45f)/1.18f);
 int x0=RoundToInt(b.x+160),z0=RoundToInt(b.z+100);
 int range=CeilToInt(size*5+2);
 for(int z=Max(0,z0-range);z<=Min(FieldHeight-1,z0+range);z++){
 for(int x=Max(0,x0-range);x<=Min(FieldWidth-1,x0+range);x++){
 float dx=(x-x0)/size,dz=(z-z0)/size,along=Abs(dx);
 float span=Abs(dz-dx*.14f);
 float cover=(1-SmoothStep(0,1,(span-.4f)/(1+.11f*along)))*(1-SmoothStep(0,1,(along-1)/4));
 float curl=Bell((span-1.13f)*3)*Bell(along*.59f);
 int k=x+z*FieldWidth;var c=cells[k];
 byte q=(byte)(255*cover);
 if(dx>=0&&q>c.r)c.r=q;if(dx<=0&&q>c.g)c.g=q;
 c.b=(byte)Max(c.b,255*curl);cells[k]=c;
 }}}
 lee=new Texture2D(FieldWidth,FieldHeight,TextureFormat.RGBA32,false,true){wrapMode=TextureWrapMode.Clamp};
 lee.SetPixels32(cells);lee.Apply(false,true);Shader.SetGlobalTexture("_WindMap",lee);
 windFilter=wind.gameObject.AddComponent<AudioLowPassFilter>();
 }
 Color32 WakeAt(float x,float z)=>cells[Clamp(RoundToInt(x+160),0,359)+FieldWidth*Clamp(RoundToInt(z+100),0,1299)];
 void WindTick(float dt){
 Shader.SetGlobalVector("_Flow",AirDirection);
 if(clock>=windProbe){
 windProbe=clock+.12f;
 var cell=WakeAt(pos.x,pos.z);
 localWind=Lerp(localWind,Clamp(.23f+.77f*Exposure(pos,AirDirection)-(AirDirection.x>0?cell.r:cell.g)*.001f+.18f*cell.b/255,.19f,1.17f),.37f);
 }
 // Interpolate the low-rate shelter probes only in the audio path.
 audibleWind=Lerp(audibleWind,localWind,1-Exp(-dt/.085f));
 // Keep the source upwind in world space while the listener turns.
 // Retain the magnitude through wind reversals so the sound crosses centre.
 float side=Clamp(-Vector3.Dot(cam.transform.right,AirDirection),-1,1);
 ridgeWind.panStereo=Lerp(ridgeWind.panStereo,.39f*side,1-Exp(-dt/.105f));
 wind.panStereo=Lerp(wind.panStereo,.365f*side*Clamp01(audibleWind),1-Exp(-dt/.065f));
 windFilter.cutoffFrequency=Min(windCeiling,Lerp(630,14200,Clamp01(audibleWind*audibleWind)));
 float openAir=SmoothStep(0,1,(audibleWind-.29f)/.43f);
 leeGain=Lerp(leeGain,openAir,1-Exp(-dt*(openAir<leeGain?14:3)));
 wind.volume*=audibleWind*Lerp(.17f,1,leeGain)*(1+.24f*whiteFront);
 ridgeWind.volume*=Lerp(.14f,1,leeGain)*(.48f+.52f*audibleWind);
 }
}
