using UnityEngine;
using Vbmg.InSet.Core;

namespace Vbmg.InSet.Gameplay
{
    public sealed class RoleAbilityController : MonoBehaviour
    {
        [SerializeField] RoleId role;
        [SerializeField] int charges = 2;
        public RoleId Role => role;
        public int Charges => charges;

        public bool TryUse(ShiftDirector director)
        {
            if(director==null || charges<=0) return false;
            charges--;
            switch(role)
            {
                case RoleId.Administrator: director.FreezeRules(20); break;
                case RoleId.ComplectInspector: director.RevealCurrentMismatch(); break;
                case RoleId.KeyKeeper: director.GrantTemporaryKey(); break;
                case RoleId.DiboOperator: director.SuppressDibo(25); break;
            }
            return true;
        }
    }
}
