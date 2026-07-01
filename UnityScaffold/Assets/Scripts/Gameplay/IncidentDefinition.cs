using System;

namespace Vbmg.InSet.Gameplay
{
    [Serializable]
    public sealed class IncidentDefinition
    {
        public string Id;
        public string Title;
        public string Description;
        public int Severity;
        public int DurationSeconds;
        public int PostukDamage;
        public int MoneyDamage;
    }
}
