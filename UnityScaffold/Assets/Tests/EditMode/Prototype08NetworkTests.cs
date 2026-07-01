using NUnit.Framework;
using Vbmg.InSet.Networking;
using Vbmg.InSet.Networking.Runtime;

public sealed class Prototype08NetworkTests
{
    [Test]
    public void FactoryCreatesLoopbackTransportByDefault()
    {
        var transport = TransportFactory.Create(new NetworkRuntimeConfig());
        Assert.IsInstanceOf<LoopbackCommandTransport>(transport);
    }

    [Test]
    public void RuntimeConfigRejectsInvalidPlayerCount()
    {
        var config = new NetworkRuntimeConfig { MaxPlayers = 7 };
        Assert.Throws<System.InvalidOperationException>(() => config.ValidateOrThrow());
    }

    [Test]
    public void DocumentOwnershipRejectsStaleSequences()
    {
        var sync = new NetworkedDocumentSync();
        Assert.IsTrue(sync.TryRegister("doc-1", "host"));
        Assert.IsTrue(sync.TryRequestOwnership("doc-1", "client-a", 10));
        Assert.IsFalse(sync.TryRequestOwnership("doc-1", "client-b", 9));
    }

    [Test]
    public void DocumentOwnershipRequiresOwnerToRelease()
    {
        var sync = new NetworkedDocumentSync();
        sync.TryRegister("doc-2", "host");
        sync.TryRequestOwnership("doc-2", "client-a", 1);
        Assert.IsFalse(sync.TryReleaseOwnership("doc-2", "client-b", 2));
        Assert.IsTrue(sync.TryReleaseOwnership("doc-2", "client-a", 2));
    }
}
