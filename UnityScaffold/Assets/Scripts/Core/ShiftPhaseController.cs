using System;

namespace VBMG.Core
{
    public sealed class ShiftPhaseController
    {
        public ShiftPhase Current { get; private set; } = ShiftPhase.Preparation;
        public event Action<ShiftPhase> Changed;

        public ShiftPhase Evaluate(int processed, int total)
        {
            if (total <= 0) return Current;
            var ratio = Math.Clamp((float)processed / total, 0f, 1f);
            var next = ratio >= 1f ? ShiftPhase.Audit
                : ratio >= 0.78f ? ShiftPhase.Crisis
                : ratio >= 0.48f ? ShiftPhase.Pressure
                : ratio >= 0.08f ? ShiftPhase.Work
                : ShiftPhase.Preparation;

            if (next != Current)
            {
                Current = next;
                Changed?.Invoke(Current);
            }
            return Current;
        }
    }
}
