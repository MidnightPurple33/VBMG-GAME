using UnityEngine;

namespace Vbmg.InSet.Networking.Runtime
{
    public sealed class NetworkSessionBootstrap : MonoBehaviour
    {
        [SerializeField] bool startAsHost = true;
        [SerializeField] string clientId = "client-1";
        readonly NetworkRuntimeConfig config = new NetworkRuntimeConfig();
        ICommandTransport transport;

        public ICommandTransport Transport => transport;

        void Awake()
        {
            transport = TransportFactory.Create(config);
            if (startAsHost)
                transport.StartHost();
            else
                transport.StartClient(clientId);
        }

        void OnDestroy()
        {
            transport?.Shutdown();
        }
    }
}
