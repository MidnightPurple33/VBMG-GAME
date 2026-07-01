using UnityEngine;
using Vbmg.InSet.Core;
using Vbmg.InSet.World;
using Vbmg.InSet.Player;

namespace Vbmg.InSet.Gameplay
{
    public sealed class DecisionDesk : MonoBehaviour, IInteractable
    {
        [SerializeField] DecisionType decision = DecisionType.Approve;
        [SerializeField] string label = "Берём";
        public string Prompt => label;
        public bool CanInteract(PlayerInteractor interactor) => ShiftPrototypeManager.Instance != null;
        public void Interact(PlayerInteractor interactor) => ShiftPrototypeManager.Instance.SubmitDecision(decision, interactor.gameObject.name);
        public void Configure(DecisionType type, string displayLabel) { decision = type; label = displayLabel; gameObject.name = "Decision_" + type; }
    }
}
