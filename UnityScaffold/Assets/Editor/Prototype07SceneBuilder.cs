#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Vbmg.InSet.Bootstrap;
namespace Vbmg.InSet.EditorTools
{
    public static class Prototype07SceneBuilder
    {
        const string ScenePath="Assets/Scenes/VBMG_Prototype_07.unity";
        [MenuItem("VBMG/Build Prototype 0.7 Scene")]
        public static void Build(){var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);var root=new GameObject("VBMG_Prototype07_Bootstrap");root.AddComponent<Prototype07Bootstrap>();EditorSceneManager.SaveScene(scene,ScenePath);EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};Selection.activeObject=root;Debug.Log("VBMG 0.7 scene created: "+ScenePath);}
    }
}
#endif
