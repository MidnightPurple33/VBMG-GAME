using System;
using Vbmg.InSet.Core;
using Vbmg.InSet.Networking.Players;

namespace Vbmg.InSet.Prototype10
{
    [Serializable]
    public sealed class ReceptionDeskHudModel
    {
        public string ShiftTimeLabel { get; private set; } = "00:00";
        public int Postuk { get; private set; }
        public int Errors { get; private set; }
        public string RoleLabel { get; private set; } = "Unassigned";
        public string UrgentRuleLabel { get; private set; } = "No urgent rule";
        public string TeamSetLabel { get; private set; } = "Unknown";
        public string DocumentLabel { get; private set; } = "No document";

        public void BindState(ShiftState shiftState, NetworkPlayerState playerState, string urgentRule, string documentId, double elapsedSeconds = 0)
        {
            if (shiftState == null) throw new ArgumentNullException(nameof(shiftState));
            ShiftTimeLabel = FormatTime(elapsedSeconds);
            Postuk = shiftState.Postuk;
            Errors = shiftState.Errors;
            TeamSetLabel = shiftState.TeamSet.ToString();
            RoleLabel = playerState == null || !playerState.IsConnected ? "Unassigned" : playerState.Role.ToString();
            UrgentRuleLabel = string.IsNullOrWhiteSpace(urgentRule) ? "No urgent rule" : urgentRule;
            DocumentLabel = string.IsNullOrWhiteSpace(documentId) ? "No document" : documentId;
        }

        static string FormatTime(double seconds)
        {
            if (seconds < 0) seconds = 0;
            var total = (int)Math.Floor(seconds);
            return $"{total / 60:00}:{total % 60:00}";
        }
    }
}
