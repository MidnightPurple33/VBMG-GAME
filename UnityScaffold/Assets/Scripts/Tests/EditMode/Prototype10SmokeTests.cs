using NUnit.Framework;
using Vbmg.InSet.Prototype10;

public sealed class Prototype10SmokeTests
{
    [Test]
    public void LocalCoreLoopSmokePasses()
    {
        var driver = new Prototype10SmokeTestDriver();
        Assert.IsTrue(driver.RunLocalCoreLoopSmoke());
        Assert.AreEqual("02:05", driver.HudModel.ShiftTimeLabel);
        Assert.AreEqual("Administrator", driver.HudModel.RoleLabel);
    }

    [Test]
    public void PhysicalDocumentPrefabSpecRejectsInvalidMass()
    {
        var spec = new PhysicalDocumentPrefabSpec { Mass = 0f };
        Assert.IsFalse(spec.IsValid(out var reason));
        Assert.AreEqual("Mass must be positive", reason);
    }
}
