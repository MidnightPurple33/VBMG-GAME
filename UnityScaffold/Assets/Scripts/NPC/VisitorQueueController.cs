using System;
using System.Collections.Generic;
using UnityEngine;
using Vbmg.InSet.Core;
using Vbmg.InSet.Gameplay;

namespace Vbmg.InSet.NPC
{
    public sealed class VisitorQueueController : MonoBehaviour
    {
        [SerializeField] Transform spawnPoint;
        [SerializeField] Transform counterPoint;
        [SerializeField] Transform exitPoint;
        [SerializeField] float spawnDelay = 1.2f;
        [SerializeField] int visitorCount = 10;
        readonly Queue<VisitorRequest> pending = new();
        VisitorAgent activeVisitor;
        float nextSpawnTime;
        int sequence;

        public event Action<VisitorAgent> VisitorReady;
        public VisitorAgent ActiveVisitor => activeVisitor;
        public int Remaining => pending.Count + (activeVisitor == null ? 0 : 1);

        void Start()
        {
            for (var i = 0; i < visitorCount; i++) pending.Enqueue(CreateRequest(i));
            nextSpawnTime = Time.time + spawnDelay;
        }

        void Update()
        {
            if (activeVisitor == null && pending.Count > 0 && Time.time >= nextSpawnTime) SpawnNext();
            if (activeVisitor != null && activeVisitor.IsWaiting) VisitorReady?.Invoke(activeVisitor);
        }

        VisitorRequest CreateRequest(int index)
        {
            var decisions = new[] { DecisionType.Approve, DecisionType.Deny, DecisionType.SendAway, DecisionType.PlusMinus };
            return new VisitorRequest
            {
                VisitorId = $"visitor_{index + 1:00}",
                DisplayName = index % 3 == 0 ? "Курьер Комплекта" : index % 4 == 0 ? "Носитель ДИБО" : "Гражданин",
                DocumentId = index % 2 == 0 ? "passport_set" : "key_certificate",
                ExpectedDecision = decisions[index % decisions.Length],
                CarriesDibo = index % 4 == 0,
                HasKey = index % 3 != 1,
                HasCompleteSet = index % 5 != 2
            };
        }

        void SpawnNext()
        {
            var request = pending.Dequeue();
            var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsule.name = request.DisplayName + "_" + (++sequence);
            capsule.transform.position = spawnPoint.position;
            capsule.transform.localScale = new Vector3(0.72f, 0.95f, 0.72f);
            Destroy(capsule.GetComponent<CapsuleCollider>());
            capsule.AddComponent<CharacterController>();
            var visitor = capsule.AddComponent<VisitorAgent>();
            visitor.Configure(request);
            activeVisitor = visitor;
            visitor.WalkTo(counterPoint);
        }

        public void ReleaseActiveVisitor()
        {
            if (activeVisitor == null) return;
            var exiting = activeVisitor;
            activeVisitor = null;
            exiting.WalkTo(exitPoint);
            Destroy(exiting.gameObject, 8f);
            nextSpawnTime = Time.time + spawnDelay;
        }
    }
}
