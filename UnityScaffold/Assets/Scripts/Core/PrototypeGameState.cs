using System;
using System.Collections.Generic;

namespace Vbmg.InSet.Core
{
    [Serializable]
    public sealed class PrototypeGameState
    {
        public int Postuk = 65;
        public int TeamSet = 6;
        public int Money;
        public int Errors;
        public int Correct;
        public int Processed;
        public int Teamwork = 50;
        public int RuleRevision = 1;
        public string CurrentVisitorId = string.Empty;
        public readonly List<string> ActiveRuleIds = new();

        public bool IsFailed => Postuk <= 0 || TeamSet <= 0;

        public PrototypeGameState Clone()
        {
            var clone = new PrototypeGameState
            {
                Postuk = Postuk,
                TeamSet = TeamSet,
                Money = Money,
                Errors = Errors,
                Correct = Correct,
                Processed = Processed,
                Teamwork = Teamwork,
                RuleRevision = RuleRevision,
                CurrentVisitorId = CurrentVisitorId
            };
            clone.ActiveRuleIds.AddRange(ActiveRuleIds);
            return clone;
        }
    }
}
