#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Vbmg.InSet.Gameplay;
using Vbmg.InSet.Prototype10;

namespace Vbmg.InSet.EditorTools
{
    public static class Prototype10SceneBuilder
    {
        const string ScenePath = "Assets/Scenes/Prototype10_ReceptionDesk.unity";

        [MenuItem("VBMG/Build Prototype 10 Reception Desk Scene")]
        public static void BuildScene()
        {
            System.IO.Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var root = new GameObject("Prototype10_ReceptionDesk_Root");
            root.AddComponent<Prototype10ReceptionDeskBootstrap>();

            var desk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            desk.name = "Decision Desk";
            desk.transform.position = new Vector3(0f, 0.5f, 2f);
            desk.transform.localScale = new Vector3(3.2f, 0.25f, 1.2f);

            var document = GameObject.CreatePrimitive(PrimitiveType.Cube);
            document.name = "Physical Document - Passport Komplekt";
            document.transform.position = new Vector3(0f, 1.05f, 2f);
            document.transform.localScale = new Vector3(0.21f, 0.006f, 0.297f);
            document.AddComponent<Rigidbody>().mass = 0.08f;
            document.AddComponent<PhysicalDocument>();

            var camera = new GameObject("Prototype Camera");
            camera.AddComponent<Camera>();
            camera.transform.position = new Vector3(0f, 2.2f, -3.5f);
            camera.transform.rotation = Quaternion.Euler(18f, 0f, 0f);

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"Prototype 10 scene saved to {ScenePath}");
        }
    }
}
#endif
