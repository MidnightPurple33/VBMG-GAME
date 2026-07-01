using UnityEngine;
using Vbmg.InSet.Core;
using Vbmg.InSet.Gameplay;
using Vbmg.InSet.NPC;
using Vbmg.InSet.Player;
using Vbmg.InSet.UI;

namespace Vbmg.InSet.Bootstrap
{
    public sealed class Prototype06Bootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoCreate()
        {
            if (FindFirstObjectByType<Prototype06Bootstrap>() != null) return;
            var root = new GameObject("VBMG_Prototype06_Bootstrap");
            root.AddComponent<Prototype06Bootstrap>();
        }

        void Awake()
        {
            if (FindFirstObjectByType<ShiftPrototypeManager>() != null) return;
            BuildRoom();
        }

        void BuildRoom()
        {
            CreateLight();
            CreateFloorAndWalls();
            var counter = CreateCounter();
            var spawn = Marker("VisitorSpawn", new Vector3(0f, 0f, 7f));
            var desk = Marker("VisitorCounterPoint", new Vector3(0f, 0f, 1.8f));
            var exit = Marker("VisitorExit", new Vector3(-6f, 0f, 5.5f));
            CreatePlayer(new Vector3(0f, 0.1f, -4f));
            CreateDecisionButtons(counter);

            var systems = new GameObject("GameSystems");
            var queue = systems.AddComponent<VisitorQueueController>();
            SetPrivateField(queue, "spawnPoint", spawn);
            SetPrivateField(queue, "counterPoint", desk);
            SetPrivateField(queue, "exitPoint", exit);
            systems.AddComponent<ShiftPrototypeManager>();
            systems.AddComponent<PrototypeHud>();
        }

        static void CreateLight()
        {
            RenderSettings.ambientLight = new Color(0.42f, 0.44f, 0.40f);
            var lightGo = new GameObject("FluorescentLight");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            light.transform.rotation = Quaternion.Euler(55f, -25f, 0f);
        }

        static void CreateFloorAndWalls()
        {
            CreateBlock("Floor", new Vector3(0, -0.15f, 1.5f), new Vector3(14, 0.3f, 16), new Color(0.36f, 0.39f, 0.34f));
            CreateBlock("BackWall", new Vector3(0, 2.5f, 9f), new Vector3(14, 5, 0.25f), new Color(0.58f, 0.57f, 0.49f));
            CreateBlock("LeftWall", new Vector3(-7f, 2.5f, 1.5f), new Vector3(0.25f, 5, 15), new Color(0.54f, 0.56f, 0.50f));
            CreateBlock("RightWall", new Vector3(7f, 2.5f, 1.5f), new Vector3(0.25f, 5, 15), new Color(0.54f, 0.56f, 0.50f));
        }

        static GameObject CreateCounter()
        {
            var counter = CreateBlock("ReceptionCounter", new Vector3(0, 0.75f, 0f), new Vector3(7f, 1.5f, 0.9f), new Color(0.27f, 0.23f, 0.18f));
            CreateBlock("ArchiveShelf", new Vector3(5.5f, 1.5f, 5.8f), new Vector3(1.8f, 3f, 0.6f), new Color(0.20f, 0.24f, 0.21f));
            CreateBlock("DiboTerminal", new Vector3(-5f, 1f, 4.8f), new Vector3(1.4f, 2f, 0.9f), new Color(0.12f, 0.18f, 0.20f));
            return counter;
        }

        static void CreateDecisionButtons(GameObject counter)
        {
            var data = new[]
            {
                (DecisionType.Approve, "Берём", new Color(0.20f, 0.62f, 0.25f)),
                (DecisionType.Deny, "Нет, отказано", new Color(0.72f, 0.16f, 0.13f)),
                (DecisionType.SendAway, "Туда его", new Color(0.48f, 0.20f, 0.62f)),
                (DecisionType.PlusMinus, "Плюс-минус", new Color(0.86f, 0.56f, 0.12f))
            };
            for (var i = 0; i < data.Length; i++)
            {
                var button = CreateBlock("Button", new Vector3(-2.4f + i * 1.6f, 1.58f, -0.05f), new Vector3(1.2f, 0.18f, 0.58f), data[i].Item3);
                var desk = button.AddComponent<DecisionDesk>();
                desk.Configure(data[i].Item1, data[i].Item2);
            }
        }

        static void CreatePlayer(Vector3 position)
        {
            var player = new GameObject("Player_1");
            player.transform.position = position;
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.32f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            var cameraGo = new GameObject("PlayerCamera");
            cameraGo.transform.SetParent(player.transform, false);
            cameraGo.transform.localPosition = new Vector3(0f, 1.62f, 0f);
            var camera = cameraGo.AddComponent<Camera>();
            camera.nearClipPlane = 0.03f;
            cameraGo.AddComponent<AudioListener>();
            player.AddComponent<FirstPersonMotor>();
            player.AddComponent<PlayerInteractor>();
        }

        static Transform Marker(string name, Vector3 position)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            return go.transform;
        }

        static GameObject CreateBlock(string name, Vector3 position, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = scale;
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            material.color = color;
            go.GetComponent<Renderer>().material = material;
            return go;
        }

        static void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            field?.SetValue(target, value);
        }
    }
}
