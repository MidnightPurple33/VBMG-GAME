using System;
using Vbmg.InSet.Core;

namespace Vbmg.InSet.Networking.Players
{
    [Serializable]
    public sealed class NetworkPlayerState
    {
        public string ClientId = "host";
        public RoleId Role = RoleId.Administrator;
        public string SpawnPointId = "spawn-1";
        public bool IsConnected = true;
        public long LastSeenSequence;
    }
}
