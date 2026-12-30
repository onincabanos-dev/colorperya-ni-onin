using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;

public static class Build
{
    [MenuItem("Build/Android APK")]
    public static void Apk()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
        EditorSceneManager.SaveScene(scene, "Assets/Main.unity");
        PlayerSettings.productName = "Color Perya";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.example.colorperya");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        var report = BuildPipeline.BuildPlayer(new[] { "Assets/Main.unity" }, "Builds/ColorPerya.apk", BuildTarget.Android, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("Build failed");
    }
}
