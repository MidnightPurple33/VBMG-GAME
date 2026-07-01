using System.Collections.Generic;
using Vbmg.InSet.Core;
using Vbmg.InSet.Networking.Players;
using Vbmg.InSet.Networking.Replication;

namespace Vbmg.InSet.Prototype10
{
    public sealed class Prototype10SmokeTestDriver
    {
        readonly RoleAssignmentService roleAssignmentService = new();
        readonly DocumentPhysicsAuthorityBridge documentBridge = new();
        readonly ReceptionDeskHudModel hudModel = new();

        public IReadOnlyList<NetworkPlayerState> Players => roleAssignmentService.Snapshot();
        public ReceptionDeskHudModel HudModel => hudModel;

        public bool RunLocalCoreLoopSmoke()
        {
            var assignedAdmin = roleAssignmentService.TryAssign("host", RoleId.Administrator, "spawn-admin", 1);
            var assignedChecker = roleAssignmentService.TryAssign("client-1", RoleId.KomplektChecker, "spawn-checker", 2);
            var acceptedSnapshot = documentBridge.TryApplyHostSnapshot(new NetworkedDocumentTransformState
            {
                DocumentId = "passport-komplekt-001",
                OwnerClientId = "host",
                Sequence = 1,
                IsHeld = true
            });
            var rejectedStaleSnapshot = !documentBridge.TryApplyHostSnapshot(new NetworkedDocumentTransformState
            {
                DocumentId = "passport-komplekt-001",
                OwnerClientId = "client-1",
                Sequence = 0,
                IsHeld = false
            });

            var shift = new ShiftState
            {
                Postuk = 72,
                Errors = 0,
                TeamSet = 100
            };
            hudModel.BindState(shift, roleAssignmentService.GetPlayer("host"), "Красный документ требует ручной проверки", "passport-komplekt-001", 125);
            return assignedAdmin && assignedChecker && acceptedSnapshot && rejectedStaleSnapshot && hudModel.Postuk == 72;
        }
    }
}
