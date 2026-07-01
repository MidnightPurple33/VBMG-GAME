using System;
using VBMG.Core;

namespace VBMG.Gameplay
{
    public enum IncidentResponse
    {
        Isolate,
        Conceal,
        EmergencyPostuk,
        Timeout
    }

    public readonly struct IncidentResult
    {
        public readonly int MoneyDelta;
        public readonly int PostukDelta;
        public readonly int TeamworkDelta;
        public readonly int TimeDelta;
        public readonly bool Resolved;

        public IncidentResult(int moneyDelta, int postukDelta, int teamworkDelta, int timeDelta, bool resolved)
        {
            MoneyDelta = moneyDelta;
            PostukDelta = postukDelta;
            TeamworkDelta = teamworkDelta;
            TimeDelta = timeDelta;
            Resolved = resolved;
        }
    }

    public sealed class IncidentResolver
    {
        private readonly DeterministicRandom _random;
        public IncidentResolver(DeterministicRandom random) => _random = random ?? throw new ArgumentNullException(nameof(random));

        public IncidentResult Resolve(IncidentResponse response)
        {
            return response switch
            {
                IncidentResponse.Isolate => new IncidentResult(-8, 4, 12, 0, true),
                IncidentResponse.Conceal => _random.Chance(0.55f)
                    ? new IncidentResult(5, -10, 5, 0, true)
                    : new IncidentResult(5, -10, -8, 0, false),
                IncidentResponse.EmergencyPostuk => new IncidentResult(0, 14, 9, -12, true),
                _ => new IncidentResult(0, -12, -8, 0, false)
            };
        }
    }
}
