using System.Collections;
using UnityEngine;

namespace Vbmg.InSet.NPC
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class VisitorAgent : MonoBehaviour
    {
        [SerializeField] float speed = 1.7f;
        [SerializeField] Transform documentSpawn;
        CharacterController controller;
        Transform target;
        bool waiting;

        public VisitorRequest Request { get; private set; }
        public bool IsWaiting => waiting;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (documentSpawn == null)
            {
                documentSpawn = new GameObject("DocumentSpawn").transform;
                documentSpawn.SetParent(transform, false);
                documentSpawn.localPosition = new Vector3(0.45f, 1.1f, 0.35f);
            }
        }

        public void Configure(VisitorRequest request) => Request = request;

        public void WalkTo(Transform destination)
        {
            target = destination;
            waiting = false;
            StopAllCoroutines();
            StartCoroutine(WalkRoutine());
        }

        IEnumerator WalkRoutine()
        {
            while (target != null && Vector3.Distance(transform.position, target.position) > 0.12f)
            {
                var delta = target.position - transform.position;
                delta.y = 0f;
                if (delta.sqrMagnitude > 0.001f)
                {
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(delta), Time.deltaTime * 5f);
                    controller.Move(delta.normalized * speed * Time.deltaTime);
                }
                yield return null;
            }
            waiting = true;
        }

        public Transform GetDocumentSpawn() => documentSpawn;
    }
}
