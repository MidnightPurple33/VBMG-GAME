using System;
using System.Collections.Generic;

namespace Vbmg.InSet.Analytics
{
    public sealed class SessionAnalyticsRecorder
    {
        readonly List<SessionAnalyticsEvent> events = new List<SessionAnalyticsEvent>();

        public int Count => events.Count;

        public void Record(string eventName, string phase, string payloadJson, double timeSinceShiftStart)
        {
            if (string.IsNullOrWhiteSpace(eventName))
                throw new ArgumentException("Event name is required.", nameof(eventName));
            events.Add(new SessionAnalyticsEvent
            {
                EventName = eventName,
                Phase = string.IsNullOrWhiteSpace(phase) ? "unknown" : phase,
                PayloadJson = string.IsNullOrWhiteSpace(payloadJson) ? "{}" : payloadJson,
                TimeSinceShiftStart = Math.Max(0, timeSinceShiftStart)
            });
        }

        public IReadOnlyList<SessionAnalyticsEvent> Snapshot()
        {
            return events.AsReadOnly();
        }
    }
}
