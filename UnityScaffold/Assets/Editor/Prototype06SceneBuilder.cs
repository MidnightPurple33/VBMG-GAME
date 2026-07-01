#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Vbmg.InSet.Bootstrap;

namespace Vbmg.InSet.EditorTools
{
    public static class Prototype06SceneBuilder
    {
        const string ScenePath = "Assets/Scenes/VBMG_Prototype_06.unity";

        [MenuItem("VBMG/Build Prototype 0.6 Scene")]
        public static void BuildScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var bootstrap = new GameObject("VBMG_Prototype06_Bootstrap");
            bootstrap.AddComponent<Prototype06Bootstrap>();
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Selection.activeObject = bootstrap;
            Debug.Log("VBMG Prototype 0.6 scene created: " + ScenePath);
        }
    }
}
#endif
