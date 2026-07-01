using System;

namespace Vbmg.InSet.Analytics
{
    [Serializable]
    public sealed class SessionAnalyticsEvent
    {
        public string EventName = "event";
        public string Phase = "unknown";
        public string PayloadJson = "{}";
        public double TimeSinceShiftStart;
    }
}
