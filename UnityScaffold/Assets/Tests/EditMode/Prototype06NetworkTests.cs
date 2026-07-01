using NUnit.Framework;
using Vbmg.InSet.Core;
using Vbmg.InSet.Networking;

namespace Vbmg.InSet.Tests
{
    public sealed class Prototype06NetworkTests
    {
        [Test]
        public void HostStore_AppliesCorrectDecisionOnce()
        {
            var state = new PrototypeGameState { CurrentVisitorId = "visitor_01" };
            var store = new AuthoritativeStateStore(state);
            var result = store.Apply(new DecisionCommand("Player_1", "visitor_01", DecisionType.Approve), DecisionType.Approve);
            Assert.That(result.Accepted, Is.True);
            Assert.That(result.Correct, Is.True);
            Assert.That(store.State.Processed, Is.EqualTo(1));
            Assert.That(store.State.Money, Is.EqualTo(10));
        }

        [Test]
        public void HostStore_RejectsStaleVisitorCommand()
        {
            var state = new PrototypeGameState { CurrentVisitorId = "visitor_02" };
            var store = new AuthoritativeStateStore(state);
            var result = store.Apply(new DecisionCommand("Player_2", "visitor_01", DecisionType.Deny), DecisionType.Deny);
            Assert.That(result.Accepted, Is.False);
            Assert.That(store.State.Processed, Is.EqualTo(0));
        }

        [Test]
        public void Loopback_AcceptsOnlyRegisteredPlayers()
        {
            var session = new LoopbackTwoClientSession();
            Assert.That(session.Enqueue(new DecisionCommand("Player_1", "visitor_01", DecisionType.Approve)), Is.True);
            Assert.That(session.Enqueue(new DecisionCommand("Intruder", "visitor_01", DecisionType.Approve)), Is.False);
            Assert.That(session.PendingCommands, Is.EqualTo(1));
        }
    }
}
