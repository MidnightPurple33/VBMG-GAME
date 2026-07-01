using UnityEngine;
using Vbmg.InSet.World;

namespace Vbmg.InSet.Player
{
    [RequireComponent(typeof(Rigidbody), typeof(Collider))]
    public class CarryableObject : MonoBehaviour, IInteractable
    {
        [SerializeField] string prompt = "Взять";
        [SerializeField] float heldDrag = 12f;
        Rigidbody body;
        Collider objectCollider;
        PlayerInteractor holder;
        int originalLayer;

        public string Prompt => holder == null ? prompt : "Бросить";
        public bool IsHeld => holder != null;

        protected virtual void Awake()
        {
            body = GetComponent<Rigidbody>();
            objectCollider = GetComponent<Collider>();
            originalLayer = gameObject.layer;
        }

        public bool CanInteract(PlayerInteractor interactor) => holder == null || holder == interactor;

        public void Interact(PlayerInteractor interactor)
        {
            if (holder == interactor) Release(interactor.Forward * 1.5f);
            else if (holder == null) Attach(interactor);
        }

        public void Attach(PlayerInteractor interactor)
        {
            holder = interactor;
            body.useGravity = false;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.linearDamping = heldDrag;
            objectCollider.enabled = false;
            gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
            interactor.SetHeldObject(this);
        }

        public void Release(Vector3 impulse)
        {
            if (holder == null) return;
            var previous = holder;
            holder = null;
            transform.SetParent(null, true);
            objectCollider.enabled = true;
            gameObject.layer = originalLayer;
            body.useGravity = true;
            body.linearDamping = 0.05f;
            body.AddForce(impulse, ForceMode.VelocityChange);
            previous.SetHeldObject(null);
        }

        public void Follow(Transform anchor)
        {
            if (holder == null || anchor == null) return;
            var targetPosition = anchor.position;
            var delta = targetPosition - body.position;
            body.linearVelocity = delta * 18f;
            body.MoveRotation(Quaternion.Slerp(body.rotation, anchor.rotation, Time.fixedDeltaTime * 12f));
        }
    }
}
