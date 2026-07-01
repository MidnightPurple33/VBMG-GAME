using System;

namespace Vbmg.InSet.Networking.Adapters
{
    public sealed class UnityTransportAdapter : ICommandTransport
    {
        public bool IsHost { get; private set; }
        public string LocalClientId { get; private set; } = "uninitialized";
        public event Action<NetCommandEnvelope> CommandReceived;
        public event Action<NetSnapshot> SnapshotReceived;

        public void StartHost()
        {
            IsHost = true;
            LocalClientId = "host";
            ThrowMissingBackend();
        }

        public void StartClient(string clientId)
        {
            IsHost = false;
            LocalClientId = string.IsNullOrWhiteSpace(clientId) ? "client" : clientId;
            ThrowMissingBackend();
        }

        public void SendCommand(NetCommandEnvelope command)
        {
            ThrowMissingBackend();
        }

        public void BroadcastSnapshot(NetSnapshot snapshot)
        {
            ThrowMissingBackend();
        }

        public void Shutdown()
        {
        }

        static void ThrowMissingBackend()
        {
            throw new NotSupportedException(
                "UnityTransportAdapter is a fail-fast placeholder. Add Unity Netcode for GameObjects + Unity Transport packages before selecting this backend.");
        }
    }
}
