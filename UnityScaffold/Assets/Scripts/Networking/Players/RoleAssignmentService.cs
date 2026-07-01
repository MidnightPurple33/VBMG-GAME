using System;
using System.Collections.Generic;
using Vbmg.InSet.Core;

namespace Vbmg.InSet.Networking.Players
{
    public sealed class RoleAssignmentService
    {
        readonly Dictionary<string, NetworkPlayerState> players = new Dictionary<string, NetworkPlayerState>();
        readonly HashSet<RoleId> occupiedRoles = new HashSet<RoleId>();

        public bool TryAssign(string clientId, RoleId requestedRole, string spawnPointId, long sequence)
        {
            if (string.IsNullOrWhiteSpace(clientId))
                return false;
            if (sequence < 0)
                return false;
            if (occupiedRoles.Contains(requestedRole) && !IsSameClientRole(clientId, requestedRole))
                return false;

            if (players.TryGetValue(clientId, out var existing))
            {
                if (sequence <= existing.LastSeenSequence)
                    return false;
                occupiedRoles.Remove(existing.Role);
            }

            players[clientId] = new NetworkPlayerState
            {
                ClientId = clientId,
                Role = requestedRole,
                SpawnPointId = string.IsNullOrWhiteSpace(spawnPointId) ? "spawn-auto" : spawnPointId,
                IsConnected = true,
                LastSeenSequence = sequence
            };
            occupiedRoles.Add(requestedRole);
            return true;
        }

        public bool TryDisconnect(string clientId, long sequence)
        {
            if (!players.TryGetValue(clientId, out var player))
                return false;
            if (sequence <= player.LastSeenSequence)
                return false;
            player.IsConnected = false;
            player.LastSeenSequence = sequence;
            occupiedRoles.Remove(player.Role);
            return true;
        }

        public IReadOnlyList<NetworkPlayerState> Snapshot()
        {
            return new List<NetworkPlayerState>(players.Values);
        }

        public NetworkPlayerState GetPlayer(string clientId)
        {
            if (!players.TryGetValue(clientId, out var player))
                throw new InvalidOperationException("Player is not registered: " + clientId);
            return player;
        }

        bool IsSameClientRole(string clientId, RoleId role)
        {
            return players.TryGetValue(clientId, out var player) && player.Role == role;
        }
    }
}
