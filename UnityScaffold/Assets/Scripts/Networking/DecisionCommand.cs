using Vbmg.InSet.Core;

namespace Vbmg.InSet.Networking
{
    public readonly struct DecisionCommand
    {
        public readonly string ActorId;
        public readonly string VisitorId;
        public readonly DecisionType Decision;

        public DecisionCommand(string actorId, string visitorId, DecisionType decision)
        {
            ActorId = actorId ?? string.Empty;
            VisitorId = visitorId ?? string.Empty;
            Decision = decision;
        }
    }
}
