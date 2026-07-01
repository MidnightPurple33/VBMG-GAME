using System;

namespace Vbmg.InSet.Gameplay
{
    [Serializable]
    public sealed class RuleRuntime
    {
        public string Id;
        public string Text;
        public int Priority;
        public bool Active;
        public bool Hidden;
        public bool Contradictory;
    }
}
