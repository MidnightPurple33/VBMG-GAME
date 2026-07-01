using System;
using UnityEngine;
using Vbmg.InSet.Core;
using Vbmg.InSet.NPC;
using Vbmg.InSet.Networking;

namespace Vbmg.InSet.Gameplay
{
    public sealed class ShiftPrototypeManager : MonoBehaviour
    {
        public static ShiftPrototypeManager Instance { get; private set; }
        [SerializeField] VisitorQueueController queue;
        [SerializeField] float postukDrainPerSecond = 0.35f;
        [SerializeField] int targetVisitors = 10;
        PrototypeGameState state = new();
        AuthoritativeStateStore authoritativeStore;
        bool visitorAnnounced;
        float postukDrainAccumulator;

        public PrototypeGameState State => state;
        public event Action<PrototypeGameState> StateChanged;
        public event Action<string> Log;

        void Awake()
        {
            Instance = this;
            authoritativeStore = new AuthoritativeStateStore(state);
        }

        void Start()
        {
            if (queue == null) queue = FindFirstObjectByType<VisitorQueueController>();
            if (queue != null) queue.VisitorReady += OnVisitorReady;
            state.ActiveRuleIds.AddRange(new[] { "valid_document", "complete_set", "key_required" });
            Publish("Смена началась. Проверяйте Комплект и Ключи.");
        }

        void Update()
        {
            postukDrainAccumulator += postukDrainPerSecond * Time.deltaTime;
            if (postukDrainAccumulator >= 1f)
            {
                var drain = Mathf.FloorToInt(postukDrainAccumulator);
                postukDrainAccumulator -= drain;
                state.Postuk = Mathf.Clamp(state.Postuk - drain, 0, 120);
                StateChanged?.Invoke(state.Clone());
            }
            if (state.IsFailed) Publish("Смена провалена: учреждение исключено из Комплекта.");
        }

        void OnVisitorReady(VisitorAgent visitor)
        {
            if (visitorAnnounced || visitor == null || visitor.Request == null) return;
            visitorAnnounced = true;
            state.CurrentVisitorId = visitor.Request.VisitorId;
            SpawnDocument(visitor);
            Publish($"У стойки: {visitor.Request.DisplayName}. Документ: {visitor.Request.DocumentId}.");
            StateChanged?.Invoke(state.Clone());
        }

        void SpawnDocument(VisitorAgent visitor)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.transform.position = visitor.GetDocumentSpawn().position;
            go.transform.localScale = new Vector3(0.21f, 0.015f, 0.30f);
            var rigidbody = go.AddComponent<Rigidbody>();
            rigidbody.mass = 0.08f;
            var doc = go.AddComponent<PrototypeDocument>();
            doc.Configure(visitor.Request.DocumentId, visitor.Request.VisitorId, visitor.Request.ExpectedDecision == DecisionType.Approve);
        }

        public void SubmitDecision(DecisionType submitted, string actorId)
        {
            var visitor = queue != null ? queue.ActiveVisitor : null;
            if (visitor == null || visitor.Request == null)
            {
                Publish("Нет активного посетителя.");
                return;
            }

            var command = new DecisionCommand(actorId, visitor.Request.VisitorId, submitted);
            var result = authoritativeStore.Apply(command, visitor.Request.ExpectedDecision);
            state = authoritativeStore.State;
            Publish(result.Correct
                ? $"{actorId}: {submitted}. Абсолютно верно."
                : $"{actorId}: {submitted}. Ошибка. Ожидалось: {result.Expected}.");
            visitorAnnounced = false;
            queue.ReleaseActiveVisitor();
            StateChanged?.Invoke(state.Clone());
            if (state.Processed >= targetVisitors) Publish("Смена завершена. Переход к аудиту.");
        }

        public void PulsePostuk(int value)
        {
            state.Postuk = Mathf.Clamp(state.Postuk + value, 0, 120);
            Publish($"Аварийный Постук: +{value}.");
            StateChanged?.Invoke(state.Clone());
        }

        void Publish(string message)
        {
            Debug.Log("[VBMG 0.6] " + message);
            Log?.Invoke(message);
        }
    }
}
