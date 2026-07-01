using UnityEngine;
using Vbmg.InSet.Core;
using Vbmg.InSet.Gameplay;

namespace Vbmg.InSet.UI
{
    public sealed class DecisionButton : MonoBehaviour
    {
        [SerializeField] ShiftDirector director;
        [SerializeField] DecisionType decision;
        [SerializeField] string actorId="station-1";
        public void Submit(){if(director==null)director=FindFirstObjectByType<ShiftDirector>();director?.SubmitDecision(decision,actorId);}
    }
}
