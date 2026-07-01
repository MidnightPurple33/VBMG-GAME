using System;

namespace Vbmg.InSet.Core
{
    [Serializable]
    public sealed class ShiftResult
    {
        public int Processed;
        public int Correct;
        public int Errors;
        public int Money;
        public int Postuk;
        public int Teamwork;
        public int IncidentsResolved;
        public bool Completed;
        public string Grade;

        public static ShiftResult From(PrototypeGameState state, int incidentsResolved, bool completed)
        {
            var accuracy = state.Processed <= 0 ? 0f : state.Correct / (float)state.Processed;
            var grade = accuracy >= .9f && state.Postuk >= 45 ? "В комплекте" :
                        accuracy >= .7f ? "Плюс-минус" : "Нет, отказано";
            return new ShiftResult {
                Processed = state.Processed, Correct = state.Correct, Errors = state.Errors,
                Money = state.Money, Postuk = state.Postuk, Teamwork = state.Teamwork,
                IncidentsResolved = incidentsResolved, Completed = completed, Grade = grade
            };
        }
    }
}
