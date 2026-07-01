using Vbmg.InSet.Networking.Adapters;
using Vbmg.InSet.Networking.Runtime;

namespace Vbmg.InSet.Networking
{
    public static class TransportFactory
    {
        public static ICommandTransport Create(NetworkRuntimeConfig config)
        {
            if (config == null)
                config = new NetworkRuntimeConfig();

            config.ValidateOrThrow();

            switch (config.Transport)
            {
                case TransportKind.Loopback:
                    return new LoopbackCommandTransport();
                case TransportKind.UnityTransportPlaceholder:
                    return new UnityTransportAdapter();
                default:
                    return new LoopbackCommandTransport();
            }
        }
    }
}
