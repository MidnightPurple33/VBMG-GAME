using System;
using System.Collections.Generic;
using Vbmg.InSet.Core;

namespace Vbmg.InSet.Networking
{
    [Serializable]
    public sealed class NetSnapshot
    {
        public long Revision;
        public PrototypeGameState State;
        public string ActiveVisitorId;
        public string ActiveIncidentId;
        public int RemainingSeconds;
        public ShiftPhase Phase;
        public List<DocumentAuthorityState> Documents = new();
    }
}
