using System;
using System.Collections.Generic;

namespace Vbmg.InSet.Gameplay
{
    [Serializable]
    public sealed class VisitorCase
    {
        public string VisitorId;
        public string DisplayName;
        public string DocumentId;
        public bool DocumentValid;
        public bool HasCompleteSet;
        public bool HasKey;
        public bool IsDibo;
        public bool CarriesSotka;
        public bool RedDocument;
        public bool EmitsPostuk;
        public Dictionary<string,bool> CustomFlags = new();

        public bool Satisfies(string ruleId)
        {
            return ruleId switch {
                "valid_document" => DocumentValid,
                "complete_set" => HasCompleteSet,
                "key_required" => HasKey,
                "dibo_forbidden" => !IsDibo,
                "sotka_required" => CarriesSotka,
                "red_forbidden" => !RedDocument,
                "postuk_required" => EmitsPostuk,
                _ => !CustomFlags.TryGetValue(ruleId,out var ok) || ok
            };
        }
    }
}
