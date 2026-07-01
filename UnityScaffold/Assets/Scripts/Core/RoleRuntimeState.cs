using System;

namespace Vbmg.InSet.Core
{
    [Serializable]
    public sealed class RoleRuntimeState
    {
        public string PlayerId;
        public RoleId Role;
        public int AbilityCharges;
        public int PersonalScore;
        public bool Ready;
    }
}
