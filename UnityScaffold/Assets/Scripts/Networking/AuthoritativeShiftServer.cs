using System;
using System.Collections.Generic;
using UnityEngine;
using Vbmg.InSet.Core;

namespace Vbmg.InSet.Networking
{
    public sealed class AuthoritativeShiftServer
    {
        readonly ICommandTransport transport;
        readonly CommandValidator validator = new();
        readonly DocumentLockService locks = new();
        readonly Dictionary<string,RoleRuntimeState> players = new();
        readonly PrototypeGameState state;
        long revision;
        public event Action<NetCommandEnvelope> ValidCommand;
        public event Action<string> RejectedCommand;

        public AuthoritativeShiftServer(ICommandTransport transport, PrototypeGameState state)
        {
            this.transport=transport ?? throw new ArgumentNullException(nameof(transport));
            this.state=state ?? throw new ArgumentNullException(nameof(state));
            transport.CommandReceived += OnCommand;
        }

        public void RegisterPlayer(string clientId, RoleId role)
        {
            players[clientId]=new RoleRuntimeState{PlayerId=clientId,Role=role,AbilityCharges=2};
            revision++;
        }

        void OnCommand(NetCommandEnvelope command)
        {
            if(!validator.Accept(command,out var reason)){RejectedCommand?.Invoke(reason);return;}
            if(!players.ContainsKey(command.ClientId)){RejectedCommand?.Invoke("unknown-client");return;}
            switch(command.Type)
            {
                case NetCommandType.GrabDocument:
                    if(!locks.TryAcquire(command.TargetId,command.ClientId)){RejectedCommand?.Invoke("document-locked");return;}
                    break;
                case NetCommandType.ReleaseDocument:
                    locks.Release(command.TargetId,command.ClientId);
                    break;
                case NetCommandType.UseAbility:
                    var role=players[command.ClientId];
                    if(role.AbilityCharges<=0){RejectedCommand?.Invoke("no-ability-charges");return;}
                    role.AbilityCharges--;
                    break;
            }
            revision++;
            ValidCommand?.Invoke(command);
        }

        public NetSnapshot BuildSnapshot(int remainingSeconds, ShiftPhase phase, string visitorId, string incidentId)
        {
            return new NetSnapshot{Revision=revision,State=state.Clone(),RemainingSeconds=remainingSeconds,Phase=phase,ActiveVisitorId=visitorId,ActiveIncidentId=incidentId};
        }
    }
}
