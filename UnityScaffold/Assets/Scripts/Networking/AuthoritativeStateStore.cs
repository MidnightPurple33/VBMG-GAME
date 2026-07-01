using System;
using Vbmg.InSet.Core;

namespace Vbmg.InSet.Networking
{
    public readonly struct DecisionApplyResult
    {
        public readonly bool Accepted;
        public readonly bool Correct;
        public readonly DecisionType Expected;
        public readonly int Revision;

        public DecisionApplyResult(bool accepted, bool correct, DecisionType expected, int revision)
        {
            Accepted = accepted;
            Correct = correct;
            Expected = expected;
            Revision = revision;
        }
    }

    public sealed class AuthoritativeStateStore
    {
        public PrototypeGameState State { get; private set; }
        public int Revision { get; private set; }

        public AuthoritativeStateStore(PrototypeGameState initialState)
        {
            State = initialState ?? throw new ArgumentNullException(nameof(initialState));
        }

        public DecisionApplyResult Apply(DecisionCommand command, DecisionType expected)
        {
            if (string.IsNullOrWhiteSpace(command.ActorId) || string.IsNullOrWhiteSpace(command.VisitorId))
                return new DecisionApplyResult(false, false, expected, Revision);
            if (!string.Equals(State.CurrentVisitorId, command.VisitorId, StringComparison.Ordinal))
                return new DecisionApplyResult(false, false, expected, Revision);

            var correct = command.Decision == expected;
            State.Processed++;
            if (correct)
            {
                State.Correct++;
                State.Money += 10;
                State.Postuk = Math.Min(120, State.Postuk + 3);
            }
            else
            {
                State.Errors++;
                State.Money -= 8;
                State.Postuk = Math.Max(0, State.Postuk - 7);
                State.TeamSet = Math.Max(0, State.TeamSet - 1);
            }
            State.CurrentVisitorId = string.Empty;
            Revision++;
            return new DecisionApplyResult(true, correct, expected, Revision);
        }
    }
}
