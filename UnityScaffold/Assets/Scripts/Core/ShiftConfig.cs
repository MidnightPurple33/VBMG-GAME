using System;
using UnityEngine;

namespace Vbmg.InSet.Core
{
    [Serializable]
    public sealed class ShiftConfig
    {
        [Min(60)] public int DurationSeconds = 900;
        [Min(1)] public int TargetVisitors = 18;
        [Range(0, 120)] public int StartingPostuk = 72;
        [Range(1, 6)] public int MaxPlayers = 2;
        [Min(0)] public int StartingBudget = 300;
        public string Seed = "SEVEN";
    }
}
