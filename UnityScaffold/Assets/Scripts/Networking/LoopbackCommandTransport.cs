using System;
using System.Collections.Generic;

namespace Vbmg.InSet.Networking
{
    public sealed class LoopbackCommandTransport : ICommandTransport
    {
        static readonly List<LoopbackCommandTransport> Peers = new();
        public bool IsHost { get; private set; }
        public string LocalClientId { get; private set; } = "offline";
        public event Action<NetCommandEnvelope> CommandReceived;
        public event Action<NetSnapshot> SnapshotReceived;

        public void StartHost(){ IsHost=true; LocalClientId="host"; if(!Peers.Contains(this)) Peers.Add(this); }
        public void StartClient(string clientId){ IsHost=false; LocalClientId=string.IsNullOrWhiteSpace(clientId)?Guid.NewGuid().ToString("N"):clientId; if(!Peers.Contains(this)) Peers.Add(this); }
        public void SendCommand(NetCommandEnvelope command){ foreach(var peer in Peers) if(peer.IsHost) peer.CommandReceived?.Invoke(command); }
        public void BroadcastSnapshot(NetSnapshot snapshot){ if(!IsHost) return; foreach(var peer in Peers) peer.SnapshotReceived?.Invoke(snapshot); }
        public void Shutdown(){ Peers.Remove(this); }
    }
}
