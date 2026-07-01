using System;
using Vbmg.InSet.Core;

namespace Vbmg.InSet.NPC
{
    [Serializable]
    public sealed class VisitorRequest
    {
        public string VisitorId = "visitor";
        public string DisplayName = "Гражданин";
        public string DocumentId = "passport_set";
        public DecisionType ExpectedDecision = DecisionType.Approve;
        public bool CarriesDibo;
        public bool HasKey;
        public bool HasCompleteSet;
    }
}
