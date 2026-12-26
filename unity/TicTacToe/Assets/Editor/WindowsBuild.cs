using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Adds the menu Tic-Tac-Toe > Build for Windows.</summary>
public static class WindowsBuild
{
    private const string ScenePath = "Assets/Scenes/Main.unity";
    private const string OutputPath = "../Build/GoldCoastTicTacToe.exe";

    [MenuItem("Tic-Tac-Toe/Build for Windows")]
    public static void Build()
    {
        if (!File.Exists(ScenePath))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        PlayerSettings.companyName = "Gold Coast Studios";
        PlayerSettings.productName = "Gold Coast Tic-Tac-Toe";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 630;
        PlayerSettings.defaultScreenHeight = 900;
        PlayerSettings.resizableWindow = true;

        var report = BuildPipeline.BuildPlayer(
            new[] { ScenePath }, OutputPath, BuildTarget.StandaloneWindows64, BuildOptions.None);
        Debug.Log("Windows build: " + report.summary.result);
    }
}
