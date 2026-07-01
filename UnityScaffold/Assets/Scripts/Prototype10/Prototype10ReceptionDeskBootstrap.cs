using UnityEngine;

namespace Vbmg.InSet.Prototype10
{
    public sealed class Prototype10ReceptionDeskBootstrap : MonoBehaviour
    {
        [SerializeField] string sceneId = "Prototype10_ReceptionDesk";
        [SerializeField] PhysicalDocumentPrefabSpec firstDocument = new();
        [SerializeField] bool runSmokeOnStart = true;

        public string SceneId => sceneId;
        public PhysicalDocumentPrefabSpec FirstDocument => firstDocument;
        public bool LastSmokeResult { get; private set; }

        void Start()
        {
            if (!firstDocument.IsValid(out var reason))
            {
                Debug.LogError($"Prototype10 document prefab spec invalid: {reason}");
                LastSmokeResult = false;
                return;
            }

            if (runSmokeOnStart)
            {
                var driver = new Prototype10SmokeTestDriver();
                LastSmokeResult = driver.RunLocalCoreLoopSmoke();
                Debug.Log($"{sceneId} smoke core loop: {(LastSmokeResult ? "PASS" : "FAIL")}");
            }
        }
    }
}
