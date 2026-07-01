using System;

namespace Vbmg.InSet.Networking.Runtime
{
    [Serializable]
    public sealed class NetworkRuntimeConfig
    {
        public TransportKind Transport = TransportKind.Loopback;
        public string SessionName = "vbmg-local-session";
        public string HostClientId = "host";
        public int MaxPlayers = 6;
        public bool RequireHostAuthority = true;
        public bool EnableDocumentOwnership = true;
        public int SnapshotRateHz = 10;

        public void ValidateOrThrow()
        {
            if (MaxPlayers < 1 || MaxPlayers > 6)
                throw new InvalidOperationException("MaxPlayers must be in the 1..6 range for ВБ МГ MVP.");
            if (SnapshotRateHz < 1 || SnapshotRateHz > 30)
                throw new InvalidOperationException("SnapshotRateHz must stay in the 1..30 range before real network profiling.");
            if (string.IsNullOrWhiteSpace(SessionName))
                throw new InvalidOperationException("SessionName is required for deterministic local recording.");
        }
    }
}
