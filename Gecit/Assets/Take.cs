using UnityEngine;
using System.Collections;
using System.IO;
public partial class Pass{
 // Locked telephoto QA camera. Position and timing are driven by normal Hunt and Locomotion.
 IEnumerator Take(){
 staging=true;subs=false;cfg.lens=0;lens.intensity.Override(0);notice=0;Time.captureFramerate=24;
 string path=Path.Combine(Application.dataPath,"../../Take");
 Directory.CreateDirectory(path);
 var b=birds[0];pos=P(0,0);yaw=lag=0;View(.04f);
 hand.gameObject.SetActive(false);
 cam.transform.LookAt(ledges[b].edge+V(-.32f,2.17f,0));cam.fieldOfView=9.2f;
 var buffer=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
 var rect=new Rect(0,0,Screen.width,Screen.height);
 const float dt=1f/24;
 for(int frame=0;frame<264;frame++){
 clock+=dt;
 Hunt(b,Vector3.Distance(pos,b.root.position),dt,frame%3==0);
 gust=.36f+.29f*Mathf.Sin(clock*1.4f);Blow(dt);
 spindrift.SetFloat("_DriftTime",clock);
 yield return new WaitForEndOfFrame();
 buffer.ReadPixels(rect,0,0,false);
 File.WriteAllBytes(Path.Combine(path,frame.ToString("D3")+".jpg"),buffer.EncodeToJPG(96));
 }
 Destroy(buffer);Time.captureFramerate=0;Debug.Log("TAKE "+Brain(b).mode);Application.Quit();
 }
}
