using System;
using Vbmg.InSet.Core;

namespace Vbmg.InSet.Networking.Players
{
    [Serializable]
    public sealed class PlayerSpawnPoint
    {
        public string Id = "spawn-1";
        public RoleId PreferredRole = RoleId.Administrator;
        public float X;
        public float Y;
        public float Z;
        public bool Occupied;

        public bool CanUse(RoleId role)
        {
            return !Occupied && PreferredRole == role;
        }
    }
}
