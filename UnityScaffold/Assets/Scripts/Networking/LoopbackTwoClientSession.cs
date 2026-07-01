using System;
using System.Collections.Generic;
using Vbmg.InSet.Core;

namespace Vbmg.InSet.Networking
{
    public sealed class LoopbackTwoClientSession
    {
        readonly Queue<DecisionCommand> inbox = new();
        readonly HashSet<string> clients = new(StringComparer.Ordinal) { "Player_1", "Player_2" };
        public int PendingCommands => inbox.Count;

        public bool Enqueue(DecisionCommand command)
        {
            if (!clients.Contains(command.ActorId)) return false;
            inbox.Enqueue(command);
            return true;
        }

        public bool TryDequeue(out DecisionCommand command)
        {
            if (inbox.Count == 0) { command = default; return false; }
            command = inbox.Dequeue();
            return true;
        }

        public static PrototypeGameState Snapshot(PrototypeGameState state) => state?.Clone();
    }
}
