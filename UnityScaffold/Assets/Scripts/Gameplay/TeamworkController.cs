using System;

namespace VBMG.Gameplay
{
    public sealed class TeamworkController
    {
        public int Value { get; private set; } = 20;
        public int Combo { get; private set; }
        public int BestCombo { get; private set; }

        public void RegisterDecision(bool correct)
        {
            if (correct)
            {
                Combo++;
                BestCombo = Math.Max(BestCombo, Combo);
                Value = Math.Min(100, Value + 3);
                return;
            }

            Combo = 0;
            Value = Math.Max(0, Value - 7);
        }

        public void RegisterCooperation(int value = 4) => Value = Math.Min(100, Value + Math.Max(0, value));
        public void RegisterFailure(int value = 8) => Value = Math.Max(0, Value - Math.Max(0, value));
    }
}
