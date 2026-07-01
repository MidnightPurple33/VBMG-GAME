using System.Collections.Generic;

namespace Vbmg.InSet.Networking
{
    public sealed class CommandValidator
    {
        readonly Dictionary<string,long> lastSequenceByClient = new();

        public bool Accept(NetCommandEnvelope command, out string reason)
        {
            reason = null;
            if(command == null){ reason="null-command"; return false; }
            if(string.IsNullOrWhiteSpace(command.ClientId)){ reason="missing-client"; return false; }
            if(lastSequenceByClient.TryGetValue(command.ClientId, out var last) && command.Sequence <= last){ reason="stale-sequence"; return false; }
            lastSequenceByClient[command.ClientId] = command.Sequence;
            return true;
        }
    }
}
