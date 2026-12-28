using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor.Build.Reporting;
public static class Forge{
 const string path="Assets/Gecit.unity";
 [MenuItem("Geçit/Sahneyi hazırla")]
 public static void Setup(){
 if(!Resources.Load<ExpeditionRules>("Sefer"))AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<ExpeditionRules>(),"Assets/Resources/Sefer.asset");
 var pipe=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Gunduz.asset");
 if(!pipe){
 var renderer=ScriptableObject.CreateInstance<UniversalRendererData>();AssetDatabase.CreateAsset(renderer,"Assets/Kar.asset");
 pipe=UniversalRenderPipelineAsset.Create(renderer);pipe.shadowDistance=115;pipe.shadowCascadeCount=3;pipe.msaaSampleCount=2;
 AssetDatabase.CreateAsset(pipe,"Assets/Gunduz.asset");}
 GraphicsSettings.defaultRenderPipeline=pipe;QualitySettings.renderPipeline=pipe;
 if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(path)){
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
 new GameObject("GEÇİT").AddComponent<Pass>();EditorSceneManager.SaveScene(scene,path);}
 else EditorSceneManager.OpenScene(path);
 EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
 PlayerSettings.productName="Geçit";PlayerSettings.companyName="Gecit";PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
 AssetDatabase.SaveAssets();}
 [MenuItem("Geçit/Windows")]
 public static void Build(){Setup();Pass.Check();
 var report=BuildPipeline.BuildPlayer(new[]{path},System.Environment.GetEnvironmentVariable("GECIT_BUILD")??"../Windows/Gecit.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
 if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception(report.summary.result.ToString());}
}
