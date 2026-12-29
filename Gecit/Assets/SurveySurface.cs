using UnityEngine;
using System.IO;
public partial class Pass {
 RenderTexture surveySurface;
 void SetupSurveySurface(){
 if(!survey||System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-offscreen-test")<0)return;
 surveySurface=new RenderTexture(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
 surveySurface.Create();
 cam.targetTexture=surveySurface;
 cam.enabled=false;
 Debug.Log("SURFACE "+surveySurface.width+"x"+surveySurface.height);
 }
 void LateUpdate(){
 if(surveySurface&&cam)cam.Render();
 }
 void ReleaseSurveySurface(){
 if(!surveySurface)return;
 if(cam)cam.targetTexture=null;
 surveySurface.Release();Destroy(surveySurface);
 }
 void ReadFrame(Texture2D frame,Rect rect){
 var old=RenderTexture.active;
 try{if(surveySurface)RenderTexture.active=surveySurface;frame.ReadPixels(rect,0,0,false);}
 finally{RenderTexture.active=old;}
 }
 void SurveyStill(string path){
 if(!surveySurface){ScreenCapture.CaptureScreenshot(path);return;}
 var frame=new Texture2D(surveySurface.width,surveySurface.height,TextureFormat.RGB24,false);
 try{ReadFrame(frame,new Rect(0,0,frame.width,frame.height));File.WriteAllBytes(path,frame.EncodeToPNG());}
 finally{Destroy(frame);}
 }
}
