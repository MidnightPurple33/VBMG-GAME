using UnityEngine;
using Vbmg.InSet.World;

namespace Vbmg.InSet.Player
{
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] Camera viewCamera;
        [SerializeField] Transform carryAnchor;
        [SerializeField] float reach = 2.8f;
        [SerializeField] KeyCode interactKey = KeyCode.E;
        [SerializeField] KeyCode throwKey = KeyCode.F;
        [SerializeField] LayerMask interactionMask = ~0;

        CarryableObject heldObject;
        public Vector3 Forward => viewCamera != null ? viewCamera.transform.forward : transform.forward;
        public CarryableObject HeldObject => heldObject;

        void Awake()
        {
            if (viewCamera == null) viewCamera = GetComponentInChildren<Camera>(true);
            if (carryAnchor == null && viewCamera != null)
            {
                var anchor = new GameObject("CarryAnchor").transform;
                anchor.SetParent(viewCamera.transform, false);
                anchor.localPosition = new Vector3(0f, -0.15f, 1.15f);
                carryAnchor = anchor;
            }
        }

        void Update()
        {
            if (Input.GetKeyDown(throwKey) && heldObject != null)
            {
                heldObject.Release(Forward * 4f + Vector3.up * 0.5f);
                return;
            }

            if (!Input.GetKeyDown(interactKey)) return;
            if (heldObject != null)
            {
                heldObject.Interact(this);
                return;
            }

            if (!Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward, out var hit, reach, interactionMask, QueryTriggerInteraction.Collide)) return;
            var interactable = hit.collider.GetComponentInParent<IInteractable>();
            if (interactable != null && interactable.CanInteract(this)) interactable.Interact(this);
        }

        void FixedUpdate()
        {
            if (heldObject != null) heldObject.Follow(carryAnchor);
        }

        public void SetHeldObject(CarryableObject value) => heldObject = value;
    }
}
