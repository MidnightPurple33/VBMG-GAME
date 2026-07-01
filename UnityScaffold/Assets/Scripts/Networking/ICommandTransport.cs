using System;

namespace Vbmg.InSet.Networking
{
    public interface ICommandTransport
    {
        bool IsHost { get; }
        string LocalClientId { get; }
        event Action<NetCommandEnvelope> CommandReceived;
        event Action<NetSnapshot> SnapshotReceived;
        void StartHost();
        void StartClient(string clientId);
        void SendCommand(NetCommandEnvelope command);
        void BroadcastSnapshot(NetSnapshot snapshot);
        void Shutdown();
    }
}
