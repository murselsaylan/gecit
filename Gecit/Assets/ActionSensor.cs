using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using static UnityEngine.Mathf;
public partial class Pass{
 sealed class SensorPass:ScriptableRenderPass{
 public Material glass;
 public RTHandle probe;
 public bool measure;
 public int frames;
 public SensorPass(){
 renderPassEvent=RenderPassEvent.BeforeRenderingPostProcessing;
 requiresIntermediateTexture=true;
 glass=new Material(Resources.Load<Shader>("ActionGlass"));
 probe=RTHandles.Alloc(32,18,colorFormat:UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm,name:"FieldMeter");
 }
 public override void RecordRenderGraph(RenderGraph graph,ContextContainer context){
 var data=context.Get<UniversalResourceData>();
 if(data.isActiveTargetBackBuffer)return;
 var source=data.activeColorTexture;
 if(measure){
 graph.AddBlitPass(source,graph.ImportTexture(probe),Vector2.one,Vector2.zero,passName:"Meter scene");
 measure=false;}
 var desc=graph.GetTextureDesc(source);
 desc.name="ActionGlass";desc.clearBuffer=false;
 var target=graph.CreateTexture(desc);
 graph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(source,target,glass,0),passName:"Head projection");
 data.cameraColor=target;frames++;
 }
 }
 SensorPass optical;
 bool pendingMeter,meterPrimed;
 int readings;
 float measuredEV,pitchFollow,shakePitch;
 static AntialiasingMode EdgeMode(int tier)=>tier==0?AntialiasingMode.FastApproximateAntialiasing:AntialiasingMode.SubpixelMorphologicalAntiAliasing;
 void SetEdgeQuality(int tier){
 var data=cam.GetUniversalAdditionalCameraData();
 data.antialiasing=EdgeMode(tier);
 data.antialiasingQuality=tier>=2?AntialiasingQuality.High:AntialiasingQuality.Medium;}
 bool EdgeQualityMatches()=>cam.GetUniversalAdditionalCameraData().antialiasing==EdgeMode(quality);
 void SetupSensor(){
 SetEdgeQuality(quality);
 optical=new SensorPass();
 RenderPipelineManager.beginCameraRendering+=InsertSensor;}
 void InsertSensor(ScriptableRenderContext ctx,Camera view){
 if(view!=cam||flying||paused||loading)return;
 optical.glass.SetFloat("_NarrowView",zoomed?1:0);
 view.GetUniversalAdditionalCameraData().scriptableRenderer.EnqueuePass(optical);}
 void ReleaseSensor(){
 ReleaseSurveySurface();
 RenderPipelineManager.beginCameraRendering-=InsertSensor;
 if(optical==null)return;
 optical.probe.Release();Destroy(optical.glass);optical=null;}
 void ReadLight(){
 if(optical==null||!SystemInfo.supportsAsyncGPUReadback||pendingMeter)return;
 optical.measure=true;
 if(!meterPrimed){meterPrimed=true;return;}
 pendingMeter=true;
 AsyncGPUReadback.Request(optical.probe.rt,0,req=>{
 pendingMeter=false;
 if(!this||req.hasError)return;
 var pixels=req.GetData<Color32>();
 float total=0,weights=0,white=0;
 for(int i=0;i<pixels.Length;i++){
 var c=pixels[i];float y=(.2126f*c.r+.7152f*c.g+.0722f*c.b)/255;
 float x=(i%32-15.5f)/16,v=(i/32-8.5f)/9;
 float weight=.22f+Exp(-1.75f*(x*x+v*v));
 total+=Log(Max(.16f,y))*weight;weights+=weight;
 white+=weight*SmoothStep(0,1,(y-.79f)/.19f);}
 float request=Clamp(1.12f*Log(.631f/Exp(total/weights),2)-.47f*white/weights,-.43f,.48f);
 // Ease through small metering changes without a discrete exposure step.
 float delta=Abs(request-measuredEV);
 float response=SmoothStep(.08f,.66f,InverseLerp(.006f,.105f,delta));
 measuredEV=Lerp(measuredEV,request,readings==0?1:response);
 readings++;
 });}
}
