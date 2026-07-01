using NUnit.Framework;
using Vbmg.InSet.Analytics;
using Vbmg.InSet.Core;
using Vbmg.InSet.Networking.Players;
using Vbmg.InSet.Networking.Replication;
using Vbmg.InSet.Settings;

public sealed class Prototype09SystemsTests
{
    [Test]
    public void RoleAssignmentRejectsDuplicateRole()
    {
        var service = new RoleAssignmentService();
        Assert.IsTrue(service.TryAssign("host", RoleId.Administrator, "spawn-a", 1));
        Assert.IsFalse(service.TryAssign("client-b", RoleId.Administrator, "spawn-b", 2));
    }

    [Test]
    public void RoleAssignmentDisconnectReleasesRole()
    {
        var service = new RoleAssignmentService();
        Assert.IsTrue(service.TryAssign("host", RoleId.Administrator, "spawn-a", 1));
        Assert.IsTrue(service.TryDisconnect("host", 2));
        Assert.IsTrue(service.TryAssign("client-b", RoleId.Administrator, "spawn-b", 3));
    }

    [Test]
    public void DocumentTransformRejectsStaleSnapshot()
    {
        var bridge = new DocumentPhysicsAuthorityBridge();
        Assert.IsTrue(bridge.TryApplyHostSnapshot(new NetworkedDocumentTransformState { DocumentId = "doc-1", Sequence = 10 }));
        Assert.IsFalse(bridge.TryApplyHostSnapshot(new NetworkedDocumentTransformState { DocumentId = "doc-1", Sequence = 9 }));
    }

    [Test]
    public void AccessibilitySettingsAreClamped()
    {
        var settings = new AccessibilitySettingsState { UiScale = 9f, SubtitleScale = 0.1f };
        settings.Normalize();
        Assert.AreEqual(1.75f, settings.UiScale);
        Assert.AreEqual(0.75f, settings.SubtitleScale);
    }

    [Test]
    public void AnalyticsRecorderStoresEvents()
    {
        var recorder = new SessionAnalyticsRecorder();
        recorder.Record("decision", "Work", "{\"command\":\"Берём\"}", 12.5);
        Assert.AreEqual(1, recorder.Count);
        Assert.AreEqual("decision", recorder.Snapshot()[0].EventName);
    }
}
