param([string]$Unity="C:/UnityEditors/6000.3.27f1/Editor/Unity.exe")
$ErrorActionPreference="Stop"
$probe=Join-Path $pwd "Gecit/Logs/PipelineProbe"
foreach($dir in "Assets/Editor","Packages","ProjectSettings"){
 New-Item -ItemType Directory -Force -Path (Join-Path $probe $dir)|Out-Null
}
Copy-Item Gecit/ProjectSettings/ProjectVersion.txt "$probe/ProjectSettings/"
Copy-Item Gecit/Assets/Resources/*.shader "$probe/Assets/"
'{"dependencies":{"com.unity.render-pipelines.high-definition":"17.3.0"}}'|Set-Content "$probe/Packages/manifest.json" -Encoding ascii
@"
using UnityEngine;
using UnityEditor;
using System.IO;
public static class ImportTest{
 public static void Inspect(){
 var hdrp=typeof(UnityEngine.Rendering.HighDefinition.HDRenderPipelineAsset);
 Debug.Log("PROBE package "+hdrp.FullName);
 foreach(var file in Directory.GetFiles("Assets","*.shader")){
 var shader=AssetDatabase.LoadAssetAtPath<Shader>(file);
 var errors=shader?ShaderUtil.GetShaderMessages(shader):null;
 bool tagged=File.ReadAllText(file).Contains("HDRenderPipeline");
 Debug.Log("PROBE "+file+" HDRP tag "+tagged+" messages "+(errors==null?"null":errors.Length.ToString())+" "+(errors!=null&&errors.Length>0?errors[0].message:""));
 }
 }
}
"@|Set-Content "$probe/Assets/Editor/ImportTest.cs" -Encoding ascii
Start-Process $Unity -WindowStyle Hidden -ArgumentList "-batchmode -nographics -quit -projectPath $probe -logFile $probe/probe.log -executeMethod ImportTest.Inspect" -PassThru|Select-Object Id
