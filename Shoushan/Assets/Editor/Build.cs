using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor.Build.Reporting;
using System.IO;

public static class Build {
    [MenuItem("Shoushan/Build Windows")]
    public static void Windows(){
        Setup();
        if(!File.Exists("Assets/Court/Retreat.asset") || System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bakeCourt")>=0)CourtBuilder.Bake();
        Checks.Run(Debug.Log);
        const string path="Assets/Gate.unity";
        var report=BuildPipeline.BuildPlayer(new[]{path},"../builds/Unity/Shoushan.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded) throw new System.Exception("Build failed");
    }
    static void Setup(){
        Trial.Verify();
        var data=AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Renderer.asset");
        if(!data){
            data=ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(data,"Assets/Renderer.asset");
        }
        var pipe=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/URP.asset");
        if(!pipe){
            pipe=UniversalRenderPipelineAsset.Create(data);
            AssetDatabase.CreateAsset(pipe,"Assets/URP.asset");
        }
        GraphicsSettings.defaultRenderPipeline=pipe;
        QualitySettings.renderPipeline=pipe;
        PlayerSettings.productName="守山";
        PlayerSettings.companyName="Shoushan";
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=1280;
        PlayerSettings.defaultScreenHeight=720;
        const string path="Assets/Gate.unity";
        if(!File.Exists(path)){
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var camera=new GameObject("山门").AddComponent<Camera>();
            camera.orthographic=true;
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color(.04f,.1f,.12f);
            camera.gameObject.AddComponent<Game>();
            EditorSceneManager.SaveScene(scene,path);
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
        AssetDatabase.SaveAssets();
    }
}
