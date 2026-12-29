using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass{
 void RuntimeChecks(){
 void Verify(bool ok,string name){Debug.Log((ok?"PASS ":"FAIL ")+name);}
 Verify(EdgeQualityMatches()&&EdgeMode(0)!=EdgeMode(2),"camera edge filter at quality "+quality);
 Verify(optical.frames>0&&readings>0&&optical.glass.shader.isSupported,"action sensor frames "+optical.frames+" luminance reads "+readings);
 Verify(snow.GetTexture("_Firn_Normal")!=null&&stone.GetTexture("_Slate_Base")!=null&&sky.GetTexture("_Clouds").width==4096,"surface textures and sky");
 float bankStep=0;
 for(int j=24;j<=84;j++){
 float z=j*.25f;
 bankStep=Max(bankStep,Abs(SurfaceAt(11.25f,z)-SurfaceAt(11,z)));
 }
 Verify(bankStep<1.2f,"first snow bank maximum step over 25 cm "+bankStep);
 Verify(contactSamples>0&&passFloor&&passFloor.width==133&&passFloor.height==801,"rock contacts sampled against pass surface "+contactSamples);
 Verify(spindrift.GetTexture("_PassFloor")==passFloor,"spindrift uses pass elevation texture");
 Verify(scanFragments>0&&snowCrests>scanFragments,"scan fragments and snow crest vertices "+scanFragments+" "+snowCrests);
 var microAO=snow.GetTexture("_NearShelter");
 Verify(microAO&&microAO.width==288&&microAO.height==1440&&microAO.mipmapCount>1,"high resolution snow contact field");
 Verify(snow.shader.isSupported&&spindrift.shader.isSupported&&snow.GetTexture("_Shelter")!=null&&snow.GetTexture("_Shelter").width==720,"environment shaders and contact field");
 Verify(Visible(P(0,815,1.5f),P(0,825,1.5f)),"open arch");
 Verify(sounds[8]!=null&&sounds[8].length>4&&mufflers[0]!=null,"ice and acoustic filters");
 Verify(cfg.run>4&&Sprint(true,.9f,false)&&!Sprint(true,.13f,false)&&Sprint(true,.13f,true),"sprint speed and recovery");
 Verify(closeCrag[0].vertexCount>crags[0].vertexCount*3&&closeCrag[1].bounds.size.y>1.4f,"near fractured stone "+closeCrag[0].vertexCount);
 Verify(crags[0].vertexCount>1000&&crags[1].vertexCount<crags[0].vertexCount&&Resources.Load<TextAsset>("Relief").bytes.Length==6553600,"scanned cliffs and alpine elevation");
 Verify(sounds.Length==18&&sounds[17].samples>0&&sounds[15].length>13&&sounds[9].samples>0&&sounds[10].samples>0&&sounds[11].samples>0,"spatial fracture breath and reverse wind");
 float minArrival=86,maxArrival=0,worstStep=0;bool separated=true;
 for(int i=0;i<12;i++){
  bool arrived=false,cleared=false;
  var previous=Vector2.zero;
  for(int frame=0;frame<860;frame++){
   var s=WeatherAt(i*86+frame*.1f,1);
   if(!arrived&&s.x>.7f){arrived=true;minArrival=Min(minArrival,frame*.1f);maxArrival=Max(maxArrival,frame*.1f);}
   cleared|=arrived&&s.y>.85f;
   worstStep=Max(worstStep,(s-previous).magnitude);previous=s;
   separated&=s.x*s.y<.001f;}
  separated&=arrived&&cleared;}
 Verify(separated&&worstStep<.08f,"12 storm fronts without discontinuities or overlapping clearings");
 Verify(maxArrival-minArrival>3,"variable storm arrival spread s "+(maxArrival-minArrival));
 Blow(.016f);Verify(cam.farClipPlane==196&&stormDensity>.25f&&Shader.GetGlobalFloat(airIdVeil)>.25f,"ground storm enabled and draw range");
 Verify(wind.clip!=ridgeWind.clip&&ridgeWind.clip.length>wind.clip.length,"independent near and ridge wind loops");
 Verify(squall.shader.isSupported&&ridgeWind.volume>.08f&&Shader.GetGlobalFloat("_SnowLoad")>.41f,"permanent squall and wind");
 Verify(RushRate(.35f,22)==0&&RushRate(1.14f,16)==0&&RushRate(1.5f,16)>26,"interrupted approach");
 Verify(strikes>0&&powder.shader.isSupported,"impact snow and stride contacts");
 var wall=ledges[birds[0]].stone;
 Verify(Exposure(P(wall.x+5,wall.z),Vector3.right)<Exposure(P(0,0),Vector3.right),"wind shelter behind stone");
 var leeA=WakeAt(wall.x+4,wall.z);var leeB=WakeAt(wall.x-4,wall.z);
 Verify(leeA.r>leeA.g&&leeB.g>leeB.r,"wind wake swaps sides at main outcrop");
 Verify(lee&&windFilter&&cameraColour!=null&&iris>=-.25f&&iris<=.48f,"bounded exposure and wind filtering");
 var before=shared;int outcome=end;Trace(pos+Vector3.forward*9,Vector3.back);Uncanny(.05f);
 Verify(traceIndex==1&&before==shared&&outcome==end,"phantom steps separate from encounters");
 foreach(var bird in birds){var l=ledges[bird];Verify(Dist(bird.home.x,bird.home.z)>5&&Dist(l.edge.x,l.edge.z)>4.5f&&Physics.Linecast(l.eye,l.hidden+Vector3.up*2.55f)&&Visible(l.eye,l.edge+Vector3.up*2.55f),"covered flank "+bird.home+" edge "+l.edge);}
 Verify(sounds[12].samples>0&&sounds[13].samples>0&&sounds[14].samples>0,"nonverbal side cues");
 var target=birds[0];target.root.position=ledges[target].edge;target.state=0;target.seen=target.heat=target.alarm=target.rest=0;target.warnings=0;target.goal=pos;target.sit=1;
 tool=1;up=true;Pose(target,.1f,53);cam.transform.position=P(0,0,1.51f);cam.transform.LookAt(target.face);
 for(int i=0;i<28;i++)Sense(target,53,.12f);
 Verify(target.alarm>0&&target.trigger==4&&target.warnings==1,"sustained binocular warning");
 Verify(shared.Recall(clock,155,out var p)&&p==pos&&shared.habit==4,"observer memory");
 up=false;cam.transform.eulerAngles=V(0,80,0);
 for(int i=0;i<30;i++)Sense(target,53,.12f);
 Verify(target.result==1&&target.heat==0,"look aside de-escalates");
 foreach(bool fast in new[]{false,true})foreach(bool left in new[]{true,false}){
 pos=P(0,0);yaw=0;safe=pos;hurt=rope=up=false;vel=Vector3.zero;stamina=1;bool passed=false,complete=false;int i=0;
 for(;i<32000&&!complete;i++){Move(.05f,true,left,fast);complete=Route(ref passed,pos);}
 Verify(complete,(fast?"sprint ":"walk ")+left+" "+i*.05f+" seconds "+pos);
 }
 safe=P(0,855);arch=true;
 foreach(int choice in new[]{1,2,3,4,5}){
 Outcome(birds[0],choice);
 if(choice>3){Recover();Verify(Clear(pos)&&arch&&pos.z>=855&&shared.Age(clock)>155,"recovery "+choice);}
 else Verify(birds[0].result==choice,"outcome "+choice);}
 Verify(System.Array.IndexOf(birds,phantom)<0,"phantom isolated");
 Verify(!Visible(P(-14,57,2),P(0,57,2)),"solid rock occlusion");
 Verify(!Visible(P(0,0,1.51f),birds[0].home+Vector3.up*2.55f),"initial concealment");TrialChecks(Verify);
 }
}
