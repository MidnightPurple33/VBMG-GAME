using NUnit.Framework;
using VBMG.Core;
using VBMG.Gameplay;

namespace VBMG.Tests.EditMode
{
    public sealed class Prototype05SystemsTests
    {
        [Test]
        public void PhaseController_AdvancesAtExpectedThresholds()
        {
            var controller = new ShiftPhaseController();
            Assert.AreEqual(ShiftPhase.Preparation, controller.Evaluate(0, 20));
            Assert.AreEqual(ShiftPhase.Work, controller.Evaluate(2, 20));
            Assert.AreEqual(ShiftPhase.Pressure, controller.Evaluate(10, 20));
            Assert.AreEqual(ShiftPhase.Crisis, controller.Evaluate(16, 20));
            Assert.AreEqual(ShiftPhase.Audit, controller.Evaluate(20, 20));
        }

        [Test]
        public void Teamwork_TracksComboAndFailure()
        {
            var teamwork = new TeamworkController();
            teamwork.RegisterDecision(true);
            teamwork.RegisterDecision(true);
            Assert.AreEqual(2, teamwork.BestCombo);
            Assert.Greater(teamwork.Value, 20);
            teamwork.RegisterDecision(false);
            Assert.AreEqual(0, teamwork.Combo);
        }

        [Test]
        public void IncidentResolver_IsolateIsDeterministic()
        {
            var resolver = new IncidentResolver(new DeterministicRandom(7));
            var result = resolver.Resolve(IncidentResponse.Isolate);
            Assert.IsTrue(result.Resolved);
            Assert.AreEqual(-8, result.MoneyDelta);
            Assert.AreEqual(4, result.PostukDelta);
        }
    }
}
