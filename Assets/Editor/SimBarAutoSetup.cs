using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class SimBarAutoSetup
{
    private const string ScenePath = "Assets/Scenes/SimBar_AutoScene.unity";

    static SimBarAutoSetup()
    {
        EditorApplication.delayCall += EnsureSetup;
    }

    [MenuItem("SimBar/Setup Default Scene")]
    public static void SetupDefaultScene()
    {
        EnsureSetup();
    }

    private static void EnsureSetup()
    {
        EditorApplication.delayCall -= EnsureSetup;

        if (Application.isPlaying)
            return;

        if (!SceneExists(ScenePath))
        {
            CreateSceneIfMissing();
        }

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        var gameManager = Object.FindObjectOfType<GameManager>();
        if (gameManager == null)
        {
            var gm = new GameObject("GameManager");
            gameManager = gm.AddComponent<GameManager>();
        }

        var audioManager = Object.FindObjectOfType<AudioManager>();
        if (audioManager == null)
        {
            var am = new GameObject("AudioManager");
            audioManager = am.AddComponent<AudioManager>();
        }

        var uiManager = Object.FindObjectOfType<UIManager>();
        if (uiManager == null)
        {
            var ui = new GameObject("UIManager");
            uiManager = ui.AddComponent<UIManager>();
        }

        var barSceneBuilder = Object.FindObjectOfType<BarSceneBuilder>();
        if (barSceneBuilder == null)
        {
            var builder = new GameObject("BarSceneBuilder");
            barSceneBuilder = builder.AddComponent<BarSceneBuilder>();
        }

        var barUIBuilder = Object.FindObjectOfType<BarUIBuilder>();
        if (barUIBuilder == null)
        {
            var uiBuilder = new GameObject("BarUIBuilder");
            barUIBuilder = uiBuilder.AddComponent<BarUIBuilder>();
        }

        var gameplayStarter = Object.FindObjectOfType<GameplayStarter>();
        if (gameplayStarter == null)
        {
            var starter = new GameObject("GameplayStarter");
            gameplayStarter = starter.AddComponent<GameplayStarter>();
        }

        if (gameManager != null)
            gameManager.isOpen = true;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static bool SceneExists(string path)
    {
        return System.IO.File.Exists(path);
    }

    private static void CreateSceneIfMissing()
    {
        var newScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EditorSceneManager.SaveScene(newScene, ScenePath);
    }
}
